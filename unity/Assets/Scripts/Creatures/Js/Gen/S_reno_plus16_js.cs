// reno-plus16.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus16_js
    {


        static readonly IC[] _ic = new IC[307];
        public static void Run()
        {
Call(Named(boot_71 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cyl_13 = default;
V ball_14 = default;
V slab_15 = default;
V slabX_16 = default;
V arcW_17 = default;
V disc_18 = default;
V pillowY_19 = default;
V pillowZ_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V N_24 = default;
double PI_25 = 0;
V GOLD_26 = default;
V CH_27 = default;
V rep_28 = default;
V em_29 = default;
V W__30 = default;
V M__31 = default;
V F__32 = default;
V L__33 = default;
V PL_34 = default;
V G__35 = default;
V cr_36 = default;
V dt_37 = default;
V rotF_38 = default;
V xf_39 = default;
V tilt_40 = default;
V tiltAll_41 = default;
V newell_42 = default;
V loft_43 = default;
V rod_44 = default;
V pipe_45 = default;
V n4_46 = default;
V P2_47 = default;
V an_48 = default;
V bobA_49 = default;
V fxEll_50 = default;
V FONT_51 = default;
V mtx_52 = default;
V frame_53 = default;
V kern_54 = default;
V cup_55 = default;
V holder_56 = default;
V PIL33_57 = default;
V egg_58 = default;
V partOf_59 = default;
V BBR_60 = default;
V bbAt_61 = default;
V COUCH_62 = default;
V POD_63 = default;
V CORD_64 = default;
V VELC_65 = default;
V EGG_66 = default;
V edit15_67 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[0]);
X_9 = GetC(G("window"), "House3D", ref _ic[1]);
if (!(Truthy((((RD_8 is var _t68 && !Truthy(_t68) ? _t68 : GetC(RD_8, "PLUS15", ref _ic[2])) is var _t69 && !Truthy(_t69) ? _t69 : X_9) is var _t70 && !Truthy(_t70) ? _t70 : GetC(X_9, "K", ref _ic[3]))))) {
Call(G("setTimeout"), V.Undef, boot_71.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS16", ref _ic[4]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[5]);
{ V _t72 = K_10;
if (_t72.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t72));
{ V _t73 = Get(_t72, "solid");
solid_11 = _t73; }
{ V _t74 = Get(_t72, "box");
box_12 = _t74; }
{ V _t75 = Get(_t72, "cyl");
cyl_13 = _t75; }
{ V _t76 = Get(_t72, "ball");
ball_14 = _t76; }
{ V _t77 = Get(_t72, "slab");
slab_15 = _t77; }
{ V _t78 = Get(_t72, "slabX");
slabX_16 = _t78; }
{ V _t79 = Get(_t72, "arcW");
arcW_17 = _t79; }
{ V _t80 = Get(_t72, "disc");
disc_18 = _t80; }
{ V _t81 = Get(_t72, "pillowY");
pillowY_19 = _t81; }
{ V _t82 = Get(_t72, "pillowZ");
pillowZ_20 = _t82; }
{ V _t83 = Get(_t72, "shade");
shade_21 = _t83; }
{ V _t84 = Get(_t72, "mix");
mix_22 = _t84; }
{ V _t85 = Get(_t72, "f1");
f1_23 = _t85; } }
N_24 = GetC(RD_8, "N", ref _ic[6]);
PI_25 = System.Math.PI;
GOLD_26 = ((V)("#e2b14a"));
CH_27 = ((V)("#d5dde2"));
rep_28 = Fn((V _arrowThis94, int _argc86, V n_92, V f_93, V _a90, V _a91, V[] _rest87) => {
return Array_from(NewObj(1).Put("length", n_92).V, Fn((V _arrowThis103, int _argc95, V __101, V i_102, V _a99, V _a100, V[] _rest96) => {
return Call(f_93, V.Undef, i_102);
}, 2, "", true));
}, 2, "", true);
em_29 = Fn((V _arrowThis111, int _argc104, V o_110, V _a107, V _a108, V _a109, V[] _rest105) => {
return Object_assign(NewObj(2).Put("emit", ((V)(1D))).Put("noOut", ((V)(1D))).V, (o_110 is var _t112 && Truthy(_t112) ? _t112 : NewObj(0).V));
}, 1, "", true);
W__30 = Fn((V _arrowThis120, int _argc113, V o_119, V _a116, V _a117, V _a118, V[] _rest114) => {
return Object_assign(NewObj(1).Put("mat", ((V)("wood"))).V, (o_119 is var _t121 && Truthy(_t121) ? _t121 : NewObj(0).V));
}, 1, "", true);
M__31 = Fn((V _arrowThis129, int _argc122, V o_128, V _a125, V _a126, V _a127, V[] _rest123) => {
return Object_assign(NewObj(1).Put("mat", ((V)("metal"))).V, (o_128 is var _t130 && Truthy(_t130) ? _t130 : NewObj(0).V));
}, 1, "", true);
F__32 = Fn((V _arrowThis138, int _argc131, V o_137, V _a134, V _a135, V _a136, V[] _rest132) => {
return Object_assign(NewObj(2).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V, (o_137 is var _t139 && Truthy(_t139) ? _t139 : NewObj(0).V));
}, 1, "", true);
L__33 = Fn((V _arrowThis147, int _argc140, V o_146, V _a143, V _a144, V _a145, V[] _rest141) => {
return Object_assign(NewObj(1).Put("mat", ((V)("lea"))).V, (o_146 is var _t148 && Truthy(_t148) ? _t148 : NewObj(0).V));
}, 1, "", true);
PL_34 = Fn((V _arrowThis156, int _argc149, V o_155, V _a152, V _a153, V _a154, V[] _rest150) => {
return Object_assign(NewObj(1).Put("mat", ((V)("pl"))).V, (o_155 is var _t157 && Truthy(_t157) ? _t157 : NewObj(0).V));
}, 1, "", true);
G__35 = Fn((V _arrowThis165, int _argc158, V o_164, V _a161, V _a162, V _a163, V[] _rest159) => {
return Object_assign(NewObj(1).Put("shine", ((V)(1D))).V, (o_164 is var _t166 && Truthy(_t166) ? _t166 : NewObj(0).V));
}, 1, "", true);
cr_36 = FnTup((V _arrowThis175, int _argc167, V a_173, V b_174, V _a171, V _a172, V[] _rest168) => {
return new Tup(((V)(((ToNum(GetIdx(a_173, 1D)) * ToNum(GetIdx(b_174, 2D))) - (ToNum(GetIdx(a_173, 2D)) * ToNum(GetIdx(b_174, 1D)))))), ((V)(((ToNum(GetIdx(a_173, 2D)) * ToNum(GetIdx(b_174, 0D))) - (ToNum(GetIdx(a_173, 0D)) * ToNum(GetIdx(b_174, 2D)))))), ((V)(((ToNum(GetIdx(a_173, 0D)) * ToNum(GetIdx(b_174, 1D))) - (ToNum(GetIdx(a_173, 1D)) * ToNum(GetIdx(b_174, 0D)))))));
}, 2, "", true);
dt_37 = Fn((V _arrowThis184, int _argc176, V a_182, V b_183, V _a180, V _a181, V[] _rest177) => {
return ((V)((((ToNum(GetIdx(a_182, 0D)) * ToNum(GetIdx(b_183, 0D))) + (ToNum(GetIdx(a_182, 1D)) * ToNum(GetIdx(b_183, 1D)))) + (ToNum(GetIdx(a_182, 2D)) * ToNum(GetIdx(b_183, 2D))))));
}, 2, "", true);
rotF_38 = Fn((V _arrowThis193, int _argc185, V ax_191, V an_192, V _a189, V _a190, V[] _rest186) => {
V L_194 = default;
V k_195 = default;
double c_196 = 0;
double s_197 = 0;
L_194 = (((V)(Hypot(ToNum(GetIdx(ax_191, 0D)), ToNum(GetIdx(ax_191, 1D)), ToNum(GetIdx(ax_191, 2D))))) is var _t198 && Truthy(_t198) ? _t198 : ((V)(1D)));
k_195 = InvokeC(ax_191, "map", ref _ic[7], Fn((V _arrowThis206, int _argc199, V v_205, V _a202, V _a203, V _a204, V[] _rest200) => {
return ((V)((ToNum(v_205) / ToNum(L_194))));
}, 1, "", true));
c_196 = FdLibm.Cos(ToNum(an_192));
s_197 = FdLibm.Sin(ToNum(an_192));
return Fn((V _arrowThis214, int _argc207, V v_213, V _a210, V _a211, V _a212, V[] _rest208) => {
V kv_215 = default;
V kd_216 = default;
kv_215 = Call(cr_36, V.Undef, k_195, v_213);
kd_216 = Call(dt_37, V.Undef, k_195, v_213);
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[8], Fn((V _arrowThis224, int _argc217, V i_223, V _a220, V _a221, V _a222, V[] _rest218) => {
return ((V)((((ToNum(GetK(v_213, i_223)) * c_196) + (ToNum(GetK(kv_215, i_223)) * s_197)) + ((ToNum(GetK(k_195, i_223)) * ToNum(kd_216)) * (1D - c_196)))));
}, 1, "", true));
return default;
}, 1, "", true);
return default;
}, 2, "", true);
xf_39 = Fn((V _arrowThis235, int _argc225, V S_231, V R_232, V piv_233, V off_234, V[] _rest226) => {
V seen_236 = default;
V mv_237 = default;
piv_233 = (piv_233 is var _t238 && Truthy(_t238) ? _t238 : Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
off_234 = (off_234 is var _t239 && Truthy(_t239) ? _t239 : Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
seen_236 = New(G("Set"));
mv_237 = Fn((V _arrowThis247, int _argc240, V p_246, V _a243, V _a244, V _a245, V[] _rest241) => {
Tup q_248 = default;
if (Truthy(InvokeC(seen_236, "has", ref _ic[9], p_246))) {
return default;
}
InvokeC(seen_236, "add", ref _ic[10], p_246);
q_248 = CallT(R_232, V.Undef, Arr(((V)((ToNum(GetIdx(p_246, 0D)) - ToNum(GetIdx(piv_233, 0D))))), ((V)((ToNum(GetIdx(p_246, 1D)) - ToNum(GetIdx(piv_233, 1D))))), ((V)((ToNum(GetIdx(p_246, 2D)) - ToNum(GetIdx(piv_233, 2D)))))));
SetIdx(p_246, 0D, Add(Add(q_248.Get(0), GetIdx(piv_233, 0D)), GetIdx(off_234, 0D)));
SetIdx(p_246, 1D, Add(Add(q_248.Get(1), GetIdx(piv_233, 1D)), GetIdx(off_234, 1D)));
SetIdx(p_246, 2D, Add(Add(q_248.Get(2), GetIdx(piv_233, 2D)), GetIdx(off_234, 2D)));
return default;
}, 1, "", true);
InvokeC(GetC(S_231, "pts", ref _ic[11]), "forEach", ref _ic[12], mv_237);
InvokeC(GetC(S_231, "faces", ref _ic[19]), "forEach", ref _ic[20], Fn((V _arrowThis256, int _argc249, V F_255, V _a252, V _a253, V _a254, V[] _rest250) => {
Tup n_257 = default;
InvokeC(GetC(F_255, "q", ref _ic[13]), "forEach", ref _ic[14], mv_237);
n_257 = CallT(R_232, V.Undef, GetC(F_255, "n", ref _ic[15]));
SetIdx(GetC(F_255, "n", ref _ic[16]), 0D, n_257.Get(0));
SetIdx(GetC(F_255, "n", ref _ic[17]), 1D, n_257.Get(1));
SetIdx(GetC(F_255, "n", ref _ic[18]), 2D, n_257.Get(2));
return default;
}, 1, "", true));
return S_231;
return default;
}, 4, "", true);
tilt_40 = Fn((V _arrowThis268, int _argc258, V S_264, V ax_265, V an_266, V piv_267, V[] _rest259) => {
return Call(xf_39, V.Undef, S_264, Call(rotF_38, V.Undef, ax_265, an_266), piv_267);
}, 4, "", true);
tiltAll_41 = Fn((V _arrowThis279, int _argc269, V L_275, V ax_276, V an_277, V piv_278, V[] _rest270) => {
return InvokeC(L_275, "map", ref _ic[21], Fn((V _arrowThis287, int _argc280, V S_286, V _a283, V _a284, V _a285, V[] _rest281) => {
return Call(tilt_40, V.Undef, S_286, ax_276, an_277, piv_278);
}, 1, "", true));
}, 4, "", true);
newell_42 = Fn((V _arrowThis295, int _argc288, V q_294, V _a291, V _a292, V _a293, V[] _rest289) => {
V n_296 = default;
n_296 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
{
double i_297 = 0;
i_297 = 0D;
while (true) {
if (!(Lt(((V)(i_297)), GetC(q_294, "length", ref _ic[22])))) break;
V a_299 = default;
V b_300 = default;
a_299 = GetIdx(q_294, i_297);
b_300 = GetIdx(q_294, ((i_297 + 1D) % ToNum(GetC(q_294, "length", ref _ic[23]))));
OpSetK(n_296, ((V)(0D)), 0, ((V)(((ToNum(GetIdx(a_299, 1D)) - ToNum(GetIdx(b_300, 1D))) * ToNum(Add(GetIdx(a_299, 2D), GetIdx(b_300, 2D)))))));
OpSetK(n_296, ((V)(1D)), 0, ((V)(((ToNum(GetIdx(a_299, 2D)) - ToNum(GetIdx(b_300, 2D))) * ToNum(Add(GetIdx(a_299, 0D), GetIdx(b_300, 0D)))))));
OpSetK(n_296, ((V)(2D)), 0, ((V)(((ToNum(GetIdx(a_299, 0D)) - ToNum(GetIdx(b_300, 0D))) * ToNum(Add(GetIdx(a_299, 1D), GetIdx(b_300, 1D)))))));
i_297++;
}
}
return n_296;
return default;
}, 1, "", true);
loft_43 = Fn((V _arrowThis310, int _argc301, V R_307, V col_308, V o_309, V _a306, V[] _rest302) => {
V n_311 = default;
V RR_312 = default;
V faces_313 = default;
V lr_314 = default;
o_309 = (o_309 is var _t315 && Truthy(_t315) ? _t315 : NewObj(0).V);
n_311 = (GetC(o_309, "n", ref _ic[24]) is var _t316 && Truthy(_t316) ? _t316 : ((V)(24D)));
RR_312 = InvokeC(R_307, "map", ref _ic[25], Fn((V _arrowThis334, int _argc317, V _a319, V _a320, V _a321, V _a322, V[] _rest318) => {
V y_325 = default;
V cx_327 = default;
V cz_329 = default;
V a_331 = default;
V b_333 = default;
{ V _t323 = ListOf(_a319);
{ V _t324 = GetIdx(_t323, 0D);
y_325 = _t324; }
{ V _t326 = GetIdx(_t323, 1D);
cx_327 = _t326; }
{ V _t328 = GetIdx(_t323, 2D);
cz_329 = _t328; }
{ V _t330 = GetIdx(_t323, 3D);
a_331 = _t330; }
{ V _t332 = GetIdx(_t323, 4D);
b_333 = _t332; }
}
return Call(rep_28, V.Undef, n_311, FnTup((V _arrowThis342, int _argc335, V i_341, V _a338, V _a339, V _a340, V[] _rest336) => {
double t_343 = 0;
t_343 = (((ToNum(i_341) / ToNum(n_311)) * 2D) * PI_25);
return new Tup(Add(cx_327, ((V)((ToNum(a_331) * FdLibm.Cos(t_343))))), y_325, Add(cz_329, ((V)((ToNum(b_333) * FdLibm.Sin(t_343))))));
return default;
}, 1, "", true));
}, 1, "", true));
faces_313 = Arr();
{
double k_344 = 0;
k_344 = 0D;
while (true) {
if (!((k_344 < (ToNum(GetC(RR_312, "length", ref _ic[26])) - 1D)))) break;
{
double i_346 = 0;
i_346 = 0D;
while (true) {
if (!(Lt(((V)(i_346)), n_311))) break;
double j_348 = 0;
V q_349 = default;
V nn_350 = default;
double L_351 = 0;
double mx_352 = 0;
double mz_353 = 0;
j_348 = ((i_346 + 1D) % ToNum(n_311));
q_349 = Arr(GetIdx(GetIdx(RR_312, k_344), i_346), GetIdx(GetIdx(RR_312, k_344), j_348), GetIdx(GetIdx(RR_312, (k_344 + 1D)), j_348), GetIdx(GetIdx(RR_312, (k_344 + 1D)), i_346));
nn_350 = Call(newell_42, V.Undef, q_349);
L_351 = Hypot(ToNum(GetIdx(nn_350, 0D)), ToNum(GetIdx(nn_350, 1D)), ToNum(GetIdx(nn_350, 2D)));
if ((L_351 < 0.02)) {
goto _cont347;
}
nn_350 = InvokeC(nn_350, "map", ref _ic[27], Fn((V _arrowThis361, int _argc354, V v_360, V _a357, V _a358, V _a359, V[] _rest355) => {
return ((V)((ToNum(v_360) / L_351)));
}, 1, "", true));
mx_352 = ((ToNum(Add(Add(Add(GetIdx(GetIdx(q_349, 0D), 0D), GetIdx(GetIdx(q_349, 1D), 0D)), GetIdx(GetIdx(q_349, 2D), 0D)), GetIdx(GetIdx(q_349, 3D), 0D))) / 4D) - (ToNum(Add(GetIdx(GetIdx(R_307, k_344), 1D), GetIdx(GetIdx(R_307, (k_344 + 1D)), 1D))) / 2D));
mz_353 = ((ToNum(Add(Add(Add(GetIdx(GetIdx(q_349, 0D), 2D), GetIdx(GetIdx(q_349, 1D), 2D)), GetIdx(GetIdx(q_349, 2D), 2D)), GetIdx(GetIdx(q_349, 3D), 2D))) / 4D) - (ToNum(Add(GetIdx(GetIdx(R_307, k_344), 2D), GetIdx(GetIdx(R_307, (k_344 + 1D)), 2D))) / 2D));
if ((((mx_352 * ToNum(GetIdx(nn_350, 0D))) + (mz_353 * ToNum(GetIdx(nn_350, 2D)))) < 0D)) {
nn_350 = InvokeC(nn_350, "map", ref _ic[28], Fn((V _arrowThis369, int _argc362, V v_368, V _a365, V _a366, V _a367, V[] _rest363) => {
return ((V)((-ToNum(v_368))));
}, 1, "", true));
}
InvokeC(faces_313, "push", ref _ic[29], NewObj(2).Put("q", q_349).Put("n", nn_350).V);
_cont347: ;
i_346++;
}
}
k_344++;
}
}
InvokeC(faces_313, "push", ref _ic[30], NewObj(3).Put("q", GetIdx(RR_312, 0D)).Put("n", Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))).Put("cap", ((V)(1D))).V);
lr_314 = GetIdx(R_307, (ToNum(GetC(R_307, "length", ref _ic[31])) - 1D));
if (GtN(GetIdx(lr_314, 3D), 0.4)) {
InvokeC(faces_313, "push", ref _ic[33], NewObj(3).Put("q", GetIdx(RR_312, (ToNum(GetC(RR_312, "length", ref _ic[32])) - 1D))).Put("n", Arr(((V)(0D)), ((V)(1D)), ((V)(0D)))).Put("cap", ((V)(2D))).V);
}
return NewObj(12).Put("faces", faces_313).Put("pts", InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(RR_312).V)).Put("col", col_308).Put("soft", GetC(o_309, "soft", ref _ic[34])).Put("shine", GetC(o_309, "shine", ref _ic[35])).Put("emit", GetC(o_309, "emit", ref _ic[36])).Put("cv", ((V)(1D))).Put("zb", (GetC(o_309, "zb", ref _ic[37]) is var _t370 && Truthy(_t370) ? _t370 : ((V)(0D)))).Put("noOut", GetC(o_309, "noOut", ref _ic[38])).Put("part", GetC(o_309, "part", ref _ic[39])).Put("op", GetC(o_309, "op", ref _ic[40])).Put("mat", GetC(o_309, "mat", ref _ic[41])).V;
return default;
}, 3, "", true);
rod_44 = Fn((V _arrowThis382, int _argc371, V a_377, V b_378, V r_379, V col_380, V[] _rest372) => {
V d_383 = default;
double L_384 = 0;
V u_385 = default;
V S_386 = default;
V ax_387 = default;
double sn_388 = 0;
V o_381 = default;
o_381 = (_argc371 > 4 ? _rest372[0] : V.Undef);
d_383 = Arr(((V)((ToNum(GetIdx(b_378, 0D)) - ToNum(GetIdx(a_377, 0D))))), ((V)((ToNum(GetIdx(b_378, 1D)) - ToNum(GetIdx(a_377, 1D))))), ((V)((ToNum(GetIdx(b_378, 2D)) - ToNum(GetIdx(a_377, 2D))))));
L_384 = Hypot(ToNum(GetIdx(d_383, 0D)), ToNum(GetIdx(d_383, 1D)), ToNum(GetIdx(d_383, 2D)));
u_385 = InvokeC(d_383, "map", ref _ic[42], Fn((V _arrowThis396, int _argc389, V v_395, V _a392, V _a393, V _a394, V[] _rest390) => {
return ((V)((ToNum(v_395) / L_384)));
}, 1, "", true));
S_386 = Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), r_379, ((V)(L_384)), col_380, Object_assign(NewObj(1).Put("n", ((V)(10D))).V, (o_381 is var _t397 && Truthy(_t397) ? _t397 : NewObj(0).V)));
ax_387 = Call(cr_36, V.Undef, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), u_385);
sn_388 = Hypot(ToNum(GetIdx(ax_387, 0D)), ToNum(GetIdx(ax_387, 1D)), ToNum(GetIdx(ax_387, 2D)));
return Call(xf_39, V.Undef, S_386, ((sn_388 < 0.000001) ? (GtN(GetIdx(u_385, 1D), 0D) ? Fn((V _arrowThis405, int _argc398, V v_404, V _a401, V _a402, V _a403, V[] _rest399) => {
return v_404;
}, 1, "", true) : Call(rotF_38, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(PI_25)))) : Call(rotF_38, V.Undef, ax_387, ((V)(FdLibm.Atan2(sn_388, ToNum(GetIdx(u_385, 1D))))))), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), a_377);
return default;
}, 5, "", true);
pipe_45 = Fn((V _arrowThis416, int _argc406, V P_412, V r_413, V col_414, V o_415, V[] _rest407) => {
V @out_417 = default;
@out_417 = Arr();
{
double i_418 = 0;
i_418 = 0D;
while (true) {
if (!((i_418 < (ToNum(GetC(P_412, "length", ref _ic[43])) - 1D)))) break;
InvokeC(@out_417, "push", ref _ic[44], Call(rod_44, V.Undef, GetIdx(P_412, i_418), GetIdx(P_412, (i_418 + 1D)), r_413, col_414, o_415));
i_418++;
}
}
{
double i_420 = 0;
i_420 = 1D;
while (true) {
if (!((i_420 < (ToNum(GetC(P_412, "length", ref _ic[45])) - 1D)))) break;
InvokeC(@out_417, "push", ref _ic[46], Call(ball_14, V.Undef, GetIdx(GetIdx(P_412, i_420), 0D), ((V)((ToNum(GetIdx(GetIdx(P_412, i_420), 1D)) - ToNum(r_413)))), GetIdx(GetIdx(P_412, i_420), 2D), r_413, col_414, Object_assign(NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V, (o_415 is var _t422 && Truthy(_t422) ? _t422 : NewObj(0).V))));
i_420++;
}
}
return @out_417;
return default;
}, 4, "", true);
n4_46 = Fn((V _arrowThis430, int _argc423, V v_429, V _a426, V _a427, V _a428, V[] _rest424) => {
return ((V)((Round((ToNum(v_429) * 10000D)) / 10000D)));
}, 1, "", true);
P2_47 = Fn((V _arrowThis438, int _argc431, V q_437, V _a434, V _a435, V _a436, V[] _rest432) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_437, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_437, 1D))).End()));
}, 1, "", true);
an_48 = Fn((V _arrowThis449, int _argc439, V a_445, V v_446, V d_447, V b_448, V[] _rest440) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_445).S("\" values=\"").V(v_446).S("\" dur=\"").V(d_447).S("s\"").S((Truthy(b_448) ? JsStrBuf.Begin().S(" begin=\"").V(b_448).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
bobA_49 = Fn((V _arrowThis458, int _argc450, V a_456, V d_457, V _a454, V _a455, V[] _rest451) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 ").N((-ToNum(a_456))).S(";0 0\" dur=\"").V(d_457).S("s\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.45 0 0.55 1;0.45 0 0.55 1\" repeatCount=\"indefinite\"/>").End()));
}, 2, "", true);
fxEll_50 = Fn((V _arrowThis472, int _argc459, V c_465, V x_466, V y_467, V z_468, V[] _rest460) => {
V q_473 = default;
V R_469 = default;
V fill_470 = default;
V extra_471 = default;
R_469 = (_argc459 > 4 ? _rest460[0] : V.Undef);
fill_470 = (_argc459 > 5 ? _rest460[1] : V.Undef);
extra_471 = (_argc459 > 6 ? _rest460[2] : V.Undef);
q_473 = InvokeC(c_465, "p", ref _ic[47], x_466, y_467, z_468);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_473, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_473, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(R_469) * ToNum(GetC(c_465, "k", ref _ic[48]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(R_469) * ToNum(GetC(c_465, "k", ref _ic[49]))) * ToNum(GetC(X_9, "SA", ref _ic[50]))))))).S("\" fill=\"").V(fill_470).S("\">").V((extra_471 is var _t474 && Truthy(_t474) ? _t474 : ((V)("")))).S("</ellipse>").End()));
return default;
}, 7, "", true);
FONT_51 = ((V)(string.Concat("font-family=\"'Fredoka','Arial Rounded MT Bold',sans-serif\" font-weight=\"700\"", "")));
mtx_52 = Fn((V _arrowThis484, int _argc475, V o_481, V a_482, V b_483, V _a480, V[] _rest476) => {
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetIdx(a_482, 0D)) - ToNum(GetIdx(o_481, 0D))))), ((V)((ToNum(GetIdx(a_482, 1D)) - ToNum(GetIdx(o_481, 1D))))), ((V)((ToNum(GetIdx(b_483, 0D)) - ToNum(GetIdx(o_481, 0D))))), ((V)((ToNum(GetIdx(b_483, 1D)) - ToNum(GetIdx(o_481, 1D))))), GetIdx(o_481, 0D), GetIdx(o_481, 1D)), "map", ref _ic[51], n4_46), "join", ref _ic[52], ((V)(" ")))).S(")").End()));
}, 3, "", true);
frame_53 = Fn((V _arrowThis495, int _argc485, V p_491, V O_492, V U_493, V Vd_494, V[] _rest486) => {
return Call(mtx_52, V.Undef, CallSpread(p_491, V.Undef, new ArrBuilder().Spread(O_492).V), Call(p_491, V.Undef, Add(GetIdx(O_492, 0D), GetIdx(U_493, 0D)), Add(GetIdx(O_492, 1D), GetIdx(U_493, 1D)), Add(GetIdx(O_492, 2D), GetIdx(U_493, 2D))), Call(p_491, V.Undef, Add(GetIdx(O_492, 0D), GetIdx(Vd_494, 0D)), Add(GetIdx(O_492, 1D), GetIdx(Vd_494, 1D)), Add(GetIdx(O_492, 2D), GetIdx(Vd_494, 2D))));
}, 4, "", true);
kern_54 = FnTup((V _arrowThis507, int _argc496, V x_502, V y_503, V z_504, V r_505, V[] _rest497) => {
V C_508 = default;
V i_506 = default;
i_506 = (_argc496 > 4 ? _rest497[0] : V.Undef);
C_508 = Arr(((V)("#fffaf0")), ((V)("#fff4d6")), ((V)("#ffefc0")));
return new Tup(Call(ball_14, V.Undef, x_502, y_503, z_504, ((V)((ToNum(r_505) * 1.1))), GetIdx(C_508, (ToNum(i_506) % 3D)), NewObj(5).Put("k", ((V)(3D))).Put("n", ((V)(9D))).Put("sy", ((V)(0.85))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).V), Call(ball_14, V.Undef, Add(x_502, ((V)((ToNum(r_505) * 0.7)))), Add(y_503, ((V)((ToNum(r_505) * 0.5)))), Add(z_504, ((V)((ToNum(r_505) * 0.4)))), ((V)((ToNum(r_505) * 0.8))), GetIdx(C_508, (ToNum(Add(i_506, ((V)(1D)))) % 3D)), NewObj(5).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)((ToNum(x_502) - (ToNum(r_505) * 0.5)))), Add(y_503, ((V)((ToNum(r_505) * 0.6)))), ((V)((ToNum(z_504) - (ToNum(r_505) * 0.3)))), ((V)((ToNum(r_505) * 0.55))), ((V)("#f6cf5a")), NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).Put("noOut", ((V)(1D))).V));
return default;
}, 5, "", true);
cup_55 = Fn((V _arrowThis522, int _argc509, V x_515, V y_516, V z_517, V r_518, V[] _rest510) => {
V h_519 = default;
V col_520 = default;
V band_521 = default;
h_519 = (_argc509 > 4 ? _rest510[0] : V.Undef);
col_520 = (_argc509 > 5 ? _rest510[1] : V.Undef);
band_521 = (_argc509 > 6 ? _rest510[2] : V.Undef);
return Arr(Call(cyl_13, V.Undef, x_515, y_516, z_517, ((V)((ToNum(r_518) * 0.84))), h_519, col_520, Call(PL_34, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.84))), Arr(h_519, ((V)(0D)), ((V)(1D))))).V)), Call(cyl_13, V.Undef, x_515, Add(y_516, ((V)((ToNum(h_519) * 0.45)))), z_517, ((V)((ToNum(r_518) * 0.95))), ((V)((ToNum(h_519) * 0.2))), (band_521 is var _t523 && Truthy(_t523) ? _t523 : ((V)("#ffffff"))), Call(PL_34, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V)), Call(cyl_13, V.Undef, x_515, Add(y_516, h_519), z_517, ((V)((ToNum(r_518) * 1.04))), ((V)(1.1)), ((V)("#ffffff")), Call(PL_34, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(rod_44, V.Undef, Arr(x_515, Add(y_516, h_519), z_517), Arr(Add(x_515, ((V)((ToNum(r_518) * 0.5)))), Add(Add(y_516, h_519), ((V)(7D))), ((V)((ToNum(z_517) - (ToNum(r_518) * 0.3))))), ((V)(0.55)), ((V)("#f4f4f4")), Call(PL_34, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)));
}, 7, "", true);
holder_56 = Fn((V _arrowThis535, int _argc524, V x_530, V y_531, V z_532, V r_533, V[] _rest525) => {
V o_536 = default;
V ring_534 = default;
ring_534 = (_argc524 > 4 ? _rest525[0] : V.Undef);
o_536 = Arr(Call(cyl_13, V.Undef, x_530, y_531, z_532, r_533, ((V)(1D)), (ring_534 is var _t537 && Truthy(_t537) ? _t537 : CH_27), Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_13, V.Undef, x_530, Add(y_531, ((V)(0.2))), z_532, ((V)((ToNum(r_533) * 0.76))), ((V)(1D)), ((V)("#141416")), NewObj(2).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).V));
return o_536;
return default;
}, 5, "", true);
Set(N_24, "futon16", Fn((V _arrowThis545, int _argc538, V S_544, V _a541, V _a542, V _a543, V[] _rest539) => {
double W_546 = 0;
double Dp_547 = 0;
double by_548 = 0;
V PN_549 = default;
V PD_550 = default;
V FAB_551 = default;
V FL_552 = default;
V FD_553 = default;
V TIE_554 = default;
V sag_555 = default;
W_546 = 150D;
Dp_547 = 74D;
by_548 = 14D;
PN_549 = ((V)("#dcb37a"));
PD_550 = ((V)("#b98a50"));
FAB_551 = ((V)("#6f84a8"));
FL_552 = Call(shade_21, V.Undef, FAB_551, ((V)(1.1)));
FD_553 = Call(shade_21, V.Undef, FAB_551, ((V)(0.8)));
TIE_554 = Call(shade_21, V.Undef, FAB_551, ((V)(0.55)));
sag_555 = Fn((V _arrowThis563, int _argc556, V x_562, V _a559, V _a560, V _a561, V[] _rest557) => {
return ((V)(((by_548 + 16.6) - (3.4 * (1D - Min(1D, (System.Math.Abs(ToNum(x_562)) / 74D)))))));
}, 1, "", true);
return NewObj(5).Put("w", ((V)((W_546 + 16D)))).Put("d", ((V)((Dp_547 + 8D)))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)((-34D)))).Put("z", ((V)(8D))).Put("h", ((V)(36D))).V, NewObj(3).Put("x", ((V)(34D))).Put("z", ((V)(8D))).Put("h", ((V)(36D))).V)).Put("build", Fn((V _arrowThis570, int _argc564, V _a566, V _a567, V _a568, V _a569, V[] _rest565) => {
V o_571 = default;
V on_572 = default;
V FP_573 = default;
V SE_574 = default;
V BK_575 = default;
V bt_576 = default;
V pa_577 = default;
V BC_578 = default;
V PW_579 = default;
V PS_580 = default;
o_571 = Arr();
on_572 = Fn((V _arrowThis589, int _argc581, V p_587, V L_588, V _a585, V _a586, V[] _rest582) => {
return InvokeC(L_588, "map", ref _ic[54], Fn((V _arrowThis597, int _argc590, V k_596, V _a593, V _a594, V _a595, V[] _rest591) => {
Set(k_596, "par", p_587);
InvokeC(o_571, "push", ref _ic[53], k_596);
return k_596;
return default;
}, 1, "", true));
}, 2, "", true);
FP_573 = NewObj(0).V;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[58], Fn((V _arrowThis605, int _argc598, V sg_604, V _a601, V _a602, V _a603, V[] _rest599) => {
double x_606 = 0;
x_606 = (ToNum(sg_604) * ((W_546 / 2D) + 3D));
InvokeC(o_571, "push", ref _ic[55], Call(box_12, V.Undef, ((V)(x_606)), ((V)(0D)), ((V)((((-Dp_547) / 2D) + 5D))), ((V)(8D)), ((V)(64D)), ((V)(8D)), PD_550, Call(W__30, V.Undef, NewObj(2).Put("r", ((V)(2.4))).Put("bev", ((V)(1.6))).V)), SetK(FP_573, sg_604, Call(box_12, V.Undef, ((V)(x_606)), ((V)(0D)), ((V)(((Dp_547 / 2D) - 5D))), ((V)(8D)), ((V)(36D)), ((V)(8D)), PD_550, Call(W__30, V.Undef, NewObj(2).Put("r", ((V)(2.4))).Put("bev", ((V)(1.6))).V))));
InvokeC(o_571, "push", ref _ic[56], Call(box_12, V.Undef, ((V)(x_606)), ((V)(31D)), ((V)(0D)), ((V)(10D)), ((V)(5D)), ((V)((Dp_547 - 18D))), PN_549, Call(W__30, V.Undef, NewObj(2).Put("r", ((V)(2D))).Put("bev", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)(x_606)), ((V)(6D)), ((V)(0D)), ((V)(6D)), ((V)(4D)), ((V)((Dp_547 - 18D))), PD_550, Call(W__30, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis614, int _argc607, V i_613, V _a610, V _a611, V _a612, V[] _rest608) => {
return InvokeC(o_571, "push", ref _ic[57], Call(box_12, V.Undef, ((V)(x_606)), ((V)(10D)), ((V)(((((-Dp_547) / 2D) + 20D) + (ToNum(i_613) * 17D)))), ((V)(4.6)), ((V)(21D)), ((V)(3.6)), PN_549, Call(W__30, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_571, "push", ref _ic[59], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(58D)), ((V)((((-Dp_547) / 2D) + 3D))), ((V)((W_546 - 4D))), ((V)(6D)), ((V)(6D)), PN_549, Call(W__30, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(((Dp_547 / 2D) - 4D))), ((V)((W_546 - 4D))), ((V)(9D)), ((V)(4D)), PN_549, Call(W__30, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((by_548 - 6D))), ((V)(0D)), ((V)((W_546 - 6D))), ((V)(4D)), ((V)((Dp_547 - 14D))), PD_550, Call(W__30, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
Call(on_572, V.Undef, GetIdx(FP_573, (-1D)), Arr(Call(box_12, V.Undef, ((V)((((-W_546) / 2D) - 3D))), ((V)(18D)), ((V)(((Dp_547 / 2D) - 5D))), ((V)(9.4)), ((V)(4D)), ((V)(9.4)), ((V)("#b9bec4")), NewObj(2).Put("r", ((V)(1.2))).Put("mat", ((V)("pl"))).V)));
InvokeC(o_571, "push", ref _ic[60], Call(box_12, V.Undef, ((V)(0D)), ((V)((by_548 - 2D))), ((V)(0D)), ((V)((W_546 - 6D))), ((V)(3D)), ((V)((Dp_547 - 14D))), FD_553, Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)));
SE_574 = NewObj(0).V;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[62], Fn((V _arrowThis622, int _argc615, V sg_621, V _a618, V _a619, V _a620, V[] _rest616) => {
return InvokeC(o_571, "push", ref _ic[61], SetK(SE_574, sg_621, Call(tilt_40, V.Undef, Call(pillowY_19, V.Undef, ((V)((ToNum(sg_621) * 36.5))), ((V)((by_548 + 4.6))), ((V)(7D)), ((V)(72D)), ((V)(12D)), ((V)(44D)), FL_552, Call(F__32, V.Undef)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)((ToNum(sg_621) * 0.046))), Arr(((V)((ToNum(sg_621) * 72.5))), ((V)((by_548 + 4.6))), ((V)(7D))))));
}, 1, "", true));
BK_575 = Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)((by_548 + 12D))), ((V)((-21.5))), ((V)((W_546 - 6D))), ((V)(38D)), ((V)(12D)), FAB_551, Call(F__32, V.Undef));
bt_576 = Arr();
InvokeC(Arr(((V)((-54D))), ((V)((-18D))), ((V)(18D)), ((V)(54D))), "forEach", ref _ic[65], Fn((V _arrowThis630, int _argc623, V x_629, V _a626, V _a627, V _a628, V[] _rest624) => {
return InvokeC(Arr(((V)(10D)), ((V)(26D))), "forEach", ref _ic[64], Fn((V _arrowThis638, int _argc631, V h_637, V _a634, V _a635, V _a636, V[] _rest632) => {
return InvokeC(bt_576, "push", ref _ic[63], Call(ball_14, V.Undef, x_629, Add(((V)((by_548 + 12D))), h_637), ((V)((-14.8))), ((V)(1.7)), TIE_554, NewObj(5).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.5))).Put("noOut", ((V)(1D))).Put("shine", ((V)(0D))).V));
}, 1, "", true));
}, 1, "", true));
Call(tiltAll_41, V.Undef, InvokeC(Arr(BK_575), "concat", ref _ic[66], bt_576), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.08))), Arr(((V)(0D)), ((V)((by_548 + 12D))), ((V)((-21.5)))));
InvokeC(o_571, "push", ref _ic[67], BK_575);
InvokeC(Call(on_572, V.Undef, BK_575, bt_576), "forEach", ref _ic[68], Fn((V _arrowThis646, int _argc639, V k_645, V _a642, V _a643, V _a644, V[] _rest640) => {
return Set(k_645, "fn", Arr(((V)(0D)), ((V)(0.08)), ((V)(1D))));
}, 1, "", true));
InvokeC(Arr(((V)((-54D))), ((V)((-18D))), ((V)(18D)), ((V)(54D))), "forEach", ref _ic[69], Fn((V _arrowThis654, int _argc647, V x_653, V _a650, V _a651, V _a652, V[] _rest648) => {
return Call(on_572, V.Undef, GetIdx(SE_574, Sign(ToNum(x_653))), Arr(Call(ball_14, V.Undef, x_653, ((V)((ToNum(Call(sag_555, V.Undef, x_653)) - 0.6))), ((V)(10D)), ((V)(1.7)), TIE_554, NewObj(5).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.5))).Put("noOut", ((V)(1D))).Put("shine", ((V)(0D))).V)));
}, 1, "", true));
{ Tup _t655 = CallT(on_572, V.Undef, GetIdx(SE_574, 1D), Arr(Call(box_12, V.Undef, ((V)(46D)), ((V)((ToNum(Call(sag_555, V.Undef, ((V)(46D)))) - 0.3))), ((V)(14D)), ((V)(17D)), ((V)(0.9)), ((V)(13D)), ((V)("#c8584a")), Call(F__32, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("yaw", ((V)(0.25))).V)))).Listed();
pa_577 = _t655.Get(0);
}
Call(on_572, V.Undef, pa_577, Arr(Call(box_12, V.Undef, ((V)(46D)), Add(Call(sag_555, V.Undef, ((V)(46D))), ((V)(0.5))), ((V)(14D)), ((V)(17D)), ((V)(0.2)), ((V)(2D)), ((V)("#f0d49a")), NewObj(3).Put("r", ((V)(0D))).Put("yaw", ((V)(0.25))).Put("noOut", ((V)(1D))).V), Call(box_12, V.Undef, ((V)(46D)), Add(Call(sag_555, V.Undef, ((V)(46D))), ((V)(0.5))), ((V)(14D)), ((V)(2D)), ((V)(0.2)), ((V)(13D)), ((V)("#f0d49a")), NewObj(3).Put("r", ((V)(0D))).Put("yaw", ((V)(0.25))).Put("noOut", ((V)(1D))).V)));
Call(on_572, V.Undef, GetIdx(SE_574, (-1D)), Arr(Call(ball_14, V.Undef, ((V)((-54D))), ((V)((ToNum(Call(sag_555, V.Undef, ((V)((-54D))))) - 1.5))), ((V)(8D)), ((V)(14D)), ((V)("#e2b45a")), Call(F__32, V.Undef, NewObj(5).Put("sy", ((V)(0.42))).Put("sx", ((V)(1.2))).Put("k", ((V)(4D))).Put("n", ((V)(14D))).Put("shine", ((V)(0D))).V)), Call(ball_14, V.Undef, ((V)((-46D))), Add(Call(sag_555, V.Undef, ((V)((-46D)))), ((V)(3D))), ((V)(2D)), ((V)(8D)), ((V)("#ecc472")), Call(F__32, V.Undef, NewObj(4).Put("sy", ((V)(0.55))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).Put("shine", ((V)(0D))).V)), Call(ball_14, V.Undef, ((V)((-60D))), Add(Call(sag_555, V.Undef, ((V)((-60D)))), ((V)(4D))), ((V)((-2D))), ((V)(6D)), ((V)("#d9a84c")), Call(F__32, V.Undef, NewObj(4).Put("sy", ((V)(0.6))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(0D))).V))));
BC_578 = Call(box_12, V.Undef, ((V)((-58D))), ((V)((by_548 - 3D))), ((V)(((Dp_547 / 2D) + 1.5))), ((V)(20D)), ((V)(18D)), ((V)(3D)), ((V)("#e2b45a")), Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(3D))).V));
InvokeC(o_571, "push", ref _ic[70], BC_578);
Call(on_572, V.Undef, BC_578, Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis663, int _argc656, V i_662, V _a659, V _a660, V _a661, V[] _rest657) => {
return Call(box_12, V.Undef, ((V)(((-66D) + (ToNum(i_662) * 4D)))), ((V)((by_548 - 6D))), ((V)(((Dp_547 / 2D) + 3.2))), ((V)(1D)), ((V)(4D)), ((V)(1D)), ((V)("#c99a40")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)));
PW_579 = Call(pillowZ_20, V.Undef, ((V)(54D)), ((V)((by_548 + 19D))), ((V)((-10D))), ((V)(28D)), ((V)(26D)), ((V)(9D)), ((V)("#efe4cc")), Call(F__32, V.Undef));
PS_580 = Call(slabX_16, V.Undef, ((V)(54D)), ((V)((by_548 + 30D))), ((V)((-5.3))), ((V)(26D)), ((V)(3D)), ((V)(0.6)), ((V)("#7fa4c8")), NewObj(3).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).Put("mat", ((V)("fab"))).V);
Call(tiltAll_41, V.Undef, Arr(PW_579, PS_580), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.18)), Arr(((V)(54D)), ((V)((by_548 + 19D))), ((V)((-10D)))));
InvokeC(o_571, "push", ref _ic[71], PW_579);
Set(CallT(on_572, V.Undef, PW_579, Arr(PS_580)).Get(0), "fn", Arr(((V)((-0.18))), ((V)(0D)), ((V)(1D))));
return o_571;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
PIL33_57 = Arr(Arr(((V)("#f3d27a")), ((V)("#f3ead8"))), Arr(((V)("#f3ead8")), ((V)("#7fb2c9"))), Arr(((V)("#f3ead8")), ((V)("#e98f74"))), Arr(((V)("#f3ead8")), ((V)("#9cbf8a"))), Arr(((V)("#f3d27a")), ((V)("#f3ead8"))));
Set(N_24, "couch16", Fn((V _arrowThis671, int _argc664, V S_670, V _a667, V _a668, V _a669, V[] _rest665) => {
double n_672 = 0;
double SW_673 = 0;
double AW_674 = 0;
double Wd_675 = 0;
double Dp_676 = 0;
double by_677 = 0;
V xs_678 = default;
V PC_679 = default;
n_672 = 3D;
SW_673 = 54D;
AW_674 = 22D;
Wd_675 = ((n_672 * SW_673) + (2D * AW_674));
Dp_676 = 90D;
by_677 = 10D;
xs_678 = Call(rep_28, V.Undef, ((V)(n_672)), Fn((V _arrowThis687, int _argc680, V i_686, V _a683, V _a684, V _a685, V[] _rest681) => {
return ((V)(((((-Wd_675) / 2D) + AW_674) + (SW_673 * ToNum(Add(i_686, ((V)(0.5))))))));
}, 1, "", true));
PC_679 = GetIdx(PIL33_57, (((double)(ToInt32(ToNum(GetC(S_670, "ci", ref _ic[72]))) | ToInt32(0D))) % ToNum(GetC(PIL33_57, "length", ref _ic[73]))));
return NewObj(5).Put("w", ((V)((Wd_675 + 14D)))).Put("d", ((V)((Dp_676 + 6D)))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_678, "map", ref _ic[74], Fn((V _arrowThis695, int _argc688, V x_694, V _a691, V _a692, V _a693, V[] _rest689) => {
return NewObj(3).Put("x", x_694).Put("z", ((V)(8D))).Put("h", ((V)((by_677 + 28D)))).V;
}, 1, "", true))).Put("build", Fn((V _arrowThis703, int _argc696, V P_702, V _a699, V _a700, V _a701, V[] _rest697) => {
V o_704 = default;
V A_705 = default;
V AL_706 = default;
V AD_707 = default;
V WD_708 = default;
double IW_709 = 0;
V on_710 = default;
V ARM_711 = default;
o_704 = Arr();
A_705 = GetC(P_702, "a", ref _ic[75]);
AL_706 = GetC(P_702, "aL", ref _ic[76]);
AD_707 = GetC(P_702, "aD", ref _ic[77]);
WD_708 = ((V)("#b07c48"));
IW_709 = (Wd_675 - (2D * AW_674));
on_710 = Fn((V _arrowThis721, int _argc712, V p_718, V L_719, V fn_720, V _a717, V[] _rest713) => {
return InvokeC(L_719, "map", ref _ic[79], Fn((V _arrowThis729, int _argc722, V k_728, V _a725, V _a726, V _a727, V[] _rest723) => {
Set(k_728, "par", p_718);
if (Truthy(fn_720)) {
Set(k_728, "fn", fn_720);
}
InvokeC(o_704, "push", ref _ic[78], k_728);
return k_728;
return default;
}, 1, "", true));
}, 3, "", true);
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[81], Fn((V _arrowThis741, int _argc730, V _a732, V _a733, V _a734, V _a735, V[] _rest731) => {
V sx_738 = default;
V sz_740 = default;
{ V _t736 = ListOf(_a732);
{ V _t737 = GetIdx(_t736, 0D);
sx_738 = _t737; }
{ V _t739 = GetIdx(_t736, 1D);
sz_740 = _t739; }
}
return InvokeC(o_704, "push", ref _ic[80], Call(cyl_13, V.Undef, ((V)((ToNum(sx_738) * ((Wd_675 / 2D) - 12D)))), ((V)(0D)), ((V)((ToNum(sz_740) * ((Dp_676 / 2D) - 12D)))), ((V)(3.4)), ((V)(by_677)), WD_708, Call(W__30, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(by_677)), ((V)(0D)), ((V)(1.1))))).V)));
}, 1, "", true));
InvokeC(o_704, "push", ref _ic[82], Call(box_12, V.Undef, ((V)(0D)), ((V)(by_677)), ((V)(0D)), ((V)(IW_709)), ((V)(14D)), ((V)((Dp_676 - 4D))), AD_707, Call(F__32, V.Undef, NewObj(2).Put("r", ((V)(10D))).Put("bev", ((V)(4D))).V)));
InvokeC(o_704, "push", ref _ic[83], Call(slab_15, V.Undef, ((V)(0D)), ((V)((by_677 + 14D))), ((V)((((-Dp_676) / 2D) + 9D))), ((V)(IW_709)), ((V)(42D)), ((V)(16D)), A_705, Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(14D))).V)));
InvokeC(xs_678, "forEach", ref _ic[85], Fn((V _arrowThis749, int _argc742, V x_748, V _a745, V _a746, V _a747, V[] _rest743) => {
return InvokeC(o_704, "push", ref _ic[84], Call(pillowY_19, V.Undef, x_748, ((V)((by_677 + 14D))), ((V)(11D)), ((V)((SW_673 - 2D))), ((V)(15D)), ((V)((Dp_676 - 36D))), AL_706, Call(F__32, V.Undef)));
}, 1, "", true));
InvokeC(xs_678, "forEach", ref _ic[87], Fn((V _arrowThis757, int _argc750, V x_756, V _a753, V _a754, V _a755, V[] _rest751) => {
return InvokeC(o_704, "push", ref _ic[86], Call(tilt_40, V.Undef, Call(pillowZ_20, V.Undef, x_756, ((V)((by_677 + 29D))), ((V)((((-Dp_676) / 2D) + 25.5))), ((V)((SW_673 - 3D))), ((V)(34D)), ((V)(14D)), AL_706, Call(F__32, V.Undef)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.07))), Arr(x_756, ((V)((by_677 + 29D))), ((V)((((-Dp_676) / 2D) + 25.5))))));
}, 1, "", true));
ARM_711 = NewObj(0).V;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[89], Fn((V _arrowThis765, int _argc758, V sg_764, V _a761, V _a762, V _a763, V[] _rest759) => {
double x_766 = 0;
double z1_767 = 0;
V dc_768 = default;
x_766 = (ToNum(sg_764) * ((Wd_675 / 2D) - (AW_674 / 2D)));
z1_767 = ((Dp_676 / 2D) - 3D);
InvokeC(o_704, "push", ref _ic[88], SetK(ARM_711, sg_764, Call(slab_15, V.Undef, ((V)(x_766)), ((V)(by_677)), ((V)(0D)), ((V)(AW_674)), ((V)(40D)), ((V)((Dp_676 - 6D))), A_705, Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(((AW_674 / 2D) - 0.5)))).V))));
{ Tup _t769 = CallT(on_710, V.Undef, GetK(ARM_711, sg_764), Arr(Call(disc_18, V.Undef, ((V)(x_766)), ((V)((by_677 + 29D))), ((V)((z1_767 + 0.6))), ((V)(((AW_674 / 2D) - 2.5))), ((V)(0.9)), AD_707, Call(F__32, V.Undef, NewObj(1).Put("n", ((V)(18D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Listed();
dc_768 = _t769.Get(0);
}
Call(on_710, V.Undef, dc_768, Arr(Call(disc_18, V.Undef, ((V)(x_766)), ((V)((by_677 + 29D))), ((V)((z1_767 + 1.5))), ((V)(2.2)), ((V)(0.6)), Call(shade_21, V.Undef, A_705, ((V)(0.7))), NewObj(3).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).Put("mat", ((V)("fab"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[95], Fn((V _arrowThis777, int _argc770, V sg_776, V _a773, V _a774, V _a775, V[] _rest771) => {
double px_778 = 0;
double pz_779 = 0;
double py_780 = 0;
V col_781 = default;
V PW_782 = default;
V L_783 = default;
px_778 = (ToNum(sg_776) * (((Wd_675 / 2D) - AW_674) - 20D));
pz_779 = (((-Dp_676) / 2D) + 40D);
py_780 = (by_677 + 30.6);
col_781 = (LtN(sg_776, 0D) ? GetIdx(PC_679, 0D) : GetIdx(PC_679, 1D));
PW_782 = Call(pillowZ_20, V.Undef, ((V)(px_778)), ((V)(py_780)), ((V)(pz_779)), ((V)(32D)), ((V)(30D)), ((V)(10D)), col_781, Call(F__32, V.Undef));
L_783 = Arr();
if (GtN(sg_776, 0D)) {
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis791, int _argc784, V i_790, V _a787, V _a788, V _a789, V[] _rest785) => {
return InvokeC(L_783, "push", ref _ic[90], Call(ball_14, V.Undef, ((V)((((px_778 - 9D) + ((ToNum(i_790) % 3D) * 9D)) + (GtN(i_790, 2D) ? 4.5 : 0D)))), ((V)(((py_780 + 8D) + (GtN(i_790, 2D) ? 13D : 0D)))), ((V)((pz_779 + 5.3))), ((V)(1.8)), Call(shade_21, V.Undef, col_781, ((V)(0.7))), NewObj(5).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.4))).Put("noOut", ((V)(1D))).Put("shine", ((V)(0D))).V));
}, 1, "", true));
} else {
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _ic[92], Fn((V _arrowThis799, int _argc792, V j_798, V _a795, V _a796, V _a797, V[] _rest793) => {
return InvokeC(L_783, "push", ref _ic[91], Call(slabX_16, V.Undef, ((V)(px_778)), ((V)(((py_780 + 9D) + (ToNum(j_798) * 10D)))), ((V)((pz_779 + 5.2))), ((V)(27D)), ((V)(2.4)), ((V)(0.6)), Call(shade_21, V.Undef, col_781, ((V)(0.78))), NewObj(3).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).Put("mat", ((V)("fab"))).V));
}, 1, "", true));
}
Call(tiltAll_41, V.Undef, Call(tiltAll_41, V.Undef, InvokeC(Arr(PW_782), "concat", ref _ic[93], L_783), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(((-ToNum(sg_776)) * 0.08))), Arr(((V)(px_778)), ((V)(py_780)), ((V)(pz_779)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.08))), Arr(((V)(px_778)), ((V)(py_780)), ((V)(pz_779))));
InvokeC(o_704, "push", ref _ic[94], PW_782);
Call(on_710, V.Undef, PW_782, L_783, Arr(((V)(0D)), ((V)(0.08)), ((V)(1D))));
return default;
}, 1, "", true));
{
double xa_800 = 0;
V THR_801 = default;
V ST_802 = default;
double y0_803 = 0;
V T1_804 = default;
V T2_805 = default;
xa_800 = ((Wd_675 / 2D) - (AW_674 / 2D));
THR_801 = ((V)((SEqS(GetIdx(PC_679, 0D), "#f3d27a") ? "#e98f74" : "#f3d27a")));
ST_802 = Call(shade_21, V.Undef, THR_801, ((V)(0.78)));
y0_803 = (by_677 + 39.6);
{ Tup _t806 = CallT(on_710, V.Undef, GetIdx(ARM_711, 1D), Arr(Call(pillowY_19, V.Undef, ((V)(xa_800)), ((V)(y0_803)), ((V)(6D)), ((V)((AW_674 + 2D))), ((V)(5D)), ((V)(36D)), THR_801, Call(F__32, V.Undef)))).Listed();
T1_804 = _t806.Get(0);
}
{ Tup _t807 = CallT(on_710, V.Undef, T1_804, Arr(Call(pillowY_19, V.Undef, ((V)(xa_800)), ((V)((y0_803 + 4.4))), ((V)(5D)), ((V)((AW_674 - 2D))), ((V)(5D)), ((V)(33D)), Call(mix_22, V.Undef, THR_801, ((V)("#ffffff")), ((V)(0.12))), Call(F__32, V.Undef)))).Listed();
T2_805 = _t807.Get(0);
}
Call(on_710, V.Undef, T2_805, Arr(Call(slabX_16, V.Undef, ((V)(xa_800)), ((V)((y0_803 + 6.6))), ((V)((5D + 16.7))), ((V)((AW_674 - 6D))), ((V)(1.4)), ((V)(0.5)), ST_802, NewObj(3).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).Put("mat", ((V)("fab"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_710, V.Undef, T1_804, Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis815, int _argc808, V i_814, V _a811, V _a812, V _a813, V[] _rest809) => {
return Call(box_12, V.Undef, ((V)(((xa_800 - (AW_674 / 2D)) + ((ToNum(i_814) * AW_674) / 6D)))), ((V)((y0_803 - 1.6))), ((V)((6D + 18.4))), ((V)(1.1)), ((V)(3D)), ((V)(1.1)), ST_802, NewObj(3).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).Put("mat", ((V)("fab"))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}
{
double x_816 = 0;
V RM_817 = default;
x_816 = (((-Wd_675) / 2D) + (AW_674 / 2D));
{ Tup _t818 = CallT(on_710, V.Undef, GetIdx(ARM_711, (-1D)), Arr(Call(box_12, V.Undef, ((V)(x_816)), ((V)((by_677 + 39.6))), ((V)(14D)), ((V)(6D)), ((V)(2.2)), ((V)(16D)), ((V)("#3a3b40")), Call(PL_34, V.Undef, NewObj(2).Put("r", ((V)(1.6))).Put("yaw", ((V)(0.2))).V)))).Listed();
RM_817 = _t818.Get(0);
}
Call(on_710, V.Undef, RM_817, InvokeC(Arr(Arr(((V)("#ff5a4a")), ((V)(0D))), Arr(((V)("#4fd06a")), ((V)(4D))), Arr(((V)("#4fa8ff")), ((V)(8D)))), "map", ref _ic[96], Fn((V _arrowThis830, int _argc819, V _a821, V _a822, V _a823, V _a824, V[] _rest820) => {
V c_827 = default;
V dz_829 = default;
{ V _t825 = ListOf(_a821);
{ V _t826 = GetIdx(_t825, 0D);
c_827 = _t826; }
{ V _t828 = GetIdx(_t825, 1D);
dz_829 = _t828; }
}
return Call(ball_14, V.Undef, ((V)((x_816 + (ToNum(dz_829) * 0.2)))), ((V)((by_677 + 41.8))), Add(((V)(9D)), dz_829), ((V)(0.9)), c_827, NewObj(4).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("sy", ((V)(0.5))).Put("noOut", ((V)(1D))).V);
}, 1, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
}
return o_704;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "loveseat16", Fn((V _arrowThis838, int _argc831, V S_837, V _a834, V _a835, V _a836, V[] _rest832) => {
double n_839 = 0;
double SW_840 = 0;
double AW_841 = 0;
double Wd_842 = 0;
double Dp_843 = 0;
double by_844 = 0;
V xs_845 = default;
V LEA_846 = default;
V LL_847 = default;
V LD_848 = default;
V BTN_849 = default;
V STI_850 = default;
n_839 = 2D;
SW_840 = 60D;
AW_841 = 26D;
Wd_842 = ((n_839 * SW_840) + (2D * AW_841));
Dp_843 = 92D;
by_844 = 21D;
xs_845 = Call(rep_28, V.Undef, ((V)(n_839)), Fn((V _arrowThis858, int _argc851, V i_857, V _a854, V _a855, V _a856, V[] _rest852) => {
return ((V)(((((-Wd_842) / 2D) + AW_841) + (SW_840 * ToNum(Add(i_857, ((V)(0.5))))))));
}, 1, "", true));
LEA_846 = ((V)("#a65a33"));
LL_847 = Call(shade_21, V.Undef, LEA_846, ((V)(1.12)));
LD_848 = Call(shade_21, V.Undef, LEA_846, ((V)(0.8)));
BTN_849 = Call(shade_21, V.Undef, LEA_846, ((V)(0.5)));
STI_850 = Call(shade_21, V.Undef, LEA_846, ((V)(1.4)));
return NewObj(5).Put("w", ((V)((Wd_842 + 6D)))).Put("d", ((V)((Dp_843 + 6D)))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_845, "map", ref _ic[97], Fn((V _arrowThis866, int _argc859, V x_865, V _a862, V _a863, V _a864, V[] _rest860) => {
return NewObj(3).Put("x", x_865).Put("z", ((V)(8D))).Put("h", ((V)(36D))).V;
}, 1, "", true))).Put("build", Fn((V _arrowThis873, int _argc867, V _a869, V _a870, V _a871, V _a872, V[] _rest868) => {
V o_874 = default;
double IW_875 = 0;
V on_876 = default;
V PLN_877 = default;
double bz_878 = 0;
double zf_879 = 0;
double yb_880 = 0;
double yt_881 = 0;
V BF_882 = default;
o_874 = Arr();
IW_875 = (Wd_842 - (2D * AW_841));
on_876 = Fn((V _arrowThis892, int _argc883, V p_889, V L_890, V fn_891, V _a888, V[] _rest884) => {
return InvokeC(L_890, "map", ref _ic[99], Fn((V _arrowThis900, int _argc893, V k_899, V _a896, V _a897, V _a898, V[] _rest894) => {
Set(k_899, "par", p_889);
if (Truthy(fn_891)) {
Set(k_899, "fn", fn_891);
}
InvokeC(o_874, "push", ref _ic[98], k_899);
return k_899;
return default;
}, 1, "", true));
}, 3, "", true);
PLN_877 = Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_842 - 14D))), ((V)(7D)), ((V)((Dp_843 - 16D))), ((V)("#232326")), Call(PL_34, V.Undef, NewObj(1).Put("r", ((V)(3D))).V));
InvokeC(o_874, "push", ref _ic[100], PLN_877);
Call(on_876, V.Undef, PLN_877, Arr(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(1.6)), ((V)(((Dp_843 / 2D) - 7.6))), ((V)((Wd_842 - 18D))), ((V)(1.8)), ((V)(0.6)), ((V)("#ffc870")), Call(em_29, V.Undef))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_874, "push", ref _ic[101], Call(box_12, V.Undef, ((V)(0D)), ((V)(7D)), ((V)(0D)), ((V)(IW_875)), ((V)(14D)), ((V)((Dp_843 - 4D))), LD_848, Call(L__33, V.Undef, NewObj(3).Put("r", ((V)(10D))).Put("bev", ((V)(4D))).Put("soft", ((V)(1D))).V)));
InvokeC(xs_845, "forEach", ref _ic[103], Fn((V _arrowThis908, int _argc901, V x_907, V _a904, V _a905, V _a906, V[] _rest902) => {
V SC_909 = default;
SC_909 = Call(pillowY_19, V.Undef, x_907, ((V)(by_844)), ((V)(10D)), ((V)((SW_840 - 2D))), ((V)(15D)), ((V)((Dp_843 - 34D))), LL_847, Call(L__33, V.Undef, NewObj(1).Put("soft", ((V)(1D))).V));
InvokeC(o_874, "push", ref _ic[102], SC_909);
Call(on_876, V.Undef, SC_909, Arr(Call(slabX_16, V.Undef, x_907, ((V)((by_844 + 8D))), ((V)(39.3)), ((V)((SW_840 - 12D))), ((V)(0.7)), ((V)(0.6)), STI_850, NewObj(3).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).Put("mat", ((V)("lea"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
bz_878 = (((-Dp_843) / 2D) + 10D);
zf_879 = (-20D);
yb_880 = 32D;
yt_881 = 72D;
BF_882 = Call(slab_15, V.Undef, ((V)(0D)), ((V)(by_844)), ((V)(bz_878)), ((V)(IW_875)), ((V)(59D)), ((V)(16D)), LEA_846, Call(L__33, V.Undef, NewObj(2).Put("r", ((V)(14D))).Put("soft", ((V)(1D))).V));
InvokeC(o_874, "push", ref _ic[104], BF_882);
Call(on_876, V.Undef, BF_882, Arr(Call(slabX_16, V.Undef, ((V)(0D)), ((V)((by_844 + 58.4))), ((V)((bz_878 + 4D))), ((V)((IW_875 - 16D))), ((V)(0.7)), ((V)(0.6)), STI_850, NewObj(3).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).Put("mat", ((V)("lea"))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(xs_845, "forEach", ref _ic[109], Fn((V _arrowThis917, int _argc910, V x_916, V _a913, V _a914, V _a915, V[] _rest911) => {
V BC_918 = default;
V T_919 = default;
double PX_920 = 0;
V rows_921 = default;
BC_918 = Call(slab_15, V.Undef, x_916, ((V)(yb_880)), ((V)((zf_879 - 4D))), ((V)((SW_840 - 3D))), ((V)((yt_881 - yb_880))), ((V)(8D)), LD_848, Call(L__33, V.Undef, NewObj(2).Put("r", ((V)(7D))).Put("soft", ((V)(1D))).V));
T_919 = Arr();
InvokeC(o_874, "push", ref _ic[105], BC_918);
PX_920 = 13D;
rows_921 = Arr(((V)(43D)), ((V)(53.5)), ((V)(64D)));
InvokeC(rows_921, "forEach", ref _ic[107], Fn((V _arrowThis930, int _argc922, V y_928, V j_929, V _a926, V _a927, V[] _rest923) => {
double odd_931 = 0;
double nI_932 = 0;
odd_931 = (ToNum(j_929) % 2D);
nI_932 = (NumTruthy(odd_931) ? 3D : 4D);
Call(rep_28, V.Undef, ((V)(nI_932)), Fn((V _arrowThis940, int _argc933, V i_939, V _a936, V _a937, V _a938, V[] _rest934) => {
V px_941 = default;
px_941 = Add(x_916, ((V)(((ToNum(i_939) - ((nI_932 - 1D) / 2D)) * PX_920))));
InvokeC(T_919, "push", ref _ic[106], Call(ball_14, V.Undef, px_941, y_928, ((V)(zf_879)), ((V)(6.4)), (((ToNum(i_939) % 2D) == (odd_931 % 2D)) ? LL_847 : Call(shade_21, V.Undef, LL_847, ((V)(0.96)))), Call(L__33, V.Undef, NewObj(7).Put("sx", ((V)(1.18))).Put("sy", ((V)(1D))).Put("sz", ((V)(0.4))).Put("k", ((V)(4D))).Put("n", ((V)(14D))).Put("shine", ((V)(0.5))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
Call(on_876, V.Undef, BC_918, T_919, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(rep_28, V.Undef, ((V)(2D)), Fn((V _arrowThis949, int _argc942, V j_948, V _a945, V _a946, V _a947, V[] _rest943) => {
double y_950 = 0;
y_950 = (ToNum(Add(GetK(rows_921, j_948), GetK(rows_921, Add(j_948, ((V)(1D)))))) / 2D);
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis958, int _argc951, V i_957, V _a954, V _a955, V _a956, V[] _rest952) => {
return Call(on_876, V.Undef, BC_918, Arr(Call(ball_14, V.Undef, Add(x_916, ((V)(((ToNum(i_957) - 1D) * PX_920)))), ((V)(y_950)), ((V)((zf_879 + 2.3))), ((V)(1.3)), BTN_849, NewObj(5).Put("sz", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).Put("mat", ((V)("lea"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[108], Fn((V _arrowThis966, int _argc959, V sg_965, V _a962, V _a963, V _a964, V[] _rest960) => {
return Call(on_876, V.Undef, BC_918, Arr(Call(ball_14, V.Undef, Add(x_916, ((V)(((ToNum(sg_965) * 1.5) * PX_920)))), GetIdx(rows_921, 1D), ((V)((zf_879 + 2.3))), ((V)(1.3)), BTN_849, NewObj(5).Put("sz", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).Put("mat", ((V)("lea"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[113], Fn((V _arrowThis974, int _argc967, V sg_973, V _a970, V _a971, V _a972, V[] _rest968) => {
double x_975 = 0;
double z_976 = 0;
V AB_977 = default;
V CP_978 = default;
x_975 = (ToNum(sg_973) * ((Wd_842 / 2D) - (AW_841 / 2D)));
z_976 = ((Dp_843 / 2D) - 16D);
AB_977 = Call(box_12, V.Undef, ((V)(x_975)), ((V)(7D)), ((V)(0D)), ((V)(AW_841)), ((V)(35D)), ((V)((Dp_843 - 6D))), LEA_846, Call(L__33, V.Undef, NewObj(2).Put("r", ((V)(8D))).Put("soft", ((V)(1D))).V));
CP_978 = Call(box_12, V.Undef, ((V)(x_975)), ((V)(42D)), ((V)(0D)), ((V)(AW_841)), ((V)(5D)), ((V)((Dp_843 - 4D))), LL_847, Call(L__33, V.Undef, NewObj(3).Put("r", ((V)(6D))).Put("bev", ((V)(2.5))).Put("soft", ((V)(1D))).V));
InvokeC(o_874, "push", ref _ic[110], AB_977, CP_978);
Call(on_876, V.Undef, AB_977, Arr(Call(slabX_16, V.Undef, ((V)(x_975)), ((V)(30D)), ((V)(((Dp_843 / 2D) - 2.6))), ((V)((AW_841 - 6D))), ((V)(0.7)), ((V)(0.6)), STI_850, NewObj(3).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).Put("mat", ((V)("lea"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_876, V.Undef, CP_978, InvokeC(Arr(Call(cyl_13, V.Undef, ((V)(x_975)), ((V)(46.6)), ((V)(z_976)), ((V)(6D)), ((V)(0.5)), ((V)("#7fd8ff")), Call(em_29, V.Undef, NewObj(1).Put("n", ((V)(16D))).V))), "concat", ref _ic[111], Call(holder_56, V.Undef, ((V)(x_975)), ((V)(46.8)), ((V)(z_976)), ((V)(5D)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
if (GtN(sg_973, 0D)) {
V c0_979 = default;
V cr_980 = default;
{ V _t981 = Call(cup_55, V.Undef, ((V)(x_975)), ((V)(47D)), ((V)(z_976)), ((V)(4D)), ((V)(12D)), ((V)("#d9363b")));
{ V _t982 = ListOf(_t981);
{ V _t983 = GetIdx(_t982, 0D);
c0_979 = _t983; }
cr_980 = RestFrom(_t982, 1);
} }
InvokeC(o_874, "push", ref _ic[112], c0_979);
Call(on_876, V.Undef, c0_979, cr_980);
}
return default;
}, 1, "", true));
return o_874;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "recliner16", Fn((V _arrowThis991, int _argc984, V S_990, V _a987, V _a988, V _a989, V[] _rest985) => {
double n_992 = 0;
double SW_993 = 0;
double CW_994 = 0;
double EW_995 = 0;
double Wd_996 = 0;
double Dp_997 = 0;
double by_998 = 0;
V LEA_999 = default;
V LL_1000 = default;
V LD_1001 = default;
V STI_1002 = default;
V xs_1003 = default;
V cxs_1004 = default;
V rec_1005 = default;
n_992 = 3D;
SW_993 = 56D;
CW_994 = 18D;
EW_995 = 20D;
Wd_996 = (((n_992 * SW_993) + ((n_992 - 1D) * CW_994)) + (2D * EW_995));
Dp_997 = 96D;
by_998 = 12D;
LEA_999 = ((V)("#b8703e"));
LL_1000 = Call(shade_21, V.Undef, LEA_999, ((V)(1.12)));
LD_1001 = Call(shade_21, V.Undef, LEA_999, ((V)(0.78)));
STI_1002 = Call(shade_21, V.Undef, LEA_999, ((V)(1.45)));
xs_1003 = Call(rep_28, V.Undef, ((V)(n_992)), Fn((V _arrowThis1013, int _argc1006, V i_1012, V _a1009, V _a1010, V _a1011, V[] _rest1007) => {
return ((V)((((((-Wd_996) / 2D) + EW_995) + (SW_993 / 2D)) + (ToNum(i_1012) * (SW_993 + CW_994)))));
}, 1, "", true));
cxs_1004 = Call(rep_28, V.Undef, ((V)((n_992 - 1D))), Fn((V _arrowThis1021, int _argc1014, V i_1020, V _a1017, V _a1018, V _a1019, V[] _rest1015) => {
return Add(Add(GetK(xs_1003, i_1020), ((V)((SW_993 / 2D)))), ((V)((CW_994 / 2D))));
}, 1, "", true));
rec_1005 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
return NewObj(5).Put("w", ((V)((Wd_996 + 6D)))).Put("d", ((V)((Dp_997 + 30D)))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_1003, "map", ref _ic[114], Fn((V _arrowThis1030, int _argc1022, V x_1028, V i_1029, V _a1026, V _a1027, V[] _rest1023) => {
return NewObj(3).Put("x", x_1028).Put("z", ((V)((Truthy(GetK(rec_1005, i_1029)) ? 4D : 8D)))).Put("h", ((V)((by_998 + 28D)))).V;
}, 2, "", true))).Put("build", Fn((V _arrowThis1037, int _argc1031, V _a1033, V _a1034, V _a1035, V _a1036, V[] _rest1032) => {
V o_1038 = default;
V on_1039 = default;
o_1038 = Arr();
on_1039 = Fn((V _arrowThis1049, int _argc1040, V p_1046, V L_1047, V fn_1048, V _a1045, V[] _rest1041) => {
return InvokeC(L_1047, "map", ref _ic[116], Fn((V _arrowThis1057, int _argc1050, V k_1056, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
Set(k_1056, "par", p_1046);
if (Truthy(fn_1048)) {
Set(k_1056, "fn", fn_1048);
}
InvokeC(o_1038, "push", ref _ic[115], k_1056);
return k_1056;
return default;
}, 1, "", true));
}, 3, "", true);
InvokeC(o_1038, "push", ref _ic[117], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_996 - 10D))), ((V)(by_998)), ((V)((Dp_997 - 14D))), ((V)("#2b2320")), Call(PL_34, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)));
InvokeC(xs_1003, "forEach", ref _ic[123], Fn((V _arrowThis1066, int _argc1058, V x_1064, V i_1065, V _a1062, V _a1063, V[] _rest1059) => {
V r_1067 = default;
V SB_1068 = default;
V SP_1069 = default;
double th_1070 = 0;
V piv_1071 = default;
V BK_1072 = default;
V CU_1073 = default;
V HD_1074 = default;
V ST_1075 = default;
V fn_1076 = default;
r_1067 = GetK(rec_1005, i_1065);
SB_1068 = Call(box_12, V.Undef, x_1064, ((V)(by_998)), ((V)(4.5)), ((V)((SW_993 - 2D))), ((V)(15D)), ((V)((Dp_997 - 15D))), LD_1001, Call(L__33, V.Undef, NewObj(3).Put("r", ((V)(8D))).Put("bev", ((V)(3D))).Put("soft", ((V)(1D))).V));
SP_1069 = Call(pillowY_19, V.Undef, x_1064, ((V)((by_998 + 15D))), ((V)((Truthy(r_1067) ? 1.5 : 8D))), ((V)((SW_993 - 4D))), ((V)(14D)), ((V)((Truthy(r_1067) ? 75D : (Dp_997 - 34D)))), LL_1000, Call(L__33, V.Undef));
InvokeC(o_1038, "push", ref _ic[118], SB_1068, SP_1069);
Call(on_1039, V.Undef, SP_1069, Arr(Call(slabX_16, V.Undef, x_1064, ((V)((by_998 + 22D))), ((V)(37.3)), ((V)((SW_993 - 12D))), ((V)(0.7)), ((V)(0.6)), STI_1002, NewObj(3).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).Put("mat", ((V)("lea"))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
th_1070 = (Truthy(r_1067) ? (-0.42) : (-0.06));
piv_1071 = Arr(x_1064, ((V)(by_998)), ((V)((((-Dp_997) / 2D) + 2D))));
BK_1072 = Call(slab_15, V.Undef, x_1064, ((V)(by_998)), ((V)((((-Dp_997) / 2D) + 7D))), ((V)((SW_993 - 2D))), ((V)((Truthy(r_1067) ? 66D : 72D))), ((V)(10D)), LD_1001, Call(L__33, V.Undef, NewObj(3).Put("r", ((V)(16D))).Put("rb", ((V)(4D))).Put("soft", ((V)(1D))).V));
CU_1073 = Call(pillowZ_20, V.Undef, x_1064, ((V)((by_998 + 18D))), ((V)((((-Dp_997) / 2D) + 18D))), ((V)((SW_993 - 8D))), ((V)(42D)), ((V)(12D)), LEA_999, Call(L__33, V.Undef));
HD_1074 = Call(pillowZ_20, V.Undef, x_1064, ((V)((by_998 + 60D))), ((V)((((-Dp_997) / 2D) + 18.5))), ((V)((SW_993 - 12D))), ((V)(12D)), ((V)(11D)), LL_1000, Call(L__33, V.Undef));
ST_1075 = Call(slabX_16, V.Undef, x_1064, ((V)((by_998 + 38D))), ((V)((((-Dp_997) / 2D) + 24.4))), ((V)((SW_993 - 14D))), ((V)(0.7)), ((V)(0.6)), STI_1002, NewObj(3).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).Put("mat", ((V)("lea"))).V);
Call(tiltAll_41, V.Undef, Arr(BK_1072, CU_1073, HD_1074, ST_1075), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(th_1070)), piv_1071);
InvokeC(o_1038, "push", ref _ic[119], BK_1072);
fn_1076 = Arr(((V)(0D)), ((V)(FdLibm.Sin((-th_1070)))), ((V)(FdLibm.Cos(th_1070))));
if (Truthy(r_1067)) {
Call(on_1039, V.Undef, BK_1072, Arr(CU_1073, HD_1074), fn_1076);
} else {
InvokeC(o_1038, "push", ref _ic[120], CU_1073, HD_1074);
}
Call(on_1039, V.Undef, CU_1073, Arr(ST_1075), fn_1076);
if (Truthy(r_1067)) {
V FR_1077 = default;
FR_1077 = Call(tilt_40, V.Undef, Call(box_12, V.Undef, x_1064, ((V)((by_998 + 5D))), ((V)(((Dp_997 / 2D) + 10D))), ((V)((SW_993 - 6D))), ((V)(7D)), ((V)(24D)), LEA_999, Call(L__33, V.Undef, NewObj(2).Put("r", ((V)(4D))).Put("soft", ((V)(1D))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.1)), Arr(x_1064, ((V)((by_998 + 5D))), ((V)(((Dp_997 / 2D) - 2D)))));
Call(on_1039, V.Undef, SB_1068, InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[121], Fn((V _arrowThis1085, int _argc1078, V sg_1084, V _a1081, V _a1082, V _a1083, V[] _rest1079) => {
return Call(rod_44, V.Undef, Arr(Add(x_1064, ((V)((ToNum(sg_1084) * 20D)))), ((V)((by_998 + 4D))), ((V)(((Dp_997 / 2D) - 4D)))), Arr(Add(x_1064, ((V)((ToNum(sg_1084) * 20D)))), ((V)((by_998 + 6D))), ((V)(((Dp_997 / 2D) + 6D)))), ((V)(1D)), ((V)("#9aa0a6")), Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(6D))).V));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_1038, "push", ref _ic[122], FR_1077);
} else {
Call(on_1039, V.Undef, SB_1068, Arr(Call(slabX_16, V.Undef, x_1064, ((V)((by_998 + 4D))), ((V)(((Dp_997 / 2D) - 3.2))), ((V)((SW_993 - 8D))), ((V)(0.8)), ((V)(0.8)), Call(shade_21, V.Undef, LEA_999, ((V)(0.6))), NewObj(2).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}
return default;
}, 2, "", true));
InvokeC(cxs_1004, "forEach", ref _ic[129], Fn((V _arrowThis1094, int _argc1086, V x_1092, V i_1093, V _a1090, V _a1091, V[] _rest1087) => {
double z_1095 = 0;
V CB_1096 = default;
V CP_1097 = default;
z_1095 = ((Dp_997 / 2D) - 18D);
CB_1096 = Call(box_12, V.Undef, x_1092, ((V)(by_998)), ((V)(0D)), ((V)(CW_994)), ((V)(24D)), ((V)((Dp_997 - 12D))), LD_1001, Call(L__33, V.Undef, NewObj(2).Put("r", ((V)(5D))).Put("soft", ((V)(1D))).V));
CP_1097 = Call(box_12, V.Undef, x_1092, ((V)((by_998 + 24D))), ((V)(0D)), ((V)(CW_994)), ((V)(5D)), ((V)((Dp_997 - 10D))), LEA_999, Call(L__33, V.Undef, NewObj(3).Put("r", ((V)(4D))).Put("bev", ((V)(2D))).Put("soft", ((V)(1D))).V));
InvokeC(o_1038, "push", ref _ic[124], CB_1096, CP_1097);
Call(on_1039, V.Undef, CP_1097, InvokeC(Arr(Call(slabX_16, V.Undef, x_1092, ((V)((by_998 + 29.1))), ((V)((-4D))), ((V)((CW_994 - 3D))), ((V)(0.3)), ((V)(0.6)), Call(shade_21, V.Undef, LEA_999, ((V)(0.55))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(cyl_13, V.Undef, x_1092, ((V)((by_998 + 29.2))), ((V)(z_1095)), ((V)(6.2)), ((V)(0.5)), ((V)("#5fc8ff")), Call(em_29, V.Undef, NewObj(1).Put("n", ((V)(16D))).V))), "concat", ref _ic[125], Call(holder_56, V.Undef, x_1092, ((V)((by_998 + 29.4))), ((V)(z_1095)), ((V)(5.2)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_1039, V.Undef, CB_1096, Arr(Call(ball_14, V.Undef, x_1092, ((V)((by_998 + 18D))), ((V)(((Dp_997 / 2D) - 6.5))), ((V)(1D)), ((V)("#5fc8ff")), Call(em_29, V.Undef, NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
if (SEqN(i_1093, 0D)) {
V c0_1098 = default;
V cr_1099 = default;
{ V _t1100 = Call(cup_55, V.Undef, x_1092, ((V)((by_998 + 29D))), ((V)(z_1095)), ((V)(4D)), ((V)(12D)), ((V)("#3a8fd8")));
{ V _t1101 = ListOf(_t1100);
{ V _t1102 = GetIdx(_t1101, 0D);
c0_1098 = _t1102; }
cr_1099 = RestFrom(_t1101, 1);
} }
InvokeC(o_1038, "push", ref _ic[126], c0_1098);
Call(on_1039, V.Undef, c0_1098, cr_1099);
} else {
V BU_1103 = default;
BU_1103 = Call(cyl_13, V.Undef, x_1092, ((V)((by_998 + 29D))), ((V)(z_1095)), ((V)(4.6)), ((V)(9D)), ((V)("#ffffff")), Call(PL_34, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V));
InvokeC(o_1038, "push", ref _ic[127], BU_1103);
Call(on_1039, V.Undef, BU_1103, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[128], Fn((V _arrowThis1111, int _argc1104, V k_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
return Call(rod_44, V.Undef, Arr(((V)(((ToNum(x_1092) - 3.4) + (ToNum(k_1110) * 3.4)))), ((V)((by_998 + 29.2))), ((V)((z_1095 + 4D)))), Arr(((V)(((ToNum(x_1092) - 4D) + (ToNum(k_1110) * 4D)))), ((V)((by_998 + 37.8))), ((V)((z_1095 + 4.4)))), ((V)(0.9)), ((V)("#d9363b")), Call(PL_34, V.Undef, NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis1119, int _argc1112, V k_1118, V _a1115, V _a1116, V _a1117, V[] _rest1113) => {
return Call(on_1039, V.Undef, BU_1103, Call(kern_54, V.Undef, ((V)(((ToNum(x_1092) - 3D) + ((ToNum(k_1118) % 3D) * 3D)))), ((V)(((by_998 + 37.8) + (GtN(k_1118, 2D) ? 1.6 : 0D)))), ((V)(((z_1095 - 1.5) + (GtN(k_1118, 2D) ? 3D : 0D)))), ((V)(1.5)), k_1118));
}, 1, "", true));
}
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[132], Fn((V _arrowThis1127, int _argc1120, V sg_1126, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
double x_1128 = 0;
V AB_1129 = default;
x_1128 = (ToNum(sg_1126) * ((Wd_996 / 2D) - (EW_995 / 2D)));
AB_1129 = Call(box_12, V.Undef, ((V)(x_1128)), ((V)(by_998)), ((V)(0D)), ((V)(EW_995)), ((V)(26D)), ((V)((Dp_997 - 8D))), LEA_999, Call(L__33, V.Undef, NewObj(2).Put("r", ((V)(8D))).Put("soft", ((V)(1D))).V));
InvokeC(o_1038, "push", ref _ic[130], AB_1129, Call(box_12, V.Undef, ((V)(x_1128)), ((V)((by_998 + 26D))), ((V)(0D)), ((V)(EW_995)), ((V)(5D)), ((V)((Dp_997 - 6D))), LL_1000, Call(L__33, V.Undef, NewObj(3).Put("r", ((V)(5D))).Put("bev", ((V)(2D))).Put("soft", ((V)(1D))).V)));
Call(on_1039, V.Undef, AB_1129, InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[131], Fn((V _arrowThis1137, int _argc1130, V k_1136, V _a1133, V _a1134, V _a1135, V[] _rest1131) => {
return Call(ball_14, V.Undef, ((V)((x_1128 - (ToNum(sg_1126) * 4D)))), ((V)(((by_998 + 20D) - (ToNum(k_1136) * 5D)))), ((V)(((Dp_997 / 2D) - 4.2))), ((V)(1.3)), ((V)("#c9ced3")), Call(M__31, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.5))).V));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
return o_1038;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
egg_58 = Fn((V _arrowThis1153, int _argc1138, V x_1144, V y0_1145, V z_1146, V rx_1147, V[] _rest1139) => {
double ox_1154 = 0;
double oy_1155 = 0;
V oc_1156 = default;
V fz_1157 = default;
V ry_1148 = default;
V rz_1149 = default;
V SH_1150 = default;
V ID_1151 = default;
V o_1152 = default;
ry_1148 = (_argc1138 > 4 ? _rest1139[0] : V.Undef);
rz_1149 = (_argc1138 > 5 ? _rest1139[1] : V.Undef);
SH_1150 = (_argc1138 > 6 ? _rest1139[2] : V.Undef);
ID_1151 = (_argc1138 > 7 ? _rest1139[3] : V.Undef);
o_1152 = (_argc1138 > 8 ? _rest1139[4] : V.Undef);
o_1152 = (o_1152 is var _t1158 && Truthy(_t1158) ? _t1158 : NewObj(0).V);
ox_1154 = (ToNum(rx_1147) * ToNum((GetC(o_1152, "ow", ref _ic[133]) is var _t1159 && Truthy(_t1159) ? _t1159 : ((V)(0.76)))));
oy_1155 = (ToNum(ry_1148) * ToNum((GetC(o_1152, "oh", ref _ic[134]) is var _t1160 && Truthy(_t1160) ? _t1160 : ((V)(0.62)))));
oc_1156 = Add(y0_1145, ((V)((ToNum(ry_1148) * ToNum((GetC(o_1152, "oc", ref _ic[135]) is var _t1161 && Truthy(_t1161) ? _t1161 : ((V)(0.9))))))));
fz_1157 = Add(z_1146, ((V)((ToNum(rz_1149) * 0.58))));
return NewObj(6).Put("shell", Arr(Call(ball_14, V.Undef, x_1144, y0_1145, z_1146, rx_1147, SH_1150, Call(G__35, V.Undef, NewObj(4).Put("sy", ((V)((ToNum(ry_1148) / ToNum(rx_1147))))).Put("sz", ((V)((ToNum(rz_1149) / ToNum(rx_1147))))).Put("k", ((V)(9D))).Put("n", ((V)(24D))).V)))).Put("part", Arr(Call(ball_14, V.Undef, x_1144, ((V)((ToNum(oc_1156) - oy_1155))), fz_1157, ((V)(ox_1154)), ID_1151, NewObj(7).Put("sy", ((V)((oy_1155 / ox_1154)))).Put("sz", ((V)(((ToNum(rz_1149) * 0.4) / ox_1154)))).Put("k", ((V)(7D))).Put("n", ((V)(22D))).Put("part", ((V)(1D))).Put("mat", ((V)("fab"))).Put("shine", ((V)(0D))).V))).Put("oc", oc_1156).Put("ox", ((V)(ox_1154))).Put("oy", ((V)(oy_1155))).Put("fz", Add(fz_1157, ((V)((ToNum(rz_1149) * 0.4))))).V;
return default;
}, 9, "", true);
partOf_59 = Fn((V _arrowThis1169, int _argc1162, V L_1168, V _a1165, V _a1166, V _a1167, V[] _rest1163) => {
return InvokeC(L_1168, "map", ref _ic[136], Fn((V _arrowThis1177, int _argc1170, V S_1176, V _a1173, V _a1174, V _a1175, V[] _rest1171) => {
Set(S_1176, "part", ((V)(1D)));
return S_1176;
return default;
}, 1, "", true));
}, 1, "", true);
Set(N_24, "pods16", Fn((V _arrowThis1185, int _argc1178, V S_1184, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
double n_1186 = 0;
double R_1187 = 0;
double CW_1188 = 0;
double Wd_1189 = 0;
double by_1190 = 0;
V xs_1191 = default;
V cxs_1192 = default;
V SH_1193 = default;
double TL_1194 = 0;
n_1186 = 3D;
R_1187 = 30D;
CW_1188 = 18D;
Wd_1189 = (((n_1186 * 2D) * R_1187) + ((n_1186 - 1D) * CW_1188));
by_1190 = 14D;
xs_1191 = Call(rep_28, V.Undef, ((V)(n_1186)), Fn((V _arrowThis1202, int _argc1195, V i_1201, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
return ((V)(((((-Wd_1189) / 2D) + R_1187) + (ToNum(i_1201) * ((2D * R_1187) + CW_1188)))));
}, 1, "", true));
cxs_1192 = Call(rep_28, V.Undef, ((V)((n_1186 - 1D))), Fn((V _arrowThis1210, int _argc1203, V i_1209, V _a1206, V _a1207, V _a1208, V[] _rest1204) => {
return Add(Add(GetK(xs_1191, i_1209), ((V)(R_1187))), ((V)((CW_1188 / 2D))));
}, 1, "", true));
SH_1193 = ((V)("#f2f4f8"));
TL_1194 = (-0.32);
return NewObj(8).Put("w", ((V)((Wd_1189 + 8D)))).Put("d", ((V)(((2D * R_1187) + 14D)))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_1191, "map", ref _ic[137], Fn((V _arrowThis1218, int _argc1211, V x_1217, V _a1214, V _a1215, V _a1216, V[] _rest1212) => {
return NewObj(3).Put("x", x_1217).Put("z", ((V)(12D))).Put("h", ((V)((by_1190 + 22D)))).V;
}, 1, "", true))).Put("anim", Call(bobA_49, V.Undef, ((V)(4D)), ((V)(3.6)))).Put("pad", Arr(((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0D)))).Put("build", Fn((V _arrowThis1226, int _argc1219, V P_1225, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
V o_1227 = default;
V IN_1228 = default;
V IL_1229 = default;
V ID_1230 = default;
o_1227 = Arr();
IN_1228 = GetC(P_1225, "a", ref _ic[138]);
IL_1229 = GetC(P_1225, "aL", ref _ic[139]);
ID_1230 = Call(shade_21, V.Undef, GetC(P_1225, "aD", ref _ic[140]), ((V)(0.8)));
InvokeC(xs_1191, "forEach", ref _ic[148], Fn((V _arrowThis1238, int _argc1231, V x_1237, V _a1234, V _a1235, V _a1236, V[] _rest1232) => {
V E_1239 = default;
V piv_1240 = default;
V cz_1241 = default;
V L_1242 = default;
E_1239 = Call(egg_58, V.Undef, x_1237, ((V)((by_1190 - 6D))), ((V)(0D)), ((V)(R_1187)), ((V)(38D)), ((V)(R_1187)), SH_1193, ID_1230, NewObj(3).Put("ow", ((V)(0.74))).Put("oh", ((V)(0.6))).Put("oc", ((V)(0.92))).V);
piv_1240 = Arr(x_1237, ((V)(by_1190)), ((V)(0D)));
cz_1241 = GetC(E_1239, "fz", ref _ic[141]);
L_1242 = InvokeC(GetC(E_1239, "shell", ref _ic[143]), "concat", ref _ic[144], GetC(E_1239, "part", ref _ic[142]), Call(partOf_59, V.Undef, Arr(Call(pillowY_19, V.Undef, x_1237, ((V)((by_1190 + 6D))), ((V)((ToNum(cz_1241) - 2D))), ((V)(38D)), ((V)(11D)), ((V)(20D)), IL_1229, Call(L__33, V.Undef)), Call(pillowZ_20, V.Undef, x_1237, ((V)((by_1190 + 14D))), ((V)((ToNum(cz_1241) - 5D))), ((V)(36D)), ((V)(34D)), ((V)(7D)), IN_1228, Call(L__33, V.Undef)), Call(pillowZ_20, V.Undef, x_1237, ((V)((by_1190 + 44D))), ((V)((ToNum(cz_1241) - 6D))), ((V)(24D)), ((V)(10D)), ((V)(6D)), IL_1229, Call(L__33, V.Undef)), Call(ball_14, V.Undef, x_1237, ((V)((by_1190 + 53D))), ((V)((ToNum(cz_1241) - 9D))), ((V)(2.4)), ((V)("#7ff0ff")), Call(em_29, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("part", ((V)(1D))).V)))));
InvokeC(Call(tiltAll_41, V.Undef, L_1242, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TL_1194)), piv_1240), "forEach", ref _ic[146], Fn((V _arrowThis1250, int _argc1243, V s_1249, V _a1246, V _a1247, V _a1248, V[] _rest1244) => {
return InvokeC(o_1227, "push", ref _ic[145], s_1249);
}, 1, "", true));
InvokeC(o_1227, "push", ref _ic[147], Call(cyl_13, V.Undef, x_1237, ((V)((by_1190 - 9D))), ((V)(0D)), ((V)(10D)), ((V)(1.4)), ((V)("#8ff6ff")), Call(em_29, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
return default;
}, 1, "", true));
InvokeC(cxs_1192, "forEach", ref _ic[151], Fn((V _arrowThis1259, int _argc1251, V x_1257, V i_1258, V _a1255, V _a1256, V[] _rest1252) => {
InvokeC(o_1227, "push", ref _ic[149], Call(cyl_13, V.Undef, x_1257, ((V)((by_1190 - 4D))), ((V)(6D)), ((V)(7D)), ((V)(30D)), SH_1193, Call(G__35, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_13, V.Undef, x_1257, ((V)((by_1190 + 26D))), ((V)(6D)), ((V)(7.4)), ((V)(1D)), ((V)("#7ff0ff")), Call(em_29, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_13, V.Undef, x_1257, ((V)((by_1190 + 26.6))), ((V)(6D)), ((V)(5D)), ((V)(0.6)), ((V)("#1a1d2a")), NewObj(1).Put("n", ((V)(14D))).V));
InvokeC(o_1227, "push", ref _ic[150], Call(cyl_13, V.Undef, x_1257, ((V)((by_1190 + 27D))), ((V)(6D)), ((V)(3D)), ((V)(9D)), ((V)("#bfefff")), NewObj(3).Put("n", ((V)(12D))).Put("op", ((V)(0.55))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_13, V.Undef, x_1257, ((V)((by_1190 + 27.4))), ((V)(6D)), ((V)(2.5)), ((V)(6D)), ((V)((Truthy(i_1258) ? "#ff6fae" : "#7ff0ff"))), Call(em_29, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("op", ((V)(0.85))).V)), Call(rod_44, V.Undef, Arr(x_1257, ((V)((by_1190 + 36D))), ((V)(6D))), Arr(Add(x_1257, ((V)(1.4))), ((V)((by_1190 + 42D))), ((V)(5D))), ((V)(0.5)), ((V)("#ffffff")), Call(PL_34, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)));
return default;
}, 2, "", true));
return o_1227;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis1267, int _argc1260, V c_1266, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
JsStrBuf u_1268 = null;
u_1268 = new JsStrBuf("<defs><radialGradient id=\"p16hv\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.85\"/><stop offset=\"0.55\" stop-color=\"#5fd8ff\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#5fd8ff\" stop-opacity=\"0\"/></radialGradient></defs>");
InvokeC(xs_1191, "forEach", ref _ic[159], Fn((V _arrowThis1277, int _argc1269, V x_1275, V i_1276, V _a1273, V _a1274, V[] _rest1270) => {
u_1268.V(Add(Call(fxEll_50, V.Undef, c_1266, x_1275, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)("url(#p16hv)")), Call(an_48, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(3.6)), ((V)(((-ToNum(i_1276)) * 0.4))))), Call(fxEll_50, V.Undef, c_1266, x_1275, ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(JsStrBuf.Begin().S("none\" stroke=\"#8ff6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(GetC(c_1266, "k", ref _ic[152]))))))).S("\" stroke-opacity=\"0.8").End())), Add(Add(Call(an_48, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((8D * ToNum(GetC(c_1266, "k", ref _ic[153]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((30D * ToNum(GetC(c_1266, "k", ref _ic[154]))))))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1276)) * 0.8)))), Call(an_48, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((8D * ToNum(GetC(c_1266, "k", ref _ic[155]))) * ToNum(GetC(X_9, "SA", ref _ic[156]))))))).S(";").V(Call(f1_23, V.Undef, ((V)(((30D * ToNum(GetC(c_1266, "k", ref _ic[157]))) * ToNum(GetC(X_9, "SA", ref _ic[158]))))))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1276)) * 0.8))))), Call(an_48, V.Undef, ((V)("stroke-opacity")), ((V)("0.9;0")), ((V)(2.4)), ((V)(((-ToNum(i_1276)) * 0.8))))))));
return default;
}, 2, "", true));
return NewObj(1).Put("under", ((V)(u_1268.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "royal16", Fn((V _arrowThis1285, int _argc1278, V S_1284, V _a1281, V _a1282, V _a1283, V[] _rest1279) => {
double n_1286 = 0;
double SW_1287 = 0;
double AW_1288 = 0;
double Wd_1289 = 0;
double Dp_1290 = 0;
V MAH_1291 = default;
V MAL_1292 = default;
V VEL_1293 = default;
V VL_1294 = default;
V VD_1295 = default;
V xs_1296 = default;
V axs_1297 = default;
double AR_1298 = 0;
V archTop_1299 = default;
n_1286 = 3D;
SW_1287 = 56D;
AW_1288 = 15D;
Wd_1289 = ((n_1286 * SW_1287) + ((n_1286 + 1D) * AW_1288));
Dp_1290 = 100D;
MAH_1291 = ((V)("#6a2a1c"));
MAL_1292 = Call(shade_21, V.Undef, MAH_1291, ((V)(1.22)));
VEL_1293 = ((V)("#a3202f"));
VL_1294 = Call(shade_21, V.Undef, VEL_1293, ((V)(1.16)));
VD_1295 = Call(shade_21, V.Undef, VEL_1293, ((V)(0.76)));
xs_1296 = Call(rep_28, V.Undef, ((V)(n_1286)), Fn((V _arrowThis1307, int _argc1300, V i_1306, V _a1303, V _a1304, V _a1305, V[] _rest1301) => {
return ((V)((((((-Wd_1289) / 2D) + AW_1288) + (SW_1287 / 2D)) + (ToNum(i_1306) * (SW_1287 + AW_1288)))));
}, 1, "", true));
axs_1297 = Call(rep_28, V.Undef, ((V)((n_1286 + 1D))), Fn((V _arrowThis1315, int _argc1308, V i_1314, V _a1311, V _a1312, V _a1313, V[] _rest1309) => {
return ((V)(((((-Wd_1289) / 2D) + (AW_1288 / 2D)) + (ToNum(i_1314) * (SW_1287 + AW_1288)))));
}, 1, "", true));
AR_1298 = 26D;
archTop_1299 = Fn((V _arrowThis1323, int _argc1316, V xo_1322, V _a1319, V _a1320, V _a1321, V[] _rest1317) => {
return ((V)((71D + System.Math.Sqrt(Max(0D, ((AR_1298 * AR_1298) - Pow(Max(0D, (System.Math.Abs(ToNum(xo_1322)) - 1D)), 2D)))))));
}, 1, "", true);
return NewObj(5).Put("w", ((V)((Wd_1289 + 10D)))).Put("d", ((V)((Dp_1290 + 6D)))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_1296, "map", ref _ic[160], Fn((V _arrowThis1331, int _argc1324, V x_1330, V _a1327, V _a1328, V _a1329, V[] _rest1325) => {
return NewObj(3).Put("x", x_1330).Put("z", ((V)(10D))).Put("h", ((V)(34D))).V;
}, 1, "", true))).Put("build", Fn((V _arrowThis1338, int _argc1332, V _a1334, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
V o_1339 = default;
o_1339 = Arr();
InvokeC(o_1339, "push", ref _ic[161], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_1289 + 8D))), ((V)(8D)), ((V)((Dp_1290 + 4D))), MAH_1291, Call(W__30, V.Undef, NewObj(2).Put("r", ((V)(3D))).Put("bev", ((V)(1.2))).V)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(6.2)), ((V)(((Dp_1290 / 2D) + 2.1))), ((V)((Wd_1289 + 7D))), ((V)(1.6)), ((V)(1.2)), GOLD_26, Call(M__31, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis1347, int _argc1340, V i_1346, V _a1343, V _a1344, V _a1345, V[] _rest1341) => {
return InvokeC(o_1339, "push", ref _ic[162], Call(ball_14, V.Undef, ((V)(((((-Wd_1289) / 2D) + 10D) + ((ToNum(i_1346) * (Wd_1289 - 20D)) / 8D)))), ((V)(2.6)), ((V)(((Dp_1290 / 2D) + 2.4))), ((V)(1.2)), ((V)("#ffd98a")), Call(em_29, V.Undef, NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V)));
}, 1, "", true));
InvokeC(xs_1296, "forEach", ref _ic[169], Fn((V _arrowThis1355, int _argc1348, V x_1354, V _a1351, V _a1352, V _a1353, V[] _rest1349) => {
double bz_1356 = 0;
V B_1357 = default;
bz_1356 = (((-Dp_1290) / 2D) + 14D);
InvokeC(o_1339, "push", ref _ic[163], Call(box_12, V.Undef, x_1354, ((V)(8D)), ((V)(6D)), ((V)((SW_1287 - 2D))), ((V)(15D)), ((V)((Dp_1290 - 22D))), VD_1295, Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)), Call(pillowY_19, V.Undef, x_1354, ((V)(22D)), ((V)(9D)), ((V)((SW_1287 - 6D))), ((V)(11D)), ((V)((Dp_1290 - 36D))), VL_1294, Call(F__32, V.Undef)), Call(slabX_16, V.Undef, x_1354, ((V)(22.6)), ((V)(((9D + ((Dp_1290 - 36D) / 2D)) - 0.4))), ((V)((SW_1287 - 10D))), ((V)(1.2)), ((V)(1D)), GOLD_26, Call(M__31, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("noOut", ((V)(1D))).V)));
B_1357 = Arr(Call(slab_15, V.Undef, x_1354, ((V)(20D)), ((V)((bz_1356 - 1.8))), ((V)((SW_1287 + 2D))), ((V)(78D)), ((V)(10D)), GOLD_26, Call(M__31, V.Undef, NewObj(2).Put("r", ((V)((AR_1298 + 1D)))).Put("rb", ((V)(4D))).V)), Call(slab_15, V.Undef, x_1354, ((V)(21D)), ((V)(bz_1356)), ((V)((SW_1287 - 2D))), ((V)(76D)), ((V)(13D)), VEL_1293, Call(F__32, V.Undef, NewObj(2).Put("r", ((V)(AR_1298))).Put("rb", ((V)(4D))).V)));
InvokeC(Arr(((V)((-19.5))), ((V)((-6.5))), ((V)(6.5)), ((V)(19.5))), "forEach", ref _ic[165], Fn((V _arrowThis1365, int _argc1358, V xo_1364, V _a1361, V _a1362, V _a1363, V[] _rest1359) => {
double top_1366 = 0;
top_1366 = (ToNum(Call(archTop_1299, V.Undef, xo_1364)) - 5.5);
InvokeC(B_1357, "push", ref _ic[164], Call(pillowZ_20, V.Undef, Add(x_1354, xo_1364), ((V)(31D)), ((V)((bz_1356 + 10D))), ((V)(12.6)), ((V)((top_1366 - 31D))), ((V)(5.4)), VEL_1293, Call(F__32, V.Undef)));
return default;
}, 1, "", true));
InvokeC(B_1357, "push", ref _ic[166], Call(ball_14, V.Undef, x_1354, ((V)(97.6)), ((V)((bz_1356 - 1.8))), ((V)(3D)), GOLD_26, Call(M__31, V.Undef, NewObj(3).Put("sz", ((V)(0.5))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).V)));
InvokeC(Call(tiltAll_41, V.Undef, B_1357, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.05))), Arr(x_1354, ((V)(22D)), ((V)(bz_1356)))), "forEach", ref _ic[168], Fn((V _arrowThis1374, int _argc1367, V s_1373, V _a1370, V _a1371, V _a1372, V[] _rest1368) => {
return InvokeC(o_1339, "push", ref _ic[167], s_1373);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(axs_1297, "forEach", ref _ic[179], Fn((V _arrowThis1383, int _argc1375, V x_1381, V i_1382, V _a1379, V _a1380, V[] _rest1376) => {
double z_1384 = 0;
double zf_1385 = 0;
z_1384 = ((Dp_1290 / 2D) - 16D);
zf_1385 = (2D + ((Dp_1290 - 14D) / 2D));
InvokeC(o_1339, "push", ref _ic[170], Call(box_12, V.Undef, x_1381, ((V)(8D)), ((V)(2D)), ((V)(AW_1288)), ((V)(27D)), ((V)((Dp_1290 - 14D))), MAH_1291, Call(W__30, V.Undef, NewObj(2).Put("r", ((V)(4D))).Put("bev", ((V)(1.4))).V)), Call(box_12, V.Undef, x_1381, ((V)(35D)), ((V)(2D)), ((V)((AW_1288 + 2D))), ((V)(5D)), ((V)((Dp_1290 - 10D))), VEL_1293, Call(F__32, V.Undef, NewObj(2).Put("r", ((V)(4D))).Put("bev", ((V)(2.2))).V)));
InvokeC(o_1339, "push", ref _ic[171], Call(slab_15, V.Undef, x_1381, ((V)(13D)), ((V)((zf_1385 + 0.2))), ((V)((AW_1288 - 5D))), ((V)(16D)), ((V)(0.6)), MAL_1292, Call(W__30, V.Undef, NewObj(2).Put("r", ((V)(2.4))).Put("noOut", ((V)(1D))).V)), Call(disc_18, V.Undef, x_1381, ((V)(21D)), ((V)((zf_1385 + 0.6))), ((V)(3D)), ((V)(0.8)), GOLD_26, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(ball_14, V.Undef, x_1381, ((V)(20.4)), ((V)((zf_1385 + 1.3))), ((V)(1.2)), Call(shade_21, V.Undef, GOLD_26, ((V)(1.2))), Call(M__31, V.Undef, NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.4))).Put("noOut", ((V)(1D))).V)));
InvokeC(Call(holder_56, V.Undef, x_1381, ((V)(40D)), ((V)(z_1384)), ((V)(4.8)), GOLD_26), "forEach", ref _ic[173], Fn((V _arrowThis1393, int _argc1386, V s_1392, V _a1389, V _a1390, V _a1391, V[] _rest1387) => {
return InvokeC(o_1339, "push", ref _ic[172], s_1392);
}, 1, "", true));
if (SEqN(i_1382, 1D)) {
InvokeC(Call(cup_55, V.Undef, x_1381, ((V)(40.6)), ((V)(z_1384)), ((V)(3.8)), ((V)(12D)), ((V)("#ffffff")), ((V)("#d9363b"))), "forEach", ref _ic[175], Fn((V _arrowThis1401, int _argc1394, V s_1400, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
return InvokeC(o_1339, "push", ref _ic[174], s_1400);
}, 1, "", true));
}
if (SEqN(i_1382, 2D)) {
InvokeC(o_1339, "push", ref _ic[176], Call(cyl_13, V.Undef, x_1381, ((V)(40.6)), ((V)(z_1384)), ((V)(4.4)), ((V)(9D)), ((V)("#d4a640")), Call(M__31, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis1409, int _argc1402, V k_1408, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
return InvokeC(Call(kern_54, V.Undef, ((V)(((ToNum(x_1381) - 2.8) + ((ToNum(k_1408) % 3D) * 2.8)))), ((V)((49.4 + (GtN(k_1408, 2D) ? 1.6 : 0D)))), ((V)(((z_1384 - 1.4) + (GtN(k_1408, 2D) ? 2.8 : 0D)))), ((V)(1.5)), k_1408), "forEach", ref _ic[178], Fn((V _arrowThis1417, int _argc1410, V s_1416, V _a1413, V _a1414, V _a1415, V[] _rest1411) => {
return InvokeC(o_1339, "push", ref _ic[177], s_1416);
}, 1, "", true));
}, 1, "", true));
}
return default;
}, 2, "", true));
return o_1339;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "camp16", Fn((V _arrowThis1425, int _argc1418, V S_1424, V _a1421, V _a1422, V _a1423, V[] _rest1419) => {
V FR_1426 = default;
V CAN_1427 = default;
V CL_1428 = default;
V CD_1429 = default;
double hw_1430 = 0;
double hd_1431 = 0;
double ht_1432 = 0;
FR_1426 = ((V)("#2c2e33"));
CAN_1427 = ((V)("#3f7a52"));
CL_1428 = Call(shade_21, V.Undef, CAN_1427, ((V)(1.12)));
CD_1429 = Call(shade_21, V.Undef, CAN_1427, ((V)(0.72)));
hw_1430 = 22D;
hd_1431 = 19D;
ht_1432 = 29D;
return NewObj(5).Put("w", ((V)(64D))).Put("d", ((V)(52D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(2D))).Put("h", ((V)(31D))).V)).Put("build", Fn((V _arrowThis1439, int _argc1433, V _a1435, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
V o_1440 = default;
V T_1441 = default;
o_1440 = Arr();
T_1441 = Fn((V _arrowThis1450, int _argc1442, V a_1448, V b_1449, V _a1446, V _a1447, V[] _rest1443) => {
return InvokeC(o_1440, "push", ref _ic[180], Call(rod_44, V.Undef, a_1448, b_1449, ((V)(1.15)), FR_1426, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 2, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[181], Fn((V _arrowThis1458, int _argc1451, V sz_1457, V _a1454, V _a1455, V _a1456, V[] _rest1452) => {
Call(T_1441, V.Undef, Arr(((V)((-hw_1430))), ((V)(0D)), ((V)((ToNum(sz_1457) * hd_1431)))), Arr(((V)(hw_1430)), ((V)(ht_1432)), ((V)((ToNum(sz_1457) * hd_1431)))));
Call(T_1441, V.Undef, Arr(((V)(hw_1430)), ((V)(0D)), ((V)((ToNum(sz_1457) * hd_1431)))), Arr(((V)((-hw_1430))), ((V)(ht_1432)), ((V)((ToNum(sz_1457) * hd_1431)))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[185], Fn((V _arrowThis1466, int _argc1459, V sx_1465, V _a1462, V _a1463, V _a1464, V[] _rest1460) => {
Call(T_1441, V.Undef, Arr(((V)((ToNum(sx_1465) * hw_1430))), ((V)(0D)), ((V)(hd_1431))), Arr(((V)((ToNum(sx_1465) * hw_1430))), ((V)(ht_1432)), ((V)((-hd_1431)))));
Call(T_1441, V.Undef, Arr(((V)((ToNum(sx_1465) * hw_1430))), ((V)(0D)), ((V)((-hd_1431)))), Arr(((V)((ToNum(sx_1465) * hw_1430))), ((V)(ht_1432)), ((V)(hd_1431))));
Call(T_1441, V.Undef, Arr(((V)((ToNum(sx_1465) * (hw_1430 - 1D)))), ((V)(ht_1432)), ((V)((-hd_1431)))), Arr(((V)((ToNum(sx_1465) * (hw_1430 - 2D)))), ((V)(64D)), ((V)((-26D)))));
Call(T_1441, V.Undef, Arr(((V)((ToNum(sx_1465) * hw_1430))), ((V)(ht_1432)), ((V)(hd_1431))), Arr(((V)((ToNum(sx_1465) * (hw_1430 + 1D)))), ((V)(44D)), ((V)(17D))));
Call(T_1441, V.Undef, Arr(((V)((ToNum(sx_1465) * (hw_1430 + 1D)))), ((V)(44D)), ((V)(17D))), Arr(((V)((ToNum(sx_1465) * (hw_1430 - 1.5)))), ((V)(46D)), ((V)((-23D)))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[183], Fn((V _arrowThis1474, int _argc1467, V sz_1473, V _a1470, V _a1471, V _a1472, V[] _rest1468) => {
return InvokeC(o_1440, "push", ref _ic[182], Call(ball_14, V.Undef, ((V)((ToNum(sx_1465) * hw_1430))), ((V)((-0.6))), ((V)((ToNum(sz_1473) * hd_1431))), ((V)(2D)), ((V)("#18191c")), NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.6))).Put("shine", ((V)(0D))).V));
}, 1, "", true));
InvokeC(o_1440, "push", ref _ic[184], Call(box_12, V.Undef, ((V)((ToNum(sx_1465) * (hw_1430 + 0.5)))), ((V)(45.6)), ((V)((-3D))), ((V)(6D)), ((V)(1.6)), ((V)(36D)), CAN_1427, Call(F__32, V.Undef, NewObj(2).Put("r", ((V)(1.4))).Put("yaw", ((V)(0D))).V)));
return default;
}, 1, "", true));
InvokeC(o_1440, "push", ref _ic[186], Call(box_12, V.Undef, ((V)(0D)), ((V)(26.5)), ((V)(0D)), ((V)(42D)), ((V)(3D)), ((V)(38D)), CAN_1427, Call(F__32, V.Undef, NewObj(2).Put("r", ((V)(2D))).Put("bev", ((V)(1D))).V)), Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(25.4)), ((V)(0D)), ((V)(34D)), ((V)(4D)), ((V)(30D)), CL_1428, Call(F__32, V.Undef)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(27D)), ((V)((hd_1431 - 0.4))), ((V)(42D)), ((V)(2.4)), ((V)(1D)), CD_1429, Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
InvokeC(Call(tiltAll_41, V.Undef, Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(((-hd_1431) - 0.6))), ((V)(39D)), ((V)(29D)), ((V)(2.2)), CAN_1427, Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(((-hd_1431) - 0.6))), ((V)(39D)), ((V)(2.4)), ((V)(2.6)), CD_1429, Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(((-hd_1431) - 0.6))), ((V)(39D)), ((V)(2.4)), ((V)(2.6)), CD_1429, Call(F__32, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.197))), Arr(((V)(0D)), ((V)(ht_1432)), ((V)((-hd_1431))))), "forEach", ref _ic[188], Fn((V _arrowThis1482, int _argc1475, V s_1481, V _a1478, V _a1479, V _a1480, V[] _rest1476) => {
return InvokeC(o_1440, "push", ref _ic[187], s_1481);
}, 1, "", true));
InvokeC(o_1440, "push", ref _ic[189], Call(rod_44, V.Undef, Arr(((V)((hw_1430 + 1D))), ((V)(42D)), ((V)(13D))), Arr(((V)((hw_1430 + 7D))), ((V)(40D)), ((V)(13D))), ((V)(0.8)), FR_1426, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(arcW_17, V.Undef, ((V)((hw_1430 + 8D))), ((V)(33D)), ((V)(13D)), ((V)(5D)), ((V)(5D)), ((V)(0.7)), ((V)(7D)), ((V)(0D)), ((V)((2D * PI_25))), CD_1429, Call(F__32, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_13, V.Undef, ((V)((hw_1430 + 8D))), ((V)(33D)), ((V)(13D)), ((V)(4.6)), ((V)(0.6)), CD_1429, NewObj(1).Put("n", ((V)(12D))).V));
InvokeC(o_1440, "push", ref _ic[190], Call(cyl_13, V.Undef, ((V)((hw_1430 + 8D))), ((V)(33.4)), ((V)(13D)), ((V)(3.6)), ((V)(11D)), ((V)("#d9363b")), Call(M__31, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(0.8)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.82))))).V)), Call(cyl_13, V.Undef, ((V)((hw_1430 + 8D))), ((V)(38D)), ((V)(13D)), ((V)(3.7)), ((V)(2D)), ((V)("#ffffff")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)((hw_1430 + 8D))), ((V)(44.4)), ((V)(13D)), ((V)(3D)), ((V)(0.4)), CH_27, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)));
return o_1440;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
BBR_60 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(36D)), ((V)(33D))), Arr(((V)(3D)), ((V)(0D)), ((V)(4D)), ((V)(42D)), ((V)(38D))), Arr(((V)(9D)), ((V)(0D)), ((V)(4D)), ((V)(45D)), ((V)(41D))), Arr(((V)(15D)), ((V)(0D)), ((V)(3D)), ((V)(45D)), ((V)(40.5))), Arr(((V)(20D)), ((V)(0D)), ((V)(1D)), ((V)(43D)), ((V)(37D))), Arr(((V)(24D)), ((V)(0D)), ((V)((-2D))), ((V)(40D)), ((V)(32D))), Arr(((V)(27D)), ((V)(0D)), ((V)((-7D))), ((V)(36.5)), ((V)(26D))), Arr(((V)(30D)), ((V)(0D)), ((V)((-11D))), ((V)(33.5)), ((V)(21D))), Arr(((V)(35D)), ((V)(0D)), ((V)((-14D))), ((V)(30D)), ((V)(17D))), Arr(((V)(40D)), ((V)(0D)), ((V)((-15D))), ((V)(26D)), ((V)(14D))), Arr(((V)(44D)), ((V)(0D)), ((V)((-15.5))), ((V)(19.5)), ((V)(10.5))), Arr(((V)(46.6)), ((V)(0D)), ((V)((-15.5))), ((V)(10.5)), ((V)(6D))), Arr(((V)(47.4)), ((V)(0D)), ((V)((-15.5))), ((V)(2D)), ((V)(1.4))));
bbAt_61 = FnTup((V _arrowThis1491, int _argc1483, V k_1489, V f_1490, V _a1487, V _a1488, V[] _rest1484) => {
V q_1492 = default;
q_1492 = GetK(BBR_60, k_1489);
return new Tup(Add(GetIdx(q_1492, 1D), ((V)((ToNum(GetIdx(q_1492, 3D)) * FdLibm.Cos(ToNum(f_1490)))))), GetIdx(q_1492, 0D), Add(GetIdx(q_1492, 2D), ((V)((ToNum(GetIdx(q_1492, 4D)) * FdLibm.Sin(ToNum(f_1490)))))));
return default;
}, 2, "", true);
Set(N_24, "bean16", Fn((V _arrowThis1500, int _argc1493, V S_1499, V _a1496, V _a1497, V _a1498, V[] _rest1494) => {
return NewObj(6).Put("w", ((V)(92D))).Put("d", ((V)(84D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(13D))).Put("h", ((V)(27D))).V)).Put("build", Fn((V _arrowThis1508, int _argc1501, V P_1507, V _a1504, V _a1505, V _a1506, V[] _rest1502) => {
V o_1509 = default;
V A_1510 = default;
V AD_1511 = default;
o_1509 = Arr();
A_1510 = GetC(P_1507, "a", ref _ic[191]);
AD_1511 = GetC(P_1507, "aD", ref _ic[192]);
InvokeC(o_1509, "push", ref _ic[193], Call(loft_43, V.Undef, BBR_60, A_1510, Call(F__32, V.Undef, NewObj(1).Put("n", ((V)(30D))).V)));
{
double f_1512 = 0;
Tup q_1513 = default;
f_1512 = (PI_25 * 0.3);
q_1513 = CallT(bbAt_61, V.Undef, ((V)(3D)), ((V)(f_1512)));
InvokeC(o_1509, "push", ref _ic[194], Call(box_12, V.Undef, Add(q_1513.Get(0), ((V)((FdLibm.Cos(f_1512) * 0.7)))), ((V)(9D)), Add(q_1513.Get(2), ((V)((FdLibm.Sin(f_1512) * 0.7)))), ((V)(6D)), ((V)(6.4)), ((V)(0.9)), ((V)("#f3ead8")), NewObj(4).Put("r", ((V)(0.6))).Put("yaw", ((V)((f_1512 + (PI_25 / 2D))))).Put("noOut", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(box_12, V.Undef, Add(q_1513.Get(0), ((V)((FdLibm.Cos(f_1512) * 1.2)))), ((V)(12.8)), Add(q_1513.Get(2), ((V)((FdLibm.Sin(f_1512) * 1.2)))), ((V)(6.1)), ((V)(1.4)), ((V)(0.4)), ((V)("#d9363b")), NewObj(3).Put("r", ((V)(0D))).Put("yaw", ((V)((f_1512 + (PI_25 / 2D))))).Put("noOut", ((V)(1D))).V));
}
return o_1509;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis1521, int _argc1514, V c_1520, V _a1517, V _a1518, V _a1519, V[] _rest1515) => {
V A_1522 = default;
V DK_1523 = default;
V LT_1524 = default;
V o0_1525 = default;
V e1_1526 = default;
double cT_1527 = 0;
double sT_1528 = 0;
V k_1529 = default;
V vis_1530 = default;
JsStrBuf wl_1531 = null;
V seam_1532 = default;
V sm_1533 = default;
V dn_1534 = default;
double dr_1535 = 0;
V crease_1536 = default;
V rim_1537 = default;
V fold_1538 = default;
V lip_1539 = default;
A_1522 = (GetC(GetC(c_1520, "P", ref _ic[195]), "a", ref _ic[196]) is var _t1540 && Truthy(_t1540) ? _t1540 : ((V)("#d99a35")));
DK_1523 = Call(shade_21, V.Undef, A_1522, ((V)(0.5)));
LT_1524 = Call(mix_22, V.Undef, A_1522, ((V)("#ffffff")), ((V)(0.45)));
o0_1525 = InvokeC(c_1520, "p", ref _ic[197], ((V)(0D)), ((V)(0D)), ((V)(0D)));
e1_1526 = InvokeC(c_1520, "p", ref _ic[198], ((V)(1D)), ((V)(0D)), ((V)(0D)));
cT_1527 = ((ToNum(GetIdx(e1_1526, 0D)) - ToNum(GetIdx(o0_1525, 0D))) / ToNum(GetC(c_1520, "k", ref _ic[199])));
sT_1528 = ((-(ToNum(GetIdx(e1_1526, 1D)) - ToNum(GetIdx(o0_1525, 1D)))) / (ToNum(GetC(c_1520, "k", ref _ic[200])) * ToNum(GetC(X_9, "SA", ref _ic[201]))));
k_1529 = GetC(c_1520, "k", ref _ic[202]);
vis_1530 = Fn((V _arrowThis1549, int _argc1541, V k2_1547, V f_1548, V _a1545, V _a1546, V[] _rest1542) => {
V q_1550 = default;
q_1550 = GetK(BBR_60, k2_1547);
return ((V)((((-(FdLibm.Cos(ToNum(f_1548)) / ToNum(GetIdx(q_1550, 3D)))) * sT_1528) + ((FdLibm.Sin(ToNum(f_1548)) / ToNum(GetIdx(q_1550, 4D))) * cT_1527))));
return default;
}, 2, "", true);
wl_1531 = new JsStrBuf("");
{
double j_1551 = 0;
j_1551 = 0D;
while (true) {
if (!((j_1551 < 34D))) break;
double f_1553 = 0;
V seg_1554 = default;
V pts_1555 = default;
f_1553 = (((j_1551 / 34D) * 2D) * PI_25);
seg_1554 = Arr();
pts_1555 = Arr();
{
double k2_1556 = 0;
k2_1556 = 1D;
while (true) {
if (!((k2_1556 < (ToNum(GetC(BBR_60, "length", ref _ic[203])) - 1D)))) break;
if (GtN(Call(vis_1530, V.Undef, ((V)(k2_1556)), ((V)(f_1553))), 0.004)) {
InvokeC(pts_1555, "push", ref _ic[204], Call(P2_47, V.Undef, InvokeSpread(c_1520, "p", new ArrBuilder().Spread(Call(bbAt_61, V.Undef, ((V)(k2_1556)), ((V)(f_1553)))).V)));
} else {
if (GtN(GetC(pts_1555, "length", ref _ic[205]), 1D)) {
InvokeC(seg_1554, "push", ref _ic[206], pts_1555);
}
pts_1555 = Arr();
}
k2_1556++;
}
}
if (GtN(GetC(pts_1555, "length", ref _ic[207]), 1D)) {
InvokeC(seg_1554, "push", ref _ic[208], pts_1555);
}
InvokeC(seg_1554, "forEach", ref _ic[210], Fn((V _arrowThis1565, int _argc1558, V P_1564, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
return ((V)(wl_1531.S("M").V(InvokeC(P_1564, "join", ref _ic[209], ((V)("L")))).Str));
}, 1, "", true));
j_1551++;
}
}
seam_1532 = Fn((V _arrowThis1573, int _argc1566, V k2_1572, V _a1569, V _a1570, V _a1571, V[] _rest1567) => {
JsStrBuf s_1574 = null;
V pts_1575 = default;
s_1574 = JsStrBuf.Local("");
pts_1575 = Arr();
{
double j_1576 = 0;
j_1576 = 0D;
while (true) {
if (!((j_1576 <= 56D))) break;
double f_1578 = 0;
f_1578 = (((j_1576 / 56D) * 2D) * PI_25);
if (GtN(Call(vis_1530, V.Undef, k2_1572, ((V)(f_1578))), 0.004)) {
InvokeC(pts_1575, "push", ref _ic[211], Call(P2_47, V.Undef, InvokeSpread(c_1520, "p", new ArrBuilder().Spread(Call(bbAt_61, V.Undef, k2_1572, ((V)(f_1578)))).V)));
} else {
if (GtN(GetC(pts_1575, "length", ref _ic[212]), 1D)) {
s_1574.S("M").V(InvokeC(pts_1575, "join", ref _ic[213], ((V)("L"))));
}
pts_1575 = Arr();
}
j_1576++;
}
}
if (GtN(GetC(pts_1575, "length", ref _ic[214]), 1D)) {
s_1574.S("M").V(InvokeC(pts_1575, "join", ref _ic[215], ((V)("L"))));
}
return ((V)(s_1574.Str));
return default;
}, 1, "", true);
sm_1533 = Call(seam_1532, V.Undef, ((V)(2D)));
dn_1534 = InvokeC(c_1520, "p", ref _ic[216], ((V)(0D)), ((V)(26.4)), ((V)(14D)));
dr_1535 = (20D * ToNum(k_1529));
crease_1536 = InvokeC(InvokeC(Arr(Arr(((V)((-15D))), ((V)(24D)), ((V)(26D)), ((V)((-24D))), ((V)(16D)), ((V)(32D))), Arr(((V)(13D)), ((V)(24.5)), ((V)(27D)), ((V)(22D)), ((V)(17D)), ((V)(33D))), Arr(((V)((-26D))), ((V)(26.5)), ((V)(6D)), ((V)((-34D))), ((V)(20D)), ((V)(14D))), Arr(((V)(26D)), ((V)(27D)), ((V)(7D)), ((V)(34D)), ((V)(20.5)), ((V)(15D)))), "map", ref _ic[220], Fn((V _arrowThis1598, int _argc1579, V _a1581, V _a1582, V _a1583, V _a1584, V[] _rest1580) => {
V a_1599 = default;
V b_1600 = default;
V m_1601 = default;
V x0_1587 = default;
V y0_1589 = default;
V z0_1591 = default;
V x1_1593 = default;
V y1_1595 = default;
V z1_1597 = default;
{ V _t1585 = ListOf(_a1581);
{ V _t1586 = GetIdx(_t1585, 0D);
x0_1587 = _t1586; }
{ V _t1588 = GetIdx(_t1585, 1D);
y0_1589 = _t1588; }
{ V _t1590 = GetIdx(_t1585, 2D);
z0_1591 = _t1590; }
{ V _t1592 = GetIdx(_t1585, 3D);
x1_1593 = _t1592; }
{ V _t1594 = GetIdx(_t1585, 4D);
y1_1595 = _t1594; }
{ V _t1596 = GetIdx(_t1585, 5D);
z1_1597 = _t1596; }
}
a_1599 = InvokeC(c_1520, "p", ref _ic[217], x0_1587, y0_1589, z0_1591);
b_1600 = InvokeC(c_1520, "p", ref _ic[218], x1_1593, y1_1595, z1_1597);
m_1601 = InvokeC(c_1520, "p", ref _ic[219], ((V)(((ToNum(Add(x0_1587, x1_1593)) / 2D) + (LtN(x0_1587, 0D) ? (-2D) : 2D)))), ((V)(((ToNum(Add(y0_1589, y1_1595)) / 2D) + 1.5))), ((V)((ToNum(Add(z0_1591, z1_1597)) / 2D))));
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_47, V.Undef, a_1599)).S("Q").V(Call(P2_47, V.Undef, m_1601)).S(" ").V(Call(P2_47, V.Undef, b_1600)).End()));
return default;
}, 1, "", true)), "join", ref _ic[221], ((V)("")));
rim_1537 = Call(Fn((V _arrowThis1608, int _argc1602, V _a1604, V _a1605, V _a1606, V _a1607, V[] _rest1603) => {
V a_1609 = default;
V m_1610 = default;
V b_1611 = default;
a_1609 = InvokeC(c_1520, "p", ref _ic[222], ((V)((-22D))), ((V)(29.6)), ((V)(1D)));
m_1610 = InvokeC(c_1520, "p", ref _ic[223], ((V)(0D)), ((V)(32.6)), ((V)((-6D))));
b_1611 = InvokeC(c_1520, "p", ref _ic[224], ((V)(22D)), ((V)(29.6)), ((V)(1D)));
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_47, V.Undef, a_1609)).S("Q").V(Call(P2_47, V.Undef, m_1610)).S(" ").V(Call(P2_47, V.Undef, b_1611)).End()));
return default;
}, 0, "", true), V.Undef);
fold_1538 = Call(Fn((V _arrowThis1618, int _argc1612, V _a1614, V _a1615, V _a1616, V _a1617, V[] _rest1613) => {
V a_1619 = default;
V m_1620 = default;
V b_1621 = default;
a_1619 = InvokeC(c_1520, "p", ref _ic[225], ((V)((-21D))), ((V)(27.6)), ((V)(3D)));
m_1620 = InvokeC(c_1520, "p", ref _ic[226], ((V)(0D)), ((V)(29.4)), ((V)((-2D))));
b_1621 = InvokeC(c_1520, "p", ref _ic[227], ((V)(21D)), ((V)(27.6)), ((V)(3D)));
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_47, V.Undef, a_1619)).S("Q").V(Call(P2_47, V.Undef, m_1620)).S(" ").V(Call(P2_47, V.Undef, b_1621)).End()));
return default;
}, 0, "", true), V.Undef);
lip_1539 = Call(Fn((V _arrowThis1628, int _argc1622, V _a1624, V _a1625, V _a1626, V _a1627, V[] _rest1623) => {
V a_1629 = default;
V m_1630 = default;
V b_1631 = default;
a_1629 = InvokeC(c_1520, "p", ref _ic[228], ((V)((-24D))), ((V)(24.4)), ((V)(24D)));
m_1630 = InvokeC(c_1520, "p", ref _ic[229], ((V)(0D)), ((V)(25.6)), ((V)(36D)));
b_1631 = InvokeC(c_1520, "p", ref _ic[230], ((V)(24D)), ((V)(24.4)), ((V)(24D)));
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_47, V.Undef, a_1629)).S("Q").V(Call(P2_47, V.Undef, m_1630)).S(" ").V(Call(P2_47, V.Undef, b_1631)).End()));
return default;
}, 0, "", true), V.Undef);
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<defs><radialGradient id=\"b16dn\" cx=\"50%\" cy=\"44%\" r=\"50%\"><stop offset=\"0\" stop-color=\"").V(DK_1523).S("\" stop-opacity=\"0.6\"/><stop offset=\"0.6\" stop-color=\"").V(DK_1523).S("\" stop-opacity=\"0.22\"/><stop offset=\"1\" stop-color=\"").V(DK_1523).S("\" stop-opacity=\"0\"/></radialGradient></defs>").S("<path d=\"").S(wl_1531.Str).S("\" fill=\"none\" stroke=\"").V(DK_1523).S("\" stroke-opacity=\"0.11\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1529)))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(dn_1534, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(dn_1534, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(dr_1535)))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((dr_1535 * 0.56))))).S("\" fill=\"url(#b16dn)\"/>").S("<path d=\"").V(fold_1538).S("\" fill=\"none\" stroke=\"").V(DK_1523).S("\" stroke-opacity=\"0.45\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(k_1529)))))).S("\" stroke-linecap=\"round\"/><path d=\"").V(rim_1537).S("\" fill=\"none\" stroke=\"").V(LT_1524).S("\" stroke-opacity=\"0.7\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_1529)))))).S("\" stroke-linecap=\"round\"/><path d=\"").V(lip_1539).S("\" fill=\"none\" stroke=\"").V(LT_1524).S("\" stroke-opacity=\"0.5\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1529)))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(crease_1536).S("\" fill=\"none\" stroke=\"").V(DK_1523).S("\" stroke-opacity=\"0.32\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1529)))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(sm_1533).S("\" fill=\"none\" stroke=\"").V(DK_1523).S("\" stroke-opacity=\"0.45\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(k_1529)))))).S("\" stroke-linecap=\"round\"/><path d=\"").V(sm_1533).S("\" fill=\"none\" stroke=\"").V(LT_1524).S("\" stroke-opacity=\"0.6\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_1529)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((1.1 * ToNum(k_1529)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.1 * ToNum(k_1529)))))).S("\" transform=\"translate(0 ").V(Call(f1_23, V.Undef, ((V)(((-0.9) * ToNum(k_1529)))))).S(")\"/>").End()))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "barrel16", Fn((V _arrowThis1639, int _argc1632, V S_1638, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
V BR_1640 = default;
double R_1641 = 0;
double NC_1642 = 0;
double a0_1643 = 0;
double a1_1644 = 0;
double rc_1645 = 0;
double dA_1646 = 0;
BR_1640 = ((V)("#d4a548"));
R_1641 = 26D;
NC_1642 = 13D;
a0_1643 = (PI_25 * 0.8);
a1_1644 = (PI_25 * 2.2);
rc_1645 = (R_1641 - 4.8);
dA_1646 = ((a1_1644 - a0_1643) / (NC_1642 - 1D));
return NewObj(5).Put("w", ((V)(60D))).Put("d", ((V)(60D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(5D))).Put("h", ((V)(34D))).V)).Put("build", Fn((V _arrowThis1654, int _argc1647, V P_1653, V _a1650, V _a1651, V _a1652, V[] _rest1648) => {
V o_1655 = default;
V V_1656 = default;
V VL_1657 = default;
V VD_1658 = default;
o_1655 = Arr();
V_1656 = GetC(P_1653, "a", ref _ic[231]);
VL_1657 = GetC(P_1653, "aL", ref _ic[232]);
VD_1658 = GetC(P_1653, "aD", ref _ic[233]);
InvokeC(o_1655, "push", ref _ic[234], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(2.4)), BR_1640, Call(M__31, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.5)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.4)), ((V)(0.8)), ((V)(0.9))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(4.2)), ((V)(7.4)), BR_1640, Call(M__31, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.5))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(7.4)), ((V)(0D)), ((V)(0.85))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(9.6)), ((V)(0D)), ((V)(19D)), ((V)(1.4)), BR_1640, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(26D))).V)));
InvokeC(o_1655, "push", ref _ic[235], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(0D)), ((V)(R_1641)), ((V)(15D)), VD_1658, Call(F__32, V.Undef, NewObj(2).Put("n", ((V)(30D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(1.6)), ((V)(0.93))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(13D)), ((V)(0D)), ((V)(1D))), Arr(((V)(15D)), ((V)(0.5)), ((V)(0.99))))).V)));
Call(rep_28, V.Undef, ((V)(NC_1642)), Fn((V _arrowThis1666, int _argc1659, V i_1665, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
double t_1667 = 0;
double d_1668 = 0;
double top_1669 = 0;
double h_1670 = 0;
V end_1671 = default;
t_1667 = (a0_1643 + (ToNum(i_1665) * dA_1646));
d_1668 = (System.Math.Abs((t_1667 - (PI_25 * 1.5))) / (PI_25 * 0.7));
top_1669 = (39D + (16D * (0.5 + (0.5 * FdLibm.Cos((PI_25 * Min(1D, d_1668)))))));
h_1670 = (top_1669 - 24D);
end_1671 = ((SEqN(i_1665, 0D) || SEqN(i_1665, (NC_1642 - 1D))) ? V.True : V.False);
InvokeC(o_1655, "push", ref _ic[236], Call(cyl_13, V.Undef, ((V)((FdLibm.Cos(t_1667) * rc_1645))), ((V)(24D)), ((V)((FdLibm.Sin(t_1667) * rc_1645))), ((V)(((rc_1645 * dA_1646) * 0.62))), ((V)(h_1670)), (Truthy(end_1671) ? VL_1657 : V_1656), Call(F__32, V.Undef, NewObj(4).Put("rz", ((V)(5D))).Put("yaw", ((V)((t_1667 + (PI_25 / 2D))))).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((h_1670 - 3.6))), ((V)(0D)), ((V)(1D))), Arr(((V)((h_1670 - 1.6))), ((V)(0.6)), ((V)(0.86))), Arr(((V)((h_1670 - 0.5))), ((V)(1.2)), ((V)(0.62))), Arr(((V)(h_1670)), ((V)(1.6)), ((V)(0.34))))).V)));
return default;
}, 1, "", true));
InvokeC(o_1655, "push", ref _ic[237], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24.6)), ((V)(4D)), ((V)(16.6)), ((V)(9.6)), VL_1657, Call(F__32, V.Undef, NewObj(3).Put("n", ((V)(26D))).Put("rz", ((V)(18.6))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5.4)), ((V)(0D)), ((V)(1.02))), Arr(((V)(8D)), ((V)(2D)), ((V)(0.95))), Arr(((V)(9.6)), ((V)(5D)), ((V)(0.8))))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(33.9)), ((V)(4D)), ((V)(1.4)), VD_1658, NewObj(5).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.5))).Put("noOut", ((V)(1D))).Put("shine", ((V)(0D))).V));
return o_1655;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "eames16", Fn((V _arrowThis1679, int _argc1672, V S_1678, V _a1675, V _a1676, V _a1677, V[] _rest1673) => {
V RW_1680 = default;
V LEA_1681 = default;
V LL_1682 = default;
V AL_1683 = default;
V BT_1684 = default;
V star_1685 = default;
RW_1680 = ((V)("#5e2f1d"));
LEA_1681 = ((V)("#2a2628"));
LL_1682 = ((V)("#3a3538"));
AL_1683 = ((V)("#c9ced3"));
BT_1684 = ((V)("#141214"));
star_1685 = Fn((V _arrowThis1698, int _argc1686, V cx_1692, V cz_1693, V r_1694, V nL_1695, V[] _rest1687) => {
V @out_1699 = default;
V y_1696 = default;
V ph_1697 = default;
y_1696 = (_argc1686 > 4 ? _rest1687[0] : V.Undef);
ph_1697 = (_argc1686 > 5 ? _rest1687[1] : V.Undef);
@out_1699 = Arr();
Call(rep_28, V.Undef, nL_1695, Fn((V _arrowThis1707, int _argc1700, V i_1706, V _a1703, V _a1704, V _a1705, V[] _rest1701) => {
V t_1708 = default;
Tup e_1709 = default;
t_1708 = Add(ph_1697, ((V)((((ToNum(i_1706) * 2D) * PI_25) / ToNum(nL_1695)))));
e_1709 = new Tup(Add(cx_1692, ((V)((FdLibm.Cos(ToNum(t_1708)) * ToNum(r_1694))))), y_1696, Add(cz_1693, ((V)((FdLibm.Sin(ToNum(t_1708)) * ToNum(r_1694))))));
InvokeC(@out_1699, "push", ref _ic[238], Call(rod_44, V.Undef, Arr(cx_1692, Add(y_1696, ((V)(3D))), cz_1693), Arr(e_1709.Get(0), Add(y_1696, ((V)(1.2))), e_1709.Get(2)), ((V)(1.6)), LEA_1681, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(ball_14, V.Undef, e_1709.Get(0), ((V)(0D)), e_1709.Get(2), ((V)(2D)), AL_1683, Call(M__31, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.7))).V)));
return default;
}, 1, "", true));
return @out_1699;
return default;
}, 6, "", true);
return NewObj(5).Put("w", ((V)(70D))).Put("d", ((V)(104D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)((-8D)))).Put("h", ((V)(32D))).V)).Put("build", Fn((V _arrowThis1716, int _argc1710, V _a1712, V _a1713, V _a1714, V _a1715, V[] _rest1711) => {
V o_1717 = default;
double cz_1718 = 0;
double oz_1719 = 0;
V seat_1720 = default;
double bz_1721 = 0;
V back_1722 = default;
o_1717 = Arr();
cz_1718 = (-10D);
oz_1719 = 34D;
InvokeC(Call(star_1685, V.Undef, ((V)(0D)), ((V)(cz_1718)), ((V)(22D)), ((V)(5D)), ((V)(1D)), ((V)((PI_25 / 10D)))), "forEach", ref _ic[240], Fn((V _arrowThis1730, int _argc1723, V s_1729, V _a1726, V _a1727, V _a1728, V[] _rest1724) => {
return InvokeC(o_1717, "push", ref _ic[239], s_1729);
}, 1, "", true));
InvokeC(o_1717, "push", ref _ic[241], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(cz_1718)), ((V)(3.2)), ((V)(13D)), AL_1683, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
seat_1720 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(17D)), ((V)((cz_1718 + 2D))), ((V)(42D)), ((V)(4D)), ((V)(40D)), RW_1680, Call(W__30, V.Undef, NewObj(2).Put("r", ((V)(10D))).Put("bev", ((V)(1.6))).V)), Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(20.6)), ((V)((cz_1718 + 3D))), ((V)(39D)), ((V)(10D)), ((V)(36D)), LEA_1681, Call(L__33, V.Undef)));
InvokeC(Arr(((V)((-9D))), ((V)(9D))), "forEach", ref _ic[243], Fn((V _arrowThis1738, int _argc1731, V x_1737, V _a1734, V _a1735, V _a1736, V[] _rest1732) => {
return InvokeC(seat_1720, "push", ref _ic[242], Call(ball_14, V.Undef, x_1737, ((V)(30.2)), ((V)((cz_1718 + 2D))), ((V)(1.1)), BT_1684, NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("sy", ((V)(0.4))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
InvokeC(Call(tiltAll_41, V.Undef, seat_1720, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.07))), Arr(((V)(0D)), ((V)(17D)), ((V)((cz_1718 + 2D))))), "forEach", ref _ic[245], Fn((V _arrowThis1746, int _argc1739, V s_1745, V _a1742, V _a1743, V _a1744, V[] _rest1740) => {
return InvokeC(o_1717, "push", ref _ic[244], s_1745);
}, 1, "", true));
bz_1721 = (cz_1718 - 18D);
back_1722 = Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(bz_1721)), ((V)(42D)), ((V)(30D)), ((V)(4D)), RW_1680, Call(W__30, V.Undef, NewObj(1).Put("r", ((V)(12D))).V)), Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)(25D)), ((V)((bz_1721 + 5D))), ((V)(39D)), ((V)(28D)), ((V)(8D)), LEA_1681, Call(L__33, V.Undef)), Call(slab_15, V.Undef, ((V)(0D)), ((V)(56D)), ((V)(bz_1721)), ((V)(38D)), ((V)(17D)), ((V)(4D)), RW_1680, Call(W__30, V.Undef, NewObj(1).Put("r", ((V)(8D))).V)), Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)(57D)), ((V)((bz_1721 + 5D))), ((V)(35D)), ((V)(15D)), ((V)(7D)), LL_1682, Call(L__33, V.Undef)));
InvokeC(Arr(Arr(((V)((-9D))), ((V)(37D))), Arr(((V)(9D)), ((V)(37D))), Arr(((V)(0D)), ((V)(65D)))), "forEach", ref _ic[247], Fn((V _arrowThis1758, int _argc1747, V _a1749, V _a1750, V _a1751, V _a1752, V[] _rest1748) => {
V x_1755 = default;
V y_1757 = default;
{ V _t1753 = ListOf(_a1749);
{ V _t1754 = GetIdx(_t1753, 0D);
x_1755 = _t1754; }
{ V _t1756 = GetIdx(_t1753, 1D);
y_1757 = _t1756; }
}
return InvokeC(back_1722, "push", ref _ic[246], Call(ball_14, V.Undef, x_1755, y_1757, ((V)((bz_1721 + 9.2))), ((V)(1.1)), BT_1684, NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("sz", ((V)(0.4))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
InvokeC(back_1722, "push", ref _ic[248], Call(rod_44, V.Undef, Arr(((V)(0D)), ((V)(52D)), ((V)((bz_1721 - 2.2)))), Arr(((V)(0D)), ((V)(60D)), ((V)((bz_1721 - 2.2)))), ((V)(1.6)), ((V)("#3a3a3e")), Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
InvokeC(Call(tiltAll_41, V.Undef, back_1722, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.34))), Arr(((V)(0D)), ((V)(24D)), ((V)(bz_1721)))), "forEach", ref _ic[250], Fn((V _arrowThis1766, int _argc1759, V s_1765, V _a1762, V _a1763, V _a1764, V[] _rest1760) => {
return InvokeC(o_1717, "push", ref _ic[249], s_1765);
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[252], Fn((V _arrowThis1774, int _argc1767, V sg_1773, V _a1770, V _a1771, V _a1772, V[] _rest1768) => {
double x_1775 = 0;
x_1775 = (ToNum(sg_1773) * 22.5);
InvokeC(o_1717, "push", ref _ic[251], Call(rod_44, V.Undef, Arr(((V)(x_1775)), ((V)(21D)), ((V)((cz_1718 + 10D)))), Arr(((V)(x_1775)), ((V)(33D)), ((V)((cz_1718 + 6D)))), ((V)(1D)), AL_1683, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(rod_44, V.Undef, Arr(((V)(x_1775)), ((V)(21D)), ((V)((cz_1718 - 14D)))), Arr(((V)(x_1775)), ((V)(33D)), ((V)((cz_1718 - 16D)))), ((V)(1D)), AL_1683, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(box_12, V.Undef, ((V)(x_1775)), ((V)(33D)), ((V)((cz_1718 - 4D))), ((V)(6D)), ((V)(3.2)), ((V)(30D)), LEA_1681, Call(L__33, V.Undef, NewObj(2).Put("r", ((V)(2.5))).Put("soft", ((V)(1D))).V)));
return default;
}, 1, "", true));
InvokeC(Call(star_1685, V.Undef, ((V)(0D)), ((V)(oz_1719)), ((V)(15D)), ((V)(4D)), ((V)(1D)), ((V)((PI_25 / 4D)))), "forEach", ref _ic[254], Fn((V _arrowThis1783, int _argc1776, V s_1782, V _a1779, V _a1780, V _a1781, V[] _rest1777) => {
return InvokeC(o_1717, "push", ref _ic[253], s_1782);
}, 1, "", true));
InvokeC(o_1717, "push", ref _ic[255], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(oz_1719)), ((V)(2.8)), ((V)(8D)), AL_1683, Call(M__31, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
InvokeC(Call(tiltAll_41, V.Undef, Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(oz_1719)), ((V)(36D)), ((V)(3.6)), ((V)(30D)), RW_1680, Call(W__30, V.Undef, NewObj(2).Put("r", ((V)(9D))).Put("bev", ((V)(1.4))).V)), Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(15.4)), ((V)(oz_1719)), ((V)(34D)), ((V)(8D)), ((V)(27D)), LEA_1681, Call(L__33, V.Undef)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(23.2)), ((V)(oz_1719)), ((V)(1.1)), BT_1684, NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("sy", ((V)(0.4))).Put("noOut", ((V)(1D))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.08)), Arr(((V)(0D)), ((V)(12D)), ((V)(oz_1719)))), "forEach", ref _ic[257], Fn((V _arrowThis1791, int _argc1784, V s_1790, V _a1787, V _a1788, V _a1789, V[] _rest1785) => {
return InvokeC(o_1717, "push", ref _ic[256], s_1790);
}, 1, "", true));
return o_1717;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "hover16", Fn((V _arrowThis1799, int _argc1792, V S_1798, V _a1795, V _a1796, V _a1797, V[] _rest1793) => {
double by_1800 = 0;
double zc_1801 = 0;
V SH_1802 = default;
V E0_1803 = default;
by_1800 = 16D;
zc_1801 = (-4D);
SH_1802 = ((V)("#f4f6fa"));
E0_1803 = NewObj(3).Put("ow", ((V)(0.78))).Put("oh", ((V)(0.6))).Put("oc", ((V)(0.86))).V;
return NewObj(8).Put("w", ((V)(76D))).Put("d", ((V)(74D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(8D))).Put("h", ((V)((by_1800 + 16D)))).V)).Put("anim", Call(bobA_49, V.Undef, ((V)(4D)), ((V)(3.2)))).Put("pad", Arr(((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0D)))).Put("build", Fn((V _arrowThis1811, int _argc1804, V P_1810, V _a1807, V _a1808, V _a1809, V[] _rest1805) => {
V o_1812 = default;
V IN_1813 = default;
V IL_1814 = default;
V ID_1815 = default;
V E_1816 = default;
V cz_1817 = default;
o_1812 = Arr();
IN_1813 = GetC(P_1810, "a", ref _ic[258]);
IL_1814 = GetC(P_1810, "aL", ref _ic[259]);
ID_1815 = Call(shade_21, V.Undef, GetC(P_1810, "aD", ref _ic[260]), ((V)(0.8)));
E_1816 = Call(egg_58, V.Undef, ((V)(0D)), ((V)((by_1800 - 8D))), ((V)(zc_1801)), ((V)(33D)), ((V)(44D)), ((V)(31D)), SH_1802, ID_1815, E0_1803);
cz_1817 = GetC(E_1816, "fz", ref _ic[261]);
InvokeC(InvokeC(GetC(E_1816, "shell", ref _ic[264]), "concat", ref _ic[265], GetC(E_1816, "part", ref _ic[263])), "forEach", ref _ic[266], Fn((V _arrowThis1825, int _argc1818, V s_1824, V _a1821, V _a1822, V _a1823, V[] _rest1819) => {
return InvokeC(o_1812, "push", ref _ic[262], s_1824);
}, 1, "", true));
InvokeC(o_1812, "push", ref _ic[267], Call(cyl_13, V.Undef, ((V)(0D)), ((V)((by_1800 - 9.2))), ((V)(zc_1801)), ((V)(12D)), ((V)(1.2)), ((V)("#8ff6ff")), Call(em_29, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)((by_1800 - 2D))), ((V)(zc_1801)), ((V)(33.4)), ((V)(31.4)), ((V)(1D)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_29, V.Undef, NewObj(1).Put("n", ((V)(28D))).V)));
InvokeC(Call(partOf_59, V.Undef, Arr(Call(pillowY_19, V.Undef, ((V)(0D)), ((V)((by_1800 + 2D))), ((V)((ToNum(cz_1817) - 3D))), ((V)(42D)), ((V)(12D)), ((V)(22D)), IL_1814, Call(L__33, V.Undef)), Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)((by_1800 + 12D))), ((V)((ToNum(cz_1817) - 6D))), ((V)(40D)), ((V)(38D)), ((V)(8D)), IN_1813, Call(L__33, V.Undef)), Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)((by_1800 + 46D))), ((V)((ToNum(cz_1817) - 7D))), ((V)(26D)), ((V)(11D)), ((V)(7D)), IL_1814, Call(L__33, V.Undef)), Call(box_12, V.Undef, ((V)(25D)), ((V)((by_1800 + 12D))), ((V)((ToNum(cz_1817) - 6D))), ((V)(6D)), ((V)(5D)), ((V)(18D)), Call(shade_21, V.Undef, IN_1813, ((V)(0.85))), Call(L__33, V.Undef, NewObj(2).Put("r", ((V)(2.4))).Put("soft", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(25D)), ((V)((by_1800 + 17D))), ((V)((ToNum(cz_1817) - 1D))), ((V)(4.4)), ((V)(0.6)), ((V)(6D)), ((V)("#1a1d2a")), NewObj(1).Put("r", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(25D)), ((V)((by_1800 + 17.6))), ((V)((ToNum(cz_1817) - 1D))), ((V)(1D)), ((V)("#7ff0ff")), Call(em_29, V.Undef, NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V)))), "forEach", ref _ic[269], Fn((V _arrowThis1833, int _argc1826, V s_1832, V _a1829, V _a1830, V _a1831, V[] _rest1827) => {
return InvokeC(o_1812, "push", ref _ic[268], s_1832);
}, 1, "", true));
return o_1812;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis1841, int _argc1834, V c_1840, V _a1837, V _a1838, V _a1839, V[] _rest1835) => {
double cz_1842 = 0;
V node_1843 = default;
JsStrBuf f_1844 = null;
V u_1845 = default;
cz_1842 = ((zc_1801 + (31D * 0.58)) + (31D * 0.4));
node_1843 = Fn((V _arrowThis1855, int _argc1846, V x_1852, V y_1853, V i_1854, V _a1851, V[] _rest1847) => {
V q_1856 = default;
double r_1857 = 0;
q_1856 = InvokeC(c_1840, "p", ref _ic[270], x_1852, y_1853, ((V)((cz_1842 - 1.6))));
r_1857 = (1.5 * ToNum(GetC(c_1840, "k", ref _ic[271])));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_1856, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_1856, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_1857 * 2.4))))).S("\" fill=\"#7ff0ff\" opacity=\"0\">").V(Call(an_48, V.Undef, ((V)("opacity")), ((V)("0;0.5;0")), ((V)(1.6)), ((V)(((-ToNum(i_1854)) * 0.27))))).S("</circle><circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_1856, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_1856, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(r_1857)))).S("\" fill=\"#dffcff\" stroke=\"#3fc8d8\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.3 * ToNum(GetC(c_1840, "k", ref _ic[272]))))))).S("\">").V(Call(an_48, V.Undef, ((V)("opacity")), ((V)("0.45;1;0.45")), ((V)(1.6)), ((V)(((-ToNum(i_1854)) * 0.27))))).S("</circle>").End()));
return default;
}, 3, "", true);
f_1844 = new JsStrBuf("");
InvokeC(Arr(((V)((by_1800 + 24D))), ((V)((by_1800 + 34D))), ((V)((by_1800 + 44D)))), "forEach", ref _ic[274], Fn((V _arrowThis1866, int _argc1858, V y_1864, V j_1865, V _a1862, V _a1863, V[] _rest1859) => {
return InvokeC(Arr(((V)((-8D))), ((V)(8D))), "forEach", ref _ic[273], Fn((V _arrowThis1875, int _argc1867, V x_1873, V i_1874, V _a1871, V _a1872, V[] _rest1868) => {
return ((V)(f_1844.V(Call(node_1843, V.Undef, x_1873, y_1864, Add(((V)((ToNum(j_1865) * 2D))), i_1874))).Str));
}, 2, "", true));
}, 2, "", true));
u_1845 = ((V)(JsStrBuf.Begin().S("<defs><radialGradient id=\"p16hc\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.85\"/><stop offset=\"0.55\" stop-color=\"#5fd8ff\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#5fd8ff\" stop-opacity=\"0\"/></radialGradient></defs>").V(Call(fxEll_50, V.Undef, c_1840, ((V)(0D)), ((V)(0D)), ((V)(zc_1801)), ((V)(32D)), ((V)("url(#p16hc)")), Call(an_48, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(3.2))))).V(InvokeC(Call(rep_28, V.Undef, ((V)(2D)), Fn((V _arrowThis1883, int _argc1876, V i_1882, V _a1879, V _a1880, V _a1881, V[] _rest1877) => {
return Call(fxEll_50, V.Undef, c_1840, ((V)(0D)), ((V)(0D)), ((V)(zc_1801)), ((V)(16D)), ((V)(JsStrBuf.Begin().S("none\" stroke=\"#8ff6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(GetC(c_1840, "k", ref _ic[275]))))))).S("\" stroke-opacity=\"0.8").End())), Add(Add(Call(an_48, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((8D * ToNum(GetC(c_1840, "k", ref _ic[276]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((32D * ToNum(GetC(c_1840, "k", ref _ic[277]))))))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1882)) * 1.2)))), Call(an_48, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((8D * ToNum(GetC(c_1840, "k", ref _ic[278]))) * ToNum(GetC(X_9, "SA", ref _ic[279]))))))).S(";").V(Call(f1_23, V.Undef, ((V)(((32D * ToNum(GetC(c_1840, "k", ref _ic[280]))) * ToNum(GetC(X_9, "SA", ref _ic[281]))))))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1882)) * 1.2))))), Call(an_48, V.Undef, ((V)("stroke-opacity")), ((V)("0.9;0")), ((V)(2.4)), ((V)(((-ToNum(i_1882)) * 1.2))))));
}, 1, "", true)), "join", ref _ic[282], ((V)("")))).End()));
return NewObj(2).Put("front", ((V)(f_1844.Str))).Put("under", u_1845).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "pnest16", Fn((V _arrowThis1891, int _argc1884, V S_1890, V _a1887, V _a1888, V _a1889, V[] _rest1885) => {
V WHT_1892 = default;
V RED_1893 = default;
V CB_1894 = default;
double hw_1895 = 0;
double hd_1896 = 0;
V wallZ_1897 = default;
V wallX_1898 = default;
WHT_1892 = ((V)("#fbf6ec"));
RED_1893 = ((V)("#d9363b"));
CB_1894 = ((V)("#d8b88a"));
hw_1895 = 24D;
hd_1896 = 21D;
wallZ_1897 = Fn((V _arrowThis1908, int _argc1899, V z_1905, V h_1906, V sg_1907, V _a1904, V[] _rest1900) => {
V L_1909 = default;
L_1909 = Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), z_1905, ((V)((2D * hw_1895))), h_1906, ((V)(2.4)), WHT_1892, NewObj(2).Put("r", ((V)(1.2))).Put("mat", ((V)("pl"))).V));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis1917, int _argc1910, V i_1916, V _a1913, V _a1914, V _a1915, V[] _rest1911) => {
return InvokeC(L_1909, "push", ref _ic[283], Call(slab_15, V.Undef, ((V)((((-hw_1895) + 6D) + (ToNum(i_1916) * 12D)))), ((V)(0.4)), Add(z_1905, ((V)((ToNum(sg_1907) * 1.35)))), ((V)(6D)), ((V)((ToNum(h_1906) - 0.8))), ((V)(0.3)), RED_1893, NewObj(3).Put("r", ((V)(0.4))).Put("mat", ((V)("pl"))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
return Call(tiltAll_41, V.Undef, L_1909, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((ToNum(sg_1907) * 0.12))), Arr(((V)(0D)), ((V)(0D)), z_1905));
return default;
}, 3, "", true);
wallX_1898 = Fn((V _arrowThis1927, int _argc1918, V x_1924, V h_1925, V sg_1926, V _a1923, V[] _rest1919) => {
V L_1928 = default;
L_1928 = Arr(Call(box_12, V.Undef, x_1924, ((V)(0D)), ((V)(0D)), ((V)(2.4)), h_1925, ((V)((2D * hd_1896))), WHT_1892, NewObj(2).Put("r", ((V)(1.2))).Put("mat", ((V)("pl"))).V));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis1936, int _argc1929, V i_1935, V _a1932, V _a1933, V _a1934, V[] _rest1930) => {
return InvokeC(L_1928, "push", ref _ic[284], Call(box_12, V.Undef, Add(x_1924, ((V)((ToNum(sg_1926) * 1.35)))), ((V)(0.4)), ((V)((((-hd_1896) + 5D) + (ToNum(i_1935) * 10.6)))), ((V)(0.3)), ((V)((ToNum(h_1925) - 0.8))), ((V)(5.2)), RED_1893, NewObj(3).Put("r", ((V)(0.4))).Put("mat", ((V)("pl"))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
return Call(tiltAll_41, V.Undef, L_1928, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(((-ToNum(sg_1926)) * 0.12))), Arr(x_1924, ((V)(0D)), ((V)(0D))));
return default;
}, 3, "", true);
return NewObj(6).Put("w", ((V)(64D))).Put("d", ((V)(58D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(2D))).Put("h", ((V)(14D))).V)).Put("build", Fn((V _arrowThis1943, int _argc1937, V _a1939, V _a1940, V _a1941, V _a1942, V[] _rest1938) => {
V o_1944 = default;
o_1944 = Arr();
InvokeC(o_1944, "push", ref _ic[285], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((2D * hw_1895))), ((V)(2D)), ((V)((2D * hd_1896))), CB_1894, NewObj(2).Put("r", ((V)(1.5))).Put("mat", ((V)("pl"))).V));
InvokeC(InvokeC(Call(wallZ_1897, V.Undef, ((V)((-hd_1896))), ((V)(36D)), ((V)((-1D)))), "concat", ref _ic[287], Call(wallX_1898, V.Undef, ((V)((-hw_1895))), ((V)(28D)), ((V)((-1D)))), Call(wallX_1898, V.Undef, ((V)(hw_1895)), ((V)(28D)), ((V)(1D))), Call(wallZ_1897, V.Undef, ((V)(hd_1896)), ((V)(15D)), ((V)(1D)))), "forEach", ref _ic[288], Fn((V _arrowThis1952, int _argc1945, V s_1951, V _a1948, V _a1949, V _a1950, V[] _rest1946) => {
return InvokeC(o_1944, "push", ref _ic[286], s_1951);
}, 1, "", true));
InvokeC(o_1944, "push", ref _ic[289], Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(1D)), ((V)(((2D * hw_1895) - 6D))), ((V)(11D)), ((V)(((2D * hd_1896) - 6D))), ((V)("#fff3dc")), Call(F__32, V.Undef)), Call(ball_14, V.Undef, ((V)((-8D))), ((V)(12.5)), ((V)((-6D))), ((V)(6D)), ((V)("#ffe9c4")), Call(F__32, V.Undef, NewObj(4).Put("sy", ((V)(0.45))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).Put("shine", ((V)(0D))).V)));
InvokeC(Arr(Arr(((V)((-16D))), ((V)(25D)), ((V)((-16D)))), Arr(((V)((-10D))), ((V)(22D)), ((V)((-17D)))), Arr(((V)(14D)), ((V)(24D)), ((V)((-16D)))), Arr(((V)(18D)), ((V)(15.5)), ((V)((-10D)))), Arr(((V)((-17D))), ((V)(15D)), ((V)((-9D)))), Arr(((V)(6D)), ((V)(13.6)), ((V)(10D)))), "forEach", ref _ic[292], Fn((V _arrowThis1967, int _argc1953, V _a1955, V i_1959, V _a1957, V _a1958, V[] _rest1954) => {
V x_1962 = default;
V y_1964 = default;
V z_1966 = default;
{ V _t1960 = ListOf(_a1955);
{ V _t1961 = GetIdx(_t1960, 0D);
x_1962 = _t1961; }
{ V _t1963 = GetIdx(_t1960, 1D);
y_1964 = _t1963; }
{ V _t1965 = GetIdx(_t1960, 2D);
z_1966 = _t1965; }
}
return InvokeC(Call(kern_54, V.Undef, x_1962, y_1964, z_1966, ((V)(2D)), i_1959), "forEach", ref _ic[291], Fn((V _arrowThis1975, int _argc1968, V s_1974, V _a1971, V _a1972, V _a1973, V[] _rest1969) => {
return InvokeC(o_1944, "push", ref _ic[290], s_1974);
}, 1, "", true));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(0D)), ((V)(18D))), Arr(((V)(34D)), ((V)(0D)), ((V)(10D))), Arr(((V)((-30D))), ((V)(0D)), ((V)(22D)))), "forEach", ref _ic[295], Fn((V _arrowThis1990, int _argc1976, V _a1978, V i_1982, V _a1980, V _a1981, V[] _rest1977) => {
V x_1985 = default;
V y_1987 = default;
V z_1989 = default;
{ V _t1983 = ListOf(_a1978);
{ V _t1984 = GetIdx(_t1983, 0D);
x_1985 = _t1984; }
{ V _t1986 = GetIdx(_t1983, 1D);
y_1987 = _t1986; }
{ V _t1988 = GetIdx(_t1983, 2D);
z_1989 = _t1988; }
}
return InvokeC(Call(kern_54, V.Undef, x_1985, y_1987, z_1989, ((V)(1.8)), Add(i_1982, ((V)(2D)))), "forEach", ref _ic[294], Fn((V _arrowThis1998, int _argc1991, V s_1997, V _a1994, V _a1995, V _a1996, V[] _rest1992) => {
return InvokeC(o_1944, "push", ref _ic[293], s_1997);
}, 1, "", true));
}, 2, "", true));
return o_1944;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis2006, int _argc1999, V c_2005, V _a2002, V _a2003, V _a2004, V[] _rest2000) => {
V O_2007 = default;
V Vd_2008 = default;
V M_2009 = default;
O_2007 = Call(Call(rotF_38, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.12))), V.Undef, Arr(((V)(0D)), ((V)(8.4)), ((V)(1.4))));
Vd_2008 = Call(Call(rotF_38, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.12))), V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
M_2009 = Call(frame_53, V.Undef, GetC(c_2005, "p", ref _ic[296]), Arr(GetIdx(O_2007, 0D), GetIdx(O_2007, 1D), Add(GetIdx(O_2007, 2D), ((V)(hd_1896)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Vd_2008);
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_2009).S("\"><rect x=\"-16\" y=\"-4.2\" width=\"32\" height=\"8.4\" rx=\"4.2\" fill=\"#ffd23f\" stroke=\"#b8202a\" stroke-width=\"0.7\"/><text x=\"0\" y=\"2.2\" text-anchor=\"middle\" ").V(FONT_51).S(" font-size=\"6\" fill=\"#c8202a\" letter-spacing=\"0.4\">POPCORN</text></g>").End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
COUCH_62 = Arr(NewObj(2).Put("n", ((V)("Sage"))).Put("c", ((V)("#9cbf8a"))).V, NewObj(2).Put("n", ((V)("Coral"))).Put("c", ((V)("#e98f74"))).V, NewObj(2).Put("n", ((V)("Denim"))).Put("c", ((V)("#6f8fc0"))).V, NewObj(2).Put("n", ((V)("Mustard"))).Put("c", ((V)("#e0b04c"))).V, NewObj(2).Put("n", ((V)("Lilac"))).Put("c", ((V)("#b39ad8"))).V);
POD_63 = Arr(NewObj(2).Put("n", ((V)("Teal"))).Put("c", ((V)("#3fc7c9"))).V, NewObj(2).Put("n", ((V)("Violet"))).Put("c", ((V)("#8a6ee0"))).V, NewObj(2).Put("n", ((V)("Hot pink"))).Put("c", ((V)("#ff6fae"))).V, NewObj(2).Put("n", ((V)("Midnight"))).Put("c", ((V)("#3a4466"))).V);
CORD_64 = Arr(NewObj(2).Put("n", ((V)("Mustard"))).Put("c", ((V)("#d99a35"))).V, NewObj(2).Put("n", ((V)("Rust"))).Put("c", ((V)("#c4643a"))).V, NewObj(2).Put("n", ((V)("Olive"))).Put("c", ((V)("#8a9a4a"))).V, NewObj(2).Put("n", ((V)("Plum"))).Put("c", ((V)("#8a4f7a"))).V);
VELC_65 = Arr(NewObj(2).Put("n", ((V)("Emerald"))).Put("c", ((V)("#2f7a5e"))).V, NewObj(2).Put("n", ((V)("Blush"))).Put("c", ((V)("#d98a8f"))).V, NewObj(2).Put("n", ((V)("Navy"))).Put("c", ((V)("#34477a"))).V, NewObj(2).Put("n", ((V)("Mustard"))).Put("c", ((V)("#d0a03c"))).V);
EGG_66 = Arr(NewObj(2).Put("n", ((V)("Ice"))).Put("c", ((V)("#7fd6e0"))).V, NewObj(2).Put("n", ((V)("Lavender"))).Put("c", ((V)("#b6a2f0"))).V, NewObj(2).Put("n", ((V)("Peach"))).Put("c", ((V)("#ffb38a"))).V, NewObj(2).Put("n", ((V)("Mint"))).Put("c", ((V)("#8ee6b4"))).V);
Set(RD_8, "DEL16", New(G("Set"), Arr(((V)("MOV-027")), ((V)("MOV-039")), ((V)("MOV-059")), ((V)("MOV-079")), ((V)("MOV-099")), ((V)("LIV-034")), ((V)("LIV-074")), ((V)("LIV-094")))));
Set(RD_8, "SET16", NewObj(31).Put("MOV-013", NewObj(3).Put("name", ((V)("Old Futon"))).Put("spec", ((V)("futon16"))).Put("note", ((V)("A saggy blue futon on a pine slat frame: the mattress dips in the middle, a plaid patch covers a hole, a mustard blanket is crumpled on one end and an old striped pillow slumps on the other. Duct tape holds one leg together."))).V).Put("MOV-033", NewObj(4).Put("name", ((V)("Comfy Couch"))).Put("spec", ((V)("couch16"))).Put("colors", COUCH_62).Put("note", ((V)("A big puffy 3-seat couch on wooden legs: rolled arms, three fat seat cushions and three back cushions, two throw pillows, a striped knit throw folded over one arm and the TV remote on the other. Pick a colour."))).V).Put("MOV-053", NewObj(3).Put("name", ((V)("Leather Loveseat"))).Put("spec", ((V)("loveseat16"))).Put("note", ((V)("A cognac leather 2-seater with a tall rolled back and two thick diamond-tufted back cushions (pillowy diamonds with buttons in the dimples), plump seat cushions and padded arms with glowing cup holders. Sits on a black plinth with a warm light strip underneath."))).V).Put("MOV-073", NewObj(3).Put("name", ((V)("Recliner Sofa"))).Put("spec", ((V)("recliner16"))).Put("note", ((V)("Three caramel leather recliners in a row with consoles between them: cup holders with blue light rings, a cola and a tub of popcorn. The middle seat is reclined with its footrest out."))).V).Put("MOV-093", NewObj(5).Put("name", ((V)("Zero-G Pods"))).Put("spec", ((V)("pods16"))).Put("colors", POD_63).Put("live", ((V)("Floating"))).Put("note", ((V)("Three white egg pods floating over glowing hover pads, with cushy seats, a light line inside each shell and glowing drink pillars between them. Pick the cushion colour."))).V).Put("MOV-101", NewObj(3).Put("name", ((V)("Royal Cinema Seats"))).Put("spec", ((V)("royal16"))).Put("note", ((V)("Three crimson velvet cinema seats with tall arched channel-tufted backs framed in gold, padded arms on mahogany with gold medallions, on a mahogany step with little floor lights. Gold cup holders hold a soda and a gold tub of popcorn."))).V).Put("MOV-016", NewObj(3).Put("name", ((V)("Camp Chair"))).Put("spec", ((V)("camp16"))).Put("note", ((V)("A green folding camp chair on a black steel X frame, with canvas arms and a mesh cup holder holding a can of soda."))).V).Put("MOV-036", NewObj(4).Put("name", ((V)("Beanbag"))).Put("spec", ((V)("bean16"))).Put("colors", CORD_64).Put("note", ((V)("A big slouchy corduroy beanbag with a deep dent to sink into, a soft lump behind to lean on, a stitched seam round the bottom and a little tag. Pick a colour."))).V).Put("MOV-056", NewObj(4).Put("name", ((V)("Velvet Swivel Chair"))).Put("spec", ((V)("barrel16"))).Put("colors", VELC_65).Put("note", ((V)("A round velvet scallop chair: puffy channel tufts wrap round a deep button cushion, tall at the back and curving down into the arms, on a brass swivel base. Pick a colour."))).V).Put("MOV-076", NewObj(3).Put("name", ((V)("Wood Lounge Chair"))).Put("spec", ((V)("eames16"))).Put("note", ((V)("A classic rosewood lounge chair with black leather cushions and buttons, leaning back on a five-star base, with its matching footstool in front."))).V).Put("MOV-096", NewObj(5).Put("name", ((V)("Hover Egg Chair"))).Put("spec", ((V)("hover16"))).Put("colors", EGG_66).Put("live", ((V)("Massage lights"))).Put("note", ((V)("A white egg chair floating over a glowing hover pad. Light lines trace its opening and six massage lights pulse on the back cushion. Pick the cushion colour."))).V).Put("MOV-019", NewObj(3).Put("name", ((V)("Popcorn Box Bed"))).Put("spec", ((V)("pnest16"))).Put("note", ((V)("A giant red-and-white popcorn box turned into a pet bed: the front is cut low to climb in, a fluffy cushion fills the bottom and a few popcorn pieces are scattered around."))).V).Put("MOV-003", NewObj(1).Put("name", ((V)("Crate Table"))).V).Put("MOV-023", NewObj(1).Put("name", ((V)("Snack Table"))).V).Put("MOV-043", NewObj(1).Put("name", ((V)("Glass Coffee Table"))).V).Put("MOV-063", NewObj(1).Put("name", ((V)("Fridge Table"))).V).Put("MOV-083", NewObj(1).Put("name", ((V)("Holo Table"))).V).Put("MOV-007", NewObj(1).Put("name", ((V)("TV Tray"))).V).Put("MOV-047", NewObj(1).Put("name", ((V)("Brass Side Table"))).V).Put("MOV-067", NewObj(1).Put("name", ((V)("Marble Side Table"))).V).Put("MOV-087", NewObj(1).Put("name", ((V)("Robot Butler"))).V).Put("MOV-017", NewObj(1).Put("name", ((V)("Brick Shelf"))).V).Put("MOV-037", NewObj(1).Put("name", ((V)("DVD Tower"))).V).Put("MOV-057", NewObj(1).Put("name", ((V)("Wood Media Console"))).V).Put("MOV-077", NewObj(1).Put("name", ((V)("Movie Vault"))).V).Put("MOV-097", NewObj(1).Put("name", ((V)("Holo Movie Library"))).V).Put("MOV-008", NewObj(1).Put("name", ((V)("Candy & 3D Glasses"))).V).Put("MOV-028", NewObj(1).Put("name", ((V)("Popcorn Bucket"))).V).Put("MOV-048", NewObj(1).Put("name", ((V)("Director Kit"))).V).Put("MOV-068", NewObj(1).Put("name", ((V)("Gold Trophy"))).V).Put("MOV-088", NewObj(1).Put("name", ((V)("Holo Mascot"))).V).V);
edit15_67 = GetC(RD_8, "edit", ref _ic[297]);
Set(RD_8, "edit", Fn((V _arrowThis2017, int _argc2010, V rows_2016, V _a2013, V _a2014, V _a2015, V[] _rest2011) => {
return InvokeC(InvokeC(Call(edit15_67, V.Undef, rows_2016), "filter", ref _ic[305], Fn((V _arrowThis2033, int _argc2026, V r_2032, V _a2029, V _a2030, V _a2031, V[] _rest2027) => {
return (!(Truthy(InvokeC(GetC(RD_8, "DEL16", ref _ic[303]), "has", ref _ic[304], GetC(r_2032, "id", ref _ic[302])))) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[306], Fn((V _arrowThis2025, int _argc2018, V r_2024, V _a2021, V _a2022, V _a2023, V[] _rest2019) => {
return (Truthy(GetK(GetC(RD_8, "SET16", ref _ic[300]), GetC(r_2024, "id", ref _ic[301]))) ? Object_assign(NewObj(0).V, r_2024, GetK(GetC(RD_8, "SET16", ref _ic[298]), GetC(r_2024, "id", ref _ic[299]))) : r_2024);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H16", NewObj(23).Put("loft", loft_43).Put("xf", xf_39).Put("tilt", tilt_40).Put("tiltAll", tiltAll_41).Put("rotF", rotF_38).Put("rod", rod_44).Put("pipe", pipe_45).Put("fxEll", fxEll_50).Put("frame", frame_53).Put("kern", kern_54).Put("cup", cup_55).Put("holder", holder_56).Put("bobA", bobA_49).Put("an", an_48).Put("FONT", FONT_51).Put("W_", W__30).Put("M_", M__31).Put("F_", F__32).Put("L_", L__33).Put("PL", PL_34).Put("G_", G__35).Put("em", em_29).Put("rep", rep_28).V);
Set(RD_8, "PLUS16", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
