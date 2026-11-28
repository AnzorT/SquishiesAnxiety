// reno-plus24.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus24_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^<g transform=\"translate\\([^\"]*\\) scale\\([^\"]*\\)\">.*?<\\/g>", "");
        // rr (reno-plus24.js:56), called directly
        static double H596(double y_576) { return (6D * ((y_576 < 4D) ? (0.45 + ((0.5 * y_576) / 4D)) : (0.95 + ((1.3 * (y_576 - 4D)) / 9D)))); }
        // sl (reno-plus24.js:56), called directly
        static double H608(double y_584) { return ((y_584 < 4D) ? 0.75 : 0.867); }
        // r (reno-plus24.js:144), called directly
        static double H1282(double y_1271) { return ((9D * (0.9 + ((0.1 * (y_1271 - 13.7)) / 9D))) + 0.04); }
        // rV (reno-plus24.js:612), called directly
        static double H4965(double y_4893) { return (6D * ((y_4893 < 7D) ? (0.86 + ((0.14 * y_4893) / 7D)) : (1D - ((0.34 * (y_4893 - 7D)) / 13D)))); }
        // rC (reno-plus24.js:697), called directly
        static double H5791(double y_5709) { return (10D * (0.8 + ((0.2 * (y_5709 - 1D)) / 14D))); }
        // rS (reno-plus24.js:749), called directly
        static double H6143(double y_6117) { return (15.2 * (0.72 + ((0.28 * (y_6117 - 33D)) / 5D))); }
        static readonly IC[] _ic = new IC[596];
        public static void Run()
        {
Call(Named(boot_63 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V box_11 = default;
V cyl_12 = default;
V ball_13 = default;
V shade_14 = default;
V mix_15 = default;
V N_16 = default;
double PI_17 = 0;
V BR_18 = default;
V CH_19 = default;
V tilt_20 = default;
V rotF_21 = default;
V rod_22 = default;
V pipe_23 = default;
V M__24 = default;
V W__25 = default;
V F__26 = default;
V PL_27 = default;
V rep_28 = default;
V band_29 = default;
V R0_30 = default;
V glue_31 = default;
V rp_32 = default;
V book_33 = default;
V add_34 = default;
V sub_35 = default;
V mul_36 = default;
V cr_37 = default;
V nz_38 = default;
V X3_39 = default;
V Y3_40 = default;
V Z3_41 = default;
V cN_42 = default;
V wv_43 = default;
V dec_44 = default;
V elP_45 = default;
V spot_46 = default;
V rrect_47 = default;
V bb_48 = default;
V at_49 = default;
V ext_50 = default;
V ringY_51 = default;
V ringC_52 = default;
V ST62_53 = default;
V grainX_54 = default;
V speck_55 = default;
V seg_56 = default;
V edit23_57 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[0]);
X_9 = GetC(G("window"), "House3D", ref _ic[1]);
if (!(Truthy((((((RD_8 is var _t58 && !Truthy(_t58) ? _t58 : GetC(RD_8, "PLUS23", ref _ic[2])) is var _t59 && !Truthy(_t59) ? _t59 : GetC(RD_8, "H22", ref _ic[3])) is var _t60 && !Truthy(_t60) ? _t60 : GetC(RD_8, "H16", ref _ic[4])) is var _t61 && !Truthy(_t61) ? _t61 : X_9) is var _t62 && !Truthy(_t62) ? _t62 : GetC(X_9, "K", ref _ic[5]))))) {
Call(G("setTimeout"), V.Undef, boot_63.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS24", ref _ic[6]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[7]);
{ V _t64 = K_10;
if (_t64.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t64));
{ V _t65 = Get(_t64, "box");
box_11 = _t65; }
{ V _t66 = Get(_t64, "cyl");
cyl_12 = _t66; }
{ V _t67 = Get(_t64, "ball");
ball_13 = _t67; }
{ V _t68 = Get(_t64, "shade");
shade_14 = _t68; }
{ V _t69 = Get(_t64, "mix");
mix_15 = _t69; } }
N_16 = GetC(RD_8, "N", ref _ic[8]);
PI_17 = System.Math.PI;
BR_18 = ((V)("#d4a548"));
CH_19 = ((V)("#d5dde2"));
{ V _t70 = GetC(RD_8, "H16", ref _ic[9]);
if (_t70.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t70));
{ V _t71 = Get(_t70, "tilt");
tilt_20 = _t71; }
{ V _t72 = Get(_t70, "rotF");
rotF_21 = _t72; }
{ V _t73 = Get(_t70, "rod");
rod_22 = _t73; }
{ V _t74 = Get(_t70, "pipe");
pipe_23 = _t74; }
{ V _t75 = Get(_t70, "M_");
M__24 = _t75; }
{ V _t76 = Get(_t70, "W_");
W__25 = _t76; }
{ V _t77 = Get(_t70, "F_");
F__26 = _t77; }
{ V _t78 = Get(_t70, "PL");
PL_27 = _t78; }
{ V _t79 = Get(_t70, "rep");
rep_28 = _t79; } }
{ V _t80 = GetC(RD_8, "H22", ref _ic[10]);
if (_t80.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t80));
{ V _t81 = Get(_t80, "band");
band_29 = _t81; }
{ V _t82 = Get(_t80, "R0");
R0_30 = _t82; }
{ V _t83 = Get(_t80, "glue");
glue_31 = _t83; }
{ V _t84 = Get(_t80, "rp");
rp_32 = _t84; }
{ V _t85 = Get(_t80, "book");
book_33 = _t85; } }
add_34 = FnTup((V _arrowThis94, int _argc86, V a_92, V b_93, V _a90, V _a91, V[] _rest87) => {
return new Tup(Add(GetIdx(a_92, 0D), GetIdx(b_93, 0D)), Add(GetIdx(a_92, 1D), GetIdx(b_93, 1D)), Add(GetIdx(a_92, 2D), GetIdx(b_93, 2D)));
}, 2, "", true);
sub_35 = FnTup((V _arrowThis103, int _argc95, V a_101, V b_102, V _a99, V _a100, V[] _rest96) => {
return new Tup(((V)((ToNum(GetIdx(a_101, 0D)) - ToNum(GetIdx(b_102, 0D))))), ((V)((ToNum(GetIdx(a_101, 1D)) - ToNum(GetIdx(b_102, 1D))))), ((V)((ToNum(GetIdx(a_101, 2D)) - ToNum(GetIdx(b_102, 2D))))));
}, 2, "", true);
mul_36 = FnTup((V _arrowThis112, int _argc104, V a_110, V k_111, V _a108, V _a109, V[] _rest105) => {
return new Tup(((V)((ToNum(GetIdx(a_110, 0D)) * ToNum(k_111)))), ((V)((ToNum(GetIdx(a_110, 1D)) * ToNum(k_111)))), ((V)((ToNum(GetIdx(a_110, 2D)) * ToNum(k_111)))));
}, 2, "", true);
cr_37 = FnTup((V _arrowThis121, int _argc113, V a_119, V b_120, V _a117, V _a118, V[] _rest114) => {
return new Tup(((V)(((ToNum(GetIdx(a_119, 1D)) * ToNum(GetIdx(b_120, 2D))) - (ToNum(GetIdx(a_119, 2D)) * ToNum(GetIdx(b_120, 1D)))))), ((V)(((ToNum(GetIdx(a_119, 2D)) * ToNum(GetIdx(b_120, 0D))) - (ToNum(GetIdx(a_119, 0D)) * ToNum(GetIdx(b_120, 2D)))))), ((V)(((ToNum(GetIdx(a_119, 0D)) * ToNum(GetIdx(b_120, 1D))) - (ToNum(GetIdx(a_119, 1D)) * ToNum(GetIdx(b_120, 0D)))))));
}, 2, "", true);
nz_38 = FnTup((V _arrowThis129, int _argc122, V a_128, V _a125, V _a126, V _a127, V[] _rest123) => {
V L_130 = default;
L_130 = (((V)(Hypot(ToNum(GetIdx(a_128, 0D)), ToNum(GetIdx(a_128, 1D)), ToNum(GetIdx(a_128, 2D))))) is var _t131 && Truthy(_t131) ? _t131 : ((V)(1D)));
return new Tup(((V)((ToNum(GetIdx(a_128, 0D)) / ToNum(L_130)))), ((V)((ToNum(GetIdx(a_128, 1D)) / ToNum(L_130)))), ((V)((ToNum(GetIdx(a_128, 2D)) / ToNum(L_130)))));
return default;
}, 1, "", true);
X3_39 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)));
Y3_40 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
Z3_41 = Arr(((V)(0D)), ((V)(0D)), ((V)(1D)));
cN_42 = FnTup((V _arrowThis139, int _argc132, V a_138, V _a135, V _a136, V _a137, V[] _rest133) => {
return new Tup(((V)(FdLibm.Cos(ToNum(a_138)))), ((V)(0D)), ((V)(FdLibm.Sin(ToNum(a_138)))));
}, 1, "", true);
wv_43 = Fn((V _arrowThis148, int _argc140, V m_146, V f_147, V _a144, V _a145, V[] _rest141) => {
return Call(rep_28, V.Undef, Add(m_146, ((V)(1D))), Fn((V _arrowThis156, int _argc149, V i_155, V _a152, V _a153, V _a154, V[] _rest150) => {
return Call(f_147, V.Undef, ((V)((ToNum(i_155) / ToNum(m_146)))));
}, 1, "", true));
}, 2, "", true);
dec_44 = Fn((V _arrowThis165, int _argc157, V col_163, V o_164, V _a161, V _a162, V[] _rest158) => {
V S_166 = default;
double LF_167 = 0;
S_166 = Object_assign(NewObj(6).Put("faces", Arr()).Put("pts", Arr()).Put("col", col_163).Put("cv", ((V)(0D))).Put("zb", ((V)(0D))).Put("noOut", ((V)(1D))).V, (o_164 is var _t168 && Truthy(_t168) ? _t168 : NewObj(0).V));
LF_167 = 0.05;
Set(S_166, "line", Fn((V _arrowThis179, int _argc169, V P_175, V Nn_176, V w_177, V tp_178, V[] _rest170) => {
V n_180 = default;
V nn_181 = default;
V L_182 = default;
n_180 = GetC(P_175, "length", ref _ic[11]);
if (LtN(n_180, 2D)) {
return S_166;
}
nn_181 = Fn((V _arrowThis190, int _argc183, V i_189, V _a186, V _a187, V _a188, V[] _rest184) => {
return ((GetIdx(Nn_176, 0D).O is JsArray) ? GetK(Nn_176, i_189) : Nn_176);
}, 1, "", true);
L_182 = InvokeC(P_175, "map", ref _ic[12], FnTup((V _arrowThis199, int _argc191, V p_197, V i_198, V _a195, V _a196, V[] _rest192) => {
V t_200 = default;
V q_201 = default;
V sd_202 = default;
double k_203 = 0;
V b_204 = default;
t_200 = Call(nz_38, V.Undef, Call(sub_35, V.Undef, GetIdx(P_175, Min((ToNum(n_180) - 1D), ToNum(Add(i_198, ((V)(1D)))))), GetIdx(P_175, Max(0D, (ToNum(i_198) - 1D)))));
q_201 = Call(nn_181, V.Undef, i_198);
sd_202 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, t_200, q_201));
k_203 = (((Truthy(tp_178) ? Max(0.2, FdLibm.Sin(((PI_17 * ToNum(i_198)) / (ToNum(n_180) - 1D)))) : 1D) * ToNum(w_177)) / 2D);
b_204 = Call(add_34, V.Undef, p_197, Call(mul_36, V.Undef, q_201, ((V)(LF_167))));
return new Tup(Call(add_34, V.Undef, b_204, Call(mul_36, V.Undef, sd_202, ((V)(k_203)))), Call(add_34, V.Undef, b_204, Call(mul_36, V.Undef, sd_202, ((V)((-k_203))))));
return default;
}, 2, "", true));
{
double i_205 = 0;
i_205 = 0D;
while (true) {
if (!((i_205 < (ToNum(n_180) - 1D)))) break;
V q_207 = default;
q_207 = Arr(GetIdx(GetIdx(L_182, i_205), 0D), GetIdx(GetIdx(L_182, (i_205 + 1D)), 0D), GetIdx(GetIdx(L_182, (i_205 + 1D)), 1D), GetIdx(GetIdx(L_182, i_205), 1D));
InvokeC(GetC(S_166, "faces", ref _ic[13]), "push", ref _ic[14], NewObj(2).Put("q", q_207).Put("n", Call(nz_38, V.Undef, Call(add_34, V.Undef, Call(nn_181, V.Undef, ((V)(i_205))), Call(nn_181, V.Undef, ((V)((i_205 + 1D))))))).V);
InvokeC(q_207, "forEach", ref _ic[18], Fn((V _arrowThis215, int _argc208, V p_214, V _a211, V _a212, V _a213, V[] _rest209) => {
return InvokeC(GetC(S_166, "pts", ref _ic[16]), "push", ref _ic[17], InvokeC(p_214, "slice", ref _ic[15]));
}, 1, "", true));
i_205++;
}
}
return S_166;
return default;
}, 4, "", true));
Set(S_166, "poly", Fn((V _arrowThis224, int _argc216, V P_222, V n_223, V _a220, V _a221, V[] _rest217) => {
V q_225 = default;
q_225 = InvokeC(P_222, "map", ref _ic[19], FnTup((V _arrowThis233, int _argc226, V p_232, V _a229, V _a230, V _a231, V[] _rest227) => {
return CallT(add_34, V.Undef, p_232, Call(mul_36, V.Undef, n_223, ((V)(LF_167))));
}, 1, "", true));
InvokeC(GetC(S_166, "faces", ref _ic[21]), "push", ref _ic[22], NewObj(2).Put("q", q_225).Put("n", InvokeC(n_223, "slice", ref _ic[20])).V);
InvokeC(q_225, "forEach", ref _ic[26], Fn((V _arrowThis241, int _argc234, V p_240, V _a237, V _a238, V _a239, V[] _rest235) => {
return InvokeC(GetC(S_166, "pts", ref _ic[24]), "push", ref _ic[25], InvokeC(p_240, "slice", ref _ic[23]));
}, 1, "", true));
return S_166;
return default;
}, 2, "", true));
return S_166;
return default;
}, 2, "", true);
elP_45 = Fn((V _arrowThis254, int _argc242, V c_248, V u_249, V v_250, V rx_251, V[] _rest243) => {
V ry_252 = default;
V m_253 = default;
ry_252 = (_argc242 > 4 ? _rest243[0] : V.Undef);
m_253 = (_argc242 > 5 ? _rest243[1] : V.Undef);
return Call(rep_28, V.Undef, (m_253 is var _t255 && Truthy(_t255) ? _t255 : ((V)(10D))), FnTup((V _arrowThis263, int _argc256, V i_262, V _a259, V _a260, V _a261, V[] _rest257) => {
double a_264 = 0;
a_264 = (((ToNum(i_262) / ToNum((m_253 is var _t265 && Truthy(_t265) ? _t265 : ((V)(10D))))) * 2D) * PI_17);
return CallT(add_34, V.Undef, c_248, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_249, ((V)((FdLibm.Cos(a_264) * ToNum(rx_251))))), Call(mul_36, V.Undef, v_250, ((V)((FdLibm.Sin(a_264) * ToNum(ry_252)))))));
return default;
}, 1, "", true));
}, 6, "", true);
spot_46 = Fn((V _arrowThis279, int _argc266, V D_272, V c_273, V n_274, V rx_275, V[] _rest267) => {
V u_280 = default;
V v_281 = default;
V ry_276 = default;
V rot_277 = default;
V m_278 = default;
ry_276 = (_argc266 > 4 ? _rest267[0] : V.Undef);
rot_277 = (_argc266 > 5 ? _rest267[1] : V.Undef);
m_278 = (_argc266 > 6 ? _rest267[2] : V.Undef);
u_280 = ((System.Math.Abs(ToNum(GetIdx(n_274, 1D))) > 0.9) ? X3_39 : Call(nz_38, V.Undef, Call(cr_37, V.Undef, Y3_40, n_274)));
v_281 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, n_274, u_280));
if (Truthy(rot_277)) {
double a_282 = 0;
double b_283 = 0;
V u2_284 = default;
a_282 = FdLibm.Cos(ToNum(rot_277));
b_283 = FdLibm.Sin(ToNum(rot_277));
u2_284 = Call(add_34, V.Undef, Call(mul_36, V.Undef, u_280, ((V)(a_282))), Call(mul_36, V.Undef, v_281, ((V)(b_283))));
v_281 = Call(add_34, V.Undef, Call(mul_36, V.Undef, v_281, ((V)(a_282))), Call(mul_36, V.Undef, u_280, ((V)((-b_283)))));
u_280 = u2_284;
}
return InvokeC(D_272, "poly", ref _ic[27], Call(elP_45, V.Undef, c_273, u_280, v_281, rx_275, ry_276, (m_278 is var _t285 && Truthy(_t285) ? _t285 : ((V)(8D)))), n_274);
return default;
}, 7, "", true);
rrect_47 = Fn((V _arrowThis300, int _argc286, V cx_292, V y_293, V cz_294, V w_295, V[] _rest287) => {
double c_301 = 0;
double s_302 = 0;
V d_296 = default;
V yaw_297 = default;
V ox_298 = default;
V oz_299 = default;
d_296 = (_argc286 > 4 ? _rest287[0] : V.Undef);
yaw_297 = (_argc286 > 5 ? _rest287[1] : V.Undef);
ox_298 = (_argc286 > 6 ? _rest287[2] : V.Undef);
oz_299 = (_argc286 > 7 ? _rest287[3] : V.Undef);
c_301 = FdLibm.Cos(ToNum((yaw_297 is var _t303 && Truthy(_t303) ? _t303 : ((V)(0D)))));
s_302 = FdLibm.Sin(ToNum((yaw_297 is var _t304 && Truthy(_t304) ? _t304 : ((V)(0D)))));
ox_298 = (ox_298 is var _t305 && Truthy(_t305) ? _t305 : ((V)(0D)));
oz_299 = (oz_299 is var _t306 && Truthy(_t306) ? _t306 : ((V)(0D)));
return InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D)))), "map", ref _ic[28], FnTup((V _arrowThis318, int _argc307, V _a309, V _a310, V _a311, V _a312, V[] _rest308) => {
V u_319 = default;
V v_320 = default;
V a_315 = default;
V b_317 = default;
{ V _t313 = ListOf(_a309);
{ V _t314 = GetIdx(_t313, 0D);
a_315 = _t314; }
{ V _t316 = GetIdx(_t313, 1D);
b_317 = _t316; }
}
u_319 = Add(ox_298, ((V)(((ToNum(a_315) * ToNum(w_295)) / 2D))));
v_320 = Add(oz_299, ((V)(((ToNum(b_317) * ToNum(d_296)) / 2D))));
return new Tup(((V)((ToNum(Add(cx_292, ((V)((ToNum(u_319) * c_301))))) - (ToNum(v_320) * s_302)))), y_293, Add(Add(cz_294, ((V)((ToNum(u_319) * s_302)))), ((V)((ToNum(v_320) * c_301)))));
return default;
}, 1, "", true));
return default;
}, 8, "", true);
bb_48 = Fn((V _arrowThis328, int _argc321, V S_327, V _a324, V _a325, V _a326, V[] _rest322) => {
V L_329 = default;
L_329 = Arr(((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))));
InvokeC(GetC(S_327, "pts", ref _ic[29]), "forEach", ref _ic[30], Fn((V _arrowThis337, int _argc330, V p_336, V _a333, V _a334, V _a335, V[] _rest331) => {
{
double k_338 = 0;
k_338 = 0D;
while (true) {
if (!((k_338 < 3D))) break;
if (Lt(GetIdx(p_336, k_338), GetIdx(L_329, (2D * k_338)))) {
SetIdx(L_329, (2D * k_338), GetIdx(p_336, k_338));
}
if (Gt(GetIdx(p_336, k_338), GetIdx(L_329, ((2D * k_338) + 1D)))) {
SetIdx(L_329, ((2D * k_338) + 1D), GetIdx(p_336, k_338));
}
k_338++;
}
}
return default;
}, 1, "", true));
return L_329;
return default;
}, 1, "", true);
at_49 = Fn((V _arrowThis351, int _argc340, V o_346, V p_347, V col_348, V m_349, V[] _rest341) => {
V best_352 = default;
double bv_353 = 0;
V all_350 = default;
all_350 = (_argc340 > 4 ? _rest341[0] : V.Undef);
m_349 = (m_349.IsNullish ? ((V)(0.6)) : m_349);
best_352 = V.Null;
bv_353 = 1000000000000000000D;
InvokeC(o_346, "forEach", ref _ic[34], Fn((V _arrowThis361, int _argc354, V S_360, V _a357, V _a358, V _a359, V[] _rest355) => {
Tup L_362 = default;
double v_363 = 0;
if (Truthy((((GetC(S_360, "par", ref _ic[31]) is var _t364 && !Truthy(_t364) ? _t364 : (!(Truthy(all_350)) ? V.True : V.False)) is var _t366 && Truthy(_t366) ? _t366 : (col_348 is var _t365 && !Truthy(_t365) ? _t365 : (!SEq(GetC(S_360, "col", ref _ic[32]), col_348) ? V.True : V.False))) is var _t367 && Truthy(_t367) ? _t367 : (!(Truthy(GetC(S_360, "pts", ref _ic[33]))) ? V.True : V.False)))) {
return default;
}
L_362 = CallT(bb_48, V.Undef, S_360);
if ((((((LtN(GetIdx(p_347, 0D), (ToNum(L_362.Get(0)) - ToNum(m_349))) || Gt(GetIdx(p_347, 0D), Add(L_362.Get(1), m_349))) || LtN(GetIdx(p_347, 1D), (ToNum(L_362.Get(2)) - ToNum(m_349)))) || Gt(GetIdx(p_347, 1D), Add(L_362.Get(3), m_349))) || LtN(GetIdx(p_347, 2D), (ToNum(L_362.Get(4)) - ToNum(m_349)))) || Gt(GetIdx(p_347, 2D), Add(L_362.Get(5), m_349)))) {
return default;
}
v_363 = ((((ToNum(L_362.Get(1)) - ToNum(L_362.Get(0))) + 0.1) * ((ToNum(L_362.Get(3)) - ToNum(L_362.Get(2))) + 0.1)) * ((ToNum(L_362.Get(5)) - ToNum(L_362.Get(4))) + 0.1));
if ((v_363 < bv_353)) {
bv_353 = v_363;
best_352 = S_360;
}
return default;
}, 1, "", true));
return best_352;
return default;
}, 5, "", true);
ext_50 = Fn((V _arrowThis377, int _argc368, V src_374, V f_375, V more_376, V _a373, V[] _rest369) => {
return Fn((V _arrowThis385, int _argc378, V S_384, V _a381, V _a382, V _a383, V[] _rest379) => {
V B_386 = default;
V D_387 = default;
B_386 = InvokeK(N_16, src_374, S_384);
D_387 = Object_assign(NewObj(0).V, B_386, (more_376 is var _t388 && Truthy(_t388) ? _t388 : NewObj(0).V));
if (Truthy(GetC(B_386, "build", ref _ic[35]))) {
Set(D_387, "build", Fn((V _arrowThis396, int _argc389, V _a391, V _a392, V _a393, V _a394, V[] _rest390) => {
V o_397 = default;
V a_395 = default;
a_395 = RestArgs(0, _argc389, _a391, _a392, _a393, _a394, _rest390);
o_397 = InvokeSpread(B_386, "build", new ArrBuilder().Spread(a_395).V);
Call(f_375, V.Undef, o_397, Call(glue_31, V.Undef, o_397), Call(R0_30, V.Undef, ((V)(JsStrBuf.Begin().V(src_374).S("24").End()))));
return o_397;
return default;
}, 1, "", true));
}
return D_387;
return default;
}, 1, "", true);
}, 3, "", true);
ringY_51 = Fn((V _arrowThis411, int _argc398, V D_404, V cx_405, V cz_406, V r_407, V[] _rest399) => {
V y_408 = default;
V w_409 = default;
V m_410 = default;
y_408 = (_argc398 > 4 ? _rest399[0] : V.Undef);
w_409 = (_argc398 > 5 ? _rest399[1] : V.Undef);
m_410 = (_argc398 > 6 ? _rest399[2] : V.Undef);
return InvokeC(D_404, "line", ref _ic[36], Call(wv_43, V.Undef, (m_410 is var _t412 && Truthy(_t412) ? _t412 : ((V)(40D))), FnTup((V _arrowThis420, int _argc413, V t_419, V _a416, V _a417, V _a418, V[] _rest414) => {
return new Tup(Add(cx_405, ((V)((FdLibm.Cos(((ToNum(t_419) * 2D) * PI_17)) * ToNum(r_407))))), y_408, Add(cz_406, ((V)((FdLibm.Sin(((ToNum(t_419) * 2D) * PI_17)) * ToNum(r_407))))));
}, 1, "", true)), Y3_40, w_409);
}, 7, "", true);
ringC_52 = Fn((V _arrowThis436, int _argc421, V D_427, V cx_428, V cz_429, V r_430, V[] _rest422) => {
V y_431 = default;
V w_432 = default;
V m_433 = default;
V wob_434 = default;
V ph_435 = default;
y_431 = (_argc421 > 4 ? _rest422[0] : V.Undef);
w_432 = (_argc421 > 5 ? _rest422[1] : V.Undef);
m_433 = (_argc421 > 6 ? _rest422[2] : V.Undef);
wob_434 = (_argc421 > 7 ? _rest422[3] : V.Undef);
ph_435 = (_argc421 > 8 ? _rest422[4] : V.Undef);
return InvokeC(D_427, "line", ref _ic[37], Call(wv_43, V.Undef, (m_433 is var _t437 && Truthy(_t437) ? _t437 : ((V)(40D))), FnTup((V _arrowThis445, int _argc438, V t_444, V _a441, V _a442, V _a443, V[] _rest439) => {
double a_446 = 0;
a_446 = ((ToNum(t_444) * 2D) * PI_17);
return new Tup(Add(cx_428, ((V)((FdLibm.Cos(a_446) * ToNum(r_430))))), Add(y_431, ((V)((Truthy(wob_434) ? (ToNum(wob_434) * FdLibm.Sin(ToNum(Add(((V)((a_446 * 3D))), (ph_435 is var _t447 && Truthy(_t447) ? _t447 : ((V)(0D))))))) : 0D)))), Add(cz_429, ((V)((FdLibm.Sin(a_446) * ToNum(r_430))))));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, (m_433 is var _t448 && Truthy(_t448) ? _t448 : ((V)(40D))), FnTup((V _arrowThis456, int _argc449, V t_455, V _a452, V _a453, V _a454, V[] _rest450) => {
return CallT(cN_42, V.Undef, ((V)(((ToNum(t_455) * 2D) * PI_17))));
}, 1, "", true)), w_432);
}, 9, "", true);
Set(N_16, "torch24", Call(ext_50, V.Undef, ((V)("torch22")), Fn((V _arrowThis466, int _argc457, V o_463, V on_464, V R_465, V _a462, V[] _rest458) => {
V ST_467 = default;
double TA_468 = 0;
V piv_469 = default;
V RT_470 = default;
V P_471 = default;
V BS_472 = default;
V PO_473 = default;
V TP_474 = default;
V SH_475 = default;
V CD_476 = default;
ST_467 = ((V)("#8a8f94"));
TA_468 = (-0.22);
piv_469 = Arr(((V)(7D)), ((V)(121D)), ((V)(7D)));
RT_470 = Call(rotF_21, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_468)));
P_471 = Fn((V _arrowThis484, int _argc477, V v_483, V _a480, V _a481, V _a482, V[] _rest478) => {
return Call(rp_32, V.Undef, RT_470, piv_469, v_483);
}, 1, "", true);
BS_472 = Call(at_49, V.Undef, o_463, Arr(((V)(9D)), ((V)(1D)), ((V)(0D))), ST_467);
if (Truthy(BS_472)) {
V d1_485 = default;
V d2_486 = default;
V d3_487 = default;
V SK_488 = default;
V SK2_489 = default;
V SK3_490 = default;
d1_485 = Call(dec_44, V.Undef, ((V)("#dfe4e8")), NewObj(1).Put("op", ((V)(0.5))).V);
d2_486 = Call(dec_44, V.Undef, ((V)("#3e3428")), NewObj(1).Put("op", ((V)(0.55))).V);
d3_487 = Call(dec_44, V.Undef, ((V)("#9a5a2e")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Arr(((V)(4D)), ((V)(5.6)), ((V)(7.2)), ((V)(8.8)), ((V)(10D))), "forEach", ref _ic[38], Fn((V _arrowThis499, int _argc491, V r_497, V k_498, V _a495, V _a496, V[] _rest492) => {
return Call(ringY_51, V.Undef, d1_485, ((V)(0D)), ((V)(0D)), r_497, ((V)(3D)), ((V)((NumTruthy((ToNum(k_498) % 2D)) ? 0.12 : 0.2))), ((V)(48D)));
}, 2, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis506, int _argc500, V _a502, V _a503, V _a504, V _a505, V[] _rest501) => {
double a_507 = 0;
double r_508 = 0;
double L_509 = 0;
V b_510 = default;
V p_511 = default;
a_507 = ((ToNum(Call(R_465, V.Undef)) * 2D) * PI_17);
r_508 = (4.4 + (ToNum(Call(R_465, V.Undef)) * 5D));
L_509 = (1.2 + (ToNum(Call(R_465, V.Undef)) * 2D));
b_510 = Add(((V)((a_507 + 1.3))), Call(R_465, V.Undef));
p_511 = Arr(((V)((FdLibm.Cos(a_507) * r_508))), ((V)(3D)), ((V)((FdLibm.Sin(a_507) * r_508))));
InvokeC(d2_486, "line", ref _ic[39], Arr(p_511, Call(add_34, V.Undef, p_511, Arr(((V)((FdLibm.Cos(ToNum(b_510)) * L_509))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(b_510)) * L_509)))))), Y3_40, ((V)(0.18)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis518, int _argc512, V _a514, V _a515, V _a516, V _a517, V[] _rest513) => {
double a_519 = 0;
double r_520 = 0;
a_519 = ((ToNum(Call(R_465, V.Undef)) * 2D) * PI_17);
r_520 = (4.2 + (ToNum(Call(R_465, V.Undef)) * 5.6));
Call(spot_46, V.Undef, d3_487, Arr(((V)((FdLibm.Cos(a_519) * r_520))), ((V)(3D)), ((V)((FdLibm.Sin(a_519) * r_520)))), Y3_40, ((V)((0.3 + (ToNum(Call(R_465, V.Undef)) * 0.6)))), ((V)((0.2 + (ToNum(Call(R_465, V.Undef)) * 0.35)))), ((V)((ToNum(Call(R_465, V.Undef)) * 3D))));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis527, int _argc521, V _a523, V _a524, V _a525, V _a526, V[] _rest522) => {
double a_528 = 0;
a_528 = ((ToNum(Call(R_465, V.Undef)) * 2D) * PI_17);
Call(spot_46, V.Undef, d3_487, Arr(((V)((FdLibm.Cos(a_528) * 11.9))), ((V)(1.4)), ((V)((FdLibm.Sin(a_528) * 11.9)))), Call(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(a_528))), ((V)(0.78)), ((V)(FdLibm.Sin(a_528))))), ((V)((0.6 + (ToNum(Call(R_465, V.Undef)) * 0.6)))), ((V)(0.3)), ((V)(0D)));
return default;
}, 0, "", true));
SK_488 = Call(dec_44, V.Undef, ((V)("#f28a3a")));
InvokeC(SK_488, "poly", ref _ic[40], Call(elP_45, V.Undef, Arr(((V)(5D)), ((V)(3D)), ((V)((-4.6)))), X3_39, Z3_41, ((V)(2.2)), ((V)(1.5)), ((V)(14D))), Y3_40);
SK2_489 = Call(dec_44, V.Undef, ((V)("#fff4dc")));
InvokeC(SK2_489, "poly", ref _ic[41], Call(elP_45, V.Undef, Arr(((V)(5D)), ((V)(3D)), ((V)((-4.6)))), X3_39, Z3_41, ((V)(1.5)), ((V)(0.95)), ((V)(12D))), Y3_40);
SK3_490 = Call(dec_44, V.Undef, ((V)("#5a3a22")));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis536, int _argc529, V i_535, V _a532, V _a533, V _a534, V[] _rest530) => {
return InvokeC(SK3_490, "line", ref _ic[42], Arr(Arr(((V)((4.1 + (ToNum(i_535) * 0.42)))), ((V)(3D)), ((V)((-5.1)))), Arr(((V)((4.1 + (ToNum(i_535) * 0.42)))), ((V)(3D)), ((V)((-4.1))))), Y3_40, ((V)((NumTruthy((ToNum(i_535) % 2D)) ? 0.12 : 0.22))));
}, 1, "", true));
Call(on_464, V.Undef, BS_472, Arr(Call(band_29, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13.06)), ((V)(0.9)), ((V)("#2a2b30")), NewObj(2).Put("n", ((V)(26D))).Put("noOut", ((V)(1D))).V), d1_485, d2_486, d3_487, SK_488, SK2_489, SK3_490));
}
PO_473 = Call(at_49, V.Undef, o_463, Arr(((V)(0.4)), ((V)(27D)), ((V)(0.2))), ST_467);
if (Truthy(PO_473)) {
double y_537 = 0;
double x_538 = 0;
double z_539 = 0;
V d_540 = default;
y_537 = 33D;
x_538 = ((0.8 * (y_537 - 5.4)) / 42.6);
z_539 = ((0.4 * (y_537 - 5.4)) / 42.6);
d_540 = Call(dec_44, V.Undef, ((V)("#8a4a24")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis547, int _argc541, V _a543, V _a544, V _a545, V _a546, V[] _rest542) => {
double a_548 = 0;
double yy_549 = 0;
double xx_550 = 0;
double zz_551 = 0;
a_548 = ((ToNum(Call(R_465, V.Undef)) * 2D) * PI_17);
yy_549 = (8D + (ToNum(Call(R_465, V.Undef)) * 36D));
xx_550 = ((0.8 * (yy_549 - 5.4)) / 42.6);
zz_551 = ((0.4 * (yy_549 - 5.4)) / 42.6);
Call(spot_46, V.Undef, d_540, Arr(((V)((xx_550 + FdLibm.Cos(a_548)))), ((V)(yy_549)), ((V)((zz_551 + FdLibm.Sin(a_548))))), Call(cN_42, V.Undef, ((V)(a_548))), ((V)(0.32)), ((V)((0.5 + (ToNum(Call(R_465, V.Undef)) * 0.7)))), ((V)(0D)));
return default;
}, 0, "", true));
Call(on_464, V.Undef, PO_473, Arr(d_540, Call(cyl_12, V.Undef, ((V)(x_538)), ((V)((y_537 - 1.7))), ((V)(z_539)), ((V)(1.8)), ((V)(3.4)), ((V)("#2a2b30")), Call(PL_27, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(band_29, V.Undef, ((V)(x_538)), ((V)((y_537 + 1.1))), ((V)(z_539)), ((V)(1.82)), ((V)(0.35)), ((V)("#5c6166")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V)));
Call(on_464, V.Undef, PO_473, Arr(Call(box_11, V.Undef, ((V)(x_538)), ((V)((y_537 - 0.8))), ((V)((z_539 + 1.9))), ((V)(1.3)), ((V)(1.4)), ((V)(1.2)), ((V)("#e8e2d4")), Call(PL_27, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))), Z3_41);
}
TP_474 = Call(at_49, V.Undef, o_463, Arr(((V)(0.3)), ((V)(62D)), ((V)(0.5))), ((V)("#b9bec4")), ((V)(0.6)), ((V)(1D)));
if (Truthy(TP_474)) {
V d_552 = default;
d_552 = Call(dec_44, V.Undef, ((V)("#7d8288")), NewObj(1).Put("op", ((V)(0.55))).V);
InvokeC(Arr(((V)(60.9)), ((V)(62.4)), ((V)(63.8))), "forEach", ref _ic[43], Fn((V _arrowThis561, int _argc553, V y_559, V k_560, V _a557, V _a558, V[] _rest554) => {
return Call(ringC_52, V.Undef, d_552, ((V)(0.3)), ((V)(0.5)), ((V)(1.62)), y_559, ((V)(0.16)), ((V)(16D)), ((V)(0.25)), k_560);
}, 2, "", true));
Call(on_464, V.Undef, TP_474, Arr(d_552));
Call(on_464, V.Undef, TP_474, Arr(Call(tilt_20, V.Undef, Call(box_11, V.Undef, ((V)(1.95)), ((V)(59.6)), ((V)(1.2)), ((V)(0.25)), ((V)(2.4)), ((V)(1.4)), ((V)("#c6cbd0")), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.25)), Arr(((V)(1.9)), ((V)(62D)), ((V)(1.2))))), X3_39);
}
SH_475 = Call(at_49, V.Undef, o_463, Call(P_471, V.Undef, Arr(((V)(7D)), ((V)(125D)), ((V)(7D)))), ((V)("#eadcbe")), ((V)(0.6)), ((V)(1D)));
if (Truthy(SH_475)) {
V rr_562 = default;
V sl_563 = default;
V pt_564 = default;
V nn_565 = default;
V RB_566 = default;
V HL_567 = default;
V SC_568 = default;
V CK_569 = default;
rr_562 = Fn((V _arrowThis577, int _argc570, V y_576, V _a573, V _a574, V _a575, V[] _rest571) => {
return ((V)((6D * (LtN(y_576, 4D) ? (0.45 + ((0.5 * ToNum(y_576)) / 4D)) : (0.95 + ((1.3 * (ToNum(y_576) - 4D)) / 9D))))));
}, 1, "", true);
sl_563 = Fn((V _arrowThis585, int _argc578, V y_584, V _a581, V _a582, V _a583, V[] _rest579) => {
return ((V)((LtN(y_584, 4D) ? 0.75 : 0.867)));
}, 1, "", true);
pt_564 = Fn((V _arrowThis595, int _argc586, V a_592, V y_593, V k_594, V _a591, V[] _rest587) => {
return Call(P_471, V.Undef, Arr(((V)((7D + ((FdLibm.Cos(ToNum(a_592)) * H596(ToNum(y_593))) * ToNum((k_594 is var _t597 && Truthy(_t597) ? _t597 : ((V)(1.01)))))))), Add(((V)(118D)), y_593), ((V)((7D + ((FdLibm.Sin(ToNum(a_592)) * H596(ToNum(y_593))) * ToNum((k_594 is var _t598 && Truthy(_t598) ? _t598 : ((V)(1.01))))))))));
}, 3, "", true);
nn_565 = Fn((V _arrowThis607, int _argc599, V a_605, V y_606, V _a603, V _a604, V[] _rest600) => {
return Call(RT_470, V.Undef, Call(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(ToNum(a_605)))), ((V)((-H608(ToNum(y_606))))), ((V)(FdLibm.Sin(ToNum(a_605)))))));
}, 2, "", true);
RB_566 = Call(dec_44, V.Undef, ((V)("#cdbb94")), NewObj(1).Put("op", ((V)(0.75))).V);
HL_567 = Call(dec_44, V.Undef, ((V)("#fff8e6")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(rep_28, V.Undef, ((V)(20D)), Fn((V _arrowThis616, int _argc609, V i_615, V _a612, V _a613, V _a614, V[] _rest610) => {
double a_617 = 0;
V Y_618 = default;
a_617 = (((ToNum(i_615) / 20D) * 2D) * PI_17);
Y_618 = Call(wv_43, V.Undef, ((V)(8D)), Fn((V _arrowThis626, int _argc619, V t_625, V _a622, V _a623, V _a624, V[] _rest620) => {
return ((V)((0.6 + (ToNum(t_625) * 12D))));
}, 1, "", true));
InvokeC(RB_566, "line", ref _ic[46], InvokeC(Y_618, "map", ref _ic[44], Fn((V _arrowThis634, int _argc627, V y_633, V _a630, V _a631, V _a632, V[] _rest628) => {
return Call(pt_564, V.Undef, ((V)(a_617)), y_633);
}, 1, "", true)), InvokeC(Y_618, "map", ref _ic[45], Fn((V _arrowThis642, int _argc635, V y_641, V _a638, V _a639, V _a640, V[] _rest636) => {
return Call(nn_565, V.Undef, ((V)(a_617)), y_641);
}, 1, "", true)), ((V)(0.3)));
InvokeC(HL_567, "line", ref _ic[49], InvokeC(Y_618, "map", ref _ic[47], Fn((V _arrowThis650, int _argc643, V y_649, V _a646, V _a647, V _a648, V[] _rest644) => {
return Call(pt_564, V.Undef, ((V)((a_617 + 0.07))), y_649);
}, 1, "", true)), InvokeC(Y_618, "map", ref _ic[48], Fn((V _arrowThis658, int _argc651, V y_657, V _a654, V _a655, V _a656, V[] _rest652) => {
return Call(nn_565, V.Undef, ((V)((a_617 + 0.07))), y_657);
}, 1, "", true)), ((V)(0.14)));
return default;
}, 1, "", true));
SC_568 = Call(dec_44, V.Undef, ((V)("#a8743a")), NewObj(1).Put("op", ((V)(0.35))).V);
Call(spot_46, V.Undef, SC_568, Call(pt_564, V.Undef, ((V)(2.4)), ((V)(10.4))), Call(nn_565, V.Undef, ((V)(2.4)), ((V)(10.4))), ((V)(2.6)), ((V)(1.4)), ((V)(0D)));
Call(spot_46, V.Undef, SC_568, Call(pt_564, V.Undef, ((V)(2.4)), ((V)(10.8))), Call(nn_565, V.Undef, ((V)(2.4)), ((V)(10.8))), ((V)(1.3)), ((V)(0.7)), ((V)(0D)));
CK_569 = Call(dec_44, V.Undef, ((V)("#6a5a40")), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(CK_569, "line", ref _ic[50], Arr(Call(pt_564, V.Undef, ((V)(1.25)), ((V)(12.6))), Call(pt_564, V.Undef, ((V)(1.32)), ((V)(11D))), Call(pt_564, V.Undef, ((V)(1.24)), ((V)(9.6))), Call(pt_564, V.Undef, ((V)(1.36)), ((V)(8.2))), Call(pt_564, V.Undef, ((V)(1.3)), ((V)(7D)))), Arr(Call(nn_565, V.Undef, ((V)(1.25)), ((V)(12D))), Call(nn_565, V.Undef, ((V)(1.3)), ((V)(11D))), Call(nn_565, V.Undef, ((V)(1.25)), ((V)(9.6))), Call(nn_565, V.Undef, ((V)(1.35)), ((V)(8.2))), Call(nn_565, V.Undef, ((V)(1.3)), ((V)(7D)))), ((V)(0.3)), ((V)(1D)));
Call(on_464, V.Undef, SH_475, Arr(RB_566, HL_567, SC_568, CK_569));
}
CD_476 = Call(at_49, V.Undef, o_463, Arr(((V)((-3D))), ((V)(0.8)), ((V)((-15D)))), ((V)("#3a3b40")));
if (Truthy(CD_476)) {
V LD_659 = default;
LD_659 = Call(dec_44, V.Undef, ((V)("#d9443a")));
InvokeC(LD_659, "poly", ref _ic[51], Call(elP_45, V.Undef, Arr(((V)((-3D))), ((V)(1.4)), ((V)((-15D)))), X3_39, Z3_41, ((V)(0.5)), ((V)(0.5)), ((V)(8D))), Y3_40);
Call(on_464, V.Undef, CD_476, Arr(Call(box_11, V.Undef, ((V)((-3D))), ((V)(0D)), ((V)((-15D))), ((V)(2.2)), ((V)(1.4)), ((V)(3.6)), ((V)("#f2efe6")), Call(PL_27, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("yaw", ((V)(0.785))).V)), LD_659));
}
return default;
}, 3, "", true)));
Set(N_16, "arc24", Call(ext_50, V.Undef, ((V)("arc22")), Fn((V _arrowThis669, int _argc660, V o_666, V on_667, V R_668, V _a665, V[] _rest661) => {
V MB_670 = default;
double BX_671 = 0;
double BZ_672 = 0;
double DX_673 = 0;
double DZ_674 = 0;
double DY_675 = 0;
V bez_676 = default;
V BS_677 = default;
V HB_678 = default;
V DM_679 = default;
V CD_680 = default;
MB_670 = ((V)("#f4f1ec"));
BX_671 = (-40D);
BZ_672 = (-8D);
DX_673 = 30D;
DZ_674 = 8D;
DY_675 = 92D;
bez_676 = Fn((V _arrowThis688, int _argc681, V t_687, V _a684, V _a685, V _a686, V[] _rest682) => {
V Q_689 = default;
double u_690 = 0;
Q_689 = Arr(Arr(((V)(BX_671)), ((V)(12D)), ((V)(BZ_672))), Arr(((V)(BX_671)), ((V)(156D)), ((V)(BZ_672))), Arr(((V)(DX_673)), ((V)(158D)), ((V)(DZ_674))), Arr(((V)(DX_673)), ((V)((DY_675 + 14D))), ((V)(DZ_674))));
u_690 = (1D - ToNum(t_687));
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[52], Fn((V _arrowThis698, int _argc691, V k_697, V _a694, V _a695, V _a696, V[] _rest692) => {
return ((V)(((((((u_690 * u_690) * u_690) * ToNum(GetK(GetIdx(Q_689, 0D), k_697))) + ((((3D * u_690) * u_690) * ToNum(t_687)) * ToNum(GetK(GetIdx(Q_689, 1D), k_697)))) + ((((3D * u_690) * ToNum(t_687)) * ToNum(t_687)) * ToNum(GetK(GetIdx(Q_689, 2D), k_697)))) + (((ToNum(t_687) * ToNum(t_687)) * ToNum(t_687)) * ToNum(GetK(GetIdx(Q_689, 3D), k_697))))));
}, 1, "", true));
return default;
}, 1, "", true);
BS_677 = Call(at_49, V.Undef, o_666, Arr(((V)((BX_671 + 8D))), ((V)(5D)), ((V)(BZ_672))), MB_670);
if (Truthy(BS_677)) {
V V1_699 = default;
V V2_700 = default;
double h_701 = 0;
V vn_702 = default;
V FZ_703 = default;
V BK_704 = default;
V FX_705 = default;
V FXm_706 = default;
V TPf_707 = default;
V SP_708 = default;
V1_699 = Call(dec_44, V.Undef, ((V)("#9d958a")), NewObj(1).Put("op", ((V)(0.7))).V);
V2_700 = Call(dec_44, V.Undef, ((V)("#c2bbb0")), NewObj(1).Put("op", ((V)(0.6))).V);
h_701 = 13D;
vn_702 = Fn((V _arrowThis725, int _argc709, V D_715, V f_716, V n_717, V u0_718, V[] _rest710) => {
V v0_719 = default;
V u1_720 = default;
V v1_721 = default;
V w_722 = default;
V amp_723 = default;
V ph_724 = default;
v0_719 = (_argc709 > 4 ? _rest710[0] : V.Undef);
u1_720 = (_argc709 > 5 ? _rest710[1] : V.Undef);
v1_721 = (_argc709 > 6 ? _rest710[2] : V.Undef);
w_722 = (_argc709 > 7 ? _rest710[3] : V.Undef);
amp_723 = (_argc709 > 8 ? _rest710[4] : V.Undef);
ph_724 = (_argc709 > 9 ? _rest710[5] : V.Undef);
return InvokeC(D_715, "line", ref _ic[53], Call(wv_43, V.Undef, ((V)(14D)), Fn((V _arrowThis733, int _argc726, V t_732, V _a729, V _a730, V _a731, V[] _rest727) => {
return Call(f_716, V.Undef, Add(Add(u0_718, ((V)(((ToNum(u1_720) - ToNum(u0_718)) * ToNum(t_732))))), ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_732) * 9D))), ph_724))) * ToNum(amp_723)) * 0.4)))), Add(Add(v0_719, ((V)(((ToNum(v1_721) - ToNum(v0_719)) * ToNum(t_732))))), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_732) * 6.3))), ph_724))) * ToNum(amp_723))))));
}, 1, "", true)), n_717, w_722, ((V)(1D)));
}, 10, "", true);
FZ_703 = FnTup((V _arrowThis742, int _argc734, V u_740, V v_741, V _a738, V _a739, V[] _rest735) => {
return new Tup(Add(((V)(BX_671)), u_740), v_741, ((V)((BZ_672 + h_701))));
}, 2, "", true);
BK_704 = FnTup((V _arrowThis751, int _argc743, V u_749, V v_750, V _a747, V _a748, V[] _rest744) => {
return new Tup(((V)((BX_671 - ToNum(u_749)))), v_750, ((V)((BZ_672 - h_701))));
}, 2, "", true);
FX_705 = FnTup((V _arrowThis760, int _argc752, V u_758, V v_759, V _a756, V _a757, V[] _rest753) => {
return new Tup(((V)((BX_671 + h_701))), v_759, ((V)((BZ_672 - ToNum(u_758)))));
}, 2, "", true);
FXm_706 = FnTup((V _arrowThis769, int _argc761, V u_767, V v_768, V _a765, V _a766, V[] _rest762) => {
return new Tup(((V)((BX_671 - h_701))), v_768, Add(((V)(BZ_672)), u_767));
}, 2, "", true);
TPf_707 = FnTup((V _arrowThis778, int _argc770, V u_776, V v_777, V _a774, V _a775, V[] _rest771) => {
return new Tup(Add(((V)(BX_671)), u_776), ((V)(11D)), Add(((V)(BZ_672)), v_777));
}, 2, "", true);
Call(vn_702, V.Undef, V1_699, FZ_703, Z3_41, ((V)((-10.4))), ((V)(9.4)), ((V)(10.4)), ((V)(2D)), ((V)(0.42)), ((V)(0.8)), ((V)(1D)));
Call(vn_702, V.Undef, V2_700, FZ_703, Z3_41, ((V)((-3D))), ((V)(7D)), ((V)(6D)), ((V)(0.8)), ((V)(0.22)), ((V)(0.6)), ((V)(2D)));
Call(vn_702, V.Undef, V2_700, FZ_703, Z3_41, ((V)(2D)), ((V)(9.6)), ((V)(10.4)), ((V)(6D)), ((V)(0.18)), ((V)(0.5)), ((V)(3D)));
Call(vn_702, V.Undef, V1_699, FX_705, X3_39, ((V)((-10.4))), ((V)(2D)), ((V)(10.4)), ((V)(9.4)), ((V)(0.4)), ((V)(0.8)), ((V)(4D)));
Call(vn_702, V.Undef, V2_700, FX_705, X3_39, ((V)((-4D))), ((V)(3.5)), ((V)(4D)), ((V)(1D)), ((V)(0.2)), ((V)(0.5)), ((V)(5D)));
Call(vn_702, V.Undef, V1_699, FXm_706, Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)((-10.4))), ((V)(6D)), ((V)(10.4)), ((V)(3D)), ((V)(0.35)), ((V)(0.7)), ((V)(6D)));
Call(vn_702, V.Undef, V1_699, BK_704, Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)((-10.4))), ((V)(3D)), ((V)(10.4)), ((V)(9D)), ((V)(0.35)), ((V)(0.7)), ((V)(7D)));
Call(vn_702, V.Undef, V1_699, TPf_707, Y3_40, ((V)((-10.4))), ((V)(6D)), ((V)(10.4)), ((V)((-9D))), ((V)(0.3)), ((V)(0.8)), ((V)(8D)));
Call(vn_702, V.Undef, V2_700, TPf_707, Y3_40, ((V)((-8D))), ((V)((-10D))), ((V)(4D)), ((V)(10D)), ((V)(0.18)), ((V)(0.6)), ((V)(9D)));
Call(vn_702, V.Undef, V2_700, TPf_707, Y3_40, ((V)(3D)), ((V)(10D)), ((V)(10D)), ((V)((-2D))), ((V)(0.16)), ((V)(0.5)), ((V)(10D)));
SP_708 = Call(dec_44, V.Undef, ((V)("#b7afa2")), NewObj(1).Put("op", ((V)(0.5))).V);
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis785, int _argc779, V _a781, V _a782, V _a783, V _a784, V[] _rest780) => {
return Call(spot_46, V.Undef, SP_708, Arr(((V)((BX_671 + ((ToNum(Call(R_668, V.Undef)) - 0.5) * 20D)))), ((V)(11D)), ((V)((BZ_672 + ((ToNum(Call(R_668, V.Undef)) - 0.5) * 20D))))), Y3_40, ((V)((0.3 + (ToNum(Call(R_668, V.Undef)) * 0.5)))), ((V)((0.2 + (ToNum(Call(R_668, V.Undef)) * 0.3)))), ((V)((ToNum(Call(R_668, V.Undef)) * 3D))), ((V)(6D)));
}, 0, "", true));
Call(on_667, V.Undef, BS_677, Arr(V2_700, V1_699, SP_708));
}
HB_678 = Call(at_49, V.Undef, o_666, Arr(((V)((BX_671 + 2.6))), ((V)(12.6)), ((V)(BZ_672))), CH_19);
if (Truthy(HB_678)) {
V KN_786 = default;
KN_786 = Call(dec_44, V.Undef, ((V)("#8e989f")), NewObj(1).Put("op", ((V)(0.65))).V);
Call(rep_28, V.Undef, ((V)(18D)), Fn((V _arrowThis794, int _argc787, V i_793, V _a790, V _a791, V _a792, V[] _rest788) => {
double a_795 = 0;
a_795 = (((ToNum(i_793) / 18D) * 2D) * PI_17);
InvokeC(KN_786, "line", ref _ic[54], Arr(Arr(((V)((BX_671 + (FdLibm.Cos(a_795) * 2.83)))), ((V)(11.5)), ((V)((BZ_672 + (FdLibm.Sin(a_795) * 2.83))))), Arr(((V)((BX_671 + (FdLibm.Cos(a_795) * 2.83)))), ((V)(14D)), ((V)((BZ_672 + (FdLibm.Sin(a_795) * 2.83)))))), Call(cN_42, V.Undef, ((V)(a_795))), ((V)(0.22)));
return default;
}, 1, "", true));
Call(on_667, V.Undef, HB_678, Arr(KN_786));
}
InvokeC(Arr(((V)(0.24)), ((V)(0.52)), ((V)(0.8))), "forEach", ref _ic[55], Fn((V _arrowThis803, int _argc796, V t_802, V _a799, V _a800, V _a801, V[] _rest797) => {
V p_804 = default;
V d_805 = default;
V S_806 = default;
p_804 = Call(bez_676, V.Undef, t_802);
d_805 = Call(nz_38, V.Undef, Call(sub_35, V.Undef, Call(bez_676, V.Undef, Add(t_802, ((V)(0.01)))), p_804));
S_806 = Call(at_49, V.Undef, o_666, p_804, CH_19, ((V)(0.4)));
if (Truthy(S_806)) {
Call(on_667, V.Undef, S_806, Arr(Call(rod_22, V.Undef, Call(add_34, V.Undef, p_804, Call(mul_36, V.Undef, d_805, ((V)((-1.1))))), Call(add_34, V.Undef, p_804, Call(mul_36, V.Undef, d_805, ((V)(1.1)))), ((V)(1.75)), ((V)("#b4bec5")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(rod_22, V.Undef, Call(add_34, V.Undef, p_804, Call(mul_36, V.Undef, d_805, ((V)((-1.5))))), Call(add_34, V.Undef, p_804, Call(mul_36, V.Undef, d_805, ((V)((-1.1))))), ((V)(1.5)), ((V)("#8e989f")), Call(M__24, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).V))));
}
return default;
}, 1, "", true));
DM_679 = Call(at_49, V.Undef, o_666, Arr(((V)((DX_673 + 11D))), ((V)((DY_675 + 2D))), ((V)(DZ_674))), CH_19);
if (Truthy(DM_679)) {
V pf_807 = default;
V rr_808 = default;
V sl_809 = default;
V pt_810 = default;
V nn_811 = default;
V H1_812 = default;
V S1_813 = default;
V RF_814 = default;
V RK_815 = default;
pf_807 = Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0.96))), Arr(((V)(8D)), ((V)(0.8))), Arr(((V)(11D)), ((V)(0.55))), Arr(((V)(13D)), ((V)(0.25))), Arr(((V)(14D)), ((V)(0.08))));
rr_808 = Fn((V _arrowThis823, int _argc816, V y_822, V _a819, V _a820, V _a821, V[] _rest817) => {
{
double i_824 = 0;
i_824 = 0D;
while (true) {
if (!((i_824 < 5D))) break;
if (Le(y_822, GetIdx(GetIdx(pf_807, (i_824 + 1D)), 0D))) {
V y0_826 = default;
V a_827 = default;
V y1_828 = default;
V b_829 = default;
{ V _t830 = GetIdx(pf_807, i_824);
{ V _t831 = ListOf(_t830);
{ V _t832 = GetIdx(_t831, 0D);
y0_826 = _t832; }
{ V _t833 = GetIdx(_t831, 1D);
a_827 = _t833; }
} }
{ V _t834 = GetIdx(pf_807, (i_824 + 1D));
{ V _t835 = ListOf(_t834);
{ V _t836 = GetIdx(_t835, 0D);
y1_828 = _t836; }
{ V _t837 = GetIdx(_t835, 1D);
b_829 = _t837; }
} }
return ((V)((14D * ToNum(Add(a_827, ((V)((((ToNum(b_829) - ToNum(a_827)) * (ToNum(y_822) - ToNum(y0_826))) / (ToNum(y1_828) - ToNum(y0_826))))))))));
}
i_824++;
}
}
return ((V)(1D));
return default;
}, 1, "", true);
sl_809 = Fn((V _arrowThis845, int _argc838, V y_844, V _a841, V _a842, V _a843, V[] _rest839) => {
return ((V)(((ToNum(Call(rr_808, V.Undef, ((V)(Min(14D, ToNum(Add(y_844, ((V)(0.2))))))))) - ToNum(Call(rr_808, V.Undef, ((V)(Max(0D, (ToNum(y_844) - 0.2))))))) / 0.4)));
}, 1, "", true);
pt_810 = FnTup((V _arrowThis854, int _argc846, V a_852, V y_853, V _a850, V _a851, V[] _rest847) => {
return new Tup(((V)((DX_673 + ((FdLibm.Cos(ToNum(a_852)) * ToNum(Call(rr_808, V.Undef, y_853))) * 1.004)))), Add(((V)(DY_675)), y_853), ((V)((DZ_674 + ((FdLibm.Sin(ToNum(a_852)) * ToNum(Call(rr_808, V.Undef, y_853))) * 1.004)))));
}, 2, "", true);
nn_811 = FnTup((V _arrowThis863, int _argc855, V a_861, V y_862, V _a859, V _a860, V[] _rest856) => {
return CallT(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(ToNum(a_861)))), ((V)((-ToNum(Call(sl_809, V.Undef, y_862))))), ((V)(FdLibm.Sin(ToNum(a_861))))));
}, 2, "", true);
H1_812 = Call(dec_44, V.Undef, ((V)("#30353a")), NewObj(1).Put("op", ((V)(0.85))).V);
Call(rep_28, V.Undef, ((V)(18D)), Fn((V _arrowThis871, int _argc864, V i_870, V _a867, V _a868, V _a869, V[] _rest865) => {
double a_872 = 0;
V n_873 = default;
V u_874 = default;
V v_875 = default;
a_872 = (((ToNum(i_870) / 18D) * 2D) * PI_17);
n_873 = Call(nn_811, V.Undef, ((V)(a_872)), ((V)(9.6)));
u_874 = Arr(((V)((-FdLibm.Sin(a_872)))), ((V)(0D)), ((V)(FdLibm.Cos(a_872))));
v_875 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, n_873, u_874));
InvokeC(H1_812, "poly", ref _ic[56], Call(elP_45, V.Undef, Call(pt_810, V.Undef, ((V)(a_872)), ((V)(9.6))), u_874, v_875, ((V)(0.5)), ((V)(0.5)), ((V)(8D))), n_873);
return default;
}, 1, "", true));
S1_813 = Call(dec_44, V.Undef, ((V)("#7d878e")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(S1_813, "line", ref _ic[57], Call(wv_43, V.Undef, ((V)(36D)), FnTup((V _arrowThis883, int _argc876, V t_882, V _a879, V _a880, V _a881, V[] _rest877) => {
return CallT(pt_810, V.Undef, ((V)(((ToNum(t_882) * 2D) * PI_17))), ((V)(3.2)));
}, 1, "", true)), Call(wv_43, V.Undef, ((V)(36D)), FnTup((V _arrowThis891, int _argc884, V t_890, V _a887, V _a888, V _a889, V[] _rest885) => {
return CallT(nn_811, V.Undef, ((V)(((ToNum(t_890) * 2D) * PI_17))), ((V)(3.2)));
}, 1, "", true)), ((V)(0.3)));
RF_814 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.7))).V);
RK_815 = Call(dec_44, V.Undef, ((V)("#5d666d")), NewObj(1).Put("op", ((V)(0.32))).V);
InvokeC(Arr(Arr(((V)(2.5)), ((V)(1.6)), RF_814), Arr(((V)(1D)), ((V)(2.4)), RK_815)), "forEach", ref _ic[61], Fn((V _arrowThis905, int _argc892, V _a894, V _a895, V _a896, V _a897, V[] _rest893) => {
V Y_906 = default;
V a_900 = default;
V w_902 = default;
V D_904 = default;
{ V _t898 = ListOf(_a894);
{ V _t899 = GetIdx(_t898, 0D);
a_900 = _t899; }
{ V _t901 = GetIdx(_t898, 1D);
w_902 = _t901; }
{ V _t903 = GetIdx(_t898, 2D);
D_904 = _t903; }
}
Y_906 = Call(wv_43, V.Undef, ((V)(10D)), Fn((V _arrowThis914, int _argc907, V t_913, V _a910, V _a911, V _a912, V[] _rest908) => {
return ((V)((0.8 + (ToNum(t_913) * 10.6))));
}, 1, "", true));
InvokeC(D_904, "line", ref _ic[60], InvokeC(Y_906, "map", ref _ic[58], FnTup((V _arrowThis922, int _argc915, V y_921, V _a918, V _a919, V _a920, V[] _rest916) => {
return CallT(pt_810, V.Undef, a_900, y_921);
}, 1, "", true)), InvokeC(Y_906, "map", ref _ic[59], FnTup((V _arrowThis930, int _argc923, V y_929, V _a926, V _a927, V _a928, V[] _rest924) => {
return CallT(nn_811, V.Undef, a_900, y_929);
}, 1, "", true)), w_902, ((V)(1D)));
return default;
}, 1, "", true));
Call(on_667, V.Undef, DM_679, Arr(S1_813, RK_815, RF_814, H1_812));
}
CD_680 = Call(at_49, V.Undef, o_666, Arr(((V)((BX_671 - 7D))), ((V)(0.6)), ((V)((BZ_672 - 21D)))), ((V)("#3a3b40")));
if (Truthy(CD_680)) {
V LD_931 = default;
V RG2_932 = default;
LD_931 = Call(dec_44, V.Undef, ((V)("#ff6a4a")), NewObj(1).Put("emit", ((V)(1D))).V);
InvokeC(LD_931, "poly", ref _ic[62], Call(elP_45, V.Undef, Arr(((V)((BX_671 - 8.4))), ((V)(1.62)), ((V)((BZ_672 - 25.6)))), X3_39, Z3_41, ((V)(0.5)), ((V)(0.5)), ((V)(8D))), Y3_40);
RG2_932 = Call(dec_44, V.Undef, ((V)("#5a5c62")), NewObj(1).Put("op", ((V)(0.8))).V);
Call(ringY_51, V.Undef, RG2_932, ((V)((BX_671 - 8.4))), ((V)((BZ_672 - 25.6))), ((V)(1.8)), ((V)(1.62)), ((V)(0.25)), ((V)(20D)));
Call(on_667, V.Undef, CD_680, Arr(Call(cyl_12, V.Undef, ((V)((BX_671 - 8.4))), ((V)(0D)), ((V)((BZ_672 - 25.6))), ((V)(2.6)), ((V)(1.6)), ((V)("#2a2b30")), Call(PL_27, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), RG2_932, LD_931));
}
return default;
}, 3, "", true)));
ST62_53 = Arr(Arr(((V)(11D)), ((V)(15D)), ((V)(0.6))), Arr(((V)(13.5)), ((V)(19D)), ((V)((-1D)))), Arr(((V)(9D)), ((V)(13D)), ((V)(1.2))), Arr(((V)(12D)), ((V)(21D)), ((V)(0D))), Arr(((V)(8D)), ((V)(12D)), ((V)((-0.6)))), Arr(((V)(10.5)), ((V)(17D)), ((V)(0.5))));
Set(N_16, "alab24", Call(ext_50, V.Undef, ((V)("alab22")), Fn((V _arrowThis942, int _argc933, V o_939, V on_940, V R_941, V _a938, V[] _rest934) => {
V BRZ_943 = default;
V AL_944 = default;
V y_945 = default;
V L_946 = default;
V pf_947 = default;
V BS_948 = default;
BRZ_943 = ((V)("#7a5534"));
AL_944 = Arr(((V)("#fbe8c8")), ((V)("#f7dcb6")), ((V)("#fdeed6")));
y_945 = ((V)(4.6));
L_946 = InvokeC(ST62_53, "map", ref _ic[63], Fn((V _arrowThis962, int _argc949, V _a951, V _a952, V _a953, V _a954, V[] _rest950) => {
V s_963 = default;
V r_957 = default;
V h_959 = default;
V dx_961 = default;
{ V _t955 = ListOf(_a951);
{ V _t956 = GetIdx(_t955, 0D);
r_957 = _t956; }
{ V _t958 = GetIdx(_t955, 1D);
h_959 = _t958; }
{ V _t960 = GetIdx(_t955, 2D);
dx_961 = _t960; }
}
s_963 = NewObj(4).Put("r", r_957).Put("h", h_959).Put("dx", dx_961).Put("y", y_945).V;
y_945 = Add(y_945, Add(h_959, ((V)(2.4))));
return s_963;
return default;
}, 1, "", true));
pf_947 = Fn((V _arrowThis971, int _argc964, V t_970, V _a967, V _a968, V _a969, V[] _rest965) => {
V Kk_972 = default;
Kk_972 = Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(0.18)), ((V)(0.9))), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)(0.82)), ((V)(0.9))), Arr(((V)(1D)), ((V)(0.5))));
{
double i_973 = 0;
i_973 = 0D;
while (true) {
if (!((i_973 < 4D))) break;
if (Le(t_970, GetIdx(GetIdx(Kk_972, (i_973 + 1D)), 0D))) {
return Add(GetIdx(GetIdx(Kk_972, i_973), 1D), ((V)((((ToNum(GetIdx(GetIdx(Kk_972, (i_973 + 1D)), 1D)) - ToNum(GetIdx(GetIdx(Kk_972, i_973), 1D))) * (ToNum(t_970) - ToNum(GetIdx(GetIdx(Kk_972, i_973), 0D)))) / (ToNum(GetIdx(GetIdx(Kk_972, (i_973 + 1D)), 0D)) - ToNum(GetIdx(GetIdx(Kk_972, i_973), 0D)))))));
}
i_973++;
}
}
return ((V)(0.5));
return default;
}, 1, "", true);
InvokeC(L_946, "forEach", ref _ic[87], Fn((V _arrowThis983, int _argc975, V s_981, V i_982, V _a979, V _a980, V[] _rest976) => {
V S_984 = default;
V pt_985 = default;
V nn_986 = default;
V V1_987 = default;
V V2_988 = default;
V V3_989 = default;
V SP_990 = default;
S_984 = Call(at_49, V.Undef, o_939, Arr(Add(GetC(s_981, "dx", ref _ic[64]), ((V)((ToNum(GetC(s_981, "r", ref _ic[65])) * 0.6)))), Add(GetC(s_981, "y", ref _ic[66]), ((V)((ToNum(GetC(s_981, "h", ref _ic[67])) / 2D)))), ((V)(0D))), GetIdx(AL_944, (ToNum(i_982) % 3D)));
if (!(Truthy(S_984))) {
return default;
}
pt_985 = FnTup((V _arrowThis999, int _argc991, V a_997, V t_998, V _a995, V _a996, V[] _rest992) => {
double f_1000 = 0;
f_1000 = (ToNum(Call(pf_947, V.Undef, t_998)) * 1.01);
return new Tup(Add(GetC(s_981, "dx", ref _ic[68]), ((V)(((FdLibm.Cos(ToNum(a_997)) * ToNum(GetC(s_981, "r", ref _ic[69]))) * f_1000)))), Add(GetC(s_981, "y", ref _ic[70]), ((V)((ToNum(GetC(s_981, "h", ref _ic[71])) * ToNum(t_998))))), ((V)((((FdLibm.Sin(ToNum(a_997)) * ToNum(GetC(s_981, "r", ref _ic[72]))) * 0.86) * f_1000))));
return default;
}, 2, "", true);
nn_986 = FnTup((V _arrowThis1008, int _argc1001, V a_1007, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
return CallT(nz_38, V.Undef, Arr(((V)((FdLibm.Cos(ToNum(a_1007)) / ToNum(GetC(s_981, "r", ref _ic[73]))))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(a_1007)) / (ToNum(GetC(s_981, "r", ref _ic[74])) * 0.86))))));
}, 1, "", true);
V1_987 = Call(dec_44, V.Undef, ((V)("#d79a66")), NewObj(2).Put("op", ((V)(0.5))).Put("emit", ((V)(1D))).V);
V2_988 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(2).Put("op", ((V)(0.75))).Put("emit", ((V)(1D))).V);
V3_989 = Call(dec_44, V.Undef, ((V)("#e9c89c")), NewObj(2).Put("op", ((V)(0.4))).Put("emit", ((V)(1D))).V);
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis1015, int _argc1009, V _a1011, V _a1012, V _a1013, V _a1014, V[] _rest1010) => {
double a_1016 = 0;
double t_1017 = 0;
a_1016 = ((ToNum(Call(R_941, V.Undef)) * 2D) * PI_17);
t_1017 = (0.18 + (ToNum(Call(R_941, V.Undef)) * 0.64));
Call(spot_46, V.Undef, V3_989, Call(pt_985, V.Undef, ((V)(a_1016)), ((V)(t_1017))), Call(nn_986, V.Undef, ((V)(a_1016))), ((V)((0.8 + (ToNum(Call(R_941, V.Undef)) * 1.6)))), ((V)((0.4 + (ToNum(Call(R_941, V.Undef)) * 0.8)))), ((V)(((ToNum(Call(R_941, V.Undef)) - 0.5) * 0.8))));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis1025, int _argc1018, V k_1024, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
double a0_1026 = 0;
double da_1027 = 0;
double t0_1028 = 0;
double amp_1029 = 0;
double ph_1030 = 0;
V D_1031 = default;
V T_1032 = default;
a0_1026 = ((ToNum(Call(R_941, V.Undef)) * 2D) * PI_17);
da_1027 = (1.2 + (ToNum(Call(R_941, V.Undef)) * 1.8));
t0_1028 = (0.22 + (ToNum(Call(R_941, V.Undef)) * 0.56));
amp_1029 = (0.06 + (ToNum(Call(R_941, V.Undef)) * 0.12));
ph_1030 = (ToNum(Call(R_941, V.Undef)) * 6D);
D_1031 = (NumTruthy((ToNum(k_1024) % 2D)) ? V2_988 : V1_987);
T_1032 = Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis1040, int _argc1033, V u_1039, V _a1036, V _a1037, V _a1038, V[] _rest1034) => {
return new Tup(((V)((a0_1026 + (da_1027 * ToNum(u_1039))))), ((V)(Min(0.88, Max(0.12, ((t0_1028 + (amp_1029 * FdLibm.Sin(((ToNum(u_1039) * 7D) + ph_1030)))) + (0.05 * FdLibm.Sin(((ToNum(u_1039) * 19D) + ph_1030)))))))));
}, 1, "", true));
InvokeC(D_1031, "line", ref _ic[77], InvokeC(T_1032, "map", ref _ic[75], FnTup((V _arrowThis1052, int _argc1041, V _a1043, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
V a_1049 = default;
V t_1051 = default;
{ V _t1047 = ListOf(_a1043);
{ V _t1048 = GetIdx(_t1047, 0D);
a_1049 = _t1048; }
{ V _t1050 = GetIdx(_t1047, 1D);
t_1051 = _t1050; }
}
return CallT(pt_985, V.Undef, a_1049, t_1051);
}, 1, "", true)), InvokeC(T_1032, "map", ref _ic[76], FnTup((V _arrowThis1062, int _argc1053, V _a1055, V _a1056, V _a1057, V _a1058, V[] _rest1054) => {
V a_1061 = default;
{ V _t1059 = ListOf(_a1055);
{ V _t1060 = GetIdx(_t1059, 0D);
a_1061 = _t1060; }
}
return CallT(nn_986, V.Undef, a_1061);
}, 1, "", true)), ((V)((NumTruthy((ToNum(k_1024) % 2D)) ? 0.22 : 0.42))), ((V)(1D)));
return default;
}, 1, "", true));
Call(on_940, V.Undef, S_984, Arr(V3_989, V1_987, V2_988));
SP_990 = Call(at_49, V.Undef, o_939, Arr(((V)(((ToNum(GetC(s_981, "dx", ref _ic[78])) * 0.5) + 3.1))), Add(Add(GetC(s_981, "y", ref _ic[79]), GetC(s_981, "h", ref _ic[80])), ((V)(1.2))), ((V)(0D))), BRZ_943);
if (Truthy(SP_990)) {
V G_1063 = default;
V HL_1064 = default;
G_1063 = Call(dec_44, V.Undef, ((V)("#3e2a1a")), NewObj(1).Put("op", ((V)(0.75))).V);
HL_1064 = Call(dec_44, V.Undef, ((V)("#c9925a")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(ringC_52, V.Undef, G_1063, ((V)((ToNum(GetC(s_981, "dx", ref _ic[81])) * 0.5))), ((V)(0D)), ((V)(3.43)), Add(Add(GetC(s_981, "y", ref _ic[82]), GetC(s_981, "h", ref _ic[83])), ((V)(1.2))), ((V)(0.32)), ((V)(24D)));
Call(ringC_52, V.Undef, HL_1064, ((V)((ToNum(GetC(s_981, "dx", ref _ic[84])) * 0.5))), ((V)(0D)), ((V)(3.43)), Add(Add(GetC(s_981, "y", ref _ic[85]), GetC(s_981, "h", ref _ic[86])), ((V)(0.5))), ((V)(0.2)), ((V)(24D)));
Call(on_940, V.Undef, SP_990, Arr(G_1063, HL_1064));
}
return default;
}, 2, "", true));
BS_948 = Call(at_49, V.Undef, o_939, Arr(((V)(11D)), ((V)(2D)), ((V)(0D))), BRZ_943);
if (Truthy(BS_948)) {
V PA_1065 = default;
V EN_1066 = default;
V HL_1067 = default;
PA_1065 = Call(dec_44, V.Undef, ((V)("#6f9a80")), NewObj(1).Put("op", ((V)(0.5))).V);
EN_1066 = Call(dec_44, V.Undef, ((V)("#3e2a1a")), NewObj(1).Put("op", ((V)(0.7))).V);
HL_1067 = Call(dec_44, V.Undef, ((V)("#c9925a")), NewObj(1).Put("op", ((V)(0.55))).V);
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis1074, int _argc1068, V _a1070, V _a1071, V _a1072, V _a1073, V[] _rest1069) => {
double a_1075 = 0;
double r_1076 = 0;
a_1075 = ((ToNum(Call(R_941, V.Undef)) * 2D) * PI_17);
r_1076 = (4D + (ToNum(Call(R_941, V.Undef)) * 7.6));
Call(spot_46, V.Undef, PA_1065, Arr(((V)((FdLibm.Cos(a_1075) * r_1076))), ((V)(4.6)), ((V)((FdLibm.Sin(a_1075) * r_1076)))), Y3_40, ((V)((0.4 + (ToNum(Call(R_941, V.Undef)) * 0.9)))), ((V)((0.3 + (ToNum(Call(R_941, V.Undef)) * 0.5)))), ((V)((ToNum(Call(R_941, V.Undef)) * 3D))));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(10D)), Fn((V _arrowThis1083, int _argc1077, V _a1079, V _a1080, V _a1081, V _a1082, V[] _rest1078) => {
double a_1084 = 0;
a_1084 = ((ToNum(Call(R_941, V.Undef)) * 2D) * PI_17);
Call(spot_46, V.Undef, PA_1065, Arr(((V)((FdLibm.Cos(a_1084) * 13.4))), ((V)((0.8 + (ToNum(Call(R_941, V.Undef)) * 3D)))), ((V)((FdLibm.Sin(a_1084) * 13.4)))), Call(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(a_1084))), ((V)(0.3)), ((V)(FdLibm.Sin(a_1084))))), ((V)((0.5 + (ToNum(Call(R_941, V.Undef)) * 0.8)))), ((V)((0.3 + (ToNum(Call(R_941, V.Undef)) * 0.4)))), ((V)(0D)));
return default;
}, 0, "", true));
Call(ringY_51, V.Undef, EN_1066, ((V)(0D)), ((V)(0D)), ((V)(11.6)), ((V)(4.6)), ((V)(0.3)), ((V)(48D)));
Call(ringY_51, V.Undef, EN_1066, ((V)(0D)), ((V)(0D)), ((V)(10.4)), ((V)(4.6)), ((V)(0.2)), ((V)(48D)));
Call(ringY_51, V.Undef, HL_1067, ((V)(0D)), ((V)(0D)), ((V)(12.2)), ((V)(4.6)), ((V)(0.22)), ((V)(48D)));
Call(on_940, V.Undef, BS_948, Arr(PA_1065, EN_1066, HL_1067));
}
return default;
}, 3, "", true)));
Set(N_16, "bio24", Call(ext_50, V.Undef, ((V)("bio22")), Fn((V _arrowThis1094, int _argc1085, V o_1091, V on_1092, V R_1093, V _a1090, V[] _rest1086) => {
V POT_1095 = default;
V PT_1096 = default;
V RB_1097 = default;
V RS_1098 = default;
V GL_1099 = default;
V PO_1100 = default;
V RIB_1101 = default;
V DR_1102 = default;
V DH_1103 = default;
V CP_1104 = default;
POT_1095 = ((V)("#2b3436"));
PT_1096 = Call(at_49, V.Undef, o_1091, Arr(((V)(14D)), ((V)(8D)), ((V)(0D))), POT_1095);
if (!(Truthy(PT_1096))) {
return default;
}
RB_1097 = Call(dec_44, V.Undef, ((V)("#4a5a5f")), NewObj(1).Put("op", ((V)(0.9))).V);
RS_1098 = Call(dec_44, V.Undef, ((V)("#161c1e")), NewObj(1).Put("op", ((V)(0.8))).V);
GL_1099 = Call(dec_44, V.Undef, ((V)("#5cf2b0")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.9))).V);
PO_1100 = Call(dec_44, V.Undef, ((V)("#1a2022")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(ringC_52, V.Undef, RB_1097, ((V)(0D)), ((V)(0D)), ((V)(15.03)), ((V)(3D)), ((V)(0.6)), ((V)(40D)));
Call(ringC_52, V.Undef, RS_1098, ((V)(0D)), ((V)(0D)), ((V)(15.03)), ((V)(3.7)), ((V)(0.28)), ((V)(40D)));
Call(ringC_52, V.Undef, RB_1097, ((V)(0D)), ((V)(0D)), ((V)(15.03)), ((V)(13.2)), ((V)(0.6)), ((V)(40D)));
Call(ringC_52, V.Undef, RS_1098, ((V)(0D)), ((V)(0D)), ((V)(15.03)), ((V)(12.5)), ((V)(0.28)), ((V)(40D)));
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis1112, int _argc1105, V i_1111, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
double a_1113 = 0;
V c_1114 = default;
V u_1115 = default;
a_1113 = ((((ToNum(i_1111) / 12D) * 2D) * PI_17) + 0.13);
c_1114 = Arr(((V)((FdLibm.Cos(a_1113) * 15.03))), ((V)(8D)), ((V)((FdLibm.Sin(a_1113) * 15.03))));
u_1115 = Arr(((V)((-FdLibm.Sin(a_1113)))), ((V)(0D)), ((V)(FdLibm.Cos(a_1113))));
InvokeC(GL_1099, "line", ref _ic[88], (NumTruthy((ToNum(i_1111) % 2D)) ? Arr(Call(add_34, V.Undef, c_1114, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_1115, ((V)((-1D)))), Arr(((V)(0D)), ((V)((-1.8))), ((V)(0D))))), Call(add_34, V.Undef, c_1114, Arr(((V)(0D)), ((V)(1.8)), ((V)(0D)))), Call(add_34, V.Undef, c_1114, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_1115, ((V)(1D))), Arr(((V)(0D)), ((V)((-1.8))), ((V)(0D)))))) : Arr(Call(add_34, V.Undef, c_1114, Arr(((V)(0D)), ((V)((-1.8))), ((V)(0D)))), Call(add_34, V.Undef, c_1114, Arr(((V)(0D)), ((V)(1.8)), ((V)(0D)))))), Call(cN_42, V.Undef, ((V)(a_1113))), ((V)(0.34)));
if (!(NumTruthy((ToNum(i_1111) % 2D)))) {
InvokeC(GL_1099, "line", ref _ic[89], Arr(Call(add_34, V.Undef, c_1114, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_1115, ((V)((-0.9)))), Arr(((V)(0D)), ((V)(0.3)), ((V)(0D))))), Call(add_34, V.Undef, c_1114, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_1115, ((V)(0.9))), Arr(((V)(0D)), ((V)(0.3)), ((V)(0D)))))), Call(cN_42, V.Undef, ((V)(a_1113))), ((V)(0.3)));
}
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(40D)), Fn((V _arrowThis1122, int _argc1116, V _a1118, V _a1119, V _a1120, V _a1121, V[] _rest1117) => {
double a_1123 = 0;
double y_1124 = 0;
a_1123 = ((ToNum(Call(R_1093, V.Undef)) * 2D) * PI_17);
y_1124 = (1D + (ToNum(Call(R_1093, V.Undef)) * 14D));
Call(spot_46, V.Undef, PO_1100, Arr(((V)((FdLibm.Cos(a_1123) * 15.03))), ((V)(y_1124)), ((V)((FdLibm.Sin(a_1123) * 15.03)))), Call(cN_42, V.Undef, ((V)(a_1123))), ((V)((0.2 + (ToNum(Call(R_1093, V.Undef)) * 0.35)))), ((V)((0.15 + (ToNum(Call(R_1093, V.Undef)) * 0.2)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
Call(on_1092, V.Undef, PT_1096, Arr(RB_1097, RS_1098, GL_1099, PO_1100));
Call(rep_28, V.Undef, ((V)(16D)), Fn((V _arrowThis1132, int _argc1125, V i_1131, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
double a_1133 = 0;
double r_1134 = 0;
a_1133 = ((((ToNum(i_1131) / 16D) * 2D) * PI_17) + (ToNum(Call(R_1093, V.Undef)) * 0.2));
r_1134 = (12.4 + (ToNum(Call(R_1093, V.Undef)) * 0.8));
Call(on_1092, V.Undef, PT_1096, Arr(Call(ball_13, V.Undef, ((V)((FdLibm.Cos(a_1133) * r_1134))), ((V)(17.2)), ((V)((FdLibm.Sin(a_1133) * r_1134))), ((V)((1.4 + (ToNum(Call(R_1093, V.Undef)) * 0.7)))), GetIdx(Arr(((V)("#4f8a3e")), ((V)("#6fae5a")), ((V)("#3e7a3a"))), (ToNum(i_1131) % 3D)), NewObj(5).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).V)), Call(cN_42, V.Undef, ((V)(a_1133))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(0.6)), ((V)(2.3)), ((V)(4.4))), "forEach", ref _ic[90], Fn((V _arrowThis1143, int _argc1135, V a_1141, V i_1142, V _a1139, V _a1140, V[] _rest1136) => {
double x_1144 = 0;
double z_1145 = 0;
x_1144 = (FdLibm.Cos(ToNum(a_1141)) * 12.6);
z_1145 = (FdLibm.Sin(ToNum(a_1141)) * 12.6);
Call(on_1092, V.Undef, PT_1096, Arr(Call(cyl_12, V.Undef, ((V)(x_1144)), ((V)(17.8)), ((V)(z_1145)), ((V)(0.35)), ((V)((2.4 + (ToNum(i_1142) * 0.4)))), ((V)("#e8fff2")), NewObj(2).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V), Call(ball_13, V.Undef, ((V)(x_1144)), ((V)((19.9 + (ToNum(i_1142) * 0.4)))), ((V)(z_1145)), ((V)((1D + (ToNum(i_1142) * 0.15)))), GetK(Arr(((V)("#7fd8ff")), ((V)("#b48cff")), ((V)("#9affdc"))), i_1142), NewObj(5).Put("sy", ((V)(0.55))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("emit", ((V)(1D))).Put("noOut", ((V)(1D))).V)), Call(cN_42, V.Undef, a_1141));
return default;
}, 2, "", true));
RIB_1101 = Call(dec_44, V.Undef, BR_18, NewObj(1).Put("op", ((V)(0.9))).V);
DR_1102 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.55))).V);
DH_1103 = Call(dec_44, V.Undef, ((V)("#9fe8ff")), NewObj(1).Put("op", ((V)(0.35))).V);
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis1153, int _argc1146, V i_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
double a_1154 = 0;
a_1154 = ((PI_17 / 4D) + ((ToNum(i_1152) * PI_17) / 2D));
InvokeC(RIB_1101, "line", ref _ic[91], Arr(Arr(((V)((FdLibm.Cos(a_1154) * 10.75))), ((V)(17.4)), ((V)((FdLibm.Sin(a_1154) * 10.75)))), Arr(((V)((FdLibm.Cos(a_1154) * 10.75))), ((V)(113D)), ((V)((FdLibm.Sin(a_1154) * 10.75))))), Call(cN_42, V.Undef, ((V)(a_1154))), ((V)(0.8)));
return default;
}, 1, "", true));
Call(ringC_52, V.Undef, RIB_1101, ((V)(0D)), ((V)(0D)), ((V)(10.75)), ((V)(65D)), ((V)(0.9)), ((V)(40D)));
Call(ringC_52, V.Undef, RIB_1101, ((V)(0D)), ((V)(0D)), ((V)(10.75)), ((V)(18D)), ((V)(0.9)), ((V)(40D)));
Call(rep_28, V.Undef, ((V)(36D)), Fn((V _arrowThis1161, int _argc1155, V _a1157, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
double a_1162 = 0;
double y_1163 = 0;
a_1162 = ((ToNum(Call(R_1093, V.Undef)) * 2D) * PI_17);
y_1163 = (22D + (ToNum(Call(R_1093, V.Undef)) * 88D));
Call(spot_46, V.Undef, DR_1102, Arr(((V)((FdLibm.Cos(a_1162) * 10.66))), ((V)(y_1163)), ((V)((FdLibm.Sin(a_1162) * 10.66)))), Call(cN_42, V.Undef, ((V)(a_1162))), ((V)((0.18 + (ToNum(Call(R_1093, V.Undef)) * 0.25)))), ((V)((0.25 + (ToNum(Call(R_1093, V.Undef)) * 0.35)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis1171, int _argc1164, V i_1170, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
double a_1172 = 0;
a_1172 = (2.2 + (ToNum(i_1170) * 0.12));
InvokeC(DH_1103, "line", ref _ic[92], Arr(Arr(((V)((FdLibm.Cos(a_1172) * 10.66))), ((V)(24D)), ((V)((FdLibm.Sin(a_1172) * 10.66)))), Arr(((V)((FdLibm.Cos(a_1172) * 10.66))), ((V)(106D)), ((V)((FdLibm.Sin(a_1172) * 10.66))))), Call(cN_42, V.Undef, ((V)(a_1172))), ((V)((SEqN(i_1170, 1D) ? 1.4 : 0.4))));
return default;
}, 1, "", true));
Call(on_1092, V.Undef, PT_1096, Arr(DH_1103, RIB_1101, DR_1102));
CP_1104 = Call(at_49, V.Undef, o_1091, Arr(((V)(11.3)), ((V)(114.6)), ((V)(0D))), BR_18, ((V)(0.6)), ((V)(1D)));
if (Truthy(CP_1104)) {
V VT_1173 = default;
VT_1173 = Call(dec_44, V.Undef, ((V)("#3a2a14")), NewObj(1).Put("op", ((V)(0.8))).V);
Call(rep_28, V.Undef, ((V)(24D)), Fn((V _arrowThis1181, int _argc1174, V i_1180, V _a1177, V _a1178, V _a1179, V[] _rest1175) => {
double a_1182 = 0;
a_1182 = (((ToNum(i_1180) / 24D) * 2D) * PI_17);
InvokeC(VT_1173, "line", ref _ic[93], Arr(Arr(((V)((FdLibm.Cos(a_1182) * 11.63))), ((V)(113.9)), ((V)((FdLibm.Sin(a_1182) * 11.63)))), Arr(((V)((FdLibm.Cos(a_1182) * 11.63))), ((V)(115.6)), ((V)((FdLibm.Sin(a_1182) * 11.63))))), Call(cN_42, V.Undef, ((V)(a_1182))), ((V)(0.4)));
return default;
}, 1, "", true));
Call(on_1092, V.Undef, CP_1104, Arr(VT_1173));
}
return default;
}, 3, "", true)));
Set(N_16, "iron24", Call(ext_50, V.Undef, ((V)("iron22")), Fn((V _arrowThis1192, int _argc1183, V o_1189, V on_1190, V R_1191, V _a1188, V[] _rest1184) => {
V IR_1193 = default;
V GL_1194 = default;
double W_1195 = 0;
double Dp_1196 = 0;
double H_1197 = 0;
V edge_1198 = default;
V streak_1199 = default;
V TP_1200 = default;
V SH_1201 = default;
V BK_1202 = default;
V TR_1203 = default;
V FR_1204 = default;
V PH_1205 = default;
V PG_1206 = default;
V PF_1207 = default;
V MT_1208 = default;
IR_1193 = ((V)("#25262a"));
GL_1194 = ((V)("#cfe6ee"));
W_1195 = 118D;
Dp_1196 = 28D;
H_1197 = 56D;
edge_1198 = Fn((V _arrowThis1219, int _argc1209, V y0_1215, V h_1216, V w2_1217, V d2_1218, V[] _rest1210) => {
V E_1220 = default;
E_1220 = Call(dec_44, V.Undef, ((V)("#78c4a8")), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(InvokeC(InvokeC(InvokeC(E_1220, "poly", ref _ic[94], Arr(Arr(((V)((-ToNum(w2_1217)))), y0_1215, d2_1218), Arr(w2_1217, y0_1215, d2_1218), Arr(w2_1217, Add(y0_1215, h_1216), d2_1218), Arr(((V)((-ToNum(w2_1217)))), Add(y0_1215, h_1216), d2_1218)), Z3_41), "poly", ref _ic[95], Arr(Arr(w2_1217, y0_1215, ((V)((-ToNum(d2_1218))))), Arr(((V)((-ToNum(w2_1217)))), y0_1215, ((V)((-ToNum(d2_1218))))), Arr(((V)((-ToNum(w2_1217)))), Add(y0_1215, h_1216), ((V)((-ToNum(d2_1218))))), Arr(w2_1217, Add(y0_1215, h_1216), ((V)((-ToNum(d2_1218)))))), Call(mul_36, V.Undef, Z3_41, ((V)((-1D))))), "poly", ref _ic[96], Arr(Arr(w2_1217, y0_1215, d2_1218), Arr(w2_1217, y0_1215, ((V)((-ToNum(d2_1218))))), Arr(w2_1217, Add(y0_1215, h_1216), ((V)((-ToNum(d2_1218))))), Arr(w2_1217, Add(y0_1215, h_1216), d2_1218)), X3_39), "poly", ref _ic[97], Arr(Arr(((V)((-ToNum(w2_1217)))), y0_1215, ((V)((-ToNum(d2_1218))))), Arr(((V)((-ToNum(w2_1217)))), y0_1215, d2_1218), Arr(((V)((-ToNum(w2_1217)))), Add(y0_1215, h_1216), d2_1218), Arr(((V)((-ToNum(w2_1217)))), Add(y0_1215, h_1216), ((V)((-ToNum(d2_1218)))))), Call(mul_36, V.Undef, X3_39, ((V)((-1D)))));
return E_1220;
return default;
}, 4, "", true);
streak_1199 = Fn((V _arrowThis1229, int _argc1221, V y_1227, V d2_1228, V _a1225, V _a1226, V[] _rest1222) => {
V E_1230 = default;
E_1230 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Arr(Arr(((V)((-40D))), ((V)(8D))), Arr(((V)((-24D))), ((V)(3D))), Arr(((V)(26D)), ((V)(6D)))), "forEach", ref _ic[99], Fn((V _arrowThis1242, int _argc1231, V _a1233, V _a1234, V _a1235, V _a1236, V[] _rest1232) => {
V x_1239 = default;
V wd_1241 = default;
{ V _t1237 = ListOf(_a1233);
{ V _t1238 = GetIdx(_t1237, 0D);
x_1239 = _t1238; }
{ V _t1240 = GetIdx(_t1237, 1D);
wd_1241 = _t1240; }
}
return InvokeC(E_1230, "poly", ref _ic[98], Arr(Arr(x_1239, y_1227, d2_1228), Arr(Add(x_1239, wd_1241), y_1227, d2_1228), Arr(((V)((ToNum(Add(x_1239, wd_1241)) - 12D))), y_1227, ((V)((-ToNum(d2_1228))))), Arr(((V)((ToNum(x_1239) - 12D))), y_1227, ((V)((-ToNum(d2_1228)))))), Y3_40);
}, 1, "", true));
return E_1230;
return default;
}, 2, "", true);
TP_1200 = Call(at_49, V.Undef, o_1189, Arr(((V)(0D)), ((V)((H_1197 + 0.6))), ((V)(0D))), GL_1194);
SH_1201 = Call(at_49, V.Undef, o_1189, Arr(((V)(0D)), ((V)(13.2)), ((V)(0D))), GL_1194);
if (Truthy(TP_1200)) {
Call(on_1190, V.Undef, TP_1200, Arr(Call(edge_1198, V.Undef, ((V)((H_1197 + 0.15))), ((V)(0.9)), ((V)(((W_1195 / 2D) + 1D))), ((V)(((Dp_1196 / 2D) + 1D)))), Call(streak_1199, V.Undef, ((V)((H_1197 + 1.2))), ((V)(((Dp_1196 / 2D) - 0.5))))));
}
if (Truthy(SH_1201)) {
Call(on_1190, V.Undef, SH_1201, Arr(Call(edge_1198, V.Undef, ((V)(12.85)), ((V)(0.7)), ((V)(((W_1195 / 2D) - 2D))), ((V)(((Dp_1196 / 2D) - 2D)))), Call(streak_1199, V.Undef, ((V)(13.7)), ((V)(((Dp_1196 / 2D) - 3D))))));
}
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[102], Fn((V _arrowThis1254, int _argc1243, V _a1245, V _a1246, V _a1247, V _a1248, V[] _rest1244) => {
double x_1255 = 0;
double z_1256 = 0;
V L_1257 = default;
V HL_1258 = default;
V sx_1251 = default;
V sz_1253 = default;
{ V _t1249 = ListOf(_a1245);
{ V _t1250 = GetIdx(_t1249, 0D);
sx_1251 = _t1250; }
{ V _t1252 = GetIdx(_t1249, 1D);
sz_1253 = _t1252; }
}
x_1255 = (ToNum(sx_1251) * ((W_1195 / 2D) - 1D));
z_1256 = (ToNum(sz_1253) * ((Dp_1196 / 2D) - 1D));
L_1257 = Call(at_49, V.Undef, o_1189, Arr(((V)(x_1255)), ((V)(30D)), ((V)(z_1256))), IR_1193);
if (!(Truthy(L_1257))) {
return default;
}
HL_1258 = Call(dec_44, V.Undef, ((V)("#6a6d74")), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(InvokeC(HL_1258, "line", ref _ic[100], Arr(Arr(((V)((x_1255 - 0.45))), ((V)(1.4)), ((V)((z_1256 + 0.9)))), Arr(((V)((x_1255 - 0.45))), ((V)((H_1197 - 2.2))), ((V)((z_1256 + 0.9))))), Z3_41, ((V)(0.25))), "line", ref _ic[101], Arr(Arr(((V)((x_1255 + 0.9))), ((V)(1.4)), ((V)((z_1256 - 0.45)))), Arr(((V)((x_1255 + 0.9))), ((V)((H_1197 - 2.2))), ((V)((z_1256 - 0.45))))), X3_39, ((V)(0.2)));
Call(on_1190, V.Undef, L_1257, Arr(Call(cyl_12, V.Undef, ((V)(x_1255)), ((V)(0D)), ((V)(z_1256)), ((V)(1.35)), ((V)(1D)), ((V)("#8a8f94")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), HL_1258));
return default;
}, 1, "", true));
BK_1202 = Call(at_49, V.Undef, o_1189, Arr(((V)((-21.5))), ((V)(18D)), ((V)(0D))), ((V)("#c9a06a")));
if (Truthy(BK_1202)) {
V r_1259 = default;
V P3_1260 = default;
V A_1261 = default;
V B2_1262 = default;
V TH_1263 = default;
V KN_1264 = default;
r_1259 = Fn((V _arrowThis1272, int _argc1265, V y_1271, V _a1268, V _a1269, V _a1270, V[] _rest1266) => {
return ((V)(((9D * (0.9 + ((0.1 * (ToNum(y_1271) - 13.7)) / 9D))) + 0.04)));
}, 1, "", true);
P3_1260 = FnTup((V _arrowThis1281, int _argc1273, V a_1279, V y_1280, V _a1277, V _a1278, V[] _rest1274) => {
return new Tup(((V)(((-30D) + (FdLibm.Cos(ToNum(a_1279)) * H1282(ToNum(y_1280)))))), y_1280, ((V)((FdLibm.Sin(ToNum(a_1279)) * H1282(ToNum(y_1280))))));
}, 2, "", true);
A_1261 = Call(dec_44, V.Undef, ((V)("#7a5636")), NewObj(1).Put("op", ((V)(0.85))).V);
B2_1262 = Call(dec_44, V.Undef, ((V)("#e6c48e")), NewObj(1).Put("op", ((V)(0.9))).V);
Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis1290, int _argc1283, V i_1289, V _a1286, V _a1287, V _a1288, V[] _rest1284) => {
double a_1291 = 0;
a_1291 = (((ToNum(i_1289) / 30D) * 2D) * PI_17);
InvokeC(Arr(Arr(((V)(14.1)), ((V)(17.9))), Arr(((V)(19.5)), ((V)(21.5)))), "forEach", ref _ic[104], Fn((V _arrowThis1303, int _argc1292, V _a1294, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
V y0_1300 = default;
V y1_1302 = default;
{ V _t1298 = ListOf(_a1294);
{ V _t1299 = GetIdx(_t1298, 0D);
y0_1300 = _t1299; }
{ V _t1301 = GetIdx(_t1298, 1D);
y1_1302 = _t1301; }
}
return InvokeC(A_1261, "line", ref _ic[103], Arr(Call(P3_1260, V.Undef, ((V)(a_1291)), y0_1300), Call(P3_1260, V.Undef, ((V)(a_1291)), y1_1302)), Call(cN_42, V.Undef, ((V)(a_1291))), ((V)(0.3)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(14.7)), ((V)(15.9)), ((V)(17.1)), ((V)(20D)), ((V)(21D))), "forEach", ref _ic[106], Fn((V _arrowThis1312, int _argc1304, V y_1310, V k_1311, V _a1308, V _a1309, V[] _rest1305) => {
return Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis1320, int _argc1313, V i_1319, V _a1316, V _a1317, V _a1318, V[] _rest1314) => {
double a0_1321 = 0;
double a1_1322 = 0;
a0_1321 = (((ToNum(Add(i_1319, ((V)(((ToNum(k_1311) % 2D) * 0.5))))) / 30D) * 2D) * PI_17);
a1_1322 = (a0_1321 + 0.16);
InvokeC(B2_1262, "line", ref _ic[105], Arr(Call(P3_1260, V.Undef, ((V)(a0_1321)), y_1310), Call(P3_1260, V.Undef, ((V)(((a0_1321 + a1_1322) / 2D))), Add(y_1310, ((V)(0.1)))), Call(P3_1260, V.Undef, ((V)(a1_1322)), y_1310)), Arr(Call(cN_42, V.Undef, ((V)(a0_1321))), Call(cN_42, V.Undef, ((V)(((a0_1321 + a1_1322) / 2D)))), Call(cN_42, V.Undef, ((V)(a1_1322)))), ((V)(0.8)));
return default;
}, 1, "", true));
}, 2, "", true));
TH_1263 = Call(box_11, V.Undef, ((V)((-30D))), ((V)(22.3)), ((V)((-0.5))), ((V)(11D)), ((V)(2.4)), ((V)(10D)), ((V)("#c96f5a")), Call(F__26, V.Undef, NewObj(1).Put("r", ((V)(3.4))).V));
KN_1264 = Call(dec_44, V.Undef, ((V)("#a8503e")), NewObj(1).Put("op", ((V)(0.75))).V);
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis1330, int _argc1323, V i_1329, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
return InvokeC(KN_1264, "line", ref _ic[107], Call(wv_43, V.Undef, ((V)(8D)), FnTup((V _arrowThis1338, int _argc1331, V t_1337, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
return new Tup(((V)(((-35D) + (ToNum(t_1337) * 10D)))), ((V)(24.72)), ((V)((((-4.5) + (ToNum(i_1329) * 2D)) + (NumTruthy((System.Math.Floor((ToNum(t_1337) * 8D)) % 2D)) ? 0.5 : (-0.5))))));
}, 1, "", true)), Y3_40, ((V)(0.3)));
}, 1, "", true));
Call(on_1190, V.Undef, BK_1202, Arr(A_1261, B2_1262, TH_1263));
Call(on_1190, V.Undef, TH_1263, Arr(KN_1264));
}
InvokeC(Arr(Arr(((V)("#2f5a8a")), ((V)(0D))), Arr(((V)("#e0b04c")), ((V)(1D))), Arr(((V)("#c4643a")), ((V)(2D)))), "forEach", ref _ic[110], Fn((V _arrowThis1350, int _argc1339, V _a1341, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
V B_1351 = default;
V yaw_1352 = default;
V E_1353 = default;
V G_1354 = default;
V col_1347 = default;
V i_1349 = default;
{ V _t1345 = ListOf(_a1341);
{ V _t1346 = GetIdx(_t1345, 0D);
col_1347 = _t1346; }
{ V _t1348 = GetIdx(_t1345, 1D);
i_1349 = _t1348; }
}
B_1351 = Call(at_49, V.Undef, o_1189, Arr(((V)(26D)), ((V)(((13.7 + (ToNum(i_1349) * 2.6)) + 1.3))), ((V)(0D))), col_1347);
if (!(Truthy(B_1351))) {
return default;
}
yaw_1352 = GetK(Arr(((V)(0D)), ((V)(0.1)), ((V)((-0.08)))), i_1349);
E_1353 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_1347, ((V)(0.6))), NewObj(1).Put("op", ((V)(0.9))).V);
G_1354 = Call(dec_44, V.Undef, ((V)("#e2b14a")), NewObj(1).Put("op", ((V)(0.95))).V);
InvokeC(E_1353, "poly", ref _ic[108], Call(rrect_47, V.Undef, ((V)(26D)), ((V)((13.7 + (ToNum(Add(i_1349, ((V)(1D)))) * 2.6)))), ((V)(0D)), ((V)(22D)), ((V)(1.4)), yaw_1352, ((V)(0D)), ((V)((-5.2)))), Y3_40);
InvokeC(G_1354, "poly", ref _ic[109], Call(rrect_47, V.Undef, ((V)(26D)), ((V)((13.7 + (ToNum(Add(i_1349, ((V)(1D)))) * 2.6)))), ((V)(0D)), ((V)(8D)), ((V)(0.5)), yaw_1352, ((V)((-5D))), ((V)(3D))), Y3_40);
Call(on_1190, V.Undef, B_1351, Arr(E_1353, G_1354));
return default;
}, 1, "", true));
TR_1203 = Call(at_49, V.Undef, o_1189, Arr(((V)(28D)), ((V)((H_1197 + 1.6))), ((V)(0D))), BR_18);
if (Truthy(TR_1203)) {
V KY_1355 = default;
V KB_1356 = default;
KY_1355 = Call(dec_44, V.Undef, ((V)("#c9ced3")));
KB_1356 = Call(dec_44, V.Undef, ((V)("#b88a2a")));
InvokeC(InvokeC(KY_1355, "poly", ref _ic[111], Call(elP_45, V.Undef, Arr(((V)(24D)), ((V)((H_1197 + 2.12))), ((V)((-2.6)))), X3_39, Z3_41, ((V)(1.3)), ((V)(1.3)), ((V)(10D))), Y3_40), "poly", ref _ic[112], Call(rrect_47, V.Undef, ((V)(26.6)), ((V)((H_1197 + 2.12))), ((V)((-2.6))), ((V)(3.8)), ((V)(0.9)), ((V)(0.15))), Y3_40);
InvokeC(InvokeC(KB_1356, "poly", ref _ic[113], Call(elP_45, V.Undef, Arr(((V)(24D)), ((V)((H_1197 + 2.16))), ((V)((-2.6)))), X3_39, Z3_41, ((V)(0.6)), ((V)(0.6)), ((V)(8D))), Y3_40), "poly", ref _ic[114], Call(rrect_47, V.Undef, ((V)(32D)), ((V)((H_1197 + 2.12))), ((V)(2.2)), ((V)(2.4)), ((V)(2.4)), ((V)(0.4))), Y3_40);
Call(on_1190, V.Undef, TR_1203, Arr(KY_1355, KB_1356, Call(cyl_12, V.Undef, ((V)(33.6)), ((V)((H_1197 + 2.1))), ((V)((-2.6))), ((V)(1.3)), ((V)(0.3)), ((V)("#c99a3a")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(12D))).V))));
}
if (Truthy(TP_1200)) {
V EV_1357 = default;
V EF_1358 = default;
V STM_1359 = default;
V Q_1360 = default;
EV_1357 = Call(dec_44, V.Undef, ((V)("#f6f0e2")));
EF_1358 = Call(dec_44, V.Undef, ((V)("#c9bea6")), NewObj(1).Put("op", ((V)(0.9))).V);
STM_1359 = Call(dec_44, V.Undef, ((V)("#d9483b")));
Q_1360 = Call(rrect_47, V.Undef, ((V)((-8D))), ((V)((H_1197 + 1.2))), ((V)(5D)), ((V)(14D)), ((V)(9D)), ((V)((-0.12))));
InvokeC(EV_1357, "poly", ref _ic[115], Q_1360, Y3_40);
InvokeC(EF_1358, "line", ref _ic[116], Arr(GetIdx(Q_1360, 3D), Call(add_34, V.Undef, Call(mul_36, V.Undef, Call(add_34, V.Undef, GetIdx(Q_1360, 2D), GetIdx(Q_1360, 3D)), ((V)(0.5))), Call(mul_36, V.Undef, Call(sub_35, V.Undef, Call(add_34, V.Undef, GetIdx(Q_1360, 0D), GetIdx(Q_1360, 1D)), Call(add_34, V.Undef, GetIdx(Q_1360, 2D), GetIdx(Q_1360, 3D))), ((V)(0.22)))), GetIdx(Q_1360, 2D)), Y3_40, ((V)(0.3)));
InvokeC(STM_1359, "poly", ref _ic[117], Call(rrect_47, V.Undef, ((V)((-8D))), ((V)((H_1197 + 1.22))), ((V)(5D)), ((V)(2.4)), ((V)(2.8)), ((V)((-0.12))), ((V)(4.6)), ((V)((-2.4)))), Y3_40);
Call(on_1190, V.Undef, TP_1200, Arr(EV_1357, EF_1358, STM_1359));
}
FR_1204 = Call(tilt_20, V.Undef, Call(box_11, V.Undef, ((V)(6D)), ((V)((H_1197 + 1.2))), ((V)((-8D))), ((V)(11D)), ((V)(8.6)), ((V)(1D)), ((V)("#2c2d31")), Call(W__25, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), X3_39, ((V)((-0.12))), Arr(((V)(6D)), ((V)((H_1197 + 1.2))), ((V)((-8.5)))));
InvokeC(o_1189, "push", ref _ic[118], FR_1204);
PH_1205 = Call(dec_44, V.Undef, ((V)("#9fd0ee")));
PG_1206 = Call(dec_44, V.Undef, ((V)("#7fb25a")));
PF_1207 = Call(dec_44, V.Undef, ((V)("#f2c94a")));
MT_1208 = Call(dec_44, V.Undef, ((V)("#f6f0e2")));
InvokeC(MT_1208, "poly", ref _ic[119], Arr(Arr(((V)(1.4)), ((V)((H_1197 + 2.1))), ((V)((-7.45)))), Arr(((V)(10.6)), ((V)((H_1197 + 2.1))), ((V)((-7.45)))), Arr(((V)(10.6)), ((V)((H_1197 + 9D))), ((V)((-7.45)))), Arr(((V)(1.4)), ((V)((H_1197 + 9D))), ((V)((-7.45))))), Z3_41);
InvokeC(PH_1205, "poly", ref _ic[120], Arr(Arr(((V)(2.4)), ((V)((H_1197 + 4.6))), ((V)((-7.4)))), Arr(((V)(9.6)), ((V)((H_1197 + 4.6))), ((V)((-7.4)))), Arr(((V)(9.6)), ((V)((H_1197 + 8.2))), ((V)((-7.4)))), Arr(((V)(2.4)), ((V)((H_1197 + 8.2))), ((V)((-7.4))))), Z3_41);
InvokeC(PG_1206, "poly", ref _ic[121], Arr(Arr(((V)(2.4)), ((V)((H_1197 + 2.9))), ((V)((-7.4)))), Arr(((V)(9.6)), ((V)((H_1197 + 2.9))), ((V)((-7.4)))), Arr(((V)(9.6)), ((V)((H_1197 + 4.8))), ((V)((-7.4)))), Arr(((V)(6D)), ((V)((H_1197 + 5.6))), ((V)((-7.4)))), Arr(((V)(2.4)), ((V)((H_1197 + 4.4))), ((V)((-7.4))))), Z3_41);
InvokeC(InvokeC(PF_1207, "poly", ref _ic[122], Call(elP_45, V.Undef, Arr(((V)(4.4)), ((V)((H_1197 + 4.6))), ((V)((-7.36)))), X3_39, Y3_40, ((V)(0.6)), ((V)(1.4)), ((V)(8D))), Z3_41), "poly", ref _ic[123], Call(elP_45, V.Undef, Arr(((V)(7.4)), ((V)((H_1197 + 4.4))), ((V)((-7.36)))), X3_39, Y3_40, ((V)(0.6)), ((V)(1.2)), ((V)(8D))), Z3_41);
Call(on_1190, V.Undef, FR_1204, InvokeC(Arr(MT_1208, PH_1205, PG_1206, PF_1207), "map", ref _ic[124], Fn((V _arrowThis1368, int _argc1361, V D_1367, V _a1364, V _a1365, V _a1366, V[] _rest1362) => {
return Call(tilt_20, V.Undef, D_1367, X3_39, ((V)((-0.12))), Arr(((V)(6D)), ((V)((H_1197 + 1.2))), ((V)((-8.5)))));
}, 1, "", true)));
return default;
}, 3, "", true)));
Set(N_16, "burl24", Call(ext_50, V.Undef, ((V)("burl22")), Fn((V _arrowThis1378, int _argc1369, V o_1375, V on_1376, V R_1377, V _a1374, V[] _rest1370) => {
V BU_1379 = default;
double TY_1380 = 0;
double YT_1381 = 0;
V TP_1382 = default;
V OR_1383 = default;
BU_1379 = ((V)("#a2653a"));
TY_1380 = 52D;
YT_1381 = (TY_1380 + 4D);
TP_1382 = Call(at_49, V.Undef, o_1375, Arr(((V)(0D)), ((V)((TY_1380 + 2D))), ((V)(0D))), BU_1379);
if (Truthy(TP_1382)) {
V G1_1384 = default;
V G2_1385 = default;
V EY_1386 = default;
V RG2_1387 = default;
V RG3_1388 = default;
V GLs_1389 = default;
G1_1384 = Call(dec_44, V.Undef, ((V)("#5a2c12")), NewObj(1).Put("op", ((V)(0.42))).V);
G2_1385 = Call(dec_44, V.Undef, ((V)("#d8a066")), NewObj(1).Put("op", ((V)(0.38))).V);
EY_1386 = Call(dec_44, V.Undef, ((V)("#3a1a08")), NewObj(1).Put("op", ((V)(0.85))).V);
RG2_1387 = Call(dec_44, V.Undef, ((V)("#c88a52")), NewObj(1).Put("op", ((V)(0.55))).V);
RG3_1388 = Call(dec_44, V.Undef, ((V)("#6e3a1c")), NewObj(1).Put("op", ((V)(0.5))).V);
Call(rep_28, V.Undef, ((V)(16D)), Fn((V _arrowThis1397, int _argc1390, V k_1396, V _a1393, V _a1394, V _a1395, V[] _rest1391) => {
double z0_1398 = 0;
double ph_1399 = 0;
double a1_1400 = 0;
double f1_1401 = 0;
z0_1398 = ((-14.5) + (ToNum(k_1396) * 1.95));
ph_1399 = (ToNum(Call(R_1377, V.Undef)) * 6D);
a1_1400 = (0.6 + (ToNum(Call(R_1377, V.Undef)) * 0.9));
f1_1401 = (0.08 + (ToNum(Call(R_1377, V.Undef)) * 0.05));
InvokeC((NumTruthy((ToNum(k_1396) % 3D)) ? G1_1384 : G2_1385), "line", ref _ic[125], Call(wv_43, V.Undef, ((V)(44D)), FnTup((V _arrowThis1409, int _argc1402, V t_1408, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
double x_1410 = 0;
x_1410 = ((-59D) + (118D * ToNum(t_1408)));
return new Tup(((V)(x_1410)), ((V)(YT_1381)), ((V)(Max((-15.3), Min(15.3, ((z0_1398 + (a1_1400 * FdLibm.Sin(((x_1410 * f1_1401) + ph_1399)))) + (0.6 * FdLibm.Sin(((x_1410 * 0.31) + (ph_1399 * 2D))))))))));
return default;
}, 1, "", true)), Y3_40, ((V)((NumTruthy((ToNum(k_1396) % 3D)) ? 0.26 : 0.4))));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(40D)), Fn((V _arrowThis1417, int _argc1411, V _a1413, V _a1414, V _a1415, V _a1416, V[] _rest1412) => {
double cx_1418 = 0;
double cz_1419 = 0;
double rx_1420 = 0;
double rz_1421 = 0;
cx_1418 = ((ToNum(Call(R_1377, V.Undef)) - 0.5) * 108D);
cz_1419 = ((ToNum(Call(R_1377, V.Undef)) - 0.5) * 24D);
rx_1420 = (0.8 + (ToNum(Call(R_1377, V.Undef)) * 0.4));
rz_1421 = (0.55 + (ToNum(Call(R_1377, V.Undef)) * 0.25));
Call(rep_28, V.Undef, ((V)((2D + System.Math.Floor((ToNum(Call(R_1377, V.Undef)) * 4D))))), Fn((V _arrowThis1428, int _argc1422, V _a1424, V _a1425, V _a1426, V _a1427, V[] _rest1423) => {
return Call(spot_46, V.Undef, EY_1386, Arr(((V)((cx_1418 + ((ToNum(Call(R_1377, V.Undef)) - 0.5) * 1.4)))), ((V)(YT_1381)), ((V)((cz_1419 + ((ToNum(Call(R_1377, V.Undef)) - 0.5) * 0.9))))), Y3_40, ((V)((0.12 + (ToNum(Call(R_1377, V.Undef)) * 0.16)))), ((V)((0.1 + (ToNum(Call(R_1377, V.Undef)) * 0.1)))), ((V)((ToNum(Call(R_1377, V.Undef)) * 3D))), ((V)(6D)));
}, 0, "", true));
InvokeC(RG2_1387, "line", ref _ic[126], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis1436, int _argc1429, V t_1435, V _a1432, V _a1433, V _a1434, V[] _rest1430) => {
return new Tup(((V)((cx_1418 + (FdLibm.Cos(((ToNum(t_1435) * 2D) * PI_17)) * rx_1420)))), ((V)(YT_1381)), ((V)((cz_1419 + (FdLibm.Sin(((ToNum(t_1435) * 2D) * PI_17)) * rz_1421)))));
}, 1, "", true)), Y3_40, ((V)(0.22)));
InvokeC(RG3_1388, "line", ref _ic[127], Call(wv_43, V.Undef, ((V)(18D)), FnTup((V _arrowThis1444, int _argc1437, V t_1443, V _a1440, V _a1441, V _a1442, V[] _rest1438) => {
return new Tup(((V)((cx_1418 + ((FdLibm.Cos(((ToNum(t_1443) * 2D) * PI_17)) * rx_1420) * 1.7)))), ((V)(YT_1381)), ((V)((cz_1419 + ((FdLibm.Sin(((ToNum(t_1443) * 2D) * PI_17)) * rz_1421) * 1.6)))));
}, 1, "", true)), Y3_40, ((V)(0.18)));
return default;
}, 0, "", true));
GLs_1389 = Call(dec_44, V.Undef, ((V)("#fff4e0")), NewObj(1).Put("op", ((V)(0.24))).V);
InvokeC(InvokeC(GLs_1389, "poly", ref _ic[128], Arr(Arr(((V)((-50D))), ((V)(YT_1381)), ((V)(15D))), Arr(((V)((-38D))), ((V)(YT_1381)), ((V)(15D))), Arr(((V)((-24D))), ((V)(YT_1381)), ((V)((-15D)))), Arr(((V)((-36D))), ((V)(YT_1381)), ((V)((-15D))))), Y3_40), "poly", ref _ic[129], Arr(Arr(((V)(10D)), ((V)(YT_1381)), ((V)(15D))), Arr(((V)(14D)), ((V)(YT_1381)), ((V)(15D))), Arr(((V)(28D)), ((V)(YT_1381)), ((V)((-15D)))), Arr(((V)(24D)), ((V)(YT_1381)), ((V)((-15D))))), Y3_40);
Call(on_1376, V.Undef, TP_1382, Arr(G1_1384, G2_1385, RG3_1388, RG2_1387, EY_1386, GLs_1389));
}
InvokeC(Arr(((V)((-52D))), ((V)(52D))), "forEach", ref _ic[138], Fn((V _arrowThis1452, int _argc1445, V x_1451, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[137], Fn((V _arrowThis1460, int _argc1453, V sz_1459, V _a1456, V _a1457, V _a1458, V[] _rest1454) => {
double z_1461 = 0;
V L_1462 = default;
V F_1463 = default;
V Hh_1464 = default;
double y0_1465 = 0;
double y1_1466 = 0;
z_1461 = (ToNum(sz_1459) * 13D);
L_1462 = Call(at_49, V.Undef, o_1375, Arr(x_1451, ((V)(20D)), ((V)(z_1461))), BR_18);
if (!(Truthy(L_1462))) {
return default;
}
F_1463 = Call(dec_44, V.Undef, ((V)("#9a7428")), NewObj(1).Put("op", ((V)(0.65))).V);
Hh_1464 = Call(dec_44, V.Undef, ((V)("#fff0b8")), NewObj(1).Put("op", ((V)(0.75))).V);
y0_1465 = 3.4;
y1_1466 = (TY_1380 - 3.4);
InvokeC(Arr(((V)((-0.6))), ((V)(0.6))), "forEach", ref _ic[134], Fn((V _arrowThis1474, int _argc1467, V d_1473, V _a1470, V _a1471, V _a1472, V[] _rest1468) => {
InvokeC(InvokeC(InvokeC(InvokeC(F_1463, "line", ref _ic[130], Arr(Arr(Add(x_1451, d_1473), ((V)(y0_1465)), ((V)((z_1461 + 1.3)))), Arr(Add(x_1451, d_1473), ((V)(y1_1466)), ((V)((z_1461 + 1.3))))), Z3_41, ((V)(0.2))), "line", ref _ic[131], Arr(Arr(Add(x_1451, d_1473), ((V)(y0_1465)), ((V)((z_1461 - 1.3)))), Arr(Add(x_1451, d_1473), ((V)(y1_1466)), ((V)((z_1461 - 1.3))))), Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)(0.2))), "line", ref _ic[132], Arr(Arr(Add(x_1451, ((V)(1.3))), ((V)(y0_1465)), Add(((V)(z_1461)), d_1473)), Arr(Add(x_1451, ((V)(1.3))), ((V)(y1_1466)), Add(((V)(z_1461)), d_1473))), X3_39, ((V)(0.2))), "line", ref _ic[133], Arr(Arr(((V)((ToNum(x_1451) - 1.3))), ((V)(y0_1465)), Add(((V)(z_1461)), d_1473)), Arr(((V)((ToNum(x_1451) - 1.3))), ((V)(y1_1466)), Add(((V)(z_1461)), d_1473))), Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)(0.2)));
return default;
}, 1, "", true));
InvokeC(InvokeC(Hh_1464, "line", ref _ic[135], Arr(Arr(((V)((ToNum(x_1451) - 1D))), ((V)(y0_1465)), ((V)((z_1461 + 1.3)))), Arr(((V)((ToNum(x_1451) - 1D))), ((V)(y1_1466)), ((V)((z_1461 + 1.3))))), Z3_41, ((V)(0.25))), "line", ref _ic[136], Arr(Arr(((V)((ToNum(x_1451) - 1.3))), ((V)(y0_1465)), ((V)((z_1461 + 1D)))), Arr(((V)((ToNum(x_1451) - 1.3))), ((V)(y1_1466)), ((V)((z_1461 + 1D))))), Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)(0.25)));
Call(on_1376, V.Undef, L_1462, Arr(F_1463, Hh_1464));
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)("#e0b04c")), ((V)((-37D))), ((V)((-0.6)))), Arr(((V)("#d9663a")), ((V)((-31D))), ((V)((-0.6)))), Arr(((V)("#e86fa8")), ((V)((-37D))), ((V)(4.6))), Arr(((V)("#4f9a4a")), ((V)((-31D))), ((V)(4.6)))), "forEach", ref _ic[140], Fn((V _arrowThis1489, int _argc1475, V _a1477, V i_1481, V _a1479, V _a1480, V[] _rest1476) => {
V F_1490 = default;
double tp_1491 = 0;
V col_1484 = default;
V x_1486 = default;
V z_1488 = default;
{ V _t1482 = ListOf(_a1477);
{ V _t1483 = GetIdx(_t1482, 0D);
col_1484 = _t1483; }
{ V _t1485 = GetIdx(_t1482, 1D);
x_1486 = _t1485; }
{ V _t1487 = GetIdx(_t1482, 2D);
z_1488 = _t1487; }
}
F_1490 = Call(at_49, V.Undef, o_1375, Arr(x_1486, ((V)((TY_1380 + 9.6))), z_1488), col_1484);
if (!(Truthy(F_1490))) {
return default;
}
tp_1491 = (TY_1380 + 12.2);
Call(on_1376, V.Undef, F_1490, InvokeC(Arr(Call(rod_22, V.Undef, Arr(x_1486, ((V)((tp_1491 - 0.3))), z_1488), Arr(Add(x_1486, ((V)(0.3))), ((V)((tp_1491 + 1.3))), ((V)((ToNum(z_1488) - 0.2)))), ((V)(0.22)), ((V)("#5a3a1a")), NewObj(2).Put("n", ((V)(5D))).Put("noOut", ((V)(1D))).V)), "concat", ref _ic[139], (NumTruthy((ToNum(i_1481) % 2D)) ? Arr(Call(ball_13, V.Undef, Add(x_1486, ((V)(0.6))), ((V)((tp_1491 + 0.6))), ((V)((ToNum(z_1488) - 0.6))), ((V)(0.9)), ((V)("#5f9a4a")), NewObj(5).Put("sx", ((V)(1.6))).Put("sy", ((V)(0.35))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("yaw", ((V)(0.6))).V)) : Arr())));
if (SEqN(i_1481, 1D)) {
V DP_1492 = default;
DP_1492 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_1484, ((V)(0.78))), NewObj(1).Put("op", ((V)(0.6))).V);
Call(rep_28, V.Undef, ((V)(18D)), Fn((V _arrowThis1499, int _argc1493, V _a1495, V _a1496, V _a1497, V _a1498, V[] _rest1494) => {
double a_1500 = 0;
double b_1501 = 0;
V n_1502 = default;
a_1500 = ((ToNum(Call(R_1377, V.Undef)) * 2D) * PI_17);
b_1501 = ((ToNum(Call(R_1377, V.Undef)) - 0.3) * 1.2);
n_1502 = Arr(((V)((FdLibm.Cos(a_1500) * FdLibm.Cos(b_1501)))), ((V)(FdLibm.Sin(b_1501))), ((V)((FdLibm.Sin(a_1500) * FdLibm.Cos(b_1501)))));
Call(spot_46, V.Undef, DP_1492, Call(add_34, V.Undef, Arr(x_1486, ((V)((TY_1380 + 9.6))), z_1488), Call(mul_36, V.Undef, n_1502, ((V)(2.62)))), n_1502, ((V)(0.16)), ((V)(0.16)), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_1376, V.Undef, F_1490, Arr(DP_1492));
}
return default;
}, 2, "", true));
OR_1383 = Call(at_49, V.Undef, o_1375, Arr(((V)(36D)), ((V)((TY_1380 + 14D))), ((V)((-2D)))), ((V)("#e9e3d8")));
if (Truthy(OR_1383)) {
V c_1503 = default;
V V_1504 = default;
V V2_1505 = default;
c_1503 = Arr(((V)(36D)), ((V)((TY_1380 + 14D))), ((V)((-2D))));
V_1504 = Call(dec_44, V.Undef, ((V)("#a39a88")), NewObj(1).Put("op", ((V)(0.65))).V);
V2_1505 = Call(dec_44, V.Undef, ((V)("#c8bfae")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Arr(Arr(((V)(0.5)), ((V)(0.3)), V_1504, ((V)(0.4))), Arr(((V)(1.6)), ((V)((-0.4))), V2_1505, ((V)(0.24))), Arr(((V)(2.6)), ((V)(0.9)), V_1504, ((V)(0.22)))), "forEach", ref _ic[143], Fn((V _arrowThis1521, int _argc1506, V _a1508, V _a1509, V _a1510, V _a1511, V[] _rest1507) => {
V e1_1522 = default;
V e2_1523 = default;
V Q_1524 = default;
V yaw_1514 = default;
V tl_1516 = default;
V D_1518 = default;
V w_1520 = default;
{ V _t1512 = ListOf(_a1508);
{ V _t1513 = GetIdx(_t1512, 0D);
yaw_1514 = _t1513; }
{ V _t1515 = GetIdx(_t1512, 1D);
tl_1516 = _t1515; }
{ V _t1517 = GetIdx(_t1512, 2D);
D_1518 = _t1517; }
{ V _t1519 = GetIdx(_t1512, 3D);
w_1520 = _t1519; }
}
e1_1522 = Arr(((V)(FdLibm.Cos(ToNum(yaw_1514)))), ((V)((FdLibm.Sin(ToNum(tl_1516)) * 0.4))), ((V)(FdLibm.Sin(ToNum(yaw_1514)))));
e2_1523 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, e1_1522, Arr(((V)(0D)), ((V)(1D)), ((V)(0.2)))));
Q_1524 = Call(wv_43, V.Undef, ((V)(40D)), FnTup((V _arrowThis1532, int _argc1525, V t_1531, V _a1528, V _a1529, V _a1530, V[] _rest1526) => {
double a_1533 = 0;
a_1533 = ((ToNum(t_1531) * 2D) * PI_17);
return CallT(nz_38, V.Undef, Call(add_34, V.Undef, Call(mul_36, V.Undef, e1_1522, ((V)(FdLibm.Cos(a_1533)))), Call(mul_36, V.Undef, e2_1523, ((V)((FdLibm.Sin(a_1533) + (0.15 * FdLibm.Sin((a_1533 * 5D)))))))));
return default;
}, 1, "", true));
InvokeC(D_1518, "line", ref _ic[142], InvokeC(Q_1524, "map", ref _ic[141], FnTup((V _arrowThis1541, int _argc1534, V n_1540, V _a1537, V _a1538, V _a1539, V[] _rest1535) => {
return CallT(add_34, V.Undef, c_1503, Call(mul_36, V.Undef, n_1540, ((V)(7.04))));
}, 1, "", true)), Q_1524, w_1520);
return default;
}, 1, "", true));
Call(on_1376, V.Undef, OR_1383, Arr(V_1504, V2_1505));
}
InvokeC(Arr(Arr(((V)("#1f3a4a")), ((V)(0D))), Arr(((V)("#e0d4b8")), ((V)(1D)))), "forEach", ref _ic[146], Fn((V _arrowThis1553, int _argc1542, V _a1544, V _a1545, V _a1546, V _a1547, V[] _rest1543) => {
V B_1554 = default;
V yaw_1555 = default;
V E_1556 = default;
V col_1550 = default;
V i_1552 = default;
{ V _t1548 = ListOf(_a1544);
{ V _t1549 = GetIdx(_t1548, 0D);
col_1550 = _t1549; }
{ V _t1551 = GetIdx(_t1548, 1D);
i_1552 = _t1551; }
}
B_1554 = Call(at_49, V.Undef, o_1375, Arr(((V)(10D)), ((V)((((TY_1380 + 4D) + (ToNum(i_1552) * 3.2)) + 1.6))), ((V)(4D))), col_1550);
if (!(Truthy(B_1554))) {
return default;
}
yaw_1555 = GetK(Arr(((V)(0D)), ((V)(0.08))), i_1552);
E_1556 = Call(dec_44, V.Undef, ((V)((Truthy(i_1552) ? "#b44a3a" : "#e2b14a"))), NewObj(1).Put("op", ((V)(0.9))).V);
InvokeC(InvokeC(E_1556, "poly", ref _ic[144], Call(rrect_47, V.Undef, ((V)(10D)), ((V)(((TY_1380 + 4D) + (ToNum(Add(i_1552, ((V)(1D)))) * 3.2)))), ((V)(4D)), ((V)(14D)), ((V)(1.2)), yaw_1555, ((V)(0D)), ((V)(5D))), Y3_40), "poly", ref _ic[145], Call(rrect_47, V.Undef, ((V)(10D)), ((V)(((TY_1380 + 4D) + (ToNum(Add(i_1552, ((V)(1D)))) * 3.2)))), ((V)(4D)), ((V)(10D)), ((V)(5D)), yaw_1555, ((V)(0D)), ((V)((-1.5)))), Y3_40);
Call(on_1376, V.Undef, B_1554, Arr(E_1556));
return default;
}, 1, "", true));
return default;
}, 3, "", true)));
Set(N_16, "liquid24", Call(ext_50, V.Undef, ((V)("liquid22")), Fn((V _arrowThis1566, int _argc1557, V o_1563, V on_1564, V R_1565, V _a1562, V[] _rest1558) => {
double Dp_1567 = 0;
double TY_1568 = 0;
V legR_1569 = default;
V ip_1570 = default;
V TP_1571 = default;
V VS_1572 = default;
Dp_1567 = 32D;
TY_1568 = 46D;
legR_1569 = FnTup((V _arrowThis1580, int _argc1573, V sx_1579, V _a1576, V _a1577, V _a1578, V[] _rest1574) => {
return new Tup(Arr(Arr(((V)(0D)), ((V)((ToNum(sx_1579) * 36D))), ((V)(0D)), ((V)(15D)), ((V)(10D))), Arr(((V)(2.4)), ((V)((ToNum(sx_1579) * 36D))), ((V)(0D)), ((V)(14D)), ((V)(9.4))), Arr(((V)(5D)), ((V)((ToNum(sx_1579) * 35D))), ((V)(0D)), ((V)(9D)), ((V)(6.4)))), Arr(Arr(((V)(5D)), ((V)((ToNum(sx_1579) * 35D))), ((V)(0D)), ((V)(8.4)), ((V)(6D))), Arr(((V)(16D)), ((V)((ToNum(sx_1579) * 31.6))), ((V)(1D)), ((V)(4.4)), ((V)(3.6))), Arr(((V)(28D)), ((V)((ToNum(sx_1579) * 30.6))), ((V)(0D)), ((V)(3.8)), ((V)(3.2)))), Arr(Arr(((V)(28D)), ((V)((ToNum(sx_1579) * 30.6))), ((V)(0D)), ((V)(3.8)), ((V)(3.2))), Arr(((V)(37D)), ((V)((ToNum(sx_1579) * 33D))), ((V)((-1D))), ((V)(7D)), ((V)(5D))), Arr(((V)(43D)), ((V)((ToNum(sx_1579) * 36D))), ((V)(0D)), ((V)(13D)), ((V)(8.6))), Arr(((V)(46D)), ((V)((ToNum(sx_1579) * 37D))), ((V)(0D)), ((V)(16D)), ((V)(10.4)))));
}, 1, "", true);
ip_1570 = Fn((V _arrowThis1589, int _argc1581, V Rg_1587, V y_1588, V _a1585, V _a1586, V[] _rest1582) => {
{
double i_1590 = 0;
i_1590 = 0D;
while (true) {
if (!((i_1590 < (ToNum(GetC(Rg_1587, "length", ref _ic[147])) - 1D)))) break;
if (Le(y_1588, GetIdx(GetIdx(Rg_1587, (i_1590 + 1D)), 0D))) {
V A_1592 = default;
V B_1593 = default;
double t_1594 = 0;
A_1592 = GetIdx(Rg_1587, i_1590);
B_1593 = GetIdx(Rg_1587, (i_1590 + 1D));
t_1594 = ((ToNum(y_1588) - ToNum(GetIdx(A_1592, 0D))) / (ToNum(GetIdx(B_1593, 0D)) - ToNum(GetIdx(A_1592, 0D))));
return InvokeC(A_1592, "map", ref _ic[148], Fn((V _arrowThis1603, int _argc1595, V v_1601, V k_1602, V _a1599, V _a1600, V[] _rest1596) => {
return Add(v_1601, ((V)(((ToNum(GetK(B_1593, k_1602)) - ToNum(v_1601)) * t_1594))));
}, 2, "", true));
}
i_1590++;
}
}
return GetIdx(Rg_1587, (ToNum(GetC(Rg_1587, "length", ref _ic[149])) - 1D));
return default;
}, 2, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[156], Fn((V _arrowThis1611, int _argc1604, V sx_1610, V _a1607, V _a1608, V _a1609, V[] _rest1605) => {
return InvokeC(Call(legR_1569, V.Undef, sx_1610), "forEach", ref _ic[155], Fn((V _arrowThis1619, int _argc1612, V Rg_1618, V _a1615, V _a1616, V _a1617, V[] _rest1613) => {
V y0_1620 = default;
V y1_1621 = default;
Tup mid_1622 = default;
V S_1623 = default;
double sc_1624 = 0;
V Wt_1625 = default;
V Dk_1626 = default;
V Bl_1627 = default;
y0_1620 = GetIdx(GetIdx(Rg_1618, 0D), 0D);
y1_1621 = GetIdx(GetIdx(Rg_1618, (ToNum(GetC(Rg_1618, "length", ref _ic[150])) - 1D)), 0D);
mid_1622 = CallT(ip_1570, V.Undef, Rg_1618, ((V)((ToNum(Add(y0_1620, y1_1621)) / 2D))));
S_1623 = Call(at_49, V.Undef, o_1563, Arr(mid_1622.Get(1), mid_1622.Get(0), mid_1622.Get(2)), CH_19);
if (!(Truthy(S_1623))) {
return default;
}
sc_1624 = Max(0.35, Min(1D, (ToNum(mid_1622.Get(3)) / 9D)));
Wt_1625 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.85))).V);
Dk_1626 = Call(dec_44, V.Undef, ((V)("#4d575e")), NewObj(1).Put("op", ((V)(0.55))).V);
Bl_1627 = Call(dec_44, V.Undef, ((V)("#9fb4c4")), NewObj(1).Put("op", ((V)(0.55))).V);
InvokeC(Arr(Arr(((V)(2.35)), Wt_1625, ((V)(0.9))), Arr(((V)(2.05)), Wt_1625, ((V)(0.35))), Arr(((V)(1.15)), Dk_1626, ((V)(1.6))), Arr(((V)(0.5)), Bl_1627, ((V)(1.2))), Arr(((V)((-0.7))), Dk_1626, ((V)(1.2))), Arr(((V)((-2.4))), Bl_1627, ((V)(1D)))), "forEach", ref _ic[154], Fn((V _arrowThis1641, int _argc1628, V _a1630, V _a1631, V _a1632, V _a1633, V[] _rest1629) => {
V Y_1642 = default;
V t_1636 = default;
V D_1638 = default;
V w_1640 = default;
{ V _t1634 = ListOf(_a1630);
{ V _t1635 = GetIdx(_t1634, 0D);
t_1636 = _t1635; }
{ V _t1637 = GetIdx(_t1634, 1D);
D_1638 = _t1637; }
{ V _t1639 = GetIdx(_t1634, 2D);
w_1640 = _t1639; }
}
Y_1642 = Call(wv_43, V.Undef, ((V)(10D)), Fn((V _arrowThis1650, int _argc1643, V u_1649, V _a1646, V _a1647, V _a1648, V[] _rest1644) => {
return Add(Add(y0_1620, ((V)(0.2))), ((V)((((ToNum(y1_1621) - ToNum(y0_1620)) - 0.4) * ToNum(u_1649)))));
}, 1, "", true));
InvokeC(D_1638, "line", ref _ic[153], InvokeC(Y_1642, "map", ref _ic[151], FnTup((V _arrowThis1658, int _argc1651, V y_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
Tup q_1659 = default;
q_1659 = CallT(ip_1570, V.Undef, Rg_1618, y_1657);
return new Tup(Add(q_1659.Get(1), ((V)(((FdLibm.Cos(ToNum(t_1636)) * ToNum(q_1659.Get(3))) * 1.01)))), y_1657, Add(q_1659.Get(2), ((V)(((FdLibm.Sin(ToNum(t_1636)) * ToNum(q_1659.Get(4))) * 1.01)))));
return default;
}, 1, "", true)), InvokeC(Y_1642, "map", ref _ic[152], FnTup((V _arrowThis1667, int _argc1660, V y_1666, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
Tup q_1668 = default;
q_1668 = CallT(ip_1570, V.Undef, Rg_1618, y_1666);
return CallT(nz_38, V.Undef, Arr(((V)((FdLibm.Cos(ToNum(t_1636)) / ToNum(q_1668.Get(3))))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(t_1636)) / ToNum(q_1668.Get(4)))))));
return default;
}, 1, "", true)), ((V)((ToNum(w_1640) * sc_1624))));
return default;
}, 1, "", true));
Call(on_1564, V.Undef, S_1623, Arr(Bl_1627, Dk_1626, Wt_1625));
return default;
}, 1, "", true));
}, 1, "", true));
TP_1571 = Call(at_49, V.Undef, o_1563, Arr(((V)(0D)), ((V)((TY_1568 + 2.3))), ((V)(0D))), CH_19);
if (Truthy(TP_1571)) {
double yT_1669 = 0;
V Dk_1670 = default;
V Bl_1671 = default;
V Wt_1672 = default;
V FL_1673 = default;
V FD_1674 = default;
yT_1669 = (TY_1568 + 4.6);
Dk_1670 = Call(dec_44, V.Undef, ((V)("#6c777f")), NewObj(1).Put("op", ((V)(0.42))).V);
Bl_1671 = Call(dec_44, V.Undef, ((V)("#a9c0d2")), NewObj(1).Put("op", ((V)(0.4))).V);
Wt_1672 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.75))).V);
FL_1673 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.8))).V);
FD_1674 = Call(dec_44, V.Undef, ((V)("#5d666d")), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Dk_1670, "poly", ref _ic[158], InvokeC(Call(wv_43, V.Undef, ((V)(20D)), FnTup((V _arrowThis1690, int _argc1683, V t_1689, V _a1686, V _a1687, V _a1688, V[] _rest1684) => {
return new Tup(((V)(((-44D) + (88D * ToNum(t_1689))))), ((V)(yT_1669)), ((V)(((-1D) + (FdLibm.Sin((ToNum(t_1689) * 7D)) * 1.2)))));
}, 1, "", true)), "concat", ref _ic[157], Call(wv_43, V.Undef, ((V)(20D)), FnTup((V _arrowThis1682, int _argc1675, V t_1681, V _a1678, V _a1679, V _a1680, V[] _rest1676) => {
return new Tup(((V)((44D - (88D * ToNum(t_1681))))), ((V)(yT_1669)), ((V)(((-5.5) + FdLibm.Sin(((ToNum(t_1681) * 5D) + 1D))))));
}, 1, "", true))), Y3_40);
InvokeC(Bl_1671, "poly", ref _ic[160], InvokeC(Call(wv_43, V.Undef, ((V)(20D)), FnTup((V _arrowThis1706, int _argc1699, V t_1705, V _a1702, V _a1703, V _a1704, V[] _rest1700) => {
return new Tup(((V)(((-44D) + (88D * ToNum(t_1705))))), ((V)(yT_1669)), ((V)(((-6D) + FdLibm.Sin(((ToNum(t_1705) * 5D) + 1D))))));
}, 1, "", true)), "concat", ref _ic[159], Call(wv_43, V.Undef, ((V)(20D)), FnTup((V _arrowThis1698, int _argc1691, V t_1697, V _a1694, V _a1695, V _a1696, V[] _rest1692) => {
return new Tup(((V)((44D - (88D * ToNum(t_1697))))), ((V)(yT_1669)), ((V)(((-12D) + (FdLibm.Sin(((ToNum(t_1697) * 4D) + 2D)) * 0.6)))));
}, 1, "", true))), Y3_40);
InvokeC(InvokeC(Wt_1672, "poly", ref _ic[161], Arr(Arr(((V)((-38D))), ((V)(yT_1669)), ((V)(12D))), Arr(((V)((-30D))), ((V)(yT_1669)), ((V)(12D))), Arr(((V)((-18D))), ((V)(yT_1669)), ((V)((-12D)))), Arr(((V)((-26D))), ((V)(yT_1669)), ((V)((-12D))))), Y3_40), "poly", ref _ic[162], Arr(Arr(((V)(18D)), ((V)(yT_1669)), ((V)(12D))), Arr(((V)(21D)), ((V)(yT_1669)), ((V)(12D))), Arr(((V)(33D)), ((V)(yT_1669)), ((V)((-12D)))), Arr(((V)(30D)), ((V)(yT_1669)), ((V)((-12D))))), Y3_40);
InvokeC(FL_1673, "line", ref _ic[163], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis1714, int _argc1707, V t_1713, V _a1710, V _a1711, V _a1712, V[] _rest1708) => {
return new Tup(((V)(((-44D) + (88D * ToNum(t_1713))))), ((V)((TY_1568 + 1.5))), ((V)((Dp_1567 / 2D))));
}, 1, "", true)), Z3_41, ((V)(0.5)));
InvokeC(FD_1674, "line", ref _ic[164], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis1722, int _argc1715, V t_1721, V _a1718, V _a1719, V _a1720, V[] _rest1716) => {
return new Tup(((V)(((-44D) + (88D * ToNum(t_1721))))), ((V)((TY_1568 + 0.6))), ((V)((Dp_1567 / 2D))));
}, 1, "", true)), Z3_41, ((V)(0.6)));
Call(on_1564, V.Undef, TP_1571, InvokeC(Arr(Bl_1671, Dk_1670, Wt_1672, FD_1674, FL_1673), "concat", ref _ic[166], InvokeC(Arr(((V)((-30D))), ((V)((-6D))), ((V)(38D))), "map", ref _ic[165], Fn((V _arrowThis1731, int _argc1723, V x_1729, V i_1730, V _a1727, V _a1728, V[] _rest1724) => {
return Call(ball_13, V.Undef, x_1729, ((V)(((TY_1568 - 2D) - (ToNum(i_1730) * 0.5)))), ((V)(((Dp_1567 / 2D) - 2.2))), ((V)(0.8)), CH_19, NewObj(5).Put("sy", ((V)(1.7))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V);
}, 2, "", true))));
}
VS_1572 = Call(at_49, V.Undef, o_1563, Arr(((V)((-20D))), ((V)((TY_1568 + 10D))), ((V)((-4D)))), ((V)("#2a2b30")));
if (Truthy(VS_1572)) {
V t0_1732 = default;
V BW_1733 = default;
V b1_1734 = default;
V b2_1735 = default;
t0_1732 = Arr(((V)((-20D))), ((V)((TY_1568 + 16.6))), ((V)((-4D))));
BW_1733 = ((V)("#5a4030"));
b1_1734 = Call(pipe_23, V.Undef, Arr(t0_1732, Arr(((V)((-22D))), ((V)((TY_1568 + 26D))), ((V)((-4.6)))), Arr(((V)((-25D))), ((V)((TY_1568 + 34D))), ((V)((-5D)))), Arr(((V)((-27D))), ((V)((TY_1568 + 40D))), ((V)((-3.6))))), ((V)(0.32)), BW_1733, NewObj(1).Put("n", ((V)(5D))).V);
b2_1735 = Call(pipe_23, V.Undef, Arr(t0_1732, Arr(((V)((-17D))), ((V)((TY_1568 + 25D))), ((V)((-3.6)))), Arr(((V)((-14.6))), ((V)((TY_1568 + 31D))), ((V)((-4.4)))), Arr(((V)((-12.6))), ((V)((TY_1568 + 35D))), ((V)((-6D))))), ((V)(0.28)), BW_1733, NewObj(1).Put("n", ((V)(5D))).V);
Call(on_1564, V.Undef, VS_1572, InvokeC(b1_1734, "concat", ref _ic[168], b2_1735, InvokeC(Arr(Arr(((V)((-25D))), ((V)((TY_1568 + 34D))), ((V)((-5D)))), Arr(((V)((-27D))), ((V)((TY_1568 + 40D))), ((V)((-3.6)))), Arr(((V)((-22.6))), ((V)((TY_1568 + 28D))), ((V)((-4.4)))), Arr(((V)((-14.6))), ((V)((TY_1568 + 31D))), ((V)((-4.4)))), Arr(((V)((-12.6))), ((V)((TY_1568 + 35D))), ((V)((-6D)))), Arr(((V)((-16.6))), ((V)((TY_1568 + 26.6))), ((V)((-3.8))))), "map", ref _ic[167], Fn((V _arrowThis1744, int _argc1736, V p_1742, V i_1743, V _a1740, V _a1741, V[] _rest1737) => {
return Call(ball_13, V.Undef, Add(GetIdx(p_1742, 0D), ((V)(0.5))), GetIdx(p_1742, 1D), GetIdx(p_1742, 2D), ((V)((0.75 + ((ToNum(i_1743) % 2D) * 0.25)))), ((V)((NumTruthy((ToNum(i_1743) % 3D)) ? "#f6efe2" : "#e8d4c0"))), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V);
}, 2, "", true))));
}
return default;
}, 3, "", true)));
Set(N_16, "live24", Call(ext_50, V.Undef, ((V)("live22")), Fn((V _arrowThis1754, int _argc1745, V o_1751, V on_1752, V R_1753, V _a1750, V[] _rest1746) => {
V WAL_1755 = default;
V SAP_1756 = default;
V ST_1757 = default;
double TY_1758 = 0;
double YT_1759 = 0;
V outl_1760 = default;
V pin_1761 = default;
V SW_1762 = default;
V HW_1763 = default;
V BW_1764 = default;
V CF_1765 = default;
V CU_1766 = default;
WAL_1755 = ((V)("#6e4226"));
SAP_1756 = ((V)("#d9b07c"));
ST_1757 = ((V)("#232428"));
TY_1758 = 26.4;
YT_1759 = (TY_1758 + 4D);
outl_1760 = Fn((V _arrowThis1776, int _argc1767, V a_1773, V b_1774, V g_1775, V _a1772, V[] _rest1768) => {
return Call(rep_28, V.Undef, ((V)(32D)), FnTup((V _arrowThis1784, int _argc1777, V i_1783, V _a1780, V _a1781, V _a1782, V[] _rest1778) => {
double t_1785 = 0;
double c_1786 = 0;
double s_1787 = 0;
double w_1788 = 0;
t_1785 = (((ToNum(i_1783) / 32D) * 2D) * PI_17);
c_1786 = FdLibm.Cos(t_1785);
s_1787 = FdLibm.Sin(t_1785);
w_1788 = (1D + ((ToNum(g_1775) * ((0.05 * FdLibm.Sin(((5D * t_1785) + 1D))) + (0.03 * FdLibm.Sin(((9D * t_1785) + 2D))))) * System.Math.Abs(s_1787)));
return new Tup(((V)(((ToNum(a_1773) * Sign(c_1786)) * Pow(System.Math.Abs(c_1786), 0.32)))), ((V)((((ToNum(b_1774) * w_1788) * Sign(s_1787)) * Pow(System.Math.Abs(s_1787), 0.8)))));
return default;
}, 1, "", true));
}, 3, "", true);
pin_1761 = Fn((V _arrowThis1798, int _argc1789, V P_1795, V x_1796, V z_1797, V _a1794, V[] _rest1790) => {
V c_1799 = default;
c_1799 = (false ? V.True : V.False);
{
double i_1800 = 0;
double j_1801 = 0;
i_1800 = 0D;
j_1801 = (ToNum(GetC(P_1795, "length", ref _ic[169])) - 1D);
while (true) {
if (!(Lt(((V)(i_1800)), GetC(P_1795, "length", ref _ic[170])))) break;
V xi_1803 = default;
V zi_1804 = default;
V xj_1805 = default;
V zj_1806 = default;
{ V _t1807 = GetIdx(P_1795, i_1800);
{ V _t1808 = ListOf(_t1807);
{ V _t1809 = GetIdx(_t1808, 0D);
xi_1803 = _t1809; }
{ V _t1810 = GetIdx(_t1808, 1D);
zi_1804 = _t1810; }
} }
{ V _t1811 = GetIdx(P_1795, j_1801);
{ V _t1812 = ListOf(_t1811);
{ V _t1813 = GetIdx(_t1812, 0D);
xj_1805 = _t1813; }
{ V _t1814 = GetIdx(_t1812, 1D);
zj_1806 = _t1814; }
} }
if ((!SEq((Gt(zi_1804, z_1797) ? V.True : V.False), (Gt(zj_1806, z_1797) ? V.True : V.False)) && Lt(x_1796, Add(((V)((((ToNum(xj_1805) - ToNum(xi_1803)) * (ToNum(z_1797) - ToNum(zi_1804))) / (ToNum(zj_1806) - ToNum(zi_1804))))), xi_1803)))) {
c_1799 = (!(Truthy(c_1799)) ? V.True : V.False);
}
j_1801 = i_1800++;
}
}
return c_1799;
return default;
}, 3, "", true);
SW_1762 = Call(at_49, V.Undef, o_1751, Arr(((V)(40D)), ((V)((TY_1758 + 1.5))), ((V)(0D))), SAP_1756);
HW_1763 = (SW_1762 is var _t1823 && !Truthy(_t1823) ? _t1823 : InvokeC(o_1751, "find", ref _ic[173], Fn((V _arrowThis1822, int _argc1815, V S_1821, V _a1818, V _a1819, V _a1820, V[] _rest1816) => {
return ((SEq(GetC(S_1821, "col", ref _ic[171]), WAL_1755) && SEq(GetC(S_1821, "par", ref _ic[172]), SW_1762)) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(HW_1763)) {
V IN_1824 = default;
V G1_1825 = default;
V G2_1826 = default;
V KN_1827 = default;
V KR_1828 = default;
V CK_1829 = default;
V SH_1830 = default;
V knots_1831 = default;
V BT_1832 = default;
IN_1824 = Call(outl_1760, V.Undef, ((V)(54D)), ((V)(23.4)), ((V)(1.4)));
G1_1825 = Call(dec_44, V.Undef, ((V)("#3a1f0e")), NewObj(1).Put("op", ((V)(0.5))).V);
G2_1826 = Call(dec_44, V.Undef, ((V)("#a06a3c")), NewObj(1).Put("op", ((V)(0.45))).V);
KN_1827 = Call(dec_44, V.Undef, ((V)("#24120a")), NewObj(1).Put("op", ((V)(0.85))).V);
KR_1828 = Call(dec_44, V.Undef, ((V)("#4a2a14")), NewObj(1).Put("op", ((V)(0.6))).V);
CK_1829 = Call(dec_44, V.Undef, ((V)("#1c0f06")), NewObj(1).Put("op", ((V)(0.92))).V);
SH_1830 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.12))).V);
knots_1831 = Arr(Arr(((V)(18D)), ((V)(8D)), ((V)(1.6)), ((V)(1D))), Arr(((V)((-36D))), ((V)((-9D))), ((V)(1.1)), ((V)(0.7))));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis1840, int _argc1833, V k_1839, V _a1836, V _a1837, V _a1838, V[] _rest1834) => {
double z0_1841 = 0;
double ph_1842 = 0;
V D_1843 = default;
V cur_1844 = default;
V fl_1845 = default;
z0_1841 = (((-22D) + (ToNum(k_1839) * 3.4)) + (ToNum(Call(R_1753, V.Undef)) - 0.5));
ph_1842 = (ToNum(Call(R_1753, V.Undef)) * 6D);
D_1843 = (NumTruthy((ToNum(k_1839) % 2D)) ? G2_1826 : G1_1825);
cur_1844 = Arr();
fl_1845 = Fn((V _arrowThis1852, int _argc1846, V _a1848, V _a1849, V _a1850, V _a1851, V[] _rest1847) => {
if (GtN(GetC(cur_1844, "length", ref _ic[174]), 1D)) {
InvokeC(D_1843, "line", ref _ic[175], cur_1844, Y3_40, ((V)((NumTruthy((ToNum(k_1839) % 2D)) ? 0.3 : 0.4))), ((V)(1D)));
}
cur_1844 = Arr();
return default;
}, 0, "", true);
{
double i_1853 = 0;
i_1853 = 0D;
while (true) {
if (!((i_1853 <= 60D))) break;
double x_1855 = 0;
double z_1856 = 0;
x_1855 = ((-54D) + (i_1853 * 1.8));
z_1856 = ((z0_1841 + (1.6 * FdLibm.Sin(((x_1855 * 0.06) + ph_1842)))) + (0.7 * FdLibm.Sin(((x_1855 * 0.17) + (2D * ph_1842)))));
InvokeC(knots_1831, "forEach", ref _ic[176], Fn((V _arrowThis1870, int _argc1857, V _a1859, V _a1860, V _a1861, V _a1862, V[] _rest1858) => {
double d_1871 = 0;
double f_1872 = 0;
V kx_1865 = default;
V kz_1867 = default;
V a_1869 = default;
{ V _t1863 = ListOf(_a1859);
{ V _t1864 = GetIdx(_t1863, 0D);
kx_1865 = _t1864; }
{ V _t1866 = GetIdx(_t1863, 1D);
kz_1867 = _t1866; }
{ V _t1868 = GetIdx(_t1863, 2D);
a_1869 = _t1868; }
}
d_1871 = (z_1856 - ToNum(kz_1867));
f_1872 = FdLibm.Exp(((-((x_1855 - ToNum(kx_1865)) * (x_1855 - ToNum(kx_1865)))) / (30D * ToNum(a_1869))));
if ((System.Math.Abs(d_1871) < 7D)) {
z_1856 = (z_1856 + (((Sign(ToNum((((V)(d_1871)) is var _t1873 && Truthy(_t1873) ? _t1873 : ((V)(1D))))) * f_1872) * (7D - System.Math.Abs(d_1871))) * 0.6));
}
return default;
}, 1, "", true));
if (Truthy(Call(pin_1761, V.Undef, IN_1824, ((V)(x_1855)), ((V)(z_1856))))) {
InvokeC(cur_1844, "push", ref _ic[177], Arr(((V)(x_1855)), ((V)(YT_1759)), ((V)(z_1856))));
} else {
Call(fl_1845, V.Undef);
}
i_1853++;
}
}
Call(fl_1845, V.Undef);
return default;
}, 1, "", true));
InvokeC(knots_1831, "forEach", ref _ic[180], Fn((V _arrowThis1889, int _argc1874, V _a1876, V _a1877, V _a1878, V _a1879, V[] _rest1875) => {
V x_1882 = default;
V z_1884 = default;
V a_1886 = default;
V b_1888 = default;
{ V _t1880 = ListOf(_a1876);
{ V _t1881 = GetIdx(_t1880, 0D);
x_1882 = _t1881; }
{ V _t1883 = GetIdx(_t1880, 1D);
z_1884 = _t1883; }
{ V _t1885 = GetIdx(_t1880, 2D);
a_1886 = _t1885; }
{ V _t1887 = GetIdx(_t1880, 3D);
b_1888 = _t1887; }
}
Call(spot_46, V.Undef, KN_1827, Arr(x_1882, ((V)(YT_1759)), z_1884), Y3_40, a_1886, b_1888, ((V)(0.1)), ((V)(12D)));
InvokeC(Arr(((V)(1.7)), ((V)(2.5)), ((V)(3.4))), "forEach", ref _ic[179], Fn((V _arrowThis1897, int _argc1890, V k_1896, V _a1893, V _a1894, V _a1895, V[] _rest1891) => {
return InvokeC(KR_1828, "line", ref _ic[178], Call(wv_43, V.Undef, ((V)(22D)), FnTup((V _arrowThis1905, int _argc1898, V t_1904, V _a1901, V _a1902, V _a1903, V[] _rest1899) => {
return new Tup(Add(x_1882, ((V)(((FdLibm.Cos(((ToNum(t_1904) * 2D) * PI_17)) * ToNum(a_1886)) * ToNum(k_1896))))), ((V)(YT_1759)), Add(z_1884, ((V)((((FdLibm.Sin(((ToNum(t_1904) * 2D) * PI_17)) * ToNum(b_1888)) * ToNum(k_1896)) * 1.25)))));
}, 1, "", true)), Y3_40, ((V)(0.22)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(CK_1829, "line", ref _ic[181], Arr(Arr(((V)((-12D))), ((V)(YT_1759)), ((V)(23.6))), Arr(((V)((-12.6))), ((V)(YT_1759)), ((V)(20D))), Arr(((V)((-11.4))), ((V)(YT_1759)), ((V)(14D))), Arr(((V)((-12.2))), ((V)(YT_1759)), ((V)(9.6))), Arr(((V)((-11.6))), ((V)(YT_1759)), ((V)(6.6))), Arr(((V)((-12.6))), ((V)(YT_1759)), ((V)(3.4))), Arr(((V)((-13.6))), ((V)(YT_1759)), ((V)((-1.6)))), Arr(((V)((-14.2))), ((V)(YT_1759)), ((V)((-5D))))), Y3_40, ((V)(0.6)), ((V)(1D)));
InvokeC(SH_1830, "poly", ref _ic[182], Arr(Arr(((V)((-40D))), ((V)(YT_1759)), ((V)(18D))), Arr(((V)((-30D))), ((V)(YT_1759)), ((V)(18D))), Arr(((V)((-14D))), ((V)(YT_1759)), ((V)((-16D)))), Arr(((V)((-24D))), ((V)(YT_1759)), ((V)((-16D))))), Y3_40);
BT_1832 = InvokeC(o_1751, "filter", ref _ic[185], Fn((V _arrowThis1913, int _argc1906, V S_1912, V _a1909, V _a1910, V _a1911, V[] _rest1907) => {
return ((SEq(GetC(S_1912, "par", ref _ic[183]), HW_1763) && SEqS(GetC(S_1912, "col", ref _ic[184]), "#2e1a0c")) ? V.True : V.False);
}, 1, "", true));
InvokeC(BT_1832, "forEach", ref _ic[188], Fn((V _arrowThis1921, int _argc1914, V S_1920, V _a1917, V _a1918, V _a1919, V[] _rest1915) => {
return InvokeC(o_1751, "splice", ref _ic[187], InvokeC(o_1751, "indexOf", ref _ic[186], S_1920), ((V)(1D)));
}, 1, "", true));
Call(on_1752, V.Undef, HW_1763, Arr(G1_1825, G2_1826, KR_1828, KN_1827, SH_1830, CK_1829));
InvokeC(BT_1832, "forEach", ref _ic[190], Fn((V _arrowThis1929, int _argc1922, V S_1928, V _a1925, V _a1926, V _a1927, V[] _rest1923) => {
return InvokeC(o_1751, "push", ref _ic[189], S_1928);
}, 1, "", true));
}
if (Truthy(SW_1762)) {
V SR_1930 = default;
V SL_1931 = default;
V BKk_1932 = default;
V close_1933 = default;
SR_1930 = Call(dec_44, V.Undef, ((V)("#b8844e")), NewObj(1).Put("op", ((V)(0.6))).V);
SL_1931 = Call(dec_44, V.Undef, ((V)("#f2d4a4")), NewObj(1).Put("op", ((V)(0.6))).V);
BKk_1932 = Call(dec_44, V.Undef, ((V)("#4a2e18")), NewObj(1).Put("op", ((V)(0.7))).V);
close_1933 = Fn((V _arrowThis1941, int _argc1934, V P_1940, V _a1937, V _a1938, V _a1939, V[] _rest1935) => {
return InvokeC(P_1940, "concat", ref _ic[191], Arr(GetIdx(P_1940, 0D)));
}, 1, "", true);
InvokeC(SR_1930, "line", ref _ic[193], InvokeC(Call(close_1933, V.Undef, Call(outl_1760, V.Undef, ((V)(56D)), ((V)(26.3)), ((V)(1.2)))), "map", ref _ic[192], FnTup((V _arrowThis1953, int _argc1942, V _a1944, V _a1945, V _a1946, V _a1947, V[] _rest1943) => {
V x_1950 = default;
V z_1952 = default;
{ V _t1948 = ListOf(_a1944);
{ V _t1949 = GetIdx(_t1948, 0D);
x_1950 = _t1949; }
{ V _t1951 = GetIdx(_t1948, 1D);
z_1952 = _t1951; }
}
return new Tup(x_1950, ((V)((TY_1758 + 3D))), z_1952);
}, 1, "", true)), Y3_40, ((V)(0.3)));
InvokeC(SL_1931, "line", ref _ic[195], InvokeC(Call(close_1933, V.Undef, Call(outl_1760, V.Undef, ((V)(56.6)), ((V)(27.3)), ((V)(1.1)))), "map", ref _ic[194], FnTup((V _arrowThis1965, int _argc1954, V _a1956, V _a1957, V _a1958, V _a1959, V[] _rest1955) => {
V x_1962 = default;
V z_1964 = default;
{ V _t1960 = ListOf(_a1956);
{ V _t1961 = GetIdx(_t1960, 0D);
x_1962 = _t1961; }
{ V _t1963 = GetIdx(_t1960, 1D);
z_1964 = _t1963; }
}
return new Tup(x_1962, ((V)((TY_1758 + 3D))), z_1964);
}, 1, "", true)), Y3_40, ((V)(0.22)));
InvokeC(Call(outl_1760, V.Undef, ((V)(56.7)), ((V)(27.4)), ((V)(1.1))), "forEach", ref _ic[196], Fn((V _arrowThis1978, int _argc1966, V _a1968, V i_1972, V _a1970, V _a1971, V[] _rest1967) => {
V x_1975 = default;
V z_1977 = default;
{ V _t1973 = ListOf(_a1968);
{ V _t1974 = GetIdx(_t1973, 0D);
x_1975 = _t1974; }
{ V _t1976 = GetIdx(_t1973, 1D);
z_1977 = _t1976; }
}
if (((ToNum(i_1972) % 3D) == 0D)) {
Call(spot_46, V.Undef, BKk_1932, Arr(x_1975, ((V)((TY_1758 + 3D))), z_1977), Y3_40, ((V)((0.6 + (ToNum(Call(R_1753, V.Undef)) * 0.6)))), ((V)(0.3)), ((V)((FdLibm.Atan2(ToNum(z_1977), ToNum(x_1975)) + (PI_17 / 2D)))), ((V)(6D)));
}
return default;
}, 2, "", true));
Call(on_1752, V.Undef, SW_1762, Arr(SR_1930, SL_1931, BKk_1932));
}
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _ic[200], Fn((V _arrowThis1986, int _argc1979, V x_1985, V _a1982, V _a1983, V _a1984, V[] _rest1980) => {
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[199], Fn((V _arrowThis1994, int _argc1987, V sz_1993, V _a1990, V _a1991, V _a1992, V[] _rest1988) => {
V L_1995 = default;
V HL_1996 = default;
L_1995 = Call(at_49, V.Undef, o_1751, Arr(x_1985, ((V)(12D)), ((V)((ToNum(sz_1993) * 20D)))), ST_1757);
if (!(Truthy(L_1995))) {
return default;
}
HL_1996 = Call(dec_44, V.Undef, ((V)("#5a5c62")), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(InvokeC(HL_1996, "line", ref _ic[197], Arr(Arr(((V)((ToNum(x_1985) - 0.8))), ((V)(3D)), ((V)(((ToNum(sz_1993) * 20D) + 1.5)))), Arr(((V)((ToNum(x_1985) - 0.8))), ((V)((TY_1758 - 3D))), ((V)(((ToNum(sz_1993) * 20D) + 1.5))))), Z3_41, ((V)(0.3))), "line", ref _ic[198], Arr(Arr(Add(x_1985, ((V)(1.5))), ((V)(3D)), ((V)(((ToNum(sz_1993) * 20D) - 0.8)))), Arr(Add(x_1985, ((V)(1.5))), ((V)((TY_1758 - 3D))), ((V)(((ToNum(sz_1993) * 20D) - 0.8))))), X3_39, ((V)(0.25)));
Call(on_1752, V.Undef, L_1995, Arr(HL_1996));
return default;
}, 1, "", true));
}, 1, "", true));
BW_1764 = Call(at_49, V.Undef, o_1751, Arr(((V)(33D)), ((V)((TY_1758 + 6D))), ((V)((-4D)))), ((V)("#8a5a34")));
if (Truthy(BW_1764)) {
V L1_1997 = default;
V L2_1998 = default;
L1_1997 = Call(dec_44, V.Undef, ((V)("#a87448")), NewObj(1).Put("op", ((V)(0.7))).V);
L2_1998 = Call(dec_44, V.Undef, ((V)("#5e3a1e")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(ringC_52, V.Undef, L1_1997, ((V)(26D)), ((V)((-4D))), ((V)(8.5)), ((V)((TY_1758 + 6.2))), ((V)(0.35)), ((V)(36D)));
Call(ringC_52, V.Undef, L2_1998, ((V)(26D)), ((V)((-4D))), ((V)(8.95)), ((V)((TY_1758 + 7.6))), ((V)(0.3)), ((V)(36D)));
Call(ringC_52, V.Undef, L1_1997, ((V)(26D)), ((V)((-4D))), ((V)(7.4)), ((V)((TY_1758 + 5D))), ((V)(0.25)), ((V)(36D)));
Call(on_1752, V.Undef, BW_1764, Arr(L2_1998, L1_1997));
}
InvokeC(Arr(Arr(((V)("#5f9a4a")), ((V)(23D)), ((V)((-5D)))), Arr(((V)("#7fb25a")), ((V)(26D)), ((V)((-2.4)))), Arr(((V)("#4f8a3e")), ((V)(29D)), ((V)((-5D))))), "forEach", ref _ic[201], Fn((V _arrowThis2012, int _argc1999, V _a2001, V _a2002, V _a2003, V _a2004, V[] _rest2000) => {
V M_2013 = default;
V c_2014 = default;
V D1_2015 = default;
V D2_2016 = default;
V col_2007 = default;
V x_2009 = default;
V z_2011 = default;
{ V _t2005 = ListOf(_a2001);
{ V _t2006 = GetIdx(_t2005, 0D);
col_2007 = _t2006; }
{ V _t2008 = GetIdx(_t2005, 1D);
x_2009 = _t2008; }
{ V _t2010 = GetIdx(_t2005, 2D);
z_2011 = _t2010; }
}
M_2013 = Call(at_49, V.Undef, o_1751, Arr(x_2009, ((V)((TY_1758 + 10.4))), z_2011), col_2007);
if (!(Truthy(M_2013))) {
return default;
}
c_2014 = Arr(x_2009, ((V)((TY_1758 + 10.4))), z_2011);
D1_2015 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_2007, ((V)(0.7))), NewObj(1).Put("op", ((V)(0.7))).V);
D2_2016 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_2007, ((V)(1.3))), NewObj(1).Put("op", ((V)(0.7))).V);
Call(rep_28, V.Undef, ((V)(22D)), Fn((V _arrowThis2024, int _argc2017, V j_2023, V _a2020, V _a2021, V _a2022, V[] _rest2018) => {
double a_2025 = 0;
double b_2026 = 0;
V n_2027 = default;
a_2025 = ((ToNum(Call(R_1753, V.Undef)) * 2D) * PI_17);
b_2026 = ((ToNum(Call(R_1753, V.Undef)) - 0.2) * 1.3);
n_2027 = Arr(((V)((FdLibm.Cos(a_2025) * FdLibm.Cos(b_2026)))), ((V)(FdLibm.Sin(b_2026))), ((V)((FdLibm.Sin(a_2025) * FdLibm.Cos(b_2026)))));
Call(spot_46, V.Undef, (NumTruthy((ToNum(j_2023) % 2D)) ? D1_2015 : D2_2016), Call(add_34, V.Undef, c_2014, Call(mul_36, V.Undef, n_2027, ((V)(3.02)))), n_2027, ((V)(0.3)), ((V)(0.3)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(on_1752, V.Undef, M_2013, Arr(D1_2015, D2_2016));
return default;
}, 1, "", true));
CF_1765 = Call(at_49, V.Undef, o_1751, Arr(((V)((-30D))), ((V)((TY_1758 + 9.85))), ((V)((-6D)))), ((V)("#5a3418")));
CU_1766 = Call(at_49, V.Undef, o_1751, Arr(((V)((-27.5))), ((V)((TY_1758 + 6D))), ((V)((-6D)))), ((V)("#f2efe8")));
if (Truthy(CF_1765)) {
V LA_2028 = default;
LA_2028 = Call(dec_44, V.Undef, ((V)("#e8d2b0")));
InvokeC(LA_2028, "poly", ref _ic[202], Arr(Arr(((V)((-30D))), ((V)((TY_1758 + 10D))), ((V)((-4.6)))), Arr(((V)((-31.3))), ((V)((TY_1758 + 10D))), ((V)((-6D)))), Arr(((V)((-31.2))), ((V)((TY_1758 + 10D))), ((V)((-7D)))), Arr(((V)((-30.5))), ((V)((TY_1758 + 10D))), ((V)((-7.4)))), Arr(((V)((-30D))), ((V)((TY_1758 + 10D))), ((V)((-6.8)))), Arr(((V)((-29.5))), ((V)((TY_1758 + 10D))), ((V)((-7.4)))), Arr(((V)((-28.8))), ((V)((TY_1758 + 10D))), ((V)((-7D)))), Arr(((V)((-28.7))), ((V)((TY_1758 + 10D))), ((V)((-6D))))), Y3_40);
Call(on_1752, V.Undef, CF_1765, Arr(LA_2028));
}
if (Truthy(CU_1766)) {
Call(on_1752, V.Undef, CU_1766, Call(pipe_23, V.Undef, Arr(Arr(((V)((-27.1))), ((V)((TY_1758 + 8.4))), ((V)((-6D)))), Arr(((V)((-25.2))), ((V)((TY_1758 + 8D))), ((V)((-6D)))), Arr(((V)((-25.2))), ((V)((TY_1758 + 5.8))), ((V)((-6D)))), Arr(((V)((-27.1))), ((V)((TY_1758 + 5.4))), ((V)((-6D))))), ((V)(0.5)), ((V)("#f2efe8")), NewObj(2).Put("mat", ((V)("cer"))).Put("n", ((V)(5D))).V));
}
if (Truthy(HW_1763)) {
V BKs_2029 = default;
V T_2030 = default;
Call(on_1752, V.Undef, HW_1763, Arr(Call(rod_22, V.Undef, Arr(((V)((-24D))), ((V)((YT_1759 + 0.3))), ((V)((-2.6)))), Arr(((V)((-20D))), ((V)((YT_1759 + 0.3))), ((V)(1.8))), ((V)(0.25)), CH_19, Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), Call(ball_13, V.Undef, ((V)((-24.6))), ((V)(YT_1759)), ((V)((-3.4))), ((V)(1D)), CH_19, NewObj(6).Put("sx", ((V)(0.7))).Put("sy", ((V)(0.3))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("mat", ((V)("metal"))).Put("yaw", ((V)(0.8))).V)));
BKs_2029 = Call(book_33, V.Undef, ((V)((-4D))), ((V)(YT_1759)), ((V)((-12D))), ((V)(18D)), ((V)(2.4)), ((V)(13D)), ((V)("#3f6a5a")), ((V)(0.25)));
Set(GetIdx(BKs_2029, 0D), "par", HW_1763);
InvokeC(o_1751, "push", ref _ic[203], GetIdx(BKs_2029, 0D), GetIdx(BKs_2029, 1D));
T_2030 = Call(dec_44, V.Undef, ((V)("#e2b14a")), NewObj(1).Put("op", ((V)(0.9))).V);
InvokeC(T_2030, "poly", ref _ic[204], Call(rrect_47, V.Undef, ((V)((-4D))), ((V)((YT_1759 + 2.4))), ((V)((-12D))), ((V)(10D)), ((V)(1D)), ((V)(0.25)), ((V)(0D)), ((V)(2D))), Y3_40);
Call(Call(glue_31, V.Undef, o_1751), V.Undef, GetIdx(BKs_2029, 0D), Arr(T_2030));
}
return default;
}, 3, "", true), NewObj(1).Put("fx", V.Undef).V));
Set(N_16, "drum24", Call(ext_50, V.Undef, ((V)("drum22")), Fn((V _arrowThis2040, int _argc2031, V o_2037, V on_2038, V R_2039, V _a2036, V[] _rest2032) => {
V TV_2041 = default;
V BZ_2042 = default;
V T_2043 = default;
V B_2044 = default;
V BW_2045 = default;
V BK_2046 = default;
TV_2041 = ((V)("#eadcc2"));
BZ_2042 = ((V)("#4e3e32"));
T_2043 = Call(at_49, V.Undef, o_2037, Arr(((V)(16D)), ((V)(15D)), ((V)((-6D)))), TV_2041);
if (Truthy(T_2043)) {
double cx_2047 = 0;
double cz_2048 = 0;
double r_2049 = 0;
V P_2050 = default;
V S1_2051 = default;
V S2_2052 = default;
V PO_2053 = default;
V TVn_2054 = default;
V BV_2055 = default;
cx_2047 = (-12D);
cz_2048 = (-6D);
r_2049 = 30.02;
P_2050 = FnTup((V _arrowThis2064, int _argc2056, V a_2062, V y_2063, V _a2060, V _a2061, V[] _rest2057) => {
return new Tup(((V)((cx_2047 + (FdLibm.Cos(ToNum(a_2062)) * r_2049)))), y_2063, ((V)((cz_2048 + (FdLibm.Sin(ToNum(a_2062)) * r_2049)))));
}, 2, "", true);
S1_2051 = Call(dec_44, V.Undef, ((V)("#c2aa80")), NewObj(1).Put("op", ((V)(0.6))).V);
S2_2052 = Call(dec_44, V.Undef, ((V)("#fbf3e4")), NewObj(1).Put("op", ((V)(0.65))).V);
PO_2053 = Call(dec_44, V.Undef, ((V)("#a89070")), NewObj(1).Put("op", ((V)(0.75))).V);
Call(rep_28, V.Undef, ((V)(13D)), Fn((V _arrowThis2072, int _argc2065, V k_2071, V _a2068, V _a2069, V _a2070, V[] _rest2066) => {
double y0_2073 = 0;
double ph_2074 = 0;
V D_2075 = default;
double w_2076 = 0;
double a_2077 = 0;
double end_2078 = 0;
y0_2073 = ((1.8 + (ToNum(k_2071) * 2.15)) + ((ToNum(Call(R_2039, V.Undef)) - 0.5) * 0.6));
ph_2074 = (ToNum(Call(R_2039, V.Undef)) * 6D);
D_2075 = (((ToNum(k_2071) % 3D) == 1D) ? S2_2052 : S1_2051);
w_2076 = (((ToNum(k_2071) % 3D) == 1D) ? 0.32 : (0.2 + (ToNum(Call(R_2039, V.Undef)) * 0.22)));
a_2077 = ((ToNum(Call(R_2039, V.Undef)) * 2D) * PI_17);
end_2078 = (a_2077 + (2D * PI_17));
while ((a_2077 < (end_2078 - 0.3))) {
double len_2079 = 0;
V A_2080 = default;
len_2079 = Min((end_2078 - a_2077), (0.5 + (ToNum(Call(R_2039, V.Undef)) * 1.6)));
A_2080 = Call(wv_43, V.Undef, ((V)(Max(3D, System.Math.Ceiling((len_2079 * 10D))))), Fn((V _arrowThis2088, int _argc2081, V t_2087, V _a2084, V _a2085, V _a2086, V[] _rest2082) => {
return ((V)((a_2077 + (len_2079 * ToNum(t_2087)))));
}, 1, "", true));
InvokeC(D_2075, "line", ref _ic[207], InvokeC(A_2080, "map", ref _ic[205], FnTup((V _arrowThis2096, int _argc2089, V q_2095, V _a2092, V _a2093, V _a2094, V[] _rest2090) => {
return CallT(P_2050, V.Undef, q_2095, ((V)(((y0_2073 + (0.35 * FdLibm.Sin(((ToNum(q_2095) * 3D) + ph_2074)))) + (0.2 * FdLibm.Sin(((ToNum(q_2095) * 11D) + ph_2074)))))));
}, 1, "", true)), InvokeC(A_2080, "map", ref _ic[206], cN_42), ((V)(w_2076)), ((V)(1D)));
a_2077 = (a_2077 + ((len_2079 + 0.15) + (ToNum(Call(R_2039, V.Undef)) * 0.5)));
}
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(80D)), Fn((V _arrowThis2103, int _argc2097, V _a2099, V _a2100, V _a2101, V _a2102, V[] _rest2098) => {
double a_2104 = 0;
double y_2105 = 0;
a_2104 = ((ToNum(Call(R_2039, V.Undef)) * 2D) * PI_17);
y_2105 = (1D + (ToNum(Call(R_2039, V.Undef)) * 28D));
Call(spot_46, V.Undef, PO_2053, Call(P_2050, V.Undef, ((V)(a_2104)), ((V)(y_2105))), Call(cN_42, V.Undef, ((V)(a_2104))), ((V)((0.25 + (ToNum(Call(R_2039, V.Undef)) * 0.7)))), ((V)((0.12 + (ToNum(Call(R_2039, V.Undef)) * 0.18)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
TVn_2054 = Call(dec_44, V.Undef, ((V)("#cdb894")), NewObj(1).Put("op", ((V)(0.55))).V);
BV_2055 = Call(dec_44, V.Undef, ((V)("#fff8ec")), NewObj(1).Put("op", ((V)(0.7))).V);
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2113, int _argc2106, V k_2112, V _a2109, V _a2110, V _a2111, V[] _rest2107) => {
double z0_2114 = 0;
double ph_2115 = 0;
V L_2116 = default;
z0_2114 = (((-26D) + (ToNum(k_2112) * 9D)) + (ToNum(Call(R_2039, V.Undef)) * 3D));
ph_2115 = (ToNum(Call(R_2039, V.Undef)) * 6D);
L_2116 = InvokeC(Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis2132, int _argc2125, V t_2131, V _a2128, V _a2129, V _a2130, V[] _rest2126) => {
return new Tup(((V)(((cx_2047 - 28D) + (56D * ToNum(t_2131))))), ((V)(30D)), ((V)(((cz_2048 + z0_2114) + (1.6 * FdLibm.Sin(((ToNum(t_2131) * 6D) + ph_2115)))))));
}, 1, "", true)), "filter", ref _ic[208], Fn((V _arrowThis2124, int _argc2117, V p_2123, V _a2120, V _a2121, V _a2122, V[] _rest2118) => {
return ((Hypot((ToNum(GetIdx(p_2123, 0D)) - cx_2047), (ToNum(GetIdx(p_2123, 2D)) - cz_2048)) < 28.5) ? V.True : V.False);
}, 1, "", true));
if (GtN(GetC(L_2116, "length", ref _ic[209]), 1D)) {
InvokeC(TVn_2054, "line", ref _ic[210], L_2116, Y3_40, ((V)(0.3)), ((V)(1D)));
}
return default;
}, 1, "", true));
Call(ringY_51, V.Undef, BV_2055, ((V)(cx_2047)), ((V)(cz_2048)), ((V)(29.4)), ((V)(30D)), ((V)(0.5)), ((V)(56D)));
Call(on_2038, V.Undef, T_2043, Arr(S1_2051, S2_2052, PO_2053, TVn_2054, BV_2055));
}
B_2044 = Call(at_49, V.Undef, o_2037, Arr(((V)(48D)), ((V)(10D)), ((V)(16D))), BZ_2042);
if (Truthy(B_2044)) {
V BL_2133 = default;
V BD_2134 = default;
V TR_2135 = default;
BL_2133 = Call(dec_44, V.Undef, ((V)("#6e5a48")), NewObj(1).Put("op", ((V)(0.5))).V);
BD_2134 = Call(dec_44, V.Undef, ((V)("#2e241e")), NewObj(1).Put("op", ((V)(0.35))).V);
TR_2135 = Call(dec_44, V.Undef, ((V)("#7a6654")), NewObj(1).Put("op", ((V)(0.45))).V);
Call(rep_28, V.Undef, ((V)(80D)), Fn((V _arrowThis2143, int _argc2136, V i_2142, V _a2139, V _a2140, V _a2141, V[] _rest2137) => {
double a_2144 = 0;
double y0_2145 = 0;
double y1_2146 = 0;
a_2144 = ((((ToNum(i_2142) / 80D) * 2D) * PI_17) + (ToNum(Call(R_2039, V.Undef)) * 0.03));
y0_2145 = (0.4 + (ToNum(Call(R_2039, V.Undef)) * 3D));
y1_2146 = (19.8 - (ToNum(Call(R_2039, V.Undef)) * 4D));
InvokeC(BL_2133, "line", ref _ic[211], Arr(Arr(((V)((32D + (FdLibm.Cos(a_2144) * 17.02)))), ((V)(y0_2145)), ((V)((16D + (FdLibm.Sin(a_2144) * 17.02))))), Arr(((V)((32D + (FdLibm.Cos(a_2144) * 17.02)))), ((V)(y1_2146)), ((V)((16D + (FdLibm.Sin(a_2144) * 17.02)))))), Call(cN_42, V.Undef, ((V)(a_2144))), ((V)((0.14 + (ToNum(Call(R_2039, V.Undef)) * 0.12)))));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis2153, int _argc2147, V _a2149, V _a2150, V _a2151, V _a2152, V[] _rest2148) => {
double a_2154 = 0;
double y_2155 = 0;
a_2154 = ((ToNum(Call(R_2039, V.Undef)) * 2D) * PI_17);
y_2155 = (2D + (ToNum(Call(R_2039, V.Undef)) * 16D));
Call(spot_46, V.Undef, BD_2134, Arr(((V)((32D + (FdLibm.Cos(a_2154) * 17.03)))), ((V)(y_2155)), ((V)((16D + (FdLibm.Sin(a_2154) * 17.03))))), Call(cN_42, V.Undef, ((V)(a_2154))), ((V)((1.2 + (ToNum(Call(R_2039, V.Undef)) * 2.4)))), ((V)((0.8 + (ToNum(Call(R_2039, V.Undef)) * 1.6)))), ((V)(0D)));
return default;
}, 0, "", true));
InvokeC(Arr(((V)(8D)), ((V)(9.6)), ((V)(11.2)), ((V)(12.8)), ((V)(14.4)), ((V)(15.8))), "forEach", ref _ic[212], Fn((V _arrowThis2163, int _argc2156, V rr_2162, V _a2159, V _a2160, V _a2161, V[] _rest2157) => {
return Call(ringY_51, V.Undef, TR_2135, ((V)(32D)), ((V)(16D)), rr_2162, ((V)(21D)), ((V)(0.18)), ((V)(40D)));
}, 1, "", true));
Call(on_2038, V.Undef, B_2044, Arr(BL_2133, BD_2134, TR_2135));
}
BW_2045 = Call(at_49, V.Undef, o_2037, Arr(((V)((32D + 6D))), ((V)(23D)), ((V)(16D))), ((V)("#f2efe8")));
if (Truthy(BW_2045)) {
Call(on_2038, V.Undef, BW_2045, Arr(Call(ball_13, V.Undef, ((V)(30.4)), ((V)(25D)), ((V)(15.2)), ((V)(2D)), ((V)("#6b6e70")), NewObj(3).Put("sy", ((V)(0.5))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V), Call(ball_13, V.Undef, ((V)(33.6)), ((V)(25D)), ((V)(17.4)), ((V)(1.6)), ((V)("#a29484")), NewObj(3).Put("sy", ((V)(0.5))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V), Call(ball_13, V.Undef, ((V)(33.8)), ((V)(25D)), ((V)(13.4)), ((V)(1.3)), ((V)("#3e4144")), NewObj(3).Put("sy", ((V)(0.55))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)));
}
BK_2046 = Call(at_49, V.Undef, o_2037, Arr(((V)((-28D))), ((V)(31.3)), ((V)(4D))), ((V)("#2f4f5a")));
if (Truthy(BK_2046)) {
V E_2164 = default;
E_2164 = Call(dec_44, V.Undef, ((V)("#e2b14a")), NewObj(1).Put("op", ((V)(0.9))).V);
InvokeC(InvokeC(E_2164, "poly", ref _ic[213], Call(rrect_47, V.Undef, ((V)((-28D))), ((V)(32.6)), ((V)(4D)), ((V)(12D)), ((V)(1D)), ((V)(0.2)), ((V)(0D)), ((V)((-3D)))), Y3_40), "poly", ref _ic[214], Call(rrect_47, V.Undef, ((V)((-28D))), ((V)(32.6)), ((V)(4D)), ((V)(7D)), ((V)(0.6)), ((V)(0.2)), ((V)(0D)), ((V)((-1.2)))), Y3_40);
Call(on_2038, V.Undef, BK_2046, Arr(E_2164));
}
return default;
}, 3, "", true)));
Set(N_16, "crate24", Call(ext_50, V.Undef, ((V)("crate22")), Fn((V _arrowThis2174, int _argc2165, V o_2171, V on_2172, V R_2173, V _a2170, V[] _rest2166) => {
V RED_2175 = default;
double W_2176 = 0;
double H_2177 = 0;
double Dp_2178 = 0;
double zf_2179 = 0;
double xf_2180 = 0;
V C_2181 = default;
V CU_2182 = default;
V PH_2183 = default;
V CB_2184 = default;
RED_2175 = ((V)("#d9363b"));
W_2176 = 34D;
H_2177 = 30D;
Dp_2178 = 30D;
zf_2179 = (Dp_2178 / 2D);
xf_2180 = (W_2176 / 2D);
C_2181 = Call(at_49, V.Undef, o_2171, Arr(((V)(0D)), ((V)(15D)), ((V)(0D))), RED_2175);
if (Truthy(C_2181)) {
V LT_2185 = default;
V DK_2186 = default;
V SC_2187 = default;
V XZ_2188 = default;
V LB_2189 = default;
V LC_2190 = default;
LT_2185 = Call(dec_44, V.Undef, ((V)("#f2777a")), NewObj(1).Put("op", ((V)(0.9))).V);
DK_2186 = Call(dec_44, V.Undef, ((V)("#6e1216")), NewObj(1).Put("op", ((V)(0.6))).V);
SC_2187 = Call(dec_44, V.Undef, ((V)("#f6e6e0")), NewObj(1).Put("op", ((V)(0.35))).V);
XZ_2188 = Call(mul_36, V.Undef, X3_39, ((V)(1D)));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis2198, int _argc2191, V i_2197, V _a2194, V _a2195, V _a2196, V[] _rest2192) => {
return Call(rep_28, V.Undef, ((V)(2D)), Fn((V _arrowThis2206, int _argc2199, V j_2205, V _a2202, V _a2203, V _a2204, V[] _rest2200) => {
double x_2207 = 0;
double y_2208 = 0;
x_2207 = ((-10D) + (ToNum(i_2197) * 10D));
y_2208 = (6D + (ToNum(j_2205) * 10D));
InvokeC(LT_2185, "line", ref _ic[215], Arr(Arr(((V)((x_2207 - 3D))), ((V)((y_2208 + 0.25))), ((V)((zf_2179 + 0.25)))), Arr(((V)((x_2207 + 3D))), ((V)((y_2208 + 0.25))), ((V)((zf_2179 + 0.25))))), Z3_41, ((V)(0.5)));
InvokeC(InvokeC(DK_2186, "line", ref _ic[216], Arr(Arr(((V)((x_2207 - 3D))), ((V)((y_2208 + 6.75))), ((V)((zf_2179 + 0.25)))), Arr(((V)((x_2207 + 3D))), ((V)((y_2208 + 6.75))), ((V)((zf_2179 + 0.25))))), Z3_41, ((V)(0.5))), "line", ref _ic[217], Arr(Arr(((V)((x_2207 - 3.25))), ((V)((y_2208 + 1D))), ((V)((zf_2179 + 0.25)))), Arr(((V)((x_2207 - 3.25))), ((V)((y_2208 + 6.5))), ((V)((zf_2179 + 0.25))))), Z3_41, ((V)(0.4)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis2216, int _argc2209, V i_2215, V _a2212, V _a2213, V _a2214, V[] _rest2210) => {
return Call(rep_28, V.Undef, ((V)(2D)), Fn((V _arrowThis2224, int _argc2217, V j_2223, V _a2220, V _a2221, V _a2222, V[] _rest2218) => {
double z_2225 = 0;
double y_2226 = 0;
z_2225 = ((-9D) + (ToNum(i_2215) * 9D));
y_2226 = (6D + (ToNum(j_2223) * 10D));
InvokeC(LT_2185, "line", ref _ic[218], Arr(Arr(((V)((xf_2180 + 0.25))), ((V)((y_2226 + 0.25))), ((V)((z_2225 - 2.7)))), Arr(((V)((xf_2180 + 0.25))), ((V)((y_2226 + 0.25))), ((V)((z_2225 + 2.7))))), XZ_2188, ((V)(0.5)));
InvokeC(DK_2186, "line", ref _ic[219], Arr(Arr(((V)((xf_2180 + 0.25))), ((V)((y_2226 + 6.75))), ((V)((z_2225 - 2.7)))), Arr(((V)((xf_2180 + 0.25))), ((V)((y_2226 + 6.75))), ((V)((z_2225 + 2.7))))), XZ_2188, ((V)(0.5)));
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _ic[224], Fn((V _arrowThis2234, int _argc2227, V s_2233, V _a2230, V _a2231, V _a2232, V[] _rest2228) => {
InvokeC(LT_2185, "line", ref _ic[220], Arr(Arr(((V)((ToNum(s_2233) * (xf_2180 - 2.2)))), ((V)(1.5)), ((V)(zf_2179))), Arr(((V)((ToNum(s_2233) * (xf_2180 - 2.2)))), ((V)((H_2177 - 2D))), ((V)(zf_2179)))), Z3_41, ((V)(0.5)));
InvokeC(DK_2186, "line", ref _ic[221], Arr(Arr(((V)((ToNum(s_2233) * (xf_2180 - 3.1)))), ((V)(1.5)), ((V)(zf_2179))), Arr(((V)((ToNum(s_2233) * (xf_2180 - 3.1)))), ((V)((H_2177 - 2D))), ((V)(zf_2179)))), Z3_41, ((V)(0.35)));
InvokeC(LT_2185, "line", ref _ic[222], Arr(Arr(((V)(xf_2180)), ((V)(1.5)), ((V)((ToNum(s_2233) * (zf_2179 - 2.2))))), Arr(((V)(xf_2180)), ((V)((H_2177 - 2D))), ((V)((ToNum(s_2233) * (zf_2179 - 2.2)))))), XZ_2188, ((V)(0.5)));
InvokeC(DK_2186, "line", ref _ic[223], Arr(Arr(((V)(xf_2180)), ((V)(1.5)), ((V)((ToNum(s_2233) * (zf_2179 - 3.1))))), Arr(((V)(xf_2180)), ((V)((H_2177 - 2D))), ((V)((ToNum(s_2233) * (zf_2179 - 3.1)))))), XZ_2188, ((V)(0.35)));
return default;
}, 1, "", true));
InvokeC(InvokeC(LT_2185, "line", ref _ic[225], Arr(Arr(((V)(((-xf_2180) + 2.4))), ((V)((H_2177 - 1.1))), ((V)(zf_2179))), Arr(((V)((xf_2180 - 2.4))), ((V)((H_2177 - 1.1))), ((V)(zf_2179)))), Z3_41, ((V)(0.5))), "line", ref _ic[226], Arr(Arr(((V)(xf_2180)), ((V)((H_2177 - 1.1))), ((V)(((-zf_2179) + 2.4)))), Arr(((V)(xf_2180)), ((V)((H_2177 - 1.1))), ((V)((zf_2179 - 2.4))))), XZ_2188, ((V)(0.5)));
InvokeC(InvokeC(InvokeC(DK_2186, "line", ref _ic[227], Arr(Arr(((V)(((-xf_2180) + 2.4))), ((V)((H_2177 - 2.2))), ((V)(zf_2179))), Arr(((V)((xf_2180 - 2.4))), ((V)((H_2177 - 2.2))), ((V)(zf_2179)))), Z3_41, ((V)(0.35))), "line", ref _ic[228], Arr(Arr(((V)(((-xf_2180) + 2.4))), ((V)(1.3)), ((V)(zf_2179))), Arr(((V)((xf_2180 - 2.4))), ((V)(1.3)), ((V)(zf_2179)))), Z3_41, ((V)(0.5))), "line", ref _ic[229], Arr(Arr(((V)(xf_2180)), ((V)(1.3)), ((V)(((-zf_2179) + 2.4)))), Arr(((V)(xf_2180)), ((V)(1.3)), ((V)((zf_2179 - 2.4))))), XZ_2188, ((V)(0.5)));
Call(rep_28, V.Undef, ((V)(10D)), Fn((V _arrowThis2241, int _argc2235, V _a2237, V _a2238, V _a2239, V _a2240, V[] _rest2236) => {
double x_2242 = 0;
double y_2243 = 0;
double a_2244 = 0;
double L_2245 = 0;
x_2242 = ((ToNum(Call(R_2173, V.Undef)) - 0.5) * 28D);
y_2243 = (2D + (ToNum(Call(R_2173, V.Undef)) * 26D));
a_2244 = ((ToNum(Call(R_2173, V.Undef)) - 0.5) * 0.8);
L_2245 = (1D + (ToNum(Call(R_2173, V.Undef)) * 3D));
InvokeC(SC_2187, "line", ref _ic[230], Arr(Arr(((V)(x_2242)), ((V)(y_2243)), ((V)((zf_2179 + 0.1)))), Arr(((V)((x_2242 + (FdLibm.Cos(a_2244) * L_2245)))), ((V)((y_2243 + (FdLibm.Sin(a_2244) * L_2245)))), ((V)((zf_2179 + 0.1))))), Z3_41, ((V)(0.2)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis2252, int _argc2246, V _a2248, V _a2249, V _a2250, V _a2251, V[] _rest2247) => {
double z_2253 = 0;
double y_2254 = 0;
double a_2255 = 0;
double L_2256 = 0;
z_2253 = ((ToNum(Call(R_2173, V.Undef)) - 0.5) * 26D);
y_2254 = (2D + (ToNum(Call(R_2173, V.Undef)) * 26D));
a_2255 = ((ToNum(Call(R_2173, V.Undef)) - 0.5) * 0.8);
L_2256 = (1D + (ToNum(Call(R_2173, V.Undef)) * 3D));
InvokeC(SC_2187, "line", ref _ic[231], Arr(Arr(((V)((xf_2180 + 0.1))), ((V)(y_2254)), ((V)(z_2253))), Arr(((V)((xf_2180 + 0.1))), ((V)((y_2254 + (FdLibm.Sin(a_2255) * L_2256)))), ((V)((z_2253 + (FdLibm.Cos(a_2255) * L_2256)))))), XZ_2188, ((V)(0.2)));
return default;
}, 0, "", true));
LB_2189 = Call(dec_44, V.Undef, ((V)("#f4f0e6")));
LC_2190 = Call(dec_44, V.Undef, ((V)("#2a2d34")));
InvokeC(LB_2189, "poly", ref _ic[232], Arr(Arr(((V)((xf_2180 + 0.3))), ((V)(13.3)), ((V)((-5D)))), Arr(((V)((xf_2180 + 0.3))), ((V)(13.3)), ((V)(5D))), Arr(((V)((xf_2180 + 0.3))), ((V)(15.7)), ((V)(5D))), Arr(((V)((xf_2180 + 0.3))), ((V)(15.7)), ((V)((-5D))))), XZ_2188);
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis2264, int _argc2257, V i_2263, V _a2260, V _a2261, V _a2262, V[] _rest2258) => {
return InvokeC(LC_2190, "line", ref _ic[233], Arr(Arr(((V)((xf_2180 + 0.3))), ((V)(13.7)), ((V)(((-1D) + (ToNum(i_2263) * 0.45))))), Arr(((V)((xf_2180 + 0.3))), ((V)(15.3)), ((V)(((-1D) + (ToNum(i_2263) * 0.45)))))), XZ_2188, ((V)((NumTruthy((ToNum(i_2263) % 3D)) ? 0.14 : 0.28))));
}, 1, "", true));
InvokeC(LC_2190, "line", ref _ic[234], Arr(Arr(((V)((xf_2180 + 0.3))), ((V)(14.5)), ((V)((-4.4)))), Arr(((V)((xf_2180 + 0.3))), ((V)(14.5)), ((V)((-2D))))), XZ_2188, ((V)(0.3)));
Call(on_2172, V.Undef, C_2181, Arr(LT_2185, DK_2186, SC_2187, LB_2189, LC_2190));
}
CU_2182 = Call(at_49, V.Undef, o_2171, Arr(((V)(9D)), ((V)((H_2177 + 5.6))), ((V)(4D))), ((V)("#fbf6ec")));
if (Truthy(CU_2182)) {
V YW_2265 = default;
V RD2_2266 = default;
V TX_2267 = default;
V rr_2268 = default;
YW_2265 = Call(dec_44, V.Undef, ((V)("#f2c230")));
RD2_2266 = Call(dec_44, V.Undef, ((V)("#e8402a")));
TX_2267 = Call(dec_44, V.Undef, ((V)("#3a2a22")), NewObj(1).Put("op", ((V)(0.8))).V);
rr_2268 = Fn((V _arrowThis2276, int _argc2269, V y_2275, V _a2272, V _a2273, V _a2274, V[] _rest2270) => {
return ((V)(((4.6 * (0.78 + ((0.22 * (ToNum(y_2275) - H_2177)) / 8.4))) + 0.03)));
}, 1, "", true);
InvokeC(YW_2265, "line", ref _ic[235], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis2284, int _argc2277, V t_2283, V _a2280, V _a2281, V _a2282, V[] _rest2278) => {
double a_2285 = 0;
a_2285 = ((ToNum(t_2283) * 2D) * PI_17);
return new Tup(((V)((5D + (FdLibm.Cos(a_2285) * ToNum(Call(rr_2268, V.Undef, ((V)((H_2177 + 6.4))))))))), ((V)(((H_2177 + 6.4) + (FdLibm.Sin((a_2285 * 6D)) * 0.35)))), ((V)((4D + (FdLibm.Sin(a_2285) * ToNum(Call(rr_2268, V.Undef, ((V)((H_2177 + 6.4))))))))));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis2293, int _argc2286, V t_2292, V _a2289, V _a2290, V _a2291, V[] _rest2287) => {
return CallT(cN_42, V.Undef, ((V)(((ToNum(t_2292) * 2D) * PI_17))));
}, 1, "", true)), ((V)(0.9)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2301, int _argc2294, V i_2300, V _a2297, V _a2298, V _a2299, V[] _rest2295) => {
double a_2302 = 0;
a_2302 = (0.4 + (ToNum(i_2300) * 0.3));
Call(spot_46, V.Undef, RD2_2266, Arr(((V)((5D + (FdLibm.Cos(a_2302) * ToNum(Call(rr_2268, V.Undef, ((V)((H_2177 + 1.6))))))))), ((V)((H_2177 + 1.6))), ((V)((4D + (FdLibm.Sin(a_2302) * ToNum(Call(rr_2268, V.Undef, ((V)((H_2177 + 1.6)))))))))), Call(cN_42, V.Undef, ((V)(a_2302))), ((V)(0.35)), ((V)(0.35)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(1.2)), ((V)(1.7)), ((V)(2.2))), "forEach", ref _ic[237], Fn((V _arrowThis2311, int _argc2303, V a_2309, V i_2310, V _a2307, V _a2308, V[] _rest2304) => {
return InvokeC(TX_2267, "line", ref _ic[236], Arr(Arr(((V)((5D + (FdLibm.Cos(ToNum(a_2309)) * ToNum(Call(rr_2268, V.Undef, ((V)((H_2177 + 7.4))))))))), ((V)(((H_2177 + 7.4) - (ToNum(i_2310) * 0.02)))), ((V)((4D + (FdLibm.Sin(ToNum(a_2309)) * ToNum(Call(rr_2268, V.Undef, ((V)((H_2177 + 7.4)))))))))), Arr(((V)((5D + (FdLibm.Cos(ToNum(Add(a_2309, ((V)(0.3))))) * ToNum(Call(rr_2268, V.Undef, ((V)((H_2177 + 7.4))))))))), ((V)((H_2177 + 7.4))), ((V)((4D + (FdLibm.Sin(ToNum(Add(a_2309, ((V)(0.3))))) * ToNum(Call(rr_2268, V.Undef, ((V)((H_2177 + 7.4))))))))))), Call(cN_42, V.Undef, Add(a_2309, ((V)(0.15)))), ((V)(0.3)));
}, 2, "", true));
Call(on_2172, V.Undef, CU_2182, Arr(YW_2265, RD2_2266, TX_2267));
}
PH_2183 = Call(at_49, V.Undef, o_2171, Arr(((V)((-6D))), ((V)((H_2177 + 0.35))), ((V)((-6D)))), ((V)("#2a2d34")));
if (Truthy(PH_2183)) {
V SCR_2312 = default;
V BAR_2313 = default;
V IC_2314 = default;
SCR_2312 = Call(dec_44, V.Undef, ((V)("#5d8fd8")), NewObj(1).Put("emit", ((V)(1D))).V);
BAR_2313 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.85))).V);
IC_2314 = Call(dec_44, V.Undef, ((V)("#9fe27a")), NewObj(1).Put("emit", ((V)(1D))).V);
InvokeC(SCR_2312, "poly", ref _ic[238], Call(rrect_47, V.Undef, ((V)((-6D))), ((V)((H_2177 + 0.72))), ((V)((-6D))), ((V)(3.8)), ((V)(8D)), ((V)(0.4))), Y3_40);
InvokeC(BAR_2313, "poly", ref _ic[239], Call(rrect_47, V.Undef, ((V)((-6D))), ((V)((H_2177 + 0.74))), ((V)((-6D))), ((V)(3.2)), ((V)(1.2)), ((V)(0.4)), ((V)(0D)), ((V)((-2.6)))), Y3_40);
InvokeC(InvokeC(IC_2314, "poly", ref _ic[240], Call(rrect_47, V.Undef, ((V)((-6D))), ((V)((H_2177 + 0.74))), ((V)((-6D))), ((V)(0.9)), ((V)(0.9)), ((V)(0.4)), ((V)((-1D))), ((V)(0.6))), Y3_40), "poly", ref _ic[241], Call(rrect_47, V.Undef, ((V)((-6D))), ((V)((H_2177 + 0.74))), ((V)((-6D))), ((V)(0.9)), ((V)(0.9)), ((V)(0.4)), ((V)(0.4)), ((V)(0.6))), Y3_40);
Call(on_2172, V.Undef, PH_2183, Arr(SCR_2312, BAR_2313, IC_2314));
}
CB_2184 = Call(at_49, V.Undef, o_2171, Arr(((V)((((-W_2176) / 2D) - 0.8))), ((V)(15D)), ((V)(7D))), ((V)("#f4f4f4")));
if (Truthy(CB_2184)) {
Call(on_2172, V.Undef, CB_2184, Arr(Call(box_11, V.Undef, ((V)((((-W_2176) / 2D) - 0.8))), ((V)(1D)), ((V)(8.1)), ((V)(1.6)), ((V)(2.6)), ((V)(1.4)), ((V)("#f4f4f4")), Call(PL_27, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(rod_22, V.Undef, Arr(((V)((((-W_2176) / 2D) - 1.3))), ((V)(0.2)), ((V)(8.1))), Arr(((V)((((-W_2176) / 2D) - 1.3))), ((V)(1.1)), ((V)(8.1))), ((V)(0.18)), ((V)("#c9ced3")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)), Call(rod_22, V.Undef, Arr(((V)((((-W_2176) / 2D) - 0.3))), ((V)(0.2)), ((V)(8.1))), Arr(((V)((((-W_2176) / 2D) - 0.3))), ((V)(1.1)), ((V)(8.1))), ((V)(0.18)), ((V)("#c9ced3")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(4D))).V))));
}
return default;
}, 3, "", true)));
Set(N_16, "bistro24", Call(ext_50, V.Undef, ((V)("bistro22")), Fn((V _arrowThis2324, int _argc2315, V o_2321, V on_2322, V R_2323, V _a2320, V[] _rest2316) => {
V WH_2325 = default;
V TP_2326 = default;
V SM_2327 = default;
V BS_2328 = default;
V TU_2329 = default;
V VS_2330 = default;
V SAU_2331 = default;
V CUP_2332 = default;
V RIM_2333 = default;
V SR_2334 = default;
WH_2325 = ((V)("#f7f5f0"));
TP_2326 = Call(at_49, V.Undef, o_2321, Arr(((V)(15D)), ((V)(37D)), ((V)(0D))), WH_2325);
if (Truthy(TP_2326)) {
V E_2335 = default;
V Gs_2336 = default;
V Sd_2337 = default;
V Rf_2338 = default;
E_2335 = Call(dec_44, V.Undef, ((V)("#cfccc4")), NewObj(1).Put("op", ((V)(0.6))).V);
Gs_2336 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.95))).V);
Sd_2337 = Call(dec_44, V.Undef, ((V)("#dcd8cf")), NewObj(1).Put("op", ((V)(0.55))).V);
Rf_2338 = Call(dec_44, V.Undef, ((V)("#e3e0d8")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(ringY_51, V.Undef, E_2335, ((V)(0D)), ((V)(0D)), ((V)(18.3)), ((V)(38.4)), ((V)(0.35)), ((V)(48D)));
Call(ringC_52, V.Undef, Sd_2337, ((V)(0D)), ((V)(0D)), ((V)(19.02)), ((V)(36.5)), ((V)(0.6)), ((V)(48D)));
InvokeC(Rf_2338, "poly", ref _ic[243], InvokeC(Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2355, int _argc2348, V t_2354, V _a2351, V _a2352, V _a2353, V[] _rest2349) => {
double a_2356 = 0;
a_2356 = (3.6 + (ToNum(t_2354) * 1.6));
return new Tup(((V)((FdLibm.Cos(a_2356) * 16.5))), ((V)(38.4)), ((V)((FdLibm.Sin(a_2356) * 16.5))));
return default;
}, 1, "", true)), "concat", ref _ic[242], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2346, int _argc2339, V t_2345, V _a2342, V _a2343, V _a2344, V[] _rest2340) => {
double a_2347 = 0;
a_2347 = (5.2 - (ToNum(t_2345) * 1.6));
return new Tup(((V)((FdLibm.Cos(a_2347) * 12.5))), ((V)(38.4)), ((V)((FdLibm.Sin(a_2347) * 12.5))));
return default;
}, 1, "", true))), Y3_40);
InvokeC(Gs_2336, "poly", ref _ic[244], Arr(Arr(((V)((-14D))), ((V)(38.4)), ((V)(8D))), Arr(((V)((-10D))), ((V)(38.4)), ((V)(10D))), Arr(((V)(4D)), ((V)(38.4)), ((V)((-12D)))), Arr(((V)(0D)), ((V)(38.4)), ((V)((-14D))))), Y3_40);
Call(on_2322, V.Undef, TP_2326, Arr(E_2335, Rf_2338, Gs_2336, Sd_2337));
}
SM_2327 = Call(at_49, V.Undef, o_2321, Arr(((V)(2.8)), ((V)(17D)), ((V)(0D))), WH_2325);
if (Truthy(SM_2327)) {
V HL_2357 = default;
V SD_2358 = default;
HL_2357 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.95))).V);
SD_2358 = Call(dec_44, V.Undef, ((V)("#d6d2c9")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Arr(Arr(((V)(2.5)), HL_2357, ((V)(0.6))), Arr(((V)(0.9)), SD_2358, ((V)(0.8))), Arr(((V)((-0.3))), SD_2358, ((V)(0.5)))), "forEach", ref _ic[246], Fn((V _arrowThis2372, int _argc2359, V _a2361, V _a2362, V _a2363, V _a2364, V[] _rest2360) => {
V a_2367 = default;
V D_2369 = default;
V w_2371 = default;
{ V _t2365 = ListOf(_a2361);
{ V _t2366 = GetIdx(_t2365, 0D);
a_2367 = _t2366; }
{ V _t2368 = GetIdx(_t2365, 1D);
D_2369 = _t2368; }
{ V _t2370 = GetIdx(_t2365, 2D);
w_2371 = _t2370; }
}
return InvokeC(D_2369, "line", ref _ic[245], Arr(Arr(((V)((FdLibm.Cos(ToNum(a_2367)) * 3.02))), ((V)(7D)), ((V)((FdLibm.Sin(ToNum(a_2367)) * 3.02)))), Arr(((V)((FdLibm.Cos(ToNum(a_2367)) * 3.02))), ((V)(28D)), ((V)((FdLibm.Sin(ToNum(a_2367)) * 3.02))))), Call(cN_42, V.Undef, a_2367), w_2371);
}, 1, "", true));
Call(on_2322, V.Undef, SM_2327, Arr(SD_2358, HL_2357));
}
BS_2328 = Call(at_49, V.Undef, o_2321, Arr(((V)(12.4)), ((V)(1D)), ((V)(0D))), WH_2325);
if (Truthy(BS_2328)) {
V GR_2373 = default;
GR_2373 = Call(dec_44, V.Undef, ((V)("#cfccc4")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(ringY_51, V.Undef, GR_2373, ((V)(0D)), ((V)(0D)), ((V)(11.4)), ((V)(2.4)), ((V)(0.3)), ((V)(48D)));
Call(on_2322, V.Undef, BS_2328, Arr(Call(band_29, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13.04)), ((V)(0.5)), ((V)("#8a8780")), NewObj(2).Put("n", ((V)(30D))).Put("noOut", ((V)(1D))).V), GR_2373));
}
TU_2329 = Call(at_49, V.Undef, o_2321, Arr(((V)((-4.2))), ((V)(55D)), ((V)((-2.4)))), ((V)("#ff6f8a")));
if (Truthy(TU_2329)) {
V STM_2374 = default;
InvokeC(Arr(((V)(0D)), ((V)(2.1)), ((V)(4.2))), "forEach", ref _ic[247], Fn((V _arrowThis2383, int _argc2375, V a_2381, V i_2382, V _a2379, V _a2380, V[] _rest2376) => {
return Call(on_2322, V.Undef, TU_2329, Arr(Call(ball_13, V.Undef, ((V)(((-4.2) + (FdLibm.Cos(ToNum(a_2381)) * 1.1)))), ((V)(53.6)), ((V)(((-2.4) + (FdLibm.Sin(ToNum(a_2381)) * 1.1)))), ((V)(1.45)), ((V)((NumTruthy((ToNum(i_2382) % 2D)) ? "#f2557a" : "#ff8fa6"))), NewObj(3).Put("sy", ((V)(1.75))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)), Call(cN_42, V.Undef, a_2381));
}, 2, "", true));
STM_2374 = Call(at_49, V.Undef, o_2321, Arr(((V)((-4.6))), ((V)(49D)), ((V)((-2.2)))), ((V)("#5f9a4a")));
if (Truthy(STM_2374)) {
Call(on_2322, V.Undef, STM_2374, Arr(Call(ball_13, V.Undef, ((V)((-3D))), ((V)(47.2)), ((V)((-2.8))), ((V)(1.3)), ((V)("#5f9a4a")), NewObj(4).Put("sx", ((V)(0.6))).Put("sy", ((V)(1.9))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
}
}
VS_2330 = Call(at_49, V.Undef, o_2321, Arr(((V)((-3D))), ((V)(42D)), ((V)((-2D)))), ((V)("#bfe2ee")));
if (Truthy(VS_2330)) {
V WL_2384 = default;
WL_2384 = Call(dec_44, V.Undef, ((V)("#8fc4dc")), NewObj(1).Put("op", ((V)(0.8))).V);
Call(ringC_52, V.Undef, WL_2384, ((V)((-5D))), ((V)((-2D))), ((V)(2.45)), ((V)(43.5)), ((V)(0.3)), ((V)(20D)));
Call(on_2322, V.Undef, VS_2330, Arr(WL_2384));
}
SAU_2331 = Call(cyl_12, V.Undef, ((V)(8D)), ((V)(38.4)), ((V)((-7.5))), ((V)(4.4)), ((V)(0.6)), ((V)("#f2ede4")), NewObj(3).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(0.6)), ((V)(0D)), ((V)(1D))))).V);
CUP_2332 = Call(cyl_12, V.Undef, ((V)(8D)), ((V)(39D)), ((V)((-7.5))), ((V)(2.7)), ((V)(3.4)), ((V)("#eef3f6")), NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(3.4)), ((V)(0D)), ((V)(1D))))).V);
InvokeC(o_2321, "push", ref _ic[248], SAU_2331, CUP_2332);
RIM_2333 = Call(dec_44, V.Undef, ((V)("#e2b14a")), NewObj(1).Put("op", ((V)(0.9))).V);
Call(ringC_52, V.Undef, RIM_2333, ((V)(8D)), ((V)((-7.5))), ((V)(2.72)), ((V)(42.1)), ((V)(0.25)), ((V)(20D)));
SR_2334 = Call(dec_44, V.Undef, ((V)("#e2b14a")), NewObj(1).Put("op", ((V)(0.9))).V);
Call(ringY_51, V.Undef, SR_2334, ((V)(8D)), ((V)((-7.5))), ((V)(3.9)), ((V)(39D)), ((V)(0.2)), ((V)(24D)));
Call(Call(glue_31, V.Undef, o_2321), V.Undef, SAU_2331, Arr(SR_2334));
Call(Call(glue_31, V.Undef, o_2321), V.Undef, CUP_2332, InvokeC(Arr(Call(cyl_12, V.Undef, ((V)(8D)), ((V)(42.2)), ((V)((-7.5))), ((V)(2.45)), ((V)(0.2)), ((V)("#b8743a")), NewObj(2).Put("n", ((V)(14D))).Put("noOut", ((V)(1D))).V), RIM_2333), "concat", ref _ic[249], Call(pipe_23, V.Undef, Arr(Arr(((V)(10.6)), ((V)(41.6)), ((V)((-7.5)))), Arr(((V)(12.2)), ((V)(41.2)), ((V)((-7.5)))), Arr(((V)(12.2)), ((V)(39.8)), ((V)((-7.5)))), Arr(((V)(10.4)), ((V)(39.5)), ((V)((-7.5))))), ((V)(0.32)), ((V)("#eef3f6")), NewObj(2).Put("mat", ((V)("cer"))).Put("n", ((V)(5D))).V)));
return default;
}, 3, "", true)));
Set(N_16, "tambour24", Call(ext_50, V.Undef, ((V)("tambour22")), Fn((V _arrowThis2394, int _argc2385, V o_2391, V on_2392, V R_2393, V _a2390, V[] _rest2386) => {
V OK_2395 = default;
V OL_2396 = default;
V OD_2397 = default;
double W_2398 = 0;
double Dp_2399 = 0;
double BY_2400 = 0;
double BH_2401 = 0;
double TY_2402 = 0;
V TP_2403 = default;
V BD_2404 = default;
double yaw_2405 = 0;
double c_2406 = 0;
double s_2407 = 0;
V BKs_2408 = default;
V RB_2409 = default;
V fz_2410 = default;
V fn_2411 = default;
V TT_2412 = default;
OK_2395 = ((V)("#cd9a60"));
OL_2396 = Call(shade_14, V.Undef, OK_2395, ((V)(1.12)));
OD_2397 = Call(shade_14, V.Undef, OK_2395, ((V)(0.7)));
W_2398 = 40D;
Dp_2399 = 36D;
BY_2400 = 6D;
BH_2401 = 36D;
TY_2402 = ((BY_2400 + BH_2401) + 2.4);
TP_2403 = Call(at_49, V.Undef, o_2391, Arr(((V)(0D)), ((V)((TY_2402 - 1.2))), ((V)(0D))), OL_2396);
BD_2404 = Call(at_49, V.Undef, o_2391, Arr(((V)(0D)), ((V)((BY_2400 + (BH_2401 / 2D)))), ((V)(0D))), OK_2395);
if (Truthy(TP_2403)) {
V G1_2413 = default;
V G2_2414 = default;
V KN_2415 = default;
V WR_2416 = default;
G1_2413 = Call(dec_44, V.Undef, ((V)("#a0703c")), NewObj(1).Put("op", ((V)(0.5))).V);
G2_2414 = Call(dec_44, V.Undef, ((V)("#f2cc94")), NewObj(1).Put("op", ((V)(0.45))).V);
KN_2415 = Call(dec_44, V.Undef, ((V)("#6a4220")), NewObj(1).Put("op", ((V)(0.75))).V);
WR_2416 = Call(dec_44, V.Undef, ((V)("#9a7044")), NewObj(1).Put("op", ((V)(0.3))).V);
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis2424, int _argc2417, V k_2423, V _a2420, V _a2421, V _a2422, V[] _rest2418) => {
double z0_2425 = 0;
double ph_2426 = 0;
z0_2425 = ((-17.5) + (ToNum(k_2423) * 3.1));
ph_2426 = (ToNum(Call(R_2393, V.Undef)) * 6D);
InvokeC((NumTruthy((ToNum(k_2423) % 2D)) ? G2_2414 : G1_2413), "line", ref _ic[250], Call(wv_43, V.Undef, ((V)(26D)), FnTup((V _arrowThis2434, int _argc2427, V t_2433, V _a2430, V _a2431, V _a2432, V[] _rest2428) => {
double x_2435 = 0;
double z_2436 = 0;
double d_2437 = 0;
double f_2438 = 0;
x_2435 = ((-20D) + (40D * ToNum(t_2433)));
z_2436 = ((z0_2425 + (0.9 * FdLibm.Sin(((x_2435 * 0.12) + ph_2426)))) + (0.4 * FdLibm.Sin(((x_2435 * 0.4) + ph_2426))));
d_2437 = (z_2436 - (-9D));
f_2438 = FdLibm.Exp(((-((x_2435 - 10D) * (x_2435 - 10D))) / 18D));
if ((System.Math.Abs(d_2437) < 5D)) {
z_2436 = (z_2436 + (((Sign(ToNum((((V)(d_2437)) is var _t2439 && Truthy(_t2439) ? _t2439 : ((V)(1D))))) * f_2438) * (5D - System.Math.Abs(d_2437))) * 0.6));
}
return new Tup(((V)(x_2435)), ((V)(TY_2402)), ((V)(Max((-18.6), Min(18.6, z_2436)))));
return default;
}, 1, "", true)), Y3_40, ((V)((NumTruthy((ToNum(k_2423) % 2D)) ? 0.28 : 0.36))), ((V)(1D)));
return default;
}, 1, "", true));
Call(spot_46, V.Undef, KN_2415, Arr(((V)(10D)), ((V)(TY_2402)), ((V)((-9D)))), Y3_40, ((V)(0.9)), ((V)(0.55)), ((V)(0D)), ((V)(10D)));
InvokeC(KN_2415, "line", ref _ic[251], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2447, int _argc2440, V t_2446, V _a2443, V _a2444, V _a2445, V[] _rest2441) => {
return new Tup(((V)((10D + (FdLibm.Cos(((ToNum(t_2446) * 2D) * PI_17)) * 1.6)))), ((V)(TY_2402)), ((V)(((-9D) + (FdLibm.Sin(((ToNum(t_2446) * 2D) * PI_17)) * 1.1)))));
}, 1, "", true)), Y3_40, ((V)(0.2)));
Call(ringY_51, V.Undef, WR_2416, ((V)((-9D))), ((V)(7D)), ((V)(3D)), ((V)(TY_2402)), ((V)(0.35)), ((V)(24D)));
Call(on_2392, V.Undef, TP_2403, Arr(G1_2413, G2_2414, WR_2416, KN_2415));
}
if (Truthy(BD_2404)) {
V G1_2448 = default;
V G2_2449 = default;
V SL_2450 = default;
G1_2448 = Call(dec_44, V.Undef, ((V)("#9a6a38")), NewObj(1).Put("op", ((V)(0.45))).V);
G2_2449 = Call(dec_44, V.Undef, ((V)("#ecc28a")), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _ic[253], Fn((V _arrowThis2458, int _argc2451, V s_2457, V _a2454, V _a2455, V _a2456, V[] _rest2452) => {
return Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2466, int _argc2459, V k_2465, V _a2462, V _a2463, V _a2464, V[] _rest2460) => {
double z0_2467 = 0;
double ph_2468 = 0;
z0_2467 = ((-14D) + (ToNum(k_2465) * 5.6));
ph_2468 = (ToNum(Call(R_2393, V.Undef)) * 6D);
InvokeC((NumTruthy((ToNum(k_2465) % 2D)) ? G2_2449 : G1_2448), "line", ref _ic[252], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis2476, int _argc2469, V t_2475, V _a2472, V _a2473, V _a2474, V[] _rest2470) => {
double y_2477 = 0;
y_2477 = ((BY_2400 + 1D) + ((BH_2401 - 2D) * ToNum(t_2475)));
return new Tup(((V)(((ToNum(s_2457) * W_2398) / 2D))), ((V)(y_2477)), ((V)((z0_2467 + (0.8 * FdLibm.Sin(((y_2477 * 0.2) + ph_2468)))))));
return default;
}, 1, "", true)), Call(mul_36, V.Undef, X3_39, s_2457), ((V)(0.3)), ((V)(1D)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2485, int _argc2478, V k_2484, V _a2481, V _a2482, V _a2483, V[] _rest2479) => {
double x0_2486 = 0;
double ph_2487 = 0;
x0_2486 = ((-16D) + (ToNum(k_2484) * 6.4));
ph_2487 = (ToNum(Call(R_2393, V.Undef)) * 6D);
InvokeC(G1_2448, "line", ref _ic[254], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis2495, int _argc2488, V t_2494, V _a2491, V _a2492, V _a2493, V[] _rest2489) => {
double y_2496 = 0;
y_2496 = ((BY_2400 + 1D) + ((BH_2401 - 2D) * ToNum(t_2494)));
return new Tup(((V)((x0_2486 + (0.8 * FdLibm.Sin(((y_2496 * 0.2) + ph_2487)))))), ((V)(y_2496)), ((V)(((-Dp_2399) / 2D))));
return default;
}, 1, "", true)), Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)(0.3)), ((V)(1D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((BY_2400 + 1.2))), ((V)(((BY_2400 + BH_2401) - 1.4)))), "forEach", ref _ic[257], Fn((V _arrowThis2505, int _argc2497, V y_2503, V k_2504, V _a2501, V _a2502, V[] _rest2498) => {
InvokeC(G1_2448, "line", ref _ic[255], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2513, int _argc2506, V t_2512, V _a2509, V _a2510, V _a2511, V[] _rest2507) => {
return new Tup(((V)(((-18.4) + (36.8 * ToNum(t_2512))))), Add(y_2503, ((V)((0.3 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_2512) * 9D))), k_2504))))))), ((V)((Dp_2399 / 2D))));
}, 1, "", true)), Z3_41, ((V)(0.25)), ((V)(1D)));
InvokeC(G2_2449, "line", ref _ic[256], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2521, int _argc2514, V t_2520, V _a2517, V _a2518, V _a2519, V[] _rest2515) => {
return new Tup(((V)(((-18.4) + (36.8 * ToNum(t_2520))))), Add(Add(y_2503, ((V)(0.8))), ((V)((0.25 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_2520) * 7D))), k_2504))))))), ((V)((Dp_2399 / 2D))));
}, 1, "", true)), Z3_41, ((V)(0.2)), ((V)(1D)));
return default;
}, 2, "", true));
SL_2450 = Call(dec_44, V.Undef, ((V)("#f6d6a4")), NewObj(1).Put("op", ((V)(0.75))).V);
Call(rep_28, V.Undef, ((V)(10D)), Fn((V _arrowThis2529, int _argc2522, V i_2528, V _a2525, V _a2526, V _a2527, V[] _rest2523) => {
double x_2530 = 0;
double a_2531 = 0;
x_2530 = ((-0.6) + (ToNum(i_2528) * 2.3));
a_2531 = 2D;
InvokeC(SL_2450, "line", ref _ic[258], Arr(Arr(((V)((x_2530 + (FdLibm.Cos(a_2531) * 1.16)))), ((V)((BY_2400 + 3.4))), ((V)((((Dp_2399 / 2D) + 0.05) + (FdLibm.Sin(a_2531) * 1.16))))), Arr(((V)((x_2530 + (FdLibm.Cos(a_2531) * 1.16)))), ((V)(((BY_2400 + BH_2401) - 3.4))), ((V)((((Dp_2399 / 2D) + 0.05) + (FdLibm.Sin(a_2531) * 1.16)))))), Call(cN_42, V.Undef, ((V)(a_2531))), ((V)(0.3)));
return default;
}, 1, "", true));
Call(on_2392, V.Undef, BD_2404, Arr(G1_2448, G2_2449, SL_2450));
}
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[259], Fn((V _arrowThis2543, int _argc2532, V _a2534, V _a2535, V _a2536, V _a2537, V[] _rest2533) => {
double x_2544 = 0;
double z_2545 = 0;
V L_2546 = default;
V sx_2540 = default;
V sz_2542 = default;
{ V _t2538 = ListOf(_a2534);
{ V _t2539 = GetIdx(_t2538, 0D);
sx_2540 = _t2539; }
{ V _t2541 = GetIdx(_t2538, 1D);
sz_2542 = _t2541; }
}
x_2544 = (ToNum(sx_2540) * ((W_2398 / 2D) - 4D));
z_2545 = (ToNum(sz_2542) * ((Dp_2399 / 2D) - 4D));
L_2546 = Call(at_49, V.Undef, o_2391, Arr(((V)(x_2544)), ((V)((BY_2400 / 2D))), ((V)(z_2545))), OD_2397);
if (Truthy(L_2546)) {
Call(on_2392, V.Undef, L_2546, Arr(Call(cyl_12, V.Undef, ((V)(x_2544)), ((V)(0D)), ((V)(z_2545)), ((V)(2.15)), ((V)(1.4)), BR_18, Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(10D))).V))));
}
return default;
}, 1, "", true));
yaw_2405 = (-0.2);
c_2406 = FdLibm.Cos(yaw_2405);
s_2407 = FdLibm.Sin(yaw_2405);
BKs_2408 = Call(book_33, V.Undef, ((V)((-9D))), ((V)(TY_2402)), ((V)((-5D))), ((V)(14D)), ((V)(2D)), ((V)(10D)), ((V)("#7f2030")), ((V)(yaw_2405)));
InvokeC(o_2391, "push", ref _ic[260], GetIdx(BKs_2408, 0D), GetIdx(BKs_2408, 1D));
RB_2409 = Call(dec_44, V.Undef, ((V)("#e2b14a")));
fz_2410 = FnTup((V _arrowThis2555, int _argc2547, V u_2553, V y_2554, V _a2551, V _a2552, V[] _rest2548) => {
return new Tup(((V)((((-9D) + (ToNum(u_2553) * c_2406)) - (5D * s_2407)))), y_2554, ((V)((((-5D) + (ToNum(u_2553) * s_2407)) + (5D * c_2406)))));
}, 2, "", true);
fn_2411 = Arr(((V)((-s_2407))), ((V)(0D)), ((V)(c_2406)));
InvokeC(InvokeC(RB_2409, "line", ref _ic[261], Arr(Arr(((V)((((-9D) + (2D * c_2406)) - (1D * s_2407)))), ((V)((TY_2402 + 2D))), ((V)((((-5D) + (2D * s_2407)) + (1D * c_2406))))), Call(fz_2410, V.Undef, ((V)(2.4)), ((V)((TY_2402 + 2D))))), Y3_40, ((V)(0.5))), "line", ref _ic[262], Arr(Call(fz_2410, V.Undef, ((V)(2.4)), ((V)((TY_2402 + 2D)))), Call(fz_2410, V.Undef, ((V)(2.5)), ((V)((TY_2402 + 0.4))))), fn_2411, ((V)(0.5)));
TT_2412 = Call(dec_44, V.Undef, ((V)("#e2b14a")), NewObj(1).Put("op", ((V)(0.9))).V);
InvokeC(TT_2412, "poly", ref _ic[263], Call(rrect_47, V.Undef, ((V)((-9D))), ((V)((TY_2402 + 2D))), ((V)((-5D))), ((V)(8D)), ((V)(0.8)), ((V)(yaw_2405)), ((V)(0D)), ((V)((-2D)))), Y3_40);
Call(Call(glue_31, V.Undef, o_2391), V.Undef, GetIdx(BKs_2408, 0D), Arr(TT_2412, RB_2409));
return default;
}, 3, "", true)));
Set(N_16, "lev24", Fn((V _arrowThis2563, int _argc2556, V S_2562, V _a2559, V _a2560, V _a2561, V[] _rest2557) => {
V B_2564 = default;
V CY_2565 = default;
V WH_2566 = default;
double TY_2567 = 0;
V D_2568 = default;
B_2564 = InvokeC(N_16, "lev22", ref _ic[264], S_2562);
CY_2565 = ((V)("#7fe8ff"));
WH_2566 = ((V)("#f2f4f8"));
TY_2567 = 26D;
D_2568 = Object_assign(NewObj(0).V, B_2564);
Set(D_2568, "layers", InvokeC(GetC(B_2564, "layers", ref _ic[271]), "map", ref _ic[272], Fn((V _arrowThis2576, int _argc2569, V L_2575, V _a2572, V _a2573, V _a2574, V[] _rest2570) => {
return Object_assign(NewObj(0).V, L_2575, NewObj(1).Put("build", Fn((V _arrowThis2583, int _argc2577, V _a2579, V _a2580, V _a2581, V _a2582, V[] _rest2578) => {
V o_2584 = default;
V on_2585 = default;
V T_2586 = default;
V PH_2587 = default;
o_2584 = InvokeC(L_2575, "build", ref _ic[265]);
on_2585 = Call(glue_31, V.Undef, o_2584);
T_2586 = Call(at_49, V.Undef, o_2584, Arr(((V)(14D)), ((V)((TY_2567 + 1.5))), ((V)(0D))), WH_2566);
if (Truthy(T_2586)) {
V RG2_2588 = default;
V LD_2589 = default;
RG2_2588 = Call(dec_44, V.Undef, ((V)("#cdd4de")), NewObj(1).Put("op", ((V)(0.5))).V);
LD_2589 = Call(dec_44, V.Undef, CY_2565, NewObj(1).Put("emit", ((V)(1D))).V);
InvokeC(Arr(((V)(13D)), ((V)(14.4)), ((V)(15.8))), "forEach", ref _ic[266], Fn((V _arrowThis2597, int _argc2590, V r_2596, V _a2593, V _a2594, V _a2595, V[] _rest2591) => {
return Call(ringY_51, V.Undef, RG2_2588, ((V)(0D)), ((V)(0D)), r_2596, ((V)((TY_2567 + 3D))), ((V)(0.18)), ((V)(48D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(28D)), Fn((V _arrowThis2605, int _argc2598, V i_2604, V _a2601, V _a2602, V _a2603, V[] _rest2599) => {
double a_2606 = 0;
a_2606 = (((ToNum(i_2604) / 28D) * 2D) * PI_17);
Call(spot_46, V.Undef, LD_2589, Arr(((V)((FdLibm.Cos(a_2606) * 17.02))), ((V)((TY_2567 + 1.6))), ((V)((FdLibm.Sin(a_2606) * 17.02)))), Call(cN_42, V.Undef, ((V)(a_2606))), ((V)(0.28)), ((V)(0.28)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
Call(on_2585, V.Undef, T_2586, Arr(RG2_2588, LD_2589));
}
PH_2587 = Call(at_49, V.Undef, o_2584, Arr(((V)(4D)), ((V)((TY_2567 + 4.1))), ((V)(2D))), ((V)("#2a2d34")));
if (Truthy(PH_2587)) {
V cols_2607 = default;
V IC_2608 = default;
V BOLT_2609 = default;
V q_2610 = default;
cols_2607 = Arr(((V)("#ff7a5a")), ((V)("#ffd24a")), ((V)("#7fe27a")), ((V)("#7fc8ff")), ((V)("#c48cff")), ((V)("#ffffff")));
IC_2608 = InvokeC(cols_2607, "map", ref _ic[267], Fn((V _arrowThis2618, int _argc2611, V col_2617, V _a2614, V _a2615, V _a2616, V[] _rest2612) => {
return Call(dec_44, V.Undef, col_2617, NewObj(1).Put("emit", ((V)(1D))).V);
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2626, int _argc2619, V i_2625, V _a2622, V _a2623, V _a2624, V[] _rest2620) => {
return InvokeC(GetK(IC_2608, i_2625), "poly", ref _ic[268], Call(rrect_47, V.Undef, ((V)(4D)), ((V)((TY_2567 + 4.6))), ((V)(2D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(((-1.3) + ((ToNum(i_2625) % 3D) * 1.3)))), ((V)(((-3D) + (System.Math.Floor((ToNum(i_2625) / 3D)) * 1.5))))), Y3_40);
}, 1, "", true));
BOLT_2609 = Call(dec_44, V.Undef, ((V)("#9affb0")), NewObj(1).Put("emit", ((V)(1D))).V);
q_2610 = FnTup((V _arrowThis2635, int _argc2627, V u_2633, V v_2634, V _a2631, V _a2632, V[] _rest2628) => {
double c_2636 = 0;
double s_2637 = 0;
c_2636 = FdLibm.Cos(0.3);
s_2637 = FdLibm.Sin(0.3);
return new Tup(((V)(((4D + (ToNum(u_2633) * c_2636)) - (ToNum(v_2634) * s_2637)))), ((V)((TY_2567 + 4.62))), ((V)(((2D + (ToNum(u_2633) * s_2637)) + (ToNum(v_2634) * c_2636)))));
return default;
}, 2, "", true);
InvokeC(BOLT_2609, "poly", ref _ic[269], Arr(Call(q_2610, V.Undef, ((V)(0.3)), ((V)(0.6))), Call(q_2610, V.Undef, ((V)((-0.6))), ((V)(2.2))), Call(q_2610, V.Undef, ((V)(0D)), ((V)(2.2))), Call(q_2610, V.Undef, ((V)((-0.4))), ((V)(3.6))), Call(q_2610, V.Undef, ((V)(0.7)), ((V)(1.8))), Call(q_2610, V.Undef, ((V)(0.1)), ((V)(1.8)))), Y3_40);
Call(on_2585, V.Undef, PH_2587, InvokeC(IC_2608, "concat", ref _ic[270], Arr(BOLT_2609)));
}
return o_2584;
return default;
}, 0, "build", true)).V);
}, 1, "", true)));
Set(D_2568, "build", Fn((V _arrowThis2644, int _argc2638, V _a2640, V _a2641, V _a2642, V _a2643, V[] _rest2639) => {
V o_2645 = default;
V on_2646 = default;
V BS_2647 = default;
o_2645 = InvokeC(B_2564, "build", ref _ic[273]);
on_2646 = Call(glue_31, V.Undef, o_2645);
BS_2647 = Call(at_49, V.Undef, o_2645, Arr(((V)(12D)), ((V)(1.7)), ((V)(0D))), ((V)("#23262d")));
if (Truthy(BS_2647)) {
V VT_2648 = default;
V LDs_2649 = default;
VT_2648 = Call(dec_44, V.Undef, ((V)("#0e1013")), NewObj(1).Put("op", ((V)(0.9))).V);
LDs_2649 = InvokeC(Arr(((V)("#7fe27a")), CY_2565, ((V)("#ffb84a"))), "map", ref _ic[274], Fn((V _arrowThis2657, int _argc2650, V col_2656, V _a2653, V _a2654, V _a2655, V[] _rest2651) => {
return Call(dec_44, V.Undef, col_2656, NewObj(1).Put("emit", ((V)(1D))).V);
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(24D)), Fn((V _arrowThis2665, int _argc2658, V i_2664, V _a2661, V _a2662, V _a2663, V[] _rest2659) => {
double a_2666 = 0;
a_2666 = (((ToNum(i_2664) / 24D) * 2D) * PI_17);
InvokeC(VT_2648, "line", ref _ic[275], Arr(Arr(((V)((FdLibm.Cos(a_2666) * 9.6))), ((V)(3.4)), ((V)((FdLibm.Sin(a_2666) * 9.6)))), Arr(((V)((FdLibm.Cos(a_2666) * 11D))), ((V)(3.4)), ((V)((FdLibm.Sin(a_2666) * 11D))))), Y3_40, ((V)(0.35)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.25))), ((V)(0D)), ((V)(0.25))), "forEach", ref _ic[276], Fn((V _arrowThis2675, int _argc2667, V d_2673, V i_2674, V _a2671, V _a2672, V[] _rest2668) => {
V a_2676 = default;
a_2676 = Add(((V)((PI_17 / 2D))), d_2673);
Call(spot_46, V.Undef, GetK(LDs_2649, i_2674), Arr(((V)((FdLibm.Cos(ToNum(a_2676)) * 12.25))), ((V)(1.7)), ((V)((FdLibm.Sin(ToNum(a_2676)) * 12.25)))), Call(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(ToNum(a_2676)))), ((V)(0.45)), ((V)(FdLibm.Sin(ToNum(a_2676)))))), ((V)(0.3)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
return default;
}, 2, "", true));
Call(on_2646, V.Undef, BS_2647, InvokeC(Arr(Call(band_29, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13.03)), ((V)(0.6)), ((V)("#0e1013")), NewObj(2).Put("n", ((V)(28D))).Put("noOut", ((V)(1D))).V), VT_2648), "concat", ref _ic[277], LDs_2649));
}
return o_2645;
return default;
}, 0, "", true));
return D_2568;
return default;
}, 1, "", true));
grainX_54 = Fn((V _arrowThis2693, int _argc2677, V D1_2683, V D2_2684, V x0_2685, V x1_2686, V[] _rest2678) => {
V y_2687 = default;
V z0_2688 = default;
V z1_2689 = default;
V n_2690 = default;
V R_2691 = default;
V w_2692 = default;
y_2687 = (_argc2677 > 4 ? _rest2678[0] : V.Undef);
z0_2688 = (_argc2677 > 5 ? _rest2678[1] : V.Undef);
z1_2689 = (_argc2677 > 6 ? _rest2678[2] : V.Undef);
n_2690 = (_argc2677 > 7 ? _rest2678[3] : V.Undef);
R_2691 = (_argc2677 > 8 ? _rest2678[4] : V.Undef);
w_2692 = (_argc2677 > 9 ? _rest2678[5] : V.Undef);
return Call(rep_28, V.Undef, n_2690, Fn((V _arrowThis2701, int _argc2694, V k_2700, V _a2697, V _a2698, V _a2699, V[] _rest2695) => {
V zc_2702 = default;
double ph_2703 = 0;
double a_2704 = 0;
zc_2702 = Add(z0_2688, ((V)((((ToNum(z1_2689) - ToNum(z0_2688)) * ToNum(Add(k_2700, ((V)(0.5))))) / ToNum(n_2690)))));
ph_2703 = (ToNum(Call(R_2691, V.Undef)) * 6D);
a_2704 = (0.3 + (ToNum(Call(R_2691, V.Undef)) * 0.6));
InvokeC((NumTruthy((ToNum(k_2700) % 2D)) ? D2_2684 : D1_2683), "line", ref _ic[278], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis2712, int _argc2705, V t_2711, V _a2708, V _a2709, V _a2710, V[] _rest2706) => {
V x_2713 = default;
x_2713 = Add(x0_2685, ((V)(((ToNum(x1_2686) - ToNum(x0_2685)) * ToNum(t_2711)))));
return new Tup(x_2713, y_2687, ((V)(Max(ToNum(Add(z0_2688, ((V)(0.2)))), Min((ToNum(z1_2689) - 0.2), ToNum(Add(Add(zc_2702, ((V)((a_2704 * FdLibm.Sin(((ToNum(x_2713) * 0.09) + ph_2703)))))), ((V)((0.3 * FdLibm.Sin(((ToNum(x_2713) * 0.27) + (ph_2703 * 2D)))))))))))));
return default;
}, 1, "", true)), Y3_40, ((V)((ToNum((w_2692 is var _t2714 && Truthy(_t2714) ? _t2714 : ((V)(0.3)))) * (0.7 + (ToNum(Call(R_2691, V.Undef)) * 0.6))))), ((V)(1D)));
return default;
}, 1, "", true));
}, 10, "", true);
speck_55 = Fn((V _arrowThis2729, int _argc2715, V D_2721, V cnt_2722, V f_2723, V nrm_2724, V[] _rest2716) => {
V r0_2725 = default;
V r1_2726 = default;
V R_2727 = default;
V m_2728 = default;
r0_2725 = (_argc2715 > 4 ? _rest2716[0] : V.Undef);
r1_2726 = (_argc2715 > 5 ? _rest2716[1] : V.Undef);
R_2727 = (_argc2715 > 6 ? _rest2716[2] : V.Undef);
m_2728 = (_argc2715 > 7 ? _rest2716[3] : V.Undef);
return Call(rep_28, V.Undef, cnt_2722, Fn((V _arrowThis2736, int _argc2730, V _a2732, V _a2733, V _a2734, V _a2735, V[] _rest2731) => {
V p_2737 = default;
V r_2738 = default;
p_2737 = Call(f_2723, V.Undef, Call(R_2727, V.Undef), Call(R_2727, V.Undef));
r_2738 = Add(r0_2725, ((V)((ToNum(Call(R_2727, V.Undef)) * (ToNum(r1_2726) - ToNum(r0_2725))))));
if (Truthy(p_2737)) {
Call(spot_46, V.Undef, D_2721, p_2737, nrm_2724, r_2738, ((V)((ToNum(r_2738) * (0.6 + (ToNum(Call(R_2727, V.Undef)) * 0.4))))), ((V)((ToNum(Call(R_2727, V.Undef)) * 3D))), (m_2728 is var _t2739 && Truthy(_t2739) ? _t2739 : ((V)(6D))));
}
return default;
}, 0, "", true));
}, 8, "", true);
seg_56 = Fn((V _arrowThis2751, int _argc2740, V D_2746, V A_2747, V B_2748, V n_2749, V[] _rest2741) => {
V w_2750 = default;
w_2750 = (_argc2740 > 4 ? _rest2741[0] : V.Undef);
return InvokeC(D_2746, "line", ref _ic[279], Arr(A_2747, B_2748), n_2749, w_2750);
}, 5, "", true);
Set(N_16, "faux24", Call(ext_50, V.Undef, ((V)("faux23")), Fn((V _arrowThis2761, int _argc2752, V o_2758, V on_2759, V R_2760, V _a2757, V[] _rest2753) => {
V MO_2762 = default;
double OY_2763 = 0;
double HY_2764 = 0;
double MY_2765 = 0;
double ZF_2766 = 0;
double ZB_2767 = 0;
V mZ_2768 = default;
V HE_2769 = default;
V PLf_2770 = default;
V PRt_2771 = default;
V LT_2772 = default;
V star_2773 = default;
V side_2774 = default;
V BK_2775 = default;
V MT_2776 = default;
V HT_2777 = default;
V GR_2778 = default;
MO_2762 = ((V)("#d8cbb6"));
OY_2763 = 45.4;
HY_2764 = 4D;
MY_2765 = 74D;
ZF_2766 = 15D;
ZB_2767 = (ZF_2766 + 0.7);
mZ_2768 = Call(mul_36, V.Undef, Z3_41, ((V)((-1D))));
HE_2769 = Call(at_49, V.Undef, o_2758, Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), ((V)("#6f6a64")));
if (Truthy(HE_2769)) {
V TL_2779 = default;
V SP_2780 = default;
V SPd_2781 = default;
V CK_2782 = default;
V CP_2783 = default;
V xs_2784 = default;
V zs_2785 = default;
TL_2779 = InvokeC(Arr(((V)("#7c766e")), ((V)("#635d56")), ((V)("#746d64")), ((V)("#5c5751")), ((V)("#6b655d"))), "map", ref _ic[280], Fn((V _arrowThis2793, int _argc2786, V c_2792, V _a2789, V _a2790, V _a2791, V[] _rest2787) => {
return Call(dec_44, V.Undef, c_2792, NewObj(1).Put("op", ((V)(0.55))).V);
}, 1, "", true));
SP_2780 = Call(dec_44, V.Undef, ((V)("#8f8a82")), NewObj(1).Put("op", ((V)(0.6))).V);
SPd_2781 = Call(dec_44, V.Undef, ((V)("#45413c")), NewObj(1).Put("op", ((V)(0.6))).V);
CK_2782 = Call(dec_44, V.Undef, ((V)("#2e2b28")), NewObj(1).Put("op", ((V)(0.85))).V);
CP_2783 = Call(dec_44, V.Undef, ((V)("#a8a299")), NewObj(1).Put("op", ((V)(0.85))).V);
xs_2784 = Arr(((V)((-64D))), ((V)((-48D))), ((V)((-32D))), ((V)((-16D))), ((V)(0D)), ((V)(16D)), ((V)(32D)), ((V)(48D)), ((V)(64D)));
zs_2785 = Arr(((V)((-15D))), ((V)((-5D))), ((V)(4D)), ((V)(13D)), ((V)(23D)));
InvokeC(InvokeC(xs_2784, "slice", ref _ic[284], ((V)(0D)), ((V)((-1D)))), "forEach", ref _ic[285], Fn((V _arrowThis2802, int _argc2794, V x0_2800, V i_2801, V _a2798, V _a2799, V[] _rest2795) => {
return InvokeC(InvokeC(zs_2785, "slice", ref _ic[282], ((V)(0D)), ((V)((-1D)))), "forEach", ref _ic[283], Fn((V _arrowThis2811, int _argc2803, V z0_2809, V j_2810, V _a2807, V _a2808, V[] _rest2804) => {
V x1_2812 = default;
V z1_2813 = default;
x1_2812 = GetK(xs_2784, Add(i_2801, ((V)(1D))));
z1_2813 = GetK(zs_2785, Add(j_2810, ((V)(1D))));
InvokeC(GetIdx(TL_2779, (((ToNum(i_2801) * 3D) + (ToNum(j_2810) * 7D)) % 5D)), "poly", ref _ic[281], Arr(Arr(Add(x0_2800, ((V)(0.3))), ((V)(HY_2764)), Add(z0_2809, ((V)(0.3)))), Arr(((V)((ToNum(x1_2812) - 0.3))), ((V)(HY_2764)), Add(z0_2809, ((V)(0.3)))), Arr(((V)((ToNum(x1_2812) - 0.3))), ((V)(HY_2764)), ((V)((ToNum(z1_2813) - 0.3)))), Arr(Add(x0_2800, ((V)(0.3))), ((V)(HY_2764)), ((V)((ToNum(z1_2813) - 0.3))))), Y3_40);
return default;
}, 2, "", true));
}, 2, "", true));
Call(speck_55, V.Undef, SP_2780, ((V)(70D)), FnTup((V _arrowThis2822, int _argc2814, V u_2820, V v_2821, V _a2818, V _a2819, V[] _rest2815) => {
return new Tup(((V)(((-63D) + (ToNum(u_2820) * 126D)))), ((V)(HY_2764)), ((V)(((-14D) + (ToNum(v_2821) * 36D)))));
}, 2, "", true), Y3_40, ((V)(0.15)), ((V)(0.4)), R_2760);
Call(speck_55, V.Undef, SPd_2781, ((V)(50D)), FnTup((V _arrowThis2831, int _argc2823, V u_2829, V v_2830, V _a2827, V _a2828, V[] _rest2824) => {
return new Tup(((V)(((-63D) + (ToNum(u_2829) * 126D)))), ((V)(HY_2764)), ((V)(((-14D) + (ToNum(v_2830) * 36D)))));
}, 2, "", true), Y3_40, ((V)(0.12)), ((V)(0.35)), R_2760);
Call(speck_55, V.Undef, SPd_2781, ((V)(24D)), FnTup((V _arrowThis2840, int _argc2832, V u_2838, V v_2839, V _a2836, V _a2837, V[] _rest2833) => {
return new Tup(((V)(((-63D) + (ToNum(u_2838) * 126D)))), ((V)((0.5 + (ToNum(v_2839) * 3D)))), ((V)(23D)));
}, 2, "", true), Z3_41, ((V)(0.15)), ((V)(0.4)), R_2760);
InvokeC(CK_2782, "line", ref _ic[286], Arr(Arr(((V)(6D)), ((V)(HY_2764)), ((V)(22.6))), Arr(((V)(8.4)), ((V)(HY_2764)), ((V)(20D))), Arr(((V)(7.6)), ((V)(HY_2764)), ((V)(17.6))), Arr(((V)(10.4)), ((V)(HY_2764)), ((V)(15.2))), Arr(((V)(11.2)), ((V)(HY_2764)), ((V)(13.4)))), Y3_40, ((V)(0.24)), ((V)(1D)));
InvokeC(InvokeC(CP_2783, "poly", ref _ic[287], Arr(Arr(((V)(47.7)), ((V)(HY_2764)), ((V)(22.7))), Arr(((V)(44.6)), ((V)(HY_2764)), ((V)(22.7))), Arr(((V)(45.6)), ((V)(HY_2764)), ((V)(21.4))), Arr(((V)(47.7)), ((V)(HY_2764)), ((V)(20.6)))), Y3_40), "poly", ref _ic[288], Arr(Arr(((V)(47.7)), ((V)(3.6)), ((V)(23D))), Arr(((V)(44.6)), ((V)(3.6)), ((V)(23D))), Arr(((V)(45.6)), ((V)(2.4)), ((V)(23D))), Arr(((V)(47.7)), ((V)(2D)), ((V)(23D)))), Z3_41);
Call(on_2759, V.Undef, HE_2769, InvokeC(TL_2779, "concat", ref _ic[289], Arr(SP_2780, SPd_2781, CK_2782, CP_2783, Call(ball_13, V.Undef, ((V)((-18D))), ((V)((HY_2764 + 1.35))), ((V)(9D)), ((V)(1.5)), ((V)("#f2efe6")), Call(F__26, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.85))).V)))));
}
PLf_2770 = Call(at_49, V.Undef, o_2758, Arr(((V)((-43D))), ((V)(20D)), ((V)(1D))), MO_2762);
PRt_2771 = Call(at_49, V.Undef, o_2758, Arr(((V)(43D)), ((V)(20D)), ((V)(1D))), MO_2762);
LT_2772 = Call(at_49, V.Undef, o_2758, Arr(((V)(0D)), ((V)(60D)), ((V)(0D))), MO_2762);
if (Truthy(LT_2772)) {
V SM_2841 = default;
V SL_2842 = default;
V NL_2843 = default;
V FD_2844 = default;
V LB_2845 = default;
V BC2_2846 = default;
V RDt_2847 = default;
SM_2841 = Call(dec_44, V.Undef, ((V)("#4a3226")), NewObj(1).Put("op", ((V)(0.55))).V);
SL_2842 = Call(dec_44, V.Undef, ((V)("#f0dcc6")), NewObj(1).Put("op", ((V)(0.45))).V);
NL_2843 = Call(dec_44, V.Undef, ((V)("#8d8780")));
FD_2844 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.1))).V);
Call(spot_46, V.Undef, FD_2844, Arr(((V)((-30D))), ((V)(62D)), ((V)(ZB_2767))), Z3_41, ((V)(18D)), ((V)(8D)), ((V)(0.2)), ((V)(14D)));
Call(spot_46, V.Undef, FD_2844, Arr(((V)((-22D))), ((V)(64D)), ((V)(ZB_2767))), Z3_41, ((V)(9D)), ((V)(4D)), ((V)((-0.1))), ((V)(12D)));
Call(seg_56, V.Undef, SM_2841, Arr(((V)(8D)), ((V)((OY_2763 + 0.4))), ((V)(ZB_2767))), Arr(((V)(8D)), ((V)((MY_2765 - 0.4))), ((V)(ZB_2767))), Z3_41, ((V)(0.25)));
Call(seg_56, V.Undef, SL_2842, Arr(((V)(8.35)), ((V)((OY_2763 + 0.4))), ((V)(ZB_2767))), Arr(((V)(8.35)), ((V)((MY_2765 - 0.4))), ((V)(ZB_2767))), Z3_41, ((V)(0.15)));
InvokeC(Arr(((V)((OY_2763 + 2D))), ((V)((OY_2763 + 9.5))), ((V)((OY_2763 + 17D))), ((V)((OY_2763 + 24.5)))), "forEach", ref _ic[290], Fn((V _arrowThis2855, int _argc2848, V y_2854, V _a2851, V _a2852, V _a2853, V[] _rest2849) => {
Call(spot_46, V.Undef, NL_2843, Arr(((V)(8.9)), y_2854, ((V)(ZB_2767))), Z3_41, ((V)(0.32)), ((V)(0.32)), ((V)(0D)), ((V)(6D)));
Call(spot_46, V.Undef, NL_2843, Arr(((V)((-58.6))), y_2854, ((V)(ZB_2767))), Z3_41, ((V)(0.32)), ((V)(0.32)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
LB_2845 = Call(dec_44, V.Undef, ((V)("#f4f0e6")));
BC2_2846 = Call(dec_44, V.Undef, ((V)("#2a2d34")));
RDt_2847 = Call(dec_44, V.Undef, ((V)("#d9483b")));
InvokeC(LB_2845, "poly", ref _ic[291], Arr(Arr(((V)(44D)), ((V)(57D)), ((V)((-15D)))), Arr(((V)(30D)), ((V)(57D)), ((V)((-15D)))), Arr(((V)(30D)), ((V)(66D)), ((V)((-15D)))), Arr(((V)(44D)), ((V)(66D)), ((V)((-15D))))), mZ_2768);
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis2863, int _argc2856, V i_2862, V _a2859, V _a2860, V _a2861, V[] _rest2857) => {
return Call(seg_56, V.Undef, BC2_2846, Arr(((V)((42.8 - (ToNum(i_2862) * 0.5)))), ((V)(58D)), ((V)((-15D)))), Arr(((V)((42.8 - (ToNum(i_2862) * 0.5)))), ((V)(61D)), ((V)((-15D)))), mZ_2768, ((V)((NumTruthy((ToNum(i_2862) % 3D)) ? 0.14 : 0.28))));
}, 1, "", true));
Call(seg_56, V.Undef, RDt_2847, Arr(((V)(43D)), ((V)(64.6)), ((V)((-15D)))), Arr(((V)(35D)), ((V)(64.6)), ((V)((-15D)))), mZ_2768, ((V)(0.8)));
Call(seg_56, V.Undef, BC2_2846, Arr(((V)(43D)), ((V)(62.7)), ((V)((-15D)))), Arr(((V)(33D)), ((V)(62.7)), ((V)((-15D)))), mZ_2768, ((V)(0.3)));
Call(on_2759, V.Undef, LT_2772, Arr(FD_2844, SM_2841, SL_2842, NL_2843, LB_2845, BC2_2846, RDt_2847));
}
star_2773 = Fn((V _arrowThis2875, int _argc2864, V D_2870, V c_2871, V r1_2872, V r2_2873, V[] _rest2865) => {
V rot_2874 = default;
rot_2874 = (_argc2864 > 4 ? _rest2865[0] : V.Undef);
return InvokeC(D_2870, "poly", ref _ic[292], Call(rep_28, V.Undef, ((V)(10D)), FnTup((V _arrowThis2883, int _argc2876, V i_2882, V _a2879, V _a2880, V _a2881, V[] _rest2877) => {
V a_2884 = default;
V r_2885 = default;
a_2884 = Add(rot_2874, ((V)(((ToNum(i_2882) * PI_17) / 5D))));
r_2885 = (NumTruthy((ToNum(i_2882) % 2D)) ? r2_2873 : r1_2872);
return new Tup(Add(GetIdx(c_2871, 0D), ((V)((FdLibm.Sin(ToNum(a_2884)) * ToNum(r_2885))))), Add(GetIdx(c_2871, 1D), ((V)((FdLibm.Cos(ToNum(a_2884)) * ToNum(r_2885))))), GetIdx(c_2871, 2D));
return default;
}, 1, "", true)), Z3_41);
}, 5, "", true);
InvokeC(Arr(Arr(PLf_2770, ((V)((-1D)))), Arr(PRt_2771, ((V)(1D)))), "forEach", ref _ic[295], Fn((V _arrowThis2897, int _argc2886, V _a2888, V _a2889, V _a2890, V _a2891, V[] _rest2887) => {
V NL_2898 = default;
V SC_2899 = default;
V L2_2900 = default;
V P_2894 = default;
V s_2896 = default;
{ V _t2892 = ListOf(_a2888);
{ V _t2893 = GetIdx(_t2892, 0D);
P_2894 = _t2893; }
{ V _t2895 = GetIdx(_t2892, 1D);
s_2896 = _t2895; }
}
if (!(Truthy(P_2894))) {
return default;
}
NL_2898 = Call(dec_44, V.Undef, ((V)("#8d8780")));
SC_2899 = Call(dec_44, V.Undef, ((V)("#f2d8c4")), NewObj(1).Put("op", ((V)(0.38))).V);
InvokeC(Arr(((V)(8D)), ((V)(20D)), ((V)(32D)), ((V)(42D))), "forEach", ref _ic[293], Fn((V _arrowThis2908, int _argc2901, V y_2907, V _a2904, V _a2905, V _a2906, V[] _rest2902) => {
return Call(spot_46, V.Undef, NL_2898, Arr(((V)((ToNum(s_2896) * 58.6))), y_2907, ((V)(ZB_2767))), Z3_41, ((V)(0.32)), ((V)(0.32)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis2915, int _argc2909, V _a2911, V _a2912, V _a2913, V _a2914, V[] _rest2910) => {
double x_2916 = 0;
double y_2917 = 0;
double a_2918 = 0;
double L_2919 = 0;
x_2916 = (ToNum(s_2896) * (30D + (ToNum(Call(R_2760, V.Undef)) * 28D)));
y_2917 = (5D + (ToNum(Call(R_2760, V.Undef)) * 9D));
a_2918 = ((ToNum(Call(R_2760, V.Undef)) - 0.5) * 0.5);
L_2919 = (1.5 + (ToNum(Call(R_2760, V.Undef)) * 3D));
Call(seg_56, V.Undef, SC_2899, Arr(((V)(x_2916)), ((V)(y_2917)), ((V)(ZB_2767))), Arr(((V)((x_2916 + (FdLibm.Cos(a_2918) * L_2919)))), ((V)((y_2917 + (FdLibm.Sin(a_2918) * L_2919)))), ((V)(ZB_2767))), Z3_41, ((V)(0.25)));
return default;
}, 0, "", true));
L2_2900 = Arr(SC_2899, NL_2898);
if (LtN(s_2896, 0D)) {
V SH2_2920 = default;
V ST2_2921 = default;
SH2_2920 = Call(dec_44, V.Undef, ((V)("#c99a1a")), NewObj(1).Put("op", ((V)(0.7))).V);
ST2_2921 = Call(dec_44, V.Undef, ((V)("#f2c230")));
Call(star_2773, V.Undef, SH2_2920, Arr(((V)((-47.8))), ((V)(27.8)), ((V)(ZB_2767))), ((V)(2.6)), ((V)(1.15)), ((V)(0.15)));
Call(star_2773, V.Undef, ST2_2921, Arr(((V)((-48D))), ((V)(28D)), ((V)((ZB_2767 + 0.02)))), ((V)(2.3)), ((V)(1D)), ((V)(0.15)));
InvokeC(L2_2900, "push", ref _ic[294], SH2_2920, ST2_2921);
}
Call(on_2759, V.Undef, P_2894, L2_2900);
return default;
}, 1, "", true));
side_2774 = Fn((V _arrowThis2933, int _argc2922, V P_2928, V sx_2929, V y0_2930, V y1_2931, V[] _rest2923) => {
V n_2934 = default;
double x_2935 = 0;
V S1_2936 = default;
V S2_2937 = default;
V ED_2938 = default;
V SR_2939 = default;
V SS_2940 = default;
V f_2941 = default;
V z0_2932 = default;
z0_2932 = (_argc2922 > 4 ? _rest2923[0] : V.Undef);
if (!(Truthy(P_2928))) {
return default;
}
n_2934 = Call(mul_36, V.Undef, X3_39, sx_2929);
x_2935 = (ToNum(sx_2929) * 60D);
S1_2936 = Call(dec_44, V.Undef, ((V)("#b6a68c")), NewObj(1).Put("op", ((V)(0.6))).V);
S2_2937 = Call(dec_44, V.Undef, ((V)("#efe6d6")), NewObj(1).Put("op", ((V)(0.6))).V);
ED_2938 = Call(dec_44, V.Undef, ((V)("#f6f1e8")));
SR_2939 = Call(dec_44, V.Undef, ((V)("#8d8780")));
SS_2940 = Call(dec_44, V.Undef, ((V)("#4a4540")));
f_2941 = FnTup((V _arrowThis2950, int _argc2942, V u_2948, V v_2949, V _a2946, V _a2947, V[] _rest2943) => {
return new Tup(((V)(x_2935)), Add(Add(y0_2930, ((V)(0.5))), ((V)((ToNum(u_2948) * ((ToNum(y1_2931) - ToNum(y0_2930)) - 1D))))), Add(Add(z0_2932, ((V)(0.5))), ((V)((ToNum(v_2949) * ((ZF_2766 - ToNum(z0_2932)) - 1D))))));
}, 2, "", true);
Call(speck_55, V.Undef, S1_2936, ((V)(30D)), f_2941, n_2934, ((V)(0.12)), ((V)(0.35)), R_2760);
Call(speck_55, V.Undef, S2_2937, ((V)(20D)), f_2941, n_2934, ((V)(0.12)), ((V)(0.3)), R_2760);
Call(seg_56, V.Undef, ED_2938, Arr(((V)(x_2935)), Add(y0_2930, ((V)(0.2))), ((V)((ZF_2766 - 0.25)))), Arr(((V)(x_2935)), ((V)((ToNum(y1_2931) - 0.2))), ((V)((ZF_2766 - 0.25)))), n_2934, ((V)(0.4)));
InvokeC(Arr(Add(y0_2930, ((V)(4D))), ((V)((ToNum(y1_2931) - 4D)))), "forEach", ref _ic[296], Fn((V _arrowThis2958, int _argc2951, V y_2957, V _a2954, V _a2955, V _a2956, V[] _rest2952) => {
Call(spot_46, V.Undef, SR_2939, Arr(((V)(x_2935)), y_2957, ((V)(0D))), n_2934, ((V)(0.5)), ((V)(0.5)), ((V)(0D)), ((V)(8D)));
Call(seg_56, V.Undef, SS_2940, Arr(((V)(x_2935)), ((V)((ToNum(y_2957) - 0.4))), ((V)(0.3))), Arr(((V)(x_2935)), Add(y_2957, ((V)(0.4))), ((V)((-0.3)))), n_2934, ((V)(0.14)));
return default;
}, 1, "", true));
Call(on_2759, V.Undef, P_2928, Arr(S1_2936, S2_2937, ED_2938, SR_2939, SS_2940));
return default;
}, 5, "", true);
Call(side_2774, V.Undef, PLf_2770, ((V)((-1D))), ((V)(HY_2764)), ((V)(OY_2763)), ((V)((-13D))));
Call(side_2774, V.Undef, LT_2772, ((V)((-1D))), ((V)(OY_2763)), ((V)(MY_2765)), ((V)((-15D))));
Call(side_2774, V.Undef, PRt_2771, ((V)(1D)), ((V)(HY_2764)), ((V)(OY_2763)), ((V)((-13D))));
Call(side_2774, V.Undef, LT_2772, ((V)(1D)), ((V)(OY_2763)), ((V)(MY_2765)), ((V)((-15D))));
BK_2775 = Call(at_49, V.Undef, o_2758, Arr(((V)(0D)), ((V)(20D)), ((V)((-14D)))), ((V)("#1e1c1b")));
if (Truthy(BK_2775)) {
V AR_2959 = default;
V DU_2960 = default;
V SC_2961 = default;
AR_2959 = Call(dec_44, V.Undef, ((V)("#cfc6b6")), NewObj(1).Put("op", ((V)(0.85))).V);
DU_2960 = Call(dec_44, V.Undef, ((V)("#5a5550")), NewObj(1).Put("op", ((V)(0.35))).V);
SC_2961 = Call(dec_44, V.Undef, ((V)("#77716a")), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _ic[298], Fn((V _arrowThis2969, int _argc2962, V x_2968, V _a2965, V _a2966, V _a2967, V[] _rest2963) => {
InvokeC(AR_2959, "poly", ref _ic[297], Arr(Arr(x_2968, ((V)(36D)), ((V)((-15D)))), Arr(((V)((ToNum(x_2968) - 3D))), ((V)(31D)), ((V)((-15D)))), Arr(((V)((ToNum(x_2968) - 1.2))), ((V)(31D)), ((V)((-15D)))), Arr(((V)((ToNum(x_2968) - 1.2))), ((V)(26D)), ((V)((-15D)))), Arr(Add(x_2968, ((V)(1.2))), ((V)(26D)), ((V)((-15D)))), Arr(Add(x_2968, ((V)(1.2))), ((V)(31D)), ((V)((-15D)))), Arr(Add(x_2968, ((V)(3D))), ((V)(31D)), ((V)((-15D))))), mZ_2768);
Call(seg_56, V.Undef, AR_2959, Arr(((V)((ToNum(x_2968) - 4.4))), ((V)(23.4)), ((V)((-15D)))), Arr(Add(x_2968, ((V)(4.4))), ((V)(23.4)), ((V)((-15D)))), mZ_2768, ((V)(0.6)));
Call(seg_56, V.Undef, AR_2959, Arr(((V)((ToNum(x_2968) - 3.4))), ((V)(21.8)), ((V)((-15D)))), Arr(Add(x_2968, ((V)(3.4))), ((V)(21.8)), ((V)((-15D)))), mZ_2768, ((V)(0.5)));
return default;
}, 1, "", true));
Call(speck_55, V.Undef, DU_2960, ((V)(18D)), FnTup((V _arrowThis2978, int _argc2970, V u_2976, V v_2977, V _a2974, V _a2975, V[] _rest2971) => {
return new Tup(((V)(((-24D) + (ToNum(u_2976) * 48D)))), ((V)(((HY_2764 + 0.8) + (ToNum(v_2977) * 10D)))), ((V)((-13D))));
}, 2, "", true), Z3_41, ((V)(0.6)), ((V)(1.6)), R_2760);
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2985, int _argc2979, V _a2981, V _a2982, V _a2983, V _a2984, V[] _rest2980) => {
double x_2986 = 0;
double y_2987 = 0;
double a_2988 = 0;
double L_2989 = 0;
x_2986 = ((-22D) + (ToNum(Call(R_2760, V.Undef)) * 44D));
y_2987 = ((HY_2764 + 2D) + (ToNum(Call(R_2760, V.Undef)) * 30D));
a_2988 = ((ToNum(Call(R_2760, V.Undef)) - 0.5) * 1.2);
L_2989 = (1.5 + (ToNum(Call(R_2760, V.Undef)) * 3D));
Call(seg_56, V.Undef, SC_2961, Arr(((V)(x_2986)), ((V)(y_2987)), ((V)((-13D)))), Arr(((V)((x_2986 + (FdLibm.Cos(a_2988) * L_2989)))), ((V)((y_2987 + (FdLibm.Sin(a_2988) * L_2989)))), ((V)((-13D)))), Z3_41, ((V)(0.2)));
return default;
}, 0, "", true));
Call(on_2759, V.Undef, BK_2775, Arr(DU_2960, SC_2961, AR_2959));
}
MT_2776 = Call(at_49, V.Undef, o_2758, Arr(((V)(0D)), ((V)((MY_2765 + 2D))), ((V)(2D))), ((V)("#a87a4e")));
if (Truthy(MT_2776)) {
double yT_2990 = 0;
V G1_2991 = default;
V G2_2992 = default;
V KN_2993 = default;
V KR_2994 = default;
V WR_2995 = default;
V SC_2996 = default;
V WX_2997 = default;
V BN_2998 = default;
yT_2990 = (MY_2765 + 4D);
G1_2991 = Call(dec_44, V.Undef, ((V)("#7a5232")), NewObj(1).Put("op", ((V)(0.5))).V);
G2_2992 = Call(dec_44, V.Undef, ((V)("#c99c66")), NewObj(1).Put("op", ((V)(0.45))).V);
KN_2993 = Call(dec_44, V.Undef, ((V)("#4a2e18")), NewObj(1).Put("op", ((V)(0.8))).V);
KR_2994 = Call(dec_44, V.Undef, ((V)("#7a5232")), NewObj(1).Put("op", ((V)(0.5))).V);
WR_2995 = Call(dec_44, V.Undef, ((V)("#6a4528")), NewObj(1).Put("op", ((V)(0.35))).V);
SC_2996 = Call(dec_44, V.Undef, ((V)("#e0bb88")), NewObj(1).Put("op", ((V)(0.5))).V);
WX_2997 = Call(dec_44, V.Undef, ((V)("#f4e9d0")));
BN_2998 = Call(dec_44, V.Undef, ((V)("#2e1c10")), NewObj(1).Put("op", ((V)(0.55))).V);
Call(grainX_54, V.Undef, G1_2991, G2_2992, ((V)((-64.6))), ((V)(64.6)), ((V)(yT_2990)), ((V)((-15.6))), ((V)(19.6)), ((V)(14D)), R_2760, ((V)(0.32)));
InvokeC(Arr(Arr(((V)((-18D))), ((V)(10D)), ((V)(1.1))), Arr(((V)(44D)), ((V)((-6D))), ((V)(0.8)))), "forEach", ref _ic[301], Fn((V _arrowThis3012, int _argc2999, V _a3001, V _a3002, V _a3003, V _a3004, V[] _rest3000) => {
V x_3007 = default;
V z_3009 = default;
V a_3011 = default;
{ V _t3005 = ListOf(_a3001);
{ V _t3006 = GetIdx(_t3005, 0D);
x_3007 = _t3006; }
{ V _t3008 = GetIdx(_t3005, 1D);
z_3009 = _t3008; }
{ V _t3010 = GetIdx(_t3005, 2D);
a_3011 = _t3010; }
}
Call(spot_46, V.Undef, KN_2993, Arr(x_3007, ((V)(yT_2990)), z_3009), Y3_40, a_3011, ((V)(0.6)), ((V)(0.1)), ((V)(10D)));
InvokeC(Arr(((V)(1.8)), ((V)(2.8))), "forEach", ref _ic[300], Fn((V _arrowThis3020, int _argc3013, V k_3019, V _a3016, V _a3017, V _a3018, V[] _rest3014) => {
return InvokeC(KR_2994, "line", ref _ic[299], Call(wv_43, V.Undef, ((V)(18D)), FnTup((V _arrowThis3028, int _argc3021, V t_3027, V _a3024, V _a3025, V _a3026, V[] _rest3022) => {
return new Tup(Add(x_3007, ((V)(((FdLibm.Cos(((ToNum(t_3027) * 2D) * PI_17)) * ToNum(a_3011)) * ToNum(k_3019))))), ((V)(yT_2990)), Add(z_3009, ((V)(((FdLibm.Sin(((ToNum(t_3027) * 2D) * PI_17)) * 0.78) * ToNum(k_3019))))));
}, 1, "", true)), Y3_40, ((V)(0.2)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(ringY_51, V.Undef, WR_2995, ((V)((-6D))), ((V)((-4D))), ((V)(3.4)), ((V)(yT_2990)), ((V)(0.45)), ((V)(28D)));
Call(ringY_51, V.Undef, WR_2995, ((V)((-4.6))), ((V)((-3.2))), ((V)(3.3)), ((V)(yT_2990)), ((V)(0.2)), ((V)(28D)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis3035, int _argc3029, V _a3031, V _a3032, V _a3033, V _a3034, V[] _rest3030) => {
double x_3036 = 0;
double z_3037 = 0;
double a_3038 = 0;
double L_3039 = 0;
x_3036 = ((-60D) + (ToNum(Call(R_2760, V.Undef)) * 120D));
z_3037 = ((-12D) + (ToNum(Call(R_2760, V.Undef)) * 28D));
a_3038 = ((ToNum(Call(R_2760, V.Undef)) - 0.5) * 0.6);
L_3039 = (2D + (ToNum(Call(R_2760, V.Undef)) * 4D));
Call(seg_56, V.Undef, SC_2996, Arr(((V)(x_3036)), ((V)(yT_2990)), ((V)(z_3037))), Arr(((V)((x_3036 + (FdLibm.Cos(a_3038) * L_3039)))), ((V)(yT_2990)), ((V)((z_3037 + (FdLibm.Sin(a_3038) * L_3039))))), Y3_40, ((V)(0.18)));
return default;
}, 0, "", true));
InvokeC(WX_2997, "poly", ref _ic[302], Call(rep_28, V.Undef, ((V)(12D)), FnTup((V _arrowThis3047, int _argc3040, V i_3046, V _a3043, V _a3044, V _a3045, V[] _rest3041) => {
double a_3048 = 0;
double r_3049 = 0;
a_3048 = (((ToNum(i_3046) / 12D) * 2D) * PI_17);
r_3049 = ((3.1 + (NumTruthy((ToNum(i_3046) % 3D)) ? 0.4 : (-0.3))) + (SEqN(i_3046, 4D) ? 1.4 : 0D));
return new Tup(((V)((26D + (FdLibm.Cos(a_3048) * r_3049)))), ((V)(yT_2990)), ((V)((4D + (FdLibm.Sin(a_3048) * r_3049)))));
return default;
}, 1, "", true)), Y3_40);
Call(spot_46, V.Undef, BN_2998, Arr(((V)(16D)), ((V)(yT_2990)), ((V)(13D))), Y3_40, ((V)(0.7)), ((V)(0.5)), ((V)(0.4)), ((V)(8D)));
InvokeC(G1_2991, "line", ref _ic[303], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis3057, int _argc3050, V t_3056, V _a3053, V _a3054, V _a3055, V[] _rest3051) => {
return new Tup(((V)(((-64.6) + (129.2 * ToNum(t_3056))))), ((V)(((MY_2765 + 0.6) + (0.2 * FdLibm.Sin((ToNum(t_3056) * 17D)))))), ((V)(20D)));
}, 1, "", true)), Z3_41, ((V)(0.25)), ((V)(1D)));
InvokeC(G2_2992, "line", ref _ic[304], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis3065, int _argc3058, V t_3064, V _a3061, V _a3062, V _a3063, V[] _rest3059) => {
return new Tup(((V)(((-64.6) + (129.2 * ToNum(t_3064))))), ((V)(((MY_2765 + 3.3) + (0.2 * FdLibm.Sin(((ToNum(t_3064) * 13D) + 1D)))))), ((V)(20D)));
}, 1, "", true)), Z3_41, ((V)(0.22)), ((V)(1D)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[306], Fn((V _arrowThis3073, int _argc3066, V s_3072, V _a3069, V _a3070, V _a3071, V[] _rest3067) => {
return Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3081, int _argc3074, V k_3080, V _a3077, V _a3078, V _a3079, V[] _rest3075) => {
return InvokeC(G1_2991, "line", ref _ic[305], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis3089, int _argc3082, V t_3088, V _a3085, V _a3086, V _a3087, V[] _rest3083) => {
return new Tup(((V)((ToNum(s_3072) * 65D))), ((V)(((MY_2765 + 0.5) + (ToNum(t_3088) * 3D)))), ((V)((((-14D) + (ToNum(k_3080) * 11D)) + (FdLibm.Sin((ToNum(t_3088) * PI_17)) * 2.4)))));
}, 1, "", true)), Call(mul_36, V.Undef, X3_39, s_3072), ((V)(0.22)));
}, 1, "", true));
}, 1, "", true));
Call(on_2759, V.Undef, MT_2776, Arr(G1_2991, G2_2992, KR_2994, KN_2993, WR_2995, SC_2996, BN_2998, WX_2997));
}
InvokeC(Arr(Arr(((V)(26D)), ((V)(4D)), ((V)(2.2)), ((V)(5D)), ((V)("#f4e9d0")), ((V)("#fffaf0"))), Arr(((V)(32D)), ((V)(7D)), ((V)(1.8)), ((V)(3.2)), ((V)("#e86f8a")), ((V)("#f6a0b4")))), "forEach", ref _ic[308], Fn((V _arrowThis3109, int _argc3090, V _a3092, V _a3093, V _a3094, V _a3095, V[] _rest3091) => {
V C_3110 = default;
V DR_3111 = default;
V x_3098 = default;
V z_3100 = default;
V r_3102 = default;
V h_3104 = default;
V col_3106 = default;
V dc_3108 = default;
{ V _t3096 = ListOf(_a3092);
{ V _t3097 = GetIdx(_t3096, 0D);
x_3098 = _t3097; }
{ V _t3099 = GetIdx(_t3096, 1D);
z_3100 = _t3099; }
{ V _t3101 = GetIdx(_t3096, 2D);
r_3102 = _t3101; }
{ V _t3103 = GetIdx(_t3096, 3D);
h_3104 = _t3103; }
{ V _t3105 = GetIdx(_t3096, 4D);
col_3106 = _t3105; }
{ V _t3107 = GetIdx(_t3096, 5D);
dc_3108 = _t3107; }
}
C_3110 = Call(at_49, V.Undef, o_2758, Arr(x_3098, ((V)(((MY_2765 + 4D) + (ToNum(h_3104) / 2D)))), z_3100), col_3106);
if (!(Truthy(C_3110))) {
return default;
}
DR_3111 = Call(dec_44, V.Undef, dc_3108, NewObj(1).Put("op", ((V)(0.95))).V);
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis3119, int _argc3112, V i_3118, V _a3115, V _a3116, V _a3117, V[] _rest3113) => {
double a_3120 = 0;
double L_3121 = 0;
V e_3122 = default;
a_3120 = ((0.3 + (ToNum(i_3118) * 1.25)) + (ToNum(Call(R_2760, V.Undef)) * 0.4));
L_3121 = (1D + ((ToNum(Call(R_2760, V.Undef)) * ToNum(h_3104)) * 0.55));
e_3122 = Arr(Add(x_3098, ((V)((FdLibm.Cos(a_3120) * ToNum(r_3102))))), ((V)(((ToNum(Add(((V)((MY_2765 + 4D))), h_3104)) - 0.1) - L_3121))), Add(z_3100, ((V)((FdLibm.Sin(a_3120) * ToNum(r_3102))))));
InvokeC(DR_3111, "line", ref _ic[307], Call(wv_43, V.Undef, ((V)(4D)), FnTup((V _arrowThis3130, int _argc3123, V t_3129, V _a3126, V _a3127, V _a3128, V[] _rest3124) => {
return new Tup(Add(x_3098, ((V)((FdLibm.Cos(a_3120) * ToNum(r_3102))))), ((V)(((ToNum(Add(((V)((MY_2765 + 4D))), h_3104)) - 0.1) - (ToNum(t_3129) * L_3121)))), Add(z_3100, ((V)((FdLibm.Sin(a_3120) * ToNum(r_3102))))));
}, 1, "", true)), Call(cN_42, V.Undef, ((V)(a_3120))), ((V)(0.5)));
Call(spot_46, V.Undef, DR_3111, e_3122, Call(cN_42, V.Undef, ((V)(a_3120))), ((V)(0.32)), ((V)(0.38)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
Call(on_2759, V.Undef, C_3110, Arr(DR_3111));
return default;
}, 1, "", true));
HT_2777 = Call(at_49, V.Undef, o_2758, Arr(((V)(0D)), ((V)((HY_2764 + 10D))), ((V)((-1D)))), ((V)("#ece6da")));
if (Truthy(HT_2777)) {
double yT_3131 = 0;
V YL_3132 = default;
V VT_3133 = default;
V TK_3134 = default;
V RDd_3135 = default;
V BD_3136 = default;
V BT2_3137 = default;
V LD_3138 = default;
V WN_3139 = default;
V WT_3140 = default;
yT_3131 = (HY_2764 + 20D);
YL_3132 = Call(dec_44, V.Undef, ((V)("#c9a868")), NewObj(1).Put("op", ((V)(0.25))).V);
VT_3133 = Call(dec_44, V.Undef, ((V)("#8a847a")), NewObj(1).Put("op", ((V)(0.85))).V);
TK_3134 = Call(dec_44, V.Undef, ((V)("#5a5650")));
RDd_3135 = Call(dec_44, V.Undef, ((V)("#d9483b")));
BD_3136 = Call(dec_44, V.Undef, ((V)("#b9bec4")));
BT2_3137 = Call(dec_44, V.Undef, ((V)("#3a3a3e")), NewObj(1).Put("op", ((V)(0.8))).V);
LD_3138 = Call(dec_44, V.Undef, ((V)("#ff3a2a")), NewObj(1).Put("emit", ((V)(1D))).V);
WN_3139 = Call(dec_44, V.Undef, ((V)("#f2c230")));
WT_3140 = Call(dec_44, V.Undef, ((V)("#2a2a2e")));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis3148, int _argc3141, V i_3147, V _a3144, V _a3145, V _a3146, V[] _rest3142) => {
return Call(seg_56, V.Undef, VT_3133, Arr(((V)((-12D))), ((V)(yT_3131)), ((V)(((-6.4) + (ToNum(i_3147) * 0.8))))), Arr(((V)(12D)), ((V)(yT_3131)), ((V)(((-6.4) + (ToNum(i_3147) * 0.8))))), Y3_40, ((V)(0.4)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis3156, int _argc3149, V i_3155, V _a3152, V _a3153, V _a3154, V[] _rest3150) => {
double a_3157 = 0;
double c_3158 = 0;
double s_3159 = 0;
a_3157 = ((PI_17 * 0.75) + (((ToNum(i_3155) * PI_17) * 1.5) / 8D));
c_3158 = FdLibm.Cos(a_3157);
s_3159 = FdLibm.Sin(a_3157);
Call(seg_56, V.Undef, TK_3134, Arr(((V)((10D + (c_3158 * 2.05)))), ((V)(yT_3131)), ((V)((2D + (s_3159 * 2.05))))), Arr(((V)((10D + (c_3158 * (NumTruthy((ToNum(i_3155) % 4D)) ? 2.5 : 2.8))))), ((V)(yT_3131)), ((V)((2D + (s_3159 * (NumTruthy((ToNum(i_3155) % 4D)) ? 2.5 : 2.8)))))), Y3_40, ((V)(0.16)));
return default;
}, 1, "", true));
Call(spot_46, V.Undef, RDd_3135, Arr(((V)(10D)), ((V)((yT_3131 + 1.4))), ((V)(0.9))), Y3_40, ((V)(0.3)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
Call(spot_46, V.Undef, YL_3132, Arr(((V)(0D)), ((V)(21.8)), ((V)(5D))), Z3_41, ((V)(12D)), ((V)(2D)), ((V)(0D)), ((V)(14D)));
InvokeC(BD_3136, "poly", ref _ic[309], Arr(Arr(((V)((-4D))), ((V)(21D)), ((V)(5D))), Arr(((V)(4D)), ((V)(21D)), ((V)(5D))), Arr(((V)(4D)), ((V)(22.8)), ((V)(5D))), Arr(((V)((-4D))), ((V)(22.8)), ((V)(5D)))), Z3_41);
Call(seg_56, V.Undef, BT2_3137, Arr(((V)((-3.2))), ((V)(21.9)), ((V)(5D))), Arr(((V)(1.4)), ((V)(21.9)), ((V)(5D))), Z3_41, ((V)(0.55)));
Call(spot_46, V.Undef, BT2_3137, Arr(((V)(2.8)), ((V)(21.9)), ((V)(5D))), Z3_41, ((V)(0.4)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
Call(spot_46, V.Undef, LD_3138, Arr(((V)(10D)), ((V)(22D)), ((V)(5D))), Z3_41, ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(8D)));
InvokeC(WN_3139, "poly", ref _ic[310], Arr(Arr(((V)(14D)), ((V)(10D)), ((V)((-4.2)))), Arr(((V)(14D)), ((V)(10D)), ((V)(1.8))), Arr(((V)(14D)), ((V)(15.4)), ((V)((-1.2))))), X3_39);
Call(seg_56, V.Undef, WT_3140, Arr(((V)(14D)), ((V)(11.9)), ((V)((-1.2)))), Arr(((V)(14D)), ((V)(13.9)), ((V)((-1.2)))), X3_39, ((V)(0.4)));
Call(spot_46, V.Undef, WT_3140, Arr(((V)(14D)), ((V)(11D)), ((V)((-1.2)))), X3_39, ((V)(0.24)), ((V)(0.24)), ((V)(0D)), ((V)(6D)));
Call(on_2759, V.Undef, HT_2777, Arr(YL_3132, VT_3133, TK_3134, RDd_3135, BD_3136, BT2_3137, LD_3138, WN_3139, WT_3140));
}
GR_2778 = Call(at_49, V.Undef, o_2758, Arr(((V)(0D)), ((V)((HY_2764 + 9D))), ((V)(5.3))), ((V)("#2b2b2e")), ((V)(0.6)), ((V)(1D)));
if (Truthy(GR_2778)) {
V GW_3160 = default;
GW_3160 = Call(dec_44, V.Undef, ((V)("#a9aeb4")), NewObj(1).Put("op", ((V)(0.9))).V);
Call(rep_28, V.Undef, ((V)(11D)), Fn((V _arrowThis3168, int _argc3161, V i_3167, V _a3164, V _a3165, V _a3166, V[] _rest3162) => {
return Call(seg_56, V.Undef, GW_3160, Arr(((V)(((-10D) + (ToNum(i_3167) * 2D)))), ((V)((HY_2764 + 3.4))), ((V)(5.66))), Arr(((V)(((-10D) + (ToNum(i_3167) * 2D)))), ((V)((HY_2764 + 15.6))), ((V)(5.66))), Z3_41, ((V)(0.22)));
}, 1, "", true));
Call(seg_56, V.Undef, GW_3160, Arr(((V)((-10.6))), ((V)((HY_2764 + 9.5))), ((V)(5.66))), Arr(((V)(10.6)), ((V)((HY_2764 + 9.5))), ((V)(5.66))), Z3_41, ((V)(0.3)));
Call(on_2759, V.Undef, GR_2778, Arr(GW_3160));
}
return default;
}, 3, "", true)));
Set(N_16, "mantel24", Call(ext_50, V.Undef, ((V)("mantel23")), Fn((V _arrowThis3178, int _argc3169, V o_3175, V on_3176, V R_3177, V _a3174, V[] _rest3170) => {
V PNT_3179 = default;
V PL2_3180 = default;
V SL_3181 = default;
double ZF_3182 = 0;
V HR_3183 = default;
V slate_3184 = default;
V FB_3185 = default;
V MP_3186 = default;
V RT_3187 = default;
V PM_3188 = default;
V nF_3189 = default;
V MF_3190 = default;
V FRb_3191 = default;
V SH_3192 = default;
PNT_3179 = ((V)("#f4f1ea"));
PL2_3180 = Call(mix_15, V.Undef, PNT_3179, ((V)("#ffffff")), ((V)(0.4)));
SL_3181 = ((V)("#2c2e33"));
ZF_3182 = 20D;
HR_3183 = Call(at_49, V.Undef, o_3175, Arr(((V)(0D)), ((V)(1.5)), ((V)(6D))), ((V)("#18191c")));
if (Truthy(HR_3183)) {
V W1_3193 = default;
V G1_3194 = default;
V G2_3195 = default;
V AS_3196 = default;
V RF_3197 = default;
V ft_3198 = default;
V ff_3199 = default;
W1_3193 = Call(dec_44, V.Undef, ((V)("#d8dce0")), NewObj(1).Put("op", ((V)(0.75))).V);
G1_3194 = Call(dec_44, V.Undef, ((V)("#5a5e66")), NewObj(1).Put("op", ((V)(0.7))).V);
G2_3195 = Call(dec_44, V.Undef, ((V)("#34373d")), NewObj(1).Put("op", ((V)(0.8))).V);
AS_3196 = Call(dec_44, V.Undef, ((V)("#8a8580")), NewObj(1).Put("op", ((V)(0.28))).V);
RF_3197 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.08))).V);
ft_3198 = FnTup((V _arrowThis3208, int _argc3200, V u_3206, V v_3207, V _a3204, V _a3205, V[] _rest3201) => {
return new Tup(((V)(((-69D) + (ToNum(u_3206) * 138D)))), ((V)(3D)), ((V)(((-19D) + (ToNum(v_3207) * 50D)))));
}, 2, "", true);
ff_3199 = FnTup((V _arrowThis3217, int _argc3209, V u_3215, V v_3216, V _a3213, V _a3214, V[] _rest3210) => {
return new Tup(((V)(((-69D) + (ToNum(u_3215) * 138D)))), ((V)((0.3 + (ToNum(v_3216) * 2.4)))), ((V)(32D)));
}, 2, "", true);
Call(speck_55, V.Undef, G2_3195, ((V)(60D)), ft_3198, Y3_40, ((V)(0.5)), ((V)(1.3)), R_3177);
Call(speck_55, V.Undef, G1_3194, ((V)(80D)), ft_3198, Y3_40, ((V)(0.15)), ((V)(0.45)), R_3177);
Call(speck_55, V.Undef, W1_3193, ((V)(50D)), ft_3198, Y3_40, ((V)(0.08)), ((V)(0.22)), R_3177);
Call(speck_55, V.Undef, G1_3194, ((V)(30D)), ff_3199, Z3_41, ((V)(0.12)), ((V)(0.35)), R_3177);
Call(speck_55, V.Undef, W1_3193, ((V)(16D)), ff_3199, Z3_41, ((V)(0.08)), ((V)(0.2)), R_3177);
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis3224, int _argc3218, V _a3220, V _a3221, V _a3222, V _a3223, V[] _rest3219) => {
return Call(spot_46, V.Undef, AS_3196, Arr(((V)(((-24D) + (ToNum(Call(R_3177, V.Undef)) * 48D)))), ((V)(3D)), ((V)((12D + (ToNum(Call(R_3177, V.Undef)) * 12D))))), Y3_40, ((V)((2D + (ToNum(Call(R_3177, V.Undef)) * 3D)))), ((V)((1D + (ToNum(Call(R_3177, V.Undef)) * 1.4)))), ((V)(((ToNum(Call(R_3177, V.Undef)) - 0.5) * 0.4))), ((V)(10D)));
}, 0, "", true));
InvokeC(InvokeC(RF_3197, "poly", ref _ic[311], Arr(Arr(((V)((-60D))), ((V)(3D)), ((V)(32D))), Arr(((V)((-48D))), ((V)(3D)), ((V)(32D))), Arr(((V)((-38D))), ((V)(3D)), ((V)(22.4))), Arr(((V)((-50D))), ((V)(3D)), ((V)(22.4)))), Y3_40), "poly", ref _ic[312], Arr(Arr(((V)(20D)), ((V)(3D)), ((V)(32D))), Arr(((V)(24D)), ((V)(3D)), ((V)(32D))), Arr(((V)(34D)), ((V)(3D)), ((V)(22.4))), Arr(((V)(30D)), ((V)(3D)), ((V)(22.4)))), Y3_40);
Call(on_3176, V.Undef, HR_3183, Arr(G2_3195, G1_3194, W1_3193, AS_3196, RF_3197));
}
slate_3184 = Fn((V _arrowThis3236, int _argc3225, V P_3231, V x0_3232, V x1_3233, V y0_3234, V[] _rest3226) => {
V C1_3237 = default;
V C2_3238 = default;
V RS_3239 = default;
V MI_3240 = default;
double A_3241 = 0;
double n_3242 = 0;
V y1_3235 = default;
y1_3235 = (_argc3225 > 4 ? _rest3226[0] : V.Undef);
if (!(Truthy(P_3231))) {
return default;
}
C1_3237 = Call(dec_44, V.Undef, ((V)("#1c1e22")), NewObj(1).Put("op", ((V)(0.7))).V);
C2_3238 = Call(dec_44, V.Undef, ((V)("#454951")), NewObj(1).Put("op", ((V)(0.6))).V);
RS_3239 = Call(dec_44, V.Undef, ((V)("#6e5038")), NewObj(1).Put("op", ((V)(0.35))).V);
MI_3240 = Call(dec_44, V.Undef, ((V)("#8a8f98")), NewObj(1).Put("op", ((V)(0.6))).V);
A_3241 = ((ToNum(x1_3233) - ToNum(x0_3232)) * (ToNum(y1_3235) - ToNum(y0_3234)));
n_3242 = Max(3D, Round(((ToNum(y1_3235) - ToNum(y0_3234)) / 2.4)));
Call(rep_28, V.Undef, ((V)(n_3242)), Fn((V _arrowThis3250, int _argc3243, V k_3249, V _a3246, V _a3247, V _a3248, V[] _rest3244) => {
V y_3251 = default;
double ph_3252 = 0;
V x_3253 = default;
y_3251 = Add(Add(y0_3234, ((V)((((ToNum(y1_3235) - ToNum(y0_3234)) * ToNum(Add(k_3249, ((V)(0.5))))) / n_3242)))), ((V)(((ToNum(Call(R_3177, V.Undef)) - 0.5) * 0.6))));
ph_3252 = (ToNum(Call(R_3177, V.Undef)) * 6D);
x_3253 = Add(x0_3232, ((V)((ToNum(Call(R_3177, V.Undef)) * 2D))));
while (LtN(x_3253, (ToNum(x1_3233) - 1D))) {
double L_3254 = 0;
V xa_3255 = default;
L_3254 = Min((ToNum(x1_3233) - ToNum(x_3253)), (2D + (ToNum(Call(R_3177, V.Undef)) * 8D)));
xa_3255 = x_3253;
InvokeC((LtN(Call(R_3177, V.Undef), 0.6) ? C1_3237 : C2_3238), "line", ref _ic[313], Call(wv_43, V.Undef, ((V)(6D)), FnTup((V _arrowThis3263, int _argc3256, V t_3262, V _a3259, V _a3260, V _a3261, V[] _rest3257) => {
return new Tup(Add(xa_3255, ((V)((L_3254 * ToNum(t_3262))))), Add(y_3251, ((V)((0.35 * FdLibm.Sin(((ToNum(Add(xa_3255, ((V)((L_3254 * ToNum(t_3262)))))) * 0.5) + ph_3252)))))), ((V)(ZF_3182)));
}, 1, "", true)), Z3_41, ((V)((0.2 + (ToNum(Call(R_3177, V.Undef)) * 0.3)))), ((V)(1D)));
x_3253 = Add(x_3253, ((V)(((L_3254 + 0.5) + (ToNum(Call(R_3177, V.Undef)) * 3D)))));
}
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(Round((A_3241 / 40D)))), Fn((V _arrowThis3270, int _argc3264, V _a3266, V _a3267, V _a3268, V _a3269, V[] _rest3265) => {
return Call(spot_46, V.Undef, RS_3239, Arr(Add(Add(x0_3232, ((V)(0.6))), ((V)((ToNum(Call(R_3177, V.Undef)) * ((ToNum(x1_3233) - ToNum(x0_3232)) - 1.2))))), Add(Add(y0_3234, ((V)(0.6))), ((V)((ToNum(Call(R_3177, V.Undef)) * ((ToNum(y1_3235) - ToNum(y0_3234)) - 1.2))))), ((V)(ZF_3182))), Z3_41, ((V)((0.4 + (ToNum(Call(R_3177, V.Undef)) * 0.9)))), ((V)((0.3 + (ToNum(Call(R_3177, V.Undef)) * 0.5)))), ((V)((ToNum(Call(R_3177, V.Undef)) * 3D))), ((V)(8D)));
}, 0, "", true));
Call(speck_55, V.Undef, MI_3240, ((V)(Round((A_3241 / 12D)))), FnTup((V _arrowThis3279, int _argc3271, V u_3277, V v_3278, V _a3275, V _a3276, V[] _rest3272) => {
return new Tup(Add(x0_3232, ((V)((ToNum(u_3277) * (ToNum(x1_3233) - ToNum(x0_3232)))))), Add(y0_3234, ((V)((ToNum(v_3278) * (ToNum(y1_3235) - ToNum(y0_3234)))))), ((V)(ZF_3182)));
}, 2, "", true), Z3_41, ((V)(0.08)), ((V)(0.2)), R_3177);
Call(on_3176, V.Undef, P_3231, Arr(RS_3239, C1_3237, C2_3238, MI_3240));
return default;
}, 5, "", true);
Call(slate_3184, V.Undef, Call(at_49, V.Undef, o_3175, Arr(((V)((-34D))), ((V)(20D)), ((V)(0D))), SL_3181), ((V)((-37.6))), ((V)((-31.2))), ((V)(3.6)), ((V)(52.2)));
Call(slate_3184, V.Undef, Call(at_49, V.Undef, o_3175, Arr(((V)(34D)), ((V)(20D)), ((V)(0D))), SL_3181), ((V)(31.2)), ((V)(37.6)), ((V)(3.6)), ((V)(52.2)));
Call(slate_3184, V.Undef, Call(at_49, V.Undef, o_3175, Arr(((V)(0D)), ((V)(57D)), ((V)(0D))), SL_3181), ((V)((-37.6))), ((V)(37.6)), ((V)(53.9)), ((V)(60.6)));
FB_3185 = Call(at_49, V.Undef, o_3175, Arr(((V)(0D)), ((V)(20D)), ((V)((-18.5)))), ((V)("#5e3426")));
if (Truthy(FB_3185)) {
V SO_3280 = default;
V SO2_3281 = default;
SO_3280 = Call(dec_44, V.Undef, ((V)("#0a0605")), NewObj(1).Put("op", ((V)(0.3))).V);
SO2_3281 = Call(dec_44, V.Undef, ((V)("#1a0e0a")), NewObj(1).Put("op", ((V)(0.45))).V);
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis3289, int _argc3282, V i_3288, V _a3285, V _a3286, V _a3287, V[] _rest3283) => {
double x_3290 = 0;
double y0_3291 = 0;
double L_3292 = 0;
double ph_3293 = 0;
x_3290 = (((-24D) + (ToNum(i_3288) * 6D)) + ((ToNum(Call(R_3177, V.Undef)) - 0.5) * 2D));
y0_3291 = (16D + (ToNum(Call(R_3177, V.Undef)) * 6D));
L_3292 = (18D + (ToNum(Call(R_3177, V.Undef)) * 14D));
ph_3293 = (ToNum(Call(R_3177, V.Undef)) * 6D);
InvokeC(SO_3280, "line", ref _ic[314], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis3301, int _argc3294, V t_3300, V _a3297, V _a3298, V _a3299, V[] _rest3295) => {
return new Tup(((V)((x_3290 + (1.4 * FdLibm.Sin(((ToNum(t_3300) * 4D) + ph_3293)))))), ((V)(Min(52.4, (y0_3291 + (L_3292 * ToNum(t_3300)))))), ((V)((-16.9))));
}, 1, "", true)), Z3_41, ((V)((2D + (ToNum(Call(R_3177, V.Undef)) * 2.4)))), ((V)(1D)));
return default;
}, 1, "", true));
Call(speck_55, V.Undef, SO2_3281, ((V)(14D)), FnTup((V _arrowThis3310, int _argc3302, V u_3308, V v_3309, V _a3306, V _a3307, V[] _rest3303) => {
return new Tup(((V)(((-28D) + (ToNum(u_3308) * 56D)))), ((V)((6D + (ToNum(v_3309) * 12D)))), ((V)((-16.9))));
}, 2, "", true), Z3_41, ((V)(0.6)), ((V)(1.6)), R_3177);
Call(on_3176, V.Undef, FB_3185, Arr(SO_3280, SO2_3281));
}
InvokeC(Arr(Arr(((V)("#6a5442")), Arr(((V)((-20D))), ((V)(11D)), ((V)(6D))), Arr(((V)(20D)), ((V)(11D)), ((V)(6D))), ((V)(2.6))), Arr(((V)("#5e4a3a")), Arr(((V)((-18D))), ((V)(11.2)), ((V)((-6D)))), Arr(((V)(19D)), ((V)(11.6)), ((V)((-6D)))), ((V)(2.8))), Arr(((V)("#725a46")), Arr(((V)((-12D))), ((V)(16.6)), ((V)((-4D)))), Arr(((V)(14D)), ((V)(16D)), ((V)(3D))), ((V)(2.2)))), "forEach", ref _ic[321], Fn((V _arrowThis3326, int _argc3311, V _a3313, V _a3314, V _a3315, V _a3316, V[] _rest3312) => {
V L_3327 = default;
V u_3328 = default;
V e2_3329 = default;
V e1_3330 = default;
double len_3331 = 0;
V P_3332 = default;
V BK2_3333 = default;
V BH_3334 = default;
V AS_3335 = default;
V EM_3336 = default;
V col_3319 = default;
V a_3321 = default;
V b_3323 = default;
V r_3325 = default;
{ V _t3317 = ListOf(_a3313);
{ V _t3318 = GetIdx(_t3317, 0D);
col_3319 = _t3318; }
{ V _t3320 = GetIdx(_t3317, 1D);
a_3321 = _t3320; }
{ V _t3322 = GetIdx(_t3317, 2D);
b_3323 = _t3322; }
{ V _t3324 = GetIdx(_t3317, 3D);
r_3325 = _t3324; }
}
L_3327 = Call(at_49, V.Undef, o_3175, Call(mul_36, V.Undef, Call(add_34, V.Undef, a_3321, b_3323), ((V)(0.5))), col_3319);
if (!(Truthy(L_3327))) {
return default;
}
u_3328 = Call(nz_38, V.Undef, Call(sub_35, V.Undef, b_3323, a_3321));
e2_3329 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, u_3328, Y3_40));
e1_3330 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, e2_3329, u_3328));
len_3331 = Hypot((ToNum(GetIdx(b_3323, 0D)) - ToNum(GetIdx(a_3321, 0D))), (ToNum(GetIdx(b_3323, 1D)) - ToNum(GetIdx(a_3321, 1D))), (ToNum(GetIdx(b_3323, 2D)) - ToNum(GetIdx(a_3321, 2D))));
P_3332 = FnTup((V _arrowThis3345, int _argc3337, V t_3343, V th_3344, V _a3341, V _a3342, V[] _rest3338) => {
V n_3346 = default;
n_3346 = Call(add_34, V.Undef, Call(mul_36, V.Undef, e1_3330, ((V)(FdLibm.Cos(ToNum(th_3344))))), Call(mul_36, V.Undef, e2_3329, ((V)(FdLibm.Sin(ToNum(th_3344))))));
return new Tup(Call(add_34, V.Undef, Call(add_34, V.Undef, a_3321, Call(mul_36, V.Undef, u_3328, ((V)((ToNum(t_3343) * len_3331))))), Call(mul_36, V.Undef, n_3346, r_3325)), n_3346);
return default;
}, 2, "", true);
BK2_3333 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_3319, ((V)(0.62))), NewObj(1).Put("op", ((V)(0.8))).V);
BH_3334 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_3319, ((V)(1.35))), NewObj(1).Put("op", ((V)(0.55))).V);
AS_3335 = Call(dec_44, V.Undef, ((V)("#e8e2d8")), NewObj(1).Put("op", ((V)(0.75))).V);
EM_3336 = Call(dec_44, V.Undef, ((V)("#ff7a2a")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.9))).V);
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis3354, int _argc3347, V i_3353, V _a3350, V _a3351, V _a3352, V[] _rest3348) => {
double th_3355 = 0;
double t0_3356 = 0;
double t1_3357 = 0;
V Q_3358 = default;
th_3355 = ((((-PI_17) * 0.7) + (((ToNum(i_3353) * PI_17) * 1.4) / 8D)) + ((ToNum(Call(R_3177, V.Undef)) - 0.5) * 0.2));
t0_3356 = (0.04 + (ToNum(Call(R_3177, V.Undef)) * 0.2));
t1_3357 = (0.75 + (ToNum(Call(R_3177, V.Undef)) * 0.2));
Q_3358 = Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis3366, int _argc3359, V s_3365, V _a3362, V _a3363, V _a3364, V[] _rest3360) => {
return CallT(P_3332, V.Undef, ((V)((t0_3356 + ((t1_3357 - t0_3356) * ToNum(s_3365))))), ((V)((th_3355 + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ToNum(s_3365) * 9D))), i_3353))))))));
}, 1, "", true));
InvokeC((NumTruthy((ToNum(i_3353) % 2D)) ? BH_3334 : BK2_3333), "line", ref _ic[317], InvokeC(Q_3358, "map", ref _ic[315], Fn((V _arrowThis3374, int _argc3367, V q_3373, V _a3370, V _a3371, V _a3372, V[] _rest3368) => {
return GetIdx(q_3373, 0D);
}, 1, "", true)), InvokeC(Q_3358, "map", ref _ic[316], Fn((V _arrowThis3382, int _argc3375, V q_3381, V _a3378, V _a3379, V _a3380, V[] _rest3376) => {
return GetIdx(q_3381, 1D);
}, 1, "", true)), ((V)((0.3 + (ToNum(Call(R_3177, V.Undef)) * 0.25)))), ((V)(1D)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis3389, int _argc3383, V _a3385, V _a3386, V _a3387, V _a3388, V[] _rest3384) => {
V p_3390 = default;
V n_3391 = default;
{ Tup _t3392 = CallT(P_3332, V.Undef, ((V)((0.1 + (ToNum(Call(R_3177, V.Undef)) * 0.8)))), ((V)(((ToNum(Call(R_3177, V.Undef)) - 0.5) * 0.9)))).Listed();
p_3390 = _t3392.Get(0);
n_3391 = _t3392.Get(1);
}
Call(spot_46, V.Undef, AS_3335, p_3390, n_3391, ((V)((0.8 + (ToNum(Call(R_3177, V.Undef)) * 1.2)))), ((V)((0.4 + (ToNum(Call(R_3177, V.Undef)) * 0.5)))), ((V)(0D)), ((V)(8D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3400, int _argc3393, V i_3399, V _a3396, V _a3397, V _a3398, V[] _rest3394) => {
double t_3401 = 0;
V Q_3402 = default;
t_3401 = ((0.2 + (ToNum(i_3399) * 0.26)) + (ToNum(Call(R_3177, V.Undef)) * 0.06));
Q_3402 = Call(wv_43, V.Undef, ((V)(5D)), FnTup((V _arrowThis3410, int _argc3403, V s_3409, V _a3406, V _a3407, V _a3408, V[] _rest3404) => {
return CallT(P_3332, V.Undef, ((V)((t_3401 + (ToNum(s_3409) * 0.08)))), ((V)(((PI_17 * 0.58) + (ToNum(s_3409) * 0.3)))));
}, 1, "", true));
InvokeC(EM_3336, "line", ref _ic[320], InvokeC(Q_3402, "map", ref _ic[318], Fn((V _arrowThis3418, int _argc3411, V q_3417, V _a3414, V _a3415, V _a3416, V[] _rest3412) => {
return GetIdx(q_3417, 0D);
}, 1, "", true)), InvokeC(Q_3402, "map", ref _ic[319], Fn((V _arrowThis3426, int _argc3419, V q_3425, V _a3422, V _a3423, V _a3424, V[] _rest3420) => {
return GetIdx(q_3425, 1D);
}, 1, "", true)), ((V)(0.28)), ((V)(1D)));
return default;
}, 1, "", true));
Call(on_3176, V.Undef, L_3327, Arr(BK2_3333, BH_3334, AS_3335, EM_3336));
return default;
}, 1, "", true));
MP_3186 = Arr(((V)(0D)), ((V)(92D)), ((V)((-16D))));
RT_3187 = Call(rotF_21, V.Undef, X3_39, ((V)((-0.06))));
PM_3188 = Fn((V _arrowThis3434, int _argc3427, V v_3433, V _a3430, V _a3431, V _a3432, V[] _rest3428) => {
return Call(rp_32, V.Undef, RT_3187, MP_3186, v_3433);
}, 1, "", true);
nF_3189 = Call(RT_3187, V.Undef, Z3_41);
MF_3190 = Call(at_49, V.Undef, o_3175, Call(PM_3188, V.Undef, Arr(((V)(0D)), ((V)(112D)), ((V)((-17D))))), ((V)("#c9a04a")));
if (Truthy(MF_3190)) {
V HL_3435 = default;
V DK_3436 = default;
V FX2_3437 = default;
double z_3438 = 0;
V rl_3439 = default;
V bead_3440 = default;
HL_3435 = Call(dec_44, V.Undef, ((V)("#f6dc8a")), NewObj(1).Put("op", ((V)(0.9))).V);
DK_3436 = Call(dec_44, V.Undef, ((V)("#7a5a22")), NewObj(1).Put("op", ((V)(0.75))).V);
FX2_3437 = Call(dec_44, V.Undef, ((V)("#8a7a5a")), NewObj(1).Put("op", ((V)(0.3))).V);
z_3438 = (-16D);
rl_3439 = Fn((V _arrowThis3453, int _argc3441, V D_3447, V x0_3448, V y0_3449, V x1_3450, V[] _rest3442) => {
V y1_3451 = default;
V w_3452 = default;
y1_3451 = (_argc3441 > 4 ? _rest3442[0] : V.Undef);
w_3452 = (_argc3441 > 5 ? _rest3442[1] : V.Undef);
InvokeC(Arr(Arr(x0_3448, y0_3449, x1_3450, y0_3449), Arr(x1_3450, y0_3449, x1_3450, y1_3451), Arr(x1_3450, y1_3451, x0_3448, y1_3451), Arr(x0_3448, y1_3451, x0_3448, y0_3449)), "forEach", ref _ic[322], Fn((V _arrowThis3469, int _argc3454, V _a3456, V _a3457, V _a3458, V _a3459, V[] _rest3455) => {
V a_3462 = default;
V b_3464 = default;
V c_3466 = default;
V d_3468 = default;
{ V _t3460 = ListOf(_a3456);
{ V _t3461 = GetIdx(_t3460, 0D);
a_3462 = _t3461; }
{ V _t3463 = GetIdx(_t3460, 1D);
b_3464 = _t3463; }
{ V _t3465 = GetIdx(_t3460, 2D);
c_3466 = _t3465; }
{ V _t3467 = GetIdx(_t3460, 3D);
d_3468 = _t3467; }
}
return Call(seg_56, V.Undef, D_3447, Call(PM_3188, V.Undef, Arr(a_3462, b_3464, ((V)(z_3438)))), Call(PM_3188, V.Undef, Arr(c_3466, d_3468, ((V)(z_3438)))), nF_3189, w_3452);
}, 1, "", true));
return default;
}, 6, "", true);
Call(rl_3439, V.Undef, DK_3436, ((V)((-20.4))), ((V)(94.6)), ((V)(20.4)), ((V)(129.4)), ((V)(0.4)));
Call(rl_3439, V.Undef, HL_3435, ((V)((-22.6))), ((V)(92.4)), ((V)(22.6)), ((V)(131.6)), ((V)(0.3)));
Call(rl_3439, V.Undef, DK_3436, ((V)((-22.1))), ((V)(92.9)), ((V)(22.1)), ((V)(131.1)), ((V)(0.16)));
bead_3440 = Fn((V _arrowThis3478, int _argc3470, V x_3476, V y_3477, V _a3474, V _a3475, V[] _rest3471) => {
Call(spot_46, V.Undef, DK_3436, Call(PM_3188, V.Undef, Arr(Add(x_3476, ((V)(0.12))), ((V)((ToNum(y_3477) - 0.12))), ((V)(z_3438)))), nF_3189, ((V)(0.36)), ((V)(0.36)), ((V)(0D)), ((V)(6D)));
Call(spot_46, V.Undef, HL_3435, Call(PM_3188, V.Undef, Arr(x_3476, y_3477, ((V)(z_3438)))), nF_3189, ((V)(0.3)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
return default;
}, 2, "", true);
Call(rep_28, V.Undef, ((V)(19D)), Fn((V _arrowThis3486, int _argc3479, V i_3485, V _a3482, V _a3483, V _a3484, V[] _rest3480) => {
double x_3487 = 0;
x_3487 = ((-18D) + (ToNum(i_3485) * 2D));
Call(bead_3440, V.Undef, ((V)(x_3487)), ((V)(93.5)));
Call(bead_3440, V.Undef, ((V)(x_3487)), ((V)(130.5)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(16D)), Fn((V _arrowThis3495, int _argc3488, V i_3494, V _a3491, V _a3492, V _a3493, V[] _rest3489) => {
double y_3496 = 0;
y_3496 = (97D + (ToNum(i_3494) * 2.05));
Call(bead_3440, V.Undef, ((V)((-21.5))), ((V)(y_3496)));
Call(bead_3440, V.Undef, ((V)(21.5)), ((V)(y_3496)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-21.5))), ((V)(93.5))), Arr(((V)(21.5)), ((V)(93.5))), Arr(((V)((-21.5))), ((V)(130.5))), Arr(((V)(21.5)), ((V)(130.5)))), "forEach", ref _ic[323], Fn((V _arrowThis3508, int _argc3497, V _a3499, V _a3500, V _a3501, V _a3502, V[] _rest3498) => {
V x_3505 = default;
V y_3507 = default;
{ V _t3503 = ListOf(_a3499);
{ V _t3504 = GetIdx(_t3503, 0D);
x_3505 = _t3504; }
{ V _t3506 = GetIdx(_t3503, 1D);
y_3507 = _t3506; }
}
Call(spot_46, V.Undef, DK_3436, Call(PM_3188, V.Undef, Arr(Add(x_3505, ((V)(0.2))), ((V)((ToNum(y_3507) - 0.2))), ((V)(z_3438)))), nF_3189, ((V)(1.3)), ((V)(1.3)), ((V)(0D)), ((V)(10D)));
Call(spot_46, V.Undef, HL_3435, Call(PM_3188, V.Undef, Arr(x_3505, y_3507, ((V)(z_3438)))), nF_3189, ((V)(1.15)), ((V)(1.15)), ((V)(0D)), ((V)(10D)));
Call(spot_46, V.Undef, DK_3436, Call(PM_3188, V.Undef, Arr(x_3505, y_3507, ((V)(z_3438)))), nF_3189, ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-18D))), ((V)(97D)), ((V)(2.4))), Arr(((V)(17D)), ((V)(127D)), ((V)(2D))), Arr(((V)((-16.6))), ((V)(126.6)), ((V)(1.2))), Arr(((V)(18D)), ((V)(98.6)), ((V)(1.4)))), "forEach", ref _ic[324], Fn((V _arrowThis3522, int _argc3509, V _a3511, V _a3512, V _a3513, V _a3514, V[] _rest3510) => {
V x_3517 = default;
V y_3519 = default;
V r2_3521 = default;
{ V _t3515 = ListOf(_a3511);
{ V _t3516 = GetIdx(_t3515, 0D);
x_3517 = _t3516; }
{ V _t3518 = GetIdx(_t3515, 1D);
y_3519 = _t3518; }
{ V _t3520 = GetIdx(_t3515, 2D);
r2_3521 = _t3520; }
}
return Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis3529, int _argc3523, V _a3525, V _a3526, V _a3527, V _a3528, V[] _rest3524) => {
return Call(spot_46, V.Undef, FX2_3437, Call(PM_3188, V.Undef, Arr(Add(x_3517, ((V)((((ToNum(Call(R_3177, V.Undef)) - 0.5) * ToNum(r2_3521)) * 2D)))), Add(y_3519, ((V)((((ToNum(Call(R_3177, V.Undef)) - 0.5) * ToNum(r2_3521)) * 2D)))), ((V)((-15.9))))), nF_3189, ((V)((0.3 + (ToNum(Call(R_3177, V.Undef)) * 0.6)))), ((V)((0.3 + (ToNum(Call(R_3177, V.Undef)) * 0.5)))), ((V)((ToNum(Call(R_3177, V.Undef)) * 3D))), ((V)(8D)));
}, 0, "", true));
}, 1, "", true));
Call(on_3176, V.Undef, MF_3190, Arr(FX2_3437, DK_3436, HL_3435));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[326], Fn((V _arrowThis3537, int _argc3530, V sg_3536, V _a3533, V _a3534, V _a3535, V[] _rest3531) => {
V P_3538 = default;
double x_3539 = 0;
V n_3540 = default;
V SD_3541 = default;
V HL_3542 = default;
V SC_3543 = default;
V CK_3544 = default;
V pr_3545 = default;
P_3538 = Call(at_49, V.Undef, o_3175, Arr(((V)((ToNum(sg_3536) * 51.5))), ((V)(30D)), ((V)(0D))), PNT_3179);
if (!(Truthy(P_3538))) {
return default;
}
x_3539 = (ToNum(sg_3536) * 65D);
n_3540 = Call(mul_36, V.Undef, X3_39, sg_3536);
SD_3541 = Call(dec_44, V.Undef, ((V)("#c9c4ba")), NewObj(1).Put("op", ((V)(0.75))).V);
HL_3542 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.9))).V);
SC_3543 = Call(dec_44, V.Undef, ((V)("#9a958c")), NewObj(1).Put("op", ((V)(0.35))).V);
CK_3544 = Call(dec_44, V.Undef, ((V)("#a8a398")), NewObj(1).Put("op", ((V)(0.5))).V);
pr_3545 = Fn((V _arrowThis3558, int _argc3546, V D_3552, V z0_3553, V y0_3554, V z1_3555, V[] _rest3547) => {
V y1_3556 = default;
V w_3557 = default;
y1_3556 = (_argc3546 > 4 ? _rest3547[0] : V.Undef);
w_3557 = (_argc3546 > 5 ? _rest3547[1] : V.Undef);
Call(seg_56, V.Undef, D_3552, Arr(((V)(x_3539)), y0_3554, z0_3553), Arr(((V)(x_3539)), y0_3554, z1_3555), n_3540, w_3557);
Call(seg_56, V.Undef, D_3552, Arr(((V)(x_3539)), y1_3556, z0_3553), Arr(((V)(x_3539)), y1_3556, z1_3555), n_3540, w_3557);
Call(seg_56, V.Undef, D_3552, Arr(((V)(x_3539)), y0_3554, z0_3553), Arr(((V)(x_3539)), y1_3556, z0_3553), n_3540, w_3557);
Call(seg_56, V.Undef, D_3552, Arr(((V)(x_3539)), y0_3554, z1_3555), Arr(((V)(x_3539)), y1_3556, z1_3555), n_3540, w_3557);
return default;
}, 6, "", true);
Call(pr_3545, V.Undef, SD_3541, ((V)((-15D))), ((V)(13D)), ((V)(15D)), ((V)(53D)), ((V)(0.5)));
Call(pr_3545, V.Undef, HL_3542, ((V)((-14.4))), ((V)(13.6)), ((V)(14.4)), ((V)(52.4)), ((V)(0.3)));
Call(seg_56, V.Undef, SD_3541, Arr(((V)(x_3539)), ((V)(9D)), ((V)((-19.6)))), Arr(((V)(x_3539)), ((V)(9D)), ((V)(19.6))), n_3540, ((V)(0.4)));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis3565, int _argc3559, V _a3561, V _a3562, V _a3563, V _a3564, V[] _rest3560) => {
double xx_3566 = 0;
double y_3567 = 0;
double a_3568 = 0;
double L_3569 = 0;
xx_3566 = ((ToNum(sg_3536) * 51.5) + ((ToNum(Call(R_3177, V.Undef)) - 0.5) * 18D));
y_3567 = (3.6 + (ToNum(Call(R_3177, V.Undef)) * 4D));
a_3568 = ((ToNum(Call(R_3177, V.Undef)) - 0.5) * 0.6);
L_3569 = (1.4 + (ToNum(Call(R_3177, V.Undef)) * 2.6));
Call(seg_56, V.Undef, SC_3543, Arr(((V)(xx_3566)), ((V)(y_3567)), ((V)(22.2))), Arr(((V)((xx_3566 + (FdLibm.Cos(a_3568) * L_3569)))), ((V)((y_3567 + (FdLibm.Sin(a_3568) * L_3569)))), ((V)(22.2))), Z3_41, ((V)(0.3)));
return default;
}, 0, "", true));
InvokeC(CK_3544, "line", ref _ic[325], Arr(Arr(((V)(x_3539)), ((V)(40D)), ((V)((-8D)))), Arr(((V)(x_3539)), ((V)(37.6)), ((V)((-6.4)))), Arr(((V)(x_3539)), ((V)(36.2)), ((V)((-7.6)))), Arr(((V)(x_3539)), ((V)(33D)), ((V)((-5.8))))), n_3540, ((V)(0.14)));
Call(on_3176, V.Undef, P_3538, Arr(SD_3541, HL_3542, SC_3543, CK_3544));
return default;
}, 1, "", true));
FRb_3191 = Call(at_49, V.Undef, o_3175, Arr(((V)(0D)), ((V)(70D)), ((V)(0D))), PNT_3179);
if (Truthy(FRb_3191)) {
V SW_3570 = default;
V SS_3571 = default;
V CR2_3572 = default;
SW_3570 = Call(dec_44, V.Undef, PL2_3180);
SS_3571 = Call(dec_44, V.Undef, ((V)("#bdb6a8")), NewObj(1).Put("op", ((V)(0.85))).V);
CR2_3572 = Call(dec_44, V.Undef, ((V)("#b8b2a6")), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[331], Fn((V _arrowThis3580, int _argc3573, V sg_3579, V _a3576, V _a3577, V _a3578, V[] _rest3574) => {
V A_3581 = default;
A_3581 = Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis3589, int _argc3582, V t_3588, V _a3585, V _a3586, V _a3587, V[] _rest3583) => {
return new Tup(((V)((ToNum(sg_3579) * (22D + (16D * ToNum(t_3588)))))), ((V)((82D - (6.5 * FdLibm.Sin((PI_17 * ToNum(t_3588))))))), ((V)(ZF_3182)));
}, 1, "", true));
InvokeC(SS_3571, "line", ref _ic[328], InvokeC(A_3581, "map", ref _ic[327], FnTup((V _arrowThis3597, int _argc3590, V p_3596, V _a3593, V _a3594, V _a3595, V[] _rest3591) => {
return new Tup(GetIdx(p_3596, 0D), ((V)((ToNum(GetIdx(p_3596, 1D)) - 0.7))), ((V)(ZF_3182)));
}, 1, "", true)), Z3_41, ((V)(1.7)), ((V)(1D)));
InvokeC(SW_3570, "line", ref _ic[329], A_3581, Z3_41, ((V)(1.8)), ((V)(1D)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis3605, int _argc3598, V k_3604, V _a3601, V _a3602, V _a3603, V[] _rest3599) => {
V p_3606 = default;
p_3606 = GetIdx(A_3581, ((1D + (ToNum(k_3604) * 2D)) + 1D));
Call(seg_56, V.Undef, SS_3571, Arr(((V)((ToNum(GetIdx(p_3606, 0D)) - 0.6))), Add(GetIdx(p_3606, 1D), ((V)(0.7))), ((V)(ZF_3182))), Arr(Add(GetIdx(p_3606, 0D), ((V)(0.6))), ((V)((ToNum(GetIdx(p_3606, 1D)) - 0.7))), ((V)(ZF_3182))), Z3_41, ((V)(0.25)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(22D)), ((V)(38D))), "forEach", ref _ic[330], Fn((V _arrowThis3614, int _argc3607, V x0_3613, V _a3610, V _a3611, V _a3612, V[] _rest3608) => {
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3622, int _argc3615, V j_3621, V _a3618, V _a3619, V _a3620, V[] _rest3616) => {
double y_3623 = 0;
y_3623 = (80D - (ToNum(j_3621) * 2.2));
Call(spot_46, V.Undef, SS_3571, Arr(((V)(((ToNum(sg_3579) * ToNum(x0_3613)) + 0.2))), ((V)((y_3623 - 0.3))), ((V)(ZF_3182))), Z3_41, ((V)((0.8 - (ToNum(j_3621) * 0.15)))), ((V)((0.95 - (ToNum(j_3621) * 0.15)))), ((V)(0D)), ((V)(8D)));
Call(spot_46, V.Undef, SW_3570, Arr(((V)((ToNum(sg_3579) * ToNum(x0_3613)))), ((V)(y_3623)), ((V)(ZF_3182))), Z3_41, ((V)((0.72 - (ToNum(j_3621) * 0.15)))), ((V)((0.88 - (ToNum(j_3621) * 0.15)))), ((V)(0D)), ((V)(8D)));
return default;
}, 1, "", true));
Call(spot_46, V.Undef, SS_3571, Arr(((V)(((ToNum(sg_3579) * ToNum(x0_3613)) + 0.2))), ((V)(82.3)), ((V)(ZF_3182))), Z3_41, ((V)(1.3)), ((V)(0.9)), ((V)(0D)), ((V)(10D)));
Call(spot_46, V.Undef, SW_3570, Arr(((V)((ToNum(sg_3579) * ToNum(x0_3613)))), ((V)(82.6)), ((V)(ZF_3182))), Z3_41, ((V)(1.2)), ((V)(0.8)), ((V)(0D)), ((V)(10D)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis3630, int _argc3624, V _a3626, V _a3627, V _a3628, V _a3629, V[] _rest3625) => {
double x_3631 = 0;
double y_3632 = 0;
x_3631 = ((-38D) + (ToNum(Call(R_3177, V.Undef)) * 76D));
y_3632 = (62D + (ToNum(Call(R_3177, V.Undef)) * 3D));
InvokeC(CR2_3572, "line", ref _ic[332], Call(wv_43, V.Undef, ((V)(4D)), FnTup((V _arrowThis3640, int _argc3633, V t_3639, V _a3636, V _a3637, V _a3638, V[] _rest3634) => {
return new Tup(((V)((x_3631 + (ToNum(t_3639) * 3D)))), ((V)((y_3632 + (((((ToNum(t_3639) * 4D) % 2D) > 1D) ? 0.4 : (-0.4)) * ToNum(Add(Call(R_3177, V.Undef), ((V)(0.3)))))))), ((V)(ZF_3182)));
}, 1, "", true)), Z3_41, ((V)(0.12)));
return default;
}, 0, "", true));
Call(on_3176, V.Undef, FRb_3191, Arr(SS_3571, SW_3570, CR2_3572));
}
SH_3192 = Call(at_49, V.Undef, o_3175, Arr(((V)(0D)), ((V)(90D)), ((V)(2D))), PL2_3180);
if (Truthy(SH_3192)) {
V G_3641 = default;
V WX_3642 = default;
V WXs_3643 = default;
G_3641 = Call(dec_44, V.Undef, ((V)("#d8d2c6")), NewObj(1).Put("op", ((V)(0.28))).V);
WX_3642 = Call(dec_44, V.Undef, ((V)("#fbf6ea")));
WXs_3643 = Call(dec_44, V.Undef, ((V)("#d8d0c0")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(grainX_54, V.Undef, G_3641, G_3641, ((V)((-69D))), ((V)(69D)), ((V)(92D)), ((V)((-20D))), ((V)(24D)), ((V)(10D)), R_3177, ((V)(0.25)));
InvokeC(Arr(((V)((-54D))), ((V)(54D))), "forEach", ref _ic[333], Fn((V _arrowThis3651, int _argc3644, V x_3650, V _a3647, V _a3648, V _a3649, V[] _rest3645) => {
return Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3658, int _argc3652, V _a3654, V _a3655, V _a3656, V _a3657, V[] _rest3653) => {
double a_3659 = 0;
V c_3660 = default;
a_3659 = ((ToNum(Call(R_3177, V.Undef)) * 2D) * PI_17);
c_3660 = Arr(Add(x_3650, ((V)((FdLibm.Cos(a_3659) * 4.4)))), ((V)(92D)), ((V)((6D + (FdLibm.Sin(a_3659) * 4.4)))));
Call(spot_46, V.Undef, WXs_3643, c_3660, Y3_40, ((V)(0.9)), ((V)(0.7)), ((V)(a_3659)), ((V)(8D)));
Call(spot_46, V.Undef, WX_3642, c_3660, Y3_40, ((V)(0.72)), ((V)(0.55)), ((V)(a_3659)), ((V)(8D)));
return default;
}, 0, "", true));
}, 1, "", true));
Call(on_3176, V.Undef, SH_3192, Arr(G_3641, WXs_3643, WX_3642));
}
InvokeC(Arr(((V)((-54D))), ((V)(54D))), "forEach", ref _ic[336], Fn((V _arrowThis3668, int _argc3661, V x_3667, V _a3664, V _a3665, V _a3666, V[] _rest3662) => {
V C_3669 = default;
V DR_3670 = default;
V DS_3671 = default;
C_3669 = Call(at_49, V.Undef, o_3175, Arr(x_3667, ((V)(111D)), ((V)(6D))), ((V)("#f8f2e4")));
if (!(Truthy(C_3669))) {
return default;
}
DR_3670 = Call(dec_44, V.Undef, ((V)("#fffcf4")));
DS_3671 = Call(dec_44, V.Undef, ((V)("#e0d6c4")), NewObj(1).Put("op", ((V)(0.75))).V);
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis3679, int _argc3672, V i_3678, V _a3675, V _a3676, V _a3677, V[] _rest3673) => {
double a_3680 = 0;
double L_3681 = 0;
V pa_3682 = default;
a_3680 = ((0.4 + (ToNum(i_3678) * 1.6)) + (ToNum(Call(R_3177, V.Undef)) * 0.5));
L_3681 = (1.4 + (ToNum(Call(R_3177, V.Undef)) * 4D));
pa_3682 = FnTup((V _arrowThis3691, int _argc3683, V aa_3689, V t_3690, V _a3687, V _a3688, V[] _rest3684) => {
return new Tup(Add(x_3667, ((V)((FdLibm.Cos(ToNum(aa_3689)) * 1.4)))), ((V)((116.9 - (ToNum(t_3690) * L_3681)))), ((V)((6D + (FdLibm.Sin(ToNum(aa_3689)) * 1.4)))));
}, 2, "", true);
InvokeC(DS_3671, "line", ref _ic[334], Call(wv_43, V.Undef, ((V)(4D)), FnTup((V _arrowThis3699, int _argc3692, V t_3698, V _a3695, V _a3696, V _a3697, V[] _rest3693) => {
return CallT(pa_3682, V.Undef, ((V)((a_3680 + 0.12))), t_3698);
}, 1, "", true)), Call(cN_42, V.Undef, ((V)((a_3680 + 0.12)))), ((V)(0.45)));
InvokeC(DR_3670, "line", ref _ic[335], Call(wv_43, V.Undef, ((V)(4D)), FnTup((V _arrowThis3707, int _argc3700, V t_3706, V _a3703, V _a3704, V _a3705, V[] _rest3701) => {
return CallT(pa_3682, V.Undef, ((V)(a_3680)), t_3706);
}, 1, "", true)), Call(cN_42, V.Undef, ((V)(a_3680))), ((V)(0.42)));
Call(spot_46, V.Undef, DR_3670, Call(pa_3682, V.Undef, ((V)(a_3680)), ((V)(1D))), Call(cN_42, V.Undef, ((V)(a_3680))), ((V)(0.32)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
Call(on_3176, V.Undef, C_3669, Arr(DS_3671, DR_3670));
return default;
}, 1, "", true));
return default;
}, 3, "", true)));
Set(N_16, "etha24", Call(ext_50, V.Undef, ((V)("etha23")), Fn((V _arrowThis3717, int _argc3708, V o_3714, V on_3715, V R_3716, V _a3713, V[] _rest3709) => {
V ST_3718 = default;
V GL_3719 = default;
double ZF_3720 = 0;
V SB_3721 = default;
V SC0_3722 = default;
V stones_3723 = default;
V SL_3724 = default;
V BT_3725 = default;
V FP_3726 = default;
V BPn_3727 = default;
V RL_3728 = default;
ST_3718 = ((V)("#1b1d22"));
GL_3719 = ((V)("#d6f0fa"));
ZF_3720 = 20D;
SB_3721 = Call(at_49, V.Undef, o_3714, Arr(((V)(0D)), ((V)(10D)), ((V)(0D))), ST_3718);
SC0_3722 = Arr(((V)("#f4f1ea")), ((V)("#dcd8cf")), ((V)("#b9b4aa")), ((V)("#e8e4dc")));
stones_3723 = (Truthy(SB_3721) ? InvokeC(o_3714, "filter", ref _ic[340], Fn((V _arrowThis3736, int _argc3729, V S_3735, V _a3732, V _a3733, V _a3734, V[] _rest3730) => {
return ((SEq(GetC(S_3735, "par", ref _ic[337]), SB_3721) ? V.True : V.False) is var _t3737 && !Truthy(_t3737) ? _t3737 : InvokeC(SC0_3722, "includes", ref _ic[339], GetC(S_3735, "col", ref _ic[338])));
}, 1, "", true)) : Arr());
SL_3724 = InvokeC(stones_3723, "map", ref _ic[341], Fn((V _arrowThis3745, int _argc3738, V S_3744, V _a3741, V _a3742, V _a3743, V[] _rest3739) => {
Tup L_3746 = default;
L_3746 = CallT(bb_48, V.Undef, S_3744);
return Arr(((V)((ToNum(Add(L_3746.Get(0), L_3746.Get(1))) / 2D))), ((V)((ToNum(Add(L_3746.Get(2), L_3746.Get(3))) / 2D))), ((V)((ToNum(Add(L_3746.Get(4), L_3746.Get(5))) / 2D))), ((V)(((ToNum(L_3746.Get(1)) - ToNum(L_3746.Get(0))) / 2D))), ((V)(((ToNum(L_3746.Get(3)) - ToNum(L_3746.Get(2))) / 2D))));
return default;
}, 1, "", true));
if (Truthy(SB_3721)) {
V MI_3747 = default;
V GR_3748 = default;
V EH_3749 = default;
V ffr_3750 = default;
V ftp_3751 = default;
double zc_3752 = 0;
V FLm_3753 = default;
V FLi_3754 = default;
V LV_3755 = default;
V PW_3756 = default;
MI_3747 = Call(dec_44, V.Undef, ((V)("#c8ccd4")), NewObj(1).Put("op", ((V)(0.55))).V);
GR_3748 = Call(dec_44, V.Undef, ((V)("#3a3e46")), NewObj(1).Put("op", ((V)(0.7))).V);
EH_3749 = Call(dec_44, V.Undef, ((V)("#555a64")), NewObj(1).Put("op", ((V)(0.9))).V);
ffr_3750 = FnTup((V _arrowThis3765, int _argc3757, V u_3763, V v_3764, V _a3761, V _a3762, V[] _rest3758) => {
double x_3766 = 0;
double y_3767 = 0;
x_3766 = ((-55D) + (ToNum(u_3763) * 110D));
y_3767 = (7.2 + (ToNum(v_3764) * 5.8));
return (((((x_3766 > 38D) && (x_3766 < 50D)) && (y_3767 > 8.4)) && (y_3767 < 12.6)) ? Tup.Of(V.Null) : new Tup(((V)(x_3766)), ((V)(y_3767)), ((V)(ZF_3720))));
return default;
}, 2, "", true);
ftp_3751 = FnTup((V _arrowThis3776, int _argc3768, V u_3774, V v_3775, V _a3772, V _a3773, V[] _rest3769) => {
double x_3777 = 0;
double z_3778 = 0;
x_3777 = ((-55D) + (ToNum(u_3774) * 110D));
z_3778 = ((-19.5) + (ToNum(v_3775) * 39D));
return (Truthy(((((System.Math.Abs(x_3777) < 40.5) && (System.Math.Abs(z_3778) < 5.5)) ? V.True : V.False) is var _t3787 && Truthy(_t3787) ? _t3787 : InvokeC(SL_3724, "some", ref _ic[342], Fn((V _arrowThis3786, int _argc3779, V s_3785, V _a3782, V _a3783, V _a3784, V[] _rest3780) => {
return (Lt(((V)(Hypot((x_3777 - ToNum(GetIdx(s_3785, 0D))), (z_3778 - ToNum(GetIdx(s_3785, 2D)))))), Add(GetIdx(s_3785, 3D), ((V)(0.4)))) ? V.True : V.False);
}, 1, "", true)))) ? Tup.Of(V.Null) : new Tup(((V)(x_3777)), ((V)(15D)), ((V)(z_3778))));
return default;
}, 2, "", true);
Call(speck_55, V.Undef, GR_3748, ((V)(50D)), ffr_3750, Z3_41, ((V)(0.2)), ((V)(0.6)), R_3716);
Call(speck_55, V.Undef, MI_3747, ((V)(40D)), ffr_3750, Z3_41, ((V)(0.06)), ((V)(0.16)), R_3716);
Call(speck_55, V.Undef, GR_3748, ((V)(70D)), ftp_3751, Y3_40, ((V)(0.2)), ((V)(0.55)), R_3716);
Call(speck_55, V.Undef, MI_3747, ((V)(50D)), ftp_3751, Y3_40, ((V)(0.06)), ((V)(0.16)), R_3716);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[343], Fn((V _arrowThis3795, int _argc3788, V s_3794, V _a3791, V _a3792, V _a3793, V[] _rest3789) => {
V f_3796 = default;
V n_3797 = default;
f_3796 = FnTup((V _arrowThis3806, int _argc3798, V u_3804, V v_3805, V _a3802, V _a3803, V[] _rest3799) => {
return new Tup(((V)((ToNum(s_3794) * 56D))), ((V)((7.2 + (ToNum(v_3805) * 7.4)))), ((V)(((-19.4) + (ToNum(u_3804) * 38.8)))));
}, 2, "", true);
n_3797 = Call(mul_36, V.Undef, X3_39, s_3794);
Call(speck_55, V.Undef, GR_3748, ((V)(14D)), f_3796, n_3797, ((V)(0.2)), ((V)(0.5)), R_3716);
Call(speck_55, V.Undef, MI_3747, ((V)(10D)), f_3796, n_3797, ((V)(0.06)), ((V)(0.16)), R_3716);
Call(seg_56, V.Undef, EH_3749, Arr(((V)((ToNum(s_3794) * 56D))), ((V)(14.7)), ((V)((-19.4)))), Arr(((V)((ToNum(s_3794) * 56D))), ((V)(14.7)), ((V)(19.4))), n_3797, ((V)(0.3)));
Call(seg_56, V.Undef, EH_3749, Arr(((V)((ToNum(s_3794) * 55.7))), ((V)(15D)), ((V)((-19.4)))), Arr(((V)((ToNum(s_3794) * 55.7))), ((V)(15D)), ((V)(19.4))), Y3_40, ((V)(0.3)));
return default;
}, 1, "", true));
Call(seg_56, V.Undef, EH_3749, Arr(((V)((-55.4))), ((V)(15D)), ((V)(19.7))), Arr(((V)(55.4)), ((V)(15D)), ((V)(19.7))), Y3_40, ((V)(0.35)));
Call(seg_56, V.Undef, EH_3749, Arr(((V)((-55.4))), ((V)(14.6)), ((V)(ZF_3720))), Arr(((V)(55.4)), ((V)(14.6)), ((V)(ZF_3720))), Z3_41, ((V)(0.3)));
zc_3752 = (ZF_3720 + 0.15);
FLm_3753 = Call(dec_44, V.Undef, ((V)("#ff9a3a")), NewObj(1).Put("emit", ((V)(1D))).V);
FLi_3754 = Call(dec_44, V.Undef, ((V)("#ffe08a")), NewObj(1).Put("emit", ((V)(1D))).V);
LV_3755 = InvokeC(Arr(((V)("#3ad6a0")), ((V)("#3ad6a0")), ((V)("#ffd24a")), ((V)("#3a4450"))), "map", ref _ic[344], Fn((V _arrowThis3815, int _argc3807, V c_3813, V i_3814, V _a3811, V _a3812, V[] _rest3808) => {
return Call(dec_44, V.Undef, c_3813, NewObj(1).Put("emit", ((V)((LtN(i_3814, 3D) ? 1D : 0D)))).V);
}, 2, "", true));
PW_3756 = Call(dec_44, V.Undef, ((V)("#7fe8ff")), NewObj(1).Put("emit", ((V)(1D))).V);
InvokeC(FLm_3753, "poly", ref _ic[345], Arr(Arr(((V)(40.8)), ((V)(9.5)), ((V)(zc_3752))), Arr(((V)(41.9)), ((V)(9.5)), ((V)(zc_3752))), Arr(((V)(42.2)), ((V)(10.5)), ((V)(zc_3752))), Arr(((V)(41.5)), ((V)(11.6)), ((V)(zc_3752))), Arr(((V)(41.3)), ((V)(10.8)), ((V)(zc_3752))), Arr(((V)(40.9)), ((V)(11.2)), ((V)(zc_3752))), Arr(((V)(40.5)), ((V)(10.4)), ((V)(zc_3752)))), Z3_41);
InvokeC(FLi_3754, "poly", ref _ic[346], Call(elP_45, V.Undef, Arr(((V)(41.4)), ((V)(10D)), ((V)(zc_3752))), X3_39, Y3_40, ((V)(0.3)), ((V)(0.4)), ((V)(6D))), Z3_41);
InvokeC(LV_3755, "forEach", ref _ic[348], Fn((V _arrowThis3824, int _argc3816, V D_3822, V i_3823, V _a3820, V _a3821, V[] _rest3817) => {
return InvokeC(D_3822, "poly", ref _ic[347], Arr(Arr(((V)((43.4 + (ToNum(i_3823) * 1.1)))), ((V)(9.6)), ((V)(zc_3752))), Arr(((V)((44.1 + (ToNum(i_3823) * 1.1)))), ((V)(9.6)), ((V)(zc_3752))), Arr(((V)((44.1 + (ToNum(i_3823) * 1.1)))), ((V)((10D + (ToNum(i_3823) * 0.45)))), ((V)(zc_3752))), Arr(((V)((43.4 + (ToNum(i_3823) * 1.1)))), ((V)((10D + (ToNum(i_3823) * 0.45)))), ((V)(zc_3752)))), Z3_41);
}, 2, "", true));
InvokeC(PW_3756, "line", ref _ic[349], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis3832, int _argc3825, V t_3831, V _a3828, V _a3829, V _a3830, V[] _rest3826) => {
double a_3833 = 0;
a_3833 = (0.6 + (ToNum(t_3831) * ((2D * PI_17) - 1.2)));
return new Tup(((V)((47.9 + (FdLibm.Sin(a_3833) * 0.55)))), ((V)((10.4 + (FdLibm.Cos(a_3833) * 0.55)))), ((V)(zc_3752)));
return default;
}, 1, "", true)), Z3_41, ((V)(0.18)));
Call(seg_56, V.Undef, PW_3756, Arr(((V)(47.9)), ((V)(10.4)), ((V)(zc_3752))), Arr(((V)(47.9)), ((V)(11.1)), ((V)(zc_3752))), Z3_41, ((V)(0.18)));
Call(on_3715, V.Undef, SB_3721, InvokeC(Arr(GR_3748, MI_3747, EH_3749, FLm_3753, FLi_3754, PW_3756), "concat", ref _ic[350], LV_3755));
InvokeC(stones_3723, "forEach", ref _ic[352], Fn((V _arrowThis3842, int _argc3834, V S_3840, V i_3841, V _a3838, V _a3839, V[] _rest3835) => {
V cx_3843 = default;
V cy_3844 = default;
V cz_3845 = default;
V rx_3846 = default;
V ry_3847 = default;
V pt_3848 = default;
V HLs_3849 = default;
V FK_3850 = default;
V p_3851 = default;
V n_3852 = default;
{ V _t3853 = GetK(SL_3724, i_3841);
{ V _t3854 = ListOf(_t3853);
{ V _t3855 = GetIdx(_t3854, 0D);
cx_3843 = _t3855; }
{ V _t3856 = GetIdx(_t3854, 1D);
cy_3844 = _t3856; }
{ V _t3857 = GetIdx(_t3854, 2D);
cz_3845 = _t3857; }
{ V _t3858 = GetIdx(_t3854, 3D);
rx_3846 = _t3858; }
{ V _t3859 = GetIdx(_t3854, 4D);
ry_3847 = _t3859; }
} }
pt_3848 = FnTup((V _arrowThis3867, int _argc3860, V d_3866, V _a3863, V _a3864, V _a3865, V[] _rest3861) => {
d_3866 = Call(nz_38, V.Undef, d_3866);
return new Tup(Arr(Add(cx_3843, ((V)((ToNum(GetIdx(d_3866, 0D)) * ToNum(rx_3846))))), Add(cy_3844, ((V)((ToNum(GetIdx(d_3866, 1D)) * ToNum(ry_3847))))), Add(cz_3845, ((V)((ToNum(GetIdx(d_3866, 2D)) * ToNum(rx_3846)))))), Call(nz_38, V.Undef, Arr(((V)((ToNum(GetIdx(d_3866, 0D)) / ToNum(rx_3846)))), ((V)((ToNum(GetIdx(d_3866, 1D)) / ToNum(ry_3847)))), ((V)((ToNum(GetIdx(d_3866, 2D)) / ToNum(rx_3846)))))));
return default;
}, 1, "", true);
HLs_3849 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.6))).V);
FK_3850 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, GetC(S_3840, "col", ref _ic[351]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.8))).V);
{ Tup _t3868 = CallT(pt_3848, V.Undef, Arr(((V)((-0.35))), ((V)(1D)), ((V)((-0.3))))).Listed();
p_3851 = _t3868.Get(0);
n_3852 = _t3868.Get(1);
}
Call(spot_46, V.Undef, HLs_3849, p_3851, n_3852, ((V)((ToNum(rx_3846) * 0.28))), ((V)((ToNum(rx_3846) * 0.18))), ((V)(0.5)), ((V)(8D)));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3875, int _argc3869, V _a3871, V _a3872, V _a3873, V _a3874, V[] _rest3870) => {
{ Tup _t3876 = CallT(pt_3848, V.Undef, Arr(((V)(((ToNum(Call(R_3716, V.Undef)) - 0.5) * 1.2))), ((V)(1D)), ((V)(((ToNum(Call(R_3716, V.Undef)) - 0.5) * 1.2))))).Listed();
p_3851 = _t3876.Get(0);
n_3852 = _t3876.Get(1);
}
Call(spot_46, V.Undef, FK_3850, p_3851, n_3852, ((V)((0.12 + (ToNum(Call(R_3716, V.Undef)) * 0.12)))), ((V)((0.1 + (ToNum(Call(R_3716, V.Undef)) * 0.08)))), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_3715, V.Undef, S_3840, Arr(FK_3850, HLs_3849));
return default;
}, 2, "", true));
}
BT_3725 = Call(at_49, V.Undef, o_3714, Arr(((V)(0D)), ((V)(16D)), ((V)(0D))), CH_19);
if (Truthy(BT_3725)) {
V B1_3877 = default;
V B2_3878 = default;
V SC_3879 = default;
B1_3877 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.55))).V);
B2_3878 = Call(dec_44, V.Undef, ((V)("#8e989f")), NewObj(1).Put("op", ((V)(0.5))).V);
SC_3879 = Call(dec_44, V.Undef, ((V)("#3a3e44")), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[353], Fn((V _arrowThis3887, int _argc3880, V s_3886, V _a3883, V _a3884, V _a3885, V[] _rest3881) => {
return Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis3895, int _argc3888, V k_3894, V _a3891, V _a3892, V _a3893, V[] _rest3889) => {
return Call(seg_56, V.Undef, (NumTruthy((ToNum(k_3894) % 2D)) ? B2_3878 : B1_3877), Arr(((V)((-39.4))), ((V)(17D)), ((V)((ToNum(s_3886) * (2.1 + (ToNum(k_3894) * 0.6)))))), Arr(((V)(39.4)), ((V)(17D)), ((V)((ToNum(s_3886) * (2.1 + (ToNum(k_3894) * 0.6)))))), Y3_40, ((V)((0.14 + ((ToNum(k_3894) % 2D) * 0.06)))));
}, 1, "", true));
}, 1, "", true));
Call(seg_56, V.Undef, B1_3877, Arr(((V)((-39.4))), ((V)(16.4)), ((V)(5D))), Arr(((V)(39.4)), ((V)(16.4)), ((V)(5D))), Z3_41, ((V)(0.25)));
InvokeC(Arr(Arr(((V)(38.6)), ((V)(3.3))), Arr(((V)(38.6)), ((V)((-3.3)))), Arr(((V)((-38.6))), ((V)(3.3))), Arr(((V)((-38.6))), ((V)((-3.3))))), "forEach", ref _ic[354], Fn((V _arrowThis3907, int _argc3896, V _a3898, V _a3899, V _a3900, V _a3901, V[] _rest3897) => {
V x_3904 = default;
V z_3906 = default;
{ V _t3902 = ListOf(_a3898);
{ V _t3903 = GetIdx(_t3902, 0D);
x_3904 = _t3903; }
{ V _t3905 = GetIdx(_t3902, 1D);
z_3906 = _t3905; }
}
Call(spot_46, V.Undef, SC_3879, Arr(x_3904, ((V)(17D)), z_3906), Y3_40, ((V)(0.38)), ((V)(0.38)), ((V)(0D)), ((V)(8D)));
Call(seg_56, V.Undef, B1_3877, Arr(((V)((ToNum(x_3904) - 0.3))), ((V)(17D)), z_3906), Arr(Add(x_3904, ((V)(0.3))), ((V)(17D)), z_3906), Y3_40, ((V)(0.1)));
return default;
}, 1, "", true));
Call(on_3715, V.Undef, BT_3725, Arr(B2_3878, B1_3877, SC_3879, Call(cyl_12, V.Undef, ((V)(38.6)), ((V)(17D)), ((V)(0D)), ((V)(0.9)), ((V)(0.5)), ((V)("#9aa3aa")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(10D))).V))));
}
FP_3726 = Call(at_49, V.Undef, o_3714, Arr(((V)(0D)), ((V)(30D)), ((V)(18.7))), GL_3719);
if (Truthy(FP_3726)) {
V SM_3908 = default;
V FPr_3909 = default;
V ED_3910 = default;
SM_3908 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.1))).V);
FPr_3909 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.18))).V);
ED_3910 = Call(dec_44, V.Undef, ((V)("#78c4a8")), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(Arr(Arr(((V)((-36D))), ((V)(24D)), ((V)(4D)), ((V)(2.6))), Arr(((V)((-31D))), ((V)(22D)), ((V)(2D)), ((V)(1.4))), Arr(((V)(22D)), ((V)(40D)), ((V)(3D)), ((V)(2D))), Arr(((V)(44D)), ((V)(21D)), ((V)(2.2)), ((V)(1.6)))), "forEach", ref _ic[355], Fn((V _arrowThis3926, int _argc3911, V _a3913, V _a3914, V _a3915, V _a3916, V[] _rest3912) => {
V x_3919 = default;
V y_3921 = default;
V rx_3923 = default;
V ry_3925 = default;
{ V _t3917 = ListOf(_a3913);
{ V _t3918 = GetIdx(_t3917, 0D);
x_3919 = _t3918; }
{ V _t3920 = GetIdx(_t3917, 1D);
y_3921 = _t3920; }
{ V _t3922 = GetIdx(_t3917, 2D);
rx_3923 = _t3922; }
{ V _t3924 = GetIdx(_t3917, 3D);
ry_3925 = _t3924; }
}
return Call(spot_46, V.Undef, SM_3908, Arr(x_3919, y_3921, ((V)(19D))), Z3_41, rx_3923, ry_3925, ((V)(0.3)), ((V)(12D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3934, int _argc3927, V i_3933, V _a3930, V _a3931, V _a3932, V[] _rest3928) => {
return InvokeC(Arr(((V)(1.2)), ((V)(0.85)), ((V)(0.5))), "forEach", ref _ic[357], Fn((V _arrowThis3942, int _argc3935, V k_3941, V _a3938, V _a3939, V _a3940, V[] _rest3936) => {
return InvokeC(FPr_3909, "line", ref _ic[356], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis3950, int _argc3943, V t_3949, V _a3946, V _a3947, V _a3948, V[] _rest3944) => {
return new Tup(((V)(((26D + (ToNum(i_3933) * 1.8)) + ((FdLibm.Cos(((ToNum(t_3949) * 2D) * PI_17)) * ToNum(k_3941)) * 0.8)))), ((V)(((22.5 - (ToNum(i_3933) * 0.5)) + (FdLibm.Sin(((ToNum(t_3949) * 2D) * PI_17)) * ToNum(k_3941))))), ((V)(19D)));
}, 1, "", true)), Z3_41, ((V)(0.1)));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[358], Fn((V _arrowThis3958, int _argc3951, V s_3957, V _a3954, V _a3955, V _a3956, V[] _rest3952) => {
return Call(seg_56, V.Undef, ED_3910, Arr(((V)((ToNum(s_3957) * 54D))), ((V)(15.3)), ((V)(18.7))), Arr(((V)((ToNum(s_3957) * 54D))), ((V)(50.4)), ((V)(18.7))), Call(mul_36, V.Undef, X3_39, s_3957), ((V)(0.55)));
}, 1, "", true));
Call(on_3715, V.Undef, FP_3726, Arr(SM_3908, FPr_3909, ED_3910));
}
BPn_3727 = Call(at_49, V.Undef, o_3714, Arr(((V)(0D)), ((V)(30D)), ((V)((-18.7)))), ((V)("#14161a")));
if (Truthy(BPn_3727)) {
V RF_3959 = default;
V RF2_3960 = default;
V DS_3961 = default;
double zb_3962 = 0;
RF_3959 = Call(dec_44, V.Undef, ((V)("#ff9a4a")), NewObj(1).Put("op", ((V)(0.07))).V);
RF2_3960 = Call(dec_44, V.Undef, ((V)("#ffd9a0")), NewObj(1).Put("op", ((V)(0.16))).V);
DS_3961 = Call(dec_44, V.Undef, ((V)("#8a8f98")), NewObj(1).Put("op", ((V)(0.25))).V);
zb_3962 = (-18.4);
Call(spot_46, V.Undef, RF_3959, Arr(((V)(0D)), ((V)(24D)), ((V)(zb_3962))), Z3_41, ((V)(40D)), ((V)(6D)), ((V)(0D)), ((V)(20D)));
Call(spot_46, V.Undef, RF_3959, Arr(((V)(0D)), ((V)(21D)), ((V)(zb_3962))), Z3_41, ((V)(34D)), ((V)(3D)), ((V)(0D)), ((V)(18D)));
InvokeC(RF2_3960, "poly", ref _ic[359], Arr(Arr(((V)((-38D))), ((V)(17.4)), ((V)(zb_3962))), Arr(((V)(38D)), ((V)(17.4)), ((V)(zb_3962))), Arr(((V)(38D)), ((V)(18.4)), ((V)(zb_3962))), Arr(((V)((-38D))), ((V)(18.4)), ((V)(zb_3962)))), Z3_41);
Call(speck_55, V.Undef, DS_3961, ((V)(26D)), FnTup((V _arrowThis3971, int _argc3963, V u_3969, V v_3970, V _a3967, V _a3968, V[] _rest3964) => {
return new Tup(((V)(((-52D) + (ToNum(u_3969) * 104D)))), ((V)((16D + (ToNum(v_3970) * 34D)))), ((V)(zb_3962)));
}, 2, "", true), Z3_41, ((V)(0.1)), ((V)(0.3)), R_3716);
Call(on_3715, V.Undef, BPn_3727, Arr(RF_3959, RF2_3960, DS_3961));
}
RL_3728 = Call(at_49, V.Undef, o_3714, Arr(((V)(0D)), ((V)(51D)), ((V)(18.7))), CH_19, ((V)(0.6)), ((V)(1D)));
if (Truthy(RL_3728)) {
V H_3972 = default;
H_3972 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.75))).V);
Call(seg_56, V.Undef, H_3972, Arr(((V)((-54D))), ((V)(51.1)), ((V)(19.16))), Arr(((V)(54D)), ((V)(51.1)), ((V)(19.16))), Z3_41, ((V)(0.25)));
Call(on_3715, V.Undef, RL_3728, Arr(H_3972));
}
return default;
}, 3, "", true)));
{
V arcW_3973 = default;
V f1_3974 = default;
V face_3975 = default;
V frame_3976 = default;
V an_3977 = default;
V em_3978 = default;
V fxEll_3979 = default;
V FONT_3980 = default;
V RG_3981 = default;
V ell_3982 = default;
V atS_3983 = default;
V GOLD_3984 = default;
V P2_3985 = default;
V L__3986 = default;
V NL_3987 = default;
V rq_3988 = default;
V cP_3989 = default;
V dash_3990 = default;
V ringL_3991 = default;
V vL_3992 = default;
V band3_3993 = default;
V spotC_3994 = default;
V heart_3995 = default;
V elS_3996 = default;
V flameG_3997 = default;
{ V _t3998 = K_10;
if (_t3998.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3998));
{ V _t3999 = Get(_t3998, "arcW");
arcW_3973 = _t3999; } }
f1_3974 = GetC(K_10, "f1", ref _ic[360]);
{ V _t4000 = GetC(RD_8, "H23", ref _ic[361]);
if (_t4000.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4000));
{ V _t4001 = Get(_t4000, "face");
face_3975 = _t4001; } }
{ V _t4002 = GetC(RD_8, "H16", ref _ic[362]);
if (_t4002.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4002));
{ V _t4003 = Get(_t4002, "frame");
frame_3976 = _t4003; }
{ V _t4004 = Get(_t4002, "an");
an_3977 = _t4004; }
{ V _t4005 = Get(_t4002, "em");
em_3978 = _t4005; }
{ V _t4006 = Get(_t4002, "fxEll");
fxEll_3979 = _t4006; }
{ V _t4007 = Get(_t4002, "FONT");
FONT_3980 = _t4007; } }
{ V _t4008 = GetC(RD_8, "H22", ref _ic[363]);
if (_t4008.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4008));
{ V _t4009 = Get(_t4008, "RG");
RG_3981 = _t4009; }
{ V _t4010 = Get(_t4008, "ell");
ell_3982 = _t4010; } }
atS_3983 = GetC(GetC(RD_8, "H3", ref _ic[364]), "atS", ref _ic[365]);
GOLD_3984 = ((V)("#e2b14a"));
P2_3985 = Fn((V _arrowThis4018, int _argc4011, V q_4017, V _a4014, V _a4015, V _a4016, V[] _rest4012) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_3974, V.Undef, GetIdx(q_4017, 0D))).S(" ").V(Call(f1_3974, V.Undef, GetIdx(q_4017, 1D))).End()));
}, 1, "", true);
L__3986 = Fn((V _arrowThis4028, int _argc4019, V cx_4025, V cz_4026, V yw_4027, V _a4024, V[] _rest4020) => {
double c_4029 = 0;
double s_4030 = 0;
c_4029 = FdLibm.Cos(ToNum((yw_4027 is var _t4031 && Truthy(_t4031) ? _t4031 : ((V)(0D)))));
s_4030 = FdLibm.Sin(ToNum((yw_4027 is var _t4032 && Truthy(_t4032) ? _t4032 : ((V)(0D)))));
return FnTup((V _arrowThis4042, int _argc4033, V u_4039, V y_4040, V v_4041, V _a4038, V[] _rest4034) => {
return new Tup(((V)((ToNum(Add(cx_4025, ((V)((ToNum(u_4039) * c_4029))))) - (ToNum(v_4041) * s_4030)))), y_4040, Add(Add(cz_4026, ((V)((ToNum(u_4039) * s_4030)))), ((V)((ToNum(v_4041) * c_4029)))));
}, 3, "", true);
return default;
}, 3, "", true);
NL_3987 = Fn((V _arrowThis4050, int _argc4043, V yw_4049, V _a4046, V _a4047, V _a4048, V[] _rest4044) => {
double c_4051 = 0;
double s_4052 = 0;
c_4051 = FdLibm.Cos(ToNum((yw_4049 is var _t4053 && Truthy(_t4053) ? _t4053 : ((V)(0D)))));
s_4052 = FdLibm.Sin(ToNum((yw_4049 is var _t4054 && Truthy(_t4054) ? _t4054 : ((V)(0D)))));
return FnTup((V _arrowThis4063, int _argc4055, V u_4061, V v_4062, V _a4059, V _a4060, V[] _rest4056) => {
return new Tup(((V)(((ToNum(u_4061) * c_4051) - (ToNum(v_4062) * s_4052)))), ((V)(0D)), ((V)(((ToNum(u_4061) * s_4052) + (ToNum(v_4062) * c_4051)))));
}, 2, "", true);
return default;
}, 1, "", true);
rq_3988 = Fn((V _arrowThis4076, int _argc4064, V L_4070, V u0_4071, V v0_4072, V u1_4073, V[] _rest4065) => {
V v1_4074 = default;
V y_4075 = default;
v1_4074 = (_argc4064 > 4 ? _rest4065[0] : V.Undef);
y_4075 = (_argc4064 > 5 ? _rest4065[1] : V.Undef);
return Arr(Call(L_4070, V.Undef, u0_4071, y_4075, v0_4072), Call(L_4070, V.Undef, u1_4073, y_4075, v0_4072), Call(L_4070, V.Undef, u1_4073, y_4075, v1_4074), Call(L_4070, V.Undef, u0_4071, y_4075, v1_4074));
}, 6, "", true);
cP_3989 = FnTup((V _arrowThis4088, int _argc4077, V cx_4083, V cz_4084, V r_4085, V a_4086, V[] _rest4078) => {
V y_4087 = default;
y_4087 = (_argc4077 > 4 ? _rest4078[0] : V.Undef);
return new Tup(Add(cx_4083, ((V)((FdLibm.Cos(ToNum(a_4086)) * ToNum(r_4085))))), y_4087, Add(cz_4084, ((V)((FdLibm.Sin(ToNum(a_4086)) * ToNum(r_4085))))));
}, 5, "", true);
dash_3990 = Fn((V _arrowThis4104, int _argc4089, V D_4095, V L_4096, V u0_4097, V v0_4098, V[] _rest4090) => {
V u1_4099 = default;
V v1_4100 = default;
V y_4101 = default;
V w_4102 = default;
V len_4103 = default;
u1_4099 = (_argc4089 > 4 ? _rest4090[0] : V.Undef);
v1_4100 = (_argc4089 > 5 ? _rest4090[1] : V.Undef);
y_4101 = (_argc4089 > 6 ? _rest4090[2] : V.Undef);
w_4102 = (_argc4089 > 7 ? _rest4090[3] : V.Undef);
len_4103 = (_argc4089 > 8 ? _rest4090[4] : V.Undef);
return InvokeC(Arr(Arr(u0_4097, v0_4098, u1_4099, v0_4098), Arr(u1_4099, v0_4098, u1_4099, v1_4100), Arr(u1_4099, v1_4100, u0_4097, v1_4100), Arr(u0_4097, v1_4100, u0_4097, v0_4098)), "forEach", ref _ic[367], Fn((V _arrowThis4120, int _argc4105, V _a4107, V _a4108, V _a4109, V _a4110, V[] _rest4106) => {
double n_4121 = 0;
V a_4113 = default;
V b_4115 = default;
V c_4117 = default;
V d_4119 = default;
{ V _t4111 = ListOf(_a4107);
{ V _t4112 = GetIdx(_t4111, 0D);
a_4113 = _t4112; }
{ V _t4114 = GetIdx(_t4111, 1D);
b_4115 = _t4114; }
{ V _t4116 = GetIdx(_t4111, 2D);
c_4117 = _t4116; }
{ V _t4118 = GetIdx(_t4111, 3D);
d_4119 = _t4118; }
}
n_4121 = Max(2D, Round((Hypot((ToNum(c_4117) - ToNum(a_4113)), (ToNum(d_4119) - ToNum(b_4115))) / ToNum(len_4103))));
{
double i_4122 = 0;
i_4122 = 0D;
while (true) {
if (!((i_4122 < n_4121))) break;
double t0_4124 = 0;
double t1_4125 = 0;
t0_4124 = (i_4122 / n_4121);
t1_4125 = ((i_4122 + 1D) / n_4121);
InvokeC(D_4095, "line", ref _ic[366], Arr(Call(L_4096, V.Undef, Add(a_4113, ((V)(((ToNum(c_4117) - ToNum(a_4113)) * t0_4124)))), y_4101, Add(b_4115, ((V)(((ToNum(d_4119) - ToNum(b_4115)) * t0_4124))))), Call(L_4096, V.Undef, Add(a_4113, ((V)(((ToNum(c_4117) - ToNum(a_4113)) * t1_4125)))), y_4101, Add(b_4115, ((V)(((ToNum(d_4119) - ToNum(b_4115)) * t1_4125)))))), Y3_40, w_4102);
i_4122 = (i_4122 + 2D);
}
}
return default;
}, 1, "", true));
}, 9, "", true);
ringL_3991 = Fn((V _arrowThis4142, int _argc4126, V D_4132, V cx_4133, V cz_4134, V rf_4135, V[] _rest4127) => {
V y_4136 = default;
V w_4137 = default;
V a0_4138 = default;
V a1_4139 = default;
V m_4140 = default;
V wob_4141 = default;
y_4136 = (_argc4126 > 4 ? _rest4127[0] : V.Undef);
w_4137 = (_argc4126 > 5 ? _rest4127[1] : V.Undef);
a0_4138 = (_argc4126 > 6 ? _rest4127[2] : V.Undef);
a1_4139 = (_argc4126 > 7 ? _rest4127[3] : V.Undef);
m_4140 = (_argc4126 > 8 ? _rest4127[4] : V.Undef);
wob_4141 = (_argc4126 > 9 ? _rest4127[5] : V.Undef);
return InvokeC(D_4132, "line", ref _ic[368], Call(wv_43, V.Undef, m_4140, Fn((V _arrowThis4150, int _argc4143, V t_4149, V _a4146, V _a4147, V _a4148, V[] _rest4144) => {
V a_4151 = default;
a_4151 = Add(a0_4138, ((V)(((ToNum(a1_4139) - ToNum(a0_4138)) * ToNum(t_4149)))));
return Call(cP_3989, V.Undef, cx_4133, cz_4134, Call(rf_4135, V.Undef, y_4136), a_4151, Add(y_4136, (Truthy(wob_4141) ? Call(wob_4141, V.Undef, a_4151) : ((V)(0D)))));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, m_4140, FnTup((V _arrowThis4159, int _argc4152, V t_4158, V _a4155, V _a4156, V _a4157, V[] _rest4153) => {
return CallT(cN_42, V.Undef, Add(a0_4138, ((V)(((ToNum(a1_4139) - ToNum(a0_4138)) * ToNum(t_4158))))));
}, 1, "", true)), w_4137);
}, 10, "", true);
vL_3992 = Fn((V _arrowThis4174, int _argc4160, V D_4166, V cx_4167, V cz_4168, V rf_4169, V[] _rest4161) => {
V a_4170 = default;
V y0_4171 = default;
V y1_4172 = default;
V w_4173 = default;
a_4170 = (_argc4160 > 4 ? _rest4161[0] : V.Undef);
y0_4171 = (_argc4160 > 5 ? _rest4161[1] : V.Undef);
y1_4172 = (_argc4160 > 6 ? _rest4161[2] : V.Undef);
w_4173 = (_argc4160 > 7 ? _rest4161[3] : V.Undef);
return InvokeC(D_4166, "line", ref _ic[369], Call(wv_43, V.Undef, ((V)(6D)), Fn((V _arrowThis4182, int _argc4175, V t_4181, V _a4178, V _a4179, V _a4180, V[] _rest4176) => {
V y_4183 = default;
y_4183 = Add(y0_4171, ((V)(((ToNum(y1_4172) - ToNum(y0_4171)) * ToNum(t_4181)))));
return Call(cP_3989, V.Undef, cx_4167, cz_4168, Call(rf_4169, V.Undef, y_4183), a_4170, y_4183);
return default;
}, 1, "", true)), Call(cN_42, V.Undef, a_4170), w_4173);
}, 8, "", true);
band3_3993 = Fn((V _arrowThis4199, int _argc4184, V D_4190, V cx_4191, V cz_4192, V rf_4193, V[] _rest4185) => {
V y0_4194 = default;
V y1_4195 = default;
V a0_4196 = default;
V a1_4197 = default;
V m_4198 = default;
y0_4194 = (_argc4184 > 4 ? _rest4185[0] : V.Undef);
y1_4195 = (_argc4184 > 5 ? _rest4185[1] : V.Undef);
a0_4196 = (_argc4184 > 6 ? _rest4185[2] : V.Undef);
a1_4197 = (_argc4184 > 7 ? _rest4185[3] : V.Undef);
m_4198 = (_argc4184 > 8 ? _rest4185[4] : V.Undef);
return Call(rep_28, V.Undef, m_4198, Fn((V _arrowThis4207, int _argc4200, V i_4206, V _a4203, V _a4204, V _a4205, V[] _rest4201) => {
V p_4208 = default;
V q_4209 = default;
p_4208 = Add(a0_4196, ((V)((((ToNum(a1_4197) - ToNum(a0_4196)) * ToNum(i_4206)) / ToNum(m_4198)))));
q_4209 = Add(a0_4196, ((V)((((ToNum(a1_4197) - ToNum(a0_4196)) * ToNum(Add(i_4206, ((V)(1D))))) / ToNum(m_4198)))));
InvokeC(D_4190, "poly", ref _ic[370], Arr(Call(cP_3989, V.Undef, cx_4191, cz_4192, Call(rf_4193, V.Undef, y0_4194), p_4208, y0_4194), Call(cP_3989, V.Undef, cx_4191, cz_4192, Call(rf_4193, V.Undef, y0_4194), q_4209, y0_4194), Call(cP_3989, V.Undef, cx_4191, cz_4192, Call(rf_4193, V.Undef, y1_4195), q_4209, y1_4195), Call(cP_3989, V.Undef, cx_4191, cz_4192, Call(rf_4193, V.Undef, y1_4195), p_4208, y1_4195)), Call(cN_42, V.Undef, ((V)((ToNum(Add(p_4208, q_4209)) / 2D)))));
return default;
}, 1, "", true));
}, 9, "", true);
spotC_3994 = Fn((V _arrowThis4225, int _argc4210, V D_4216, V cx_4217, V cz_4218, V rf_4219, V[] _rest4211) => {
V a_4220 = default;
V y_4221 = default;
V rx_4222 = default;
V ry_4223 = default;
V rot_4224 = default;
a_4220 = (_argc4210 > 4 ? _rest4211[0] : V.Undef);
y_4221 = (_argc4210 > 5 ? _rest4211[1] : V.Undef);
rx_4222 = (_argc4210 > 6 ? _rest4211[2] : V.Undef);
ry_4223 = (_argc4210 > 7 ? _rest4211[3] : V.Undef);
rot_4224 = (_argc4210 > 8 ? _rest4211[4] : V.Undef);
return Call(spot_46, V.Undef, D_4216, Call(cP_3989, V.Undef, cx_4217, cz_4218, Call(rf_4219, V.Undef, y_4221), a_4220, y_4221), Call(cN_42, V.Undef, a_4220), rx_4222, ry_4223, (rot_4224 is var _t4226 && Truthy(_t4226) ? _t4226 : ((V)(0D))), ((V)(8D)));
}, 9, "", true);
heart_3995 = Fn((V _arrowThis4239, int _argc4227, V D_4233, V cx_4234, V y_4235, V cz_4236, V[] _rest4228) => {
V s_4237 = default;
V a_4238 = default;
s_4237 = (_argc4227 > 4 ? _rest4228[0] : V.Undef);
a_4238 = (_argc4227 > 5 ? _rest4228[1] : V.Undef);
return InvokeC(D_4233, "poly", ref _ic[371], Call(rep_28, V.Undef, ((V)(20D)), FnTup((V _arrowThis4247, int _argc4240, V i_4246, V _a4243, V _a4244, V _a4245, V[] _rest4241) => {
double th_4248 = 0;
double hx_4249 = 0;
double hy_4250 = 0;
th_4248 = (((ToNum(i_4246) / 20D) * 2D) * PI_17);
hx_4249 = Pow(FdLibm.Sin(th_4248), 3D);
hy_4250 = (((((13D * FdLibm.Cos(th_4248)) - (5D * FdLibm.Cos((2D * th_4248)))) - (2D * FdLibm.Cos((3D * th_4248)))) - FdLibm.Cos((4D * th_4248))) / 16D);
return new Tup(Add(cx_4234, ((V)((((hx_4249 * FdLibm.Cos(ToNum(a_4238))) - (hy_4250 * FdLibm.Sin(ToNum(a_4238)))) * ToNum(s_4237))))), y_4235, Add(cz_4236, ((V)((((hx_4249 * FdLibm.Sin(ToNum(a_4238))) + (hy_4250 * FdLibm.Cos(ToNum(a_4238)))) * ToNum(s_4237))))));
return default;
}, 1, "", true)), Y3_40);
}, 6, "", true);
elS_3996 = FnTup((V _arrowThis4262, int _argc4251, V c_4257, V rx_4258, V ry_4259, V rz_4260, V[] _rest4252) => {
V d_4261 = default;
d_4261 = (_argc4251 > 4 ? _rest4252[0] : V.Undef);
d_4261 = Call(nz_38, V.Undef, d_4261);
return new Tup(Arr(Add(GetIdx(c_4257, 0D), ((V)((ToNum(GetIdx(d_4261, 0D)) * ToNum(rx_4258))))), Add(GetIdx(c_4257, 1D), ((V)((ToNum(GetIdx(d_4261, 1D)) * ToNum(ry_4259))))), Add(GetIdx(c_4257, 2D), ((V)((ToNum(GetIdx(d_4261, 2D)) * ToNum(rz_4260)))))), Call(nz_38, V.Undef, Arr(((V)((ToNum(GetIdx(d_4261, 0D)) / ToNum(rx_4258)))), ((V)((ToNum(GetIdx(d_4261, 1D)) / ToNum(ry_4259)))), ((V)((ToNum(GetIdx(d_4261, 2D)) / ToNum(rz_4260)))))));
return default;
}, 5, "", true);
flameG_3997 = Fn((V _arrowThis4272, int _argc4263, V c_4269, V P_4270, V id_4271, V _a4268, V[] _rest4264) => {
V q_4273 = default;
V k_4274 = default;
q_4273 = InvokeC(c_4269, "p", ref _ic[372], GetIdx(P_4270, 0D), GetIdx(P_4270, 1D), GetIdx(P_4270, 2D));
k_4274 = GetC(c_4269, "k", ref _ic[373]);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_3985, V.Undef, q_4273)).S(") scale(").V(Call(f1_3974, V.Undef, k_4274)).S(")\"><ellipse cy=\"-1.4\" rx=\"4.4\" ry=\"4.8\" fill=\"url(#").V(id_4271).S(")\">").V(Call(an_3977, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.5;0.75;0.4")), ((V)(1.6)))).S("</ellipse><g><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;7;-5;4;0\" dur=\"1.5s\" repeatCount=\"indefinite\"/><path d=\"M0 -3.8Q1.7 -1.3 0.5 0.4Q0 0.7 -0.5 0.4Q-1.6 -1 0 -3.8Z\" fill=\"#ffd24a\" stroke=\"#ff8a2a\" stroke-width=\"0.22\"/><path d=\"M0 -1.6Q0.6 -0.6 0.2 0.2Q-0.5 -0.4 0 -1.6Z\" fill=\"#fff6d0\"/></g><ellipse cy=\"0.45\" rx=\"0.35\" ry=\"0.5\" fill=\"#5a8aff\" opacity=\"0.7\"/></g>").End()));
return default;
}, 3, "", true);
Set(N_16, "coupons25", Fn((V _arrowThis4282, int _argc4275, V S_4281, V _a4278, V _a4279, V _a4280, V[] _rest4276) => {
V R_4283 = default;
V CC_4284 = default;
V PCs_4285 = default;
V YW_4286 = default;
double TH_4287 = 0;
V SH_4288 = default;
V T_4289 = default;
R_4283 = Call(R0_30, V.Undef, ((V)("coupons25L")));
CC_4284 = Arr(((V)("#efe6cf")), ((V)("#f6e27a")), ((V)("#f4b8c4")), ((V)("#bfe0b0")), ((V)("#f2ead8")), ((V)("#cfe2f2")));
PCs_4285 = Arr(((V)("#d9483b")), ((V)("#2b6fb8")), ((V)("#e07a1a")), ((V)("#3a8a3a")), ((V)("#7a3a9a")), ((V)("#d9483b")));
YW_4286 = Arr(((V)(0.06)), ((V)((-0.14))), ((V)(0.22)), ((V)((-0.05))), ((V)(0.12)), ((V)((-0.18))));
TH_4287 = 0.42;
SH_4288 = InvokeC(CC_4284, "map", ref _ic[374], Fn((V _arrowThis4298, int _argc4290, V col_4296, V i_4297, V _a4294, V _a4295, V[] _rest4291) => {
return NewObj(7).Put("col", col_4296).Put("cx", ((V)((6D + ((ToNum(Call(R_4283, V.Undef)) - 0.5) * 2.4))))).Put("cz", ((V)(((-1D) + ((ToNum(Call(R_4283, V.Undef)) - 0.5) * 2D))))).Put("yaw", GetK(YW_4286, i_4297)).Put("y", ((V)((ToNum(i_4297) * TH_4287)))).Put("w", ((V)((18D - ((ToNum(i_4297) % 2D) * 1.6))))).Put("d", ((V)((9.6 + ((ToNum(i_4297) % 3D) * 0.6))))).V;
}, 2, "", true));
T_4289 = GetIdx(SH_4288, (ToNum(GetC(SH_4288, "length", ref _ic[375])) - 1D));
return NewObj(6).Put("w", ((V)(40D))).Put("d", ((V)(32D))).Put("small", ((V)(1D))).Put("topH", ((V)(3D))).Put("build", Fn((V _arrowThis4305, int _argc4299, V _a4301, V _a4302, V _a4303, V _a4304, V[] _rest4300) => {
V o_4306 = default;
V on_4307 = default;
V Rr_4308 = default;
V CO_4309 = default;
V TOPC_4310 = default;
V B1_4311 = default;
V B2_4312 = default;
V PEN_4313 = default;
o_4306 = Arr();
on_4307 = Call(glue_31, V.Undef, o_4306);
Rr_4308 = Call(R0_30, V.Undef, ((V)("coupons25")));
CO_4309 = Call(cyl_12, V.Undef, ((V)((-12.5))), ((V)(0D)), ((V)(5D)), ((V)(6.5)), ((V)(0.8)), ((V)("#b98a56")), NewObj(2).Put("n", ((V)(26D))).Put("mat", ((V)("fab"))).V);
InvokeC(o_4306, "push", ref _ic[376], CO_4309);
{
V D1_4314 = default;
V D2_4315 = default;
V RA_4316 = default;
V RB_4317 = default;
V PR_4318 = default;
V disk_4319 = default;
D1_4314 = Call(dec_44, V.Undef, ((V)("#7a5232")), NewObj(1).Put("op", ((V)(0.75))).V);
D2_4315 = Call(dec_44, V.Undef, ((V)("#dcb486")), NewObj(1).Put("op", ((V)(0.65))).V);
RA_4316 = Call(dec_44, V.Undef, ((V)("#5a3018")), NewObj(1).Put("op", ((V)(0.42))).V);
RB_4317 = Call(dec_44, V.Undef, ((V)("#6a3a1a")), NewObj(1).Put("op", ((V)(0.14))).V);
PR_4318 = Call(dec_44, V.Undef, ((V)("#7a2a2a")), NewObj(1).Put("op", ((V)(0.16))).V);
disk_4319 = FnTup((V _arrowThis4328, int _argc4320, V u_4326, V v_4327, V _a4324, V _a4325, V[] _rest4321) => {
double a_4329 = 0;
double r_4330 = 0;
a_4329 = ((ToNum(u_4326) * 2D) * PI_17);
r_4330 = (System.Math.Sqrt(ToNum(v_4327)) * 6.1);
return new Tup(((V)(((-12.5) + (FdLibm.Cos(a_4329) * r_4330)))), ((V)(0.8)), ((V)((5D + (FdLibm.Sin(a_4329) * r_4330)))));
return default;
}, 2, "", true);
Call(speck_55, V.Undef, D1_4314, ((V)(40D)), disk_4319, Y3_40, ((V)(0.06)), ((V)(0.16)), Rr_4308);
Call(speck_55, V.Undef, D2_4315, ((V)(30D)), disk_4319, Y3_40, ((V)(0.06)), ((V)(0.14)), Rr_4308);
Call(rep_28, V.Undef, ((V)(28D)), Fn((V _arrowThis4338, int _argc4331, V i_4337, V _a4334, V _a4335, V _a4336, V[] _rest4332) => {
double a_4339 = 0;
a_4339 = ((((ToNum(i_4337) / 28D) * 2D) * PI_17) + (ToNum(Call(Rr_4308, V.Undef)) * 0.2));
Call(spot_46, V.Undef, D1_4314, Arr(((V)(((-12.5) + (FdLibm.Cos(a_4339) * 6.5)))), ((V)((0.2 + (ToNum(Call(Rr_4308, V.Undef)) * 0.4)))), ((V)((5D + (FdLibm.Sin(a_4339) * 6.5))))), Call(cN_42, V.Undef, ((V)(a_4339))), ((V)(0.18)), ((V)(0.12)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
InvokeC(RB_4317, "poly", ref _ic[377], Call(elP_45, V.Undef, Arr(((V)((-11.5))), ((V)(0.8)), ((V)(4D))), X3_39, Z3_41, ((V)(3.9)), ((V)(3.9)), ((V)(24D))), Y3_40);
Call(ringY_51, V.Undef, RA_4316, ((V)((-11.5))), ((V)(4D)), ((V)(3.7)), ((V)(0.8)), ((V)(0.32)), ((V)(36D)));
Call(ringY_51, V.Undef, RA_4316, ((V)((-11.1))), ((V)(4.4)), ((V)(3.4)), ((V)(0.8)), ((V)(0.12)), ((V)(30D)));
Call(ringY_51, V.Undef, PR_4318, ((V)((-12.5))), ((V)(5D)), ((V)(5.5)), ((V)(0.8)), ((V)(0.22)), ((V)(40D)));
Call(ringY_51, V.Undef, PR_4318, ((V)((-12.5))), ((V)(5D)), ((V)(4.9)), ((V)(0.8)), ((V)(0.1)), ((V)(40D)));
Call(on_4307, V.Undef, CO_4309, Arr(D1_4314, D2_4315, RB_4317, RA_4316, PR_4318));
}
TOPC_4310 = V.Null;
InvokeC(SH_4288, "forEach", ref _ic[405], Fn((V _arrowThis4348, int _argc4340, V s_4346, V i_4347, V _a4344, V _a4345, V[] _rest4341) => {
V L_4349 = default;
V C_4350 = default;
V yt_4351 = default;
double hw_4352 = 0;
double hd_4353 = 0;
V DS_4354 = default;
V PB_4355 = default;
V TX_4356 = default;
V SG_4357 = default;
L_4349 = Call(L__3986, V.Undef, GetC(s_4346, "cx", ref _ic[378]), GetC(s_4346, "cz", ref _ic[379]), GetC(s_4346, "yaw", ref _ic[380]));
C_4350 = Call(box_11, V.Undef, GetC(s_4346, "cx", ref _ic[381]), GetC(s_4346, "y", ref _ic[382]), GetC(s_4346, "cz", ref _ic[383]), GetC(s_4346, "w", ref _ic[384]), ((V)(TH_4287)), GetC(s_4346, "d", ref _ic[385]), GetC(s_4346, "col", ref _ic[386]), NewObj(3).Put("r", ((V)(0.15))).Put("yaw", GetC(s_4346, "yaw", ref _ic[387])).Put("mat", ((V)("fab"))).V);
InvokeC(o_4306, "push", ref _ic[388], C_4350);
TOPC_4310 = C_4350;
yt_4351 = Add(GetC(s_4346, "y", ref _ic[389]), ((V)(TH_4287)));
hw_4352 = ((ToNum(GetC(s_4346, "w", ref _ic[390])) / 2D) - 0.8);
hd_4353 = ((ToNum(GetC(s_4346, "d", ref _ic[391])) / 2D) - 0.8);
DS_4354 = Call(dec_44, V.Undef, ((V)("#9a9080")), NewObj(1).Put("op", ((V)(0.55))).V);
PB_4355 = Call(dec_44, V.Undef, GetK(PCs_4285, i_4347));
TX_4356 = Call(dec_44, V.Undef, ((V)("#aaa498")), NewObj(1).Put("op", ((V)(0.6))).V);
SG_4357 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, GetC(s_4346, "col", ref _ic[392]), ((V)(0.86))));
Call(dash_3990, V.Undef, DS_4354, L_4349, ((V)((-hw_4352))), ((V)((-hd_4353))), ((V)(hw_4352)), ((V)(hd_4353)), yt_4351, ((V)(0.06)), ((V)(0.8)));
InvokeC(PB_4355, "poly", ref _ic[393], Call(rq_3988, V.Undef, L_4349, ((V)(((-hw_4352) + 0.5))), ((V)(((-hd_4353) + 0.5))), ((V)(((-hw_4352) + 6.2))), ((V)((hd_4353 - 0.5))), yt_4351), Y3_40);
InvokeC((SEqN(i_4347, (ToNum(GetC(SH_4288, "length", ref _ic[394])) - 1D)) ? Arr(((V)((-0.3))), ((V)(1.1))) : Arr(((V)((-2.6))), ((V)((-1D))), ((V)(0.6)), ((V)(2.2)))), "forEach", ref _ic[395], Fn((V _arrowThis4366, int _argc4358, V v_4364, V k_4365, V _a4362, V _a4363, V[] _rest4359) => {
return Call(seg_56, V.Undef, TX_4356, Call(L_4349, V.Undef, ((V)(((-hw_4352) + 7.2))), yt_4351, v_4364), Call(L_4349, V.Undef, ((V)(((hw_4352 - 1D) - ((ToNum(k_4365) % 2D) * 3D)))), yt_4351, v_4364), Y3_40, ((V)(0.16)));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(1D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(0D))), Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))))), "forEach", ref _ic[404], Fn((V _arrowThis4378, int _argc4367, V _a4369, V _a4370, V _a4371, V _a4372, V[] _rest4368) => {
V n_4379 = default;
double u_4380 = 0;
double v_4381 = 0;
Tup e_4382 = default;
V a_4375 = default;
V b_4377 = default;
{ V _t4373 = ListOf(_a4369);
{ V _t4374 = GetIdx(_t4373, 0D);
a_4375 = _t4374; }
{ V _t4376 = GetIdx(_t4373, 1D);
b_4377 = _t4376; }
}
n_4379 = Call(Call(NL_3987, V.Undef, GetC(s_4346, "yaw", ref _ic[396])), V.Undef, a_4375, b_4377);
u_4380 = ((ToNum(a_4375) * ToNum(GetC(s_4346, "w", ref _ic[397]))) / 2D);
v_4381 = ((ToNum(b_4377) * ToNum(GetC(s_4346, "d", ref _ic[398]))) / 2D);
e_4382 = (Truthy(a_4375) ? new Tup(((V)(0D)), ((V)(((ToNum(GetC(s_4346, "d", ref _ic[399])) / 2D) - 0.3)))) : new Tup(((V)(((ToNum(GetC(s_4346, "w", ref _ic[400])) / 2D) - 0.3))), ((V)(0D))));
InvokeC(SG_4357, "line", ref _ic[403], Arr(Call(L_4349, V.Undef, ((V)((u_4380 - ToNum(e_4382.Get(0))))), Add(GetC(s_4346, "y", ref _ic[401]), ((V)((TH_4287 * 0.5)))), ((V)((v_4381 - ToNum(e_4382.Get(1)))))), Call(L_4349, V.Undef, Add(((V)(u_4380)), e_4382.Get(0)), Add(GetC(s_4346, "y", ref _ic[402]), ((V)((TH_4287 * 0.5)))), Add(((V)(v_4381)), e_4382.Get(1)))), n_4379, ((V)(0.12)));
return default;
}, 1, "", true));
Call(on_4307, V.Undef, C_4350, Arr(SG_4357, DS_4354, PB_4355, TX_4356));
return default;
}, 2, "", true));
{
V L_4383 = default;
V yt_4384 = default;
double hd_4385 = 0;
double u_4386 = 0;
L_4383 = Call(L__3986, V.Undef, GetC(T_4289, "cx", ref _ic[406]), GetC(T_4289, "cz", ref _ic[407]), GetC(T_4289, "yaw", ref _ic[408]));
yt_4384 = Add(Add(GetC(T_4289, "y", ref _ic[409]), ((V)(TH_4287))), ((V)(0.14)));
hd_4385 = (ToNum(GetC(T_4289, "d", ref _ic[410])) / 2D);
u_4386 = 2.4;
Call(on_4307, V.Undef, TOPC_4310, Call(pipe_23, V.Undef, InvokeC(Arr(Arr(((V)(u_4386)), ((V)((hd_4385 - 3.4)))), Arr(((V)(u_4386)), ((V)((hd_4385 + 0.8)))), Arr(((V)((u_4386 + 1.3))), ((V)((hd_4385 + 0.8)))), Arr(((V)((u_4386 + 1.3))), ((V)((hd_4385 - 2.6)))), Arr(((V)((u_4386 + 0.4))), ((V)((hd_4385 - 2.6)))), Arr(((V)((u_4386 + 0.4))), ((V)((hd_4385 + 0.2))))), "map", ref _ic[411], Fn((V _arrowThis4398, int _argc4387, V _a4389, V _a4390, V _a4391, V _a4392, V[] _rest4388) => {
V a_4395 = default;
V b_4397 = default;
{ V _t4393 = ListOf(_a4389);
{ V _t4394 = GetIdx(_t4393, 0D);
a_4395 = _t4394; }
{ V _t4396 = GetIdx(_t4393, 1D);
b_4397 = _t4396; }
}
return Call(L_4383, V.Undef, a_4395, yt_4384, b_4397);
}, 1, "", true)), ((V)(0.13)), ((V)("#c9ced3")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)));
}
InvokeC(Arr(((V)((-13.6))), ((V)((-10.6)))), "forEach", ref _ic[413], Fn((V _arrowThis4406, int _argc4399, V z_4405, V _a4402, V _a4403, V _a4404, V[] _rest4400) => {
return InvokeC(o_4306, "push", ref _ic[412], Call(arcW_3973, V.Undef, ((V)((-15D))), ((V)(0D)), z_4405, ((V)(1.7)), ((V)(1.15)), ((V)(0.55)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_17))), ((V)("#e8742a")), Call(PL_27, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
}, 1, "", true));
B1_4311 = Call(box_11, V.Undef, ((V)((-8.2))), ((V)(0D)), ((V)((-11.9))), ((V)(10.4)), ((V)(0.28)), ((V)(1.1)), ((V)("#c9ced3")), Call(M__24, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("yaw", ((V)(0.08))).V));
B2_4312 = Call(box_11, V.Undef, ((V)((-8.2))), ((V)(0.28)), ((V)((-12.3))), ((V)(10.4)), ((V)(0.28)), ((V)(1.1)), ((V)("#d5dde2")), Call(M__24, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("yaw", ((V)((-0.08)))).V));
InvokeC(o_4306, "push", ref _ic[414], B1_4311, B2_4312);
{
V H1_4407 = default;
H1_4407 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.7))).V);
Call(seg_56, V.Undef, H1_4407, Arr(((V)((-12.4))), ((V)(0.57)), ((V)((-12.5)))), Arr(((V)((-3.6))), ((V)(0.57)), ((V)((-11.8)))), Y3_40, ((V)(0.14)));
Call(on_4307, V.Undef, B2_4312, Arr(H1_4407, Call(cyl_12, V.Undef, ((V)((-12.3))), ((V)(0.56)), ((V)((-12.1))), ((V)(0.5)), ((V)(0.14)), ((V)("#8a9096")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(10D))).V))));
}
PEN_4313 = Call(rod_22, V.Undef, Arr(((V)((-3.5))), ((V)(0.55)), ((V)(11.6))), Arr(((V)(11.5)), ((V)(0.55)), ((V)(12.8))), ((V)(0.55)), ((V)("#2b5fb8")), Call(PL_27, V.Undef, NewObj(1).Put("n", ((V)(10D))).V));
InvokeC(o_4306, "push", ref _ic[415], PEN_4313);
{
V H2_4408 = default;
H2_4408 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.45))).V);
Call(seg_56, V.Undef, H2_4408, Arr(((V)((-3.2))), ((V)(1.05)), ((V)(11.5))), Arr(((V)(11.2)), ((V)(1.05)), ((V)(12.7))), Y3_40, ((V)(0.16)));
Call(on_4307, V.Undef, PEN_4313, Arr(H2_4408, Call(rod_22, V.Undef, Arr(((V)(11.5)), ((V)(0.55)), ((V)(12.8))), Arr(((V)(14.2)), ((V)(0.55)), ((V)(13D))), ((V)(0.62)), ((V)("#1d2a44")), Call(PL_27, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(rod_22, V.Undef, Arr(((V)((-3.5))), ((V)(0.55)), ((V)(11.6))), Arr(((V)((-4.8))), ((V)(0.55)), ((V)(11.5))), ((V)(0.3)), ((V)("#c9ced3")), Call(M__24, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(box_11, V.Undef, ((V)(12.8)), ((V)(1.15)), ((V)(13.45)), ((V)(2.6)), ((V)(0.2)), ((V)(0.32)), ((V)("#c9ced3")), Call(M__24, V.Undef, NewObj(2).Put("r", ((V)(0.1))).Put("yaw", ((V)(0.07))).V))));
}
return o_4306;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis4416, int _argc4409, V c_4415, V _a4412, V _a4413, V _a4414, V[] _rest4410) => {
V M_4417 = default;
double hw_4418 = 0;
double px_4419 = 0;
M_4417 = Call(frame_3976, V.Undef, GetC(c_4415, "p", ref _ic[416]), Arr(GetC(T_4289, "cx", ref _ic[417]), Add(Add(GetC(T_4289, "y", ref _ic[418]), ((V)(TH_4287))), ((V)(0.07))), GetC(T_4289, "cz", ref _ic[419])), Arr(((V)(FdLibm.Cos(ToNum(GetC(T_4289, "yaw", ref _ic[420]))))), ((V)(0D)), ((V)(FdLibm.Sin(ToNum(GetC(T_4289, "yaw", ref _ic[421])))))), Arr(((V)((-FdLibm.Sin(ToNum(GetC(T_4289, "yaw", ref _ic[422])))))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(GetC(T_4289, "yaw", ref _ic[423])))))));
hw_4418 = ((ToNum(GetC(T_4289, "w", ref _ic[424])) / 2D) - 0.8);
px_4419 = ((-hw_4418) + 3.35);
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_4417).S("\"><text x=\"").V(Call(f1_3974, V.Undef, ((V)(px_4419)))).S("\" y=\"0.2\" text-anchor=\"middle\" ").V(FONT_3980).S(" font-size=\"2.5\" fill=\"#fff\">50\u00a2</text><text x=\"").V(Call(f1_3974, V.Undef, ((V)(px_4419)))).S("\" y=\"2.3\" text-anchor=\"middle\" ").V(FONT_3980).S(" font-size=\"1.25\" fill=\"#fff\">OFF</text><text x=\"").V(Call(f1_3974, V.Undef, ((V)(((-hw_4418) + 7.2))))).S("\" y=\"-1.9\" ").V(FONT_3980).S(" font-size=\"1.25\" fill=\"#3a352e\">Squish Mart</text><text x=\"").V(Call(f1_3974, V.Undef, ((V)(((-hw_4418) + 7.2))))).S("\" y=\"3.3\" font-family=\"monospace\" font-size=\"0.85\" fill=\"#b0302a\">EXP 03/09/98</text><g transform=\"translate(").V(Call(f1_3974, V.Undef, ((V)((hw_4418 - 2.8))))).S(" 1.9) rotate(-16)\" opacity=\"0.7\"><rect x=\"-3\" y=\"-0.95\" width=\"6\" height=\"1.9\" rx=\"0.35\" fill=\"none\" stroke=\"#c8303a\" stroke-width=\"0.22\"/><text y=\"0.45\" text-anchor=\"middle\" ").V(FONT_3980).S(" font-size=\"1.15\" fill=\"#c8303a\" letter-spacing=\"0.15\">EXPIRED</text></g></g>").End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_16, "candle25", Fn((V _arrowThis4427, int _argc4420, V S_4426, V _a4423, V _a4424, V _a4425, V[] _rest4421) => {
double JX_4428 = 0;
double JR_4429 = 0;
double JH_4430 = 0;
double DX_4431 = 0;
double DZ_4432 = 0;
V rJ_4433 = default;
JX_4428 = (-8D);
JR_4429 = 6.5;
JH_4430 = 11D;
DX_4431 = 11D;
DZ_4432 = 0D;
rJ_4433 = Fn((V _arrowThis4441, int _argc4434, V y_4440, V _a4437, V _a4438, V _a4439, V[] _rest4435) => {
return ((V)((JR_4429 * (LtN(y_4440, 0.8) ? (0.95 + ((0.05 * ToNum(y_4440)) / 0.8)) : (GtN(y_4440, (JH_4430 - 0.8)) ? (1D - ((0.07 * ((ToNum(y_4440) - JH_4430) + 0.8)) / 0.8)) : 1D)))));
}, 1, "", true);
return NewObj(6).Put("w", ((V)(44D))).Put("d", ((V)(40D))).Put("small", ((V)(1D))).Put("topH", ((V)(12D))).Put("build", Fn((V _arrowThis4448, int _argc4442, V _a4444, V _a4445, V _a4446, V _a4447, V[] _rest4443) => {
V o_4449 = default;
V on_4450 = default;
V R_4451 = default;
double fr_4452 = 0;
V J_4453 = default;
V LD_4454 = default;
V DI_4455 = default;
V MB_4456 = default;
V MT_4457 = default;
o_4449 = Arr();
on_4450 = Call(glue_31, V.Undef, o_4449);
R_4451 = Call(R0_30, V.Undef, ((V)("candle25")));
fr_4452 = (PI_17 / 2D);
J_4453 = Call(cyl_12, V.Undef, ((V)(JX_4428)), ((V)(0D)), ((V)(0D)), ((V)(JR_4429)), ((V)(JH_4430)), ((V)("#b8701f")), NewObj(3).Put("n", ((V)(26D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.95))), Arr(((V)(0.8)), ((V)(0D)), ((V)(1D))), Arr(((V)((JH_4430 - 0.8))), ((V)(0D)), ((V)(1D))), Arr(((V)(JH_4430)), ((V)(0D)), ((V)(0.93))))).V);
InvokeC(o_4449, "push", ref _ic[425], J_4453);
{
V LB_4458 = default;
V LK_4459 = default;
V LV_4460 = default;
V LG_4461 = default;
V HL_4462 = default;
V HL2_4463 = default;
V WX_4464 = default;
V WS_4465 = default;
V RM_4466 = default;
V MP_4467 = default;
LB_4458 = Call(dec_44, V.Undef, ((V)("#dcc092")));
LK_4459 = Call(dec_44, V.Undef, ((V)("#7a6248")), NewObj(1).Put("op", ((V)(0.55))).V);
LV_4460 = Call(dec_44, V.Undef, ((V)("#8a6ab8")));
LG_4461 = Call(dec_44, V.Undef, ((V)("#6a8a4a")));
HL_4462 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.55))).V);
HL2_4463 = Call(dec_44, V.Undef, ((V)("#ffe0a8")), NewObj(1).Put("op", ((V)(0.35))).V);
WX_4464 = Call(dec_44, V.Undef, ((V)("#f3e7cf")));
WS_4465 = Call(dec_44, V.Undef, ((V)("#b89a6a")), NewObj(1).Put("op", ((V)(0.55))).V);
RM_4466 = Call(dec_44, V.Undef, ((V)("#e8b060")), NewObj(1).Put("op", ((V)(0.7))).V);
MP_4467 = Call(dec_44, V.Undef, ((V)("#e6d2aa")), NewObj(1).Put("op", ((V)(0.85))).V);
Call(band3_3993, V.Undef, LB_4458, ((V)(JX_4428)), ((V)(0D)), rJ_4433, ((V)(3D)), ((V)(8.4)), ((V)((fr_4452 - 2.1))), ((V)((fr_4452 + 2.1))), ((V)(20D)));
InvokeC(Arr(((V)(3.4)), ((V)(8D))), "forEach", ref _ic[426], Fn((V _arrowThis4475, int _argc4468, V y_4474, V _a4471, V _a4472, V _a4473, V[] _rest4469) => {
return Call(ringL_3991, V.Undef, LK_4459, ((V)(JX_4428)), ((V)(0D)), rJ_4433, y_4474, ((V)(0.08)), ((V)((fr_4452 - 2.05))), ((V)((fr_4452 + 2.05))), ((V)(20D)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(6.8)), ((V)(0.45)), ((V)(0.22))), Arr(((V)(5.6)), ((V)(0.3)), ((V)(0.1)))), "forEach", ref _ic[427], Fn((V _arrowThis4489, int _argc4476, V _a4478, V _a4479, V _a4480, V _a4481, V[] _rest4477) => {
V y_4484 = default;
V ha_4486 = default;
V w_4488 = default;
{ V _t4482 = ListOf(_a4478);
{ V _t4483 = GetIdx(_t4482, 0D);
y_4484 = _t4483; }
{ V _t4485 = GetIdx(_t4482, 1D);
ha_4486 = _t4485; }
{ V _t4487 = GetIdx(_t4482, 2D);
w_4488 = _t4487; }
}
return Call(ringL_3991, V.Undef, LK_4459, ((V)(JX_4428)), ((V)(0D)), rJ_4433, y_4484, w_4488, ((V)((fr_4452 - ToNum(ha_4486)))), Add(((V)(fr_4452)), ha_4486), ((V)(6D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis4497, int _argc4490, V i_4496, V _a4493, V _a4494, V _a4495, V[] _rest4491) => {
return Call(spotC_3994, V.Undef, LV_4460, ((V)(JX_4428)), ((V)(0D)), rJ_4433, ((V)(((fr_4452 + 0.95) + ((ToNum(i_4496) % 2D) * 0.05)))), ((V)((4.4 + (ToNum(i_4496) * 0.6)))), ((V)(0.22)), ((V)(0.3)));
}, 1, "", true));
Call(vL_3992, V.Undef, LG_4461, ((V)(JX_4428)), ((V)(0D)), rJ_4433, ((V)((fr_4452 + 0.97))), ((V)(3.8)), ((V)(7.4)), ((V)(0.12)));
Call(vL_3992, V.Undef, HL_4462, ((V)(JX_4428)), ((V)(0D)), rJ_4433, ((V)((fr_4452 + 0.75))), ((V)(1.2)), ((V)((JH_4430 - 1.2))), ((V)(0.5)));
Call(vL_3992, V.Undef, HL2_4463, ((V)(JX_4428)), ((V)(0D)), rJ_4433, ((V)((fr_4452 + 1.05))), ((V)(1.5)), ((V)((JH_4430 - 1.5))), ((V)(0.22)));
Call(vL_3992, V.Undef, HL_4462, ((V)(JX_4428)), ((V)(0D)), rJ_4433, ((V)((fr_4452 - 1.25))), ((V)(2D)), ((V)((JH_4430 - 2D))), ((V)(0.18)));
InvokeC(RM_4466, "line", ref _ic[428], Call(wv_43, V.Undef, ((V)(30D)), Fn((V _arrowThis4505, int _argc4498, V t_4504, V _a4501, V _a4502, V _a4503, V[] _rest4499) => {
return Call(cP_3989, V.Undef, ((V)(JX_4428)), ((V)(0D)), ((V)(((JR_4429 * 0.93) - 0.3))), ((V)(((ToNum(t_4504) * 2D) * PI_17))), ((V)(JH_4430)));
}, 1, "", true)), Y3_40, ((V)(0.5)));
InvokeC(WX_4464, "poly", ref _ic[429], Call(elP_45, V.Undef, Arr(((V)(JX_4428)), ((V)(JH_4430)), ((V)(0D))), X3_39, Z3_41, ((V)(((JR_4429 * 0.93) - 0.6))), ((V)(((JR_4429 * 0.93) - 0.6))), ((V)(26D))), Y3_40);
InvokeC(WS_4465, "poly", ref _ic[431], InvokeC(Call(wv_43, V.Undef, ((V)(14D)), Fn((V _arrowThis4522, int _argc4515, V t_4521, V _a4518, V _a4519, V _a4520, V[] _rest4516) => {
return Call(cP_3989, V.Undef, ((V)(JX_4428)), ((V)(0D)), ((V)(((JR_4429 * 0.93) - 0.6))), ((V)((PI_17 + (ToNum(t_4521) * PI_17)))), ((V)(JH_4430)));
}, 1, "", true)), "concat", ref _ic[430], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis4513, int _argc4506, V t_4512, V _a4509, V _a4510, V _a4511, V[] _rest4507) => {
double a_4514 = 0;
a_4514 = ((2D * PI_17) - (ToNum(t_4512) * PI_17));
return new Tup(((V)((JX_4428 + (FdLibm.Cos(a_4514) * ((JR_4429 * 0.93) - 0.6))))), ((V)(JH_4430)), ((V)(((FdLibm.Sin(a_4514) * ((JR_4429 * 0.93) - 0.6)) * 0.55))));
return default;
}, 1, "", true))), Y3_40);
Call(spot_46, V.Undef, MP_4467, Arr(((V)(JX_4428)), ((V)(JH_4430)), ((V)(0.2))), Y3_40, ((V)(3.1)), ((V)(3.1)), ((V)(0D)), ((V)(18D)));
Call(on_4450, V.Undef, J_4453, Arr(LB_4458, LK_4459, LV_4460, LG_4461, HL_4462, HL2_4463, RM_4466, WX_4464, WS_4465, MP_4467, Call(rod_22, V.Undef, Arr(((V)(JX_4428)), ((V)(JH_4430)), ((V)(0D))), Arr(((V)((JX_4428 + 0.15))), ((V)((JH_4430 + 1.5))), ((V)(0D))), ((V)(0.18)), ((V)("#2a2020")), NewObj(1).Put("n", ((V)(4D))).V), Call(ball_13, V.Undef, ((V)((JX_4428 + 0.25))), ((V)((JH_4430 + 1.6))), ((V)(0D)), ((V)(0.28)), ((V)("#1a1414")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V)));
}
LD_4454 = Call(cyl_12, V.Undef, ((V)((JX_4428 - 2D))), ((V)(0D)), ((V)(13.5)), ((V)(6.2)), ((V)(1.3)), ((V)("#c8925a")), Call(W__25, V.Undef, NewObj(1).Put("n", ((V)(26D))).V));
InvokeC(o_4449, "push", ref _ic[432], LD_4454);
{
V G1_4523 = default;
V G2_4524 = default;
V BN_4525 = default;
V SL_4526 = default;
G1_4523 = Call(dec_44, V.Undef, ((V)("#9a6a3a")), NewObj(1).Put("op", ((V)(0.5))).V);
G2_4524 = Call(dec_44, V.Undef, ((V)("#e0b47e")), NewObj(1).Put("op", ((V)(0.5))).V);
BN_4525 = Call(dec_44, V.Undef, ((V)("#5a3418")), NewObj(1).Put("op", ((V)(0.6))).V);
SL_4526 = Call(dec_44, V.Undef, ((V)("#e8e2d6")));
InvokeC(Arr(((V)(1.4)), ((V)(2.6)), ((V)(3.6)), ((V)(4.6)), ((V)(5.5))), "forEach", ref _ic[434], Fn((V _arrowThis4535, int _argc4527, V r_4533, V i_4534, V _a4531, V _a4532, V[] _rest4528) => {
return InvokeC((NumTruthy((ToNum(i_4534) % 2D)) ? G2_4524 : G1_4523), "line", ref _ic[433], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis4543, int _argc4536, V t_4542, V _a4539, V _a4540, V _a4541, V[] _rest4537) => {
double a_4544 = 0;
a_4544 = ((ToNum(t_4542) * 2D) * PI_17);
return new Tup(((V)(((JX_4428 - 2D) + ((FdLibm.Cos(a_4544) * ToNum(r_4533)) * (1D + (0.06 * FdLibm.Sin(ToNum(Add(((V)((a_4544 * 3D))), i_4534))))))))), ((V)(1.3)), ((V)((13.5 + ((FdLibm.Sin(a_4544) * ToNum(r_4533)) * 0.92)))));
return default;
}, 1, "", true)), Y3_40, ((V)(0.18)));
}, 2, "", true));
Call(ringY_51, V.Undef, BN_4525, ((V)((JX_4428 - 2D))), ((V)(13.5)), ((V)(2.2)), ((V)(1.3)), ((V)(0.14)), ((V)(24D)));
Call(seg_56, V.Undef, BN_4525, Arr(((V)((JX_4428 - 3.2))), ((V)(1.3)), ((V)(13.5))), Arr(((V)((JX_4428 - 0.8))), ((V)(1.3)), ((V)(13.5))), Y3_40, ((V)(0.25)));
Call(ringC_52, V.Undef, SL_4526, ((V)((JX_4428 - 2D))), ((V)(13.5)), ((V)(6.2)), ((V)(0.25)), ((V)(0.3)), ((V)(40D)));
Call(on_4450, V.Undef, LD_4454, Arr(G1_4523, G2_4524, BN_4525, SL_4526));
}
DI_4455 = Call(cyl_12, V.Undef, ((V)(DX_4431)), ((V)(0D)), ((V)(DZ_4432)), ((V)(9D)), ((V)(2.4)), ((V)("#e4dccd")), NewObj(3).Put("n", ((V)(30D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(0.5)), ((V)(0D)), ((V)(0.84))), Arr(((V)(2.4)), ((V)(0D)), ((V)(1D))))).V);
InvokeC(o_4449, "push", ref _ic[435], DI_4455);
{
V GZ_4545 = default;
V SPk_4546 = default;
V GD_4547 = default;
V BL_4548 = default;
V FT_4549 = default;
V rD_4550 = default;
GZ_4545 = Call(dec_44, V.Undef, ((V)("#f2ece2")));
SPk_4546 = Call(dec_44, V.Undef, ((V)("#8a6a4a")), NewObj(1).Put("op", ((V)(0.45))).V);
GD_4547 = Call(dec_44, V.Undef, GOLD_3984);
BL_4548 = Call(dec_44, V.Undef, ((V)("#6a98c0")), NewObj(1).Put("op", ((V)(0.6))).V);
FT_4549 = Call(dec_44, V.Undef, ((V)("#b8ab98")));
rD_4550 = Fn((V _arrowThis4558, int _argc4551, V y_4557, V _a4554, V _a4555, V _a4556, V[] _rest4552) => {
return ((V)((9D * (LtN(y_4557, 0.5) ? (0.72 + (0.24 * ToNum(y_4557))) : (0.84 + ((0.16 * (ToNum(y_4557) - 0.5)) / 1.9))))));
}, 1, "", true);
InvokeC(GZ_4545, "poly", ref _ic[436], Call(elP_45, V.Undef, Arr(((V)(DX_4431)), ((V)(2.4)), ((V)(DZ_4432))), X3_39, Z3_41, ((V)(7.8)), ((V)(7.8)), ((V)(28D))), Y3_40);
Call(speck_55, V.Undef, SPk_4546, ((V)(22D)), FnTup((V _arrowThis4567, int _argc4559, V u_4565, V v_4566, V _a4563, V _a4564, V[] _rest4560) => {
double a_4568 = 0;
double r_4569 = 0;
a_4568 = ((ToNum(u_4565) * 2D) * PI_17);
r_4569 = (System.Math.Sqrt(ToNum(v_4566)) * 8.6);
return new Tup(((V)((DX_4431 + (FdLibm.Cos(a_4568) * r_4569)))), ((V)(2.4)), ((V)((DZ_4432 + (FdLibm.Sin(a_4568) * r_4569)))));
return default;
}, 2, "", true), Y3_40, ((V)(0.06)), ((V)(0.16)), R_4451);
InvokeC(BL_4548, "line", ref _ic[437], Call(wv_43, V.Undef, ((V)(24D)), FnTup((V _arrowThis4577, int _argc4570, V t_4576, V _a4573, V _a4574, V _a4575, V[] _rest4571) => {
double a_4578 = 0;
a_4578 = ((ToNum(t_4576) * 2D) * PI_17);
return new Tup(((V)((DX_4431 + (FdLibm.Cos(a_4578) * (5.6 + (0.5 * FdLibm.Sin((a_4578 * 5D)))))))), ((V)(2.4)), ((V)((DZ_4432 + (FdLibm.Sin(a_4578) * (5.6 + (0.5 * FdLibm.Sin((a_4578 * 5D)))))))));
return default;
}, 1, "", true)), Y3_40, ((V)(0.3)));
Call(ringY_51, V.Undef, GD_4547, ((V)(DX_4431)), ((V)(DZ_4432)), ((V)(8.85)), ((V)(2.4)), ((V)(0.4)), ((V)(44D)));
Call(ringL_3991, V.Undef, GD_4547, ((V)(DX_4431)), ((V)(DZ_4432)), rD_4550, ((V)(2.2)), ((V)(0.2)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(44D)));
Call(ringL_3991, V.Undef, FT_4549, ((V)(DX_4431)), ((V)(DZ_4432)), rD_4550, ((V)(0.15)), ((V)(0.3)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(40D)));
Call(rep_28, V.Undef, ((V)(18D)), Fn((V _arrowThis4585, int _argc4579, V _a4581, V _a4582, V _a4583, V _a4584, V[] _rest4580) => {
return Call(spotC_3994, V.Undef, SPk_4546, ((V)(DX_4431)), ((V)(DZ_4432)), rD_4550, ((V)(((ToNum(Call(R_4451, V.Undef)) * 2D) * PI_17))), ((V)((0.6 + (ToNum(Call(R_4451, V.Undef)) * 1.4)))), ((V)(0.08)), ((V)(0.08)));
}, 0, "", true));
Call(on_4450, V.Undef, DI_4455, Arr(GZ_4545, BL_4548, SPk_4546, GD_4547, FT_4549, Call(arcW_3973, V.Undef, ((V)((DX_4431 - 2.6))), ((V)(2.4)), ((V)((DZ_4432 + 1.6))), ((V)(1.5)), ((V)(1.5)), ((V)(0.4)), ((V)(0.5)), ((V)(0D)), ((V)((2D * PI_17))), GOLD_3984, Call(M__24, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V)), Call(ball_13, V.Undef, ((V)((DX_4431 - 2.6))), ((V)(3.2)), ((V)((DZ_4432 + 3.2))), ((V)(0.55)), ((V)("#7fd0ff")), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V), Call(ball_13, V.Undef, ((V)((DX_4431 + 2.6))), ((V)(3.05)), ((V)((DZ_4432 - 2D))), ((V)(0.65)), ((V)("#fbf6ee")), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V), Call(ball_13, V.Undef, ((V)((DX_4431 + 3.8))), ((V)(3.05)), ((V)((DZ_4432 - 0.8))), ((V)(0.65)), ((V)("#fbf6ee")), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V), Call(arcW_3973, V.Undef, ((V)((DX_4431 + 1.6))), ((V)(2.4)), ((V)((DZ_4432 + 4.6))), ((V)(1.9)), ((V)(1.6)), ((V)(0.7)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_17))), ((V)("#e86f8a")), Call(F__26, V.Undef, NewObj(1).Put("n", ((V)(16D))).V))));
}
MB_4456 = Call(box_11, V.Undef, ((V)(2D)), ((V)(0D)), ((V)(15D)), ((V)(7.4)), ((V)(2D)), ((V)(4.6)), ((V)("#f2ead8")), NewObj(2).Put("r", ((V)(0.2))).Put("yaw", ((V)(0.25))).V);
InvokeC(o_4449, "push", ref _ic[438], MB_4456);
{
V L_4586 = default;
V N2_4587 = default;
V RD2_4588 = default;
V YL_4589 = default;
V BK_4590 = default;
V ST_4591 = default;
L_4586 = Call(L__3986, V.Undef, ((V)(2D)), ((V)(15D)), ((V)(0.25)));
N2_4587 = Call(NL_3987, V.Undef, ((V)(0.25)));
RD2_4588 = Call(dec_44, V.Undef, ((V)("#c8303a")));
YL_4589 = Call(dec_44, V.Undef, ((V)("#f2c230")));
BK_4590 = Call(dec_44, V.Undef, ((V)("#2a2420")), NewObj(1).Put("op", ((V)(0.9))).V);
ST_4591 = Call(dec_44, V.Undef, ((V)("#6a4a3a")), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(RD2_4588, "poly", ref _ic[439], Call(rq_3988, V.Undef, L_4586, ((V)((-3.2))), ((V)((-1.8))), ((V)(3.2)), ((V)(1.8)), ((V)(2D))), Y3_40);
InvokeC(YL_4589, "poly", ref _ic[440], Arr(Call(L_4586, V.Undef, ((V)((-1.6))), ((V)(2D)), ((V)((-0.9)))), Call(L_4586, V.Undef, ((V)((-0.6))), ((V)(2D)), ((V)(0.2))), Call(L_4586, V.Undef, ((V)((-1.2))), ((V)(2D)), ((V)(1.1))), Call(L_4586, V.Undef, ((V)((-2D))), ((V)(2D)), ((V)(0.2)))), Y3_40);
InvokeC(Arr(((V)((-0.7))), ((V)(0.4))), "forEach", ref _ic[441], Fn((V _arrowThis4600, int _argc4592, V v_4598, V k_4599, V _a4596, V _a4597, V[] _rest4593) => {
return Call(seg_56, V.Undef, BK_4590, Call(L_4586, V.Undef, ((V)(0.2)), ((V)(2D)), v_4598), Call(L_4586, V.Undef, ((V)((2.6 - ToNum(k_4599)))), ((V)(2D)), v_4598), Y3_40, ((V)(0.3)));
}, 2, "", true));
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _ic[443], Fn((V _arrowThis4608, int _argc4601, V sg_4607, V _a4604, V _a4605, V _a4606, V[] _rest4602) => {
return InvokeC(ST_4591, "poly", ref _ic[442], Arr(Call(L_4586, V.Undef, ((V)((-3.4))), ((V)(0.35)), ((V)((ToNum(sg_4607) * 2.3)))), Call(L_4586, V.Undef, ((V)(3.4)), ((V)(0.35)), ((V)((ToNum(sg_4607) * 2.3)))), Call(L_4586, V.Undef, ((V)(3.4)), ((V)(1.65)), ((V)((ToNum(sg_4607) * 2.3)))), Call(L_4586, V.Undef, ((V)((-3.4))), ((V)(1.65)), ((V)((ToNum(sg_4607) * 2.3))))), Call(N2_4587, V.Undef, ((V)(0D)), sg_4607));
}, 1, "", true));
Call(on_4450, V.Undef, MB_4456, Arr(RD2_4588, YL_4589, BK_4590, ST_4591));
}
MT_4457 = Call(rod_22, V.Undef, Arr(((V)(7D)), ((V)(0.24)), ((V)(17.8))), Arr(((V)(11.6)), ((V)(0.24)), ((V)(18.6))), ((V)(0.22)), ((V)("#e8d2a0")), Call(W__25, V.Undef, NewObj(1).Put("n", ((V)(5D))).V));
InvokeC(o_4449, "push", ref _ic[444], MT_4457);
Call(on_4450, V.Undef, MT_4457, Arr(Call(rod_22, V.Undef, Arr(((V)(7D)), ((V)(0.24)), ((V)(17.8))), Arr(((V)(8.2)), ((V)(0.24)), ((V)(18D))), ((V)(0.24)), ((V)("#2a1c14")), NewObj(1).Put("n", ((V)(5D))).V), Call(ball_13, V.Undef, ((V)(6.8)), ((V)(0.3)), ((V)(17.76)), ((V)(0.42)), ((V)("#1a1412")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V)));
return o_4449;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis4616, int _argc4609, V c_4615, V _a4612, V _a4613, V _a4614, V[] _rest4610) => {
return NewObj(3).Put("defs", Add(Call(RG_3981, V.Undef, ((V)("q25cf")), ((V)("#fff3b0")), ((V)("#ffb347")), ((V)(0.8))), Call(RG_3981, V.Undef, ((V)("q25cg")), ((V)("#ffd9a0")), ((V)("#ffb347")), ((V)(0.35))))).Put("back", Call(fxEll_3979, V.Undef, c_4615, ((V)(JX_4428)), ((V)(0.1)), ((V)(0D)), ((V)(13D)), ((V)("url(#q25cg)")), Call(an_3977, V.Undef, ((V)("opacity")), ((V)("0.5;0.8;0.55;0.8;0.5")), ((V)(1.6))))).Put("front", Call(flameG_3997, V.Undef, c_4615, Arr(((V)((JX_4428 + 0.25))), ((V)((JH_4430 + 1.85))), ((V)(0D))), ((V)("q25cf")))).V;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_16, "books25", Fn((V _arrowThis4624, int _argc4617, V S_4623, V _a4620, V _a4621, V _a4622, V[] _rest4618) => {
V BK_4625 = default;
double TY_4626 = 0;
double mx_4627 = 0;
double mz_4628 = 0;
BK_4625 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(5.2)), ((V)(30D)), ((V)("#2f4870")), ((V)(0D)), ((V)("MODERN ART"))), Arr(((V)((-1.6))), ((V)(5.2)), ((V)(0.5)), ((V)(31D)), ((V)(4.6)), ((V)(26D)), ((V)("#7f2030")), ((V)(0.09)), ((V)("BAUHAUS"))), Arr(((V)(1.2)), ((V)(9.8)), ((V)((-0.6))), ((V)(27D)), ((V)(4D)), ((V)(22D)), ((V)("#1f4f3e")), ((V)((-0.11))), ((V)("MATISSE"))));
TY_4626 = 13.8;
mx_4627 = (-2.5);
mz_4628 = (-3.2);
return NewObj(6).Put("w", ((V)(52D))).Put("d", ((V)(40D))).Put("small", ((V)(1D))).Put("topH", ((V)(15D))).Put("build", Fn((V _arrowThis4635, int _argc4629, V _a4631, V _a4632, V _a4633, V _a4634, V[] _rest4630) => {
V o_4636 = default;
V on_4637 = default;
V B_4638 = default;
V RNG_4639 = default;
V hd0_4640 = default;
V hd1_4641 = default;
V hd2_4642 = default;
V HW_4643 = default;
o_4636 = Arr();
on_4637 = Call(glue_31, V.Undef, o_4636);
B_4638 = Arr();
InvokeC(BK_4625, "forEach", ref _ic[457], Fn((V _arrowThis4667, int _argc4644, V _a4646, V _a4647, V _a4648, V _a4649, V[] _rest4645) => {
V S1_4668 = default;
V L_4669 = default;
V Nn_4670 = default;
double hw_4671 = 0;
double hd_4672 = 0;
V yb_4673 = default;
double yt_4674 = 0;
V PG_4675 = default;
V PLn_4676 = default;
V GB_4677 = default;
V CW_4678 = default;
V DB_4679 = default;
V WR_4680 = default;
double fu_4681 = 0;
double fv0_4682 = 0;
double fv1_4683 = 0;
V x_4652 = default;
V y_4654 = default;
V z_4656 = default;
V w_4658 = default;
V t_4660 = default;
V d_4662 = default;
V col_4664 = default;
V yaw_4666 = default;
{ V _t4650 = ListOf(_a4646);
{ V _t4651 = GetIdx(_t4650, 0D);
x_4652 = _t4651; }
{ V _t4653 = GetIdx(_t4650, 1D);
y_4654 = _t4653; }
{ V _t4655 = GetIdx(_t4650, 2D);
z_4656 = _t4655; }
{ V _t4657 = GetIdx(_t4650, 3D);
w_4658 = _t4657; }
{ V _t4659 = GetIdx(_t4650, 4D);
t_4660 = _t4659; }
{ V _t4661 = GetIdx(_t4650, 5D);
d_4662 = _t4661; }
{ V _t4663 = GetIdx(_t4650, 6D);
col_4664 = _t4663; }
{ V _t4665 = GetIdx(_t4650, 7D);
yaw_4666 = _t4665; }
}
S1_4668 = Call(box_11, V.Undef, x_4652, y_4654, z_4656, w_4658, t_4660, d_4662, col_4664, NewObj(3).Put("r", ((V)(0.5))).Put("yaw", yaw_4666).Put("mat", ((V)("fab"))).V);
InvokeC(o_4636, "push", ref _ic[445], S1_4668);
InvokeC(B_4638, "push", ref _ic[446], S1_4668);
L_4669 = Call(L__3986, V.Undef, x_4652, z_4656, yaw_4666);
Nn_4670 = Call(NL_3987, V.Undef, yaw_4666);
hw_4671 = (ToNum(w_4658) / 2D);
hd_4672 = (ToNum(d_4662) / 2D);
yb_4673 = Add(y_4654, ((V)(0.75)));
yt_4674 = (ToNum(Add(y_4654, t_4660)) - 0.75);
PG_4675 = Call(dec_44, V.Undef, ((V)("#f4ecd8")));
PLn_4676 = Call(dec_44, V.Undef, ((V)("#cfc2a4")), NewObj(1).Put("op", ((V)(0.85))).V);
GB_4677 = Call(dec_44, V.Undef, GOLD_3984);
CW_4678 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_4664, ((V)(1.18))), NewObj(1).Put("op", ((V)(0.35))).V);
DB_4679 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_4664, ((V)(0.72))), NewObj(1).Put("op", ((V)(0.8))).V);
WR_4680 = Call(dec_44, V.Undef, Call(mix_15, V.Undef, col_4664, ((V)("#ffffff")), ((V)(0.45))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Arr(Arr(((V)(hw_4671)), ((V)(((-hd_4672) + 0.6))), ((V)(hw_4671)), ((V)((hd_4672 - 1.4))), ((V)(1D)), ((V)(0D))), Arr(((V)((-hw_4671))), ((V)(((-hd_4672) + 0.6))), ((V)((-hw_4671))), ((V)((hd_4672 - 1.4))), ((V)((-1D))), ((V)(0D))), Arr(((V)(((-hw_4671) + 0.6))), ((V)((-hd_4672))), ((V)((hw_4671 - 0.6))), ((V)((-hd_4672))), ((V)(0D)), ((V)((-1D))))), "forEach", ref _ic[449], Fn((V _arrowThis4703, int _argc4684, V _a4686, V _a4687, V _a4688, V _a4689, V[] _rest4685) => {
V n_4704 = default;
V u0_4692 = default;
V v0_4694 = default;
V u1_4696 = default;
V v1_4698 = default;
V nu_4700 = default;
V nv_4702 = default;
{ V _t4690 = ListOf(_a4686);
{ V _t4691 = GetIdx(_t4690, 0D);
u0_4692 = _t4691; }
{ V _t4693 = GetIdx(_t4690, 1D);
v0_4694 = _t4693; }
{ V _t4695 = GetIdx(_t4690, 2D);
u1_4696 = _t4695; }
{ V _t4697 = GetIdx(_t4690, 3D);
v1_4698 = _t4697; }
{ V _t4699 = GetIdx(_t4690, 4D);
nu_4700 = _t4699; }
{ V _t4701 = GetIdx(_t4690, 5D);
nv_4702 = _t4701; }
}
n_4704 = Call(Nn_4670, V.Undef, nu_4700, nv_4702);
InvokeC(PG_4675, "poly", ref _ic[447], Arr(Call(L_4669, V.Undef, u0_4692, yb_4673, v0_4694), Call(L_4669, V.Undef, u1_4696, yb_4673, v1_4698), Call(L_4669, V.Undef, u1_4696, ((V)(yt_4674)), v1_4698), Call(L_4669, V.Undef, u0_4692, ((V)(yt_4674)), v0_4694)), n_4704);
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis4712, int _argc4705, V k_4711, V _a4708, V _a4709, V _a4710, V[] _rest4706) => {
V yy_4713 = default;
yy_4713 = Add(yb_4673, ((V)((((yt_4674 - ToNum(yb_4673)) * ToNum(Add(k_4711, ((V)(0.5))))) / 4D))));
InvokeC(PLn_4676, "line", ref _ic[448], Arr(Call(L_4669, V.Undef, u0_4692, yy_4713, v0_4694), Call(L_4669, V.Undef, u1_4696, yy_4713, v1_4698)), n_4704, ((V)(0.09)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(Add(y_4654, ((V)(0.55))), ((V)(0.22))), Arr(Add(y_4654, ((V)(0.85))), ((V)(0.1))), Arr(((V)((ToNum(Add(y_4654, t_4660)) - 0.55))), ((V)(0.22))), Arr(((V)((ToNum(Add(y_4654, t_4660)) - 0.85))), ((V)(0.1)))), "forEach", ref _ic[451], Fn((V _arrowThis4725, int _argc4714, V _a4716, V _a4717, V _a4718, V _a4719, V[] _rest4715) => {
V yy_4722 = default;
V ww_4724 = default;
{ V _t4720 = ListOf(_a4716);
{ V _t4721 = GetIdx(_t4720, 0D);
yy_4722 = _t4721; }
{ V _t4723 = GetIdx(_t4720, 1D);
ww_4724 = _t4723; }
}
return InvokeC(GB_4677, "line", ref _ic[450], Arr(Call(L_4669, V.Undef, ((V)(((-hw_4671) + 0.8))), yy_4722, ((V)(hd_4672))), Call(L_4669, V.Undef, ((V)((hw_4671 - 0.8))), yy_4722, ((V)(hd_4672)))), Call(Nn_4670, V.Undef, ((V)(0D)), ((V)(1D))), ww_4724);
}, 1, "", true));
InvokeC(DB_4679, "line", ref _ic[452], Arr(Call(L_4669, V.Undef, ((V)(((-hw_4671) + 0.5))), Add(y_4654, t_4660), ((V)((hd_4672 - 1.6)))), Call(L_4669, V.Undef, ((V)((hw_4671 - 0.5))), Add(y_4654, t_4660), ((V)((hd_4672 - 1.6))))), Y3_40, ((V)(0.18)));
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis4733, int _argc4726, V k_4732, V _a4729, V _a4730, V _a4731, V[] _rest4727) => {
return InvokeC(CW_4678, "line", ref _ic[453], Arr(Call(L_4669, V.Undef, ((V)(((-hw_4671) + 0.6))), Add(y_4654, t_4660), ((V)((((-hd_4672) + 2D) + ((ToNum(k_4732) * (ToNum(d_4662) - 4D)) / 6D))))), Call(L_4669, V.Undef, ((V)((hw_4671 - 0.6))), Add(y_4654, t_4660), ((V)((((-hd_4672) + 2D) + ((ToNum(k_4732) * (ToNum(d_4662) - 4D)) / 6D)))))), Y3_40, ((V)(0.08)));
}, 1, "", true));
fu_4681 = (hw_4671 - 2.2);
fv0_4682 = ((-hd_4672) + 2.2);
fv1_4683 = (hd_4672 - 3.2);
InvokeC(Arr(Arr(((V)((-fu_4681))), ((V)(fv0_4682)), ((V)(fu_4681)), ((V)(fv0_4682))), Arr(((V)(fu_4681)), ((V)(fv0_4682)), ((V)(fu_4681)), ((V)(fv1_4683))), Arr(((V)(fu_4681)), ((V)(fv1_4683)), ((V)((-fu_4681))), ((V)(fv1_4683))), Arr(((V)((-fu_4681))), ((V)(fv1_4683)), ((V)((-fu_4681))), ((V)(fv0_4682)))), "forEach", ref _ic[455], Fn((V _arrowThis4749, int _argc4734, V _a4736, V _a4737, V _a4738, V _a4739, V[] _rest4735) => {
V a_4742 = default;
V b_4744 = default;
V c2_4746 = default;
V e_4748 = default;
{ V _t4740 = ListOf(_a4736);
{ V _t4741 = GetIdx(_t4740, 0D);
a_4742 = _t4741; }
{ V _t4743 = GetIdx(_t4740, 1D);
b_4744 = _t4743; }
{ V _t4745 = GetIdx(_t4740, 2D);
c2_4746 = _t4745; }
{ V _t4747 = GetIdx(_t4740, 3D);
e_4748 = _t4747; }
}
return InvokeC(DB_4679, "line", ref _ic[454], Arr(Call(L_4669, V.Undef, a_4742, Add(y_4654, t_4660), b_4744), Call(L_4669, V.Undef, c2_4746, Add(y_4654, t_4660), e_4748)), Y3_40, ((V)(0.16)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[456], Fn((V _arrowThis4761, int _argc4750, V _a4752, V _a4753, V _a4754, V _a4755, V[] _rest4751) => {
V a_4758 = default;
V b_4760 = default;
{ V _t4756 = ListOf(_a4752);
{ V _t4757 = GetIdx(_t4756, 0D);
a_4758 = _t4757; }
{ V _t4759 = GetIdx(_t4756, 1D);
b_4760 = _t4759; }
}
return Call(spot_46, V.Undef, WR_4680, Call(L_4669, V.Undef, ((V)((ToNum(a_4758) * (hw_4671 - 0.7)))), Add(y_4654, t_4660), ((V)((ToNum(b_4760) * (hd_4672 - 0.7))))), Y3_40, ((V)(0.9)), ((V)(0.6)), Add(yaw_4666, ((V)(((ToNum(a_4758) * ToNum(b_4760)) * 0.8)))), ((V)(8D)));
}, 1, "", true));
Call(on_4637, V.Undef, S1_4668, Arr(PG_4675, PLn_4676, CW_4678, DB_4679, WR_4680, GB_4677));
return default;
}, 1, "", true));
{
V x_4762 = default;
V y_4763 = default;
V z_4764 = default;
V w_4765 = default;
V t_4766 = default;
V d_4767 = default;
V yaw_4768 = default;
V L_4769 = default;
V RB_4770 = default;
V RB2_4771 = default;
double u_4772 = 0;
double hd_4773 = 0;
{ V _t4774 = GetIdx(BK_4625, 1D);
{ V _t4775 = ListOf(_t4774);
{ V _t4776 = GetIdx(_t4775, 0D);
x_4762 = _t4776; }
{ V _t4777 = GetIdx(_t4775, 1D);
y_4763 = _t4777; }
{ V _t4778 = GetIdx(_t4775, 2D);
z_4764 = _t4778; }
{ V _t4779 = GetIdx(_t4775, 3D);
w_4765 = _t4779; }
{ V _t4780 = GetIdx(_t4775, 4D);
t_4766 = _t4780; }
{ V _t4781 = GetIdx(_t4775, 5D);
d_4767 = _t4781; }
{ V _t4782 = GetIdx(_t4775, 7D);
yaw_4768 = _t4782; }
} }
L_4769 = Call(L__3986, V.Undef, x_4762, z_4764, yaw_4768);
RB_4770 = Call(dec_44, V.Undef, ((V)("#c8303a")));
RB2_4771 = Call(dec_44, V.Undef, ((V)("#c8303a")));
u_4772 = (-6D);
hd_4773 = (ToNum(d_4767) / 2D);
InvokeC(RB_4770, "line", ref _ic[458], Arr(Call(L_4769, V.Undef, ((V)(u_4772)), ((V)((ToNum(Add(y_4763, t_4766)) - 0.4))), ((V)((-hd_4773)))), Call(L_4769, V.Undef, ((V)(u_4772)), Add(y_4763, ((V)(0.2))), ((V)((-hd_4773))))), Call(Call(NL_3987, V.Undef, yaw_4768), V.Undef, ((V)(0D)), ((V)((-1D)))), ((V)(0.9)));
InvokeC(RB2_4771, "line", ref _ic[459], Arr(Call(L_4769, V.Undef, ((V)(u_4772)), ((V)(5.2)), ((V)((-hd_4773)))), Call(L_4769, V.Undef, ((V)((u_4772 - 0.4))), ((V)(5.2)), ((V)(((-hd_4773) - 1.4)))), Call(L_4769, V.Undef, ((V)((u_4772 - 0.2))), ((V)(5.2)), ((V)(((-hd_4773) - 2.2))))), Y3_40, ((V)(0.9)));
Call(on_4637, V.Undef, GetIdx(B_4638, 1D), Arr(RB_4770));
Call(on_4637, V.Undef, GetIdx(B_4638, 0D), Arr(RB2_4771));
}
{
V PC_4783 = default;
V SP_4784 = default;
V LN_4785 = default;
PC_4783 = CallT(on_4637, V.Undef, GetIdx(B_4638, 0D), Arr(Call(box_11, V.Undef, ((V)(19.2)), ((V)(2D)), ((V)(4D)), ((V)(3.4)), ((V)(0.16)), ((V)(8.6)), ((V)("#f6efe0")), NewObj(1).Put("r", ((V)(0.1))).V))).Get(0);
SP_4784 = Call(dec_44, V.Undef, ((V)("#c8303a")));
LN_4785 = Call(dec_44, V.Undef, ((V)("#3a5a9a")), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(SP_4784, "poly", ref _ic[460], Arr(Arr(((V)(19.6)), ((V)(2.16)), ((V)(0.4))), Arr(((V)(20.6)), ((V)(2.16)), ((V)(0.4))), Arr(((V)(20.6)), ((V)(2.16)), ((V)(1.6))), Arr(((V)(19.6)), ((V)(2.16)), ((V)(1.6)))), Y3_40);
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis4793, int _argc4786, V k_4792, V _a4789, V _a4790, V _a4791, V[] _rest4787) => {
return Call(seg_56, V.Undef, LN_4785, Arr(((V)(18.2)), ((V)(2.16)), ((V)((3D + (ToNum(k_4792) * 1.4))))), Arr(((V)(20.6)), ((V)(2.16)), ((V)((3D + (ToNum(k_4792) * 1.4))))), Y3_40, ((V)(0.1)));
}, 1, "", true));
Call(on_4637, V.Undef, PC_4783, Arr(SP_4784, LN_4785));
}
RNG_4639 = Call(arcW_3973, V.Undef, ((V)(mx_4627)), ((V)(TY_4626)), ((V)(mz_4628)), ((V)(6.4)), ((V)(6.4)), ((V)(1.2)), ((V)(1.3)), ((V)(0D)), ((V)((2D * PI_17))), BR_18, Call(M__24, V.Undef, NewObj(2).Put("n", ((V)(30D))).Put("shine", ((V)(1D))).V));
InvokeC(o_4636, "push", ref _ic[461], RNG_4639);
{
V HL_4794 = default;
V ED_4795 = default;
HL_4794 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.7))).V);
ED_4795 = Call(dec_44, V.Undef, ((V)("#8a6a22")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(ringY_51, V.Undef, HL_4794, ((V)(mx_4627)), ((V)(mz_4628)), ((V)(5.95)), ((V)((TY_4626 + 1.3))), ((V)(0.16)), ((V)(30D)));
Call(ringY_51, V.Undef, ED_4795, ((V)(mx_4627)), ((V)(mz_4628)), ((V)(5.5)), ((V)((TY_4626 + 1.3))), ((V)(0.12)), ((V)(30D)));
Call(on_4637, V.Undef, RNG_4639, Arr(HL_4794, ED_4795, Call(cyl_12, V.Undef, ((V)(mx_4627)), ((V)((TY_4626 + 0.1))), ((V)(mz_4628)), ((V)(5.2)), ((V)(0.6)), ((V)("#e6f6fd")), NewObj(3).Put("n", ((V)(26D))).Put("op", ((V)(0.35))).Put("shine", ((V)(1D))).V)));
}
hd0_4640 = Arr(((V)((mx_4627 + 6.6))), ((V)((TY_4626 + 1.2))), ((V)((mz_4628 + 1.5))));
hd1_4641 = Arr(((V)((mx_4627 + 8.8))), ((V)((TY_4626 + 1.2))), ((V)((mz_4628 + 2D))));
hd2_4642 = Arr(((V)((mx_4627 + 16D))), ((V)((TY_4626 + 1.2))), ((V)((mz_4628 + 3.8))));
HW_4643 = Call(rod_22, V.Undef, hd1_4641, hd2_4642, ((V)(1.15)), ((V)("#3a2416")), Call(W__25, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("shine", ((V)(1D))).V));
InvokeC(o_4636, "push", ref _ic[462], Call(rod_22, V.Undef, hd0_4640, hd1_4641, ((V)(0.85)), BR_18, Call(M__24, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V)), HW_4643);
{
V G_4796 = default;
V d_4797 = default;
G_4796 = Call(dec_44, V.Undef, ((V)("#6a4428")), NewObj(1).Put("op", ((V)(0.6))).V);
d_4797 = Call(nz_38, V.Undef, Call(sub_35, V.Undef, hd2_4642, hd1_4641));
InvokeC(Arr(((V)((-0.5))), ((V)(0.5))), "forEach", ref _ic[464], Fn((V _arrowThis4805, int _argc4798, V s2_4804, V _a4801, V _a4802, V _a4803, V[] _rest4799) => {
return InvokeC(G_4796, "line", ref _ic[463], Call(wv_43, V.Undef, ((V)(6D)), FnTup((V _arrowThis4813, int _argc4806, V t_4812, V _a4809, V _a4810, V _a4811, V[] _rest4807) => {
return CallT(add_34, V.Undef, Call(add_34, V.Undef, hd1_4641, Call(mul_36, V.Undef, d_4797, ((V)((0.4 + (ToNum(t_4812) * 6.6)))))), Arr(((V)(0D)), ((V)(1.16)), ((V)((ToNum(s2_4804) * 0.3)))));
}, 1, "", true)), Y3_40, ((V)(0.1)));
}, 1, "", true));
Call(on_4637, V.Undef, HW_4643, Arr(G_4796, Call(ball_13, V.Undef, Add(GetIdx(hd2_4642, 0D), ((V)(0.2))), GetIdx(hd2_4642, 1D), Add(GetIdx(hd2_4642, 2D), ((V)(0.05))), ((V)(1.15)), BR_18, Call(M__24, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V))));
}
return o_4636;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis4821, int _argc4814, V c_4820, V _a4817, V _a4818, V _a4819, V[] _rest4815) => {
JsStrBuf f_4822 = null;
V q_4823 = default;
V k_4824 = default;
f_4822 = new JsStrBuf("");
InvokeC(BK_4625, "forEach", ref _ic[466], Fn((V _arrowThis4851, int _argc4825, V _a4827, V bi_4831, V _a4829, V _a4830, V[] _rest4826) => {
double cs_4852 = 0;
double sn_4853 = 0;
V L_4854 = default;
V M_4855 = default;
V x_4834 = default;
V y_4836 = default;
V z_4838 = default;
V w_4840 = default;
V t_4842 = default;
V d_4844 = default;
V col_4846 = default;
V yaw_4848 = default;
V title_4850 = default;
{ V _t4832 = ListOf(_a4827);
{ V _t4833 = GetIdx(_t4832, 0D);
x_4834 = _t4833; }
{ V _t4835 = GetIdx(_t4832, 1D);
y_4836 = _t4835; }
{ V _t4837 = GetIdx(_t4832, 2D);
z_4838 = _t4837; }
{ V _t4839 = GetIdx(_t4832, 3D);
w_4840 = _t4839; }
{ V _t4841 = GetIdx(_t4832, 4D);
t_4842 = _t4841; }
{ V _t4843 = GetIdx(_t4832, 5D);
d_4844 = _t4843; }
{ V _t4845 = GetIdx(_t4832, 6D);
col_4846 = _t4845; }
{ V _t4847 = GetIdx(_t4832, 7D);
yaw_4848 = _t4847; }
{ V _t4849 = GetIdx(_t4832, 8D);
title_4850 = _t4849; }
}
cs_4852 = FdLibm.Cos(ToNum(yaw_4848));
sn_4853 = FdLibm.Sin(ToNum(yaw_4848));
if (LtN(Call(face_3975, V.Undef, c_4820, ((V)((-sn_4853))), ((V)(cs_4852))), 0.08)) {
return default;
}
L_4854 = Call(L__3986, V.Undef, x_4834, z_4838, yaw_4848);
M_4855 = Call(frame_3976, V.Undef, GetC(c_4820, "p", ref _ic[465]), Call(L_4854, V.Undef, ((V)(((-ToNum(w_4840)) / 2D))), Add(y_4836, t_4842), ((V)(((ToNum(d_4844) / 2D) + 0.06)))), Arr(((V)(cs_4852)), ((V)(0D)), ((V)(sn_4853))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_4822.S("<g transform=\"").V(M_4855).S("\"><text x=\"").V(Call(f1_3974, V.Undef, ((V)((ToNum(w_4840) / 2D))))).S("\" y=\"").V(Call(f1_3974, V.Undef, ((V)(((ToNum(t_4842) / 2D) + 0.95))))).S("\" text-anchor=\"middle\" font-family=\"Georgia, 'Times New Roman', serif\" font-weight=\"700\" font-size=\"").V(Call(f1_3974, V.Undef, ((V)(Min(2.7, (ToNum(t_4842) * 0.58)))))).S("\" letter-spacing=\"0.4\" fill=\"#f2d27a\">").V(title_4850).S("</text><text x=\"").V(Call(f1_3974, V.Undef, ((V)((ToNum(w_4840) - 2.4))))).S("\" y=\"").V(Call(f1_3974, V.Undef, ((V)(((ToNum(t_4842) / 2D) + 0.5))))).S("\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-size=\"1.1\" fill=\"#f2d27a\">").V(GetK(Arr(((V)("I")), ((V)("II")), ((V)("III"))), bi_4831)).S("</text></g>");
return default;
}, 2, "", true));
{
V x_4856 = default;
V z_4857 = default;
V yaw_4858 = default;
V L_4859 = default;
double cs_4860 = 0;
double sn_4861 = 0;
V M_4862 = default;
{ V _t4863 = GetIdx(BK_4625, 2D);
{ V _t4864 = ListOf(_t4863);
{ V _t4865 = GetIdx(_t4864, 0D);
x_4856 = _t4865; }
{ V _t4866 = GetIdx(_t4864, 2D);
z_4857 = _t4866; }
{ V _t4867 = GetIdx(_t4864, 7D);
yaw_4858 = _t4867; }
} }
L_4859 = Call(L__3986, V.Undef, x_4856, z_4857, yaw_4858);
cs_4860 = FdLibm.Cos(ToNum(yaw_4858));
sn_4861 = FdLibm.Sin(ToNum(yaw_4858));
M_4862 = Call(frame_3976, V.Undef, GetC(c_4820, "p", ref _ic[467]), Call(L_4859, V.Undef, ((V)(2D)), ((V)((TY_4626 + 0.06))), ((V)(5.6))), Arr(((V)(cs_4860)), ((V)(0D)), ((V)(sn_4861))), Arr(((V)((-sn_4861))), ((V)(0D)), ((V)(cs_4860))));
f_4822.S("<g transform=\"").V(M_4862).S("\"><text text-anchor=\"middle\" font-family=\"Georgia, serif\" font-weight=\"700\" font-size=\"2.2\" letter-spacing=\"0.6\" fill=\"#e2c26a\">MATISSE</text><text y=\"2.1\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-style=\"italic\" font-size=\"1.2\" fill=\"#d8b85a\">the cut-outs</text></g>");
}
q_4823 = InvokeC(c_4820, "p", ref _ic[468], ((V)((mx_4627 - 1.5))), ((V)((TY_4626 + 0.8))), ((V)((mz_4628 - 1.5))));
k_4824 = GetC(c_4820, "k", ref _ic[469]);
f_4822.S("<path d=\"M").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_4823, 0D)) - (2.6 * ToNum(k_4824))))))).S(" ").V(Call(f1_3974, V.Undef, GetIdx(q_4823, 1D))).S("Q").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_4823, 0D)) - (0.6 * ToNum(k_4824))))))).S(" ").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_4823, 1D)) - (1.8 * ToNum(k_4824))))))).S(" ").V(Call(f1_3974, V.Undef, Add(GetIdx(q_4823, 0D), ((V)((2.6 * ToNum(k_4824))))))).S(" ").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_4823, 1D)) - (1.2 * ToNum(k_4824))))))).S("\" fill=\"none\" stroke=\"#fff\" stroke-width=\"").V(Call(f1_3974, V.Undef, ((V)((0.5 * ToNum(k_4824)))))).S("\" opacity=\"0.75\">").V(Call(an_3977, V.Undef, ((V)("opacity")), ((V)("0.35;0.85;0.35")), ((V)(4.5)))).S("</path>");
return NewObj(1).Put("front", ((V)(f_4822.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_16, "ikebana25", Fn((V _arrowThis4875, int _argc4868, V S_4874, V _a4871, V _a4872, V _a4873, V[] _rest4869) => {
double TY_4876 = 0;
double VX_4877 = 0;
double VZ_4878 = 0;
double VH_4879 = 0;
double IX_4880 = 0;
double IZ_4881 = 0;
V rV_4882 = default;
V sb_4883 = default;
V sd_4884 = default;
V sp_4885 = default;
Tup TIP_4886 = default;
TY_4876 = 1.4;
VX_4877 = (-11D);
VZ_4878 = (-3D);
VH_4879 = 20D;
IX_4880 = 11D;
IZ_4881 = 3D;
rV_4882 = Fn((V _arrowThis4894, int _argc4887, V y_4893, V _a4890, V _a4891, V _a4892, V[] _rest4888) => {
return ((V)((6D * (LtN(y_4893, 7D) ? (0.86 + ((0.14 * ToNum(y_4893)) / 7D)) : (1D - ((0.34 * (ToNum(y_4893) - 7D)) / 13D))))));
}, 1, "", true);
sb_4883 = Arr(((V)((IX_4880 + 1D))), ((V)((TY_4876 + 2.6))), ((V)((IZ_4881 - 0.5))));
sd_4884 = Arr(((V)(3.8)), ((V)(11.4)), ((V)((-1.2))));
sp_4885 = FnTup((V _arrowThis4902, int _argc4895, V t_4901, V _a4898, V _a4899, V _a4900, V[] _rest4896) => {
return CallT(add_34, V.Undef, sb_4883, Call(mul_36, V.Undef, sd_4884, t_4901));
}, 1, "", true);
TIP_4886 = CallT(add_34, V.Undef, Call(sp_4885, V.Undef, ((V)(1D))), Arr(((V)(0.9)), ((V)(0.7)), ((V)(0D))));
return NewObj(6).Put("w", ((V)(56D))).Put("d", ((V)(36D))).Put("small", ((V)(1D))).Put("topH", ((V)(22D))).Put("build", Fn((V _arrowThis4909, int _argc4903, V _a4905, V _a4906, V _a4907, V _a4908, V[] _rest4904) => {
V o_4910 = default;
V on_4911 = default;
V R_4912 = default;
V TR_4913 = default;
V V_4914 = default;
double y0_4915 = 0;
V lerp_4916 = default;
V P1_4917 = default;
V b1_4918 = default;
V P2b_4919 = default;
V b2_4920 = default;
V P3_4921 = default;
V b3_4922 = default;
V ID_4923 = default;
V IB_4924 = default;
V KB_4925 = default;
o_4910 = Arr();
on_4911 = Call(glue_31, V.Undef, o_4910);
R_4912 = Call(R0_30, V.Undef, ((V)("ikebana25")));
TR_4913 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(TY_4876)), ((V)(28D)), ((V)("#2c2f35")), NewObj(2).Put("r", ((V)(0.8))).Put("mat", ((V)("cer"))).V);
InvokeC(o_4910, "push", ref _ic[470], TR_4913);
{
V C1_4926 = default;
V C2_4927 = default;
V EH_4928 = default;
V CA2_4929 = default;
C1_4926 = Call(dec_44, V.Undef, ((V)("#1c1e22")), NewObj(1).Put("op", ((V)(0.7))).V);
C2_4927 = Call(dec_44, V.Undef, ((V)("#4a4e56")), NewObj(1).Put("op", ((V)(0.6))).V);
EH_4928 = Call(dec_44, V.Undef, ((V)("#5a5f68")), NewObj(1).Put("op", ((V)(0.9))).V);
CA2_4929 = Call(dec_44, V.Undef, ((V)("#bfefff")), NewObj(1).Put("op", ((V)(0.22))).V);
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis4937, int _argc4930, V k_4936, V _a4933, V _a4934, V _a4935, V[] _rest4931) => {
double z_4938 = 0;
double ph_4939 = 0;
double x_4940 = 0;
z_4938 = (((-12.5) + (ToNum(k_4936) * 3.1)) + (ToNum(Call(R_4912, V.Undef)) - 0.5));
ph_4939 = (ToNum(Call(R_4912, V.Undef)) * 6D);
x_4940 = ((-25D) + (ToNum(Call(R_4912, V.Undef)) * 3D));
while ((x_4940 < 24D)) {
double Lg_4941 = 0;
double xa_4942 = 0;
Lg_4941 = Min((24D - x_4940), (3D + (ToNum(Call(R_4912, V.Undef)) * 9D)));
xa_4942 = x_4940;
InvokeC((LtN(Call(R_4912, V.Undef), 0.6) ? C1_4926 : C2_4927), "line", ref _ic[471], Call(wv_43, V.Undef, ((V)(6D)), FnTup((V _arrowThis4950, int _argc4943, V t_4949, V _a4946, V _a4947, V _a4948, V[] _rest4944) => {
return new Tup(((V)((xa_4942 + (Lg_4941 * ToNum(t_4949))))), ((V)(TY_4876)), ((V)((z_4938 + (0.4 * FdLibm.Sin((((xa_4942 + (Lg_4941 * ToNum(t_4949))) * 0.4) + ph_4939)))))));
}, 1, "", true)), Y3_40, ((V)((0.15 + (ToNum(Call(R_4912, V.Undef)) * 0.25)))), ((V)(1D)));
x_4940 = (x_4940 + ((Lg_4941 + 1D) + (ToNum(Call(R_4912, V.Undef)) * 4D)));
}
return default;
}, 1, "", true));
Call(seg_56, V.Undef, EH_4928, Arr(((V)((-25.4))), ((V)(TY_4876)), ((V)(13.8))), Arr(((V)(25.4)), ((V)(TY_4876)), ((V)(13.8))), Y3_40, ((V)(0.3)));
Call(seg_56, V.Undef, EH_4928, Arr(((V)((-25.6))), ((V)((TY_4876 - 0.3))), ((V)(14D))), Arr(((V)(25.6)), ((V)((TY_4876 - 0.3))), ((V)(14D))), Z3_41, ((V)(0.25)));
Call(spot_46, V.Undef, CA2_4929, Arr(((V)((VX_4877 + 2.5))), ((V)(TY_4876)), ((V)((VZ_4878 + 9D)))), Y3_40, ((V)(3.2)), ((V)(1.6)), ((V)(0.3)), ((V)(14D)));
Call(spot_46, V.Undef, CA2_4929, Arr(((V)((VX_4877 + 1.8))), ((V)(TY_4876)), ((V)((VZ_4878 + 8.4)))), Y3_40, ((V)(1.4)), ((V)(0.6)), ((V)(0.3)), ((V)(10D)));
Call(on_4911, V.Undef, TR_4913, Arr(C1_4926, C2_4927, EH_4928, CA2_4929));
}
V_4914 = Call(cyl_12, V.Undef, ((V)(VX_4877)), ((V)(TY_4876)), ((V)(VZ_4878)), ((V)(6D)), ((V)(VH_4879)), ((V)("#e3f3fa")), NewObj(4).Put("n", ((V)(8D))).Put("op", ((V)(0.45))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))), Arr(((V)(VH_4879)), ((V)(0D)), ((V)(0.66))))).V);
InvokeC(o_4910, "push", ref _ic[472], V_4914);
{
V FE_4951 = default;
V CU_4952 = default;
V WT_4953 = default;
V STm_4954 = default;
V MO_4955 = default;
V rr_4956 = default;
FE_4951 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.75))).V);
CU_4952 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.4))).V);
WT_4953 = Call(dec_44, V.Undef, ((V)("#8fd0ea")), NewObj(1).Put("op", ((V)(0.22))).V);
STm_4954 = Call(dec_44, V.Undef, ((V)("#4a7a3a")), NewObj(1).Put("op", ((V)(0.5))).V);
MO_4955 = Call(dec_44, V.Undef, ((V)("#2a4a52")), NewObj(1).Put("op", ((V)(0.55))).V);
rr_4956 = Fn((V _arrowThis4964, int _argc4957, V y_4963, V _a4960, V _a4961, V _a4962, V[] _rest4958) => {
return ((V)(H4965((ToNum(y_4963) - TY_4876))));
}, 1, "", true);
Call(band3_3993, V.Undef, WT_4953, ((V)(VX_4877)), ((V)(VZ_4878)), rr_4956, ((V)((TY_4876 + 0.6))), ((V)((TY_4876 + 12.5))), ((V)(0D)), ((V)((2D * PI_17))), ((V)(16D)));
InvokeC(Arr(Arr(((V)(((PI_17 / 2D) - 0.25))), ((V)(0.3))), Arr(((V)(((PI_17 / 2D) + 0.2))), ((V)((-0.2)))), Arr(((V)(((PI_17 / 2D) + 0.05))), ((V)(0.5)))), "forEach", ref _ic[474], Fn((V _arrowThis4977, int _argc4966, V _a4968, V _a4969, V _a4970, V _a4971, V[] _rest4967) => {
V a_4974 = default;
V da_4976 = default;
{ V _t4972 = ListOf(_a4968);
{ V _t4973 = GetIdx(_t4972, 0D);
a_4974 = _t4973; }
{ V _t4975 = GetIdx(_t4972, 1D);
da_4976 = _t4975; }
}
return InvokeC(STm_4954, "line", ref _ic[473], Call(wv_43, V.Undef, ((V)(6D)), Fn((V _arrowThis4985, int _argc4978, V t_4984, V _a4981, V _a4982, V _a4983, V[] _rest4979) => {
double y_4986 = 0;
y_4986 = ((TY_4876 + 1D) + (ToNum(t_4984) * (VH_4879 - 1.4)));
return Call(cP_3989, V.Undef, ((V)(VX_4877)), ((V)(VZ_4878)), Call(rr_4956, V.Undef, ((V)(y_4986))), Add(a_4974, ((V)(((ToNum(da_4976) * ToNum(t_4984)) * 0.3)))), ((V)(y_4986)));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, ((V)(6D)), FnTup((V _arrowThis4994, int _argc4987, V t_4993, V _a4990, V _a4991, V _a4992, V[] _rest4988) => {
return CallT(cN_42, V.Undef, Add(a_4974, ((V)(((ToNum(da_4976) * ToNum(t_4993)) * 0.3)))));
}, 1, "", true)), ((V)(0.3)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis5002, int _argc4995, V k_5001, V _a4998, V _a4999, V _a5000, V[] _rest4996) => {
double a0_5003 = 0;
double a1_5004 = 0;
a0_5003 = ((ToNum(k_5001) * PI_17) / 4D);
a1_5004 = (a0_5003 + (PI_17 / 4D));
InvokeC(CU_4952, "line", ref _ic[475], Arr(Call(cP_3989, V.Undef, ((V)(VX_4877)), ((V)(VZ_4878)), Call(rr_4956, V.Undef, ((V)((TY_4876 + 1D)))), ((V)(a0_5003)), ((V)((TY_4876 + 1D)))), Call(cP_3989, V.Undef, ((V)(VX_4877)), ((V)(VZ_4878)), Call(rr_4956, V.Undef, ((V)((TY_4876 + 6D)))), ((V)(a1_5004)), ((V)((TY_4876 + 6D))))), Call(cN_42, V.Undef, ((V)((a0_5003 + (PI_17 / 8D))))), ((V)(0.14)));
InvokeC(CU_4952, "line", ref _ic[476], Arr(Call(cP_3989, V.Undef, ((V)(VX_4877)), ((V)(VZ_4878)), Call(rr_4956, V.Undef, ((V)((TY_4876 + 1D)))), ((V)(a1_5004)), ((V)((TY_4876 + 1D)))), Call(cP_3989, V.Undef, ((V)(VX_4877)), ((V)(VZ_4878)), Call(rr_4956, V.Undef, ((V)((TY_4876 + 6D)))), ((V)(a0_5003)), ((V)((TY_4876 + 6D))))), Call(cN_42, V.Undef, ((V)((a0_5003 + (PI_17 / 8D))))), ((V)(0.14)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis5012, int _argc5005, V k_5011, V _a5008, V _a5009, V _a5010, V[] _rest5006) => {
return Call(vL_3992, V.Undef, FE_4951, ((V)(VX_4877)), ((V)(VZ_4878)), rr_4956, ((V)(((ToNum(k_5011) * PI_17) / 4D))), ((V)((TY_4876 + 0.2))), ((V)(((TY_4876 + VH_4879) - 0.2))), ((V)(0.16)));
}, 1, "", true));
Call(ringL_3991, V.Undef, FE_4951, ((V)(VX_4877)), ((V)(VZ_4878)), rr_4956, ((V)((TY_4876 + 7D))), ((V)(0.2)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(32D)));
Call(ringL_3991, V.Undef, FE_4951, ((V)(VX_4877)), ((V)(VZ_4878)), rr_4956, ((V)((TY_4876 + 12.5))), ((V)(0.12)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(32D)));
InvokeC(MO_4955, "poly", ref _ic[477], Call(elP_45, V.Undef, Arr(((V)(VX_4877)), ((V)((TY_4876 + VH_4879))), ((V)(VZ_4878))), X3_39, Z3_41, ((V)(2.6)), ((V)(2.6)), ((V)(16D))), Y3_40);
Call(on_4911, V.Undef, V_4914, Arr(WT_4953, STm_4954, CU_4952, FE_4951, MO_4955));
}
y0_4915 = (TY_4876 + VH_4879);
lerp_4916 = FnTup((V _arrowThis5022, int _argc5013, V P_5019, V s_5020, V t_5021, V _a5018, V[] _rest5014) => {
return CallT(add_34, V.Undef, GetK(P_5019, s_5020), Call(mul_36, V.Undef, Call(sub_35, V.Undef, GetK(P_5019, Add(s_5020, ((V)(1D)))), GetK(P_5019, s_5020)), t_5021));
}, 3, "", true);
P1_4917 = Arr(Arr(((V)((VX_4877 - 0.8))), ((V)(y0_4915)), ((V)((VZ_4878 - 0.6)))), Arr(((V)((VX_4877 - 2.6))), ((V)((y0_4915 + 8.5))), ((V)((VZ_4878 - 1.3)))), Arr(((V)((VX_4877 - 1.6))), ((V)((y0_4915 + 17D))), ((V)((VZ_4878 - 2D)))), Arr(((V)((VX_4877 + 2.6))), ((V)((y0_4915 + 24.5))), ((V)((VZ_4878 - 2.4)))), Arr(((V)((VX_4877 + 8.4))), ((V)((y0_4915 + 28.4))), ((V)((VZ_4878 - 2D)))));
b1_4918 = Call(pipe_23, V.Undef, P1_4917, ((V)(0.42)), ((V)("#5a4030")), Call(W__25, V.Undef, NewObj(1).Put("n", ((V)(6D))).V));
InvokeC(b1_4918, "forEach", ref _ic[479], Fn((V _arrowThis5030, int _argc5023, V s_5029, V _a5026, V _a5027, V _a5028, V[] _rest5024) => {
return InvokeC(o_4910, "push", ref _ic[478], s_5029);
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0.6)), ((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(0.35)), ((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0.8)), ((V)((-1D))), ((V)(1D))), Arr(((V)(2D)), ((V)(0.3)), ((V)(1D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0.7)), ((V)((-1D))), ((V)((-1D)))), Arr(((V)(3D)), ((V)(0.25)), ((V)(1D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0.6)), ((V)((-1D))), ((V)(1D))), Arr(((V)(3D)), ((V)(0.95)), ((V)(1D)), ((V)((-1D))))), "forEach", ref _ic[480], Fn((V _arrowThis5047, int _argc5031, V _a5033, V i_5037, V _a5035, V _a5036, V[] _rest5032) => {
Tup p_5048 = default;
V si_5040 = default;
V t_5042 = default;
V sx_5044 = default;
V sz_5046 = default;
{ V _t5038 = ListOf(_a5033);
{ V _t5039 = GetIdx(_t5038, 0D);
si_5040 = _t5039; }
{ V _t5041 = GetIdx(_t5038, 1D);
t_5042 = _t5041; }
{ V _t5043 = GetIdx(_t5038, 2D);
sx_5044 = _t5043; }
{ V _t5045 = GetIdx(_t5038, 3D);
sz_5046 = _t5045; }
}
p_5048 = CallT(add_34, V.Undef, Call(lerp_4916, V.Undef, P1_4917, si_5040, t_5042), Arr(((V)((ToNum(sx_5044) * 0.9))), ((V)(0.3)), ((V)((ToNum(sz_5046) * 0.6)))));
Call(on_4911, V.Undef, GetK(b1_4918, si_5040), (((ToNum(i_5037) % 3D) == 2D) ? Arr(Call(ball_13, V.Undef, p_5048.Get(0), p_5048.Get(1), p_5048.Get(2), ((V)(0.6)), ((V)("#d8507a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)) : Arr(Call(ball_13, V.Undef, p_5048.Get(0), p_5048.Get(1), p_5048.Get(2), ((V)(1.1)), ((V)((NumTruthy((ToNum(i_5037) % 2D)) ? "#f6c2d0" : "#fbe4ea"))), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(9D))).Put("sy", ((V)(0.8))).V), Call(ball_13, V.Undef, p_5048.Get(0), Add(p_5048.Get(1), ((V)(0.75))), Add(p_5048.Get(2), ((V)(0.2))), ((V)(0.35)), ((V)("#c83a6a")), NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V))));
return default;
}, 2, "", true));
P2b_4919 = Arr(Arr(((V)((VX_4877 + 0.9))), ((V)(y0_4915)), ((V)((VZ_4878 + 0.5)))), Arr(((V)((VX_4877 + 4.2))), ((V)((y0_4915 + 4.6))), ((V)((VZ_4878 + 1.6)))), Arr(((V)((VX_4877 + 9D))), ((V)((y0_4915 + 7.2))), ((V)((VZ_4878 + 3D)))), Arr(((V)((VX_4877 + 14.4))), ((V)((y0_4915 + 6.6))), ((V)((VZ_4878 + 4D)))));
b2_4920 = Call(pipe_23, V.Undef, P2b_4919, ((V)(0.32)), ((V)("#4a5a2a")), NewObj(1).Put("n", ((V)(6D))).V);
InvokeC(b2_4920, "forEach", ref _ic[482], Fn((V _arrowThis5056, int _argc5049, V s_5055, V _a5052, V _a5053, V _a5054, V[] _rest5050) => {
return InvokeC(o_4910, "push", ref _ic[481], s_5055);
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0.7)), ((V)(1D))), Arr(((V)(1D)), ((V)(0.3)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0.75)), ((V)(1D))), Arr(((V)(2D)), ((V)(0.4)), ((V)((-1D)))), Arr(((V)(2D)), ((V)(0.9)), ((V)(1D)))), "forEach", ref _ic[483], Fn((V _arrowThis5071, int _argc5057, V _a5059, V i_5063, V _a5061, V _a5062, V[] _rest5058) => {
Tup p_5072 = default;
V si_5066 = default;
V t_5068 = default;
V sg_5070 = default;
{ V _t5064 = ListOf(_a5059);
{ V _t5065 = GetIdx(_t5064, 0D);
si_5066 = _t5065; }
{ V _t5067 = GetIdx(_t5064, 1D);
t_5068 = _t5067; }
{ V _t5069 = GetIdx(_t5064, 2D);
sg_5070 = _t5069; }
}
p_5072 = CallT(add_34, V.Undef, Call(lerp_4916, V.Undef, P2b_4919, si_5066, t_5068), Arr(((V)(0D)), ((V)(0.4)), ((V)((ToNum(sg_5070) * 1.3)))));
Call(on_4911, V.Undef, GetK(b2_4920, si_5066), Arr(Call(ball_13, V.Undef, p_5072.Get(0), p_5072.Get(1), p_5072.Get(2), ((V)(1.7)), ((V)((NumTruthy((ToNum(i_5063) % 2D)) ? "#3f7a34" : "#5a9a44"))), NewObj(5).Put("sx", ((V)(1.5))).Put("sy", ((V)(0.3))).Put("sz", ((V)(0.75))).Put("k", ((V)(3D))).Put("n", ((V)(9D))).V)));
return default;
}, 2, "", true));
P3_4921 = Arr(Arr(((V)((VX_4877 - 0.4))), ((V)(y0_4915)), ((V)((VZ_4878 + 1.2)))), Arr(((V)((VX_4877 - 3.6))), ((V)((y0_4915 + 2.2))), ((V)((VZ_4878 + 3.4)))), Arr(((V)((VX_4877 - 6.6))), ((V)((y0_4915 + 1.8))), ((V)((VZ_4878 + 5.2)))));
b3_4922 = Call(pipe_23, V.Undef, P3_4921, ((V)(0.32)), ((V)("#3f6a2e")), NewObj(1).Put("n", ((V)(6D))).V);
InvokeC(b3_4922, "forEach", ref _ic[485], Fn((V _arrowThis5080, int _argc5073, V s_5079, V _a5076, V _a5077, V _a5078, V[] _rest5074) => {
return InvokeC(o_4910, "push", ref _ic[484], s_5079);
}, 1, "", true));
{
Tup fc_5081 = default;
fc_5081 = new Tup(((V)((VX_4877 - 7.6))), ((V)((y0_4915 + 2.2))), ((V)((VZ_4878 + 5.8))));
Call(on_4911, V.Undef, GetIdx(b3_4922, 1D), InvokeC(Arr(Call(ball_13, V.Undef, ((V)((VX_4877 - 4.6))), ((V)((y0_4915 + 2.6))), ((V)((VZ_4878 + 2.6))), ((V)(2D)), ((V)("#2f5a2a")), NewObj(5).Put("sx", ((V)(1.4))).Put("sy", ((V)(0.3))).Put("sz", ((V)(0.7))).Put("k", ((V)(3D))).Put("n", ((V)(9D))).V), Call(ball_13, V.Undef, ((V)((VX_4877 - 5.4))), ((V)((y0_4915 + 2.4))), ((V)((VZ_4878 + 6.4))), ((V)(1.8)), ((V)("#2f5a2a")), NewObj(5).Put("sx", ((V)(1.3))).Put("sy", ((V)(0.3))).Put("sz", ((V)(0.7))).Put("k", ((V)(3D))).Put("n", ((V)(9D))).V), Call(ball_13, V.Undef, fc_5081.Get(0), fc_5081.Get(1), fc_5081.Get(2), ((V)(2.2)), ((V)("#b81e34")), NewObj(3).Put("sy", ((V)(0.6))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).V)), "concat", ref _ic[486], Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis5089, int _argc5082, V i_5088, V _a5085, V _a5086, V _a5087, V[] _rest5083) => {
double a_5090 = 0;
a_5090 = (((ToNum(i_5088) / 5D) * 2D) * PI_17);
return Call(ball_13, V.Undef, Add(fc_5081.Get(0), ((V)((FdLibm.Cos(a_5090) * 1.5)))), Add(fc_5081.Get(1), ((V)(1.1))), Add(fc_5081.Get(2), ((V)((FdLibm.Sin(a_5090) * 1.5)))), ((V)(1.2)), ((V)((NumTruthy((ToNum(i_5088) % 2D)) ? "#d8283e" : "#e8344a"))), NewObj(3).Put("sy", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(9D))).V);
return default;
}, 1, "", true)), Arr(Call(ball_13, V.Undef, fc_5081.Get(0), Add(fc_5081.Get(1), ((V)(1.6))), fc_5081.Get(2), ((V)(0.7)), ((V)("#f2c230")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V))));
}
ID_4923 = Call(cyl_12, V.Undef, ((V)(IX_4880)), ((V)(TY_4876)), ((V)(IZ_4881)), ((V)(6.4)), ((V)(2.6)), ((V)("#1e1f22")), NewObj(4).Put("n", ((V)(28D))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(0.8)), ((V)(0D)), ((V)(0.92))), Arr(((V)(2.6)), ((V)(0D)), ((V)(1D))))).V);
InvokeC(o_4910, "push", ref _ic[487], ID_4923);
{
double yT_5091 = 0;
V SD_5092 = default;
V RK_5093 = default;
V AS_5094 = default;
V RM_5095 = default;
V GL2_5096 = default;
V sx_5097 = default;
V sz_5098 = default;
yT_5091 = (TY_4876 + 2.6);
SD_5092 = Call(dec_44, V.Undef, ((V)("#d9ceb3")));
RK_5093 = Call(dec_44, V.Undef, ((V)("#b3a586")), NewObj(1).Put("op", ((V)(0.9))).V);
AS_5094 = Call(dec_44, V.Undef, ((V)("#8a8580")), NewObj(1).Put("op", ((V)(0.8))).V);
RM_5095 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.22))).V);
GL2_5096 = Call(dec_44, V.Undef, ((V)("#c9a66a")), NewObj(1).Put("op", ((V)(0.5))).V);
sx_5097 = GetIdx(sb_4883, 0D);
sz_5098 = GetIdx(sb_4883, 2D);
InvokeC(SD_5092, "poly", ref _ic[488], Call(elP_45, V.Undef, Arr(((V)(IX_4880)), ((V)(yT_5091)), ((V)(IZ_4881))), X3_39, Z3_41, ((V)(5.6)), ((V)(5.6)), ((V)(28D))), Y3_40);
InvokeC(Arr(((V)(1.2)), ((V)(2.2)), ((V)(3.2))), "forEach", ref _ic[489], Fn((V _arrowThis5106, int _argc5099, V r_5105, V _a5102, V _a5103, V _a5104, V[] _rest5100) => {
return Call(ringY_51, V.Undef, RK_5093, sx_5097, sz_5098, r_5105, ((V)(yT_5091)), ((V)(0.16)), ((V)(28D)));
}, 1, "", true));
InvokeC(Arr(((V)(4.1)), ((V)(4.7)), ((V)((-4.3)))), "forEach", ref _ic[490], Fn((V _arrowThis5114, int _argc5107, V dz_5113, V _a5110, V _a5111, V _a5112, V[] _rest5108) => {
double h_5115 = 0;
h_5115 = System.Math.Sqrt(Max(0D, ((5.3 * 5.3) - (ToNum(dz_5113) * ToNum(dz_5113)))));
Call(seg_56, V.Undef, RK_5093, Arr(((V)((IX_4880 - h_5115))), ((V)(yT_5091)), Add(((V)(IZ_4881)), dz_5113)), Arr(((V)((IX_4880 + h_5115))), ((V)(yT_5091)), Add(((V)(IZ_4881)), dz_5113)), Y3_40, ((V)(0.16)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0.7)), ((V)(0.4))), Arr(((V)((-0.5))), ((V)(0.8))), Arr(((V)(0.3)), ((V)((-0.7))))), "forEach", ref _ic[491], Fn((V _arrowThis5127, int _argc5116, V _a5118, V _a5119, V _a5120, V _a5121, V[] _rest5117) => {
V dx_5124 = default;
V dz_5126 = default;
{ V _t5122 = ListOf(_a5118);
{ V _t5123 = GetIdx(_t5122, 0D);
dx_5124 = _t5123; }
{ V _t5125 = GetIdx(_t5122, 1D);
dz_5126 = _t5125; }
}
return Call(spot_46, V.Undef, AS_5094, Arr(Add(sx_5097, dx_5124), ((V)(yT_5091)), Add(sz_5098, dz_5126)), Y3_40, ((V)(0.3)), ((V)(0.2)), dx_5124, ((V)(6D)));
}, 1, "", true));
Call(ringY_51, V.Undef, RM_5095, ((V)(IX_4880)), ((V)(IZ_4881)), ((V)(6.25)), ((V)(yT_5091)), ((V)(0.25)), ((V)(40D)));
Call(ringC_52, V.Undef, GL2_5096, ((V)(IX_4880)), ((V)(IZ_4881)), ((V)(6.3)), ((V)((TY_4876 + 2.2))), ((V)(0.16)), ((V)(40D)));
Call(on_4911, V.Undef, ID_4923, InvokeC(Arr(SD_5092, RK_5093, AS_5094, RM_5095, GL2_5096, Call(rod_22, V.Undef, Call(sp_4885, V.Undef, ((V)(0D))), Call(sp_4885, V.Undef, ((V)(0.12))), ((V)(0.14)), ((V)("#d8c0a0")), NewObj(1).Put("n", ((V)(4D))).V), Call(rod_22, V.Undef, Call(sp_4885, V.Undef, ((V)(0.12))), Call(sp_4885, V.Undef, ((V)(0.93))), ((V)(0.24)), ((V)("#6a2f22")), NewObj(1).Put("n", ((V)(5D))).V), Call(rod_22, V.Undef, Call(sp_4885, V.Undef, ((V)(0.93))), Call(sp_4885, V.Undef, ((V)(0.98))), ((V)(0.26)), ((V)("#ff6a2a")), Call(em_3978, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), CallSpread(ball_13, V.Undef, new ArrBuilder().Spread(Call(sp_4885, V.Undef, ((V)(0.955)))).Add(((V)(0.33))).Add(((V)("#ff8a3a"))).Add(Call(em_3978, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V)).V)), "concat", ref _ic[492], Call(pipe_23, V.Undef, Arr(Call(sp_4885, V.Undef, ((V)(0.98))), Call(add_34, V.Undef, Call(sp_4885, V.Undef, ((V)(1D))), Arr(((V)(0.4)), ((V)(0.4)), ((V)(0D)))), Call(add_34, V.Undef, Call(sp_4885, V.Undef, ((V)(1D))), Arr(((V)(0.9)), ((V)(0.45)), ((V)(0D))))), ((V)(0.2)), ((V)("#a8a39c")), NewObj(1).Put("n", ((V)(5D))).V)));
}
IB_4924 = Call(box_11, V.Undef, ((V)(15D)), ((V)(TY_4876)), ((V)((-9D))), ((V)(12D)), ((V)(2.4)), ((V)(4.4)), ((V)("#d8b88a")), Call(W__25, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
InvokeC(o_4910, "push", ref _ic[493], IB_4924);
{
V G_5128 = default;
V LBL_5129 = default;
V SP_5130 = default;
V TX_5131 = default;
double yT_5132 = 0;
G_5128 = Call(dec_44, V.Undef, ((V)("#b8935e")), NewObj(1).Put("op", ((V)(0.6))).V);
LBL_5129 = Call(dec_44, V.Undef, ((V)("#f4ead8")));
SP_5130 = Call(dec_44, V.Undef, ((V)("#c8303a")));
TX_5131 = Call(dec_44, V.Undef, ((V)("#3a2a22")), NewObj(1).Put("op", ((V)(0.85))).V);
yT_5132 = (TY_4876 + 2.4);
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis5140, int _argc5133, V k_5139, V _a5136, V _a5137, V _a5138, V[] _rest5134) => {
return InvokeC(G_5128, "line", ref _ic[494], Call(wv_43, V.Undef, ((V)(12D)), FnTup((V _arrowThis5148, int _argc5141, V t_5147, V _a5144, V _a5145, V _a5146, V[] _rest5142) => {
return new Tup(((V)((9.2 + (ToNum(t_5147) * 11.6)))), ((V)(yT_5132)), ((V)((((-10.7) + (ToNum(k_5139) * 1.1)) + (0.15 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_5147) * 9D))), k_5139))))))));
}, 1, "", true)), Y3_40, ((V)(0.12)));
}, 1, "", true));
InvokeC(LBL_5129, "poly", ref _ic[495], Arr(Arr(((V)(11D)), ((V)(yT_5132)), ((V)((-10.4)))), Arr(((V)(15.4)), ((V)(yT_5132)), ((V)((-10.4)))), Arr(((V)(15.4)), ((V)(yT_5132)), ((V)((-7.6)))), Arr(((V)(11D)), ((V)(yT_5132)), ((V)((-7.6))))), Y3_40);
InvokeC(SP_5130, "poly", ref _ic[496], Call(elP_45, V.Undef, Arr(((V)(16.8)), ((V)(yT_5132)), ((V)((-9D)))), X3_39, Z3_41, ((V)(0.9)), ((V)(0.9)), ((V)(12D))), Y3_40);
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis5156, int _argc5149, V k_5155, V _a5152, V _a5153, V _a5154, V[] _rest5150) => {
return Call(seg_56, V.Undef, TX_5131, Arr(((V)(11.6)), ((V)(yT_5132)), ((V)(((-9.9) + (ToNum(k_5155) * 0.85))))), Arr(((V)((14.8 - ((ToNum(k_5155) % 2D) * 1.2)))), ((V)(yT_5132)), ((V)(((-9.9) + (ToNum(k_5155) * 0.85))))), Y3_40, ((V)(0.22)));
}, 1, "", true));
Call(on_4911, V.Undef, IB_4924, InvokeC(Arr(G_5128, LBL_5129, SP_5130, TX_5131), "concat", ref _ic[497], Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis5164, int _argc5157, V k_5163, V _a5160, V _a5161, V _a5162, V[] _rest5158) => {
return Call(rod_22, V.Undef, Arr(((V)(21D)), ((V)(((TY_4876 + 0.8) + ((ToNum(k_5163) % 2D) * 0.7)))), ((V)(((-10D) + (ToNum(k_5163) * 0.6))))), Arr(((V)(23.4)), ((V)(((TY_4876 + 0.8) + ((ToNum(k_5163) % 2D) * 0.7)))), ((V)(((-10.1) + (ToNum(k_5163) * 0.62))))), ((V)(0.22)), ((V)("#7a3a2a")), NewObj(1).Put("n", ((V)(4D))).V);
}, 1, "", true))));
}
InvokeC(Arr(Arr(((V)(0.5)), ((V)(3.2)), ((V)(0.47)), ((V)("#8a8580"))), Arr(((V)(0.8)), ((V)(2.4)), ((V)(0.48)), ((V)("#a39e96"))), Arr(((V)(0.6)), ((V)(1.7)), ((V)(0.5)), ((V)("#6f6a64")))), "reduce", ref _ic[499], Fn((V _arrowThis5182, int _argc5165, V y_5171, V _a5168, V i_5172, V _a5170, V[] _rest5166) => {
double h_5183 = 0;
double z_5184 = 0;
V c_5185 = default;
V S1_5186 = default;
V HL_5187 = default;
V FK_5188 = default;
V p_5189 = default;
V n_5190 = default;
V x_5175 = default;
V r_5177 = default;
V sy_5179 = default;
V col_5181 = default;
{ V _t5173 = ListOf(_a5168);
{ V _t5174 = GetIdx(_t5173, 0D);
x_5175 = _t5174; }
{ V _t5176 = GetIdx(_t5173, 1D);
r_5177 = _t5176; }
{ V _t5178 = GetIdx(_t5173, 2D);
sy_5179 = _t5178; }
{ V _t5180 = GetIdx(_t5173, 3D);
col_5181 = _t5180; }
}
h_5183 = (ToNum(r_5177) * ToNum(sy_5179));
z_5184 = (9D - (ToNum(i_5172) * 0.15));
c_5185 = Arr(x_5175, Add(y_5171, ((V)(h_5183))), ((V)(z_5184)));
S1_5186 = Call(ball_13, V.Undef, x_5175, Add(y_5171, ((V)(h_5183))), ((V)(z_5184)), r_5177, col_5181, NewObj(3).Put("sy", sy_5179).Put("k", ((V)(4D))).Put("n", ((V)(12D))).V);
InvokeC(o_4910, "push", ref _ic[498], S1_5186);
HL_5187 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.45))).V);
FK_5188 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_5181, ((V)(0.7))), NewObj(1).Put("op", ((V)(0.7))).V);
{ V _t5191 = Call(elS_3996, V.Undef, c_5185, r_5177, ((V)(h_5183)), r_5177, Arr(((V)((-0.35))), ((V)(1D)), ((V)((-0.3)))));
{ V _t5192 = ListOf(_t5191);
{ V _t5193 = GetIdx(_t5192, 0D);
p_5189 = _t5193; }
{ V _t5194 = GetIdx(_t5192, 1D);
n_5190 = _t5194; }
} }
Call(spot_46, V.Undef, HL_5187, p_5189, n_5190, ((V)((ToNum(r_5177) * 0.3))), ((V)((ToNum(r_5177) * 0.16))), ((V)(0.5)), ((V)(8D)));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis5201, int _argc5195, V _a5197, V _a5198, V _a5199, V _a5200, V[] _rest5196) => {
{ V _t5202 = Call(elS_3996, V.Undef, c_5185, r_5177, ((V)(h_5183)), r_5177, Arr(((V)(((ToNum(Call(R_4912, V.Undef)) - 0.5) * 2D))), Add(((V)(0.3)), Call(R_4912, V.Undef)), ((V)(((ToNum(Call(R_4912, V.Undef)) - 0.3) * 2D)))));
{ V _t5203 = ListOf(_t5202);
{ V _t5204 = GetIdx(_t5203, 0D);
p_5189 = _t5204; }
{ V _t5205 = GetIdx(_t5203, 1D);
n_5190 = _t5205; }
} }
Call(spot_46, V.Undef, FK_5188, p_5189, n_5190, ((V)((0.12 + (ToNum(Call(R_4912, V.Undef)) * 0.14)))), ((V)((0.1 + (ToNum(Call(R_4912, V.Undef)) * 0.08)))), ((V)((ToNum(Call(R_4912, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_4911, V.Undef, S1_5186, Arr(FK_5188, HL_5187));
return Add(y_5171, ((V)((2D * h_5183))));
return default;
}, 3, "", true), ((V)(TY_4876)));
KB_4925 = Call(ball_13, V.Undef, ((V)((-20D))), ((V)((TY_4876 + 3D))), ((V)(8D)), ((V)(3D)), ((V)("#4f7a3a")), NewObj(3).Put("k", ((V)(5D))).Put("n", ((V)(14D))).Put("mat", ((V)("fab"))).V);
InvokeC(o_4910, "push", ref _ic[500], KB_4925);
{
V c_5206 = default;
V TW_5207 = default;
V M1_5208 = default;
V M2_5209 = default;
c_5206 = Arr(((V)((-20D))), ((V)((TY_4876 + 3D))), ((V)(8D)));
TW_5207 = Call(dec_44, V.Undef, ((V)("#b89a6a")), NewObj(1).Put("op", ((V)(0.9))).V);
M1_5208 = Call(dec_44, V.Undef, ((V)("#6f9a4a")), NewObj(1).Put("op", ((V)(0.7))).V);
M2_5209 = Call(dec_44, V.Undef, ((V)("#2f5a26")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Arr(((V)(0.4)), ((V)(1.5)), ((V)(2.6))), "forEach", ref _ic[504], Fn((V _arrowThis5217, int _argc5210, V ph_5216, V _a5213, V _a5214, V _a5215, V[] _rest5211) => {
V Q_5218 = default;
Q_5218 = Call(wv_43, V.Undef, ((V)(24D)), FnTup((V _arrowThis5226, int _argc5219, V t_5225, V _a5222, V _a5223, V _a5224, V[] _rest5220) => {
double a_5227 = 0;
V d_5228 = default;
a_5227 = ((ToNum(t_5225) * 2D) * PI_17);
d_5228 = Arr(((V)((FdLibm.Cos(a_5227) * FdLibm.Cos(ToNum(ph_5216))))), ((V)(FdLibm.Sin(a_5227))), ((V)((FdLibm.Cos(a_5227) * FdLibm.Sin(ToNum(ph_5216))))));
return new Tup(Call(add_34, V.Undef, c_5206, Call(mul_36, V.Undef, d_5228, ((V)(3.02)))), d_5228);
return default;
}, 1, "", true));
InvokeC(TW_5207, "line", ref _ic[503], InvokeC(Q_5218, "map", ref _ic[501], Fn((V _arrowThis5236, int _argc5229, V q_5235, V _a5232, V _a5233, V _a5234, V[] _rest5230) => {
return GetIdx(q_5235, 0D);
}, 1, "", true)), InvokeC(Q_5218, "map", ref _ic[502], Fn((V _arrowThis5244, int _argc5237, V q_5243, V _a5240, V _a5241, V _a5242, V[] _rest5238) => {
return GetIdx(q_5243, 1D);
}, 1, "", true)), ((V)(0.14)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis5251, int _argc5245, V _a5247, V _a5248, V _a5249, V _a5250, V[] _rest5246) => {
V d_5252 = default;
d_5252 = Call(nz_38, V.Undef, Arr(((V)(((ToNum(Call(R_4912, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_4912, V.Undef)) * 1.4) - 0.2))), ((V)(((ToNum(Call(R_4912, V.Undef)) - 0.5) * 2D)))));
Call(spot_46, V.Undef, (LtN(Call(R_4912, V.Undef), 0.5) ? M1_5208 : M2_5209), Call(add_34, V.Undef, c_5206, Call(mul_36, V.Undef, d_5252, ((V)(3D)))), d_5252, ((V)(0.25)), ((V)(0.18)), ((V)((ToNum(Call(R_4912, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_4911, V.Undef, KB_4925, InvokeC(Arr(M1_5208, M2_5209, TW_5207), "concat", ref _ic[505], Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis5260, int _argc5253, V i_5259, V _a5256, V _a5257, V _a5258, V[] _rest5254) => {
double a_5261 = 0;
a_5261 = (ToNum(i_5259) * 2.1);
return Call(ball_13, V.Undef, ((V)(((-20D) + (FdLibm.Cos(a_5261) * 0.8)))), ((V)((TY_4876 + 6.3))), ((V)((8D + (FdLibm.Sin(a_5261) * 0.8)))), ((V)(0.9)), ((V)("#7ab84a")), NewObj(4).Put("sx", ((V)(1.4))).Put("sy", ((V)(0.35))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
return default;
}, 1, "", true))));
}
return o_4910;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis5269, int _argc5262, V c_5268, V _a5265, V _a5266, V _a5267, V[] _rest5263) => {
V q_5270 = default;
V k_5271 = default;
V g_5272 = default;
V sm_5273 = default;
q_5270 = InvokeC(c_5268, "p", ref _ic[506], TIP_4886.Get(0), TIP_4886.Get(1), TIP_4886.Get(2));
k_5271 = GetC(c_5268, "k", ref _ic[507]);
g_5272 = InvokeC(c_5268, "p", ref _ic[508], ((V)((VX_4877 - 3D))), ((V)((TY_4876 + 10D))), ((V)((VZ_4878 + 5D))));
sm_5273 = ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_3985, V.Undef, q_5270)).S(") scale(").V(Call(f1_3974, V.Undef, k_5271)).S(")\"><g><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;7;-5;3;0\" dur=\"6s\" repeatCount=\"indefinite\"/><path d=\"M0 0C-1.5 -4 1.8 -7 0.4 -11S-1.6 -18 0.8 -22S2.6 -28 0.2 -32\" fill=\"none\" stroke=\"url(#q25sm)\" stroke-width=\"0.55\" stroke-linecap=\"round\" stroke-dasharray=\"6 2.4\">").V(Call(an_3977, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-16.8")), ((V)(3.2)))).S("</path><path d=\"M0.2 -6C2 -10 -1 -14 1.4 -19S0 -26 2.2 -30\" fill=\"none\" stroke=\"url(#q25sm)\" stroke-width=\"0.3\" opacity=\"0.7\"/></g></g>").End()));
return NewObj(2).Put("defs", ((V)("<linearGradient id=\"q25sm\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"-32\"><stop offset=\"0\" stop-color=\"#ece8e0\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#ece8e0\" stop-opacity=\"0\"/></linearGradient>"))).Put("front", ((V)(JsStrBuf.Begin().V(sm_5273).S("<ellipse cx=\"").V(Call(f1_3974, V.Undef, GetIdx(g_5272, 0D))).S("\" cy=\"").V(Call(f1_3974, V.Undef, GetIdx(g_5272, 1D))).S("\" rx=\"").V(Call(f1_3974, V.Undef, ((V)((0.7 * ToNum(k_5271)))))).S("\" ry=\"").V(Call(f1_3974, V.Undef, ((V)((6D * ToNum(k_5271)))))).S("\" fill=\"#ffffff\" opacity=\"0.3\">").V(Call(an_3977, V.Undef, ((V)("opacity")), ((V)("0.1;0.55;0.1")), ((V)(5D)))).S("</ellipse>").End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_16, "chrono25", Fn((V _arrowThis5281, int _argc5274, V S_5280, V _a5277, V _a5278, V _a5279, V[] _rest5275) => {
V B_5282 = default;
V L0_5283 = default;
B_5282 = InvokeC(N_16, "chrono", ref _ic[509], S_5280);
L0_5283 = GetIdx(GetC(B_5282, "layers", ref _ic[510]), 0D);
return Object_assign(NewObj(0).V, B_5282, NewObj(3).Put("fx", Fn((V _arrowThis5291, int _argc5284, V c_5290, V _a5287, V _a5288, V _a5289, V[] _rest5285) => {
V F_5292 = default;
F_5292 = Object_assign(NewObj(0).V, InvokeC(B_5282, "fx", ref _ic[511], c_5290));
if (LtN(Call(face_3975, V.Undef, c_5290, ((V)(0D)), ((V)(1D))), 0.05)) {
Set(F_5292, "front", InvokeC(GetC(F_5292, "front", ref _ic[512]), "replace", ref _ic[513], NewRegExp(RX0, "^<g transform=\"translate\\([^\"]*\\) scale\\([^\"]*\\)\">.*?<\\/g>", ""), ((V)(""))));
}
return F_5292;
return default;
}, 1, "fx", true)).Put("build", Fn((V _arrowThis5300, int _argc5293, V P_5299, V _a5296, V _a5297, V _a5298, V[] _rest5294) => {
V o_5301 = default;
V on_5302 = default;
V R_5303 = default;
V MT_5304 = default;
V CEN_5305 = default;
V M0_5306 = default;
V c0_5307 = default;
V BS_5308 = default;
V ST_5309 = default;
V PN_5310 = default;
o_5301 = InvokeC(B_5282, "build", ref _ic[514], P_5299);
on_5302 = Call(glue_31, V.Undef, o_5301);
R_5303 = Call(R0_30, V.Undef, ((V)("chrono25")));
MT_5304 = InvokeC(o_5301, "filter", ref _ic[518], Fn((V _arrowThis5318, int _argc5311, V S1_5317, V _a5314, V _a5315, V _a5316, V[] _rest5312) => {
return (((SEqS(GetC(S1_5317, "col", ref _ic[515]), "#4b4a4c") || SEqS(GetC(S1_5317, "col", ref _ic[516]), "#2e2d30")) && !(Truthy(GetC(S1_5317, "par", ref _ic[517])))) ? V.True : V.False);
}, 1, "", true));
CEN_5305 = FnTup((V _arrowThis5326, int _argc5319, V S1_5325, V _a5322, V _a5323, V _a5324, V[] _rest5320) => {
Tup L_5327 = default;
L_5327 = CallT(bb_48, V.Undef, S1_5325);
return new Tup(((V)((ToNum(Add(L_5327.Get(0), L_5327.Get(1))) / 2D))), ((V)((ToNum(Add(L_5327.Get(2), L_5327.Get(3))) / 2D))), ((V)((ToNum(Add(L_5327.Get(4), L_5327.Get(5))) / 2D))));
return default;
}, 1, "", true);
M0_5306 = GetIdx(MT_5304, 0D);
c0_5307 = (M0_5306 is var _t5328 && !Truthy(_t5328) ? _t5328 : Call(CEN_5305, V.Undef, M0_5306));
if (Truthy(M0_5306)) {
InvokeC(InvokeC(MT_5304, "slice", ref _ic[519], ((V)(1D))), "forEach", ref _ic[520], Fn((V _arrowThis5336, int _argc5329, V S1_5335, V _a5332, V _a5333, V _a5334, V[] _rest5330) => {
V d_5337 = default;
d_5337 = Call(sub_35, V.Undef, Call(CEN_5305, V.Undef, S1_5335), c0_5307);
Set(S1_5335, "par", M0_5306);
if ((Hypot(ToNum(GetIdx(d_5337, 0D)), ToNum(GetIdx(d_5337, 1D)), ToNum(GetIdx(d_5337, 2D))) > 0.5)) {
Set(S1_5335, "fn", Call(nz_38, V.Undef, d_5337));
}
return default;
}, 1, "", true));
}
{
V PNo_5338 = default;
V STo_5339 = default;
PNo_5338 = InvokeC(o_5301, "find", ref _ic[523], Fn((V _arrowThis5347, int _argc5340, V S1_5346, V _a5343, V _a5344, V _a5345, V[] _rest5341) => {
return ((SEqS(GetC(S1_5346, "col", ref _ic[521]), "#9aa3a8") && !(Truthy(GetC(S1_5346, "par", ref _ic[522])))) ? V.True : V.False);
}, 1, "", true));
STo_5339 = InvokeC(o_5301, "find", ref _ic[526], Fn((V _arrowThis5355, int _argc5348, V S1_5354, V _a5351, V _a5352, V _a5353, V[] _rest5349) => {
return ((SEqS(GetC(S1_5354, "col", ref _ic[524]), "#3a2416") && !(Truthy(GetC(S1_5354, "par", ref _ic[525])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy((PNo_5338 is var _t5356 && !Truthy(_t5356) ? _t5356 : STo_5339))) {
Set(PNo_5338, "par", STo_5339);
}
}
BS_5308 = Call(at_49, V.Undef, o_5301, Arr(((V)((-12D))), ((V)(2.5)), ((V)(0D))), ((V)("#16161a")));
ST_5309 = Call(at_49, V.Undef, o_5301, Arr(((V)(15D)), ((V)(1.5)), ((V)(0D))), ((V)("#3a2416")));
PN_5310 = Call(at_49, V.Undef, o_5301, Arr(((V)(15D)), ((V)(5D)), ((V)(0D))), ((V)("#9aa3a8")), ((V)(0.6)), ((V)(1D)));
if (Truthy(BS_5308)) {
double yT_5357 = 0;
V IN_5358 = default;
V TK_5359 = default;
V SH_5360 = default;
V RP_5361 = default;
V GL_5362 = default;
double x0_5363 = 0;
double x1_5364 = 0;
double z0_5365 = 0;
double z1_5366 = 0;
V PQ_5367 = default;
V EN_5368 = default;
yT_5357 = 5D;
IN_5358 = Call(dec_44, V.Undef, BR_18, NewObj(1).Put("op", ((V)(0.95))).V);
TK_5359 = Call(dec_44, V.Undef, ((V)("#c9a24a")), NewObj(1).Put("op", ((V)(0.9))).V);
SH_5360 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.07))).V);
RP_5361 = Call(dec_44, V.Undef, ((V)("#3a3a44")), NewObj(1).Put("op", ((V)(0.6))).V);
GL_5362 = Call(dec_44, V.Undef, ((V)("#6ac8ff")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.85))).V);
x0_5363 = (-24.3);
x1_5364 = 0.3;
z0_5365 = (-9.3);
z1_5366 = 9.3;
InvokeC(Arr(Arr(((V)(x0_5363)), ((V)(z0_5365)), ((V)(x1_5364)), ((V)(z0_5365))), Arr(((V)(x1_5364)), ((V)(z0_5365)), ((V)(x1_5364)), ((V)(z1_5366))), Arr(((V)(x1_5364)), ((V)(z1_5366)), ((V)(x0_5363)), ((V)(z1_5366))), Arr(((V)(x0_5363)), ((V)(z1_5366)), ((V)(x0_5363)), ((V)(z0_5365)))), "forEach", ref _ic[527], Fn((V _arrowThis5384, int _argc5369, V _a5371, V _a5372, V _a5373, V _a5374, V[] _rest5370) => {
V a_5377 = default;
V b_5379 = default;
V c2_5381 = default;
V d_5383 = default;
{ V _t5375 = ListOf(_a5371);
{ V _t5376 = GetIdx(_t5375, 0D);
a_5377 = _t5376; }
{ V _t5378 = GetIdx(_t5375, 1D);
b_5379 = _t5378; }
{ V _t5380 = GetIdx(_t5375, 2D);
c2_5381 = _t5380; }
{ V _t5382 = GetIdx(_t5375, 3D);
d_5383 = _t5382; }
}
return Call(seg_56, V.Undef, IN_5358, Arr(a_5377, ((V)(yT_5357)), b_5379), Arr(c2_5381, ((V)(yT_5357)), d_5383), Y3_40, ((V)(0.3)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(x0_5363)), ((V)(z0_5365))), Arr(((V)(x1_5364)), ((V)(z0_5365))), Arr(((V)(x0_5363)), ((V)(z1_5366))), Arr(((V)(x1_5364)), ((V)(z1_5366)))), "forEach", ref _ic[528], Fn((V _arrowThis5396, int _argc5385, V _a5387, V _a5388, V _a5389, V _a5390, V[] _rest5386) => {
V x_5393 = default;
V z_5395 = default;
{ V _t5391 = ListOf(_a5387);
{ V _t5392 = GetIdx(_t5391, 0D);
x_5393 = _t5392; }
{ V _t5394 = GetIdx(_t5391, 1D);
z_5395 = _t5394; }
}
return Call(spot_46, V.Undef, IN_5358, Arr(x_5393, ((V)(yT_5357)), z_5395), Y3_40, ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(8D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(48D)), Fn((V _arrowThis5404, int _argc5397, V i_5403, V _a5400, V _a5401, V _a5402, V[] _rest5398) => {
double a_5405 = 0;
double l_5406 = 0;
double r0_5407 = 0;
a_5405 = (((ToNum(i_5403) / 48D) * 2D) * PI_17);
l_5406 = (NumTruthy((ToNum(i_5403) % 4D)) ? 0.4 : 0.8);
r0_5407 = 8.4;
Call(seg_56, V.Undef, TK_5359, Arr(((V)(((-12D) + (FdLibm.Cos(a_5405) * r0_5407)))), ((V)(yT_5357)), ((V)((FdLibm.Sin(a_5405) * r0_5407)))), Arr(((V)(((-12D) + (FdLibm.Cos(a_5405) * (r0_5407 + l_5406))))), ((V)(yT_5357)), ((V)((FdLibm.Sin(a_5405) * (r0_5407 + l_5406))))), Y3_40, ((V)((NumTruthy((ToNum(i_5403) % 4D)) ? 0.1 : 0.2))));
return default;
}, 1, "", true));
InvokeC(SH_5360, "poly", ref _ic[529], Arr(Arr(((V)((-24D))), ((V)(yT_5357)), ((V)((-2D)))), Arr(((V)((-18D))), ((V)(yT_5357)), ((V)((-9.4)))), Arr(((V)((-14.6))), ((V)(yT_5357)), ((V)((-9.4)))), Arr(((V)((-20.6))), ((V)(yT_5357)), ((V)((-2D))))), Y3_40);
InvokeC(SH_5360, "poly", ref _ic[530], Arr(Arr(((V)((-6D))), ((V)(yT_5357)), ((V)(9.4))), Arr(((V)(0D)), ((V)(yT_5357)), ((V)(2D))), Arr(((V)(0.2)), ((V)(yT_5357)), ((V)(4.4))), Arr(((V)((-3.6))), ((V)(yT_5357)), ((V)(9.4)))), Y3_40);
InvokeC(Arr(((V)(2.2)), ((V)(3.2)), ((V)(4.2))), "forEach", ref _ic[532], Fn((V _arrowThis5415, int _argc5408, V r_5414, V _a5411, V _a5412, V _a5413, V[] _rest5409) => {
return InvokeC(RP_5361, "line", ref _ic[531], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis5423, int _argc5416, V t_5422, V _a5419, V _a5420, V _a5421, V[] _rest5417) => {
double a_5424 = 0;
a_5424 = (PI_17 + ((ToNum(t_5422) * PI_17) / 2D));
return new Tup(((V)(((-24D) + ((FdLibm.Cos(a_5424) * (-ToNum(r_5414))) * 0.9)))), ((V)(yT_5357)), ((V)((9D + (FdLibm.Sin(a_5424) * ToNum(r_5414))))));
return default;
}, 1, "", true)), Y3_40, ((V)(0.08)));
}, 1, "", true));
InvokeC(Arr(Arr(Z3_41, ((V)(10D)), ((V)(1D))), Arr(Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)((-10D))), ((V)(1D)))), "forEach", ref _ic[533], Fn((V _arrowThis5436, int _argc5425, V _a5427, V _a5428, V _a5429, V _a5430, V[] _rest5426) => {
V n_5433 = default;
V z_5435 = default;
{ V _t5431 = ListOf(_a5427);
{ V _t5432 = GetIdx(_t5431, 0D);
n_5433 = _t5432; }
{ V _t5434 = GetIdx(_t5431, 1D);
z_5435 = _t5434; }
}
Call(seg_56, V.Undef, IN_5358, Arr(((V)((-23D))), ((V)(4.2)), z_5435), Arr(((V)((-1D))), ((V)(4.2)), z_5435), n_5433, ((V)(0.25)));
Call(seg_56, V.Undef, GL_5362, Arr(((V)((-22D))), ((V)(0.4)), z_5435), Arr(((V)((-2D))), ((V)(0.4)), z_5435), n_5433, ((V)(0.35)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(X3_39, ((V)(1D))), Arr(Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)((-25D))))), "forEach", ref _ic[534], Fn((V _arrowThis5448, int _argc5437, V _a5439, V _a5440, V _a5441, V _a5442, V[] _rest5438) => {
V n_5445 = default;
V x_5447 = default;
{ V _t5443 = ListOf(_a5439);
{ V _t5444 = GetIdx(_t5443, 0D);
n_5445 = _t5444; }
{ V _t5446 = GetIdx(_t5443, 1D);
x_5447 = _t5446; }
}
return Call(seg_56, V.Undef, IN_5358, Arr(x_5447, ((V)(4.2)), ((V)((-8D)))), Arr(x_5447, ((V)(4.2)), ((V)(8D))), n_5445, ((V)(0.25)));
}, 1, "", true));
Call(on_5302, V.Undef, BS_5308, Arr(SH_5360, RP_5361, IN_5358, TK_5359, GL_5362));
PQ_5367 = CallT(on_5302, V.Undef, BS_5308, Arr(Call(box_11, V.Undef, ((V)((-12D))), ((V)(1.1)), ((V)(10D)), ((V)(10D)), ((V)(2.6)), ((V)(0.32)), BR_18, Call(M__24, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V))), Z3_41).Get(0);
EN_5368 = Call(dec_44, V.Undef, ((V)("#5a4214")), NewObj(1).Put("op", ((V)(0.85))).V);
Call(seg_56, V.Undef, EN_5368, Arr(((V)((-15.6))), ((V)(2.9)), ((V)(10.18))), Arr(((V)((-8.4))), ((V)(2.9)), ((V)(10.18))), Z3_41, ((V)(0.26)));
Call(seg_56, V.Undef, EN_5368, Arr(((V)((-14.6))), ((V)(2.1)), ((V)(10.18))), Arr(((V)((-9.4))), ((V)(2.1)), ((V)(10.18))), Z3_41, ((V)(0.16)));
InvokeC(Arr(Arr(((V)((-16.4))), ((V)(1.6))), Arr(((V)((-7.6))), ((V)(1.6))), Arr(((V)((-16.4))), ((V)(3.2))), Arr(((V)((-7.6))), ((V)(3.2)))), "forEach", ref _ic[535], Fn((V _arrowThis5460, int _argc5449, V _a5451, V _a5452, V _a5453, V _a5454, V[] _rest5450) => {
V x_5457 = default;
V y_5459 = default;
{ V _t5455 = ListOf(_a5451);
{ V _t5456 = GetIdx(_t5455, 0D);
x_5457 = _t5456; }
{ V _t5458 = GetIdx(_t5455, 1D);
y_5459 = _t5458; }
}
return Call(spot_46, V.Undef, EN_5368, Arr(x_5457, y_5459, ((V)(10.18))), Z3_41, ((V)(0.2)), ((V)(0.2)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_5302, V.Undef, PQ_5367, Arr(EN_5368));
}
if (Truthy(ST_5309)) {
double yT_5461 = 0;
V G1_5462 = default;
V G2_5463 = default;
V HLs_5464 = default;
V PL3_5465 = default;
V EN_5466 = default;
yT_5461 = 3D;
G1_5462 = Call(dec_44, V.Undef, ((V)("#24160c")), NewObj(1).Put("op", ((V)(0.55))).V);
G2_5463 = Call(dec_44, V.Undef, ((V)("#5a3a22")), NewObj(1).Put("op", ((V)(0.5))).V);
HLs_5464 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.12))).V);
InvokeC(Arr(((V)(1.8)), ((V)(3D)), ((V)(4.2)), ((V)(5.4)), ((V)(6.6)), ((V)(7.6))), "forEach", ref _ic[537], Fn((V _arrowThis5475, int _argc5467, V r_5473, V i_5474, V _a5471, V _a5472, V[] _rest5468) => {
return InvokeC((NumTruthy((ToNum(i_5474) % 2D)) ? G2_5463 : G1_5462), "line", ref _ic[536], Call(wv_43, V.Undef, ((V)(32D)), FnTup((V _arrowThis5483, int _argc5476, V t_5482, V _a5479, V _a5480, V _a5481, V[] _rest5477) => {
double a_5484 = 0;
a_5484 = ((ToNum(t_5482) * 2D) * PI_17);
return new Tup(((V)((15D + ((FdLibm.Cos(a_5484) * ToNum(r_5473)) * (1D + (0.05 * FdLibm.Sin(ToNum(Add(((V)((a_5484 * 4D))), i_5474))))))))), ((V)(yT_5461)), ((V)(((FdLibm.Sin(a_5484) * ToNum(r_5473)) * (1D + (0.05 * FdLibm.Cos(ToNum(Add(((V)((a_5484 * 3D))), i_5474)))))))));
return default;
}, 1, "", true)), Y3_40, ((V)(0.16)));
}, 2, "", true));
Call(rep_28, V.Undef, ((V)(20D)), Fn((V _arrowThis5492, int _argc5485, V i_5491, V _a5488, V _a5489, V _a5490, V[] _rest5486) => {
return Call(vL_3992, V.Undef, (NumTruthy((ToNum(i_5491) % 2D)) ? G1_5462 : G2_5463), ((V)(15D)), ((V)(0D)), Fn((V _arrowThis5499, int _argc5493, V _a5495, V _a5496, V _a5497, V _a5498, V[] _rest5494) => {
return ((V)(8D));
}, 0, "", true), ((V)(((((ToNum(i_5491) / 20D) * 2D) * PI_17) + (ToNum(Call(R_5303, V.Undef)) * 0.1)))), ((V)(0.2)), ((V)(2.8)), ((V)(0.12)));
}, 1, "", true));
Call(spot_46, V.Undef, HLs_5464, Arr(((V)(12.5)), ((V)(yT_5461)), ((V)((-2.5)))), Y3_40, ((V)(2.4)), ((V)(1.2)), ((V)(0.6)), ((V)(12D)));
Call(on_5302, V.Undef, ST_5309, Arr(G1_5462, G2_5463, HLs_5464));
PL3_5465 = CallT(on_5302, V.Undef, ST_5309, Arr(Call(box_11, V.Undef, ((V)(15D)), ((V)(0.7)), ((V)(7.85)), ((V)(4.4)), ((V)(1.5)), ((V)(0.3)), BR_18, Call(M__24, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V))), Z3_41).Get(0);
EN_5466 = Call(dec_44, V.Undef, ((V)("#5a4214")), NewObj(1).Put("op", ((V)(0.85))).V);
Call(seg_56, V.Undef, EN_5466, Arr(((V)(13.4)), ((V)(1.75)), ((V)(8.18))), Arr(((V)(16.6)), ((V)(1.75)), ((V)(8.18))), Z3_41, ((V)(0.2)));
Call(seg_56, V.Undef, EN_5466, Arr(((V)(13.9)), ((V)(1.2)), ((V)(8.18))), Arr(((V)(16.1)), ((V)(1.2)), ((V)(8.18))), Z3_41, ((V)(0.14)));
Call(on_5302, V.Undef, PL3_5465, Arr(EN_5466));
}
if (Truthy(PN_5310)) {
V BL_5500 = default;
BL_5500 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.4))).V);
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis5508, int _argc5501, V k_5507, V _a5504, V _a5505, V _a5506, V[] _rest5502) => {
return Call(vL_3992, V.Undef, BL_5500, ((V)(15D)), ((V)(0D)), Fn((V _arrowThis5515, int _argc5509, V _a5511, V _a5512, V _a5513, V _a5514, V[] _rest5510) => {
return ((V)(1.4));
}, 0, "", true), ((V)((((PI_17 / 2D) + 0.5) + (ToNum(k_5507) * 0.3)))), ((V)(3.2)), ((V)(6.8)), ((V)(0.1)));
}, 1, "", true));
Call(on_5302, V.Undef, PN_5310, Arr(BL_5500));
}
InvokeC(InvokeC(o_5301, "filter", ref _ic[541], Fn((V _arrowThis5577, int _argc5570, V S1_5576, V _a5573, V _a5574, V _a5575, V[] _rest5571) => {
return ((SEqS(GetC(S1_5576, "col", ref _ic[538]), "#4b4a4c") && (!(Truthy(GetC(S1_5576, "par", ref _ic[539]))) || SEq(GetC(S1_5576, "par", ref _ic[540]), M0_5306))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[542], Fn((V _arrowThis5523, int _argc5516, V S1_5522, V _a5519, V _a5520, V _a5521, V[] _rest5517) => {
Tup L_5524 = default;
V c_5525 = default;
double rx_5526 = 0;
double ry_5527 = 0;
V TH2_5528 = default;
V RS_5529 = default;
V MG_5530 = default;
L_5524 = CallT(bb_48, V.Undef, S1_5522);
c_5525 = Arr(((V)((ToNum(Add(L_5524.Get(0), L_5524.Get(1))) / 2D))), ((V)((ToNum(Add(L_5524.Get(2), L_5524.Get(3))) / 2D))), ((V)((ToNum(Add(L_5524.Get(4), L_5524.Get(5))) / 2D))));
rx_5526 = ((ToNum(L_5524.Get(1)) - ToNum(L_5524.Get(0))) / 2D);
ry_5527 = ((ToNum(L_5524.Get(3)) - ToNum(L_5524.Get(2))) / 2D);
TH2_5528 = Call(dec_44, V.Undef, ((V)("#2a292c")), NewObj(1).Put("op", ((V)(0.65))).V);
RS_5529 = Call(dec_44, V.Undef, ((V)("#7a4a2a")), NewObj(1).Put("op", ((V)(0.5))).V);
MG_5530 = Call(dec_44, V.Undef, ((V)("#d5dde2")), NewObj(1).Put("op", ((V)(0.85))).V);
Call(rep_28, V.Undef, ((V)(Round((rx_5526 * 1.6)))), Fn((V _arrowThis5537, int _argc5531, V _a5533, V _a5534, V _a5535, V _a5536, V[] _rest5532) => {
V p_5538 = default;
V n_5539 = default;
{ V _t5540 = Call(elS_3996, V.Undef, c_5525, ((V)(rx_5526)), ((V)(ry_5527)), ((V)(rx_5526)), Arr(((V)(((ToNum(Call(R_5303, V.Undef)) - 0.5) * 2D))), Add(((V)(0.2)), Call(R_5303, V.Undef)), ((V)(((ToNum(Call(R_5303, V.Undef)) - 0.3) * 2D)))));
{ V _t5541 = ListOf(_t5540);
{ V _t5542 = GetIdx(_t5541, 0D);
p_5538 = _t5542; }
{ V _t5543 = GetIdx(_t5541, 1D);
n_5539 = _t5543; }
} }
Call(spot_46, V.Undef, TH2_5528, p_5538, n_5539, ((V)((rx_5526 * (0.14 + (ToNum(Call(R_5303, V.Undef)) * 0.12))))), ((V)((rx_5526 * (0.1 + (ToNum(Call(R_5303, V.Undef)) * 0.08))))), ((V)((ToNum(Call(R_5303, V.Undef)) * 3D))), ((V)(9D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis5550, int _argc5544, V _a5546, V _a5547, V _a5548, V _a5549, V[] _rest5545) => {
V p_5551 = default;
V n_5552 = default;
{ V _t5553 = Call(elS_3996, V.Undef, c_5525, ((V)(rx_5526)), ((V)(ry_5527)), ((V)(rx_5526)), Arr(((V)(((ToNum(Call(R_5303, V.Undef)) - 0.5) * 2D))), ((V)((ToNum(Call(R_5303, V.Undef)) * 0.8))), Add(((V)(0.4)), Call(R_5303, V.Undef))));
{ V _t5554 = ListOf(_t5553);
{ V _t5555 = GetIdx(_t5554, 0D);
p_5551 = _t5555; }
{ V _t5556 = GetIdx(_t5554, 1D);
n_5552 = _t5556; }
} }
Call(spot_46, V.Undef, RS_5529, p_5551, n_5552, ((V)((0.3 + (ToNum(Call(R_5303, V.Undef)) * 0.4)))), ((V)((0.2 + (ToNum(Call(R_5303, V.Undef)) * 0.3)))), ((V)((ToNum(Call(R_5303, V.Undef)) * 3D))), ((V)(7D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis5563, int _argc5557, V _a5559, V _a5560, V _a5561, V _a5562, V[] _rest5558) => {
V p_5564 = default;
V n_5565 = default;
{ V _t5566 = Call(elS_3996, V.Undef, c_5525, ((V)(rx_5526)), ((V)(ry_5527)), ((V)(rx_5526)), Arr(((V)(((-0.4) + (ToNum(Call(R_5303, V.Undef)) - 0.5)))), ((V)((0.8 + (ToNum(Call(R_5303, V.Undef)) * 0.4)))), ((V)((0.2 + (ToNum(Call(R_5303, V.Undef)) - 0.5))))));
{ V _t5567 = ListOf(_t5566);
{ V _t5568 = GetIdx(_t5567, 0D);
p_5564 = _t5568; }
{ V _t5569 = GetIdx(_t5567, 1D);
n_5565 = _t5569; }
} }
Call(spot_46, V.Undef, MG_5530, p_5564, n_5565, ((V)(0.12)), ((V)(0.08)), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_5302, V.Undef, S1_5522, Arr(TH2_5528, RS_5529, MG_5530));
return default;
}, 1, "", true));
return o_5301;
return default;
}, 1, "build", true)).Put("layers", Arr(Object_assign(NewObj(0).V, L0_5283, NewObj(1).Put("build", Fn((V _arrowThis5585, int _argc5578, V P_5584, V _a5581, V _a5582, V _a5583, V[] _rest5579) => {
V o_5586 = default;
V on_5587 = default;
V SP_5588 = default;
V c_5589 = default;
double r_5590 = 0;
V R_5591 = default;
o_5586 = InvokeC(L0_5283, "build", ref _ic[543], P_5584);
on_5587 = Call(glue_31, V.Undef, o_5586);
SP_5588 = GetIdx(o_5586, 0D);
c_5589 = Arr(((V)((-12D))), ((V)(14D)), ((V)(0D)));
r_5590 = 5.4;
R_5591 = Call(R0_30, V.Undef, ((V)("chrono25s")));
if (Truthy(SP_5588)) {
V ML_5592 = default;
V EQ_5593 = default;
V TK_5594 = default;
V STr_5595 = default;
V HL_5596 = default;
V gp_5597 = default;
ML_5592 = Call(dec_44, V.Undef, ((V)("#9aa3aa")), NewObj(1).Put("op", ((V)(0.8))).V);
EQ_5593 = Call(dec_44, V.Undef, GOLD_3984);
TK_5594 = Call(dec_44, V.Undef, ((V)("#6a4a12")));
STr_5595 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.85))).V);
HL_5596 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.5))).V);
gp_5597 = FnTup((V _arrowThis5605, int _argc5598, V d_5604, V _a5601, V _a5602, V _a5603, V[] _rest5599) => {
d_5604 = Call(nz_38, V.Undef, d_5604);
return new Tup(Call(add_34, V.Undef, c_5589, Call(mul_36, V.Undef, d_5604, ((V)((r_5590 + 0.02))))), d_5604);
return default;
}, 1, "", true);
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis5613, int _argc5606, V m_5612, V _a5609, V _a5610, V _a5611, V[] _rest5607) => {
double ph_5614 = 0;
V Q_5615 = default;
ph_5614 = ((ToNum(m_5612) * PI_17) / 6D);
Q_5615 = Call(wv_43, V.Undef, ((V)(24D)), FnTup((V _arrowThis5623, int _argc5616, V t_5622, V _a5619, V _a5620, V _a5621, V[] _rest5617) => {
return CallT(gp_5597, V.Undef, Arr(((V)((FdLibm.Sin((ToNum(t_5622) * PI_17)) * FdLibm.Cos(ph_5614)))), ((V)(FdLibm.Cos((ToNum(t_5622) * PI_17)))), ((V)((FdLibm.Sin((ToNum(t_5622) * PI_17)) * FdLibm.Sin(ph_5614))))));
}, 1, "", true));
InvokeC(ML_5592, "line", ref _ic[546], InvokeC(Q_5615, "map", ref _ic[544], Fn((V _arrowThis5631, int _argc5624, V q_5630, V _a5627, V _a5628, V _a5629, V[] _rest5625) => {
return GetIdx(q_5630, 0D);
}, 1, "", true)), InvokeC(Q_5615, "map", ref _ic[545], Fn((V _arrowThis5639, int _argc5632, V q_5638, V _a5635, V _a5636, V _a5637, V[] _rest5633) => {
return GetIdx(q_5638, 1D);
}, 1, "", true)), ((V)(0.1)));
return default;
}, 1, "", true));
{
V Q_5640 = default;
Q_5640 = Call(wv_43, V.Undef, ((V)(40D)), FnTup((V _arrowThis5648, int _argc5641, V t_5647, V _a5644, V _a5645, V _a5646, V[] _rest5642) => {
return CallT(gp_5597, V.Undef, Arr(((V)(FdLibm.Cos(((ToNum(t_5647) * 2D) * PI_17)))), ((V)(0D)), ((V)(FdLibm.Sin(((ToNum(t_5647) * 2D) * PI_17))))));
}, 1, "", true));
InvokeC(EQ_5593, "line", ref _ic[549], InvokeC(Q_5640, "map", ref _ic[547], Fn((V _arrowThis5656, int _argc5649, V q_5655, V _a5652, V _a5653, V _a5654, V[] _rest5650) => {
return GetIdx(q_5655, 0D);
}, 1, "", true)), InvokeC(Q_5640, "map", ref _ic[548], Fn((V _arrowThis5664, int _argc5657, V q_5663, V _a5660, V _a5661, V _a5662, V[] _rest5658) => {
return GetIdx(q_5663, 1D);
}, 1, "", true)), ((V)(0.45)));
}
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis5672, int _argc5665, V i_5671, V _a5668, V _a5669, V _a5670, V[] _rest5666) => {
double a_5673 = 0;
V p1_5674 = default;
V n1_5675 = default;
V p2_5676 = default;
a_5673 = (((ToNum(i_5671) / 12D) * 2D) * PI_17);
{ Tup _t5677 = CallT(gp_5597, V.Undef, Arr(((V)(FdLibm.Cos(a_5673))), ((V)(0.14)), ((V)(FdLibm.Sin(a_5673))))).Listed();
p1_5674 = _t5677.Get(0);
n1_5675 = _t5677.Get(1);
}
{ Tup _t5678 = CallT(gp_5597, V.Undef, Arr(((V)(FdLibm.Cos(a_5673))), ((V)((-0.14))), ((V)(FdLibm.Sin(a_5673))))).Listed();
p2_5676 = _t5678.Get(0);
}
InvokeC(TK_5594, "line", ref _ic[550], Arr(p1_5674, p2_5676), Arr(n1_5675, n1_5675), ((V)(0.16)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis5685, int _argc5679, V _a5681, V _a5682, V _a5683, V _a5684, V[] _rest5680) => {
V p_5686 = default;
V n_5687 = default;
{ Tup _t5688 = CallT(gp_5597, V.Undef, Arr(((V)(((ToNum(Call(R_5591, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_5591, V.Undef)) - 0.3) * 2D))), ((V)(((ToNum(Call(R_5591, V.Undef)) - 0.5) * 2D))))).Listed();
p_5686 = _t5688.Get(0);
n_5687 = _t5688.Get(1);
}
Call(spot_46, V.Undef, STr_5595, p_5686, n_5687, ((V)(0.12)), ((V)(0.12)), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
{
V p_5689 = default;
V n_5690 = default;
{ Tup _t5691 = CallT(gp_5597, V.Undef, Arr(((V)((-0.45))), ((V)(0.75)), ((V)(0.5)))).Listed();
p_5689 = _t5691.Get(0);
n_5690 = _t5691.Get(1);
}
Call(spot_46, V.Undef, HL_5596, p_5689, n_5690, ((V)(1.3)), ((V)(0.8)), ((V)(0.6)), ((V)(12D)));
}
Call(on_5587, V.Undef, SP_5588, Arr(ML_5592, EQ_5593, TK_5594, STr_5595, HL_5596));
}
return o_5586;
return default;
}, 1, "build", true)).V))).V);
return default;
}, 1, "", true));
Set(N_16, "pothos25", Fn((V _arrowThis5699, int _argc5692, V S_5698, V _a5695, V _a5696, V _a5697, V[] _rest5693) => {
V B_5700 = default;
V rC_5701 = default;
double fr_5702 = 0;
B_5700 = InvokeC(N_16, "flora", ref _ic[551], NewObj(1).Put("pl", ((V)("pothos"))).V);
rC_5701 = Fn((V _arrowThis5710, int _argc5703, V y_5709, V _a5706, V _a5707, V _a5708, V[] _rest5704) => {
return ((V)((10D * (0.8 + ((0.2 * (ToNum(y_5709) - 1D)) / 14D)))));
}, 1, "", true);
fr_5702 = (PI_17 / 2D);
return Object_assign(NewObj(0).V, B_5700, NewObj(1).Put("build", Fn((V _arrowThis5717, int _argc5711, V _a5713, V _a5714, V _a5715, V _a5716, V[] _rest5712) => {
V o_5718 = default;
V on_5719 = default;
V R_5720 = default;
V SA0_5721 = default;
V C_5722 = default;
V SO_5723 = default;
o_5718 = Arr();
on_5719 = Call(glue_31, V.Undef, o_5718);
R_5720 = Call(R0_30, V.Undef, ((V)("pothos25")));
SA0_5721 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(11.6)), ((V)(1D)), ((V)("#f6f1e8")), Call(PL_27, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(1D)), ((V)(0D)), ((V)(1D))))).V));
InvokeC(o_5718, "push", ref _ic[552], SA0_5721);
{
V PK_5724 = default;
V PK2_5725 = default;
V PD_5726 = default;
V PDh_5727 = default;
V YL_5728 = default;
V YLv_5729 = default;
V BRw_5730 = default;
V DT_5731 = default;
PK_5724 = Call(dec_44, V.Undef, ((V)("#e86f8a")));
PK2_5725 = Call(dec_44, V.Undef, ((V)("#f6c2cc")));
PD_5726 = Call(dec_44, V.Undef, ((V)("#8fb0c4")), NewObj(1).Put("op", ((V)(0.32))).V);
PDh_5727 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.35))).V);
YL_5728 = Call(dec_44, V.Undef, ((V)("#d8c45a")));
YLv_5729 = Call(dec_44, V.Undef, ((V)("#a8943a")), NewObj(1).Put("op", ((V)(0.8))).V);
BRw_5730 = Call(dec_44, V.Undef, ((V)("#9a6a3a")));
DT_5731 = Call(dec_44, V.Undef, ((V)("#8a7a60")), NewObj(1).Put("op", ((V)(0.25))).V);
Call(ringY_51, V.Undef, PK_5724, ((V)(0D)), ((V)(0D)), ((V)(10.6)), ((V)(1D)), ((V)(1.1)), ((V)(48D)));
Call(ringY_51, V.Undef, PK2_5725, ((V)(0D)), ((V)(0D)), ((V)(9.4)), ((V)(1D)), ((V)(0.35)), ((V)(48D)));
Call(speck_55, V.Undef, DT_5731, ((V)(16D)), FnTup((V _arrowThis5740, int _argc5732, V u_5738, V v_5739, V _a5736, V _a5737, V[] _rest5733) => {
double a_5741 = 0;
double r_5742 = 0;
a_5741 = ((ToNum(u_5738) * 2D) * PI_17);
r_5742 = (8.4 + (ToNum(v_5739) * 2.8));
return new Tup(((V)((FdLibm.Cos(a_5741) * r_5742))), ((V)(1D)), ((V)((FdLibm.Sin(a_5741) * r_5742))));
return default;
}, 2, "", true), Y3_40, ((V)(0.15)), ((V)(0.4)), R_5720);
InvokeC(PD_5726, "poly", ref _ic[553], Call(elP_45, V.Undef, Arr(((V)(6.2)), ((V)(1D)), ((V)(6.4))), X3_39, Z3_41, ((V)(3.2)), ((V)(2D)), ((V)(18D))), Y3_40);
Call(spot_46, V.Undef, PDh_5727, Arr(((V)(5.6)), ((V)(1D)), ((V)(6D))), Y3_40, ((V)(0.9)), ((V)(0.3)), ((V)(0.4)), ((V)(10D)));
Call(heart_3995, V.Undef, YL_5728, ((V)((-7.4))), ((V)(1D)), ((V)(5.8)), ((V)(1.5)), ((V)(0.6)));
Call(seg_56, V.Undef, YLv_5729, Arr(((V)(((-7.4) + (FdLibm.Sin(0.6) * 1.3)))), ((V)(1D)), ((V)((5.8 - (FdLibm.Cos(0.6) * 1.3))))), Arr(((V)(((-7.4) - (FdLibm.Sin(0.6) * 1.1)))), ((V)(1D)), ((V)((5.8 + (FdLibm.Cos(0.6) * 1.1))))), Y3_40, ((V)(0.1)));
Call(heart_3995, V.Undef, BRw_5730, ((V)(8.2)), ((V)(1D)), ((V)((-6D))), ((V)(1.2)), ((V)(2.4)));
Call(on_5719, V.Undef, SA0_5721, Arr(PK_5724, PK2_5725, DT_5731, PD_5726, PDh_5727, YL_5728, YLv_5729, BRw_5730));
}
C_5722 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(10D)), ((V)(14D)), ((V)("#f4f2ec")), Call(PL_27, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))))).V));
InvokeC(o_5718, "push", ref _ic[554], C_5722);
{
V LB_5743 = default;
V WH_5744 = default;
V RDs_5745 = default;
V GRs_5746 = default;
V SD_5747 = default;
V TB_5748 = default;
V RB_5749 = default;
V DR_5750 = default;
V TP_5751 = default;
V CK_5752 = default;
V FO_5753 = default;
V FOh_5754 = default;
V HO_5755 = default;
V NUT_5756 = default;
V BC_5757 = default;
V WD_5758 = default;
V PRc_5759 = default;
V RS_5760 = default;
double bk_5761 = 0;
LB_5743 = Call(dec_44, V.Undef, ((V)("#f3a6b6")));
WH_5744 = Call(dec_44, V.Undef, ((V)("#ffffff")));
RDs_5745 = Call(dec_44, V.Undef, ((V)("#e0303e")));
GRs_5746 = Call(dec_44, V.Undef, ((V)("#4f9a3a")));
SD_5747 = Call(dec_44, V.Undef, ((V)("#ffe58a")));
TB_5748 = Call(dec_44, V.Undef, ((V)("#c83a5a")));
RB_5749 = Call(dec_44, V.Undef, ((V)("#e2ded4")), NewObj(1).Put("op", ((V)(0.9))).V);
DR_5750 = Call(dec_44, V.Undef, ((V)("#8a7a5a")), NewObj(1).Put("op", ((V)(0.2))).V);
TP_5751 = Call(dec_44, V.Undef, ((V)("#f2e8b0")), NewObj(1).Put("op", ((V)(0.45))).V);
CK_5752 = Call(dec_44, V.Undef, ((V)("#9a958c")), NewObj(1).Put("op", ((V)(0.9))).V);
FO_5753 = Call(dec_44, V.Undef, ((V)("#c9ced3")));
FOh_5754 = Call(dec_44, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.75))).V);
HO_5755 = Call(dec_44, V.Undef, ((V)("#3a3028")), NewObj(1).Put("op", ((V)(0.85))).V);
NUT_5756 = Call(dec_44, V.Undef, ((V)("#ffffff")));
BC_5757 = Call(dec_44, V.Undef, ((V)("#2a2a2e")));
WD_5758 = Call(dec_44, V.Undef, ((V)("#bcd8e4")), NewObj(1).Put("op", ((V)(0.35))).V);
PRc_5759 = Call(dec_44, V.Undef, ((V)("#ff8a2a")));
RS_5760 = Call(dec_44, V.Undef, ((V)("#e8e2d6")), NewObj(1).Put("op", ((V)(0.9))).V);
Call(rep_28, V.Undef, ((V)(28D)), Fn((V _arrowThis5769, int _argc5762, V i_5768, V _a5765, V _a5766, V _a5767, V[] _rest5763) => {
return Call(vL_3992, V.Undef, RB_5749, ((V)(0D)), ((V)(0D)), rC_5701, ((V)((((ToNum(i_5768) / 28D) * 2D) * PI_17))), ((V)(1.3)), ((V)(3.6)), ((V)(0.14)));
}, 1, "", true));
Call(band3_3993, V.Undef, DR_5750, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(1.05)), ((V)(1.8)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(24D)));
Call(band3_3993, V.Undef, LB_5743, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(4D)), ((V)(12.2)), ((V)(0.55)), ((V)(((2D * PI_17) - 0.25))), ((V)(30D)));
InvokeC(Arr(Arr(((V)((-0.05))), ((V)(6D))), Arr(((V)(0.25)), ((V)(9.4)))), "forEach", ref _ic[555], Fn((V _arrowThis5781, int _argc5770, V _a5772, V _a5773, V _a5774, V _a5775, V[] _rest5771) => {
V a_5778 = default;
V y_5780 = default;
{ V _t5776 = ListOf(_a5772);
{ V _t5777 = GetIdx(_t5776, 0D);
a_5778 = _t5777; }
{ V _t5779 = GetIdx(_t5776, 1D);
y_5780 = _t5779; }
}
return Call(spotC_3994, V.Undef, RS_5760, ((V)(0D)), ((V)(0D)), rC_5701, a_5778, y_5780, ((V)(1.2)), ((V)(0.6)));
}, 1, "", true));
InvokeC(WH_5744, "line", ref _ic[556], Call(wv_43, V.Undef, ((V)(10D)), Fn((V _arrowThis5789, int _argc5782, V t_5788, V _a5785, V _a5786, V _a5787, V[] _rest5783) => {
double y_5790 = 0;
y_5790 = (4D + (8.2 * ToNum(t_5788)));
return Call(cP_3989, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5791(y_5790))), ((V)((0.55 + (0.05 * FdLibm.Sin((ToNum(t_5788) * 40D)))))), ((V)(y_5790)));
return default;
}, 1, "", true)), Call(cN_42, V.Undef, ((V)(0.58))), ((V)(0.24)));
InvokeC(WH_5744, "line", ref _ic[557], Call(wv_43, V.Undef, ((V)(36D)), Fn((V _arrowThis5799, int _argc5792, V t_5798, V _a5795, V _a5796, V _a5797, V[] _rest5793) => {
double a_5800 = 0;
a_5800 = (0.62 + (ToNum(t_5798) * ((2D * PI_17) - 0.95)));
return Call(cP_3989, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5791(10.8))), ((V)(a_5800)), ((V)((10.8 + (0.35 * FdLibm.Sin((a_5800 * 6D)))))));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, ((V)(36D)), FnTup((V _arrowThis5808, int _argc5801, V t_5807, V _a5804, V _a5805, V _a5806, V[] _rest5802) => {
return CallT(cN_42, V.Undef, ((V)((0.62 + (ToNum(t_5807) * ((2D * PI_17) - 0.95))))));
}, 1, "", true)), ((V)(0.7)));
InvokeC(Arr(((V)((fr_5702 - 0.6))), ((V)((fr_5702 + 0.34))), ((V)((fr_5702 + 1.25))), ((V)((fr_5702 + 2.3))), ((V)((fr_5702 + 3.4)))), "forEach", ref _ic[559], Fn((V _arrowThis5816, int _argc5809, V a_5815, V _a5812, V _a5813, V _a5814, V[] _rest5810) => {
Call(spotC_3994, V.Undef, RDs_5745, ((V)(0D)), ((V)(0D)), rC_5701, a_5815, ((V)(6.2)), ((V)(1.1)), ((V)(1.35)));
Call(spotC_3994, V.Undef, GRs_5746, ((V)(0D)), ((V)(0D)), rC_5701, a_5815, ((V)(7.55)), ((V)(0.8)), ((V)(0.35)));
InvokeC(Arr(Arr(((V)((-0.04))), ((V)(6.6))), Arr(((V)(0.04)), ((V)(6.1))), Arr(((V)(0D)), ((V)(5.5)))), "forEach", ref _ic[558], Fn((V _arrowThis5828, int _argc5817, V _a5819, V _a5820, V _a5821, V _a5822, V[] _rest5818) => {
V da_5825 = default;
V y_5827 = default;
{ V _t5823 = ListOf(_a5819);
{ V _t5824 = GetIdx(_t5823, 0D);
da_5825 = _t5824; }
{ V _t5826 = GetIdx(_t5823, 1D);
y_5827 = _t5826; }
}
return Call(spotC_3994, V.Undef, SD_5747, ((V)(0D)), ((V)(0D)), rC_5701, Add(a_5815, da_5825), y_5827, ((V)(0.12)), ((V)(0.16)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(spotC_3994, V.Undef, WH_5744, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(fr_5702)), ((V)(8.8)), ((V)(2.4)), ((V)(1D)));
Call(ringL_3991, V.Undef, TB_5748, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(8.9)), ((V)(0.36)), ((V)((fr_5702 - 0.17))), ((V)((fr_5702 + 0.17))), ((V)(6D)));
Call(ringL_3991, V.Undef, TB_5748, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(8.35)), ((V)(0.16)), ((V)((fr_5702 - 0.12))), ((V)((fr_5702 + 0.12))), ((V)(4D)));
bk_5761 = ((3D * PI_17) / 2D);
Call(band3_3993, V.Undef, NUT_5756, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(5D)), ((V)(10D)), ((V)((bk_5761 - 0.4))), ((V)((bk_5761 + 0.4))), ((V)(4D)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis5836, int _argc5829, V i_5835, V _a5832, V _a5833, V _a5834, V[] _rest5830) => {
return Call(ringL_3991, V.Undef, BC_5757, ((V)(0D)), ((V)(0D)), rC_5701, ((V)((5.6 + (ToNum(i_5835) * 0.75)))), ((V)((Truthy(i_5835) ? 0.1 : 0.22))), ((V)((bk_5761 - 0.32))), ((V)(((bk_5761 + 0.32) - ((ToNum(i_5835) % 2D) * 0.12)))), ((V)(4D)));
}, 1, "", true));
Call(band3_3993, V.Undef, NUT_5756, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(5D)), ((V)(7.8)), ((V)((bk_5761 + 0.6))), ((V)((bk_5761 + 0.95))), ((V)(3D)));
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis5844, int _argc5837, V i_5843, V _a5840, V _a5841, V _a5842, V[] _rest5838) => {
return Call(vL_3992, V.Undef, BC_5757, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(((bk_5761 + 0.63) + (ToNum(i_5843) * 0.027)))), ((V)(5.4)), ((V)(7.4)), ((V)((NumTruthy((ToNum(i_5843) % 3D)) ? 0.06 : 0.12))));
}, 1, "", true));
Call(spotC_3994, V.Undef, PRc_5759, ((V)(0D)), ((V)(0D)), rC_5701, ((V)((fr_5702 + 0.95))), ((V)(2.6)), ((V)(1.3)), ((V)(0.8)));
Call(ringL_3991, V.Undef, WH_5744, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(2.6)), ((V)(0.18)), ((V)((fr_5702 + 0.88))), ((V)((fr_5702 + 1.02))), ((V)(3D)));
InvokeC(CK_5752, "line", ref _ic[560], Call(wv_43, V.Undef, ((V)(6D)), Fn((V _arrowThis5852, int _argc5845, V t_5851, V _a5848, V _a5849, V _a5850, V[] _rest5846) => {
return Call(cP_3989, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5791((8.6 + (5D * ToNum(t_5851)))))), ((V)(((fr_5702 + 1.55) + (0.05 * FdLibm.Sin((ToNum(t_5851) * 12D)))))), ((V)((8.6 + (5D * ToNum(t_5851))))));
}, 1, "", true)), Call(cN_42, V.Undef, ((V)((fr_5702 + 1.55)))), ((V)(0.14)));
Call(band3_3993, V.Undef, TP_5751, ((V)(0D)), ((V)(0D)), rC_5701, ((V)(9.4)), ((V)(12.8)), ((V)((fr_5702 + 1.4))), ((V)((fr_5702 + 1.72))), ((V)(3D)));
InvokeC(FO_5753, "poly", ref _ic[562], InvokeC(Arr(Arr(((V)((fr_5702 - 1.25))), ((V)(15D))), Arr(((V)((fr_5702 - 0.7))), ((V)(15D))), Arr(((V)((fr_5702 - 0.82))), ((V)(13.6))), Arr(((V)((fr_5702 - 0.98))), ((V)(12.4))), Arr(((V)((fr_5702 - 1.12))), ((V)(13.4)))), "map", ref _ic[561], Fn((V _arrowThis5864, int _argc5853, V _a5855, V _a5856, V _a5857, V _a5858, V[] _rest5854) => {
V a_5861 = default;
V y_5863 = default;
{ V _t5859 = ListOf(_a5855);
{ V _t5860 = GetIdx(_t5859, 0D);
a_5861 = _t5860; }
{ V _t5862 = GetIdx(_t5859, 1D);
y_5863 = _t5862; }
}
return Call(cP_3989, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5791(ToNum(y_5863)))), a_5861, y_5863);
}, 1, "", true)), Call(cN_42, V.Undef, ((V)((fr_5702 - 1D)))));
InvokeC(FOh_5754, "line", ref _ic[563], Arr(Call(cP_3989, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5791(14.6))), ((V)((fr_5702 - 1.1))), ((V)(14.6))), Call(cP_3989, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5791(13.4))), ((V)((fr_5702 - 0.95))), ((V)(13.4)))), Call(cN_42, V.Undef, ((V)((fr_5702 - 1D)))), ((V)(0.12)));
InvokeC(Arr(((V)((fr_5702 + 0.5))), ((V)((fr_5702 - 0.2))), ((V)((fr_5702 + 1.1)))), "forEach", ref _ic[564], Fn((V _arrowThis5872, int _argc5865, V a_5871, V _a5868, V _a5869, V _a5870, V[] _rest5866) => {
return Call(spotC_3994, V.Undef, HO_5755, ((V)(0D)), ((V)(0D)), rC_5701, a_5871, ((V)(1.7)), ((V)(0.3)), ((V)(0.3)));
}, 1, "", true));
Call(vL_3992, V.Undef, WD_5758, ((V)(0D)), ((V)(0D)), rC_5701, ((V)((fr_5702 + 0.7))), ((V)(1.4)), ((V)(6D)), ((V)(0.3)));
Call(on_5719, V.Undef, C_5722, Arr(RB_5749, DR_5750, LB_5743, RS_5760, WH_5744, RDs_5745, GRs_5746, SD_5747, TB_5748, NUT_5756, BC_5757, PRc_5759, TP_5751, CK_5752, FO_5753, FOh_5754, HO_5755, WD_5758));
}
Call(on_5719, V.Undef, C_5722, Arr(Call(band_29, V.Undef, ((V)(0D)), ((V)(14.4)), ((V)(0D)), ((V)(10.1)), ((V)(0.6)), ((V)("#ffffff")), Call(PL_27, V.Undef, NewObj(1).Put("n", ((V)(28D))).V))));
SO_5723 = CallT(on_5719, V.Undef, C_5722, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(14.92)), ((V)(0D)), ((V)(9.5)), ((V)(0.16)), ((V)("#4a3020")), NewObj(1).Put("n", ((V)(26D))).V))).Get(0);
{
V PE_5873 = default;
V DK_5874 = default;
V Y2_5875 = default;
double yS_5876 = 0;
V disk_5877 = default;
PE_5873 = Call(dec_44, V.Undef, ((V)("#f2f0ea")));
DK_5874 = Call(dec_44, V.Undef, ((V)("#2e1c10")), NewObj(1).Put("op", ((V)(0.7))).V);
Y2_5875 = Call(dec_44, V.Undef, ((V)("#c9b04a")));
yS_5876 = 15.08;
disk_5877 = FnTup((V _arrowThis5886, int _argc5878, V u_5884, V v_5885, V _a5882, V _a5883, V[] _rest5879) => {
double a_5887 = 0;
double r_5888 = 0;
a_5887 = ((ToNum(u_5884) * 2D) * PI_17);
r_5888 = (System.Math.Sqrt(ToNum(v_5885)) * 9D);
return new Tup(((V)((FdLibm.Cos(a_5887) * r_5888))), ((V)(yS_5876)), ((V)((FdLibm.Sin(a_5887) * r_5888))));
return default;
}, 2, "", true);
Call(speck_55, V.Undef, DK_5874, ((V)(40D)), disk_5877, Y3_40, ((V)(0.3)), ((V)(0.8)), R_5720);
Call(speck_55, V.Undef, PE_5873, ((V)(26D)), disk_5877, Y3_40, ((V)(0.15)), ((V)(0.32)), R_5720);
Call(heart_3995, V.Undef, Y2_5875, ((V)((-3.4))), ((V)(yS_5876)), ((V)(4.2)), ((V)(1.6)), ((V)(2.2)));
Call(on_5719, V.Undef, SO_5723, Arr(DK_5874, PE_5873, Y2_5875, Call(rod_22, V.Undef, Arr(((V)(3.2)), ((V)(yS_5876)), ((V)((-2.4)))), Arr(((V)(6.4)), ((V)((yS_5876 + 6.4))), ((V)((-5D)))), ((V)(0.42)), ((V)("#f6a0b4")), Call(PL_27, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(ball_13, V.Undef, ((V)(6.5)), ((V)((yS_5876 + 6.6))), ((V)((-5.1))), ((V)(0.6)), ((V)("#f6a0b4")), Call(PL_27, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.6))).V))));
}
return o_5718;
return default;
}, 0, "build", true)).V);
return default;
}, 1, "", true));
Set(N_16, "terra25", Fn((V _arrowThis5896, int _argc5889, V S_5895, V _a5892, V _a5893, V _a5894, V[] _rest5890) => {
V B_5897 = default;
V L0_5898 = default;
double GY_5899 = 0;
double GR_5900 = 0;
double GS_5901 = 0;
V gH_5902 = default;
double OC_5903 = 0;
double OR_5904 = 0;
double LX_5905 = 0;
double LZ_5906 = 0;
B_5897 = InvokeC(N_16, "flora", ref _ic[565], NewObj(1).Put("pl", ((V)("terrarium"))).V);
L0_5898 = GetIdx(GetC(B_5897, "layers", ref _ic[566]), 0D);
GY_5899 = 40.5;
GR_5900 = 15.6;
GS_5901 = 0.16;
gH_5902 = Fn((V _arrowThis5915, int _argc5907, V x_5913, V z_5914, V _a5911, V _a5912, V[] _rest5908) => {
return ((V)(((GY_5899 + ((GR_5900 * GS_5901) * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_5913) * ToNum(x_5913)) + (ToNum(z_5914) * ToNum(z_5914))) / (GR_5900 * GR_5900))))))) + 0.05)));
}, 2, "", true);
OC_5903 = 37D;
OR_5904 = 32D;
LX_5905 = (-9D);
LZ_5906 = 6.5;
return Object_assign(NewObj(0).V, B_5897, NewObj(5).Put("w", ((V)(64D))).Put("d", ((V)(56D))).Put("build", Fn((V _arrowThis5922, int _argc5916, V _a5918, V _a5919, V _a5920, V _a5921, V[] _rest5917) => {
V o_5923 = default;
V on_5924 = default;
V B1_5925 = default;
V B2_5926 = default;
V EM_5927 = default;
o_5923 = Arr();
on_5924 = Call(glue_31, V.Undef, o_5923);
B1_5925 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(15D)), ((V)(2D)), ((V)("#23252b")), Call(M__24, V.Undef, NewObj(3).Put("n", ((V)(30D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(0.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))))).V));
B2_5926 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(12.6)), ((V)(1.6)), ((V)("#3a3d44")), Call(M__24, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.6)), ((V)(0D)), ((V)(0.94))))).V));
InvokeC(o_5923, "push", ref _ic[567], B1_5925, B2_5926);
{
V WA_5928 = default;
V WAh_5929 = default;
V RU_5930 = default;
V BRu_5931 = default;
WA_5928 = Call(dec_44, V.Undef, ((V)("#4fb8e8")), NewObj(1).Put("op", ((V)(0.55))).V);
WAh_5929 = Call(dec_44, V.Undef, ((V)("#d8f4ff")), NewObj(1).Put("op", ((V)(0.5))).V);
RU_5930 = Call(dec_44, V.Undef, ((V)("#6ac8ff")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.8))).V);
BRu_5931 = Call(dec_44, V.Undef, ((V)("#8a9098")), NewObj(1).Put("op", ((V)(0.5))).V);
Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis5939, int _argc5932, V i_5938, V _a5935, V _a5936, V _a5937, V[] _rest5933) => {
return Call(vL_3992, V.Undef, BRu_5931, ((V)(0D)), ((V)(0D)), Fn((V _arrowThis5946, int _argc5940, V _a5942, V _a5943, V _a5944, V _a5945, V[] _rest5941) => {
return ((V)(15D));
}, 0, "", true), ((V)((((ToNum(i_5938) / 30D) * 2D) * PI_17))), ((V)(0.3)), ((V)(1.8)), ((V)(0.08)));
}, 1, "", true));
InvokeC(WA_5928, "line", ref _ic[568], Call(wv_43, V.Undef, ((V)(48D)), FnTup((V _arrowThis5954, int _argc5947, V t_5953, V _a5950, V _a5951, V _a5952, V[] _rest5948) => {
return new Tup(((V)((FdLibm.Cos(((ToNum(t_5953) * 2D) * PI_17)) * 13.8))), ((V)(2D)), ((V)((FdLibm.Sin(((ToNum(t_5953) * 2D) * PI_17)) * 13.8))));
}, 1, "", true)), Y3_40, ((V)(1.7)));
Call(ringY_51, V.Undef, WAh_5929, ((V)(0D)), ((V)(0D)), ((V)(13.3)), ((V)(2D)), ((V)(0.15)), ((V)(48D)));
Call(ringY_51, V.Undef, WAh_5929, ((V)(0.4)), ((V)(0.2)), ((V)(14.3)), ((V)(2D)), ((V)(0.1)), ((V)(40D)));
Call(rep_28, V.Undef, ((V)(16D)), Fn((V _arrowThis5962, int _argc5955, V i_5961, V _a5958, V _a5959, V _a5960, V[] _rest5956) => {
double a_5963 = 0;
a_5963 = (((ToNum(i_5961) / 16D) * 2D) * PI_17);
Call(ringL_3991, V.Undef, RU_5930, ((V)(0D)), ((V)(0D)), Fn((V _arrowThis5970, int _argc5964, V _a5966, V _a5967, V _a5968, V _a5969, V[] _rest5965) => {
return ((V)(15D));
}, 0, "", true), ((V)(1.05)), ((V)(0.22)), ((V)((a_5963 - 0.08))), ((V)((a_5963 + 0.08))), ((V)(3D)));
Call(vL_3992, V.Undef, RU_5930, ((V)(0D)), ((V)(0D)), Fn((V _arrowThis5977, int _argc5971, V _a5973, V _a5974, V _a5975, V _a5976, V[] _rest5972) => {
return ((V)(15D));
}, 0, "", true), ((V)((a_5963 + (NumTruthy((ToNum(i_5961) % 2D)) ? 0.05 : (-0.05))))), ((V)(0.7)), ((V)(1.4)), ((V)(0.14)));
return default;
}, 1, "", true));
Call(on_5924, V.Undef, B1_5925, Arr(BRu_5931, WA_5928, WAh_5929, RU_5930));
}
{
V BT_5978 = default;
BT_5978 = Call(dec_44, V.Undef, ((V)("#9aa3aa")), NewObj(1).Put("op", ((V)(0.9))).V);
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis5986, int _argc5979, V i_5985, V _a5982, V _a5983, V _a5984, V[] _rest5980) => {
double a_5987 = 0;
a_5987 = ((((ToNum(i_5985) / 8D) * 2D) * PI_17) + 0.2);
Call(spot_46, V.Undef, BT_5978, Arr(((V)((FdLibm.Cos(a_5987) * 11D))), ((V)(3.6)), ((V)((FdLibm.Sin(a_5987) * 11D)))), Y3_40, ((V)(0.35)), ((V)(0.35)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
Call(on_5924, V.Undef, B2_5926, Arr(BT_5978));
}
EM_5927 = CallT(on_5924, V.Undef, B2_5926, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(3.6)), ((V)(0D)), ((V)(9.6)), ((V)(0.25)), ((V)("#6ac8ff")), Call(em_3978, V.Undef, NewObj(1).Put("n", ((V)(26D))).V)))).Get(0);
{
V RI_5988 = default;
V HX_5989 = default;
double yT_5990 = 0;
RI_5988 = Call(dec_44, V.Undef, ((V)("#e8fbff")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.7))).V);
HX_5989 = Call(dec_44, V.Undef, ((V)("#2a8ac8")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.6))).V);
yT_5990 = 3.85;
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis5998, int _argc5991, V i_5997, V _a5994, V _a5995, V _a5996, V[] _rest5992) => {
double a_5999 = 0;
a_5999 = (((ToNum(i_5997) / 12D) * 2D) * PI_17);
Call(seg_56, V.Undef, HX_5989, Arr(((V)((FdLibm.Cos(a_5999) * 3.2))), ((V)(yT_5990)), ((V)((FdLibm.Sin(a_5999) * 3.2)))), Arr(((V)((FdLibm.Cos(a_5999) * 8D))), ((V)(yT_5990)), ((V)((FdLibm.Sin(a_5999) * 8D)))), Y3_40, ((V)(0.14)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(3D)), ((V)(5.6)), ((V)(8.2))), "forEach", ref _ic[569], Fn((V _arrowThis6007, int _argc6000, V r_6006, V _a6003, V _a6004, V _a6005, V[] _rest6001) => {
return Call(ringY_51, V.Undef, RI_5988, ((V)(0D)), ((V)(0D)), r_6006, ((V)(yT_5990)), ((V)(0.22)), ((V)(36D)));
}, 1, "", true));
Call(on_5924, V.Undef, EM_5927, Arr(HX_5989, RI_5988));
}
return o_5923;
return default;
}, 0, "build", true)).Put("layers", Arr(Object_assign(NewObj(0).V, L0_5898, NewObj(1).Put("build", Fn((V _arrowThis6014, int _argc6008, V _a6010, V _a6011, V _a6012, V _a6013, V[] _rest6009) => {
V o_6015 = default;
V on_6016 = default;
V R_6017 = default;
V RK_6018 = default;
V SO_6019 = default;
V GRb_6020 = default;
V r1_6021 = default;
V r2_6022 = default;
V r3_6023 = default;
o_6015 = Arr();
on_6016 = Call(glue_31, V.Undef, o_6015);
R_6017 = Call(R0_30, V.Undef, ((V)("terra25i")));
RK_6018 = Call(ball_13, V.Undef, ((V)(0D)), ((V)(26.4)), ((V)(0D)), ((V)(12D)), ((V)("#7a6a5a")), NewObj(3).Put("sy", ((V)(0.55))).Put("k", ((V)(6D))).Put("n", ((V)(18D))).V);
SO_6019 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(0D)), ((V)(15.2)), ((V)(5D)), ((V)("#6e5a44")), NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))).V);
GRb_6020 = Call(ball_13, V.Undef, ((V)(0D)), ((V)(GY_5899)), ((V)(0D)), ((V)(GR_5900)), ((V)("#5a8f3a")), NewObj(3).Put("sy", ((V)(GS_5901))).Put("k", ((V)(3D))).Put("n", ((V)(22D))).V);
r1_6021 = Call(ball_13, V.Undef, ((V)((-5D))), ((V)(15D)), ((V)(2.5)), ((V)(5.6)), ((V)("#6a5a4a")), NewObj(3).Put("sy", ((V)(0.75))).Put("k", ((V)(5D))).Put("n", ((V)(14D))).V);
r2_6022 = Call(ball_13, V.Undef, ((V)(6D)), ((V)(15.6)), ((V)((-2D))), ((V)(5D)), ((V)("#5a4a3a")), NewObj(3).Put("sy", ((V)(0.8))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).V);
r3_6023 = Call(ball_13, V.Undef, ((V)(0.4)), ((V)(8.2)), ((V)(0.4)), ((V)(2.6)), ((V)("#4e4034")), NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V);
Invoke(o_6015, "push", RK_6018, SO_6019, GRb_6020, r1_6021, r2_6022, r3_6023);
{
V rK_6024 = default;
V S1_6025 = default;
V S2_6026 = default;
V MS_6027 = default;
V MD_6028 = default;
rK_6024 = Fn((V _arrowThis6036, int _argc6029, V y_6035, V _a6032, V _a6033, V _a6034, V[] _rest6030) => {
return ((V)((12D * System.Math.Sqrt(Max(0.02, (1D - Pow(((ToNum(y_6035) - 26.4) / 6.6), 2D)))))));
}, 1, "", true);
S1_6025 = Call(dec_44, V.Undef, ((V)("#5a4a3c")), NewObj(1).Put("op", ((V)(0.6))).V);
S2_6026 = Call(dec_44, V.Undef, ((V)("#9a8a78")), NewObj(1).Put("op", ((V)(0.5))).V);
MS_6027 = Call(dec_44, V.Undef, ((V)("#5f9a3e")), NewObj(1).Put("op", ((V)(0.85))).V);
MD_6028 = Call(dec_44, V.Undef, ((V)("#3f6f2e")), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(Arr(((V)(21.5)), ((V)(23.6)), ((V)(25.8)), ((V)(28D)), ((V)(30.2))), "forEach", ref _ic[570], Fn((V _arrowThis6045, int _argc6037, V y_6043, V i_6044, V _a6041, V _a6042, V[] _rest6038) => {
return Call(ringL_3991, V.Undef, (NumTruthy((ToNum(i_6044) % 2D)) ? S2_6026 : S1_6025), ((V)(0D)), ((V)(0D)), rK_6024, y_6043, ((V)(0.24)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(36D)), Fn((V _arrowThis6053, int _argc6046, V a_6052, V _a6049, V _a6050, V _a6051, V[] _rest6047) => {
return ((V)((0.4 * FdLibm.Sin(ToNum(Add(((V)((ToNum(a_6052) * 3D))), y_6043))))));
}, 1, "", true));
}, 2, "", true));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis6061, int _argc6054, V i_6060, V _a6057, V _a6058, V _a6059, V[] _rest6055) => {
double a_6062 = 0;
a_6062 = ((((ToNum(i_6060) / 14D) * 2D) * PI_17) + (ToNum(Call(R_6017, V.Undef)) * 0.3));
Call(spotC_3994, V.Undef, MS_6027, ((V)(0D)), ((V)(0D)), rK_6024, ((V)(a_6062)), ((V)(31.6)), Add(((V)(1.4)), Call(R_6017, V.Undef)), ((V)(0.6)));
if (NumTruthy((ToNum(i_6060) % 2D))) {
Call(vL_3992, V.Undef, MD_6028, ((V)(0D)), ((V)(0D)), rK_6024, ((V)((a_6062 + 0.05))), ((V)((28.4 + (ToNum(Call(R_6017, V.Undef)) * 1.4)))), ((V)(31.4)), ((V)(0.35)));
}
return default;
}, 1, "", true));
Call(on_6016, V.Undef, RK_6018, Arr(S1_6025, S2_6026, MD_6028, MS_6027));
}
InvokeC(Arr(Arr(r1_6021, Arr(((V)((-5D))), ((V)(15D)), ((V)(2.5))), ((V)(5.6)), ((V)(4.2))), Arr(r2_6022, Arr(((V)(6D)), ((V)(15.6)), ((V)((-2D)))), ((V)(5D)), ((V)(4D)))), "forEach", ref _ic[571], Fn((V _arrowThis6078, int _argc6063, V _a6065, V _a6066, V _a6067, V _a6068, V[] _rest6064) => {
V S1_6079 = default;
V MS_6080 = default;
V Sr_6071 = default;
V c_6073 = default;
V rx_6075 = default;
V ry_6077 = default;
{ V _t6069 = ListOf(_a6065);
{ V _t6070 = GetIdx(_t6069, 0D);
Sr_6071 = _t6070; }
{ V _t6072 = GetIdx(_t6069, 1D);
c_6073 = _t6072; }
{ V _t6074 = GetIdx(_t6069, 2D);
rx_6075 = _t6074; }
{ V _t6076 = GetIdx(_t6069, 3D);
ry_6077 = _t6076; }
}
S1_6079 = Call(dec_44, V.Undef, ((V)("#3e3228")), NewObj(1).Put("op", ((V)(0.5))).V);
MS_6080 = Call(dec_44, V.Undef, ((V)("#5f9a3e")), NewObj(1).Put("op", ((V)(0.75))).V);
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis6087, int _argc6081, V _a6083, V _a6084, V _a6085, V _a6086, V[] _rest6082) => {
V p_6088 = default;
V n_6089 = default;
{ V _t6090 = Call(elS_3996, V.Undef, c_6073, rx_6075, ry_6077, rx_6075, Arr(((V)(((ToNum(Call(R_6017, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_6017, V.Undef)) - 0.6) * 1.6))), ((V)(((ToNum(Call(R_6017, V.Undef)) - 0.5) * 2D)))));
{ V _t6091 = ListOf(_t6090);
{ V _t6092 = GetIdx(_t6091, 0D);
p_6088 = _t6092; }
{ V _t6093 = GetIdx(_t6091, 1D);
n_6089 = _t6093; }
} }
Call(spot_46, V.Undef, S1_6079, p_6088, n_6089, ((V)((0.4 + (ToNum(Call(R_6017, V.Undef)) * 0.5)))), ((V)(0.25)), ((V)((ToNum(Call(R_6017, V.Undef)) * 3D))), ((V)(6D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis6100, int _argc6094, V _a6096, V _a6097, V _a6098, V _a6099, V[] _rest6095) => {
V p_6101 = default;
V n_6102 = default;
{ V _t6103 = Call(elS_3996, V.Undef, c_6073, rx_6075, ry_6077, rx_6075, Arr(((V)(((ToNum(Call(R_6017, V.Undef)) - 0.5) * 2D))), ((V)(0.7)), ((V)(((ToNum(Call(R_6017, V.Undef)) - 0.5) * 2D)))));
{ V _t6104 = ListOf(_t6103);
{ V _t6105 = GetIdx(_t6104, 0D);
p_6101 = _t6105; }
{ V _t6106 = GetIdx(_t6104, 1D);
n_6102 = _t6106; }
} }
Call(spot_46, V.Undef, MS_6080, p_6101, n_6102, ((V)(0.8)), ((V)(0.4)), ((V)((ToNum(Call(R_6017, V.Undef)) * 3D))), ((V)(7D)));
return default;
}, 0, "", true));
Call(on_6016, V.Undef, Sr_6071, Arr(S1_6079, MS_6080));
return default;
}, 1, "", true));
Call(on_6016, V.Undef, r2_6022, Arr(Call(rod_22, V.Undef, Arr(((V)(9.6)), ((V)(14.6)), ((V)((-3.4)))), Arr(((V)(12.4)), ((V)(13.4)), ((V)((-4.6)))), ((V)(0.7)), ((V)("#b07aff")), Call(em_3978, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(rod_22, V.Undef, Arr(((V)(9.2)), ((V)(13D)), ((V)((-2.4)))), Arr(((V)(11.4)), ((V)(11.2)), ((V)((-2.8)))), ((V)(0.5)), ((V)("#d0a8ff")), Call(em_3978, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(rod_22, V.Undef, Arr(((V)(8.8)), ((V)(15.8)), ((V)((-4.4)))), Arr(((V)(10.4)), ((V)(17.2)), ((V)((-5.6)))), ((V)(0.45)), ((V)("#9a6aff")), Call(em_3978, V.Undef, NewObj(1).Put("n", ((V)(6D))).V))), Arr(((V)(0.9)), ((V)(0D)), ((V)((-0.42)))));
Call(on_6016, V.Undef, r3_6023, Call(pipe_23, V.Undef, Arr(Arr(((V)(0.4)), ((V)(5.8)), ((V)(0.4))), Arr(((V)(0.9)), ((V)(4.9)), ((V)(1D))), Arr(((V)(0.6)), ((V)(4.2)), ((V)(1.6)))), ((V)(0.16)), ((V)("#5a3e28")), NewObj(1).Put("n", ((V)(4D))).V));
Call(on_6016, V.Undef, r1_6021, Call(pipe_23, V.Undef, Arr(Arr(((V)((-6D))), ((V)(10.9)), ((V)(4.5))), Arr(((V)((-6.6))), ((V)(8.4)), ((V)(5.4))), Arr(((V)((-6.2))), ((V)(6.6)), ((V)(6.2)))), ((V)(0.14)), ((V)("#5a3e28")), NewObj(1).Put("n", ((V)(4D))).V));
{
V rS_6107 = default;
V PB_6108 = default;
V RT_6109 = default;
V FR_6110 = default;
rS_6107 = Fn((V _arrowThis6118, int _argc6111, V y_6117, V _a6114, V _a6115, V _a6116, V[] _rest6112) => {
return ((V)((15.2 * (0.72 + ((0.28 * (ToNum(y_6117) - 33D)) / 5D)))));
}, 1, "", true);
PB_6108 = Call(dec_44, V.Undef, ((V)("#4a3a2a")), NewObj(1).Put("op", ((V)(0.75))).V);
RT_6109 = Call(dec_44, V.Undef, ((V)("#3a2a1a")), NewObj(1).Put("op", ((V)(0.6))).V);
FR_6110 = Call(dec_44, V.Undef, ((V)("#4f8a36")));
Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis6125, int _argc6119, V _a6121, V _a6122, V _a6123, V _a6124, V[] _rest6120) => {
return Call(spotC_3994, V.Undef, PB_6108, ((V)(0D)), ((V)(0D)), rS_6107, ((V)(((ToNum(Call(R_6017, V.Undef)) * 2D) * PI_17))), ((V)((33.6 + (ToNum(Call(R_6017, V.Undef)) * 3.4)))), ((V)(0.28)), ((V)(0.22)));
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(10D)), Fn((V _arrowThis6132, int _argc6126, V _a6128, V _a6129, V _a6130, V _a6131, V[] _rest6127) => {
double a_6133 = 0;
a_6133 = ((ToNum(Call(R_6017, V.Undef)) * 2D) * PI_17);
InvokeC(RT_6109, "line", ref _ic[572], Call(wv_43, V.Undef, ((V)(4D)), Fn((V _arrowThis6141, int _argc6134, V t_6140, V _a6137, V _a6138, V _a6139, V[] _rest6135) => {
double y_6142 = 0;
y_6142 = (34D + (ToNum(t_6140) * 3D));
return Call(cP_3989, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H6143(y_6142))), ((V)((a_6133 + (0.06 * FdLibm.Sin((ToNum(t_6140) * 6D)))))), ((V)(y_6142)));
return default;
}, 1, "", true)), Call(cN_42, V.Undef, ((V)(a_6133))), ((V)(0.12)));
return default;
}, 0, "", true));
Call(ringL_3991, V.Undef, FR_6110, ((V)(0D)), ((V)(0D)), rS_6107, ((V)(37.6)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(48D)), Fn((V _arrowThis6151, int _argc6144, V a_6150, V _a6147, V _a6148, V _a6149, V[] _rest6145) => {
return ((V)((0.25 * FdLibm.Sin((ToNum(a_6150) * 9D)))));
}, 1, "", true));
Call(on_6016, V.Undef, SO_6019, Arr(PB_6108, RT_6109, FR_6110));
}
{
V top_6152 = default;
V LG_6153 = default;
V DG_6154 = default;
V GV_6155 = default;
V STn_6156 = default;
V PO_6157 = default;
V POh_6158 = default;
V LP_6159 = default;
V FLc_6160 = default;
V okP_6161 = default;
double h_6162 = 0;
V WN_6163 = default;
V LB_6164 = default;
top_6152 = FnTup((V _arrowThis6173, int _argc6165, V x_6171, V z_6172, V _a6169, V _a6170, V[] _rest6166) => {
return new Tup(x_6171, Call(gH_5902, V.Undef, x_6171, z_6172), z_6172);
}, 2, "", true);
LG_6153 = Call(dec_44, V.Undef, ((V)("#7ab84a")), NewObj(1).Put("op", ((V)(0.7))).V);
DG_6154 = Call(dec_44, V.Undef, ((V)("#3f6f2e")), NewObj(1).Put("op", ((V)(0.6))).V);
GV_6155 = Call(dec_44, V.Undef, ((V)("#e2dccd")));
STn_6156 = Call(dec_44, V.Undef, ((V)("#b8b3aa")));
PO_6157 = Call(dec_44, V.Undef, ((V)("#3a8ac0")), NewObj(1).Put("op", ((V)(0.9))).V);
POh_6158 = Call(dec_44, V.Undef, ((V)("#cdefff")), NewObj(1).Put("op", ((V)(0.6))).V);
LP_6159 = Call(dec_44, V.Undef, ((V)("#6fae46")));
FLc_6160 = InvokeC(Arr(((V)("#ffffff")), ((V)("#f6a0b4")), ((V)("#ffe066"))), "map", ref _ic[573], Fn((V _arrowThis6181, int _argc6174, V c_6180, V _a6177, V _a6178, V _a6179, V[] _rest6175) => {
return Call(dec_44, V.Undef, c_6180);
}, 1, "", true));
okP_6161 = Fn((V _arrowThis6190, int _argc6182, V x_6188, V z_6189, V _a6186, V _a6187, V[] _rest6183) => {
return ((((Hypot((ToNum(x_6188) - 10.2), (ToNum(z_6189) - 5.2)) > 3.6) && (Hypot((ToNum(x_6188) - LX_5905), (ToNum(z_6189) - LZ_5906)) > 2.6)) && (Hypot(ToNum(x_6188), ToNum(z_6189)) > 3D)) ? V.True : V.False);
}, 2, "", true);
Call(speck_55, V.Undef, LG_6153, ((V)(80D)), FnTup((V _arrowThis6199, int _argc6191, V u_6197, V v_6198, V _a6195, V _a6196, V[] _rest6192) => {
double a_6200 = 0;
double r_6201 = 0;
double x_6202 = 0;
double z_6203 = 0;
a_6200 = ((ToNum(u_6197) * 2D) * PI_17);
r_6201 = (System.Math.Sqrt(ToNum(v_6198)) * 14.8);
x_6202 = (FdLibm.Cos(a_6200) * r_6201);
z_6203 = (FdLibm.Sin(a_6200) * r_6201);
return (Truthy(Call(okP_6161, V.Undef, ((V)(x_6202)), ((V)(z_6203)))) ? CallT(top_6152, V.Undef, ((V)(x_6202)), ((V)(z_6203))) : Tup.Of(V.Null));
return default;
}, 2, "", true), Y3_40, ((V)(0.15)), ((V)(0.42)), R_6017);
Call(speck_55, V.Undef, DG_6154, ((V)(50D)), FnTup((V _arrowThis6212, int _argc6204, V u_6210, V v_6211, V _a6208, V _a6209, V[] _rest6205) => {
double a_6213 = 0;
double r_6214 = 0;
double x_6215 = 0;
double z_6216 = 0;
a_6213 = ((ToNum(u_6210) * 2D) * PI_17);
r_6214 = (System.Math.Sqrt(ToNum(v_6211)) * 14.8);
x_6215 = (FdLibm.Cos(a_6213) * r_6214);
z_6216 = (FdLibm.Sin(a_6213) * r_6214);
return (Truthy(Call(okP_6161, V.Undef, ((V)(x_6215)), ((V)(z_6216)))) ? CallT(top_6152, V.Undef, ((V)(x_6215)), ((V)(z_6216))) : Tup.Of(V.Null));
return default;
}, 2, "", true), Y3_40, ((V)(0.15)), ((V)(0.4)), R_6017);
Call(rep_28, V.Undef, ((V)(28D)), Fn((V _arrowThis6224, int _argc6217, V i_6223, V _a6220, V _a6221, V _a6222, V[] _rest6218) => {
double t_6225 = 0;
double x_6226 = 0;
double z_6227 = 0;
t_6225 = (ToNum(i_6223) / 27D);
x_6226 = (((-12D) + (13D * t_6225)) + ((ToNum(Call(R_6017, V.Undef)) - 0.5) * 1.2));
z_6227 = (((9D - (11D * t_6225)) + (2D * FdLibm.Sin(((t_6225 * PI_17) * 2D)))) + ((ToNum(Call(R_6017, V.Undef)) - 0.5) * 1.2));
if ((Hypot(x_6226, z_6227) > 2.6)) {
Call(spot_46, V.Undef, GV_6155, Call(top_6152, V.Undef, ((V)(x_6226)), ((V)(z_6227))), Y3_40, ((V)((0.3 + (ToNum(Call(R_6017, V.Undef)) * 0.15)))), ((V)(0.24)), ((V)((ToNum(Call(R_6017, V.Undef)) * 3D))), ((V)(6D)));
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-8.6))), ((V)(1.4))), Arr(((V)((-5D))), ((V)((-1.6)))), Arr(((V)((-1.6))), ((V)((-3.4))))), "forEach", ref _ic[574], Fn((V _arrowThis6239, int _argc6228, V _a6230, V _a6231, V _a6232, V _a6233, V[] _rest6229) => {
V x_6236 = default;
V z_6238 = default;
{ V _t6234 = ListOf(_a6230);
{ V _t6235 = GetIdx(_t6234, 0D);
x_6236 = _t6235; }
{ V _t6237 = GetIdx(_t6234, 1D);
z_6238 = _t6237; }
}
return Call(spot_46, V.Undef, STn_6156, Call(top_6152, V.Undef, x_6236, z_6238), Y3_40, ((V)(1D)), ((V)(0.75)), x_6236, ((V)(10D)));
}, 1, "", true));
InvokeC(PO_6157, "poly", ref _ic[575], Call(elP_45, V.Undef, Call(top_6152, V.Undef, ((V)(10.2)), ((V)(5.2))), X3_39, Z3_41, ((V)(2.8)), ((V)(2D)), ((V)(18D))), Y3_40);
Call(spot_46, V.Undef, POh_6158, Call(top_6152, V.Undef, ((V)(9.4)), ((V)(4.6))), Y3_40, ((V)(1.1)), ((V)(0.35)), ((V)(0.3)), ((V)(10D)));
Call(spot_46, V.Undef, LP_6159, Call(top_6152, V.Undef, ((V)(11.2)), ((V)(5.6))), Y3_40, ((V)(0.6)), ((V)(0.5)), ((V)(0D)), ((V)(8D)));
Call(spot_46, V.Undef, LP_6159, Call(top_6152, V.Undef, ((V)(9.6)), ((V)(6.2))), Y3_40, ((V)(0.45)), ((V)(0.4)), ((V)(0D)), ((V)(8D)));
Call(spot_46, V.Undef, GetIdx(FLc_6160, 1D), Call(top_6152, V.Undef, ((V)(11.1)), ((V)(5.5))), Y3_40, ((V)(0.22)), ((V)(0.22)), ((V)(0D)), ((V)(6D)));
Call(rep_28, V.Undef, ((V)(22D)), Fn((V _arrowThis6247, int _argc6240, V i_6246, V _a6243, V _a6244, V _a6245, V[] _rest6241) => {
double a_6248 = 0;
double r_6249 = 0;
double x_6250 = 0;
double z_6251 = 0;
a_6248 = ((ToNum(Call(R_6017, V.Undef)) * 2D) * PI_17);
r_6249 = (4D + (ToNum(Call(R_6017, V.Undef)) * 10.5));
x_6250 = (FdLibm.Cos(a_6248) * r_6249);
z_6251 = (FdLibm.Sin(a_6248) * r_6249);
if (Truthy(Call(okP_6161, V.Undef, ((V)(x_6250)), ((V)(z_6251))))) {
Call(spot_46, V.Undef, GetIdx(FLc_6160, (ToNum(i_6246) % 3D)), Call(top_6152, V.Undef, ((V)(x_6250)), ((V)(z_6251))), Y3_40, ((V)(0.2)), ((V)(0.2)), ((V)(0D)), ((V)(6D)));
}
return default;
}, 1, "", true));
Call(on_6016, V.Undef, GRb_6020, InvokeC(Arr(DG_6154, LG_6153, GV_6155, STn_6156, PO_6157, POh_6158, LP_6159), "concat", ref _ic[576], FLc_6160));
h_6162 = (ToNum(Call(gH_5902, V.Undef, ((V)(LX_5905)), ((V)(LZ_5906)))) - 0.05);
WN_6163 = Call(dec_44, V.Undef, ((V)("#ffb85a")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.95))).V);
LB_6164 = Call(box_11, V.Undef, ((V)(LX_5905)), ((V)((h_6162 + 2.9))), ((V)(LZ_5906)), ((V)(1.9)), ((V)(1.5)), ((V)(1.9)), ((V)("#a8a399")), NewObj(1).Put("r", ((V)(0.3))).V);
Call(on_6016, V.Undef, GRb_6020, Arr(Call(cyl_12, V.Undef, ((V)(LX_5905)), ((V)((h_6162 - 0.1))), ((V)(LZ_5906)), ((V)(1.3)), ((V)(0.6)), ((V)("#9a958c")), NewObj(1).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)(LX_5905)), ((V)((h_6162 + 0.5))), ((V)(LZ_5906)), ((V)(0.9)), ((V)(2.4)), ((V)(0.9)), ((V)("#a8a399")), NewObj(1).Put("r", ((V)(0.2))).V), LB_6164));
InvokeC(Arr(Arr(Z3_41, ((V)(0D)), ((V)(0.96))), Arr(Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)(0D)), ((V)((-0.96)))), Arr(X3_39, ((V)(0.96)), ((V)(0D))), Arr(Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)((-0.96))), ((V)(0D)))), "forEach", ref _ic[578], Fn((V _arrowThis6265, int _argc6252, V _a6254, V _a6255, V _a6256, V _a6257, V[] _rest6253) => {
V c_6266 = default;
V u_6267 = default;
V n_6260 = default;
V dx_6262 = default;
V dz_6264 = default;
{ V _t6258 = ListOf(_a6254);
{ V _t6259 = GetIdx(_t6258, 0D);
n_6260 = _t6259; }
{ V _t6261 = GetIdx(_t6258, 1D);
dx_6262 = _t6261; }
{ V _t6263 = GetIdx(_t6258, 2D);
dz_6264 = _t6263; }
}
c_6266 = Arr(Add(((V)(LX_5905)), dx_6262), ((V)((h_6162 + 3.65))), Add(((V)(LZ_5906)), dz_6264));
u_6267 = ((System.Math.Abs(ToNum(GetIdx(n_6260, 0D))) > 0.5) ? Z3_41 : X3_39);
InvokeC(WN_6163, "poly", ref _ic[577], Arr(Call(add_34, V.Undef, c_6266, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_6267, ((V)((-0.45)))), Arr(((V)(0D)), ((V)((-0.45))), ((V)(0D))))), Call(add_34, V.Undef, c_6266, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_6267, ((V)(0.45))), Arr(((V)(0D)), ((V)((-0.45))), ((V)(0D))))), Call(add_34, V.Undef, c_6266, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_6267, ((V)(0.45))), Arr(((V)(0D)), ((V)(0.45)), ((V)(0D))))), Call(add_34, V.Undef, c_6266, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_6267, ((V)((-0.45)))), Arr(((V)(0D)), ((V)(0.45)), ((V)(0D)))))), n_6260);
return default;
}, 1, "", true));
Call(on_6016, V.Undef, LB_6164, Arr(WN_6163));
Call(on_6016, V.Undef, GRb_6020, Arr(Call(cyl_12, V.Undef, ((V)(LX_5905)), ((V)((h_6162 + 4.4))), ((V)(LZ_5906)), ((V)(2.2)), ((V)(1D)), ((V)("#8a857c")), NewObj(2).Put("n", ((V)(6D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.3)), ((V)(0D)), ((V)(1.05))), Arr(((V)(1D)), ((V)(0D)), ((V)(0.25))))).V), Call(ball_13, V.Undef, ((V)(LX_5905)), ((V)((h_6162 + 5.6))), ((V)(LZ_5906)), ((V)(0.35)), ((V)("#8a857c")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V)));
}
return o_6015;
return default;
}, 0, "build", true)).V))).Put("fx", Fn((V _arrowThis6275, int _argc6268, V c_6274, V _a6271, V _a6272, V _a6273, V[] _rest6269) => {
V F_6276 = default;
V k_6277 = default;
V q_6278 = default;
double Rr_6279 = 0;
V lq_6280 = default;
V pq_6281 = default;
V mv_6282 = default;
V orb_6283 = default;
V bb0_6284 = default;
F_6276 = InvokeC(B_5897, "fx", ref _ic[579], c_6274);
k_6277 = GetC(c_6274, "k", ref _ic[580]);
q_6278 = InvokeC(c_6274, "p", ref _ic[581], ((V)(0D)), ((V)(OC_5903)), ((V)(0D)));
Rr_6279 = (OR_5904 * ToNum(k_6277));
lq_6280 = InvokeC(c_6274, "p", ref _ic[582], ((V)(LX_5905)), Add(Call(gH_5902, V.Undef, ((V)(LX_5905)), ((V)(LZ_5906))), ((V)(3.6))), ((V)(LZ_5906)));
pq_6281 = InvokeC(c_6274, "p", ref _ic[583], ((V)(10.2)), Call(gH_5902, V.Undef, ((V)(10.2)), ((V)(5.2))), ((V)(5.2)));
mv_6282 = Call(atS_3983, V.Undef, ((V)("translate")), ((V)("0 0;0 -4;0 0")), ((V)(4D)));
orb_6283 = ((V)(JsStrBuf.Begin().S("<g>").V(mv_6282).S("<ellipse cx=\"").V(Call(f1_3974, V.Undef, GetIdx(lq_6280, 0D))).S("\" cy=\"").V(Call(f1_3974, V.Undef, GetIdx(lq_6280, 1D))).S("\" rx=\"").V(Call(f1_3974, V.Undef, ((V)((4D * ToNum(k_6277)))))).S("\" ry=\"").V(Call(f1_3974, V.Undef, ((V)((4D * ToNum(k_6277)))))).S("\" fill=\"url(#q25lg)\">").V(Call(an_3977, V.Undef, ((V)("opacity")), ((V)("0.55;0.9;0.6;0.85;0.55")), ((V)(2.2)))).S("</ellipse>").S("<ellipse cx=\"").V(Call(f1_3974, V.Undef, GetIdx(pq_6281, 0D))).S("\" cy=\"").V(Call(f1_3974, V.Undef, GetIdx(pq_6281, 1D))).S("\" rx=\"").V(Call(f1_3974, V.Undef, ((V)((1.4 * ToNum(k_6277)))))).S("\" ry=\"").V(Call(f1_3974, V.Undef, ((V)(((1.4 * ToNum(k_6277)) * ToNum(GetC(X_9, "SA", ref _ic[584]))))))).S("\" fill=\"none\" stroke=\"#e8fbff\" stroke-width=\"").V(Call(f1_3974, V.Undef, ((V)((0.18 * ToNum(k_6277)))))).S("\">").V(Call(an_3977, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_3974, V.Undef, ((V)((0.6 * ToNum(k_6277)))))).S(";").V(Call(f1_3974, V.Undef, ((V)((2.6 * ToNum(k_6277)))))).End())), ((V)(2.4)))).V(Call(an_3977, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_3974, V.Undef, ((V)(((0.6 * ToNum(k_6277)) * ToNum(GetC(X_9, "SA", ref _ic[585]))))))).S(";").V(Call(f1_3974, V.Undef, ((V)(((2.6 * ToNum(k_6277)) * ToNum(GetC(X_9, "SA", ref _ic[586]))))))).End())), ((V)(2.4)))).V(Call(an_3977, V.Undef, ((V)("opacity")), ((V)("0.9;0")), ((V)(2.4)))).S("</ellipse>").S("<circle cx=\"").V(Call(f1_3974, V.Undef, GetIdx(q_6278, 0D))).S("\" cy=\"").V(Call(f1_3974, V.Undef, GetIdx(q_6278, 1D))).S("\" r=\"").V(Call(f1_3974, V.Undef, ((V)(Rr_6279)))).S("\" fill=\"url(#q25orb)\" stroke=\"#dff6ff\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(f1_3974, V.Undef, ((V)((0.35 * ToNum(k_6277)))))).S("\"/>").S("<path d=\"M").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_6278, 0D)) - (Rr_6279 * 0.78)))))).S(" ").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_6278, 1D)) - (Rr_6279 * 0.3)))))).S("A").V(Call(f1_3974, V.Undef, ((V)((Rr_6279 * 0.84))))).S(" ").V(Call(f1_3974, V.Undef, ((V)((Rr_6279 * 0.84))))).S(" 0 0 1 ").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_6278, 0D)) - (Rr_6279 * 0.18)))))).S(" ").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_6278, 1D)) - (Rr_6279 * 0.82)))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_3974, V.Undef, ((V)((1.1 * ToNum(k_6277)))))).S("\" stroke-linecap=\"round\" opacity=\"0.55\"/>").S("<ellipse cx=\"").V(Call(f1_3974, V.Undef, Add(GetIdx(q_6278, 0D), ((V)((Rr_6279 * 0.5)))))).S("\" cy=\"").V(Call(f1_3974, V.Undef, Add(GetIdx(q_6278, 1D), ((V)((Rr_6279 * 0.55)))))).S("\" rx=\"").V(Call(f1_3974, V.Undef, ((V)((Rr_6279 * 0.2))))).S("\" ry=\"").V(Call(f1_3974, V.Undef, ((V)((Rr_6279 * 0.07))))).S("\" transform=\"rotate(-40 ").V(Call(f1_3974, V.Undef, Add(GetIdx(q_6278, 0D), ((V)((Rr_6279 * 0.5)))))).S(" ").V(Call(f1_3974, V.Undef, Add(GetIdx(q_6278, 1D), ((V)((Rr_6279 * 0.55)))))).S(")\" fill=\"#ffffff\" opacity=\"0.25\"/>").S("<circle cx=\"").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_6278, 0D)) - (Rr_6279 * 0.5)))))).S("\" cy=\"").V(Call(f1_3974, V.Undef, ((V)((ToNum(GetIdx(q_6278, 1D)) - (Rr_6279 * 0.56)))))).S("\" r=\"").V(Call(f1_3974, V.Undef, ((V)((0.9 * ToNum(k_6277)))))).S("\" fill=\"#ffffff\">").V(Call(an_3977, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)(3.6)))).S("</circle></g>").End()));
bb0_6284 = (GetC(F_6276, "bb", ref _ic[587]) is var _t6285 && Truthy(_t6285) ? _t6285 : Arr(GetIdx(q_6278, 0D), GetIdx(q_6278, 1D), GetIdx(q_6278, 0D), GetIdx(q_6278, 1D)));
return Object_assign(NewObj(0).V, F_6276, NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(Add((GetC(F_6276, "defs", ref _ic[588]) is var _t6286 && Truthy(_t6286) ? _t6286 : ((V)(""))), Call(RG_3981, V.Undef, ((V)("q25lg")), ((V)("#ffe2a0")), ((V)("#ffb85a")), ((V)(0.6))))).S("<radialGradient id=\"q25orb\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.06\"/><stop offset=\"0.75\" stop-color=\"#cfeefa\" stop-opacity=\"0.08\"/><stop offset=\"1\" stop-color=\"#9fd8f0\" stop-opacity=\"0.3\"/></radialGradient>").End()))).Put("front", Add((GetC(F_6276, "front", ref _ic[589]) is var _t6287 && Truthy(_t6287) ? _t6287 : ((V)(""))), orb_6283)).Put("bb", Arr(((V)(Min(ToNum(GetIdx(bb0_6284, 0D)), ((ToNum(GetIdx(q_6278, 0D)) - Rr_6279) - 2D)))), ((V)(Min(ToNum(GetIdx(bb0_6284, 1D)), ((ToNum(GetIdx(q_6278, 1D)) - Rr_6279) - 6D)))), ((V)(Max(ToNum(GetIdx(bb0_6284, 2D)), ToNum(Add(Add(GetIdx(q_6278, 0D), ((V)(Rr_6279))), ((V)(2D))))))), ((V)(Max(ToNum(GetIdx(bb0_6284, 3D)), ToNum(Add(Add(GetIdx(q_6278, 1D), ((V)(Rr_6279))), ((V)(2D))))))))).V);
return default;
}, 1, "fx", true)).V);
return default;
}, 1, "", true));
}
Set(RD_8, "SET24", NewObj(23).Put("LIV-002", NewObj(2).Put("spec", ((V)("torch24"))).Put("note", ((V)("A cheap grey torchiere: scuffed, rusty base with a $4.99 sticker, a bent pole with rust streaks and a rotary switch, held together with wrinkled tape, a bendy gooseneck and a ribbed plastic bowl shade with a scorch mark and two cracks. The bulb flickers now and then."))).V).Put("LIV-042", NewObj(2).Put("spec", ((V)("arc24"))).Put("note", ((V)("A chrome arc with jointed collars that rises from a veined white marble block and curves over the sofa, ending in a vented, mirror-shiny dome shade that throws a pool of warm light below. A foot switch on the cord."))).V).Put("LIV-062", NewObj(2).Put("spec", ((V)("alab24"))).Put("note", ((V)("A totem of six smooth alabaster stones with amber and white veins and cloudy inclusions, stacked on grooved bronze spacers over a patinated base. Light glows through the stones and slowly breathes from one to the next."))).V).Put("LIV-082", NewObj(2).Put("spec", ((V)("bio24"))).Put("note", ((V)("A glass column ribbed in brass, misted with drops, on a carved stone pot with glowing runes. A glowing vine spirals up inside, moss and tiny glowing mushrooms ring its foot. Spores drift up and a pulse of light climbs the vine."))).V).Put("LIV-023", NewObj(2).Put("spec", ((V)("iron24"))).Put("note", ((V)("A slim black iron frame with green-edged glass top and shelf: keys, a coin and a letter in the brass tray, a framed photo and a succulent on top, a woven basket with a knit throw and books below."))).V).Put("LIV-063", NewObj(2).Put("spec", ((V)("burl24"))).Put("note", ((V)("A swirly burl-wood top full of tiny burl eyes under a glossy lacquer, on fluted brass legs with a gallery rail at the back. A brass bowl of fruit, a veined stone orb and art books on top."))).V).Put("LIV-083", NewObj(3).Put("spec", ((V)("liquid24"))).Put("live", ((V)("Dripping"))).Put("note", ((V)("A mirror-chrome console that looks poured: its legs flow up like liquid metal into the top, reflecting the room. Drips hang under the edge, a shine sweeps across, ripples spread on the top and a drop drips down into a little puddle. A dried branch in a black vase."))).V).Put("LIV-056", NewObj(2).Put("spec", ((V)("live24"))).Put("note", ((V)("A thick walnut slab with flowing grain around two knots, a resin-filled crack held by two wooden bowties and a pale sapwood rim with bits of bark, on black steel frames. A turned bowl of moss balls, a latte with a heart, a spoon and a book."))).V).Put("LIV-076", NewObj(2).Put("spec", ((V)("drum24"))).Put("note", ((V)("A big cream travertine drum with broken bands and little pores all round, nested with a smaller brushed, smoky bronze drum with a brass rim. A book, a brass orb and a white bowl of river stones."))).V).Put("LIV-019", NewObj(2).Put("spec", ((V)("crate24"))).Put("note", ((V)("A scuffed red plastic milk crate turned upside down, with a barcode sticker on the side, a cup of instant noodles and a fork on top, and a phone whose charger cable hangs over the side."))).V).Put("LIV-039", NewObj(2).Put("spec", ((V)("bistro24"))).Put("note", ((V)("A glossy white tulip table on one slim pedestal, with a bud vase holding a pink tulip, a little book and a cup of tea on a gold-rimmed saucer."))).V).Put("LIV-059", NewObj(2).Put("spec", ((V)("tambour24"))).Put("note", ((V)("A small grained-oak cabinet on brass-capped legs with a fluted tambour door slid half open to show books inside. A glass of water, reading glasses and a novel with a ribbon bookmark on top."))).V).Put("LIV-015", NewObj(2).Put("spec", ((V)("faux24"))).Put("note", ((V)("A drafty fake fireplace: a printed brick panel with a seam, nail heads, a sun-faded patch, scuffs, a gold star sticker and one corner peeling off, on a speckled tile hearth with a cracked tile. In the empty firebox a little space heater glows orange behind its guard, cord trailing past a paper ball. A grainy wood mantel with a water ring, a plastic clock that ticks and a dripping candle that flickers sideways; a sock dries on a pin, swinging in the draft."))).V).Put("LIV-055", NewObj(2).Put("spec", ((V)("mantel24"))).Put("note", ((V)("A classic white mantel: fluted pilasters, carved swags and bellflower drops on the frieze, a dentil crown and panelled sides, over a cleft black slate surround with brass trim and a flecked granite hearth. Ceramic gas logs with white ash and glowing cracks burn on a grate with blue-based flames in a sooty brick firebox behind a brass mesh screen; dripping candles flicker either side of a beaded gilt mirror."))).V).Put("LIV-095", NewObj(2).Put("spec", ((V)("etha24"))).Put("note", ((V)("A honed black basalt slab that seems to float on a warm under-glow, glass on three sides with green edges. A brushed steel burner sends up a row of flames and softly glowing water-vapour mist between glinting river stones; the flames reflect in the dark back glass and a little panel shows the flame level."))).V).Put("LIV-008", NewObj(2).Put("spec", ((V)("coupons25"))).Put("note", ((V)("A little stack of six clipped coupons in faded colours, each with dashed scissor lines and a price box, a paperclip on the top one (50\u00a2 OFF, long EXPIRED). Next to it a cork coaster with an old coffee ring, orange-handled scissors and a ballpoint pen."))).V).Put("LIV-028", NewObj(2).Put("spec", ((V)("candle25"))).Put("note", ((V)("A soy candle in an amber glass jar with a kraft lavender & fig label, a soft melt pool and a flickering flame, its wooden lid beside it. A speckled ceramic dish with a gold rim holds a ring, two pearl studs and a hair tie, next to a matchbox and a burnt match."))).V).Put("LIV-048", NewObj(2).Put("spec", ((V)("books25"))).Put("note", ((V)("Three cloth-bound art books stacked a little crooked, with gilt titles on the spines, debossed covers, worn corners and a red ribbon bookmark, a postcard tucked in the bottom one. A brass magnifying glass with a turned wooden handle lies on top."))).V).Put("LIV-068", NewObj(2).Put("spec", ((V)("ikebana25"))).Put("note", ((V)("A cut-crystal vase holding a plum branch in blossom, a leafy branch and a red camellia, on a cleft slate tray. Beside it an incense stick glows in a black dish of raked sand, its smoke curling up, with a wooden incense box, a little stone cairn and a moss ball."))).V).Put("LIV-088", NewObj(3).Put("spec", ((V)("chrono25"))).Put("live", ((V)("Levitating"))).Put("note", ((V)("A polished steel sphere with meridian lines, a gold equator and tiny stars floats above an obsidian base inlaid with brass and an engraved hour ring, inside armillary rings. Beside it, a rare iron meteorite covered in thumbprint dents sits on a walnut stand with a brass label."))).V).Put("LIV-020", NewObj(2).Put("spec", ((V)("pothos25"))).Put("note", ((V)("A half-wilted pothos in an old strawberry yogurt cup with a torn label, a taped crack, a bit of foil stuck to the rim and holes poked in the bottom, standing on its lid as a saucer with a little puddle and fallen leaves. A pink plastic spoon is stuck in the soil."))).V).Put("LIV-100", NewObj(3).Put("spec", ((V)("terra25"))).Put("live", ((V)("Levitating"))).Put("note", ((V)("A tiny sky island floats inside a glass orb above a glowing base with a water ring: a bonsai on a mossy lawn with a gravel path, stepping stones, a tiny pond with lily pads and a glowing stone lantern. The rocks underneath have moss, roots and glowing crystals, and a little waterfall spills over the edge."))).V).Put("LIV-099", NewObj(3).Put("spec", ((V)("lev24"))).Put("live", ((V)("Floating"))).Put("note", ((V)("A white round top ringed with tiny lights floats over a vented glowing base and gently bobs. Rings of light rise between them and the phone on the top charges wirelessly."))).V).V);
edit23_57 = GetC(RD_8, "edit", ref _ic[590]);
Set(RD_8, "edit", Fn((V _arrowThis6295, int _argc6288, V rows_6294, V _a6291, V _a6292, V _a6293, V[] _rest6289) => {
return InvokeC(Call(edit23_57, V.Undef, rows_6294), "map", ref _ic[595], Fn((V _arrowThis6303, int _argc6296, V r_6302, V _a6299, V _a6300, V _a6301, V[] _rest6297) => {
return (Truthy(GetK(GetC(RD_8, "SET24", ref _ic[593]), GetC(r_6302, "id", ref _ic[594]))) ? Object_assign(NewObj(0).V, r_6302, GetK(GetC(RD_8, "SET24", ref _ic[591]), GetC(r_6302, "id", ref _ic[592]))) : r_6302);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H24", NewObj(9).Put("dec", dec_44).Put("spot", spot_46).Put("elP", elP_45).Put("wv", wv_43).Put("at", at_49).Put("rrect", rrect_47).Put("ext", ext_50).Put("ringY", ringY_51).Put("ringC", ringC_52).V);
Set(RD_8, "PLUS24", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
