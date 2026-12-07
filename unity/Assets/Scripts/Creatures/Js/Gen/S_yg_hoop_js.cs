// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // offA (yg-hoop.js:268), called directly
        static double H1153(double a_1154) { return ((FdLibm.Tan(a_1154) * 2.4) * 112D); }
        // eo (yg-hoop.js:41), called directly
        static double H1221(double u_1222) { return (1D - ((1D - u_1222) * (1D - u_1222))); }
        // ei (yg-hoop.js:41), called directly
        static double H1558(double u_1308) { return (u_1308 * u_1308); }
        static readonly IC[] _ic = new IC[447];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
V YG_16 = default;
V S_17 = default;
V cl_18 = default;
V lerp_19 = default;
V r2_20 = default;
V SFX_21 = default;
V ICON_22 = default;
YG_16 = GetC(G("window"), "YardGames", ref _ic[0]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[1])))) || !(Truthy(GetC(YG_16, "cam", ref _ic[2]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
{ V _t23 = YG_16;
if (_t23.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t23));
{ V _t24 = Get(_t23, "S");
S_17 = _t24; }
{ V _t25 = Get(_t23, "cl");
cl_18 = _t25; }
{ V _t26 = Get(_t23, "lerp");
lerp_19 = _t26; }
{ V _t27 = Get(_t23, "r2");
r2_20 = _t27; }
{ V _t28 = Get(_t23, "SFX");
SFX_21 = _t28; } }
ICON_22 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"58\" width=\"120\" height=\"26\" fill=\"#9fdc6e\"/><path d=\"M14 84L36 58H84L106 84Z\" fill=\"#d9d4cc\"/>", "<rect x=\"57\" y=\"22\" width=\"5\" height=\"40\" rx=\"2\" fill=\"#3a3a44\"/><rect x=\"38\" y=\"8\" width=\"44\" height=\"28\" rx=\"3\" fill=\"#fff\" stroke=\"#e8483c\" stroke-width=\"2.5\"/><rect x=\"51\" y=\"18\" width=\"18\" height=\"12\" fill=\"none\" stroke=\"#e8483c\" stroke-width=\"2\"/>", "<ellipse cx=\"60\" cy=\"34\" rx=\"10\" ry=\"3\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"2.4\"/><path d=\"M51 35L54 46H66L69 35M55 35L57 46M65 35L63 46M60 35V46\" stroke=\"#fff\" stroke-width=\"1.2\" fill=\"none\"/>", "<circle cx=\"34\" cy=\"40\" r=\"9\" fill=\"#f07a2e\"/><path d=\"M25 40H43M34 31V49M27.5 33.5Q34 40 27.5 46.5M40.5 33.5Q34 40 40.5 46.5\" stroke=\"#7a3410\" stroke-width=\"1.2\" fill=\"none\"/></svg>")));
InvokeC(YG_16, "add", ref _ic[446], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Pull back to aim \u00b7 green = it goes in \u00b7 let go to throw"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = harder; to the side = aim the other way.")), ((V)("GREEN path = it goes in, RED = it misses. Let go to throw!")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot round the arc. At 20 points the hoop starts to move.")))).Put("make", Fn((V _self29, int _argc30, V ctx_36, V _a33, V _a34, V _a35, V[] _rest31) => {
V bg_37 = default;
V fg_38 = default;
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
double PULL_61 = 0;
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
V vOf_73 = default;
double AMP_74 = 0;
double W1_75 = 0;
double W2_76 = 0;
V M_77 = default;
V hxAt_78 = default;
double courtN_79 = 0;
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
double MOVE_124 = 0;
double spot_125 = 0;
double atSpot_126 = 0;
V wantMove_127 = default;
V mv_128 = default;
V offA_129 = default;
V scD_130 = default;
V place_131 = default;
V startMove_132 = default;
V stepMove_133 = default;
V goSpot_134 = default;
V poseMe_135 = default;
V pawsAt_136 = default;
V api_137 = default;
if (_self29.IsNullish) _self29 = GlobalV;
setView_72 = Fn((V _self138, int _argc139, V a_145, V d_146, V _a143, V _a144, V[] _rest140) => {
double fx_147 = 0;
double fz_148 = 0;
double ux_149 = 0;
V uz_150 = default;
V dz_151 = default;
double dy_152 = 0;
double ct_153 = 0;
if (_self138.IsNullish) _self138 = GlobalV;
Object_assign(V_53, NewObj(4).Put("a", a_145).Put("d", d_146).Put("c", ((V)(FdLibm.Cos(ToNum(a_145))))).Put("s", ((V)(FdLibm.Sin(ToNum(a_145))))).V);
fx_147 = (ToNum(d_146) * ToNum(GetC(V_53, "s", ref _ic[3])));
fz_148 = (RZ_47 - (ToNum(d_146) * ToNum(GetC(V_53, "c", ref _ic[4]))));
ux_149 = (-ToNum(GetC(V_53, "s", ref _ic[5])));
uz_150 = GetC(V_53, "c", ref _ic[6]);
HOLD_67 = Arr(((V)((fx_147 + (ux_149 * 0.11)))), ((V)(1D)), ((V)((fz_148 + (ToNum(uz_150) * 0.11)))));
REL_68 = Arr(((V)((fx_147 + (ux_149 * 0.19)))), ((V)(1.34)), ((V)((fz_148 + (ToNum(uz_150) * 0.19)))));
L0_69 = ((V)(Hypot((0D - ToNum(GetIdx(REL_68, 0D))), ((RZ_47 + 0.03) - ToNum(GetIdx(REL_68, 2D))))));
PH0_70 = ((V)(FdLibm.Atan2((0D - ToNum(GetIdx(REL_68, 0D))), ((RZ_47 + 0.03) - ToNum(GetIdx(REL_68, 2D))))));
dz_151 = L0_69;
dy_152 = (RY_46 - ToNum(GetIdx(REL_68, 1D)));
ct_153 = FdLibm.Cos(TH_59);
vMid_71 = ((V)(System.Math.Sqrt((((G_42 * ToNum(dz_151)) * ToNum(dz_151)) / (((2D * ct_153) * ct_153) * ((ToNum(dz_151) * FdLibm.Tan(TH_59)) - dy_152))))));
return default;
}, 2, "setView", false);
drawCourt_81 = Fn((V _self154, int _argc155, V sv_161, V _a158, V _a159, V _a160, V[] _rest156) => {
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
V props_173 = default;
V prop_174 = default;
Tup cam_175 = default;
double off_176 = 0;
double XM_177 = 0;
V wrap_178 = default;
V pad_179 = default;
V clipId_180 = default;
V yAt_181 = default;
V yF_182 = default;
V yT_183 = default;
V hills_184 = default;
V pa_185 = default;
V fence_186 = default;
if (_self154.IsNullish) _self154 = GlobalV;
NEAR_162 = (0.3 - 2.4);
cpt_163 = FnTup((V _arrowThis200, int _argc187, V _a189, V _a190, V _a191, V _a192, V[] _rest188) => {
Tup c_201 = default;
V x_195 = default;
V z_197 = default;
V y_199 = default;
{ V _t193 = ListOf(_a189);
{ V _t194 = GetIdx(_t193, 0D);
x_195 = _t194; }
{ V _t196 = GetIdx(_t193, 1D);
z_197 = _t196; }
{ V _t198 = GetIdx(_t193, 2D);
y_199 = _t198; }
}
c_201 = CallT(toC_54, V.Undef, x_195, z_197);
return new Tup(c_201.Get(0), (y_199 is var _t202 && Truthy(_t202) ? _t202 : ((V)(0D))), c_201.Get(1));
return default;
}, 1, "", true);
spt_164 = Fn((V _arrowThis210, int _argc203, V c_209, V _a206, V _a207, V _a208, V[] _rest204) => {
Tup s_211 = default;
s_211 = CallT(P0_41, V.Undef, GetIdx(c_209, 0D), GetIdx(c_209, 1D), GetIdx(c_209, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_211.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_211.Get(1))).End()));
return default;
}, 1, "", true);
clipP_165 = Fn((V _arrowThis219, int _argc212, V ps_218, V _a215, V _a216, V _a217, V[] _rest213) => {
V o_220 = default;
o_220 = Arr();
{
double i_221 = 0;
i_221 = 0D;
while (true) {
if (!(Lt(((V)(i_221)), GetC(ps_218, "length", ref _ic[7])))) break;
V A_223 = default;
V B_224 = default;
V ia_225 = default;
V ib_226 = default;
A_223 = GetIdx(ps_218, i_221);
B_224 = GetIdx(ps_218, ((i_221 + 1D) % ToNum(GetC(ps_218, "length", ref _ic[8]))));
ia_225 = (GtN(GetIdx(A_223, 2D), NEAR_162) ? V.True : V.False);
ib_226 = (GtN(GetIdx(B_224, 2D), NEAR_162) ? V.True : V.False);
if (Truthy(ia_225)) {
InvokeC(o_220, "push", ref _ic[9], A_223);
}
if (!SEq(ia_225, ib_226)) {
double u_227 = 0;
u_227 = ((NEAR_162 - ToNum(GetIdx(A_223, 2D))) / (ToNum(GetIdx(B_224, 2D)) - ToNum(GetIdx(A_223, 2D))));
InvokeC(o_220, "push", ref _ic[10], Arr(Add(GetIdx(A_223, 0D), ((V)(((ToNum(GetIdx(B_224, 0D)) - ToNum(GetIdx(A_223, 0D))) * u_227)))), Add(GetIdx(A_223, 1D), ((V)(((ToNum(GetIdx(B_224, 1D)) - ToNum(GetIdx(A_223, 1D))) * u_227)))), ((V)(NEAR_162))));
}
i_221++;
}
}
return o_220;
return default;
}, 1, "", true);
clipL_166 = Fn((V _arrowThis235, int _argc228, V ps_234, V _a231, V _a232, V _a233, V[] _rest229) => {
V @out_236 = default;
V cur_237 = default;
@out_236 = Arr();
cur_237 = Arr();
InvokeC(ps_234, "forEach", ref _ic[14], Fn((V _arrowThis246, int _argc238, V A_244, V i_245, V _a242, V _a243, V[] _rest239) => {
V ia_247 = default;
ia_247 = (GtN(GetIdx(A_244, 2D), NEAR_162) ? V.True : V.False);
if (GtN(i_245, 0D)) {
V B_248 = default;
V ib_249 = default;
B_248 = GetIdx(ps_234, (ToNum(i_245) - 1D));
ib_249 = (GtN(GetIdx(B_248, 2D), NEAR_162) ? V.True : V.False);
if (!SEq(ia_247, ib_249)) {
double u_250 = 0;
u_250 = ((NEAR_162 - ToNum(GetIdx(B_248, 2D))) / (ToNum(GetIdx(A_244, 2D)) - ToNum(GetIdx(B_248, 2D))));
InvokeC(cur_237, "push", ref _ic[11], Arr(Add(GetIdx(B_248, 0D), ((V)(((ToNum(GetIdx(A_244, 0D)) - ToNum(GetIdx(B_248, 0D))) * u_250)))), Add(GetIdx(B_248, 1D), ((V)(((ToNum(GetIdx(A_244, 1D)) - ToNum(GetIdx(B_248, 1D))) * u_250)))), ((V)(NEAR_162))));
if (!(Truthy(ia_247))) {
InvokeC(@out_236, "push", ref _ic[12], cur_237);
cur_237 = Arr();
}
}
}
if (Truthy(ia_247)) {
InvokeC(cur_237, "push", ref _ic[13], A_244);
}
return default;
}, 2, "", true));
if (GtN(GetC(cur_237, "length", ref _ic[15]), 1D)) {
InvokeC(@out_236, "push", ref _ic[16], cur_237);
}
return InvokeC(@out_236, "filter", ref _ic[18], Fn((V _arrowThis258, int _argc251, V c_257, V _a254, V _a255, V _a256, V[] _rest252) => {
return (GtN(GetC(c_257, "length", ref _ic[17]), 1D) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true);
q_167 = Fn((V _arrowThis268, int _argc259, V pts_265, V a_266, V p_267, V _a264, V[] _rest260) => {
V c_269 = default;
c_269 = Call(clipP_165, V.Undef, InvokeC(pts_265, "map", ref _ic[19], cpt_163));
return (LtN(GetC(c_269, "length", ref _ic[22]), 3D) ? V.Null : Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_269, "map", ref _ic[20], spt_164), "join", ref _ic[21], ((V)("L")))).S("Z").End()))).V, a_266), (p_267 is var _t270 && Truthy(_t270) ? _t270 : sv_161)));
return default;
}, 3, "", true);
ln_168 = Fn((V _arrowThis280, int _argc271, V pts_277, V a_278, V p_279, V _a276, V[] _rest272) => {
V r_281 = default;
r_281 = Call(clipL_166, V.Undef, InvokeC(pts_277, "map", ref _ic[23], cpt_163));
return (Truthy(GetC(r_281, "length", ref _ic[28])) ? Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(2).Put("d", InvokeC(InvokeC(r_281, "map", ref _ic[26], Fn((V _arrowThis289, int _argc282, V c_288, V _a285, V _a286, V _a287, V[] _rest283) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_288, "map", ref _ic[24], spt_164), "join", ref _ic[25], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _ic[27], ((V)("")))).Put("fill", ((V)("none"))).V, a_278), (p_279 is var _t290 && Truthy(_t290) ? _t290 : sv_161)) : V.Null);
return default;
}, 3, "", true);
wp_169 = Fn((V _arrowThis299, int _argc291, V x_297, V y_298, V _a295, V _a296, V[] _rest292) => {
return Call(P_56, V.Undef, x_297, y_298, ((V)(GZ_50)));
}, 2, "", true);
wr_170 = Fn((V _arrowThis312, int _argc300, V x0_306, V y0_307, V x1_308, V y1_309, V[] _rest301) => {
V a_310 = default;
V p_311 = default;
a_310 = (_argc300 > 4 ? _rest301[0] : V.Undef);
p_311 = (_argc300 > 5 ? _rest301[1] : V.Undef);
return Call(q_167, V.Undef, Arr(Arr(x0_306, ((V)(GZ_50)), y0_307), Arr(x1_308, ((V)(GZ_50)), y0_307), Arr(x1_308, ((V)(GZ_50)), y1_309), Arr(x0_306, ((V)(GZ_50)), y1_309)), a_310, p_311);
}, 6, "", true);
k0_171 = CallT(P_56, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_50))).Get(2);
kAt_172 = Fn((V _arrowThis321, int _argc313, V x_319, V z_320, V _a317, V _a318, V[] _rest314) => {
Tup c_322 = default;
c_322 = CallT(toC_54, V.Undef, x_319, z_320);
return (GtN(c_322.Get(1), NEAR_162) ? CallT(P0_41, V.Undef, c_322.Get(0), ((V)(0D)), c_322.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
props_173 = Arr();
prop_174 = Fn((V _arrowThis332, int _argc323, V x_329, V z_330, V f_331, V _a328, V[] _rest324) => {
V d_333 = default;
d_333 = CallT(toC_54, V.Undef, x_329, z_330).Get(1);
if (GtN(d_333, (NEAR_162 + 0.6))) {
InvokeC(props_173, "push", ref _ic[29], Arr(d_333, f_331));
}
return default;
}, 3, "", true);
cam_175 = CallT(fromC_55, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_176 = ((FdLibm.Tan(ToNum(GetC(V_53, "a", ref _ic[30]))) * 2.4) * 112D);
XM_177 = (ToNum(W_39) / 2D);
wrap_178 = Fn((V _arrowThis341, int _argc334, V v_340, V _a337, V _a338, V _a339, V[] _rest335) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_340, ((V)(XM_177)))) % ToNum(Add(W_39, ((V)((2D * XM_177)))))))), W_39), ((V)((2D * XM_177))))) % ToNum(Add(W_39, ((V)((2D * XM_177)))))) - XM_177)));
}, 1, "", true);
pad_179 = Call(clipP_165, V.Undef, InvokeC(Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), "map", ref _ic[31], FnTup((V _arrowThis353, int _argc342, V _a344, V _a345, V _a346, V _a347, V[] _rest343) => {
V x_350 = default;
V z_352 = default;
{ V _t348 = ListOf(_a344);
{ V _t349 = GetIdx(_t348, 0D);
x_350 = _t349; }
{ V _t351 = GetIdx(_t348, 1D);
z_352 = _t351; }
}
return CallT(cpt_163, V.Undef, Arr(x_350, z_352, ((V)(0D))));
}, 1, "", true)));
clipId_180 = ((V)(JsStrBuf.Begin().S("hcDrive").N(++courtN_79).End()));
Set(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_161), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fbaf2\"/><stop offset=\"0.6\" stop-color=\"#b6e0fb\"/><stop offset=\"1\" stop-color=\"#e8f6ff\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S("<clipPath id=\"").V(clipId_180).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_179, "map", ref _ic[32], spt_164), "join", ref _ic[33], ((V)("L")))).S("Z\"/></clipPath>").End())));
yAt_181 = Fn((V _arrowThis361, int _argc354, V z_360, V _a357, V _a358, V _a359, V[] _rest355) => {
return CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), z_360).Get(1);
}, 1, "", true);
yF_182 = Call(yAt_181, V.Undef, ((V)(26D)));
yT_183 = Call(yAt_181, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-XM_177)))).Put("y", ((V)((-20D)))).Put("width", Add(W_39, ((V)((2D * XM_177))))).Put("height", Add(yT_183, ((V)(40D)))).Put("fill", ((V)("url(#hcSky)"))).V, sv_161);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", ((V)(90D))).Put("cy", ((V)(40D))).Put("r", ((V)(130D))).Put("fill", ((V)("url(#hcSun)"))).V, sv_161);
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _ic[35], Fn((V _arrowThis375, int _argc362, V _a364, V _a365, V _a366, V _a367, V[] _rest363) => {
V g_376 = default;
V x_370 = default;
V y_372 = default;
V k_374 = default;
{ V _t368 = ListOf(_a364);
{ V _t369 = GetIdx(_t368, 0D);
x_370 = _t369; }
{ V _t371 = GetIdx(_t368, 1D);
y_372 = _t371; }
{ V _t373 = GetIdx(_t368, 2D);
k_374 = _t373; }
}
g_376 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Call(wrap_178, V.Undef, Add(x_370, ((V)(off_176)))))).S(" ").V(y_372).S(") scale(").V(k_374).S(")").End()))).Put("opacity", ((V)(0.9))).V, sv_161);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _ic[34], Fn((V _arrowThis390, int _argc377, V _a379, V _a380, V _a381, V _a382, V[] _rest378) => {
V a_385 = default;
V b_387 = default;
V r_389 = default;
{ V _t383 = ListOf(_a379);
{ V _t384 = GetIdx(_t383, 0D);
a_385 = _t384; }
{ V _t386 = GetIdx(_t383, 1D);
b_387 = _t386; }
{ V _t388 = GetIdx(_t383, 2D);
r_389 = _t388; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_385).Put("cy", b_387).Put("r", r_389).Put("fill", ((V)("#ffffff"))).V, g_376);
}, 1, "", true));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)("M-44 18H52"))).Put("stroke", ((V)("#dcefff"))).Put("stroke-width", ((V)(6D))).Put("stroke-linecap", ((V)("round"))).V, g_376);
return default;
}, 1, "", true));
hills_184 = Fn((V _arrowThis407, int _argc391, V yb_397, V y1_398, V y2_399, V st_400, V[] _rest392) => {
double o_408 = 0;
double x0_409 = 0;
JsStrBuf d_410 = null;
V m1_401 = default;
V d1_402 = default;
V m2_403 = default;
V d2_404 = default;
V yEnd_405 = default;
V a_406 = default;
m1_401 = (_argc391 > 4 ? _rest392[0] : V.Undef);
d1_402 = (_argc391 > 5 ? _rest392[1] : V.Undef);
m2_403 = (_argc391 > 6 ? _rest392[2] : V.Undef);
d2_404 = (_argc391 > 7 ? _rest392[3] : V.Undef);
yEnd_405 = (_argc391 > 8 ? _rest392[4] : V.Undef);
a_406 = (_argc391 > 9 ? _rest392[5] : V.Undef);
o_408 = (ToNum(Add(((V)((off_176 % ToNum(st_400)))), st_400)) % ToNum(st_400));
x0_409 = (((-XM_177) - ToNum(st_400)) + o_408);
d_410 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x0_409)))).S(" ").V(Call(r2_20, V.Undef, yb_397)).End());
{
V x_411 = default;
x_411 = ((V)(x0_409));
while (true) {
if (!(Le(x_411, Add(W_39, ((V)(XM_177)))))) break;
double u_413 = 0;
u_413 = Round((ToNum(x_411) - off_176));
d_410.S("Q").V(Call(r2_20, V.Undef, Add(x_411, ((V)((ToNum(st_400) / 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y1_398) - ((u_413 * ToNum(m1_401)) % ToNum(d1_402))))))).S(" ").V(Call(r2_20, V.Undef, Add(x_411, st_400))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y2_399) - ((u_413 * ToNum(m2_403)) % ToNum(d2_404)))))));
x_411 = Add(x_411, st_400);
}
}
Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().S(d_410.Str).S("V").V(Call(r2_20, V.Undef, yEnd_405)).S("H").V(Call(r2_20, V.Undef, ((V)(x0_409)))).S("Z").End()))).V, a_406), sv_161);
return default;
}, 10, "", true);
Call(hills_184, V.Undef, Add(yF_182, ((V)(6D))), ((V)((ToNum(yF_182) - 22D))), ((V)((ToNum(yF_182) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_183, ((V)(10D))), NewObj(2).Put("fill", ((V)("#8fbf9a"))).Put("opacity", ((V)(0.75))).V);
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _ic[36], Fn((V _arrowThis425, int _argc414, V _a416, V _a417, V _a418, V _a419, V[] _rest415) => {
V x_426 = default;
V y_427 = default;
V x0_422 = default;
V k_424 = default;
{ V _t420 = ListOf(_a416);
{ V _t421 = GetIdx(_t420, 0D);
x0_422 = _t421; }
{ V _t423 = GetIdx(_t420, 1D);
k_424 = _t423; }
}
x_426 = Call(r2_20, V.Undef, Call(wrap_178, V.Undef, Add(x0_422, ((V)(off_176)))));
y_427 = Add(yF_182, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_426) - (34D * ToNum(k_424)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_427) - (22D * ToNum(k_424))))))).S("L").V(x_426).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_427) - (44D * ToNum(k_424))))))).S("L").V(Add(x_426, ((V)((34D * ToNum(k_424)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_427) - (22D * ToNum(k_424))))))).S("V").V(Call(r2_20, V.Undef, y_427)).S("H").N((ToNum(x_426) - (34D * ToNum(k_424)))).S("Z").End()))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, sv_161);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_426) - (40D * ToNum(k_424)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_427) - (18D * ToNum(k_424))))))).S("L").V(x_426).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_427) - (48D * ToNum(k_424))))))).S("L").V(Add(x_426, ((V)((40D * ToNum(k_424)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_427) - (18D * ToNum(k_424))))))).End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#a87a6a"))).Put("stroke-width", ((V)(3D))).Put("opacity", ((V)(0.8))).V, sv_161);
return default;
}, 1, "", true));
Call(hills_184, V.Undef, Add(yT_183, ((V)(8D))), ((V)((ToNum(yT_183) - 18D))), ((V)((ToNum(yT_183) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_183, ((V)(26D))), NewObj(1).Put("fill", ((V)("#5f9e5a"))).V);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-XM_177)))).Put("y", Call(r2_20, V.Undef, yT_183)).Put("width", Add(W_39, ((V)((2D * XM_177))))).Put("height", H_40).Put("fill", ((V)("url(#hcLawn)"))).V, sv_161);
{
double i_428 = 0;
i_428 = (-30D);
while (true) {
if (!((i_428 <= 30D))) break;
double x0_430 = 0;
x0_430 = (i_428 * 0.9);
Call(q_167, V.Undef, Arr(Arr(((V)(x0_430)), ((V)((-9D)))), Arr(((V)((x0_430 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_430 + 0.45))), ((V)(GZ_50))), Arr(((V)(x0_430)), ((V)(GZ_50)))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.06))).V);
i_428++;
}
}
Call(q_167, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)((GZ_50 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_50 - 0.5))))), NewObj(1).Put("fill", ((V)("url(#hcAO)"))).V);
Call(q_167, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), NewObj(1).Put("fill", ((V)("url(#hcCon)"))).V);
{
double y0_431 = 0;
y0_431 = (ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(InvokeC(pad_179, "map", ref _ic[37], Fn((V _arrowThis439, int _argc432, V c_438, V _a435, V _a436, V _a437, V[] _rest433) => {
return CallT(P0_41, V.Undef, GetIdx(c_438, 0D), GetIdx(c_438, 1D), GetIdx(c_438, 2D)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", ((V)((-XM_177)))).Put("y", Call(r2_20, V.Undef, ((V)(y0_431)))).Put("width", Add(W_39, ((V)((2D * XM_177))))).Put("height", Call(r2_20, V.Undef, ((V)((ToNum(H_40) - y0_431))))).Put("fill", ((V)("#ffffff"))).Put("filter", ((V)("url(#hcGrain)"))).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#").V(clipId_180).S(")").End()))).Put("opacity", ((V)(0.9))).V, sv_161);
}
Call(q_167, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), NewObj(1).Put("fill", ((V)("#b8b0a2"))).V);
Call(q_167, V.Undef, Arr(Arr(((V)((DW_51 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((DW_51 - 0.06))), ((V)(GZ_50)))), NewObj(1).Put("fill", ((V)("#b8b0a2"))).V);
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _ic[38], Fn((V _arrowThis447, int _argc440, V z_446, V _a443, V _a444, V _a445, V[] _rest441) => {
Call(ln_168, V.Undef, Arr(Arr(((V)((-DW_51))), z_446), Arr(((V)(DW_51)), z_446)), NewObj(2).Put("stroke", ((V)("#a89e90"))).Put("stroke-width", Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_172, V.Undef, ((V)(0D)), z_446))) / 100D))), ((V)(0.5)), ((V)(3D))))).V);
Call(ln_168, V.Undef, Arr(Arr(((V)((-DW_51))), Add(z_446, ((V)(0.03)))), Arr(((V)(DW_51)), Add(z_446, ((V)(0.03))))), NewObj(3).Put("stroke", ((V)("#f4f0ea"))).Put("stroke-width", Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_172, V.Undef, ((V)(0D)), z_446))) / 100D))), ((V)(0.4)), ((V)(2.4))))).Put("opacity", ((V)(0.8))).V);
return default;
}, 1, "", true));
Call(ln_168, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_50)))), NewObj(3).Put("stroke", ((V)("#b5ab9c"))).Put("stroke-width", ((V)(1D))).Put("opacity", ((V)(0.6))).V);
Call(ln_168, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), NewObj(3).Put("stroke", ((V)("#8f8578"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.7))).V);
Call(ln_168, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), NewObj(3).Put("stroke", ((V)("#8f8578"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.6))).V);
{
Tup p_448 = default;
V k_449 = default;
p_448 = CallT(P_56, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_449 = p_448.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(7).Put("cx", Call(r2_20, V.Undef, p_448.Get(0))).Put("cy", Call(r2_20, V.Undef, p_448.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_449)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_449)))))).Put("fill", ((V)("#5a5450"))).Put("opacity", ((V)(0.22))).Put("filter", ((V)("url(#hcBlur)"))).V, sv_161);
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _ic[39], Fn((V _arrowThis465, int _argc450, V _a452, V _a453, V _a454, V _a455, V[] _rest451) => {
Tup p_466 = default;
double k_467 = 0;
V x_458 = default;
V z_460 = default;
V c_462 = default;
V r_464 = default;
{ V _t456 = ListOf(_a452);
{ V _t457 = GetIdx(_t456, 0D);
x_458 = _t457; }
{ V _t459 = GetIdx(_t456, 1D);
z_460 = _t459; }
{ V _t461 = GetIdx(_t456, 2D);
c_462 = _t461; }
{ V _t463 = GetIdx(_t456, 3D);
r_464 = _t463; }
}
if (LtN(CallT(toC_54, V.Undef, x_458, z_460).Get(1), (NEAR_162 + 0.4))) {
return default;
}
p_466 = CallT(P_56, V.Undef, x_458, ((V)(0D)), z_460);
k_467 = (ToNum(p_466.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z"))).Put("fill", c_462).Put("opacity", ((V)(0.85))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_466.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_466.Get(1))).S(") rotate(").V(r_464).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_467 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_467 * 0.7))))).S(")").End()))).V, sv_161);
return default;
}, 1, "", true));
pa_185 = NewObj(4).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.82))).Put("stroke-linejoin", ((V)("round"))).V;
Call(ln_168, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_48 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_48 - 0.02))))), pa_185);
Call(ln_168, V.Undef, Arr(Arr(((V)(((-DW_51) + 0.08))), ((V)(BZ_48))), Arr(((V)((DW_51 - 0.08))), ((V)(BZ_48)))), pa_185);
{
V pts_468 = default;
V p2_469 = default;
pts_468 = Arr();
{
double i_470 = 0;
i_470 = 0D;
while (true) {
if (!((i_470 <= 24D))) break;
double a_472 = 0;
a_472 = ((System.Math.PI * i_470) / 24D);
InvokeC(pts_468, "push", ref _ic[40], Arr(((V)((FdLibm.Cos(a_472) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_472) * 0.9))))));
i_470++;
}
}
Call(ln_168, V.Undef, pts_468, pa_185);
p2_469 = Arr();
{
double i_473 = 0;
i_473 = 0D;
while (true) {
if (!((i_473 <= 24D))) break;
double a_475 = 0;
a_475 = ((System.Math.PI * i_473) / 24D);
InvokeC(p2_469, "push", ref _ic[41], Arr(((V)((FdLibm.Cos(a_475) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_475) * 0.9))))));
i_473++;
}
}
Call(ln_168, V.Undef, p2_469, Object_assign(NewObj(0).V, pa_185, NewObj(2).Put("stroke-dasharray", ((V)("5 6"))).Put("opacity", ((V)(0.6))).V));
}
{
V pts_476 = default;
double R_477 = 0;
pts_476 = Arr();
R_477 = 3.6;
InvokeC(pts_476, "push", ref _ic[42], Arr(((V)((-R_477))), ((V)(BZ_48))));
{
double i_478 = 0;
i_478 = 0D;
while (true) {
if (!((i_478 <= 48D))) break;
double a_480 = 0;
a_480 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_478) / 48D));
InvokeC(pts_476, "push", ref _ic[43], Arr(((V)((FdLibm.Sin(a_480) * R_477))), ((V)((RZ_47 - (FdLibm.Cos(a_480) * R_477))))));
i_478++;
}
}
InvokeC(pts_476, "push", ref _ic[44], Arr(((V)(R_477)), ((V)(BZ_48))));
Call(ln_168, V.Undef, pts_476, pa_185);
}
fence_186 = Fn((V _arrowThis491, int _argc481, V x0_487, V z0_488, V x1_489, V z1_490, V[] _rest482) => {
double n_492 = 0;
n_492 = Max(1D, Round((Hypot((ToNum(x1_489) - ToNum(x0_487)), (ToNum(z1_490) - ToNum(z0_488))) / 2D)));
{
double i_493 = 0;
i_493 = 0D;
while (true) {
if (!((i_493 < n_492))) break;
V ax_495 = default;
V az_496 = default;
V bx_497 = default;
V bz_498 = default;
ax_495 = Add(x0_487, ((V)((((ToNum(x1_489) - ToNum(x0_487)) * i_493) / n_492))));
az_496 = Add(z0_488, ((V)((((ToNum(z1_490) - ToNum(z0_488)) * i_493) / n_492))));
bx_497 = Add(x0_487, ((V)((((ToNum(x1_489) - ToNum(x0_487)) * (i_493 + 1D)) / n_492))));
bz_498 = Add(z0_488, ((V)((((ToNum(z1_490) - ToNum(z0_488)) * (i_493 + 1D)) / n_492))));
Call(prop_174, V.Undef, ((V)((ToNum(Add(ax_495, bx_497)) / 2D))), ((V)((ToNum(Add(az_496, bz_498)) / 2D))), Fn((V _arrowThis505, int _argc499, V _a501, V _a502, V _a503, V _a504, V[] _rest500) => {
double m_506 = 0;
V g_507 = default;
Call(q_167, V.Undef, Arr(Arr(ax_495, az_496, ((V)(0D))), Arr(bx_497, bz_498, ((V)(0D))), Arr(bx_497, bz_498, ((V)(1.7))), Arr(ax_495, az_496, ((V)(1.7)))), NewObj(1).Put("fill", ((V)("#e9d8bd"))).V);
m_506 = Round((Hypot((ToNum(bx_497) - ToNum(ax_495)), (ToNum(bz_498) - ToNum(az_496))) / 0.36));
g_507 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("stroke", ((V)("#cdb796"))).Put("stroke-width", ((V)(1D))).V, sv_161);
{
double j_508 = 0;
j_508 = 0D;
while (true) {
if (!((j_508 <= m_506))) break;
V x_510 = default;
V z_511 = default;
x_510 = Add(ax_495, ((V)((((ToNum(bx_497) - ToNum(ax_495)) * j_508) / m_506))));
z_511 = Add(az_496, ((V)((((ToNum(bz_498) - ToNum(az_496)) * j_508) / m_506))));
Call(ln_168, V.Undef, Arr(Arr(x_510, z_511, ((V)(0D))), Arr(x_510, z_511, ((V)(1.72)))), NewObj(0).V, g_507);
j_508++;
}
}
Call(ln_168, V.Undef, Arr(Arr(ax_495, az_496, ((V)(1.3))), Arr(bx_497, bz_498, ((V)(1.3)))), NewObj(2).Put("stroke", ((V)("#cdb796"))).Put("stroke-width", ((V)(1.6))).V);
Call(ln_168, V.Undef, Arr(Arr(ax_495, az_496, ((V)(1.7))), Arr(bx_497, bz_498, ((V)(1.7)))), NewObj(2).Put("stroke", ((V)("#fff4e0"))).Put("stroke-width", ((V)(2D))).V);
return default;
}, 0, "", true));
i_493++;
}
}
return default;
}, 4, "", true);
Call(fence_186, V.Undef, ((V)((-16D))), ((V)((GZ_50 + 0.4))), ((V)((-7D))), ((V)((GZ_50 + 0.4))));
Call(fence_186, V.Undef, ((V)(3.5)), ((V)((GZ_50 + 0.4))), ((V)(16D)), ((V)((GZ_50 + 0.4))));
Call(fence_186, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_50 + 0.4))));
Call(fence_186, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_50 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_50 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_50 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_50 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_50 + 1.6))), ((V)(0.95)))), "forEach", ref _ic[46], Fn((V _arrowThis525, int _argc512, V _a514, V _a515, V _a516, V _a517, V[] _rest513) => {
V x_520 = default;
V z_522 = default;
V kk_524 = default;
{ V _t518 = ListOf(_a514);
{ V _t519 = GetIdx(_t518, 0D);
x_520 = _t519; }
{ V _t521 = GetIdx(_t518, 1D);
z_522 = _t521; }
{ V _t523 = GetIdx(_t518, 2D);
kk_524 = _t523; }
}
return Call(prop_174, V.Undef, x_520, z_522, Fn((V _arrowThis532, int _argc526, V _a528, V _a529, V _a530, V _a531, V[] _rest527) => {
Tup p_533 = default;
double k_534 = 0;
p_533 = CallT(P_56, V.Undef, x_520, ((V)(0D)), z_522);
k_534 = (ToNum(p_533.Get(2)) * ToNum(kk_524));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(p_533.Get(0)) - (0.12 * k_534)))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_533.Get(1)) - (2.2 * k_534)))))).Put("width", Call(r2_20, V.Undef, ((V)((0.24 * k_534))))).Put("height", Call(r2_20, V.Undef, ((V)((2.2 * k_534))))).Put("fill", ((V)("#7a5034"))).V, sv_161);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0.6)), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3.2))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.7))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _ic[45], Fn((V _arrowThis550, int _argc535, V _a537, V _a538, V _a539, V _a540, V[] _rest536) => {
V a_543 = default;
V b_545 = default;
V r_547 = default;
V c_549 = default;
{ V _t541 = ListOf(_a537);
{ V _t542 = GetIdx(_t541, 0D);
a_543 = _t542; }
{ V _t544 = GetIdx(_t541, 1D);
b_545 = _t544; }
{ V _t546 = GetIdx(_t541, 2D);
r_547 = _t546; }
{ V _t548 = GetIdx(_t541, 3D);
c_549 = _t548; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_533.Get(0), ((V)((ToNum(a_543) * k_534)))))).Put("cy", Call(r2_20, V.Undef, Add(p_533.Get(1), ((V)((ToNum(b_545) * k_534)))))).Put("r", Call(r2_20, V.Undef, ((V)((ToNum(r_547) * k_534))))).Put("fill", c_549).V, sv_161);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_174, V.Undef, ((V)((-1.75))), ((V)(GZ_50)), Fn((V _arrowThis557, int _argc551, V _a553, V _a554, V _a555, V _a556, V[] _rest552) => {
InvokeC(Arr(Arr(((V)(3.5)), ((V)(1D))), Arr(((V)((-7D))), ((V)((-1D))))), "forEach", ref _ic[47], Fn((V _arrowThis569, int _argc558, V _a560, V _a561, V _a562, V _a563, V[] _rest559) => {
V g_570 = default;
V x_566 = default;
V sd_568 = default;
{ V _t564 = ListOf(_a560);
{ V _t565 = GetIdx(_t564, 0D);
x_566 = _t565; }
{ V _t567 = GetIdx(_t564, 1D);
sd_568 = _t567; }
}
if ((((ToNum(cam_175.Get(0)) - ToNum(x_566)) * ToNum(sd_568)) <= 0.05)) {
return default;
}
Call(q_167, V.Undef, Arr(Arr(x_566, ((V)(GZ_50)), ((V)(0D))), Arr(x_566, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_566, ((V)((GZ_50 + 6.4))), ((V)(2.75))), Arr(x_566, ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(x_566, ((V)(GZ_50)), ((V)(2.75)))), NewObj(1).Put("fill", ((V)("#eadcc4"))).V);
g_570 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#d6c6aa"))).Put("stroke-width", ((V)(0.8))).Put("opacity", ((V)(0.9))).V, sv_161);
{
double y_571 = 0;
y_571 = 0.25;
while (true) {
if (!((y_571 < 2.7))) break;
Call(ln_168, V.Undef, Arr(Arr(x_566, ((V)(GZ_50)), ((V)(y_571))), Arr(x_566, ((V)((GZ_50 + 6.4))), ((V)(y_571)))), NewObj(0).V, g_570);
y_571 = (y_571 + 0.24);
}
}
Call(q_167, V.Undef, Arr(Arr(x_566, ((V)(GZ_50)), ((V)(0D))), Arr(x_566, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_566, ((V)((GZ_50 + 6.4))), ((V)(0.16))), Arr(x_566, ((V)(GZ_50)), ((V)(0.16)))), NewObj(1).Put("fill", ((V)("#b5ab9e"))).V);
return default;
}, 1, "", true));
Call(q_167, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(2.75)))), NewObj(1).Put("fill", ((V)("url(#hcWall)"))).V);
{
V g_573 = default;
g_573 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#dccdb3"))).Put("stroke-width", ((V)(0.8))).Put("opacity", ((V)(0.9))).V, sv_161);
{
double y_574 = 0;
y_574 = 0.25;
while (true) {
if (!((y_574 < 2.7))) break;
Call(ln_168, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(y_574))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(y_574)))), NewObj(0).V, g_573);
y_574 = (y_574 + 0.24);
}
}
}
Call(q_167, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0.16)))), NewObj(1).Put("fill", ((V)("#bdb3a6"))).V);
Call(q_167, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), NewObj(1).Put("fill", ((V)("url(#hcRoof)"))).V);
{
V g_576 = default;
g_576 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#8a4434"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.55))).V, sv_161);
{
double f_577 = 0;
f_577 = 0.14;
while (true) {
if (!((f_577 < 1D))) break;
Call(ln_168, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_50 - 0.15) + (3.35 * f_577)))), ((V)((2.72 + (1.38 * f_577))))), Arr(((V)(3.6)), ((V)(((GZ_50 - 0.15) + (3.35 * f_577)))), ((V)((2.72 + (1.38 * f_577)))))), NewObj(0).V, g_576);
f_577 = (f_577 + 0.16);
}
}
}
Call(ln_168, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), NewObj(2).Put("stroke", ((V)("#8a4434"))).Put("stroke-width", ((V)(2.2))).V);
Call(ln_168, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), NewObj(2).Put("stroke", ((V)("#8a4434"))).Put("stroke-width", ((V)(1.6))).V);
Call(ln_168, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), NewObj(2).Put("stroke", ((V)("#8a4434"))).Put("stroke-width", ((V)(1.6))).V);
Call(q_167, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.76)))), NewObj(1).Put("fill", ((V)("#e7e2d8"))).V);
Call(wr_170, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), NewObj(2).Put("fill", ((V)("#3a2a3a"))).Put("opacity", ((V)(0.08))).V);
Call(q_167, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_50)), ((V)(4.05)))), NewObj(3).Put("fill", ((V)("#f6eedf"))).Put("stroke", ((V)("#dccdb3"))).Put("stroke-width", ((V)(1D))).V);
{
Tup a_579 = default;
Tup b_580 = default;
Tup c_581 = default;
a_579 = CallT(wp_169, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_580 = CallT(wp_169, V.Undef, ((V)(0D)), ((V)(4.2)));
c_581 = CallT(wp_169, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_579.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_579.Get(1))).S("L").V(Call(r2_20, V.Undef, b_580.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_580.Get(1))).S("L").V(Call(r2_20, V.Undef, c_581.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_581.Get(1))).End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#9a4e3e"))).Put("stroke-width", ((V)(4.5))).Put("stroke-linejoin", ((V)("round"))).V, sv_161);
}
{
Tup v_582 = default;
v_582 = CallT(wp_169, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), NewObj(6).Put("cx", Call(r2_20, V.Undef, v_582.Get(0))).Put("cy", Call(r2_20, V.Undef, v_582.Get(1))).Put("r", Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_171)))))).Put("fill", ((V)("#e4d6bf"))).Put("stroke", ((V)("#c9b89c"))).Put("stroke-width", ((V)(1D))).V, sv_161);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_582.Get(0)) - (0.16 * ToNum(k0_171))))))).S(" ").V(Call(r2_20, V.Undef, v_582.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_582.Get(0), ((V)((0.16 * ToNum(k0_171))))))).S("M").V(Call(r2_20, V.Undef, v_582.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_582.Get(1)) - (0.16 * ToNum(k0_171))))))).S("V").V(Call(r2_20, V.Undef, Add(v_582.Get(1), ((V)((0.16 * ToNum(k0_171))))))).End()))).Put("stroke", ((V)("#c9b89c"))).Put("stroke-width", ((V)(1D))).V, sv_161);
}
Call(wr_170, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), NewObj(3).Put("fill", ((V)("#e2ddd2"))).Put("stroke", ((V)("#c9c2b4"))).Put("stroke-width", ((V)(0.6))).V);
Call(wr_170, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), NewObj(1).Put("fill", ((V)("#e6dccb"))).V);
Call(wr_170, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), NewObj(1).Put("fill", ((V)("url(#hcDoor)"))).V);
{
double r_583 = 0;
r_583 = 0D;
while (true) {
if (!((r_583 < 4D))) break;
double y0_585 = 0;
double y1_586 = 0;
y0_585 = (r_583 * 0.53);
y1_586 = (y0_585 + 0.53);
Call(ln_168, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_50)), ((V)(y1_586))), Arr(((V)(1.25)), ((V)(GZ_50)), ((V)(y1_586)))), NewObj(2).Put("stroke", ((V)("#d3c8b4"))).Put("stroke-width", ((V)(1.2))).V);
{
double c_587 = 0;
c_587 = 0D;
while (true) {
if (!((c_587 < 4D))) break;
double x0_589 = 0;
x0_589 = ((-1.18) + (c_587 * 0.6));
if ((r_583 == 3D)) {
Call(wr_170, V.Undef, ((V)((x0_589 + 0.05))), ((V)((y0_585 + 0.14))), ((V)((x0_589 + 0.5))), ((V)((y0_585 + 0.42))), NewObj(3).Put("fill", ((V)("url(#hcGlass)"))).Put("stroke", ((V)("#cfc4b0"))).Put("stroke-width", ((V)(1D))).V);
} else {
Call(wr_170, V.Undef, ((V)((x0_589 + 0.05))), ((V)((y0_585 + 0.1))), ((V)((x0_589 + 0.5))), ((V)((y0_585 + 0.42))), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", ((V)("#d8cdb9"))).Put("stroke-width", ((V)(1D))).V);
}
c_587++;
}
}
r_583++;
}
}
Call(wr_170, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), NewObj(2).Put("fill", ((V)("#9a9488"))).Put("rx", ((V)(1D))).V);
Call(wr_170, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), NewObj(1).Put("fill", ((V)("#7fa3c4"))).V);
Call(wr_170, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), NewObj(1).Put("fill", ((V)("#8fb2d2"))).V);
Call(wr_170, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), NewObj(1).Put("fill", ((V)("url(#hcGlass)"))).V);
{
Tup k_590 = default;
k_590 = CallT(wp_169, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, k_590.Get(0))).Put("cy", Call(r2_20, V.Undef, k_590.Get(1))).Put("r", ((V)(1.6))).Put("fill", ((V)("#e6c060"))).V, sv_161);
}
Call(wr_170, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), NewObj(1).Put("fill", ((V)("#ffffff"))).V);
Call(wr_170, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), NewObj(1).Put("fill", ((V)("url(#hcGlass)"))).V);
Call(ln_168, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.98)))), NewObj(2).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.6))).V);
Call(ln_168, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_50)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_50)), ((V)(1.5)))), NewObj(2).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.6))).V);
Call(wr_170, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), NewObj(1).Put("fill", ((V)("#6f8fb0"))).V);
Call(wr_170, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), NewObj(1).Put("fill", ((V)("#6f8fb0"))).V);
Call(wr_170, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), NewObj(1).Put("fill", ((V)("#a8764a"))).V);
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _ic[48], Fn((V _arrowThis602, int _argc591, V _a593, V _a594, V _a595, V _a596, V[] _rest592) => {
Tup p_603 = default;
V x_599 = default;
V col_601 = default;
{ V _t597 = ListOf(_a593);
{ V _t598 = GetIdx(_t597, 0D);
x_599 = _t598; }
{ V _t600 = GetIdx(_t597, 1D);
col_601 = _t600; }
}
p_603 = CallT(wp_169, V.Undef, x_599, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, p_603.Get(0))).Put("cy", Call(r2_20, V.Undef, p_603.Get(1))).Put("r", ((V)(2.4))).Put("fill", ((V)("#5fa84c"))).V, sv_161);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, p_603.Get(0))).Put("cy", Call(r2_20, V.Undef, ((V)((ToNum(p_603.Get(1)) - 1.5))))).Put("r", ((V)(1.7))).Put("fill", col_601).V, sv_161);
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _ic[49], Fn((V _arrowThis611, int _argc604, V x_610, V _a607, V _a608, V _a609, V[] _rest605) => {
Tup p_612 = default;
p_612 = CallT(wp_169, V.Undef, x_610, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(p_612.Get(0)) - 2.2))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_612.Get(1)) - 4D))))).Put("width", ((V)(4.4))).Put("height", ((V)(7D))).Put("rx", ((V)(1.4))).Put("fill", ((V)("#3a3a44"))).V, sv_161);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(p_612.Get(0)) - 1.4))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_612.Get(1)) - 3D))))).Put("width", ((V)(2.8))).Put("height", ((V)(4.6))).Put("rx", ((V)(0.8))).Put("fill", ((V)("#fff2c4"))).V, sv_161);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _ic[52], Fn((V _arrowThis620, int _argc613, V x_619, V _a616, V _a617, V _a618, V[] _rest614) => {
return Call(prop_174, V.Undef, x_619, ((V)((GZ_50 - 0.25))), Fn((V _arrowThis627, int _argc621, V _a623, V _a624, V _a625, V _a626, V[] _rest622) => {
Tup p_628 = default;
V k_629 = default;
p_628 = CallT(P_56, V.Undef, x_619, ((V)(0D)), ((V)((GZ_50 - 0.25))));
k_629 = p_628.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_628.Get(0)) - (0.16 * ToNum(k_629))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_628.Get(1)) - (0.3 * ToNum(k_629))))))).S("L").V(Call(r2_20, V.Undef, Add(p_628.Get(0), ((V)((0.16 * ToNum(k_629))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_628.Get(1)) - (0.3 * ToNum(k_629))))))).S("L").V(Call(r2_20, V.Undef, Add(p_628.Get(0), ((V)((0.12 * ToNum(k_629))))))).S(" ").V(Call(r2_20, V.Undef, p_628.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_628.Get(0)) - (0.12 * ToNum(k_629))))))).S(" ").V(Call(r2_20, V.Undef, p_628.Get(1))).S("Z").End()))).Put("fill", ((V)("#c96a44"))).V, sv_161);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _ic[50], Fn((V _arrowThis643, int _argc630, V _a632, V _a633, V _a634, V _a635, V[] _rest631) => {
V a_638 = default;
V b_640 = default;
V r_642 = default;
{ V _t636 = ListOf(_a632);
{ V _t637 = GetIdx(_t636, 0D);
a_638 = _t637; }
{ V _t639 = GetIdx(_t636, 1D);
b_640 = _t639; }
{ V _t641 = GetIdx(_t636, 2D);
r_642 = _t641; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_628.Get(0), ((V)((ToNum(a_638) * ToNum(k_629))))))).Put("cy", Call(r2_20, V.Undef, Add(p_628.Get(1), ((V)((ToNum(b_640) * ToNum(k_629))))))).Put("r", Call(r2_20, V.Undef, ((V)((ToNum(r_642) * ToNum(k_629)))))).Put("fill", ((V)("#58a64a"))).V, sv_161);
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _ic[51], Fn((V _arrowThis656, int _argc644, V _a646, V i_650, V _a648, V _a649, V[] _rest645) => {
V a_653 = default;
V b_655 = default;
{ V _t651 = ListOf(_a646);
{ V _t652 = GetIdx(_t651, 0D);
a_653 = _t652; }
{ V _t654 = GetIdx(_t651, 1D);
b_655 = _t654; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_628.Get(0), ((V)((ToNum(a_653) * ToNum(k_629))))))).Put("cy", Call(r2_20, V.Undef, Add(p_628.Get(1), ((V)((ToNum(b_655) * ToNum(k_629))))))).Put("r", Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_629)))))).Put("fill", GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_650)).V, sv_161);
}, 2, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _ic[54], Fn((V _arrowThis668, int _argc657, V _a659, V _a660, V _a661, V _a662, V[] _rest658) => {
V x0_665 = default;
V x1_667 = default;
{ V _t663 = ListOf(_a659);
{ V _t664 = GetIdx(_t663, 0D);
x0_665 = _t664; }
{ V _t666 = GetIdx(_t663, 1D);
x1_667 = _t666; }
}
{
double x_669 = 0;
x_669 = Min(ToNum(x0_665), ToNum(x1_667));
while (true) {
if (!((x_669 < Max(ToNum(x0_665), ToNum(x1_667))))) break;
double x2_671 = 0;
x2_671 = (x_669 + 0.2);
Call(prop_174, V.Undef, ((V)(x2_671)), ((V)((GZ_50 - 0.35))), Fn((V _arrowThis678, int _argc672, V _a674, V _a675, V _a676, V _a677, V[] _rest673) => {
Tup p_679 = default;
V k_680 = default;
V g_681 = default;
p_679 = CallT(P_56, V.Undef, ((V)(x2_671)), ((V)(0D)), ((V)((GZ_50 - 0.35))));
k_680 = p_679.Get(2);
g_681 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_161);
InvokeC(Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28)))), "forEach", ref _ic[53], Fn((V _arrowThis696, int _argc682, V _a684, V i_688, V _a686, V _a687, V[] _rest683) => {
V a_691 = default;
V b_693 = default;
V r_695 = default;
{ V _t689 = ListOf(_a684);
{ V _t690 = GetIdx(_t689, 0D);
a_691 = _t690; }
{ V _t692 = GetIdx(_t689, 1D);
b_693 = _t692; }
{ V _t694 = GetIdx(_t689, 2D);
r_695 = _t694; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_679.Get(0), ((V)((ToNum(a_691) * ToNum(k_680))))))).Put("cy", Call(r2_20, V.Undef, Add(p_679.Get(1), ((V)((ToNum(b_693) * ToNum(k_680))))))).Put("r", Call(r2_20, V.Undef, ((V)((ToNum(r_695) * ToNum(k_680)))))).Put("fill", ((V)((SEqN(i_688, 1D) ? "#5aa24c" : "#4c9140")))).V, g_681);
}, 2, "", true));
Call(S_17, V.Undef, ((V)("circle")), NewObj(5).Put("cx", Call(r2_20, V.Undef, ((V)((ToNum(p_679.Get(0)) - (0.05 * ToNum(k_680))))))).Put("cy", Call(r2_20, V.Undef, ((V)((ToNum(p_679.Get(1)) - (0.6 * ToNum(k_680))))))).Put("r", Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_680)))))).Put("fill", ((V)("#7cc46a"))).Put("opacity", ((V)(0.7))).V, g_681);
return default;
}, 0, "", true));
x_669 = (x_669 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _ic[56], Fn((V _arrowThis708, int _argc697, V _a699, V _a700, V _a701, V _a702, V[] _rest698) => {
V tx_705 = default;
V tz_707 = default;
{ V _t703 = ListOf(_a699);
{ V _t704 = GetIdx(_t703, 0D);
tx_705 = _t704; }
{ V _t706 = GetIdx(_t703, 1D);
tz_707 = _t706; }
}
return Call(prop_174, V.Undef, tx_705, tz_707, Fn((V _arrowThis715, int _argc709, V _a711, V _a712, V _a713, V _a714, V[] _rest710) => {
Tup p_716 = default;
V k_717 = default;
p_716 = CallT(P_56, V.Undef, tx_705, ((V)(0D)), tz_707);
k_717 = p_716.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, ((V)((ToNum(p_716.Get(0)) - (0.4 * ToNum(k_717))))))).Put("cy", Call(r2_20, V.Undef, Add(p_716.Get(1), ((V)((0.05 * ToNum(k_717))))))).Put("rx", Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_717)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_717)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.25))).V, sv_161);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_716.Get(0)) - (0.1 * ToNum(k_717))))))).S(" ").V(Call(r2_20, V.Undef, p_716.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_716.Get(0)) - (0.06 * ToNum(k_717))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_716.Get(1)) - (2D * ToNum(k_717))))))).S("L").V(Call(r2_20, V.Undef, Add(p_716.Get(0), ((V)((0.06 * ToNum(k_717))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_716.Get(1)) - (2D * ToNum(k_717))))))).S("L").V(Call(r2_20, V.Undef, Add(p_716.Get(0), ((V)((0.12 * ToNum(k_717))))))).S(" ").V(Call(r2_20, V.Undef, p_716.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_161);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.2))), ((V)(0.62)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.3))), ((V)(0.66)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-2.9))), ((V)(0.75)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.3))), ((V)(0.5)), ((V)("#66b456"))), Arr(((V)(0.35)), ((V)((-3.2))), ((V)(0.48)), ((V)("#66b456"))), Arr(((V)(0.1)), ((V)((-2.5))), ((V)(0.6)), ((V)("#5aa84a")))), "forEach", ref _ic[55], Fn((V _arrowThis733, int _argc718, V _a720, V _a721, V _a722, V _a723, V[] _rest719) => {
V a_726 = default;
V b_728 = default;
V r_730 = default;
V c_732 = default;
{ V _t724 = ListOf(_a720);
{ V _t725 = GetIdx(_t724, 0D);
a_726 = _t725; }
{ V _t727 = GetIdx(_t724, 1D);
b_728 = _t727; }
{ V _t729 = GetIdx(_t724, 2D);
r_730 = _t729; }
{ V _t731 = GetIdx(_t724, 3D);
c_732 = _t731; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_716.Get(0), ((V)((ToNum(a_726) * ToNum(k_717))))))).Put("cy", Call(r2_20, V.Undef, Add(p_716.Get(1), ((V)((ToNum(b_728) * ToNum(k_717))))))).Put("r", Call(r2_20, V.Undef, ((V)((ToNum(r_730) * ToNum(k_717)))))).Put("fill", c_732).V, sv_161);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _ic[57], Fn((V _arrowThis746, int _argc734, V _a736, V i_740, V _a738, V _a739, V[] _rest735) => {
V x_743 = default;
V z_745 = default;
{ V _t741 = ListOf(_a736);
{ V _t742 = GetIdx(_t741, 0D);
x_743 = _t742; }
{ V _t744 = GetIdx(_t741, 1D);
z_745 = _t744; }
}
return Call(prop_174, V.Undef, x_743, z_745, Fn((V _arrowThis753, int _argc747, V _a749, V _a750, V _a751, V _a752, V[] _rest748) => {
Tup p_754 = default;
V k_755 = default;
p_754 = CallT(P_56, V.Undef, x_743, ((V)(0D)), z_745);
k_755 = p_754.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, p_754.Get(0))).Put("cy", Call(r2_20, V.Undef, p_754.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_755)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_755)))))).Put("fill", ((V)("#8a5a34"))).Put("opacity", ((V)(0.85))).V, sv_161);
{
double j_756 = 0;
j_756 = 0D;
while (true) {
if (!((j_756 < 7D))) break;
double a_758 = 0;
V c_759 = default;
a_758 = ((-0.55) + (j_756 * 0.18));
c_759 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_740, ((V)(j_756)))) % 4D));
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_754.Get(0), ((V)((a_758 * ToNum(k_755))))))).Put("cy", Call(r2_20, V.Undef, ((V)(((ToNum(p_754.Get(1)) - (0.12 * ToNum(k_755))) - ((System.Math.Abs(FdLibm.Sin((j_756 * 1.7))) * 0.1) * ToNum(k_755))))))).Put("r", Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_755)))))).Put("fill", ((V)("#58a64a"))).V, sv_161);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_754.Get(0), ((V)((a_758 * ToNum(k_755))))))).Put("cy", Call(r2_20, V.Undef, ((V)(((ToNum(p_754.Get(1)) - (0.2 * ToNum(k_755))) - ((System.Math.Abs(FdLibm.Sin((j_756 * 1.7))) * 0.1) * ToNum(k_755))))))).Put("r", Call(r2_20, V.Undef, ((V)((0.055 * ToNum(k_755)))))).Put("fill", c_759).V, sv_161);
j_756++;
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_174, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis766, int _argc760, V _a762, V _a763, V _a764, V _a765, V[] _rest761) => {
Tup p_767 = default;
V k_768 = default;
V b_769 = default;
p_767 = CallT(P_56, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_768 = p_767.Get(2);
b_769 = Fn((V _arrowThis778, int _argc770, V dx_776, V dy_777, V _a774, V _a775, V[] _rest771) => {
V cx_779 = default;
V cy_780 = default;
double r_781 = 0;
cx_779 = Add(p_767.Get(0), ((V)((ToNum(dx_776) * ToNum(k_768)))));
cy_780 = Add(p_767.Get(1), ((V)((ToNum(dy_777) * ToNum(k_768)))));
r_781 = (0.12 * ToNum(k_768));
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, cx_779)).Put("cy", Call(r2_20, V.Undef, cy_780)).Put("r", Call(r2_20, V.Undef, ((V)(r_781)))).Put("fill", ((V)("url(#hcBall)"))).V, sv_161);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_779) - r_781))))).S(" ").V(Call(r2_20, V.Undef, cy_780)).S("H").V(Call(r2_20, V.Undef, Add(cx_779, ((V)(r_781))))).S("M").V(Call(r2_20, V.Undef, cx_779)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_780) - r_781))))).S("V").V(Call(r2_20, V.Undef, Add(cy_780, ((V)(r_781))))).End()))).Put("stroke", ((V)("#7a3410"))).Put("stroke-width", ((V)(0.7))).Put("opacity", ((V)(0.8))).V, sv_161);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, ((V)((ToNum(p_767.Get(0)) - (0.1 * ToNum(k_768))))))).Put("cy", Call(r2_20, V.Undef, p_767.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_768)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_768)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.25))).V, sv_161);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_767.Get(0)) - (0.3 * ToNum(k_768))))))).S(" ").V(Call(r2_20, V.Undef, p_767.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_767.Get(1)) - (0.55 * ToNum(k_768))))))).S("M").V(Call(r2_20, V.Undef, Add(p_767.Get(0), ((V)((0.3 * ToNum(k_768))))))).S(" ").V(Call(r2_20, V.Undef, p_767.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_767.Get(1)) - (0.55 * ToNum(k_768))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_767.Get(0)) - (0.32 * ToNum(k_768))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_767.Get(1)) - (0.3 * ToNum(k_768))))))).S("H").V(Call(r2_20, V.Undef, Add(p_767.Get(0), ((V)((0.32 * ToNum(k_768))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_767.Get(0)) - (0.32 * ToNum(k_768))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_767.Get(1)) - (0.55 * ToNum(k_768))))))).S("H").V(Call(r2_20, V.Undef, Add(p_767.Get(0), ((V)((0.32 * ToNum(k_768))))))).End()))).Put("stroke", ((V)("#4a4a56"))).Put("stroke-width", ((V)(1.4))).Put("stroke-linecap", ((V)("round"))).V, sv_161);
Call(b_769, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_769, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_769, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_174, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis788, int _argc782, V _a784, V _a785, V _a786, V _a787, V[] _rest783) => {
Tup p_789 = default;
V k_790 = default;
p_789 = CallT(P_56, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_790 = p_789.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, p_789.Get(0))).Put("cy", Call(r2_20, V.Undef, p_789.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_790)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_790)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.22))).V, sv_161);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_789.Get(0)) - (0.28 * ToNum(k_790))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_789.Get(1)) - (0.02 * ToNum(k_790))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_789.Get(0)) - (0.1 * ToNum(k_790))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_789.Get(1)) - (0.1 * ToNum(k_790))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_789.Get(0), ((V)((0.02 * ToNum(k_790))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_789.Get(1)) - (0.04 * ToNum(k_790))))))).S("L").V(Call(r2_20, V.Undef, Add(p_789.Get(0), ((V)((0.06 * ToNum(k_790))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_789.Get(1), ((V)((0.02 * ToNum(k_790))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_789.Get(0)) - (0.3 * ToNum(k_790))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_789.Get(1), ((V)((0.04 * ToNum(k_790))))))).S("Z").End()))).Put("fill", ((V)("#ff8fb8"))).Put("stroke", ((V)("#e0608e"))).Put("stroke-width", ((V)(0.8))).V, sv_161);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", Call(r2_20, V.Undef, Add(p_789.Get(0), ((V)((0.1 * ToNum(k_790))))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_789.Get(1)) - (0.24 * ToNum(k_790))))))).Put("width", Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_790)))))).Put("height", Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_790)))))).Put("rx", ((V)(1.2))).Put("fill", ((V)("#5cc2ff"))).Put("stroke", ((V)("#2f86c8"))).Put("stroke-width", ((V)(0.7))).V, sv_161);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_20, V.Undef, Add(p_789.Get(0), ((V)((0.11 * ToNum(k_790))))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_789.Get(1)) - (0.29 * ToNum(k_790))))))).Put("width", Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_790)))))).Put("height", Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_790)))))).Put("rx", ((V)(0.8))).Put("fill", ((V)("#f0f4f8"))).V, sv_161);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_173, "sort", ref _ic[58], Fn((V _arrowThis807, int _argc799, V a_805, V b_806, V _a803, V _a804, V[] _rest800) => {
return ((V)((ToNum(GetIdx(b_806, 0D)) - ToNum(GetIdx(a_805, 0D)))));
}, 2, "", true)), "forEach", ref _ic[59], Fn((V _arrowThis798, int _argc791, V p_797, V _a794, V _a795, V _a796, V[] _rest792) => {
return InvokeK(p_797, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", ((V)((-XM_177)))).Put("y", ((V)((-20D)))).Put("width", Add(W_39, ((V)((2D * XM_177))))).Put("height", Add(H_40, ((V)(40D)))).Put("fill", ((V)("url(#hcSun)"))).Put("opacity", ((V)(0.25))).Put("transform", ((V)("translate(-180 -300) scale(2.2)"))).V, sv_161);
return default;
}, 1, "drawCourt", false);
drawHoop_94 = Fn((V _self808, int _argc809, V t_815, V _a812, V _a813, V _a814, V[] _rest810) => {
V moving_816 = default;
V swaying_817 = default;
V sun_818 = default;
V gq_819 = default;
Tup pb_820 = default;
Tup pt_821 = default;
double pw_822 = 0;
Tup pd_823 = default;
Tup a1_824 = default;
Tup a2_825 = default;
Tup a3_826 = default;
Tup a4_827 = default;
V bp_828 = default;
V bq_829 = default;
V box_830 = default;
Tup br_831 = default;
Tup c_832 = default;
V arc_833 = default;
double sw_834 = 0;
JsStrBuf nd_835 = null;
V ring_836 = default;
V r0_837 = default;
V r1_838 = default;
V r2b_839 = default;
if (_self808.IsNullish) _self808 = GlobalV;
moving_816 = ((System.Math.Abs((ToNum(hx_90) - ToNum((lastHx_93.IsNullish ? ((V)(1000000000D)) : lastHx_93)))) > 0.0001) ? V.True : V.False);
swaying_817 = (((ToNum(t_815) - ToNum(netAt_92)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_816)) && !(Truthy(swaying_817))) && !lastHx_93.IsNullish)) {
return default;
}
lastHx_93 = hx_90;
Set(backG_84, "innerHTML", ((V)("")));
Set(frontG_86, "innerHTML", ((V)("")));
InvokeC(InvokeC(shG_82, "querySelectorAll", ref _ic[61], ((V)(".hs"))), "forEach", ref _ic[62], Fn((V _arrowThis847, int _argc840, V e_846, V _a843, V _a844, V _a845, V[] _rest841) => {
return InvokeC(e_846, "remove", ref _ic[60]);
}, 1, "", true));
sun_818 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("class", ((V)("hs"))).Put("opacity", ((V)(0.2))).V, shG_82);
InvokeC(shG_82, "insertBefore", ref _ic[64], sun_818, GetC(shG_82, "firstChild", ref _ic[63]));
gq_819 = Fn((V _arrowThis855, int _argc848, V pts_854, V _a851, V _a852, V _a853, V[] _rest849) => {
return Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_854, "map", ref _ic[65], Fn((V _arrowThis867, int _argc856, V _a858, V _a859, V _a860, V _a861, V[] _rest857) => {
Tup s_868 = default;
V x_864 = default;
V z_866 = default;
{ V _t862 = ListOf(_a858);
{ V _t863 = GetIdx(_t862, 0D);
x_864 = _t863; }
{ V _t865 = GetIdx(_t862, 1D);
z_866 = _t865; }
}
s_868 = CallT(P_56, V.Undef, x_864, ((V)(0D)), z_866);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_868.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_868.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[66], ((V)("L")))).S("Z").End()))).Put("fill", ((V)("#2a2034"))).V, sun_818);
}, 1, "", true);
Call(gq_819, V.Undef, Arr(Arr(((V)((ToNum(hx_90) - 0.06))), ((V)(PZ_49))), Arr(Add(hx_90, ((V)(0.06))), ((V)(PZ_49))), Arr(Add(hx_90, ((V)(1.05))), ((V)((PZ_49 - 3.2)))), Arr(Add(hx_90, ((V)(0.93))), ((V)((PZ_49 - 3.2))))));
Call(gq_819, V.Undef, Arr(Arr(Add(hx_90, ((V)(0.95))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_90, ((V)(2.55))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_90, ((V)(2.75))), ((V)((PZ_49 - 4.05)))), Arr(Add(hx_90, ((V)(1.15))), ((V)((PZ_49 - 4.05))))));
pb_820 = CallT(P_56, V.Undef, hx_90, ((V)(0D)), ((V)(PZ_49)));
pt_821 = CallT(P_56, V.Undef, hx_90, ((V)(3.6)), ((V)(PZ_49)));
pw_822 = (0.11 * ToNum(pb_820.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, pb_820.Get(0))).Put("cy", Call(r2_20, V.Undef, pb_820.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_820.Get(2))))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_820.Get(2))))))).Put("fill", ((V)("#2a2034"))).Put("opacity", ((V)(0.28))).V, backG_84);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_820.Get(0)) - (0.42 * ToNum(pb_820.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_820.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_820.Get(0)) - (0.36 * ToNum(pb_820.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_820.Get(1)) - (0.22 * ToNum(pb_820.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_820.Get(0), ((V)((0.36 * ToNum(pb_820.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_820.Get(0), ((V)((0.42 * ToNum(pb_820.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_820.Get(1))).S("Z").End()))).Put("fill", ((V)("#3a3a46"))).V, backG_84);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(pb_820.Get(0)) - (pw_822 / 2D)))))).Put("y", Call(r2_20, V.Undef, pt_821.Get(1))).Put("width", Call(r2_20, V.Undef, ((V)(pw_822)))).Put("height", Call(r2_20, V.Undef, ((V)((ToNum(pb_820.Get(1)) - ToNum(pt_821.Get(1))))))).Put("fill", ((V)("url(#hcPole)"))).V, backG_84);
pd_823 = CallT(P_56, V.Undef, hx_90, ((V)(1.5)), ((V)(PZ_49)));
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(pb_820.Get(0)) - (pw_822 * 0.9)))))).Put("y", Call(r2_20, V.Undef, pd_823.Get(1))).Put("width", Call(r2_20, V.Undef, ((V)((pw_822 * 1.8))))).Put("height", Call(r2_20, V.Undef, ((V)(((ToNum(pb_820.Get(1)) - (0.22 * ToNum(pb_820.Get(2)))) - ToNum(pd_823.Get(1))))))).Put("rx", ((V)(3D))).Put("fill", ((V)("url(#hcPad)"))).V, backG_84);
a1_824 = CallT(P_56, V.Undef, hx_90, ((V)(3.5)), ((V)(PZ_49)));
a2_825 = CallT(P_56, V.Undef, hx_90, ((V)(3.42)), ((V)((BZ_48 + 0.05))));
a3_826 = CallT(P_56, V.Undef, hx_90, ((V)(3.1)), ((V)(PZ_49)));
a4_827 = CallT(P_56, V.Undef, hx_90, ((V)(3D)), ((V)((BZ_48 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_824.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_824.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_825.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_825.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_826.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_826.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_827.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_827.Get(1))).End()))).Put("stroke", ((V)("#3a3a46"))).Put("stroke-width", ((V)(4D))).Put("stroke-linecap", ((V)("round"))).V, backG_84);
bp_828 = Fn((V _arrowThis877, int _argc869, V u_875, V v_876, V _a873, V _a874, V[] _rest870) => {
return Call(P_56, V.Undef, ((V)(((ToNum(hx_90) - 0.9) + (1.8 * ToNum(u_875))))), ((V)((3.85 - (1.07 * ToNum(v_876))))), ((V)(BZ_48)));
}, 2, "", true);
bq_829 = Fn((V _arrowThis888, int _argc878, V pts_884, V a_885, V dx_886, V dy_887, V[] _rest879) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_884, "map", ref _ic[67], Fn((V _arrowThis901, int _argc889, V _a891, V i_895, V _a893, V _a894, V[] _rest890) => {
Tup p_902 = default;
V u_898 = default;
V v_900 = default;
{ V _t896 = ListOf(_a891);
{ V _t897 = GetIdx(_t896, 0D);
u_898 = _t897; }
{ V _t899 = GetIdx(_t896, 1D);
v_900 = _t899; }
}
p_902 = CallT(bp_828, V.Undef, u_898, v_900);
return ((V)(JsStrBuf.Begin().S((Truthy(i_895) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_902.Get(0), (dx_886 is var _t903 && Truthy(_t903) ? _t903 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_902.Get(1), (dy_887 is var _t904 && Truthy(_t904) ? _t904 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _ic[68], ((V)("")))).S("Z").End()))).V, a_885), backG_84);
}, 4, "", true);
box_830 = Fn((V _arrowThis915, int _argc905, V u0_911, V v0_912, V u1_913, V v1_914, V[] _rest906) => {
return Arr(Arr(u0_911, v0_912), Arr(u1_913, v0_912), Arr(u1_913, v1_914), Arr(u0_911, v1_914));
}, 4, "", true);
Call(bq_829, V.Undef, Call(box_830, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), NewObj(2).Put("fill", ((V)("#2a2034"))).Put("opacity", ((V)(0.25))).V, ((V)(2D)), ((V)(3D)));
Call(bq_829, V.Undef, Call(box_830, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), NewObj(4).Put("fill", ((V)("url(#hcBoard)"))).Put("stroke", ((V)("#f4f6fa"))).Put("stroke-width", ((V)(4D))).Put("stroke-linejoin", ((V)("round"))).V);
Call(bq_829, V.Undef, Call(box_830, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", ((V)("#9aa4b4"))).Put("stroke-width", ((V)(1D))).V);
Call(bq_829, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.6))).V);
Call(bq_829, V.Undef, Call(box_830, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", ((V)("#e8483c"))).Put("stroke-width", ((V)(2.4))).V);
Call(bq_829, V.Undef, Call(box_830, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), NewObj(1).Put("fill", ((V)("#e8483c"))).V);
br_831 = CallT(P_56, V.Undef, hx_90, ((V)((RY_46 - 0.02))), ((V)((BZ_48 - 0.01))));
c_832 = CallT(P_56, V.Undef, hx_90, ((V)(RY_46)), ((V)(RZ_47)));
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_831.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_831.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_831.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_831.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_832.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_832.Get(1)) - 1D) - ((RR_44 * ToNum(c_832.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_832.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_832.Get(1)) - 1D) - ((RR_44 * ToNum(c_832.Get(2))) * 0.3)))))).S("Z").End()))).Put("fill", ((V)("#c8501e"))).V, backG_84);
arc_833 = Fn((V _arrowThis927, int _argc916, V a0_922, V a1_923, V w_924, V col_925, V[] _rest917) => {
JsStrBuf d_928 = null;
V g_926 = default;
g_926 = (_argc916 > 4 ? _rest917[0] : V.Undef);
d_928 = JsStrBuf.Local("");
{
double i_929 = 0;
i_929 = 0D;
while (true) {
if (!((i_929 <= 16D))) break;
V a_931 = default;
Tup s_932 = default;
a_931 = Add(a0_922, ((V)((((ToNum(a1_923) - ToNum(a0_922)) * i_929) / 16D))));
s_932 = CallT(P_56, V.Undef, Add(hx_90, ((V)((FdLibm.Cos(ToNum(a_931)) * RR_44)))), ((V)(RY_46)), ((V)((RZ_47 + (FdLibm.Sin(ToNum(a_931)) * RR_44)))));
d_928.S((NumTruthy(i_929) ? "L" : "M")).V(Call(r2_20, V.Undef, s_932.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_932.Get(1)));
i_929++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(d_928.Str))).Put("fill", ((V)("none"))).Put("stroke", col_925).Put("stroke-width", w_924).Put("stroke-linecap", ((V)("round"))).V, g_926);
return default;
}, 5, "", true);
Call(arc_833, V.Undef, GetC(V_53, "a", ref _ic[69]), Add(GetC(V_53, "a", ref _ic[70]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c8501e")), backG_84);
sw_834 = ((netSw_91 * FdLibm.Sin(((ToNum(t_815) - ToNum(netAt_92)) / 70D))) * FdLibm.Exp(((-(ToNum(t_815) - ToNum(netAt_92))) / 500D)));
nd_835 = JsStrBuf.Local("");
ring_836 = Fn((V _arrowThis942, int _argc933, V yy_939, V rr_940, V k_941, V _a938, V[] _rest934) => {
return InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(12D)))).V, "map", ref _ic[71], Fn((V _arrowThis951, int _argc943, V __949, V i_950, V _a947, V _a948, V[] _rest944) => {
double a_952 = 0;
a_952 = (((ToNum(i_950) / 12D) * System.Math.PI) * 2D);
return Call(P_56, V.Undef, Add(Add(hx_90, ((V)((FdLibm.Cos(a_952) * ToNum(rr_940))))), ((V)(((sw_834 * 0.05) * ToNum(k_941))))), yy_939, ((V)((RZ_47 + (FdLibm.Sin(a_952) * ToNum(rr_940))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_837 = Call(ring_836, V.Undef, ((V)(RY_46)), ((V)(RR_44)), ((V)(0D)));
r1_838 = Call(ring_836, V.Undef, ((V)((RY_46 - 0.22))), ((V)((RR_44 * 0.82))), ((V)(1D)));
r2b_839 = Call(ring_836, V.Undef, ((V)((RY_46 - 0.42))), ((V)((RR_44 * 0.6))), ((V)(2D)));
{
double i_953 = 0;
i_953 = 0D;
while (true) {
if (!((i_953 < 12D))) break;
double j_955 = 0;
j_955 = ((i_953 + 1D) % 12D);
nd_835.S("M").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r0_837, i_953), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r0_837, i_953), 1D))).S("L").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r1_838, j_955), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r1_838, j_955), 1D))).S("L").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r2b_839, i_953), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r2b_839, i_953), 1D)));
nd_835.S("M").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r0_837, j_955), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r0_837, j_955), 1D))).S("L").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r1_838, i_953), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r1_838, i_953), 1D))).S("L").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r2b_839, j_955), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r2b_839, j_955), 1D)));
i_953++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(nd_835.Str))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.95))).V, frontG_86);
Call(arc_833, V.Undef, Add(GetC(V_53, "a", ref _ic[72]), ((V)(System.Math.PI))), Add(GetC(V_53, "a", ref _ic[73]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f07a2e")), frontG_86);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(8).Put("cx", Call(r2_20, V.Undef, c_832.Get(0))).Put("cy", Call(r2_20, V.Undef, c_832.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((RR_44 * ToNum(c_832.Get(2))))))).Put("ry", Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_832.Get(2))) * 0.3))))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffb070"))).Put("stroke-width", ((V)(0.8))).Put("opacity", ((V)(0.6))).V, frontG_86);
return default;
}, 1, "drawHoop", false);
stepB_95 = Fn((V _self956, int _argc957, V b_963, V dt_964, V h_965, V t_966, V[] _rest958) => {
V py_968 = default;
double ins0_969 = 0;
double rx_970 = 0;
double rz_971 = 0;
V d_972 = default;
V qx_973 = default;
double qz_974 = 0;
double ex_975 = 0;
double ey_976 = 0;
double ez_977 = 0;
double dist_978 = 0;
double din_979 = 0;
V @out_967 = default;
if (_self956.IsNullish) _self956 = GlobalV;
@out_967 = (_argc957 > 4 ? _rest958[0] : V.Undef);
py_968 = GetC(b_963, "y", ref _ic[74]);
ins0_969 = Hypot((ToNum(GetC(b_963, "x", ref _ic[75])) - ToNum(h_965)), (ToNum(GetC(b_963, "z", ref _ic[76])) - RZ_47));
OpSet(b_963, "vy", 1, ((V)((G_42 * ToNum(dt_964)))));
OpSet(b_963, "x", 0, ((V)((ToNum(GetC(b_963, "vx", ref _ic[77])) * ToNum(dt_964)))));
OpSet(b_963, "y", 0, ((V)((ToNum(GetC(b_963, "vy", ref _ic[78])) * ToNum(dt_964)))));
OpSet(b_963, "z", 0, ((V)((ToNum(GetC(b_963, "vz", ref _ic[79])) * ToNum(dt_964)))));
rx_970 = (ToNum(GetC(b_963, "x", ref _ic[80])) - ToNum(h_965));
rz_971 = (ToNum(GetC(b_963, "z", ref _ic[81])) - RZ_47);
d_972 = (((V)(Hypot(rx_970, rz_971))) is var _t980 && Truthy(_t980) ? _t980 : ((V)(0.000001)));
qx_973 = Add(h_965, ((V)(((RR_44 * rx_970) / ToNum(d_972)))));
qz_974 = (RZ_47 + ((RR_44 * rz_971) / ToNum(d_972)));
ex_975 = (ToNum(GetC(b_963, "x", ref _ic[82])) - ToNum(qx_973));
ey_976 = (ToNum(GetC(b_963, "y", ref _ic[83])) - RY_46);
ez_977 = (ToNum(GetC(b_963, "z", ref _ic[84])) - qz_974);
dist_978 = Hypot(ex_975, ey_976, ez_977);
if ((dist_978 < (BR_43 + RT_45))) {
double nx_981 = 0;
double ny_982 = 0;
double nz_983 = 0;
double vn_984 = 0;
nx_981 = (ex_975 / dist_978);
ny_982 = (ey_976 / dist_978);
nz_983 = (ez_977 / dist_978);
vn_984 = (((ToNum(GetC(b_963, "vx", ref _ic[85])) * nx_981) + (ToNum(GetC(b_963, "vy", ref _ic[86])) * ny_982)) + (ToNum(GetC(b_963, "vz", ref _ic[87])) * nz_983));
if ((vn_984 < 0D)) {
OpSet(b_963, "vx", 1, ((V)(((1.55 * vn_984) * nx_981))));
OpSet(b_963, "vy", 1, ((V)(((1.55 * vn_984) * ny_982))));
OpSet(b_963, "vz", 1, ((V)(((1.55 * vn_984) * nz_983))));
OpSet(b_963, "vx", 2, ((V)(0.92)));
OpSet(b_963, "vz", 2, ((V)(0.92)));
IncM(b_963, "rim", 1D, false);
InvokeC(GetC(@out_967, "ev", ref _ic[88]), "push", ref _ic[89], Arr(t_966, ((V)("rim"))));
}
Set(b_963, "x", Add(qx_973, ((V)((nx_981 * (BR_43 + RT_45))))));
Set(b_963, "y", ((V)((RY_46 + (ny_982 * (BR_43 + RT_45))))));
Set(b_963, "z", ((V)((qz_974 + (nz_983 * (BR_43 + RT_45))))));
}
if ((((((GtN(GetC(b_963, "vz", ref _ic[90]), 0D) && GtN(Add(GetC(b_963, "z", ref _ic[91]), ((V)(BR_43))), BZ_48)) && LtN(GetC(b_963, "z", ref _ic[92]), (BZ_48 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_963, "x", ref _ic[93])) - ToNum(h_965))) < (0.9 + (BR_43 * 0.5)))) && GtN(GetC(b_963, "y", ref _ic[94]), (2.78 - (BR_43 * 0.5)))) && LtN(GetC(b_963, "y", ref _ic[95]), (3.85 + (BR_43 * 0.5))))) {
Set(b_963, "vz", ((V)(((-ToNum(GetC(b_963, "vz", ref _ic[96]))) * 0.6))));
OpSet(b_963, "vx", 2, ((V)(0.9)));
Set(b_963, "z", ((V)((BZ_48 - BR_43))));
IncM(b_963, "board", 1D, false);
InvokeC(GetC(@out_967, "ev", ref _ic[97]), "push", ref _ic[98], Arr(t_966, ((V)("board"))));
}
din_979 = Hypot((ToNum(GetC(b_963, "x", ref _ic[99])) - ToNum(h_965)), (ToNum(GetC(b_963, "z", ref _ic[100])) - RZ_47));
if ((((LtN(GetC(b_963, "y", ref _ic[101]), RY_46) && GtN(GetC(b_963, "y", ref _ic[102]), (RY_46 - 0.45))) && (ins0_969 < RR_44)) && GeN(py_968, (RY_46 - 0.45)))) {
if ((din_979 > ((RR_44 * 0.78) - (BR_43 * 0.4)))) {
double k_985 = 0;
k_985 = (((RR_44 * 0.78) - (BR_43 * 0.4)) / din_979);
Set(b_963, "x", Add(h_965, ((V)(((ToNum(GetC(b_963, "x", ref _ic[103])) - ToNum(h_965)) * k_985)))));
Set(b_963, "z", ((V)((RZ_47 + ((ToNum(GetC(b_963, "z", ref _ic[104])) - RZ_47) * k_985)))));
}
OpSet(b_963, "vx", 2, ((V)(0.9)));
OpSet(b_963, "vz", 2, ((V)(0.9)));
OpSet(b_963, "vy", 2, ((V)(0.97)));
}
if (((((!(Truthy(GetC(b_963, "scored", ref _ic[105]))) && GeN(py_968, RY_46)) && LtN(GetC(b_963, "y", ref _ic[106]), RY_46)) && LtN(GetC(b_963, "vy", ref _ic[107]), 0D)) && (Hypot((ToNum(GetC(b_963, "x", ref _ic[108])) - ToNum(h_965)), (ToNum(GetC(b_963, "z", ref _ic[109])) - RZ_47)) < (RR_44 - 0.02)))) {
Set(b_963, "scored", ((V)(1D)));
Set(@out_967, "scored", ((V)(1D)));
Set(@out_967, "swish", ((V)(((!(Truthy(GetC(b_963, "rim", ref _ic[110]))) && !(Truthy(GetC(b_963, "board", ref _ic[111])))) ? 1D : 0D))));
Set(@out_967, "tScore", t_966);
InvokeC(GetC(@out_967, "ev", ref _ic[112]), "push", ref _ic[113], Arr(t_966, ((V)("basket"))));
}
if (LtN(GetC(b_963, "y", ref _ic[114]), BR_43)) {
Set(b_963, "y", ((V)(BR_43)));
if ((System.Math.Abs(ToNum(GetC(b_963, "vy", ref _ic[115]))) > 1.2)) {
IncM(b_963, "bounces", 1D, false);
InvokeC(GetC(@out_967, "ev", ref _ic[116]), "push", ref _ic[117], Arr(t_966, ((V)("ground"))));
if (LtN(GetC(@out_967, "tGround", ref _ic[118]), 0D)) {
Set(@out_967, "tGround", t_966);
}
}
Set(b_963, "vy", ((V)(((-ToNum(GetC(b_963, "vy", ref _ic[119]))) * 0.55))));
OpSet(b_963, "vx", 2, ((V)(0.8)));
OpSet(b_963, "vz", 2, ((V)(0.8)));
if ((System.Math.Abs(ToNum(GetC(b_963, "vy", ref _ic[120]))) < 0.6)) {
Set(b_963, "vy", ((V)(0D)));
}
}
return default;
}, 5, "stepB", false);
sim_96 = Fn((V _self986, int _argc987, V k_993, V a_994, V tL_995, V _a992, V[] _rest988) => {
V v_996 = default;
V ph_997 = default;
double ct_998 = 0;
V b_999 = default;
V @out_1000 = default;
double n_1001 = 0;
if (_self986.IsNullish) _self986 = GlobalV;
v_996 = Call(vOf_73, V.Undef, k_993);
ph_997 = Add(PH0_70, ((V)(((Sign(ToNum(a_994)) * Pow(System.Math.Abs(ToNum(a_994)), 1.8)) * 0.16))));
ct_998 = FdLibm.Cos(TH_59);
b_999 = NewObj(10).Put("x", GetIdx(REL_68, 0D)).Put("y", GetIdx(REL_68, 1D)).Put("z", GetIdx(REL_68, 2D)).Put("vx", ((V)(((FdLibm.Sin(ToNum(ph_997)) * ToNum(v_996)) * ct_998)))).Put("vz", ((V)(((FdLibm.Cos(ToNum(ph_997)) * ToNum(v_996)) * ct_998)))).Put("vy", ((V)((ToNum(v_996) * FdLibm.Sin(TH_59))))).Put("rim", ((V)(0D))).Put("board", ((V)(0D))).Put("scored", ((V)(0D))).Put("bounces", ((V)(0D))).V;
@out_1000 = NewObj(9).Put("pos", Arr()).Put("ev", Arr()).Put("scored", ((V)(0D))).Put("swish", ((V)(0D))).Put("tScore", ((V)((-1D)))).Put("tGround", ((V)((-1D)))).Put("k", k_993).Put("a", a_994).Put("tL", tL_995).V;
n_1001 = Round((LIFE_63 / DT_62));
{
double i_1002 = 0;
i_1002 = 0D;
while (true) {
if (!((i_1002 <= n_1001))) break;
double t_1004 = 0;
t_1004 = (i_1002 * DT_62);
InvokeC(GetC(@out_1000, "pos", ref _ic[124]), "push", ref _ic[125], Arr(GetC(b_999, "x", ref _ic[121]), GetC(b_999, "y", ref _ic[122]), GetC(b_999, "z", ref _ic[123])));
Call(stepB_95, V.Undef, b_999, ((V)(DT_62)), Call(hxAt_78, V.Undef, Add(tL_995, ((V)((t_1004 * 1000D))))), ((V)(t_1004)), @out_1000);
i_1002++;
}
}
return @out_1000;
return default;
}, 3, "sim", false);
mkBall_114 = Fn((V _self1005, int _argc1006, V layer_1012, V _a1009, V _a1010, V _a1011, V[] _rest1007) => {
V g_1013 = default;
V sh_1014 = default;
V b_1015 = default;
V sm_1016 = default;
V hl_1017 = default;
V fl_1018 = default;
if (_self1005.IsNullish) _self1005 = GlobalV;
g_1013 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1012 is var _t1019 && Truthy(_t1019) ? _t1019 : slotH_88));
sh_1014 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#2a2034"))).Put("opacity", ((V)(0.18))).V, shG_82);
b_1015 = Call(S_17, V.Undef, ((V)("circle")), NewObj(2).Put("r", ((V)(10D))).Put("fill", ((V)("url(#ygBall)"))).V, g_1013);
sm_1016 = Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#7a3410"))).Put("stroke-width", ((V)(1.4))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.85))).V, g_1013);
hl_1017 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.35))).V, g_1013);
fl_1018 = Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd84a"))).Put("stroke-width", ((V)(2D))).Put("opacity", ((V)(0D))).V, g_1013);
return NewObj(12).Put("g", g_1013).Put("sh", sh_1014).Put("b", b_1015).Put("sm", sm_1016).Put("hl", hl_1017).Put("fl", fl_1018).Put("x", GetIdx(HOLD_67, 0D)).Put("y", GetIdx(HOLD_67, 1D)).Put("z", GetIdx(HOLD_67, 2D)).Put("spin", ((V)(0D))).Put("born", tNow_109).Put("fire", ((V)(0D))).V;
return default;
}, 1, "mkBall", false);
drawBall_115 = Fn((V _self1020, int _argc1021, V o_1027, V t_1028, V _a1025, V _a1026, V[] _rest1022) => {
Tup s_1029 = default;
double r_1030 = 0;
V sp_1031 = default;
double c_1032 = 0;
double sn_1033 = 0;
Tup g0_1034 = default;
V hgt_1035 = default;
if (_self1020.IsNullish) _self1020 = GlobalV;
s_1029 = CallT(P_56, V.Undef, GetC(o_1027, "x", ref _ic[126]), GetC(o_1027, "y", ref _ic[127]), GetC(o_1027, "z", ref _ic[128]));
r_1030 = ((BR_43 * ToNum(s_1029.Get(2))) * ToNum((GetC(o_1027, "pop", ref _ic[130]).IsNullish ? ((V)(1D)) : GetC(o_1027, "pop", ref _ic[129]))));
InvokeC(GetC(o_1027, "b", ref _ic[131]), "setAttribute", ref _ic[132], ((V)("cx")), Call(r2_20, V.Undef, s_1029.Get(0)));
InvokeC(GetC(o_1027, "b", ref _ic[133]), "setAttribute", ref _ic[134], ((V)("cy")), Call(r2_20, V.Undef, s_1029.Get(1)));
InvokeC(GetC(o_1027, "b", ref _ic[135]), "setAttribute", ref _ic[136], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1030))));
sp_1031 = GetC(o_1027, "spin", ref _ic[137]);
c_1032 = FdLibm.Cos(ToNum(sp_1031));
sn_1033 = FdLibm.Sin(ToNum(sp_1031));
InvokeC(GetC(o_1027, "sm", ref _ic[138]), "setAttribute", ref _ic[139], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1029.Get(0)) - (r_1030 * c_1032)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1029.Get(1)) - (r_1030 * sn_1033)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1029.Get(0), ((V)((r_1030 * c_1032)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1029.Get(1), ((V)((r_1030 * sn_1033)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1029.Get(0), ((V)((r_1030 * sn_1033)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1029.Get(1)) - (r_1030 * c_1032)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1029.Get(0)) - ((r_1030 * 0.25) * c_1032)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1029.Get(1)) - ((r_1030 * 0.25) * sn_1033)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1029.Get(0)) - (r_1030 * sn_1033)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1029.Get(1), ((V)((r_1030 * c_1032)))))).End())));
InvokeC(GetC(o_1027, "hl", ref _ic[140]), "setAttribute", ref _ic[141], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1029.Get(0)) - (r_1030 * 0.35))))));
InvokeC(GetC(o_1027, "hl", ref _ic[142]), "setAttribute", ref _ic[143], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1029.Get(1)) - (r_1030 * 0.4))))));
InvokeC(GetC(o_1027, "hl", ref _ic[144]), "setAttribute", ref _ic[145], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1030 * 0.4)))));
InvokeC(GetC(o_1027, "hl", ref _ic[146]), "setAttribute", ref _ic[147], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1030 * 0.25)))));
InvokeC(GetC(o_1027, "fl", ref _ic[148]), "setAttribute", ref _ic[149], ((V)("cx")), Call(r2_20, V.Undef, s_1029.Get(0)));
InvokeC(GetC(o_1027, "fl", ref _ic[150]), "setAttribute", ref _ic[151], ((V)("cy")), Call(r2_20, V.Undef, s_1029.Get(1)));
InvokeC(GetC(o_1027, "fl", ref _ic[152]), "setAttribute", ref _ic[153], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1030 + 2D)))));
InvokeC(GetC(o_1027, "fl", ref _ic[155]), "setAttribute", ref _ic[156], ((V)("opacity")), ((V)((Truthy(GetC(o_1027, "fire", ref _ic[154])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1028) / 60D)))) : 0D))));
g0_1034 = CallT(P_56, V.Undef, GetC(o_1027, "x", ref _ic[157]), ((V)(0D)), GetC(o_1027, "z", ref _ic[158]));
hgt_1035 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1027, "y", ref _ic[159])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1027, "sh", ref _ic[161]), "setAttribute", ref _ic[162], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1034.Get(0), ((V)((ToNum(GetC(o_1027, "y", ref _ic[160])) * 3D))))));
InvokeC(GetC(o_1027, "sh", ref _ic[163]), "setAttribute", ref _ic[164], ((V)("cy")), Call(r2_20, V.Undef, g0_1034.Get(1)));
InvokeC(GetC(o_1027, "sh", ref _ic[165]), "setAttribute", ref _ic[166], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1034.Get(2))) * 1.1) * ToNum(hgt_1035))))));
InvokeC(GetC(o_1027, "sh", ref _ic[167]), "setAttribute", ref _ic[168], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1034.Get(2))) * 0.3) * ToNum(hgt_1035))))));
InvokeC(GetC(o_1027, "sh", ref _ic[169]), "setAttribute", ref _ic[170], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1035))))));
return default;
}, 2, "drawBall", false);
pullOf_116 = Fn((V _self1036, int _argc1037, V d_1043, V _a1040, V _a1041, V _a1042, V[] _rest1038) => {
double len_1044 = 0;
if (_self1036.IsNullish) _self1036 = GlobalV;
len_1044 = Hypot(ToNum(GetC(d_1043, "x", ref _ic[171])), ToNum(GetC(d_1043, "y", ref _ic[172])));
if ((LtN(GetC(d_1043, "y", ref _ic[173]), 6D) || (len_1044 < 16D))) {
return V.Null;
}
return NewObj(2).Put("k", Call(cl_18, V.Undef, ((V)(((len_1044 - 16D) / PULL_61))), ((V)(0D)), ((V)(1D)))).Put("a", Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_1043, "x", ref _ic[174]))) / Max(60D, ToNum(GetC(d_1043, "y", ref _ic[175])))) * 0.9))), ((V)((-1.2))), ((V)(1.2)))).V;
return default;
}, 1, "pullOf", false);
drawPath_117 = Fn((V _self1045, int _argc1046, V S1_1052, V _a1049, V _a1050, V _a1051, V[] _rest1047) => {
V ok_1053 = default;
V col_1054 = default;
V end_1055 = default;
Tup c_1056 = default;
if (_self1045.IsNullish) _self1045 = GlobalV;
Set(pathG_87, "innerHTML", ((V)("")));
Set(bandG_89, "innerHTML", ((V)("")));
if ((!(Truthy(S1_1052)) || !(Truthy(aim_110)))) {
return default;
}
ok_1053 = GetC(S1_1052, "scored", ref _ic[176]);
col_1054 = ((V)((Truthy(ok_1053) ? "#38d96a" : "#ff4d5e")));
end_1055 = (Truthy(ok_1053) ? Add(GetC(S1_1052, "tScore", ref _ic[177]), ((V)(0.14))) : ((V)(Min(1.7, ToNum((GtN(GetC(S1_1052, "tGround", ref _ic[179]), 0D) ? GetC(S1_1052, "tGround", ref _ic[178]) : ((V)(1.7)))), ToNum(Add(GetIdx((InvokeC(GetC(S1_1052, "ev", ref _ic[180]), "find", ref _ic[181], Fn((V _arrowThis1064, int _argc1057, V e_1063, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
return ((SEqS(GetIdx(e_1063, 1D), "rim") || SEqS(GetIdx(e_1063, 1D), "board")) ? V.True : V.False);
}, 1, "", true)) is var _t1065 && Truthy(_t1065) ? _t1065 : Arr(((V)(9D)))), 0D), ((V)(0.35))))))));
{
double t_1066 = 0;
double i_1067 = 0;
t_1066 = 0.03;
i_1067 = 0D;
while (true) {
if (!(Le(((V)(t_1066)), end_1055))) break;
Tup p_1069 = default;
Tup s_1070 = default;
V r_1071 = default;
p_1069 = CallT(posAt_97, V.Undef, S1_1052, ((V)(t_1066)));
s_1070 = CallT(P_56, V.Undef, p_1069.Get(0), p_1069.Get(1), p_1069.Get(2));
r_1071 = Call(cl_18, V.Undef, ((V)(((2.9 * ToNum(s_1070.Get(2))) / 170D))), ((V)(1.4)), ((V)(3.2)));
Call(S_17, V.Undef, ((V)("circle")), NewObj(5).Put("cx", Call(r2_20, V.Undef, s_1070.Get(0))).Put("cy", Call(r2_20, V.Undef, s_1070.Get(1))).Put("r", Call(r2_20, V.Undef, Add(r_1071, ((V)(1.1))))).Put("fill", ((V)("#1e1430"))).Put("opacity", ((V)(0.32))).V, pathG_87);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, s_1070.Get(0))).Put("cy", Call(r2_20, V.Undef, s_1070.Get(1))).Put("r", Call(r2_20, V.Undef, r_1071)).Put("fill", col_1054).V, pathG_87);
t_1066 = (t_1066 + (1D / 30D));
i_1067++;
}
}
c_1056 = CallT(P_56, V.Undef, Call(hxAt_78, V.Undef, Add(GetC(S1_1052, "tL", ref _ic[182]), ((V)((ToNum(GetC(S1_1052, "tScore", ref _ic[183])) * 1000D))))), ((V)(RY_46)), ((V)(RZ_47)));
if (Truthy(ok_1053)) {
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(8).Put("cx", Call(r2_20, V.Undef, c_1056.Get(0))).Put("cy", Call(r2_20, V.Undef, c_1056.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_1056.Get(2))) + 4D))))).Put("ry", Call(r2_20, V.Undef, ((V)((((RR_44 * ToNum(c_1056.Get(2))) * 0.3) + 3D))))).Put("fill", ((V)("none"))).Put("stroke", col_1054).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.9))).V, pathG_87);
}
Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic[184]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic[185]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_110, "x", ref _ic[186]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_110, "y", ref _ic[187]))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).Put("stroke-dasharray", ((V)("2 6"))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.8))).V, bandG_89);
Call(S_17, V.Undef, ((V)("circle")), NewObj(7).Put("cx", Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic[188]))).Put("cy", Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic[189]))).Put("r", ((V)(6D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.85))).V, bandG_89);
Call(S_17, V.Undef, ((V)("circle")), NewObj(7).Put("cx", Call(r2_20, V.Undef, GetC(aim_110, "x", ref _ic[190]))).Put("cy", Call(r2_20, V.Undef, GetC(aim_110, "y", ref _ic[191]))).Put("r", ((V)(9D))).Put("fill", col_1054).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.95))).V, bandG_89);
return default;
}, 1, "drawPath", false);
release_118 = Fn((V _self1072, int _argc1073, V k_1079, V a_1080, V S0_1081, V _a1078, V[] _rest1074) => {
V tL_1082 = default;
V S1_1083 = default;
if (_self1072.IsNullish) _self1072 = GlobalV;
if (Truthy(((!(Truthy(held_102)) ? V.True : V.False) is var _t1084 && Truthy(_t1084) ? _t1084 : thr_111))) {
return default;
}
tL_1082 = (Truthy(S0_1081) ? GetC(S0_1081, "tL", ref _ic[192]) : Add(tNow_109, ((V)(THROW_60))));
S1_1083 = (Truthy((S0_1081 is var _t1085 && !Truthy(_t1085) ? _t1085 : ((System.Math.Abs((ToNum(GetC(S0_1081, "tL", ref _ic[193])) - ToNum(tL_1082))) < 1D) ? V.True : V.False))) ? S0_1081 : Call(sim_96, V.Undef, k_1079, a_1080, tL_1082));
thr_111 = NewObj(6).Put("t0", tNow_109).Put("tL", tL_1082).Put("k", k_1079).Put("a", a_1080).Put("S", S1_1083).Put("from", Arr(GetC(held_102, "x", ref _ic[194]), GetC(held_102, "y", ref _ic[195]), GetC(held_102, "z", ref _ic[196]))).V;
aim_110 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
InvokeC(SFX_21, "whoosh", ref _ic[197]);
return default;
}, 3, "release", false);
launch_119 = Fn((V _self1086, int _argc1087, V _a1089, V _a1090, V _a1091, V _a1092, V[] _rest1088) => {
V b_1093 = default;
if (_self1086.IsNullish) _self1086 = GlobalV;
b_1093 = held_102;
held_102 = V.Null;
Set(b_1093, "S", GetC(thr_111, "S", ref _ic[198]));
Set(b_1093, "tl", GetC(thr_111, "tL", ref _ic[199]));
Set(b_1093, "fired", ((V)(0D)));
Set(b_1093, "fire", ((V)(((fire_105 > 0D) ? 1D : 0D))));
Set(b_1093, "missed", ((V)(0D)));
InvokeC(balls_101, "push", ref _ic[200], b_1093);
lastThrow_112 = NewObj(2).Put("tL", GetC(thr_111, "tL", ref _ic[201])).Put("k", GetC(thr_111, "k", ref _ic[202])).V;
thr_111 = V.Null;
nextAt_103 = Add(tNow_109, ((V)(640D)));
return default;
}, 0, "launch", false);
basket_120 = Fn((V _self1094, int _argc1095, V b_1101, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
V sw_1102 = default;
double pts_1103 = 0;
Tup c_1104 = default;
if (_self1094.IsNullish) _self1094 = GlobalV;
made_108++;
if ((++atSpot_126 >= 3D)) {
wantMove_127 = (true ? V.True : V.False);
}
sw_1102 = GetC(GetC(b_1101, "S", ref _ic[203]), "swish", ref _ic[204]);
streak_104++;
if (((streak_104 >= 3D) && !(NumTruthy(fire_105)))) {
fire_105 = 1D;
Invoke(ctx_36, "toast", ((V)("On fire!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _ic[205]);
}
pts_1103 = ((Truthy(sw_1102) ? 3D : 2D) * (NumTruthy(fire_105) ? 2D : 1D));
c_1104 = CallT(P_56, V.Undef, hx_90, ((V)(RY_46)), ((V)(RZ_47)));
Invoke(ctx_36, "add", ((V)(pts_1103)), c_1104.Get(0), ((V)((ToNum(c_1104.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1102) ? "Swish! +" : "+")).N(pts_1103).End())), ((V)((Truthy(sw_1102) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_36, "burst", c_1104.Get(0), Add(c_1104.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), NewObj(2).Put("v", ((V)(120D))).Put("life", ((V)(0.9))).V);
netSw_91 = 1D;
netAt_92 = tNow_109;
cheerT_106 = tNow_109;
InvokeC(SFX_21, "swish", ref _ic[206]);
Call(G("setTimeout"), V.Undef, GetC(SFX_21, "score", ref _ic[208]), ((V)(80D)));
if (Truthy((GetC(ctx_36, "addTime", ref _ic[209]) is var _t1105 && !Truthy(_t1105) ? _t1105 : GetC(ctx_36, "playing", ref _ic[210])))) {
InvokeC(ctx_36, "addTime", ref _ic[211], ((V)(10D)));
InvokeC(ctx_36, "toast", ref _ic[212], ((V)("+10s")), ((V)((ToNum(W_39) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_121 = Fn((V _self1106, int _argc1107, V _a1109, V _a1110, V _a1111, V _a1112, V[] _rest1108) => {
if (_self1106.IsNullish) _self1106 = GlobalV;
missT_107 = tNow_109;
if (NumTruthy(streak_104)) {
streak_104 = 0D;
if (NumTruthy(fire_105)) {
fire_105 = 0D;
InvokeC(ctx_36, "toast", ref _ic[213], ((V)("Fire out")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_122 = Fn((V _self1113, int _argc1114, V _a1116, V _a1117, V _a1118, V _a1119, V[] _rest1115) => {
V busyTo_1120 = default;
if (_self1113.IsNullish) _self1113 = GlobalV;
busyTo_1120 = Add(InvokeSpread(G("Math"), "max", new ArrBuilder().Add(tNow_109).Spread(InvokeC(balls_101, "map", ref _ic[215], Fn((V _arrowThis1128, int _argc1121, V b_1127, V _a1124, V _a1125, V _a1126, V[] _rest1122) => {
return Add(GetC(b_1127, "tl", ref _ic[214]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_111) ? Add(GetC(thr_111, "tL", ref _ic[216]), ((V)(2400D))) : ((V)(0D)))).Add((Truthy(aim_110) ? Add(Add(tNow_109, ((V)(THROW_60))), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_36, "score", ref _ic[217]), 20D) && SEqN(GetC(M_77, "t1", ref _ic[218]), double.PositiveInfinity)) && !(Truthy(GetC(api_137, "_still", ref _ic[219]))))) {
Set(M_77, "t1", busyTo_1120);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1142, int _argc1136, V _a1138, V _a1139, V _a1140, V _a1141, V[] _rest1137) => {
if (Truthy(GetC(ctx_36, "playing", ref _ic[223]))) {
InvokeC(ctx_36, "toast", ref _ic[224], ((V)("The hoop moves!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_77, "t1", ref _ic[225])) - ToNum(tNow_109))))));
}
if (((GeN(GetC(ctx_36, "score", ref _ic[226]), 50D) && LtN(GetC(M_77, "t1", ref _ic[227]), double.PositiveInfinity)) && SEqN(GetC(M_77, "t2", ref _ic[228]), double.PositiveInfinity))) {
Set(M_77, "t2", ((V)(Max(ToNum(busyTo_1120), ToNum(Add(GetC(M_77, "t1", ref _ic[229]), ((V)(1500D))))))));
}
return default;
}, 0, "schedule", false);
place_131 = Fn((V _self1143, int _argc1144, V el_1150, V a_1151, V d_1152, V _a1149, V[] _rest1145) => {
if (_self1143.IsNullish) _self1143 = GlobalV;
Set(GetC(el_1150, "style", ref _ic[230]), "transformOrigin", ((V)(JsStrBuf.Begin().S("50% ").V(Call(r2_20, V.Undef, ((V)(((166D / ToNum(H_40)) * 100D))))).S("%").End())));
Set(GetC(el_1150, "style", ref _ic[233]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_20, V.Undef, ((V)((((H1153(ToNum(GetC(V_53, "a", ref _ic[231]))) - H1153(ToNum(a_1151))) / ToNum(W_39)) * 100D))))).S("%) scale(").V(Call(r2_20, V.Undef, ((V)((ToNum(Call(scD_130, V.Undef, GetC(V_53, "d", ref _ic[232]))) / ToNum(Call(scD_130, V.Undef, d_1152))))))).S(")").End())));
return default;
}, 3, "place", false);
startMove_132 = Fn((V _self1155, int _argc1156, V t_1162, V _a1159, V _a1160, V _a1161, V[] _rest1157) => {
double to_1163 = 0;
V a1_1164 = default;
V d1_1165 = default;
V sa_1166 = default;
V sd_1167 = default;
if (_self1155.IsNullish) _self1155 = GlobalV;
to_1163 = ((spot_125 + 1D) % ToNum(GetC(SPOTS_123, "length", ref _ic[234])));
{ V _t1168 = GetIdx(SPOTS_123, to_1163);
{ V _t1169 = ListOf(_t1168);
{ V _t1170 = GetIdx(_t1169, 0D);
a1_1164 = _t1170; }
{ V _t1171 = GetIdx(_t1169, 1D);
d1_1165 = _t1171; }
} }
InvokeC(balls_101, "forEach", ref _ic[239], Fn((V _arrowThis1179, int _argc1172, V b_1178, V _a1175, V _a1176, V _a1177, V[] _rest1173) => {
InvokeC(GetC(b_1178, "g", ref _ic[235]), "remove", ref _ic[236]);
InvokeC(GetC(b_1178, "sh", ref _ic[237]), "remove", ref _ic[238]);
return default;
}, 1, "", true));
balls_101 = Arr();
mv_128 = NewObj(8).Put("t0", t_1162).Put("a0", GetC(V_53, "a", ref _ic[240])).Put("d0", GetC(V_53, "d", ref _ic[241])).Put("a1", a1_1164).Put("d1", d1_1165).Put("dir", ((V)(Sign((ToNum(a1_1164) - ToNum(GetC(V_53, "a", ref _ic[242]))))))).Put("old", court_80).Put("lt", ((V)(0D))).V;
spot_125 = to_1163;
atSpot_126 = 0D;
wantMove_127 = (false ? V.True : V.False);
sa_1166 = GetC(V_53, "a", ref _ic[243]);
sd_1167 = GetC(V_53, "d", ref _ic[244]);
Call(setView_72, V.Undef, a1_1164, d1_1165);
court_80 = Call(S_17, V.Undef, ((V)("svg")), NewObj(4).Put("viewBox", ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End()))).Put("class", ((V)("yg-layer"))).Put("preserveAspectRatio", ((V)("none"))).Put("style", ((V)("overflow:visible"))).V);
InvokeC(GetC(bg_37, "parentNode", ref _ic[245]), "insertBefore", ref _ic[246], court_80, bg_37);
Call(drawCourt_81, V.Undef, court_80);
Call(setView_72, V.Undef, sa_1166, sd_1167);
Set(GetC(court_80, "style", ref _ic[247]), "opacity", ((V)(0D)));
if (Truthy((GetC(ctx_36, "addTime", ref _ic[248]) is var _t1180 && !Truthy(_t1180) ? _t1180 : GetC(ctx_36, "playing", ref _ic[249])))) {
InvokeC(ctx_36, "addTime", ref _ic[250], ((V)((MOVE_124 / 1000D))));
}
InvokeC(ctx_36, "toast", ref _ic[251], ((V)("New spot!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_133 = Fn((V _self1181, int _argc1182, V t_1188, V _a1185, V _a1186, V _a1187, V[] _rest1183) => {
V u_1189 = default;
V e_1190 = default;
V f_1191 = default;
if (_self1181.IsNullish) _self1181 = GlobalV;
if (!(Truthy(mv_128))) {
return default;
}
u_1189 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1188) - ToNum(GetC(mv_128, "t0", ref _ic[252]))) / MOVE_124))), ((V)(0D)), ((V)(1D)));
e_1190 = Call(SM_64, V.Undef, u_1189);
f_1191 = Call(SM_64, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(u_1189) - 0.15) / 0.6))), ((V)(0D)), ((V)(1D))));
Call(setView_72, V.Undef, Call(lerp_19, V.Undef, GetC(mv_128, "a0", ref _ic[253]), GetC(mv_128, "a1", ref _ic[254]), e_1190), Call(lerp_19, V.Undef, GetC(mv_128, "d0", ref _ic[255]), GetC(mv_128, "d1", ref _ic[256]), e_1190));
lastHx_93 = V.Null;
Call(place_131, V.Undef, GetC(mv_128, "old", ref _ic[257]), GetC(mv_128, "a0", ref _ic[258]), GetC(mv_128, "d0", ref _ic[259]));
Set(GetC(GetC(mv_128, "old", ref _ic[260]), "style", ref _ic[261]), "opacity", Call(r2_20, V.Undef, ((V)((1D - ToNum(f_1191))))));
Call(place_131, V.Undef, court_80, GetC(mv_128, "a1", ref _ic[262]), GetC(mv_128, "d1", ref _ic[263]));
Set(GetC(court_80, "style", ref _ic[264]), "opacity", Call(r2_20, V.Undef, f_1191));
if (GeN(u_1189, 1D)) {
InvokeC(GetC(mv_128, "old", ref _ic[265]), "remove", ref _ic[266]);
Set(GetC(court_80, "style", ref _ic[267]), "transform", ((V)("")));
Set(GetC(court_80, "style", ref _ic[268]), "opacity", ((V)("")));
mv_128 = V.Null;
}
return default;
}, 1, "stepMove", false);
goSpot_134 = Fn((V _self1192, int _argc1193, V i_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
V a_1200 = default;
V d_1201 = default;
if (_self1192.IsNullish) _self1192 = GlobalV;
if (Truthy(mv_128)) {
InvokeC(GetC(mv_128, "old", ref _ic[269]), "remove", ref _ic[270]);
mv_128 = V.Null;
}
spot_125 = (ToNum(i_1199) % ToNum(GetC(SPOTS_123, "length", ref _ic[271])));
atSpot_126 = 0D;
wantMove_127 = (false ? V.True : V.False);
{ V _t1202 = GetIdx(SPOTS_123, spot_125);
{ V _t1203 = ListOf(_t1202);
{ V _t1204 = GetIdx(_t1203, 0D);
a_1200 = _t1204; }
{ V _t1205 = GetIdx(_t1203, 1D);
d_1201 = _t1205; }
} }
if ((SEq(a_1200, GetC(V_53, "a", ref _ic[272])) && SEq(d_1201, GetC(V_53, "d", ref _ic[273])))) {
return default;
}
Call(setView_72, V.Undef, a_1200, d_1201);
lastHx_93 = V.Null;
Set(court_80, "innerHTML", ((V)("")));
Set(GetC(court_80, "style", ref _ic[274]), "transform", ((V)("")));
Set(GetC(court_80, "style", ref _ic[275]), "opacity", ((V)("")));
Call(drawCourt_81, V.Undef, court_80);
return default;
}, 1, "goSpot", false);
poseMe_135 = Fn((V _self1206, int _argc1207, V t_1213, V _a1210, V _a1211, V _a1212, V[] _rest1208) => {
V E_1214 = default;
double tc_1215 = 0;
double tm_1216 = 0;
double yw_1217 = 0;
if (_self1206.IsNullish) _self1206 = GlobalV;
E_1214 = NewObj(6).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("lift", ((V)(0D))).Put("sq", ((V)(0D))).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).V;
if (Truthy(thr_111)) {
V u_1218 = default;
V k_1219 = default;
V w_1220 = default;
u_1218 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1213) - ToNum(GetC(thr_111, "t0", ref _ic[276]))) / Max(1D, (ToNum(GetC(thr_111, "tL", ref _ic[277])) - ToNum(GetC(thr_111, "t0", ref _ic[278]))))))), ((V)(0D)), ((V)(1D)));
k_1219 = GetC(thr_111, "k", ref _ic[279]);
w_1220 = NewObj(4).Put("armL", ((V)((128D - (34D * ToNum(k_1219)))))).Put("armR", ((V)((128D - (34D * ToNum(k_1219)))))).Put("lift", ((V)(((-1.6) * ToNum(k_1219))))).Put("sq", ((V)((0.12 * ToNum(k_1219))))).V;
E_1214 = NewObj(6).Put("armL", Call(lerp_19, V.Undef, GetC(w_1220, "armL", ref _ic[280]), ((V)(172D)), ((V)(H1221(ToNum(u_1218)))))).Put("armR", Call(lerp_19, V.Undef, GetC(w_1220, "armR", ref _ic[281]), ((V)(172D)), ((V)(H1221(ToNum(u_1218)))))).Put("lift", Call(lerp_19, V.Undef, GetC(w_1220, "lift", ref _ic[282]), ((V)(7D)), ((V)(H1221(ToNum(u_1218)))))).Put("sq", Call(lerp_19, V.Undef, GetC(w_1220, "sq", ref _ic[283]), ((V)((-0.1))), ((V)(H1221(ToNum(u_1218)))))).Put("tilt", ((V)(((ToNum(GetC(thr_111, "a", ref _ic[284])) * 6D) * (1D - ToNum(u_1218)))))).Put("lean", ((V)(0D))).V;
} else {
if (Truthy((lastThrow_112 is var _t1223 && !Truthy(_t1223) ? _t1223 : (((ToNum(t_1213) - ToNum(GetC(lastThrow_112, "tL", ref _ic[285]))) < 900D) ? V.True : V.False)))) {
double tt_1224 = 0;
double up_1225 = 0;
tt_1224 = (ToNum(t_1213) - ToNum(GetC(lastThrow_112, "tL", ref _ic[286])));
up_1225 = ((tt_1224 < 360D) ? 1D : (1D - ToNum(Call(SM_64, V.Undef, ((V)(((tt_1224 - 360D) / 360D)))))));
Set(E_1214, "armL", Set(E_1214, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1225)))));
Set(E_1214, "lift", ((V)(((tt_1224 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1224 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_64, V.Undef, ((V)((tt_1224 / 380D))))))) : 0D))));
Set(E_1214, "sq", ((V)(((tt_1224 < 380D) ? ((-0.1) * (1D - (tt_1224 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1224 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))));
}
}
if (Truthy((held_102 is var _t1226 && !Truthy(_t1226) ? _t1226 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
V k_1227 = default;
V kk_1228 = default;
V born_1229 = default;
k_1227 = (Truthy((aim_110 is var _t1230 && !Truthy(_t1230) ? _t1230 : GetC(aim_110, "p", ref _ic[289]))) ? GetC(GetC(aim_110, "p", ref _ic[287]), "k", ref _ic[288]) : ((V)(0D)));
kk_1228 = Set(held_102, "kk", Call(lerp_19, V.Undef, (GetC(held_102, "kk", ref _ic[290]) is var _t1231 && Truthy(_t1231) ? _t1231 : ((V)(0D))), k_1227, ((V)(0.35))));
born_1229 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1213) - ToNum(GetC(held_102, "born", ref _ic[291]))) / 260D))), ((V)(0D)), ((V)(1D)));
Set(E_1214, "armL", Call(lerp_19, V.Undef, GetC(E_1214, "armL", ref _ic[292]), ((V)((128D - (34D * ToNum(kk_1228))))), born_1229));
Set(E_1214, "armR", Call(lerp_19, V.Undef, GetC(E_1214, "armR", ref _ic[293]), ((V)((128D - (34D * ToNum(kk_1228))))), born_1229));
OpSet(E_1214, "sq", 0, ((V)((0.12 * ToNum(kk_1228)))));
OpSet(E_1214, "lift", 0, ((V)(((-1.6) * ToNum(kk_1228)))));
OpSet(E_1214, "tilt", 0, ((V)((Truthy((aim_110 is var _t1232 && !Truthy(_t1232) ? _t1232 : GetC(aim_110, "p", ref _ic[296]))) ? ((ToNum(GetC(GetC(aim_110, "p", ref _ic[294]), "a", ref _ic[295])) * 6D) * ToNum(kk_1228)) : 0D))));
}
tc_1215 = (ToNum(t_1213) - ToNum(cheerT_106));
if ((tc_1215 < 700D)) {
double u_1233 = 0;
double s_1234 = 0;
u_1233 = (tc_1215 / 700D);
s_1234 = FdLibm.Sin((u_1233 * System.Math.PI));
OpSet(E_1214, "lift", 0, ((V)((s_1234 * 9D))));
Set(E_1214, "armL", Call(lerp_19, V.Undef, GetC(E_1214, "armL", ref _ic[297]), ((V)((150D + (20D * FdLibm.Sin((tc_1215 / 60D)))))), ((V)(s_1234))));
Set(E_1214, "armR", Call(lerp_19, V.Undef, GetC(E_1214, "armR", ref _ic[298]), ((V)((150D - (20D * FdLibm.Sin((tc_1215 / 60D)))))), ((V)(s_1234))));
Set(E_1214, "smile", ((V)(s_1234)));
}
tm_1216 = (ToNum(t_1213) - ToNum(missT_107));
if (((tm_1216 < 600D) && (tc_1215 > 700D))) {
double s_1235 = 0;
s_1235 = FdLibm.Sin(((tm_1216 / 600D) * System.Math.PI));
OpSet(E_1214, "sq", 0, ((V)((0.05 * s_1235))));
OpSet(E_1214, "armL", 1, ((V)((14D * s_1235))));
OpSet(E_1214, "armR", 1, ((V)((14D * s_1235))));
}
InvokeC(me_98, "pose", ref _ic[299], E_1214);
yw_1217 = (((180D - ((ToNum(Add(PH0_70, GetC(V_53, "a", ref _ic[300]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1213) / 900D)) * 4D)) + (ToNum(GetC(E_1214, "tilt", ref _ic[301])) * 0.6));
if (Truthy(mv_128)) {
V u_1236 = default;
double w_1237 = 0;
u_1236 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1213) - ToNum(GetC(mv_128, "t0", ref _ic[302]))) / MOVE_124))), ((V)(0D)), ((V)(1D)));
w_1237 = FdLibm.Sin((System.Math.PI * ToNum(u_1236)));
yw_1217 = (yw_1217 - ((ToNum(GetC(mv_128, "dir", ref _ic[303])) * 72D) * w_1237));
InvokeC(me_98, "walk", ref _ic[305], ((V)((ToNum(t_1213) - ToNum((GetC(mv_128, "lt", ref _ic[304]) is var _t1238 && Truthy(_t1238) ? _t1238 : t_1213))))), ((V)((0.4 + (0.6 * w_1237)))), ((V)(0D)));
Set(mv_128, "lt", t_1213);
}
InvokeC(me_98, "yaw", ref _ic[306], ((V)(yw_1217)));
return default;
}, 1, "poseMe", false);
pawsAt_136 = FnTup((V _self1239, int _argc1240, V _a1242, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
V I_1246 = default;
V L_1247 = default;
V R_1248 = default;
V sz_1249 = default;
double sx_1250 = 0;
double sy_1251 = 0;
V zc_1252 = default;
Tup p0_1253 = default;
Tup w_1254 = default;
if (_self1239.IsNullish) _self1239 = GlobalV;
I_1246 = GetC(me_98, "I", ref _ic[307]);
L_1247 = ((I_1246 is var _t1255 && !Truthy(_t1255) ? _t1255 : GetC(I_1246, "W", ref _ic[308])) is var _t1256 && !Truthy(_t1256) ? _t1256 : GetC(GetC(I_1246, "W", ref _ic[309]), "pawL", ref _ic[310]));
R_1248 = ((I_1246 is var _t1257 && !Truthy(_t1257) ? _t1257 : GetC(I_1246, "W", ref _ic[311])) is var _t1258 && !Truthy(_t1258) ? _t1258 : GetC(GetC(I_1246, "W", ref _ic[312]), "pawR", ref _ic[313]));
if (((!(Truthy(L_1247)) || !(Truthy(R_1248))) || !(IsFiniteV(Add(Add(Add(GetIdx(L_1247, 0D), GetIdx(L_1247, 1D)), GetIdx(R_1248, 0D)), GetIdx(R_1248, 1D)))))) {
return Tup.Of(V.Null);
}
sz_1249 = GetC(me_98, "size", ref _ic[314]);
sx_1250 = ((ToNum(GetC(me_98, "x", ref _ic[315])) - (ToNum(sz_1249) / 2D)) + ((ToNum(Add(GetIdx(L_1247, 0D), GetIdx(R_1248, 0D))) / 200D) * ToNum(sz_1249)));
sy_1251 = ((ToNum(GetC(me_98, "y", ref _ic[316])) - (ToNum(sz_1249) * 0.93)) + ((ToNum(Add(GetIdx(L_1247, 1D), GetIdx(R_1248, 1D))) / 200D) * ToNum(sz_1249)));
zc_1252 = CallT(toC_54, V.Undef, GetIdx(HOLD_67, 0D), GetIdx(HOLD_67, 2D)).Get(1);
p0_1253 = CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), zc_1252);
w_1254 = CallT(fromC_55, V.Undef, ((V)(((sx_1250 - ToNum(p0_1253.Get(0))) / ToNum(p0_1253.Get(2))))), zc_1252);
return new Tup(w_1254.Get(0), ((V)((((ToNum(p0_1253.Get(1)) - sy_1251) / ToNum(p0_1253.Get(2))) + (BR_43 * 0.3)))), w_1254.Get(1));
return default;
}, 0, "pawsAt", false);
{ V _t1259 = ctx_36;
if (_t1259.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1259));
{ V _t1260 = Get(_t1259, "bg");
bg_37 = _t1260; }
{ V _t1261 = Get(_t1259, "fg");
fg_38 = _t1261; }
{ V _t1262 = Get(_t1259, "W");
W_39 = _t1262; }
{ V _t1263 = Get(_t1259, "H");
H_40 = _t1263; } }
P0_41 = InvokeC(YG_16, "cam", ref _ic[317], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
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
V_53 = NewObj(4).Put("a", ((V)(0D))).Put("d", ((V)(D0_52))).Put("c", ((V)(1D))).Put("s", ((V)(0D))).V;
toC_54 = FnTup((V _arrowThis1272, int _argc1264, V x_1270, V z_1271, V _a1268, V _a1269, V[] _rest1265) => {
double dz_1273 = 0;
dz_1273 = (ToNum(z_1271) - RZ_47);
return new Tup(((V)(((ToNum(x_1270) * ToNum(GetC(V_53, "c", ref _ic[318]))) + (dz_1273 * ToNum(GetC(V_53, "s", ref _ic[319])))))), ((V)((((ToNum(Add(((V)(RZ_47)), GetC(V_53, "d", ref _ic[320]))) - D0_52) - (ToNum(x_1270) * ToNum(GetC(V_53, "s", ref _ic[321])))) + (dz_1273 * ToNum(GetC(V_53, "c", ref _ic[322])))))));
return default;
}, 2, "", true);
fromC_55 = FnTup((V _arrowThis1282, int _argc1274, V x_1280, V z_1281, V _a1278, V _a1279, V[] _rest1275) => {
double zr_1283 = 0;
zr_1283 = (((ToNum(z_1281) - RZ_47) - ToNum(GetC(V_53, "d", ref _ic[323]))) + D0_52);
return new Tup(((V)(((ToNum(x_1280) * ToNum(GetC(V_53, "c", ref _ic[324]))) - (zr_1283 * ToNum(GetC(V_53, "s", ref _ic[325])))))), ((V)(((RZ_47 + (ToNum(x_1280) * ToNum(GetC(V_53, "s", ref _ic[326])))) + (zr_1283 * ToNum(GetC(V_53, "c", ref _ic[327])))))));
return default;
}, 2, "", true);
P_56 = Fn((V _arrowThis1293, int _argc1284, V x_1290, V y_1291, V z_1292, V _a1289, V[] _rest1285) => {
Tup c_1294 = default;
c_1294 = CallT(toC_54, V.Undef, x_1290, z_1292);
return Call(P0_41, V.Undef, c_1294.Get(0), y_1291, c_1294.Get(1));
return default;
}, 3, "", true);
FZ_57 = 0.95;
PX_58 = 0D;
TH_59 = ((62D * System.Math.PI) / 180D);
THROW_60 = 120D;
PULL_61 = 95D;
DT_62 = (1D / 240D);
LIFE_63 = 3.2;
SM_64 = GetC(YG_16, "SM", ref _ic[328]);
eo_65 = Fn((V _arrowThis1301, int _argc1295, V u_1222, V _a1298, V _a1299, V _a1300, V[] _rest1296) => {
return ((V)((1D - ((1D - ToNum(u_1222)) * (1D - ToNum(u_1222))))));
}, 1, "", true);
ei_66 = Fn((V _arrowThis1309, int _argc1302, V u_1308, V _a1305, V _a1306, V _a1307, V[] _rest1303) => {
return ((V)((ToNum(u_1308) * ToNum(u_1308))));
}, 1, "", true);
HOLD_67 = V.Undef;
REL_68 = V.Undef;
L0_69 = V.Undef;
PH0_70 = V.Undef;
vMid_71 = V.Undef;
Call(setView_72, V.Undef, ((V)(0D)), ((V)(D0_52)));
vOf_73 = Fn((V _arrowThis1317, int _argc1310, V k_1316, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
return ((V)((ToNum(vMid_71) * (0.94 + (0.12 * ToNum(k_1316))))));
}, 1, "", true);
AMP_74 = 0.75;
W1_75 = 0.9;
W2_76 = 1.35;
M_77 = NewObj(2).Put("t1", ((V)(double.PositiveInfinity))).Put("t2", ((V)(double.PositiveInfinity))).V;
hxAt_78 = Fn((V _arrowThis1325, int _argc1318, V t_1324, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
double a_1326 = 0;
double ph_1327 = 0;
if (Truthy((GetC(api_137, "_still", ref _ic[329]) is var _t1328 && Truthy(_t1328) ? _t1328 : (Le(t_1324, GetC(M_77, "t1", ref _ic[330])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1326 = (AMP_74 * Min(1D, ((ToNum(t_1324) - ToNum(GetC(M_77, "t1", ref _ic[331]))) / 1500D)));
ph_1327 = (Le(t_1324, GetC(M_77, "t2", ref _ic[336])) ? (((ToNum(t_1324) - ToNum(GetC(M_77, "t1", ref _ic[332]))) / 1000D) * W1_75) : ((((ToNum(GetC(M_77, "t2", ref _ic[333])) - ToNum(GetC(M_77, "t1", ref _ic[334]))) / 1000D) * W1_75) + (((ToNum(t_1324) - ToNum(GetC(M_77, "t2", ref _ic[335]))) / 1000D) * W2_76)));
return ((V)((FdLibm.Sin(ph_1327) * a_1326)));
return default;
}, 1, "", true);
courtN_79 = 0D;
court_80 = Call(S_17, V.Undef, ((V)("svg")), NewObj(4).Put("viewBox", ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End()))).Put("class", ((V)("yg-layer"))).Put("preserveAspectRatio", ((V)("none"))).Put("style", ((V)("overflow:visible"))).V);
InvokeC(GetC(bg_37, "parentNode", ref _ic[337]), "insertBefore", ref _ic[338], court_80, bg_37);
Call(drawCourt_81, V.Undef, court_80);
shG_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_37);
hoopG_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_37);
backG_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
slotB_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
frontG_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
pathG_87 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_37);
slotH_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_37);
bandG_89 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_38);
{
V d_1329 = default;
d_1329 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_37);
Set(d_1329, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))));
}
hx_90 = ((V)(0D));
netSw_91 = 0D;
netAt_92 = ((V)((-9D)));
lastHx_93 = V.Null;
posAt_97 = FnTup((V _arrowThis1338, int _argc1330, V S1_1336, V t_1337, V _a1334, V _a1335, V[] _rest1331) => {
V f_1339 = default;
double i_1340 = 0;
double u_1341 = 0;
V A_1342 = default;
V B_1343 = default;
f_1339 = Call(cl_18, V.Undef, ((V)((ToNum(t_1337) / DT_62))), ((V)(0D)), ((V)((ToNum(GetC(GetC(S1_1336, "pos", ref _ic[339]), "length", ref _ic[340])) - 1.001))));
i_1340 = System.Math.Floor(ToNum(f_1339));
u_1341 = (ToNum(f_1339) - i_1340);
A_1342 = GetIdx(GetC(S1_1336, "pos", ref _ic[341]), i_1340);
B_1343 = GetIdx(GetC(S1_1336, "pos", ref _ic[342]), (i_1340 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetIdx(A_1342, 0D), GetIdx(B_1343, 0D), ((V)(u_1341))), Call(lerp_19, V.Undef, GetIdx(A_1342, 1D), GetIdx(B_1343, 1D), ((V)(u_1341))), Call(lerp_19, V.Undef, GetIdx(A_1342, 2D), GetIdx(B_1343, 2D), ((V)(u_1341))));
return default;
}, 2, "", true);
me_98 = InvokeC(ctx_36, "creature", ref _ic[344], GetC(ctx_36, "playerKey", ref _ic[343]), NewObj(1).Put("yaw", ((V)(180D))).V);
f0_99 = CallT(P_56, V.Undef, ((V)(PX_58)), ((V)(0D)), ((V)((0.25 + FZ_57))));
InvokeC(me_98, "set", ref _ic[345], f0_99.Get(0), f0_99.Get(1), ((V)((1.12 * ToNum(f0_99.Get(2))))));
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
SPOTS_123 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_52))), Arr(((V)(32D)), ((V)(D0_52))), Arr(((V)(52D)), ((V)((D0_52 - 0.1)))), Arr(((V)(0D)), ((V)((D0_52 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_52 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_52)))), "map", ref _ic[346], FnTup((V _arrowThis1355, int _argc1344, V _a1346, V _a1347, V _a1348, V _a1349, V[] _rest1345) => {
V a_1352 = default;
V d_1354 = default;
{ V _t1350 = ListOf(_a1346);
{ V _t1351 = GetIdx(_t1350, 0D);
a_1352 = _t1351; }
{ V _t1353 = GetIdx(_t1350, 1D);
d_1354 = _t1353; }
}
return new Tup(((V)(((ToNum(a_1352) * System.Math.PI) / 180D))), d_1354);
}, 1, "", true));
MOVE_124 = 1100D;
spot_125 = 0D;
atSpot_126 = 0D;
wantMove_127 = (false ? V.True : V.False);
mv_128 = V.Null;
offA_129 = Fn((V _arrowThis1362, int _argc1356, V a_1154, V _a1359, V _a1360, V _a1361, V[] _rest1357) => {
return ((V)(((FdLibm.Tan(ToNum(a_1154)) * 2.4) * 112D)));
}, 1, "", true);
scD_130 = Fn((V _arrowThis1370, int _argc1363, V d_1369, V _a1366, V _a1367, V _a1368, V[] _rest1364) => {
return ((V)((1D / (ToNum(Add(((V)((2.4 + GZ_50))), d_1369)) - D0_52))));
}, 1, "", true);
api_137 = NewObj(20).Put("start", Fn((V _self1371, int _argc1372, V _a1374, V _a1375, V _a1376, V _a1377, V[] _rest1373) => {
if (_self1371.IsNullish) _self1371 = GlobalV;
Call(goSpot_134, V.Undef, ((V)(0D)));
if (!(Truthy(held_102))) {
held_102 = Call(mkBall_114, V.Undef);
}
InvokeC(balls_101, "forEach", ref _ic[351], Fn((V _arrowThis1385, int _argc1378, V b_1384, V _a1381, V _a1382, V _a1383, V[] _rest1379) => {
InvokeC(GetC(b_1384, "g", ref _ic[347]), "remove", ref _ic[348]);
InvokeC(GetC(b_1384, "sh", ref _ic[349]), "remove", ref _ic[350]);
return default;
}, 1, "", true));
balls_101 = Arr();
streak_104 = 0D;
fire_105 = 0D;
made_108 = 0D;
Set(M_77, "t1", Set(M_77, "t2", ((V)(double.PositiveInfinity))));
hx_90 = ((V)(0D));
lastHx_93 = V.Null;
aim_110 = V.Null;
thr_111 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1386, int _argc1387, V p_1393, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
if (_self1386.IsNullish) _self1386 = GlobalV;
if (Truthy(mv_128)) {
return default;
}
aim_110 = NewObj(6).Put("x0", GetC(p_1393, "x", ref _ic[352])).Put("y0", GetC(p_1393, "y", ref _ic[353])).Put("x", GetC(p_1393, "x", ref _ic[354])).Put("y", GetC(p_1393, "y", ref _ic[355])).Put("p", V.Null).Put("S", V.Null).V;
return default;
}, 1, "down", false)).Put("move", Fn((V _self1394, int _argc1395, V p_1401, V _a1398, V _a1399, V _a1400, V[] _rest1396) => {
if (_self1394.IsNullish) _self1394 = GlobalV;
if (!(Truthy(aim_110))) {
return default;
}
Set(aim_110, "x", GetC(p_1401, "x", ref _ic[356]));
Set(aim_110, "y", GetC(p_1401, "y", ref _ic[357]));
return default;
}, 1, "move", false)).Put("up", Fn((V _self1402, int _argc1403, V p_1409, V _a1406, V _a1407, V _a1408, V[] _rest1404) => {
V pp_1410 = default;
V S0_1411 = default;
if (_self1402.IsNullish) _self1402 = GlobalV;
if (!(Truthy(aim_110))) {
return default;
}
if (Truthy(p_1409)) {
Set(aim_110, "x", GetC(p_1409, "x", ref _ic[358]));
Set(aim_110, "y", GetC(p_1409, "y", ref _ic[359]));
}
if (Truthy(((!(Truthy(held_102)) ? V.True : V.False) is var _t1412 && Truthy(_t1412) ? _t1412 : thr_111))) {
aim_110 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
return default;
}
pp_1410 = Call(pullOf_116, V.Undef, NewObj(2).Put("x", ((V)((ToNum(GetC(aim_110, "x", ref _ic[360])) - ToNum(GetC(aim_110, "x0", ref _ic[361])))))).Put("y", ((V)((ToNum(GetC(aim_110, "y", ref _ic[362])) - ToNum(GetC(aim_110, "y0", ref _ic[363])))))).V);
S0_1411 = GetC(aim_110, "S", ref _ic[364]);
if (!(Truthy(pp_1410))) {
aim_110 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
return default;
}
Call(release_118, V.Undef, GetC(pp_1410, "k", ref _ic[365]), GetC(pp_1410, "a", ref _ic[366]), S0_1411);
return default;
}, 1, "up", false)).Put("key", Fn((V _self1413, int _argc1414, V k_1420, V dn_1421, V _a1418, V _a1419, V[] _rest1415) => {
if (_self1413.IsNullish) _self1413 = GlobalV;
if (Truthy((dn_1421 is var _t1422 && !Truthy(_t1422) ? _t1422 : ((SEqS(k_1420, " ") || SEqS(k_1420, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy((held_102 is var _t1423 && !Truthy(_t1423) ? _t1423 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
Call(release_118, V.Undef, ((V)(0.5)), ((V)(0D)));
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis1432, int _argc1424, V k_1430, V a_1431, V _a1428, V _a1429, V[] _rest1425) => {
aim_110 = NewObj(6).Put("x0", ((V)((ToNum(W_39) / 2D)))).Put("y0", ((V)((ToNum(H_40) * 0.45)))).Put("x", ((V)(((ToNum(W_39) / 2D) - (ToNum(a_1431) * 60D))))).Put("y", ((V)((((ToNum(H_40) * 0.45) + 16D) + (ToNum(k_1430) * PULL_61))))).Put("p", NewObj(2).Put("k", k_1430).Put("a", a_1431).V).Put("S", V.Null).V;
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis1441, int _argc1433, V k_1439, V a_1440, V _a1437, V _a1438, V[] _rest1434) => {
if (Truthy((held_102 is var _t1442 && !Truthy(_t1442) ? _t1442 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
Call(release_118, V.Undef, k_1439, (a_1440.IsNullish ? ((V)(0D)) : a_1440));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis1452, int _argc1443, V k_1449, V a_1450, V tL_1451, V _a1448, V[] _rest1444) => {
V S1_1453 = default;
S1_1453 = Call(sim_96, V.Undef, k_1449, a_1450, (tL_1451.IsNullish ? tNow_109 : tL_1451));
return NewObj(2).Put("scored", GetC(S1_1453, "scored", ref _ic[367])).Put("swish", GetC(S1_1453, "swish", ref _ic[368])).V;
return default;
}, 3, "_sim", true)).Put("_balls", Fn((V _arrowThis1460, int _argc1454, V _a1456, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
return InvokeC(balls_101, "map", ref _ic[372], FnTup((V _arrowThis1468, int _argc1461, V b_1467, V _a1464, V _a1465, V _a1466, V[] _rest1462) => {
return new Tup(GetC(GetC(b_1467, "S", ref _ic[369]), "scored", ref _ic[370]), GetC(b_1467, "fired", ref _ic[371]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_77).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1475, int _argc1469, V _a1471, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
return (((!(!(Truthy(held_102))) && !(Truthy(thr_111))) && !(Truthy(aim_110))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1476, int _argc1477, V _a1479, V _a1480, V _a1481, V _a1482, V[] _rest1478) => {
if (_self1476.IsNullish) _self1476 = GlobalV;
aim_110 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
InvokeC(ctx_36, "finish", ref _ic[373], NewObj(1).Put("sub", ((V)(JsStrBuf.Begin().N(made_108).S(" basket").S(((made_108 == 1D) ? "" : "s")).End()))).V);
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1483, int _argc1484, V st_1490, V _a1487, V _a1488, V _a1489, V[] _rest1485) => {
if (_self1483.IsNullish) _self1483 = GlobalV;
if (GeN(st_1490, 2D)) {
cheerT_106 = tNow_109;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1491, int _argc1492, V _a1494, V _a1495, V _a1496, V _a1497, V[] _rest1493) => {
if (_self1491.IsNullish) _self1491 = GlobalV;
InvokeC(court_80, "remove", ref _ic[374]);
if (Truthy(mv_128)) {
InvokeC(GetC(mv_128, "old", ref _ic[375]), "remove", ref _ic[376]);
}
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1504, int _argc1498, V _a1500, V _a1501, V _a1502, V _a1503, V[] _rest1499) => {
return NewObj(5).Put("spot", ((V)(spot_125))).Put("atSpot", ((V)(atSpot_126))).Put("a", GetC(V_53, "a", ref _ic[377])).Put("d", GetC(V_53, "d", ref _ic[378])).Put("moving", (!(!(Truthy(mv_128))) ? V.True : V.False)).V;
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1512, int _argc1505, V i_1511, V _a1508, V _a1509, V _a1510, V[] _rest1506) => {
return Call(goSpot_134, V.Undef, i_1511);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1519, int _argc1513, V _a1515, V _a1516, V _a1517, V _a1518, V[] _rest1514) => {
if (!(Truthy(mv_128))) {
Call(startMove_132, V.Undef, tNow_109);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1526, int _argc1520, V _a1522, V _a1523, V _a1524, V _a1525, V[] _rest1521) => {
return tNow_109;
}, 0, "_now", true)).Put("update", Fn((V _self1527, int _argc1528, V dt_1534, V t_1535, V _a1532, V _a1533, V[] _rest1529) => {
if (_self1527.IsNullish) _self1527 = GlobalV;
tNow_109 = t_1535;
hx_90 = Call(hxAt_78, V.Undef, t_1535);
Call(schedule_122, V.Undef);
if (Truthy((((((wantMove_127 is var _t1536 && !Truthy(_t1536) ? _t1536 : (!(Truthy(mv_128)) ? V.True : V.False)) is var _t1537 && !Truthy(_t1537) ? _t1537 : (!(Truthy(thr_111)) ? V.True : V.False)) is var _t1538 && !Truthy(_t1538) ? _t1538 : (!(Truthy(aim_110)) ? V.True : V.False)) is var _t1539 && !Truthy(_t1539) ? _t1539 : GetC(ctx_36, "playing", ref _ic[379])) is var _t1548 && !Truthy(_t1548) ? _t1548 : InvokeC(balls_101, "every", ref _ic[386], Fn((V _arrowThis1547, int _argc1540, V b_1546, V _a1543, V _a1544, V _a1545, V[] _rest1541) => {
return (Truthy(GetC(GetC(b_1546, "S", ref _ic[384]), "scored", ref _ic[385])) ? (Gt(((V)(((ToNum(t_1535) - ToNum(GetC(b_1546, "tl", ref _ic[380]))) / 1000D))), Add(GetC(GetC(b_1546, "S", ref _ic[381]), "tScore", ref _ic[382]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1546, "missed", ref _ic[383]));
}, 1, "", true))))) {
Call(startMove_132, V.Undef, t_1535);
}
Call(stepMove_133, V.Undef, t_1535);
if (Truthy(((((!(Truthy(held_102)) && !(Truthy(thr_111))) && Gt(t_1535, nextAt_103)) ? V.True : V.False) is var _t1549 && !Truthy(_t1549) ? _t1549 : GetC(ctx_36, "playing", ref _ic[387])))) {
held_102 = Call(mkBall_114, V.Undef);
Set(held_102, "pop", ((V)(0D)));
}
if (Truthy((held_102 is var _t1550 && !Truthy(_t1550) ? _t1550 : (!GetC(held_102, "pop", ref _ic[388]).IsNullish ? V.True : V.False)))) {
Set(held_102, "pop", ((V)(Min(1D, ((ToNum(t_1535) - ToNum(GetC(held_102, "born", ref _ic[389]))) / 220D)))));
if (GeN(GetC(held_102, "pop", ref _ic[390]), 1D)) {
Set(held_102, "pop", V.Null);
}
}
if (Truthy((((aim_110 is var _t1551 && !Truthy(_t1551) ? _t1551 : held_102) is var _t1552 && !Truthy(_t1552) ? _t1552 : (!(Truthy(thr_111)) ? V.True : V.False)) is var _t1553 && !Truthy(_t1553) ? _t1553 : (!(Truthy(mv_128)) ? V.True : V.False)))) {
V pp_1554 = default;
pp_1554 = Call(pullOf_116, V.Undef, NewObj(2).Put("x", ((V)((ToNum(GetC(aim_110, "x", ref _ic[391])) - ToNum(GetC(aim_110, "x0", ref _ic[392])))))).Put("y", ((V)((ToNum(GetC(aim_110, "y", ref _ic[393])) - ToNum(GetC(aim_110, "y0", ref _ic[394])))))).V);
Set(aim_110, "p", pp_1554);
if (Truthy(pp_1554)) {
Set(aim_110, "S", Call(sim_96, V.Undef, GetC(pp_1554, "k", ref _ic[395]), GetC(pp_1554, "a", ref _ic[396]), Add(t_1535, ((V)(THROW_60)))));
Call(drawPath_117, V.Undef, GetC(aim_110, "S", ref _ic[397]));
} else {
Set(aim_110, "S", V.Null);
Set(pathG_87, "innerHTML", ((V)("")));
Set(bandG_89, "innerHTML", ((V)("")));
Call(S_17, V.Undef, ((V)("circle")), NewObj(7).Put("cx", Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic[398]))).Put("cy", Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic[399]))).Put("r", ((V)(6D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.6))).V, bandG_89);
}
}
if (Truthy((thr_111 is var _t1555 && !Truthy(_t1555) ? _t1555 : (Ge(t_1535, GetC(thr_111, "tL", ref _ic[400])) ? V.True : V.False)))) {
Call(launch_119, V.Undef);
}
if (Truthy(held_102)) {
if (Truthy(thr_111)) {
V u_1556 = default;
double e_1557 = 0;
u_1556 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1535) - ToNum(GetC(thr_111, "t0", ref _ic[401]))) / Max(1D, (ToNum(GetC(thr_111, "tL", ref _ic[402])) - ToNum(GetC(thr_111, "t0", ref _ic[403]))))))), ((V)(0D)), ((V)(1D)));
e_1557 = H1558(ToNum(u_1556));
Set(held_102, "x", Call(lerp_19, V.Undef, GetIdx(GetC(thr_111, "from", ref _ic[404]), 0D), GetIdx(REL_68, 0D), ((V)(e_1557))));
Set(held_102, "y", Call(lerp_19, V.Undef, GetIdx(GetC(thr_111, "from", ref _ic[405]), 1D), GetIdx(REL_68, 1D), ((V)(e_1557))));
Set(held_102, "z", Call(lerp_19, V.Undef, GetIdx(GetC(thr_111, "from", ref _ic[406]), 2D), GetIdx(REL_68, 2D), ((V)(e_1557))));
} else {
V kk_1559 = default;
V pw_1560 = default;
kk_1559 = (GetC(held_102, "kk", ref _ic[407]) is var _t1561 && Truthy(_t1561) ? _t1561 : ((V)(0D)));
pw_1560 = Call(pawsAt_136, V.Undef);
if (Truthy(pw_1560)) {
Set(held_102, "x", GetIdx(pw_1560, 0D));
Set(held_102, "y", GetIdx(pw_1560, 1D));
Set(held_102, "z", GetIdx(pw_1560, 2D));
} else {
Set(held_102, "x", GetIdx(HOLD_67, 0D));
Set(held_102, "y", ((V)(((ToNum(GetIdx(HOLD_67, 1D)) - (0.22 * ToNum(kk_1559))) + ((FdLibm.Sin((ToNum(t_1535) / 400D)) * 0.012) * (1D - ToNum(kk_1559)))))));
Set(held_102, "z", ((V)((ToNum(GetIdx(HOLD_67, 2D)) - (0.05 * ToNum(kk_1559))))));
}
Set(held_102, "fire", ((V)(((fire_105 > 0D) ? 1D : 0D))));
}
}
{
foreach (V _k1562 in new JsIter(balls_101)) {
V b_1563 = default;
b_1563 = _k1562;
double tt_1564 = 0;
Tup p_1565 = default;
V behind_1566 = default;
V lay_1567 = default;
tt_1564 = ((ToNum(t_1535) - ToNum(GetC(b_1563, "tl", ref _ic[408]))) / 1000D);
p_1565 = CallT(posAt_97, V.Undef, GetC(b_1563, "S", ref _ic[409]), ((V)(tt_1564)));
Set(b_1563, "x", p_1565.Get(0));
Set(b_1563, "y", p_1565.Get(1));
Set(b_1563, "z", p_1565.Get(2));
Set(b_1563, "spin", ((V)((tt_1564 * 9D))));
while ((Lt(GetC(b_1563, "fired", ref _ic[410]), GetC(GetC(GetC(b_1563, "S", ref _ic[411]), "ev", ref _ic[412]), "length", ref _ic[413])) && LeN(GetIdx(GetK(GetC(GetC(b_1563, "S", ref _ic[414]), "ev", ref _ic[415]), GetC(b_1563, "fired", ref _ic[416])), 0D), tt_1564))) {
V e_1568 = default;
e_1568 = GetIdx(GetIdx(GetC(GetC(b_1563, "S", ref _ic[417]), "ev", ref _ic[418]), IncM(b_1563, "fired", 1D, false)), 1D);
if (SEqS(e_1568, "rim")) {
if (((ToNum(t_1535) - ToNum(clangAt_113)) > 120D)) {
InvokeC(SFX_21, "clang", ref _ic[419]);
clangAt_113 = t_1535;
}
} else {
if ((SEqS(e_1568, "board") || SEqS(e_1568, "ground"))) {
InvokeC(SFX_21, "thud", ref _ic[420]);
} else {
if (SEqS(e_1568, "basket")) {
Call(basket_120, V.Undef, b_1563);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1563, "S", ref _ic[421]), "scored", ref _ic[422]))) && !(Truthy(GetC(b_1563, "missed", ref _ic[423])))) && ((tt_1564 >= 2.2) || (GeN(GetC(GetC(b_1563, "S", ref _ic[424]), "tGround", ref _ic[425]), 0D) && Ge(((V)(tt_1564)), GetC(GetC(b_1563, "S", ref _ic[426]), "tGround", ref _ic[427])))))) {
Set(b_1563, "missed", ((V)(1D)));
Call(missed_121, V.Undef);
}
behind_1566 = ((GtN(CallT(toC_54, V.Undef, GetC(b_1563, "x", ref _ic[428]), GetC(b_1563, "z", ref _ic[429])).Get(1), (ToNum(CallT(toC_54, V.Undef, ((V)(0D)), ((V)(RZ_47))).Get(1)) - 0.3)) && LtN(GetC(b_1563, "y", ref _ic[430]), (RY_46 + 0.9))) ? V.True : V.False);
lay_1567 = (Truthy(behind_1566) ? slotB_85 : slotH_88);
if (!SEq(GetC(GetC(b_1563, "g", ref _ic[431]), "parentNode", ref _ic[432]), lay_1567)) {
InvokeC(lay_1567, "appendChild", ref _ic[434], GetC(b_1563, "g", ref _ic[433]));
}
if (Truthy(((GetC(b_1563, "fire", ref _ic[435]) is var _t1569 && !Truthy(_t1569) ? _t1569 : (LtN(InvokeC(G("Math"), "random", ref _ic[436]), 0.5) ? V.True : V.False)) is var _t1570 && !Truthy(_t1570) ? _t1570 : ((tt_1564 < 1.2) ? V.True : V.False)))) {
Tup s_1571 = default;
s_1571 = CallT(P_56, V.Undef, GetC(b_1563, "x", ref _ic[437]), GetC(b_1563, "y", ref _ic[438]), GetC(b_1563, "z", ref _ic[439]));
Invoke(ctx_36, "burst", s_1571.Get(0), s_1571.Get(1), ((V)("spark")), ((V)(1D)), NewObj(4).Put("v", ((V)(30D))).Put("life", ((V)(0.4))).Put("g", ((V)((-40D)))).Put("col", ((V)("#ffb03a"))).V);
}
}
}
balls_101 = InvokeC(balls_101, "filter", ref _ic[445], Fn((V _arrowThis1579, int _argc1572, V b_1578, V _a1575, V _a1576, V _a1577, V[] _rest1573) => {
if ((((ToNum(t_1535) - ToNum(GetC(b_1578, "tl", ref _ic[440]))) / 1000D) > LIFE_63)) {
InvokeC(GetC(b_1578, "g", ref _ic[441]), "remove", ref _ic[442]);
InvokeC(GetC(b_1578, "sh", ref _ic[443]), "remove", ref _ic[444]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(poseMe_135, V.Undef, t_1535);
Call(drawHoop_94, V.Undef, t_1535);
{
foreach (V _k1580 in new JsIter(new ArrBuilder().Add(held_102).Spread(balls_101).V)) {
V b_1581 = default;
b_1581 = _k1580;
if (Truthy(b_1581)) {
Call(drawBall_115, V.Undef, b_1581, t_1535);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_94, V.Undef, ((V)(0D)));
held_102 = Call(mkBall_114, V.Undef);
return api_137;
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
