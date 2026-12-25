// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // moveMs (yg-hoop.js:331), called directly
        static double H1265(double a0_1267, double a1_1266) { return Round((700D + (((14D * System.Math.Abs((a1_1266 - a0_1267))) * 180D) / System.Math.PI))); }
        // eo (yg-hoop.js:66), called directly
        static double H1313(double u_1314) { return (1D - ((1D - u_1314) * (1D - u_1314))); }
        // ei (yg-hoop.js:66), called directly
        static double H1667(double u_1403) { return (u_1403 * u_1403); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(433);
_mc = NewMC(146);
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
InvokeC(YG_16, "add", ref _mc1693[145], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Tap when the target turns green"))).Put("how", Arr(((V)("A red and white target slides across the hoop. It turns GREEN when a shot would go in.")), ((V)("Tap anywhere while it's green: the ball flies to it! It keeps sliding, so keep shooting.")), ((V)("Every basket is 2 coins. You have 3 hearts: a miss costs one. Three in a row = on fire, and a long combo wins extra coins!")), ((V)("Every 3 baskets you move to a new spot. From 20 points the hoop moves too: keep shooting!")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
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
double NEXT_63 = 0;
double READY_64 = 0;
double DT_65 = 0;
double LIFE_66 = 0;
V SM_67 = default;
V eo_68 = default;
V ei_69 = default;
V HOLD_70 = default;
V REL_71 = default;
V L0_72 = default;
V PH0_73 = default;
V vMid_74 = default;
V setView_75 = default;
double AMP_76 = 0;
double W1_77 = 0;
double W2_78 = 0;
V M_79 = default;
V hxAt_80 = default;
V court_81 = default;
V drawCourt_82 = default;
V shG_83 = default;
V hoopG_84 = default;
V backG_85 = default;
V tgL_86 = default;
V slotB_87 = default;
V frontG_88 = default;
V slotH_89 = default;
V hx_90 = default;
double netSw_91 = 0;
V netAt_92 = default;
V lastHx_93 = default;
V drawHoop_94 = default;
V stepB_95 = default;
V sim_96 = default;
V aimAt_97 = default;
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
V thr_111 = default;
V lastThrow_112 = default;
V clangAt_113 = default;
V mkBall_114 = default;
V drawBall_115 = default;
V tg_116 = default;
double TA_117 = 0;
V TV_118 = default;
V slideTarget_119 = default;
V judge_120 = default;
V tgG_121 = default;
V tRed_122 = default;
V tGreen_123 = default;
V drawTarget_124 = default;
V shoot_125 = default;
V launch_126 = default;
V basket_127 = default;
V missed_128 = default;
V schedule_129 = default;
V SPOTS_130 = default;
V moveMs_131 = default;
double spot_132 = 0;
double atSpot_133 = 0;
V wantMove_134 = default;
V mv_135 = default;
V redraw_136 = default;
V startMove_137 = default;
V stepMove_138 = default;
V goSpot_139 = default;
V poseMe_140 = default;
V pawsAt_141 = default;
V api_142 = default;
if (_self30.IsNullish) _self30 = GlobalV;
setView_75 = Fn((V _self143, int _argc144, V a_150, V d_151, V _a148, V _a149, V[] _rest145) => {
IC[] _ic159 = _ic;
double fx_152 = 0;
double fz_153 = 0;
double ux_154 = 0;
V uz_155 = default;
V dz_156 = default;
double dy_157 = 0;
double ct_158 = 0;
if (_self143.IsNullish) _self143 = GlobalV;
Object_assign(V_55, Lit(ref _sh[0], _ln[0], a_150, d_151, ((V)(FdLibm.Cos(ToNum(a_150)))), ((V)(FdLibm.Sin(ToNum(a_150))))));
fx_152 = (ToNum(d_151) * ToNum(GetC(V_55, "s", ref _ic159[5])));
fz_153 = (RZ_47 - (ToNum(d_151) * ToNum(GetC(V_55, "c", ref _ic159[6]))));
ux_154 = (-ToNum(GetC(V_55, "s", ref _ic159[7])));
uz_155 = GetC(V_55, "c", ref _ic159[8]);
HOLD_70 = Arr(((V)((fx_152 + (ux_154 * 0.11)))), ((V)(1D)), ((V)((fz_153 + (ToNum(uz_155) * 0.11)))));
REL_71 = Arr(((V)((fx_152 + (ux_154 * 0.19)))), ((V)(1.34)), ((V)((fz_153 + (ToNum(uz_155) * 0.19)))));
L0_72 = ((V)(Hypot((0D - ToNum(GetI(REL_71, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_71, 2))))));
PH0_73 = ((V)(FdLibm.Atan2((0D - ToNum(GetI(REL_71, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_71, 2))))));
dz_156 = L0_72;
dy_157 = (RY_46 - ToNum(GetI(REL_71, 1)));
ct_158 = FdLibm.Cos(TH_61);
vMid_74 = ((V)(System.Math.Sqrt((((G_42 * ToNum(dz_156)) * ToNum(dz_156)) / (((2D * ct_158) * ct_158) * ((ToNum(dz_156) * FdLibm.Tan(TH_61)) - dy_157))))));
return default;
}, 2, "setView", false);
drawCourt_82 = Fn((V _self160, int _argc161, V sv_167, V lo_168, V _a165, V _a166, V[] _rest162) => {
MC[] _mc381 = _mc;
IC[] _ic360 = _ic;
double NEAR_169 = 0;
V cpt_170 = default;
V spt_171 = default;
V clipP_172 = default;
V clipL_173 = default;
V q_174 = default;
V ln_175 = default;
V wp_176 = default;
V wr_177 = default;
V k0_178 = default;
V kAt_179 = default;
V circ_180 = default;
V props_181 = default;
V prop_182 = default;
Tup cam_183 = default;
double off_184 = 0;
double XM_185 = 0;
V wrap_186 = default;
V pad_187 = default;
V clipId_188 = default;
V yAt_189 = default;
V yF_190 = default;
V yT_191 = default;
V puffs_192 = default;
V hills_193 = default;
V pa_194 = default;
V fence_195 = default;
if (_self160.IsNullish) _self160 = GlobalV;
NEAR_169 = (0.3 - 2.4);
cpt_170 = FnTup((V _arrowThis209, int _argc196, V _a198, V _a199, V _a200, V _a201, V[] _rest197) => {
Tup c_210 = default;
V x_204 = default;
V z_206 = default;
V y_208 = default;
{ V _t202 = ListOf(_a198);
{ V _t203 = GetIdx(_t202, 0D);
x_204 = _t203; }
{ V _t205 = GetIdx(_t202, 1D);
z_206 = _t205; }
{ V _t207 = GetIdx(_t202, 2D);
y_208 = _t207; }
}
c_210 = CallT(toC_56, V.Undef, x_204, z_206);
return new Tup(c_210.Get(0), (y_208 is var _t211 && Truthy(_t211) ? _t211 : ((V)(0D))), c_210.Get(1));
return default;
}, 1, "", true);
spt_171 = Fn((V _arrowThis219, int _argc212, V c_218, V _a215, V _a216, V _a217, V[] _rest213) => {
Tup s_220 = default;
s_220 = CallT(P0_41, V.Undef, GetI(c_218, 0), GetI(c_218, 1), GetI(c_218, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_220.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_220.Get(1))).End()));
return default;
}, 1, "", true);
clipP_172 = Fn((V _arrowThis228, int _argc221, V ps_227, V _a224, V _a225, V _a226, V[] _rest222) => {
MC[] _mc236 = _mc;
V o_229 = default;
o_229 = Arr();
{
double i_230 = 0;
i_230 = 0D;
while (true) {
if (!(Lt(((V)(i_230)), GetLen(ps_227)))) break;
V A_232 = default;
V B_233 = default;
V ia_234 = default;
V ib_235 = default;
A_232 = GetIdx(ps_227, i_230);
B_233 = GetIdx(ps_227, ((i_230 + 1D) % ToNum(GetLen(ps_227))));
ia_234 = (GtN(GetI(A_232, 2), NEAR_169) ? V.True : V.False);
ib_235 = (GtN(GetI(B_233, 2), NEAR_169) ? V.True : V.False);
if (Truthy(ia_234)) {
PushC(o_229, ref _mc236[0], A_232);
}
if (!SEq(ia_234, ib_235)) {
double u_237 = 0;
u_237 = ((NEAR_169 - ToNum(GetI(A_232, 2))) / (ToNum(GetI(B_233, 2)) - ToNum(GetI(A_232, 2))));
PushC(o_229, ref _mc236[1], Arr(Add(GetI(A_232, 0), ((V)(((ToNum(GetI(B_233, 0)) - ToNum(GetI(A_232, 0))) * u_237)))), Add(GetI(A_232, 1), ((V)(((ToNum(GetI(B_233, 1)) - ToNum(GetI(A_232, 1))) * u_237)))), ((V)(NEAR_169))));
}
i_230++;
}
}
return o_229;
return default;
}, 1, "", true);
clipL_173 = Fn((V _arrowThis245, int _argc238, V ps_244, V _a241, V _a242, V _a243, V[] _rest239) => {
MC[] _mc262 = _mc;
V @out_246 = default;
V cur_247 = default;
@out_246 = Arr();
cur_247 = Arr();
InvokeC(ps_244, "forEach", ref _mc262[5], Fn((V _arrowThis256, int _argc248, V A_254, V i_255, V _a252, V _a253, V[] _rest249) => {
MC[] _mc261 = _mc;
V ia_257 = default;
ia_257 = (GtN(GetI(A_254, 2), NEAR_169) ? V.True : V.False);
if (GtN(i_255, 0D)) {
V B_258 = default;
V ib_259 = default;
B_258 = GetIdx(ps_244, (ToNum(i_255) - 1D));
ib_259 = (GtN(GetI(B_258, 2), NEAR_169) ? V.True : V.False);
if (!SEq(ia_257, ib_259)) {
double u_260 = 0;
u_260 = ((NEAR_169 - ToNum(GetI(B_258, 2))) / (ToNum(GetI(A_254, 2)) - ToNum(GetI(B_258, 2))));
PushC(cur_247, ref _mc261[2], Arr(Add(GetI(B_258, 0), ((V)(((ToNum(GetI(A_254, 0)) - ToNum(GetI(B_258, 0))) * u_260)))), Add(GetI(B_258, 1), ((V)(((ToNum(GetI(A_254, 1)) - ToNum(GetI(B_258, 1))) * u_260)))), ((V)(NEAR_169))));
if (!(Truthy(ia_257))) {
PushC(@out_246, ref _mc261[3], cur_247);
cur_247 = Arr();
}
}
}
if (Truthy(ia_257)) {
PushC(cur_247, ref _mc261[4], A_254);
}
return default;
}, 2, "", true));
if (GtN(GetLen(cur_247), 1D)) {
PushC(@out_246, ref _mc262[6], cur_247);
}
return InvokeC(@out_246, "filter", ref _mc262[7], Fn((V _arrowThis270, int _argc263, V c_269, V _a266, V _a267, V _a268, V[] _rest264) => {
return (GtN(GetLen(c_269), 1D) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true);
q_174 = Fn((V _arrowThis280, int _argc271, V pts_277, V a_278, V p_279, V _a276, V[] _rest272) => {
MC[] _mc282 = _mc;
V c_281 = default;
c_281 = Call(clipP_172, V.Undef, InvokeC(pts_277, "map", ref _mc282[8], cpt_170));
return (LtN(GetLen(c_281), 3D) ? V.Null : Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_281, "map", ref _mc282[9], spt_171), "join", ref _mc282[10], ((V)("L")))).S("Z").End()))), a_278), (p_279 is var _t283 && Truthy(_t283) ? _t283 : sv_167)));
return default;
}, 3, "", true);
ln_175 = Fn((V _arrowThis293, int _argc284, V pts_290, V a_291, V p_292, V _a289, V[] _rest285) => {
MC[] _mc295 = _mc;
V r_294 = default;
r_294 = Call(clipL_173, V.Undef, InvokeC(pts_290, "map", ref _mc295[11], cpt_170));
return (Truthy(GetLen(r_294)) ? Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[2], _ln[2], InvokeC(InvokeC(r_294, "map", ref _mc295[14], Fn((V _arrowThis303, int _argc296, V c_302, V _a299, V _a300, V _a301, V[] _rest297) => {
MC[] _mc304 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_302, "map", ref _mc304[12], spt_171), "join", ref _mc304[13], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc295[15], ((V)(""))), ((V)("none"))), a_291), (p_292 is var _t305 && Truthy(_t305) ? _t305 : sv_167)) : V.Null);
return default;
}, 3, "", true);
wp_176 = Fn((V _arrowThis314, int _argc306, V x_312, V y_313, V _a310, V _a311, V[] _rest307) => {
return Call(P_58, V.Undef, x_312, y_313, ((V)(GZ_52)));
}, 2, "", true);
wr_177 = Fn((V _arrowThis327, int _argc315, V x0_321, V y0_322, V x1_323, V y1_324, V[] _rest316) => {
V a_325 = default;
V p_326 = default;
a_325 = (_argc315 > 4 ? _rest316[0] : V.Undef);
p_326 = (_argc315 > 5 ? _rest316[1] : V.Undef);
return Call(q_174, V.Undef, Arr(Arr(x0_321, ((V)(GZ_52)), y0_322), Arr(x1_323, ((V)(GZ_52)), y0_322), Arr(x1_323, ((V)(GZ_52)), y1_324), Arr(x0_321, ((V)(GZ_52)), y1_324)), a_325, p_326);
}, 6, "", true);
k0_178 = CallT(P_58, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_52))).Get(2);
kAt_179 = Fn((V _arrowThis336, int _argc328, V x_334, V z_335, V _a332, V _a333, V[] _rest329) => {
Tup c_337 = default;
c_337 = CallT(toC_56, V.Undef, x_334, z_335);
return (GtN(c_337.Get(1), NEAR_169) ? CallT(P0_41, V.Undef, c_337.Get(0), ((V)(0D)), c_337.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
circ_180 = Fn((V _arrowThis347, int _argc338, V x_344, V y_345, V r_346, V _a343, V[] _rest339) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(x_344) - ToNum(r_346)))))).S(" ").V(Call(r2_20, V.Undef, y_345)).S("a").V(Call(r2_20, V.Undef, r_346)).S(" ").V(Call(r2_20, V.Undef, r_346)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * ToNum(r_346)))))).S(" 0a").V(Call(r2_20, V.Undef, r_346)).S(" ").V(Call(r2_20, V.Undef, r_346)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * ToNum(r_346)))))).S(" 0Z").End()));
}, 3, "", true);
props_181 = Arr();
prop_182 = Fn((V _arrowThis357, int _argc348, V x_354, V z_355, V f_356, V _a353, V[] _rest349) => {
MC[] _mc359 = _mc;
V d_358 = default;
d_358 = CallT(toC_56, V.Undef, x_354, z_355).Get(1);
if (GtN(d_358, (NEAR_169 + 0.6))) {
PushC(props_181, ref _mc359[16], Arr(d_358, f_356));
}
return default;
}, 3, "", true);
cam_183 = CallT(fromC_57, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_184 = ((FdLibm.Tan(ToNum(GetC(V_55, "a", ref _ic360[9]))) * 2.4) * 112D);
XM_185 = (ToNum(W_39) / 2D);
wrap_186 = Fn((V _arrowThis368, int _argc361, V v_367, V _a364, V _a365, V _a366, V[] _rest362) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_367, ((V)(XM_185)))) % ToNum(Add(W_39, ((V)((2D * XM_185)))))))), W_39), ((V)((2D * XM_185))))) % ToNum(Add(W_39, ((V)((2D * XM_185)))))) - XM_185)));
}, 1, "", true);
pad_187 = Call(clipP_172, V.Undef, InvokeC(Arr(Arr(((V)((-DW_53))), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)(GZ_52))), Arr(((V)((-DW_53))), ((V)(GZ_52)))), "map", ref _mc381[17], FnTup((V _arrowThis380, int _argc369, V _a371, V _a372, V _a373, V _a374, V[] _rest370) => {
V x_377 = default;
V z_379 = default;
{ V _t375 = ListOf(_a371);
{ V _t376 = GetIdx(_t375, 0D);
x_377 = _t376; }
{ V _t378 = GetIdx(_t375, 1D);
z_379 = _t378; }
}
return CallT(cpt_170, V.Undef, Arr(x_377, z_379, ((V)(0D))));
}, 1, "", true)));
clipId_188 = ((V)("hcDrive"));
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_167), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S((Truthy(lo_168) ? "" : JsStrBuf.Begin().S("<clipPath id=\"").V(clipId_188).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_187, "map", ref _mc381[18], spt_171), "join", ref _mc381[19], ((V)("L")))).S("Z\"/></clipPath>").End())).End())), ref _ic360[10]);
yAt_189 = Fn((V _arrowThis389, int _argc382, V z_388, V _a385, V _a386, V _a387, V[] _rest383) => {
return CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), z_388).Get(1);
}, 1, "", true);
yF_190 = Call(yAt_189, V.Undef, ((V)(26D)));
yT_191 = Call(yAt_189, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-XM_185))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_185)))), Add(yT_191, ((V)(40D))), ((V)("url(#hcSky)"))), sv_167);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[4], _ln[4], ((V)(90D)), ((V)(40D)), ((V)(130D)), ((V)("url(#hcSun)"))), sv_167);
puffs_192 = InvokeC(InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "map", ref _mc381[20], Fn((V _arrowThis403, int _argc390, V _a392, V _a393, V _a394, V _a395, V[] _rest391) => {
V a_398 = default;
V b_400 = default;
V r_402 = default;
{ V _t396 = ListOf(_a392);
{ V _t397 = GetIdx(_t396, 0D);
a_398 = _t397; }
{ V _t399 = GetIdx(_t396, 1D);
b_400 = _t399; }
{ V _t401 = GetIdx(_t396, 2D);
r_402 = _t401; }
}
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(a_398) - ToNum(r_402))).S(" ").V(b_400).S("a").V(r_402).S(" ").V(r_402).S(" 0 1 0 ").N((2D * ToNum(r_402))).S(" 0a").V(r_402).S(" ").V(r_402).S(" 0 1 0 ").N(((-2D) * ToNum(r_402))).S(" 0Z").End()));
}, 1, "", true)), "join", ref _mc381[21], ((V)("")));
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _mc381[22], Fn((V _arrowThis417, int _argc404, V _a406, V _a407, V _a408, V _a409, V[] _rest405) => {
V g_418 = default;
V x_412 = default;
V y_414 = default;
V k_416 = default;
{ V _t410 = ListOf(_a406);
{ V _t411 = GetIdx(_t410, 0D);
x_412 = _t411; }
{ V _t413 = GetIdx(_t410, 1D);
y_414 = _t413; }
{ V _t415 = GetIdx(_t410, 2D);
k_416 = _t415; }
}
g_418 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Call(wrap_186, V.Undef, Add(x_412, ((V)(off_184)))))).S(" ").V(y_414).S(") scale(").V(k_416).S(")").End()))), sv_167);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], ((V)("M-46 20H54")), ((V)("#d5e3ef")), ((V)(9D)), ((V)("round"))), g_418);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], puffs_192, ((V)("#f5f6fa"))), g_418);
return default;
}, 1, "", true));
hills_193 = Fn((V _arrowThis435, int _argc419, V yb_425, V y1_426, V y2_427, V st_428, V[] _rest420) => {
double o_436 = 0;
double x0_437 = 0;
JsStrBuf d_438 = null;
V m1_429 = default;
V d1_430 = default;
V m2_431 = default;
V d2_432 = default;
V yEnd_433 = default;
V a_434 = default;
m1_429 = (_argc419 > 4 ? _rest420[0] : V.Undef);
d1_430 = (_argc419 > 5 ? _rest420[1] : V.Undef);
m2_431 = (_argc419 > 6 ? _rest420[2] : V.Undef);
d2_432 = (_argc419 > 7 ? _rest420[3] : V.Undef);
yEnd_433 = (_argc419 > 8 ? _rest420[4] : V.Undef);
a_434 = (_argc419 > 9 ? _rest420[5] : V.Undef);
o_436 = (ToNum(Add(((V)((off_184 % ToNum(st_428)))), st_428)) % ToNum(st_428));
x0_437 = (((-XM_185) - ToNum(st_428)) + o_436);
d_438 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x0_437)))).S(" ").V(Call(r2_20, V.Undef, yb_425)).End());
{
V x_439 = default;
x_439 = ((V)(x0_437));
while (true) {
if (!(Le(x_439, Add(W_39, ((V)(XM_185)))))) break;
double u_441 = 0;
u_441 = Round((ToNum(x_439) - off_184));
d_438.S("Q").V(Call(r2_20, V.Undef, Add(x_439, ((V)((ToNum(st_428) / 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y1_426) - ((u_441 * ToNum(m1_429)) % ToNum(d1_430))))))).S(" ").V(Call(r2_20, V.Undef, Add(x_439, st_428))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y2_427) - ((u_441 * ToNum(m2_431)) % ToNum(d2_432)))))));
x_439 = Add(x_439, st_428);
}
}
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S(d_438.Str).S("V").V(Call(r2_20, V.Undef, yEnd_433)).S("H").V(Call(r2_20, V.Undef, ((V)(x0_437)))).S("Z").End()))), a_434), sv_167);
return default;
}, 10, "", true);
Call(hills_193, V.Undef, Add(yF_190, ((V)(6D))), ((V)((ToNum(yF_190) - 22D))), ((V)((ToNum(yF_190) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_191, ((V)(10D))), Lit(ref _sh[9], _ln[9], ((V)("#c6e1b6"))));
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _mc381[23], Fn((V _arrowThis453, int _argc442, V _a444, V _a445, V _a446, V _a447, V[] _rest443) => {
V x_454 = default;
V y_455 = default;
V x0_450 = default;
V k_452 = default;
{ V _t448 = ListOf(_a444);
{ V _t449 = GetIdx(_t448, 0D);
x0_450 = _t449; }
{ V _t451 = GetIdx(_t448, 1D);
k_452 = _t451; }
}
x_454 = Call(r2_20, V.Undef, Call(wrap_186, V.Undef, Add(x0_450, ((V)(off_184)))));
y_455 = Add(yF_190, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_454) - (34D * ToNum(k_452)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_455) - (22D * ToNum(k_452))))))).S("L").V(x_454).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_455) - (44D * ToNum(k_452))))))).S("L").V(Add(x_454, ((V)((34D * ToNum(k_452)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_455) - (22D * ToNum(k_452))))))).S("V").V(Call(r2_20, V.Undef, y_455)).S("H").N((ToNum(x_454) - (34D * ToNum(k_452)))).S("Z").End())), ((V)("#c9a596")), ((V)(0.8))), sv_167);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_454) - (40D * ToNum(k_452)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_455) - (18D * ToNum(k_452))))))).S("L").V(x_454).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_455) - (48D * ToNum(k_452))))))).S("L").V(Add(x_454, ((V)((40D * ToNum(k_452)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_455) - (18D * ToNum(k_452))))))).End())), ((V)("none")), ((V)("#a87a6a")), ((V)(3D)), ((V)(0.8))), sv_167);
return default;
}, 1, "", true));
Call(hills_193, V.Undef, Add(yT_191, ((V)(8D))), ((V)((ToNum(yT_191) - 18D))), ((V)((ToNum(yT_191) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_191, ((V)(26D))), Lit(ref _sh[12], _ln[12], ((V)("#3f9e37")), ((V)("#4b3b22")), ((V)(2.2)), ((V)("round"))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-XM_185))), Call(r2_20, V.Undef, yT_191), Add(W_39, ((V)((2D * XM_185)))), H_40, ((V)("url(#hcLawn)"))), sv_167);
if (!(Truthy(lo_168))) {
{
double i_456 = 0;
i_456 = (-30D);
while (true) {
if (!((i_456 <= 30D))) break;
double x0_458 = 0;
x0_458 = (i_456 * 0.9);
Call(q_174, V.Undef, Arr(Arr(((V)(x0_458)), ((V)((-9D)))), Arr(((V)((x0_458 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_458 + 0.45))), ((V)(GZ_52))), Arr(((V)(x0_458)), ((V)(GZ_52)))), Lit(ref _sh[14], _ln[14], ((V)("#ffffff")), ((V)(0.06))));
i_456++;
}
}
}
Call(q_174, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_52))), Arr(((V)(3.5)), ((V)(GZ_52))), Arr(((V)(3.5)), ((V)((GZ_52 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_52 - 0.5))))), Lit(ref _sh[15], _ln[15], ((V)("url(#hcAO)"))));
Call(q_174, V.Undef, Arr(Arr(((V)((-DW_53))), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)(GZ_52))), Arr(((V)((-DW_53))), ((V)(GZ_52)))), Lit(ref _sh[16], _ln[16], ((V)("url(#hcCon)"))));
if (!(Truthy(lo_168))) {
double y0_459 = 0;
y0_459 = (ToNum(InvokeSpread(GV("Math", ref _ic360[11]), "min", new ArrBuilder().Spread(InvokeC(pad_187, "map", ref _mc381[24], Fn((V _arrowThis467, int _argc460, V c_466, V _a463, V _a464, V _a465, V[] _rest461) => {
return CallT(P0_41, V.Undef, GetI(c_466, 0), GetI(c_466, 1), GetI(c_466, 2)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], ((V)((-XM_185))), Call(r2_20, V.Undef, ((V)(y0_459))), Add(W_39, ((V)((2D * XM_185)))), Call(r2_20, V.Undef, ((V)((ToNum(H_40) - y0_459)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)(JsStrBuf.Begin().S("url(#").V(clipId_188).S(")").End())), ((V)(0.9))), sv_167);
}
Call(q_174, V.Undef, Arr(Arr(((V)((-DW_53))), ((V)((-1D)))), Arr(((V)(((-DW_53) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_53) + 0.06))), ((V)(GZ_52))), Arr(((V)((-DW_53))), ((V)(GZ_52)))), Lit(ref _sh[18], _ln[18], ((V)("#b8b0a2"))));
Call(q_174, V.Undef, Arr(Arr(((V)((DW_53 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)((-1D)))), Arr(((V)(DW_53)), ((V)(GZ_52))), Arr(((V)((DW_53 - 0.06))), ((V)(GZ_52)))), Lit(ref _sh[19], _ln[19], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc381[25], Fn((V _arrowThis475, int _argc468, V z_474, V _a471, V _a472, V _a473, V[] _rest469) => {
Call(ln_175, V.Undef, Arr(Arr(((V)((-DW_53))), z_474), Arr(((V)(DW_53)), z_474)), Lit(ref _sh[20], _ln[20], ((V)("#a89e90")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_179, V.Undef, ((V)(0D)), z_474))) / 100D))), ((V)(0.5)), ((V)(3D))))));
if (!(Truthy(lo_168))) {
Call(ln_175, V.Undef, Arr(Arr(((V)((-DW_53))), Add(z_474, ((V)(0.03)))), Arr(((V)(DW_53)), Add(z_474, ((V)(0.03))))), Lit(ref _sh[21], _ln[21], ((V)("#f4f0ea")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_179, V.Undef, ((V)(0D)), z_474))) / 100D))), ((V)(0.4)), ((V)(2.4)))), ((V)(0.8))));
}
return default;
}, 1, "", true));
if (!(Truthy(lo_168))) {
Call(ln_175, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_52)))), Lit(ref _sh[22], _ln[22], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
}
if (!(Truthy(lo_168))) {
Call(ln_175, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[23], _ln[23], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_175, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[24], _ln[24], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
}
if (!(Truthy(lo_168))) {
Tup p_476 = default;
V k_477 = default;
p_476 = CallT(P_58, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_477 = p_476.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_20, V.Undef, p_476.Get(0)), Call(r2_20, V.Undef, p_476.Get(1)), Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_477))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_477))))), ((V)("#5a5450")), ((V)(0.22)), ((V)("url(#hcBlur)"))), sv_167);
}
if (!(Truthy(lo_168))) {
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _mc381[26], Fn((V _arrowThis493, int _argc478, V _a480, V _a481, V _a482, V _a483, V[] _rest479) => {
Tup p_494 = default;
double k_495 = 0;
V x_486 = default;
V z_488 = default;
V c_490 = default;
V r_492 = default;
{ V _t484 = ListOf(_a480);
{ V _t485 = GetIdx(_t484, 0D);
x_486 = _t485; }
{ V _t487 = GetIdx(_t484, 1D);
z_488 = _t487; }
{ V _t489 = GetIdx(_t484, 2D);
c_490 = _t489; }
{ V _t491 = GetIdx(_t484, 3D);
r_492 = _t491; }
}
if (LtN(CallT(toC_56, V.Undef, x_486, z_488).Get(1), (NEAR_169 + 0.4))) {
return default;
}
p_494 = CallT(P_58, V.Undef, x_486, ((V)(0D)), z_488);
k_495 = (ToNum(p_494.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_490, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_494.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_494.Get(1))).S(") rotate(").V(r_492).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_495 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_495 * 0.7))))).S(")").End()))), sv_167);
return default;
}, 1, "", true));
}
pa_194 = Lit(ref _sh[27], _ln[27], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_175, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_48 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_48 - 0.02))))), pa_194);
Call(ln_175, V.Undef, Arr(Arr(((V)(((-DW_53) + 0.08))), ((V)(BZ_48))), Arr(((V)((DW_53 - 0.08))), ((V)(BZ_48)))), pa_194);
{
V pts_496 = default;
V p2_497 = default;
pts_496 = Arr();
{
double i_498 = 0;
i_498 = 0D;
while (true) {
if (!((i_498 <= 24D))) break;
double a_500 = 0;
a_500 = ((System.Math.PI * i_498) / 24D);
PushC(pts_496, ref _mc381[27], Arr(((V)((FdLibm.Cos(a_500) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_500) * 0.9))))));
i_498++;
}
}
Call(ln_175, V.Undef, pts_496, pa_194);
p2_497 = Arr();
{
double i_501 = 0;
i_501 = 0D;
while (true) {
if (!((i_501 <= 24D))) break;
double a_503 = 0;
a_503 = ((System.Math.PI * i_501) / 24D);
PushC(p2_497, ref _mc381[28], Arr(((V)((FdLibm.Cos(a_503) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_503) * 0.9))))));
i_501++;
}
}
Call(ln_175, V.Undef, p2_497, Object_assign(NewObj(0).V, pa_194, Lit(ref _sh[28], _ln[28], ((V)("5 6")), ((V)(0.6)))));
}
{
V pts_504 = default;
double R_505 = 0;
pts_504 = Arr();
R_505 = 3.6;
PushC(pts_504, ref _mc381[29], Arr(((V)((-R_505))), ((V)(BZ_48))));
{
double i_506 = 0;
i_506 = 0D;
while (true) {
if (!((i_506 <= 48D))) break;
double a_508 = 0;
a_508 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_506) / 48D));
PushC(pts_504, ref _mc381[30], Arr(((V)((FdLibm.Sin(a_508) * R_505))), ((V)((RZ_47 - (FdLibm.Cos(a_508) * R_505))))));
i_506++;
}
}
PushC(pts_504, ref _mc381[31], Arr(((V)(R_505)), ((V)(BZ_48))));
Call(ln_175, V.Undef, pts_504, pa_194);
}
fence_195 = Fn((V _arrowThis519, int _argc509, V x0_515, V z0_516, V x1_517, V z1_518, V[] _rest510) => {
double n_520 = 0;
n_520 = Max(1D, Round((Hypot((ToNum(x1_517) - ToNum(x0_515)), (ToNum(z1_518) - ToNum(z0_516))) / 2D)));
{
double i_521 = 0;
i_521 = 0D;
while (true) {
if (!((i_521 < n_520))) break;
V ax_523 = default;
V az_524 = default;
V bx_525 = default;
V bz_526 = default;
ax_523 = Add(x0_515, ((V)((((ToNum(x1_517) - ToNum(x0_515)) * i_521) / n_520))));
az_524 = Add(z0_516, ((V)((((ToNum(z1_518) - ToNum(z0_516)) * i_521) / n_520))));
bx_525 = Add(x0_515, ((V)((((ToNum(x1_517) - ToNum(x0_515)) * (i_521 + 1D)) / n_520))));
bz_526 = Add(z0_516, ((V)((((ToNum(z1_518) - ToNum(z0_516)) * (i_521 + 1D)) / n_520))));
Call(prop_182, V.Undef, ((V)((ToNum(Add(ax_523, bx_525)) / 2D))), ((V)((ToNum(Add(az_524, bz_526)) / 2D))), Fn((V _arrowThis533, int _argc527, V _a529, V _a530, V _a531, V _a532, V[] _rest528) => {
double m_534 = 0;
V g_535 = default;
Call(q_174, V.Undef, Arr(Arr(ax_523, az_524, ((V)(0D))), Arr(bx_525, bz_526, ((V)(0D))), Arr(bx_525, bz_526, ((V)(1.7))), Arr(ax_523, az_524, ((V)(1.7)))), Lit(ref _sh[29], _ln[29], ((V)("#ecdcbc"))));
m_534 = (Truthy(lo_168) ? (-1D) : Round((Hypot((ToNum(bx_525) - ToNum(ax_523)), (ToNum(bz_526) - ToNum(az_524))) / 0.36)));
g_535 = (Truthy(lo_168) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)("#6e5236")), ((V)(1D))), sv_167));
{
double j_536 = 0;
j_536 = 0D;
while (true) {
if (!((j_536 <= m_534))) break;
V x_538 = default;
V z_539 = default;
x_538 = Add(ax_523, ((V)((((ToNum(bx_525) - ToNum(ax_523)) * j_536) / m_534))));
z_539 = Add(az_524, ((V)((((ToNum(bz_526) - ToNum(az_524)) * j_536) / m_534))));
Call(ln_175, V.Undef, Arr(Arr(x_538, z_539, ((V)(0D))), Arr(x_538, z_539, ((V)(1.72)))), NewObj(0).V, g_535);
j_536++;
}
}
Call(ln_175, V.Undef, Arr(Arr(ax_523, az_524, ((V)(1.3))), Arr(bx_525, bz_526, ((V)(1.3)))), Lit(ref _sh[31], _ln[31], ((V)("#d8bf94")), ((V)(2.4))));
Call(ln_175, V.Undef, Arr(Arr(ax_523, az_524, ((V)(0.45))), Arr(bx_525, bz_526, ((V)(0.45)))), Lit(ref _sh[32], _ln[32], ((V)("#d8bf94")), ((V)(2.4))));
Call(ln_175, V.Undef, Arr(Arr(ax_523, az_524, ((V)(1.7))), Arr(bx_525, bz_526, ((V)(1.7)))), Lit(ref _sh[33], _ln[33], ((V)("#6e5236")), ((V)(1.6))));
return default;
}, 0, "", true));
i_521++;
}
}
return default;
}, 4, "", true);
Call(fence_195, V.Undef, ((V)((-16D))), ((V)((GZ_52 + 0.4))), ((V)((-7D))), ((V)((GZ_52 + 0.4))));
Call(fence_195, V.Undef, ((V)(3.5)), ((V)((GZ_52 + 0.4))), ((V)(16D)), ((V)((GZ_52 + 0.4))));
Call(fence_195, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_52 + 0.4))));
Call(fence_195, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_52 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_52 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_52 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_52 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_52 + 1.6))), ((V)(0.95)))), "forEach", ref _mc381[32], Fn((V _arrowThis553, int _argc540, V _a542, V _a543, V _a544, V _a545, V[] _rest541) => {
V x_548 = default;
V z_550 = default;
V kk_552 = default;
{ V _t546 = ListOf(_a542);
{ V _t547 = GetIdx(_t546, 0D);
x_548 = _t547; }
{ V _t549 = GetIdx(_t546, 1D);
z_550 = _t549; }
{ V _t551 = GetIdx(_t546, 2D);
kk_552 = _t551; }
}
return Call(prop_182, V.Undef, x_548, z_550, Fn((V _arrowThis560, int _argc554, V _a556, V _a557, V _a558, V _a559, V[] _rest555) => {
IC[] _ic563 = _ic;
Tup p_561 = default;
double k_562 = 0;
p_561 = CallT(P_58, V.Undef, x_548, ((V)(0D)), z_550);
k_562 = (ToNum(p_561.Get(2)) * ToNum(kk_552));
Invoke(GetC(YG_16, "ST", ref _ic563[14]), "tree", sv_167, p_561.Get(0), p_561.Get(1), ((V)(((4.1 * k_562) / 140D))), GetC(GetC(YG_16, "ST", ref _ic563[12]), "LIVE", ref _ic563[13]), ((V)(Round(((ToNum(x_548) * 9D) + 200D)))), GetIdx(Arr(((V)("white")), ((V)("apple")), ((V)("pink")), ((V)("white"))), (Round(System.Math.Abs(ToNum(x_548))) % 4D)));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_182, V.Undef, ((V)((-1.75))), ((V)(GZ_52)), Fn((V _arrowThis570, int _argc564, V _a566, V _a567, V _a568, V _a569, V[] _rest565) => {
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
if ((((ToNum(cam_183.Get(0)) - ToNum(x_579)) * ToNum(sd_581)) <= 0.05)) {
return default;
}
Call(q_174, V.Undef, Arr(Arr(x_579, ((V)(GZ_52)), ((V)(0D))), Arr(x_579, ((V)((GZ_52 + 6.4))), ((V)(0D))), Arr(x_579, ((V)((GZ_52 + 6.4))), ((V)(2.75))), Arr(x_579, ((V)((GZ_52 + 3.2))), ((V)(4.1))), Arr(x_579, ((V)(GZ_52)), ((V)(2.75)))), Lit(ref _sh[34], _ln[34], ((V)("#eadcc4"))));
g_583 = (Truthy(lo_168) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[35], _ln[35], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_167));
if (Truthy(g_583)) {
{
double y_584 = 0;
y_584 = 0.25;
while (true) {
if (!((y_584 < 2.7))) break;
Call(ln_175, V.Undef, Arr(Arr(x_579, ((V)(GZ_52)), ((V)(y_584))), Arr(x_579, ((V)((GZ_52 + 6.4))), ((V)(y_584)))), NewObj(0).V, g_583);
y_584 = (y_584 + 0.24);
}
}
}
Call(q_174, V.Undef, Arr(Arr(x_579, ((V)(GZ_52)), ((V)(0D))), Arr(x_579, ((V)((GZ_52 + 6.4))), ((V)(0D))), Arr(x_579, ((V)((GZ_52 + 6.4))), ((V)(0.16))), Arr(x_579, ((V)(GZ_52)), ((V)(0.16)))), Lit(ref _sh[36], _ln[36], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_174, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(2.75)))), Lit(ref _sh[37], _ln[37], ((V)("url(#hcWall)")), ((V)("#4b3b22")), ((V)(1.6))));
if (!(Truthy(lo_168))) {
V g_587 = default;
g_587 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_167);
{
double y_588 = 0;
y_588 = 0.25;
while (true) {
if (!((y_588 < 2.7))) break;
Call(ln_175, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(y_588))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(y_588)))), NewObj(0).V, g_587);
y_588 = (y_588 + 0.24);
}
}
}
Call(q_174, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_52)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_52)), ((V)(0.16)))), Lit(ref _sh[39], _ln[39], ((V)("#bdb3a6"))));
Call(q_174, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_52 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_52 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_52 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_52 + 3.2))), ((V)(4.1)))), Lit(ref _sh[40], _ln[40], ((V)("url(#hcRoof)")), ((V)("#4b3b22")), ((V)(1.6)), ((V)("round"))));
if (!(Truthy(lo_168))) {
V g_590 = default;
g_590 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[41], _ln[41], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_167);
{
double f_591 = 0;
f_591 = 0.14;
while (true) {
if (!((f_591 < 1D))) break;
Call(ln_175, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_52 - 0.15) + (3.35 * f_591)))), ((V)((2.72 + (1.38 * f_591))))), Arr(((V)(3.6)), ((V)(((GZ_52 - 0.15) + (3.35 * f_591)))), ((V)((2.72 + (1.38 * f_591)))))), NewObj(0).V, g_590);
f_591 = (f_591 + 0.16);
}
}
}
Call(ln_175, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_52 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_52 + 3.2))), ((V)(4.1)))), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_175, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_52 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_52 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_175, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_52 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_52 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(q_174, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_52)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_52)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_52)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_52)), ((V)(2.76)))), Lit(ref _sh[45], _ln[45], ((V)("#e7e2d8"))));
Call(wr_177, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[46], _ln[46], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_174, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_52)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_52)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_52)), ((V)(4.05)))), Lit(ref _sh[47], _ln[47], ((V)("#f6eedf")), ((V)("#4b3b22")), ((V)(1.4))));
{
Tup a_593 = default;
Tup b_594 = default;
Tup c_595 = default;
a_593 = CallT(wp_176, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_594 = CallT(wp_176, V.Undef, ((V)(0D)), ((V)(4.2)));
c_595 = CallT(wp_176, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_593.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_593.Get(1))).S("L").V(Call(r2_20, V.Undef, b_594.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_594.Get(1))).S("L").V(Call(r2_20, V.Undef, c_595.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_595.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_167);
}
if (!(Truthy(lo_168))) {
Tup v_596 = default;
v_596 = CallT(wp_176, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[49], _ln[49], Call(r2_20, V.Undef, v_596.Get(0)), Call(r2_20, V.Undef, v_596.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_178))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_167);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_596.Get(0)) - (0.16 * ToNum(k0_178))))))).S(" ").V(Call(r2_20, V.Undef, v_596.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_596.Get(0), ((V)((0.16 * ToNum(k0_178))))))).S("M").V(Call(r2_20, V.Undef, v_596.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_596.Get(1)) - (0.16 * ToNum(k0_178))))))).S("V").V(Call(r2_20, V.Undef, Add(v_596.Get(1), ((V)((0.16 * ToNum(k0_178))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_167);
}
Call(wr_177, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[51], _ln[51], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_177, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[52], _ln[52], ((V)("#e6dccb"))));
Call(wr_177, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[53], _ln[53], ((V)("url(#hcDoor)"))));
{
double r_597 = 0;
r_597 = 0D;
while (true) {
if (!((r_597 < 4D))) break;
double y0_599 = 0;
double y1_600 = 0;
y0_599 = (r_597 * 0.53);
y1_600 = (y0_599 + 0.53);
if (Truthy((lo_168 is var _t601 && !Truthy(_t601) ? _t601 : ((r_597 < 3D) ? V.True : V.False)))) {
goto _cont598;
}
if (!(Truthy(lo_168))) {
Call(ln_175, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_52)), ((V)(y1_600))), Arr(((V)(1.25)), ((V)(GZ_52)), ((V)(y1_600)))), Lit(ref _sh[54], _ln[54], ((V)("#d3c8b4")), ((V)(1.2))));
}
{
double c_602 = 0;
c_602 = 0D;
while (true) {
if (!((c_602 < 4D))) break;
double x0_604 = 0;
x0_604 = ((-1.18) + (c_602 * 0.6));
if ((r_597 == 3D)) {
Call(wr_177, V.Undef, ((V)((x0_604 + 0.05))), ((V)((y0_599 + 0.14))), ((V)((x0_604 + 0.5))), ((V)((y0_599 + 0.42))), Lit(ref _sh[55], _ln[55], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_177, V.Undef, ((V)((x0_604 + 0.05))), ((V)((y0_599 + 0.1))), ((V)((x0_604 + 0.5))), ((V)((y0_599 + 0.42))), Lit(ref _sh[56], _ln[56], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_602++;
}
}
_cont598: ;
r_597++;
}
}
if (!(Truthy(lo_168))) {
Call(wr_177, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[57], _ln[57], ((V)("#9a9488")), ((V)(1D))));
}
Call(wr_177, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[58], _ln[58], ((V)("#7fa3c4"))));
Call(wr_177, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[59], _ln[59], ((V)("#8fb2d2"))));
Call(wr_177, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[60], _ln[60], ((V)("url(#hcGlass)"))));
{
Tup k_605 = default;
k_605 = CallT(wp_176, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[61], _ln[61], Call(r2_20, V.Undef, k_605.Get(0)), Call(r2_20, V.Undef, k_605.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_167);
}
Call(wr_177, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[62], _ln[62], ((V)("#ffffff"))));
Call(wr_177, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[63], _ln[63], ((V)("url(#hcGlass)"))));
Call(ln_175, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_52)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_52)), ((V)(1.98)))), Lit(ref _sh[64], _ln[64], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_175, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_52)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_52)), ((V)(1.5)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_177, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[66], _ln[66], ((V)("#6f8fb0"))));
Call(wr_177, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[67], _ln[67], ((V)("#6f8fb0"))));
Call(wr_177, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[68], _ln[68], ((V)("#a8764a"))));
if (!(Truthy(lo_168))) {
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc586[34], Fn((V _arrowThis617, int _argc606, V _a608, V _a609, V _a610, V _a611, V[] _rest607) => {
Tup p_618 = default;
V x_614 = default;
V col_616 = default;
{ V _t612 = ListOf(_a608);
{ V _t613 = GetIdx(_t612, 0D);
x_614 = _t613; }
{ V _t615 = GetIdx(_t612, 1D);
col_616 = _t615; }
}
p_618 = CallT(wp_176, V.Undef, x_614, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[69], _ln[69], Call(r2_20, V.Undef, p_618.Get(0)), Call(r2_20, V.Undef, p_618.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_167);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], Call(r2_20, V.Undef, p_618.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_618.Get(1)) - 1.5)))), ((V)(1.7)), col_616), sv_167);
return default;
}, 1, "", true));
}
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc586[35], Fn((V _arrowThis626, int _argc619, V x_625, V _a622, V _a623, V _a624, V[] _rest620) => {
Tup p_627 = default;
p_627 = CallT(wp_176, V.Undef, x_625, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[71], _ln[71], Call(r2_20, V.Undef, ((V)((ToNum(p_627.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_627.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_167);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], Call(r2_20, V.Undef, ((V)((ToNum(p_627.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_627.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_167);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc381[38], Fn((V _arrowThis635, int _argc628, V x_634, V _a631, V _a632, V _a633, V[] _rest629) => {
return Call(prop_182, V.Undef, x_634, ((V)((GZ_52 - 0.25))), Fn((V _arrowThis642, int _argc636, V _a638, V _a639, V _a640, V _a641, V[] _rest637) => {
MC[] _mc659 = _mc;
Tup p_643 = default;
V k_644 = default;
p_643 = CallT(P_58, V.Undef, x_634, ((V)(0D)), ((V)((GZ_52 - 0.25))));
k_644 = p_643.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_643.Get(0)) - (0.16 * ToNum(k_644))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_643.Get(1)) - (0.3 * ToNum(k_644))))))).S("L").V(Call(r2_20, V.Undef, Add(p_643.Get(0), ((V)((0.16 * ToNum(k_644))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_643.Get(1)) - (0.3 * ToNum(k_644))))))).S("L").V(Call(r2_20, V.Undef, Add(p_643.Get(0), ((V)((0.12 * ToNum(k_644))))))).S(" ").V(Call(r2_20, V.Undef, p_643.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_643.Get(0)) - (0.12 * ToNum(k_644))))))).S(" ").V(Call(r2_20, V.Undef, p_643.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_167);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _mc659[36], Fn((V _arrowThis658, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
V a_653 = default;
V b_655 = default;
V r_657 = default;
{ V _t651 = ListOf(_a647);
{ V _t652 = GetIdx(_t651, 0D);
a_653 = _t652; }
{ V _t654 = GetIdx(_t651, 1D);
b_655 = _t654; }
{ V _t656 = GetIdx(_t651, 2D);
r_657 = _t656; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[74], _ln[74], Call(r2_20, V.Undef, Add(p_643.Get(0), ((V)((ToNum(a_653) * ToNum(k_644)))))), Call(r2_20, V.Undef, Add(p_643.Get(1), ((V)((ToNum(b_655) * ToNum(k_644)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_657) * ToNum(k_644))))), ((V)("#58a64a"))), sv_167);
}, 1, "", true));
if (!(Truthy(lo_168))) {
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc659[37], Fn((V _arrowThis672, int _argc660, V _a662, V i_666, V _a664, V _a665, V[] _rest661) => {
V a_669 = default;
V b_671 = default;
{ V _t667 = ListOf(_a662);
{ V _t668 = GetIdx(_t667, 0D);
a_669 = _t668; }
{ V _t670 = GetIdx(_t667, 1D);
b_671 = _t670; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[75], _ln[75], Call(r2_20, V.Undef, Add(p_643.Get(0), ((V)((ToNum(a_669) * ToNum(k_644)))))), Call(r2_20, V.Undef, Add(p_643.Get(1), ((V)((ToNum(b_671) * ToNum(k_644)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_644))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_666)), sv_167);
}, 2, "", true));
}
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _mc381[46], Fn((V _arrowThis684, int _argc673, V _a675, V _a676, V _a677, V _a678, V[] _rest674) => {
V x0_681 = default;
V x1_683 = default;
{ V _t679 = ListOf(_a675);
{ V _t680 = GetIdx(_t679, 0D);
x0_681 = _t680; }
{ V _t682 = GetIdx(_t679, 1D);
x1_683 = _t682; }
}
{
double x_685 = 0;
x_685 = Min(ToNum(x0_681), ToNum(x1_683));
while (true) {
if (!((x_685 < Max(ToNum(x0_681), ToNum(x1_683))))) break;
double x2_687 = 0;
x2_687 = (x_685 + 0.2);
Call(prop_182, V.Undef, ((V)(x2_687)), ((V)((GZ_52 - 0.35))), Fn((V _arrowThis694, int _argc688, V _a690, V _a691, V _a692, V _a693, V[] _rest689) => {
MC[] _mc713 = _mc;
IC[] _ic714 = _ic;
Tup p_695 = default;
V k_696 = default;
V g_697 = default;
V HB_698 = default;
p_695 = CallT(P_58, V.Undef, ((V)(x2_687)), ((V)(0D)), ((V)((GZ_52 - 0.35))));
k_696 = p_695.Get(2);
g_697 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_167);
HB_698 = Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28))));
if (!(Truthy(lo_168))) {
InvokeC(GetC(YG_16, "ST", ref _ic714[15]), "P", ref _mc713[41], g_697, InvokeC(InvokeC(HB_698, "map", ref _mc713[39], Fn((V _arrowThis712, int _argc699, V _a701, V _a702, V _a703, V _a704, V[] _rest700) => {
V a_707 = default;
V b_709 = default;
V r_711 = default;
{ V _t705 = ListOf(_a701);
{ V _t706 = GetIdx(_t705, 0D);
a_707 = _t706; }
{ V _t708 = GetIdx(_t705, 1D);
b_709 = _t708; }
{ V _t710 = GetIdx(_t705, 2D);
r_711 = _t710; }
}
return Call(circ_180, V.Undef, Add(p_695.Get(0), ((V)((ToNum(a_707) * ToNum(k_696))))), Add(p_695.Get(1), ((V)((ToNum(b_709) * ToNum(k_696))))), ((V)(((ToNum(r_711) * ToNum(k_696)) + 1.4))));
}, 1, "", true)), "join", ref _mc713[40], ((V)(""))), ((V)("#4b3b22")));
}
InvokeC(GetC(YG_16, "ST", ref _ic714[16]), "P", ref _mc713[44], g_697, InvokeC(InvokeC(HB_698, "map", ref _mc713[42], Fn((V _arrowThis728, int _argc715, V _a717, V _a718, V _a719, V _a720, V[] _rest716) => {
V a_723 = default;
V b_725 = default;
V r_727 = default;
{ V _t721 = ListOf(_a717);
{ V _t722 = GetIdx(_t721, 0D);
a_723 = _t722; }
{ V _t724 = GetIdx(_t721, 1D);
b_725 = _t724; }
{ V _t726 = GetIdx(_t721, 2D);
r_727 = _t726; }
}
return Call(circ_180, V.Undef, Add(p_695.Get(0), ((V)((ToNum(a_723) * ToNum(k_696))))), Add(p_695.Get(1), ((V)((ToNum(b_725) * ToNum(k_696))))), ((V)((ToNum(r_727) * ToNum(k_696)))));
}, 1, "", true)), "join", ref _mc713[43], ((V)(""))), ((V)("#3f9e37")));
if (!(Truthy(lo_168))) {
InvokeC(GetC(YG_16, "ST", ref _ic714[17]), "P", ref _mc713[45], g_697, Add(Call(circ_180, V.Undef, ((V)((ToNum(p_695.Get(0)) - (0.02 * ToNum(k_696))))), ((V)((ToNum(p_695.Get(1)) - (0.52 * ToNum(k_696))))), ((V)((0.2 * ToNum(k_696))))), Call(circ_180, V.Undef, ((V)((ToNum(p_695.Get(0)) - (0.28 * ToNum(k_696))))), ((V)((ToNum(p_695.Get(1)) - (0.4 * ToNum(k_696))))), ((V)((0.15 * ToNum(k_696)))))), ((V)("#6cc24f")));
}
return default;
}, 0, "", true));
x_685 = (x_685 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _mc381[47], Fn((V _arrowThis740, int _argc729, V _a731, V _a732, V _a733, V _a734, V[] _rest730) => {
V tx_737 = default;
V tz_739 = default;
{ V _t735 = ListOf(_a731);
{ V _t736 = GetIdx(_t735, 0D);
tx_737 = _t736; }
{ V _t738 = GetIdx(_t735, 1D);
tz_739 = _t738; }
}
return Call(prop_182, V.Undef, tx_737, tz_739, Fn((V _arrowThis747, int _argc741, V _a743, V _a744, V _a745, V _a746, V[] _rest742) => {
IC[] _ic750 = _ic;
Tup p_748 = default;
V k_749 = default;
p_748 = CallT(P_58, V.Undef, tx_737, ((V)(0D)), tz_739);
k_749 = p_748.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], Call(r2_20, V.Undef, ((V)((ToNum(p_748.Get(0)) - (0.4 * ToNum(k_749)))))), Call(r2_20, V.Undef, Add(p_748.Get(1), ((V)((0.05 * ToNum(k_749)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_749))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_749))))), ((V)("#2a4a20")), ((V)(0.25))), sv_167);
Invoke(GetC(YG_16, "ST", ref _ic750[20]), "tree", sv_167, p_748.Get(0), p_748.Get(1), ((V)(((3.6 * ToNum(k_749)) / 140D))), GetC(GetC(YG_16, "ST", ref _ic750[18]), "LIVE", ref _ic750[19]), ((V)(Round((((ToNum(tx_737) * 7D) + (ToNum(tz_739) * 3D)) + 300D)))), GetIdx(Arr(((V)("apple")), ((V)("white")), ((V)("pink"))), (Round(System.Math.Abs(ToNum(Add(tx_737, tz_739)))) % 3D)));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _mc381[52], Fn((V _arrowThis763, int _argc751, V _a753, V i_757, V _a755, V _a756, V[] _rest752) => {
V x_760 = default;
V z_762 = default;
{ V _t758 = ListOf(_a753);
{ V _t759 = GetIdx(_t758, 0D);
x_760 = _t759; }
{ V _t761 = GetIdx(_t758, 1D);
z_762 = _t761; }
}
return Call(prop_182, V.Undef, x_760, z_762, Fn((V _arrowThis770, int _argc764, V _a766, V _a767, V _a768, V _a769, V[] _rest765) => {
MC[] _mc780 = _mc;
Tup p_771 = default;
V k_772 = default;
V st_773 = default;
V fl_774 = default;
p_771 = CallT(P_58, V.Undef, x_760, ((V)(0D)), z_762);
k_772 = p_771.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[77], _ln[77], Call(r2_20, V.Undef, p_771.Get(0)), Call(r2_20, V.Undef, p_771.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_772))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_772))))), ((V)("#8a5a34")), ((V)(0.85))), sv_167);
st_773 = Arr();
fl_774 = NewObj(0).V;
{
double j_775 = 0;
j_775 = 0D;
while (true) {
if (!((j_775 < 7D))) break;
double a_777 = 0;
V c_778 = default;
double h_779 = 0;
a_777 = ((-0.55) + (j_775 * 0.18));
c_778 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_757, ((V)(j_775)))) % 4D));
h_779 = ((System.Math.Abs(FdLibm.Sin((j_775 * 1.7))) * 0.1) * ToNum(k_772));
PushC(st_773, ref _mc780[48], Call(circ_180, V.Undef, Add(p_771.Get(0), ((V)((a_777 * ToNum(k_772))))), ((V)(((ToNum(p_771.Get(1)) - (0.12 * ToNum(k_772))) - h_779))), ((V)((0.07 * ToNum(k_772))))));
PushC(SetK(fl_774, c_778, (GetK(fl_774, c_778) is var _t781 && Truthy(_t781) ? _t781 : Arr())), ref _mc780[49], Call(circ_180, V.Undef, Add(p_771.Get(0), ((V)((a_777 * ToNum(k_772))))), ((V)(((ToNum(p_771.Get(1)) - (0.2 * ToNum(k_772))) - h_779))), ((V)((0.055 * ToNum(k_772))))));
j_775++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[78], _ln[78], InvokeC(st_773, "join", ref _mc780[50], ((V)(""))), ((V)("#58a64a"))), sv_167);
{
foreach (V _k782 in ForInKeys(fl_774)) {
V c_783 = default;
c_783 = _k782;
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], InvokeC(GetK(fl_774, c_783), "join", ref _mc780[51], ((V)(""))), c_783), sv_167);
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_182, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis790, int _argc784, V _a786, V _a787, V _a788, V _a789, V[] _rest785) => {
Tup p_791 = default;
V k_792 = default;
V b_793 = default;
p_791 = CallT(P_58, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_792 = p_791.Get(2);
b_793 = Fn((V _arrowThis802, int _argc794, V dx_800, V dy_801, V _a798, V _a799, V[] _rest795) => {
V cx_803 = default;
V cy_804 = default;
double r_805 = 0;
cx_803 = Add(p_791.Get(0), ((V)((ToNum(dx_800) * ToNum(k_792)))));
cy_804 = Add(p_791.Get(1), ((V)((ToNum(dy_801) * ToNum(k_792)))));
r_805 = (0.12 * ToNum(k_792));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[80], _ln[80], Call(r2_20, V.Undef, cx_803), Call(r2_20, V.Undef, cy_804), Call(r2_20, V.Undef, ((V)(r_805))), ((V)("url(#hcBall)"))), sv_167);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_803) - r_805))))).S(" ").V(Call(r2_20, V.Undef, cy_804)).S("H").V(Call(r2_20, V.Undef, Add(cx_803, ((V)(r_805))))).S("M").V(Call(r2_20, V.Undef, cx_803)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_804) - r_805))))).S("V").V(Call(r2_20, V.Undef, Add(cy_804, ((V)(r_805))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_167);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, ((V)((ToNum(p_791.Get(0)) - (0.1 * ToNum(k_792)))))), Call(r2_20, V.Undef, p_791.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_792))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_792))))), ((V)("#2a4a20")), ((V)(0.25))), sv_167);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_791.Get(0)) - (0.3 * ToNum(k_792))))))).S(" ").V(Call(r2_20, V.Undef, p_791.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_791.Get(1)) - (0.55 * ToNum(k_792))))))).S("M").V(Call(r2_20, V.Undef, Add(p_791.Get(0), ((V)((0.3 * ToNum(k_792))))))).S(" ").V(Call(r2_20, V.Undef, p_791.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_791.Get(1)) - (0.55 * ToNum(k_792))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_791.Get(0)) - (0.32 * ToNum(k_792))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_791.Get(1)) - (0.3 * ToNum(k_792))))))).S("H").V(Call(r2_20, V.Undef, Add(p_791.Get(0), ((V)((0.32 * ToNum(k_792))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_791.Get(0)) - (0.32 * ToNum(k_792))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_791.Get(1)) - (0.55 * ToNum(k_792))))))).S("H").V(Call(r2_20, V.Undef, Add(p_791.Get(0), ((V)((0.32 * ToNum(k_792))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_167);
Call(b_793, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_793, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_793, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_182, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis812, int _argc806, V _a808, V _a809, V _a810, V _a811, V[] _rest807) => {
Tup p_813 = default;
V k_814 = default;
p_813 = CallT(P_58, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_814 = p_813.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[84], _ln[84], Call(r2_20, V.Undef, p_813.Get(0)), Call(r2_20, V.Undef, p_813.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_814))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_814))))), ((V)("#2a4a20")), ((V)(0.22))), sv_167);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_813.Get(0)) - (0.28 * ToNum(k_814))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_813.Get(1)) - (0.02 * ToNum(k_814))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_813.Get(0)) - (0.1 * ToNum(k_814))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_813.Get(1)) - (0.1 * ToNum(k_814))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_813.Get(0), ((V)((0.02 * ToNum(k_814))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_813.Get(1)) - (0.04 * ToNum(k_814))))))).S("L").V(Call(r2_20, V.Undef, Add(p_813.Get(0), ((V)((0.06 * ToNum(k_814))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_813.Get(1), ((V)((0.02 * ToNum(k_814))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_813.Get(0)) - (0.3 * ToNum(k_814))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_813.Get(1), ((V)((0.04 * ToNum(k_814))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_167);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[86], _ln[86], Call(r2_20, V.Undef, Add(p_813.Get(0), ((V)((0.1 * ToNum(k_814)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_813.Get(1)) - (0.24 * ToNum(k_814)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_814))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_814))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_167);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[87], _ln[87], Call(r2_20, V.Undef, Add(p_813.Get(0), ((V)((0.11 * ToNum(k_814)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_813.Get(1)) - (0.29 * ToNum(k_814)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_814))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_814))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_167);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_181, "sort", ref _mc381[53], Fn((V _arrowThis831, int _argc823, V a_829, V b_830, V _a827, V _a828, V[] _rest824) => {
return ((V)((ToNum(GetI(b_830, 0)) - ToNum(GetI(a_829, 0)))));
}, 2, "", true)), "forEach", ref _mc381[54], Fn((V _arrowThis822, int _argc815, V p_821, V _a818, V _a819, V _a820, V[] _rest816) => {
return InvokeK(p_821, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[88], _ln[88], ((V)((-XM_185))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_185)))), Add(H_40, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_167);
return default;
}, 2, "drawCourt", false);
drawHoop_94 = Fn((V _self832, int _argc833, V t_839, V _a836, V _a837, V _a838, V[] _rest834) => {
MC[] _mc874 = _mc;
IC[] _ic864 = _ic;
V moving_840 = default;
V swaying_841 = default;
V sun_842 = default;
V gq_843 = default;
Tup pb_844 = default;
Tup pt_845 = default;
double pw_846 = 0;
Tup pd_847 = default;
Tup a1_848 = default;
Tup a2_849 = default;
Tup a3_850 = default;
Tup a4_851 = default;
V bp_852 = default;
V bq_853 = default;
V box_854 = default;
Tup br_855 = default;
Tup c_856 = default;
V arc_857 = default;
double sw_858 = 0;
JsStrBuf nd_859 = null;
V ring_860 = default;
V r0_861 = default;
V r1_862 = default;
V r2b_863 = default;
if (_self832.IsNullish) _self832 = GlobalV;
moving_840 = ((System.Math.Abs((ToNum(hx_90) - ToNum((lastHx_93.IsNullish ? ((V)(1000000000D)) : lastHx_93)))) > 0.0001) ? V.True : V.False);
swaying_841 = (((ToNum(t_839) - ToNum(netAt_92)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_840)) && !(Truthy(swaying_841))) && !lastHx_93.IsNullish)) {
return default;
}
lastHx_93 = hx_90;
SetC(backG_85, "innerHTML", ((V)("")), ref _ic864[21]);
SetC(frontG_88, "innerHTML", ((V)("")), ref _ic864[22]);
InvokeC(InvokeC(shG_83, "querySelectorAll", ref _mc874[56], ((V)(".hs"))), "forEach", ref _mc874[57], Fn((V _arrowThis872, int _argc865, V e_871, V _a868, V _a869, V _a870, V[] _rest866) => {
MC[] _mc873 = _mc;
return InvokeC(e_871, "remove", ref _mc873[55]);
}, 1, "", true));
sun_842 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[89], _ln[89], ((V)("hs")), ((V)(0.2))), shG_83);
InvokeC(shG_83, "insertBefore", ref _mc874[58], sun_842, GetC(shG_83, "firstChild", ref _ic864[23]));
gq_843 = Fn((V _arrowThis882, int _argc875, V pts_881, V _a878, V _a879, V _a880, V[] _rest876) => {
MC[] _mc896 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_881, "map", ref _mc896[59], Fn((V _arrowThis894, int _argc883, V _a885, V _a886, V _a887, V _a888, V[] _rest884) => {
Tup s_895 = default;
V x_891 = default;
V z_893 = default;
{ V _t889 = ListOf(_a885);
{ V _t890 = GetIdx(_t889, 0D);
x_891 = _t890; }
{ V _t892 = GetIdx(_t889, 1D);
z_893 = _t892; }
}
s_895 = CallT(P_58, V.Undef, x_891, ((V)(0D)), z_893);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_895.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_895.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc896[60], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_842);
}, 1, "", true);
Call(gq_843, V.Undef, Arr(Arr(((V)((ToNum(hx_90) - 0.06))), ((V)(PZ_49))), Arr(Add(hx_90, ((V)(0.06))), ((V)(PZ_49))), Arr(Add(hx_90, ((V)(1.05))), ((V)((PZ_49 - 3.2)))), Arr(Add(hx_90, ((V)(0.93))), ((V)((PZ_49 - 3.2))))));
Call(gq_843, V.Undef, Arr(Arr(Add(hx_90, ((V)(0.95))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_90, ((V)(2.55))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_90, ((V)(2.75))), ((V)((PZ_49 - 4.05)))), Arr(Add(hx_90, ((V)(1.15))), ((V)((PZ_49 - 4.05))))));
pb_844 = CallT(P_58, V.Undef, hx_90, ((V)(0D)), ((V)(PZ_49)));
pt_845 = CallT(P_58, V.Undef, hx_90, ((V)(3.75)), ((V)(PZ_49)));
pw_846 = (0.11 * ToNum(pb_844.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, pb_844.Get(0)), Call(r2_20, V.Undef, pb_844.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_844.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_844.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_85);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_844.Get(0)) - (0.42 * ToNum(pb_844.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_844.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_844.Get(0)) - (0.36 * ToNum(pb_844.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_844.Get(1)) - (0.22 * ToNum(pb_844.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_844.Get(0), ((V)((0.36 * ToNum(pb_844.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_844.Get(0), ((V)((0.42 * ToNum(pb_844.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_844.Get(1))).S("Z").End())), ((V)("#b8862a")), ((V)("#4b3b22")), ((V)(1.4)), ((V)("round"))), backG_85);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], Call(r2_20, V.Undef, ((V)((ToNum(pb_844.Get(0)) - (pw_846 / 2D))))), Call(r2_20, V.Undef, pt_845.Get(1)), Call(r2_20, V.Undef, ((V)(pw_846))), Call(r2_20, V.Undef, ((V)((ToNum(pb_844.Get(1)) - ToNum(pt_845.Get(1)))))), ((V)("url(#hcPole)")), ((V)("#4b3b22")), ((V)(1.2))), backG_85);
pd_847 = CallT(P_58, V.Undef, hx_90, ((V)(1.5)), ((V)(PZ_49)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[94], _ln[94], Call(r2_20, V.Undef, ((V)((ToNum(pb_844.Get(0)) - (pw_846 * 0.9))))), Call(r2_20, V.Undef, pd_847.Get(1)), Call(r2_20, V.Undef, ((V)((pw_846 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_844.Get(1)) - (0.22 * ToNum(pb_844.Get(2)))) - ToNum(pd_847.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_85);
a1_848 = CallT(P_58, V.Undef, hx_90, ((V)(3.65)), ((V)(PZ_49)));
a2_849 = CallT(P_58, V.Undef, hx_90, ((V)(3.57)), ((V)((BZ_48 + 0.05))));
a3_850 = CallT(P_58, V.Undef, hx_90, ((V)(3.25)), ((V)(PZ_49)));
a4_851 = CallT(P_58, V.Undef, hx_90, ((V)(3.15)), ((V)((BZ_48 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_848.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_848.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_849.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_849.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_850.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_850.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_851.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_851.Get(1))).End())), ((V)("#b8862a")), ((V)(4D)), ((V)("round"))), backG_85);
bp_852 = Fn((V _arrowThis905, int _argc897, V u_903, V v_904, V _a901, V _a902, V[] _rest898) => {
return Call(P_58, V.Undef, ((V)(((ToNum(hx_90) - 0.9) + (1.8 * ToNum(u_903))))), ((V)((BT_50 - (1.07 * ToNum(v_904))))), ((V)(BZ_48)));
}, 2, "", true);
bq_853 = Fn((V _arrowThis916, int _argc906, V pts_912, V a_913, V dx_914, V dy_915, V[] _rest907) => {
MC[] _mc933 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[96], _ln[96], ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_912, "map", ref _mc933[61], Fn((V _arrowThis929, int _argc917, V _a919, V i_923, V _a921, V _a922, V[] _rest918) => {
Tup p_930 = default;
V u_926 = default;
V v_928 = default;
{ V _t924 = ListOf(_a919);
{ V _t925 = GetIdx(_t924, 0D);
u_926 = _t925; }
{ V _t927 = GetIdx(_t924, 1D);
v_928 = _t927; }
}
p_930 = CallT(bp_852, V.Undef, u_926, v_928);
return ((V)(JsStrBuf.Begin().S((Truthy(i_923) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_930.Get(0), (dx_914 is var _t931 && Truthy(_t931) ? _t931 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_930.Get(1), (dy_915 is var _t932 && Truthy(_t932) ? _t932 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _mc933[62], ((V)("")))).S("Z").End()))), a_913), backG_85);
}, 4, "", true);
box_854 = Fn((V _arrowThis944, int _argc934, V u0_940, V v0_941, V u1_942, V v1_943, V[] _rest935) => {
return Arr(Arr(u0_940, v0_941), Arr(u1_942, v0_941), Arr(u1_942, v1_943), Arr(u0_940, v1_943));
}, 4, "", true);
Call(bq_853, V.Undef, Call(box_854, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[97], _ln[97], ((V)("#2a2034")), ((V)(0.25))), ((V)(2D)), ((V)(3D)));
Call(bq_853, V.Undef, Call(box_854, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[98], _ln[98], ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D)), ((V)("round"))));
Call(bq_853, V.Undef, Call(box_854, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[99], _ln[99], ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))));
Call(bq_853, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), Lit(ref _sh[100], _ln[100], ((V)("#ffffff")), ((V)(0.6))));
Call(bq_853, V.Undef, Call(box_854, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), Lit(ref _sh[101], _ln[101], ((V)("none")), ((V)("#d4a52e")), ((V)(2.4))));
Call(bq_853, V.Undef, Call(box_854, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[102], _ln[102], ((V)("#d4a52e"))));
Call(bq_853, V.Undef, Call(box_854, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)("none")), ((V)("#4b3b22")), ((V)(1.2))), ((V)((-0D))), ((V)((-0D))));
br_855 = CallT(P_58, V.Undef, hx_90, ((V)((RY_46 - 0.02))), ((V)((BZ_48 - 0.01))));
c_856 = CallT(P_58, V.Undef, hx_90, ((V)(RY_46)), ((V)(RZ_47)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_855.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_855.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_855.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_855.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_856.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_856.Get(1)) - 1D) - ((RR_44 * ToNum(c_856.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_856.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_856.Get(1)) - 1D) - ((RR_44 * ToNum(c_856.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c9962a")), ((V)("#4b3b22")), ((V)(1D))), backG_85);
arc_857 = Fn((V _arrowThis956, int _argc945, V a0_951, V a1_952, V w_953, V col_954, V[] _rest946) => {
JsStrBuf d_957 = null;
V g_955 = default;
g_955 = (_argc945 > 4 ? _rest946[0] : V.Undef);
d_957 = JsStrBuf.Local("");
{
double i_958 = 0;
i_958 = 0D;
while (true) {
if (!((i_958 <= 16D))) break;
V a_960 = default;
Tup s_961 = default;
a_960 = Add(a0_951, ((V)((((ToNum(a1_952) - ToNum(a0_951)) * i_958) / 16D))));
s_961 = CallT(P_58, V.Undef, Add(hx_90, ((V)((FdLibm.Cos(ToNum(a_960)) * RR_44)))), ((V)(RY_46)), ((V)((RZ_47 + (FdLibm.Sin(ToNum(a_960)) * RR_44)))));
d_957.S((NumTruthy(i_958) ? "L" : "M")).V(Call(r2_20, V.Undef, s_961.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_961.Get(1)));
i_958++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], ((V)(d_957.Str)), ((V)("none")), col_954, w_953, ((V)("round"))), g_955);
return default;
}, 5, "", true);
Call(arc_857, V.Undef, GetC(V_55, "a", ref _ic864[24]), Add(GetC(V_55, "a", ref _ic864[25]), ((V)(System.Math.PI))), ((V)(4.2)), ((V)("#4b3b22")), backG_85);
Call(arc_857, V.Undef, GetC(V_55, "a", ref _ic864[26]), Add(GetC(V_55, "a", ref _ic864[27]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c9962a")), backG_85);
sw_858 = ((netSw_91 * FdLibm.Sin(((ToNum(t_839) - ToNum(netAt_92)) / 70D))) * FdLibm.Exp(((-(ToNum(t_839) - ToNum(netAt_92))) / 500D)));
nd_859 = JsStrBuf.Local("");
ring_860 = Fn((V _arrowThis971, int _argc962, V yy_968, V rr_969, V k_970, V _a967, V[] _rest963) => {
MC[] _mc983 = _mc;
IC[] _ic982 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic982[28]), V.Undef, ((V)(12D)))).V, "map", ref _mc983[63], Fn((V _arrowThis980, int _argc972, V __978, V i_979, V _a976, V _a977, V[] _rest973) => {
double a_981 = 0;
a_981 = (((ToNum(i_979) / 12D) * System.Math.PI) * 2D);
return Call(P_58, V.Undef, Add(Add(hx_90, ((V)((FdLibm.Cos(a_981) * ToNum(rr_969))))), ((V)(((sw_858 * 0.05) * ToNum(k_970))))), yy_968, ((V)((RZ_47 + (FdLibm.Sin(a_981) * ToNum(rr_969))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_861 = Call(ring_860, V.Undef, ((V)(RY_46)), ((V)(RR_44)), ((V)(0D)));
r1_862 = Call(ring_860, V.Undef, ((V)((RY_46 - 0.22))), ((V)((RR_44 * 0.82))), ((V)(1D)));
r2b_863 = Call(ring_860, V.Undef, ((V)((RY_46 - 0.42))), ((V)((RR_44 * 0.6))), ((V)(2D)));
{
double i_984 = 0;
i_984 = 0D;
while (true) {
if (!((i_984 < 12D))) break;
double j_986 = 0;
j_986 = ((i_984 + 1D) % 12D);
nd_859.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_861, i_984), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_861, i_984), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_862, j_986), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_862, j_986), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_863, i_984), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_863, i_984), 1)));
nd_859.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_861, j_986), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_861, j_986), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_862, i_984), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_862, i_984), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_863, j_986), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_863, j_986), 1)));
i_984++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)(nd_859.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_88);
Call(arc_857, V.Undef, Add(GetC(V_55, "a", ref _ic864[29]), ((V)(System.Math.PI))), Add(GetC(V_55, "a", ref _ic864[30]), ((V)((System.Math.PI * 2D)))), ((V)(4.6)), ((V)("#4b3b22")), frontG_88);
Call(arc_857, V.Undef, Add(GetC(V_55, "a", ref _ic864[31]), ((V)(System.Math.PI))), Add(GetC(V_55, "a", ref _ic864[32]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f2c24e")), frontG_88);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], Call(r2_20, V.Undef, c_856.Get(0)), Call(r2_20, V.Undef, c_856.Get(1)), Call(r2_20, V.Undef, ((V)((RR_44 * ToNum(c_856.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_856.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_88);
return default;
}, 1, "drawHoop", false);
stepB_95 = Fn((V _self987, int _argc988, V b_994, V dt_995, V h_996, V t_997, V[] _rest989) => {
MC[] _mc1017 = _mc;
IC[] _ic1011 = _ic;
V py_999 = default;
double ins0_1000 = 0;
double rx_1001 = 0;
double rz_1002 = 0;
V d_1003 = default;
V qx_1004 = default;
double qz_1005 = 0;
double ex_1006 = 0;
double ey_1007 = 0;
double ez_1008 = 0;
double dist_1009 = 0;
double din_1010 = 0;
V @out_998 = default;
if (_self987.IsNullish) _self987 = GlobalV;
@out_998 = (_argc988 > 4 ? _rest989[0] : V.Undef);
py_999 = GetC(b_994, "y", ref _ic1011[33]);
ins0_1000 = Hypot((ToNum(GetC(b_994, "x", ref _ic1011[34])) - ToNum(h_996)), (ToNum(GetC(b_994, "z", ref _ic1011[35])) - RZ_47));
OpSetC(b_994, "vy", 1, ((V)((G_42 * ToNum(dt_995)))), ref _ic1011[36]);
OpSetC(b_994, "x", 0, ((V)((ToNum(GetC(b_994, "vx", ref _ic1011[37])) * ToNum(dt_995)))), ref _ic1011[38]);
OpSetC(b_994, "y", 0, ((V)((ToNum(GetC(b_994, "vy", ref _ic1011[39])) * ToNum(dt_995)))), ref _ic1011[40]);
OpSetC(b_994, "z", 0, ((V)((ToNum(GetC(b_994, "vz", ref _ic1011[41])) * ToNum(dt_995)))), ref _ic1011[42]);
rx_1001 = (ToNum(GetC(b_994, "x", ref _ic1011[43])) - ToNum(h_996));
rz_1002 = (ToNum(GetC(b_994, "z", ref _ic1011[44])) - RZ_47);
d_1003 = (((V)(Hypot(rx_1001, rz_1002))) is var _t1012 && Truthy(_t1012) ? _t1012 : ((V)(0.000001)));
qx_1004 = Add(h_996, ((V)(((RR_44 * rx_1001) / ToNum(d_1003)))));
qz_1005 = (RZ_47 + ((RR_44 * rz_1002) / ToNum(d_1003)));
ex_1006 = (ToNum(GetC(b_994, "x", ref _ic1011[45])) - ToNum(qx_1004));
ey_1007 = (ToNum(GetC(b_994, "y", ref _ic1011[46])) - RY_46);
ez_1008 = (ToNum(GetC(b_994, "z", ref _ic1011[47])) - qz_1005);
dist_1009 = Hypot(ex_1006, ey_1007, ez_1008);
if ((dist_1009 < (BR_43 + RT_45))) {
double nx_1013 = 0;
double ny_1014 = 0;
double nz_1015 = 0;
double vn_1016 = 0;
nx_1013 = (ex_1006 / dist_1009);
ny_1014 = (ey_1007 / dist_1009);
nz_1015 = (ez_1008 / dist_1009);
vn_1016 = (((ToNum(GetC(b_994, "vx", ref _ic1011[48])) * nx_1013) + (ToNum(GetC(b_994, "vy", ref _ic1011[49])) * ny_1014)) + (ToNum(GetC(b_994, "vz", ref _ic1011[50])) * nz_1015));
if ((vn_1016 < 0D)) {
OpSetC(b_994, "vx", 1, ((V)(((1.55 * vn_1016) * nx_1013))), ref _ic1011[51]);
OpSetC(b_994, "vy", 1, ((V)(((1.55 * vn_1016) * ny_1014))), ref _ic1011[52]);
OpSetC(b_994, "vz", 1, ((V)(((1.55 * vn_1016) * nz_1015))), ref _ic1011[53]);
OpSetC(b_994, "vx", 2, ((V)(0.92)), ref _ic1011[54]);
OpSetC(b_994, "vz", 2, ((V)(0.92)), ref _ic1011[55]);
IncM(b_994, "rim", 1D, false);
PushC(GetC(@out_998, "ev", ref _ic1011[56]), ref _mc1017[64], Arr(t_997, ((V)("rim"))));
}
SetC(b_994, "x", Add(qx_1004, ((V)((nx_1013 * (BR_43 + RT_45))))), ref _ic1011[57]);
SetC(b_994, "y", ((V)((RY_46 + (ny_1014 * (BR_43 + RT_45))))), ref _ic1011[58]);
SetC(b_994, "z", ((V)((qz_1005 + (nz_1015 * (BR_43 + RT_45))))), ref _ic1011[59]);
}
if ((((((GtN(GetC(b_994, "vz", ref _ic1011[60]), 0D) && GtN(Add(GetC(b_994, "z", ref _ic1011[61]), ((V)(BR_43))), BZ_48)) && LtN(GetC(b_994, "z", ref _ic1011[62]), (BZ_48 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_994, "x", ref _ic1011[63])) - ToNum(h_996))) < (0.9 + (BR_43 * 0.5)))) && GtN(GetC(b_994, "y", ref _ic1011[64]), ((BT_50 - 1.07) - (BR_43 * 0.5)))) && LtN(GetC(b_994, "y", ref _ic1011[65]), (BT_50 + (BR_43 * 0.5))))) {
SetC(b_994, "vz", ((V)(((-ToNum(GetC(b_994, "vz", ref _ic1011[66]))) * 0.6))), ref _ic1011[67]);
OpSetC(b_994, "vx", 2, ((V)(0.9)), ref _ic1011[68]);
SetC(b_994, "z", ((V)((BZ_48 - BR_43))), ref _ic1011[69]);
IncM(b_994, "board", 1D, false);
PushC(GetC(@out_998, "ev", ref _ic1011[70]), ref _mc1017[65], Arr(t_997, ((V)("board"))));
}
din_1010 = Hypot((ToNum(GetC(b_994, "x", ref _ic1011[71])) - ToNum(h_996)), (ToNum(GetC(b_994, "z", ref _ic1011[72])) - RZ_47));
if ((((LtN(GetC(b_994, "y", ref _ic1011[73]), RY_46) && GtN(GetC(b_994, "y", ref _ic1011[74]), (RY_46 - 0.45))) && (ins0_1000 < RR_44)) && GeN(py_999, (RY_46 - 0.45)))) {
if ((din_1010 > ((RR_44 * 0.78) - (BR_43 * 0.4)))) {
double k_1018 = 0;
k_1018 = (((RR_44 * 0.78) - (BR_43 * 0.4)) / din_1010);
SetC(b_994, "x", Add(h_996, ((V)(((ToNum(GetC(b_994, "x", ref _ic1011[75])) - ToNum(h_996)) * k_1018)))), ref _ic1011[76]);
SetC(b_994, "z", ((V)((RZ_47 + ((ToNum(GetC(b_994, "z", ref _ic1011[77])) - RZ_47) * k_1018)))), ref _ic1011[78]);
}
OpSetC(b_994, "vx", 2, ((V)(0.9)), ref _ic1011[79]);
OpSetC(b_994, "vz", 2, ((V)(0.9)), ref _ic1011[80]);
OpSetC(b_994, "vy", 2, ((V)(0.97)), ref _ic1011[81]);
}
if (((((!(Truthy(GetC(b_994, "scored", ref _ic1011[82]))) && GeN(py_999, RY_46)) && LtN(GetC(b_994, "y", ref _ic1011[83]), RY_46)) && LtN(GetC(b_994, "vy", ref _ic1011[84]), 0D)) && (Hypot((ToNum(GetC(b_994, "x", ref _ic1011[85])) - ToNum(h_996)), (ToNum(GetC(b_994, "z", ref _ic1011[86])) - RZ_47)) < (RR_44 - 0.02)))) {
SetC(b_994, "scored", ((V)(1D)), ref _ic1011[87]);
SetC(@out_998, "scored", ((V)(1D)), ref _ic1011[88]);
SetC(@out_998, "swish", ((V)(((!(Truthy(GetC(b_994, "rim", ref _ic1011[89]))) && !(Truthy(GetC(b_994, "board", ref _ic1011[90])))) ? 1D : 0D))), ref _ic1011[91]);
SetC(@out_998, "tScore", t_997, ref _ic1011[92]);
PushC(GetC(@out_998, "ev", ref _ic1011[93]), ref _mc1017[66], Arr(t_997, ((V)("basket"))));
}
if (LtN(GetC(b_994, "y", ref _ic1011[94]), BR_43)) {
SetC(b_994, "y", ((V)(BR_43)), ref _ic1011[95]);
if ((System.Math.Abs(ToNum(GetC(b_994, "vy", ref _ic1011[96]))) > 1.2)) {
IncM(b_994, "bounces", 1D, false);
PushC(GetC(@out_998, "ev", ref _ic1011[97]), ref _mc1017[67], Arr(t_997, ((V)("ground"))));
if (LtN(GetC(@out_998, "tGround", ref _ic1011[98]), 0D)) {
SetC(@out_998, "tGround", t_997, ref _ic1011[99]);
}
}
SetC(b_994, "vy", ((V)(((-ToNum(GetC(b_994, "vy", ref _ic1011[100]))) * 0.55))), ref _ic1011[101]);
OpSetC(b_994, "vx", 2, ((V)(0.8)), ref _ic1011[102]);
OpSetC(b_994, "vz", 2, ((V)(0.8)), ref _ic1011[103]);
if ((System.Math.Abs(ToNum(GetC(b_994, "vy", ref _ic1011[104]))) < 0.6)) {
SetC(b_994, "vy", ((V)(0D)), ref _ic1011[105]);
}
}
return default;
}, 5, "stepB", false);
sim_96 = Fn((V _self1019, int _argc1020, V v_1026, V ph_1027, V tL_1028, V quick_1029, V[] _rest1021) => {
MC[] _mc1038 = _mc;
IC[] _ic1037 = _ic;
double ct_1030 = 0;
V b_1031 = default;
V @out_1032 = default;
double n_1033 = 0;
if (_self1019.IsNullish) _self1019 = GlobalV;
ct_1030 = FdLibm.Cos(TH_61);
b_1031 = Lit(ref _sh[108], _ln[108], GetI(REL_71, 0), GetI(REL_71, 1), GetI(REL_71, 2), ((V)(((FdLibm.Sin(ToNum(ph_1027)) * ToNum(v_1026)) * ct_1030))), ((V)(((FdLibm.Cos(ToNum(ph_1027)) * ToNum(v_1026)) * ct_1030))), ((V)((ToNum(v_1026) * FdLibm.Sin(TH_61)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1032 = Lit(ref _sh[109], _ln[109], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), tL_1028);
n_1033 = Round((LIFE_66 / DT_65));
{
double i_1034 = 0;
i_1034 = 0D;
while (true) {
if (!((i_1034 <= n_1033))) break;
double t_1036 = 0;
t_1036 = (i_1034 * DT_65);
PushC(GetC(@out_1032, "pos", ref _ic1037[109]), ref _mc1038[68], Arr(GetC(b_1031, "x", ref _ic1037[106]), GetC(b_1031, "y", ref _ic1037[107]), GetC(b_1031, "z", ref _ic1037[108])));
Call(stepB_95, V.Undef, b_1031, ((V)(DT_65)), Call(hxAt_80, V.Undef, Add(tL_1028, ((V)((t_1036 * 1000D))))), ((V)(t_1036)), @out_1032);
if (Truthy((quick_1029 is var _t1041 && !Truthy(_t1041) ? _t1041 : ((GetC(@out_1032, "scored", ref _ic1037[110]) is var _t1039 && Truthy(_t1039) ? _t1039 : (GeN(GetC(@out_1032, "tGround", ref _ic1037[111]), 0D) ? V.True : V.False)) is var _t1040 && Truthy(_t1040) ? _t1040 : ((t_1036 > 2.4) ? V.True : V.False))))) {
break;
}
i_1034++;
}
}
return @out_1032;
return default;
}, 4, "sim", false);
aimAt_97 = Fn((V _self1042, int _argc1043, V d_1049, V tL_1050, V _a1047, V _a1048, V[] _rest1044) => {
double ct_1051 = 0;
double dy_1052 = 0;
V X_1053 = default;
V v_1054 = default;
V ph_1055 = default;
if (_self1042.IsNullish) _self1042 = GlobalV;
ct_1051 = FdLibm.Cos(TH_61);
dy_1052 = (RY_46 - ToNum(GetI(REL_71, 1)));
X_1053 = Add(Call(hxAt_80, V.Undef, tL_1050), d_1049);
v_1054 = vMid_74;
ph_1055 = PH0_73;
{
double i_1056 = 0;
i_1056 = 0D;
while (true) {
if (!((i_1056 < 3D))) break;
double dx_1058 = 0;
double dz_1059 = 0;
double L_1060 = 0;
dx_1058 = (ToNum(X_1053) - ToNum(GetI(REL_71, 0)));
dz_1059 = ((RZ_47 + 0.03) - ToNum(GetI(REL_71, 2)));
L_1060 = Hypot(dx_1058, dz_1059);
ph_1055 = ((V)(FdLibm.Atan2(dx_1058, dz_1059)));
v_1054 = ((V)(System.Math.Sqrt((((G_42 * L_1060) * L_1060) / (((2D * ct_1051) * ct_1051) * ((L_1060 * FdLibm.Tan(TH_61)) - dy_1052))))));
X_1053 = Add(Call(hxAt_80, V.Undef, Add(tL_1050, ((V)(((L_1060 / (ToNum(v_1054) * ct_1051)) * 1000D))))), d_1049);
i_1056++;
}
}
return Lit(ref _sh[110], _ln[110], v_1054, ph_1055);
return default;
}, 2, "aimAt", false);
mkBall_114 = Fn((V _self1061, int _argc1062, V layer_1068, V _a1065, V _a1066, V _a1067, V[] _rest1063) => {
V g_1069 = default;
V sh_1070 = default;
V b_1071 = default;
V sm_1072 = default;
V hl_1073 = default;
V fl_1074 = default;
if (_self1061.IsNullish) _self1061 = GlobalV;
g_1069 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1068 is var _t1075 && Truthy(_t1075) ? _t1075 : slotH_89));
sh_1070 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], ((V)("#2a2034")), ((V)(0.18))), shG_83);
b_1071 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[112], _ln[112], ((V)(10D)), ((V)("url(#ygBall)"))), g_1069);
sm_1072 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1069);
hl_1073 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[114], _ln[114], ((V)("#ffffff")), ((V)(0.35))), g_1069);
fl_1074 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[115], _ln[115], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1069);
return Lit(ref _sh[116], _ln[116], g_1069, sh_1070, b_1071, sm_1072, hl_1073, fl_1074, GetI(HOLD_70, 0), GetI(HOLD_70, 1), GetI(HOLD_70, 2), ((V)(0D)), tNow_110, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_115 = Fn((V _self1076, int _argc1077, V o_1083, V t_1084, V _a1081, V _a1082, V[] _rest1078) => {
MC[] _mc1093 = _mc;
IC[] _ic1092 = _ic;
Tup s_1085 = default;
double r_1086 = 0;
V sp_1087 = default;
double c_1088 = 0;
double sn_1089 = 0;
Tup g0_1090 = default;
V hgt_1091 = default;
if (_self1076.IsNullish) _self1076 = GlobalV;
s_1085 = CallT(P_58, V.Undef, GetC(o_1083, "x", ref _ic1092[112]), GetC(o_1083, "y", ref _ic1092[113]), GetC(o_1083, "z", ref _ic1092[114]));
r_1086 = ((BR_43 * ToNum(s_1085.Get(2))) * ToNum((GetC(o_1083, "pop", ref _ic1092[116]).IsNullish ? ((V)(1D)) : GetC(o_1083, "pop", ref _ic1092[115]))));
InvokeC(GetC(o_1083, "b", ref _ic1092[117]), "setAttribute", ref _mc1093[69], ((V)("cx")), Call(r2_20, V.Undef, s_1085.Get(0)));
InvokeC(GetC(o_1083, "b", ref _ic1092[118]), "setAttribute", ref _mc1093[70], ((V)("cy")), Call(r2_20, V.Undef, s_1085.Get(1)));
InvokeC(GetC(o_1083, "b", ref _ic1092[119]), "setAttribute", ref _mc1093[71], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1086))));
sp_1087 = GetC(o_1083, "spin", ref _ic1092[120]);
c_1088 = FdLibm.Cos(ToNum(sp_1087));
sn_1089 = FdLibm.Sin(ToNum(sp_1087));
InvokeC(GetC(o_1083, "sm", ref _ic1092[121]), "setAttribute", ref _mc1093[72], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1085.Get(0)) - (r_1086 * c_1088)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1085.Get(1)) - (r_1086 * sn_1089)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1085.Get(0), ((V)((r_1086 * c_1088)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1085.Get(1), ((V)((r_1086 * sn_1089)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1085.Get(0), ((V)((r_1086 * sn_1089)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1085.Get(1)) - (r_1086 * c_1088)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1085.Get(0)) - ((r_1086 * 0.25) * c_1088)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1085.Get(1)) - ((r_1086 * 0.25) * sn_1089)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1085.Get(0)) - (r_1086 * sn_1089)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1085.Get(1), ((V)((r_1086 * c_1088)))))).End())));
InvokeC(GetC(o_1083, "hl", ref _ic1092[122]), "setAttribute", ref _mc1093[73], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1085.Get(0)) - (r_1086 * 0.35))))));
InvokeC(GetC(o_1083, "hl", ref _ic1092[123]), "setAttribute", ref _mc1093[74], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1085.Get(1)) - (r_1086 * 0.4))))));
InvokeC(GetC(o_1083, "hl", ref _ic1092[124]), "setAttribute", ref _mc1093[75], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1086 * 0.4)))));
InvokeC(GetC(o_1083, "hl", ref _ic1092[125]), "setAttribute", ref _mc1093[76], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1086 * 0.25)))));
InvokeC(GetC(o_1083, "fl", ref _ic1092[126]), "setAttribute", ref _mc1093[77], ((V)("cx")), Call(r2_20, V.Undef, s_1085.Get(0)));
InvokeC(GetC(o_1083, "fl", ref _ic1092[127]), "setAttribute", ref _mc1093[78], ((V)("cy")), Call(r2_20, V.Undef, s_1085.Get(1)));
InvokeC(GetC(o_1083, "fl", ref _ic1092[128]), "setAttribute", ref _mc1093[79], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1086 + 2D)))));
InvokeC(GetC(o_1083, "fl", ref _ic1092[130]), "setAttribute", ref _mc1093[80], ((V)("opacity")), ((V)((Truthy(GetC(o_1083, "fire", ref _ic1092[129])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1084) / 60D)))) : 0D))));
g0_1090 = CallT(P_58, V.Undef, GetC(o_1083, "x", ref _ic1092[131]), ((V)(0D)), GetC(o_1083, "z", ref _ic1092[132]));
hgt_1091 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1083, "y", ref _ic1092[133])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1083, "sh", ref _ic1092[135]), "setAttribute", ref _mc1093[81], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1090.Get(0), ((V)((ToNum(GetC(o_1083, "y", ref _ic1092[134])) * 3D))))));
InvokeC(GetC(o_1083, "sh", ref _ic1092[136]), "setAttribute", ref _mc1093[82], ((V)("cy")), Call(r2_20, V.Undef, g0_1090.Get(1)));
InvokeC(GetC(o_1083, "sh", ref _ic1092[137]), "setAttribute", ref _mc1093[83], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1090.Get(2))) * 1.1) * ToNum(hgt_1091))))));
InvokeC(GetC(o_1083, "sh", ref _ic1092[138]), "setAttribute", ref _mc1093[84], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1090.Get(2))) * 0.3) * ToNum(hgt_1091))))));
InvokeC(GetC(o_1083, "sh", ref _ic1092[139]), "setAttribute", ref _mc1093[85], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1091))))));
return default;
}, 2, "drawBall", false);
slideTarget_119 = Fn((V _self1094, int _argc1095, V t_1101, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
IC[] _ic1103 = _ic;
V dt_1102 = default;
if (_self1094.IsNullish) _self1094 = GlobalV;
if (GtN(GetC(tg_116, "stop", ref _ic1103[140]), 0D)) {
if (Lt(t_1101, GetC(tg_116, "stop", ref _ic1103[141]))) {
SetC(tg_116, "lt", t_1101, ref _ic1103[142]);
return default;
}
SetC(tg_116, "stop", ((V)(0D)), ref _ic1103[143]);
}
dt_1102 = (LtN(GetC(tg_116, "lt", ref _ic1103[145]), 0D) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)(((ToNum(t_1101) - ToNum(GetC(tg_116, "lt", ref _ic1103[144]))) / 1000D))), ((V)(0D)), ((V)(0.1))));
SetC(tg_116, "lt", t_1101, ref _ic1103[146]);
OpSetC(tg_116, "u", 0, ((V)(((ToNum(GetC(tg_116, "dir", ref _ic1103[147])) * ToNum(Call(TV_118, V.Undef))) * ToNum(dt_1102)))), ref _ic1103[148]);
if (GtN(GetC(tg_116, "u", ref _ic1103[149]), TA_117)) {
SetC(tg_116, "u", ((V)(((2D * TA_117) - ToNum(GetC(tg_116, "u", ref _ic1103[150]))))), ref _ic1103[151]);
SetC(tg_116, "dir", ((V)((-1D))), ref _ic1103[152]);
} else {
if (LtN(GetC(tg_116, "u", ref _ic1103[153]), (-TA_117))) {
SetC(tg_116, "u", ((V)((((-2D) * TA_117) - ToNum(GetC(tg_116, "u", ref _ic1103[154]))))), ref _ic1103[155]);
SetC(tg_116, "dir", ((V)(1D)), ref _ic1103[156]);
}
}
return default;
}, 1, "slideTarget", false);
judge_120 = Fn((V _self1104, int _argc1105, V t_1111, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
IC[] _ic1115 = _ic;
V was_1112 = default;
V A1_1113 = default;
V S1_1114 = default;
if (_self1104.IsNullish) _self1104 = GlobalV;
was_1112 = GetC(tg_116, "ok", ref _ic1115[157]);
SetC(tg_116, "ok", ((V)(0D)), ref _ic1115[158]);
SetC(tg_116, "tL", ((V)((-1D))), ref _ic1115[159]);
if (Truthy((((((!(Truthy(held_103)) ? V.True : V.False) is var _t1116 && Truthy(_t1116) ? _t1116 : thr_111) is var _t1117 && Truthy(_t1117) ? _t1117 : mv_135) is var _t1118 && Truthy(_t1118) ? _t1118 : wantMove_134) is var _t1119 && Truthy(_t1119) ? _t1119 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1115[160]))) ? V.True : V.False)))) {
return default;
}
SetC(tg_116, "d", GetC(tg_116, "u", ref _ic1115[161]), ref _ic1115[162]);
SetC(tg_116, "tL", Add(t_1111, ((V)(THROW_62))), ref _ic1115[163]);
if ((System.Math.Abs(ToNum(GetC(tg_116, "d", ref _ic1115[164]))) > 0.5)) {
return default;
}
A1_1113 = Call(aimAt_97, V.Undef, GetC(tg_116, "d", ref _ic1115[165]), GetC(tg_116, "tL", ref _ic1115[166]));
S1_1114 = Call(sim_96, V.Undef, GetC(A1_1113, "v", ref _ic1115[167]), GetC(A1_1113, "ph", ref _ic1115[168]), GetC(tg_116, "tL", ref _ic1115[169]), (true ? V.True : V.False));
SetC(tg_116, "ok", ((V)((Truthy((GetC(S1_1114, "scored", ref _ic1115[170]) is var _t1121 && !Truthy(_t1121) ? _t1121 : (GetC(S1_1114, "swish", ref _ic1115[171]) is var _t1120 && Truthy(_t1120) ? _t1120 : was_1112))) ? 1D : 0D))), ref _ic1115[172]);
return default;
}, 1, "judge", false);
drawTarget_124 = Fn((V _self1122, int _argc1123, V t_1129, V _a1126, V _a1127, V _a1128, V[] _rest1124) => {
MC[] _mc1136 = _mc;
IC[] _ic1137 = _ic;
Tup c_1130 = default;
Tup q_1131 = default;
V stop_1132 = default;
double r_1133 = 0;
double pop_1134 = 0;
V ready_1135 = default;
if (_self1122.IsNullish) _self1122 = GlobalV;
if (Truthy(mv_135)) {
InvokeC(YG_16, "set", ref _mc1136[86], tgG_121, ((V)("visibility")), ((V)("hidden")));
return default;
}
c_1130 = CallT(P_58, V.Undef, Add(hx_90, GetC(tg_116, "u", ref _ic1137[173])), ((V)(RY_46)), ((V)(RZ_47)));
q_1131 = CallT(P_58, V.Undef, Add(hx_90, GetC(tg_116, "u", ref _ic1137[174])), ((V)(SQY_51)), ((V)(BZ_48)));
stop_1132 = (GtN(GetC(tg_116, "stop", ref _ic1137[175]), 0D) ? V.True : V.False);
r_1133 = (((RR_44 * ToNum(c_1130.Get(2))) * 0.55) + 2D);
pop_1134 = (1D + (0.4 * Max(0D, (1D - ((ToNum(t_1129) - ToNum(GetC(tg_116, "st", ref _ic1137[176]))) / 160D)))));
ready_1135 = ((held_103 is var _t1138 && !Truthy(_t1138) ? _t1138 : (!(Truthy(thr_111)) ? V.True : V.False)) is var _t1139 && !Truthy(_t1139) ? _t1139 : (!(Truthy(wantMove_134)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc1136[87], tgG_121, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc1136[88], tgG_121, ((V)("opacity")), ((V)((Truthy((stop_1132 is var _t1140 && Truthy(_t1140) ? _t1140 : ready_1135)) ? 1D : 0.45))));
InvokeC(YG_16, "set", ref _mc1136[89], tgG_121, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_1131.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_1131.Get(1))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((r_1133 * pop_1134))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc1136[90], tRed_122, ((V)("visibility")), ((V)((Truthy((stop_1132 is var _t1141 && Truthy(_t1141) ? _t1141 : (!(Truthy(GetC(tg_116, "ok", ref _ic1137[177]))) ? V.True : V.False))) ? "visible" : "hidden"))));
InvokeC(YG_16, "set", ref _mc1136[91], tGreen_123, ((V)("visibility")), ((V)((Truthy(((!(Truthy(stop_1132)) ? V.True : V.False) is var _t1142 && !Truthy(_t1142) ? _t1142 : GetC(tg_116, "ok", ref _ic1137[178]))) ? "visible" : "hidden"))));
return default;
}, 1, "drawTarget", false);
shoot_125 = Fn((V _self1143, int _argc1144, V _a1146, V _a1147, V _a1148, V _a1149, V[] _rest1145) => {
MC[] _mc1157 = _mc;
IC[] _ic1156 = _ic;
V d_1150 = default;
V tL_1151 = default;
V A1_1152 = default;
if (_self1143.IsNullish) _self1143 = GlobalV;
if (Truthy(((((!(Truthy(held_103)) ? V.True : V.False) is var _t1153 && Truthy(_t1153) ? _t1153 : thr_111) is var _t1154 && Truthy(_t1154) ? _t1154 : mv_135) is var _t1155 && Truthy(_t1155) ? _t1155 : wantMove_134))) {
return default;
}
d_1150 = (GtN(GetC(tg_116, "tL", ref _ic1156[181]), 0D) ? GetC(tg_116, "d", ref _ic1156[179]) : GetC(tg_116, "u", ref _ic1156[180]));
tL_1151 = (GtN(GetC(tg_116, "tL", ref _ic1156[183]), 0D) ? GetC(tg_116, "tL", ref _ic1156[182]) : Add(tNow_110, ((V)(THROW_62))));
A1_1152 = Call(aimAt_97, V.Undef, d_1150, tL_1151);
thr_111 = Lit(ref _sh[117], _ln[117], tNow_110, tL_1151, ((V)(READY_64)), Call(cl_18, V.Undef, ((V)((ToNum(d_1150) * 1.5))), ((V)((-1D))), ((V)(1D))), Call(sim_96, V.Undef, GetC(A1_1152, "v", ref _ic1156[184]), GetC(A1_1152, "ph", ref _ic1156[185]), tL_1151), Arr(GetC(held_103, "x", ref _ic1156[186]), GetC(held_103, "y", ref _ic1156[187]), GetC(held_103, "z", ref _ic1156[188])));
SetC(tg_116, "ok", ((V)(0D)), ref _ic1156[189]);
SetC(tg_116, "tL", ((V)((-1D))), ref _ic1156[190]);
InvokeC(SFX_21, "whoosh", ref _mc1157[92]);
SetC(tg_116, "st", tNow_110, ref _ic1156[191]);
return default;
}, 0, "shoot", false);
launch_126 = Fn((V _self1158, int _argc1159, V _a1161, V _a1162, V _a1163, V _a1164, V[] _rest1160) => {
MC[] _mc1167 = _mc;
IC[] _ic1166 = _ic;
V b_1165 = default;
if (_self1158.IsNullish) _self1158 = GlobalV;
b_1165 = held_103;
held_103 = V.Null;
SetC(b_1165, "S", GetC(thr_111, "S", ref _ic1166[192]), ref _ic1166[193]);
SetC(b_1165, "tl", GetC(thr_111, "tL", ref _ic1166[194]), ref _ic1166[195]);
SetC(b_1165, "fired", ((V)(0D)), ref _ic1166[196]);
SetC(b_1165, "fire", ((V)(((fire_106 > 0D) ? 1D : 0D))), ref _ic1166[197]);
SetC(b_1165, "missed", ((V)(0D)), ref _ic1166[198]);
PushC(balls_102, ref _mc1167[93], b_1165);
lastThrow_112 = Lit(ref _sh[118], _ln[118], GetC(thr_111, "tL", ref _ic1166[199]), GetC(thr_111, "k", ref _ic1166[200]));
thr_111 = V.Null;
nextAt_104 = Add(tNow_110, ((V)(NEXT_63)));
return default;
}, 0, "launch", false);
basket_127 = Fn((V _self1168, int _argc1169, V b_1175, V _a1172, V _a1173, V _a1174, V[] _rest1170) => {
MC[] _mc1180 = _mc;
IC[] _ic1179 = _ic;
V sw_1176 = default;
double pts_1177 = 0;
Tup c_1178 = default;
if (_self1168.IsNullish) _self1168 = GlobalV;
if (!(Truthy(GetC(ctx_37, "playing", ref _ic1179[201])))) {
netSw_91 = 1D;
netAt_92 = tNow_110;
InvokeC(SFX_21, "swish", ref _mc1180[94]);
return default;
}
made_109++;
InvokeC(ctx_37, "timer", ref _mc1180[95], ((V)(ToStrS(((V)(made_109))))), ((V)("hoop")));
if ((++atSpot_133 >= 3D)) {
wantMove_134 = (true ? V.True : V.False);
}
sw_1176 = GetC(GetC(b_1175, "S", ref _ic1179[202]), "swish", ref _ic1179[203]);
streak_105++;
if (((streak_105 >= 3D) && !(NumTruthy(fire_106)))) {
fire_106 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1180[96]);
}
pts_1177 = ((Truthy(sw_1176) ? 3D : 2D) * (NumTruthy(fire_106) ? 2D : 1D));
c_1178 = CallT(P_58, V.Undef, hx_90, ((V)(RY_46)), ((V)(RZ_47)));
InvokeC(ctx_37, "add", ref _mc1180[97], ((V)(pts_1177)));
if (Truthy(GetC(YG_16, "pay", ref _ic1179[204]))) {
InvokeC(GetC(YG_16, "pay", ref _ic1179[205]), "hit", ref _mc1180[98], ((V)(0D)), c_1178.Get(0), ((V)((ToNum(c_1178.Get(1)) - 34D))));
}
{
V w_1181 = default;
w_1181 = (Truthy(GetC(YG_16, "combo", ref _ic1179[207])) ? InvokeC(GetC(YG_16, "combo", ref _ic1179[206]), "hit", ref _mc1180[99], c_1178.Get(0), c_1178.Get(1)) : ((V)(0D)));
if (Truthy(w_1181)) {
InvokeC(ctx_37, "toast", ref _mc1180[100], ((V)(JsStrBuf.Begin().S("Combo! +").V(w_1181).End())), ((V)((ToNum(W_39) * 0.8))), ((V)((ToNum(H_40) * 0.27))), ((V)("#ffd84a")));
if ((streak_105 != 3D)) {
InvokeC(SFX_21, "win", ref _mc1180[101]);
}
}
}
Invoke(ctx_37, "burst", c_1178.Get(0), Add(c_1178.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[119], _ln[119], ((V)(120D)), ((V)(0.9))));
netSw_91 = 1D;
netAt_92 = tNow_110;
cheerT_107 = tNow_110;
InvokeC(SFX_21, "swish", ref _mc1180[102]);
Call(GV("setTimeout", ref _ic1179[210]), V.Undef, GetC(SFX_21, "score", ref _ic1179[209]), ((V)(80D)));
return default;
}, 1, "basket", false);
missed_128 = Fn((V _self1182, int _argc1183, V _a1185, V _a1186, V _a1187, V _a1188, V[] _rest1184) => {
MC[] _mc1191 = _mc;
IC[] _ic1190 = _ic;
double h_1189 = 0;
if (_self1182.IsNullish) _self1182 = GlobalV;
missT_108 = tNow_110;
if (Truthy(GetC(YG_16, "combo", ref _ic1190[211]))) {
InvokeC(GetC(YG_16, "combo", ref _ic1190[212]), "miss", ref _mc1191[103]);
}
if (NumTruthy(streak_105)) {
streak_105 = 0D;
if (NumTruthy(fire_106)) {
fire_106 = 0D;
InvokeC(ctx_37, "toast", ref _mc1191[104], ((V)("Fire out")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffffff")));
}
}
if (!(Truthy(GetC(ctx_37, "playing", ref _ic1190[213])))) {
return default;
}
h_1189 = Max(0D, (ToNum((GetC(ctx_37, "heartsLeft", ref _ic1190[215]).IsNullish ? ((V)(3D)) : GetC(ctx_37, "heartsLeft", ref _ic1190[214]))) - 1D));
InvokeC(ctx_37, "hearts", ref _mc1191[105], ((V)(h_1189)));
if ((h_1189 <= 0D)) {
InvokeC(ctx_37, "finish", ref _mc1191[106], Lit(ref _sh[120], _ln[120], ((V)(JsStrBuf.Begin().N(made_109).S(" basket").S(((made_109 == 1D) ? "" : "s")).End())), ((V)(900D))));
}
return default;
}, 0, "missed", false);
schedule_129 = Fn((V _self1192, int _argc1193, V _a1195, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1209 = _mc;
IC[] _ic1210 = _ic;
V busyTo_1199 = default;
if (_self1192.IsNullish) _self1192 = GlobalV;
busyTo_1199 = Add(InvokeSpread(GV("Math", ref _ic1210[218]), "max", new ArrBuilder().Add(Add(Add(tNow_110, ((V)(THROW_62))), ((V)(2400D)))).Spread(InvokeC(balls_102, "map", ref _mc1209[107], Fn((V _arrowThis1207, int _argc1200, V b_1206, V _a1203, V _a1204, V _a1205, V[] _rest1201) => {
IC[] _ic1208 = _ic;
return Add(GetC(b_1206, "tl", ref _ic1208[216]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_111) ? Add(GetC(thr_111, "tL", ref _ic1210[217]), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1210[219]), 20D) && SEqN(GetC(M_79, "t1", ref _ic1210[220]), double.PositiveInfinity)) && !(Truthy(GetC(api_142, "_still", ref _ic1210[221]))))) {
SetC(M_79, "t1", busyTo_1199, ref _ic1210[222]);
Call(GV("setTimeout", ref _ic1210[227]), V.Undef, Fn((V _arrowThis1226, int _argc1220, V _a1222, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
MC[] _mc1228 = _mc;
IC[] _ic1227 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1227[225]))) {
InvokeC(ctx_37, "toast", ref _mc1228[109], ((V)("The hoop moves! Keep shooting")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_79, "t1", ref _ic1210[226])) - ToNum(tNow_110))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1210[228]), 50D) && LtN(GetC(M_79, "t1", ref _ic1210[229]), double.PositiveInfinity)) && SEqN(GetC(M_79, "t2", ref _ic1210[230]), double.PositiveInfinity))) {
SetC(M_79, "t2", ((V)(Max(ToNum(busyTo_1199), ToNum(Add(GetC(M_79, "t1", ref _ic1210[231]), ((V)(1500D))))))), ref _ic1210[232]);
}
return default;
}, 0, "schedule", false);
redraw_136 = Fn((V _self1229, int _argc1230, V lo_1236, V _a1233, V _a1234, V _a1235, V[] _rest1231) => {
IC[] _ic1237 = _ic;
if (_self1229.IsNullish) _self1229 = GlobalV;
SetC(court_81, "innerHTML", ((V)("")), ref _ic1237[233]);
Call(drawCourt_82, V.Undef, court_81, lo_1236);
return default;
}, 1, "redraw", false);
startMove_137 = Fn((V _self1238, int _argc1239, V t_1245, V _a1242, V _a1243, V _a1244, V[] _rest1240) => {
MC[] _mc1263 = _mc;
IC[] _ic1264 = _ic;
double to_1246 = 0;
V a1_1247 = default;
V d1_1248 = default;
if (_self1238.IsNullish) _self1238 = GlobalV;
to_1246 = ((spot_132 + 1D) % ToNum(GetLen(SPOTS_130)));
{ V _t1249 = GetIdx(SPOTS_130, to_1246);
{ V _t1250 = ListOf(_t1249);
{ V _t1251 = GetIdx(_t1250, 0D);
a1_1247 = _t1251; }
{ V _t1252 = GetIdx(_t1250, 1D);
d1_1248 = _t1252; }
} }
InvokeC(balls_102, "forEach", ref _mc1263[112], Fn((V _arrowThis1260, int _argc1253, V b_1259, V _a1256, V _a1257, V _a1258, V[] _rest1254) => {
MC[] _mc1262 = _mc;
IC[] _ic1261 = _ic;
InvokeC(GetC(b_1259, "g", ref _ic1261[234]), "remove", ref _mc1262[110]);
InvokeC(GetC(b_1259, "sh", ref _ic1261[235]), "remove", ref _mc1262[111]);
return default;
}, 1, "", true));
balls_102 = Arr();
mv_135 = Lit(ref _sh[121], _ln[121], t_1245, GetC(V_55, "a", ref _ic1264[236]), GetC(V_55, "d", ref _ic1264[237]), a1_1247, d1_1248, ((V)(Sign((ToNum(a1_1247) - ToNum(GetC(V_55, "a", ref _ic1264[238])))))), ((V)(H1265(ToNum(GetC(V_55, "a", ref _ic1264[239])), ToNum(a1_1247)))), ((V)(0D)));
spot_132 = to_1246;
atSpot_133 = 0D;
wantMove_134 = (false ? V.True : V.False);
SetC(tg_116, "stop", ((V)(0D)), ref _ic1264[240]);
InvokeC(GetC(court_81, "classList", ref _ic1264[241]), "add", ref _mc1263[113], ((V)("yg-cam")));
InvokeC(ctx_37, "toast", ref _mc1263[114], ((V)("New spot!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_138 = Fn((V _self1268, int _argc1269, V t_1275, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
MC[] _mc1279 = _mc;
IC[] _ic1278 = _ic;
V u_1276 = default;
V e_1277 = default;
if (_self1268.IsNullish) _self1268 = GlobalV;
if (!(Truthy(mv_135))) {
return default;
}
u_1276 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1275) - ToNum(GetC(mv_135, "t0", ref _ic1278[242]))) / ToNum(GetC(mv_135, "ms", ref _ic1278[243]))))), ((V)(0D)), ((V)(1D)));
e_1277 = Call(SM_67, V.Undef, u_1276);
Call(setView_75, V.Undef, Call(lerp_19, V.Undef, GetC(mv_135, "a0", ref _ic1278[244]), GetC(mv_135, "a1", ref _ic1278[245]), e_1277), Call(lerp_19, V.Undef, GetC(mv_135, "d0", ref _ic1278[246]), GetC(mv_135, "d1", ref _ic1278[247]), e_1277));
lastHx_93 = V.Null;
if (GeN(u_1276, 1D)) {
mv_135 = V.Null;
InvokeC(GetC(court_81, "classList", ref _ic1278[248]), "remove", ref _mc1279[115], ((V)("yg-cam")));
Call(redraw_136, V.Undef, (false ? V.True : V.False));
} else {
Call(redraw_136, V.Undef, (!(!(Truthy(GetC(YG_16, "camLite", ref _ic1278[249])))) ? V.True : V.False));
}
return default;
}, 1, "stepMove", false);
goSpot_139 = Fn((V _self1280, int _argc1281, V i_1287, V _a1284, V _a1285, V _a1286, V[] _rest1282) => {
MC[] _mc1291 = _mc;
IC[] _ic1290 = _ic;
V a_1288 = default;
V d_1289 = default;
if (_self1280.IsNullish) _self1280 = GlobalV;
if (Truthy(mv_135)) {
mv_135 = V.Null;
InvokeC(GetC(court_81, "classList", ref _ic1290[250]), "remove", ref _mc1291[116], ((V)("yg-cam")));
}
spot_132 = (ToNum(i_1287) % ToNum(GetLen(SPOTS_130)));
atSpot_133 = 0D;
wantMove_134 = (false ? V.True : V.False);
{ V _t1292 = GetIdx(SPOTS_130, spot_132);
{ V _t1293 = ListOf(_t1292);
{ V _t1294 = GetIdx(_t1293, 0D);
a_1288 = _t1294; }
{ V _t1295 = GetIdx(_t1293, 1D);
d_1289 = _t1295; }
} }
if (Truthy((((SEq(a_1288, GetC(V_55, "a", ref _ic1290[251])) && SEq(d_1289, GetC(V_55, "d", ref _ic1290[252]))) ? V.True : V.False) is var _t1296 && !Truthy(_t1296) ? _t1296 : GetC(court_81, "firstChild", ref _ic1290[253])))) {
return default;
}
Call(setView_75, V.Undef, a_1288, d_1289);
lastHx_93 = V.Null;
Call(redraw_136, V.Undef, (false ? V.True : V.False));
return default;
}, 1, "goSpot", false);
poseMe_140 = Fn((V _self1297, int _argc1298, V t_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
MC[] _mc1326 = _mc;
IC[] _ic1312 = _ic;
V E_1305 = default;
double tc_1306 = 0;
double tm_1307 = 0;
double yw_1308 = 0;
if (_self1297.IsNullish) _self1297 = GlobalV;
E_1305 = Lit(ref _sh[122], _ln[122], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_111)) {
V u_1309 = default;
V k_1310 = default;
V w_1311 = default;
u_1309 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1304) - ToNum(GetC(thr_111, "t0", ref _ic1312[254]))) / Max(1D, (ToNum(GetC(thr_111, "tL", ref _ic1312[255])) - ToNum(GetC(thr_111, "t0", ref _ic1312[256]))))))), ((V)(0D)), ((V)(1D)));
k_1310 = GetC(thr_111, "k", ref _ic1312[257]);
w_1311 = Lit(ref _sh[123], _ln[123], ((V)((128D - (34D * ToNum(k_1310))))), ((V)((128D - (34D * ToNum(k_1310))))), ((V)(((-1.6) * ToNum(k_1310)))), ((V)((0.12 * ToNum(k_1310)))));
E_1305 = Lit(ref _sh[124], _ln[124], Call(lerp_19, V.Undef, GetC(w_1311, "armL", ref _ic1312[258]), ((V)(172D)), ((V)(H1313(ToNum(u_1309))))), Call(lerp_19, V.Undef, GetC(w_1311, "armR", ref _ic1312[259]), ((V)(172D)), ((V)(H1313(ToNum(u_1309))))), Call(lerp_19, V.Undef, GetC(w_1311, "lift", ref _ic1312[260]), ((V)(7D)), ((V)(H1313(ToNum(u_1309))))), Call(lerp_19, V.Undef, GetC(w_1311, "sq", ref _ic1312[261]), ((V)((-0.1))), ((V)(H1313(ToNum(u_1309))))), ((V)(((ToNum(GetC(thr_111, "a", ref _ic1312[262])) * 6D) * (1D - ToNum(u_1309))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_112 is var _t1315 && !Truthy(_t1315) ? _t1315 : (((ToNum(t_1304) - ToNum(GetC(lastThrow_112, "tL", ref _ic1312[263]))) < 900D) ? V.True : V.False)))) {
double tt_1316 = 0;
double up_1317 = 0;
tt_1316 = (ToNum(t_1304) - ToNum(GetC(lastThrow_112, "tL", ref _ic1312[264])));
up_1317 = ((tt_1316 < 360D) ? 1D : (1D - ToNum(Call(SM_67, V.Undef, ((V)(((tt_1316 - 360D) / 360D)))))));
SetC(E_1305, "armL", SetC(E_1305, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1317))), ref _ic1312[265]), ref _ic1312[266]);
SetC(E_1305, "lift", ((V)(((tt_1316 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1316 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_67, V.Undef, ((V)((tt_1316 / 380D))))))) : 0D))), ref _ic1312[267]);
SetC(E_1305, "sq", ((V)(((tt_1316 < 380D) ? ((-0.1) * (1D - (tt_1316 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1316 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic1312[268]);
}
}
if (Truthy((held_103 is var _t1318 && !Truthy(_t1318) ? _t1318 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
double k_1319 = 0;
V kk_1320 = default;
V born_1321 = default;
k_1319 = (Truthy(mv_135) ? 0D : READY_64);
kk_1320 = SetC(held_103, "kk", Call(lerp_19, V.Undef, (GetC(held_103, "kk", ref _ic1312[269]) is var _t1322 && Truthy(_t1322) ? _t1322 : ((V)(0D))), ((V)(k_1319)), ((V)(0.2))), ref _ic1312[270]);
born_1321 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1304) - ToNum(GetC(held_103, "born", ref _ic1312[271]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_1305, "armL", Call(lerp_19, V.Undef, GetC(E_1305, "armL", ref _ic1312[272]), ((V)((128D - (34D * ToNum(kk_1320))))), born_1321), ref _ic1312[273]);
SetC(E_1305, "armR", Call(lerp_19, V.Undef, GetC(E_1305, "armR", ref _ic1312[274]), ((V)((128D - (34D * ToNum(kk_1320))))), born_1321), ref _ic1312[275]);
OpSetC(E_1305, "sq", 0, ((V)((0.12 * ToNum(kk_1320)))), ref _ic1312[276]);
OpSetC(E_1305, "lift", 0, ((V)(((-1.6) * ToNum(kk_1320)))), ref _ic1312[277]);
OpSetC(E_1305, "tilt", 0, ((V)(((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(tg_116, "u", ref _ic1312[278])) * 1.5))), ((V)((-1D))), ((V)(1D)))) * 3D) * ToNum(born_1321)))), ref _ic1312[279]);
}
tc_1306 = (ToNum(t_1304) - ToNum(cheerT_107));
if ((tc_1306 < 700D)) {
double u_1323 = 0;
double s_1324 = 0;
u_1323 = (tc_1306 / 700D);
s_1324 = FdLibm.Sin((u_1323 * System.Math.PI));
OpSetC(E_1305, "lift", 0, ((V)((s_1324 * 9D))), ref _ic1312[280]);
SetC(E_1305, "armL", Call(lerp_19, V.Undef, GetC(E_1305, "armL", ref _ic1312[281]), ((V)((150D + (20D * FdLibm.Sin((tc_1306 / 60D)))))), ((V)(s_1324))), ref _ic1312[282]);
SetC(E_1305, "armR", Call(lerp_19, V.Undef, GetC(E_1305, "armR", ref _ic1312[283]), ((V)((150D - (20D * FdLibm.Sin((tc_1306 / 60D)))))), ((V)(s_1324))), ref _ic1312[284]);
SetC(E_1305, "smile", ((V)(s_1324)), ref _ic1312[285]);
}
tm_1307 = (ToNum(t_1304) - ToNum(missT_108));
if (((tm_1307 < 600D) && (tc_1306 > 700D))) {
double s_1325 = 0;
s_1325 = FdLibm.Sin(((tm_1307 / 600D) * System.Math.PI));
OpSetC(E_1305, "sq", 0, ((V)((0.05 * s_1325))), ref _ic1312[286]);
OpSetC(E_1305, "armL", 1, ((V)((14D * s_1325))), ref _ic1312[287]);
OpSetC(E_1305, "armR", 1, ((V)((14D * s_1325))), ref _ic1312[288]);
}
InvokeC(me_99, "pose", ref _mc1326[117], E_1305);
yw_1308 = (((180D - ((ToNum(Add(PH0_73, GetC(V_55, "a", ref _ic1312[289]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1304) / 900D)) * 4D)) + (ToNum(GetC(E_1305, "tilt", ref _ic1312[290])) * 0.6));
if (Truthy(mv_135)) {
V u_1327 = default;
double w_1328 = 0;
u_1327 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1304) - ToNum(GetC(mv_135, "t0", ref _ic1312[291]))) / ToNum(GetC(mv_135, "ms", ref _ic1312[292]))))), ((V)(0D)), ((V)(1D)));
w_1328 = FdLibm.Sin((System.Math.PI * ToNum(u_1327)));
yw_1308 = (yw_1308 - ((ToNum(GetC(mv_135, "dir", ref _ic1312[293])) * 72D) * w_1328));
InvokeC(me_99, "walk", ref _mc1326[118], ((V)((ToNum(t_1304) - ToNum((GetC(mv_135, "lt", ref _ic1312[294]) is var _t1329 && Truthy(_t1329) ? _t1329 : t_1304))))), ((V)((0.4 + (0.6 * w_1328)))), ((V)(0D)));
SetC(mv_135, "lt", t_1304, ref _ic1312[295]);
}
InvokeC(me_99, "yaw", ref _mc1326[119], ((V)(yw_1308)));
return default;
}, 1, "poseMe", false);
pawsAt_141 = FnTup((V _self1330, int _argc1331, V _a1333, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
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
I_1337 = GetC(me_99, "I", ref _ic1346[296]);
L_1338 = ((I_1337 is var _t1347 && !Truthy(_t1347) ? _t1347 : GetC(I_1337, "W", ref _ic1346[297])) is var _t1348 && !Truthy(_t1348) ? _t1348 : GetC(GetC(I_1337, "W", ref _ic1346[298]), "pawL", ref _ic1346[299]));
R_1339 = ((I_1337 is var _t1349 && !Truthy(_t1349) ? _t1349 : GetC(I_1337, "W", ref _ic1346[300])) is var _t1350 && !Truthy(_t1350) ? _t1350 : GetC(GetC(I_1337, "W", ref _ic1346[301]), "pawR", ref _ic1346[302]));
if (((!(Truthy(L_1338)) || !(Truthy(R_1339))) || !(IsFiniteV(Add(Add(Add(GetI(L_1338, 0), GetI(L_1338, 1)), GetI(R_1339, 0)), GetI(R_1339, 1)))))) {
return Tup.Of(V.Null);
}
sz_1340 = GetC(me_99, "size", ref _ic1346[303]);
sx_1341 = ((ToNum(GetC(me_99, "x", ref _ic1346[304])) - (ToNum(sz_1340) / 2D)) + ((ToNum(Add(GetI(L_1338, 0), GetI(R_1339, 0))) / 200D) * ToNum(sz_1340)));
sy_1342 = ((ToNum(GetC(me_99, "y", ref _ic1346[305])) - (ToNum(sz_1340) * 0.93)) + ((ToNum(Add(GetI(L_1338, 1), GetI(R_1339, 1))) / 200D) * ToNum(sz_1340)));
zc_1343 = CallT(toC_56, V.Undef, GetI(HOLD_70, 0), GetI(HOLD_70, 2)).Get(1);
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
P0_41 = InvokeC(YG_16, "cam", ref _mc1355[120], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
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
return new Tup(((V)(((ToNum(x_1362) * ToNum(GetC(V_55, "c", ref _ic1366[306]))) + (dz_1365 * ToNum(GetC(V_55, "s", ref _ic1366[307])))))), ((V)((((ToNum(Add(((V)(RZ_47)), GetC(V_55, "d", ref _ic1366[308]))) - D0_54) - (ToNum(x_1362) * ToNum(GetC(V_55, "s", ref _ic1366[309])))) + (dz_1365 * ToNum(GetC(V_55, "c", ref _ic1366[310])))))));
return default;
}, 2, "", true);
fromC_57 = FnTup((V _arrowThis1375, int _argc1367, V x_1373, V z_1374, V _a1371, V _a1372, V[] _rest1368) => {
IC[] _ic1377 = _ic;
double zr_1376 = 0;
zr_1376 = (((ToNum(z_1374) - RZ_47) - ToNum(GetC(V_55, "d", ref _ic1377[311]))) + D0_54);
return new Tup(((V)(((ToNum(x_1373) * ToNum(GetC(V_55, "c", ref _ic1377[312]))) - (zr_1376 * ToNum(GetC(V_55, "s", ref _ic1377[313])))))), ((V)(((RZ_47 + (ToNum(x_1373) * ToNum(GetC(V_55, "s", ref _ic1377[314])))) + (zr_1376 * ToNum(GetC(V_55, "c", ref _ic1377[315])))))));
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
NEXT_63 = 380D;
READY_64 = 0D;
DT_65 = (1D / 240D);
LIFE_66 = 3.2;
SM_67 = GetC(YG_16, "SM", ref _ic1389[316]);
eo_68 = Fn((V _arrowThis1396, int _argc1390, V u_1314, V _a1393, V _a1394, V _a1395, V[] _rest1391) => {
return ((V)((1D - ((1D - ToNum(u_1314)) * (1D - ToNum(u_1314))))));
}, 1, "", true);
ei_69 = Fn((V _arrowThis1404, int _argc1397, V u_1403, V _a1400, V _a1401, V _a1402, V[] _rest1398) => {
return ((V)((ToNum(u_1403) * ToNum(u_1403))));
}, 1, "", true);
HOLD_70 = V.Undef;
REL_71 = V.Undef;
L0_72 = V.Undef;
PH0_73 = V.Undef;
vMid_74 = V.Undef;
Call(setView_75, V.Undef, ((V)(0D)), ((V)(D0_54)));
AMP_76 = 0.75;
W1_77 = 0.9;
W2_78 = 1.35;
M_79 = Lit(ref _sh[126], _ln[126], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_80 = Fn((V _arrowThis1412, int _argc1405, V t_1411, V _a1408, V _a1409, V _a1410, V[] _rest1406) => {
IC[] _ic1415 = _ic;
double a_1413 = 0;
double ph_1414 = 0;
if (Truthy((GetC(api_142, "_still", ref _ic1415[317]) is var _t1416 && Truthy(_t1416) ? _t1416 : (Le(t_1411, GetC(M_79, "t1", ref _ic1415[318])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1413 = (AMP_76 * Min(1D, ((ToNum(t_1411) - ToNum(GetC(M_79, "t1", ref _ic1415[319]))) / 1500D)));
ph_1414 = (Le(t_1411, GetC(M_79, "t2", ref _ic1415[324])) ? (((ToNum(t_1411) - ToNum(GetC(M_79, "t1", ref _ic1415[320]))) / 1000D) * W1_77) : ((((ToNum(GetC(M_79, "t2", ref _ic1415[321])) - ToNum(GetC(M_79, "t1", ref _ic1415[322]))) / 1000D) * W1_77) + (((ToNum(t_1411) - ToNum(GetC(M_79, "t2", ref _ic1415[323]))) / 1000D) * W2_78)));
return ((V)((FdLibm.Sin(ph_1414) * a_1413)));
return default;
}, 1, "", true);
court_81 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[127], _ln[127], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1389[325]), "insertBefore", ref _mc1355[121], court_81, bg_38);
Call(drawCourt_82, V.Undef, court_81);
shG_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
hoopG_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
backG_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_84);
tgL_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_84);
slotB_87 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_84);
frontG_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_84);
slotH_89 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
{
V d_1417 = default;
d_1417 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_1417, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a8781e\"/><stop offset=\"0.45\" stop-color=\"#f6d677\"/><stop offset=\"1\" stop-color=\"#a8781e\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1389[326]);
}
hx_90 = ((V)(0D));
netSw_91 = 0D;
netAt_92 = ((V)((-9D)));
lastHx_93 = V.Null;
posAt_98 = FnTup((V _arrowThis1426, int _argc1418, V S1_1424, V t_1425, V _a1422, V _a1423, V[] _rest1419) => {
IC[] _ic1432 = _ic;
V f_1427 = default;
double i_1428 = 0;
double u_1429 = 0;
V A_1430 = default;
V B_1431 = default;
f_1427 = Call(cl_18, V.Undef, ((V)((ToNum(t_1425) / DT_65))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_1424, "pos", ref _ic1432[327]))) - 1.001))));
i_1428 = System.Math.Floor(ToNum(f_1427));
u_1429 = (ToNum(f_1427) - i_1428);
A_1430 = GetIdx(GetC(S1_1424, "pos", ref _ic1432[328]), i_1428);
B_1431 = GetIdx(GetC(S1_1424, "pos", ref _ic1432[329]), (i_1428 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_1430, 0), GetI(B_1431, 0), ((V)(u_1429))), Call(lerp_19, V.Undef, GetI(A_1430, 1), GetI(B_1431, 1), ((V)(u_1429))), Call(lerp_19, V.Undef, GetI(A_1430, 2), GetI(B_1431, 2), ((V)(u_1429))));
return default;
}, 2, "", true);
me_99 = InvokeC(ctx_37, "creature", ref _mc1355[122], GetC(ctx_37, "playerKey", ref _ic1389[330]), Lit(ref _sh[128], _ln[128], ((V)(180D))));
f0_100 = CallT(P_58, V.Undef, ((V)(PX_60)), ((V)(0D)), ((V)((0.25 + FZ_59))));
InvokeC(me_99, "set", ref _mc1355[123], f0_100.Get(0), f0_100.Get(1), ((V)((1.12 * ToNum(f0_100.Get(2))))));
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
thr_111 = V.Null;
lastThrow_112 = V.Null;
clangAt_113 = ((V)(0D));
tg_116 = Lit(ref _sh[129], _ln[129], ((V)((-0.6))), ((V)(1D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), ((V)((-9999D))));
TA_117 = 0.6;
TV_118 = Fn((V _arrowThis1439, int _argc1433, V _a1435, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
IC[] _ic1440 = _ic;
return ((V)((GeN(GetC(ctx_37, "score", ref _ic1440[332]), 50D) ? 0.8 : (LtN(GetC(M_79, "t1", ref _ic1440[331]), double.PositiveInfinity) ? 0.7 : 0.6))));
}, 0, "", true);
tgG_121 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[130], _ln[130], ((V)("hidden"))), tgL_86);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[131], _ln[131], ((V)(1.3)), ((V)(0.7)), ((V)(0.13)), ((V)("#3d1268")), ((V)(0.18))), tgG_121);
tRed_122 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgG_121);
tGreen_123 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[132], _ln[132], ((V)("hidden"))), tgG_121);
InvokeC(Arr(Arr(tRed_122, ((V)("#e8332e"))), Arr(tGreen_123, ((V)("#2fbf5c")))), "forEach", ref _mc1355[125], Fn((V _arrowThis1452, int _argc1441, V _a1443, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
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
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_1451), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_1451)), "forEach", ref _mc1465[124], Fn((V _arrowThis1464, int _argc1453, V _a1455, V _a1456, V _a1457, V _a1458, V[] _rest1454) => {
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
SPOTS_130 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_54))), Arr(((V)(32D)), ((V)(D0_54))), Arr(((V)(52D)), ((V)((D0_54 - 0.1)))), Arr(((V)(0D)), ((V)((D0_54 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_54 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_54)))), "map", ref _mc1355[126], FnTup((V _arrowThis1477, int _argc1466, V _a1468, V _a1469, V _a1470, V _a1471, V[] _rest1467) => {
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
moveMs_131 = Fn((V _arrowThis1484, int _argc1478, V a0_1267, V a1_1266, V _a1482, V _a1483, V[] _rest1479) => {
return ((V)(Round((700D + (((14D * System.Math.Abs((ToNum(a1_1266) - ToNum(a0_1267)))) * 180D) / System.Math.PI)))));
}, 2, "", true);
spot_132 = 0D;
atSpot_133 = 0D;
wantMove_134 = (false ? V.True : V.False);
mv_135 = V.Null;
api_142 = NewObj(19).Put("start", Fn((V _self1485, int _argc1486, V _a1488, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
MC[] _mc1492 = _mc;
IC[] _ic1493 = _ic;
if (_self1485.IsNullish) _self1485 = GlobalV;
InvokeC(ctx_37, "hearts", ref _mc1492[127], ((V)(3D)));
InvokeC(ctx_37, "timer", ref _mc1492[128], ((V)("0")), ((V)("hoop")));
if (Truthy(GetC(YG_16, "combo", ref _ic1493[333]))) {
InvokeC(GetC(YG_16, "combo", ref _ic1493[334]), "start", ref _mc1492[129], ctx_37, Arr(Arr(((V)(3D)), ((V)(2D))), Arr(((V)(6D)), ((V)(4D))), Arr(((V)(10D)), ((V)(8D)))));
}
if (Truthy(GetC(YG_16, "pay", ref _ic1493[335]))) {
InvokeC(GetC(YG_16, "pay", ref _ic1493[336]), "start", ref _mc1492[130], ctx_37, Arr(Arr(((V)("basket")), ((V)("baskets")), ((V)(2D)))));
}
Call(goSpot_139, V.Undef, ((V)(0D)));
if (!(Truthy(held_103))) {
held_103 = Call(mkBall_114, V.Undef);
}
InvokeC(balls_102, "forEach", ref _mc1492[133], Fn((V _arrowThis1501, int _argc1494, V b_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
MC[] _mc1503 = _mc;
IC[] _ic1502 = _ic;
InvokeC(GetC(b_1500, "g", ref _ic1502[337]), "remove", ref _mc1503[131]);
InvokeC(GetC(b_1500, "sh", ref _ic1502[338]), "remove", ref _mc1503[132]);
return default;
}, 1, "", true));
balls_102 = Arr();
streak_105 = 0D;
fire_106 = 0D;
made_109 = 0D;
SetC(M_79, "t1", SetC(M_79, "t2", ((V)(double.PositiveInfinity)), ref _ic1493[339]), ref _ic1493[340]);
hx_90 = ((V)(0D));
lastHx_93 = V.Null;
thr_111 = V.Null;
SetC(tg_116, "u", ((V)((-0.6))), ref _ic1493[341]);
SetC(tg_116, "dir", ((V)(1D)), ref _ic1493[342]);
SetC(tg_116, "lt", ((V)((-1D))), ref _ic1493[343]);
SetC(tg_116, "ok", ((V)(0D)), ref _ic1493[344]);
SetC(tg_116, "tL", ((V)((-1D))), ref _ic1493[345]);
SetC(tg_116, "stop", ((V)(0D)), ref _ic1493[346]);
SetC(tg_116, "st", ((V)((-9999D))), ref _ic1493[347]);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1504, int _argc1505, V _a1507, V _a1508, V _a1509, V _a1510, V[] _rest1506) => {
IC[] _ic1511 = _ic;
if (_self1504.IsNullish) _self1504 = GlobalV;
if (Truthy((mv_135 is var _t1512 && Truthy(_t1512) ? _t1512 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1511[348]))) ? V.True : V.False)))) {
return default;
}
Call(shoot_125, V.Undef);
return default;
}, 0, "down", false)).Put("key", Fn((V _self1513, int _argc1514, V k_1520, V dn_1521, V _a1518, V _a1519, V[] _rest1515) => {
IC[] _ic1523 = _ic;
if (_self1513.IsNullish) _self1513 = GlobalV;
if (Truthy((dn_1521 is var _t1522 && !Truthy(_t1522) ? _t1522 : ((SEqS(k_1520, " ") || SEqS(k_1520, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy(GetC(ctx_37, "playing", ref _ic1523[349]))) {
Call(shoot_125, V.Undef);
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_shoot", Fn((V _arrowThis1530, int _argc1524, V _a1526, V _a1527, V _a1528, V _a1529, V[] _rest1525) => {
return Call(shoot_125, V.Undef);
}, 0, "_shoot", true)).Put("_tg", Fn((V _arrowThis1537, int _argc1531, V _a1533, V _a1534, V _a1535, V _a1536, V[] _rest1532) => {
IC[] _ic1538 = _ic;
return Lit(ref _sh[135], _ln[135], Add(hx_90, GetC(tg_116, "u", ref _ic1538[350])), GetC(tg_116, "u", ref _ic1538[351]), GetC(tg_116, "ok", ref _ic1538[352]), GetC(tg_116, "dir", ref _ic1538[353]));
}, 0, "_tg", true)).Put("_tgAt", Fn((V _arrowThis1546, int _argc1539, V u_1545, V _a1542, V _a1543, V _a1544, V[] _rest1540) => {
IC[] _ic1547 = _ic;
SetC(tg_116, "u", u_1545, ref _ic1547[354]);
return default;
}, 1, "_tgAt", true)).Put("_sim", Fn((V _arrowThis1555, int _argc1548, V d_1554, V _a1551, V _a1552, V _a1553, V[] _rest1549) => {
IC[] _ic1559 = _ic;
V tL_1556 = default;
V A1_1557 = default;
V S1_1558 = default;
tL_1556 = Add(tNow_110, ((V)(THROW_62)));
A1_1557 = Call(aimAt_97, V.Undef, d_1554, tL_1556);
S1_1558 = Call(sim_96, V.Undef, GetC(A1_1557, "v", ref _ic1559[355]), GetC(A1_1557, "ph", ref _ic1559[356]), tL_1556);
return Lit(ref _sh[136], _ln[136], GetC(S1_1558, "scored", ref _ic1559[357]), GetC(S1_1558, "swish", ref _ic1559[358]));
return default;
}, 1, "_sim", true)).Put("_balls", Fn((V _arrowThis1566, int _argc1560, V _a1562, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
MC[] _mc1576 = _mc;
return InvokeC(balls_102, "map", ref _mc1576[134], FnTup((V _arrowThis1574, int _argc1567, V b_1573, V _a1570, V _a1571, V _a1572, V[] _rest1568) => {
IC[] _ic1575 = _ic;
return new Tup(GetC(GetC(b_1573, "S", ref _ic1575[359]), "scored", ref _ic1575[360]), GetC(b_1573, "fired", ref _ic1575[361]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_79).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1583, int _argc1577, V _a1579, V _a1580, V _a1581, V _a1582, V[] _rest1578) => {
return ((((!(!(Truthy(held_103))) && !(Truthy(thr_111))) && !(Truthy(mv_135))) && !(Truthy(wantMove_134))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1584, int _argc1585, V _a1587, V _a1588, V _a1589, V _a1590, V[] _rest1586) => {
MC[] _mc1591 = _mc;
if (_self1584.IsNullish) _self1584 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc1591[135], Lit(ref _sh[137], _ln[137], ((V)(JsStrBuf.Begin().N(made_109).S(" basket").S(((made_109 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1592, int _argc1593, V st_1599, V _a1596, V _a1597, V _a1598, V[] _rest1594) => {
if (_self1592.IsNullish) _self1592 = GlobalV;
if (GeN(st_1599, 2D)) {
cheerT_107 = tNow_110;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1600, int _argc1601, V _a1603, V _a1604, V _a1605, V _a1606, V[] _rest1602) => {
MC[] _mc1607 = _mc;
if (_self1600.IsNullish) _self1600 = GlobalV;
InvokeC(court_81, "remove", ref _mc1607[136]);
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1614, int _argc1608, V _a1610, V _a1611, V _a1612, V _a1613, V[] _rest1609) => {
IC[] _ic1615 = _ic;
return Lit(ref _sh[138], _ln[138], ((V)(spot_132)), ((V)(atSpot_133)), GetC(V_55, "a", ref _ic1615[362]), GetC(V_55, "d", ref _ic1615[363]), (!(!(Truthy(mv_135))) ? V.True : V.False), (Truthy(mv_135) ? GetC(mv_135, "ms", ref _ic1615[364]) : ((V)(0D))));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1623, int _argc1616, V i_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
return Call(goSpot_139, V.Undef, i_1622);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1630, int _argc1624, V _a1626, V _a1627, V _a1628, V _a1629, V[] _rest1625) => {
if (!(Truthy(mv_135))) {
Call(startMove_137, V.Undef, tNow_110);
Call(stepMove_138, V.Undef, tNow_110);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1637, int _argc1631, V _a1633, V _a1634, V _a1635, V _a1636, V[] _rest1632) => {
return tNow_110;
}, 0, "_now", true)).Put("update", Fn((V _self1638, int _argc1639, V dt_1645, V t_1646, V _a1643, V _a1644, V[] _rest1640) => {
MC[] _mc1660 = _mc;
IC[] _ic1649 = _ic;
if (_self1638.IsNullish) _self1638 = GlobalV;
tNow_110 = t_1646;
hx_90 = Call(hxAt_80, V.Undef, t_1646);
Call(schedule_129, V.Undef);
if (Truthy(((((wantMove_134 is var _t1647 && !Truthy(_t1647) ? _t1647 : (!(Truthy(mv_135)) ? V.True : V.False)) is var _t1648 && !Truthy(_t1648) ? _t1648 : (!(Truthy(thr_111)) ? V.True : V.False)) is var _t1650 && !Truthy(_t1650) ? _t1650 : GetC(ctx_37, "playing", ref _ic1649[365])) is var _t1661 && !Truthy(_t1661) ? _t1661 : InvokeC(balls_102, "every", ref _mc1660[137], Fn((V _arrowThis1658, int _argc1651, V b_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
IC[] _ic1659 = _ic;
return (Truthy(GetC(GetC(b_1657, "S", ref _ic1659[370]), "scored", ref _ic1659[371])) ? (Gt(((V)(((ToNum(t_1646) - ToNum(GetC(b_1657, "tl", ref _ic1659[366]))) / 1000D))), Add(GetC(GetC(b_1657, "S", ref _ic1659[367]), "tScore", ref _ic1659[368]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1657, "missed", ref _ic1659[369]));
}, 1, "", true))))) {
Call(startMove_137, V.Undef, t_1646);
}
Call(stepMove_138, V.Undef, t_1646);
if (Truthy(((((!(Truthy(held_103)) && !(Truthy(thr_111))) && Gt(t_1646, nextAt_104)) ? V.True : V.False) is var _t1662 && !Truthy(_t1662) ? _t1662 : GetC(ctx_37, "playing", ref _ic1649[372])))) {
held_103 = Call(mkBall_114, V.Undef);
SetC(held_103, "pop", ((V)(0D)), ref _ic1649[373]);
}
if (Truthy((held_103 is var _t1663 && !Truthy(_t1663) ? _t1663 : (!GetC(held_103, "pop", ref _ic1649[374]).IsNullish ? V.True : V.False)))) {
SetC(held_103, "pop", ((V)(Min(1D, ((ToNum(t_1646) - ToNum(GetC(held_103, "born", ref _ic1649[375]))) / 220D)))), ref _ic1649[376]);
if (GeN(GetC(held_103, "pop", ref _ic1649[377]), 1D)) {
SetC(held_103, "pop", V.Null, ref _ic1649[378]);
}
}
if (Truthy((thr_111 is var _t1664 && !Truthy(_t1664) ? _t1664 : (Ge(t_1646, GetC(thr_111, "tL", ref _ic1649[379])) ? V.True : V.False)))) {
Call(launch_126, V.Undef);
}
if (Truthy(held_103)) {
if (Truthy(thr_111)) {
V u_1665 = default;
double e_1666 = 0;
u_1665 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1646) - ToNum(GetC(thr_111, "t0", ref _ic1649[380]))) / Max(1D, (ToNum(GetC(thr_111, "tL", ref _ic1649[381])) - ToNum(GetC(thr_111, "t0", ref _ic1649[382]))))))), ((V)(0D)), ((V)(1D)));
e_1666 = H1667(ToNum(u_1665));
SetC(held_103, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1649[383]), 0), GetI(REL_71, 0), ((V)(e_1666))), ref _ic1649[384]);
SetC(held_103, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1649[385]), 1), GetI(REL_71, 1), ((V)(e_1666))), ref _ic1649[386]);
SetC(held_103, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1649[387]), 2), GetI(REL_71, 2), ((V)(e_1666))), ref _ic1649[388]);
} else {
V kk_1668 = default;
V pw_1669 = default;
kk_1668 = (GetC(held_103, "kk", ref _ic1649[389]) is var _t1670 && Truthy(_t1670) ? _t1670 : ((V)(0D)));
pw_1669 = Call(pawsAt_141, V.Undef);
if (Truthy(pw_1669)) {
SetC(held_103, "x", GetI(pw_1669, 0), ref _ic1649[390]);
SetC(held_103, "y", GetI(pw_1669, 1), ref _ic1649[391]);
SetC(held_103, "z", GetI(pw_1669, 2), ref _ic1649[392]);
} else {
SetC(held_103, "x", GetI(HOLD_70, 0), ref _ic1649[393]);
SetC(held_103, "y", ((V)(((ToNum(GetI(HOLD_70, 1)) - (0.22 * ToNum(kk_1668))) + ((FdLibm.Sin((ToNum(t_1646) / 400D)) * 0.012) * (1D - ToNum(kk_1668)))))), ref _ic1649[394]);
SetC(held_103, "z", ((V)((ToNum(GetI(HOLD_70, 2)) - (0.05 * ToNum(kk_1668))))), ref _ic1649[395]);
}
SetC(held_103, "fire", ((V)(((fire_106 > 0D) ? 1D : 0D))), ref _ic1649[396]);
}
}
{
foreach (V _k1671 in new JsIter(balls_102)) {
V b_1672 = default;
b_1672 = _k1671;
double tt_1673 = 0;
Tup p_1674 = default;
V behind_1675 = default;
V lay_1676 = default;
tt_1673 = ((ToNum(t_1646) - ToNum(GetC(b_1672, "tl", ref _ic1649[397]))) / 1000D);
p_1674 = CallT(posAt_98, V.Undef, GetC(b_1672, "S", ref _ic1649[398]), ((V)(tt_1673)));
SetC(b_1672, "x", p_1674.Get(0), ref _ic1649[399]);
SetC(b_1672, "y", p_1674.Get(1), ref _ic1649[400]);
SetC(b_1672, "z", p_1674.Get(2), ref _ic1649[401]);
SetC(b_1672, "spin", ((V)((tt_1673 * 9D))), ref _ic1649[402]);
while ((Lt(GetC(b_1672, "fired", ref _ic1649[403]), GetLen(GetC(GetC(b_1672, "S", ref _ic1649[404]), "ev", ref _ic1649[405]))) && LeN(GetI(GetK(GetC(GetC(b_1672, "S", ref _ic1649[406]), "ev", ref _ic1649[407]), GetC(b_1672, "fired", ref _ic1649[408])), 0), tt_1673))) {
V e_1677 = default;
e_1677 = GetI(GetIdx(GetC(GetC(b_1672, "S", ref _ic1649[409]), "ev", ref _ic1649[410]), IncM(b_1672, "fired", 1D, false)), 1);
if (SEqS(e_1677, "rim")) {
if (((ToNum(t_1646) - ToNum(clangAt_113)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1660[138]);
clangAt_113 = t_1646;
}
} else {
if ((SEqS(e_1677, "board") || SEqS(e_1677, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1660[139]);
} else {
if (SEqS(e_1677, "basket")) {
Call(basket_127, V.Undef, b_1672);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1672, "S", ref _ic1649[411]), "scored", ref _ic1649[412]))) && !(Truthy(GetC(b_1672, "missed", ref _ic1649[413])))) && ((tt_1673 >= 2.2) || (GeN(GetC(GetC(b_1672, "S", ref _ic1649[414]), "tGround", ref _ic1649[415]), 0D) && Ge(((V)(tt_1673)), GetC(GetC(b_1672, "S", ref _ic1649[416]), "tGround", ref _ic1649[417])))))) {
SetC(b_1672, "missed", ((V)(1D)), ref _ic1649[418]);
Call(missed_128, V.Undef);
}
behind_1675 = ((GtN(CallT(toC_56, V.Undef, GetC(b_1672, "x", ref _ic1649[419]), GetC(b_1672, "z", ref _ic1649[420])).Get(1), (ToNum(CallT(toC_56, V.Undef, ((V)(0D)), ((V)(RZ_47))).Get(1)) - 0.3)) && LtN(GetC(b_1672, "y", ref _ic1649[421]), (RY_46 + 0.9))) ? V.True : V.False);
lay_1676 = (Truthy(behind_1675) ? slotB_87 : slotH_89);
if (!SEq(GetC(GetC(b_1672, "g", ref _ic1649[422]), "parentNode", ref _ic1649[423]), lay_1676)) {
InvokeC(lay_1676, "appendChild", ref _mc1660[140], GetC(b_1672, "g", ref _ic1649[424]));
}
if (Truthy(((GetC(b_1672, "fire", ref _ic1649[425]) is var _t1678 && !Truthy(_t1678) ? _t1678 : (LtN(InvokeC(GV("Math", ref _ic1649[426]), "random", ref _mc1660[141]), 0.5) ? V.True : V.False)) is var _t1679 && !Truthy(_t1679) ? _t1679 : ((tt_1673 < 1.2) ? V.True : V.False)))) {
Tup s_1680 = default;
s_1680 = CallT(P_58, V.Undef, GetC(b_1672, "x", ref _ic1649[427]), GetC(b_1672, "y", ref _ic1649[428]), GetC(b_1672, "z", ref _ic1649[429]));
Invoke(ctx_37, "burst", s_1680.Get(0), s_1680.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[139], _ln[139], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_102 = InvokeC(balls_102, "filter", ref _mc1660[144], Fn((V _arrowThis1688, int _argc1681, V b_1687, V _a1684, V _a1685, V _a1686, V[] _rest1682) => {
MC[] _mc1690 = _mc;
IC[] _ic1689 = _ic;
if ((((ToNum(t_1646) - ToNum(GetC(b_1687, "tl", ref _ic1689[430]))) / 1000D) > LIFE_66)) {
InvokeC(GetC(b_1687, "g", ref _ic1689[431]), "remove", ref _mc1690[142]);
InvokeC(GetC(b_1687, "sh", ref _ic1689[432]), "remove", ref _mc1690[143]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(slideTarget_119, V.Undef, t_1646);
Call(judge_120, V.Undef, t_1646);
Call(drawTarget_124, V.Undef, t_1646);
Call(poseMe_140, V.Undef, t_1646);
Call(drawHoop_94, V.Undef, t_1646);
{
foreach (V _k1691 in new JsIter(new ArrBuilder().Add(held_103).Spread(balls_102).V)) {
V b_1692 = default;
b_1692 = _k1691;
if (Truthy(b_1692)) {
Call(drawBall_115, V.Undef, b_1692, t_1646);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_94, V.Undef, ((V)(0D)));
held_103 = Call(mkBall_114, V.Undef);
return api_142;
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
