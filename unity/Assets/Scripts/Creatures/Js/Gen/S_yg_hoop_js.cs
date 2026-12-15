// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // moveMs (yg-hoop.js:324), called directly
        static double H1265(double a0_1267, double a1_1266) { return Round((700D + (((14D * System.Math.Abs((a1_1266 - a0_1267))) * 180D) / System.Math.PI))); }
        // eo (yg-hoop.js:62), called directly
        static double H1313(double u_1314) { return (1D - ((1D - u_1314) * (1D - u_1314))); }
        // ei (yg-hoop.js:62), called directly
        static double H1667(double u_1403) { return (u_1403 * u_1403); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(429);
_mc = NewMC(137);
_sh = new Shape[140];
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
new string[] { "sub", "delay" },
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
MC[] _mc1693 = _mc;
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
InvokeC(YG_16, "add", ref _mc1693[136], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Tap when the target turns green"))).Put("how", Arr(((V)("A red and white target slides across the hoop. It turns GREEN when a shot would go in.")), ((V)("Tap anywhere while it's green: it stops and the ball comes down on it! Right in the middle = swish.")), ((V)("Swish 3, rim or bank 2. You have 3 hearts: a miss costs one. Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot. From 20 points the hoop moves too: keep shooting!")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc1355 = _mc;
IC[] _ic1389 = _ic;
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
double BT_50 = 0;
double SQY_51 = 0;
double GZ_52 = 0;
double DW_53 = 0;
double D0_54 = 0;
V V_55 = default;
V toC_56 = default;
V fromC_57 = default;
V P_58 = default;
double FZ_59 = 0;
double PX_60 = 0;
double TH_61 = 0;
double THROW_62 = 0;
double READY_63 = 0;
double DT_64 = 0;
double LIFE_65 = 0;
V SM_66 = default;
V eo_67 = default;
V ei_68 = default;
V HOLD_69 = default;
V REL_70 = default;
V L0_71 = default;
V PH0_72 = default;
V vMid_73 = default;
V setView_74 = default;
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
V tgL_85 = default;
V slotB_86 = default;
V frontG_87 = default;
V slotH_88 = default;
V hx_89 = default;
double netSw_90 = 0;
V netAt_91 = default;
V lastHx_92 = default;
V drawHoop_93 = default;
V stepB_94 = default;
V sim_95 = default;
V aimAt_96 = default;
V posAt_97 = default;
V me_98 = default;
Tup f0_99 = default;
V meSh_100 = default;
V balls_101 = default;
V held_102 = default;
double nextAt_103 = 0;
double streak_104 = 0;
double fire_105 = 0;
V cheerT_106 = default;
V missT_107 = default;
double made_108 = 0;
V tNow_109 = default;
V thr_110 = default;
V lastThrow_111 = default;
V clangAt_112 = default;
V mkBall_113 = default;
V drawBall_114 = default;
V tg_115 = default;
double TA_116 = 0;
V TV_117 = default;
V slideTarget_118 = default;
V judge_119 = default;
V tgG_120 = default;
V tRed_121 = default;
V tGreen_122 = default;
V drawTarget_123 = default;
V shoot_124 = default;
V launch_125 = default;
V basket_126 = default;
V missed_127 = default;
V schedule_128 = default;
V SPOTS_129 = default;
V moveMs_130 = default;
double spot_131 = 0;
double atSpot_132 = 0;
V wantMove_133 = default;
V mv_134 = default;
V redraw_135 = default;
V startMove_136 = default;
V stepMove_137 = default;
V goSpot_138 = default;
V poseMe_139 = default;
V pawsAt_140 = default;
V api_141 = default;
if (_self30.IsNullish) _self30 = GlobalV;
setView_74 = Fn((V _self142, int _argc143, V a_149, V d_150, V _a147, V _a148, V[] _rest144) => {
IC[] _ic158 = _ic;
double fx_151 = 0;
double fz_152 = 0;
double ux_153 = 0;
V uz_154 = default;
V dz_155 = default;
double dy_156 = 0;
double ct_157 = 0;
if (_self142.IsNullish) _self142 = GlobalV;
Object_assign(V_55, Lit(ref _sh[0], _ln[0], a_149, d_150, ((V)(FdLibm.Cos(ToNum(a_149)))), ((V)(FdLibm.Sin(ToNum(a_149))))));
fx_151 = (ToNum(d_150) * ToNum(GetC(V_55, "s", ref _ic158[5])));
fz_152 = (RZ_47 - (ToNum(d_150) * ToNum(GetC(V_55, "c", ref _ic158[6]))));
ux_153 = (-ToNum(GetC(V_55, "s", ref _ic158[7])));
uz_154 = GetC(V_55, "c", ref _ic158[8]);
HOLD_69 = Arr(((V)((fx_151 + (ux_153 * 0.11)))), ((V)(1D)), ((V)((fz_152 + (ToNum(uz_154) * 0.11)))));
REL_70 = Arr(((V)((fx_151 + (ux_153 * 0.19)))), ((V)(1.34)), ((V)((fz_152 + (ToNum(uz_154) * 0.19)))));
L0_71 = ((V)(Hypot((0D - ToNum(GetI(REL_70, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_70, 2))))));
PH0_72 = ((V)(FdLibm.Atan2((0D - ToNum(GetI(REL_70, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_70, 2))))));
dz_155 = L0_71;
dy_156 = (RY_46 - ToNum(GetI(REL_70, 1)));
ct_157 = FdLibm.Cos(TH_61);
vMid_73 = ((V)(System.Math.Sqrt((((G_42 * ToNum(dz_155)) * ToNum(dz_155)) / (((2D * ct_157) * ct_157) * ((ToNum(dz_155) * FdLibm.Tan(TH_61)) - dy_156))))));
return default;
}, 2, "setView", false);
drawCourt_81 = Fn((V _self159, int _argc160, V sv_166, V lo_167, V _a164, V _a165, V[] _rest161) => {
MC[] _mc380 = _mc;
IC[] _ic359 = _ic;
double NEAR_168 = 0;
V cpt_169 = default;
V spt_170 = default;
V clipP_171 = default;
V clipL_172 = default;
V q_173 = default;
V ln_174 = default;
V wp_175 = default;
V wr_176 = default;
V k0_177 = default;
V kAt_178 = default;
V circ_179 = default;
V props_180 = default;
V prop_181 = default;
Tup cam_182 = default;
double off_183 = 0;
double XM_184 = 0;
V wrap_185 = default;
V pad_186 = default;
V clipId_187 = default;
V yAt_188 = default;
V yF_189 = default;
V yT_190 = default;
V puffs_191 = default;
V hills_192 = default;
V pa_193 = default;
V fence_194 = default;
if (_self159.IsNullish) _self159 = GlobalV;
NEAR_168 = (0.3 - 2.4);
cpt_169 = FnTup((V _arrowThis208, int _argc195, V _a197, V _a198, V _a199, V _a200, V[] _rest196) => {
Tup c_209 = default;
V x_203 = default;
V z_205 = default;
V y_207 = default;
{ V _t201 = ListOf(_a197);
{ V _t202 = GetIdx(_t201, 0D);
x_203 = _t202; }
{ V _t204 = GetIdx(_t201, 1D);
z_205 = _t204; }
{ V _t206 = GetIdx(_t201, 2D);
y_207 = _t206; }
}
c_209 = CallT(toC_56, V.Undef, x_203, z_205);
return new Tup(c_209.Get(0), (y_207 is var _t210 && Truthy(_t210) ? _t210 : ((V)(0D))), c_209.Get(1));
return default;
}, 1, "", true);
spt_170 = Fn((V _arrowThis218, int _argc211, V c_217, V _a214, V _a215, V _a216, V[] _rest212) => {
Tup s_219 = default;
s_219 = CallT(P0_41, V.Undef, GetI(c_217, 0), GetI(c_217, 1), GetI(c_217, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_219.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_219.Get(1))).End()));
return default;
}, 1, "", true);
clipP_171 = Fn((V _arrowThis227, int _argc220, V ps_226, V _a223, V _a224, V _a225, V[] _rest221) => {
MC[] _mc235 = _mc;
V o_228 = default;
o_228 = Arr();
{
double i_229 = 0;
i_229 = 0D;
while (true) {
if (!(Lt(((V)(i_229)), GetLen(ps_226)))) break;
V A_231 = default;
V B_232 = default;
V ia_233 = default;
V ib_234 = default;
A_231 = GetIdx(ps_226, i_229);
B_232 = GetIdx(ps_226, ((i_229 + 1D) % ToNum(GetLen(ps_226))));
ia_233 = (GtN(GetI(A_231, 2), NEAR_168) ? V.True : V.False);
ib_234 = (GtN(GetI(B_232, 2), NEAR_168) ? V.True : V.False);
if (Truthy(ia_233)) {
PushC(o_228, ref _mc235[0], A_231);
}
if (!SEq(ia_233, ib_234)) {
double u_236 = 0;
u_236 = ((NEAR_168 - ToNum(GetI(A_231, 2))) / (ToNum(GetI(B_232, 2)) - ToNum(GetI(A_231, 2))));
PushC(o_228, ref _mc235[1], Arr(Add(GetI(A_231, 0), ((V)(((ToNum(GetI(B_232, 0)) - ToNum(GetI(A_231, 0))) * u_236)))), Add(GetI(A_231, 1), ((V)(((ToNum(GetI(B_232, 1)) - ToNum(GetI(A_231, 1))) * u_236)))), ((V)(NEAR_168))));
}
i_229++;
}
}
return o_228;
return default;
}, 1, "", true);
clipL_172 = Fn((V _arrowThis244, int _argc237, V ps_243, V _a240, V _a241, V _a242, V[] _rest238) => {
MC[] _mc261 = _mc;
V @out_245 = default;
V cur_246 = default;
@out_245 = Arr();
cur_246 = Arr();
InvokeC(ps_243, "forEach", ref _mc261[5], Fn((V _arrowThis255, int _argc247, V A_253, V i_254, V _a251, V _a252, V[] _rest248) => {
MC[] _mc260 = _mc;
V ia_256 = default;
ia_256 = (GtN(GetI(A_253, 2), NEAR_168) ? V.True : V.False);
if (GtN(i_254, 0D)) {
V B_257 = default;
V ib_258 = default;
B_257 = GetIdx(ps_243, (ToNum(i_254) - 1D));
ib_258 = (GtN(GetI(B_257, 2), NEAR_168) ? V.True : V.False);
if (!SEq(ia_256, ib_258)) {
double u_259 = 0;
u_259 = ((NEAR_168 - ToNum(GetI(B_257, 2))) / (ToNum(GetI(A_253, 2)) - ToNum(GetI(B_257, 2))));
PushC(cur_246, ref _mc260[2], Arr(Add(GetI(B_257, 0), ((V)(((ToNum(GetI(A_253, 0)) - ToNum(GetI(B_257, 0))) * u_259)))), Add(GetI(B_257, 1), ((V)(((ToNum(GetI(A_253, 1)) - ToNum(GetI(B_257, 1))) * u_259)))), ((V)(NEAR_168))));
if (!(Truthy(ia_256))) {
PushC(@out_245, ref _mc260[3], cur_246);
cur_246 = Arr();
}
}
}
if (Truthy(ia_256)) {
PushC(cur_246, ref _mc260[4], A_253);
}
return default;
}, 2, "", true));
if (GtN(GetLen(cur_246), 1D)) {
PushC(@out_245, ref _mc261[6], cur_246);
}
return InvokeC(@out_245, "filter", ref _mc261[7], Fn((V _arrowThis269, int _argc262, V c_268, V _a265, V _a266, V _a267, V[] _rest263) => {
return (GtN(GetLen(c_268), 1D) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true);
q_173 = Fn((V _arrowThis279, int _argc270, V pts_276, V a_277, V p_278, V _a275, V[] _rest271) => {
MC[] _mc281 = _mc;
V c_280 = default;
c_280 = Call(clipP_171, V.Undef, InvokeC(pts_276, "map", ref _mc281[8], cpt_169));
return (LtN(GetLen(c_280), 3D) ? V.Null : Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_280, "map", ref _mc281[9], spt_170), "join", ref _mc281[10], ((V)("L")))).S("Z").End()))), a_277), (p_278 is var _t282 && Truthy(_t282) ? _t282 : sv_166)));
return default;
}, 3, "", true);
ln_174 = Fn((V _arrowThis292, int _argc283, V pts_289, V a_290, V p_291, V _a288, V[] _rest284) => {
MC[] _mc294 = _mc;
V r_293 = default;
r_293 = Call(clipL_172, V.Undef, InvokeC(pts_289, "map", ref _mc294[11], cpt_169));
return (Truthy(GetLen(r_293)) ? Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[2], _ln[2], InvokeC(InvokeC(r_293, "map", ref _mc294[14], Fn((V _arrowThis302, int _argc295, V c_301, V _a298, V _a299, V _a300, V[] _rest296) => {
MC[] _mc303 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_301, "map", ref _mc303[12], spt_170), "join", ref _mc303[13], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc294[15], ((V)(""))), ((V)("none"))), a_290), (p_291 is var _t304 && Truthy(_t304) ? _t304 : sv_166)) : V.Null);
return default;
}, 3, "", true);
wp_175 = Fn((V _arrowThis313, int _argc305, V x_311, V y_312, V _a309, V _a310, V[] _rest306) => {
return Call(P_58, V.Undef, x_311, y_312, ((V)(GZ_52)));
}, 2, "", true);
wr_176 = Fn((V _arrowThis326, int _argc314, V x0_320, V y0_321, V x1_322, V y1_323, V[] _rest315) => {
V a_324 = default;
V p_325 = default;
a_324 = (_argc314 > 4 ? _rest315[0] : V.Undef);
p_325 = (_argc314 > 5 ? _rest315[1] : V.Undef);
return Call(q_173, V.Undef, Arr(Arr(x0_320, ((V)(GZ_52)), y0_321), Arr(x1_322, ((V)(GZ_52)), y0_321), Arr(x1_322, ((V)(GZ_52)), y1_323), Arr(x0_320, ((V)(GZ_52)), y1_323)), a_324, p_325);
}, 6, "", true);
k0_177 = CallT(P_58, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_52))).Get(2);
kAt_178 = Fn((V _arrowThis335, int _argc327, V x_333, V z_334, V _a331, V _a332, V[] _rest328) => {
Tup c_336 = default;
c_336 = CallT(toC_56, V.Undef, x_333, z_334);
return (GtN(c_336.Get(1), NEAR_168) ? CallT(P0_41, V.Undef, c_336.Get(0), ((V)(0D)), c_336.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
circ_179 = Fn((V _arrowThis346, int _argc337, V x_343, V y_344, V r_345, V _a342, V[] _rest338) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(x_343) - ToNum(r_345)))))).S(" ").V(Call(r2_20, V.Undef, y_344)).S("a").V(Call(r2_20, V.Undef, r_345)).S(" ").V(Call(r2_20, V.Undef, r_345)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * ToNum(r_345)))))).S(" 0a").V(Call(r2_20, V.Undef, r_345)).S(" ").V(Call(r2_20, V.Undef, r_345)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * ToNum(r_345)))))).S(" 0Z").End()));
}, 3, "", true);
props_180 = Arr();
prop_181 = Fn((V _arrowThis356, int _argc347, V x_353, V z_354, V f_355, V _a352, V[] _rest348) => {
MC[] _mc358 = _mc;
V d_357 = default;
d_357 = CallT(toC_56, V.Undef, x_353, z_354).Get(1);
if (GtN(d_357, (NEAR_168 + 0.6))) {
PushC(props_180, ref _mc358[16], Arr(d_357, f_355));
}
return default;
}, 3, "", true);
cam_182 = CallT(fromC_57, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_183 = ((FdLibm.Tan(ToNum(GetC(V_55, "a", ref _ic359[9]))) * 2.4) * 112D);
XM_184 = (ToNum(W_39) / 2D);
wrap_185 = Fn((V _arrowThis367, int _argc360, V v_366, V _a363, V _a364, V _a365, V[] _rest361) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_366, ((V)(XM_184)))) % ToNum(Add(W_39, ((V)((2D * XM_184)))))))), W_39), ((V)((2D * XM_184))))) % ToNum(Add(W_39, ((V)((2D * XM_184)))))) - XM_184)));
}, 1, "", true);
pad_186 = Call(clipP_171, V.Undef, InvokeC(Arr(Arr(((V)((-DW_53))), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)(GZ_52))), Arr(((V)((-DW_53))), ((V)(GZ_52)))), "map", ref _mc380[17], FnTup((V _arrowThis379, int _argc368, V _a370, V _a371, V _a372, V _a373, V[] _rest369) => {
V x_376 = default;
V z_378 = default;
{ V _t374 = ListOf(_a370);
{ V _t375 = GetIdx(_t374, 0D);
x_376 = _t375; }
{ V _t377 = GetIdx(_t374, 1D);
z_378 = _t377; }
}
return CallT(cpt_169, V.Undef, Arr(x_376, z_378, ((V)(0D))));
}, 1, "", true)));
clipId_187 = ((V)("hcDrive"));
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_166), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S((Truthy(lo_167) ? "" : JsStrBuf.Begin().S("<clipPath id=\"").V(clipId_187).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_186, "map", ref _mc380[18], spt_170), "join", ref _mc380[19], ((V)("L")))).S("Z\"/></clipPath>").End())).End())), ref _ic359[10]);
yAt_188 = Fn((V _arrowThis388, int _argc381, V z_387, V _a384, V _a385, V _a386, V[] _rest382) => {
return CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), z_387).Get(1);
}, 1, "", true);
yF_189 = Call(yAt_188, V.Undef, ((V)(26D)));
yT_190 = Call(yAt_188, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-XM_184))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_184)))), Add(yT_190, ((V)(40D))), ((V)("url(#hcSky)"))), sv_166);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[4], _ln[4], ((V)(90D)), ((V)(40D)), ((V)(130D)), ((V)("url(#hcSun)"))), sv_166);
puffs_191 = InvokeC(InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "map", ref _mc380[20], Fn((V _arrowThis402, int _argc389, V _a391, V _a392, V _a393, V _a394, V[] _rest390) => {
V a_397 = default;
V b_399 = default;
V r_401 = default;
{ V _t395 = ListOf(_a391);
{ V _t396 = GetIdx(_t395, 0D);
a_397 = _t396; }
{ V _t398 = GetIdx(_t395, 1D);
b_399 = _t398; }
{ V _t400 = GetIdx(_t395, 2D);
r_401 = _t400; }
}
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(a_397) - ToNum(r_401))).S(" ").V(b_399).S("a").V(r_401).S(" ").V(r_401).S(" 0 1 0 ").N((2D * ToNum(r_401))).S(" 0a").V(r_401).S(" ").V(r_401).S(" 0 1 0 ").N(((-2D) * ToNum(r_401))).S(" 0Z").End()));
}, 1, "", true)), "join", ref _mc380[21], ((V)("")));
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _mc380[22], Fn((V _arrowThis416, int _argc403, V _a405, V _a406, V _a407, V _a408, V[] _rest404) => {
V g_417 = default;
V x_411 = default;
V y_413 = default;
V k_415 = default;
{ V _t409 = ListOf(_a405);
{ V _t410 = GetIdx(_t409, 0D);
x_411 = _t410; }
{ V _t412 = GetIdx(_t409, 1D);
y_413 = _t412; }
{ V _t414 = GetIdx(_t409, 2D);
k_415 = _t414; }
}
g_417 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Call(wrap_185, V.Undef, Add(x_411, ((V)(off_183)))))).S(" ").V(y_413).S(") scale(").V(k_415).S(")").End()))), sv_166);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], ((V)("M-46 20H54")), ((V)("#d5e3ef")), ((V)(9D)), ((V)("round"))), g_417);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], puffs_191, ((V)("#f5f6fa"))), g_417);
return default;
}, 1, "", true));
hills_192 = Fn((V _arrowThis434, int _argc418, V yb_424, V y1_425, V y2_426, V st_427, V[] _rest419) => {
double o_435 = 0;
double x0_436 = 0;
JsStrBuf d_437 = null;
V m1_428 = default;
V d1_429 = default;
V m2_430 = default;
V d2_431 = default;
V yEnd_432 = default;
V a_433 = default;
m1_428 = (_argc418 > 4 ? _rest419[0] : V.Undef);
d1_429 = (_argc418 > 5 ? _rest419[1] : V.Undef);
m2_430 = (_argc418 > 6 ? _rest419[2] : V.Undef);
d2_431 = (_argc418 > 7 ? _rest419[3] : V.Undef);
yEnd_432 = (_argc418 > 8 ? _rest419[4] : V.Undef);
a_433 = (_argc418 > 9 ? _rest419[5] : V.Undef);
o_435 = (ToNum(Add(((V)((off_183 % ToNum(st_427)))), st_427)) % ToNum(st_427));
x0_436 = (((-XM_184) - ToNum(st_427)) + o_435);
d_437 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x0_436)))).S(" ").V(Call(r2_20, V.Undef, yb_424)).End());
{
V x_438 = default;
x_438 = ((V)(x0_436));
while (true) {
if (!(Le(x_438, Add(W_39, ((V)(XM_184)))))) break;
double u_440 = 0;
u_440 = Round((ToNum(x_438) - off_183));
d_437.S("Q").V(Call(r2_20, V.Undef, Add(x_438, ((V)((ToNum(st_427) / 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y1_425) - ((u_440 * ToNum(m1_428)) % ToNum(d1_429))))))).S(" ").V(Call(r2_20, V.Undef, Add(x_438, st_427))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y2_426) - ((u_440 * ToNum(m2_430)) % ToNum(d2_431)))))));
x_438 = Add(x_438, st_427);
}
}
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S(d_437.Str).S("V").V(Call(r2_20, V.Undef, yEnd_432)).S("H").V(Call(r2_20, V.Undef, ((V)(x0_436)))).S("Z").End()))), a_433), sv_166);
return default;
}, 10, "", true);
Call(hills_192, V.Undef, Add(yF_189, ((V)(6D))), ((V)((ToNum(yF_189) - 22D))), ((V)((ToNum(yF_189) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_190, ((V)(10D))), Lit(ref _sh[9], _ln[9], ((V)("#c6e1b6"))));
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _mc380[23], Fn((V _arrowThis452, int _argc441, V _a443, V _a444, V _a445, V _a446, V[] _rest442) => {
V x_453 = default;
V y_454 = default;
V x0_449 = default;
V k_451 = default;
{ V _t447 = ListOf(_a443);
{ V _t448 = GetIdx(_t447, 0D);
x0_449 = _t448; }
{ V _t450 = GetIdx(_t447, 1D);
k_451 = _t450; }
}
x_453 = Call(r2_20, V.Undef, Call(wrap_185, V.Undef, Add(x0_449, ((V)(off_183)))));
y_454 = Add(yF_189, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_453) - (34D * ToNum(k_451)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_454) - (22D * ToNum(k_451))))))).S("L").V(x_453).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_454) - (44D * ToNum(k_451))))))).S("L").V(Add(x_453, ((V)((34D * ToNum(k_451)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_454) - (22D * ToNum(k_451))))))).S("V").V(Call(r2_20, V.Undef, y_454)).S("H").N((ToNum(x_453) - (34D * ToNum(k_451)))).S("Z").End())), ((V)("#c9a596")), ((V)(0.8))), sv_166);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_453) - (40D * ToNum(k_451)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_454) - (18D * ToNum(k_451))))))).S("L").V(x_453).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_454) - (48D * ToNum(k_451))))))).S("L").V(Add(x_453, ((V)((40D * ToNum(k_451)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_454) - (18D * ToNum(k_451))))))).End())), ((V)("none")), ((V)("#a87a6a")), ((V)(3D)), ((V)(0.8))), sv_166);
return default;
}, 1, "", true));
Call(hills_192, V.Undef, Add(yT_190, ((V)(8D))), ((V)((ToNum(yT_190) - 18D))), ((V)((ToNum(yT_190) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_190, ((V)(26D))), Lit(ref _sh[12], _ln[12], ((V)("#3f9e37")), ((V)("#4b3b22")), ((V)(2.2)), ((V)("round"))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-XM_184))), Call(r2_20, V.Undef, yT_190), Add(W_39, ((V)((2D * XM_184)))), H_40, ((V)("url(#hcLawn)"))), sv_166);
if (!(Truthy(lo_167))) {
{
double i_455 = 0;
i_455 = (-30D);
while (true) {
if (!((i_455 <= 30D))) break;
double x0_457 = 0;
x0_457 = (i_455 * 0.9);
Call(q_173, V.Undef, Arr(Arr(((V)(x0_457)), ((V)((-9D)))), Arr(((V)((x0_457 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_457 + 0.45))), ((V)(GZ_52))), Arr(((V)(x0_457)), ((V)(GZ_52)))), Lit(ref _sh[14], _ln[14], ((V)("#ffffff")), ((V)(0.06))));
i_455++;
}
}
}
Call(q_173, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_52))), Arr(((V)(3.5)), ((V)(GZ_52))), Arr(((V)(3.5)), ((V)((GZ_52 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_52 - 0.5))))), Lit(ref _sh[15], _ln[15], ((V)("url(#hcAO)"))));
Call(q_173, V.Undef, Arr(Arr(((V)((-DW_53))), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)(GZ_52))), Arr(((V)((-DW_53))), ((V)(GZ_52)))), Lit(ref _sh[16], _ln[16], ((V)("url(#hcCon)"))));
if (!(Truthy(lo_167))) {
double y0_458 = 0;
y0_458 = (ToNum(InvokeSpread(GV("Math", ref _ic359[11]), "min", new ArrBuilder().Spread(InvokeC(pad_186, "map", ref _mc380[24], Fn((V _arrowThis466, int _argc459, V c_465, V _a462, V _a463, V _a464, V[] _rest460) => {
return CallT(P0_41, V.Undef, GetI(c_465, 0), GetI(c_465, 1), GetI(c_465, 2)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], ((V)((-XM_184))), Call(r2_20, V.Undef, ((V)(y0_458))), Add(W_39, ((V)((2D * XM_184)))), Call(r2_20, V.Undef, ((V)((ToNum(H_40) - y0_458)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)(JsStrBuf.Begin().S("url(#").V(clipId_187).S(")").End())), ((V)(0.9))), sv_166);
}
Call(q_173, V.Undef, Arr(Arr(((V)((-DW_53))), ((V)((-1D)))), Arr(((V)(((-DW_53) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_53) + 0.06))), ((V)(GZ_52))), Arr(((V)((-DW_53))), ((V)(GZ_52)))), Lit(ref _sh[18], _ln[18], ((V)("#b8b0a2"))));
Call(q_173, V.Undef, Arr(Arr(((V)((DW_53 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)(GZ_52))), Arr(((V)((DW_53 - 0.06))), ((V)(GZ_52)))), Lit(ref _sh[19], _ln[19], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc380[25], Fn((V _arrowThis474, int _argc467, V z_473, V _a470, V _a471, V _a472, V[] _rest468) => {
Call(ln_174, V.Undef, Arr(Arr(((V)((-DW_53))), z_473), Arr(((V)(DW_53)), z_473)), Lit(ref _sh[20], _ln[20], ((V)("#a89e90")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_178, V.Undef, ((V)(0D)), z_473))) / 100D))), ((V)(0.5)), ((V)(3D))))));
if (!(Truthy(lo_167))) {
Call(ln_174, V.Undef, Arr(Arr(((V)((-DW_53))), Add(z_473, ((V)(0.03)))), Arr(((V)(DW_53)), Add(z_473, ((V)(0.03))))), Lit(ref _sh[21], _ln[21], ((V)("#f4f0ea")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_178, V.Undef, ((V)(0D)), z_473))) / 100D))), ((V)(0.4)), ((V)(2.4)))), ((V)(0.8))));
}
return default;
}, 1, "", true));
if (!(Truthy(lo_167))) {
Call(ln_174, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_52)))), Lit(ref _sh[22], _ln[22], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
}
if (!(Truthy(lo_167))) {
Call(ln_174, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[23], _ln[23], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_174, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[24], _ln[24], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
}
if (!(Truthy(lo_167))) {
Tup p_475 = default;
V k_476 = default;
p_475 = CallT(P_58, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_476 = p_475.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_20, V.Undef, p_475.Get(0)), Call(r2_20, V.Undef, p_475.Get(1)), Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_476))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_476))))), ((V)("#5a5450")), ((V)(0.22)), ((V)("url(#hcBlur)"))), sv_166);
}
if (!(Truthy(lo_167))) {
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _mc380[26], Fn((V _arrowThis492, int _argc477, V _a479, V _a480, V _a481, V _a482, V[] _rest478) => {
Tup p_493 = default;
double k_494 = 0;
V x_485 = default;
V z_487 = default;
V c_489 = default;
V r_491 = default;
{ V _t483 = ListOf(_a479);
{ V _t484 = GetIdx(_t483, 0D);
x_485 = _t484; }
{ V _t486 = GetIdx(_t483, 1D);
z_487 = _t486; }
{ V _t488 = GetIdx(_t483, 2D);
c_489 = _t488; }
{ V _t490 = GetIdx(_t483, 3D);
r_491 = _t490; }
}
if (LtN(CallT(toC_56, V.Undef, x_485, z_487).Get(1), (NEAR_168 + 0.4))) {
return default;
}
p_493 = CallT(P_58, V.Undef, x_485, ((V)(0D)), z_487);
k_494 = (ToNum(p_493.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_489, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_493.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_493.Get(1))).S(") rotate(").V(r_491).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_494 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_494 * 0.7))))).S(")").End()))), sv_166);
return default;
}, 1, "", true));
}
pa_193 = Lit(ref _sh[27], _ln[27], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_174, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_48 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_48 - 0.02))))), pa_193);
Call(ln_174, V.Undef, Arr(Arr(((V)(((-DW_53) + 0.08))), ((V)(BZ_48))), Arr(((V)((DW_53 - 0.08))), ((V)(BZ_48)))), pa_193);
{
V pts_495 = default;
V p2_496 = default;
pts_495 = Arr();
{
double i_497 = 0;
i_497 = 0D;
while (true) {
if (!((i_497 <= 24D))) break;
double a_499 = 0;
a_499 = ((System.Math.PI * i_497) / 24D);
PushC(pts_495, ref _mc380[27], Arr(((V)((FdLibm.Cos(a_499) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_499) * 0.9))))));
i_497++;
}
}
Call(ln_174, V.Undef, pts_495, pa_193);
p2_496 = Arr();
{
double i_500 = 0;
i_500 = 0D;
while (true) {
if (!((i_500 <= 24D))) break;
double a_502 = 0;
a_502 = ((System.Math.PI * i_500) / 24D);
PushC(p2_496, ref _mc380[28], Arr(((V)((FdLibm.Cos(a_502) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_502) * 0.9))))));
i_500++;
}
}
Call(ln_174, V.Undef, p2_496, Object_assign(NewObj(0).V, pa_193, Lit(ref _sh[28], _ln[28], ((V)("5 6")), ((V)(0.6)))));
}
{
V pts_503 = default;
double R_504 = 0;
pts_503 = Arr();
R_504 = 3.6;
PushC(pts_503, ref _mc380[29], Arr(((V)((-R_504))), ((V)(BZ_48))));
{
double i_505 = 0;
i_505 = 0D;
while (true) {
if (!((i_505 <= 48D))) break;
double a_507 = 0;
a_507 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_505) / 48D));
PushC(pts_503, ref _mc380[30], Arr(((V)((FdLibm.Sin(a_507) * R_504))), ((V)((RZ_47 - (FdLibm.Cos(a_507) * R_504))))));
i_505++;
}
}
PushC(pts_503, ref _mc380[31], Arr(((V)(R_504)), ((V)(BZ_48))));
Call(ln_174, V.Undef, pts_503, pa_193);
}
fence_194 = Fn((V _arrowThis518, int _argc508, V x0_514, V z0_515, V x1_516, V z1_517, V[] _rest509) => {
double n_519 = 0;
n_519 = Max(1D, Round((Hypot((ToNum(x1_516) - ToNum(x0_514)), (ToNum(z1_517) - ToNum(z0_515))) / 2D)));
{
double i_520 = 0;
i_520 = 0D;
while (true) {
if (!((i_520 < n_519))) break;
V ax_522 = default;
V az_523 = default;
V bx_524 = default;
V bz_525 = default;
ax_522 = Add(x0_514, ((V)((((ToNum(x1_516) - ToNum(x0_514)) * i_520) / n_519))));
az_523 = Add(z0_515, ((V)((((ToNum(z1_517) - ToNum(z0_515)) * i_520) / n_519))));
bx_524 = Add(x0_514, ((V)((((ToNum(x1_516) - ToNum(x0_514)) * (i_520 + 1D)) / n_519))));
bz_525 = Add(z0_515, ((V)((((ToNum(z1_517) - ToNum(z0_515)) * (i_520 + 1D)) / n_519))));
Call(prop_181, V.Undef, ((V)((ToNum(Add(ax_522, bx_524)) / 2D))), ((V)((ToNum(Add(az_523, bz_525)) / 2D))), Fn((V _arrowThis532, int _argc526, V _a528, V _a529, V _a530, V _a531, V[] _rest527) => {
double m_533 = 0;
V g_534 = default;
Call(q_173, V.Undef, Arr(Arr(ax_522, az_523, ((V)(0D))), Arr(bx_524, bz_525, ((V)(0D))), Arr(bx_524, bz_525, ((V)(1.7))), Arr(ax_522, az_523, ((V)(1.7)))), Lit(ref _sh[29], _ln[29], ((V)("#ecdcbc"))));
m_533 = (Truthy(lo_167) ? (-1D) : Round((Hypot((ToNum(bx_524) - ToNum(ax_522)), (ToNum(bz_525) - ToNum(az_523))) / 0.36)));
g_534 = (Truthy(lo_167) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)("#6e5236")), ((V)(1D))), sv_166));
{
double j_535 = 0;
j_535 = 0D;
while (true) {
if (!((j_535 <= m_533))) break;
V x_537 = default;
V z_538 = default;
x_537 = Add(ax_522, ((V)((((ToNum(bx_524) - ToNum(ax_522)) * j_535) / m_533))));
z_538 = Add(az_523, ((V)((((ToNum(bz_525) - ToNum(az_523)) * j_535) / m_533))));
Call(ln_174, V.Undef, Arr(Arr(x_537, z_538, ((V)(0D))), Arr(x_537, z_538, ((V)(1.72)))), NewObj(0).V, g_534);
j_535++;
}
}
Call(ln_174, V.Undef, Arr(Arr(ax_522, az_523, ((V)(1.3))), Arr(bx_524, bz_525, ((V)(1.3)))), Lit(ref _sh[31], _ln[31], ((V)("#d8bf94")), ((V)(2.4))));
Call(ln_174, V.Undef, Arr(Arr(ax_522, az_523, ((V)(0.45))), Arr(bx_524, bz_525, ((V)(0.45)))), Lit(ref _sh[32], _ln[32], ((V)("#d8bf94")), ((V)(2.4))));
Call(ln_174, V.Undef, Arr(Arr(ax_522, az_523, ((V)(1.7))), Arr(bx_524, bz_525, ((V)(1.7)))), Lit(ref _sh[33], _ln[33], ((V)("#6e5236")), ((V)(1.6))));
return default;
}, 0, "", true));
i_520++;
}
}
return default;
}, 4, "", true);
Call(fence_194, V.Undef, ((V)((-16D))), ((V)((GZ_52 + 0.4))), ((V)((-7D))), ((V)((GZ_52 + 0.4))));
Call(fence_194, V.Undef, ((V)(3.5)), ((V)((GZ_52 + 0.4))), ((V)(16D)), ((V)((GZ_52 + 0.4))));
Call(fence_194, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_52 + 0.4))));
Call(fence_194, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_52 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_52 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_52 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_52 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_52 + 1.6))), ((V)(0.95)))), "forEach", ref _mc380[32], Fn((V _arrowThis552, int _argc539, V _a541, V _a542, V _a543, V _a544, V[] _rest540) => {
V x_547 = default;
V z_549 = default;
V kk_551 = default;
{ V _t545 = ListOf(_a541);
{ V _t546 = GetIdx(_t545, 0D);
x_547 = _t546; }
{ V _t548 = GetIdx(_t545, 1D);
z_549 = _t548; }
{ V _t550 = GetIdx(_t545, 2D);
kk_551 = _t550; }
}
return Call(prop_181, V.Undef, x_547, z_549, Fn((V _arrowThis559, int _argc553, V _a555, V _a556, V _a557, V _a558, V[] _rest554) => {
IC[] _ic562 = _ic;
Tup p_560 = default;
double k_561 = 0;
p_560 = CallT(P_58, V.Undef, x_547, ((V)(0D)), z_549);
k_561 = (ToNum(p_560.Get(2)) * ToNum(kk_551));
Invoke(GetC(YG_16, "ST", ref _ic562[14]), "tree", sv_166, p_560.Get(0), p_560.Get(1), ((V)(((4.1 * k_561) / 140D))), GetC(GetC(YG_16, "ST", ref _ic562[12]), "LIVE", ref _ic562[13]), ((V)(Round(((ToNum(x_547) * 9D) + 200D)))), GetIdx(Arr(((V)("white")), ((V)("apple")), ((V)("pink")), ((V)("white"))), (Round(System.Math.Abs(ToNum(x_547))) % 4D)));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_181, V.Undef, ((V)((-1.75))), ((V)(GZ_52)), Fn((V _arrowThis569, int _argc563, V _a565, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc585 = _mc;
InvokeC(Arr(Arr(((V)(3.5)), ((V)(1D))), Arr(((V)((-7D))), ((V)((-1D))))), "forEach", ref _mc585[33], Fn((V _arrowThis581, int _argc570, V _a572, V _a573, V _a574, V _a575, V[] _rest571) => {
V g_582 = default;
V x_578 = default;
V sd_580 = default;
{ V _t576 = ListOf(_a572);
{ V _t577 = GetIdx(_t576, 0D);
x_578 = _t577; }
{ V _t579 = GetIdx(_t576, 1D);
sd_580 = _t579; }
}
if ((((ToNum(cam_182.Get(0)) - ToNum(x_578)) * ToNum(sd_580)) <= 0.05)) {
return default;
}
Call(q_173, V.Undef, Arr(Arr(x_578, ((V)(GZ_52)), ((V)(0D))), Arr(x_578, ((V)((GZ_52 + 6.4))), ((V)(0D))), Arr(x_578, ((V)((GZ_52 + 6.4))), ((V)(2.75))), Arr(x_578, ((V)((GZ_52 + 3.2))), ((V)(4.1))), Arr(x_578, ((V)(GZ_52)), ((V)(2.75)))), Lit(ref _sh[34], _ln[34], ((V)("#eadcc4"))));
g_582 = (Truthy(lo_167) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[35], _ln[35], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_166));
if (Truthy(g_582)) {
{
double y_583 = 0;
y_583 = 0.25;
while (true) {
if (!((y_583 < 2.7))) break;
Call(ln_174, V.Undef, Arr(Arr(x_578, ((V)(GZ_52)), ((V)(y_583))), Arr(x_578, ((V)((GZ_52 + 6.4))), ((V)(y_583)))), NewObj(0).V, g_582);
y_583 = (y_583 + 0.24);
}
}
}
Call(q_173, V.Undef, Arr(Arr(x_578, ((V)(GZ_52)), ((V)(0D))), Arr(x_578, ((V)((GZ_52 + 6.4))), ((V)(0D))), Arr(x_578, ((V)((GZ_52 + 6.4))), ((V)(0.16))), Arr(x_578, ((V)(GZ_52)), ((V)(0.16)))), Lit(ref _sh[36], _ln[36], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_173, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(2.75)))), Lit(ref _sh[37], _ln[37], ((V)("url(#hcWall)")), ((V)("#4b3b22")), ((V)(1.6))));
if (!(Truthy(lo_167))) {
V g_586 = default;
g_586 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_166);
{
double y_587 = 0;
y_587 = 0.25;
while (true) {
if (!((y_587 < 2.7))) break;
Call(ln_174, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(y_587))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(y_587)))), NewObj(0).V, g_586);
y_587 = (y_587 + 0.24);
}
}
}
Call(q_173, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(0.16)))), Lit(ref _sh[39], _ln[39], ((V)("#bdb3a6"))));
Call(q_173, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_52 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_52 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_52 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_52 + 3.2))), ((V)(4.1)))), Lit(ref _sh[40], _ln[40], ((V)("url(#hcRoof)")), ((V)("#4b3b22")), ((V)(1.6)), ((V)("round"))));
if (!(Truthy(lo_167))) {
V g_589 = default;
g_589 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[41], _ln[41], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_166);
{
double f_590 = 0;
f_590 = 0.14;
while (true) {
if (!((f_590 < 1D))) break;
Call(ln_174, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_52 - 0.15) + (3.35 * f_590)))), ((V)((2.72 + (1.38 * f_590))))), Arr(((V)(3.6)), ((V)(((GZ_52 - 0.15) + (3.35 * f_590)))), ((V)((2.72 + (1.38 * f_590)))))), NewObj(0).V, g_589);
f_590 = (f_590 + 0.16);
}
}
}
Call(ln_174, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_52 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_52 + 3.2))), ((V)(4.1)))), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_174, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_52 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_52 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_174, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_52 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_52 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(q_173, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_52)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_52)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_52)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_52)), ((V)(2.76)))), Lit(ref _sh[45], _ln[45], ((V)("#e7e2d8"))));
Call(wr_176, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[46], _ln[46], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_173, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_52)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_52)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_52)), ((V)(4.05)))), Lit(ref _sh[47], _ln[47], ((V)("#f6eedf")), ((V)("#4b3b22")), ((V)(1.4))));
{
Tup a_592 = default;
Tup b_593 = default;
Tup c_594 = default;
a_592 = CallT(wp_175, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_593 = CallT(wp_175, V.Undef, ((V)(0D)), ((V)(4.2)));
c_594 = CallT(wp_175, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_592.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_592.Get(1))).S("L").V(Call(r2_20, V.Undef, b_593.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_593.Get(1))).S("L").V(Call(r2_20, V.Undef, c_594.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_594.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_166);
}
if (!(Truthy(lo_167))) {
Tup v_595 = default;
v_595 = CallT(wp_175, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[49], _ln[49], Call(r2_20, V.Undef, v_595.Get(0)), Call(r2_20, V.Undef, v_595.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_177))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_166);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_595.Get(0)) - (0.16 * ToNum(k0_177))))))).S(" ").V(Call(r2_20, V.Undef, v_595.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_595.Get(0), ((V)((0.16 * ToNum(k0_177))))))).S("M").V(Call(r2_20, V.Undef, v_595.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_595.Get(1)) - (0.16 * ToNum(k0_177))))))).S("V").V(Call(r2_20, V.Undef, Add(v_595.Get(1), ((V)((0.16 * ToNum(k0_177))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_166);
}
Call(wr_176, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[51], _ln[51], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_176, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[52], _ln[52], ((V)("#e6dccb"))));
Call(wr_176, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[53], _ln[53], ((V)("url(#hcDoor)"))));
{
double r_596 = 0;
r_596 = 0D;
while (true) {
if (!((r_596 < 4D))) break;
double y0_598 = 0;
double y1_599 = 0;
y0_598 = (r_596 * 0.53);
y1_599 = (y0_598 + 0.53);
if (Truthy((lo_167 is var _t600 && !Truthy(_t600) ? _t600 : ((r_596 < 3D) ? V.True : V.False)))) {
goto _cont597;
}
if (!(Truthy(lo_167))) {
Call(ln_174, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_52)), ((V)(y1_599))), Arr(((V)(1.25)), ((V)(GZ_52)), ((V)(y1_599)))), Lit(ref _sh[54], _ln[54], ((V)("#d3c8b4")), ((V)(1.2))));
}
{
double c_601 = 0;
c_601 = 0D;
while (true) {
if (!((c_601 < 4D))) break;
double x0_603 = 0;
x0_603 = ((-1.18) + (c_601 * 0.6));
if ((r_596 == 3D)) {
Call(wr_176, V.Undef, ((V)((x0_603 + 0.05))), ((V)((y0_598 + 0.14))), ((V)((x0_603 + 0.5))), ((V)((y0_598 + 0.42))), Lit(ref _sh[55], _ln[55], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_176, V.Undef, ((V)((x0_603 + 0.05))), ((V)((y0_598 + 0.1))), ((V)((x0_603 + 0.5))), ((V)((y0_598 + 0.42))), Lit(ref _sh[56], _ln[56], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_601++;
}
}
_cont597: ;
r_596++;
}
}
if (!(Truthy(lo_167))) {
Call(wr_176, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[57], _ln[57], ((V)("#9a9488")), ((V)(1D))));
}
Call(wr_176, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[58], _ln[58], ((V)("#7fa3c4"))));
Call(wr_176, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[59], _ln[59], ((V)("#8fb2d2"))));
Call(wr_176, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[60], _ln[60], ((V)("url(#hcGlass)"))));
{
Tup k_604 = default;
k_604 = CallT(wp_175, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[61], _ln[61], Call(r2_20, V.Undef, k_604.Get(0)), Call(r2_20, V.Undef, k_604.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_166);
}
Call(wr_176, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[62], _ln[62], ((V)("#ffffff"))));
Call(wr_176, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[63], _ln[63], ((V)("url(#hcGlass)"))));
Call(ln_174, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_52)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_52)), ((V)(1.98)))), Lit(ref _sh[64], _ln[64], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_174, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_52)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_52)), ((V)(1.5)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_176, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[66], _ln[66], ((V)("#6f8fb0"))));
Call(wr_176, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[67], _ln[67], ((V)("#6f8fb0"))));
Call(wr_176, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[68], _ln[68], ((V)("#a8764a"))));
if (!(Truthy(lo_167))) {
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc585[34], Fn((V _arrowThis616, int _argc605, V _a607, V _a608, V _a609, V _a610, V[] _rest606) => {
Tup p_617 = default;
V x_613 = default;
V col_615 = default;
{ V _t611 = ListOf(_a607);
{ V _t612 = GetIdx(_t611, 0D);
x_613 = _t612; }
{ V _t614 = GetIdx(_t611, 1D);
col_615 = _t614; }
}
p_617 = CallT(wp_175, V.Undef, x_613, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[69], _ln[69], Call(r2_20, V.Undef, p_617.Get(0)), Call(r2_20, V.Undef, p_617.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_166);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], Call(r2_20, V.Undef, p_617.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_617.Get(1)) - 1.5)))), ((V)(1.7)), col_615), sv_166);
return default;
}, 1, "", true));
}
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc585[35], Fn((V _arrowThis625, int _argc618, V x_624, V _a621, V _a622, V _a623, V[] _rest619) => {
Tup p_626 = default;
p_626 = CallT(wp_175, V.Undef, x_624, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[71], _ln[71], Call(r2_20, V.Undef, ((V)((ToNum(p_626.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_626.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_166);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], Call(r2_20, V.Undef, ((V)((ToNum(p_626.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_626.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_166);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc380[38], Fn((V _arrowThis634, int _argc627, V x_633, V _a630, V _a631, V _a632, V[] _rest628) => {
return Call(prop_181, V.Undef, x_633, ((V)((GZ_52 - 0.25))), Fn((V _arrowThis641, int _argc635, V _a637, V _a638, V _a639, V _a640, V[] _rest636) => {
MC[] _mc658 = _mc;
Tup p_642 = default;
V k_643 = default;
p_642 = CallT(P_58, V.Undef, x_633, ((V)(0D)), ((V)((GZ_52 - 0.25))));
k_643 = p_642.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_642.Get(0)) - (0.16 * ToNum(k_643))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_642.Get(1)) - (0.3 * ToNum(k_643))))))).S("L").V(Call(r2_20, V.Undef, Add(p_642.Get(0), ((V)((0.16 * ToNum(k_643))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_642.Get(1)) - (0.3 * ToNum(k_643))))))).S("L").V(Call(r2_20, V.Undef, Add(p_642.Get(0), ((V)((0.12 * ToNum(k_643))))))).S(" ").V(Call(r2_20, V.Undef, p_642.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_642.Get(0)) - (0.12 * ToNum(k_643))))))).S(" ").V(Call(r2_20, V.Undef, p_642.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_166);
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
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[74], _ln[74], Call(r2_20, V.Undef, Add(p_642.Get(0), ((V)((ToNum(a_652) * ToNum(k_643)))))), Call(r2_20, V.Undef, Add(p_642.Get(1), ((V)((ToNum(b_654) * ToNum(k_643)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_656) * ToNum(k_643))))), ((V)("#58a64a"))), sv_166);
}, 1, "", true));
if (!(Truthy(lo_167))) {
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc658[37], Fn((V _arrowThis671, int _argc659, V _a661, V i_665, V _a663, V _a664, V[] _rest660) => {
V a_668 = default;
V b_670 = default;
{ V _t666 = ListOf(_a661);
{ V _t667 = GetIdx(_t666, 0D);
a_668 = _t667; }
{ V _t669 = GetIdx(_t666, 1D);
b_670 = _t669; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[75], _ln[75], Call(r2_20, V.Undef, Add(p_642.Get(0), ((V)((ToNum(a_668) * ToNum(k_643)))))), Call(r2_20, V.Undef, Add(p_642.Get(1), ((V)((ToNum(b_670) * ToNum(k_643)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_643))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_665)), sv_166);
}, 2, "", true));
}
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _mc380[46], Fn((V _arrowThis683, int _argc672, V _a674, V _a675, V _a676, V _a677, V[] _rest673) => {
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
Call(prop_181, V.Undef, ((V)(x2_686)), ((V)((GZ_52 - 0.35))), Fn((V _arrowThis693, int _argc687, V _a689, V _a690, V _a691, V _a692, V[] _rest688) => {
MC[] _mc712 = _mc;
IC[] _ic713 = _ic;
Tup p_694 = default;
V k_695 = default;
V g_696 = default;
V HB_697 = default;
p_694 = CallT(P_58, V.Undef, ((V)(x2_686)), ((V)(0D)), ((V)((GZ_52 - 0.35))));
k_695 = p_694.Get(2);
g_696 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_166);
HB_697 = Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28))));
if (!(Truthy(lo_167))) {
InvokeC(GetC(YG_16, "ST", ref _ic713[15]), "P", ref _mc712[41], g_696, InvokeC(InvokeC(HB_697, "map", ref _mc712[39], Fn((V _arrowThis711, int _argc698, V _a700, V _a701, V _a702, V _a703, V[] _rest699) => {
V a_706 = default;
V b_708 = default;
V r_710 = default;
{ V _t704 = ListOf(_a700);
{ V _t705 = GetIdx(_t704, 0D);
a_706 = _t705; }
{ V _t707 = GetIdx(_t704, 1D);
b_708 = _t707; }
{ V _t709 = GetIdx(_t704, 2D);
r_710 = _t709; }
}
return Call(circ_179, V.Undef, Add(p_694.Get(0), ((V)((ToNum(a_706) * ToNum(k_695))))), Add(p_694.Get(1), ((V)((ToNum(b_708) * ToNum(k_695))))), ((V)(((ToNum(r_710) * ToNum(k_695)) + 1.4))));
}, 1, "", true)), "join", ref _mc712[40], ((V)(""))), ((V)("#4b3b22")));
}
InvokeC(GetC(YG_16, "ST", ref _ic713[16]), "P", ref _mc712[44], g_696, InvokeC(InvokeC(HB_697, "map", ref _mc712[42], Fn((V _arrowThis727, int _argc714, V _a716, V _a717, V _a718, V _a719, V[] _rest715) => {
V a_722 = default;
V b_724 = default;
V r_726 = default;
{ V _t720 = ListOf(_a716);
{ V _t721 = GetIdx(_t720, 0D);
a_722 = _t721; }
{ V _t723 = GetIdx(_t720, 1D);
b_724 = _t723; }
{ V _t725 = GetIdx(_t720, 2D);
r_726 = _t725; }
}
return Call(circ_179, V.Undef, Add(p_694.Get(0), ((V)((ToNum(a_722) * ToNum(k_695))))), Add(p_694.Get(1), ((V)((ToNum(b_724) * ToNum(k_695))))), ((V)((ToNum(r_726) * ToNum(k_695)))));
}, 1, "", true)), "join", ref _mc712[43], ((V)(""))), ((V)("#3f9e37")));
if (!(Truthy(lo_167))) {
InvokeC(GetC(YG_16, "ST", ref _ic713[17]), "P", ref _mc712[45], g_696, Add(Call(circ_179, V.Undef, ((V)((ToNum(p_694.Get(0)) - (0.02 * ToNum(k_695))))), ((V)((ToNum(p_694.Get(1)) - (0.52 * ToNum(k_695))))), ((V)((0.2 * ToNum(k_695))))), Call(circ_179, V.Undef, ((V)((ToNum(p_694.Get(0)) - (0.28 * ToNum(k_695))))), ((V)((ToNum(p_694.Get(1)) - (0.4 * ToNum(k_695))))), ((V)((0.15 * ToNum(k_695)))))), ((V)("#6cc24f")));
}
return default;
}, 0, "", true));
x_684 = (x_684 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _mc380[47], Fn((V _arrowThis739, int _argc728, V _a730, V _a731, V _a732, V _a733, V[] _rest729) => {
V tx_736 = default;
V tz_738 = default;
{ V _t734 = ListOf(_a730);
{ V _t735 = GetIdx(_t734, 0D);
tx_736 = _t735; }
{ V _t737 = GetIdx(_t734, 1D);
tz_738 = _t737; }
}
return Call(prop_181, V.Undef, tx_736, tz_738, Fn((V _arrowThis746, int _argc740, V _a742, V _a743, V _a744, V _a745, V[] _rest741) => {
IC[] _ic749 = _ic;
Tup p_747 = default;
V k_748 = default;
p_747 = CallT(P_58, V.Undef, tx_736, ((V)(0D)), tz_738);
k_748 = p_747.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], Call(r2_20, V.Undef, ((V)((ToNum(p_747.Get(0)) - (0.4 * ToNum(k_748)))))), Call(r2_20, V.Undef, Add(p_747.Get(1), ((V)((0.05 * ToNum(k_748)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_748))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_748))))), ((V)("#2a4a20")), ((V)(0.25))), sv_166);
Invoke(GetC(YG_16, "ST", ref _ic749[20]), "tree", sv_166, p_747.Get(0), p_747.Get(1), ((V)(((3.6 * ToNum(k_748)) / 140D))), GetC(GetC(YG_16, "ST", ref _ic749[18]), "LIVE", ref _ic749[19]), ((V)(Round((((ToNum(tx_736) * 7D) + (ToNum(tz_738) * 3D)) + 300D)))), GetIdx(Arr(((V)("apple")), ((V)("white")), ((V)("pink"))), (Round(System.Math.Abs(ToNum(Add(tx_736, tz_738)))) % 3D)));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _mc380[52], Fn((V _arrowThis762, int _argc750, V _a752, V i_756, V _a754, V _a755, V[] _rest751) => {
V x_759 = default;
V z_761 = default;
{ V _t757 = ListOf(_a752);
{ V _t758 = GetIdx(_t757, 0D);
x_759 = _t758; }
{ V _t760 = GetIdx(_t757, 1D);
z_761 = _t760; }
}
return Call(prop_181, V.Undef, x_759, z_761, Fn((V _arrowThis769, int _argc763, V _a765, V _a766, V _a767, V _a768, V[] _rest764) => {
MC[] _mc779 = _mc;
Tup p_770 = default;
V k_771 = default;
V st_772 = default;
V fl_773 = default;
p_770 = CallT(P_58, V.Undef, x_759, ((V)(0D)), z_761);
k_771 = p_770.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[77], _ln[77], Call(r2_20, V.Undef, p_770.Get(0)), Call(r2_20, V.Undef, p_770.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_771))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_771))))), ((V)("#8a5a34")), ((V)(0.85))), sv_166);
st_772 = Arr();
fl_773 = NewObj(0).V;
{
double j_774 = 0;
j_774 = 0D;
while (true) {
if (!((j_774 < 7D))) break;
double a_776 = 0;
V c_777 = default;
double h_778 = 0;
a_776 = ((-0.55) + (j_774 * 0.18));
c_777 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_756, ((V)(j_774)))) % 4D));
h_778 = ((System.Math.Abs(FdLibm.Sin((j_774 * 1.7))) * 0.1) * ToNum(k_771));
PushC(st_772, ref _mc779[48], Call(circ_179, V.Undef, Add(p_770.Get(0), ((V)((a_776 * ToNum(k_771))))), ((V)(((ToNum(p_770.Get(1)) - (0.12 * ToNum(k_771))) - h_778))), ((V)((0.07 * ToNum(k_771))))));
PushC(SetK(fl_773, c_777, (GetK(fl_773, c_777) is var _t780 && Truthy(_t780) ? _t780 : Arr())), ref _mc779[49], Call(circ_179, V.Undef, Add(p_770.Get(0), ((V)((a_776 * ToNum(k_771))))), ((V)(((ToNum(p_770.Get(1)) - (0.2 * ToNum(k_771))) - h_778))), ((V)((0.055 * ToNum(k_771))))));
j_774++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[78], _ln[78], InvokeC(st_772, "join", ref _mc779[50], ((V)(""))), ((V)("#58a64a"))), sv_166);
{
foreach (V _k781 in ForInKeys(fl_773)) {
V c_782 = default;
c_782 = _k781;
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], InvokeC(GetK(fl_773, c_782), "join", ref _mc779[51], ((V)(""))), c_782), sv_166);
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_181, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis789, int _argc783, V _a785, V _a786, V _a787, V _a788, V[] _rest784) => {
Tup p_790 = default;
V k_791 = default;
V b_792 = default;
p_790 = CallT(P_58, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_791 = p_790.Get(2);
b_792 = Fn((V _arrowThis801, int _argc793, V dx_799, V dy_800, V _a797, V _a798, V[] _rest794) => {
V cx_802 = default;
V cy_803 = default;
double r_804 = 0;
cx_802 = Add(p_790.Get(0), ((V)((ToNum(dx_799) * ToNum(k_791)))));
cy_803 = Add(p_790.Get(1), ((V)((ToNum(dy_800) * ToNum(k_791)))));
r_804 = (0.12 * ToNum(k_791));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[80], _ln[80], Call(r2_20, V.Undef, cx_802), Call(r2_20, V.Undef, cy_803), Call(r2_20, V.Undef, ((V)(r_804))), ((V)("url(#hcBall)"))), sv_166);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_802) - r_804))))).S(" ").V(Call(r2_20, V.Undef, cy_803)).S("H").V(Call(r2_20, V.Undef, Add(cx_802, ((V)(r_804))))).S("M").V(Call(r2_20, V.Undef, cx_802)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_803) - r_804))))).S("V").V(Call(r2_20, V.Undef, Add(cy_803, ((V)(r_804))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_166);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, ((V)((ToNum(p_790.Get(0)) - (0.1 * ToNum(k_791)))))), Call(r2_20, V.Undef, p_790.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_791))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_791))))), ((V)("#2a4a20")), ((V)(0.25))), sv_166);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_790.Get(0)) - (0.3 * ToNum(k_791))))))).S(" ").V(Call(r2_20, V.Undef, p_790.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_790.Get(1)) - (0.55 * ToNum(k_791))))))).S("M").V(Call(r2_20, V.Undef, Add(p_790.Get(0), ((V)((0.3 * ToNum(k_791))))))).S(" ").V(Call(r2_20, V.Undef, p_790.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_790.Get(1)) - (0.55 * ToNum(k_791))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_790.Get(0)) - (0.32 * ToNum(k_791))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_790.Get(1)) - (0.3 * ToNum(k_791))))))).S("H").V(Call(r2_20, V.Undef, Add(p_790.Get(0), ((V)((0.32 * ToNum(k_791))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_790.Get(0)) - (0.32 * ToNum(k_791))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_790.Get(1)) - (0.55 * ToNum(k_791))))))).S("H").V(Call(r2_20, V.Undef, Add(p_790.Get(0), ((V)((0.32 * ToNum(k_791))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_166);
Call(b_792, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_792, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_792, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_181, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis811, int _argc805, V _a807, V _a808, V _a809, V _a810, V[] _rest806) => {
Tup p_812 = default;
V k_813 = default;
p_812 = CallT(P_58, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_813 = p_812.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[84], _ln[84], Call(r2_20, V.Undef, p_812.Get(0)), Call(r2_20, V.Undef, p_812.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_813))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_813))))), ((V)("#2a4a20")), ((V)(0.22))), sv_166);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_812.Get(0)) - (0.28 * ToNum(k_813))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_812.Get(1)) - (0.02 * ToNum(k_813))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_812.Get(0)) - (0.1 * ToNum(k_813))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_812.Get(1)) - (0.1 * ToNum(k_813))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_812.Get(0), ((V)((0.02 * ToNum(k_813))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_812.Get(1)) - (0.04 * ToNum(k_813))))))).S("L").V(Call(r2_20, V.Undef, Add(p_812.Get(0), ((V)((0.06 * ToNum(k_813))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_812.Get(1), ((V)((0.02 * ToNum(k_813))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_812.Get(0)) - (0.3 * ToNum(k_813))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_812.Get(1), ((V)((0.04 * ToNum(k_813))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_166);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[86], _ln[86], Call(r2_20, V.Undef, Add(p_812.Get(0), ((V)((0.1 * ToNum(k_813)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_812.Get(1)) - (0.24 * ToNum(k_813)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_813))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_813))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_166);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[87], _ln[87], Call(r2_20, V.Undef, Add(p_812.Get(0), ((V)((0.11 * ToNum(k_813)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_812.Get(1)) - (0.29 * ToNum(k_813)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_813))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_813))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_166);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_180, "sort", ref _mc380[53], Fn((V _arrowThis830, int _argc822, V a_828, V b_829, V _a826, V _a827, V[] _rest823) => {
return ((V)((ToNum(GetI(b_829, 0)) - ToNum(GetI(a_828, 0)))));
}, 2, "", true)), "forEach", ref _mc380[54], Fn((V _arrowThis821, int _argc814, V p_820, V _a817, V _a818, V _a819, V[] _rest815) => {
return InvokeK(p_820, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[88], _ln[88], ((V)((-XM_184))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_184)))), Add(H_40, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_166);
return default;
}, 2, "drawCourt", false);
drawHoop_93 = Fn((V _self831, int _argc832, V t_838, V _a835, V _a836, V _a837, V[] _rest833) => {
MC[] _mc873 = _mc;
IC[] _ic863 = _ic;
V moving_839 = default;
V swaying_840 = default;
V sun_841 = default;
V gq_842 = default;
Tup pb_843 = default;
Tup pt_844 = default;
double pw_845 = 0;
Tup pd_846 = default;
Tup a1_847 = default;
Tup a2_848 = default;
Tup a3_849 = default;
Tup a4_850 = default;
V bp_851 = default;
V bq_852 = default;
V box_853 = default;
Tup br_854 = default;
Tup c_855 = default;
V arc_856 = default;
double sw_857 = 0;
JsStrBuf nd_858 = null;
V ring_859 = default;
V r0_860 = default;
V r1_861 = default;
V r2b_862 = default;
if (_self831.IsNullish) _self831 = GlobalV;
moving_839 = ((System.Math.Abs((ToNum(hx_89) - ToNum((lastHx_92.IsNullish ? ((V)(1000000000D)) : lastHx_92)))) > 0.0001) ? V.True : V.False);
swaying_840 = (((ToNum(t_838) - ToNum(netAt_91)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_839)) && !(Truthy(swaying_840))) && !lastHx_92.IsNullish)) {
return default;
}
lastHx_92 = hx_89;
SetC(backG_84, "innerHTML", ((V)("")), ref _ic863[21]);
SetC(frontG_87, "innerHTML", ((V)("")), ref _ic863[22]);
InvokeC(InvokeC(shG_82, "querySelectorAll", ref _mc873[56], ((V)(".hs"))), "forEach", ref _mc873[57], Fn((V _arrowThis871, int _argc864, V e_870, V _a867, V _a868, V _a869, V[] _rest865) => {
MC[] _mc872 = _mc;
return InvokeC(e_870, "remove", ref _mc872[55]);
}, 1, "", true));
sun_841 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[89], _ln[89], ((V)("hs")), ((V)(0.2))), shG_82);
InvokeC(shG_82, "insertBefore", ref _mc873[58], sun_841, GetC(shG_82, "firstChild", ref _ic863[23]));
gq_842 = Fn((V _arrowThis881, int _argc874, V pts_880, V _a877, V _a878, V _a879, V[] _rest875) => {
MC[] _mc895 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_880, "map", ref _mc895[59], Fn((V _arrowThis893, int _argc882, V _a884, V _a885, V _a886, V _a887, V[] _rest883) => {
Tup s_894 = default;
V x_890 = default;
V z_892 = default;
{ V _t888 = ListOf(_a884);
{ V _t889 = GetIdx(_t888, 0D);
x_890 = _t889; }
{ V _t891 = GetIdx(_t888, 1D);
z_892 = _t891; }
}
s_894 = CallT(P_58, V.Undef, x_890, ((V)(0D)), z_892);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_894.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_894.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc895[60], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_841);
}, 1, "", true);
Call(gq_842, V.Undef, Arr(Arr(((V)((ToNum(hx_89) - 0.06))), ((V)(PZ_49))), Arr(Add(hx_89, ((V)(0.06))), ((V)(PZ_49))), Arr(Add(hx_89, ((V)(1.05))), ((V)((PZ_49 - 3.2)))), Arr(Add(hx_89, ((V)(0.93))), ((V)((PZ_49 - 3.2))))));
Call(gq_842, V.Undef, Arr(Arr(Add(hx_89, ((V)(0.95))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_89, ((V)(2.55))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_89, ((V)(2.75))), ((V)((PZ_49 - 4.05)))), Arr(Add(hx_89, ((V)(1.15))), ((V)((PZ_49 - 4.05))))));
pb_843 = CallT(P_58, V.Undef, hx_89, ((V)(0D)), ((V)(PZ_49)));
pt_844 = CallT(P_58, V.Undef, hx_89, ((V)(3.75)), ((V)(PZ_49)));
pw_845 = (0.11 * ToNum(pb_843.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, pb_843.Get(0)), Call(r2_20, V.Undef, pb_843.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_843.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_843.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_84);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_843.Get(0)) - (0.42 * ToNum(pb_843.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_843.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_843.Get(0)) - (0.36 * ToNum(pb_843.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_843.Get(1)) - (0.22 * ToNum(pb_843.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_843.Get(0), ((V)((0.36 * ToNum(pb_843.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_843.Get(0), ((V)((0.42 * ToNum(pb_843.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_843.Get(1))).S("Z").End())), ((V)("#b8862a")), ((V)("#4b3b22")), ((V)(1.4)), ((V)("round"))), backG_84);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], Call(r2_20, V.Undef, ((V)((ToNum(pb_843.Get(0)) - (pw_845 / 2D))))), Call(r2_20, V.Undef, pt_844.Get(1)), Call(r2_20, V.Undef, ((V)(pw_845))), Call(r2_20, V.Undef, ((V)((ToNum(pb_843.Get(1)) - ToNum(pt_844.Get(1)))))), ((V)("url(#hcPole)")), ((V)("#4b3b22")), ((V)(1.2))), backG_84);
pd_846 = CallT(P_58, V.Undef, hx_89, ((V)(1.5)), ((V)(PZ_49)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[94], _ln[94], Call(r2_20, V.Undef, ((V)((ToNum(pb_843.Get(0)) - (pw_845 * 0.9))))), Call(r2_20, V.Undef, pd_846.Get(1)), Call(r2_20, V.Undef, ((V)((pw_845 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_843.Get(1)) - (0.22 * ToNum(pb_843.Get(2)))) - ToNum(pd_846.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_84);
a1_847 = CallT(P_58, V.Undef, hx_89, ((V)(3.65)), ((V)(PZ_49)));
a2_848 = CallT(P_58, V.Undef, hx_89, ((V)(3.57)), ((V)((BZ_48 + 0.05))));
a3_849 = CallT(P_58, V.Undef, hx_89, ((V)(3.25)), ((V)(PZ_49)));
a4_850 = CallT(P_58, V.Undef, hx_89, ((V)(3.15)), ((V)((BZ_48 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_847.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_847.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_848.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_848.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_849.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_849.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_850.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_850.Get(1))).End())), ((V)("#b8862a")), ((V)(4D)), ((V)("round"))), backG_84);
bp_851 = Fn((V _arrowThis904, int _argc896, V u_902, V v_903, V _a900, V _a901, V[] _rest897) => {
return Call(P_58, V.Undef, ((V)(((ToNum(hx_89) - 0.9) + (1.8 * ToNum(u_902))))), ((V)((BT_50 - (1.07 * ToNum(v_903))))), ((V)(BZ_48)));
}, 2, "", true);
bq_852 = Fn((V _arrowThis915, int _argc905, V pts_911, V a_912, V dx_913, V dy_914, V[] _rest906) => {
MC[] _mc932 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[96], _ln[96], ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_911, "map", ref _mc932[61], Fn((V _arrowThis928, int _argc916, V _a918, V i_922, V _a920, V _a921, V[] _rest917) => {
Tup p_929 = default;
V u_925 = default;
V v_927 = default;
{ V _t923 = ListOf(_a918);
{ V _t924 = GetIdx(_t923, 0D);
u_925 = _t924; }
{ V _t926 = GetIdx(_t923, 1D);
v_927 = _t926; }
}
p_929 = CallT(bp_851, V.Undef, u_925, v_927);
return ((V)(JsStrBuf.Begin().S((Truthy(i_922) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_929.Get(0), (dx_913 is var _t930 && Truthy(_t930) ? _t930 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_929.Get(1), (dy_914 is var _t931 && Truthy(_t931) ? _t931 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _mc932[62], ((V)("")))).S("Z").End()))), a_912), backG_84);
}, 4, "", true);
box_853 = Fn((V _arrowThis943, int _argc933, V u0_939, V v0_940, V u1_941, V v1_942, V[] _rest934) => {
return Arr(Arr(u0_939, v0_940), Arr(u1_941, v0_940), Arr(u1_941, v1_942), Arr(u0_939, v1_942));
}, 4, "", true);
Call(bq_852, V.Undef, Call(box_853, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[97], _ln[97], ((V)("#2a2034")), ((V)(0.25))), ((V)(2D)), ((V)(3D)));
Call(bq_852, V.Undef, Call(box_853, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[98], _ln[98], ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D)), ((V)("round"))));
Call(bq_852, V.Undef, Call(box_853, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[99], _ln[99], ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))));
Call(bq_852, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), Lit(ref _sh[100], _ln[100], ((V)("#ffffff")), ((V)(0.6))));
Call(bq_852, V.Undef, Call(box_853, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), Lit(ref _sh[101], _ln[101], ((V)("none")), ((V)("#d4a52e")), ((V)(2.4))));
Call(bq_852, V.Undef, Call(box_853, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[102], _ln[102], ((V)("#d4a52e"))));
Call(bq_852, V.Undef, Call(box_853, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)("none")), ((V)("#4b3b22")), ((V)(1.2))), ((V)((-0D))), ((V)((-0D))));
br_854 = CallT(P_58, V.Undef, hx_89, ((V)((RY_46 - 0.02))), ((V)((BZ_48 - 0.01))));
c_855 = CallT(P_58, V.Undef, hx_89, ((V)(RY_46)), ((V)(RZ_47)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_854.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_854.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_854.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_854.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_855.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_855.Get(1)) - 1D) - ((RR_44 * ToNum(c_855.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_855.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_855.Get(1)) - 1D) - ((RR_44 * ToNum(c_855.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c9962a")), ((V)("#4b3b22")), ((V)(1D))), backG_84);
arc_856 = Fn((V _arrowThis955, int _argc944, V a0_950, V a1_951, V w_952, V col_953, V[] _rest945) => {
JsStrBuf d_956 = null;
V g_954 = default;
g_954 = (_argc944 > 4 ? _rest945[0] : V.Undef);
d_956 = JsStrBuf.Local("");
{
double i_957 = 0;
i_957 = 0D;
while (true) {
if (!((i_957 <= 16D))) break;
V a_959 = default;
Tup s_960 = default;
a_959 = Add(a0_950, ((V)((((ToNum(a1_951) - ToNum(a0_950)) * i_957) / 16D))));
s_960 = CallT(P_58, V.Undef, Add(hx_89, ((V)((FdLibm.Cos(ToNum(a_959)) * RR_44)))), ((V)(RY_46)), ((V)((RZ_47 + (FdLibm.Sin(ToNum(a_959)) * RR_44)))));
d_956.S((NumTruthy(i_957) ? "L" : "M")).V(Call(r2_20, V.Undef, s_960.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_960.Get(1)));
i_957++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], ((V)(d_956.Str)), ((V)("none")), col_953, w_952, ((V)("round"))), g_954);
return default;
}, 5, "", true);
Call(arc_856, V.Undef, GetC(V_55, "a", ref _ic863[24]), Add(GetC(V_55, "a", ref _ic863[25]), ((V)(System.Math.PI))), ((V)(4.2)), ((V)("#4b3b22")), backG_84);
Call(arc_856, V.Undef, GetC(V_55, "a", ref _ic863[26]), Add(GetC(V_55, "a", ref _ic863[27]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c9962a")), backG_84);
sw_857 = ((netSw_90 * FdLibm.Sin(((ToNum(t_838) - ToNum(netAt_91)) / 70D))) * FdLibm.Exp(((-(ToNum(t_838) - ToNum(netAt_91))) / 500D)));
nd_858 = JsStrBuf.Local("");
ring_859 = Fn((V _arrowThis970, int _argc961, V yy_967, V rr_968, V k_969, V _a966, V[] _rest962) => {
MC[] _mc982 = _mc;
IC[] _ic981 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic981[28]), V.Undef, ((V)(12D)))).V, "map", ref _mc982[63], Fn((V _arrowThis979, int _argc971, V __977, V i_978, V _a975, V _a976, V[] _rest972) => {
double a_980 = 0;
a_980 = (((ToNum(i_978) / 12D) * System.Math.PI) * 2D);
return Call(P_58, V.Undef, Add(Add(hx_89, ((V)((FdLibm.Cos(a_980) * ToNum(rr_968))))), ((V)(((sw_857 * 0.05) * ToNum(k_969))))), yy_967, ((V)((RZ_47 + (FdLibm.Sin(a_980) * ToNum(rr_968))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_860 = Call(ring_859, V.Undef, ((V)(RY_46)), ((V)(RR_44)), ((V)(0D)));
r1_861 = Call(ring_859, V.Undef, ((V)((RY_46 - 0.22))), ((V)((RR_44 * 0.82))), ((V)(1D)));
r2b_862 = Call(ring_859, V.Undef, ((V)((RY_46 - 0.42))), ((V)((RR_44 * 0.6))), ((V)(2D)));
{
double i_983 = 0;
i_983 = 0D;
while (true) {
if (!((i_983 < 12D))) break;
double j_985 = 0;
j_985 = ((i_983 + 1D) % 12D);
nd_858.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_860, i_983), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_860, i_983), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_861, j_985), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_861, j_985), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_862, i_983), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_862, i_983), 1)));
nd_858.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_860, j_985), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_860, j_985), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_861, i_983), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_861, i_983), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_862, j_985), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_862, j_985), 1)));
i_983++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)(nd_858.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_87);
Call(arc_856, V.Undef, Add(GetC(V_55, "a", ref _ic863[29]), ((V)(System.Math.PI))), Add(GetC(V_55, "a", ref _ic863[30]), ((V)((System.Math.PI * 2D)))), ((V)(4.6)), ((V)("#4b3b22")), frontG_87);
Call(arc_856, V.Undef, Add(GetC(V_55, "a", ref _ic863[31]), ((V)(System.Math.PI))), Add(GetC(V_55, "a", ref _ic863[32]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f2c24e")), frontG_87);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], Call(r2_20, V.Undef, c_855.Get(0)), Call(r2_20, V.Undef, c_855.Get(1)), Call(r2_20, V.Undef, ((V)((RR_44 * ToNum(c_855.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_855.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_87);
return default;
}, 1, "drawHoop", false);
stepB_94 = Fn((V _self986, int _argc987, V b_993, V dt_994, V h_995, V t_996, V[] _rest988) => {
MC[] _mc1016 = _mc;
IC[] _ic1010 = _ic;
V py_998 = default;
double ins0_999 = 0;
double rx_1000 = 0;
double rz_1001 = 0;
V d_1002 = default;
V qx_1003 = default;
double qz_1004 = 0;
double ex_1005 = 0;
double ey_1006 = 0;
double ez_1007 = 0;
double dist_1008 = 0;
double din_1009 = 0;
V @out_997 = default;
if (_self986.IsNullish) _self986 = GlobalV;
@out_997 = (_argc987 > 4 ? _rest988[0] : V.Undef);
py_998 = GetC(b_993, "y", ref _ic1010[33]);
ins0_999 = Hypot((ToNum(GetC(b_993, "x", ref _ic1010[34])) - ToNum(h_995)), (ToNum(GetC(b_993, "z", ref _ic1010[35])) - RZ_47));
OpSetC(b_993, "vy", 1, ((V)((G_42 * ToNum(dt_994)))), ref _ic1010[36]);
OpSetC(b_993, "x", 0, ((V)((ToNum(GetC(b_993, "vx", ref _ic1010[37])) * ToNum(dt_994)))), ref _ic1010[38]);
OpSetC(b_993, "y", 0, ((V)((ToNum(GetC(b_993, "vy", ref _ic1010[39])) * ToNum(dt_994)))), ref _ic1010[40]);
OpSetC(b_993, "z", 0, ((V)((ToNum(GetC(b_993, "vz", ref _ic1010[41])) * ToNum(dt_994)))), ref _ic1010[42]);
rx_1000 = (ToNum(GetC(b_993, "x", ref _ic1010[43])) - ToNum(h_995));
rz_1001 = (ToNum(GetC(b_993, "z", ref _ic1010[44])) - RZ_47);
d_1002 = (((V)(Hypot(rx_1000, rz_1001))) is var _t1011 && Truthy(_t1011) ? _t1011 : ((V)(0.000001)));
qx_1003 = Add(h_995, ((V)(((RR_44 * rx_1000) / ToNum(d_1002)))));
qz_1004 = (RZ_47 + ((RR_44 * rz_1001) / ToNum(d_1002)));
ex_1005 = (ToNum(GetC(b_993, "x", ref _ic1010[45])) - ToNum(qx_1003));
ey_1006 = (ToNum(GetC(b_993, "y", ref _ic1010[46])) - RY_46);
ez_1007 = (ToNum(GetC(b_993, "z", ref _ic1010[47])) - qz_1004);
dist_1008 = Hypot(ex_1005, ey_1006, ez_1007);
if ((dist_1008 < (BR_43 + RT_45))) {
double nx_1012 = 0;
double ny_1013 = 0;
double nz_1014 = 0;
double vn_1015 = 0;
nx_1012 = (ex_1005 / dist_1008);
ny_1013 = (ey_1006 / dist_1008);
nz_1014 = (ez_1007 / dist_1008);
vn_1015 = (((ToNum(GetC(b_993, "vx", ref _ic1010[48])) * nx_1012) + (ToNum(GetC(b_993, "vy", ref _ic1010[49])) * ny_1013)) + (ToNum(GetC(b_993, "vz", ref _ic1010[50])) * nz_1014));
if ((vn_1015 < 0D)) {
OpSetC(b_993, "vx", 1, ((V)(((1.55 * vn_1015) * nx_1012))), ref _ic1010[51]);
OpSetC(b_993, "vy", 1, ((V)(((1.55 * vn_1015) * ny_1013))), ref _ic1010[52]);
OpSetC(b_993, "vz", 1, ((V)(((1.55 * vn_1015) * nz_1014))), ref _ic1010[53]);
OpSetC(b_993, "vx", 2, ((V)(0.92)), ref _ic1010[54]);
OpSetC(b_993, "vz", 2, ((V)(0.92)), ref _ic1010[55]);
IncM(b_993, "rim", 1D, false);
PushC(GetC(@out_997, "ev", ref _ic1010[56]), ref _mc1016[64], Arr(t_996, ((V)("rim"))));
}
SetC(b_993, "x", Add(qx_1003, ((V)((nx_1012 * (BR_43 + RT_45))))), ref _ic1010[57]);
SetC(b_993, "y", ((V)((RY_46 + (ny_1013 * (BR_43 + RT_45))))), ref _ic1010[58]);
SetC(b_993, "z", ((V)((qz_1004 + (nz_1014 * (BR_43 + RT_45))))), ref _ic1010[59]);
}
if ((((((GtN(GetC(b_993, "vz", ref _ic1010[60]), 0D) && GtN(Add(GetC(b_993, "z", ref _ic1010[61]), ((V)(BR_43))), BZ_48)) && LtN(GetC(b_993, "z", ref _ic1010[62]), (BZ_48 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_993, "x", ref _ic1010[63])) - ToNum(h_995))) < (0.9 + (BR_43 * 0.5)))) && GtN(GetC(b_993, "y", ref _ic1010[64]), ((BT_50 - 1.07) - (BR_43 * 0.5)))) && LtN(GetC(b_993, "y", ref _ic1010[65]), (BT_50 + (BR_43 * 0.5))))) {
SetC(b_993, "vz", ((V)(((-ToNum(GetC(b_993, "vz", ref _ic1010[66]))) * 0.6))), ref _ic1010[67]);
OpSetC(b_993, "vx", 2, ((V)(0.9)), ref _ic1010[68]);
SetC(b_993, "z", ((V)((BZ_48 - BR_43))), ref _ic1010[69]);
IncM(b_993, "board", 1D, false);
PushC(GetC(@out_997, "ev", ref _ic1010[70]), ref _mc1016[65], Arr(t_996, ((V)("board"))));
}
din_1009 = Hypot((ToNum(GetC(b_993, "x", ref _ic1010[71])) - ToNum(h_995)), (ToNum(GetC(b_993, "z", ref _ic1010[72])) - RZ_47));
if ((((LtN(GetC(b_993, "y", ref _ic1010[73]), RY_46) && GtN(GetC(b_993, "y", ref _ic1010[74]), (RY_46 - 0.45))) && (ins0_999 < RR_44)) && GeN(py_998, (RY_46 - 0.45)))) {
if ((din_1009 > ((RR_44 * 0.78) - (BR_43 * 0.4)))) {
double k_1017 = 0;
k_1017 = (((RR_44 * 0.78) - (BR_43 * 0.4)) / din_1009);
SetC(b_993, "x", Add(h_995, ((V)(((ToNum(GetC(b_993, "x", ref _ic1010[75])) - ToNum(h_995)) * k_1017)))), ref _ic1010[76]);
SetC(b_993, "z", ((V)((RZ_47 + ((ToNum(GetC(b_993, "z", ref _ic1010[77])) - RZ_47) * k_1017)))), ref _ic1010[78]);
}
OpSetC(b_993, "vx", 2, ((V)(0.9)), ref _ic1010[79]);
OpSetC(b_993, "vz", 2, ((V)(0.9)), ref _ic1010[80]);
OpSetC(b_993, "vy", 2, ((V)(0.97)), ref _ic1010[81]);
}
if (((((!(Truthy(GetC(b_993, "scored", ref _ic1010[82]))) && GeN(py_998, RY_46)) && LtN(GetC(b_993, "y", ref _ic1010[83]), RY_46)) && LtN(GetC(b_993, "vy", ref _ic1010[84]), 0D)) && (Hypot((ToNum(GetC(b_993, "x", ref _ic1010[85])) - ToNum(h_995)), (ToNum(GetC(b_993, "z", ref _ic1010[86])) - RZ_47)) < (RR_44 - 0.02)))) {
SetC(b_993, "scored", ((V)(1D)), ref _ic1010[87]);
SetC(@out_997, "scored", ((V)(1D)), ref _ic1010[88]);
SetC(@out_997, "swish", ((V)(((!(Truthy(GetC(b_993, "rim", ref _ic1010[89]))) && !(Truthy(GetC(b_993, "board", ref _ic1010[90])))) ? 1D : 0D))), ref _ic1010[91]);
SetC(@out_997, "tScore", t_996, ref _ic1010[92]);
PushC(GetC(@out_997, "ev", ref _ic1010[93]), ref _mc1016[66], Arr(t_996, ((V)("basket"))));
}
if (LtN(GetC(b_993, "y", ref _ic1010[94]), BR_43)) {
SetC(b_993, "y", ((V)(BR_43)), ref _ic1010[95]);
if ((System.Math.Abs(ToNum(GetC(b_993, "vy", ref _ic1010[96]))) > 1.2)) {
IncM(b_993, "bounces", 1D, false);
PushC(GetC(@out_997, "ev", ref _ic1010[97]), ref _mc1016[67], Arr(t_996, ((V)("ground"))));
if (LtN(GetC(@out_997, "tGround", ref _ic1010[98]), 0D)) {
SetC(@out_997, "tGround", t_996, ref _ic1010[99]);
}
}
SetC(b_993, "vy", ((V)(((-ToNum(GetC(b_993, "vy", ref _ic1010[100]))) * 0.55))), ref _ic1010[101]);
OpSetC(b_993, "vx", 2, ((V)(0.8)), ref _ic1010[102]);
OpSetC(b_993, "vz", 2, ((V)(0.8)), ref _ic1010[103]);
if ((System.Math.Abs(ToNum(GetC(b_993, "vy", ref _ic1010[104]))) < 0.6)) {
SetC(b_993, "vy", ((V)(0D)), ref _ic1010[105]);
}
}
return default;
}, 5, "stepB", false);
sim_95 = Fn((V _self1018, int _argc1019, V v_1025, V ph_1026, V tL_1027, V quick_1028, V[] _rest1020) => {
MC[] _mc1037 = _mc;
IC[] _ic1036 = _ic;
double ct_1029 = 0;
V b_1030 = default;
V @out_1031 = default;
double n_1032 = 0;
if (_self1018.IsNullish) _self1018 = GlobalV;
ct_1029 = FdLibm.Cos(TH_61);
b_1030 = Lit(ref _sh[108], _ln[108], GetI(REL_70, 0), GetI(REL_70, 1), GetI(REL_70, 2), ((V)(((FdLibm.Sin(ToNum(ph_1026)) * ToNum(v_1025)) * ct_1029))), ((V)(((FdLibm.Cos(ToNum(ph_1026)) * ToNum(v_1025)) * ct_1029))), ((V)((ToNum(v_1025) * FdLibm.Sin(TH_61)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1031 = Lit(ref _sh[109], _ln[109], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), tL_1027);
n_1032 = Round((LIFE_65 / DT_64));
{
double i_1033 = 0;
i_1033 = 0D;
while (true) {
if (!((i_1033 <= n_1032))) break;
double t_1035 = 0;
t_1035 = (i_1033 * DT_64);
PushC(GetC(@out_1031, "pos", ref _ic1036[109]), ref _mc1037[68], Arr(GetC(b_1030, "x", ref _ic1036[106]), GetC(b_1030, "y", ref _ic1036[107]), GetC(b_1030, "z", ref _ic1036[108])));
Call(stepB_94, V.Undef, b_1030, ((V)(DT_64)), Call(hxAt_79, V.Undef, Add(tL_1027, ((V)((t_1035 * 1000D))))), ((V)(t_1035)), @out_1031);
if (Truthy((quick_1028 is var _t1040 && !Truthy(_t1040) ? _t1040 : ((GetC(@out_1031, "scored", ref _ic1036[110]) is var _t1038 && Truthy(_t1038) ? _t1038 : (GeN(GetC(@out_1031, "tGround", ref _ic1036[111]), 0D) ? V.True : V.False)) is var _t1039 && Truthy(_t1039) ? _t1039 : ((t_1035 > 2.4) ? V.True : V.False))))) {
break;
}
i_1033++;
}
}
return @out_1031;
return default;
}, 4, "sim", false);
aimAt_96 = Fn((V _self1041, int _argc1042, V d_1048, V tL_1049, V _a1046, V _a1047, V[] _rest1043) => {
double ct_1050 = 0;
double dy_1051 = 0;
V X_1052 = default;
V v_1053 = default;
V ph_1054 = default;
if (_self1041.IsNullish) _self1041 = GlobalV;
ct_1050 = FdLibm.Cos(TH_61);
dy_1051 = (RY_46 - ToNum(GetI(REL_70, 1)));
X_1052 = Add(Call(hxAt_79, V.Undef, tL_1049), d_1048);
v_1053 = vMid_73;
ph_1054 = PH0_72;
{
double i_1055 = 0;
i_1055 = 0D;
while (true) {
if (!((i_1055 < 3D))) break;
double dx_1057 = 0;
double dz_1058 = 0;
double L_1059 = 0;
dx_1057 = (ToNum(X_1052) - ToNum(GetI(REL_70, 0)));
dz_1058 = ((RZ_47 + 0.03) - ToNum(GetI(REL_70, 2)));
L_1059 = Hypot(dx_1057, dz_1058);
ph_1054 = ((V)(FdLibm.Atan2(dx_1057, dz_1058)));
v_1053 = ((V)(System.Math.Sqrt((((G_42 * L_1059) * L_1059) / (((2D * ct_1050) * ct_1050) * ((L_1059 * FdLibm.Tan(TH_61)) - dy_1051))))));
X_1052 = Add(Call(hxAt_79, V.Undef, Add(tL_1049, ((V)(((L_1059 / (ToNum(v_1053) * ct_1050)) * 1000D))))), d_1048);
i_1055++;
}
}
return Lit(ref _sh[110], _ln[110], v_1053, ph_1054);
return default;
}, 2, "aimAt", false);
mkBall_113 = Fn((V _self1060, int _argc1061, V layer_1067, V _a1064, V _a1065, V _a1066, V[] _rest1062) => {
V g_1068 = default;
V sh_1069 = default;
V b_1070 = default;
V sm_1071 = default;
V hl_1072 = default;
V fl_1073 = default;
if (_self1060.IsNullish) _self1060 = GlobalV;
g_1068 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1067 is var _t1074 && Truthy(_t1074) ? _t1074 : slotH_88));
sh_1069 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], ((V)("#2a2034")), ((V)(0.18))), shG_82);
b_1070 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[112], _ln[112], ((V)(10D)), ((V)("url(#ygBall)"))), g_1068);
sm_1071 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1068);
hl_1072 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[114], _ln[114], ((V)("#ffffff")), ((V)(0.35))), g_1068);
fl_1073 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[115], _ln[115], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1068);
return Lit(ref _sh[116], _ln[116], g_1068, sh_1069, b_1070, sm_1071, hl_1072, fl_1073, GetI(HOLD_69, 0), GetI(HOLD_69, 1), GetI(HOLD_69, 2), ((V)(0D)), tNow_109, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_114 = Fn((V _self1075, int _argc1076, V o_1082, V t_1083, V _a1080, V _a1081, V[] _rest1077) => {
MC[] _mc1092 = _mc;
IC[] _ic1091 = _ic;
Tup s_1084 = default;
double r_1085 = 0;
V sp_1086 = default;
double c_1087 = 0;
double sn_1088 = 0;
Tup g0_1089 = default;
V hgt_1090 = default;
if (_self1075.IsNullish) _self1075 = GlobalV;
s_1084 = CallT(P_58, V.Undef, GetC(o_1082, "x", ref _ic1091[112]), GetC(o_1082, "y", ref _ic1091[113]), GetC(o_1082, "z", ref _ic1091[114]));
r_1085 = ((BR_43 * ToNum(s_1084.Get(2))) * ToNum((GetC(o_1082, "pop", ref _ic1091[116]).IsNullish ? ((V)(1D)) : GetC(o_1082, "pop", ref _ic1091[115]))));
InvokeC(GetC(o_1082, "b", ref _ic1091[117]), "setAttribute", ref _mc1092[69], ((V)("cx")), Call(r2_20, V.Undef, s_1084.Get(0)));
InvokeC(GetC(o_1082, "b", ref _ic1091[118]), "setAttribute", ref _mc1092[70], ((V)("cy")), Call(r2_20, V.Undef, s_1084.Get(1)));
InvokeC(GetC(o_1082, "b", ref _ic1091[119]), "setAttribute", ref _mc1092[71], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1085))));
sp_1086 = GetC(o_1082, "spin", ref _ic1091[120]);
c_1087 = FdLibm.Cos(ToNum(sp_1086));
sn_1088 = FdLibm.Sin(ToNum(sp_1086));
InvokeC(GetC(o_1082, "sm", ref _ic1091[121]), "setAttribute", ref _mc1092[72], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1084.Get(0)) - (r_1085 * c_1087)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1084.Get(1)) - (r_1085 * sn_1088)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1084.Get(0), ((V)((r_1085 * c_1087)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1084.Get(1), ((V)((r_1085 * sn_1088)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1084.Get(0), ((V)((r_1085 * sn_1088)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1084.Get(1)) - (r_1085 * c_1087)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1084.Get(0)) - ((r_1085 * 0.25) * c_1087)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1084.Get(1)) - ((r_1085 * 0.25) * sn_1088)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1084.Get(0)) - (r_1085 * sn_1088)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1084.Get(1), ((V)((r_1085 * c_1087)))))).End())));
InvokeC(GetC(o_1082, "hl", ref _ic1091[122]), "setAttribute", ref _mc1092[73], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1084.Get(0)) - (r_1085 * 0.35))))));
InvokeC(GetC(o_1082, "hl", ref _ic1091[123]), "setAttribute", ref _mc1092[74], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1084.Get(1)) - (r_1085 * 0.4))))));
InvokeC(GetC(o_1082, "hl", ref _ic1091[124]), "setAttribute", ref _mc1092[75], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1085 * 0.4)))));
InvokeC(GetC(o_1082, "hl", ref _ic1091[125]), "setAttribute", ref _mc1092[76], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1085 * 0.25)))));
InvokeC(GetC(o_1082, "fl", ref _ic1091[126]), "setAttribute", ref _mc1092[77], ((V)("cx")), Call(r2_20, V.Undef, s_1084.Get(0)));
InvokeC(GetC(o_1082, "fl", ref _ic1091[127]), "setAttribute", ref _mc1092[78], ((V)("cy")), Call(r2_20, V.Undef, s_1084.Get(1)));
InvokeC(GetC(o_1082, "fl", ref _ic1091[128]), "setAttribute", ref _mc1092[79], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1085 + 2D)))));
InvokeC(GetC(o_1082, "fl", ref _ic1091[130]), "setAttribute", ref _mc1092[80], ((V)("opacity")), ((V)((Truthy(GetC(o_1082, "fire", ref _ic1091[129])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1083) / 60D)))) : 0D))));
g0_1089 = CallT(P_58, V.Undef, GetC(o_1082, "x", ref _ic1091[131]), ((V)(0D)), GetC(o_1082, "z", ref _ic1091[132]));
hgt_1090 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1082, "y", ref _ic1091[133])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1082, "sh", ref _ic1091[135]), "setAttribute", ref _mc1092[81], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1089.Get(0), ((V)((ToNum(GetC(o_1082, "y", ref _ic1091[134])) * 3D))))));
InvokeC(GetC(o_1082, "sh", ref _ic1091[136]), "setAttribute", ref _mc1092[82], ((V)("cy")), Call(r2_20, V.Undef, g0_1089.Get(1)));
InvokeC(GetC(o_1082, "sh", ref _ic1091[137]), "setAttribute", ref _mc1092[83], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1089.Get(2))) * 1.1) * ToNum(hgt_1090))))));
InvokeC(GetC(o_1082, "sh", ref _ic1091[138]), "setAttribute", ref _mc1092[84], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1089.Get(2))) * 0.3) * ToNum(hgt_1090))))));
InvokeC(GetC(o_1082, "sh", ref _ic1091[139]), "setAttribute", ref _mc1092[85], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1090))))));
return default;
}, 2, "drawBall", false);
slideTarget_118 = Fn((V _self1093, int _argc1094, V t_1100, V _a1097, V _a1098, V _a1099, V[] _rest1095) => {
IC[] _ic1102 = _ic;
V dt_1101 = default;
if (_self1093.IsNullish) _self1093 = GlobalV;
if (GtN(GetC(tg_115, "stop", ref _ic1102[140]), 0D)) {
if (Lt(t_1100, GetC(tg_115, "stop", ref _ic1102[141]))) {
SetC(tg_115, "lt", t_1100, ref _ic1102[142]);
return default;
}
SetC(tg_115, "stop", ((V)(0D)), ref _ic1102[143]);
}
dt_1101 = (LtN(GetC(tg_115, "lt", ref _ic1102[145]), 0D) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)(((ToNum(t_1100) - ToNum(GetC(tg_115, "lt", ref _ic1102[144]))) / 1000D))), ((V)(0D)), ((V)(0.1))));
SetC(tg_115, "lt", t_1100, ref _ic1102[146]);
OpSetC(tg_115, "u", 0, ((V)(((ToNum(GetC(tg_115, "dir", ref _ic1102[147])) * ToNum(Call(TV_117, V.Undef))) * ToNum(dt_1101)))), ref _ic1102[148]);
if (GtN(GetC(tg_115, "u", ref _ic1102[149]), TA_116)) {
SetC(tg_115, "u", ((V)(((2D * TA_116) - ToNum(GetC(tg_115, "u", ref _ic1102[150]))))), ref _ic1102[151]);
SetC(tg_115, "dir", ((V)((-1D))), ref _ic1102[152]);
} else {
if (LtN(GetC(tg_115, "u", ref _ic1102[153]), (-TA_116))) {
SetC(tg_115, "u", ((V)((((-2D) * TA_116) - ToNum(GetC(tg_115, "u", ref _ic1102[154]))))), ref _ic1102[155]);
SetC(tg_115, "dir", ((V)(1D)), ref _ic1102[156]);
}
}
return default;
}, 1, "slideTarget", false);
judge_119 = Fn((V _self1103, int _argc1104, V t_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
IC[] _ic1114 = _ic;
V was_1111 = default;
V A1_1112 = default;
V S1_1113 = default;
if (_self1103.IsNullish) _self1103 = GlobalV;
was_1111 = GetC(tg_115, "ok", ref _ic1114[157]);
SetC(tg_115, "ok", ((V)(0D)), ref _ic1114[158]);
SetC(tg_115, "tL", ((V)((-1D))), ref _ic1114[159]);
if (Truthy((((((!(Truthy(held_102)) ? V.True : V.False) is var _t1115 && Truthy(_t1115) ? _t1115 : thr_110) is var _t1116 && Truthy(_t1116) ? _t1116 : mv_134) is var _t1117 && Truthy(_t1117) ? _t1117 : wantMove_133) is var _t1118 && Truthy(_t1118) ? _t1118 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1114[160]))) ? V.True : V.False)))) {
return default;
}
SetC(tg_115, "d", GetC(tg_115, "u", ref _ic1114[161]), ref _ic1114[162]);
SetC(tg_115, "tL", Add(t_1110, ((V)(THROW_62))), ref _ic1114[163]);
if ((System.Math.Abs(ToNum(GetC(tg_115, "d", ref _ic1114[164]))) > 0.5)) {
return default;
}
A1_1112 = Call(aimAt_96, V.Undef, GetC(tg_115, "d", ref _ic1114[165]), GetC(tg_115, "tL", ref _ic1114[166]));
S1_1113 = Call(sim_95, V.Undef, GetC(A1_1112, "v", ref _ic1114[167]), GetC(A1_1112, "ph", ref _ic1114[168]), GetC(tg_115, "tL", ref _ic1114[169]), (true ? V.True : V.False));
SetC(tg_115, "ok", ((V)((Truthy((GetC(S1_1113, "scored", ref _ic1114[170]) is var _t1120 && !Truthy(_t1120) ? _t1120 : (GetC(S1_1113, "swish", ref _ic1114[171]) is var _t1119 && Truthy(_t1119) ? _t1119 : was_1111))) ? 1D : 0D))), ref _ic1114[172]);
return default;
}, 1, "judge", false);
drawTarget_123 = Fn((V _self1121, int _argc1122, V t_1128, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
MC[] _mc1135 = _mc;
IC[] _ic1136 = _ic;
Tup c_1129 = default;
Tup q_1130 = default;
V stop_1131 = default;
double r_1132 = 0;
double pop_1133 = 0;
V ready_1134 = default;
if (_self1121.IsNullish) _self1121 = GlobalV;
if (Truthy(mv_134)) {
InvokeC(YG_16, "set", ref _mc1135[86], tgG_120, ((V)("visibility")), ((V)("hidden")));
return default;
}
c_1129 = CallT(P_58, V.Undef, Add(hx_89, GetC(tg_115, "u", ref _ic1136[173])), ((V)(RY_46)), ((V)(RZ_47)));
q_1130 = CallT(P_58, V.Undef, Add(hx_89, GetC(tg_115, "u", ref _ic1136[174])), ((V)(SQY_51)), ((V)(BZ_48)));
stop_1131 = (GtN(GetC(tg_115, "stop", ref _ic1136[175]), 0D) ? V.True : V.False);
r_1132 = (((RR_44 * ToNum(c_1129.Get(2))) * 0.55) + 2D);
pop_1133 = (Truthy(stop_1131) ? (1D + (0.4 * Max(0D, (1D - ((ToNum(t_1128) - ToNum(GetC(tg_115, "st", ref _ic1136[176]))) / 160D))))) : 1D);
ready_1134 = ((held_102 is var _t1137 && !Truthy(_t1137) ? _t1137 : (!(Truthy(thr_110)) ? V.True : V.False)) is var _t1138 && !Truthy(_t1138) ? _t1138 : (!(Truthy(wantMove_133)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc1135[87], tgG_120, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc1135[88], tgG_120, ((V)("opacity")), ((V)((Truthy((stop_1131 is var _t1139 && Truthy(_t1139) ? _t1139 : ready_1134)) ? 1D : 0.45))));
InvokeC(YG_16, "set", ref _mc1135[89], tgG_120, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_1130.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_1130.Get(1))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((r_1132 * pop_1133))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc1135[90], tRed_121, ((V)("visibility")), ((V)((Truthy((stop_1131 is var _t1140 && Truthy(_t1140) ? _t1140 : (!(Truthy(GetC(tg_115, "ok", ref _ic1136[177]))) ? V.True : V.False))) ? "visible" : "hidden"))));
InvokeC(YG_16, "set", ref _mc1135[91], tGreen_122, ((V)("visibility")), ((V)((Truthy(((!(Truthy(stop_1131)) ? V.True : V.False) is var _t1141 && !Truthy(_t1141) ? _t1141 : GetC(tg_115, "ok", ref _ic1136[178]))) ? "visible" : "hidden"))));
return default;
}, 1, "drawTarget", false);
shoot_124 = Fn((V _self1142, int _argc1143, V _a1145, V _a1146, V _a1147, V _a1148, V[] _rest1144) => {
MC[] _mc1158 = _mc;
IC[] _ic1157 = _ic;
V d_1149 = default;
V tL_1150 = default;
V A1_1151 = default;
V S1_1152 = default;
V hit_1153 = default;
if (_self1142.IsNullish) _self1142 = GlobalV;
if (Truthy(((((!(Truthy(held_102)) ? V.True : V.False) is var _t1154 && Truthy(_t1154) ? _t1154 : thr_110) is var _t1155 && Truthy(_t1155) ? _t1155 : mv_134) is var _t1156 && Truthy(_t1156) ? _t1156 : wantMove_133))) {
return default;
}
d_1149 = (GtN(GetC(tg_115, "tL", ref _ic1157[181]), 0D) ? GetC(tg_115, "d", ref _ic1157[179]) : GetC(tg_115, "u", ref _ic1157[180]));
tL_1150 = (GtN(GetC(tg_115, "tL", ref _ic1157[183]), 0D) ? GetC(tg_115, "tL", ref _ic1157[182]) : Add(tNow_109, ((V)(THROW_62))));
A1_1151 = Call(aimAt_96, V.Undef, d_1149, tL_1150);
thr_110 = Lit(ref _sh[117], _ln[117], tNow_109, tL_1150, ((V)(READY_63)), Call(cl_18, V.Undef, ((V)((ToNum(d_1149) * 1.5))), ((V)((-1D))), ((V)(1D))), Call(sim_95, V.Undef, GetC(A1_1151, "v", ref _ic1157[184]), GetC(A1_1151, "ph", ref _ic1157[185]), tL_1150), Arr(GetC(held_102, "x", ref _ic1157[186]), GetC(held_102, "y", ref _ic1157[187]), GetC(held_102, "z", ref _ic1157[188])));
SetC(tg_115, "ok", ((V)(0D)), ref _ic1157[189]);
SetC(tg_115, "tL", ((V)((-1D))), ref _ic1157[190]);
InvokeC(SFX_21, "whoosh", ref _mc1158[92]);
S1_1152 = GetC(thr_110, "S", ref _ic1157[191]);
hit_1153 = (Truthy(GetLen(GetC(S1_1152, "ev", ref _ic1157[193]))) ? GetI(GetI(GetC(S1_1152, "ev", ref _ic1157[192]), 0), 0) : ((V)(1.6)));
SetC(tg_115, "u", d_1149, ref _ic1157[194]);
SetC(tg_115, "stop", Add(Add(tL_1150, ((V)((1000D * Min(ToNum((Truthy(GetC(S1_1152, "scored", ref _ic1157[196])) ? GetC(S1_1152, "tScore", ref _ic1157[195]) : hit_1153)), 1.6))))), ((V)(150D))), ref _ic1157[197]);
SetC(tg_115, "st", tNow_109, ref _ic1157[198]);
return default;
}, 0, "shoot", false);
launch_125 = Fn((V _self1159, int _argc1160, V _a1162, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
MC[] _mc1168 = _mc;
IC[] _ic1167 = _ic;
V b_1166 = default;
if (_self1159.IsNullish) _self1159 = GlobalV;
b_1166 = held_102;
held_102 = V.Null;
SetC(b_1166, "S", GetC(thr_110, "S", ref _ic1167[199]), ref _ic1167[200]);
SetC(b_1166, "tl", GetC(thr_110, "tL", ref _ic1167[201]), ref _ic1167[202]);
SetC(b_1166, "fired", ((V)(0D)), ref _ic1167[203]);
SetC(b_1166, "fire", ((V)(((fire_105 > 0D) ? 1D : 0D))), ref _ic1167[204]);
SetC(b_1166, "missed", ((V)(0D)), ref _ic1167[205]);
PushC(balls_101, ref _mc1168[93], b_1166);
lastThrow_111 = Lit(ref _sh[118], _ln[118], GetC(thr_110, "tL", ref _ic1167[206]), GetC(thr_110, "k", ref _ic1167[207]));
thr_110 = V.Null;
nextAt_103 = Max(ToNum(Add(tNow_109, ((V)(640D)))), ToNum(GetC(tg_115, "stop", ref _ic1167[208])));
return default;
}, 0, "launch", false);
basket_126 = Fn((V _self1169, int _argc1170, V b_1176, V _a1173, V _a1174, V _a1175, V[] _rest1171) => {
MC[] _mc1180 = _mc;
IC[] _ic1181 = _ic;
V sw_1177 = default;
double pts_1178 = 0;
Tup c_1179 = default;
if (_self1169.IsNullish) _self1169 = GlobalV;
made_108++;
InvokeC(ctx_37, "timer", ref _mc1180[94], ((V)(ToStrS(((V)(made_108))))), ((V)("hoop")));
if ((++atSpot_132 >= 3D)) {
wantMove_133 = (true ? V.True : V.False);
}
sw_1177 = GetC(GetC(b_1176, "S", ref _ic1181[209]), "swish", ref _ic1181[210]);
streak_104++;
if (((streak_104 >= 3D) && !(NumTruthy(fire_105)))) {
fire_105 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1180[95]);
}
pts_1178 = ((Truthy(sw_1177) ? 3D : 2D) * (NumTruthy(fire_105) ? 2D : 1D));
c_1179 = CallT(P_58, V.Undef, hx_89, ((V)(RY_46)), ((V)(RZ_47)));
Invoke(ctx_37, "add", ((V)(pts_1178)), c_1179.Get(0), ((V)((ToNum(c_1179.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1177) ? "Swish! +" : "+")).N(pts_1178).End())), ((V)((Truthy(sw_1177) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_1179.Get(0), Add(c_1179.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[119], _ln[119], ((V)(120D)), ((V)(0.9))));
netSw_90 = 1D;
netAt_91 = tNow_109;
cheerT_106 = tNow_109;
InvokeC(SFX_21, "swish", ref _mc1180[96]);
Call(GV("setTimeout", ref _ic1181[213]), V.Undef, GetC(SFX_21, "score", ref _ic1181[212]), ((V)(80D)));
return default;
}, 1, "basket", false);
missed_127 = Fn((V _self1182, int _argc1183, V _a1185, V _a1186, V _a1187, V _a1188, V[] _rest1184) => {
MC[] _mc1190 = _mc;
IC[] _ic1191 = _ic;
double h_1189 = 0;
if (_self1182.IsNullish) _self1182 = GlobalV;
missT_107 = tNow_109;
if (NumTruthy(streak_104)) {
streak_104 = 0D;
if (NumTruthy(fire_105)) {
fire_105 = 0D;
InvokeC(ctx_37, "toast", ref _mc1190[97], ((V)("Fire out")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffffff")));
}
}
if (!(Truthy(GetC(ctx_37, "playing", ref _ic1191[214])))) {
return default;
}
h_1189 = Max(0D, (ToNum((GetC(ctx_37, "heartsLeft", ref _ic1191[216]).IsNullish ? ((V)(3D)) : GetC(ctx_37, "heartsLeft", ref _ic1191[215]))) - 1D));
InvokeC(ctx_37, "hearts", ref _mc1190[98], ((V)(h_1189)));
if ((h_1189 <= 0D)) {
InvokeC(ctx_37, "finish", ref _mc1190[99], Lit(ref _sh[120], _ln[120], ((V)(JsStrBuf.Begin().N(made_108).S(" basket").S(((made_108 == 1D) ? "" : "s")).End())), ((V)(900D))));
}
return default;
}, 0, "missed", false);
schedule_128 = Fn((V _self1192, int _argc1193, V _a1195, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1209 = _mc;
IC[] _ic1210 = _ic;
V busyTo_1199 = default;
if (_self1192.IsNullish) _self1192 = GlobalV;
busyTo_1199 = Add(InvokeSpread(GV("Math", ref _ic1210[219]), "max", new ArrBuilder().Add(Add(Add(tNow_109, ((V)(THROW_62))), ((V)(2400D)))).Spread(InvokeC(balls_101, "map", ref _mc1209[100], Fn((V _arrowThis1207, int _argc1200, V b_1206, V _a1203, V _a1204, V _a1205, V[] _rest1201) => {
IC[] _ic1208 = _ic;
return Add(GetC(b_1206, "tl", ref _ic1208[217]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_110) ? Add(GetC(thr_110, "tL", ref _ic1210[218]), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1210[220]), 20D) && SEqN(GetC(M_78, "t1", ref _ic1210[221]), double.PositiveInfinity)) && !(Truthy(GetC(api_141, "_still", ref _ic1210[222]))))) {
SetC(M_78, "t1", busyTo_1199, ref _ic1210[223]);
Call(GV("setTimeout", ref _ic1210[228]), V.Undef, Fn((V _arrowThis1226, int _argc1220, V _a1222, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
MC[] _mc1228 = _mc;
IC[] _ic1227 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1227[226]))) {
InvokeC(ctx_37, "toast", ref _mc1228[102], ((V)("The hoop moves! Keep shooting")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_78, "t1", ref _ic1210[227])) - ToNum(tNow_109))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1210[229]), 50D) && LtN(GetC(M_78, "t1", ref _ic1210[230]), double.PositiveInfinity)) && SEqN(GetC(M_78, "t2", ref _ic1210[231]), double.PositiveInfinity))) {
SetC(M_78, "t2", ((V)(Max(ToNum(busyTo_1199), ToNum(Add(GetC(M_78, "t1", ref _ic1210[232]), ((V)(1500D))))))), ref _ic1210[233]);
}
return default;
}, 0, "schedule", false);
redraw_135 = Fn((V _self1229, int _argc1230, V lo_1236, V _a1233, V _a1234, V _a1235, V[] _rest1231) => {
IC[] _ic1237 = _ic;
if (_self1229.IsNullish) _self1229 = GlobalV;
SetC(court_80, "innerHTML", ((V)("")), ref _ic1237[234]);
Call(drawCourt_81, V.Undef, court_80, lo_1236);
return default;
}, 1, "redraw", false);
startMove_136 = Fn((V _self1238, int _argc1239, V t_1245, V _a1242, V _a1243, V _a1244, V[] _rest1240) => {
MC[] _mc1263 = _mc;
IC[] _ic1264 = _ic;
double to_1246 = 0;
V a1_1247 = default;
V d1_1248 = default;
if (_self1238.IsNullish) _self1238 = GlobalV;
to_1246 = ((spot_131 + 1D) % ToNum(GetLen(SPOTS_129)));
{ V _t1249 = GetIdx(SPOTS_129, to_1246);
{ V _t1250 = ListOf(_t1249);
{ V _t1251 = GetIdx(_t1250, 0D);
a1_1247 = _t1251; }
{ V _t1252 = GetIdx(_t1250, 1D);
d1_1248 = _t1252; }
} }
InvokeC(balls_101, "forEach", ref _mc1263[105], Fn((V _arrowThis1260, int _argc1253, V b_1259, V _a1256, V _a1257, V _a1258, V[] _rest1254) => {
MC[] _mc1262 = _mc;
IC[] _ic1261 = _ic;
InvokeC(GetC(b_1259, "g", ref _ic1261[235]), "remove", ref _mc1262[103]);
InvokeC(GetC(b_1259, "sh", ref _ic1261[236]), "remove", ref _mc1262[104]);
return default;
}, 1, "", true));
balls_101 = Arr();
mv_134 = Lit(ref _sh[121], _ln[121], t_1245, GetC(V_55, "a", ref _ic1264[237]), GetC(V_55, "d", ref _ic1264[238]), a1_1247, d1_1248, ((V)(Sign((ToNum(a1_1247) - ToNum(GetC(V_55, "a", ref _ic1264[239])))))), ((V)(H1265(ToNum(GetC(V_55, "a", ref _ic1264[240])), ToNum(a1_1247)))), ((V)(0D)));
spot_131 = to_1246;
atSpot_132 = 0D;
wantMove_133 = (false ? V.True : V.False);
SetC(tg_115, "stop", ((V)(0D)), ref _ic1264[241]);
InvokeC(GetC(court_80, "classList", ref _ic1264[242]), "add", ref _mc1263[106], ((V)("yg-cam")));
InvokeC(ctx_37, "toast", ref _mc1263[107], ((V)("New spot!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_137 = Fn((V _self1268, int _argc1269, V t_1275, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
MC[] _mc1279 = _mc;
IC[] _ic1278 = _ic;
V u_1276 = default;
V e_1277 = default;
if (_self1268.IsNullish) _self1268 = GlobalV;
if (!(Truthy(mv_134))) {
return default;
}
u_1276 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1275) - ToNum(GetC(mv_134, "t0", ref _ic1278[243]))) / ToNum(GetC(mv_134, "ms", ref _ic1278[244]))))), ((V)(0D)), ((V)(1D)));
e_1277 = Call(SM_66, V.Undef, u_1276);
Call(setView_74, V.Undef, Call(lerp_19, V.Undef, GetC(mv_134, "a0", ref _ic1278[245]), GetC(mv_134, "a1", ref _ic1278[246]), e_1277), Call(lerp_19, V.Undef, GetC(mv_134, "d0", ref _ic1278[247]), GetC(mv_134, "d1", ref _ic1278[248]), e_1277));
lastHx_92 = V.Null;
if (GeN(u_1276, 1D)) {
mv_134 = V.Null;
InvokeC(GetC(court_80, "classList", ref _ic1278[249]), "remove", ref _mc1279[108], ((V)("yg-cam")));
Call(redraw_135, V.Undef, (false ? V.True : V.False));
} else {
Call(redraw_135, V.Undef, (!(!(Truthy(GetC(YG_16, "camLite", ref _ic1278[250])))) ? V.True : V.False));
}
return default;
}, 1, "stepMove", false);
goSpot_138 = Fn((V _self1280, int _argc1281, V i_1287, V _a1284, V _a1285, V _a1286, V[] _rest1282) => {
MC[] _mc1291 = _mc;
IC[] _ic1290 = _ic;
V a_1288 = default;
V d_1289 = default;
if (_self1280.IsNullish) _self1280 = GlobalV;
if (Truthy(mv_134)) {
mv_134 = V.Null;
InvokeC(GetC(court_80, "classList", ref _ic1290[251]), "remove", ref _mc1291[109], ((V)("yg-cam")));
}
spot_131 = (ToNum(i_1287) % ToNum(GetLen(SPOTS_129)));
atSpot_132 = 0D;
wantMove_133 = (false ? V.True : V.False);
{ V _t1292 = GetIdx(SPOTS_129, spot_131);
{ V _t1293 = ListOf(_t1292);
{ V _t1294 = GetIdx(_t1293, 0D);
a_1288 = _t1294; }
{ V _t1295 = GetIdx(_t1293, 1D);
d_1289 = _t1295; }
} }
if (Truthy((((SEq(a_1288, GetC(V_55, "a", ref _ic1290[252])) && SEq(d_1289, GetC(V_55, "d", ref _ic1290[253]))) ? V.True : V.False) is var _t1296 && !Truthy(_t1296) ? _t1296 : GetC(court_80, "firstChild", ref _ic1290[254])))) {
return default;
}
Call(setView_74, V.Undef, a_1288, d_1289);
lastHx_92 = V.Null;
Call(redraw_135, V.Undef, (false ? V.True : V.False));
return default;
}, 1, "goSpot", false);
poseMe_139 = Fn((V _self1297, int _argc1298, V t_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
MC[] _mc1326 = _mc;
IC[] _ic1312 = _ic;
V E_1305 = default;
double tc_1306 = 0;
double tm_1307 = 0;
double yw_1308 = 0;
if (_self1297.IsNullish) _self1297 = GlobalV;
E_1305 = Lit(ref _sh[122], _ln[122], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_110)) {
V u_1309 = default;
V k_1310 = default;
V w_1311 = default;
u_1309 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1304) - ToNum(GetC(thr_110, "t0", ref _ic1312[255]))) / Max(1D, (ToNum(GetC(thr_110, "tL", ref _ic1312[256])) - ToNum(GetC(thr_110, "t0", ref _ic1312[257]))))))), ((V)(0D)), ((V)(1D)));
k_1310 = GetC(thr_110, "k", ref _ic1312[258]);
w_1311 = Lit(ref _sh[123], _ln[123], ((V)((128D - (34D * ToNum(k_1310))))), ((V)((128D - (34D * ToNum(k_1310))))), ((V)(((-1.6) * ToNum(k_1310)))), ((V)((0.12 * ToNum(k_1310)))));
E_1305 = Lit(ref _sh[124], _ln[124], Call(lerp_19, V.Undef, GetC(w_1311, "armL", ref _ic1312[259]), ((V)(172D)), ((V)(H1313(ToNum(u_1309))))), Call(lerp_19, V.Undef, GetC(w_1311, "armR", ref _ic1312[260]), ((V)(172D)), ((V)(H1313(ToNum(u_1309))))), Call(lerp_19, V.Undef, GetC(w_1311, "lift", ref _ic1312[261]), ((V)(7D)), ((V)(H1313(ToNum(u_1309))))), Call(lerp_19, V.Undef, GetC(w_1311, "sq", ref _ic1312[262]), ((V)((-0.1))), ((V)(H1313(ToNum(u_1309))))), ((V)(((ToNum(GetC(thr_110, "a", ref _ic1312[263])) * 6D) * (1D - ToNum(u_1309))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_111 is var _t1315 && !Truthy(_t1315) ? _t1315 : (((ToNum(t_1304) - ToNum(GetC(lastThrow_111, "tL", ref _ic1312[264]))) < 900D) ? V.True : V.False)))) {
double tt_1316 = 0;
double up_1317 = 0;
tt_1316 = (ToNum(t_1304) - ToNum(GetC(lastThrow_111, "tL", ref _ic1312[265])));
up_1317 = ((tt_1316 < 360D) ? 1D : (1D - ToNum(Call(SM_66, V.Undef, ((V)(((tt_1316 - 360D) / 360D)))))));
SetC(E_1305, "armL", SetC(E_1305, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1317))), ref _ic1312[266]), ref _ic1312[267]);
SetC(E_1305, "lift", ((V)(((tt_1316 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1316 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_66, V.Undef, ((V)((tt_1316 / 380D))))))) : 0D))), ref _ic1312[268]);
SetC(E_1305, "sq", ((V)(((tt_1316 < 380D) ? ((-0.1) * (1D - (tt_1316 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1316 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic1312[269]);
}
}
if (Truthy((held_102 is var _t1318 && !Truthy(_t1318) ? _t1318 : (!(Truthy(thr_110)) ? V.True : V.False)))) {
double k_1319 = 0;
V kk_1320 = default;
V born_1321 = default;
k_1319 = (Truthy(mv_134) ? 0D : READY_63);
kk_1320 = SetC(held_102, "kk", Call(lerp_19, V.Undef, (GetC(held_102, "kk", ref _ic1312[270]) is var _t1322 && Truthy(_t1322) ? _t1322 : ((V)(0D))), ((V)(k_1319)), ((V)(0.2))), ref _ic1312[271]);
born_1321 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1304) - ToNum(GetC(held_102, "born", ref _ic1312[272]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_1305, "armL", Call(lerp_19, V.Undef, GetC(E_1305, "armL", ref _ic1312[273]), ((V)((128D - (34D * ToNum(kk_1320))))), born_1321), ref _ic1312[274]);
SetC(E_1305, "armR", Call(lerp_19, V.Undef, GetC(E_1305, "armR", ref _ic1312[275]), ((V)((128D - (34D * ToNum(kk_1320))))), born_1321), ref _ic1312[276]);
OpSetC(E_1305, "sq", 0, ((V)((0.12 * ToNum(kk_1320)))), ref _ic1312[277]);
OpSetC(E_1305, "lift", 0, ((V)(((-1.6) * ToNum(kk_1320)))), ref _ic1312[278]);
OpSetC(E_1305, "tilt", 0, ((V)(((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(tg_115, "u", ref _ic1312[279])) * 1.5))), ((V)((-1D))), ((V)(1D)))) * 3D) * ToNum(born_1321)))), ref _ic1312[280]);
}
tc_1306 = (ToNum(t_1304) - ToNum(cheerT_106));
if ((tc_1306 < 700D)) {
double u_1323 = 0;
double s_1324 = 0;
u_1323 = (tc_1306 / 700D);
s_1324 = FdLibm.Sin((u_1323 * System.Math.PI));
OpSetC(E_1305, "lift", 0, ((V)((s_1324 * 9D))), ref _ic1312[281]);
SetC(E_1305, "armL", Call(lerp_19, V.Undef, GetC(E_1305, "armL", ref _ic1312[282]), ((V)((150D + (20D * FdLibm.Sin((tc_1306 / 60D)))))), ((V)(s_1324))), ref _ic1312[283]);
SetC(E_1305, "armR", Call(lerp_19, V.Undef, GetC(E_1305, "armR", ref _ic1312[284]), ((V)((150D - (20D * FdLibm.Sin((tc_1306 / 60D)))))), ((V)(s_1324))), ref _ic1312[285]);
SetC(E_1305, "smile", ((V)(s_1324)), ref _ic1312[286]);
}
tm_1307 = (ToNum(t_1304) - ToNum(missT_107));
if (((tm_1307 < 600D) && (tc_1306 > 700D))) {
double s_1325 = 0;
s_1325 = FdLibm.Sin(((tm_1307 / 600D) * System.Math.PI));
OpSetC(E_1305, "sq", 0, ((V)((0.05 * s_1325))), ref _ic1312[287]);
OpSetC(E_1305, "armL", 1, ((V)((14D * s_1325))), ref _ic1312[288]);
OpSetC(E_1305, "armR", 1, ((V)((14D * s_1325))), ref _ic1312[289]);
}
InvokeC(me_98, "pose", ref _mc1326[110], E_1305);
yw_1308 = (((180D - ((ToNum(Add(PH0_72, GetC(V_55, "a", ref _ic1312[290]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1304) / 900D)) * 4D)) + (ToNum(GetC(E_1305, "tilt", ref _ic1312[291])) * 0.6));
if (Truthy(mv_134)) {
V u_1327 = default;
double w_1328 = 0;
u_1327 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1304) - ToNum(GetC(mv_134, "t0", ref _ic1312[292]))) / ToNum(GetC(mv_134, "ms", ref _ic1312[293]))))), ((V)(0D)), ((V)(1D)));
w_1328 = FdLibm.Sin((System.Math.PI * ToNum(u_1327)));
yw_1308 = (yw_1308 - ((ToNum(GetC(mv_134, "dir", ref _ic1312[294])) * 72D) * w_1328));
InvokeC(me_98, "walk", ref _mc1326[111], ((V)((ToNum(t_1304) - ToNum((GetC(mv_134, "lt", ref _ic1312[295]) is var _t1329 && Truthy(_t1329) ? _t1329 : t_1304))))), ((V)((0.4 + (0.6 * w_1328)))), ((V)(0D)));
SetC(mv_134, "lt", t_1304, ref _ic1312[296]);
}
InvokeC(me_98, "yaw", ref _mc1326[112], ((V)(yw_1308)));
return default;
}, 1, "poseMe", false);
pawsAt_140 = FnTup((V _self1330, int _argc1331, V _a1333, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
IC[] _ic1346 = _ic;
V I_1337 = default;
V L_1338 = default;
V R_1339 = default;
V sz_1340 = default;
double sx_1341 = 0;
double sy_1342 = 0;
V zc_1343 = default;
Tup p0_1344 = default;
Tup w_1345 = default;
if (_self1330.IsNullish) _self1330 = GlobalV;
I_1337 = GetC(me_98, "I", ref _ic1346[297]);
L_1338 = ((I_1337 is var _t1347 && !Truthy(_t1347) ? _t1347 : GetC(I_1337, "W", ref _ic1346[298])) is var _t1348 && !Truthy(_t1348) ? _t1348 : GetC(GetC(I_1337, "W", ref _ic1346[299]), "pawL", ref _ic1346[300]));
R_1339 = ((I_1337 is var _t1349 && !Truthy(_t1349) ? _t1349 : GetC(I_1337, "W", ref _ic1346[301])) is var _t1350 && !Truthy(_t1350) ? _t1350 : GetC(GetC(I_1337, "W", ref _ic1346[302]), "pawR", ref _ic1346[303]));
if (((!(Truthy(L_1338)) || !(Truthy(R_1339))) || !(IsFiniteV(Add(Add(Add(GetI(L_1338, 0), GetI(L_1338, 1)), GetI(R_1339, 0)), GetI(R_1339, 1)))))) {
return Tup.Of(V.Null);
}
sz_1340 = GetC(me_98, "size", ref _ic1346[304]);
sx_1341 = ((ToNum(GetC(me_98, "x", ref _ic1346[305])) - (ToNum(sz_1340) / 2D)) + ((ToNum(Add(GetI(L_1338, 0), GetI(R_1339, 0))) / 200D) * ToNum(sz_1340)));
sy_1342 = ((ToNum(GetC(me_98, "y", ref _ic1346[306])) - (ToNum(sz_1340) * 0.93)) + ((ToNum(Add(GetI(L_1338, 1), GetI(R_1339, 1))) / 200D) * ToNum(sz_1340)));
zc_1343 = CallT(toC_56, V.Undef, GetI(HOLD_69, 0), GetI(HOLD_69, 2)).Get(1);
p0_1344 = CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), zc_1343);
w_1345 = CallT(fromC_57, V.Undef, ((V)(((sx_1341 - ToNum(p0_1344.Get(0))) / ToNum(p0_1344.Get(2))))), zc_1343);
return new Tup(w_1345.Get(0), ((V)((((ToNum(p0_1344.Get(1)) - sy_1342) / ToNum(p0_1344.Get(2))) + (BR_43 * 0.3)))), w_1345.Get(1));
return default;
}, 0, "pawsAt", false);
{ V _t1351 = ctx_37;
if (_t1351.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1351));
{ V _t1352 = Get(_t1351, "bg");
bg_38 = _t1352; }
{ V _t1353 = Get(_t1351, "W");
W_39 = _t1353; }
{ V _t1354 = Get(_t1351, "H");
H_40 = _t1354; } }
P0_41 = InvokeC(YG_16, "cam", ref _mc1355[113], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
G_42 = 9.8;
BR_43 = 0.12;
RR_44 = 0.23;
RT_45 = 0.018;
RY_46 = 3.05;
RZ_47 = 5D;
BZ_48 = 5.38;
PZ_49 = 5.72;
BT_50 = 4D;
SQY_51 = (BT_50 - (1.07 * 0.5235));
GZ_52 = 7.6;
DW_53 = 4.2;
D0_54 = (RZ_47 - 1.2);
V_55 = Lit(ref _sh[125], _ln[125], ((V)(0D)), ((V)(D0_54)), ((V)(1D)), ((V)(0D)));
toC_56 = FnTup((V _arrowThis1364, int _argc1356, V x_1362, V z_1363, V _a1360, V _a1361, V[] _rest1357) => {
IC[] _ic1366 = _ic;
double dz_1365 = 0;
dz_1365 = (ToNum(z_1363) - RZ_47);
return new Tup(((V)(((ToNum(x_1362) * ToNum(GetC(V_55, "c", ref _ic1366[307]))) + (dz_1365 * ToNum(GetC(V_55, "s", ref _ic1366[308])))))), ((V)((((ToNum(Add(((V)(RZ_47)), GetC(V_55, "d", ref _ic1366[309]))) - D0_54) - (ToNum(x_1362) * ToNum(GetC(V_55, "s", ref _ic1366[310])))) + (dz_1365 * ToNum(GetC(V_55, "c", ref _ic1366[311])))))));
return default;
}, 2, "", true);
fromC_57 = FnTup((V _arrowThis1375, int _argc1367, V x_1373, V z_1374, V _a1371, V _a1372, V[] _rest1368) => {
IC[] _ic1377 = _ic;
double zr_1376 = 0;
zr_1376 = (((ToNum(z_1374) - RZ_47) - ToNum(GetC(V_55, "d", ref _ic1377[312]))) + D0_54);
return new Tup(((V)(((ToNum(x_1373) * ToNum(GetC(V_55, "c", ref _ic1377[313]))) - (zr_1376 * ToNum(GetC(V_55, "s", ref _ic1377[314])))))), ((V)(((RZ_47 + (ToNum(x_1373) * ToNum(GetC(V_55, "s", ref _ic1377[315])))) + (zr_1376 * ToNum(GetC(V_55, "c", ref _ic1377[316])))))));
return default;
}, 2, "", true);
P_58 = Fn((V _arrowThis1387, int _argc1378, V x_1384, V y_1385, V z_1386, V _a1383, V[] _rest1379) => {
Tup c_1388 = default;
c_1388 = CallT(toC_56, V.Undef, x_1384, z_1386);
return Call(P0_41, V.Undef, c_1388.Get(0), y_1385, c_1388.Get(1));
return default;
}, 3, "", true);
FZ_59 = 0.95;
PX_60 = 0D;
TH_61 = ((62D * System.Math.PI) / 180D);
THROW_62 = 120D;
READY_63 = 0D;
DT_64 = (1D / 240D);
LIFE_65 = 3.2;
SM_66 = GetC(YG_16, "SM", ref _ic1389[317]);
eo_67 = Fn((V _arrowThis1396, int _argc1390, V u_1314, V _a1393, V _a1394, V _a1395, V[] _rest1391) => {
return ((V)((1D - ((1D - ToNum(u_1314)) * (1D - ToNum(u_1314))))));
}, 1, "", true);
ei_68 = Fn((V _arrowThis1404, int _argc1397, V u_1403, V _a1400, V _a1401, V _a1402, V[] _rest1398) => {
return ((V)((ToNum(u_1403) * ToNum(u_1403))));
}, 1, "", true);
HOLD_69 = V.Undef;
REL_70 = V.Undef;
L0_71 = V.Undef;
PH0_72 = V.Undef;
vMid_73 = V.Undef;
Call(setView_74, V.Undef, ((V)(0D)), ((V)(D0_54)));
AMP_75 = 0.75;
W1_76 = 0.9;
W2_77 = 1.35;
M_78 = Lit(ref _sh[126], _ln[126], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_79 = Fn((V _arrowThis1412, int _argc1405, V t_1411, V _a1408, V _a1409, V _a1410, V[] _rest1406) => {
IC[] _ic1415 = _ic;
double a_1413 = 0;
double ph_1414 = 0;
if (Truthy((GetC(api_141, "_still", ref _ic1415[318]) is var _t1416 && Truthy(_t1416) ? _t1416 : (Le(t_1411, GetC(M_78, "t1", ref _ic1415[319])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1413 = (AMP_75 * Min(1D, ((ToNum(t_1411) - ToNum(GetC(M_78, "t1", ref _ic1415[320]))) / 1500D)));
ph_1414 = (Le(t_1411, GetC(M_78, "t2", ref _ic1415[325])) ? (((ToNum(t_1411) - ToNum(GetC(M_78, "t1", ref _ic1415[321]))) / 1000D) * W1_76) : ((((ToNum(GetC(M_78, "t2", ref _ic1415[322])) - ToNum(GetC(M_78, "t1", ref _ic1415[323]))) / 1000D) * W1_76) + (((ToNum(t_1411) - ToNum(GetC(M_78, "t2", ref _ic1415[324]))) / 1000D) * W2_77)));
return ((V)((FdLibm.Sin(ph_1414) * a_1413)));
return default;
}, 1, "", true);
court_80 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[127], _ln[127], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1389[326]), "insertBefore", ref _mc1355[114], court_80, bg_38);
Call(drawCourt_81, V.Undef, court_80);
shG_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
hoopG_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
backG_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
tgL_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
slotB_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
frontG_87 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
slotH_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
{
V d_1417 = default;
d_1417 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_1417, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a8781e\"/><stop offset=\"0.45\" stop-color=\"#f6d677\"/><stop offset=\"1\" stop-color=\"#a8781e\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1389[327]);
}
hx_89 = ((V)(0D));
netSw_90 = 0D;
netAt_91 = ((V)((-9D)));
lastHx_92 = V.Null;
posAt_97 = FnTup((V _arrowThis1426, int _argc1418, V S1_1424, V t_1425, V _a1422, V _a1423, V[] _rest1419) => {
IC[] _ic1432 = _ic;
V f_1427 = default;
double i_1428 = 0;
double u_1429 = 0;
V A_1430 = default;
V B_1431 = default;
f_1427 = Call(cl_18, V.Undef, ((V)((ToNum(t_1425) / DT_64))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_1424, "pos", ref _ic1432[328]))) - 1.001))));
i_1428 = System.Math.Floor(ToNum(f_1427));
u_1429 = (ToNum(f_1427) - i_1428);
A_1430 = GetIdx(GetC(S1_1424, "pos", ref _ic1432[329]), i_1428);
B_1431 = GetIdx(GetC(S1_1424, "pos", ref _ic1432[330]), (i_1428 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_1430, 0), GetI(B_1431, 0), ((V)(u_1429))), Call(lerp_19, V.Undef, GetI(A_1430, 1), GetI(B_1431, 1), ((V)(u_1429))), Call(lerp_19, V.Undef, GetI(A_1430, 2), GetI(B_1431, 2), ((V)(u_1429))));
return default;
}, 2, "", true);
me_98 = InvokeC(ctx_37, "creature", ref _mc1355[115], GetC(ctx_37, "playerKey", ref _ic1389[331]), Lit(ref _sh[128], _ln[128], ((V)(180D))));
f0_99 = CallT(P_58, V.Undef, ((V)(PX_60)), ((V)(0D)), ((V)((0.25 + FZ_59))));
InvokeC(me_98, "set", ref _mc1355[116], f0_99.Get(0), f0_99.Get(1), ((V)((1.12 * ToNum(f0_99.Get(2))))));
meSh_100 = Invoke(YG_16, "shadow", shG_82, Add(f0_99.Get(0), ((V)(((10D * ToNum(f0_99.Get(2))) / 101.4)))), ((V)((ToNum(f0_99.Get(1)) - 2D))), ((V)(((46D * ToNum(f0_99.Get(2))) / 101.4))), ((V)(0.2)));
balls_101 = Arr();
held_102 = V.Null;
nextAt_103 = 0D;
streak_104 = 0D;
fire_105 = 0D;
cheerT_106 = ((V)((-9D)));
missT_107 = ((V)((-9D)));
made_108 = 0D;
tNow_109 = ((V)(0D));
thr_110 = V.Null;
lastThrow_111 = V.Null;
clangAt_112 = ((V)(0D));
tg_115 = Lit(ref _sh[129], _ln[129], ((V)((-0.6))), ((V)(1D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)));
TA_116 = 0.6;
TV_117 = Fn((V _arrowThis1439, int _argc1433, V _a1435, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
IC[] _ic1440 = _ic;
return ((V)((GeN(GetC(ctx_37, "score", ref _ic1440[333]), 50D) ? 0.8 : (LtN(GetC(M_78, "t1", ref _ic1440[332]), double.PositiveInfinity) ? 0.7 : 0.6))));
}, 0, "", true);
tgG_120 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[130], _ln[130], ((V)("hidden"))), tgL_85);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[131], _ln[131], ((V)(1.3)), ((V)(0.7)), ((V)(0.13)), ((V)("#3d1268")), ((V)(0.18))), tgG_120);
tRed_121 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgG_120);
tGreen_122 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[132], _ln[132], ((V)("hidden"))), tgG_120);
InvokeC(Arr(Arr(tRed_121, ((V)("#e8332e"))), Arr(tGreen_122, ((V)("#2fbf5c")))), "forEach", ref _mc1355[118], Fn((V _arrowThis1452, int _argc1441, V _a1443, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1465 = _mc;
V g_1449 = default;
V red_1451 = default;
{ V _t1447 = ListOf(_a1443);
{ V _t1448 = GetIdx(_t1447, 0D);
g_1449 = _t1448; }
{ V _t1450 = GetIdx(_t1447, 1D);
red_1451 = _t1450; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[133], _ln[133], ((V)(1D)), red_1451, ((V)("#3d1268")), ((V)(0.14))), g_1449);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_1451), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_1451)), "forEach", ref _mc1465[117], Fn((V _arrowThis1464, int _argc1453, V _a1455, V _a1456, V _a1457, V _a1458, V[] _rest1454) => {
V q_1461 = default;
V c_1463 = default;
{ V _t1459 = ListOf(_a1455);
{ V _t1460 = GetIdx(_t1459, 0D);
q_1461 = _t1460; }
{ V _t1462 = GetIdx(_t1459, 1D);
c_1463 = _t1462; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[134], _ln[134], q_1461, c_1463), g_1449);
}, 1, "", true));
return default;
}, 1, "", true));
SPOTS_129 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_54))), Arr(((V)(32D)), ((V)(D0_54))), Arr(((V)(52D)), ((V)((D0_54 - 0.1)))), Arr(((V)(0D)), ((V)((D0_54 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_54 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_54)))), "map", ref _mc1355[119], FnTup((V _arrowThis1477, int _argc1466, V _a1468, V _a1469, V _a1470, V _a1471, V[] _rest1467) => {
V a_1474 = default;
V d_1476 = default;
{ V _t1472 = ListOf(_a1468);
{ V _t1473 = GetIdx(_t1472, 0D);
a_1474 = _t1473; }
{ V _t1475 = GetIdx(_t1472, 1D);
d_1476 = _t1475; }
}
return new Tup(((V)(((ToNum(a_1474) * System.Math.PI) / 180D))), d_1476);
}, 1, "", true));
moveMs_130 = Fn((V _arrowThis1484, int _argc1478, V a0_1267, V a1_1266, V _a1482, V _a1483, V[] _rest1479) => {
return ((V)(Round((700D + (((14D * System.Math.Abs((ToNum(a1_1266) - ToNum(a0_1267)))) * 180D) / System.Math.PI)))));
}, 2, "", true);
spot_131 = 0D;
atSpot_132 = 0D;
wantMove_133 = (false ? V.True : V.False);
mv_134 = V.Null;
api_141 = NewObj(19).Put("start", Fn((V _self1485, int _argc1486, V _a1488, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
MC[] _mc1492 = _mc;
IC[] _ic1503 = _ic;
if (_self1485.IsNullish) _self1485 = GlobalV;
InvokeC(ctx_37, "hearts", ref _mc1492[120], ((V)(3D)));
InvokeC(ctx_37, "timer", ref _mc1492[121], ((V)("0")), ((V)("hoop")));
Call(goSpot_138, V.Undef, ((V)(0D)));
if (!(Truthy(held_102))) {
held_102 = Call(mkBall_113, V.Undef);
}
InvokeC(balls_101, "forEach", ref _mc1492[124], Fn((V _arrowThis1500, int _argc1493, V b_1499, V _a1496, V _a1497, V _a1498, V[] _rest1494) => {
MC[] _mc1502 = _mc;
IC[] _ic1501 = _ic;
InvokeC(GetC(b_1499, "g", ref _ic1501[334]), "remove", ref _mc1502[122]);
InvokeC(GetC(b_1499, "sh", ref _ic1501[335]), "remove", ref _mc1502[123]);
return default;
}, 1, "", true));
balls_101 = Arr();
streak_104 = 0D;
fire_105 = 0D;
made_108 = 0D;
SetC(M_78, "t1", SetC(M_78, "t2", ((V)(double.PositiveInfinity)), ref _ic1503[336]), ref _ic1503[337]);
hx_89 = ((V)(0D));
lastHx_92 = V.Null;
thr_110 = V.Null;
SetC(tg_115, "u", ((V)((-0.6))), ref _ic1503[338]);
SetC(tg_115, "dir", ((V)(1D)), ref _ic1503[339]);
SetC(tg_115, "lt", ((V)((-1D))), ref _ic1503[340]);
SetC(tg_115, "ok", ((V)(0D)), ref _ic1503[341]);
SetC(tg_115, "tL", ((V)((-1D))), ref _ic1503[342]);
SetC(tg_115, "stop", ((V)(0D)), ref _ic1503[343]);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1504, int _argc1505, V _a1507, V _a1508, V _a1509, V _a1510, V[] _rest1506) => {
IC[] _ic1511 = _ic;
if (_self1504.IsNullish) _self1504 = GlobalV;
if (Truthy((mv_134 is var _t1512 && Truthy(_t1512) ? _t1512 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1511[344]))) ? V.True : V.False)))) {
return default;
}
Call(shoot_124, V.Undef);
return default;
}, 0, "down", false)).Put("key", Fn((V _self1513, int _argc1514, V k_1520, V dn_1521, V _a1518, V _a1519, V[] _rest1515) => {
IC[] _ic1523 = _ic;
if (_self1513.IsNullish) _self1513 = GlobalV;
if (Truthy((dn_1521 is var _t1522 && !Truthy(_t1522) ? _t1522 : ((SEqS(k_1520, " ") || SEqS(k_1520, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy(GetC(ctx_37, "playing", ref _ic1523[345]))) {
Call(shoot_124, V.Undef);
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_shoot", Fn((V _arrowThis1530, int _argc1524, V _a1526, V _a1527, V _a1528, V _a1529, V[] _rest1525) => {
return Call(shoot_124, V.Undef);
}, 0, "_shoot", true)).Put("_tg", Fn((V _arrowThis1537, int _argc1531, V _a1533, V _a1534, V _a1535, V _a1536, V[] _rest1532) => {
IC[] _ic1538 = _ic;
return Lit(ref _sh[135], _ln[135], Add(hx_89, GetC(tg_115, "u", ref _ic1538[346])), GetC(tg_115, "u", ref _ic1538[347]), GetC(tg_115, "ok", ref _ic1538[348]), GetC(tg_115, "dir", ref _ic1538[349]));
}, 0, "_tg", true)).Put("_tgAt", Fn((V _arrowThis1546, int _argc1539, V u_1545, V _a1542, V _a1543, V _a1544, V[] _rest1540) => {
IC[] _ic1547 = _ic;
SetC(tg_115, "u", u_1545, ref _ic1547[350]);
return default;
}, 1, "_tgAt", true)).Put("_sim", Fn((V _arrowThis1555, int _argc1548, V d_1554, V _a1551, V _a1552, V _a1553, V[] _rest1549) => {
IC[] _ic1559 = _ic;
V tL_1556 = default;
V A1_1557 = default;
V S1_1558 = default;
tL_1556 = Add(tNow_109, ((V)(THROW_62)));
A1_1557 = Call(aimAt_96, V.Undef, d_1554, tL_1556);
S1_1558 = Call(sim_95, V.Undef, GetC(A1_1557, "v", ref _ic1559[351]), GetC(A1_1557, "ph", ref _ic1559[352]), tL_1556);
return Lit(ref _sh[136], _ln[136], GetC(S1_1558, "scored", ref _ic1559[353]), GetC(S1_1558, "swish", ref _ic1559[354]));
return default;
}, 1, "_sim", true)).Put("_balls", Fn((V _arrowThis1566, int _argc1560, V _a1562, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
MC[] _mc1576 = _mc;
return InvokeC(balls_101, "map", ref _mc1576[125], FnTup((V _arrowThis1574, int _argc1567, V b_1573, V _a1570, V _a1571, V _a1572, V[] _rest1568) => {
IC[] _ic1575 = _ic;
return new Tup(GetC(GetC(b_1573, "S", ref _ic1575[355]), "scored", ref _ic1575[356]), GetC(b_1573, "fired", ref _ic1575[357]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_78).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1583, int _argc1577, V _a1579, V _a1580, V _a1581, V _a1582, V[] _rest1578) => {
return ((((!(!(Truthy(held_102))) && !(Truthy(thr_110))) && !(Truthy(mv_134))) && !(Truthy(wantMove_133))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1584, int _argc1585, V _a1587, V _a1588, V _a1589, V _a1590, V[] _rest1586) => {
MC[] _mc1591 = _mc;
if (_self1584.IsNullish) _self1584 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc1591[126], Lit(ref _sh[137], _ln[137], ((V)(JsStrBuf.Begin().N(made_108).S(" basket").S(((made_108 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1592, int _argc1593, V st_1599, V _a1596, V _a1597, V _a1598, V[] _rest1594) => {
if (_self1592.IsNullish) _self1592 = GlobalV;
if (GeN(st_1599, 2D)) {
cheerT_106 = tNow_109;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1600, int _argc1601, V _a1603, V _a1604, V _a1605, V _a1606, V[] _rest1602) => {
MC[] _mc1607 = _mc;
if (_self1600.IsNullish) _self1600 = GlobalV;
InvokeC(court_80, "remove", ref _mc1607[127]);
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1614, int _argc1608, V _a1610, V _a1611, V _a1612, V _a1613, V[] _rest1609) => {
IC[] _ic1615 = _ic;
return Lit(ref _sh[138], _ln[138], ((V)(spot_131)), ((V)(atSpot_132)), GetC(V_55, "a", ref _ic1615[358]), GetC(V_55, "d", ref _ic1615[359]), (!(!(Truthy(mv_134))) ? V.True : V.False), (Truthy(mv_134) ? GetC(mv_134, "ms", ref _ic1615[360]) : ((V)(0D))));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1623, int _argc1616, V i_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
return Call(goSpot_138, V.Undef, i_1622);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1630, int _argc1624, V _a1626, V _a1627, V _a1628, V _a1629, V[] _rest1625) => {
if (!(Truthy(mv_134))) {
Call(startMove_136, V.Undef, tNow_109);
Call(stepMove_137, V.Undef, tNow_109);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1637, int _argc1631, V _a1633, V _a1634, V _a1635, V _a1636, V[] _rest1632) => {
return tNow_109;
}, 0, "_now", true)).Put("update", Fn((V _self1638, int _argc1639, V dt_1645, V t_1646, V _a1643, V _a1644, V[] _rest1640) => {
MC[] _mc1660 = _mc;
IC[] _ic1649 = _ic;
if (_self1638.IsNullish) _self1638 = GlobalV;
tNow_109 = t_1646;
hx_89 = Call(hxAt_79, V.Undef, t_1646);
Call(schedule_128, V.Undef);
if (Truthy(((((wantMove_133 is var _t1647 && !Truthy(_t1647) ? _t1647 : (!(Truthy(mv_134)) ? V.True : V.False)) is var _t1648 && !Truthy(_t1648) ? _t1648 : (!(Truthy(thr_110)) ? V.True : V.False)) is var _t1650 && !Truthy(_t1650) ? _t1650 : GetC(ctx_37, "playing", ref _ic1649[361])) is var _t1661 && !Truthy(_t1661) ? _t1661 : InvokeC(balls_101, "every", ref _mc1660[128], Fn((V _arrowThis1658, int _argc1651, V b_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
IC[] _ic1659 = _ic;
return (Truthy(GetC(GetC(b_1657, "S", ref _ic1659[366]), "scored", ref _ic1659[367])) ? (Gt(((V)(((ToNum(t_1646) - ToNum(GetC(b_1657, "tl", ref _ic1659[362]))) / 1000D))), Add(GetC(GetC(b_1657, "S", ref _ic1659[363]), "tScore", ref _ic1659[364]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1657, "missed", ref _ic1659[365]));
}, 1, "", true))))) {
Call(startMove_136, V.Undef, t_1646);
}
Call(stepMove_137, V.Undef, t_1646);
if (Truthy(((((!(Truthy(held_102)) && !(Truthy(thr_110))) && GtN(t_1646, nextAt_103)) ? V.True : V.False) is var _t1662 && !Truthy(_t1662) ? _t1662 : GetC(ctx_37, "playing", ref _ic1649[368])))) {
held_102 = Call(mkBall_113, V.Undef);
SetC(held_102, "pop", ((V)(0D)), ref _ic1649[369]);
}
if (Truthy((held_102 is var _t1663 && !Truthy(_t1663) ? _t1663 : (!GetC(held_102, "pop", ref _ic1649[370]).IsNullish ? V.True : V.False)))) {
SetC(held_102, "pop", ((V)(Min(1D, ((ToNum(t_1646) - ToNum(GetC(held_102, "born", ref _ic1649[371]))) / 220D)))), ref _ic1649[372]);
if (GeN(GetC(held_102, "pop", ref _ic1649[373]), 1D)) {
SetC(held_102, "pop", V.Null, ref _ic1649[374]);
}
}
if (Truthy((thr_110 is var _t1664 && !Truthy(_t1664) ? _t1664 : (Ge(t_1646, GetC(thr_110, "tL", ref _ic1649[375])) ? V.True : V.False)))) {
Call(launch_125, V.Undef);
}
if (Truthy(held_102)) {
if (Truthy(thr_110)) {
V u_1665 = default;
double e_1666 = 0;
u_1665 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1646) - ToNum(GetC(thr_110, "t0", ref _ic1649[376]))) / Max(1D, (ToNum(GetC(thr_110, "tL", ref _ic1649[377])) - ToNum(GetC(thr_110, "t0", ref _ic1649[378]))))))), ((V)(0D)), ((V)(1D)));
e_1666 = H1667(ToNum(u_1665));
SetC(held_102, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_110, "from", ref _ic1649[379]), 0), GetI(REL_70, 0), ((V)(e_1666))), ref _ic1649[380]);
SetC(held_102, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_110, "from", ref _ic1649[381]), 1), GetI(REL_70, 1), ((V)(e_1666))), ref _ic1649[382]);
SetC(held_102, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_110, "from", ref _ic1649[383]), 2), GetI(REL_70, 2), ((V)(e_1666))), ref _ic1649[384]);
} else {
V kk_1668 = default;
V pw_1669 = default;
kk_1668 = (GetC(held_102, "kk", ref _ic1649[385]) is var _t1670 && Truthy(_t1670) ? _t1670 : ((V)(0D)));
pw_1669 = Call(pawsAt_140, V.Undef);
if (Truthy(pw_1669)) {
SetC(held_102, "x", GetI(pw_1669, 0), ref _ic1649[386]);
SetC(held_102, "y", GetI(pw_1669, 1), ref _ic1649[387]);
SetC(held_102, "z", GetI(pw_1669, 2), ref _ic1649[388]);
} else {
SetC(held_102, "x", GetI(HOLD_69, 0), ref _ic1649[389]);
SetC(held_102, "y", ((V)(((ToNum(GetI(HOLD_69, 1)) - (0.22 * ToNum(kk_1668))) + ((FdLibm.Sin((ToNum(t_1646) / 400D)) * 0.012) * (1D - ToNum(kk_1668)))))), ref _ic1649[390]);
SetC(held_102, "z", ((V)((ToNum(GetI(HOLD_69, 2)) - (0.05 * ToNum(kk_1668))))), ref _ic1649[391]);
}
SetC(held_102, "fire", ((V)(((fire_105 > 0D) ? 1D : 0D))), ref _ic1649[392]);
}
}
{
foreach (V _k1671 in new JsIter(balls_101)) {
V b_1672 = default;
b_1672 = _k1671;
double tt_1673 = 0;
Tup p_1674 = default;
V behind_1675 = default;
V lay_1676 = default;
tt_1673 = ((ToNum(t_1646) - ToNum(GetC(b_1672, "tl", ref _ic1649[393]))) / 1000D);
p_1674 = CallT(posAt_97, V.Undef, GetC(b_1672, "S", ref _ic1649[394]), ((V)(tt_1673)));
SetC(b_1672, "x", p_1674.Get(0), ref _ic1649[395]);
SetC(b_1672, "y", p_1674.Get(1), ref _ic1649[396]);
SetC(b_1672, "z", p_1674.Get(2), ref _ic1649[397]);
SetC(b_1672, "spin", ((V)((tt_1673 * 9D))), ref _ic1649[398]);
while ((Lt(GetC(b_1672, "fired", ref _ic1649[399]), GetLen(GetC(GetC(b_1672, "S", ref _ic1649[400]), "ev", ref _ic1649[401]))) && LeN(GetI(GetK(GetC(GetC(b_1672, "S", ref _ic1649[402]), "ev", ref _ic1649[403]), GetC(b_1672, "fired", ref _ic1649[404])), 0), tt_1673))) {
V e_1677 = default;
e_1677 = GetI(GetIdx(GetC(GetC(b_1672, "S", ref _ic1649[405]), "ev", ref _ic1649[406]), IncM(b_1672, "fired", 1D, false)), 1);
if (SEqS(e_1677, "rim")) {
if (((ToNum(t_1646) - ToNum(clangAt_112)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1660[129]);
clangAt_112 = t_1646;
}
} else {
if ((SEqS(e_1677, "board") || SEqS(e_1677, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1660[130]);
} else {
if (SEqS(e_1677, "basket")) {
Call(basket_126, V.Undef, b_1672);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1672, "S", ref _ic1649[407]), "scored", ref _ic1649[408]))) && !(Truthy(GetC(b_1672, "missed", ref _ic1649[409])))) && ((tt_1673 >= 2.2) || (GeN(GetC(GetC(b_1672, "S", ref _ic1649[410]), "tGround", ref _ic1649[411]), 0D) && Ge(((V)(tt_1673)), GetC(GetC(b_1672, "S", ref _ic1649[412]), "tGround", ref _ic1649[413])))))) {
SetC(b_1672, "missed", ((V)(1D)), ref _ic1649[414]);
Call(missed_127, V.Undef);
}
behind_1675 = ((GtN(CallT(toC_56, V.Undef, GetC(b_1672, "x", ref _ic1649[415]), GetC(b_1672, "z", ref _ic1649[416])).Get(1), (ToNum(CallT(toC_56, V.Undef, ((V)(0D)), ((V)(RZ_47))).Get(1)) - 0.3)) && LtN(GetC(b_1672, "y", ref _ic1649[417]), (RY_46 + 0.9))) ? V.True : V.False);
lay_1676 = (Truthy(behind_1675) ? slotB_86 : slotH_88);
if (!SEq(GetC(GetC(b_1672, "g", ref _ic1649[418]), "parentNode", ref _ic1649[419]), lay_1676)) {
InvokeC(lay_1676, "appendChild", ref _mc1660[131], GetC(b_1672, "g", ref _ic1649[420]));
}
if (Truthy(((GetC(b_1672, "fire", ref _ic1649[421]) is var _t1678 && !Truthy(_t1678) ? _t1678 : (LtN(InvokeC(GV("Math", ref _ic1649[422]), "random", ref _mc1660[132]), 0.5) ? V.True : V.False)) is var _t1679 && !Truthy(_t1679) ? _t1679 : ((tt_1673 < 1.2) ? V.True : V.False)))) {
Tup s_1680 = default;
s_1680 = CallT(P_58, V.Undef, GetC(b_1672, "x", ref _ic1649[423]), GetC(b_1672, "y", ref _ic1649[424]), GetC(b_1672, "z", ref _ic1649[425]));
Invoke(ctx_37, "burst", s_1680.Get(0), s_1680.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[139], _ln[139], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_101 = InvokeC(balls_101, "filter", ref _mc1660[135], Fn((V _arrowThis1688, int _argc1681, V b_1687, V _a1684, V _a1685, V _a1686, V[] _rest1682) => {
MC[] _mc1690 = _mc;
IC[] _ic1689 = _ic;
if ((((ToNum(t_1646) - ToNum(GetC(b_1687, "tl", ref _ic1689[426]))) / 1000D) > LIFE_65)) {
InvokeC(GetC(b_1687, "g", ref _ic1689[427]), "remove", ref _mc1690[133]);
InvokeC(GetC(b_1687, "sh", ref _ic1689[428]), "remove", ref _mc1690[134]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(slideTarget_118, V.Undef, t_1646);
Call(judge_119, V.Undef, t_1646);
Call(drawTarget_123, V.Undef, t_1646);
Call(poseMe_139, V.Undef, t_1646);
Call(drawHoop_93, V.Undef, t_1646);
{
foreach (V _k1691 in new JsIter(new ArrBuilder().Add(held_102).Spread(balls_101).V)) {
V b_1692 = default;
b_1692 = _k1691;
if (Truthy(b_1692)) {
Call(drawBall_114, V.Undef, b_1692, t_1646);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_93, V.Undef, ((V)(0D)));
held_102 = Call(mkBall_113, V.Undef);
return api_141;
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
