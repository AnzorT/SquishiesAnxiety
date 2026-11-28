// reno-plus26.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus26_js
    {


        static readonly IC[] _ic = new IC[579];
        public static void Run()
        {
Call(Named(boot_97 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V ball_12 = default;
V box_13 = default;
V cyl_14 = default;
V arcW_15 = default;
V disc_16 = default;
V pillowZ_17 = default;
V shade_18 = default;
V mix_19 = default;
V f1_20 = default;
V N_21 = default;
double PI_22 = 0;
V GOLD_23 = default;
V BR_24 = default;
V SA_25 = default;
V CA_26 = default;
V dec_27 = default;
V spot_28 = default;
V elP_29 = default;
V wv_30 = default;
V at_31 = default;
V ringY_32 = default;
V glue_33 = default;
V R0_34 = default;
V rep_35 = default;
V rod_36 = default;
V pipe_37 = default;
V tilt_38 = default;
V M__39 = default;
V W__40 = default;
V F__41 = default;
V PL_42 = default;
V em_43 = default;
V bobA_44 = default;
V fr2_45 = default;
V hatch_46 = default;
V wavy_47 = default;
V outline_48 = default;
V dots_49 = default;
V caps_50 = default;
V sides_51 = default;
V bbS_52 = default;
V add_53 = default;
V sub_54 = default;
V mul_55 = default;
V cr_56 = default;
V nz_57 = default;
V X3_58 = default;
V Y3_59 = default;
V Z3_60 = default;
V mvPts_61 = default;
V drop_62 = default;
V cen_63 = default;
V eS_64 = default;
V lineOn_65 = default;
V plane_66 = default;
V WH2_67 = default;
V nap_68 = default;
V fleck_69 = default;
V grainF_70 = default;
V roots_71 = default;
V btn_72 = default;
V tuftGrid_73 = default;
V GLY_74 = default;
V SHP_75 = default;
V ABC_ORDER_76 = default;
double SXc_77 = 0;
double SYc_78 = 0;
double SRc_79 = 0;
double MXc_80 = 0;
V CRG_81 = default;
V ringsSVG_82 = default;
V fruitDecor_83 = default;
V leaf_84 = default;
V mkFruit_85 = default;
V ikeMore_86 = default;
V terraMore_87 = default;
V big_88 = default;
V edit25_89 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[0]);
X_9 = GetC(G("window"), "House3D", ref _ic[1]);
if (!(Truthy((((((((RD_8 is var _t90 && !Truthy(_t90) ? _t90 : GetC(RD_8, "PLUS25", ref _ic[2])) is var _t91 && !Truthy(_t91) ? _t91 : GetC(RD_8, "H25", ref _ic[3])) is var _t92 && !Truthy(_t92) ? _t92 : GetC(RD_8, "H24", ref _ic[4])) is var _t93 && !Truthy(_t93) ? _t93 : GetC(RD_8, "H22", ref _ic[5])) is var _t94 && !Truthy(_t94) ? _t94 : GetC(RD_8, "H16", ref _ic[6])) is var _t95 && !Truthy(_t95) ? _t95 : X_9) is var _t96 && !Truthy(_t96) ? _t96 : GetC(X_9, "K", ref _ic[7]))))) {
Call(G("setTimeout"), V.Undef, boot_97.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS26", ref _ic[8]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[9]);
{ V _t98 = K_10;
if (_t98.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t98));
{ V _t99 = Get(_t98, "solid");
solid_11 = _t99; }
{ V _t100 = Get(_t98, "ball");
ball_12 = _t100; }
{ V _t101 = Get(_t98, "box");
box_13 = _t101; }
{ V _t102 = Get(_t98, "cyl");
cyl_14 = _t102; }
{ V _t103 = Get(_t98, "arcW");
arcW_15 = _t103; }
{ V _t104 = Get(_t98, "disc");
disc_16 = _t104; }
{ V _t105 = Get(_t98, "pillowZ");
pillowZ_17 = _t105; }
{ V _t106 = Get(_t98, "shade");
shade_18 = _t106; }
{ V _t107 = Get(_t98, "mix");
mix_19 = _t107; }
{ V _t108 = Get(_t98, "f1");
f1_20 = _t108; } }
N_21 = GetC(RD_8, "N", ref _ic[10]);
PI_22 = System.Math.PI;
GOLD_23 = ((V)("#e2b14a"));
BR_24 = ((V)("#d4a548"));
SA_25 = GetC(X_9, "SA", ref _ic[11]);
CA_26 = GetC(X_9, "CA", ref _ic[12]);
{ V _t109 = GetC(RD_8, "H24", ref _ic[13]);
if (_t109.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t109));
{ V _t110 = Get(_t109, "dec");
dec_27 = _t110; }
{ V _t111 = Get(_t109, "spot");
spot_28 = _t111; }
{ V _t112 = Get(_t109, "elP");
elP_29 = _t112; }
{ V _t113 = Get(_t109, "wv");
wv_30 = _t113; }
{ V _t114 = Get(_t109, "at");
at_31 = _t114; }
{ V _t115 = Get(_t109, "ringY");
ringY_32 = _t115; } }
{ V _t116 = GetC(RD_8, "H22", ref _ic[14]);
if (_t116.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t116));
{ V _t117 = Get(_t116, "glue");
glue_33 = _t117; }
{ V _t118 = Get(_t116, "R0");
R0_34 = _t118; } }
{ V _t119 = GetC(RD_8, "H16", ref _ic[15]);
if (_t119.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t119));
{ V _t120 = Get(_t119, "rep");
rep_35 = _t120; }
{ V _t121 = Get(_t119, "rod");
rod_36 = _t121; }
{ V _t122 = Get(_t119, "pipe");
pipe_37 = _t122; }
{ V _t123 = Get(_t119, "tilt");
tilt_38 = _t123; }
{ V _t124 = Get(_t119, "M_");
M__39 = _t124; }
{ V _t125 = Get(_t119, "W_");
W__40 = _t125; }
{ V _t126 = Get(_t119, "F_");
F__41 = _t126; }
{ V _t127 = Get(_t119, "PL");
PL_42 = _t127; }
{ V _t128 = Get(_t119, "em");
em_43 = _t128; }
{ V _t129 = Get(_t119, "bobA");
bobA_44 = _t129; } }
{ V _t130 = GetC(RD_8, "H25", ref _ic[16]);
if (_t130.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t130));
{ V _t131 = Get(_t130, "fr2");
fr2_45 = _t131; }
{ V _t132 = Get(_t130, "hatch");
hatch_46 = _t132; }
{ V _t133 = Get(_t130, "wavy");
wavy_47 = _t133; }
{ V _t134 = Get(_t130, "outline");
outline_48 = _t134; }
{ V _t135 = Get(_t130, "dots");
dots_49 = _t135; }
{ V _t136 = Get(_t130, "caps");
caps_50 = _t136; }
{ V _t137 = Get(_t130, "sides");
sides_51 = _t137; }
{ V _t138 = Get(_t130, "bbS");
bbS_52 = _t138; } }
add_53 = FnTup((V _arrowThis147, int _argc139, V a_145, V b_146, V _a143, V _a144, V[] _rest140) => {
return new Tup(Add(GetIdx(a_145, 0D), GetIdx(b_146, 0D)), Add(GetIdx(a_145, 1D), GetIdx(b_146, 1D)), Add(GetIdx(a_145, 2D), GetIdx(b_146, 2D)));
}, 2, "", true);
sub_54 = FnTup((V _arrowThis156, int _argc148, V a_154, V b_155, V _a152, V _a153, V[] _rest149) => {
return new Tup(((V)((ToNum(GetIdx(a_154, 0D)) - ToNum(GetIdx(b_155, 0D))))), ((V)((ToNum(GetIdx(a_154, 1D)) - ToNum(GetIdx(b_155, 1D))))), ((V)((ToNum(GetIdx(a_154, 2D)) - ToNum(GetIdx(b_155, 2D))))));
}, 2, "", true);
mul_55 = FnTup((V _arrowThis165, int _argc157, V a_163, V k_164, V _a161, V _a162, V[] _rest158) => {
return new Tup(((V)((ToNum(GetIdx(a_163, 0D)) * ToNum(k_164)))), ((V)((ToNum(GetIdx(a_163, 1D)) * ToNum(k_164)))), ((V)((ToNum(GetIdx(a_163, 2D)) * ToNum(k_164)))));
}, 2, "", true);
cr_56 = FnTup((V _arrowThis174, int _argc166, V a_172, V b_173, V _a170, V _a171, V[] _rest167) => {
return new Tup(((V)(((ToNum(GetIdx(a_172, 1D)) * ToNum(GetIdx(b_173, 2D))) - (ToNum(GetIdx(a_172, 2D)) * ToNum(GetIdx(b_173, 1D)))))), ((V)(((ToNum(GetIdx(a_172, 2D)) * ToNum(GetIdx(b_173, 0D))) - (ToNum(GetIdx(a_172, 0D)) * ToNum(GetIdx(b_173, 2D)))))), ((V)(((ToNum(GetIdx(a_172, 0D)) * ToNum(GetIdx(b_173, 1D))) - (ToNum(GetIdx(a_172, 1D)) * ToNum(GetIdx(b_173, 0D)))))));
}, 2, "", true);
nz_57 = FnTup((V _arrowThis182, int _argc175, V a_181, V _a178, V _a179, V _a180, V[] _rest176) => {
V L_183 = default;
L_183 = (((V)(Hypot(ToNum(GetIdx(a_181, 0D)), ToNum(GetIdx(a_181, 1D)), ToNum(GetIdx(a_181, 2D))))) is var _t184 && Truthy(_t184) ? _t184 : ((V)(1D)));
return new Tup(((V)((ToNum(GetIdx(a_181, 0D)) / ToNum(L_183)))), ((V)((ToNum(GetIdx(a_181, 1D)) / ToNum(L_183)))), ((V)((ToNum(GetIdx(a_181, 2D)) / ToNum(L_183)))));
return default;
}, 1, "", true);
X3_58 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)));
Y3_59 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
Z3_60 = Arr(((V)(0D)), ((V)(0D)), ((V)(1D)));
mvPts_61 = Fn((V _arrowThis193, int _argc185, V S_191, V f_192, V _a189, V _a190, V[] _rest186) => {
V seen_194 = default;
V mv_195 = default;
seen_194 = New(G("Set"));
mv_195 = Fn((V _arrowThis203, int _argc196, V p_202, V _a199, V _a200, V _a201, V[] _rest197) => {
Tup q_204 = default;
if (Truthy(InvokeC(seen_194, "has", ref _ic[17], p_202))) {
return default;
}
InvokeC(seen_194, "add", ref _ic[18], p_202);
q_204 = CallT(f_192, V.Undef, p_202);
SetIdx(p_202, 0D, q_204.Get(0));
SetIdx(p_202, 1D, q_204.Get(1));
SetIdx(p_202, 2D, q_204.Get(2));
return default;
}, 1, "", true);
InvokeC(GetC(S_191, "pts", ref _ic[19]), "forEach", ref _ic[20], mv_195);
InvokeC(GetC(S_191, "faces", ref _ic[23]), "forEach", ref _ic[24], Fn((V _arrowThis212, int _argc205, V F_211, V _a208, V _a209, V _a210, V[] _rest206) => {
return InvokeC(GetC(F_211, "q", ref _ic[21]), "forEach", ref _ic[22], mv_195);
}, 1, "", true));
return default;
}, 2, "", true);
drop_62 = Fn((V _arrowThis221, int _argc213, V o_219, V pred_220, V _a217, V _a218, V[] _rest214) => {
V del_222 = default;
double g_223 = 0;
del_222 = New(G("Set"), InvokeC(o_219, "filter", ref _ic[25], pred_220));
g_223 = 1D;
while (NumTruthy(g_223)) {
g_223 = 0D;
InvokeC(o_219, "forEach", ref _ic[31], Fn((V _arrowThis231, int _argc224, V S_230, V _a227, V _a228, V _a229, V[] _rest225) => {
if (Truthy(((GetC(S_230, "par", ref _ic[26]) is var _t232 && !Truthy(_t232) ? _t232 : InvokeC(del_222, "has", ref _ic[28], GetC(S_230, "par", ref _ic[27]))) is var _t233 && !Truthy(_t233) ? _t233 : (!(Truthy(InvokeC(del_222, "has", ref _ic[29], S_230))) ? V.True : V.False)))) {
InvokeC(del_222, "add", ref _ic[30], S_230);
g_223 = 1D;
}
return default;
}, 1, "", true));
}
{
double i_234 = 0;
i_234 = (ToNum(GetC(o_219, "length", ref _ic[32])) - 1D);
while (true) {
if (!((i_234 >= 0D))) break;
if (Truthy(InvokeC(del_222, "has", ref _ic[33], GetIdx(o_219, i_234)))) {
InvokeC(o_219, "splice", ref _ic[34], ((V)(i_234)), ((V)(1D)));
}
i_234--;
}
}
return default;
}, 2, "", true);
cen_63 = FnTup((V _arrowThis243, int _argc236, V S_242, V _a239, V _a240, V _a241, V[] _rest237) => {
Tup L_244 = default;
L_244 = CallT(bbS_52, V.Undef, S_242);
return new Tup(((V)((ToNum(Add(L_244.Get(0), L_244.Get(1))) / 2D))), ((V)((ToNum(Add(L_244.Get(2), L_244.Get(3))) / 2D))), ((V)((ToNum(Add(L_244.Get(4), L_244.Get(5))) / 2D))));
return default;
}, 1, "", true);
eS_64 = Fn((V _arrowThis255, int _argc245, V c_251, V a_252, V b_253, V cz_254, V[] _rest246) => {
return FnTup((V _arrowThis263, int _argc256, V d_262, V _a259, V _a260, V _a261, V[] _rest257) => {
Tup u_264 = default;
u_264 = CallT(nz_57, V.Undef, d_262);
return new Tup(Call(add_53, V.Undef, c_251, Arr(((V)((ToNum(u_264.Get(0)) * ToNum(a_252)))), ((V)((ToNum(u_264.Get(1)) * ToNum(b_253)))), ((V)((ToNum(u_264.Get(2)) * ToNum(cz_254)))))), Call(nz_57, V.Undef, Arr(((V)((ToNum(u_264.Get(0)) / ToNum(a_252)))), ((V)((ToNum(u_264.Get(1)) / ToNum(b_253)))), ((V)((ToNum(u_264.Get(2)) / ToNum(cz_254)))))));
return default;
}, 1, "", true);
}, 4, "", true);
lineOn_65 = Fn((V _arrowThis276, int _argc265, V D_271, V f_272, V m_273, V w_274, V[] _rest266) => {
V Q_277 = default;
V tp_275 = default;
tp_275 = (_argc265 > 4 ? _rest266[0] : V.Undef);
Q_277 = Call(rep_35, V.Undef, Add(m_273, ((V)(1D))), Fn((V _arrowThis285, int _argc278, V i_284, V _a281, V _a282, V _a283, V[] _rest279) => {
return Call(f_272, V.Undef, ((V)((ToNum(i_284) / ToNum(m_273)))));
}, 1, "", true));
InvokeC(D_271, "line", ref _ic[37], InvokeC(Q_277, "map", ref _ic[35], Fn((V _arrowThis293, int _argc286, V q_292, V _a289, V _a290, V _a291, V[] _rest287) => {
return GetIdx(q_292, 0D);
}, 1, "", true)), InvokeC(Q_277, "map", ref _ic[36], Fn((V _arrowThis301, int _argc294, V q_300, V _a297, V _a298, V _a299, V[] _rest295) => {
return GetIdx(q_300, 1D);
}, 1, "", true)), w_274, tp_275);
return default;
}, 5, "", true);
plane_66 = Fn((V _arrowThis311, int _argc302, V c_308, V u_309, V v_310, V _a307, V[] _rest303) => {
return FnTup((V _arrowThis320, int _argc312, V a_318, V b_319, V _a316, V _a317, V[] _rest313) => {
return CallT(add_53, V.Undef, c_308, Call(add_53, V.Undef, Call(mul_55, V.Undef, u_309, a_318), Call(mul_55, V.Undef, v_310, b_319)));
}, 2, "", true);
}, 3, "", true);
WH2_67 = FnTup((V _arrowThis328, int _argc321, V G_327, V _a324, V _a325, V _a326, V[] _rest322) => {
V xs_329 = default;
V ys_330 = default;
xs_329 = InvokeC(GetC(G_327, "P", ref _ic[38]), "map", ref _ic[39], Fn((V _arrowThis338, int _argc331, V q_337, V _a334, V _a335, V _a336, V[] _rest332) => {
return GetIdx(q_337, 0D);
}, 1, "", true));
ys_330 = InvokeC(GetC(G_327, "P", ref _ic[40]), "map", ref _ic[41], Fn((V _arrowThis346, int _argc339, V q_345, V _a342, V _a343, V _a344, V[] _rest340) => {
return GetIdx(q_345, 1D);
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_329).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_329).V))))), ((V)((ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_330).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_330).V))))));
return default;
}, 1, "", true);
nap_68 = Fn((V _arrowThis358, int _argc347, V D1_353, V D2_354, V F_355, V R_356, V[] _rest348) => {
V n_357 = default;
n_357 = (_argc347 > 4 ? _rest348[0] : V.Undef);
return Call(rep_35, V.Undef, n_357, Fn((V _arrowThis366, int _argc359, V i_365, V _a362, V _a363, V _a364, V[] _rest360) => {
double ph_367 = 0;
double yy_368 = 0;
double amp_369 = 0;
ph_367 = (ToNum(Call(R_356, V.Undef)) * 6D);
yy_368 = ((ToNum(Call(R_356, V.Undef)) * 0.8) - 0.4);
amp_369 = (0.05 + (ToNum(Call(R_356, V.Undef)) * 0.08));
Call(wavy_47, V.Undef, (NumTruthy((ToNum(i_365) % 2D)) ? D2_354 : D1_353), F_355, FnTup((V _arrowThis378, int _argc370, V t_376, V G_377, V _a374, V _a375, V[] _rest371) => {
V W_379 = default;
V H_380 = default;
{ Tup _t381 = CallT(WH2_67, V.Undef, G_377).Listed();
W_379 = _t381.Get(0);
H_380 = _t381.Get(1);
}
return new Tup(((V)((((-ToNum(W_379)) / 2D) + (ToNum(W_379) * ToNum(t_376))))), ((V)(((yy_368 * ToNum(H_380)) + ((FdLibm.Sin(((ToNum(t_376) * 5D) + ph_367)) * ToNum(H_380)) * amp_369)))));
return default;
}, 2, "", true), ((V)(24D)), ((V)((1.6 + (ToNum(Call(R_356, V.Undef)) * 2D)))), ((V)(1D)));
return default;
}, 1, "", true));
}, 5, "", true);
fleck_69 = Fn((V _arrowThis394, int _argc382, V D1_388, V D2_389, V F_390, V R_391, V[] _rest383) => {
V G_395 = default;
V W_396 = default;
V H_397 = default;
V n_392 = default;
V r_393 = default;
n_392 = (_argc382 > 4 ? _rest383[0] : V.Undef);
r_393 = (_argc382 > 5 ? _rest383[1] : V.Undef);
G_395 = Call(fr2_45, V.Undef, F_390);
{ Tup _t398 = CallT(WH2_67, V.Undef, G_395).Listed();
W_396 = _t398.Get(0);
H_397 = _t398.Get(1);
}
Call(rep_35, V.Undef, n_392, Fn((V _arrowThis406, int _argc399, V k_405, V _a402, V _a403, V _a404, V[] _rest400) => {
double a_407 = 0;
double b_408 = 0;
double rr_409 = 0;
a_407 = (((ToNum(Call(R_391, V.Undef)) - 0.5) * ToNum(W_396)) * 0.9);
b_408 = (((ToNum(Call(R_391, V.Undef)) - 0.5) * ToNum(H_397)) * 0.9);
rr_409 = (ToNum(r_393) * (0.6 + (ToNum(Call(R_391, V.Undef)) * 0.8)));
Call(spot_28, V.Undef, (NumTruthy((ToNum(k_405) % 2D)) ? D2_389 : D1_388), InvokeC(G_395, "at", ref _ic[42], ((V)(a_407)), ((V)(b_408))), GetC(G_395, "n", ref _ic[43]), ((V)(rr_409)), ((V)((rr_409 * 0.8))), ((V)((ToNum(Call(R_391, V.Undef)) * 3D))), ((V)(6D)));
return default;
}, 1, "", true));
return default;
}, 6, "", true);
grainF_70 = Fn((V _arrowThis422, int _argc410, V D1_416, V D2_417, V F_418, V R_419, V[] _rest411) => {
V G_423 = default;
double best_424 = 0;
double th_425 = 0;
Tup dir_426 = default;
Tup m_427 = default;
V E_428 = default;
double n_429 = 0;
V sp_420 = default;
V w_421 = default;
sp_420 = (_argc410 > 4 ? _rest411[0] : V.Undef);
w_421 = (_argc410 > 5 ? _rest411[1] : V.Undef);
G_423 = Call(fr2_45, V.Undef, F_418);
best_424 = 0D;
th_425 = 0D;
InvokeC(GetC(G_423, "P", ref _ic[47]), "forEach", ref _ic[48], Fn((V _arrowThis438, int _argc430, V p_436, V i_437, V _a434, V _a435, V[] _rest431) => {
V q_439 = default;
double L_440 = 0;
q_439 = GetIdx(GetC(G_423, "P", ref _ic[44]), (ToNum(Add(i_437, ((V)(1D)))) % ToNum(GetC(GetC(G_423, "P", ref _ic[45]), "length", ref _ic[46]))));
L_440 = Hypot((ToNum(GetIdx(q_439, 0D)) - ToNum(GetIdx(p_436, 0D))), (ToNum(GetIdx(q_439, 1D)) - ToNum(GetIdx(p_436, 1D))));
if ((L_440 > best_424)) {
best_424 = L_440;
th_425 = FdLibm.Atan2((ToNum(GetIdx(q_439, 1D)) - ToNum(GetIdx(p_436, 1D))), (ToNum(GetIdx(q_439, 0D)) - ToNum(GetIdx(p_436, 0D))));
}
return default;
}, 2, "", true));
dir_426 = new Tup(((V)(FdLibm.Cos(th_425))), ((V)(FdLibm.Sin(th_425))));
m_427 = new Tup(((V)((-ToNum(dir_426.Get(1))))), dir_426.Get(0));
E_428 = InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(InvokeC(GetC(G_423, "P", ref _ic[49]), "map", ref _ic[50], Fn((V _arrowThis448, int _argc441, V q_447, V _a444, V _a445, V _a446, V[] _rest442) => {
return ((V)(Hypot(ToNum(GetIdx(q_447, 0D)), ToNum(GetIdx(q_447, 1D)))));
}, 1, "", true))).V);
n_429 = Max(1D, System.Math.Floor(((2D * ToNum(E_428)) / ToNum(sp_420))));
Call(rep_35, V.Undef, ((V)(n_429)), Fn((V _arrowThis456, int _argc449, V k_455, V _a452, V _a453, V _a454, V[] _rest450) => {
double s_457 = 0;
double ph_458 = 0;
s_457 = (((-ToNum(E_428)) + (ToNum(Add(k_455, ((V)(0.5)))) * ToNum(sp_420))) + (((ToNum(Call(R_419, V.Undef)) - 0.5) * ToNum(sp_420)) * 0.5));
ph_458 = (ToNum(Call(R_419, V.Undef)) * 6D);
Call(wavy_47, V.Undef, (NumTruthy((ToNum(k_455) % 2D)) ? D2_417 : D1_416), F_418, FnTup((V _arrowThis466, int _argc459, V t_465, V _a462, V _a463, V _a464, V[] _rest460) => {
double u_467 = 0;
double off_468 = 0;
u_467 = ((-ToNum(E_428)) + ((2D * ToNum(E_428)) * ToNum(t_465)));
off_468 = (s_457 + (0.4 * FdLibm.Sin(((u_467 * 0.13) + ph_458))));
return new Tup(((V)(((ToNum(dir_426.Get(0)) * u_467) + (ToNum(m_427.Get(0)) * off_468)))), ((V)(((ToNum(dir_426.Get(1)) * u_467) + (ToNum(m_427.Get(1)) * off_468)))));
return default;
}, 1, "", true), ((V)(26D)), ((V)((ToNum((w_421 is var _t469 && Truthy(_t469) ? _t469 : ((V)(0.25)))) * (0.7 + (ToNum(Call(R_419, V.Undef)) * 0.6))))), ((V)(1D)));
return default;
}, 1, "", true));
return default;
}, 6, "", true);
roots_71 = Fn((V _arrowThis477, int _argc470, V o_476, V _a473, V _a474, V _a475, V[] _rest471) => {
return InvokeC(o_476, "filter", ref _ic[55], Fn((V _arrowThis485, int _argc478, V S_484, V _a481, V _a482, V _a483, V[] _rest479) => {
return (((S_484 is var _t486 && !Truthy(_t486) ? _t486 : GetC(S_484, "pts", ref _ic[51])) is var _t487 && !Truthy(_t487) ? _t487 : GetC(GetC(S_484, "pts", ref _ic[52]), "length", ref _ic[53])) is var _t488 && !Truthy(_t488) ? _t488 : (!(Truthy(GetC(S_484, "par", ref _ic[54]))) ? V.True : V.False));
}, 1, "", true));
}, 1, "", true);
{
V ch0_489 = default;
ch0_489 = GetC(N_21, "chester", ref _ic[56]);
Set(N_21, "chester", Fn((V _arrowThis497, int _argc490, V S_496, V _a493, V _a494, V _a495, V[] _rest491) => {
V D_498 = default;
V n_499 = default;
V chn_500 = default;
double AW_501 = 0;
double Wd_502 = 0;
double BZ0_503 = 0;
double z0_504 = 0;
double ZF_505 = 0;
double xr_506 = 0;
double kx_507 = 0;
double kz_508 = 0;
V L0_509 = default;
D_498 = Call(ch0_489, V.Undef, S_496);
n_499 = (GetC(S_496, "n", ref _ic[57]) is var _t510 && Truthy(_t510) ? _t510 : ((V)(3D)));
chn_500 = (SEqS(GetC(S_496, "st", ref _ic[58]), "channel") ? V.True : V.False);
AW_501 = (Truthy(chn_500) ? 21D : 24D);
Wd_502 = ((ToNum(n_499) * 58D) + (AW_501 * 2D));
BZ0_503 = (-47D);
z0_504 = (BZ0_503 + 3D);
ZF_505 = 47D;
xr_506 = ((Wd_502 / 2D) - AW_501);
kx_507 = ((xr_506 - 0.45) / ((Wd_502 / 2D) - 1D));
kz_508 = ((ZF_505 - BZ0_503) / (ZF_505 - z0_504));
L0_509 = GetC(D_498, "layers", ref _ic[59]);
Set(D_498, "layers", InvokeC(L0_509, "map", ref _ic[64], Fn((V _arrowThis519, int _argc511, V L_517, V i_518, V _a515, V _a516, V[] _rest512) => {
return (SEqN(i_518, 0D) ? Object_assign(NewObj(0).V, L_517, NewObj(1).Put("build", Fn((V _arrowThis527, int _argc520, V P_526, V _a523, V _a524, V _a525, V[] _rest521) => {
V o_528 = default;
o_528 = InvokeC(L_517, "build", ref _ic[60], P_526);
InvokeC(Call(roots_71, V.Undef, o_528), "forEach", ref _ic[61], Fn((V _arrowThis536, int _argc529, V S0_535, V _a532, V _a533, V _a534, V[] _rest530) => {
return Call(mvPts_61, V.Undef, S0_535, FnTup((V _arrowThis544, int _argc537, V p_543, V _a540, V _a541, V _a542, V[] _rest538) => {
return new Tup(((V)((ToNum(GetIdx(p_543, 0D)) * kx_507))), GetIdx(p_543, 1D), GetIdx(p_543, 2D));
}, 1, "", true));
}, 1, "", true));
return o_528;
return default;
}, 1, "build", true)).V) : ((SEqN(i_518, 1D) || SEqN(i_518, 3D)) ? Object_assign(NewObj(0).V, L_517, NewObj(1).Put("build", Fn((V _arrowThis552, int _argc545, V P_551, V _a548, V _a549, V _a550, V[] _rest546) => {
V o_553 = default;
o_553 = InvokeC(L_517, "build", ref _ic[62], P_551);
InvokeC(Call(roots_71, V.Undef, o_553), "forEach", ref _ic[63], Fn((V _arrowThis561, int _argc554, V S0_560, V _a557, V _a558, V _a559, V[] _rest555) => {
return Call(mvPts_61, V.Undef, S0_560, FnTup((V _arrowThis569, int _argc562, V p_568, V _a565, V _a566, V _a567, V[] _rest563) => {
return new Tup(GetIdx(p_568, 0D), GetIdx(p_568, 1D), (LtN(GetIdx(p_568, 2D), ZF_505) ? ((V)((ZF_505 - ((ZF_505 - ToNum(GetIdx(p_568, 2D))) * kz_508)))) : GetIdx(p_568, 2D)));
}, 1, "", true));
}, 1, "", true));
return o_553;
return default;
}, 1, "build", true)).V) : L_517));
}, 2, "", true)));
Set(D_498, "geo26", NewObj(14).Put("n", n_499).Put("AW", ((V)(AW_501))).Put("Wd", ((V)(Wd_502))).Put("xl", ((V)((-xr_506)))).Put("xr", ((V)(xr_506))).Put("BZ0", ((V)(BZ0_503))).Put("BZ1", ((V)((BZ0_503 + 18D)))).Put("ZF", ((V)(ZF_505))).Put("RT", ((V)(22D))).Put("ST", ((V)(31D))).Put("CT", ((V)(44D))).Put("TOP", ((V)((22D + (Truthy(chn_500) ? 50D : 46D))))).Put("rollY", ((V)(((22D + (Truthy(chn_500) ? 50D : 46D)) - (Truthy(chn_500) ? 5D : 6D))))).Put("rB", ((V)((Truthy(chn_500) ? 6D : 7.6)))).V);
return D_498;
return default;
}, 1, "", true));
}
btn_72 = Fn((V _arrowThis580, int _argc570, V c_576, V n_577, V col_578, V r_579, V[] _rest571) => {
return Call(ball_12, V.Undef, GetIdx(c_576, 0D), ((V)((ToNum(GetIdx(c_576, 1D)) - ToNum(r_579)))), GetIdx(c_576, 2D), r_579, col_578, Object_assign(NewObj(5).Put("k", ((V)(3D))).Put("n", ((V)(9D))).Put("mat", ((V)("fab"))).Put("shine", ((V)(0D))).Put("noOut", ((V)(1D))).V, ((System.Math.Abs(ToNum(GetIdx(n_577, 0D))) > 0.5) ? NewObj(1).Put("sx", ((V)(0.45))).V : NewObj(1).Put("sz", ((V)(0.45))).V)));
}, 4, "", true);
tuftGrid_73 = Fn((V _arrowThis597, int _argc581, V on_587, V host_588, V PT_589, V n_590, V[] _rest582) => {
V DK_598 = default;
V DM_599 = default;
V HL_600 = default;
V HL2_601 = default;
double cols_602 = 0;
double rows_603 = 0;
double da_604 = 0;
double db_605 = 0;
V G_606 = default;
V B_607 = default;
V BH_608 = default;
V a0_591 = default;
V a1_592 = default;
V b0_593 = default;
V b1_594 = default;
V F0_595 = default;
V pleat_596 = default;
a0_591 = (_argc581 > 4 ? _rest582[0] : V.Undef);
a1_592 = (_argc581 > 5 ? _rest582[1] : V.Undef);
b0_593 = (_argc581 > 6 ? _rest582[2] : V.Undef);
b1_594 = (_argc581 > 7 ? _rest582[3] : V.Undef);
F0_595 = (_argc581 > 8 ? _rest582[4] : V.Undef);
pleat_596 = (_argc581 > 9 ? _rest582[5] : V.Undef);
DK_598 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, F0_595, ((V)(0.5))), NewObj(1).Put("op", ((V)(0.6))).V);
DM_599 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, F0_595, ((V)(0.38))), NewObj(1).Put("op", ((V)(0.55))).V);
HL_600 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, F0_595, ((V)("#ffffff")), ((V)(0.32))), NewObj(1).Put("op", ((V)(0.24))).V);
HL2_601 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, F0_595, ((V)("#ffffff")), ((V)(0.18))), NewObj(1).Put("op", ((V)(0.2))).V);
cols_602 = Max(2D, Round(((ToNum(a1_592) - ToNum(a0_591)) / 9.2)));
rows_603 = Max(1D, Round(((ToNum(b1_594) - ToNum(b0_593)) / 7.4)));
da_604 = ((ToNum(a1_592) - ToNum(a0_591)) / cols_602);
db_605 = ((ToNum(b1_594) - ToNum(b0_593)) / rows_603);
G_606 = New(G("Map"));
B_607 = Arr();
{
double j_609 = 0;
j_609 = 0D;
while (true) {
if (!((j_609 <= rows_603))) break;
{
double i_611 = 0;
i_611 = 0D;
while (true) {
if (!((i_611 <= cols_602))) break;
if ((((i_611 + j_609) % 2D) == 0D)) {
V q_613 = default;
q_613 = Arr(Add(a0_591, ((V)((i_611 * da_604)))), Add(b0_593, ((V)((j_609 * db_605)))));
InvokeC(G_606, "set", ref _ic[65], ((V)(JsStrBuf.Begin().N(i_611).S(",").N(j_609).End())), q_613);
InvokeC(B_607, "push", ref _ic[66], Arr(q_613, ((V)(i_611)), ((V)(j_609))));
}
i_611++;
}
}
j_609++;
}
}
{
double j_614 = 0;
j_614 = 0D;
while (true) {
if (!((j_614 <= rows_603))) break;
{
double i_616 = 0;
i_616 = 0D;
while (true) {
if (!((i_616 <= cols_602))) break;
if ((((((((i_616 + j_614) % 2D) == 1D) && (i_616 > 0D)) && (i_616 < cols_602)) && (j_614 > 0D)) && (j_614 < rows_603))) {
Call(spot_28, V.Undef, HL_600, Call(PT_589, V.Undef, ((V)((ToNum(Add(a0_591, ((V)((i_616 * da_604))))) - 0.6))), Add(Add(b0_593, ((V)((j_614 * db_605)))), ((V)(0.5)))), n_590, ((V)((da_604 * 0.32))), ((V)((db_605 * 0.26))), ((V)(0D)), ((V)(10D)));
Call(spot_28, V.Undef, HL2_601, Call(PT_589, V.Undef, ((V)((ToNum(Add(a0_591, ((V)((i_616 * da_604))))) - 0.3))), Add(Add(b0_593, ((V)((j_614 * db_605)))), ((V)(0.3)))), n_590, ((V)((da_604 * 0.5))), ((V)((db_605 * 0.42))), ((V)(0D)), ((V)(12D)));
}
i_616++;
}
}
j_614++;
}
}
InvokeC(B_607, "forEach", ref _ic[73], Fn((V _arrowThis631, int _argc618, V _a620, V _a621, V _a622, V _a623, V[] _rest619) => {
V q_626 = default;
V i_628 = default;
V j_630 = default;
{ V _t624 = ListOf(_a620);
{ V _t625 = GetIdx(_t624, 0D);
q_626 = _t625; }
{ V _t627 = GetIdx(_t624, 1D);
i_628 = _t627; }
{ V _t629 = GetIdx(_t624, 2D);
j_630 = _t629; }
}
Call(spot_28, V.Undef, DM_599, Call(PT_589, V.Undef, GetIdx(q_626, 0D), GetIdx(q_626, 1D)), n_590, ((V)(2.5)), ((V)(2.1)), ((V)(0D)), ((V)(12D)));
InvokeC(Arr(Arr(((V)(1D)), ((V)(1D))), Arr(((V)(1D)), ((V)((-1D))))), "forEach", ref _ic[70], Fn((V _arrowThis643, int _argc632, V _a634, V _a635, V _a636, V _a637, V[] _rest633) => {
V t_644 = default;
V di_640 = default;
V dj_642 = default;
{ V _t638 = ListOf(_a634);
{ V _t639 = GetIdx(_t638, 0D);
di_640 = _t639; }
{ V _t641 = GetIdx(_t638, 1D);
dj_642 = _t641; }
}
t_644 = InvokeC(G_606, "get", ref _ic[67], ((V)(JsStrBuf.Begin().V(Add(i_628, di_640)).S(",").V(Add(j_630, dj_642)).End())));
if (!(Truthy(t_644))) {
return default;
}
InvokeC(DK_598, "line", ref _ic[68], Arr(Call(PT_589, V.Undef, GetIdx(q_626, 0D), GetIdx(q_626, 1D)), Call(PT_589, V.Undef, GetIdx(t_644, 0D), GetIdx(t_644, 1D))), n_590, ((V)(0.42)));
InvokeC(HL_600, "line", ref _ic[69], Arr(Call(PT_589, V.Undef, Add(GetIdx(q_626, 0D), ((V)(0.45))), Add(GetIdx(q_626, 1D), ((V)(0.4)))), Call(PT_589, V.Undef, Add(GetIdx(t_644, 0D), ((V)(0.45))), Add(GetIdx(t_644, 1D), ((V)(0.4))))), n_590, ((V)(0.3)));
return default;
}, 1, "", true));
if ((!pleat_596.IsNullish && SEqN(j_630, 0D))) {
InvokeC(DK_598, "line", ref _ic[71], Arr(Call(PT_589, V.Undef, GetIdx(q_626, 0D), GetIdx(q_626, 1D)), Call(PT_589, V.Undef, GetIdx(q_626, 0D), pleat_596)), n_590, ((V)(0.36)));
InvokeC(HL_600, "line", ref _ic[72], Arr(Call(PT_589, V.Undef, Add(GetIdx(q_626, 0D), ((V)(0.5))), GetIdx(q_626, 1D)), Call(PT_589, V.Undef, Add(GetIdx(q_626, 0D), ((V)(0.5))), pleat_596)), n_590, ((V)(0.25)));
}
return default;
}, 1, "", true));
Call(on_587, V.Undef, host_588, Arr(HL2_601, HL_600, DM_599, DK_598));
Call(on_587, V.Undef, host_588, InvokeC(B_607, "map", ref _ic[74], Fn((V _arrowThis654, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
V q_653 = default;
{ V _t651 = ListOf(_a647);
{ V _t652 = GetIdx(_t651, 0D);
q_653 = _t652; }
}
return Call(btn_72, V.Undef, Call(add_53, V.Undef, Call(PT_589, V.Undef, GetIdx(q_653, 0D), GetIdx(q_653, 1D)), Call(mul_55, V.Undef, n_590, ((V)(0.2)))), n_590, Call(shade_18, V.Undef, F0_595, ((V)(0.42))), ((V)(1.25)));
}, 1, "", true)), n_590);
BH_608 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, F0_595, ((V)("#ffffff")), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(B_607, "forEach", ref _ic[75], Fn((V _arrowThis664, int _argc655, V _a657, V _a658, V _a659, V _a660, V[] _rest656) => {
V q_663 = default;
{ V _t661 = ListOf(_a657);
{ V _t662 = GetIdx(_t661, 0D);
q_663 = _t662; }
}
return Call(spot_28, V.Undef, BH_608, Call(add_53, V.Undef, Call(PT_589, V.Undef, ((V)((ToNum(GetIdx(q_663, 0D)) - 0.35))), Add(GetIdx(q_663, 1D), ((V)(0.35)))), Call(mul_55, V.Undef, n_590, ((V)(0.78)))), n_590, ((V)(0.4)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_587, V.Undef, host_588, Arr(BH_608));
return default;
}, 10, "", true);
Set(N_21, "chester26V", Fn((V _arrowThis672, int _argc665, V S_671, V _a668, V _a669, V _a670, V[] _rest666) => {
V B_673 = default;
V g_674 = default;
V D_675 = default;
B_673 = InvokeC(N_21, "chester25V2", ref _ic[76], S_671);
g_674 = GetC(InvokeC(N_21, "chester", ref _ic[77], S_671), "geo26", ref _ic[78]);
D_675 = Object_assign(NewObj(0).V, B_673);
Set(D_675, "layers", InvokeC(GetC(B_673, "layers", ref _ic[111]), "map", ref _ic[112], Fn((V _arrowThis684, int _argc676, V L_682, V i_683, V _a680, V _a681, V[] _rest677) => {
return Object_assign(NewObj(0).V, L_682, NewObj(2).Put("wrap", Fn((V _arrowThis693, int _argc685, V p_691, V s_692, V _a689, V _a690, V[] _rest686) => {
return s_692;
}, 2, "wrap", true)).Put("build", Fn((V _arrowThis701, int _argc694, V P_700, V _a697, V _a698, V _a699, V[] _rest695) => {
V o_702 = default;
V on_703 = default;
V F0_704 = default;
V rs_705 = default;
o_702 = InvokeC(L_682, "build", ref _ic[79], P_700);
on_703 = Call(glue_33, V.Undef, o_702);
F0_704 = ((GetC(P_700, "c", ref _ic[80]) is var _t706 && !Truthy(_t706) ? _t706 : GetC(GetC(P_700, "c", ref _ic[81]), "a", ref _ic[82])) is var _t707 && Truthy(_t707) ? _t707 : GetC(P_700, "a", ref _ic[83]));
rs_705 = InvokeC(Call(roots_71, V.Undef, o_702), "map", ref _ic[84], Fn((V _arrowThis715, int _argc708, V S0_714, V _a711, V _a712, V _a713, V[] _rest709) => {
return NewObj(2).Put("S", S0_714).Put("L", Call(bbS_52, V.Undef, S0_714)).V;
}, 1, "", true));
if (SEqN(i_683, 0D)) {
V bk_716 = default;
bk_716 = InvokeC(rs_705, "find", ref _ic[89], Fn((V _arrowThis724, int _argc717, V b_723, V _a720, V _a721, V _a722, V[] _rest718) => {
return ((SEq(GetC(GetC(b_723, "S", ref _ic[85]), "col", ref _ic[86]), F0_704) && ((ToNum(GetIdx(GetC(b_723, "L", ref _ic[87]), 3D)) - ToNum(GetIdx(GetC(b_723, "L", ref _ic[88]), 2D))) > 20D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(bk_716)) {
Call(tuftGrid_73, V.Undef, on_703, GetC(bk_716, "S", ref _ic[90]), Call(plane_66, V.Undef, Arr(((V)(0D)), ((V)(0D)), Add(GetC(g_674, "BZ1", ref _ic[91]), ((V)(0.05)))), X3_58, Y3_59), Z3_60, Add(GetC(g_674, "xl", ref _ic[92]), ((V)(3.5))), ((V)((ToNum(GetC(g_674, "xr", ref _ic[93])) - 3.5))), Add(GetC(g_674, "ST", ref _ic[94]), ((V)(4D))), ((V)((ToNum(GetC(g_674, "TOP", ref _ic[95])) - 9.5))), F0_704, Add(GetC(g_674, "ST", ref _ic[96]), ((V)(1D))));
}
}
if ((SEqN(i_683, 1D) || SEqN(i_683, 3D))) {
double sg_725 = 0;
V ab_726 = default;
sg_725 = (SEqN(i_683, 1D) ? (-1D) : 1D);
ab_726 = InvokeC(rs_705, "find", ref _ic[102], Fn((V _arrowThis734, int _argc727, V b_733, V _a730, V _a731, V _a732, V[] _rest728) => {
return (((SEq(GetC(GetC(b_733, "S", ref _ic[97]), "col", ref _ic[98]), F0_704) && LtN(GetIdx(GetC(b_733, "L", ref _ic[99]), 2D), 30D)) && ((ToNum(GetIdx(GetC(b_733, "L", ref _ic[100]), 1D)) - ToNum(GetIdx(GetC(b_733, "L", ref _ic[101]), 0D))) < 30D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(ab_726)) {
V x_735 = default;
x_735 = ((sg_725 < 0D) ? Add(GetIdx(GetC(ab_726, "L", ref _ic[103]), 1D), ((V)(0.05))) : ((V)((ToNum(GetIdx(GetC(ab_726, "L", ref _ic[104]), 0D)) - 0.05))));
Call(tuftGrid_73, V.Undef, on_703, GetC(ab_726, "S", ref _ic[105]), Call(plane_66, V.Undef, Arr(x_735, ((V)(0D)), ((V)(0D))), Z3_60, Y3_59), Arr(((V)((-sg_725))), ((V)(0D)), ((V)(0D))), Add(GetC(g_674, "BZ1", ref _ic[106]), ((V)(3.5))), ((V)((ToNum(GetC(g_674, "ZF", ref _ic[107])) - 5D))), Add(GetC(g_674, "CT", ref _ic[108]), ((V)(2.5))), ((V)(((ToNum(GetC(g_674, "rollY", ref _ic[109])) - ToNum(GetC(g_674, "rB", ref _ic[110]))) - 1.2))), F0_704, V.Null);
}
}
return o_702;
return default;
}, 1, "build", true)).V);
}, 2, "", true)));
Set(D_675, "build", Fn((V _arrowThis743, int _argc736, V P_742, V _a739, V _a740, V _a741, V[] _rest737) => {
V o_744 = default;
o_744 = InvokeC(B_673, "build", ref _ic[113], P_742);
InvokeC(o_744, "forEach", ref _ic[115], Fn((V _arrowThis752, int _argc745, V S0_751, V _a748, V _a749, V _a750, V[] _rest746) => {
if (SEqS(GetC(S0_751, "col", ref _ic[114]), "#1d140c")) {
Set(S0_751, "col", ((V)("#c9a24a")));
Set(S0_751, "mat", ((V)("metal")));
Set(S0_751, "shine", ((V)(1D)));
}
return default;
}, 1, "", true));
return o_744;
return default;
}, 1, "", true));
return D_675;
return default;
}, 1, "", true));
Set(N_21, "papasan26", Fn((V _arrowThis760, int _argc753, V S_759, V _a756, V _a757, V _a758, V[] _rest754) => {
return NewObj(6).Put("w", ((V)(88D))).Put("d", ((V)(88D))).Put("round", ((V)(1D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(6D))).Put("h", ((V)(40D))).V)).Put("build", Fn((V _arrowThis768, int _argc761, V P_767, V _a764, V _a765, V _a766, V[] _rest762) => {
V V_769 = default;
V RT_770 = default;
V BK_771 = default;
V BRs_772 = default;
V o_773 = default;
V on_774 = default;
V R_775 = default;
double TL_776 = 0;
V PV_777 = default;
V T_778 = default;
V BW_779 = default;
V OUT_780 = default;
V W1_781 = default;
V W2_782 = default;
V BD_783 = default;
V BDh_784 = default;
V prof_785 = default;
V CU_786 = default;
Tup cc_787 = default;
V sp_788 = default;
V RIM_789 = default;
V RB1_790 = default;
V RB2_791 = default;
V PLW_792 = default;
V D1_793 = default;
V D2_794 = default;
V PLT_795 = default;
V PLL_796 = default;
V BTN_797 = default;
V BTH_798 = default;
V WL_799 = default;
V WH_800 = default;
V SH_801 = default;
V E1_802 = default;
V E2_803 = default;
V PG_804 = default;
V CH_805 = default;
V TS_806 = default;
double ta_807 = 0;
double tx_808 = 0;
double tz_809 = 0;
V TA_810 = default;
V_769 = GetC(P_767, "a", ref _ic[116]);
RT_770 = ((V)("#c99a5a"));
BK_771 = ((V)("#2c2d31"));
BRs_772 = ((V)("#d9a84a"));
o_773 = Arr();
on_774 = Call(glue_33, V.Undef, o_773);
R_775 = Call(R0_34, V.Undef, ((V)("pp26")));
TL_776 = (-0.38);
PV_777 = Arr(((V)(0D)), ((V)(24D)), ((V)(2D)));
T_778 = Fn((V _arrowThis818, int _argc811, V S0_817, V _a814, V _a815, V _a816, V[] _rest812) => {
return Call(tilt_38, V.Undef, S0_817, X3_58, ((V)(TL_776)), PV_777);
}, 1, "", true);
InvokeC(o_773, "push", ref _ic[117], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(3D)), BK_771, NewObj(3).Put("n", ((V)(22D))).Put("mat", ((V)("metal"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.88))))).V), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(8D)), ((V)(2.4)), BRs_772, NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(5.4)), ((V)(0D)), ((V)(3.4)), ((V)(9.6)), BK_771, NewObj(2).Put("n", ((V)(10D))).Put("mat", ((V)("metal"))).V), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(2D)), ((V)(13D)), ((V)(4D)), BRs_772, NewObj(4).Put("n", ((V)(18D))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.92))))).V));
{
V BB_819 = default;
V ST_820 = default;
V HL_821 = default;
BB_819 = GetIdx(o_773, 0D);
ST_820 = Call(dec_27, V.Undef, ((V)("#5a5c62")), NewObj(1).Put("op", ((V)(0.6))).V);
HL_821 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.35))).V);
InvokeC(Arr(((V)(8D)), ((V)(12D)), ((V)(16D)), ((V)(20D))), "forEach", ref _ic[118], Fn((V _arrowThis830, int _argc822, V r_828, V k_829, V _a826, V _a827, V[] _rest823) => {
return Call(ringY_32, V.Undef, (NumTruthy((ToNum(k_829) % 2D)) ? ST_820 : HL_821), ((V)(0D)), ((V)(0D)), r_828, ((V)(3.02)), ((V)(0.2)), ((V)(40D)));
}, 2, "", true));
Call(on_774, V.Undef, BB_819, Arr(ST_820, HL_821));
}
BW_779 = Call(cyl_14, V.Undef, ((V)(0D)), ((V)(23D)), ((V)(2D)), ((V)(38D)), ((V)(22D)), RT_770, NewObj(4).Put("n", ((V)(30D))).Put("rz", ((V)(34D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(22D)), ((V)(0D)), ((V)(1D))))).Put("mat", ((V)("wood"))).V);
InvokeC(o_773, "push", ref _ic[119], BW_779);
OUT_780 = NewObj(6).Put("faces", InvokeC(InvokeC(GetC(BW_779, "faces", ref _ic[126]), "filter", ref _ic[127], Fn((V _arrowThis854, int _argc847, V F_853, V _a850, V _a851, V _a852, V[] _rest848) => {
return (!(Truthy(GetC(F_853, "cap", ref _ic[125]))) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[128], Fn((V _arrowThis838, int _argc831, V F_837, V _a834, V _a835, V _a836, V[] _rest832) => {
return NewObj(2).Put("q", InvokeC(GetC(F_837, "q", ref _ic[121]), "map", ref _ic[122], Fn((V _arrowThis846, int _argc839, V p_845, V _a842, V _a843, V _a844, V[] _rest840) => {
return InvokeC(p_845, "slice", ref _ic[120]);
}, 1, "", true))).Put("n", InvokeC(GetC(F_837, "n", ref _ic[123]), "slice", ref _ic[124])).V;
}, 1, "", true))).Put("pts", Arr()).Put("col", RT_770).Put("cv", ((V)(0D))).Put("zb", ((V)(0D))).Put("mat", ((V)("wood"))).V;
InvokeC(GetC(OUT_780, "faces", ref _ic[133]), "forEach", ref _ic[134], Fn((V _arrowThis862, int _argc855, V F_861, V _a858, V _a859, V _a860, V[] _rest856) => {
return InvokeC(GetC(F_861, "q", ref _ic[131]), "forEach", ref _ic[132], Fn((V _arrowThis870, int _argc863, V p_869, V _a866, V _a867, V _a868, V[] _rest864) => {
return InvokeC(GetC(OUT_780, "pts", ref _ic[129]), "push", ref _ic[130], p_869);
}, 1, "", true));
}, 1, "", true));
W1_781 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, RT_770, ((V)(0.68))), NewObj(1).Put("op", ((V)(0.6))).V);
W2_782 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, RT_770, ((V)("#fff1d0")), ((V)(0.4))), NewObj(1).Put("op", ((V)(0.55))).V);
BD_783 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, RT_770, ((V)(0.6))), NewObj(1).Put("op", ((V)(0.8))).V);
BDh_784 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, RT_770, ((V)("#fff1d0")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(GetC(OUT_780, "faces", ref _ic[139]), "forEach", ref _ic[140], Fn((V _arrowThis878, int _argc871, V F_877, V _a874, V _a875, V _a876, V[] _rest872) => {
if (!((System.Math.Abs(ToNum(InvokeC(GetC(Call(fr2_45, V.Undef, F_877), "P", ref _ic[137]), "reduce", ref _ic[138], Fn((V _arrowThis889, int _argc879, V s_885, V p_886, V i_887, V A_888, V[] _rest880) => {
return ((V)((ToNum(Add(s_885, ((V)((ToNum(GetIdx(p_886, 0D)) * ToNum(GetIdx(GetIdx(A_888, (ToNum(Add(i_887, ((V)(1D)))) % ToNum(GetC(A_888, "length", ref _ic[135])))), 1D))))))) - (ToNum(GetIdx(GetIdx(A_888, (ToNum(Add(i_887, ((V)(1D)))) % ToNum(GetC(A_888, "length", ref _ic[136])))), 0D)) * ToNum(GetIdx(p_886, 1D))))));
}, 4, "", true), ((V)(0D))))) > 4D))) {
return default;
}
Call(hatch_46, V.Undef, W1_781, F_877, ((V)((PI_22 / 4D))), ((V)(1.7)), ((V)(0.55)), NewObj(1).Put("sh", ((V)(0.98))).V);
Call(hatch_46, V.Undef, W2_782, F_877, ((V)(((-PI_22) / 4D))), ((V)(1.7)), ((V)(0.5)), NewObj(2).Put("sh", ((V)(0.98))).Put("ph", ((V)(0.85))).V);
return default;
}, 1, "", true));
prof_785 = Fn((V _arrowThis897, int _argc890, V y_896, V _a893, V _a894, V _a895, V[] _rest891) => {
double t_898 = 0;
t_898 = ((ToNum(y_896) - 23D) / 22D);
return ((V)(((t_898 < 0.36) ? (0.32 + ((0.4 * t_898) / 0.36)) : ((t_898 < 0.73) ? (0.72 + ((0.22 * (t_898 - 0.36)) / 0.37)) : (0.94 + ((0.06 * (t_898 - 0.73)) / 0.27))))));
return default;
}, 1, "", true);
InvokeC(Arr(((V)(27.5)), ((V)(31.5)), ((V)(36D)), ((V)(40.5))), "forEach", ref _ic[144], Fn((V _arrowThis906, int _argc899, V y_905, V _a902, V _a903, V _a904, V[] _rest900) => {
double k_907 = 0;
V Q_908 = default;
V Nn_909 = default;
k_907 = (ToNum(Call(prof_785, V.Undef, y_905)) * 1.014);
Q_908 = Call(rep_35, V.Undef, ((V)(61D)), FnTup((V _arrowThis917, int _argc910, V i_916, V _a913, V _a914, V _a915, V[] _rest911) => {
double a_918 = 0;
a_918 = (((ToNum(i_916) / 60D) * 2D) * PI_22);
return new Tup(((V)(((FdLibm.Cos(a_918) * 38D) * k_907))), y_905, ((V)((2D + ((FdLibm.Sin(a_918) * 34D) * k_907)))));
return default;
}, 1, "", true));
Nn_909 = Call(rep_35, V.Undef, ((V)(61D)), FnTup((V _arrowThis926, int _argc919, V i_925, V _a922, V _a923, V _a924, V[] _rest920) => {
return CallT(nz_57, V.Undef, Arr(((V)(FdLibm.Cos((((ToNum(i_925) / 60D) * 2D) * PI_22)))), ((V)((-0.3))), ((V)(FdLibm.Sin((((ToNum(i_925) / 60D) * 2D) * PI_22))))));
}, 1, "", true));
InvokeC(BD_783, "line", ref _ic[141], Q_908, Nn_909, ((V)(1.1)));
InvokeC(BDh_784, "line", ref _ic[143], InvokeC(Q_908, "map", ref _ic[142], FnTup((V _arrowThis934, int _argc927, V q_933, V _a930, V _a931, V _a932, V[] _rest928) => {
return new Tup(GetIdx(q_933, 0D), Add(GetIdx(q_933, 1D), ((V)(0.45))), GetIdx(q_933, 2D));
}, 1, "", true)), Nn_909, ((V)(0.3)));
return default;
}, 1, "", true));
CU_786 = Call(ball_12, V.Undef, ((V)(0D)), ((V)(37.4)), ((V)(3D)), ((V)(38.6)), V_769, NewObj(7).Put("sy", ((V)(0.2))).Put("sz", ((V)(0.88))).Put("k", ((V)(6D))).Put("n", ((V)(28D))).Put("soft", ((V)(1D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).V);
cc_787 = new Tup(((V)(0D)), ((V)((37.4 + 7.72))), ((V)(3D)));
sp_788 = FnTup((V _arrowThis944, int _argc935, V x_941, V z_942, V k_943, V _a940, V[] _rest936) => {
double e_945 = 0;
V y_946 = default;
V n_947 = default;
e_945 = ((1D - Pow((ToNum(x_941) / 38.6), 2D)) - Pow(((ToNum(z_942) - 3D) / 33.97), 2D));
y_946 = Add(cc_787.Get(1), ((V)((7.72 * System.Math.Sqrt(Max(0D, e_945))))));
n_947 = Call(nz_57, V.Undef, Arr(((V)(((ToNum(x_941) / 38.6) / 38.6))), ((V)((((ToNum(y_946) - ToNum(cc_787.Get(1))) / 7.72) / 7.72))), ((V)((((ToNum(z_942) - 3D) / 33.97) / 33.97)))));
return new Tup(Call(add_53, V.Undef, Arr(x_941, y_946, z_942), Call(mul_55, V.Undef, n_947, (k_943 is var _t948 && Truthy(_t948) ? _t948 : ((V)(0.1))))), n_947);
return default;
}, 3, "", true);
RIM_789 = Call(arcW_15, V.Undef, ((V)(0D)), ((V)(43.4)), ((V)(2D)), ((V)(39.4)), ((V)(35.4)), ((V)(2.8)), ((V)(2.8)), ((V)(0D)), ((V)((2D * PI_22))), Call(shade_18, V.Undef, RT_770, ((V)(0.84))), NewObj(2).Put("n", ((V)(36D))).Put("mat", ((V)("wood"))).V);
RB1_790 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, RT_770, ((V)(0.55))), NewObj(1).Put("op", ((V)(0.75))).V);
RB2_791 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, RT_770, ((V)("#fff1d0")), ((V)(0.35))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(GetC(RIM_789, "faces", ref _ic[149]), "forEach", ref _ic[150], Fn((V _arrowThis956, int _argc949, V F_955, V _a952, V _a953, V _a954, V[] _rest950) => {
if ((System.Math.Abs(ToNum(InvokeC(GetC(Call(fr2_45, V.Undef, F_955), "P", ref _ic[147]), "reduce", ref _ic[148], Fn((V _arrowThis967, int _argc957, V s_963, V p_964, V i_965, V A_966, V[] _rest958) => {
return ((V)((ToNum(Add(s_963, ((V)((ToNum(GetIdx(p_964, 0D)) * ToNum(GetIdx(GetIdx(A_966, (ToNum(Add(i_965, ((V)(1D)))) % ToNum(GetC(A_966, "length", ref _ic[145])))), 1D))))))) - (ToNum(GetIdx(GetIdx(A_966, (ToNum(Add(i_965, ((V)(1D)))) % ToNum(GetC(A_966, "length", ref _ic[146])))), 0D)) * ToNum(GetIdx(p_964, 1D))))));
}, 4, "", true), ((V)(0D))))) > 0.6)) {
Call(hatch_46, V.Undef, RB1_790, F_955, ((V)((PI_22 / 2.5))), ((V)(0.9)), ((V)(0.24)), NewObj(1).Put("sh", ((V)(0.99))).V);
Call(hatch_46, V.Undef, RB2_791, F_955, ((V)((PI_22 / 2.5))), ((V)(0.9)), ((V)(0.12)), NewObj(2).Put("sh", ((V)(0.99))).Put("ph", ((V)(0.45))).V);
}
return default;
}, 1, "", true));
PLW_792 = Call(pillowZ_17, V.Undef, ((V)(0D)), ((V)(49D)), ((V)((-21D))), ((V)(36D)), ((V)(13D)), ((V)(9D)), Call(shade_18, V.Undef, V_769, ((V)(1.08))), NewObj(2).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V);
D1_793 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_769, ((V)("#ffffff")), ((V)(0.24))), NewObj(1).Put("op", ((V)(0.22))).V);
D2_794 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_769, ((V)(0.84))), NewObj(1).Put("op", ((V)(0.2))).V);
PLT_795 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_769, ((V)(0.62))), NewObj(1).Put("op", ((V)(0.6))).V);
PLL_796 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_769, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.38))).V);
BTN_797 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_769, ((V)(0.45))));
BTH_798 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_769, ((V)("#ffffff")), ((V)(0.45))), NewObj(1).Put("op", ((V)(0.7))).V);
WL_799 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_769, ((V)(0.62))), NewObj(1).Put("op", ((V)(0.85))).V);
WH_800 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_769, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.5))).V);
SH_801 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.16))).V);
InvokeC(GetC(CU_786, "faces", ref _ic[156]), "forEach", ref _ic[157], Fn((V _arrowThis975, int _argc968, V F_974, V _a971, V _a972, V _a973, V[] _rest969) => {
if ((GtN(GetIdx(GetC(F_974, "n", ref _ic[151]), 1D), 0.4) && (System.Math.Abs(ToNum(InvokeC(GetC(Call(fr2_45, V.Undef, F_974), "P", ref _ic[154]), "reduce", ref _ic[155], Fn((V _arrowThis986, int _argc976, V s_982, V p_983, V i_984, V A_985, V[] _rest977) => {
return ((V)((ToNum(Add(s_982, ((V)((ToNum(GetIdx(p_983, 0D)) * ToNum(GetIdx(GetIdx(A_985, (ToNum(Add(i_984, ((V)(1D)))) % ToNum(GetC(A_985, "length", ref _ic[152])))), 1D))))))) - (ToNum(GetIdx(GetIdx(A_985, (ToNum(Add(i_984, ((V)(1D)))) % ToNum(GetC(A_985, "length", ref _ic[153])))), 0D)) * ToNum(GetIdx(p_983, 1D))))));
}, 4, "", true), ((V)(0D))))) > 40D))) {
Call(nap_68, V.Undef, D1_793, D2_794, F_974, R_775, ((V)(1D)));
}
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(10D)), Fn((V _arrowThis994, int _argc987, V i_993, V _a990, V _a991, V _a992, V[] _rest988) => {
double a_995 = 0;
double ex_996 = 0;
double ez_997 = 0;
double bx_998 = 0;
double bz_999 = 0;
Tup q_1000 = default;
Tup q2_1001 = default;
a_995 = ((((ToNum(i_993) / 10D) * 2D) * PI_22) + 0.15);
ex_996 = (FdLibm.Cos(a_995) * 33D);
ez_997 = (3D + (FdLibm.Sin(a_995) * 29D));
Call(lineOn_65, V.Undef, PLT_795, FnTup((V _arrowThis1009, int _argc1002, V t_1008, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
return CallT(sp_788, V.Undef, ((V)((ex_996 * ToNum(t_1008)))), ((V)((3D + ((ez_997 - 3D) * ToNum(t_1008))))));
}, 1, "", true), ((V)(12D)), ((V)(0.55)), ((V)(1D)));
Call(lineOn_65, V.Undef, PLL_796, FnTup((V _arrowThis1017, int _argc1010, V t_1016, V _a1013, V _a1014, V _a1015, V[] _rest1011) => {
return CallT(sp_788, V.Undef, ((V)(((ex_996 * ToNum(t_1016)) + 0.9))), ((V)(((3D + ((ez_997 - 3D) * ToNum(t_1016))) + 0.6))));
}, 1, "", true), ((V)(12D)), ((V)(0.3)), ((V)(1D)));
bx_998 = (FdLibm.Cos((a_995 + (PI_22 / 10D))) * 18D);
bz_999 = (3D + (FdLibm.Sin((a_995 + (PI_22 / 10D))) * 15.8));
q_1000 = CallT(sp_788, V.Undef, ((V)(bx_998)), ((V)(bz_999)), ((V)(0.15)));
Call(spot_28, V.Undef, BTN_797, q_1000.Get(0), q_1000.Get(1), ((V)(1.2)), ((V)(1.2)), ((V)(0D)), ((V)(8D)));
Call(spot_28, V.Undef, BTH_798, Call(add_53, V.Undef, q_1000.Get(0), Arr(((V)((-0.3))), ((V)(0.06)), ((V)((-0.3))))), q_1000.Get(1), ((V)(0.45)), ((V)(0.38)), ((V)(0D)), ((V)(6D)));
q2_1001 = CallT(sp_788, V.Undef, ((V)((FdLibm.Cos((a_995 + (PI_22 / 10D))) * 9D))), ((V)((3D + (FdLibm.Sin((a_995 + (PI_22 / 10D))) * 7.9)))), ((V)(0.12)));
Call(spot_28, V.Undef, SH_801, q2_1001.Get(0), q2_1001.Get(1), ((V)(3.4)), ((V)(2.4)), ((V)(a_995)), ((V)(10D)));
return default;
}, 1, "", true));
{
Tup q_1018 = default;
q_1018 = CallT(sp_788, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0.15)));
Call(spot_28, V.Undef, BTN_797, q_1018.Get(0), q_1018.Get(1), ((V)(1.8)), ((V)(1.8)), ((V)(0D)), ((V)(10D)));
Call(spot_28, V.Undef, BTH_798, Call(add_53, V.Undef, q_1018.Get(0), Arr(((V)((-0.4))), ((V)(0.06)), ((V)((-0.4))))), q_1018.Get(1), ((V)(0.6)), ((V)(0.5)), ((V)(0D)), ((V)(6D)));
}
{
V Q_1019 = default;
Q_1019 = Call(rep_35, V.Undef, ((V)(73D)), FnTup((V _arrowThis1027, int _argc1020, V i_1026, V _a1023, V _a1024, V _a1025, V[] _rest1021) => {
double a_1028 = 0;
a_1028 = (((ToNum(i_1026) / 72D) * 2D) * PI_22);
return new Tup(Arr(((V)((FdLibm.Cos(a_1028) * 38.8))), Add(cc_787.Get(1), ((V)(0.3))), ((V)((3D + (FdLibm.Sin(a_1028) * 34.15))))), Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(a_1028))), ((V)(0.25)), ((V)(FdLibm.Sin(a_1028))))));
return default;
}, 1, "", true));
InvokeC(WL_799, "line", ref _ic[160], InvokeC(Q_1019, "map", ref _ic[158], Fn((V _arrowThis1036, int _argc1029, V q_1035, V _a1032, V _a1033, V _a1034, V[] _rest1030) => {
return GetIdx(q_1035, 0D);
}, 1, "", true)), InvokeC(Q_1019, "map", ref _ic[159], Fn((V _arrowThis1044, int _argc1037, V q_1043, V _a1040, V _a1041, V _a1042, V[] _rest1038) => {
return GetIdx(q_1043, 1D);
}, 1, "", true)), ((V)(1.1)));
InvokeC(WH_800, "line", ref _ic[163], InvokeC(Q_1019, "map", ref _ic[161], FnTup((V _arrowThis1052, int _argc1045, V q_1051, V _a1048, V _a1049, V _a1050, V[] _rest1046) => {
return CallT(add_53, V.Undef, GetIdx(q_1051, 0D), Arr(((V)(0D)), ((V)(0.5)), ((V)(0D))));
}, 1, "", true)), InvokeC(Q_1019, "map", ref _ic[162], Fn((V _arrowThis1060, int _argc1053, V q_1059, V _a1056, V _a1057, V _a1058, V[] _rest1054) => {
return GetIdx(q_1059, 1D);
}, 1, "", true)), ((V)(0.3)));
}
E1_802 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_769, ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("op", ((V)(0.22))).V);
E2_803 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_769, ((V)(0.84))), NewObj(1).Put("op", ((V)(0.18))).V);
PG_804 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_769, ((V)(0.6))), NewObj(1).Put("op", ((V)(0.85))).V);
CH_805 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_769, ((V)(0.78))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(GetC(PLW_792, "faces", ref _ic[170]), "forEach", ref _ic[171], Fn((V _arrowThis1068, int _argc1061, V F_1067, V _a1064, V _a1065, V _a1066, V[] _rest1062) => {
if (Truthy(GetC(F_1067, "cap", ref _ic[164]))) {
V G_1069 = default;
Call(nap_68, V.Undef, E1_802, E2_803, F_1067, R_775, ((V)(2D)));
Call(outline_48, V.Undef, PG_804, F_1067, ((V)(0.93)), ((V)(0.6)));
G_1069 = Call(fr2_45, V.Undef, F_1067);
InvokeC(Arr(((V)((-9D))), ((V)((-3D))), ((V)(3D)), ((V)(9D))), "forEach", ref _ic[169], Fn((V _arrowThis1077, int _argc1070, V a_1076, V _a1073, V _a1074, V _a1075, V[] _rest1071) => {
return InvokeC(CH_805, "line", ref _ic[168], Arr(InvokeC(G_1069, "at", ref _ic[165], a_1076, ((V)((-5.5)))), InvokeC(G_1069, "at", ref _ic[166], a_1076, ((V)(5.5)))), GetC(G_1069, "n", ref _ic[167]), ((V)(0.45)), ((V)(1D)));
}, 1, "", true));
}
return default;
}, 1, "", true));
TS_806 = ((V)("#e0b34a"));
ta_807 = (PI_22 * 0.74);
tx_808 = (FdLibm.Cos(ta_807) * 39.9);
tz_809 = (2D + (FdLibm.Sin(ta_807) * 35.9));
TA_810 = Arr(Call(ball_12, V.Undef, ((V)(tx_808)), ((V)(42.9)), ((V)(tz_809)), ((V)(1.3)), TS_806, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("mat", ((V)("fab"))).V), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(tx_808)), ((V)(tz_809)))).Put("a", ((V)(0.6))).Put("b", ((V)(0.6))).Put("n", ((V)(6D))).Put("rings", Arr(Arr(((V)(36.6)), ((V)(0D)), ((V)(1.8))), Arr(((V)(40.8)), ((V)(0D)), ((V)(0.9))), Arr(((V)(43D)), ((V)(0D)), ((V)(0.5))))).Put("col", Call(shade_18, V.Undef, TS_806, ((V)(0.9)))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V));
InvokeC(InvokeC(Arr(OUT_780, W1_781, W2_782, BD_783, BDh_784, CU_786, D1_793, D2_794, PLT_795, PLL_796, SH_801, BTN_797, BTH_798, WL_799, WH_800, RIM_789, RB1_790, RB2_791, PLW_792, E1_802, E2_803, PG_804, CH_805), "concat", ref _ic[172], TA_810), "forEach", ref _ic[173], T_778);
Call(T_778, V.Undef, BW_779);
Call(on_774, V.Undef, BW_779, Arr(CU_786));
Call(on_774, V.Undef, CU_786, Arr(D1_793, D2_794, SH_801, PLT_795, PLL_796, BTN_797, BTH_798, WL_799, WH_800));
Call(on_774, V.Undef, BW_779, Arr(OUT_780));
Call(on_774, V.Undef, OUT_780, Arr(W1_781, W2_782, BD_783, BDh_784));
Call(on_774, V.Undef, BW_779, Arr(RIM_789));
Call(on_774, V.Undef, RIM_789, InvokeC(Arr(RB1_790, RB2_791), "concat", ref _ic[174], TA_810));
Call(on_774, V.Undef, BW_779, Arr(PLW_792));
Call(on_774, V.Undef, PLW_792, Arr(E1_802, E2_803, PG_804, CH_805));
return o_773;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
Set(N_21, "alab26", Fn((V _arrowThis1085, int _argc1078, V S_1084, V _a1081, V _a1082, V _a1083, V[] _rest1079) => {
V BRZ_1086 = default;
V AL_1087 = default;
V lay_1088 = default;
BRZ_1086 = ((V)("#6e4a2c"));
AL_1087 = Arr(((V)("#f6dfba")), ((V)("#fbe9cc")), ((V)("#f3d4a6")), ((V)("#fcecd2")), ((V)("#f7e0bc")), ((V)("#fbe6c4")));
lay_1088 = Fn((V _arrowThis1095, int _argc1089, V _a1091, V _a1092, V _a1093, V _a1094, V[] _rest1090) => {
V y_1096 = default;
V Lr_1097 = default;
y_1096 = ((V)(5.6));
Lr_1097 = Arr();
InvokeC(Arr(Arr(((V)("blk")), ((V)(17D)), ((V)(0D))), Arr(((V)("disc")), ((V)(7D)), ((V)(1D))), Arr(((V)("ball")), ((V)(18D)), ((V)(2D))), Arr(((V)("drum")), ((V)(22D)), ((V)(3D))), Arr(((V)("peb")), ((V)(8.4)), ((V)(4D))), Arr(((V)("bowl")), ((V)(12D)), ((V)(5D)))), "forEach", ref _ic[176], Fn((V _arrowThis1111, int _argc1098, V _a1100, V _a1101, V _a1102, V _a1103, V[] _rest1099) => {
V k_1106 = default;
V h_1108 = default;
V i_1110 = default;
{ V _t1104 = ListOf(_a1100);
{ V _t1105 = GetIdx(_t1104, 0D);
k_1106 = _t1105; }
{ V _t1107 = GetIdx(_t1104, 1D);
h_1108 = _t1107; }
{ V _t1109 = GetIdx(_t1104, 2D);
i_1110 = _t1109; }
}
InvokeC(Lr_1097, "push", ref _ic[175], NewObj(4).Put("k", k_1106).Put("h", h_1108).Put("i", i_1110).Put("y", y_1096).V);
y_1096 = Add(y_1096, Add(h_1108, ((V)((LtN(i_1110, 5D) ? 2.4 : 0D)))));
return default;
}, 1, "", true));
return Lr_1097;
return default;
}, 0, "", true);
return NewObj(6).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis1118, int _argc1112, V _a1114, V _a1115, V _a1116, V _a1117, V[] _rest1113) => {
return NewObj(2).Put("y", ((V)(112D))).Put("r", ((V)(80D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1125, int _argc1119, V _a1121, V _a1122, V _a1123, V _a1124, V[] _rest1120) => {
V o_1126 = default;
V on_1127 = default;
V R_1128 = default;
V PB_1129 = default;
V PB2_1130 = default;
V Lr_1131 = default;
V parts_1132 = default;
o_1126 = Arr();
on_1127 = Call(glue_33, V.Undef, o_1126);
R_1128 = Call(R0_34, V.Undef, ((V)("alab26")));
PB_1129 = Call(box_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(3.2)), ((V)(26D)), BRZ_1086, Call(M__39, V.Undef, NewObj(2).Put("r", ((V)(2D))).Put("bev", ((V)(0.8))).V));
PB2_1130 = Call(box_13, V.Undef, ((V)(0D)), ((V)(3.2)), ((V)(0D)), ((V)(18D)), ((V)(2.4)), ((V)(18D)), Call(shade_18, V.Undef, BRZ_1086, ((V)(1.1))), Call(M__39, V.Undef, NewObj(1).Put("r", ((V)(2D))).V));
InvokeC(o_1126, "push", ref _ic[177], PB_1129, PB2_1130);
{
V PT_1133 = default;
V BRh_1134 = default;
V CD_1135 = default;
V DM_1136 = default;
V DK_1137 = default;
PT_1133 = Call(dec_27, V.Undef, ((V)("#5f8a72")), NewObj(1).Put("op", ((V)(0.3))).V);
BRh_1134 = Call(dec_27, V.Undef, ((V)("#c9925a")), NewObj(1).Put("op", ((V)(0.45))).V);
CD_1135 = Call(dec_27, V.Undef, ((V)("#2a2a2e")));
DM_1136 = Call(dec_27, V.Undef, ((V)("#f4f2ee")));
DK_1137 = Call(dec_27, V.Undef, ((V)("#9aa1a6")));
InvokeC(Call(caps_50, V.Undef, PB_1129, ((V)(2D))), "forEach", ref _ic[178], Fn((V _arrowThis1145, int _argc1138, V F_1144, V _a1141, V _a1142, V _a1143, V[] _rest1139) => {
Call(fleck_69, V.Undef, PT_1133, PT_1133, F_1144, R_1128, ((V)(30D)), ((V)(0.5)));
Call(outline_48, V.Undef, BRh_1134, F_1144, ((V)(0.94)), ((V)(0.3)));
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, PB_1129, ((V)(1D))), "forEach", ref _ic[180], Fn((V _arrowThis1153, int _argc1146, V F_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_1152, "n", ref _ic[179]), 1D))) < 0.3)) {
Call(hatch_46, V.Undef, BRh_1134, F_1152, ((V)(0D)), ((V)(0.8)), ((V)(0.1)), NewObj(1).Put("sh", ((V)(0.97))).V);
}
return default;
}, 1, "", true));
InvokeC(CD_1135, "line", ref _ic[181], Arr(Arr(((V)(13.1)), ((V)(0.6)), ((V)(6D))), Arr(((V)(18D)), ((V)(0.4)), ((V)(9D))), Arr(((V)(24D)), ((V)(0.4)), ((V)(16D)))), Y3_59, ((V)(0.6)));
InvokeC(DM_1136, "poly", ref _ic[182], Arr(Arr(((V)(17.6)), ((V)(0.5)), ((V)(8D))), Arr(((V)(20.4)), ((V)(0.5)), ((V)(8D))), Arr(((V)(20.4)), ((V)(0.5)), ((V)(10.6))), Arr(((V)(17.6)), ((V)(0.5)), ((V)(10.6)))), Y3_59);
Call(spot_28, V.Undef, DK_1137, Arr(((V)(19D)), ((V)(0.56)), ((V)(9.3))), Y3_59, ((V)(0.7)), ((V)(0.7)), ((V)(0D)), ((V)(8D)));
Call(on_1127, V.Undef, PB_1129, Arr(PT_1133, BRh_1134, CD_1135, DM_1136, DK_1137));
}
Lr_1131 = Call(lay_1088, V.Undef);
parts_1132 = Arr();
InvokeC(Lr_1131, "forEach", ref _ic[204], Fn((V _arrowThis1161, int _argc1154, V s_1160, V _a1157, V _a1158, V _a1159, V[] _rest1155) => {
V c_1162 = default;
V y_1163 = default;
V P0_1164 = default;
c_1162 = GetK(AL_1087, GetC(s_1160, "i", ref _ic[183]));
y_1163 = GetC(s_1160, "y", ref _ic[184]);
P0_1164 = V.Undef;
if (SEqS(GetC(s_1160, "k", ref _ic[185]), "blk")) {
P0_1164 = Call(box_13, V.Undef, ((V)(0.6)), y_1163, ((V)(0D)), ((V)(19D)), GetC(s_1160, "h", ref _ic[186]), ((V)(15D)), c_1162, NewObj(4).Put("r", ((V)(3.2))).Put("bev", ((V)(1.6))).Put("yaw", ((V)(0.22))).Put("mat", ((V)("cer"))).V);
} else {
if (SEqS(GetC(s_1160, "k", ref _ic[187]), "disc")) {
P0_1164 = Call(cyl_14, V.Undef, ((V)((-0.4))), y_1163, ((V)(0D)), ((V)(11.6)), GetC(s_1160, "h", ref _ic[188]), c_1162, NewObj(3).Put("n", ((V)(26D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(1.4)), ((V)(0D)), ((V)(0.98))), Arr(((V)((ToNum(GetC(s_1160, "h", ref _ic[189])) - 1.4))), ((V)(0D)), ((V)(1D))), Arr(GetC(s_1160, "h", ref _ic[190]), ((V)(0D)), ((V)(0.88))))).V);
} else {
if (SEqS(GetC(s_1160, "k", ref _ic[191]), "ball")) {
P0_1164 = Call(ball_12, V.Undef, ((V)(0.8)), y_1163, ((V)(0D)), ((V)(9D)), c_1162, NewObj(4).Put("k", ((V)(8D))).Put("n", ((V)(22D))).Put("mat", ((V)("cer"))).Put("shine", ((V)(0D))).V);
} else {
if (SEqS(GetC(s_1160, "k", ref _ic[192]), "drum")) {
P0_1164 = Call(cyl_14, V.Undef, ((V)(0D)), y_1163, ((V)(0D)), ((V)(6.8)), GetC(s_1160, "h", ref _ic[193]), c_1162, NewObj(4).Put("n", ((V)(8D))).Put("mat", ((V)("cer"))).Put("yaw", ((V)(0.2))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1.2)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(GetC(s_1160, "h", ref _ic[194])) - 1.2))), ((V)(0D)), ((V)(1D))), Arr(GetC(s_1160, "h", ref _ic[195]), ((V)(0D)), ((V)(0.9))))).V);
} else {
if (SEqS(GetC(s_1160, "k", ref _ic[196]), "peb")) {
P0_1164 = Call(ball_12, V.Undef, ((V)((-0.6))), y_1163, ((V)(0.4)), ((V)(10.6)), c_1162, NewObj(6).Put("sy", ((V)(0.4))).Put("sz", ((V)(0.86))).Put("k", ((V)(6D))).Put("n", ((V)(22D))).Put("mat", ((V)("cer"))).Put("shine", ((V)(0D))).V);
} else {
P0_1164 = Call(cyl_14, V.Undef, ((V)(0D)), y_1163, ((V)(0D)), ((V)(13D)), GetC(s_1160, "h", ref _ic[197]), c_1162, NewObj(3).Put("n", ((V)(28D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.36))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.88))), Arr(GetC(s_1160, "h", ref _ic[198]), ((V)(0D)), ((V)(1D))))).V);
}
}
}
}
}
InvokeC(o_1126, "push", ref _ic[199], P0_1164);
InvokeC(parts_1132, "push", ref _ic[200], P0_1164);
if (LtN(GetC(s_1160, "i", ref _ic[201]), 5D)) {
InvokeC(o_1126, "push", ref _ic[203], Call(cyl_14, V.Undef, ((V)(0D)), Add(y_1163, GetC(s_1160, "h", ref _ic[202])), ((V)(0D)), ((V)(3.2)), ((V)(2.4)), BRZ_1086, Call(M__39, V.Undef, NewObj(3).Put("n", ((V)(12D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.6)), ((V)(0D)), ((V)(0.8))), Arr(((V)(1.8)), ((V)(0D)), ((V)(0.8))), Arr(((V)(2.4)), ((V)(0D)), ((V)(1D))))).V)));
}
return default;
}, 1, "", true));
InvokeC(parts_1132, "forEach", ref _ic[232], Fn((V _arrowThis1173, int _argc1165, V P0_1171, V i_1172, V _a1169, V _a1170, V[] _rest1166) => {
V s_1174 = default;
V VA_1175 = default;
V VW_1176 = default;
V CL_1177 = default;
V CK_1178 = default;
V GC_1179 = default;
s_1174 = GetK(Lr_1131, i_1172);
VA_1175 = Call(dec_27, V.Undef, ((V)("#c98a4e")), NewObj(1).Put("op", ((V)(0.38))).V);
VW_1176 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.55))).V);
CL_1177 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.42))).V);
CK_1178 = Call(dec_27, V.Undef, ((V)("#b0906a")), NewObj(1).Put("op", ((V)(0.5))).V);
GC_1179 = Call(dec_27, V.Undef, ((V)("#ffd9a0")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.3))).V);
InvokeC(GetC(P0_1171, "faces", ref _ic[219]), "forEach", ref _ic[220], Fn((V _arrowThis1187, int _argc1180, V F_1186, V _a1183, V _a1184, V _a1185, V[] _rest1181) => {
V G_1188 = default;
double A_1189 = 0;
G_1188 = Call(fr2_45, V.Undef, F_1186);
A_1189 = (System.Math.Abs(ToNum(InvokeC(GetC(G_1188, "P", ref _ic[207]), "reduce", ref _ic[208], Fn((V _arrowThis1200, int _argc1190, V a_1196, V p_1197, V j_1198, V Q_1199, V[] _rest1191) => {
return ((V)((ToNum(Add(a_1196, ((V)((ToNum(GetIdx(p_1197, 0D)) * ToNum(GetIdx(GetIdx(Q_1199, (ToNum(Add(j_1198, ((V)(1D)))) % ToNum(GetC(Q_1199, "length", ref _ic[205])))), 1D))))))) - (ToNum(GetIdx(GetIdx(Q_1199, (ToNum(Add(j_1198, ((V)(1D)))) % ToNum(GetC(Q_1199, "length", ref _ic[206])))), 0D)) * ToNum(GetIdx(p_1197, 1D))))));
}, 4, "", true), ((V)(0D))))) / 2D);
if ((A_1189 < 3D)) {
return default;
}
if (SEqS(GetC(s_1174, "k", ref _ic[209]), "blk")) {
V W_1201 = default;
V H_1202 = default;
double E_1203 = 0;
{ Tup _t1204 = CallT(WH2_67, V.Undef, G_1188).Listed();
W_1201 = _t1204.Get(0);
H_1202 = _t1204.Get(1);
}
E_1203 = Max(ToNum(W_1201), ToNum(H_1202));
Call(rep_35, V.Undef, ((V)(Min(3D, (1D + Round((A_1189 / 60D)))))), Fn((V _arrowThis1212, int _argc1205, V v_1211, V _a1208, V _a1209, V _a1210, V[] _rest1206) => {
double ph_1213 = 0;
double s_1214 = 0;
double th_1215 = 0;
V D0_1216 = default;
ph_1213 = (ToNum(Call(R_1128, V.Undef)) * 6D);
s_1214 = (((ToNum(Call(R_1128, V.Undef)) - 0.5) * E_1203) * 0.7);
th_1215 = ((0.5 + (ToNum(i_1172) * 0.6)) + (ToNum(v_1211) * 1.1));
D0_1216 = (NumTruthy((ToNum(v_1211) % 2D)) ? VW_1176 : VA_1175);
Call(wavy_47, V.Undef, D0_1216, F_1186, FnTup((V _arrowThis1224, int _argc1217, V t_1223, V _a1220, V _a1221, V _a1222, V[] _rest1218) => {
double u_1225 = 0;
double w_1226 = 0;
u_1225 = ((-E_1203) + ((2D * E_1203) * ToNum(t_1223)));
w_1226 = ((s_1214 + ((FdLibm.Sin(((u_1225 * 0.35) + ph_1213)) * E_1203) * 0.1)) + (FdLibm.Sin(((u_1225 * 0.9) + ph_1213)) * 0.3));
return new Tup(((V)(((u_1225 * FdLibm.Cos(th_1215)) - (w_1226 * FdLibm.Sin(th_1215))))), ((V)(((u_1225 * FdLibm.Sin(th_1215)) + (w_1226 * FdLibm.Cos(th_1215))))));
return default;
}, 1, "", true), ((V)(26D)), ((V)((NumTruthy((ToNum(v_1211) % 2D)) ? 0.4 : 0.26))), ((V)(1D)));
return default;
}, 1, "", true));
}
if ((A_1189 > 12D)) {
Call(fleck_69, V.Undef, CL_1177, CL_1177, F_1186, R_1128, ((V)(Min(6D, Round((A_1189 / 12D))))), ((V)(0.8)));
}
if ((SEqS(GetC(s_1174, "k", ref _ic[210]), "blk") || SEqS(GetC(s_1174, "k", ref _ic[211]), "drum"))) {
Call(rep_35, V.Undef, ((V)(Min(5D, Round((A_1189 / 20D))))), Fn((V _arrowThis1233, int _argc1227, V _a1229, V _a1230, V _a1231, V _a1232, V[] _rest1228) => {
V W_1234 = default;
V H_1235 = default;
double a_1236 = 0;
double b_1237 = 0;
{ Tup _t1238 = CallT(WH2_67, V.Undef, G_1188).Listed();
W_1234 = _t1238.Get(0);
H_1235 = _t1238.Get(1);
}
a_1236 = (((ToNum(Call(R_1128, V.Undef)) - 0.5) * ToNum(W_1234)) * 0.8);
b_1237 = (((ToNum(Call(R_1128, V.Undef)) - 0.5) * ToNum(H_1235)) * 0.8);
InvokeC(CK_1178, "line", ref _ic[215], Arr(InvokeC(G_1188, "at", ref _ic[212], ((V)(a_1236)), ((V)(b_1237))), InvokeC(G_1188, "at", ref _ic[213], ((V)((a_1236 + 1.4))), ((V)((b_1237 + 0.5))))), GetC(G_1188, "n", ref _ic[214]), ((V)(0.22)));
return default;
}, 0, "", true));
}
if ((GtN(GetIdx(GetC(F_1186, "n", ref _ic[216]), 2D), 0.6) && (A_1189 > 20D))) {
Call(spot_28, V.Undef, GC_1179, InvokeC(G_1188, "at", ref _ic[217], ((V)(0D)), ((V)(0D))), GetC(G_1188, "n", ref _ic[218]), ((V)(2.6)), ((V)(3.2)), ((V)(0D)), ((V)(10D)));
}
return default;
}, 1, "", true));
if (!SEqS(GetC(s_1174, "k", ref _ic[221]), "blk")) {
V ip_1239 = default;
V h_1240 = default;
V y0_1241 = default;
V RF_1242 = default;
V sp_1243 = default;
ip_1239 = Fn((V _arrowThis1252, int _argc1244, V Q_1250, V y_1251, V _a1248, V _a1249, V[] _rest1245) => {
{
double j_1253 = 0;
j_1253 = 0D;
while (true) {
if (!((j_1253 < (ToNum(GetC(Q_1250, "length", ref _ic[222])) - 1D)))) break;
if (Le(y_1251, GetIdx(GetIdx(Q_1250, (j_1253 + 1D)), 0D))) {
return Add(GetIdx(GetIdx(Q_1250, j_1253), 1D), ((V)((((ToNum(GetIdx(GetIdx(Q_1250, (j_1253 + 1D)), 1D)) - ToNum(GetIdx(GetIdx(Q_1250, j_1253), 1D))) * (ToNum(y_1251) - ToNum(GetIdx(GetIdx(Q_1250, j_1253), 0D)))) / (ToNum(GetIdx(GetIdx(Q_1250, (j_1253 + 1D)), 0D)) - ToNum(GetIdx(GetIdx(Q_1250, j_1253), 0D)))))));
}
j_1253++;
}
}
return GetIdx(GetIdx(Q_1250, (ToNum(GetC(Q_1250, "length", ref _ic[223])) - 1D)), 1D);
return default;
}, 2, "", true);
h_1240 = GetC(s_1174, "h", ref _ic[224]);
y0_1241 = GetC(s_1174, "y", ref _ic[225]);
RF_1242 = (SEqS(GetC(s_1174, "k", ref _ic[229]), "disc") ? Arr(((V)((-0.4))), ((V)(0D)), Fn((V _arrowThis1262, int _argc1255, V y_1261, V _a1258, V _a1259, V _a1260, V[] _rest1256) => {
return ((V)((11.6 * ToNum(Call(ip_1239, V.Undef, Arr(Arr(((V)(0D)), ((V)(0.86))), Arr(((V)(1.4)), ((V)(0.98))), Arr(((V)((ToNum(h_1240) - 1.4))), ((V)(1D))), Arr(h_1240, ((V)(0.88)))), ((V)((ToNum(y_1261) - ToNum(y0_1241)))))))));
}, 1, "", true), ((V)(1D))) : (SEqS(GetC(s_1174, "k", ref _ic[228]), "ball") ? Arr(((V)(0.8)), ((V)(0D)), Fn((V _arrowThis1270, int _argc1263, V y_1269, V _a1266, V _a1267, V _a1268, V[] _rest1264) => {
return ((V)(System.Math.Sqrt(Max(0.01, (81D - Pow(((ToNum(y_1269) - ToNum(y0_1241)) - 9D), 2D))))));
}, 1, "", true), ((V)(1D))) : (SEqS(GetC(s_1174, "k", ref _ic[227]), "drum") ? Arr(((V)(0D)), ((V)(0D)), Fn((V _arrowThis1277, int _argc1271, V _a1273, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
return ((V)(6.45));
}, 0, "", true), ((V)(1D))) : (SEqS(GetC(s_1174, "k", ref _ic[226]), "peb") ? Arr(((V)((-0.6))), ((V)(0.4)), Fn((V _arrowThis1285, int _argc1278, V y_1284, V _a1281, V _a1282, V _a1283, V[] _rest1279) => {
return ((V)((10.6 * System.Math.Sqrt(Max(0.01, (1D - Pow((((ToNum(y_1284) - ToNum(y0_1241)) - 4.24) / 4.24), 2D)))))));
}, 1, "", true), ((V)(0.86))) : Arr(((V)(0D)), ((V)(0D)), Fn((V _arrowThis1293, int _argc1286, V y_1292, V _a1289, V _a1290, V _a1291, V[] _rest1287) => {
return ((V)((13D * ToNum(Call(ip_1239, V.Undef, Arr(Arr(((V)(0D)), ((V)(0.36))), Arr(((V)(3D)), ((V)(0.62))), Arr(((V)(7D)), ((V)(0.88))), Arr(h_1240, ((V)(1D)))), ((V)((ToNum(y_1292) - ToNum(y0_1241)))))))));
}, 1, "", true), ((V)(1D)))))));
sp_1243 = FnTup((V _arrowThis1302, int _argc1294, V a_1300, V y_1301, V _a1298, V _a1299, V[] _rest1295) => {
V r_1303 = default;
r_1303 = Add(InvokeK(RF_1242, ((V)(2D)), y_1301), ((V)(0.06)));
return new Tup(Arr(Add(GetIdx(RF_1242, 0D), ((V)((FdLibm.Cos(ToNum(a_1300)) * ToNum(r_1303))))), y_1301, Add(GetIdx(RF_1242, 1D), ((V)(((FdLibm.Sin(ToNum(a_1300)) * ToNum(r_1303)) * ToNum(GetIdx(RF_1242, 3D))))))), Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(ToNum(a_1300)))), ((V)(0.15)), ((V)((FdLibm.Sin(ToNum(a_1300)) / ToNum(GetIdx(RF_1242, 3D))))))));
return default;
}, 2, "", true);
Call(rep_35, V.Undef, ((V)(((SEqS(GetC(s_1174, "k", ref _ic[230]), "disc") || SEqS(GetC(s_1174, "k", ref _ic[231]), "peb")) ? 2D : 3D))), Fn((V _arrowThis1311, int _argc1304, V v_1310, V _a1307, V _a1308, V _a1309, V[] _rest1305) => {
double ph_1312 = 0;
double f2_1313 = 0;
V D0_1314 = default;
ph_1312 = (ToNum(Call(R_1128, V.Undef)) * 6D);
f2_1313 = (1D + System.Math.Floor((ToNum(Call(R_1128, V.Undef)) * 2D)));
D0_1314 = (NumTruthy((ToNum(v_1310) % 2D)) ? VW_1176 : VA_1175);
Call(lineOn_65, V.Undef, D0_1314, FnTup((V _arrowThis1322, int _argc1315, V u_1321, V _a1318, V _a1319, V _a1320, V[] _rest1316) => {
double a_1323 = 0;
V yy_1324 = default;
a_1323 = ((ToNum(u_1321) * 2D) * PI_22);
yy_1324 = Add(y0_1241, ((V)((ToNum(h_1240) * ((0.5 + (0.32 * FdLibm.Sin(((a_1323 * f2_1313) + ph_1312)))) + (0.08 * FdLibm.Sin(((a_1323 * 5D) + (ph_1312 * 2D)))))))));
return CallT(sp_1243, V.Undef, ((V)(a_1323)), ((V)(Max(ToNum(Add(y0_1241, ((V)(0.4)))), Min((ToNum(Add(y0_1241, h_1240)) - 0.4), ToNum(yy_1324))))));
return default;
}, 1, "", true), ((V)(64D)), ((V)((NumTruthy((ToNum(v_1310) % 2D)) ? 0.45 : 0.3))), ((V)(0D)));
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis1331, int _argc1325, V _a1327, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
double a0_1332 = 0;
V yy_1333 = default;
a0_1332 = ((ToNum(Call(R_1128, V.Undef)) * 2D) * PI_22);
yy_1333 = Add(y0_1241, ((V)((ToNum(h_1240) * (0.25 + (ToNum(Call(R_1128, V.Undef)) * 0.5))))));
Call(lineOn_65, V.Undef, CK_1178, FnTup((V _arrowThis1341, int _argc1334, V u_1340, V _a1337, V _a1338, V _a1339, V[] _rest1335) => {
return CallT(sp_1243, V.Undef, ((V)((a0_1332 + (ToNum(u_1340) * 0.5)))), Add(yy_1333, ((V)((FdLibm.Sin((ToNum(u_1340) * 9D)) * 0.25)))));
}, 1, "", true), ((V)(8D)), ((V)(0.14)), ((V)(1D)));
return default;
}, 0, "", true));
}
Call(on_1127, V.Undef, P0_1171, Arr(GC_1179, VA_1175, VW_1176, CL_1177, CK_1178));
return default;
}, 2, "", true));
{
V s_1342 = default;
V BW_1343 = default;
s_1342 = GetIdx(Lr_1131, 5D);
BW_1343 = GetIdx(parts_1132, 5D);
Call(on_1127, V.Undef, BW_1343, Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)((ToNum(Add(GetC(s_1342, "y", ref _ic[233]), GetC(s_1342, "h", ref _ic[234]))) - 0.6))), ((V)(0D)), ((V)(12.2)), ((V)(0.3)), ((V)("#fff1d0")), Call(em_43, V.Undef, NewObj(1).Put("n", ((V)(28D))).V))), Y3_59);
}
return o_1126;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1351, int _argc1344, V c_1350, V _a1347, V _a1348, V _a1349, V[] _rest1345) => {
V k_1352 = default;
JsStrBuf f_1353 = null;
V t_1354 = default;
k_1352 = GetC(c_1350, "k", ref _ic[235]);
f_1353 = new JsStrBuf("");
InvokeC(Call(lay_1088, V.Undef), "forEach", ref _ic[242], Fn((V _arrowThis1363, int _argc1355, V s_1361, V i_1362, V _a1359, V _a1360, V[] _rest1356) => {
V q_1364 = default;
double rx_1365 = 0;
double ry_1366 = 0;
q_1364 = InvokeC(c_1350, "p", ref _ic[238], ((V)(0D)), Add(GetC(s_1361, "y", ref _ic[236]), ((V)((ToNum(GetC(s_1361, "h", ref _ic[237])) / 2D)))), ((V)(0D)));
rx_1365 = ((SEqS(GetC(s_1361, "k", ref _ic[240]), "drum") ? 6D : (SEqS(GetC(s_1361, "k", ref _ic[239]), "ball") ? 8D : 10D)) * ToNum(k_1352));
ry_1366 = ((ToNum(GetC(s_1361, "h", ref _ic[241])) * 0.4) * ToNum(k_1352));
f_1353.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetIdx(q_1364, 0D))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetIdx(q_1364, 1D))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)(rx_1365)))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)(ry_1366)))).S("\" fill=\"url(#q26al)\" opacity=\"0.3\"><animate attributeName=\"opacity\" values=\"0.15;0.6;0.15\" dur=\"4.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)(((-ToNum(i_1362)) * 0.75))))).S("s\" repeatCount=\"indefinite\"/></ellipse>");
return default;
}, 2, "", true));
t_1354 = InvokeC(c_1350, "p", ref _ic[243], ((V)(0D)), ((V)(112D)), ((V)(0D)));
f_1353.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetIdx(t_1354, 0D))).S("\" cy=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetIdx(t_1354, 1D)) - (6D * ToNum(k_1352))))))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((16D * ToNum(k_1352)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((14D * ToNum(k_1352)))))).S("\" fill=\"url(#q26al)\" opacity=\"0.45\"/>");
return NewObj(2).Put("defs", ((V)("<radialGradient id=\"q26al\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.9\"/><stop offset=\"0.45\" stop-color=\"#ffe2b0\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffd08a\" stop-opacity=\"0\"/></radialGradient>"))).Put("front", ((V)(f_1353.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
GLY_74 = NewObj(9).Put("A", Arr(Arr(Arr(((V)((-0.7))), ((V)((-1D)))), Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0.7)), ((V)((-1D))))), Arr(Arr(((V)((-0.38))), ((V)((-0.18)))), Arr(((V)(0.38)), ((V)((-0.18))))))).Put("B", Arr(Arr(Arr(((V)((-0.6))), ((V)((-1D)))), Arr(((V)((-0.6))), ((V)(1D))), Arr(((V)(0.25)), ((V)(1D))), Arr(((V)(0.56)), ((V)(0.76))), Arr(((V)(0.56)), ((V)(0.3))), Arr(((V)(0.25)), ((V)(0.04))), Arr(((V)((-0.6))), ((V)(0.04)))), Arr(Arr(((V)(0.25)), ((V)(0.04))), Arr(((V)(0.66)), ((V)((-0.22)))), Arr(((V)(0.66)), ((V)((-0.74)))), Arr(((V)(0.3)), ((V)((-1D)))), Arr(((V)((-0.6))), ((V)((-1D))))))).Put("C", Arr(Call(rep_35, V.Undef, ((V)(15D)), FnTup((V _arrowThis1374, int _argc1367, V i_1373, V _a1370, V _a1371, V _a1372, V[] _rest1368) => {
double a_1375 = 0;
a_1375 = (PI_22 * (0.27 + ((1.46 * ToNum(i_1373)) / 14D)));
return new Tup(((V)((0.72 * FdLibm.Cos(a_1375)))), ((V)(FdLibm.Sin(a_1375))));
return default;
}, 1, "", true)))).Put("D", Arr(Arr(Arr(((V)((-0.6))), ((V)((-1D)))), Arr(((V)((-0.6))), ((V)(1D))), Arr(((V)(0.05)), ((V)(1D))), Arr(((V)(0.5)), ((V)(0.72))), Arr(((V)(0.68)), ((V)(0D))), Arr(((V)(0.5)), ((V)((-0.72)))), Arr(((V)(0.05)), ((V)((-1D)))), Arr(((V)((-0.6))), ((V)((-1D))))))).Put("E", Arr(Arr(Arr(((V)(0.6)), ((V)(1D))), Arr(((V)((-0.6))), ((V)(1D))), Arr(((V)((-0.6))), ((V)((-1D)))), Arr(((V)(0.6)), ((V)((-1D))))), Arr(Arr(((V)((-0.6))), ((V)(0D))), Arr(((V)(0.35)), ((V)(0D)))))).Put("F", Arr(Arr(Arr(((V)(0.6)), ((V)(1D))), Arr(((V)((-0.6))), ((V)(1D))), Arr(((V)((-0.6))), ((V)((-1D))))), Arr(Arr(((V)((-0.6))), ((V)(0.05))), Arr(((V)(0.35)), ((V)(0.05)))))).Put("1", Arr(Arr(Arr(((V)((-0.35))), ((V)(0.62))), Arr(((V)(0.08)), ((V)(1D))), Arr(((V)(0.08)), ((V)((-1D))))), Arr(Arr(((V)((-0.45))), ((V)((-1D)))), Arr(((V)(0.55)), ((V)((-1D))))))).Put("2", Arr(Arr(Arr(((V)((-0.6))), ((V)(0.55))), Arr(((V)((-0.35))), ((V)(0.92))), Arr(((V)(0.05)), ((V)(1D))), Arr(((V)(0.45)), ((V)(0.88))), Arr(((V)(0.62)), ((V)(0.5))), Arr(((V)(0.45)), ((V)(0.08))), Arr(((V)((-0.62))), ((V)((-1D)))), Arr(((V)(0.66)), ((V)((-1D))))))).Put("3", Arr(Arr(Arr(((V)((-0.6))), ((V)(0.78))), Arr(((V)((-0.2))), ((V)(1D))), Arr(((V)(0.3)), ((V)(1D))), Arr(((V)(0.6)), ((V)(0.72))), Arr(((V)(0.5)), ((V)(0.25))), Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(0.52)), ((V)((-0.2)))), Arr(((V)(0.65)), ((V)((-0.62)))), Arr(((V)(0.35)), ((V)((-1D)))), Arr(((V)((-0.2))), ((V)((-1D)))), Arr(((V)((-0.62))), ((V)((-0.78))))))).V;
SHP_75 = NewObj(2).Put("star", Call(rep_35, V.Undef, ((V)(10D)), FnTup((V _arrowThis1383, int _argc1376, V i_1382, V _a1379, V _a1380, V _a1381, V[] _rest1377) => {
double a_1384 = 0;
double r_1385 = 0;
a_1384 = ((PI_22 / 2D) + (((ToNum(i_1382) / 10D) * 2D) * PI_22));
r_1385 = (NumTruthy((ToNum(i_1382) % 2D)) ? 0.42 : 1D);
return new Tup(((V)((FdLibm.Cos(a_1384) * r_1385))), ((V)((FdLibm.Sin(a_1384) * r_1385))));
return default;
}, 1, "", true))).Put("heart", Call(rep_35, V.Undef, ((V)(28D)), FnTup((V _arrowThis1393, int _argc1386, V i_1392, V _a1389, V _a1390, V _a1391, V[] _rest1387) => {
double t_1394 = 0;
t_1394 = (((ToNum(i_1392) / 28D) * 2D) * PI_22);
return new Tup(((V)((Pow(FdLibm.Sin(t_1394), 3D) * 0.95))), ((V)((((((((13D * FdLibm.Cos(t_1394)) - (5D * FdLibm.Cos((2D * t_1394)))) - (2D * FdLibm.Cos((3D * t_1394)))) - FdLibm.Cos((4D * t_1394))) / 16D) * 0.95) + 0.12))));
return default;
}, 1, "", true))).V;
ABC_ORDER_76 = Arr(((V)("A")), ((V)("B")), ((V)("C")), ((V)("star")), ((V)("D")), ((V)("E")), ((V)("F")), ((V)("heart")), ((V)("1")), ((V)("2")), ((V)("3")), ((V)("star")), ((V)("A")), ((V)("B")), ((V)("heart")), ((V)("C")), ((V)("D")), ((V)("1")), ((V)("E")), ((V)("star")), ((V)("2")), ((V)("F")), ((V)("3")), ((V)("heart")), ((V)("A")), ((V)("C")), ((V)("B")), ((V)("star")), ((V)("E")), ((V)("D")));
Set(N_21, "abc26", Fn((V _arrowThis1402, int _argc1395, V S_1401, V _a1398, V _a1399, V _a1400, V[] _rest1396) => {
return NewObj(5).Put("w", ((V)(90D))).Put("d", ((V)(66D))).Put("act", ((V)("play"))).Put("use", NewObj(2).Put("x", ((V)(56D))).Put("z", ((V)(14D))).V).Put("build", Fn((V _arrowThis1409, int _argc1403, V _a1405, V _a1406, V _a1407, V _a1408, V[] _rest1404) => {
V o_1410 = default;
V on_1411 = default;
V R_1412 = default;
V WD_1413 = default;
V PC_1414 = default;
V BL_1415 = default;
double gi_1416 = 0;
o_1410 = Arr();
on_1411 = Call(glue_33, V.Undef, o_1410);
R_1412 = Call(R0_34, V.Undef, ((V)("abc26")));
WD_1413 = ((V)("#edcb92"));
PC_1414 = Arr(((V)("#e8504a")), ((V)("#3f86d6")), ((V)("#f2b92a")), ((V)("#4caf62")), ((V)("#f08a2e")), ((V)("#8f62cc")));
BL_1415 = Arr(Arr(((V)((-26D))), ((V)(0D)), ((V)((-4D))), ((V)(26D)), ((V)(0.1))), Arr(((V)(5D)), ((V)(0D)), ((V)((-6D))), ((V)(26D)), ((V)((-0.15)))), Arr(((V)((-10D))), ((V)(26D)), ((V)((-5D))), ((V)(26D)), ((V)(0.35))), Arr(((V)((-10D))), ((V)(52D)), ((V)((-5D))), ((V)(16D)), ((V)((-0.3)))), Arr(((V)((-14D))), ((V)(0D)), ((V)(24D)), ((V)(18D)), ((V)((-0.5)))), Arr(((V)(18D)), ((V)(0D)), ((V)(22D)), ((V)(16D)), ((V)(0.25))));
gi_1416 = 0D;
InvokeC(BL_1415, "forEach", ref _ic[273], Fn((V _arrowThis1435, int _argc1417, V _a1419, V bi_1423, V _a1421, V _a1422, V[] _rest1418) => {
V B_1436 = default;
double cy_1437 = 0;
double sy_1438 = 0;
V LX_1439 = default;
V LZ_1440 = default;
double h_1441 = 0;
V C_1442 = default;
V FACES_1443 = default;
V Ds_1444 = default;
V x_1426 = default;
V y_1428 = default;
V z_1430 = default;
V s_1432 = default;
V yw_1434 = default;
{ V _t1424 = ListOf(_a1419);
{ V _t1425 = GetIdx(_t1424, 0D);
x_1426 = _t1425; }
{ V _t1427 = GetIdx(_t1424, 1D);
y_1428 = _t1427; }
{ V _t1429 = GetIdx(_t1424, 2D);
z_1430 = _t1429; }
{ V _t1431 = GetIdx(_t1424, 3D);
s_1432 = _t1431; }
{ V _t1433 = GetIdx(_t1424, 4D);
yw_1434 = _t1433; }
}
B_1436 = Call(box_13, V.Undef, x_1426, y_1428, z_1430, s_1432, s_1432, s_1432, WD_1413, NewObj(4).Put("r", ((V)((ToNum(s_1432) * 0.1)))).Put("bev", ((V)((ToNum(s_1432) * 0.07)))).Put("yaw", yw_1434).Put("mat", ((V)("wood"))).V);
InvokeC(o_1410, "push", ref _ic[244], B_1436);
cy_1437 = FdLibm.Cos(ToNum(yw_1434));
sy_1438 = FdLibm.Sin(ToNum(yw_1434));
LX_1439 = Arr(((V)(cy_1437)), ((V)(0D)), ((V)(sy_1438)));
LZ_1440 = Arr(((V)((-sy_1438))), ((V)(0D)), ((V)(cy_1437)));
h_1441 = (ToNum(s_1432) / 2D);
C_1442 = Arr(x_1426, Add(y_1428, ((V)(h_1441))), z_1430);
FACES_1443 = InvokeC(InvokeC(Arr(Arr(LZ_1440, LX_1439), Arr(Call(mul_55, V.Undef, LZ_1440, ((V)((-1D)))), Call(mul_55, V.Undef, LX_1439, ((V)((-1D))))), Arr(LX_1439, Call(mul_55, V.Undef, LZ_1440, ((V)((-1D))))), Arr(Call(mul_55, V.Undef, LX_1439, ((V)((-1D)))), LZ_1440)), "map", ref _ic[245], Fn((V _arrowThis1456, int _argc1445, V _a1447, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
V n_1453 = default;
V r_1455 = default;
{ V _t1451 = ListOf(_a1447);
{ V _t1452 = GetIdx(_t1451, 0D);
n_1453 = _t1452; }
{ V _t1454 = GetIdx(_t1451, 1D);
r_1455 = _t1454; }
}
return NewObj(4).Put("n", n_1453).Put("r", r_1455).Put("u", Y3_59).Put("c", Call(add_53, V.Undef, C_1442, Call(mul_55, V.Undef, n_1453, ((V)(h_1441))))).V;
}, 1, "", true)), "concat", ref _ic[246], Arr(NewObj(4).Put("n", Y3_59).Put("r", LX_1439).Put("u", Call(mul_55, V.Undef, LZ_1440, ((V)((-1D))))).Put("c", Arr(x_1426, Add(y_1428, s_1432), z_1430)).V));
Ds_1444 = Arr();
InvokeC(FACES_1443, "forEach", ref _ic[272], Fn((V _arrowThis1465, int _argc1457, V Fc_1463, V fi_1464, V _a1461, V _a1462, V[] _rest1458) => {
V P_1466 = default;
V col_1467 = default;
V gc_1468 = default;
V g_1469 = default;
V n_1470 = default;
V GR_1471 = default;
V GL_1472 = default;
V FR_1473 = default;
V FRh_1474 = default;
V SHd_1475 = default;
V GM_1476 = default;
V GH_1477 = default;
V CHp_1478 = default;
V DN_1479 = default;
V sq_1480 = default;
double gs_1481 = 0;
P_1466 = FnTup((V _arrowThis1490, int _argc1482, V a_1488, V b_1489, V _a1486, V _a1487, V[] _rest1483) => {
return CallT(add_53, V.Undef, GetC(Fc_1463, "c", ref _ic[247]), Call(add_53, V.Undef, Call(mul_55, V.Undef, GetC(Fc_1463, "r", ref _ic[248]), ((V)((ToNum(a_1488) * h_1441)))), Call(mul_55, V.Undef, GetC(Fc_1463, "u", ref _ic[249]), ((V)((ToNum(b_1489) * h_1441))))));
}, 2, "", true);
col_1467 = GetIdx(PC_1414, (ToNum(Add(((V)((ToNum(bi_1423) * 2D))), fi_1464)) % 6D));
gc_1468 = GetIdx(PC_1414, (ToNum(Add(Add(((V)((ToNum(bi_1423) * 2D))), fi_1464), ((V)(3D)))) % 6D));
g_1469 = GetIdx(ABC_ORDER_76, (gi_1416++ % ToNum(GetC(ABC_ORDER_76, "length", ref _ic[250]))));
n_1470 = GetC(Fc_1463, "n", ref _ic[251]);
GR_1471 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, WD_1413, ((V)(0.78))), NewObj(1).Put("op", ((V)(0.45))).V);
GL_1472 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, WD_1413, ((V)("#ffffff")), ((V)(0.35))), NewObj(1).Put("op", ((V)(0.4))).V);
FR_1473 = Call(dec_27, V.Undef, col_1467);
FRh_1474 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, col_1467, ((V)("#ffffff")), ((V)(0.4))), NewObj(1).Put("op", ((V)(0.6))).V);
SHd_1475 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, gc_1468, ((V)(0.55))), NewObj(1).Put("op", ((V)(0.75))).V);
GM_1476 = Call(dec_27, V.Undef, gc_1468);
GH_1477 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, gc_1468, ((V)("#ffffff")), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.7))).V);
CHp_1478 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, WD_1413, ((V)("#ffffff")), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.8))).V);
DN_1479 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, WD_1413, ((V)(0.6))), NewObj(1).Put("op", ((V)(0.4))).V);
Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis1498, int _argc1491, V k_1497, V _a1494, V _a1495, V _a1496, V[] _rest1492) => {
double b_1499 = 0;
double ph_1500 = 0;
b_1499 = (((-0.8) + (ToNum(k_1497) * 0.4)) + ((ToNum(Call(R_1412, V.Undef)) - 0.5) * 0.12));
ph_1500 = (ToNum(Call(R_1412, V.Undef)) * 6D);
InvokeC((NumTruthy((ToNum(k_1497) % 2D)) ? GL_1472 : GR_1471), "line", ref _ic[252], Call(rep_35, V.Undef, ((V)(9D)), FnTup((V _arrowThis1508, int _argc1501, V i_1507, V _a1504, V _a1505, V _a1506, V[] _rest1502) => {
double a_1509 = 0;
a_1509 = ((-0.86) + (ToNum(i_1507) * 0.215));
return CallT(P_1466, V.Undef, ((V)(a_1509)), ((V)((b_1499 + (0.04 * FdLibm.Sin(((a_1509 * 5D) + ph_1500)))))));
return default;
}, 1, "", true)), n_1470, ((V)((h_1441 * 0.035))), ((V)(1D)));
return default;
}, 1, "", true));
sq_1480 = InvokeC(Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis1529, int _argc1522, V i_1528, V _a1525, V _a1526, V _a1527, V[] _rest1523) => {
return GetK(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D))))), i_1528);
}, 1, "", true)), "map", ref _ic[253], FnTup((V _arrowThis1521, int _argc1510, V _a1512, V _a1513, V _a1514, V _a1515, V[] _rest1511) => {
V a_1518 = default;
V b_1520 = default;
{ V _t1516 = ListOf(_a1512);
{ V _t1517 = GetIdx(_t1516, 0D);
a_1518 = _t1517; }
{ V _t1519 = GetIdx(_t1516, 1D);
b_1520 = _t1519; }
}
return CallT(P_1466, V.Undef, ((V)((ToNum(a_1518) * 0.74))), ((V)((ToNum(b_1520) * 0.74))));
}, 1, "", true));
InvokeC(FR_1473, "line", ref _ic[254], sq_1480, n_1470, ((V)((h_1441 * 0.11))));
InvokeC(FRh_1474, "line", ref _ic[256], InvokeC(sq_1480, "map", ref _ic[255], FnTup((V _arrowThis1538, int _argc1530, V p_1536, V i_1537, V _a1534, V _a1535, V[] _rest1531) => {
return CallT(P_1466, V.Undef, ((V)((ToNum(GetIdx(GetK(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D))))), i_1537), 0D)) * 0.66))), ((V)((ToNum(GetIdx(GetK(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D))))), i_1537), 1D)) * 0.66))));
}, 2, "", true)), n_1470, ((V)((h_1441 * 0.025))));
gs_1481 = 0.44;
if (Truthy(GetK(SHP_75, g_1469))) {
V Q_1539 = default;
Q_1539 = GetK(SHP_75, g_1469);
InvokeC(SHd_1475, "poly", ref _ic[258], InvokeC(Q_1539, "map", ref _ic[257], FnTup((V _arrowThis1551, int _argc1540, V _a1542, V _a1543, V _a1544, V _a1545, V[] _rest1541) => {
V a_1548 = default;
V b_1550 = default;
{ V _t1546 = ListOf(_a1542);
{ V _t1547 = GetIdx(_t1546, 0D);
a_1548 = _t1547; }
{ V _t1549 = GetIdx(_t1546, 1D);
b_1550 = _t1549; }
}
return CallT(P_1466, V.Undef, ((V)(((ToNum(a_1548) * gs_1481) + 0.05))), ((V)(((ToNum(b_1550) * gs_1481) - 0.05))));
}, 1, "", true)), n_1470);
InvokeC(GM_1476, "poly", ref _ic[260], InvokeC(Q_1539, "map", ref _ic[259], FnTup((V _arrowThis1563, int _argc1552, V _a1554, V _a1555, V _a1556, V _a1557, V[] _rest1553) => {
V a_1560 = default;
V b_1562 = default;
{ V _t1558 = ListOf(_a1554);
{ V _t1559 = GetIdx(_t1558, 0D);
a_1560 = _t1559; }
{ V _t1561 = GetIdx(_t1558, 1D);
b_1562 = _t1561; }
}
return CallT(P_1466, V.Undef, ((V)((ToNum(a_1560) * gs_1481))), ((V)((ToNum(b_1562) * gs_1481))));
}, 1, "", true)), n_1470);
InvokeC(GH_1477, "line", ref _ic[264], InvokeC(InvokeC(Q_1539, "slice", ref _ic[262], ((V)(0D)), ((V)(System.Math.Ceiling((ToNum(GetC(Q_1539, "length", ref _ic[261])) / 2D))))), "map", ref _ic[263], FnTup((V _arrowThis1575, int _argc1564, V _a1566, V _a1567, V _a1568, V _a1569, V[] _rest1565) => {
V a_1572 = default;
V b_1574 = default;
{ V _t1570 = ListOf(_a1566);
{ V _t1571 = GetIdx(_t1570, 0D);
a_1572 = _t1571; }
{ V _t1573 = GetIdx(_t1570, 1D);
b_1574 = _t1573; }
}
return CallT(P_1466, V.Undef, ((V)((((ToNum(a_1572) * gs_1481) * 0.8) - 0.02))), ((V)((((ToNum(b_1574) * gs_1481) * 0.8) + 0.02))));
}, 1, "", true)), n_1470, ((V)((h_1441 * 0.03))));
} else {
InvokeC(GetK(GLY_74, g_1469), "forEach", ref _ic[271], Fn((V _arrowThis1583, int _argc1576, V L_1582, V _a1579, V _a1580, V _a1581, V[] _rest1577) => {
InvokeC(SHd_1475, "line", ref _ic[266], InvokeC(L_1582, "map", ref _ic[265], FnTup((V _arrowThis1595, int _argc1584, V _a1586, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
V a_1592 = default;
V b_1594 = default;
{ V _t1590 = ListOf(_a1586);
{ V _t1591 = GetIdx(_t1590, 0D);
a_1592 = _t1591; }
{ V _t1593 = GetIdx(_t1590, 1D);
b_1594 = _t1593; }
}
return CallT(P_1466, V.Undef, ((V)(((ToNum(a_1592) * gs_1481) + 0.05))), ((V)(((ToNum(b_1594) * gs_1481) - 0.05))));
}, 1, "", true)), n_1470, ((V)((h_1441 * 0.17))));
InvokeC(GM_1476, "line", ref _ic[268], InvokeC(L_1582, "map", ref _ic[267], FnTup((V _arrowThis1607, int _argc1596, V _a1598, V _a1599, V _a1600, V _a1601, V[] _rest1597) => {
V a_1604 = default;
V b_1606 = default;
{ V _t1602 = ListOf(_a1598);
{ V _t1603 = GetIdx(_t1602, 0D);
a_1604 = _t1603; }
{ V _t1605 = GetIdx(_t1602, 1D);
b_1606 = _t1605; }
}
return CallT(P_1466, V.Undef, ((V)((ToNum(a_1604) * gs_1481))), ((V)((ToNum(b_1606) * gs_1481))));
}, 1, "", true)), n_1470, ((V)((h_1441 * 0.15))));
InvokeC(GH_1477, "line", ref _ic[270], InvokeC(L_1582, "map", ref _ic[269], FnTup((V _arrowThis1619, int _argc1608, V _a1610, V _a1611, V _a1612, V _a1613, V[] _rest1609) => {
V a_1616 = default;
V b_1618 = default;
{ V _t1614 = ListOf(_a1610);
{ V _t1615 = GetIdx(_t1614, 0D);
a_1616 = _t1615; }
{ V _t1617 = GetIdx(_t1614, 1D);
b_1618 = _t1617; }
}
return CallT(P_1466, V.Undef, ((V)(((ToNum(a_1616) * gs_1481) - 0.025))), ((V)(((ToNum(b_1618) * gs_1481) + 0.03))));
}, 1, "", true)), n_1470, ((V)((h_1441 * 0.035))));
return default;
}, 1, "", true));
}
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis1626, int _argc1620, V _a1622, V _a1623, V _a1624, V _a1625, V[] _rest1621) => {
double e_1627 = 0;
double t_1628 = 0;
e_1627 = (LtN(Call(R_1412, V.Undef), 0.5) ? (-0.9) : 0.9);
t_1628 = ((ToNum(Call(R_1412, V.Undef)) - 0.5) * 1.6);
Call(spot_28, V.Undef, CHp_1478, (LtN(Call(R_1412, V.Undef), 0.5) ? Call(P_1466, V.Undef, ((V)(e_1627)), ((V)(t_1628))) : Call(P_1466, V.Undef, ((V)(t_1628)), ((V)(e_1627)))), n_1470, ((V)((h_1441 * 0.05))), ((V)((h_1441 * 0.035))), ((V)((ToNum(Call(R_1412, V.Undef)) * 3D))), ((V)(6D)));
return default;
}, 0, "", true));
if (LtN(Call(R_1412, V.Undef), 0.5)) {
Call(spot_28, V.Undef, DN_1479, Call(P_1466, V.Undef, ((V)(((ToNum(Call(R_1412, V.Undef)) - 0.5) * 1.1))), ((V)(((ToNum(Call(R_1412, V.Undef)) - 0.5) * 1.1)))), n_1470, ((V)((h_1441 * 0.05))), ((V)((h_1441 * 0.03))), ((V)((ToNum(Call(R_1412, V.Undef)) * 3D))), ((V)(6D)));
}
Invoke(Ds_1444, "push", GR_1471, GL_1472, FR_1473, FRh_1474, SHd_1475, GM_1476, GH_1477, CHp_1478, DN_1479);
return default;
}, 2, "", true));
Call(on_1411, V.Undef, B_1436, Ds_1444);
return default;
}, 2, "", true));
return o_1410;
return default;
}, 0, "build", true)).V;
}, 1, "", true));
SXc_77 = (-11D);
SYc_78 = 24D;
SRc_79 = 5.6;
MXc_80 = 15D;
CRG_81 = Arr(NewObj(6).Put("r", ((V)(8.8))).Put("e1", X3_58).Put("e2", Z3_60).Put("col", ((V)("#e2b14a"))).Put("w", ((V)(1.25))).Put("tk", ((V)(24D))).V, NewObj(5).Put("r", ((V)(8D))).Put("e1", Y3_59).Put("e2", Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(0.75))), ((V)(0D)), ((V)(FdLibm.Sin(0.75)))))).Put("col", ((V)("#d5dbe0"))).Put("w", ((V)(0.8))).V, NewObj(6).Put("r", ((V)(10.2))).Put("e1", Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(0.3))), ((V)(0D)), ((V)(FdLibm.Sin(0.3)))))).Put("e2", Call(nz_57, V.Undef, Arr(((V)(((-FdLibm.Sin(0.3)) * FdLibm.Cos(0.42)))), ((V)(FdLibm.Sin(0.42))), ((V)((FdLibm.Cos(0.3) * FdLibm.Cos(0.42))))))).Put("col", ((V)("#c9932e"))).Put("w", ((V)(0.65))).Put("dots", ((V)(12D))).V);
ringsSVG_82 = Fn((V _arrowThis1637, int _argc1629, V p_1635, V k_1636, V _a1633, V _a1634, V[] _rest1630) => {
Tup o0_1638 = default;
V dep_1639 = default;
V C_1640 = default;
V dc_1641 = default;
V @out_1642 = default;
V pth_1643 = default;
o0_1638 = CallT(p_1635, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dep_1639 = Fn((V _arrowThis1651, int _argc1644, V P_1650, V _a1647, V _a1648, V _a1649, V[] _rest1645) => {
return ((V)(((ToNum(GetIdx(P_1650, 1D)) * ToNum(SA_25)) + (((ToNum(CallT(p_1635, V.Undef, GetIdx(P_1650, 0D), ((V)(0D)), GetIdx(P_1650, 2D)).Get(1)) - ToNum(o0_1638.Get(1))) * ToNum(CA_26)) / (ToNum(SA_25) * ToNum(k_1636))))));
}, 1, "", true);
C_1640 = Arr(((V)(SXc_77)), ((V)(SYc_78)), ((V)(0D)));
dc_1641 = Call(dep_1639, V.Undef, C_1640);
@out_1642 = NewObj(2).Put("b", ((V)(""))).Put("f", ((V)(""))).V;
pth_1643 = Fn((V _arrowThis1659, int _argc1652, V L_1658, V _a1655, V _a1656, V _a1657, V[] _rest1653) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(L_1658, "map", ref _ic[274], Fn((V _arrowThis1667, int _argc1660, V q_1666, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetIdx(q_1666, 0D))).S(" ").V(Call(f1_20, V.Undef, GetIdx(q_1666, 1D))).End()));
}, 1, "", true)), "join", ref _ic[275], ((V)("L")))).End()));
}, 1, "", true);
InvokeC(CRG_81, "forEach", ref _ic[315], Fn((V _arrowThis1676, int _argc1668, V Rg_1674, V ri_1675, V _a1672, V _a1673, V[] _rest1669) => {
double m_1677 = 0;
V P3_1678 = default;
V runs_1679 = default;
V cur_1680 = default;
V kd_1681 = default;
V nR_1682 = default;
m_1677 = 80D;
P3_1678 = Call(rep_35, V.Undef, ((V)((m_1677 + 1D))), FnTup((V _arrowThis1690, int _argc1683, V i_1689, V _a1686, V _a1687, V _a1688, V[] _rest1684) => {
double t_1691 = 0;
t_1691 = (((ToNum(i_1689) / m_1677) * 2D) * PI_22);
return CallT(add_53, V.Undef, C_1640, Call(add_53, V.Undef, Call(mul_55, V.Undef, GetC(Rg_1674, "e1", ref _ic[276]), ((V)((FdLibm.Cos(t_1691) * ToNum(GetC(Rg_1674, "r", ref _ic[277])))))), Call(mul_55, V.Undef, GetC(Rg_1674, "e2", ref _ic[278]), ((V)((FdLibm.Sin(t_1691) * ToNum(GetC(Rg_1674, "r", ref _ic[279]))))))));
return default;
}, 1, "", true));
runs_1679 = NewObj(2).Put("b", Arr()).Put("f", Arr()).V;
cur_1680 = V.Null;
kd_1681 = V.Null;
InvokeC(P3_1678, "forEach", ref _ic[284], Fn((V _arrowThis1699, int _argc1692, V P_1698, V _a1695, V _a1696, V _a1697, V[] _rest1693) => {
V q_1700 = default;
V kk_1701 = default;
q_1700 = Call(p_1635, V.Undef, GetIdx(P_1698, 0D), GetIdx(P_1698, 1D), GetIdx(P_1698, 2D));
kk_1701 = ((V)((Gt(Call(dep_1639, V.Undef, P_1698), dc_1641) ? "f" : "b")));
if (!SEq(kk_1701, kd_1681)) {
if (Truthy((cur_1680 is var _t1702 && !Truthy(_t1702) ? _t1702 : (GtN(GetC(cur_1680, "length", ref _ic[280]), 1D) ? V.True : V.False)))) {
InvokeC(GetK(runs_1679, kd_1681), "push", ref _ic[281], cur_1680);
}
cur_1680 = (Truthy(cur_1680) ? Arr(GetIdx(cur_1680, (ToNum(GetC(cur_1680, "length", ref _ic[282])) - 1D))) : Arr());
kd_1681 = kk_1701;
}
InvokeC(cur_1680, "push", ref _ic[283], q_1700);
return default;
}, 1, "", true));
if (Truthy((cur_1680 is var _t1703 && !Truthy(_t1703) ? _t1703 : (GtN(GetC(cur_1680, "length", ref _ic[285]), 1D) ? V.True : V.False)))) {
InvokeC(GetK(runs_1679, kd_1681), "push", ref _ic[286], cur_1680);
}
InvokeC(Arr(((V)("b")), ((V)("f"))), "forEach", ref _ic[293], Fn((V _arrowThis1711, int _argc1704, V s_1710, V _a1707, V _a1708, V _a1709, V[] _rest1705) => {
return InvokeC(GetK(runs_1679, s_1710), "forEach", ref _ic[292], Fn((V _arrowThis1719, int _argc1712, V L_1718, V _a1715, V _a1716, V _a1717, V[] _rest1713) => {
V d_1720 = default;
double op_1721 = 0;
d_1720 = Call(pth_1643, V.Undef, L_1718);
op_1721 = (SEqS(s_1710, "b") ? 0.75 : 1D);
OpSetK(@out_1642, s_1710, 0, ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_1720).S("\" fill=\"none\" stroke=\"#3a2a10\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(GetC(Rg_1674, "w", ref _ic[287]), ((V)(0.55)))) * ToNum(k_1636)))))).S("\" stroke-linecap=\"round\" opacity=\"").N(op_1721).S("\"/><path d=\"").V(d_1720).S("\" fill=\"none\" stroke=\"").V(GetC(Rg_1674, "col", ref _ic[288])).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(Rg_1674, "w", ref _ic[289])) * ToNum(k_1636)))))).S("\" stroke-linecap=\"round\" opacity=\"").N(op_1721).S("\"/><path d=\"").V(d_1720).S("\" fill=\"none\" stroke=\"#fff6d0\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetC(Rg_1674, "w", ref _ic[290])) * 0.28) * ToNum(k_1636)))))).S("\" stroke-linecap=\"round\" opacity=\"").N((op_1721 * 0.7)).S("\"/>").S("<path d=\"").V(d_1720).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetC(Rg_1674, "w", ref _ic[291])) * 0.5) * ToNum(k_1636)))))).S("\" stroke-linecap=\"round\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((1.4 * ToNum(k_1636)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((14D * ToNum(k_1636)))))).S("\" opacity=\"").N((SEqS(s_1710, "f") ? 0.9 : 0.4)).S("\"><animate attributeName=\"stroke-dashoffset\" values=\"0;").V(Call(f1_20, V.Undef, ((V)((((NumTruthy((ToNum(ri_1675) % 2D)) ? 1D : (-1D)) * 15.4) * ToNum(k_1636)))))).S("\" dur=\"").V(Add(((V)(2.6)), ri_1675)).S("s\" repeatCount=\"indefinite\"/></path>").End())));
return default;
}, 1, "", true));
}, 1, "", true));
nR_1682 = Call(nz_57, V.Undef, Call(cr_56, V.Undef, GetC(Rg_1674, "e1", ref _ic[294]), GetC(Rg_1674, "e2", ref _ic[295])));
if (Truthy(GetC(Rg_1674, "tk", ref _ic[296]))) {
Call(rep_35, V.Undef, GetC(Rg_1674, "tk", ref _ic[297]), Fn((V _arrowThis1729, int _argc1722, V i_1728, V _a1725, V _a1726, V _a1727, V[] _rest1723) => {
double t_1730 = 0;
V P_1731 = default;
V a_1732 = default;
V b_1733 = default;
t_1730 = (((ToNum(i_1728) / ToNum(GetC(Rg_1674, "tk", ref _ic[298]))) * 2D) * PI_22);
P_1731 = Call(add_53, V.Undef, C_1640, Call(add_53, V.Undef, Call(mul_55, V.Undef, GetC(Rg_1674, "e1", ref _ic[299]), ((V)((FdLibm.Cos(t_1730) * ToNum(GetC(Rg_1674, "r", ref _ic[300])))))), Call(mul_55, V.Undef, GetC(Rg_1674, "e2", ref _ic[301]), ((V)((FdLibm.Sin(t_1730) * ToNum(GetC(Rg_1674, "r", ref _ic[302]))))))));
a_1732 = CallSpread(p_1635, V.Undef, new ArrBuilder().Spread(Call(add_53, V.Undef, P_1731, Call(mul_55, V.Undef, nR_1682, ((V)((ToNum(GetC(Rg_1674, "w", ref _ic[303])) * 0.48)))))).V);
b_1733 = CallSpread(p_1635, V.Undef, new ArrBuilder().Spread(Call(sub_54, V.Undef, P_1731, Call(mul_55, V.Undef, nR_1682, ((V)((ToNum(GetC(Rg_1674, "w", ref _ic[304])) * 0.48)))))).V);
OpSetK(@out_1642, ((V)((Gt(Call(dep_1639, V.Undef, P_1731), dc_1641) ? "f" : "b"))), 0, ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_20, V.Undef, GetIdx(a_1732, 0D))).S(" ").V(Call(f1_20, V.Undef, GetIdx(a_1732, 1D))).S("L").V(Call(f1_20, V.Undef, GetIdx(b_1733, 0D))).S(" ").V(Call(f1_20, V.Undef, GetIdx(b_1733, 1D))).S("\" stroke=\"#5a3a0c\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)(((NumTruthy((ToNum(i_1728) % 6D)) ? 0.18 : 0.36) * ToNum(k_1636)))))).S("\"/>").End())));
return default;
}, 1, "", true));
}
if (Truthy(GetC(Rg_1674, "dots", ref _ic[305]))) {
Call(rep_35, V.Undef, GetC(Rg_1674, "dots", ref _ic[306]), Fn((V _arrowThis1741, int _argc1734, V i_1740, V _a1737, V _a1738, V _a1739, V[] _rest1735) => {
double t_1742 = 0;
V P_1743 = default;
V q_1744 = default;
t_1742 = (((ToNum(Add(i_1740, ((V)(0.5)))) / ToNum(GetC(Rg_1674, "dots", ref _ic[307]))) * 2D) * PI_22);
P_1743 = Call(add_53, V.Undef, C_1640, Call(add_53, V.Undef, Call(mul_55, V.Undef, GetC(Rg_1674, "e1", ref _ic[308]), ((V)((FdLibm.Cos(t_1742) * ToNum(GetC(Rg_1674, "r", ref _ic[309])))))), Call(mul_55, V.Undef, GetC(Rg_1674, "e2", ref _ic[310]), ((V)((FdLibm.Sin(t_1742) * ToNum(GetC(Rg_1674, "r", ref _ic[311]))))))));
q_1744 = CallSpread(p_1635, V.Undef, new ArrBuilder().Spread(P_1743).V);
OpSetK(@out_1642, ((V)((Gt(Call(dep_1639, V.Undef, P_1743), dc_1641) ? "f" : "b"))), 0, ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_20, V.Undef, GetIdx(q_1744, 0D))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetIdx(q_1744, 1D))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.55 * ToNum(k_1636)))))).S("\" fill=\"#fff1b0\" stroke=\"#7a5a1e\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.15 * ToNum(k_1636)))))).S("\"/>").End())));
return default;
}, 1, "", true));
}
if (SEqN(ri_1675, 1D)) {
InvokeC(Arr(((V)(0D)), ((V)(PI_22))), "forEach", ref _ic[314], Fn((V _arrowThis1752, int _argc1745, V t_1751, V _a1748, V _a1749, V _a1750, V[] _rest1746) => {
V P_1753 = default;
V q_1754 = default;
P_1753 = Call(add_53, V.Undef, C_1640, Call(mul_55, V.Undef, GetC(Rg_1674, "e2", ref _ic[312]), ((V)((FdLibm.Cos(ToNum(t_1751)) * ToNum(GetC(Rg_1674, "r", ref _ic[313])))))));
q_1754 = CallSpread(p_1635, V.Undef, new ArrBuilder().Spread(P_1753).V);
OpSetK(@out_1642, ((V)((Gt(Call(dep_1639, V.Undef, P_1753), dc_1641) ? "f" : "b"))), 0, ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_20, V.Undef, GetIdx(q_1754, 0D))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetIdx(q_1754, 1D))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(k_1636)))))).S("\" fill=\"#f0c24a\" stroke=\"#6a4a12\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.2 * ToNum(k_1636)))))).S("\"/>").End())));
return default;
}, 1, "", true));
}
return default;
}, 2, "", true));
return @out_1642;
return default;
}, 2, "", true);
Set(N_21, "chrono26", Fn((V _arrowThis1762, int _argc1755, V S_1761, V _a1758, V _a1759, V _a1760, V[] _rest1756) => {
double zf_1763 = 0;
zf_1763 = System.Math.Sqrt(((SRc_79 * SRc_79) - (3.6 * 3.6)));
return NewObj(7).Put("w", ((V)(62D))).Put("d", ((V)(36D))).Put("small", ((V)(1D))).Put("topH", ((V)(5D))).Put("build", Fn((V _arrowThis1770, int _argc1764, V _a1766, V _a1767, V _a1768, V _a1769, V[] _rest1765) => {
V o_1771 = default;
V on_1772 = default;
V R_1773 = default;
V BS_1774 = default;
V PD_1775 = default;
V STd_1776 = default;
V MC_1777 = default;
V MT_1778 = default;
V LU_1779 = default;
o_1771 = Arr();
on_1772 = Call(glue_33, V.Undef, o_1771);
R_1773 = Call(R0_34, V.Undef, ((V)("chr26")));
BS_1774 = Call(box_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)(4.4)), ((V)(28D)), ((V)("#17171b")), NewObj(4).Put("r", ((V)(2D))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).Put("bev", ((V)(0.8))).V);
InvokeC(o_1771, "push", ref _ic[316], BS_1774);
{
V V1_1780 = default;
V V2_1781 = default;
V IN_1782 = default;
V GL_1783 = default;
V PQ_1784 = default;
V EN_1785 = default;
V1_1780 = Call(dec_27, V.Undef, ((V)("#e8e6e2")), NewObj(1).Put("op", ((V)(0.42))).V);
V2_1781 = Call(dec_27, V.Undef, ((V)("#8a8a90")), NewObj(1).Put("op", ((V)(0.5))).V);
IN_1782 = Call(dec_27, V.Undef, BR_24);
GL_1783 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.12))).V);
InvokeC(Call(caps_50, V.Undef, BS_1774, ((V)(2D))), "forEach", ref _ic[319], Fn((V _arrowThis1793, int _argc1786, V F_1792, V _a1789, V _a1790, V _a1791, V[] _rest1787) => {
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis1801, int _argc1794, V i_1800, V _a1797, V _a1798, V _a1799, V[] _rest1795) => {
double ph_1802 = 0;
double z0_1803 = 0;
ph_1802 = (ToNum(Call(R_1773, V.Undef)) * 6D);
z0_1803 = ((-10D) + (ToNum(i_1800) * 6.5));
InvokeC((NumTruthy((ToNum(i_1800) % 2D)) ? V2_1781 : V1_1780), "line", ref _ic[317], Call(wv_30, V.Undef, ((V)(24D)), FnTup((V _arrowThis1811, int _argc1804, V t_1810, V _a1807, V _a1808, V _a1809, V[] _rest1805) => {
return new Tup(((V)(((-27D) + (54D * ToNum(t_1810))))), ((V)(4.45)), ((V)(((z0_1803 + (2.4 * FdLibm.Sin(((ToNum(t_1810) * 5D) + ph_1802)))) + ((ToNum(t_1810) - 0.5) * 5D)))));
}, 1, "", true)), Y3_59, ((V)((0.25 + (ToNum(Call(R_1773, V.Undef)) * 0.25)))), ((V)(1D)));
return default;
}, 1, "", true));
Call(outline_48, V.Undef, IN_1782, F_1792, ((V)(0.93)), ((V)(0.32)));
InvokeC(GL_1783, "poly", ref _ic[318], Arr(Arr(((V)((-26D))), ((V)(4.46)), ((V)((-6D)))), Arr(((V)((-20D))), ((V)(4.46)), ((V)((-13D)))), Arr(((V)((-16D))), ((V)(4.46)), ((V)((-13D)))), Arr(((V)((-22D))), ((V)(4.46)), ((V)((-6D))))), Y3_59);
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, BS_1774, ((V)(1D))), "forEach", ref _ic[321], Fn((V _arrowThis1819, int _argc1812, V F_1818, V _a1815, V _a1816, V _a1817, V[] _rest1813) => {
if (GtN(GetIdx(GetC(F_1818, "n", ref _ic[320]), 2D), 0.9)) {
Call(wavy_47, V.Undef, V1_1780, F_1818, FnTup((V _arrowThis1828, int _argc1820, V t_1826, V G_1827, V _a1824, V _a1825, V[] _rest1821) => {
V W_1829 = default;
{ Tup _t1830 = CallT(WH2_67, V.Undef, G_1827).Listed();
W_1829 = _t1830.Get(0);
}
return new Tup(((V)((((-ToNum(W_1829)) / 2D) + (ToNum(W_1829) * ToNum(t_1826))))), ((V)((FdLibm.Sin((ToNum(t_1826) * 7D)) * 0.8))));
return default;
}, 2, "", true), ((V)(30D)), ((V)(0.22)), ((V)(1D)));
}
return default;
}, 1, "", true));
Call(on_1772, V.Undef, BS_1774, Arr(GL_1783, V1_1780, V2_1781, IN_1782));
PQ_1784 = CallT(on_1772, V.Undef, BS_1774, Arr(Call(box_13, V.Undef, ((V)(2D)), ((V)(0.9)), ((V)(14.05)), ((V)(14D)), ((V)(2.6)), ((V)(0.34)), BR_24, Call(M__39, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("shine", ((V)(1D))).V))), Z3_60).Get(0);
EN_1785 = Call(dec_27, V.Undef, ((V)("#5a4214")), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(EN_1785, "line", ref _ic[322], Arr(Arr(((V)((-3.6))), ((V)(2.8)), ((V)(14.42))), Arr(((V)(7.6)), ((V)(2.8)), ((V)(14.42)))), Z3_60, ((V)(0.32)));
InvokeC(EN_1785, "line", ref _ic[323], Arr(Arr(((V)((-2.4))), ((V)(1.9)), ((V)(14.42))), Arr(((V)(6.4)), ((V)(1.9)), ((V)(14.42)))), Z3_60, ((V)(0.18)));
InvokeC(Arr(Arr(((V)((-4.4))), ((V)(1.4))), Arr(((V)(8.4)), ((V)(1.4))), Arr(((V)((-4.4))), ((V)(3.2))), Arr(((V)(8.4)), ((V)(3.2)))), "forEach", ref _ic[324], Fn((V _arrowThis1842, int _argc1831, V _a1833, V _a1834, V _a1835, V _a1836, V[] _rest1832) => {
V x_1839 = default;
V y_1841 = default;
{ V _t1837 = ListOf(_a1833);
{ V _t1838 = GetIdx(_t1837, 0D);
x_1839 = _t1838; }
{ V _t1840 = GetIdx(_t1837, 1D);
y_1841 = _t1840; }
}
return Call(spot_28, V.Undef, EN_1785, Arr(x_1839, y_1841, ((V)(14.42))), Z3_60, ((V)(0.22)), ((V)(0.22)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_1772, V.Undef, PQ_1784, Arr(EN_1785));
}
PD_1775 = Call(cyl_14, V.Undef, ((V)(SXc_77)), ((V)(4.4)), ((V)(0D)), ((V)(8.6)), ((V)(1.8)), ((V)("#c9a24a")), Call(M__39, V.Undef, NewObj(3).Put("n", ((V)(30D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.8)), ((V)(0D)), ((V)(0.94))))).V));
InvokeC(o_1771, "push", ref _ic[325], PD_1775);
{
V TK_1843 = default;
V HL_1844 = default;
TK_1843 = Call(dec_27, V.Undef, ((V)("#5a3a0c")), NewObj(1).Put("op", ((V)(0.8))).V);
HL_1844 = Call(dec_27, V.Undef, ((V)("#fff6d0")), NewObj(1).Put("op", ((V)(0.5))).V);
Call(rep_35, V.Undef, ((V)(36D)), Fn((V _arrowThis1852, int _argc1845, V i_1851, V _a1848, V _a1849, V _a1850, V[] _rest1846) => {
double a_1853 = 0;
a_1853 = (((ToNum(i_1851) / 36D) * 2D) * PI_22);
InvokeC(TK_1843, "line", ref _ic[326], Arr(Arr(((V)((SXc_77 + (FdLibm.Cos(a_1853) * 7D)))), ((V)(6.22)), ((V)((FdLibm.Sin(a_1853) * 7D)))), Arr(((V)((SXc_77 + (FdLibm.Cos(a_1853) * (NumTruthy((ToNum(i_1851) % 3D)) ? 7.7 : 8.2))))), ((V)(6.22)), ((V)((FdLibm.Sin(a_1853) * (NumTruthy((ToNum(i_1851) % 3D)) ? 7.7 : 8.2)))))), Y3_59, ((V)((NumTruthy((ToNum(i_1851) % 3D)) ? 0.14 : 0.24))));
return default;
}, 1, "", true));
Call(ringY_32, V.Undef, HL_1844, ((V)(SXc_77)), ((V)(0D)), ((V)(8.3)), ((V)(6.22)), ((V)(0.2)), ((V)(48D)));
Call(on_1772, V.Undef, PD_1775, Arr(TK_1843, HL_1844, Call(cyl_14, V.Undef, ((V)(SXc_77)), ((V)(6.2)), ((V)(0D)), ((V)(6.2)), ((V)(0.22)), ((V)("#6ac8ff")), Call(em_43, V.Undef, NewObj(1).Put("n", ((V)(28D))).V))));
}
STd_1776 = Call(cyl_14, V.Undef, ((V)(MXc_80)), ((V)(4.4)), ((V)(0D)), ((V)(7.8)), ((V)(2.8)), ((V)("#4a2c18")), Call(W__40, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.8)), ((V)(0D)), ((V)(0.9))))).V));
InvokeC(o_1771, "push", ref _ic[327], STd_1776);
{
V G1_1854 = default;
V G2_1855 = default;
V LBp_1856 = default;
V EN_1857 = default;
G1_1854 = Call(dec_27, V.Undef, ((V)("#24160c")), NewObj(1).Put("op", ((V)(0.55))).V);
G2_1855 = Call(dec_27, V.Undef, ((V)("#7a4e2e")), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Arr(((V)(1.6)), ((V)(2.8)), ((V)(4D)), ((V)(5.2)), ((V)(6.4))), "forEach", ref _ic[329], Fn((V _arrowThis1866, int _argc1858, V r_1864, V i_1865, V _a1862, V _a1863, V[] _rest1859) => {
return InvokeC((NumTruthy((ToNum(i_1865) % 2D)) ? G2_1855 : G1_1854), "line", ref _ic[328], Call(wv_30, V.Undef, ((V)(30D)), FnTup((V _arrowThis1874, int _argc1867, V t_1873, V _a1870, V _a1871, V _a1872, V[] _rest1868) => {
double a_1875 = 0;
a_1875 = ((ToNum(t_1873) * 2D) * PI_22);
return new Tup(((V)((MXc_80 + ((FdLibm.Cos(a_1875) * ToNum(r_1864)) * (1D + (0.05 * FdLibm.Sin(ToNum(Add(((V)((a_1875 * 4D))), i_1865))))))))), ((V)(7.22)), ((V)((FdLibm.Sin(a_1875) * ToNum(r_1864)))));
return default;
}, 1, "", true)), Y3_59, ((V)(0.16)));
}, 2, "", true));
LBp_1856 = CallT(on_1772, V.Undef, STd_1776, Arr(Call(box_13, V.Undef, ((V)(MXc_80)), ((V)(5D)), ((V)(7.6)), ((V)(6D)), ((V)(1.6)), ((V)(0.3)), BR_24, Call(M__39, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("shine", ((V)(1D))).V))), Z3_60).Get(0);
EN_1857 = Call(dec_27, V.Undef, ((V)("#5a4214")), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(EN_1857, "line", ref _ic[330], Arr(Arr(((V)((MXc_80 - 2.4))), ((V)(6D)), ((V)(7.92))), Arr(((V)((MXc_80 + 2.4))), ((V)(6D)), ((V)(7.92)))), Z3_60, ((V)(0.2)));
InvokeC(EN_1857, "line", ref _ic[331], Arr(Arr(((V)((MXc_80 - 1.6))), ((V)(5.5)), ((V)(7.92))), Arr(((V)((MXc_80 + 1.6))), ((V)(5.5)), ((V)(7.92)))), Z3_60, ((V)(0.14)));
Call(on_1772, V.Undef, LBp_1856, Arr(EN_1857));
Call(on_1772, V.Undef, STd_1776, Arr(G1_1854, G2_1855, Call(rod_36, V.Undef, Arr(((V)(MXc_80)), ((V)(7.2)), ((V)(0D))), Arr(((V)(MXc_80)), ((V)(9.6)), ((V)(0D))), ((V)(0.55)), ((V)("#9aa3a8")), Call(M__39, V.Undef, NewObj(1).Put("n", ((V)(8D))).V))));
}
MC_1777 = Arr(((V)(MXc_80)), ((V)((8.8 + (6D * 0.82)))), ((V)(0D)));
MT_1778 = Call(ball_12, V.Undef, ((V)(MXc_80)), ((V)(8.8)), ((V)(0D)), ((V)(6D)), ((V)("#3b393c")), NewObj(4).Put("sy", ((V)(0.82))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).Put("mat", ((V)("metal"))).V);
InvokeC(o_1771, "push", ref _ic[332], MT_1778);
LU_1779 = InvokeC(Arr(Arr(((V)((-2.8))), ((V)(1.8)), ((V)(1.2)), ((V)(4.2))), Arr(((V)(2.8)), ((V)(2.4)), ((V)((-1.4))), ((V)(4D))), Arr(((V)(0.2)), ((V)(3.4)), ((V)((-0.6))), ((V)(3.6)))), "map", ref _ic[333], Fn((V _arrowThis1891, int _argc1876, V _a1878, V _a1879, V _a1880, V _a1881, V[] _rest1877) => {
V c_1892 = default;
V S1_1893 = default;
V dx_1884 = default;
V dy_1886 = default;
V dz_1888 = default;
V r_1890 = default;
{ V _t1882 = ListOf(_a1878);
{ V _t1883 = GetIdx(_t1882, 0D);
dx_1884 = _t1883; }
{ V _t1885 = GetIdx(_t1882, 1D);
dy_1886 = _t1885; }
{ V _t1887 = GetIdx(_t1882, 2D);
dz_1888 = _t1887; }
{ V _t1889 = GetIdx(_t1882, 3D);
r_1890 = _t1889; }
}
c_1892 = Call(add_53, V.Undef, MC_1777, Arr(dx_1884, dy_1886, dz_1888));
S1_1893 = Call(ball_12, V.Undef, GetIdx(c_1892, 0D), ((V)((ToNum(GetIdx(c_1892, 1D)) - (ToNum(r_1890) * 0.85)))), GetIdx(c_1892, 2D), r_1890, ((V)("#403e41")), NewObj(4).Put("sy", ((V)(0.85))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).Put("mat", ((V)("metal"))).V);
Set(S1_1893, "fn", Call(nz_57, V.Undef, Arr(dx_1884, dy_1886, dz_1888)));
return NewObj(4).Put("S", S1_1893).Put("c", c_1892).Put("r", r_1890).Put("ry", ((V)((ToNum(r_1890) * 0.85)))).V;
return default;
}, 1, "", true));
Call(on_1772, V.Undef, MT_1778, InvokeC(LU_1779, "map", ref _ic[335], Fn((V _arrowThis1901, int _argc1894, V l_1900, V _a1897, V _a1898, V _a1899, V[] _rest1895) => {
return GetC(l_1900, "S", ref _ic[334]);
}, 1, "", true)));
InvokeC(LU_1779, "forEach", ref _ic[338], Fn((V _arrowThis1909, int _argc1902, V l_1908, V _a1905, V _a1906, V _a1907, V[] _rest1903) => {
Set(GetC(l_1908, "S", ref _ic[337]), "fn", Call(nz_57, V.Undef, Call(sub_54, V.Undef, GetC(l_1908, "c", ref _ic[336]), MC_1777)));
return default;
}, 1, "", true));
InvokeC(InvokeC(Arr(NewObj(4).Put("S", MT_1778).Put("c", MC_1777).Put("r", ((V)(6D))).Put("ry", ((V)((6D * 0.82)))).V), "concat", ref _ic[346], LU_1779), "forEach", ref _ic[347], Fn((V _arrowThis1918, int _argc1910, V l_1916, V li_1917, V _a1914, V _a1915, V[] _rest1911) => {
V f_1919 = default;
V TP_1920 = default;
V TR_1921 = default;
V RS_1922 = default;
V MG_1923 = default;
V FC_1924 = default;
f_1919 = Call(eS_64, V.Undef, GetC(l_1916, "c", ref _ic[339]), GetC(l_1916, "r", ref _ic[340]), GetC(l_1916, "ry", ref _ic[341]), GetC(l_1916, "r", ref _ic[342]));
TP_1920 = Call(dec_27, V.Undef, ((V)("#1f1e21")), NewObj(1).Put("op", ((V)(0.55))).V);
TR_1921 = Call(dec_27, V.Undef, ((V)("#57555a")), NewObj(1).Put("op", ((V)(0.28))).V);
RS_1922 = Call(dec_27, V.Undef, ((V)("#8a4e26")), NewObj(1).Put("op", ((V)(0.55))).V);
MG_1923 = Call(dec_27, V.Undef, ((V)("#e6ebf0")), NewObj(1).Put("op", ((V)(0.9))).V);
FC_1924 = Call(dec_27, V.Undef, ((V)("#2a2629")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(rep_35, V.Undef, ((V)(Round((ToNum(GetC(l_1916, "r", ref _ic[343])) * 2.2)))), Fn((V _arrowThis1931, int _argc1925, V _a1927, V _a1928, V _a1929, V _a1930, V[] _rest1926) => {
V p0_1932 = default;
V n0_1933 = default;
double rr_1934 = 0;
{ Tup _t1935 = CallT(f_1919, V.Undef, Arr(((V)(((ToNum(Call(R_1773, V.Undef)) - 0.5) * 2D))), Add(((V)(0.1)), Call(R_1773, V.Undef)), ((V)(((ToNum(Call(R_1773, V.Undef)) - 0.4) * 2D))))).Listed();
p0_1932 = _t1935.Get(0);
n0_1933 = _t1935.Get(1);
}
rr_1934 = (ToNum(GetC(l_1916, "r", ref _ic[344])) * (0.12 + (ToNum(Call(R_1773, V.Undef)) * 0.1)));
Call(spot_28, V.Undef, TP_1920, p0_1932, n0_1933, ((V)(rr_1934)), ((V)((rr_1934 * 0.8))), ((V)((ToNum(Call(R_1773, V.Undef)) * 3D))), ((V)(9D)));
Call(spot_28, V.Undef, TR_1921, Call(add_53, V.Undef, p0_1932, Call(mul_55, V.Undef, n0_1933, ((V)((-0.01))))), n0_1933, ((V)((rr_1934 * 1.35))), ((V)((rr_1934 * 1.1))), ((V)((ToNum(Call(R_1773, V.Undef)) * 3D))), ((V)(10D)));
return default;
}, 0, "", true));
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis1942, int _argc1936, V _a1938, V _a1939, V _a1940, V _a1941, V[] _rest1937) => {
V p0_1943 = default;
V n0_1944 = default;
{ Tup _t1945 = CallT(f_1919, V.Undef, Arr(((V)(((ToNum(Call(R_1773, V.Undef)) - 0.5) * 2D))), ((V)((ToNum(Call(R_1773, V.Undef)) * 0.8))), Add(((V)(0.3)), Call(R_1773, V.Undef)))).Listed();
p0_1943 = _t1945.Get(0);
n0_1944 = _t1945.Get(1);
}
Call(spot_28, V.Undef, RS_1922, p0_1943, n0_1944, ((V)((0.4 + (ToNum(Call(R_1773, V.Undef)) * 0.5)))), ((V)((0.3 + (ToNum(Call(R_1773, V.Undef)) * 0.3)))), ((V)((ToNum(Call(R_1773, V.Undef)) * 3D))), ((V)(7D)));
return default;
}, 0, "", true));
Call(rep_35, V.Undef, ((V)(10D)), Fn((V _arrowThis1952, int _argc1946, V _a1948, V _a1949, V _a1950, V _a1951, V[] _rest1947) => {
V p0_1953 = default;
V n0_1954 = default;
{ Tup _t1955 = CallT(f_1919, V.Undef, Arr(((V)(((ToNum(Call(R_1773, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_1773, V.Undef)) - 0.3) * 2D))), ((V)(((ToNum(Call(R_1773, V.Undef)) - 0.5) * 2D))))).Listed();
p0_1953 = _t1955.Get(0);
n0_1954 = _t1955.Get(1);
}
Call(spot_28, V.Undef, FC_1924, p0_1953, n0_1954, ((V)(0.25)), ((V)(0.18)), ((V)((ToNum(Call(R_1773, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
if (LtN(li_1917, 2D)) {
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis1962, int _argc1956, V _a1958, V _a1959, V _a1960, V _a1961, V[] _rest1957) => {
V p0_1963 = default;
V n0_1964 = default;
{ Tup _t1965 = CallT(f_1919, V.Undef, Arr(((V)(((-0.5) + (ToNum(Call(R_1773, V.Undef)) - 0.5)))), ((V)((0.7 + (ToNum(Call(R_1773, V.Undef)) * 0.4)))), ((V)((0.3 + (ToNum(Call(R_1773, V.Undef)) - 0.5)))))).Listed();
p0_1963 = _t1965.Get(0);
n0_1964 = _t1965.Get(1);
}
Call(spot_28, V.Undef, MG_1923, p0_1963, n0_1964, ((V)(0.14)), ((V)(0.09)), ((V)((ToNum(Call(R_1773, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
}
Call(on_1772, V.Undef, GetC(l_1916, "S", ref _ic[345]), Arr(TR_1921, TP_1920, RS_1922, FC_1924, MG_1923));
return default;
}, 2, "", true));
{
V nC_1966 = default;
V u_1967 = default;
V v_1968 = default;
V c0_1969 = default;
V CF_1970 = default;
V W1_1971 = default;
V W2_1972 = default;
V RM_1973 = default;
V GL_1974 = default;
V Q_1975 = default;
nC_1966 = Call(nz_57, V.Undef, Arr(((V)(0.45)), ((V)(0.2)), ((V)(0.87))));
u_1967 = Call(nz_57, V.Undef, Call(cr_56, V.Undef, Y3_59, nC_1966));
v_1968 = Call(cr_56, V.Undef, nC_1966, u_1967);
c0_1969 = Call(add_53, V.Undef, MC_1777, Call(mul_55, V.Undef, nC_1966, ((V)(4.6))));
CF_1970 = Call(dec_27, V.Undef, ((V)("#a9b0ba")));
W1_1971 = Call(dec_27, V.Undef, ((V)("#545b66")), NewObj(1).Put("op", ((V)(0.85))).V);
W2_1972 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.8))).V);
RM_1973 = Call(dec_27, V.Undef, ((V)("#5a585e")), NewObj(1).Put("op", ((V)(0.9))).V);
GL_1974 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.6))).V);
Q_1975 = Call(rep_35, V.Undef, ((V)(22D)), FnTup((V _arrowThis1983, int _argc1976, V i_1982, V _a1979, V _a1980, V _a1981, V[] _rest1977) => {
double a_1984 = 0;
double rr_1985 = 0;
a_1984 = (((ToNum(i_1982) / 22D) * 2D) * PI_22);
rr_1985 = (3.7 * ((1D + (0.08 * FdLibm.Sin(((a_1984 * 3D) + 1D)))) + (0.05 * FdLibm.Cos((a_1984 * 5D)))));
return CallT(add_53, V.Undef, c0_1969, Call(add_53, V.Undef, Call(mul_55, V.Undef, u_1967, ((V)((FdLibm.Cos(a_1984) * rr_1985)))), Call(mul_55, V.Undef, v_1968, ((V)(((FdLibm.Sin(a_1984) * rr_1985) * 0.85))))));
return default;
}, 1, "", true));
InvokeC(CF_1970, "poly", ref _ic[348], Q_1975, nC_1966);
InvokeC(Arr(((V)(0.3)), ((V)((0.3 + (PI_22 / 3D)))), ((V)((0.3 + ((2D * PI_22) / 3D))))), "forEach", ref _ic[349], Fn((V _arrowThis1994, int _argc1986, V a_1992, V j_1993, V _a1990, V _a1991, V[] _rest1987) => {
Call(hatch_46, V.Undef, W1_1971, NewObj(2).Put("q", Q_1975).Put("n", nC_1966).V, a_1992, ((V)(0.95)), ((V)(0.24)), NewObj(2).Put("sh", ((V)(0.94))).Put("ph", ((V)((ToNum(j_1993) * 0.3)))).V);
Call(hatch_46, V.Undef, W2_1972, NewObj(2).Put("q", Q_1975).Put("n", nC_1966).V, a_1992, ((V)(0.95)), ((V)(0.14)), NewObj(2).Put("sh", ((V)(0.94))).Put("ph", ((V)(((ToNum(j_1993) * 0.3) + 0.45)))).V);
return default;
}, 2, "", true));
InvokeC(RM_1973, "line", ref _ic[351], InvokeC(Q_1975, "concat", ref _ic[350], Arr(GetIdx(Q_1975, 0D))), nC_1966, ((V)(0.4)));
InvokeC(GL_1974, "line", ref _ic[352], Arr(Call(add_53, V.Undef, c0_1969, Call(add_53, V.Undef, Call(mul_55, V.Undef, u_1967, ((V)((-2.6)))), Call(mul_55, V.Undef, v_1968, ((V)(1.6))))), Call(add_53, V.Undef, c0_1969, Call(add_53, V.Undef, Call(mul_55, V.Undef, u_1967, ((V)(1.2))), Call(mul_55, V.Undef, v_1968, ((V)((-2.2))))))), nC_1966, ((V)(0.5)), ((V)(1D)));
Call(on_1772, V.Undef, MT_1778, Arr(CF_1970, W1_1971, W2_1972, RM_1973, GL_1974));
}
return o_1771;
return default;
}, 0, "build", true)).Put("layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis2001, int _argc1995, V _a1997, V _a1998, V _a1999, V _a2000, V[] _rest1996) => {
V o_2002 = default;
V on_2003 = default;
V R_2004 = default;
V c_2005 = default;
V SP_2006 = default;
V gp_2007 = default;
V ML_2008 = default;
V STr_2009 = default;
V CN_2010 = default;
V HL_2011 = default;
V stars_2012 = default;
V DL_2013 = default;
V TK_2014 = default;
V BZ_2015 = default;
double zz_2016 = 0;
o_2002 = Arr();
on_2003 = Call(glue_33, V.Undef, o_2002);
R_2004 = Call(R0_34, V.Undef, ((V)("chr26s")));
c_2005 = Arr(((V)(SXc_77)), ((V)(SYc_78)), ((V)(0D)));
SP_2006 = Call(ball_12, V.Undef, ((V)(SXc_77)), ((V)((SYc_78 - SRc_79))), ((V)(0D)), ((V)(SRc_79)), ((V)("#1c2b52")), NewObj(4).Put("k", ((V)(8D))).Put("n", ((V)(22D))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).V);
InvokeC(o_2002, "push", ref _ic[353], SP_2006);
gp_2007 = FnTup((V _arrowThis2024, int _argc2017, V d_2023, V _a2020, V _a2021, V _a2022, V[] _rest2018) => {
d_2023 = Call(nz_57, V.Undef, d_2023);
return new Tup(Call(add_53, V.Undef, c_2005, Call(mul_55, V.Undef, d_2023, ((V)((SRc_79 + 0.02))))), d_2023);
return default;
}, 1, "", true);
ML_2008 = Call(dec_27, V.Undef, ((V)("#c9a24a")), NewObj(1).Put("op", ((V)(0.7))).V);
STr_2009 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.9))).V);
CN_2010 = Call(dec_27, V.Undef, ((V)("#9fb4e0")), NewObj(1).Put("op", ((V)(0.5))).V);
HL_2011 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.45))).V);
Call(rep_35, V.Undef, ((V)(6D)), Fn((V _arrowThis2032, int _argc2025, V m_2031, V _a2028, V _a2029, V _a2030, V[] _rest2026) => {
double ph_2033 = 0;
ph_2033 = ((ToNum(m_2031) * PI_22) / 6D);
Call(lineOn_65, V.Undef, ML_2008, FnTup((V _arrowThis2041, int _argc2034, V t_2040, V _a2037, V _a2038, V _a2039, V[] _rest2035) => {
return CallT(gp_2007, V.Undef, Arr(((V)((FdLibm.Sin((ToNum(t_2040) * PI_22)) * FdLibm.Cos(ph_2033)))), ((V)(FdLibm.Cos((ToNum(t_2040) * PI_22)))), ((V)((FdLibm.Sin((ToNum(t_2040) * PI_22)) * FdLibm.Sin(ph_2033))))));
}, 1, "", true), ((V)(24D)), ((V)(0.12)));
return default;
}, 1, "", true));
Call(lineOn_65, V.Undef, ML_2008, FnTup((V _arrowThis2049, int _argc2042, V t_2048, V _a2045, V _a2046, V _a2047, V[] _rest2043) => {
return CallT(gp_2007, V.Undef, Arr(((V)(FdLibm.Cos(((ToNum(t_2048) * 2D) * PI_22)))), ((V)(0D)), ((V)(FdLibm.Sin(((ToNum(t_2048) * 2D) * PI_22))))));
}, 1, "", true), ((V)(40D)), ((V)(0.3)));
stars_2012 = Call(rep_35, V.Undef, ((V)(26D)), FnTup((V _arrowThis2056, int _argc2050, V _a2052, V _a2053, V _a2054, V _a2055, V[] _rest2051) => {
return new Tup(((V)(((ToNum(Call(R_2004, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_2004, V.Undef)) - 0.4) * 2D))), ((V)(((ToNum(Call(R_2004, V.Undef)) - 0.5) * 2D))));
}, 0, "", true));
InvokeC(stars_2012, "forEach", ref _ic[354], Fn((V _arrowThis2064, int _argc2057, V d_2063, V _a2060, V _a2061, V _a2062, V[] _rest2058) => {
V p0_2065 = default;
V n0_2066 = default;
{ Tup _t2067 = CallT(gp_2007, V.Undef, d_2063).Listed();
p0_2065 = _t2067.Get(0);
n0_2066 = _t2067.Get(1);
}
Call(spot_28, V.Undef, STr_2009, p0_2065, n0_2066, ((V)(0.13)), ((V)(0.13)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis2075, int _argc2068, V i_2074, V _a2071, V _a2072, V _a2073, V[] _rest2069) => {
Tup a_2076 = default;
Tup b_2077 = default;
a_2076 = CallT(gp_2007, V.Undef, GetIdx(stars_2012, (ToNum(i_2074) * 3D)));
b_2077 = CallT(gp_2007, V.Undef, GetIdx(stars_2012, ((ToNum(i_2074) * 3D) + 1D)));
InvokeC(CN_2010, "line", ref _ic[355], Arr(a_2076.Get(0), b_2077.Get(0)), Arr(a_2076.Get(1), b_2077.Get(1)), ((V)(0.08)));
return default;
}, 1, "", true));
{
V p0_2078 = default;
V n0_2079 = default;
{ Tup _t2080 = CallT(gp_2007, V.Undef, Arr(((V)((-0.5))), ((V)(0.72)), ((V)(0.45)))).Listed();
p0_2078 = _t2080.Get(0);
n0_2079 = _t2080.Get(1);
}
Call(spot_28, V.Undef, HL_2011, p0_2078, n0_2079, ((V)(1.4)), ((V)(0.8)), ((V)(0.6)), ((V)(12D)));
}
Call(on_2003, V.Undef, SP_2006, Arr(ML_2008, CN_2010, STr_2009, HL_2011));
DL_2013 = Call(disc_16, V.Undef, ((V)(SXc_77)), ((V)(SYc_78)), ((V)(zf_1763)), ((V)(3.6)), ((V)(0.3)), ((V)("#fbf6ea")), NewObj(1).Put("n", ((V)(24D))).V);
TK_2014 = Call(dec_27, V.Undef, ((V)("#2a2a30")));
BZ_2015 = Call(dec_27, V.Undef, ((V)("#e2b14a")));
zz_2016 = (zf_1763 + 0.31);
Call(on_2003, V.Undef, SP_2006, Arr(DL_2013), Z3_60);
Call(rep_35, V.Undef, ((V)(12D)), Fn((V _arrowThis2088, int _argc2081, V i_2087, V _a2084, V _a2085, V _a2086, V[] _rest2082) => {
double a_2089 = 0;
double r0_2090 = 0;
a_2089 = (((ToNum(i_2087) / 12D) * 2D) * PI_22);
r0_2090 = (NumTruthy((ToNum(i_2087) % 3D)) ? 2.9 : 2.5);
InvokeC(TK_2014, "line", ref _ic[356], Arr(Arr(((V)((SXc_77 + (FdLibm.Sin(a_2089) * r0_2090)))), ((V)((SYc_78 + (FdLibm.Cos(a_2089) * r0_2090)))), ((V)(zz_2016))), Arr(((V)((SXc_77 + (FdLibm.Sin(a_2089) * 3.25)))), ((V)((SYc_78 + (FdLibm.Cos(a_2089) * 3.25)))), ((V)(zz_2016)))), Z3_60, ((V)((NumTruthy((ToNum(i_2087) % 3D)) ? 0.16 : 0.32))));
return default;
}, 1, "", true));
InvokeC(BZ_2015, "line", ref _ic[357], Call(rep_35, V.Undef, ((V)(41D)), FnTup((V _arrowThis2098, int _argc2091, V i_2097, V _a2094, V _a2095, V _a2096, V[] _rest2092) => {
double a_2099 = 0;
a_2099 = (((ToNum(i_2097) / 40D) * 2D) * PI_22);
return new Tup(((V)((SXc_77 + (FdLibm.Cos(a_2099) * 3.55)))), ((V)((SYc_78 + (FdLibm.Sin(a_2099) * 3.55)))), ((V)(zz_2016)));
return default;
}, 1, "", true)), Z3_60, ((V)(0.36)));
Call(on_2003, V.Undef, DL_2013, Arr(TK_2014, BZ_2015));
return o_2002;
return default;
}, 0, "build", true)).Put("wrap", Fn((V _arrowThis2108, int _argc2100, V p_2106, V s_2107, V _a2104, V _a2105, V[] _rest2101) => {
double k_2109 = 0;
V RS_2110 = default;
V O_2111 = default;
V o0_2112 = default;
JsStrBuf hd_2113 = null;
k_2109 = ((ToNum(CallT(p_2106, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_2106, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(CA_26));
RS_2110 = Call(ringsSVG_82, V.Undef, p_2106, ((V)(k_2109)));
O_2111 = Arr(((V)(SXc_77)), ((V)(SYc_78)), ((V)((zf_1763 + 0.35))));
o0_2112 = CallSpread(p_2106, V.Undef, new ArrBuilder().Spread(O_2111).V);
hd_2113 = JsStrBuf.Local("");
if (((ToNum(CallT(p_2106, V.Undef, GetIdx(O_2111, 0D), GetIdx(O_2111, 1D), Add(GetIdx(O_2111, 2D), ((V)(1D)))).Get(1)) - ToNum(GetIdx(o0_2112, 1D))) > 0.002)) {
V mtx_2114 = default;
V M_2115 = default;
V hand_2116 = default;
mtx_2114 = Fn((V _arrowThis2125, int _argc2117, V a_2123, V b_2124, V _a2121, V _a2122, V[] _rest2118) => {
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetIdx(a_2123, 0D)) - ToNum(GetIdx(o0_2112, 0D))))), ((V)((ToNum(GetIdx(a_2123, 1D)) - ToNum(GetIdx(o0_2112, 1D))))), ((V)((ToNum(GetIdx(b_2124, 0D)) - ToNum(GetIdx(o0_2112, 0D))))), ((V)((ToNum(GetIdx(b_2124, 1D)) - ToNum(GetIdx(o0_2112, 1D))))), GetIdx(o0_2112, 0D), GetIdx(o0_2112, 1D)), "map", ref _ic[358], Fn((V _arrowThis2133, int _argc2126, V v_2132, V _a2129, V _a2130, V _a2131, V[] _rest2127) => {
return ((V)((Round((ToNum(v_2132) * 10000D)) / 10000D)));
}, 1, "", true)), "join", ref _ic[359], ((V)(" ")))).S(")").End()));
}, 2, "", true);
M_2115 = Call(mtx_2114, V.Undef, Call(p_2106, V.Undef, Add(GetIdx(O_2111, 0D), ((V)(1D))), GetIdx(O_2111, 1D), GetIdx(O_2111, 2D)), Call(p_2106, V.Undef, GetIdx(O_2111, 0D), ((V)((ToNum(GetIdx(O_2111, 1D)) - 1D))), GetIdx(O_2111, 2D)));
hand_2116 = Fn((V _arrowThis2144, int _argc2134, V L_2140, V w_2141, V col_2142, V d_2143, V[] _rest2135) => {
return ((V)(JsStrBuf.Begin().S("<line x1=\"0\" y1=\"0.4\" x2=\"0\" y2=\"").N((-ToNum(L_2140))).S("\" stroke=\"").V(col_2142).S("\" stroke-width=\"").V(w_2141).S("\" stroke-linecap=\"round\"><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"").V(d_2143).S("s\" repeatCount=\"indefinite\"/></line>").End()));
}, 4, "", true);
hd_2113.Set(JsStrBuf.Begin().S("<g transform=\"").V(M_2115).S("\">").V(Call(hand_2116, V.Undef, ((V)(1.8)), ((V)(0.34)), ((V)("#1f2230")), ((V)(120D)))).V(Call(hand_2116, V.Undef, ((V)(2.7)), ((V)(0.22)), ((V)("#1f2230")), ((V)(12D)))).V(Call(hand_2116, V.Undef, ((V)(2.9)), ((V)(0.1)), ((V)("#c8303a")), ((V)(3D)))).S("<circle r=\"0.32\" fill=\"#c9a24a\"/></g>").End());
}
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(bobA_44, V.Undef, Call(f1_20, V.Undef, ((V)((2.2 * k_2109)))), ((V)(3.4)))).V(GetC(RS_2110, "b", ref _ic[360])).V(s_2107).S(hd_2113.Str).V(GetC(RS_2110, "f", ref _ic[361])).S("</g>").End()));
return default;
}, 2, "wrap", true)).V)).Put("fx", Fn((V _arrowThis2152, int _argc2145, V c_2151, V _a2148, V _a2149, V _a2150, V[] _rest2146) => {
V p_2153 = default;
V k_2154 = default;
Tup top_2155 = default;
V q0_2156 = default;
V q1_2157 = default;
V q2_2158 = default;
V q3_2159 = default;
JsStrBuf f_2160 = null;
p_2153 = GetC(c_2151, "p", ref _ic[362]);
k_2154 = GetC(c_2151, "k", ref _ic[363]);
top_2155 = CallT(p_2153, V.Undef, ((V)(SXc_77)), ((V)(6.3)), ((V)(0D)));
q0_2156 = Call(p_2153, V.Undef, ((V)((SXc_77 - 5.5))), ((V)(6.3)), ((V)(0D)));
q1_2157 = Call(p_2153, V.Undef, ((V)((SXc_77 + 5.5))), ((V)(6.3)), ((V)(0D)));
q2_2158 = Call(p_2153, V.Undef, ((V)((SXc_77 + 3D))), ((V)(((SYc_78 - SRc_79) - 1D))), ((V)(0D)));
q3_2159 = Call(p_2153, V.Undef, ((V)((SXc_77 - 3D))), ((V)(((SYc_78 - SRc_79) - 1D))), ((V)(0D)));
f_2160 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(Arr(q0_2156, q1_2157, q2_2158, q3_2159), "map", ref _ic[364], Fn((V _arrowThis2168, int _argc2161, V q_2167, V _a2164, V _a2165, V _a2166, V[] _rest2162) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetIdx(q_2167, 0D))).S(" ").V(Call(f1_20, V.Undef, GetIdx(q_2167, 1D))).End()));
}, 1, "", true)), "join", ref _ic[365], ((V)("L")))).S("Z\" fill=\"url(#q26bm)\" opacity=\"0.5\"><animate attributeName=\"opacity\" values=\"0.25;0.6;0.25\" dur=\"3.4s\" repeatCount=\"indefinite\"/></path>").End());
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis2176, int _argc2169, V i_2175, V _a2172, V _a2173, V _a2174, V[] _rest2170) => {
f_2160.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, top_2155.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, top_2155.Get(1))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((3D * ToNum(k_2154)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)(((3D * ToNum(k_2154)) * ToNum(SA_25)))))).S("\" fill=\"none\" stroke=\"#9fe6ff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(k_2154)))))).S("\" opacity=\"0\"><animate attributeName=\"rx\" values=\"").V(Call(f1_20, V.Undef, ((V)((2D * ToNum(k_2154)))))).S(";").V(Call(f1_20, V.Undef, ((V)((8D * ToNum(k_2154)))))).S("\" dur=\"2.4s\" begin=\"").N(((-ToNum(i_2175)) * 1.2)).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"").V(Call(f1_20, V.Undef, ((V)(((2D * ToNum(k_2154)) * ToNum(SA_25)))))).S(";").V(Call(f1_20, V.Undef, ((V)(((8D * ToNum(k_2154)) * ToNum(SA_25)))))).S("\" dur=\"2.4s\" begin=\"").N(((-ToNum(i_2175)) * 1.2)).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"2.4s\" begin=\"").N(((-ToNum(i_2175)) * 1.2)).S("s\" repeatCount=\"indefinite\"/></ellipse>");
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis2184, int _argc2177, V i_2183, V _a2180, V _a2181, V _a2182, V[] _rest2178) => {
Tup s_2185 = default;
s_2185 = CallT(p_2153, V.Undef, ((V)(((MXc_80 + 2D) + ((ToNum(i_2183) - 1D) * 2.4)))), ((V)((12D + (ToNum(i_2183) * 1.4)))), ((V)(5.2)));
f_2160.S("<circle cx=\"").V(Call(f1_20, V.Undef, s_2185.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, s_2185.Get(1))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.45 * ToNum(k_2154)))))).S("\" fill=\"#ffffff\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;1;0;0\" dur=\"2.6s\" begin=\"").N(((-ToNum(i_2183)) * 0.85)).S("s\" repeatCount=\"indefinite\"/></circle>");
return default;
}, 1, "", true));
return NewObj(3).Put("defs", ((V)("<linearGradient id=\"q26bm\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#9fe6ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#9fe6ff\" stop-opacity=\"0\"/></linearGradient>"))).Put("under", ((V)(""))).Put("front", ((V)(f_2160.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
fruitDecor_83 = Fn((V _arrowThis2198, int _argc2186, V D_2192, V f_2193, V R_2194, V n_2195, V[] _rest2187) => {
V r0_2196 = default;
V r1_2197 = default;
r0_2196 = (_argc2186 > 4 ? _rest2187[0] : V.Undef);
r1_2197 = (_argc2186 > 5 ? _rest2187[1] : V.Undef);
return Call(rep_35, V.Undef, n_2195, Fn((V _arrowThis2205, int _argc2199, V _a2201, V _a2202, V _a2203, V _a2204, V[] _rest2200) => {
V p0_2206 = default;
V n0_2207 = default;
{ Tup _t2208 = CallT(f_2193, V.Undef, Arr(((V)(((ToNum(Call(R_2194, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_2194, V.Undef)) - 0.2) * 2D))), ((V)(((ToNum(Call(R_2194, V.Undef)) - 0.5) * 2D))))).Listed();
p0_2206 = _t2208.Get(0);
n0_2207 = _t2208.Get(1);
}
Call(spot_28, V.Undef, D_2192, p0_2206, n0_2207, Add(r0_2196, ((V)((ToNum(Call(R_2194, V.Undef)) * (ToNum(r1_2197) - ToNum(r0_2196)))))), ((V)((ToNum(Add(r0_2196, ((V)((ToNum(Call(R_2194, V.Undef)) * (ToNum(r1_2197) - ToNum(r0_2196))))))) * 0.8))), ((V)((ToNum(Call(R_2194, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
}, 6, "", true);
leaf_84 = FnTup((V _arrowThis2221, int _argc2209, V c_2215, V d_2216, V sd_2217, V L_2218, V[] _rest2210) => {
V n_2222 = default;
V Q_2223 = default;
V A_2224 = default;
V B2_2225 = default;
V V_2226 = default;
V W_2219 = default;
V col_2220 = default;
W_2219 = (_argc2209 > 4 ? _rest2210[0] : V.Undef);
col_2220 = (_argc2209 > 5 ? _rest2210[1] : V.Undef);
n_2222 = Call(nz_57, V.Undef, Call(cr_56, V.Undef, d_2216, sd_2217));
Q_2223 = InvokeC(Call(rep_35, V.Undef, ((V)(14D)), FnTup((V _arrowThis2243, int _argc2236, V i_2242, V _a2239, V _a2240, V _a2241, V[] _rest2237) => {
double t_2244 = 0;
t_2244 = (ToNum(i_2242) / 13D);
return CallT(add_53, V.Undef, c_2215, Call(add_53, V.Undef, Call(mul_55, V.Undef, d_2216, ((V)((ToNum(L_2218) * t_2244)))), Call(mul_55, V.Undef, sd_2217, ((V)(((ToNum(W_2219) * FdLibm.Sin((t_2244 * PI_22))) * (0.9 + (0.1 * FdLibm.Sin((t_2244 * 9D))))))))));
return default;
}, 1, "", true)), "concat", ref _ic[366], Call(rep_35, V.Undef, ((V)(12D)), FnTup((V _arrowThis2234, int _argc2227, V i_2233, V _a2230, V _a2231, V _a2232, V[] _rest2228) => {
double t_2235 = 0;
t_2235 = (1D - (ToNum(Add(i_2233, ((V)(1D)))) / 13D));
return CallT(add_53, V.Undef, c_2215, Call(add_53, V.Undef, Call(mul_55, V.Undef, d_2216, ((V)((ToNum(L_2218) * t_2235)))), Call(mul_55, V.Undef, sd_2217, ((V)(((-ToNum(W_2219)) * FdLibm.Sin((t_2235 * PI_22))))))));
return default;
}, 1, "", true)));
A_2224 = Call(dec_27, V.Undef, col_2220);
B2_2225 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, col_2220, ((V)(0.8))));
V_2226 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, col_2220, ((V)("#ffffff")), ((V)(0.35))), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(A_2224, "poly", ref _ic[367], Q_2223, n_2222);
InvokeC(B2_2225, "poly", ref _ic[370], InvokeC(InvokeC(Q_2223, "slice", ref _ic[368]), "reverse", ref _ic[369]), Call(mul_55, V.Undef, n_2222, ((V)((-1D)))));
InvokeC(V_2226, "line", ref _ic[371], Arr(c_2215, Call(add_53, V.Undef, c_2215, Call(mul_55, V.Undef, d_2216, ((V)((ToNum(L_2218) * 0.92)))))), n_2222, ((V)(Max(0.1, (ToNum(W_2219) * 0.12)))));
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis2252, int _argc2245, V i_2251, V _a2248, V _a2249, V _a2250, V[] _rest2246) => {
double t_2253 = 0;
V b_2254 = default;
t_2253 = (0.25 + (ToNum(i_2251) * 0.22));
b_2254 = Call(add_53, V.Undef, c_2215, Call(mul_55, V.Undef, d_2216, ((V)((ToNum(L_2218) * t_2253)))));
InvokeC(V_2226, "line", ref _ic[372], Arr(b_2254, Call(add_53, V.Undef, b_2254, Call(add_53, V.Undef, Call(mul_55, V.Undef, d_2216, ((V)((ToNum(L_2218) * 0.12)))), Call(mul_55, V.Undef, sd_2217, ((V)((ToNum(W_2219) * 0.6))))))), n_2222, ((V)(0.08)));
InvokeC(V_2226, "line", ref _ic[373], Arr(b_2254, Call(add_53, V.Undef, b_2254, Call(add_53, V.Undef, Call(mul_55, V.Undef, d_2216, ((V)((ToNum(L_2218) * 0.12)))), Call(mul_55, V.Undef, sd_2217, ((V)(((-ToNum(W_2219)) * 0.6))))))), n_2222, ((V)(0.08)));
return default;
}, 1, "", true));
return new Tup(A_2224, B2_2225, V_2226);
return default;
}, 6, "", true);
mkFruit_85 = Fn((V _arrowThis2269, int _argc2255, V o_2261, V on_2262, V R_2263, V kind_2264, V[] _rest2256) => {
V x_2265 = default;
V y0_2266 = default;
V z_2267 = default;
V r_2268 = default;
x_2265 = (_argc2255 > 4 ? _rest2256[0] : V.Undef);
y0_2266 = (_argc2255 > 5 ? _rest2256[1] : V.Undef);
z_2267 = (_argc2255 > 6 ? _rest2256[2] : V.Undef);
r_2268 = (_argc2255 > 7 ? _rest2256[3] : V.Undef);
if (SEqS(kind_2264, "apple")) {
double sy_2270 = 0;
V A_2271 = default;
V c_2272 = default;
V f_2273 = default;
V ST_2274 = default;
V LT_2275 = default;
V HL_2276 = default;
V DP_2277 = default;
V sT_2278 = default;
sy_2270 = 0.9;
A_2271 = Call(ball_12, V.Undef, x_2265, y0_2266, z_2267, r_2268, ((V)("#c42f2c")), NewObj(4).Put("sy", ((V)(sy_2270))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).Put("mat", ((V)("pl"))).V);
c_2272 = Arr(x_2265, Add(y0_2266, ((V)((ToNum(r_2268) * sy_2270)))), z_2267);
f_2273 = Call(eS_64, V.Undef, c_2272, r_2268, ((V)((ToNum(r_2268) * sy_2270))), r_2268);
ST_2274 = Call(dec_27, V.Undef, ((V)("#f0b040")), NewObj(1).Put("op", ((V)(0.35))).V);
LT_2275 = Call(dec_27, V.Undef, ((V)("#ffe8b0")), NewObj(1).Put("op", ((V)(0.7))).V);
HL_2276 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.5))).V);
DP_2277 = Call(dec_27, V.Undef, ((V)("#6a1a14")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(o_2261, "push", ref _ic[374], A_2271);
Call(rep_35, V.Undef, ((V)(12D)), Fn((V _arrowThis2286, int _argc2279, V i_2285, V _a2282, V _a2283, V _a2284, V[] _rest2280) => {
double a_2287 = 0;
a_2287 = ((((ToNum(i_2285) / 12D) * 2D) * PI_22) + (ToNum(Call(R_2263, V.Undef)) * 0.2));
Call(lineOn_65, V.Undef, ST_2274, Fn((V _arrowThis2295, int _argc2288, V t_2294, V _a2291, V _a2292, V _a2293, V[] _rest2289) => {
return Call(f_2273, V.Undef, Arr(((V)((FdLibm.Cos(a_2287) * FdLibm.Sin((0.25 + (ToNum(t_2294) * 2.4)))))), ((V)(FdLibm.Cos((0.25 + (ToNum(t_2294) * 2.4))))), ((V)((FdLibm.Sin(a_2287) * FdLibm.Sin((0.25 + (ToNum(t_2294) * 2.4))))))));
}, 1, "", true), ((V)(8D)), ((V)(0.35)), ((V)(1D)));
return default;
}, 1, "", true));
Call(fruitDecor_83, V.Undef, LT_2275, f_2273, R_2263, ((V)(14D)), ((V)(0.05)), ((V)(0.08)));
{
V p0_2296 = default;
V n0_2297 = default;
{ Tup _t2298 = CallT(f_2273, V.Undef, Arr(((V)((-0.5))), ((V)(0.65)), ((V)(0.45)))).Listed();
p0_2296 = _t2298.Get(0);
n0_2297 = _t2298.Get(1);
}
Call(spot_28, V.Undef, HL_2276, p0_2296, n0_2297, ((V)((ToNum(r_2268) * 0.32))), ((V)((ToNum(r_2268) * 0.2))), ((V)(0.6)), ((V)(10D)));
}
Call(spot_28, V.Undef, DP_2277, Arr(x_2265, ((V)((ToNum(Add(GetIdx(c_2272, 1D), ((V)((ToNum(r_2268) * sy_2270))))) - 0.15))), z_2267), Y3_59, ((V)((ToNum(r_2268) * 0.22))), ((V)((ToNum(r_2268) * 0.22))), ((V)(0D)), ((V)(10D)));
sT_2278 = Arr(x_2265, ((V)((ToNum(Add(GetIdx(c_2272, 1D), ((V)((ToNum(r_2268) * sy_2270))))) - 0.2))), z_2267);
Call(on_2262, V.Undef, A_2271, InvokeC(Arr(ST_2274, LT_2275, HL_2276, DP_2277, Call(rod_36, V.Undef, sT_2278, Call(add_53, V.Undef, sT_2278, Arr(((V)(0.4)), ((V)(1.8)), ((V)(0.2)))), ((V)(0.16)), ((V)("#5a3a1a")), NewObj(1).Put("n", ((V)(5D))).V)), "concat", ref _ic[375], Call(leaf_84, V.Undef, Call(add_53, V.Undef, sT_2278, Arr(((V)(0.35)), ((V)(1.3)), ((V)(0.15)))), Call(nz_57, V.Undef, Arr(((V)(0.8)), ((V)(0.35)), ((V)(0.3)))), Call(nz_57, V.Undef, Arr(((V)((-0.3))), ((V)(0D)), ((V)(0.9)))), ((V)(2.6)), ((V)(0.9)), ((V)("#4f8a2e")))));
return A_2271;
}
if (SEqS(kind_2264, "orange")) {
V A_2299 = default;
V c_2300 = default;
V f_2301 = default;
V P1_2302 = default;
V P2_2303 = default;
V HL_2304 = default;
V NV_2305 = default;
V tp_2306 = default;
A_2299 = Call(ball_12, V.Undef, x_2265, y0_2266, z_2267, r_2268, ((V)("#f08a1e")), NewObj(4).Put("sy", ((V)(0.95))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).Put("mat", ((V)("pl"))).V);
c_2300 = Arr(x_2265, Add(y0_2266, ((V)((ToNum(r_2268) * 0.95)))), z_2267);
f_2301 = Call(eS_64, V.Undef, c_2300, r_2268, ((V)((ToNum(r_2268) * 0.95))), r_2268);
P1_2302 = Call(dec_27, V.Undef, ((V)("#d07214")), NewObj(1).Put("op", ((V)(0.3))).V);
P2_2303 = Call(dec_27, V.Undef, ((V)("#ffc070")), NewObj(1).Put("op", ((V)(0.3))).V);
HL_2304 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.45))).V);
NV_2305 = Call(dec_27, V.Undef, ((V)("#6a7a2a")));
InvokeC(o_2261, "push", ref _ic[376], A_2299);
Call(fruitDecor_83, V.Undef, P1_2302, f_2301, R_2263, ((V)(34D)), ((V)(0.05)), ((V)(0.08)));
Call(fruitDecor_83, V.Undef, P2_2303, f_2301, R_2263, ((V)(12D)), ((V)(0.04)), ((V)(0.06)));
{
V p0_2307 = default;
V n0_2308 = default;
{ Tup _t2309 = CallT(f_2301, V.Undef, Arr(((V)((-0.5))), ((V)(0.6)), ((V)(0.5)))).Listed();
p0_2307 = _t2309.Get(0);
n0_2308 = _t2309.Get(1);
}
Call(spot_28, V.Undef, HL_2304, p0_2307, n0_2308, ((V)((ToNum(r_2268) * 0.3))), ((V)((ToNum(r_2268) * 0.18))), ((V)(0.6)), ((V)(10D)));
}
tp_2306 = Arr(x_2265, Add(Add(GetIdx(c_2300, 1D), ((V)((ToNum(r_2268) * 0.95)))), ((V)(0.02))), z_2267);
InvokeC(NV_2305, "poly", ref _ic[377], Call(rep_35, V.Undef, ((V)(10D)), FnTup((V _arrowThis2317, int _argc2310, V i_2316, V _a2313, V _a2314, V _a2315, V[] _rest2311) => {
double a_2318 = 0;
double rr_2319 = 0;
a_2318 = (((ToNum(i_2316) / 10D) * 2D) * PI_22);
rr_2319 = (NumTruthy((ToNum(i_2316) % 2D)) ? 0.25 : 0.6);
return CallT(add_53, V.Undef, tp_2306, Arr(((V)((FdLibm.Cos(a_2318) * rr_2319))), ((V)(0D)), ((V)((FdLibm.Sin(a_2318) * rr_2319)))));
return default;
}, 1, "", true)), Y3_59);
Call(on_2262, V.Undef, A_2299, Arr(P1_2302, P2_2303, HL_2304, NV_2305));
return A_2299;
}
if (SEqS(kind_2264, "lemon")) {
V A_2320 = default;
V c_2321 = default;
V f_2322 = default;
V P1_2323 = default;
V HL_2324 = default;
A_2320 = Call(ball_12, V.Undef, x_2265, y0_2266, z_2267, r_2268, ((V)("#f4d43a")), NewObj(5).Put("sy", ((V)(0.88))).Put("sz", ((V)(1.22))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).Put("mat", ((V)("pl"))).V);
c_2321 = Arr(x_2265, Add(y0_2266, ((V)((ToNum(r_2268) * 0.88)))), z_2267);
f_2322 = Call(eS_64, V.Undef, c_2321, r_2268, ((V)((ToNum(r_2268) * 0.88))), ((V)((ToNum(r_2268) * 1.22))));
P1_2323 = Call(dec_27, V.Undef, ((V)("#d8b020")), NewObj(1).Put("op", ((V)(0.3))).V);
HL_2324 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(o_2261, "push", ref _ic[378], A_2320);
Call(fruitDecor_83, V.Undef, P1_2323, f_2322, R_2263, ((V)(26D)), ((V)(0.04)), ((V)(0.07)));
{
V p0_2325 = default;
V n0_2326 = default;
{ Tup _t2327 = CallT(f_2322, V.Undef, Arr(((V)((-0.5))), ((V)(0.65)), ((V)(0.4)))).Listed();
p0_2325 = _t2327.Get(0);
n0_2326 = _t2327.Get(1);
}
Call(spot_28, V.Undef, HL_2324, p0_2325, n0_2326, ((V)((ToNum(r_2268) * 0.3))), ((V)((ToNum(r_2268) * 0.2))), ((V)(0.3)), ((V)(10D)));
}
Call(on_2262, V.Undef, A_2320, Arr(P1_2323, HL_2324, Call(ball_12, V.Undef, x_2265, ((V)((ToNum(GetIdx(c_2321, 1D)) - 0.6))), Add(z_2267, ((V)((ToNum(r_2268) * 1.18)))), ((V)(0.75)), ((V)("#e8c42a")), NewObj(5).Put("sz", ((V)(1.3))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("mat", ((V)("pl"))).Put("noOut", ((V)(1D))).V), Call(ball_12, V.Undef, x_2265, ((V)((ToNum(GetIdx(c_2321, 1D)) - 0.6))), ((V)((ToNum(z_2267) - (ToNum(r_2268) * 1.18)))), ((V)(0.7)), ((V)("#e8c42a")), NewObj(5).Put("sz", ((V)(1.3))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("mat", ((V)("pl"))).Put("noOut", ((V)(1D))).V)));
return A_2320;
}
if (SEqS(kind_2264, "pear")) {
V A_2328 = default;
V c_2329 = default;
V f_2330 = default;
V SPk_2331 = default;
V BLs_2332 = default;
V HL_2333 = default;
V T_2334 = default;
V tc_2335 = default;
V ft_2336 = default;
V sT_2337 = default;
A_2328 = Call(ball_12, V.Undef, x_2265, y0_2266, z_2267, r_2268, ((V)("#a8c84a")), NewObj(4).Put("sy", ((V)(0.92))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).Put("mat", ((V)("pl"))).V);
c_2329 = Arr(x_2265, Add(y0_2266, ((V)((ToNum(r_2268) * 0.92)))), z_2267);
f_2330 = Call(eS_64, V.Undef, c_2329, r_2268, ((V)((ToNum(r_2268) * 0.92))), r_2268);
SPk_2331 = Call(dec_27, V.Undef, ((V)("#7a5a2a")), NewObj(1).Put("op", ((V)(0.35))).V);
BLs_2332 = Call(dec_27, V.Undef, ((V)("#d8603a")), NewObj(1).Put("op", ((V)(0.3))).V);
HL_2333 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.45))).V);
InvokeC(o_2261, "push", ref _ic[379], A_2328);
T_2334 = Call(ball_12, V.Undef, ((V)((ToNum(x_2265) - 0.2))), Add(y0_2266, ((V)((ToNum(r_2268) * 1.35)))), Add(z_2267, ((V)(0.1))), ((V)((ToNum(r_2268) * 0.62))), ((V)("#b2cc52")), NewObj(3).Put("k", ((V)(5D))).Put("n", ((V)(14D))).Put("mat", ((V)("pl"))).V);
tc_2335 = Arr(((V)((ToNum(x_2265) - 0.2))), Add(Add(y0_2266, ((V)((ToNum(r_2268) * 1.35)))), ((V)((ToNum(r_2268) * 0.62)))), Add(z_2267, ((V)(0.1))));
ft_2336 = Call(eS_64, V.Undef, tc_2335, ((V)((ToNum(r_2268) * 0.62))), ((V)((ToNum(r_2268) * 0.62))), ((V)((ToNum(r_2268) * 0.62))));
Call(fruitDecor_83, V.Undef, SPk_2331, f_2330, R_2263, ((V)(14D)), ((V)(0.04)), ((V)(0.07)));
Call(fruitDecor_83, V.Undef, SPk_2331, ft_2336, R_2263, ((V)(6D)), ((V)(0.04)), ((V)(0.06)));
{
V p0_2338 = default;
V n0_2339 = default;
V p1_2340 = default;
V n1_2341 = default;
{ Tup _t2342 = CallT(f_2330, V.Undef, Arr(((V)(0.6)), ((V)(0.3)), ((V)(0.7)))).Listed();
p0_2338 = _t2342.Get(0);
n0_2339 = _t2342.Get(1);
}
Call(spot_28, V.Undef, BLs_2332, p0_2338, n0_2339, ((V)((ToNum(r_2268) * 0.5))), ((V)((ToNum(r_2268) * 0.4))), ((V)(0.4)), ((V)(12D)));
{ Tup _t2343 = CallT(f_2330, V.Undef, Arr(((V)((-0.6))), ((V)(0.5)), ((V)(0.5)))).Listed();
p1_2340 = _t2343.Get(0);
n1_2341 = _t2343.Get(1);
}
Call(spot_28, V.Undef, HL_2333, p1_2340, n1_2341, ((V)((ToNum(r_2268) * 0.28))), ((V)((ToNum(r_2268) * 0.18))), ((V)(0.6)), ((V)(10D)));
}
sT_2337 = Arr(GetIdx(tc_2335, 0D), Add(GetIdx(tc_2335, 1D), ((V)((ToNum(r_2268) * 0.6)))), GetIdx(tc_2335, 2D));
Call(on_2262, V.Undef, A_2328, Arr(SPk_2331, BLs_2332, HL_2333, T_2334));
Call(on_2262, V.Undef, T_2334, Arr(Call(rod_36, V.Undef, sT_2337, Call(add_53, V.Undef, sT_2337, Arr(((V)((-0.5))), ((V)(1.8)), ((V)(0D)))), ((V)(0.17)), ((V)("#5a3a1a")), NewObj(1).Put("n", ((V)(5D))).V)));
return A_2328;
}
return V.Null;
return default;
}, 8, "", true);
Set(N_21, "live26", Fn((V _arrowThis2351, int _argc2344, V S_2350, V _a2347, V _a2348, V _a2349, V[] _rest2345) => {
V B_2352 = default;
V D_2353 = default;
B_2352 = InvokeC(N_21, "live24", ref _ic[380], S_2350);
D_2353 = Object_assign(NewObj(0).V, B_2352);
Set(D_2353, "build", Fn((V _arrowThis2361, int _argc2354, V _a2356, V _a2357, V _a2358, V _a2359, V[] _rest2355) => {
V o_2362 = default;
V on_2363 = default;
V R_2364 = default;
double TY_2365 = 0;
double YT_2366 = 0;
double yb_2367 = 0;
V SW_2368 = default;
V HW_2369 = default;
V a_2360 = default;
a_2360 = RestArgs(0, _argc2354, _a2356, _a2357, _a2358, _a2359, _rest2355);
o_2362 = InvokeSpread(B_2352, "build", new ArrBuilder().Spread(a_2360).V);
on_2363 = Call(glue_33, V.Undef, o_2362);
R_2364 = Call(R0_34, V.Undef, ((V)("live26")));
TY_2365 = 26.4;
YT_2366 = (TY_2365 + 4D);
Call(drop_62, V.Undef, o_2362, Fn((V _arrowThis2377, int _argc2370, V S0_2376, V _a2373, V _a2374, V _a2375, V[] _rest2371) => {
return ((InvokeC(Arr(((V)("#5f9a4a")), ((V)("#7fb25a")), ((V)("#4f8a3e"))), "includes", ref _ic[382], GetC(S0_2376, "col", ref _ic[381])) is var _t2378 && !Truthy(_t2378) ? _t2378 : (!(Truthy(GetC(S0_2376, "par", ref _ic[383]))) ? V.True : V.False)) is var _t2379 && !Truthy(_t2379) ? _t2379 : (!(Truthy(GetC(S0_2376, "emit", ref _ic[384]))) ? V.True : V.False));
}, 1, "", true));
{
V BWl_2380 = default;
BWl_2380 = InvokeC(o_2362, "find", ref _ic[387], Fn((V _arrowThis2388, int _argc2381, V S0_2387, V _a2384, V _a2385, V _a2386, V[] _rest2382) => {
return ((SEqS(GetC(S0_2387, "col", ref _ic[385]), "#8a5a34") && !(Truthy(GetC(S0_2387, "par", ref _ic[386])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(BWl_2380)) {
V fam_2389 = default;
double g2_2390 = 0;
fam_2389 = New(G("Set"), Arr(BWl_2380));
g2_2390 = 1D;
while (NumTruthy(g2_2390)) {
g2_2390 = 0D;
InvokeC(o_2362, "forEach", ref _ic[393], Fn((V _arrowThis2398, int _argc2391, V S0_2397, V _a2394, V _a2395, V _a2396, V[] _rest2392) => {
if (Truthy(((GetC(S0_2397, "par", ref _ic[388]) is var _t2399 && !Truthy(_t2399) ? _t2399 : InvokeC(fam_2389, "has", ref _ic[390], GetC(S0_2397, "par", ref _ic[389]))) is var _t2400 && !Truthy(_t2400) ? _t2400 : (!(Truthy(InvokeC(fam_2389, "has", ref _ic[391], S0_2397))) ? V.True : V.False)))) {
InvokeC(fam_2389, "add", ref _ic[392], S0_2397);
g2_2390 = 1D;
}
return default;
}, 1, "", true));
}
InvokeC(fam_2389, "forEach", ref _ic[394], Fn((V _arrowThis2408, int _argc2401, V S0_2407, V _a2404, V _a2405, V _a2406, V[] _rest2402) => {
return Call(mvPts_61, V.Undef, S0_2407, FnTup((V _arrowThis2416, int _argc2409, V p_2415, V _a2412, V _a2413, V _a2414, V[] _rest2410) => {
return new Tup(((V)((26D + ((ToNum(GetIdx(p_2415, 0D)) - 26D) * 1.22)))), GetIdx(p_2415, 1D), ((V)(((-4D) + (ToNum(Add(GetIdx(p_2415, 2D), ((V)(4D)))) * 1.22)))));
}, 1, "", true));
}, 1, "", true));
}
}
yb_2367 = (TY_2365 + 8.4);
InvokeC(Arr(Arr(((V)("apple")), ((V)(22.6)), ((V)((-7.4)))), Arr(((V)("orange")), ((V)(29.4)), ((V)((-7.4)))), Arr(((V)("pear")), ((V)(22.6)), ((V)((-0.6)))), Arr(((V)("lemon")), ((V)(29.4)), ((V)((-0.6))))), "forEach", ref _ic[395], Fn((V _arrowThis2430, int _argc2417, V _a2419, V _a2420, V _a2421, V _a2422, V[] _rest2418) => {
V kd_2425 = default;
V x_2427 = default;
V z_2429 = default;
{ V _t2423 = ListOf(_a2419);
{ V _t2424 = GetIdx(_t2423, 0D);
kd_2425 = _t2424; }
{ V _t2426 = GetIdx(_t2423, 1D);
x_2427 = _t2426; }
{ V _t2428 = GetIdx(_t2423, 2D);
z_2429 = _t2428; }
}
return Call(mkFruit_85, V.Undef, o_2362, on_2363, R_2364, kd_2425, x_2427, ((V)(yb_2367)), z_2429, ((V)((SEqS(kd_2425, "lemon") ? 2.75 : 3.3))));
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis2438, int _argc2431, V j_2437, V _a2434, V _a2435, V _a2436, V[] _rest2432) => {
double yc_2439 = 0;
double zc_2440 = 0;
double xc_2441 = 0;
double rB_2442 = 0;
V BN_2443 = default;
V cb_2444 = default;
Tup L_2445 = default;
Tup xe_2446 = default;
V RGl_2447 = default;
V RGh_2448 = default;
V SPk_2449 = default;
yc_2439 = ((TY_2365 + 15.4) + (ToNum(j_2437) * 0.15));
zc_2440 = ((-4.6) + (ToNum(j_2437) * 0.25));
xc_2441 = (26D + (ToNum(j_2437) * 0.8));
rB_2442 = (1.3 - (ToNum(j_2437) * 0.08));
BN_2443 = Call(ball_12, V.Undef, ((V)(xc_2441)), ((V)(yc_2439)), ((V)(zc_2440)), ((V)(rB_2442)), ((V)((Truthy(j_2437) ? "#f2cf3e" : "#f6d84e"))), NewObj(6).Put("sx", ((V)(4.3))).Put("sy", ((V)(0.92))).Put("k", ((V)(5D))).Put("n", ((V)(14D))).Put("mat", ((V)("pl"))).Put("shine", ((V)(1D))).V);
cb_2444 = Fn((V _arrowThis2457, int _argc2450, V x_2456, V _a2453, V _a2454, V _a2455, V[] _rest2451) => {
return ((V)(((ToNum(x_2456) - xc_2441) * (ToNum(x_2456) - xc_2441))));
}, 1, "", true);
Call(mvPts_61, V.Undef, BN_2443, FnTup((V _arrowThis2465, int _argc2458, V p_2464, V _a2461, V _a2462, V _a2463, V[] _rest2459) => {
return new Tup(GetIdx(p_2464, 0D), Add(GetIdx(p_2464, 1D), ((V)((ToNum(Call(cb_2444, V.Undef, GetIdx(p_2464, 0D))) * 0.045)))), Add(GetIdx(p_2464, 2D), ((V)((ToNum(Call(cb_2444, V.Undef, GetIdx(p_2464, 0D))) * 0.02)))));
}, 1, "", true));
InvokeC(o_2362, "push", ref _ic[396], BN_2443);
L_2445 = CallT(bbS_52, V.Undef, BN_2443);
xe_2446 = new Tup(Add(L_2445.Get(0), ((V)(0.5))), ((V)((ToNum(L_2445.Get(1)) - 0.5))));
RGl_2447 = Call(dec_27, V.Undef, ((V)("#c8a028")), NewObj(1).Put("op", ((V)(0.55))).V);
RGh_2448 = Call(dec_27, V.Undef, ((V)("#fff4b0")), NewObj(1).Put("op", ((V)(0.6))).V);
SPk_2449 = Call(dec_27, V.Undef, ((V)("#7a5a20")), NewObj(1).Put("op", ((V)(0.45))).V);
InvokeC(RGl_2447, "line", ref _ic[397], Call(rep_35, V.Undef, ((V)(13D)), FnTup((V _arrowThis2473, int _argc2466, V i_2472, V _a2469, V _a2470, V _a2471, V[] _rest2467) => {
V x_2474 = default;
x_2474 = Add(xe_2446.Get(0), ((V)((((ToNum(xe_2446.Get(1)) - ToNum(xe_2446.Get(0))) * ToNum(i_2472)) / 12D))));
return new Tup(x_2474, ((V)(((yc_2439 + (rB_2442 * 1.82)) + (ToNum(Call(cb_2444, V.Undef, x_2474)) * 0.045)))), ((V)(((zc_2440 + (ToNum(Call(cb_2444, V.Undef, x_2474)) * 0.02)) + 0.15))));
return default;
}, 1, "", true)), Call(nz_57, V.Undef, Arr(((V)(0D)), ((V)(1D)), ((V)(0.3)))), ((V)(0.18)));
InvokeC(RGh_2448, "line", ref _ic[398], Call(rep_35, V.Undef, ((V)(13D)), FnTup((V _arrowThis2482, int _argc2475, V i_2481, V _a2478, V _a2479, V _a2480, V[] _rest2476) => {
V x_2483 = default;
x_2483 = Add(Add(xe_2446.Get(0), ((V)(1D))), ((V)(((((ToNum(xe_2446.Get(1)) - ToNum(xe_2446.Get(0))) - 2D) * ToNum(i_2481)) / 12D))));
return new Tup(x_2483, ((V)(((yc_2439 + (rB_2442 * 1.6)) + (ToNum(Call(cb_2444, V.Undef, x_2483)) * 0.045)))), ((V)(((zc_2440 + (ToNum(Call(cb_2444, V.Undef, x_2483)) * 0.02)) + (rB_2442 * 0.6)))));
return default;
}, 1, "", true)), Call(nz_57, V.Undef, Arr(((V)(0D)), ((V)(0.6)), ((V)(1D)))), ((V)(0.3)));
Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis2491, int _argc2484, V i_2490, V _a2487, V _a2488, V _a2489, V[] _rest2485) => {
double x_2492 = 0;
x_2492 = ((xc_2441 - 3.5) + (ToNum(i_2490) * 1.8));
Call(spot_28, V.Undef, SPk_2449, Arr(((V)(x_2492)), ((V)(((yc_2439 + (rB_2442 * 1.4)) + (ToNum(Call(cb_2444, V.Undef, ((V)(x_2492)))) * 0.045)))), ((V)(((zc_2440 + (ToNum(Call(cb_2444, V.Undef, ((V)(x_2492)))) * 0.02)) + (rB_2442 * 0.75))))), Call(nz_57, V.Undef, Arr(((V)(0D)), ((V)(0.5)), ((V)(1D)))), ((V)(0.18)), ((V)(0.12)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(on_2363, V.Undef, BN_2443, Arr(RGl_2447, RGh_2448, SPk_2449, Call(ball_12, V.Undef, Add(L_2445.Get(0), ((V)(0.2))), ((V)((((yc_2439 + (rB_2442 * 0.7)) + (ToNum(Call(cb_2444, V.Undef, L_2445.Get(0))) * 0.045)) - 0.4))), ((V)((zc_2440 + (ToNum(Call(cb_2444, V.Undef, L_2445.Get(0))) * 0.02)))), ((V)(0.5)), ((V)("#4a3014")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V), Call(ball_12, V.Undef, ((V)((ToNum(L_2445.Get(1)) - 0.3))), ((V)((((yc_2439 + (rB_2442 * 0.7)) + (ToNum(Call(cb_2444, V.Undef, L_2445.Get(1))) * 0.045)) - 0.2))), ((V)((zc_2440 + (ToNum(Call(cb_2444, V.Undef, L_2445.Get(1))) * 0.02)))), ((V)(0.45)), ((V)("#6a4a1a")), NewObj(3).Put("sx", ((V)(1.6))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V)));
return default;
}, 1, "", true));
InvokeC(o_2362, "forEach", ref _ic[404], Fn((V _arrowThis2500, int _argc2493, V S0_2499, V _a2496, V _a2497, V _a2498, V[] _rest2494) => {
if (Truthy(((((SEqN(GetC(S0_2499, "cv", ref _ic[399]), 0D) ? V.True : V.False) is var _t2501 && !Truthy(_t2501) ? _t2501 : GetC(S0_2499, "noOut", ref _ic[400])) is var _t2502 && !Truthy(_t2502) ? _t2502 : ((SEqS(GetC(S0_2499, "col", ref _ic[401]), "#3a1f0e") || SEqS(GetC(S0_2499, "col", ref _ic[402]), "#a06a3c")) ? V.True : V.False)) is var _t2503 && !Truthy(_t2503) ? _t2503 : (GeN(GetC(S0_2499, "op", ref _ic[403]), 0.45) ? V.True : V.False)))) {
Set(S0_2499, "op", ((V)(0.3)));
}
return default;
}, 1, "", true));
SW_2368 = Call(at_31, V.Undef, o_2362, Arr(((V)(40D)), ((V)((TY_2365 + 1.5))), ((V)(0D))), ((V)("#d9b07c")));
HW_2369 = (SW_2368 is var _t2512 && !Truthy(_t2512) ? _t2512 : InvokeC(o_2362, "find", ref _ic[407], Fn((V _arrowThis2511, int _argc2504, V S0_2510, V _a2507, V _a2508, V _a2509, V[] _rest2505) => {
return ((SEqS(GetC(S0_2510, "col", ref _ic[405]), "#6e4226") && SEq(GetC(S0_2510, "par", ref _ic[406]), SW_2368)) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(HW_2369)) {
V PO_2513 = default;
V RF_2514 = default;
V WH_2515 = default;
V inside_2516 = default;
V ED_2517 = default;
V EL_2518 = default;
PO_2513 = Call(dec_27, V.Undef, ((V)("#3a1f0e")), NewObj(1).Put("op", ((V)(0.28))).V);
RF_2514 = Call(dec_27, V.Undef, ((V)("#c08a58")), NewObj(1).Put("op", ((V)(0.35))).V);
WH_2515 = Call(dec_27, V.Undef, ((V)("#1a0c04")), NewObj(1).Put("op", ((V)(0.85))).V);
inside_2516 = Fn((V _arrowThis2527, int _argc2519, V x_2525, V z_2526, V _a2523, V _a2524, V[] _rest2520) => {
return (((Pow((System.Math.Abs(ToNum(x_2525)) / 52D), 3D) + Pow((System.Math.Abs(ToNum(z_2526)) / 22D), 2D)) < 1D) ? V.True : V.False);
}, 2, "", true);
Call(rep_35, V.Undef, ((V)(160D)), Fn((V _arrowThis2534, int _argc2528, V _a2530, V _a2531, V _a2532, V _a2533, V[] _rest2529) => {
double x_2535 = 0;
double z_2536 = 0;
x_2535 = ((ToNum(Call(R_2364, V.Undef)) - 0.5) * 104D);
z_2536 = ((ToNum(Call(R_2364, V.Undef)) - 0.5) * 44D);
if (!(Truthy(Call(inside_2516, V.Undef, ((V)(x_2535)), ((V)(z_2536)))))) {
return default;
}
InvokeC(PO_2513, "line", ref _ic[408], Arr(Arr(((V)(x_2535)), ((V)(YT_2366)), ((V)(z_2536))), Arr(((V)(((x_2535 + 0.5) + (ToNum(Call(R_2364, V.Undef)) * 0.8)))), ((V)(YT_2366)), ((V)((z_2536 + ((ToNum(Call(R_2364, V.Undef)) - 0.5) * 0.1)))))), Y3_59, ((V)(0.07)));
return default;
}, 0, "", true));
Call(rep_35, V.Undef, ((V)(26D)), Fn((V _arrowThis2543, int _argc2537, V _a2539, V _a2540, V _a2541, V _a2542, V[] _rest2538) => {
double x_2544 = 0;
double z_2545 = 0;
x_2544 = ((ToNum(Call(R_2364, V.Undef)) - 0.5) * 96D);
z_2545 = ((ToNum(Call(R_2364, V.Undef)) - 0.5) * 40D);
if (!(Truthy(Call(inside_2516, V.Undef, ((V)(x_2544)), ((V)(z_2545)))))) {
return default;
}
Call(spot_28, V.Undef, RF_2514, Arr(((V)(x_2544)), ((V)(YT_2366)), ((V)(z_2545))), Y3_59, ((V)((0.9 + (ToNum(Call(R_2364, V.Undef)) * 1.2)))), ((V)(0.18)), ((V)(0.05)), ((V)(6D)));
return default;
}, 0, "", true));
InvokeC(Arr(Arr(((V)((-26D))), ((V)(12D))), Arr(((V)(38D)), ((V)((-14D)))), Arr(((V)(8D)), ((V)(16D)))), "forEach", ref _ic[409], Fn((V _arrowThis2557, int _argc2546, V _a2548, V _a2549, V _a2550, V _a2551, V[] _rest2547) => {
V x_2554 = default;
V z_2556 = default;
{ V _t2552 = ListOf(_a2548);
{ V _t2553 = GetIdx(_t2552, 0D);
x_2554 = _t2553; }
{ V _t2555 = GetIdx(_t2552, 1D);
z_2556 = _t2555; }
}
return Call(spot_28, V.Undef, WH_2515, Arr(x_2554, ((V)(YT_2366)), z_2556), Y3_59, ((V)(0.32)), ((V)(0.28)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_2363, V.Undef, HW_2369, Arr(RF_2514, PO_2513, WH_2515));
ED_2517 = Call(dec_27, V.Undef, ((V)("#3a1f0e")), NewObj(1).Put("op", ((V)(0.45))).V);
EL_2518 = Call(dec_27, V.Undef, ((V)("#a87448")), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(GetC(HW_2369, "faces", ref _ic[411]), "forEach", ref _ic[412], Fn((V _arrowThis2565, int _argc2558, V F_2564, V _a2561, V _a2562, V _a2563, V[] _rest2559) => {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_2564, "n", ref _ic[410]), 1D))) < 0.3)) {
Call(hatch_46, V.Undef, Arr(ED_2517, EL_2518), F_2564, ((V)(0D)), ((V)(0.42)), ((V)(0.1)), NewObj(1).Put("sh", ((V)(0.98))).V);
}
return default;
}, 1, "", true));
Call(on_2363, V.Undef, HW_2369, Arr(ED_2517, EL_2518));
}
if (Truthy(SW_2368)) {
V SD_2566 = default;
V SL_2567 = default;
SD_2566 = Call(dec_27, V.Undef, ((V)("#a87a48")), NewObj(1).Put("op", ((V)(0.5))).V);
SL_2567 = Call(dec_27, V.Undef, ((V)("#f4dcb0")), NewObj(1).Put("op", ((V)(0.45))).V);
InvokeC(GetC(SW_2368, "faces", ref _ic[414]), "forEach", ref _ic[415], Fn((V _arrowThis2575, int _argc2568, V F_2574, V _a2571, V _a2572, V _a2573, V[] _rest2569) => {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_2574, "n", ref _ic[413]), 1D))) < 0.3)) {
Call(hatch_46, V.Undef, SD_2566, F_2574, ((V)(0D)), ((V)(0.7)), ((V)(0.12)), NewObj(1).Put("sh", ((V)(0.98))).V);
Call(hatch_46, V.Undef, SL_2567, F_2574, ((V)(((PI_22 / 2D) + 0.2))), ((V)(2.6)), ((V)(0.1)), NewObj(2).Put("sh", ((V)(0.95))).Put("ph", ((V)(1.1))).V);
}
return default;
}, 1, "", true));
Call(on_2363, V.Undef, SW_2368, Arr(SD_2566, SL_2567));
}
InvokeC(InvokeC(o_2362, "filter", ref _ic[422], Fn((V _arrowThis2618, int _argc2611, V S0_2617, V _a2614, V _a2615, V _a2616, V[] _rest2612) => {
return (((SEqS(GetC(S0_2617, "col", ref _ic[419]), "#232428") && !(Truthy(GetC(S0_2617, "par", ref _ic[420])))) ? V.True : V.False) is var _t2619 && !Truthy(_t2619) ? _t2619 : GetC(S0_2617, "pts", ref _ic[421]));
}, 1, "", true)), "forEach", ref _ic[423], Fn((V _arrowThis2583, int _argc2576, V S0_2582, V _a2579, V _a2580, V _a2581, V[] _rest2577) => {
V BRu_2584 = default;
V WLd_2585 = default;
Tup L_2586 = default;
BRu_2584 = Call(dec_27, V.Undef, ((V)("#6a6d74")), NewObj(1).Put("op", ((V)(0.45))).V);
WLd_2585 = Call(dec_27, V.Undef, ((V)("#4a4c52")), NewObj(1).Put("op", ((V)(0.85))).V);
L_2586 = CallT(bbS_52, V.Undef, S0_2582);
InvokeC(Call(sides_51, V.Undef, S0_2582, ((V)(1D))), "forEach", ref _ic[417], Fn((V _arrowThis2594, int _argc2587, V F_2593, V _a2590, V _a2591, V _a2592, V[] _rest2588) => {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_2593, "n", ref _ic[416]), 1D))) < 0.4)) {
Call(hatch_46, V.Undef, BRu_2584, F_2593, ((V)((((ToNum(L_2586.Get(3)) - ToNum(L_2586.Get(2))) > 10D) ? (PI_22 / 2D) : 0D))), ((V)(0.7)), ((V)(0.08)), NewObj(1).Put("sh", ((V)(0.96))).V);
}
return default;
}, 1, "", true));
if ((((ToNum(L_2586.Get(3)) - ToNum(L_2586.Get(2))) < 3D) && ((ToNum(L_2586.Get(5)) - ToNum(L_2586.Get(4))) > 30D))) {
InvokeC(Arr(Add(L_2586.Get(4), ((V)(1.6))), ((V)((ToNum(L_2586.Get(5)) - 1.6)))), "forEach", ref _ic[418], Fn((V _arrowThis2602, int _argc2595, V z_2601, V _a2598, V _a2599, V _a2600, V[] _rest2596) => {
return Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis2610, int _argc2603, V i_2609, V _a2606, V _a2607, V _a2608, V[] _rest2604) => {
return Call(spot_28, V.Undef, WLd_2585, Arr(((V)(((ToNum(Add(L_2586.Get(0), L_2586.Get(1))) / 2D) + 1.55))), Add(Add(L_2586.Get(2), ((V)(0.6))), ((V)((ToNum(i_2609) * 0.45)))), z_2601), X3_58, ((V)(0.4)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
}, 1, "", true));
}
Call(on_2363, V.Undef, S0_2582, Arr(BRu_2584, WLd_2585));
return default;
}, 1, "", true));
return o_2362;
return default;
}, 1, "", true));
return D_2353;
return default;
}, 1, "", true));
{
V lc0_2620 = default;
lc0_2620 = GetC(N_21, "luxCoffee", ref _ic[424]);
Set(N_21, "luxCoffee", Fn((V _arrowThis2628, int _argc2621, V S_2627, V _a2624, V _a2625, V _a2626, V[] _rest2622) => {
V B_2629 = default;
V D_2630 = default;
B_2629 = Call(lc0_2620, V.Undef, S_2627);
D_2630 = Object_assign(NewObj(0).V, B_2629);
Set(D_2630, "build", Fn((V _arrowThis2638, int _argc2631, V P_2637, V _a2634, V _a2635, V _a2636, V[] _rest2632) => {
V o_2639 = default;
V on_2640 = default;
V R_2641 = default;
V WAT_2642 = default;
V liq_2643 = default;
V VA_2644 = default;
o_2639 = InvokeC(B_2629, "build", ref _ic[425], P_2637);
on_2640 = Call(glue_33, V.Undef, o_2639);
R_2641 = Call(R0_34, V.Undef, ((V)("lux26")));
WAT_2642 = ((V)("#cfeaf6"));
InvokeC(o_2639, "forEach", ref _ic[428], Fn((V _arrowThis2652, int _argc2645, V S0_2651, V _a2648, V _a2649, V _a2650, V[] _rest2646) => {
Tup L_2653 = default;
double cx_2654 = 0;
double cz_2655 = 0;
if ((!SEq(GetC(S0_2651, "col", ref _ic[426]), GOLD_23) || !(Truthy(GetC(S0_2651, "pts", ref _ic[427]))))) {
return default;
}
L_2653 = CallT(bbS_52, V.Undef, S0_2651);
cx_2654 = (ToNum(Add(L_2653.Get(0), L_2653.Get(1))) / 2D);
cz_2655 = (ToNum(Add(L_2653.Get(4), L_2653.Get(5))) / 2D);
if ((((System.Math.Abs((ToNum(L_2653.Get(2)) - 3D)) < 0.3) && (System.Math.Abs((System.Math.Abs(cx_2654) - 46D)) < 1D)) && (System.Math.Abs((System.Math.Abs(cz_2655) - 22D)) < 1D))) {
Call(mvPts_61, V.Undef, S0_2651, FnTup((V _arrowThis2663, int _argc2656, V p_2662, V _a2659, V _a2660, V _a2661, V[] _rest2657) => {
return new Tup(((V)((ToNum(GetIdx(p_2662, 0D)) - (Sign(cx_2654) * 6D)))), GetIdx(p_2662, 1D), ((V)((ToNum(GetIdx(p_2662, 2D)) - (Sign(cz_2655) * 4.4)))));
}, 1, "", true));
} else {
if (((LtN(L_2653.Get(2), 0.3) && (System.Math.Abs((System.Math.Abs(cx_2654) - 48.8)) < 1D)) && (System.Math.Abs((System.Math.Abs(cz_2655) - 24.2)) < 1D))) {
Call(mvPts_61, V.Undef, S0_2651, FnTup((V _arrowThis2671, int _argc2664, V p_2670, V _a2667, V _a2668, V _a2669, V[] _rest2665) => {
return new Tup(((V)((ToNum(GetIdx(p_2670, 0D)) - (Sign(cx_2654) * 6.6)))), GetIdx(p_2670, 1D), ((V)((ToNum(GetIdx(p_2670, 2D)) - (Sign(cz_2655) * 5D)))));
}, 1, "", true));
}
}
return default;
}, 1, "", true));
liq_2643 = InvokeC(o_2639, "filter", ref _ic[430], Fn((V _arrowThis2679, int _argc2672, V S0_2678, V _a2675, V _a2676, V _a2677, V[] _rest2673) => {
return (SEqS(GetC(S0_2678, "col", ref _ic[429]), "#b8692a") ? V.True : V.False);
}, 1, "", true));
InvokeC(liq_2643, "forEach", ref _ic[431], Fn((V _arrowThis2687, int _argc2680, V S0_2686, V _a2683, V _a2684, V _a2685, V[] _rest2681) => {
Set(S0_2686, "col", WAT_2642);
Set(S0_2686, "op", ((V)(0.55)));
Set(S0_2686, "shine", ((V)(1D)));
return default;
}, 1, "", true));
Call(drop_62, V.Undef, o_2639, Fn((V _arrowThis2695, int _argc2688, V S0_2694, V _a2691, V _a2692, V _a2693, V[] _rest2689) => {
return InvokeC(Arr(((V)("#c8243a")), ((V)("#f6a8c4")), ((V)("#fff2f6")), ((V)("#e94a6a")), ((V)("#4f8a3a"))), "includes", ref _ic[433], GetC(S0_2694, "col", ref _ic[432]));
}, 1, "", true));
InvokeC(liq_2643, "forEach", ref _ic[435], Fn((V _arrowThis2703, int _argc2696, V S0_2702, V _a2699, V _a2700, V _a2701, V[] _rest2697) => {
Tup L_2704 = default;
double cx_2705 = 0;
double cz_2706 = 0;
double r_2707 = 0;
V top_2708 = default;
V SU_2709 = default;
V RI_2710 = default;
V ex_2711 = default;
L_2704 = CallT(bbS_52, V.Undef, S0_2702);
cx_2705 = (ToNum(Add(L_2704.Get(0), L_2704.Get(1))) / 2D);
cz_2706 = (ToNum(Add(L_2704.Get(4), L_2704.Get(5))) / 2D);
r_2707 = ((ToNum(L_2704.Get(1)) - ToNum(L_2704.Get(0))) / 2D);
top_2708 = L_2704.Get(3);
SU_2709 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.5))).V);
RI_2710 = Call(dec_27, V.Undef, ((V)("#9fd0e6")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(spot_28, V.Undef, SU_2709, Arr(((V)((cx_2705 - (r_2707 * 0.3)))), Add(top_2708, ((V)(0.02))), ((V)((cz_2706 - (r_2707 * 0.2))))), Y3_59, ((V)((r_2707 * 0.4))), ((V)((r_2707 * 0.18))), ((V)(0.4)), ((V)(10D)));
Call(ringY_32, V.Undef, RI_2710, ((V)(cx_2705)), ((V)(cz_2706)), ((V)((r_2707 * 0.92))), Add(top_2708, ((V)(0.02))), ((V)(0.18)), ((V)(24D)));
ex_2711 = Arr(SU_2709, RI_2710);
if ((r_2707 < 3D)) {
InvokeC(ex_2711, "push", ref _ic[434], Call(box_13, V.Undef, ((V)((cx_2705 - 0.6))), ((V)((ToNum(top_2708) - 1.1))), ((V)((cz_2706 + 0.4))), ((V)(1.5)), ((V)(1.5)), ((V)(1.5)), ((V)("#eef9ff")), NewObj(5).Put("r", ((V)(0.3))).Put("yaw", ((V)(0.5))).Put("op", ((V)(0.6))).Put("mat", ((V)("cer"))).Put("noOut", ((V)(1D))).V), Call(box_13, V.Undef, ((V)((cx_2705 + 0.7))), ((V)((ToNum(top_2708) - 0.9))), ((V)((cz_2706 - 0.4))), ((V)(1.3)), ((V)(1.3)), ((V)(1.3)), ((V)("#eef9ff")), NewObj(5).Put("r", ((V)(0.3))).Put("yaw", ((V)((-0.3)))).Put("op", ((V)(0.6))).Put("mat", ((V)("cer"))).Put("noOut", ((V)(1D))).V), Call(cyl_14, V.Undef, ((V)((cx_2705 + 0.2))), Add(top_2708, ((V)(0.05))), ((V)((cz_2706 + 0.9))), ((V)(1.1)), ((V)(0.25)), ((V)("#f4d43a")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V));
}
Call(on_2640, V.Undef, S0_2702, ex_2711);
return default;
}, 1, "", true));
VA_2644 = InvokeC(o_2639, "find", ref _ic[439], Fn((V _arrowThis2719, int _argc2712, V S0_2718, V _a2715, V _a2716, V _a2717, V[] _rest2713) => {
return ((SEqS(GetC(S0_2718, "col", ref _ic[436]), "#f4efe6") ? V.True : V.False) is var _t2724 && Truthy(_t2724) ? _t2724 : (((((SEqS(GetC(S0_2718, "mat", ref _ic[437]), "cer") ? V.True : V.False) is var _t2720 && !Truthy(_t2720) ? _t2720 : GetC(S0_2718, "pts", ref _ic[438])) is var _t2721 && !Truthy(_t2721) ? _t2721 : ((System.Math.Abs((ToNum(CallT(cen_63, V.Undef, S0_2718).Get(0)) - 22D)) < 1D) ? V.True : V.False)) is var _t2722 && !Truthy(_t2722) ? _t2722 : ((System.Math.Abs((ToNum(CallT(bbS_52, V.Undef, S0_2718).Get(2)) - 40.8)) < 0.3) ? V.True : V.False)) is var _t2723 && !Truthy(_t2723) ? _t2723 : (((ToNum(CallT(bbS_52, V.Undef, S0_2718).Get(3)) - ToNum(CallT(bbS_52, V.Undef, S0_2718).Get(2))) > 10D) ? V.True : V.False)));
}, 1, "", true));
if (Truthy(VA_2644)) {
double vx_2725 = 0;
double vz_2726 = 0;
double vy_2727 = 0;
V kids_2728 = default;
V RO_2729 = default;
V RC_2730 = default;
vx_2725 = 22D;
vz_2726 = (-4D);
vy_2727 = 54D;
kids_2728 = Arr();
Call(rep_35, V.Undef, ((V)(9D)), Fn((V _arrowThis2738, int _argc2731, V i_2737, V _a2734, V _a2735, V _a2736, V[] _rest2732) => {
double a_2739 = 0;
V d_2740 = default;
V sd_2741 = default;
V c_2742 = default;
a_2739 = ((((ToNum(i_2737) / 9D) * 2D) * PI_22) + 0.2);
d_2740 = Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(a_2739))), ((V)((-0.35))), ((V)(FdLibm.Sin(a_2739)))));
sd_2741 = Call(nz_57, V.Undef, Call(cr_56, V.Undef, Y3_59, d_2740));
c_2742 = Arr(((V)((vx_2725 + (FdLibm.Cos(a_2739) * 2.6)))), ((V)((vy_2727 + 0.8))), ((V)((vz_2726 + (FdLibm.Sin(a_2739) * 2.6)))));
InvokeSpread(kids_2728, "push", new ArrBuilder().Spread(Call(leaf_84, V.Undef, c_2742, d_2740, sd_2741, ((V)(5.2)), ((V)(1.7)), ((V)((NumTruthy((ToNum(i_2737) % 2D)) ? "#3f7a32" : "#4f8a3a"))))).V);
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(7D)), Fn((V _arrowThis2750, int _argc2743, V i_2749, V _a2746, V _a2747, V _a2748, V[] _rest2744) => {
double a_2751 = 0;
V b_2752 = default;
V t_2753 = default;
a_2751 = ((((ToNum(i_2749) / 7D) * 2D) * PI_22) + 0.6);
b_2752 = Arr(((V)((vx_2725 + (FdLibm.Cos(a_2751) * 1.4)))), ((V)((vy_2727 + 0.5))), ((V)((vz_2726 + (FdLibm.Sin(a_2751) * 1.4)))));
t_2753 = Arr(((V)((vx_2725 + (FdLibm.Cos(a_2751) * 6.4)))), ((V)(((vy_2727 + 4.6) + (ToNum(i_2749) % 3D)))), ((V)((vz_2726 + (FdLibm.Sin(a_2751) * 5.4)))));
InvokeC(kids_2728, "push", ref _ic[440], Call(rod_36, V.Undef, b_2752, t_2753, ((V)(0.1)), ((V)("#6a8a4a")), NewObj(1).Put("n", ((V)(4D))).V));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis2761, int _argc2754, V j_2760, V _a2757, V _a2758, V _a2759, V[] _rest2755) => {
return InvokeC(kids_2728, "push", ref _ic[441], Call(ball_12, V.Undef, Add(GetIdx(t_2753, 0D), ((V)(((ToNum(Call(R_2641, V.Undef)) - 0.5) * 1.6)))), Add(GetIdx(t_2753, 1D), ((V)(((ToNum(Call(R_2641, V.Undef)) - 0.3) * 1.2)))), Add(GetIdx(t_2753, 2D), ((V)(((ToNum(Call(R_2641, V.Undef)) - 0.5) * 1.6)))), ((V)(0.42)), ((V)("#fbfaf4")), NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("shine", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
return default;
}, 1, "", true));
RO_2729 = InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(2.5)), ((V)("#b8182e"))), Arr(((V)((-3.4))), ((V)((-0.6))), ((V)((-2D))), ((V)(2.1)), ((V)("#e05070"))), Arr(((V)(3.2)), ((V)((-0.8))), ((V)((-1.6))), ((V)(2.1)), ((V)("#f2a8bc"))), Arr(((V)((-2.6))), ((V)((-1D))), ((V)(2.6)), ((V)(2D)), ((V)("#f6c8d4"))), Arr(((V)(2.8)), ((V)((-0.9))), ((V)(2.4)), ((V)(2.2)), ((V)("#c8243a"))), Arr(((V)(0.4)), ((V)(2.2)), ((V)((-3D))), ((V)(1.6)), ((V)("#e94a6a")))), "sort", ref _ic[442], Fn((V _arrowThis2770, int _argc2762, V a_2768, V b_2769, V _a2766, V _a2767, V[] _rest2763) => {
return ((V)((ToNum(GetIdx(a_2768, 2D)) - ToNum(GetIdx(b_2769, 2D)))));
}, 2, "", true));
InvokeC(RO_2729, "forEach", ref _ic[449], Fn((V _arrowThis2788, int _argc2771, V _a2773, V _a2774, V _a2775, V _a2776, V[] _rest2772) => {
Tup c_2789 = default;
V CTR_2790 = default;
V PE_2791 = default;
V SPd_2792 = default;
V EDl_2793 = default;
V dx_2779 = default;
V dy_2781 = default;
V dz_2783 = default;
V r_2785 = default;
V col_2787 = default;
{ V _t2777 = ListOf(_a2773);
{ V _t2778 = GetIdx(_t2777, 0D);
dx_2779 = _t2778; }
{ V _t2780 = GetIdx(_t2777, 1D);
dy_2781 = _t2780; }
{ V _t2782 = GetIdx(_t2777, 2D);
dz_2783 = _t2782; }
{ V _t2784 = GetIdx(_t2777, 3D);
r_2785 = _t2784; }
{ V _t2786 = GetIdx(_t2777, 4D);
col_2787 = _t2786; }
}
c_2789 = new Tup(Add(((V)(vx_2725)), dx_2779), Add(((V)((vy_2727 + 2.6))), dy_2781), Add(((V)(vz_2726)), dz_2783));
CTR_2790 = Call(ball_12, V.Undef, c_2789.Get(0), ((V)((ToNum(c_2789.Get(1)) - (ToNum(r_2785) * 0.45)))), c_2789.Get(2), ((V)((ToNum(r_2785) * 0.55))), Call(shade_18, V.Undef, col_2787, ((V)(0.85))), NewObj(4).Put("sy", ((V)(0.85))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(0D))).V);
PE_2791 = Arr();
Call(rep_35, V.Undef, ((V)(7D)), Fn((V _arrowThis2801, int _argc2794, V i_2800, V _a2797, V _a2798, V _a2799, V[] _rest2795) => {
V a_2802 = default;
Tup q_2803 = default;
a_2802 = Add(((V)((((ToNum(i_2800) / 7D) * 2D) * PI_22))), dx_2779);
q_2803 = new Tup(Add(c_2789.Get(0), ((V)(((FdLibm.Cos(ToNum(a_2802)) * ToNum(r_2785)) * 0.62)))), ((V)((ToNum(c_2789.Get(1)) - (ToNum(r_2785) * 0.55)))), Add(c_2789.Get(2), ((V)(((FdLibm.Sin(ToNum(a_2802)) * ToNum(r_2785)) * 0.62)))));
InvokeC(PE_2791, "push", ref _ic[443], Call(ball_12, V.Undef, q_2803.Get(0), q_2803.Get(1), q_2803.Get(2), ((V)((ToNum(r_2785) * 0.5))), (NumTruthy((ToNum(i_2800) % 2D)) ? col_2787 : Call(mix_19, V.Undef, col_2787, ((V)("#ffffff")), ((V)(0.12)))), NewObj(4).Put("sy", ((V)(0.7))).Put("k", ((V)(4D))).Put("n", ((V)(9D))).Put("shine", ((V)(0D))).V));
return default;
}, 1, "", true));
InvokeC(PE_2791, "sort", ref _ic[444], Fn((V _arrowThis2812, int _argc2804, V p1_2810, V p2_2811, V _a2808, V _a2809, V[] _rest2805) => {
return ((V)((ToNum(CallT(cen_63, V.Undef, p1_2810).Get(2)) - ToNum(CallT(cen_63, V.Undef, p2_2811).Get(2)))));
}, 2, "", true));
SPd_2792 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, col_2787, ((V)(0.55))), NewObj(1).Put("op", ((V)(0.75))).V);
EDl_2793 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, col_2787, ((V)("#ffffff")), ((V)(0.4))), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(SPd_2792, "line", ref _ic[445], Call(rep_35, V.Undef, ((V)(18D)), FnTup((V _arrowThis2820, int _argc2813, V i_2819, V _a2816, V _a2817, V _a2818, V[] _rest2814) => {
double t_2821 = 0;
double a_2822 = 0;
double rr_2823 = 0;
t_2821 = (ToNum(i_2819) / 17D);
a_2822 = ((t_2821 * 4D) * PI_22);
rr_2823 = (0.15 + ((t_2821 * ToNum(r_2785)) * 0.45));
return new Tup(Add(c_2789.Get(0), ((V)((FdLibm.Cos(a_2822) * rr_2823)))), Add(Add(c_2789.Get(1), ((V)(0.03))), ((V)(((1D - t_2821) * 0.2)))), Add(c_2789.Get(2), ((V)((FdLibm.Sin(a_2822) * rr_2823)))));
return default;
}, 1, "", true)), Y3_59, ((V)(0.16)));
InvokeC(EDl_2793, "line", ref _ic[446], Call(rep_35, V.Undef, ((V)(18D)), FnTup((V _arrowThis2831, int _argc2824, V i_2830, V _a2827, V _a2828, V _a2829, V[] _rest2825) => {
double t_2832 = 0;
double a_2833 = 0;
double rr_2834 = 0;
t_2832 = (ToNum(i_2830) / 17D);
a_2833 = (((t_2832 * 4D) * PI_22) + 0.4);
rr_2834 = (0.25 + ((t_2832 * ToNum(r_2785)) * 0.45));
return new Tup(Add(c_2789.Get(0), ((V)((FdLibm.Cos(a_2833) * rr_2834)))), Add(Add(c_2789.Get(1), ((V)(0.05))), ((V)(((1D - t_2832) * 0.2)))), Add(c_2789.Get(2), ((V)((FdLibm.Sin(a_2833) * rr_2834)))));
return default;
}, 1, "", true)), Y3_59, ((V)(0.08)));
InvokeSpread(kids_2728, "push", new ArrBuilder().Spread(InvokeC(PE_2791, "filter", ref _ic[447], Fn((V _arrowThis2842, int _argc2835, V p1_2841, V _a2838, V _a2839, V _a2840, V[] _rest2836) => {
return (Lt(CallT(cen_63, V.Undef, p1_2841).Get(2), c_2789.Get(2)) ? V.True : V.False);
}, 1, "", true))).Add(CTR_2790).Spread(InvokeC(PE_2791, "filter", ref _ic[448], Fn((V _arrowThis2850, int _argc2843, V p1_2849, V _a2846, V _a2847, V _a2848, V[] _rest2844) => {
return (Ge(CallT(cen_63, V.Undef, p1_2849).Get(2), c_2789.Get(2)) ? V.True : V.False);
}, 1, "", true))).V);
Call(on_2640, V.Undef, CTR_2790, Arr(SPd_2792, EDl_2793));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(4.6)), ((V)(3.6)), ((V)((-0.6)))), Arr(((V)((-4.4))), ((V)(4D)), ((V)(0.8)))), "forEach", ref _ic[451], Fn((V _arrowThis2864, int _argc2851, V _a2853, V _a2854, V _a2855, V _a2856, V[] _rest2852) => {
V c_2865 = default;
V dx_2859 = default;
V dy_2861 = default;
V dz_2863 = default;
{ V _t2857 = ListOf(_a2853);
{ V _t2858 = GetIdx(_t2857, 0D);
dx_2859 = _t2858; }
{ V _t2860 = GetIdx(_t2857, 1D);
dy_2861 = _t2860; }
{ V _t2862 = GetIdx(_t2857, 2D);
dz_2863 = _t2862; }
}
c_2865 = Arr(Add(((V)(vx_2725)), dx_2859), Add(((V)(vy_2727)), dy_2861), Add(((V)(vz_2726)), dz_2863));
InvokeC(kids_2728, "push", ref _ic[450], Call(rod_36, V.Undef, Arr(((V)((vx_2725 + (ToNum(dx_2859) * 0.4)))), ((V)((vy_2727 + 0.6))), ((V)((vz_2726 + (ToNum(dz_2863) * 0.4))))), c_2865, ((V)(0.12)), ((V)("#4f7a32")), NewObj(1).Put("n", ((V)(4D))).V), Call(ball_12, V.Undef, GetIdx(c_2865, 0D), GetIdx(c_2865, 1D), GetIdx(c_2865, 2D), ((V)(0.8)), ((V)("#c8243a")), NewObj(4).Put("sy", ((V)(1.4))).Put("k", ((V)(4D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V), Call(ball_12, V.Undef, GetIdx(c_2865, 0D), ((V)((ToNum(GetIdx(c_2865, 1D)) - 0.3))), GetIdx(c_2865, 2D), ((V)(0.75)), ((V)("#3f7a32")), NewObj(4).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V));
return default;
}, 1, "", true));
RC_2730 = InvokeC(o_2639, "find", ref _ic[454], Fn((V _arrowThis2873, int _argc2866, V S0_2872, V _a2869, V _a2870, V _a2871, V[] _rest2867) => {
return ((((SEq(GetC(S0_2872, "col", ref _ic[452]), GOLD_23) ? V.True : V.False) is var _t2874 && !Truthy(_t2874) ? _t2874 : GetC(S0_2872, "pts", ref _ic[453])) is var _t2875 && !Truthy(_t2875) ? _t2875 : ((System.Math.Abs((ToNum(CallT(bbS_52, V.Undef, S0_2872).Get(2)) - 52.8)) < 0.3) ? V.True : V.False)) is var _t2876 && !Truthy(_t2876) ? _t2876 : ((System.Math.Abs((ToNum(CallT(cen_63, V.Undef, S0_2872).Get(0)) - 22D)) < 1D) ? V.True : V.False));
}, 1, "", true));
Call(on_2640, V.Undef, (RC_2730 is var _t2877 && Truthy(_t2877) ? _t2877 : VA_2644), kids_2728);
}
return o_2639;
return default;
}, 1, "", true));
return D_2630;
return default;
}, 1, "", true));
}
Set(N_21, "liquid26", Fn((V _arrowThis2885, int _argc2878, V S_2884, V _a2881, V _a2882, V _a2883, V[] _rest2879) => {
return Object_assign(NewObj(0).V, InvokeC(N_21, "liquid24", ref _ic[455], S_2884), NewObj(1).Put("fx", V.Undef).V);
}, 1, "", true));
ikeMore_86 = Fn((V _arrowThis2893, int _argc2886, V o_2892, V _a2889, V _a2890, V _a2891, V[] _rest2887) => {
V on_2894 = default;
V R_2895 = default;
V KB_2896 = default;
V TR_2897 = default;
V VS_2898 = default;
V IB_2899 = default;
on_2894 = Call(glue_33, V.Undef, o_2892);
R_2895 = Call(R0_34, V.Undef, ((V)("ike26")));
InvokeC(InvokeC(o_2892, "filter", ref _ic[462], Fn((V _arrowThis2947, int _argc2940, V S0_2946, V _a2943, V _a2944, V _a2945, V[] _rest2941) => {
return ((((SEqS(GetC(S0_2946, "col", ref _ic[458]), "#f6c2d0") || SEqS(GetC(S0_2946, "col", ref _ic[459]), "#fbe4ea")) ? V.True : V.False) is var _t2948 && !Truthy(_t2948) ? _t2948 : GetC(S0_2946, "par", ref _ic[460])) is var _t2949 && !Truthy(_t2949) ? _t2949 : GetC(S0_2946, "pts", ref _ic[461]));
}, 1, "", true)), "forEach", ref _ic[463], Fn((V _arrowThis2908, int _argc2900, V S0_2906, V i_2907, V _a2904, V _a2905, V[] _rest2901) => {
Tup c_2909 = default;
V PE_2910 = default;
V ST_2911 = default;
V CT_2912 = default;
c_2909 = CallT(cen_63, V.Undef, S0_2906);
Set(S0_2906, "col", ((V)("#fff2f5")));
PE_2910 = Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis2920, int _argc2913, V j_2919, V _a2916, V _a2917, V _a2918, V[] _rest2914) => {
V a_2921 = default;
a_2921 = Add(((V)((((ToNum(j_2919) / 5D) * 2D) * PI_22))), i_2907);
return Call(ball_12, V.Undef, Add(c_2909.Get(0), ((V)((FdLibm.Cos(ToNum(a_2921)) * 0.85)))), ((V)((ToNum(c_2909.Get(1)) - 0.25))), Add(c_2909.Get(2), ((V)((FdLibm.Sin(ToNum(a_2921)) * 0.85)))), ((V)(0.62)), ((V)((NumTruthy((ToNum(j_2919) % 2D)) ? "#fbd0dc" : "#f8bccd"))), NewObj(5).Put("sy", ((V)(0.45))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).Put("noOut", ((V)(1D))).V);
return default;
}, 1, "", true));
ST_2911 = Call(dec_27, V.Undef, ((V)("#f2c040")));
CT_2912 = Call(dec_27, V.Undef, ((V)("#e86a92")));
Call(rep_35, V.Undef, ((V)(6D)), Fn((V _arrowThis2929, int _argc2922, V j_2928, V _a2925, V _a2926, V _a2927, V[] _rest2923) => {
double a_2930 = 0;
a_2930 = (((ToNum(j_2928) / 6D) * 2D) * PI_22);
Call(spot_28, V.Undef, ST_2911, Arr(Add(c_2909.Get(0), ((V)((FdLibm.Cos(a_2930) * 0.5)))), Add(c_2909.Get(1), ((V)(0.45))), Add(c_2909.Get(2), ((V)((FdLibm.Sin(a_2930) * 0.5))))), Y3_59, ((V)(0.12)), ((V)(0.12)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(spot_28, V.Undef, CT_2912, Arr(c_2909.Get(0), Add(c_2909.Get(1), ((V)(0.47))), c_2909.Get(2)), Y3_59, ((V)(0.16)), ((V)(0.16)), ((V)(0D)), ((V)(6D)));
Call(on_2894, V.Undef, S0_2906, InvokeC(InvokeC(PE_2910, "sort", ref _ic[456], Fn((V _arrowThis2939, int _argc2931, V p1_2937, V p2_2938, V _a2935, V _a2936, V[] _rest2932) => {
return ((V)((ToNum(CallT(cen_63, V.Undef, p1_2937).Get(2)) - ToNum(CallT(cen_63, V.Undef, p2_2938).Get(2)))));
}, 2, "", true)), "concat", ref _ic[457], Arr(CT_2912, ST_2911)));
return default;
}, 2, "", true));
InvokeC(InvokeC(o_2892, "filter", ref _ic[482], Fn((V _arrowThis2980, int _argc2973, V S0_2979, V _a2976, V _a2977, V _a2978, V[] _rest2974) => {
return ((InvokeC(Arr(((V)("#5a4030")), ((V)("#4a5a2a")), ((V)("#3f6a2e"))), "includes", ref _ic[479], GetC(S0_2979, "col", ref _ic[478])) is var _t2981 && !Truthy(_t2981) ? _t2981 : GetC(S0_2979, "pts", ref _ic[480])) is var _t2982 && !Truthy(_t2982) ? _t2982 : (!(Truthy(GetC(S0_2979, "emit", ref _ic[481]))) ? V.True : V.False));
}, 1, "", true)), "forEach", ref _ic[483], Fn((V _arrowThis2957, int _argc2950, V S0_2956, V _a2953, V _a2954, V _a2955, V[] _rest2951) => {
V BK_2958 = default;
V BL_2959 = default;
V LN_2960 = default;
BK_2958 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, GetC(S0_2956, "col", ref _ic[464]), ((V)(0.6))), NewObj(1).Put("op", ((V)(0.7))).V);
BL_2959 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, GetC(S0_2956, "col", ref _ic[465]), ((V)("#ffffff")), ((V)(0.35))), NewObj(1).Put("op", ((V)(0.5))).V);
LN_2960 = Call(dec_27, V.Undef, ((V)("#d8c8a8")), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(Call(sides_51, V.Undef, S0_2956, ((V)(1D))), "forEach", ref _ic[477], Fn((V _arrowThis2969, int _argc2961, V F_2967, V j_2968, V _a2965, V _a2966, V[] _rest2962) => {
V m0_2970 = default;
V m1_2971 = default;
V L_2972 = default;
if (!SEqN(GetC(GetC(F_2967, "q", ref _ic[466]), "length", ref _ic[467]), 4D)) {
return default;
}
m0_2970 = Call(add_53, V.Undef, GetIdx(GetC(F_2967, "q", ref _ic[468]), 0D), Call(mul_55, V.Undef, Call(sub_54, V.Undef, GetIdx(GetC(F_2967, "q", ref _ic[469]), 1D), GetIdx(GetC(F_2967, "q", ref _ic[470]), 0D)), ((V)(0.5))));
m1_2971 = Call(add_53, V.Undef, GetIdx(GetC(F_2967, "q", ref _ic[471]), 3D), Call(mul_55, V.Undef, Call(sub_54, V.Undef, GetIdx(GetC(F_2967, "q", ref _ic[472]), 2D), GetIdx(GetC(F_2967, "q", ref _ic[473]), 3D)), ((V)(0.5))));
L_2972 = InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_54, V.Undef, m1_2971, m0_2970)).V);
if (LtN(L_2972, 1.2)) {
return default;
}
InvokeC((NumTruthy((ToNum(j_2968) % 2D)) ? BL_2959 : BK_2958), "line", ref _ic[475], Arr(Call(add_53, V.Undef, m0_2970, Call(mul_55, V.Undef, Call(sub_54, V.Undef, m1_2971, m0_2970), ((V)(0.1)))), Call(add_53, V.Undef, m0_2970, Call(mul_55, V.Undef, Call(sub_54, V.Undef, m1_2971, m0_2970), ((V)(0.55)))), Call(add_53, V.Undef, m0_2970, Call(mul_55, V.Undef, Call(sub_54, V.Undef, m1_2971, m0_2970), ((V)(0.9))))), GetC(F_2967, "n", ref _ic[474]), ((V)(0.1)));
if ((((ToNum(j_2968) % 3D) == 0D) && LtN(Call(R_2895, V.Undef), 0.6))) {
Call(spot_28, V.Undef, LN_2960, Call(add_53, V.Undef, m0_2970, Call(mul_55, V.Undef, Call(sub_54, V.Undef, m1_2971, m0_2970), ((V)((0.3 + (ToNum(Call(R_2895, V.Undef)) * 0.4)))))), GetC(F_2967, "n", ref _ic[476]), ((V)(0.16)), ((V)(0.07)), ((V)(0D)), ((V)(5D)));
}
return default;
}, 2, "", true));
Call(on_2894, V.Undef, S0_2956, Arr(BK_2958, BL_2959, LN_2960));
return default;
}, 1, "", true));
InvokeC(InvokeC(o_2892, "filter", ref _ic[492], Fn((V _arrowThis3034, int _argc3027, V S0_3033, V _a3030, V _a3031, V _a3032, V[] _rest3028) => {
return (InvokeC(Arr(((V)("#3f7a34")), ((V)("#5a9a44")), ((V)("#2f5a2a"))), "includes", ref _ic[490], GetC(S0_3033, "col", ref _ic[489])) is var _t3035 && !Truthy(_t3035) ? _t3035 : GetC(S0_3033, "pts", ref _ic[491]));
}, 1, "", true)), "forEach", ref _ic[493], Fn((V _arrowThis2990, int _argc2983, V S0_2989, V _a2986, V _a2987, V _a2988, V[] _rest2984) => {
Tup L_2991 = default;
Tup c_2992 = default;
double a_2993 = 0;
double b_2994 = 0;
V y_2995 = default;
V MR_2996 = default;
V VN_2997 = default;
V HL_2998 = default;
V ax_2999 = default;
V P_3000 = default;
L_2991 = CallT(bbS_52, V.Undef, S0_2989);
c_2992 = CallT(cen_63, V.Undef, S0_2989);
a_2993 = ((ToNum(L_2991.Get(1)) - ToNum(L_2991.Get(0))) / 2D);
b_2994 = ((ToNum(L_2991.Get(5)) - ToNum(L_2991.Get(4))) / 2D);
y_2995 = Add(L_2991.Get(3), ((V)(0.02)));
MR_2996 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, GetC(S0_2989, "col", ref _ic[484]), ((V)("#ffffff")), ((V)(0.35))), NewObj(1).Put("op", ((V)(0.75))).V);
VN_2997 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, GetC(S0_2989, "col", ref _ic[485]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.6))).V);
HL_2998 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.25))).V);
ax_2999 = ((a_2993 > b_2994) ? V.True : V.False);
P_3000 = FnTup((V _arrowThis3009, int _argc3001, V u_3007, V v_3008, V _a3005, V _a3006, V[] _rest3002) => {
return (Truthy(ax_2999) ? new Tup(Add(c_2992.Get(0), ((V)((ToNum(u_3007) * a_2993)))), y_2995, Add(c_2992.Get(2), ((V)((ToNum(v_3008) * b_2994))))) : new Tup(Add(c_2992.Get(0), ((V)((ToNum(v_3008) * a_2993)))), y_2995, Add(c_2992.Get(2), ((V)((ToNum(u_3007) * b_2994))))));
}, 2, "", true);
InvokeC(MR_2996, "line", ref _ic[486], Arr(Call(P_3000, V.Undef, ((V)((-0.9))), ((V)(0D))), Call(P_3000, V.Undef, ((V)(0.9)), ((V)(0D)))), Y3_59, ((V)(0.14)));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis3017, int _argc3010, V i_3016, V _a3013, V _a3014, V _a3015, V[] _rest3011) => {
double u_3018 = 0;
u_3018 = ((-0.6) + (ToNum(i_3016) * 0.4));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[488], Fn((V _arrowThis3026, int _argc3019, V sg_3025, V _a3022, V _a3023, V _a3024, V[] _rest3020) => {
return InvokeC(VN_2997, "line", ref _ic[487], Arr(Call(P_3000, V.Undef, ((V)(u_3018)), ((V)(0D))), Call(P_3000, V.Undef, ((V)((u_3018 + 0.25))), ((V)((ToNum(sg_3025) * 0.7))))), Y3_59, ((V)(0.07)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(spot_28, V.Undef, HL_2998, Call(P_3000, V.Undef, ((V)((-0.3))), ((V)((-0.3)))), Y3_59, ((V)((Max(a_2993, b_2994) * 0.3))), ((V)((Min(a_2993, b_2994) * 0.25))), ((V)(0D)), ((V)(8D)));
Call(on_2894, V.Undef, S0_2989, Arr(VN_2997, MR_2996, HL_2998));
return default;
}, 1, "", true));
InvokeC(InvokeC(o_2892, "filter", ref _ic[498], Fn((V _arrowThis3064, int _argc3057, V S0_3063, V _a3060, V _a3061, V _a3062, V[] _rest3058) => {
return (((SEqS(GetC(S0_3063, "col", ref _ic[495]), "#d8283e") || SEqS(GetC(S0_3063, "col", ref _ic[496]), "#e8344a")) ? V.True : V.False) is var _t3065 && !Truthy(_t3065) ? _t3065 : GetC(S0_3063, "pts", ref _ic[497]));
}, 1, "", true)), "forEach", ref _ic[499], Fn((V _arrowThis3043, int _argc3036, V S0_3042, V _a3039, V _a3040, V _a3041, V[] _rest3037) => {
Tup c_3044 = default;
Tup L_3045 = default;
V VN_3046 = default;
V HL_3047 = default;
c_3044 = CallT(cen_63, V.Undef, S0_3042);
L_3045 = CallT(bbS_52, V.Undef, S0_3042);
VN_3046 = Call(dec_27, V.Undef, ((V)("#8a1424")), NewObj(1).Put("op", ((V)(0.55))).V);
HL_3047 = Call(dec_27, V.Undef, ((V)("#ff8a9a")), NewObj(1).Put("op", ((V)(0.45))).V);
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis3055, int _argc3048, V i_3054, V _a3051, V _a3052, V _a3053, V[] _rest3049) => {
double a_3056 = 0;
a_3056 = (ToNum(i_3054) * 2.1);
InvokeC(VN_3046, "line", ref _ic[494], Arr(Arr(c_3044.Get(0), Add(L_3045.Get(3), ((V)(0.02))), c_3044.Get(2)), Arr(Add(c_3044.Get(0), ((V)((FdLibm.Cos(a_3056) * 0.9)))), Add(L_3045.Get(3), ((V)(0.02))), Add(c_3044.Get(2), ((V)((FdLibm.Sin(a_3056) * 0.9)))))), Y3_59, ((V)(0.07)));
return default;
}, 1, "", true));
Call(spot_28, V.Undef, HL_3047, Arr(((V)((ToNum(c_3044.Get(0)) - 0.3))), Add(L_3045.Get(3), ((V)(0.03))), ((V)((ToNum(c_3044.Get(2)) - 0.2)))), Y3_59, ((V)(0.4)), ((V)(0.2)), ((V)(0.5)), ((V)(6D)));
Call(on_2894, V.Undef, S0_3042, Arr(VN_3046, HL_3047));
return default;
}, 1, "", true));
InvokeC(InvokeC(o_2892, "filter", ref _ic[502], Fn((V _arrowThis3093, int _argc3086, V S0_3092, V _a3089, V _a3090, V _a3091, V[] _rest3087) => {
return ((SEqS(GetC(S0_3092, "col", ref _ic[500]), "#b81e34") ? V.True : V.False) is var _t3094 && !Truthy(_t3094) ? _t3094 : GetC(S0_3092, "pts", ref _ic[501]));
}, 1, "", true)), "forEach", ref _ic[503], Fn((V _arrowThis3073, int _argc3066, V S0_3072, V _a3069, V _a3070, V _a3071, V[] _rest3067) => {
Tup c_3074 = default;
Tup L_3075 = default;
V SM_3076 = default;
c_3074 = CallT(cen_63, V.Undef, S0_3072);
L_3075 = CallT(bbS_52, V.Undef, S0_3072);
SM_3076 = Call(dec_27, V.Undef, ((V)("#f2c230")));
Call(rep_35, V.Undef, ((V)(10D)), Fn((V _arrowThis3084, int _argc3077, V i_3083, V _a3080, V _a3081, V _a3082, V[] _rest3078) => {
double a_3085 = 0;
a_3085 = (((ToNum(i_3083) / 10D) * 2D) * PI_22);
Call(spot_28, V.Undef, SM_3076, Arr(Add(c_3074.Get(0), ((V)((FdLibm.Cos(a_3085) * 0.95)))), Add(L_3075.Get(3), ((V)(0.02))), Add(c_3074.Get(2), ((V)((FdLibm.Sin(a_3085) * 0.95))))), Y3_59, ((V)(0.16)), ((V)(0.16)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(on_2894, V.Undef, S0_3072, Arr(SM_3076));
return default;
}, 1, "", true));
KB_2896 = InvokeC(o_2892, "find", ref _ic[506], Fn((V _arrowThis3102, int _argc3095, V S0_3101, V _a3098, V _a3099, V _a3100, V[] _rest3096) => {
return ((SEqS(GetC(S0_3101, "col", ref _ic[504]), "#4f7a3a") && !(Truthy(GetC(S0_3101, "par", ref _ic[505])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(KB_2896)) {
V c_3103 = default;
V T_3104 = default;
c_3103 = Call(cen_63, V.Undef, KB_2896);
T_3104 = Call(rep_35, V.Undef, ((V)(14D)), Fn((V _arrowThis3112, int _argc3105, V i_3111, V _a3108, V _a3109, V _a3110, V[] _rest3106) => {
double a_3113 = 0;
double el_3114 = 0;
V d_3115 = default;
Tup q_3116 = default;
a_3113 = (ToNum(i_3111) * 2.4);
el_3114 = ((-0.3) + ((ToNum(i_3111) % 5D) * 0.32));
d_3115 = Call(nz_57, V.Undef, Arr(((V)((FdLibm.Cos(a_3113) * FdLibm.Cos(el_3114)))), ((V)((FdLibm.Sin(el_3114) + 0.3))), ((V)((FdLibm.Sin(a_3113) * FdLibm.Cos(el_3114))))));
q_3116 = CallT(add_53, V.Undef, c_3103, Call(mul_55, V.Undef, d_3115, ((V)(2.9))));
return Call(ball_12, V.Undef, q_3116.Get(0), ((V)((ToNum(q_3116.Get(1)) - 0.3))), q_3116.Get(2), ((V)(0.55)), GetIdx(Arr(((V)("#5f9a3e")), ((V)("#3f6f2e")), ((V)("#7ab84a"))), (ToNum(i_3111) % 3D)), NewObj(6).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(7D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V);
return default;
}, 1, "", true));
InvokeC(T_3104, "forEach", ref _ic[507], Fn((V _arrowThis3124, int _argc3117, V S1_3123, V _a3120, V _a3121, V _a3122, V[] _rest3118) => {
Set(S1_3123, "fn", Call(nz_57, V.Undef, Call(sub_54, V.Undef, Call(cen_63, V.Undef, S1_3123), c_3103)));
return default;
}, 1, "", true));
Call(on_2894, V.Undef, KB_2896, T_3104);
}
TR_2897 = InvokeC(o_2892, "find", ref _ic[510], Fn((V _arrowThis3132, int _argc3125, V S0_3131, V _a3128, V _a3129, V _a3130, V[] _rest3126) => {
return ((SEqS(GetC(S0_3131, "col", ref _ic[508]), "#2c2f35") && !(Truthy(GetC(S0_3131, "par", ref _ic[509])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(TR_2897)) {
V RS_3133 = default;
V MI_3134 = default;
V CH_3135 = default;
RS_3133 = Call(dec_27, V.Undef, ((V)("#a8643a")), NewObj(1).Put("op", ((V)(0.4))).V);
MI_3134 = Call(dec_27, V.Undef, ((V)("#c8d0da")), NewObj(1).Put("op", ((V)(0.35))).V);
CH_3135 = Call(dec_27, V.Undef, ((V)("#5a5f68")), NewObj(1).Put("op", ((V)(0.9))).V);
InvokeC(Call(caps_50, V.Undef, TR_2897, ((V)(2D))), "forEach", ref _ic[511], Fn((V _arrowThis3143, int _argc3136, V F_3142, V _a3139, V _a3140, V _a3141, V[] _rest3137) => {
Call(fleck_69, V.Undef, RS_3133, RS_3133, F_3142, R_2895, ((V)(7D)), ((V)(1.4)));
Call(fleck_69, V.Undef, MI_3134, MI_3134, F_3142, R_2895, ((V)(14D)), ((V)(0.07)));
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(16D)), Fn((V _arrowThis3151, int _argc3144, V i_3150, V _a3147, V _a3148, V _a3149, V[] _rest3145) => {
V x_3152 = default;
x_3152 = Add(((V)(((-25D) + (ToNum(i_3150) * 3.3)))), Call(R_2895, V.Undef));
InvokeC(CH_3135, "line", ref _ic[512], Arr(Arr(x_3152, ((V)(1.42)), ((V)(13.9))), Arr(Add(Add(x_3152, ((V)(1.2))), Call(R_2895, V.Undef)), ((V)(1.42)), ((V)((13.2 + (ToNum(Call(R_2895, V.Undef)) * 0.5)))))), Y3_59, ((V)(0.22)));
InvokeC(CH_3135, "line", ref _ic[513], Arr(Arr(x_3152, ((V)(1.42)), ((V)((-13.9)))), Arr(Add(x_3152, ((V)(1.4))), ((V)(1.42)), ((V)(((-13.3) - (ToNum(Call(R_2895, V.Undef)) * 0.4)))))), Y3_59, ((V)(0.2)));
return default;
}, 1, "", true));
Call(on_2894, V.Undef, TR_2897, Arr(RS_3133, MI_3134, CH_3135));
}
VS_2898 = InvokeC(o_2892, "find", ref _ic[516], Fn((V _arrowThis3160, int _argc3153, V S0_3159, V _a3156, V _a3157, V _a3158, V[] _rest3154) => {
return ((SEqS(GetC(S0_3159, "col", ref _ic[514]), "#e3f3fa") && !(Truthy(GetC(S0_3159, "par", ref _ic[515])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(VS_2898)) {
Tup L_3161 = default;
Tup c_3162 = default;
V SP_3163 = default;
L_3161 = CallT(bbS_52, V.Undef, VS_2898);
c_3162 = CallT(cen_63, V.Undef, VS_2898);
SP_3163 = Call(dec_27, V.Undef, ((V)("#ffffff")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.95))).V);
InvokeC(Arr(Arr(((V)((-0.4))), ((V)(0.3))), Arr(((V)(0.5)), ((V)((-0.2)))), Arr(((V)(0.1)), ((V)(0.55))), Arr(((V)((-0.6))), ((V)((-0.4))))), "forEach", ref _ic[519], Fn((V _arrowThis3175, int _argc3164, V _a3166, V _a3167, V _a3168, V _a3169, V[] _rest3165) => {
V a_3176 = default;
V y_3177 = default;
double r_3178 = 0;
V p0_3179 = default;
V n0_3180 = default;
V u_3172 = default;
V v_3174 = default;
{ V _t3170 = ListOf(_a3166);
{ V _t3171 = GetIdx(_t3170, 0D);
u_3172 = _t3171; }
{ V _t3173 = GetIdx(_t3170, 1D);
v_3174 = _t3173; }
}
a_3176 = Add(((V)((PI_22 / 2D))), u_3172);
y_3177 = Add(c_3162.Get(1), ((V)(((ToNum(v_3174) * (ToNum(L_3161.Get(3)) - ToNum(L_3161.Get(2)))) * 0.4))));
r_3178 = (((ToNum(L_3161.Get(1)) - ToNum(L_3161.Get(0))) / 2D) * 0.95);
p0_3179 = Arr(Add(c_3162.Get(0), ((V)((FdLibm.Cos(ToNum(a_3176)) * r_3178)))), y_3177, Add(c_3162.Get(2), ((V)((FdLibm.Sin(ToNum(a_3176)) * r_3178)))));
n0_3180 = Arr(((V)(FdLibm.Cos(ToNum(a_3176)))), ((V)(0D)), ((V)(FdLibm.Sin(ToNum(a_3176)))));
InvokeC(SP_3163, "line", ref _ic[517], Arr(Call(add_53, V.Undef, p0_3179, Arr(((V)(0D)), ((V)((-0.7))), ((V)(0D)))), Call(add_53, V.Undef, p0_3179, Arr(((V)(0D)), ((V)(0.7)), ((V)(0D))))), n0_3180, ((V)(0.12)));
InvokeC(SP_3163, "line", ref _ic[518], Arr(Call(add_53, V.Undef, p0_3179, Call(mul_55, V.Undef, Call(nz_57, V.Undef, Call(cr_56, V.Undef, Y3_59, n0_3180)), ((V)((-0.6))))), Call(add_53, V.Undef, p0_3179, Call(mul_55, V.Undef, Call(nz_57, V.Undef, Call(cr_56, V.Undef, Y3_59, n0_3180)), ((V)(0.6))))), n0_3180, ((V)(0.12)));
return default;
}, 1, "", true));
Call(on_2894, V.Undef, VS_2898, Arr(SP_3163));
}
IB_2899 = InvokeC(o_2892, "find", ref _ic[522], Fn((V _arrowThis3188, int _argc3181, V S0_3187, V _a3184, V _a3185, V _a3186, V[] _rest3182) => {
return ((SEqS(GetC(S0_3187, "col", ref _ic[520]), "#d8b88a") && !(Truthy(GetC(S0_3187, "par", ref _ic[521])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(IB_2899)) {
Tup L_3189 = default;
L_3189 = CallT(bbS_52, V.Undef, IB_2899);
Call(on_2894, V.Undef, IB_2899, Arr(Call(box_13, V.Undef, ((V)((ToNum(Add(L_3189.Get(0), L_3189.Get(1))) / 2D))), Add(L_3189.Get(2), ((V)(0.7))), Add(L_3189.Get(5), ((V)(0.05))), ((V)(1.6)), ((V)(1.1)), ((V)(0.25)), BR_24, Call(M__39, V.Undef, NewObj(3).Put("r", ((V)(0.15))).Put("shine", ((V)(1D))).Put("noOut", ((V)(1D))).V))), Z3_60);
}
return o_2892;
return default;
}, 1, "", true);
Set(N_21, "ikebana26", Fn((V _arrowThis3197, int _argc3190, V S_3196, V _a3193, V _a3194, V _a3195, V[] _rest3191) => {
V B_3198 = default;
V D_3199 = default;
B_3198 = InvokeC(N_21, "ikebana25x", ref _ic[523], S_3196);
D_3199 = Object_assign(NewObj(0).V, B_3198);
Set(D_3199, "build", Fn((V _arrowThis3207, int _argc3200, V _a3202, V _a3203, V _a3204, V _a3205, V[] _rest3201) => {
V a_3206 = default;
a_3206 = RestArgs(0, _argc3200, _a3202, _a3203, _a3204, _a3205, _rest3201);
return Call(ikeMore_86, V.Undef, InvokeSpread(B_3198, "build", new ArrBuilder().Spread(a_3206).V));
}, 1, "", true));
return D_3199;
return default;
}, 1, "", true));
terraMore_87 = Fn((V _arrowThis3215, int _argc3208, V o_3214, V _a3211, V _a3212, V _a3213, V[] _rest3209) => {
V on_3216 = default;
V R_3217 = default;
V GRb_3218 = default;
V RK_3219 = default;
double GY_3220 = 0;
double GRr_3221 = 0;
V gH_3222 = default;
V ok_3223 = default;
on_3216 = Call(glue_33, V.Undef, o_3214);
R_3217 = Call(R0_34, V.Undef, ((V)("ter26")));
GRb_3218 = InvokeC(o_3214, "find", ref _ic[526], Fn((V _arrowThis3231, int _argc3224, V S0_3230, V _a3227, V _a3228, V _a3229, V[] _rest3225) => {
return ((SEqS(GetC(S0_3230, "col", ref _ic[524]), "#5a8f3a") && !(Truthy(GetC(S0_3230, "par", ref _ic[525])))) ? V.True : V.False);
}, 1, "", true));
RK_3219 = InvokeC(o_3214, "find", ref _ic[529], Fn((V _arrowThis3239, int _argc3232, V S0_3238, V _a3235, V _a3236, V _a3237, V[] _rest3233) => {
return ((SEqS(GetC(S0_3238, "col", ref _ic[527]), "#7a6a5a") && !(Truthy(GetC(S0_3238, "par", ref _ic[528])))) ? V.True : V.False);
}, 1, "", true));
GY_3220 = 40.5;
GRr_3221 = 15.6;
gH_3222 = Fn((V _arrowThis3248, int _argc3240, V x_3246, V z_3247, V _a3244, V _a3245, V[] _rest3241) => {
return ((V)(((GY_3220 + ((GRr_3221 * 0.16) * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_3246) * ToNum(x_3246)) + (ToNum(z_3247) * ToNum(z_3247))) / (GRr_3221 * GRr_3221))))))) + 0.05)));
}, 2, "", true);
ok_3223 = Fn((V _arrowThis3257, int _argc3249, V x_3255, V z_3256, V _a3253, V _a3254, V[] _rest3250) => {
return ((((((Hypot((ToNum(x_3255) - 10.2), (ToNum(z_3256) - 5.2)) > 4.2) && (Hypot(ToNum(Add(x_3255, ((V)(9D)))), (ToNum(z_3256) - 6.5)) > 3.2)) && (Hypot(ToNum(x_3255), ToNum(z_3256)) > 4D)) && (Hypot(ToNum(x_3255), ToNum(z_3256)) < 14D)) && !(((LtN(x_3255, 2D) && GtN(x_3255, (-13D))) && (System.Math.Abs((ToNum(z_3256) - (9D - ((11D * ToNum(Add(x_3255, ((V)(12D))))) / 13D)))) < 2D)))) ? V.True : V.False);
}, 2, "", true);
if (Truthy(GRb_3218)) {
V kids_3258 = default;
V pts_3259 = default;
double tries_3260 = 0;
V PB_3261 = default;
kids_3258 = Arr();
pts_3259 = Arr();
tries_3260 = 0D;
while ((LtN(GetC(pts_3259, "length", ref _ic[530]), 16D) && (tries_3260++ < 400D))) {
double a_3262 = 0;
double r_3263 = 0;
double x_3264 = 0;
double z_3265 = 0;
a_3262 = ((ToNum(Call(R_3217, V.Undef)) * 2D) * PI_22);
r_3263 = (4D + (ToNum(Call(R_3217, V.Undef)) * 10D));
x_3264 = (FdLibm.Cos(a_3262) * r_3263);
z_3265 = (FdLibm.Sin(a_3262) * r_3263);
if (Truthy((Call(ok_3223, V.Undef, ((V)(x_3264)), ((V)(z_3265))) is var _t3274 && !Truthy(_t3274) ? _t3274 : InvokeC(pts_3259, "every", ref _ic[531], Fn((V _arrowThis3273, int _argc3266, V q_3272, V _a3269, V _a3270, V _a3271, V[] _rest3267) => {
return ((Hypot((ToNum(GetIdx(q_3272, 0D)) - x_3264), (ToNum(GetIdx(q_3272, 1D)) - z_3265)) > 2.6) ? V.True : V.False);
}, 1, "", true))))) {
InvokeC(pts_3259, "push", ref _ic[532], Arr(((V)(x_3264)), ((V)(z_3265))));
}
}
InvokeC(InvokeC(pts_3259, "sort", ref _ic[539], Fn((V _arrowThis3338, int _argc3330, V a_3336, V b_3337, V _a3334, V _a3335, V[] _rest3331) => {
return ((V)((ToNum(GetIdx(a_3336, 1D)) - ToNum(GetIdx(b_3337, 1D)))));
}, 2, "", true)), "forEach", ref _ic[540], Fn((V _arrowThis3287, int _argc3275, V _a3277, V i_3281, V _a3279, V _a3280, V[] _rest3276) => {
V y_3288 = default;
double kd_3289 = 0;
V x_3284 = default;
V z_3286 = default;
{ V _t3282 = ListOf(_a3277);
{ V _t3283 = GetIdx(_t3282, 0D);
x_3284 = _t3283; }
{ V _t3285 = GetIdx(_t3282, 1D);
z_3286 = _t3285; }
}
y_3288 = Call(gH_3222, V.Undef, x_3284, z_3286);
kd_3289 = (ToNum(i_3281) % 4D);
if ((kd_3289 < 2D)) {
double r_3290 = 0;
V M_3291 = default;
V D1_3292 = default;
r_3290 = (0.8 + (ToNum(Call(R_3217, V.Undef)) * 0.6));
M_3291 = Call(ball_12, V.Undef, x_3284, ((V)((ToNum(y_3288) - (r_3290 * 0.3)))), z_3286, ((V)(r_3290)), GetIdx(Arr(((V)("#4f8a30")), ((V)("#6fa83e")), ((V)("#3f7a2a")), ((V)("#86b84a"))), (ToNum(i_3281) % 4D)), NewObj(6).Put("sy", ((V)(0.55))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V);
D1_3292 = Call(dec_27, V.Undef, ((V)("#a8d070")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(dots_49, V.Undef, D1_3292, (CallT(caps_50, V.Undef, M_3291, ((V)(2D))).Get(0) is var _t3293 && Truthy(_t3293) ? _t3293 : GetIdx(GetC(M_3291, "faces", ref _ic[533]), 0D)), ((V)(0.6)), ((V)(0.12)), NewObj(1).Put("sh", ((V)(0.8))).V);
InvokeC(kids_3258, "push", ref _ic[534], M_3291, D1_3292);
} else {
if ((kd_3289 == 2D)) {
V FN_3294 = default;
V FL_3295 = default;
FN_3294 = Call(dec_27, V.Undef, ((V)("#3f8a34")));
FL_3295 = Call(dec_27, V.Undef, ((V)("#6fb84a")), NewObj(1).Put("op", ((V)(0.9))).V);
Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis3303, int _argc3296, V j_3302, V _a3299, V _a3300, V _a3301, V[] _rest3297) => {
V a_3304 = default;
V e_3305 = default;
a_3304 = Add(((V)((((ToNum(j_3302) / 5D) * 2D) * PI_22))), i_3281);
e_3305 = Arr(Add(x_3284, ((V)((FdLibm.Cos(ToNum(a_3304)) * 2.2)))), Add(y_3288, ((V)(0.9))), Add(z_3286, ((V)((FdLibm.Sin(ToNum(a_3304)) * 2.2)))));
InvokeC(FN_3294, "line", ref _ic[535], Arr(Arr(x_3284, y_3288, z_3286), Arr(Add(x_3284, ((V)((FdLibm.Cos(ToNum(a_3304)) * 1.1)))), Add(y_3288, ((V)(0.8))), Add(z_3286, ((V)((FdLibm.Sin(ToNum(a_3304)) * 1.1))))), e_3305), Y3_59, ((V)(0.12)));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis3313, int _argc3306, V k2_3312, V _a3309, V _a3310, V _a3311, V[] _rest3307) => {
double t_3314 = 0;
V b_3315 = default;
V sd_3316 = default;
t_3314 = (0.3 + (ToNum(k2_3312) * 0.17));
b_3315 = Arr(Add(x_3284, ((V)(((FdLibm.Cos(ToNum(a_3304)) * 2.2) * t_3314)))), Add(y_3288, ((V)((0.9 * Min(1D, (t_3314 * 1.6)))))), Add(z_3286, ((V)(((FdLibm.Sin(ToNum(a_3304)) * 2.2) * t_3314)))));
sd_3316 = Arr(((V)((-FdLibm.Sin(ToNum(a_3304))))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(a_3304)))));
InvokeC(FL_3295, "line", ref _ic[536], Arr(Call(add_53, V.Undef, b_3315, Call(mul_55, V.Undef, sd_3316, ((V)((-0.4))))), Call(add_53, V.Undef, b_3315, Call(mul_55, V.Undef, sd_3316, ((V)(0.4))))), Y3_59, ((V)(0.14)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(kids_3258, "push", ref _ic[537], FN_3294, FL_3295);
} else {
double h_3317 = 0;
V STm_3318 = default;
V CP_3319 = default;
V WD_3320 = default;
h_3317 = (1.3 + (ToNum(Call(R_3217, V.Undef)) * 0.5));
STm_3318 = Call(cyl_14, V.Undef, x_3284, ((V)((ToNum(y_3288) - 0.1))), z_3286, ((V)(0.28)), ((V)(h_3317)), ((V)("#f2ead8")), NewObj(2).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V);
CP_3319 = Call(ball_12, V.Undef, x_3284, ((V)((ToNum(Add(y_3288, ((V)(h_3317)))) - 0.35))), z_3286, ((V)(0.85)), ((V)("#d8342a")), NewObj(3).Put("sy", ((V)(0.55))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V);
WD_3320 = Call(dec_27, V.Undef, ((V)("#ffffff")));
Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis3328, int _argc3321, V j_3327, V _a3324, V _a3325, V _a3326, V[] _rest3322) => {
V a_3329 = default;
a_3329 = Add(((V)((ToNum(j_3327) * 1.3))), i_3281);
Call(spot_28, V.Undef, WD_3320, Arr(Add(x_3284, ((V)((FdLibm.Cos(ToNum(a_3329)) * 0.45)))), Add(Add(y_3288, ((V)(h_3317))), ((V)(0.12))), Add(z_3286, ((V)((FdLibm.Sin(ToNum(a_3329)) * 0.45))))), Call(nz_57, V.Undef, Arr(((V)((FdLibm.Cos(ToNum(a_3329)) * 0.5))), ((V)(1D)), ((V)((FdLibm.Sin(ToNum(a_3329)) * 0.5))))), ((V)(0.13)), ((V)(0.13)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
InvokeC(kids_3258, "push", ref _ic[538], STm_3318, CP_3319, WD_3320);
}
}
return default;
}, 2, "", true));
PB_3261 = InvokeC(Call(rep_35, V.Undef, ((V)(12D)), Fn((V _arrowThis3355, int _argc3348, V i_3354, V _a3351, V _a3352, V _a3353, V[] _rest3349) => {
double a_3356 = 0;
double x_3357 = 0;
double z_3358 = 0;
a_3356 = (((ToNum(i_3354) / 12D) * 2D) * PI_22);
x_3357 = (10.2 + (FdLibm.Cos(a_3356) * 3.2));
z_3358 = (5.2 + (FdLibm.Sin(a_3356) * 2.4));
return Call(ball_12, V.Undef, ((V)(x_3357)), ((V)((ToNum(Call(gH_3222, V.Undef, ((V)(x_3357)), ((V)(z_3358)))) - 0.2))), ((V)(z_3358)), ((V)((0.38 + (ToNum(Call(R_3217, V.Undef)) * 0.2)))), GetIdx(Arr(((V)("#c9c4ba")), ((V)("#a8a399")), ((V)("#e2ddd2"))), (ToNum(i_3354) % 3D)), NewObj(5).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(7D))).Put("shine", ((V)(0D))).Put("noOut", ((V)(1D))).V);
return default;
}, 1, "", true)), "sort", ref _ic[541], Fn((V _arrowThis3347, int _argc3339, V a_3345, V b_3346, V _a3343, V _a3344, V[] _rest3340) => {
return ((V)((ToNum(CallT(cen_63, V.Undef, a_3345).Get(2)) - ToNum(CallT(cen_63, V.Undef, b_3346).Get(2)))));
}, 2, "", true));
Call(on_3216, V.Undef, GRb_3218, InvokeC(kids_3258, "concat", ref _ic[542], PB_3261));
}
InvokeC(InvokeC(o_3214, "filter", ref _ic[547], Fn((V _arrowThis3407, int _argc3400, V S0_3406, V _a3403, V _a3404, V _a3405, V[] _rest3401) => {
return ((InvokeC(Arr(((V)("#7a6a5a")), ((V)("#6a5a4a")), ((V)("#5a4a3a")), ((V)("#4e4034"))), "includes", ref _ic[544], GetC(S0_3406, "col", ref _ic[543])) is var _t3408 && !Truthy(_t3408) ? _t3408 : (!(Truthy(GetC(S0_3406, "par", ref _ic[545]))) ? V.True : V.False)) is var _t3409 && !Truthy(_t3409) ? _t3409 : GetC(S0_3406, "pts", ref _ic[546]));
}, 1, "", true)), "forEach", ref _ic[548], Fn((V _arrowThis3366, int _argc3359, V S0_3365, V _a3362, V _a3363, V _a3364, V[] _rest3360) => {
Tup L_3367 = default;
V c_3368 = default;
V f_3369 = default;
V LC_3370 = default;
V LY_3371 = default;
V CK_3372 = default;
L_3367 = CallT(bbS_52, V.Undef, S0_3365);
c_3368 = Call(cen_63, V.Undef, S0_3365);
f_3369 = Call(eS_64, V.Undef, c_3368, ((V)(((ToNum(L_3367.Get(1)) - ToNum(L_3367.Get(0))) / 2D))), ((V)(((ToNum(L_3367.Get(3)) - ToNum(L_3367.Get(2))) / 2D))), ((V)(((ToNum(L_3367.Get(5)) - ToNum(L_3367.Get(4))) / 2D))));
LC_3370 = Call(dec_27, V.Undef, ((V)("#c9d08a")), NewObj(1).Put("op", ((V)(0.7))).V);
LY_3371 = Call(dec_27, V.Undef, ((V)("#e8d890")), NewObj(1).Put("op", ((V)(0.6))).V);
CK_3372 = Call(dec_27, V.Undef, ((V)("#3a2e24")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(rep_35, V.Undef, ((V)(10D)), Fn((V _arrowThis3380, int _argc3373, V i_3379, V _a3376, V _a3377, V _a3378, V[] _rest3374) => {
V p0_3381 = default;
V n0_3382 = default;
{ Tup _t3383 = CallT(f_3369, V.Undef, Arr(((V)(((ToNum(Call(R_3217, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_3217, V.Undef)) - 0.5) * 1.6))), ((V)(((ToNum(Call(R_3217, V.Undef)) - 0.5) * 2D))))).Listed();
p0_3381 = _t3383.Get(0);
n0_3382 = _t3383.Get(1);
}
Call(spot_28, V.Undef, (NumTruthy((ToNum(i_3379) % 2D)) ? LC_3370 : LY_3371), p0_3381, n0_3382, ((V)((0.35 + (ToNum(Call(R_3217, V.Undef)) * 0.4)))), ((V)((0.25 + (ToNum(Call(R_3217, V.Undef)) * 0.3)))), ((V)((ToNum(Call(R_3217, V.Undef)) * 3D))), ((V)(7D)));
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis3390, int _argc3384, V _a3386, V _a3387, V _a3388, V _a3389, V[] _rest3385) => {
V d0_3391 = default;
d0_3391 = Arr(((V)(((ToNum(Call(R_3217, V.Undef)) - 0.5) * 2D))), ((V)((ToNum(Call(R_3217, V.Undef)) - 0.7))), ((V)(((ToNum(Call(R_3217, V.Undef)) - 0.5) * 2D))));
Call(lineOn_65, V.Undef, CK_3372, Fn((V _arrowThis3399, int _argc3392, V t_3398, V _a3395, V _a3396, V _a3397, V[] _rest3393) => {
return Call(f_3369, V.Undef, Call(add_53, V.Undef, d0_3391, Arr(((V)((ToNum(t_3398) * 0.3))), ((V)((ToNum(t_3398) * 0.4))), ((V)(0D)))));
}, 1, "", true), ((V)(4D)), ((V)(0.12)));
return default;
}, 0, "", true));
Call(on_3216, V.Undef, S0_3365, Arr(LC_3370, LY_3371, CK_3372));
return default;
}, 1, "", true));
if (Truthy(RK_3219)) {
V vines_3410 = default;
vines_3410 = Call(rep_35, V.Undef, ((V)(6D)), Fn((V _arrowThis3418, int _argc3411, V i_3417, V _a3414, V _a3415, V _a3416, V[] _rest3412) => {
double a_3419 = 0;
double r0_3420 = 0;
V p0_3421 = default;
double L_3422 = 0;
V P3_3423 = default;
V VP_3424 = default;
a_3419 = ((((ToNum(i_3417) / 6D) * 2D) * PI_22) + 0.4);
r0_3420 = 9.6;
p0_3421 = Arr(((V)((FdLibm.Cos(a_3419) * r0_3420))), ((V)(29.6)), ((V)((FdLibm.Sin(a_3419) * r0_3420))));
L_3422 = (5D + ((ToNum(i_3417) % 3D) * 2.2));
P3_3423 = Arr(p0_3421, Arr(((V)((ToNum(GetIdx(p0_3421, 0D)) * 1.06))), ((V)((ToNum(GetIdx(p0_3421, 1D)) - (L_3422 * 0.5)))), ((V)((ToNum(GetIdx(p0_3421, 2D)) * 1.06)))), Arr(((V)(((ToNum(GetIdx(p0_3421, 0D)) * 1.02) + 0.6))), ((V)((ToNum(GetIdx(p0_3421, 1D)) - L_3422))), ((V)((ToNum(GetIdx(p0_3421, 2D)) * 1.02)))));
VP_3424 = Call(pipe_37, V.Undef, P3_3423, ((V)(0.16)), ((V)("#4f7a32")), NewObj(1).Put("n", ((V)(4D))).V);
return InvokeC(VP_3424, "concat", ref _ic[549], Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis3432, int _argc3425, V j_3431, V _a3428, V _a3429, V _a3430, V[] _rest3426) => {
V q_3433 = default;
q_3433 = GetIdx(P3_3423, (1D + (ToNum(j_3431) % 2D)));
return Call(ball_12, V.Undef, Add(GetIdx(q_3433, 0D), ((V)(((ToNum(j_3431) - 1D) * 0.6)))), ((V)((ToNum(Add(GetIdx(q_3433, 1D), ((V)(0.6)))) - (ToNum(j_3431) * 0.9)))), GetIdx(q_3433, 2D), ((V)(0.65)), ((V)((NumTruthy((ToNum(j_3431) % 2D)) ? "#5f9a3e" : "#3f7a2a"))), NewObj(6).Put("sx", ((V)(1.3))).Put("sy", ((V)(0.4))).Put("k", ((V)(3D))).Put("n", ((V)(7D))).Put("shine", ((V)(0D))).Put("noOut", ((V)(1D))).V);
return default;
}, 1, "", true)));
return default;
}, 1, "", true));
Call(on_3216, V.Undef, RK_3219, InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(vines_3410).V));
}
return o_3214;
return default;
}, 1, "", true);
Set(N_21, "terra26", Fn((V _arrowThis3441, int _argc3434, V S_3440, V _a3437, V _a3438, V _a3439, V[] _rest3435) => {
V B_3442 = default;
V D_3443 = default;
V fx0_3444 = default;
B_3442 = InvokeC(N_21, "terra25x", ref _ic[550], S_3440);
D_3443 = Object_assign(NewObj(0).V, B_3442);
if (Truthy(GetC(B_3442, "layers", ref _ic[551]))) {
Set(D_3443, "layers", InvokeC(GetC(B_3442, "layers", ref _ic[552]), "map", ref _ic[553], Fn((V _arrowThis3453, int _argc3445, V L_3451, V i_3452, V _a3449, V _a3450, V[] _rest3446) => {
return Object_assign(NewObj(0).V, L_3451, NewObj(1).Put("build", Fn((V _arrowThis3461, int _argc3454, V _a3456, V _a3457, V _a3458, V _a3459, V[] _rest3455) => {
V o_3462 = default;
V a_3460 = default;
a_3460 = RestArgs(0, _argc3454, _a3456, _a3457, _a3458, _a3459, _rest3455);
o_3462 = InvokeSpread(L_3451, "build", new ArrBuilder().Spread(a_3460).V);
return (SEqN(i_3452, 0D) ? Call(terraMore_87, V.Undef, o_3462) : o_3462);
return default;
}, 1, "build", true)).V);
}, 2, "", true)));
}
fx0_3444 = GetC(B_3442, "fx", ref _ic[554]);
Set(D_3443, "fx", Fn((V _arrowThis3470, int _argc3463, V c_3469, V _a3466, V _a3467, V _a3468, V[] _rest3464) => {
V F_3471 = default;
V p_3472 = default;
V k_3473 = default;
JsStrBuf f_3474 = null;
F_3471 = (Truthy(fx0_3444) ? Object_assign(NewObj(0).V, (Call(fx0_3444, V.Undef, c_3469) is var _t3475 && Truthy(_t3475) ? _t3475 : NewObj(0).V)) : NewObj(0).V);
p_3472 = GetC(c_3469, "p", ref _ic[555]);
k_3473 = GetC(c_3469, "k", ref _ic[556]);
f_3474 = new JsStrBuf("");
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis3483, int _argc3476, V i_3482, V _a3479, V _a3480, V _a3481, V[] _rest3477) => {
double a_3484 = 0;
double x_3485 = 0;
double z_3486 = 0;
Tup q0_3487 = default;
Tup q1_3488 = default;
V d_3489 = default;
V dx_3490 = default;
a_3484 = ((ToNum(i_3482) * 2.1) + 0.5);
x_3485 = (FdLibm.Cos(a_3484) * 9D);
z_3486 = (FdLibm.Sin(a_3484) * 9D);
q0_3487 = CallT(p_3472, V.Undef, ((V)(x_3485)), ((V)(25D)), ((V)(z_3486)));
q1_3488 = CallT(p_3472, V.Undef, ((V)((FdLibm.Cos(a_3484) * 13.8))), ((V)(2.2)), ((V)((FdLibm.Sin(a_3484) * 13.8))));
d_3489 = Call(f1_20, V.Undef, ((V)((ToNum(q1_3488.Get(1)) - ToNum(q0_3487.Get(1))))));
dx_3490 = Call(f1_20, V.Undef, ((V)((ToNum(q1_3488.Get(0)) - ToNum(q0_3487.Get(0))))));
f_3474.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, q0_3487.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, q0_3487.Get(1))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(k_3473)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((0.55 * ToNum(k_3473)))))).S("\" fill=\"#bfe8ff\" stroke=\"#5aa8d8\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.12 * ToNum(k_3473)))))).S("\" opacity=\"0\"><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;").V(dx_3490).S(" ").V(d_3489).S("\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)(((-ToNum(i_3482)) * 1.1))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;0.95;0.95;0\" keyTimes=\"0;0.1;0.9;1\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)(((-ToNum(i_3482)) * 1.1))))).S("s\" repeatCount=\"indefinite\"/></ellipse>");
f_3474.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, q1_3488.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, q1_3488.Get(1))).S("\" rx=\"1\" ry=\"1\" fill=\"none\" stroke=\"#e8fbff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.18 * ToNum(k_3473)))))).S("\" opacity=\"0\"><animate attributeName=\"rx\" values=\"").V(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(k_3473)))))).S(";").V(Call(f1_20, V.Undef, ((V)((2.4 * ToNum(k_3473)))))).S("\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((((-ToNum(i_3482)) * 1.1) + 1.5))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"").V(Call(f1_20, V.Undef, ((V)(((0.3 * ToNum(k_3473)) * ToNum(SA_25)))))).S(";").V(Call(f1_20, V.Undef, ((V)(((2.4 * ToNum(k_3473)) * ToNum(SA_25)))))).S("\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((((-ToNum(i_3482)) * 1.1) + 1.5))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.9;0\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((((-ToNum(i_3482)) * 1.1) + 1.5))))).S("s\" repeatCount=\"indefinite\"/></ellipse>");
return default;
}, 1, "", true));
Set(F_3471, "front", ((V)(JsStrBuf.Begin().V((GetC(F_3471, "front", ref _ic[557]) is var _t3491 && Truthy(_t3491) ? _t3491 : ((V)("")))).S(f_3474.Str).End())));
return F_3471;
return default;
}, 1, "", true));
return D_3443;
return default;
}, 1, "", true));
big_88 = Fn((V _arrowThis3500, int _argc3492, V src_3498, V k_3499, V _a3496, V _a3497, V[] _rest3493) => {
return Fn((V _arrowThis3508, int _argc3501, V S_3507, V _a3504, V _a3505, V _a3506, V[] _rest3502) => {
V D_3509 = default;
V E_3510 = default;
D_3509 = InvokeK(N_21, src_3498, S_3507);
E_3510 = Object_assign(NewObj(0).V, D_3509, NewObj(3).Put("zs", ((V)((ToNum((GetC(D_3509, "zs", ref _ic[558]) is var _t3511 && Truthy(_t3511) ? _t3511 : ((V)(1D)))) * ToNum(k_3499))))).Put("w", ((V)((ToNum(GetC(D_3509, "w", ref _ic[559])) * ToNum(k_3499))))).Put("d", ((V)((ToNum(GetC(D_3509, "d", ref _ic[560])) * ToNum(k_3499))))).V);
if (Truthy(GetC(D_3509, "use", ref _ic[561]))) {
Set(E_3510, "use", Object_assign(NewObj(0).V, GetC(D_3509, "use", ref _ic[562]), NewObj(2).Put("x", ((V)((ToNum(GetC(GetC(D_3509, "use", ref _ic[563]), "x", ref _ic[564])) * ToNum(k_3499))))).Put("z", ((V)((ToNum(GetC(GetC(D_3509, "use", ref _ic[565]), "z", ref _ic[566])) * ToNum(k_3499))))).V));
}
if (Truthy(GetC(D_3509, "seats", ref _ic[567]))) {
Set(E_3510, "seats", InvokeC(GetC(D_3509, "seats", ref _ic[571]), "map", ref _ic[572], Fn((V _arrowThis3519, int _argc3512, V q_3518, V _a3515, V _a3516, V _a3517, V[] _rest3513) => {
return Object_assign(NewObj(0).V, q_3518, NewObj(3).Put("x", ((V)((ToNum(GetC(q_3518, "x", ref _ic[568])) * ToNum(k_3499))))).Put("z", ((V)((ToNum(GetC(q_3518, "z", ref _ic[569])) * ToNum(k_3499))))).Put("h", ((V)((ToNum(GetC(q_3518, "h", ref _ic[570])) * ToNum(k_3499))))).V);
}, 1, "", true)));
}
return E_3510;
return default;
}, 1, "", true);
}, 2, "", true);
Set(N_21, "cube26", Call(big_88, V.Undef, ((V)("cube23")), ((V)(1.25))));
Set(N_21, "arch26", Call(big_88, V.Undef, ((V)("arch23")), ((V)(1.18))));
Set(N_21, "lib26", Call(big_88, V.Undef, ((V)("lib23")), ((V)(1.18))));
Set(N_21, "arc26", Call(big_88, V.Undef, ((V)("arc23")), ((V)(1.2))));
Set(RD_8, "SET26", NewObj(14).Put("LIV-120", NewObj(2).Put("spec", ((V)("abc26"))).Put("note", ((V)("Chunky beech toy blocks with painted borders and embossed letters, numbers, stars and hearts on every face, a little chipped from play. Four stacked in a wobbly tower and two loose ones on the floor."))).V).Put("LIV-050", NewObj(3).Put("spec", ((V)("papasan26"))).Put("colors", Arr(NewObj(2).Put("n", ((V)("Blush Velvet"))).Put("c", ((V)("#d98c95"))).V, NewObj(2).Put("n", ((V)("Mustard Velvet"))).Put("c", ((V)("#c99a2e"))).V, NewObj(2).Put("n", ((V)("Emerald Velvet"))).Put("c", ((V)("#1f6a4c"))).V, NewObj(2).Put("n", ((V)("Navy Velvet"))).Put("c", ((V)("#2b3f7a"))).V, NewObj(2).Put("n", ((V)("Rust Velvet"))).Put("c", ((V)("#a8492b"))).V, NewObj(2).Put("n", ((V)("Ivory Boucl\u00e9"))).Put("c", ((V)("#ece5d6"))).V)).Put("note", ((V)("A papasan on a black and brass swivel base: the woven rattan bowl tilts back so its high back holds you, with binding bands and a wrapped rim. A deep round velvet cushion with pleats running into buttons and a piped edge, a plump channelled head pillow against the back and a gold tassel on the rim."))).V).Put("LIV-062", NewObj(2).Put("spec", ((V)("alab26"))).Put("note", ((V)("A sculptural totem of six hand-carved alabaster pieces (a rough block, a soft disc, a sphere, a chiselled drum, a river pebble and an open bowl shade) on bronze spacers over a square bronze plinth. Amber and white veins wrap round every stone and the light glows from inside, breathing from stone to stone."))).V).Put("LIV-107", NewObj(3).Put("spec", ((V)("chester26V"))).Put("colors", Arr(NewObj(2).Put("n", ((V)("Midnight Sapphire Velvet"))).Put("c", ((V)("#22306a"))).V, NewObj(2).Put("n", ((V)("Oxblood Velvet"))).Put("c", ((V)("#6a1c26"))).V, NewObj(2).Put("n", ((V)("Deep Emerald Velvet"))).Put("c", ((V)("#145c40"))).V, NewObj(2).Put("n", ((V)("Plum Velvet"))).Put("c", ((V)("#4e2052"))).V, NewObj(2).Put("n", ((V)("Old Gold Velvet"))).Put("c", ((V)("#b8862a"))).V, NewObj(2).Put("n", ((V)("Dusty Rose Velvet"))).Put("c", ((V)("#c98a8e"))).V, NewObj(2).Put("n", ((V)("Charcoal Velvet"))).Put("c", ((V)("#3a3a40"))).V)).Put("note", ((V)("A classic chesterfield in soft velvet with real deep buttoning across the back and inside both arms: buttons in a diamond grid, pleats folding between them and down to the seat. Rolled scroll arms, piped seat cushions, walnut bun feet on brass castors, two velvet pillows with tassels, a knit throw and an open paperback."))).V).Put("LIV-056", NewObj(2).Put("spec", ((V)("live26"))).Put("note", ((V)("A thick walnut slab with flowing grain, fine pores and ray flecks round two knots, a resin-filled crack held by bowties and a pale sapwood rim with bark, on brushed black steel frames. A turned bowl heaped with a red apple, an orange, a lemon, a green pear and two bananas, a latte and a book."))).V).Put("LIV-007", NewObj(1).Put("spec", ((V)("cube26"))).V).Put("LIV-047", NewObj(1).Put("spec", ((V)("arch26"))).V).Put("LIV-067", NewObj(1).Put("spec", ((V)("lib26"))).V).Put("LIV-087", NewObj(1).Put("spec", ((V)("arc26"))).V).Put("LIV-068", NewObj(1).Put("spec", ((V)("ikebana26"))).V).Put("LIV-111", NewObj(1).Put("note", ((V)("A gilded rococo coffee table: an oval white marble top over a gold-leaf apron carved with C-scrolls and bead rows, on fluted cabriole legs. A cut-crystal carafe of water and two tumblers with ice and lemon on a gold tray, a vase of layered roses with buds, leaves and baby\u2019s breath, and a leather book with a gilt title."))).V).Put("LIV-083", NewObj(3).Put("spec", ((V)("liquid26"))).Put("live", ((V)(""))).Put("note", ((V)("A mirror-chrome console that looks poured: its legs flow up like liquid metal into the top, reflecting the room, with drips frozen under the edge. A dark glass vase with a dried branch and a chrome droplet on top."))).V).Put("LIV-088", NewObj(2).Put("spec", ((V)("chrono26"))).Put("note", ((V)("A black marble plinth with white veins and a brass inlay. On the left a navy enamel clock sphere with a white dial and ticking hands floats over a glowing magnetic pad, held in three brass armillary rings that circle it. On the right a real iron meteorite, pitted and rusty, with a polished cut face showing its silver crystal pattern, on a walnut stand."))).V).Put("LIV-100", NewObj(1).Put("spec", ((V)("terra26"))).V).V);
edit25_89 = GetC(RD_8, "edit", ref _ic[573]);
Set(RD_8, "edit", Fn((V _arrowThis3527, int _argc3520, V rows_3526, V _a3523, V _a3524, V _a3525, V[] _rest3521) => {
return InvokeC(Call(edit25_89, V.Undef, rows_3526), "map", ref _ic[578], Fn((V _arrowThis3535, int _argc3528, V r_3534, V _a3531, V _a3532, V _a3533, V[] _rest3529) => {
return (Truthy(GetK(GetC(RD_8, "SET26", ref _ic[576]), GetC(r_3534, "id", ref _ic[577]))) ? Object_assign(NewObj(0).V, r_3534, GetK(GetC(RD_8, "SET26", ref _ic[574]), GetC(r_3534, "id", ref _ic[575]))) : r_3534);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "PLUS26", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
