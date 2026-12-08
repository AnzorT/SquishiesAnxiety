// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // moveMs (yg-hoop.js:306), called directly
        static double H1272(double a0_1274, double a1_1273) { return Round((700D + (((14D * System.Math.Abs((a1_1273 - a0_1274))) * 180D) / System.Math.PI))); }
        // eo (yg-hoop.js:57), called directly
        static double H1321(double u_1322) { return (1D - ((1D - u_1322) * (1D - u_1322))); }
        // ei (yg-hoop.js:57), called directly
        static double H1650(double u_1411) { return (u_1411 * u_1411); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(401);
_mc = NewMC(123);
_sh = new Shape[142];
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
new string[] { "cx", "cy", "rx", "ry", "fill", "fill-opacity", "stroke", "stroke-width", "stroke-opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "stroke-opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap", "stroke-opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap", "stroke-opacity" },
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
new string[] { "u", "dir", "lt", "ok", "d", "tL" },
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
MC[] _mc1676 = _mc;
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
InvokeC(YG_16, "add", ref _mc1676[122], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Tap when the target turns green"))).Put("how", Arr(((V)("A target slides across the hoop. It turns GREEN when a shot would go in.")), ((V)("Tap anywhere while it's green to shoot! Right in the middle = swish.")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot. From 20 points the hoop moves too: keep shooting!")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc1363 = _mc;
IC[] _ic1397 = _ic;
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
V slotB_83 = default;
V frontG_84 = default;
V pathG_85 = default;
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
V nextAt_101 = default;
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
V drawTarget_118 = default;
V shoot_119 = default;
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
setView_72 = Fn((V _self137, int _argc138, V a_144, V d_145, V _a142, V _a143, V[] _rest139) => {
IC[] _ic153 = _ic;
double fx_146 = 0;
double fz_147 = 0;
double ux_148 = 0;
V uz_149 = default;
V dz_150 = default;
double dy_151 = 0;
double ct_152 = 0;
if (_self137.IsNullish) _self137 = GlobalV;
Object_assign(V_53, Lit(ref _sh[0], _ln[0], a_144, d_145, ((V)(FdLibm.Cos(ToNum(a_144)))), ((V)(FdLibm.Sin(ToNum(a_144))))));
fx_146 = (ToNum(d_145) * ToNum(GetC(V_53, "s", ref _ic153[5])));
fz_147 = (RZ_47 - (ToNum(d_145) * ToNum(GetC(V_53, "c", ref _ic153[6]))));
ux_148 = (-ToNum(GetC(V_53, "s", ref _ic153[7])));
uz_149 = GetC(V_53, "c", ref _ic153[8]);
HOLD_67 = Arr(((V)((fx_146 + (ux_148 * 0.11)))), ((V)(1D)), ((V)((fz_147 + (ToNum(uz_149) * 0.11)))));
REL_68 = Arr(((V)((fx_146 + (ux_148 * 0.19)))), ((V)(1.34)), ((V)((fz_147 + (ToNum(uz_149) * 0.19)))));
L0_69 = ((V)(Hypot((0D - ToNum(GetI(REL_68, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2))))));
PH0_70 = ((V)(FdLibm.Atan2((0D - ToNum(GetI(REL_68, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2))))));
dz_150 = L0_69;
dy_151 = (RY_46 - ToNum(GetI(REL_68, 1)));
ct_152 = FdLibm.Cos(TH_59);
vMid_71 = ((V)(System.Math.Sqrt((((G_42 * ToNum(dz_150)) * ToNum(dz_150)) / (((2D * ct_152) * ct_152) * ((ToNum(dz_150) * FdLibm.Tan(TH_59)) - dy_151))))));
return default;
}, 2, "setView", false);
drawCourt_79 = Fn((V _self154, int _argc155, V sv_161, V lo_162, V _a159, V _a160, V[] _rest156) => {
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
c_204 = CallT(toC_54, V.Undef, x_198, z_200);
return new Tup(c_204.Get(0), (y_202 is var _t205 && Truthy(_t205) ? _t205 : ((V)(0D))), c_204.Get(1));
return default;
}, 1, "", true);
spt_165 = Fn((V _arrowThis213, int _argc206, V c_212, V _a209, V _a210, V _a211, V[] _rest207) => {
Tup s_214 = default;
s_214 = CallT(P0_41, V.Undef, GetI(c_212, 0), GetI(c_212, 1), GetI(c_212, 2));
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
return Call(P_56, V.Undef, x_306, y_307, ((V)(GZ_50)));
}, 2, "", true);
wr_171 = Fn((V _arrowThis321, int _argc309, V x0_315, V y0_316, V x1_317, V y1_318, V[] _rest310) => {
V a_319 = default;
V p_320 = default;
a_319 = (_argc309 > 4 ? _rest310[0] : V.Undef);
p_320 = (_argc309 > 5 ? _rest310[1] : V.Undef);
return Call(q_168, V.Undef, Arr(Arr(x0_315, ((V)(GZ_50)), y0_316), Arr(x1_317, ((V)(GZ_50)), y0_316), Arr(x1_317, ((V)(GZ_50)), y1_318), Arr(x0_315, ((V)(GZ_50)), y1_318)), a_319, p_320);
}, 6, "", true);
k0_172 = CallT(P_56, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_50))).Get(2);
kAt_173 = Fn((V _arrowThis330, int _argc322, V x_328, V z_329, V _a326, V _a327, V[] _rest323) => {
Tup c_331 = default;
c_331 = CallT(toC_54, V.Undef, x_328, z_329);
return (GtN(c_331.Get(1), NEAR_163) ? CallT(P0_41, V.Undef, c_331.Get(0), ((V)(0D)), c_331.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
circ_174 = Fn((V _arrowThis341, int _argc332, V x_338, V y_339, V r_340, V _a337, V[] _rest333) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(x_338) - ToNum(r_340)))))).S(" ").V(Call(r2_20, V.Undef, y_339)).S("a").V(Call(r2_20, V.Undef, r_340)).S(" ").V(Call(r2_20, V.Undef, r_340)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * ToNum(r_340)))))).S(" 0a").V(Call(r2_20, V.Undef, r_340)).S(" ").V(Call(r2_20, V.Undef, r_340)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * ToNum(r_340)))))).S(" 0Z").End()));
}, 3, "", true);
props_175 = Arr();
prop_176 = Fn((V _arrowThis351, int _argc342, V x_348, V z_349, V f_350, V _a347, V[] _rest343) => {
MC[] _mc353 = _mc;
V d_352 = default;
d_352 = CallT(toC_54, V.Undef, x_348, z_349).Get(1);
if (GtN(d_352, (NEAR_163 + 0.6))) {
PushC(props_175, ref _mc353[16], Arr(d_352, f_350));
}
return default;
}, 3, "", true);
cam_177 = CallT(fromC_55, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_178 = ((FdLibm.Tan(ToNum(GetC(V_53, "a", ref _ic354[9]))) * 2.4) * 112D);
XM_179 = (ToNum(W_39) / 2D);
wrap_180 = Fn((V _arrowThis362, int _argc355, V v_361, V _a358, V _a359, V _a360, V[] _rest356) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_361, ((V)(XM_179)))) % ToNum(Add(W_39, ((V)((2D * XM_179)))))))), W_39), ((V)((2D * XM_179))))) % ToNum(Add(W_39, ((V)((2D * XM_179)))))) - XM_179)));
}, 1, "", true);
pad_181 = Call(clipP_166, V.Undef, InvokeC(Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), "map", ref _mc375[17], FnTup((V _arrowThis374, int _argc363, V _a365, V _a366, V _a367, V _a368, V[] _rest364) => {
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
return CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), z_382).Get(1);
}, 1, "", true);
yF_184 = Call(yAt_183, V.Undef, ((V)(26D)));
yT_185 = Call(yAt_183, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-XM_179))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_179)))), Add(yT_185, ((V)(40D))), ((V)("url(#hcSky)"))), sv_161);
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
if (!(Le(x_433, Add(W_39, ((V)(XM_179)))))) break;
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
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-XM_179))), Call(r2_20, V.Undef, yT_185), Add(W_39, ((V)((2D * XM_179)))), H_40, ((V)("url(#hcLawn)"))), sv_161);
if (!(Truthy(lo_162))) {
{
double i_450 = 0;
i_450 = (-30D);
while (true) {
if (!((i_450 <= 30D))) break;
double x0_452 = 0;
x0_452 = (i_450 * 0.9);
Call(q_168, V.Undef, Arr(Arr(((V)(x0_452)), ((V)((-9D)))), Arr(((V)((x0_452 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_452 + 0.45))), ((V)(GZ_50))), Arr(((V)(x0_452)), ((V)(GZ_50)))), Lit(ref _sh[14], _ln[14], ((V)("#ffffff")), ((V)(0.06))));
i_450++;
}
}
}
Call(q_168, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)((GZ_50 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_50 - 0.5))))), Lit(ref _sh[15], _ln[15], ((V)("url(#hcAO)"))));
Call(q_168, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), Lit(ref _sh[16], _ln[16], ((V)("url(#hcCon)"))));
if (!(Truthy(lo_162))) {
double y0_453 = 0;
y0_453 = (ToNum(InvokeSpread(GV("Math", ref _ic354[11]), "min", new ArrBuilder().Spread(InvokeC(pad_181, "map", ref _mc375[24], Fn((V _arrowThis461, int _argc454, V c_460, V _a457, V _a458, V _a459, V[] _rest455) => {
return CallT(P0_41, V.Undef, GetI(c_460, 0), GetI(c_460, 1), GetI(c_460, 2)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], ((V)((-XM_179))), Call(r2_20, V.Undef, ((V)(y0_453))), Add(W_39, ((V)((2D * XM_179)))), Call(r2_20, V.Undef, ((V)((ToNum(H_40) - y0_453)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)(JsStrBuf.Begin().S("url(#").V(clipId_182).S(")").End())), ((V)(0.9))), sv_161);
}
Call(q_168, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), Lit(ref _sh[18], _ln[18], ((V)("#b8b0a2"))));
Call(q_168, V.Undef, Arr(Arr(((V)((DW_51 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((DW_51 - 0.06))), ((V)(GZ_50)))), Lit(ref _sh[19], _ln[19], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc375[25], Fn((V _arrowThis469, int _argc462, V z_468, V _a465, V _a466, V _a467, V[] _rest463) => {
Call(ln_169, V.Undef, Arr(Arr(((V)((-DW_51))), z_468), Arr(((V)(DW_51)), z_468)), Lit(ref _sh[20], _ln[20], ((V)("#a89e90")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_173, V.Undef, ((V)(0D)), z_468))) / 100D))), ((V)(0.5)), ((V)(3D))))));
if (!(Truthy(lo_162))) {
Call(ln_169, V.Undef, Arr(Arr(((V)((-DW_51))), Add(z_468, ((V)(0.03)))), Arr(((V)(DW_51)), Add(z_468, ((V)(0.03))))), Lit(ref _sh[21], _ln[21], ((V)("#f4f0ea")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_173, V.Undef, ((V)(0D)), z_468))) / 100D))), ((V)(0.4)), ((V)(2.4)))), ((V)(0.8))));
}
return default;
}, 1, "", true));
if (!(Truthy(lo_162))) {
Call(ln_169, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_50)))), Lit(ref _sh[22], _ln[22], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
}
if (!(Truthy(lo_162))) {
Call(ln_169, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[23], _ln[23], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_169, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[24], _ln[24], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
}
if (!(Truthy(lo_162))) {
Tup p_470 = default;
V k_471 = default;
p_470 = CallT(P_56, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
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
if (LtN(CallT(toC_54, V.Undef, x_480, z_482).Get(1), (NEAR_163 + 0.4))) {
return default;
}
p_488 = CallT(P_56, V.Undef, x_480, ((V)(0D)), z_482);
k_489 = (ToNum(p_488.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_484, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_488.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_488.Get(1))).S(") rotate(").V(r_486).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_489 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_489 * 0.7))))).S(")").End()))), sv_161);
return default;
}, 1, "", true));
}
pa_188 = Lit(ref _sh[27], _ln[27], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_169, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_48 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_48 - 0.02))))), pa_188);
Call(ln_169, V.Undef, Arr(Arr(((V)(((-DW_51) + 0.08))), ((V)(BZ_48))), Arr(((V)((DW_51 - 0.08))), ((V)(BZ_48)))), pa_188);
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
PushC(pts_498, ref _mc375[29], Arr(((V)((-R_499))), ((V)(BZ_48))));
{
double i_500 = 0;
i_500 = 0D;
while (true) {
if (!((i_500 <= 48D))) break;
double a_502 = 0;
a_502 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_500) / 48D));
PushC(pts_498, ref _mc375[30], Arr(((V)((FdLibm.Sin(a_502) * R_499))), ((V)((RZ_47 - (FdLibm.Cos(a_502) * R_499))))));
i_500++;
}
}
PushC(pts_498, ref _mc375[31], Arr(((V)(R_499)), ((V)(BZ_48))));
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
Call(fence_189, V.Undef, ((V)((-16D))), ((V)((GZ_50 + 0.4))), ((V)((-7D))), ((V)((GZ_50 + 0.4))));
Call(fence_189, V.Undef, ((V)(3.5)), ((V)((GZ_50 + 0.4))), ((V)(16D)), ((V)((GZ_50 + 0.4))));
Call(fence_189, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_50 + 0.4))));
Call(fence_189, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_50 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_50 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_50 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_50 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_50 + 1.6))), ((V)(0.95)))), "forEach", ref _mc375[33], Fn((V _arrowThis547, int _argc534, V _a536, V _a537, V _a538, V _a539, V[] _rest535) => {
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
p_555 = CallT(P_56, V.Undef, x_542, ((V)(0D)), z_544);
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
Call(prop_176, V.Undef, ((V)((-1.75))), ((V)(GZ_50)), Fn((V _arrowThis580, int _argc574, V _a576, V _a577, V _a578, V _a579, V[] _rest575) => {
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
Call(q_168, V.Undef, Arr(Arr(x_589, ((V)(GZ_50)), ((V)(0D))), Arr(x_589, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_589, ((V)((GZ_50 + 6.4))), ((V)(2.75))), Arr(x_589, ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(x_589, ((V)(GZ_50)), ((V)(2.75)))), Lit(ref _sh[35], _ln[35], ((V)("#eadcc4"))));
g_593 = (Truthy(lo_162) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[36], _ln[36], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_161));
if (Truthy(g_593)) {
{
double y_594 = 0;
y_594 = 0.25;
while (true) {
if (!((y_594 < 2.7))) break;
Call(ln_169, V.Undef, Arr(Arr(x_589, ((V)(GZ_50)), ((V)(y_594))), Arr(x_589, ((V)((GZ_50 + 6.4))), ((V)(y_594)))), NewObj(0).V, g_593);
y_594 = (y_594 + 0.24);
}
}
}
Call(q_168, V.Undef, Arr(Arr(x_589, ((V)(GZ_50)), ((V)(0D))), Arr(x_589, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_589, ((V)((GZ_50 + 6.4))), ((V)(0.16))), Arr(x_589, ((V)(GZ_50)), ((V)(0.16)))), Lit(ref _sh[37], _ln[37], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_168, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(2.75)))), Lit(ref _sh[38], _ln[38], ((V)("url(#hcWall)"))));
if (!(Truthy(lo_162))) {
V g_597 = default;
g_597 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_161);
{
double y_598 = 0;
y_598 = 0.25;
while (true) {
if (!((y_598 < 2.7))) break;
Call(ln_169, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(y_598))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(y_598)))), NewObj(0).V, g_597);
y_598 = (y_598 + 0.24);
}
}
}
Call(q_168, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0.16)))), Lit(ref _sh[40], _ln[40], ((V)("#bdb3a6"))));
Call(q_168, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[41], _ln[41], ((V)("url(#hcRoof)"))));
if (!(Truthy(lo_162))) {
V g_600 = default;
g_600 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_161);
{
double f_601 = 0;
f_601 = 0.14;
while (true) {
if (!((f_601 < 1D))) break;
Call(ln_169, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_50 - 0.15) + (3.35 * f_601)))), ((V)((2.72 + (1.38 * f_601))))), Arr(((V)(3.6)), ((V)(((GZ_50 - 0.15) + (3.35 * f_601)))), ((V)((2.72 + (1.38 * f_601)))))), NewObj(0).V, g_600);
f_601 = (f_601 + 0.16);
}
}
}
Call(ln_169, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_169, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_169, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[45], _ln[45], ((V)("#8a4434")), ((V)(1.6))));
Call(q_168, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.76)))), Lit(ref _sh[46], _ln[46], ((V)("#e7e2d8"))));
Call(wr_171, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[47], _ln[47], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_168, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_50)), ((V)(4.05)))), Lit(ref _sh[48], _ln[48], ((V)("#f6eedf")), ((V)("#dccdb3")), ((V)(1D))));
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
Call(ln_169, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_50)), ((V)(y1_610))), Arr(((V)(1.25)), ((V)(GZ_50)), ((V)(y1_610)))), Lit(ref _sh[55], _ln[55], ((V)("#d3c8b4")), ((V)(1.2))));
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
Call(ln_169, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.98)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_169, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_50)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_50)), ((V)(1.5)))), Lit(ref _sh[66], _ln[66], ((V)("#ffffff")), ((V)(1.6))));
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
return Call(prop_176, V.Undef, x_644, ((V)((GZ_50 - 0.25))), Fn((V _arrowThis652, int _argc646, V _a648, V _a649, V _a650, V _a651, V[] _rest647) => {
MC[] _mc669 = _mc;
Tup p_653 = default;
V k_654 = default;
p_653 = CallT(P_56, V.Undef, x_644, ((V)(0D)), ((V)((GZ_50 - 0.25))));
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
Call(prop_176, V.Undef, ((V)(x2_697)), ((V)((GZ_50 - 0.35))), Fn((V _arrowThis704, int _argc698, V _a700, V _a701, V _a702, V _a703, V[] _rest699) => {
MC[] _mc723 = _mc;
Tup p_705 = default;
V k_706 = default;
V g_707 = default;
p_705 = CallT(P_56, V.Undef, ((V)(x2_697)), ((V)(0D)), ((V)((GZ_50 - 0.35))));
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
p_743 = CallT(P_56, V.Undef, tx_732, ((V)(0D)), tz_734);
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
p_782 = CallT(P_56, V.Undef, x_771, ((V)(0D)), z_773);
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
p_802 = CallT(P_56, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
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
p_824 = CallT(P_56, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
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
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], ((V)((-XM_179))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_179)))), Add(H_40, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_161);
return default;
}, 2, "drawCourt", false);
drawHoop_91 = Fn((V _self843, int _argc844, V t_850, V _a847, V _a848, V _a849, V[] _rest845) => {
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
moving_851 = ((System.Math.Abs((ToNum(hx_87) - ToNum((lastHx_90.IsNullish ? ((V)(1000000000D)) : lastHx_90)))) > 0.0001) ? V.True : V.False);
swaying_852 = (((ToNum(t_850) - ToNum(netAt_89)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_851)) && !(Truthy(swaying_852))) && !lastHx_90.IsNullish)) {
return default;
}
lastHx_90 = hx_87;
SetC(backG_82, "innerHTML", ((V)("")), ref _ic875[12]);
SetC(frontG_84, "innerHTML", ((V)("")), ref _ic875[13]);
InvokeC(InvokeC(shG_80, "querySelectorAll", ref _mc885[52], ((V)(".hs"))), "forEach", ref _mc885[53], Fn((V _arrowThis883, int _argc876, V e_882, V _a879, V _a880, V _a881, V[] _rest877) => {
MC[] _mc884 = _mc;
return InvokeC(e_882, "remove", ref _mc884[51]);
}, 1, "", true));
sun_853 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("hs")), ((V)(0.2))), shG_80);
InvokeC(shG_80, "insertBefore", ref _mc885[54], sun_853, GetC(shG_80, "firstChild", ref _ic875[14]));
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
s_906 = CallT(P_56, V.Undef, x_902, ((V)(0D)), z_904);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_906.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_906.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc907[56], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_853);
}, 1, "", true);
Call(gq_854, V.Undef, Arr(Arr(((V)((ToNum(hx_87) - 0.06))), ((V)(PZ_49))), Arr(Add(hx_87, ((V)(0.06))), ((V)(PZ_49))), Arr(Add(hx_87, ((V)(1.05))), ((V)((PZ_49 - 3.2)))), Arr(Add(hx_87, ((V)(0.93))), ((V)((PZ_49 - 3.2))))));
Call(gq_854, V.Undef, Arr(Arr(Add(hx_87, ((V)(0.95))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_87, ((V)(2.55))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_87, ((V)(2.75))), ((V)((PZ_49 - 4.05)))), Arr(Add(hx_87, ((V)(1.15))), ((V)((PZ_49 - 4.05))))));
pb_855 = CallT(P_56, V.Undef, hx_87, ((V)(0D)), ((V)(PZ_49)));
pt_856 = CallT(P_56, V.Undef, hx_87, ((V)(3.6)), ((V)(PZ_49)));
pw_857 = (0.11 * ToNum(pb_855.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[96], _ln[96], Call(r2_20, V.Undef, pb_855.Get(0)), Call(r2_20, V.Undef, pb_855.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_855.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_855.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_82);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(0)) - (0.42 * ToNum(pb_855.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_855.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(0)) - (0.36 * ToNum(pb_855.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(1)) - (0.22 * ToNum(pb_855.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_855.Get(0), ((V)((0.36 * ToNum(pb_855.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_855.Get(0), ((V)((0.42 * ToNum(pb_855.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_855.Get(1))).S("Z").End())), ((V)("#3a3a46"))), backG_82);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[98], _ln[98], Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(0)) - (pw_857 / 2D))))), Call(r2_20, V.Undef, pt_856.Get(1)), Call(r2_20, V.Undef, ((V)(pw_857))), Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(1)) - ToNum(pt_856.Get(1)))))), ((V)("url(#hcPole)"))), backG_82);
pd_858 = CallT(P_56, V.Undef, hx_87, ((V)(1.5)), ((V)(PZ_49)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[99], _ln[99], Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(0)) - (pw_857 * 0.9))))), Call(r2_20, V.Undef, pd_858.Get(1)), Call(r2_20, V.Undef, ((V)((pw_857 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_855.Get(1)) - (0.22 * ToNum(pb_855.Get(2)))) - ToNum(pd_858.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_82);
a1_859 = CallT(P_56, V.Undef, hx_87, ((V)(3.5)), ((V)(PZ_49)));
a2_860 = CallT(P_56, V.Undef, hx_87, ((V)(3.42)), ((V)((BZ_48 + 0.05))));
a3_861 = CallT(P_56, V.Undef, hx_87, ((V)(3.1)), ((V)(PZ_49)));
a4_862 = CallT(P_56, V.Undef, hx_87, ((V)(3D)), ((V)((BZ_48 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_859.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_859.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_860.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_860.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_861.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_861.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_862.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_862.Get(1))).End())), ((V)("#3a3a46")), ((V)(4D)), ((V)("round"))), backG_82);
bp_863 = Fn((V _arrowThis916, int _argc908, V u_914, V v_915, V _a912, V _a913, V[] _rest909) => {
return Call(P_56, V.Undef, ((V)(((ToNum(hx_87) - 0.9) + (1.8 * ToNum(u_914))))), ((V)((3.85 - (1.07 * ToNum(v_915))))), ((V)(BZ_48)));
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
}, 2, "", true)), "join", ref _mc944[58], ((V)("")))).S("Z").End()))), a_924), backG_82);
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
br_866 = CallT(P_56, V.Undef, hx_87, ((V)((RY_46 - 0.02))), ((V)((BZ_48 - 0.01))));
c_867 = CallT(P_56, V.Undef, hx_87, ((V)(RY_46)), ((V)(RZ_47)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_866.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_866.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_866.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_866.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_867.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_867.Get(1)) - 1D) - ((RR_44 * ToNum(c_867.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_867.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_867.Get(1)) - 1D) - ((RR_44 * ToNum(c_867.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c8501e"))), backG_82);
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
s_972 = CallT(P_56, V.Undef, Add(hx_87, ((V)((FdLibm.Cos(ToNum(a_971)) * RR_44)))), ((V)(RY_46)), ((V)((RZ_47 + (FdLibm.Sin(ToNum(a_971)) * RR_44)))));
d_968.S((NumTruthy(i_969) ? "L" : "M")).V(Call(r2_20, V.Undef, s_972.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_972.Get(1)));
i_969++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], ((V)(d_968.Str)), ((V)("none")), col_965, w_964, ((V)("round"))), g_966);
return default;
}, 5, "", true);
Call(arc_868, V.Undef, GetC(V_53, "a", ref _ic875[15]), Add(GetC(V_53, "a", ref _ic875[16]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c8501e")), backG_82);
sw_869 = ((netSw_88 * FdLibm.Sin(((ToNum(t_850) - ToNum(netAt_89)) / 70D))) * FdLibm.Exp(((-(ToNum(t_850) - ToNum(netAt_89))) / 500D)));
nd_870 = JsStrBuf.Local("");
ring_871 = Fn((V _arrowThis982, int _argc973, V yy_979, V rr_980, V k_981, V _a978, V[] _rest974) => {
MC[] _mc994 = _mc;
IC[] _ic993 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic993[17]), V.Undef, ((V)(12D)))).V, "map", ref _mc994[59], Fn((V _arrowThis991, int _argc983, V __989, V i_990, V _a987, V _a988, V[] _rest984) => {
double a_992 = 0;
a_992 = (((ToNum(i_990) / 12D) * System.Math.PI) * 2D);
return Call(P_56, V.Undef, Add(Add(hx_87, ((V)((FdLibm.Cos(a_992) * ToNum(rr_980))))), ((V)(((sw_869 * 0.05) * ToNum(k_981))))), yy_979, ((V)((RZ_47 + (FdLibm.Sin(a_992) * ToNum(rr_980))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_872 = Call(ring_871, V.Undef, ((V)(RY_46)), ((V)(RR_44)), ((V)(0D)));
r1_873 = Call(ring_871, V.Undef, ((V)((RY_46 - 0.22))), ((V)((RR_44 * 0.82))), ((V)(1D)));
r2b_874 = Call(ring_871, V.Undef, ((V)((RY_46 - 0.42))), ((V)((RR_44 * 0.6))), ((V)(2D)));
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
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], ((V)(nd_870.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_84);
Call(arc_868, V.Undef, Add(GetC(V_53, "a", ref _ic875[18]), ((V)(System.Math.PI))), Add(GetC(V_53, "a", ref _ic875[19]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f07a2e")), frontG_84);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], Call(r2_20, V.Undef, c_867.Get(0)), Call(r2_20, V.Undef, c_867.Get(1)), Call(r2_20, V.Undef, ((V)((RR_44 * ToNum(c_867.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_867.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_84);
return default;
}, 1, "drawHoop", false);
stepB_92 = Fn((V _self998, int _argc999, V b_1005, V dt_1006, V h_1007, V t_1008, V[] _rest1000) => {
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
ins0_1011 = Hypot((ToNum(GetC(b_1005, "x", ref _ic1022[21])) - ToNum(h_1007)), (ToNum(GetC(b_1005, "z", ref _ic1022[22])) - RZ_47));
OpSetC(b_1005, "vy", 1, ((V)((G_42 * ToNum(dt_1006)))), ref _ic1022[23]);
OpSetC(b_1005, "x", 0, ((V)((ToNum(GetC(b_1005, "vx", ref _ic1022[24])) * ToNum(dt_1006)))), ref _ic1022[25]);
OpSetC(b_1005, "y", 0, ((V)((ToNum(GetC(b_1005, "vy", ref _ic1022[26])) * ToNum(dt_1006)))), ref _ic1022[27]);
OpSetC(b_1005, "z", 0, ((V)((ToNum(GetC(b_1005, "vz", ref _ic1022[28])) * ToNum(dt_1006)))), ref _ic1022[29]);
rx_1012 = (ToNum(GetC(b_1005, "x", ref _ic1022[30])) - ToNum(h_1007));
rz_1013 = (ToNum(GetC(b_1005, "z", ref _ic1022[31])) - RZ_47);
d_1014 = (((V)(Hypot(rx_1012, rz_1013))) is var _t1023 && Truthy(_t1023) ? _t1023 : ((V)(0.000001)));
qx_1015 = Add(h_1007, ((V)(((RR_44 * rx_1012) / ToNum(d_1014)))));
qz_1016 = (RZ_47 + ((RR_44 * rz_1013) / ToNum(d_1014)));
ex_1017 = (ToNum(GetC(b_1005, "x", ref _ic1022[32])) - ToNum(qx_1015));
ey_1018 = (ToNum(GetC(b_1005, "y", ref _ic1022[33])) - RY_46);
ez_1019 = (ToNum(GetC(b_1005, "z", ref _ic1022[34])) - qz_1016);
dist_1020 = Hypot(ex_1017, ey_1018, ez_1019);
if ((dist_1020 < (BR_43 + RT_45))) {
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
SetC(b_1005, "x", Add(qx_1015, ((V)((nx_1024 * (BR_43 + RT_45))))), ref _ic1022[44]);
SetC(b_1005, "y", ((V)((RY_46 + (ny_1025 * (BR_43 + RT_45))))), ref _ic1022[45]);
SetC(b_1005, "z", ((V)((qz_1016 + (nz_1026 * (BR_43 + RT_45))))), ref _ic1022[46]);
}
if ((((((GtN(GetC(b_1005, "vz", ref _ic1022[47]), 0D) && GtN(Add(GetC(b_1005, "z", ref _ic1022[48]), ((V)(BR_43))), BZ_48)) && LtN(GetC(b_1005, "z", ref _ic1022[49]), (BZ_48 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_1005, "x", ref _ic1022[50])) - ToNum(h_1007))) < (0.9 + (BR_43 * 0.5)))) && GtN(GetC(b_1005, "y", ref _ic1022[51]), (2.78 - (BR_43 * 0.5)))) && LtN(GetC(b_1005, "y", ref _ic1022[52]), (3.85 + (BR_43 * 0.5))))) {
SetC(b_1005, "vz", ((V)(((-ToNum(GetC(b_1005, "vz", ref _ic1022[53]))) * 0.6))), ref _ic1022[54]);
OpSetC(b_1005, "vx", 2, ((V)(0.9)), ref _ic1022[55]);
SetC(b_1005, "z", ((V)((BZ_48 - BR_43))), ref _ic1022[56]);
IncM(b_1005, "board", 1D, false);
PushC(GetC(@out_1009, "ev", ref _ic1022[57]), ref _mc1028[61], Arr(t_1008, ((V)("board"))));
}
din_1021 = Hypot((ToNum(GetC(b_1005, "x", ref _ic1022[58])) - ToNum(h_1007)), (ToNum(GetC(b_1005, "z", ref _ic1022[59])) - RZ_47));
if ((((LtN(GetC(b_1005, "y", ref _ic1022[60]), RY_46) && GtN(GetC(b_1005, "y", ref _ic1022[61]), (RY_46 - 0.45))) && (ins0_1011 < RR_44)) && GeN(py_1010, (RY_46 - 0.45)))) {
if ((din_1021 > ((RR_44 * 0.78) - (BR_43 * 0.4)))) {
double k_1029 = 0;
k_1029 = (((RR_44 * 0.78) - (BR_43 * 0.4)) / din_1021);
SetC(b_1005, "x", Add(h_1007, ((V)(((ToNum(GetC(b_1005, "x", ref _ic1022[62])) - ToNum(h_1007)) * k_1029)))), ref _ic1022[63]);
SetC(b_1005, "z", ((V)((RZ_47 + ((ToNum(GetC(b_1005, "z", ref _ic1022[64])) - RZ_47) * k_1029)))), ref _ic1022[65]);
}
OpSetC(b_1005, "vx", 2, ((V)(0.9)), ref _ic1022[66]);
OpSetC(b_1005, "vz", 2, ((V)(0.9)), ref _ic1022[67]);
OpSetC(b_1005, "vy", 2, ((V)(0.97)), ref _ic1022[68]);
}
if (((((!(Truthy(GetC(b_1005, "scored", ref _ic1022[69]))) && GeN(py_1010, RY_46)) && LtN(GetC(b_1005, "y", ref _ic1022[70]), RY_46)) && LtN(GetC(b_1005, "vy", ref _ic1022[71]), 0D)) && (Hypot((ToNum(GetC(b_1005, "x", ref _ic1022[72])) - ToNum(h_1007)), (ToNum(GetC(b_1005, "z", ref _ic1022[73])) - RZ_47)) < (RR_44 - 0.02)))) {
SetC(b_1005, "scored", ((V)(1D)), ref _ic1022[74]);
SetC(@out_1009, "scored", ((V)(1D)), ref _ic1022[75]);
SetC(@out_1009, "swish", ((V)(((!(Truthy(GetC(b_1005, "rim", ref _ic1022[76]))) && !(Truthy(GetC(b_1005, "board", ref _ic1022[77])))) ? 1D : 0D))), ref _ic1022[78]);
SetC(@out_1009, "tScore", t_1008, ref _ic1022[79]);
PushC(GetC(@out_1009, "ev", ref _ic1022[80]), ref _mc1028[62], Arr(t_1008, ((V)("basket"))));
}
if (LtN(GetC(b_1005, "y", ref _ic1022[81]), BR_43)) {
SetC(b_1005, "y", ((V)(BR_43)), ref _ic1022[82]);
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
sim_93 = Fn((V _self1030, int _argc1031, V v_1037, V ph_1038, V tL_1039, V quick_1040, V[] _rest1032) => {
MC[] _mc1049 = _mc;
IC[] _ic1048 = _ic;
double ct_1041 = 0;
V b_1042 = default;
V @out_1043 = default;
double n_1044 = 0;
if (_self1030.IsNullish) _self1030 = GlobalV;
ct_1041 = FdLibm.Cos(TH_59);
b_1042 = Lit(ref _sh[112], _ln[112], GetI(REL_68, 0), GetI(REL_68, 1), GetI(REL_68, 2), ((V)(((FdLibm.Sin(ToNum(ph_1038)) * ToNum(v_1037)) * ct_1041))), ((V)(((FdLibm.Cos(ToNum(ph_1038)) * ToNum(v_1037)) * ct_1041))), ((V)((ToNum(v_1037) * FdLibm.Sin(TH_59)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1043 = Lit(ref _sh[113], _ln[113], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), tL_1039);
n_1044 = Round((LIFE_63 / DT_62));
{
double i_1045 = 0;
i_1045 = 0D;
while (true) {
if (!((i_1045 <= n_1044))) break;
double t_1047 = 0;
t_1047 = (i_1045 * DT_62);
PushC(GetC(@out_1043, "pos", ref _ic1048[96]), ref _mc1049[64], Arr(GetC(b_1042, "x", ref _ic1048[93]), GetC(b_1042, "y", ref _ic1048[94]), GetC(b_1042, "z", ref _ic1048[95])));
Call(stepB_92, V.Undef, b_1042, ((V)(DT_62)), Call(hxAt_77, V.Undef, Add(tL_1039, ((V)((t_1047 * 1000D))))), ((V)(t_1047)), @out_1043);
if (Truthy((quick_1040 is var _t1052 && !Truthy(_t1052) ? _t1052 : ((GetC(@out_1043, "scored", ref _ic1048[97]) is var _t1050 && Truthy(_t1050) ? _t1050 : (GeN(GetC(@out_1043, "tGround", ref _ic1048[98]), 0D) ? V.True : V.False)) is var _t1051 && Truthy(_t1051) ? _t1051 : ((t_1047 > 2.4) ? V.True : V.False))))) {
break;
}
i_1045++;
}
}
return @out_1043;
return default;
}, 4, "sim", false);
aimAt_94 = Fn((V _self1053, int _argc1054, V d_1060, V tL_1061, V _a1058, V _a1059, V[] _rest1055) => {
double ct_1062 = 0;
double dy_1063 = 0;
V X_1064 = default;
V v_1065 = default;
V ph_1066 = default;
if (_self1053.IsNullish) _self1053 = GlobalV;
ct_1062 = FdLibm.Cos(TH_59);
dy_1063 = (RY_46 - ToNum(GetI(REL_68, 1)));
X_1064 = Add(Call(hxAt_77, V.Undef, tL_1061), d_1060);
v_1065 = vMid_71;
ph_1066 = PH0_70;
{
double i_1067 = 0;
i_1067 = 0D;
while (true) {
if (!((i_1067 < 3D))) break;
double dx_1069 = 0;
double dz_1070 = 0;
double L_1071 = 0;
dx_1069 = (ToNum(X_1064) - ToNum(GetI(REL_68, 0)));
dz_1070 = ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2)));
L_1071 = Hypot(dx_1069, dz_1070);
ph_1066 = ((V)(FdLibm.Atan2(dx_1069, dz_1070)));
v_1065 = ((V)(System.Math.Sqrt((((G_42 * L_1071) * L_1071) / (((2D * ct_1062) * ct_1062) * ((L_1071 * FdLibm.Tan(TH_59)) - dy_1063))))));
X_1064 = Add(Call(hxAt_77, V.Undef, Add(tL_1061, ((V)(((L_1071 / (ToNum(v_1065) * ct_1062)) * 1000D))))), d_1060);
i_1067++;
}
}
return Lit(ref _sh[114], _ln[114], v_1065, ph_1066);
return default;
}, 2, "aimAt", false);
mkBall_111 = Fn((V _self1072, int _argc1073, V layer_1079, V _a1076, V _a1077, V _a1078, V[] _rest1074) => {
V g_1080 = default;
V sh_1081 = default;
V b_1082 = default;
V sm_1083 = default;
V hl_1084 = default;
V fl_1085 = default;
if (_self1072.IsNullish) _self1072 = GlobalV;
g_1080 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1079 is var _t1086 && Truthy(_t1086) ? _t1086 : slotH_86));
sh_1081 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[115], _ln[115], ((V)("#2a2034")), ((V)(0.18))), shG_80);
b_1082 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[116], _ln[116], ((V)(10D)), ((V)("url(#ygBall)"))), g_1080);
sm_1083 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1080);
hl_1084 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[118], _ln[118], ((V)("#ffffff")), ((V)(0.35))), g_1080);
fl_1085 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[119], _ln[119], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1080);
return Lit(ref _sh[120], _ln[120], g_1080, sh_1081, b_1082, sm_1083, hl_1084, fl_1085, GetI(HOLD_67, 0), GetI(HOLD_67, 1), GetI(HOLD_67, 2), ((V)(0D)), tNow_107, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_112 = Fn((V _self1087, int _argc1088, V o_1094, V t_1095, V _a1092, V _a1093, V[] _rest1089) => {
MC[] _mc1104 = _mc;
IC[] _ic1103 = _ic;
Tup s_1096 = default;
double r_1097 = 0;
V sp_1098 = default;
double c_1099 = 0;
double sn_1100 = 0;
Tup g0_1101 = default;
V hgt_1102 = default;
if (_self1087.IsNullish) _self1087 = GlobalV;
s_1096 = CallT(P_56, V.Undef, GetC(o_1094, "x", ref _ic1103[99]), GetC(o_1094, "y", ref _ic1103[100]), GetC(o_1094, "z", ref _ic1103[101]));
r_1097 = ((BR_43 * ToNum(s_1096.Get(2))) * ToNum((GetC(o_1094, "pop", ref _ic1103[103]).IsNullish ? ((V)(1D)) : GetC(o_1094, "pop", ref _ic1103[102]))));
InvokeC(GetC(o_1094, "b", ref _ic1103[104]), "setAttribute", ref _mc1104[65], ((V)("cx")), Call(r2_20, V.Undef, s_1096.Get(0)));
InvokeC(GetC(o_1094, "b", ref _ic1103[105]), "setAttribute", ref _mc1104[66], ((V)("cy")), Call(r2_20, V.Undef, s_1096.Get(1)));
InvokeC(GetC(o_1094, "b", ref _ic1103[106]), "setAttribute", ref _mc1104[67], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1097))));
sp_1098 = GetC(o_1094, "spin", ref _ic1103[107]);
c_1099 = FdLibm.Cos(ToNum(sp_1098));
sn_1100 = FdLibm.Sin(ToNum(sp_1098));
InvokeC(GetC(o_1094, "sm", ref _ic1103[108]), "setAttribute", ref _mc1104[68], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1096.Get(0)) - (r_1097 * c_1099)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1096.Get(1)) - (r_1097 * sn_1100)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1096.Get(0), ((V)((r_1097 * c_1099)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1096.Get(1), ((V)((r_1097 * sn_1100)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1096.Get(0), ((V)((r_1097 * sn_1100)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1096.Get(1)) - (r_1097 * c_1099)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1096.Get(0)) - ((r_1097 * 0.25) * c_1099)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1096.Get(1)) - ((r_1097 * 0.25) * sn_1100)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1096.Get(0)) - (r_1097 * sn_1100)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1096.Get(1), ((V)((r_1097 * c_1099)))))).End())));
InvokeC(GetC(o_1094, "hl", ref _ic1103[109]), "setAttribute", ref _mc1104[69], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1096.Get(0)) - (r_1097 * 0.35))))));
InvokeC(GetC(o_1094, "hl", ref _ic1103[110]), "setAttribute", ref _mc1104[70], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1096.Get(1)) - (r_1097 * 0.4))))));
InvokeC(GetC(o_1094, "hl", ref _ic1103[111]), "setAttribute", ref _mc1104[71], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1097 * 0.4)))));
InvokeC(GetC(o_1094, "hl", ref _ic1103[112]), "setAttribute", ref _mc1104[72], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1097 * 0.25)))));
InvokeC(GetC(o_1094, "fl", ref _ic1103[113]), "setAttribute", ref _mc1104[73], ((V)("cx")), Call(r2_20, V.Undef, s_1096.Get(0)));
InvokeC(GetC(o_1094, "fl", ref _ic1103[114]), "setAttribute", ref _mc1104[74], ((V)("cy")), Call(r2_20, V.Undef, s_1096.Get(1)));
InvokeC(GetC(o_1094, "fl", ref _ic1103[115]), "setAttribute", ref _mc1104[75], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1097 + 2D)))));
InvokeC(GetC(o_1094, "fl", ref _ic1103[117]), "setAttribute", ref _mc1104[76], ((V)("opacity")), ((V)((Truthy(GetC(o_1094, "fire", ref _ic1103[116])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1095) / 60D)))) : 0D))));
g0_1101 = CallT(P_56, V.Undef, GetC(o_1094, "x", ref _ic1103[118]), ((V)(0D)), GetC(o_1094, "z", ref _ic1103[119]));
hgt_1102 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1094, "y", ref _ic1103[120])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1094, "sh", ref _ic1103[122]), "setAttribute", ref _mc1104[77], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1101.Get(0), ((V)((ToNum(GetC(o_1094, "y", ref _ic1103[121])) * 3D))))));
InvokeC(GetC(o_1094, "sh", ref _ic1103[123]), "setAttribute", ref _mc1104[78], ((V)("cy")), Call(r2_20, V.Undef, g0_1101.Get(1)));
InvokeC(GetC(o_1094, "sh", ref _ic1103[124]), "setAttribute", ref _mc1104[79], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1101.Get(2))) * 1.1) * ToNum(hgt_1102))))));
InvokeC(GetC(o_1094, "sh", ref _ic1103[125]), "setAttribute", ref _mc1104[80], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1101.Get(2))) * 0.3) * ToNum(hgt_1102))))));
InvokeC(GetC(o_1094, "sh", ref _ic1103[126]), "setAttribute", ref _mc1104[81], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1102))))));
return default;
}, 2, "drawBall", false);
slideTarget_116 = Fn((V _self1105, int _argc1106, V t_1112, V _a1109, V _a1110, V _a1111, V[] _rest1107) => {
IC[] _ic1114 = _ic;
V dt_1113 = default;
if (_self1105.IsNullish) _self1105 = GlobalV;
dt_1113 = (LtN(GetC(tg_113, "lt", ref _ic1114[128]), 0D) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)(((ToNum(t_1112) - ToNum(GetC(tg_113, "lt", ref _ic1114[127]))) / 1000D))), ((V)(0D)), ((V)(0.1))));
SetC(tg_113, "lt", t_1112, ref _ic1114[129]);
OpSetC(tg_113, "u", 0, ((V)(((ToNum(GetC(tg_113, "dir", ref _ic1114[130])) * ToNum(Call(TV_115, V.Undef))) * ToNum(dt_1113)))), ref _ic1114[131]);
if (GtN(GetC(tg_113, "u", ref _ic1114[132]), TA_114)) {
SetC(tg_113, "u", ((V)(((2D * TA_114) - ToNum(GetC(tg_113, "u", ref _ic1114[133]))))), ref _ic1114[134]);
SetC(tg_113, "dir", ((V)((-1D))), ref _ic1114[135]);
} else {
if (LtN(GetC(tg_113, "u", ref _ic1114[136]), (-TA_114))) {
SetC(tg_113, "u", ((V)((((-2D) * TA_114) - ToNum(GetC(tg_113, "u", ref _ic1114[137]))))), ref _ic1114[138]);
SetC(tg_113, "dir", ((V)(1D)), ref _ic1114[139]);
}
}
return default;
}, 1, "slideTarget", false);
judge_117 = Fn((V _self1115, int _argc1116, V t_1122, V _a1119, V _a1120, V _a1121, V[] _rest1117) => {
IC[] _ic1126 = _ic;
V was_1123 = default;
V A1_1124 = default;
V S1_1125 = default;
if (_self1115.IsNullish) _self1115 = GlobalV;
was_1123 = GetC(tg_113, "ok", ref _ic1126[140]);
SetC(tg_113, "ok", ((V)(0D)), ref _ic1126[141]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1126[142]);
if (Truthy((((((!(Truthy(held_100)) ? V.True : V.False) is var _t1127 && Truthy(_t1127) ? _t1127 : thr_108) is var _t1128 && Truthy(_t1128) ? _t1128 : mv_129) is var _t1129 && Truthy(_t1129) ? _t1129 : wantMove_128) is var _t1130 && Truthy(_t1130) ? _t1130 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1126[143]))) ? V.True : V.False)))) {
return default;
}
SetC(tg_113, "d", GetC(tg_113, "u", ref _ic1126[144]), ref _ic1126[145]);
SetC(tg_113, "tL", Add(t_1122, ((V)(THROW_60))), ref _ic1126[146]);
if ((System.Math.Abs(ToNum(GetC(tg_113, "d", ref _ic1126[147]))) > 0.5)) {
return default;
}
A1_1124 = Call(aimAt_94, V.Undef, GetC(tg_113, "d", ref _ic1126[148]), GetC(tg_113, "tL", ref _ic1126[149]));
S1_1125 = Call(sim_93, V.Undef, GetC(A1_1124, "v", ref _ic1126[150]), GetC(A1_1124, "ph", ref _ic1126[151]), GetC(tg_113, "tL", ref _ic1126[152]), (true ? V.True : V.False));
SetC(tg_113, "ok", ((V)((Truthy((GetC(S1_1125, "scored", ref _ic1126[153]) is var _t1132 && !Truthy(_t1132) ? _t1132 : (GetC(S1_1125, "swish", ref _ic1126[154]) is var _t1131 && Truthy(_t1131) ? _t1131 : was_1123))) ? 1D : 0D))), ref _ic1126[155]);
return default;
}, 1, "judge", false);
drawTarget_118 = Fn((V _self1133, int _argc1134, V _a1136, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
IC[] _ic1149 = _ic;
Tup c_1140 = default;
V x_1141 = default;
V y_1142 = default;
double rx_1143 = 0;
double ry_1144 = 0;
V ready_1145 = default;
V col_1146 = default;
double so_1147 = 0;
V tk_1148 = default;
if (_self1133.IsNullish) _self1133 = GlobalV;
SetC(pathG_85, "innerHTML", ((V)("")), ref _ic1149[156]);
if (Truthy(mv_129)) {
return default;
}
c_1140 = CallT(P_56, V.Undef, Add(hx_87, GetC(tg_113, "u", ref _ic1149[157])), ((V)(RY_46)), ((V)(RZ_47)));
x_1141 = Call(r2_20, V.Undef, c_1140.Get(0));
y_1142 = Call(r2_20, V.Undef, c_1140.Get(1));
rx_1143 = ((RR_44 * ToNum(c_1140.Get(2))) + 6D);
ry_1144 = (((RR_44 * ToNum(c_1140.Get(2))) * 0.3) + 4D);
ready_1145 = ((held_100 is var _t1150 && !Truthy(_t1150) ? _t1150 : (!(Truthy(thr_108)) ? V.True : V.False)) is var _t1151 && !Truthy(_t1151) ? _t1151 : (!(Truthy(wantMove_128)) ? V.True : V.False));
col_1146 = ((V)((Truthy(GetC(tg_113, "ok", ref _ic1149[158])) ? "#38d96a" : "#ffffff")));
so_1147 = (Truthy(ready_1145) ? 1D : 0.4);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[121], _ln[121], x_1141, y_1142, Call(r2_20, V.Undef, ((V)(rx_1143))), Call(r2_20, V.Undef, ((V)(ry_1144))), (Truthy(GetC(tg_113, "ok", ref _ic1149[159])) ? col_1146 : ((V)("none"))), ((V)(0.3)), ((V)("#1e1430")), ((V)(6.5)), ((V)((0.35 * so_1147)))), pathG_85);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[122], _ln[122], x_1141, y_1142, Call(r2_20, V.Undef, ((V)(rx_1143))), Call(r2_20, V.Undef, ((V)(ry_1144))), ((V)("none")), col_1146, ((V)(3D)), ((V)(so_1147))), pathG_85);
tk_1148 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_1140.Get(0)) - rx_1143) - 9D))))).S(" ").V(y_1142).S("H").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_1140.Get(0)) - rx_1143) + 3D))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(c_1140.Get(0), ((V)(rx_1143)))) - 3D))))).S(" ").V(y_1142).S("H").V(Call(r2_20, V.Undef, Add(Add(c_1140.Get(0), ((V)(rx_1143))), ((V)(9D))))).S("M").V(x_1141).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_1140.Get(1)) - ry_1144) - 9D))))).S("V").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_1140.Get(1)) - ry_1144) + 3D))))).S("M").V(x_1141).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(c_1140.Get(1), ((V)(ry_1144)))) - 3D))))).S("V").V(Call(r2_20, V.Undef, Add(Add(c_1140.Get(1), ((V)(ry_1144))), ((V)(9D))))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], tk_1148, ((V)("#1e1430")), ((V)(5.5)), ((V)("round")), ((V)((0.35 * so_1147)))), pathG_85);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], tk_1148, col_1146, ((V)(2.5)), ((V)("round")), ((V)(so_1147))), pathG_85);
return default;
}, 0, "drawTarget", false);
shoot_119 = Fn((V _self1152, int _argc1153, V _a1155, V _a1156, V _a1157, V _a1158, V[] _rest1154) => {
MC[] _mc1166 = _mc;
IC[] _ic1165 = _ic;
V d_1159 = default;
V tL_1160 = default;
V A1_1161 = default;
if (_self1152.IsNullish) _self1152 = GlobalV;
if (Truthy(((((!(Truthy(held_100)) ? V.True : V.False) is var _t1162 && Truthy(_t1162) ? _t1162 : thr_108) is var _t1163 && Truthy(_t1163) ? _t1163 : mv_129) is var _t1164 && Truthy(_t1164) ? _t1164 : wantMove_128))) {
return default;
}
d_1159 = (GtN(GetC(tg_113, "tL", ref _ic1165[162]), 0D) ? GetC(tg_113, "d", ref _ic1165[160]) : GetC(tg_113, "u", ref _ic1165[161]));
tL_1160 = (GtN(GetC(tg_113, "tL", ref _ic1165[164]), 0D) ? GetC(tg_113, "tL", ref _ic1165[163]) : Add(tNow_107, ((V)(THROW_60))));
A1_1161 = Call(aimAt_94, V.Undef, d_1159, tL_1160);
thr_108 = Lit(ref _sh[125], _ln[125], tNow_107, tL_1160, ((V)(READY_61)), Call(cl_18, V.Undef, ((V)((ToNum(d_1159) * 1.5))), ((V)((-1D))), ((V)(1D))), Call(sim_93, V.Undef, GetC(A1_1161, "v", ref _ic1165[165]), GetC(A1_1161, "ph", ref _ic1165[166]), tL_1160), Arr(GetC(held_100, "x", ref _ic1165[167]), GetC(held_100, "y", ref _ic1165[168]), GetC(held_100, "z", ref _ic1165[169])));
SetC(tg_113, "ok", ((V)(0D)), ref _ic1165[170]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1165[171]);
InvokeC(SFX_21, "whoosh", ref _mc1166[82]);
return default;
}, 0, "shoot", false);
launch_120 = Fn((V _self1167, int _argc1168, V _a1170, V _a1171, V _a1172, V _a1173, V[] _rest1169) => {
MC[] _mc1176 = _mc;
IC[] _ic1175 = _ic;
V b_1174 = default;
if (_self1167.IsNullish) _self1167 = GlobalV;
b_1174 = held_100;
held_100 = V.Null;
SetC(b_1174, "S", GetC(thr_108, "S", ref _ic1175[172]), ref _ic1175[173]);
SetC(b_1174, "tl", GetC(thr_108, "tL", ref _ic1175[174]), ref _ic1175[175]);
SetC(b_1174, "fired", ((V)(0D)), ref _ic1175[176]);
SetC(b_1174, "fire", ((V)(((fire_103 > 0D) ? 1D : 0D))), ref _ic1175[177]);
SetC(b_1174, "missed", ((V)(0D)), ref _ic1175[178]);
PushC(balls_99, ref _mc1176[83], b_1174);
lastThrow_109 = Lit(ref _sh[126], _ln[126], GetC(thr_108, "tL", ref _ic1175[179]), GetC(thr_108, "k", ref _ic1175[180]));
thr_108 = V.Null;
nextAt_101 = Add(tNow_107, ((V)(640D)));
return default;
}, 0, "launch", false);
basket_121 = Fn((V _self1177, int _argc1178, V b_1184, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
MC[] _mc1189 = _mc;
IC[] _ic1188 = _ic;
V sw_1185 = default;
double pts_1186 = 0;
Tup c_1187 = default;
if (_self1177.IsNullish) _self1177 = GlobalV;
made_106++;
if ((++atSpot_127 >= 3D)) {
wantMove_128 = (true ? V.True : V.False);
}
sw_1185 = GetC(GetC(b_1184, "S", ref _ic1188[181]), "swish", ref _ic1188[182]);
streak_102++;
if (((streak_102 >= 3D) && !(NumTruthy(fire_103)))) {
fire_103 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1189[84]);
}
pts_1186 = ((Truthy(sw_1185) ? 3D : 2D) * (NumTruthy(fire_103) ? 2D : 1D));
c_1187 = CallT(P_56, V.Undef, hx_87, ((V)(RY_46)), ((V)(RZ_47)));
Invoke(ctx_37, "add", ((V)(pts_1186)), c_1187.Get(0), ((V)((ToNum(c_1187.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1185) ? "Swish! +" : "+")).N(pts_1186).End())), ((V)((Truthy(sw_1185) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_1187.Get(0), Add(c_1187.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[127], _ln[127], ((V)(120D)), ((V)(0.9))));
netSw_88 = 1D;
netAt_89 = tNow_107;
cheerT_104 = tNow_107;
InvokeC(SFX_21, "swish", ref _mc1189[85]);
Call(GV("setTimeout", ref _ic1188[185]), V.Undef, GetC(SFX_21, "score", ref _ic1188[184]), ((V)(80D)));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1188[186]) is var _t1190 && !Truthy(_t1190) ? _t1190 : GetC(ctx_37, "playing", ref _ic1188[187])))) {
InvokeC(ctx_37, "addTime", ref _mc1189[86], ((V)(10D)));
InvokeC(ctx_37, "toast", ref _mc1189[87], ((V)("+10s")), ((V)((ToNum(W_39) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_122 = Fn((V _self1191, int _argc1192, V _a1194, V _a1195, V _a1196, V _a1197, V[] _rest1193) => {
MC[] _mc1198 = _mc;
if (_self1191.IsNullish) _self1191 = GlobalV;
missT_105 = tNow_107;
if (NumTruthy(streak_102)) {
streak_102 = 0D;
if (NumTruthy(fire_103)) {
fire_103 = 0D;
InvokeC(ctx_37, "toast", ref _mc1198[88], ((V)("Fire out")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_123 = Fn((V _self1199, int _argc1200, V _a1202, V _a1203, V _a1204, V _a1205, V[] _rest1201) => {
MC[] _mc1216 = _mc;
IC[] _ic1217 = _ic;
V busyTo_1206 = default;
if (_self1199.IsNullish) _self1199 = GlobalV;
busyTo_1206 = Add(InvokeSpread(GV("Math", ref _ic1217[190]), "max", new ArrBuilder().Add(Add(Add(tNow_107, ((V)(THROW_60))), ((V)(2400D)))).Spread(InvokeC(balls_99, "map", ref _mc1216[89], Fn((V _arrowThis1214, int _argc1207, V b_1213, V _a1210, V _a1211, V _a1212, V[] _rest1208) => {
IC[] _ic1215 = _ic;
return Add(GetC(b_1213, "tl", ref _ic1215[188]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_108) ? Add(GetC(thr_108, "tL", ref _ic1217[189]), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1217[191]), 20D) && SEqN(GetC(M_76, "t1", ref _ic1217[192]), double.PositiveInfinity)) && !(Truthy(GetC(api_136, "_still", ref _ic1217[193]))))) {
SetC(M_76, "t1", busyTo_1206, ref _ic1217[194]);
Call(GV("setTimeout", ref _ic1217[199]), V.Undef, Fn((V _arrowThis1233, int _argc1227, V _a1229, V _a1230, V _a1231, V _a1232, V[] _rest1228) => {
MC[] _mc1235 = _mc;
IC[] _ic1234 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1234[197]))) {
InvokeC(ctx_37, "toast", ref _mc1235[91], ((V)("The hoop moves! Keep shooting")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_76, "t1", ref _ic1217[198])) - ToNum(tNow_107))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1217[200]), 50D) && LtN(GetC(M_76, "t1", ref _ic1217[201]), double.PositiveInfinity)) && SEqN(GetC(M_76, "t2", ref _ic1217[202]), double.PositiveInfinity))) {
SetC(M_76, "t2", ((V)(Max(ToNum(busyTo_1206), ToNum(Add(GetC(M_76, "t1", ref _ic1217[203]), ((V)(1500D))))))), ref _ic1217[204]);
}
return default;
}, 0, "schedule", false);
redraw_130 = Fn((V _self1236, int _argc1237, V lo_1243, V _a1240, V _a1241, V _a1242, V[] _rest1238) => {
IC[] _ic1244 = _ic;
if (_self1236.IsNullish) _self1236 = GlobalV;
SetC(court_78, "innerHTML", ((V)("")), ref _ic1244[205]);
Call(drawCourt_79, V.Undef, court_78, lo_1243);
return default;
}, 1, "redraw", false);
startMove_131 = Fn((V _self1245, int _argc1246, V t_1252, V _a1249, V _a1250, V _a1251, V[] _rest1247) => {
MC[] _mc1270 = _mc;
IC[] _ic1271 = _ic;
double to_1253 = 0;
V a1_1254 = default;
V d1_1255 = default;
if (_self1245.IsNullish) _self1245 = GlobalV;
to_1253 = ((spot_126 + 1D) % ToNum(GetLen(SPOTS_124)));
{ V _t1256 = GetIdx(SPOTS_124, to_1253);
{ V _t1257 = ListOf(_t1256);
{ V _t1258 = GetIdx(_t1257, 0D);
a1_1254 = _t1258; }
{ V _t1259 = GetIdx(_t1257, 1D);
d1_1255 = _t1259; }
} }
InvokeC(balls_99, "forEach", ref _mc1270[94], Fn((V _arrowThis1267, int _argc1260, V b_1266, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
MC[] _mc1269 = _mc;
IC[] _ic1268 = _ic;
InvokeC(GetC(b_1266, "g", ref _ic1268[206]), "remove", ref _mc1269[92]);
InvokeC(GetC(b_1266, "sh", ref _ic1268[207]), "remove", ref _mc1269[93]);
return default;
}, 1, "", true));
balls_99 = Arr();
mv_129 = Lit(ref _sh[128], _ln[128], t_1252, GetC(V_53, "a", ref _ic1271[208]), GetC(V_53, "d", ref _ic1271[209]), a1_1254, d1_1255, ((V)(Sign((ToNum(a1_1254) - ToNum(GetC(V_53, "a", ref _ic1271[210])))))), ((V)(H1272(ToNum(GetC(V_53, "a", ref _ic1271[211])), ToNum(a1_1254)))), ((V)(0D)));
spot_126 = to_1253;
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
InvokeC(GetC(court_78, "classList", ref _ic1271[212]), "add", ref _mc1270[95], ((V)("yg-cam")));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1271[213]) is var _t1275 && !Truthy(_t1275) ? _t1275 : GetC(ctx_37, "playing", ref _ic1271[214])))) {
InvokeC(ctx_37, "addTime", ref _mc1270[96], ((V)((ToNum(GetC(mv_129, "ms", ref _ic1271[215])) / 1000D))));
}
InvokeC(ctx_37, "toast", ref _mc1270[97], ((V)("New spot!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_132 = Fn((V _self1276, int _argc1277, V t_1283, V _a1280, V _a1281, V _a1282, V[] _rest1278) => {
MC[] _mc1287 = _mc;
IC[] _ic1286 = _ic;
V u_1284 = default;
V e_1285 = default;
if (_self1276.IsNullish) _self1276 = GlobalV;
if (!(Truthy(mv_129))) {
return default;
}
u_1284 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1283) - ToNum(GetC(mv_129, "t0", ref _ic1286[216]))) / ToNum(GetC(mv_129, "ms", ref _ic1286[217]))))), ((V)(0D)), ((V)(1D)));
e_1285 = Call(SM_64, V.Undef, u_1284);
Call(setView_72, V.Undef, Call(lerp_19, V.Undef, GetC(mv_129, "a0", ref _ic1286[218]), GetC(mv_129, "a1", ref _ic1286[219]), e_1285), Call(lerp_19, V.Undef, GetC(mv_129, "d0", ref _ic1286[220]), GetC(mv_129, "d1", ref _ic1286[221]), e_1285));
lastHx_90 = V.Null;
if (GeN(u_1284, 1D)) {
mv_129 = V.Null;
InvokeC(GetC(court_78, "classList", ref _ic1286[222]), "remove", ref _mc1287[98], ((V)("yg-cam")));
Call(redraw_130, V.Undef, (false ? V.True : V.False));
} else {
Call(redraw_130, V.Undef, (!(!(Truthy(GetC(YG_16, "camLite", ref _ic1286[223])))) ? V.True : V.False));
}
return default;
}, 1, "stepMove", false);
goSpot_133 = Fn((V _self1288, int _argc1289, V i_1295, V _a1292, V _a1293, V _a1294, V[] _rest1290) => {
MC[] _mc1299 = _mc;
IC[] _ic1298 = _ic;
V a_1296 = default;
V d_1297 = default;
if (_self1288.IsNullish) _self1288 = GlobalV;
if (Truthy(mv_129)) {
mv_129 = V.Null;
InvokeC(GetC(court_78, "classList", ref _ic1298[224]), "remove", ref _mc1299[99], ((V)("yg-cam")));
}
spot_126 = (ToNum(i_1295) % ToNum(GetLen(SPOTS_124)));
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
{ V _t1300 = GetIdx(SPOTS_124, spot_126);
{ V _t1301 = ListOf(_t1300);
{ V _t1302 = GetIdx(_t1301, 0D);
a_1296 = _t1302; }
{ V _t1303 = GetIdx(_t1301, 1D);
d_1297 = _t1303; }
} }
if (Truthy((((SEq(a_1296, GetC(V_53, "a", ref _ic1298[225])) && SEq(d_1297, GetC(V_53, "d", ref _ic1298[226]))) ? V.True : V.False) is var _t1304 && !Truthy(_t1304) ? _t1304 : GetC(court_78, "firstChild", ref _ic1298[227])))) {
return default;
}
Call(setView_72, V.Undef, a_1296, d_1297);
lastHx_90 = V.Null;
Call(redraw_130, V.Undef, (false ? V.True : V.False));
return default;
}, 1, "goSpot", false);
poseMe_134 = Fn((V _self1305, int _argc1306, V t_1312, V _a1309, V _a1310, V _a1311, V[] _rest1307) => {
MC[] _mc1334 = _mc;
IC[] _ic1320 = _ic;
V E_1313 = default;
double tc_1314 = 0;
double tm_1315 = 0;
double yw_1316 = 0;
if (_self1305.IsNullish) _self1305 = GlobalV;
E_1313 = Lit(ref _sh[129], _ln[129], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_108)) {
V u_1317 = default;
V k_1318 = default;
V w_1319 = default;
u_1317 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1312) - ToNum(GetC(thr_108, "t0", ref _ic1320[228]))) / Max(1D, (ToNum(GetC(thr_108, "tL", ref _ic1320[229])) - ToNum(GetC(thr_108, "t0", ref _ic1320[230]))))))), ((V)(0D)), ((V)(1D)));
k_1318 = GetC(thr_108, "k", ref _ic1320[231]);
w_1319 = Lit(ref _sh[130], _ln[130], ((V)((128D - (34D * ToNum(k_1318))))), ((V)((128D - (34D * ToNum(k_1318))))), ((V)(((-1.6) * ToNum(k_1318)))), ((V)((0.12 * ToNum(k_1318)))));
E_1313 = Lit(ref _sh[131], _ln[131], Call(lerp_19, V.Undef, GetC(w_1319, "armL", ref _ic1320[232]), ((V)(172D)), ((V)(H1321(ToNum(u_1317))))), Call(lerp_19, V.Undef, GetC(w_1319, "armR", ref _ic1320[233]), ((V)(172D)), ((V)(H1321(ToNum(u_1317))))), Call(lerp_19, V.Undef, GetC(w_1319, "lift", ref _ic1320[234]), ((V)(7D)), ((V)(H1321(ToNum(u_1317))))), Call(lerp_19, V.Undef, GetC(w_1319, "sq", ref _ic1320[235]), ((V)((-0.1))), ((V)(H1321(ToNum(u_1317))))), ((V)(((ToNum(GetC(thr_108, "a", ref _ic1320[236])) * 6D) * (1D - ToNum(u_1317))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_109 is var _t1323 && !Truthy(_t1323) ? _t1323 : (((ToNum(t_1312) - ToNum(GetC(lastThrow_109, "tL", ref _ic1320[237]))) < 900D) ? V.True : V.False)))) {
double tt_1324 = 0;
double up_1325 = 0;
tt_1324 = (ToNum(t_1312) - ToNum(GetC(lastThrow_109, "tL", ref _ic1320[238])));
up_1325 = ((tt_1324 < 360D) ? 1D : (1D - ToNum(Call(SM_64, V.Undef, ((V)(((tt_1324 - 360D) / 360D)))))));
SetC(E_1313, "armL", SetC(E_1313, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1325))), ref _ic1320[239]), ref _ic1320[240]);
SetC(E_1313, "lift", ((V)(((tt_1324 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1324 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_64, V.Undef, ((V)((tt_1324 / 380D))))))) : 0D))), ref _ic1320[241]);
SetC(E_1313, "sq", ((V)(((tt_1324 < 380D) ? ((-0.1) * (1D - (tt_1324 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1324 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic1320[242]);
}
}
if (Truthy((held_100 is var _t1326 && !Truthy(_t1326) ? _t1326 : (!(Truthy(thr_108)) ? V.True : V.False)))) {
double k_1327 = 0;
V kk_1328 = default;
V born_1329 = default;
k_1327 = (Truthy(mv_129) ? 0D : READY_61);
kk_1328 = SetC(held_100, "kk", Call(lerp_19, V.Undef, (GetC(held_100, "kk", ref _ic1320[243]) is var _t1330 && Truthy(_t1330) ? _t1330 : ((V)(0D))), ((V)(k_1327)), ((V)(0.2))), ref _ic1320[244]);
born_1329 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1312) - ToNum(GetC(held_100, "born", ref _ic1320[245]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_1313, "armL", Call(lerp_19, V.Undef, GetC(E_1313, "armL", ref _ic1320[246]), ((V)((128D - (34D * ToNum(kk_1328))))), born_1329), ref _ic1320[247]);
SetC(E_1313, "armR", Call(lerp_19, V.Undef, GetC(E_1313, "armR", ref _ic1320[248]), ((V)((128D - (34D * ToNum(kk_1328))))), born_1329), ref _ic1320[249]);
OpSetC(E_1313, "sq", 0, ((V)((0.12 * ToNum(kk_1328)))), ref _ic1320[250]);
OpSetC(E_1313, "lift", 0, ((V)(((-1.6) * ToNum(kk_1328)))), ref _ic1320[251]);
OpSetC(E_1313, "tilt", 0, ((V)(((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(tg_113, "u", ref _ic1320[252])) * 1.5))), ((V)((-1D))), ((V)(1D)))) * 3D) * ToNum(born_1329)))), ref _ic1320[253]);
}
tc_1314 = (ToNum(t_1312) - ToNum(cheerT_104));
if ((tc_1314 < 700D)) {
double u_1331 = 0;
double s_1332 = 0;
u_1331 = (tc_1314 / 700D);
s_1332 = FdLibm.Sin((u_1331 * System.Math.PI));
OpSetC(E_1313, "lift", 0, ((V)((s_1332 * 9D))), ref _ic1320[254]);
SetC(E_1313, "armL", Call(lerp_19, V.Undef, GetC(E_1313, "armL", ref _ic1320[255]), ((V)((150D + (20D * FdLibm.Sin((tc_1314 / 60D)))))), ((V)(s_1332))), ref _ic1320[256]);
SetC(E_1313, "armR", Call(lerp_19, V.Undef, GetC(E_1313, "armR", ref _ic1320[257]), ((V)((150D - (20D * FdLibm.Sin((tc_1314 / 60D)))))), ((V)(s_1332))), ref _ic1320[258]);
SetC(E_1313, "smile", ((V)(s_1332)), ref _ic1320[259]);
}
tm_1315 = (ToNum(t_1312) - ToNum(missT_105));
if (((tm_1315 < 600D) && (tc_1314 > 700D))) {
double s_1333 = 0;
s_1333 = FdLibm.Sin(((tm_1315 / 600D) * System.Math.PI));
OpSetC(E_1313, "sq", 0, ((V)((0.05 * s_1333))), ref _ic1320[260]);
OpSetC(E_1313, "armL", 1, ((V)((14D * s_1333))), ref _ic1320[261]);
OpSetC(E_1313, "armR", 1, ((V)((14D * s_1333))), ref _ic1320[262]);
}
InvokeC(me_96, "pose", ref _mc1334[100], E_1313);
yw_1316 = (((180D - ((ToNum(Add(PH0_70, GetC(V_53, "a", ref _ic1320[263]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1312) / 900D)) * 4D)) + (ToNum(GetC(E_1313, "tilt", ref _ic1320[264])) * 0.6));
if (Truthy(mv_129)) {
V u_1335 = default;
double w_1336 = 0;
u_1335 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1312) - ToNum(GetC(mv_129, "t0", ref _ic1320[265]))) / ToNum(GetC(mv_129, "ms", ref _ic1320[266]))))), ((V)(0D)), ((V)(1D)));
w_1336 = FdLibm.Sin((System.Math.PI * ToNum(u_1335)));
yw_1316 = (yw_1316 - ((ToNum(GetC(mv_129, "dir", ref _ic1320[267])) * 72D) * w_1336));
InvokeC(me_96, "walk", ref _mc1334[101], ((V)((ToNum(t_1312) - ToNum((GetC(mv_129, "lt", ref _ic1320[268]) is var _t1337 && Truthy(_t1337) ? _t1337 : t_1312))))), ((V)((0.4 + (0.6 * w_1336)))), ((V)(0D)));
SetC(mv_129, "lt", t_1312, ref _ic1320[269]);
}
InvokeC(me_96, "yaw", ref _mc1334[102], ((V)(yw_1316)));
return default;
}, 1, "poseMe", false);
pawsAt_135 = FnTup((V _self1338, int _argc1339, V _a1341, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
IC[] _ic1354 = _ic;
V I_1345 = default;
V L_1346 = default;
V R_1347 = default;
V sz_1348 = default;
double sx_1349 = 0;
double sy_1350 = 0;
V zc_1351 = default;
Tup p0_1352 = default;
Tup w_1353 = default;
if (_self1338.IsNullish) _self1338 = GlobalV;
I_1345 = GetC(me_96, "I", ref _ic1354[270]);
L_1346 = ((I_1345 is var _t1355 && !Truthy(_t1355) ? _t1355 : GetC(I_1345, "W", ref _ic1354[271])) is var _t1356 && !Truthy(_t1356) ? _t1356 : GetC(GetC(I_1345, "W", ref _ic1354[272]), "pawL", ref _ic1354[273]));
R_1347 = ((I_1345 is var _t1357 && !Truthy(_t1357) ? _t1357 : GetC(I_1345, "W", ref _ic1354[274])) is var _t1358 && !Truthy(_t1358) ? _t1358 : GetC(GetC(I_1345, "W", ref _ic1354[275]), "pawR", ref _ic1354[276]));
if (((!(Truthy(L_1346)) || !(Truthy(R_1347))) || !(IsFiniteV(Add(Add(Add(GetI(L_1346, 0), GetI(L_1346, 1)), GetI(R_1347, 0)), GetI(R_1347, 1)))))) {
return Tup.Of(V.Null);
}
sz_1348 = GetC(me_96, "size", ref _ic1354[277]);
sx_1349 = ((ToNum(GetC(me_96, "x", ref _ic1354[278])) - (ToNum(sz_1348) / 2D)) + ((ToNum(Add(GetI(L_1346, 0), GetI(R_1347, 0))) / 200D) * ToNum(sz_1348)));
sy_1350 = ((ToNum(GetC(me_96, "y", ref _ic1354[279])) - (ToNum(sz_1348) * 0.93)) + ((ToNum(Add(GetI(L_1346, 1), GetI(R_1347, 1))) / 200D) * ToNum(sz_1348)));
zc_1351 = CallT(toC_54, V.Undef, GetI(HOLD_67, 0), GetI(HOLD_67, 2)).Get(1);
p0_1352 = CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), zc_1351);
w_1353 = CallT(fromC_55, V.Undef, ((V)(((sx_1349 - ToNum(p0_1352.Get(0))) / ToNum(p0_1352.Get(2))))), zc_1351);
return new Tup(w_1353.Get(0), ((V)((((ToNum(p0_1352.Get(1)) - sy_1350) / ToNum(p0_1352.Get(2))) + (BR_43 * 0.3)))), w_1353.Get(1));
return default;
}, 0, "pawsAt", false);
{ V _t1359 = ctx_37;
if (_t1359.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1359));
{ V _t1360 = Get(_t1359, "bg");
bg_38 = _t1360; }
{ V _t1361 = Get(_t1359, "W");
W_39 = _t1361; }
{ V _t1362 = Get(_t1359, "H");
H_40 = _t1362; } }
P0_41 = InvokeC(YG_16, "cam", ref _mc1363[103], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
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
V_53 = Lit(ref _sh[132], _ln[132], ((V)(0D)), ((V)(D0_52)), ((V)(1D)), ((V)(0D)));
toC_54 = FnTup((V _arrowThis1372, int _argc1364, V x_1370, V z_1371, V _a1368, V _a1369, V[] _rest1365) => {
IC[] _ic1374 = _ic;
double dz_1373 = 0;
dz_1373 = (ToNum(z_1371) - RZ_47);
return new Tup(((V)(((ToNum(x_1370) * ToNum(GetC(V_53, "c", ref _ic1374[280]))) + (dz_1373 * ToNum(GetC(V_53, "s", ref _ic1374[281])))))), ((V)((((ToNum(Add(((V)(RZ_47)), GetC(V_53, "d", ref _ic1374[282]))) - D0_52) - (ToNum(x_1370) * ToNum(GetC(V_53, "s", ref _ic1374[283])))) + (dz_1373 * ToNum(GetC(V_53, "c", ref _ic1374[284])))))));
return default;
}, 2, "", true);
fromC_55 = FnTup((V _arrowThis1383, int _argc1375, V x_1381, V z_1382, V _a1379, V _a1380, V[] _rest1376) => {
IC[] _ic1385 = _ic;
double zr_1384 = 0;
zr_1384 = (((ToNum(z_1382) - RZ_47) - ToNum(GetC(V_53, "d", ref _ic1385[285]))) + D0_52);
return new Tup(((V)(((ToNum(x_1381) * ToNum(GetC(V_53, "c", ref _ic1385[286]))) - (zr_1384 * ToNum(GetC(V_53, "s", ref _ic1385[287])))))), ((V)(((RZ_47 + (ToNum(x_1381) * ToNum(GetC(V_53, "s", ref _ic1385[288])))) + (zr_1384 * ToNum(GetC(V_53, "c", ref _ic1385[289])))))));
return default;
}, 2, "", true);
P_56 = Fn((V _arrowThis1395, int _argc1386, V x_1392, V y_1393, V z_1394, V _a1391, V[] _rest1387) => {
Tup c_1396 = default;
c_1396 = CallT(toC_54, V.Undef, x_1392, z_1394);
return Call(P0_41, V.Undef, c_1396.Get(0), y_1393, c_1396.Get(1));
return default;
}, 3, "", true);
FZ_57 = 0.95;
PX_58 = 0D;
TH_59 = ((62D * System.Math.PI) / 180D);
THROW_60 = 120D;
READY_61 = 0D;
DT_62 = (1D / 240D);
LIFE_63 = 3.2;
SM_64 = GetC(YG_16, "SM", ref _ic1397[290]);
eo_65 = Fn((V _arrowThis1404, int _argc1398, V u_1322, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
return ((V)((1D - ((1D - ToNum(u_1322)) * (1D - ToNum(u_1322))))));
}, 1, "", true);
ei_66 = Fn((V _arrowThis1412, int _argc1405, V u_1411, V _a1408, V _a1409, V _a1410, V[] _rest1406) => {
return ((V)((ToNum(u_1411) * ToNum(u_1411))));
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
M_76 = Lit(ref _sh[133], _ln[133], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_77 = Fn((V _arrowThis1420, int _argc1413, V t_1419, V _a1416, V _a1417, V _a1418, V[] _rest1414) => {
IC[] _ic1423 = _ic;
double a_1421 = 0;
double ph_1422 = 0;
if (Truthy((GetC(api_136, "_still", ref _ic1423[291]) is var _t1424 && Truthy(_t1424) ? _t1424 : (Le(t_1419, GetC(M_76, "t1", ref _ic1423[292])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1421 = (AMP_73 * Min(1D, ((ToNum(t_1419) - ToNum(GetC(M_76, "t1", ref _ic1423[293]))) / 1500D)));
ph_1422 = (Le(t_1419, GetC(M_76, "t2", ref _ic1423[298])) ? (((ToNum(t_1419) - ToNum(GetC(M_76, "t1", ref _ic1423[294]))) / 1000D) * W1_74) : ((((ToNum(GetC(M_76, "t2", ref _ic1423[295])) - ToNum(GetC(M_76, "t1", ref _ic1423[296]))) / 1000D) * W1_74) + (((ToNum(t_1419) - ToNum(GetC(M_76, "t2", ref _ic1423[297]))) / 1000D) * W2_75)));
return ((V)((FdLibm.Sin(ph_1422) * a_1421)));
return default;
}, 1, "", true);
court_78 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[134], _ln[134], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1397[299]), "insertBefore", ref _mc1363[104], court_78, bg_38);
Call(drawCourt_79, V.Undef, court_78);
shG_80 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
hoopG_81 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
backG_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
slotB_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
frontG_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
pathG_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
slotH_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
{
V d_1425 = default;
d_1425 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_1425, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1397[300]);
}
hx_87 = ((V)(0D));
netSw_88 = 0D;
netAt_89 = ((V)((-9D)));
lastHx_90 = V.Null;
posAt_95 = FnTup((V _arrowThis1434, int _argc1426, V S1_1432, V t_1433, V _a1430, V _a1431, V[] _rest1427) => {
IC[] _ic1440 = _ic;
V f_1435 = default;
double i_1436 = 0;
double u_1437 = 0;
V A_1438 = default;
V B_1439 = default;
f_1435 = Call(cl_18, V.Undef, ((V)((ToNum(t_1433) / DT_62))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_1432, "pos", ref _ic1440[301]))) - 1.001))));
i_1436 = System.Math.Floor(ToNum(f_1435));
u_1437 = (ToNum(f_1435) - i_1436);
A_1438 = GetIdx(GetC(S1_1432, "pos", ref _ic1440[302]), i_1436);
B_1439 = GetIdx(GetC(S1_1432, "pos", ref _ic1440[303]), (i_1436 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_1438, 0), GetI(B_1439, 0), ((V)(u_1437))), Call(lerp_19, V.Undef, GetI(A_1438, 1), GetI(B_1439, 1), ((V)(u_1437))), Call(lerp_19, V.Undef, GetI(A_1438, 2), GetI(B_1439, 2), ((V)(u_1437))));
return default;
}, 2, "", true);
me_96 = InvokeC(ctx_37, "creature", ref _mc1363[105], GetC(ctx_37, "playerKey", ref _ic1397[304]), Lit(ref _sh[135], _ln[135], ((V)(180D))));
f0_97 = CallT(P_56, V.Undef, ((V)(PX_58)), ((V)(0D)), ((V)((0.25 + FZ_57))));
InvokeC(me_96, "set", ref _mc1363[106], f0_97.Get(0), f0_97.Get(1), ((V)((1.12 * ToNum(f0_97.Get(2))))));
meSh_98 = Invoke(YG_16, "shadow", shG_80, Add(f0_97.Get(0), ((V)(((10D * ToNum(f0_97.Get(2))) / 101.4)))), ((V)((ToNum(f0_97.Get(1)) - 2D))), ((V)(((46D * ToNum(f0_97.Get(2))) / 101.4))), ((V)(0.2)));
balls_99 = Arr();
held_100 = V.Null;
nextAt_101 = ((V)(0D));
streak_102 = 0D;
fire_103 = 0D;
cheerT_104 = ((V)((-9D)));
missT_105 = ((V)((-9D)));
made_106 = 0D;
tNow_107 = ((V)(0D));
thr_108 = V.Null;
lastThrow_109 = V.Null;
clangAt_110 = ((V)(0D));
tg_113 = Lit(ref _sh[136], _ln[136], ((V)((-0.6))), ((V)(1D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)), ((V)((-1D))));
TA_114 = 0.6;
TV_115 = Fn((V _arrowThis1447, int _argc1441, V _a1443, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
IC[] _ic1448 = _ic;
return ((V)((GeN(GetC(ctx_37, "score", ref _ic1448[306]), 50D) ? 0.8 : (LtN(GetC(M_76, "t1", ref _ic1448[305]), double.PositiveInfinity) ? 0.7 : 0.6))));
}, 0, "", true);
SPOTS_124 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_52))), Arr(((V)(32D)), ((V)(D0_52))), Arr(((V)(52D)), ((V)((D0_52 - 0.1)))), Arr(((V)(0D)), ((V)((D0_52 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_52 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_52)))), "map", ref _mc1363[107], FnTup((V _arrowThis1460, int _argc1449, V _a1451, V _a1452, V _a1453, V _a1454, V[] _rest1450) => {
V a_1457 = default;
V d_1459 = default;
{ V _t1455 = ListOf(_a1451);
{ V _t1456 = GetIdx(_t1455, 0D);
a_1457 = _t1456; }
{ V _t1458 = GetIdx(_t1455, 1D);
d_1459 = _t1458; }
}
return new Tup(((V)(((ToNum(a_1457) * System.Math.PI) / 180D))), d_1459);
}, 1, "", true));
moveMs_125 = Fn((V _arrowThis1467, int _argc1461, V a0_1274, V a1_1273, V _a1465, V _a1466, V[] _rest1462) => {
return ((V)(Round((700D + (((14D * System.Math.Abs((ToNum(a1_1273) - ToNum(a0_1274)))) * 180D) / System.Math.PI)))));
}, 2, "", true);
spot_126 = 0D;
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
mv_129 = V.Null;
api_136 = NewObj(19).Put("start", Fn((V _self1468, int _argc1469, V _a1471, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
MC[] _mc1485 = _mc;
IC[] _ic1486 = _ic;
if (_self1468.IsNullish) _self1468 = GlobalV;
Call(goSpot_133, V.Undef, ((V)(0D)));
if (!(Truthy(held_100))) {
held_100 = Call(mkBall_111, V.Undef);
}
InvokeC(balls_99, "forEach", ref _mc1485[110], Fn((V _arrowThis1482, int _argc1475, V b_1481, V _a1478, V _a1479, V _a1480, V[] _rest1476) => {
MC[] _mc1484 = _mc;
IC[] _ic1483 = _ic;
InvokeC(GetC(b_1481, "g", ref _ic1483[307]), "remove", ref _mc1484[108]);
InvokeC(GetC(b_1481, "sh", ref _ic1483[308]), "remove", ref _mc1484[109]);
return default;
}, 1, "", true));
balls_99 = Arr();
streak_102 = 0D;
fire_103 = 0D;
made_106 = 0D;
SetC(M_76, "t1", SetC(M_76, "t2", ((V)(double.PositiveInfinity)), ref _ic1486[309]), ref _ic1486[310]);
hx_87 = ((V)(0D));
lastHx_90 = V.Null;
thr_108 = V.Null;
SetC(tg_113, "u", ((V)((-0.6))), ref _ic1486[311]);
SetC(tg_113, "dir", ((V)(1D)), ref _ic1486[312]);
SetC(tg_113, "lt", ((V)((-1D))), ref _ic1486[313]);
SetC(tg_113, "ok", ((V)(0D)), ref _ic1486[314]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1486[315]);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1487, int _argc1488, V _a1490, V _a1491, V _a1492, V _a1493, V[] _rest1489) => {
IC[] _ic1494 = _ic;
if (_self1487.IsNullish) _self1487 = GlobalV;
if (Truthy((mv_129 is var _t1495 && Truthy(_t1495) ? _t1495 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1494[316]))) ? V.True : V.False)))) {
return default;
}
Call(shoot_119, V.Undef);
return default;
}, 0, "down", false)).Put("key", Fn((V _self1496, int _argc1497, V k_1503, V dn_1504, V _a1501, V _a1502, V[] _rest1498) => {
IC[] _ic1506 = _ic;
if (_self1496.IsNullish) _self1496 = GlobalV;
if (Truthy((dn_1504 is var _t1505 && !Truthy(_t1505) ? _t1505 : ((SEqS(k_1503, " ") || SEqS(k_1503, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy(GetC(ctx_37, "playing", ref _ic1506[317]))) {
Call(shoot_119, V.Undef);
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_shoot", Fn((V _arrowThis1513, int _argc1507, V _a1509, V _a1510, V _a1511, V _a1512, V[] _rest1508) => {
return Call(shoot_119, V.Undef);
}, 0, "_shoot", true)).Put("_tg", Fn((V _arrowThis1520, int _argc1514, V _a1516, V _a1517, V _a1518, V _a1519, V[] _rest1515) => {
IC[] _ic1521 = _ic;
return Lit(ref _sh[137], _ln[137], Add(hx_87, GetC(tg_113, "u", ref _ic1521[318])), GetC(tg_113, "u", ref _ic1521[319]), GetC(tg_113, "ok", ref _ic1521[320]), GetC(tg_113, "dir", ref _ic1521[321]));
}, 0, "_tg", true)).Put("_tgAt", Fn((V _arrowThis1529, int _argc1522, V u_1528, V _a1525, V _a1526, V _a1527, V[] _rest1523) => {
IC[] _ic1530 = _ic;
SetC(tg_113, "u", u_1528, ref _ic1530[322]);
return default;
}, 1, "_tgAt", true)).Put("_sim", Fn((V _arrowThis1538, int _argc1531, V d_1537, V _a1534, V _a1535, V _a1536, V[] _rest1532) => {
IC[] _ic1542 = _ic;
V tL_1539 = default;
V A1_1540 = default;
V S1_1541 = default;
tL_1539 = Add(tNow_107, ((V)(THROW_60)));
A1_1540 = Call(aimAt_94, V.Undef, d_1537, tL_1539);
S1_1541 = Call(sim_93, V.Undef, GetC(A1_1540, "v", ref _ic1542[323]), GetC(A1_1540, "ph", ref _ic1542[324]), tL_1539);
return Lit(ref _sh[138], _ln[138], GetC(S1_1541, "scored", ref _ic1542[325]), GetC(S1_1541, "swish", ref _ic1542[326]));
return default;
}, 1, "_sim", true)).Put("_balls", Fn((V _arrowThis1549, int _argc1543, V _a1545, V _a1546, V _a1547, V _a1548, V[] _rest1544) => {
MC[] _mc1559 = _mc;
return InvokeC(balls_99, "map", ref _mc1559[111], FnTup((V _arrowThis1557, int _argc1550, V b_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
IC[] _ic1558 = _ic;
return new Tup(GetC(GetC(b_1556, "S", ref _ic1558[327]), "scored", ref _ic1558[328]), GetC(b_1556, "fired", ref _ic1558[329]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_76).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1566, int _argc1560, V _a1562, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
return ((((!(!(Truthy(held_100))) && !(Truthy(thr_108))) && !(Truthy(mv_129))) && !(Truthy(wantMove_128))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1567, int _argc1568, V _a1570, V _a1571, V _a1572, V _a1573, V[] _rest1569) => {
MC[] _mc1574 = _mc;
if (_self1567.IsNullish) _self1567 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc1574[112], Lit(ref _sh[139], _ln[139], ((V)(JsStrBuf.Begin().N(made_106).S(" basket").S(((made_106 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1575, int _argc1576, V st_1582, V _a1579, V _a1580, V _a1581, V[] _rest1577) => {
if (_self1575.IsNullish) _self1575 = GlobalV;
if (GeN(st_1582, 2D)) {
cheerT_104 = tNow_107;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1583, int _argc1584, V _a1586, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
MC[] _mc1590 = _mc;
if (_self1583.IsNullish) _self1583 = GlobalV;
InvokeC(court_78, "remove", ref _mc1590[113]);
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1597, int _argc1591, V _a1593, V _a1594, V _a1595, V _a1596, V[] _rest1592) => {
IC[] _ic1598 = _ic;
return Lit(ref _sh[140], _ln[140], ((V)(spot_126)), ((V)(atSpot_127)), GetC(V_53, "a", ref _ic1598[330]), GetC(V_53, "d", ref _ic1598[331]), (!(!(Truthy(mv_129))) ? V.True : V.False), (Truthy(mv_129) ? GetC(mv_129, "ms", ref _ic1598[332]) : ((V)(0D))));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1606, int _argc1599, V i_1605, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
return Call(goSpot_133, V.Undef, i_1605);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1613, int _argc1607, V _a1609, V _a1610, V _a1611, V _a1612, V[] _rest1608) => {
if (!(Truthy(mv_129))) {
Call(startMove_131, V.Undef, tNow_107);
Call(stepMove_132, V.Undef, tNow_107);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1620, int _argc1614, V _a1616, V _a1617, V _a1618, V _a1619, V[] _rest1615) => {
return tNow_107;
}, 0, "_now", true)).Put("update", Fn((V _self1621, int _argc1622, V dt_1628, V t_1629, V _a1626, V _a1627, V[] _rest1623) => {
MC[] _mc1643 = _mc;
IC[] _ic1632 = _ic;
if (_self1621.IsNullish) _self1621 = GlobalV;
tNow_107 = t_1629;
hx_87 = Call(hxAt_77, V.Undef, t_1629);
Call(schedule_123, V.Undef);
if (Truthy(((((wantMove_128 is var _t1630 && !Truthy(_t1630) ? _t1630 : (!(Truthy(mv_129)) ? V.True : V.False)) is var _t1631 && !Truthy(_t1631) ? _t1631 : (!(Truthy(thr_108)) ? V.True : V.False)) is var _t1633 && !Truthy(_t1633) ? _t1633 : GetC(ctx_37, "playing", ref _ic1632[333])) is var _t1644 && !Truthy(_t1644) ? _t1644 : InvokeC(balls_99, "every", ref _mc1643[114], Fn((V _arrowThis1641, int _argc1634, V b_1640, V _a1637, V _a1638, V _a1639, V[] _rest1635) => {
IC[] _ic1642 = _ic;
return (Truthy(GetC(GetC(b_1640, "S", ref _ic1642[338]), "scored", ref _ic1642[339])) ? (Gt(((V)(((ToNum(t_1629) - ToNum(GetC(b_1640, "tl", ref _ic1642[334]))) / 1000D))), Add(GetC(GetC(b_1640, "S", ref _ic1642[335]), "tScore", ref _ic1642[336]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1640, "missed", ref _ic1642[337]));
}, 1, "", true))))) {
Call(startMove_131, V.Undef, t_1629);
}
Call(stepMove_132, V.Undef, t_1629);
if (Truthy(((((!(Truthy(held_100)) && !(Truthy(thr_108))) && Gt(t_1629, nextAt_101)) ? V.True : V.False) is var _t1645 && !Truthy(_t1645) ? _t1645 : GetC(ctx_37, "playing", ref _ic1632[340])))) {
held_100 = Call(mkBall_111, V.Undef);
SetC(held_100, "pop", ((V)(0D)), ref _ic1632[341]);
}
if (Truthy((held_100 is var _t1646 && !Truthy(_t1646) ? _t1646 : (!GetC(held_100, "pop", ref _ic1632[342]).IsNullish ? V.True : V.False)))) {
SetC(held_100, "pop", ((V)(Min(1D, ((ToNum(t_1629) - ToNum(GetC(held_100, "born", ref _ic1632[343]))) / 220D)))), ref _ic1632[344]);
if (GeN(GetC(held_100, "pop", ref _ic1632[345]), 1D)) {
SetC(held_100, "pop", V.Null, ref _ic1632[346]);
}
}
if (Truthy((thr_108 is var _t1647 && !Truthy(_t1647) ? _t1647 : (Ge(t_1629, GetC(thr_108, "tL", ref _ic1632[347])) ? V.True : V.False)))) {
Call(launch_120, V.Undef);
}
if (Truthy(held_100)) {
if (Truthy(thr_108)) {
V u_1648 = default;
double e_1649 = 0;
u_1648 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1629) - ToNum(GetC(thr_108, "t0", ref _ic1632[348]))) / Max(1D, (ToNum(GetC(thr_108, "tL", ref _ic1632[349])) - ToNum(GetC(thr_108, "t0", ref _ic1632[350]))))))), ((V)(0D)), ((V)(1D)));
e_1649 = H1650(ToNum(u_1648));
SetC(held_100, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1632[351]), 0), GetI(REL_68, 0), ((V)(e_1649))), ref _ic1632[352]);
SetC(held_100, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1632[353]), 1), GetI(REL_68, 1), ((V)(e_1649))), ref _ic1632[354]);
SetC(held_100, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1632[355]), 2), GetI(REL_68, 2), ((V)(e_1649))), ref _ic1632[356]);
} else {
V kk_1651 = default;
V pw_1652 = default;
kk_1651 = (GetC(held_100, "kk", ref _ic1632[357]) is var _t1653 && Truthy(_t1653) ? _t1653 : ((V)(0D)));
pw_1652 = Call(pawsAt_135, V.Undef);
if (Truthy(pw_1652)) {
SetC(held_100, "x", GetI(pw_1652, 0), ref _ic1632[358]);
SetC(held_100, "y", GetI(pw_1652, 1), ref _ic1632[359]);
SetC(held_100, "z", GetI(pw_1652, 2), ref _ic1632[360]);
} else {
SetC(held_100, "x", GetI(HOLD_67, 0), ref _ic1632[361]);
SetC(held_100, "y", ((V)(((ToNum(GetI(HOLD_67, 1)) - (0.22 * ToNum(kk_1651))) + ((FdLibm.Sin((ToNum(t_1629) / 400D)) * 0.012) * (1D - ToNum(kk_1651)))))), ref _ic1632[362]);
SetC(held_100, "z", ((V)((ToNum(GetI(HOLD_67, 2)) - (0.05 * ToNum(kk_1651))))), ref _ic1632[363]);
}
SetC(held_100, "fire", ((V)(((fire_103 > 0D) ? 1D : 0D))), ref _ic1632[364]);
}
}
{
foreach (V _k1654 in new JsIter(balls_99)) {
V b_1655 = default;
b_1655 = _k1654;
double tt_1656 = 0;
Tup p_1657 = default;
V behind_1658 = default;
V lay_1659 = default;
tt_1656 = ((ToNum(t_1629) - ToNum(GetC(b_1655, "tl", ref _ic1632[365]))) / 1000D);
p_1657 = CallT(posAt_95, V.Undef, GetC(b_1655, "S", ref _ic1632[366]), ((V)(tt_1656)));
SetC(b_1655, "x", p_1657.Get(0), ref _ic1632[367]);
SetC(b_1655, "y", p_1657.Get(1), ref _ic1632[368]);
SetC(b_1655, "z", p_1657.Get(2), ref _ic1632[369]);
SetC(b_1655, "spin", ((V)((tt_1656 * 9D))), ref _ic1632[370]);
while ((Lt(GetC(b_1655, "fired", ref _ic1632[371]), GetLen(GetC(GetC(b_1655, "S", ref _ic1632[372]), "ev", ref _ic1632[373]))) && LeN(GetI(GetK(GetC(GetC(b_1655, "S", ref _ic1632[374]), "ev", ref _ic1632[375]), GetC(b_1655, "fired", ref _ic1632[376])), 0), tt_1656))) {
V e_1660 = default;
e_1660 = GetI(GetIdx(GetC(GetC(b_1655, "S", ref _ic1632[377]), "ev", ref _ic1632[378]), IncM(b_1655, "fired", 1D, false)), 1);
if (SEqS(e_1660, "rim")) {
if (((ToNum(t_1629) - ToNum(clangAt_110)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1643[115]);
clangAt_110 = t_1629;
}
} else {
if ((SEqS(e_1660, "board") || SEqS(e_1660, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1643[116]);
} else {
if (SEqS(e_1660, "basket")) {
Call(basket_121, V.Undef, b_1655);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1655, "S", ref _ic1632[379]), "scored", ref _ic1632[380]))) && !(Truthy(GetC(b_1655, "missed", ref _ic1632[381])))) && ((tt_1656 >= 2.2) || (GeN(GetC(GetC(b_1655, "S", ref _ic1632[382]), "tGround", ref _ic1632[383]), 0D) && Ge(((V)(tt_1656)), GetC(GetC(b_1655, "S", ref _ic1632[384]), "tGround", ref _ic1632[385])))))) {
SetC(b_1655, "missed", ((V)(1D)), ref _ic1632[386]);
Call(missed_122, V.Undef);
}
behind_1658 = ((GtN(CallT(toC_54, V.Undef, GetC(b_1655, "x", ref _ic1632[387]), GetC(b_1655, "z", ref _ic1632[388])).Get(1), (ToNum(CallT(toC_54, V.Undef, ((V)(0D)), ((V)(RZ_47))).Get(1)) - 0.3)) && LtN(GetC(b_1655, "y", ref _ic1632[389]), (RY_46 + 0.9))) ? V.True : V.False);
lay_1659 = (Truthy(behind_1658) ? slotB_83 : slotH_86);
if (!SEq(GetC(GetC(b_1655, "g", ref _ic1632[390]), "parentNode", ref _ic1632[391]), lay_1659)) {
InvokeC(lay_1659, "appendChild", ref _mc1643[117], GetC(b_1655, "g", ref _ic1632[392]));
}
if (Truthy(((GetC(b_1655, "fire", ref _ic1632[393]) is var _t1661 && !Truthy(_t1661) ? _t1661 : (LtN(InvokeC(GV("Math", ref _ic1632[394]), "random", ref _mc1643[118]), 0.5) ? V.True : V.False)) is var _t1662 && !Truthy(_t1662) ? _t1662 : ((tt_1656 < 1.2) ? V.True : V.False)))) {
Tup s_1663 = default;
s_1663 = CallT(P_56, V.Undef, GetC(b_1655, "x", ref _ic1632[395]), GetC(b_1655, "y", ref _ic1632[396]), GetC(b_1655, "z", ref _ic1632[397]));
Invoke(ctx_37, "burst", s_1663.Get(0), s_1663.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[141], _ln[141], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_99 = InvokeC(balls_99, "filter", ref _mc1643[121], Fn((V _arrowThis1671, int _argc1664, V b_1670, V _a1667, V _a1668, V _a1669, V[] _rest1665) => {
MC[] _mc1673 = _mc;
IC[] _ic1672 = _ic;
if ((((ToNum(t_1629) - ToNum(GetC(b_1670, "tl", ref _ic1672[398]))) / 1000D) > LIFE_63)) {
InvokeC(GetC(b_1670, "g", ref _ic1672[399]), "remove", ref _mc1673[119]);
InvokeC(GetC(b_1670, "sh", ref _ic1672[400]), "remove", ref _mc1673[120]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(slideTarget_116, V.Undef, t_1629);
Call(judge_117, V.Undef, t_1629);
Call(drawTarget_118, V.Undef);
Call(poseMe_134, V.Undef, t_1629);
Call(drawHoop_91, V.Undef, t_1629);
{
foreach (V _k1674 in new JsIter(new ArrBuilder().Add(held_100).Spread(balls_99).V)) {
V b_1675 = default;
b_1675 = _k1674;
if (Truthy(b_1675)) {
Call(drawBall_112, V.Undef, b_1675, t_1629);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_91, V.Undef, ((V)(0D)));
held_100 = Call(mkBall_111, V.Undef);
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
