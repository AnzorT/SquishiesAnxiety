// reno-plus22.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus22_js
    {

        // n4 (reno-plus22.js:9), called directly
        static double H681(double v_108) { return (Round((v_108 * 10000D)) / 10000D); }
        static readonly IC[] _ic = new IC[238];
        public static void Run()
        {
Call(Named(boot_63 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
V shade_18 = default;
V mix_19 = default;
V f1_20 = default;
V N_21 = default;
double PI_22 = 0;
V GOLD_23 = default;
V CH_24 = default;
V BR_25 = default;
V loft_26 = default;
V tilt_27 = default;
V tiltAll_28 = default;
V rotF_29 = default;
V rod_30 = default;
V pipe_31 = default;
V fxEll_32 = default;
V frame_33 = default;
V bobA_34 = default;
V an_35 = default;
V FONT_36 = default;
V W__37 = default;
V M__38 = default;
V F__39 = default;
V PL_40 = default;
V G__41 = default;
V em_42 = default;
V rep_43 = default;
V P2_44 = default;
V n4_45 = default;
V R0_46 = default;
V rp_47 = default;
V glue_48 = default;
V prism_49 = default;
V band_50 = default;
V RG_51 = default;
V ell_52 = default;
V TOP_53 = default;
V book_54 = default;
V mug_55 = default;
V sprig_56 = default;
V ST62_57 = default;
V edit21_58 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[0]);
X_9 = GetC(G("window"), "House3D", ref _ic[1]);
if (!(Truthy(((((RD_8 is var _t59 && !Truthy(_t59) ? _t59 : GetC(RD_8, "PLUS21", ref _ic[2])) is var _t60 && !Truthy(_t60) ? _t60 : GetC(RD_8, "H16", ref _ic[3])) is var _t61 && !Truthy(_t61) ? _t61 : X_9) is var _t62 && !Truthy(_t62) ? _t62 : GetC(X_9, "K", ref _ic[4]))))) {
Call(G("setTimeout"), V.Undef, boot_63.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS22", ref _ic[5]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[6]);
{ V _t64 = K_10;
if (_t64.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t64));
{ V _t65 = Get(_t64, "box");
box_11 = _t65; }
{ V _t66 = Get(_t64, "cyl");
cyl_12 = _t66; }
{ V _t67 = Get(_t64, "ball");
ball_13 = _t67; }
{ V _t68 = Get(_t64, "slab");
slab_14 = _t68; }
{ V _t69 = Get(_t64, "slabX");
slabX_15 = _t69; }
{ V _t70 = Get(_t64, "arcW");
arcW_16 = _t70; }
{ V _t71 = Get(_t64, "disc");
disc_17 = _t71; }
{ V _t72 = Get(_t64, "shade");
shade_18 = _t72; }
{ V _t73 = Get(_t64, "mix");
mix_19 = _t73; }
{ V _t74 = Get(_t64, "f1");
f1_20 = _t74; } }
N_21 = GetC(RD_8, "N", ref _ic[7]);
PI_22 = System.Math.PI;
GOLD_23 = ((V)("#e2b14a"));
CH_24 = ((V)("#d5dde2"));
BR_25 = ((V)("#d4a548"));
{ V _t75 = GetC(RD_8, "H16", ref _ic[8]);
if (_t75.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t75));
{ V _t76 = Get(_t75, "loft");
loft_26 = _t76; }
{ V _t77 = Get(_t75, "tilt");
tilt_27 = _t77; }
{ V _t78 = Get(_t75, "tiltAll");
tiltAll_28 = _t78; }
{ V _t79 = Get(_t75, "rotF");
rotF_29 = _t79; }
{ V _t80 = Get(_t75, "rod");
rod_30 = _t80; }
{ V _t81 = Get(_t75, "pipe");
pipe_31 = _t81; }
{ V _t82 = Get(_t75, "fxEll");
fxEll_32 = _t82; }
{ V _t83 = Get(_t75, "frame");
frame_33 = _t83; }
{ V _t84 = Get(_t75, "bobA");
bobA_34 = _t84; }
{ V _t85 = Get(_t75, "an");
an_35 = _t85; }
{ V _t86 = Get(_t75, "FONT");
FONT_36 = _t86; }
{ V _t87 = Get(_t75, "W_");
W__37 = _t87; }
{ V _t88 = Get(_t75, "M_");
M__38 = _t88; }
{ V _t89 = Get(_t75, "F_");
F__39 = _t89; }
{ V _t90 = Get(_t75, "PL");
PL_40 = _t90; }
{ V _t91 = Get(_t75, "G_");
G__41 = _t91; }
{ V _t92 = Get(_t75, "em");
em_42 = _t92; }
{ V _t93 = Get(_t75, "rep");
rep_43 = _t93; } }
P2_44 = Fn((V _arrowThis101, int _argc94, V q_100, V _a97, V _a98, V _a99, V[] _rest95) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetIdx(q_100, 0D))).S(" ").V(Call(f1_20, V.Undef, GetIdx(q_100, 1D))).End()));
}, 1, "", true);
n4_45 = Fn((V _arrowThis109, int _argc102, V v_108, V _a105, V _a106, V _a107, V[] _rest103) => {
return ((V)((Round((ToNum(v_108) * 10000D)) / 10000D)));
}, 1, "", true);
R0_46 = Fn((V _arrowThis117, int _argc110, V s_116, V _a113, V _a114, V _a115, V[] _rest111) => {
V h_118 = default;
h_118 = ((V)(7D));
{
foreach (V _k119 in new JsIter(((V)(ToStrS(s_116))))) {
V ch_120 = default;
ch_120 = _k119;
h_118 = ((V)(((double)(ToInt32(ToNum(Add(((V)((ToNum(h_118) * 31D))), InvokeC(ch_120, "charCodeAt", ref _ic[9], ((V)(0D)))))) | ToInt32(0D)))));
}
}
h_118 = (((V)(System.Math.Abs(ToNum(h_118)))) is var _t121 && Truthy(_t121) ? _t121 : ((V)(1D)));
return Fn((V _arrowThis128, int _argc122, V _a124, V _a125, V _a126, V _a127, V[] _rest123) => {
h_118 = ((V)(((double)(ToInt32(((ToNum(h_118) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_118)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
rp_47 = FnTup((V _arrowThis138, int _argc129, V R_135, V p_136, V v_137, V _a134, V[] _rest130) => {
Tup q_139 = default;
q_139 = CallT(R_135, V.Undef, Arr(((V)((ToNum(GetIdx(v_137, 0D)) - ToNum(GetIdx(p_136, 0D))))), ((V)((ToNum(GetIdx(v_137, 1D)) - ToNum(GetIdx(p_136, 1D))))), ((V)((ToNum(GetIdx(v_137, 2D)) - ToNum(GetIdx(p_136, 2D)))))));
return new Tup(Add(q_139.Get(0), GetIdx(p_136, 0D)), Add(q_139.Get(1), GetIdx(p_136, 1D)), Add(q_139.Get(2), GetIdx(p_136, 2D)));
return default;
}, 3, "", true);
glue_48 = Fn((V _arrowThis147, int _argc140, V o_146, V _a143, V _a144, V _a145, V[] _rest141) => {
return Fn((V _arrowThis157, int _argc148, V p_154, V L_155, V fn_156, V _a153, V[] _rest149) => {
return InvokeC(L_155, "map", ref _ic[11], Fn((V _arrowThis165, int _argc158, V k_164, V _a161, V _a162, V _a163, V[] _rest159) => {
Set(k_164, "par", p_154);
if (Truthy(fn_156)) {
Set(k_164, "fn", fn_156);
}
InvokeC(o_146, "push", ref _ic[10], k_164);
return k_164;
return default;
}, 1, "", true));
}, 3, "", true);
}, 1, "", true);
prism_49 = Fn((V _arrowThis177, int _argc166, V poly_172, V y_173, V h_174, V col_175, V[] _rest167) => {
V n_178 = default;
V B_179 = default;
V T_180 = default;
V faces_181 = default;
double cx_182 = 0;
double cz_183 = 0;
V o_176 = default;
o_176 = (_argc166 > 4 ? _rest167[0] : V.Undef);
n_178 = GetC(poly_172, "length", ref _ic[12]);
B_179 = InvokeC(poly_172, "map", ref _ic[13], FnTup((V _arrowThis195, int _argc184, V _a186, V _a187, V _a188, V _a189, V[] _rest185) => {
V x_192 = default;
V z_194 = default;
{ V _t190 = ListOf(_a186);
{ V _t191 = GetIdx(_t190, 0D);
x_192 = _t191; }
{ V _t193 = GetIdx(_t190, 1D);
z_194 = _t193; }
}
return new Tup(x_192, y_173, z_194);
}, 1, "", true));
T_180 = InvokeC(poly_172, "map", ref _ic[14], FnTup((V _arrowThis207, int _argc196, V _a198, V _a199, V _a200, V _a201, V[] _rest197) => {
V x_204 = default;
V z_206 = default;
{ V _t202 = ListOf(_a198);
{ V _t203 = GetIdx(_t202, 0D);
x_204 = _t203; }
{ V _t205 = GetIdx(_t202, 1D);
z_206 = _t205; }
}
return new Tup(x_204, Add(y_173, h_174), z_206);
}, 1, "", true));
faces_181 = Arr();
cx_182 = 0D;
cz_183 = 0D;
InvokeC(poly_172, "forEach", ref _ic[15], Fn((V _arrowThis215, int _argc208, V p_214, V _a211, V _a212, V _a213, V[] _rest209) => {
cx_182 = (cx_182 + (ToNum(GetIdx(p_214, 0D)) / ToNum(n_178)));
cz_183 = (cz_183 + (ToNum(GetIdx(p_214, 1D)) / ToNum(n_178)));
return default;
}, 1, "", true));
{
double i_216 = 0;
i_216 = 0D;
while (true) {
if (!(Lt(((V)(i_216)), n_178))) break;
double j_218 = 0;
double dx_219 = 0;
double dz_220 = 0;
V L_221 = default;
V nn_222 = default;
j_218 = ((i_216 + 1D) % ToNum(n_178));
dx_219 = (ToNum(GetIdx(GetIdx(poly_172, j_218), 0D)) - ToNum(GetIdx(GetIdx(poly_172, i_216), 0D)));
dz_220 = (ToNum(GetIdx(GetIdx(poly_172, j_218), 1D)) - ToNum(GetIdx(GetIdx(poly_172, i_216), 1D)));
L_221 = (((V)(Hypot(dx_219, dz_220))) is var _t223 && Truthy(_t223) ? _t223 : ((V)(1D)));
nn_222 = Arr(((V)((dz_220 / ToNum(L_221)))), ((V)(0D)), ((V)(((-dx_219) / ToNum(L_221)))));
if ((((ToNum(GetIdx(nn_222, 0D)) * ((ToNum(Add(GetIdx(GetIdx(poly_172, i_216), 0D), GetIdx(GetIdx(poly_172, j_218), 0D))) / 2D) - cx_182)) + (ToNum(GetIdx(nn_222, 2D)) * ((ToNum(Add(GetIdx(GetIdx(poly_172, i_216), 1D), GetIdx(GetIdx(poly_172, j_218), 1D))) / 2D) - cz_183))) < 0D)) {
nn_222 = InvokeC(nn_222, "map", ref _ic[16], Fn((V _arrowThis231, int _argc224, V v_230, V _a227, V _a228, V _a229, V[] _rest225) => {
return ((V)((-ToNum(v_230))));
}, 1, "", true));
}
InvokeC(faces_181, "push", ref _ic[17], NewObj(2).Put("q", Arr(GetIdx(B_179, i_216), GetIdx(B_179, j_218), GetIdx(T_180, j_218), GetIdx(T_180, i_216))).Put("n", nn_222).V);
i_216++;
}
}
InvokeC(faces_181, "push", ref _ic[18], NewObj(3).Put("q", B_179).Put("n", Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))).Put("cap", ((V)(1D))).V, NewObj(3).Put("q", T_180).Put("n", Arr(((V)(0D)), ((V)(1D)), ((V)(0D)))).Put("cap", ((V)(2D))).V);
return Object_assign(NewObj(5).Put("faces", faces_181).Put("pts", InvokeC(B_179, "concat", ref _ic[19], T_180)).Put("col", col_175).Put("cv", ((V)(1D))).Put("zb", ((V)(0D))).V, (o_176 is var _t232 && Truthy(_t232) ? _t232 : NewObj(0).V));
return default;
}, 5, "", true);
band_50 = Fn((V _arrowThis246, int _argc233, V x_239, V y_240, V z_241, V r_242, V[] _rest234) => {
V S_247 = default;
V h_243 = default;
V col_244 = default;
V o_245 = default;
h_243 = (_argc233 > 4 ? _rest234[0] : V.Undef);
col_244 = (_argc233 > 5 ? _rest234[1] : V.Undef);
o_245 = (_argc233 > 6 ? _rest234[2] : V.Undef);
S_247 = Call(arcW_16, V.Undef, x_239, y_240, z_241, r_242, r_242, ((V)(0.2)), h_243, ((V)(0D)), ((V)((2D * PI_22))), col_244, Object_assign(NewObj(1).Put("n", ((V)(30D))).V, (o_245 is var _t248 && Truthy(_t248) ? _t248 : NewObj(0).V)));
Set(S_247, "faces", InvokeC(GetC(S_247, "faces", ref _ic[29]), "filter", ref _ic[30], Fn((V _arrowThis256, int _argc249, V F_255, V _a252, V _a253, V _a254, V[] _rest250) => {
V m_257 = default;
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_255, "n", ref _ic[20]), 1D))) > 0.5)) {
return (false ? V.True : V.False);
}
m_257 = InvokeC(GetC(F_255, "q", ref _ic[25]), "reduce", ref _ic[26], FnTup((V _arrowThis266, int _argc258, V a_264, V q_265, V _a262, V _a263, V[] _rest259) => {
return new Tup(Add(GetIdx(a_264, 0D), ((V)((ToNum(GetIdx(q_265, 0D)) / ToNum(GetC(GetC(F_255, "q", ref _ic[21]), "length", ref _ic[22])))))), Add(GetIdx(a_264, 1D), ((V)((ToNum(GetIdx(q_265, 2D)) / ToNum(GetC(GetC(F_255, "q", ref _ic[23]), "length", ref _ic[24])))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D))));
return ((((ToNum(GetIdx(GetC(F_255, "n", ref _ic[27]), 0D)) * (ToNum(GetIdx(m_257, 0D)) - ToNum(x_239))) + (ToNum(GetIdx(GetC(F_255, "n", ref _ic[28]), 2D)) * (ToNum(GetIdx(m_257, 1D)) - ToNum(z_241)))) > 0D) ? V.True : V.False);
return default;
}, 1, "", true)));
return S_247;
return default;
}, 7, "", true);
RG_51 = Fn((V _arrowThis277, int _argc267, V id_273, V c0_274, V c1_275, V o0_276, V[] _rest268) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_273).S("\"><stop offset=\"0\" stop-color=\"").V(c0_274).S("\" stop-opacity=\"").V((o0_276.IsNullish ? ((V)(0.9)) : o0_276)).S("\"/><stop offset=\"1\" stop-color=\"").V((c1_275 is var _t278 && Truthy(_t278) ? _t278 : c0_274)).S("\" stop-opacity=\"0\"/></radialGradient>").End()));
}, 4, "", true);
ell_52 = Fn((V _arrowThis292, int _argc279, V c_285, V q_286, V rx_287, V ry_288, V[] _rest280) => {
V fill_289 = default;
V extra_290 = default;
V op_291 = default;
fill_289 = (_argc279 > 4 ? _rest280[0] : V.Undef);
extra_290 = (_argc279 > 5 ? _rest280[1] : V.Undef);
op_291 = (_argc279 > 6 ? _rest280[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetIdx(q_286, 0D))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetIdx(q_286, 1D))).S("\" rx=\"").V(Call(f1_20, V.Undef, rx_287)).S("\" ry=\"").V(Call(f1_20, V.Undef, ry_288)).S("\" fill=\"").V(fill_289).S("\"").S((!op_291.IsNullish ? JsStrBuf.Begin().S(" opacity=\"").V(op_291).S("\"").End() : "")).S(">").V((extra_290 is var _t293 && Truthy(_t293) ? _t293 : ((V)("")))).S("</ellipse>").End()));
}, 7, "", true);
TOP_53 = Fn((V _arrowThis304, int _argc294, V c_300, V y_301, V x_302, V z_303, V[] _rest295) => {
return Call(frame_33, V.Undef, GetC(c_300, "p", ref _ic[31]), Arr((x_302 is var _t305 && Truthy(_t305) ? _t305 : ((V)(0D))), y_301, (z_303 is var _t306 && Truthy(_t306) ? _t306 : ((V)(0D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 4, "", true);
book_54 = FnTup((V _arrowThis321, int _argc307, V x_313, V y_314, V z_315, V w_316, V[] _rest308) => {
double s_322 = 0;
double c_323 = 0;
V B_324 = default;
V P_325 = default;
V h_317 = default;
V d_318 = default;
V col_319 = default;
V yaw_320 = default;
h_317 = (_argc307 > 4 ? _rest308[0] : V.Undef);
d_318 = (_argc307 > 5 ? _rest308[1] : V.Undef);
col_319 = (_argc307 > 6 ? _rest308[2] : V.Undef);
yaw_320 = (_argc307 > 7 ? _rest308[3] : V.Undef);
yaw_320 = (yaw_320 is var _t326 && Truthy(_t326) ? _t326 : ((V)(0D)));
s_322 = FdLibm.Sin(ToNum(yaw_320));
c_323 = FdLibm.Cos(ToNum(yaw_320));
B_324 = Call(box_11, V.Undef, x_313, y_314, z_315, w_316, h_317, d_318, col_319, Call(PL_40, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", yaw_320).V));
P_325 = Call(box_11, V.Undef, ((V)((ToNum(x_313) - (s_322 * ((ToNum(d_318) / 2D) + 0.03))))), Add(y_314, ((V)(0.35))), Add(z_315, ((V)((c_323 * ((ToNum(d_318) / 2D) + 0.03))))), ((V)((ToNum(w_316) - 1.2))), ((V)((ToNum(h_317) - 0.7))), ((V)(0.06)), ((V)("#f6f0e2")), NewObj(3).Put("r", ((V)(0D))).Put("yaw", yaw_320).Put("noOut", ((V)(1D))).V);
Set(P_325, "par", B_324);
Set(P_325, "fn", Arr(((V)((-s_322))), ((V)(0D)), ((V)(c_323))));
return new Tup(B_324, P_325);
return default;
}, 8, "", true);
mug_55 = Fn((V _arrowThis338, int _argc327, V o_333, V x_334, V y_335, V z_336, V[] _rest328) => {
V col_337 = default;
col_337 = (_argc327 > 4 ? _rest328[0] : V.Undef);
InvokeC(o_333, "push", ref _ic[32], Call(cyl_12, V.Undef, x_334, y_335, z_336, ((V)(3.4)), ((V)(7D)), col_337, NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.92))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_12, V.Undef, x_334, Add(y_335, ((V)(6.7))), z_336, ((V)(2.9)), ((V)(0.3)), ((V)("#5a3418")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V));
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(Add(x_334, ((V)(3.1))), Add(y_335, ((V)(5.6))), z_336), Arr(Add(x_334, ((V)(5.4))), Add(y_335, ((V)(5.2))), z_336), Arr(Add(x_334, ((V)(5.4))), Add(y_335, ((V)(2.4))), z_336), Arr(Add(x_334, ((V)(3.1))), Add(y_335, ((V)(2D))), z_336)), ((V)(0.55)), col_337, NewObj(2).Put("mat", ((V)("cer"))).Put("n", ((V)(5D))).V), "forEach", ref _ic[34], Fn((V _arrowThis346, int _argc339, V s_345, V _a342, V _a343, V _a344, V[] _rest340) => {
return InvokeC(o_333, "push", ref _ic[33], s_345);
}, 1, "", true));
return default;
}, 5, "", true);
sprig_56 = Fn((V _arrowThis360, int _argc347, V o_353, V x_354, V y_355, V z_356, V[] _rest348) => {
V R_357 = default;
V col_358 = default;
V n_359 = default;
R_357 = (_argc347 > 4 ? _rest348[0] : V.Undef);
col_358 = (_argc347 > 5 ? _rest348[1] : V.Undef);
n_359 = (_argc347 > 6 ? _rest348[2] : V.Undef);
return Call(rep_43, V.Undef, (n_359 is var _t361 && Truthy(_t361) ? _t361 : ((V)(7D))), Fn((V _arrowThis369, int _argc362, V i_368, V _a365, V _a366, V _a367, V[] _rest363) => {
double a_370 = 0;
double r_371 = 0;
a_370 = (ToNum(i_368) * 2.4);
r_371 = (1.4 + (ToNum(Call(R_357, V.Undef)) * 2.2));
InvokeC(o_353, "push", ref _ic[35], Call(ball_13, V.Undef, Add(x_354, ((V)((FdLibm.Cos(a_370) * r_371)))), Add(y_355, ((V)((ToNum(Call(R_357, V.Undef)) * 3D)))), Add(z_356, ((V)((FdLibm.Sin(a_370) * r_371)))), Add(((V)(1.8)), Call(R_357, V.Undef)), (col_358 is var _t372 && Truthy(_t372) ? _t372 : ((V)((NumTruthy((ToNum(i_368) % 2D)) ? "#6fae5a" : "#86c46a")))), NewObj(3).Put("sy", ((V)(1.4))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
return default;
}, 1, "", true));
}, 7, "", true);
Set(N_21, "torch22", Fn((V _arrowThis380, int _argc373, V S_379, V _a376, V _a377, V _a378, V[] _rest374) => {
V ST_381 = default;
V SD_382 = default;
V SH_383 = default;
V piv_384 = default;
double TA_385 = 0;
V RT_386 = default;
ST_381 = ((V)("#8a8f94"));
SD_382 = Call(shade_18, V.Undef, ST_381, ((V)(0.72)));
SH_383 = ((V)("#eadcbe"));
piv_384 = Arr(((V)(7D)), ((V)(121D)), ((V)(7D)));
TA_385 = (-0.22);
RT_386 = Call(rotF_29, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_385)));
return NewObj(6).Put("w", ((V)(48D))).Put("d", ((V)(44D))).Put("glow", Fn((V _arrowThis393, int _argc387, V _a389, V _a390, V _a391, V _a392, V[] _rest388) => {
return NewObj(2).Put("y", ((V)(120D))).Put("r", ((V)(72D))).V;
}, 0, "glow", true)).Put("anim", Fn((V _arrowThis401, int _argc394, V p_400, V _a397, V _a398, V _a399, V[] _rest395) => {
V q_402 = default;
V v_403 = default;
q_402 = Call(P2_44, V.Undef, Call(p_400, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))));
v_403 = Fn((V _arrowThis411, int _argc404, V a_410, V _a407, V _a408, V _a409, V[] _rest405) => {
return ((V)(JsStrBuf.Begin().V(a_410).S(" ").V(q_402).End()));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1.2)), ((V)(0D)), ((V)((-0.9))), ((V)(0.4)), ((V)(0D))), "map", ref _ic[36], v_403), "join", ref _ic[37], ((V)(";")))).S("\" dur=\"5.5s\" calcMode=\"spline\" keyTimes=\"0;0.2;0.45;0.65;0.85;1\" keySplines=\"0.4 0 0.6 1;0.4 0 0.6 1;0.4 0 0.6 1;0.4 0 0.6 1;0.4 0 0.6 1\" repeatCount=\"indefinite\"/>").End()));
return default;
}, 1, "anim", true)).Put("build", Fn((V _arrowThis418, int _argc412, V _a414, V _a415, V _a416, V _a417, V[] _rest413) => {
V o_419 = default;
V on_420 = default;
V PO_421 = default;
V GN_422 = default;
V SHD_423 = default;
V fnT_424 = default;
V fnF_425 = default;
o_419 = Arr();
on_420 = Call(glue_48, V.Undef, o_419);
InvokeC(o_419, "push", ref _ic[38], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(3D)), ST_381, Call(M__38, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.82))))).V)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(3.4)), ((V)(2.4)), SD_382, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)));
PO_421 = Call(pipe_31, V.Undef, Arr(Arr(((V)(0D)), ((V)(5.4)), ((V)(0D))), Arr(((V)(0.8)), ((V)(48D)), ((V)(0.4))), Arr(((V)((-1.3))), ((V)(92D)), ((V)(0.6))), Arr(((V)((-0.6))), ((V)(104D)), ((V)(1D)))), ((V)(1D)), ST_381, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(8D))).V));
InvokeC(PO_421, "forEach", ref _ic[40], Fn((V _arrowThis433, int _argc426, V s_432, V _a429, V _a430, V _a431, V[] _rest427) => {
return InvokeC(o_419, "push", ref _ic[39], s_432);
}, 1, "", true));
Call(on_420, V.Undef, GetIdx(PO_421, 1D), Arr(Call(cyl_12, V.Undef, ((V)(0.3)), ((V)(60D)), ((V)(0.5)), ((V)(1.6)), ((V)(4.6)), ((V)("#b9bec4")), Call(PL_40, V.Undef, NewObj(1).Put("n", ((V)(8D))).V))));
GN_422 = Call(pipe_31, V.Undef, Arr(Arr(((V)((-0.6))), ((V)(104D)), ((V)(1D))), Arr(((V)((-0.2))), ((V)(111D)), ((V)(2.4))), Arr(((V)(2.4)), ((V)(117D)), ((V)(4.6))), Arr(((V)(5.6)), ((V)(120.4)), ((V)(6.4)))), ((V)(1.35)), ((V)("#6f7479")), Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(8D))).V));
Call(on_420, V.Undef, GetIdx(PO_421, 2D), GN_422);
Call(on_420, V.Undef, GetIdx(GN_422, 0D), Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis441, int _argc434, V i_440, V _a437, V _a438, V _a439, V[] _rest435) => {
return Call(cyl_12, V.Undef, ((V)(((-0.6) + (ToNum(i_440) * 0.15)))), ((V)((105D + (ToNum(i_440) * 2.2)))), ((V)((1D + (ToNum(i_440) * 0.45)))), ((V)(1.75)), ((V)(0.8)), ((V)("#5c6166")), Call(M__38, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true)));
Call(on_420, V.Undef, GetIdx(GN_422, 1D), Arr(Call(cyl_12, V.Undef, ((V)(0.6)), ((V)(113D)), ((V)(3.2)), ((V)(1.75)), ((V)(0.8)), ((V)("#5c6166")), Call(M__38, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V)), Call(cyl_12, V.Undef, ((V)(1.6)), ((V)(115.4)), ((V)(4D)), ((V)(1.75)), ((V)(0.8)), ((V)("#5c6166")), Call(M__38, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V))));
SHD_423 = CallT(on_420, V.Undef, GetIdx(GN_422, 2D), Arr(Call(tilt_27, V.Undef, Call(cyl_12, V.Undef, ((V)(7D)), ((V)(118D)), ((V)(7D)), ((V)(6D)), ((V)(13D)), SH_383, NewObj(3).Put("n", ((V)(22D))).Put("mat", ((V)("pl"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.45))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.95))), Arr(((V)(13D)), ((V)(0D)), ((V)(2.25))))).V), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_385)), piv_384))).Get(0);
fnT_424 = Call(RT_386, V.Undef, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
fnF_425 = Call(RT_386, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_420, V.Undef, SHD_423, Arr(Call(tilt_27, V.Undef, Call(band_50, V.Undef, ((V)(7D)), ((V)(129.6)), ((V)(7D)), ((V)(13.45)), ((V)(1.4)), ((V)("#d9b46a")), NewObj(1).Put("n", ((V)(24D))).V), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_385)), piv_384), Call(tilt_27, V.Undef, Call(cyl_12, V.Undef, ((V)(7D)), ((V)(131D)), ((V)(7D)), ((V)(12.2)), ((V)(0.3)), ((V)("#fff2c2")), Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_385)), piv_384)), fnT_424);
Call(on_420, V.Undef, SHD_423, Call(tiltAll_28, V.Undef, Call(pipe_31, V.Undef, Arr(Arr(((V)(8D)), ((V)(121.6)), ((V)(12.9))), Arr(((V)(6D)), ((V)(124.4)), ((V)(15.4))), Arr(((V)(8.4)), ((V)(126.6)), ((V)(17.6))), Arr(((V)(7.2)), ((V)(129.4)), ((V)(20D)))), ((V)(0.28)), ((V)("#6a5a40")), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_385)), piv_384), fnF_425);
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(((V)(0D)), ((V)(1D)), ((V)((-12D)))), Arr(((V)((-6D))), ((V)(0.6)), ((V)((-18D)))), Arr(((V)((-14D))), ((V)(0.6)), ((V)((-20D))))), ((V)(0.7)), ((V)("#3a3b40")), Call(PL_40, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), "forEach", ref _ic[42], Fn((V _arrowThis449, int _argc442, V s_448, V _a445, V _a446, V _a447, V[] _rest443) => {
return InvokeC(o_419, "push", ref _ic[41], s_448);
}, 1, "", true));
InvokeC(o_419, "push", ref _ic[43], Call(box_11, V.Undef, ((V)((-8D))), ((V)(0D)), ((V)((-18.6))), ((V)(3D)), ((V)(1.8)), ((V)(5D)), ((V)("#f2efe6")), Call(PL_40, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("yaw", ((V)(0.5))).V)));
return o_419;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis457, int _argc450, V c_456, V _a453, V _a454, V _a455, V[] _rest451) => {
V tc_458 = default;
V k_459 = default;
tc_458 = InvokeSpread(c_456, "p", new ArrBuilder().Spread(Call(rp_47, V.Undef, Call(rotF_29, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.22)))), piv_384, Arr(((V)(7D)), ((V)(131.4)), ((V)(7D))))).V);
k_459 = GetC(c_456, "k", ref _ic[44]);
return NewObj(2).Put("defs", Call(RG_51, V.Undef, ((V)("q22tg")), ((V)("#fff6cc")), ((V)("#ffd27a")), ((V)(0.95)))).Put("front", Call(ell_52, V.Undef, c_456, tc_458, ((V)((13D * ToNum(k_459)))), ((V)((6D * ToNum(k_459)))), ((V)("url(#q22tg)")), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.75;0.95;0.35;0.9;0.6;0.95;0.2;0.85;0.75")), ((V)(2.6))), ((V)(0.8)))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "tripod22", Fn((V _arrowThis467, int _argc460, V S_466, V _a463, V _a464, V _a465, V[] _rest461) => {
V WD_468 = default;
V LIN_469 = default;
WD_468 = ((V)("#c08a52"));
LIN_469 = ((V)("#f6ecd4"));
return NewObj(6).Put("w", ((V)(60D))).Put("d", ((V)(56D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis476, int _argc470, V _a472, V _a473, V _a474, V _a475, V[] _rest471) => {
return NewObj(2).Put("y", ((V)(104D))).Put("r", ((V)(80D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis483, int _argc477, V _a479, V _a480, V _a481, V _a482, V[] _rest478) => {
V o_484 = default;
V on_485 = default;
V SH_486 = default;
o_484 = Arr();
on_485 = Call(glue_48, V.Undef, o_484);
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis494, int _argc487, V i_493, V _a490, V _a491, V _a492, V[] _rest488) => {
double t_495 = 0;
double fx_496 = 0;
double fz_497 = 0;
V L_498 = default;
t_495 = ((PI_22 / 2D) + (((ToNum(i_493) * 2D) * PI_22) / 3D));
fx_496 = (FdLibm.Cos(t_495) * 24D);
fz_497 = (FdLibm.Sin(t_495) * 24D);
L_498 = Call(rod_30, V.Undef, Arr(((V)(fx_496)), ((V)(0D)), ((V)(fz_497))), Arr(((V)((FdLibm.Cos(t_495) * 4.5))), ((V)(77.4)), ((V)((FdLibm.Sin(t_495) * 4.5)))), ((V)(1.5)), WD_468, Call(W__37, V.Undef, NewObj(1).Put("n", ((V)(8D))).V));
InvokeC(o_484, "push", ref _ic[45], L_498);
Call(on_485, V.Undef, L_498, Arr(Call(ball_13, V.Undef, ((V)(fx_496)), ((V)((-0.6))), ((V)(fz_497)), ((V)(1.9)), Call(shade_18, V.Undef, WD_468, ((V)(0.7))), NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.6))).Put("shine", ((V)(0D))).V)));
return default;
}, 1, "", true));
InvokeC(o_484, "push", ref _ic[46], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(78D)), ((V)(0D)), ((V)(5.6)), ((V)(7D)), BR_25, Call(M__38, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.6))))).V)), Call(rod_30, V.Undef, Arr(((V)(0D)), ((V)(85D)), ((V)(0D))), Arr(((V)(0D)), ((V)(93D)), ((V)(0D))), ((V)(0.8)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
SH_486 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(93D)), ((V)(0D)), ((V)(19D)), ((V)(22D)), LIN_469, Call(em_42, V.Undef, NewObj(3).Put("n", ((V)(30D))).Put("noOut", ((V)(0D))).Put("mat", ((V)("fab"))).V));
InvokeC(o_484, "push", ref _ic[47], SH_486);
Call(on_485, V.Undef, SH_486, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(115D)), ((V)(0D)), ((V)(18.2)), ((V)(0.25)), ((V)("#f8d98a")), Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(26D))).V))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_485, V.Undef, SH_486, Arr(Call(rod_30, V.Undef, Arr(((V)(0D)), ((V)(93.6)), ((V)(19.1))), Arr(((V)(0D)), ((V)(114.4)), ((V)(19.1))), ((V)(0.25)), ((V)("#ddcca8")), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_485, V.Undef, SH_486, Arr(Call(band_50, V.Undef, ((V)(0D)), ((V)(93D)), ((V)(0D)), ((V)(19.15)), ((V)(1.4)), ((V)("#cbb690"))), Call(band_50, V.Undef, ((V)(0D)), ((V)(113.6)), ((V)(0D)), ((V)(19.15)), ((V)(1.4)), ((V)("#cbb690")))));
Call(on_485, V.Undef, SH_486, Arr(Call(rod_30, V.Undef, Arr(((V)(9D)), ((V)(92.6)), ((V)(6D))), Arr(((V)(9D)), ((V)(85D)), ((V)(6D))), ((V)(0.25)), BR_25, Call(M__38, V.Undef, NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V)), Call(ball_13, V.Undef, ((V)(9D)), ((V)(83.6)), ((V)(6D)), ((V)(1D)), BR_25, Call(M__38, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V))));
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(((V)((-24D))), ((V)(0.6)), ((V)((-16D)))), Arr(((V)((-28D))), ((V)(0.6)), ((V)((-21D)))), Arr(((V)((-34D))), ((V)(0.6)), ((V)((-24D))))), ((V)(0.6)), ((V)("#3a3b40")), Call(PL_40, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), "forEach", ref _ic[49], Fn((V _arrowThis506, int _argc499, V s_505, V _a502, V _a503, V _a504, V[] _rest500) => {
return InvokeC(o_484, "push", ref _ic[48], s_505);
}, 1, "", true));
return o_484;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis514, int _argc507, V c_513, V _a510, V _a511, V _a512, V[] _rest508) => {
return NewObj(2).Put("defs", Call(RG_51, V.Undef, ((V)("q22wg")), ((V)("#fff3cf")), ((V)("#ffcf7a")), ((V)(0.5)))).Put("under", Call(fxEll_32, V.Undef, c_513, ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(34D)), ((V)("url(#q22wg)")))).V;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "arc22", Fn((V _arrowThis522, int _argc515, V S_521, V _a518, V _a519, V _a520, V[] _rest516) => {
V MB_523 = default;
double BX_524 = 0;
double BZ_525 = 0;
double DX_526 = 0;
double DZ_527 = 0;
double DY_528 = 0;
V bez_529 = default;
MB_523 = ((V)("#f4f1ec"));
BX_524 = (-40D);
BZ_525 = (-8D);
DX_526 = 30D;
DZ_527 = 8D;
DY_528 = 92D;
bez_529 = Fn((V _arrowThis537, int _argc530, V t_536, V _a533, V _a534, V _a535, V[] _rest531) => {
V P_538 = default;
double u_539 = 0;
P_538 = Arr(Arr(((V)(BX_524)), ((V)(12D)), ((V)(BZ_525))), Arr(((V)(BX_524)), ((V)(156D)), ((V)(BZ_525))), Arr(((V)(DX_526)), ((V)(158D)), ((V)(DZ_527))), Arr(((V)(DX_526)), ((V)((DY_528 + 14D))), ((V)(DZ_527))));
u_539 = (1D - ToNum(t_536));
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[50], Fn((V _arrowThis547, int _argc540, V k_546, V _a543, V _a544, V _a545, V[] _rest541) => {
return ((V)(((((((u_539 * u_539) * u_539) * ToNum(GetK(GetIdx(P_538, 0D), k_546))) + ((((3D * u_539) * u_539) * ToNum(t_536)) * ToNum(GetK(GetIdx(P_538, 1D), k_546)))) + ((((3D * u_539) * ToNum(t_536)) * ToNum(t_536)) * ToNum(GetK(GetIdx(P_538, 2D), k_546)))) + (((ToNum(t_536) * ToNum(t_536)) * ToNum(t_536)) * ToNum(GetK(GetIdx(P_538, 3D), k_546))))));
}, 1, "", true));
return default;
}, 1, "", true);
return NewObj(5).Put("w", ((V)(100D))).Put("d", ((V)(48D))).Put("glow", Fn((V _arrowThis554, int _argc548, V _a550, V _a551, V _a552, V _a553, V[] _rest549) => {
return NewObj(2).Put("y", ((V)(96D))).Put("r", ((V)(86D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis561, int _argc555, V _a557, V _a558, V _a559, V _a560, V[] _rest556) => {
V o_562 = default;
V on_563 = default;
V BS_564 = default;
V DM_565 = default;
o_562 = Arr();
on_563 = Call(glue_48, V.Undef, o_562);
BS_564 = Call(box_11, V.Undef, ((V)(BX_524)), ((V)(0D)), ((V)(BZ_525)), ((V)(26D)), ((V)(11D)), ((V)(26D)), MB_523, NewObj(3).Put("r", ((V)(2.6))).Put("mat", ((V)("cer"))).Put("bev", ((V)(1.2))).V);
InvokeC(o_562, "push", ref _ic[51], BS_564);
Call(on_563, V.Undef, BS_564, Arr(Call(rod_30, V.Undef, Arr(((V)((BX_524 - 9D))), ((V)(11.05)), ((V)((BZ_525 - 6D)))), Arr(((V)((BX_524 + 2D))), ((V)(11.05)), ((V)((BZ_525 + 4D)))), ((V)(0.22)), ((V)("#b9b2a6")), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V), Call(rod_30, V.Undef, Arr(((V)((BX_524 + 2D))), ((V)(11.05)), ((V)((BZ_525 + 4D)))), Arr(((V)((BX_524 + 10D))), ((V)(11.05)), ((V)((BZ_525 + 1D)))), ((V)(0.18)), ((V)("#c4beb2")), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(o_562, "push", ref _ic[52], Call(cyl_12, V.Undef, ((V)(BX_524)), ((V)(11D)), ((V)(BZ_525)), ((V)(2.8)), ((V)(3.4)), CH_24, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
InvokeC(Call(pipe_31, V.Undef, Call(rep_43, V.Undef, ((V)(13D)), Fn((V _arrowThis581, int _argc574, V i_580, V _a577, V _a578, V _a579, V[] _rest575) => {
return Call(bez_529, V.Undef, ((V)((ToNum(i_580) / 12D))));
}, 1, "", true)), ((V)(1.3)), CH_24, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), "forEach", ref _ic[54], Fn((V _arrowThis573, int _argc566, V s_572, V _a569, V _a570, V _a571, V[] _rest567) => {
return InvokeC(o_562, "push", ref _ic[53], s_572);
}, 1, "", true));
DM_565 = Call(cyl_12, V.Undef, ((V)(DX_526)), ((V)(DY_528)), ((V)(DZ_527)), ((V)(14D)), ((V)(14D)), CH_24, Call(M__38, V.Undef, NewObj(3).Put("n", ((V)(26D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(13D)), ((V)(0D)), ((V)(0.25))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.08))))).V));
InvokeC(o_562, "push", ref _ic[55], DM_565);
Call(on_563, V.Undef, DM_565, Arr(Call(cyl_12, V.Undef, ((V)(DX_526)), ((V)((DY_528 - 0.5))), ((V)(DZ_527)), ((V)(13.4)), ((V)(0.5)), ((V)("#fff1c0")), Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(26D))).V))));
InvokeC(o_562, "push", ref _ic[56], Call(ball_13, V.Undef, ((V)((BX_524 + 1.3))), ((V)(40D)), ((V)(BZ_525)), ((V)(2D)), ((V)("#2a2b30")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(((V)(BX_524)), ((V)(1D)), ((V)((BZ_525 - 13D)))), Arr(((V)((BX_524 - 6D))), ((V)(0.6)), ((V)((BZ_525 - 18D)))), Arr(((V)((BX_524 - 8D))), ((V)(0.6)), ((V)((BZ_525 - 24D))))), ((V)(0.6)), ((V)("#3a3b40")), Call(PL_40, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), "forEach", ref _ic[58], Fn((V _arrowThis589, int _argc582, V s_588, V _a585, V _a586, V _a587, V[] _rest583) => {
return InvokeC(o_562, "push", ref _ic[57], s_588);
}, 1, "", true));
return o_562;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis597, int _argc590, V c_596, V _a593, V _a594, V _a595, V[] _rest591) => {
V a_598 = default;
V b_599 = default;
V fl_600 = default;
V k_601 = default;
a_598 = InvokeC(c_596, "p", ref _ic[59], ((V)((DX_526 - 13D))), ((V)((DY_528 - 0.5))), ((V)(DZ_527)));
b_599 = InvokeC(c_596, "p", ref _ic[60], ((V)((DX_526 + 13D))), ((V)((DY_528 - 0.5))), ((V)(DZ_527)));
fl_600 = InvokeC(c_596, "p", ref _ic[61], ((V)(DX_526)), ((V)(0D)), ((V)(DZ_527)));
k_601 = GetC(c_596, "k", ref _ic[62]);
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"q22ac\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff4cc\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#fff4cc\" stop-opacity=\"0\"/></linearGradient>").V(Call(RG_51, V.Undef, ((V)("q22ap")), ((V)("#fff1c4")), ((V)("#ffd27a")), ((V)(0.55)))).End()))).Put("under", Call(fxEll_32, V.Undef, c_596, ((V)(DX_526)), ((V)(0.2)), ((V)(DZ_527)), ((V)(30D)), ((V)("url(#q22ap)")))).Put("front", ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_44, V.Undef, a_598)).S("L").V(Call(f1_20, V.Undef, ((V)((ToNum(GetIdx(fl_600, 0D)) - (30D * ToNum(k_601))))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetIdx(fl_600, 1D)) - (6D * ToNum(k_601))))))).S("H").V(Call(f1_20, V.Undef, Add(GetIdx(fl_600, 0D), ((V)((30D * ToNum(k_601))))))).S("L").V(Call(P2_44, V.Undef, b_599)).S("Z\" fill=\"url(#q22ac)\" opacity=\"0.7\"/>").End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
ST62_57 = Arr(Arr(((V)(11D)), ((V)(15D)), ((V)(0.6))), Arr(((V)(13.5)), ((V)(19D)), ((V)((-1D)))), Arr(((V)(9D)), ((V)(13D)), ((V)(1.2))), Arr(((V)(12D)), ((V)(21D)), ((V)(0D))), Arr(((V)(8D)), ((V)(12D)), ((V)((-0.6)))), Arr(((V)(10.5)), ((V)(17D)), ((V)(0.5))));
Set(N_21, "alab22", Fn((V _arrowThis609, int _argc602, V S_608, V _a605, V _a606, V _a607, V[] _rest603) => {
V BRZ_610 = default;
V AL_611 = default;
V lay_612 = default;
BRZ_610 = ((V)("#7a5534"));
AL_611 = Arr(((V)("#fbe8c8")), ((V)("#f7dcb6")), ((V)("#fdeed6")));
lay_612 = Fn((V _arrowThis619, int _argc613, V _a615, V _a616, V _a617, V _a618, V[] _rest614) => {
V y_620 = default;
y_620 = ((V)(4.6));
return InvokeC(ST62_57, "map", ref _ic[63], Fn((V _arrowThis635, int _argc621, V _a623, V i_627, V _a625, V _a626, V[] _rest622) => {
V s_636 = default;
V r_630 = default;
V h_632 = default;
V dx_634 = default;
{ V _t628 = ListOf(_a623);
{ V _t629 = GetIdx(_t628, 0D);
r_630 = _t629; }
{ V _t631 = GetIdx(_t628, 1D);
h_632 = _t631; }
{ V _t633 = GetIdx(_t628, 2D);
dx_634 = _t633; }
}
s_636 = NewObj(4).Put("r", r_630).Put("h", h_632).Put("dx", dx_634).Put("y", y_620).V;
y_620 = Add(y_620, Add(h_632, ((V)(2.4))));
return s_636;
return default;
}, 2, "", true));
return default;
}, 0, "", true);
return NewObj(6).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis643, int _argc637, V _a639, V _a640, V _a641, V _a642, V[] _rest638) => {
return NewObj(2).Put("y", ((V)(70D))).Put("r", ((V)(78D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis650, int _argc644, V _a646, V _a647, V _a648, V _a649, V[] _rest645) => {
V o_651 = default;
o_651 = Arr();
InvokeC(o_651, "push", ref _ic[64], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(4.6)), BRZ_610, Call(M__38, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4.6)), ((V)(0D)), ((V)(0.9))))).V)));
InvokeC(Call(lay_612, V.Undef), "forEach", ref _ic[79], Fn((V _arrowThis660, int _argc652, V s_658, V i_659, V _a656, V _a657, V[] _rest653) => {
InvokeC(o_651, "push", ref _ic[74], Call(cyl_12, V.Undef, GetC(s_658, "dx", ref _ic[65]), GetC(s_658, "y", ref _ic[66]), ((V)(0D)), GetC(s_658, "r", ref _ic[67]), GetC(s_658, "h", ref _ic[68]), GetIdx(AL_611, (ToNum(i_659) % 3D)), Call(em_42, V.Undef, NewObj(5).Put("n", ((V)(24D))).Put("noOut", ((V)(0D))).Put("mat", ((V)("cer"))).Put("rz", ((V)((ToNum(GetC(s_658, "r", ref _ic[69])) * 0.86)))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)((ToNum(GetC(s_658, "h", ref _ic[70])) * 0.18))), ((V)(0D)), ((V)(0.9))), Arr(((V)((ToNum(GetC(s_658, "h", ref _ic[71])) * 0.5))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(GetC(s_658, "h", ref _ic[72])) * 0.82))), ((V)(0D)), ((V)(0.9))), Arr(GetC(s_658, "h", ref _ic[73]), ((V)(0D)), ((V)(0.5))))).V)));
InvokeC(o_651, "push", ref _ic[78], Call(cyl_12, V.Undef, ((V)((ToNum(GetC(s_658, "dx", ref _ic[75])) * 0.5))), Add(GetC(s_658, "y", ref _ic[76]), GetC(s_658, "h", ref _ic[77])), ((V)(0D)), ((V)(3.4)), ((V)(2.4)), BRZ_610, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
return default;
}, 2, "", true));
return o_651;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis668, int _argc661, V c_667, V _a664, V _a665, V _a666, V[] _rest662) => {
V k_669 = default;
JsStrBuf f_670 = null;
k_669 = GetC(c_667, "k", ref _ic[80]);
f_670 = new JsStrBuf("");
InvokeC(Call(lay_612, V.Undef), "forEach", ref _ic[87], Fn((V _arrowThis679, int _argc671, V s_677, V i_678, V _a675, V _a676, V[] _rest672) => {
V q_680 = default;
q_680 = InvokeC(c_667, "p", ref _ic[84], GetC(s_677, "dx", ref _ic[81]), Add(GetC(s_677, "y", ref _ic[82]), ((V)((ToNum(GetC(s_677, "h", ref _ic[83])) / 2D)))), ((V)(0D)));
f_670.V(Call(ell_52, V.Undef, c_667, q_680, ((V)(((ToNum(GetC(s_677, "r", ref _ic[85])) * 0.8) * ToNum(k_669)))), ((V)(((ToNum(GetC(s_677, "h", ref _ic[86])) * 0.42) * ToNum(k_669)))), ((V)("url(#q22al)")), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.25;0.85;0.25")), ((V)(4.2)), ((V)(H681(((-ToNum(i_678)) * 0.7))))), ((V)(0.5))));
return default;
}, 2, "", true));
return NewObj(2).Put("defs", Call(RG_51, V.Undef, ((V)("q22al")), ((V)("#ffffff")), ((V)("#ffe2b0")), ((V)(0.9)))).Put("front", ((V)(f_670.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "bio22", Fn((V _arrowThis689, int _argc682, V S_688, V _a685, V _a686, V _a687, V[] _rest683) => {
V POT_690 = default;
V hel_691 = default;
POT_690 = ((V)("#2b3436"));
hel_691 = FnTup((V _arrowThis699, int _argc692, V t_698, V _a695, V _a696, V _a697, V[] _rest693) => {
double a_700 = 0;
a_700 = ((ToNum(t_698) * 4.2) * PI_22);
return new Tup(((V)((FdLibm.Cos(a_700) * 6D))), ((V)((19D + (ToNum(t_698) * 90D)))), ((V)((FdLibm.Sin(a_700) * 6D))));
return default;
}, 1, "", true);
return NewObj(6).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis707, int _argc701, V _a703, V _a704, V _a705, V _a706, V[] _rest702) => {
return NewObj(3).Put("y", ((V)(64D))).Put("r", ((V)(80D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis714, int _argc708, V _a710, V _a711, V _a712, V _a713, V[] _rest709) => {
V o_715 = default;
V on_716 = default;
V R_717 = default;
V PT_718 = default;
V V_719 = default;
V back_720 = default;
V front_721 = default;
V LV_722 = default;
V MU_723 = default;
o_715 = Arr();
on_716 = Call(glue_48, V.Undef, o_715);
R_717 = Call(R0_46, V.Undef, ((V)("bio")));
PT_718 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(15D)), ((V)(16D)), POT_690, NewObj(3).Put("n", ((V)(26D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D))))).V);
InvokeC(o_715, "push", ref _ic[88], PT_718);
Call(on_716, V.Undef, PT_718, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(14.3)), ((V)(1.2)), ((V)("#38c98a")), Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(24D))).V))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
V_719 = Call(rep_43, V.Undef, ((V)(25D)), FnTup((V _arrowThis731, int _argc724, V i_730, V _a727, V _a728, V _a729, V[] _rest725) => {
return CallT(hel_691, V.Undef, ((V)((ToNum(i_730) / 24D))));
}, 1, "", true));
back_720 = Arr();
front_721 = Arr();
{
double i_732 = 0;
i_732 = 0D;
while (true) {
if (!((i_732 < 24D))) break;
InvokeC((LtN(Add(GetIdx(GetIdx(V_719, i_732), 2D), GetIdx(GetIdx(V_719, (i_732 + 1D)), 2D)), 0D) ? back_720 : front_721), "push", ref _ic[89], Call(rod_30, V.Undef, GetIdx(V_719, i_732), GetIdx(V_719, (i_732 + 1D)), ((V)(0.75)), ((V)("#1f6b4a")), NewObj(1).Put("n", ((V)(5D))).V));
i_732++;
}
}
LV_722 = Call(rep_43, V.Undef, ((V)(16D)), Fn((V _arrowThis741, int _argc734, V i_740, V _a737, V _a738, V _a739, V[] _rest735) => {
double t_742 = 0;
Tup p_743 = default;
double a_744 = 0;
t_742 = (ToNum(Add(i_740, ((V)(0.5)))) / 16D);
p_743 = CallT(hel_691, V.Undef, ((V)(t_742)));
a_744 = ((t_742 * 4.2) * PI_22);
return Call(ball_13, V.Undef, Add(p_743.Get(0), ((V)((FdLibm.Cos(a_744) * 2.2)))), p_743.Get(1), Add(p_743.Get(2), ((V)((FdLibm.Sin(a_744) * 2.2)))), ((V)(2.2)), ((V)((NumTruthy((ToNum(i_740) % 2D)) ? "#62f2c4" : "#9affdc"))), Call(em_42, V.Undef, NewObj(5).Put("sx", ((V)(1.5))).Put("sy", ((V)(0.55))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("yaw", ((V)((-a_744)))).V));
return default;
}, 1, "", true));
MU_723 = InvokeC(Arr(Arr(((V)(0.22)), ((V)("#7fd8ff"))), Arr(((V)(0.55)), ((V)("#b48cff"))), Arr(((V)(0.82)), ((V)("#7fd8ff")))), "map", ref _ic[90], Fn((V _arrowThis756, int _argc745, V _a747, V _a748, V _a749, V _a750, V[] _rest746) => {
Tup p_757 = default;
V t_753 = default;
V col_755 = default;
{ V _t751 = ListOf(_a747);
{ V _t752 = GetIdx(_t751, 0D);
t_753 = _t752; }
{ V _t754 = GetIdx(_t751, 1D);
col_755 = _t754; }
}
p_757 = CallT(hel_691, V.Undef, t_753);
return Call(cyl_12, V.Undef, ((V)((ToNum(p_757.Get(0)) * 1.3))), p_757.Get(1), ((V)((ToNum(p_757.Get(2)) * 1.3))), ((V)(2.6)), ((V)(2.2)), col_755, Call(em_42, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.4)), ((V)(0D)), ((V)(0.8))), Arr(((V)(2.2)), ((V)(0D)), ((V)(0.2))))).V));
return default;
}, 1, "", true));
Call(on_716, V.Undef, PT_718, InvokeC(back_720, "concat", ref _ic[93], InvokeC(LV_722, "filter", ref _ic[91], Fn((V _arrowThis766, int _argc758, V s_764, V i_765, V _a762, V _a763, V[] _rest759) => {
return ((FdLibm.Sin((((ToNum(Add(i_765, ((V)(0.5)))) / 16D) * 4.2) * PI_22)) < 0D) ? V.True : V.False);
}, 2, "", true)), front_721, InvokeC(LV_722, "filter", ref _ic[92], Fn((V _arrowThis775, int _argc767, V s_773, V i_774, V _a771, V _a772, V[] _rest768) => {
return ((FdLibm.Sin((((ToNum(Add(i_774, ((V)(0.5)))) / 16D) * 4.2) * PI_22)) >= 0D) ? V.True : V.False);
}, 2, "", true)), MU_723));
Call(on_716, V.Undef, PT_718, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(17.2)), ((V)(0D)), ((V)(10.6)), ((V)(96D)), ((V)("#d8fbff")), NewObj(3).Put("n", ((V)(24D))).Put("op", ((V)(0.2))).Put("shine", ((V)(1D))).V)));
Call(on_716, V.Undef, PT_718, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(113.2)), ((V)(0D)), ((V)(11.6)), ((V)(3D)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(116.2)), ((V)(0D)), ((V)(7D)), ((V)(0.6)), ((V)("#9affe8")), Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(18D))).V))));
return o_715;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis783, int _argc776, V c_782, V _a779, V _a780, V _a781, V[] _rest777) => {
V R_784 = default;
V k_785 = default;
JsStrBuf f_786 = null;
V path_787 = default;
R_784 = Call(R0_46, V.Undef, ((V)("spore")));
k_785 = GetC(c_782, "k", ref _ic[94]);
f_786 = new JsStrBuf("");
Call(rep_43, V.Undef, ((V)(9D)), Fn((V _arrowThis795, int _argc788, V i_794, V _a791, V _a792, V _a793, V[] _rest789) => {
double x_796 = 0;
double z_797 = 0;
V a_798 = default;
V b_799 = default;
double d_800 = 0;
double bg_801 = 0;
x_796 = ((ToNum(Call(R_784, V.Undef)) - 0.5) * 12D);
z_797 = ((ToNum(Call(R_784, V.Undef)) - 0.5) * 10D);
a_798 = InvokeC(c_782, "p", ref _ic[95], ((V)(x_796)), ((V)(22D)), ((V)(z_797)));
b_799 = InvokeC(c_782, "p", ref _ic[96], ((V)(x_796)), ((V)(108D)), ((V)(z_797)));
d_800 = H681((5D + (ToNum(Call(R_784, V.Undef)) * 3D)));
bg_801 = H681(((-ToNum(Call(R_784, V.Undef))) * 6D));
f_786.S("<circle cx=\"").V(Call(f1_20, V.Undef, GetIdx(a_798, 0D))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetIdx(a_798, 1D))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(k_785)))))).S("\" fill=\"#c8fff2\" opacity=\"0\">").V(Call(an_35, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetIdx(a_798, 1D))).S(";").V(Call(f1_20, V.Undef, GetIdx(b_799, 1D))).End())), ((V)(d_800)), ((V)(bg_801)))).V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;0.9;0.9;0")), ((V)(d_800)), ((V)(bg_801)))).S("</circle>");
return default;
}, 1, "", true));
path_787 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_43, V.Undef, ((V)(25D)), Fn((V _arrowThis809, int _argc802, V i_808, V _a805, V _a806, V _a807, V[] _rest803) => {
return Call(P2_44, V.Undef, InvokeSpread(c_782, "p", new ArrBuilder().Spread(Call(hel_691, V.Undef, ((V)((ToNum(i_808) / 24D))))).V));
}, 1, "", true)), "join", ref _ic[97], ((V)("L")))).End()));
f_786.S("<circle r=\"").V(Call(f1_20, V.Undef, ((V)((2.4 * ToNum(k_785)))))).S("\" fill=\"#e8fff8\" opacity=\"0.9\"><animateMotion path=\"").V(path_787).S("\" dur=\"3.6s\" repeatCount=\"indefinite\"/>").V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), ((V)(3.6)))).S("</circle>");
return NewObj(1).Put("front", ((V)(f_786.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "trestle22", Fn((V _arrowThis817, int _argc810, V S_816, V _a813, V _a814, V _a815, V[] _rest811) => {
V PLY_818 = default;
V PD_819 = default;
V PN_820 = default;
double W_821 = 0;
double Dp_822 = 0;
double TY_823 = 0;
PLY_818 = ((V)("#dcbd8c"));
PD_819 = Call(shade_18, V.Undef, PLY_818, ((V)(0.74)));
PN_820 = ((V)("#c9a06a"));
W_821 = 124D;
Dp_822 = 34D;
TY_823 = 48D;
return NewObj(5).Put("w", ((V)((W_821 + 4D)))).Put("d", ((V)((Dp_822 + 6D)))).Put("topH", ((V)((TY_823 + 2.2)))).Put("topW", ((V)(70D))).Put("build", Fn((V _arrowThis830, int _argc824, V _a826, V _a827, V _a828, V _a829, V[] _rest825) => {
V o_831 = default;
V on_832 = default;
V R_833 = default;
V TP_834 = default;
o_831 = Arr();
on_832 = Call(glue_48, V.Undef, o_831);
R_833 = Call(R0_46, V.Undef, ((V)("ply")));
InvokeC(Arr(((V)((-44D))), ((V)(44D))), "forEach", ref _ic[104], Fn((V _arrowThis842, int _argc835, V x_841, V _a838, V _a839, V _a840, V[] _rest836) => {
InvokeC(o_831, "push", ref _ic[98], Call(box_11, V.Undef, x_841, ((V)((TY_823 - 4D))), ((V)(0D)), ((V)(6D)), ((V)(4D)), ((V)((Dp_822 - 6D))), PN_820, Call(W__37, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[101], Fn((V _arrowThis850, int _argc843, V sx_849, V _a846, V _a847, V _a848, V[] _rest844) => {
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[100], Fn((V _arrowThis858, int _argc851, V sz_857, V _a854, V _a855, V _a856, V[] _rest852) => {
return InvokeC(o_831, "push", ref _ic[99], Call(rod_30, V.Undef, Arr(Add(x_841, ((V)((ToNum(sx_849) * 2.2)))), ((V)((TY_823 - 4.5))), ((V)((ToNum(sz_857) * 11D)))), Arr(Add(x_841, ((V)((ToNum(sx_849) * 7.5)))), ((V)(0D)), ((V)((ToNum(sz_857) * 14D)))), ((V)(1.4)), Call(shade_18, V.Undef, PN_820, ((V)(0.92))), Call(W__37, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[103], Fn((V _arrowThis866, int _argc859, V sx_865, V _a862, V _a863, V _a864, V[] _rest860) => {
return InvokeC(o_831, "push", ref _ic[102], Call(rod_30, V.Undef, Arr(Add(x_841, ((V)((ToNum(sx_865) * 5.2)))), ((V)(14D)), ((V)((-13D)))), Arr(Add(x_841, ((V)((ToNum(sx_865) * 5.2)))), ((V)(14D)), ((V)(13D))), ((V)(0.9)), Call(shade_18, V.Undef, PN_820, ((V)(0.84))), Call(W__37, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
TP_834 = Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_823)), ((V)(0D)), ((V)(W_821)), ((V)(2.2)), ((V)(Dp_822)), PLY_818, Call(W__37, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("yaw", ((V)(0.02))).V));
InvokeC(o_831, "push", ref _ic[105], TP_834);
Call(on_832, V.Undef, TP_834, InvokeC(Arr(((V)(0.7)), ((V)(1.45))), "map", ref _ic[106], Fn((V _arrowThis874, int _argc867, V y_873, V _a870, V _a871, V _a872, V[] _rest868) => {
return Call(slabX_15, V.Undef, ((V)(0D)), Add(((V)(TY_823)), y_873), ((V)(((Dp_822 / 2D) + 0.9))), ((V)((W_821 - 4D))), ((V)(0.3)), ((V)(0.3)), PD_819, NewObj(3).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).Put("yaw", ((V)(0.02))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_832, V.Undef, TP_834, Arr(Call(cyl_12, V.Undef, ((V)(20D)), ((V)((TY_823 + 2.22))), ((V)(6D)), ((V)(4D)), ((V)(0.05)), ((V)("#8a5a30")), NewObj(3).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.3))).V), Call(cyl_12, V.Undef, ((V)(26D)), ((V)((TY_823 + 2.22))), ((V)((-3D))), ((V)(3.6)), ((V)(0.05)), ((V)("#8a5a30")), NewObj(3).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.25))).V), Call(box_11, V.Undef, ((V)((-30D))), ((V)((TY_823 + 2.22))), ((V)((-6D))), ((V)(9D)), ((V)(0.05)), ((V)(6D)), ((V)("#f2e27a")), NewObj(3).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).Put("yaw", ((V)(0.3))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(mug_55, V.Undef, o_831, ((V)(40D)), ((V)((TY_823 + 2.2))), ((V)(4D)), ((V)("#e86f5a")));
InvokeC(Arr(Arr(((V)("#f4efe4")), ((V)(0.1))), Arr(((V)("#bcd4f0")), ((V)((-0.12)))), Arr(((V)("#f4c9c9")), ((V)(0.22)))), "forEach", ref _ic[108], Fn((V _arrowThis887, int _argc875, V _a877, V i_881, V _a879, V _a880, V[] _rest876) => {
V col_884 = default;
V y_886 = default;
{ V _t882 = ListOf(_a877);
{ V _t883 = GetIdx(_t882, 0D);
col_884 = _t883; }
{ V _t885 = GetIdx(_t882, 1D);
y_886 = _t885; }
}
return InvokeC(o_831, "push", ref _ic[107], Call(box_11, V.Undef, ((V)(((-40D) + (ToNum(i_881) * 0.8)))), ((V)(((TY_823 + 2.2) + (ToNum(i_881) * 0.6)))), ((V)(4D)), ((V)(16D)), ((V)(0.6)), ((V)(10D)), col_884, Call(PL_40, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("yaw", y_886).V)));
}, 2, "", true));
InvokeC(o_831, "push", ref _ic[109], Call(arcW_16, V.Undef, ((V)((-22D))), ((V)((TY_823 + 2.2))), ((V)(8D)), ((V)(2D)), ((V)(2D)), ((V)(0.5)), ((V)(0.5)), ((V)(0D)), ((V)((2D * PI_22))), CH_24, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(box_11, V.Undef, ((V)((-18.6))), ((V)((TY_823 + 2.2))), ((V)(9.4)), ((V)(4.6)), ((V)(0.5)), ((V)(1.6)), ((V)("#c9a14a")), Call(M__38, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("yaw", ((V)(0.4))).V)));
return o_831;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "iron22", Fn((V _arrowThis895, int _argc888, V S_894, V _a891, V _a892, V _a893, V[] _rest889) => {
V IR_896 = default;
V GL_897 = default;
double W_898 = 0;
double Dp_899 = 0;
double H_900 = 0;
IR_896 = ((V)("#25262a"));
GL_897 = ((V)("#cfe6ee"));
W_898 = 118D;
Dp_899 = 28D;
H_900 = 56D;
return NewObj(5).Put("w", ((V)((W_898 + 4D)))).Put("d", ((V)((Dp_899 + 4D)))).Put("topH", ((V)((H_900 + 1.2)))).Put("topW", ((V)(66D))).Put("build", Fn((V _arrowThis907, int _argc901, V _a903, V _a904, V _a905, V _a906, V[] _rest902) => {
V o_908 = default;
V BK_909 = default;
o_908 = Arr();
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[111], Fn((V _arrowThis921, int _argc910, V _a912, V _a913, V _a914, V _a915, V[] _rest911) => {
V sx_918 = default;
V sz_920 = default;
{ V _t916 = ListOf(_a912);
{ V _t917 = GetIdx(_t916, 0D);
sx_918 = _t917; }
{ V _t919 = GetIdx(_t916, 1D);
sz_920 = _t919; }
}
return InvokeC(o_908, "push", ref _ic[110], Call(box_11, V.Undef, ((V)((ToNum(sx_918) * ((W_898 / 2D) - 1D)))), ((V)(0D)), ((V)((ToNum(sz_920) * ((Dp_899 / 2D) - 1D)))), ((V)(1.8)), ((V)(H_900)), ((V)(1.8)), IR_896, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((H_900 - 2D))), ((V)(11D))), "forEach", ref _ic[116], Fn((V _arrowThis929, int _argc922, V y_928, V _a925, V _a926, V _a927, V[] _rest923) => {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[113], Fn((V _arrowThis937, int _argc930, V sz_936, V _a933, V _a934, V _a935, V[] _rest931) => {
return InvokeC(o_908, "push", ref _ic[112], Call(slabX_15, V.Undef, ((V)(0D)), y_928, ((V)((ToNum(sz_936) * ((Dp_899 / 2D) - 1D)))), ((V)((W_898 - 3.6))), ((V)(1.8)), ((V)(1.4)), IR_896, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[115], Fn((V _arrowThis945, int _argc938, V sx_944, V _a941, V _a942, V _a943, V[] _rest939) => {
return InvokeC(o_908, "push", ref _ic[114], Call(box_11, V.Undef, ((V)((ToNum(sx_944) * ((W_898 / 2D) - 1D)))), y_928, ((V)(0D)), ((V)(1.4)), ((V)(1.8)), ((V)((Dp_899 - 3.6))), IR_896, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_908, "push", ref _ic[117], Call(box_11, V.Undef, ((V)(0D)), ((V)(12.8)), ((V)(0D)), ((V)((W_898 - 4D))), ((V)(0.9)), ((V)((Dp_899 - 4D))), GL_897, NewObj(3).Put("r", ((V)(0.8))).Put("op", ((V)(0.42))).Put("shine", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(H_900)), ((V)(0D)), ((V)((W_898 + 2D))), ((V)(1.2)), ((V)((Dp_899 + 2D))), GL_897, NewObj(3).Put("r", ((V)(1D))).Put("op", ((V)(0.45))).Put("shine", ((V)(1D))).V));
BK_909 = Call(cyl_12, V.Undef, ((V)((-30D))), ((V)(13.7)), ((V)(0D)), ((V)(9D)), ((V)(9D)), ((V)("#c9a06a")), Call(F__39, V.Undef, NewObj(3).Put("n", ((V)(20D))).Put("soft", ((V)(0D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V));
InvokeC(o_908, "push", ref _ic[118], BK_909);
Call(Call(glue_48, V.Undef, o_908), V.Undef, BK_909, Arr(Call(band_50, V.Undef, ((V)((-30D))), ((V)(18D)), ((V)(0D)), ((V)(9.05)), ((V)(1.4)), ((V)("#8a6440"))), Call(band_50, V.Undef, ((V)((-30D))), ((V)(21.6)), ((V)(0D)), ((V)(9.05)), ((V)(1D)), ((V)("#8a6440")))));
InvokeC(Arr(Arr(((V)("#2f5a8a")), ((V)(0D))), Arr(((V)("#e0b04c")), ((V)(0.1))), Arr(((V)("#c4643a")), ((V)((-0.08))))), "forEach", ref _ic[121], Fn((V _arrowThis958, int _argc946, V _a948, V i_952, V _a950, V _a951, V[] _rest947) => {
V col_955 = default;
V y_957 = default;
{ V _t953 = ListOf(_a948);
{ V _t954 = GetIdx(_t953, 0D);
col_955 = _t954; }
{ V _t956 = GetIdx(_t953, 1D);
y_957 = _t956; }
}
return InvokeC(Call(book_54, V.Undef, ((V)(26D)), ((V)((13.7 + (ToNum(i_952) * 2.6)))), ((V)(0D)), ((V)(22D)), ((V)(2.6)), ((V)(15D)), col_955, y_957), "forEach", ref _ic[120], Fn((V _arrowThis966, int _argc959, V s_965, V _a962, V _a963, V _a964, V[] _rest960) => {
return InvokeC(o_908, "push", ref _ic[119], s_965);
}, 1, "", true));
}, 2, "", true));
InvokeC(o_908, "push", ref _ic[122], Call(box_11, V.Undef, ((V)(28D)), ((V)((H_900 + 1.2))), ((V)(0D)), ((V)(20D)), ((V)(0.9)), ((V)(11D)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)), Call(arcW_16, V.Undef, ((V)(25D)), ((V)((H_900 + 2.1))), ((V)(0D)), ((V)(1.8)), ((V)(1.8)), ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)((2D * PI_22))), CH_24, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(box_11, V.Undef, ((V)(28.6)), ((V)((H_900 + 2.1))), ((V)(1.4)), ((V)(4.4)), ((V)(0.5)), ((V)(1.4)), ((V)("#c9a14a")), Call(M__38, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("yaw", ((V)(0.6))).V)));
InvokeC(o_908, "push", ref _ic[123], Call(cyl_12, V.Undef, ((V)((-34D))), ((V)((H_900 + 1.2))), ((V)((-2D))), ((V)(4.2)), ((V)(6D)), ((V)("#f2efe8")), NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V));
Call(sprig_56, V.Undef, o_908, ((V)((-34D))), ((V)((H_900 + 7D))), ((V)((-2D))), Call(R0_46, V.Undef, ((V)("suc"))), V.Null, ((V)(6D)));
return o_908;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "rattan22", Fn((V _arrowThis974, int _argc967, V S_973, V _a970, V _a971, V _a972, V[] _rest968) => {
V TK_975 = default;
V TL_976 = default;
V TD_977 = default;
V CANE_978 = default;
double W_979 = 0;
double Dp_980 = 0;
double BY_981 = 0;
double BH_982 = 0;
TK_975 = ((V)("#a8683a"));
TL_976 = Call(shade_18, V.Undef, TK_975, ((V)(1.14)));
TD_977 = Call(shade_18, V.Undef, TK_975, ((V)(0.74)));
CANE_978 = ((V)("#dcb47a"));
W_979 = 132D;
Dp_980 = 36D;
BY_981 = 14D;
BH_982 = 40D;
return NewObj(5).Put("w", ((V)((W_979 + 6D)))).Put("d", ((V)((Dp_980 + 6D)))).Put("topH", ((V)(((BY_981 + BH_982) + 2.4)))).Put("topW", ((V)(76D))).Put("build", Fn((V _arrowThis989, int _argc983, V _a985, V _a986, V _a987, V _a988, V[] _rest984) => {
V o_990 = default;
V on_991 = default;
V BD_992 = default;
double TY_993 = 0;
V VS_994 = default;
o_990 = Arr();
on_991 = Call(glue_48, V.Undef, o_990);
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[125], Fn((V _arrowThis1006, int _argc995, V _a997, V _a998, V _a999, V _a1000, V[] _rest996) => {
V sx_1003 = default;
V sz_1005 = default;
{ V _t1001 = ListOf(_a997);
{ V _t1002 = GetIdx(_t1001, 0D);
sx_1003 = _t1002; }
{ V _t1004 = GetIdx(_t1001, 1D);
sz_1005 = _t1004; }
}
return InvokeC(o_990, "push", ref _ic[124], Call(cyl_12, V.Undef, ((V)((ToNum(sx_1003) * ((W_979 / 2D) - 6D)))), ((V)(0D)), ((V)((ToNum(sz_1005) * ((Dp_980 / 2D) - 5D)))), ((V)(2.6)), ((V)(BY_981)), TD_977, Call(W__37, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(BY_981)), ((V)(0D)), ((V)(1D))))).V)));
}, 1, "", true));
BD_992 = Call(box_11, V.Undef, ((V)(0D)), ((V)(BY_981)), ((V)(0D)), ((V)(W_979)), ((V)(BH_982)), ((V)(Dp_980)), TK_975, Call(W__37, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V));
InvokeC(o_990, "push", ref _ic[126], BD_992);
InvokeC(o_990, "push", ref _ic[127], Call(box_11, V.Undef, ((V)(0D)), ((V)((BY_981 + BH_982))), ((V)(0D)), ((V)((W_979 + 2D))), ((V)(2.4)), ((V)((Dp_980 + 2D))), TL_976, Call(W__37, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)));
InvokeC(Arr(((V)((-43D))), ((V)(43D))), "forEach", ref _ic[130], Fn((V _arrowThis1014, int _argc1007, V x_1013, V _a1010, V _a1011, V _a1012, V[] _rest1008) => {
V FR_1015 = default;
V CN_1016 = default;
double hw_1017 = 0;
double hh_1018 = 0;
double cy_1019 = 0;
double zf_1020 = 0;
V L_1021 = default;
FR_1015 = CallT(on_991, V.Undef, BD_992, Arr(Call(box_11, V.Undef, x_1013, ((V)((BY_981 + 3D))), ((V)(((Dp_980 / 2D) + 0.05))), ((V)(42D)), ((V)((BH_982 - 6D))), ((V)(0.8)), TD_977, Call(W__37, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
CN_1016 = CallT(on_991, V.Undef, FR_1015, Arr(Call(box_11, V.Undef, x_1013, ((V)((BY_981 + 5.4))), ((V)(((Dp_980 / 2D) + 0.85))), ((V)(36.4)), ((V)((BH_982 - 10.8))), ((V)(0.3)), CANE_978, NewObj(2).Put("r", ((V)(0.3))).Put("mat", ((V)("fab"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
hw_1017 = 18.2;
hh_1018 = ((BH_982 - 10.8) / 2D);
cy_1019 = ((BY_981 + 5.4) + hh_1018);
zf_1020 = ((Dp_980 / 2D) + 1.25);
L_1021 = Arr();
{
V k_1022 = default;
k_1022 = ((V)(((-hw_1017) - hh_1018)));
while (true) {
V k_1022_it = k_1022;
if (!(LeN(k_1022_it, (hw_1017 + hh_1018)))) break;
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _ic[129], Fn((V _arrowThis1031, int _argc1024, V sg_1030, V _a1027, V _a1028, V _a1029, V[] _rest1025) => {
double u0_1032 = 0;
double u1_1033 = 0;
u0_1032 = Max((-hw_1017), (ToNum(k_1022_it) - hh_1018));
u1_1033 = Min(hw_1017, ToNum(Add(k_1022_it, ((V)(hh_1018)))));
if (((u1_1033 - u0_1032) < 1D)) {
return default;
}
InvokeC(L_1021, "push", ref _ic[128], Call(rod_30, V.Undef, Arr(Add(x_1013, ((V)(u0_1032))), ((V)((cy_1019 + (ToNum(sg_1030) * (u0_1032 - ToNum(k_1022_it)))))), ((V)(zf_1020))), Arr(Add(x_1013, ((V)(u1_1033))), ((V)((cy_1019 + (ToNum(sg_1030) * (u1_1033 - ToNum(k_1022_it)))))), ((V)(zf_1020))), ((V)(0.24)), Call(shade_18, V.Undef, CANE_978, ((V)(0.72))), NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true));
k_1022 = k_1022_it;
k_1022 = Add(k_1022, ((V)(3.4)));
}
}
Call(on_991, V.Undef, CN_1016, L_1021, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_991, V.Undef, FR_1015, Arr(Call(box_11, V.Undef, Add(x_1013, ((V)((LtN(x_1013, 0D) ? 18D : (-18D))))), ((V)((BY_981 + 18D))), ((V)(((Dp_980 / 2D) + 0.85))), ((V)(1.2)), ((V)(6D)), ((V)(0.8)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1041, int _argc1034, V i_1040, V _a1037, V _a1038, V _a1039, V[] _rest1035) => {
V DR_1042 = default;
DR_1042 = CallT(on_991, V.Undef, BD_992, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(((BY_981 + 3D) + (ToNum(i_1040) * 11.4)))), ((V)(((Dp_980 / 2D) + 0.05))), ((V)(40D)), ((V)(10.4)), ((V)(0.8)), TL_976, Call(W__37, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_991, V.Undef, DR_1042, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(((BY_981 + 7.6) + (ToNum(i_1040) * 11.4)))), ((V)(((Dp_980 / 2D) + 1.25))), ((V)(10D)), ((V)(1.2)), ((V)(0.8)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
TY_993 = ((BY_981 + BH_982) + 2.4);
VS_994 = Call(cyl_12, V.Undef, ((V)((-44D))), ((V)(TY_993)), ((V)((-4D))), ((V)(5.6)), ((V)(16D)), ((V)("#efe7da")), NewObj(3).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.6))))).V);
InvokeC(o_990, "push", ref _ic[131], VS_994);
Call(rep_43, V.Undef, ((V)(5D)), Fn((V _arrowThis1050, int _argc1043, V i_1049, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
double a_1051 = 0;
V tp_1052 = default;
a_1051 = ((-0.5) + (ToNum(i_1049) * 0.25));
tp_1052 = Arr(((V)(((-44D) + (FdLibm.Sin(a_1051) * 18D)))), ((V)(((TY_993 + 38D) + (FdLibm.Cos(ToNum(i_1049)) * 3D)))), ((V)(((-4D) + (NumTruthy((ToNum(i_1049) % 2D)) ? 3D : (-3D))))));
Call(on_991, V.Undef, VS_994, Arr(Call(rod_30, V.Undef, Arr(((V)((-44D))), ((V)((TY_993 + 14D))), ((V)((-4D)))), tp_1052, ((V)(0.35)), ((V)("#c9b48a")), NewObj(1).Put("n", ((V)(4D))).V), Call(ball_13, V.Undef, GetIdx(tp_1052, 0D), ((V)((ToNum(GetIdx(tp_1052, 1D)) - 2D))), GetIdx(tp_1052, 2D), ((V)(3.6)), ((V)("#efe2c4")), Call(F__39, V.Undef, NewObj(5).Put("sy", ((V)(2D))).Put("sx", ((V)(0.8))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(0D))).V))));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)("#2f4f5a")), ((V)(0.05))), Arr(((V)("#e8dcc4")), ((V)((-0.06)))), Arr(((V)("#b44a3a")), ((V)(0.12)))), "forEach", ref _ic[134], Fn((V _arrowThis1065, int _argc1053, V _a1055, V i_1059, V _a1057, V _a1058, V[] _rest1054) => {
V col_1062 = default;
V y_1064 = default;
{ V _t1060 = ListOf(_a1055);
{ V _t1061 = GetIdx(_t1060, 0D);
col_1062 = _t1061; }
{ V _t1063 = GetIdx(_t1060, 1D);
y_1064 = _t1063; }
}
return InvokeC(Call(book_54, V.Undef, ((V)(40D)), ((V)((TY_993 + (ToNum(i_1059) * 3D)))), ((V)(2D)), ((V)(24D)), ((V)(3D)), ((V)(17D)), col_1062, y_1064), "forEach", ref _ic[133], Fn((V _arrowThis1073, int _argc1066, V s_1072, V _a1069, V _a1070, V _a1071, V[] _rest1067) => {
return InvokeC(o_990, "push", ref _ic[132], s_1072);
}, 1, "", true));
}, 2, "", true));
return o_990;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "burl22", Fn((V _arrowThis1081, int _argc1074, V S_1080, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
V BU_1082 = default;
double W_1083 = 0;
double Dp_1084 = 0;
double TY_1085 = 0;
BU_1082 = ((V)("#a2653a"));
W_1083 = 124D;
Dp_1084 = 34D;
TY_1085 = 52D;
return NewObj(5).Put("w", ((V)((W_1083 + 4D)))).Put("d", ((V)((Dp_1084 + 4D)))).Put("topH", ((V)((TY_1085 + 4D)))).Put("topW", ((V)(70D))).Put("build", Fn((V _arrowThis1092, int _argc1086, V _a1088, V _a1089, V _a1090, V _a1091, V[] _rest1087) => {
V o_1093 = default;
V on_1094 = default;
V R_1095 = default;
V TP_1096 = default;
o_1093 = Arr();
on_1094 = Call(glue_48, V.Undef, o_1093);
R_1095 = Call(R0_46, V.Undef, ((V)("burl")));
InvokeC(Arr(((V)((-52D))), ((V)(52D))), "forEach", ref _ic[138], Fn((V _arrowThis1104, int _argc1097, V x_1103, V _a1100, V _a1101, V _a1102, V[] _rest1098) => {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[136], Fn((V _arrowThis1112, int _argc1105, V sz_1111, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
return InvokeC(o_1093, "push", ref _ic[135], Call(box_11, V.Undef, x_1103, ((V)(2.4)), ((V)((ToNum(sz_1111) * 13D))), ((V)(2.6)), ((V)((TY_1085 - 2.4))), ((V)(2.6)), BR_25, Call(M__38, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
InvokeC(o_1093, "push", ref _ic[137], Call(box_11, V.Undef, x_1103, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)(2.4)), ((V)(30D)), BR_25, Call(M__38, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)), Call(box_11, V.Undef, x_1103, ((V)((TY_1085 - 3D))), ((V)(0D)), ((V)(2.6)), ((V)(2.4)), ((V)(24D)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
return default;
}, 1, "", true));
InvokeC(o_1093, "push", ref _ic[139], Call(slabX_15, V.Undef, ((V)(0D)), ((V)(9D)), ((V)((-13D))), ((V)(101D)), ((V)(2D)), ((V)(2D)), BR_25, Call(M__38, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V)));
TP_1096 = Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_1085)), ((V)(0D)), ((V)(W_1083)), ((V)(4D)), ((V)(Dp_1084)), BU_1082, Call(W__37, V.Undef, NewObj(2).Put("r", ((V)(2D))).Put("bev", ((V)(1.2))).V));
InvokeC(o_1093, "push", ref _ic[140], TP_1096);
Call(on_1094, V.Undef, TP_1096, Call(rep_43, V.Undef, ((V)(22D)), Fn((V _arrowThis1120, int _argc1113, V i_1119, V _a1116, V _a1117, V _a1118, V[] _rest1114) => {
double x_1121 = 0;
double z_1122 = 0;
double s_1123 = 0;
x_1121 = ((ToNum(Call(R_1095, V.Undef)) - 0.5) * (W_1083 - 14D));
z_1122 = ((ToNum(Call(R_1095, V.Undef)) - 0.5) * (Dp_1084 - 8D));
s_1123 = (1.4 + (ToNum(Call(R_1095, V.Undef)) * 2.6));
return Call(cyl_12, V.Undef, ((V)(x_1121)), ((V)((TY_1085 + 4.02))), ((V)(z_1122)), ((V)((s_1123 * 1.4))), ((V)(0.08)), GetIdx(Arr(((V)("#6e3a1c")), ((V)("#c98c56")), ((V)("#7f4724")), ((V)("#b57540"))), (ToNum(i_1119) % 4D)), NewObj(4).Put("n", ((V)(10D))).Put("rz", ((V)(s_1123))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.7))).V);
return default;
}, 1, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_1094, V.Undef, TP_1096, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)((TY_1085 + 1D))), ((V)(((Dp_1084 / 2D) + 0.05))), ((V)((W_1083 - 4D))), ((V)(1.4)), ((V)(0.3)), BR_25, Call(M__38, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_1093, "push", ref _ic[141], Call(rod_30, V.Undef, Arr(((V)((-56D))), ((V)((TY_1085 + 9.6))), ((V)((-15D)))), Arr(((V)(56D)), ((V)((TY_1085 + 9.6))), ((V)((-15D)))), ((V)(0.6)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
Call(rep_43, V.Undef, ((V)(5D)), Fn((V _arrowThis1131, int _argc1124, V i_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
return InvokeC(o_1093, "push", ref _ic[142], Call(rod_30, V.Undef, Arr(((V)(((-56D) + (ToNum(i_1130) * 28D)))), ((V)((TY_1085 + 4D))), ((V)((-15D)))), Arr(((V)(((-56D) + (ToNum(i_1130) * 28D)))), ((V)((TY_1085 + 9.6))), ((V)((-15D)))), ((V)(0.45)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)));
}, 1, "", true));
InvokeC(o_1093, "push", ref _ic[143], Call(cyl_12, V.Undef, ((V)((-34D))), ((V)((TY_1085 + 4D))), ((V)(2D)), ((V)(9D)), ((V)(4.6)), BR_25, Call(M__38, V.Undef, NewObj(3).Put("n", ((V)(20D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(2.4)), ((V)(0D)), ((V)(0.9))), Arr(((V)(4.6)), ((V)(0D)), ((V)(1D))))).V)));
Call(rep_43, V.Undef, ((V)(4D)), Fn((V _arrowThis1139, int _argc1132, V i_1138, V _a1135, V _a1136, V _a1137, V[] _rest1133) => {
return InvokeC(o_1093, "push", ref _ic[144], Call(ball_13, V.Undef, ((V)(((-34D) + (NumTruthy((ToNum(i_1138) % 2D)) ? 3D : (-3D))))), ((V)((TY_1085 + 7D))), ((V)((2D + (GtN(i_1138, 1D) ? 2.6 : (-2.6))))), ((V)(2.6)), GetK(Arr(((V)("#e0b04c")), ((V)("#d9663a")), ((V)("#e86fa8")), ((V)("#4f9a4a"))), i_1138), NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V));
}, 1, "", true));
InvokeC(o_1093, "push", ref _ic[145], Call(cyl_12, V.Undef, ((V)(36D)), ((V)((TY_1085 + 4D))), ((V)((-2D))), ((V)(3D)), ((V)(3D)), ((V)("#2a2b30")), NewObj(1).Put("n", ((V)(12D))).V), Call(ball_13, V.Undef, ((V)(36D)), ((V)((TY_1085 + 7D))), ((V)((-2D))), ((V)(7D)), ((V)("#e9e3d8")), NewObj(3).Put("k", ((V)(5D))).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).V));
InvokeC(Arr(Arr(((V)("#1f3a4a")), ((V)(0D))), Arr(((V)("#e0d4b8")), ((V)(0.08)))), "forEach", ref _ic[148], Fn((V _arrowThis1152, int _argc1140, V _a1142, V i_1146, V _a1144, V _a1145, V[] _rest1141) => {
V col_1149 = default;
V y_1151 = default;
{ V _t1147 = ListOf(_a1142);
{ V _t1148 = GetIdx(_t1147, 0D);
col_1149 = _t1148; }
{ V _t1150 = GetIdx(_t1147, 1D);
y_1151 = _t1150; }
}
return InvokeC(Call(book_54, V.Undef, ((V)(10D)), ((V)(((TY_1085 + 4D) + (ToNum(i_1146) * 3.2)))), ((V)(4D)), ((V)(26D)), ((V)(3.2)), ((V)(18D)), col_1149, y_1151), "forEach", ref _ic[147], Fn((V _arrowThis1160, int _argc1153, V s_1159, V _a1156, V _a1157, V _a1158, V[] _rest1154) => {
return InvokeC(o_1093, "push", ref _ic[146], s_1159);
}, 1, "", true));
}, 2, "", true));
return o_1093;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "liquid22", Fn((V _arrowThis1168, int _argc1161, V S_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
double W_1169 = 0;
double Dp_1170 = 0;
double TY_1171 = 0;
V leg_1172 = default;
W_1169 = 120D;
Dp_1170 = 32D;
TY_1171 = 46D;
leg_1172 = FnTup((V _arrowThis1180, int _argc1173, V sx_1179, V _a1176, V _a1177, V _a1178, V[] _rest1174) => {
return new Tup(Call(loft_26, V.Undef, Arr(Arr(((V)(0D)), ((V)((ToNum(sx_1179) * 36D))), ((V)(0D)), ((V)(15D)), ((V)(10D))), Arr(((V)(2.4)), ((V)((ToNum(sx_1179) * 36D))), ((V)(0D)), ((V)(14D)), ((V)(9.4))), Arr(((V)(5D)), ((V)((ToNum(sx_1179) * 35D))), ((V)(0D)), ((V)(9D)), ((V)(6.4)))), CH_24, NewObj(3).Put("n", ((V)(22D))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).V), Call(loft_26, V.Undef, Arr(Arr(((V)(5D)), ((V)((ToNum(sx_1179) * 35D))), ((V)(0D)), ((V)(8.4)), ((V)(6D))), Arr(((V)(16D)), ((V)((ToNum(sx_1179) * 31.6))), ((V)(1D)), ((V)(4.4)), ((V)(3.6))), Arr(((V)(28D)), ((V)((ToNum(sx_1179) * 30.6))), ((V)(0D)), ((V)(3.8)), ((V)(3.2)))), CH_24, NewObj(3).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).V), Call(loft_26, V.Undef, Arr(Arr(((V)(28D)), ((V)((ToNum(sx_1179) * 30.6))), ((V)(0D)), ((V)(3.8)), ((V)(3.2))), Arr(((V)(37D)), ((V)((ToNum(sx_1179) * 33D))), ((V)((-1D))), ((V)(7D)), ((V)(5D))), Arr(((V)(43D)), ((V)((ToNum(sx_1179) * 36D))), ((V)(0D)), ((V)(13D)), ((V)(8.6))), Arr(((V)(46D)), ((V)((ToNum(sx_1179) * 37D))), ((V)(0D)), ((V)(16D)), ((V)(10.4)))), CH_24, NewObj(3).Put("n", ((V)(22D))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).V));
}, 1, "", true);
return NewObj(6).Put("w", ((V)((W_1169 + 4D)))).Put("d", ((V)((Dp_1170 + 6D)))).Put("topH", ((V)((TY_1171 + 4.6)))).Put("topW", ((V)(66D))).Put("build", Fn((V _arrowThis1187, int _argc1181, V _a1183, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
V o_1188 = default;
o_1188 = Arr();
InvokeC(InvokeC(Call(leg_1172, V.Undef, ((V)((-1D)))), "concat", ref _ic[150], Call(leg_1172, V.Undef, ((V)(1D)))), "forEach", ref _ic[151], Fn((V _arrowThis1196, int _argc1189, V s_1195, V _a1192, V _a1193, V _a1194, V[] _rest1190) => {
return InvokeC(o_1188, "push", ref _ic[149], s_1195);
}, 1, "", true));
InvokeC(o_1188, "push", ref _ic[152], Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_1171)), ((V)(0D)), ((V)(W_1169)), ((V)(4.6)), ((V)(Dp_1170)), CH_24, NewObj(4).Put("r", ((V)(14D))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).Put("bev", ((V)(2D))).V));
InvokeC(o_1188, "push", ref _ic[153], Call(cyl_12, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(18D)), ((V)(5.4)), ((V)(0.4)), CH_24, NewObj(4).Put("n", ((V)(16D))).Put("rz", ((V)(3D))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).V), Call(cyl_12, V.Undef, ((V)((-48D))), ((V)(0D)), ((V)(12D)), ((V)(3D)), ((V)(0.3)), CH_24, NewObj(4).Put("n", ((V)(12D))).Put("rz", ((V)(1.8))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).V));
InvokeC(o_1188, "push", ref _ic[154], Call(ball_13, V.Undef, ((V)((-20D))), ((V)((TY_1171 + 4.6))), ((V)((-4D))), ((V)(6D)), ((V)("#2a2b30")), NewObj(3).Put("k", ((V)(5D))).Put("n", ((V)(16D))).Put("sy", ((V)(1.1))).V), Call(ball_13, V.Undef, ((V)(24D)), ((V)((TY_1171 + 4.6))), ((V)((-6D))), ((V)(3.6)), CH_24, NewObj(4).Put("k", ((V)(4D))).Put("n", ((V)(12D))).Put("sy", ((V)(1.6))).Put("mat", ((V)("metal"))).V));
return o_1188;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1204, int _argc1197, V c_1203, V _a1200, V _a1201, V _a1202, V[] _rest1198) => {
V k_1205 = default;
V a_1206 = default;
V b_1207 = default;
V M_1208 = default;
JsStrBuf f_1209 = null;
k_1205 = GetC(c_1203, "k", ref _ic[155]);
a_1206 = InvokeC(c_1203, "p", ref _ic[156], ((V)(14D)), ((V)((TY_1171 + 0.4))), ((V)(17.4)));
b_1207 = InvokeC(c_1203, "p", ref _ic[157], ((V)(14D)), ((V)(0.6)), ((V)(18D)));
M_1208 = Call(TOP_53, V.Undef, c_1203, ((V)((TY_1171 + 4.62))));
f_1209 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"").V(M_1208).S("\"><g clip-path=\"url(#q22lc)\"><rect x=\"-80\" y=\"-18\" width=\"22\" height=\"36\" fill=\"url(#q22ls)\" transform=\"skewX(-25)\">").V(Call(an_35, V.Undef, ((V)("x")), ((V)("-80;80")), ((V)(4.2)))).S("</rect>").V(InvokeC(Call(rep_43, V.Undef, ((V)(2D)), Fn((V _arrowThis1217, int _argc1210, V i_1216, V _a1213, V _a1214, V _a1215, V[] _rest1211) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"6\" cy=\"2\" rx=\"1\" ry=\"1\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0\">").V(Call(an_35, V.Undef, ((V)("rx")), ((V)("1;14")), ((V)(3D)), ((V)(((-ToNum(i_1216)) * 1.5))))).V(Call(an_35, V.Undef, ((V)("ry")), ((V)("1;9")), ((V)(3D)), ((V)(((-ToNum(i_1216)) * 1.5))))).V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(3D)), ((V)(((-ToNum(i_1216)) * 1.5))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _ic[158], ((V)("")))).S("</g></g>").End());
f_1209.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetIdx(a_1206, 0D))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetIdx(a_1206, 1D))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((1D * ToNum(k_1205)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((1.4 * ToNum(k_1205)))))).S("\" fill=\"").V(CH_24).S("\" stroke=\"#8a949c\" stroke-width=\"0.3\" opacity=\"0\">").V(Call(an_35, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetIdx(a_1206, 1D))).S(";").V(Call(f1_20, V.Undef, GetIdx(a_1206, 1D))).S(";").V(Call(f1_20, V.Undef, GetIdx(b_1207, 1D))).End())), ((V)(3.2)))).V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), ((V)(3.2)))).S("</ellipse>");
f_1209.V(InvokeC(Call(ell_52, V.Undef, c_1203, b_1207, ((V)(1D)), ((V)(1D)), ((V)("none")), Add(Add(Call(an_35, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)((1D * ToNum(k_1205)))))).S(";").V(Call(f1_20, V.Undef, ((V)((1D * ToNum(k_1205)))))).S(";").V(Call(f1_20, V.Undef, ((V)((7D * ToNum(k_1205)))))).End())), ((V)(3.2))), Call(an_35, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1205)))))).S(";").V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1205)))))).S(";").V(Call(f1_20, V.Undef, ((V)((3D * ToNum(k_1205)))))).End())), ((V)(3.2)))), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;0;0.8;0")), ((V)(3.2))))), "replace", ref _ic[159], ((V)("fill=\"none\"")), ((V)("fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\""))));
return NewObj(2).Put("defs", ((V)("<clipPath id=\"q22lc\"><rect x=\"-60\" y=\"-16\" width=\"120\" height=\"32\" rx=\"14\"/></clipPath><linearGradient id=\"q22ls\" x1=\"0\" x2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>"))).Put("front", ((V)(f_1209.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "spool22", Fn((V _arrowThis1225, int _argc1218, V S_1224, V _a1221, V _a1222, V _a1223, V[] _rest1219) => {
V PLY_1226 = default;
V DR_1227 = default;
double R_1228 = 0;
double TY_1229 = 0;
PLY_1226 = ((V)("#d6ae78"));
DR_1227 = ((V)("#b98a58"));
R_1228 = 46D;
TY_1229 = 28D;
return NewObj(7).Put("w", ((V)(((2D * R_1228) + 4D)))).Put("d", ((V)(((2D * R_1228) + 4D)))).Put("round", ((V)(1D))).Put("topH", ((V)((TY_1229 + 5D)))).Put("topW", ((V)(50D))).Put("build", Fn((V _arrowThis1236, int _argc1230, V _a1232, V _a1233, V _a1234, V _a1235, V[] _rest1231) => {
V o_1237 = default;
V on_1238 = default;
V DM_1239 = default;
V TP_1240 = default;
o_1237 = Arr();
on_1238 = Call(glue_48, V.Undef, o_1237);
InvokeC(o_1237, "push", ref _ic[160], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((R_1228 - 2D))), ((V)(5D)), PLY_1226, Call(W__37, V.Undef, NewObj(1).Put("n", ((V)(30D))).V)));
DM_1239 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(17D)), ((V)((TY_1229 - 5D))), DR_1227, Call(W__37, V.Undef, NewObj(1).Put("n", ((V)(22D))).V));
InvokeC(o_1237, "push", ref _ic[161], DM_1239);
Call(on_1238, V.Undef, DM_1239, InvokeC(Arr(((V)(9D)), ((V)(13.4)), ((V)(17.8))), "map", ref _ic[162], Fn((V _arrowThis1248, int _argc1241, V y_1247, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
return Call(band_50, V.Undef, ((V)(0D)), y_1247, ((V)(0D)), ((V)(17.5)), ((V)(4D)), ((V)("#2a2a2e")), Call(PL_40, V.Undef, NewObj(1).Put("n", ((V)(24D))).V));
}, 1, "", true)));
TP_1240 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(TY_1229)), ((V)(0D)), ((V)(R_1228)), ((V)(5D)), PLY_1226, Call(W__37, V.Undef, NewObj(1).Put("n", ((V)(34D))).V));
InvokeC(o_1237, "push", ref _ic[163], TP_1240);
Call(on_1238, V.Undef, TP_1240, InvokeC(Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)((TY_1229 + 5.02))), ((V)(0D)), ((V)(6D)), ((V)(0.1)), ((V)("#5a3a1a")), NewObj(2).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).V)), "concat", ref _ic[164], Call(rep_43, V.Undef, ((V)(8D)), Fn((V _arrowThis1256, int _argc1249, V i_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
double a_1257 = 0;
a_1257 = (((ToNum(i_1255) * PI_22) / 4D) + 0.2);
return Call(cyl_12, V.Undef, ((V)((FdLibm.Cos(a_1257) * 30D))), ((V)((TY_1229 + 5.02))), ((V)((FdLibm.Sin(a_1257) * 30D))), ((V)(1.6)), ((V)(0.6)), ((V)("#8a8f94")), Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(8D))).V));
return default;
}, 1, "", true))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_1238, V.Undef, TP_1240, Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1265, int _argc1258, V i_1264, V _a1261, V _a1262, V _a1263, V[] _rest1259) => {
return Call(band_50, V.Undef, ((V)(0D)), ((V)(((TY_1229 + 1.2) + (ToNum(i_1264) * 1.3)))), ((V)(0D)), ((V)((R_1228 + 0.05))), ((V)(0.25)), Call(shade_18, V.Undef, PLY_1226, ((V)(0.74))), NewObj(2).Put("n", ((V)(34D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)));
InvokeC(o_1237, "push", ref _ic[165], Call(cyl_12, V.Undef, ((V)(26D)), ((V)((TY_1229 + 5D))), ((V)((-18D))), ((V)(5D)), ((V)(0.6)), ((V)("#c9a87a")), NewObj(1).Put("n", ((V)(14D))).V));
Call(mug_55, V.Undef, o_1237, ((V)(26D)), ((V)((TY_1229 + 5.6))), ((V)((-18D))), ((V)("#3f7fc8")));
return o_1237;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1273, int _argc1266, V c_1272, V _a1269, V _a1270, V _a1271, V[] _rest1267) => {
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(TOP_53, V.Undef, c_1272, ((V)((TY_1229 + 5.04))))).S("\" opacity=\"0.5\"><text x=\"0\" y=\"33\" text-anchor=\"middle\" ").V(FONT_36).S(" font-size=\"5.4\" fill=\"#5a3a1a\" letter-spacing=\"1.2\">SQUISH CABLE CO.</text><text x=\"-24\" y=\"-24\" text-anchor=\"middle\" ").V(FONT_36).S(" font-size=\"4\" fill=\"#5a3a1a\" transform=\"rotate(-30 -24 -24)\">REEL 07</text></g>").End()))).V;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "hairpin22", Fn((V _arrowThis1281, int _argc1274, V S_1280, V _a1277, V _a1278, V _a1279, V[] _rest1275) => {
V PN_1282 = default;
V BK_1283 = default;
double W_1284 = 0;
double Dp_1285 = 0;
double TY_1286 = 0;
PN_1282 = ((V)("#e2b57e"));
BK_1283 = ((V)("#232428"));
W_1284 = 104D;
Dp_1285 = 52D;
TY_1286 = 32D;
return NewObj(5).Put("w", ((V)((W_1284 + 4D)))).Put("d", ((V)((Dp_1285 + 4D)))).Put("topH", ((V)((TY_1286 + 3D)))).Put("topW", ((V)(60D))).Put("build", Fn((V _arrowThis1293, int _argc1287, V _a1289, V _a1290, V _a1291, V _a1292, V[] _rest1288) => {
V o_1294 = default;
V R_1295 = default;
o_1294 = Arr();
R_1295 = Call(R0_46, V.Undef, ((V)("hp")));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[167], Fn((V _arrowThis1307, int _argc1296, V _a1298, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
double x_1308 = 0;
double z_1309 = 0;
V sx_1304 = default;
V sz_1306 = default;
{ V _t1302 = ListOf(_a1298);
{ V _t1303 = GetIdx(_t1302, 0D);
sx_1304 = _t1303; }
{ V _t1305 = GetIdx(_t1302, 1D);
sz_1306 = _t1305; }
}
x_1308 = (ToNum(sx_1304) * ((W_1284 / 2D) - 8D));
z_1309 = (ToNum(sz_1306) * ((Dp_1285 / 2D) - 7D));
InvokeC(o_1294, "push", ref _ic[166], Call(rod_30, V.Undef, Arr(((V)((x_1308 - 2.4))), ((V)(TY_1286)), ((V)(z_1309))), Arr(((V)(x_1308)), ((V)(0.6)), ((V)(z_1309))), ((V)(0.55)), BK_1283, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(rod_30, V.Undef, Arr(((V)((x_1308 + 2.4))), ((V)(TY_1286)), ((V)(z_1309))), Arr(((V)(x_1308)), ((V)(0.6)), ((V)(z_1309))), ((V)(0.55)), BK_1283, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(ball_13, V.Undef, ((V)(x_1308)), ((V)(0D)), ((V)(z_1309)), ((V)(0.9)), BK_1283, Call(M__38, V.Undef, NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V)));
return default;
}, 1, "", true));
InvokeC(o_1294, "push", ref _ic[168], Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)((W_1284 - 24D))), ((V)(2.4)), ((V)((Dp_1285 - 17D))), Call(shade_18, V.Undef, PN_1282, ((V)(0.95))), Call(W__37, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)), Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_1286)), ((V)(0D)), ((V)(W_1284)), ((V)(3D)), ((V)(Dp_1285)), PN_1282, Call(W__37, V.Undef, NewObj(2).Put("r", ((V)(2D))).Put("bev", ((V)(0.8))).V)));
InvokeC(Arr(Arr(((V)("#e86f5a")), ((V)(0.1))), Arr(((V)("#3f7fc8")), ((V)((-0.15)))), Arr(((V)("#f2e27a")), ((V)(0.3)))), "forEach", ref _ic[170], Fn((V _arrowThis1322, int _argc1310, V _a1312, V i_1316, V _a1314, V _a1315, V[] _rest1311) => {
V col_1319 = default;
V y_1321 = default;
{ V _t1317 = ListOf(_a1312);
{ V _t1318 = GetIdx(_t1317, 0D);
col_1319 = _t1318; }
{ V _t1320 = GetIdx(_t1317, 1D);
y_1321 = _t1320; }
}
return InvokeC(o_1294, "push", ref _ic[169], Call(box_11, V.Undef, Add(((V)((-26D))), i_1316), ((V)((12.4 + (ToNum(i_1316) * 0.8)))), ((V)(2D)), ((V)(22D)), ((V)(0.8)), ((V)(16D)), col_1319, Call(PL_40, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("yaw", y_1321).V)));
}, 2, "", true));
InvokeC(o_1294, "push", ref _ic[171], Call(cyl_12, V.Undef, ((V)(24D)), ((V)(12.4)), ((V)(0D)), ((V)(10D)), ((V)(8D)), ((V)("#c9a06a")), Call(F__39, V.Undef, NewObj(3).Put("n", ((V)(20D))).Put("soft", ((V)(0D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.88))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))).V)));
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1330, int _argc1323, V i_1329, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
return InvokeC(o_1294, "push", ref _ic[172], Call(ball_13, V.Undef, ((V)((21D + (ToNum(i_1329) * 3D)))), ((V)(19.4)), ((V)(((-1D) + ((ToNum(i_1329) % 2D) * 2D)))), ((V)(3.4)), GetK(Arr(((V)("#f2ead8")), ((V)("#9cbf8a")), ((V)("#e0b04c"))), i_1329), Call(F__39, V.Undef, NewObj(4).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(0D))).Put("sy", ((V)(0.8))).V)));
}, 1, "", true));
InvokeC(o_1294, "push", ref _ic[173], Call(cyl_12, V.Undef, ((V)(34D)), ((V)((TY_1286 + 3D))), ((V)((-12D))), ((V)(5D)), ((V)(7D)), ((V)("#d86a4a")), NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))).V));
Call(sprig_56, V.Undef, o_1294, ((V)(34D)), ((V)((TY_1286 + 10D))), ((V)((-12D))), R_1295, V.Null, ((V)(8D)));
InvokeC(Arr(Arr(((V)((-30D))), ((V)(10D))), Arr(((V)((-20D))), ((V)(14D)))), "forEach", ref _ic[175], Fn((V _arrowThis1342, int _argc1331, V _a1333, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
V x_1339 = default;
V z_1341 = default;
{ V _t1337 = ListOf(_a1333);
{ V _t1338 = GetIdx(_t1337, 0D);
x_1339 = _t1338; }
{ V _t1340 = GetIdx(_t1337, 1D);
z_1341 = _t1340; }
}
return InvokeC(o_1294, "push", ref _ic[174], Call(cyl_12, V.Undef, x_1339, ((V)((TY_1286 + 3D))), z_1341, ((V)(4D)), ((V)(0.6)), ((V)("#3a3b40")), NewObj(1).Put("n", ((V)(14D))).V));
}, 1, "", true));
return o_1294;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "live22", Fn((V _arrowThis1350, int _argc1343, V S_1349, V _a1346, V _a1347, V _a1348, V[] _rest1344) => {
V WAL_1351 = default;
V SAP_1352 = default;
V ST_1353 = default;
double TY_1354 = 0;
V outl_1355 = default;
WAL_1351 = ((V)("#6e4226"));
SAP_1352 = ((V)("#d9b07c"));
ST_1353 = ((V)("#232428"));
TY_1354 = 26.4;
outl_1355 = Fn((V _arrowThis1365, int _argc1356, V a_1362, V b_1363, V g_1364, V _a1361, V[] _rest1357) => {
return Call(rep_43, V.Undef, ((V)(32D)), FnTup((V _arrowThis1373, int _argc1366, V i_1372, V _a1369, V _a1370, V _a1371, V[] _rest1367) => {
double t_1374 = 0;
double c_1375 = 0;
double s_1376 = 0;
double ex_1377 = 0;
double w_1378 = 0;
t_1374 = (((ToNum(i_1372) / 32D) * 2D) * PI_22);
c_1375 = FdLibm.Cos(t_1374);
s_1376 = FdLibm.Sin(t_1374);
ex_1377 = 0.32;
w_1378 = (1D + ((ToNum(g_1364) * ((0.05 * FdLibm.Sin(((5D * t_1374) + 1D))) + (0.03 * FdLibm.Sin(((9D * t_1374) + 2D))))) * System.Math.Abs(s_1376)));
return new Tup(((V)(((ToNum(a_1362) * Sign(c_1375)) * Pow(System.Math.Abs(c_1375), ex_1377)))), ((V)((((ToNum(b_1363) * w_1378) * Sign(s_1376)) * Pow(System.Math.Abs(s_1376), 0.8)))));
return default;
}, 1, "", true));
}, 3, "", true);
return NewObj(6).Put("w", ((V)(118D))).Put("d", ((V)(62D))).Put("topH", ((V)((TY_1354 + 4D)))).Put("topW", ((V)(60D))).Put("build", Fn((V _arrowThis1385, int _argc1379, V _a1381, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
V o_1386 = default;
V on_1387 = default;
V SW_1388 = default;
V HW_1389 = default;
o_1386 = Arr();
on_1387 = Call(glue_48, V.Undef, o_1386);
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _ic[179], Fn((V _arrowThis1397, int _argc1390, V x_1396, V _a1393, V _a1394, V _a1395, V[] _rest1391) => {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[177], Fn((V _arrowThis1405, int _argc1398, V sz_1404, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
return InvokeC(o_1386, "push", ref _ic[176], Call(box_11, V.Undef, x_1396, ((V)(2.4)), ((V)((ToNum(sz_1404) * 20D))), ((V)(3D)), ((V)((TY_1354 - 4.8))), ((V)(3D)), ST_1353, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
}, 1, "", true));
InvokeC(o_1386, "push", ref _ic[178], Call(box_11, V.Undef, x_1396, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)(2.4)), ((V)(44D)), ST_1353, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)), Call(box_11, V.Undef, x_1396, ((V)((TY_1354 - 2.4))), ((V)(0D)), ((V)(3D)), ((V)(2.4)), ((V)(44D)), ST_1353, Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
return default;
}, 1, "", true));
SW_1388 = Call(prism_49, V.Undef, Call(outl_1355, V.Undef, ((V)(57D)), ((V)(28D)), ((V)(1D))), ((V)(TY_1354)), ((V)(3D)), SAP_1352, Call(W__37, V.Undef, NewObj(0).V));
InvokeC(o_1386, "push", ref _ic[180], SW_1388);
HW_1389 = CallT(on_1387, V.Undef, SW_1388, Arr(Call(prism_49, V.Undef, Call(outl_1355, V.Undef, ((V)(55D)), ((V)(24.5)), ((V)(1.4))), ((V)((TY_1354 + 3D))), ((V)(1D)), WAL_1351, Call(W__37, V.Undef, NewObj(0).V))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D)))).Get(0);
Call(on_1387, V.Undef, HW_1389, InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[181], Fn((V _arrowThis1413, int _argc1406, V s_1412, V _a1409, V _a1410, V _a1411, V[] _rest1407) => {
return Call(box_11, V.Undef, ((V)(((-12D) + (ToNum(s_1412) * 1.5)))), ((V)((TY_1354 + 4.02))), ((V)(6D)), ((V)(3.2)), ((V)(0.1)), ((V)(2.4)), ((V)("#2e1a0c")), NewObj(3).Put("r", ((V)(0.2))).Put("yaw", ((V)((ToNum(s_1412) * 0.5)))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(o_1386, "push", ref _ic[182], Call(cyl_12, V.Undef, ((V)(26D)), ((V)((TY_1354 + 4D))), ((V)((-4D))), ((V)(9D)), ((V)(4.4)), ((V)("#8a5a34")), Call(W__37, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.88))), Arr(((V)(4.4)), ((V)(0D)), ((V)(1D))))).V)));
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1421, int _argc1414, V i_1420, V _a1417, V _a1418, V _a1419, V[] _rest1415) => {
return InvokeC(o_1386, "push", ref _ic[183], Call(ball_13, V.Undef, ((V)((23D + (ToNum(i_1420) * 3D)))), ((V)((TY_1354 + 7.4))), ((V)(((-5D) + ((ToNum(i_1420) % 2D) * 2.6)))), ((V)(3D)), GetK(Arr(((V)("#5f9a4a")), ((V)("#7fb25a")), ((V)("#4f8a3e"))), i_1420), Call(F__39, V.Undef, NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(0D))).V)));
}, 1, "", true));
InvokeC(o_1386, "push", ref _ic[184], Call(cyl_12, V.Undef, ((V)((-30D))), ((V)((TY_1354 + 4D))), ((V)((-6D))), ((V)(3D)), ((V)(6D)), ((V)("#f2efe8")), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_12, V.Undef, ((V)((-30D))), ((V)((TY_1354 + 9.7))), ((V)((-6D))), ((V)(2.5)), ((V)(0.3)), ((V)("#5a3418")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V));
return o_1386;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1429, int _argc1422, V c_1428, V _a1425, V _a1426, V _a1427, V[] _rest1423) => {
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(TOP_53, V.Undef, c_1428, ((V)((TY_1354 + 4.03))))).S("\" opacity=\"0.55\"><path d=\"M-12 26Q-13 18 -11.5 10T-12 7.4M-12 4.6Q-11 0 -14 -6\" stroke=\"#22120a\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/></g>").End()))).V;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "drum22", Fn((V _arrowThis1437, int _argc1430, V S_1436, V _a1433, V _a1434, V _a1435, V[] _rest1431) => {
V TV_1438 = default;
V TVD_1439 = default;
V BZ_1440 = default;
TV_1438 = ((V)("#eadcc2"));
TVD_1439 = ((V)("#d4c09c"));
BZ_1440 = ((V)("#4e3e32"));
return NewObj(6).Put("w", ((V)(98D))).Put("d", ((V)(76D))).Put("topH", ((V)(30D))).Put("topZ", ((V)((-4D)))).Put("topW", ((V)(40D))).Put("build", Fn((V _arrowThis1447, int _argc1441, V _a1443, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
V o_1448 = default;
V on_1449 = default;
V R_1450 = default;
V T_1451 = default;
V B_1452 = default;
o_1448 = Arr();
on_1449 = Call(glue_48, V.Undef, o_1448);
R_1450 = Call(R0_46, V.Undef, ((V)("trav")));
T_1451 = Call(cyl_12, V.Undef, ((V)((-12D))), ((V)(0D)), ((V)((-6D))), ((V)(30D)), ((V)(30D)), TV_1438, NewObj(2).Put("n", ((V)(34D))).Put("mat", ((V)("cer"))).V);
InvokeC(o_1448, "push", ref _ic[185], T_1451);
Call(on_1449, V.Undef, T_1451, InvokeC(Arr(((V)(9.5)), ((V)(21D))), "map", ref _ic[186], Fn((V _arrowThis1460, int _argc1453, V y_1459, V _a1456, V _a1457, V _a1458, V[] _rest1454) => {
return Call(band_50, V.Undef, ((V)((-12D))), y_1459, ((V)((-6D))), ((V)(30.05)), ((V)(0.6)), Call(mix_19, V.Undef, TV_1438, TVD_1439, ((V)(0.55))), NewObj(2).Put("n", ((V)(34D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)));
Call(on_1449, V.Undef, T_1451, Call(rep_43, V.Undef, ((V)(18D)), Fn((V _arrowThis1467, int _argc1461, V _a1463, V _a1464, V _a1465, V _a1466, V[] _rest1462) => {
double a_1468 = 0;
double r_1469 = 0;
a_1468 = ((ToNum(Call(R_1450, V.Undef)) * 2D) * PI_22);
r_1469 = (System.Math.Sqrt(ToNum(Call(R_1450, V.Undef))) * 26D);
return Call(cyl_12, V.Undef, ((V)(((-12D) + (FdLibm.Cos(a_1468) * r_1469)))), ((V)(30.02)), ((V)(((-6D) + (FdLibm.Sin(a_1468) * r_1469)))), ((V)((0.5 + (ToNum(Call(R_1450, V.Undef)) * 0.9)))), ((V)(0.05)), ((V)("#c7b28c")), NewObj(3).Put("n", ((V)(8D))).Put("rz", ((V)((0.4 + (ToNum(Call(R_1450, V.Undef)) * 0.5))))).Put("noOut", ((V)(1D))).V);
return default;
}, 0, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
B_1452 = Call(cyl_12, V.Undef, ((V)(32D)), ((V)(0D)), ((V)(16D)), ((V)(17D)), ((V)(21D)), BZ_1440, Call(M__38, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("shine", ((V)(1D))).V));
InvokeC(o_1448, "push", ref _ic[187], B_1452);
Call(on_1449, V.Undef, B_1452, Arr(Call(band_50, V.Undef, ((V)(32D)), ((V)(20.2)), ((V)(16D)), ((V)(17.05)), ((V)(0.8)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(28D))).V))));
InvokeC(o_1448, "push", ref _ic[188], Call(cyl_12, V.Undef, ((V)(32D)), ((V)(21D)), ((V)(16D)), ((V)(7D)), ((V)(4D)), ((V)("#f2efe8")), NewObj(3).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))))).V));
InvokeC(Call(book_54, V.Undef, ((V)((-28D))), ((V)(30D)), ((V)(4D)), ((V)(22D)), ((V)(2.6)), ((V)(16D)), ((V)("#2f4f5a")), ((V)(0.2))), "forEach", ref _ic[190], Fn((V _arrowThis1477, int _argc1470, V s_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
return InvokeC(o_1448, "push", ref _ic[189], s_1476);
}, 1, "", true));
InvokeC(o_1448, "push", ref _ic[191], Call(ball_13, V.Undef, ((V)((-28D))), ((V)(32.6)), ((V)(4D)), ((V)(2.6)), BR_25, Call(M__38, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("sy", ((V)(0.6))).V)));
return o_1448;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "koi22", Fn((V _arrowThis1485, int _argc1478, V S_1484, V _a1481, V _a1482, V _a1483, V[] _rest1479) => {
double W_1486 = 0;
double Dp_1487 = 0;
double TY_1488 = 0;
W_1486 = 110D;
Dp_1487 = 60D;
TY_1488 = 26D;
return NewObj(6).Put("w", ((V)((W_1486 + 4D)))).Put("d", ((V)((Dp_1487 + 4D)))).Put("topH", ((V)((TY_1488 + 2D)))).Put("topW", ((V)(60D))).Put("build", Fn((V _arrowThis1495, int _argc1489, V _a1491, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
V o_1496 = default;
V on_1497 = default;
V R_1498 = default;
V PL0_1499 = default;
o_1496 = Arr();
on_1497 = Call(glue_48, V.Undef, o_1496);
R_1498 = Call(R0_46, V.Undef, ((V)("koi")));
PL0_1499 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_1486 - 8D))), ((V)(4D)), ((V)((Dp_1487 - 8D))), ((V)("#2e3338")), NewObj(2).Put("r", ((V)(2D))).Put("mat", ((V)("cer"))).V);
InvokeC(o_1496, "push", ref _ic[192], PL0_1499);
Call(on_1497, V.Undef, PL0_1499, Call(rep_43, V.Undef, ((V)(26D)), Fn((V _arrowThis1507, int _argc1500, V i_1506, V _a1503, V _a1504, V _a1505, V[] _rest1501) => {
return Call(ball_13, V.Undef, ((V)(((ToNum(Call(R_1498, V.Undef)) - 0.5) * (W_1486 - 20D)))), ((V)(4D)), ((V)(((ToNum(Call(R_1498, V.Undef)) - 0.5) * (Dp_1487 - 18D)))), ((V)((1.6 + (ToNum(Call(R_1498, V.Undef)) * 1.6)))), GetIdx(Arr(((V)("#8a8478")), ((V)("#b8ae9a")), ((V)("#5e5a54"))), (ToNum(i_1506) % 3D)), NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.6))).Put("shine", ((V)(0D))).V);
}, 1, "", true)));
Call(on_1497, V.Undef, PL0_1499, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)((W_1486 - 4D))), ((V)((TY_1488 - 4D))), ((V)((Dp_1487 - 4D))), ((V)("#1f7088")), NewObj(2).Put("r", ((V)(3D))).Put("op", ((V)(0.55))).V)));
Call(on_1497, V.Undef, PL0_1499, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_1488)), ((V)(0D)), ((V)(W_1486)), ((V)(2D)), ((V)(Dp_1487)), ((V)("#d6f4fa")), NewObj(3).Put("r", ((V)(3D))).Put("op", ((V)(0.3))).Put("shine", ((V)(1D))).V)));
Call(on_1497, V.Undef, PL0_1499, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)((TY_1488 - 0.4))), ((V)(((Dp_1487 / 2D) + 0.1))), ((V)((W_1486 - 2D))), ((V)(2.4)), ((V)(0.6)), ((V)("#2a2d34")), Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_11, V.Undef, ((V)(((W_1486 / 2D) + 0.1))), ((V)((TY_1488 - 0.4))), ((V)(0D)), ((V)(0.6)), ((V)(2.4)), ((V)((Dp_1487 - 2D))), ((V)("#2a2d34")), Call(M__38, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))));
return o_1496;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1515, int _argc1508, V c_1514, V _a1511, V _a1512, V _a1513, V[] _rest1509) => {
V M_1516 = default;
V fish_1517 = default;
V swim_1518 = default;
JsStrBuf f_1519 = null;
M_1516 = Call(TOP_53, V.Undef, c_1514, ((V)((TY_1488 - 1D))));
fish_1517 = Fn((V _arrowThis1529, int _argc1520, V col_1526, V spot_1527, V s_1528, V _a1525, V[] _rest1521) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(s_1528).S(")\"><path d=\"M7 0C5 -3 -2 -3.2 -5 -1L-10 -3.4L-8.6 0L-10 3.4L-5 1C-2 3.2 5 3 7 0Z\" fill=\"").V(col_1526).S("\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"0.4\"><animateTransform attributeName=\"transform\" type=\"skewY\" values=\"-6;6;-6\" dur=\"0.9s\" repeatCount=\"indefinite\"/></path><ellipse cx=\"1\" cy=\"-0.6\" rx=\"2.6\" ry=\"1.4\" fill=\"").V(spot_1527).S("\"/><path d=\"M1 -2.6L-1 -5L-2 -2.2Z\" fill=\"").V(col_1526).S("\" opacity=\"0.8\"/></g>").End()));
}, 3, "", true);
swim_1518 = Fn((V _arrowThis1540, int _argc1530, V path_1536, V d_1537, V b_1538, V body_1539, V[] _rest1531) => {
return ((V)(JsStrBuf.Begin().S("<g opacity=\"0.92\">").V(body_1539).S("<animateMotion path=\"").V(path_1536).S("\" dur=\"").V(d_1537).S("s\" begin=\"").V(b_1538).S("s\" rotate=\"auto\" repeatCount=\"indefinite\"/></g>").End()));
}, 4, "", true);
f_1519 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(M_1516).S("\"><g clip-path=\"url(#q22kc)\"><rect x=\"-52\" y=\"-28\" width=\"104\" height=\"56\" fill=\"url(#q22kw)\" opacity=\"0.5\"><animate attributeName=\"opacity\" values=\"0.3;0.6;0.3\" dur=\"3s\" repeatCount=\"indefinite\"/></rect>").End());
f_1519.V(Call(swim_1518, V.Undef, ((V)("M-36 0a36 16 0 1 0 72 0a36 16 0 1 0 -72 0")), ((V)(14D)), ((V)(0D)), Call(fish_1517, V.Undef, ((V)("#ff7a2a")), ((V)("#ffffff")), ((V)(1D)))));
f_1519.V(Call(swim_1518, V.Undef, ((V)("M30 4a28 12 0 1 1 -56 0a28 12 0 1 1 56 0")), ((V)(11D)), ((V)((-3D))), Call(fish_1517, V.Undef, ((V)("#fff6ea")), ((V)("#e8402a")), ((V)(0.85)))));
f_1519.V(Call(swim_1518, V.Undef, ((V)("M-20 -6a22 14 0 1 0 44 0a22 14 0 1 0 -44 0")), ((V)(9D)), ((V)((-5D))), Call(fish_1517, V.Undef, ((V)("#ffc63a")), ((V)("#ff7a2a")), ((V)(0.7)))));
InvokeC(Arr(Arr(((V)((-34D))), ((V)((-14D))), ((V)(7D))), Arr(((V)(30D)), ((V)(14D)), ((V)(6D))), Arr(((V)(38D)), ((V)((-12D))), ((V)(4.6)))), "forEach", ref _ic[193], Fn((V _arrowThis1554, int _argc1541, V _a1543, V _a1544, V _a1545, V _a1546, V[] _rest1542) => {
V x_1549 = default;
V y_1551 = default;
V r_1553 = default;
{ V _t1547 = ListOf(_a1543);
{ V _t1548 = GetIdx(_t1547, 0D);
x_1549 = _t1548; }
{ V _t1550 = GetIdx(_t1547, 1D);
y_1551 = _t1550; }
{ V _t1552 = GetIdx(_t1547, 2D);
r_1553 = _t1552; }
}
f_1519.S("<path d=\"M").V(x_1549).S(" ").V(y_1551).S("m0 0l").V(r_1553).S(" -1.6a").V(r_1553).S(" ").V(r_1553).S(" 0 1 1 -1.4 -3.2Z\" fill=\"#4f9a4a\" stroke=\"#2f6a2e\" stroke-width=\"0.4\"/>");
return default;
}, 1, "", true));
f_1519.S("<g transform=\"translate(-30 -16)\"><circle r=\"2.6\" fill=\"#ffb0cc\"/><circle r=\"1.2\" fill=\"#ffe27a\"/></g>");
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1562, int _argc1555, V i_1561, V _a1558, V _a1559, V _a1560, V[] _rest1556) => {
f_1519.S("<ellipse cx=\"").V(GetK(Arr(((V)(10D)), ((V)((-16D))), ((V)(24D))), i_1561)).S("\" cy=\"").V(GetK(Arr(((V)((-8D))), ((V)(10D)), ((V)(6D))), i_1561)).S("\" rx=\"1\" ry=\"1\" fill=\"none\" stroke=\"#e8fbff\" stroke-width=\"0.5\" opacity=\"0\">").V(Call(an_35, V.Undef, ((V)("rx")), ((V)("1;12")), ((V)(3.4)), ((V)(((-ToNum(i_1561)) * 1.1))))).V(Call(an_35, V.Undef, ((V)("ry")), ((V)("1;6")), ((V)(3.4)), ((V)(((-ToNum(i_1561)) * 1.1))))).V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.9;0")), ((V)(3.4)), ((V)(((-ToNum(i_1561)) * 1.1))))).S("</ellipse>");
return default;
}, 1, "", true));
f_1519.S("</g></g>");
return NewObj(2).Put("defs", ((V)("<clipPath id=\"q22kc\"><rect x=\"-52\" y=\"-28\" width=\"104\" height=\"56\" rx=\"3\"/></clipPath><pattern id=\"q22kw\" width=\"16\" height=\"8\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 4Q4 1 8 4T16 4\" stroke=\"#bff6ff\" stroke-width=\"0.5\" fill=\"none\"/></pattern>"))).Put("front", ((V)(f_1519.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "crate22", Fn((V _arrowThis1570, int _argc1563, V S_1569, V _a1566, V _a1567, V _a1568, V[] _rest1564) => {
V RED_1571 = default;
V RD2_1572 = default;
double W_1573 = 0;
double H_1574 = 0;
double Dp_1575 = 0;
RED_1571 = ((V)("#d9363b"));
RD2_1572 = Call(shade_18, V.Undef, RED_1571, ((V)(0.62)));
W_1573 = 34D;
H_1574 = 30D;
Dp_1575 = 30D;
return NewObj(5).Put("w", ((V)((W_1573 + 4D)))).Put("d", ((V)((Dp_1575 + 4D)))).Put("topH", ((V)(H_1574))).Put("topW", ((V)(22D))).Put("build", Fn((V _arrowThis1582, int _argc1576, V _a1578, V _a1579, V _a1580, V _a1581, V[] _rest1577) => {
V o_1583 = default;
V on_1584 = default;
V C_1585 = default;
o_1583 = Arr();
on_1584 = Call(glue_48, V.Undef, o_1583);
C_1585 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1573)), ((V)(H_1574)), ((V)(Dp_1575)), RED_1571, Call(PL_40, V.Undef, NewObj(2).Put("r", ((V)(2.4))).Put("bev", ((V)(1D))).V));
InvokeC(o_1583, "push", ref _ic[194], C_1585);
Call(on_1584, V.Undef, C_1585, InvokeC(InvokeC(Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1593, int _argc1586, V i_1592, V _a1589, V _a1590, V _a1591, V[] _rest1587) => {
return Call(rep_43, V.Undef, ((V)(2D)), Fn((V _arrowThis1601, int _argc1594, V j_1600, V _a1597, V _a1598, V _a1599, V[] _rest1595) => {
return Call(box_11, V.Undef, ((V)(((-10D) + (ToNum(i_1592) * 10D)))), ((V)((6D + (ToNum(j_1600) * 10D)))), ((V)(((Dp_1575 / 2D) + 0.05))), ((V)(7D)), ((V)(7D)), ((V)(0.4)), RD2_1572, NewObj(2).Put("r", ((V)(1.6))).Put("noOut", ((V)(1D))).V);
}, 1, "", true));
}, 1, "", true)), "flat", ref _ic[195]), "concat", ref _ic[196], Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)((H_1574 - 6D))), ((V)(((Dp_1575 / 2D) + 0.05))), ((V)(12D)), ((V)(2.6)), ((V)(0.4)), RD2_1572, NewObj(2).Put("r", ((V)(1.2))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1584, V.Undef, C_1585, InvokeC(Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1609, int _argc1602, V i_1608, V _a1605, V _a1606, V _a1607, V[] _rest1603) => {
return Call(rep_43, V.Undef, ((V)(2D)), Fn((V _arrowThis1617, int _argc1610, V j_1616, V _a1613, V _a1614, V _a1615, V[] _rest1611) => {
return Call(box_11, V.Undef, ((V)(((W_1573 / 2D) + 0.05))), ((V)((6D + (ToNum(j_1616) * 10D)))), ((V)(((-9D) + (ToNum(i_1608) * 9D)))), ((V)(0.4)), ((V)(7D)), ((V)(6.4)), RD2_1572, NewObj(2).Put("r", ((V)(1.6))).Put("noOut", ((V)(1D))).V);
}, 1, "", true));
}, 1, "", true)), "flat", ref _ic[197]), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(on_1584, V.Undef, C_1585, InvokeC(Call(rep_43, V.Undef, ((V)(4D)), Fn((V _arrowThis1625, int _argc1618, V i_1624, V _a1621, V _a1622, V _a1623, V[] _rest1619) => {
return Call(rep_43, V.Undef, ((V)(4D)), Fn((V _arrowThis1633, int _argc1626, V j_1632, V _a1629, V _a1630, V _a1631, V[] _rest1627) => {
return Call(box_11, V.Undef, ((V)(((-11.4) + (ToNum(i_1624) * 7.6)))), ((V)((H_1574 + 0.02))), ((V)(((-10D) + (ToNum(j_1632) * 6.8)))), ((V)(5D)), ((V)(0.06)), ((V)(4.6)), RD2_1572, NewObj(2).Put("r", ((V)(0.8))).Put("noOut", ((V)(1D))).V);
}, 1, "", true));
}, 1, "", true)), "flat", ref _ic[198]), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(o_1583, "push", ref _ic[199], Call(cyl_12, V.Undef, ((V)(5D)), ((V)(H_1574)), ((V)(4D)), ((V)(4.6)), ((V)(8.4)), ((V)("#fbf6ec")), Call(PL_40, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(8.4)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_12, V.Undef, ((V)(5D)), ((V)((H_1574 + 3D))), ((V)(4D)), ((V)(4.4)), ((V)(2.6)), ((V)("#e8402a")), Call(PL_40, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).V)), Call(tilt_27, V.Undef, Call(box_11, V.Undef, ((V)(5D)), ((V)((H_1574 + 8.4))), ((V)(4D)), ((V)(9D)), ((V)(0.3)), ((V)(9D)), ((V)("#e8e2d4")), NewObj(1).Put("r", ((V)(3.6))).V), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.5))), Arr(((V)(5D)), ((V)((H_1574 + 8.4))), ((V)((-0.6))))));
InvokeC(o_1583, "push", ref _ic[200], Call(rod_30, V.Undef, Arr(((V)(6D)), ((V)((H_1574 + 6D))), ((V)(4D))), Arr(((V)(9D)), ((V)((H_1574 + 15D))), ((V)(1D))), ((V)(0.3)), ((V)("#f2f2f2")), Call(PL_40, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)));
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(((V)((-8D))), ((V)((H_1574 + 0.4))), ((V)((-4D)))), Arr(((V)((-14D))), ((V)((H_1574 + 0.4))), ((V)(4D))), Arr(((V)((((-W_1573) / 2D) - 0.8))), ((V)((H_1574 - 2D))), ((V)(6D))), Arr(((V)((((-W_1573) / 2D) - 0.8))), ((V)(4D)), ((V)(8D)))), ((V)(0.4)), ((V)("#f4f4f4")), Call(PL_40, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)), "forEach", ref _ic[202], Fn((V _arrowThis1641, int _argc1634, V s_1640, V _a1637, V _a1638, V _a1639, V[] _rest1635) => {
return InvokeC(o_1583, "push", ref _ic[201], s_1640);
}, 1, "", true));
InvokeC(o_1583, "push", ref _ic[203], Call(box_11, V.Undef, ((V)((-6D))), ((V)(H_1574)), ((V)((-6D))), ((V)(4.6)), ((V)(0.7)), ((V)(9D)), ((V)("#2a2d34")), Call(PL_40, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("yaw", ((V)(0.4))).V)));
return o_1583;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "bistro22", Fn((V _arrowThis1649, int _argc1642, V S_1648, V _a1645, V _a1646, V _a1647, V[] _rest1643) => {
V WH_1650 = default;
WH_1650 = ((V)("#f7f5f0"));
return NewObj(6).Put("w", ((V)(42D))).Put("d", ((V)(42D))).Put("round", ((V)(1D))).Put("topH", ((V)(38.4))).Put("topW", ((V)(24D))).Put("build", Fn((V _arrowThis1657, int _argc1651, V _a1653, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
V o_1658 = default;
o_1658 = Arr();
InvokeC(o_1658, "push", ref _ic[204], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(2.4)), WH_1650, Call(G__41, V.Undef, NewObj(2).Put("n", ((V)(26D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.4)), ((V)(0D)), ((V)(0.9))))).V)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(10D)), ((V)(4D)), WH_1650, Call(G__41, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.3))))).V)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(6.4)), ((V)(0D)), ((V)(3D)), ((V)(22D)), WH_1650, Call(G__41, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.85))))).V)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(28.4)), ((V)(0D)), ((V)(3D)), ((V)(7.6)), WH_1650, Call(G__41, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(4D)), ((V)(0D)), ((V)(1.6))), Arr(((V)(7.6)), ((V)(0D)), ((V)(3.6))))).V)));
InvokeC(o_1658, "push", ref _ic[205], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(19D)), ((V)(2.4)), WH_1650, Call(G__41, V.Undef, NewObj(1).Put("n", ((V)(32D))).V)));
InvokeC(o_1658, "push", ref _ic[206], Call(cyl_12, V.Undef, ((V)((-5D))), ((V)(38.4)), ((V)((-2D))), ((V)(2.4)), ((V)(8D)), ((V)("#bfe2ee")), NewObj(4).Put("n", ((V)(14D))).Put("op", ((V)(0.6))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.6))))).V), Call(rod_30, V.Undef, Arr(((V)((-5D))), ((V)(44D)), ((V)((-2D)))), Arr(((V)((-4.2))), ((V)(54D)), ((V)((-2.4)))), ((V)(0.3)), ((V)("#5f9a4a")), NewObj(1).Put("n", ((V)(4D))).V), Call(ball_13, V.Undef, ((V)((-4.2))), ((V)(53.4)), ((V)((-2.4))), ((V)(2D)), ((V)("#ff6f8a")), NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("sy", ((V)(1.3))).V), Call(ball_13, V.Undef, ((V)((-6D))), ((V)(49D)), ((V)((-1.6))), ((V)(1.4)), ((V)("#6fae5a")), NewObj(4).Put("sx", ((V)(0.6))).Put("sy", ((V)(1.8))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
InvokeC(Call(book_54, V.Undef, ((V)(5D)), ((V)(38.4)), ((V)(3D)), ((V)(12D)), ((V)(2D)), ((V)(9D)), ((V)("#7fb2c9")), ((V)(0.3))), "forEach", ref _ic[208], Fn((V _arrowThis1666, int _argc1659, V s_1665, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
return InvokeC(o_1658, "push", ref _ic[207], s_1665);
}, 1, "", true));
return o_1658;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "tambour22", Fn((V _arrowThis1674, int _argc1667, V S_1673, V _a1670, V _a1671, V _a1672, V[] _rest1668) => {
V OK_1675 = default;
V OL_1676 = default;
V OD_1677 = default;
double W_1678 = 0;
double Dp_1679 = 0;
double BY_1680 = 0;
double BH_1681 = 0;
OK_1675 = ((V)("#cd9a60"));
OL_1676 = Call(shade_18, V.Undef, OK_1675, ((V)(1.12)));
OD_1677 = Call(shade_18, V.Undef, OK_1675, ((V)(0.7)));
W_1678 = 40D;
Dp_1679 = 36D;
BY_1680 = 6D;
BH_1681 = 36D;
return NewObj(5).Put("w", ((V)((W_1678 + 6D)))).Put("d", ((V)((Dp_1679 + 6D)))).Put("topH", ((V)(((BY_1680 + BH_1681) + 2.4)))).Put("topW", ((V)(24D))).Put("build", Fn((V _arrowThis1688, int _argc1682, V _a1684, V _a1685, V _a1686, V _a1687, V[] _rest1683) => {
V o_1689 = default;
V on_1690 = default;
V BD_1691 = default;
V IN_1692 = default;
double TY_1693 = 0;
o_1689 = Arr();
on_1690 = Call(glue_48, V.Undef, o_1689);
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[210], Fn((V _arrowThis1705, int _argc1694, V _a1696, V _a1697, V _a1698, V _a1699, V[] _rest1695) => {
V sx_1702 = default;
V sz_1704 = default;
{ V _t1700 = ListOf(_a1696);
{ V _t1701 = GetIdx(_t1700, 0D);
sx_1702 = _t1701; }
{ V _t1703 = GetIdx(_t1700, 1D);
sz_1704 = _t1703; }
}
return InvokeC(o_1689, "push", ref _ic[209], Call(cyl_12, V.Undef, ((V)((ToNum(sx_1702) * ((W_1678 / 2D) - 4D)))), ((V)(0D)), ((V)((ToNum(sz_1704) * ((Dp_1679 / 2D) - 4D)))), ((V)(2D)), ((V)(BY_1680)), OD_1677, Call(W__37, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(BY_1680)), ((V)(0D)), ((V)(1D))))).V)));
}, 1, "", true));
BD_1691 = Call(box_11, V.Undef, ((V)(0D)), ((V)(BY_1680)), ((V)(0D)), ((V)(W_1678)), ((V)(BH_1681)), ((V)(Dp_1679)), OK_1675, Call(W__37, V.Undef, NewObj(1).Put("r", ((V)(2D))).V));
InvokeC(o_1689, "push", ref _ic[211], BD_1691);
InvokeC(o_1689, "push", ref _ic[212], Call(box_11, V.Undef, ((V)(0D)), ((V)((BY_1680 + BH_1681))), ((V)(0D)), ((V)((W_1678 + 2D))), ((V)(2.4)), ((V)((Dp_1679 + 2D))), OL_1676, Call(W__37, V.Undef, NewObj(1).Put("r", ((V)(1.6))).V)));
IN_1692 = CallT(on_1690, V.Undef, BD_1691, Arr(Call(box_11, V.Undef, ((V)((-10D))), ((V)((BY_1680 + 3D))), ((V)(((Dp_1679 / 2D) + 0.05))), ((V)(16D)), ((V)((BH_1681 - 6D))), ((V)(0.3)), ((V)("#2a1a10")), NewObj(2).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1690, V.Undef, IN_1692, InvokeC(Arr(Arr(((V)("#3f7fc8")), ((V)(2.2))), Arr(((V)("#e0b04c")), ((V)(2.6))), Arr(((V)("#c4643a")), ((V)(2D))), Arr(((V)("#4f9a4a")), ((V)(2.4)))), "map", ref _ic[213], Fn((V _arrowThis1718, int _argc1706, V _a1708, V i_1712, V _a1710, V _a1711, V[] _rest1707) => {
V col_1715 = default;
V w_1717 = default;
{ V _t1713 = ListOf(_a1708);
{ V _t1714 = GetIdx(_t1713, 0D);
col_1715 = _t1714; }
{ V _t1716 = GetIdx(_t1713, 1D);
w_1717 = _t1716; }
}
return Call(box_11, V.Undef, ((V)(((-15.5) + (ToNum(i_1712) * 3D)))), ((V)((BY_1680 + 4D))), ((V)(((Dp_1679 / 2D) + 0.5))), w_1717, ((V)((12D - ((ToNum(i_1712) % 2D) * 1.6)))), ((V)(0.6)), col_1715, NewObj(1).Put("r", ((V)(0.3))).V);
}, 2, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1690, V.Undef, BD_1691, Call(rep_43, V.Undef, ((V)(10D)), Fn((V _arrowThis1726, int _argc1719, V i_1725, V _a1722, V _a1723, V _a1724, V[] _rest1720) => {
return Call(cyl_12, V.Undef, ((V)(((-0.6) + (ToNum(i_1725) * 2.3)))), ((V)((BY_1680 + 3D))), ((V)(((Dp_1679 / 2D) + 0.05))), ((V)(1.15)), ((V)((BH_1681 - 6D))), (NumTruthy((ToNum(i_1725) % 2D)) ? OL_1676 : OK_1675), Call(W__37, V.Undef, NewObj(1).Put("n", ((V)(8D))).V));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1690, V.Undef, BD_1691, Arr(Call(ball_13, V.Undef, ((V)(0.6)), ((V)((BY_1680 + (BH_1681 / 2D)))), ((V)(((Dp_1679 / 2D) + 1.4))), ((V)(1.1)), BR_25, Call(M__38, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
TY_1693 = ((BY_1680 + BH_1681) + 2.4);
InvokeC(o_1689, "push", ref _ic[214], Call(cyl_12, V.Undef, ((V)(5D)), ((V)(TY_1693)), ((V)((-3D))), ((V)(3D)), ((V)(8D)), ((V)("#e8f6ff")), NewObj(4).Put("n", ((V)(14D))).Put("op", ((V)(0.5))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_12, V.Undef, ((V)(5D)), ((V)((TY_1693 + 0.4))), ((V)((-3D))), ((V)(2.6)), ((V)(5.6)), ((V)("#bfe6ff")), NewObj(2).Put("n", ((V)(14D))).Put("op", ((V)(0.5))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[216], Fn((V _arrowThis1734, int _argc1727, V s_1733, V _a1730, V _a1731, V _a1732, V[] _rest1728) => {
return InvokeC(o_1689, "push", ref _ic[215], Call(arcW_16, V.Undef, ((V)(((-5D) + (ToNum(s_1733) * 2.6)))), ((V)((TY_1693 + 0.6))), ((V)(4D)), ((V)(2.2)), ((V)(1.4)), ((V)(0.5)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_22))), ((V)("#2a2b30")), NewObj(1).Put("n", ((V)(12D))).V));
}, 1, "", true));
InvokeC(o_1689, "push", ref _ic[217], Call(rod_30, V.Undef, Arr(((V)((-5D))), ((V)((TY_1693 + 0.9))), ((V)(4D))), Arr(((V)((-4.6))), ((V)((TY_1693 + 0.9))), ((V)(4D))), ((V)(0.3)), ((V)("#2a2b30")), NewObj(1).Put("n", ((V)(4D))).V));
return o_1689;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_21, "marq22", Fn((V _arrowThis1742, int _argc1735, V S_1741, V _a1738, V _a1739, V _a1740, V[] _rest1736) => {
V NM_1743 = default;
V VN_1744 = default;
double W_1745 = 0;
double H_1746 = 0;
NM_1743 = ((V)("#1e1e22"));
VN_1744 = ((V)("#f2efe8"));
W_1745 = 34D;
H_1746 = 40D;
return NewObj(6).Put("w", ((V)((W_1745 + 4D)))).Put("d", ((V)((W_1745 + 4D)))).Put("topH", ((V)(H_1746))).Put("topW", ((V)(20D))).Put("build", Fn((V _arrowThis1753, int _argc1747, V _a1749, V _a1750, V _a1751, V _a1752, V[] _rest1748) => {
V o_1754 = default;
V on_1755 = default;
V P_1756 = default;
double h_1757 = 0;
V vein_1758 = default;
o_1754 = Arr();
on_1755 = Call(glue_48, V.Undef, o_1754);
P_1756 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1745)), ((V)(H_1746)), ((V)(W_1745)), NM_1743, NewObj(2).Put("r", ((V)(1.2))).Put("shine", ((V)(1D))).V);
InvokeC(o_1754, "push", ref _ic[218], P_1756);
h_1757 = ((W_1745 / 2D) + 0.05);
vein_1758 = Fn((V _arrowThis1768, int _argc1759, V L_1765, V fn_1766, V r_1767, V _a1764, V[] _rest1760) => {
return Call(on_1755, V.Undef, P_1756, Call(pipe_31, V.Undef, L_1765, (r_1767 is var _t1769 && Truthy(_t1769) ? _t1769 : ((V)(0.3))), VN_1744, NewObj(3).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.85))).V), fn_1766);
}, 3, "", true);
Call(vein_1758, V.Undef, Arr(Arr(((V)((-h_1757))), ((V)(34D)), ((V)(h_1757))), Arr(((V)((-6D))), ((V)(26D)), ((V)(h_1757))), Arr(((V)(2D)), ((V)(27.4)), ((V)(h_1757))), Arr(((V)(h_1757)), ((V)(12D)), ((V)(h_1757)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(vein_1758, V.Undef, Arr(Arr(((V)((-8D))), ((V)(26.4)), ((V)(h_1757))), Arr(((V)((-10D))), ((V)(14D)), ((V)(h_1757))), Arr(((V)((-4D))), ((V)(4D)), ((V)(h_1757)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.16)));
Call(vein_1758, V.Undef, Arr(Arr(((V)(h_1757)), ((V)(12D)), ((V)(h_1757))), Arr(((V)(h_1757)), ((V)(20D)), ((V)(4D))), Arr(((V)(h_1757)), ((V)(26D)), ((V)((-6D)))), Arr(((V)(h_1757)), ((V)(40D)), ((V)((-h_1757))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(vein_1758, V.Undef, Arr(Arr(((V)(h_1757)), ((V)(22D)), ((V)(0D))), Arr(((V)(h_1757)), ((V)(8D)), ((V)((-8D))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.16)));
Call(vein_1758, V.Undef, Arr(Arr(((V)((-h_1757))), ((V)((H_1746 + 0.05))), ((V)((-4D)))), Arr(((V)((-6D))), ((V)((H_1746 + 0.05))), ((V)(2D))), Arr(((V)(4D)), ((V)((H_1746 + 0.05))), ((V)(0D))), Arr(((V)(h_1757)), ((V)((H_1746 + 0.05))), ((V)(h_1757)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(o_1754, "push", ref _ic[219], Call(cyl_12, V.Undef, ((V)(3D)), ((V)(H_1746)), ((V)(2D)), ((V)(6D)), ((V)(1D)), BR_25, Call(M__38, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_12, V.Undef, ((V)(3D)), ((V)((H_1746 + 1D))), ((V)(2D)), ((V)(3.2)), ((V)(12D)), ((V)("#fbf6ea")), NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).V), Call(rod_30, V.Undef, Arr(((V)(3D)), ((V)((H_1746 + 13D))), ((V)(2D))), Arr(((V)(3D)), ((V)((H_1746 + 14.2))), ((V)(2D))), ((V)(0.2)), ((V)("#2a2020")), NewObj(1).Put("n", ((V)(4D))).V));
return o_1754;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1777, int _argc1770, V c_1776, V _a1773, V _a1774, V _a1775, V[] _rest1771) => {
V q_1778 = default;
V k_1779 = default;
q_1778 = InvokeC(c_1776, "p", ref _ic[220], ((V)(3D)), ((V)((H_1746 + 16.6))), ((V)(2D)));
k_1779 = GetC(c_1776, "k", ref _ic[221]);
return NewObj(2).Put("defs", Call(RG_51, V.Undef, ((V)("q22cf")), ((V)("#fff3b0")), ((V)("#ffb347")), ((V)(0.8)))).Put("front", ((V)(JsStrBuf.Begin().V(Call(ell_52, V.Undef, c_1776, q_1778, ((V)((9D * ToNum(k_1779)))), ((V)((9D * ToNum(k_1779)))), ((V)("url(#q22cf)")), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.4;0.75;0.5;0.8;0.4")), ((V)(1.6))), ((V)(0.6)))).S("<path d=\"M").V(Call(f1_20, V.Undef, GetIdx(q_1778, 0D))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetIdx(q_1778, 1D)) - (2.6 * ToNum(k_1779))))))).S("q").V(Call(f1_20, V.Undef, ((V)((1.6 * ToNum(k_1779)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((2.2 * ToNum(k_1779)))))).S(" 0 ").V(Call(f1_20, V.Undef, ((V)((3.6 * ToNum(k_1779)))))).S("q").V(Call(f1_20, V.Undef, ((V)(((-1.6) * ToNum(k_1779)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((-1.4) * ToNum(k_1779)))))).S(" 0 ").V(Call(f1_20, V.Undef, ((V)(((-3.6) * ToNum(k_1779)))))).S("Z\" fill=\"#ffcf4a\" stroke=\"#ff8a2a\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.25 * ToNum(k_1779)))))).S("\">").S("<animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;6;-4;3;0\" dur=\"1.4s\" repeatCount=\"indefinite\" additive=\"sum\"/></path>").End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_21, "lev22", Fn((V _arrowThis1787, int _argc1780, V S_1786, V _a1783, V _a1784, V _a1785, V[] _rest1781) => {
V WH_1788 = default;
V CY_1789 = default;
double TY_1790 = 0;
WH_1788 = ((V)("#f2f4f8"));
CY_1789 = ((V)("#7fe8ff"));
TY_1790 = 26D;
return NewObj(10).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)(1D))).Put("topH", ((V)((TY_1790 + 3D)))).Put("topW", ((V)(22D))).Put("glow", Fn((V _arrowThis1797, int _argc1791, V _a1793, V _a1794, V _a1795, V _a1796, V[] _rest1792) => {
return NewObj(3).Put("y", ((V)(14D))).Put("r", ((V)(46D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).Put("pad", Arr(((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(0D)))).Put("layers", Arr(NewObj(2).Put("anim", Call(bobA_34, V.Undef, ((V)(2.4)), ((V)(3.2)))).Put("build", Fn((V _arrowThis1804, int _argc1798, V _a1800, V _a1801, V _a1802, V _a1803, V[] _rest1799) => {
V o_1805 = default;
V on_1806 = default;
V T_1807 = default;
V PH_1808 = default;
o_1805 = Arr();
on_1806 = Call(glue_48, V.Undef, o_1805);
T_1807 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(TY_1790)), ((V)(0D)), ((V)(17D)), ((V)(3D)), WH_1788, Call(G__41, V.Undef, NewObj(2).Put("n", ((V)(30D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))))).V));
InvokeC(o_1805, "push", ref _ic[222], T_1807);
Call(on_1806, V.Undef, T_1807, Arr(Call(band_50, V.Undef, ((V)(0D)), ((V)((TY_1790 + 0.4))), ((V)(0D)), ((V)(15.4)), ((V)(0.7)), CY_1789, Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(28D))).V))));
Call(on_1806, V.Undef, T_1807, Arr(Call(cyl_12, V.Undef, ((V)(4D)), ((V)((TY_1790 + 3D))), ((V)(2D)), ((V)(6.4)), ((V)(0.5)), ((V)("#1c1f26")), NewObj(1).Put("n", ((V)(18D))).V), Call(arcW_16, V.Undef, ((V)(4D)), ((V)((TY_1790 + 3.5))), ((V)(2D)), ((V)(5.6)), ((V)(5.6)), ((V)(0.5)), ((V)(0.2)), ((V)(0D)), ((V)((2D * PI_22))), CY_1789, Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(18D))).V))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
PH_1808 = Call(box_11, V.Undef, ((V)(4D)), ((V)((TY_1790 + 3.7))), ((V)(2D)), ((V)(5.4)), ((V)(0.8)), ((V)(10.4)), ((V)("#2a2d34")), NewObj(3).Put("r", ((V)(1.4))).Put("yaw", ((V)(0.3))).Put("shine", ((V)(1D))).V);
InvokeC(o_1805, "push", ref _ic[223], PH_1808);
Call(on_1806, V.Undef, PH_1808, Arr(Call(box_11, V.Undef, ((V)(4D)), ((V)((TY_1790 + 4.52))), ((V)(2D)), ((V)(4.6)), ((V)(0.05)), ((V)(9.4)), ((V)("#3a6aa8")), Call(em_42, V.Undef, NewObj(3).Put("r", ((V)(1.1))).Put("yaw", ((V)(0.3))).Put("op", ((V)(0.9))).V))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
return o_1805;
return default;
}, 0, "build", true)).V)).Put("build", Fn((V _arrowThis1815, int _argc1809, V _a1811, V _a1812, V _a1813, V _a1814, V[] _rest1810) => {
V o_1816 = default;
V on_1817 = default;
V B_1818 = default;
o_1816 = Arr();
on_1817 = Call(glue_48, V.Undef, o_1816);
B_1818 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(3.4)), ((V)("#23262d")), Call(G__41, V.Undef, NewObj(2).Put("n", ((V)(26D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(0.88))))).V));
InvokeC(o_1816, "push", ref _ic[224], B_1818);
Call(on_1817, V.Undef, B_1818, Arr(Call(arcW_16, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)), ((V)(9D)), ((V)(9D)), ((V)(1.2)), ((V)(0.3)), ((V)(0D)), ((V)((2D * PI_22))), CY_1789, Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(3.42)), ((V)(0D)), ((V)(3D)), ((V)(0.2)), CY_1789, Call(em_42, V.Undef, NewObj(1).Put("n", ((V)(12D))).V))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
return o_1816;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1826, int _argc1819, V c_1825, V _a1822, V _a1823, V _a1824, V[] _rest1820) => {
V a_1827 = default;
V b_1828 = default;
V k_1829 = default;
JsStrBuf f_1830 = null;
a_1827 = InvokeC(c_1825, "p", ref _ic[225], ((V)(0D)), ((V)(4D)), ((V)(0D)));
b_1828 = InvokeC(c_1825, "p", ref _ic[226], ((V)(0D)), ((V)((TY_1790 - 0.4))), ((V)(0D)));
k_1829 = GetC(c_1825, "k", ref _ic[227]);
f_1830 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_20, V.Undef, ((V)((ToNum(GetIdx(a_1827, 0D)) - (4D * ToNum(k_1829))))))).S(" ").V(Call(f1_20, V.Undef, GetIdx(a_1827, 1D))).S("L").V(Call(f1_20, V.Undef, ((V)((ToNum(GetIdx(b_1828, 0D)) - (12D * ToNum(k_1829))))))).S(" ").V(Call(f1_20, V.Undef, GetIdx(b_1828, 1D))).S("H").V(Call(f1_20, V.Undef, Add(GetIdx(b_1828, 0D), ((V)((12D * ToNum(k_1829))))))).S("L").V(Call(f1_20, V.Undef, Add(GetIdx(a_1827, 0D), ((V)((4D * ToNum(k_1829))))))).S(" ").V(Call(f1_20, V.Undef, GetIdx(a_1827, 1D))).S("Z\" fill=\"url(#q22lb)\">").V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.5;0.9;0.5")), ((V)(2.4)))).S("</path>").End());
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1838, int _argc1831, V i_1837, V _a1834, V _a1835, V _a1836, V[] _rest1832) => {
double bg_1839 = 0;
bg_1839 = H681(((-ToNum(i_1837)) * 0.8));
f_1830.V(InvokeC(Call(ell_52, V.Undef, c_1825, a_1827, ((V)((4D * ToNum(k_1829)))), ((V)(((4D * ToNum(k_1829)) * ToNum(GetC(X_9, "SA", ref _ic[228]))))), ((V)("none")), Add(Add(Add(Call(an_35, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetIdx(a_1827, 1D))).S(";").V(Call(f1_20, V.Undef, GetIdx(b_1828, 1D))).End())), ((V)(2.4)), ((V)(bg_1839))), Call(an_35, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)((4D * ToNum(k_1829)))))).S(";").V(Call(f1_20, V.Undef, ((V)((13D * ToNum(k_1829)))))).End())), ((V)(2.4)), ((V)(bg_1839)))), Call(an_35, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)(((4D * ToNum(k_1829)) * ToNum(GetC(X_9, "SA", ref _ic[229]))))))).S(";").V(Call(f1_20, V.Undef, ((V)(((13D * ToNum(k_1829)) * ToNum(GetC(X_9, "SA", ref _ic[230]))))))).End())), ((V)(2.4)), ((V)(bg_1839)))), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;0.8;0")), ((V)(2.4)), ((V)(bg_1839))))), "replace", ref _ic[231], ((V)("fill=\"none\"")), ((V)(JsStrBuf.Begin().S("fill=\"none\" stroke=\"").V(CY_1789).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1829)))))).S("\"").End()))));
return default;
}, 1, "", true));
return NewObj(2).Put("defs", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"q22lb\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"").V(CY_1789).S("\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"").V(CY_1789).S("\" stop-opacity=\"0.05\"/></linearGradient>").End()))).Put("back", ((V)(f_1830.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(RD_8, "SET22", NewObj(20).Put("LIV-002", NewObj(3).Put("spec", ((V)("torch22"))).Put("live", ((V)("Flickers"))).Put("note", ((V)("A cheap grey torchiere with a slightly bent pole (held together with tape), a bendy gooseneck and an upturned plastic bowl shade with a crack. The bulb flickers now and then."))).V).Put("LIV-022", NewObj(2).Put("spec", ((V)("tripod22"))).Put("note", ((V)("Three oak legs meet at a brass hub under a glowing linen drum shade, with a little pull chain and the cord trailing off one leg."))).V).Put("LIV-042", NewObj(2).Put("spec", ((V)("arc22"))).Put("note", ((V)("A chrome arc that rises from a heavy white marble block and curves over the sofa, ending in a shiny dome shade that throws a pool of warm light below."))).V).Put("LIV-062", NewObj(3).Put("spec", ((V)("alab22"))).Put("live", ((V)("Glowing stones"))).Put("note", ((V)("A totem of six smooth alabaster stones stacked on bronze spacers. Light glows through the stones and slowly breathes from one to the next."))).V).Put("LIV-082", NewObj(3).Put("spec", ((V)("bio22"))).Put("live", ((V)("Living light"))).Put("note", ((V)("A glass column on a stone pot with a glowing vine spiralling up inside, little glowing mushrooms and moss. Spores drift up and a pulse of light climbs the vine."))).V).Put("LIV-003", NewObj(2).Put("spec", ((V)("trestle22"))).Put("note", ((V)("A rough plywood board on two wooden sawhorses, with layered ply edges, mug rings, a sticky note, a pile of mail, keys and a coffee mug."))).V).Put("LIV-023", NewObj(2).Put("spec", ((V)("iron22"))).Put("note", ((V)("A slim black iron frame with a glass top and a glass shelf: a brass key tray and a little succulent on top, a woven basket and books below."))).V).Put("LIV-043", NewObj(2).Put("spec", ((V)("rattan22"))).Put("note", ((V)("A teak credenza on tapered legs with two woven cane doors, three drawers with brass pulls, a vase of pampas and a stack of books on top."))).V).Put("LIV-063", NewObj(2).Put("spec", ((V)("burl22"))).Put("note", ((V)("A swirly burl-wood top with a brass edge on shiny brass legs and a little brass gallery rail at the back. A brass bowl of fruit, a stone orb sculpture and art books on top."))).V).Put("LIV-083", NewObj(3).Put("spec", ((V)("liquid22"))).Put("live", ((V)("Dripping"))).Put("note", ((V)("A mirror-chrome console that looks poured: its legs flow up like liquid metal into the top. A shine sweeps across it, ripples spread on the top and a drop drips down into a little puddle."))).V).Put("LIV-016", NewObj(2).Put("spec", ((V)("spool22"))).Put("note", ((V)("An old cable spool turned into a coffee table: a thick round plywood top with bolts and stencilled letters, black cable still wound round the drum, and a mug on a coaster."))).V).Put("LIV-036", NewObj(2).Put("spec", ((V)("hairpin22"))).Put("note", ((V)("A pine coffee table with a lower shelf on black hairpin legs. Magazines and a basket of yarn below, a terracotta plant and coasters on top."))).V).Put("LIV-056", NewObj(2).Put("spec", ((V)("live22"))).Put("note", ((V)("A thick walnut slab with its natural wavy edge and pale sapwood rim, a small crack held by two wooden bowties, on black steel frames. A wooden bowl of moss balls and a cup of coffee."))).V).Put("LIV-076", NewObj(2).Put("spec", ((V)("drum22"))).Put("note", ((V)("A big cream travertine drum with soft bands and little pores, nested with a smaller smoked-bronze drum with a brass rim. A book, a brass orb and a white bowl."))).V).Put("LIV-096", NewObj(3).Put("spec", ((V)("koi22"))).Put("live", ((V)("Koi swim"))).Put("note", ((V)("A low glass table that is a little pond: three koi swim round under the glass between lily pads and a lotus, the water shimmers and ripples spread across it."))).V).Put("LIV-019", NewObj(2).Put("spec", ((V)("crate22"))).Put("note", ((V)("A red plastic milk crate turned upside down, with a cup of instant noodles and a fork on top, a phone and its charger cable hanging over the side."))).V).Put("LIV-039", NewObj(2).Put("spec", ((V)("bistro22"))).Put("note", ((V)("A glossy white tulip table on one slim pedestal, with a bud vase holding a pink tulip and a little book."))).V).Put("LIV-059", NewObj(2).Put("spec", ((V)("tambour22"))).Put("note", ((V)("A small oak cabinet with a fluted tambour door slid half open to show books inside. A glass of water and reading glasses on top."))).V).Put("LIV-079", NewObj(3).Put("spec", ((V)("marq22"))).Put("live", ((V)("Candle"))).Put("note", ((V)("A solid block of glossy black Nero Marquina marble with white veins running over its faces, with a brass candle holder and a flickering candle."))).V).Put("LIV-099", NewObj(3).Put("spec", ((V)("lev22"))).Put("live", ((V)("Floating"))).Put("note", ((V)("A white round top floats over a glowing base and gently bobs. Rings of light rise between them and the phone on the top charges wirelessly."))).V).V);
edit21_58 = GetC(RD_8, "edit", ref _ic[232]);
Set(RD_8, "edit", Fn((V _arrowThis1847, int _argc1840, V rows_1846, V _a1843, V _a1844, V _a1845, V[] _rest1841) => {
return InvokeC(Call(edit21_58, V.Undef, rows_1846), "map", ref _ic[237], Fn((V _arrowThis1855, int _argc1848, V r_1854, V _a1851, V _a1852, V _a1853, V[] _rest1849) => {
return (Truthy(GetK(GetC(RD_8, "SET22", ref _ic[235]), GetC(r_1854, "id", ref _ic[236]))) ? Object_assign(NewObj(0).V, r_1854, GetK(GetC(RD_8, "SET22", ref _ic[233]), GetC(r_1854, "id", ref _ic[234]))) : r_1854);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H22", NewObj(11).Put("band", band_50).Put("prism", prism_49).Put("R0", R0_46).Put("glue", glue_48).Put("rp", rp_47).Put("RG", RG_51).Put("ell", ell_52).Put("TOP", TOP_53).Put("book", book_54).Put("mug", mug_55).Put("sprig", sprig_56).V);
Set(RD_8, "PLUS22", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
