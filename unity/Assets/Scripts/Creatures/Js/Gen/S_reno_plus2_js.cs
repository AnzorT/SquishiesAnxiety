// reno-plus2.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus2_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("(-?[\\d.]+) (-?[\\d.]+)", "g");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("fill=\"#", "g");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("pit sofa|curved|conversation", "");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile("horseshoe|u-shaped|booth", "");
        static readonly System.Text.RegularExpressions.Regex RX4 = JsRegExp.Compile("l-shaped|sectional|banquette", "");
        static readonly System.Text.RegularExpressions.Regex RX5 = JsRegExp.Compile("two-seater|loveseat|2-seat|pair|bench", "");
        static readonly System.Text.RegularExpressions.Regex RX6 = JsRegExp.Compile("levitat|floating|anti-grav|zero-g|hover", "");
        static readonly System.Text.RegularExpressions.Regex RX7 = JsRegExp.Compile("wingback|throne", "");
        static readonly System.Text.RegularExpressions.Regex RX8 = JsRegExp.Compile("tufted|chesterfield|wingback", "");
        static readonly System.Text.RegularExpressions.Regex RX9 = JsRegExp.Compile("^#(e|f|d)", "i");
        static readonly System.Text.RegularExpressions.Regex RX10 = JsRegExp.Compile("^#(e|f)", "i");
        static readonly System.Text.RegularExpressions.Regex RX11 = JsRegExp.Compile("mascot|dancer|idol|stage", "");
        static readonly System.Text.RegularExpressions.Regex RX12 = JsRegExp.Compile("<\\/svg>\\s*$", "");
        static readonly System.Text.RegularExpressions.Regex RX13 = JsRegExp.Compile("^(rug2|rug|mat)$", "");
        // nn (reno-plus2.js:37), called directly
        static double H183(double a_143) { return Max(3D, Round((a_143 / 0.1))); }
        static readonly IC[] _ic = new IC[539];
        public static void Run()
        {
Call(Named(boot_512 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cush_13 = default;
V cyl_14 = default;
V ball_15 = default;
V slab_16 = default;
V slabX_17 = default;
V arcW_18 = default;
V disc_19 = default;
V pillowZ_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V N_24 = default;
V em_25 = default;
V NE_26 = default;
V GOLD_27 = default;
V CH_28 = default;
V WH_29 = default;
V GL_30 = default;
double PI_31 = 0;
V IRON_32 = default;
V metal_33 = default;
V mt_34 = default;
V wd_35 = default;
V cer_36 = default;
V fb_37 = default;
V pt_38 = default;
V rep_39 = default;
V an_40 = default;
V at_41 = default;
V P2_42 = default;
V n4_43 = default;
V mtx_44 = default;
V plane_45 = default;
V planeH_46 = default;
V bob_47 = default;
V GLOW_48 = default;
V hash_49 = default;
V rng_50 = default;
V steam_51 = default;
V spark_52 = default;
V NEV_53 = default;
V seatC_54 = default;
V backC_55 = default;
V throwP_56 = default;
V pitSofa_57 = default;
V POP_58 = default;
V kern_59 = default;
V heap_60 = default;
V plateF_61 = default;
V SPR_62 = default;
V sprinkles_63 = default;
V apple_64 = default;
V orange_65 = default;
V straw_66 = default;
V donut_67 = default;
V cupcake_68 = default;
V cookie_69 = default;
V arcPoly_70 = default;
V bucket_71 = default;
V holoFig_72 = default;
V ringH_73 = default;
V holo0_74 = default;
V VEL_75 = default;
V VELD_76 = default;
V IVORY_77 = default;
V MARB_78 = default;
V veins_79 = default;
V goldPost_80 = default;
V tuftGrid_81 = default;
V LED_DEFS_82 = default;
V ledFloor_83 = default;
V ledWall_84 = default;
V draw0_85 = default;
V SET2_86 = default;
V ROYAL_87 = default;
V ADD2_88 = default;
V BUMP_89 = default;
V edit1_90 = default;
V FOOD2_91 = default;
if (_self1.IsNullish) _self1 = GlobalV;
pitSofa_57 = Fn((V _self92, int _argc93, V S_99, V n_100, V fl_101, V met_102, V[] _rest94) => {
double DK_106 = 0;
double R0_107 = 0;
double Rz_108 = 0;
double a0_109 = 0;
double a1_110 = 0;
double zc_111 = 0;
double aw_112 = 0;
double b0_113 = 0;
double b1_114 = 0;
V segs_115 = default;
V mid_116 = default;
double rs_117 = 0;
V nn_118 = default;
V L1_119 = default;
V L2_120 = default;
V by_103 = default;
V anim_104 = default;
V pad_105 = default;
if (_self92.IsNullish) _self92 = GlobalV;
by_103 = (_argc93 > 4 ? _rest94[0] : V.Undef);
anim_104 = (_argc93 > 5 ? _rest94[1] : V.Undef);
pad_105 = (_argc93 > 6 ? _rest94[2] : V.Undef);
DK_106 = 12D;
R0_107 = (34D + (ToNum(n_100) * 16D));
Rz_108 = (R0_107 * 0.75);
a0_109 = (PI_31 * 1.02);
a1_110 = (PI_31 * 1.98);
zc_111 = (R0_107 * 0.35);
aw_112 = 0.07;
b0_113 = (a0_109 + aw_112);
b1_114 = (a1_110 - aw_112);
segs_115 = Call(rep_39, V.Undef, n_100, FnTup((V _arrowThis128, int _argc121, V i_127, V _a124, V _a125, V _a126, V[] _rest122) => {
return new Tup(((V)((b0_113 + (((b1_114 - b0_113) * ToNum(i_127)) / ToNum(n_100))))), ((V)((b0_113 + (((b1_114 - b0_113) * ToNum(Add(i_127, ((V)(1D))))) / ToNum(n_100))))));
}, 1, "", true));
mid_116 = Fn((V _arrowThis136, int _argc129, V s_135, V _a132, V _a133, V _a134, V[] _rest130) => {
return ((V)((ToNum(Add(GetIdx(s_135, 0D), GetIdx(s_135, 1D))) / 2D)));
}, 1, "", true);
rs_117 = (((R0_107 - 13D) - 11D) - 18D);
nn_118 = Fn((V _arrowThis144, int _argc137, V a_143, V _a140, V _a141, V _a142, V[] _rest138) => {
return ((V)(Max(3D, Round((ToNum(a_143) / 0.1)))));
}, 1, "", true);
L1_119 = Fn((V _arrowThis152, int _argc145, V P_151, V _a148, V _a149, V _a150, V[] _rest146) => {
V o_153 = default;
o_153 = Arr();
if (!(Truthy(fl_101))) {
Call(rep_39, V.Undef, Add(n_100, ((V)(1D))), Fn((V _arrowThis161, int _argc154, V i_160, V _a157, V _a158, V _a159, V[] _rest155) => {
double a_162 = 0;
a_162 = (a0_109 + (((a1_110 - a0_109) * ToNum(i_160)) / ToNum(n_100)));
InvokeC(o_153, "push", ref _ic[0], Call(cyl_14, V.Undef, ((V)((FdLibm.Cos(a_162) * (R0_107 - 22D)))), ((V)(0D)), ((V)((zc_111 + (FdLibm.Sin(a_162) * (Rz_108 - 22D))))), ((V)(2.6)), ((V)((ToNum(by_103) - 3D))), met_102, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
return default;
}, 1, "", true));
}
InvokeC(o_153, "push", ref _ic[2], Call(arcW_18, V.Undef, ((V)(0D)), ((V)((ToNum(by_103) - 3D))), ((V)(zc_111)), ((V)((R0_107 - 2D))), ((V)((Rz_108 - 2D))), ((V)(56D)), ((V)(3D)), ((V)(a0_109)), ((V)(a1_110)), met_102, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(arcW_18, V.Undef, ((V)(0D)), by_103, ((V)(zc_111)), ((V)(R0_107)), ((V)(Rz_108)), ((V)(13D)), ((V)((DK_106 + 48D))), ((V)(b0_113)), ((V)(b1_114)), GetC(P_151, "a", ref _ic[1]), Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
return o_153;
return default;
}, 1, "", true);
L2_120 = Fn((V _arrowThis170, int _argc163, V P_169, V _a166, V _a167, V _a168, V[] _rest164) => {
return InvokeC(segs_115, "map", ref _ic[4], Fn((V _arrowThis182, int _argc171, V _a173, V _a174, V _a175, V _a176, V[] _rest172) => {
V s0_179 = default;
V s1_181 = default;
{ V _t177 = ListOf(_a173);
{ V _t178 = GetIdx(_t177, 0D);
s0_179 = _t178; }
{ V _t180 = GetIdx(_t177, 1D);
s1_181 = _t180; }
}
return Call(arcW_18, V.Undef, ((V)(0D)), Add(by_103, ((V)(DK_106))), ((V)(zc_111)), ((V)((R0_107 - 13D))), ((V)((Rz_108 - 13D))), ((V)(11D)), ((V)(42D)), Add(s0_179, ((V)(0.012))), ((V)((ToNum(s1_181) - 0.012))), GetC(P_169, "aL", ref _ic[3]), Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(H183((ToNum(s1_181) - ToNum(s0_179)))))).V));
}, 1, "", true));
}, 1, "", true);
return NewObj(8).Put("w", ((V)(((R0_107 * 2D) + 10D)))).Put("d", ((V)((Rz_108 * 2D)))).Put("act", ((V)("sit"))).Put("seats", InvokeC(segs_115, "map", ref _ic[5], Fn((V _arrowThis191, int _argc184, V s_190, V _a187, V _a188, V _a189, V[] _rest185) => {
return NewObj(3).Put("x", ((V)((FdLibm.Cos(ToNum(Call(mid_116, V.Undef, s_190))) * rs_117)))).Put("z", ((V)((zc_111 + ((FdLibm.Sin(ToNum(Call(mid_116, V.Undef, s_190))) * rs_117) * 0.75))))).Put("h", Add(Add(by_103, ((V)(DK_106))), ((V)(17D)))).V;
}, 1, "", true))).Put("anim", anim_104).Put("pad", pad_105).Put("layers", Arr(NewObj(2).Put("back", ((V)(1D))).Put("build", L1_119).V, NewObj(2).Put("back", ((V)(1D))).Put("build", L2_120).V)).Put("build", Fn((V _arrowThis199, int _argc192, V P_198, V _a195, V _a196, V _a197, V[] _rest193) => {
V o_200 = default;
V fab_201 = default;
V fL_202 = default;
V fD_203 = default;
o_200 = Arr();
fab_201 = GetC(P_198, "a", ref _ic[6]);
fL_202 = GetC(P_198, "aL", ref _ic[7]);
fD_203 = GetC(P_198, "aD", ref _ic[8]);
if (Truthy(fl_101)) {
InvokeC(o_200, "push", ref _ic[9], Call(cyl_14, V.Undef, ((V)(0D)), ((V)((ToNum(by_103) - 7D))), ((V)((zc_111 - (Rz_108 * 0.4)))), ((V)((R0_107 * 0.7))), ((V)(2D)), ((V)("#8fe8ff")), Call(em_25, V.Undef, NewObj(3).Put("rz", ((V)((Rz_108 * 0.4)))).Put("op", ((V)(0.5))).Put("n", ((V)(20D))).V)));
}
InvokeC(o_200, "push", ref _ic[10], Call(arcW_18, V.Undef, ((V)(0D)), by_103, ((V)(zc_111)), ((V)((R0_107 - 13D))), ((V)((Rz_108 - 13D))), ((V)(46D)), ((V)(DK_106)), ((V)(b0_113)), ((V)(b1_114)), fD_203, Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
InvokeC(Arr(Arr(((V)(a0_109)), ((V)(b0_113))), Arr(((V)(b1_114)), ((V)(a1_110)))), "forEach", ref _ic[12], Fn((V _arrowThis215, int _argc204, V _a206, V _a207, V _a208, V _a209, V[] _rest205) => {
V s0_212 = default;
V s1_214 = default;
{ V _t210 = ListOf(_a206);
{ V _t211 = GetIdx(_t210, 0D);
s0_212 = _t211; }
{ V _t213 = GetIdx(_t210, 1D);
s1_214 = _t213; }
}
return InvokeC(o_200, "push", ref _ic[11], Call(arcW_18, V.Undef, ((V)(0D)), ((V)((ToNum(by_103) - 3D))), ((V)(zc_111)), ((V)(R0_107)), ((V)(Rz_108)), ((V)(59D)), ((V)((DK_106 + 34D))), s0_212, s1_214, fab_201, Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(2D))).V)));
}, 1, "", true));
InvokeC(segs_115, "forEach", ref _ic[14], Fn((V _arrowThis228, int _argc216, V _a218, V i_222, V _a220, V _a221, V[] _rest217) => {
double g_229 = 0;
V s0_225 = default;
V s1_227 = default;
{ V _t223 = ListOf(_a218);
{ V _t224 = GetIdx(_t223, 0D);
s0_225 = _t224; }
{ V _t226 = GetIdx(_t223, 1D);
s1_227 = _t226; }
}
g_229 = 0.012;
InvokeC(o_200, "push", ref _ic[13], Call(arcW_18, V.Undef, ((V)(0D)), Add(by_103, ((V)(DK_106))), ((V)(zc_111)), ((V)((R0_107 - 24D))), ((V)((Rz_108 - 24D))), ((V)(34D)), ((V)(15D)), Add(s0_225, ((V)(g_229))), ((V)((ToNum(s1_227) - g_229))), fL_202, Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(H183((ToNum(s1_227) - ToNum(s0_225)))))).V)));
return default;
}, 2, "", true));
InvokeC(Arr(GetIdx(segs_115, 0D), GetIdx(segs_115, (ToNum(n_100) - 1D))), "forEach", ref _ic[18], Fn((V _arrowThis238, int _argc230, V s_236, V i_237, V _a234, V _a235, V[] _rest231) => {
V a_239 = default;
double r_240 = 0;
a_239 = (Truthy(i_237) ? ((V)((ToNum(GetIdx(s_236, 1D)) - 0.18))) : Add(GetIdx(s_236, 0D), ((V)(0.18))));
r_240 = (R0_107 - 30D);
InvokeC(o_200, "push", ref _ic[17], Call(throwP_56, V.Undef, ((V)((FdLibm.Cos(ToNum(a_239)) * r_240))), Add(Add(by_103, ((V)(DK_106))), ((V)(13D))), ((V)(((zc_111 + ((FdLibm.Sin(ToNum(a_239)) * r_240) * 0.75)) + 4D))), ((V)(22D)), (Truthy(i_237) ? Call(shade_21, V.Undef, (GetC(P_198, "bL", ref _ic[15]) is var _t241 && Truthy(_t241) ? _t241 : ((V)("#e9d9b0"))), ((V)(0.92))) : (GetC(P_198, "bL", ref _ic[16]) is var _t242 && Truthy(_t242) ? _t242 : ((V)("#e9d9b0"))))));
return default;
}, 2, "", true));
return o_200;
return default;
}, 1, "build", true)).V;
return default;
}, 7, "pitSofa", false);
ledFloor_83 = Fn((V _self243, int _argc244, V t_250, V _a247, V _a248, V _a249, V[] _rest245) => {
V FLT_251 = default;
V px_252 = default;
V P_253 = default;
V T_254 = default;
V quad_255 = default;
JsStrBuf s_256 = null;
V rope_257 = default;
if (_self243.IsNullish) _self243 = GlobalV;
FLT_251 = (!(!(Truthy(GetC(RD_8, "_FLAT", ref _ic[19])))) ? V.True : V.False);
px_252 = FnTup((V _arrowThis266, int _argc258, V u_264, V v_265, V _a262, V _a263, V[] _rest259) => {
return (Truthy(FLT_251) ? new Tup(((V)((80D * ToNum(u_264)))), ((V)((56D * ToNum(v_265))))) : new Tup(((V)(((14D - (14D * ToNum(v_265))) + ((52D + (28D * ToNum(v_265))) * ToNum(u_264))))), ((V)((ToNum(v_265) * 56D)))));
}, 2, "", true);
P_253 = Fn((V _arrowThis275, int _argc267, V u_273, V v_274, V _a271, V _a272, V[] _rest268) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, CallT(px_252, V.Undef, u_273, v_274).Get(0))).S(" ").V(Call(f1_23, V.Undef, CallT(px_252, V.Undef, u_273, v_274).Get(1))).End()));
}, 2, "", true);
T_254 = ((V)((Truthy(FLT_251) ? "M0 0H80V56H0Z" : "M14 0H66L80 56H0Z")));
quad_255 = Fn((V _arrowThis286, int _argc276, V u0_282, V v0_283, V u1_284, V v1_285, V[] _rest277) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(P_253, V.Undef, u0_282, v0_283)).S("L").V(Call(P_253, V.Undef, u1_284, v0_283)).S("L").V(Call(P_253, V.Undef, u1_284, v1_285)).S("L").V(Call(P_253, V.Undef, u0_282, v1_285)).S("Z").End()));
}, 4, "", true);
s_256 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(LED_DEFS_82).S("<clipPath id=\"lfc\"><path d=\"").V(T_254).S("\"/></clipPath></defs><g clip-path=\"url(#lfc)\">").End());
rope_257 = Fn((V _arrowThis295, int _argc287, V w_293, V op_294, V _a291, V _a292, V[] _rest288) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M15 1H65L78.6 55.2H1.4Z\" fill=\"none\" stroke=\"").V(GetIdx(NE_26, 0D)).S("\" stroke-width=\"").V(w_293).S("\" stroke-dasharray=\"2 2.6\" stroke-linejoin=\"round\" opacity=\"").V(op_294).S("\">").V(Call(an_40, V.Undef, ((V)("stroke")), NEV_53, ((V)(3D)))).V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-18.4")), ((V)(1.1)))).S("</path>").End()));
}, 2, "", true);
if (LeN(t_250, 2D)) {
if (SEqN(t_250, 2D)) {
{
double v_296 = 0;
v_296 = 0D;
while (true) {
if (!((v_296 < 5D))) break;
{
double u_298 = 0;
u_298 = 0D;
while (true) {
if (!((u_298 < 6D))) break;
if ((((u_298 + v_296) % 2D) == 0D)) {
s_256.S("<path d=\"").V(Call(quad_255, V.Undef, ((V)(((u_298 / 6D) + 0.012))), ((V)(((v_296 / 5D) + 0.02))), ((V)((((u_298 + 1D) / 6D) - 0.012))), ((V)((((v_296 + 1D) / 5D) - 0.02))))).S("\" fill=\"").V(GetIdx(NE_26, ((u_298 + v_296) % 6D))).S("\" opacity=\"0\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), ((V)(2.4)), ((V)((-ToNum(InvokeC(((V)(((u_298 + v_296) * 0.3))), "toFixed", ref _ic[20], ((V)(2D))))))))).V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(4.2)), ((V)((-ToNum(InvokeC(((V)((u_298 * 0.5))), "toFixed", ref _ic[21], ((V)(2D))))))))).S("</path>");
} else {
InvokeC(Arr(Arr(((V)(0.3)), ((V)(0.45)), ((V)(10D))), Arr(((V)(0.7)), ((V)(0.62)), ((V)(12D))), Arr(((V)(0.5)), ((V)(0.86)), ((V)(14D)))), "forEach", ref _ic[22], Fn((V _arrowThis314, int _argc300, V _a302, V i_306, V _a304, V _a305, V[] _rest301) => {
Tup q_315 = default;
V u_309 = default;
V v_311 = default;
V r_313 = default;
{ V _t307 = ListOf(_a302);
{ V _t308 = GetIdx(_t307, 0D);
u_309 = _t308; }
{ V _t310 = GetIdx(_t307, 1D);
v_311 = _t310; }
{ V _t312 = GetIdx(_t307, 2D);
r_313 = _t312; }
}
q_315 = CallT(px_252, V.Undef, u_309, v_311);
s_256.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, q_315.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_315.Get(1))).S("\" rx=\"").V(r_313).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_313) * 0.42))))).S("\" fill=\"").V(GetIdx(NE_26, (ToNum(i_306) * 2D))).S("\" opacity=\"0.2\" filter=\"url(#lgp)\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(3D)), ((V)((-ToNum(i_306)))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.1;0.32;0.1")), ((V)(1.4)), ((V)(((-ToNum(i_306)) * 0.45))))).S("</ellipse>");
return default;
}, 2, "", true));
}
u_298++;
}
}
v_296++;
}
}
}
s_256.S("<g filter=\"url(#lgb)\">").V(Call(rope_257, V.Undef, ((V)(3D)), ((V)(0.7)))).S("</g>").V(Call(rope_257, V.Undef, ((V)(1.2)), ((V)(1D))));
} else {
V NEO_316 = default;
double nx_317 = 0;
double ny_318 = 0;
double gu_319 = 0;
double gv_320 = 0;
double lift_321 = 0;
V tile_322 = default;
JsStrBuf tl_323 = null;
JsStrBuf sh_324 = null;
JsStrBuf ov_325 = null;
NEO_316 = Arr(((V)("#ff3fb4")), ((V)("#a64dff")), ((V)("#3f8cff")), ((V)("#2fe0ff")), ((V)("#3fff9a")), ((V)("#ffe23f")), ((V)("#ff8a2f")));
nx_317 = (SEqN(t_250, 3D) ? 5D : (SEqN(t_250, 4D) ? 8D : 10D));
ny_318 = (SEqN(t_250, 3D) ? 4D : (SEqN(t_250, 4D) ? 6D : 7D));
gu_319 = ((SEqN(t_250, 3D) ? 0.16 : 0.09) / nx_317);
gv_320 = ((SEqN(t_250, 3D) ? 0.18 : 0.1) / ny_318);
s_256.S("<defs><filter id=\"lfn\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"1.2\"/></filter><linearGradient id=\"lf0\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#0d0d10\"/><stop offset=\"1\" stop-color=\"#050506\"/></linearGradient>").S("<linearGradient id=\"lfs\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.2\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><path d=\"").V(T_254).S("\" fill=\"url(#lf0)\"/>");
lift_321 = (SEqN(t_250, 5D) ? 1.1 : 0D);
tile_322 = Fn((V _arrowThis335, int _argc326, V i_332, V j_333, V dy_334, V _a331, V[] _rest327) => {
double a_336 = 0;
double b_337 = 0;
double c_338 = 0;
double d_339 = 0;
a_336 = ((ToNum(i_332) / nx_317) + gu_319);
b_337 = ((ToNum(j_333) / ny_318) + gv_320);
c_338 = ((ToNum(Add(i_332, ((V)(1D)))) / nx_317) - gu_319);
d_339 = ((ToNum(Add(j_333, ((V)(1D)))) / ny_318) - gv_320);
return (Truthy(dy_334) ? InvokeC(Call(quad_255, V.Undef, ((V)(a_336)), ((V)(b_337)), ((V)(c_338)), ((V)(d_339))), "replace", ref _ic[23], NewRegExp(RX0, "(-?[\\d.]+) (-?[\\d.]+)", "g"), Fn((V _arrowThis349, int _argc340, V m_346, V x_347, V y_348, V _a345, V[] _rest341) => {
return ((V)(JsStrBuf.Begin().V(x_347).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(y_348) - ToNum(dy_334)))))).End()));
}, 3, "", true)) : Call(quad_255, V.Undef, ((V)(a_336)), ((V)(b_337)), ((V)(c_338)), ((V)(d_339))));
return default;
}, 3, "", true);
tl_323 = JsStrBuf.Local("");
sh_324 = JsStrBuf.Local("");
ov_325 = JsStrBuf.Local("");
{
double j_350 = 0;
j_350 = 0D;
while (true) {
if (!((j_350 < ny_318))) break;
{
double i_352 = 0;
i_352 = 0D;
while (true) {
if (!((i_352 < nx_317))) break;
double k_354 = 0;
V seq_355 = default;
double b_356 = 0;
k_354 = ((i_352 + (j_350 * 2D)) % ToNum(GetC(NEO_316, "length", ref _ic[24])));
seq_355 = InvokeC(InvokeC(Call(rep_39, V.Undef, GetC(NEO_316, "length", ref _ic[25]), Fn((V _arrowThis364, int _argc357, V m_363, V _a360, V _a361, V _a362, V[] _rest358) => {
return GetIdx(NEO_316, (ToNum(Add(((V)(k_354)), m_363)) % ToNum(GetC(NEO_316, "length", ref _ic[26]))));
}, 1, "", true)), "concat", ref _ic[27], GetIdx(NEO_316, k_354)), "join", ref _ic[28], ((V)(";")));
b_356 = (-ToNum(InvokeC(((V)(((i_352 + j_350) * 0.18))), "toFixed", ref _ic[29], ((V)(2D)))));
tl_323.S("<path d=\"").V(Call(tile_322, V.Undef, ((V)(i_352)), ((V)(j_350)), ((V)(lift_321)))).S("\" fill=\"").V(GetIdx(NEO_316, k_354)).S("\">").V(Call(an_40, V.Undef, ((V)("fill")), seq_355, ((V)(5.6)), ((V)(b_356)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.4)), InvokeC(((V)((b_356 * 0.5))), "toFixed", ref _ic[30], ((V)(2D))))).S("</path>");
if (SEqN(t_250, 3D)) {
double a_365 = 0;
double bb_366 = 0;
double c_367 = 0;
double d_368 = 0;
double ia_369 = 0;
double ib_370 = 0;
double ic_371 = 0;
double id_372 = 0;
a_365 = ((i_352 / nx_317) + gu_319);
bb_366 = ((j_350 / ny_318) + gv_320);
c_367 = (((i_352 + 1D) / nx_317) - gu_319);
d_368 = (((j_350 + 1D) / ny_318) - gv_320);
ia_369 = (a_365 + (0.18 / nx_317));
ib_370 = (bb_366 + (0.18 / ny_318));
ic_371 = (c_367 - (0.18 / nx_317));
id_372 = (d_368 - (0.18 / ny_318));
ov_325.S("<path d=\"").V(Call(quad_255, V.Undef, ((V)(a_365)), ((V)(bb_366)), ((V)(c_367)), ((V)(d_368)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.45\" opacity=\"0.45\"/><path d=\"").V(Call(quad_255, V.Undef, ((V)(ia_369)), ((V)(ib_370)), ((V)(ic_371)), ((V)(id_372)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"0.25\"/>").S("<path d=\"M").V(Call(P_253, V.Undef, ((V)(a_365)), ((V)(bb_366)))).S("L").V(Call(P_253, V.Undef, ((V)((a_365 + ((c_367 - a_365) * 0.55)))), ((V)(bb_366)))).S("L").V(Call(P_253, V.Undef, ((V)(a_365)), ((V)((bb_366 + ((d_368 - bb_366) * 0.6)))))).S("Z\" fill=\"#ffffff\" opacity=\"0.16\"/>");
}
if (SEqN(t_250, 5D)) {
sh_324.S("<path d=\"").V(Call(tile_322, V.Undef, ((V)(i_352)), ((V)(j_350)), ((V)(0D)))).S("\" fill=\"#000000\" opacity=\"0.85\"/>");
}
i_352++;
}
}
j_350++;
}
}
if (SEqN(t_250, 3D)) {
{
double i_373 = 0;
i_373 = 0D;
while (true) {
if (!((i_373 <= nx_317))) break;
s_256.S("<path d=\"M").V(Call(P_253, V.Undef, ((V)((i_373 / nx_317))), ((V)(0D)))).S("L").V(Call(P_253, V.Undef, ((V)((i_373 / nx_317))), ((V)(1D)))).S("\" stroke=\"#b8bcc4\" stroke-width=\"0.9\"/>");
i_373++;
}
}
{
double j_375 = 0;
j_375 = 0D;
while (true) {
if (!((j_375 <= ny_318))) break;
s_256.S("<path d=\"M").V(Call(P_253, V.Undef, ((V)(0D)), ((V)((j_375 / ny_318))))).S("L").V(Call(P_253, V.Undef, ((V)(1D)), ((V)((j_375 / ny_318))))).S("\" stroke=\"#b8bcc4\" stroke-width=\"0.9\"/>");
j_375++;
}
}
}
if (SEqN(t_250, 4D)) {
double N_377 = 0;
N_377 = 3D;
{
double i_378 = 0;
i_378 = 1D;
while (true) {
if (!((i_378 < (nx_317 * N_377)))) break;
if (NumTruthy((i_378 % N_377))) {
ov_325.S("<path d=\"M").V(Call(P_253, V.Undef, ((V)((i_378 / (nx_317 * N_377)))), ((V)(0D)))).S("L").V(Call(P_253, V.Undef, ((V)((i_378 / (nx_317 * N_377)))), ((V)(1D)))).S("\" stroke=\"#000000\" stroke-width=\"0.28\" opacity=\"0.6\"/>");
}
i_378++;
}
}
{
double j_380 = 0;
j_380 = 1D;
while (true) {
if (!((j_380 < (ny_318 * N_377)))) break;
if (NumTruthy((j_380 % N_377))) {
ov_325.S("<path d=\"M").V(Call(P_253, V.Undef, ((V)(0D)), ((V)((j_380 / (ny_318 * N_377)))))).S("L").V(Call(P_253, V.Undef, ((V)(1D)), ((V)((j_380 / (ny_318 * N_377)))))).S("\" stroke=\"#000000\" stroke-width=\"0.28\" opacity=\"0.6\"/>");
}
j_380++;
}
}
}
if (SEqN(t_250, 5D)) {
{
double i_382 = 0;
i_382 = 0D;
while (true) {
if (!((i_382 <= nx_317))) break;
s_256.S("<path d=\"M").V(Call(P_253, V.Undef, ((V)((i_382 / nx_317))), ((V)(0D)))).S("L").V(Call(P_253, V.Undef, ((V)((i_382 / nx_317))), ((V)(1D)))).S("\" stroke=\"#3a3d48\" stroke-width=\"0.35\"/>");
i_382++;
}
}
{
double j_384 = 0;
j_384 = 0D;
while (true) {
if (!((j_384 <= ny_318))) break;
s_256.S("<path d=\"M").V(Call(P_253, V.Undef, ((V)(0D)), ((V)((j_384 / ny_318))))).S("L").V(Call(P_253, V.Undef, ((V)(1D)), ((V)((j_384 / ny_318))))).S("\" stroke=\"#3a3d48\" stroke-width=\"0.35\"/>");
j_384++;
}
}
ov_325.S("<g opacity=\"0.5\">").V(InvokeC(((V)(tl_323.Str)), "replace", ref _ic[31], NewRegExp(RX1, "fill=\"#", "g"), ((V)("stroke-width=\"0.3\" stroke=\"#ffffff\" fill-opacity=\"0\" data-f=\"#")))).S("</g>");
}
s_256.S(sh_324.Str).S("<g filter=\"url(#lfn)\" opacity=\"0.5\">").S(tl_323.Str).S("</g>").S(tl_323.Str).S(ov_325.Str).S((Truthy(FLT_251) ? "" : JsStrBuf.Begin().S("<path d=\"").V(T_254).S("\" fill=\"url(#lfs)\"/><path d=\"").V(T_254).S("\" fill=\"none\" stroke=\"#000000\" stroke-width=\"0.35\"/>").End()));
}
return ((V)(string.Concat(s_256.Str, "</g>")));
return default;
}, 1, "ledFloor", false);
ledWall_84 = Fn((V _self386, int _argc387, V t_393, V _a390, V _a391, V _a392, V[] _rest388) => {
JsStrBuf s_394 = null;
if (_self386.IsNullish) _self386 = GlobalV;
s_394 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(LED_DEFS_82).S("<clipPath id=\"lwc\"><rect x=\"0\" y=\"0\" width=\"80\" height=\"56\" rx=\"4\"/></clipPath></defs><g clip-path=\"url(#lwc)\">").End());
if (SEqN(t_393, 1D)) {
InvokeC(Arr(Arr(((V)(4D)), ((V)(4D))), Arr(((V)(16D)), ((V)(3.4)))), "forEach", ref _ic[34], Fn((V _arrowThis407, int _argc395, V _a397, V k_401, V _a399, V _a400, V[] _rest396) => {
JsStrBuf d_408 = null;
V y0_404 = default;
V sag_406 = default;
{ V _t402 = ListOf(_a397);
{ V _t403 = GetIdx(_t402, 0D);
y0_404 = _t403; }
{ V _t405 = GetIdx(_t402, 1D);
sag_406 = _t405; }
}
d_408 = JsStrBuf.Local(JsStrBuf.Begin().S("M0 ").V(y0_404).End());
{
double x_409 = 0;
x_409 = 0D;
while (true) {
if (!((x_409 <= 80D))) break;
d_408.S("L").N(x_409).S(" ").V(Call(f1_23, V.Undef, Add(y0_404, ((V)((ToNum(sag_406) * System.Math.Abs(FdLibm.Sin(((PI_31 * x_409) / 40D)))))))));
x_409 = (x_409 + 2D);
}
}
s_394.S("<path d=\"").S(d_408.Str).S("\" fill=\"none\" stroke=\"#2c2d31\" stroke-width=\"0.5\"/>");
Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis418, int _argc411, V i_417, V _a414, V _a415, V _a416, V[] _rest412) => {
double x_419 = 0;
V y_420 = default;
V c_421 = default;
double b_422 = 0;
x_419 = (2.8 + (ToNum(i_417) * 5.6));
y_420 = Add(Add(y0_404, ((V)((ToNum(sag_406) * System.Math.Abs(FdLibm.Sin(((PI_31 * x_419) / 40D))))))), ((V)(1.4)));
c_421 = GetIdx(NE_26, (ToNum(Add(i_417, ((V)((ToNum(k_401) * 3D))))) % 6D));
b_422 = ((-(((ToNum(i_417) * 7D) + (ToNum(k_401) * 3D)) % 10D)) * 0.18);
s_394.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_419)))).S("\" cy=\"").V(Call(f1_23, V.Undef, y_420)).S("\" r=\"3.2\" fill=\"").V(c_421).S("\" filter=\"url(#lgb)\" opacity=\"0.6\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.15;0.8;0.15")), ((V)(1.8)), InvokeC(((V)(b_422)), "toFixed", ref _ic[32], ((V)(2D))))).S("</circle><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_419)))).S("\" cy=\"").V(Call(f1_23, V.Undef, y_420)).S("\" r=\"1.2\" fill=\"").V(c_421).S("\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.4")), ((V)(1.8)), InvokeC(((V)(b_422)), "toFixed", ref _ic[33], ((V)(2D))))).S("</circle>");
return default;
}, 1, "", true));
return default;
}, 2, "", true));
} else {
if (SEqN(t_393, 2D)) {
s_394.S("<rect x=\"0\" y=\"0\" width=\"80\" height=\"56\" fill=\"").V(GetIdx(NE_26, 0D)).S("\" opacity=\"0.12\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(5D)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.06;0.18;0.06")), ((V)(1.6)))).S("</rect>");
InvokeC(Arr(((V)(2D)), ((V)(54D))), "forEach", ref _ic[35], Fn((V _arrowThis431, int _argc423, V y_429, V i_430, V _a427, V _a428, V[] _rest424) => {
return ((V)(s_394.S("<path d=\"M0 ").V(y_429).S("H80\" stroke=\"").V(GetK(NE_26, i_430)).S("\" stroke-width=\"5\" filter=\"url(#lgb)\" opacity=\"0.7\">").V(Call(an_40, V.Undef, ((V)("stroke")), NEV_53, ((V)(3D)), ((V)(((-ToNum(i_430)) * 1.5))))).S("</path><path d=\"M0 ").V(y_429).S("H80\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-dasharray=\"1.6 1.4\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-6")), ((V)(0.6)))).S("</path>").Str));
}, 2, "", true));
Call(rep_39, V.Undef, ((V)(10D)), Fn((V _arrowThis439, int _argc432, V i_438, V _a435, V _a436, V _a437, V[] _rest433) => {
return ((V)(s_394.S("<circle cx=\"").N((6D + (ToNum(i_438) * 7.6))).S("\" cy=\"").N((NumTruthy((ToNum(i_438) % 2D)) ? 22D : 38D)).S("\" r=\"0.9\" fill=\"").V(GetIdx(NE_26, (ToNum(i_438) % 6D))).S("\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)(1.2)), InvokeC(((V)(((-ToNum(i_438)) * 0.23))), "toFixed", ref _ic[36], ((V)(2D))))).S("</circle>").Str));
}, 1, "", true));
} else {
if (SEqN(t_393, 3D)) {
InvokeC(Arr(Arr(((V)(14D)), ((V)("#ff6ad5"))), Arr(((V)(44D)), ((V)("#4fe0d0")))), "forEach", ref _ic[37], Fn((V _arrowThis452, int _argc440, V _a442, V i_446, V _a444, V _a445, V[] _rest441) => {
V y_449 = default;
V c_451 = default;
{ V _t447 = ListOf(_a442);
{ V _t448 = GetIdx(_t447, 0D);
y_449 = _t448; }
{ V _t450 = GetIdx(_t447, 1D);
c_451 = _t450; }
}
return ((V)(s_394.S("<path d=\"M0 ").V(y_449).S("H80\" stroke=\"").V(c_451).S("\" stroke-width=\"5\" filter=\"url(#lgb)\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.5;1;0.2;1")), ((V)(2.6)), ((V)(((-ToNum(i_446)) * 0.7))), ((V)("0;0.3;0.5;0.8;0.84;1")))).V(Call(an_40, V.Undef, ((V)("stroke")), ((V)((Truthy(i_446) ? "#4fe0d0;#6ac8ff;#a6f06a;#4fe0d0" : "#ff6ad5;#b48cff;#ff9d4a;#ff6ad5"))), ((V)(5D)))).S("</path>").Str));
}, 2, "", true));
s_394.S("<path d=\"M2 29Q12 21 22 29T42 29T62 29T82 29\" fill=\"none\" stroke=\"#ffd66b\" stroke-width=\"4\" filter=\"url(#lgb)\" opacity=\"0.8\">").V(Call(an_40, V.Undef, ((V)("stroke")), NEV_53, ((V)(4D)))).S("</path><path d=\"M2 29Q12 21 22 29T42 29T62 29T82 29\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-dasharray=\"6 4\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-20")), ((V)(1D)))).S("</path>");
} else {
V R_453 = default;
double @base_454 = 0;
double hi_455 = 0;
double nc_456 = 0;
R_453 = Call(rng_50, V.Undef, ((V)(JsStrBuf.Begin().S("eq").V(t_393).End())));
@base_454 = (SEqN(t_393, 5D) ? 54D : 52D);
hi_455 = (SEqN(t_393, 5D) ? 24D : 40D);
nc_456 = 16D;
if (SEqN(t_393, 5D)) {
s_394.S("<rect x=\"0\" y=\"0\" width=\"80\" height=\"56\" fill=\"#120e24\"/><g filter=\"url(#lgp)\" opacity=\"0.8\">");
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis464, int _argc457, V i_463, V _a460, V _a461, V _a462, V[] _rest458) => {
V cx_465 = default;
V cy_466 = default;
V r_467 = default;
cx_465 = GetK(Arr(((V)(16D)), ((V)(40D)), ((V)(64D)), ((V)(28D)), ((V)(54D))), i_463);
cy_466 = GetK(Arr(((V)(18D)), ((V)(30D)), ((V)(16D)), ((V)(40D)), ((V)(42D))), i_463);
r_467 = GetK(Arr(((V)(16D)), ((V)(18D)), ((V)(14D)), ((V)(13D)), ((V)(15D))), i_463);
s_394.S("<circle cx=\"").V(cx_465).S("\" cy=\"").V(cy_466).S("\" r=\"").V(r_467).S("\" fill=\"").V(GetK(NE_26, i_463)).S("\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(5D)), ((V)((-ToNum(i_463)))))).V(Call(an_40, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(cx_465).S(";").V(Add(cx_465, ((V)((NumTruthy((ToNum(i_463) % 2D)) ? 10D : (-10D)))))).S(";").V(cx_465).End())), ((V)((4D + (ToNum(i_463) * 0.6)))))).V(Call(an_40, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(cy_466).S(";").V(Add(cy_466, ((V)((NumTruthy((ToNum(i_463) % 2D)) ? (-6D) : 6D))))).S(";").V(cy_466).End())), ((V)((3.4 + (ToNum(i_463) * 0.5)))))).S("</circle>");
return default;
}, 1, "", true));
s_394.S("</g>");
s_394.S("<rect x=\"0\" y=\"0\" width=\"80\" height=\"3\" fill=\"#ffffff\" opacity=\"0.35\">").V(Call(an_40, V.Undef, ((V)("y")), ((V)("-3;56")), ((V)(2.6)))).S("</rect>");
} else {
s_394.S("<rect x=\"2\" y=\"6\" width=\"76\" height=\"48\" rx=\"2\" fill=\"#0a0b10\" opacity=\"0.72\"/>");
}
Call(rep_39, V.Undef, ((V)(nc_456)), Fn((V _arrowThis475, int _argc468, V i_474, V _a471, V _a472, V _a473, V[] _rest469) => {
double x_476 = 0;
V hs_477 = default;
x_476 = (3D + (ToNum(i_474) * 4.6));
hs_477 = Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis484, int _argc478, V _a480, V _a481, V _a482, V _a483, V[] _rest479) => {
return Call(f1_23, V.Undef, ((V)((4D + (ToNum(Call(R_453, V.Undef)) * hi_455)))));
}, 0, "", true));
InvokeC(hs_477, "push", ref _ic[38], GetIdx(hs_477, 0D));
s_394.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(x_476)))).S("\" width=\"3.6\" fill=\"").V(GetIdx(NE_26, (ToNum(i_474) % 6D))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((@base_454 - ToNum(GetIdx(hs_477, 0D))))))).S("\" height=\"").V(GetIdx(hs_477, 0D)).S("\">").V(Call(an_40, V.Undef, ((V)("height")), InvokeC(hs_477, "join", ref _ic[39], ((V)(";"))), ((V)((1.8 + ((ToNum(i_474) % 3D) * 0.2)))))).V(Call(an_40, V.Undef, ((V)("y")), InvokeC(InvokeC(hs_477, "map", ref _ic[40], Fn((V _arrowThis492, int _argc485, V h_491, V _a488, V _a489, V _a490, V[] _rest486) => {
return Call(f1_23, V.Undef, ((V)((@base_454 - ToNum(h_491)))));
}, 1, "", true)), "join", ref _ic[41], ((V)(";"))), ((V)((1.8 + ((ToNum(i_474) % 3D) * 0.2)))))).V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(6D)), ((V)(((-ToNum(i_474)) * 0.3))))).S("</rect>");
return default;
}, 1, "", true));
s_394.S("<g opacity=\"0.6\">").V(InvokeC(Call(rep_39, V.Undef, ((V)((System.Math.Ceiling((hi_455 / 3D)) + 2D))), Fn((V _arrowThis500, int _argc493, V j_499, V _a496, V _a497, V _a498, V[] _rest494) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"0\" y=\"").V(Call(f1_23, V.Undef, ((V)(((@base_454 - (3D * ToNum(j_499))) - 0.7))))).S("\" width=\"80\" height=\"0.7\" fill=\"#0a0b10\"/>").End()));
}, 1, "", true)), "join", ref _ic[42], ((V)("")))).V(InvokeC(Call(rep_39, V.Undef, ((V)(nc_456)), Fn((V _arrowThis508, int _argc501, V i_507, V _a504, V _a505, V _a506, V[] _rest502) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((3D + (ToNum(i_507) * 4.6)) + 3.6))))).S("\" y=\"0\" width=\"1\" height=\"56\" fill=\"#0a0b10\"/>").End()));
}, 1, "", true)), "join", ref _ic[43], ((V)("")))).S("</g>");
if (SEqN(t_393, 4D)) {
s_394.S("<rect x=\"0\" y=\"0\" width=\"80\" height=\"56\" fill=\"url(#lws)\"/><defs><linearGradient id=\"lws\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.35\"/><stop offset=\"0.7\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-1 -1;1 1\" dur=\"3s\" repeatCount=\"indefinite\"/></linearGradient></defs>");
}
}
}
}
return ((V)(string.Concat(s_394.Str, "</g>")));
return default;
}, 1, "ledWall", false);
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[44]);
X_9 = GetC(G("window"), "House3D", ref _ic[45]);
if (!(Truthy((((RD_8 is var _t509 && !Truthy(_t509) ? _t509 : GetC(RD_8, "PLUS", ref _ic[46])) is var _t510 && !Truthy(_t510) ? _t510 : X_9) is var _t511 && !Truthy(_t511) ? _t511 : GetC(X_9, "K", ref _ic[47]))))) {
Call(G("setTimeout"), V.Undef, boot_512.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS2", ref _ic[48]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[49]);
{ V _t513 = K_10;
if (_t513.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t513));
{ V _t514 = Get(_t513, "solid");
solid_11 = _t514; }
{ V _t515 = Get(_t513, "box");
box_12 = _t515; }
{ V _t516 = Get(_t513, "cush");
cush_13 = _t516; }
{ V _t517 = Get(_t513, "cyl");
cyl_14 = _t517; }
{ V _t518 = Get(_t513, "ball");
ball_15 = _t518; }
{ V _t519 = Get(_t513, "slab");
slab_16 = _t519; }
{ V _t520 = Get(_t513, "slabX");
slabX_17 = _t520; }
{ V _t521 = Get(_t513, "arcW");
arcW_18 = _t521; }
{ V _t522 = Get(_t513, "disc");
disc_19 = _t522; }
{ V _t523 = Get(_t513, "pillowZ");
pillowZ_20 = _t523; }
{ V _t524 = Get(_t513, "shade");
shade_21 = _t524; }
{ V _t525 = Get(_t513, "mix");
mix_22 = _t525; }
{ V _t526 = Get(_t513, "f1");
f1_23 = _t526; } }
N_24 = GetC(RD_8, "N", ref _ic[50]);
em_25 = GetC(GetC(RD_8, "H", ref _ic[51]), "em", ref _ic[52]);
NE_26 = GetC(K_10, "NEON", ref _ic[53]);
GOLD_27 = ((V)("#e2b14a"));
CH_28 = ((V)("#d5dde2"));
WH_29 = ((V)("#ffffff"));
GL_30 = ((V)("#cfe8f2"));
PI_31 = System.Math.PI;
IRON_32 = ((V)("#3b3c40"));
metal_33 = Fn((V _arrowThis534, int _argc527, V k_533, V _a530, V _a531, V _a532, V[] _rest528) => {
return (SEqS(k_533, "royal") ? GOLD_27 : (SEqS(k_533, "candy") ? ((V)("#e9ecef")) : (SEqS(k_533, "junk") ? ((V)("#7d7f84")) : (SEqS(k_533, "mod") ? ((V)("#2c2d31")) : (SEqS(k_533, "retro") ? CH_28 : IRON_32)))));
}, 1, "", true);
mt_34 = Fn((V _arrowThis542, int _argc535, V o_541, V _a538, V _a539, V _a540, V[] _rest536) => {
return Object_assign(NewObj(1).Put("mat", ((V)("metal"))).V, (o_541 is var _t543 && Truthy(_t543) ? _t543 : NewObj(0).V));
}, 1, "", true);
wd_35 = Fn((V _arrowThis551, int _argc544, V o_550, V _a547, V _a548, V _a549, V[] _rest545) => {
return Object_assign(NewObj(1).Put("mat", ((V)("wood"))).V, (o_550 is var _t552 && Truthy(_t552) ? _t552 : NewObj(0).V));
}, 1, "", true);
cer_36 = Fn((V _arrowThis560, int _argc553, V o_559, V _a556, V _a557, V _a558, V[] _rest554) => {
return Object_assign(NewObj(1).Put("mat", ((V)("cer"))).V, (o_559 is var _t561 && Truthy(_t561) ? _t561 : NewObj(0).V));
}, 1, "", true);
fb_37 = Fn((V _arrowThis569, int _argc562, V o_568, V _a565, V _a566, V _a567, V[] _rest563) => {
return Object_assign(NewObj(2).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V, (o_568 is var _t570 && Truthy(_t570) ? _t570 : NewObj(0).V));
}, 1, "", true);
pt_38 = Fn((V _arrowThis578, int _argc571, V o_577, V _a574, V _a575, V _a576, V[] _rest572) => {
return Object_assign(NewObj(1).Put("mat", ((V)("paint"))).V, (o_577 is var _t579 && Truthy(_t579) ? _t579 : NewObj(0).V));
}, 1, "", true);
rep_39 = Fn((V _arrowThis588, int _argc580, V n_586, V f_587, V _a584, V _a585, V[] _rest581) => {
return Array_from(NewObj(1).Put("length", n_586).V, Fn((V _arrowThis597, int _argc589, V __595, V i_596, V _a593, V _a594, V[] _rest590) => {
return Call(f_587, V.Undef, i_596);
}, 2, "", true));
}, 2, "", true);
an_40 = Fn((V _arrowThis609, int _argc598, V a_604, V v_605, V d_606, V b_607, V[] _rest599) => {
V kt_608 = default;
kt_608 = (_argc598 > 4 ? _rest599[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_604).S("\" values=\"").V(v_605).S("\" dur=\"").V(d_606).S("s\"").S((Truthy(kt_608) ? JsStrBuf.Begin().S(" keyTimes=\"").V(kt_608).S("\"").End() : "")).S((Truthy(b_607) ? JsStrBuf.Begin().S(" begin=\"").V(b_607).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
at_41 = Fn((V _arrowThis621, int _argc610, V t_616, V v_617, V d_618, V b_619, V[] _rest611) => {
V kt_620 = default;
kt_620 = (_argc610 > 4 ? _rest611[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_616).S("\" values=\"").V(v_617).S("\" dur=\"").V(d_618).S("s\"").S((Truthy(kt_620) ? JsStrBuf.Begin().S(" keyTimes=\"").V(kt_620).S("\"").End() : "")).S((Truthy(b_619) ? JsStrBuf.Begin().S(" begin=\"").V(b_619).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
P2_42 = Fn((V _arrowThis629, int _argc622, V q_628, V _a625, V _a626, V _a627, V[] _rest623) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_628, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_628, 1D))).End()));
}, 1, "", true);
n4_43 = Fn((V _arrowThis637, int _argc630, V v_636, V _a633, V _a634, V _a635, V[] _rest631) => {
return ((V)((Round((ToNum(v_636) * 10000D)) / 10000D)));
}, 1, "", true);
mtx_44 = Fn((V _arrowThis647, int _argc638, V o_644, V a_645, V b_646, V _a643, V[] _rest639) => {
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetIdx(a_645, 0D)) - ToNum(GetIdx(o_644, 0D))))), ((V)((ToNum(GetIdx(a_645, 1D)) - ToNum(GetIdx(o_644, 1D))))), ((V)((ToNum(GetIdx(b_646, 0D)) - ToNum(GetIdx(o_644, 0D))))), ((V)((ToNum(GetIdx(b_646, 1D)) - ToNum(GetIdx(o_644, 1D))))), GetIdx(o_644, 0D), GetIdx(o_644, 1D)), "map", ref _ic[54], n4_43), "join", ref _ic[55], ((V)(" ")))).S(")").End()));
}, 3, "", true);
plane_45 = Fn((V _arrowThis657, int _argc648, V p_654, V z_655, V y_656, V _a653, V[] _rest649) => {
return Call(mtx_44, V.Undef, Call(p_654, V.Undef, ((V)(0D)), y_656, z_655), Call(p_654, V.Undef, ((V)(1D)), y_656, z_655), Call(p_654, V.Undef, ((V)(0D)), ((V)((ToNum(y_656) - 1D))), z_655));
}, 3, "", true);
planeH_46 = Fn((V _arrowThis666, int _argc658, V p_664, V y_665, V _a662, V _a663, V[] _rest659) => {
return Call(mtx_44, V.Undef, Call(p_664, V.Undef, ((V)(0D)), y_665, ((V)(0D))), Call(p_664, V.Undef, ((V)(1D)), y_665, ((V)(0D))), Call(p_664, V.Undef, ((V)(0D)), y_665, ((V)(1D))));
}, 2, "", true);
bob_47 = Fn((V _arrowThis675, int _argc667, V a_673, V d_674, V _a671, V _a672, V[] _rest668) => {
return Call(at_41, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").N((-ToNum(a_673))).S(";0 0").End())), d_674);
}, 2, "", true);
GLOW_48 = ((V)("<filter id=\"gw2\" x=\"-40%\" y=\"-80%\" width=\"180%\" height=\"260%\"><feGaussianBlur stdDeviation=\"1.6\" result=\"b\"/><feMerge><feMergeNode in=\"b\"/><feMergeNode in=\"SourceGraphic\"/></feMerge></filter>"));
hash_49 = Fn((V _arrowThis683, int _argc676, V s_682, V _a679, V _a680, V _a681, V[] _rest677) => {
double h_684 = 0;
h_684 = 7D;
{
foreach (V _k685 in new JsIter(((V)(ToStrS(s_682))))) {
V ch_686 = default;
ch_686 = _k685;
h_684 = ((double)(ToInt32(ToNum(Add(((V)((h_684 * 31D))), InvokeC(ch_686, "charCodeAt", ref _ic[56], ((V)(0D)))))) | ToInt32(0D)));
}
}
return ((V)(System.Math.Abs(h_684)));
return default;
}, 1, "", true);
rng_50 = Fn((V _arrowThis694, int _argc687, V s_693, V _a690, V _a691, V _a692, V[] _rest688) => {
V h_695 = default;
h_695 = (Call(hash_49, V.Undef, s_693) is var _t696 && Truthy(_t696) ? _t696 : ((V)(1D)));
return Fn((V _arrowThis703, int _argc697, V _a699, V _a700, V _a701, V _a702, V[] _rest698) => {
h_695 = ((V)(((double)(ToInt32(((ToNum(h_695) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_695)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
steam_51 = Fn((V _arrowThis717, int _argc704, V c_710, V x_711, V y_712, V z_713, V[] _rest705) => {
V q_718 = default;
JsStrBuf o_719 = null;
V s_714 = default;
V n_715 = default;
V col_716 = default;
s_714 = (_argc704 > 4 ? _rest705[0] : V.Undef);
n_715 = (_argc704 > 5 ? _rest705[1] : V.Undef);
col_716 = (_argc704 > 6 ? _rest705[2] : V.Undef);
q_718 = InvokeC(c_710, "p", ref _ic[57], x_711, y_712, z_713);
o_719 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_718)).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(c_710, "k", ref _ic[58])) * ToNum((s_714 is var _t720 && Truthy(_t720) ? _t720 : ((V)(1D))))))))).S(")\">").End());
{
double i_721 = 0;
i_721 = 0D;
while (true) {
if (!(Lt(((V)(i_721)), (n_715 is var _t723 && Truthy(_t723) ? _t723 : ((V)(3D)))))) break;
double dx_724 = 0;
dx_724 = ((i_721 - ((ToNum((n_715 is var _t725 && Truthy(_t725) ? _t725 : ((V)(3D)))) - 1D) / 2D)) * 4D);
o_719.S("<path d=\"M").N(dx_724).S(" 0q-3 -5 0 -10t0 -10\" fill=\"none\" stroke=\"").V((col_716 is var _t726 && Truthy(_t726) ? _t726 : ((V)("#ffffff")))).S("\" stroke-width=\"1.5\" stroke-linecap=\"round\" opacity=\"0\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;0.8;0")), ((V)(2.4)), ((V)(((-i_721) * 0.8))))).V(Call(at_41, V.Undef, ((V)("translate")), ((V)("0 0;0 -9")), ((V)(2.4)), ((V)(((-i_721) * 0.8))))).S("</path>");
i_721++;
}
}
return ((V)(string.Concat(o_719.Str, "</g>")));
return default;
}, 7, "", true);
spark_52 = Fn((V _arrowThis741, int _argc727, V c_733, V x_734, V y_735, V z_736, V[] _rest728) => {
V s_737 = default;
V b_738 = default;
V col_739 = default;
V d_740 = default;
s_737 = (_argc727 > 4 ? _rest728[0] : V.Undef);
b_738 = (_argc727 > 5 ? _rest728[1] : V.Undef);
col_739 = (_argc727 > 6 ? _rest728[2] : V.Undef);
d_740 = (_argc727 > 7 ? _rest728[3] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, InvokeC(c_733, "p", ref _ic[59], x_734, y_735, z_736))).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(c_733, "k", ref _ic[60])) * ToNum((s_737 is var _t742 && Truthy(_t742) ? _t742 : ((V)(1D))))))))).S(")\"><path d=\"M0 -4L1 -1L4 0L1 1L0 4L-1 1L-4 0L-1 -1Z\" fill=\"").V((col_739 is var _t743 && Truthy(_t743) ? _t743 : ((V)("#ffffff")))).S("\" opacity=\"0\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), (d_740 is var _t744 && Truthy(_t744) ? _t744 : ((V)(1.8))), b_738)).S("</path></g>").End()));
}, 8, "", true);
NEV_53 = InvokeC(InvokeC(NE_26, "concat", ref _ic[61], GetIdx(NE_26, 0D)), "join", ref _ic[62], ((V)(";")));
seatC_54 = Fn((V _arrowThis759, int _argc745, V x_751, V y_752, V z_753, V w_754, V[] _rest746) => {
V h_755 = default;
V d_756 = default;
V col_757 = default;
V o_758 = default;
h_755 = (_argc745 > 4 ? _rest746[0] : V.Undef);
d_756 = (_argc745 > 5 ? _rest746[1] : V.Undef);
col_757 = (_argc745 > 6 ? _rest746[2] : V.Undef);
o_758 = (_argc745 > 7 ? _rest746[3] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_751, z_753)).Put("a", ((V)((ToNum(w_754) / 2D)))).Put("b", ((V)((ToNum(d_756) / 2D)))).Put("r", ((V)((Min(ToNum(w_754), ToNum(d_756)) * 0.16)))).Put("rings", Arr(Arr(y_752, ((V)(1.6)), ((V)(0.97))), Arr(Add(y_752, ((V)(1.6))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_752, h_755)) - 3.2))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_752, h_755)) - 1D))), ((V)(1.6)), ((V)(0.99))), Arr(Add(y_752, h_755), ((V)(4.5)), ((V)(0.96))), Arr(Add(Add(y_752, h_755), ((V)(1.4))), ((V)(11D)), ((V)(0.88))))).Put("col", col_757).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V, (o_758 is var _t760 && Truthy(_t760) ? _t760 : NewObj(0).V)));
}, 8, "", true);
backC_55 = Fn((V _arrowThis775, int _argc761, V x_767, V y0_768, V y1_769, V z0_770, V[] _rest762) => {
double h_776 = 0;
V z1_771 = default;
V w_772 = default;
V col_773 = default;
V o_774 = default;
z1_771 = (_argc761 > 4 ? _rest762[0] : V.Undef);
w_772 = (_argc761 > 5 ? _rest762[1] : V.Undef);
col_773 = (_argc761 > 6 ? _rest762[2] : V.Undef);
o_774 = (_argc761 > 7 ? _rest762[3] : V.Undef);
h_776 = (ToNum(y1_769) - ToNum(y0_768));
return Call(solid_11, V.Undef, Object_assign(NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_767, Add(y0_768, ((V)((h_776 / 2D)))))).Put("a", ((V)((ToNum(w_772) / 2D)))).Put("b", ((V)((h_776 / 2D)))).Put("r", ((V)((Min(ToNum(w_772), h_776) * 0.2)))).Put("rings", Arr(Arr(z0_770, ((V)(0D)), ((V)(0.98))), Arr(((V)((ToNum(z1_771) - 3.5))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(z1_771) - 1.2))), ((V)(1.6)), ((V)(0.99))), Arr(z1_771, ((V)(4.5)), ((V)(0.95))), Arr(Add(z1_771, ((V)(1.6))), ((V)(10D)), ((V)(0.86))))).Put("col", col_773).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V, (o_774 is var _t777 && Truthy(_t777) ? _t777 : NewObj(0).V)));
return default;
}, 8, "", true);
throwP_56 = Fn((V _arrowThis790, int _argc778, V x_784, V y_785, V z_786, V s_787, V[] _rest779) => {
V col_788 = default;
V o_789 = default;
col_788 = (_argc778 > 4 ? _rest779[0] : V.Undef);
o_789 = (_argc778 > 5 ? _rest779[1] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_784, Add(y_785, ((V)((ToNum(s_787) / 2D)))))).Put("a", ((V)((ToNum(s_787) / 2D)))).Put("b", ((V)((ToNum(s_787) / 2D)))).Put("r", ((V)((ToNum(s_787) * 0.3)))).Put("rings", Arr(Arr(((V)((ToNum(z_786) - 4.5))), ((V)(4D)), ((V)(0.82))), Arr(((V)((ToNum(z_786) - 2.6))), ((V)(1D)), ((V)(0.97))), Arr(z_786, ((V)(0D)), ((V)(1D))), Arr(Add(z_786, ((V)(2.6))), ((V)(1D)), ((V)(0.97))), Arr(Add(z_786, ((V)(4.5))), ((V)(4D)), ((V)(0.82))))).Put("col", col_788).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V, (o_789 is var _t791 && Truthy(_t791) ? _t791 : NewObj(0).V)));
}, 6, "", true);
Set(N_24, "rsofa", Fn((V _arrowThis799, int _argc792, V S_798, V _a795, V _a796, V _a797, V[] _rest793) => {
V nm_800 = default;
V k_801 = default;
V v_802 = default;
V shp_803 = default;
V n_804 = default;
V fl_805 = default;
V met_806 = default;
double SW_807 = 0;
double AW_808 = 0;
double Dp_809 = 0;
double ext_810 = 0;
double by_811 = 0;
V wing_812 = default;
V tuft_813 = default;
V anim_814 = default;
V pad_815 = default;
double DK_816 = 0;
double SH_817 = 0;
double top_818 = 0;
double bz0_819 = 0;
double bz1_820 = 0;
double cz1_821 = 0;
double fr_822 = 0;
double frC_823 = 0;
double bh_824 = 0;
V cols_825 = default;
double Wd_826 = 0;
V xs_827 = default;
V eL_828 = default;
V eR_829 = default;
V chaise_830 = default;
V seats_831 = default;
V parts_832 = default;
nm_800 = GetC(S_798, "nm", ref _ic[63]);
k_801 = GetC(S_798, "k", ref _ic[64]);
v_802 = GetC(S_798, "v", ref _ic[65]);
shp_803 = (GetC(S_798, "shape", ref _ic[66]) is var _t836 && Truthy(_t836) ? _t836 : ((V)((Truthy(((SEqS(v_802, "L") ? V.True : V.False) is var _t835 && Truthy(_t835) ? _t835 : InvokeC(NewRegExp(RX4, "l-shaped|sectional|banquette", ""), "test", ref _ic[69], nm_800))) ? "L" : (Truthy(((SEqS(v_802, "U") ? V.True : V.False) is var _t834 && Truthy(_t834) ? _t834 : InvokeC(NewRegExp(RX3, "horseshoe|u-shaped|booth", ""), "test", ref _ic[68], nm_800))) ? "U" : (Truthy(((SEqS(v_802, "pit") ? V.True : V.False) is var _t833 && Truthy(_t833) ? _t833 : InvokeC(NewRegExp(RX2, "pit sofa|curved|conversation", ""), "test", ref _ic[67], nm_800))) ? "pit" : ""))))));
n_804 = (GetC(S_798, "n", ref _ic[70]) is var _t837 && Truthy(_t837) ? _t837 : ((V)((SEqS(v_802, "1") ? 1D : (Truthy(InvokeC(NewRegExp(RX5, "two-seater|loveseat|2-seat|pair|bench", ""), "test", ref _ic[71], nm_800)) ? 2D : (SEqS(shp_803, "L") ? 4D : (Truthy(shp_803) ? 5D : 3D)))))));
if (SEqN(n_804, 1D)) {
shp_803 = ((V)(""));
}
if ((SEqS(shp_803, "L") && LtN(n_804, 3D))) {
n_804 = ((V)(3D));
}
if ((SEqS(shp_803, "U") && LtN(n_804, 4D))) {
n_804 = ((V)(4D));
}
fl_805 = (GetC(S_798, "float", ref _ic[72]) is var _t838 && Truthy(_t838) ? _t838 : InvokeC(NewRegExp(RX6, "levitat|floating|anti-grav|zero-g|hover", ""), "test", ref _ic[73], nm_800));
met_806 = Call(metal_33, V.Undef, k_801);
SW_807 = 58D;
AW_808 = (SEqN(n_804, 1D) ? 18D : 20D);
Dp_809 = 88D;
ext_810 = 62D;
by_811 = (9D + (Truthy(fl_805) ? 14D : 0D));
wing_812 = InvokeC(NewRegExp(RX7, "wingback|throne", ""), "test", ref _ic[74], nm_800);
tuft_813 = (((SEqS(k_801, "royal") || SEqS(k_801, "cot")) ? V.True : V.False) is var _t839 && Truthy(_t839) ? _t839 : InvokeC(NewRegExp(RX8, "tufted|chesterfield|wingback", ""), "test", ref _ic[75], nm_800));
anim_814 = (Truthy(fl_805) ? Call(bob_47, V.Undef, ((V)(5D)), ((V)(3.2))) : ((V)("")));
pad_815 = (Truthy(fl_805) ? Arr(((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0D))) : V.Null);
if (SEqS(shp_803, "pit")) {
return Call(pitSofa_57, V.Undef, S_798, n_804, fl_805, met_806, ((V)(by_811)), anim_814, pad_815);
}
DK_816 = 12D;
SH_817 = 15D;
top_818 = ((by_811 + DK_816) + SH_817);
bz0_819 = (((-Dp_809) / 2D) + 2D);
bz1_820 = (bz0_819 + 13D);
cz1_821 = (bz1_820 + 12D);
fr_822 = ((Dp_809 / 2D) - 3D);
frC_823 = (((Dp_809 / 2D) + ext_810) - 3D);
bh_824 = (Truthy(wing_812) ? 60D : (SEqS(k_801, "mod") ? 40D : 48D));
cols_825 = (SEqS(shp_803, "L") ? ((V)((ToNum(n_804) - 1D))) : (SEqS(shp_803, "U") ? ((V)((ToNum(n_804) - 2D))) : n_804));
Wd_826 = ((ToNum(cols_825) * SW_807) + (AW_808 * 2D));
xs_827 = Call(rep_39, V.Undef, cols_825, Fn((V _arrowThis847, int _argc840, V i_846, V _a843, V _a844, V _a845, V[] _rest841) => {
return ((V)(((((-Wd_826) / 2D) + AW_808) + (SW_807 * ToNum(Add(i_846, ((V)(0.5))))))));
}, 1, "", true));
eL_828 = ((SEqS(shp_803, "L") || SEqS(shp_803, "U")) ? V.True : V.False);
eR_829 = (SEqS(shp_803, "U") ? V.True : V.False);
chaise_830 = Fn((V _arrowThis855, int _argc848, V i_854, V _a851, V _a852, V _a853, V[] _rest849) => {
return ((eL_828 is var _t856 && !Truthy(_t856) ? _t856 : (SEqN(i_854, 0D) ? V.True : V.False)) is var _t858 && Truthy(_t858) ? _t858 : (eR_829 is var _t857 && !Truthy(_t857) ? _t857 : (SEqN(i_854, (ToNum(cols_825) - 1D)) ? V.True : V.False)));
}, 1, "", true);
seats_831 = Arr();
InvokeC(xs_827, "forEach", ref _ic[78], Fn((V _arrowThis867, int _argc859, V x_865, V i_866, V _a863, V _a864, V[] _rest860) => {
InvokeC(seats_831, "push", ref _ic[76], NewObj(3).Put("x", x_865).Put("z", ((V)(((cz1_821 + fr_822) / 2D)))).Put("h", ((V)((top_818 + 2D)))).V);
if (Truthy(Call(chaise_830, V.Undef, i_866))) {
InvokeC(seats_831, "push", ref _ic[77], NewObj(3).Put("x", x_865).Put("z", ((V)(((Dp_809 / 2D) + (ext_810 / 2D))))).Put("h", ((V)((top_818 + 2D)))).V);
}
return default;
}, 2, "", true));
parts_832 = Fn((V _arrowThis875, int _argc868, V P_874, V _a871, V _a872, V _a873, V[] _rest869) => {
V o_876 = default;
V bk_877 = default;
V fab_878 = default;
V fL_879 = default;
V fD_880 = default;
double xl_881 = 0;
double xr_882 = 0;
double ze_883 = 0;
V acc_884 = default;
V spans_885 = default;
V ma_886 = default;
double mb_887 = 0;
V on_888 = default;
V mdk_889 = default;
o_876 = Arr();
bk_877 = Arr();
fab_878 = GetC(P_874, "a", ref _ic[79]);
fL_879 = GetC(P_874, "aL", ref _ic[80]);
fD_880 = GetC(P_874, "aD", ref _ic[81]);
xl_881 = (((-Wd_826) / 2D) + AW_808);
xr_882 = ((Wd_826 / 2D) - AW_808);
ze_883 = (((Dp_809 / 2D) + ext_810) - 2D);
acc_884 = (SEqS(k_801, "royal") ? ((V)("#e9c66a")) : (SEqS(k_801, "junk") ? ((V)("#c9b48a")) : (SEqS(k_801, "mod") ? ((V)("#d9c7a4")) : Call(mix_22, V.Undef, (GetC(P_874, "b", ref _ic[82]) is var _t890 && Truthy(_t890) ? _t890 : ((V)("#e9d9b0"))), ((V)("#ffffff")), ((V)(0.35))))));
if (!(Truthy(fl_805))) {
double lx_891 = 0;
double lz_892 = 0;
V L_893 = default;
lx_891 = ((Wd_826 / 2D) - 7D);
lz_892 = ((Dp_809 / 2D) - 9D);
L_893 = Arr(Arr(((V)((-lx_891))), ((V)((-lz_892)))), Arr(((V)(lx_891)), ((V)((-lz_892)))), Arr(((V)((-lx_891))), ((V)(lz_892))), Arr(((V)(lx_891)), ((V)(lz_892))));
if (Truthy(eL_828)) {
InvokeC(L_893, "push", ref _ic[83], Arr(((V)((-lx_891))), ((V)((lz_892 + ext_810)))));
}
if (Truthy(eR_829)) {
InvokeC(L_893, "push", ref _ic[84], Arr(((V)(lx_891)), ((V)((lz_892 + ext_810)))));
}
if ((Wd_826 > 200D)) {
InvokeC(L_893, "push", ref _ic[85], Arr(((V)(0D)), ((V)((-lz_892)))), Arr(((V)(0D)), ((V)(lz_892))));
}
InvokeC(L_893, "forEach", ref _ic[87], Fn((V _arrowThis905, int _argc894, V _a896, V _a897, V _a898, V _a899, V[] _rest895) => {
V x_902 = default;
V z_904 = default;
{ V _t900 = ListOf(_a896);
{ V _t901 = GetIdx(_t900, 0D);
x_902 = _t901; }
{ V _t903 = GetIdx(_t900, 1D);
z_904 = _t903; }
}
return InvokeC(o_876, "push", ref _ic[86], (SEqS(k_801, "royal") ? Call(ball_15, V.Undef, x_902, ((V)(0D)), z_904, ((V)(4.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)) : Call(cyl_14, V.Undef, x_902, ((V)(0D)), z_904, ((V)(2.6)), ((V)((by_811 - 3D))), met_806, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.65))), Arr(((V)((by_811 - 3D))), ((V)(0D)), ((V)(1.1))))).V))));
}, 1, "", true));
} else {
InvokeC(o_876, "push", ref _ic[88], Call(cyl_14, V.Undef, ((V)(0D)), ((V)((by_811 - 7D))), ((V)(0D)), ((V)(((Wd_826 / 2D) - 16D))), ((V)(2D)), ((V)("#8fe8ff")), Call(em_25, V.Undef, NewObj(3).Put("rz", ((V)(((Dp_809 / 2D) - 14D)))).Put("op", ((V)(0.55))).Put("n", ((V)(20D))).V)));
}
spans_885 = Arr();
ma_886 = ((V)(xl_881));
mb_887 = xr_882;
if (Truthy(eL_828)) {
InvokeC(spans_885, "push", ref _ic[89], Arr(((V)(xl_881)), Add(GetIdx(xs_827, 0D), ((V)((SW_807 / 2D)))), ((V)(ze_883))));
ma_886 = Add(GetIdx(xs_827, 0D), ((V)((SW_807 / 2D))));
}
if (Truthy(eR_829)) {
InvokeC(spans_885, "push", ref _ic[90], Arr(((V)((ToNum(GetIdx(xs_827, (ToNum(cols_825) - 1D))) - (SW_807 / 2D)))), ((V)(xr_882)), ((V)(ze_883))));
mb_887 = (ToNum(GetIdx(xs_827, (ToNum(cols_825) - 1D))) - (SW_807 / 2D));
}
if (((mb_887 - ToNum(ma_886)) > 1D)) {
InvokeC(spans_885, "push", ref _ic[91], Arr(ma_886, ((V)(mb_887)), ((V)(((Dp_809 / 2D) - 2D)))));
}
on_888 = Fn((V _arrowThis915, int _argc906, V p_912, V S_913, V fn_914, V _a911, V[] _rest907) => {
Set(S_913, "par", p_912);
if (Truthy(fn_914)) {
Set(S_913, "fn", fn_914);
}
return S_913;
return default;
}, 3, "", true);
mdk_889 = V.Null;
InvokeC(spans_885, "forEach", ref _ic[93], Fn((V _arrowThis929, int _argc916, V _a918, V _a919, V _a920, V _a921, V[] _rest917) => {
V dk_930 = default;
V rl_931 = default;
V a_924 = default;
V b_926 = default;
V zf_928 = default;
{ V _t922 = ListOf(_a918);
{ V _t923 = GetIdx(_t922, 0D);
a_924 = _t923; }
{ V _t925 = GetIdx(_t922, 1D);
b_926 = _t925; }
{ V _t927 = GetIdx(_t922, 2D);
zf_928 = _t927; }
}
dk_930 = Call(box_12, V.Undef, ((V)((ToNum(Add(a_924, b_926)) / 2D))), ((V)(by_811)), ((V)((ToNum(Add(((V)(bz1_820)), zf_928)) / 2D))), ((V)((ToNum(b_926) - ToNum(a_924)))), ((V)(DK_816)), ((V)((ToNum(zf_928) - bz1_820))), fD_880, NewObj(4).Put("r", ((V)(3D))).Put("bev", ((V)(2D))).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V);
rl_931 = Call(box_12, V.Undef, ((V)((ToNum(Add(a_924, b_926)) / 2D))), ((V)((by_811 - 3D))), ((V)((ToNum(Add(((V)(bz0_819)), zf_928)) / 2D))), ((V)((ToNum(b_926) - ToNum(a_924)))), ((V)(3D)), ((V)((ToNum(zf_928) - bz0_819))), met_806, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V));
InvokeC(o_876, "push", ref _ic[92], rl_931, Call(on_888, V.Undef, rl_931, dk_930));
if (SEqN(zf_928, ((Dp_809 / 2D) - 2D))) {
mdk_889 = dk_930;
}
return default;
}, 1, "", true));
InvokeC(bk_877, "push", ref _ic[94], Call(slab_16, V.Undef, ((V)(0D)), ((V)(by_811)), ((V)(((bz0_819 + bz1_820) / 2D))), ((V)((xr_882 - xl_881))), ((V)((DK_816 + bh_824))), ((V)((bz1_820 - bz0_819))), fab_878, NewObj(4).Put("r", ((V)((SEqS(k_801, "mod") ? 6D : 10D)))).Put("rb", ((V)(0D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V));
InvokeC(xs_827, "forEach", ref _ic[99], Fn((V _arrowThis940, int _argc932, V x_938, V i_939, V _a936, V _a937, V[] _rest933) => {
V bc_941 = default;
double zf_942 = 0;
bc_941 = Call(backC_55, V.Undef, x_938, ((V)((by_811 + DK_816))), ((V)((((by_811 + DK_816) + bh_824) - 3D))), ((V)(bz1_820)), ((V)(cz1_821)), ((V)((SW_807 - 3D))), fL_879);
InvokeC(o_876, "push", ref _ic[95], bc_941);
if (Truthy(tuft_813)) {
InvokeC(Arr(((V)((-14D))), ((V)(0D)), ((V)(14D))), "forEach", ref _ic[97], Fn((V _arrowThis950, int _argc943, V t_949, V _a946, V _a947, V _a948, V[] _rest944) => {
return InvokeC(o_876, "push", ref _ic[96], Call(on_888, V.Undef, bc_941, Call(ball_15, V.Undef, Add(x_938, t_949), ((V)(((by_811 + DK_816) + ((bh_824 - 3D) * 0.62)))), ((V)((cz1_821 + 0.8))), ((V)(1.5)), (SEqS(k_801, "royal") ? GOLD_27 : Call(shade_21, V.Undef, fab_878, ((V)(0.68)))), Call(mt_34, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
}
zf_942 = (Truthy(Call(chaise_830, V.Undef, i_939)) ? frC_823 : fr_822);
InvokeC(o_876, "push", ref _ic[98], Call(seatC_54, V.Undef, x_938, ((V)((by_811 + DK_816))), ((V)(((cz1_821 + zf_942) / 2D))), ((V)((SW_807 - 3D))), ((V)(SH_817)), ((V)((zf_942 - cz1_821))), fL_879));
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[102], Fn((V _arrowThis958, int _argc951, V sg_957, V _a954, V _a955, V _a956, V[] _rest952) => {
V e_959 = default;
double z0_960 = 0;
double z1_961 = 0;
double x_962 = 0;
double ah_963 = 0;
V t_964 = default;
V ab_965 = default;
e_959 = (LtN(sg_957, 0D) ? eL_828 : eR_829);
z0_960 = bz0_819;
z1_961 = (Truthy(e_959) ? ze_883 : ((Dp_809 / 2D) - 2D));
x_962 = (ToNum(sg_957) * ((Wd_826 / 2D) - (AW_808 / 2D)));
ah_963 = (Truthy(wing_812) ? 40D : 32D);
t_964 = (LtN(sg_957, 0D) ? bk_877 : o_876);
ab_965 = Call(box_12, V.Undef, ((V)(x_962)), ((V)((by_811 - 3D))), ((V)(((z0_960 + z1_961) / 2D))), ((V)(AW_808)), ((V)((ah_963 - 4D))), ((V)((z1_961 - z0_960))), fab_878, NewObj(3).Put("r", ((V)(6D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V);
InvokeC(t_964, "push", ref _ic[100], ab_965, Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(x_962)), ((V)((by_811 + ah_963))))).Put("a", ((V)(((AW_808 / 2D) + 2D)))).Put("b", ((V)(7D))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)(z0_960)), ((V)(2.5)), ((V)(0.85))), Arr(((V)((z0_960 + 2.5))), ((V)(0D))), Arr(((V)((z1_961 - 2.5))), ((V)(0D))), Arr(((V)(z1_961)), ((V)(2.5)), ((V)(0.85))))).Put("col", fab_878).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(on_888, V.Undef, ab_965, Call(disc_19, V.Undef, ((V)(x_962)), ((V)((by_811 + (ah_963 * 0.45)))), ((V)((z1_961 + 0.2))), ((V)(((AW_808 / 2D) - 3D))), ((V)(1.4)), met_806, Call(mt_34, V.Undef)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))));
if (Truthy(wing_812)) {
InvokeC(t_964, "push", ref _ic[101], Call(slab_16, V.Undef, ((V)(x_962)), ((V)(((by_811 + ah_963) + 7D))), ((V)((bz0_819 + 9D))), ((V)(AW_808)), ((V)(26D)), ((V)(14D)), fab_878, NewObj(3).Put("r", ((V)(12D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V));
}
return default;
}, 1, "", true));
if (GeN(n_804, 2D)) {
InvokeC(o_876, "push", ref _ic[103], Call(throwP_56, V.Undef, ((V)(((ToNum(GetIdx(xs_827, 0D)) - (SW_807 / 2D)) + 15D))), ((V)((top_818 - 2D))), ((V)((cz1_821 + 5D))), ((V)((SEqS(k_801, "junk") ? 21D : 24D))), acc_884));
if (!SEqS(k_801, "junk")) {
InvokeC(o_876, "push", ref _ic[104], Call(throwP_56, V.Undef, ((V)((ToNum(Add(GetIdx(xs_827, (ToNum(cols_825) - 1D)), ((V)((SW_807 / 2D))))) - 15D))), ((V)((top_818 - 2D))), ((V)((cz1_821 + 5D))), ((V)(24D)), Call(shade_21, V.Undef, acc_884, ((V)(0.9)))));
}
}
if (((mb_887 - ToNum(ma_886)) > 1D)) {
V sx_966 = default;
sx_966 = Call(slabX_17, V.Undef, ((V)((ToNum(Add(ma_886, ((V)(mb_887)))) / 2D))), ((V)((by_811 + 1D))), ((V)(((Dp_809 / 2D) - 1.6))), ((V)((mb_887 - ToNum(ma_886)))), ((V)(2D)), ((V)(1.4)), met_806, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V));
InvokeC(o_876, "push", ref _ic[105], (Truthy(mdk_889) ? Call(on_888, V.Undef, mdk_889, sx_966, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))) : sx_966));
}
return NewObj(2).Put("o", o_876).Put("bk", bk_877).V;
return default;
}, 1, "", true);
return NewObj(8).Put("w", ((V)(Wd_826))).Put("d", ((V)((Dp_809 + (Truthy(eL_828) ? ext_810 : 0D))))).Put("act", ((V)("sit"))).Put("seats", seats_831).Put("anim", anim_814).Put("pad", pad_815).Put("layers", Arr(NewObj(2).Put("back", ((V)(1D))).Put("build", Fn((V _arrowThis974, int _argc967, V P_973, V _a970, V _a971, V _a972, V[] _rest968) => {
return GetC(Call(parts_832, V.Undef, P_973), "bk", ref _ic[106]);
}, 1, "build", true)).V)).Put("build", Fn((V _arrowThis982, int _argc975, V P_981, V _a978, V _a979, V _a980, V[] _rest976) => {
return GetC(Call(parts_832, V.Undef, P_981), "o", ref _ic[107]);
}, 1, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "luxSofa", Fn((V _arrowThis990, int _argc983, V S_989, V _a986, V _a987, V _a988, V[] _rest984) => {
V n_991 = default;
V st_992 = default;
V gold_993 = default;
V legc_994 = default;
double SW_995 = 0;
double AW_996 = 0;
double Dp_997 = 0;
double Wd_998 = 0;
double by_999 = 0;
V xs_1000 = default;
double ah_1001 = 0;
double bh_1002 = 0;
double bz_1003 = 0;
V brass_1004 = default;
double bf_1005 = 0;
double cz_1006 = 0;
double cd_1007 = 0;
double cf_1008 = 0;
double st0_1009 = 0;
n_991 = (GetC(S_989, "n", ref _ic[108]) is var _t1010 && Truthy(_t1010) ? _t1010 : ((V)(3D)));
st_992 = (GetC(S_989, "st", ref _ic[109]) is var _t1011 && Truthy(_t1011) ? _t1011 : ((V)("chester")));
gold_993 = (!(!(Truthy(GetC(S_989, "gold", ref _ic[110])))) ? V.True : V.False);
legc_994 = (Truthy(gold_993) ? GOLD_27 : (GetC(S_989, "wood", ref _ic[111]) is var _t1012 && Truthy(_t1012) ? _t1012 : ((V)("#4a2c1a"))));
SW_995 = 56D;
AW_996 = 24D;
Dp_997 = 88D;
Wd_998 = ((ToNum(n_991) * SW_995) + (AW_996 * 2D));
by_999 = 16D;
xs_1000 = Call(rep_39, V.Undef, n_991, Fn((V _arrowThis1020, int _argc1013, V i_1019, V _a1016, V _a1017, V _a1018, V[] _rest1014) => {
return ((V)(((((-Wd_998) / 2D) + AW_996) + (SW_995 * ToNum(Add(i_1019, ((V)(0.5))))))));
}, 1, "", true));
ah_1001 = (SEqS(st_992, "chester") ? 40D : 30D);
bh_1002 = (SEqS(st_992, "chester") ? 40D : 54D);
bz_1003 = (((-Dp_997) / 2D) + 9D);
brass_1004 = (gold_993 is var _t1021 && Truthy(_t1021) ? _t1021 : GetC(S_989, "brass", ref _ic[112]));
bf_1005 = (SEqS(st_992, "chester") ? (bz_1003 + 8D) : (bz_1003 + 13D));
cz_1006 = (((bf_1005 + (Dp_997 / 2D)) - 4D) / 2D);
cd_1007 = (((Dp_997 / 2D) - 4D) - bf_1005);
cf_1008 = (cz_1006 + (cd_1007 / 2D));
st0_1009 = (by_999 + 30D);
return NewObj(5).Put("w", ((V)((Wd_998 + 8D)))).Put("d", ((V)(Dp_997))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_1000, "map", ref _ic[113], Fn((V _arrowThis1029, int _argc1022, V x_1028, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
return NewObj(3).Put("x", x_1028).Put("z", ((V)(cz_1006))).Put("h", ((V)((st0_1009 + 1D)))).V;
}, 1, "", true))).Put("build", Fn((V _arrowThis1037, int _argc1030, V P_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
V o_1038 = default;
V fab_1039 = default;
V fL_1040 = default;
V fD_1041 = default;
V pip_1042 = default;
V plc_1043 = default;
V lm_1044 = default;
V pil_1045 = default;
V thr_1046 = default;
o_1038 = Arr();
fab_1039 = GetC(P_1036, "a", ref _ic[114]);
fL_1040 = Call(shade_21, V.Undef, fab_1039, ((V)(1.07)));
fD_1041 = Call(shade_21, V.Undef, fab_1039, ((V)(0.82)));
pip_1042 = (Truthy(brass_1004) ? GOLD_27 : Call(shade_21, V.Undef, fab_1039, ((V)(0.68))));
plc_1043 = GetC(S_989, "plinth", ref _ic[115]);
lm_1044 = (Truthy(gold_993) ? Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V) : NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("mat", ((V)("wood"))).V);
pil_1045 = (GetC(S_989, "pil", ref _ic[116]) is var _t1047 && Truthy(_t1047) ? _t1047 : ((V)((Truthy(InvokeC(NewRegExp(RX9, "^#(e|f|d)", "i"), "test", ref _ic[117], fab_1039)) ? "#8a6a48" : "#e9d9b0"))));
thr_1046 = ((V)((Truthy(InvokeC(NewRegExp(RX10, "^#(e|f)", "i"), "test", ref _ic[118], fab_1039)) ? "#6b4426" : "#efe4cc")));
if (Truthy(plc_1043)) {
V R_1048 = default;
InvokeC(o_1038, "push", ref _ic[119], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_998 - 8D))), ((V)((by_999 - 2D))), ((V)((Dp_997 - 10D))), plc_1043, NewObj(2).Put("r", ((V)(3D))).Put("mat", ((V)("cer"))).V), Call(box_12, V.Undef, ((V)(0D)), ((V)((by_999 - 2.4))), ((V)(0D)), ((V)((Wd_998 - 7D))), ((V)(1.2)), ((V)((Dp_997 - 9D))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)));
R_1048 = Call(rng_50, V.Undef, GetC(S_989, "nm", ref _ic[120]));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis1055, int _argc1049, V _a1051, V _a1052, V _a1053, V _a1054, V[] _rest1050) => {
return InvokeC(o_1038, "push", ref _ic[121], Call(box_12, V.Undef, ((V)(((ToNum(Call(R_1048, V.Undef)) - 0.5) * (Wd_998 - 30D)))), ((V)(((by_999 - 6D) - (ToNum(Call(R_1048, V.Undef)) * 6D)))), ((V)(((Dp_997 / 2D) - 4.9))), ((V)((18D + (ToNum(Call(R_1048, V.Undef)) * 20D)))), ((V)(0.6)), ((V)(0.2)), ((V)("#c9b98a")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}, 0, "", true));
} else {
double lx_1056 = 0;
double lz_1057 = 0;
V L_1058 = default;
double nb_1059 = 0;
lx_1056 = ((Wd_998 / 2D) - 9D);
lz_1057 = ((Dp_997 / 2D) - 11D);
L_1058 = Arr(Arr(((V)((-lx_1056))), ((V)((-lz_1057)))), Arr(((V)(lx_1056)), ((V)((-lz_1057)))), Arr(((V)((-lx_1056))), ((V)(lz_1057))), Arr(((V)(lx_1056)), ((V)(lz_1057))));
if (GeN(n_991, 4D)) {
InvokeC(L_1058, "push", ref _ic[122], Arr(((V)(0D)), ((V)(lz_1057))), Arr(((V)(0D)), ((V)((-lz_1057)))));
}
InvokeC(L_1058, "forEach", ref _ic[124], Fn((V _arrowThis1071, int _argc1060, V _a1062, V _a1063, V _a1064, V _a1065, V[] _rest1061) => {
V x_1068 = default;
V z_1070 = default;
{ V _t1066 = ListOf(_a1062);
{ V _t1067 = GetIdx(_t1066, 0D);
x_1068 = _t1067; }
{ V _t1069 = GetIdx(_t1066, 1D);
z_1070 = _t1069; }
}
return InvokeC(o_1038, "push", ref _ic[123], Call(ball_15, V.Undef, x_1068, ((V)(2.4)), z_1070, ((V)(3.6)), legc_994, (Truthy(gold_993) ? Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V) : NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("mat", ((V)("wood"))).V)), Call(cyl_14, V.Undef, x_1068, ((V)(4D)), z_1070, ((V)(3D)), ((V)((by_999 - 8D))), legc_994, Object_assign(NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(((by_999 - 8D) * 0.5))), ((V)(0D)), ((V)(1.15))), Arr(((V)((by_999 - 8D))), ((V)(0D)), ((V)(0.8))))).V, (Truthy(gold_993) ? NewObj(1).Put("mat", ((V)("metal"))).V : NewObj(1).Put("mat", ((V)("wood"))).V))), Call(cyl_14, V.Undef, x_1068, ((V)(0D)), z_1070, ((V)(2.6)), ((V)(1.4)), (Truthy(brass_1004) ? GOLD_27 : ((V)("#2a1a10"))), Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 1, "", true));
InvokeC(o_1038, "push", ref _ic[125], Call(box_12, V.Undef, ((V)(0D)), ((V)((by_999 - 6D))), ((V)(0D)), ((V)((Wd_998 - 6D))), ((V)(5D)), ((V)((Dp_997 - 8D))), legc_994, (Truthy(gold_993) ? Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(3D))).V) : NewObj(2).Put("r", ((V)(3D))).Put("mat", ((V)("wood"))).V)));
nb_1059 = System.Math.Floor(((Wd_998 - 16D) / 7D));
Call(rep_39, V.Undef, ((V)(nb_1059)), Fn((V _arrowThis1079, int _argc1072, V i_1078, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
return InvokeC(o_1038, "push", ref _ic[126], Call(ball_15, V.Undef, ((V)(((((-Wd_998) / 2D) + 8D) + ((ToNum(Add(i_1078, ((V)(0.5)))) * (Wd_998 - 16D)) / nb_1059)))), ((V)((by_999 - 4.8))), ((V)(((Dp_997 / 2D) - 3.6))), ((V)(1.3)), (Truthy(gold_993) ? GOLD_27 : Call(shade_21, V.Undef, legc_994, ((V)(1.25)))), Object_assign(NewObj(2).Put("sz", ((V)(0.6))).Put("noOut", ((V)(1D))).V, lm_1044)));
}, 1, "", true));
InvokeC(o_1038, "push", ref _ic[127], Call(ball_15, V.Undef, ((V)(0D)), ((V)((by_999 - 5D))), ((V)(((Dp_997 / 2D) - 3.2))), ((V)(4.2)), (Truthy(gold_993) ? GOLD_27 : Call(shade_21, V.Undef, legc_994, ((V)(1.2)))), Object_assign(NewObj(2).Put("sy", ((V)(0.7))).Put("sz", ((V)(0.5))).V, lm_1044)));
if (Truthy(gold_993)) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[129], Fn((V _arrowThis1087, int _argc1080, V sg_1086, V _a1083, V _a1084, V _a1085, V[] _rest1081) => {
return InvokeC(o_1038, "push", ref _ic[128], Call(ball_15, V.Undef, ((V)((ToNum(sg_1086) * 14D))), ((V)((by_999 - 5D))), ((V)(((Dp_997 / 2D) - 3.4))), ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(4).Put("sy", ((V)(0.6))).Put("sz", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
}, 1, "", true));
}
}
InvokeC(o_1038, "push", ref _ic[130], Call(box_12, V.Undef, ((V)(0D)), ((V)(by_999)), ((V)((((bf_1005 + (Dp_997 / 2D)) - 3D) / 2D))), ((V)((Wd_998 - (AW_996 * 2D)))), ((V)(16D)), ((V)((((Dp_997 / 2D) - 3D) - bf_1005))), fD_1041, NewObj(3).Put("r", ((V)(4D))).Put("bev", ((V)(3D))).Put("mat", ((V)("fab"))).V), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((by_999 + 0.6))), ((V)(((Dp_997 / 2D) - 2.6))), ((V)((Wd_998 - 10D))), ((V)(1.6)), ((V)(1.6)), pip_1042, (Truthy(brass_1004) ? Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V) : NewObj(2).Put("r", ((V)(0.8))).Put("mat", ((V)("fab"))).V)));
if (Truthy(brass_1004)) {
double nn_1088 = 0;
nn_1088 = System.Math.Floor(((Wd_998 - 20D) / 5D));
Call(rep_39, V.Undef, ((V)(nn_1088)), Fn((V _arrowThis1096, int _argc1089, V i_1095, V _a1092, V _a1093, V _a1094, V[] _rest1090) => {
return InvokeC(o_1038, "push", ref _ic[131], Call(ball_15, V.Undef, ((V)(((((-Wd_998) / 2D) + 10D) + ((ToNum(Add(i_1095, ((V)(0.5)))) * (Wd_998 - 20D)) / nn_1088)))), ((V)((by_999 + 4D))), ((V)(((Dp_997 / 2D) - 2D))), ((V)(0.95)), GOLD_27, Call(mt_34, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
}
InvokeC(xs_1000, "forEach", ref _ic[136], Fn((V _arrowThis1104, int _argc1097, V x_1103, V _a1100, V _a1101, V _a1102, V[] _rest1098) => {
InvokeC(o_1038, "push", ref _ic[132], Call(seatC_54, V.Undef, x_1103, ((V)((by_999 + 16D))), ((V)(cz_1006)), ((V)((SW_995 - 3D))), ((V)(14D)), ((V)(cd_1007)), fL_1040));
InvokeC(Arr(((V)((by_999 + 17D))), ((V)((by_999 + 28.2)))), "forEach", ref _ic[134], Fn((V _arrowThis1112, int _argc1105, V y_1111, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
return InvokeC(o_1038, "push", ref _ic[133], Call(slabX_17, V.Undef, x_1103, y_1111, ((V)((cf_1008 + 0.2))), ((V)((SW_995 - 9D))), ((V)(1.1)), ((V)(1.1)), pip_1042, (Truthy(brass_1004) ? Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("noOut", ((V)(1D))).V) : NewObj(3).Put("r", ((V)(0.5))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
if (SEqS(st_992, "chester")) {
InvokeC(o_1038, "push", ref _ic[135], Call(ball_15, V.Undef, x_1103, ((V)((st0_1009 + 0.6))), ((V)((cz_1006 + 2D))), ((V)(1.6)), (Truthy(brass_1004) ? GOLD_27 : Call(shade_21, V.Undef, fab_1039, ((V)(0.6)))), Call(mt_34, V.Undef, NewObj(4).Put("sy", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V)));
}
return default;
}, 1, "", true));
InvokeC(o_1038, "push", ref _ic[137], Call(slab_16, V.Undef, ((V)(0D)), ((V)(by_999)), ((V)(bz_1003)), ((V)((Wd_998 - (AW_996 * 2D)))), ((V)((12D + bh_1002))), ((V)(16D)), fab_1039, NewObj(4).Put("r", ((V)((SEqS(st_992, "chester") ? 6D : 14D)))).Put("rb", ((V)(0D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V));
if (SEqS(st_992, "chester")) {
double rows_1113 = 0;
double cols_1114 = 0;
rows_1113 = 3D;
cols_1114 = ((ToNum(n_991) * 3D) + 1D);
Call(rep_39, V.Undef, ((V)(rows_1113)), Fn((V _arrowThis1122, int _argc1115, V j_1121, V _a1118, V _a1119, V _a1120, V[] _rest1116) => {
return Call(rep_39, V.Undef, ((V)((cols_1114 - (ToNum(j_1121) % 2D)))), Fn((V _arrowThis1130, int _argc1123, V i_1129, V _a1126, V _a1127, V _a1128, V[] _rest1124) => {
double x_1131 = 0;
double y_1132 = 0;
x_1131 = ((((-Wd_998) / 2D) + AW_996) + (((Wd_998 - (AW_996 * 2D)) * ToNum(Add(i_1129, ((V)((NumTruthy((ToNum(j_1121) % 2D)) ? 1D : 0.5)))))) / cols_1114));
y_1132 = ((by_999 + 34D) + (ToNum(j_1121) * 9D));
InvokeC(o_1038, "push", ref _ic[138], Call(ball_15, V.Undef, ((V)(x_1131)), ((V)(y_1132)), ((V)((bz_1003 + 8.1))), ((V)(3.6)), Call(shade_21, V.Undef, fab_1039, ((V)(0.8))), NewObj(5).Put("sz", ((V)(0.22))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).Put("shine", ((V)(0D))).V), Call(ball_15, V.Undef, ((V)(x_1131)), ((V)(y_1132)), ((V)((bz_1003 + 8.7))), ((V)(1.8)), (Truthy(brass_1004) ? GOLD_27 : Call(shade_21, V.Undef, fab_1039, ((V)(0.58)))), Call(mt_34, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(o_1038, "push", ref _ic[139], Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((bz_1003 + 2D))), ((V)(((by_999 + 12D) + bh_1002))))).Put("a", ((V)(9D))).Put("b", ((V)(6D))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)(((((-Wd_998) / 2D) + AW_996) - 2D))), ((V)(2.5)), ((V)(0.85))), Arr(((V)(((((-Wd_998) / 2D) + AW_996) + 1D))), ((V)(0D))), Arr(((V)((((Wd_998 / 2D) - AW_996) - 1D))), ((V)(0D))), Arr(((V)((((Wd_998 / 2D) - AW_996) + 2D))), ((V)(2.5)), ((V)(0.85))))).Put("col", fab_1039).Put("soft", ((V)(1D))).V), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((((by_999 + 12D) + bh_1002) - 5.4))), ((V)((bz_1003 + 9.4))), ((V)(((Wd_998 - (AW_996 * 2D)) - 2D))), ((V)(1.4)), ((V)(1.2)), pip_1042, (Truthy(brass_1004) ? Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V) : NewObj(2).Put("r", ((V)(0.6))).Put("mat", ((V)("fab"))).V)));
if (Truthy(gold_993)) {
InvokeC(o_1038, "push", ref _ic[140], Call(ball_15, V.Undef, ((V)(0D)), ((V)((((by_999 + 12D) + bh_1002) + 6D))), ((V)((bz_1003 + 2D))), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, NewObj(4).Put("sy", ((V)(0.8))).Put("sz", ((V)(0.5))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)));
}
} else {
InvokeC(xs_1000, "forEach", ref _ic[143], Fn((V _arrowThis1140, int _argc1133, V x_1139, V _a1136, V _a1137, V _a1138, V[] _rest1134) => {
return InvokeC(Arr(((V)((-1D))), ((V)(0D)), ((V)(1D))), "forEach", ref _ic[142], Fn((V _arrowThis1148, int _argc1141, V t_1147, V _a1144, V _a1145, V _a1146, V[] _rest1142) => {
return InvokeC(o_1038, "push", ref _ic[141], Call(pillowZ_20, V.Undef, Add(x_1139, ((V)((ToNum(t_1147) * 17D)))), ((V)((by_999 + 16D))), ((V)((bz_1003 + 9D))), ((V)(16D)), ((V)((bh_1002 - 6D))), ((V)(8D)), (Truthy(t_1147) ? fab_1039 : fL_1040)));
}, 1, "", true));
}, 1, "", true));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[150], Fn((V _arrowThis1156, int _argc1149, V sg_1155, V _a1152, V _a1153, V _a1154, V[] _rest1150) => {
double x_1157 = 0;
double z0_1158 = 0;
double z1_1159 = 0;
double xr_1160 = 0;
double bx_1161 = 0;
double bc_1162 = 0;
double zA_1163 = 0;
double zB_1164 = 0;
x_1157 = (ToNum(sg_1155) * ((Wd_998 / 2D) - (AW_996 / 2D)));
z0_1158 = (((-Dp_997) / 2D) + 3D);
z1_1159 = ((Dp_997 / 2D) - 3D);
xr_1160 = (x_1157 + (ToNum(sg_1155) * 2D));
InvokeC(o_1038, "push", ref _ic[144], Call(box_12, V.Undef, ((V)(x_1157)), ((V)(by_999)), ((V)(((z0_1158 + z1_1159) / 2D))), ((V)(AW_996)), ((V)(ah_1001)), ((V)((z1_1159 - z0_1158))), fab_1039, NewObj(3).Put("r", ((V)(6D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(xr_1160)), ((V)((by_999 + ah_1001))))).Put("a", ((V)(((AW_996 / 2D) + 4D)))).Put("b", ((V)(8D))).Put("n", ((V)(16D))).Put("rings", Arr(Arr(((V)(z0_1158)), ((V)(2.5)), ((V)(0.85))), Arr(((V)((z0_1158 + 2.5))), ((V)(0D))), Arr(((V)((z1_1159 - 2.5))), ((V)(0D))), Arr(((V)(z1_1159)), ((V)(2.5)), ((V)(0.85))))).Put("col", fab_1039).Put("soft", ((V)(1D))).V));
InvokeC(o_1038, "push", ref _ic[145], Call(box_12, V.Undef, ((V)(x_1157)), ((V)((by_999 + 2D))), ((V)((z1_1159 + 0.1))), ((V)((AW_996 - 7D))), ((V)((ah_1001 - 8D))), ((V)(1D)), Call(shade_21, V.Undef, fab_1039, ((V)(0.92))), NewObj(3).Put("r", ((V)(3D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(disc_19, V.Undef, ((V)(xr_1160)), ((V)((by_999 + ah_1001))), ((V)((z1_1159 + 0.3))), ((V)(((AW_996 / 2D) + 1D))), ((V)(1.2)), Call(shade_21, V.Undef, fab_1039, ((V)(0.9))), NewObj(1).Put("mat", ((V)("fab"))).V));
InvokeC(o_1038, "push", ref _ic[146], Call(solid_11, V.Undef, Object_assign(NewObj(12).Put("ax", ((V)("z"))).Put("sh", ((V)("arc"))).Put("c", Arr(((V)(xr_1160)), ((V)((by_999 + ah_1001))))).Put("a", ((V)(((AW_996 / 2D) + 1.6)))).Put("b", ((V)(8.6))).Put("th", ((V)(1D))).Put("a0", ((V)(0D))).Put("a1", ((V)((2D * PI_31)))).Put("n", ((V)(18D))).Put("rings", Arr(Arr(((V)((z1_1159 + 0.9))), ((V)(0D))), Arr(((V)((z1_1159 + 1.7))), ((V)(0D))))).Put("col", pip_1042).Put("noOut", ((V)(1D))).V, (Truthy(brass_1004) ? NewObj(1).Put("mat", ((V)("metal"))).V : NewObj(1).Put("mat", ((V)("fab"))).V))));
InvokeC(o_1038, "push", ref _ic[147], Call(ball_15, V.Undef, ((V)(xr_1160)), ((V)((by_999 + ah_1001))), ((V)((z1_1159 + 1.6))), ((V)(2.8)), (Truthy(gold_993) ? GOLD_27 : Call(shade_21, V.Undef, fab_1039, ((V)(0.75)))), Object_assign(NewObj(1).Put("sz", ((V)(0.5))).V, (Truthy(gold_993) ? Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V) : NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("mat", ((V)("fab"))).V))));
if (Truthy(brass_1004)) {
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis1172, int _argc1165, V i_1171, V _a1168, V _a1169, V _a1170, V[] _rest1166) => {
return InvokeC(o_1038, "push", ref _ic[148], Call(ball_15, V.Undef, ((V)(x_1157)), ((V)(((by_999 + 4D) + ((ToNum(i_1171) * (ah_1001 - 12D)) / 5D)))), ((V)((z1_1159 + 0.8))), ((V)(1.1)), GOLD_27, Call(mt_34, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
}
bx_1161 = (ToNum(sg_1155) * (((Wd_998 / 2D) - AW_996) - 7.5));
bc_1162 = (st0_1009 + 6.6);
zA_1163 = (bf_1005 + 4D);
zB_1164 = ((Dp_997 / 2D) - 10D);
InvokeC(o_1038, "push", ref _ic[149], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(bx_1161)), ((V)(bc_1162)))).Put("a", ((V)(7D))).Put("b", ((V)(7D))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)(zA_1163)), ((V)(0D)), ((V)(0.72))), Arr(((V)((zA_1163 + 1.6))), ((V)(0D)), ((V)(1D))), Arr(((V)((zB_1164 - 1.6))), ((V)(0D)), ((V)(1D))), Arr(((V)(zB_1164)), ((V)(0D)), ((V)(0.72))))).Put("col", Call(shade_21, V.Undef, fab_1039, ((V)(1.14)))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(disc_19, V.Undef, ((V)(bx_1161)), ((V)(bc_1162)), ((V)(zB_1164)), ((V)(4.8)), ((V)(0.5)), pip_1042, (Truthy(brass_1004) ? Call(mt_34, V.Undef) : NewObj(1).Put("mat", ((V)("fab"))).V)), Call(ball_15, V.Undef, ((V)(bx_1161)), ((V)((bc_1162 - 1.6))), ((V)((zB_1164 + 0.4))), ((V)(1.6)), (Truthy(brass_1004) ? GOLD_27 : pip_1042), Call(mt_34, V.Undef, NewObj(3).Put("sz", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[154], Fn((V _arrowThis1180, int _argc1173, V sg_1179, V _a1176, V _a1177, V _a1178, V[] _rest1174) => {
double px_1181 = 0;
V pc_1182 = default;
px_1181 = (ToNum(sg_1179) * (((Wd_998 / 2D) - AW_996) - 31D));
pc_1182 = (LtN(sg_1179, 0D) ? pil_1045 : Call(shade_21, V.Undef, pil_1045, ((V)(0.88))));
InvokeC(o_1038, "push", ref _ic[151], Call(throwP_56, V.Undef, ((V)(px_1181)), ((V)((st0_1009 - 1.6))), ((V)((bf_1005 + 5.6))), ((V)(26D)), pc_1182), Call(slabX_17, V.Undef, ((V)(px_1181)), ((V)((st0_1009 + 23.4))), ((V)((bf_1005 + 7.2))), ((V)(22D)), ((V)(1D)), ((V)(1D)), Call(shade_21, V.Undef, pc_1182, ((V)(0.7))), NewObj(3).Put("r", ((V)(0.5))).Put("noOut", ((V)(1D))).Put("mat", ((V)("fab"))).V));
InvokeC(Arr(((V)((-12D))), ((V)(12D))), "forEach", ref _ic[153], Fn((V _arrowThis1190, int _argc1183, V t_1189, V _a1186, V _a1187, V _a1188, V[] _rest1184) => {
return InvokeC(o_1038, "push", ref _ic[152], Call(ball_15, V.Undef, Add(((V)(px_1181)), t_1189), ((V)((st0_1009 + 22D))), ((V)((bf_1005 + 6D))), ((V)(1.6)), (Truthy(brass_1004) ? GOLD_27 : Call(shade_21, V.Undef, pc_1182, ((V)(0.7)))), NewObj(3).Put("sy", ((V)(1.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 1, "", true));
return default;
}, 1, "", true));
if (GeN(n_991, 3D)) {
V lc_1191 = default;
lc_1191 = (Truthy(GetC(S_989, "pil", ref _ic[156])) ? Call(shade_21, V.Undef, GetC(S_989, "pil", ref _ic[155]), ((V)(1.1))) : Call(shade_21, V.Undef, fab_1039, ((V)(1.18))));
InvokeC(o_1038, "push", ref _ic[157], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("rr"))).Put("c", Arr(((V)(0D)), ((V)((st0_1009 + 6.6))))).Put("a", ((V)(18D))).Put("b", ((V)(8D))).Put("r", ((V)(7D))).Put("rings", Arr(Arr(((V)((bf_1005 + 1D))), ((V)(3D)), ((V)(0.82))), Arr(((V)((bf_1005 + 3D))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((bf_1005 + 5D))), ((V)(0D)), ((V)(1D))), Arr(((V)((bf_1005 + 7D))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((bf_1005 + 9D))), ((V)(3D)), ((V)(0.82))))).Put("col", lc_1191).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((st0_1009 + 6D))), ((V)((bf_1005 + 9.2))), ((V)(30D)), ((V)(1.2)), ((V)(0.5)), pip_1042, (Truthy(brass_1004) ? Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).V) : NewObj(3).Put("r", ((V)(0.4))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V)));
}
{
double x_1192 = 0;
double tz_1193 = 0;
x_1192 = ((-((Wd_998 / 2D) - (AW_996 / 2D))) - 2D);
tz_1193 = 2D;
InvokeC(o_1038, "push", ref _ic[158], Call(box_12, V.Undef, ((V)(x_1192)), ((V)(((by_999 + ah_1001) + 5.6))), ((V)(tz_1193)), ((V)((AW_996 + 6D))), ((V)(3.2)), ((V)(30D)), thr_1046, NewObj(4).Put("r", ((V)(1.6))).Put("bev", ((V)(1.4))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(box_12, V.Undef, ((V)((((-Wd_998) / 2D) - 2.6))), ((V)(((by_999 + ah_1001) - 16D))), ((V)(tz_1193)), ((V)(2.6)), ((V)(24D)), ((V)(30D)), thr_1046, NewObj(3).Put("r", ((V)(1.2))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V));
InvokeC(Arr(((V)((-9D))), ((V)(9D))), "forEach", ref _ic[160], Fn((V _arrowThis1201, int _argc1194, V dz_1200, V _a1197, V _a1198, V _a1199, V[] _rest1195) => {
return InvokeC(o_1038, "push", ref _ic[159], Call(box_12, V.Undef, ((V)(x_1192)), ((V)(((by_999 + ah_1001) + 8.9))), Add(((V)(tz_1193)), dz_1200), ((V)((AW_996 + 6.4))), ((V)(0.3)), ((V)(3D)), pil_1045, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(box_12, V.Undef, ((V)((((-Wd_998) / 2D) - 4D))), ((V)(((by_999 + ah_1001) - 16D))), Add(((V)(tz_1193)), dz_1200), ((V)(0.3)), ((V)(24.4)), ((V)(3D)), pil_1045, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis1209, int _argc1202, V i_1208, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
return InvokeC(o_1038, "push", ref _ic[161], Call(box_12, V.Undef, ((V)((((-Wd_998) / 2D) - 2.6))), ((V)(((by_999 + ah_1001) - 20D))), ((V)(((tz_1193 - 13D) + (ToNum(i_1208) * 3.7)))), ((V)(1D)), ((V)(4D)), ((V)(1D)), Call(shade_21, V.Undef, thr_1046, ((V)(0.9))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
}
return o_1038;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "", true));
POP_58 = Arr(((V)("#fff6dc")), ((V)("#fbeab8")), ((V)("#fffaf0")), ((V)("#f6dc94")));
kern_59 = FnTup((V _arrowThis1221, int _argc1210, V x_1216, V y_1217, V z_1218, V s_1219, V[] _rest1211) => {
V i_1220 = default;
i_1220 = (_argc1210 > 4 ? _rest1211[0] : V.Undef);
return new Tup(Call(ball_15, V.Undef, x_1216, y_1217, z_1218, ((V)((1.8 * ToNum(s_1219)))), GetIdx(POP_58, (ToNum(i_1220) % 4D)), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(7D))).Put("shine", ((V)(0D))).V), Call(ball_15, V.Undef, Add(x_1216, ((V)(((1.15 * ToNum(s_1219)) * FdLibm.Cos(ToNum(i_1220)))))), Add(y_1217, ((V)((0.9 * ToNum(s_1219))))), Add(z_1218, ((V)(((1.15 * ToNum(s_1219)) * FdLibm.Sin(ToNum(i_1220)))))), ((V)((1.35 * ToNum(s_1219)))), GetIdx(POP_58, (ToNum(Add(i_1220, ((V)(1D)))) % 4D)), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("shine", ((V)(0D))).V));
}, 5, "", true);
heap_60 = Fn((V _arrowThis1238, int _argc1222, V o_1228, V x_1229, V y_1230, V z_1231, V[] _rest1223) => {
V R_1239 = default;
V rx_1232 = default;
V rz_1233 = default;
V h_1234 = default;
V n_1235 = default;
V seed_1236 = default;
V s_1237 = default;
rx_1232 = (_argc1222 > 4 ? _rest1223[0] : V.Undef);
rz_1233 = (_argc1222 > 5 ? _rest1223[1] : V.Undef);
h_1234 = (_argc1222 > 6 ? _rest1223[2] : V.Undef);
n_1235 = (_argc1222 > 7 ? _rest1223[3] : V.Undef);
seed_1236 = (_argc1222 > 8 ? _rest1223[4] : V.Undef);
s_1237 = (_argc1222 > 9 ? _rest1223[5] : V.Undef);
R_1239 = Call(rng_50, V.Undef, seed_1236);
InvokeC(o_1228, "push", ref _ic[162], Call(ball_15, V.Undef, x_1229, ((V)((ToNum(y_1230) - ToNum(h_1234)))), z_1231, rx_1232, ((V)("#f8e8b8")), NewObj(5).Put("sz", ((V)((ToNum(rz_1233) / ToNum(rx_1232))))).Put("sy", ((V)((ToNum(h_1234) / ToNum(rx_1232))))).Put("k", ((V)(4D))).Put("n", ((V)(14D))).Put("shine", ((V)(0D))).V));
Call(rep_39, V.Undef, n_1235, Fn((V _arrowThis1247, int _argc1240, V i_1246, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
double a_1248 = 0;
double t_1249 = 0;
a_1248 = ((ToNum(Call(R_1239, V.Undef)) * 2D) * PI_31);
t_1249 = (System.Math.Sqrt(ToNum(Call(R_1239, V.Undef))) * 0.9);
InvokeSpread(o_1228, "push", new ArrBuilder().Spread(Call(kern_59, V.Undef, Add(x_1229, ((V)(((ToNum(rx_1232) * t_1249) * FdLibm.Cos(a_1248))))), ((V)((ToNum(Add(y_1230, ((V)((ToNum(h_1234) * System.Math.Sqrt((1D - (t_1249 * t_1249)))))))) - (1.6 * ToNum((s_1237 is var _t1250 && Truthy(_t1250) ? _t1250 : ((V)(1D)))))))), Add(z_1231, ((V)(((ToNum(rz_1233) * t_1249) * FdLibm.Sin(a_1248))))), (s_1237 is var _t1251 && Truthy(_t1251) ? _t1251 : ((V)(1D))), i_1246)).V);
return default;
}, 1, "", true));
return default;
}, 10, "", true);
plateF_61 = Fn((V _arrowThis1264, int _argc1252, V x_1258, V y_1259, V z_1260, V r_1261, V[] _rest1253) => {
V col_1262 = default;
V o_1263 = default;
col_1262 = (_argc1252 > 4 ? _rest1253[0] : V.Undef);
o_1263 = (_argc1252 > 5 ? _rest1253[1] : V.Undef);
return Call(cyl_14, V.Undef, x_1258, y_1259, z_1260, r_1261, ((V)(2.2)), (col_1262 is var _t1265 && Truthy(_t1265) ? _t1265 : ((V)("#fbf8f2"))), Object_assign(NewObj(3).Put("n", ((V)(22D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(0.9)), ((V)(0D)), ((V)(0.64))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.2)), ((V)(0D)), ((V)(1D))))).V, (o_1263 is var _t1266 && Truthy(_t1266) ? _t1266 : NewObj(0).V)));
}, 6, "", true);
SPR_62 = Arr(((V)("#ff6ad5")), ((V)("#ffd66b")), ((V)("#6ac8ff")), ((V)("#a6f06a")), ((V)("#ffffff")), ((V)("#ff9d4a")));
sprinkles_63 = Fn((V _arrowThis1280, int _argc1267, V o_1273, V x_1274, V y_1275, V z_1276, V[] _rest1268) => {
V R_1281 = default;
V r_1277 = default;
V n_1278 = default;
V seed_1279 = default;
r_1277 = (_argc1267 > 4 ? _rest1268[0] : V.Undef);
n_1278 = (_argc1267 > 5 ? _rest1268[1] : V.Undef);
seed_1279 = (_argc1267 > 6 ? _rest1268[2] : V.Undef);
R_1281 = Call(rng_50, V.Undef, seed_1279);
Call(rep_39, V.Undef, n_1278, Fn((V _arrowThis1289, int _argc1282, V i_1288, V _a1285, V _a1286, V _a1287, V[] _rest1283) => {
double a_1290 = 0;
double t_1291 = 0;
a_1290 = ((ToNum(Call(R_1281, V.Undef)) * 2D) * PI_31);
t_1291 = (0.35 + (ToNum(Call(R_1281, V.Undef)) * 0.6));
InvokeC(o_1273, "push", ref _ic[163], Call(box_12, V.Undef, Add(x_1274, ((V)(((FdLibm.Cos(a_1290) * ToNum(r_1277)) * t_1291)))), y_1275, Add(z_1276, ((V)(((FdLibm.Sin(a_1290) * ToNum(r_1277)) * t_1291)))), ((V)(2D)), ((V)(0.5)), ((V)(0.7)), GetIdx(SPR_62, (ToNum(i_1288) % 6D)), NewObj(3).Put("yaw", ((V)((ToNum(Call(R_1281, V.Undef)) * PI_31)))).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true));
return default;
}, 7, "", true);
apple_64 = Fn((V _arrowThis1303, int _argc1292, V x_1298, V y_1299, V z_1300, V col_1301, V[] _rest1293) => {
V s_1302 = default;
s_1302 = (_argc1292 > 4 ? _rest1293[0] : V.Undef);
s_1302 = (s_1302 is var _t1304 && Truthy(_t1304) ? _t1304 : ((V)(1D)));
return Arr(Call(ball_15, V.Undef, x_1298, y_1299, z_1300, ((V)((6.4 * ToNum(s_1302)))), col_1301, NewObj(3).Put("sy", ((V)(0.9))).Put("k", ((V)(6D))).Put("n", ((V)(14D))).V), Call(ball_15, V.Undef, x_1298, Add(y_1299, ((V)((10.6 * ToNum(s_1302))))), z_1300, ((V)((2.2 * ToNum(s_1302)))), Call(shade_21, V.Undef, col_1301, ((V)(0.82))), NewObj(4).Put("sy", ((V)(0.35))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V), Call(cyl_14, V.Undef, x_1298, Add(y_1299, ((V)((10.8 * ToNum(s_1302))))), z_1300, ((V)(0.6)), ((V)((3D * ToNum(s_1302)))), ((V)("#5a3a20")), NewObj(1).Put("n", ((V)(4D))).V), Call(ball_15, V.Undef, Add(x_1298, ((V)((2.2 * ToNum(s_1302))))), Add(y_1299, ((V)((12.6 * ToNum(s_1302))))), z_1300, ((V)((2.2 * ToNum(s_1302)))), ((V)("#5fa84a")), NewObj(4).Put("sx", ((V)(1.5))).Put("sy", ((V)(0.35))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
return default;
}, 5, "", true);
orange_65 = FnTup((V _arrowThis1315, int _argc1305, V x_1311, V y_1312, V z_1313, V s_1314, V[] _rest1306) => {
s_1314 = (s_1314 is var _t1316 && Truthy(_t1316) ? _t1316 : ((V)(1D)));
return new Tup(Call(ball_15, V.Undef, x_1311, y_1312, z_1313, ((V)((6.6 * ToNum(s_1314)))), ((V)("#f2932c")), NewObj(2).Put("k", ((V)(6D))).Put("n", ((V)(14D))).V), Call(ball_15, V.Undef, x_1311, Add(y_1312, ((V)((12.8 * ToNum(s_1314))))), Add(z_1313, ((V)(0.6))), ((V)((1.1 * ToNum(s_1314)))), ((V)("#6a8a3a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V), Call(ball_15, V.Undef, Add(x_1311, ((V)(1.4))), Add(y_1312, ((V)((12.4 * ToNum(s_1314))))), z_1313, ((V)((1.8 * ToNum(s_1314)))), ((V)("#5fa84a")), NewObj(4).Put("sx", ((V)(1.4))).Put("sy", ((V)(0.35))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
return default;
}, 4, "", true);
straw_66 = FnTup((V _arrowThis1327, int _argc1317, V x_1323, V y_1324, V z_1325, V s_1326, V[] _rest1318) => {
s_1326 = (s_1326 is var _t1328 && Truthy(_t1328) ? _t1328 : ((V)(1D)));
return new Tup(Call(ball_15, V.Undef, x_1323, y_1324, z_1325, ((V)((2.6 * ToNum(s_1326)))), ((V)("#d9283b")), NewObj(3).Put("sy", ((V)(1.25))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V), Call(ball_15, V.Undef, x_1323, Add(y_1324, ((V)((5.6 * ToNum(s_1326))))), z_1325, ((V)((2D * ToNum(s_1326)))), ((V)("#4f9a3a")), NewObj(4).Put("sy", ((V)(0.35))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V));
return default;
}, 4, "", true);
Set(N_24, "fFruitBowl", Fn((V _arrowThis1336, int _argc1329, V S_1335, V _a1332, V _a1333, V _a1334, V[] _rest1330) => {
return NewObj(3).Put("w", ((V)(56D))).Put("d", ((V)(52D))).Put("build", Fn((V _arrowThis1344, int _argc1337, V P_1343, V _a1340, V _a1341, V _a1342, V[] _rest1338) => {
V o_1345 = default;
o_1345 = Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(3D)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(24D)), ((V)(11D)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.42))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.98))), Arr(((V)(11D)), ((V)(0D)), ((V)(1D))))).V)), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(24.4)), ((V)(24.4)), ((V)(1.4)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#6b8fb8")), Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)));
InvokeSpread(o_1345, "push", new ArrBuilder().Spread(Call(apple_64, V.Undef, ((V)((-9D))), ((V)(10D)), ((V)((-6D))), ((V)("#d9363b")))).Spread(Call(orange_65, V.Undef, ((V)(8D)), ((V)(10D)), ((V)((-7D))))).Spread(Call(apple_64, V.Undef, ((V)(1D)), ((V)(10D)), ((V)(8D)), ((V)("#9fcf4a")))).Spread(Call(orange_65, V.Undef, ((V)((-11D))), ((V)(9D)), ((V)(7D)), ((V)(0.9)))).Spread(Call(apple_64, V.Undef, ((V)(2D)), ((V)(19D)), ((V)((-2D))), ((V)("#c42a30")), ((V)(0.95)))).V);
InvokeC(Arr(Arr(((V)((-2D))), ((V)(22D)), ((V)(10D))), Arr(((V)(4D)), ((V)(21D)), ((V)(11D))), Arr(((V)(10D)), ((V)(19D)), ((V)(10D)))), "forEach", ref _ic[165], Fn((V _arrowThis1359, int _argc1346, V _a1348, V _a1349, V _a1350, V _a1351, V[] _rest1347) => {
V a_1354 = default;
V y_1356 = default;
V r_1358 = default;
{ V _t1352 = ListOf(_a1348);
{ V _t1353 = GetIdx(_t1352, 0D);
a_1354 = _t1353; }
{ V _t1355 = GetIdx(_t1352, 1D);
y_1356 = _t1355; }
{ V _t1357 = GetIdx(_t1352, 2D);
r_1358 = _t1357; }
}
return InvokeC(o_1345, "push", ref _ic[164], Call(arcW_18, V.Undef, ((V)(12D)), y_1356, ((V)(4D)), r_1358, r_1358, ((V)(3.2)), ((V)(3.6)), ((V)((PI_31 * (1.05 + (ToNum(a_1354) * 0.01))))), ((V)((PI_31 * 1.85))), ((V)("#f6d24a")), NewObj(1).Put("n", ((V)(8D))).V));
}, 1, "", true));
InvokeC(o_1345, "push", ref _ic[166], Call(cyl_14, V.Undef, ((V)((12D + (FdLibm.Cos((PI_31 * 1.05)) * 9D)))), ((V)(20D)), ((V)((4D + (FdLibm.Sin((PI_31 * 1.05)) * 9D)))), ((V)(1.1)), ((V)(4D)), ((V)("#6b4a20")), NewObj(1).Put("n", ((V)(6D))).V));
Call(rep_39, V.Undef, ((V)(12D)), Fn((V _arrowThis1367, int _argc1360, V i_1366, V _a1363, V _a1364, V _a1365, V[] _rest1361) => {
return InvokeC(o_1345, "push", ref _ic[167], Call(ball_15, V.Undef, ((V)(((19D + ((ToNum(i_1366) % 3D) * 2.8)) - (GtN(i_1366, 8D) ? (-1D) : 0D)))), ((V)((6D + (System.Math.Floor((ToNum(i_1366) / 3D)) * 3D)))), ((V)((8D + ((ToNum(i_1366) % 2D) * 2.4)))), ((V)(2.1)), ((V)((NumTruthy((ToNum(i_1366) % 2D)) ? "#6b3a8a" : "#7d4a9a"))), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 1, "", true));
InvokeC(o_1345, "push", ref _ic[168], Call(cyl_14, V.Undef, ((V)(20D)), ((V)(18D)), ((V)(9D)), ((V)(0.6)), ((V)(3D)), ((V)("#6b4a20")), NewObj(1).Put("n", ((V)(4D))).V));
return o_1345;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
Set(N_24, "fCake", Fn((V _arrowThis1375, int _argc1368, V S_1374, V _a1371, V _a1372, V _a1373, V[] _rest1369) => {
return NewObj(3).Put("w", ((V)(58D))).Put("d", ((V)(50D))).Put("build", Fn((V _arrowThis1383, int _argc1376, V P_1382, V _a1379, V _a1380, V _a1381, V[] _rest1377) => {
V o_1384 = default;
V fr_1385 = default;
V pk_1386 = default;
double sx_1387 = 0;
double sz_1388 = 0;
double a0_1389 = 0;
double a1_1390 = 0;
o_1384 = Arr();
fr_1385 = ((V)("#fdf3f0"));
pk_1386 = ((V)("#f6c6d2"));
InvokeC(o_1384, "push", ref _ic[169], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(1.6)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(1.6)), ((V)(0D)), ((V)(2.4)), ((V)(7D)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.5)), ((V)(0D)), ((V)(0.65))), Arr(((V)(7D)), ((V)(0D)), ((V)(1.3))))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(8.6)), ((V)(0D)), ((V)(21D)), ((V)(1.6)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(10.2)), ((V)(0D)), ((V)(21D)), ((V)(21D)), ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)));
InvokeC(o_1384, "push", ref _ic[170], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(10.2)), ((V)(0D)), ((V)(17D)), ((V)(12D)), fr_1385, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(22.2)), ((V)(0D)), ((V)(11D)), ((V)(10D)), pk_1386, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)));
Call(rep_39, V.Undef, ((V)(16D)), Fn((V _arrowThis1398, int _argc1391, V i_1397, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
double a_1399 = 0;
a_1399 = (((ToNum(i_1397) / 16D) * 2D) * PI_31);
InvokeC(o_1384, "push", ref _ic[171], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1399) * 17D))), ((V)(10.2)), ((V)((FdLibm.Sin(a_1399) * 17D))), ((V)(1.4)), ((V)("#ffffff")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(11D)), Fn((V _arrowThis1407, int _argc1400, V i_1406, V _a1403, V _a1404, V _a1405, V[] _rest1401) => {
double a_1408 = 0;
a_1408 = (((ToNum(i_1406) / 11D) * 2D) * PI_31);
InvokeC(o_1384, "push", ref _ic[172], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1408) * 11D))), ((V)(22.2)), ((V)((FdLibm.Sin(a_1408) * 11D))), ((V)(1.2)), ((V)("#fff6ea")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V), Call(ball_15, V.Undef, ((V)((FdLibm.Cos((a_1408 + 0.3)) * 11.2))), ((V)((28.6 - (ToNum(i_1406) % 3D)))), ((V)((FdLibm.Sin((a_1408 + 0.3)) * 11.2))), ((V)(1D)), ((V)("#e98aa4")), NewObj(4).Put("sy", ((V)(2.2))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis1416, int _argc1409, V i_1415, V _a1412, V _a1413, V _a1414, V[] _rest1410) => {
double a_1417 = 0;
a_1417 = ((((ToNum(i_1415) / 8D) * 2D) * PI_31) + 0.2);
InvokeSpread(o_1384, "push", new ArrBuilder().Add(Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1417) * 14D))), ((V)(22.2)), ((V)((FdLibm.Sin(a_1417) * 14D))), ((V)(2.2)), ((V)("#ffffff")), NewObj(3).Put("sy", ((V)(0.7))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).Spread(Call(straw_66, V.Undef, ((V)((FdLibm.Cos(a_1417) * 14D))), ((V)(24.6)), ((V)((FdLibm.Sin(a_1417) * 14D))), ((V)(0.7)))).V);
return default;
}, 1, "", true));
InvokeSpread(o_1384, "push", new ArrBuilder().Add(Call(ball_15, V.Undef, ((V)(0D)), ((V)(32.2)), ((V)(0D)), ((V)(3.6)), ((V)("#ffffff")), NewObj(3).Put("sy", ((V)(0.8))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)).Spread(Call(straw_66, V.Undef, ((V)(0D)), ((V)(37.4)), ((V)(0D)), ((V)(1.05)))).Add(Call(ball_15, V.Undef, ((V)((-4D))), ((V)(32.4)), ((V)(3D)), ((V)(1.8)), ((V)("#2c1a10")), NewObj(3).Put("sy", ((V)(1.6))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V)).V);
sx_1387 = 26D;
sz_1388 = 14D;
a0_1389 = (PI_31 * 0.62);
a1_1390 = ((PI_31 * 0.62) + 0.75);
InvokeC(o_1384, "push", ref _ic[173], Call(plateF_61, V.Undef, ((V)((sx_1387 - 2D))), ((V)(0D)), ((V)((sz_1388 - 3D))), ((V)(10D)), ((V)("#fbf8f2"))));
InvokeC(Arr(Arr(((V)(2.2)), ((V)(4.6)), ((V)("#efc88a"))), Arr(((V)(6.8)), ((V)(1.2)), ((V)("#c8303a"))), Arr(((V)(8D)), ((V)(1.4)), ((V)("#fff6ea"))), Arr(((V)(9.4)), ((V)(4.6)), ((V)("#efc88a"))), Arr(((V)(14D)), ((V)(1.6)), pk_1386)), "forEach", ref _ic[175], Fn((V _arrowThis1431, int _argc1418, V _a1420, V _a1421, V _a1422, V _a1423, V[] _rest1419) => {
V y_1426 = default;
V h_1428 = default;
V col_1430 = default;
{ V _t1424 = ListOf(_a1420);
{ V _t1425 = GetIdx(_t1424, 0D);
y_1426 = _t1425; }
{ V _t1427 = GetIdx(_t1424, 1D);
h_1428 = _t1427; }
{ V _t1429 = GetIdx(_t1424, 2D);
col_1430 = _t1429; }
}
return InvokeC(o_1384, "push", ref _ic[174], Call(arcW_18, V.Undef, ((V)((sx_1387 + 7D))), y_1426, ((V)((sz_1388 - 8D))), ((V)(13D)), ((V)(13D)), ((V)(13D)), h_1428, ((V)(a0_1389)), ((V)(a1_1390)), col_1430, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)));
}, 1, "", true));
InvokeC(o_1384, "push", ref _ic[176], Call(cyl_14, V.Undef, ((V)((sx_1387 + 6D))), ((V)(2.2)), ((V)((sz_1388 + 5D))), ((V)(0.7)), ((V)(0.6)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)), Call(box_12, V.Undef, ((V)((sx_1387 + 6D))), ((V)(2.2)), ((V)((sz_1388 + 1D))), ((V)(1.4)), ((V)(0.5)), ((V)(9D)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
return o_1384;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
donut_67 = Fn((V _arrowThis1444, int _argc1432, V o_1438, V x_1439, V y_1440, V z_1441, V[] _rest1433) => {
V ic_1442 = default;
V seed_1443 = default;
ic_1442 = (_argc1432 > 4 ? _rest1433[0] : V.Undef);
seed_1443 = (_argc1432 > 5 ? _rest1433[1] : V.Undef);
InvokeC(o_1438, "push", ref _ic[177], Call(arcW_18, V.Undef, x_1439, y_1440, z_1441, ((V)(7.4)), ((V)(7.4)), ((V)(4D)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#c98a46")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(arcW_18, V.Undef, x_1439, Add(y_1440, ((V)(1.2))), z_1441, ((V)(8.2)), ((V)(8.2)), ((V)(5.6)), ((V)(2.6)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#d9a35a")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(arcW_18, V.Undef, x_1439, Add(y_1440, ((V)(3.8))), z_1441, ((V)(8D)), ((V)(8D)), ((V)(5.4)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_31))), ic_1442, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis1452, int _argc1445, V i_1451, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
V a_1453 = default;
a_1453 = Add(((V)((((ToNum(i_1451) / 4D) * 2D) * PI_31))), seed_1443);
InvokeC(o_1438, "push", ref _ic[178], Call(ball_15, V.Undef, Add(x_1439, ((V)((FdLibm.Cos(ToNum(a_1453)) * 8D)))), Add(y_1440, ((V)(3.4))), Add(z_1441, ((V)((FdLibm.Sin(ToNum(a_1453)) * 8D)))), ((V)(1.2)), ic_1442, NewObj(4).Put("sy", ((V)(1.4))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true));
Call(sprinkles_63, V.Undef, o_1438, x_1439, Add(y_1440, ((V)(5.3))), z_1441, ((V)(7D)), ((V)(9D)), ((V)(JsStrBuf.Begin().S("d").V(seed_1443).V(x_1439).End())));
return default;
}, 6, "", true);
Set(N_24, "fDonuts", Fn((V _arrowThis1461, int _argc1454, V S_1460, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
return NewObj(3).Put("w", ((V)(56D))).Put("d", ((V)(50D))).Put("build", Fn((V _arrowThis1469, int _argc1462, V P_1468, V _a1465, V _a1466, V _a1467, V[] _rest1463) => {
V o_1470 = default;
o_1470 = Arr(Call(plateF_61, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(24D))));
Call(donut_67, V.Undef, o_1470, ((V)((-9D))), ((V)(2.2)), ((V)((-4D))), ((V)("#f6a8c4")), ((V)(1D)));
Call(donut_67, V.Undef, o_1470, ((V)(9D)), ((V)(2.2)), ((V)((-5D))), ((V)("#6b3a22")), ((V)(2D)));
Call(donut_67, V.Undef, o_1470, ((V)(0D)), ((V)(2.2)), ((V)(9D)), ((V)("#fff6ea")), ((V)(3D)));
Call(donut_67, V.Undef, o_1470, ((V)(1D)), ((V)(7.6)), ((V)((-1D))), ((V)("#f6a8c4")), ((V)(4D)));
return o_1470;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
cupcake_68 = Fn((V _arrowThis1483, int _argc1471, V o_1477, V x_1478, V z_1479, V liner_1480, V[] _rest1472) => {
V frost_1481 = default;
V seed_1482 = default;
frost_1481 = (_argc1471 > 4 ? _rest1472[0] : V.Undef);
seed_1482 = (_argc1471 > 5 ? _rest1472[1] : V.Undef);
InvokeC(o_1477, "push", ref _ic[179], Call(cyl_14, V.Undef, x_1478, ((V)(2.2)), z_1479, ((V)(5.4)), ((V)(7D)), liner_1480, Call(pt_38, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))).V)));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis1491, int _argc1484, V i_1490, V _a1487, V _a1488, V _a1489, V[] _rest1485) => {
double a_1492 = 0;
a_1492 = (((ToNum(i_1490) / 8D) * 2D) * PI_31);
InvokeC(o_1477, "push", ref _ic[180], Call(box_12, V.Undef, Add(x_1478, ((V)((FdLibm.Cos(a_1492) * 4.9)))), ((V)(2.4)), Add(z_1479, ((V)((FdLibm.Sin(a_1492) * 4.9)))), ((V)(0.6)), ((V)(6.6)), ((V)(0.6)), Call(shade_21, V.Undef, liner_1480, ((V)(0.8))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true));
Invoke(o_1477, "push", Call(ball_15, V.Undef, x_1478, ((V)(7.4)), z_1479, ((V)(6.2)), ((V)("#e0a85a")), NewObj(3).Put("sy", ((V)(0.45))).Put("k", ((V)(3D))).Put("n", ((V)(14D))).V), Call(ball_15, V.Undef, x_1478, ((V)(9D)), z_1479, ((V)(6D)), frost_1481, NewObj(3).Put("sy", ((V)(0.5))).Put("k", ((V)(4D))).Put("n", ((V)(14D))).V), Call(ball_15, V.Undef, x_1478, ((V)(12.6)), z_1479, ((V)(4.6)), frost_1481, NewObj(3).Put("sy", ((V)(0.55))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).V), Call(ball_15, V.Undef, x_1478, ((V)(15.6)), z_1479, ((V)(3D)), frost_1481, NewObj(3).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V), Call(ball_15, V.Undef, x_1478, ((V)(18.2)), z_1479, ((V)(1.4)), frost_1481, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
InvokeC(o_1477, "push", ref _ic[181], Call(ball_15, V.Undef, Add(x_1478, ((V)(0.8))), ((V)(19.2)), z_1479, ((V)(2D)), ((V)("#c8243a")), NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V), Call(cyl_14, V.Undef, Add(x_1478, ((V)(1.2))), ((V)(23D)), z_1479, ((V)(0.4)), ((V)(3D)), ((V)("#5a3a20")), NewObj(1).Put("n", ((V)(4D))).V));
Call(sprinkles_63, V.Undef, o_1477, x_1478, ((V)(13.6)), z_1479, ((V)(5D)), ((V)(6D)), ((V)(JsStrBuf.Begin().S("c").V(seed_1482).End())));
return default;
}, 6, "", true);
Set(N_24, "fCupcakes", Fn((V _arrowThis1500, int _argc1493, V S_1499, V _a1496, V _a1497, V _a1498, V[] _rest1494) => {
return NewObj(3).Put("w", ((V)(56D))).Put("d", ((V)(50D))).Put("build", Fn((V _arrowThis1508, int _argc1501, V P_1507, V _a1504, V _a1505, V _a1506, V[] _rest1502) => {
V o_1509 = default;
o_1509 = Arr(Call(plateF_61, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(24D))));
Call(cupcake_68, V.Undef, o_1509, ((V)((-10D))), ((V)((-4D))), ((V)("#6ac8ff")), ((V)("#fff2f6")), ((V)(1D)));
Call(cupcake_68, V.Undef, o_1509, ((V)(10D)), ((V)((-5D))), ((V)("#ffd66b")), ((V)("#f6a8c4")), ((V)(2D)));
Call(cupcake_68, V.Undef, o_1509, ((V)(0D)), ((V)(9D)), ((V)("#a6f06a")), ((V)("#c9a6f0")), ((V)(3D)));
return o_1509;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
cookie_69 = Fn((V _arrowThis1521, int _argc1510, V o_1516, V x_1517, V y_1518, V z_1519, V[] _rest1511) => {
V c0_1522 = default;
V ch_1523 = default;
V dark_1520 = default;
dark_1520 = (_argc1510 > 4 ? _rest1511[0] : V.Undef);
c0_1522 = ((V)((Truthy(dark_1520) ? "#6b3a22" : "#c98a46")));
ch_1523 = ((V)((Truthy(dark_1520) ? "#f4e2b8" : "#3a2010")));
InvokeC(o_1516, "push", ref _ic[182], Call(cyl_14, V.Undef, x_1517, y_1518, z_1519, ((V)(6.4)), ((V)(1.8)), c0_1522, Call(pt_38, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(0.9)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.8)), ((V)(0D)), ((V)(0.9))))).V)));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis1531, int _argc1524, V i_1530, V _a1527, V _a1528, V _a1529, V[] _rest1525) => {
V a_1532 = default;
a_1532 = Add(((V)((ToNum(i_1530) * 1.7))), x_1517);
InvokeC(o_1516, "push", ref _ic[183], Call(ball_15, V.Undef, Add(x_1517, ((V)((FdLibm.Cos(ToNum(a_1532)) * 3.4)))), Add(y_1518, ((V)(1.5))), Add(z_1519, ((V)((FdLibm.Sin(ToNum(a_1532)) * 3.4)))), ((V)(1.1)), ch_1523, NewObj(4).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true));
return default;
}, 5, "", true);
Set(N_24, "fCookies", Fn((V _arrowThis1540, int _argc1533, V S_1539, V _a1536, V _a1537, V _a1538, V[] _rest1534) => {
return NewObj(3).Put("w", ((V)(56D))).Put("d", ((V)(48D))).Put("build", Fn((V _arrowThis1548, int _argc1541, V P_1547, V _a1544, V _a1545, V _a1546, V[] _rest1542) => {
V o_1549 = default;
o_1549 = Arr(Call(plateF_61, V.Undef, ((V)((-4D))), ((V)(0D)), ((V)(2D)), ((V)(20D))));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis1557, int _argc1550, V i_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
return Call(cookie_69, V.Undef, o_1549, ((V)(((-10D) + ((ToNum(i_1556) % 2D) * 0.8)))), ((V)((2.2 + (ToNum(i_1556) * 1.9)))), ((V)((-2D))), (SEqN(i_1556, 2D) ? V.True : V.False));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(2D)), Fn((V _arrowThis1565, int _argc1558, V i_1564, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
return Call(cookie_69, V.Undef, o_1549, ((V)(4D)), ((V)((2.2 + (ToNum(i_1564) * 1.9)))), ((V)((-5D))), (SEqN(i_1564, 1D) ? V.True : V.False));
}, 1, "", true));
Call(cookie_69, V.Undef, o_1549, ((V)(0D)), ((V)(2.2)), ((V)(10D)), (false ? V.True : V.False));
InvokeC(o_1549, "push", ref _ic[184], Call(cyl_14, V.Undef, ((V)(18D)), ((V)(0D)), ((V)((-2D))), ((V)(5D)), ((V)(18D)), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("op", ((V)(0.32))).V)), Call(cyl_14, V.Undef, ((V)(18D)), ((V)(0.4)), ((V)((-2D))), ((V)(4.5)), ((V)(13D)), ((V)("#fffdf6")), NewObj(1).Put("n", ((V)(16D))).V), Call(cyl_14, V.Undef, ((V)(18D)), ((V)(13.4)), ((V)((-2D))), ((V)(4.3)), ((V)(0.4)), ((V)("#ffffff")), NewObj(1).Put("n", ((V)(14D))).V));
return o_1549;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
Set(N_24, "fPizza", Fn((V _arrowThis1573, int _argc1566, V S_1572, V _a1569, V _a1570, V _a1571, V[] _rest1567) => {
return NewObj(4).Put("w", ((V)(70D))).Put("d", ((V)(54D))).Put("build", Fn((V _arrowThis1581, int _argc1574, V P_1580, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
V o_1582 = default;
o_1582 = Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(25D)), ((V)(2.4)), ((V)("#c8925a")), Call(wd_35, V.Undef, NewObj(1).Put("n", ((V)(26D))).V)), Call(box_12, V.Undef, ((V)(30D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(2.4)), ((V)(8D)), ((V)("#c8925a")), Call(wd_35, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(21D)), ((V)(1.4)), ((V)("#e8c07a")), NewObj(1).Put("n", ((V)(26D))).V), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(21.6)), ((V)(21.6)), ((V)(3.6)), ((V)(3.4)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#d6974a")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(26D))).V)));
InvokeC(o_1582, "push", ref _ic[185], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(3.8)), ((V)(0D)), ((V)(18.2)), ((V)(0.5)), ((V)("#d9483b")), NewObj(1).Put("n", ((V)(24D))).V), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(4.3)), ((V)(0D)), ((V)(17.6)), ((V)(0.6)), ((V)("#f8d872")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)));
InvokeC(Arr(Arr(((V)((-8D))), ((V)((-6D)))), Arr(((V)(6D)), ((V)((-9D)))), Arr(((V)(10D)), ((V)(3D))), Arr(((V)((-2D))), ((V)(8D))), Arr(((V)((-11D))), ((V)(5D))), Arr(((V)(2D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)((-4D)))), Arr(((V)((-5D))), ((V)((-12D))))), "forEach", ref _ic[187], Fn((V _arrowThis1594, int _argc1583, V _a1585, V _a1586, V _a1587, V _a1588, V[] _rest1584) => {
V x_1591 = default;
V z_1593 = default;
{ V _t1589 = ListOf(_a1585);
{ V _t1590 = GetIdx(_t1589, 0D);
x_1591 = _t1590; }
{ V _t1592 = GetIdx(_t1589, 1D);
z_1593 = _t1592; }
}
return InvokeC(o_1582, "push", ref _ic[186], Call(cyl_14, V.Undef, x_1591, ((V)(4.9)), z_1593, ((V)(2.8)), ((V)(0.6)), ((V)("#b8382e")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4D))), ((V)((-3D)))), Arr(((V)(8D)), ((V)(7D))), Arr(((V)((-12D))), ((V)((-2D)))), Arr(((V)(4D)), ((V)(12D)))), "forEach", ref _ic[189], Fn((V _arrowThis1607, int _argc1595, V _a1597, V i_1601, V _a1599, V _a1600, V[] _rest1596) => {
V x_1604 = default;
V z_1606 = default;
{ V _t1602 = ListOf(_a1597);
{ V _t1603 = GetIdx(_t1602, 0D);
x_1604 = _t1603; }
{ V _t1605 = GetIdx(_t1602, 1D);
z_1606 = _t1605; }
}
return InvokeC(o_1582, "push", ref _ic[188], Call(ball_15, V.Undef, x_1604, ((V)(5D)), z_1606, ((V)(1.8)), ((V)("#3f8a3a")), NewObj(5).Put("sx", ((V)(1.5))).Put("sy", ((V)(0.25))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).Put("yaw", i_1601).V));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(0D)), ((V)((-14D)))), Arr(((V)((-14D))), ((V)(9D)))), "forEach", ref _ic[191], Fn((V _arrowThis1619, int _argc1608, V _a1610, V _a1611, V _a1612, V _a1613, V[] _rest1609) => {
V x_1616 = default;
V z_1618 = default;
{ V _t1614 = ListOf(_a1610);
{ V _t1615 = GetIdx(_t1614, 0D);
x_1616 = _t1615; }
{ V _t1617 = GetIdx(_t1614, 1D);
z_1618 = _t1617; }
}
return InvokeC(o_1582, "push", ref _ic[190], Call(ball_15, V.Undef, x_1616, ((V)(4.8)), z_1618, ((V)(1.6)), ((V)("#3a3a3a")), NewObj(3).Put("sy", ((V)(0.4))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).V));
}, 1, "", true));
return o_1582;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis1627, int _argc1620, V c_1626, V _a1623, V _a1624, V _a1625, V[] _rest1621) => {
JsStrBuf f_1628 = null;
f_1628 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_1626, "p", ref _ic[192]), ((V)(4.95)))).S("\">").End());
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _ic[193], Fn((V _arrowThis1636, int _argc1629, V i_1635, V _a1632, V _a1633, V _a1634, V[] _rest1630) => {
double a_1637 = 0;
a_1637 = ((ToNum(i_1635) * PI_31) / 4D);
f_1628.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos(a_1637) * 18D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin(a_1637) * 18D))))).S("L").V(Call(f1_23, V.Undef, ((V)(((-FdLibm.Cos(a_1637)) * 18D))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-FdLibm.Sin(a_1637)) * 18D))))).S("\" stroke=\"#c98a3a\" stroke-width=\"0.6\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
f_1628.S("</g>");
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S(f_1628.Str).V(Call(steam_51, V.Undef, c_1626, ((V)((-3D))), ((V)(6D)), ((V)(0D)), ((V)(0.7)), ((V)(3D)))).End()))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
arcPoly_70 = Fn((V _arrowThis1655, int _argc1638, V x_1644, V y_1645, V z_1646, V R_1647, V[] _rest1639) => {
V pts_1656 = default;
V th_1648 = default;
V a0_1649 = default;
V a1_1650 = default;
V h_1651 = default;
V sc0_1652 = default;
V col_1653 = default;
V o_1654 = default;
th_1648 = (_argc1638 > 4 ? _rest1639[0] : V.Undef);
a0_1649 = (_argc1638 > 5 ? _rest1639[1] : V.Undef);
a1_1650 = (_argc1638 > 6 ? _rest1639[2] : V.Undef);
h_1651 = (_argc1638 > 7 ? _rest1639[3] : V.Undef);
sc0_1652 = (_argc1638 > 8 ? _rest1639[4] : V.Undef);
col_1653 = (_argc1638 > 9 ? _rest1639[5] : V.Undef);
o_1654 = (_argc1638 > 10 ? _rest1639[6] : V.Undef);
pts_1656 = Arr();
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis1664, int _argc1657, V i_1663, V _a1660, V _a1661, V _a1662, V[] _rest1658) => {
V t_1665 = default;
t_1665 = Add(a0_1649, ((V)((((ToNum(a1_1650) - ToNum(a0_1649)) * ToNum(i_1663)) / 4D))));
InvokeC(pts_1656, "push", ref _ic[194], Arr(((V)((ToNum(R_1647) * FdLibm.Cos(ToNum(t_1665))))), ((V)((ToNum(R_1647) * FdLibm.Sin(ToNum(t_1665)))))));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis1673, int _argc1666, V i_1672, V _a1669, V _a1670, V _a1671, V[] _rest1667) => {
double t_1674 = 0;
t_1674 = (ToNum(a1_1650) - (((ToNum(a1_1650) - ToNum(a0_1649)) * ToNum(i_1672)) / 4D));
InvokeC(pts_1656, "push", ref _ic[195], Arr(((V)(((ToNum(R_1647) - ToNum(th_1648)) * FdLibm.Cos(t_1674)))), ((V)(((ToNum(R_1647) - ToNum(th_1648)) * FdLibm.Sin(t_1674))))));
return default;
}, 1, "", true));
return Call(solid_11, V.Undef, Object_assign(NewObj(7).Put("ax", ((V)("y"))).Put("sh", ((V)("poly"))).Put("c", Arr(x_1644, z_1646)).Put("pts", pts_1656).Put("rings", Arr(Arr(y_1645, ((V)(0D)), sc0_1652), Arr(Add(y_1645, h_1651), ((V)(0D)), ((V)(1D))))).Put("col", col_1653).Put("mat", ((V)("paint"))).V, (o_1654 is var _t1675 && Truthy(_t1675) ? _t1675 : NewObj(0).V)));
return default;
}, 11, "", true);
bucket_71 = Fn((V _arrowThis1689, int _argc1676, V o_1682, V x_1683, V y_1684, V z_1685, V[] _rest1677) => {
V R_1686 = default;
V h_1687 = default;
V seed_1688 = default;
R_1686 = (_argc1676 > 4 ? _rest1677[0] : V.Undef);
h_1687 = (_argc1676 > 5 ? _rest1677[1] : V.Undef);
seed_1688 = (_argc1676 > 6 ? _rest1677[2] : V.Undef);
Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis1697, int _argc1690, V i_1696, V _a1693, V _a1694, V _a1695, V[] _rest1691) => {
return InvokeC(o_1682, "push", ref _ic[196], Call(arcPoly_70, V.Undef, x_1683, y_1684, z_1685, R_1686, ((V)(1.2)), ((V)((((ToNum(i_1696) / 14D) * 2D) * PI_31))), ((V)((((ToNum(Add(i_1696, ((V)(1D)))) / 14D) * 2D) * PI_31))), h_1687, ((V)(0.74)), ((V)((NumTruthy((ToNum(i_1696) % 2D)) ? "#ffffff" : "#d9363b")))));
}, 1, "", true));
InvokeC(o_1682, "push", ref _ic[197], Call(cyl_14, V.Undef, x_1683, Add(y_1684, ((V)(0.2))), z_1685, ((V)((ToNum(R_1686) - 1.1))), ((V)((ToNum(h_1687) - 0.6))), ((V)("#f8e8b8")), NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.74))), Arr(((V)((ToNum(h_1687) - 0.6))), ((V)(0D)), ((V)(1D))))).V), Call(arcW_18, V.Undef, x_1683, ((V)((ToNum(Add(y_1684, h_1687)) - 2.4))), z_1685, Add(R_1686, ((V)(0.5))), Add(R_1686, ((V)(0.5))), ((V)(1.6)), ((V)(2.4)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#d9363b")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)));
Call(heap_60, V.Undef, o_1682, x_1683, Add(y_1684, h_1687), z_1685, ((V)((ToNum(R_1686) * 0.92))), ((V)((ToNum(R_1686) * 0.92))), ((V)((ToNum(R_1686) * 0.42))), ((V)(22D)), seed_1688, ((V)(0.9)));
return default;
}, 7, "", true);
Set(N_24, "popBucket", Fn((V _arrowThis1705, int _argc1698, V S_1704, V _a1701, V _a1702, V _a1703, V[] _rest1699) => {
return NewObj(3).Put("w", ((V)(56D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis1713, int _argc1706, V P_1712, V _a1709, V _a1710, V _a1711, V[] _rest1707) => {
V o_1714 = default;
o_1714 = Arr();
Call(bucket_71, V.Undef, o_1714, ((V)((-6D))), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(24D)), ((V)(JsStrBuf.Begin().S("pb").V(GetC(S_1704, "nm", ref _ic[198])).End())));
InvokeC(Arr(Arr(((V)(14D)), ((V)(10D)), ((V)(0.4))), Arr(((V)(20D)), ((V)(2D)), ((V)((-0.3))))), "forEach", ref _ic[200], Fn((V _arrowThis1728, int _argc1715, V _a1717, V _a1718, V _a1719, V _a1720, V[] _rest1716) => {
V x_1723 = default;
V z_1725 = default;
V yw_1727 = default;
{ V _t1721 = ListOf(_a1717);
{ V _t1722 = GetIdx(_t1721, 0D);
x_1723 = _t1722; }
{ V _t1724 = GetIdx(_t1721, 1D);
z_1725 = _t1724; }
{ V _t1726 = GetIdx(_t1721, 2D);
yw_1727 = _t1726; }
}
return InvokeC(o_1714, "push", ref _ic[199], Call(box_12, V.Undef, x_1723, ((V)(0D)), z_1725, ((V)(16D)), ((V)(0.6)), ((V)(7D)), ((V)("#f2932c")), NewObj(2).Put("yaw", yw_1727).Put("r", ((V)(0.6))).V), Call(box_12, V.Undef, ((V)((ToNum(x_1723) - 4D))), ((V)(0.6)), z_1725, ((V)(0.6)), ((V)(0.2)), ((V)(6.6)), ((V)("#ffffff")), NewObj(3).Put("yaw", yw_1727).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis1736, int _argc1729, V i_1735, V _a1732, V _a1733, V _a1734, V[] _rest1730) => {
return InvokeSpread(o_1714, "push", new ArrBuilder().Spread(Call(kern_59, V.Undef, ((V)((8D + (ToNum(i_1735) * 3.2)))), ((V)(1.2)), ((V)((14D - (ToNum(i_1735) * 1.6)))), ((V)(0.9)), i_1735)).V);
}, 1, "", true));
return o_1714;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
Set(N_24, "candyBox", Fn((V _arrowThis1744, int _argc1737, V S_1743, V _a1740, V _a1741, V _a1742, V[] _rest1738) => {
return NewObj(3).Put("w", ((V)(66D))).Put("d", ((V)(44D))).Put("build", Fn((V _arrowThis1752, int _argc1745, V P_1751, V _a1748, V _a1749, V _a1750, V[] _rest1746) => {
V o_1753 = default;
V CC_1754 = default;
o_1753 = Arr(Call(box_12, V.Undef, ((V)((-10D))), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(9D)), ((V)(20D)), ((V)("#d9363b")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slab_16, V.Undef, ((V)((-10D))), ((V)(9D)), ((V)((-9.6))), ((V)(30D)), ((V)(11D)), ((V)(0.8)), ((V)("#f2c94c")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(slab_16, V.Undef, ((V)((-10D))), ((V)(2D)), ((V)(10.2)), ((V)(26D)), ((V)(4.4)), ((V)(0.4)), ((V)("#f2c94c")), NewObj(2).Put("r", ((V)(1D))).Put("noOut", ((V)(1D))).V));
CC_1754 = Arr(((V)("#d9363b")), ((V)("#f2c94c")), ((V)("#3f7fc8")), ((V)("#4f9a4a")), ((V)("#ff9d4a")), ((V)("#8a4f2c")));
Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis1762, int _argc1755, V i_1761, V _a1758, V _a1759, V _a1760, V[] _rest1756) => {
return InvokeC(o_1753, "push", ref _ic[201], Call(ball_15, V.Undef, ((V)(((-21D) + ((ToNum(i_1761) % 7D) * 3.6)))), ((V)(9D)), ((V)((((-6D) + (System.Math.Floor((ToNum(i_1761) / 7D)) * 5D)) + (ToNum(i_1761) % 2D)))), ((V)(1.9)), GetIdx(CC_1754, (ToNum(i_1761) % 6D)), NewObj(3).Put("sy", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(8D)), ((V)(12D))), Arr(((V)(11D)), ((V)(8D))), Arr(((V)(4D)), ((V)(16D)))), "forEach", ref _ic[203], Fn((V _arrowThis1775, int _argc1763, V _a1765, V i_1769, V _a1767, V _a1768, V[] _rest1764) => {
V x_1772 = default;
V z_1774 = default;
{ V _t1770 = ListOf(_a1765);
{ V _t1771 = GetIdx(_t1770, 0D);
x_1772 = _t1771; }
{ V _t1773 = GetIdx(_t1770, 1D);
z_1774 = _t1773; }
}
return InvokeC(o_1753, "push", ref _ic[202], Call(ball_15, V.Undef, x_1772, ((V)(0D)), z_1774, ((V)(1.9)), GetIdx(CC_1754, (ToNum(Add(i_1769, ((V)(2D)))) % 6D)), NewObj(3).Put("sy", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V));
}, 2, "", true));
InvokeC(o_1753, "push", ref _ic[204], Call(box_12, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(0D)), ((V)(24D)), ((V)(0.8)), ((V)(9D)), ((V)("#f4f1ea")), NewObj(1).Put("r", ((V)(1D))).V), Call(box_12, V.Undef, ((V)(16.5)), ((V)(0.8)), ((V)(0.4)), ((V)(8D)), ((V)(0.3)), ((V)(5D)), ((V)("#e2554a")), NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.85))).V), Call(box_12, V.Undef, ((V)(27.5)), ((V)(0.8)), ((V)(0.4)), ((V)(8D)), ((V)(0.3)), ((V)(5D)), ((V)("#4fc8e0")), NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.85))).V), Call(box_12, V.Undef, ((V)(22D)), ((V)(0.8)), ((V)((-6D))), ((V)(24D)), ((V)(0.6)), ((V)(2D)), ((V)("#f4f1ea")), NewObj(1).Put("r", ((V)(0.4))).V));
return o_1753;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
Set(N_24, "cereal", Fn((V _arrowThis1783, int _argc1776, V S_1782, V _a1779, V _a1780, V _a1781, V[] _rest1777) => {
return NewObj(3).Put("w", ((V)(66D))).Put("d", ((V)(50D))).Put("build", Fn((V _arrowThis1791, int _argc1784, V P_1790, V _a1787, V _a1788, V _a1789, V[] _rest1785) => {
V o_1792 = default;
o_1792 = Arr(Call(box_12, V.Undef, ((V)((-16D))), ((V)(0D)), ((V)((-4D))), ((V)(24D)), ((V)(36D)), ((V)(10D)), ((V)("#f2c14a")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slab_16, V.Undef, ((V)((-16D))), ((V)(25D)), ((V)(1.2)), ((V)(22D)), ((V)(7D)), ((V)(0.4)), ((V)("#d9483b")), NewObj(2).Put("r", ((V)(1D))).Put("noOut", ((V)(1D))).V), Call(disc_19, V.Undef, ((V)((-16D))), ((V)(13D)), ((V)(1.2)), ((V)(7D)), ((V)(0.4)), ((V)("#ffffff")), NewObj(1).Put("noOut", ((V)(1D))).V));
InvokeC(Arr(((V)("#ff6ad5")), ((V)("#6ac8ff")), ((V)("#a6f06a")), ((V)("#ff9d4a"))), "forEach", ref _ic[206], Fn((V _arrowThis1801, int _argc1793, V cc_1799, V i_1800, V _a1797, V _a1798, V[] _rest1794) => {
return InvokeC(o_1792, "push", ref _ic[205], Call(disc_19, V.Undef, ((V)(((-19D) + ((ToNum(i_1800) % 2D) * 6D)))), ((V)((11D + (System.Math.Floor((ToNum(i_1800) / 2D)) * 4D)))), ((V)(1.7)), ((V)(1.6)), ((V)(0.3)), cc_1799, NewObj(1).Put("noOut", ((V)(1D))).V));
}, 2, "", true));
InvokeC(o_1792, "push", ref _ic[207], Call(cyl_14, V.Undef, ((V)((-4D))), ((V)(0D)), ((V)(16D)), ((V)(10D)), ((V)(6D)), ((V)("#6ac8ff")), Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_14, V.Undef, ((V)((-4D))), ((V)(5.4)), ((V)(16D)), ((V)(9.2)), ((V)(0.6)), ((V)("#fffdf6")), NewObj(1).Put("n", ((V)(20D))).V));
Call(rep_39, V.Undef, ((V)(11D)), Fn((V _arrowThis1809, int _argc1802, V i_1808, V _a1805, V _a1806, V _a1807, V[] _rest1803) => {
double a_1810 = 0;
double r_1811 = 0;
a_1810 = (ToNum(i_1808) * 2.3);
r_1811 = (2D + ((ToNum(i_1808) % 4D) * 1.6));
InvokeC(o_1792, "push", ref _ic[208], Call(arcW_18, V.Undef, ((V)(((-4D) + (FdLibm.Cos(a_1810) * r_1811)))), ((V)(6D)), ((V)((16D + (FdLibm.Sin(a_1810) * r_1811)))), ((V)(1.7)), ((V)(1.7)), ((V)(0.9)), ((V)(0.9)), ((V)(0D)), ((V)((2D * PI_31))), GetIdx(Arr(((V)("#ff6ad5")), ((V)("#ffd66b")), ((V)("#a6f06a")), ((V)("#ff9d4a"))), (ToNum(i_1808) % 4D)), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
return default;
}, 1, "", true));
InvokeC(o_1792, "push", ref _ic[209], Call(box_12, V.Undef, ((V)(5D)), ((V)(6.4)), ((V)(18D)), ((V)(12D)), ((V)(0.6)), ((V)(1.4)), CH_28, Call(mt_34, V.Undef, NewObj(2).Put("yaw", ((V)((-0.5)))).Put("r", ((V)(0.5))).V)), Call(ball_15, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(19D)), ((V)(2D)), CH_28, Call(mt_34, V.Undef, NewObj(3).Put("sy", ((V)(0.35))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).V)));
InvokeC(o_1792, "push", ref _ic[210], Call(cyl_14, V.Undef, ((V)(16D)), ((V)(0D)), ((V)((-2D))), ((V)(5.4)), ((V)(18D)), ((V)("#7ad08a")), NewObj(3).Put("n", ((V)(16D))).Put("op", ((V)(0.85))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.5))))).V), Call(cyl_14, V.Undef, ((V)(16D)), ((V)(18D)), ((V)((-2D))), ((V)(2D)), ((V)(3D)), ((V)("#ffffff")), NewObj(1).Put("n", ((V)(10D))).V), Call(box_12, V.Undef, ((V)(18D)), ((V)(20D)), ((V)((-2D))), ((V)(5D)), ((V)(1.4)), ((V)(1.6)), ((V)("#ffffff")), NewObj(1).Put("r", ((V)(0.6))).V), Call(slab_16, V.Undef, ((V)(16D)), ((V)(5D)), ((V)(3.4)), ((V)(6D)), ((V)(7D)), ((V)(0.3)), ((V)("#ffffff")), NewObj(2).Put("r", ((V)(1D))).Put("noOut", ((V)(1D))).V));
return o_1792;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
Set(N_24, "microPop", Fn((V _arrowThis1819, int _argc1812, V S_1818, V _a1815, V _a1816, V _a1817, V[] _rest1813) => {
return NewObj(4).Put("w", ((V)(60D))).Put("d", ((V)(54D))).Put("build", Fn((V _arrowThis1827, int _argc1820, V P_1826, V _a1823, V _a1824, V _a1825, V[] _rest1821) => {
V o_1828 = default;
V wdc_1829 = default;
o_1828 = Arr();
wdc_1829 = ((V)("#b98a58"));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis1837, int _argc1830, V i_1836, V _a1833, V _a1834, V _a1835, V[] _rest1831) => {
double a_1838 = 0;
a_1838 = ((((ToNum(i_1836) / 3D) * 2D) * PI_31) + 0.5);
InvokeC(o_1828, "push", ref _ic[211], Call(cyl_14, V.Undef, ((V)((FdLibm.Cos(a_1838) * 13D))), ((V)(0D)), ((V)((FdLibm.Sin(a_1838) * 13D))), ((V)(1.8)), ((V)(38D)), wdc_1829, Call(wd_35, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
return default;
}, 1, "", true));
Invoke(o_1828, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(19D)), ((V)(4D)), wdc_1829, Call(wd_35, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(44D)), ((V)(26D)), ((V)(30D)), ((V)("#ece8e0")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(slab_16, V.Undef, ((V)((-6D))), ((V)(46D)), ((V)(15.2)), ((V)(28D)), ((V)(18D)), ((V)(0.6)), ((V)("#2c2d31")), NewObj(2).Put("r", ((V)(2D))).Put("op", ((V)(0.9))).V), Call(slab_16, V.Undef, ((V)((-6D))), ((V)(47D)), ((V)(15.6)), ((V)(24D)), ((V)(15D)), ((V)(0.2)), ((V)("#ffd66b")), NewObj(3).Put("r", ((V)(2D))).Put("op", ((V)(0.18))).Put("noOut", ((V)(1D))).V), Call(slab_16, V.Undef, ((V)(14D)), ((V)(46D)), ((V)(15.2)), ((V)(9D)), ((V)(18D)), ((V)(0.6)), ((V)("#d5dde2")), NewObj(1).Put("r", ((V)(1D))).V));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis1846, int _argc1839, V i_1845, V _a1842, V _a1843, V _a1844, V[] _rest1840) => {
return InvokeC(o_1828, "push", ref _ic[212], Call(ball_15, V.Undef, ((V)(14D)), ((V)((58D - (ToNum(i_1845) * 3.4)))), ((V)(15.8)), ((V)(0.9)), ((V)((Truthy(i_1845) ? "#9aa1a6" : "#d9483b"))), NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V));
}, 1, "", true));
InvokeC(o_1828, "push", ref _ic[213], Call(box_12, V.Undef, ((V)(4D)), ((V)(68D)), ((V)((-2D))), ((V)(22D)), ((V)(7D)), ((V)(14D)), ((V)("#f4f1ea")), NewObj(2).Put("r", ((V)(4D))).Put("soft", ((V)(1D))).V), Call(box_12, V.Undef, ((V)(4D)), ((V)(68D)), ((V)(5.2)), ((V)(22D)), ((V)(6.6)), ((V)(0.3)), ((V)("#d9483b")), NewObj(2).Put("r", ((V)(2D))).Put("noOut", ((V)(1D))).V), Call(ball_15, V.Undef, ((V)((-2D))), ((V)(74.6)), ((V)((-1D))), ((V)(3D)), ((V)("#7a4a28")), NewObj(4).Put("sy", ((V)(0.3))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V), Call(ball_15, V.Undef, ((V)(9D)), ((V)(74.6)), ((V)((-4D))), ((V)(2.2)), ((V)("#5a3a20")), NewObj(4).Put("sy", ((V)(0.3))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V));
return o_1828;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis1854, int _argc1847, V c_1853, V _a1850, V _a1851, V _a1852, V[] _rest1848) => {
return NewObj(1).Put("front", Call(steam_51, V.Undef, c_1853, ((V)(4D)), ((V)(76D)), ((V)((-2D))), ((V)(0.8)), ((V)(3D)), ((V)("#9aa1a6")))).V;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "popper", Fn((V _arrowThis1862, int _argc1855, V S_1861, V _a1858, V _a1859, V _a1860, V[] _rest1856) => {
return NewObj(4).Put("w", ((V)(52D))).Put("d", ((V)(64D))).Put("build", Fn((V _arrowThis1870, int _argc1863, V P_1869, V _a1866, V _a1867, V _a1868, V[] _rest1864) => {
V o_1871 = default;
o_1871 = Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-6D))), ((V)(13D)), ((V)(16D)), ((V)("#d9363b")), Call(pt_38, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.88))))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(6.6)), ((V)(6D)), ((V)(3D)), ((V)(2D)), ((V)("#ffffff")), NewObj(1).Put("r", ((V)(1D))).V));
InvokeC(o_1871, "push", ref _ic[214], Call(box_12, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(7D)), ((V)(10D)), ((V)(4D)), ((V)(12D)), ((V)("#d9363b")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(16D)), ((V)((-6D))), ((V)(11D)), ((V)(20D)), GL_30, Call(cer_36, V.Undef, NewObj(3).Put("n", ((V)(20D))).Put("op", ((V)(0.22))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.55))))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(36D)), ((V)((-6D))), ((V)(6D)), ((V)(4D)), ((V)("#f2c94c")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(ball_15, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-6D))), ((V)(2D)), ((V)("#ffffff")), NewObj(1).Put("k", ((V)(3D))).V));
Call(heap_60, V.Undef, o_1871, ((V)(0D)), ((V)(18D)), ((V)((-6D))), ((V)(9D)), ((V)(9D)), ((V)(3D)), ((V)(10D)), ((V)("ppd")), ((V)(0.8)));
InvokeC(o_1871, "push", ref _ic[215], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(15D)), ((V)(9D)), ((V)("#ffffff")), Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V)), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(20D)), ((V)(15.2)), ((V)(15.2)), ((V)(0.8)), ((V)(1.6)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#d9363b")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)));
Call(heap_60, V.Undef, o_1871, ((V)(0D)), ((V)(9D)), ((V)(20D)), ((V)(13.6)), ((V)(13.6)), ((V)(6D)), ((V)(22D)), ((V)("ppb")), ((V)(0.9)));
return o_1871;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis1879, int _argc1872, V c_1878, V _a1875, V _a1876, V _a1877, V[] _rest1873) => {
JsStrBuf f_1880 = null;
f_1880 = new JsStrBuf("");
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis1888, int _argc1881, V i_1887, V _a1884, V _a1885, V _a1886, V[] _rest1882) => {
V a_1889 = default;
V b_1890 = default;
V d_1891 = default;
double bg_1892 = 0;
V mx_1893 = default;
V my_1894 = default;
a_1889 = InvokeC(c_1878, "p", ref _ic[216], ((V)(0D)), ((V)(16D)), ((V)(13D)));
b_1890 = InvokeC(c_1878, "p", ref _ic[217], ((V)(((ToNum(i_1887) - 2.5) * 3D))), ((V)(10D)), ((V)((20D + ((ToNum(i_1887) % 3D) * 2D)))));
d_1891 = InvokeC(((V)((1.4 + ((ToNum(i_1887) % 3D) * 0.2)))), "toFixed", ref _ic[218], ((V)(1D)));
bg_1892 = (-ToNum(InvokeC(((V)((ToNum(i_1887) * 0.37))), "toFixed", ref _ic[219], ((V)(2D)))));
mx_1893 = Call(f1_23, V.Undef, ((V)((ToNum(Add(GetIdx(a_1889, 0D), GetIdx(b_1890, 0D))) / 2D))));
my_1894 = Call(f1_23, V.Undef, ((V)((Min(ToNum(GetIdx(a_1889, 1D)), ToNum(GetIdx(b_1890, 1D))) - (10D * ToNum(GetC(c_1878, "k", ref _ic[220])))))));
f_1880.S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(GetC(c_1878, "k", ref _ic[221]))))))).S("\" fill=\"#fff6dc\" stroke=\"#e8c870\" stroke-width=\"0.3\"><animateMotion dur=\"").V(d_1891).S("s\" begin=\"").N(bg_1892).S("s\" repeatCount=\"indefinite\" path=\"M").V(Call(P2_42, V.Undef, a_1889)).S("Q").V(mx_1893).S(" ").V(my_1894).S(" ").V(Call(P2_42, V.Undef, b_1890)).S("\"/>").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("1;1;0")), d_1891, ((V)(bg_1892)))).S("</circle>");
return default;
}, 1, "", true));
return NewObj(1).Put("front", ((V)(f_1880.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "popCart", Fn((V _arrowThis1902, int _argc1895, V S_1901, V _a1898, V _a1899, V _a1900, V[] _rest1896) => {
V royal_1903 = default;
V conc_1904 = default;
V fr_1905 = default;
V body_1906 = default;
double CX_1907 = 0;
double BH_1908 = 0;
double BY_1909 = 0;
double Y0_1910 = 0;
double W_1911 = 0;
double D_1912 = 0;
double H_1913 = 0;
royal_1903 = (!(!(Truthy(GetC(S_1901, "royal", ref _ic[222])))) ? V.True : V.False);
conc_1904 = (!(!(Truthy(GetC(S_1901, "conc", ref _ic[223])))) ? V.True : V.False);
fr_1905 = (Truthy(royal_1903) ? GOLD_27 : (Truthy(conc_1904) ? GOLD_27 : ((V)("#d5dde2"))));
body_1906 = ((V)((Truthy(royal_1903) ? "#7f2030" : (Truthy(conc_1904) ? "#f2efea" : "#d9363b"))));
CX_1907 = (Truthy(conc_1904) ? (-24D) : 0D);
BH_1908 = (Truthy(conc_1904) ? 46D : 40D);
BY_1909 = (Truthy(conc_1904) ? 0D : (Truthy(royal_1903) ? 10D : 7D));
Y0_1910 = (BY_1909 + BH_1908);
W_1911 = 46D;
D_1912 = 34D;
H_1913 = 42D;
return NewObj(5).Put("w", ((V)((Truthy(conc_1904) ? 116D : (Truthy(royal_1903) ? 84D : 64D))))).Put("d", ((V)((Truthy(conc_1904) ? 50D : 46D)))).Put("glow", Fn((V _arrowThis1920, int _argc1914, V _a1916, V _a1917, V _a1918, V _a1919, V[] _rest1915) => {
return NewObj(3).Put("y", ((V)((Y0_1910 + 26D)))).Put("r", ((V)(44D))).Put("c", ((V)("url(#gWarm)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1928, int _argc1921, V P_1927, V _a1924, V _a1925, V _a1926, V[] _rest1922) => {
V o_1929 = default;
o_1929 = Arr();
if (Truthy(conc_1904)) {
V R_1930 = default;
InvokeC(o_1929, "push", ref _ic[224], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(112D)), ((V)(4D)), ((V)(46D)), ((V)("#1d1d20")), NewObj(1).Put("r", ((V)(1D))).V), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(110D)), ((V)((BH_1908 - 6D))), ((V)(44D)), body_1906, Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((BH_1908 - 2D))), ((V)(0D)), ((V)(114D)), ((V)(2D)), ((V)(48D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
InvokeC(Arr(((V)((-36D))), ((V)(0D)), ((V)(36D))), "forEach", ref _ic[226], Fn((V _arrowThis1938, int _argc1931, V x_1937, V _a1934, V _a1935, V _a1936, V[] _rest1932) => {
return InvokeC(o_1929, "push", ref _ic[225], Call(slab_16, V.Undef, x_1937, ((V)(9D)), ((V)(22.4)), ((V)(30D)), ((V)((BH_1908 - 18D))), ((V)(0.8)), Call(shade_21, V.Undef, body_1906, ((V)(0.95))), Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, x_1937, ((V)(10D)), ((V)(23D)), ((V)(30D)), ((V)(0.6)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
R_1930 = Call(rng_50, V.Undef, ((V)("conc")));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis1945, int _argc1939, V _a1941, V _a1942, V _a1943, V _a1944, V[] _rest1940) => {
return InvokeC(o_1929, "push", ref _ic[227], Call(box_12, V.Undef, ((V)(((ToNum(Call(R_1930, V.Undef)) - 0.5) * 90D))), ((V)((6D + (ToNum(Call(R_1930, V.Undef)) * 30D)))), ((V)(22.2)), ((V)((20D + (ToNum(Call(R_1930, V.Undef)) * 20D)))), ((V)(0.5)), ((V)(0.2)), ((V)("#c9b98a")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}, 0, "", true));
} else {
if (Truthy(royal_1903)) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[231], Fn((V _arrowThis1953, int _argc1946, V sg_1952, V _a1949, V _a1950, V _a1951, V[] _rest1947) => {
double x_1954 = 0;
x_1954 = (ToNum(sg_1952) * 30D);
InvokeC(o_1929, "push", ref _ic[228], Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(13D)))).Put("a", ((V)(13D))).Put("b", ((V)(13D))).Put("n", ((V)(18D))).Put("rings", Arr(Arr(((V)((x_1954 - 1.6))), ((V)(0D))), Arr(((V)((x_1954 + 1.6))), ((V)(0D))))).Put("col", ((V)("#2c2420"))).Put("mat", ((V)("wood"))).V), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(13D)))).Put("a", ((V)(11.4))).Put("b", ((V)(11.4))).Put("n", ((V)(18D))).Put("rings", Arr(Arr(((V)(((x_1954 + (ToNum(sg_1952) * 1.7)) - 0.1))), ((V)(0D))), Arr(((V)(((x_1954 + (ToNum(sg_1952) * 1.7)) + 0.1))), ((V)(0D))))).Put("col", GOLD_27).Put("mat", ((V)("metal"))).V), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(13D)))).Put("a", ((V)(2.4))).Put("b", ((V)(2.4))).Put("n", ((V)(10D))).Put("rings", Arr(Arr(((V)((x_1954 - 3D))), ((V)(0D))), Arr(((V)((x_1954 + 3D))), ((V)(0D))))).Put("col", GOLD_27).Put("mat", ((V)("metal"))).V));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis1962, int _argc1955, V i_1961, V _a1958, V _a1959, V _a1960, V[] _rest1956) => {
double a_1963 = 0;
a_1963 = (((ToNum(i_1961) / 6D) * 2D) * PI_31);
InvokeC(Arr(((V)(4.4)), ((V)(7.4)), ((V)(10.2))), "forEach", ref _ic[230], Fn((V _arrowThis1971, int _argc1964, V rr_1970, V _a1967, V _a1968, V _a1969, V[] _rest1965) => {
return InvokeC(o_1929, "push", ref _ic[229], Call(ball_15, V.Undef, ((V)((x_1954 + (ToNum(sg_1952) * 1.9)))), ((V)(((13D + (FdLibm.Sin(a_1963) * ToNum(rr_1970))) - 0.9))), ((V)((FdLibm.Cos(a_1963) * ToNum(rr_1970)))), ((V)(0.9)), GOLD_27, Call(mt_34, V.Undef, NewObj(3).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
} else {
InvokeC(Arr(Arr(((V)((-22D))), ((V)((-14D)))), Arr(((V)(22D)), ((V)((-14D)))), Arr(((V)((-22D))), ((V)(14D))), Arr(((V)(22D)), ((V)(14D)))), "forEach", ref _ic[233], Fn((V _arrowThis1983, int _argc1972, V _a1974, V _a1975, V _a1976, V _a1977, V[] _rest1973) => {
V x_1980 = default;
V z_1982 = default;
{ V _t1978 = ListOf(_a1974);
{ V _t1979 = GetIdx(_t1978, 0D);
x_1980 = _t1979; }
{ V _t1981 = GetIdx(_t1978, 1D);
z_1982 = _t1981; }
}
return InvokeC(o_1929, "push", ref _ic[232], Call(solid_11, V.Undef, NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(z_1982, ((V)(4D)))).Put("a", ((V)(4D))).Put("b", ((V)(4D))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)((ToNum(x_1980) - 1.5))), ((V)(0D))), Arr(Add(x_1980, ((V)(1.5))), ((V)(0D))))).Put("col", ((V)("#1d1d20"))).V), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(z_1982, ((V)(4D)))).Put("a", ((V)(1.6))).Put("b", ((V)(1.6))).Put("n", ((V)(8D))).Put("rings", Arr(Arr(((V)((ToNum(x_1980) - 1.7))), ((V)(0D))), Arr(Add(x_1980, ((V)(1.7))), ((V)(0D))))).Put("col", CH_28).Put("mat", ((V)("metal"))).V));
}, 1, "", true));
}
InvokeC(o_1929, "push", ref _ic[234], Call(box_12, V.Undef, ((V)(CX_1907)), ((V)(BY_1909)), ((V)(0D)), ((V)(52D)), ((V)(BH_1908)), ((V)(38D)), body_1906, Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(CX_1907)), ((V)((Y0_1910 - 3D))), ((V)(0D)), ((V)(54D)), ((V)(3D)), ((V)(40D)), fr_1905, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(slab_16, V.Undef, ((V)(CX_1907)), ((V)((BY_1909 + 5D))), ((V)(19.4)), ((V)(40D)), ((V)((BH_1908 - 13D))), ((V)(0.8)), Call(shade_21, V.Undef, body_1906, ((V)(1.08))), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(CX_1907)), ((V)((BY_1909 + 2D))), ((V)(19.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.6)), fr_1905, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
if (Truthy(royal_1903)) {
InvokeC(o_1929, "push", ref _ic[235], Call(slab_16, V.Undef, ((V)(CX_1907)), ((V)((BY_1909 + 9D))), ((V)(20.2)), ((V)(30D)), ((V)((BH_1908 - 21D))), ((V)(0.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(6D))).Put("noOut", ((V)(1D))).V)), Call(slab_16, V.Undef, ((V)(CX_1907)), ((V)((BY_1909 + 11D))), ((V)(20.5)), ((V)(26D)), ((V)((BH_1908 - 25D))), ((V)(0.4)), body_1906, NewObj(2).Put("r", ((V)(5D))).Put("noOut", ((V)(1D))).V));
InvokeC(Arr(Arr(((V)((-26D))), ((V)((-19D)))), Arr(((V)(26D)), ((V)((-19D)))), Arr(((V)((-26D))), ((V)(19D))), Arr(((V)(26D)), ((V)(19D)))), "forEach", ref _ic[237], Fn((V _arrowThis1995, int _argc1984, V _a1986, V _a1987, V _a1988, V _a1989, V[] _rest1985) => {
V x_1992 = default;
V z_1994 = default;
{ V _t1990 = ListOf(_a1986);
{ V _t1991 = GetIdx(_t1990, 0D);
x_1992 = _t1991; }
{ V _t1993 = GetIdx(_t1990, 1D);
z_1994 = _t1993; }
}
return InvokeC(o_1929, "push", ref _ic[236], Call(ball_15, V.Undef, x_1992, ((V)((Y0_1910 - 2D))), z_1994, ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
}, 1, "", true));
}
}
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[239], Fn((V _arrowThis2007, int _argc1996, V _a1998, V _a1999, V _a2000, V _a2001, V[] _rest1997) => {
V a_2004 = default;
V b_2006 = default;
{ V _t2002 = ListOf(_a1998);
{ V _t2003 = GetIdx(_t2002, 0D);
a_2004 = _t2003; }
{ V _t2005 = GetIdx(_t2002, 1D);
b_2006 = _t2005; }
}
return InvokeC(o_1929, "push", ref _ic[238], Call(cyl_14, V.Undef, ((V)((CX_1907 + ((ToNum(a_2004) * W_1911) / 2D)))), ((V)(Y0_1910)), ((V)(((ToNum(b_2006) * D_1912) / 2D))), ((V)(1.4)), ((V)(H_1913)), fr_1905, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 1, "", true));
InvokeC(o_1929, "push", ref _ic[240], Call(box_12, V.Undef, ((V)(CX_1907)), ((V)(Y0_1910)), ((V)(0D)), ((V)((W_1911 + 4D))), ((V)(1.6)), ((V)((D_1912 + 4D))), fr_1905, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
Call(heap_60, V.Undef, o_1929, ((V)((CX_1907 + 1D))), ((V)((Y0_1910 + 7D))), ((V)(2D)), ((V)(18D)), ((V)(12D)), ((V)(7D)), ((V)(26D)), ((V)(JsStrBuf.Begin().S("pc").V(GetC(S_1901, "nm", ref _ic[241])).End())), ((V)(1D)));
InvokeC(o_1929, "push", ref _ic[242], Call(cyl_14, V.Undef, ((V)((CX_1907 - 4D))), ((V)((Y0_1910 + 34D))), ((V)((-4D))), ((V)(0.8)), ((V)(8D)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)), Call(cyl_14, V.Undef, ((V)((CX_1907 - 4D))), ((V)((Y0_1910 + 23D))), ((V)((-4D))), ((V)(8.6)), ((V)(9D)), (Truthy(royal_1903) ? GOLD_27 : ((V)("#c9d3d8"))), Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_14, V.Undef, ((V)((CX_1907 - 4D))), ((V)((Y0_1910 + 32D))), ((V)((-4D))), ((V)(9D)), ((V)(1.2)), ((V)("#9aa3a8")), Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2015, int _argc2008, V i_2014, V _a2011, V _a2012, V _a2013, V[] _rest2009) => {
return InvokeSpread(o_1929, "push", new ArrBuilder().Spread(Call(kern_59, V.Undef, ((V)(((CX_1907 - 4D) + ((ToNum(i_2014) - 2D) * 2.6)))), ((V)((Y0_1910 + 32.4))), ((V)(((-4D) + ((ToNum(i_2014) % 2D) * 2D)))), ((V)(0.85)), i_2014)).V);
}, 1, "", true));
InvokeC(o_1929, "push", ref _ic[243], Call(ball_15, V.Undef, ((V)((CX_1907 + 12D))), ((V)((Y0_1910 + 36D))), ((V)(6D)), ((V)(2.6)), ((V)("#ffe9a0")), Call(em_25, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
InvokeC(o_1929, "push", ref _ic[244], Call(box_12, V.Undef, ((V)(CX_1907)), ((V)((Y0_1910 + 1.6))), ((V)(0D)), ((V)(W_1911)), ((V)((H_1913 - 1.6))), ((V)(D_1912)), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.16))).V)));
InvokeC(o_1929, "push", ref _ic[245], Call(box_12, V.Undef, ((V)(CX_1907)), ((V)((Y0_1910 + H_1913))), ((V)(0D)), ((V)((W_1911 + 6D))), ((V)(3D)), ((V)((D_1912 + 6D))), fr_1905, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(CX_1907)), ((V)(((Y0_1910 + H_1913) + 3D))), ((V)(0D)), ((V)((W_1911 + 2D))), ((V)(4D)), ((V)((D_1912 + 2D))), body_1906, Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(slab_16, V.Undef, ((V)(CX_1907)), ((V)(((Y0_1910 + H_1913) + 7D))), ((V)(0D)), ((V)((W_1911 - 4D))), ((V)(13D)), ((V)(3D)), ((V)((Truthy(royal_1903) ? "#7f2030" : "#d9363b"))), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(slab_16, V.Undef, ((V)(CX_1907)), ((V)(((Y0_1910 + H_1913) + 8.2))), ((V)(1.6)), ((V)((W_1911 - 7D))), ((V)(10.6)), ((V)(0.4)), (Truthy(royal_1903) ? GOLD_27 : ((V)("#ffffff"))), NewObj(2).Put("r", ((V)(2D))).Put("noOut", ((V)(1D))).V));
if (Truthy(royal_1903)) {
InvokeSpread(o_1929, "push", new ArrBuilder().Add(Call(ball_15, V.Undef, ((V)(CX_1907)), ((V)(((Y0_1910 + H_1913) + 22D))), ((V)(0D)), ((V)(3.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(4D))).V))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[246], Fn((V _arrowThis2023, int _argc2016, V s_2022, V _a2019, V _a2020, V _a2021, V[] _rest2017) => {
return Call(ball_15, V.Undef, ((V)((CX_1907 + (ToNum(s_2022) * 20D)))), ((V)(((Y0_1910 + H_1913) + 20D))), ((V)(0D)), ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(3D))).V));
}, 1, "", true))).V);
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2031, int _argc2024, V i_2030, V _a2027, V _a2028, V _a2029, V[] _rest2025) => {
return InvokeC(o_1929, "push", ref _ic[247], Call(cyl_14, V.Undef, ((V)(((CX_1907 - 8D) + (ToNum(i_2030) * 4D)))), ((V)(((Y0_1910 + H_1913) + 19.6))), ((V)(0D)), ((V)(1D)), ((V)((4D + ((ToNum(i_2030) % 2D) * 2D)))), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(6D))).Put("top", ((V)(0.9))).V)));
}, 1, "", true));
}
if (Truthy(conc_1904)) {
double nx_2032 = 0;
V R_2033 = default;
nx_2032 = 28D;
InvokeC(o_1929, "push", ref _ic[248], Call(box_12, V.Undef, ((V)(nx_2032)), ((V)(BH_1908)), ((V)(0D)), ((V)(34D)), ((V)(3D)), ((V)(26D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(nx_2032)), ((V)((BH_1908 + 3D))), ((V)(0D)), ((V)(32D)), ((V)(1D)), ((V)(24D)), ((V)("#3a3c48")), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
R_2033 = Call(rng_50, V.Undef, ((V)("nacho")));
Call(rep_39, V.Undef, ((V)(16D)), Fn((V _arrowThis2041, int _argc2034, V i_2040, V _a2037, V _a2038, V _a2039, V[] _rest2035) => {
return InvokeC(o_1929, "push", ref _ic[249], Call(solid_11, V.Undef, NewObj(8).Put("ax", ((V)("y"))).Put("sh", ((V)("poly"))).Put("c", Arr(((V)(((nx_2032 - 12D) + ((ToNum(i_2040) % 6D) * 4.8)))), ((V)((((-8D) + (System.Math.Floor((ToNum(i_2040) / 6D)) * 7D)) + (ToNum(Call(R_2033, V.Undef)) * 2D)))))).Put("pts", Arr(Arr(((V)(0D)), ((V)(3.4))), Arr(((V)(3D)), ((V)((-2D)))), Arr(((V)((-3D))), ((V)((-2D)))))).Put("yaw", ((V)(((ToNum(Call(R_2033, V.Undef)) * PI_31) * 2D)))).Put("rings", Arr(Arr(((V)(((BH_1908 + 4D) + ((ToNum(i_2040) % 3D) * 0.7)))), ((V)(0D))), Arr(((V)(((BH_1908 + 4.6) + ((ToNum(i_2040) % 3D) * 0.7)))), ((V)(0D))))).Put("col", ((V)((NumTruthy((ToNum(i_2040) % 4D)) ? "#f2c14a" : "#e8a83a")))).Put("mat", ((V)("paint"))).V));
}, 1, "", true));
InvokeC(o_1929, "push", ref _ic[250], Call(cyl_14, V.Undef, ((V)((nx_2032 + 8D))), ((V)((BH_1908 + 4D))), ((V)(4D)), ((V)(4.4)), ((V)(2.6)), ((V)("#ffffff")), Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_14, V.Undef, ((V)((nx_2032 + 8D))), ((V)((BH_1908 + 6.2))), ((V)(4D)), ((V)(3.8)), ((V)(0.6)), ((V)("#f6b62c")), NewObj(1).Put("n", ((V)(12D))).V));
Invoke(o_1929, "push", Call(cyl_14, V.Undef, ((V)((nx_2032 + 12D))), ((V)((BH_1908 + 4D))), ((V)((-8D))), ((V)(6D)), ((V)(16D)), ((V)("#f2d64a")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_14, V.Undef, ((V)((nx_2032 + 12D))), ((V)((BH_1908 + 20D))), ((V)((-8D))), ((V)(4D)), ((V)(3D)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_14, V.Undef, ((V)((nx_2032 + 12D))), ((V)((BH_1908 + 23D))), ((V)((-8D))), ((V)(1D)), ((V)(6D)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(box_12, V.Undef, ((V)((nx_2032 + 12D))), ((V)((BH_1908 + 28D))), ((V)((-4D))), ((V)(3D)), ((V)(2.4)), ((V)(9D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((nx_2032 + 12D))), ((V)((BH_1908 + 25D))), ((V)(1D)), ((V)(1.6)), ((V)(4D)), ((V)(1.6)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
}
return o_1929;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2049, int _argc2042, V c_2048, V _a2045, V _a2046, V _a2047, V[] _rest2043) => {
V top_2050 = default;
JsStrBuf f_2051 = null;
V g_2052 = default;
top_2050 = InvokeC(c_2048, "p", ref _ic[251], ((V)((CX_1907 - 4D))), ((V)((Y0_1910 + 33.4))), ((V)((-4D))));
f_2051 = new JsStrBuf("");
f_2051.S("<g transform=\"").V(Call(plane_45, V.Undef, GetC(c_2048, "p", ref _ic[252]), ((V)(1.9)), ((V)(((Y0_1910 + H_1913) + 18.8))))).S(" translate(").N(CX_1907).S(" 0)\"><text x=\"0\" y=\"8.2\" text-anchor=\"middle\" font-family=\"Georgia, 'Times New Roman', serif\" font-weight=\"700\" font-size=\"7.4\" textLength=\"").N((W_1911 - 12D)).S("\" lengthAdjust=\"spacingAndGlyphs\" fill=\"").S((Truthy(royal_1903) ? "#7f2030" : "#d9363b")).S("\">POPCORN</text></g>");
Call(rep_39, V.Undef, ((V)(7D)), Fn((V _arrowThis2060, int _argc2053, V i_2059, V _a2056, V _a2057, V _a2058, V[] _rest2054) => {
V end_2061 = default;
V d_2062 = default;
double bg_2063 = 0;
Tup mid_2064 = default;
end_2061 = InvokeC(c_2048, "p", ref _ic[253], ((V)((CX_1907 + ((ToNum(i_2059) - 3D) * 4.4)))), ((V)((Y0_1910 + 12D))), ((V)((((ToNum(i_2059) % 3D) * 3D) - 1D))));
d_2062 = InvokeC(((V)((1.5 + ((ToNum(i_2059) % 3D) * 0.25)))), "toFixed", ref _ic[254], ((V)(2D)));
bg_2063 = (-ToNum(InvokeC(((V)((ToNum(i_2059) * 0.31))), "toFixed", ref _ic[255], ((V)(2D)))));
mid_2064 = new Tup(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetIdx(top_2050, 0D), GetIdx(end_2061, 0D))) / 2D)))), Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(top_2050, 1D)) - ((10D + ((ToNum(i_2059) % 2D) * 6D)) * ToNum(GetC(c_2048, "k", ref _ic[256]))))))));
f_2051.S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((1.5 * ToNum(GetC(c_2048, "k", ref _ic[257]))))))).S("\" fill=\"#fff6dc\" stroke=\"#e8c870\" stroke-width=\"0.3\"><animateMotion dur=\"").V(d_2062).S("s\" begin=\"").N(bg_2063).S("s\" repeatCount=\"indefinite\" keyPoints=\"0;1\" keyTimes=\"0;1\" path=\"M").V(Call(P2_42, V.Undef, top_2050)).S("Q").V(mid_2064.Get(0)).S(" ").V(mid_2064.Get(1)).S(" ").V(Call(P2_42, V.Undef, end_2061)).S("\"/>").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), d_2062, ((V)(bg_2063)), ((V)("0;0.1;0.85;1")))).S("</circle>");
return default;
}, 1, "", true));
g_2052 = InvokeC(c_2048, "p", ref _ic[258], ((V)(CX_1907)), ((V)((Y0_1910 + 24D))), ((V)(0D)));
f_2051.S("<ellipse cx=\"").V(GetIdx(InvokeC(Call(P2_42, V.Undef, g_2052), "split", ref _ic[259], ((V)(" "))), 0D)).S("\" cy=\"").V(GetIdx(InvokeC(Call(P2_42, V.Undef, g_2052), "split", ref _ic[260], ((V)(" "))), 1D)).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((22D * ToNum(GetC(c_2048, "k", ref _ic[261]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((18D * ToNum(GetC(c_2048, "k", ref _ic[262]))))))).S("\" fill=\"#ffd66b\" opacity=\"0.1\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.05;0.18;0.05")), ((V)(1.6)))).S("</ellipse>");
if (Truthy(royal_1903)) {
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2072, int _argc2065, V i_2071, V _a2068, V _a2069, V _a2070, V[] _rest2066) => {
return ((V)(f_2051.V(Call(spark_52, V.Undef, c_2048, ((V)(((CX_1907 - 18D) + (ToNum(i_2071) * 18D)))), ((V)(((Y0_1910 + H_1913) + 18D))), ((V)(2D)), ((V)(0.7)), ((V)(((-ToNum(i_2071)) * 0.6))), ((V)("#fff1c4")))).Str));
}, 1, "", true));
}
if (Truthy(conc_1904)) {
f_2051.V(Call(steam_51, V.Undef, c_2048, ((V)(28D)), ((V)((BH_1908 + 6D))), ((V)(0D)), ((V)(0.7)), ((V)(3D))));
}
return NewObj(1).Put("front", ((V)(f_2051.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "candyBar", Fn((V _arrowThis2080, int _argc2073, V S_2079, V _a2076, V _a2077, V _a2078, V[] _rest2074) => {
return NewObj(5).Put("w", ((V)(120D))).Put("d", ((V)(48D))).Put("glow", Fn((V _arrowThis2087, int _argc2081, V _a2083, V _a2084, V _a2085, V _a2086, V[] _rest2082) => {
return NewObj(3).Put("y", ((V)(70D))).Put("r", ((V)(60D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis2095, int _argc2088, V P_2094, V _a2091, V _a2092, V _a2093, V[] _rest2089) => {
V o_2096 = default;
V CC_2097 = default;
o_2096 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(116D)), ((V)(6D)), ((V)(42D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-4D))), ((V)(112D)), ((V)(44D)), ((V)(34D)), ((V)("#f1eee8")), Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(4D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(50D)), ((V)((-2D))), ((V)(116D)), ((V)(3D)), ((V)(40D)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
CC_2097 = Arr(Arr(((V)("#ff6ad5")), ((V)("#ffd66b"))), Arr(((V)("#6ac8ff")), ((V)("#ffffff"))), Arr(((V)("#a6f06a")), ((V)("#ff9d4a"))), Arr(((V)("#d9363b")), ((V)("#7a4a28"))));
InvokeC(CC_2097, "forEach", ref _ic[266], Fn((V _arrowThis2110, int _argc2098, V _a2100, V i_2104, V _a2102, V _a2103, V[] _rest2099) => {
double x_2111 = 0;
V a_2107 = default;
V b_2109 = default;
{ V _t2105 = ListOf(_a2100);
{ V _t2106 = GetIdx(_t2105, 0D);
a_2107 = _t2106; }
{ V _t2108 = GetIdx(_t2105, 1D);
b_2109 = _t2108; }
}
x_2111 = ((-42D) + (ToNum(i_2104) * 18D));
InvokeC(o_2096, "push", ref _ic[263], Call(cyl_14, V.Undef, ((V)(x_2111)), ((V)(53D)), ((V)((-8D))), ((V)(7D)), ((V)(4D)), ((V)("#3a3c48")), Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_14, V.Undef, ((V)(x_2111)), ((V)(57D)), ((V)((-8D))), ((V)(6.6)), ((V)(38D)), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("op", ((V)(0.25))).V)), Call(cyl_14, V.Undef, ((V)(x_2111)), ((V)(95D)), ((V)((-8D))), ((V)(7.2)), ((V)(3D)), ((V)("#3a3c48")), Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)));
Call(rep_39, V.Undef, ((V)(13D)), Fn((V _arrowThis2119, int _argc2112, V j_2118, V _a2115, V _a2116, V _a2117, V[] _rest2113) => {
return InvokeC(o_2096, "push", ref _ic[264], Call(ball_15, V.Undef, ((V)((x_2111 + (((ToNum(j_2118) % 3D) - 1D) * 3.4)))), ((V)(((57.4 + (System.Math.Floor((ToNum(j_2118) / 3D)) * 5.2)) + (ToNum(j_2118) % 2D)))), ((V)(((-8D) + ((((ToNum(j_2118) * 7D) % 3D) - 1D) * 2.6)))), ((V)(2.2)), (NumTruthy((ToNum(j_2118) % 2D)) ? a_2107 : b_2109), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 1, "", true));
InvokeC(o_2096, "push", ref _ic[265], Call(box_12, V.Undef, ((V)(x_2111)), ((V)(40D)), ((V)(13.6)), ((V)(7D)), ((V)(6D)), ((V)(3D)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
return default;
}, 2, "", true));
Call(bucket_71, V.Undef, o_2096, ((V)(36D)), ((V)(53D)), ((V)((-6D))), ((V)(10D)), ((V)(18D)), ((V)("cbb")));
Call(bucket_71, V.Undef, o_2096, ((V)(18D)), ((V)(53D)), ((V)(8D)), ((V)(7D)), ((V)(13D)), ((V)("cbs")));
InvokeC(o_2096, "push", ref _ic[267], Call(slab_16, V.Undef, ((V)(40D)), ((V)(18D)), ((V)(13.2)), ((V)(30D)), ((V)(20D)), ((V)(0.6)), ((V)("#1d2030")), NewObj(1).Put("r", ((V)(2D))).V), Call(slab_16, V.Undef, ((V)(40D)), ((V)(19.5)), ((V)(13.6)), ((V)(26D)), ((V)(17D)), ((V)(0.2)), ((V)("#6ac8ff")), Call(em_25, V.Undef, NewObj(2).Put("r", ((V)(1.5))).Put("op", ((V)(0.6))).V)));
return o_2096;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2127, int _argc2120, V c_2126, V _a2123, V _a2124, V _a2125, V[] _rest2121) => {
JsStrBuf f_2128 = null;
f_2128 = new JsStrBuf("");
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _ic[271], Fn((V _arrowThis2136, int _argc2129, V i_2135, V _a2132, V _a2133, V _a2134, V[] _rest2130) => {
double x_2137 = 0;
V a_2138 = default;
V b_2139 = default;
x_2137 = ((-42D) + (ToNum(i_2135) * 18D));
a_2138 = InvokeC(c_2126, "p", ref _ic[268], ((V)(x_2137)), ((V)(44D)), ((V)(14D)));
b_2139 = InvokeC(c_2126, "p", ref _ic[269], ((V)(x_2137)), ((V)(38D)), ((V)(16D)));
f_2128.S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(GetC(c_2126, "k", ref _ic[270]))))))).S("\" fill=\"").V(GetK(Arr(((V)("#ff6ad5")), ((V)("#6ac8ff")), ((V)("#a6f06a")), ((V)("#d9363b"))), i_2135)).S("\"><animateMotion dur=\"2.4s\" begin=\"").N(((-ToNum(i_2135)) * 0.6)).S("s\" repeatCount=\"indefinite\" path=\"M").V(Call(P2_42, V.Undef, a_2138)).S("L").V(Call(P2_42, V.Undef, b_2139)).S("\"/>").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("1;1;0")), ((V)(2.4)), ((V)(((-ToNum(i_2135)) * 0.6))))).S("</circle>");
return default;
}, 1, "", true));
f_2128.S("<g transform=\"").V(Call(plane_45, V.Undef, GetC(c_2126, "p", ref _ic[272]), ((V)(14D)), ((V)(35D)))).S(" translate(40 0)\"><text x=\"0\" y=\"0\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"4\" fill=\"#ffffff\">PICK A TREAT").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("1;0.4;1")), ((V)(1.6)))).S("</text></g>");
return NewObj(1).Put("front", ((V)(f_2128.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
holoFig_72 = Fn((V _arrowThis2152, int _argc2140, V c_2146, V x_2147, V y_2148, V z_2149, V[] _rest2141) => {
V q_2153 = default;
double u_2154 = 0;
V body_2155 = default;
V scan_2156 = default;
V s_2150 = default;
V dur_2151 = default;
s_2150 = (_argc2140 > 4 ? _rest2141[0] : V.Undef);
dur_2151 = (_argc2140 > 5 ? _rest2141[1] : V.Undef);
q_2153 = InvokeC(c_2146, "p", ref _ic[273], x_2147, y_2148, z_2149);
u_2154 = (ToNum(GetC(c_2146, "k", ref _ic[274])) * ToNum(s_2150));
body_2155 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, ((V)((15D * u_2154))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((13D * u_2154))))).S("\" fill=\"url(#hgB)\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * u_2154))))).S("\"/>").V(InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[275], Fn((V _arrowThis2164, int _argc2157, V sg_2163, V _a2160, V _a2161, V _a2162, V[] _rest2158) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(sg_2163) * 9D) * u_2154))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-13D) * u_2154))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2154))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.5 * u_2154))))).S("\" fill=\"url(#hgB)\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * u_2154))))).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[276], ((V)("")))).S("<ellipse cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2154))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((8D * u_2154))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6D * u_2154))))).S("\" fill=\"#e8fdff\" opacity=\"0.35\"/>").V(InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[277], Fn((V _arrowThis2172, int _argc2165, V sg_2171, V _a2168, V _a2169, V _a2170, V[] _rest2166) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(sg_2171) * 5D) * u_2154))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-3D) * u_2154))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * u_2154))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * u_2154))))).S("\" fill=\"#0a3a52\"/>").End()));
}, 1, "", true)), "join", ref _ic[278], ((V)("")))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-3D) * u_2154))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * u_2154))))).S("Q0 ").V(Call(f1_23, V.Undef, ((V)((5D * u_2154))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3D * u_2154))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * u_2154))))).S("\" fill=\"none\" stroke=\"#0a3a52\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * u_2154))))).S("\" stroke-linecap=\"round\"/>").V(InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[279], Fn((V _arrowThis2180, int _argc2173, V sg_2179, V _a2176, V _a2177, V _a2178, V[] _rest2174) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_23, V.Undef, ((V)(((ToNum(sg_2179) * 14D) * u_2154))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * u_2154))))).S(")\"><g>").V(Call(at_41, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N((ToNum(sg_2179) * 10D)).S(";").N((ToNum(sg_2179) * (-40D))).S(";").N((ToNum(sg_2179) * 10D)).End())), ((V)(0.8)), ((V)((GtN(sg_2179, 0D) ? (-0.4) : 0D))))).S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(sg_2179) * 3D) * u_2154))))).S("\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2154))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * u_2154))))).S("\" fill=\"url(#hgB)\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * u_2154))))).S("\"/></g></g>").End()));
}, 1, "", true)), "join", ref _ic[280], ((V)("")))).End()));
scan_2156 = ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#hgC)\" opacity=\"0.5\"><g>").V(Call(at_41, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(f1_23, V.Undef, ((V)(((-14D) * u_2154))))).S(";0 ").V(Call(f1_23, V.Undef, ((V)((14D * u_2154))))).End())), ((V)(1.6)))).V(InvokeC(Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis2188, int _argc2181, V i_2187, V _a2184, V _a2185, V _a2186, V[] _rest2182) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-20D) * u_2154))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((((-28D) + (ToNum(i_2187) * 7D)) * u_2154))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((40D * u_2154))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * u_2154))))).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _ic[281], ((V)("")))).S("</g></g>").End()));
return NewObj(2).Put("defs", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hgB\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#e8fdff\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#4fc8f0\" stop-opacity=\"0.35\"/></radialGradient><clipPath id=\"hgC\"><ellipse cx=\"0\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, ((V)((15D * u_2154))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((13D * u_2154))))).S("\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-9D) * u_2154))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-13D) * u_2154))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2154))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.5 * u_2154))))).S("\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)((9D * u_2154))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-13D) * u_2154))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2154))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.5 * u_2154))))).S("\"/></clipPath>").End()))).Put("svg", ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_2153)).S(")\"><g>").V(Call(at_41, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-5D) * u_2154))))).S(";0 0").End())), ((V)(1.6)))).S("<g>").V(Call(at_41, V.Undef, ((V)("scale")), ((V)("1 1;0.12 1;-1 1;0.12 1;1 1")), (dur_2151 is var _t2189 && Truthy(_t2189) ? _t2189 : ((V)(6D))))).S("<g>").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.9;0.9;0.4;0.9;0.9;0.6;0.9")), ((V)(3.2)), ((V)(0D)), ((V)("0;0.42;0.45;0.48;0.8;0.82;1")))).V(body_2155).V(scan_2156).S("</g></g></g></g>").End()))).V;
return default;
}, 6, "", true);
ringH_73 = Fn((V _arrowThis2205, int _argc2190, V c_2196, V y_2197, V cz_2198, V r_2199, V[] _rest2191) => {
V col_2200 = default;
V w_2201 = default;
V dash_2202 = default;
V d_2203 = default;
V rev_2204 = default;
col_2200 = (_argc2190 > 4 ? _rest2191[0] : V.Undef);
w_2201 = (_argc2190 > 5 ? _rest2191[1] : V.Undef);
dash_2202 = (_argc2190 > 6 ? _rest2191[2] : V.Undef);
d_2203 = (_argc2190 > 7 ? _rest2191[3] : V.Undef);
rev_2204 = (_argc2190 > 8 ? _rest2191[4] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_2196, "p", ref _ic[282]), y_2197)).S(" translate(0 ").V(cz_2198).S(")\"><ellipse rx=\"").V(r_2199).S("\" ry=\"").V(r_2199).S("\" fill=\"none\" stroke=\"").V(col_2200).S("\" stroke-width=\"").V(w_2201).S("\" stroke-dasharray=\"").V(dash_2202).S("\" filter=\"url(#gw2)\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;").S((Truthy(rev_2204) ? "" : "-")).V(Call(f1_23, V.Undef, ((V)(((2D * PI_31) * ToNum(r_2199)))))).End())), d_2203)).S("</ellipse></g>").End()));
}, 9, "", true);
holo0_74 = GetC(N_24, "holo", ref _ic[283]);
Set(N_24, "holo", Fn((V _arrowThis2213, int _argc2206, V S_2212, V _a2209, V _a2210, V _a2211, V[] _rest2207) => {
V D_2214 = default;
V f0_2215 = default;
D_2214 = Call(holo0_74, V.Undef, S_2212);
f0_2215 = GetC(D_2214, "fx", ref _ic[284]);
Set(D_2214, "fx", Fn((V _arrowThis2223, int _argc2216, V c_2222, V _a2219, V _a2220, V _a2221, V[] _rest2217) => {
V F_2224 = default;
JsStrBuf f_2225 = null;
V a_2226 = default;
V b_2227 = default;
V defs_2228 = default;
F_2224 = (Truthy(f0_2215) ? (Call(f0_2215, V.Undef, c_2222) is var _t2229 && Truthy(_t2229) ? _t2229 : NewObj(0).V) : NewObj(0).V);
f_2225 = new JsStrBuf("");
f_2225.V(Add(Add(Call(ringH_73, V.Undef, c_2222, ((V)(30D)), ((V)(0D)), ((V)(26D)), ((V)("#c9f4ff")), ((V)(0.9)), ((V)("6 4")), ((V)(4D))), Call(ringH_73, V.Undef, c_2222, ((V)(60D)), ((V)(0D)), ((V)(30D)), ((V)("#8fe8ff")), ((V)(0.9)), ((V)("3 5")), ((V)(3D)), ((V)(1D)))), Call(ringH_73, V.Undef, c_2222, ((V)(84D)), ((V)(0D)), ((V)(31D)), ((V)("#e8fdff")), ((V)(0.6)), ((V)("10 8")), ((V)(5D)))));
a_2226 = InvokeC(c_2222, "p", ref _ic[285], ((V)(0D)), ((V)(8D)), ((V)(0D)));
b_2227 = InvokeC(c_2222, "p", ref _ic[286], ((V)(0D)), ((V)(86D)), ((V)(0D)));
f_2225.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, a_2226)).S(")\"><ellipse cx=\"0\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, ((V)((24D * ToNum(GetC(c_2222, "k", ref _ic[287]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((24D * ToNum(GetC(c_2222, "k", ref _ic[288]))) * ToNum(GetC(X_9, "SA", ref _ic[289]))))))).S("\" fill=\"#c9f4ff\" opacity=\"0.5\">").V(Call(at_41, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(b_2227, 1D)) - ToNum(GetIdx(a_2226, 1D))))))).End())), ((V)(2.4)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.6;0.6;0")), ((V)(2.4)))).V(Call(an_40, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((24D * ToNum(GetC(c_2222, "k", ref _ic[290]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((32D * ToNum(GetC(c_2222, "k", ref _ic[291]))))))).End())), ((V)(2.4)))).S("</ellipse></g>");
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis2237, int _argc2230, V i_2236, V _a2233, V _a2234, V _a2235, V[] _rest2231) => {
return ((V)(f_2225.V(Call(spark_52, V.Undef, c_2222, ((V)((((ToNum(i_2236) % 3D) - 1D) * 18D))), ((V)((20D + (ToNum(i_2236) * 11D)))), ((V)(((NumTruthy((ToNum(i_2236) % 2D)) ? 1D : (-1D)) * 8D))), ((V)(0.6)), ((V)(((-ToNum(i_2236)) * 0.5))), ((V)("#e8fdff")), ((V)(2.4)))).Str));
}, 1, "", true));
defs_2228 = Add((GetC(F_2224, "defs", ref _ic[292]) is var _t2238 && Truthy(_t2238) ? _t2238 : ((V)(""))), GLOW_48);
if (Truthy(InvokeC(NewRegExp(RX11, "mascot|dancer|idol|stage", ""), "test", ref _ic[294], GetC(S_2212, "nm", ref _ic[293])))) {
V H_2239 = default;
H_2239 = Call(holoFig_72, V.Undef, c_2222, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(1.15)), ((V)(5D)));
defs_2228 = Add(defs_2228, GetC(H_2239, "defs", ref _ic[295]));
f_2225.V(GetC(H_2239, "svg", ref _ic[296]));
}
return Object_assign(NewObj(0).V, F_2224, NewObj(2).Put("defs", defs_2228).Put("front", ((V)(JsStrBuf.Begin().V((GetC(F_2224, "front", ref _ic[297]) is var _t2240 && Truthy(_t2240) ? _t2240 : ((V)("")))).S(f_2225.Str).End()))).V);
return default;
}, 1, "", true));
return D_2214;
return default;
}, 1, "", true));
Set(N_24, "holoStage", Fn((V _arrowThis2248, int _argc2241, V S_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
return NewObj(5).Put("w", ((V)(160D))).Put("d", ((V)(120D))).Put("glow", Fn((V _arrowThis2255, int _argc2249, V _a2251, V _a2252, V _a2253, V _a2254, V[] _rest2250) => {
return NewObj(3).Put("y", ((V)(60D))).Put("r", ((V)(92D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis2263, int _argc2256, V P_2262, V _a2259, V _a2260, V _a2261, V[] _rest2257) => {
V o_2264 = default;
o_2264 = Arr();
InvokeC(o_2264, "push", ref _ic[298], Call(arcW_18, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(76D)), ((V)(58D)), ((V)(10D)), ((V)(4D)), ((V)((PI_31 * 1.02))), ((V)((PI_31 * 1.98))), ((V)("#23252e")), Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)));
Call(rep_39, V.Undef, ((V)(11D)), Fn((V _arrowThis2272, int _argc2265, V i_2271, V _a2268, V _a2269, V _a2270, V[] _rest2266) => {
double t_2273 = 0;
double x_2274 = 0;
double z_2275 = 0;
double h_2276 = 0;
t_2273 = (PI_31 * (1.06 + ((0.88 * ToNum(i_2271)) / 10D)));
x_2274 = (FdLibm.Cos(t_2273) * 70D);
z_2275 = (4D + (FdLibm.Sin(t_2273) * 53D));
h_2276 = ((52D + (62D * Pow(FdLibm.Sin(((PI_31 * ToNum(Add(i_2271, ((V)(0.5))))) / 11D)), 1.4))) + ((ToNum(i_2271) % 2D) * 8D));
InvokeC(o_2264, "push", ref _ic[299], Call(box_12, V.Undef, ((V)(x_2274)), ((V)(4D)), ((V)(z_2275)), ((V)(16D)), ((V)(h_2276)), ((V)(3.2)), ((V)((NumTruthy((ToNum(i_2271) % 2D)) ? "#6b4226" : "#7d5232"))), Call(wd_35, V.Undef, NewObj(2).Put("yaw", ((V)(t_2273))).Put("r", ((V)(1.4))).V)), Call(box_12, V.Undef, ((V)(x_2274)), ((V)((4D + h_2276))), ((V)(z_2275)), ((V)(16.4)), ((V)(1.4)), ((V)(3.6)), ((V)("#8fe8ff")), Call(em_25, V.Undef, NewObj(2).Put("yaw", ((V)(t_2273))).Put("r", ((V)(0.6))).V)));
return default;
}, 1, "", true));
Invoke(o_2264, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(48D)), ((V)(6D)), ((V)("#1d1f28")), Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(30D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(14D)), ((V)(47D)), ((V)(1.2)), CH_28, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(30D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(7.2)), ((V)(14D)), ((V)(44D)), ((V)(4D)), ((V)("#2a2d3a")), Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(30D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(11.2)), ((V)(14D)), ((V)(36D)), ((V)(0.8)), ((V)("#8fe8ff")), Call(em_25, V.Undef, NewObj(2).Put("n", ((V)(30D))).Put("op", ((V)(0.9))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(11.2)), ((V)(14D)), ((V)(22D)), ((V)(1.4)), ((V)("#c9f4ff")), Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)));
Call(rep_39, V.Undef, ((V)(12D)), Fn((V _arrowThis2284, int _argc2277, V i_2283, V _a2280, V _a2281, V _a2282, V[] _rest2278) => {
double a_2285 = 0;
a_2285 = (((ToNum(i_2283) / 12D) * 2D) * PI_31);
InvokeC(o_2264, "push", ref _ic[300], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_2285) * 41D))), ((V)(11.2)), ((V)((14D + (FdLibm.Sin(a_2285) * 41D)))), ((V)(1.3)), ((V)("#8fe8ff")), Call(em_25, V.Undef, NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V)));
return default;
}, 1, "", true));
return o_2264;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2293, int _argc2286, V c_2292, V _a2289, V _a2290, V _a2291, V[] _rest2287) => {
V e_2294 = default;
V tp_2295 = default;
V u_2296 = default;
JsStrBuf f_2297 = null;
JsStrBuf under_2298 = null;
V H_2299 = default;
e_2294 = InvokeC(c_2292, "p", ref _ic[301], ((V)(0D)), ((V)(12D)), ((V)(14D)));
tp_2295 = InvokeC(c_2292, "p", ref _ic[302], ((V)(0D)), ((V)(104D)), ((V)(14D)));
u_2296 = GetC(c_2292, "k", ref _ic[303]);
f_2297 = new JsStrBuf("");
under_2298 = new JsStrBuf("");
f_2297.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(e_2294, 0D)) - (30D * ToNum(u_2296))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(e_2294, 1D))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(tp_2295, 0D)) - (40D * ToNum(u_2296))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(tp_2295, 1D))).S("L").V(Call(f1_23, V.Undef, Add(GetIdx(tp_2295, 0D), ((V)((40D * ToNum(u_2296))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(tp_2295, 1D))).S("L").V(Call(f1_23, V.Undef, Add(GetIdx(e_2294, 0D), ((V)((30D * ToNum(u_2296))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(e_2294, 1D))).S("Z\" fill=\"url(#hgCone)\" opacity=\"0.7\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.6;0.8;0.55")), ((V)(2.2)))).S("</path>");
f_2297.V(Add(Add(Call(ringH_73, V.Undef, c_2292, ((V)(22D)), ((V)(14D)), ((V)(30D)), ((V)("#c9f4ff")), ((V)(1D)), ((V)("8 5")), ((V)(4D))), Call(ringH_73, V.Undef, c_2292, ((V)(58D)), ((V)(14D)), ((V)(34D)), ((V)("#8fe8ff")), ((V)(1D)), ((V)("4 6")), ((V)(3D)), ((V)(1D)))), Call(ringH_73, V.Undef, c_2292, ((V)(94D)), ((V)(14D)), ((V)(38D)), ((V)("#e8fdff")), ((V)(0.7)), ((V)("14 9")), ((V)(6D)))));
H_2299 = Call(holoFig_72, V.Undef, c_2292, ((V)(0D)), ((V)(60D)), ((V)(14D)), ((V)(2.1)), ((V)(6D)));
f_2297.V(GetC(H_2299, "svg", ref _ic[304]));
Call(rep_39, V.Undef, ((V)(10D)), Fn((V _arrowThis2307, int _argc2300, V i_2306, V _a2303, V _a2304, V _a2305, V[] _rest2301) => {
double x_2308 = 0;
double z_2309 = 0;
V a_2310 = default;
V b_2311 = default;
V d_2312 = default;
x_2308 = (((ToNum(i_2306) % 5D) - 2D) * 12D);
z_2309 = (14D + (NumTruthy((ToNum(i_2306) % 2D)) ? 10D : (-10D)));
a_2310 = InvokeC(c_2292, "p", ref _ic[305], ((V)(x_2308)), ((V)(14D)), ((V)(z_2309)));
b_2311 = InvokeC(c_2292, "p", ref _ic[306], ((V)(x_2308)), ((V)(96D)), ((V)(z_2309)));
d_2312 = InvokeC(((V)((2.6 + ((ToNum(i_2306) % 3D) * 0.5)))), "toFixed", ref _ic[307], ((V)(1D)));
f_2297.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(a_2310, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(a_2310, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(u_2296)))))).S("\" fill=\"#e8fdff\">").V(Call(an_40, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(a_2310, 1D))).S(";").V(Call(f1_23, V.Undef, GetIdx(b_2311, 1D))).End())), d_2312, ((V)(((-ToNum(i_2306)) * 0.41))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_2312, ((V)(((-ToNum(i_2306)) * 0.41))))).S("</circle>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(11D)), Fn((V _arrowThis2320, int _argc2313, V i_2319, V _a2316, V _a2317, V _a2318, V[] _rest2314) => {
double t_2321 = 0;
double h_2322 = 0;
double x_2323 = 0;
double z_2324 = 0;
V a_2325 = default;
V b_2326 = default;
t_2321 = (PI_31 * (1.06 + ((0.88 * ToNum(i_2319)) / 10D)));
h_2322 = ((52D + (62D * Pow(FdLibm.Sin(((PI_31 * ToNum(Add(i_2319, ((V)(0.5))))) / 11D)), 1.4))) + ((ToNum(i_2319) % 2D) * 8D));
x_2323 = (FdLibm.Cos(t_2321) * 70D);
z_2324 = (4D + (FdLibm.Sin(t_2321) * 53D));
a_2325 = InvokeC(c_2292, "p", ref _ic[308], ((V)((x_2323 - (FdLibm.Cos(t_2321) * 8D)))), ((V)(((4D + h_2322) + 1.4))), ((V)((z_2324 - (FdLibm.Sin(t_2321) * 8D)))));
b_2326 = InvokeC(c_2292, "p", ref _ic[309], ((V)((x_2323 + (FdLibm.Cos(t_2321) * 8D)))), ((V)(((4D + h_2322) + 1.4))), ((V)((z_2324 + (FdLibm.Sin(t_2321) * 8D)))));
f_2297.S("<path d=\"M").V(Call(P2_42, V.Undef, a_2325)).S("L").V(Call(P2_42, V.Undef, b_2326)).S("\" stroke=\"#e8fdff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_2296)))))).S("\" stroke-linecap=\"round\" filter=\"url(#gw2)\" opacity=\"0.2\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.15;1;0.15")), ((V)(1.2)), ((V)(((-System.Math.Abs((ToNum(i_2319) - 5D))) * 0.12))))).V(Call(an_40, V.Undef, ((V)("stroke")), ((V)("#e8fdff;#8fe8ff;#b48cff;#e8fdff")), ((V)(4.8)))).S("</path>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2334, int _argc2327, V i_2333, V _a2330, V _a2331, V _a2332, V[] _rest2328) => {
return ((V)(under_2298.S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_2292, "p", ref _ic[310]), ((V)(0.4)))).S(" translate(0 14)\"><ellipse rx=\"50\" ry=\"50\" fill=\"none\" stroke=\"#8fe8ff\" stroke-width=\"1.4\">").V(Call(an_40, V.Undef, ((V)("rx")), ((V)("48;92")), ((V)(3D)), ((V)((-ToNum(i_2333)))))).V(Call(an_40, V.Undef, ((V)("ry")), ((V)("48;92")), ((V)(3D)), ((V)((-ToNum(i_2333)))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.7;0")), ((V)(3D)), ((V)((-ToNum(i_2333)))))).S("</ellipse></g>").Str));
}, 1, "", true));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(Add(GLOW_48, GetC(H_2299, "defs", ref _ic[311]))).S("<linearGradient id=\"hgCone\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8fe8ff\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#8fe8ff\" stop-opacity=\"0\"/></linearGradient>").End()))).Put("under", ((V)(under_2298.Str))).Put("front", ((V)(f_2297.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
VEL_75 = ((V)("#7f2030"));
VELD_76 = ((V)("#5e1622"));
IVORY_77 = ((V)("#f6efe0"));
MARB_78 = ((V)("#f2efea"));
veins_79 = Fn((V _arrowThis2350, int _argc2335, V o_2341, V R_2342, V x_2343, V y_2344, V[] _rest2336) => {
V z_2345 = default;
V w_2346 = default;
V d_2347 = default;
V n_2348 = default;
V col_2349 = default;
z_2345 = (_argc2335 > 4 ? _rest2336[0] : V.Undef);
w_2346 = (_argc2335 > 5 ? _rest2336[1] : V.Undef);
d_2347 = (_argc2335 > 6 ? _rest2336[2] : V.Undef);
n_2348 = (_argc2335 > 7 ? _rest2336[3] : V.Undef);
col_2349 = (_argc2335 > 8 ? _rest2336[4] : V.Undef);
return Call(rep_39, V.Undef, n_2348, Fn((V _arrowThis2357, int _argc2351, V _a2353, V _a2354, V _a2355, V _a2356, V[] _rest2352) => {
return InvokeC(o_2341, "push", ref _ic[312], Call(box_12, V.Undef, Add(x_2343, ((V)((((ToNum(Call(R_2342, V.Undef)) - 0.5) * ToNum(w_2346)) * 0.8)))), y_2344, Add(z_2345, ((V)((((ToNum(Call(R_2342, V.Undef)) - 0.5) * ToNum(d_2347)) * 0.7)))), ((V)((18D + (ToNum(Call(R_2342, V.Undef)) * 26D)))), ((V)(0.15)), ((V)(0.8)), (col_2349 is var _t2358 && Truthy(_t2358) ? _t2358 : ((V)("#c9b98a"))), NewObj(3).Put("yaw", ((V)(((ToNum(Call(R_2342, V.Undef)) - 0.5) * 1.6)))).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}, 0, "", true));
}, 9, "", true);
goldPost_80 = Fn((V _arrowThis2371, int _argc2359, V o_2365, V x_2366, V z_2367, V y_2368, V[] _rest2360) => {
V h_2369 = default;
V r_2370 = default;
h_2369 = (_argc2359 > 4 ? _rest2360[0] : V.Undef);
r_2370 = (_argc2359 > 5 ? _rest2360[1] : V.Undef);
return InvokeC(o_2365, "push", ref _ic[313], Call(cyl_14, V.Undef, x_2366, y_2368, z_2367, r_2370, h_2369, GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.5))), Arr(((V)((ToNum(h_2369) * 0.06))), ((V)(0D)), ((V)(1.1))), Arr(((V)((ToNum(h_2369) * 0.12))), ((V)(0D)), ((V)(1.5))), Arr(((V)((ToNum(h_2369) * 0.16))), ((V)(0D)), ((V)(0.9))), Arr(((V)((ToNum(h_2369) * 0.84))), ((V)(0D)), ((V)(0.9))), Arr(((V)((ToNum(h_2369) * 0.9))), ((V)(0D)), ((V)(1.4))), Arr(h_2369, ((V)(0D)), ((V)(1D))))).V)), Call(ball_15, V.Undef, x_2366, Add(y_2368, h_2369), z_2367, ((V)((ToNum(r_2370) * 1.5))), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)));
}, 6, "", true);
tuftGrid_81 = Fn((V _arrowThis2388, int _argc2372, V o_2378, V x0_2379, V x1_2380, V y0_2381, V[] _rest2373) => {
V y1_2382 = default;
V z_2383 = default;
V cols_2384 = default;
V rows_2385 = default;
V col_2386 = default;
V btn_2387 = default;
y1_2382 = (_argc2372 > 4 ? _rest2373[0] : V.Undef);
z_2383 = (_argc2372 > 5 ? _rest2373[1] : V.Undef);
cols_2384 = (_argc2372 > 6 ? _rest2373[2] : V.Undef);
rows_2385 = (_argc2372 > 7 ? _rest2373[3] : V.Undef);
col_2386 = (_argc2372 > 8 ? _rest2373[4] : V.Undef);
btn_2387 = (_argc2372 > 9 ? _rest2373[5] : V.Undef);
return Call(rep_39, V.Undef, rows_2385, Fn((V _arrowThis2396, int _argc2389, V j_2395, V _a2392, V _a2393, V _a2394, V[] _rest2390) => {
return Call(rep_39, V.Undef, ((V)((ToNum(cols_2384) - (ToNum(j_2395) % 2D)))), Fn((V _arrowThis2404, int _argc2397, V i_2403, V _a2400, V _a2401, V _a2402, V[] _rest2398) => {
V x_2405 = default;
V y_2406 = default;
x_2405 = Add(x0_2379, ((V)((((ToNum(x1_2380) - ToNum(x0_2379)) * ToNum(Add(i_2403, ((V)((NumTruthy((ToNum(j_2395) % 2D)) ? 1D : 0.5)))))) / ToNum(cols_2384)))));
y_2406 = Add(y0_2381, ((V)((((ToNum(y1_2382) - ToNum(y0_2381)) * ToNum(Add(j_2395, ((V)(0.5))))) / ToNum(rows_2385)))));
InvokeC(o_2378, "push", ref _ic[314], Call(ball_15, V.Undef, x_2405, y_2406, z_2383, ((V)(3D)), Call(shade_21, V.Undef, col_2386, ((V)(0.78))), NewObj(5).Put("sz", ((V)(0.22))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).Put("shine", ((V)(0D))).V), Call(ball_15, V.Undef, x_2405, y_2406, Add(z_2383, ((V)(0.6))), ((V)(1.4)), btn_2387, Call(mt_34, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
}, 1, "", true));
}, 10, "", true);
Set(N_24, "luxCoffee", Fn((V _arrowThis2414, int _argc2407, V S_2413, V _a2410, V _a2411, V _a2412, V[] _rest2408) => {
return NewObj(6).Put("w", ((V)(132D))).Put("d", ((V)(80D))).Put("topH", ((V)(41.2))).Put("topW", ((V)(96D))).Put("build", Fn((V _arrowThis2422, int _argc2415, V P_2421, V _a2418, V _a2419, V _a2420, V[] _rest2416) => {
V o_2423 = default;
V R_2424 = default;
o_2423 = Arr();
R_2424 = Call(rng_50, V.Undef, ((V)("rococo")));
InvokeC(Arr(Arr(((V)((-46D))), ((V)((-22D)))), Arr(((V)(46D)), ((V)((-22D)))), Arr(((V)((-46D))), ((V)(22D))), Arr(((V)(46D)), ((V)(22D)))), "forEach", ref _ic[316], Fn((V _arrowThis2436, int _argc2425, V _a2427, V _a2428, V _a2429, V _a2430, V[] _rest2426) => {
V x_2433 = default;
V z_2435 = default;
{ V _t2431 = ListOf(_a2427);
{ V _t2432 = GetIdx(_t2431, 0D);
x_2433 = _t2432; }
{ V _t2434 = GetIdx(_t2431, 1D);
z_2435 = _t2434; }
}
return InvokeC(o_2423, "push", ref _ic[315], Call(ball_15, V.Undef, ((V)((ToNum(x_2433) * 1.06))), ((V)(0D)), ((V)((ToNum(z_2435) * 1.1))), ((V)(3.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)), Call(cyl_14, V.Undef, x_2433, ((V)(3D)), z_2435, ((V)(2.8)), ((V)(28D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(25D)), ((V)(0D)), ((V)(1.6))), Arr(((V)(28D)), ((V)(0D)), ((V)(1.3))))).V)));
}, 1, "", true));
InvokeC(o_2423, "push", ref _ic[317], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(54D)), ((V)(7D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("rz", ((V)(30D))).Put("n", ((V)(30D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(10D)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.4))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V)));
InvokeC(Arr(Arr(((V)(0D)), ((V)(30.6))), Arr(((V)(0D)), ((V)((-30.6))))), "forEach", ref _ic[319], Fn((V _arrowThis2448, int _argc2437, V _a2439, V _a2440, V _a2441, V _a2442, V[] _rest2438) => {
V x_2445 = default;
V z_2447 = default;
{ V _t2443 = ListOf(_a2439);
{ V _t2444 = GetIdx(_t2443, 0D);
x_2445 = _t2444; }
{ V _t2446 = GetIdx(_t2443, 1D);
z_2447 = _t2446; }
}
return InvokeC(o_2423, "push", ref _ic[318], Call(ball_15, V.Undef, x_2445, ((V)(27D)), z_2447, ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, NewObj(4).Put("sy", ((V)(0.7))).Put("sz", ((V)(0.35))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).V)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-54D))), ((V)(0D))), Arr(((V)(54D)), ((V)(0D)))), "forEach", ref _ic[321], Fn((V _arrowThis2460, int _argc2449, V _a2451, V _a2452, V _a2453, V _a2454, V[] _rest2450) => {
V x_2457 = default;
V z_2459 = default;
{ V _t2455 = ListOf(_a2451);
{ V _t2456 = GetIdx(_t2455, 0D);
x_2457 = _t2456; }
{ V _t2458 = GetIdx(_t2455, 1D);
z_2459 = _t2458; }
}
return InvokeC(o_2423, "push", ref _ic[320], Call(ball_15, V.Undef, x_2457, ((V)(28D)), z_2459, ((V)(4.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(4).Put("sx", ((V)(0.35))).Put("sy", ((V)(0.8))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)));
}, 1, "", true));
InvokeC(o_2423, "push", ref _ic[322], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(35D)), ((V)(0D)), ((V)(62D)), ((V)(1.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("rz", ((V)(36D))).Put("n", ((V)(32D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(36.4)), ((V)(0D)), ((V)(61D)), ((V)(4.4)), MARB_78, Call(cer_36, V.Undef, NewObj(2).Put("rz", ((V)(35D))).Put("n", ((V)(32D))).V)));
Call(veins_79, V.Undef, o_2423, R_2424, ((V)(0D)), ((V)(40.85)), ((V)(0D)), ((V)(100D)), ((V)(56D)), ((V)(7D)));
InvokeC(o_2423, "push", ref _ic[323], Call(cyl_14, V.Undef, ((V)((-20D))), ((V)(40.8)), ((V)((-2D))), ((V)(18D)), ((V)(1.2)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("rz", ((V)(11D))).Put("n", ((V)(20D))).V)), Call(arcW_18, V.Undef, ((V)((-20D))), ((V)(42D)), ((V)((-2D))), ((V)(18D)), ((V)(11D)), ((V)(1D)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)));
InvokeC(o_2423, "push", ref _ic[324], Call(cyl_14, V.Undef, ((V)((-24D))), ((V)(42D)), ((V)((-4D))), ((V)(5.4)), ((V)(9D)), GL_30, Call(cer_36, V.Undef, NewObj(3).Put("n", ((V)(16D))).Put("op", ((V)(0.38))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.42))))).V)), Call(cyl_14, V.Undef, ((V)((-24D))), ((V)(42.3)), ((V)((-4D))), ((V)(4.8)), ((V)(5.2)), ((V)("#b8692a")), NewObj(2).Put("n", ((V)(14D))).Put("op", ((V)(0.85))).V), Call(cyl_14, V.Undef, ((V)((-24D))), ((V)(51D)), ((V)((-4D))), ((V)(1.7)), ((V)(5D)), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("op", ((V)(0.45))).V)), Call(ball_15, V.Undef, ((V)((-24D))), ((V)(55.6)), ((V)((-4D))), ((V)(2.4)), ((V)("#e8f6ff")), Call(cer_36, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("op", ((V)(0.7))).V)));
InvokeC(Arr(Arr(((V)((-12D))), ((V)(2D))), Arr(((V)((-16D))), ((V)(5D)))), "forEach", ref _ic[326], Fn((V _arrowThis2472, int _argc2461, V _a2463, V _a2464, V _a2465, V _a2466, V[] _rest2462) => {
V x_2469 = default;
V z_2471 = default;
{ V _t2467 = ListOf(_a2463);
{ V _t2468 = GetIdx(_t2467, 0D);
x_2469 = _t2468; }
{ V _t2470 = GetIdx(_t2467, 1D);
z_2471 = _t2470; }
}
return InvokeC(o_2423, "push", ref _ic[325], Call(cyl_14, V.Undef, x_2469, ((V)(42D)), z_2471, ((V)(2.8)), ((V)(5.6)), GL_30, Call(cer_36, V.Undef, NewObj(3).Put("n", ((V)(12D))).Put("op", ((V)(0.35))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(5.6)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_14, V.Undef, x_2469, ((V)(42.3)), z_2471, ((V)(2.4)), ((V)(2.2)), ((V)("#b8692a")), NewObj(2).Put("n", ((V)(12D))).Put("op", ((V)(0.85))).V));
}, 1, "", true));
InvokeC(o_2423, "push", ref _ic[327], Call(cyl_14, V.Undef, ((V)(22D)), ((V)(40.8)), ((V)((-4D))), ((V)(6D)), ((V)(12D)), IVORY_77, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.6))))).V)), Call(cyl_14, V.Undef, ((V)(22D)), ((V)(52.8)), ((V)((-4D))), ((V)(4.4)), ((V)(1.2)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)("#c8243a"))), Arr(((V)((-4D))), ((V)(3D)), ((V)("#f6a8c4"))), Arr(((V)(4D)), ((V)(2D)), ((V)("#fff2f6"))), Arr(((V)((-2D))), ((V)((-4D))), ((V)("#e94a6a"))), Arr(((V)(3D)), ((V)((-3D))), ((V)("#f6a8c4"))), Arr(((V)(0D)), ((V)(1D)), ((V)("#c8243a")))), "forEach", ref _ic[329], Fn((V _arrowThis2487, int _argc2473, V _a2475, V i_2479, V _a2477, V _a2478, V[] _rest2474) => {
V dx_2482 = default;
V dz_2484 = default;
V cc_2486 = default;
{ V _t2480 = ListOf(_a2475);
{ V _t2481 = GetIdx(_t2480, 0D);
dx_2482 = _t2481; }
{ V _t2483 = GetIdx(_t2480, 1D);
dz_2484 = _t2483; }
{ V _t2485 = GetIdx(_t2480, 2D);
cc_2486 = _t2485; }
}
return InvokeC(o_2423, "push", ref _ic[328], Call(ball_15, V.Undef, Add(((V)(22D)), dx_2482), ((V)(((54D + (SEqN(i_2479, 5D) ? 5D : 0D)) + ((ToNum(i_2479) % 2D) * 2D)))), Add(((V)((-4D))), dz_2484), ((V)(3D)), cc_2486, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V));
}, 2, "", true));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2495, int _argc2488, V i_2494, V _a2491, V _a2492, V _a2493, V[] _rest2489) => {
double a_2496 = 0;
a_2496 = (((ToNum(i_2494) / 5D) * 2D) * PI_31);
InvokeC(o_2423, "push", ref _ic[330], Call(ball_15, V.Undef, ((V)((22D + (FdLibm.Cos(a_2496) * 7D)))), ((V)(54D)), ((V)(((-4D) + (FdLibm.Sin(a_2496) * 6D)))), ((V)(2.4)), ((V)("#4f8a3a")), NewObj(5).Put("sx", ((V)(1.6))).Put("sy", ((V)(0.3))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).Put("yaw", ((V)(a_2496))).V));
return default;
}, 1, "", true));
InvokeC(o_2423, "push", ref _ic[331], Call(box_12, V.Undef, ((V)(30D)), ((V)(40.8)), ((V)(14D)), ((V)(22D)), ((V)(2.6)), ((V)(15D)), ((V)("#1f4f3e")), NewObj(3).Put("r", ((V)(1D))).Put("mat", ((V)("paint"))).Put("yaw", ((V)(0.25))).V), Call(box_12, V.Undef, ((V)(30D)), ((V)(43.4)), ((V)(14D)), ((V)(20D)), ((V)(2.2)), ((V)(14D)), VEL_75, NewObj(3).Put("r", ((V)(1D))).Put("mat", ((V)("paint"))).Put("yaw", ((V)(0.1))).V));
return o_2423;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2504, int _argc2497, V c_2503, V _a2500, V _a2501, V _a2502, V[] _rest2498) => {
return NewObj(1).Put("front", InvokeC(Arr(Call(spark_52, V.Undef, c_2503, ((V)((-24D))), ((V)(50D)), ((V)((-4D))), ((V)(0.6)), ((V)(0D)), ((V)("#ffffff"))), Call(spark_52, V.Undef, c_2503, ((V)(0D)), ((V)(38D)), ((V)(36D)), ((V)(0.7)), ((V)((-0.9))), ((V)("#fff1c4"))), Call(spark_52, V.Undef, c_2503, ((V)((-46D))), ((V)(32D)), ((V)(24D)), ((V)(0.6)), ((V)((-1.4))), ((V)("#fff1c4")))), "join", ref _ic[332], ((V)("")))).V;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "luxPatis", Fn((V _arrowThis2512, int _argc2505, V S_2511, V _a2508, V _a2509, V _a2510, V[] _rest2506) => {
return NewObj(5).Put("w", ((V)(128D))).Put("d", ((V)(60D))).Put("glow", Fn((V _arrowThis2519, int _argc2513, V _a2515, V _a2516, V _a2517, V _a2518, V[] _rest2514) => {
return NewObj(3).Put("y", ((V)(74D))).Put("r", ((V)(64D))).Put("c", ((V)("url(#gWarm)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis2527, int _argc2520, V P_2526, V _a2523, V _a2524, V _a2525, V[] _rest2521) => {
V o_2528 = default;
V R_2529 = default;
double Y_2530 = 0;
double W_2531 = 0;
double D_2532 = 0;
V cake_2533 = default;
V MAC_2534 = default;
V croissant_2535 = default;
o_2528 = Arr();
R_2529 = Call(rng_50, V.Undef, ((V)("patis")));
Y_2530 = 42D;
W_2531 = 112D;
D_2532 = 44D;
InvokeC(o_2528, "push", ref _ic[333], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(120D)), ((V)(4D)), ((V)(54D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(116D)), ((V)((Y_2530 - 6D))), ((V)(52D)), MARB_78, Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2530 - 2D))), ((V)(0D)), ((V)(120D)), ((V)(2D)), ((V)(56D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
Call(veins_79, V.Undef, o_2528, R_2529, ((V)(0D)), ((V)(20D)), ((V)(26.2)), ((V)(100D)), ((V)(0.1)), ((V)(0D)));
InvokeC(Arr(((V)((-38D))), ((V)(0D)), ((V)(38D))), "forEach", ref _ic[335], Fn((V _arrowThis2543, int _argc2536, V x_2542, V _a2539, V _a2540, V _a2541, V[] _rest2537) => {
return InvokeC(o_2528, "push", ref _ic[334], Call(slab_16, V.Undef, x_2542, ((V)(9D)), ((V)(26.4)), ((V)(32D)), ((V)((Y_2530 - 18D))), ((V)(0.8)), ((V)("#f8f5ef")), Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, x_2542, ((V)(9D)), ((V)(26.9)), ((V)(32D)), ((V)(0.6)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(box_12, V.Undef, x_2542, ((V)((Y_2530 - 9D))), ((V)(26.9)), ((V)(32D)), ((V)(0.6)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(ball_15, V.Undef, x_2542, ((V)((Y_2530 - 16D))), ((V)(27.2)), ((V)(2.2)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("sz", ((V)(0.5))).Put("k", ((V)(3D))).V)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[337], Fn((V _arrowThis2555, int _argc2544, V _a2546, V _a2547, V _a2548, V _a2549, V[] _rest2545) => {
V a_2552 = default;
V b_2554 = default;
{ V _t2550 = ListOf(_a2546);
{ V _t2551 = GetIdx(_t2550, 0D);
a_2552 = _t2551; }
{ V _t2553 = GetIdx(_t2550, 1D);
b_2554 = _t2553; }
}
return InvokeC(o_2528, "push", ref _ic[336], Call(cyl_14, V.Undef, ((V)(((ToNum(a_2552) * W_2531) / 2D))), ((V)(Y_2530)), ((V)(((ToNum(b_2554) * D_2532) / 2D))), ((V)(1.6)), ((V)(54D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 1, "", true));
cake_2533 = Fn((V _arrowThis2566, int _argc2556, V x_2562, V z_2563, V c1_2564, V c2_2565, V[] _rest2557) => {
InvokeC(o_2528, "push", ref _ic[338], Call(cyl_14, V.Undef, x_2562, ((V)(Y_2530)), z_2563, ((V)(10D)), ((V)(1D)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_14, V.Undef, x_2562, ((V)((Y_2530 + 1D))), z_2563, ((V)(8.4)), ((V)(8D)), c1_2564, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_14, V.Undef, x_2562, ((V)((Y_2530 + 9D))), z_2563, ((V)(8.4)), ((V)(1.2)), c2_2565, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis2574, int _argc2567, V i_2573, V _a2570, V _a2571, V _a2572, V[] _rest2568) => {
double a_2575 = 0;
a_2575 = (((ToNum(i_2573) / 6D) * 2D) * PI_31);
InvokeC(o_2528, "push", ref _ic[339], Call(ball_15, V.Undef, Add(x_2562, ((V)((FdLibm.Cos(a_2575) * 6D)))), ((V)((Y_2530 + 10.2))), Add(z_2563, ((V)((FdLibm.Sin(a_2575) * 6D)))), ((V)(1.6)), ((V)("#ffffff")), NewObj(3).Put("sy", ((V)(0.8))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
return default;
}, 1, "", true));
InvokeSpread(o_2528, "push", new ArrBuilder().Spread(Call(straw_66, V.Undef, x_2562, ((V)((Y_2530 + 10.6))), z_2563, ((V)(0.75)))).V);
return default;
}, 4, "", true);
Call(cake_2533, V.Undef, ((V)((-34D))), ((V)((-4D))), ((V)("#6b3a22")), ((V)("#3a2010")));
Call(cake_2533, V.Undef, ((V)(32D)), ((V)((-4D))), ((V)("#fdf3f0")), ((V)("#f6c6d2")));
InvokeC(o_2528, "push", ref _ic[340], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(Y_2530)), ((V)(0D)), ((V)(12D)), ((V)(3D)), ((V)("#e0a85a")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((Y_2530 + 3D))), ((V)(0D)), ((V)(10.4)), ((V)(0.6)), ((V)("#fff2c8")), NewObj(1).Put("n", ((V)(18D))).V));
Call(rep_39, V.Undef, ((V)(9D)), Fn((V _arrowThis2583, int _argc2576, V i_2582, V _a2579, V _a2580, V _a2581, V[] _rest2577) => {
double a_2584 = 0;
a_2584 = (((ToNum(i_2582) / 9D) * 2D) * PI_31);
InvokeSpread(o_2528, "push", new ArrBuilder().Spread(Call(straw_66, V.Undef, ((V)((FdLibm.Cos(a_2584) * 6.6))), ((V)((Y_2530 + 3.4))), ((V)((FdLibm.Sin(a_2584) * 6.6))), ((V)(0.7)))).V);
return default;
}, 1, "", true));
InvokeSpread(o_2528, "push", new ArrBuilder().Spread(Call(straw_66, V.Undef, ((V)(0D)), ((V)((Y_2530 + 3.4))), ((V)(0D)), ((V)(0.8)))).V);
InvokeC(o_2528, "push", ref _ic[341], Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2530 + 18D))), ((V)(0D)), ((V)((W_2531 - 2D))), ((V)(0.8)), ((V)((D_2532 - 2D))), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.35))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2530 + 36D))), ((V)(0D)), ((V)((W_2531 - 2D))), ((V)(0.8)), ((V)((D_2532 - 2D))), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.35))).V)));
MAC_2534 = Arr(((V)("#f6a8c4")), ((V)("#a6e0c8")), ((V)("#c9a6f0")), ((V)("#ffd66b")), ((V)("#f6c69a")), ((V)("#bfe4ff")));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2592, int _argc2585, V j_2591, V _a2588, V _a2589, V _a2590, V[] _rest2586) => {
return Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis2600, int _argc2593, V i_2599, V _a2596, V _a2597, V _a2598, V[] _rest2594) => {
double x_2601 = 0;
double z_2602 = 0;
V cc_2603 = default;
x_2601 = ((-36D) + (ToNum(i_2599) * 14.4));
z_2602 = ((-10D) + (ToNum(j_2591) * 10D));
cc_2603 = GetIdx(MAC_2534, (ToNum(Add(i_2599, ((V)((ToNum(j_2591) * 2D))))) % 6D));
InvokeC(o_2528, "push", ref _ic[342], Call(cyl_14, V.Undef, ((V)(x_2601)), ((V)((Y_2530 + 18.8))), ((V)(z_2602)), ((V)(3.4)), ((V)(1.6)), cc_2603, Call(pt_38, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_14, V.Undef, ((V)(x_2601)), ((V)((Y_2530 + 20.4))), ((V)(z_2602)), ((V)(3D)), ((V)(1D)), ((V)("#fff6ea")), NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_14, V.Undef, ((V)(x_2601)), ((V)((Y_2530 + 21.4))), ((V)(z_2602)), ((V)(3.4)), ((V)(1.8)), cc_2603, Call(pt_38, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.8)), ((V)(0D)), ((V)(0.82))))).V)));
return default;
}, 1, "", true));
}, 1, "", true));
croissant_2535 = Fn((V _arrowThis2613, int _argc2604, V x_2610, V z_2611, V yw_2612, V _a2609, V[] _rest2605) => {
return Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2621, int _argc2614, V i_2620, V _a2617, V _a2618, V _a2619, V[] _rest2615) => {
double t_2622 = 0;
double r_2623 = 0;
t_2622 = ((ToNum(i_2620) - 2D) * 0.5);
r_2623 = 6D;
InvokeC(o_2528, "push", ref _ic[343], Call(ball_15, V.Undef, Add(x_2610, ((V)((FdLibm.Sin(ToNum(Add(((V)(t_2622)), yw_2612))) * r_2623)))), ((V)((Y_2530 + 36.8))), Add(Add(z_2611, ((V)((((FdLibm.Cos(t_2622) * r_2623) - r_2623) * 0.8)))), ((V)((FdLibm.Cos(ToNum(yw_2612)) * 0D)))), ((V)((3.6 - (System.Math.Abs((ToNum(i_2620) - 2D)) * 0.9)))), ((V)((NumTruthy((ToNum(i_2620) % 2D)) ? "#d99a4a" : "#c8803a"))), NewObj(3).Put("sy", ((V)(0.75))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V));
return default;
}, 1, "", true));
}, 3, "", true);
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis2631, int _argc2624, V i_2630, V _a2627, V _a2628, V _a2629, V[] _rest2625) => {
return Call(croissant_2535, V.Undef, ((V)(((-36D) + (ToNum(i_2630) * 22D)))), ((V)((-4D))), ((V)(0D)));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2639, int _argc2632, V i_2638, V _a2635, V _a2636, V _a2637, V[] _rest2633) => {
return InvokeC(o_2528, "push", ref _ic[344], Call(box_12, V.Undef, ((V)(((-26D) + (ToNum(i_2638) * 22D)))), ((V)((Y_2530 + 36.8))), ((V)(10D)), ((V)(12D)), ((V)(4D)), ((V)(7D)), ((V)("#d9a35a")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(((-26D) + (ToNum(i_2638) * 22D)))), ((V)((Y_2530 + 40.8))), ((V)(10D)), ((V)(2D)), ((V)(0.5)), ((V)(6D)), ((V)("#3a2010")), NewObj(2).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
InvokeC(o_2528, "push", ref _ic[345], Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2530 + 1D))), ((V)(0D)), ((V)(W_2531)), ((V)(53D)), ((V)(D_2532)), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.13))).V)));
InvokeC(o_2528, "push", ref _ic[346], Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2530 + 54D))), ((V)(0D)), ((V)((W_2531 + 8D))), ((V)(3D)), ((V)((D_2532 + 8D))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2530 + 57D))), ((V)(0D)), ((V)((W_2531 + 4D))), ((V)(5D)), ((V)((D_2532 + 4D))), MARB_78, Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(slab_16, V.Undef, ((V)(0D)), ((V)((Y_2530 + 62D))), ((V)(0D)), ((V)(44D)), ((V)(10D)), ((V)(3D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(5D))).V)), Call(ball_15, V.Undef, ((V)(0D)), ((V)((Y_2530 + 72D))), ((V)(0D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(4D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[348], Fn((V _arrowThis2647, int _argc2640, V s_2646, V _a2643, V _a2644, V _a2645, V[] _rest2641) => {
return InvokeC(o_2528, "push", ref _ic[347], Call(ball_15, V.Undef, ((V)((ToNum(s_2646) * 28D))), ((V)((Y_2530 + 62D))), ((V)(0D)), ((V)(2.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
}, 1, "", true));
InvokeC(o_2528, "push", ref _ic[349], Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2530 + 52.4))), ((V)(0D)), ((V)((W_2531 - 6D))), ((V)(1D)), ((V)(4D)), ((V)("#fff2b0")), Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
return o_2528;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2655, int _argc2648, V c_2654, V _a2651, V _a2652, V _a2653, V[] _rest2649) => {
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_45, V.Undef, GetC(c_2654, "p", ref _ic[350]), ((V)(1.6)), ((V)(113D)))).S("\"><text x=\"0\" y=\"0\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-style=\"italic\" font-weight=\"700\" font-size=\"5.4\" fill=\"#7f2030\">P\u00e2tisserie</text></g>").V(InvokeC(Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis2663, int _argc2656, V i_2662, V _a2659, V _a2660, V _a2661, V[] _rest2657) => {
return Call(spark_52, V.Undef, c_2654, ((V)(((-40D) + (ToNum(i_2662) * 26D)))), ((V)((60D + ((ToNum(i_2662) % 2D) * 18D)))), ((V)(22D)), ((V)(0.6)), ((V)(((-ToNum(i_2662)) * 0.5))), ((V)("#ffffff")));
}, 1, "", true)), "join", ref _ic[351], ((V)("")))).End()))).V;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "luxRecliner", Fn((V _arrowThis2671, int _argc2664, V S_2670, V _a2667, V _a2668, V _a2669, V[] _rest2665) => {
double n_2672 = 0;
double SW_2673 = 0;
double AW_2674 = 0;
double Wd_2675 = 0;
V xs_2676 = default;
n_2672 = 3D;
SW_2673 = 60D;
AW_2674 = 16D;
Wd_2675 = ((n_2672 * SW_2673) + ((n_2672 + 1D) * AW_2674));
xs_2676 = Call(rep_39, V.Undef, ((V)(n_2672)), Fn((V _arrowThis2684, int _argc2677, V i_2683, V _a2680, V _a2681, V _a2682, V[] _rest2678) => {
return ((V)((((((-Wd_2675) / 2D) + AW_2674) + (SW_2673 / 2D)) + (ToNum(i_2683) * (SW_2673 + AW_2674)))));
}, 1, "", true));
return NewObj(6).Put("w", ((V)((Wd_2675 + 6D)))).Put("d", ((V)(104D))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_2676, "map", ref _ic[352], Fn((V _arrowThis2692, int _argc2685, V x_2691, V _a2688, V _a2689, V _a2690, V[] _rest2686) => {
return NewObj(3).Put("x", x_2691).Put("z", ((V)(6D))).Put("h", ((V)(44D))).V;
}, 1, "", true))).Put("build", Fn((V _arrowThis2700, int _argc2693, V P_2699, V _a2696, V _a2697, V _a2698, V[] _rest2694) => {
V o_2701 = default;
V v_2702 = default;
V vL_2703 = default;
V vD_2704 = default;
o_2701 = Arr();
v_2702 = VEL_75;
vL_2703 = Call(shade_21, V.Undef, VEL_75, ((V)(1.12)));
vD_2704 = VELD_76;
InvokeC(o_2701, "push", ref _ic[353], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_2675 + 6D))), ((V)(6D)), ((V)(98D)), ((V)("#1d1d20")), NewObj(1).Put("r", ((V)(2D))).V), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(48.6)), ((V)(Wd_2675)), ((V)(1.4)), ((V)(1D)), ((V)("#ffd66b")), Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
InvokeC(xs_2676, "forEach", ref _ic[359], Fn((V _arrowThis2712, int _argc2705, V x_2711, V _a2708, V _a2709, V _a2710, V[] _rest2706) => {
InvokeC(o_2701, "push", ref _ic[354], Call(box_12, V.Undef, x_2711, ((V)(6D)), ((V)(4D)), ((V)(SW_2673)), ((V)(26D)), ((V)(86D)), vD_2704, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)), Call(seatC_54, V.Undef, x_2711, ((V)(32D)), ((V)(8D)), ((V)((SW_2673 - 4D))), ((V)(10D)), ((V)(62D)), vL_2703), Call(box_12, V.Undef, x_2711, ((V)(8D)), ((V)(47.4)), ((V)((SW_2673 - 6D))), ((V)(22D)), ((V)(3D)), vD_2704, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)));
InvokeC(o_2701, "push", ref _ic[355], Call(slab_16, V.Undef, x_2711, ((V)(6D)), ((V)((-38D))), ((V)(SW_2673)), ((V)(82D)), ((V)(16D)), v_2702, Call(fb_37, V.Undef, NewObj(2).Put("r", ((V)(14D))).Put("rb", ((V)(0D))).V)), Call(backC_55, V.Undef, x_2711, ((V)(32D)), ((V)(84D)), ((V)((-30D))), ((V)((-18D))), ((V)((SW_2673 - 8D))), vL_2703));
InvokeC(Arr(((V)(0.3)), ((V)(0.55))), "forEach", ref _ic[357], Fn((V _arrowThis2720, int _argc2713, V t_2719, V _a2716, V _a2717, V _a2718, V[] _rest2714) => {
return InvokeC(o_2701, "push", ref _ic[356], Call(slabX_17, V.Undef, x_2711, ((V)((32D + (52D * ToNum(t_2719))))), ((V)((-17.6))), ((V)((SW_2673 - 14D))), ((V)(0.8)), ((V)(0.8)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
InvokeC(o_2701, "push", ref _ic[358], Call(pillowZ_20, V.Undef, x_2711, ((V)(76D)), ((V)((-14D))), ((V)((SW_2673 - 22D))), ((V)(14D)), ((V)(8D)), Call(shade_21, V.Undef, VEL_75, ((V)(1.25)))), Call(slabX_17, V.Undef, x_2711, ((V)(86.4)), ((V)((-36D))), ((V)((SW_2673 - 10D))), ((V)(1.4)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)((ToNum(x_2711) - 6D))), ((V)(26D)), ((V)(48D)), ((V)(12D)), ((V)(2.6)), ((V)(1D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)((n_2672 + 1D))), Fn((V _arrowThis2728, int _argc2721, V i_2727, V _a2724, V _a2725, V _a2726, V[] _rest2722) => {
double x_2729 = 0;
x_2729 = ((((-Wd_2675) / 2D) + (AW_2674 / 2D)) + (ToNum(i_2727) * (SW_2673 + AW_2674)));
InvokeC(o_2701, "push", ref _ic[360], Call(box_12, V.Undef, ((V)(x_2729)), ((V)(6D)), ((V)(2D)), ((V)(AW_2674)), ((V)(40D)), ((V)(92D)), v_2702, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)), Call(box_12, V.Undef, ((V)(x_2729)), ((V)(46D)), ((V)(2D)), ((V)((AW_2674 + 2D))), ((V)(3D)), ((V)(94D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(arcW_18, V.Undef, ((V)(x_2729)), ((V)(49D)), ((V)(30D)), ((V)(5D)), ((V)(5D)), ((V)(1D)), ((V)(1.6)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_14, V.Undef, ((V)(x_2729)), ((V)(49D)), ((V)(30D)), ((V)(4D)), ((V)(0.4)), ((V)("#1d1d20")), NewObj(1).Put("n", ((V)(12D))).V));
if ((SEqN(i_2727, 1D) || SEqN(i_2727, 2D))) {
Call(bucket_71, V.Undef, o_2701, ((V)(x_2729)), ((V)(49.4)), ((V)(30D)), ((V)(4.4)), ((V)(9D)), ((V)(JsStrBuf.Begin().S("rc").V(i_2727).End())));
} else {
InvokeC(o_2701, "push", ref _ic[361], Call(cyl_14, V.Undef, ((V)(x_2729)), ((V)(49.4)), ((V)(30D)), ((V)(3.4)), ((V)(10D)), ((V)("#d9363b")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_14, V.Undef, ((V)(x_2729)), ((V)(59.4)), ((V)(30D)), ((V)(3.6)), ((V)(1.2)), ((V)("#ffffff")), NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_14, V.Undef, ((V)((x_2729 + 1D))), ((V)(60.6)), ((V)(30D)), ((V)(0.5)), ((V)(6D)), ((V)("#ffffff")), NewObj(1).Put("n", ((V)(4D))).V));
}
return default;
}, 1, "", true));
return o_2701;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2737, int _argc2730, V c_2736, V _a2733, V _a2734, V _a2735, V[] _rest2731) => {
return NewObj(1).Put("front", InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2745, int _argc2738, V i_2744, V _a2741, V _a2742, V _a2743, V[] _rest2739) => {
return Call(spark_52, V.Undef, c_2736, ((V)(((-60D) + (ToNum(i_2744) * 60D)))), ((V)(48D)), ((V)(46D)), ((V)(0.6)), ((V)(((-ToNum(i_2744)) * 0.7))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _ic[362], ((V)("")))).V;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "luxTub", Fn((V _arrowThis2753, int _argc2746, V S_2752, V _a2749, V _a2750, V _a2751, V[] _rest2747) => {
return NewObj(6).Put("w", ((V)(120D))).Put("d", ((V)(64D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(4D))).Put("z", ((V)(0D))).Put("h", ((V)(30D))).V)).Put("build", Fn((V _arrowThis2761, int _argc2754, V P_2760, V _a2757, V _a2758, V _a2759, V[] _rest2755) => {
V o_2762 = default;
V R_2763 = default;
o_2762 = Arr();
InvokeC(Arr(Arr(((V)((-34D))), ((V)((-14D)))), Arr(((V)(34D)), ((V)((-14D)))), Arr(((V)((-34D))), ((V)(14D))), Arr(((V)(34D)), ((V)(14D)))), "forEach", ref _ic[365], Fn((V _arrowThis2775, int _argc2764, V _a2766, V _a2767, V _a2768, V _a2769, V[] _rest2765) => {
V x_2772 = default;
V z_2774 = default;
{ V _t2770 = ListOf(_a2766);
{ V _t2771 = GetIdx(_t2770, 0D);
x_2772 = _t2771; }
{ V _t2773 = GetIdx(_t2770, 1D);
z_2774 = _t2773; }
}
InvokeC(o_2762, "push", ref _ic[363], Call(cyl_14, V.Undef, x_2772, ((V)(3D)), z_2774, ((V)(3D)), ((V)(9D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(9D)), ((V)(0D)), ((V)(1.2))))).V)));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2783, int _argc2776, V i_2782, V _a2779, V _a2780, V _a2781, V[] _rest2777) => {
return InvokeC(o_2762, "push", ref _ic[364], Call(ball_15, V.Undef, Add(x_2772, ((V)(((ToNum(i_2782) - 1D) * 2.6)))), ((V)(0D)), Add(z_2774, ((V)((Sign(ToNum(z_2774)) * 2.4)))), ((V)(1.8)), GOLD_27, Call(mt_34, V.Undef, NewObj(3).Put("sy", ((V)(0.8))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_2762, "push", ref _ic[366], Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("y"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(0D)))).Put("a", ((V)(47D))).Put("b", ((V)(25D))).Put("n", ((V)(32D))).Put("rings", Arr(Arr(((V)(10D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(26D)), ((V)(0D)), ((V)(0.98))), Arr(((V)(33D)), ((V)(0D)), ((V)(1D))))).Put("col", VEL_75).Put("mat", ((V)("paint"))).V), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(0D)), ((V)(48.4)), ((V)(26.4)), ((V)(4.4)), ((V)(2D)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(32D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(33.4)), ((V)(0D)), ((V)(43D)), ((V)(1.2)), ((V)("#a9dcef")), NewObj(3).Put("rz", ((V)(21.6))).Put("n", ((V)(30D))).Put("op", ((V)(0.92))).V));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis2791, int _argc2784, V i_2790, V _a2787, V _a2788, V _a2789, V[] _rest2785) => {
double a_2792 = 0;
a_2792 = (PI_31 * (0.1 + (ToNum(i_2790) * 0.27)));
InvokeC(o_2762, "push", ref _ic[367], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_2792) * 46D))), ((V)(22D)), ((V)((FdLibm.Sin(a_2792) * 25D))), ((V)(2.2)), GOLD_27, Call(mt_34, V.Undef, NewObj(4).Put("sz", ((V)(0.5))).Put("sx", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
return default;
}, 1, "", true));
R_2763 = Call(rng_50, V.Undef, ((V)("foam")));
Call(rep_39, V.Undef, ((V)(18D)), Fn((V _arrowThis2800, int _argc2793, V i_2799, V _a2796, V _a2797, V _a2798, V[] _rest2794) => {
double a_2801 = 0;
double t_2802 = 0;
a_2801 = ((ToNum(Call(R_2763, V.Undef)) * 2D) * PI_31);
t_2802 = (0.3 + (ToNum(Call(R_2763, V.Undef)) * 0.6));
InvokeC(o_2762, "push", ref _ic[368], Call(ball_15, V.Undef, ((V)((10D + ((FdLibm.Cos(a_2801) * 30D) * t_2802)))), ((V)(33.6)), ((V)(((FdLibm.Sin(a_2801) * 15D) * t_2802))), ((V)((2.4 + (ToNum(Call(R_2763, V.Undef)) * 2.4)))), ((V)("#ffffff")), NewObj(3).Put("sy", ((V)(0.65))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V));
return default;
}, 1, "", true));
InvokeSpread(o_2762, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)((-50D))), ((V)(0D)), ((V)(0D)), ((V)(2.2)), ((V)(46D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(10D))).V))).Add(Call(box_12, V.Undef, ((V)((-45D))), ((V)(44D)), ((V)(0D)), ((V)(10D)), ((V)(2.4)), ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))).Add(Call(cyl_14, V.Undef, ((V)((-40D))), ((V)(40D)), ((V)(0D)), ((V)(1.6)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(8D))).V))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[369], Fn((V _arrowThis2810, int _argc2803, V s_2809, V _a2806, V _a2807, V _a2808, V[] _rest2804) => {
return Call(ball_15, V.Undef, ((V)((-50D))), ((V)(40D)), ((V)((ToNum(s_2809) * 4D))), ((V)(2D)), ((V)("#fffaf1")), Call(cer_36, V.Undef, NewObj(1).Put("k", ((V)(3D))).V));
}, 1, "", true))).Add(Call(cyl_14, V.Undef, ((V)((-50D))), ((V)(46D)), ((V)(0D)), ((V)(3D)), ((V)(1.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(10D))).V))).V);
InvokeC(o_2762, "push", ref _ic[370], Call(box_12, V.Undef, ((V)(16D)), ((V)(35.2)), ((V)(0D)), ((V)(10D)), ((V)(1.4)), ((V)(54D)), ((V)("#6b4226")), Call(wd_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(cyl_14, V.Undef, ((V)(16D)), ((V)(36.6)), ((V)((-12D))), ((V)(2.4)), ((V)(5D)), IVORY_77, NewObj(1).Put("n", ((V)(10D))).V), Call(ball_15, V.Undef, ((V)(16D)), ((V)(41.6)), ((V)((-12D))), ((V)(1D)), ((V)("#ffd66b")), Call(em_25, V.Undef, NewObj(1).Put("sy", ((V)(1.6))).V)), Call(box_12, V.Undef, ((V)(16D)), ((V)(36.6)), ((V)(8D)), ((V)(7D)), ((V)(1.6)), ((V)(9D)), ((V)("#2f4870")), NewObj(2).Put("r", ((V)(0.6))).Put("mat", ((V)("paint"))).V));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2818, int _argc2811, V i_2817, V _a2814, V _a2815, V _a2816, V[] _rest2812) => {
return InvokeC(o_2762, "push", ref _ic[371], Call(ball_15, V.Undef, ((V)(((-10D) + (ToNum(i_2817) * 8D)))), ((V)(34.6)), ((V)(((NumTruthy((ToNum(i_2817) % 2D)) ? 1D : (-1D)) * 6D))), ((V)(1.4)), ((V)("#c8243a")), NewObj(4).Put("sy", ((V)(0.3))).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
return o_2762;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2826, int _argc2819, V c_2825, V _a2822, V _a2823, V _a2824, V[] _rest2820) => {
V f_2827 = default;
f_2827 = Call(steam_51, V.Undef, c_2825, ((V)((-6D))), ((V)(36D)), ((V)(0D)), ((V)(0.9)), ((V)(4D)));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis2835, int _argc2828, V i_2834, V _a2831, V _a2832, V _a2833, V[] _rest2829) => {
V a_2836 = default;
V d_2837 = default;
a_2836 = InvokeC(c_2825, "p", ref _ic[372], ((V)(((-12D) + (ToNum(i_2834) * 6D)))), ((V)(36D)), ((V)((((ToNum(i_2834) % 3D) - 1D) * 6D))));
d_2837 = InvokeC(((V)((2D + ((ToNum(i_2834) % 3D) * 0.4)))), "toFixed", ref _ic[373], ((V)(1D)));
f_2827 = ((V)(JsStrBuf.Begin().V(f_2827).S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(a_2836, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(a_2836, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(((1D + ((ToNum(i_2834) % 3D) * 0.5)) * ToNum(GetC(c_2825, "k", ref _ic[374]))))))).S("\" fill=\"#ffffff\" fill-opacity=\"0.25\" stroke=\"#ffffff\" stroke-width=\"0.4\">").V(Call(an_40, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(a_2836, 1D))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(a_2836, 1D)) - (26D * ToNum(GetC(c_2825, "k", ref _ic[375])))))))).End())), d_2837, ((V)(((-ToNum(i_2834)) * 0.43))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_2837, ((V)(((-ToNum(i_2834)) * 0.43))))).S("</circle>").End()));
return default;
}, 1, "", true));
f_2827 = ((V)(JsStrBuf.Begin().V(f_2827).S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_2825, "p", ref _ic[376]), ((V)(34.7)))).S("\">").V(InvokeC(Call(rep_39, V.Undef, ((V)(2D)), Fn((V _arrowThis2845, int _argc2838, V i_2844, V _a2841, V _a2842, V _a2843, V[] _rest2839) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"-30\" cy=\"0\" rx=\"3\" ry=\"2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\">").V(Call(an_40, V.Undef, ((V)("rx")), ((V)("2;12")), ((V)(2D)), ((V)((-ToNum(i_2844)))))).V(Call(an_40, V.Undef, ((V)("ry")), ((V)("1.4;8")), ((V)(2D)), ((V)((-ToNum(i_2844)))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(2D)), ((V)((-ToNum(i_2844)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _ic[377], ((V)("")))).S("</g>").End()));
return NewObj(1).Put("front", f_2827).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "luxVanity", Fn((V _arrowThis2853, int _argc2846, V S_2852, V _a2849, V _a2850, V _a2851, V[] _rest2847) => {
return NewObj(5).Put("w", ((V)(146D))).Put("d", ((V)(54D))).Put("build", Fn((V _arrowThis2861, int _argc2854, V P_2860, V _a2857, V _a2858, V _a2859, V[] _rest2855) => {
V o_2862 = default;
V ON_2863 = default;
V R_2864 = default;
o_2862 = Arr();
ON_2863 = ((V)("#26232b"));
R_2864 = Call(rng_50, V.Undef, ((V)("vanity")));
InvokeC(Arr(Arr(((V)((-64D))), ((V)((-18D)))), Arr(((V)(64D)), ((V)((-18D)))), Arr(((V)((-64D))), ((V)(18D))), Arr(((V)(64D)), ((V)(18D)))), "forEach", ref _ic[379], Fn((V _arrowThis2876, int _argc2865, V _a2867, V _a2868, V _a2869, V _a2870, V[] _rest2866) => {
V x_2873 = default;
V z_2875 = default;
{ V _t2871 = ListOf(_a2867);
{ V _t2872 = GetIdx(_t2871, 0D);
x_2873 = _t2872; }
{ V _t2874 = GetIdx(_t2871, 1D);
z_2875 = _t2874; }
}
return InvokeC(o_2862, "push", ref _ic[378], Call(cyl_14, V.Undef, x_2873, ((V)(0D)), z_2875, ((V)(2.2)), ((V)(30D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(30D)), ((V)(0D)), ((V)(1D))))).V)));
}, 1, "", true));
Invoke(o_2862, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(128D)), ((V)(2D)), ((V)(40D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slab_16, V.Undef, ((V)(0D)), ((V)(36D)), ((V)((-21.6))), ((V)(140D)), ((V)(64D)), ((V)(3D)), ON_2863, NewObj(2).Put("r", ((V)(2D))).Put("mat", ((V)("cer"))).V), Call(box_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(140D)), ((V)(6D)), ((V)(46D)), ON_2863, Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(29.4)), ((V)(0D)), ((V)(141.4)), ((V)(1.2)), ((V)(47.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(slabX_17, V.Undef, ((V)(0D)), ((V)(99.4)), ((V)((-22.6))), ((V)(142D)), ((V)(2D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
Call(veins_79, V.Undef, o_2862, R_2864, ((V)(0D)), ((V)(36.05)), ((V)(0D)), ((V)(130D)), ((V)(40D)), ((V)(8D)), GOLD_27);
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _ic[382], Fn((V _arrowThis2884, int _argc2877, V x_2883, V _a2880, V _a2881, V _a2882, V[] _rest2878) => {
InvokeC(o_2862, "push", ref _ic[380], Call(cyl_14, V.Undef, x_2883, ((V)(36D)), ((V)(4D)), ((V)(13D)), ((V)(9D)), ((V)("#fbf8f2")), Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V)), Call(arcW_18, V.Undef, x_2883, ((V)(44.4)), ((V)(4D)), ((V)(13D)), ((V)(13D)), ((V)(1.4)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)), Call(cyl_14, V.Undef, x_2883, ((V)(43.6)), ((V)(4D)), ((V)(11D)), ((V)(0.6)), ((V)("#bfe4f2")), NewObj(2).Put("n", ((V)(20D))).Put("op", ((V)(0.9))).V));
InvokeSpread(o_2862, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, x_2883, ((V)(36D)), ((V)((-16D))), ((V)(1.8)), ((V)(24D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(8D))).V))).Add(Call(box_12, V.Undef, x_2883, ((V)(58D)), ((V)((-11D))), ((V)(2.4)), ((V)(2.4)), ((V)(11D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))).Add(Call(cyl_14, V.Undef, x_2883, ((V)(54D)), ((V)((-6D))), ((V)(1.2)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(6D))).V))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[381], Fn((V _arrowThis2892, int _argc2885, V s_2891, V _a2888, V _a2889, V _a2890, V[] _rest2886) => {
return Call(ball_15, V.Undef, Add(x_2883, ((V)((ToNum(s_2891) * 4D)))), ((V)(36D)), ((V)((-16D))), ((V)(1.8)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(3D))).V));
}, 1, "", true))).V);
InvokeSpread(o_2862, "push", new ArrBuilder().Add(Call(disc_19, V.Undef, x_2883, ((V)(74D)), ((V)((-21D))), ((V)(19D)), ((V)(1.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(26D))).V))).Add(Call(disc_19, V.Undef, x_2883, ((V)(74D)), ((V)((-19.6))), ((V)(17D)), ((V)(0.6)), ((V)("#d8eef5")), Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(24D))).V))).Spread(Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis2900, int _argc2893, V i_2899, V _a2896, V _a2897, V _a2898, V[] _rest2894) => {
double a_2901 = 0;
a_2901 = (((ToNum(i_2899) / 8D) * 2D) * PI_31);
return Call(ball_15, V.Undef, Add(x_2883, ((V)((FdLibm.Cos(a_2901) * 19D)))), ((V)((74D + (FdLibm.Sin(a_2901) * 19D)))), ((V)((-19.6))), ((V)(1.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
return default;
}, 1, "", true))).V);
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-66D))), ((V)(0D)), ((V)(66D))), "forEach", ref _ic[384], Fn((V _arrowThis2909, int _argc2902, V x_2908, V _a2905, V _a2906, V _a2907, V[] _rest2903) => {
return InvokeC(o_2862, "push", ref _ic[383], Call(cyl_14, V.Undef, x_2908, ((V)(72D)), ((V)((-20D))), ((V)(1.4)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(cyl_14, V.Undef, x_2908, ((V)(78D)), ((V)((-16D))), ((V)(3.6)), ((V)(7D)), ((V)("#fff6e2")), NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))).V), Call(ball_15, V.Undef, x_2908, ((V)(79D)), ((V)((-16D))), ((V)(1.6)), ((V)("#ffe9a0")), Call(em_25, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
}, 1, "", true));
InvokeC(o_2862, "push", ref _ic[385], Call(cush_13, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(30D)), ((V)(6D)), ((V)(22D)), ((V)("#fffaf1"))), Call(cush_13, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(28D)), ((V)(5D)), ((V)(20D)), ((V)("#f6efe0"))), Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(12D)), ((V)(10D)), ((V)(1.6)), ((V)(7D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(ball_15, V.Undef, ((V)(0D)), ((V)(37.6)), ((V)(12D)), ((V)(3D)), ((V)("#f6a8c4")), NewObj(2).Put("sy", ((V)(0.5))).Put("k", ((V)(3D))).V));
InvokeC(Arr(Arr(((V)((-8D))), ((V)(0D)), ((V)("#f6a8c4"))), Arr(((V)(8D)), ((V)((-4D))), ((V)("#d8a03a")))), "forEach", ref _ic[387], Fn((V _arrowThis2923, int _argc2910, V _a2912, V _a2913, V _a2914, V _a2915, V[] _rest2911) => {
V x_2918 = default;
V z_2920 = default;
V cc_2922 = default;
{ V _t2916 = ListOf(_a2912);
{ V _t2917 = GetIdx(_t2916, 0D);
x_2918 = _t2917; }
{ V _t2919 = GetIdx(_t2916, 1D);
z_2920 = _t2919; }
{ V _t2921 = GetIdx(_t2916, 2D);
cc_2922 = _t2921; }
}
return InvokeC(o_2862, "push", ref _ic[386], Call(cyl_14, V.Undef, x_2918, ((V)(36D)), ((V)((ToNum(z_2920) - 10D))), ((V)(3D)), ((V)(8D)), cc_2922, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("op", ((V)(0.7))).V)), Call(cyl_14, V.Undef, x_2918, ((V)(44D)), ((V)((ToNum(z_2920) - 10D))), ((V)(1.4)), ((V)(3D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 1, "", true));
return o_2862;
return default;
}, 1, "build", true)).Put("glow", Fn((V _arrowThis2930, int _argc2924, V _a2926, V _a2927, V _a2928, V _a2929, V[] _rest2925) => {
return NewObj(3).Put("y", ((V)(80D))).Put("r", ((V)(72D))).Put("c", ((V)("url(#gWarm)"))).V;
}, 0, "glow", true)).Put("fx", Fn((V _arrowThis2938, int _argc2931, V c_2937, V _a2934, V _a2935, V _a2936, V[] _rest2932) => {
return NewObj(1).Put("front", InvokeC(InvokeC(Arr(((V)((-34D))), ((V)(34D))), "map", ref _ic[388], Fn((V _arrowThis2947, int _argc2939, V x_2945, V i_2946, V _a2943, V _a2944, V[] _rest2940) => {
return Call(spark_52, V.Undef, c_2937, ((V)((ToNum(x_2945) - 6D))), ((V)(82D)), ((V)((-19D))), ((V)(0.8)), ((V)(((-ToNum(i_2946)) * 0.9))), ((V)("#ffffff")));
}, 2, "", true)), "join", ref _ic[389], ((V)("")))).V;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "luxBed", Fn((V _arrowThis2955, int _argc2948, V S_2954, V _a2951, V _a2952, V _a2953, V[] _rest2949) => {
return NewObj(6).Put("w", ((V)(140D))).Put("d", ((V)(156D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)((-26D)))).Put("z", ((V)((-10D)))).Put("h", ((V)(44D))).V, NewObj(3).Put("x", ((V)(26D))).Put("z", ((V)((-10D)))).Put("h", ((V)(44D))).V)).Put("build", Fn((V _arrowThis2963, int _argc2956, V P_2962, V _a2959, V _a2960, V _a2961, V[] _rest2957) => {
V o_2964 = default;
V EB_2965 = default;
V IV_2966 = default;
double HB_2967 = 0;
double PH_2968 = 0;
o_2964 = Arr();
EB_2965 = ((V)("#2c2420"));
IV_2966 = ((V)("#fffaf1"));
HB_2967 = 76D;
PH_2968 = 150D;
InvokeC(Arr(Arr(((V)((-62D))), ((V)((-72D)))), Arr(((V)(62D)), ((V)((-72D)))), Arr(((V)((-62D))), ((V)(74D))), Arr(((V)(62D)), ((V)(74D)))), "forEach", ref _ic[390], Fn((V _arrowThis2980, int _argc2969, V _a2971, V _a2972, V _a2973, V _a2974, V[] _rest2970) => {
V x_2977 = default;
V z_2979 = default;
{ V _t2975 = ListOf(_a2971);
{ V _t2976 = GetIdx(_t2975, 0D);
x_2977 = _t2976; }
{ V _t2978 = GetIdx(_t2975, 1D);
z_2979 = _t2978; }
}
return Call(goldPost_80, V.Undef, o_2964, x_2977, z_2979, ((V)(0D)), ((V)(PH_2968)), ((V)(3D)));
}, 1, "", true));
InvokeC(o_2964, "push", ref _ic[391], Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(1D)), ((V)(120D)), ((V)(16D)), ((V)(142D)), EB_2965, Call(wd_35, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(72.4)), ((V)(120D)), ((V)(1.2)), ((V)(1D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(20.6)), ((V)(72.4)), ((V)(120D)), ((V)(1.2)), ((V)(1D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(2D)), ((V)(116D)), ((V)(14D)), ((V)(138D)), IV_2966, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)));
InvokeC(o_2964, "push", ref _ic[392], Call(slab_16, V.Undef, ((V)(0D)), ((V)(22D)), ((V)((-71D))), ((V)(118D)), ((V)(HB_2967)), ((V)(6D)), VEL_75, Call(fb_37, V.Undef, NewObj(2).Put("r", ((V)(16D))).Put("rb", ((V)(0D))).V)));
Call(tuftGrid_81, V.Undef, o_2964, ((V)((-52D))), ((V)(52D)), ((V)(40D)), ((V)(92D)), ((V)((-67.6))), ((V)(7D)), ((V)(4D)), VEL_75, GOLD_27);
InvokeC(o_2964, "push", ref _ic[393], Call(solid_11, V.Undef, NewObj(12).Put("ax", ((V)("z"))).Put("sh", ((V)("arc"))).Put("c", Arr(((V)(0D)), ((V)(((22D + HB_2967) - 30D))))).Put("a", ((V)(60D))).Put("b", ((V)(34D))).Put("th", ((V)(3D))).Put("a0", ((V)(0.12))).Put("a1", ((V)((PI_31 - 0.12)))).Put("n", ((V)(16D))).Put("rings", Arr(Arr(((V)((-74.6))), ((V)(0D))), Arr(((V)((-67.4))), ((V)(0D))))).Put("col", GOLD_27).Put("mat", ((V)("metal"))).V), Call(ball_15, V.Undef, ((V)(0D)), ((V)(((22D + HB_2967) + 3D))), ((V)((-71D))), ((V)(5D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("sz", ((V)(0.5))).Put("k", ((V)(4D))).V)));
InvokeC(o_2964, "push", ref _ic[394], Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(18D)), ((V)(122D)), ((V)(6D)), ((V)(106D)), IVORY_77, Call(fb_37, V.Undef, NewObj(2).Put("r", ((V)(8D))).Put("bev", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(42D)), ((V)((-30D))), ((V)(122D)), ((V)(2.6)), ((V)(12D)), VEL_75, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(52D)), ((V)(124D)), ((V)(2.4)), ((V)(26D)), VEL_75, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(43.6)), ((V)(39.6)), ((V)(124D)), ((V)(0.8)), ((V)(1.2)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[397], Fn((V _arrowThis2988, int _argc2981, V sg_2987, V _a2984, V _a2985, V _a2986, V[] _rest2982) => {
InvokeC(o_2964, "push", ref _ic[395], Call(box_12, V.Undef, ((V)((ToNum(sg_2987) * 62.6))), ((V)(24D)), ((V)(52D)), ((V)(1.6)), ((V)(20D)), ((V)(26D)), VEL_75, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((ToNum(sg_2987) * 62.8))), ((V)(22.6)), ((V)(52D)), ((V)(1.8)), ((V)(1.6)), ((V)(26.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
Call(rep_39, V.Undef, ((V)(7D)), Fn((V _arrowThis2996, int _argc2989, V i_2995, V _a2992, V _a2993, V _a2994, V[] _rest2990) => {
return InvokeC(o_2964, "push", ref _ic[396], Call(box_12, V.Undef, ((V)((ToNum(sg_2987) * 62.8))), ((V)(19.6)), ((V)((41D + (ToNum(i_2995) * 3.6)))), ((V)(0.8)), ((V)(3D)), ((V)(0.8)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[399], Fn((V _arrowThis3004, int _argc2997, V sg_3003, V _a3000, V _a3001, V _a3002, V[] _rest2998) => {
return InvokeC(o_2964, "push", ref _ic[398], Call(pillowZ_20, V.Undef, ((V)((ToNum(sg_3003) * 28D))), ((V)(36D)), ((V)((-60D))), ((V)(50D)), ((V)(30D)), ((V)(12D)), IV_2966), Call(throwP_56, V.Undef, ((V)((ToNum(sg_3003) * 18D))), ((V)(36D)), ((V)((-48.4))), ((V)(22D)), (LtN(sg_3003, 0D) ? VEL_75 : ((V)("#1f4f3e")))));
}, 1, "", true));
InvokeC(o_2964, "push", ref _ic[400], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("rr"))).Put("c", Arr(((V)(0D)), ((V)(44D)))).Put("a", ((V)(16D))).Put("b", ((V)(8D))).Put("r", ((V)(7D))).Put("rings", Arr(Arr(((V)((-48.4))), ((V)(3D)), ((V)(0.82))), Arr(((V)((-46.4))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((-44D))), ((V)(0D)), ((V)(1D))), Arr(((V)((-41.6))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((-39.6))), ((V)(3D)), ((V)(0.82))))).Put("col", GOLD_27).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[402], Fn((V _arrowThis3012, int _argc3005, V sg_3011, V _a3008, V _a3009, V _a3010, V[] _rest3006) => {
InvokeC(o_2964, "push", ref _ic[401], Call(slabX_17, V.Undef, ((V)(0D)), ((V)((PH_2968 - 2D))), ((V)((ToNum(sg_3011) * 73D))), ((V)(128D)), ((V)(4D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((ToNum(sg_3011) * 62D))), ((V)((PH_2968 - 2D))), ((V)(1D)), ((V)(4D)), ((V)(4D)), ((V)(146D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
return default;
}, 1, "", true));
InvokeC(o_2964, "push", ref _ic[403], Call(slab_16, V.Undef, ((V)(0D)), ((V)((PH_2968 - 14D))), ((V)(76D)), ((V)(122D)), ((V)(12D)), ((V)(1.4)), VEL_75, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((PH_2968 - 15D))), ((V)(76.8)), ((V)(122D)), ((V)(1.4)), ((V)(1D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(slab_16, V.Undef, ((V)(0D)), ((V)((PH_2968 - 14D))), ((V)((-76D))), ((V)(122D)), ((V)(12D)), ((V)(1.4)), VEL_75, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[405], Fn((V _arrowThis3020, int _argc3013, V sg_3019, V _a3016, V _a3017, V _a3018, V[] _rest3014) => {
return InvokeC(o_2964, "push", ref _ic[404], Call(slabX_17, V.Undef, ((V)((ToNum(sg_3019) * 64D))), ((V)((PH_2968 - 14D))), ((V)(0D)), ((V)(1.4)), ((V)(12D)), ((V)(146D)), VEL_75, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)((ToNum(sg_3019) * 64.8))), ((V)((PH_2968 - 15D))), ((V)(0D)), ((V)(1D)), ((V)(1.4)), ((V)(146D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-56D))), ((V)(74D))), Arr(((V)(56D)), ((V)(74D))), Arr(((V)((-56D))), ((V)((-70D)))), Arr(((V)(56D)), ((V)((-70D))))), "forEach", ref _ic[407], Fn((V _arrowThis3033, int _argc3021, V _a3023, V i_3027, V _a3025, V _a3026, V[] _rest3022) => {
V x_3030 = default;
V z_3032 = default;
{ V _t3028 = ListOf(_a3023);
{ V _t3029 = GetIdx(_t3028, 0D);
x_3030 = _t3029; }
{ V _t3031 = GetIdx(_t3028, 1D);
z_3032 = _t3031; }
}
InvokeC(o_2964, "push", ref _ic[406], Call(cyl_14, V.Undef, x_3030, ((V)(16D)), z_3032, ((V)(6D)), ((V)((PH_2968 - 30D))), VEL_75, Call(fb_37, V.Undef, NewObj(3).Put("rz", ((V)(3.4))).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.7))), Arr(((V)(40D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(52D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(62D)), ((V)(0D)), ((V)(0.8))), Arr(((V)((PH_2968 - 30D))), ((V)(0D)), ((V)(1.2))))).V)), Call(ball_15, V.Undef, x_3030, ((V)(66D)), Add(z_3032, ((V)((GtN(z_3032, 0D) ? 3D : 0D)))), ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("sy", ((V)(1.6))).Put("k", ((V)(3D))).V)));
return default;
}, 2, "", true));
return o_2964;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3041, int _argc3034, V c_3040, V _a3037, V _a3038, V _a3039, V[] _rest3035) => {
return NewObj(1).Put("front", InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3049, int _argc3042, V i_3048, V _a3045, V _a3046, V _a3047, V[] _rest3043) => {
return Call(spark_52, V.Undef, c_3040, ((V)(((-40D) + (ToNum(i_3048) * 40D)))), ((V)(148D)), ((V)(76D)), ((V)(0.7)), ((V)(((-ToNum(i_3048)) * 0.6))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _ic[408], ((V)("")))).V;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "luxDresser", Fn((V _arrowThis3057, int _argc3050, V S_3056, V _a3053, V _a3054, V _a3055, V[] _rest3051) => {
return NewObj(6).Put("w", ((V)(116D))).Put("d", ((V)(52D))).Put("topH", ((V)(66D))).Put("topW", ((V)(80D))).Put("build", Fn((V _arrowThis3065, int _argc3058, V P_3064, V _a3061, V _a3062, V _a3063, V[] _rest3059) => {
V o_3066 = default;
V MIR_3067 = default;
V R_3068 = default;
o_3066 = Arr();
MIR_3067 = ((V)("#d4e2e8"));
R_3068 = Call(rng_50, V.Undef, ((V)("dresser")));
InvokeC(Arr(Arr(((V)((-50D))), ((V)((-18D)))), Arr(((V)(50D)), ((V)((-18D)))), Arr(((V)((-50D))), ((V)(18D))), Arr(((V)(50D)), ((V)(18D)))), "forEach", ref _ic[410], Fn((V _arrowThis3080, int _argc3069, V _a3071, V _a3072, V _a3073, V _a3074, V[] _rest3070) => {
V x_3077 = default;
V z_3079 = default;
{ V _t3075 = ListOf(_a3071);
{ V _t3076 = GetIdx(_t3075, 0D);
x_3077 = _t3076; }
{ V _t3078 = GetIdx(_t3075, 1D);
z_3079 = _t3078; }
}
return InvokeC(o_3066, "push", ref _ic[409], Call(cyl_14, V.Undef, x_3077, ((V)(0D)), z_3079, ((V)(2.6)), ((V)(10D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(4D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))))).V)));
}, 1, "", true));
InvokeC(o_3066, "push", ref _ic[411], Call(box_12, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(108D)), ((V)(52D)), ((V)(44D)), MIR_3067, Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(0D)), ((V)(112D)), ((V)(4D)), ((V)(48D)), MARB_78, Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(61.4)), ((V)(0D)), ((V)(112.8)), ((V)(1D)), ((V)(48.8)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
Call(veins_79, V.Undef, o_3066, R_3068, ((V)(0D)), ((V)(66.05)), ((V)(0D)), ((V)(100D)), ((V)(40D)), ((V)(5D)));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3088, int _argc3081, V j_3087, V _a3084, V _a3085, V _a3086, V[] _rest3082) => {
return Call(rep_39, V.Undef, ((V)(2D)), Fn((V _arrowThis3096, int _argc3089, V i_3095, V _a3092, V _a3093, V _a3094, V[] _rest3090) => {
double x_3097 = 0;
double y_3098 = 0;
x_3097 = ((Truthy(i_3095) ? 1D : (-1D)) * 26D);
y_3098 = (14D + (ToNum(j_3087) * 16D));
InvokeC(o_3066, "push", ref _ic[412], Call(slab_16, V.Undef, ((V)(x_3097)), ((V)(y_3098)), ((V)(22.4)), ((V)(50D)), ((V)(14D)), ((V)(0.8)), Call(shade_21, V.Undef, MIR_3067, ((V)(1.04))), Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(x_3097)), ((V)((y_3098 + 13.6))), ((V)(22.9)), ((V)(50D)), ((V)(0.6)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(ball_15, V.Undef, ((V)(x_3097)), ((V)((y_3098 + 6.4))), ((V)(23.6)), ((V)(2D)), ((V)("#f4fbff")), Call(cer_36, V.Undef, NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("op", ((V)(0.92))).V)), Call(ball_15, V.Undef, ((V)(x_3097)), ((V)((y_3098 + 6.4))), ((V)(23.2)), ((V)(2.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(3).Put("sz", ((V)(0.3))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V)));
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(o_3066, "push", ref _ic[413], Call(slab_16, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(22.6)), ((V)(1D)), ((V)(48D)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
InvokeC(o_3066, "push", ref _ic[414], Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(102D)))).Put("a", ((V)(26D))).Put("b", ((V)(34D))).Put("n", ((V)(26D))).Put("rings", Arr(Arr(((V)((-20D))), ((V)(0D))), Arr(((V)((-17.6))), ((V)(0D))))).Put("col", GOLD_27).Put("mat", ((V)("metal"))).V), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(102D)))).Put("a", ((V)(22.6))).Put("b", ((V)(30.6))).Put("n", ((V)(24D))).Put("rings", Arr(Arr(((V)((-17.6))), ((V)(0D))), Arr(((V)((-17D))), ((V)(0D))))).Put("col", ((V)("#dbeef5"))).Put("mat", ((V)("cer"))).V), Call(ball_15, V.Undef, ((V)(0D)), ((V)(135D)), ((V)((-19D))), ((V)(4.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("sz", ((V)(0.5))).Put("k", ((V)(4D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(66D)), ((V)((-18.6))), ((V)(14D)), ((V)(4D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(o_3066, "push", ref _ic[415], Call(box_12, V.Undef, ((V)((-34D))), ((V)(66D)), ((V)(2D)), ((V)(20D)), ((V)(9D)), ((V)(14D)), VEL_75, Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(box_12, V.Undef, ((V)((-34D))), ((V)(75D)), ((V)(2D)), ((V)(21D)), ((V)(1.6)), ((V)(15D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(ball_15, V.Undef, ((V)((-34D))), ((V)(76.6)), ((V)(2D)), ((V)(1.6)), ((V)("#f4fbff")), Call(cer_36, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
InvokeC(Arr(Arr(((V)(26D)), ((V)(4D)), ((V)("#f6a8c4"))), Arr(((V)(36D)), ((V)((-4D))), ((V)("#d8a03a"))), Arr(((V)(34D)), ((V)(10D)), ((V)("#bfe4ff")))), "forEach", ref _ic[417], Fn((V _arrowThis3113, int _argc3099, V _a3101, V i_3105, V _a3103, V _a3104, V[] _rest3100) => {
V x_3108 = default;
V z_3110 = default;
V cc_3112 = default;
{ V _t3106 = ListOf(_a3101);
{ V _t3107 = GetIdx(_t3106, 0D);
x_3108 = _t3107; }
{ V _t3109 = GetIdx(_t3106, 1D);
z_3110 = _t3109; }
{ V _t3111 = GetIdx(_t3106, 2D);
cc_3112 = _t3111; }
}
return InvokeC(o_3066, "push", ref _ic[416], Call(cyl_14, V.Undef, x_3108, ((V)(66D)), z_3110, ((V)(3.4)), ((V)((7D + (ToNum(i_3105) * 2D)))), cc_3112, Call(cer_36, V.Undef, NewObj(3).Put("n", ((V)(12D))).Put("op", ((V)(0.72))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)((7D + (ToNum(i_3105) * 2D)))), ((V)(0D)), ((V)(0.6))))).V)), Call(ball_15, V.Undef, x_3108, ((V)((73D + (ToNum(i_3105) * 2D)))), z_3110, ((V)(2D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
}, 2, "", true));
Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis3121, int _argc3114, V i_3120, V _a3117, V _a3118, V _a3119, V[] _rest3115) => {
double a_3122 = 0;
a_3122 = (PI_31 * (0.15 + (ToNum(i_3120) * 0.05)));
InvokeC(o_3066, "push", ref _ic[418], Call(ball_15, V.Undef, ((V)(((-12D) + (FdLibm.Cos(a_3122) * 10D)))), ((V)(66D)), ((V)((10D + (FdLibm.Sin(a_3122) * 6D)))), ((V)(1.1)), ((V)("#fffaf1")), Call(cer_36, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V)));
return default;
}, 1, "", true));
return o_3066;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3130, int _argc3123, V c_3129, V _a3126, V _a3127, V _a3128, V[] _rest3124) => {
return NewObj(1).Put("front", InvokeC(Arr(Call(spark_52, V.Undef, c_3129, ((V)((-8D))), ((V)(112D)), ((V)((-17D))), ((V)(0.9)), ((V)(0D)), ((V)("#ffffff"))), Call(spark_52, V.Undef, c_3129, ((V)(10D)), ((V)(92D)), ((V)((-17D))), ((V)(0.6)), ((V)((-0.8))), ((V)("#ffffff"))), Call(spark_52, V.Undef, c_3129, ((V)(26D)), ((V)(30D)), ((V)(23D)), ((V)(0.6)), ((V)((-1.3))), ((V)("#ffffff")))), "join", ref _ic[419], ((V)("")))).V;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "luxFountain", Fn((V _arrowThis3138, int _argc3131, V S_3137, V _a3134, V _a3135, V _a3136, V[] _rest3132) => {
return NewObj(4).Put("w", ((V)(124D))).Put("d", ((V)(100D))).Put("build", Fn((V _arrowThis3146, int _argc3139, V P_3145, V _a3142, V _a3143, V _a3144, V[] _rest3140) => {
V o_3147 = default;
V WT_3148 = default;
V swan_3149 = default;
o_3147 = Arr();
WT_3148 = ((V)("#7ec8e3"));
InvokeC(o_3147, "push", ref _ic[420], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(51D)), ((V)(13D)), WT_3148, NewObj(3).Put("rz", ((V)(39D))).Put("n", ((V)(32D))).Put("op", ((V)(0.95))).V), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)(44D)), ((V)(6D)), ((V)(16D)), ((V)(0D)), ((V)((2D * PI_31))), MARB_78, Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(32D))).V)), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(57D)), ((V)(45D)), ((V)(8D)), ((V)(1.8)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(32D))).V)));
InvokeC(o_3147, "push", ref _ic[421], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(13D)), ((V)(0D)), ((V)(9D)), ((V)(24D)), MARB_78, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(24D)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(37D)), ((V)(0D)), ((V)(27D)), ((V)(7D)), MARB_78, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.35))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))).V)), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(27.6)), ((V)(27.6)), ((V)(2.4)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(43.2)), ((V)(0D)), ((V)(25D)), ((V)(0.8)), WT_3148, NewObj(2).Put("n", ((V)(22D))).Put("op", ((V)(0.95))).V));
Invoke(o_3147, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(4.6)), ((V)(18D)), MARB_78, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(0D)), ((V)(14D)), ((V)(5D)), MARB_78, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.35))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))).V)), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(67D)), ((V)(0D)), ((V)(14.6)), ((V)(14.6)), ((V)(1.8)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(66.4)), ((V)(0D)), ((V)(12.6)), ((V)(0.6)), WT_3148, NewObj(2).Put("n", ((V)(16D))).Put("op", ((V)(0.95))).V), Call(ball_15, V.Undef, ((V)(0D)), ((V)(67D)), ((V)(0D)), ((V)(4.2)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("sy", ((V)(1.4))).Put("k", ((V)(5D))).V)), Call(ball_15, V.Undef, ((V)(0D)), ((V)(78.4)), ((V)(0D)), ((V)(1.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
swan_3149 = Fn((V _arrowThis3159, int _argc3150, V x_3156, V z_3157, V d_3158, V _a3155, V[] _rest3151) => {
InvokeC(o_3147, "push", ref _ic[422], Call(ball_15, V.Undef, x_3156, ((V)(11.4)), z_3157, ((V)(7.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(4).Put("sx", ((V)(1.35))).Put("sy", ((V)(0.62))).Put("k", ((V)(5D))).Put("n", ((V)(14D))).V)), Call(ball_15, V.Undef, ((V)((ToNum(x_3156) - (ToNum(d_3158) * 7D)))), ((V)(15.4)), z_3157, ((V)(3.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(4).Put("sx", ((V)(1.2))).Put("sy", ((V)(1.2))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V)));
InvokeC(Arr(Arr(((V)(3D)), ((V)(17D))), Arr(((V)(4.6)), ((V)(21D))), Arr(((V)(4.4)), ((V)(25D))), Arr(((V)(3.2)), ((V)(28.6)))), "forEach", ref _ic[424], Fn((V _arrowThis3172, int _argc3160, V _a3162, V i_3166, V _a3164, V _a3165, V[] _rest3161) => {
V dx_3169 = default;
V y_3171 = default;
{ V _t3167 = ListOf(_a3162);
{ V _t3168 = GetIdx(_t3167, 0D);
dx_3169 = _t3168; }
{ V _t3170 = GetIdx(_t3167, 1D);
y_3171 = _t3170; }
}
return InvokeC(o_3147, "push", ref _ic[423], Call(ball_15, V.Undef, Add(x_3156, ((V)((ToNum(d_3158) * ToNum(dx_3169))))), y_3171, z_3157, ((V)((1.9 - (ToNum(i_3166) * 0.12)))), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
}, 2, "", true));
InvokeC(o_3147, "push", ref _ic[425], Call(ball_15, V.Undef, Add(x_3156, ((V)((ToNum(d_3158) * 1.6)))), ((V)(30.6)), z_3157, ((V)(2.2)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)), Call(cyl_14, V.Undef, ((V)((ToNum(x_3156) - (ToNum(d_3158) * 0.4)))), ((V)(30.6)), z_3157, ((V)(0.7)), ((V)(1.8)), ((V)("#2c2420")), NewObj(1).Put("n", ((V)(4D))).V));
return default;
}, 3, "", true);
Call(swan_3149, V.Undef, ((V)((-30D))), ((V)(16D)), ((V)(1D)));
Call(swan_3149, V.Undef, ((V)(30D)), ((V)((-14D))), ((V)((-1D))));
Call(swan_3149, V.Undef, ((V)(26D)), ((V)(18D)), ((V)((-1D))));
Call(swan_3149, V.Undef, ((V)((-26D))), ((V)((-16D))), ((V)(1D)));
return o_3147;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3180, int _argc3173, V c_3179, V _a3176, V _a3177, V _a3178, V[] _rest3174) => {
V u_3181 = default;
JsStrBuf f_3182 = null;
V t0_3183 = default;
u_3181 = GetC(c_3179, "k", ref _ic[426]);
f_3182 = new JsStrBuf("");
Call(rep_39, V.Undef, ((V)(10D)), Fn((V _arrowThis3191, int _argc3184, V i_3190, V _a3187, V _a3188, V _a3189, V[] _rest3185) => {
double a_3192 = 0;
V s_3193 = default;
V e_3194 = default;
a_3192 = (PI_31 * (0.1 + (ToNum(i_3190) * 0.09)));
s_3193 = InvokeC(c_3179, "p", ref _ic[427], ((V)((FdLibm.Cos(a_3192) * 27.6))), ((V)(44D)), ((V)((FdLibm.Sin(a_3192) * 27.6))));
e_3194 = InvokeC(c_3179, "p", ref _ic[428], ((V)((FdLibm.Cos(a_3192) * 32D))), ((V)(13.4)), ((V)((FdLibm.Sin(a_3192) * 32D))));
f_3182.S("<path d=\"M").V(Call(P2_42, V.Undef, s_3193)).S("Q").V(Call(f1_23, V.Undef, Add(GetIdx(s_3193, 0D), ((V)(((ToNum(GetIdx(e_3194, 0D)) - ToNum(GetIdx(s_3193, 0D))) * 0.9)))))).S(" ").V(Call(f1_23, V.Undef, Add(GetIdx(s_3193, 1D), ((V)((2D * ToNum(u_3181))))))).S(" ").V(Call(P2_42, V.Undef, e_3194)).S("\" fill=\"none\" stroke=\"#e6f6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(u_3181)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(u_3181)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_3181)))))).S("\" opacity=\"0.85\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((10D * ToNum(u_3181)))))).End())), ((V)(0.5)))).S("</path>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis3202, int _argc3195, V i_3201, V _a3198, V _a3199, V _a3200, V[] _rest3196) => {
double a_3203 = 0;
V s_3204 = default;
V e_3205 = default;
a_3203 = (PI_31 * (0.15 + (ToNum(i_3201) * 0.13)));
s_3204 = InvokeC(c_3179, "p", ref _ic[429], ((V)((FdLibm.Cos(a_3203) * 14.6))), ((V)(67D)), ((V)((FdLibm.Sin(a_3203) * 14.6))));
e_3205 = InvokeC(c_3179, "p", ref _ic[430], ((V)((FdLibm.Cos(a_3203) * 24D))), ((V)(44D)), ((V)((FdLibm.Sin(a_3203) * 24D))));
f_3182.S("<path d=\"M").V(Call(P2_42, V.Undef, s_3204)).S("Q").V(Call(f1_23, V.Undef, Add(GetIdx(s_3204, 0D), ((V)(((ToNum(GetIdx(e_3205, 0D)) - ToNum(GetIdx(s_3204, 0D))) * 0.9)))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(s_3204, 1D))).S(" ").V(Call(P2_42, V.Undef, e_3205)).S("\" fill=\"none\" stroke=\"#e6f6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_3181)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_3181)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_3181)))))).S("\" opacity=\"0.85\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(u_3181)))))).End())), ((V)(0.45)))).S("</path>");
return default;
}, 1, "", true));
t0_3183 = InvokeC(c_3179, "p", ref _ic[431], ((V)(0D)), ((V)(80D)), ((V)(0D)));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis3213, int _argc3206, V i_3212, V _a3209, V _a3210, V _a3211, V[] _rest3207) => {
V e_3214 = default;
e_3214 = InvokeC(c_3179, "p", ref _ic[432], ((V)((FdLibm.Cos((ToNum(i_3212) * 1.26)) * 10D))), ((V)(67D)), ((V)((FdLibm.Sin((ToNum(i_3212) * 1.26)) * 10D))));
f_3182.S("<path d=\"M").V(Call(P2_42, V.Undef, t0_3183)).S("Q").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetIdx(t0_3183, 0D), GetIdx(e_3214, 0D))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(t0_3183, 1D)) - (10D * ToNum(u_3181))))))).S(" ").V(Call(P2_42, V.Undef, e_3214)).S("\" fill=\"none\" stroke=\"#e6f6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(u_3181)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_3181)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_3181)))))).S("\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((7D * ToNum(u_3181)))))).End())), ((V)(0.5)))).S("</path>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-30D))), ((V)(16D)), ((V)(1D))), Arr(((V)(30D)), ((V)((-14D))), ((V)((-1D)))), Arr(((V)(26D)), ((V)(18D)), ((V)((-1D)))), Arr(((V)((-26D))), ((V)((-16D))), ((V)(1D)))), "forEach", ref _ic[435], Fn((V _arrowThis3229, int _argc3215, V _a3217, V i_3221, V _a3219, V _a3220, V[] _rest3216) => {
V s_3230 = default;
V e_3231 = default;
V x_3224 = default;
V z_3226 = default;
V d_3228 = default;
{ V _t3222 = ListOf(_a3217);
{ V _t3223 = GetIdx(_t3222, 0D);
x_3224 = _t3223; }
{ V _t3225 = GetIdx(_t3222, 1D);
z_3226 = _t3225; }
{ V _t3227 = GetIdx(_t3222, 2D);
d_3228 = _t3227; }
}
s_3230 = InvokeC(c_3179, "p", ref _ic[433], Add(x_3224, ((V)((ToNum(d_3228) * 3D)))), ((V)(30.6)), z_3226);
e_3231 = InvokeC(c_3179, "p", ref _ic[434], Add(x_3224, ((V)((ToNum(d_3228) * 16D)))), ((V)(13.4)), z_3226);
f_3182.S("<path d=\"M").V(Call(P2_42, V.Undef, s_3230)).S("Q").V(Call(f1_23, V.Undef, Add(GetIdx(s_3230, 0D), ((V)(((ToNum(GetIdx(e_3231, 0D)) - ToNum(GetIdx(s_3230, 0D))) * 0.5)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(s_3230, 1D)) - (6D * ToNum(u_3181))))))).S(" ").V(Call(P2_42, V.Undef, e_3231)).S("\" fill=\"none\" stroke=\"#e6f6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(u_3181)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_3181)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(u_3181)))))).S("\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((6.8 * ToNum(u_3181)))))).End())), ((V)(0.5)), ((V)(((-ToNum(i_3221)) * 0.1))))).S("</path>");
return default;
}, 2, "", true));
f_3182.S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_3179, "p", ref _ic[436]), ((V)(13.2)))).S("\">").V(InvokeC(Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis3239, int _argc3232, V i_3238, V _a3235, V _a3236, V _a3237, V[] _rest3233) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(GetK(Arr(((V)((-34D))), ((V)(34D)), ((V)(0D)), ((V)(10D))), i_3238)).S("\" cy=\"").V(GetK(Arr(((V)(10D)), ((V)((-6D))), ((V)(30D)), ((V)((-30D)))), i_3238)).S("\" rx=\"2\" ry=\"2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\">").V(Call(an_40, V.Undef, ((V)("rx")), ((V)("2;12")), ((V)(2.2)), ((V)(((-ToNum(i_3238)) * 0.55))))).V(Call(an_40, V.Undef, ((V)("ry")), ((V)("2;12")), ((V)(2.2)), ((V)(((-ToNum(i_3238)) * 0.55))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.9;0")), ((V)(2.2)), ((V)(((-ToNum(i_3238)) * 0.55))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _ic[437], ((V)("")))).S("</g>");
f_3182.V(InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3247, int _argc3240, V i_3246, V _a3243, V _a3244, V _a3245, V[] _rest3241) => {
return Call(spark_52, V.Undef, c_3179, GetK(Arr(((V)((-30D))), ((V)(30D)), ((V)(0D))), i_3246), GetK(Arr(((V)(28D)), ((V)(28D)), ((V)(76D))), i_3246), GetK(Arr(((V)(16D)), ((V)((-14D))), ((V)(0D))), i_3246), ((V)(0.6)), ((V)(((-ToNum(i_3246)) * 0.6))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _ic[438], ((V)(""))));
return NewObj(1).Put("front", ((V)(f_3182.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "luxDaybed", Fn((V _arrowThis3255, int _argc3248, V S_3254, V _a3251, V _a3252, V _a3253, V[] _rest3249) => {
return NewObj(6).Put("w", ((V)(132D))).Put("d", ((V)(112D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)((-24D)))).Put("z", ((V)(8D))).Put("h", ((V)(26D))).V, NewObj(3).Put("x", ((V)(24D))).Put("z", ((V)(8D))).Put("h", ((V)(26D))).V)).Put("build", Fn((V _arrowThis3263, int _argc3256, V P_3262, V _a3259, V _a3260, V _a3261, V[] _rest3257) => {
V o_3264 = default;
double PH_3265 = 0;
V SILK_3266 = default;
double hp_3267 = 0;
o_3264 = Arr();
PH_3265 = 124D;
SILK_3266 = ((V)("#f8f3ea"));
hp_3267 = (PH_3265 - 11.2);
InvokeC(o_3264, "push", ref _ic[439], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(126D)), ((V)(10D)), ((V)(106D)), MARB_78, Call(cer_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(127D)), ((V)(1.2)), ((V)(107D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(11.2)), ((V)(0D)), ((V)(106D)), ((V)(12D)), ((V)(84D)), SILK_3266, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(8D))).V)));
InvokeC(Arr(Arr(((V)((-58D))), ((V)((-45D)))), Arr(((V)(58D)), ((V)((-45D)))), Arr(((V)((-58D))), ((V)(45D))), Arr(((V)(58D)), ((V)(45D)))), "forEach", ref _ic[441], Fn((V _arrowThis3279, int _argc3268, V _a3270, V _a3271, V _a3272, V _a3273, V[] _rest3269) => {
V x_3276 = default;
V z_3278 = default;
{ V _t3274 = ListOf(_a3270);
{ V _t3275 = GetIdx(_t3274, 0D);
x_3276 = _t3275; }
{ V _t3277 = GetIdx(_t3274, 1D);
z_3278 = _t3277; }
}
return InvokeC(o_3264, "push", ref _ic[440], Call(cyl_14, V.Undef, x_3276, ((V)(11.2)), z_3278, ((V)(2.4)), ((V)(hp_3267)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.5))), Arr(((V)((hp_3267 * 0.06))), ((V)(0D)), ((V)(1.1))), Arr(((V)((hp_3267 * 0.12))), ((V)(0D)), ((V)(1.5))), Arr(((V)((hp_3267 * 0.16))), ((V)(0D)), ((V)(0.9))), Arr(((V)((hp_3267 * 0.84))), ((V)(0D)), ((V)(0.9))), Arr(((V)((hp_3267 * 0.9))), ((V)(0D)), ((V)(1.4))), Arr(((V)(hp_3267)), ((V)(0D)), ((V)(1D))))).V)));
}, 1, "", true));
InvokeC(o_3264, "push", ref _ic[442], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((-34D))), ((V)(31.2)))).Put("a", ((V)(8D))).Put("b", ((V)(8D))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)((-52D))), ((V)(0D)), ((V)(0.75))), Arr(((V)((-50D))), ((V)(0D)), ((V)(1D))), Arr(((V)(50D)), ((V)(0D)), ((V)(1D))), Arr(((V)(52D)), ((V)(0D)), ((V)(0.75))))).Put("col", ((V)("#1f4f3e"))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V));
InvokeC(Arr(Arr(((V)((-34D))), ((V)("#e9c66a"))), Arr(((V)((-12D))), IVORY_77), Arr(((V)(12D)), ((V)("#1f4f3e"))), Arr(((V)(34D)), ((V)("#e9c66a")))), "forEach", ref _ic[444], Fn((V _arrowThis3291, int _argc3280, V _a3282, V _a3283, V _a3284, V _a3285, V[] _rest3281) => {
V x_3288 = default;
V cc_3290 = default;
{ V _t3286 = ListOf(_a3282);
{ V _t3287 = GetIdx(_t3286, 0D);
x_3288 = _t3287; }
{ V _t3289 = GetIdx(_t3286, 1D);
cc_3290 = _t3289; }
}
return InvokeC(o_3264, "push", ref _ic[443], Call(throwP_56, V.Undef, x_3288, ((V)(23.2)), ((V)((-21.5))), ((V)(22D)), cc_3290));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[446], Fn((V _arrowThis3299, int _argc3292, V sg_3298, V _a3295, V _a3296, V _a3297, V[] _rest3293) => {
InvokeC(o_3264, "push", ref _ic[445], Call(slabX_17, V.Undef, ((V)(0D)), ((V)(PH_3265)), ((V)((ToNum(sg_3298) * 48D))), ((V)(120D)), ((V)(3D)), ((V)(3D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((ToNum(sg_3298) * 58D))), ((V)(PH_3265)), ((V)(0D)), ((V)(3D)), ((V)(3D)), ((V)(98D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
return default;
}, 1, "", true));
InvokeC(o_3264, "push", ref _ic[447], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("rr"))).Put("c", Arr(((V)(0D)), ((V)(0D)))).Put("a", ((V)(64D))).Put("b", ((V)(54D))).Put("r", ((V)(10D))).Put("rings", Arr(Arr(((V)((PH_3265 + 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)((PH_3265 + 7D))), ((V)(0D)), ((V)(0.92))), Arr(((V)((PH_3265 + 20D))), ((V)(0D)), ((V)(0.42))), Arr(((V)((PH_3265 + 25D))), ((V)(0D)), ((V)(0.12))))).Put("col", SILK_3266).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(ball_15, V.Undef, ((V)(0D)), ((V)((PH_3265 + 24D))), ((V)(0D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(4D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((PH_3265 + 31D))), ((V)(0D)), ((V)(0.8)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis3307, int _argc3300, V i_3306, V _a3303, V _a3304, V _a3305, V[] _rest3301) => {
double x_3308 = 0;
x_3308 = ((-48D) + (ToNum(i_3306) * 24D));
InvokeC(o_3264, "push", ref _ic[448], Call(slab_16, V.Undef, ((V)(x_3308)), ((V)((PH_3265 - 8D))), ((V)(54.6)), ((V)(22D)), ((V)(10.8)), ((V)(1D)), SILK_3266, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[450], Fn((V _arrowThis3316, int _argc3309, V sg_3315, V _a3312, V _a3313, V _a3314, V[] _rest3310) => {
return Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis3324, int _argc3317, V i_3323, V _a3320, V _a3321, V _a3322, V[] _rest3318) => {
return InvokeC(o_3264, "push", ref _ic[449], Call(slabX_17, V.Undef, ((V)((ToNum(sg_3315) * 64.6))), ((V)((PH_3265 - 8D))), ((V)(((-36D) + (ToNum(i_3323) * 24D)))), ((V)(1D)), ((V)(10.8)), ((V)(22D)), SILK_3266, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-59.5))), ((V)(51.7))), Arr(((V)(59.5)), ((V)(51.7))), Arr(((V)((-59.5))), ((V)((-51.7)))), Arr(((V)(59.5)), ((V)((-51.7))))), "forEach", ref _ic[452], Fn((V _arrowThis3336, int _argc3325, V _a3327, V _a3328, V _a3329, V _a3330, V[] _rest3326) => {
V C_3337 = default;
V T_3338 = default;
V x_3333 = default;
V z_3335 = default;
{ V _t3331 = ListOf(_a3327);
{ V _t3332 = GetIdx(_t3331, 0D);
x_3333 = _t3332; }
{ V _t3334 = GetIdx(_t3331, 1D);
z_3335 = _t3334; }
}
C_3337 = Call(cyl_14, V.Undef, x_3333, ((V)(11.2)), z_3335, ((V)(5D)), ((V)((PH_3265 - 19.2))), SILK_3266, Call(fb_37, V.Undef, NewObj(4).Put("rz", ((V)(2.2))).Put("n", ((V)(12D))).Put("op", ((V)(0.82))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(37D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(47D)), ((V)(0D)), ((V)(0.45))), Arr(((V)(57D)), ((V)(0D)), ((V)(0.8))), Arr(((V)((PH_3265 - 19.2))), ((V)(0D)), ((V)(1.4))))).V));
T_3338 = Call(ball_15, V.Undef, x_3333, ((V)(54.6)), z_3335, ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(3).Put("sy", ((V)(1.5))).Put("sz", ((V)(0.6))).Put("k", ((V)(3D))).V));
Set(T_3338, "par", C_3337);
InvokeC(o_3264, "push", ref _ic[451], C_3337, T_3338);
return default;
}, 1, "", true));
return o_3264;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3346, int _argc3339, V c_3345, V _a3342, V _a3343, V _a3344, V[] _rest3340) => {
return NewObj(1).Put("front", InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3354, int _argc3347, V i_3353, V _a3350, V _a3351, V _a3352, V[] _rest3348) => {
return Call(spark_52, V.Undef, c_3345, ((V)(((-40D) + (ToNum(i_3353) * 40D)))), ((V)(128D)), ((V)(50D)), ((V)(0.6)), ((V)(((-ToNum(i_3353)) * 0.7))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _ic[453], ((V)("")))).V;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "luxBooth", Fn((V _arrowThis3362, int _argc3355, V S_3361, V _a3358, V _a3359, V _a3360, V[] _rest3356) => {
double R0_3363 = 0;
double Rz_3364 = 0;
double a0_3365 = 0;
double a1_3366 = 0;
double zc_3367 = 0;
double n_3368 = 0;
V segs_3369 = default;
V PL_3370 = default;
V LB1_3371 = default;
V LB2_3372 = default;
R0_3363 = 84D;
Rz_3364 = 62D;
a0_3365 = (PI_31 * 1.04);
a1_3366 = (PI_31 * 1.96);
zc_3367 = 20D;
n_3368 = 4D;
segs_3369 = Call(rep_39, V.Undef, ((V)(n_3368)), FnTup((V _arrowThis3380, int _argc3373, V i_3379, V _a3376, V _a3377, V _a3378, V[] _rest3374) => {
return new Tup(((V)((a0_3365 + (((a1_3366 - a0_3365) * ToNum(i_3379)) / n_3368)))), ((V)((a0_3365 + (((a1_3366 - a0_3365) * ToNum(Add(i_3379, ((V)(1D))))) / n_3368)))));
}, 1, "", true));
PL_3370 = ((V)("#5a2a5e"));
LB1_3371 = FnTup((V _arrowThis3388, int _argc3381, V P_3387, V _a3384, V _a3385, V _a3386, V[] _rest3382) => {
return new Tup(Call(arcW_18, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(zc_3367)), ((V)(R0_3363)), ((V)(Rz_3364)), ((V)(46D)), ((V)(3D)), ((V)(a0_3365)), ((V)(a1_3366)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(zc_3367)), ((V)(R0_3363)), ((V)(Rz_3364)), ((V)(12D)), ((V)(62D)), ((V)(a0_3365)), ((V)(a1_3366)), PL_3370, Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(65D)), ((V)(zc_3367)), ((V)((R0_3363 + 0.6))), ((V)((Rz_3364 + 0.6))), ((V)(13.2)), ((V)(2D)), ((V)(a0_3365)), ((V)(a1_3366)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)));
}, 1, "", true);
LB2_3372 = Fn((V _arrowThis3396, int _argc3389, V P_3395, V _a3392, V _a3393, V _a3394, V[] _rest3390) => {
return Call(rep_39, V.Undef, ((V)(12D)), Fn((V _arrowThis3404, int _argc3397, V i_3403, V _a3400, V _a3401, V _a3402, V[] _rest3398) => {
double s0_3405 = 0;
double s1_3406 = 0;
s0_3405 = ((a0_3365 + (((a1_3366 - a0_3365) * ToNum(i_3403)) / 12D)) + 0.008);
s1_3406 = ((a0_3365 + (((a1_3366 - a0_3365) * ToNum(Add(i_3403, ((V)(1D))))) / 12D)) - 0.008);
return Call(arcW_18, V.Undef, ((V)(0D)), ((V)(19D)), ((V)(zc_3367)), ((V)((R0_3363 - 12D))), ((V)((Rz_3364 - 12D))), ((V)(6D)), ((V)(42D)), ((V)(s0_3405)), ((V)(s1_3406)), Call(shade_21, V.Undef, PL_3370, ((V)(1.16))), Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(2D))).V));
return default;
}, 1, "", true));
}, 1, "", true);
return NewObj(7).Put("w", ((V)(((R0_3363 * 2D) + 8D)))).Put("d", ((V)(((Rz_3364 * 2D) + 10D)))).Put("act", ((V)("sit"))).Put("layers", Arr(NewObj(2).Put("back", ((V)(1D))).Put("build", LB1_3371).V, NewObj(2).Put("back", ((V)(1D))).Put("build", LB2_3372).V)).Put("seats", InvokeC(segs_3369, "map", ref _ic[454], Fn((V _arrowThis3414, int _argc3407, V s_3413, V _a3410, V _a3411, V _a3412, V[] _rest3408) => {
double m_3415 = 0;
m_3415 = (ToNum(Add(GetIdx(s_3413, 0D), GetIdx(s_3413, 1D))) / 2D);
return NewObj(3).Put("x", ((V)((FdLibm.Cos(m_3415) * 50D)))).Put("z", ((V)((zc_3367 + (FdLibm.Sin(m_3415) * 37D))))).Put("h", ((V)(28D))).V;
return default;
}, 1, "", true))).Put("build", Fn((V _arrowThis3423, int _argc3416, V P_3422, V _a3419, V _a3420, V _a3421, V[] _rest3417) => {
V o_3424 = default;
V TT_3425 = default;
V RIM_3426 = default;
V coupe_3427 = default;
V BK_3428 = default;
o_3424 = Arr();
InvokeC(o_3424, "push", ref _ic[455], Call(arcW_18, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(zc_3367)), ((V)((R0_3363 - 12D))), ((V)((Rz_3364 - 12D))), ((V)(34D)), ((V)(16D)), ((V)(a0_3365)), ((V)(a1_3366)), Call(shade_21, V.Undef, PL_3370, ((V)(0.85))), Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)));
InvokeC(segs_3369, "forEach", ref _ic[457], Fn((V _arrowThis3440, int _argc3429, V _a3431, V _a3432, V _a3433, V _a3434, V[] _rest3430) => {
V s0_3437 = default;
V s1_3439 = default;
{ V _t3435 = ListOf(_a3431);
{ V _t3436 = GetIdx(_t3435, 0D);
s0_3437 = _t3436; }
{ V _t3438 = GetIdx(_t3435, 1D);
s1_3439 = _t3438; }
}
return InvokeC(o_3424, "push", ref _ic[456], Call(arcW_18, V.Undef, ((V)(0D)), ((V)(19D)), ((V)(zc_3367)), ((V)((R0_3363 - 18D))), ((V)((Rz_3364 - 18D))), ((V)(28D)), ((V)(8D)), Add(s0_3437, ((V)(0.01))), ((V)((ToNum(s1_3439) - 0.01))), Call(shade_21, V.Undef, PL_3370, ((V)(1.1))), Call(fb_37, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)));
}, 1, "", true));
TT_3425 = Call(cyl_14, V.Undef, ((V)(0D)), ((V)(28D)), ((V)((zc_3367 + 8D))), ((V)(24D)), ((V)(3D)), ((V)("#1a181e")), Call(cer_36, V.Undef, NewObj(1).Put("n", ((V)(26D))).V));
RIM_3426 = Call(arcW_18, V.Undef, ((V)(0D)), ((V)(28D)), ((V)((zc_3367 + 8D))), ((V)(24.6)), ((V)(24.6)), ((V)(1.2)), ((V)(3D)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(26D))).V));
Set(RIM_3426, "par", TT_3425);
InvokeC(o_3424, "push", ref _ic[458], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((zc_3367 + 8D))), ((V)(12D)), ((V)(2D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((zc_3367 + 8D))), ((V)(3D)), ((V)(26D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), TT_3425, RIM_3426);
coupe_3427 = Fn((V _arrowThis3450, int _argc3441, V x_3447, V y_3448, V z_3449, V _a3446, V[] _rest3442) => {
InvokeC(o_3424, "push", ref _ic[459], Call(cyl_14, V.Undef, x_3447, y_3448, z_3449, ((V)(1.6)), ((V)(0.6)), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("op", ((V)(0.6))).V)), Call(cyl_14, V.Undef, x_3447, Add(y_3448, ((V)(0.6))), z_3449, ((V)(0.4)), ((V)(3D)), GL_30, Call(cer_36, V.Undef, NewObj(2).Put("n", ((V)(4D))).Put("op", ((V)(0.6))).V)), Call(cyl_14, V.Undef, x_3447, Add(y_3448, ((V)(3.6))), z_3449, ((V)(3.4)), ((V)(2.2)), ((V)("#f2d27a")), NewObj(3).Put("n", ((V)(12D))).Put("op", ((V)(0.7))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.3))), Arr(((V)(2.2)), ((V)(0D)), ((V)(1D))))).V));
return default;
}, 3, "", true);
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis3458, int _argc3451, V i_3457, V _a3454, V _a3455, V _a3456, V[] _rest3452) => {
double a_3459 = 0;
a_3459 = (((ToNum(i_3457) / 6D) * 2D) * PI_31);
Call(coupe_3427, V.Undef, ((V)((FdLibm.Cos(a_3459) * 9D))), ((V)(31D)), ((V)(((zc_3367 + 8D) + (FdLibm.Sin(a_3459) * 9D)))));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3467, int _argc3460, V i_3466, V _a3463, V _a3464, V _a3465, V[] _rest3461) => {
double a_3468 = 0;
a_3468 = ((((ToNum(i_3466) / 3D) * 2D) * PI_31) + 0.5);
Call(coupe_3427, V.Undef, ((V)((FdLibm.Cos(a_3468) * 5.2))), ((V)(36.8)), ((V)(((zc_3367 + 8D) + (FdLibm.Sin(a_3468) * 5.2)))));
return default;
}, 1, "", true));
Call(coupe_3427, V.Undef, ((V)(0D)), ((V)(42.6)), ((V)((zc_3367 + 8D))));
BK_3428 = Call(cyl_14, V.Undef, ((V)(16D)), ((V)(31D)), ((V)((zc_3367 - 2D))), ((V)(5D)), ((V)(9D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V));
InvokeC(o_3424, "push", ref _ic[460], BK_3428, Call(cyl_14, V.Undef, ((V)(16D)), ((V)(40D)), ((V)((zc_3367 - 2D))), ((V)(2.4)), ((V)(7.4)), ((V)("#1f3a2a")), NewObj(1).Put("n", ((V)(10D))).V), Call(cyl_14, V.Undef, ((V)(16D)), ((V)(47.4)), ((V)((zc_3367 - 2D))), ((V)(1D)), ((V)(5D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis3476, int _argc3469, V i_3475, V _a3472, V _a3473, V _a3474, V[] _rest3470) => {
V c_3477 = default;
c_3477 = Call(ball_15, V.Undef, ((V)((13.4 + ((ToNum(i_3475) % 3D) * 2.6)))), ((V)(39.4)), ((V)(((zc_3367 - 4D) + ((ToNum(i_3475) % 2D) * 4D)))), ((V)(1.4)), ((V)("#e8f6ff")), Call(cer_36, V.Undef, NewObj(3).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("op", ((V)(0.8))).V));
Set(c_3477, "par", BK_3428);
Set(c_3477, "fn", Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(o_3424, "push", ref _ic[461], c_3477);
return default;
}, 1, "", true));
return o_3424;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3485, int _argc3478, V c_3484, V _a3481, V _a3482, V _a3483, V[] _rest3479) => {
JsStrBuf f_3486 = null;
JsStrBuf under_3487 = null;
f_3486 = new JsStrBuf("");
under_3487 = JsStrBuf.Local("");
Call(rep_39, V.Undef, ((V)(9D)), Fn((V _arrowThis3495, int _argc3488, V i_3494, V _a3491, V _a3492, V _a3493, V[] _rest3489) => {
V a_3496 = default;
V d_3497 = default;
a_3496 = InvokeC(c_3484, "p", ref _ic[462], ((V)((((ToNum(i_3494) % 3D) - 1D) * 4D))), ((V)((34D + (System.Math.Floor((ToNum(i_3494) / 3D)) * 5D)))), ((V)(((zc_3367 + 8D) + (NumTruthy((ToNum(i_3494) % 2D)) ? 2D : (-2D))))));
d_3497 = InvokeC(((V)((1.4 + ((ToNum(i_3494) % 3D) * 0.3)))), "toFixed", ref _ic[463], ((V)(1D)));
f_3486.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(a_3496, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(a_3496, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(GetC(c_3484, "k", ref _ic[464]))))))).S("\" fill=\"#fffbe0\">").V(Call(an_40, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(a_3496, 1D))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(a_3496, 1D)) - (8D * ToNum(GetC(c_3484, "k", ref _ic[465])))))))).End())), d_3497, ((V)(((-ToNum(i_3494)) * 0.21))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_3497, ((V)(((-ToNum(i_3494)) * 0.21))))).S("</circle>");
return default;
}, 1, "", true));
f_3486.V(InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3505, int _argc3498, V i_3504, V _a3501, V _a3502, V _a3503, V[] _rest3499) => {
return Call(spark_52, V.Undef, c_3484, ((V)(((ToNum(i_3504) - 1D) * 6D))), ((V)(46D)), ((V)((zc_3367 + 8D))), ((V)(0.7)), ((V)(((-ToNum(i_3504)) * 0.5))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _ic[466], ((V)(""))));
under_3487.Set(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_3484, "p", ref _ic[467]), ((V)(0.3)))).S(" translate(0 ").N(zc_3367).S(")\"><ellipse rx=\"").N((R0_3363 + 8D)).S("\" ry=\"").N((Rz_3364 + 8D)).S("\" fill=\"#b48cff\" opacity=\"0.25\">").V(Call(an_40, V.Undef, ((V)("fill")), ((V)("#b48cff;#ff6ad5;#6ac8ff;#b48cff")), ((V)(4D)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.15;0.35;0.15")), ((V)(1.4)))).S("</ellipse></g>").End());
return NewObj(2).Put("under", ((V)(under_3487.Str))).Put("front", ((V)(f_3486.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "luxDJ", Fn((V _arrowThis3513, int _argc3506, V S_3512, V _a3509, V _a3510, V _a3511, V[] _rest3507) => {
return NewObj(5).Put("w", ((V)(160D))).Put("d", ((V)(96D))).Put("pad", Arr(((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(0D)))).Put("build", Fn((V _arrowThis3521, int _argc3514, V P_3520, V _a3517, V _a3518, V _a3519, V[] _rest3515) => {
V o_3522 = default;
V BK_3523 = default;
o_3522 = Arr();
BK_3523 = ((V)("#16161b"));
InvokeC(o_3522, "push", ref _ic[468], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(156D)), ((V)(10D)), ((V)(90D)), BK_3523, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(9.4)), ((V)(0D)), ((V)(157D)), ((V)(1.2)), ((V)(91D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
InvokeC(o_3522, "push", ref _ic[469], Call(box_12, V.Undef, ((V)(0D)), ((V)(10.6)), ((V)(14D)), ((V)(132D)), ((V)(46D)), ((V)(30D)), ((V)("#1d1d22")), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis3531, int _argc3524, V j_3530, V _a3527, V _a3528, V _a3529, V[] _rest3525) => {
return Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis3539, int _argc3532, V i_3538, V _a3535, V _a3536, V _a3537, V[] _rest3533) => {
return InvokeC(o_3522, "push", ref _ic[470], Call(slab_16, V.Undef, ((V)(((-61D) + (ToNum(i_3538) * 9.4)))), ((V)((13D + (ToNum(j_3530) * 8.6)))), ((V)(29.4)), ((V)(8.6)), ((V)(7.8)), ((V)(0.6)), ((V)((NumTruthy((ToNum(Add(i_3538, j_3530)) % 3D)) ? "#cfd6e0" : "#e8eef4"))), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
}, 1, "", true));
InvokeC(o_3522, "push", ref _ic[471], Call(box_12, V.Undef, ((V)(0D)), ((V)(56.6)), ((V)(14D)), ((V)(138D)), ((V)(3D)), ((V)(34D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _ic[473], Fn((V _arrowThis3547, int _argc3540, V x_3546, V _a3543, V _a3544, V _a3545, V[] _rest3541) => {
InvokeC(o_3522, "push", ref _ic[472], Call(box_12, V.Undef, x_3546, ((V)(59.6)), ((V)(14D)), ((V)(34D)), ((V)(4D)), ((V)(28D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(cyl_14, V.Undef, ((V)((ToNum(x_3546) - 2D))), ((V)(63.6)), ((V)(15D)), ((V)(11D)), ((V)(1.2)), ((V)("#111114")), NewObj(1).Put("n", ((V)(22D))).V), Call(cyl_14, V.Undef, ((V)((ToNum(x_3546) - 2D))), ((V)(64.8)), ((V)(15D)), ((V)(3D)), ((V)(0.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(box_12, V.Undef, Add(x_3546, ((V)(12D))), ((V)(63.6)), ((V)(6D)), ((V)(1.4)), ((V)(1.4)), ((V)(14D)), CH_28, Call(mt_34, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("yaw", ((V)(0.4))).V)));
return default;
}, 1, "", true));
InvokeC(o_3522, "push", ref _ic[474], Call(box_12, V.Undef, ((V)(0D)), ((V)(59.6)), ((V)(14D)), ((V)(26D)), ((V)(5D)), ((V)(24D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
Call(rep_39, V.Undef, ((V)(12D)), Fn((V _arrowThis3555, int _argc3548, V i_3554, V _a3551, V _a3552, V _a3553, V[] _rest3549) => {
return InvokeC(o_3522, "push", ref _ic[475], Call(ball_15, V.Undef, ((V)(((-8D) + ((ToNum(i_3554) % 4D) * 5.4)))), ((V)(64.6)), ((V)((5D + (System.Math.Floor((ToNum(i_3554) / 4D)) * 5D)))), ((V)(1.1)), (((ToNum(i_3554) % 4D) == 3D) ? ((V)("#ff6ad5")) : CH_28), Call(mt_34, V.Undef, NewObj(3).Put("sy", ((V)(0.6))).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V)));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3563, int _argc3556, V i_3562, V _a3559, V _a3560, V _a3561, V[] _rest3557) => {
return InvokeC(o_3522, "push", ref _ic[476], Call(box_12, V.Undef, ((V)(((-6D) + (ToNum(i_3562) * 6D)))), ((V)(64.6)), ((V)(20D)), ((V)(1.6)), ((V)(1D)), ((V)(6D)), ((V)("#9aa3a8")), Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
InvokeC(o_3522, "push", ref _ic[477], Call(box_12, V.Undef, ((V)(0D)), ((V)(10.6)), ((V)((-24D))), ((V)(36D)), ((V)(22D)), ((V)(30D)), VEL_75, Call(fb_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)), Call(slab_16, V.Undef, ((V)(0D)), ((V)(32.6)), ((V)((-36D))), ((V)(38D)), ((V)(64D)), ((V)(8D)), VEL_75, Call(fb_37, V.Undef, NewObj(2).Put("r", ((V)(16D))).Put("rb", ((V)(0D))).V)));
Call(tuftGrid_81, V.Undef, o_3522, ((V)((-14D))), ((V)(14D)), ((V)(40D)), ((V)(90D)), ((V)((-31.6))), ((V)(4D)), ((V)(4D)), VEL_75, GOLD_27);
InvokeC(o_3522, "push", ref _ic[478], Call(solid_11, V.Undef, NewObj(12).Put("ax", ((V)("z"))).Put("sh", ((V)("arc"))).Put("c", Arr(((V)(0D)), ((V)(80D)))).Put("a", ((V)(21D))).Put("b", ((V)(18D))).Put("th", ((V)(2.4))).Put("a0", ((V)(0.15))).Put("a1", ((V)((PI_31 - 0.15)))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)((-40.4))), ((V)(0D))), Arr(((V)((-31.6))), ((V)(0D))))).Put("col", GOLD_27).Put("mat", ((V)("metal"))).V), Call(ball_15, V.Undef, ((V)(0D)), ((V)(99D)), ((V)((-36D))), ((V)(3.6)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(4D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[480], Fn((V _arrowThis3571, int _argc3564, V s_3570, V _a3567, V _a3568, V _a3569, V[] _rest3565) => {
return InvokeC(o_3522, "push", ref _ic[479], Call(box_12, V.Undef, ((V)((ToNum(s_3570) * 20D))), ((V)(10.6)), ((V)((-24D))), ((V)(4D)), ((V)(30D)), ((V)(30D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((-72D))), ((V)(72D))), "forEach", ref _ic[482], Fn((V _arrowThis3579, int _argc3572, V x_3578, V _a3575, V _a3576, V _a3577, V[] _rest3573) => {
return InvokeC(o_3522, "push", ref _ic[481], Call(cyl_14, V.Undef, x_3578, ((V)(10.6)), ((V)((-36D))), ((V)(2.4)), ((V)(128D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(ball_15, V.Undef, x_3578, ((V)(138D)), ((V)((-36D))), ((V)(3.4)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("k", ((V)(4D))).V)));
}, 1, "", true));
InvokeC(o_3522, "push", ref _ic[483], Call(slabX_17, V.Undef, ((V)(0D)), ((V)(136D)), ((V)((-36D))), ((V)(148D)), ((V)(3D)), ((V)(3D)), GOLD_27, Call(mt_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(118D)), ((V)((-36D))), ((V)(0.5)), ((V)(18D)), ((V)("#9aa3a8")), NewObj(1).Put("n", ((V)(4D))).V), Call(ball_15, V.Undef, ((V)(0D)), ((V)(94D)), ((V)((-36D))), ((V)(12D)), ((V)("#cfd6e0")), Call(mt_34, V.Undef, NewObj(2).Put("k", ((V)(8D))).Put("n", ((V)(18D))).V)));
InvokeC(o_3522, "push", ref _ic[484], Call(ball_15, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(30.6)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("sz", ((V)(0.3))).Put("k", ((V)(4D))).V)));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3587, int _argc3580, V i_3586, V _a3583, V _a3584, V _a3585, V[] _rest3581) => {
return InvokeC(o_3522, "push", ref _ic[485], Call(cyl_14, V.Undef, ((V)(((-6D) + (ToNum(i_3586) * 6D)))), ((V)(40D)), ((V)(30.6)), ((V)(1.4)), ((V)((7D + ((ToNum(i_3586) % 2D) * 3D)))), GOLD_27, Call(mt_34, V.Undef, NewObj(2).Put("n", ((V)(6D))).Put("top", ((V)(0.9))).V)));
}, 1, "", true));
return o_3522;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3595, int _argc3588, V c_3594, V _a3591, V _a3592, V _a3593, V[] _rest3589) => {
V u_3596 = default;
JsStrBuf f_3597 = null;
JsStrBuf under_3598 = null;
V bc_3599 = default;
V e0_3600 = default;
V e1_3601 = default;
u_3596 = GetC(c_3594, "k", ref _ic[486]);
f_3597 = new JsStrBuf("");
under_3598 = JsStrBuf.Local("");
InvokeC(Arr(((V)((-42D))), ((V)(38D))), "forEach", ref _ic[488], Fn((V _arrowThis3610, int _argc3602, V x_3608, V i_3609, V _a3606, V _a3607, V[] _rest3603) => {
f_3597.S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_3594, "p", ref _ic[487]), ((V)(65D)))).S(" translate(").V(x_3608).S(" 15)\"><g>").V(Call(at_41, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(1.8)))).S("<path d=\"M0 -10A10 10 0 0 1 10 0\" fill=\"none\" stroke=\"#9aa3a8\" stroke-width=\"0.8\"/><path d=\"M0 7A7 7 0 0 1 -7 0\" fill=\"none\" stroke=\"#6b6f7a\" stroke-width=\"0.6\"/><rect x=\"-0.6\" y=\"-10\" width=\"1.2\" height=\"3\" fill=\"").V(GOLD_27).S("\"/></g></g>");
return default;
}, 2, "", true));
bc_3599 = InvokeC(c_3594, "p", ref _ic[489], ((V)(0D)), ((V)(106D)), ((V)((-36D))));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis3618, int _argc3611, V i_3617, V _a3614, V _a3615, V _a3616, V[] _rest3612) => {
f_3597.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, bc_3599)).S(")\"><g>").V(Call(at_41, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N(((-40D) + (ToNum(i_3617) * 16D))).S(";").N((40D - (ToNum(i_3617) * 16D))).S(";").N(((-40D) + (ToNum(i_3617) * 16D))).End())), ((V)((3D + (ToNum(i_3617) * 0.35)))))).S("<path d=\"M0 0L").V(Call(f1_23, V.Undef, ((V)(((-6D) * ToNum(u_3596)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((130D * ToNum(u_3596)))))).S("L").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(u_3596)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((130D * ToNum(u_3596)))))).S("Z\" fill=\"").V(GetIdx(NE_26, (ToNum(i_3617) % 6D))).S("\" opacity=\"0.16\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(4D)), ((V)(((-ToNum(i_3617)) * 0.6))))).S("</path></g></g>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis3626, int _argc3619, V i_3625, V _a3622, V _a3623, V _a3624, V[] _rest3620) => {
double a_3627 = 0;
V q_3628 = default;
a_3627 = (((ToNum(i_3625) / 8D) * 2D) * PI_31);
q_3628 = InvokeC(c_3594, "p", ref _ic[490], ((V)((FdLibm.Cos(a_3627) * 9D))), ((V)((106D + (FdLibm.Sin(a_3627) * 9D)))), ((V)(((-36D) + 10D))));
f_3597.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_3628, 0D)) - (1.2 * ToNum(u_3596))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_3628, 1D)) - (1.2 * ToNum(u_3596))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_3596)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_3596)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(1.6)), ((V)(((-ToNum(i_3625)) * 0.2))))).S("</rect>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(10D)), Fn((V _arrowThis3636, int _argc3629, V i_3635, V _a3632, V _a3633, V _a3634, V[] _rest3630) => {
return ((V)(f_3597.V(Call(spark_52, V.Undef, c_3594, ((V)(((-60D) + ((ToNum(i_3635) % 5D) * 30D)))), ((V)((18D + (System.Math.Floor((ToNum(i_3635) / 5D)) * 22D)))), ((V)(30.2)), ((V)(0.55)), ((V)(((-ToNum(i_3635)) * 0.29))), ((V)("#ffffff")), ((V)(1.4)))).Str));
}, 1, "", true));
e0_3600 = InvokeC(c_3594, "p", ref _ic[491], ((V)((-78D))), ((V)(10.4)), ((V)(45.6)));
e1_3601 = InvokeC(c_3594, "p", ref _ic[492], ((V)(78D)), ((V)(10.4)), ((V)(45.6)));
f_3597.S("<path d=\"M").V(Call(P2_42, V.Undef, e0_3600)).S("L").V(Call(P2_42, V.Undef, e1_3601)).S("\" stroke=\"#ff6ad5\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_3596)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((4D * ToNum(u_3596)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(u_3596)))))).S("\" filter=\"url(#gw2)\">").V(Call(an_40, V.Undef, ((V)("stroke")), NEV_53, ((V)(3D)))).V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((14D * ToNum(u_3596)))))).End())), ((V)(0.8)))).S("</path>");
under_3598.Set(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_3594, "p", ref _ic[493]), ((V)(0.3)))).S("\"><ellipse rx=\"96\" ry=\"66\" fill=\"#8f7bff\" opacity=\"0.25\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(4D)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.12;0.32;0.12")), ((V)(0.9)))).S("</ellipse></g>").End());
return NewObj(3).Put("defs", GLOW_48).Put("under", ((V)(under_3598.Str))).Put("front", ((V)(f_3597.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
LED_DEFS_82 = ((V)("<filter id=\"lgb\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"1.4\"/></filter><filter id=\"lgp\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"5\"/></filter>"));
Set(RD_8, "H2LED", ledFloor_83);
draw0_85 = GetC(RD_8, "draw", ref _ic[494]);
Set(RD_8, "draw", Fn((V _arrowThis3645, int _argc3637, V r_3643, V o_3644, V _a3641, V _a3642, V[] _rest3638) => {
V res_3646 = default;
res_3646 = Call(draw0_85, V.Undef, r_3643, o_3644);
if (Truthy(((!(Truthy(res_3646)) ? V.True : V.False) is var _t3647 && Truthy(_t3647) ? _t3647 : GetC(res_3646, "_p2", ref _ic[495])))) {
return res_3646;
}
Set(res_3646, "_p2", ((V)(1D)));
try {
if (Truthy(((((SEqS(GetC(r_3643, "room", ref _ic[496]), "CLB") ? V.True : V.False) is var _t3648 && !Truthy(_t3648) ? _t3648 : GetC(res_3646, "surf", ref _ic[497])) is var _t3649 && !Truthy(_t3649) ? _t3649 : GetC(res_3646, "svg", ref _ic[498])) is var _t3650 && !Truthy(_t3650) ? _t3650 : ((SEqS(GetC(res_3646, "kind", ref _ic[499]), "floor") || SEqS(GetC(res_3646, "kind", ref _ic[500]), "wall")) ? V.True : V.False)))) {
V add_3651 = default;
add_3651 = (SEqS(GetC(res_3646, "kind", ref _ic[503]), "floor") ? Call(ledFloor_83, V.Undef, GetC(r_3643, "tier", ref _ic[501])) : Call(ledWall_84, V.Undef, GetC(r_3643, "tier", ref _ic[502])));
Set(res_3646, "svg", InvokeC(GetC(res_3646, "svg", ref _ic[504]), "replace", ref _ic[505], NewRegExp(RX12, "<\\/svg>\\s*$", ""), ((V)(JsStrBuf.Begin().V(add_3651).S("</svg>").End()))));
Set(res_3646, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, GetC(res_3646, "svg", ref _ic[507]))).End())));
Set(res_3646, "led", ((V)(1D)));
} else {
if (!(Truthy(GetC(res_3646, "surf", ref _ic[508])))) {
V D_3652 = default;
D_3652 = GetK(GetC(X_9, "CAT", ref _ic[509]), ((V)(JsStrBuf.Begin().S("rv_").V(GetC(r_3643, "id", ref _ic[510])).S("_").V(GetC(r_3643, "tier", ref _ic[511])).S("_").N(((double)(ToInt32(ToNum((o_3644 is var _t3653 && !Truthy(_t3653) ? _t3653 : GetC(o_3644, "ci", ref _ic[512])))) | ToInt32(0D)))).S("_").V(((o_3644 is var _t3654 && !Truthy(_t3654) ? _t3654 : GetC(o_3644, "st", ref _ic[513])) is var _t3655 && Truthy(_t3655) ? _t3655 : ((V)("")))).End())));
if (Truthy(((D_3652 is var _t3656 && !Truthy(_t3656) ? _t3656 : GetC(D_3652, "flat", ref _ic[514])) is var _t3658 && Truthy(_t3658) ? _t3658 : InvokeC(NewRegExp(RX13, "^(rug2|rug|mat)$", ""), "test", ref _ic[517], GetIdx(InvokeC((GetC(res_3646, "arch", ref _ic[515]) is var _t3657 && Truthy(_t3657) ? _t3657 : ((V)(""))), "split", ref _ic[516], ((V)("."))), 0D))))) {
Set(res_3646, "flat", (true ? V.True : V.False));
}
}
}
} catch (System.Exception _ex3659) {
V e_3660 = default;
e_3660 = Caught(_ex3659);
InvokeC(G("console"), "warn", ref _ic[519], ((V)("reno plus2")), GetC(r_3643, "id", ref _ic[518]), e_3660);
}
return res_3646;
return default;
}, 2, "", true));
SET2_86 = NewObj(9).Put("MOV-011", NewObj(1).Put("spec", ((V)("microPop"))).V).Put("MOV-031", NewObj(2).Put("spec", ((V)("popper"))).Put("live", ((V)("Pops live"))).V).Put("MOV-051", NewObj(2).Put("spec", ((V)("popCart"))).Put("live", ((V)("Pops live"))).V).Put("MOV-071", NewObj(3).Put("spec", ((V)("popCart"))).Put("sx", NewObj(1).Put("conc", ((V)(1D))).V).Put("live", ((V)("Pops live"))).V).Put("MOV-091", NewObj(2).Put("spec", ((V)("candyBar"))).Put("live", ((V)("Live dispenser"))).V).Put("MOV-028", NewObj(1).Put("spec", ((V)("popBucket"))).V).Put("MOV-008", NewObj(1).Put("spec", ((V)("candyBox"))).V).Put("KIT-008", NewObj(1).Put("spec", ((V)("cereal"))).V).Put("LIV-091", NewObj(3).Put("spec", ((V)("holoStage"))).Put("live", ((V)("Live hologram"))).Put("note", ((V)("A dancing hologram on a glowing emitter, inside a ring of walnut acoustic fins that pulse with the music. Loops forever."))).V).V;
ROYAL_87 = NewObj(5).Put("cost", ((V)(0D))).Put("lv", ((V)(30D))).Put("rarity", ((V)("Legendary"))).Put("live", ((V)("Royal Collection"))).Put("note", ((V)("Royal Collection: the most expensive piece in this room."))).V;
ADD2_88 = Arr(Arr(((V)("LIV")), ((V)(111D)), ((V)(11D)), ((V)(11D)), ((V)("Center Table")), ((V)("Gilded Rococo Marble Coffee Table with Crystal Decanters")), ((V)("luxCoffee")), ((V)(62000D))), Arr(((V)("KIT")), ((V)(108D)), ((V)(13D)), ((V)(23D)), ((V)("Patisserie Display")), ((V)("Royal Patisserie Display Case with Cakes, Macarons & Croissants")), ((V)("luxPatis")), ((V)(70000D))), Arr(((V)("MOV")), ((V)(101D)), ((V)(10D)), ((V)(10D)), ((V)("Primary Sofa / Row")), ((V)("Royal Velvet Cinema Recliner Row with Gold Cup Holders")), ((V)("luxRecliner")), ((V)(72000D))), Arr(((V)("MOV")), ((V)(102D)), ((V)(15D)), ((V)(15D)), ((V)("Snack Station")), ((V)("Gilded Grand Cinema Popcorn Carriage")), ((V)("popCart")), ((V)(64000D)), NewObj(1).Put("sx", NewObj(1).Put("royal", ((V)(1D))).V).V), Arr(((V)("BTH")), ((V)(101D)), ((V)(5D)), ((V)(5D)), ((V)("Primary Tub")), ((V)("Royal Burgundy & 24K Gold Clawfoot Soaking Tub")), ((V)("luxTub")), ((V)(74000D))), Arr(((V)("BTH")), ((V)(102D)), ((V)(8D)), ((V)(8D)), ((V)("Washbasin")), ((V)("Black Onyx & Gold Double Vanity with Round Mirrors")), ((V)("luxVanity")), ((V)(62000D))), Arr(((V)("BED")), ((V)(101D)), ((V)(5D)), ((V)(5D)), ((V)("Primary Bed")), ((V)("Royal Gold Four-Poster Canopy Bed with Velvet Drapes")), ((V)("luxBed")), ((V)(75000D))), Arr(((V)("BED")), ((V)(102D)), ((V)(11D)), ((V)(11D)), ((V)("Drawer Chest")), ((V)("Mirrored Gold Vanity Dresser with Crystal Knobs")), ((V)("luxDresser")), ((V)(62000D))), Arr(((V)("YRD")), ((V)(106D)), ((V)(5D)), ((V)(5D)), ((V)("Aquatic Centerpiece")), ((V)("Carrara Marble Tiered Fountain with Gold Swans")), ((V)("luxFountain")), ((V)(70000D))), Arr(((V)("YRD")), ((V)(107D)), ((V)(8D)), ((V)(8D)), ((V)("Primary Outdoor Seating")), ((V)("Gilded Garden Gazebo Daybed with Silk Drapes")), ((V)("luxDaybed")), ((V)(64000D))), Arr(((V)("CLB")), ((V)(111D)), ((V)(11D)), ((V)(11D)), ((V)("VIP Lounge Sofa")), ((V)("Royal VIP Velvet Booth with Gold Champagne Tower")), ((V)("luxBooth")), ((V)(75000D))), Arr(((V)("CLB")), ((V)(112D)), ((V)(5D)), ((V)(5D)), ((V)("DJ Console")), ((V)("Gold Mirror-Ball DJ Throne Booth")), ((V)("luxDJ")), ((V)(68000D))));
BUMP_89 = NewObj(2).Put("LIV-110", ((V)(68000D))).Put("KIT-104", ((V)(66000D))).V;
edit1_90 = GetC(RD_8, "edit", ref _ic[520]);
Set(RD_8, "edit", Fn((V _arrowThis3668, int _argc3661, V rows_3667, V _a3664, V _a3665, V _a3666, V[] _rest3662) => {
V R_3669 = default;
V bon_3670 = default;
R_3669 = InvokeC(Call(edit1_90, V.Undef, rows_3667), "map", ref _ic[523], Fn((V _arrowThis3678, int _argc3671, V r_3677, V _a3674, V _a3675, V _a3676, V[] _rest3672) => {
return (Truthy(GetK(SET2_86, GetC(r_3677, "id", ref _ic[522]))) ? Object_assign(NewObj(0).V, r_3677, GetK(SET2_86, GetC(r_3677, "id", ref _ic[521]))) : r_3677);
}, 1, "", true));
bon_3670 = Fn((V _arrowThis3686, int _argc3679, V r_3685, V _a3682, V _a3683, V _a3684, V[] _rest3680) => {
return ((V)(JsStrBuf.Begin().S("+45 ").V(GetC(r_3685, "stat", ref _ic[524])).End()));
}, 1, "", true);
R_3669 = InvokeC(R_3669, "map", ref _ic[527], Fn((V _arrowThis3694, int _argc3687, V r_3693, V _a3690, V _a3691, V _a3692, V[] _rest3688) => {
return (Truthy(GetK(BUMP_89, GetC(r_3693, "id", ref _ic[526]))) ? Object_assign(NewObj(0).V, r_3693, ROYAL_87, NewObj(2).Put("cost", GetK(BUMP_89, GetC(r_3693, "id", ref _ic[525]))).Put("bonus", Call(bon_3670, V.Undef, r_3693)).V) : r_3693);
}, 1, "", true));
InvokeC(ADD2_88, "forEach", ref _ic[536], Fn((V _arrowThis3720, int _argc3695, V _a3697, V _a3698, V _a3699, V _a3700, V[] _rest3696) => {
V same_3721 = default;
V b_3722 = default;
V room_3703 = default;
V num_3705 = default;
V bs_3707 = default;
V slot_3709 = default;
V slotName_3711 = default;
V name_3713 = default;
V spec_3715 = default;
V cost_3717 = default;
V ex_3719 = default;
{ V _t3701 = ListOf(_a3697);
{ V _t3702 = GetIdx(_t3701, 0D);
room_3703 = _t3702; }
{ V _t3704 = GetIdx(_t3701, 1D);
num_3705 = _t3704; }
{ V _t3706 = GetIdx(_t3701, 2D);
bs_3707 = _t3706; }
{ V _t3708 = GetIdx(_t3701, 3D);
slot_3709 = _t3708; }
{ V _t3710 = GetIdx(_t3701, 4D);
slotName_3711 = _t3710; }
{ V _t3712 = GetIdx(_t3701, 5D);
name_3713 = _t3712; }
{ V _t3714 = GetIdx(_t3701, 6D);
spec_3715 = _t3714; }
{ V _t3716 = GetIdx(_t3701, 7D);
cost_3717 = _t3716; }
{ V _t3718 = GetIdx(_t3701, 8D);
ex_3719 = _t3718; }
}
same_3721 = InvokeC(rows_3667, "filter", ref _ic[529], Fn((V _arrowThis3730, int _argc3723, V r_3729, V _a3726, V _a3727, V _a3728, V[] _rest3724) => {
return (SEq(GetC(r_3729, "room", ref _ic[528]), room_3703) ? V.True : V.False);
}, 1, "", true));
b_3722 = (InvokeC(same_3721, "find", ref _ic[532], Fn((V _arrowThis3738, int _argc3731, V r_3737, V _a3734, V _a3735, V _a3736, V[] _rest3732) => {
return ((SEqN(GetC(r_3737, "tier", ref _ic[530]), 5D) && SEq(GetC(r_3737, "slot", ref _ic[531]), bs_3707)) ? V.True : V.False);
}, 1, "", true)) is var _t3747 && Truthy(_t3747) ? _t3747 : InvokeC(same_3721, "find", ref _ic[534], Fn((V _arrowThis3746, int _argc3739, V r_3745, V _a3742, V _a3743, V _a3744, V[] _rest3740) => {
return (SEqN(GetC(r_3745, "tier", ref _ic[533]), 5D) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(b_3722)) {
InvokeC(R_3669, "push", ref _ic[535], Object_assign(NewObj(0).V, b_3722, ROYAL_87, NewObj(8).Put("id", ((V)(JsStrBuf.Begin().V(room_3703).S("-").V(num_3705).End()))).Put("slot", slot_3709).Put("slotName", slotName_3711).Put("name", name_3713).Put("spec", spec_3715).Put("cost", cost_3717).Put("bonus", Call(bon_3670, V.Undef, b_3722)).Put("add", ((V)(1D))).V, (ex_3719 is var _t3748 && Truthy(_t3748) ? _t3748 : NewObj(0).V)));
}
return default;
}, 1, "", true));
return R_3669;
return default;
}, 1, "", true));
FOOD2_91 = Arr(((V)("fFruitBowl")), ((V)("fCake")), ((V)("fDonuts")), ((V)("fCupcakes")), ((V)("fCookies")), ((V)("fPizza")));
Set(RD_8, "food", Fn((V _arrowThis3756, int _argc3749, V i_3755, V _a3752, V _a3753, V _a3754, V[] _rest3750) => {
return InvokeC(RD_8, "draw", ref _ic[538], NewObj(6).Put("id", ((V)(JsStrBuf.Begin().S("FOOD2-").V(i_3755).End()))).Put("name", ((V)("snack"))).Put("tier", ((V)(2D))).Put("room", ((V)("KIT"))).Put("slot", ((V)(0D))).Put("spec", GetIdx(FOOD2_91, (ToNum(i_3755) % ToNum(GetC(FOOD2_91, "length", ref _ic[537]))))).V);
}, 1, "", true));
Object_assign(RD_8, NewObj(3).Put("PLUS2", ((V)(1D))).Put("ledFloor", ledFloor_83).Put("ledWall", ledWall_84).V);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
