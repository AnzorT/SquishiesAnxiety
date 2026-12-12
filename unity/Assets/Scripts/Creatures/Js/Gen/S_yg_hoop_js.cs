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
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(417);
_mc = NewMC(132);
_sh = new Shape[144];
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
InvokeC(YG_16, "add", ref _mc1707[131], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Tap when the target turns green"))).Put("how", Arr(((V)("A red and white target slides across the hoop. It turns GREEN when a shot would go in.")), ((V)("Tap anywhere while it's green: it stops and the ball comes down on it! Right in the middle = swish.")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot. From 20 points the hoop moves too: keep shooting!")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc1369 = _mc;
IC[] _ic1403 = _ic;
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
V tGold_121 = default;
V drawTarget_122 = default;
V shoot_123 = default;
V launch_124 = default;
V basket_125 = default;
V missed_126 = default;
V schedule_127 = default;
V SPOTS_128 = default;
V moveMs_129 = default;
double spot_130 = 0;
double atSpot_131 = 0;
V wantMove_132 = default;
V mv_133 = default;
V redraw_134 = default;
V startMove_135 = default;
V stepMove_136 = default;
V goSpot_137 = default;
V poseMe_138 = default;
V pawsAt_139 = default;
V api_140 = default;
if (_self30.IsNullish) _self30 = GlobalV;
setView_72 = Fn((V _self141, int _argc142, V a_148, V d_149, V _a146, V _a147, V[] _rest143) => {
IC[] _ic157 = _ic;
double fx_150 = 0;
double fz_151 = 0;
double ux_152 = 0;
V uz_153 = default;
V dz_154 = default;
double dy_155 = 0;
double ct_156 = 0;
if (_self141.IsNullish) _self141 = GlobalV;
Object_assign(V_53, Lit(ref _sh[0], _ln[0], a_148, d_149, ((V)(FdLibm.Cos(ToNum(a_148)))), ((V)(FdLibm.Sin(ToNum(a_148))))));
fx_150 = (ToNum(d_149) * ToNum(GetC(V_53, "s", ref _ic157[5])));
fz_151 = (RZ_47 - (ToNum(d_149) * ToNum(GetC(V_53, "c", ref _ic157[6]))));
ux_152 = (-ToNum(GetC(V_53, "s", ref _ic157[7])));
uz_153 = GetC(V_53, "c", ref _ic157[8]);
HOLD_67 = Arr(((V)((fx_150 + (ux_152 * 0.11)))), ((V)(1D)), ((V)((fz_151 + (ToNum(uz_153) * 0.11)))));
REL_68 = Arr(((V)((fx_150 + (ux_152 * 0.19)))), ((V)(1.34)), ((V)((fz_151 + (ToNum(uz_153) * 0.19)))));
L0_69 = ((V)(Hypot((0D - ToNum(GetI(REL_68, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2))))));
PH0_70 = ((V)(FdLibm.Atan2((0D - ToNum(GetI(REL_68, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2))))));
dz_154 = L0_69;
dy_155 = (RY_46 - ToNum(GetI(REL_68, 1)));
ct_156 = FdLibm.Cos(TH_59);
vMid_71 = ((V)(System.Math.Sqrt((((G_42 * ToNum(dz_154)) * ToNum(dz_154)) / (((2D * ct_156) * ct_156) * ((ToNum(dz_154) * FdLibm.Tan(TH_59)) - dy_155))))));
return default;
}, 2, "setView", false);
drawCourt_79 = Fn((V _self158, int _argc159, V sv_165, V lo_166, V _a163, V _a164, V[] _rest160) => {
MC[] _mc379 = _mc;
IC[] _ic358 = _ic;
double NEAR_167 = 0;
V cpt_168 = default;
V spt_169 = default;
V clipP_170 = default;
V clipL_171 = default;
V q_172 = default;
V ln_173 = default;
V wp_174 = default;
V wr_175 = default;
V k0_176 = default;
V kAt_177 = default;
V circ_178 = default;
V props_179 = default;
V prop_180 = default;
Tup cam_181 = default;
double off_182 = 0;
double XM_183 = 0;
V wrap_184 = default;
V pad_185 = default;
V clipId_186 = default;
V yAt_187 = default;
V yF_188 = default;
V yT_189 = default;
V puffs_190 = default;
V hills_191 = default;
V pa_192 = default;
V fence_193 = default;
if (_self158.IsNullish) _self158 = GlobalV;
NEAR_167 = (0.3 - 2.4);
cpt_168 = FnTup((V _arrowThis207, int _argc194, V _a196, V _a197, V _a198, V _a199, V[] _rest195) => {
Tup c_208 = default;
V x_202 = default;
V z_204 = default;
V y_206 = default;
{ V _t200 = ListOf(_a196);
{ V _t201 = GetIdx(_t200, 0D);
x_202 = _t201; }
{ V _t203 = GetIdx(_t200, 1D);
z_204 = _t203; }
{ V _t205 = GetIdx(_t200, 2D);
y_206 = _t205; }
}
c_208 = CallT(toC_54, V.Undef, x_202, z_204);
return new Tup(c_208.Get(0), (y_206 is var _t209 && Truthy(_t209) ? _t209 : ((V)(0D))), c_208.Get(1));
return default;
}, 1, "", true);
spt_169 = Fn((V _arrowThis217, int _argc210, V c_216, V _a213, V _a214, V _a215, V[] _rest211) => {
Tup s_218 = default;
s_218 = CallT(P0_41, V.Undef, GetI(c_216, 0), GetI(c_216, 1), GetI(c_216, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_218.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_218.Get(1))).End()));
return default;
}, 1, "", true);
clipP_170 = Fn((V _arrowThis226, int _argc219, V ps_225, V _a222, V _a223, V _a224, V[] _rest220) => {
MC[] _mc234 = _mc;
V o_227 = default;
o_227 = Arr();
{
double i_228 = 0;
i_228 = 0D;
while (true) {
if (!(Lt(((V)(i_228)), GetLen(ps_225)))) break;
V A_230 = default;
V B_231 = default;
V ia_232 = default;
V ib_233 = default;
A_230 = GetIdx(ps_225, i_228);
B_231 = GetIdx(ps_225, ((i_228 + 1D) % ToNum(GetLen(ps_225))));
ia_232 = (GtN(GetI(A_230, 2), NEAR_167) ? V.True : V.False);
ib_233 = (GtN(GetI(B_231, 2), NEAR_167) ? V.True : V.False);
if (Truthy(ia_232)) {
PushC(o_227, ref _mc234[0], A_230);
}
if (!SEq(ia_232, ib_233)) {
double u_235 = 0;
u_235 = ((NEAR_167 - ToNum(GetI(A_230, 2))) / (ToNum(GetI(B_231, 2)) - ToNum(GetI(A_230, 2))));
PushC(o_227, ref _mc234[1], Arr(Add(GetI(A_230, 0), ((V)(((ToNum(GetI(B_231, 0)) - ToNum(GetI(A_230, 0))) * u_235)))), Add(GetI(A_230, 1), ((V)(((ToNum(GetI(B_231, 1)) - ToNum(GetI(A_230, 1))) * u_235)))), ((V)(NEAR_167))));
}
i_228++;
}
}
return o_227;
return default;
}, 1, "", true);
clipL_171 = Fn((V _arrowThis243, int _argc236, V ps_242, V _a239, V _a240, V _a241, V[] _rest237) => {
MC[] _mc260 = _mc;
V @out_244 = default;
V cur_245 = default;
@out_244 = Arr();
cur_245 = Arr();
InvokeC(ps_242, "forEach", ref _mc260[5], Fn((V _arrowThis254, int _argc246, V A_252, V i_253, V _a250, V _a251, V[] _rest247) => {
MC[] _mc259 = _mc;
V ia_255 = default;
ia_255 = (GtN(GetI(A_252, 2), NEAR_167) ? V.True : V.False);
if (GtN(i_253, 0D)) {
V B_256 = default;
V ib_257 = default;
B_256 = GetIdx(ps_242, (ToNum(i_253) - 1D));
ib_257 = (GtN(GetI(B_256, 2), NEAR_167) ? V.True : V.False);
if (!SEq(ia_255, ib_257)) {
double u_258 = 0;
u_258 = ((NEAR_167 - ToNum(GetI(B_256, 2))) / (ToNum(GetI(A_252, 2)) - ToNum(GetI(B_256, 2))));
PushC(cur_245, ref _mc259[2], Arr(Add(GetI(B_256, 0), ((V)(((ToNum(GetI(A_252, 0)) - ToNum(GetI(B_256, 0))) * u_258)))), Add(GetI(B_256, 1), ((V)(((ToNum(GetI(A_252, 1)) - ToNum(GetI(B_256, 1))) * u_258)))), ((V)(NEAR_167))));
if (!(Truthy(ia_255))) {
PushC(@out_244, ref _mc259[3], cur_245);
cur_245 = Arr();
}
}
}
if (Truthy(ia_255)) {
PushC(cur_245, ref _mc259[4], A_252);
}
return default;
}, 2, "", true));
if (GtN(GetLen(cur_245), 1D)) {
PushC(@out_244, ref _mc260[6], cur_245);
}
return InvokeC(@out_244, "filter", ref _mc260[7], Fn((V _arrowThis268, int _argc261, V c_267, V _a264, V _a265, V _a266, V[] _rest262) => {
return (GtN(GetLen(c_267), 1D) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true);
q_172 = Fn((V _arrowThis278, int _argc269, V pts_275, V a_276, V p_277, V _a274, V[] _rest270) => {
MC[] _mc280 = _mc;
V c_279 = default;
c_279 = Call(clipP_170, V.Undef, InvokeC(pts_275, "map", ref _mc280[8], cpt_168));
return (LtN(GetLen(c_279), 3D) ? V.Null : Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_279, "map", ref _mc280[9], spt_169), "join", ref _mc280[10], ((V)("L")))).S("Z").End()))), a_276), (p_277 is var _t281 && Truthy(_t281) ? _t281 : sv_165)));
return default;
}, 3, "", true);
ln_173 = Fn((V _arrowThis291, int _argc282, V pts_288, V a_289, V p_290, V _a287, V[] _rest283) => {
MC[] _mc293 = _mc;
V r_292 = default;
r_292 = Call(clipL_171, V.Undef, InvokeC(pts_288, "map", ref _mc293[11], cpt_168));
return (Truthy(GetLen(r_292)) ? Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[2], _ln[2], InvokeC(InvokeC(r_292, "map", ref _mc293[14], Fn((V _arrowThis301, int _argc294, V c_300, V _a297, V _a298, V _a299, V[] _rest295) => {
MC[] _mc302 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_300, "map", ref _mc302[12], spt_169), "join", ref _mc302[13], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc293[15], ((V)(""))), ((V)("none"))), a_289), (p_290 is var _t303 && Truthy(_t303) ? _t303 : sv_165)) : V.Null);
return default;
}, 3, "", true);
wp_174 = Fn((V _arrowThis312, int _argc304, V x_310, V y_311, V _a308, V _a309, V[] _rest305) => {
return Call(P_56, V.Undef, x_310, y_311, ((V)(GZ_50)));
}, 2, "", true);
wr_175 = Fn((V _arrowThis325, int _argc313, V x0_319, V y0_320, V x1_321, V y1_322, V[] _rest314) => {
V a_323 = default;
V p_324 = default;
a_323 = (_argc313 > 4 ? _rest314[0] : V.Undef);
p_324 = (_argc313 > 5 ? _rest314[1] : V.Undef);
return Call(q_172, V.Undef, Arr(Arr(x0_319, ((V)(GZ_50)), y0_320), Arr(x1_321, ((V)(GZ_50)), y0_320), Arr(x1_321, ((V)(GZ_50)), y1_322), Arr(x0_319, ((V)(GZ_50)), y1_322)), a_323, p_324);
}, 6, "", true);
k0_176 = CallT(P_56, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_50))).Get(2);
kAt_177 = Fn((V _arrowThis334, int _argc326, V x_332, V z_333, V _a330, V _a331, V[] _rest327) => {
Tup c_335 = default;
c_335 = CallT(toC_54, V.Undef, x_332, z_333);
return (GtN(c_335.Get(1), NEAR_167) ? CallT(P0_41, V.Undef, c_335.Get(0), ((V)(0D)), c_335.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
circ_178 = Fn((V _arrowThis345, int _argc336, V x_342, V y_343, V r_344, V _a341, V[] _rest337) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(x_342) - ToNum(r_344)))))).S(" ").V(Call(r2_20, V.Undef, y_343)).S("a").V(Call(r2_20, V.Undef, r_344)).S(" ").V(Call(r2_20, V.Undef, r_344)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * ToNum(r_344)))))).S(" 0a").V(Call(r2_20, V.Undef, r_344)).S(" ").V(Call(r2_20, V.Undef, r_344)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * ToNum(r_344)))))).S(" 0Z").End()));
}, 3, "", true);
props_179 = Arr();
prop_180 = Fn((V _arrowThis355, int _argc346, V x_352, V z_353, V f_354, V _a351, V[] _rest347) => {
MC[] _mc357 = _mc;
V d_356 = default;
d_356 = CallT(toC_54, V.Undef, x_352, z_353).Get(1);
if (GtN(d_356, (NEAR_167 + 0.6))) {
PushC(props_179, ref _mc357[16], Arr(d_356, f_354));
}
return default;
}, 3, "", true);
cam_181 = CallT(fromC_55, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_182 = ((FdLibm.Tan(ToNum(GetC(V_53, "a", ref _ic358[9]))) * 2.4) * 112D);
XM_183 = (ToNum(W_39) / 2D);
wrap_184 = Fn((V _arrowThis366, int _argc359, V v_365, V _a362, V _a363, V _a364, V[] _rest360) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_365, ((V)(XM_183)))) % ToNum(Add(W_39, ((V)((2D * XM_183)))))))), W_39), ((V)((2D * XM_183))))) % ToNum(Add(W_39, ((V)((2D * XM_183)))))) - XM_183)));
}, 1, "", true);
pad_185 = Call(clipP_170, V.Undef, InvokeC(Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), "map", ref _mc379[17], FnTup((V _arrowThis378, int _argc367, V _a369, V _a370, V _a371, V _a372, V[] _rest368) => {
V x_375 = default;
V z_377 = default;
{ V _t373 = ListOf(_a369);
{ V _t374 = GetIdx(_t373, 0D);
x_375 = _t374; }
{ V _t376 = GetIdx(_t373, 1D);
z_377 = _t376; }
}
return CallT(cpt_168, V.Undef, Arr(x_375, z_377, ((V)(0D))));
}, 1, "", true)));
clipId_186 = ((V)("hcDrive"));
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_165), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fbaf2\"/><stop offset=\"0.6\" stop-color=\"#b6e0fb\"/><stop offset=\"1\" stop-color=\"#e8f6ff\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S((Truthy(lo_166) ? "" : JsStrBuf.Begin().S("<clipPath id=\"").V(clipId_186).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_185, "map", ref _mc379[18], spt_169), "join", ref _mc379[19], ((V)("L")))).S("Z\"/></clipPath>").End())).End())), ref _ic358[10]);
yAt_187 = Fn((V _arrowThis387, int _argc380, V z_386, V _a383, V _a384, V _a385, V[] _rest381) => {
return CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), z_386).Get(1);
}, 1, "", true);
yF_188 = Call(yAt_187, V.Undef, ((V)(26D)));
yT_189 = Call(yAt_187, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-XM_183))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_183)))), Add(yT_189, ((V)(40D))), ((V)("url(#hcSky)"))), sv_165);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[4], _ln[4], ((V)(90D)), ((V)(40D)), ((V)(130D)), ((V)("url(#hcSun)"))), sv_165);
puffs_190 = InvokeC(InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "map", ref _mc379[20], Fn((V _arrowThis401, int _argc388, V _a390, V _a391, V _a392, V _a393, V[] _rest389) => {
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
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(a_396) - ToNum(r_400))).S(" ").V(b_398).S("a").V(r_400).S(" ").V(r_400).S(" 0 1 0 ").N((2D * ToNum(r_400))).S(" 0a").V(r_400).S(" ").V(r_400).S(" 0 1 0 ").N(((-2D) * ToNum(r_400))).S(" 0Z").End()));
}, 1, "", true)), "join", ref _mc379[21], ((V)("")));
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _mc379[22], Fn((V _arrowThis415, int _argc402, V _a404, V _a405, V _a406, V _a407, V[] _rest403) => {
V g_416 = default;
V x_410 = default;
V y_412 = default;
V k_414 = default;
{ V _t408 = ListOf(_a404);
{ V _t409 = GetIdx(_t408, 0D);
x_410 = _t409; }
{ V _t411 = GetIdx(_t408, 1D);
y_412 = _t411; }
{ V _t413 = GetIdx(_t408, 2D);
k_414 = _t413; }
}
g_416 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Call(wrap_184, V.Undef, Add(x_410, ((V)(off_182)))))).S(" ").V(y_412).S(") scale(").V(k_414).S(")").End()))), sv_165);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], puffs_190, ((V)("#ffffff")), ((V)(0.9))), g_416);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)("M-44 18H52")), ((V)("#d6ecfe")), ((V)(6D)), ((V)("round"))), g_416);
return default;
}, 1, "", true));
hills_191 = Fn((V _arrowThis433, int _argc417, V yb_423, V y1_424, V y2_425, V st_426, V[] _rest418) => {
double o_434 = 0;
double x0_435 = 0;
JsStrBuf d_436 = null;
V m1_427 = default;
V d1_428 = default;
V m2_429 = default;
V d2_430 = default;
V yEnd_431 = default;
V a_432 = default;
m1_427 = (_argc417 > 4 ? _rest418[0] : V.Undef);
d1_428 = (_argc417 > 5 ? _rest418[1] : V.Undef);
m2_429 = (_argc417 > 6 ? _rest418[2] : V.Undef);
d2_430 = (_argc417 > 7 ? _rest418[3] : V.Undef);
yEnd_431 = (_argc417 > 8 ? _rest418[4] : V.Undef);
a_432 = (_argc417 > 9 ? _rest418[5] : V.Undef);
o_434 = (ToNum(Add(((V)((off_182 % ToNum(st_426)))), st_426)) % ToNum(st_426));
x0_435 = (((-XM_183) - ToNum(st_426)) + o_434);
d_436 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x0_435)))).S(" ").V(Call(r2_20, V.Undef, yb_423)).End());
{
V x_437 = default;
x_437 = ((V)(x0_435));
while (true) {
if (!(Le(x_437, Add(W_39, ((V)(XM_183)))))) break;
double u_439 = 0;
u_439 = Round((ToNum(x_437) - off_182));
d_436.S("Q").V(Call(r2_20, V.Undef, Add(x_437, ((V)((ToNum(st_426) / 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y1_424) - ((u_439 * ToNum(m1_427)) % ToNum(d1_428))))))).S(" ").V(Call(r2_20, V.Undef, Add(x_437, st_426))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y2_425) - ((u_439 * ToNum(m2_429)) % ToNum(d2_430)))))));
x_437 = Add(x_437, st_426);
}
}
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S(d_436.Str).S("V").V(Call(r2_20, V.Undef, yEnd_431)).S("H").V(Call(r2_20, V.Undef, ((V)(x0_435)))).S("Z").End()))), a_432), sv_165);
return default;
}, 10, "", true);
Call(hills_191, V.Undef, Add(yF_188, ((V)(6D))), ((V)((ToNum(yF_188) - 22D))), ((V)((ToNum(yF_188) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_189, ((V)(10D))), Lit(ref _sh[9], _ln[9], ((V)("#8fbf9a")), ((V)(0.75))));
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _mc379[23], Fn((V _arrowThis451, int _argc440, V _a442, V _a443, V _a444, V _a445, V[] _rest441) => {
V x_452 = default;
V y_453 = default;
V x0_448 = default;
V k_450 = default;
{ V _t446 = ListOf(_a442);
{ V _t447 = GetIdx(_t446, 0D);
x0_448 = _t447; }
{ V _t449 = GetIdx(_t446, 1D);
k_450 = _t449; }
}
x_452 = Call(r2_20, V.Undef, Call(wrap_184, V.Undef, Add(x0_448, ((V)(off_182)))));
y_453 = Add(yF_188, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_452) - (34D * ToNum(k_450)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_453) - (22D * ToNum(k_450))))))).S("L").V(x_452).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_453) - (44D * ToNum(k_450))))))).S("L").V(Add(x_452, ((V)((34D * ToNum(k_450)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_453) - (22D * ToNum(k_450))))))).S("V").V(Call(r2_20, V.Undef, y_453)).S("H").N((ToNum(x_452) - (34D * ToNum(k_450)))).S("Z").End())), ((V)("#c9a596")), ((V)(0.8))), sv_165);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_452) - (40D * ToNum(k_450)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_453) - (18D * ToNum(k_450))))))).S("L").V(x_452).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_453) - (48D * ToNum(k_450))))))).S("L").V(Add(x_452, ((V)((40D * ToNum(k_450)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_453) - (18D * ToNum(k_450))))))).End())), ((V)("none")), ((V)("#a87a6a")), ((V)(3D)), ((V)(0.8))), sv_165);
return default;
}, 1, "", true));
Call(hills_191, V.Undef, Add(yT_189, ((V)(8D))), ((V)((ToNum(yT_189) - 18D))), ((V)((ToNum(yT_189) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_189, ((V)(26D))), Lit(ref _sh[12], _ln[12], ((V)("#5f9e5a"))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-XM_183))), Call(r2_20, V.Undef, yT_189), Add(W_39, ((V)((2D * XM_183)))), H_40, ((V)("url(#hcLawn)"))), sv_165);
if (!(Truthy(lo_166))) {
{
double i_454 = 0;
i_454 = (-30D);
while (true) {
if (!((i_454 <= 30D))) break;
double x0_456 = 0;
x0_456 = (i_454 * 0.9);
Call(q_172, V.Undef, Arr(Arr(((V)(x0_456)), ((V)((-9D)))), Arr(((V)((x0_456 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_456 + 0.45))), ((V)(GZ_50))), Arr(((V)(x0_456)), ((V)(GZ_50)))), Lit(ref _sh[14], _ln[14], ((V)("#ffffff")), ((V)(0.06))));
i_454++;
}
}
}
Call(q_172, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)((GZ_50 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_50 - 0.5))))), Lit(ref _sh[15], _ln[15], ((V)("url(#hcAO)"))));
Call(q_172, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), Lit(ref _sh[16], _ln[16], ((V)("url(#hcCon)"))));
if (!(Truthy(lo_166))) {
double y0_457 = 0;
y0_457 = (ToNum(InvokeSpread(GV("Math", ref _ic358[11]), "min", new ArrBuilder().Spread(InvokeC(pad_185, "map", ref _mc379[24], Fn((V _arrowThis465, int _argc458, V c_464, V _a461, V _a462, V _a463, V[] _rest459) => {
return CallT(P0_41, V.Undef, GetI(c_464, 0), GetI(c_464, 1), GetI(c_464, 2)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], ((V)((-XM_183))), Call(r2_20, V.Undef, ((V)(y0_457))), Add(W_39, ((V)((2D * XM_183)))), Call(r2_20, V.Undef, ((V)((ToNum(H_40) - y0_457)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)(JsStrBuf.Begin().S("url(#").V(clipId_186).S(")").End())), ((V)(0.9))), sv_165);
}
Call(q_172, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), Lit(ref _sh[18], _ln[18], ((V)("#b8b0a2"))));
Call(q_172, V.Undef, Arr(Arr(((V)((DW_51 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((DW_51 - 0.06))), ((V)(GZ_50)))), Lit(ref _sh[19], _ln[19], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc379[25], Fn((V _arrowThis473, int _argc466, V z_472, V _a469, V _a470, V _a471, V[] _rest467) => {
Call(ln_173, V.Undef, Arr(Arr(((V)((-DW_51))), z_472), Arr(((V)(DW_51)), z_472)), Lit(ref _sh[20], _ln[20], ((V)("#a89e90")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_177, V.Undef, ((V)(0D)), z_472))) / 100D))), ((V)(0.5)), ((V)(3D))))));
if (!(Truthy(lo_166))) {
Call(ln_173, V.Undef, Arr(Arr(((V)((-DW_51))), Add(z_472, ((V)(0.03)))), Arr(((V)(DW_51)), Add(z_472, ((V)(0.03))))), Lit(ref _sh[21], _ln[21], ((V)("#f4f0ea")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_177, V.Undef, ((V)(0D)), z_472))) / 100D))), ((V)(0.4)), ((V)(2.4)))), ((V)(0.8))));
}
return default;
}, 1, "", true));
if (!(Truthy(lo_166))) {
Call(ln_173, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_50)))), Lit(ref _sh[22], _ln[22], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
}
if (!(Truthy(lo_166))) {
Call(ln_173, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[23], _ln[23], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_173, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[24], _ln[24], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
}
if (!(Truthy(lo_166))) {
Tup p_474 = default;
V k_475 = default;
p_474 = CallT(P_56, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_475 = p_474.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_20, V.Undef, p_474.Get(0)), Call(r2_20, V.Undef, p_474.Get(1)), Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_475))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_475))))), ((V)("#5a5450")), ((V)(0.22)), ((V)("url(#hcBlur)"))), sv_165);
}
if (!(Truthy(lo_166))) {
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _mc379[26], Fn((V _arrowThis491, int _argc476, V _a478, V _a479, V _a480, V _a481, V[] _rest477) => {
Tup p_492 = default;
double k_493 = 0;
V x_484 = default;
V z_486 = default;
V c_488 = default;
V r_490 = default;
{ V _t482 = ListOf(_a478);
{ V _t483 = GetIdx(_t482, 0D);
x_484 = _t483; }
{ V _t485 = GetIdx(_t482, 1D);
z_486 = _t485; }
{ V _t487 = GetIdx(_t482, 2D);
c_488 = _t487; }
{ V _t489 = GetIdx(_t482, 3D);
r_490 = _t489; }
}
if (LtN(CallT(toC_54, V.Undef, x_484, z_486).Get(1), (NEAR_167 + 0.4))) {
return default;
}
p_492 = CallT(P_56, V.Undef, x_484, ((V)(0D)), z_486);
k_493 = (ToNum(p_492.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_488, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_492.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_492.Get(1))).S(") rotate(").V(r_490).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_493 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_493 * 0.7))))).S(")").End()))), sv_165);
return default;
}, 1, "", true));
}
pa_192 = Lit(ref _sh[27], _ln[27], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_173, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_48 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_48 - 0.02))))), pa_192);
Call(ln_173, V.Undef, Arr(Arr(((V)(((-DW_51) + 0.08))), ((V)(BZ_48))), Arr(((V)((DW_51 - 0.08))), ((V)(BZ_48)))), pa_192);
{
V pts_494 = default;
V p2_495 = default;
pts_494 = Arr();
{
double i_496 = 0;
i_496 = 0D;
while (true) {
if (!((i_496 <= 24D))) break;
double a_498 = 0;
a_498 = ((System.Math.PI * i_496) / 24D);
PushC(pts_494, ref _mc379[27], Arr(((V)((FdLibm.Cos(a_498) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_498) * 0.9))))));
i_496++;
}
}
Call(ln_173, V.Undef, pts_494, pa_192);
p2_495 = Arr();
{
double i_499 = 0;
i_499 = 0D;
while (true) {
if (!((i_499 <= 24D))) break;
double a_501 = 0;
a_501 = ((System.Math.PI * i_499) / 24D);
PushC(p2_495, ref _mc379[28], Arr(((V)((FdLibm.Cos(a_501) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_501) * 0.9))))));
i_499++;
}
}
Call(ln_173, V.Undef, p2_495, Object_assign(NewObj(0).V, pa_192, Lit(ref _sh[28], _ln[28], ((V)("5 6")), ((V)(0.6)))));
}
{
V pts_502 = default;
double R_503 = 0;
pts_502 = Arr();
R_503 = 3.6;
PushC(pts_502, ref _mc379[29], Arr(((V)((-R_503))), ((V)(BZ_48))));
{
double i_504 = 0;
i_504 = 0D;
while (true) {
if (!((i_504 <= 48D))) break;
double a_506 = 0;
a_506 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_504) / 48D));
PushC(pts_502, ref _mc379[30], Arr(((V)((FdLibm.Sin(a_506) * R_503))), ((V)((RZ_47 - (FdLibm.Cos(a_506) * R_503))))));
i_504++;
}
}
PushC(pts_502, ref _mc379[31], Arr(((V)(R_503)), ((V)(BZ_48))));
Call(ln_173, V.Undef, pts_502, pa_192);
}
fence_193 = Fn((V _arrowThis517, int _argc507, V x0_513, V z0_514, V x1_515, V z1_516, V[] _rest508) => {
double n_518 = 0;
n_518 = Max(1D, Round((Hypot((ToNum(x1_515) - ToNum(x0_513)), (ToNum(z1_516) - ToNum(z0_514))) / 2D)));
{
double i_519 = 0;
i_519 = 0D;
while (true) {
if (!((i_519 < n_518))) break;
V ax_521 = default;
V az_522 = default;
V bx_523 = default;
V bz_524 = default;
ax_521 = Add(x0_513, ((V)((((ToNum(x1_515) - ToNum(x0_513)) * i_519) / n_518))));
az_522 = Add(z0_514, ((V)((((ToNum(z1_516) - ToNum(z0_514)) * i_519) / n_518))));
bx_523 = Add(x0_513, ((V)((((ToNum(x1_515) - ToNum(x0_513)) * (i_519 + 1D)) / n_518))));
bz_524 = Add(z0_514, ((V)((((ToNum(z1_516) - ToNum(z0_514)) * (i_519 + 1D)) / n_518))));
Call(prop_180, V.Undef, ((V)((ToNum(Add(ax_521, bx_523)) / 2D))), ((V)((ToNum(Add(az_522, bz_524)) / 2D))), Fn((V _arrowThis531, int _argc525, V _a527, V _a528, V _a529, V _a530, V[] _rest526) => {
double m_532 = 0;
V g_533 = default;
Call(q_172, V.Undef, Arr(Arr(ax_521, az_522, ((V)(0D))), Arr(bx_523, bz_524, ((V)(0D))), Arr(bx_523, bz_524, ((V)(1.7))), Arr(ax_521, az_522, ((V)(1.7)))), Lit(ref _sh[29], _ln[29], ((V)("#e9d8bd"))));
m_532 = (Truthy(lo_166) ? (-1D) : Round((Hypot((ToNum(bx_523) - ToNum(ax_521)), (ToNum(bz_524) - ToNum(az_522))) / 0.36)));
g_533 = (Truthy(lo_166) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)("#cdb796")), ((V)(1D))), sv_165));
{
double j_534 = 0;
j_534 = 0D;
while (true) {
if (!((j_534 <= m_532))) break;
V x_536 = default;
V z_537 = default;
x_536 = Add(ax_521, ((V)((((ToNum(bx_523) - ToNum(ax_521)) * j_534) / m_532))));
z_537 = Add(az_522, ((V)((((ToNum(bz_524) - ToNum(az_522)) * j_534) / m_532))));
Call(ln_173, V.Undef, Arr(Arr(x_536, z_537, ((V)(0D))), Arr(x_536, z_537, ((V)(1.72)))), NewObj(0).V, g_533);
j_534++;
}
}
Call(ln_173, V.Undef, Arr(Arr(ax_521, az_522, ((V)(1.3))), Arr(bx_523, bz_524, ((V)(1.3)))), Lit(ref _sh[31], _ln[31], ((V)("#cdb796")), ((V)(1.6))));
Call(ln_173, V.Undef, Arr(Arr(ax_521, az_522, ((V)(1.7))), Arr(bx_523, bz_524, ((V)(1.7)))), Lit(ref _sh[32], _ln[32], ((V)("#fff4e0")), ((V)(2D))));
return default;
}, 0, "", true));
i_519++;
}
}
return default;
}, 4, "", true);
Call(fence_193, V.Undef, ((V)((-16D))), ((V)((GZ_50 + 0.4))), ((V)((-7D))), ((V)((GZ_50 + 0.4))));
Call(fence_193, V.Undef, ((V)(3.5)), ((V)((GZ_50 + 0.4))), ((V)(16D)), ((V)((GZ_50 + 0.4))));
Call(fence_193, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_50 + 0.4))));
Call(fence_193, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_50 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_50 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_50 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_50 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_50 + 1.6))), ((V)(0.95)))), "forEach", ref _mc379[33], Fn((V _arrowThis551, int _argc538, V _a540, V _a541, V _a542, V _a543, V[] _rest539) => {
V x_546 = default;
V z_548 = default;
V kk_550 = default;
{ V _t544 = ListOf(_a540);
{ V _t545 = GetIdx(_t544, 0D);
x_546 = _t545; }
{ V _t547 = GetIdx(_t544, 1D);
z_548 = _t547; }
{ V _t549 = GetIdx(_t544, 2D);
kk_550 = _t549; }
}
return Call(prop_180, V.Undef, x_546, z_548, Fn((V _arrowThis558, int _argc552, V _a554, V _a555, V _a556, V _a557, V[] _rest553) => {
MC[] _mc577 = _mc;
Tup p_559 = default;
double k_560 = 0;
p_559 = CallT(P_56, V.Undef, x_546, ((V)(0D)), z_548);
k_560 = (ToNum(p_559.Get(2)) * ToNum(kk_550));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[33], _ln[33], Call(r2_20, V.Undef, ((V)((ToNum(p_559.Get(0)) - (0.12 * k_560))))), Call(r2_20, V.Undef, ((V)((ToNum(p_559.Get(1)) - (2.2 * k_560))))), Call(r2_20, V.Undef, ((V)((0.24 * k_560)))), Call(r2_20, V.Undef, ((V)((2.2 * k_560)))), ((V)("#7a5034"))), sv_165);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0.6)), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3.2))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.7))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _mc577[32], Fn((V _arrowThis576, int _argc561, V _a563, V _a564, V _a565, V _a566, V[] _rest562) => {
V a_569 = default;
V b_571 = default;
V r_573 = default;
V c_575 = default;
{ V _t567 = ListOf(_a563);
{ V _t568 = GetIdx(_t567, 0D);
a_569 = _t568; }
{ V _t570 = GetIdx(_t567, 1D);
b_571 = _t570; }
{ V _t572 = GetIdx(_t567, 2D);
r_573 = _t572; }
{ V _t574 = GetIdx(_t567, 3D);
c_575 = _t574; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], Call(r2_20, V.Undef, Add(p_559.Get(0), ((V)((ToNum(a_569) * k_560))))), Call(r2_20, V.Undef, Add(p_559.Get(1), ((V)((ToNum(b_571) * k_560))))), Call(r2_20, V.Undef, ((V)((ToNum(r_573) * k_560)))), c_575), sv_165);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_180, V.Undef, ((V)((-1.75))), ((V)(GZ_50)), Fn((V _arrowThis584, int _argc578, V _a580, V _a581, V _a582, V _a583, V[] _rest579) => {
MC[] _mc600 = _mc;
InvokeC(Arr(Arr(((V)(3.5)), ((V)(1D))), Arr(((V)((-7D))), ((V)((-1D))))), "forEach", ref _mc600[34], Fn((V _arrowThis596, int _argc585, V _a587, V _a588, V _a589, V _a590, V[] _rest586) => {
V g_597 = default;
V x_593 = default;
V sd_595 = default;
{ V _t591 = ListOf(_a587);
{ V _t592 = GetIdx(_t591, 0D);
x_593 = _t592; }
{ V _t594 = GetIdx(_t591, 1D);
sd_595 = _t594; }
}
if ((((ToNum(cam_181.Get(0)) - ToNum(x_593)) * ToNum(sd_595)) <= 0.05)) {
return default;
}
Call(q_172, V.Undef, Arr(Arr(x_593, ((V)(GZ_50)), ((V)(0D))), Arr(x_593, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_593, ((V)((GZ_50 + 6.4))), ((V)(2.75))), Arr(x_593, ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(x_593, ((V)(GZ_50)), ((V)(2.75)))), Lit(ref _sh[35], _ln[35], ((V)("#eadcc4"))));
g_597 = (Truthy(lo_166) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[36], _ln[36], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_165));
if (Truthy(g_597)) {
{
double y_598 = 0;
y_598 = 0.25;
while (true) {
if (!((y_598 < 2.7))) break;
Call(ln_173, V.Undef, Arr(Arr(x_593, ((V)(GZ_50)), ((V)(y_598))), Arr(x_593, ((V)((GZ_50 + 6.4))), ((V)(y_598)))), NewObj(0).V, g_597);
y_598 = (y_598 + 0.24);
}
}
}
Call(q_172, V.Undef, Arr(Arr(x_593, ((V)(GZ_50)), ((V)(0D))), Arr(x_593, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_593, ((V)((GZ_50 + 6.4))), ((V)(0.16))), Arr(x_593, ((V)(GZ_50)), ((V)(0.16)))), Lit(ref _sh[37], _ln[37], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_172, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(2.75)))), Lit(ref _sh[38], _ln[38], ((V)("url(#hcWall)"))));
if (!(Truthy(lo_166))) {
V g_601 = default;
g_601 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_165);
{
double y_602 = 0;
y_602 = 0.25;
while (true) {
if (!((y_602 < 2.7))) break;
Call(ln_173, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(y_602))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(y_602)))), NewObj(0).V, g_601);
y_602 = (y_602 + 0.24);
}
}
}
Call(q_172, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0.16)))), Lit(ref _sh[40], _ln[40], ((V)("#bdb3a6"))));
Call(q_172, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[41], _ln[41], ((V)("url(#hcRoof)"))));
if (!(Truthy(lo_166))) {
V g_604 = default;
g_604 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_165);
{
double f_605 = 0;
f_605 = 0.14;
while (true) {
if (!((f_605 < 1D))) break;
Call(ln_173, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_50 - 0.15) + (3.35 * f_605)))), ((V)((2.72 + (1.38 * f_605))))), Arr(((V)(3.6)), ((V)(((GZ_50 - 0.15) + (3.35 * f_605)))), ((V)((2.72 + (1.38 * f_605)))))), NewObj(0).V, g_604);
f_605 = (f_605 + 0.16);
}
}
}
Call(ln_173, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_173, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_173, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[45], _ln[45], ((V)("#8a4434")), ((V)(1.6))));
Call(q_172, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.76)))), Lit(ref _sh[46], _ln[46], ((V)("#e7e2d8"))));
Call(wr_175, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[47], _ln[47], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_172, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_50)), ((V)(4.05)))), Lit(ref _sh[48], _ln[48], ((V)("#f6eedf")), ((V)("#dccdb3")), ((V)(1D))));
{
Tup a_607 = default;
Tup b_608 = default;
Tup c_609 = default;
a_607 = CallT(wp_174, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_608 = CallT(wp_174, V.Undef, ((V)(0D)), ((V)(4.2)));
c_609 = CallT(wp_174, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_607.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_607.Get(1))).S("L").V(Call(r2_20, V.Undef, b_608.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_608.Get(1))).S("L").V(Call(r2_20, V.Undef, c_609.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_609.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_165);
}
if (!(Truthy(lo_166))) {
Tup v_610 = default;
v_610 = CallT(wp_174, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[50], _ln[50], Call(r2_20, V.Undef, v_610.Get(0)), Call(r2_20, V.Undef, v_610.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_176))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_165);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_610.Get(0)) - (0.16 * ToNum(k0_176))))))).S(" ").V(Call(r2_20, V.Undef, v_610.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_610.Get(0), ((V)((0.16 * ToNum(k0_176))))))).S("M").V(Call(r2_20, V.Undef, v_610.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_610.Get(1)) - (0.16 * ToNum(k0_176))))))).S("V").V(Call(r2_20, V.Undef, Add(v_610.Get(1), ((V)((0.16 * ToNum(k0_176))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_165);
}
Call(wr_175, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[52], _ln[52], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_175, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[53], _ln[53], ((V)("#e6dccb"))));
Call(wr_175, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[54], _ln[54], ((V)("url(#hcDoor)"))));
{
double r_611 = 0;
r_611 = 0D;
while (true) {
if (!((r_611 < 4D))) break;
double y0_613 = 0;
double y1_614 = 0;
y0_613 = (r_611 * 0.53);
y1_614 = (y0_613 + 0.53);
if (Truthy((lo_166 is var _t615 && !Truthy(_t615) ? _t615 : ((r_611 < 3D) ? V.True : V.False)))) {
goto _cont612;
}
if (!(Truthy(lo_166))) {
Call(ln_173, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_50)), ((V)(y1_614))), Arr(((V)(1.25)), ((V)(GZ_50)), ((V)(y1_614)))), Lit(ref _sh[55], _ln[55], ((V)("#d3c8b4")), ((V)(1.2))));
}
{
double c_616 = 0;
c_616 = 0D;
while (true) {
if (!((c_616 < 4D))) break;
double x0_618 = 0;
x0_618 = ((-1.18) + (c_616 * 0.6));
if ((r_611 == 3D)) {
Call(wr_175, V.Undef, ((V)((x0_618 + 0.05))), ((V)((y0_613 + 0.14))), ((V)((x0_618 + 0.5))), ((V)((y0_613 + 0.42))), Lit(ref _sh[56], _ln[56], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_175, V.Undef, ((V)((x0_618 + 0.05))), ((V)((y0_613 + 0.1))), ((V)((x0_618 + 0.5))), ((V)((y0_613 + 0.42))), Lit(ref _sh[57], _ln[57], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_616++;
}
}
_cont612: ;
r_611++;
}
}
if (!(Truthy(lo_166))) {
Call(wr_175, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[58], _ln[58], ((V)("#9a9488")), ((V)(1D))));
}
Call(wr_175, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[59], _ln[59], ((V)("#7fa3c4"))));
Call(wr_175, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[60], _ln[60], ((V)("#8fb2d2"))));
Call(wr_175, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[61], _ln[61], ((V)("url(#hcGlass)"))));
{
Tup k_619 = default;
k_619 = CallT(wp_174, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[62], _ln[62], Call(r2_20, V.Undef, k_619.Get(0)), Call(r2_20, V.Undef, k_619.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_165);
}
Call(wr_175, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[63], _ln[63], ((V)("#ffffff"))));
Call(wr_175, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[64], _ln[64], ((V)("url(#hcGlass)"))));
Call(ln_173, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.98)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_173, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_50)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_50)), ((V)(1.5)))), Lit(ref _sh[66], _ln[66], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_175, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[67], _ln[67], ((V)("#6f8fb0"))));
Call(wr_175, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[68], _ln[68], ((V)("#6f8fb0"))));
Call(wr_175, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[69], _ln[69], ((V)("#a8764a"))));
if (!(Truthy(lo_166))) {
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc600[35], Fn((V _arrowThis631, int _argc620, V _a622, V _a623, V _a624, V _a625, V[] _rest621) => {
Tup p_632 = default;
V x_628 = default;
V col_630 = default;
{ V _t626 = ListOf(_a622);
{ V _t627 = GetIdx(_t626, 0D);
x_628 = _t627; }
{ V _t629 = GetIdx(_t626, 1D);
col_630 = _t629; }
}
p_632 = CallT(wp_174, V.Undef, x_628, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], Call(r2_20, V.Undef, p_632.Get(0)), Call(r2_20, V.Undef, p_632.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_165);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[71], _ln[71], Call(r2_20, V.Undef, p_632.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_632.Get(1)) - 1.5)))), ((V)(1.7)), col_630), sv_165);
return default;
}, 1, "", true));
}
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc600[36], Fn((V _arrowThis640, int _argc633, V x_639, V _a636, V _a637, V _a638, V[] _rest634) => {
Tup p_641 = default;
p_641 = CallT(wp_174, V.Undef, x_639, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], Call(r2_20, V.Undef, ((V)((ToNum(p_641.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_641.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_165);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[73], _ln[73], Call(r2_20, V.Undef, ((V)((ToNum(p_641.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_641.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_165);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc379[39], Fn((V _arrowThis649, int _argc642, V x_648, V _a645, V _a646, V _a647, V[] _rest643) => {
return Call(prop_180, V.Undef, x_648, ((V)((GZ_50 - 0.25))), Fn((V _arrowThis656, int _argc650, V _a652, V _a653, V _a654, V _a655, V[] _rest651) => {
MC[] _mc673 = _mc;
Tup p_657 = default;
V k_658 = default;
p_657 = CallT(P_56, V.Undef, x_648, ((V)(0D)), ((V)((GZ_50 - 0.25))));
k_658 = p_657.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_657.Get(0)) - (0.16 * ToNum(k_658))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_657.Get(1)) - (0.3 * ToNum(k_658))))))).S("L").V(Call(r2_20, V.Undef, Add(p_657.Get(0), ((V)((0.16 * ToNum(k_658))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_657.Get(1)) - (0.3 * ToNum(k_658))))))).S("L").V(Call(r2_20, V.Undef, Add(p_657.Get(0), ((V)((0.12 * ToNum(k_658))))))).S(" ").V(Call(r2_20, V.Undef, p_657.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_657.Get(0)) - (0.12 * ToNum(k_658))))))).S(" ").V(Call(r2_20, V.Undef, p_657.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_165);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _mc673[37], Fn((V _arrowThis672, int _argc659, V _a661, V _a662, V _a663, V _a664, V[] _rest660) => {
V a_667 = default;
V b_669 = default;
V r_671 = default;
{ V _t665 = ListOf(_a661);
{ V _t666 = GetIdx(_t665, 0D);
a_667 = _t666; }
{ V _t668 = GetIdx(_t665, 1D);
b_669 = _t668; }
{ V _t670 = GetIdx(_t665, 2D);
r_671 = _t670; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[75], _ln[75], Call(r2_20, V.Undef, Add(p_657.Get(0), ((V)((ToNum(a_667) * ToNum(k_658)))))), Call(r2_20, V.Undef, Add(p_657.Get(1), ((V)((ToNum(b_669) * ToNum(k_658)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_671) * ToNum(k_658))))), ((V)("#58a64a"))), sv_165);
}, 1, "", true));
if (!(Truthy(lo_166))) {
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc673[38], Fn((V _arrowThis686, int _argc674, V _a676, V i_680, V _a678, V _a679, V[] _rest675) => {
V a_683 = default;
V b_685 = default;
{ V _t681 = ListOf(_a676);
{ V _t682 = GetIdx(_t681, 0D);
a_683 = _t682; }
{ V _t684 = GetIdx(_t681, 1D);
b_685 = _t684; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[76], _ln[76], Call(r2_20, V.Undef, Add(p_657.Get(0), ((V)((ToNum(a_683) * ToNum(k_658)))))), Call(r2_20, V.Undef, Add(p_657.Get(1), ((V)((ToNum(b_685) * ToNum(k_658)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_658))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_680)), sv_165);
}, 2, "", true));
}
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _mc379[41], Fn((V _arrowThis698, int _argc687, V _a689, V _a690, V _a691, V _a692, V[] _rest688) => {
V x0_695 = default;
V x1_697 = default;
{ V _t693 = ListOf(_a689);
{ V _t694 = GetIdx(_t693, 0D);
x0_695 = _t694; }
{ V _t696 = GetIdx(_t693, 1D);
x1_697 = _t696; }
}
{
double x_699 = 0;
x_699 = Min(ToNum(x0_695), ToNum(x1_697));
while (true) {
if (!((x_699 < Max(ToNum(x0_695), ToNum(x1_697))))) break;
double x2_701 = 0;
x2_701 = (x_699 + 0.2);
Call(prop_180, V.Undef, ((V)(x2_701)), ((V)((GZ_50 - 0.35))), Fn((V _arrowThis708, int _argc702, V _a704, V _a705, V _a706, V _a707, V[] _rest703) => {
MC[] _mc727 = _mc;
Tup p_709 = default;
V k_710 = default;
V g_711 = default;
p_709 = CallT(P_56, V.Undef, ((V)(x2_701)), ((V)(0D)), ((V)((GZ_50 - 0.35))));
k_710 = p_709.Get(2);
g_711 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_165);
InvokeC(Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28)))), "forEach", ref _mc727[40], Fn((V _arrowThis726, int _argc712, V _a714, V i_718, V _a716, V _a717, V[] _rest713) => {
V a_721 = default;
V b_723 = default;
V r_725 = default;
{ V _t719 = ListOf(_a714);
{ V _t720 = GetIdx(_t719, 0D);
a_721 = _t720; }
{ V _t722 = GetIdx(_t719, 1D);
b_723 = _t722; }
{ V _t724 = GetIdx(_t719, 2D);
r_725 = _t724; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[77], _ln[77], Call(r2_20, V.Undef, Add(p_709.Get(0), ((V)((ToNum(a_721) * ToNum(k_710)))))), Call(r2_20, V.Undef, Add(p_709.Get(1), ((V)((ToNum(b_723) * ToNum(k_710)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_725) * ToNum(k_710))))), ((V)((SEqN(i_718, 1D) ? "#5aa24c" : "#4c9140")))), g_711);
}, 2, "", true));
if (!(Truthy(lo_166))) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[78], _ln[78], Call(r2_20, V.Undef, ((V)((ToNum(p_709.Get(0)) - (0.05 * ToNum(k_710)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_709.Get(1)) - (0.6 * ToNum(k_710)))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_710))))), ((V)("#7cc46a")), ((V)(0.7))), g_711);
}
return default;
}, 0, "", true));
x_699 = (x_699 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _mc379[43], Fn((V _arrowThis739, int _argc728, V _a730, V _a731, V _a732, V _a733, V[] _rest729) => {
V tx_736 = default;
V tz_738 = default;
{ V _t734 = ListOf(_a730);
{ V _t735 = GetIdx(_t734, 0D);
tx_736 = _t735; }
{ V _t737 = GetIdx(_t734, 1D);
tz_738 = _t737; }
}
return Call(prop_180, V.Undef, tx_736, tz_738, Fn((V _arrowThis746, int _argc740, V _a742, V _a743, V _a744, V _a745, V[] _rest741) => {
MC[] _mc765 = _mc;
Tup p_747 = default;
V k_748 = default;
p_747 = CallT(P_56, V.Undef, tx_736, ((V)(0D)), tz_738);
k_748 = p_747.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], Call(r2_20, V.Undef, ((V)((ToNum(p_747.Get(0)) - (0.4 * ToNum(k_748)))))), Call(r2_20, V.Undef, Add(p_747.Get(1), ((V)((0.05 * ToNum(k_748)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_748))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_748))))), ((V)("#2a4a20")), ((V)(0.25))), sv_165);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_747.Get(0)) - (0.1 * ToNum(k_748))))))).S(" ").V(Call(r2_20, V.Undef, p_747.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_747.Get(0)) - (0.06 * ToNum(k_748))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_747.Get(1)) - (2D * ToNum(k_748))))))).S("L").V(Call(r2_20, V.Undef, Add(p_747.Get(0), ((V)((0.06 * ToNum(k_748))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_747.Get(1)) - (2D * ToNum(k_748))))))).S("L").V(Call(r2_20, V.Undef, Add(p_747.Get(0), ((V)((0.12 * ToNum(k_748))))))).S(" ").V(Call(r2_20, V.Undef, p_747.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_165);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.2))), ((V)(0.62)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.3))), ((V)(0.66)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-2.9))), ((V)(0.75)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.3))), ((V)(0.5)), ((V)("#66b456"))), Arr(((V)(0.35)), ((V)((-3.2))), ((V)(0.48)), ((V)("#66b456"))), Arr(((V)(0.1)), ((V)((-2.5))), ((V)(0.6)), ((V)("#5aa84a")))), "forEach", ref _mc765[42], Fn((V _arrowThis764, int _argc749, V _a751, V _a752, V _a753, V _a754, V[] _rest750) => {
V a_757 = default;
V b_759 = default;
V r_761 = default;
V c_763 = default;
{ V _t755 = ListOf(_a751);
{ V _t756 = GetIdx(_t755, 0D);
a_757 = _t756; }
{ V _t758 = GetIdx(_t755, 1D);
b_759 = _t758; }
{ V _t760 = GetIdx(_t755, 2D);
r_761 = _t760; }
{ V _t762 = GetIdx(_t755, 3D);
c_763 = _t762; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[81], _ln[81], Call(r2_20, V.Undef, Add(p_747.Get(0), ((V)((ToNum(a_757) * ToNum(k_748)))))), Call(r2_20, V.Undef, Add(p_747.Get(1), ((V)((ToNum(b_759) * ToNum(k_748)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_761) * ToNum(k_748))))), c_763), sv_165);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _mc379[48], Fn((V _arrowThis778, int _argc766, V _a768, V i_772, V _a770, V _a771, V[] _rest767) => {
V x_775 = default;
V z_777 = default;
{ V _t773 = ListOf(_a768);
{ V _t774 = GetIdx(_t773, 0D);
x_775 = _t774; }
{ V _t776 = GetIdx(_t773, 1D);
z_777 = _t776; }
}
return Call(prop_180, V.Undef, x_775, z_777, Fn((V _arrowThis785, int _argc779, V _a781, V _a782, V _a783, V _a784, V[] _rest780) => {
MC[] _mc795 = _mc;
Tup p_786 = default;
V k_787 = default;
V st_788 = default;
V fl_789 = default;
p_786 = CallT(P_56, V.Undef, x_775, ((V)(0D)), z_777);
k_787 = p_786.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, p_786.Get(0)), Call(r2_20, V.Undef, p_786.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_787))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_787))))), ((V)("#8a5a34")), ((V)(0.85))), sv_165);
st_788 = Arr();
fl_789 = NewObj(0).V;
{
double j_790 = 0;
j_790 = 0D;
while (true) {
if (!((j_790 < 7D))) break;
double a_792 = 0;
V c_793 = default;
double h_794 = 0;
a_792 = ((-0.55) + (j_790 * 0.18));
c_793 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_772, ((V)(j_790)))) % 4D));
h_794 = ((System.Math.Abs(FdLibm.Sin((j_790 * 1.7))) * 0.1) * ToNum(k_787));
PushC(st_788, ref _mc795[44], Call(circ_178, V.Undef, Add(p_786.Get(0), ((V)((a_792 * ToNum(k_787))))), ((V)(((ToNum(p_786.Get(1)) - (0.12 * ToNum(k_787))) - h_794))), ((V)((0.07 * ToNum(k_787))))));
PushC(SetK(fl_789, c_793, (GetK(fl_789, c_793) is var _t796 && Truthy(_t796) ? _t796 : Arr())), ref _mc795[45], Call(circ_178, V.Undef, Add(p_786.Get(0), ((V)((a_792 * ToNum(k_787))))), ((V)(((ToNum(p_786.Get(1)) - (0.2 * ToNum(k_787))) - h_794))), ((V)((0.055 * ToNum(k_787))))));
j_790++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], InvokeC(st_788, "join", ref _mc795[46], ((V)(""))), ((V)("#58a64a"))), sv_165);
{
foreach (V _k797 in ForInKeys(fl_789)) {
V c_798 = default;
c_798 = _k797;
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], InvokeC(GetK(fl_789, c_798), "join", ref _mc795[47], ((V)(""))), c_798), sv_165);
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_180, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis805, int _argc799, V _a801, V _a802, V _a803, V _a804, V[] _rest800) => {
Tup p_806 = default;
V k_807 = default;
V b_808 = default;
p_806 = CallT(P_56, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_807 = p_806.Get(2);
b_808 = Fn((V _arrowThis817, int _argc809, V dx_815, V dy_816, V _a813, V _a814, V[] _rest810) => {
V cx_818 = default;
V cy_819 = default;
double r_820 = 0;
cx_818 = Add(p_806.Get(0), ((V)((ToNum(dx_815) * ToNum(k_807)))));
cy_819 = Add(p_806.Get(1), ((V)((ToNum(dy_816) * ToNum(k_807)))));
r_820 = (0.12 * ToNum(k_807));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[85], _ln[85], Call(r2_20, V.Undef, cx_818), Call(r2_20, V.Undef, cy_819), Call(r2_20, V.Undef, ((V)(r_820))), ((V)("url(#hcBall)"))), sv_165);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_818) - r_820))))).S(" ").V(Call(r2_20, V.Undef, cy_819)).S("H").V(Call(r2_20, V.Undef, Add(cx_818, ((V)(r_820))))).S("M").V(Call(r2_20, V.Undef, cx_818)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_819) - r_820))))).S("V").V(Call(r2_20, V.Undef, Add(cy_819, ((V)(r_820))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_165);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(0)) - (0.1 * ToNum(k_807)))))), Call(r2_20, V.Undef, p_806.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_807))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_807))))), ((V)("#2a4a20")), ((V)(0.25))), sv_165);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(0)) - (0.3 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, p_806.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.55 * ToNum(k_807))))))).S("M").V(Call(r2_20, V.Undef, Add(p_806.Get(0), ((V)((0.3 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, p_806.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.55 * ToNum(k_807))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(0)) - (0.32 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.3 * ToNum(k_807))))))).S("H").V(Call(r2_20, V.Undef, Add(p_806.Get(0), ((V)((0.32 * ToNum(k_807))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(0)) - (0.32 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.55 * ToNum(k_807))))))).S("H").V(Call(r2_20, V.Undef, Add(p_806.Get(0), ((V)((0.32 * ToNum(k_807))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_165);
Call(b_808, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_808, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_808, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_180, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis827, int _argc821, V _a823, V _a824, V _a825, V _a826, V[] _rest822) => {
Tup p_828 = default;
V k_829 = default;
p_828 = CallT(P_56, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_829 = p_828.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], Call(r2_20, V.Undef, p_828.Get(0)), Call(r2_20, V.Undef, p_828.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_829))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_829))))), ((V)("#2a4a20")), ((V)(0.22))), sv_165);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_828.Get(0)) - (0.28 * ToNum(k_829))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_828.Get(1)) - (0.02 * ToNum(k_829))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_828.Get(0)) - (0.1 * ToNum(k_829))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_828.Get(1)) - (0.1 * ToNum(k_829))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_828.Get(0), ((V)((0.02 * ToNum(k_829))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_828.Get(1)) - (0.04 * ToNum(k_829))))))).S("L").V(Call(r2_20, V.Undef, Add(p_828.Get(0), ((V)((0.06 * ToNum(k_829))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_828.Get(1), ((V)((0.02 * ToNum(k_829))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_828.Get(0)) - (0.3 * ToNum(k_829))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_828.Get(1), ((V)((0.04 * ToNum(k_829))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_165);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, Add(p_828.Get(0), ((V)((0.1 * ToNum(k_829)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_828.Get(1)) - (0.24 * ToNum(k_829)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_829))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_829))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_165);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], Call(r2_20, V.Undef, Add(p_828.Get(0), ((V)((0.11 * ToNum(k_829)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_828.Get(1)) - (0.29 * ToNum(k_829)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_829))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_829))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_165);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_179, "sort", ref _mc379[49], Fn((V _arrowThis846, int _argc838, V a_844, V b_845, V _a842, V _a843, V[] _rest839) => {
return ((V)((ToNum(GetI(b_845, 0)) - ToNum(GetI(a_844, 0)))));
}, 2, "", true)), "forEach", ref _mc379[50], Fn((V _arrowThis837, int _argc830, V p_836, V _a833, V _a834, V _a835, V[] _rest831) => {
return InvokeK(p_836, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], ((V)((-XM_183))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_183)))), Add(H_40, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_165);
return default;
}, 2, "drawCourt", false);
drawHoop_91 = Fn((V _self847, int _argc848, V t_854, V _a851, V _a852, V _a853, V[] _rest849) => {
MC[] _mc889 = _mc;
IC[] _ic879 = _ic;
V moving_855 = default;
V swaying_856 = default;
V sun_857 = default;
V gq_858 = default;
Tup pb_859 = default;
Tup pt_860 = default;
double pw_861 = 0;
Tup pd_862 = default;
Tup a1_863 = default;
Tup a2_864 = default;
Tup a3_865 = default;
Tup a4_866 = default;
V bp_867 = default;
V bq_868 = default;
V box_869 = default;
Tup br_870 = default;
Tup c_871 = default;
V arc_872 = default;
double sw_873 = 0;
JsStrBuf nd_874 = null;
V ring_875 = default;
V r0_876 = default;
V r1_877 = default;
V r2b_878 = default;
if (_self847.IsNullish) _self847 = GlobalV;
moving_855 = ((System.Math.Abs((ToNum(hx_87) - ToNum((lastHx_90.IsNullish ? ((V)(1000000000D)) : lastHx_90)))) > 0.0001) ? V.True : V.False);
swaying_856 = (((ToNum(t_854) - ToNum(netAt_89)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_855)) && !(Truthy(swaying_856))) && !lastHx_90.IsNullish)) {
return default;
}
lastHx_90 = hx_87;
SetC(backG_82, "innerHTML", ((V)("")), ref _ic879[12]);
SetC(frontG_85, "innerHTML", ((V)("")), ref _ic879[13]);
InvokeC(InvokeC(shG_80, "querySelectorAll", ref _mc889[52], ((V)(".hs"))), "forEach", ref _mc889[53], Fn((V _arrowThis887, int _argc880, V e_886, V _a883, V _a884, V _a885, V[] _rest881) => {
MC[] _mc888 = _mc;
return InvokeC(e_886, "remove", ref _mc888[51]);
}, 1, "", true));
sun_857 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("hs")), ((V)(0.2))), shG_80);
InvokeC(shG_80, "insertBefore", ref _mc889[54], sun_857, GetC(shG_80, "firstChild", ref _ic879[14]));
gq_858 = Fn((V _arrowThis897, int _argc890, V pts_896, V _a893, V _a894, V _a895, V[] _rest891) => {
MC[] _mc911 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_896, "map", ref _mc911[55], Fn((V _arrowThis909, int _argc898, V _a900, V _a901, V _a902, V _a903, V[] _rest899) => {
Tup s_910 = default;
V x_906 = default;
V z_908 = default;
{ V _t904 = ListOf(_a900);
{ V _t905 = GetIdx(_t904, 0D);
x_906 = _t905; }
{ V _t907 = GetIdx(_t904, 1D);
z_908 = _t907; }
}
s_910 = CallT(P_56, V.Undef, x_906, ((V)(0D)), z_908);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_910.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_910.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc911[56], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_857);
}, 1, "", true);
Call(gq_858, V.Undef, Arr(Arr(((V)((ToNum(hx_87) - 0.06))), ((V)(PZ_49))), Arr(Add(hx_87, ((V)(0.06))), ((V)(PZ_49))), Arr(Add(hx_87, ((V)(1.05))), ((V)((PZ_49 - 3.2)))), Arr(Add(hx_87, ((V)(0.93))), ((V)((PZ_49 - 3.2))))));
Call(gq_858, V.Undef, Arr(Arr(Add(hx_87, ((V)(0.95))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_87, ((V)(2.55))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_87, ((V)(2.75))), ((V)((PZ_49 - 4.05)))), Arr(Add(hx_87, ((V)(1.15))), ((V)((PZ_49 - 4.05))))));
pb_859 = CallT(P_56, V.Undef, hx_87, ((V)(0D)), ((V)(PZ_49)));
pt_860 = CallT(P_56, V.Undef, hx_87, ((V)(3.6)), ((V)(PZ_49)));
pw_861 = (0.11 * ToNum(pb_859.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[96], _ln[96], Call(r2_20, V.Undef, pb_859.Get(0)), Call(r2_20, V.Undef, pb_859.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_859.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_859.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_82);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_859.Get(0)) - (0.42 * ToNum(pb_859.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_859.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_859.Get(0)) - (0.36 * ToNum(pb_859.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_859.Get(1)) - (0.22 * ToNum(pb_859.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_859.Get(0), ((V)((0.36 * ToNum(pb_859.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_859.Get(0), ((V)((0.42 * ToNum(pb_859.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_859.Get(1))).S("Z").End())), ((V)("#3a3a46"))), backG_82);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[98], _ln[98], Call(r2_20, V.Undef, ((V)((ToNum(pb_859.Get(0)) - (pw_861 / 2D))))), Call(r2_20, V.Undef, pt_860.Get(1)), Call(r2_20, V.Undef, ((V)(pw_861))), Call(r2_20, V.Undef, ((V)((ToNum(pb_859.Get(1)) - ToNum(pt_860.Get(1)))))), ((V)("url(#hcPole)"))), backG_82);
pd_862 = CallT(P_56, V.Undef, hx_87, ((V)(1.5)), ((V)(PZ_49)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[99], _ln[99], Call(r2_20, V.Undef, ((V)((ToNum(pb_859.Get(0)) - (pw_861 * 0.9))))), Call(r2_20, V.Undef, pd_862.Get(1)), Call(r2_20, V.Undef, ((V)((pw_861 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_859.Get(1)) - (0.22 * ToNum(pb_859.Get(2)))) - ToNum(pd_862.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_82);
a1_863 = CallT(P_56, V.Undef, hx_87, ((V)(3.5)), ((V)(PZ_49)));
a2_864 = CallT(P_56, V.Undef, hx_87, ((V)(3.42)), ((V)((BZ_48 + 0.05))));
a3_865 = CallT(P_56, V.Undef, hx_87, ((V)(3.1)), ((V)(PZ_49)));
a4_866 = CallT(P_56, V.Undef, hx_87, ((V)(3D)), ((V)((BZ_48 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_863.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_863.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_864.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_864.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_865.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_865.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_866.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_866.Get(1))).End())), ((V)("#3a3a46")), ((V)(4D)), ((V)("round"))), backG_82);
bp_867 = Fn((V _arrowThis920, int _argc912, V u_918, V v_919, V _a916, V _a917, V[] _rest913) => {
return Call(P_56, V.Undef, ((V)(((ToNum(hx_87) - 0.9) + (1.8 * ToNum(u_918))))), ((V)((3.85 - (1.07 * ToNum(v_919))))), ((V)(BZ_48)));
}, 2, "", true);
bq_868 = Fn((V _arrowThis931, int _argc921, V pts_927, V a_928, V dx_929, V dy_930, V[] _rest922) => {
MC[] _mc948 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[101], _ln[101], ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_927, "map", ref _mc948[57], Fn((V _arrowThis944, int _argc932, V _a934, V i_938, V _a936, V _a937, V[] _rest933) => {
Tup p_945 = default;
V u_941 = default;
V v_943 = default;
{ V _t939 = ListOf(_a934);
{ V _t940 = GetIdx(_t939, 0D);
u_941 = _t940; }
{ V _t942 = GetIdx(_t939, 1D);
v_943 = _t942; }
}
p_945 = CallT(bp_867, V.Undef, u_941, v_943);
return ((V)(JsStrBuf.Begin().S((Truthy(i_938) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_945.Get(0), (dx_929 is var _t946 && Truthy(_t946) ? _t946 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_945.Get(1), (dy_930 is var _t947 && Truthy(_t947) ? _t947 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _mc948[58], ((V)("")))).S("Z").End()))), a_928), backG_82);
}, 4, "", true);
box_869 = Fn((V _arrowThis959, int _argc949, V u0_955, V v0_956, V u1_957, V v1_958, V[] _rest950) => {
return Arr(Arr(u0_955, v0_956), Arr(u1_957, v0_956), Arr(u1_957, v1_958), Arr(u0_955, v1_958));
}, 4, "", true);
Call(bq_868, V.Undef, Call(box_869, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[102], _ln[102], ((V)("#2a2034")), ((V)(0.25))), ((V)(2D)), ((V)(3D)));
Call(bq_868, V.Undef, Call(box_869, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D)), ((V)("round"))));
Call(bq_868, V.Undef, Call(box_869, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[104], _ln[104], ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))));
Call(bq_868, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), Lit(ref _sh[105], _ln[105], ((V)("#ffffff")), ((V)(0.6))));
Call(bq_868, V.Undef, Call(box_869, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), Lit(ref _sh[106], _ln[106], ((V)("none")), ((V)("#e8483c")), ((V)(2.4))));
Call(bq_868, V.Undef, Call(box_869, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[107], _ln[107], ((V)("#e8483c"))));
br_870 = CallT(P_56, V.Undef, hx_87, ((V)((RY_46 - 0.02))), ((V)((BZ_48 - 0.01))));
c_871 = CallT(P_56, V.Undef, hx_87, ((V)(RY_46)), ((V)(RZ_47)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_870.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_870.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_870.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_870.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_871.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_871.Get(1)) - 1D) - ((RR_44 * ToNum(c_871.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_871.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_871.Get(1)) - 1D) - ((RR_44 * ToNum(c_871.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c8501e"))), backG_82);
arc_872 = Fn((V _arrowThis971, int _argc960, V a0_966, V a1_967, V w_968, V col_969, V[] _rest961) => {
JsStrBuf d_972 = null;
V g_970 = default;
g_970 = (_argc960 > 4 ? _rest961[0] : V.Undef);
d_972 = JsStrBuf.Local("");
{
double i_973 = 0;
i_973 = 0D;
while (true) {
if (!((i_973 <= 16D))) break;
V a_975 = default;
Tup s_976 = default;
a_975 = Add(a0_966, ((V)((((ToNum(a1_967) - ToNum(a0_966)) * i_973) / 16D))));
s_976 = CallT(P_56, V.Undef, Add(hx_87, ((V)((FdLibm.Cos(ToNum(a_975)) * RR_44)))), ((V)(RY_46)), ((V)((RZ_47 + (FdLibm.Sin(ToNum(a_975)) * RR_44)))));
d_972.S((NumTruthy(i_973) ? "L" : "M")).V(Call(r2_20, V.Undef, s_976.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_976.Get(1)));
i_973++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], ((V)(d_972.Str)), ((V)("none")), col_969, w_968, ((V)("round"))), g_970);
return default;
}, 5, "", true);
Call(arc_872, V.Undef, GetC(V_53, "a", ref _ic879[15]), Add(GetC(V_53, "a", ref _ic879[16]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c8501e")), backG_82);
sw_873 = ((netSw_88 * FdLibm.Sin(((ToNum(t_854) - ToNum(netAt_89)) / 70D))) * FdLibm.Exp(((-(ToNum(t_854) - ToNum(netAt_89))) / 500D)));
nd_874 = JsStrBuf.Local("");
ring_875 = Fn((V _arrowThis986, int _argc977, V yy_983, V rr_984, V k_985, V _a982, V[] _rest978) => {
MC[] _mc998 = _mc;
IC[] _ic997 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic997[17]), V.Undef, ((V)(12D)))).V, "map", ref _mc998[59], Fn((V _arrowThis995, int _argc987, V __993, V i_994, V _a991, V _a992, V[] _rest988) => {
double a_996 = 0;
a_996 = (((ToNum(i_994) / 12D) * System.Math.PI) * 2D);
return Call(P_56, V.Undef, Add(Add(hx_87, ((V)((FdLibm.Cos(a_996) * ToNum(rr_984))))), ((V)(((sw_873 * 0.05) * ToNum(k_985))))), yy_983, ((V)((RZ_47 + (FdLibm.Sin(a_996) * ToNum(rr_984))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_876 = Call(ring_875, V.Undef, ((V)(RY_46)), ((V)(RR_44)), ((V)(0D)));
r1_877 = Call(ring_875, V.Undef, ((V)((RY_46 - 0.22))), ((V)((RR_44 * 0.82))), ((V)(1D)));
r2b_878 = Call(ring_875, V.Undef, ((V)((RY_46 - 0.42))), ((V)((RR_44 * 0.6))), ((V)(2D)));
{
double i_999 = 0;
i_999 = 0D;
while (true) {
if (!((i_999 < 12D))) break;
double j_1001 = 0;
j_1001 = ((i_999 + 1D) % 12D);
nd_874.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_876, i_999), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_876, i_999), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_877, j_1001), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_877, j_1001), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_878, i_999), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_878, i_999), 1)));
nd_874.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_876, j_1001), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_876, j_1001), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_877, i_999), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_877, i_999), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_878, j_1001), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_878, j_1001), 1)));
i_999++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], ((V)(nd_874.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_85);
Call(arc_872, V.Undef, Add(GetC(V_53, "a", ref _ic879[18]), ((V)(System.Math.PI))), Add(GetC(V_53, "a", ref _ic879[19]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f07a2e")), frontG_85);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], Call(r2_20, V.Undef, c_871.Get(0)), Call(r2_20, V.Undef, c_871.Get(1)), Call(r2_20, V.Undef, ((V)((RR_44 * ToNum(c_871.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_871.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_85);
return default;
}, 1, "drawHoop", false);
stepB_92 = Fn((V _self1002, int _argc1003, V b_1009, V dt_1010, V h_1011, V t_1012, V[] _rest1004) => {
MC[] _mc1032 = _mc;
IC[] _ic1026 = _ic;
V py_1014 = default;
double ins0_1015 = 0;
double rx_1016 = 0;
double rz_1017 = 0;
V d_1018 = default;
V qx_1019 = default;
double qz_1020 = 0;
double ex_1021 = 0;
double ey_1022 = 0;
double ez_1023 = 0;
double dist_1024 = 0;
double din_1025 = 0;
V @out_1013 = default;
if (_self1002.IsNullish) _self1002 = GlobalV;
@out_1013 = (_argc1003 > 4 ? _rest1004[0] : V.Undef);
py_1014 = GetC(b_1009, "y", ref _ic1026[20]);
ins0_1015 = Hypot((ToNum(GetC(b_1009, "x", ref _ic1026[21])) - ToNum(h_1011)), (ToNum(GetC(b_1009, "z", ref _ic1026[22])) - RZ_47));
OpSetC(b_1009, "vy", 1, ((V)((G_42 * ToNum(dt_1010)))), ref _ic1026[23]);
OpSetC(b_1009, "x", 0, ((V)((ToNum(GetC(b_1009, "vx", ref _ic1026[24])) * ToNum(dt_1010)))), ref _ic1026[25]);
OpSetC(b_1009, "y", 0, ((V)((ToNum(GetC(b_1009, "vy", ref _ic1026[26])) * ToNum(dt_1010)))), ref _ic1026[27]);
OpSetC(b_1009, "z", 0, ((V)((ToNum(GetC(b_1009, "vz", ref _ic1026[28])) * ToNum(dt_1010)))), ref _ic1026[29]);
rx_1016 = (ToNum(GetC(b_1009, "x", ref _ic1026[30])) - ToNum(h_1011));
rz_1017 = (ToNum(GetC(b_1009, "z", ref _ic1026[31])) - RZ_47);
d_1018 = (((V)(Hypot(rx_1016, rz_1017))) is var _t1027 && Truthy(_t1027) ? _t1027 : ((V)(0.000001)));
qx_1019 = Add(h_1011, ((V)(((RR_44 * rx_1016) / ToNum(d_1018)))));
qz_1020 = (RZ_47 + ((RR_44 * rz_1017) / ToNum(d_1018)));
ex_1021 = (ToNum(GetC(b_1009, "x", ref _ic1026[32])) - ToNum(qx_1019));
ey_1022 = (ToNum(GetC(b_1009, "y", ref _ic1026[33])) - RY_46);
ez_1023 = (ToNum(GetC(b_1009, "z", ref _ic1026[34])) - qz_1020);
dist_1024 = Hypot(ex_1021, ey_1022, ez_1023);
if ((dist_1024 < (BR_43 + RT_45))) {
double nx_1028 = 0;
double ny_1029 = 0;
double nz_1030 = 0;
double vn_1031 = 0;
nx_1028 = (ex_1021 / dist_1024);
ny_1029 = (ey_1022 / dist_1024);
nz_1030 = (ez_1023 / dist_1024);
vn_1031 = (((ToNum(GetC(b_1009, "vx", ref _ic1026[35])) * nx_1028) + (ToNum(GetC(b_1009, "vy", ref _ic1026[36])) * ny_1029)) + (ToNum(GetC(b_1009, "vz", ref _ic1026[37])) * nz_1030));
if ((vn_1031 < 0D)) {
OpSetC(b_1009, "vx", 1, ((V)(((1.55 * vn_1031) * nx_1028))), ref _ic1026[38]);
OpSetC(b_1009, "vy", 1, ((V)(((1.55 * vn_1031) * ny_1029))), ref _ic1026[39]);
OpSetC(b_1009, "vz", 1, ((V)(((1.55 * vn_1031) * nz_1030))), ref _ic1026[40]);
OpSetC(b_1009, "vx", 2, ((V)(0.92)), ref _ic1026[41]);
OpSetC(b_1009, "vz", 2, ((V)(0.92)), ref _ic1026[42]);
IncM(b_1009, "rim", 1D, false);
PushC(GetC(@out_1013, "ev", ref _ic1026[43]), ref _mc1032[60], Arr(t_1012, ((V)("rim"))));
}
SetC(b_1009, "x", Add(qx_1019, ((V)((nx_1028 * (BR_43 + RT_45))))), ref _ic1026[44]);
SetC(b_1009, "y", ((V)((RY_46 + (ny_1029 * (BR_43 + RT_45))))), ref _ic1026[45]);
SetC(b_1009, "z", ((V)((qz_1020 + (nz_1030 * (BR_43 + RT_45))))), ref _ic1026[46]);
}
if ((((((GtN(GetC(b_1009, "vz", ref _ic1026[47]), 0D) && GtN(Add(GetC(b_1009, "z", ref _ic1026[48]), ((V)(BR_43))), BZ_48)) && LtN(GetC(b_1009, "z", ref _ic1026[49]), (BZ_48 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_1009, "x", ref _ic1026[50])) - ToNum(h_1011))) < (0.9 + (BR_43 * 0.5)))) && GtN(GetC(b_1009, "y", ref _ic1026[51]), (2.78 - (BR_43 * 0.5)))) && LtN(GetC(b_1009, "y", ref _ic1026[52]), (3.85 + (BR_43 * 0.5))))) {
SetC(b_1009, "vz", ((V)(((-ToNum(GetC(b_1009, "vz", ref _ic1026[53]))) * 0.6))), ref _ic1026[54]);
OpSetC(b_1009, "vx", 2, ((V)(0.9)), ref _ic1026[55]);
SetC(b_1009, "z", ((V)((BZ_48 - BR_43))), ref _ic1026[56]);
IncM(b_1009, "board", 1D, false);
PushC(GetC(@out_1013, "ev", ref _ic1026[57]), ref _mc1032[61], Arr(t_1012, ((V)("board"))));
}
din_1025 = Hypot((ToNum(GetC(b_1009, "x", ref _ic1026[58])) - ToNum(h_1011)), (ToNum(GetC(b_1009, "z", ref _ic1026[59])) - RZ_47));
if ((((LtN(GetC(b_1009, "y", ref _ic1026[60]), RY_46) && GtN(GetC(b_1009, "y", ref _ic1026[61]), (RY_46 - 0.45))) && (ins0_1015 < RR_44)) && GeN(py_1014, (RY_46 - 0.45)))) {
if ((din_1025 > ((RR_44 * 0.78) - (BR_43 * 0.4)))) {
double k_1033 = 0;
k_1033 = (((RR_44 * 0.78) - (BR_43 * 0.4)) / din_1025);
SetC(b_1009, "x", Add(h_1011, ((V)(((ToNum(GetC(b_1009, "x", ref _ic1026[62])) - ToNum(h_1011)) * k_1033)))), ref _ic1026[63]);
SetC(b_1009, "z", ((V)((RZ_47 + ((ToNum(GetC(b_1009, "z", ref _ic1026[64])) - RZ_47) * k_1033)))), ref _ic1026[65]);
}
OpSetC(b_1009, "vx", 2, ((V)(0.9)), ref _ic1026[66]);
OpSetC(b_1009, "vz", 2, ((V)(0.9)), ref _ic1026[67]);
OpSetC(b_1009, "vy", 2, ((V)(0.97)), ref _ic1026[68]);
}
if (((((!(Truthy(GetC(b_1009, "scored", ref _ic1026[69]))) && GeN(py_1014, RY_46)) && LtN(GetC(b_1009, "y", ref _ic1026[70]), RY_46)) && LtN(GetC(b_1009, "vy", ref _ic1026[71]), 0D)) && (Hypot((ToNum(GetC(b_1009, "x", ref _ic1026[72])) - ToNum(h_1011)), (ToNum(GetC(b_1009, "z", ref _ic1026[73])) - RZ_47)) < (RR_44 - 0.02)))) {
SetC(b_1009, "scored", ((V)(1D)), ref _ic1026[74]);
SetC(@out_1013, "scored", ((V)(1D)), ref _ic1026[75]);
SetC(@out_1013, "swish", ((V)(((!(Truthy(GetC(b_1009, "rim", ref _ic1026[76]))) && !(Truthy(GetC(b_1009, "board", ref _ic1026[77])))) ? 1D : 0D))), ref _ic1026[78]);
SetC(@out_1013, "tScore", t_1012, ref _ic1026[79]);
PushC(GetC(@out_1013, "ev", ref _ic1026[80]), ref _mc1032[62], Arr(t_1012, ((V)("basket"))));
}
if (LtN(GetC(b_1009, "y", ref _ic1026[81]), BR_43)) {
SetC(b_1009, "y", ((V)(BR_43)), ref _ic1026[82]);
if ((System.Math.Abs(ToNum(GetC(b_1009, "vy", ref _ic1026[83]))) > 1.2)) {
IncM(b_1009, "bounces", 1D, false);
PushC(GetC(@out_1013, "ev", ref _ic1026[84]), ref _mc1032[63], Arr(t_1012, ((V)("ground"))));
if (LtN(GetC(@out_1013, "tGround", ref _ic1026[85]), 0D)) {
SetC(@out_1013, "tGround", t_1012, ref _ic1026[86]);
}
}
SetC(b_1009, "vy", ((V)(((-ToNum(GetC(b_1009, "vy", ref _ic1026[87]))) * 0.55))), ref _ic1026[88]);
OpSetC(b_1009, "vx", 2, ((V)(0.8)), ref _ic1026[89]);
OpSetC(b_1009, "vz", 2, ((V)(0.8)), ref _ic1026[90]);
if ((System.Math.Abs(ToNum(GetC(b_1009, "vy", ref _ic1026[91]))) < 0.6)) {
SetC(b_1009, "vy", ((V)(0D)), ref _ic1026[92]);
}
}
return default;
}, 5, "stepB", false);
sim_93 = Fn((V _self1034, int _argc1035, V v_1041, V ph_1042, V tL_1043, V quick_1044, V[] _rest1036) => {
MC[] _mc1053 = _mc;
IC[] _ic1052 = _ic;
double ct_1045 = 0;
V b_1046 = default;
V @out_1047 = default;
double n_1048 = 0;
if (_self1034.IsNullish) _self1034 = GlobalV;
ct_1045 = FdLibm.Cos(TH_59);
b_1046 = Lit(ref _sh[112], _ln[112], GetI(REL_68, 0), GetI(REL_68, 1), GetI(REL_68, 2), ((V)(((FdLibm.Sin(ToNum(ph_1042)) * ToNum(v_1041)) * ct_1045))), ((V)(((FdLibm.Cos(ToNum(ph_1042)) * ToNum(v_1041)) * ct_1045))), ((V)((ToNum(v_1041) * FdLibm.Sin(TH_59)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1047 = Lit(ref _sh[113], _ln[113], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), tL_1043);
n_1048 = Round((LIFE_63 / DT_62));
{
double i_1049 = 0;
i_1049 = 0D;
while (true) {
if (!((i_1049 <= n_1048))) break;
double t_1051 = 0;
t_1051 = (i_1049 * DT_62);
PushC(GetC(@out_1047, "pos", ref _ic1052[96]), ref _mc1053[64], Arr(GetC(b_1046, "x", ref _ic1052[93]), GetC(b_1046, "y", ref _ic1052[94]), GetC(b_1046, "z", ref _ic1052[95])));
Call(stepB_92, V.Undef, b_1046, ((V)(DT_62)), Call(hxAt_77, V.Undef, Add(tL_1043, ((V)((t_1051 * 1000D))))), ((V)(t_1051)), @out_1047);
if (Truthy((quick_1044 is var _t1056 && !Truthy(_t1056) ? _t1056 : ((GetC(@out_1047, "scored", ref _ic1052[97]) is var _t1054 && Truthy(_t1054) ? _t1054 : (GeN(GetC(@out_1047, "tGround", ref _ic1052[98]), 0D) ? V.True : V.False)) is var _t1055 && Truthy(_t1055) ? _t1055 : ((t_1051 > 2.4) ? V.True : V.False))))) {
break;
}
i_1049++;
}
}
return @out_1047;
return default;
}, 4, "sim", false);
aimAt_94 = Fn((V _self1057, int _argc1058, V d_1064, V tL_1065, V _a1062, V _a1063, V[] _rest1059) => {
double ct_1066 = 0;
double dy_1067 = 0;
V X_1068 = default;
V v_1069 = default;
V ph_1070 = default;
if (_self1057.IsNullish) _self1057 = GlobalV;
ct_1066 = FdLibm.Cos(TH_59);
dy_1067 = (RY_46 - ToNum(GetI(REL_68, 1)));
X_1068 = Add(Call(hxAt_77, V.Undef, tL_1065), d_1064);
v_1069 = vMid_71;
ph_1070 = PH0_70;
{
double i_1071 = 0;
i_1071 = 0D;
while (true) {
if (!((i_1071 < 3D))) break;
double dx_1073 = 0;
double dz_1074 = 0;
double L_1075 = 0;
dx_1073 = (ToNum(X_1068) - ToNum(GetI(REL_68, 0)));
dz_1074 = ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2)));
L_1075 = Hypot(dx_1073, dz_1074);
ph_1070 = ((V)(FdLibm.Atan2(dx_1073, dz_1074)));
v_1069 = ((V)(System.Math.Sqrt((((G_42 * L_1075) * L_1075) / (((2D * ct_1066) * ct_1066) * ((L_1075 * FdLibm.Tan(TH_59)) - dy_1067))))));
X_1068 = Add(Call(hxAt_77, V.Undef, Add(tL_1065, ((V)(((L_1075 / (ToNum(v_1069) * ct_1066)) * 1000D))))), d_1064);
i_1071++;
}
}
return Lit(ref _sh[114], _ln[114], v_1069, ph_1070);
return default;
}, 2, "aimAt", false);
mkBall_111 = Fn((V _self1076, int _argc1077, V layer_1083, V _a1080, V _a1081, V _a1082, V[] _rest1078) => {
V g_1084 = default;
V sh_1085 = default;
V b_1086 = default;
V sm_1087 = default;
V hl_1088 = default;
V fl_1089 = default;
if (_self1076.IsNullish) _self1076 = GlobalV;
g_1084 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1083 is var _t1090 && Truthy(_t1090) ? _t1090 : slotH_86));
sh_1085 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[115], _ln[115], ((V)("#2a2034")), ((V)(0.18))), shG_80);
b_1086 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[116], _ln[116], ((V)(10D)), ((V)("url(#ygBall)"))), g_1084);
sm_1087 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1084);
hl_1088 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[118], _ln[118], ((V)("#ffffff")), ((V)(0.35))), g_1084);
fl_1089 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[119], _ln[119], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1084);
return Lit(ref _sh[120], _ln[120], g_1084, sh_1085, b_1086, sm_1087, hl_1088, fl_1089, GetI(HOLD_67, 0), GetI(HOLD_67, 1), GetI(HOLD_67, 2), ((V)(0D)), tNow_107, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_112 = Fn((V _self1091, int _argc1092, V o_1098, V t_1099, V _a1096, V _a1097, V[] _rest1093) => {
MC[] _mc1108 = _mc;
IC[] _ic1107 = _ic;
Tup s_1100 = default;
double r_1101 = 0;
V sp_1102 = default;
double c_1103 = 0;
double sn_1104 = 0;
Tup g0_1105 = default;
V hgt_1106 = default;
if (_self1091.IsNullish) _self1091 = GlobalV;
s_1100 = CallT(P_56, V.Undef, GetC(o_1098, "x", ref _ic1107[99]), GetC(o_1098, "y", ref _ic1107[100]), GetC(o_1098, "z", ref _ic1107[101]));
r_1101 = ((BR_43 * ToNum(s_1100.Get(2))) * ToNum((GetC(o_1098, "pop", ref _ic1107[103]).IsNullish ? ((V)(1D)) : GetC(o_1098, "pop", ref _ic1107[102]))));
InvokeC(GetC(o_1098, "b", ref _ic1107[104]), "setAttribute", ref _mc1108[65], ((V)("cx")), Call(r2_20, V.Undef, s_1100.Get(0)));
InvokeC(GetC(o_1098, "b", ref _ic1107[105]), "setAttribute", ref _mc1108[66], ((V)("cy")), Call(r2_20, V.Undef, s_1100.Get(1)));
InvokeC(GetC(o_1098, "b", ref _ic1107[106]), "setAttribute", ref _mc1108[67], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1101))));
sp_1102 = GetC(o_1098, "spin", ref _ic1107[107]);
c_1103 = FdLibm.Cos(ToNum(sp_1102));
sn_1104 = FdLibm.Sin(ToNum(sp_1102));
InvokeC(GetC(o_1098, "sm", ref _ic1107[108]), "setAttribute", ref _mc1108[68], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1100.Get(0)) - (r_1101 * c_1103)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1100.Get(1)) - (r_1101 * sn_1104)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1100.Get(0), ((V)((r_1101 * c_1103)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1100.Get(1), ((V)((r_1101 * sn_1104)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1100.Get(0), ((V)((r_1101 * sn_1104)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1100.Get(1)) - (r_1101 * c_1103)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1100.Get(0)) - ((r_1101 * 0.25) * c_1103)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1100.Get(1)) - ((r_1101 * 0.25) * sn_1104)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1100.Get(0)) - (r_1101 * sn_1104)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1100.Get(1), ((V)((r_1101 * c_1103)))))).End())));
InvokeC(GetC(o_1098, "hl", ref _ic1107[109]), "setAttribute", ref _mc1108[69], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1100.Get(0)) - (r_1101 * 0.35))))));
InvokeC(GetC(o_1098, "hl", ref _ic1107[110]), "setAttribute", ref _mc1108[70], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1100.Get(1)) - (r_1101 * 0.4))))));
InvokeC(GetC(o_1098, "hl", ref _ic1107[111]), "setAttribute", ref _mc1108[71], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1101 * 0.4)))));
InvokeC(GetC(o_1098, "hl", ref _ic1107[112]), "setAttribute", ref _mc1108[72], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1101 * 0.25)))));
InvokeC(GetC(o_1098, "fl", ref _ic1107[113]), "setAttribute", ref _mc1108[73], ((V)("cx")), Call(r2_20, V.Undef, s_1100.Get(0)));
InvokeC(GetC(o_1098, "fl", ref _ic1107[114]), "setAttribute", ref _mc1108[74], ((V)("cy")), Call(r2_20, V.Undef, s_1100.Get(1)));
InvokeC(GetC(o_1098, "fl", ref _ic1107[115]), "setAttribute", ref _mc1108[75], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1101 + 2D)))));
InvokeC(GetC(o_1098, "fl", ref _ic1107[117]), "setAttribute", ref _mc1108[76], ((V)("opacity")), ((V)((Truthy(GetC(o_1098, "fire", ref _ic1107[116])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1099) / 60D)))) : 0D))));
g0_1105 = CallT(P_56, V.Undef, GetC(o_1098, "x", ref _ic1107[118]), ((V)(0D)), GetC(o_1098, "z", ref _ic1107[119]));
hgt_1106 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1098, "y", ref _ic1107[120])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1098, "sh", ref _ic1107[122]), "setAttribute", ref _mc1108[77], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1105.Get(0), ((V)((ToNum(GetC(o_1098, "y", ref _ic1107[121])) * 3D))))));
InvokeC(GetC(o_1098, "sh", ref _ic1107[123]), "setAttribute", ref _mc1108[78], ((V)("cy")), Call(r2_20, V.Undef, g0_1105.Get(1)));
InvokeC(GetC(o_1098, "sh", ref _ic1107[124]), "setAttribute", ref _mc1108[79], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1105.Get(2))) * 1.1) * ToNum(hgt_1106))))));
InvokeC(GetC(o_1098, "sh", ref _ic1107[125]), "setAttribute", ref _mc1108[80], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1105.Get(2))) * 0.3) * ToNum(hgt_1106))))));
InvokeC(GetC(o_1098, "sh", ref _ic1107[126]), "setAttribute", ref _mc1108[81], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1106))))));
return default;
}, 2, "drawBall", false);
slideTarget_116 = Fn((V _self1109, int _argc1110, V t_1116, V _a1113, V _a1114, V _a1115, V[] _rest1111) => {
IC[] _ic1118 = _ic;
V dt_1117 = default;
if (_self1109.IsNullish) _self1109 = GlobalV;
if (GtN(GetC(tg_113, "stop", ref _ic1118[127]), 0D)) {
if (Lt(t_1116, GetC(tg_113, "stop", ref _ic1118[128]))) {
SetC(tg_113, "lt", t_1116, ref _ic1118[129]);
return default;
}
SetC(tg_113, "stop", ((V)(0D)), ref _ic1118[130]);
}
dt_1117 = (LtN(GetC(tg_113, "lt", ref _ic1118[132]), 0D) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)(((ToNum(t_1116) - ToNum(GetC(tg_113, "lt", ref _ic1118[131]))) / 1000D))), ((V)(0D)), ((V)(0.1))));
SetC(tg_113, "lt", t_1116, ref _ic1118[133]);
OpSetC(tg_113, "u", 0, ((V)(((ToNum(GetC(tg_113, "dir", ref _ic1118[134])) * ToNum(Call(TV_115, V.Undef))) * ToNum(dt_1117)))), ref _ic1118[135]);
if (GtN(GetC(tg_113, "u", ref _ic1118[136]), TA_114)) {
SetC(tg_113, "u", ((V)(((2D * TA_114) - ToNum(GetC(tg_113, "u", ref _ic1118[137]))))), ref _ic1118[138]);
SetC(tg_113, "dir", ((V)((-1D))), ref _ic1118[139]);
} else {
if (LtN(GetC(tg_113, "u", ref _ic1118[140]), (-TA_114))) {
SetC(tg_113, "u", ((V)((((-2D) * TA_114) - ToNum(GetC(tg_113, "u", ref _ic1118[141]))))), ref _ic1118[142]);
SetC(tg_113, "dir", ((V)(1D)), ref _ic1118[143]);
}
}
return default;
}, 1, "slideTarget", false);
judge_117 = Fn((V _self1119, int _argc1120, V t_1126, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
IC[] _ic1130 = _ic;
V was_1127 = default;
V A1_1128 = default;
V S1_1129 = default;
if (_self1119.IsNullish) _self1119 = GlobalV;
was_1127 = GetC(tg_113, "ok", ref _ic1130[144]);
SetC(tg_113, "ok", ((V)(0D)), ref _ic1130[145]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1130[146]);
if (Truthy((((((!(Truthy(held_100)) ? V.True : V.False) is var _t1131 && Truthy(_t1131) ? _t1131 : thr_108) is var _t1132 && Truthy(_t1132) ? _t1132 : mv_133) is var _t1133 && Truthy(_t1133) ? _t1133 : wantMove_132) is var _t1134 && Truthy(_t1134) ? _t1134 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1130[147]))) ? V.True : V.False)))) {
return default;
}
SetC(tg_113, "d", GetC(tg_113, "u", ref _ic1130[148]), ref _ic1130[149]);
SetC(tg_113, "tL", Add(t_1126, ((V)(THROW_60))), ref _ic1130[150]);
if ((System.Math.Abs(ToNum(GetC(tg_113, "d", ref _ic1130[151]))) > 0.5)) {
return default;
}
A1_1128 = Call(aimAt_94, V.Undef, GetC(tg_113, "d", ref _ic1130[152]), GetC(tg_113, "tL", ref _ic1130[153]));
S1_1129 = Call(sim_93, V.Undef, GetC(A1_1128, "v", ref _ic1130[154]), GetC(A1_1128, "ph", ref _ic1130[155]), GetC(tg_113, "tL", ref _ic1130[156]), (true ? V.True : V.False));
SetC(tg_113, "ok", ((V)((Truthy((GetC(S1_1129, "scored", ref _ic1130[157]) is var _t1136 && !Truthy(_t1136) ? _t1136 : (GetC(S1_1129, "swish", ref _ic1130[158]) is var _t1135 && Truthy(_t1135) ? _t1135 : was_1127))) ? 1D : 0D))), ref _ic1130[159]);
return default;
}, 1, "judge", false);
drawTarget_122 = Fn((V _self1137, int _argc1138, V t_1144, V _a1141, V _a1142, V _a1143, V[] _rest1139) => {
MC[] _mc1150 = _mc;
IC[] _ic1151 = _ic;
Tup c_1145 = default;
V stop_1146 = default;
double r_1147 = 0;
double pop_1148 = 0;
V ready_1149 = default;
if (_self1137.IsNullish) _self1137 = GlobalV;
if (Truthy(mv_133)) {
InvokeC(YG_16, "set", ref _mc1150[82], tgG_118, ((V)("visibility")), ((V)("hidden")));
return default;
}
c_1145 = CallT(P_56, V.Undef, Add(hx_87, GetC(tg_113, "u", ref _ic1151[160])), ((V)(RY_46)), ((V)(RZ_47)));
stop_1146 = (GtN(GetC(tg_113, "stop", ref _ic1151[161]), 0D) ? V.True : V.False);
r_1147 = ((RR_44 * ToNum(c_1145.Get(2))) + 4D);
pop_1148 = (Truthy(stop_1146) ? (1D + (0.4 * Max(0D, (1D - ((ToNum(t_1144) - ToNum(GetC(tg_113, "st", ref _ic1151[162]))) / 160D))))) : 1D);
ready_1149 = ((held_100 is var _t1152 && !Truthy(_t1152) ? _t1152 : (!(Truthy(thr_108)) ? V.True : V.False)) is var _t1153 && !Truthy(_t1153) ? _t1153 : (!(Truthy(wantMove_132)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc1150[83], tgG_118, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc1150[84], tgG_118, ((V)("opacity")), ((V)((Truthy((stop_1146 is var _t1154 && Truthy(_t1154) ? _t1154 : ready_1149)) ? 1D : 0.45))));
InvokeC(YG_16, "set", ref _mc1150[85], tgG_118, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, c_1145.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_1145.Get(1)) - r_1147) - 2D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((r_1147 * pop_1148))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc1150[86], tRed_119, ((V)("visibility")), ((V)(((!(Truthy(stop_1146)) && !(Truthy(GetC(tg_113, "ok", ref _ic1151[163])))) ? "visible" : "hidden"))));
InvokeC(YG_16, "set", ref _mc1150[87], tGreen_120, ((V)("visibility")), ((V)((Truthy(((!(Truthy(stop_1146)) ? V.True : V.False) is var _t1155 && !Truthy(_t1155) ? _t1155 : GetC(tg_113, "ok", ref _ic1151[164]))) ? "visible" : "hidden"))));
InvokeC(YG_16, "set", ref _mc1150[88], tGold_121, ((V)("visibility")), ((V)((Truthy(stop_1146) ? "visible" : "hidden"))));
return default;
}, 1, "drawTarget", false);
shoot_123 = Fn((V _self1156, int _argc1157, V _a1159, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
MC[] _mc1172 = _mc;
IC[] _ic1171 = _ic;
V d_1163 = default;
V tL_1164 = default;
V A1_1165 = default;
V S1_1166 = default;
V hit_1167 = default;
if (_self1156.IsNullish) _self1156 = GlobalV;
if (Truthy(((((!(Truthy(held_100)) ? V.True : V.False) is var _t1168 && Truthy(_t1168) ? _t1168 : thr_108) is var _t1169 && Truthy(_t1169) ? _t1169 : mv_133) is var _t1170 && Truthy(_t1170) ? _t1170 : wantMove_132))) {
return default;
}
d_1163 = (GtN(GetC(tg_113, "tL", ref _ic1171[167]), 0D) ? GetC(tg_113, "d", ref _ic1171[165]) : GetC(tg_113, "u", ref _ic1171[166]));
tL_1164 = (GtN(GetC(tg_113, "tL", ref _ic1171[169]), 0D) ? GetC(tg_113, "tL", ref _ic1171[168]) : Add(tNow_107, ((V)(THROW_60))));
A1_1165 = Call(aimAt_94, V.Undef, d_1163, tL_1164);
thr_108 = Lit(ref _sh[121], _ln[121], tNow_107, tL_1164, ((V)(READY_61)), Call(cl_18, V.Undef, ((V)((ToNum(d_1163) * 1.5))), ((V)((-1D))), ((V)(1D))), Call(sim_93, V.Undef, GetC(A1_1165, "v", ref _ic1171[170]), GetC(A1_1165, "ph", ref _ic1171[171]), tL_1164), Arr(GetC(held_100, "x", ref _ic1171[172]), GetC(held_100, "y", ref _ic1171[173]), GetC(held_100, "z", ref _ic1171[174])));
SetC(tg_113, "ok", ((V)(0D)), ref _ic1171[175]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1171[176]);
InvokeC(SFX_21, "whoosh", ref _mc1172[89]);
S1_1166 = GetC(thr_108, "S", ref _ic1171[177]);
hit_1167 = (Truthy(GetLen(GetC(S1_1166, "ev", ref _ic1171[179]))) ? GetI(GetI(GetC(S1_1166, "ev", ref _ic1171[178]), 0), 0) : ((V)(1.6)));
SetC(tg_113, "u", d_1163, ref _ic1171[180]);
SetC(tg_113, "stop", Add(Add(tL_1164, ((V)((1000D * Min(ToNum((Truthy(GetC(S1_1166, "scored", ref _ic1171[182])) ? GetC(S1_1166, "tScore", ref _ic1171[181]) : hit_1167)), 1.6))))), ((V)(150D))), ref _ic1171[183]);
SetC(tg_113, "st", tNow_107, ref _ic1171[184]);
return default;
}, 0, "shoot", false);
launch_124 = Fn((V _self1173, int _argc1174, V _a1176, V _a1177, V _a1178, V _a1179, V[] _rest1175) => {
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
PushC(balls_99, ref _mc1182[90], b_1180);
lastThrow_109 = Lit(ref _sh[122], _ln[122], GetC(thr_108, "tL", ref _ic1181[192]), GetC(thr_108, "k", ref _ic1181[193]));
thr_108 = V.Null;
nextAt_101 = Max(ToNum(Add(tNow_107, ((V)(640D)))), ToNum(GetC(tg_113, "stop", ref _ic1181[194])));
return default;
}, 0, "launch", false);
basket_125 = Fn((V _self1183, int _argc1184, V b_1190, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
MC[] _mc1195 = _mc;
IC[] _ic1194 = _ic;
V sw_1191 = default;
double pts_1192 = 0;
Tup c_1193 = default;
if (_self1183.IsNullish) _self1183 = GlobalV;
made_106++;
if ((++atSpot_131 >= 3D)) {
wantMove_132 = (true ? V.True : V.False);
}
sw_1191 = GetC(GetC(b_1190, "S", ref _ic1194[195]), "swish", ref _ic1194[196]);
streak_102++;
if (((streak_102 >= 3D) && !(NumTruthy(fire_103)))) {
fire_103 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1195[91]);
}
pts_1192 = ((Truthy(sw_1191) ? 3D : 2D) * (NumTruthy(fire_103) ? 2D : 1D));
c_1193 = CallT(P_56, V.Undef, hx_87, ((V)(RY_46)), ((V)(RZ_47)));
Invoke(ctx_37, "add", ((V)(pts_1192)), c_1193.Get(0), ((V)((ToNum(c_1193.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1191) ? "Swish! +" : "+")).N(pts_1192).End())), ((V)((Truthy(sw_1191) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_1193.Get(0), Add(c_1193.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[123], _ln[123], ((V)(120D)), ((V)(0.9))));
netSw_88 = 1D;
netAt_89 = tNow_107;
cheerT_104 = tNow_107;
InvokeC(SFX_21, "swish", ref _mc1195[92]);
Call(GV("setTimeout", ref _ic1194[199]), V.Undef, GetC(SFX_21, "score", ref _ic1194[198]), ((V)(80D)));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1194[200]) is var _t1196 && !Truthy(_t1196) ? _t1196 : GetC(ctx_37, "playing", ref _ic1194[201])))) {
InvokeC(ctx_37, "addTime", ref _mc1195[93], ((V)(10D)));
InvokeC(ctx_37, "toast", ref _mc1195[94], ((V)("+10s")), ((V)((ToNum(W_39) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_126 = Fn((V _self1197, int _argc1198, V _a1200, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
MC[] _mc1204 = _mc;
if (_self1197.IsNullish) _self1197 = GlobalV;
missT_105 = tNow_107;
if (NumTruthy(streak_102)) {
streak_102 = 0D;
if (NumTruthy(fire_103)) {
fire_103 = 0D;
InvokeC(ctx_37, "toast", ref _mc1204[95], ((V)("Fire out")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_127 = Fn((V _self1205, int _argc1206, V _a1208, V _a1209, V _a1210, V _a1211, V[] _rest1207) => {
MC[] _mc1222 = _mc;
IC[] _ic1223 = _ic;
V busyTo_1212 = default;
if (_self1205.IsNullish) _self1205 = GlobalV;
busyTo_1212 = Add(InvokeSpread(GV("Math", ref _ic1223[204]), "max", new ArrBuilder().Add(Add(Add(tNow_107, ((V)(THROW_60))), ((V)(2400D)))).Spread(InvokeC(balls_99, "map", ref _mc1222[96], Fn((V _arrowThis1220, int _argc1213, V b_1219, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
IC[] _ic1221 = _ic;
return Add(GetC(b_1219, "tl", ref _ic1221[202]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_108) ? Add(GetC(thr_108, "tL", ref _ic1223[203]), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1223[205]), 20D) && SEqN(GetC(M_76, "t1", ref _ic1223[206]), double.PositiveInfinity)) && !(Truthy(GetC(api_140, "_still", ref _ic1223[207]))))) {
SetC(M_76, "t1", busyTo_1212, ref _ic1223[208]);
Call(GV("setTimeout", ref _ic1223[213]), V.Undef, Fn((V _arrowThis1239, int _argc1233, V _a1235, V _a1236, V _a1237, V _a1238, V[] _rest1234) => {
MC[] _mc1241 = _mc;
IC[] _ic1240 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1240[211]))) {
InvokeC(ctx_37, "toast", ref _mc1241[98], ((V)("The hoop moves! Keep shooting")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_76, "t1", ref _ic1223[212])) - ToNum(tNow_107))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1223[214]), 50D) && LtN(GetC(M_76, "t1", ref _ic1223[215]), double.PositiveInfinity)) && SEqN(GetC(M_76, "t2", ref _ic1223[216]), double.PositiveInfinity))) {
SetC(M_76, "t2", ((V)(Max(ToNum(busyTo_1212), ToNum(Add(GetC(M_76, "t1", ref _ic1223[217]), ((V)(1500D))))))), ref _ic1223[218]);
}
return default;
}, 0, "schedule", false);
redraw_134 = Fn((V _self1242, int _argc1243, V lo_1249, V _a1246, V _a1247, V _a1248, V[] _rest1244) => {
IC[] _ic1250 = _ic;
if (_self1242.IsNullish) _self1242 = GlobalV;
SetC(court_78, "innerHTML", ((V)("")), ref _ic1250[219]);
Call(drawCourt_79, V.Undef, court_78, lo_1249);
return default;
}, 1, "redraw", false);
startMove_135 = Fn((V _self1251, int _argc1252, V t_1258, V _a1255, V _a1256, V _a1257, V[] _rest1253) => {
MC[] _mc1276 = _mc;
IC[] _ic1277 = _ic;
double to_1259 = 0;
V a1_1260 = default;
V d1_1261 = default;
if (_self1251.IsNullish) _self1251 = GlobalV;
to_1259 = ((spot_130 + 1D) % ToNum(GetLen(SPOTS_128)));
{ V _t1262 = GetIdx(SPOTS_128, to_1259);
{ V _t1263 = ListOf(_t1262);
{ V _t1264 = GetIdx(_t1263, 0D);
a1_1260 = _t1264; }
{ V _t1265 = GetIdx(_t1263, 1D);
d1_1261 = _t1265; }
} }
InvokeC(balls_99, "forEach", ref _mc1276[101], Fn((V _arrowThis1273, int _argc1266, V b_1272, V _a1269, V _a1270, V _a1271, V[] _rest1267) => {
MC[] _mc1275 = _mc;
IC[] _ic1274 = _ic;
InvokeC(GetC(b_1272, "g", ref _ic1274[220]), "remove", ref _mc1275[99]);
InvokeC(GetC(b_1272, "sh", ref _ic1274[221]), "remove", ref _mc1275[100]);
return default;
}, 1, "", true));
balls_99 = Arr();
mv_133 = Lit(ref _sh[124], _ln[124], t_1258, GetC(V_53, "a", ref _ic1277[222]), GetC(V_53, "d", ref _ic1277[223]), a1_1260, d1_1261, ((V)(Sign((ToNum(a1_1260) - ToNum(GetC(V_53, "a", ref _ic1277[224])))))), ((V)(H1278(ToNum(GetC(V_53, "a", ref _ic1277[225])), ToNum(a1_1260)))), ((V)(0D)));
spot_130 = to_1259;
atSpot_131 = 0D;
wantMove_132 = (false ? V.True : V.False);
SetC(tg_113, "stop", ((V)(0D)), ref _ic1277[226]);
InvokeC(GetC(court_78, "classList", ref _ic1277[227]), "add", ref _mc1276[102], ((V)("yg-cam")));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1277[228]) is var _t1281 && !Truthy(_t1281) ? _t1281 : GetC(ctx_37, "playing", ref _ic1277[229])))) {
InvokeC(ctx_37, "addTime", ref _mc1276[103], ((V)((ToNum(GetC(mv_133, "ms", ref _ic1277[230])) / 1000D))));
}
InvokeC(ctx_37, "toast", ref _mc1276[104], ((V)("New spot!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_136 = Fn((V _self1282, int _argc1283, V t_1289, V _a1286, V _a1287, V _a1288, V[] _rest1284) => {
MC[] _mc1293 = _mc;
IC[] _ic1292 = _ic;
V u_1290 = default;
V e_1291 = default;
if (_self1282.IsNullish) _self1282 = GlobalV;
if (!(Truthy(mv_133))) {
return default;
}
u_1290 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1289) - ToNum(GetC(mv_133, "t0", ref _ic1292[231]))) / ToNum(GetC(mv_133, "ms", ref _ic1292[232]))))), ((V)(0D)), ((V)(1D)));
e_1291 = Call(SM_64, V.Undef, u_1290);
Call(setView_72, V.Undef, Call(lerp_19, V.Undef, GetC(mv_133, "a0", ref _ic1292[233]), GetC(mv_133, "a1", ref _ic1292[234]), e_1291), Call(lerp_19, V.Undef, GetC(mv_133, "d0", ref _ic1292[235]), GetC(mv_133, "d1", ref _ic1292[236]), e_1291));
lastHx_90 = V.Null;
if (GeN(u_1290, 1D)) {
mv_133 = V.Null;
InvokeC(GetC(court_78, "classList", ref _ic1292[237]), "remove", ref _mc1293[105], ((V)("yg-cam")));
Call(redraw_134, V.Undef, (false ? V.True : V.False));
} else {
Call(redraw_134, V.Undef, (!(!(Truthy(GetC(YG_16, "camLite", ref _ic1292[238])))) ? V.True : V.False));
}
return default;
}, 1, "stepMove", false);
goSpot_137 = Fn((V _self1294, int _argc1295, V i_1301, V _a1298, V _a1299, V _a1300, V[] _rest1296) => {
MC[] _mc1305 = _mc;
IC[] _ic1304 = _ic;
V a_1302 = default;
V d_1303 = default;
if (_self1294.IsNullish) _self1294 = GlobalV;
if (Truthy(mv_133)) {
mv_133 = V.Null;
InvokeC(GetC(court_78, "classList", ref _ic1304[239]), "remove", ref _mc1305[106], ((V)("yg-cam")));
}
spot_130 = (ToNum(i_1301) % ToNum(GetLen(SPOTS_128)));
atSpot_131 = 0D;
wantMove_132 = (false ? V.True : V.False);
{ V _t1306 = GetIdx(SPOTS_128, spot_130);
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
Call(redraw_134, V.Undef, (false ? V.True : V.False));
return default;
}, 1, "goSpot", false);
poseMe_138 = Fn((V _self1311, int _argc1312, V t_1318, V _a1315, V _a1316, V _a1317, V[] _rest1313) => {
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
k_1333 = (Truthy(mv_133) ? 0D : READY_61);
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
InvokeC(me_96, "pose", ref _mc1340[107], E_1319);
yw_1322 = (((180D - ((ToNum(Add(PH0_70, GetC(V_53, "a", ref _ic1326[278]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1318) / 900D)) * 4D)) + (ToNum(GetC(E_1319, "tilt", ref _ic1326[279])) * 0.6));
if (Truthy(mv_133)) {
V u_1341 = default;
double w_1342 = 0;
u_1341 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1318) - ToNum(GetC(mv_133, "t0", ref _ic1326[280]))) / ToNum(GetC(mv_133, "ms", ref _ic1326[281]))))), ((V)(0D)), ((V)(1D)));
w_1342 = FdLibm.Sin((System.Math.PI * ToNum(u_1341)));
yw_1322 = (yw_1322 - ((ToNum(GetC(mv_133, "dir", ref _ic1326[282])) * 72D) * w_1342));
InvokeC(me_96, "walk", ref _mc1340[108], ((V)((ToNum(t_1318) - ToNum((GetC(mv_133, "lt", ref _ic1326[283]) is var _t1343 && Truthy(_t1343) ? _t1343 : t_1318))))), ((V)((0.4 + (0.6 * w_1342)))), ((V)(0D)));
SetC(mv_133, "lt", t_1318, ref _ic1326[284]);
}
InvokeC(me_96, "yaw", ref _mc1340[109], ((V)(yw_1322)));
return default;
}, 1, "poseMe", false);
pawsAt_139 = FnTup((V _self1344, int _argc1345, V _a1347, V _a1348, V _a1349, V _a1350, V[] _rest1346) => {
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
P0_41 = InvokeC(YG_16, "cam", ref _mc1369[110], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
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
if (Truthy((GetC(api_140, "_still", ref _ic1429[306]) is var _t1430 && Truthy(_t1430) ? _t1430 : (Le(t_1425, GetC(M_76, "t1", ref _ic1429[307])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1427 = (AMP_73 * Min(1D, ((ToNum(t_1425) - ToNum(GetC(M_76, "t1", ref _ic1429[308]))) / 1500D)));
ph_1428 = (Le(t_1425, GetC(M_76, "t2", ref _ic1429[313])) ? (((ToNum(t_1425) - ToNum(GetC(M_76, "t1", ref _ic1429[309]))) / 1000D) * W1_74) : ((((ToNum(GetC(M_76, "t2", ref _ic1429[310])) - ToNum(GetC(M_76, "t1", ref _ic1429[311]))) / 1000D) * W1_74) + (((ToNum(t_1425) - ToNum(GetC(M_76, "t2", ref _ic1429[312]))) / 1000D) * W2_75)));
return ((V)((FdLibm.Sin(ph_1428) * a_1427)));
return default;
}, 1, "", true);
court_78 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[130], _ln[130], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1403[314]), "insertBefore", ref _mc1369[111], court_78, bg_38);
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
SetC(d_1431, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1403[315]);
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
me_96 = InvokeC(ctx_37, "creature", ref _mc1369[112], GetC(ctx_37, "playerKey", ref _ic1403[319]), Lit(ref _sh[131], _ln[131], ((V)(180D))));
f0_97 = CallT(P_56, V.Undef, ((V)(PX_58)), ((V)(0D)), ((V)((0.25 + FZ_57))));
InvokeC(me_96, "set", ref _mc1369[113], f0_97.Get(0), f0_97.Get(1), ((V)((1.12 * ToNum(f0_97.Get(2))))));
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
tGold_121 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[136], _ln[136], ((V)("hidden"))), tgG_118);
InvokeC(Arr(Arr(tRed_119, ((V)("#e8332e"))), Arr(tGreen_120, ((V)("#2fbf5c"))), Arr(tGold_121, ((V)("#ffb800")))), "forEach", ref _mc1369[115], Fn((V _arrowThis1466, int _argc1455, V _a1457, V _a1458, V _a1459, V _a1460, V[] _rest1456) => {
MC[] _mc1479 = _mc;
V g_1463 = default;
V red_1465 = default;
{ V _t1461 = ListOf(_a1457);
{ V _t1462 = GetIdx(_t1461, 0D);
g_1463 = _t1462; }
{ V _t1464 = GetIdx(_t1461, 1D);
red_1465 = _t1464; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[137], _ln[137], ((V)(1D)), red_1465, ((V)("#3d1268")), ((V)(0.14))), g_1463);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_1465), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_1465)), "forEach", ref _mc1479[114], Fn((V _arrowThis1478, int _argc1467, V _a1469, V _a1470, V _a1471, V _a1472, V[] _rest1468) => {
V q_1475 = default;
V c_1477 = default;
{ V _t1473 = ListOf(_a1469);
{ V _t1474 = GetIdx(_t1473, 0D);
q_1475 = _t1474; }
{ V _t1476 = GetIdx(_t1473, 1D);
c_1477 = _t1476; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[138], _ln[138], q_1475, c_1477), g_1463);
}, 1, "", true));
return default;
}, 1, "", true));
SPOTS_128 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_52))), Arr(((V)(32D)), ((V)(D0_52))), Arr(((V)(52D)), ((V)((D0_52 - 0.1)))), Arr(((V)(0D)), ((V)((D0_52 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_52 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_52)))), "map", ref _mc1369[116], FnTup((V _arrowThis1491, int _argc1480, V _a1482, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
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
moveMs_129 = Fn((V _arrowThis1498, int _argc1492, V a0_1280, V a1_1279, V _a1496, V _a1497, V[] _rest1493) => {
return ((V)(Round((700D + (((14D * System.Math.Abs((ToNum(a1_1279) - ToNum(a0_1280)))) * 180D) / System.Math.PI)))));
}, 2, "", true);
spot_130 = 0D;
atSpot_131 = 0D;
wantMove_132 = (false ? V.True : V.False);
mv_133 = V.Null;
api_140 = NewObj(19).Put("start", Fn((V _self1499, int _argc1500, V _a1502, V _a1503, V _a1504, V _a1505, V[] _rest1501) => {
MC[] _mc1516 = _mc;
IC[] _ic1517 = _ic;
if (_self1499.IsNullish) _self1499 = GlobalV;
Call(goSpot_137, V.Undef, ((V)(0D)));
if (!(Truthy(held_100))) {
held_100 = Call(mkBall_111, V.Undef);
}
InvokeC(balls_99, "forEach", ref _mc1516[119], Fn((V _arrowThis1513, int _argc1506, V b_1512, V _a1509, V _a1510, V _a1511, V[] _rest1507) => {
MC[] _mc1515 = _mc;
IC[] _ic1514 = _ic;
InvokeC(GetC(b_1512, "g", ref _ic1514[322]), "remove", ref _mc1515[117]);
InvokeC(GetC(b_1512, "sh", ref _ic1514[323]), "remove", ref _mc1515[118]);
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
if (Truthy((mv_133 is var _t1526 && Truthy(_t1526) ? _t1526 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1525[332]))) ? V.True : V.False)))) {
return default;
}
Call(shoot_123, V.Undef);
return default;
}, 0, "down", false)).Put("key", Fn((V _self1527, int _argc1528, V k_1534, V dn_1535, V _a1532, V _a1533, V[] _rest1529) => {
IC[] _ic1537 = _ic;
if (_self1527.IsNullish) _self1527 = GlobalV;
if (Truthy((dn_1535 is var _t1536 && !Truthy(_t1536) ? _t1536 : ((SEqS(k_1534, " ") || SEqS(k_1534, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy(GetC(ctx_37, "playing", ref _ic1537[333]))) {
Call(shoot_123, V.Undef);
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_shoot", Fn((V _arrowThis1544, int _argc1538, V _a1540, V _a1541, V _a1542, V _a1543, V[] _rest1539) => {
return Call(shoot_123, V.Undef);
}, 0, "_shoot", true)).Put("_tg", Fn((V _arrowThis1551, int _argc1545, V _a1547, V _a1548, V _a1549, V _a1550, V[] _rest1546) => {
IC[] _ic1552 = _ic;
return Lit(ref _sh[139], _ln[139], Add(hx_87, GetC(tg_113, "u", ref _ic1552[334])), GetC(tg_113, "u", ref _ic1552[335]), GetC(tg_113, "ok", ref _ic1552[336]), GetC(tg_113, "dir", ref _ic1552[337]));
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
return Lit(ref _sh[140], _ln[140], GetC(S1_1572, "scored", ref _ic1573[341]), GetC(S1_1572, "swish", ref _ic1573[342]));
return default;
}, 1, "_sim", true)).Put("_balls", Fn((V _arrowThis1580, int _argc1574, V _a1576, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
MC[] _mc1590 = _mc;
return InvokeC(balls_99, "map", ref _mc1590[120], FnTup((V _arrowThis1588, int _argc1581, V b_1587, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
IC[] _ic1589 = _ic;
return new Tup(GetC(GetC(b_1587, "S", ref _ic1589[343]), "scored", ref _ic1589[344]), GetC(b_1587, "fired", ref _ic1589[345]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_76).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1597, int _argc1591, V _a1593, V _a1594, V _a1595, V _a1596, V[] _rest1592) => {
return ((((!(!(Truthy(held_100))) && !(Truthy(thr_108))) && !(Truthy(mv_133))) && !(Truthy(wantMove_132))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1598, int _argc1599, V _a1601, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
MC[] _mc1605 = _mc;
if (_self1598.IsNullish) _self1598 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc1605[121], Lit(ref _sh[141], _ln[141], ((V)(JsStrBuf.Begin().N(made_106).S(" basket").S(((made_106 == 1D) ? "" : "s")).End()))));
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
InvokeC(court_78, "remove", ref _mc1621[122]);
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1628, int _argc1622, V _a1624, V _a1625, V _a1626, V _a1627, V[] _rest1623) => {
IC[] _ic1629 = _ic;
return Lit(ref _sh[142], _ln[142], ((V)(spot_130)), ((V)(atSpot_131)), GetC(V_53, "a", ref _ic1629[346]), GetC(V_53, "d", ref _ic1629[347]), (!(!(Truthy(mv_133))) ? V.True : V.False), (Truthy(mv_133) ? GetC(mv_133, "ms", ref _ic1629[348]) : ((V)(0D))));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1637, int _argc1630, V i_1636, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
return Call(goSpot_137, V.Undef, i_1636);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1644, int _argc1638, V _a1640, V _a1641, V _a1642, V _a1643, V[] _rest1639) => {
if (!(Truthy(mv_133))) {
Call(startMove_135, V.Undef, tNow_107);
Call(stepMove_136, V.Undef, tNow_107);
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
Call(schedule_127, V.Undef);
if (Truthy(((((wantMove_132 is var _t1661 && !Truthy(_t1661) ? _t1661 : (!(Truthy(mv_133)) ? V.True : V.False)) is var _t1662 && !Truthy(_t1662) ? _t1662 : (!(Truthy(thr_108)) ? V.True : V.False)) is var _t1664 && !Truthy(_t1664) ? _t1664 : GetC(ctx_37, "playing", ref _ic1663[349])) is var _t1675 && !Truthy(_t1675) ? _t1675 : InvokeC(balls_99, "every", ref _mc1674[123], Fn((V _arrowThis1672, int _argc1665, V b_1671, V _a1668, V _a1669, V _a1670, V[] _rest1666) => {
IC[] _ic1673 = _ic;
return (Truthy(GetC(GetC(b_1671, "S", ref _ic1673[354]), "scored", ref _ic1673[355])) ? (Gt(((V)(((ToNum(t_1660) - ToNum(GetC(b_1671, "tl", ref _ic1673[350]))) / 1000D))), Add(GetC(GetC(b_1671, "S", ref _ic1673[351]), "tScore", ref _ic1673[352]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1671, "missed", ref _ic1673[353]));
}, 1, "", true))))) {
Call(startMove_135, V.Undef, t_1660);
}
Call(stepMove_136, V.Undef, t_1660);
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
Call(launch_124, V.Undef);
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
pw_1683 = Call(pawsAt_139, V.Undef);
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
InvokeC(SFX_21, "clang", ref _mc1674[124]);
clangAt_110 = t_1660;
}
} else {
if ((SEqS(e_1691, "board") || SEqS(e_1691, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1674[125]);
} else {
if (SEqS(e_1691, "basket")) {
Call(basket_125, V.Undef, b_1686);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1686, "S", ref _ic1663[395]), "scored", ref _ic1663[396]))) && !(Truthy(GetC(b_1686, "missed", ref _ic1663[397])))) && ((tt_1687 >= 2.2) || (GeN(GetC(GetC(b_1686, "S", ref _ic1663[398]), "tGround", ref _ic1663[399]), 0D) && Ge(((V)(tt_1687)), GetC(GetC(b_1686, "S", ref _ic1663[400]), "tGround", ref _ic1663[401])))))) {
SetC(b_1686, "missed", ((V)(1D)), ref _ic1663[402]);
Call(missed_126, V.Undef);
}
behind_1689 = ((GtN(CallT(toC_54, V.Undef, GetC(b_1686, "x", ref _ic1663[403]), GetC(b_1686, "z", ref _ic1663[404])).Get(1), (ToNum(CallT(toC_54, V.Undef, ((V)(0D)), ((V)(RZ_47))).Get(1)) - 0.3)) && LtN(GetC(b_1686, "y", ref _ic1663[405]), (RY_46 + 0.9))) ? V.True : V.False);
lay_1690 = (Truthy(behind_1689) ? slotB_84 : slotH_86);
if (!SEq(GetC(GetC(b_1686, "g", ref _ic1663[406]), "parentNode", ref _ic1663[407]), lay_1690)) {
InvokeC(lay_1690, "appendChild", ref _mc1674[126], GetC(b_1686, "g", ref _ic1663[408]));
}
if (Truthy(((GetC(b_1686, "fire", ref _ic1663[409]) is var _t1692 && !Truthy(_t1692) ? _t1692 : (LtN(InvokeC(GV("Math", ref _ic1663[410]), "random", ref _mc1674[127]), 0.5) ? V.True : V.False)) is var _t1693 && !Truthy(_t1693) ? _t1693 : ((tt_1687 < 1.2) ? V.True : V.False)))) {
Tup s_1694 = default;
s_1694 = CallT(P_56, V.Undef, GetC(b_1686, "x", ref _ic1663[411]), GetC(b_1686, "y", ref _ic1663[412]), GetC(b_1686, "z", ref _ic1663[413]));
Invoke(ctx_37, "burst", s_1694.Get(0), s_1694.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[143], _ln[143], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_99 = InvokeC(balls_99, "filter", ref _mc1674[130], Fn((V _arrowThis1702, int _argc1695, V b_1701, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
MC[] _mc1704 = _mc;
IC[] _ic1703 = _ic;
if ((((ToNum(t_1660) - ToNum(GetC(b_1701, "tl", ref _ic1703[414]))) / 1000D) > LIFE_63)) {
InvokeC(GetC(b_1701, "g", ref _ic1703[415]), "remove", ref _mc1704[128]);
InvokeC(GetC(b_1701, "sh", ref _ic1703[416]), "remove", ref _mc1704[129]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(slideTarget_116, V.Undef, t_1660);
Call(judge_117, V.Undef, t_1660);
Call(drawTarget_122, V.Undef, t_1660);
Call(poseMe_138, V.Undef, t_1660);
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
return api_140;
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
