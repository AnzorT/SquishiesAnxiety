// reno-plus6.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus6_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("play", "");
_ic = NewIC(35);
_mc = NewMC(48);
_sh = new Shape[40];
_ln = new string[][] {
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "n", "shine" },
new string[] { "r" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "r" },
new string[] { "front", "s" },
new string[] { "defs", "under", "back", "front", "bb" },
new string[] { "spec", "role", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "live", "note" },
new string[] { "live", "note" },
new string[] { "live", "note" },
new string[] { "CLB-018", "CLB-002", "CLB-045", "CLB-065", "CLB-085" }
};
Call(Named(boot_48 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic43 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cyl_13 = default;
V slab_14 = default;
V slabX_15 = default;
V disc_16 = default;
V f1_17 = default;
V rep_18 = default;
V rng_19 = default;
V n4_20 = default;
V P2_21 = default;
V plane_22 = default;
V planeX_23 = default;
V planeH_24 = default;
V an_25 = default;
V BLUR_26 = default;
V bbOf_27 = default;
V mt_28 = default;
V cer_29 = default;
V pt_30 = default;
V N_31 = default;
V CH_32 = default;
V isPlay_33 = default;
V G_34 = default;
V L_35 = default;
V once_36 = default;
V loopT_37 = default;
V pulse_38 = default;
V NOTE_39 = default;
V notes_40 = default;
V tube_41 = default;
V edit5_42 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic43[0]), "RenoDraw", ref _ic43[1]);
X_9 = GetC(GV("window", ref _ic43[2]), "House3D", ref _ic43[3]);
if (!(Truthy(((((RD_8 is var _t44 && !Truthy(_t44) ? _t44 : GetC(RD_8, "PLUS5", ref _ic43[4])) is var _t45 && !Truthy(_t45) ? _t45 : GetC(RD_8, "H3", ref _ic43[5])) is var _t46 && !Truthy(_t46) ? _t46 : X_9) is var _t47 && !Truthy(_t47) ? _t47 : GetC(X_9, "K", ref _ic43[6]))))) {
Call(GV("setTimeout", ref _ic43[7]), V.Undef, boot_48.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS6", ref _ic43[8]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic43[9]);
{ V _t49 = K_10;
if (_t49.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t49));
{ V _t50 = Get(_t49, "solid");
solid_11 = _t50; }
{ V _t51 = Get(_t49, "box");
box_12 = _t51; }
{ V _t52 = Get(_t49, "cyl");
cyl_13 = _t52; }
{ V _t53 = Get(_t49, "slab");
slab_14 = _t53; }
{ V _t54 = Get(_t49, "slabX");
slabX_15 = _t54; }
{ V _t55 = Get(_t49, "disc");
disc_16 = _t55; }
{ V _t56 = Get(_t49, "f1");
f1_17 = _t56; } }
{ V _t57 = GetC(RD_8, "H3", ref _ic43[10]);
if (_t57.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t57));
{ V _t58 = Get(_t57, "rep");
rep_18 = _t58; }
{ V _t59 = Get(_t57, "rng");
rng_19 = _t59; }
{ V _t60 = Get(_t57, "n4");
n4_20 = _t60; }
{ V _t61 = Get(_t57, "P2");
P2_21 = _t61; }
{ V _t62 = Get(_t57, "plane");
plane_22 = _t62; }
{ V _t63 = Get(_t57, "planeX");
planeX_23 = _t63; }
{ V _t64 = Get(_t57, "planeH");
planeH_24 = _t64; }
{ V _t65 = Get(_t57, "an");
an_25 = _t65; }
{ V _t66 = Get(_t57, "BLUR");
BLUR_26 = _t66; }
{ V _t67 = Get(_t57, "bbOf");
bbOf_27 = _t67; }
{ V _t68 = Get(_t57, "mt");
mt_28 = _t68; }
{ V _t69 = Get(_t57, "cer");
cer_29 = _t69; }
{ V _t70 = Get(_t57, "pt");
pt_30 = _t70; } }
N_31 = GetC(RD_8, "N", ref _ic43[11]);
CH_32 = ((V)("#d5dde2"));
isPlay_33 = Fn((V _arrowThis78, int _argc71, V S_77, V _a74, V _a75, V _a76, V[] _rest72) => {
MC[] _mc81 = _mc;
IC[] _ic79 = _ic;
return InvokeC(NewRegExp(RX0, "play", ""), "test", ref _mc81[0], (GetC(S_77, "st", ref _ic79[12]) is var _t80 && Truthy(_t80) ? _t80 : ((V)(""))));
}, 1, "", true);
G_34 = Fn((V _arrowThis91, int _argc82, V id_88, V stops_89, V a_90, V _a87, V[] _rest83) => {
MC[] _mc101 = _mc;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_88).S("\" ").V((a_90 is var _t92 && Truthy(_t92) ? _t92 : ((V)("cx=\"36%\" cy=\"32%\" r=\"72%\"")))).S(">").V(InvokeC(InvokeC(stops_89, "map", ref _mc101[1], Fn((V _arrowThis100, int _argc93, V s_99, V _a96, V _a97, V _a98, V[] _rest94) => {
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(GetI(s_99, 0)).S("\" stop-color=\"").V(GetI(s_99, 1)).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc101[2], ((V)("")))).S("</radialGradient>").End()));
}, 3, "", true);
L_35 = Fn((V _arrowThis111, int _argc102, V id_108, V stops_109, V a_110, V _a107, V[] _rest103) => {
MC[] _mc121 = _mc;
return ((V)(JsStrBuf.Begin().S("<linearGradient id=\"").V(id_108).S("\" ").V((a_110 is var _t112 && Truthy(_t112) ? _t112 : ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"")))).S(">").V(InvokeC(InvokeC(stops_109, "map", ref _mc121[3], Fn((V _arrowThis120, int _argc113, V s_119, V _a116, V _a117, V _a118, V[] _rest114) => {
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(GetI(s_119, 0)).S("\" stop-color=\"").V(GetI(s_119, 1)).S("\"").S((!GetI(s_119, 2).IsNullish ? JsStrBuf.Begin().S(" stop-opacity=\"").V(GetI(s_119, 2)).S("\"").End() : "")).S("/>").End()));
}, 1, "", true)), "join", ref _mc121[4], ((V)("")))).S("</linearGradient>").End()));
}, 3, "", true);
once_36 = Fn((V _arrowThis133, int _argc122, V type_128, V vals_129, V kt_130, V d_131, V[] _rest123) => {
V b_132 = default;
b_132 = (_argc122 > 4 ? _rest123[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(type_128).S("\" values=\"").V(vals_129).S("\" keyTimes=\"").V(kt_130).S("\" dur=\"").V(d_131).S("s\"").S((Truthy(b_132) ? JsStrBuf.Begin().S(" begin=\"").V(b_132).S("s\"").End() : "")).S(" fill=\"freeze\"/>").End()));
}, 5, "", true);
loopT_37 = Fn((V _arrowThis144, int _argc134, V type_140, V vals_141, V d_142, V b_143, V[] _rest135) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(type_140).S("\" values=\"").V(vals_141).S("\" dur=\"").V(Call(n4_20, V.Undef, d_142)).S("s\"").S((Truthy(b_143) ? JsStrBuf.Begin().S(" begin=\"").V(Call(n4_20, V.Undef, b_143)).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
pulse_38 = Fn((V _arrowThis153, int _argc145, V d_151, V b_152, V _a149, V _a150, V[] _rest146) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"scale\" values=\"1;1.07;1\" keyTimes=\"0;0.3;1\" calcMode=\"spline\" keySplines=\"0.2 0 0.4 1;0.45 0 0.55 1\" dur=\"").V(d_151).S("s\"").S((Truthy(b_152) ? JsStrBuf.Begin().S(" begin=\"").V(b_152).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 2, "", true);
NOTE_39 = Fn((V _arrowThis161, int _argc154, V c_160, V _a157, V _a158, V _a159, V[] _rest155) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-7L5 -8.6V-1.6\" fill=\"none\" stroke=\"").V(c_160).S("\" stroke-width=\"1\"/><ellipse cx=\"-1.3\" cy=\"0.2\" rx=\"1.6\" ry=\"1.2\" fill=\"").V(c_160).S("\"/><ellipse cx=\"3.7\" cy=\"-1.4\" rx=\"1.6\" ry=\"1.2\" fill=\"").V(c_160).S("\"/>").End()));
}, 1, "", true);
notes_40 = Fn((V _arrowThis173, int _argc162, V o_168, V n_169, V k_170, V seed_171, V[] _rest163) => {
MC[] _mc189 = _mc;
V b0_172 = default;
b0_172 = (_argc162 > 4 ? _rest163[0] : V.Undef);
return InvokeC(Call(rep_18, V.Undef, n_169, Fn((V _arrowThis181, int _argc174, V i_180, V _a177, V _a178, V _a179, V[] _rest175) => {
V R2_182 = default;
double s_183 = 0;
double dx_184 = 0;
double dy_185 = 0;
V b_186 = default;
V c_187 = default;
R2_182 = Call(rng_19, V.Undef, Add(seed_171, i_180));
s_183 = (NumTruthy((ToNum(i_180) % 2D)) ? 1D : (-1D));
dx_184 = ((s_183 * (8D + (ToNum(Call(R2_182, V.Undef)) * 16D))) * ToNum(k_170));
dy_185 = ((-(34D + (ToNum(Call(R2_182, V.Undef)) * 22D))) * ToNum(k_170));
b_186 = Call(n4_20, V.Undef, ((V)((ToNum((b0_172 is var _t188 && Truthy(_t188) ? _t188 : ((V)(0D)))) - (ToNum(i_180) * 0.5)))));
c_187 = GetIdx(Arr(((V)("#3ff0ff")), ((V)("#ff4fb8")), ((V)("#ffe14f"))), (ToNum(i_180) % 3D));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_21, V.Undef, o_168)).S(")\"><animateTransform attributeName=\"transform\" type=\"translate\" values=\"").V(Call(P2_21, V.Undef, o_168)).S(";").V(Call(f1_17, V.Undef, Add(GetI(o_168, 0), ((V)(dx_184))))).S(" ").V(Call(f1_17, V.Undef, Add(GetI(o_168, 1), ((V)(dy_185))))).S("\" dur=\"2.4s\" begin=\"").V(b_186).S("s\" repeatCount=\"indefinite\"/>").V(Call(an_25, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), ((V)(2.4)), b_186)).S("<g transform=\"scale(").V(Call(n4_20, V.Undef, ((V)((ToNum(k_170) * 0.95))))).S(")\">").V(Call(NOTE_39, V.Undef, c_187)).S("</g></g>").End()));
return default;
}, 1, "", true)), "join", ref _mc189[5], ((V)("")));
}, 5, "", true);
tube_41 = Fn((V _arrowThis201, int _argc190, V a_196, V b_197, V w_198, V k_199, V[] _rest191) => {
V d_202 = default;
V c_200 = default;
c_200 = (_argc190 > 4 ? _rest191[0] : V.Undef);
d_202 = ((V)(JsStrBuf.Begin().S("M").V(Call(P2_21, V.Undef, a_196)).S("L").V(Call(P2_21, V.Undef, b_197)).End()));
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_202).S("\" stroke=\"#0a0a0d\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((ToNum(Add(w_198, ((V)(0.6)))) * ToNum(k_199)))))).S("\" stroke-linecap=\"round\"/><path d=\"").V(d_202).S("\" stroke=\"").V((c_200 is var _t203 && Truthy(_t203) ? _t203 : ((V)("#2c2e35")))).S("\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((ToNum(w_198) * ToNum(k_199)))))).S("\" stroke-linecap=\"round\"/><path d=\"").V(d_202).S("\" stroke=\"#9aa1ad\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)(((ToNum(w_198) * 0.28) * ToNum(k_199)))))).S("\" stroke-linecap=\"round\" opacity=\"0.6\" transform=\"translate(").V(Call(f1_17, V.Undef, ((V)((((-0.22) * ToNum(w_198)) * ToNum(k_199)))))).S(" ").V(Call(f1_17, V.Undef, ((V)((((-0.22) * ToNum(w_198)) * ToNum(k_199)))))).S(")\"/>").End()));
return default;
}, 5, "", true);
SetC(N_31, "boom80", Fn((V _arrowThis211, int _argc204, V S_210, V _a207, V _a208, V _a209, V[] _rest205) => {
IC[] _ic279 = _ic;
V play_212 = default;
V BODY_213 = default;
V FAS_214 = default;
double IN_215 = 0;
V D_216 = default;
play_212 = Call(isPlay_33, V.Undef, S_210);
BODY_213 = ((V)("#c9cfd6"));
FAS_214 = ((V)("#1f2127"));
IN_215 = 1.4;
D_216 = Lit(ref _sh[0], _ln[0], ((V)(112D)), ((V)(34D)));
SetC(D_216, "build", Fn((V _arrowThis224, int _argc217, V P_223, V _a220, V _a221, V _a222, V[] _rest218) => {
MC[] _mc239 = _mc;
V o_225 = default;
o_225 = Arr();
InvokeC(Arr(Arr(((V)((-34D))), ((V)((-6D)))), Arr(((V)(34D)), ((V)((-6D)))), Arr(((V)((-34D))), ((V)(6D))), Arr(((V)(34D)), ((V)(6D)))), "forEach", ref _mc239[7], Fn((V _arrowThis237, int _argc226, V _a228, V _a229, V _a230, V _a231, V[] _rest227) => {
MC[] _mc238 = _mc;
V x_234 = default;
V z_236 = default;
{ V _t232 = ListOf(_a228);
{ V _t233 = GetIdx(_t232, 0D);
x_234 = _t233; }
{ V _t235 = GetIdx(_t232, 1D);
z_236 = _t235; }
}
return PushC(o_225, ref _mc238[6], Call(box_12, V.Undef, x_234, ((V)(0D)), z_236, ((V)(6D)), ((V)(2D)), ((V)(4D)), ((V)("#141418")), Call(pt_30, V.Undef, Lit(ref _sh[1], _ln[1], ((V)(0.8))))));
}, 1, "", true));
InvokeC(o_225, "push", ref _mc239[8], Call(box_12, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(84D)), ((V)(46D)), ((V)(20D)), BODY_213, Call(mt_28, V.Undef, Lit(ref _sh[2], _ln[2], ((V)(4D)), ((V)(1D))))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(10.05)), ((V)(80D)), ((V)(42D)), ((V)(0.6)), FAS_214, Call(mt_28, V.Undef, Lit(ref _sh[3], _ln[3], ((V)(2.5))))));
InvokeC(Arr(((V)((-25D))), ((V)(25D))), "forEach", ref _mc239[10], Fn((V _arrowThis247, int _argc240, V x_246, V _a243, V _a244, V _a245, V[] _rest241) => {
MC[] _mc248 = _mc;
return InvokeC(o_225, "push", ref _mc248[9], Call(disc_16, V.Undef, x_246, ((V)(21D)), ((V)(10.7)), ((V)(13.4)), ((V)(1D)), CH_32, Call(mt_28, V.Undef, Lit(ref _sh[4], _ln[4], ((V)(28D)), ((V)(1D))))), Call(disc_16, V.Undef, x_246, ((V)(21D)), ((V)(11.7)), ((V)(12D)), ((V)(0.4)), ((V)("#101115")), Lit(ref _sh[5], _ln[5], ((V)(28D)))), Call(disc_16, V.Undef, x_246, ((V)(40.5)), ((V)(10.7)), ((V)(4.2)), ((V)(0.8)), CH_32, Call(mt_28, V.Undef, Lit(ref _sh[6], _ln[6], ((V)(16D)), ((V)(1D))))));
}, 1, "", true));
InvokeC(o_225, "push", ref _mc239[11], Call(slab_14, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(10.7)), ((V)(22D)), ((V)(22D)), ((V)(0.5)), ((V)("#2a2c33")), Call(mt_28, V.Undef, Lit(ref _sh[7], _ln[7], ((V)(1D))))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(32.6)), ((V)(10.7)), ((V)(22D)), ((V)(9.4)), ((V)(0.5)), ((V)("#0b0d12")), Call(cer_29, V.Undef, Lit(ref _sh[8], _ln[8], ((V)(1D))))));
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis256, int _argc249, V i_255, V _a252, V _a253, V _a254, V[] _rest250) => {
MC[] _mc260 = _mc;
double x_257 = 0;
V dn_258 = default;
x_257 = ((-13.75) + (ToNum(i_255) * 5.5));
dn_258 = (play_212 is var _t259 && !Truthy(_t259) ? _t259 : (SEqN(i_255, 1D) ? V.True : V.False));
PushC(o_225, ref _mc260[12], Call(box_12, V.Undef, ((V)(x_257)), ((V)(48D)), ((V)(4.5)), ((V)(5D)), ((V)((Truthy(dn_258) ? 1D : 2.4))), ((V)(7D)), ((V)((SEqN(i_255, 1D) ? "#3a8f5a" : (SEqN(i_255, 0D) ? "#c93a3a" : "#2a2c33")))), Call(pt_30, V.Undef, Lit(ref _sh[9], _ln[9], ((V)(0.6))))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-24D))), ((V)(24D))), "forEach", ref _mc239[14], Fn((V _arrowThis268, int _argc261, V x_267, V _a264, V _a265, V _a266, V[] _rest262) => {
MC[] _mc269 = _mc;
return InvokeC(o_225, "push", ref _mc269[13], Call(cyl_13, V.Undef, x_267, ((V)(48D)), ((V)((-4.5))), ((V)(3D)), ((V)(2.4)), ((V)("#2a2c33")), Call(mt_28, V.Undef, Lit(ref _sh[10], _ln[10], ((V)(16D))))), Call(cyl_13, V.Undef, x_267, ((V)(50.4)), ((V)((-4.5))), ((V)(2.2)), ((V)(0.8)), CH_32, Call(mt_28, V.Undef, Lit(ref _sh[11], _ln[11], ((V)(14D)), ((V)(1D))))));
}, 1, "", true));
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _mc239[16], Fn((V _arrowThis277, int _argc270, V x_276, V _a273, V _a274, V _a275, V[] _rest271) => {
MC[] _mc278 = _mc;
return PushC(o_225, ref _mc278[15], Call(cyl_13, V.Undef, x_276, ((V)(48D)), ((V)(0D)), ((V)(1.9)), ((V)(8D)), CH_32, Call(mt_28, V.Undef, Lit(ref _sh[12], _ln[12], ((V)(10D)), ((V)(1D))))));
}, 1, "", true));
InvokeC(o_225, "push", ref _mc239[17], Call(solid_11, V.Undef, Lit(ref _sh[13], _ln[13], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(56.4))), ((V)(1.8)), ((V)(1.8)), ((V)(10D)), Arr(Arr(((V)((-35.5))), ((V)(0D))), Arr(((V)(35.5)), ((V)(0D)))), CH_32, ((V)("metal")), ((V)(1D)))), Call(solid_11, V.Undef, Lit(ref _sh[14], _ln[14], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(56.4))), ((V)(2.7)), ((V)(2.7)), ((V)(12D)), Arr(Arr(((V)((-16D))), ((V)(0D))), Arr(((V)(16D)), ((V)(0D)))), ((V)("#1d1e22")), ((V)("metal")))));
InvokeC(o_225, "push", ref _mc239[18], Call(cyl_13, V.Undef, ((V)(38D)), ((V)(48D)), ((V)((-6D))), ((V)(1.7)), ((V)(2.2)), CH_32, Call(mt_28, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(10D)), ((V)(1D))))), Call(slabX_15, V.Undef, ((V)(42.1)), ((V)(8D)), ((V)(5D)), ((V)(0.5)), ((V)(8D)), ((V)(9D)), ((V)("#2a2c33")), Call(mt_28, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(1D))))));
return o_225;
return default;
}, 1, "", true), ref _ic279[13]);
SetC(D_216, "fx", Fn((V _arrowThis287, int _argc280, V c_286, V _a283, V _a284, V _a285, V[] _rest281) => {
MC[] _mc314 = _mc;
IC[] _ic295 = _ic;
V p_288 = default;
V k_289 = default;
JsStrBuf f_290 = null;
V un_291 = default;
JsStrBuf s_292 = null;
V door_293 = default;
V defs_294 = default;
p_288 = GetC(c_286, "p", ref _ic295[14]);
k_289 = GetC(c_286, "k", ref _ic295[15]);
f_290 = new JsStrBuf("");
un_291 = ((V)(""));
s_292 = new JsStrBuf("");
InvokeC(Arr(((V)(15D)), ((V)(65D))), "forEach", ref _mc314[21], Fn((V _arrowThis304, int _argc296, V cx_302, V i_303, V _a300, V _a301, V[] _rest297) => {
MC[] _mc313 = _mc;
s_292.S("<g transform=\"translate(").V(cx_302).S(" 25)\"><g>").V((Truthy(play_212) ? Call(pulse_38, V.Undef, ((V)(0.5)), ((V)(IN_215))) : ((V)("")))).S("<circle r=\"12\" fill=\"#17181d\"/><circle r=\"11.3\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\" stroke-dasharray=\"9 62\" stroke-dashoffset=\"-46\" opacity=\"0.28\"/>").S("<circle r=\"10.4\" fill=\"url(#bxCone)\"/>").V(InvokeC(InvokeC(Arr(((V)(8.6)), ((V)(6.8))), "map", ref _mc313[19], Fn((V _arrowThis312, int _argc305, V r_311, V _a308, V _a309, V _a310, V[] _rest306) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").V(r_311).S("\" fill=\"none\" stroke=\"#2c2e36\" stroke-width=\"0.4\"/>").End()));
}, 1, "", true)), "join", ref _mc313[20], ((V)("")))).S("<path d=\"M-7 -5.6A9 9 0 0 1 2 -8.8\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\" opacity=\"0.18\"/>").S("<circle r=\"3.6\" fill=\"url(#bxCap)\" stroke=\"#2a2c33\" stroke-width=\"0.3\"/><ellipse cx=\"-1.1\" cy=\"-1.3\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.75\"/></g></g>");
s_292.S("<g transform=\"translate(").V(cx_302).S(" 5.5)\"><circle r=\"3.4\" fill=\"#141518\"/><circle r=\"2.6\" fill=\"url(#bxCap)\"/><ellipse cx=\"-0.8\" cy=\"-0.9\" rx=\"0.9\" ry=\"0.55\" fill=\"#ffffff\" opacity=\"0.7\"/></g>");
return default;
}, 2, "", true));
s_292.S("<rect x=\"29.6\" y=\"4.4\" width=\"20.8\" height=\"8.2\" rx=\"0.8\" fill=\"#0b0f1a\"/><text x=\"40\" y=\"7.4\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"1.7\" fill=\"#ffcf7a\" letter-spacing=\"0.25\">88  92  96  100  104  108</text>").V(InvokeC(Call(rep_18, V.Undef, ((V)(21D)), Fn((V _arrowThis322, int _argc315, V i_321, V _a318, V _a319, V _a320, V[] _rest316) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_17, V.Undef, ((V)((31D + (ToNum(i_321) * 0.9)))))).S(" 8.1V").N((NumTruthy((ToNum(i_321) % 5D)) ? 8.6 : 9D)).S("\" stroke=\"#ffcf7a\" stroke-width=\"0.18\"/>").End()));
}, 1, "", true)), "join", ref _mc314[22], ((V)("")))).S("<path d=\"M41.2 5V9.6\" stroke=\"#ff3b3b\" stroke-width=\"0.4\"/>").S("<text x=\"31\" y=\"11.8\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"1.3\" fill=\"").S((Truthy(play_212) ? "#ff5a4a" : "#5a3a3a")).S("\">FM STEREO</text>");
Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis330, int _argc323, V i_329, V _a326, V _a327, V _a328, V[] _rest324) => {
MC[] _mc340 = _mc;
V col_331 = default;
col_331 = ((V)((GtN(i_329, 6D) ? "#ff3b3b" : (GtN(i_329, 4D) ? "#ffd84f" : "#4dff7a"))));
s_292.S("<rect x=\"").V(Call(f1_17, V.Undef, ((V)((38.6 + (ToNum(i_329) * 1.4)))))).S("\" y=\"10.6\" width=\"1\" height=\"1.2\" rx=\"0.2\" fill=\"").V(col_331).S("\" opacity=\"").N((Truthy(play_212) ? 1D : 0.18)).S("\">").S((Truthy(play_212) ? JsStrBuf.Begin().S("<animate attributeName=\"opacity\" values=\"").V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis339, int _argc332, V t_338, V _a335, V _a336, V _a337, V[] _rest333) => {
return ((V)((Ge(((V)((((ToNum(t_338) * 5D) + (ToNum(i_329) * 3D)) % 8D))), i_329) ? 1D : 0.15)));
}, 1, "", true)), "join", ref _mc340[23], ((V)(";")))).S("\" dur=\"0.5s\" calcMode=\"discrete\" repeatCount=\"indefinite\"/>").End() : "")).S("</rect>");
return default;
}, 1, "", true));
s_292.S("<text x=\"40\" y=\"15.2\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"2.3\" fill=\"url(#bxChr)\" letter-spacing=\"0.3\">SQUISH-BOX 2000</text>");
s_292.S("<rect x=\"29.4\" y=\"16.4\" width=\"21.2\" height=\"21.2\" rx=\"0.8\" fill=\"#0d0e12\"/><g clip-path=\"url(#bxWell)\"><g>").V((Truthy(play_212) ? Call(once_36, V.Undef, ((V)("translate")), ((V)("0 -18;0 -18;0 0;0 0")), ((V)("0;0.3;0.62;1")), ((V)(1.4))) : ((V)("")))).S("<rect x=\"30.6\" y=\"19\" width=\"18.8\" height=\"13.2\" rx=\"0.9\" fill=\"#26272e\" stroke=\"#0a0a0d\" stroke-width=\"0.3\"/>").S("<rect x=\"31.6\" y=\"19.8\" width=\"16.8\" height=\"3.8\" rx=\"0.4\" fill=\"#f2ead6\"/><path d=\"M31.6 22.2H48.4\" stroke=\"#e8343c\" stroke-width=\"0.6\"/><text x=\"32.4\" y=\"21.6\" font-family=\"Comic Sans MS, Marker Felt, cursive\" font-weight=\"700\" font-size=\"1.5\" fill=\"#2a2a30\">PARTY MIX</text>").S("<rect x=\"34\" y=\"24.6\" width=\"12\" height=\"5\" rx=\"2.4\" fill=\"#100f14\"/>");
InvokeC(Arr(Arr(((V)(36.6)), ((V)(3D))), Arr(((V)(43.4)), ((V)(2.2)))), "forEach", ref _mc314[25], Fn((V _arrowThis353, int _argc341, V _a343, V i_347, V _a345, V _a346, V[] _rest342) => {
MC[] _mc362 = _mc;
V x_350 = default;
V r_352 = default;
{ V _t348 = ListOf(_a343);
{ V _t349 = GetIdx(_t348, 0D);
x_350 = _t349; }
{ V _t351 = GetIdx(_t348, 1D);
r_352 = _t351; }
}
s_292.S("<circle cx=\"").V(x_350).S("\" cy=\"27.1\" r=\"").V(r_352).S("\" fill=\"#4a3424\"/><g transform=\"translate(").V(x_350).S(" 27.1)\"><g>").V((Truthy(play_212) ? Call(loopT_37, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)((Truthy(i_347) ? 1.4 : 1.9))), ((V)(IN_215))) : ((V)("")))).S("<circle r=\"1.25\" fill=\"#f4f6f8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis361, int _argc354, V j_360, V _a357, V _a358, V _a359, V[] _rest355) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.18\" y=\"-1.25\" width=\"0.36\" height=\"0.5\" fill=\"#26272e\" transform=\"rotate(").N((ToNum(j_360) * 60D)).S(")\"/>").End()));
}, 1, "", true)), "join", ref _mc362[24], ((V)("")))).S("<circle r=\"0.4\" fill=\"#26272e\"/></g></g>");
return default;
}, 2, "", true));
s_292.S("<path d=\"M33 32.2L34 30.6H46L47 32.2Z\" fill=\"#1d1e24\"/></g></g>");
door_293 = ((V)(string.Concat("<rect x=\"29.8\" y=\"16.8\" width=\"20.4\" height=\"20.6\" rx=\"0.8\" fill=\"#9fb4c8\" fill-opacity=\"0.16\" stroke=\"url(#bxChr)\" stroke-width=\"0.6\"/><path d=\"M31 18.2L37 18.2L31 26Z\" fill=\"#ffffff\" opacity=\"0.12\"/><rect x=\"33.4\" y=\"24\" width=\"13.2\" height=\"6.2\" rx=\"0.6\" fill=\"none\" stroke=\"#d5dde2\" stroke-width=\"0.25\" opacity=\"0.6\"/>", "<text x=\"40\" y=\"36.4\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"1.25\" fill=\"#c9cdd2\" letter-spacing=\"0.4\">AUTO REVERSE</text><rect x=\"37.6\" y=\"16.8\" width=\"4.8\" height=\"0.9\" rx=\"0.3\" fill=\"url(#bxChr)\"/>")));
s_292.S("<g transform=\"translate(0 37.4)\"><g>").V((Truthy(play_212) ? Call(once_36, V.Undef, ((V)("scale")), ((V)("1 1;1 0.16;1 0.16;1 1")), ((V)("0;0.26;0.66;1")), ((V)(1.4))) : ((V)("")))).S("<g transform=\"translate(0 -37.4)\">").V(door_293).S("</g></g></g>");
InvokeC(Arr(Arr(((V)(2.2)), ((V)(2.2))), Arr(((V)(77.8)), ((V)(2.2))), Arr(((V)(2.2)), ((V)(39.8))), Arr(((V)(77.8)), ((V)(39.8)))), "forEach", ref _mc314[26], Fn((V _arrowThis374, int _argc363, V _a365, V _a366, V _a367, V _a368, V[] _rest364) => {
V x_371 = default;
V y_373 = default;
{ V _t369 = ListOf(_a365);
{ V _t370 = GetIdx(_t369, 0D);
x_371 = _t370; }
{ V _t372 = GetIdx(_t369, 1D);
y_373 = _t372; }
}
return ((V)(s_292.S("<circle cx=\"").V(x_371).S("\" cy=\"").V(y_373).S("\" r=\"0.55\" fill=\"url(#bxCap)\"/>").Str));
}, 1, "", true));
f_290.S("<g transform=\"").V(Call(plane_22, V.Undef, p_288, ((V)(10.95)), ((V)(46D)), ((V)((-40D))))).S("\">").S(s_292.Str).S("</g>");
{
JsStrBuf t_375 = null;
t_375 = new JsStrBuf("");
InvokeC(Arr(((V)("\u25cf")), ((V)("\u25b6")), ((V)("\u25c0\u25c0")), ((V)("\u25b6\u25b6")), ((V)("\u25a0")), ((V)("\u23cf"))), "forEach", ref _mc314[27], Fn((V _arrowThis384, int _argc376, V g2_382, V i_383, V _a380, V _a381, V[] _rest377) => {
return ((V)(t_375.S("<text x=\"").V(Call(f1_17, V.Undef, ((V)((26.25 + (ToNum(i_383) * 5.5)))))).S("\" y=\"0.9\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"1.7\" fill=\"#f4f6f8\">").V(g2_382).S("</text>").Str));
}, 2, "", true));
f_290.S("<g transform=\"").V(Call(planeH_24, V.Undef, p_288, ((V)((Truthy(play_212) ? 49.1 : 50.5))), ((V)((-40D))), ((V)(4.5)))).S("\">").S(t_375.Str).S("</g>");
}
{
V a_385 = default;
V b_386 = default;
V cc_387 = default;
V d_388 = default;
a_385 = Call(p_288, V.Undef, ((V)(38D)), ((V)(50.2)), ((V)((-6D))));
b_386 = Call(p_288, V.Undef, ((V)(45D)), ((V)(68D)), ((V)((-9D))));
cc_387 = Call(p_288, V.Undef, ((V)(51D)), ((V)(84D)), ((V)((-11.5))));
d_388 = Call(p_288, V.Undef, ((V)(56D)), ((V)(98D)), ((V)((-13.5))));
f_290.S("<path d=\"M").V(Call(P2_21, V.Undef, a_385)).S("L").V(Call(P2_21, V.Undef, b_386)).S("\" stroke=\"#6a6f7a\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((1.5 * ToNum(k_289)))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_21, V.Undef, a_385)).S("L").V(Call(P2_21, V.Undef, b_386)).S("\" stroke=\"").V(CH_32).S("\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((1.1 * ToNum(k_289)))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(P2_21, V.Undef, b_386)).S("L").V(Call(P2_21, V.Undef, cc_387)).S("\" stroke=\"").V(CH_32).S("\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((0.8 * ToNum(k_289)))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_21, V.Undef, cc_387)).S("L").V(Call(P2_21, V.Undef, d_388)).S("\" stroke=\"").V(CH_32).S("\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((0.55 * ToNum(k_289)))))).S("\" stroke-linecap=\"round\"/><circle cx=\"").V(Call(f1_17, V.Undef, GetI(d_388, 0))).S("\" cy=\"").V(Call(f1_17, V.Undef, GetI(d_388, 1))).S("\" r=\"").V(Call(f1_17, V.Undef, ((V)((1D * ToNum(k_289)))))).S("\" fill=\"url(#bxCap)\"/>");
}
{
V j0_389 = default;
V j1_390 = default;
V j2_391 = default;
V fl_392 = default;
V mid_393 = default;
JsStrBuf cl_394 = null;
j0_389 = Call(p_288, V.Undef, ((V)(42.4)), ((V)(12D)), ((V)(7D)));
j1_390 = Call(p_288, V.Undef, ((V)(45.2)), ((V)(12D)), ((V)(7D)));
j2_391 = Call(p_288, V.Undef, ((V)(49.4)), ((V)(12D)), ((V)(7D)));
fl_392 = Call(p_288, V.Undef, ((V)(55.6)), ((V)(0.6)), ((V)(9D)));
mid_393 = Call(p_288, V.Undef, ((V)(53D)), ((V)(6D)), ((V)(8D)));
f_290.S("<path d=\"M").V(Call(P2_21, V.Undef, j2_391)).S("Q").V(Call(P2_21, V.Undef, mid_393)).S(" ").V(Call(P2_21, V.Undef, fl_392)).S("\" fill=\"none\" stroke=\"#141418\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((1.3 * ToNum(k_289)))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_21, V.Undef, j2_391)).S("Q").V(Call(P2_21, V.Undef, mid_393)).S(" ").V(Call(P2_21, V.Undef, fl_392)).S("\" fill=\"none\" stroke=\"#5a5f6a\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((0.35 * ToNum(k_289)))))).S("\" stroke-linecap=\"round\" transform=\"translate(").V(Call(f1_17, V.Undef, ((V)(((-0.3) * ToNum(k_289)))))).S(" ").V(Call(f1_17, V.Undef, ((V)(((-0.3) * ToNum(k_289)))))).S(")\"/>").S("<path d=\"M").V(Call(P2_21, V.Undef, j0_389)).S("L").V(Call(P2_21, V.Undef, j1_390)).S("\" stroke=\"url(#bxCapL)\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((1.3 * ToNum(k_289)))))).S("\" stroke-linecap=\"butt\"/><path d=\"M").V(Call(P2_21, V.Undef, j1_390)).S("L").V(Call(P2_21, V.Undef, j2_391)).S("\" stroke=\"#1d1e22\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((2.3 * ToNum(k_289)))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_21, V.Undef, j1_390)).S("L").V(Call(P2_21, V.Undef, j2_391)).S("\" stroke=\"#4a4d58\" stroke-width=\"").V(Call(f1_17, V.Undef, ((V)((0.5 * ToNum(k_289)))))).S("\" stroke-linecap=\"round\" transform=\"translate(0 ").V(Call(f1_17, V.Undef, ((V)(((-0.6) * ToNum(k_289)))))).S(")\"/>");
cl_394 = new JsStrBuf("");
InvokeC(Arr(((V)(7.6)), ((V)(5.9)), ((V)(4.2))), "forEach", ref _mc314[28], Fn((V _arrowThis402, int _argc395, V r_401, V _a398, V _a399, V _a400, V[] _rest396) => {
return ((V)(cl_394.S("<circle r=\"").V(r_401).S("\" fill=\"none\" stroke=\"#141418\" stroke-width=\"1.1\"/><circle r=\"").V(r_401).S("\" fill=\"none\" stroke=\"#6a6f7c\" stroke-width=\"0.32\" stroke-dasharray=\"").V(Call(f1_17, V.Undef, ((V)((ToNum(r_401) * 1.6))))).S(" ").V(Call(f1_17, V.Undef, ((V)((ToNum(r_401) * 4.7))))).S("\" stroke-dashoffset=\"").V(Call(f1_17, V.Undef, ((V)((ToNum(r_401) * 3.2))))).S("\"/>").Str));
}, 1, "", true));
cl_394.S("<rect x=\"-1.4\" y=\"3.4\" width=\"2.8\" height=\"5\" rx=\"0.5\" fill=\"#e8343c\" stroke=\"#8a1a24\" stroke-width=\"0.3\"/><path d=\"M-1.4 5.9H1.4\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"0.5\"/><path d=\"M-2.6 -2.2L-0.8 -0.6\" stroke=\"url(#bxCapL)\" stroke-width=\"1.1\"/><path d=\"M-4 -3.4L-2.6 -2.2\" stroke=\"#1d1e22\" stroke-width=\"1.9\"/>");
f_290.S("<g transform=\"").V(Call(planeH_24, V.Undef, p_288, ((V)(0.6)), ((V)(62.6)), ((V)(9D)))).S("\">").S(cl_394.Str).S("</g>");
}
if (Truthy(play_212)) {
InvokeC(Arr(((V)((-25D))), ((V)(25D))), "forEach", ref _mc314[30], Fn((V _arrowThis411, int _argc403, V x_409, V i_410, V _a407, V _a408, V[] _rest404) => {
MC[] _mc420 = _mc;
f_290.S("<g transform=\"").V(Call(plane_22, V.Undef, p_288, ((V)(11.4)), ((V)(21D)), x_409)).S("\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis419, int _argc412, V j_418, V _a415, V _a416, V _a417, V[] _rest413) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"13\" fill=\"none\" stroke=\"").S((Truthy(i_410) ? "#ff4fb8" : "#3ff0ff")).S("\" stroke-width=\"0.8\" opacity=\"0\">").S("<animate attributeName=\"r\" values=\"13;26\" dur=\"1s\" begin=\"").V(Call(n4_20, V.Undef, ((V)((IN_215 + (ToNum(j_418) * 0.5)))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.75;0\" dur=\"1s\" begin=\"").V(Call(n4_20, V.Undef, ((V)((IN_215 + (ToNum(j_418) * 0.5)))))).S("s\" repeatCount=\"indefinite\"/></circle>").End()));
}, 1, "", true)), "join", ref _mc420[29], ((V)("")))).S("</g>");
return default;
}, 2, "", true));
f_290.V(Call(notes_40, V.Undef, Call(p_288, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(6D))), ((V)(5D)), k_289, ((V)("bx")), ((V)(IN_215))));
}
defs_294 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Call(G_34, V.Undef, ((V)("bxCone")), Arr(Arr(((V)(0D)), ((V)("#4a4d58"))), Arr(((V)(0.55)), ((V)("#1f2027"))), Arr(((V)(1D)), ((V)("#0a0a0d")))), ((V)("cx=\"38%\" cy=\"34%\" r=\"70%\""))), Call(G_34, V.Undef, ((V)("bxCap")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.45)), ((V)("#c9cfd6"))), Arr(((V)(1D)), ((V)("#4a4f58")))))), Call(L_35, V.Undef, ((V)("bxCapL")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.5)), ((V)("#c9cfd6"))), Arr(((V)(1D)), ((V)("#6a6f7a")))))), Call(L_35, V.Undef, ((V)("bxChr")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.45)), ((V)("#c9cfd6"))), Arr(((V)(0.55)), ((V)("#8a919c"))), Arr(((V)(1D)), ((V)("#e8edf2"))))))).S("<clipPath id=\"bxWell\"><rect x=\"29.4\" y=\"16.4\" width=\"21.2\" height=\"21.2\"/></clipPath>").End()));
return Lit(ref _sh[17], _ln[17], defs_294, un_291, ((V)(f_290.Str)), Call(bbOf_27, V.Undef, InvokeC(Arr(Call(p_288, V.Undef, ((V)((-44D))), ((V)(0D)), ((V)(12D))), Call(p_288, V.Undef, ((V)(44D)), ((V)(0D)), ((V)(12D))), Call(p_288, V.Undef, ((V)((-44D))), ((V)(60D)), ((V)((-11D)))), Call(p_288, V.Undef, ((V)(44D)), ((V)(60D)), ((V)((-11D)))), Call(p_288, V.Undef, ((V)(58D)), ((V)(100D)), ((V)((-14D)))), Call(p_288, V.Undef, ((V)(72D)), ((V)(0D)), ((V)(18D))), Call(p_288, V.Undef, ((V)(72D)), ((V)(0D)), ((V)(0D))), Call(p_288, V.Undef, ((V)(56D)), ((V)(0D)), ((V)((-2D))))), "concat", ref _mc314[31], (Truthy(play_212) ? Arr(Call(p_288, V.Undef, ((V)((-30D))), ((V)(112D)), ((V)(6D))), Call(p_288, V.Undef, ((V)(30D)), ((V)(112D)), ((V)(6D))), Call(p_288, V.Undef, ((V)((-52D))), ((V)(21D)), ((V)(12D))), Call(p_288, V.Undef, ((V)(52D)), ((V)(21D)), ((V)(12D)))) : Arr())), ((V)(3D))));
return default;
}, 1, "", true), ref _ic279[16]);
return D_216;
return default;
}, 1, "", true), ref _ic43[17]);
SetC(N_31, "paPro", Fn((V _arrowThis428, int _argc421, V S_427, V _a424, V _a425, V _a426, V[] _rest422) => {
MC[] _mc442 = _mc;
IC[] _ic468 = _ic;
V play_429 = default;
double HUB_430 = 0;
V FEET_431 = default;
V KN_432 = default;
V D_433 = default;
play_429 = Call(isPlay_33, V.Undef, S_427);
HUB_430 = 33D;
FEET_431 = InvokeC(Arr(((V)(90D)), ((V)(210D)), ((V)(330D))), "map", ref _mc442[32], FnTup((V _arrowThis441, int _argc434, V a_440, V _a437, V _a438, V _a439, V[] _rest435) => {
return new Tup(((V)((24D * FdLibm.Cos(((ToNum(a_440) * System.Math.PI) / 180D))))), ((V)(0D)), ((V)((24D * FdLibm.Sin(((ToNum(a_440) * System.Math.PI) / 180D))))));
}, 1, "", true));
KN_432 = Arr(Arr(((V)((-8D))), ((V)(136D)), ((V)(2.3)), ((V)("VOL")), ((V)((Truthy(play_429) ? 70D : (-60D))))), Arr(((V)((-1.5))), ((V)(136D)), ((V)(2.3)), ((V)("GAIN")), ((V)(20D))), Arr(((V)(5D)), ((V)(136D)), ((V)(2.3)), ((V)("MIC")), ((V)((-30D)))), Arr(((V)((-8D))), ((V)(126.6)), ((V)(1.6)), ((V)("HI")), ((V)(0D))), Arr(((V)((-3.2))), ((V)(126.6)), ((V)(1.6)), ((V)("MID")), ((V)(10D))), Arr(((V)(1.6)), ((V)(126.6)), ((V)(1.6)), ((V)("LO")), ((V)(35D))));
D_433 = Lit(ref _sh[18], _ln[18], ((V)(56D)), ((V)(54D)));
SetC(D_433, "build", Fn((V _arrowThis450, int _argc443, V P_449, V _a446, V _a447, V _a448, V[] _rest444) => {
MC[] _mc452 = _mc;
V o_451 = default;
o_451 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(1.9)), ((V)(60D)), ((V)("#23252b")), Call(mt_28, V.Undef, Lit(ref _sh[19], _ln[19], ((V)(12D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(3.4)), ((V)(6D)), ((V)("#1a1b20")), Call(mt_28, V.Undef, Lit(ref _sh[20], _ln[20], ((V)(14D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(0D)), ((V)(2.6)), ((V)(2.4)), ((V)("#1a1b20")), Call(mt_28, V.Undef, Lit(ref _sh[21], _ln[21], ((V)(12D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(68D)), ((V)(0D)), ((V)(2.8)), ((V)(4D)), ((V)("#1a1b20")), Call(mt_28, V.Undef, Lit(ref _sh[22], _ln[22], ((V)(14D))))), Call(box_12, V.Undef, ((V)(4.2)), ((V)(69D)), ((V)(0D)), ((V)(3.4)), ((V)(1.8)), ((V)(1.8)), ((V)("#2a2c33")), Call(mt_28, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(0.6))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(72D)), ((V)(0D)), ((V)(1.4)), ((V)(22D)), CH_32, Call(mt_28, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(10D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(94D)), ((V)(0D)), ((V)(3.2)), ((V)(3D)), ((V)("#1a1b20")), Call(mt_28, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(14D))))));
InvokeC(o_451, "push", ref _mc452[33], Call(box_12, V.Undef, ((V)(0D)), ((V)(97D)), ((V)(0D)), ((V)(36D)), ((V)(56D)), ((V)(30D)), ((V)("#1b1c21")), Call(pt_30, V.Undef, Lit(ref _sh[26], _ln[26], ((V)(4D))))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(99.5)), ((V)(15.15)), ((V)(33D)), ((V)(51D)), ((V)(0.7)), ((V)("#2c2e35")), Call(mt_28, V.Undef, Lit(ref _sh[27], _ln[27], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(153D)), ((V)((-3D))), ((V)(18D)), ((V)(2.6)), ((V)(7D)), ((V)("#26272d")), Call(pt_30, V.Undef, Lit(ref _sh[28], _ln[28], ((V)(1.2))))), Call(slabX_15, V.Undef, ((V)(18.2)), ((V)(106D)), ((V)((-1D))), ((V)(0.6)), ((V)(38D)), ((V)(24D)), ((V)("#2a2c33")), Call(mt_28, V.Undef, Lit(ref _sh[29], _ln[29], ((V)(1.6))))));
InvokeC(KN_432, "forEach", ref _mc452[35], Fn((V _arrowThis466, int _argc453, V _a455, V _a456, V _a457, V _a458, V[] _rest454) => {
MC[] _mc467 = _mc;
V z_461 = default;
V y_463 = default;
V r_465 = default;
{ V _t459 = ListOf(_a455);
{ V _t460 = GetIdx(_t459, 0D);
z_461 = _t460; }
{ V _t462 = GetIdx(_t459, 1D);
y_463 = _t462; }
{ V _t464 = GetIdx(_t459, 2D);
r_465 = _t464; }
}
return PushC(o_451, ref _mc467[34], Call(solid_11, V.Undef, Lit(ref _sh[30], _ln[30], ((V)("x")), ((V)("el")), Arr(z_461, y_463), r_465, r_465, ((V)(14D)), Arr(Arr(((V)(18.5)), ((V)(0D))), Arr(Add(((V)(18.5)), r_465), ((V)(0D)), ((V)(0.9)))), ((V)("#16171c")), ((V)("metal")), ((V)(1D)))));
}, 1, "", true));
PushC(o_451, ref _mc452[36], Call(slabX_15, V.Undef, ((V)(18.6)), ((V)(108.4)), ((V)(6.4)), ((V)(0.8)), ((V)(3.4)), ((V)(2.2)), ((V)("#16171c")), Call(mt_28, V.Undef, Lit(ref _sh[31], _ln[31], ((V)(0.4))))));
return o_451;
return default;
}, 1, "", true), ref _ic468[18]);
SetC(D_433, "fx", Fn((V _arrowThis476, int _argc469, V c_475, V _a472, V _a473, V _a474, V[] _rest470) => {
MC[] _mc497 = _mc;
IC[] _ic486 = _ic;
V p_477 = default;
V k_478 = default;
JsStrBuf f_479 = null;
JsStrBuf bk_480 = null;
JsStrBuf un_481 = null;
V hub_482 = default;
V legs_483 = default;
V g_484 = default;
V defs_485 = default;
p_477 = GetC(c_475, "p", ref _ic486[19]);
k_478 = GetC(c_475, "k", ref _ic486[20]);
f_479 = new JsStrBuf("");
bk_480 = new JsStrBuf("");
un_481 = JsStrBuf.Local("");
hub_482 = Call(p_477, V.Undef, ((V)(0D)), ((V)(HUB_430)), ((V)(0D)));
legs_483 = InvokeC(FEET_431, "map", ref _mc497[37], Fn((V _arrowThis494, int _argc487, V q_493, V _a490, V _a491, V _a492, V[] _rest488) => {
V ft_495 = default;
V br_496 = default;
ft_495 = CallSpread1(p_477, V.Undef, q_493);
br_496 = Call(p_477, V.Undef, ((V)((ToNum(GetI(q_493, 0)) * 0.55))), ((V)(14.9)), ((V)((ToNum(GetI(q_493, 2)) * 0.55))));
return Lit(ref _sh[32], _ln[32], (GtN(GetI(q_493, 2), 0D) ? V.True : V.False), ((V)(JsStrBuf.Begin().V(Add(Call(tube_41, V.Undef, hub_482, ft_495, ((V)(1.7)), k_478), Call(tube_41, V.Undef, Call(p_477, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D))), br_496, ((V)(1D)), k_478))).S("<ellipse cx=\"").V(Call(f1_17, V.Undef, GetI(ft_495, 0))).S("\" cy=\"").V(Call(f1_17, V.Undef, Add(GetI(ft_495, 1), ((V)((0.4 * ToNum(k_478))))))).S("\" rx=\"").V(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_478)))))).S("\" ry=\"").V(Call(f1_17, V.Undef, ((V)((1.2 * ToNum(k_478)))))).S("\" fill=\"#0c0c0f\"/>").End())));
return default;
}, 1, "", true));
InvokeC(legs_483, "forEach", ref _mc497[38], Fn((V _arrowThis505, int _argc498, V l_504, V _a501, V _a502, V _a503, V[] _rest499) => {
IC[] _ic506 = _ic;
if (Truthy(GetC(l_504, "front", ref _ic506[21]))) {
f_479.V(GetC(l_504, "s", ref _ic506[22]));
} else {
bk_480.V(GetC(l_504, "s", ref _ic506[23]));
}
return default;
}, 1, "", true));
g_484 = ((V)(JsStrBuf.Begin().S("<rect x=\"0.4\" y=\"0.4\" width=\"32.2\" height=\"50.2\" rx=\"2.4\" fill=\"#26282e\"/><path d=\"M6 4.6H27L21.4 15.4H11.6Z\" fill=\"#121317\" stroke=\"#34363e\" stroke-width=\"0.4\"/><ellipse cx=\"16.5\" cy=\"7.6\" rx=\"2.4\" ry=\"1.4\" fill=\"#0a0a0d\"/>").S("<g transform=\"translate(16.5 34)\"><g>").V((Truthy(play_429) ? Call(pulse_38, V.Undef, ((V)(0.5))) : ((V)("")))).S("<circle r=\"13\" fill=\"#141519\"/><circle r=\"12.2\" fill=\"none\" stroke=\"#3a3c44\" stroke-width=\"0.6\"/><circle r=\"9.6\" fill=\"url(#paCone)\"/><circle r=\"3.4\" fill=\"#2a2c33\"/></g></g>").S("<rect x=\"0.4\" y=\"0.4\" width=\"32.2\" height=\"50.2\" rx=\"2.4\" fill=\"url(#paHole)\"/><rect x=\"0.4\" y=\"0.4\" width=\"32.2\" height=\"50.2\" rx=\"2.4\" fill=\"url(#paGl)\"/><rect x=\"0.4\" y=\"0.4\" width=\"32.2\" height=\"50.2\" rx=\"2.4\" fill=\"none\" stroke=\"#4a4d58\" stroke-width=\"0.5\"/>").S("<rect x=\"21.4\" y=\"45.6\" width=\"9.6\" height=\"3.2\" rx=\"0.6\" fill=\"url(#paChr)\"/><text x=\"26.2\" y=\"47.9\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-size=\"1.7\" fill=\"#1d1e22\" letter-spacing=\"0.2\">SQUISH</text>").S("<circle cx=\"4.2\" cy=\"47.3\" r=\"2.2\" fill=\"#4dff7a\" opacity=\"0.55\" filter=\"url(#paB)\"/><circle cx=\"4.2\" cy=\"47.3\" r=\"0.85\" fill=\"#c8ffd6\" stroke=\"#2a9a4a\" stroke-width=\"0.25\"/>").End()));
f_479.S("<g transform=\"").V(Call(plane_22, V.Undef, p_477, ((V)(15.95)), ((V)(150.5)), ((V)((-16.5))))).S("\">").V(g_484).S("</g>");
f_479.S("<g transform=\"").V(Call(planeX_23, V.Undef, p_477, ((V)(18.55)), ((V)(142.4)), ((V)((-12D))))).S("\"><text x=\"0\" y=\"0\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"1.4\" fill=\"#c9cdd2\" letter-spacing=\"0.3\">ACTIVE 2-WAY \u00b7 400W</text></g>");
InvokeC(Arr(Arr(((V)((-7D))), ((V)(117D))), Arr(((V)(0.5)), ((V)(117D)))), "forEach", ref _mc497[40], Fn((V _arrowThis518, int _argc507, V _a509, V _a510, V _a511, V _a512, V[] _rest508) => {
MC[] _mc527 = _mc;
V z_515 = default;
V y_517 = default;
{ V _t513 = ListOf(_a509);
{ V _t514 = GetIdx(_t513, 0D);
z_515 = _t514; }
{ V _t516 = GetIdx(_t513, 1D);
y_517 = _t516; }
}
return ((V)(f_479.S("<g transform=\"").V(Call(planeX_23, V.Undef, p_477, ((V)(18.55)), y_517, z_515)).S("\"><circle r=\"2.7\" fill=\"#0c0c10\" stroke=\"#9aa1ad\" stroke-width=\"0.35\"/><circle r=\"1.6\" fill=\"#1d1e24\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis526, int _argc519, V i_525, V _a522, V _a523, V _a524, V[] _rest520) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_17, V.Undef, ((V)((FdLibm.Cos(((ToNum(i_525) * 2.1) - 1.6)) * 0.95))))).S("\" cy=\"").V(Call(f1_17, V.Undef, ((V)((FdLibm.Sin(((ToNum(i_525) * 2.1) - 1.6)) * 0.95))))).S("\" r=\"0.3\" fill=\"#9aa1ad\"/>").End()));
}, 1, "", true)), "join", ref _mc527[39], ((V)("")))).S("</g>").Str));
}, 1, "", true));
f_479.S("<g transform=\"").V(Call(planeX_23, V.Undef, p_477, ((V)(19.45)), ((V)(111.8)), ((V)(6.4)))).S("\"><text x=\"0\" y=\"2.8\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"1\" fill=\"#c9cdd2\">I</text><rect x=\"-1\" y=\"0.2\" width=\"2\" height=\"1.4\" fill=\"#e8343c\" opacity=\"0.85\"/></g>");
InvokeC(KN_432, "forEach", ref _mc497[42], Fn((V _arrowThis546, int _argc528, V _a530, V i_534, V _a532, V _a533, V[] _rest529) => {
MC[] _mc560 = _mc;
V t_547 = default;
V cap_548 = default;
V z_537 = default;
V y_539 = default;
V r_541 = default;
V lab_543 = default;
V ang_545 = default;
{ V _t535 = ListOf(_a530);
{ V _t536 = GetIdx(_t535, 0D);
z_537 = _t536; }
{ V _t538 = GetIdx(_t535, 1D);
y_539 = _t538; }
{ V _t540 = GetIdx(_t535, 2D);
r_541 = _t540; }
{ V _t542 = GetIdx(_t535, 3D);
lab_543 = _t542; }
{ V _t544 = GetIdx(_t535, 4D);
ang_545 = _t544; }
}
t_547 = InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis556, int _argc549, V j_555, V _a552, V _a553, V _a554, V[] _rest550) => {
double q_557 = 0;
double s0_558 = 0;
double c0_559 = 0;
q_557 = ((((-135D) + (ToNum(j_555) * 45D)) * System.Math.PI) / 180D);
s0_558 = FdLibm.Sin(q_557);
c0_559 = (-FdLibm.Cos(q_557));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_17, V.Undef, ((V)((s0_558 * ToNum(Add(r_541, ((V)(0.6))))))))).S(" ").V(Call(f1_17, V.Undef, ((V)((c0_559 * ToNum(Add(r_541, ((V)(0.6))))))))).S("L").V(Call(f1_17, V.Undef, ((V)((s0_558 * ToNum(Add(r_541, ((V)(1.2))))))))).S(" ").V(Call(f1_17, V.Undef, ((V)((c0_559 * ToNum(Add(r_541, ((V)(1.2))))))))).S("\" stroke=\"#c9cdd2\" stroke-width=\"0.25\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc560[41], ((V)("")));
t_547 = ((V)(JsStrBuf.Begin().V(t_547).S("<text x=\"0\" y=\"").V(Call(f1_17, V.Undef, Add(r_541, ((V)(2.6))))).S("\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"1.15\" fill=\"#c9cdd2\">").V(lab_543).S("</text>").End()));
f_479.S("<g transform=\"").V(Call(planeX_23, V.Undef, p_477, ((V)(18.55)), y_539, z_537)).S("\">").V(t_547).S("</g>");
cap_548 = ((V)(JsStrBuf.Begin().S("<circle r=\"").V(Call(f1_17, V.Undef, ((V)((ToNum(r_541) * 0.86))))).S("\" fill=\"url(#paKnob)\"/><g transform=\"rotate(").V((Truthy(((SEqN(i_534, 0D) ? V.True : V.False) is var _t561 && !Truthy(_t561) ? _t561 : play_429)) ? ((V)((-60D))) : ang_545)).S(")\">").V((Truthy(((SEqN(i_534, 0D) ? V.True : V.False) is var _t562 && !Truthy(_t562) ? _t562 : play_429)) ? Call(once_36, V.Undef, ((V)("rotate")), ((V)("-60;-60;70")), ((V)("0;0.35;1")), ((V)(0.9))) : ((V)("")))).S("<path d=\"M0 ").V(Call(f1_17, V.Undef, ((V)(((-ToNum(r_541)) * 0.25))))).S("V").V(Call(f1_17, V.Undef, ((V)(((-ToNum(r_541)) * 0.82))))).S("\" stroke=\"#f4f6f8\" stroke-width=\"0.45\" stroke-linecap=\"round\"/></g>").End()));
f_479.S("<g transform=\"").V(Call(planeX_23, V.Undef, p_477, Add(Add(((V)(18.5)), r_541), ((V)(0.05))), y_539, z_537)).S("\">").V(cap_548).S("</g>");
return default;
}, 2, "", true));
InvokeC(Arr(Arr(((V)(137D)), ((V)("#4dff7a")), ((V)("PWR")), ((V)(1D))), Arr(((V)(132.4)), ((V)("#3ff0ff")), ((V)("SIG")), ((V)(0D))), Arr(((V)(127.8)), ((V)("#ff3b3b")), ((V)("LIM")), ((V)(0D)))), "forEach", ref _mc497[43], Fn((V _arrowThis579, int _argc563, V _a565, V i_569, V _a567, V _a568, V[] _rest564) => {
V lit_580 = default;
V y_572 = default;
V col_574 = default;
V lab_576 = default;
V on_578 = default;
{ V _t570 = ListOf(_a565);
{ V _t571 = GetIdx(_t570, 0D);
y_572 = _t571; }
{ V _t573 = GetIdx(_t570, 1D);
col_574 = _t573; }
{ V _t575 = GetIdx(_t570, 2D);
lab_576 = _t575; }
{ V _t577 = GetIdx(_t570, 3D);
on_578 = _t577; }
}
lit_580 = ((V)((Truthy(on_578) ? "" : (Truthy(play_429) ? JsStrBuf.Begin().S("<animate attributeName=\"opacity\" values=\"").S((SEqN(i_569, 1D) ? "1;0.25;1;0.6;1;0.2" : "0.12;0.12;0.12;1;0.12;0.12;0.12;0.12")).S("\" dur=\"").N((SEqN(i_569, 1D) ? 0.5 : 2D)).S("s\" calcMode=\"discrete\" repeatCount=\"indefinite\"/>").End() : ""))));
f_479.S("<g transform=\"").V(Call(planeX_23, V.Undef, p_477, ((V)(18.6)), y_572, ((V)(9D)))).S("\"><circle r=\"1.9\" fill=\"").V(col_574).S("\" filter=\"url(#paB)\" opacity=\"").N((Truthy((on_578 is var _t581 && Truthy(_t581) ? _t581 : play_429)) ? 0.6 : 0D)).S("\">").V(lit_580).S("</circle><circle r=\"0.75\" fill=\"").V(col_574).S("\" opacity=\"").N((Truthy((on_578 is var _t582 && Truthy(_t582) ? _t582 : play_429)) ? 1D : 0.22)).S("\" stroke=\"#000000\" stroke-width=\"0.2\">").V(lit_580).S("</circle><text x=\"-2.2\" y=\"0.45\" text-anchor=\"end\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"1.05\" fill=\"#c9cdd2\">").V(lab_576).S("</text></g>");
return default;
}, 2, "", true));
if (Truthy(play_429)) {
Tup fl_583 = default;
f_479.S("<g transform=\"").V(Call(plane_22, V.Undef, p_477, ((V)(16.4)), ((V)(116.5)), ((V)(0D)))).S("\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis591, int _argc584, V j_590, V _a587, V _a588, V _a589, V[] _rest585) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"15\" ry=\"15\" fill=\"none\" stroke=\"").V(GetK(Arr(((V)("#3ff0ff")), ((V)("#ff4fb8")), ((V)("#ffe14f"))), j_590)).S("\" stroke-width=\"0.9\" opacity=\"0\"><animate attributeName=\"rx\" values=\"15;34\" dur=\"1.5s\" begin=\"").V(Call(n4_20, V.Undef, ((V)(((-ToNum(j_590)) * 0.5))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"15;34\" dur=\"1.5s\" begin=\"").V(Call(n4_20, V.Undef, ((V)(((-ToNum(j_590)) * 0.5))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"1.5s\" begin=\"").V(Call(n4_20, V.Undef, ((V)(((-ToNum(j_590)) * 0.5))))).S("s\" repeatCount=\"indefinite\"/></ellipse>").End()));
}, 1, "", true)), "join", ref _mc497[44], ((V)("")))).S("</g>");
f_479.V(Call(notes_40, V.Undef, Call(p_477, V.Undef, ((V)(0D)), ((V)(156D)), ((V)(8D))), ((V)(4D)), k_478, ((V)("pa")), ((V)(0D))));
fl_583 = CallT(p_477, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_481.S("<ellipse cx=\"").V(Call(f1_17, V.Undef, fl_583.Get(0))).S("\" cy=\"").V(Call(f1_17, V.Undef, fl_583.Get(1))).S("\" rx=\"").V(Call(f1_17, V.Undef, ((V)((40D * ToNum(k_478)))))).S("\" ry=\"").V(Call(f1_17, V.Undef, ((V)((((40D * ToNum(k_478)) * ToNum(GetC(X_9, "SA", ref _ic486[24]))) * 0.6))))).S("\" fill=\"#3ff0ff\" opacity=\"0.18\" filter=\"url(#paB)\"/>");
}
defs_485 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Call(BLUR_26, V.Undef, ((V)("paB")), ((V)(1.1))), Call(G_34, V.Undef, ((V)("paCone")), Arr(Arr(((V)(0D)), ((V)("#3a3c46"))), Arr(((V)(0.6)), ((V)("#16171c"))), Arr(((V)(1D)), ((V)("#0a0a0d")))))), Call(G_34, V.Undef, ((V)("paKnob")), Arr(Arr(((V)(0D)), ((V)("#6a6e7a"))), Arr(((V)(0.5)), ((V)("#26272e"))), Arr(((V)(1D)), ((V)("#0c0c10")))))), Call(L_35, V.Undef, ((V)("paChr")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.45)), ((V)("#c9cfd6"))), Arr(((V)(0.55)), ((V)("#8a919c"))), Arr(((V)(1D)), ((V)("#e8edf2")))))), Call(L_35, V.Undef, ((V)("paGl")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.12))), Arr(((V)(0.35)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.2))))))).S("<pattern id=\"paHole\" width=\"1.5\" height=\"1.3\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.4\" cy=\"0.35\" r=\"0.42\" fill=\"#0b0c10\" opacity=\"0.85\"/><circle cx=\"1.15\" cy=\"1\" r=\"0.42\" fill=\"#0b0c10\" opacity=\"0.85\"/><circle cx=\"0.25\" cy=\"0.2\" r=\"0.16\" fill=\"#ffffff\" opacity=\"0.08\"/></pattern>").End()));
return Lit(ref _sh[33], _ln[33], defs_485, ((V)(un_481.Str)), ((V)(bk_480.Str)), ((V)(f_479.Str)), Call(bbOf_27, V.Undef, InvokeC(InvokeC(FEET_431, "map", ref _mc497[45], Fn((V _arrowThis599, int _argc592, V q_598, V _a595, V _a596, V _a597, V[] _rest593) => {
return Call(p_477, V.Undef, ((V)((ToNum(GetI(q_598, 0)) * 1.12))), ((V)(0D)), ((V)((ToNum(GetI(q_598, 2)) * 1.12))));
}, 1, "", true)), "concat", ref _mc497[46], Arr(Call(p_477, V.Undef, ((V)((-19D))), ((V)(156D)), ((V)((-16D)))), Call(p_477, V.Undef, ((V)(19D)), ((V)(156D)), ((V)((-16D)))), Call(p_477, V.Undef, ((V)((-19D))), ((V)(97D)), ((V)(16D))), Call(p_477, V.Undef, ((V)(23D)), ((V)(140D)), ((V)(14D)))), (Truthy(play_429) ? Arr(Call(p_477, V.Undef, ((V)((-34D))), ((V)(200D)), ((V)(8D))), Call(p_477, V.Undef, ((V)(34D)), ((V)(200D)), ((V)(8D))), Call(p_477, V.Undef, ((V)((-36D))), ((V)(116D)), ((V)(16D))), Call(p_477, V.Undef, ((V)(36D)), ((V)(116D)), ((V)(16D)))) : Arr())), ((V)(3D))));
return default;
}, 1, "", true), ref _ic468[25]);
return D_433;
return default;
}, 1, "", true), ref _ic43[26]);
SetC(RD_8, "SET6", Lit(ref _sh[39], _ln[39], Lit(ref _sh[34], _ln[34], ((V)("boom80")), ((V)("spk")), ((V)("Tap to play")), ((V)("A clean 80s chrome boombox: two big speaker cones with chrome rings, tweeters, a tuner window and a smoked cassette door. Tap to play: the door flips down, the tape drops in, the reels roll and the cones pump. The aux cable is neatly coiled with a red strap."))), Lit(ref _sh[35], _ln[35], ((V)("paPro")), ((V)("Sound check")), ((V)("A modern active PA cabinet on a sturdy steel tripod: perforated steel grille over the woofer and horn, an amp panel with volume, gain, mic and EQ knobs, combo jacks and a glowing green power LED. Tap for a clean sound check: the volume knob turns up, the signal light dances and the woofer pumps."))), Lit(ref _sh[36], _ln[36], ((V)("Live LED")), ((V)("Big 70s acrylic light-up squares in a chrome grid. They run the same neon colour wave as the Black LED floor, all the time."))), Lit(ref _sh[37], _ln[37], ((V)("Live LED")), ((V)("A fine RGB pixel-matrix floor. It runs the same neon colour wave as the Black LED floor in one steady loop, with no step flashes."))), Lit(ref _sh[38], _ln[38], ((V)("Live LED")), ((V)("Floating light plates over a black base. They run the same neon colour wave as the Black LED floor in one steady loop, with no step flashes.")))), ref _ic43[27]);
edit5_42 = GetC(RD_8, "edit", ref _ic43[28]);
SetC(RD_8, "edit", Fn((V _arrowThis607, int _argc600, V rows_606, V _a603, V _a604, V _a605, V[] _rest601) => {
MC[] _mc617 = _mc;
return InvokeC(Call(edit5_42, V.Undef, rows_606), "map", ref _mc617[47], Fn((V _arrowThis615, int _argc608, V r_614, V _a611, V _a612, V _a613, V[] _rest609) => {
IC[] _ic616 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET6", ref _ic616[31]), GetC(r_614, "id", ref _ic616[32]))) ? Object_assign(NewObj(0).V, r_614, GetK(GetC(RD_8, "SET6", ref _ic616[29]), GetC(r_614, "id", ref _ic616[30]))) : r_614);
}, 1, "", true));
}, 1, "", true), ref _ic43[33]);
SetC(RD_8, "PLUS6", ((V)(1D)), ref _ic43[34]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
