// reno-plus23.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus23_js
    {

        // lz (reno-plus23.js:179), called directly
        static double H1155(double y_1144) { return (34D - ((y_1144 / 145D) * 11D)); }
        // n4 (reno-plus23.js:11), called directly
        static double H1213(double v_152) { return (Round((v_152 * 10000D)) / 10000D); }
        static readonly IC[] _ic = new IC[289];
        public static void Run()
        {
Call(Named(boot_79 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V box_11 = default;
V cyl_12 = default;
V ball_13 = default;
V slab_14 = default;
V slabX_15 = default;
V arcW_16 = default;
V disc_17 = default;
V cush_18 = default;
V pillowZ_19 = default;
V solid_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V prismZ_24 = default;
V N_25 = default;
double PI_26 = 0;
V GOLD_27 = default;
V CH_28 = default;
V BR_29 = default;
V tilt_30 = default;
V tiltAll_31 = default;
V rotF_32 = default;
V rod_33 = default;
V pipe_34 = default;
V fxEll_35 = default;
V frame_36 = default;
V an_37 = default;
V FONT_38 = default;
V W__39 = default;
V M__40 = default;
V F__41 = default;
V PL_42 = default;
V G__43 = default;
V em_44 = default;
V rep_45 = default;
V band_46 = default;
V R0_47 = default;
V glue_48 = default;
V rp_49 = default;
V RG_50 = default;
V ell_51 = default;
V TOP_52 = default;
V book_53 = default;
V mug_54 = default;
V sprig_55 = default;
V gmug_56 = default;
V P2_57 = default;
V n4_58 = default;
V face_59 = default;
V fw_60 = default;
V qd_61 = default;
V fireIn_62 = default;
V slide_63 = default;
V AOD_64 = default;
V aoSvg_65 = default;
V backL_66 = default;
V sway_67 = default;
V BC_68 = default;
V deco_69 = default;
V spine_70 = default;
V bk_71 = default;
V edit22_72 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[0]);
X_9 = GetC(G("window"), "House3D", ref _ic[1]);
if (!(Truthy(((((((RD_8 is var _t73 && !Truthy(_t73) ? _t73 : GetC(RD_8, "PLUS22", ref _ic[2])) is var _t74 && !Truthy(_t74) ? _t74 : GetC(RD_8, "H22", ref _ic[3])) is var _t75 && !Truthy(_t75) ? _t75 : GetC(RD_8, "H16", ref _ic[4])) is var _t76 && !Truthy(_t76) ? _t76 : GetC(RD_8, "H", ref _ic[5])) is var _t77 && !Truthy(_t77) ? _t77 : X_9) is var _t78 && !Truthy(_t78) ? _t78 : GetC(X_9, "K", ref _ic[6]))))) {
Call(G("setTimeout"), V.Undef, boot_79.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS23", ref _ic[7]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[8]);
{ V _t80 = K_10;
if (_t80.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t80));
{ V _t81 = Get(_t80, "box");
box_11 = _t81; }
{ V _t82 = Get(_t80, "cyl");
cyl_12 = _t82; }
{ V _t83 = Get(_t80, "ball");
ball_13 = _t83; }
{ V _t84 = Get(_t80, "slab");
slab_14 = _t84; }
{ V _t85 = Get(_t80, "slabX");
slabX_15 = _t85; }
{ V _t86 = Get(_t80, "arcW");
arcW_16 = _t86; }
{ V _t87 = Get(_t80, "disc");
disc_17 = _t87; }
{ V _t88 = Get(_t80, "cush");
cush_18 = _t88; }
{ V _t89 = Get(_t80, "pillowZ");
pillowZ_19 = _t89; }
{ V _t90 = Get(_t80, "solid");
solid_20 = _t90; }
{ V _t91 = Get(_t80, "shade");
shade_21 = _t91; }
{ V _t92 = Get(_t80, "mix");
mix_22 = _t92; }
{ V _t93 = Get(_t80, "f1");
f1_23 = _t93; } }
prismZ_24 = GetC(K_10, "prismZ", ref _ic[9]);
N_25 = GetC(RD_8, "N", ref _ic[10]);
PI_26 = System.Math.PI;
GOLD_27 = ((V)("#e2b14a"));
CH_28 = ((V)("#d5dde2"));
BR_29 = ((V)("#d4a548"));
{ V _t94 = GetC(RD_8, "H16", ref _ic[11]);
if (_t94.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t94));
{ V _t95 = Get(_t94, "tilt");
tilt_30 = _t95; }
{ V _t96 = Get(_t94, "tiltAll");
tiltAll_31 = _t96; }
{ V _t97 = Get(_t94, "rotF");
rotF_32 = _t97; }
{ V _t98 = Get(_t94, "rod");
rod_33 = _t98; }
{ V _t99 = Get(_t94, "pipe");
pipe_34 = _t99; }
{ V _t100 = Get(_t94, "fxEll");
fxEll_35 = _t100; }
{ V _t101 = Get(_t94, "frame");
frame_36 = _t101; }
{ V _t102 = Get(_t94, "an");
an_37 = _t102; }
{ V _t103 = Get(_t94, "FONT");
FONT_38 = _t103; }
{ V _t104 = Get(_t94, "W_");
W__39 = _t104; }
{ V _t105 = Get(_t94, "M_");
M__40 = _t105; }
{ V _t106 = Get(_t94, "F_");
F__41 = _t106; }
{ V _t107 = Get(_t94, "PL");
PL_42 = _t107; }
{ V _t108 = Get(_t94, "G_");
G__43 = _t108; }
{ V _t109 = Get(_t94, "em");
em_44 = _t109; }
{ V _t110 = Get(_t94, "rep");
rep_45 = _t110; } }
{ V _t111 = GetC(RD_8, "H22", ref _ic[12]);
if (_t111.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t111));
{ V _t112 = Get(_t111, "band");
band_46 = _t112; }
{ V _t113 = Get(_t111, "R0");
R0_47 = _t113; }
{ V _t114 = Get(_t111, "glue");
glue_48 = _t114; }
{ V _t115 = Get(_t111, "rp");
rp_49 = _t115; }
{ V _t116 = Get(_t111, "RG");
RG_50 = _t116; }
{ V _t117 = Get(_t111, "ell");
ell_51 = _t117; }
{ V _t118 = Get(_t111, "TOP");
TOP_52 = _t118; }
{ V _t119 = Get(_t111, "book");
book_53 = _t119; }
{ V _t120 = Get(_t111, "mug");
mug_54 = _t120; }
{ V _t121 = Get(_t111, "sprig");
sprig_55 = _t121; } }
gmug_56 = Fn((V _arrowThis133, int _argc122, V o_128, V x_129, V y_130, V z_131, V[] _rest123) => {
V i0_134 = default;
V B_135 = default;
V col_132 = default;
col_132 = (_argc122 > 4 ? _rest123[0] : V.Undef);
i0_134 = GetC(o_128, "length", ref _ic[13]);
Call(mug_54, V.Undef, o_128, x_129, y_130, z_131, col_132);
B_135 = GetK(o_128, i0_134);
{
V i_136 = default;
i_136 = Add(i0_134, ((V)(1D)));
while (true) {
if (!(Lt(i_136, GetC(o_128, "length", ref _ic[14])))) break;
Set(GetK(o_128, i_136), "par", B_135);
PostInc(ref i_136, 1D);
}
}
return B_135;
return default;
}, 5, "", true);
P2_57 = Fn((V _arrowThis145, int _argc138, V q_144, V _a141, V _a142, V _a143, V[] _rest139) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_144, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_144, 1D))).End()));
}, 1, "", true);
n4_58 = Fn((V _arrowThis153, int _argc146, V v_152, V _a149, V _a150, V _a151, V[] _rest147) => {
return ((V)((Round((ToNum(v_152) * 10000D)) / 10000D)));
}, 1, "", true);
face_59 = Fn((V _arrowThis163, int _argc154, V c_160, V nx_161, V nz_162, V _a159, V[] _rest155) => {
return ((V)(((ToNum(GetIdx(InvokeC(c_160, "p", ref _ic[15], nx_161, ((V)(0D)), nz_162), 1D)) - ToNum(GetIdx(InvokeC(c_160, "p", ref _ic[16], ((V)(0D)), ((V)(0D)), ((V)(0D))), 1D))) / (ToNum(GetC(c_160, "k", ref _ic[17])) * ToNum(GetC(X_9, "SA", ref _ic[18]))))));
}, 3, "", true);
fw_60 = Fn((V _arrowThis173, int _argc164, V p_170, V nx_171, V nz_172, V _a169, V[] _rest165) => {
return ((V)((ToNum(CallT(p_170, V.Undef, (nx_171.IsNullish ? ((V)(0D)) : nx_171), ((V)(0D)), (nz_172.IsNullish ? ((V)(1D)) : nz_172)).Get(1)) - ToNum(CallT(p_170, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)))));
}, 3, "", true);
qd_61 = Fn((V _arrowThis182, int _argc174, V c_180, V P_181, V _a178, V _a179, V[] _rest175) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_181, "map", ref _ic[20], Fn((V _arrowThis190, int _argc183, V q_189, V _a186, V _a187, V _a188, V[] _rest184) => {
return Call(P2_57, V.Undef, InvokeC(c_180, "p", ref _ic[19], GetIdx(q_189, 0D), GetIdx(q_189, 1D), GetIdx(q_189, 2D)));
}, 1, "", true)), "join", ref _ic[21], ((V)("L")))).S("Z").End()));
}, 2, "", true);
fireIn_62 = Fn((V _arrowThis201, int _argc191, V c_197, V id_198, V P_199, V L_200, V[] _rest192) => {
return NewObj(2).Put("defs", ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_198).S("\"><path d=\"").V(Call(qd_61, V.Undef, c_197, P_199)).S("\"/></clipPath>").End()))).Put("g", ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#").V(id_198).S(")\">").V(GetC(InvokeC(GetC(RD_8, "H", ref _ic[22]), "fire", ref _ic[23], c_197, L_200), "over", ref _ic[24])).S("</g>").End()))).V;
}, 4, "", true);
slide_63 = Fn((V _arrowThis213, int _argc202, V p_208, V xs_209, V ys_210, V dur_211, V[] _rest203) => {
Tup o0_214 = default;
Tup ex_215 = default;
Tup ey_216 = default;
V T_217 = default;
V kt_212 = default;
kt_212 = (_argc202 > 4 ? _rest203[0] : V.Undef);
o0_214 = CallT(p_208, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
ex_215 = CallT(p_208, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D)));
ey_216 = CallT(p_208, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D)));
T_217 = Fn((V _arrowThis226, int _argc218, V dx_224, V dy_225, V _a222, V _a223, V[] _rest219) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((((ToNum(ex_215.Get(0)) - ToNum(o0_214.Get(0))) * ToNum(dx_224)) + ((ToNum(ey_216.Get(0)) - ToNum(o0_214.Get(0))) * ToNum(dy_225))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((((ToNum(ex_215.Get(1)) - ToNum(o0_214.Get(1))) * ToNum(dx_224)) + ((ToNum(ey_216.Get(1)) - ToNum(o0_214.Get(1))) * ToNum(dy_225))))))).End()));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"").V(InvokeC(InvokeC(xs_209, "map", ref _ic[25], Fn((V _arrowThis235, int _argc227, V x_233, V i_234, V _a231, V _a232, V[] _rest228) => {
return Call(T_217, V.Undef, x_233, (Truthy(ys_210) ? GetK(ys_210, i_234) : ((V)(0D))));
}, 2, "", true)), "join", ref _ic[26], ((V)(";")))).S("\" keyTimes=\"").V(kt_212).S("\" dur=\"").V(dur_211).S("s\" calcMode=\"spline\" keySplines=\"").V(InvokeC(Call(rep_45, V.Undef, ((V)((ToNum(GetC(xs_209, "length", ref _ic[27])) - 1D))), Fn((V _arrowThis242, int _argc236, V _a238, V _a239, V _a240, V _a241, V[] _rest237) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _ic[28], ((V)(";")))).S("\" repeatCount=\"indefinite\"/>").End()));
return default;
}, 5, "", true);
AOD_64 = ((V)("<defs><linearGradient id=\"q23aV\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000\" stop-opacity=\"0.55\"/><stop offset=\"0.28\" stop-color=\"#000\" stop-opacity=\"0.16\"/><stop offset=\"0.8\" stop-color=\"#000\" stop-opacity=\"0.06\"/><stop offset=\"1\" stop-color=\"#000\" stop-opacity=\"0.26\"/></linearGradient><linearGradient id=\"q23aH\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000\" stop-opacity=\"0.34\"/><stop offset=\"0.14\" stop-color=\"#000\" stop-opacity=\"0\"/><stop offset=\"0.86\" stop-color=\"#000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000\" stop-opacity=\"0.34\"/></linearGradient></defs>"));
aoSvg_65 = Fn((V _arrowThis251, int _argc243, V p_249, V A_250, V _a247, V _a248, V[] _rest244) => {
V z_252 = default;
V L_253 = default;
if (!(Truthy(A_250))) {
return ((V)(""));
}
{ V _t254 = A_250;
{ V _t255 = ListOf(_t254);
{ V _t256 = GetIdx(_t255, 0D);
z_252 = _t256; }
{ V _t257 = GetIdx(_t255, 1D);
L_253 = _t257; }
} }
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_36, V.Undef, p_249, Arr(((V)(0D)), ((V)(0D)), z_252), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\">").V(AOD_64).V(InvokeC(InvokeC(L_253, "map", ref _ic[29], Fn((V _arrowThis273, int _argc258, V _a260, V _a261, V _a262, V _a263, V[] _rest259) => {
V a_266 = default;
V b_268 = default;
V c_270 = default;
V d_272 = default;
{ V _t264 = ListOf(_a260);
{ V _t265 = GetIdx(_t264, 0D);
a_266 = _t265; }
{ V _t267 = GetIdx(_t264, 1D);
b_268 = _t267; }
{ V _t269 = GetIdx(_t264, 2D);
c_270 = _t269; }
{ V _t271 = GetIdx(_t264, 3D);
d_272 = _t271; }
}
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(a_266).S("\" y=\"").N((-ToNum(d_272))).S("\" width=\"").N((ToNum(b_268) - ToNum(a_266))).S("\" height=\"").N((ToNum(d_272) - ToNum(c_270))).S("\" fill=\"url(#q23aV)\"/><rect x=\"").V(a_266).S("\" y=\"").N((-ToNum(d_272))).S("\" width=\"").N((ToNum(b_268) - ToNum(a_266))).S("\" height=\"").N((ToNum(d_272) - ToNum(c_270))).S("\" fill=\"url(#q23aH)\"/>").End()));
}, 1, "", true)), "join", ref _ic[30], ((V)("")))).S("</g>").End()));
return default;
}, 2, "", true);
backL_66 = FnTup((V _arrowThis282, int _argc274, V fn_280, V A_281, V _a278, V _a279, V[] _rest275) => {
return new Tup(NewObj(3).Put("back", ((V)(1D))).Put("build", fn_280).Put("wrap", Fn((V _arrowThis291, int _argc283, V p_289, V s_290, V _a287, V _a288, V[] _rest284) => {
return (GeN(Call(fw_60, V.Undef, p_289), 0D) ? Add(s_290, Call(aoSvg_65, V.Undef, p_289, A_281)) : ((V)("")));
}, 2, "wrap", true)).V, NewObj(2).Put("build", fn_280).Put("wrap", Fn((V _arrowThis300, int _argc292, V p_298, V s_299, V _a296, V _a297, V[] _rest293) => {
return (LtN(Call(fw_60, V.Undef, p_298), 0D) ? s_299 : ((V)("")));
}, 2, "wrap", true)).V);
}, 2, "", true);
sway_67 = Fn((V _arrowThis310, int _argc301, V q_307, V a_308, V d_309, V _a306, V[] _rest302) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"").V(InvokeC(InvokeC(Arr(((V)(0D)), a_308, ((V)(0D)), ((V)(((-ToNum(a_308)) * 0.8))), ((V)(0D))), "map", ref _ic[31], Fn((V _arrowThis318, int _argc311, V v_317, V _a314, V _a315, V _a316, V[] _rest312) => {
return ((V)(JsStrBuf.Begin().V(v_317).S(" ").V(Call(P2_57, V.Undef, q_307)).End()));
}, 1, "", true)), "join", ref _ic[32], ((V)(";")))).S("\" dur=\"").V(d_309).S("s\" calcMode=\"spline\" keyTimes=\"0;0.25;0.5;0.75;1\" keySplines=\"0.45 0 0.55 1;0.45 0 0.55 1;0.45 0 0.55 1;0.45 0 0.55 1\" repeatCount=\"indefinite\"/>").End()));
}, 3, "", true);
BC_68 = Arr(((V)("#7f2030")), ((V)("#1f4f3e")), ((V)("#2b3f7a")), ((V)("#c99a2e")), ((V)("#5a2a5e")), ((V)("#e9dfcc")), ((V)("#3a2a22")), ((V)("#a8592b")), ((V)("#2c2d31")), ((V)("#6b8fb8")), ((V)("#9fb58c")), ((V)("#d9483b")), ((V)("#d8b4a0")), ((V)("#4a6a5a")));
deco_69 = Fn((V _arrowThis332, int _argc319, V o_325, V on_326, V R_327, V x_328, V[] _rest320) => {
double t_333 = 0;
V y_329 = default;
V z_330 = default;
V hm_331 = default;
y_329 = (_argc319 > 4 ? _rest320[0] : V.Undef);
z_330 = (_argc319 > 5 ? _rest320[1] : V.Undef);
hm_331 = (_argc319 > 6 ? _rest320[2] : V.Undef);
t_333 = System.Math.Floor((ToNum(Call(R_327, V.Undef)) * 5D));
if ((t_333 == 0D)) {
double r_334 = 0;
double h_335 = 0;
r_334 = 3.4;
h_335 = Min((ToNum(hm_331) * 0.7), 15D);
InvokeC(o_325, "push", ref _ic[33], Call(cyl_12, V.Undef, Add(Add(x_328, ((V)(r_334))), ((V)(0.5))), y_329, z_330, ((V)(r_334)), ((V)(h_335)), GetIdx(Arr(((V)("#e9e4da")), ((V)("#3f6a8a")), ((V)("#c8693f")), ((V)("#2c2d31")), ((V)("#9fb58c"))), System.Math.Floor((ToNum(Call(R_327, V.Undef)) * 5D))), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.66))), Arr(((V)((h_335 * 0.4))), ((V)(0D)), ((V)(1D))), Arr(((V)((h_335 * 0.82))), ((V)(0D)), ((V)(0.5))), Arr(((V)(h_335)), ((V)(0D)), ((V)(0.6))))).V));
return ((V)(((2D * r_334) + 1D)));
}
if ((t_333 == 1D)) {
InvokeC(o_325, "push", ref _ic[34], Call(cyl_12, V.Undef, Add(x_328, ((V)(4.5))), y_329, z_330, ((V)(3.8)), ((V)(5D)), ((V)("#d86a4a")), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))).V));
Call(sprig_55, V.Undef, o_325, Add(x_328, ((V)(4.5))), Add(y_329, ((V)(5D))), z_330, R_327, V.Null, ((V)(6D)));
return ((V)(9D));
}
if ((t_333 == 2D)) {
double h_336 = 0;
V pv_337 = default;
V F_338 = default;
h_336 = Min((ToNum(hm_331) * 0.55), 12D);
pv_337 = Arr(Add(x_328, ((V)(5D))), y_329, ((V)((ToNum(z_330) - 2.4))));
F_338 = Call(tilt_30, V.Undef, Call(box_11, V.Undef, Add(x_328, ((V)(5D))), y_329, ((V)((ToNum(z_330) - 3D))), ((V)(10D)), ((V)(h_336)), ((V)(1.2)), ((V)("#2c2d31")), Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.08))), pv_337);
InvokeC(o_325, "push", ref _ic[35], F_338);
Call(on_326, V.Undef, F_338, Arr(Call(tilt_30, V.Undef, Call(box_11, V.Undef, Add(x_328, ((V)(5D))), Add(y_329, ((V)(1.4))), ((V)((ToNum(z_330) - 2.35))), ((V)(7D)), ((V)((h_336 - 2.8))), ((V)(0.1)), GetIdx(Arr(((V)("#9fc4d9")), ((V)("#e8c9a0")), ((V)("#b9d6a8"))), System.Math.Floor((ToNum(Call(R_327, V.Undef)) * 3D))), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.08))), pv_337)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return ((V)(10D));
}
if ((t_333 == 3D)) {
V G_339 = default;
G_339 = Call(ball_13, V.Undef, Add(x_328, ((V)(4.5))), Add(y_329, ((V)(7.4))), z_330, ((V)(4.4)), ((V)("#4f86b8")), NewObj(3).Put("k", ((V)(6D))).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).V);
InvokeC(o_325, "push", ref _ic[36], Call(cyl_12, V.Undef, Add(x_328, ((V)(4.5))), y_329, z_330, ((V)(3D)), ((V)(1.2)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(rod_33, V.Undef, Arr(Add(x_328, ((V)(4.5))), Add(y_329, ((V)(1.2))), z_330), Arr(Add(x_328, ((V)(4.5))), Add(y_329, ((V)(3D))), z_330), ((V)(0.5)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), G_339);
Call(Call(glue_48, V.Undef, o_325), V.Undef, G_339, InvokeC(Arr(Call(band_46, V.Undef, Add(x_328, ((V)(4.5))), Add(y_329, ((V)(7D))), z_330, ((V)(4.45)), ((V)(0.7)), GOLD_27, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(20D))).V))), "concat", ref _ic[38], InvokeC(Arr(Arr(((V)((-1.6))), ((V)(1.4))), Arr(((V)(1.8)), ((V)((-0.6))))), "map", ref _ic[37], Fn((V _arrowThis351, int _argc340, V _a342, V _a343, V _a344, V _a345, V[] _rest341) => {
V dx_348 = default;
V dy_350 = default;
{ V _t346 = ListOf(_a342);
{ V _t347 = GetIdx(_t346, 0D);
dx_348 = _t347; }
{ V _t349 = GetIdx(_t346, 1D);
dy_350 = _t349; }
}
return Call(ball_13, V.Undef, Add(Add(x_328, ((V)(4.5))), dx_348), Add(Add(y_329, ((V)(7.4))), dy_350), Add(z_330, ((V)(3.6))), ((V)(1.7)), ((V)("#7fb25a")), NewObj(4).Put("sz", ((V)(0.35))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return ((V)(9D));
}
InvokeC(o_325, "push", ref _ic[39], Call(box_11, V.Undef, Add(x_328, ((V)(3.5))), y_329, z_330, ((V)(7D)), ((V)(3D)), ((V)(7D)), ((V)("#2c2d31")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(ball_13, V.Undef, Add(x_328, ((V)(3.5))), Add(y_329, ((V)(6.4))), z_330, ((V)(3.4)), BR_29, Call(M__40, V.Undef, NewObj(3).Put("k", ((V)(5D))).Put("n", ((V)(12D))).Put("shine", ((V)(1D))).V)));
return ((V)(7D));
return default;
}, 7, "", true);
spine_70 = Fn((V _arrowThis367, int _argc352, V on_358, V B_359, V R_360, V cx_361, V[] _rest353) => {
double s_368 = 0;
V L_369 = default;
V y_362 = default;
V zf_363 = default;
V w_364 = default;
V h_365 = default;
V col_366 = default;
y_362 = (_argc352 > 4 ? _rest353[0] : V.Undef);
zf_363 = (_argc352 > 5 ? _rest353[1] : V.Undef);
w_364 = (_argc352 > 6 ? _rest353[2] : V.Undef);
h_365 = (_argc352 > 7 ? _rest353[3] : V.Undef);
col_366 = (_argc352 > 8 ? _rest353[4] : V.Undef);
s_368 = System.Math.Floor((ToNum(Call(R_360, V.Undef)) * 5D));
L_369 = Arr(Call(box_11, V.Undef, cx_361, ((V)((ToNum(Add(y_362, h_365)) - 0.55))), zf_363, ((V)((ToNum(w_364) - 0.1))), ((V)(0.55)), ((V)(0.1)), Call(shade_21, V.Undef, col_366, ((V)(0.68))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, cx_361, y_362, zf_363, ((V)((ToNum(w_364) - 0.1))), ((V)(0.45)), ((V)(0.1)), Call(shade_21, V.Undef, col_366, ((V)(0.72))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
if ((s_368 == 0D)) {
InvokeC(L_369, "push", ref _ic[40], Call(box_11, V.Undef, cx_361, Add(y_362, ((V)((ToNum(h_365) * 0.8)))), zf_363, ((V)((ToNum(w_364) * 0.82))), ((V)(0.7)), ((V)(0.1)), GOLD_27, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(box_11, V.Undef, cx_361, Add(y_362, ((V)((ToNum(h_365) * 0.14)))), zf_363, ((V)((ToNum(w_364) * 0.82))), ((V)(0.5)), ((V)(0.1)), GOLD_27, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(box_11, V.Undef, cx_361, Add(y_362, ((V)((ToNum(h_365) * 0.5)))), zf_363, ((V)((ToNum(w_364) * 0.36))), ((V)((ToNum(h_365) * 0.16))), ((V)(0.1)), Call(shade_21, V.Undef, GOLD_27, ((V)(0.9))), Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
} else {
if ((s_368 == 1D)) {
V ly_370 = default;
ly_370 = Add(y_362, ((V)((ToNum(h_365) * 0.52))));
InvokeC(L_369, "push", ref _ic[41], Call(box_11, V.Undef, cx_361, ly_370, zf_363, ((V)((ToNum(w_364) * 0.8))), ((V)((ToNum(h_365) * 0.22))), ((V)(0.1)), ((V)("#f2ead8")), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, cx_361, Add(ly_370, ((V)((ToNum(h_365) * 0.15)))), zf_363, ((V)((ToNum(w_364) * 0.5))), ((V)(0.35)), ((V)(0.1)), ((V)("#3a2a22")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, cx_361, Add(ly_370, ((V)((ToNum(h_365) * 0.07)))), zf_363, ((V)((ToNum(w_364) * 0.6))), ((V)(0.35)), ((V)(0.1)), ((V)("#3a2a22")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
} else {
if ((s_368 == 2D)) {
InvokeC(L_369, "push", ref _ic[42], Call(box_11, V.Undef, cx_361, Add(y_362, ((V)(0.45))), zf_363, ((V)((ToNum(w_364) - 0.1))), ((V)((ToNum(h_365) * 0.3))), ((V)(0.1)), GetIdx(Arr(((V)("#f2ead8")), ((V)("#2c2d31")), ((V)("#c99a2e")), ((V)("#7f2030"))), System.Math.Floor((ToNum(Call(R_360, V.Undef)) * 4D))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, cx_361, Add(y_362, ((V)((ToNum(h_365) * 0.66)))), zf_363, ((V)((ToNum(w_364) * 0.7))), ((V)((ToNum(h_365) * 0.06))), ((V)(0.1)), ((V)("#ffffff")), NewObj(3).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.7))).V));
} else {
if ((s_368 == 3D)) {
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis378, int _argc371, V i_377, V _a374, V _a375, V _a376, V[] _rest372) => {
return InvokeC(L_369, "push", ref _ic[43], Call(box_11, V.Undef, cx_361, Add(y_362, ((V)((ToNum(h_365) * (0.74 + (ToNum(i_377) * 0.05)))))), zf_363, ((V)((ToNum(w_364) * 0.8))), ((V)(0.25)), ((V)(0.1)), GOLD_27, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
} else {
InvokeC(L_369, "push", ref _ic[44], Call(box_11, V.Undef, cx_361, Add(y_362, ((V)((ToNum(h_365) * 0.25)))), zf_363, ((V)((ToNum(w_364) * 0.8))), ((V)((ToNum(h_365) * 0.5))), ((V)(0.1)), Call(shade_21, V.Undef, col_366, ((V)(1.22))), NewObj(2).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, cx_361, Add(y_362, ((V)((ToNum(h_365) * 0.5)))), zf_363, ((V)((ToNum(w_364) * 0.5))), ((V)(0.4)), ((V)(0.1)), Call(shade_21, V.Undef, col_366, ((V)(0.6))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}
}
}
}
Call(on_358, V.Undef, B_359, L_369, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 9, "", true);
bk_71 = Fn((V _arrowThis396, int _argc379, V o_385, V on_386, V R_387, V x0_388, V[] _rest380) => {
V x_397 = default;
V x1_389 = default;
V y_390 = default;
V zb_391 = default;
V dm_392 = default;
V hm_393 = default;
V dc_394 = default;
V sh_395 = default;
x1_389 = (_argc379 > 4 ? _rest380[0] : V.Undef);
y_390 = (_argc379 > 5 ? _rest380[1] : V.Undef);
zb_391 = (_argc379 > 6 ? _rest380[2] : V.Undef);
dm_392 = (_argc379 > 7 ? _rest380[3] : V.Undef);
hm_393 = (_argc379 > 8 ? _rest380[4] : V.Undef);
dc_394 = (_argc379 > 9 ? _rest380[5] : V.Undef);
sh_395 = (_argc379 > 10 ? _rest380[6] : V.Undef);
x_397 = Add(x0_388, ((V)(0.3)));
if (Truthy(sh_395)) {
Call(on_386, V.Undef, sh_395, Arr(Call(box_11, V.Undef, ((V)((ToNum(Add(x0_388, x1_389)) / 2D))), Add(y_390, ((V)(0.03))), Add(Add(zb_391, dm_392), ((V)(0.6))), ((V)(((ToNum(x1_389) - ToNum(x0_388)) - 1D))), ((V)(0.05)), ((V)(2.4)), ((V)("#000000")), NewObj(3).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.16))).V), Call(box_11, V.Undef, ((V)((ToNum(Add(x0_388, x1_389)) / 2D))), Add(y_390, ((V)(0.03))), Add(zb_391, ((V)(2D))), ((V)(((ToNum(x1_389) - ToNum(x0_388)) - 1D))), ((V)(0.05)), ((V)(4D)), ((V)("#000000")), NewObj(3).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.22))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
}
while (LtN(x_397, (ToNum(x1_389) - 2.4))) {
V k_398 = default;
double room_399 = 0;
double w_400 = 0;
double h_401 = 0;
double d_402 = 0;
V B_403 = default;
k_398 = Call(R_387, V.Undef);
room_399 = ((ToNum(x1_389) - ToNum(x_397)) - 0.3);
if (Truthy(((dc_394 is var _t404 && !Truthy(_t404) ? _t404 : (LtN(k_398, 0.12) ? V.True : V.False)) is var _t405 && !Truthy(_t405) ? _t405 : ((room_399 > 11D) ? V.True : V.False)))) {
x_397 = Add(x_397, Add(Call(dc_394, V.Undef, o_385, on_386, R_387, x_397, y_390, Add(zb_391, ((V)((ToNum(dm_392) / 2D)))), hm_393), ((V)(0.8))));
continue;
}
if ((LtN(k_398, 0.24) && (room_399 > 13D))) {
double w_406 = 0;
V yy_407 = default;
w_406 = (10D + (ToNum(Call(R_387, V.Undef)) * 2.6));
yy_407 = y_390;
Call(rep_45, V.Undef, ((V)((2D + System.Math.Floor((ToNum(Call(R_387, V.Undef)) * 3D))))), Fn((V _arrowThis415, int _argc408, V j_414, V _a411, V _a412, V _a413, V[] _rest409) => {
double t_416 = 0;
double ww_417 = 0;
double dd_418 = 0;
double cx_419 = 0;
V B_420 = default;
t_416 = (1.8 + (ToNum(Call(R_387, V.Undef)) * 1.4));
ww_417 = (w_406 - (ToNum(j_414) * 0.9));
dd_418 = ((ToNum(dm_392) - 2D) - (ToNum(j_414) * 0.8));
cx_419 = (ToNum(Add(x_397, ((V)((w_406 / 2D))))) - (ToNum(j_414) * 0.2));
B_420 = Call(box_11, V.Undef, ((V)(cx_419)), yy_407, Add(zb_391, ((V)((ToNum(dm_392) / 2D)))), ((V)(ww_417)), ((V)(t_416)), ((V)(dd_418)), GetIdx(BC_68, System.Math.Floor((ToNum(Call(R_387, V.Undef)) * ToNum(GetC(BC_68, "length", ref _ic[45]))))), NewObj(2).Put("r", ((V)(0.4))).Put("mat", ((V)("fab"))).V);
InvokeC(o_385, "push", ref _ic[46], B_420);
Call(on_386, V.Undef, B_420, Arr(Call(box_11, V.Undef, ((V)(cx_419)), Add(yy_407, ((V)(0.3))), Add(Add(Add(zb_391, ((V)((ToNum(dm_392) / 2D)))), ((V)((dd_418 / 2D)))), ((V)(0.05))), ((V)((ww_417 - 1.2))), ((V)((t_416 - 0.6))), ((V)(0.1)), ((V)("#f2ead8")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(cx_419)), Add(yy_407, ((V)((t_416 * 0.45)))), Add(Add(Add(zb_391, ((V)((ToNum(dm_392) / 2D)))), ((V)((dd_418 / 2D)))), ((V)(0.07))), ((V)((ww_417 - 1.4))), ((V)(0.12)), ((V)(0.05)), ((V)("#d8ccb2")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
yy_407 = Add(yy_407, ((V)(t_416)));
return default;
}, 1, "", true));
x_397 = Add(x_397, ((V)((w_406 + 0.8))));
continue;
}
w_400 = (2.2 + (ToNum(Call(R_387, V.Undef)) * 2.6));
h_401 = (ToNum(hm_393) * (0.62 + (ToNum(Call(R_387, V.Undef)) * 0.34)));
d_402 = (ToNum(dm_392) - (ToNum(Call(R_387, V.Undef)) * 3D));
B_403 = Call(box_11, V.Undef, Add(x_397, ((V)((w_400 / 2D)))), y_390, Add(zb_391, ((V)((d_402 / 2D)))), ((V)(w_400)), ((V)(h_401)), ((V)(d_402)), GetIdx(BC_68, System.Math.Floor((ToNum(Call(R_387, V.Undef)) * ToNum(GetC(BC_68, "length", ref _ic[47]))))), NewObj(2).Put("r", ((V)(0.4))).Put("mat", ((V)("fab"))).V);
InvokeC(o_385, "push", ref _ic[48], B_403);
Call(spine_70, V.Undef, on_386, B_403, R_387, Add(x_397, ((V)((w_400 / 2D)))), y_390, Add(Add(zb_391, ((V)(d_402))), ((V)(0.05))), ((V)(w_400)), ((V)(h_401)), GetC(B_403, "col", ref _ic[49]));
Call(on_386, V.Undef, B_403, Arr(Call(box_11, V.Undef, Add(x_397, ((V)((w_400 / 2D)))), Add(Add(y_390, ((V)(h_401))), ((V)(0.02))), ((V)((ToNum(Add(zb_391, ((V)((d_402 / 2D))))) - 0.3))), ((V)((w_400 - 0.5))), ((V)(0.06)), ((V)((d_402 - 1D))), ((V)("#efe4cc")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
x_397 = Add(x_397, ((V)((w_400 + 0.25))));
}
return default;
}, 11, "", true);
Set(N_25, "cube23", Fn((V _arrowThis428, int _argc421, V S_427, V _a424, V _a425, V _a426, V[] _rest422) => {
V PB_429 = default;
V CORE_430 = default;
V HB_431 = default;
double W_432 = 0;
double T_433 = 0;
double C_434 = 0;
double H_435 = 0;
double D_436 = 0;
V piv_437 = default;
V RL_438 = default;
PB_429 = ((V)("#ece6d8"));
CORE_430 = ((V)("#b99a6c"));
HB_431 = ((V)("#7a5a3c"));
W_432 = 40D;
T_433 = 1.8;
C_434 = 36D;
H_435 = ((3D * C_434) + (4D * T_433));
D_436 = 30D;
piv_437 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
RL_438 = Fn((V _arrowThis446, int _argc439, V v_445, V _a442, V _a443, V _a444, V[] _rest440) => {
return v_445;
}, 1, "", true);
return NewObj(7).Put("w", ((V)((W_432 + 10D)))).Put("d", ((V)((D_436 + 6D)))).Put("topH", ((V)(H_435))).Put("topW", ((V)(24D))).Put("build", Fn((V _arrowThis453, int _argc447, V _a449, V _a450, V _a451, V _a452, V[] _rest448) => {
V o_454 = default;
V on_455 = default;
V R_456 = default;
V SL_457 = default;
V SR_458 = default;
V SH_459 = default;
V BIN_460 = default;
double y1_461 = 0;
V LB_462 = default;
double y2_463 = 0;
V JAR_464 = default;
V MG_465 = default;
o_454 = Arr();
on_455 = Call(glue_48, V.Undef, o_454);
R_456 = Call(R0_47, V.Undef, ((V)("cube")));
SL_457 = Call(box_11, V.Undef, ((V)((-((W_432 / 2D) - (T_433 / 2D))))), ((V)(0D)), ((V)(0.3)), ((V)(T_433)), ((V)(H_435)), ((V)((D_436 - 0.6))), PB_429, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
SR_458 = Call(box_11, V.Undef, ((V)(((W_432 / 2D) - (T_433 / 2D)))), ((V)(0D)), ((V)(0.3)), ((V)(T_433)), ((V)(H_435)), ((V)((D_436 - 0.6))), PB_429, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
InvokeC(o_454, "push", ref _ic[50], SL_457, SR_458);
InvokeC(Arr(SL_457, SR_458), "forEach", ref _ic[51], Fn((V _arrowThis474, int _argc466, V P_472, V i_473, V _a470, V _a471, V[] _rest467) => {
return Call(on_455, V.Undef, P_472, Arr(Call(box_11, V.Undef, ((V)(((Truthy(i_473) ? 1D : (-1D)) * ((W_432 / 2D) - (T_433 / 2D))))), ((V)(0D)), ((V)(0.3)), ((V)((T_433 + 0.12))), ((V)(4.4)), ((V)((D_436 - 0.48))), ((V)("#d9ccb0")), Call(PL_42, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V))));
}, 2, "", true));
SH_459 = Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis482, int _argc475, V i_481, V _a478, V _a479, V _a480, V[] _rest476) => {
return Call(box_11, V.Undef, ((V)(0D)), ((V)((ToNum(i_481) * (C_434 + T_433)))), ((V)(0.4)), ((V)((W_432 - (2D * T_433)))), ((V)(T_433)), ((V)((D_436 - 0.8))), PB_429, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V));
}, 1, "", true));
InvokeC(SH_459, "forEach", ref _ic[53], Fn((V _arrowThis490, int _argc483, V s_489, V _a486, V _a487, V _a488, V[] _rest484) => {
return InvokeC(o_454, "push", ref _ic[52], s_489);
}, 1, "", true));
Call(on_455, V.Undef, GetIdx(SH_459, 1D), Arr(Call(box_11, V.Undef, ((V)((((W_432 / 2D) - T_433) - 2.6))), ((V)((C_434 + T_433))), ((V)(((D_436 / 2D) + 0.05))), ((V)(4.4)), ((V)(T_433)), ((V)(0.1)), CORE_430, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_455, V.Undef, GetIdx(SH_459, 1D), Call(pipe_34, V.Undef, Arr(Arr(((V)((((W_432 / 2D) - T_433) - 4.8))), ((V)((C_434 + (2D * T_433)))), ((V)(((D_436 / 2D) - 0.1)))), Arr(((V)((((W_432 / 2D) - T_433) - 6.4))), ((V)(((C_434 + (2D * T_433)) + 1.4))), ((V)(((D_436 / 2D) + 1.4)))), Arr(((V)((((W_432 / 2D) - T_433) - 7.2))), ((V)(((C_434 + (2D * T_433)) + 3.2))), ((V)(((D_436 / 2D) + 1D))))), ((V)(0.28)), ((V)("#f6f2ea")), Call(PL_42, V.Undef, NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V)));
Call(on_455, V.Undef, GetIdx(SH_459, 3D), Arr(Call(box_11, V.Undef, ((V)((((-W_432) / 2D) + 6D))), ((V)((H_435 + 0.02))), ((V)(6D)), ((V)(6D)), ((V)(0.06)), ((V)(4D)), CORE_430, NewObj(3).Put("r", ((V)(1D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.55))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
BIN_460 = Call(box_11, V.Undef, ((V)(0D)), ((V)(T_433)), ((V)(1.6)), ((V)((C_434 - 2D))), ((V)((C_434 - 4D))), ((V)((D_436 - 6D))), ((V)("#8d9096")), Call(F__41, V.Undef, NewObj(1).Put("r", ((V)(2D))).V));
InvokeC(o_454, "push", ref _ic[54], BIN_460);
Call(on_455, V.Undef, BIN_460, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(((T_433 + C_434) - 13D))), ((V)(13.65)), ((V)(10D)), ((V)(3.6)), ((V)(0.1)), ((V)("#3a3c40")), NewObj(2).Put("r", ((V)(1.6))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((-10D))), ((V)((T_433 + 6D))), ((V)(13.65)), ((V)(7D)), ((V)(4D)), ((V)(0.1)), ((V)("#f2efe6")), NewObj(2).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_455, V.Undef, BIN_460, Arr(Call(box_11, V.Undef, ((V)(9D)), ((V)(((T_433 + C_434) - 4D))), ((V)(7D)), ((V)(4.4)), ((V)(1.2)), ((V)(9D)), ((V)("#e86f5a")), Call(F__41, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_11, V.Undef, ((V)(9D)), ((V)(((T_433 + C_434) - 12.4))), ((V)(14.3)), ((V)(4.4)), ((V)(9.6)), ((V)(1.2)), ((V)("#e86f5a")), Call(F__41, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_11, V.Undef, ((V)(9D)), ((V)(((T_433 + C_434) - 9D))), ((V)(14.95)), ((V)(4.5)), ((V)(1.2)), ((V)(0.1)), ((V)("#f2efe6")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
y1_461 = (C_434 + (2D * T_433));
Call(bk_71, V.Undef, o_454, on_455, R_456, ((V)((((-W_432) / 2D) + T_433))), ((V)(10D)), ((V)(y1_461)), ((V)((((-D_436) / 2D) + 0.8))), ((V)(20D)), ((V)(26D)), V.Null, GetIdx(SH_459, 1D));
InvokeC(Arr(SL_457, SR_458), "forEach", ref _ic[56], Fn((V _arrowThis499, int _argc491, V P_497, V i_498, V _a495, V _a496, V[] _rest492) => {
double xf_500 = 0;
xf_500 = ((Truthy(i_498) ? 1D : (-1D)) * ((W_432 / 2D) - T_433));
Call(on_455, V.Undef, P_497, InvokeC(Arr(((V)(1D)), ((V)(2D))), "map", ref _ic[55], Fn((V _arrowThis508, int _argc501, V k_507, V _a504, V _a505, V _a506, V[] _rest502) => {
return Call(solid_20, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(10D)), ((V)(((ToNum(k_507) * (C_434 + T_433)) + (T_433 / 2D)))))).Put("a", ((V)(1.1))).Put("b", ((V)(1.1))).Put("n", ((V)(10D))).Put("rings", (Truthy(i_498) ? Arr(Arr(((V)((xf_500 - 0.12))), ((V)(0D))), Arr(((V)(xf_500)), ((V)(0D)))) : Arr(Arr(((V)(xf_500)), ((V)(0D))), Arr(((V)((xf_500 + 0.12))), ((V)(0D)))))).Put("col", ((V)("#c9ced3"))).Put("mat", ((V)("metal"))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)((Truthy(i_498) ? (-1D) : 1D))), ((V)(0D)), ((V)(0D))));
return default;
}, 2, "", true));
LB_462 = Call(box_11, V.Undef, ((V)(12.3)), ((V)(y1_461)), ((V)((-2D))), ((V)(2.6)), ((V)(24D)), ((V)(18D)), ((V)("#2b3f7a")), NewObj(2).Put("r", ((V)(0.4))).Put("mat", ((V)("fab"))).V);
Call(tilt_30, V.Undef, LB_462, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)((-0.18))), Arr(((V)(13.6)), ((V)(y1_461)), ((V)((-2D)))));
InvokeC(o_454, "push", ref _ic[57], LB_462);
y2_463 = ((2D * (C_434 + T_433)) + T_433);
InvokeC(Arr(Arr(((V)("#d9483b")), ((V)(24D)), ((V)(4.2))), Arr(((V)("#3f7fc8")), ((V)(22.6)), ((V)(3.4))), Arr(((V)("#f2c14a")), ((V)(21D)), ((V)(3D)))), "reduce", ref _ic[59], Fn((V _arrowThis524, int _argc509, V yy_515, V _a512, V i_516, V _a514, V[] _rest510) => {
V G_525 = default;
V col_519 = default;
V w_521 = default;
V h_523 = default;
{ V _t517 = ListOf(_a512);
{ V _t518 = GetIdx(_t517, 0D);
col_519 = _t518; }
{ V _t520 = GetIdx(_t517, 1D);
w_521 = _t520; }
{ V _t522 = GetIdx(_t517, 2D);
h_523 = _t522; }
}
G_525 = Call(box_11, V.Undef, ((V)(((-5D) + (ToNum(i_516) * 0.6)))), yy_515, ((V)((-1D))), w_521, h_523, ((V)((22D - ToNum(i_516)))), col_519, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V));
InvokeC(o_454, "push", ref _ic[58], G_525);
Call(on_455, V.Undef, G_525, Arr(Call(box_11, V.Undef, ((V)(((-5D) + (ToNum(i_516) * 0.6)))), Add(yy_515, ((V)((ToNum(h_523) * 0.5)))), ((V)((((-1D) + ((22D - ToNum(i_516)) / 2D)) + 0.05))), ((V)((ToNum(w_521) - 3D))), ((V)((ToNum(h_523) * 0.36))), ((V)(0.1)), ((V)("#ffffff")), NewObj(3).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.8))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return Add(yy_515, h_523);
return default;
}, 3, "", true), ((V)(y2_463)));
JAR_464 = Call(cyl_12, V.Undef, ((V)(12D)), ((V)(y2_463)), ((V)((-2D))), ((V)(4D)), ((V)(11D)), ((V)("#dff2f8")), NewObj(4).Put("n", ((V)(14D))).Put("op", ((V)(0.42))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.92))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.7))))).V);
InvokeC(o_454, "push", ref _ic[60], JAR_464);
Call(on_455, V.Undef, JAR_464, Arr(Call(cyl_12, V.Undef, ((V)(12D)), ((V)((y2_463 + 0.2))), ((V)((-2D))), ((V)(3.6)), ((V)(4.6)), ((V)("#d4a548")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_12, V.Undef, ((V)(12D)), ((V)((y2_463 + 11D))), ((V)((-2D))), ((V)(3D)), ((V)(1.4)), ((V)("#6a6e74")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V))));
MG_465 = Call(gmug_56, V.Undef, o_454, ((V)((-9D))), ((V)(H_435)), ((V)(2D)), ((V)("#4f9a4a")));
InvokeC(Arr(Arr(((V)("#e86f5a")), ((V)((-1.2))), ((V)(0.6))), Arr(((V)("#2b3f7a")), ((V)(0.8)), ((V)((-0.8)))), Arr(((V)("#f2c14a")), ((V)(0D)), ((V)(1D)))), "forEach", ref _ic[61], Fn((V _arrowThis539, int _argc526, V _a528, V _a529, V _a530, V _a531, V[] _rest527) => {
V col_534 = default;
V dx_536 = default;
V dz_538 = default;
{ V _t532 = ListOf(_a528);
{ V _t533 = GetIdx(_t532, 0D);
col_534 = _t533; }
{ V _t535 = GetIdx(_t532, 1D);
dx_536 = _t535; }
{ V _t537 = GetIdx(_t532, 2D);
dz_538 = _t537; }
}
return Call(Call(glue_48, V.Undef, o_454), V.Undef, MG_465, Arr(Call(rod_33, V.Undef, Arr(Add(((V)((-9D))), dx_536), ((V)((H_435 + 6.4))), Add(((V)(2D)), dz_538)), Arr(((V)(((-9D) + (ToNum(dx_536) * 1.6)))), ((V)((H_435 + 13D))), ((V)((2D + (ToNum(dz_538) * 1.6))))), ((V)(0.35)), col_534, Call(PL_42, V.Undef, NewObj(1).Put("n", ((V)(5D))).V))));
}, 1, "", true));
InvokeC(o_454, "push", ref _ic[62], Call(ball_13, V.Undef, ((V)(8D)), ((V)((H_435 + 3.2))), ((V)(4D)), ((V)(4D)), ((V)("#ffd23a")), Call(PL_42, V.Undef, NewObj(4).Put("sx", ((V)(1.25))).Put("sy", ((V)(0.85))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).V)), Call(ball_13, V.Undef, ((V)(10.4)), ((V)((H_435 + 8D))), ((V)(4.4)), ((V)(2.6)), ((V)("#ffd23a")), Call(PL_42, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)), Call(ball_13, V.Undef, ((V)(13D)), ((V)((H_435 + 7.6))), ((V)(4.4)), ((V)(1.2)), ((V)("#ff8a2a")), Call(PL_42, V.Undef, NewObj(4).Put("sx", ((V)(1.3))).Put("sy", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
return o_454;
return default;
}, 0, "build", true)).Put("layers", Call(backL_66, V.Undef, FnTup((V _arrowThis546, int _argc540, V _a542, V _a543, V _a544, V _a545, V[] _rest541) => {
return new Tup(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((((-D_436) / 2D) + 0.3))), ((V)(W_432)), ((V)(H_435)), ((V)(0.6)), HB_431, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0D))).V)));
}, 0, "", true), Arr(((V)((((-D_436) / 2D) + 0.62))), Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis554, int _argc547, V i_553, V _a550, V _a551, V _a552, V[] _rest548) => {
return Arr(((V)((((-W_432) / 2D) + T_433))), ((V)(((W_432 / 2D) - T_433))), ((V)(((ToNum(i_553) * (C_434 + T_433)) + T_433))), ((V)((ToNum(Add(i_553, ((V)(1D)))) * (C_434 + T_433)))));
}, 1, "", true))))).Put("fx", Fn((V _arrowThis562, int _argc555, V c_561, V _a558, V _a559, V _a560, V[] _rest556) => {
V O_563 = default;
V M_564 = default;
if (LtN(Call(face_59, V.Undef, c_561, ((V)(1D)), ((V)(0D))), 0.12)) {
return NewObj(0).V;
}
O_563 = Call(rp_49, V.Undef, RL_438, piv_437, Arr(((V)(((W_432 / 2D) + 0.08))), ((V)(80D)), ((V)(9D))));
M_564 = Call(frame_36, V.Undef, GetC(c_561, "p", ref _ic[63]), O_563, Call(RL_438, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)((-1D))))), Call(RL_438, V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))));
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_564).S("\"><g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0 3.5 0;5 3.5 0;-2 3.5 0;3 3.5 0;0 3.5 0\" dur=\"4.6s\" repeatCount=\"indefinite\"/><rect x=\"0\" y=\"0\" width=\"7\" height=\"7\" fill=\"#ffe66b\" stroke=\"#e0c24a\" stroke-width=\"0.2\"/><path d=\"M1.2 2.4H5.6M1.2 3.8H5M1.2 5.2H4.2\" stroke=\"#7a6a3a\" stroke-width=\"0.35\" stroke-linecap=\"round\"/></g></g>").End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "pipe23", Fn((V _arrowThis572, int _argc565, V S_571, V _a568, V _a569, V _a570, V[] _rest566) => {
V PN_573 = default;
V IR_574 = default;
double W_575 = 0;
double D_576 = 0;
double TH_577 = 0;
V YS_578 = default;
double PX_579 = 0;
double PZ_580 = 0;
V H_581 = default;
V CN_582 = default;
PN_573 = ((V)("#dca96c"));
IR_574 = ((V)("#2b2c30"));
W_575 = 96D;
D_576 = 30D;
TH_577 = 3.2;
YS_578 = Arr(((V)(7D)), ((V)(42D)), ((V)(77D)), ((V)(112D)), ((V)(147D)));
PX_579 = ((W_575 / 2D) - 6D);
PZ_580 = ((D_576 / 2D) - 5D);
H_581 = Add(GetIdx(YS_578, 4D), ((V)(TH_577)));
CN_582 = Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D))));
return NewObj(8).Put("w", ((V)((W_575 + 6D)))).Put("d", ((V)((D_576 + 8D)))).Put("topH", H_581).Put("topW", ((V)(60D))).Put("glow", Fn((V _arrowThis589, int _argc583, V _a585, V _a586, V _a587, V _a588, V[] _rest584) => {
return NewObj(2).Put("y", ((V)(120D))).Put("r", ((V)(60D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis596, int _argc590, V _a592, V _a593, V _a594, V _a595, V[] _rest591) => {
V o_597 = default;
V on_598 = default;
V R_599 = default;
V PK_600 = default;
V y0_601 = default;
V roll_602 = default;
V CF_603 = default;
V y1_604 = default;
V y2_605 = default;
V POT_606 = default;
V CK_607 = default;
V y3_608 = default;
V y4_609 = default;
V CAM_610 = default;
o_597 = Arr();
on_598 = Call(glue_48, V.Undef, o_597);
R_599 = Call(R0_47, V.Undef, ((V)("pipe")));
PK_600 = InvokeC(YS_578, "map", ref _ic[64], Fn((V _arrowThis618, int _argc611, V y_617, V _a614, V _a615, V _a616, V[] _rest612) => {
return Call(box_11, V.Undef, ((V)(0D)), y_617, ((V)(0D)), ((V)(W_575)), ((V)(TH_577)), ((V)(D_576)), PN_573, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V));
}, 1, "", true));
InvokeC(PK_600, "forEach", ref _ic[66], Fn((V _arrowThis626, int _argc619, V s_625, V _a622, V _a623, V _a624, V[] _rest620) => {
return InvokeC(o_597, "push", ref _ic[65], s_625);
}, 1, "", true));
InvokeC(PK_600, "forEach", ref _ic[73], Fn((V _arrowThis635, int _argc627, V P_633, V i_634, V _a631, V _a632, V[] _rest628) => {
V y_636 = default;
y_636 = GetK(YS_578, i_634);
Call(on_598, V.Undef, P_633, Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis643, int _argc637, V _a639, V _a640, V _a641, V _a642, V[] _rest638) => {
return Call(cyl_12, V.Undef, ((V)(((ToNum(Call(R_599, V.Undef)) - 0.5) * (W_575 - 20D)))), Add(Add(y_636, ((V)(TH_577))), ((V)(0.02))), ((V)(((ToNum(Call(R_599, V.Undef)) - 0.5) * (D_576 - 10D)))), Add(((V)(1.1)), Call(R_599, V.Undef)), ((V)(0.05)), ((V)("#a06c3a")), NewObj(4).Put("n", ((V)(10D))).Put("rz", ((V)(0.7))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.7))).V);
}, 0, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_598, V.Undef, P_633, InvokeC(Arr(((V)(0.9)), ((V)(2.2))), "map", ref _ic[67], Fn((V _arrowThis651, int _argc644, V t_650, V _a647, V _a648, V _a649, V[] _rest645) => {
return Call(slabX_15, V.Undef, ((V)(0D)), Add(y_636, t_650), ((V)(((D_576 / 2D) + 0.05))), ((V)((W_575 - 3D))), ((V)(0.22)), ((V)(0.1)), Call(shade_21, V.Undef, PN_573, ((V)(0.78))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_598, V.Undef, P_633, InvokeC(InvokeC(CN_582, "map", ref _ic[69], Fn((V _arrowThis683, int _argc672, V _a674, V _a675, V _a676, V _a677, V[] _rest673) => {
V sx_680 = default;
V sz_682 = default;
{ V _t678 = ListOf(_a674);
{ V _t679 = GetIdx(_t678, 0D);
sx_680 = _t679; }
{ V _t681 = GetIdx(_t678, 1D);
sz_682 = _t681; }
}
return Call(cyl_12, V.Undef, ((V)((ToNum(sx_680) * PX_579))), Add(y_636, ((V)(TH_577))), ((V)((ToNum(sz_682) * PZ_580))), ((V)(2.8)), ((V)(0.7)), IR_574, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V));
}, 1, "", true)), "concat", ref _ic[70], InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(CN_582, "map", ref _ic[68], Fn((V _arrowThis663, int _argc652, V _a654, V _a655, V _a656, V _a657, V[] _rest653) => {
V sx_660 = default;
V sz_662 = default;
{ V _t658 = ListOf(_a654);
{ V _t659 = GetIdx(_t658, 0D);
sx_660 = _t659; }
{ V _t661 = GetIdx(_t658, 1D);
sz_662 = _t661; }
}
return Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis671, int _argc664, V q_670, V _a667, V _a668, V _a669, V[] _rest665) => {
return Call(ball_13, V.Undef, ((V)(((ToNum(sx_660) * PX_579) + (FdLibm.Cos((((ToNum(q_670) * PI_26) / 2D) + 0.78)) * 2.1)))), Add(Add(y_636, ((V)(TH_577))), ((V)(0.8))), ((V)(((ToNum(sz_662) * PZ_580) + (FdLibm.Sin((((ToNum(q_670) * PI_26) / 2D) + 0.78)) * 2.1)))), ((V)(0.42)), ((V)("#5a5c62")), Call(M__40, V.Undef, NewObj(4).Put("sy", ((V)(0.5))).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
}, 1, "", true))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_598, V.Undef, P_633, InvokeC(Arr(), "concat", ref _ic[71], Call(rep_45, V.Undef, ((V)(2D)), Fn((V _arrowThis691, int _argc684, V j_690, V _a687, V _a688, V _a689, V[] _rest685) => {
return Call(slabX_15, V.Undef, ((V)(0D)), Add(Add(y_636, ((V)(TH_577))), ((V)(0.02))), ((V)(((((-D_576) / 2D) + 3D) + (ToNum(j_690) * (D_576 - 6D))))), ((V)((W_575 - 2D))), ((V)(0.03)), ((V)(0.9)), Call(shade_21, V.Undef, PN_573, ((V)(0.85))), NewObj(3).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.6))).V);
}, 1, "", true))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_598, V.Undef, P_633, InvokeC(CN_582, "map", ref _ic[72], Fn((V _arrowThis703, int _argc692, V _a694, V _a695, V _a696, V _a697, V[] _rest693) => {
V sx_700 = default;
V sz_702 = default;
{ V _t698 = ListOf(_a694);
{ V _t699 = GetIdx(_t698, 0D);
sx_700 = _t699; }
{ V _t701 = GetIdx(_t698, 1D);
sz_702 = _t701; }
}
return Call(cyl_12, V.Undef, ((V)((ToNum(sx_700) * PX_579))), ((V)((ToNum(y_636) - 0.7))), ((V)((ToNum(sz_702) * PZ_580))), ((V)(2.8)), ((V)(0.7)), IR_574, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V));
}, 1, "", true)));
return default;
}, 2, "", true));
InvokeC(CN_582, "forEach", ref _ic[76], Fn((V _arrowThis715, int _argc704, V _a706, V _a707, V _a708, V _a709, V[] _rest705) => {
double x_716 = 0;
double z_717 = 0;
V sx_712 = default;
V sz_714 = default;
{ V _t710 = ListOf(_a706);
{ V _t711 = GetIdx(_t710, 0D);
sx_712 = _t711; }
{ V _t713 = GetIdx(_t710, 1D);
sz_714 = _t713; }
}
x_716 = (ToNum(sx_712) * PX_579);
z_717 = (ToNum(sz_714) * PZ_580);
InvokeC(o_597, "push", ref _ic[74], Call(cyl_12, V.Undef, ((V)(x_716)), ((V)(0D)), ((V)(z_717)), ((V)(3.2)), ((V)(0.8)), IR_574, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_12, V.Undef, ((V)(x_716)), ((V)(0.8)), ((V)(z_717)), ((V)(1.5)), ((V)((ToNum(GetIdx(YS_578, 0D)) - 1.5))), IR_574, Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V)));
{
double i_718 = 0;
i_718 = 0D;
while (true) {
if (!((i_718 < 4D))) break;
V a_720 = default;
double b_721 = 0;
V Pp_722 = default;
a_720 = Add(Add(GetIdx(YS_578, i_718), ((V)(TH_577))), ((V)(0.7)));
b_721 = (ToNum(GetIdx(YS_578, (i_718 + 1D))) - 0.7);
Pp_722 = Call(cyl_12, V.Undef, ((V)(x_716)), a_720, ((V)(z_717)), ((V)(1.5)), ((V)((b_721 - ToNum(a_720)))), IR_574, Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V));
InvokeC(o_597, "push", ref _ic[75], Pp_722);
Call(on_598, V.Undef, Pp_722, Arr(Call(band_46, V.Undef, ((V)(x_716)), ((V)(((ToNum(Add(a_720, ((V)(b_721)))) / 2D) - 0.8))), ((V)(z_717)), ((V)(1.8)), ((V)(1.6)), ((V)("#3a3b40")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V))));
i_718++;
}
}
Call(on_598, V.Undef, GetIdx(PK_600, 4D), Arr(Call(cyl_12, V.Undef, ((V)(x_716)), Add(H_581, ((V)(0.7))), ((V)(z_717)), ((V)(1.9)), ((V)(2.4)), IR_574, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(10D))).V))));
return default;
}, 1, "", true));
y0_601 = Add(GetIdx(YS_578, 0D), ((V)(TH_577)));
roll_602 = Fn((V _arrowThis732, int _argc723, V cz_729, V cy_730, V col_731, V _a728, V[] _rest724) => {
V Rl_733 = default;
Rl_733 = Call(solid_20, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(cz_729, cy_730)).Put("a", ((V)(5.2))).Put("b", ((V)(5.2))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)((-38D))), ((V)(0D)), ((V)(0.9))), Arr(((V)((-37.2))), ((V)(0D)), ((V)(1D))), Arr(((V)((-8.8))), ((V)(0D)), ((V)(1D))), Arr(((V)((-8D))), ((V)(0D)), ((V)(0.9))))).Put("col", col_731).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V);
InvokeC(o_597, "push", ref _ic[77], Rl_733);
Call(on_598, V.Undef, Rl_733, InvokeC(Arr(((V)((-30D))), ((V)((-16D)))), "map", ref _ic[78], Fn((V _arrowThis741, int _argc734, V x_740, V _a737, V _a738, V _a739, V[] _rest735) => {
return Call(solid_20, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(cz_729, cy_730)).Put("a", ((V)(5.3))).Put("b", ((V)(5.3))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(x_740, ((V)(0D))), Arr(Add(x_740, ((V)(1.4))), ((V)(0D))))).Put("col", Call(shade_21, V.Undef, col_731, ((V)(0.72)))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)));
return default;
}, 3, "", true);
Call(roll_602, V.Undef, ((V)((-5.4))), Add(y0_601, ((V)(5.2))), ((V)("#d9a23a")));
Call(roll_602, V.Undef, ((V)(5.4)), Add(y0_601, ((V)(5.2))), ((V)("#8fae8a")));
Call(roll_602, V.Undef, ((V)(0D)), Add(y0_601, ((V)(14.25))), ((V)("#c4643a")));
CF_603 = Call(box_11, V.Undef, ((V)(20D)), y0_601, ((V)(0D)), ((V)(30D)), ((V)(11D)), ((V)(20D)), ((V)("#c49660")), Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V));
InvokeC(o_597, "push", ref _ic[79], CF_603);
Call(on_598, V.Undef, CF_603, Arr(Call(box_11, V.Undef, ((V)(20D)), Add(y0_601, ((V)(6D))), ((V)(10.05)), ((V)(8D)), ((V)(2.2)), ((V)(0.1)), ((V)("#2a1a10")), NewObj(2).Put("r", ((V)(1D))).Put("noOut", ((V)(1D))).V), Call(slabX_15, V.Undef, ((V)(20D)), Add(y0_601, ((V)(3D))), ((V)(10.05)), ((V)(29D)), ((V)(0.3)), ((V)(0.1)), ((V)("#9a7044")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_598, V.Undef, CF_603, Arr(Call(box_11, V.Undef, ((V)(20D)), Add(y0_601, ((V)(11.02))), ((V)(0D)), ((V)(27.6)), ((V)(0.05)), ((V)(17.6)), ((V)("#3a2616")), NewObj(2).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_598, V.Undef, CF_603, Call(rep_45, V.Undef, ((V)(10D)), Fn((V _arrowThis749, int _argc742, V i_748, V _a745, V _a746, V _a747, V[] _rest743) => {
return Call(box_11, V.Undef, ((V)((8D + (ToNum(i_748) * 2.5)))), Add(y0_601, ((V)(11.05))), ((V)(0D)), ((V)(1.4)), ((V)((SEqN(i_748, 6D) ? 7.6 : 5.8))), ((V)(16.6)), GetIdx(Arr(((V)("#e8402a")), ((V)("#2b3f7a")), ((V)("#f2c14a")), ((V)("#1d1e21")), ((V)("#e9dfcc")), ((V)("#4f9a4a"))), (ToNum(i_748) % 6D)), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V));
}, 1, "", true)));
y1_604 = Add(GetIdx(YS_578, 1D), ((V)(TH_577)));
Call(bk_71, V.Undef, o_597, on_598, R_599, ((V)((-40D))), ((V)(27.6)), y1_604, ((V)((((-D_576) / 2D) + 1D))), ((V)(22D)), ((V)(28D)), deco_69, GetIdx(PK_600, 1D));
InvokeC(o_597, "push", ref _ic[80], Call(box_11, V.Undef, ((V)(31D)), y1_604, ((V)((-2D))), ((V)(6D)), ((V)(0.8)), ((V)(12D)), IR_574, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)), Call(box_11, V.Undef, ((V)(28.4)), Add(y1_604, ((V)(0.8))), ((V)((-2D))), ((V)(0.8)), ((V)(13D)), ((V)(12D)), IR_574, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)));
y2_605 = Add(GetIdx(YS_578, 2D), ((V)(TH_577)));
POT_606 = Call(cyl_12, V.Undef, ((V)((-28D))), y2_605, ((V)(0D)), ((V)(6.5)), ((V)(9D)), ((V)("#a8a59e")), NewObj(3).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.84))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V);
InvokeC(o_597, "push", ref _ic[81], POT_606);
Call(on_598, V.Undef, POT_606, Arr(Call(cyl_12, V.Undef, ((V)((-28D))), Add(y2_605, ((V)(9D))), ((V)(0D)), ((V)(5.8)), ((V)(0.2)), ((V)("#4a3426")), NewObj(2).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).V)));
Call(sprig_55, V.Undef, o_597, ((V)((-28D))), Add(y2_605, ((V)(9.2))), ((V)(0D)), R_599, V.Null, ((V)(10D)));
InvokeC(Arr(Arr(((V)("#2b3f7a")), ((V)(22D)), ((V)(2.6))), Arr(((V)("#e9dfcc")), ((V)(20D)), ((V)(2.4))), Arr(((V)("#7f2030")), ((V)(18.6)), ((V)(2.2)))), "reduce", ref _ic[84], Fn((V _arrowThis764, int _argc750, V yy_756, V _a753, V _a754, V _a755, V[] _rest751) => {
V col_759 = default;
V w_761 = default;
V h_763 = default;
{ V _t757 = ListOf(_a753);
{ V _t758 = GetIdx(_t757, 0D);
col_759 = _t758; }
{ V _t760 = GetIdx(_t757, 1D);
w_761 = _t760; }
{ V _t762 = GetIdx(_t757, 2D);
h_763 = _t762; }
}
InvokeC(Call(book_53, V.Undef, ((V)(22D)), yy_756, ((V)(0D)), w_761, h_763, ((V)(16D)), col_759, ((V)(0D))), "forEach", ref _ic[83], Fn((V _arrowThis772, int _argc765, V s_771, V _a768, V _a769, V _a770, V[] _rest766) => {
return InvokeC(o_597, "push", ref _ic[82], s_771);
}, 1, "", true));
return Add(yy_756, h_763);
return default;
}, 2, "", true), y2_605);
CK_607 = Call(disc_17, V.Undef, ((V)(22D)), Add(y2_605, ((V)(12.4))), ((V)((-1D))), ((V)(5D)), ((V)(3.6)), ((V)("#c8402e")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(22D))).V));
InvokeC(o_597, "push", ref _ic[85], CK_607);
Call(on_598, V.Undef, CK_607, Arr(Call(disc_17, V.Undef, ((V)(22D)), Add(y2_605, ((V)(12.4))), ((V)(2.6)), ((V)(4.2)), ((V)(0.1)), ((V)("#f6f0e2")), NewObj(2).Put("n", ((V)(20D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_597, "push", ref _ic[86], Call(ball_13, V.Undef, ((V)(18.6)), Add(y2_605, ((V)(18.2))), ((V)(0.8)), ((V)(1.9)), BR_29, Call(M__40, V.Undef, NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("sy", ((V)(0.7))).V)), Call(ball_13, V.Undef, ((V)(25.4)), Add(y2_605, ((V)(18.2))), ((V)(0.8)), ((V)(1.9)), BR_29, Call(M__40, V.Undef, NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("sy", ((V)(0.7))).V)), Call(rod_33, V.Undef, Arr(((V)(19D)), Add(y2_605, ((V)(7.2))), ((V)(0.8))), Arr(((V)(17.6)), ((V)((ToNum(Add(y2_605, ((V)(7.2)))) - 2.4))), ((V)(0.8))), ((V)(0.5)), ((V)("#2a2a2e")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), Call(rod_33, V.Undef, Arr(((V)(25D)), Add(y2_605, ((V)(7.2))), ((V)(0.8))), Arr(((V)(26.4)), ((V)((ToNum(Add(y2_605, ((V)(7.2)))) - 2.4))), ((V)(0.8))), ((V)(0.5)), ((V)("#2a2a2e")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)));
y3_608 = Add(GetIdx(YS_578, 3D), ((V)(TH_577)));
Call(bk_71, V.Undef, o_597, on_598, R_599, ((V)((-40D))), ((V)(16D)), y3_608, ((V)((((-D_576) / 2D) + 1D))), ((V)(22D)), ((V)(27D)), V.Null, GetIdx(PK_600, 3D));
InvokeC(o_597, "push", ref _ic[87], Call(rod_33, V.Undef, Arr(((V)(26D)), ((V)((ToNum(GetIdx(YS_578, 4D)) - 0.1))), ((V)(0D))), Arr(((V)(26D)), ((V)(128.4)), ((V)(0D))), ((V)(0.25)), ((V)("#1d1e21")), NewObj(1).Put("n", ((V)(4D))).V), Call(cyl_12, V.Undef, ((V)(26D)), ((V)(124.6)), ((V)(0D)), ((V)(1.4)), ((V)(3.8)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(ball_13, V.Undef, ((V)(26D)), ((V)(120.2)), ((V)(0D)), ((V)(3.6)), ((V)("#ffe8b0")), NewObj(5).Put("op", ((V)(0.55))).Put("sy", ((V)(1.22))).Put("k", ((V)(6D))).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).V));
Call(deco_69, V.Undef, o_597, on_598, Fn((V _arrowThis779, int _argc773, V _a775, V _a776, V _a777, V _a778, V[] _rest774) => {
return ((V)(0.5));
}, 0, "", true), ((V)(30.5)), y3_608, ((V)(0D)), ((V)(26D)));
y4_609 = H_581;
CAM_610 = Call(box_11, V.Undef, ((V)((-20D))), y4_609, ((V)(0D)), ((V)(14D)), ((V)(8D)), ((V)(7D)), ((V)("#2c2d31")), NewObj(2).Put("r", ((V)(1D))).Put("mat", ((V)("lea"))).V);
InvokeC(o_597, "push", ref _ic[88], CAM_610);
Call(on_598, V.Undef, CAM_610, Arr(Call(disc_17, V.Undef, ((V)((-20D))), Add(y4_609, ((V)(4D))), ((V)(3.5)), ((V)(3.1)), ((V)(2.6)), ((V)("#1a1a1c")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(slabX_15, V.Undef, ((V)((-20D))), Add(y4_609, ((V)(5.6))), ((V)(3.55)), ((V)(13D)), ((V)(2.2)), ((V)(0.1)), ((V)("#c9ced3")), Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_598, V.Undef, CAM_610, Arr(Call(cyl_12, V.Undef, ((V)((-15D))), Add(y4_609, ((V)(8D))), ((V)(0D)), ((V)(1.3)), ((V)(1.2)), ((V)("#c9ced3")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(8D))).V))));
InvokeC(o_597, "push", ref _ic[89], Call(cyl_12, V.Undef, ((V)(18D)), y4_609, ((V)(0D)), ((V)(4D)), ((V)(5D)), ((V)("#e9e4da")), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))).V), Call(ball_13, V.Undef, ((V)(18D)), Add(y4_609, ((V)(9.2))), ((V)(0D)), ((V)(3D)), ((V)("#4f8a3e")), NewObj(3).Put("sy", ((V)(1.6))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).V), Call(ball_13, V.Undef, ((V)(18D)), Add(y4_609, ((V)(14.4))), ((V)(0D)), ((V)(1.3)), ((V)("#ff6f9a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
return o_597;
return default;
}, 0, "build", true)).Put("layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis786, int _argc780, V _a782, V _a783, V _a784, V _a785, V[] _rest781) => {
V o_787 = default;
V v_788 = default;
V y2_789 = default;
o_787 = Arr();
v_788 = Fn((V _arrowThis798, int _argc790, V P_796, V sd_797, V _a794, V _a795, V[] _rest791) => {
InvokeC(Call(pipe_34, V.Undef, P_796, ((V)(0.35)), ((V)("#3f7a3a")), NewObj(1).Put("n", ((V)(5D))).V), "forEach", ref _ic[91], Fn((V _arrowThis806, int _argc799, V s_805, V _a802, V _a803, V _a804, V[] _rest800) => {
return InvokeC(o_787, "push", ref _ic[90], s_805);
}, 1, "", true));
{
V i_807 = default;
i_807 = ((V)(1D));
while (true) {
V i_807_it = i_807;
if (!(Lt(i_807_it, GetC(P_796, "length", ref _ic[92])))) break;
V a_809 = default;
V b_810 = default;
a_809 = GetIdx(P_796, (ToNum(i_807_it) - 1D));
b_810 = GetK(P_796, i_807_it);
InvokeC(Arr(((V)(0.35)), ((V)(0.8))), "forEach", ref _ic[94], Fn((V _arrowThis819, int _argc811, V t_817, V j_818, V _a815, V _a816, V[] _rest812) => {
Tup q_820 = default;
double s2_821 = 0;
q_820 = new Tup(Add(GetIdx(a_809, 0D), ((V)(((ToNum(GetIdx(b_810, 0D)) - ToNum(GetIdx(a_809, 0D))) * ToNum(t_817))))), Add(GetIdx(a_809, 1D), ((V)(((ToNum(GetIdx(b_810, 1D)) - ToNum(GetIdx(a_809, 1D))) * ToNum(t_817))))), Add(GetIdx(a_809, 2D), ((V)(((ToNum(GetIdx(b_810, 2D)) - ToNum(GetIdx(a_809, 2D))) * ToNum(t_817))))));
s2_821 = (NumTruthy((ToNum(Add(Add(i_807_it, j_818), sd_797)) % 2D)) ? 1D : (-1D));
InvokeC(o_787, "push", ref _ic[93], Call(ball_13, V.Undef, Add(q_820.Get(0), ((V)((s2_821 * 1.6)))), ((V)((ToNum(q_820.Get(1)) - 0.6))), Add(q_820.Get(2), ((V)(0.9))), ((V)(1.7)), ((V)((NumTruthy((ToNum(Add(i_807_it, j_818)) % 2D)) ? "#5fae4a" : "#86c46a"))), NewObj(5).Put("sx", ((V)(1.2))).Put("sy", ((V)(1.25))).Put("sz", ((V)(0.4))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
return default;
}, 2, "", true));
i_807 = i_807_it;
PostInc(ref i_807, 1D);
}
}
return default;
}, 2, "", true);
y2_789 = Add(GetIdx(YS_578, 2D), ((V)(TH_577)));
Call(v_788, V.Undef, Arr(Arr(((V)((-31D))), Add(y2_789, ((V)(8.6))), ((V)(4D))), Arr(((V)((-32D))), Add(y2_789, ((V)(5D))), ((V)(11D))), Arr(((V)((-32.6))), Add(y2_789, ((V)(0.8))), ((V)(15.7))), Arr(((V)((-33D))), ((V)((ToNum(y2_789) - 7D))), ((V)(16.3))), Arr(((V)((-32D))), ((V)((ToNum(y2_789) - 16D))), ((V)(16.3))), Arr(((V)((-34D))), ((V)((ToNum(y2_789) - 25D))), ((V)(16.5)))), ((V)(0D)));
Call(v_788, V.Undef, Arr(Arr(((V)((-25D))), Add(y2_789, ((V)(8.6))), ((V)(4D))), Arr(((V)((-24D))), Add(y2_789, ((V)(5D))), ((V)(11D))), Arr(((V)((-23.6))), Add(y2_789, ((V)(0.8))), ((V)(15.7))), Arr(((V)((-23D))), ((V)((ToNum(y2_789) - 6D))), ((V)(16.3))), Arr(((V)((-24.6))), ((V)((ToNum(y2_789) - 15D))), ((V)(16.4)))), ((V)(1D)));
Call(v_788, V.Undef, Arr(Arr(((V)((-28D))), Add(y2_789, ((V)(8.6))), ((V)(5D))), Arr(((V)((-28.4))), Add(y2_789, ((V)(4.4))), ((V)(12D))), Arr(((V)((-28.6))), Add(y2_789, ((V)(0.8))), ((V)(15.7))), Arr(((V)((-29.4))), ((V)((ToNum(y2_789) - 10D))), ((V)(16.4))), Arr(((V)((-28D))), ((V)((ToNum(y2_789) - 22D))), ((V)(16.5))), Arr(((V)((-29.6))), ((V)((ToNum(y2_789) - 31D))), ((V)(16.6)))), ((V)(0D)));
InvokeC(InvokeC(o_787, "slice", ref _ic[95], ((V)(1D))), "forEach", ref _ic[96], Fn((V _arrowThis829, int _argc822, V s_828, V _a825, V _a826, V _a827, V[] _rest823) => {
return Set(s_828, "par", GetIdx(o_787, 0D));
}, 1, "", true));
return o_787;
return default;
}, 0, "build", true)).Put("wrap", Fn((V _arrowThis838, int _argc830, V p_836, V s_837, V _a834, V _a835, V[] _rest831) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_836), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(sway_67, V.Undef, Call(p_836, V.Undef, ((V)((-29D))), Add(Add(GetIdx(YS_578, 2D), ((V)(TH_577))), ((V)(0.8))), ((V)(15.7))), ((V)(1.6)), ((V)(7D)))).V(s_837).S("</g>").End() : "")));
}, 2, "wrap", true)).V)).Put("fx", Fn((V _arrowThis846, int _argc839, V c_845, V _a842, V _a843, V _a844, V[] _rest840) => {
V q_847 = default;
V k_848 = default;
JsStrBuf f_849 = null;
q_847 = InvokeC(c_845, "p", ref _ic[97], ((V)(26D)), ((V)(120.4)), ((V)(0D)));
k_848 = GetC(c_845, "k", ref _ic[98]);
f_849 = JsStrBuf.Local(JsStrBuf.Begin().V(Call(ell_51, V.Undef, c_845, q_847, ((V)((9D * ToNum(k_848)))), ((V)((10D * ToNum(k_848)))), ((V)("url(#q23eb)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.55;0.8;0.6;0.85;0.55")), ((V)(3.4))), ((V)(0.7)))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_847, 0D)) - (1.2 * ToNum(k_848))))))).S(" ").V(Call(f1_23, V.Undef, Add(GetIdx(q_847, 1D), ((V)((1.4 * ToNum(k_848))))))).S("l").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_848)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-2.6) * ToNum(k_848)))))).S("l").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_848)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_848)))))).S("l").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_848)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_848)))))).S("l").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_848)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_848)))))).S("\" fill=\"none\" stroke=\"#ffb53a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_848)))))).S("\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.8;1;0.7;1;0.8")), ((V)(1.3)))).S("</path>").End());
if (GtN(Call(face_59, V.Undef, c_845, ((V)(0D)), ((V)(1D))), 0.1)) {
V M_850 = default;
M_850 = Call(frame_36, V.Undef, GetC(c_845, "p", ref _ic[99]), Arr(((V)(22D)), Add(Add(GetIdx(YS_578, 2D), ((V)(TH_577))), ((V)(12.4))), ((V)(2.75))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_849.S("<g transform=\"").V(M_850).S("\"><path d=\"M0 0V-2.6M0 0L1.8 0.6\" stroke=\"#2a2a2e\" stroke-width=\"0.45\" stroke-linecap=\"round\"/><path d=\"M0 0V-3.4\" stroke=\"#c8402e\" stroke-width=\"0.2\">").S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"60s\" repeatCount=\"indefinite\"/></path><circle r=\"0.45\" fill=\"#2a2a2e\"/></g>");
}
return NewObj(2).Put("defs", Call(RG_50, V.Undef, ((V)("q23eb")), ((V)("#fff2c4")), ((V)("#ffc46a")), ((V)(0.75)))).Put("front", ((V)(f_849.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "arch23", Fn((V _arrowThis858, int _argc851, V S_857, V _a854, V _a855, V _a856, V[] _rest852) => {
V PNT_859 = default;
V BKP_860 = default;
V OAK_861 = default;
double W_862 = 0;
double H_863 = 0;
double D_864 = 0;
double ZF_865 = 0;
double FT_866 = 0;
V BAYS_867 = default;
PNT_859 = ((V)("#eee7d8"));
BKP_860 = ((V)("#ddd3bf"));
OAK_861 = ((V)("#c8925a"));
W_862 = 176D;
H_863 = 148D;
D_864 = 34D;
ZF_865 = (D_864 / 2D);
FT_866 = 2.4;
BAYS_867 = Arr(Arr(((V)((-58D))), ((V)(24D)), ((V)(108D))), Arr(((V)(0D)), ((V)(29D)), ((V)(106D))), Arr(((V)(58D)), ((V)(24D)), ((V)(108D))));
return NewObj(8).Put("w", ((V)((W_862 + 6D)))).Put("d", ((V)((D_864 + 6D)))).Put("topH", ((V)(H_863))).Put("topW", ((V)(110D))).Put("glow", Fn((V _arrowThis874, int _argc868, V _a870, V _a871, V _a872, V _a873, V[] _rest869) => {
return NewObj(2).Put("y", ((V)(100D))).Put("r", ((V)(56D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis881, int _argc875, V _a877, V _a878, V _a879, V _a880, V[] _rest876) => {
V o_882 = default;
V on_883 = default;
V R_884 = default;
double zb_885 = 0;
V HD_886 = default;
V BN_887 = default;
Tup DL_888 = default;
V FS_889 = default;
o_882 = Arr();
on_883 = Call(glue_48, V.Undef, o_882);
R_884 = Call(R0_47, V.Undef, ((V)("arch23")));
zb_885 = (((-D_864) / 2D) + 2.2);
InvokeC(o_882, "push", ref _ic[100], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_862)), ((V)(8D)), ((V)(D_864)), PNT_859, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[102], Fn((V _arrowThis897, int _argc890, V sg_896, V _a893, V _a894, V _a895, V[] _rest891) => {
return InvokeC(o_882, "push", ref _ic[101], Call(box_11, V.Undef, ((V)((ToNum(sg_896) * ((W_862 / 2D) - 3D)))), ((V)(8D)), ((V)(0D)), ((V)(6D)), ((V)((H_863 - 12D))), ((V)(D_864)), PNT_859, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_11, V.Undef, ((V)((ToNum(sg_896) * 31.5))), ((V)(8D)), ((V)(1D)), ((V)(5D)), ((V)((H_863 - 12D))), ((V)((D_864 - 2D))), PNT_859, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
InvokeC(o_882, "push", ref _ic[103], Call(box_11, V.Undef, ((V)(0D)), ((V)((H_863 - 4D))), ((V)(0.5)), ((V)((W_862 + 4D))), ((V)(4D)), ((V)((D_864 + 1D))), PNT_859, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_11, V.Undef, ((V)(0D)), ((V)(H_863)), ((V)(0D)), ((V)((W_862 + 8D))), ((V)(2.4)), ((V)((D_864 + 4D))), Call(mix_22, V.Undef, PNT_859, ((V)("#ffffff")), ((V)(0.35))), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
HD_886 = Call(box_11, V.Undef, ((V)(0D)), ((V)(140D)), ((V)((ZF_865 - (FT_866 / 2D)))), ((V)((W_862 - 12D))), ((V)(4D)), ((V)(FT_866)), PNT_859, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V));
InvokeC(o_882, "push", ref _ic[104], HD_886);
InvokeC(BAYS_867, "forEach", ref _ic[105], Fn((V _arrowThis911, int _argc898, V _a900, V _a901, V _a902, V _a903, V[] _rest899) => {
V ay_912 = default;
double NS_913 = 0;
V cx_906 = default;
V hw_908 = default;
V spr_910 = default;
{ V _t904 = ListOf(_a900);
{ V _t905 = GetIdx(_t904, 0D);
cx_906 = _t905; }
{ V _t907 = GetIdx(_t904, 1D);
hw_908 = _t907; }
{ V _t909 = GetIdx(_t904, 2D);
spr_910 = _t909; }
}
ay_912 = Fn((V _arrowThis921, int _argc914, V x_920, V _a917, V _a918, V _a919, V[] _rest915) => {
return Add(spr_910, ((V)(System.Math.Sqrt(Max(0D, ((ToNum(hw_908) * ToNum(hw_908)) - ((ToNum(x_920) - ToNum(cx_906)) * (ToNum(x_920) - ToNum(cx_906)))))))));
}, 1, "", true);
NS_913 = 10D;
Call(on_883, V.Undef, HD_886, Call(rep_45, V.Undef, ((V)(NS_913)), Fn((V _arrowThis929, int _argc922, V s_928, V _a925, V _a926, V _a927, V[] _rest923) => {
double xa_930 = 0;
double xb_931 = 0;
xa_930 = ((ToNum(cx_906) - ToNum(hw_908)) + (((2D * ToNum(hw_908)) * ToNum(s_928)) / NS_913));
xb_931 = ((ToNum(cx_906) - ToNum(hw_908)) + (((2D * ToNum(hw_908)) * ToNum(Add(s_928, ((V)(1D))))) / NS_913));
return Call(prismZ_24, V.Undef, ((V)((ZF_865 - FT_866))), ((V)(ZF_865)), Arr(Arr(((V)(xa_930)), Call(ay_912, V.Undef, ((V)(xa_930)))), Arr(((V)(xb_931)), Call(ay_912, V.Undef, ((V)(xb_931)))), Arr(((V)(xb_931)), ((V)(140D))), Arr(((V)(xa_930)), ((V)(140D)))), PNT_859, Call(PL_42, V.Undef, NewObj(1).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true)));
Call(on_883, V.Undef, HD_886, Call(pipe_34, V.Undef, Call(rep_45, V.Undef, ((V)(13D)), FnTup((V _arrowThis939, int _argc932, V i_938, V _a935, V _a936, V _a937, V[] _rest933) => {
double t_940 = 0;
t_940 = (PI_26 - ((ToNum(i_938) * PI_26) / 12D));
return new Tup(Add(cx_906, ((V)((FdLibm.Cos(t_940) * (ToNum(hw_908) - 0.3))))), Add(spr_910, ((V)((FdLibm.Sin(t_940) * (ToNum(hw_908) - 0.3))))), ((V)((ZF_865 + 0.3))));
return default;
}, 1, "", true)), ((V)(0.55)), Call(mix_22, V.Undef, PNT_859, ((V)("#ffffff")), ((V)(0.5))), NewObj(2).Put("n", ((V)(5D))).Put("noOut", ((V)(1D))).V));
Call(on_883, V.Undef, HD_886, Arr(Call(box_11, V.Undef, cx_906, ((V)((ToNum(Add(spr_910, hw_908)) - 1.2))), ((V)((ZF_865 + 0.3))), ((V)(5D)), ((V)(7D)), ((V)(0.7)), Call(mix_22, V.Undef, PNT_859, ((V)("#ffffff")), ((V)(0.4))), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V))));
return default;
}, 1, "", true));
InvokeC(Arr(GetIdx(BAYS_867, 0D), GetIdx(BAYS_867, 2D)), "forEach", ref _ic[109], Fn((V _arrowThis950, int _argc941, V _a943, V _a944, V _a945, V _a946, V[] _rest942) => {
V SBs_951 = default;
V cx_949 = default;
{ V _t947 = ListOf(_a943);
{ V _t948 = GetIdx(_t947, 0D);
cx_949 = _t948; }
}
SBs_951 = InvokeC(Arr(((V)(36D)), ((V)(64D)), ((V)(92D))), "map", ref _ic[107], Fn((V _arrowThis959, int _argc952, V y_958, V _a955, V _a956, V _a957, V[] _rest953) => {
V SB_960 = default;
SB_960 = Call(box_11, V.Undef, cx_949, y_958, ((V)(0D)), ((V)(48D)), ((V)(2.2)), ((V)(30D)), OAK_861, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
InvokeC(o_882, "push", ref _ic[106], SB_960);
Call(on_883, V.Undef, SB_960, Arr(Call(slabX_15, V.Undef, cx_949, ((V)((ToNum(y_958) - 0.05))), ((V)(14.6)), ((V)(44D)), ((V)(0.45)), ((V)(0.6)), ((V)("#fff1c8")), Call(em_44, V.Undef, NewObj(1).Put("r", ((V)(0D))).V)), Call(slabX_15, V.Undef, cx_949, Add(y_958, ((V)(1.1))), ((V)(15.05)), ((V)(47D)), ((V)(0.25)), ((V)(0.1)), Call(shade_21, V.Undef, OAK_861, ((V)(0.78))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
return SB_960;
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(8D)), ((V)(26D))), Arr(((V)(38.2)), ((V)(24D))), Arr(((V)(66.2)), ((V)(24D))), Arr(((V)(94.2)), ((V)(22D)))), "forEach", ref _ic[108], Fn((V _arrowThis973, int _argc961, V _a963, V j_967, V _a965, V _a966, V[] _rest962) => {
V y_970 = default;
V hm_972 = default;
{ V _t968 = ListOf(_a963);
{ V _t969 = GetIdx(_t968, 0D);
y_970 = _t969; }
{ V _t971 = GetIdx(_t968, 1D);
hm_972 = _t971; }
}
return Call(bk_71, V.Undef, o_882, on_883, R_884, ((V)((ToNum(cx_949) - 24D))), Add(cx_949, ((V)(24D))), y_970, ((V)(zb_885)), ((V)(24D)), hm_972, (SEqN(j_967, 3D) ? deco_69 : (LtN(Call(R_884, V.Undef), 0.6) ? deco_69 : V.Null)), (Truthy(j_967) ? GetIdx(SBs_951, (ToNum(j_967) - 1D)) : V.Null));
}, 2, "", true));
return default;
}, 1, "", true));
BN_887 = Call(box_11, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(58D)), ((V)(26D)), ((V)(30D)), PNT_859, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V));
InvokeC(o_882, "push", ref _ic[110], BN_887);
DL_888 = CallT(on_883, V.Undef, BN_887, Arr(Call(box_11, V.Undef, ((V)((-14D))), ((V)(12D)), ((V)(15.35)), ((V)(26D)), ((V)(18D)), ((V)(0.6)), Call(mix_22, V.Undef, PNT_859, ((V)("#ffffff")), ((V)(0.25))), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_11, V.Undef, ((V)(14D)), ((V)(12D)), ((V)(15.35)), ((V)(26D)), ((V)(18D)), ((V)(0.6)), Call(mix_22, V.Undef, PNT_859, ((V)("#ffffff")), ((V)(0.25))), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_883, V.Undef, DL_888.Get(0), Arr(Call(ball_13, V.Undef, ((V)((-14D))), ((V)(21D)), ((V)(16.3)), ((V)(1D)), BR_29, Call(M__40, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_882, "push", ref _ic[111], Call(cush_18, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0.5)), ((V)(56D)), ((V)(6D)), ((V)(28D)), ((V)("#6b8fb8")), Call(F__41, V.Undef, NewObj(0).V)), Call(pillowZ_19, V.Undef, ((V)((-13D))), ((V)(40D)), ((V)((-10D))), ((V)(20D)), ((V)(18D)), ((V)(8D)), ((V)("#c99a2e")), Call(F__41, V.Undef, NewObj(0).V)), Call(pillowZ_19, V.Undef, ((V)(12D)), ((V)(40D)), ((V)((-10D))), ((V)(18D)), ((V)(16D)), ((V)(8D)), ((V)("#efe4cc")), Call(F__41, V.Undef, NewObj(0).V)));
InvokeC(o_882, "push", ref _ic[112], Call(box_11, V.Undef, ((V)(16D)), ((V)(40D)), ((V)(4.6)), ((V)(18D)), ((V)(0.8)), ((V)(21D)), ((V)("#c96a4a")), Call(F__41, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_11, V.Undef, ((V)(16D)), ((V)(21.4)), ((V)(16.3)), ((V)(18D)), ((V)(19.4)), ((V)(0.8)), ((V)("#c96a4a")), Call(F__41, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
InvokeC(o_882, "push", ref _ic[113], Call(box_11, V.Undef, ((V)((-4D))), ((V)(40D)), ((V)(6D)), ((V)(17D)), ((V)(0.4)), ((V)(11.6)), ((V)("#7f2030")), Call(F__41, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)((-8.1))), ((V)(40.4)), ((V)(6D)), ((V)(8D)), ((V)(1.2)), ((V)(11D)), ((V)("#fbf6ea")), NewObj(2).Put("r", ((V)(0.2))).Put("mat", ((V)("fab"))).V), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)((-0.08))), Arr(((V)((-4D))), ((V)(40.4)), ((V)(6D)))), Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)(0.1)), ((V)(40.4)), ((V)(6D)), ((V)(8D)), ((V)(1.2)), ((V)(11D)), ((V)("#fbf6ea")), NewObj(2).Put("r", ((V)(0.2))).Put("mat", ((V)("fab"))).V), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.08)), Arr(((V)((-4D))), ((V)(40.4)), ((V)(6D)))));
InvokeC(o_882, "push", ref _ic[114], Call(rod_33, V.Undef, Arr(((V)(0D)), ((V)(96D)), ((V)((-14.4)))), Arr(((V)(0D)), ((V)(98.6)), ((V)((-9D)))), ((V)(0.5)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(98.6)), ((V)((-9D))), ((V)(3.8)), ((V)(6.4)), ((V)("#fff2c8")), Call(em_44, V.Undef, NewObj(4).Put("n", ((V)(16D))).Put("noOut", ((V)(0D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.45))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(6.4)), ((V)(0D)), ((V)(1D))))).V)));
FS_889 = Call(box_11, V.Undef, ((V)(0D)), ((V)(112D)), ((V)((-9.5))), ((V)(40D)), ((V)(2D)), ((V)(11D)), OAK_861, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
InvokeC(o_882, "push", ref _ic[115], FS_889);
InvokeC(o_882, "push", ref _ic[116], Call(cyl_12, V.Undef, ((V)((-13D))), ((V)(114D)), ((V)((-9.5))), ((V)(3.6)), ((V)(5D)), ((V)("#e9e4da")), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))).V));
Call(sprig_55, V.Undef, o_882, ((V)((-13D))), ((V)(119D)), ((V)((-9.5))), R_884, V.Null, ((V)(7D)));
Call(on_883, V.Undef, FS_889, InvokeC(Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis981, int _argc974, V i_980, V _a977, V _a978, V _a979, V[] _rest975) => {
return Call(ball_13, V.Undef, ((V)((((-14.5) + ((ToNum(i_980) % 2D) * 1.8)) - (ToNum(i_980) * 0.3)))), ((V)((111D - (ToNum(i_980) * 2.2)))), ((V)((-2.9))), ((V)(1.5)), ((V)((NumTruthy((ToNum(i_980) % 2D)) ? "#5fae4a" : "#86c46a"))), NewObj(4).Put("sx", ((V)(1.2))).Put("sz", ((V)(0.4))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true)), "concat", ref _ic[117], Arr(Call(rod_33, V.Undef, Arr(((V)((-13.6))), ((V)(112D)), ((V)((-3.6)))), Arr(((V)((-16.4))), ((V)(97.6)), ((V)((-3.2)))), ((V)(0.25)), ((V)("#3f7a3a")), NewObj(1).Put("n", ((V)(4D))).V))));
Call(bk_71, V.Undef, o_882, on_883, R_884, ((V)((-6D))), ((V)(18D)), ((V)(114D)), ((V)((-14.8))), ((V)(9D)), ((V)(14D)), V.Null);
return o_882;
return default;
}, 0, "build", true)).Put("layers", Call(backL_66, V.Undef, Fn((V _arrowThis988, int _argc982, V _a984, V _a985, V _a986, V _a987, V[] _rest983) => {
V o_989 = default;
V on_990 = default;
V BK_991 = default;
o_989 = Arr();
on_990 = Call(glue_48, V.Undef, o_989);
BK_991 = Call(slab_14, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((((-D_864) / 2D) + 1D))), ((V)((W_862 - 12D))), ((V)((H_863 - 12D))), ((V)(2D)), BKP_860, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0D))).V));
InvokeC(o_989, "push", ref _ic[118], BK_991);
Call(on_990, V.Undef, BK_991, Call(rep_45, V.Undef, ((V)(13D)), Fn((V _arrowThis999, int _argc992, V i_998, V _a995, V _a996, V _a997, V[] _rest993) => {
return Call(box_11, V.Undef, ((V)(((-26D) + (ToNum(i_998) * 4.33)))), ((V)(40D)), ((V)((-14.95))), ((V)(0.4)), ((V)(94D)), ((V)(0.1)), Call(shade_21, V.Undef, BKP_860, ((V)(0.86))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_990, V.Undef, BK_991, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(92D)), ((V)((-14.7))), ((V)(4.4)), ((V)(8D)), ((V)(0.6)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(disc_17, V.Undef, ((V)(0D)), ((V)(99D)), ((V)((-14.98))), ((V)(13D)), ((V)(0.05)), ((V)("#fff2c8")), Call(em_44, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("op", ((V)(0.3))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_989;
return default;
}, 0, "", true), Arr(((V)((-14.9))), Arr(Arr(((V)((-82D))), ((V)((-34D))), ((V)(8D)), ((V)(36D))), Arr(((V)((-82D))), ((V)((-34D))), ((V)(38.2)), ((V)(64D))), Arr(((V)((-82D))), ((V)((-34D))), ((V)(66.2)), ((V)(92D))), Arr(((V)((-82D))), ((V)((-34D))), ((V)(94.2)), ((V)(132D))), Arr(((V)(34D)), ((V)(82D)), ((V)(8D)), ((V)(36D))), Arr(((V)(34D)), ((V)(82D)), ((V)(38.2)), ((V)(64D))), Arr(((V)(34D)), ((V)(82D)), ((V)(66.2)), ((V)(92D))), Arr(((V)(34D)), ((V)(82D)), ((V)(94.2)), ((V)(132D))), Arr(((V)((-29D))), ((V)(29D)), ((V)(40D)), ((V)(135D))))))).Put("fx", Fn((V _arrowThis1007, int _argc1000, V c_1006, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
V q_1008 = default;
V k_1009 = default;
V M_1010 = default;
V f_1011 = default;
if (LtN(Call(face_59, V.Undef, c_1006, ((V)(0D)), ((V)(1D))), 0.05)) {
return NewObj(0).V;
}
q_1008 = InvokeC(c_1006, "p", ref _ic[119], ((V)(0D)), ((V)(104.4)), ((V)((-9D))));
k_1009 = GetC(c_1006, "k", ref _ic[120]);
M_1010 = Call(TOP_52, V.Undef, c_1006, ((V)(41.7)), ((V)((-4D))), ((V)(6D)));
f_1011 = Call(ell_51, V.Undef, c_1006, q_1008, ((V)((6D * ToNum(k_1009)))), ((V)((3.4 * ToNum(k_1009)))), ((V)("url(#q23sc)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.5;0.85;0.6;0.9;0.5")), ((V)(5D))), ((V)(0.7)));
f_1011 = ((V)(JsStrBuf.Begin().V(f_1011).S("<g transform=\"").V(M_1010).S("\"><path d=\"M0 -5.4H7.6V5.4H0Z\" fill=\"#fffaf0\" stroke=\"#d9cfb8\" stroke-width=\"0.2\" opacity=\"0\"><animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;1 1;-1 1;-1 1\" keyTimes=\"0;0.7;0.86;1\" dur=\"9s\" repeatCount=\"indefinite\"/>").S("<animate attributeName=\"opacity\" values=\"0;1;1;0\" keyTimes=\"0;0.68;0.86;1\" dur=\"9s\" repeatCount=\"indefinite\"/></path></g>").End()));
return NewObj(2).Put("defs", Call(RG_50, V.Undef, ((V)("q23sc")), ((V)("#fff6d0")), ((V)("#ffd88a")), ((V)(0.9)))).Put("front", f_1011).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "lib23", Fn((V _arrowThis1019, int _argc1012, V S_1018, V _a1015, V _a1016, V _a1017, V[] _rest1013) => {
V WAL_1020 = default;
V WD_1021 = default;
V WL_1022 = default;
double W_1023 = 0;
double H_1024 = 0;
double D_1025 = 0;
double ZF_1026 = 0;
V BX_1027 = default;
WAL_1020 = ((V)("#5b3820"));
WD_1021 = ((V)("#4a2c18"));
WL_1022 = Call(shade_21, V.Undef, WAL_1020, ((V)(1.12)));
W_1023 = 170D;
H_1024 = 150D;
D_1025 = 38D;
ZF_1026 = (D_1025 / 2D);
BX_1027 = Arr(Arr(((V)((-53.75))), ((V)(50.5))), Arr(((V)(0D)), ((V)(51D))), Arr(((V)(53.75)), ((V)(50.5))));
return NewObj(8).Put("w", ((V)((W_1023 + 6D)))).Put("d", ((V)((D_1025 + 30D)))).Put("topH", ((V)(156.4))).Put("topW", ((V)(110D))).Put("glow", Fn((V _arrowThis1034, int _argc1028, V _a1030, V _a1031, V _a1032, V _a1033, V[] _rest1029) => {
return NewObj(3).Put("y", ((V)(120D))).Put("r", ((V)(80D))).Put("c", ((V)("url(#gWarm)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1041, int _argc1035, V _a1037, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
V o_1042 = default;
V on_1043 = default;
V R_1044 = default;
V LC_1045 = default;
V HD_1046 = default;
o_1042 = Arr();
on_1043 = Call(glue_48, V.Undef, o_1042);
R_1044 = Call(R0_47, V.Undef, ((V)("lib23")));
InvokeC(o_1042, "push", ref _ic[121], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1023)), ((V)(6D)), ((V)(D_1025)), WD_1021, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[123], Fn((V _arrowThis1054, int _argc1047, V sg_1053, V _a1050, V _a1051, V _a1052, V[] _rest1048) => {
return InvokeC(o_1042, "push", ref _ic[122], Call(box_11, V.Undef, ((V)((ToNum(sg_1053) * ((W_1023 / 2D) - 3D)))), ((V)(6D)), ((V)(0D)), ((V)(6D)), ((V)((H_1024 - 6D))), ((V)(D_1025)), WAL_1020, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
}, 1, "", true));
LC_1045 = Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)((W_1023 - 12D))), ((V)(34D)), ((V)(D_1025)), WAL_1020, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
InvokeC(o_1042, "push", ref _ic[124], LC_1045);
InvokeC(Arr(((V)((-65D))), ((V)((-39D))), ((V)((-13D))), ((V)(13D)), ((V)(39D)), ((V)(65D))), "forEach", ref _ic[125], Fn((V _arrowThis1063, int _argc1055, V x_1061, V i_1062, V _a1059, V _a1060, V[] _rest1056) => {
V DR_1064 = default;
DR_1064 = CallT(on_1043, V.Undef, LC_1045, Arr(Call(box_11, V.Undef, x_1061, ((V)(9D)), ((V)((ZF_1026 + 0.45))), ((V)(24D)), ((V)(28D)), ((V)(0.8)), WAL_1020, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1043, V.Undef, DR_1064, Arr(Call(box_11, V.Undef, x_1061, ((V)(12D)), ((V)((ZF_1026 + 1.15))), ((V)(18D)), ((V)(22D)), ((V)(0.6)), WL_1022, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(ball_13, V.Undef, Add(x_1061, ((V)((NumTruthy((ToNum(i_1062) % 2D)) ? (-9.6) : 9.6)))), ((V)(24D)), ((V)((ZF_1026 + 1.5))), ((V)(1D)), BR_29, Call(M__40, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 2, "", true));
InvokeC(o_1042, "push", ref _ic[126], Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(1D)), ((V)((W_1023 - 12D))), ((V)(3D)), ((V)((D_1025 + 2D))), WL_1022, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[128], Fn((V _arrowThis1072, int _argc1065, V sg_1071, V _a1068, V _a1069, V _a1070, V[] _rest1066) => {
return InvokeC(o_1042, "push", ref _ic[127], Call(box_11, V.Undef, ((V)((ToNum(sg_1071) * 27D))), ((V)(43D)), ((V)(1D)), ((V)(3D)), ((V)(99D)), ((V)(36D)), WAL_1020, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
InvokeC(BX_1027, "forEach", ref _ic[132], Fn((V _arrowThis1084, int _argc1073, V _a1075, V _a1076, V _a1077, V _a1078, V[] _rest1074) => {
V SBs_1085 = default;
V cx_1081 = default;
V bw_1083 = default;
{ V _t1079 = ListOf(_a1075);
{ V _t1080 = GetIdx(_t1079, 0D);
cx_1081 = _t1080; }
{ V _t1082 = GetIdx(_t1079, 1D);
bw_1083 = _t1082; }
}
SBs_1085 = InvokeC(Arr(((V)(76D)), ((V)(108D))), "map", ref _ic[130], Fn((V _arrowThis1093, int _argc1086, V y_1092, V _a1089, V _a1090, V _a1091, V[] _rest1087) => {
V SB_1094 = default;
SB_1094 = Call(box_11, V.Undef, cx_1081, y_1092, ((V)(0D)), bw_1083, ((V)(2.4)), ((V)(34D)), WAL_1020, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
InvokeC(o_1042, "push", ref _ic[129], SB_1094);
Call(on_1043, V.Undef, SB_1094, Arr(Call(slabX_15, V.Undef, cx_1081, Add(y_1092, ((V)(0.5))), ((V)(17.05)), ((V)((ToNum(bw_1083) - 1D))), ((V)(1.4)), ((V)(0.1)), WL_1022, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(slabX_15, V.Undef, cx_1081, Add(y_1092, ((V)(0.35))), ((V)(17.08)), ((V)((ToNum(bw_1083) - 1D))), ((V)(0.2)), ((V)(0.05)), ((V)("#2a170c")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(slabX_15, V.Undef, cx_1081, Add(y_1092, ((V)(2.05))), ((V)(17.08)), ((V)((ToNum(bw_1083) - 1D))), ((V)(0.2)), ((V)(0.05)), ((V)("#2a170c")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return SB_1094;
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(43D)), ((V)(30D))), Arr(((V)(78.4)), ((V)(27D))), Arr(((V)(110.4)), ((V)(28D)))), "forEach", ref _ic[131], Fn((V _arrowThis1107, int _argc1095, V _a1097, V j_1101, V _a1099, V _a1100, V[] _rest1096) => {
V y_1104 = default;
V hm_1106 = default;
{ V _t1102 = ListOf(_a1097);
{ V _t1103 = GetIdx(_t1102, 0D);
y_1104 = _t1103; }
{ V _t1105 = GetIdx(_t1102, 1D);
hm_1106 = _t1105; }
}
return Call(bk_71, V.Undef, o_1042, on_1043, R_1044, ((V)((ToNum(cx_1081) - (ToNum(bw_1083) / 2D)))), Add(cx_1081, ((V)((ToNum(bw_1083) / 2D)))), y_1104, ((V)((-16.8))), ((V)(28D)), hm_1106, deco_69, (Truthy(j_1101) ? GetIdx(SBs_1085, (ToNum(j_1101) - 1D)) : V.Null));
}, 2, "", true));
return default;
}, 1, "", true));
HD_1046 = Call(box_11, V.Undef, ((V)(0D)), ((V)(142D)), ((V)(1D)), ((V)((W_1023 - 12D))), ((V)(8D)), ((V)(36D)), WAL_1020, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
InvokeC(o_1042, "push", ref _ic[133], HD_1046);
InvokeC(o_1042, "push", ref _ic[134], Call(box_11, V.Undef, ((V)(0D)), ((V)(H_1024)), ((V)(0D)), ((V)((W_1023 + 4D))), ((V)(3D)), ((V)((D_1025 + 4D))), WAL_1020, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_11, V.Undef, ((V)(0D)), ((V)((H_1024 + 3D))), ((V)((-1D))), ((V)((W_1023 + 10D))), ((V)(3.4)), ((V)((D_1025 + 8D))), WL_1022, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
Call(on_1043, V.Undef, HD_1046, InvokeC(Arr(Call(rod_33, V.Undef, Arr(((V)((-77D))), ((V)(145D)), ((V)(23D))), Arr(((V)(77D)), ((V)(145D)), ((V)(23D))), ((V)(1.2)), BR_29, Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V))), "concat", ref _ic[136], InvokeC(Arr(((V)((-72D))), ((V)((-26D))), ((V)(26D)), ((V)(72D))), "map", ref _ic[135], Fn((V _arrowThis1115, int _argc1108, V x_1114, V _a1111, V _a1112, V _a1113, V[] _rest1109) => {
return Call(rod_33, V.Undef, Arr(x_1114, ((V)(145D)), ((V)(19D))), Arr(x_1114, ((V)(145D)), ((V)(21.8))), ((V)(0.6)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(6D))).V));
}, 1, "", true))));
InvokeC(BX_1027, "forEach", ref _ic[138], Fn((V _arrowThis1125, int _argc1116, V _a1118, V _a1119, V _a1120, V _a1121, V[] _rest1117) => {
V L_1126 = default;
V B_1127 = default;
V cx_1124 = default;
{ V _t1122 = ListOf(_a1118);
{ V _t1123 = GetIdx(_t1122, 0D);
cx_1124 = _t1123; }
}
L_1126 = Arr(Call(rod_33, V.Undef, Arr(((V)((ToNum(cx_1124) - 8D))), ((V)(144D)), ((V)(19D))), Arr(((V)((ToNum(cx_1124) - 8D))), ((V)(141.6)), ((V)(21.6))), ((V)(0.4)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), Call(rod_33, V.Undef, Arr(Add(cx_1124, ((V)(8D))), ((V)(144D)), ((V)(19D))), Arr(Add(cx_1124, ((V)(8D))), ((V)(141.6)), ((V)(21.6))), ((V)(0.4)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)));
B_1127 = Call(slabX_15, V.Undef, cx_1124, ((V)(139.6)), ((V)(22.6)), ((V)(24D)), ((V)(2D)), ((V)(3D)), BR_29, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V));
Call(on_1043, V.Undef, HD_1046, InvokeC(L_1126, "concat", ref _ic[137], Arr(B_1127)));
Call(on_1043, V.Undef, B_1127, Arr(Call(slabX_15, V.Undef, cx_1124, ((V)(139.7)), ((V)(24.15)), ((V)(22D)), ((V)(0.6)), ((V)(0.1)), ((V)("#fff4d0")), Call(em_44, V.Undef, NewObj(1).Put("r", ((V)(0D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
return o_1042;
return default;
}, 0, "build", true)).Put("layers", InvokeC(Call(backL_66, V.Undef, FnTup((V _arrowThis1180, int _argc1174, V _a1176, V _a1177, V _a1178, V _a1179, V[] _rest1175) => {
return new Tup(Call(slab_14, V.Undef, ((V)(0D)), ((V)(43D)), ((V)((((-D_1025) / 2D) + 1D))), ((V)((W_1023 - 12D))), ((V)(99D)), ((V)(2D)), WD_1021, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0D))).V)));
}, 0, "", true), Arr(((V)((-16.95))), InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(BX_1027, "map", ref _ic[142], FnTup((V _arrowThis1192, int _argc1181, V _a1183, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
V cx_1189 = default;
V bw_1191 = default;
{ V _t1187 = ListOf(_a1183);
{ V _t1188 = GetIdx(_t1187, 0D);
cx_1189 = _t1188; }
{ V _t1190 = GetIdx(_t1187, 1D);
bw_1191 = _t1190; }
}
return new Tup(Arr(((V)((ToNum(cx_1189) - (ToNum(bw_1191) / 2D)))), Add(cx_1189, ((V)((ToNum(bw_1191) / 2D)))), ((V)(43D)), ((V)(76D))), Arr(((V)((ToNum(cx_1189) - (ToNum(bw_1191) / 2D)))), Add(cx_1189, ((V)((ToNum(bw_1191) / 2D)))), ((V)(78.4)), ((V)(108D))), Arr(((V)((ToNum(cx_1189) - (ToNum(bw_1191) / 2D)))), Add(cx_1189, ((V)((ToNum(bw_1191) / 2D)))), ((V)(110.4)), ((V)(142D))));
}, 1, "", true))).V))), "concat", ref _ic[143], Arr(NewObj(2).Put("build", Fn((V _arrowThis1134, int _argc1128, V _a1130, V _a1131, V _a1132, V _a1133, V[] _rest1129) => {
V o_1135 = default;
V lz_1136 = default;
V WR_1137 = default;
o_1135 = Arr();
lz_1136 = Fn((V _arrowThis1145, int _argc1138, V y_1144, V _a1141, V _a1142, V _a1143, V[] _rest1139) => {
return ((V)((34D - ((ToNum(y_1144) / 145D) * 11D))));
}, 1, "", true);
WR_1137 = ((V)("#7a4a2a"));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[140], Fn((V _arrowThis1153, int _argc1146, V sg_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
double x_1154 = 0;
x_1154 = (ToNum(sg_1152) * 9D);
InvokeC(o_1135, "push", ref _ic[139], Call(rod_33, V.Undef, Arr(((V)(x_1154)), ((V)(2D)), ((V)(H1155(2D)))), Arr(((V)(x_1154)), ((V)(143.4)), ((V)(H1155(143.4)))), ((V)(1.1)), WR_1137, Call(W__39, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(ball_13, V.Undef, ((V)(x_1154)), ((V)(1.8)), ((V)(H1155(0D))), ((V)(1.8)), ((V)("#2c2d31")), Call(M__40, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)), Call(box_11, V.Undef, ((V)(x_1154)), ((V)(142.4)), ((V)(23.2)), ((V)(2D)), ((V)(3.6)), ((V)(2.6)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
return default;
}, 1, "", true));
Call(rep_45, V.Undef, ((V)(9D)), Fn((V _arrowThis1163, int _argc1156, V i_1162, V _a1159, V _a1160, V _a1161, V[] _rest1157) => {
double y_1164 = 0;
y_1164 = (14D + (ToNum(i_1162) * 14.5));
InvokeC(o_1135, "push", ref _ic[141], Call(rod_33, V.Undef, Arr(((V)((-7.9))), ((V)(y_1164)), ((V)(H1155(y_1164)))), Arr(((V)(7.9)), ((V)(y_1164)), ((V)(H1155(y_1164)))), ((V)(0.9)), ((V)("#8a5a34")), Call(W__39, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
return default;
}, 1, "", true));
return o_1135;
return default;
}, 0, "build", true)).Put("wrap", Fn((V _arrowThis1173, int _argc1165, V p_1171, V s_1172, V _a1169, V _a1170, V[] _rest1166) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_1171), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(slide_63, V.Undef, p_1171, Arr(((V)(0D)), ((V)((-48D))), ((V)((-48D))), ((V)(46D)), ((V)(46D)), ((V)(0D))), V.Null, ((V)(34D)), ((V)("0;0.16;0.36;0.6;0.82;1")))).V(s_1172).S("</g>").End() : "")));
}, 2, "wrap", true)).V))).Put("fx", Fn((V _arrowThis1200, int _argc1193, V c_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
JsStrBuf f_1201 = null;
if (LtN(Call(face_59, V.Undef, c_1199, ((V)(0D)), ((V)(1D))), 0.2)) {
return NewObj(0).V;
}
f_1201 = new JsStrBuf("");
InvokeC(BX_1027, "forEach", ref _ic[144], Fn((V _arrowThis1212, int _argc1202, V _a1204, V i_1208, V _a1206, V _a1207, V[] _rest1203) => {
V cx_1211 = default;
{ V _t1209 = ListOf(_a1204);
{ V _t1210 = GetIdx(_t1209, 0D);
cx_1211 = _t1210; }
}
return ((V)(f_1201.S("<path d=\"").V(Call(qd_61, V.Undef, c_1199, Arr(Arr(((V)((ToNum(cx_1211) - 11D))), ((V)(139.4)), ((V)(21D))), Arr(Add(cx_1211, ((V)(11D))), ((V)(139.4)), ((V)(21D))), Arr(Add(cx_1211, ((V)(22D))), ((V)(100D)), ((V)(16D))), Arr(((V)((ToNum(cx_1211) - 22D))), ((V)(100D)), ((V)(16D)))))).S("\" fill=\"url(#q23pl)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.55")), ((V)(7D)), ((V)(H1213(((-ToNum(i_1208)) * 1.6)))))).S("</path>").Str));
}, 2, "", true));
return NewObj(2).Put("defs", ((V)("<linearGradient id=\"q23pl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff1c4\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#fff1c4\" stop-opacity=\"0\"/></linearGradient>"))).Put("front", ((V)(f_1201.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "arc23", Fn((V _arrowThis1221, int _argc1214, V S_1220, V _a1217, V _a1218, V _a1219, V[] _rest1215) => {
V FRM_1222 = default;
V EDG_1223 = default;
double W_1224 = 0;
double H_1225 = 0;
double D_1226 = 0;
double COLS_1227 = 0;
double ROWS_1228 = 0;
double x0_1229 = 0;
double y0_1230 = 0;
double cw_1231 = 0;
double rh_1232 = 0;
V LED_1233 = default;
double GX_1234 = 0;
FRM_1222 = ((V)("#2e3036"));
EDG_1223 = ((V)("#b9c0c8"));
W_1224 = 172D;
H_1225 = 150D;
D_1226 = 26D;
COLS_1227 = 5D;
ROWS_1228 = 4D;
x0_1229 = (((-W_1224) / 2D) + 4D);
y0_1230 = 10D;
cw_1231 = ((W_1224 - 8D) / COLS_1227);
rh_1232 = ((H_1225 - 16D) / ROWS_1228);
LED_1233 = Arr(((V)("#cfe9ff")), ((V)("#ffe7c2")), ((V)("#e2d4ff")), ((V)("#c9fff0")), ((V)("#ffd9c9")));
GX_1234 = (x0_1229 + 12D);
return NewObj(7).Put("w", ((V)((W_1224 + 6D)))).Put("d", ((V)((D_1226 + 16D)))).Put("topH", ((V)(H_1225))).Put("topW", ((V)(110D))).Put("build", Fn((V _arrowThis1241, int _argc1235, V _a1237, V _a1238, V _a1239, V _a1240, V[] _rest1236) => {
V o_1242 = default;
V on_1243 = default;
V R_1244 = default;
V BS_1245 = default;
V BKS_1246 = default;
V TP_1247 = default;
o_1242 = Arr();
on_1243 = Call(glue_48, V.Undef, o_1242);
R_1244 = Call(R0_47, V.Undef, ((V)("arc23")));
BS_1245 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1224)), ((V)(y0_1230)), ((V)(D_1226)), FRM_1222, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V));
InvokeC(o_1242, "push", ref _ic[145], BS_1245);
BKS_1246 = Call(slab_14, V.Undef, ((V)(0D)), ((V)(y0_1230)), ((V)((((-D_1226) / 2D) + 1D))), ((V)((W_1224 - 8D))), ((V)((H_1225 - 16D))), ((V)(2D)), ((V)("#15171c")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0D))).V));
InvokeC(o_1242, "push", ref _ic[146], BKS_1246);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[148], Fn((V _arrowThis1255, int _argc1248, V sg_1254, V _a1251, V _a1252, V _a1253, V[] _rest1249) => {
return InvokeC(o_1242, "push", ref _ic[147], Call(box_11, V.Undef, ((V)((ToNum(sg_1254) * ((W_1224 / 2D) - 2D)))), ((V)(y0_1230)), ((V)(0D)), ((V)(4D)), ((V)((H_1225 - 16D))), ((V)(D_1226)), FRM_1222, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
}, 1, "", true));
TP_1247 = Call(box_11, V.Undef, ((V)(0D)), ((V)((H_1225 - 6D))), ((V)(0D)), ((V)(W_1224)), ((V)(6D)), ((V)(D_1226)), FRM_1222, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V));
InvokeC(o_1242, "push", ref _ic[149], TP_1247);
Call(on_1243, V.Undef, TP_1247, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)((H_1225 - 4D))), ((V)(((D_1226 / 2D) + 0.05))), ((V)((W_1224 - 2D))), ((V)(1.2)), ((V)(0.1)), EDG_1223, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(rep_45, V.Undef, ((V)((COLS_1227 - 1D))), Fn((V _arrowThis1263, int _argc1256, V i_1262, V _a1259, V _a1260, V _a1261, V[] _rest1257) => {
V DV_1264 = default;
DV_1264 = Call(box_11, V.Undef, ((V)((x0_1229 + (cw_1231 * ToNum(Add(i_1262, ((V)(1D)))))))), ((V)(y0_1230)), ((V)(1D)), ((V)(2D)), ((V)((H_1225 - 16D))), ((V)((D_1226 - 2D))), FRM_1222, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
InvokeC(o_1242, "push", ref _ic[150], DV_1264);
Call(on_1243, V.Undef, DV_1264, Arr(Call(box_11, V.Undef, ((V)((x0_1229 + (cw_1231 * ToNum(Add(i_1262, ((V)(1D)))))))), ((V)(y0_1230)), ((V)(((D_1226 / 2D) + 0.05))), ((V)(2D)), ((V)((H_1225 - 16D))), ((V)(0.1)), EDG_1223, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
Call(rep_45, V.Undef, ((V)(COLS_1227)), Fn((V _arrowThis1272, int _argc1265, V i_1271, V _a1268, V _a1269, V _a1270, V[] _rest1266) => {
double xa_1273 = 0;
double xb_1274 = 0;
xa_1273 = ((x0_1229 + (cw_1231 * ToNum(i_1271))) + (Truthy(i_1271) ? 1D : 0D));
xb_1274 = ((x0_1229 + (cw_1231 * ToNum(Add(i_1271, ((V)(1D)))))) - (LtN(i_1271, (COLS_1227 - 1D)) ? 1D : 0D));
Call(rep_45, V.Undef, ((V)((ROWS_1228 - 1D))), Fn((V _arrowThis1282, int _argc1275, V j_1281, V _a1278, V _a1279, V _a1280, V[] _rest1276) => {
V SB_1283 = default;
SB_1283 = Call(box_11, V.Undef, ((V)(((xa_1273 + xb_1274) / 2D))), ((V)(((y0_1230 + (rh_1232 * ToNum(Add(j_1281, ((V)(1D)))))) - 1D))), ((V)(1D)), ((V)((xb_1274 - xa_1273))), ((V)(2D)), ((V)((D_1226 - 2D))), FRM_1222, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V));
InvokeC(o_1242, "push", ref _ic[151], SB_1283);
Call(on_1243, V.Undef, SB_1283, Arr(Call(slabX_15, V.Undef, ((V)(((xa_1273 + xb_1274) / 2D))), ((V)(((y0_1230 + (rh_1232 * ToNum(Add(j_1281, ((V)(1D)))))) - 1D))), ((V)(((D_1226 / 2D) + 0.05))), ((V)((xb_1274 - xa_1273))), ((V)(2D)), ((V)(0.1)), EDG_1223, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(box_11, V.Undef, ((V)(((xa_1273 + xb_1274) / 2D))), ((V)(((y0_1230 + (rh_1232 * ToNum(Add(j_1281, ((V)(1D)))))) - 0.6))), ((V)(((D_1226 / 2D) + 0.17))), ((V)(6D)), ((V)(1.2)), ((V)(0.05)), ((V)("#f6f6f2")), NewObj(2).Put("r", ((V)(0.1))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((((xa_1273 + xb_1274) / 2D) - 1D))), ((V)(((y0_1230 + (rh_1232 * ToNum(Add(j_1281, ((V)(1D)))))) - 0.2))), ((V)(((D_1226 / 2D) + 0.2))), ((V)(3D)), ((V)(0.2)), ((V)(0.03)), ((V)("#2c2d31")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(slabX_15, V.Undef, ((V)(((xa_1273 + xb_1274) / 2D))), ((V)(((y0_1230 + (rh_1232 * ToNum(Add(j_1281, ((V)(1D)))))) - 1.4))), ((V)(((D_1226 / 2D) - 1.4))), ((V)(((xb_1274 - xa_1273) - 2D))), ((V)(0.4)), ((V)(0.5)), ((V)("#ffffff")), Call(em_44, V.Undef, NewObj(1).Put("r", ((V)(0D))).V))));
return default;
}, 1, "", true));
Call(rep_45, V.Undef, ((V)(ROWS_1228)), Fn((V _arrowThis1291, int _argc1284, V j_1290, V _a1287, V _a1288, V _a1289, V[] _rest1285) => {
double cx_1292 = 0;
double b_1293 = 0;
double t_1294 = 0;
double hh_1295 = 0;
double zc_1296 = 0;
double kind_1297 = 0;
cx_1292 = (x0_1229 + (cw_1231 * ToNum(Add(i_1271, ((V)(0.5))))));
b_1293 = ((y0_1230 + (rh_1232 * ToNum(j_1290))) + (Truthy(j_1290) ? 1D : 0D));
t_1294 = ((y0_1230 + (rh_1232 * ToNum(Add(j_1290, ((V)(1D)))))) - (LtN(j_1290, (ROWS_1228 - 1D)) ? 1D : 0D));
hh_1295 = (t_1294 - b_1293);
zc_1296 = (-1D);
kind_1297 = System.Math.Floor((ToNum(Call(R_1244, V.Undef)) * 6D));
Call(on_1243, V.Undef, BKS_1246, Arr(Call(box_11, V.Undef, ((V)(cx_1292)), ((V)((b_1293 + 1.4))), ((V)((((-D_1226) / 2D) + 2.05))), ((V)((cw_1231 - 6D))), ((V)((hh_1295 - 3.4))), ((V)(0.1)), GetIdx(LED_1233, (ToNum(Add(((V)((ToNum(i_1271) * 2D))), j_1290)) % 5D)), Call(em_44, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.55))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
if ((kind_1297 == 0D)) {
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1305, int _argc1298, V k_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
V A_1306 = default;
A_1306 = Call(box_11, V.Undef, ((V)(((cx_1292 - 9.4) + (ToNum(k_1304) * 9.4)))), ((V)(b_1293)), ((V)(zc_1296)), ((V)(8.4)), ((V)(10D)), ((V)(15D)), GetK(Arr(((V)("#d8cdb8")), ((V)("#c9bba0")), ((V)("#e2d6c0"))), k_1304), NewObj(2).Put("r", ((V)(0.5))).Put("mat", ((V)("fab"))).V);
InvokeC(o_1242, "push", ref _ic[152], A_1306);
Call(on_1243, V.Undef, A_1306, Arr(Call(box_11, V.Undef, ((V)(((cx_1292 - 9.4) + (ToNum(k_1304) * 9.4)))), ((V)((b_1293 + 5.4))), ((V)((zc_1296 + 7.55))), ((V)(4.6)), ((V)(2.4)), ((V)(0.1)), ((V)("#ffffff")), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(((cx_1292 - 9.4) + (ToNum(k_1304) * 9.4)))), ((V)((b_1293 + 8D))), ((V)((zc_1296 + 7.55))), ((V)(3.6)), ((V)(1D)), ((V)(0.1)), ((V)("#5a4a3a")), NewObj(2).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
} else {
if ((kind_1297 == 1D)) {
Call(bk_71, V.Undef, o_1242, on_1243, R_1244, ((V)(((cx_1292 - (cw_1231 / 2D)) + 1.6))), ((V)(((cx_1292 + (cw_1231 / 2D)) - 1.6))), ((V)(b_1293)), ((V)((((-D_1226) / 2D) + 2.4))), ((V)(15D)), ((V)((hh_1295 - 5D))), V.Null);
} else {
if ((kind_1297 == 2D)) {
InvokeC(o_1242, "push", ref _ic[153], Call(cyl_12, V.Undef, ((V)((cx_1292 - 5D))), ((V)(b_1293)), ((V)(zc_1296)), ((V)(4.6)), ((V)(15D)), GetIdx(Arr(((V)("#2c2d31")), ((V)("#e9e4da")), ((V)("#3f6a8a"))), System.Math.Floor((ToNum(Call(R_1244, V.Undef)) * 3D))), NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(15D)), ((V)(0D)), ((V)(0.75))))).V), Call(cyl_12, V.Undef, ((V)((cx_1292 + 6D))), ((V)(b_1293)), ((V)((zc_1296 + 2D))), ((V)(3.2)), ((V)(8D)), ((V)("#c8693f")), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))).V));
} else {
if ((kind_1297 == 3D)) {
InvokeC(o_1242, "push", ref _ic[154], Call(box_11, V.Undef, ((V)(cx_1292)), ((V)(b_1293)), ((V)(zc_1296)), ((V)(10D)), ((V)(4D)), ((V)(10D)), ((V)("#1d1e22")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(ball_13, V.Undef, ((V)(cx_1292)), ((V)((b_1293 + 10D))), ((V)(zc_1296)), ((V)(6D)), GetIdx(Arr(((V)("#d4a548")), ((V)("#d5dde2")), ((V)("#e9e4da"))), System.Math.Floor((ToNum(Call(R_1244, V.Undef)) * 3D))), Call(M__40, V.Undef, NewObj(3).Put("k", ((V)(7D))).Put("n", ((V)(16D))).Put("shine", ((V)(1D))).V)));
} else {
if ((kind_1297 == 4D)) {
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1314, int _argc1307, V k_1313, V _a1310, V _a1311, V _a1312, V[] _rest1308) => {
double x_1315 = 0;
V J_1316 = default;
x_1315 = ((cx_1292 - 9D) + (ToNum(k_1313) * 9D));
J_1316 = Call(cyl_12, V.Undef, ((V)(x_1315)), ((V)(b_1293)), ((V)(zc_1296)), ((V)(3.4)), ((V)((10D + (ToNum(k_1313) * 2D)))), ((V)("#dff2f8")), NewObj(3).Put("n", ((V)(14D))).Put("op", ((V)(0.38))).Put("shine", ((V)(1D))).V);
InvokeC(o_1242, "push", ref _ic[155], J_1316);
Call(on_1243, V.Undef, J_1316, Arr(Call(cyl_12, V.Undef, ((V)(x_1315)), ((V)((b_1293 + 0.3))), ((V)(zc_1296)), ((V)(2.9)), ((V)((5D + (ToNum(k_1313) * 2D)))), GetK(Arr(((V)("#9fcf6a")), ((V)("#ffb45a")), ((V)("#7fb2ff"))), k_1313), NewObj(2).Put("n", ((V)(12D))).Put("op", ((V)(0.8))).V), Call(cyl_12, V.Undef, ((V)(x_1315)), ((V)(((b_1293 + 10D) + (ToNum(k_1313) * 2D)))), ((V)(zc_1296)), ((V)(3D)), ((V)(1.4)), ((V)("#2c2d31")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V))));
return default;
}, 1, "", true));
} else {
InvokeC(o_1242, "push", ref _ic[156], Call(box_11, V.Undef, ((V)(cx_1292)), ((V)(b_1293)), ((V)(zc_1296)), ((V)(14D)), ((V)(2D)), ((V)(10D)), ((V)("#1d1e22")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)), Call(box_11, V.Undef, ((V)(cx_1292)), ((V)((b_1293 + 2D))), ((V)(zc_1296)), ((V)(8D)), ((V)(8D)), ((V)(8D)), ((V)("#9ff0ff")), Call(em_44, V.Undef, NewObj(3).Put("r", ((V)(0.8))).Put("op", ((V)(0.55))).Put("noOut", ((V)(0D))).V)));
}
}
}
}
}
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_1243, V.Undef, BS_1245, Arr(Call(rod_33, V.Undef, Arr(((V)((-80D))), ((V)(7D)), ((V)(((D_1226 / 2D) + 1.4)))), Arr(((V)(80D)), ((V)(7D)), ((V)(((D_1226 / 2D) + 1.4)))), ((V)(1D)), CH_28, Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V)), Call(box_11, V.Undef, ((V)(68D)), ((V)(2.4)), ((V)(((D_1226 / 2D) + 0.15))), ((V)(16D)), ((V)(4.4)), ((V)(0.2)), ((V)("#0e1a24")), NewObj(2).Put("r", ((V)(0.6))).Put("noOut", ((V)(1D))).V)));
Call(on_1243, V.Undef, TP_1247, Arr(Call(rod_33, V.Undef, Arr(((V)((-80D))), ((V)((H_1225 - 3D))), ((V)(((D_1226 / 2D) + 1.4)))), Arr(((V)(80D)), ((V)((H_1225 - 3D))), ((V)(((D_1226 / 2D) + 1.4)))), ((V)(1D)), CH_28, Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V))));
return o_1242;
return default;
}, 0, "build", true)).Put("layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis1323, int _argc1317, V _a1319, V _a1320, V _a1321, V _a1322, V[] _rest1318) => {
return Arr(Call(box_11, V.Undef, ((V)(GX_1234)), ((V)((y0_1230 - 0.4))), ((V)(((D_1226 / 2D) + 3.6))), ((V)(3D)), ((V)(((H_1225 - (2D * y0_1230)) + 0.8))), ((V)(2.4)), ((V)("#c9ced3")), Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)), Call(box_11, V.Undef, ((V)(GX_1234)), ((V)(4.6)), ((V)(((D_1226 / 2D) + 3D))), ((V)(8D)), ((V)(5D)), ((V)(3.6)), ((V)("#2c2d31")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_11, V.Undef, ((V)(GX_1234)), ((V)((H_1225 - 9.6))), ((V)(((D_1226 / 2D) + 3D))), ((V)(8D)), ((V)(5D)), ((V)(3.6)), ((V)("#2c2d31")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_11, V.Undef, ((V)(GX_1234)), ((V)((H_1225 - 8.6))), ((V)(((D_1226 / 2D) + 4.85))), ((V)(4D)), ((V)(1D)), ((V)(0.1)), ((V)("#4fe0ff")), Call(em_44, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 0, "build", true)).Put("wrap", Fn((V _arrowThis1332, int _argc1324, V p_1330, V s_1331, V _a1328, V _a1329, V[] _rest1325) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_1330), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(slide_63, V.Undef, p_1330, Arr(((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(66D)), ((V)(132D)), ((V)(132D)), ((V)(0D))), V.Null, ((V)(22D)), ((V)("0;0.1;0.3;0.45;0.65;0.8;1")))).V(s_1331).S("</g>").End() : "")));
}, 2, "wrap", true)).V, NewObj(2).Put("build", Fn((V _arrowThis1339, int _argc1333, V _a1335, V _a1336, V _a1337, V _a1338, V[] _rest1334) => {
V o_1340 = default;
V A_1341 = default;
o_1340 = Arr();
A_1341 = Call(box_11, V.Undef, ((V)(GX_1234)), ((V)(70D)), ((V)(((D_1226 / 2D) + 7.3))), ((V)(8D)), ((V)(7D)), ((V)(5D)), ((V)("#2c2d31")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V));
InvokeC(o_1340, "push", ref _ic[157], A_1341, Call(box_11, V.Undef, ((V)(GX_1234)), ((V)(62D)), ((V)(((D_1226 / 2D) + 7.3))), ((V)(7D)), ((V)(8D)), ((V)(5D)), ((V)("#d8cdb8")), NewObj(2).Put("r", ((V)(0.5))).Put("mat", ((V)("fab"))).V));
Call(Call(glue_48, V.Undef, o_1340), V.Undef, A_1341, Arr(Call(box_11, V.Undef, ((V)(GX_1234)), ((V)(73.4)), ((V)(((D_1226 / 2D) + 9.85))), ((V)(4D)), ((V)(1.2)), ((V)(0.1)), ((V)("#4fe0ff")), Call(em_44, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_11, V.Undef, ((V)((GX_1234 - 2.6))), ((V)(71D)), ((V)(((D_1226 / 2D) + 9.85))), ((V)(1D)), ((V)(1D)), ((V)(0.1)), ((V)("#ff5a5a")), Call(em_44, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_1340;
return default;
}, 0, "build", true)).Put("wrap", Fn((V _arrowThis1350, int _argc1342, V p_1348, V s_1349, V _a1346, V _a1347, V[] _rest1343) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_1348), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(slide_63, V.Undef, p_1348, Arr(((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(66D)), ((V)(132D)), ((V)(132D)), ((V)(0D))), V.Null, ((V)(22D)), ((V)("0;0.1;0.3;0.45;0.65;0.8;1")))).S("<g>").V(Call(slide_63, V.Undef, p_1348, Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)((-28D))), ((V)(0D)), ((V)(36D)), ((V)(0D))), ((V)(22D)), ((V)("0;0.2;0.3;0.55;0.65;0.9;1")))).V(s_1349).S("</g></g>").End() : "")));
}, 2, "wrap", true)).V)).Put("fx", Fn((V _arrowThis1358, int _argc1351, V c_1357, V _a1354, V _a1355, V _a1356, V[] _rest1352) => {
JsStrBuf f_1359 = null;
if (LtN(Call(face_59, V.Undef, c_1357, ((V)(0D)), ((V)(1D))), 0.1)) {
return NewObj(0).V;
}
f_1359 = new JsStrBuf("");
Call(rep_45, V.Undef, ((V)(5D)), Fn((V _arrowThis1367, int _argc1360, V i_1366, V _a1363, V _a1364, V _a1365, V[] _rest1361) => {
V q_1368 = default;
q_1368 = InvokeC(c_1357, "p", ref _ic[158], ((V)((62D + (ToNum(i_1366) * 2.6)))), ((V)(4.6)), ((V)(((D_1226 / 2D) + 0.3))));
f_1359.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_1368, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_1368, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(GetC(c_1357, "k", ref _ic[159]))))))).S("\" fill=\"").V(GetK(Arr(((V)("#4fe0ff")), ((V)("#7fff9a")), ((V)("#ffd66b")), ((V)("#4fe0ff")), ((V)("#ff7a7a"))), i_1366)).S("\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)(H1213((1.2 + (ToNum(i_1366) * 0.37))))), ((V)(H1213(((-ToNum(i_1366)) * 0.3)))))).S("</circle>");
return default;
}, 1, "", true));
return NewObj(1).Put("front", ((V)(f_1359.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "faux23", Fn((V _arrowThis1376, int _argc1369, V S_1375, V _a1372, V _a1373, V _a1374, V[] _rest1370) => {
V MO_1377 = default;
Tup BRK_1378 = default;
double W_1379 = 0;
double D_1380 = 0;
double OX_1381 = 0;
double OY_1382 = 0;
double HY_1383 = 0;
double MY_1384 = 0;
double ZF_1385 = 0;
MO_1377 = ((V)("#d8cbb6"));
BRK_1378 = new Tup(((V)("#b4553c")), ((V)("#a84a34")), ((V)("#c0634a")));
W_1379 = 120D;
D_1380 = 30D;
OX_1381 = 26D;
OY_1382 = 45.4;
HY_1383 = 4D;
MY_1384 = 74D;
ZF_1385 = (D_1380 / 2D);
return NewObj(6).Put("w", ((V)((W_1379 + 12D)))).Put("d", ((V)((D_1380 + 16D)))).Put("glow", Fn((V _arrowThis1392, int _argc1386, V _a1388, V _a1389, V _a1390, V _a1391, V[] _rest1387) => {
return NewObj(2).Put("y", ((V)(14D))).Put("r", ((V)(60D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1399, int _argc1393, V _a1395, V _a1396, V _a1397, V _a1398, V[] _rest1394) => {
V o_1400 = default;
V on_1401 = default;
V HE_1402 = default;
V PLf_1403 = default;
V PRt_1404 = default;
V LT_1405 = default;
V MT_1406 = default;
V HT_1407 = default;
V GR_1408 = default;
o_1400 = Arr();
on_1401 = Call(glue_48, V.Undef, o_1400);
HE_1402 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)((W_1379 + 8D))), ((V)(HY_1383)), ((V)((D_1380 + 8D))), ((V)("#6f6a64")), NewObj(2).Put("r", ((V)(0.6))).Put("mat", ((V)("cer"))).V);
InvokeC(o_1400, "push", ref _ic[160], HE_1402);
Call(on_1401, V.Undef, HE_1402, InvokeC(InvokeC(Arr(((V)((-5D))), ((V)(4D)), ((V)(13D))), "map", ref _ic[161], Fn((V _arrowThis1424, int _argc1417, V z_1423, V _a1420, V _a1421, V _a1422, V[] _rest1418) => {
return Call(slabX_15, V.Undef, ((V)(0D)), ((V)((HY_1383 + 0.02))), z_1423, ((V)((W_1379 + 6D))), ((V)(0.05)), ((V)(0.25)), ((V)("#55504a")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), "concat", ref _ic[162], Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis1416, int _argc1409, V i_1415, V _a1412, V _a1413, V _a1414, V[] _rest1410) => {
return Call(box_11, V.Undef, ((V)(((-48D) + (ToNum(i_1415) * 16D)))), ((V)((HY_1383 + 0.02))), ((V)(4D)), ((V)(0.25)), ((V)(0.05)), ((V)((D_1380 + 6D))), ((V)("#55504a")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
PLf_1403 = Call(box_11, V.Undef, ((V)((-43D))), ((V)(HY_1383)), ((V)(1D)), ((V)(34D)), ((V)((OY_1382 - HY_1383))), ((V)((D_1380 - 2D))), MO_1377, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
PRt_1404 = Call(box_11, V.Undef, ((V)(43D)), ((V)(HY_1383)), ((V)(1D)), ((V)(34D)), ((V)((OY_1382 - HY_1383))), ((V)((D_1380 - 2D))), MO_1377, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
LT_1405 = Call(box_11, V.Undef, ((V)(0D)), ((V)(OY_1382)), ((V)(0D)), ((V)(W_1379)), ((V)((MY_1384 - OY_1382))), ((V)(D_1380)), MO_1377, Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
InvokeC(o_1400, "push", ref _ic[163], PLf_1403, PRt_1404, LT_1405);
InvokeC(o_1400, "push", ref _ic[164], Call(box_11, V.Undef, ((V)(0D)), ((V)(HY_1383)), ((V)(((-ZF_1385) + 1D))), ((V)(W_1379)), ((V)((OY_1382 - HY_1383))), ((V)(2D)), ((V)("#1e1c1b")), NewObj(1).Put("r", ((V)(0.2))).V));
Call(on_1401, V.Undef, PLf_1403, Arr(Call(box_11, V.Undef, ((V)(((-OX_1381) + 0.3))), ((V)(HY_1383)), ((V)(1D)), ((V)(0.6)), ((V)((OY_1382 - HY_1383))), ((V)((D_1380 - 2D))), ((V)("#2a2725")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(on_1401, V.Undef, PRt_1404, Arr(Call(box_11, V.Undef, ((V)((OX_1381 - 0.3))), ((V)(HY_1383)), ((V)(1D)), ((V)(0.6)), ((V)((OY_1382 - HY_1383))), ((V)((D_1380 - 2D))), ((V)("#2a2725")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))));
Call(on_1401, V.Undef, LT_1405, Arr(Call(box_11, V.Undef, ((V)(54D)), ((V)(66.4)), ((V)((ZF_1385 + 0.05))), ((V)(8.4)), ((V)(7.4)), ((V)(0.1)), ((V)("#c9a676")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
{
V j_1425 = default;
j_1425 = ((V)(0D));
while (true) {
V j_1425_it = j_1425;
if (!(LtN(j_1425_it, 11D))) break;
double y_1427 = 0;
double off_1428 = 0;
y_1427 = (4.6 + (ToNum(j_1425_it) * 5.9));
off_1428 = (NumTruthy((ToNum(j_1425_it) % 2D)) ? 6.15 : 0D);
{
V k_1429 = default;
k_1429 = ((V)((-1D)));
while (true) {
V k_1429_it = k_1429;
if (!(LtN(k_1429_it, 11D))) break;
double xa_1431 = 0;
double xb_1432 = 0;
xa_1431 = (((-60D) + off_1428) + (ToNum(k_1429_it) * 12.3));
xb_1432 = (xa_1431 + 11.4);
InvokeC(((y_1427 > OY_1382) ? Arr(Arr(((V)((-60D))), ((V)(60D)), LT_1405)) : Arr(Arr(((V)((-60D))), ((V)((-OX_1381))), PLf_1403), Arr(((V)(OX_1381)), ((V)(60D)), PRt_1404))), "forEach", ref _ic[166], Fn((V _arrowThis1446, int _argc1433, V _a1435, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
double a_1447 = 0;
double b_1448 = 0;
V cc_1449 = default;
V u_1441 = default;
V v_1443 = default;
V P_1445 = default;
{ V _t1439 = ListOf(_a1435);
{ V _t1440 = GetIdx(_t1439, 0D);
u_1441 = _t1440; }
{ V _t1442 = GetIdx(_t1439, 1D);
v_1443 = _t1442; }
{ V _t1444 = GetIdx(_t1439, 2D);
P_1445 = _t1444; }
}
a_1447 = Max(xa_1431, ToNum(Add(u_1441, ((V)(0.3)))));
b_1448 = Min(xb_1432, (ToNum(v_1443) - 0.3));
if (((b_1448 - a_1447) < 1.2)) {
return default;
}
if (((SEq(P_1445, LT_1405) && (b_1448 > 49.6)) && ((y_1427 + 5D) > 66D))) {
return default;
}
cc_1449 = GetIdx(Arr(((V)("#b4553c")), ((V)("#a84a34")), ((V)("#c0634a")), ((V)("#9c4430")), ((V)("#b85e44")), ((V)("#aa5238"))), (((((ToNum(j_1425_it) * 7D) + (ToNum(k_1429_it) * 13D)) % 6D) + 6D) % 6D));
Call(on_1401, V.Undef, P_1445, InvokeC(Arr(Call(box_11, V.Undef, ((V)(((a_1447 + b_1448) / 2D))), ((V)(y_1427)), ((V)((ZF_1385 + 0.2))), ((V)((b_1448 - a_1447))), ((V)(5D)), ((V)(0.4)), cc_1449, NewObj(3).Put("r", ((V)(0.5))).Put("noOut", ((V)(1D))).Put("mat", ((V)("cer"))).V), Call(box_11, V.Undef, ((V)(((a_1447 + b_1448) / 2D))), ((V)((y_1427 + 4.3))), ((V)((ZF_1385 + 0.62))), ((V)(((b_1448 - a_1447) - 0.8))), ((V)(0.4)), ((V)(0.05)), Call(shade_21, V.Undef, cc_1449, ((V)(1.28))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(((a_1447 + b_1448) / 2D))), ((V)((y_1427 + 0.25))), ((V)((ZF_1385 + 0.62))), ((V)(((b_1448 - a_1447) - 0.8))), ((V)(0.35)), ((V)(0.05)), Call(shade_21, V.Undef, cc_1449, ((V)(0.72))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), "concat", ref _ic[165], (NumTruthy((ToNum(Add(j_1425_it, k_1429_it)) % 3D)) ? Arr() : Arr(Call(box_11, V.Undef, ((V)((a_1447 + ((b_1448 - a_1447) * 0.3)))), ((V)((y_1427 + 2.2))), ((V)((ZF_1385 + 0.63))), ((V)(0.7)), ((V)(0.5)), ((V)(0.05)), Call(shade_21, V.Undef, cc_1449, ((V)(0.6))), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
k_1429 = k_1429_it;
PostInc(ref k_1429, 1D);
}
}
j_1425 = j_1425_it;
PostInc(ref j_1425, 1D);
}
}
Call(on_1401, V.Undef, LT_1405, Arr(Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)(54.4)), ((V)(66.4)), ((V)((ZF_1385 + 0.45))), ((V)(9D)), ((V)(7.4)), ((V)(0.3)), BRK_1378.Get(0), NewObj(2).Put("r", ((V)(0.3))).Put("mat", ((V)("cer"))).V), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)((-0.5))), Arr(((V)(49.9)), ((V)(66.4)), ((V)((ZF_1385 + 0.45)))))));
MT_1406 = Call(box_11, V.Undef, ((V)(0D)), ((V)(MY_1384)), ((V)(2D)), ((V)((W_1379 + 10D))), ((V)(4D)), ((V)((D_1380 + 6D))), ((V)("#a87a4e")), Call(W__39, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V));
InvokeC(o_1400, "push", ref _ic[167], MT_1406);
Call(on_1401, V.Undef, MT_1406, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)((MY_1384 + 1.2))), ((V)(((D_1380 / 2D) + 5.05))), ((V)((W_1379 + 8D))), ((V)(0.5)), ((V)(0.1)), ((V)("#c9a06a")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1401, V.Undef, MT_1406, Call(pipe_34, V.Undef, Arr(Arr(((V)(60.4)), ((V)((MY_1384 + 1.8))), ((V)(((D_1380 / 2D) + 5.1)))), Arr(((V)(61.6)), ((V)((MY_1384 + 0.6))), ((V)(((D_1380 / 2D) + 6.2)))), Arr(((V)(62D)), ((V)((MY_1384 - 1.2))), ((V)(((D_1380 / 2D) + 5.6))))), ((V)(0.3)), ((V)("#c9a06a")), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V));
HT_1407 = Call(box_11, V.Undef, ((V)(0D)), ((V)(HY_1383)), ((V)((-1D))), ((V)(28D)), ((V)(20D)), ((V)(12D)), ((V)("#ece6da")), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(2D))).V));
InvokeC(o_1400, "push", ref _ic[168], HT_1407);
GR_1408 = CallT(on_1401, V.Undef, HT_1407, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)((HY_1383 + 3D))), ((V)(5.15)), ((V)(22D)), ((V)(13D)), ((V)(0.3)), ((V)("#2b2b2e")), NewObj(2).Put("r", ((V)(1D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1401, V.Undef, GR_1408, Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1457, int _argc1450, V i_1456, V _a1453, V _a1454, V _a1455, V[] _rest1451) => {
return Call(box_11, V.Undef, ((V)(0D)), ((V)(((HY_1383 + 5D) + (ToNum(i_1456) * 3.8)))), ((V)(5.45)), ((V)(19D)), ((V)(1.1)), ((V)(0.3)), ((V)("#ff7a2a")), Call(em_44, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1401, V.Undef, HT_1407, Arr(Call(box_11, V.Undef, ((V)((-3D))), ((V)((HY_1383 + 20D))), ((V)((-1D))), ((V)(10D)), ((V)(1.4)), ((V)(2D)), ((V)("#d8d0c2")), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(cyl_12, V.Undef, ((V)(10D)), ((V)((HY_1383 + 20D))), ((V)(2D)), ((V)(1.6)), ((V)(1.4)), ((V)("#3a3a3e")), Call(PL_42, V.Undef, NewObj(1).Put("n", ((V)(10D))).V))));
Call(on_1401, V.Undef, HE_1402, InvokeC(Call(pipe_34, V.Undef, Arr(Arr(((V)((-14.4))), ((V)((HY_1383 + 1.4))), ((V)((-4D)))), Arr(((V)((-20D))), ((V)((HY_1383 + 0.6))), ((V)(2D))), Arr(((V)((-22D))), ((V)((HY_1383 + 0.6))), ((V)(10D))), Arr(((V)((-25D))), ((V)((HY_1383 + 0.6))), ((V)(18D))), Arr(((V)((-34D))), ((V)((HY_1383 + 0.6))), ((V)(21D))), Arr(((V)((-50D))), ((V)((HY_1383 + 0.6))), ((V)(21D)))), ((V)(0.5)), ((V)("#f2efe8")), Call(PL_42, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), "concat", ref _ic[169], Arr(Call(box_11, V.Undef, ((V)((-52.4))), ((V)(HY_1383)), ((V)(21D)), ((V)(3D)), ((V)(1.6)), ((V)(2.6)), ((V)("#f2efe8")), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)))));
InvokeC(o_1400, "push", ref _ic[170], Call(ball_13, V.Undef, ((V)(44D)), ((V)((HY_1383 + 1.2))), ((V)(18D)), ((V)(1.8)), ((V)("#a8a29a")), Call(F__41, V.Undef, NewObj(3).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
InvokeC(o_1400, "push", ref _ic[171], Call(disc_17, V.Undef, ((V)((-36D))), ((V)(((MY_1384 + 4D) + 6D))), ((V)(6D)), ((V)(6D)), ((V)(1.6)), ((V)("#f2efe8")), Call(PL_42, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)), Call(box_11, V.Undef, ((V)((-36D))), ((V)((MY_1384 + 4D))), ((V)(6.8)), ((V)(6D)), ((V)(0.8)), ((V)(2D)), ((V)("#d8d0c2")), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(o_1400, "push", ref _ic[172], Call(cyl_12, V.Undef, ((V)(26D)), ((V)((MY_1384 + 4D))), ((V)(4D)), ((V)(2.2)), ((V)(5D)), ((V)("#f4e9d0")), NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("cer"))).V), Call(rod_33, V.Undef, Arr(((V)(26D)), ((V)((MY_1384 + 9D))), ((V)(4D))), Arr(((V)(26D)), ((V)((MY_1384 + 10.2))), ((V)(4D))), ((V)(0.18)), ((V)("#2a2020")), NewObj(1).Put("n", ((V)(4D))).V), Call(cyl_12, V.Undef, ((V)(32D)), ((V)((MY_1384 + 4D))), ((V)(7D)), ((V)(1.8)), ((V)(3.2)), ((V)("#e86f8a")), NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("cer"))).V));
return o_1400;
return default;
}, 0, "build", true)).Put("layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis1464, int _argc1458, V _a1460, V _a1461, V _a1462, V _a1463, V[] _rest1459) => {
V o_1465 = default;
V on_1466 = default;
double z_1467 = 0;
V L_1468 = default;
o_1465 = Arr();
on_1466 = Call(glue_48, V.Undef, o_1465);
z_1467 = (ZF_1385 + 1.4);
L_1468 = Call(box_11, V.Undef, ((V)(14D)), ((V)(60D)), ((V)(z_1467)), ((V)(4.4)), ((V)(8D)), ((V)(1.4)), ((V)("#e8e2d4")), Call(F__41, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V));
InvokeC(o_1465, "push", ref _ic[173], L_1468, Call(box_11, V.Undef, ((V)(15.6)), ((V)(56D)), ((V)(z_1467)), ((V)(7.6)), ((V)(4D)), ((V)(1.4)), ((V)("#e8e2d4")), Call(F__41, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(ball_13, V.Undef, ((V)(14D)), ((V)(68.6)), ((V)((ZF_1385 + 1.2))), ((V)(0.9)), ((V)("#e8402a")), Call(PL_42, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
Call(on_1466, V.Undef, L_1468, InvokeC(Arr(((V)(62D)), ((V)(65D))), "map", ref _ic[174], Fn((V _arrowThis1476, int _argc1469, V y_1475, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
return Call(box_11, V.Undef, ((V)(14D)), y_1475, ((V)((z_1467 + 0.75))), ((V)(4.5)), ((V)(1D)), ((V)(0.1)), ((V)("#d9483b")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_1465;
return default;
}, 0, "build", true)).Put("wrap", Fn((V _arrowThis1485, int _argc1477, V p_1483, V s_1484, V _a1481, V _a1482, V[] _rest1478) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_1483), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(sway_67, V.Undef, Call(p_1483, V.Undef, ((V)(14D)), ((V)(68.6)), ((V)((ZF_1385 + 1.2)))), ((V)(5D)), ((V)(3.8)))).V(s_1484).S("</g>").End() : "")));
}, 2, "wrap", true)).V)).Put("fx", Fn((V _arrowThis1493, int _argc1486, V c_1492, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
V @out_1494 = default;
V k_1495 = default;
V M_1496 = default;
V q_1497 = default;
V W0_1498 = default;
@out_1494 = NewObj(2).Put("defs", ((V)(""))).Put("front", ((V)(""))).V;
if (LtN(Call(face_59, V.Undef, c_1492, ((V)(0D)), ((V)(1D))), 0.05)) {
return @out_1494;
}
k_1495 = GetC(c_1492, "k", ref _ic[175]);
OpSet(@out_1494, "front", 0, ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(qd_61, V.Undef, c_1492, Arr(Arr(((V)((-11D))), ((V)((HY_1383 + 3D))), ((V)(5.6))), Arr(((V)(11D)), ((V)((HY_1383 + 3D))), ((V)(5.6))), Arr(((V)(11D)), ((V)((HY_1383 + 16D))), ((V)(5.6))), Arr(((V)((-11D))), ((V)((HY_1383 + 16D))), ((V)(5.6)))))).S("\" fill=\"#ff8a3a\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.25;0.6;0.4;0.65;0.25")), ((V)(2.8)))).S("</path>").End())));
OpSet(@out_1494, "front", 0, Call(fxEll_35, V.Undef, c_1492, ((V)(0D)), ((V)((HY_1383 + 0.1))), ((V)(12D)), ((V)(18D)), ((V)("url(#q23ht)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.5;0.9;0.6;0.9;0.5")), ((V)(2.8)))));
M_1496 = Call(frame_36, V.Undef, GetC(c_1492, "p", ref _ic[176]), Arr(((V)((-36D))), ((V)((MY_1384 + 10D))), ((V)(7.7))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
OpSet(@out_1494, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_1496).S("\"><circle r=\"5\" fill=\"none\" stroke=\"#c9c2b4\" stroke-width=\"0.3\"/>").V(InvokeC(Call(rep_45, V.Undef, ((V)(12D)), Fn((V _arrowThis1506, int _argc1499, V i_1505, V _a1502, V _a1503, V _a1504, V[] _rest1500) => {
double a_1507 = 0;
a_1507 = ((ToNum(i_1505) * PI_26) / 6D);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos(a_1507) * 4.2))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin(a_1507) * 4.2))))).S("\" r=\"0.25\" fill=\"#5a5450\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[177], ((V)("")))).S("<path d=\"M0 0L-1.6 -1.6M0 0V-3.6\" stroke=\"#2a2a2e\" stroke-width=\"0.45\" stroke-linecap=\"round\"/><path d=\"M0 0.8V-3.8\" stroke=\"#d9483b\" stroke-width=\"0.2\"><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"60s\" repeatCount=\"indefinite\"/></path></g>").End())));
q_1497 = InvokeC(c_1492, "p", ref _ic[178], ((V)(26D)), ((V)((MY_1384 + 12.4))), ((V)(4D)));
OpSet(@out_1494, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_57, V.Undef, q_1497)).S(") scale(").V(Call(f1_23, V.Undef, k_1495)).S(")\"><ellipse cy=\"-1.4\" rx=\"3.4\" ry=\"3.8\" fill=\"url(#q23cf)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.5;0.75;0.4")), ((V)(1.6)))).S("</ellipse><path d=\"M0 -3.6Q1.6 -1.2 0.4 0.6Q-1.4 0 0 -3.6Z\" fill=\"#ffcf4a\" stroke=\"#ff8a2a\" stroke-width=\"0.2\"><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"-14;-4;-18;-8;-14\" dur=\"1.7s\" repeatCount=\"indefinite\"/></path></g>").End())));
W0_1498 = Call(frame_36, V.Undef, GetC(c_1492, "p", ref _ic[179]), Arr(((V)((-OX_1381))), ((V)(OY_1382)), ((V)((ZF_1385 + 0.7)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
OpSet(@out_1494, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(W0_1498).S("\" opacity=\"0.6\"><g><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;3;0;-2;0\" dur=\"5s\" repeatCount=\"indefinite\"/><path d=\"M0 9Q3 6 9 0M0 5Q2.6 3 5 0M0 2Q1 1 2 0M0 9Q4 9 6.4 4.8Q8 3 9 0\" fill=\"none\" stroke=\"#f4f0ea\" stroke-width=\"0.18\"/></g></g>").End())));
Set(@out_1494, "defs", Add(Call(RG_50, V.Undef, ((V)("q23ht")), ((V)("#ffb05a")), ((V)("#ff8a3a")), ((V)(0.5))), Call(RG_50, V.Undef, ((V)("q23cf")), ((V)("#fff3b0")), ((V)("#ffb347")), ((V)(0.8)))));
return @out_1494;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "stove23", Fn((V _arrowThis1515, int _argc1508, V S_1514, V _a1511, V _a1512, V _a1513, V[] _rest1509) => {
V IRN_1516 = default;
V IRL_1517 = default;
V PAD_1518 = default;
IRN_1516 = ((V)("#26272b"));
IRL_1517 = Call(shade_21, V.Undef, IRN_1516, ((V)(1.35)));
PAD_1518 = ((V)("#3d4046"));
return NewObj(5).Put("w", ((V)(84D))).Put("d", ((V)(62D))).Put("glow", Fn((V _arrowThis1525, int _argc1519, V _a1521, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
return NewObj(2).Put("y", ((V)(26D))).Put("r", ((V)(60D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1532, int _argc1526, V _a1528, V _a1529, V _a1530, V _a1531, V[] _rest1527) => {
V o_1533 = default;
V on_1534 = default;
V BD_1535 = default;
V DF_1536 = default;
V TP_1537 = default;
V FL_1538 = default;
V KB_1539 = default;
V BA_1540 = default;
V RM_1541 = default;
o_1533 = Arr();
on_1534 = Call(glue_48, V.Undef, o_1533);
InvokeC(o_1533, "push", ref _ic[180], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(78D)), ((V)(3D)), ((V)(56D)), PAD_1518, NewObj(3).Put("r", ((V)(1D))).Put("mat", ((V)("cer"))).Put("bev", ((V)(0.8))).V));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[182], Fn((V _arrowThis1553, int _argc1542, V _a1544, V _a1545, V _a1546, V _a1547, V[] _rest1543) => {
V sx_1550 = default;
V sz_1552 = default;
{ V _t1548 = ListOf(_a1544);
{ V _t1549 = GetIdx(_t1548, 0D);
sx_1550 = _t1549; }
{ V _t1551 = GetIdx(_t1548, 1D);
sz_1552 = _t1551; }
}
return InvokeC(o_1533, "push", ref _ic[181], Call(cyl_12, V.Undef, ((V)((ToNum(sx_1550) * 19D))), ((V)(3D)), ((V)((ToNum(sz_1552) * 11D))), ((V)(2.6)), ((V)(9D)), IRN_1516, Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V)));
}, 1, "", true));
BD_1535 = Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(48D)), ((V)(34D)), ((V)(30D)), IRN_1516, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(1.6))).V));
InvokeC(o_1533, "push", ref _ic[183], BD_1535);
Call(on_1534, V.Undef, BD_1535, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(15.8)), ((V)(48D)), ((V)(3D)), ((V)(1.6)), IRN_1516, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[187], Fn((V _arrowThis1561, int _argc1554, V sg_1560, V _a1557, V _a1558, V _a1559, V[] _rest1555) => {
V P_1562 = default;
P_1562 = CallT(on_1534, V.Undef, BD_1535, Arr(Call(box_11, V.Undef, ((V)((ToNum(sg_1560) * 24.05))), ((V)(16D)), ((V)(0D)), ((V)(0.6)), ((V)(26D)), ((V)(24D)), IRL_1517, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V))), Arr(sg_1560, ((V)(0D)), ((V)(0D)))).Get(0);
Call(on_1534, V.Undef, P_1562, InvokeC(InvokeC(Arr(Call(box_11, V.Undef, ((V)((ToNum(sg_1560) * 24.4))), ((V)(19D)), ((V)(0D)), ((V)(0.3)), ((V)(20D)), ((V)(18D)), IRN_1516, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(2D))).Put("noOut", ((V)(1D))).V))), "concat", ref _ic[185], InvokeC(Arr(Arr(((V)((-6D))), ((V)(29D))), Arr(((V)(6D)), ((V)(29D))), Arr(((V)(0D)), ((V)(23D))), Arr(((V)(0D)), ((V)(35D)))), "map", ref _ic[184], Fn((V _arrowThis1574, int _argc1563, V _a1565, V _a1566, V _a1567, V _a1568, V[] _rest1564) => {
V z_1571 = default;
V y_1573 = default;
{ V _t1569 = ListOf(_a1565);
{ V _t1570 = GetIdx(_t1569, 0D);
z_1571 = _t1570; }
{ V _t1572 = GetIdx(_t1569, 1D);
y_1573 = _t1572; }
}
return Call(ball_13, V.Undef, ((V)((ToNum(sg_1560) * 24.5))), y_1573, z_1571, ((V)(1.6)), IRL_1517, Call(M__40, V.Undef, NewObj(3).Put("sx", ((V)(0.3))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V));
}, 1, "", true))), "concat", ref _ic[186], Arr(Call(solid_20, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(29D)))).Put("a", ((V)(3.4))).Put("b", ((V)(3.4))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)((ToNum(sg_1560) * 24.5))), ((V)(0D))), Arr(((V)((ToNum(sg_1560) * 24.9))), ((V)(0D))))).Put("col", IRL_1517).Put("mat", ((V)("metal"))).V))), Arr(sg_1560, ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true));
Call(on_1534, V.Undef, BD_1535, InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(Arr(((V)((-22.6))), ((V)(22.6))), "map", ref _ic[188], Fn((V _arrowThis1582, int _argc1575, V x_1581, V _a1578, V _a1579, V _a1580, V[] _rest1576) => {
return Call(rep_45, V.Undef, ((V)(6D)), Fn((V _arrowThis1590, int _argc1583, V i_1589, V _a1586, V _a1587, V _a1588, V[] _rest1584) => {
return Call(ball_13, V.Undef, x_1581, ((V)((18D + (ToNum(i_1589) * 5D)))), ((V)(15.2)), ((V)(0.55)), IRL_1517, Call(M__40, V.Undef, NewObj(4).Put("sz", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
}, 1, "", true))).V), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1534, V.Undef, BD_1535, InvokeC(InvokeC(Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(13.4)), ((V)(16.65)), ((V)(10D)), ((V)(1.6)), ((V)(0.1)), GOLD_27, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V))), "concat", ref _ic[189], Call(rep_45, V.Undef, ((V)(6D)), Fn((V _arrowThis1606, int _argc1599, V i_1605, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
return Call(box_11, V.Undef, ((V)(((-20D) + (ToNum(i_1605) * 2.2)))), ((V)(13.2)), ((V)(16.65)), ((V)(1.2)), ((V)(1.4)), ((V)(0.05)), ((V)("#0e0e10")), NewObj(2).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).V);
}, 1, "", true))), "concat", ref _ic[190], Call(rep_45, V.Undef, ((V)(6D)), Fn((V _arrowThis1598, int _argc1591, V i_1597, V _a1594, V _a1595, V _a1596, V[] _rest1592) => {
return Call(box_11, V.Undef, ((V)((9D + (ToNum(i_1597) * 2.2)))), ((V)(13.2)), ((V)(16.65)), ((V)(1.2)), ((V)(1.4)), ((V)(0.05)), ((V)("#0e0e10")), NewObj(2).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).V);
}, 1, "", true))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
DF_1536 = CallT(on_1534, V.Undef, BD_1535, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(17D)), ((V)(15.55)), ((V)(36D)), ((V)(24D)), ((V)(1D)), ((V)("#1d1e21")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1534, V.Undef, DF_1536, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(19.4)), ((V)(16.1)), ((V)(29.4)), ((V)(19.2)), ((V)(0.1)), ((V)("#0c0c0d")), NewObj(2).Put("r", ((V)(0.8))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(16.15)), ((V)(28D)), ((V)(18D)), ((V)(0.2)), ((V)("#1a0d08")), NewObj(2).Put("r", ((V)(0.6))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(38.8)), ((V)(16.12)), ((V)(30D)), ((V)(0.5)), ((V)(0.06)), ((V)("#5a5c62")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(cyl_12, V.Undef, ((V)((-18.4))), ((V)(21D)), ((V)(16.4)), ((V)(1D)), ((V)(3D)), ((V)("#3a3b40")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(cyl_12, V.Undef, ((V)((-18.4))), ((V)(34D)), ((V)(16.4)), ((V)(1D)), ((V)(3D)), ((V)("#3a3b40")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(8D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1534, V.Undef, DF_1536, Call(pipe_34, V.Undef, Arr(Arr(((V)(16D)), ((V)(32D)), ((V)(16.05))), Arr(((V)(16D)), ((V)(32D)), ((V)(18.6))), Arr(((V)(16D)), ((V)(25D)), ((V)(18.6))), Arr(((V)(16D)), ((V)(25D)), ((V)(16.05)))), ((V)(0.5)), ((V)("#b9b2a6")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
TP_1537 = Call(box_11, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(0D)), ((V)(54D)), ((V)(2.6)), ((V)(36D)), IRN_1516, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V));
InvokeC(o_1533, "push", ref _ic[191], TP_1537);
Call(on_1534, V.Undef, TP_1537, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(48.6)), ((V)(0D)), ((V)(50D)), ((V)(1.2)), ((V)(32D)), IRL_1517, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))));
InvokeC(o_1533, "push", ref _ic[192], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(48.6)), ((V)((-4D))), ((V)(7.4)), ((V)(4D)), IRN_1516, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
FL_1538 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(52.6)), ((V)((-4D))), ((V)(6D)), ((V)(96D)), ((V)("#2e2f33")), Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V));
InvokeC(o_1533, "push", ref _ic[193], FL_1538);
Call(on_1534, V.Undef, FL_1538, InvokeC(InvokeC(Arr(((V)(80D)), ((V)(112D))), "map", ref _ic[194], Fn((V _arrowThis1614, int _argc1607, V y_1613, V _a1610, V _a1611, V _a1612, V[] _rest1608) => {
return Call(band_46, V.Undef, ((V)(0D)), y_1613, ((V)((-4D))), ((V)(6.05)), ((V)(1.2)), ((V)("#3e4046")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(18D))).V));
}, 1, "", true)), "concat", ref _ic[195], Arr(Call(rod_33, V.Undef, Arr(((V)(6D)), ((V)(70D)), ((V)((-4D)))), Arr(((V)(9D)), ((V)(70D)), ((V)((-4D)))), ((V)(0.5)), ((V)("#b9b2a6")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)))));
KB_1539 = Call(ball_13, V.Undef, ((V)(14D)), ((V)(54.9)), ((V)(6D)), ((V)(6.4)), ((V)("#c0392b")), Call(M__40, V.Undef, NewObj(4).Put("sy", ((V)(0.8))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).Put("shine", ((V)(1D))).V));
InvokeC(o_1533, "push", ref _ic[196], KB_1539);
Call(on_1534, V.Undef, KB_1539, Arr(Call(cyl_12, V.Undef, ((V)(14D)), ((V)(59.6)), ((V)(6D)), ((V)(2.6)), ((V)(1D)), ((V)("#a8302a")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(ball_13, V.Undef, ((V)(14D)), ((V)(61.2)), ((V)(6D)), ((V)(1D)), ((V)("#1d1e21")), Call(M__40, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V))));
InvokeC(Call(pipe_34, V.Undef, Arr(Arr(((V)(19.6)), ((V)(54D)), ((V)(6D))), Arr(((V)(22.6)), ((V)(57.4)), ((V)(6D))), Arr(((V)(24.2)), ((V)(59.2)), ((V)(6D)))), ((V)(0.8)), ((V)("#c0392b")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), "forEach", ref _ic[197], Fn((V _arrowThis1622, int _argc1615, V s_1621, V _a1618, V _a1619, V _a1620, V[] _rest1616) => {
return Call(on_1534, V.Undef, KB_1539, Arr(s_1621));
}, 1, "", true));
Call(on_1534, V.Undef, KB_1539, Call(pipe_34, V.Undef, Arr(Arr(((V)(9.4)), ((V)(59D)), ((V)(6D))), Arr(((V)(11D)), ((V)(64D)), ((V)(6D))), Arr(((V)(17D)), ((V)(64D)), ((V)(6D))), Arr(((V)(18.6)), ((V)(59D)), ((V)(6D)))), ((V)(0.45)), ((V)("#1d1e21")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
BA_1540 = Call(cyl_12, V.Undef, ((V)((-32D))), ((V)(3D)), ((V)(22D)), ((V)(6D)), ((V)(8D)), ((V)("#b98a58")), Call(F__41, V.Undef, NewObj(3).Put("n", ((V)(18D))).Put("soft", ((V)(0D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))).V));
InvokeC(o_1533, "push", ref _ic[198], BA_1540);
Call(on_1534, V.Undef, BA_1540, Arr(Call(band_46, V.Undef, ((V)((-32D))), ((V)(9.6)), ((V)(22D)), ((V)(6.05)), ((V)(1.2)), ((V)("#8a6440"))), Call(band_46, V.Undef, ((V)((-32D))), ((V)(4.6)), ((V)(22D)), ((V)(5.5)), ((V)(0.9)), ((V)("#8a6440")))));
InvokeC(Arr(Arr(((V)(20D)), ((V)(13.2))), Arr(((V)(24.2)), ((V)(13.2))), Arr(((V)(22.1)), ((V)(16.9)))), "forEach", ref _ic[200], Fn((V _arrowThis1634, int _argc1623, V _a1625, V _a1626, V _a1627, V _a1628, V[] _rest1624) => {
V LG_1635 = default;
V z_1631 = default;
V y_1633 = default;
{ V _t1629 = ListOf(_a1625);
{ V _t1630 = GetIdx(_t1629, 0D);
z_1631 = _t1630; }
{ V _t1632 = GetIdx(_t1629, 1D);
y_1633 = _t1632; }
}
LG_1635 = Call(solid_20, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(z_1631, y_1633)).Put("a", ((V)(2.1))).Put("b", ((V)(2.1))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)((-38.5))), ((V)(0D))), Arr(((V)((-25.5))), ((V)(0D))))).Put("col", ((V)("#ece6da"))).Put("mat", ((V)("wood"))).V);
InvokeC(o_1533, "push", ref _ic[199], LG_1635);
Call(on_1534, V.Undef, LG_1635, Arr(Call(solid_20, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(z_1631, y_1633)).Put("a", ((V)(1.8))).Put("b", ((V)(1.8))).Put("n", ((V)(10D))).Put("rings", Arr(Arr(((V)((-25.5))), ((V)(0D))), Arr(((V)((-25.4))), ((V)(0D))))).Put("col", ((V)("#d9b48a"))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((-32D))), Add(y_1633, ((V)(1.6))), z_1631, ((V)(1.6)), ((V)(0.5)), ((V)(1.4)), ((V)("#3a3230")), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((-29D))), Add(y_1633, ((V)(1.7))), Add(z_1631, ((V)(0.6))), ((V)(1D)), ((V)(0.4)), ((V)(1.2)), ((V)("#3a3230")), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
RM_1541 = Call(box_11, V.Undef, ((V)(27D)), ((V)(3D)), ((V)(26D)), ((V)(3.4)), ((V)(1.2)), ((V)(8D)), ((V)("#1d1e21")), Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V));
InvokeC(o_1533, "push", ref _ic[201], RM_1541);
Call(on_1534, V.Undef, RM_1541, Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis1643, int _argc1636, V i_1642, V _a1639, V _a1640, V _a1641, V[] _rest1637) => {
return Call(cyl_12, V.Undef, ((V)(27D)), ((V)(4.2)), ((V)((23.6 + (ToNum(i_1642) * 1.6)))), ((V)(0.5)), ((V)(0.2)), ((V)((Truthy(i_1642) ? "#9aa3a8" : "#d9483b"))), NewObj(2).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
return o_1533;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1651, int _argc1644, V c_1650, V _a1647, V _a1648, V _a1649, V[] _rest1645) => {
V k_1652 = default;
V @out_1653 = default;
V F_1654 = default;
V lg_1655 = default;
k_1652 = GetC(c_1650, "k", ref _ic[202]);
@out_1653 = NewObj(2).Put("defs", Call(RG_50, V.Undef, ((V)("q23sg")), ((V)("#ffb05a")), ((V)("#ff7a2a")), ((V)(0.5)))).Put("front", ((V)(""))).V;
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1663, int _argc1656, V i_1662, V _a1659, V _a1660, V _a1661, V[] _rest1657) => {
V a_1664 = default;
double b_1665 = 0;
a_1664 = InvokeC(c_1650, "p", ref _ic[203], ((V)(24.6)), ((V)(60D)), ((V)(6D)));
b_1665 = H1213(((-ToNum(i_1662)) * 1.3));
OpSet(@out_1653, "front", 0, ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(a_1664, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(a_1664, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1652)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1652)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(a_1664, 1D))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(a_1664, 1D)) - (18D * ToNum(k_1652))))))).End())), ((V)(3.9)), ((V)(b_1665)))).V(Call(an_37, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(a_1664, 0D))).S(";").V(Call(f1_23, V.Undef, Add(GetIdx(a_1664, 0D), ((V)((4D * ToNum(k_1652))))))).End())), ((V)(3.9)), ((V)(b_1665)))).V(Call(an_37, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1652)))))).S(";").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1652)))))).End())), ((V)(3.9)), ((V)(b_1665)))).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), ((V)(3.9)), ((V)(b_1665)))).S("</ellipse>").End())));
return default;
}, 1, "", true));
if (LtN(Call(face_59, V.Undef, c_1650, ((V)(0D)), ((V)(1D))), 0.05)) {
return @out_1653;
}
F_1654 = Call(fireIn_62, V.Undef, c_1650, ((V)("q23sw")), Arr(Arr(((V)((-14D))), ((V)(20D)), ((V)(16.3))), Arr(((V)(14D)), ((V)(20D)), ((V)(16.3))), Arr(((V)(14D)), ((V)(38D)), ((V)(16.3))), Arr(((V)((-14D))), ((V)(38D)), ((V)(16.3)))), Arr(Arr(((V)((-6D))), ((V)(22.4)), ((V)(12D)), ((V)(0.42))), Arr(((V)(0.5)), ((V)(22.4)), ((V)(12.6)), ((V)(0.5))), Arr(((V)(6.6)), ((V)(22.4)), ((V)(12D)), ((V)(0.42)))));
lg_1655 = InvokeC(c_1650, "p", ref _ic[204], ((V)(0D)), ((V)(21.4)), ((V)(16.3)));
OpSet(@out_1653, "defs", 0, GetC(F_1654, "defs", ref _ic[205]));
OpSet(@out_1653, "front", 0, ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#q23sw)\"><ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(lg_1655, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(lg_1655, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((13D * ToNum(k_1652)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((4.4 * ToNum(k_1652)))))).S("\" fill=\"url(#q23sg)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.75;1;0.6")), ((V)(2.2)))).S("</ellipse><rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(lg_1655, 0D)) - (10D * ToNum(k_1652))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(lg_1655, 1D)) - (2.2 * ToNum(k_1652))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((20D * ToNum(k_1652)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_1652)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1652)))))).S("\" fill=\"#4a2a18\"/>").V(GetC(F_1654, "g", ref _ic[206])).S("<path d=\"").V(Call(qd_61, V.Undef, c_1650, Arr(Arr(((V)((-12D))), ((V)(38D)), ((V)(16.3))), Arr(((V)((-6D))), ((V)(38D)), ((V)(16.3))), Arr(((V)((-14D))), ((V)(26D)), ((V)(16.3))), Arr(((V)((-14D))), ((V)(32D)), ((V)(16.3)))))).S("\" fill=\"#ffffff\" opacity=\"0.12\"/></g>").End())));
OpSet(@out_1653, "front", 0, Call(fxEll_35, V.Undef, c_1650, ((V)(0D)), ((V)(3.1)), ((V)(26D)), ((V)(14D)), ((V)("url(#q23sg)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.15;0.32;0.2;0.3;0.15")), ((V)(2.2)))));
return @out_1653;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "mantel23", Fn((V _arrowThis1673, int _argc1666, V S_1672, V _a1669, V _a1670, V _a1671, V[] _rest1667) => {
V PNT_1674 = default;
V PL2_1675 = default;
V SL_1676 = default;
V IRN_1677 = default;
double D_1678 = 0;
double ZF_1679 = 0;
PNT_1674 = ((V)("#f4f1ea"));
PL2_1675 = Call(mix_22, V.Undef, PNT_1674, ((V)("#ffffff")), ((V)(0.4)));
SL_1676 = ((V)("#2c2e33"));
IRN_1677 = ((V)("#26272b"));
D_1678 = 40D;
ZF_1679 = (D_1678 / 2D);
return NewObj(5).Put("w", ((V)(144D))).Put("d", ((V)(66D))).Put("glow", Fn((V _arrowThis1686, int _argc1680, V _a1682, V _a1683, V _a1684, V _a1685, V[] _rest1681) => {
return NewObj(2).Put("y", ((V)(18D))).Put("r", ((V)(72D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1693, int _argc1687, V _a1689, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
V o_1694 = default;
V on_1695 = default;
V PI2_1696 = default;
V SLT_1697 = default;
V ST_1698 = default;
V FR_1699 = default;
V FB_1700 = default;
V CR_1701 = default;
V SH5_1702 = default;
V LA_1703 = default;
V LB_1704 = default;
V LC_1705 = default;
V MP_1706 = default;
V RT_1707 = default;
V MF_1708 = default;
V VS_1709 = default;
V CL_1710 = default;
o_1694 = Arr();
on_1695 = Call(glue_48, V.Undef, o_1694);
InvokeC(o_1694, "push", ref _ic[207], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(140D)), ((V)(3D)), ((V)(52D)), ((V)("#18191c")), NewObj(3).Put("r", ((V)(0.8))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).V));
PI2_1696 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[208], Fn((V _arrowThis1718, int _argc1711, V sg_1717, V _a1714, V _a1715, V _a1716, V[] _rest1712) => {
return Call(box_11, V.Undef, ((V)((ToNum(sg_1717) * 51.5))), ((V)(3D)), ((V)(0D)), ((V)(27D)), ((V)(58D)), ((V)(D_1678)), PNT_1674, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
}, 1, "", true));
SLT_1697 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[209], Fn((V _arrowThis1726, int _argc1719, V sg_1725, V _a1722, V _a1723, V _a1724, V[] _rest1720) => {
return Call(box_11, V.Undef, ((V)((ToNum(sg_1725) * 34D))), ((V)(3D)), ((V)(0D)), ((V)(8D)), ((V)(50D)), ((V)(D_1678)), SL_1676, NewObj(2).Put("r", ((V)(0.2))).Put("mat", ((V)("cer"))).V);
}, 1, "", true));
ST_1698 = Call(box_11, V.Undef, ((V)(0D)), ((V)(53D)), ((V)(0D)), ((V)(76D)), ((V)(8D)), ((V)(D_1678)), SL_1676, NewObj(2).Put("r", ((V)(0.2))).Put("mat", ((V)("cer"))).V);
FR_1699 = Call(box_11, V.Undef, ((V)(0D)), ((V)(61D)), ((V)(0D)), ((V)(130D)), ((V)(25D)), ((V)(D_1678)), PNT_1674, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
InvokeC(InvokeC(PI2_1696, "concat", ref _ic[211], SLT_1697, Arr(ST_1698, FR_1699)), "forEach", ref _ic[212], Fn((V _arrowThis1734, int _argc1727, V s_1733, V _a1730, V _a1731, V _a1732, V[] _rest1728) => {
return InvokeC(o_1694, "push", ref _ic[210], s_1733);
}, 1, "", true));
FB_1700 = Call(box_11, V.Undef, ((V)(0D)), ((V)(3D)), ((V)((-18.5))), ((V)(60D)), ((V)(50D)), ((V)(3D)), ((V)("#5e3426")), NewObj(2).Put("r", ((V)(0.2))).Put("mat", ((V)("cer"))).V);
InvokeC(o_1694, "push", ref _ic[213], FB_1700);
Call(on_1695, V.Undef, FB_1700, InvokeC(InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(Call(rep_45, V.Undef, ((V)(8D)), Fn((V _arrowThis1742, int _argc1735, V r_1741, V _a1738, V _a1739, V _a1740, V[] _rest1736) => {
return Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis1750, int _argc1743, V kk_1749, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
double x0_1751 = 0;
double a_1752 = 0;
double b_1753 = 0;
x0_1751 = ((-30D) + ((ToNum(kk_1749) - ((ToNum(r_1741) % 2D) * 0.5)) * 10D));
a_1752 = Max((-29.8), (x0_1751 + 0.3));
b_1753 = Min(29.8, (x0_1751 + 9.7));
return (((b_1753 - a_1752) > 1D) ? Call(box_11, V.Undef, ((V)(((a_1752 + b_1753) / 2D))), ((V)(((3D + (ToNum(r_1741) * 6.25)) + 0.3))), ((V)((-16.98))), ((V)((b_1753 - a_1752))), ((V)(5.6)), ((V)(0.04)), GetIdx(Arr(((V)("#6a3a2a")), ((V)("#5a3022")), ((V)("#734232")), ((V)("#4e2a1e"))), (((ToNum(r_1741) * 3D) + (ToNum(kk_1749) * 5D)) % 4D)), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V) : V.Null);
return default;
}, 1, "", true));
}, 1, "", true))).V), "filter", ref _ic[214], G("Boolean")), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1695, V.Undef, FB_1700, InvokeC(Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis1777, int _argc1770, V r_1776, V _a1773, V _a1774, V _a1775, V[] _rest1771) => {
return Call(slabX_15, V.Undef, ((V)(0D)), ((V)((3D + (ToNum(Add(r_1776, ((V)(1D)))) * 6.25)))), ((V)((-16.95))), ((V)(59D)), ((V)(0.5)), ((V)(0.1)), ((V)("#2a1610")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), "concat", ref _ic[215], InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(Call(rep_45, V.Undef, ((V)(8D)), Fn((V _arrowThis1761, int _argc1754, V r_1760, V _a1757, V _a1758, V _a1759, V[] _rest1755) => {
return Call(rep_45, V.Undef, ((V)(5D)), Fn((V _arrowThis1769, int _argc1762, V kk_1768, V _a1765, V _a1766, V _a1767, V[] _rest1763) => {
return Call(box_11, V.Undef, ((V)(((-30D) + ((ToNum(Add(kk_1768, ((V)(1D)))) - ((ToNum(r_1760) % 2D) * 0.5)) * 10D)))), ((V)((3D + (ToNum(r_1760) * 6.25)))), ((V)((-16.95))), ((V)(0.5)), ((V)(6.25)), ((V)(0.1)), ((V)("#2a1610")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true));
}, 1, "", true))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1695, V.Undef, GetIdx(SLT_1697, 0D), Arr(Call(box_11, V.Undef, ((V)((-29.7))), ((V)(3D)), ((V)((-1D))), ((V)(0.6)), ((V)(50D)), ((V)((D_1678 - 6D))), ((V)("#3a2620")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(on_1695, V.Undef, GetIdx(SLT_1697, 1D), Arr(Call(box_11, V.Undef, ((V)(29.7)), ((V)(3D)), ((V)((-1D))), ((V)(0.6)), ((V)(50D)), ((V)((D_1678 - 6D))), ((V)("#3a2620")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))));
Call(on_1695, V.Undef, GetIdx(SLT_1697, 0D), Arr(Call(box_11, V.Undef, ((V)((-30.4))), ((V)(3D)), ((V)((ZF_1679 + 0.2))), ((V)(1.2)), ((V)(50.6)), ((V)(0.4)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1695, V.Undef, GetIdx(SLT_1697, 1D), Arr(Call(box_11, V.Undef, ((V)(30.4)), ((V)(3D)), ((V)((ZF_1679 + 0.2))), ((V)(1.2)), ((V)(50.6)), ((V)(0.4)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1695, V.Undef, ST_1698, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(52.4)), ((V)((ZF_1679 + 0.2))), ((V)(62D)), ((V)(1.2)), ((V)(0.4)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1695, V.Undef, FB_1700, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[216], Fn((V _arrowThis1785, int _argc1778, V i_1784, V _a1781, V _a1782, V _a1783, V[] _rest1779) => {
return Call(box_11, V.Undef, ((V)(0D)), ((V)((46D - (ToNum(i_1784) * 3D)))), ((V)((-16.9))), ((V)((56D - (ToNum(i_1784) * 10D)))), ((V)((7D + (ToNum(i_1784) * 3D)))), ((V)(0.05)), ((V)("#0a0605")), NewObj(3).Put("r", ((V)(3D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.28))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[217], Fn((V _arrowThis1794, int _argc1786, V sg_1792, V i_1793, V _a1790, V _a1791, V[] _rest1787) => {
double x_1795 = 0;
V PIL_1796 = default;
x_1795 = (ToNum(sg_1792) * 51.5);
PIL_1796 = CallT(on_1695, V.Undef, GetK(PI2_1696, i_1793), Arr(Call(box_11, V.Undef, ((V)(x_1795)), ((V)(3D)), ((V)((ZF_1679 + 0.9))), ((V)(18D)), ((V)(52D)), ((V)(1.8)), PNT_1674, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1695, V.Undef, PIL_1796, Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis1804, int _argc1797, V kk_1803, V _a1800, V _a1801, V _a1802, V[] _rest1798) => {
return Call(cyl_12, V.Undef, ((V)((x_1795 + ((ToNum(kk_1803) - 1.5) * 3.6)))), ((V)(11D)), ((V)((ZF_1679 + 1.8))), ((V)(0.8)), ((V)(42D)), Call(shade_21, V.Undef, PNT_1674, ((V)(0.84))), NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1695, V.Undef, GetK(PI2_1696, i_1793), Arr(Call(box_11, V.Undef, ((V)(x_1795)), ((V)(3D)), ((V)((ZF_1679 + 1.1))), ((V)(21D)), ((V)(6D)), ((V)(2.2)), PL2_1675, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_11, V.Undef, ((V)(x_1795)), ((V)(55D)), ((V)((ZF_1679 + 1.1))), ((V)(21D)), ((V)(6D)), ((V)(2.2)), PL2_1675, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(slabX_15, V.Undef, ((V)(x_1795)), ((V)(5.8)), ((V)((ZF_1679 + 2.35))), ((V)(20D)), ((V)(0.3)), ((V)(0.1)), Call(shade_21, V.Undef, PNT_1674, ((V)(0.8))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)((x_1795 - 8D))), ((V)(58D)), ((V)((ZF_1679 + 3.3))), ((V)(1.6)), ((V)(0.6)), PL2_1675, NewObj(1).Put("n", ((V)(12D))).V), Call(disc_17, V.Undef, ((V)((x_1795 + 8D))), ((V)(58D)), ((V)((ZF_1679 + 3.3))), ((V)(1.6)), ((V)(0.6)), PL2_1675, NewObj(1).Put("n", ((V)(12D))).V), Call(disc_17, V.Undef, ((V)((x_1795 - 8D))), ((V)(58D)), ((V)((ZF_1679 + 3.9))), ((V)(0.7)), ((V)(0.2)), Call(shade_21, V.Undef, PNT_1674, ((V)(0.8))), NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)((x_1795 + 8D))), ((V)(58D)), ((V)((ZF_1679 + 3.9))), ((V)(0.7)), ((V)(0.2)), Call(shade_21, V.Undef, PNT_1674, ((V)(0.8))), NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V)));
Call(on_1695, V.Undef, FR_1699, Arr(Call(box_11, V.Undef, ((V)(x_1795)), ((V)(61D)), ((V)((ZF_1679 + 1D))), ((V)(21D)), ((V)(25D)), ((V)(2D)), PNT_1674, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(disc_17, V.Undef, ((V)(x_1795)), ((V)(73.5)), ((V)((ZF_1679 + 2D))), ((V)(4.5)), ((V)(1D)), PL2_1675, NewObj(1).Put("n", ((V)(16D))).V), Call(disc_17, V.Undef, ((V)(x_1795)), ((V)(73.5)), ((V)((ZF_1679 + 3D))), ((V)(1.8)), ((V)(0.6)), Call(shade_21, V.Undef, PNT_1674, ((V)(0.9))), NewObj(2).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).V)));
return default;
}, 2, "", true));
Call(on_1695, V.Undef, FR_1699, Arr(Call(disc_17, V.Undef, ((V)(0D)), ((V)(73.5)), ((V)(ZF_1679)), ((V)(18D)), ((V)(0.9)), PL2_1675, NewObj(3).Put("a", ((V)(20D))).Put("b", ((V)(7.5))).Put("n", ((V)(28D))).V), Call(disc_17, V.Undef, ((V)(0D)), ((V)(73.5)), ((V)((ZF_1679 + 0.9))), ((V)(15D)), ((V)(0.3)), Call(shade_21, V.Undef, PNT_1674, ((V)(0.93))), NewObj(4).Put("a", ((V)(15D))).Put("b", ((V)(4.6))).Put("n", ((V)(24D))).Put("noOut", ((V)(1D))).V)));
CR_1701 = Call(box_11, V.Undef, ((V)(0D)), ((V)(86D)), ((V)(1D)), ((V)(134D)), ((V)(2D)), ((V)((D_1678 + 2D))), PNT_1674, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
InvokeC(o_1694, "push", ref _ic[218], CR_1701);
Call(on_1695, V.Undef, CR_1701, Call(rep_45, V.Undef, ((V)(26D)), Fn((V _arrowThis1812, int _argc1805, V i_1811, V _a1808, V _a1809, V _a1810, V[] _rest1806) => {
return Call(box_11, V.Undef, ((V)(((-62.5) + (ToNum(i_1811) * 5D)))), ((V)(86.2)), ((V)(22.3)), ((V)(2.6)), ((V)(1.6)), ((V)(0.6)), PL2_1675, NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
SH5_1702 = Call(box_11, V.Undef, ((V)(0D)), ((V)(88D)), ((V)(2D)), ((V)(140D)), ((V)(4D)), ((V)((D_1678 + 6D))), PL2_1675, Call(PL_42, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V));
InvokeC(o_1694, "push", ref _ic[219], SH5_1702);
Call(on_1695, V.Undef, SH5_1702, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(89.2)), ((V)(25.05)), ((V)(139D)), ((V)(0.3)), ((V)(0.1)), Call(shade_21, V.Undef, PNT_1674, ((V)(0.82))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(slabX_15, V.Undef, ((V)(0D)), ((V)(90.8)), ((V)(25.05)), ((V)(139D)), ((V)(0.25)), ((V)(0.1)), ((V)("#ffffff")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_1694, "push", ref _ic[220], Call(box_11, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(32D)), ((V)(0.4)), ((V)(18D)), ((V)("#ff7a2a")), Call(em_44, V.Undef, NewObj(2).Put("op", ((V)(0.55))).Put("r", ((V)(2D))).V)));
InvokeC(Arr(((V)((-18D))), ((V)(18D))), "forEach", ref _ic[224], Fn((V _arrowThis1820, int _argc1813, V x_1819, V _a1816, V _a1817, V _a1818, V[] _rest1814) => {
InvokeC(o_1694, "push", ref _ic[221], Call(rod_33, V.Undef, Arr(x_1819, ((V)(6D)), ((V)((-11D)))), Arr(x_1819, ((V)(6D)), ((V)(11D))), ((V)(0.8)), IRN_1677, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
InvokeC(Arr(((V)((-10D))), ((V)(10D))), "forEach", ref _ic[223], Fn((V _arrowThis1828, int _argc1821, V z_1827, V _a1824, V _a1825, V _a1826, V[] _rest1822) => {
return InvokeC(o_1694, "push", ref _ic[222], Call(rod_33, V.Undef, Arr(x_1819, ((V)(3D)), z_1827), Arr(x_1819, ((V)(5.2)), z_1827), ((V)(0.7)), IRN_1677, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-8D))), ((V)(8D))), "forEach", ref _ic[226], Fn((V _arrowThis1836, int _argc1829, V z_1835, V _a1832, V _a1833, V _a1834, V[] _rest1830) => {
return InvokeC(o_1694, "push", ref _ic[225], Call(rod_33, V.Undef, Arr(((V)((-20D))), ((V)(7.6)), z_1835), Arr(((V)(20D)), ((V)(7.6)), z_1835), ((V)(0.8)), IRN_1677, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 1, "", true));
LA_1703 = Call(rod_33, V.Undef, Arr(((V)((-20D))), ((V)(11D)), ((V)(6D))), Arr(((V)(20D)), ((V)(11D)), ((V)(6D))), ((V)(2.6)), ((V)("#6a5442")), NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("cer"))).V);
LB_1704 = Call(rod_33, V.Undef, Arr(((V)((-18D))), ((V)(11.2)), ((V)((-6D)))), Arr(((V)(19D)), ((V)(11.6)), ((V)((-6D)))), ((V)(2.8)), ((V)("#5e4a3a")), NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("cer"))).V);
LC_1705 = Call(rod_33, V.Undef, Arr(((V)((-12D))), ((V)(16.6)), ((V)((-4D)))), Arr(((V)(14D)), ((V)(16D)), ((V)(3D))), ((V)(2.2)), ((V)("#725a46")), NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("cer"))).V);
InvokeC(o_1694, "push", ref _ic[227], LA_1703, LB_1704, LC_1705);
Call(on_1695, V.Undef, LA_1703, Arr(Call(solid_20, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(6D)), ((V)(11D)))).Put("a", ((V)(2.2))).Put("b", ((V)(2.2))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)(20D)), ((V)(0D))), Arr(((V)(20.15)), ((V)(0D))))).Put("col", ((V)("#2a1a12"))).Put("noOut", ((V)(1D))).V), Call(ball_13, V.Undef, ((V)((-6D))), ((V)(13.3)), ((V)(7.4)), ((V)(1.8)), ((V)("#ff8a3a")), Call(em_44, V.Undef, NewObj(3).Put("sy", ((V)(0.4))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)), Call(ball_13, V.Undef, ((V)(8D)), ((V)(13.2)), ((V)(7.6)), ((V)(1.4)), ((V)("#ff8a3a")), Call(em_44, V.Undef, NewObj(3).Put("sy", ((V)(0.4))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V))));
MP_1706 = Arr(((V)(0D)), ((V)(92D)), ((V)((-16D))));
RT_1707 = Call(rotF_32, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.06))));
MF_1708 = Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)(0D)), ((V)(92D)), ((V)((-17D))), ((V)(46D)), ((V)(40D)), ((V)(2D)), ((V)("#c9a04a")), Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.06))), MP_1706);
InvokeC(o_1694, "push", ref _ic[228], MF_1708);
Call(on_1695, V.Undef, MF_1708, Arr(Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)(0D)), ((V)(95D)), ((V)((-15.95))), ((V)(40D)), ((V)(34D)), ((V)(0.1)), ((V)("#cfe3ea")), NewObj(3).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).Put("shine", ((V)(1D))).V), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.06))), MP_1706)), Call(RT_1707, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))));
InvokeC(Arr(((V)((-54D))), ((V)(54D))), "forEach", ref _ic[229], Fn((V _arrowThis1844, int _argc1837, V x_1843, V _a1840, V _a1841, V _a1842, V[] _rest1838) => {
Invoke(o_1694, "push", Call(cyl_12, V.Undef, x_1843, ((V)(92D)), ((V)(6D)), ((V)(3.4)), ((V)(1.4)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_12, V.Undef, x_1843, ((V)(93.4)), ((V)(6D)), ((V)(1.2)), ((V)(10D)), BR_29, Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.8))))).V)), Call(cyl_12, V.Undef, x_1843, ((V)(103.4)), ((V)(6D)), ((V)(2.2)), ((V)(1.6)), BR_29, Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_12, V.Undef, x_1843, ((V)(105D)), ((V)(6D)), ((V)(1.4)), ((V)(12D)), ((V)("#f8f2e4")), NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("cer"))).V), Call(rod_33, V.Undef, Arr(x_1843, ((V)(117D)), ((V)(6D))), Arr(x_1843, ((V)(118.2)), ((V)(6D))), ((V)(0.18)), ((V)("#2a2020")), NewObj(1).Put("n", ((V)(4D))).V));
return default;
}, 1, "", true));
VS_1709 = Call(cyl_12, V.Undef, ((V)((-32D))), ((V)(92D)), ((V)(4D)), ((V)(4D)), ((V)(12D)), ((V)("#e9e4da")), NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.7))))).V);
InvokeC(o_1694, "push", ref _ic[230], VS_1709);
Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis1852, int _argc1845, V i_1851, V _a1848, V _a1849, V _a1850, V[] _rest1846) => {
double a_1853 = 0;
V tp_1854 = default;
a_1853 = ((-0.6) + (ToNum(i_1851) * 0.4));
tp_1854 = Arr(((V)(((-32D) + (FdLibm.Sin(a_1853) * 9D)))), ((V)((116D + ((ToNum(i_1851) % 2D) * 3D)))), ((V)((4D + (NumTruthy((ToNum(i_1851) % 2D)) ? 2D : (-2D))))));
Call(on_1695, V.Undef, VS_1709, Arr(Call(rod_33, V.Undef, Arr(((V)((-32D))), ((V)(103D)), ((V)(4D))), tp_1854, ((V)(0.3)), ((V)("#6a7a5a")), NewObj(1).Put("n", ((V)(4D))).V)));
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1862, int _argc1855, V j_1861, V _a1858, V _a1859, V _a1860, V[] _rest1856) => {
double t_1863 = 0;
t_1863 = (0.45 + (ToNum(j_1861) * 0.25));
Call(on_1695, V.Undef, VS_1709, Arr(Call(ball_13, V.Undef, ((V)((((-32D) + (ToNum(Add(GetIdx(tp_1854, 0D), ((V)(32D)))) * t_1863)) + (NumTruthy((ToNum(j_1861) % 2D)) ? 1.4 : (-1.4))))), ((V)((103D + ((ToNum(GetIdx(tp_1854, 1D)) - 103D) * t_1863)))), ((V)((4D + ((ToNum(GetIdx(tp_1854, 2D)) - 4D) * t_1863)))), ((V)(1.3)), ((V)("#9fb5a0")), NewObj(3).Put("sz", ((V)(0.35))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)("#2b3f7a")), ((V)(20D)), ((V)(2.8))), Arr(((V)("#e9dfcc")), ((V)(18D)), ((V)(2.4)))), "reduce", ref _ic[233], Fn((V _arrowThis1878, int _argc1864, V yy_1870, V _a1867, V _a1868, V _a1869, V[] _rest1865) => {
V col_1873 = default;
V w_1875 = default;
V h_1877 = default;
{ V _t1871 = ListOf(_a1867);
{ V _t1872 = GetIdx(_t1871, 0D);
col_1873 = _t1872; }
{ V _t1874 = GetIdx(_t1871, 1D);
w_1875 = _t1874; }
{ V _t1876 = GetIdx(_t1871, 2D);
h_1877 = _t1876; }
}
InvokeC(Call(book_53, V.Undef, ((V)(32D)), yy_1870, ((V)(6D)), w_1875, h_1877, ((V)(13D)), col_1873, ((V)(0.05))), "forEach", ref _ic[232], Fn((V _arrowThis1886, int _argc1879, V s_1885, V _a1882, V _a1883, V _a1884, V[] _rest1880) => {
return InvokeC(o_1694, "push", ref _ic[231], s_1885);
}, 1, "", true));
return Add(yy_1870, h_1877);
return default;
}, 2, "", true), ((V)(92D)));
CL_1710 = Call(box_11, V.Undef, ((V)(32D)), ((V)(97.2)), ((V)(6D)), ((V)(6D)), ((V)(7D)), ((V)(4D)), BR_29, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V));
InvokeC(o_1694, "push", ref _ic[234], CL_1710);
Call(on_1695, V.Undef, CL_1710, Arr(Call(disc_17, V.Undef, ((V)(32D)), ((V)(101.2)), ((V)(8.05)), ((V)(2.2)), ((V)(0.1)), ((V)("#f6f0e2")), NewObj(2).Put("n", ((V)(14D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_1694;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1894, int _argc1887, V c_1893, V _a1890, V _a1891, V _a1892, V[] _rest1888) => {
V @out_1895 = default;
V k_1896 = default;
V F_1897 = default;
V ib_1898 = default;
JsStrBuf g_1899 = null;
V RT_1900 = default;
V MO_1901 = default;
@out_1895 = NewObj(2).Put("defs", ((V)(""))).Put("front", ((V)(""))).V;
k_1896 = GetC(c_1893, "k", ref _ic[235]);
if (LtN(Call(face_59, V.Undef, c_1893, ((V)(0D)), ((V)(1D))), 0.05)) {
return @out_1895;
}
F_1897 = Call(fireIn_62, V.Undef, c_1893, ((V)("q23mf")), Arr(Arr(((V)((-30D))), ((V)(3D)), ((V)(ZF_1679))), Arr(((V)(30D)), ((V)(3D)), ((V)(ZF_1679))), Arr(((V)(30D)), ((V)(53D)), ((V)(ZF_1679))), Arr(((V)((-30D))), ((V)(53D)), ((V)(ZF_1679)))), Arr(Arr(((V)((-12D))), ((V)(12.6)), ((V)(6D)), ((V)(0.7))), Arr(((V)(0D)), ((V)(13.6)), ((V)(4D)), ((V)(0.85))), Arr(((V)(12D)), ((V)(12.6)), ((V)(6D)), ((V)(0.7))), Arr(((V)((-5D))), ((V)(18D)), ((V)((-3D))), ((V)(0.6))), Arr(((V)(6D)), ((V)(18D)), ((V)((-2D))), ((V)(0.62)))));
ib_1898 = InvokeC(c_1893, "p", ref _ic[236], ((V)(0D)), ((V)(18D)), ((V)((-4D))));
g_1899 = new JsStrBuf(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(ib_1898, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(ib_1898, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((30D * ToNum(k_1896)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((22D * ToNum(k_1896)))))).S("\" fill=\"url(#q23mi)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.5;0.85;0.6;0.8;0.5")), ((V)(2.4)))).S("</ellipse>").End());
InvokeC(Arr(Arr(((V)((-12D))), ((V)(6D))), Arr(((V)(0D)), ((V)(5D))), Arr(((V)(12D)), ((V)(6D)))), "forEach", ref _ic[238], Fn((V _arrowThis1914, int _argc1902, V _a1904, V i_1908, V _a1906, V _a1907, V[] _rest1903) => {
V q_1915 = default;
V x_1911 = default;
V z_1913 = default;
{ V _t1909 = ListOf(_a1904);
{ V _t1910 = GetIdx(_t1909, 0D);
x_1911 = _t1910; }
{ V _t1912 = GetIdx(_t1909, 1D);
z_1913 = _t1912; }
}
q_1915 = InvokeC(c_1893, "p", ref _ic[237], x_1911, ((V)(10.6)), Add(z_1913, ((V)(2.4))));
g_1899.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_1915, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_1915, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1896)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_1896)))))).S("\" fill=\"#5aa8ff\" opacity=\"0.6\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.35;0.75;0.45;0.7;0.35")), ((V)(H1213((1.1 + (ToNum(i_1908) * 0.2))))), ((V)(H1213(((-ToNum(i_1908)) * 0.3)))))).S("</ellipse>");
return default;
}, 2, "", true));
OpSet(@out_1895, "defs", 0, ((V)(JsStrBuf.Begin().V(Add(Add(GetC(F_1897, "defs", ref _ic[239]), Call(RG_50, V.Undef, ((V)("q23mi")), ((V)("#ffb05a")), ((V)("#ff6a2a")), ((V)(0.45)))), Call(RG_50, V.Undef, ((V)("q23mc")), ((V)("#fff3b0")), ((V)("#ffb347")), ((V)(0.8))))).S("<pattern id=\"q23mm\" width=\"2\" height=\"2\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0L2 2M2 0L0 2\" stroke=\"#1d1e21\" stroke-width=\"0.25\"/></pattern>").End())));
OpSet(@out_1895, "front", 0, ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#q23mf)\">").S(g_1899.Str).V(GetC(F_1897, "g", ref _ic[240])).S("</g>").End())));
InvokeC(Arr(((V)((-54D))), ((V)(54D))), "forEach", ref _ic[242], Fn((V _arrowThis1924, int _argc1916, V x_1922, V i_1923, V _a1920, V _a1921, V[] _rest1917) => {
V q_1925 = default;
q_1925 = InvokeC(c_1893, "p", ref _ic[241], x_1922, ((V)(120.2)), ((V)(6D)));
OpSet(@out_1895, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_57, V.Undef, q_1925)).S(") scale(").V(Call(f1_23, V.Undef, k_1896)).S(")\"><ellipse cy=\"-1.2\" rx=\"3.2\" ry=\"3.8\" fill=\"url(#q23mc)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.5;0.75;0.4")), ((V)(1.5)), ((V)(H1213(((-ToNum(i_1923)) * 0.5)))))).S("</ellipse><path d=\"M0 -3.4Q1.5 -1 0.4 0.6Q-1.3 0 0 -3.4Z\" fill=\"#ffcf4a\" stroke=\"#ff8a2a\" stroke-width=\"0.2\"><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;7;-5;4;0\" dur=\"1.4s\" begin=\"").N(H1213(((-ToNum(i_1923)) * 0.4))).S("s\" repeatCount=\"indefinite\"/></path></g>").End())));
return default;
}, 2, "", true));
RT_1900 = Call(rotF_32, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.06))));
MO_1901 = Call(rp_49, V.Undef, RT_1900, Arr(((V)(0D)), ((V)(92D)), ((V)((-16D)))), Arr(((V)((-20D))), ((V)(129D)), ((V)((-15.85)))));
OpSet(@out_1895, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_36, V.Undef, GetC(c_1893, "p", ref _ic[243]), MO_1901, Call(RT_1900, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))), Call(RT_1900, V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))))).S("\"><clipPath id=\"q23mr\"><rect width=\"40\" height=\"34\" rx=\"0.4\"/></clipPath><g clip-path=\"url(#q23mr)\"><rect x=\"-30\" width=\"14\" height=\"34\" fill=\"#ffffff\" opacity=\"0.35\" transform=\"skewX(-20)\">").V(Call(an_37, V.Undef, ((V)("x")), ((V)("-30;70;70")), ((V)(11D)))).S("</rect></g></g>").End())));
if (GtN(Call(face_59, V.Undef, c_1893, ((V)(0D)), ((V)(1D))), 0.3)) {
OpSet(@out_1895, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_36, V.Undef, GetC(c_1893, "p", ref _ic[244]), Arr(((V)((-30D))), ((V)(34D)), ((V)(27D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\"><path d=\"M0 31V6Q30 -3 60 6V31Z\" fill=\"url(#q23mm)\" stroke=\"#b8862e\" stroke-width=\"1.2\"/><path d=\"M0 31V6Q30 -3 60 6V31Z\" fill=\"#000000\" opacity=\"0.12\"/><path d=\"M-1 31H4M56 31H61\" stroke=\"#b8862e\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><circle cx=\"30\" cy=\"0.6\" r=\"1.4\" fill=\"#d4a548\"/></g>").End())));
}
return @out_1895;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "susp23", Fn((V _arrowThis1933, int _argc1926, V S_1932, V _a1929, V _a1930, V _a1931, V[] _rest1927) => {
V BK_1934 = default;
double OY_1935 = 0;
double OA_1936 = 0;
double OB_1937 = 0;
double OZ_1938 = 0;
BK_1934 = ((V)("#2a2b2e"));
OY_1935 = 42D;
OA_1936 = 14D;
OB_1937 = 10D;
OZ_1938 = 28.95;
return NewObj(5).Put("w", ((V)(132D))).Put("d", ((V)(84D))).Put("glow", Fn((V _arrowThis1945, int _argc1939, V _a1941, V _a1942, V _a1943, V _a1944, V[] _rest1940) => {
return NewObj(2).Put("y", ((V)(34D))).Put("r", ((V)(74D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1952, int _argc1946, V _a1948, V _a1949, V _a1950, V _a1951, V[] _rest1947) => {
V o_1953 = default;
V on_1954 = default;
V PLT_1955 = default;
V BW_1956 = default;
V ST_1957 = default;
o_1953 = Arr();
on_1954 = Call(glue_48, V.Undef, o_1953);
PLT_1955 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(34D)), ((V)(2.4)), ((V)("#3a3c40")), NewObj(3).Put("n", ((V)(32D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.98))), Arr(((V)(2.4)), ((V)(0D)), ((V)(1D))))).V);
InvokeC(o_1953, "push", ref _ic[245], PLT_1955);
Call(on_1954, V.Undef, PLT_1955, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(30D)), ((V)(0.3)), ((V)("#55585e")), NewObj(3).Put("n", ((V)(30D))).Put("mat", ((V)("cer"))).Put("noOut", ((V)(1D))).V), Call(band_46, V.Undef, ((V)(0D)), ((V)(0.6)), ((V)(0D)), ((V)(34.05)), ((V)(1.2)), ((V)("#8a8f96")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(30D))).V))));
BW_1956 = InvokeC(GetC(RD_8, "H16", ref _ic[246]), "loft", ref _ic[247], Arr(Arr(((V)(22D)), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(6D))), Arr(((V)(24D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(14D))), Arr(((V)(28D)), ((V)(0D)), ((V)(0D)), ((V)(21D)), ((V)(21D))), Arr(((V)(34D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(26D))), Arr(((V)(42D)), ((V)(0D)), ((V)(0D)), ((V)(27D)), ((V)(27D))), Arr(((V)(50D)), ((V)(0D)), ((V)(0D)), ((V)(25D)), ((V)(25D))), Arr(((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(20D))), Arr(((V)(64D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(14D))), Arr(((V)(68D)), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(8D)))), BK_1934, NewObj(3).Put("n", ((V)(32D))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V);
InvokeC(o_1953, "push", ref _ic[248], BW_1956);
Call(on_1954, V.Undef, BW_1956, Arr(Call(band_46, V.Undef, ((V)(0D)), ((V)(30.6)), ((V)(0D)), ((V)(23.9)), ((V)(0.5)), ((V)("#3e4046")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(30D))).V)), Call(band_46, V.Undef, ((V)(0D)), ((V)(53.5)), ((V)(0D)), ((V)(23.4)), ((V)(0.5)), ((V)("#3e4046")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(30D))).V))));
Call(on_1954, V.Undef, PLT_1955, Call(rep_45, V.Undef, ((V)(16D)), Fn((V _arrowThis1965, int _argc1958, V i_1964, V _a1961, V _a1962, V _a1963, V[] _rest1959) => {
double a_1966 = 0;
a_1966 = (((ToNum(i_1964) / 16D) * 2D) * PI_26);
return Call(ball_13, V.Undef, ((V)((FdLibm.Cos(a_1966) * 32.4))), ((V)(2.45)), ((V)((FdLibm.Sin(a_1966) * 32.4))), ((V)(0.6)), ((V)("#8a8f96")), Call(M__40, V.Undef, NewObj(4).Put("sy", ((V)(0.4))).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true)));
ST_1957 = CallT(on_1954, V.Undef, BW_1956, Arr(Call(solid_20, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(OY_1935)))).Put("a", ((V)(15.5))).Put("b", ((V)(11.5))).Put("n", ((V)(28D))).Put("rings", Arr(Arr(((V)(18D)), ((V)(0D))), Arr(((V)(28D)), ((V)(0D))))).Put("col", BK_1934).Put("mat", ((V)("metal"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1954, V.Undef, ST_1957, Arr(Call(solid_20, V.Undef, NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(OY_1935)))).Put("a", ((V)(16.4))).Put("b", ((V)(12.4))).Put("n", ((V)(28D))).Put("rings", Arr(Arr(((V)(27.6)), ((V)(0D))), Arr(((V)(28.8)), ((V)(0D))))).Put("col", ((V)("#3a3b40"))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)(0D)), ((V)(OY_1935)), ((V)(28.8)), ((V)(OA_1936)), ((V)(0.15)), ((V)("#120d0a")), NewObj(4).Put("a", ((V)(OA_1936))).Put("b", ((V)(OB_1937))).Put("n", ((V)(28D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_1953, "push", ref _ic[249], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(68D)), ((V)(0D)), ((V)(5.4)), ((V)(118D)), BK_1934, Call(M__40, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(186D)), ((V)(0D)), ((V)(9D)), ((V)(4D)), ((V)("#3a3b40")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
Call(on_1954, V.Undef, GetIdx(o_1953, (ToNum(GetC(o_1953, "length", ref _ic[250])) - 2D)), Arr(Call(band_46, V.Undef, ((V)(0D)), ((V)(92D)), ((V)(0D)), ((V)(5.45)), ((V)(1D)), ((V)("#3a3b40")), Call(M__40, V.Undef, NewObj(1).Put("n", ((V)(16D))).V))));
InvokeC(Arr(((V)((-12D))), ((V)(10D))), "forEach", ref _ic[252], Fn((V _arrowThis1974, int _argc1967, V z_1973, V _a1970, V _a1971, V _a1972, V[] _rest1968) => {
return InvokeC(o_1953, "push", ref _ic[251], Call(box_11, V.Undef, ((V)(50D)), ((V)(0D)), z_1973, ((V)(26.4)), ((V)(1.2)), ((V)(1.4)), BK_1934, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
InvokeC(Arr(((V)(37.4)), ((V)(62.6))), "forEach", ref _ic[255], Fn((V _arrowThis1982, int _argc1975, V x_1981, V _a1978, V _a1979, V _a1980, V[] _rest1976) => {
return InvokeC(Arr(((V)((-12D))), ((V)(10D))), "forEach", ref _ic[254], Fn((V _arrowThis1990, int _argc1983, V z_1989, V _a1986, V _a1987, V _a1988, V[] _rest1984) => {
return InvokeC(o_1953, "push", ref _ic[253], Call(box_11, V.Undef, x_1981, ((V)(1.2)), z_1989, ((V)(1.2)), ((V)(15D)), ((V)(1.4)), BK_1934, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(42.4)), ((V)(5D))), Arr(((V)(50D)), ((V)(5D))), Arr(((V)(57.6)), ((V)(5D))), Arr(((V)(46.2)), ((V)(11.58))), Arr(((V)(53.8)), ((V)(11.58))), Arr(((V)(50D)), ((V)(18.16)))), "forEach", ref _ic[257], Fn((V _arrowThis2003, int _argc1991, V _a1993, V i_1997, V _a1995, V _a1996, V[] _rest1992) => {
V LG_2004 = default;
V x_2000 = default;
V y_2002 = default;
{ V _t1998 = ListOf(_a1993);
{ V _t1999 = GetIdx(_t1998, 0D);
x_2000 = _t1999; }
{ V _t2001 = GetIdx(_t1998, 1D);
y_2002 = _t2001; }
}
LG_2004 = Call(solid_20, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(x_2000, y_2002)).Put("a", ((V)(3.8))).Put("b", ((V)(3.6))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)((-13D))), ((V)(0D))), Arr(((V)(11D)), ((V)(0D))))).Put("col", ((V)((NumTruthy((ToNum(i_1997) % 2D)) ? "#7a5234" : "#8a5a34")))).Put("mat", ((V)("wood"))).V);
InvokeC(o_1953, "push", ref _ic[256], LG_2004);
Call(on_1954, V.Undef, LG_2004, Arr(Call(disc_17, V.Undef, x_2000, y_2002, ((V)(11D)), ((V)(3.2)), ((V)(0.3)), ((V)("#d9b48a")), Call(W__39, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V)), Call(disc_17, V.Undef, x_2000, y_2002, ((V)(11.3)), ((V)(1.8)), ((V)(0.08)), ((V)("#b88a5a")), NewObj(2).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).V), Call(disc_17, V.Undef, x_2000, y_2002, ((V)(11.38)), ((V)(0.6)), ((V)(0.06)), ((V)("#8a5a34")), NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 2, "", true));
return o_1953;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis2012, int _argc2005, V c_2011, V _a2008, V _a2009, V _a2010, V[] _rest2006) => {
V k_2013 = default;
V @out_2014 = default;
V EP_2015 = default;
V q_2016 = default;
V F_2017 = default;
V hc_2018 = default;
k_2013 = GetC(c_2011, "k", ref _ic[258]);
@out_2014 = NewObj(2).Put("defs", Add(Call(RG_50, V.Undef, ((V)("q23sh")), ((V)("#ffcf6a")), ((V)("#ff7a22")), ((V)(0.95))), Call(RG_50, V.Undef, ((V)("q23sp")), ((V)("#ffb05a")), ((V)("#ff7a2a")), ((V)(0.45))))).Put("front", ((V)(""))).V;
OpSet(@out_2014, "front", 0, Call(fxEll_35, V.Undef, c_2011, ((V)(0D)), ((V)(2.8)), ((V)(14D)), ((V)(20D)), ((V)("url(#q23sp)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.5;0.75;0.4")), ((V)(1.8)))));
if (LtN(Call(face_59, V.Undef, c_2011, ((V)(0D)), ((V)(1D))), 0.05)) {
return @out_2014;
}
EP_2015 = Call(rep_45, V.Undef, ((V)(28D)), FnTup((V _arrowThis2026, int _argc2019, V i_2025, V _a2022, V _a2023, V _a2024, V[] _rest2020) => {
double t_2027 = 0;
t_2027 = (((ToNum(i_2025) / 28D) * 2D) * PI_26);
return new Tup(((V)((FdLibm.Cos(t_2027) * OA_1936))), ((V)((OY_1935 + (FdLibm.Sin(t_2027) * OB_1937)))), ((V)(OZ_1938)));
return default;
}, 1, "", true));
q_2016 = InvokeC(c_2011, "p", ref _ic[259], ((V)(0D)), ((V)((OY_1935 - 6D))), ((V)(24D)));
F_2017 = InvokeC(GetC(RD_8, "H", ref _ic[260]), "fire", ref _ic[261], c_2011, Arr(Arr(((V)((-3.4))), ((V)((OY_1935 - 6.4))), ((V)(23D)), ((V)(0.5))), Arr(((V)(3.6)), ((V)((OY_1935 - 6D))), ((V)(23.4)), ((V)(0.44)))));
OpSet(@out_2014, "defs", 0, ((V)(JsStrBuf.Begin().S("<clipPath id=\"q23so\"><path d=\"").V(Call(qd_61, V.Undef, c_2011, EP_2015)).S("\"/></clipPath>").V(Call(RG_50, V.Undef, ((V)("q23ht2")), ((V)("#c98a4a")), ((V)("#6a4a8a")), ((V)(0.4)))).End())));
hc_2018 = InvokeC(c_2011, "p", ref _ic[262], ((V)(0D)), ((V)(OY_1935)), ((V)(29D)));
Set(@out_2014, "front", ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(hc_2018, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(hc_2018, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((24D * ToNum(k_2013)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((19D * ToNum(k_2013)))))).S("\" fill=\"url(#q23ht2)\" opacity=\"0.55\"/>").V(GetC(@out_2014, "front", ref _ic[263])).End())));
OpSet(@out_2014, "front", 0, ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#q23so)\"><ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_2016, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_2016, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((13D * ToNum(k_2013)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(k_2013)))))).S("\" fill=\"url(#q23sh)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.75;0.95;0.6")), ((V)(1.8)))).S("</ellipse><ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_2016, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetIdx(q_2016, 1D), ((V)((2.6 * ToNum(k_2013))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((11D * ToNum(k_2013)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_2013)))))).S("\" fill=\"#8a8580\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_2016, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetIdx(q_2016, 1D), ((V)((2D * ToNum(k_2013))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(k_2013)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_2013)))))).S("\" fill=\"#ff7a2a\" opacity=\"0.6\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.3;0.7;0.4")), ((V)(1.3)))).S("</ellipse>").S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_2016, 0D)) - (9D * ToNum(k_2013))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_2016, 1D)) - (1.4 * ToNum(k_2013))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((18D * ToNum(k_2013)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_2013)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(k_2013)))))).S("\" fill=\"#5a3418\" transform=\"rotate(-6 ").V(Call(P2_57, V.Undef, q_2016)).S(")\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_2016, 0D)) - (8D * ToNum(k_2013))))))).S("\" y=\"").V(Call(f1_23, V.Undef, Add(GetIdx(q_2016, 1D), ((V)((0.2 * ToNum(k_2013))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((16D * ToNum(k_2013)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2013)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_2013)))))).S("\" fill=\"#6a3e1e\" transform=\"rotate(8 ").V(Call(P2_57, V.Undef, q_2016)).S(")\"/>").V(GetC(F_2017, "over", ref _ic[264])).S("</g>").End())));
Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis2035, int _argc2028, V i_2034, V _a2031, V _a2032, V _a2033, V[] _rest2029) => {
V a_2036 = default;
double b_2037 = 0;
double dx_2038 = 0;
a_2036 = InvokeC(c_2011, "p", ref _ic[265], ((V)(((-2D) + (ToNum(i_2034) * 1.4)))), ((V)((OY_1935 + 6D))), ((V)((OZ_1938 + 1D))));
b_2037 = H1213(((-ToNum(i_2034)) * 0.9));
dx_2038 = (((NumTruthy((ToNum(i_2034) % 2D)) ? 1D : (-1D)) * 5D) * ToNum(k_2013));
OpSet(@out_2014, "front", 0, ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(a_2036, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(a_2036, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.45 * ToNum(k_2013)))))).S("\" fill=\"#ffd66b\" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(a_2036, 1D))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(a_2036, 1D)) - (26D * ToNum(k_2013))))))).End())), ((V)(2.6)), ((V)(b_2037)))).V(Call(an_37, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(a_2036, 0D))).S(";").V(Call(f1_23, V.Undef, Add(GetIdx(a_2036, 0D), ((V)(dx_2038))))).End())), ((V)(2.6)), ((V)(b_2037)))).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)(2.6)), ((V)(b_2037)))).S("</circle>").End())));
return default;
}, 1, "", true));
return @out_2014;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_25, "etha23", Fn((V _arrowThis2046, int _argc2039, V S_2045, V _a2042, V _a2043, V _a2044, V[] _rest2040) => {
V ST_2047 = default;
V GL_2048 = default;
double W_2049 = 0;
double D_2050 = 0;
ST_2047 = ((V)("#1b1d22"));
GL_2048 = ((V)("#d6f0fa"));
W_2049 = 112D;
D_2050 = 40D;
return NewObj(5).Put("w", ((V)((W_2049 + 4D)))).Put("d", ((V)((D_2050 + 6D)))).Put("glow", Fn((V _arrowThis2057, int _argc2051, V _a2053, V _a2054, V _a2055, V _a2056, V[] _rest2052) => {
return NewObj(2).Put("y", ((V)(8D))).Put("r", ((V)(70D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis2064, int _argc2058, V _a2060, V _a2061, V _a2062, V _a2063, V[] _rest2059) => {
V o_2065 = default;
V on_2066 = default;
V R_2067 = default;
V SB_2068 = default;
V BT_2069 = default;
V FP_2070 = default;
V BP_2071 = default;
V SP_2072 = default;
o_2065 = Arr();
on_2066 = Call(glue_48, V.Undef, o_2065);
R_2067 = Call(R0_47, V.Undef, ((V)("etha")));
InvokeC(o_2065, "push", ref _ic[266], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(6D)), ((V)(16D)), ((V)("#0d0e10")), NewObj(2).Put("r", ((V)(0.6))).Put("mat", ((V)("cer"))).V));
SB_2068 = Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(W_2049)), ((V)(9D)), ((V)(D_2050)), ST_2047, NewObj(3).Put("r", ((V)(1.4))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).V);
InvokeC(o_2065, "push", ref _ic[267], SB_2068);
Call(on_2066, V.Undef, SB_2068, InvokeC(Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(6.1)), ((V)(((D_2050 / 2D) + 0.05))), ((V)((W_2049 - 6D))), ((V)(0.6)), ((V)(0.1)), ((V)("#ffb45a")), Call(em_44, V.Undef, NewObj(1).Put("r", ((V)(0D))).V)), Call(slabX_15, V.Undef, ((V)(0D)), ((V)(13.4)), ((V)(((D_2050 / 2D) + 0.05))), ((V)((W_2049 - 3D))), ((V)(0.5)), ((V)(0.1)), ((V)("#8a8f96")), Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(box_11, V.Undef, ((V)(44D)), ((V)(9D)), ((V)(((D_2050 / 2D) + 0.05))), ((V)(10D)), ((V)(3D)), ((V)(0.1)), ((V)("#0e1a24")), NewObj(2).Put("r", ((V)(0.6))).Put("noOut", ((V)(1D))).V)), "concat", ref _ic[268], Call(pipe_34, V.Undef, Arr(Arr(((V)((((-W_2049) / 2D) + 2D))), ((V)(11.8)), ((V)(((D_2050 / 2D) + 0.05)))), Arr(((V)((-30D))), ((V)(9.6)), ((V)(((D_2050 / 2D) + 0.05)))), Arr(((V)((-12D))), ((V)(10.6)), ((V)(((D_2050 / 2D) + 0.05)))), Arr(((V)(8D)), ((V)(8.4)), ((V)(((D_2050 / 2D) + 0.05))))), ((V)(0.12)), ((V)("#4a4d55")), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_2066, V.Undef, SB_2068, InvokeC(Call(pipe_34, V.Undef, Arr(Arr(((V)((((-W_2049) / 2D) + 3D))), ((V)(15.02)), ((V)((-16D)))), Arr(((V)((-36D))), ((V)(15.02)), ((V)((-9D)))), Arr(((V)((-30D))), ((V)(15.02)), ((V)(6D))), Arr(((V)((-44D))), ((V)(15.02)), ((V)(18D)))), ((V)(0.12)), ((V)("#3e4148")), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V), "concat", ref _ic[269], Call(pipe_34, V.Undef, Arr(Arr(((V)(40D)), ((V)(15.02)), ((V)((-18D)))), Arr(((V)(34D)), ((V)(15.02)), ((V)((-6D)))), Arr(((V)(46D)), ((V)(15.02)), ((V)(8D))), Arr(((V)(52D)), ((V)(15.02)), ((V)(17D)))), ((V)(0.1)), ((V)("#3e4148")), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
BT_2069 = Call(box_11, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(0D)), ((V)(80D)), ((V)(2D)), ((V)(10D)), CH_28, Call(M__40, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V));
InvokeC(o_2065, "push", ref _ic[270], BT_2069);
Call(on_2066, V.Undef, BT_2069, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(17.02)), ((V)(0D)), ((V)(74D)), ((V)(0.05)), ((V)(3.4)), ((V)("#0e0e10")), NewObj(2).Put("r", ((V)(0.6))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(rep_45, V.Undef, ((V)(26D)), Fn((V _arrowThis2080, int _argc2073, V i_2079, V _a2076, V _a2077, V _a2078, V[] _rest2074) => {
double side_2081 = 0;
double x_2082 = 0;
double z_2083 = 0;
double r_2084 = 0;
side_2081 = (NumTruthy((ToNum(i_2079) % 2D)) ? 1D : (-1D));
x_2082 = (((-48D) + ((ToNum(i_2079) * 37D) % 96D)) + (ToNum(Call(R_2067, V.Undef)) * 2D));
z_2083 = (side_2081 * (8.4 + (ToNum(Call(R_2067, V.Undef)) * 7.4)));
r_2084 = (1.5 + (ToNum(Call(R_2067, V.Undef)) * 1.1));
Call(on_2066, V.Undef, SB_2068, Arr(Call(ball_13, V.Undef, ((V)(x_2082)), ((V)((15D + (r_2084 * 0.55)))), ((V)(z_2083)), ((V)(r_2084)), GetIdx(Arr(((V)("#f4f1ea")), ((V)("#dcd8cf")), ((V)("#b9b4aa")), ((V)("#e8e4dc"))), (ToNum(i_2079) % 4D)), NewObj(4).Put("sy", ((V)(0.55))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("mat", ((V)("cer"))).V)));
return default;
}, 1, "", true));
FP_2070 = Call(slab_14, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(((D_2050 / 2D) - 1.3))), ((V)((W_2049 - 4D))), ((V)(36D)), ((V)(0.6)), GL_2048, NewObj(3).Put("r", ((V)(0.3))).Put("op", ((V)(0.16))).Put("shine", ((V)(1D))).V);
BP_2071 = Call(slab_14, V.Undef, ((V)(0D)), ((V)(15D)), ((V)((((-D_2050) / 2D) + 1.3))), ((V)((W_2049 - 4D))), ((V)(36D)), ((V)(0.6)), ((V)("#14161a")), NewObj(3).Put("r", ((V)(0.3))).Put("op", ((V)(0.92))).Put("shine", ((V)(1D))).V);
InvokeC(o_2065, "push", ref _ic[271], FP_2070, BP_2071);
SP_2072 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[272], Fn((V _arrowThis2092, int _argc2085, V sg_2091, V _a2088, V _a2089, V _a2090, V[] _rest2086) => {
return Call(box_11, V.Undef, ((V)((ToNum(sg_2091) * ((W_2049 / 2D) - 2.3)))), ((V)(15D)), ((V)(0D)), ((V)(0.6)), ((V)(36D)), ((V)((D_2050 - 3.2))), GL_2048, NewObj(3).Put("r", ((V)(0.2))).Put("op", ((V)(0.16))).Put("shine", ((V)(1D))).V);
}, 1, "", true));
InvokeC(SP_2072, "forEach", ref _ic[274], Fn((V _arrowThis2100, int _argc2093, V s_2099, V _a2096, V _a2097, V _a2098, V[] _rest2094) => {
return InvokeC(o_2065, "push", ref _ic[273], s_2099);
}, 1, "", true));
Call(on_2066, V.Undef, FP_2070, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(50.6)), ((V)(((D_2050 / 2D) - 1.3))), ((V)((W_2049 - 3.4))), ((V)(0.8)), ((V)(0.9)), CH_28, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V))));
InvokeC(SP_2072, "forEach", ref _ic[275], Fn((V _arrowThis2109, int _argc2101, V s_2107, V i_2108, V _a2105, V _a2106, V[] _rest2102) => {
return Call(on_2066, V.Undef, s_2107, Arr(Call(box_11, V.Undef, ((V)(((Truthy(i_2108) ? 1D : (-1D)) * ((W_2049 / 2D) - 2.3)))), ((V)(50.6)), ((V)(0D)), ((V)(0.9)), ((V)(0.8)), ((V)((D_2050 - 3.2))), CH_28, Call(M__40, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V))));
}, 2, "", true));
return o_2065;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis2117, int _argc2110, V c_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
V k_2118 = default;
V @out_2119 = default;
V L_2120 = default;
V r_2121 = default;
k_2118 = GetC(c_2116, "k", ref _ic[276]);
@out_2119 = NewObj(3).Put("defs", Add(Call(RG_50, V.Undef, ((V)("q23eu")), ((V)("#ffb45a")), ((V)("#ff8a2a")), ((V)(0.6))), Call(RG_50, V.Undef, ((V)("q23ev")), ((V)("#ffd9a0")), ((V)("#ffffff")), ((V)(0.7))))).Put("front", ((V)(""))).Put("under", Call(fxEll_35, V.Undef, c_2116, ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(52D)), ((V)("url(#q23eu)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.55")), ((V)(4D))))).V;
if (LtN(Call(face_59, V.Undef, c_2116, ((V)(0D)), ((V)(1D))), (-0.25))) {
return @out_2119;
}
L_2120 = Call(rep_45, V.Undef, ((V)(6D)), Fn((V _arrowThis2129, int _argc2122, V i_2128, V _a2125, V _a2126, V _a2127, V[] _rest2123) => {
return Arr(((V)(((-30D) + (ToNum(i_2128) * 12D)))), ((V)(17D)), ((V)(0D)), ((V)((0.5 + ((ToNum(i_2128) % 2D) * 0.08)))));
}, 1, "", true));
OpSet(@out_2119, "front", 0, GetC(InvokeC(GetC(RD_8, "H", ref _ic[277]), "fire", ref _ic[278], c_2116, L_2120), "over", ref _ic[279]));
Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis2137, int _argc2130, V i_2136, V _a2133, V _a2134, V _a2135, V[] _rest2131) => {
V a_2138 = default;
double b_2139 = 0;
double d_2140 = 0;
a_2138 = InvokeC(c_2116, "p", ref _ic[280], ((V)(((-33D) + (ToNum(i_2136) * 11D)))), ((V)(22D)), ((V)(0D)));
b_2139 = H1213(((-ToNum(i_2136)) * 0.7));
d_2140 = H1213((3.6 + ((ToNum(i_2136) % 3D) * 0.5)));
OpSet(@out_2119, "front", 0, ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(a_2138, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(a_2138, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * ToNum(k_2118)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2118)))))).S("\" fill=\"url(#q23ev)\" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(a_2138, 1D))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(a_2138, 1D)) - (24D * ToNum(k_2118))))))).End())), ((V)(d_2140)), ((V)(b_2139)))).V(Call(an_37, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_2118)))))).S(";").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(k_2118)))))).End())), ((V)(d_2140)), ((V)(b_2139)))).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), ((V)(d_2140)), ((V)(b_2139)))).S("</ellipse>").End())));
return default;
}, 1, "", true));
if (GtN(Call(face_59, V.Undef, c_2116, ((V)(0D)), ((V)(1D))), 0.15)) {
OpSet(@out_2119, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_36, V.Undef, GetC(c_2116, "p", ref _ic[281]), Arr(((V)((((-W_2049) / 2D) + 2D))), ((V)(51D)), ((V)(((D_2050 / 2D) - 0.9)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\"><path d=\"M10 0L2 36M16 0L8 36M70 0L62 36\" stroke=\"#ffffff\" stroke-width=\"0.8\" opacity=\"0.28\"/><path d=\"M13 0L5 36\" stroke=\"#ffffff\" stroke-width=\"2.4\" opacity=\"0.1\"/></g>").End())));
}
r_2121 = InvokeC(c_2116, "p", ref _ic[282], ((V)(0D)), ((V)(15.1)), ((V)(10D)));
OpSet(@out_2119, "front", 0, ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(r_2121, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(r_2121, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((40D * ToNum(k_2118)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((4D * ToNum(k_2118)))))).S("\" fill=\"#ffb45a\" opacity=\"0.18\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.1;0.24;0.14;0.22;0.1")), ((V)(1.9)))).S("</ellipse>").End())));
return @out_2119;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(RD_8, "SET23", NewObj(10).Put("LIV-007", NewObj(2).Put("spec", ((V)("cube23"))).Put("note", ((V)("A cheap white particleboard 3-cube tower. The laminate is peeling off one shelf edge and the feet are swollen. A grey canvas bin with a sock flopping out, a row of books with one leaning over, board games, a coin jar, and a pen mug and rubber duck on top."))).V).Put("LIV-027", NewObj(3).Put("spec", ((V)("pipe23"))).Put("live", ((V)("Edison bulb"))).Put("note", ((V)("Five thick pine planks on black iron pipes with flanges at every board. Blanket rolls and a crate of records at the bottom, books with an iron bookend, a pothos whose vines trail and sway over the front, a red alarm clock ticking, a glowing Edison bulb on its cord and an old camera on top."))).V).Put("LIV-047", NewObj(3).Put("spec", ((V)("arch23"))).Put("live", ((V)("Reading nook"))).Put("note", ((V)("Painted built-in bookcases with three true arches. The side bays are full of books on oak shelves with LED strips. The middle is a window seat with a blue cushion, pillows, a throw, an open book whose pages turn, a brass sconce and a little floating shelf with trailing ivy."))).V).Put("LIV-067", NewObj(3).Put("spec", ((V)("lib23"))).Put("live", ((V)("Rolling ladder"))).Put("note", ((V)("A floor-to-ceiling walnut library: raised-panel cupboards below, three bays of books and curios above, brass picture lights washing the shelves, and a rolling ladder that slowly glides along its brass rail."))).V).Put("LIV-087", NewObj(3).Put("spec", ((V)("arc23"))).Put("live", ((V)("Robot picker"))).Put("note", ((V)("A graphite grid of softly lit niches holding archive boxes, books, specimen jars, vases and sculptures. A robot gantry glides along its rails and the picker rises and falls carrying a box, while status lights blink on the base."))).V).Put("LIV-015", NewObj(3).Put("spec", ((V)("faux23"))).Put("live", ((V)("Space heater"))).Put("note", ((V)("A drafty fake fireplace with a printed brick panel peeling at one corner. Inside the empty firebox a little space heater glows orange, its cord trailing across the hearth. A plastic clock ticks on the mantel, a candle stub flickers sideways and a sock dries on a pin, swinging in the draft."))).V).Put("LIV-035", NewObj(3).Put("spec", ((V)("stove23"))).Put("live", ((V)("Flames + steam"))).Put("note", ((V)("A cast-iron electric stove on cabriole legs over a slate hearth pad, with cast relief side panels and a glass door showing flickering flames over glowing logs. A flue pipe rises behind, a red kettle steams on top, and a basket of birch logs and the remote sit on the pad."))).V).Put("LIV-055", NewObj(3).Put("spec", ((V)("mantel23"))).Put("live", ((V)("Gas fire"))).Put("note", ((V)("A classic white mantel with fluted pilasters, a frieze with a plaque and rosettes and a dentil crown over a black slate surround with brass trim. Ceramic gas logs burn on a grate with blue-based flames behind a brass mesh screen; brass candlesticks flicker either side of a leaning mirror."))).V).Put("LIV-075", NewObj(3).Put("spec", ((V)("susp23"))).Put("live", ((V)("Wood fire"))).Put("note", ((V)("A black steel egg that hangs on its flue over a round slate plate. Real logs burn in its round opening, sparks drift up and the plate glows. A steel holder of split logs stands beside it."))).V).Put("LIV-095", NewObj(3).Put("spec", ((V)("etha23"))).Put("live", ((V)("Floating flames"))).Put("note", ((V)("A black stone slab that seems to float on a warm under-glow, with glass on three sides. A long steel burner sends up a row of flames and softly glowing water-vapour mist between white river stones."))).V).V);
edit22_72 = GetC(RD_8, "edit", ref _ic[283]);
Set(RD_8, "edit", Fn((V _arrowThis2148, int _argc2141, V rows_2147, V _a2144, V _a2145, V _a2146, V[] _rest2142) => {
return InvokeC(Call(edit22_72, V.Undef, rows_2147), "map", ref _ic[288], Fn((V _arrowThis2156, int _argc2149, V r_2155, V _a2152, V _a2153, V _a2154, V[] _rest2150) => {
return (Truthy(GetK(GetC(RD_8, "SET23", ref _ic[286]), GetC(r_2155, "id", ref _ic[287]))) ? Object_assign(NewObj(0).V, r_2155, GetK(GetC(RD_8, "SET23", ref _ic[284]), GetC(r_2155, "id", ref _ic[285]))) : r_2155);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H23", NewObj(9).Put("bk", bk_71).Put("deco", deco_69).Put("face", face_59).Put("fw", fw_60).Put("qd", qd_61).Put("fireIn", fireIn_62).Put("slide", slide_63).Put("sway", sway_67).Put("BC", BC_68).V);
Set(RD_8, "PLUS23", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
