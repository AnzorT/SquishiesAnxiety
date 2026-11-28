// reno-plus25.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus25_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^#([0-9a-f]{6})$", "i");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("^#[6-8]", "");

        static readonly IC[] _ic = new IC[1766];
        public static void Run()
        {
Call(Named(boot_121 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V ball_12 = default;
V box_13 = default;
V cyl_14 = default;
V cush_15 = default;
V arcW_16 = default;
V pillowZ_17 = default;
V shade_18 = default;
V mix_19 = default;
V f1_20 = default;
V N_21 = default;
double PI_22 = 0;
V GOLD_23 = default;
V dec_24 = default;
V spot_25 = default;
V at_26 = default;
V glue_27 = default;
V R0_28 = default;
V rep_29 = default;
V add_30 = default;
V sub_31 = default;
V mul_32 = default;
V dt_33 = default;
V cr_34 = default;
V nz_35 = default;
V X3_36 = default;
V Y3_37 = default;
V bbS_38 = default;
V fr2_39 = default;
V area_40 = default;
V shrinkP_41 = default;
V clip_42 = default;
V inP_43 = default;
V ext2_44 = default;
V hatch_45 = default;
V wavy_46 = default;
V outline_47 = default;
V dots_48 = default;
V ringL_49 = default;
V caps_50 = default;
V sides_51 = default;
V isFab_52 = default;
V padFx_53 = default;
V splitL_54 = default;
V mergeBB_55 = default;
V knit_56 = default;
V levTex_57 = default;
V velvet_58 = default;
V chesTex_59 = default;
V apronTex_60 = default;
V CF_61 = default;
V thrTex_62 = default;
V gyro_63 = default;
V mvPts_64 = default;
V thrFix_65 = default;
V thrGlue_66 = default;
V grain_67 = default;
V chesWrap_68 = default;
V F0of_69 = default;
V leaTex_70 = default;
V leaBase_71 = default;
V bouTex_72 = default;
V bouBase_73 = default;
V shearTex_74 = default;
V isDec_75 = default;
V lumOf_76 = default;
V mtex_77 = default;
V texWrap_78 = default;
V pitPil_79 = default;
V roles_80 = default;
V UPH_81 = default;
V bigF_82 = default;
V fleck_83 = default;
V WH2_84 = default;
V crease_85 = default;
V frontF_86 = default;
V stitchRing_87 = default;
V sideOf_88 = default;
V armThrow_89 = default;
V rsWrap_90 = default;
V plaidTex_91 = default;
V scanTex_92 = default;
V cogTex_93 = default;
V velTex_94 = default;
V foldTex_95 = default;
V wingGlue_96 = default;
V wingTex_97 = default;
V cylPt_98 = default;
V ringD_99 = default;
V chesRA_100 = default;
V rollTop_101 = default;
V velX_102 = default;
V leaX_103 = default;
V bouX_104 = default;
V chesX_105 = default;
V AL62_106 = default;
V PF_107 = default;
V pfP_108 = default;
V pfL_109 = default;
V POUFK_110 = default;
V hexRGB_111 = default;
V pfKind_112 = default;
V luxFix_113 = default;
V edit24_114 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[0]);
X_9 = GetC(G("window"), "House3D", ref _ic[1]);
if (!(Truthy(((((((RD_8 is var _t115 && !Truthy(_t115) ? _t115 : GetC(RD_8, "PLUS24", ref _ic[2])) is var _t116 && !Truthy(_t116) ? _t116 : GetC(RD_8, "H24", ref _ic[3])) is var _t117 && !Truthy(_t117) ? _t117 : GetC(RD_8, "H22", ref _ic[4])) is var _t118 && !Truthy(_t118) ? _t118 : GetC(RD_8, "H16", ref _ic[5])) is var _t119 && !Truthy(_t119) ? _t119 : X_9) is var _t120 && !Truthy(_t120) ? _t120 : GetC(X_9, "K", ref _ic[6]))))) {
Call(G("setTimeout"), V.Undef, boot_121.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS25", ref _ic[7]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[8]);
{ V _t122 = K_10;
if (_t122.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t122));
{ V _t123 = Get(_t122, "solid");
solid_11 = _t123; }
{ V _t124 = Get(_t122, "ball");
ball_12 = _t124; }
{ V _t125 = Get(_t122, "box");
box_13 = _t125; }
{ V _t126 = Get(_t122, "cyl");
cyl_14 = _t126; }
{ V _t127 = Get(_t122, "cush");
cush_15 = _t127; }
{ V _t128 = Get(_t122, "arcW");
arcW_16 = _t128; }
{ V _t129 = Get(_t122, "pillowZ");
pillowZ_17 = _t129; }
{ V _t130 = Get(_t122, "shade");
shade_18 = _t130; }
{ V _t131 = Get(_t122, "mix");
mix_19 = _t131; }
{ V _t132 = Get(_t122, "f1");
f1_20 = _t132; } }
N_21 = GetC(RD_8, "N", ref _ic[9]);
PI_22 = System.Math.PI;
GOLD_23 = ((V)("#e2b14a"));
{ V _t133 = GetC(RD_8, "H24", ref _ic[10]);
if (_t133.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t133));
{ V _t134 = Get(_t133, "dec");
dec_24 = _t134; }
{ V _t135 = Get(_t133, "spot");
spot_25 = _t135; }
{ V _t136 = Get(_t133, "at");
at_26 = _t136; } }
{ V _t137 = GetC(RD_8, "H22", ref _ic[11]);
if (_t137.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t137));
{ V _t138 = Get(_t137, "glue");
glue_27 = _t138; }
{ V _t139 = Get(_t137, "R0");
R0_28 = _t139; } }
{ V _t140 = GetC(RD_8, "H16", ref _ic[12]);
if (_t140.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t140));
{ V _t141 = Get(_t140, "rep");
rep_29 = _t141; } }
add_30 = FnTup((V _arrowThis150, int _argc142, V a_148, V b_149, V _a146, V _a147, V[] _rest143) => {
return new Tup(Add(GetIdx(a_148, 0D), GetIdx(b_149, 0D)), Add(GetIdx(a_148, 1D), GetIdx(b_149, 1D)), Add(GetIdx(a_148, 2D), GetIdx(b_149, 2D)));
}, 2, "", true);
sub_31 = FnTup((V _arrowThis159, int _argc151, V a_157, V b_158, V _a155, V _a156, V[] _rest152) => {
return new Tup(((V)((ToNum(GetIdx(a_157, 0D)) - ToNum(GetIdx(b_158, 0D))))), ((V)((ToNum(GetIdx(a_157, 1D)) - ToNum(GetIdx(b_158, 1D))))), ((V)((ToNum(GetIdx(a_157, 2D)) - ToNum(GetIdx(b_158, 2D))))));
}, 2, "", true);
mul_32 = FnTup((V _arrowThis168, int _argc160, V a_166, V k_167, V _a164, V _a165, V[] _rest161) => {
return new Tup(((V)((ToNum(GetIdx(a_166, 0D)) * ToNum(k_167)))), ((V)((ToNum(GetIdx(a_166, 1D)) * ToNum(k_167)))), ((V)((ToNum(GetIdx(a_166, 2D)) * ToNum(k_167)))));
}, 2, "", true);
dt_33 = Fn((V _arrowThis177, int _argc169, V a_175, V b_176, V _a173, V _a174, V[] _rest170) => {
return ((V)((((ToNum(GetIdx(a_175, 0D)) * ToNum(GetIdx(b_176, 0D))) + (ToNum(GetIdx(a_175, 1D)) * ToNum(GetIdx(b_176, 1D)))) + (ToNum(GetIdx(a_175, 2D)) * ToNum(GetIdx(b_176, 2D))))));
}, 2, "", true);
cr_34 = FnTup((V _arrowThis186, int _argc178, V a_184, V b_185, V _a182, V _a183, V[] _rest179) => {
return new Tup(((V)(((ToNum(GetIdx(a_184, 1D)) * ToNum(GetIdx(b_185, 2D))) - (ToNum(GetIdx(a_184, 2D)) * ToNum(GetIdx(b_185, 1D)))))), ((V)(((ToNum(GetIdx(a_184, 2D)) * ToNum(GetIdx(b_185, 0D))) - (ToNum(GetIdx(a_184, 0D)) * ToNum(GetIdx(b_185, 2D)))))), ((V)(((ToNum(GetIdx(a_184, 0D)) * ToNum(GetIdx(b_185, 1D))) - (ToNum(GetIdx(a_184, 1D)) * ToNum(GetIdx(b_185, 0D)))))));
}, 2, "", true);
nz_35 = FnTup((V _arrowThis194, int _argc187, V a_193, V _a190, V _a191, V _a192, V[] _rest188) => {
V L_195 = default;
L_195 = (((V)(Hypot(ToNum(GetIdx(a_193, 0D)), ToNum(GetIdx(a_193, 1D)), ToNum(GetIdx(a_193, 2D))))) is var _t196 && Truthy(_t196) ? _t196 : ((V)(1D)));
return new Tup(((V)((ToNum(GetIdx(a_193, 0D)) / ToNum(L_195)))), ((V)((ToNum(GetIdx(a_193, 1D)) / ToNum(L_195)))), ((V)((ToNum(GetIdx(a_193, 2D)) / ToNum(L_195)))));
return default;
}, 1, "", true);
X3_36 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)));
Y3_37 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
bbS_38 = Fn((V _arrowThis204, int _argc197, V S_203, V _a200, V _a201, V _a202, V[] _rest198) => {
V L_205 = default;
L_205 = Arr(((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))));
InvokeC(GetC(S_203, "pts", ref _ic[13]), "forEach", ref _ic[14], Fn((V _arrowThis213, int _argc206, V p_212, V _a209, V _a210, V _a211, V[] _rest207) => {
{
double k_214 = 0;
k_214 = 0D;
while (true) {
if (!((k_214 < 3D))) break;
if (Lt(GetIdx(p_212, k_214), GetIdx(L_205, (2D * k_214)))) {
SetIdx(L_205, (2D * k_214), GetIdx(p_212, k_214));
}
if (Gt(GetIdx(p_212, k_214), GetIdx(L_205, ((2D * k_214) + 1D)))) {
SetIdx(L_205, ((2D * k_214) + 1D), GetIdx(p_212, k_214));
}
k_214++;
}
}
return default;
}, 1, "", true));
return L_205;
return default;
}, 1, "", true);
fr2_39 = Fn((V _arrowThis223, int _argc216, V F_222, V _a219, V _a220, V _a221, V[] _rest217) => {
V n_224 = default;
V u_225 = default;
V v_226 = default;
V o_227 = default;
n_224 = GetC(F_222, "n", ref _ic[15]);
u_225 = ((System.Math.Abs(ToNum(GetIdx(n_224, 1D))) > 0.9) ? X3_36 : Call(nz_35, V.Undef, Call(cr_34, V.Undef, Y3_37, n_224)));
v_226 = Call(nz_35, V.Undef, Call(cr_34, V.Undef, n_224, u_225));
o_227 = InvokeC(GetC(F_222, "q", ref _ic[18]), "reduce", ref _ic[19], FnTup((V _arrowThis236, int _argc228, V a_234, V p_235, V _a232, V _a233, V[] _rest229) => {
return CallT(add_30, V.Undef, a_234, Call(mul_32, V.Undef, p_235, ((V)((1D / ToNum(GetC(GetC(F_222, "q", ref _ic[16]), "length", ref _ic[17])))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
return NewObj(6).Put("n", n_224).Put("u", u_225).Put("v", v_226).Put("o", o_227).Put("P", InvokeC(GetC(F_222, "q", ref _ic[20]), "map", ref _ic[21], FnTup((V _arrowThis244, int _argc237, V p_243, V _a240, V _a241, V _a242, V[] _rest238) => {
V d_245 = default;
d_245 = Call(sub_31, V.Undef, p_243, o_227);
return new Tup(Call(dt_33, V.Undef, d_245, u_225), Call(dt_33, V.Undef, d_245, v_226));
return default;
}, 1, "", true))).Put("at", FnTup((V _arrowThis254, int _argc246, V a_252, V b_253, V _a250, V _a251, V[] _rest247) => {
return CallT(add_30, V.Undef, o_227, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_225, a_252), Call(mul_32, V.Undef, v_226, b_253)));
}, 2, "at", true)).V;
return default;
}, 1, "", true);
area_40 = Fn((V _arrowThis262, int _argc255, V P_261, V _a258, V _a259, V _a260, V[] _rest256) => {
double s_263 = 0;
s_263 = 0D;
{
double i_264 = 0;
i_264 = 0D;
while (true) {
if (!(Lt(((V)(i_264)), GetC(P_261, "length", ref _ic[22])))) break;
V a_266 = default;
V b_267 = default;
a_266 = GetIdx(P_261, i_264);
b_267 = GetIdx(P_261, ((i_264 + 1D) % ToNum(GetC(P_261, "length", ref _ic[23]))));
s_263 = (s_263 + ((ToNum(GetIdx(a_266, 0D)) * ToNum(GetIdx(b_267, 1D))) - (ToNum(GetIdx(b_267, 0D)) * ToNum(GetIdx(a_266, 1D)))));
i_264++;
}
}
return ((V)((s_263 / 2D)));
return default;
}, 1, "", true);
shrinkP_41 = Fn((V _arrowThis276, int _argc268, V P_274, V k_275, V _a272, V _a273, V[] _rest269) => {
return InvokeC(P_274, "map", ref _ic[24], FnTup((V _arrowThis284, int _argc277, V p_283, V _a280, V _a281, V _a282, V[] _rest278) => {
return new Tup(((V)((ToNum(GetIdx(p_283, 0D)) * ToNum(k_275)))), ((V)((ToNum(GetIdx(p_283, 1D)) * ToNum(k_275)))));
}, 1, "", true));
}, 2, "", true);
clip_42 = FnTup((V _arrowThis294, int _argc285, V P_291, V A_292, V B_293, V _a290, V[] _rest286) => {
double t0_295 = 0;
double t1_296 = 0;
Tup d_297 = default;
double sg_298 = 0;
t0_295 = 0D;
t1_296 = 1D;
d_297 = new Tup(((V)((ToNum(GetIdx(B_293, 0D)) - ToNum(GetIdx(A_292, 0D))))), ((V)((ToNum(GetIdx(B_293, 1D)) - ToNum(GetIdx(A_292, 1D))))));
sg_298 = (GtN(Call(area_40, V.Undef, P_291), 0D) ? 1D : (-1D));
{
double i_299 = 0;
i_299 = 0D;
while (true) {
if (!(Lt(((V)(i_299)), GetC(P_291, "length", ref _ic[25])))) break;
V p_301 = default;
V q_302 = default;
Tup e_303 = default;
Tup nn_304 = default;
double num_305 = 0;
double den_306 = 0;
double t_307 = 0;
p_301 = GetIdx(P_291, i_299);
q_302 = GetIdx(P_291, ((i_299 + 1D) % ToNum(GetC(P_291, "length", ref _ic[26]))));
e_303 = new Tup(((V)((ToNum(GetIdx(q_302, 0D)) - ToNum(GetIdx(p_301, 0D))))), ((V)((ToNum(GetIdx(q_302, 1D)) - ToNum(GetIdx(p_301, 1D))))));
nn_304 = ((sg_298 > 0D) ? new Tup(((V)((-ToNum(e_303.Get(1))))), e_303.Get(0)) : new Tup(e_303.Get(1), ((V)((-ToNum(e_303.Get(0)))))));
num_305 = ((ToNum(nn_304.Get(0)) * (ToNum(GetIdx(A_292, 0D)) - ToNum(GetIdx(p_301, 0D)))) + (ToNum(nn_304.Get(1)) * (ToNum(GetIdx(A_292, 1D)) - ToNum(GetIdx(p_301, 1D)))));
den_306 = ((ToNum(nn_304.Get(0)) * ToNum(d_297.Get(0))) + (ToNum(nn_304.Get(1)) * ToNum(d_297.Get(1))));
if ((System.Math.Abs(den_306) < 1.0e-9)) {
if ((num_305 < 0D)) {
return Tup.Of(V.Null);
}
goto _cont300;
}
t_307 = ((-num_305) / den_306);
if ((den_306 > 0D)) {
t0_295 = Max(t0_295, t_307);
} else {
t1_296 = Min(t1_296, t_307);
}
if ((t0_295 >= t1_296)) {
return Tup.Of(V.Null);
}
_cont300: ;
i_299++;
}
}
return new Tup(Arr(Add(GetIdx(A_292, 0D), ((V)((ToNum(d_297.Get(0)) * t0_295)))), Add(GetIdx(A_292, 1D), ((V)((ToNum(d_297.Get(1)) * t0_295))))), Arr(Add(GetIdx(A_292, 0D), ((V)((ToNum(d_297.Get(0)) * t1_296)))), Add(GetIdx(A_292, 1D), ((V)((ToNum(d_297.Get(1)) * t1_296))))));
return default;
}, 3, "", true);
inP_43 = Fn((V _arrowThis316, int _argc308, V P_314, V x_315, V _a312, V _a313, V[] _rest309) => {
double sg_317 = 0;
sg_317 = (GtN(Call(area_40, V.Undef, P_314), 0D) ? 1D : (-1D));
{
double i_318 = 0;
i_318 = 0D;
while (true) {
if (!(Lt(((V)(i_318)), GetC(P_314, "length", ref _ic[27])))) break;
V p_320 = default;
V q_321 = default;
p_320 = GetIdx(P_314, i_318);
q_321 = GetIdx(P_314, ((i_318 + 1D) % ToNum(GetC(P_314, "length", ref _ic[28]))));
if (((sg_317 * (((ToNum(GetIdx(q_321, 0D)) - ToNum(GetIdx(p_320, 0D))) * (ToNum(GetIdx(x_315, 1D)) - ToNum(GetIdx(p_320, 1D)))) - ((ToNum(GetIdx(q_321, 1D)) - ToNum(GetIdx(p_320, 1D))) * (ToNum(GetIdx(x_315, 0D)) - ToNum(GetIdx(p_320, 0D)))))) < 0D)) {
return (false ? V.True : V.False);
}
i_318++;
}
}
return (true ? V.True : V.False);
return default;
}, 2, "", true);
ext2_44 = Fn((V _arrowThis329, int _argc322, V P_328, V _a325, V _a326, V _a327, V[] _rest323) => {
return InvokeC(P_328, "reduce", ref _ic[29], Fn((V _arrowThis338, int _argc330, V m_336, V p_337, V _a334, V _a335, V[] _rest331) => {
return ((V)(Max(ToNum(m_336), Hypot(ToNum(GetIdx(p_337, 0D)), ToNum(GetIdx(p_337, 1D))))));
}, 2, "", true), ((V)(0D)));
}, 1, "", true);
hatch_45 = Fn((V _arrowThis351, int _argc339, V Ds_345, V F_346, V ang_347, V sp_348, V[] _rest340) => {
V G_352 = default;
V P_353 = default;
V R_354 = default;
Tup dir_355 = default;
Tup m_356 = default;
V m3_357 = default;
double off_358 = 0;
V L_359 = default;
double k_360 = 0;
double c_361 = 0;
V w_349 = default;
V o_350 = default;
w_349 = (_argc339 > 4 ? _rest340[0] : V.Undef);
o_350 = (_argc339 > 5 ? _rest340[1] : V.Undef);
o_350 = (o_350 is var _t362 && Truthy(_t362) ? _t362 : NewObj(0).V);
G_352 = Call(fr2_39, V.Undef, F_346);
P_353 = Call(shrinkP_41, V.Undef, GetC(G_352, "P", ref _ic[30]), (GetC(o_350, "sh", ref _ic[31]) is var _t363 && Truthy(_t363) ? _t363 : ((V)(0.96))));
R_354 = Add(Call(ext2_44, V.Undef, P_353), sp_348);
dir_355 = new Tup(((V)(FdLibm.Cos(ToNum(ang_347)))), ((V)(FdLibm.Sin(ToNum(ang_347)))));
m_356 = new Tup(((V)((-ToNum(dir_355.Get(1))))), dir_355.Get(0));
m3_357 = Call(add_30, V.Undef, Call(mul_32, V.Undef, GetC(G_352, "u", ref _ic[32]), m_356.Get(0)), Call(mul_32, V.Undef, GetC(G_352, "v", ref _ic[33]), m_356.Get(1)));
off_358 = (ToNum(Add(((V)((ToNum(Add(Call(dt_33, V.Undef, GetC(G_352, "o", ref _ic[34]), m3_357), (GetC(o_350, "ph", ref _ic[35]) is var _t364 && Truthy(_t364) ? _t364 : ((V)(0D))))) % ToNum(sp_348)))), sp_348)) % ToNum(sp_348));
L_359 = ((Ds_345.O is JsArray) ? Ds_345 : Arr(Ds_345));
k_360 = System.Math.Floor((ToNum(Add(Call(dt_33, V.Undef, GetC(G_352, "o", ref _ic[36]), m3_357), (GetC(o_350, "ph", ref _ic[37]) is var _t365 && Truthy(_t365) ? _t365 : ((V)(0D))))) / ToNum(sp_348)));
c_361 = 0D;
{
V s_366 = default;
s_366 = ((V)(((-ToNum(R_354)) - off_358)));
while (true) {
if (!(Le(s_366, R_354))) break;
V A_368 = default;
V B_369 = default;
V C_370 = default;
A_368 = Arr(((V)(((ToNum(m_356.Get(0)) * ToNum(s_366)) - (ToNum(dir_355.Get(0)) * ToNum(R_354))))), ((V)(((ToNum(m_356.Get(1)) * ToNum(s_366)) - (ToNum(dir_355.Get(1)) * ToNum(R_354))))));
B_369 = Arr(((V)(((ToNum(m_356.Get(0)) * ToNum(s_366)) + (ToNum(dir_355.Get(0)) * ToNum(R_354))))), ((V)(((ToNum(m_356.Get(1)) * ToNum(s_366)) + (ToNum(dir_355.Get(1)) * ToNum(R_354))))));
C_370 = Call(clip_42, V.Undef, P_353, A_368, B_369);
if (!(Truthy(C_370))) {
goto _cont367;
}
if (Lt(((V)(Hypot((ToNum(GetIdx(GetIdx(C_370, 1D), 0D)) - ToNum(GetIdx(GetIdx(C_370, 0D), 0D))), (ToNum(GetIdx(GetIdx(C_370, 1D), 1D)) - ToNum(GetIdx(GetIdx(C_370, 0D), 1D)))))), (GetC(o_350, "min", ref _ic[38]) is var _t371 && Truthy(_t371) ? _t371 : ((V)(0.6))))) {
goto _cont367;
}
InvokeC(GetIdx(L_359, (ToNum(Add(((V)((k_360 % ToNum(GetC(L_359, "length", ref _ic[40]))))), GetC(L_359, "length", ref _ic[41]))) % ToNum(GetC(L_359, "length", ref _ic[42])))), "line", ref _ic[43], Arr(InvokeSpread(G_352, "at", new ArrBuilder().Spread(GetIdx(C_370, 0D)).V), InvokeSpread(G_352, "at", new ArrBuilder().Spread(GetIdx(C_370, 1D)).V)), GetC(G_352, "n", ref _ic[39]), w_349);
c_361++;
_cont367: ;
s_366 = Add(s_366, sp_348);
k_360++;
}
}
return ((V)(c_361));
return default;
}, 6, "", true);
wavy_46 = Fn((V _arrowThis384, int _argc372, V D_378, V F_379, V f_380, V m_381, V[] _rest373) => {
V G_385 = default;
V P_386 = default;
V run_387 = default;
V flush_388 = default;
V w_382 = default;
V taper_383 = default;
w_382 = (_argc372 > 4 ? _rest373[0] : V.Undef);
taper_383 = (_argc372 > 5 ? _rest373[1] : V.Undef);
G_385 = Call(fr2_39, V.Undef, F_379);
P_386 = Call(shrinkP_41, V.Undef, GetC(G_385, "P", ref _ic[44]), ((V)(0.94)));
run_387 = Arr();
flush_388 = Fn((V _arrowThis395, int _argc389, V _a391, V _a392, V _a393, V _a394, V[] _rest390) => {
if (GtN(GetC(run_387, "length", ref _ic[45]), 1D)) {
InvokeC(D_378, "line", ref _ic[47], run_387, GetC(G_385, "n", ref _ic[46]), w_382, taper_383);
}
run_387 = Arr();
return default;
}, 0, "", true);
{
double i_396 = 0;
i_396 = 0D;
while (true) {
if (!(Le(((V)(i_396)), m_381))) break;
V q_398 = default;
q_398 = Call(f_380, V.Undef, ((V)((i_396 / ToNum(m_381)))), G_385);
if (Truthy((q_398 is var _t399 && !Truthy(_t399) ? _t399 : Call(inP_43, V.Undef, P_386, q_398)))) {
InvokeC(run_387, "push", ref _ic[49], InvokeC(G_385, "at", ref _ic[48], GetIdx(q_398, 0D), GetIdx(q_398, 1D)));
} else {
Call(flush_388, V.Undef);
}
i_396++;
}
}
Call(flush_388, V.Undef);
return default;
}, 6, "", true);
outline_47 = Fn((V _arrowThis410, int _argc400, V D_406, V F_407, V k_408, V w_409, V[] _rest401) => {
V G_411 = default;
V P_412 = default;
G_411 = Call(fr2_39, V.Undef, F_407);
P_412 = Call(shrinkP_41, V.Undef, GetC(G_411, "P", ref _ic[50]), k_408);
InvokeC(D_406, "line", ref _ic[55], InvokeC(InvokeC(P_412, "concat", ref _ic[52], Arr(GetIdx(P_412, 0D))), "map", ref _ic[53], Fn((V _arrowThis420, int _argc413, V p_419, V _a416, V _a417, V _a418, V[] _rest414) => {
return InvokeC(G_411, "at", ref _ic[51], GetIdx(p_419, 0D), GetIdx(p_419, 1D));
}, 1, "", true)), GetC(G_411, "n", ref _ic[54]), w_409);
return default;
}, 4, "", true);
dots_48 = Fn((V _arrowThis432, int _argc421, V D_427, V F_428, V sp_429, V r_430, V[] _rest422) => {
V G_433 = default;
V P_434 = default;
V R_435 = default;
double c_436 = 0;
V o_431 = default;
o_431 = (_argc421 > 4 ? _rest422[0] : V.Undef);
o_431 = (o_431 is var _t437 && Truthy(_t437) ? _t437 : NewObj(0).V);
G_433 = Call(fr2_39, V.Undef, F_428);
P_434 = Call(shrinkP_41, V.Undef, GetC(G_433, "P", ref _ic[56]), (GetC(o_431, "sh", ref _ic[57]) is var _t438 && Truthy(_t438) ? _t438 : ((V)(0.9))));
R_435 = Call(ext2_44, V.Undef, P_434);
c_436 = 0D;
{
V a_439 = default;
a_439 = ((V)((-ToNum(R_435))));
while (true) {
if (!(Le(a_439, R_435))) break;
{
double b_441 = 0;
b_441 = (-ToNum(R_435));
while (true) {
if (!(Le(((V)(b_441)), R_435))) break;
V q_443 = default;
q_443 = Arr(Add(Add(a_439, ((V)((Truthy((((V)((Round((ToNum(Add(((V)(b_441)), R_435)) / (ToNum(sp_429) * ToNum((GetC(o_431, "ry", ref _ic[58]) is var _t444 && Truthy(_t444) ? _t444 : ((V)(1D))))))) % 2D))) is var _t445 && !Truthy(_t445) ? _t445 : GetC(o_431, "stag", ref _ic[59]))) ? (ToNum(sp_429) / 2D) : 0D)))), (Truthy(GetC(o_431, "off", ref _ic[61])) ? GetIdx(GetC(o_431, "off", ref _ic[60]), 0D) : ((V)(0D)))), Add(((V)(b_441)), (Truthy(GetC(o_431, "off", ref _ic[63])) ? GetIdx(GetC(o_431, "off", ref _ic[62]), 1D) : ((V)(0D)))));
if (!(Truthy(Call(inP_43, V.Undef, P_434, q_443)))) {
goto _cont442;
}
Call(spot_25, V.Undef, D_427, InvokeC(G_433, "at", ref _ic[64], GetIdx(q_443, 0D), GetIdx(q_443, 1D)), GetC(G_433, "n", ref _ic[65]), r_430, r_430, ((V)(0D)), (GetC(o_431, "m", ref _ic[66]) is var _t446 && Truthy(_t446) ? _t446 : ((V)(6D))));
c_436++;
_cont442: ;
b_441 = (b_441 + (ToNum(sp_429) * ToNum((GetC(o_431, "ry", ref _ic[67]) is var _t447 && Truthy(_t447) ? _t447 : ((V)(1D))))));
}
}
a_439 = Add(a_439, sp_429);
}
}
return ((V)(c_436));
return default;
}, 5, "", true);
ringL_49 = Fn((V _arrowThis460, int _argc448, V D_454, V S_455, V k_456, V nr_457, V[] _rest449) => {
double n_461 = 0;
V R_462 = default;
V c_463 = default;
V Nn_464 = default;
V P_465 = default;
V w_458 = default;
V up_459 = default;
w_458 = (_argc448 > 4 ? _rest449[0] : V.Undef);
up_459 = (_argc448 > 5 ? _rest449[1] : V.Undef);
n_461 = (ToNum(GetC(GetC(S_455, "pts", ref _ic[68]), "length", ref _ic[69])) / ToNum(nr_457));
R_462 = InvokeC(GetC(S_455, "pts", ref _ic[70]), "slice", ref _ic[71], ((V)((ToNum(k_456) * n_461))), ((V)((ToNum(Add(k_456, ((V)(1D)))) * n_461))));
if (LtN(GetC(R_462, "length", ref _ic[72]), 3D)) {
return default;
}
c_463 = InvokeC(R_462, "reduce", ref _ic[74], FnTup((V _arrowThis474, int _argc466, V a_472, V p_473, V _a470, V _a471, V[] _rest467) => {
return CallT(add_30, V.Undef, a_472, Call(mul_32, V.Undef, p_473, ((V)((1D / ToNum(GetC(R_462, "length", ref _ic[73])))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
Nn_464 = InvokeC(R_462, "map", ref _ic[75], FnTup((V _arrowThis482, int _argc475, V p_481, V _a478, V _a479, V _a480, V[] _rest476) => {
return CallT(nz_35, V.Undef, Call(add_30, V.Undef, Call(sub_31, V.Undef, p_481, c_463), Call(mul_32, V.Undef, Y3_37, (up_459.IsNullish ? ((V)(0.4)) : up_459))));
}, 1, "", true));
P_465 = InvokeC(R_462, "map", ref _ic[76], FnTup((V _arrowThis491, int _argc483, V p_489, V i_490, V _a487, V _a488, V[] _rest484) => {
return CallT(add_30, V.Undef, p_489, Call(mul_32, V.Undef, GetK(Nn_464, i_490), ((V)(0.12))));
}, 2, "", true));
InvokeC(D_454, "line", ref _ic[79], InvokeC(P_465, "concat", ref _ic[77], Arr(GetIdx(P_465, 0D))), InvokeC(Nn_464, "concat", ref _ic[78], Arr(GetIdx(Nn_464, 0D))), w_458);
return default;
}, 6, "", true);
caps_50 = Fn((V _arrowThis500, int _argc492, V S_498, V c_499, V _a496, V _a497, V[] _rest493) => {
return InvokeC(GetC(S_498, "faces", ref _ic[81]), "filter", ref _ic[82], Fn((V _arrowThis508, int _argc501, V F_507, V _a504, V _a505, V _a506, V[] _rest502) => {
return (SEq(GetC(F_507, "cap", ref _ic[80]), c_499) ? V.True : V.False);
}, 1, "", true));
}, 2, "", true);
sides_51 = Fn((V _arrowThis517, int _argc509, V S_515, V minV_516, V _a513, V _a514, V[] _rest510) => {
return InvokeC(GetC(S_515, "faces", ref _ic[88]), "filter", ref _ic[89], Fn((V _arrowThis525, int _argc518, V F_524, V _a521, V _a522, V _a523, V[] _rest519) => {
return (((!(Truthy(GetC(F_524, "cap", ref _ic[83]))) && SEqN(GetC(GetC(F_524, "q", ref _ic[84]), "length", ref _ic[85]), 4D)) && Ge(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_524, "q", ref _ic[86]), 3D), GetIdx(GetC(F_524, "q", ref _ic[87]), 0D))).V), (minV_516 is var _t526 && Truthy(_t526) ? _t526 : ((V)(0D))))) ? V.True : V.False);
}, 1, "", true));
}, 2, "", true);
isFab_52 = Fn((V _arrowThis535, int _argc527, V S_533, V P_534, V _a531, V _a532, V[] _rest528) => {
return (((SEq(GetC(S_533, "col", ref _ic[90]), GetC(P_534, "a", ref _ic[91])) || SEq(GetC(S_533, "col", ref _ic[92]), GetC(P_534, "aL", ref _ic[93]))) || SEq(GetC(S_533, "col", ref _ic[94]), GetC(P_534, "aD", ref _ic[95]))) ? V.True : V.False);
}, 2, "", true);
padFx_53 = Fn((V _arrowThis548, int _argc536, V c_542, V a_543, V b_544, V lift_545, V[] _rest537) => {
V p_549 = default;
double m_550 = 0;
V E_551 = default;
V path_552 = default;
V O_553 = default;
V PD_554 = default;
V IN_555 = default;
Tup q0_556 = default;
Tup q1_557 = default;
V dy_558 = default;
JsStrBuf s_559 = null;
V xs_560 = default;
V ys_561 = default;
V id_546 = default;
V col_547 = default;
id_546 = (_argc536 > 4 ? _rest537[0] : V.Undef);
col_547 = (_argc536 > 5 ? _rest537[1] : V.Undef);
p_549 = GetC(c_542, "p", ref _ic[96]);
m_550 = 40D;
E_551 = Fn((V _arrowThis570, int _argc562, V s_568, V y_569, V _a566, V _a567, V[] _rest563) => {
return Call(rep_29, V.Undef, ((V)(m_550)), Fn((V _arrowThis578, int _argc571, V i_577, V _a574, V _a575, V _a576, V[] _rest572) => {
double t_579 = 0;
t_579 = (((ToNum(i_577) / m_550) * 2D) * PI_22);
return Call(p_549, V.Undef, ((V)(((FdLibm.Cos(t_579) * ToNum(a_543)) * ToNum(s_568)))), y_569, ((V)(((FdLibm.Sin(t_579) * ToNum(b_544)) * ToNum(s_568)))));
return default;
}, 1, "", true));
}, 2, "", true);
path_552 = Fn((V _arrowThis587, int _argc580, V Q_586, V _a583, V _a584, V _a585, V[] _rest581) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_586, "map", ref _ic[97], Fn((V _arrowThis595, int _argc588, V q_594, V _a591, V _a592, V _a593, V[] _rest589) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetIdx(q_594, 0D))).S(" ").V(Call(f1_20, V.Undef, GetIdx(q_594, 1D))).End()));
}, 1, "", true)), "join", ref _ic[98], ((V)("L")))).S("Z").End()));
}, 1, "", true);
O_553 = Call(E_551, V.Undef, ((V)(1.18)), ((V)(0D)));
PD_554 = Call(E_551, V.Undef, ((V)(1D)), ((V)(0D)));
IN_555 = Call(E_551, V.Undef, ((V)(0.8)), ((V)(0.4)));
q0_556 = CallT(p_549, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
q1_557 = CallT(p_549, V.Undef, ((V)(0D)), lift_545, ((V)(0D)));
dy_558 = Call(f1_20, V.Undef, ((V)((ToNum(q1_557.Get(1)) - ToNum(q0_556.Get(1))))));
s_559 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(path_552, V.Undef, O_553)).S("\" fill=\"url(#").V(id_546).S("gl)\" opacity=\"0.6\"><animate attributeName=\"opacity\" values=\"0.35;0.75;0.35\" dur=\"3.2s\" repeatCount=\"indefinite\"/></path>").S("<path d=\"").V(Call(path_552, V.Undef, PD_554)).S("\" fill=\"url(#").V(id_546).S("pd)\" stroke=\"#0d0f14\" stroke-width=\"0.8\"/><path d=\"").V(Call(path_552, V.Undef, IN_555)).S("\" fill=\"none\" stroke=\"").V(col_547).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_542, "k", ref _ic[99])) * 0.9))))).S("\" opacity=\"0.9\"/>").S("<path d=\"").V(Call(path_552, V.Undef, Call(E_551, V.Undef, ((V)(0.62)), ((V)(0.4))))).S("\" fill=\"none\" stroke=\"").V(col_547).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_542, "k", ref _ic[100])) * 0.35))))).S("\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_542, "k", ref _ic[101])) * 2D))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_542, "k", ref _ic[102])) * 3D))))).S("\" opacity=\"0.7\"><animate attributeName=\"stroke-dashoffset\" values=\"0;").V(Call(f1_20, V.Undef, ((V)(((-ToNum(GetC(c_542, "k", ref _ic[103]))) * 25D))))).S("\" dur=\"2.4s\" repeatCount=\"indefinite\"/></path>").End());
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _ic[105], Fn((V _arrowThis603, int _argc596, V i_602, V _a599, V _a600, V _a601, V[] _rest597) => {
s_559.S("<path d=\"").V(Call(path_552, V.Undef, Call(E_551, V.Undef, ((V)((0.7 - (ToNum(i_602) * 0.12)))), ((V)(0.6))))).S("\" fill=\"none\" stroke=\"").V(col_547).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_542, "k", ref _ic[104])) * 0.5))))).S("\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.7;0\" dur=\"2.6s\" begin=\"").N(((-ToNum(i_602)) * 1.3)).S("s\" repeatCount=\"indefinite\"/><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 ").V(dy_558).S("\" dur=\"2.6s\" begin=\"").N(((-ToNum(i_602)) * 1.3)).S("s\" repeatCount=\"indefinite\"/></path>");
return default;
}, 1, "", true));
xs_560 = InvokeC(O_553, "map", ref _ic[106], Fn((V _arrowThis611, int _argc604, V q_610, V _a607, V _a608, V _a609, V[] _rest605) => {
return GetIdx(q_610, 0D);
}, 1, "", true));
ys_561 = InvokeC(O_553, "map", ref _ic[107], Fn((V _arrowThis619, int _argc612, V q_618, V _a615, V _a616, V _a617, V[] _rest613) => {
return GetIdx(q_618, 1D);
}, 1, "", true));
return NewObj(3).Put("svg", ((V)(s_559.Str))).Put("bb", Arr(((V)((ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_560).V)) - 2D))), ((V)((ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_561).V)) - 2D))), Add(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_560).V), ((V)(2D))), Add(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_561).V), ((V)(2D))))).Put("defs", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_546).S("gl\"><stop offset=\"0.55\" stop-color=\"").V(col_547).S("\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"").V(col_547).S("\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"").V(id_546).S("pd\" cx=\"42%\" cy=\"38%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#3a3f4a\"/><stop offset=\"0.6\" stop-color=\"#1b1e25\"/><stop offset=\"1\" stop-color=\"#0b0c10\"/></radialGradient>").End()))).V;
return default;
}, 6, "", true);
splitL_54 = Fn((V _arrowThis627, int _argc620, V B_626, V _a623, V _a624, V _a625, V[] _rest621) => {
V L0_628 = default;
L0_628 = (Truthy((GetC(B_626, "layers", ref _ic[109]) is var _t629 && !Truthy(_t629) ? _t629 : (SEqN(GetC(GetC(B_626, "layers", ref _ic[110]), "length", ref _ic[111]), 1D) ? V.True : V.False))) ? GetIdx(GetC(B_626, "layers", ref _ic[108]), 0D) : V.Null);
return (Truthy(L0_628) ? InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[118], Fn((V _arrowThis637, int _argc630, V k_636, V _a633, V _a634, V _a635, V[] _rest631) => {
return Object_assign(NewObj(0).V, L0_628, NewObj(1).Put("build", Fn((V _arrowThis645, int _argc638, V P_644, V _a641, V _a642, V _a643, V[] _rest639) => {
V all_646 = default;
V isS_647 = default;
V inS_648 = default;
all_646 = InvokeC(L0_628, "build", ref _ic[112], P_644);
isS_647 = Fn((V _arrowThis656, int _argc649, V Q_655, V _a652, V _a653, V _a654, V[] _rest650) => {
return ((SEq(GetC(Q_655, "col", ref _ic[113]), GetC(P_644, "a", ref _ic[114])) && ((ToNum(CallT(bbS_38, V.Undef, Q_655).Get(1)) - ToNum(CallT(bbS_38, V.Undef, Q_655).Get(0))) > 34D)) ? V.True : V.False);
}, 1, "", true);
inS_648 = Fn((V _arrowThis664, int _argc657, V Q_663, V _a660, V _a661, V _a662, V[] _rest658) => {
return (Call(isS_647, V.Undef, Q_663) is var _t666 && Truthy(_t666) ? _t666 : (GetC(Q_663, "par", ref _ic[115]) is var _t665 && !Truthy(_t665) ? _t665 : Call(isS_647, V.Undef, GetC(Q_663, "par", ref _ic[116]))));
}, 1, "", true);
return InvokeC(all_646, "filter", ref _ic[117], Fn((V _arrowThis674, int _argc667, V Q_673, V _a670, V _a671, V _a672, V[] _rest668) => {
return (Truthy(k_636) ? (!(Truthy(Call(inS_648, V.Undef, Q_673))) ? V.True : V.False) : Call(inS_648, V.Undef, Q_673));
}, 1, "", true));
return default;
}, 1, "build", true)).V);
}, 1, "", true)) : (GetC(B_626, "layers", ref _ic[119]) is var _t675 && Truthy(_t675) ? _t675 : Arr()));
return default;
}, 1, "", true);
mergeBB_55 = Fn((V _arrowThis684, int _argc676, V A_682, V B_683, V _a680, V _a681, V[] _rest677) => {
return (!(Truthy(A_682)) ? B_683 : Arr(((V)(Min(ToNum(GetIdx(A_682, 0D)), ToNum(GetIdx(B_683, 0D))))), ((V)(Min(ToNum(GetIdx(A_682, 1D)), ToNum(GetIdx(B_683, 1D))))), ((V)(Max(ToNum(GetIdx(A_682, 2D)), ToNum(GetIdx(B_683, 2D))))), ((V)(Max(ToNum(GetIdx(A_682, 3D)), ToNum(GetIdx(B_683, 3D)))))));
}, 2, "", true);
knit_56 = Fn((V _arrowThis696, int _argc685, V o_691, V P_692, V on_693, V S_694, V[] _rest686) => {
V lt_697 = default;
V dk_698 = default;
V R_695 = default;
R_695 = (_argc685 > 4 ? _rest686[0] : V.Undef);
lt_697 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_694, "col", ref _ic[120]), ((V)(1.1))), NewObj(1).Put("op", ((V)(0.42))).V);
dk_698 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_694, "col", ref _ic[121]), ((V)(0.84))), NewObj(1).Put("op", ((V)(0.42))).V);
InvokeC(Call(sides_51, V.Undef, S_694, ((V)(2.5))), "forEach", ref _ic[123], Fn((V _arrowThis706, int _argc699, V F_705, V _a702, V _a703, V _a704, V[] _rest700) => {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_705, "n", ref _ic[122]), 1D))) < 0.6)) {
Call(hatch_45, V.Undef, Arr(lt_697, dk_698), F_705, ((V)((PI_22 / 2D))), ((V)(1.5)), ((V)(0.42)), NewObj(1).Put("sh", ((V)(0.98))).V);
}
return default;
}, 1, "", true));
Call(on_693, V.Undef, S_694, Arr(lt_697, dk_698));
return default;
}, 5, "", true);
levTex_57 = Fn((V _arrowThis716, int _argc707, V o_713, V P_714, V sofa_715, V _a712, V[] _rest708) => {
V on_717 = default;
V R_718 = default;
V B_719 = default;
V fab_720 = default;
V rolls_721 = default;
on_717 = Call(glue_27, V.Undef, o_713);
R_718 = Call(R0_28, V.Undef, ((V)("lev25")));
B_719 = InvokeC(o_713, "map", ref _ic[124], Fn((V _arrowThis729, int _argc722, V S_728, V _a725, V _a726, V _a727, V[] _rest723) => {
return NewObj(2).Put("S", S_728).Put("L", Call(bbS_38, V.Undef, S_728)).V;
}, 1, "", true));
fab_720 = InvokeC(B_719, "filter", ref _ic[128], Fn((V _arrowThis737, int _argc730, V b_736, V _a733, V _a734, V _a735, V[] _rest731) => {
return (Call(isFab_52, V.Undef, GetC(b_736, "S", ref _ic[125]), P_714) is var _t738 && !Truthy(_t738) ? _t738 : (!(Truthy(GetC(GetC(b_736, "S", ref _ic[126]), "par", ref _ic[127]))) ? V.True : V.False));
}, 1, "", true));
InvokeC(fab_720, "forEach", ref _ic[130], Fn((V _arrowThis746, int _argc739, V b_745, V _a742, V _a743, V _a744, V[] _rest740) => {
return Call(knit_56, V.Undef, o_713, P_714, on_717, GetC(b_745, "S", ref _ic[129]), R_718);
}, 1, "", true));
InvokeC(fab_720, "forEach", ref _ic[146], Fn((V _arrowThis757, int _argc747, V _a749, V _a750, V _a751, V _a752, V[] _rest748) => {
double h_758 = 0;
double d_759 = 0;
double w_760 = 0;
V S_754 = default;
V L_756 = default;
if (_a749.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a749));
{ V _t753 = Get(_a749, "S");
S_754 = _t753; }
{ V _t755 = Get(_a749, "L");
L_756 = _t755; }
h_758 = (ToNum(GetIdx(L_756, 3D)) - ToNum(GetIdx(L_756, 2D)));
d_759 = (ToNum(GetIdx(L_756, 5D)) - ToNum(GetIdx(L_756, 4D)));
w_760 = (ToNum(GetIdx(L_756, 1D)) - ToNum(GetIdx(L_756, 0D)));
if ((((SEq(GetC(S_754, "col", ref _ic[131]), GetC(P_714, "aL", ref _ic[132])) && GtN(GetIdx(L_756, 5D), 15D)) && (h_758 < 22D)) && (w_760 > 40D))) {
V G1_761 = default;
V G2_762 = default;
V HT_763 = default;
V WL_764 = default;
G1_761 = Call(dec_24, V.Undef, ((V)("#a9d8ec")), NewObj(1).Put("op", ((V)(0.75))).V);
G2_762 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.55))).V);
HT_763 = Call(dec_24, V.Undef, ((V)("#ffb784")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.7))).V);
WL_764 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_754, "col", ref _ic[133]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(Call(caps_50, V.Undef, S_754, ((V)(2D))), "forEach", ref _ic[134], Fn((V _arrowThis772, int _argc765, V F_771, V _a768, V _a769, V _a770, V[] _rest766) => {
Call(hatch_45, V.Undef, G1_761, F_771, ((V)(0.9)), ((V)(4.6)), ((V)(0.45)));
Call(hatch_45, V.Undef, G1_761, F_771, ((V)((PI_22 - 0.9))), ((V)(4.6)), ((V)(0.45)));
Call(hatch_45, V.Undef, G2_762, F_771, ((V)(0.9)), ((V)(4.6)), ((V)(0.2)), NewObj(1).Put("ph", ((V)(0.4))).V);
Call(hatch_45, V.Undef, G2_762, F_771, ((V)((PI_22 - 0.9))), ((V)(4.6)), ((V)(0.2)), NewObj(1).Put("ph", ((V)(0.4))).V);
Call(dots_48, V.Undef, HT_763, F_771, ((V)(6.2)), ((V)(0.55)), NewObj(2).Put("stag", ((V)(1D))).Put("sh", ((V)(0.86))).V);
return default;
}, 1, "", true));
if (((ToNum(GetC(GetC(S_754, "pts", ref _ic[135]), "length", ref _ic[136])) % 6D) == 0D)) {
Call(ringL_49, V.Undef, WL_764, S_754, ((V)(4D)), ((V)(6D)), ((V)(0.55)), ((V)(0.6)));
}
Call(on_717, V.Undef, S_754, Arr(G1_761, G2_762, HT_763, WL_764));
} else {
if (((SEq(GetC(S_754, "col", ref _ic[137]), GetC(P_714, "aL", ref _ic[138])) && LtN(GetIdx(L_756, 5D), 0D)) && (h_758 > 30D))) {
V CB_773 = default;
V CL_774 = default;
CB_773 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_754, "col", ref _ic[139]), ((V)(0.74))), NewObj(1).Put("op", ((V)(0.75))).V);
CL_774 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_754, "col", ref _ic[140]), ((V)(1.16))), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Call(caps_50, V.Undef, S_754, ((V)(2D))), "forEach", ref _ic[145], Fn((V _arrowThis782, int _argc775, V F_781, V _a778, V _a779, V _a780, V[] _rest776) => {
InvokeC(Arr(((V)((-0.25))), ((V)(0.25))), "forEach", ref _ic[144], Fn((V _arrowThis790, int _argc783, V cx_789, V _a786, V _a787, V _a788, V[] _rest784) => {
V fx_791 = default;
fx_791 = Fn((V _arrowThis800, int _argc792, V ph_798, V D_799, V _a796, V _a797, V[] _rest793) => {
return Call(wavy_46, V.Undef, D_799, F_781, FnTup((V _arrowThis809, int _argc801, V t_807, V G_808, V _a805, V _a806, V[] _rest802) => {
V Pw_810 = default;
V xs_811 = default;
V ys_812 = default;
double W_813 = 0;
double H_814 = 0;
Pw_810 = GetC(G_808, "P", ref _ic[141]);
xs_811 = InvokeC(Pw_810, "map", ref _ic[142], Fn((V _arrowThis822, int _argc815, V q_821, V _a818, V _a819, V _a820, V[] _rest816) => {
return GetIdx(q_821, 0D);
}, 1, "", true));
ys_812 = InvokeC(Pw_810, "map", ref _ic[143], Fn((V _arrowThis830, int _argc823, V q_829, V _a826, V _a827, V _a828, V[] _rest824) => {
return GetIdx(q_829, 1D);
}, 1, "", true));
W_813 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_811).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_811).V)));
H_814 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_812).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_812).V)));
return new Tup(((V)(((ToNum(cx_789) * W_813) + ((FdLibm.Sin(ToNum(Add(((V)(((ToNum(t_807) * PI_22) * 7D))), ph_798))) * W_813) * 0.06)))), ((V)((((-H_814) / 2D) + (H_814 * ToNum(t_807))))));
return default;
}, 2, "", true), ((V)(42D)), ((V)(1.2)));
}, 2, "", true);
Call(fx_791, V.Undef, ((V)(0D)), CB_773);
Call(fx_791, V.Undef, ((V)(PI_22)), CB_773);
Call(fx_791, V.Undef, ((V)(0.35)), CL_774);
return default;
}, 1, "", true));
Call(hatch_45, V.Undef, CL_774, F_781, ((V)((PI_22 / 2D))), ((V)(2.2)), ((V)(0.3)));
return default;
}, 1, "", true));
Call(on_717, V.Undef, S_754, Arr(CB_773, CL_774));
}
}
return default;
}, 1, "", true));
InvokeC(InvokeC(B_719, "filter", ref _ic[162], Fn((V _arrowThis856, int _argc849, V b_855, V _a852, V _a853, V _a854, V[] _rest850) => {
return ((((!(Truthy(GetC(GetC(b_855, "S", ref _ic[155]), "par", ref _ic[156]))) && !(Truthy(Call(isFab_52, V.Undef, GetC(b_855, "S", ref _ic[157]), P_714)))) && (System.Math.Abs(((ToNum(GetIdx(GetC(b_855, "L", ref _ic[158]), 3D)) - ToNum(GetIdx(GetC(b_855, "L", ref _ic[159]), 2D))) - 24D)) < 3D)) && ((ToNum(GetIdx(GetC(b_855, "L", ref _ic[160]), 5D)) - ToNum(GetIdx(GetC(b_855, "L", ref _ic[161]), 4D))) < 11D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[163], Fn((V _arrowThis839, int _argc831, V b_837, V i_838, V _a835, V _a836, V[] _rest832) => {
V CB_840 = default;
Set(GetC(b_837, "S", ref _ic[147]), "col", ((V)((NumTruthy((ToNum(i_838) % 2D)) ? "#d9c3a0" : "#c79a6b"))));
Set(GetC(b_837, "S", ref _ic[148]), "mat", ((V)("fab")));
Call(knit_56, V.Undef, o_713, P_714, on_717, GetC(b_837, "S", ref _ic[149]), R_718);
CB_840 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(GetC(b_837, "S", ref _ic[150]), "col", ref _ic[151]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Call(caps_50, V.Undef, GetC(b_837, "S", ref _ic[152]), ((V)(2D))), "forEach", ref _ic[153], Fn((V _arrowThis848, int _argc841, V F_847, V _a844, V _a845, V _a846, V[] _rest842) => {
return Call(outline_47, V.Undef, CB_840, F_847, ((V)(0.86)), ((V)(0.5)));
}, 1, "", true));
Call(on_717, V.Undef, GetC(b_837, "S", ref _ic[154]), Arr(CB_840));
return default;
}, 2, "", true));
if (!(Truthy(sofa_715))) {
return default;
}
rolls_721 = InvokeC(B_719, "filter", ref _ic[174], Fn((V _arrowThis864, int _argc857, V b_863, V _a860, V _a861, V _a862, V[] _rest858) => {
return (((((SEq(GetC(GetC(b_863, "S", ref _ic[164]), "col", ref _ic[165]), GetC(P_714, "a", ref _ic[166])) && !(Truthy(GetC(GetC(b_863, "S", ref _ic[167]), "par", ref _ic[168])))) && ((ToNum(GetIdx(GetC(b_863, "L", ref _ic[169]), 1D)) - ToNum(GetIdx(GetC(b_863, "L", ref _ic[170]), 0D))) < 34D)) && ((ToNum(GetIdx(GetC(b_863, "L", ref _ic[171]), 5D)) - ToNum(GetIdx(GetC(b_863, "L", ref _ic[172]), 4D))) > 60D)) && GtN(GetIdx(GetC(b_863, "L", ref _ic[173]), 2D), 30D)) ? V.True : V.False);
}, 1, "", true));
InvokeC(rolls_721, "forEach", ref _ic[207], Fn((V _arrowThis875, int _argc865, V _a867, V _a868, V _a869, V _a870, V[] _rest866) => {
V left_876 = default;
double zc_877 = 0;
V S_872 = default;
V L_874 = default;
if (_a867.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a867));
{ V _t871 = Get(_a867, "S");
S_872 = _t871; }
{ V _t873 = Get(_a867, "L");
L_874 = _t873; }
left_876 = (((ToNum(Add(GetIdx(L_874, 0D), GetIdx(L_874, 1D))) / 2D) < 0D) ? V.True : V.False);
zc_877 = (ToNum(Add(GetIdx(L_874, 4D), GetIdx(L_874, 5D))) / 2D);
if (Truthy(left_876)) {
V TC_878 = default;
V TH_879 = default;
V TL_880 = default;
V TD_881 = default;
V FR_882 = default;
double z0_883 = 0;
double z1_884 = 0;
V AB_885 = default;
TC_878 = ((V)("#b98d5e"));
TH_879 = Call(dec_24, V.Undef, TC_878);
TL_880 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_878, ((V)(1.12))), NewObj(1).Put("op", ((V)(0.5))).V);
TD_881 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_878, ((V)(0.8))), NewObj(1).Put("op", ((V)(0.5))).V);
FR_882 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_878, ((V)(0.9))));
z0_883 = (zc_877 - 2D);
z1_884 = (zc_877 + 20D);
InvokeC(GetC(S_872, "faces", ref _ic[183]), "forEach", ref _ic[184], Fn((V _arrowThis893, int _argc886, V F_892, V _a889, V _a890, V _a891, V[] _rest887) => {
V zs_894 = default;
V q_895 = default;
if (Truthy(GetC(F_892, "cap", ref _ic[175]))) {
return default;
}
zs_894 = InvokeC(GetC(F_892, "q", ref _ic[176]), "map", ref _ic[177], Fn((V _arrowThis903, int _argc896, V q_902, V _a899, V _a900, V _a901, V[] _rest897) => {
return GetIdx(q_902, 2D);
}, 1, "", true));
if ((LtN(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(zs_894).V), z0_883) || GtN(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(zs_894).V), z1_884))) {
return default;
}
if (GtN(GetIdx(GetC(F_892, "n", ref _ic[178]), 0D), 0.3)) {
return default;
}
q_895 = InvokeC(GetC(F_892, "q", ref _ic[179]), "map", ref _ic[180], FnTup((V _arrowThis911, int _argc904, V p_910, V _a907, V _a908, V _a909, V[] _rest905) => {
return new Tup(GetIdx(p_910, 0D), GetIdx(p_910, 1D), ((V)(Max(z0_883, Min(z1_884, ToNum(GetIdx(p_910, 2D)))))));
}, 1, "", true));
if (((System.Math.Abs((ToNum(GetIdx(GetIdx(q_895, 0D), 2D)) - ToNum(GetIdx(GetIdx(q_895, 3D), 2D)))) + System.Math.Abs((ToNum(GetIdx(GetIdx(q_895, 1D), 2D)) - ToNum(GetIdx(GetIdx(q_895, 2D), 2D))))) < 0.5)) {
return default;
}
InvokeC(TH_879, "poly", ref _ic[182], q_895, GetC(F_892, "n", ref _ic[181]));
return default;
}, 1, "", true));
Call(on_717, V.Undef, S_872, Arr(TH_879));
AB_885 = InvokeC(B_719, "find", ref _ic[197], Fn((V _arrowThis919, int _argc912, V b_918, V _a915, V _a916, V _a917, V[] _rest913) => {
return (((((((SEq(GetC(GetC(b_918, "S", ref _ic[185]), "col", ref _ic[186]), GetC(P_714, "a", ref _ic[187])) && !(Truthy(GetC(GetC(b_918, "S", ref _ic[188]), "par", ref _ic[189])))) && !SEq(b_918, GetIdx(rolls_721, 0D))) && ((ToNum(GetIdx(GetC(b_918, "L", ref _ic[190]), 1D)) - ToNum(GetIdx(GetC(b_918, "L", ref _ic[191]), 0D))) < 34D)) && ((ToNum(GetIdx(GetC(b_918, "L", ref _ic[192]), 5D)) - ToNum(GetIdx(GetC(b_918, "L", ref _ic[193]), 4D))) > 60D)) && LtN(GetIdx(GetC(b_918, "L", ref _ic[194]), 2D), 30D)) && ((ToNum(Add(GetIdx(GetC(b_918, "L", ref _ic[195]), 0D), GetIdx(GetC(b_918, "L", ref _ic[196]), 1D))) / 2D) < 0D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(AB_885)) {
V x_920 = default;
V y1_921 = default;
double y0_922 = 0;
V wv_923 = default;
V Q_924 = default;
V TH2_925 = default;
x_920 = GetIdx(GetC(AB_885, "L", ref _ic[198]), 0D);
y1_921 = GetIdx(GetC(AB_885, "L", ref _ic[199]), 3D);
y0_922 = (ToNum(y1_921) - 17D);
wv_923 = Fn((V _arrowThis933, int _argc926, V z_932, V _a929, V _a930, V _a931, V[] _rest927) => {
return ((V)((y0_922 + (FdLibm.Sin((ToNum(z_932) * 0.7)) * 1.2))));
}, 1, "", true);
Q_924 = Arr(Arr(x_920, y1_921, ((V)(z0_883))), Arr(x_920, y1_921, ((V)(z1_884))), Arr(x_920, Call(wv_923, V.Undef, ((V)(z1_884))), ((V)((z1_884 - 1.5)))), Arr(x_920, Call(wv_923, V.Undef, ((V)(z0_883))), ((V)((z0_883 + 1.5)))));
TH2_925 = Call(dec_24, V.Undef, TC_878);
InvokeC(TH2_925, "poly", ref _ic[200], Q_924, Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))));
Call(on_717, V.Undef, GetC(AB_885, "S", ref _ic[201]), Arr(TH2_925));
Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis941, int _argc934, V i_940, V _a937, V _a938, V _a939, V[] _rest935) => {
double z_942 = 0;
z_942 = ((z0_883 + 2D) + ((ToNum(i_940) * ((z1_884 - z0_883) - 4D)) / 8D));
InvokeC((NumTruthy((ToNum(i_940) % 2D)) ? TL_880 : TD_881), "line", ref _ic[202], Arr(Arr(x_920, ((V)((ToNum(y1_921) - 1D))), ((V)(z_942))), Arr(x_920, Add(Call(wv_923, V.Undef, ((V)(z_942))), ((V)(1D))), ((V)(z_942)))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), ((V)(0.5)));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(14D)), Fn((V _arrowThis950, int _argc943, V i_949, V _a946, V _a947, V _a948, V[] _rest944) => {
double z_951 = 0;
z_951 = ((z0_883 + 2D) + ((ToNum(i_949) * ((z1_884 - z0_883) - 4D)) / 13D));
InvokeC(FR_882, "line", ref _ic[203], Arr(Arr(x_920, Add(Call(wv_923, V.Undef, ((V)(z_951))), ((V)(0.5))), ((V)(z_951))), Arr(x_920, ((V)((ToNum(Call(wv_923, V.Undef, ((V)(z_951)))) - 2.6))), ((V)((z_951 + 0.2))))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), ((V)(0.32)));
return default;
}, 1, "", true));
Call(on_717, V.Undef, GetC(AB_885, "S", ref _ic[204]), Arr(TL_880, TD_881, FR_882));
}
} else {
V DL_952 = default;
V DR_953 = default;
V DW_954 = default;
V top_955 = default;
double x_956 = 0;
double z_957 = 0;
V Nn_958 = default;
DL_952 = Call(dec_24, V.Undef, ((V)("#1f2227")));
DR_953 = Call(dec_24, V.Undef, ((V)("#ffcf9a")), NewObj(1).Put("emit", ((V)(1D))).V);
DW_954 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.8))).V);
top_955 = GetIdx(L_874, 3D);
x_956 = (ToNum(Add(GetIdx(L_874, 0D), GetIdx(L_874, 1D))) / 2D);
z_957 = (zc_877 + 14D);
Nn_958 = Y3_37;
InvokeC(DL_952, "poly", ref _ic[205], Call(rep_29, V.Undef, ((V)(18D)), FnTup((V _arrowThis966, int _argc959, V i_965, V _a962, V _a963, V _a964, V[] _rest960) => {
double a_967 = 0;
a_967 = (((ToNum(i_965) / 18D) * 2D) * PI_22);
return new Tup(((V)((x_956 + (FdLibm.Cos(a_967) * 4.2)))), Add(top_955, ((V)(0.1))), ((V)((z_957 + (FdLibm.Sin(a_967) * 4.2)))));
return default;
}, 1, "", true)), Nn_958);
InvokeC(DR_953, "line", ref _ic[206], Call(rep_29, V.Undef, ((V)(15D)), FnTup((V _arrowThis975, int _argc968, V i_974, V _a971, V _a972, V _a973, V[] _rest969) => {
double a_976 = 0;
a_976 = ((PI_22 * 0.75) + (((ToNum(i_974) / 14D) * PI_22) * 1.1));
return new Tup(((V)((x_956 + (FdLibm.Cos(a_976) * 3.4)))), Add(top_955, ((V)(0.15))), ((V)((z_957 + (FdLibm.Sin(a_976) * 3.4)))));
return default;
}, 1, "", true)), Nn_958, ((V)(0.55)));
Call(spot_25, V.Undef, DW_954, Arr(((V)(x_956)), Add(top_955, ((V)(0.2))), ((V)(z_957))), Nn_958, ((V)(0.9)), ((V)(0.9)), ((V)(0D)), ((V)(8D)));
Call(rep_29, V.Undef, ((V)(3D)), Fn((V _arrowThis984, int _argc977, V i_983, V _a980, V _a981, V _a982, V[] _rest978) => {
return Call(spot_25, V.Undef, DR_953, Arr(((V)(((x_956 - 2D) + (ToNum(i_983) * 2D)))), Add(top_955, ((V)(0.15))), ((V)((z_957 + 6.2)))), Nn_958, ((V)(0.35)), ((V)(0.35)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_717, V.Undef, S_872, Arr(DL_952, DR_953, DW_954));
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
Set(N_21, "lev25", Fn((V _arrowThis992, int _argc985, V S_991, V _a988, V _a989, V _a990, V[] _rest986) => {
V B_993 = default;
V D_994 = default;
double by_995 = 0;
B_993 = InvokeC(N_21, "rsofa", ref _ic[208], Object_assign(NewObj(0).V, S_991, NewObj(1).Put("float", ((V)(1D))).V));
D_994 = Object_assign(NewObj(0).V, B_993);
by_995 = 23D;
Set(D_994, "build", Fn((V _arrowThis1003, int _argc996, V P_1002, V _a999, V _a1000, V _a1001, V[] _rest997) => {
V o_1004 = default;
o_1004 = InvokeC(B_993, "build", ref _ic[209], P_1002);
Call(levTex_57, V.Undef, o_1004, P_1002, ((V)(1D)));
return o_1004;
return default;
}, 1, "", true));
Set(D_994, "layers", InvokeC(Call(splitL_54, V.Undef, B_993), "map", ref _ic[211], Fn((V _arrowThis1012, int _argc1005, V L_1011, V _a1008, V _a1009, V _a1010, V[] _rest1006) => {
return Object_assign(NewObj(0).V, L_1011, NewObj(1).Put("build", Fn((V _arrowThis1020, int _argc1013, V P_1019, V _a1016, V _a1017, V _a1018, V[] _rest1014) => {
V o_1021 = default;
o_1021 = InvokeC(L_1011, "build", ref _ic[210], P_1019);
Call(levTex_57, V.Undef, o_1021, P_1019, ((V)(1D)));
return o_1021;
return default;
}, 1, "build", true)).V);
}, 1, "", true)));
Set(D_994, "fx", Fn((V _arrowThis1029, int _argc1022, V c_1028, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
V A_1030 = default;
V p_1031 = default;
JsStrBuf fr_1032 = null;
A_1030 = Call(padFx_53, V.Undef, c_1028, ((V)((ToNum(GetC(D_994, "w", ref _ic[212])) * 0.36))), ((V)((ToNum(GetC(D_994, "d", ref _ic[213])) * 0.3))), ((V)((by_995 - 8D))), ((V)("lv25")), ((V)("#9fe6ff")));
p_1031 = GetC(c_1028, "p", ref _ic[214]);
fr_1032 = new JsStrBuf("");
InvokeC((GetC(D_994, "seats", ref _ic[219]) is var _t1051 && Truthy(_t1051) ? _t1051 : Arr()), "forEach", ref _ic[220], Fn((V _arrowThis1041, int _argc1033, V s_1039, V i_1040, V _a1037, V _a1038, V[] _rest1034) => {
return Call(rep_29, V.Undef, ((V)(2D)), Fn((V _arrowThis1049, int _argc1042, V j_1048, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
Tup q_1050 = default;
q_1050 = CallT(p_1031, V.Undef, ((V)(((ToNum(GetC(s_1039, "x", ref _ic[215])) - 8D) + (ToNum(j_1048) * 16D)))), Add(GetC(s_1039, "h", ref _ic[216]), ((V)(3D))), ((V)((ToNum(GetC(s_1039, "z", ref _ic[217])) - 6D))));
fr_1032.S("<g transform=\"translate(").V(Call(f1_20, V.Undef, q_1050.Get(0))).S(" ").V(Call(f1_20, V.Undef, q_1050.Get(1))).S(") scale(").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1028, "k", ref _ic[218])) * 0.9))))).S(")\"><path d=\"M0 0q-2 -4 0 -8t0 -8\" fill=\"none\" stroke=\"#ffd2a6\" stroke-width=\"0.8\" stroke-linecap=\"round\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.55;0\" dur=\"3s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((-((ToNum(i_1040) * 0.9) + (ToNum(j_1048) * 1.5))))))).S("s\" repeatCount=\"indefinite\"/><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -7\" dur=\"3s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((-((ToNum(i_1040) * 0.9) + (ToNum(j_1048) * 1.5))))))).S("s\" repeatCount=\"indefinite\"/></path></g>");
return default;
}, 1, "", true));
}, 2, "", true));
return NewObj(4).Put("defs", GetC(A_1030, "defs", ref _ic[221])).Put("under", GetC(A_1030, "svg", ref _ic[222])).Put("front", ((V)(fr_1032.Str))).Put("bb", GetC(A_1030, "bb", ref _ic[223])).V;
return default;
}, 1, "", true));
return D_994;
return default;
}, 1, "", true));
velvet_58 = Fn((V _arrowThis1063, int _argc1052, V D1_1058, V D2_1059, V F_1060, V R_1061, V[] _rest1053) => {
V n_1062 = default;
n_1062 = (_argc1052 > 4 ? _rest1053[0] : V.Undef);
return Call(rep_29, V.Undef, n_1062, Fn((V _arrowThis1071, int _argc1064, V i_1070, V _a1067, V _a1068, V _a1069, V[] _rest1065) => {
double ph_1072 = 0;
double yy_1073 = 0;
double amp_1074 = 0;
ph_1072 = (ToNum(Call(R_1061, V.Undef)) * 6D);
yy_1073 = ((ToNum(Call(R_1061, V.Undef)) * 0.8) - 0.4);
amp_1074 = (0.05 + (ToNum(Call(R_1061, V.Undef)) * 0.08));
Call(wavy_46, V.Undef, (NumTruthy((ToNum(i_1070) % 2D)) ? D2_1059 : D1_1058), F_1060, FnTup((V _arrowThis1083, int _argc1075, V t_1081, V G_1082, V _a1079, V _a1080, V[] _rest1076) => {
V xs_1084 = default;
V ys_1085 = default;
double W_1086 = 0;
double H_1087 = 0;
xs_1084 = InvokeC(GetC(G_1082, "P", ref _ic[224]), "map", ref _ic[225], Fn((V _arrowThis1095, int _argc1088, V q_1094, V _a1091, V _a1092, V _a1093, V[] _rest1089) => {
return GetIdx(q_1094, 0D);
}, 1, "", true));
ys_1085 = InvokeC(GetC(G_1082, "P", ref _ic[226]), "map", ref _ic[227], Fn((V _arrowThis1103, int _argc1096, V q_1102, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
return GetIdx(q_1102, 1D);
}, 1, "", true));
W_1086 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_1084).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_1084).V)));
H_1087 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_1085).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_1085).V)));
return new Tup(((V)((((-W_1086) / 2D) + (W_1086 * ToNum(t_1081))))), ((V)(((yy_1073 * H_1087) + ((FdLibm.Sin(((ToNum(t_1081) * 5D) + ph_1072)) * H_1087) * amp_1074)))));
return default;
}, 2, "", true), ((V)(24D)), ((V)((1.8 + (ToNum(Call(R_1061, V.Undef)) * 2.2)))), ((V)(1D)));
return default;
}, 1, "", true));
}, 5, "", true);
chesTex_59 = Fn((V _arrowThis1113, int _argc1104, V o_1110, V P_1111, V li_1112, V _a1109, V[] _rest1105) => {
V on_1114 = default;
V R_1115 = default;
V F0_1116 = default;
V B_1117 = default;
V sheen_1118 = default;
on_1114 = Call(glue_27, V.Undef, o_1110);
R_1115 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("ch25").V(li_1112).End())));
F0_1116 = ((GetC(P_1111, "c", ref _ic[228]) is var _t1119 && !Truthy(_t1119) ? _t1119 : GetC(GetC(P_1111, "c", ref _ic[229]), "a", ref _ic[230])) is var _t1120 && Truthy(_t1120) ? _t1120 : GetC(P_1111, "a", ref _ic[231]));
B_1117 = InvokeC(InvokeC(o_1110, "map", ref _ic[234], Fn((V _arrowThis1136, int _argc1129, V S_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
return NewObj(2).Put("S", S_1135).Put("L", Call(bbS_38, V.Undef, S_1135)).V;
}, 1, "", true)), "filter", ref _ic[235], Fn((V _arrowThis1128, int _argc1121, V b_1127, V _a1124, V _a1125, V _a1126, V[] _rest1122) => {
return (!(Truthy(GetC(GetC(b_1127, "S", ref _ic[232]), "par", ref _ic[233]))) ? V.True : V.False);
}, 1, "", true));
sheen_1118 = FnTup((V _arrowThis1144, int _argc1137, V S_1143, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
V D1_1145 = default;
V D2_1146 = default;
D1_1145 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_1143, "col", ref _ic[236]), ((V)("#ffffff")), ((V)(0.2))), NewObj(1).Put("op", ((V)(0.26))).V);
D2_1146 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_1143, "col", ref _ic[237]), ((V)(0.9))), NewObj(1).Put("op", ((V)(0.22))).V);
return new Tup(D1_1145, D2_1146);
return default;
}, 1, "", true);
InvokeC(B_1117, "forEach", ref _ic[267], Fn((V _arrowThis1157, int _argc1147, V _a1149, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
double w_1158 = 0;
double h_1159 = 0;
double d_1160 = 0;
V S_1154 = default;
V L_1156 = default;
if (_a1149.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a1149));
{ V _t1153 = Get(_a1149, "S");
S_1154 = _t1153; }
{ V _t1155 = Get(_a1149, "L");
L_1156 = _t1155; }
w_1158 = (ToNum(GetIdx(L_1156, 1D)) - ToNum(GetIdx(L_1156, 0D)));
h_1159 = (ToNum(GetIdx(L_1156, 3D)) - ToNum(GetIdx(L_1156, 2D)));
d_1160 = (ToNum(GetIdx(L_1156, 5D)) - ToNum(GetIdx(L_1156, 4D)));
if (Truthy(((SEq(GetC(S_1154, "col", ref _ic[238]), GOLD_23) ? V.True : V.False) is var _t1161 && Truthy(_t1161) ? _t1161 : GetC(S_1154, "emit", ref _ic[239])))) {
return default;
}
if (((((SEqN(li_1112, 2D) && ((ToNum(GetC(GetC(S_1154, "pts", ref _ic[240]), "length", ref _ic[241])) % 6D) == 0D)) && (w_1158 > 50D)) && (w_1158 < 60D)) && (d_1160 > 60D))) {
V D1_1162 = default;
V D2_1163 = default;
V WG_1164 = default;
V WD_1165 = default;
{ Tup _t1166 = CallT(sheen_1118, V.Undef, S_1154).Listed();
D1_1162 = _t1166.Get(0);
D2_1163 = _t1166.Get(1);
}
WG_1164 = Call(dec_24, V.Undef, ((V)("#f0c24a")), NewObj(1).Put("op", ((V)(0.95))).V);
WD_1165 = Call(dec_24, V.Undef, ((V)("#9a6a14")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Call(caps_50, V.Undef, S_1154, ((V)(2D))), "forEach", ref _ic[242], Fn((V _arrowThis1174, int _argc1167, V F_1173, V _a1170, V _a1171, V _a1172, V[] _rest1168) => {
return Call(velvet_58, V.Undef, D1_1162, D2_1163, F_1173, R_1115, ((V)(5D)));
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_1154, ((V)(3D))), "forEach", ref _ic[245], Fn((V _arrowThis1182, int _argc1175, V F_1181, V _a1178, V _a1179, V _a1180, V[] _rest1176) => {
if (((System.Math.Abs(ToNum(GetIdx(GetC(F_1181, "n", ref _ic[243]), 2D))) > 0.7) && GtN(GetIdx(GetC(F_1181, "n", ref _ic[244]), 2D), 0D))) {
Call(velvet_58, V.Undef, D1_1162, D2_1163, F_1181, R_1115, ((V)(2D)));
}
return default;
}, 1, "", true));
Call(ringL_49, V.Undef, WG_1164, S_1154, ((V)(4D)), ((V)(6D)), ((V)(0.75)), ((V)(0.6)));
Call(ringL_49, V.Undef, WD_1165, S_1154, ((V)(3D)), ((V)(6D)), ((V)(0.35)), ((V)(0D)));
Call(on_1114, V.Undef, S_1154, Arr(D1_1162, D2_1163, WD_1165, WG_1164));
return default;
}
if (((SEqN(li_1112, 2D) && (System.Math.Abs((w_1158 - 24D)) < 3D)) && (System.Math.Abs((h_1159 - 24D)) < 3D))) {
V DM_1183 = default;
V DL_1184 = default;
V TS_1185 = default;
DM_1183 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_1154, "col", ref _ic[246]), ((V)(0.72))), NewObj(1).Put("op", ((V)(0.6))).V);
DL_1184 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_1154, "col", ref _ic[247]), ((V)("#ffffff")), ((V)(0.4))), NewObj(1).Put("op", ((V)(0.5))).V);
TS_1185 = Call(dec_24, V.Undef, ((V)("#9a6a14")), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(Call(caps_50, V.Undef, S_1154, ((V)(2D))), "forEach", ref _ic[248], Fn((V _arrowThis1193, int _argc1186, V F_1192, V _a1189, V _a1190, V _a1191, V[] _rest1187) => {
Call(hatch_45, V.Undef, DM_1183, F_1192, ((V)((PI_22 / 4D))), ((V)(5.2)), ((V)(0.3)), NewObj(1).Put("sh", ((V)(0.86))).V);
Call(hatch_45, V.Undef, DM_1183, F_1192, ((V)(((-PI_22) / 4D))), ((V)(5.2)), ((V)(0.3)), NewObj(1).Put("sh", ((V)(0.86))).V);
Call(dots_48, V.Undef, DL_1184, F_1192, ((V)(3.7)), ((V)(0.6)), NewObj(2).Put("sh", ((V)(0.8))).Put("stag", ((V)(1D))).V);
Call(outline_47, V.Undef, TS_1185, F_1192, ((V)(0.95)), ((V)(0.5)));
return default;
}, 1, "", true));
Call(on_1114, V.Undef, S_1154, Arr(DM_1183, DL_1184, TS_1185));
return default;
}
if ((((SEqN(li_1112, 2D) && (w_1158 > 30D)) && (w_1158 < 40D)) && (h_1159 < 18D))) {
V CG_1194 = default;
V CD_1195 = default;
V zf_1196 = default;
CG_1194 = Call(dec_24, V.Undef, ((V)("#f0c24a")), NewObj(1).Put("op", ((V)(0.95))).V);
CD_1195 = Call(dec_24, V.Undef, ((V)("#0f2c22")), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Call(caps_50, V.Undef, S_1154, ((V)(2D))), "forEach", ref _ic[256], Fn((V _arrowThis1204, int _argc1197, V F_1203, V _a1200, V _a1201, V _a1202, V[] _rest1198) => {
V G_1205 = default;
V Q_1206 = default;
G_1205 = Call(fr2_39, V.Undef, F_1203);
Q_1206 = Fn((V _arrowThis1215, int _argc1207, V a_1213, V b_1214, V _a1211, V _a1212, V[] _rest1208) => {
return InvokeC(G_1205, "at", ref _ic[249], a_1213, b_1214);
}, 2, "", true);
InvokeC(CG_1194, "line", ref _ic[251], Arr(Call(Q_1206, V.Undef, ((V)((-5D))), ((V)((-2D)))), Call(Q_1206, V.Undef, ((V)((-5D))), ((V)(2.6))), Call(Q_1206, V.Undef, ((V)((-2.5))), ((V)(0.6))), Call(Q_1206, V.Undef, ((V)(0D)), ((V)(3.6))), Call(Q_1206, V.Undef, ((V)(2.5)), ((V)(0.6))), Call(Q_1206, V.Undef, ((V)(5D)), ((V)(2.6))), Call(Q_1206, V.Undef, ((V)(5D)), ((V)((-2D)))), Call(Q_1206, V.Undef, ((V)((-5D))), ((V)((-2D))))), GetC(G_1205, "n", ref _ic[250]), ((V)(0.6)));
InvokeC(CG_1194, "line", ref _ic[253], Arr(Call(Q_1206, V.Undef, ((V)((-5.4))), ((V)((-3.2)))), Call(Q_1206, V.Undef, ((V)(5.4)), ((V)((-3.2))))), GetC(G_1205, "n", ref _ic[252]), ((V)(0.7)));
InvokeC(Arr(((V)((-5D))), ((V)(0D)), ((V)(5D))), "forEach", ref _ic[255], Fn((V _arrowThis1223, int _argc1216, V a_1222, V _a1219, V _a1220, V _a1221, V[] _rest1217) => {
return Call(spot_25, V.Undef, CG_1194, Call(Q_1206, V.Undef, a_1222, ((V)((Truthy(a_1222) ? 3.3 : 4.4)))), GetC(G_1205, "n", ref _ic[254]), ((V)(0.55)), ((V)(0.55)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(hatch_45, V.Undef, CD_1195, F_1203, ((V)((PI_22 / 2D))), ((V)(1.8)), ((V)(0.25)), NewObj(1).Put("sh", ((V)(0.9))).V);
return default;
}, 1, "", true));
if (((ToNum(GetC(GetC(S_1154, "pts", ref _ic[257]), "length", ref _ic[258])) % 5D) == 0D)) {
Call(ringL_49, V.Undef, CG_1194, S_1154, ((V)(3D)), ((V)(5D)), ((V)(0.5)), ((V)(0D)));
}
Call(on_1114, V.Undef, S_1154, Arr(CD_1195, CG_1194));
zf_1196 = GetIdx(L_1156, 5D);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[259], Fn((V _arrowThis1231, int _argc1224, V sg_1230, V _a1227, V _a1228, V _a1229, V[] _rest1225) => {
double x_1232 = 0;
V y_1233 = default;
V T_1234 = default;
x_1232 = (ToNum(sg_1230) * ((w_1158 / 2D) - 1.5));
y_1233 = Add(GetIdx(L_1156, 2D), ((V)(1.5)));
T_1234 = Arr(Call(ball_12, V.Undef, ((V)(x_1232)), ((V)((ToNum(y_1233) - 1.4))), ((V)((ToNum(zf_1196) - 1.2))), ((V)(1.2)), ((V)("#f0c24a")), NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).Put("noOut", ((V)(1D))).V), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(x_1232)), ((V)((ToNum(zf_1196) - 1.2))))).Put("a", ((V)(0.4))).Put("b", ((V)(1.5))).Put("n", ((V)(8D))).Put("rings", Arr(Arr(((V)((ToNum(y_1233) - 7D))), ((V)(0D)), ((V)(1.6))), Arr(((V)((ToNum(y_1233) - 3.2))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(y_1233) - 2.4))), ((V)(0D)), ((V)(0.5))))).Put("col", ((V)("#d9a83a"))).Put("mat", ((V)("metal"))).Put("noOut", ((V)(1D))).V));
Call(on_1114, V.Undef, S_1154, T_1234, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
return default;
}
if ((SEq(GetC(S_1154, "col", ref _ic[260]), F0_1116) || SEq(GetC(S_1154, "col", ref _ic[261]), Call(shade_18, V.Undef, F0_1116, ((V)(0.86)))))) {
V D1_1235 = default;
V D2_1236 = default;
{ Tup _t1237 = CallT(sheen_1118, V.Undef, S_1154).Listed();
D1_1235 = _t1237.Get(0);
D2_1236 = _t1237.Get(1);
}
InvokeC(Call(sides_51, V.Undef, S_1154, ((V)(6D))), "forEach", ref _ic[265], Fn((V _arrowThis1245, int _argc1238, V F_1244, V _a1241, V _a1242, V _a1243, V[] _rest1239) => {
if ((GtN(GetIdx(GetC(F_1244, "n", ref _ic[262]), 1D), (-0.3)) && GtN(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_1244, "q", ref _ic[263]), 1D), GetIdx(GetC(F_1244, "q", ref _ic[264]), 0D))).V), 6D))) {
Call(velvet_58, V.Undef, D1_1235, D2_1236, F_1244, R_1115, ((V)(2D)));
}
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_1154, ((V)(2D))), "forEach", ref _ic[266], Fn((V _arrowThis1253, int _argc1246, V F_1252, V _a1249, V _a1250, V _a1251, V[] _rest1247) => {
return Call(velvet_58, V.Undef, D1_1235, D2_1236, F_1252, R_1115, ((V)(2D)));
}, 1, "", true));
Call(on_1114, V.Undef, S_1154, Arr(D1_1235, D2_1236));
}
return default;
}, 1, "", true));
if ((SEqN(li_1112, 1D) || SEqN(li_1112, 3D))) {
V rl_1254 = default;
V ab_1255 = default;
rl_1254 = InvokeC(B_1117, "find", ref _ic[276], Fn((V _arrowThis1263, int _argc1256, V b_1262, V _a1259, V _a1260, V _a1261, V[] _rest1257) => {
return ((((SEq(GetC(GetC(b_1262, "S", ref _ic[268]), "col", ref _ic[269]), F0_1116) ? V.True : V.False) is var _t1264 && !Truthy(_t1264) ? _t1264 : GetC(GetC(GetC(b_1262, "S", ref _ic[270]), "pts", ref _ic[271]), "length", ref _ic[272])) is var _t1265 && !Truthy(_t1265) ? _t1265 : GetC(Call(caps_50, V.Undef, GetC(b_1262, "S", ref _ic[273]), ((V)(2D))), "length", ref _ic[274])) is var _t1266 && !Truthy(_t1266) ? _t1266 : (GtN(GetIdx(GetC(b_1262, "L", ref _ic[275]), 2D), 50D) ? V.True : V.False));
}, 1, "", true));
ab_1255 = InvokeC(B_1117, "find", ref _ic[280], Fn((V _arrowThis1274, int _argc1267, V b_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
return ((SEq(GetC(GetC(b_1273, "S", ref _ic[277]), "col", ref _ic[278]), F0_1116) && LtN(GetIdx(GetC(b_1273, "L", ref _ic[279]), 2D), 30D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(rl_1254)) {
V PG_1275 = default;
PG_1275 = Call(dec_24, V.Undef, ((V)("#f0c24a")));
InvokeC(Call(caps_50, V.Undef, GetC(rl_1254, "S", ref _ic[281]), ((V)(2D))), "forEach", ref _ic[282], Fn((V _arrowThis1283, int _argc1276, V F_1282, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
return Call(outline_47, V.Undef, PG_1275, F_1282, ((V)(0.93)), ((V)(0.75)));
}, 1, "", true));
Call(on_1114, V.Undef, GetC(rl_1254, "S", ref _ic[283]), Arr(PG_1275));
}
if (Truthy(ab_1255)) {
V NL_1284 = default;
V z_1285 = default;
V x0_1286 = default;
double x1_1287 = 0;
V y0_1288 = default;
double y1_1289 = 0;
NL_1284 = Call(dec_24, V.Undef, ((V)("#f3cf62")), NewObj(1).Put("shine", ((V)(1D))).V);
z_1285 = Add(GetIdx(GetC(ab_1255, "L", ref _ic[284]), 5D), ((V)(0.06)));
x0_1286 = Add(GetIdx(GetC(ab_1255, "L", ref _ic[285]), 0D), ((V)(2D)));
x1_1287 = (ToNum(GetIdx(GetC(ab_1255, "L", ref _ic[286]), 1D)) - 2D);
y0_1288 = Add(GetIdx(GetC(ab_1255, "L", ref _ic[287]), 2D), ((V)(2D)));
y1_1289 = (ToNum(GetIdx(GetC(ab_1255, "L", ref _ic[288]), 3D)) - 2D);
{
V y_1290 = default;
y_1290 = y0_1288;
while (true) {
V y_1290_it = y_1290;
if (!(LeN(y_1290_it, y1_1289))) break;
InvokeC(Arr(x0_1286, ((V)(x1_1287))), "forEach", ref _ic[289], Fn((V _arrowThis1299, int _argc1292, V x_1298, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
return Call(spot_25, V.Undef, NL_1284, Arr(x_1298, y_1290_it, z_1285), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.62)), ((V)(0.62)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
y_1290 = y_1290_it;
y_1290 = Add(y_1290, ((V)(2.7)));
}
}
Call(on_1114, V.Undef, GetC(ab_1255, "S", ref _ic[290]), Arr(NL_1284));
}
}
if (SEqN(li_1112, 0D)) {
V rl_1300 = default;
rl_1300 = InvokeC(B_1117, "find", ref _ic[297], Fn((V _arrowThis1308, int _argc1301, V b_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
return (((SEq(GetC(GetC(b_1307, "S", ref _ic[291]), "col", ref _ic[292]), F0_1116) && ((ToNum(GetIdx(GetC(b_1307, "L", ref _ic[293]), 1D)) - ToNum(GetIdx(GetC(b_1307, "L", ref _ic[294]), 0D))) > 200D)) && ((ToNum(GetIdx(GetC(b_1307, "L", ref _ic[295]), 3D)) - ToNum(GetIdx(GetC(b_1307, "L", ref _ic[296]), 2D))) < 14D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(rl_1300)) {
V L_1309 = default;
double zc_1310 = 0;
V y0_1311 = default;
double a_1312 = 0;
double bb_1313 = 0;
V CR_1314 = default;
V FN_1315 = default;
V FL_1316 = default;
V HL_1317 = default;
V SC_1318 = default;
L_1309 = GetC(rl_1300, "L", ref _ic[298]);
zc_1310 = (ToNum(Add(GetIdx(L_1309, 4D), GetIdx(L_1309, 5D))) / 2D);
y0_1311 = Add(GetIdx(L_1309, 3D), ((V)(0.3)));
a_1312 = 14D;
bb_1313 = 10D;
CR_1314 = Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), Add(y0_1311, ((V)(bb_1313))))).Put("a", ((V)(a_1312))).Put("b", ((V)(bb_1313))).Put("n", ((V)(22D))).Put("rings", Arr(Arr(((V)((zc_1310 - 1.1))), ((V)(0.7)), ((V)(0.9))), Arr(((V)((zc_1310 - 0.5))), ((V)(0D))), Arr(((V)((zc_1310 + 0.5))), ((V)(0D))), Arr(((V)((zc_1310 + 1.1))), ((V)(0.7)), ((V)(0.9))))).Put("col", GOLD_23).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V);
FN_1315 = Call(ball_12, V.Undef, ((V)(0D)), ((V)((ToNum(Add(y0_1311, ((V)((bb_1313 * 2D))))) - 0.6))), ((V)(zc_1310)), ((V)(1.7)), ((V)("#f0c24a")), NewObj(4).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).V);
FL_1316 = Call(dec_24, V.Undef, ((V)("#9a6a14")), NewObj(1).Put("op", ((V)(0.75))).V);
HL_1317 = Call(dec_24, V.Undef, ((V)("#fff1b0")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Arr(((V)(1D)), ((V)(2D))), "forEach", ref _ic[309], Fn((V _arrowThis1326, int _argc1319, V c0_1325, V _a1322, V _a1323, V _a1324, V[] _rest1320) => {
return InvokeC(Call(caps_50, V.Undef, CR_1314, c0_1325), "forEach", ref _ic[308], Fn((V _arrowThis1334, int _argc1327, V F_1333, V _a1330, V _a1331, V _a1332, V[] _rest1328) => {
V G_1335 = default;
G_1335 = Call(fr2_39, V.Undef, F_1333);
Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis1343, int _argc1336, V i_1342, V _a1339, V _a1340, V _a1341, V[] _rest1337) => {
double t_1344 = 0;
double r0_1345 = 0;
double r1_1346 = 0;
t_1344 = (PI_22 * (0.1 + ((0.8 * ToNum(i_1342)) / 8D)));
r0_1345 = 2.2;
r1_1346 = 9.4;
InvokeC((NumTruthy((ToNum(i_1342) % 2D)) ? HL_1317 : FL_1316), "line", ref _ic[302], Arr(InvokeC(G_1335, "at", ref _ic[299], ((V)(((FdLibm.Cos(t_1344) * r0_1345) * (SEqN(c0_1325, 1D) ? (-1D) : 1D)))), ((V)((((-bb_1313) + 1.4) + (FdLibm.Sin(t_1344) * r0_1345))))), InvokeC(G_1335, "at", ref _ic[300], ((V)(((FdLibm.Cos(t_1344) * r1_1346) * (SEqN(c0_1325, 1D) ? (-1D) : 1D)))), ((V)((((-bb_1313) + 1.4) + (FdLibm.Sin(t_1344) * r1_1346)))))), GetC(G_1335, "n", ref _ic[301]), ((V)(0.42)), ((V)(1D)));
return default;
}, 1, "", true));
InvokeC(FL_1316, "line", ref _ic[305], Call(rep_29, V.Undef, ((V)(13D)), Fn((V _arrowThis1354, int _argc1347, V i_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
double t_1355 = 0;
t_1355 = ((PI_22 * ToNum(i_1353)) / 12D);
return InvokeC(G_1335, "at", ref _ic[303], ((V)((FdLibm.Cos(t_1355) * 11D))), ((V)((((-bb_1313) + 1.2) + (FdLibm.Sin(t_1355) * 8.8)))));
return default;
}, 1, "", true)), GetC(G_1335, "n", ref _ic[304]), ((V)(0.5)));
Call(spot_25, V.Undef, FL_1316, InvokeC(G_1335, "at", ref _ic[306], ((V)(0D)), ((V)(((-bb_1313) + 2D)))), GetC(G_1335, "n", ref _ic[307]), ((V)(1.5)), ((V)(1.1)), ((V)(0D)), ((V)(8D)));
return default;
}, 1, "", true));
}, 1, "", true));
SC_1318 = Call(dec_24, V.Undef, ((V)("#f0c24a")), NewObj(1).Put("op", ((V)(0.95))).V);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[311], Fn((V _arrowThis1363, int _argc1356, V sg_1362, V _a1359, V _a1360, V _a1361, V[] _rest1357) => {
InvokeC(SC_1318, "line", ref _ic[310], Call(rep_29, V.Undef, ((V)(16D)), FnTup((V _arrowThis1371, int _argc1364, V i_1370, V _a1367, V _a1368, V _a1369, V[] _rest1365) => {
double t_1372 = 0;
double x_1373 = 0;
t_1372 = (ToNum(i_1370) / 15D);
x_1373 = (ToNum(sg_1362) * (15D + (t_1372 * 30D)));
return new Tup(((V)(x_1373)), Add(GetIdx(L_1309, 3D), ((V)(0.08))), ((V)((zc_1310 + (FdLibm.Sin(((t_1372 * PI_22) * 2.2)) * 2.4)))));
return default;
}, 1, "", true)), Y3_37, ((V)(0.65)), ((V)(1D)));
Call(rep_29, V.Undef, ((V)(4D)), Fn((V _arrowThis1381, int _argc1374, V j_1380, V _a1377, V _a1378, V _a1379, V[] _rest1375) => {
return Call(spot_25, V.Undef, SC_1318, Arr(((V)((ToNum(sg_1362) * (19D + (ToNum(j_1380) * 7.5))))), Add(GetIdx(L_1309, 3D), ((V)(0.1))), ((V)((zc_1310 + (NumTruthy((ToNum(j_1380) % 2D)) ? 2.6 : (-2.6)))))), Y3_37, ((V)(0.9)), ((V)(0.5)), ((V)((0.5 * ToNum(sg_1362)))), ((V)(6D)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_1114, V.Undef, GetC(rl_1300, "S", ref _ic[312]), Arr(CR_1314, FN_1315, SC_1318, FL_1316, HL_1317));
}
}
return default;
}, 3, "", true);
apronTex_60 = Fn((V _arrowThis1390, int _argc1382, V o_1388, V P_1389, V _a1386, V _a1387, V[] _rest1383) => {
V on_1391 = default;
V AP_1392 = default;
Tup L_1393 = default;
V R_1394 = default;
V LS_1395 = default;
V BO_1396 = default;
V SH_1397 = default;
V FA_1398 = default;
V FB_1399 = default;
V y_1400 = default;
V fr_1401 = default;
on_1391 = Call(glue_27, V.Undef, o_1388);
AP_1392 = Call(at_26, V.Undef, o_1388, Arr(((V)(0D)), ((V)(15D)), ((V)(0D))), GOLD_23);
if (!(Truthy(AP_1392))) {
return default;
}
L_1393 = CallT(bbS_38, V.Undef, AP_1392);
R_1394 = Call(R0_28, V.Undef, ((V)("ap25")));
LS_1395 = Call(dec_24, V.Undef, ((V)("#b8862a")), NewObj(1).Put("op", ((V)(0.32))).V);
BO_1396 = Call(dec_24, V.Undef, ((V)("#8a2f22")), NewObj(1).Put("op", ((V)(0.55))).V);
SH_1397 = Call(dec_24, V.Undef, ((V)("#fff1b0")), NewObj(1).Put("op", ((V)(0.35))).V);
FA_1398 = Call(dec_24, V.Undef, ((V)("#e9b94a")));
FB_1399 = Call(dec_24, V.Undef, ((V)("#b8862a")));
InvokeC(Call(sides_51, V.Undef, AP_1392, ((V)(3D))), "forEach", ref _ic[324], Fn((V _arrowThis1409, int _argc1402, V F_1408, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
V fl_1410 = default;
V G_1411 = default;
V P2_1412 = default;
V xs_1413 = default;
V ys_1414 = default;
double W_1415 = 0;
double H_1416 = 0;
fl_1410 = InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_1408, "q", ref _ic[313]), 1D), GetIdx(GetC(F_1408, "q", ref _ic[314]), 0D))).V);
if (LtN(fl_1410, 4D)) {
return default;
}
Call(hatch_45, V.Undef, LS_1395, F_1408, ((V)(0D)), ((V)(3.6)), ((V)(0.18)), NewObj(1).Put("sh", ((V)(0.99))).V);
Call(hatch_45, V.Undef, LS_1395, F_1408, ((V)((PI_22 / 2D))), ((V)(4.2)), ((V)(0.18)), NewObj(2).Put("sh", ((V)(0.99))).Put("ph", ((V)(1.3))).V);
G_1411 = Call(fr2_39, V.Undef, F_1408);
P2_1412 = GetC(G_1411, "P", ref _ic[315]);
xs_1413 = InvokeC(P2_1412, "map", ref _ic[316], Fn((V _arrowThis1424, int _argc1417, V q_1423, V _a1420, V _a1421, V _a1422, V[] _rest1418) => {
return GetIdx(q_1423, 0D);
}, 1, "", true));
ys_1414 = InvokeC(P2_1412, "map", ref _ic[317], Fn((V _arrowThis1432, int _argc1425, V q_1431, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
return GetIdx(q_1431, 1D);
}, 1, "", true));
W_1415 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_1413).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_1413).V)));
H_1416 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_1414).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_1414).V)));
Call(rep_29, V.Undef, ((V)(Round((W_1415 / 14D)))), Fn((V _arrowThis1439, int _argc1433, V _a1435, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
double a_1440 = 0;
double b_1441 = 0;
a_1440 = (((-W_1415) / 2D) + (ToNum(Call(R_1394, V.Undef)) * W_1415));
b_1441 = ((LtN(Call(R_1394, V.Undef), 0.5) ? (-1D) : 1D) * ((H_1416 / 2D) - 0.7));
Call(spot_25, V.Undef, BO_1396, InvokeC(G_1411, "at", ref _ic[318], ((V)(a_1440)), ((V)(b_1441))), GetC(G_1411, "n", ref _ic[319]), ((V)((0.6 + (ToNum(Call(R_1394, V.Undef)) * 1.4)))), ((V)((0.35 + (ToNum(Call(R_1394, V.Undef)) * 0.3)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
InvokeC(SH_1397, "line", ref _ic[323], Arr(InvokeC(G_1411, "at", ref _ic[320], ((V)((((-W_1415) / 2D) + 1D))), ((V)(((H_1416 / 2D) - 0.6)))), InvokeC(G_1411, "at", ref _ic[321], ((V)(((W_1415 / 2D) - 1D))), ((V)(((H_1416 / 2D) - 0.6))))), GetC(G_1411, "n", ref _ic[322]), ((V)(0.3)));
return default;
}, 1, "", true));
y_1400 = L_1393.Get(2);
fr_1401 = Fn((V _arrowThis1451, int _argc1442, V P0_1448, V P1_1449, V n_1450, V _a1447, V[] _rest1443) => {
double cnt_1452 = 0;
cnt_1452 = Round((ToNum(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, P1_1449, P0_1448)).V)) / 1.15));
Call(rep_29, V.Undef, ((V)(cnt_1452)), Fn((V _arrowThis1460, int _argc1453, V i_1459, V _a1456, V _a1457, V _a1458, V[] _rest1454) => {
V p_1461 = default;
Tup lift_1462 = default;
p_1461 = Call(add_30, V.Undef, P0_1448, Call(mul_32, V.Undef, Call(sub_31, V.Undef, P1_1449, P0_1448), ((V)((ToNum(Add(i_1459, ((V)(0.5)))) / cnt_1452)))));
lift_1462 = CallT(add_30, V.Undef, p_1461, Call(mul_32, V.Undef, n_1450, ((V)(0.25))));
InvokeC((NumTruthy((ToNum(i_1459) % 2D)) ? FB_1399 : FA_1398), "line", ref _ic[325], Arr(Arr(lift_1462.Get(0), Add(y_1400, ((V)(0.2))), lift_1462.Get(2)), Arr(lift_1462.Get(0), ((V)((ToNum(y_1400) - 3.4))), lift_1462.Get(2))), n_1450, ((V)(0.62)));
return default;
}, 1, "", true));
return default;
}, 3, "", true);
Call(fr_1401, V.Undef, Arr(Add(L_1393.Get(0), ((V)(2D))), ((V)(0D)), L_1393.Get(5)), Arr(((V)((ToNum(L_1393.Get(1)) - 2D))), ((V)(0D)), L_1393.Get(5)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(fr_1401, V.Undef, Arr(((V)((ToNum(L_1393.Get(1)) - 2D))), ((V)(0D)), L_1393.Get(4)), Arr(Add(L_1393.Get(0), ((V)(2D))), ((V)(0D)), L_1393.Get(4)), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))));
Call(fr_1401, V.Undef, Arr(L_1393.Get(1), ((V)(0D)), ((V)((ToNum(L_1393.Get(5)) - 2D)))), Arr(L_1393.Get(1), ((V)(0D)), Add(L_1393.Get(4), ((V)(2D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(fr_1401, V.Undef, Arr(L_1393.Get(0), ((V)(0D)), Add(L_1393.Get(4), ((V)(2D)))), Arr(L_1393.Get(0), ((V)(0D)), ((V)((ToNum(L_1393.Get(5)) - 2D)))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))));
Call(on_1391, V.Undef, AP_1392, Arr(LS_1395, BO_1396, SH_1397, FA_1398, FB_1399));
return default;
}, 2, "", true);
Set(N_21, "chester25", Fn((V _arrowThis1470, int _argc1463, V S_1469, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
V B_1471 = default;
V D_1472 = default;
B_1471 = InvokeC(N_21, "chester", ref _ic[326], S_1469);
D_1472 = Object_assign(NewObj(0).V, B_1471);
Set(D_1472, "layers", InvokeC(GetC(B_1471, "layers", ref _ic[328]), "map", ref _ic[329], Fn((V _arrowThis1481, int _argc1473, V L_1479, V i_1480, V _a1477, V _a1478, V[] _rest1474) => {
return Object_assign(NewObj(0).V, L_1479, NewObj(1).Put("build", Fn((V _arrowThis1489, int _argc1482, V P_1488, V _a1485, V _a1486, V _a1487, V[] _rest1483) => {
V o_1490 = default;
o_1490 = InvokeC(L_1479, "build", ref _ic[327], P_1488);
Call(chesTex_59, V.Undef, o_1490, P_1488, i_1480);
return o_1490;
return default;
}, 1, "build", true)).V);
}, 2, "", true)));
Set(D_1472, "build", Fn((V _arrowThis1498, int _argc1491, V P_1497, V _a1494, V _a1495, V _a1496, V[] _rest1492) => {
V o_1499 = default;
o_1499 = InvokeC(B_1471, "build", ref _ic[330], P_1497);
if (Truthy(GetC(S_1469, "gold", ref _ic[331]))) {
Call(apronTex_60, V.Undef, o_1499, P_1497);
}
return o_1499;
return default;
}, 1, "", true));
return D_1472;
return default;
}, 1, "", true));
CF_61 = ((V)("#26282e"));
thrTex_62 = Fn((V _arrowThis1508, int _argc1500, V o_1506, V P_1507, V _a1504, V _a1505, V[] _rest1501) => {
V on_1509 = default;
V R_1510 = default;
V B_1511 = default;
on_1509 = Call(glue_27, V.Undef, o_1506);
R_1510 = Call(R0_28, V.Undef, ((V)("th25")));
B_1511 = InvokeC(InvokeC(o_1506, "map", ref _ic[336], Fn((V _arrowThis1527, int _argc1520, V S_1526, V _a1523, V _a1524, V _a1525, V[] _rest1521) => {
return NewObj(2).Put("S", S_1526).Put("L", Call(bbS_38, V.Undef, S_1526)).V;
}, 1, "", true)), "filter", ref _ic[337], Fn((V _arrowThis1519, int _argc1512, V b_1518, V _a1515, V _a1516, V _a1517, V[] _rest1513) => {
return ((!(Truthy(GetC(GetC(b_1518, "S", ref _ic[332]), "par", ref _ic[333]))) && !(Truthy(GetC(GetC(b_1518, "S", ref _ic[334]), "emit", ref _ic[335])))) ? V.True : V.False);
}, 1, "", true));
InvokeC(B_1511, "forEach", ref _ic[378], Fn((V _arrowThis1538, int _argc1528, V _a1530, V _a1531, V _a1532, V _a1533, V[] _rest1529) => {
double w_1539 = 0;
double h_1540 = 0;
double d_1541 = 0;
V S_1535 = default;
V L_1537 = default;
if (_a1530.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a1530));
{ V _t1534 = Get(_a1530, "S");
S_1535 = _t1534; }
{ V _t1536 = Get(_a1530, "L");
L_1537 = _t1536; }
w_1539 = (ToNum(GetIdx(L_1537, 1D)) - ToNum(GetIdx(L_1537, 0D)));
h_1540 = (ToNum(GetIdx(L_1537, 3D)) - ToNum(GetIdx(L_1537, 2D)));
d_1541 = (ToNum(GetIdx(L_1537, 5D)) - ToNum(GetIdx(L_1537, 4D)));
if (SEq(GetC(S_1535, "col", ref _ic[338]), GetC(P_1507, "a", ref _ic[339]))) {
V T1_1542 = default;
V T2_1543 = default;
V CC_1544 = default;
V fc_1545 = default;
Set(S_1535, "col", CF_61);
Set(S_1535, "mat", ((V)("pl")));
Set(S_1535, "shine", ((V)(1D)));
Set(S_1535, "soft", ((V)(0D)));
T1_1542 = Call(dec_24, V.Undef, ((V)("#4a4e57")), NewObj(1).Put("op", ((V)(0.55))).V);
T2_1543 = Call(dec_24, V.Undef, ((V)("#0d0e11")), NewObj(1).Put("op", ((V)(0.6))).V);
CC_1544 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.22))).V);
InvokeC(GetC(S_1535, "faces", ref _ic[341]), "forEach", ref _ic[342], Fn((V _arrowThis1553, int _argc1546, V F_1552, V _a1549, V _a1550, V _a1551, V[] _rest1547) => {
V G_1554 = default;
G_1554 = Call(fr2_39, V.Undef, F_1552);
if ((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_1554, "P", ref _ic[340])))) < 4D)) {
return default;
}
Call(hatch_45, V.Undef, T1_1542, F_1552, ((V)((PI_22 / 4D))), ((V)(1.7)), ((V)(0.4)), NewObj(1).Put("sh", ((V)(0.98))).V);
Call(hatch_45, V.Undef, T2_1543, F_1552, ((V)(((-PI_22) / 4D))), ((V)(1.7)), ((V)(0.4)), NewObj(2).Put("sh", ((V)(0.98))).Put("ph", ((V)(0.85))).V);
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_1535, ((V)(4D))), "forEach", ref _ic[349], Fn((V _arrowThis1562, int _argc1555, V F_1561, V _a1558, V _a1559, V _a1560, V[] _rest1556) => {
if ((GtN(GetIdx(GetC(F_1561, "n", ref _ic[343]), 1D), 0.25) || ((System.Math.Abs(ToNum(GetIdx(GetC(F_1561, "n", ref _ic[344]), 2D))) > 0.8) && LtN(Call(R_1510, V.Undef), 0.5)))) {
Call(wavy_46, V.Undef, CC_1544, F_1561, FnTup((V _arrowThis1571, int _argc1563, V t_1569, V G_1570, V _a1567, V _a1568, V[] _rest1564) => {
V xs_1572 = default;
V ys_1573 = default;
double W_1574 = 0;
double H_1575 = 0;
xs_1572 = InvokeC(GetC(G_1570, "P", ref _ic[345]), "map", ref _ic[346], Fn((V _arrowThis1583, int _argc1576, V q_1582, V _a1579, V _a1580, V _a1581, V[] _rest1577) => {
return GetIdx(q_1582, 0D);
}, 1, "", true));
ys_1573 = InvokeC(GetC(G_1570, "P", ref _ic[347]), "map", ref _ic[348], Fn((V _arrowThis1591, int _argc1584, V q_1590, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
return GetIdx(q_1590, 1D);
}, 1, "", true));
W_1574 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_1572).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_1572).V)));
H_1575 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_1573).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_1573).V)));
return new Tup(((V)((((-W_1574) / 2D) + (W_1574 * ToNum(t_1569))))), ((V)((H_1575 * 0.25))));
return default;
}, 2, "", true), ((V)(6D)), ((V)(0.9)), ((V)(1D)));
}
return default;
}, 1, "", true));
Call(on_1509, V.Undef, S_1535, Arr(T1_1542, T2_1543, CC_1544));
fc_1545 = InvokeC(Call(caps_50, V.Undef, S_1535, ((V)(2D))), "filter", ref _ic[351], Fn((V _arrowThis1599, int _argc1592, V F_1598, V _a1595, V _a1596, V _a1597, V[] _rest1593) => {
return (GtN(GetIdx(GetC(F_1598, "n", ref _ic[350]), 2D), 0.9) ? V.True : V.False);
}, 1, "", true));
if (Truthy((GetC(fc_1545, "length", ref _ic[352]) is var _t1600 && !Truthy(_t1600) ? _t1600 : (GtN(GetIdx(L_1537, 2D), 40D) ? V.True : V.False)))) {
V LD_1601 = default;
LD_1601 = Call(dec_24, V.Undef, ((V)("#5fe6ff")), NewObj(1).Put("emit", ((V)(1D))).V);
InvokeC(fc_1545, "forEach", ref _ic[353], Fn((V _arrowThis1609, int _argc1602, V F_1608, V _a1605, V _a1606, V _a1607, V[] _rest1603) => {
return Call(outline_47, V.Undef, LD_1601, F_1608, ((V)(0.9)), ((V)(0.55)));
}, 1, "", true));
if ((h_1540 > 20D)) {
V GR_1610 = default;
V GD_1611 = default;
GR_1610 = Call(dec_24, V.Undef, ((V)("#0a0b0d")));
GD_1611 = Call(dec_24, V.Undef, ((V)("#6d7380")), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(fc_1545, "forEach", ref _ic[359], Fn((V _arrowThis1619, int _argc1612, V F_1618, V _a1615, V _a1616, V _a1617, V[] _rest1613) => {
V G_1620 = default;
G_1620 = Call(fr2_39, V.Undef, F_1618);
InvokeC(GR_1610, "poly", ref _ic[356], Call(rep_29, V.Undef, ((V)(16D)), Fn((V _arrowThis1628, int _argc1621, V i_1627, V _a1624, V _a1625, V _a1626, V[] _rest1622) => {
double a_1629 = 0;
a_1629 = (((ToNum(i_1627) / 16D) * 2D) * PI_22);
return InvokeC(G_1620, "at", ref _ic[354], ((V)((FdLibm.Cos(a_1629) * 5.2))), ((V)((2D + (FdLibm.Sin(a_1629) * 5.2)))));
return default;
}, 1, "", true)), GetC(G_1620, "n", ref _ic[355]));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis1637, int _argc1630, V i_1636, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
return Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis1645, int _argc1638, V j_1644, V _a1641, V _a1642, V _a1643, V[] _rest1639) => {
double a_1646 = 0;
double b_1647 = 0;
a_1646 = ((-4D) + (ToNum(i_1636) * 2D));
b_1647 = ((-2D) + (ToNum(j_1644) * 2D));
if ((((a_1646 * a_1646) + (b_1647 * b_1647)) < 19D)) {
Call(spot_25, V.Undef, GD_1611, InvokeC(G_1620, "at", ref _ic[357], ((V)(a_1646)), ((V)((2D + b_1647)))), GetC(G_1620, "n", ref _ic[358]), ((V)(0.38)), ((V)(0.38)), ((V)(0D)), ((V)(5D)));
}
return default;
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_1509, V.Undef, S_1535, Arr(GR_1610, GD_1611));
}
Call(on_1509, V.Undef, S_1535, Arr(LD_1601));
}
if (((w_1539 > 50D) && (h_1540 > 40D))) {
V EM_1648 = default;
EM_1648 = Call(dec_24, V.Undef, ((V)("#5fe6ff")), NewObj(1).Put("emit", ((V)(1D))).V);
InvokeC(Call(caps_50, V.Undef, S_1535, ((V)(1D))), "forEach", ref _ic[367], Fn((V _arrowThis1656, int _argc1649, V F_1655, V _a1652, V _a1653, V _a1654, V[] _rest1650) => {
V G_1657 = default;
V Q_1658 = default;
double yy_1659 = 0;
if (GtN(GetIdx(GetC(F_1655, "n", ref _ic[360]), 2D), (-0.9))) {
return default;
}
G_1657 = Call(fr2_39, V.Undef, F_1655);
Q_1658 = Fn((V _arrowThis1668, int _argc1660, V a_1666, V b_1667, V _a1664, V _a1665, V[] _rest1661) => {
return InvokeC(G_1657, "at", ref _ic[361], a_1666, b_1667);
}, 2, "", true);
yy_1659 = 6D;
InvokeC(EM_1648, "line", ref _ic[363], Arr(Call(Q_1658, V.Undef, ((V)((-9D))), ((V)((yy_1659 - 4D)))), Call(Q_1658, V.Undef, ((V)(0D)), ((V)((yy_1659 + 4D)))), Call(Q_1658, V.Undef, ((V)(9D)), ((V)((yy_1659 - 4D))))), GetC(G_1657, "n", ref _ic[362]), ((V)(0.9)));
InvokeC(EM_1648, "line", ref _ic[365], Arr(Call(Q_1658, V.Undef, ((V)((-6D))), ((V)((yy_1659 - 8D)))), Call(Q_1658, V.Undef, ((V)(0D)), ((V)((yy_1659 - 2.5)))), Call(Q_1658, V.Undef, ((V)(6D)), ((V)((yy_1659 - 8D))))), GetC(G_1657, "n", ref _ic[364]), ((V)(0.7)));
Call(spot_25, V.Undef, EM_1648, Call(Q_1658, V.Undef, ((V)(0D)), ((V)((yy_1659 + 7D)))), GetC(G_1657, "n", ref _ic[366]), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(8D)));
return default;
}, 1, "", true));
Call(on_1509, V.Undef, S_1535, Arr(EM_1648));
}
return default;
}
if (SEq(GetC(S_1535, "col", ref _ic[368]), GetC(P_1507, "aL", ref _ic[369]))) {
V QD_1669 = default;
V QL_1670 = default;
V PF_1671 = default;
V WL_1672 = default;
double nr_1673 = 0;
Set(S_1535, "mat", ((V)("lea")));
QD_1669 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_1535, "col", ref _ic[370]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.6))).V);
QL_1670 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_1535, "col", ref _ic[371]), ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.4))).V);
PF_1671 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_1535, "col", ref _ic[372]), ((V)(0.55))), NewObj(1).Put("op", ((V)(0.7))).V);
WL_1672 = Call(dec_24, V.Undef, ((V)("#d5dde2")), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(Call(caps_50, V.Undef, S_1535, ((V)(2D))), "forEach", ref _ic[373], Fn((V _arrowThis1681, int _argc1674, V F_1680, V _a1677, V _a1678, V _a1679, V[] _rest1675) => {
Call(hatch_45, V.Undef, QD_1669, F_1680, ((V)((PI_22 / 4D))), ((V)(5.5)), ((V)(0.5)), NewObj(1).Put("sh", ((V)(0.9))).V);
Call(hatch_45, V.Undef, QD_1669, F_1680, ((V)(((-PI_22) / 4D))), ((V)(5.5)), ((V)(0.5)), NewObj(1).Put("sh", ((V)(0.9))).V);
Call(hatch_45, V.Undef, QL_1670, F_1680, ((V)((PI_22 / 4D))), ((V)(5.5)), ((V)(0.18)), NewObj(2).Put("sh", ((V)(0.9))).Put("ph", ((V)(0.5))).V);
Call(hatch_45, V.Undef, QL_1670, F_1680, ((V)(((-PI_22) / 4D))), ((V)(5.5)), ((V)(0.18)), NewObj(2).Put("sh", ((V)(0.9))).Put("ph", ((V)(0.5))).V);
Call(dots_48, V.Undef, PF_1671, F_1680, ((V)(1.9)), ((V)(0.24)), NewObj(3).Put("sh", ((V)(0.82))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
return default;
}, 1, "", true));
nr_1673 = ((h_1540 < 22D) ? 6D : 5D);
if (((ToNum(GetC(GetC(S_1535, "pts", ref _ic[374]), "length", ref _ic[375])) % nr_1673) == 0D)) {
Call(ringL_49, V.Undef, WL_1672, S_1535, ((V)((nr_1673 - 2D))), ((V)(nr_1673)), ((V)(0.35)), ((V)(((nr_1673 == 6D) ? 0.6 : 0D))));
}
Call(on_1509, V.Undef, S_1535, Arr(QD_1669, QL_1670, PF_1671, WL_1672));
return default;
}
if (SEq(GetC(S_1535, "col", ref _ic[376]), GetC(P_1507, "aD", ref _ic[377]))) {
Set(S_1535, "col", ((V)("#1b1d22")));
Set(S_1535, "mat", ((V)("pl")));
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
gyro_63 = Fn((V _arrowThis1696, int _argc1682, V c_1688, V R_1689, V y_1690, V zc_1691, V[] _rest1683) => {
V p_1697 = default;
double m_1698 = 0;
V Q_1699 = default;
V cy_1700 = default;
V runs_1701 = default;
V cur_1702 = default;
V kind_1703 = default;
V mk_1704 = default;
V xs_1705 = default;
V ys_1706 = default;
V col_1692 = default;
V dur_1693 = default;
V rev_1694 = default;
V tilt_1695 = default;
col_1692 = (_argc1682 > 4 ? _rest1683[0] : V.Undef);
dur_1693 = (_argc1682 > 5 ? _rest1683[1] : V.Undef);
rev_1694 = (_argc1682 > 6 ? _rest1683[2] : V.Undef);
tilt_1695 = (_argc1682 > 7 ? _rest1683[3] : V.Undef);
p_1697 = GetC(c_1688, "p", ref _ic[379]);
m_1698 = 56D;
Q_1699 = Call(rep_29, V.Undef, ((V)((m_1698 + 1D))), Fn((V _arrowThis1714, int _argc1707, V i_1713, V _a1710, V _a1711, V _a1712, V[] _rest1708) => {
double t_1715 = 0;
t_1715 = (((ToNum(i_1713) / m_1698) * 2D) * PI_22);
return Call(p_1697, V.Undef, ((V)((FdLibm.Cos(t_1715) * ToNum(R_1689)))), Add(Add(y_1690, ((V)((FdLibm.Sin((t_1715 * 2D)) * 0D)))), ((V)((FdLibm.Sin(t_1715) * ToNum((tilt_1695 is var _t1716 && Truthy(_t1716) ? _t1716 : ((V)(0D)))))))), Add(zc_1691, ((V)((FdLibm.Sin(t_1715) * ToNum(R_1689))))));
return default;
}, 1, "", true));
cy_1700 = CallT(p_1697, V.Undef, ((V)(0D)), y_1690, zc_1691).Get(1);
runs_1701 = NewObj(2).Put("b", Arr()).Put("f", Arr()).V;
cur_1702 = V.Null;
kind_1703 = V.Null;
InvokeC(Q_1699, "forEach", ref _ic[384], Fn((V _arrowThis1724, int _argc1717, V q_1723, V _a1720, V _a1721, V _a1722, V[] _rest1718) => {
V k_1725 = default;
k_1725 = ((V)((Lt(GetIdx(q_1723, 1D), cy_1700) ? "b" : "f")));
if (!SEq(k_1725, kind_1703)) {
if (Truthy((cur_1702 is var _t1726 && !Truthy(_t1726) ? _t1726 : (GtN(GetC(cur_1702, "length", ref _ic[380]), 1D) ? V.True : V.False)))) {
InvokeC(GetK(runs_1701, kind_1703), "push", ref _ic[381], cur_1702);
}
cur_1702 = (Truthy(cur_1702) ? Arr(GetIdx(cur_1702, (ToNum(GetC(cur_1702, "length", ref _ic[382])) - 1D))) : Arr());
kind_1703 = k_1725;
}
InvokeC(cur_1702, "push", ref _ic[383], q_1723);
return default;
}, 1, "", true));
if (Truthy((cur_1702 is var _t1727 && !Truthy(_t1727) ? _t1727 : (GtN(GetC(cur_1702, "length", ref _ic[385]), 1D) ? V.True : V.False)))) {
InvokeC(GetK(runs_1701, kind_1703), "push", ref _ic[386], cur_1702);
}
mk_1704 = Fn((V _arrowThis1736, int _argc1728, V L_1734, V op_1735, V _a1732, V _a1733, V[] _rest1729) => {
return InvokeC(InvokeC(L_1734, "map", ref _ic[395], Fn((V _arrowThis1744, int _argc1737, V P_1743, V _a1740, V _a1741, V _a1742, V[] _rest1738) => {
V d_1745 = default;
d_1745 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_1743, "map", ref _ic[387], Fn((V _arrowThis1753, int _argc1746, V q_1752, V _a1749, V _a1750, V _a1751, V[] _rest1747) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetIdx(q_1752, 0D))).S(" ").V(Call(f1_20, V.Undef, GetIdx(q_1752, 1D))).End()));
}, 1, "", true)), "join", ref _ic[388], ((V)("L")))).End()));
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_1745).S("\" fill=\"none\" stroke=\"#0d0f14\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1688, "k", ref _ic[389])) * 1.5))))).S("\" stroke-linecap=\"round\" opacity=\"").N((ToNum(op_1735) * 0.55)).S("\"/><path d=\"").V(d_1745).S("\" fill=\"none\" stroke=\"").V(col_1692).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1688, "k", ref _ic[390])) * 0.6))))).S("\" stroke-linecap=\"round\" opacity=\"").N((ToNum(op_1735) * 0.6)).S("\"/><path d=\"").V(d_1745).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1688, "k", ref _ic[391])) * 0.75))))).S("\" stroke-linecap=\"round\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1688, "k", ref _ic[392])) * 1.6))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1688, "k", ref _ic[393])) * 10.4))))).S("\" opacity=\"").V(op_1735).S("\"><animate attributeName=\"stroke-dashoffset\" values=\"0;").V(Call(f1_20, V.Undef, ((V)((((Truthy(rev_1694) ? 1D : (-1D)) * ToNum(GetC(c_1688, "k", ref _ic[394]))) * 36D))))).S("\" dur=\"").V(dur_1693).S("s\" repeatCount=\"indefinite\"/></path>").End()));
return default;
}, 1, "", true)), "join", ref _ic[396], ((V)("")));
}, 2, "", true);
xs_1705 = InvokeC(Q_1699, "map", ref _ic[397], Fn((V _arrowThis1761, int _argc1754, V q_1760, V _a1757, V _a1758, V _a1759, V[] _rest1755) => {
return GetIdx(q_1760, 0D);
}, 1, "", true));
ys_1706 = InvokeC(Q_1699, "map", ref _ic[398], Fn((V _arrowThis1769, int _argc1762, V q_1768, V _a1765, V _a1766, V _a1767, V[] _rest1763) => {
return GetIdx(q_1768, 1D);
}, 1, "", true));
return NewObj(3).Put("back", Call(mk_1704, V.Undef, GetC(runs_1701, "b", ref _ic[399]), ((V)(0.55)))).Put("front", Call(mk_1704, V.Undef, GetC(runs_1701, "f", ref _ic[400]), ((V)(0.95)))).Put("bb", Arr(((V)((ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_1705).V)) - 3D))), ((V)((ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_1706).V)) - 3D))), Add(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_1705).V), ((V)(3D))), Add(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_1706).V), ((V)(3D))))).V;
return default;
}, 8, "", true);
mvPts_64 = Fn((V _arrowThis1778, int _argc1770, V S_1776, V f_1777, V _a1774, V _a1775, V[] _rest1771) => {
V seen_1779 = default;
seen_1779 = New(G("Set"));
InvokeC(GetC(S_1776, "pts", ref _ic[403]), "forEach", ref _ic[404], Fn((V _arrowThis1787, int _argc1780, V p_1786, V _a1783, V _a1784, V _a1785, V[] _rest1781) => {
Tup q_1788 = default;
if (Truthy(InvokeC(seen_1779, "has", ref _ic[401], p_1786))) {
return default;
}
InvokeC(seen_1779, "add", ref _ic[402], p_1786);
q_1788 = CallT(f_1777, V.Undef, p_1786);
SetIdx(p_1786, 0D, q_1788.Get(0));
SetIdx(p_1786, 1D, q_1788.Get(1));
SetIdx(p_1786, 2D, q_1788.Get(2));
return default;
}, 1, "", true));
return default;
}, 2, "", true);
thrFix_65 = Fn((V _arrowThis1797, int _argc1789, V o_1795, V P_1796, V _a1793, V _a1794, V[] _rest1790) => {
V B_1798 = default;
V bc_1799 = default;
V st_1800 = default;
B_1798 = InvokeC(o_1795, "map", ref _ic[405], Fn((V _arrowThis1808, int _argc1801, V S_1807, V _a1804, V _a1805, V _a1806, V[] _rest1802) => {
return NewObj(2).Put("S", S_1807).Put("L", Call(bbS_38, V.Undef, S_1807)).V;
}, 1, "", true));
bc_1799 = InvokeC(B_1798, "find", ref _ic[412], Fn((V _arrowThis1816, int _argc1809, V b_1815, V _a1812, V _a1813, V _a1814, V[] _rest1810) => {
return (((SEq(GetC(GetC(b_1815, "S", ref _ic[406]), "col", ref _ic[407]), GetC(P_1796, "aL", ref _ic[408])) && LtN(GetIdx(GetC(b_1815, "L", ref _ic[409]), 5D), 0D)) && ((ToNum(GetIdx(GetC(b_1815, "L", ref _ic[410]), 3D)) - ToNum(GetIdx(GetC(b_1815, "L", ref _ic[411]), 2D))) > 30D)) ? V.True : V.False);
}, 1, "", true));
st_1800 = InvokeC(B_1798, "find", ref _ic[417], Fn((V _arrowThis1824, int _argc1817, V b_1823, V _a1820, V _a1821, V _a1822, V[] _rest1818) => {
return ((SEq(GetC(GetC(b_1823, "S", ref _ic[413]), "col", ref _ic[414]), GetC(P_1796, "aL", ref _ic[415])) && GtN(GetIdx(GetC(b_1823, "L", ref _ic[416]), 5D), 15D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(bc_1799)) {
V L_1825 = default;
V z0_1826 = default;
double zt_1827 = 0;
double kz_1828 = 0;
double kx_1829 = 0;
double cx_1830 = 0;
L_1825 = GetC(bc_1799, "L", ref _ic[418]);
z0_1826 = GetIdx(L_1825, 4D);
zt_1827 = Min(ToNum(GetIdx(L_1825, 5D)), (ToNum((Truthy(st_1800) ? GetIdx(GetC(st_1800, "L", ref _ic[419]), 4D) : GetIdx(L_1825, 5D))) - 0.3));
kz_1828 = ((zt_1827 - ToNum(z0_1826)) / (ToNum(GetIdx(L_1825, 5D)) - ToNum(GetIdx(L_1825, 4D))));
kx_1829 = (26.6 / Max(26.6, ((ToNum(GetIdx(L_1825, 1D)) - ToNum(GetIdx(L_1825, 0D))) / 2D)));
cx_1830 = (ToNum(Add(GetIdx(L_1825, 0D), GetIdx(L_1825, 1D))) / 2D);
Call(mvPts_64, V.Undef, GetC(bc_1799, "S", ref _ic[420]), FnTup((V _arrowThis1838, int _argc1831, V p_1837, V _a1834, V _a1835, V _a1836, V[] _rest1832) => {
return new Tup(((V)((cx_1830 + ((ToNum(GetIdx(p_1837, 0D)) - cx_1830) * kx_1829)))), GetIdx(p_1837, 1D), Add(z0_1826, ((V)(((ToNum(GetIdx(p_1837, 2D)) - ToNum(z0_1826)) * kz_1828)))));
}, 1, "", true));
}
if (Truthy(st_1800)) {
V L_1839 = default;
double cx_1840 = 0;
double kx_1841 = 0;
L_1839 = GetC(st_1800, "L", ref _ic[421]);
cx_1840 = (ToNum(Add(GetIdx(L_1839, 0D), GetIdx(L_1839, 1D))) / 2D);
kx_1841 = (26.4 / Max(26.4, ((ToNum(GetIdx(L_1839, 1D)) - ToNum(GetIdx(L_1839, 0D))) / 2D)));
Call(mvPts_64, V.Undef, GetC(st_1800, "S", ref _ic[422]), FnTup((V _arrowThis1849, int _argc1842, V p_1848, V _a1845, V _a1846, V _a1847, V[] _rest1843) => {
return new Tup(((V)((cx_1840 + ((ToNum(GetIdx(p_1848, 0D)) - cx_1840) * kx_1841)))), GetIdx(p_1848, 1D), GetIdx(p_1848, 2D));
}, 1, "", true));
}
return default;
}, 2, "", true);
thrGlue_66 = Fn((V _arrowThis1858, int _argc1850, V o_1856, V P_1857, V _a1854, V _a1855, V[] _rest1851) => {
V B_1859 = default;
B_1859 = InvokeC(InvokeC(o_1856, "map", ref _ic[425], Fn((V _arrowThis1875, int _argc1868, V S_1874, V _a1871, V _a1872, V _a1873, V[] _rest1869) => {
return NewObj(2).Put("S", S_1874).Put("L", Call(bbS_38, V.Undef, S_1874)).V;
}, 1, "", true)), "filter", ref _ic[426], Fn((V _arrowThis1867, int _argc1860, V b_1866, V _a1863, V _a1864, V _a1865, V[] _rest1861) => {
return (!(Truthy(GetC(GetC(b_1866, "S", ref _ic[423]), "par", ref _ic[424]))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(B_1859, "filter", ref _ic[443], Fn((V _arrowThis1900, int _argc1893, V b_1899, V _a1896, V _a1897, V _a1898, V[] _rest1894) => {
return (((SEq(GetC(GetC(b_1899, "S", ref _ic[438]), "col", ref _ic[439]), CF_61) && GtN(GetIdx(GetC(b_1899, "L", ref _ic[440]), 2D), 65D)) && ((ToNum(GetIdx(GetC(b_1899, "L", ref _ic[441]), 1D)) - ToNum(GetIdx(GetC(b_1899, "L", ref _ic[442]), 0D))) < 26D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[444], Fn((V _arrowThis1883, int _argc1876, V w_1882, V _a1879, V _a1880, V _a1881, V[] _rest1877) => {
V r_1884 = default;
r_1884 = InvokeC(B_1859, "find", ref _ic[435], Fn((V _arrowThis1892, int _argc1885, V b_1891, V _a1888, V _a1889, V _a1890, V[] _rest1886) => {
return ((((!SEq(b_1891, w_1882) && SEq(GetC(GetC(b_1891, "S", ref _ic[427]), "col", ref _ic[428]), CF_61)) && (System.Math.Abs((ToNum(GetIdx(GetC(b_1891, "L", ref _ic[429]), 3D)) - ToNum(GetIdx(GetC(w_1882, "L", ref _ic[430]), 2D)))) < 1.5)) && (Sign(ToNum(Add(GetIdx(GetC(b_1891, "L", ref _ic[431]), 0D), GetIdx(GetC(b_1891, "L", ref _ic[432]), 1D)))) == Sign(ToNum(Add(GetIdx(GetC(w_1882, "L", ref _ic[433]), 0D), GetIdx(GetC(w_1882, "L", ref _ic[434]), 1D)))))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(r_1884)) {
Set(GetC(w_1882, "S", ref _ic[437]), "par", GetC(r_1884, "S", ref _ic[436]));
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
Set(N_21, "throne25", Fn((V _arrowThis1908, int _argc1901, V S_1907, V _a1904, V _a1905, V _a1906, V[] _rest1902) => {
V B_1909 = default;
V D_1910 = default;
double by_1911 = 0;
B_1909 = InvokeC(N_21, "rsofa", ref _ic[445], Object_assign(NewObj(0).V, S_1907, NewObj(2).Put("n", ((V)(1D))).Put("float", ((V)(1D))).V));
D_1910 = Object_assign(NewObj(0).V, B_1909);
by_1911 = 23D;
Set(D_1910, "build", Fn((V _arrowThis1919, int _argc1912, V P_1918, V _a1915, V _a1916, V _a1917, V[] _rest1913) => {
V o_1920 = default;
o_1920 = InvokeC(B_1909, "build", ref _ic[446], P_1918);
Call(thrFix_65, V.Undef, o_1920, P_1918);
Call(thrTex_62, V.Undef, o_1920, P_1918);
Call(thrGlue_66, V.Undef, o_1920, P_1918);
return o_1920;
return default;
}, 1, "", true));
Set(D_1910, "layers", InvokeC(Call(splitL_54, V.Undef, B_1909), "map", ref _ic[448], Fn((V _arrowThis1928, int _argc1921, V L_1927, V _a1924, V _a1925, V _a1926, V[] _rest1922) => {
return Object_assign(NewObj(0).V, L_1927, NewObj(1).Put("build", Fn((V _arrowThis1936, int _argc1929, V P_1935, V _a1932, V _a1933, V _a1934, V[] _rest1930) => {
V o_1937 = default;
o_1937 = InvokeC(L_1927, "build", ref _ic[447], P_1935);
Call(thrFix_65, V.Undef, o_1937, P_1935);
Call(thrTex_62, V.Undef, o_1937, P_1935);
Call(thrGlue_66, V.Undef, o_1937, P_1935);
return o_1937;
return default;
}, 1, "build", true)).V);
}, 1, "", true)));
Set(D_1910, "fx", Fn((V _arrowThis1945, int _argc1938, V c_1944, V _a1941, V _a1942, V _a1943, V[] _rest1939) => {
V A_1946 = default;
V G1_1947 = default;
V G2_1948 = default;
A_1946 = Call(padFx_53, V.Undef, c_1944, ((V)((ToNum(GetC(D_1910, "w", ref _ic[449])) * 0.55))), ((V)((ToNum(GetC(D_1910, "d", ref _ic[450])) * 0.42))), ((V)((by_1911 - 8D))), ((V)("th25")), ((V)("#5fe6ff")));
G1_1947 = Call(gyro_63, V.Undef, c_1944, ((V)((ToNum(GetC(D_1910, "w", ref _ic[451])) * 0.62))), ((V)((by_1911 + 22D))), ((V)(0D)), ((V)("#5fe6ff")), ((V)(2.2)), ((V)(0D)), ((V)(4D)));
G2_1948 = Call(gyro_63, V.Undef, c_1944, ((V)((ToNum(GetC(D_1910, "w", ref _ic[452])) * 0.54))), ((V)((by_1911 + 46D))), ((V)((-6D))), ((V)("#d5dde2")), ((V)(3.1)), ((V)(1D)), ((V)((-5D))));
return NewObj(5).Put("defs", GetC(A_1946, "defs", ref _ic[453])).Put("under", GetC(A_1946, "svg", ref _ic[454])).Put("back", Add(GetC(G1_1947, "back", ref _ic[455]), GetC(G2_1948, "back", ref _ic[456]))).Put("front", Add(GetC(G1_1947, "front", ref _ic[457]), GetC(G2_1948, "front", ref _ic[458]))).Put("bb", Call(mergeBB_55, V.Undef, Call(mergeBB_55, V.Undef, GetC(A_1946, "bb", ref _ic[459]), GetC(G1_1947, "bb", ref _ic[460])), GetC(G2_1948, "bb", ref _ic[461]))).V;
return default;
}, 1, "", true));
return D_1910;
return default;
}, 1, "", true));
grain_67 = Fn((V _arrowThis1961, int _argc1949, V D1_1955, V D2_1956, V F_1957, V R_1958, V[] _rest1950) => {
V G_1962 = default;
double best_1963 = 0;
double th_1964 = 0;
Tup dir_1965 = default;
Tup m_1966 = default;
V E_1967 = default;
double n_1968 = 0;
V sp_1959 = default;
V KN_1960 = default;
sp_1959 = (_argc1949 > 4 ? _rest1950[0] : V.Undef);
KN_1960 = (_argc1949 > 5 ? _rest1950[1] : V.Undef);
G_1962 = Call(fr2_39, V.Undef, F_1957);
best_1963 = 0D;
th_1964 = 0D;
InvokeC(GetC(G_1962, "P", ref _ic[465]), "forEach", ref _ic[466], Fn((V _arrowThis1977, int _argc1969, V p_1975, V i_1976, V _a1973, V _a1974, V[] _rest1970) => {
V q_1978 = default;
double L_1979 = 0;
q_1978 = GetIdx(GetC(G_1962, "P", ref _ic[462]), (ToNum(Add(i_1976, ((V)(1D)))) % ToNum(GetC(GetC(G_1962, "P", ref _ic[463]), "length", ref _ic[464]))));
L_1979 = Hypot((ToNum(GetIdx(q_1978, 0D)) - ToNum(GetIdx(p_1975, 0D))), (ToNum(GetIdx(q_1978, 1D)) - ToNum(GetIdx(p_1975, 1D))));
if ((L_1979 > best_1963)) {
best_1963 = L_1979;
th_1964 = FdLibm.Atan2((ToNum(GetIdx(q_1978, 1D)) - ToNum(GetIdx(p_1975, 1D))), (ToNum(GetIdx(q_1978, 0D)) - ToNum(GetIdx(p_1975, 0D))));
}
return default;
}, 2, "", true));
dir_1965 = new Tup(((V)(FdLibm.Cos(th_1964))), ((V)(FdLibm.Sin(th_1964))));
m_1966 = new Tup(((V)((-ToNum(dir_1965.Get(1))))), dir_1965.Get(0));
E_1967 = Call(ext2_44, V.Undef, GetC(G_1962, "P", ref _ic[467]));
n_1968 = Max(1D, System.Math.Floor(((2D * ToNum(E_1967)) / ToNum(sp_1959))));
Call(rep_29, V.Undef, ((V)(n_1968)), Fn((V _arrowThis1987, int _argc1980, V k_1986, V _a1983, V _a1984, V _a1985, V[] _rest1981) => {
double s_1988 = 0;
double ph_1989 = 0;
double amp_1990 = 0;
s_1988 = (((-ToNum(E_1967)) + (ToNum(Add(k_1986, ((V)(0.5)))) * ToNum(sp_1959))) + (((ToNum(Call(R_1958, V.Undef)) - 0.5) * ToNum(sp_1959)) * 0.5));
ph_1989 = (ToNum(Call(R_1958, V.Undef)) * 6D);
amp_1990 = (0.2 + (ToNum(Call(R_1958, V.Undef)) * 0.5));
Call(wavy_46, V.Undef, (NumTruthy((ToNum(k_1986) % 2D)) ? D2_1956 : D1_1955), F_1957, FnTup((V _arrowThis1998, int _argc1991, V t_1997, V _a1994, V _a1995, V _a1996, V[] _rest1992) => {
double u_1999 = 0;
double off_2000 = 0;
u_1999 = ((-ToNum(E_1967)) + ((2D * ToNum(E_1967)) * ToNum(t_1997)));
off_2000 = ((s_1988 + (amp_1990 * FdLibm.Sin(((u_1999 * 0.12) + ph_1989)))) + (0.25 * FdLibm.Sin(((u_1999 * 0.41) + (ph_1989 * 2D)))));
return new Tup(((V)(((ToNum(dir_1965.Get(0)) * u_1999) + (ToNum(m_1966.Get(0)) * off_2000)))), ((V)(((ToNum(dir_1965.Get(1)) * u_1999) + (ToNum(m_1966.Get(1)) * off_2000)))));
return default;
}, 1, "", true), ((V)(30D)), ((V)((0.28 * (0.7 + (ToNum(Call(R_1958, V.Undef)) * 0.6))))), ((V)(1D)));
return default;
}, 1, "", true));
if (Truthy(((KN_1960 is var _t2001 && !Truthy(_t2001) ? _t2001 : ((best_1963 > 20D) ? V.True : V.False)) is var _t2002 && !Truthy(_t2002) ? _t2002 : (LtN(Call(R_1958, V.Undef), 0.6) ? V.True : V.False)))) {
double u_2003 = 0;
double v_2004 = 0;
V c_2005 = default;
u_2003 = (((ToNum(Call(R_1958, V.Undef)) - 0.5) * best_1963) * 0.6);
v_2004 = ((ToNum(Call(R_1958, V.Undef)) - 0.5) * 2D);
c_2005 = InvokeC(G_1962, "at", ref _ic[468], ((V)(((ToNum(dir_1965.Get(0)) * u_2003) + (ToNum(m_1966.Get(0)) * v_2004)))), ((V)(((ToNum(dir_1965.Get(1)) * u_2003) + (ToNum(m_1966.Get(1)) * v_2004)))));
Call(spot_25, V.Undef, KN_1960, c_2005, GetC(G_1962, "n", ref _ic[469]), ((V)(1.3)), ((V)(0.7)), ((V)(th_1964)), ((V)(8D)));
}
return default;
}, 6, "", true);
chesWrap_68 = Fn((V _arrowThis2015, int _argc2006, V S_2012, V lf_2013, V bf_2014, V _a2011, V[] _rest2007) => {
V B_2016 = default;
V D_2017 = default;
B_2016 = InvokeC(N_21, "chester", ref _ic[470], S_2012);
D_2017 = Object_assign(NewObj(0).V, B_2016);
Set(D_2017, "layers", InvokeC(GetC(B_2016, "layers", ref _ic[472]), "map", ref _ic[473], Fn((V _arrowThis2026, int _argc2018, V L_2024, V i_2025, V _a2022, V _a2023, V[] _rest2019) => {
return Object_assign(NewObj(0).V, L_2024, NewObj(1).Put("build", Fn((V _arrowThis2034, int _argc2027, V P_2033, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
V o_2035 = default;
o_2035 = InvokeC(L_2024, "build", ref _ic[471], P_2033);
Call(lf_2013, V.Undef, o_2035, P_2033, i_2025);
return o_2035;
return default;
}, 1, "build", true)).V);
}, 2, "", true)));
Set(D_2017, "build", Fn((V _arrowThis2043, int _argc2036, V P_2042, V _a2039, V _a2040, V _a2041, V[] _rest2037) => {
V o_2044 = default;
o_2044 = InvokeC(B_2016, "build", ref _ic[474], P_2042);
Call(bf_2014, V.Undef, o_2044, P_2042);
return o_2044;
return default;
}, 1, "", true));
return D_2017;
return default;
}, 3, "", true);
F0of_69 = Fn((V _arrowThis2052, int _argc2045, V P_2051, V _a2048, V _a2049, V _a2050, V[] _rest2046) => {
return ((GetC(P_2051, "c", ref _ic[475]) is var _t2053 && !Truthy(_t2053) ? _t2053 : GetC(GetC(P_2051, "c", ref _ic[476]), "a", ref _ic[477])) is var _t2054 && Truthy(_t2054) ? _t2054 : GetC(P_2051, "a", ref _ic[478]));
}, 1, "", true);
leaTex_70 = Fn((V _arrowThis2064, int _argc2055, V o_2061, V P_2062, V li_2063, V _a2060, V[] _rest2056) => {
V on_2065 = default;
V R_2066 = default;
V F0_2067 = default;
V B_2068 = default;
on_2065 = Call(glue_27, V.Undef, o_2061);
R_2066 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("le25").V(li_2063).End())));
F0_2067 = Call(F0of_69, V.Undef, P_2062);
B_2068 = InvokeC(InvokeC(o_2061, "map", ref _ic[483], Fn((V _arrowThis2084, int _argc2077, V S_2083, V _a2080, V _a2081, V _a2082, V[] _rest2078) => {
return NewObj(2).Put("S", S_2083).Put("L", Call(bbS_38, V.Undef, S_2083)).V;
}, 1, "", true)), "filter", ref _ic[484], Fn((V _arrowThis2076, int _argc2069, V b_2075, V _a2072, V _a2073, V _a2074, V[] _rest2070) => {
return ((!(Truthy(GetC(GetC(b_2075, "S", ref _ic[479]), "par", ref _ic[480]))) && !(Truthy(GetC(GetC(b_2075, "S", ref _ic[481]), "emit", ref _ic[482])))) ? V.True : V.False);
}, 1, "", true));
InvokeC(B_2068, "forEach", ref _ic[529], Fn((V _arrowThis2095, int _argc2085, V _a2087, V _a2088, V _a2089, V _a2090, V[] _rest2086) => {
double w_2096 = 0;
double h_2097 = 0;
double d_2098 = 0;
V S_2092 = default;
V L_2094 = default;
if (_a2087.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2087));
{ V _t2091 = Get(_a2087, "S");
S_2092 = _t2091; }
{ V _t2093 = Get(_a2087, "L");
L_2094 = _t2093; }
w_2096 = (ToNum(GetIdx(L_2094, 1D)) - ToNum(GetIdx(L_2094, 0D)));
h_2097 = (ToNum(GetIdx(L_2094, 3D)) - ToNum(GetIdx(L_2094, 2D)));
d_2098 = (ToNum(GetIdx(L_2094, 5D)) - ToNum(GetIdx(L_2094, 4D)));
if (((((SEqN(li_2063, 2D) && ((ToNum(GetC(GetC(S_2092, "pts", ref _ic[485]), "length", ref _ic[486])) % 6D) == 0D)) && (w_2096 > 50D)) && (w_2096 < 60D)) && (d_2098 > 60D))) {
V PA_2099 = default;
V CRD_2100 = default;
V FL_2101 = default;
V WL_2102 = default;
V ST_2103 = default;
PA_2099 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2092, "col", ref _ic[487]), ((V)("#ffe2b8")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.28))).V);
CRD_2100 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2092, "col", ref _ic[488]), ((V)(0.84))), NewObj(1).Put("op", ((V)(0.3))).V);
FL_2101 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2092, "col", ref _ic[489]), ((V)(0.75))), NewObj(1).Put("op", ((V)(0.35))).V);
WL_2102 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2092, "col", ref _ic[490]), ((V)(0.55))), NewObj(1).Put("op", ((V)(0.85))).V);
ST_2103 = Call(dec_24, V.Undef, ((V)("#f2e2c0")), NewObj(1).Put("op", ((V)(0.75))).V);
InvokeC(Call(caps_50, V.Undef, S_2092, ((V)(2D))), "forEach", ref _ic[495], Fn((V _arrowThis2111, int _argc2104, V F_2110, V _a2107, V _a2108, V _a2109, V[] _rest2105) => {
V G_2112 = default;
G_2112 = Call(fr2_39, V.Undef, F_2110);
Call(spot_25, V.Undef, PA_2099, InvokeC(G_2112, "at", ref _ic[491], ((V)(0D)), ((V)((-2D)))), GetC(G_2112, "n", ref _ic[492]), ((V)(11D)), ((V)(13D)), ((V)(0.2)), ((V)(14D)));
Call(spot_25, V.Undef, PA_2099, InvokeC(G_2112, "at", ref _ic[493], ((V)(0D)), ((V)((-2D)))), GetC(G_2112, "n", ref _ic[494]), ((V)(6D)), ((V)(8D)), ((V)(0.2)), ((V)(10D)));
Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis2119, int _argc2113, V _a2115, V _a2116, V _a2117, V _a2118, V[] _rest2114) => {
double a_2120 = 0;
double b_2121 = 0;
double th_2122 = 0;
double l_2123 = 0;
a_2120 = ((ToNum(Call(R_2066, V.Undef)) - 0.5) * 30D);
b_2121 = ((ToNum(Call(R_2066, V.Undef)) - 0.5) * 36D);
th_2122 = (ToNum(Call(R_2066, V.Undef)) * PI_22);
l_2123 = (3D + (ToNum(Call(R_2066, V.Undef)) * 5D));
Call(wavy_46, V.Undef, CRD_2100, F_2110, FnTup((V _arrowThis2131, int _argc2124, V t_2130, V _a2127, V _a2128, V _a2129, V[] _rest2125) => {
return new Tup(((V)(((a_2120 + ((FdLibm.Cos(th_2122) * l_2123) * (ToNum(t_2130) - 0.5))) + (FdLibm.Sin((ToNum(t_2130) * PI_22)) * 1.2)))), ((V)((b_2121 + ((FdLibm.Sin(th_2122) * l_2123) * (ToNum(t_2130) - 0.5))))));
}, 1, "", true), ((V)(10D)), ((V)(0.7)), ((V)(1D)));
return default;
}, 0, "", true));
Call(dots_48, V.Undef, FL_2101, F_2110, ((V)(2.6)), ((V)(0.22)), NewObj(3).Put("sh", ((V)(0.85))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_2092, ((V)(3D))), "forEach", ref _ic[501], Fn((V _arrowThis2139, int _argc2132, V F_2138, V _a2135, V _a2136, V _a2137, V[] _rest2133) => {
if (GtN(GetIdx(GetC(F_2138, "n", ref _ic[496]), 2D), 0.7)) {
Call(wavy_46, V.Undef, PA_2099, F_2138, FnTup((V _arrowThis2148, int _argc2140, V t_2146, V G_2147, V _a2144, V _a2145, V[] _rest2141) => {
V xs_2149 = default;
V ys_2150 = default;
double W_2151 = 0;
double H_2152 = 0;
xs_2149 = InvokeC(GetC(G_2147, "P", ref _ic[497]), "map", ref _ic[498], Fn((V _arrowThis2160, int _argc2153, V q_2159, V _a2156, V _a2157, V _a2158, V[] _rest2154) => {
return GetIdx(q_2159, 0D);
}, 1, "", true));
ys_2150 = InvokeC(GetC(G_2147, "P", ref _ic[499]), "map", ref _ic[500], Fn((V _arrowThis2168, int _argc2161, V q_2167, V _a2164, V _a2165, V _a2166, V[] _rest2162) => {
return GetIdx(q_2167, 1D);
}, 1, "", true));
W_2151 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_2149).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_2149).V)));
H_2152 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_2150).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_2150).V)));
return new Tup(((V)((((-W_2151) / 2D) + (W_2151 * ToNum(t_2146))))), ((V)((H_2152 * 0.3))));
return default;
}, 2, "", true), ((V)(16D)), ((V)(2.4)), ((V)(1D)));
}
return default;
}, 1, "", true));
Call(ringL_49, V.Undef, WL_2102, S_2092, ((V)(4D)), ((V)(6D)), ((V)(0.7)), ((V)(0.6)));
{
double n_2169 = 0;
V RG_2170 = default;
V c_2171 = default;
n_2169 = (ToNum(GetC(GetC(S_2092, "pts", ref _ic[502]), "length", ref _ic[503])) / 6D);
RG_2170 = InvokeC(GetC(S_2092, "pts", ref _ic[504]), "slice", ref _ic[505], ((V)((3D * n_2169))), ((V)((4D * n_2169))));
c_2171 = InvokeC(RG_2170, "reduce", ref _ic[507], FnTup((V _arrowThis2180, int _argc2172, V a_2178, V p_2179, V _a2176, V _a2177, V[] _rest2173) => {
return CallT(add_30, V.Undef, a_2178, Call(mul_32, V.Undef, p_2179, ((V)((1D / ToNum(GetC(RG_2170, "length", ref _ic[506])))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
{
double i_2181 = 0;
i_2181 = 0D;
while (true) {
if (!((i_2181 < n_2169))) break;
V p_2183 = default;
V q_2184 = default;
V nn_2185 = default;
p_2183 = GetIdx(RG_2170, i_2181);
q_2184 = GetIdx(RG_2170, ((i_2181 + 1D) % n_2169));
nn_2185 = Call(nz_35, V.Undef, Call(sub_31, V.Undef, p_2183, c_2171));
InvokeC(ST_2103, "line", ref _ic[508], Arr(Call(add_30, V.Undef, p_2183, Call(mul_32, V.Undef, nn_2185, ((V)(0.15)))), Call(add_30, V.Undef, q_2184, Call(mul_32, V.Undef, nn_2185, ((V)(0.15))))), nn_2185, ((V)(0.22)));
i_2181 = (i_2181 + 2D);
}
}
}
Call(on_2065, V.Undef, S_2092, Arr(PA_2099, FL_2101, CRD_2100, WL_2102, ST_2103));
return default;
}
if (((SEqN(li_2063, 2D) && (System.Math.Abs((w_2096 - 24D)) < 3D)) && (System.Math.Abs((h_2097 - 24D)) < 3D))) {
V T1_2186 = default;
V T2_2187 = default;
V T3_2188 = default;
V ED_2189 = default;
Set(S_2092, "col", ((V)("#8e2f2a")));
Set(S_2092, "mat", ((V)("fab")));
T1_2186 = Call(dec_24, V.Undef, ((V)("#2f4a36")), NewObj(1).Put("op", ((V)(0.7))).V);
T2_2187 = Call(dec_24, V.Undef, ((V)("#1d2a22")), NewObj(1).Put("op", ((V)(0.6))).V);
T3_2188 = Call(dec_24, V.Undef, ((V)("#f2c94a")), NewObj(1).Put("op", ((V)(0.7))).V);
ED_2189 = Call(dec_24, V.Undef, ((V)("#5a1c18")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(InvokeC(GetC(S_2092, "faces", ref _ic[511]), "filter", ref _ic[512], Fn((V _arrowThis2205, int _argc2198, V F_2204, V _a2201, V _a2202, V _a2203, V[] _rest2199) => {
return ((System.Math.Abs(ToNum(GetIdx(GetC(F_2204, "n", ref _ic[510]), 2D))) > 0.35) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[513], Fn((V _arrowThis2197, int _argc2190, V F_2196, V _a2193, V _a2194, V _a2195, V[] _rest2191) => {
Call(hatch_45, V.Undef, T1_2186, F_2196, ((V)(0D)), ((V)(4.2)), ((V)(1.1)), NewObj(1).Put("sh", ((V)(0.86))).V);
Call(hatch_45, V.Undef, T1_2186, F_2196, ((V)((PI_22 / 2D))), ((V)(4.2)), ((V)(1.1)), NewObj(1).Put("sh", ((V)(0.86))).V);
Call(hatch_45, V.Undef, T2_2187, F_2196, ((V)(0D)), ((V)(4.2)), ((V)(0.45)), NewObj(2).Put("sh", ((V)(0.86))).Put("ph", ((V)(2.1))).V);
Call(hatch_45, V.Undef, T2_2187, F_2196, ((V)((PI_22 / 2D))), ((V)(4.2)), ((V)(0.45)), NewObj(2).Put("sh", ((V)(0.86))).Put("ph", ((V)(2.1))).V);
Call(hatch_45, V.Undef, T3_2188, F_2196, ((V)(0D)), ((V)(8.4)), ((V)(0.18)), NewObj(2).Put("sh", ((V)(0.86))).Put("ph", ((V)(1D))).V);
Call(hatch_45, V.Undef, T3_2188, F_2196, ((V)((PI_22 / 2D))), ((V)(8.4)), ((V)(0.18)), NewObj(2).Put("sh", ((V)(0.86))).Put("ph", ((V)(1D))).V);
if (Truthy(GetC(F_2196, "cap", ref _ic[509]))) {
Call(outline_47, V.Undef, ED_2189, F_2196, ((V)(0.92)), ((V)(0.4)));
}
return default;
}, 1, "", true));
Call(on_2065, V.Undef, S_2092, Arr(T1_2186, T2_2187, T3_2188, ED_2189));
return default;
}
if (SEq(GetC(S_2092, "col", ref _ic[514]), F0_2067)) {
V PA_2206 = default;
V FL_2207 = default;
double any_2208 = 0;
PA_2206 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2092, "col", ref _ic[515]), ((V)("#ffe2b8")), ((V)(0.32))), NewObj(1).Put("op", ((V)(0.3))).V);
FL_2207 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2092, "col", ref _ic[516]), ((V)(0.72))), NewObj(1).Put("op", ((V)(0.3))).V);
any_2208 = 0D;
InvokeC(Call(sides_51, V.Undef, S_2092, ((V)(5D))), "forEach", ref _ic[524], Fn((V _arrowThis2216, int _argc2209, V F_2215, V _a2212, V _a2213, V _a2214, V[] _rest2210) => {
if ((GtN(GetIdx(GetC(F_2215, "n", ref _ic[517]), 1D), 0.55) && GtN(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_2215, "q", ref _ic[518]), 3D), GetIdx(GetC(F_2215, "q", ref _ic[519]), 0D))).V), 30D))) {
Call(wavy_46, V.Undef, PA_2206, F_2215, FnTup((V _arrowThis2225, int _argc2217, V t_2223, V G_2224, V _a2221, V _a2222, V[] _rest2218) => {
V ys_2226 = default;
V xs_2227 = default;
double H_2228 = 0;
double W_2229 = 0;
ys_2226 = InvokeC(GetC(G_2224, "P", ref _ic[520]), "map", ref _ic[521], Fn((V _arrowThis2237, int _argc2230, V q_2236, V _a2233, V _a2234, V _a2235, V[] _rest2231) => {
return GetIdx(q_2236, 1D);
}, 1, "", true));
xs_2227 = InvokeC(GetC(G_2224, "P", ref _ic[522]), "map", ref _ic[523], Fn((V _arrowThis2245, int _argc2238, V q_2244, V _a2241, V _a2242, V _a2243, V[] _rest2239) => {
return GetIdx(q_2244, 0D);
}, 1, "", true));
H_2228 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_2226).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_2226).V)));
W_2229 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_2227).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_2227).V)));
return ((W_2229 > H_2228) ? new Tup(((V)((((-W_2229) / 2D) + (W_2229 * ToNum(t_2223))))), ((V)(((FdLibm.Sin((ToNum(t_2223) * 9D)) * H_2228) * 0.12)))) : new Tup(((V)(((FdLibm.Sin((ToNum(t_2223) * 9D)) * W_2229) * 0.12))), ((V)((((-H_2228) / 2D) + (H_2228 * ToNum(t_2223)))))));
return default;
}, 2, "", true), ((V)(20D)), ((V)(2.6)), ((V)(1D)));
any_2208 = 1D;
}
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_2092, ((V)(8D))), "forEach", ref _ic[528], Fn((V _arrowThis2253, int _argc2246, V F_2252, V _a2249, V _a2250, V _a2251, V[] _rest2247) => {
if (((System.Math.Abs(ToNum(GetIdx(GetC(F_2252, "n", ref _ic[525]), 1D))) < 0.5) && GtN(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_2252, "q", ref _ic[526]), 1D), GetIdx(GetC(F_2252, "q", ref _ic[527]), 0D))).V), 10D))) {
Call(dots_48, V.Undef, FL_2207, F_2252, ((V)(3.4)), ((V)(0.24)), NewObj(3).Put("sh", ((V)(0.9))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
any_2208 = 1D;
}
return default;
}, 1, "", true));
if (NumTruthy(any_2208)) {
Call(on_2065, V.Undef, S_2092, Arr(PA_2206, FL_2207));
}
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
leaBase_71 = Fn((V _arrowThis2262, int _argc2254, V o_2260, V P_2261, V _a2258, V _a2259, V[] _rest2255) => {
V on_2263 = default;
V R_2264 = default;
V B_2265 = default;
on_2263 = Call(glue_27, V.Undef, o_2260);
R_2264 = Call(R0_28, V.Undef, ((V)("lb25")));
B_2265 = InvokeC(InvokeC(o_2260, "map", ref _ic[532], Fn((V _arrowThis2281, int _argc2274, V S_2280, V _a2277, V _a2278, V _a2279, V[] _rest2275) => {
return NewObj(2).Put("S", S_2280).Put("L", Call(bbS_38, V.Undef, S_2280)).V;
}, 1, "", true)), "filter", ref _ic[533], Fn((V _arrowThis2273, int _argc2266, V b_2272, V _a2269, V _a2270, V _a2271, V[] _rest2267) => {
return (!(Truthy(GetC(GetC(b_2272, "S", ref _ic[530]), "par", ref _ic[531]))) ? V.True : V.False);
}, 1, "", true));
InvokeC(B_2265, "forEach", ref _ic[538], Fn((V _arrowThis2292, int _argc2282, V _a2284, V _a2285, V _a2286, V _a2287, V[] _rest2283) => {
V S_2289 = default;
V L_2291 = default;
if (_a2284.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2284));
{ V _t2288 = Get(_a2284, "S");
S_2289 = _t2288; }
{ V _t2290 = Get(_a2284, "L");
L_2291 = _t2290; }
if (((LtN(GetIdx(L_2291, 3D), 9D) && ((ToNum(GetIdx(L_2291, 1D)) - ToNum(GetIdx(L_2291, 0D))) < 10D)) && GtN(GetC(GetC(S_2289, "pts", ref _ic[534]), "length", ref _ic[535]), 20D))) {
double cx_2293 = 0;
double cz_2294 = 0;
V RN_2295 = default;
V HL_2296 = default;
double yc_2297 = 0;
double r_2298 = 0;
cx_2293 = (ToNum(Add(GetIdx(L_2291, 0D), GetIdx(L_2291, 1D))) / 2D);
cz_2294 = (ToNum(Add(GetIdx(L_2291, 4D), GetIdx(L_2291, 5D))) / 2D);
RN_2295 = Call(dec_24, V.Undef, ((V)("#1f140b")), NewObj(1).Put("op", ((V)(0.6))).V);
HL_2296 = Call(dec_24, V.Undef, ((V)("#c48a5a")), NewObj(1).Put("op", ((V)(0.5))).V);
yc_2297 = (ToNum(Add(GetIdx(L_2291, 2D), GetIdx(L_2291, 3D))) / 2D);
r_2298 = ((ToNum(GetIdx(L_2291, 1D)) - ToNum(GetIdx(L_2291, 0D))) / 2D);
if ((r_2298 > 3D)) {
InvokeC(Arr(Arr(((V)(yc_2297)), ((V)((r_2298 + 0.04))), RN_2295, ((V)(0.45))), Arr(((V)((yc_2297 + (r_2298 * 0.5)))), ((V)((r_2298 * 0.88))), HL_2296, ((V)(0.3)))), "forEach", ref _ic[537], Fn((V _arrowThis2314, int _argc2299, V _a2301, V _a2302, V _a2303, V _a2304, V[] _rest2300) => {
V y_2307 = default;
V rr_2309 = default;
V Dd_2311 = default;
V w_2313 = default;
{ V _t2305 = ListOf(_a2301);
{ V _t2306 = GetIdx(_t2305, 0D);
y_2307 = _t2306; }
{ V _t2308 = GetIdx(_t2305, 1D);
rr_2309 = _t2308; }
{ V _t2310 = GetIdx(_t2305, 2D);
Dd_2311 = _t2310; }
{ V _t2312 = GetIdx(_t2305, 3D);
w_2313 = _t2312; }
}
return InvokeC(Dd_2311, "line", ref _ic[536], Call(rep_29, V.Undef, ((V)(29D)), FnTup((V _arrowThis2322, int _argc2315, V i_2321, V _a2318, V _a2319, V _a2320, V[] _rest2316) => {
double a_2323 = 0;
a_2323 = (((ToNum(i_2321) / 28D) * 2D) * PI_22);
return new Tup(((V)((cx_2293 + (FdLibm.Cos(a_2323) * ToNum(rr_2309))))), y_2307, ((V)((cz_2294 + (FdLibm.Sin(a_2323) * ToNum(rr_2309))))));
return default;
}, 1, "", true)), Call(rep_29, V.Undef, ((V)(29D)), FnTup((V _arrowThis2331, int _argc2324, V i_2330, V _a2327, V _a2328, V _a2329, V[] _rest2325) => {
double a_2332 = 0;
a_2332 = (((ToNum(i_2330) / 28D) * 2D) * PI_22);
return new Tup(((V)(FdLibm.Cos(a_2332))), ((V)(0D)), ((V)(FdLibm.Sin(a_2332))));
return default;
}, 1, "", true)), w_2313);
}, 1, "", true));
Call(on_2263, V.Undef, S_2289, Arr(RN_2295, HL_2296));
}
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
Set(N_21, "chester25L", Fn((V _arrowThis2340, int _argc2333, V S_2339, V _a2336, V _a2337, V _a2338, V[] _rest2334) => {
return Call(chesWrap_68, V.Undef, S_2339, leaTex_70, leaBase_71);
}, 1, "", true));
bouTex_72 = Fn((V _arrowThis2350, int _argc2341, V o_2347, V P_2348, V li_2349, V _a2346, V[] _rest2342) => {
V on_2351 = default;
V R_2352 = default;
V F0_2353 = default;
V B_2354 = default;
V loops_2355 = default;
on_2351 = Call(glue_27, V.Undef, o_2347);
R_2352 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("bo25").V(li_2349).End())));
F0_2353 = Call(F0of_69, V.Undef, P_2348);
B_2354 = InvokeC(InvokeC(o_2347, "map", ref _ic[543], Fn((V _arrowThis2371, int _argc2364, V S_2370, V _a2367, V _a2368, V _a2369, V[] _rest2365) => {
return NewObj(2).Put("S", S_2370).Put("L", Call(bbS_38, V.Undef, S_2370)).V;
}, 1, "", true)), "filter", ref _ic[544], Fn((V _arrowThis2363, int _argc2356, V b_2362, V _a2359, V _a2360, V _a2361, V[] _rest2357) => {
return ((!(Truthy(GetC(GetC(b_2362, "S", ref _ic[539]), "par", ref _ic[540]))) && !(Truthy(GetC(GetC(b_2362, "S", ref _ic[541]), "emit", ref _ic[542])))) ? V.True : V.False);
}, 1, "", true));
loops_2355 = FnTup((V _arrowThis2381, int _argc2372, V S_2378, V F_2379, V sp_2380, V _a2377, V[] _rest2373) => {
V D1_2382 = default;
V D2_2383 = default;
V G_2384 = default;
D1_2382 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2378, "col", ref _ic[545]), ((V)("#ffffff")), ((V)(0.55))), NewObj(1).Put("op", ((V)(0.55))).V);
D2_2383 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2378, "col", ref _ic[546]), ((V)(0.86))), NewObj(1).Put("op", ((V)(0.45))).V);
Call(dots_48, V.Undef, D1_2382, F_2379, sp_2380, ((V)(0.55)), NewObj(3).Put("sh", ((V)(0.92))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
G_2384 = Call(fr2_39, V.Undef, F_2379);
Call(rep_29, V.Undef, ((V)(Round((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2384, "P", ref _ic[547])))) / ((ToNum(sp_2380) * ToNum(sp_2380)) * 2.2))))), Fn((V _arrowThis2391, int _argc2385, V _a2387, V _a2388, V _a2389, V _a2390, V[] _rest2386) => {
V P2_2392 = default;
V E_2393 = default;
V q_2394 = default;
P2_2392 = Call(shrinkP_41, V.Undef, GetC(G_2384, "P", ref _ic[548]), ((V)(0.9)));
E_2393 = Call(ext2_44, V.Undef, P2_2392);
q_2394 = Arr(((V)((((ToNum(Call(R_2352, V.Undef)) - 0.5) * 2D) * ToNum(E_2393)))), ((V)((((ToNum(Call(R_2352, V.Undef)) - 0.5) * 2D) * ToNum(E_2393)))));
if (Truthy(Call(inP_43, V.Undef, P2_2392, q_2394))) {
Call(spot_25, V.Undef, D2_2383, InvokeC(G_2384, "at", ref _ic[549], GetIdx(q_2394, 0D), GetIdx(q_2394, 1D)), GetC(G_2384, "n", ref _ic[550]), ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(5D)));
}
return default;
}, 0, "", true));
return new Tup(D1_2382, D2_2383);
return default;
}, 3, "", true);
InvokeC(B_2354, "forEach", ref _ic[571], Fn((V _arrowThis2405, int _argc2395, V _a2397, V _a2398, V _a2399, V _a2400, V[] _rest2396) => {
double w_2406 = 0;
double h_2407 = 0;
double d_2408 = 0;
V S_2402 = default;
V L_2404 = default;
if (_a2397.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2397));
{ V _t2401 = Get(_a2397, "S");
S_2402 = _t2401; }
{ V _t2403 = Get(_a2397, "L");
L_2404 = _t2403; }
w_2406 = (ToNum(GetIdx(L_2404, 1D)) - ToNum(GetIdx(L_2404, 0D)));
h_2407 = (ToNum(GetIdx(L_2404, 3D)) - ToNum(GetIdx(L_2404, 2D)));
d_2408 = (ToNum(GetIdx(L_2404, 5D)) - ToNum(GetIdx(L_2404, 4D)));
if (((((SEqN(li_2349, 2D) && ((ToNum(GetC(GetC(S_2402, "pts", ref _ic[551]), "length", ref _ic[552])) % 6D) == 0D)) && (w_2406 > 50D)) && (w_2406 < 60D)) && (d_2408 > 60D))) {
V Ls_2409 = default;
V WL_2410 = default;
Ls_2409 = Arr();
InvokeC(Call(caps_50, V.Undef, S_2402, ((V)(2D))), "forEach", ref _ic[553], Fn((V _arrowThis2418, int _argc2411, V F_2417, V _a2414, V _a2415, V _a2416, V[] _rest2412) => {
return InvokeSpread(Ls_2409, "push", new ArrBuilder().Spread(Call(loops_2355, V.Undef, S_2402, F_2417, ((V)(2.6)))).V);
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_2402, ((V)(3D))), "forEach", ref _ic[557], Fn((V _arrowThis2426, int _argc2419, V F_2425, V _a2422, V _a2423, V _a2424, V[] _rest2420) => {
if ((GtN(GetIdx(GetC(F_2425, "n", ref _ic[554]), 2D), 0.7) && GtN(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_2425, "q", ref _ic[555]), 1D), GetIdx(GetC(F_2425, "q", ref _ic[556]), 0D))).V), 10D))) {
InvokeSpread(Ls_2409, "push", new ArrBuilder().Spread(Call(loops_2355, V.Undef, S_2402, F_2425, ((V)(2.6)))).V);
}
return default;
}, 1, "", true));
WL_2410 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2402, "col", ref _ic[558]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.6))).V);
Call(ringL_49, V.Undef, WL_2410, S_2402, ((V)(4D)), ((V)(6D)), ((V)(0.6)), ((V)(0.6)));
Call(on_2351, V.Undef, S_2402, InvokeC(Ls_2409, "concat", ref _ic[559], Arr(WL_2410)));
return default;
}
if (((SEqN(li_2349, 2D) && (System.Math.Abs((w_2406 - 24D)) < 3D)) && (System.Math.Abs((h_2407 - 24D)) < 3D))) {
V D1_2427 = default;
V D2_2428 = default;
V PG_2429 = default;
{ Tup _t2430 = new Tup(Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2402, "col", ref _ic[560]), ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("op", ((V)(0.3))).V), Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2402, "col", ref _ic[561]), ((V)(0.82))), NewObj(1).Put("op", ((V)(0.25))).V)).Listed();
D1_2427 = _t2430.Get(0);
D2_2428 = _t2430.Get(1);
}
PG_2429 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2402, "col", ref _ic[562]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(Call(caps_50, V.Undef, S_2402, ((V)(2D))), "forEach", ref _ic[563], Fn((V _arrowThis2438, int _argc2431, V F_2437, V _a2434, V _a2435, V _a2436, V[] _rest2432) => {
Call(velvet_58, V.Undef, D1_2427, D2_2428, F_2437, R_2352, ((V)(3D)));
Call(outline_47, V.Undef, PG_2429, F_2437, ((V)(0.94)), ((V)(0.55)));
return default;
}, 1, "", true));
Call(on_2351, V.Undef, S_2402, Arr(D1_2427, D2_2428, PG_2429));
return default;
}
if (SEq(GetC(S_2402, "col", ref _ic[564]), F0_2353)) {
V Ls_2439 = default;
Ls_2439 = Arr();
InvokeC(GetC(S_2402, "faces", ref _ic[568]), "forEach", ref _ic[569], Fn((V _arrowThis2447, int _argc2440, V F_2446, V _a2443, V _a2444, V _a2445, V[] _rest2441) => {
V G_2448 = default;
G_2448 = Call(fr2_39, V.Undef, F_2446);
if ((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2448, "P", ref _ic[565])))) < 60D)) {
return default;
}
if ((GtN(GetIdx(GetC(F_2446, "n", ref _ic[566]), 1D), 0.4) || ((System.Math.Abs(ToNum(GetIdx(GetC(F_2446, "n", ref _ic[567]), 1D))) < 0.5) && (SEqN(li_2349, 1D) || SEqN(li_2349, 3D))))) {
InvokeSpread(Ls_2439, "push", new ArrBuilder().Spread(Call(loops_2355, V.Undef, S_2402, F_2446, ((V)(3D)))).V);
}
return default;
}, 1, "", true));
if (Truthy(GetC(Ls_2439, "length", ref _ic[570]))) {
Call(on_2351, V.Undef, S_2402, Ls_2439);
}
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
bouBase_73 = Fn((V _arrowThis2457, int _argc2449, V o_2455, V P_2456, V _a2453, V _a2454, V[] _rest2450) => {
V on_2458 = default;
V R_2459 = default;
V B_2460 = default;
V pl_2461 = default;
V br_2462 = default;
on_2458 = Call(glue_27, V.Undef, o_2455);
R_2459 = Call(R0_28, V.Undef, ((V)("bb25")));
B_2460 = InvokeC(InvokeC(o_2455, "map", ref _ic[574], Fn((V _arrowThis2478, int _argc2471, V S_2477, V _a2474, V _a2475, V _a2476, V[] _rest2472) => {
return NewObj(2).Put("S", S_2477).Put("L", Call(bbS_38, V.Undef, S_2477)).V;
}, 1, "", true)), "filter", ref _ic[575], Fn((V _arrowThis2470, int _argc2463, V b_2469, V _a2466, V _a2467, V _a2468, V[] _rest2464) => {
return (!(Truthy(GetC(GetC(b_2469, "S", ref _ic[572]), "par", ref _ic[573]))) ? V.True : V.False);
}, 1, "", true));
pl_2461 = InvokeC(B_2460, "find", ref _ic[580], Fn((V _arrowThis2486, int _argc2479, V b_2485, V _a2482, V _a2483, V _a2484, V[] _rest2480) => {
return (((LtN(GetIdx(GetC(b_2485, "L", ref _ic[576]), 2D), 0.5) && ((ToNum(GetIdx(GetC(b_2485, "L", ref _ic[577]), 1D)) - ToNum(GetIdx(GetC(b_2485, "L", ref _ic[578]), 0D))) > 150D)) && LtN(GetIdx(GetC(b_2485, "L", ref _ic[579]), 3D), 12D)) ? V.True : V.False);
}, 1, "", true));
br_2462 = InvokeC(B_2460, "find", ref _ic[585], Fn((V _arrowThis2494, int _argc2487, V b_2493, V _a2490, V _a2491, V _a2492, V[] _rest2488) => {
return ((SEq(GetC(GetC(b_2493, "S", ref _ic[581]), "col", ref _ic[582]), GOLD_23) && ((ToNum(GetIdx(GetC(b_2493, "L", ref _ic[583]), 1D)) - ToNum(GetIdx(GetC(b_2493, "L", ref _ic[584]), 0D))) > 150D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(pl_2461)) {
V VG_2495 = default;
V VL_2496 = default;
V VY_2497 = default;
VG_2495 = Call(dec_24, V.Undef, ((V)("#9a958e")), NewObj(1).Put("op", ((V)(0.42))).V);
VL_2496 = Call(dec_24, V.Undef, ((V)("#b8b2aa")), NewObj(1).Put("op", ((V)(0.3))).V);
VY_2497 = Call(dec_24, V.Undef, ((V)("#c9a35a")), NewObj(1).Put("op", ((V)(0.55))).V);
InvokeC(GetC(GetC(pl_2461, "S", ref _ic[590]), "faces", ref _ic[591]), "forEach", ref _ic[592], Fn((V _arrowThis2505, int _argc2498, V F_2504, V _a2501, V _a2502, V _a2503, V[] _rest2499) => {
V G_2506 = default;
V E_2507 = default;
V up_2508 = default;
if (LtN(GetIdx(GetC(F_2504, "n", ref _ic[586]), 1D), (-0.5))) {
return default;
}
G_2506 = Call(fr2_39, V.Undef, F_2504);
if ((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2506, "P", ref _ic[587])))) < 20D)) {
return default;
}
E_2507 = Call(ext2_44, V.Undef, GetC(G_2506, "P", ref _ic[588]));
up_2508 = (GtN(GetIdx(GetC(F_2504, "n", ref _ic[589]), 1D), 0.5) ? V.True : V.False);
Call(rep_29, V.Undef, ((V)((Truthy(up_2508) ? 3D : Max(2D, Round((ToNum(E_2507) / 22D)))))), Fn((V _arrowThis2516, int _argc2509, V k_2515, V _a2512, V _a2513, V _a2514, V[] _rest2510) => {
double ph_2517 = 0;
double s_2518 = 0;
double th_2519 = 0;
V Dd_2520 = default;
ph_2517 = (ToNum(Call(R_2459, V.Undef)) * 6D);
s_2518 = ((ToNum(Call(R_2459, V.Undef)) - 0.5) * (Truthy(up_2508) ? (1.6 * ToNum(E_2507)) : 6D));
th_2519 = ((ToNum(Call(R_2459, V.Undef)) - 0.5) * 0.9);
Dd_2520 = (((ToNum(k_2515) % 3D) == 2D) ? VY_2497 : (NumTruthy((ToNum(k_2515) % 2D)) ? VL_2496 : VG_2495));
Call(wavy_46, V.Undef, Dd_2520, F_2504, FnTup((V _arrowThis2528, int _argc2521, V t_2527, V _a2524, V _a2525, V _a2526, V[] _rest2522) => {
double u_2529 = 0;
u_2529 = ((-ToNum(E_2507)) + ((2D * ToNum(E_2507)) * ToNum(t_2527)));
return new Tup(((V)(((u_2529 * FdLibm.Cos(th_2519)) - ((s_2518 + (FdLibm.Sin(((u_2529 * 0.15) + ph_2517)) * 1.6)) * FdLibm.Sin(th_2519))))), ((V)(((u_2529 * FdLibm.Sin(th_2519)) + ((s_2518 + (FdLibm.Sin(((u_2529 * 0.15) + ph_2517)) * 1.6)) * FdLibm.Cos(th_2519))))));
return default;
}, 1, "", true), ((V)(36D)), ((V)((SEq(Dd_2520, VY_2497) ? 0.45 : (0.35 + (ToNum(Call(R_2459, V.Undef)) * 0.3))))), ((V)(1D)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_2458, V.Undef, GetC(pl_2461, "S", ref _ic[593]), Arr(VL_2496, VG_2495, VY_2497));
}
if (Truthy(br_2462)) {
V BL_2530 = default;
V BD_2531 = default;
BL_2530 = Call(dec_24, V.Undef, ((V)("#fff1c0")), NewObj(1).Put("op", ((V)(0.3))).V);
BD_2531 = Call(dec_24, V.Undef, ((V)("#9a7424")), NewObj(1).Put("op", ((V)(0.25))).V);
InvokeC(Call(sides_51, V.Undef, GetC(br_2462, "S", ref _ic[595]), ((V)(1D))), "forEach", ref _ic[596], Fn((V _arrowThis2539, int _argc2532, V F_2538, V _a2535, V _a2536, V _a2537, V[] _rest2533) => {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_2538, "n", ref _ic[594]), 1D))) < 0.5)) {
Call(hatch_45, V.Undef, Arr(BL_2530, BD_2531), F_2538, ((V)(0D)), ((V)(0.7)), ((V)(0.16)), NewObj(1).Put("sh", ((V)(0.98))).V);
}
return default;
}, 1, "", true));
Call(on_2458, V.Undef, GetC(br_2462, "S", ref _ic[597]), Arr(BL_2530, BD_2531));
}
return default;
}, 2, "", true);
Set(N_21, "chester25B", Fn((V _arrowThis2547, int _argc2540, V S_2546, V _a2543, V _a2544, V _a2545, V[] _rest2541) => {
return Call(chesWrap_68, V.Undef, S_2546, bouTex_72, bouBase_73);
}, 1, "", true));
shearTex_74 = Fn((V _arrowThis2557, int _argc2548, V o_2554, V P_2555, V li_2556, V _a2553, V[] _rest2549) => {
V on_2558 = default;
V R_2559 = default;
V WAL_2560 = default;
V SHE_2561 = default;
V B_2562 = default;
on_2558 = Call(glue_27, V.Undef, o_2554);
R_2559 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("sh25").V(li_2556).End())));
WAL_2560 = ((V)("#5b3820"));
SHE_2561 = ((V)("#efe6d6"));
B_2562 = InvokeC(InvokeC(o_2554, "map", ref _ic[600], Fn((V _arrowThis2578, int _argc2571, V S_2577, V _a2574, V _a2575, V _a2576, V[] _rest2572) => {
return NewObj(2).Put("S", S_2577).Put("L", Call(bbS_38, V.Undef, S_2577)).V;
}, 1, "", true)), "filter", ref _ic[601], Fn((V _arrowThis2570, int _argc2563, V b_2569, V _a2566, V _a2567, V _a2568, V[] _rest2564) => {
return (!(Truthy(GetC(GetC(b_2569, "S", ref _ic[598]), "par", ref _ic[599]))) ? V.True : V.False);
}, 1, "", true));
InvokeC(B_2562, "forEach", ref _ic[662], Fn((V _arrowThis2589, int _argc2579, V _a2581, V _a2582, V _a2583, V _a2584, V[] _rest2580) => {
V wood_2590 = default;
V S_2586 = default;
V L_2588 = default;
if (_a2581.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2581));
{ V _t2585 = Get(_a2581, "S");
S_2586 = _t2585; }
{ V _t2587 = Get(_a2581, "L");
L_2588 = _t2587; }
wood_2590 = ((SEq(GetC(S_2586, "col", ref _ic[602]), WAL_2560) || SEq(GetC(S_2586, "col", ref _ic[603]), Call(shade_18, V.Undef, WAL_2560, ((V)(1.08))))) ? V.True : V.False);
if (Truthy(wood_2590)) {
V G1_2591 = default;
V G2_2592 = default;
V KN_2593 = default;
V ER_2594 = default;
G1_2591 = Call(dec_24, V.Undef, ((V)("#3a2312")), NewObj(1).Put("op", ((V)(0.5))).V);
G2_2592 = Call(dec_24, V.Undef, ((V)("#8a5a36")), NewObj(1).Put("op", ((V)(0.4))).V);
KN_2593 = Call(dec_24, V.Undef, ((V)("#2a180c")), NewObj(1).Put("op", ((V)(0.7))).V);
ER_2594 = Call(dec_24, V.Undef, ((V)("#3a2312")), NewObj(1).Put("op", ((V)(0.45))).V);
InvokeC(GetC(S_2586, "faces", ref _ic[619]), "forEach", ref _ic[620], Fn((V _arrowThis2602, int _argc2595, V F_2601, V _a2598, V _a2599, V _a2600, V[] _rest2596) => {
V G_2603 = default;
double A_2604 = 0;
G_2603 = Call(fr2_39, V.Undef, F_2601);
A_2604 = System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2603, "P", ref _ic[604]))));
if ((A_2604 < 6D)) {
return default;
}
if (Truthy(GetC(F_2601, "cap", ref _ic[605]))) {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_2601, "n", ref _ic[606]), 0D))) > 0.9)) {
Call(grain_67, V.Undef, G1_2591, G2_2592, F_2601, R_2559, ((V)(1.4)), KN_2593);
}
} else {
V E_2605 = default;
V V_2606 = default;
double m_2607 = 0;
E_2605 = InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_2601, "q", ref _ic[607]), 1D), GetIdx(GetC(F_2601, "q", ref _ic[608]), 0D))).V);
V_2606 = InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_2601, "q", ref _ic[609]), 3D), GetIdx(GetC(F_2601, "q", ref _ic[610]), 0D))).V);
m_2607 = Max(1D, Round((ToNum(V_2606) / 1.3)));
if (GtN(E_2605, 6D)) {
Call(rep_29, V.Undef, ((V)(m_2607)), Fn((V _arrowThis2615, int _argc2608, V k_2614, V _a2611, V _a2612, V _a2613, V[] _rest2609) => {
double f_2616 = 0;
f_2616 = ((ToNum(Add(k_2614, ((V)(0.5)))) / m_2607) + ((ToNum(Call(R_2559, V.Undef)) - 0.5) * 0.15));
InvokeC(ER_2594, "line", ref _ic[618], Arr(Call(add_30, V.Undef, GetIdx(GetC(F_2601, "q", ref _ic[611]), 0D), Call(mul_32, V.Undef, Call(sub_31, V.Undef, GetIdx(GetC(F_2601, "q", ref _ic[612]), 3D), GetIdx(GetC(F_2601, "q", ref _ic[613]), 0D)), ((V)(f_2616)))), Call(add_30, V.Undef, GetIdx(GetC(F_2601, "q", ref _ic[614]), 1D), Call(mul_32, V.Undef, Call(sub_31, V.Undef, GetIdx(GetC(F_2601, "q", ref _ic[615]), 2D), GetIdx(GetC(F_2601, "q", ref _ic[616]), 1D)), ((V)(f_2616))))), GetC(F_2601, "n", ref _ic[617]), ((V)(0.18)));
return default;
}, 1, "", true));
}
}
return default;
}, 1, "", true));
Call(on_2558, V.Undef, S_2586, Arr(G1_2591, G2_2592, KN_2593, ER_2594));
return default;
}
if (((SEq(GetC(S_2586, "col", ref _ic[621]), SHE_2561) || SEq(GetC(S_2586, "col", ref _ic[622]), Call(mix_19, V.Undef, SHE_2561, ((V)("#ffffff")), ((V)(0.15))))) || SEq(GetC(S_2586, "col", ref _ic[623]), Call(mix_19, V.Undef, SHE_2561, ((V)("#ffffff")), ((V)(0.12)))))) {
V T1_2617 = default;
V T2_2618 = default;
V Ls_2619 = default;
T1_2617 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.55))).V);
T2_2618 = Call(dec_24, V.Undef, ((V)("#cbbfa8")), NewObj(1).Put("op", ((V)(0.4))).V);
Ls_2619 = Arr(T1_2617, T2_2618);
InvokeC(GetC(S_2586, "faces", ref _ic[627]), "forEach", ref _ic[628], Fn((V _arrowThis2627, int _argc2620, V F_2626, V _a2623, V _a2624, V _a2625, V[] _rest2621) => {
V G_2628 = default;
double A_2629 = 0;
if (Truthy(GetC(F_2626, "cap", ref _ic[624]))) {
return default;
}
G_2628 = Call(fr2_39, V.Undef, F_2626);
A_2629 = System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2628, "P", ref _ic[625]))));
if ((A_2629 < 40D)) {
return default;
}
Call(dots_48, V.Undef, T1_2617, F_2626, ((V)(3D)), ((V)(0.8)), NewObj(3).Put("sh", ((V)(0.94))).Put("stag", ((V)(1D))).Put("m", ((V)(6D))).V);
Call(dots_48, V.Undef, T2_2618, F_2626, ((V)(3D)), ((V)(0.45)), NewObj(4).Put("sh", ((V)(0.94))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).Put("off", Arr(((V)(1.5)), ((V)(1.2)))).V);
Call(wavy_46, V.Undef, T2_2618, F_2626, FnTup((V _arrowThis2638, int _argc2630, V t_2636, V G2_2637, V _a2634, V _a2635, V[] _rest2631) => {
V E_2639 = default;
E_2639 = Call(ext2_44, V.Undef, GetC(G2_2637, "P", ref _ic[626]));
return new Tup(((V)(((-ToNum(E_2639)) + ((2D * ToNum(E_2639)) * ToNum(t_2636))))), ((V)(((FdLibm.Sin((ToNum(t_2636) * 40D)) * 0.7) + ((ToNum(Call(R_2559, V.Undef)) - 0.5) * 4D)))));
return default;
}, 2, "", true), ((V)(40D)), ((V)(0.3)));
return default;
}, 1, "", true));
if ((GtN(GetIdx(L_2588, 3D), 40D) && ((ToNum(GetIdx(L_2588, 1D)) - ToNum(GetIdx(L_2588, 0D))) > 55D))) {
V LS_2640 = default;
V LH_2641 = default;
V BK_2642 = default;
LS_2640 = Call(dec_24, V.Undef, ((V)("#8a4a22")));
LH_2641 = Call(dec_24, V.Undef, ((V)("#c27a45")), NewObj(1).Put("op", ((V)(0.6))).V);
BK_2642 = Call(dec_24, V.Undef, ((V)("#e2b14a")), NewObj(1).Put("shine", ((V)(1D))).V);
InvokeC(Arr(((V)((-17D))), ((V)(17D))), "forEach", ref _ic[660], Fn((V _arrowThis2650, int _argc2643, V xc_2649, V _a2646, V _a2647, V _a2648, V[] _rest2644) => {
double x0_2651 = 0;
V x1_2652 = default;
V fc_2653 = default;
x0_2651 = (ToNum(xc_2649) - 2.6);
x1_2652 = Add(xc_2649, ((V)(2.6)));
InvokeC(GetC(S_2586, "faces", ref _ic[639]), "forEach", ref _ic[640], Fn((V _arrowThis2661, int _argc2654, V F_2660, V _a2657, V _a2658, V _a2659, V[] _rest2655) => {
V xs_2662 = default;
V q_2663 = default;
if (Truthy(GetC(F_2660, "cap", ref _ic[629]))) {
return default;
}
xs_2662 = InvokeC(GetC(F_2660, "q", ref _ic[630]), "map", ref _ic[631], Fn((V _arrowThis2671, int _argc2664, V q_2670, V _a2667, V _a2668, V _a2669, V[] _rest2665) => {
return GetIdx(q_2670, 0D);
}, 1, "", true));
if ((Lt(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_2662).V), x1_2652) || GtN(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_2662).V), x0_2651))) {
return default;
}
q_2663 = InvokeC(GetC(F_2660, "q", ref _ic[632]), "map", ref _ic[633], FnTup((V _arrowThis2679, int _argc2672, V p_2678, V _a2675, V _a2676, V _a2677, V[] _rest2673) => {
return new Tup(((V)(Max(x0_2651, Min(ToNum(x1_2652), ToNum(GetIdx(p_2678, 0D)))))), GetIdx(p_2678, 1D), GetIdx(p_2678, 2D));
}, 1, "", true));
InvokeC(LS_2640, "poly", ref _ic[635], q_2663, GetC(F_2660, "n", ref _ic[634]));
InvokeC(LH_2641, "line", ref _ic[638], InvokeC(Arr(GetIdx(q_2663, 0D), GetIdx(q_2663, 1D)), "map", ref _ic[636], FnTup((V _arrowThis2687, int _argc2680, V p_2686, V _a2683, V _a2684, V _a2685, V[] _rest2681) => {
return new Tup(((V)((x0_2651 + 0.6))), GetIdx(p_2686, 1D), GetIdx(p_2686, 2D));
}, 1, "", true)), GetC(F_2660, "n", ref _ic[637]), ((V)(0.25)));
return default;
}, 1, "", true));
fc_2653 = GetIdx(InvokeC(InvokeC(GetC(S_2586, "faces", ref _ic[648]), "filter", ref _ic[649], Fn((V _arrowThis2704, int _argc2697, V F_2703, V _a2700, V _a2701, V _a2702, V[] _rest2698) => {
return (((!(Truthy(GetC(F_2703, "cap", ref _ic[645]))) && (System.Math.Abs(ToNum(GetIdx(GetC(F_2703, "n", ref _ic[646]), 0D))) < 0.01)) && GtN(GetIdx(GetC(F_2703, "n", ref _ic[647]), 2D), 0.5)) ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[650], Fn((V _arrowThis2696, int _argc2688, V a_2694, V b_2695, V _a2692, V _a2693, V[] _rest2689) => {
return ((V)((ToNum(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(b_2695, "q", ref _ic[641]), 1D), GetIdx(GetC(b_2695, "q", ref _ic[642]), 0D))).V)) - ToNum(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(a_2694, "q", ref _ic[643]), 1D), GetIdx(GetC(a_2694, "q", ref _ic[644]), 0D))).V)))));
}, 2, "", true)), 0D);
if (Truthy(fc_2653)) {
Tup m0_2705 = default;
V v_2706 = default;
V c_2707 = default;
V u_2708 = default;
m0_2705 = CallT(add_30, V.Undef, GetIdx(GetC(fc_2653, "q", ref _ic[651]), 0D), Call(mul_32, V.Undef, Call(sub_31, V.Undef, GetIdx(GetC(fc_2653, "q", ref _ic[652]), 1D), GetIdx(GetC(fc_2653, "q", ref _ic[653]), 0D)), ((V)(0.62))));
v_2706 = Call(nz_35, V.Undef, Call(sub_31, V.Undef, GetIdx(GetC(fc_2653, "q", ref _ic[654]), 1D), GetIdx(GetC(fc_2653, "q", ref _ic[655]), 0D)));
c_2707 = Arr(xc_2649, m0_2705.Get(1), m0_2705.Get(2));
u_2708 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)));
InvokeC(BK_2642, "line", ref _ic[657], Arr(Call(add_30, V.Undef, c_2707, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2708, ((V)((-3.2)))), Call(mul_32, V.Undef, v_2706, ((V)((-2D)))))), Call(add_30, V.Undef, c_2707, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2708, ((V)(3.2))), Call(mul_32, V.Undef, v_2706, ((V)((-2D)))))), Call(add_30, V.Undef, c_2707, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2708, ((V)(3.2))), Call(mul_32, V.Undef, v_2706, ((V)(2D))))), Call(add_30, V.Undef, c_2707, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2708, ((V)((-3.2)))), Call(mul_32, V.Undef, v_2706, ((V)(2D))))), Call(add_30, V.Undef, c_2707, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2708, ((V)((-3.2)))), Call(mul_32, V.Undef, v_2706, ((V)((-2D))))))), GetC(fc_2653, "n", ref _ic[656]), ((V)(0.6)));
InvokeC(BK_2642, "line", ref _ic[659], Arr(Call(add_30, V.Undef, c_2707, Call(mul_32, V.Undef, v_2706, ((V)((-2D))))), Call(add_30, V.Undef, c_2707, Call(mul_32, V.Undef, v_2706, ((V)(2D))))), GetC(fc_2653, "n", ref _ic[658]), ((V)(0.4)));
}
return default;
}, 1, "", true));
InvokeC(Ls_2619, "push", ref _ic[661], LS_2640, LH_2641, BK_2642);
}
Call(on_2558, V.Undef, S_2586, Ls_2619);
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
Set(N_21, "shear25", Fn((V _arrowThis2716, int _argc2709, V S_2715, V _a2712, V _a2713, V _a2714, V[] _rest2710) => {
V B_2717 = default;
V D_2718 = default;
B_2717 = InvokeC(N_21, "shearChair", ref _ic[663], S_2715);
D_2718 = Object_assign(NewObj(0).V, B_2717);
Set(D_2718, "layers", InvokeC(GetC(B_2717, "layers", ref _ic[665]), "map", ref _ic[666], Fn((V _arrowThis2727, int _argc2719, V L_2725, V i_2726, V _a2723, V _a2724, V[] _rest2720) => {
return Object_assign(NewObj(0).V, L_2725, NewObj(1).Put("build", Fn((V _arrowThis2735, int _argc2728, V P_2734, V _a2731, V _a2732, V _a2733, V[] _rest2729) => {
V o_2736 = default;
o_2736 = InvokeC(L_2725, "build", ref _ic[664], P_2734);
Call(shearTex_74, V.Undef, o_2736, P_2734, i_2726);
return o_2736;
return default;
}, 1, "build", true)).V);
}, 2, "", true)));
return D_2718;
return default;
}, 1, "", true));
isDec_75 = Fn((V _arrowThis2744, int _argc2737, V S_2743, V _a2740, V _a2741, V _a2742, V[] _rest2738) => {
return (((SEqN(GetC(S_2743, "cv", ref _ic[667]), 0D) ? V.True : V.False) is var _t2745 && !Truthy(_t2745) ? _t2745 : GetC(S_2743, "noOut", ref _ic[668])) is var _t2746 && !Truthy(_t2746) ? _t2746 : (!(Truthy(GetC(S_2743, "mat", ref _ic[669]))) ? V.True : V.False));
}, 1, "", true);
lumOf_76 = Fn((V _arrowThis2754, int _argc2747, V c_2753, V _a2750, V _a2751, V _a2752, V[] _rest2748) => {
V m_2755 = default;
double n_2756 = 0;
m_2755 = InvokeC(NewRegExp(RX0, "^#([0-9a-f]{6})$", "i"), "exec", ref _ic[670], (c_2753 is var _t2757 && Truthy(_t2757) ? _t2757 : ((V)(""))));
if (!(Truthy(m_2755))) {
return ((V)(0.5));
}
n_2756 = ParseInt(GetIdx(m_2755, 1D), ((V)(16D)));
return ((V)(((((((double)(ToInt32(((double)(ToInt32(n_2756) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D))) * 0.3) + (((double)(ToInt32(((double)(ToInt32(n_2756) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))) * 0.59)) + (((double)(ToInt32(n_2756) & ToInt32(255D))) * 0.11)) / 255D)));
return default;
}, 1, "", true);
mtex_77 = Fn((V _arrowThis2767, int _argc2758, V o_2764, V tag_2765, V opt_2766, V _a2763, V[] _rest2759) => {
V on_2768 = default;
V R_2769 = default;
V list_2770 = default;
opt_2766 = (opt_2766 is var _t2771 && Truthy(_t2771) ? _t2771 : NewObj(0).V);
on_2768 = Call(glue_27, V.Undef, o_2764);
R_2769 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("mt25").V(tag_2765).End())));
list_2770 = InvokeC(o_2764, "slice", ref _ic[671]);
InvokeC(list_2770, "forEach", ref _ic[693], Fn((V _arrowThis2779, int _argc2772, V S_2778, V _a2775, V _a2776, V _a2777, V[] _rest2773) => {
if (Truthy((((((((S_2778 is var _t2780 && !Truthy(_t2780) ? _t2780 : GetC(S_2778, "faces", ref _ic[672])) is var _t2781 && !Truthy(_t2781) ? _t2781 : (!(Truthy(GetC(S_2778, "par", ref _ic[673]))) ? V.True : V.False)) is var _t2782 && !Truthy(_t2782) ? _t2782 : (!(Truthy(GetC(S_2778, "emit", ref _ic[674]))) ? V.True : V.False)) is var _t2783 && !Truthy(_t2783) ? _t2783 : (!GetC(S_2778, "op", ref _ic[675]).IsNullish ? V.True : V.False)) is var _t2784 && !Truthy(_t2784) ? _t2784 : (LtN(GetC(S_2778, "op", ref _ic[676]), 0.95) ? V.True : V.False)) is var _t2785 && !Truthy(_t2785) ? _t2785 : (!(Truthy(Call(isDec_75, V.Undef, S_2778))) ? V.True : V.False)) is var _t2786 && !Truthy(_t2786) ? _t2786 : (!SEqN(GetC(S_2778, "cv", ref _ic[677]), 0D) ? V.True : V.False)))) {
Tup L_2787 = default;
double h_2788 = 0;
double w_2789 = 0;
L_2787 = CallT(bbS_38, V.Undef, S_2778);
h_2788 = (ToNum(L_2787.Get(3)) - ToNum(L_2787.Get(2)));
w_2789 = Max((ToNum(L_2787.Get(1)) - ToNum(L_2787.Get(0))), (ToNum(L_2787.Get(5)) - ToNum(L_2787.Get(4))));
if (((h_2788 > 6D) && (w_2789 > 3D))) {
V GL_2790 = default;
V GD_2791 = default;
GL_2790 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.6))).V);
GD_2791 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.35))).V);
InvokeC(Call(sides_51, V.Undef, S_2778, ((V)(2D))), "forEach", ref _ic[692], Fn((V _arrowThis2799, int _argc2792, V F_2798, V _a2795, V _a2796, V _a2797, V[] _rest2793) => {
V G_2800 = default;
V xs_2801 = default;
V ys_2802 = default;
double W_2803 = 0;
double H_2804 = 0;
double fz_2805 = 0;
G_2800 = Call(fr2_39, V.Undef, F_2798);
xs_2801 = InvokeC(GetC(G_2800, "P", ref _ic[678]), "map", ref _ic[679], Fn((V _arrowThis2813, int _argc2806, V q_2812, V _a2809, V _a2810, V _a2811, V[] _rest2807) => {
return GetIdx(q_2812, 0D);
}, 1, "", true));
ys_2802 = InvokeC(GetC(G_2800, "P", ref _ic[680]), "map", ref _ic[681], Fn((V _arrowThis2821, int _argc2814, V q_2820, V _a2817, V _a2818, V _a2819, V[] _rest2815) => {
return GetIdx(q_2820, 1D);
}, 1, "", true));
W_2803 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_2801).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_2801).V)));
H_2804 = (ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_2802).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_2802).V)));
if (((H_2804 < 5D) || (W_2803 < 0.8))) {
return default;
}
fz_2805 = (ToNum(GetIdx(GetC(F_2798, "n", ref _ic[682]), 2D)) - (ToNum(GetIdx(GetC(F_2798, "n", ref _ic[683]), 0D)) * 0.6));
if ((fz_2805 > 0.75)) {
InvokeC(GL_2790, "line", ref _ic[687], Arr(InvokeC(G_2800, "at", ref _ic[684], ((V)(0D)), ((V)(((-H_2804) * 0.42)))), InvokeC(G_2800, "at", ref _ic[685], ((V)(0D)), ((V)((H_2804 * 0.42))))), GetC(G_2800, "n", ref _ic[686]), ((V)(Min((W_2803 * 0.5), 0.9))));
} else {
if (((fz_2805 > 0.2) && (fz_2805 < 0.45))) {
InvokeC(GD_2791, "line", ref _ic[691], Arr(InvokeC(G_2800, "at", ref _ic[688], ((V)(0D)), ((V)(((-H_2804) * 0.3)))), InvokeC(G_2800, "at", ref _ic[689], ((V)(0D)), ((V)((H_2804 * 0.38))))), GetC(G_2800, "n", ref _ic[690]), ((V)(Min((W_2803 * 0.4), 0.45))));
}
}
return default;
}, 1, "", true));
Call(on_2768, V.Undef, S_2778, Arr(GL_2790, GD_2791));
}
}
return default;
}, 1, "", true));
InvokeC(list_2770, "forEach", ref _ic[759], Fn((V _arrowThis2829, int _argc2822, V S_2828, V _a2825, V _a2826, V _a2827, V[] _rest2823) => {
Tup L_2830 = default;
double sz_2831 = 0;
V mat_2832 = default;
V lu_2833 = default;
V big_2834 = default;
V Ls_2835 = default;
V hiC_2836 = default;
V loC_2837 = default;
if (Truthy(((((((((!(Truthy(S_2828)) || !(Truthy(GetC(S_2828, "faces", ref _ic[694])))) ? V.True : V.False) is var _t2838 && Truthy(_t2838) ? _t2838 : GetC(S_2828, "par", ref _ic[695])) is var _t2839 && Truthy(_t2839) ? _t2839 : GetC(S_2828, "emit", ref _ic[696])) is var _t2840 && Truthy(_t2840) ? _t2840 : GetC(S_2828, "noTex", ref _ic[697])) is var _t2841 && Truthy(_t2841) ? _t2841 : ((!GetC(S_2828, "op", ref _ic[698]).IsNullish && LtN(GetC(S_2828, "op", ref _ic[699]), 0.95)) ? V.True : V.False)) is var _t2842 && Truthy(_t2842) ? _t2842 : Call(isDec_75, V.Undef, S_2828)) is var _t2843 && Truthy(_t2843) ? _t2843 : (SEqN(GetC(S_2828, "cv", ref _ic[700]), 0D) ? V.True : V.False)))) {
return default;
}
L_2830 = CallT(bbS_38, V.Undef, S_2828);
sz_2831 = Max((ToNum(L_2830.Get(1)) - ToNum(L_2830.Get(0))), (ToNum(L_2830.Get(3)) - ToNum(L_2830.Get(2))), (ToNum(L_2830.Get(5)) - ToNum(L_2830.Get(4))));
if (Lt(((V)(sz_2831)), (GetC(opt_2766, "min", ref _ic[701]) is var _t2844 && Truthy(_t2844) ? _t2844 : ((V)(3.5))))) {
return default;
}
mat_2832 = (GetC(S_2828, "mat", ref _ic[702]) is var _t2845 && Truthy(_t2845) ? _t2845 : ((V)((Truthy(GetC(S_2828, "shine", ref _ic[703])) ? "metal" : ""))));
lu_2833 = Call(lumOf_76, V.Undef, GetC(S_2828, "col", ref _ic[704]));
big_2834 = Fn((V _arrowThis2853, int _argc2846, V F_2852, V _a2849, V _a2850, V _a2851, V[] _rest2847) => {
return (Gt(((V)(System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(Call(fr2_39, V.Undef, F_2852), "P", ref _ic[705])))))), (GetC(opt_2766, "amin", ref _ic[706]) is var _t2854 && Truthy(_t2854) ? _t2854 : ((V)(14D)))) ? V.True : V.False);
}, 1, "", true);
Ls_2835 = Arr();
hiC_2836 = Call(mix_19, V.Undef, GetC(S_2828, "col", ref _ic[707]), ((V)("#ffffff")), ((V)(0.55)));
loC_2837 = Call(shade_18, V.Undef, GetC(S_2828, "col", ref _ic[708]), ((V)((GtN(lu_2833, 0.6) ? 0.78 : 0.6))));
if (SEqS(mat_2832, "metal")) {
V BR1_2855 = default;
V BR2_2856 = default;
V CL_2857 = default;
BR1_2855 = Call(dec_24, V.Undef, hiC_2836, NewObj(1).Put("op", ((V)(0.32))).V);
BR2_2856 = Call(dec_24, V.Undef, loC_2837, NewObj(1).Put("op", ((V)(0.28))).V);
CL_2857 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.55))).V);
InvokeC(GetC(S_2828, "faces", ref _ic[709]), "forEach", ref _ic[710], Fn((V _arrowThis2865, int _argc2858, V F_2864, V _a2861, V _a2862, V _a2863, V[] _rest2859) => {
if (!(Truthy(Call(big_2834, V.Undef, F_2864)))) {
return default;
}
Call(grain_67, V.Undef, BR1_2855, BR2_2856, F_2864, R_2769, ((V)(Max(0.8, (sz_2831 / 26D)))));
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_2828, ((V)(2D))), "forEach", ref _ic[712], Fn((V _arrowThis2873, int _argc2866, V F_2872, V _a2869, V _a2870, V _a2871, V[] _rest2867) => {
if (Truthy(((GtN(GetIdx(GetC(F_2872, "n", ref _ic[711]), 1D), 0.6) ? V.True : V.False) is var _t2874 && !Truthy(_t2874) ? _t2874 : Call(big_2834, V.Undef, F_2872)))) {
Call(outline_47, V.Undef, CL_2857, F_2872, ((V)(0.94)), ((V)(0.3)));
}
return default;
}, 1, "", true));
InvokeC(Ls_2835, "push", ref _ic[713], BR1_2855, BR2_2856, CL_2857);
} else {
if (SEqS(mat_2832, "wood")) {
V G1_2875 = default;
V G2_2876 = default;
V KN_2877 = default;
G1_2875 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2828, "col", ref _ic[714]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.45))).V);
G2_2876 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2828, "col", ref _ic[715]), ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("op", ((V)(0.35))).V);
KN_2877 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2828, "col", ref _ic[716]), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.65))).V);
InvokeC(GetC(S_2828, "faces", ref _ic[717]), "forEach", ref _ic[718], Fn((V _arrowThis2885, int _argc2878, V F_2884, V _a2881, V _a2882, V _a2883, V[] _rest2879) => {
if (Truthy(Call(big_2834, V.Undef, F_2884))) {
Call(grain_67, V.Undef, G1_2875, G2_2876, F_2884, R_2769, ((V)(1.5)), KN_2877);
}
return default;
}, 1, "", true));
InvokeC(Ls_2835, "push", ref _ic[719], G1_2875, G2_2876, KN_2877);
} else {
if ((SEqS(mat_2832, "cer") || SEqS(mat_2832, "stone"))) {
V SP1_2886 = default;
V SP2_2887 = default;
V VN_2888 = default;
V CL_2889 = default;
SP1_2886 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2828, "col", ref _ic[720]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.5))).V);
SP2_2887 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2828, "col", ref _ic[721]), ((V)("#ffffff")), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.5))).V);
VN_2888 = Call(dec_24, V.Undef, (GtN(lu_2833, 0.55) ? Call(shade_18, V.Undef, GetC(S_2828, "col", ref _ic[722]), ((V)(0.72))) : Call(mix_19, V.Undef, GetC(S_2828, "col", ref _ic[723]), ((V)("#ffffff")), ((V)(0.35)))), NewObj(1).Put("op", ((V)(0.4))).V);
CL_2889 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(GetC(S_2828, "faces", ref _ic[729]), "forEach", ref _ic[730], Fn((V _arrowThis2897, int _argc2890, V F_2896, V _a2893, V _a2894, V _a2895, V[] _rest2891) => {
V G_2898 = default;
double A_2899 = 0;
V P2_2900 = default;
V E_2901 = default;
double n_2902 = 0;
G_2898 = Call(fr2_39, V.Undef, F_2896);
A_2899 = System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2898, "P", ref _ic[724]))));
if (Lt(((V)(A_2899)), (GetC(opt_2766, "amin", ref _ic[725]) is var _t2903 && Truthy(_t2903) ? _t2903 : ((V)(14D))))) {
return default;
}
P2_2900 = Call(shrinkP_41, V.Undef, GetC(G_2898, "P", ref _ic[726]), ((V)(0.9)));
E_2901 = Call(ext2_44, V.Undef, P2_2900);
n_2902 = Min(26D, Round((A_2899 / 9D)));
Call(rep_29, V.Undef, ((V)(n_2902)), Fn((V _arrowThis2911, int _argc2904, V k_2910, V _a2907, V _a2908, V _a2909, V[] _rest2905) => {
V q_2912 = default;
q_2912 = Arr(((V)((((ToNum(Call(R_2769, V.Undef)) - 0.5) * 2D) * ToNum(E_2901)))), ((V)((((ToNum(Call(R_2769, V.Undef)) - 0.5) * 2D) * ToNum(E_2901)))));
if (Truthy(Call(inP_43, V.Undef, P2_2900, q_2912))) {
Call(spot_25, V.Undef, (NumTruthy((ToNum(k_2910) % 3D)) ? SP1_2886 : SP2_2887), InvokeC(G_2898, "at", ref _ic[727], GetIdx(q_2912, 0D), GetIdx(q_2912, 1D)), GetC(G_2898, "n", ref _ic[728]), ((V)((0.18 + (ToNum(Call(R_2769, V.Undef)) * 0.32)))), ((V)((0.15 + (ToNum(Call(R_2769, V.Undef)) * 0.2)))), ((V)((ToNum(Call(R_2769, V.Undef)) * 3D))), ((V)(5D)));
}
return default;
}, 1, "", true));
if (((A_2899 > 60D) && LtN(Call(R_2769, V.Undef), 0.7))) {
double ph_2913 = 0;
double s_2914 = 0;
double th_2915 = 0;
ph_2913 = (ToNum(Call(R_2769, V.Undef)) * 6D);
s_2914 = ((ToNum(Call(R_2769, V.Undef)) - 0.5) * ToNum(E_2901));
th_2915 = (ToNum(Call(R_2769, V.Undef)) * PI_22);
Call(wavy_46, V.Undef, VN_2888, F_2896, FnTup((V _arrowThis2923, int _argc2916, V t_2922, V _a2919, V _a2920, V _a2921, V[] _rest2917) => {
double u_2924 = 0;
double w_2925 = 0;
u_2924 = ((-ToNum(E_2901)) + ((2D * ToNum(E_2901)) * ToNum(t_2922)));
w_2925 = (s_2914 + ((FdLibm.Sin(((u_2924 * 0.2) + ph_2913)) * ToNum(E_2901)) * 0.12));
return new Tup(((V)(((u_2924 * FdLibm.Cos(th_2915)) - (w_2925 * FdLibm.Sin(th_2915))))), ((V)(((u_2924 * FdLibm.Sin(th_2915)) + (w_2925 * FdLibm.Cos(th_2915))))));
return default;
}, 1, "", true), ((V)(24D)), ((V)(0.3)), ((V)(1D)));
}
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_2828, ((V)(2D))), "forEach", ref _ic[732], Fn((V _arrowThis2933, int _argc2926, V F_2932, V _a2929, V _a2930, V _a2931, V[] _rest2927) => {
if (Truthy(((GtN(GetIdx(GetC(F_2932, "n", ref _ic[731]), 1D), 0.6) ? V.True : V.False) is var _t2934 && !Truthy(_t2934) ? _t2934 : Call(big_2834, V.Undef, F_2932)))) {
Call(outline_47, V.Undef, CL_2889, F_2932, ((V)(0.95)), ((V)(0.25)));
}
return default;
}, 1, "", true));
InvokeC(Ls_2835, "push", ref _ic[733], SP1_2886, SP2_2887, VN_2888, CL_2889);
} else {
if ((SEqS(mat_2832, "fab") || SEqS(mat_2832, "lea"))) {
if (Truthy((GetC(opt_2766, "boucle", ref _ic[734]) is var _t2935 && !Truthy(_t2935) ? _t2935 : (SEqS(mat_2832, "fab") ? V.True : V.False)))) {
V D1_2936 = default;
V D2_2937 = default;
D1_2936 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2828, "col", ref _ic[735]), ((V)("#ffffff")), ((V)(0.6))), NewObj(1).Put("op", ((V)(0.6))).V);
D2_2937 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2828, "col", ref _ic[736]), ((V)(0.84))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(GetC(S_2828, "faces", ref _ic[738]), "forEach", ref _ic[739], Fn((V _arrowThis2945, int _argc2938, V F_2944, V _a2941, V _a2942, V _a2943, V[] _rest2939) => {
if ((!(Truthy(Call(big_2834, V.Undef, F_2944))) || LtN(GetIdx(GetC(F_2944, "n", ref _ic[737]), 1D), (-0.3)))) {
return default;
}
Call(dots_48, V.Undef, D1_2936, F_2944, ((V)(2.8)), ((V)(0.6)), NewObj(3).Put("sh", ((V)(0.92))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
Call(dots_48, V.Undef, D2_2937, F_2944, ((V)(2.8)), ((V)(0.42)), NewObj(4).Put("sh", ((V)(0.92))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).Put("off", Arr(((V)(1.4)), ((V)(1.1)))).V);
return default;
}, 1, "", true));
InvokeC(Ls_2835, "push", ref _ic[740], D1_2936, D2_2937);
} else {
V W1_2946 = default;
V W2_2947 = default;
W1_2946 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2828, "col", ref _ic[741]), ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.28))).V);
W2_2947 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2828, "col", ref _ic[742]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.28))).V);
InvokeC(GetC(S_2828, "faces", ref _ic[743]), "forEach", ref _ic[744], Fn((V _arrowThis2955, int _argc2948, V F_2954, V _a2951, V _a2952, V _a2953, V[] _rest2949) => {
if (!(Truthy(Call(big_2834, V.Undef, F_2954)))) {
return default;
}
Call(hatch_45, V.Undef, W1_2946, F_2954, ((V)(0D)), ((V)(1.4)), ((V)(0.22)), NewObj(1).Put("sh", ((V)(0.97))).V);
Call(hatch_45, V.Undef, W2_2947, F_2954, ((V)((PI_22 / 2D))), ((V)(1.4)), ((V)(0.22)), NewObj(1).Put("sh", ((V)(0.97))).V);
return default;
}, 1, "", true));
InvokeC(Ls_2835, "push", ref _ic[745], W1_2946, W2_2947);
}
} else {
if ((sz_2831 > 6D)) {
V SH_2956 = default;
V SD_2957 = default;
SH_2956 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)((GtN(lu_2833, 0.6) ? 0.45 : 0.25)))).V);
SD_2957 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2828, "col", ref _ic[746]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.25))).V);
InvokeC(Call(caps_50, V.Undef, S_2828, ((V)(2D))), "forEach", ref _ic[749], Fn((V _arrowThis2965, int _argc2958, V F_2964, V _a2961, V _a2962, V _a2963, V[] _rest2959) => {
if (Truthy(((GtN(GetIdx(GetC(F_2964, "n", ref _ic[747]), 1D), 0.6) ? V.True : V.False) is var _t2966 && !Truthy(_t2966) ? _t2966 : Call(big_2834, V.Undef, F_2964)))) {
Call(outline_47, V.Undef, SH_2956, F_2964, ((V)(0.93)), ((V)(0.3)));
Call(wavy_46, V.Undef, SH_2956, F_2964, FnTup((V _arrowThis2975, int _argc2967, V t_2973, V G_2974, V _a2971, V _a2972, V[] _rest2968) => {
V E_2976 = default;
E_2976 = Call(ext2_44, V.Undef, GetC(G_2974, "P", ref _ic[748]));
return new Tup(((V)((((-ToNum(E_2976)) * 0.6) + ((ToNum(E_2976) * 0.9) * ToNum(t_2973))))), ((V)((((-ToNum(E_2976)) * 0.25) + ((ToNum(E_2976) * 0.5) * ToNum(t_2973))))));
return default;
}, 2, "", true), ((V)(8D)), ((V)(0.7)), ((V)(1D)));
}
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_2828, ((V)(2D))), "forEach", ref _ic[756], Fn((V _arrowThis2984, int _argc2977, V F_2983, V _a2980, V _a2981, V _a2982, V[] _rest2978) => {
if (Truthy(((((System.Math.Abs(ToNum(GetIdx(GetC(F_2983, "n", ref _ic[750]), 1D))) < 0.3) ? V.True : V.False) is var _t2985 && !Truthy(_t2985) ? _t2985 : Call(big_2834, V.Undef, F_2983)) is var _t2986 && !Truthy(_t2986) ? _t2986 : (GtN(GetIdx(GetC(F_2983, "n", ref _ic[751]), 2D), 0.3) ? V.True : V.False)))) {
Call(wavy_46, V.Undef, SD_2957, F_2983, FnTup((V _arrowThis2995, int _argc2987, V t_2993, V G_2994, V _a2991, V _a2992, V[] _rest2988) => {
V xs_2996 = default;
V ys_2997 = default;
xs_2996 = InvokeC(GetC(G_2994, "P", ref _ic[752]), "map", ref _ic[753], Fn((V _arrowThis3005, int _argc2998, V q_3004, V _a3001, V _a3002, V _a3003, V[] _rest2999) => {
return GetIdx(q_3004, 0D);
}, 1, "", true));
ys_2997 = InvokeC(GetC(G_2994, "P", ref _ic[754]), "map", ref _ic[755], Fn((V _arrowThis3013, int _argc3006, V q_3012, V _a3009, V _a3010, V _a3011, V[] _rest3007) => {
return GetIdx(q_3012, 1D);
}, 1, "", true));
return new Tup(((V)(((ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_2996).V)) * 0.9) + (((ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_2996).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_2996).V))) * 0.9) * ToNum(t_2993))))), ((V)((ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_2997).V)) * 0.7))));
return default;
}, 2, "", true), ((V)(4D)), ((V)(0.5)), ((V)(1D)));
}
return default;
}, 1, "", true));
InvokeC(Ls_2835, "push", ref _ic[757], SH_2956, SD_2957);
}
}
}
}
}
if (Truthy(GetC(Ls_2835, "length", ref _ic[758]))) {
Call(on_2768, V.Undef, S_2828, Ls_2835);
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
texWrap_78 = Fn((V _arrowThis3024, int _argc3014, V src_3020, V tag_3021, V opt_3022, V more_3023, V[] _rest3015) => {
return Fn((V _arrowThis3032, int _argc3025, V S_3031, V _a3028, V _a3029, V _a3030, V[] _rest3026) => {
V B_3033 = default;
V D_3034 = default;
B_3033 = InvokeK(N_21, src_3020, S_3031);
D_3034 = Object_assign(NewObj(0).V, B_3033);
if (Truthy(GetC(B_3033, "build", ref _ic[760]))) {
Set(D_3034, "build", Fn((V _arrowThis3042, int _argc3035, V _a3037, V _a3038, V _a3039, V _a3040, V[] _rest3036) => {
V o_3043 = default;
V a_3041 = default;
a_3041 = RestArgs(0, _argc3035, _a3037, _a3038, _a3039, _a3040, _rest3036);
o_3043 = InvokeSpread(B_3033, "build", new ArrBuilder().Spread(a_3041).V);
Call(mtex_77, V.Undef, o_3043, tag_3021, opt_3022);
if (Truthy(more_3023)) {
Call(more_3023, V.Undef, o_3043, GetIdx(a_3041, 0D));
}
return o_3043;
return default;
}, 1, "", true));
}
if (Truthy(GetC(B_3033, "layers", ref _ic[761]))) {
Set(D_3034, "layers", InvokeC(GetC(B_3033, "layers", ref _ic[762]), "map", ref _ic[763], Fn((V _arrowThis3052, int _argc3044, V L_3050, V i_3051, V _a3048, V _a3049, V[] _rest3045) => {
return Object_assign(NewObj(0).V, L_3050, NewObj(1).Put("build", Fn((V _arrowThis3060, int _argc3053, V _a3055, V _a3056, V _a3057, V _a3058, V[] _rest3054) => {
V o_3061 = default;
V a_3059 = default;
a_3059 = RestArgs(0, _argc3053, _a3055, _a3056, _a3057, _a3058, _rest3054);
o_3061 = InvokeSpread(L_3050, "build", new ArrBuilder().Spread(a_3059).V);
Call(mtex_77, V.Undef, o_3061, Add(tag_3021, i_3051), opt_3022);
if (Truthy(more_3023)) {
Call(more_3023, V.Undef, o_3061, GetIdx(a_3059, 0D), i_3051);
}
return o_3061;
return default;
}, 1, "build", true)).V);
}, 2, "", true)));
}
return D_3034;
return default;
}, 1, "", true);
}, 4, "", true);
Set(N_21, "bio25", Call(texWrap_78, V.Undef, ((V)("bio24")), ((V)("bio"))));
Set(N_21, "terra25x", Call(texWrap_78, V.Undef, ((V)("terra25")), ((V)("ter")), NewObj(1).Put("min", ((V)(3D))).V));
Set(N_21, "chrono25x", Call(texWrap_78, V.Undef, ((V)("chrono25")), ((V)("chr")), NewObj(1).Put("min", ((V)(3D))).V));
Set(N_21, "lev25x", Call(texWrap_78, V.Undef, ((V)("lev24")), ((V)("lev"))));
Set(N_21, "ikebana25x", Call(texWrap_78, V.Undef, ((V)("ikebana25")), ((V)("ike")), NewObj(2).Put("min", ((V)(2.5))).Put("amin", ((V)(8D))).V));
Set(N_21, "alab25", Call(texWrap_78, V.Undef, ((V)("alab24")), ((V)("ala"))));
Set(N_21, "cloudPitP", Fn((V _arrowThis3069, int _argc3062, V S_3068, V _a3065, V _a3066, V _a3067, V[] _rest3063) => {
V B_3070 = default;
V D_3071 = default;
V pk_3072 = default;
B_3070 = InvokeC(N_21, "cloudPit", ref _ic[764], S_3068);
D_3071 = Object_assign(NewObj(0).V, B_3070);
pk_3072 = Fn((V _arrowThis3080, int _argc3073, V o_3079, V _a3076, V _a3077, V _a3078, V[] _rest3074) => {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(o_3079, "filter", ref _ic[776], Fn((V _arrowThis3123, int _argc3116, V S2_3122, V _a3119, V _a3120, V _a3121, V[] _rest3117) => {
return ((S2_3122 is var _t3124 && !Truthy(_t3124) ? _t3124 : GetC(S2_3122, "pts", ref _ic[774])) is var _t3125 && !Truthy(_t3125) ? _t3125 : (SEqS(GetC(S2_3122, "mat", ref _ic[775]), "fab") ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[777], Fn((V _arrowThis3115, int _argc3108, V S2_3114, V _a3111, V _a3112, V _a3113, V[] _rest3109) => {
return NewObj(2).Put("S", S2_3114).Put("L", Call(bbS_38, V.Undef, S2_3114)).V;
}, 1, "", true)), "filter", ref _ic[778], Fn((V _arrowThis3106, int _argc3099, V b_3105, V _a3102, V _a3103, V _a3104, V[] _rest3100) => {
return (GetC(GetC(b_3105, "S", ref _ic[770]), "par", ref _ic[771]) is var _t3107 && !Truthy(_t3107) ? _t3107 : ((System.Math.Abs(((ToNum(GetIdx(GetC(b_3105, "L", ref _ic[772]), 3D)) - ToNum(GetIdx(GetC(b_3105, "L", ref _ic[773]), 2D))) - 18.4)) < 2D) ? V.True : V.False));
}, 1, "", true)), "sort", ref _ic[779], Fn((V _arrowThis3098, int _argc3090, V a_3096, V b_3097, V _a3094, V _a3095, V[] _rest3091) => {
return ((V)((ToNum(GetIdx(GetC(a_3096, "L", ref _ic[768]), 0D)) - ToNum(GetIdx(GetC(b_3097, "L", ref _ic[769]), 0D)))));
}, 2, "", true)), "forEach", ref _ic[780], Fn((V _arrowThis3089, int _argc3081, V b_3087, V i_3088, V _a3085, V _a3086, V[] _rest3082) => {
Set(GetC(b_3087, "S", ref _ic[765]), "noTex", ((V)(1D)));
Set(GetC(b_3087, "S", ref _ic[766]), "col", ((V)((Truthy(i_3088) ? "#f3ede2" : "#b5562f"))));
Set(GetC(b_3087, "S", ref _ic[767]), "pk", ((V)((Truthy(i_3088) ? "fur" : "cable"))));
return default;
}, 2, "", true));
return o_3079;
return default;
}, 1, "", true);
if (Truthy(GetC(B_3070, "build", ref _ic[781]))) {
Set(D_3071, "build", Fn((V _arrowThis3133, int _argc3126, V P_3132, V _a3129, V _a3130, V _a3131, V[] _rest3127) => {
return Call(pk_3072, V.Undef, InvokeC(B_3070, "build", ref _ic[782], P_3132));
}, 1, "", true));
}
if (Truthy(GetC(B_3070, "layers", ref _ic[783]))) {
Set(D_3071, "layers", InvokeC(GetC(B_3070, "layers", ref _ic[785]), "map", ref _ic[786], Fn((V _arrowThis3141, int _argc3134, V L_3140, V _a3137, V _a3138, V _a3139, V[] _rest3135) => {
return Object_assign(NewObj(0).V, L_3140, NewObj(1).Put("build", Fn((V _arrowThis3149, int _argc3142, V P_3148, V _a3145, V _a3146, V _a3147, V[] _rest3143) => {
return Call(pk_3072, V.Undef, InvokeC(L_3140, "build", ref _ic[784], P_3148));
}, 1, "build", true)).V);
}, 1, "", true)));
}
return D_3071;
return default;
}, 1, "", true));
pitPil_79 = Fn((V _arrowThis3157, int _argc3150, V o_3156, V _a3153, V _a3154, V _a3155, V[] _rest3151) => {
V on_3158 = default;
V R_3159 = default;
on_3158 = Call(glue_27, V.Undef, o_3156);
R_3159 = Call(R0_28, V.Undef, ((V)("pk25")));
InvokeC(InvokeC(o_3156, "filter", ref _ic[796], Fn((V _arrowThis3197, int _argc3190, V S_3196, V _a3193, V _a3194, V _a3195, V[] _rest3191) => {
return (S_3196 is var _t3198 && !Truthy(_t3198) ? _t3198 : GetC(S_3196, "pk", ref _ic[795]));
}, 1, "", true)), "forEach", ref _ic[797], Fn((V _arrowThis3167, int _argc3160, V S_3166, V _a3163, V _a3164, V _a3165, V[] _rest3161) => {
V L_3168 = default;
L_3168 = Call(bbS_38, V.Undef, S_3166);
if (SEqS(GetC(S_3166, "pk", ref _ic[787]), "cable")) {
V CB_3169 = default;
V CL_3170 = default;
V RB_3171 = default;
CB_3169 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3166, "col", ref _ic[788]), ((V)(0.72))), NewObj(1).Put("op", ((V)(0.75))).V);
CL_3170 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3166, "col", ref _ic[789]), ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("op", ((V)(0.6))).V);
RB_3171 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3166, "col", ref _ic[790]), ((V)(0.85))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(GetC(S_3166, "faces", ref _ic[791]), "forEach", ref _ic[792], Fn((V _arrowThis3179, int _argc3172, V F_3178, V _a3175, V _a3176, V _a3177, V[] _rest3173) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_3178, ((V)(2D)))))) {
return default;
}
Call(hatch_45, V.Undef, RB_3171, F_3178, ((V)((PI_22 / 2D))), ((V)(1.2)), ((V)(0.3)), NewObj(1).Put("sh", ((V)(0.95))).V);
Call(hatch_45, V.Undef, CB_3169, F_3178, ((V)(((PI_22 / 2D) - 0.7))), ((V)(2.4)), ((V)(0.5)), NewObj(1).Put("sh", ((V)(0.95))).V);
Call(hatch_45, V.Undef, CL_3170, F_3178, ((V)(((PI_22 / 2D) + 0.7))), ((V)(2.4)), ((V)(0.4)), NewObj(2).Put("sh", ((V)(0.95))).Put("ph", ((V)(1.2))).V);
return default;
}, 1, "", true));
Call(on_3158, V.Undef, S_3166, Arr(RB_3171, CB_3169, CL_3170));
} else {
V F1_3180 = default;
V F2_3181 = default;
F1_3180 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.7))).V);
F2_3181 = Call(dec_24, V.Undef, ((V)("#d9cfbe")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(GetC(S_3166, "faces", ref _ic[793]), "forEach", ref _ic[794], Fn((V _arrowThis3189, int _argc3182, V F_3188, V _a3185, V _a3186, V _a3187, V[] _rest3183) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_3188, ((V)(3D)))))) {
return default;
}
Call(dots_48, V.Undef, F1_3180, F_3188, ((V)(1.1)), ((V)(0.5)), NewObj(3).Put("sh", ((V)(0.96))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
Call(dots_48, V.Undef, F2_3181, F_3188, ((V)(1.1)), ((V)(0.35)), NewObj(4).Put("sh", ((V)(0.96))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).Put("off", Arr(((V)(0.55)), ((V)(0.45)))).V);
return default;
}, 1, "", true));
Call(on_3158, V.Undef, S_3166, Arr(F1_3180, F2_3181));
}
return default;
}, 1, "", true));
return default;
}, 1, "", true);
Set(N_21, "cloudPit25", Call(texWrap_78, V.Undef, ((V)("cloudPitP")), ((V)("pit")), NewObj(2).Put("boucle", ((V)(1D))).Put("amin", ((V)(30D))).V, Fn((V _arrowThis3208, int _argc3199, V o_3205, V P_3206, V li_3207, V _a3204, V[] _rest3200) => {
V on_3209 = default;
Call(pitPil_79, V.Undef, o_3205);
if (!li_3207.IsNullish) {
return default;
}
on_3209 = Call(glue_27, V.Undef, o_3205);
InvokeC(InvokeC(o_3205, "filter", ref _ic[804], Fn((V _arrowThis3227, int _argc3220, V S_3226, V _a3223, V _a3224, V _a3225, V[] _rest3221) => {
return ((((!(Truthy(GetC(S_3226, "par", ref _ic[799]))) && SEqS(GetC(S_3226, "mat", ref _ic[800]), "fab")) ? V.True : V.False) is var _t3228 && !Truthy(_t3228) ? _t3228 : GetC(S_3226, "pts", ref _ic[801])) is var _t3229 && !Truthy(_t3229) ? _t3229 : (((ToNum(GetC(GetC(S_3226, "pts", ref _ic[802]), "length", ref _ic[803])) % 5D) == 0D) ? V.True : V.False));
}, 1, "", true)), "forEach", ref _ic[805], Fn((V _arrowThis3217, int _argc3210, V S_3216, V _a3213, V _a3214, V _a3215, V[] _rest3211) => {
Tup L_3218 = default;
V WL_3219 = default;
L_3218 = CallT(bbS_38, V.Undef, S_3216);
if (((ToNum(L_3218.Get(3)) - ToNum(L_3218.Get(2))) > 25D)) {
return default;
}
WL_3219 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3216, "col", ref _ic[798]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.6))).V);
Call(ringL_49, V.Undef, WL_3219, S_3216, ((V)(3D)), ((V)(5D)), ((V)(0.6)), ((V)(0.6)));
Call(on_3209, V.Undef, S_3216, Arr(WL_3219));
return default;
}, 1, "", true));
{
V bp_3230 = default;
bp_3230 = GetIdx(InvokeC(InvokeC(InvokeC(InvokeC(o_3205, "filter", ref _ic[814], Fn((V _arrowThis3263, int _argc3256, V S_3262, V _a3259, V _a3260, V _a3261, V[] _rest3257) => {
return ((!(Truthy(GetC(S_3262, "par", ref _ic[812]))) && SEqS(GetC(S_3262, "mat", ref _ic[813]), "fab")) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[815], Fn((V _arrowThis3255, int _argc3248, V S_3254, V _a3251, V _a3252, V _a3253, V[] _rest3249) => {
return NewObj(2).Put("S", S_3254).Put("L", Call(bbS_38, V.Undef, S_3254)).V;
}, 1, "", true)), "filter", ref _ic[816], Fn((V _arrowThis3247, int _argc3240, V b_3246, V _a3243, V _a3244, V _a3245, V[] _rest3241) => {
return (((ToNum(GetIdx(GetC(b_3246, "L", ref _ic[810]), 3D)) - ToNum(GetIdx(GetC(b_3246, "L", ref _ic[811]), 2D))) > 25D) ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[817], Fn((V _arrowThis3239, int _argc3231, V a_3237, V b_3238, V _a3235, V _a3236, V[] _rest3232) => {
return ((V)((System.Math.Abs((ToNum(Add(GetIdx(GetC(a_3237, "L", ref _ic[806]), 0D), GetIdx(GetC(a_3237, "L", ref _ic[807]), 1D))) / 2D)) - System.Math.Abs((ToNum(Add(GetIdx(GetC(b_3238, "L", ref _ic[808]), 0D), GetIdx(GetC(b_3238, "L", ref _ic[809]), 1D))) / 2D)))));
}, 2, "", true)), 0D);
if (Truthy(bp_3230)) {
V TC_3264 = default;
V TH_3265 = default;
V K1_3266 = default;
V K2_3267 = default;
double cx_3268 = 0;
double x0_3269 = 0;
double x1_3270 = 0;
TC_3264 = ((V)("#c9a35a"));
TH_3265 = Call(dec_24, V.Undef, TC_3264);
K1_3266 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3264, ((V)(0.78))), NewObj(1).Put("op", ((V)(0.7))).V);
K2_3267 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, TC_3264, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.55))).V);
cx_3268 = (ToNum(Add(GetIdx(GetC(bp_3230, "L", ref _ic[818]), 0D), GetIdx(GetC(bp_3230, "L", ref _ic[819]), 1D))) / 2D);
x0_3269 = (cx_3268 - 11D);
x1_3270 = (cx_3268 + 11D);
InvokeC(GetC(GetC(bp_3230, "S", ref _ic[830]), "faces", ref _ic[831]), "forEach", ref _ic[832], Fn((V _arrowThis3278, int _argc3271, V F_3277, V _a3274, V _a3275, V _a3276, V[] _rest3272) => {
V xs_3279 = default;
V q_3280 = default;
if (LtN(GetIdx(GetC(F_3277, "n", ref _ic[820]), 1D), (-0.2))) {
return default;
}
xs_3279 = InvokeC(GetC(F_3277, "q", ref _ic[821]), "map", ref _ic[822], Fn((V _arrowThis3288, int _argc3281, V q_3287, V _a3284, V _a3285, V _a3286, V[] _rest3282) => {
return GetIdx(q_3287, 0D);
}, 1, "", true));
if ((LtN(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_3279).V), x0_3269) || GtN(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_3279).V), x1_3270))) {
return default;
}
if ((LtN(GetIdx(GetC(F_3277, "n", ref _ic[823]), 1D), 0.5) && LtN(GetIdx(GetC(F_3277, "n", ref _ic[824]), 2D), 0.2))) {
return default;
}
q_3280 = InvokeC(GetC(F_3277, "q", ref _ic[825]), "map", ref _ic[826], FnTup((V _arrowThis3296, int _argc3289, V p_3295, V _a3292, V _a3293, V _a3294, V[] _rest3290) => {
return new Tup(((V)(Max(x0_3269, Min(x1_3270, ToNum(GetIdx(p_3295, 0D)))))), GetIdx(p_3295, 1D), GetIdx(p_3295, 2D));
}, 1, "", true));
InvokeC(TH_3265, "poly", ref _ic[828], q_3280, GetC(F_3277, "n", ref _ic[827]));
Call(hatch_45, V.Undef, Arr(K1_3266, K2_3267), NewObj(2).Put("q", q_3280).Put("n", GetC(F_3277, "n", ref _ic[829])).V, ((V)((PI_22 / 2D))), ((V)(1.8)), ((V)(0.7)), NewObj(1).Put("sh", ((V)(0.95))).V);
return default;
}, 1, "", true));
Call(on_3209, V.Undef, GetC(bp_3230, "S", ref _ic[833]), Arr(TH_3265, K1_3266, K2_3267));
}
}
return default;
}, 3, "", true)));
roles_80 = Fn((V _arrowThis3305, int _argc3297, V o_3303, V P_3304, V _a3301, V _a3302, V[] _rest3298) => {
return InvokeC(InvokeC(o_3303, "filter", ref _ic[848], Fn((V _arrowThis3326, int _argc3319, V S_3325, V _a3322, V _a3323, V _a3324, V[] _rest3320) => {
return ((((S_3325 is var _t3327 && !Truthy(_t3327) ? _t3327 : GetC(S_3325, "pts", ref _ic[843])) is var _t3328 && !Truthy(_t3328) ? _t3328 : GetC(GetC(S_3325, "pts", ref _ic[844]), "length", ref _ic[845])) is var _t3329 && !Truthy(_t3329) ? _t3329 : (!(Truthy(GetC(S_3325, "par", ref _ic[846]))) ? V.True : V.False)) is var _t3330 && !Truthy(_t3330) ? _t3330 : (!(Truthy(GetC(S_3325, "emit", ref _ic[847]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[849], Fn((V _arrowThis3313, int _argc3306, V S_3312, V _a3309, V _a3310, V _a3311, V[] _rest3307) => {
V L_3314 = default;
double w_3315 = 0;
double h_3316 = 0;
double d_3317 = 0;
V r_3318 = default;
L_3314 = Call(bbS_38, V.Undef, S_3312);
w_3315 = (ToNum(GetIdx(L_3314, 1D)) - ToNum(GetIdx(L_3314, 0D)));
h_3316 = (ToNum(GetIdx(L_3314, 3D)) - ToNum(GetIdx(L_3314, 2D)));
d_3317 = (ToNum(GetIdx(L_3314, 5D)) - ToNum(GetIdx(L_3314, 4D)));
r_3318 = ((V)((((SEq(GetC(S_3312, "col", ref _ic[841]), GetC(P_3304, "aL", ref _ic[842])) && GtN(GetIdx(L_3314, 5D), 15D)) && (h_3316 < 22D)) ? "seat" : (((SEq(GetC(S_3312, "col", ref _ic[839]), GetC(P_3304, "aL", ref _ic[840])) && LtN(GetIdx(L_3314, 5D), 0D)) && (h_3316 > 30D)) ? "back" : (SEq(GetC(S_3312, "col", ref _ic[837]), GetC(P_3304, "a", ref _ic[838])) ? ((((h_3316 < 16D) && (d_3317 > 50D)) && (w_3315 < 34D)) ? "roll" : (((w_3315 < 34D) && (d_3317 > 50D)) ? "arm" : "slab")) : (((((!(Truthy(Call(isFab_52, V.Undef, S_3312, P_3304))) && SEqS(GetC(S_3312, "mat", ref _ic[836]), "fab")) && (w_3315 > 17D)) && (w_3315 < 28D)) && (d_3317 < 11D)) ? "pil" : (((SEqS(GetC(S_3312, "mat", ref _ic[835]), "metal") && LtN(GetIdx(L_3314, 2D), 0.5)) && (w_3315 < 8D)) ? "leg" : (((SEqS(GetC(S_3312, "mat", ref _ic[834]), "metal") && (w_3315 > 40D)) && (h_3316 < 4D)) ? "rail" : ""))))))));
return NewObj(3).Put("S", S_3312).Put("L", L_3314).Put("r", r_3318).V;
return default;
}, 1, "", true));
}, 2, "", true);
UPH_81 = NewObj(5).Put("seat", ((V)(1D))).Put("back", ((V)(1D))).Put("roll", ((V)(1D))).Put("arm", ((V)(1D))).Put("slab", ((V)(1D))).V;
bigF_82 = Fn((V _arrowThis3339, int _argc3331, V F_3337, V a_3338, V _a3335, V _a3336, V[] _rest3332) => {
return (Gt(((V)(System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(Call(fr2_39, V.Undef, F_3337), "P", ref _ic[850])))))), a_3338) ? V.True : V.False);
}, 2, "", true);
fleck_83 = Fn((V _arrowThis3352, int _argc3340, V D1_3346, V D2_3347, V F_3348, V R_3349, V[] _rest3341) => {
V G_3353 = default;
V P2_3354 = default;
V E_3355 = default;
double n_3356 = 0;
V dens_3350 = default;
V r_3351 = default;
dens_3350 = (_argc3340 > 4 ? _rest3341[0] : V.Undef);
r_3351 = (_argc3340 > 5 ? _rest3341[1] : V.Undef);
G_3353 = Call(fr2_39, V.Undef, F_3348);
P2_3354 = Call(shrinkP_41, V.Undef, GetC(G_3353, "P", ref _ic[851]), ((V)(0.92)));
E_3355 = Call(ext2_44, V.Undef, P2_3354);
n_3356 = Min(40D, Round((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_3353, "P", ref _ic[852])))) * ToNum(dens_3350))));
Call(rep_29, V.Undef, ((V)(n_3356)), Fn((V _arrowThis3364, int _argc3357, V k_3363, V _a3360, V _a3361, V _a3362, V[] _rest3358) => {
V q_3365 = default;
q_3365 = Arr(((V)((((ToNum(Call(R_3349, V.Undef)) - 0.5) * 2D) * ToNum(E_3355)))), ((V)((((ToNum(Call(R_3349, V.Undef)) - 0.5) * 2D) * ToNum(E_3355)))));
if (Truthy(Call(inP_43, V.Undef, P2_3354, q_3365))) {
double rr_3366 = 0;
rr_3366 = (ToNum(r_3351) * (0.7 + (ToNum(Call(R_3349, V.Undef)) * 0.6)));
Call(spot_25, V.Undef, (NumTruthy((ToNum(k_3363) % 2D)) ? D2_3347 : D1_3346), InvokeC(G_3353, "at", ref _ic[853], GetIdx(q_3365, 0D), GetIdx(q_3365, 1D)), GetC(G_3353, "n", ref _ic[854]), ((V)(rr_3366)), ((V)((rr_3366 * 0.85))), ((V)(0D)), ((V)(6D)));
}
return default;
}, 1, "", true));
return default;
}, 6, "", true);
WH2_84 = FnTup((V _arrowThis3374, int _argc3367, V G_3373, V _a3370, V _a3371, V _a3372, V[] _rest3368) => {
V xs_3375 = default;
V ys_3376 = default;
xs_3375 = InvokeC(GetC(G_3373, "P", ref _ic[855]), "map", ref _ic[856], Fn((V _arrowThis3384, int _argc3377, V q_3383, V _a3380, V _a3381, V _a3382, V[] _rest3378) => {
return GetIdx(q_3383, 0D);
}, 1, "", true));
ys_3376 = InvokeC(GetC(G_3373, "P", ref _ic[857]), "map", ref _ic[858], Fn((V _arrowThis3392, int _argc3385, V q_3391, V _a3388, V _a3389, V _a3390, V[] _rest3386) => {
return GetIdx(q_3391, 1D);
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_3375).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_3375).V))))), ((V)((ToNum(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_3376).V)) - ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_3376).V))))));
return default;
}, 1, "", true);
crease_85 = Fn((V _arrowThis3406, int _argc3393, V D_3399, V F_3400, V R_3401, V n_3402, V[] _rest3394) => {
V sx_3403 = default;
V sy_3404 = default;
V l_3405 = default;
sx_3403 = (_argc3393 > 4 ? _rest3394[0] : V.Undef);
sy_3404 = (_argc3393 > 5 ? _rest3394[1] : V.Undef);
l_3405 = (_argc3393 > 6 ? _rest3394[2] : V.Undef);
return Call(rep_29, V.Undef, n_3402, Fn((V _arrowThis3413, int _argc3407, V _a3409, V _a3410, V _a3411, V _a3412, V[] _rest3408) => {
double a_3414 = 0;
double b_3415 = 0;
double th_3416 = 0;
double ll_3417 = 0;
a_3414 = ((ToNum(Call(R_3401, V.Undef)) - 0.5) * ToNum(sx_3403));
b_3415 = ((ToNum(Call(R_3401, V.Undef)) - 0.5) * ToNum(sy_3404));
th_3416 = (ToNum(Call(R_3401, V.Undef)) * PI_22);
ll_3417 = (ToNum(l_3405) * (0.6 + (ToNum(Call(R_3401, V.Undef)) * 0.8)));
Call(wavy_46, V.Undef, D_3399, F_3400, FnTup((V _arrowThis3425, int _argc3418, V t_3424, V _a3421, V _a3422, V _a3423, V[] _rest3419) => {
return new Tup(((V)(((a_3414 + ((FdLibm.Cos(th_3416) * ll_3417) * (ToNum(t_3424) - 0.5))) + (FdLibm.Sin((ToNum(t_3424) * PI_22)) * 1.1)))), ((V)((b_3415 + ((FdLibm.Sin(th_3416) * ll_3417) * (ToNum(t_3424) - 0.5))))));
}, 1, "", true), ((V)(10D)), ((V)(0.55)), ((V)(1D)));
return default;
}, 0, "", true));
}, 7, "", true);
frontF_86 = Fn((V _arrowThis3433, int _argc3426, V S_3432, V _a3429, V _a3430, V _a3431, V[] _rest3427) => {
return GetIdx(InvokeC(InvokeC(Call(sides_51, V.Undef, S_3432, ((V)(3D))), "filter", ref _ic[862], Fn((V _arrowThis3450, int _argc3443, V F_3449, V _a3446, V _a3447, V _a3448, V[] _rest3444) => {
return (GtN(GetIdx(GetC(F_3449, "n", ref _ic[861]), 2D), 0.7) ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[863], Fn((V _arrowThis3442, int _argc3434, V a_3440, V b_3441, V _a3438, V _a3439, V[] _rest3435) => {
return ((V)((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(Call(fr2_39, V.Undef, b_3441), "P", ref _ic[859])))) - System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(Call(fr2_39, V.Undef, a_3440), "P", ref _ic[860])))))));
}, 2, "", true)), 0D);
}, 1, "", true);
stitchRing_87 = Fn((V _arrowThis3462, int _argc3451, V D_3457, V S_3458, V k_3459, V nr_3460, V[] _rest3452) => {
double n_3463 = 0;
V RG_3464 = default;
V c_3465 = default;
V w_3461 = default;
w_3461 = (_argc3451 > 4 ? _rest3452[0] : V.Undef);
n_3463 = (ToNum(GetC(GetC(S_3458, "pts", ref _ic[864]), "length", ref _ic[865])) / ToNum(nr_3460));
RG_3464 = InvokeC(GetC(S_3458, "pts", ref _ic[866]), "slice", ref _ic[867], ((V)((ToNum(k_3459) * n_3463))), ((V)((ToNum(Add(k_3459, ((V)(1D)))) * n_3463))));
c_3465 = InvokeC(RG_3464, "reduce", ref _ic[869], FnTup((V _arrowThis3474, int _argc3466, V a_3472, V p_3473, V _a3470, V _a3471, V[] _rest3467) => {
return CallT(add_30, V.Undef, a_3472, Call(mul_32, V.Undef, p_3473, ((V)((1D / ToNum(GetC(RG_3464, "length", ref _ic[868])))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
{
double i_3475 = 0;
i_3475 = 0D;
while (true) {
if (!((i_3475 < n_3463))) break;
V p_3477 = default;
V q_3478 = default;
V nn_3479 = default;
p_3477 = GetIdx(RG_3464, i_3475);
q_3478 = GetIdx(RG_3464, ((i_3475 + 1D) % n_3463));
nn_3479 = Call(nz_35, V.Undef, Call(sub_31, V.Undef, p_3477, c_3465));
InvokeC(D_3457, "line", ref _ic[870], Arr(Call(add_30, V.Undef, p_3477, Call(mul_32, V.Undef, nn_3479, ((V)(0.15)))), Call(add_30, V.Undef, q_3478, Call(mul_32, V.Undef, nn_3479, ((V)(0.15))))), nn_3479, (w_3461 is var _t3480 && Truthy(_t3480) ? _t3480 : ((V)(0.22))));
i_3475 = (i_3475 + 2D);
}
}
return default;
}, 5, "", true);
sideOf_88 = Fn((V _arrowThis3488, int _argc3481, V b_3487, V _a3484, V _a3485, V _a3486, V[] _rest3482) => {
return ((V)(Sign(ToNum(Add(GetIdx(GetC(b_3487, "L", ref _ic[871]), 0D), GetIdx(GetC(b_3487, "L", ref _ic[872]), 1D))))));
}, 1, "", true);
armThrow_89 = Fn((V _arrowThis3500, int _argc3489, V o_3495, V B_3496, V sg_3497, V TC_3498, V[] _rest3490) => {
V on_3501 = default;
V roll_3502 = default;
V S_3503 = default;
V L_3504 = default;
double zc_3505 = 0;
double z0_3506 = 0;
double z1_3507 = 0;
V TH_3508 = default;
V K1_3509 = default;
V ab_3510 = default;
V x_3511 = default;
V y1_3512 = default;
double y0_3513 = 0;
V wv_3514 = default;
V nn_3515 = default;
V Q_3516 = default;
V T2_3517 = default;
V K2_3518 = default;
V FD_3519 = default;
V FR_3520 = default;
V wk_3499 = default;
wk_3499 = (_argc3489 > 4 ? _rest3490[0] : V.Undef);
on_3501 = Call(glue_27, V.Undef, o_3495);
roll_3502 = InvokeC(B_3496, "find", ref _ic[874], Fn((V _arrowThis3528, int _argc3521, V b_3527, V _a3524, V _a3525, V _a3526, V[] _rest3522) => {
return ((SEqS(GetC(b_3527, "r", ref _ic[873]), "roll") && SEq(Call(sideOf_88, V.Undef, b_3527), sg_3497)) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(roll_3502))) {
return default;
}
{ V _t3529 = roll_3502;
if (_t3529.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3529));
{ V _t3530 = Get(_t3529, "S");
S_3503 = _t3530; }
{ V _t3531 = Get(_t3529, "L");
L_3504 = _t3531; } }
zc_3505 = (ToNum(Add(GetIdx(L_3504, 4D), GetIdx(L_3504, 5D))) / 2D);
z0_3506 = (zc_3505 - 2D);
z1_3507 = (zc_3505 + 20D);
TH_3508 = Call(dec_24, V.Undef, TC_3498);
K1_3509 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3498, ((V)(0.8))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(GetC(S_3503, "faces", ref _ic[886]), "forEach", ref _ic[887], Fn((V _arrowThis3539, int _argc3532, V F_3538, V _a3535, V _a3536, V _a3537, V[] _rest3533) => {
V zs_3540 = default;
V q_3541 = default;
if (Truthy(GetC(F_3538, "cap", ref _ic[875]))) {
return default;
}
zs_3540 = InvokeC(GetC(F_3538, "q", ref _ic[876]), "map", ref _ic[877], Fn((V _arrowThis3549, int _argc3542, V q_3548, V _a3545, V _a3546, V _a3547, V[] _rest3543) => {
return GetIdx(q_3548, 2D);
}, 1, "", true));
if (((LtN(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(zs_3540).V), z0_3506) || GtN(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(zs_3540).V), z1_3507)) || ((ToNum(GetIdx(GetC(F_3538, "n", ref _ic[878]), 0D)) * ToNum(sg_3497)) < (-0.3)))) {
return default;
}
q_3541 = InvokeC(GetC(F_3538, "q", ref _ic[879]), "map", ref _ic[880], FnTup((V _arrowThis3557, int _argc3550, V p_3556, V _a3553, V _a3554, V _a3555, V[] _rest3551) => {
return new Tup(GetIdx(p_3556, 0D), GetIdx(p_3556, 1D), ((V)(Max(z0_3506, Min(z1_3507, ToNum(GetIdx(p_3556, 2D)))))));
}, 1, "", true));
if (((System.Math.Abs((ToNum(GetIdx(GetIdx(q_3541, 0D), 2D)) - ToNum(GetIdx(GetIdx(q_3541, 3D), 2D)))) + System.Math.Abs((ToNum(GetIdx(GetIdx(q_3541, 1D), 2D)) - ToNum(GetIdx(GetIdx(q_3541, 2D), 2D))))) < 0.5)) {
return default;
}
InvokeC(TH_3508, "poly", ref _ic[882], q_3541, GetC(F_3538, "n", ref _ic[881]));
if (SEqS(wk_3499, "fur")) {
Call(dots_48, V.Undef, K1_3509, NewObj(2).Put("q", q_3541).Put("n", GetC(F_3538, "n", ref _ic[883])).V, ((V)(1.3)), ((V)(0.55)), NewObj(3).Put("sh", ((V)(0.97))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
} else {
if (Truthy(wk_3499)) {
Call(hatch_45, V.Undef, K1_3509, NewObj(2).Put("q", q_3541).Put("n", GetC(F_3538, "n", ref _ic[884])).V, ((V)(0D)), ((V)(1.7)), ((V)(0.35)), NewObj(1).Put("sh", ((V)(0.97))).V);
Call(hatch_45, V.Undef, K1_3509, NewObj(2).Put("q", q_3541).Put("n", GetC(F_3538, "n", ref _ic[885])).V, ((V)((PI_22 / 2D))), ((V)(1.7)), ((V)(0.35)), NewObj(1).Put("sh", ((V)(0.97))).V);
}
}
return default;
}, 1, "", true));
Call(on_3501, V.Undef, S_3503, Arr(TH_3508, K1_3509));
ab_3510 = InvokeC(B_3496, "find", ref _ic[889], Fn((V _arrowThis3565, int _argc3558, V b_3564, V _a3561, V _a3562, V _a3563, V[] _rest3559) => {
return ((SEqS(GetC(b_3564, "r", ref _ic[888]), "arm") && SEq(Call(sideOf_88, V.Undef, b_3564), sg_3497)) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(ab_3510))) {
return default;
}
x_3511 = (LtN(sg_3497, 0D) ? GetIdx(GetC(ab_3510, "L", ref _ic[890]), 0D) : GetIdx(GetC(ab_3510, "L", ref _ic[891]), 1D));
y1_3512 = GetIdx(GetC(ab_3510, "L", ref _ic[892]), 3D);
y0_3513 = (ToNum(y1_3512) - 18D);
wv_3514 = Fn((V _arrowThis3573, int _argc3566, V z_3572, V _a3569, V _a3570, V _a3571, V[] _rest3567) => {
return ((V)((y0_3513 + (FdLibm.Sin((ToNum(z_3572) * 0.7)) * 1.2))));
}, 1, "", true);
nn_3515 = Arr(sg_3497, ((V)(0D)), ((V)(0D)));
Q_3516 = Arr(Arr(x_3511, y1_3512, ((V)(z0_3506))), Arr(x_3511, y1_3512, ((V)(z1_3507))), Arr(x_3511, Call(wv_3514, V.Undef, ((V)(z1_3507))), ((V)((z1_3507 - 1.5)))), Arr(x_3511, Call(wv_3514, V.Undef, ((V)(z0_3506))), ((V)((z0_3506 + 1.5)))));
T2_3517 = Call(dec_24, V.Undef, TC_3498);
K2_3518 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3498, ((V)(0.8))), NewObj(1).Put("op", ((V)(0.5))).V);
FD_3519 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3498, ((V)(0.72))), NewObj(1).Put("op", ((V)(0.45))).V);
FR_3520 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3498, ((V)(0.86))));
InvokeC(T2_3517, "poly", ref _ic[893], Q_3516, nn_3515);
if (SEqS(wk_3499, "fur")) {
Call(dots_48, V.Undef, K2_3518, NewObj(2).Put("q", Q_3516).Put("n", nn_3515).V, ((V)(1.3)), ((V)(0.55)), NewObj(3).Put("sh", ((V)(0.96))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
} else {
if (Truthy(wk_3499)) {
Call(hatch_45, V.Undef, K2_3518, NewObj(2).Put("q", Q_3516).Put("n", nn_3515).V, ((V)(0D)), ((V)(1.7)), ((V)(0.35)), NewObj(1).Put("sh", ((V)(0.96))).V);
Call(hatch_45, V.Undef, K2_3518, NewObj(2).Put("q", Q_3516).Put("n", nn_3515).V, ((V)((PI_22 / 2D))), ((V)(1.7)), ((V)(0.35)), NewObj(1).Put("sh", ((V)(0.96))).V);
}
}
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis3581, int _argc3574, V i_3580, V _a3577, V _a3578, V _a3579, V[] _rest3575) => {
double z_3582 = 0;
z_3582 = ((z0_3506 + 3D) + ((ToNum(i_3580) * ((z1_3507 - z0_3506) - 6D)) / 4D));
InvokeC(FD_3519, "line", ref _ic[894], Arr(Arr(x_3511, ((V)((ToNum(y1_3512) - 1D))), ((V)(z_3582))), Arr(x_3511, Add(Call(wv_3514, V.Undef, ((V)(z_3582))), ((V)(1.5))), ((V)(z_3582)))), nn_3515, ((V)(0.5)));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(13D)), Fn((V _arrowThis3590, int _argc3583, V i_3589, V _a3586, V _a3587, V _a3588, V[] _rest3584) => {
double z_3591 = 0;
z_3591 = ((z0_3506 + 2D) + ((ToNum(i_3589) * ((z1_3507 - z0_3506) - 4D)) / 12D));
InvokeC(FR_3520, "line", ref _ic[895], Arr(Arr(x_3511, Add(Call(wv_3514, V.Undef, ((V)(z_3591))), ((V)(0.4))), ((V)(z_3591))), Arr(x_3511, ((V)((ToNum(Call(wv_3514, V.Undef, ((V)(z_3591)))) - 2.4))), ((V)((z_3591 + 0.2))))), nn_3515, ((V)(0.4)));
return default;
}, 1, "", true));
Call(on_3501, V.Undef, GetC(ab_3510, "S", ref _ic[896]), Arr(T2_3517, K2_3518, FD_3519, FR_3520));
return default;
}, 5, "", true);
rsWrap_90 = Fn((V _arrowThis3600, int _argc3592, V S_3598, V f_3599, V _a3596, V _a3597, V[] _rest3593) => {
V B_3601 = default;
V D_3602 = default;
B_3601 = InvokeC(N_21, "rsofa", ref _ic[897], S_3598);
D_3602 = Object_assign(NewObj(0).V, B_3601);
Set(D_3602, "build", Fn((V _arrowThis3610, int _argc3603, V P_3609, V _a3606, V _a3607, V _a3608, V[] _rest3604) => {
V o_3611 = default;
o_3611 = InvokeC(B_3601, "build", ref _ic[898], P_3609);
Call(f_3599, V.Undef, o_3611, P_3609);
return o_3611;
return default;
}, 1, "", true));
Set(D_3602, "layers", InvokeC(Call(splitL_54, V.Undef, B_3601), "map", ref _ic[900], Fn((V _arrowThis3620, int _argc3612, V L_3618, V i_3619, V _a3616, V _a3617, V[] _rest3613) => {
return Object_assign(NewObj(0).V, L_3618, NewObj(1).Put("build", Fn((V _arrowThis3628, int _argc3621, V P_3627, V _a3624, V _a3625, V _a3626, V[] _rest3622) => {
V o_3629 = default;
o_3629 = InvokeC(L_3618, "build", ref _ic[899], P_3627);
Call(f_3599, V.Undef, o_3629, P_3627, i_3619);
return o_3629;
return default;
}, 1, "build", true)).V);
}, 2, "", true)));
return D_3602;
return default;
}, 2, "", true);
plaidTex_91 = Fn((V _arrowThis3639, int _argc3630, V o_3636, V P_3637, V li_3638, V _a3635, V[] _rest3631) => {
V on_3640 = default;
V R_3641 = default;
V B_3642 = default;
V seats_3643 = default;
V backs_3644 = default;
on_3640 = Call(glue_27, V.Undef, o_3636);
R_3641 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("pl25").V((li_3638.IsNullish ? ((V)("m")) : li_3638)).End())));
B_3642 = Call(roles_80, V.Undef, o_3636, P_3637);
InvokeC(B_3642, "forEach", ref _ic[921], Fn((V _arrowThis3655, int _argc3645, V _a3647, V _a3648, V _a3649, V _a3650, V[] _rest3646) => {
V DK_3656 = default;
V LT_3657 = default;
V AC_3658 = default;
V PF_3659 = default;
V Ls_3660 = default;
V S_3652 = default;
V r_3654 = default;
if (_a3647.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a3647));
{ V _t3651 = Get(_a3647, "S");
S_3652 = _t3651; }
{ V _t3653 = Get(_a3647, "r");
r_3654 = _t3653; }
if (!(Truthy(GetK(UPH_81, r_3654)))) {
return default;
}
DK_3656 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, Call(shade_18, V.Undef, GetC(S_3652, "col", ref _ic[901]), ((V)(0.55))), ((V)("#2f4a36")), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.42))).V);
LT_3657 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3652, "col", ref _ic[902]), ((V)("#fff3d6")), ((V)(0.6))), NewObj(1).Put("op", ((V)(0.5))).V);
AC_3658 = Call(dec_24, V.Undef, ((V)("#e7b648")), NewObj(1).Put("op", ((V)(0.55))).V);
PF_3659 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3652, "col", ref _ic[903]), ((V)("#ffffff")), ((V)(0.45))), NewObj(1).Put("op", ((V)(0.32))).V);
InvokeC(GetC(S_3652, "faces", ref _ic[906]), "forEach", ref _ic[907], Fn((V _arrowThis3668, int _argc3661, V F_3667, V _a3664, V _a3665, V _a3666, V[] _rest3662) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_3667, ((V)(5D)))))) {
return default;
}
InvokeC(Arr(((V)(0D)), ((V)((PI_22 / 2D)))), "forEach", ref _ic[904], Fn((V _arrowThis3676, int _argc3669, V a_3675, V _a3672, V _a3673, V _a3674, V[] _rest3670) => {
Call(hatch_45, V.Undef, DK_3656, F_3667, a_3675, ((V)(9D)), ((V)(2.8)), NewObj(1).Put("sh", ((V)(0.99))).V);
Call(hatch_45, V.Undef, LT_3657, F_3667, a_3675, ((V)(9D)), ((V)(0.35)), NewObj(2).Put("sh", ((V)(0.99))).Put("ph", ((V)(4.5))).V);
Call(hatch_45, V.Undef, AC_3658, F_3667, a_3675, ((V)(18D)), ((V)(0.3)), NewObj(2).Put("sh", ((V)(0.99))).Put("ph", ((V)(1.2))).V);
return default;
}, 1, "", true));
if (Truthy((Call(bigF_82, V.Undef, F_3667, ((V)(40D))) is var _t3677 && !Truthy(_t3677) ? _t3677 : (GtN(GetIdx(GetC(F_3667, "n", ref _ic[905]), 1D), (-0.2)) ? V.True : V.False)))) {
Call(fleck_83, V.Undef, PF_3659, PF_3659, F_3667, R_3641, ((V)(0.05)), ((V)(0.35)));
}
return default;
}, 1, "", true));
Ls_3660 = Arr(DK_3656, LT_3657, AC_3658, PF_3659);
if (SEqS(r_3654, "seat")) {
V HL_3678 = default;
V DN_3679 = default;
V CR_3680 = default;
V fc_3681 = default;
HL_3678 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3652, "col", ref _ic[908]), ((V)("#ffffff")), ((V)(0.35))), NewObj(1).Put("op", ((V)(0.16))).V);
DN_3679 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3652, "col", ref _ic[909]), ((V)(0.6))), NewObj(1).Put("op", ((V)(0.22))).V);
CR_3680 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3652, "col", ref _ic[910]), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.45))).V);
InvokeC(Call(caps_50, V.Undef, S_3652, ((V)(2D))), "forEach", ref _ic[919], Fn((V _arrowThis3689, int _argc3682, V F_3688, V _a3685, V _a3686, V _a3687, V[] _rest3683) => {
V G_3690 = default;
G_3690 = Call(fr2_39, V.Undef, F_3688);
Call(spot_25, V.Undef, HL_3678, InvokeC(G_3690, "at", ref _ic[911], ((V)((-9D))), ((V)(6D))), GetC(G_3690, "n", ref _ic[912]), ((V)(11D)), ((V)(9D)), ((V)(0.3)), ((V)(14D)));
Call(spot_25, V.Undef, HL_3678, InvokeC(G_3690, "at", ref _ic[913], ((V)(10D)), ((V)((-8D)))), GetC(G_3690, "n", ref _ic[914]), ((V)(9D)), ((V)(8D)), ((V)((-0.4))), ((V)(14D)));
Call(spot_25, V.Undef, DN_3679, InvokeC(G_3690, "at", ref _ic[915], ((V)(2D)), ((V)((-1D)))), GetC(G_3690, "n", ref _ic[916]), ((V)(8D)), ((V)(6D)), ((V)(0.2)), ((V)(12D)));
Call(spot_25, V.Undef, DN_3679, InvokeC(G_3690, "at", ref _ic[917], ((V)(2D)), ((V)((-1D)))), GetC(G_3690, "n", ref _ic[918]), ((V)(4D)), ((V)(3D)), ((V)(0.2)), ((V)(10D)));
Call(crease_85, V.Undef, CR_3680, F_3688, R_3641, ((V)(5D)), ((V)(34D)), ((V)(36D)), ((V)(7D)));
return default;
}, 1, "", true));
fc_3681 = Call(frontF_86, V.Undef, S_3652);
if (Truthy(fc_3681)) {
Call(wavy_46, V.Undef, CR_3680, fc_3681, FnTup((V _arrowThis3699, int _argc3691, V t_3697, V G_3698, V _a3695, V _a3696, V[] _rest3692) => {
V W_3700 = default;
V H_3701 = default;
{ Tup _t3702 = CallT(WH2_84, V.Undef, G_3698).Listed();
W_3700 = _t3702.Get(0);
H_3701 = _t3702.Get(1);
}
return new Tup(((V)((((-ToNum(W_3700)) / 2D) + (ToNum(W_3700) * ToNum(t_3697))))), ((V)(((ToNum(H_3701) * 0.32) - ((FdLibm.Sin((ToNum(t_3697) * PI_22)) * ToNum(H_3701)) * 0.18)))));
return default;
}, 2, "", true), ((V)(16D)), ((V)(0.5)), ((V)(1D)));
}
InvokeC(Ls_3660, "push", ref _ic[920], HL_3678, DN_3679, CR_3680);
}
Call(on_3640, V.Undef, S_3652, Ls_3660);
return default;
}, 1, "", true));
seats_3643 = InvokeC(InvokeC(B_3642, "filter", ref _ic[925], Fn((V _arrowThis3719, int _argc3712, V b_3718, V _a3715, V _a3716, V _a3717, V[] _rest3713) => {
return (SEqS(GetC(b_3718, "r", ref _ic[924]), "seat") ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[926], Fn((V _arrowThis3711, int _argc3703, V a_3709, V b_3710, V _a3707, V _a3708, V[] _rest3704) => {
return ((V)((ToNum(GetIdx(GetC(a_3709, "L", ref _ic[922]), 0D)) - ToNum(GetIdx(GetC(b_3710, "L", ref _ic[923]), 0D)))));
}, 2, "", true));
backs_3644 = InvokeC(InvokeC(B_3642, "filter", ref _ic[930], Fn((V _arrowThis3736, int _argc3729, V b_3735, V _a3732, V _a3733, V _a3734, V[] _rest3730) => {
return (SEqS(GetC(b_3735, "r", ref _ic[929]), "back") ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[931], Fn((V _arrowThis3728, int _argc3720, V a_3726, V b_3727, V _a3724, V _a3725, V[] _rest3721) => {
return ((V)((ToNum(GetIdx(GetC(a_3726, "L", ref _ic[927]), 0D)) - ToNum(GetIdx(GetC(b_3727, "L", ref _ic[928]), 0D)))));
}, 2, "", true));
if (Truthy(GetC(seats_3643, "length", ref _ic[932]))) {
V sl_3737 = default;
V fc_3738 = default;
V sr_3739 = default;
V fr_3740 = default;
sl_3737 = GetIdx(seats_3643, 0D);
fc_3738 = Call(frontF_86, V.Undef, GetC(sl_3737, "S", ref _ic[933]));
if (Truthy(fc_3738)) {
V G_3741 = default;
V W_3742 = default;
double x0_3743 = 0;
V HO_3744 = default;
V SP_3745 = default;
V FY_3746 = default;
G_3741 = Call(fr2_39, V.Undef, fc_3738);
{ Tup _t3747 = CallT(WH2_84, V.Undef, G_3741).Listed();
W_3742 = _t3747.Get(0);
}
x0_3743 = ((ToNum(W_3742) / 2D) - 8D);
HO_3744 = Call(dec_24, V.Undef, ((V)("#3a2a20")), NewObj(1).Put("op", ((V)(0.85))).V);
SP_3745 = Call(dec_24, V.Undef, ((V)("#c3c8cc")), NewObj(1).Put("shine", ((V)(1D))).V);
FY_3746 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(GetC(sl_3737, "S", ref _ic[934]), "col", ref _ic[935]), ((V)("#fff3d6")), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.8))).V);
Call(spot_25, V.Undef, HO_3744, InvokeC(G_3741, "at", ref _ic[936], ((V)(x0_3743)), ((V)(0.5))), GetC(G_3741, "n", ref _ic[937]), ((V)(2.2)), ((V)(1.3)), ((V)(0D)), ((V)(10D)));
InvokeC(SP_3745, "line", ref _ic[940], Call(rep_29, V.Undef, ((V)(25D)), Fn((V _arrowThis3755, int _argc3748, V i_3754, V _a3751, V _a3752, V _a3753, V[] _rest3749) => {
double t_3756 = 0;
t_3756 = (ToNum(i_3754) / 24D);
return InvokeC(G_3741, "at", ref _ic[938], ((V)(((x0_3743 + (FdLibm.Sin(((t_3756 * PI_22) * 6D)) * 1.3)) + ((t_3756 - 0.5) * 1.2)))), ((V)(((0.5 + (t_3756 * 1.4)) + (FdLibm.Cos(((t_3756 * PI_22) * 6D)) * 0.55)))));
return default;
}, 1, "", true)), GetC(G_3741, "n", ref _ic[939]), ((V)(0.32)));
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis3764, int _argc3757, V i_3763, V _a3760, V _a3761, V _a3762, V[] _rest3758) => {
double a_3765 = 0;
a_3765 = (((ToNum(i_3763) / 6D) * 2D) * PI_22);
InvokeC(FY_3746, "line", ref _ic[944], Arr(InvokeC(G_3741, "at", ref _ic[941], ((V)((x0_3743 + (FdLibm.Cos(a_3765) * 2D)))), ((V)((0.5 + (FdLibm.Sin(a_3765) * 1.2))))), InvokeC(G_3741, "at", ref _ic[942], ((V)((x0_3743 + (FdLibm.Cos(a_3765) * 3D)))), ((V)((0.5 + (FdLibm.Sin(a_3765) * 1.8)))))), GetC(G_3741, "n", ref _ic[943]), ((V)(0.22)));
return default;
}, 1, "", true));
Call(on_3640, V.Undef, GetC(sl_3737, "S", ref _ic[945]), Arr(HO_3744, SP_3745, FY_3746));
}
sr_3739 = GetIdx(seats_3643, (ToNum(GetC(seats_3643, "length", ref _ic[946])) - 1D));
fr_3740 = Call(frontF_86, V.Undef, GetC(sr_3739, "S", ref _ic[947]));
if (Truthy((fr_3740 is var _t3766 && !Truthy(_t3766) ? _t3766 : (!SEq(sr_3739, sl_3737) ? V.True : V.False)))) {
V G_3767 = default;
V TP_3768 = default;
V TL_3769 = default;
V TE_3770 = default;
G_3767 = Call(fr2_39, V.Undef, fr_3740);
TP_3768 = Call(dec_24, V.Undef, ((V)("#b9bec4")));
TL_3769 = Call(dec_24, V.Undef, ((V)("#e8ecef")), NewObj(1).Put("op", ((V)(0.6))).V);
TE_3770 = Call(dec_24, V.Undef, ((V)("#80868c")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Arr(((V)(0.55)), ((V)((-0.55)))), "forEach", ref _ic[956], Fn((V _arrowThis3778, int _argc3771, V a_3777, V _a3774, V _a3775, V _a3776, V[] _rest3772) => {
double c_3779 = 0;
double s_3780 = 0;
V Q_3781 = default;
c_3779 = FdLibm.Cos(ToNum(a_3777));
s_3780 = FdLibm.Sin(ToNum(a_3777));
Q_3781 = InvokeC(Arr(Arr(((V)((-5.5))), ((V)((-1.3)))), Arr(((V)(5.5)), ((V)((-1.3)))), Arr(((V)(5.8)), ((V)(1.3))), Arr(((V)((-5.2))), ((V)(1.3)))), "map", ref _ic[949], Fn((V _arrowThis3793, int _argc3782, V _a3784, V _a3785, V _a3786, V _a3787, V[] _rest3783) => {
V x_3790 = default;
V y_3792 = default;
{ V _t3788 = ListOf(_a3784);
{ V _t3789 = GetIdx(_t3788, 0D);
x_3790 = _t3789; }
{ V _t3791 = GetIdx(_t3788, 1D);
y_3792 = _t3791; }
}
return InvokeC(G_3767, "at", ref _ic[948], ((V)((((-6D) + (ToNum(x_3790) * c_3779)) - (ToNum(y_3792) * s_3780)))), ((V)(((0.3 + (ToNum(x_3790) * s_3780)) + (ToNum(y_3792) * c_3779)))));
}, 1, "", true));
InvokeC(TP_3768, "poly", ref _ic[951], Q_3781, GetC(G_3767, "n", ref _ic[950]));
InvokeC(TL_3769, "line", ref _ic[953], Arr(GetIdx(Q_3781, 3D), GetIdx(Q_3781, 2D)), GetC(G_3767, "n", ref _ic[952]), ((V)(0.25)));
InvokeC(TE_3770, "line", ref _ic[955], Arr(GetIdx(Q_3781, 1D), GetIdx(Q_3781, 2D)), GetC(G_3767, "n", ref _ic[954]), ((V)(0.2)));
return default;
}, 1, "", true));
Call(on_3640, V.Undef, GetC(sr_3739, "S", ref _ic[957]), Arr(TP_3768, TL_3769, TE_3770));
}
if (!SEq(sr_3739, sl_3737)) {
V CF_3794 = default;
V CS_3795 = default;
CF_3794 = Call(dec_24, V.Undef, ((V)("#6b3f22")), NewObj(1).Put("op", ((V)(0.45))).V);
CS_3795 = Call(dec_24, V.Undef, ((V)("#7a4a2a")), NewObj(1).Put("op", ((V)(0.14))).V);
InvokeC(Call(caps_50, V.Undef, GetC(sr_3739, "S", ref _ic[963]), ((V)(2D))), "forEach", ref _ic[964], Fn((V _arrowThis3803, int _argc3796, V F_3802, V _a3799, V _a3800, V _a3801, V[] _rest3797) => {
V G_3804 = default;
G_3804 = Call(fr2_39, V.Undef, F_3802);
InvokeC(CF_3794, "line", ref _ic[960], Call(rep_29, V.Undef, ((V)(23D)), Fn((V _arrowThis3812, int _argc3805, V i_3811, V _a3808, V _a3809, V _a3810, V[] _rest3806) => {
double a_3813 = 0;
a_3813 = ((((ToNum(i_3811) / 22D) * 2D) * PI_22) * 0.9);
return InvokeC(G_3804, "at", ref _ic[958], ((V)((9D + (FdLibm.Cos(a_3813) * 3.2)))), ((V)((10D + (FdLibm.Sin(a_3813) * 2.8)))));
return default;
}, 1, "", true)), GetC(G_3804, "n", ref _ic[959]), ((V)(0.45)));
Call(spot_25, V.Undef, CS_3795, InvokeC(G_3804, "at", ref _ic[961], ((V)(9.5)), ((V)(9.6))), GetC(G_3804, "n", ref _ic[962]), ((V)(3D)), ((V)(2.6)), ((V)(0D)), ((V)(10D)));
return default;
}, 1, "", true));
Call(on_3640, V.Undef, GetC(sr_3739, "S", ref _ic[965]), Arr(CF_3794, CS_3795));
}
}
if (Truthy(GetC(backs_3644, "length", ref _ic[966]))) {
V bl_3814 = default;
V CD_3815 = default;
V CW_3816 = default;
V SN_3817 = default;
bl_3814 = GetIdx(backs_3644, 0D);
CD_3815 = Call(dec_24, V.Undef, ((V)("#c98f3a")));
CW_3816 = Call(dec_24, V.Undef, ((V)("#9a6a26")), NewObj(1).Put("op", ((V)(0.55))).V);
SN_3817 = Call(dec_24, V.Undef, ((V)("#f4ead2")), NewObj(1).Put("op", ((V)(0.9))).V);
InvokeC(Call(caps_50, V.Undef, GetC(bl_3814, "S", ref _ic[974]), ((V)(2D))), "forEach", ref _ic[975], Fn((V _arrowThis3825, int _argc3818, V F_3824, V _a3821, V _a3822, V _a3823, V[] _rest3819) => {
V G_3826 = default;
V Q_3827 = default;
G_3826 = Call(fr2_39, V.Undef, F_3824);
Q_3827 = InvokeC(Arr(Arr(((V)((-13D))), ((V)(1D))), Arr(((V)((-4D))), ((V)(1.6))), Arr(((V)((-4.4))), ((V)(10D))), Arr(((V)((-13.4))), ((V)(9.4)))), "map", ref _ic[968], Fn((V _arrowThis3839, int _argc3828, V _a3830, V _a3831, V _a3832, V _a3833, V[] _rest3829) => {
V a_3836 = default;
V b_3838 = default;
{ V _t3834 = ListOf(_a3830);
{ V _t3835 = GetIdx(_t3834, 0D);
a_3836 = _t3835; }
{ V _t3837 = GetIdx(_t3834, 1D);
b_3838 = _t3837; }
}
return InvokeC(G_3826, "at", ref _ic[967], a_3836, b_3838);
}, 1, "", true));
InvokeC(CD_3815, "poly", ref _ic[970], Q_3827, GetC(G_3826, "n", ref _ic[969]));
Call(hatch_45, V.Undef, CW_3816, NewObj(2).Put("q", Q_3827).Put("n", GetC(G_3826, "n", ref _ic[971])).V, ((V)((PI_22 / 2D))), ((V)(1D)), ((V)(0.3)), NewObj(1).Put("sh", ((V)(0.92))).V);
Call(rep_29, V.Undef, ((V)(4D)), Fn((V _arrowThis3847, int _argc3840, V e_3846, V _a3843, V _a3844, V _a3845, V[] _rest3841) => {
V A_3848 = default;
V Bq_3849 = default;
A_3848 = GetK(Q_3827, e_3846);
Bq_3849 = GetIdx(Q_3827, (ToNum(Add(e_3846, ((V)(1D)))) % 4D));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis3857, int _argc3850, V k_3856, V _a3853, V _a3854, V _a3855, V[] _rest3851) => {
double t0_3858 = 0;
double t1_3859 = 0;
t0_3858 = (ToNum(Add(k_3856, ((V)(0.2)))) / 5D);
t1_3859 = (ToNum(Add(k_3856, ((V)(0.6)))) / 5D);
InvokeC(SN_3817, "line", ref _ic[973], Arr(Call(add_30, V.Undef, A_3848, Call(mul_32, V.Undef, Call(sub_31, V.Undef, Bq_3849, A_3848), ((V)(t0_3858)))), Call(add_30, V.Undef, A_3848, Call(mul_32, V.Undef, Call(sub_31, V.Undef, Bq_3849, A_3848), ((V)(t1_3859))))), GetC(G_3826, "n", ref _ic[972]), ((V)(0.28)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_3640, V.Undef, GetC(bl_3814, "S", ref _ic[976]), Arr(CD_3815, CW_3816, SN_3817));
}
InvokeC(InvokeC(B_3642, "filter", ref _ic[990], Fn((V _arrowThis3905, int _argc3898, V b_3904, V _a3901, V _a3902, V _a3903, V[] _rest3899) => {
return ((SEqS(GetC(b_3904, "r", ref _ic[989]), "roll") && GtN(Call(sideOf_88, V.Undef, b_3904), 0D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[991], Fn((V _arrowThis3868, int _argc3860, V _a3862, V _a3863, V _a3864, V _a3865, V[] _rest3861) => {
V TB_3869 = default;
V TF_3870 = default;
V S_3867 = default;
if (_a3862.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a3862));
{ V _t3866 = Get(_a3862, "S");
S_3867 = _t3866; }
TB_3869 = Call(dec_24, V.Undef, ((V)("#efe2c4")), NewObj(1).Put("op", ((V)(0.42))).V);
TF_3870 = Call(dec_24, V.Undef, ((V)("#8a6a48")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(GetC(S_3867, "faces", ref _ic[987]), "forEach", ref _ic[988], Fn((V _arrowThis3878, int _argc3871, V F_3877, V _a3874, V _a3875, V _a3876, V[] _rest3872) => {
V zs_3879 = default;
V G_3880 = default;
if (Truthy((GetC(F_3877, "cap", ref _ic[977]) is var _t3881 && Truthy(_t3881) ? _t3881 : (LtN(GetIdx(GetC(F_3877, "n", ref _ic[978]), 1D), 0.8) ? V.True : V.False)))) {
return default;
}
zs_3879 = InvokeC(GetC(F_3877, "q", ref _ic[979]), "map", ref _ic[980], Fn((V _arrowThis3889, int _argc3882, V q_3888, V _a3885, V _a3886, V _a3887, V[] _rest3883) => {
return GetIdx(q_3888, 2D);
}, 1, "", true));
if ((LtN(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(zs_3879).V), 10D) || GtN(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(zs_3879).V), 34D))) {
return default;
}
G_3880 = Call(fr2_39, V.Undef, F_3877);
Call(spot_25, V.Undef, TB_3869, InvokeC(G_3880, "at", ref _ic[981], ((V)(0D)), ((V)(0D))), GetC(G_3880, "n", ref _ic[982]), ((V)(3.5)), ((V)(5.5)), ((V)(0.1)), ((V)(12D)));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis3897, int _argc3890, V i_3896, V _a3893, V _a3894, V _a3895, V[] _rest3891) => {
return InvokeC(TF_3870, "line", ref _ic[986], Arr(InvokeC(G_3880, "at", ref _ic[983], Add(((V)((-2D))), i_3896), ((V)((-3D)))), InvokeC(G_3880, "at", ref _ic[984], Add(((V)((-2.2))), i_3896), ((V)(3D)))), GetC(G_3880, "n", ref _ic[985]), ((V)(0.16)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_3640, V.Undef, S_3867, Arr(TB_3869, TF_3870));
return default;
}, 1, "", true));
InvokeC(InvokeC(B_3642, "filter", ref _ic[1005], Fn((V _arrowThis3983, int _argc3976, V b_3982, V _a3979, V _a3980, V _a3981, V[] _rest3977) => {
return (SEqS(GetC(b_3982, "r", ref _ic[1004]), "pil") ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[1006], Fn((V _arrowThis3914, int _argc3906, V _a3908, V _a3909, V _a3910, V _a3911, V[] _rest3907) => {
V GC_3915 = default;
V DS_3916 = default;
V IN_3917 = default;
V S_3913 = default;
if (_a3908.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a3908));
{ V _t3912 = Get(_a3908, "S");
S_3913 = _t3912; }
Set(S_3913, "col", ((V)("#3b3340")));
GC_3915 = Arr(((V)("#e2554a")), ((V)("#f2c94c")), ((V)("#5b8fd0")), ((V)("#7ab86a")), ((V)("#e3946a")), ((V)("#c77dd4")));
DS_3916 = InvokeC(GC_3915, "map", ref _ic[992], Fn((V _arrowThis3925, int _argc3918, V c_3924, V _a3921, V _a3922, V _a3923, V[] _rest3919) => {
return Call(dec_24, V.Undef, c_3924);
}, 1, "", true));
IN_3917 = Call(dec_24, V.Undef, ((V)("#f4ead2")));
InvokeC(Arr(((V)(1D)), ((V)(2D))), "forEach", ref _ic[1002], Fn((V _arrowThis3933, int _argc3926, V c0_3932, V _a3929, V _a3930, V _a3931, V[] _rest3927) => {
return InvokeC(Call(caps_50, V.Undef, S_3913, c0_3932), "forEach", ref _ic[1001], Fn((V _arrowThis3941, int _argc3934, V F_3940, V _a3937, V _a3938, V _a3939, V[] _rest3935) => {
V G_3942 = default;
G_3942 = Call(fr2_39, V.Undef, F_3940);
Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis3950, int _argc3943, V k_3949, V _a3946, V _a3947, V _a3948, V[] _rest3944) => {
double i_3951 = 0;
double j_3952 = 0;
double cx_3953 = 0;
double cy_3954 = 0;
V sq_3955 = default;
i_3951 = (ToNum(k_3949) % 3D);
j_3952 = System.Math.Floor((ToNum(k_3949) / 3D));
cx_3953 = ((-5.6) + (i_3951 * 5.6));
cy_3954 = ((-5.6) + (j_3952 * 5.6));
sq_3955 = Fn((V _arrowThis3963, int _argc3956, V s_3962, V _a3959, V _a3960, V _a3961, V[] _rest3957) => {
return InvokeC(Arr(Arr(((V)((-ToNum(s_3962)))), ((V)((-ToNum(s_3962))))), Arr(s_3962, ((V)((-ToNum(s_3962))))), Arr(s_3962, s_3962), Arr(((V)((-ToNum(s_3962)))), s_3962)), "map", ref _ic[994], Fn((V _arrowThis3975, int _argc3964, V _a3966, V _a3967, V _a3968, V _a3969, V[] _rest3965) => {
V a_3972 = default;
V b_3974 = default;
{ V _t3970 = ListOf(_a3966);
{ V _t3971 = GetIdx(_t3970, 0D);
a_3972 = _t3971; }
{ V _t3973 = GetIdx(_t3970, 1D);
b_3974 = _t3973; }
}
return InvokeC(G_3942, "at", ref _ic[993], Add(((V)(cx_3953)), a_3972), Add(((V)(cy_3954)), b_3974));
}, 1, "", true));
}, 1, "", true);
InvokeC(GetIdx(DS_3916, (ToNum(Add(k_3949, c0_3932)) % 6D)), "poly", ref _ic[996], Call(sq_3955, V.Undef, ((V)(2.45))), GetC(G_3942, "n", ref _ic[995]));
InvokeC(IN_3917, "poly", ref _ic[998], Call(sq_3955, V.Undef, ((V)(1.1))), GetC(G_3942, "n", ref _ic[997]));
InvokeC(GetIdx(DS_3916, (ToNum(Add(Add(k_3949, c0_3932), ((V)(3D)))) % 6D)), "poly", ref _ic[1000], Call(sq_3955, V.Undef, ((V)(0.5))), GetC(G_3942, "n", ref _ic[999]));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
}, 1, "", true));
Call(on_3640, V.Undef, S_3913, InvokeC(DS_3916, "concat", ref _ic[1003], Arr(IN_3917)));
return default;
}, 1, "", true));
if (li_3638.IsNullish) {
V lg_3984 = default;
lg_3984 = GetIdx(InvokeC(InvokeC(B_3642, "filter", ref _ic[1012], Fn((V _arrowThis4002, int _argc3995, V b_4001, V _a3998, V _a3999, V _a4000, V[] _rest3996) => {
return (SEqS(GetC(b_4001, "r", ref _ic[1011]), "leg") ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[1013], Fn((V _arrowThis3993, int _argc3985, V a_3991, V b_3992, V _a3989, V _a3990, V[] _rest3986) => {
return (((V)((ToNum(GetIdx(GetC(b_3992, "L", ref _ic[1007]), 4D)) - ToNum(GetIdx(GetC(a_3991, "L", ref _ic[1008]), 4D))))) is var _t3994 && Truthy(_t3994) ? _t3994 : ((V)((ToNum(GetIdx(GetC(b_3992, "L", ref _ic[1009]), 0D)) - ToNum(GetIdx(GetC(a_3991, "L", ref _ic[1010]), 0D))))));
}, 2, "", true)), 0D);
if (Truthy(lg_3984)) {
Set(GetC(lg_3984, "S", ref _ic[1014]), "col", ((V)("#8a5a34")));
Set(GetC(lg_3984, "S", ref _ic[1015]), "mat", ((V)("wood")));
}
}
return default;
}, 3, "", true);
Set(N_21, "plaid25", Fn((V _arrowThis4010, int _argc4003, V S_4009, V _a4006, V _a4007, V _a4008, V[] _rest4004) => {
return Call(rsWrap_90, V.Undef, S_4009, plaidTex_91);
}, 1, "", true));
scanTex_92 = Fn((V _arrowThis4020, int _argc4011, V o_4017, V P_4018, V li_4019, V _a4016, V[] _rest4012) => {
V on_4021 = default;
V R_4022 = default;
V B_4023 = default;
on_4021 = Call(glue_27, V.Undef, o_4017);
R_4022 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("sc25").V((li_4019.IsNullish ? ((V)("m")) : li_4019)).End())));
B_4023 = Call(roles_80, V.Undef, o_4017, P_4018);
InvokeC(B_4023, "forEach", ref _ic[1033], Fn((V _arrowThis4034, int _argc4024, V _a4026, V _a4027, V _a4028, V _a4029, V[] _rest4025) => {
V W1_4035 = default;
V W2_4036 = default;
V H1_4037 = default;
V H2_4038 = default;
V WL_4039 = default;
V Ls_4040 = default;
V S_4031 = default;
V r_4033 = default;
if (_a4026.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4026));
{ V _t4030 = Get(_a4026, "S");
S_4031 = _t4030; }
{ V _t4032 = Get(_a4026, "r");
r_4033 = _t4032; }
if ((SEqS(r_4033, "leg") || SEqS(r_4033, "rail"))) {
V G1_4041 = default;
V G2_4042 = default;
Set(S_4031, "col", ((V)("#c99a62")));
Set(S_4031, "mat", ((V)("wood")));
Set(S_4031, "shine", ((V)(0D)));
G1_4041 = Call(dec_24, V.Undef, ((V)("#9a6c3e")), NewObj(1).Put("op", ((V)(0.5))).V);
G2_4042 = Call(dec_24, V.Undef, ((V)("#e0bb88")), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(GetC(S_4031, "faces", ref _ic[1017]), "forEach", ref _ic[1018], Fn((V _arrowThis4050, int _argc4043, V F_4049, V _a4046, V _a4047, V _a4048, V[] _rest4044) => {
if (Truthy((Call(bigF_82, V.Undef, F_4049, ((V)((SEqS(r_4033, "rail") ? 10D : 2D)))) is var _t4051 && !Truthy(_t4051) ? _t4051 : ((System.Math.Abs(ToNum(GetIdx(GetC(F_4049, "n", ref _ic[1016]), 1D))) < 0.5) ? V.True : V.False)))) {
Call(grain_67, V.Undef, G1_4041, G2_4042, F_4049, R_4022, ((V)((SEqS(r_4033, "rail") ? 0.9 : 0.7))));
}
return default;
}, 1, "", true));
Call(on_4021, V.Undef, S_4031, Arr(G1_4041, G2_4042));
return default;
}
if (SEqS(r_4033, "pil")) {
return default;
}
if (!(Truthy(GetK(UPH_81, r_4033)))) {
return default;
}
W1_4035 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4031, "col", ref _ic[1019]), ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.3))).V);
W2_4036 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4031, "col", ref _ic[1020]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.3))).V);
H1_4037 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4031, "col", ref _ic[1021]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.22))).V);
H2_4038 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4031, "col", ref _ic[1022]), ((V)("#ffffff")), ((V)(0.55))), NewObj(1).Put("op", ((V)(0.3))).V);
WL_4039 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4031, "col", ref _ic[1023]), ((V)(0.74))), NewObj(1).Put("op", ((V)(0.7))).V);
Ls_4040 = Arr(W1_4035, W2_4036, H1_4037, H2_4038, WL_4039);
InvokeC(GetC(S_4031, "faces", ref _ic[1024]), "forEach", ref _ic[1025], Fn((V _arrowThis4059, int _argc4052, V F_4058, V _a4055, V _a4056, V _a4057, V[] _rest4053) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_4058, ((V)(6D)))))) {
return default;
}
Call(hatch_45, V.Undef, W1_4035, F_4058, ((V)(0D)), ((V)(1.3)), ((V)(0.22)), NewObj(1).Put("sh", ((V)(0.98))).V);
Call(hatch_45, V.Undef, W2_4036, F_4058, ((V)((PI_22 / 2D))), ((V)(1.3)), ((V)(0.22)), NewObj(1).Put("sh", ((V)(0.98))).V);
Call(fleck_83, V.Undef, H1_4037, H2_4038, F_4058, R_4022, ((V)(0.07)), ((V)(0.22)));
return default;
}, 1, "", true));
if (SEqS(r_4033, "seat")) {
V CR_4060 = default;
Call(ringL_49, V.Undef, WL_4039, S_4031, ((V)(4D)), ((V)(6D)), ((V)(0.5)), ((V)(0.6)));
CR_4060 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4031, "col", ref _ic[1026]), ((V)(0.84))), NewObj(1).Put("op", ((V)(0.22))).V);
InvokeC(Call(caps_50, V.Undef, S_4031, ((V)(2D))), "forEach", ref _ic[1027], Fn((V _arrowThis4068, int _argc4061, V F_4067, V _a4064, V _a4065, V _a4066, V[] _rest4062) => {
return Call(crease_85, V.Undef, CR_4060, F_4067, R_4022, ((V)(2D)), ((V)(26D)), ((V)(26D)), ((V)(6D)));
}, 1, "", true));
InvokeC(Ls_4040, "push", ref _ic[1028], CR_4060);
}
if ((SEqS(r_4033, "back") && ((ToNum(GetC(GetC(S_4031, "pts", ref _ic[1029]), "length", ref _ic[1030])) % 5D) == 0D))) {
Call(ringL_49, V.Undef, WL_4039, S_4031, ((V)(3D)), ((V)(5D)), ((V)(0.5)), ((V)(0D)));
}
if ((SEqS(r_4033, "roll") && ((ToNum(GetC(GetC(S_4031, "pts", ref _ic[1031]), "length", ref _ic[1032])) % 4D) == 0D))) {
Call(ringL_49, V.Undef, WL_4039, S_4031, ((V)(0D)), ((V)(4D)), ((V)(0.45)), ((V)(0D)));
Call(ringL_49, V.Undef, WL_4039, S_4031, ((V)(3D)), ((V)(4D)), ((V)(0.45)), ((V)(0D)));
}
Call(on_4021, V.Undef, S_4031, Ls_4040);
return default;
}, 1, "", true));
InvokeC(InvokeC(B_4023, "filter", ref _ic[1043], Fn((V _arrowThis4133, int _argc4126, V b_4132, V _a4129, V _a4130, V _a4131, V[] _rest4127) => {
return (SEqS(GetC(b_4132, "r", ref _ic[1042]), "pil") ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[1044], Fn((V _arrowThis4078, int _argc4069, V _a4071, V i_4075, V _a4073, V _a4074, V[] _rest4070) => {
V S_4077 = default;
if (_a4071.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4071));
{ V _t4076 = Get(_a4071, "S");
S_4077 = _t4076; }
if (SEqN(i_4075, 0D)) {
V RB_4079 = default;
V RL_4080 = default;
V ED_4081 = default;
Set(S_4077, "col", ((V)("#d9a441")));
RB_4079 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4077, "col", ref _ic[1034]), ((V)(0.8))), NewObj(1).Put("op", ((V)(0.5))).V);
RL_4080 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4077, "col", ref _ic[1035]), ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.4))).V);
ED_4081 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4077, "col", ref _ic[1036]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(GetC(S_4077, "faces", ref _ic[1038]), "forEach", ref _ic[1039], Fn((V _arrowThis4089, int _argc4082, V F_4088, V _a4085, V _a4086, V _a4087, V[] _rest4083) => {
if (Truthy(Call(bigF_82, V.Undef, F_4088, ((V)(4D))))) {
Call(hatch_45, V.Undef, Arr(RB_4079, RL_4080), F_4088, ((V)((PI_22 / 2D))), ((V)(1.2)), ((V)(0.4)), NewObj(1).Put("sh", ((V)(0.96))).V);
}
if (Truthy(GetC(F_4088, "cap", ref _ic[1037]))) {
Call(outline_47, V.Undef, ED_4081, F_4088, ((V)(0.93)), ((V)(0.4)));
}
return default;
}, 1, "", true));
Call(on_4021, V.Undef, S_4077, Arr(RB_4079, RL_4080, ED_4081));
} else {
V BK_4090 = default;
V ED_4091 = default;
Set(S_4077, "col", ((V)("#f1eee6")));
BK_4090 = Call(dec_24, V.Undef, ((V)("#2b2b2e")), NewObj(1).Put("op", ((V)(0.85))).V);
ED_4091 = Call(dec_24, V.Undef, ((V)("#c9c4b8")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Arr(((V)(1D)), ((V)(2D))), "forEach", ref _ic[1041], Fn((V _arrowThis4099, int _argc4092, V c0_4098, V _a4095, V _a4096, V _a4097, V[] _rest4093) => {
return InvokeC(Call(caps_50, V.Undef, S_4077, c0_4098), "forEach", ref _ic[1040], Fn((V _arrowThis4107, int _argc4100, V F_4106, V _a4103, V _a4104, V _a4105, V[] _rest4101) => {
Call(rep_29, V.Undef, ((V)(4D)), Fn((V _arrowThis4115, int _argc4108, V j_4114, V _a4111, V _a4112, V _a4113, V[] _rest4109) => {
return Call(wavy_46, V.Undef, BK_4090, F_4106, FnTup((V _arrowThis4123, int _argc4116, V t_4122, V _a4119, V _a4120, V _a4121, V[] _rest4117) => {
double s_4124 = 0;
double z_4125 = 0;
s_4124 = ((ToNum(t_4122) * 7D) % 1D);
z_4125 = ((s_4124 < 0.5) ? (s_4124 * 2D) : ((1D - s_4124) * 2D));
return new Tup(((V)(((-8D) + (16D * ToNum(t_4122))))), ((V)((((-6.3) + (ToNum(j_4114) * 4.2)) + (z_4125 * 1.7)))));
return default;
}, 1, "", true), ((V)(42D)), ((V)(0.42)));
}, 1, "", true));
Call(outline_47, V.Undef, ED_4091, F_4106, ((V)(0.93)), ((V)(0.4)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(on_4021, V.Undef, S_4077, Arr(BK_4090, ED_4091));
}
return default;
}, 2, "", true));
InvokeC(o_4017, "forEach", ref _ic[1049], Fn((V _arrowThis4141, int _argc4134, V S_4140, V _a4137, V _a4138, V _a4139, V[] _rest4135) => {
if (Truthy(((((S_4140 is var _t4142 && !Truthy(_t4142) ? _t4142 : (SEqS(GetC(S_4140, "mat", ref _ic[1045]), "metal") ? V.True : V.False)) is var _t4143 && !Truthy(_t4143) ? _t4143 : (!(Truthy(GetC(S_4140, "emit", ref _ic[1046]))) ? V.True : V.False)) is var _t4144 && !Truthy(_t4144) ? _t4144 : GetC(S_4140, "par", ref _ic[1047])) is var _t4145 && !Truthy(_t4145) ? _t4145 : (!SEqS(GetC(S_4140, "col", ref _ic[1048]), "#c99a62") ? V.True : V.False)))) {
Set(S_4140, "col", ((V)("#b88a55")));
Set(S_4140, "mat", ((V)("wood")));
Set(S_4140, "shine", ((V)(0D)));
}
return default;
}, 1, "", true));
if (SEqN(li_4019, 1D)) {
Call(armThrow_89, V.Undef, o_4017, B_4023, ((V)((-1D))), ((V)("#e3d8c4")), ((V)(1D)));
}
return default;
}, 3, "", true);
Set(N_21, "scandi25", Fn((V _arrowThis4153, int _argc4146, V S_4152, V _a4149, V _a4150, V _a4151, V[] _rest4147) => {
return Call(rsWrap_90, V.Undef, S_4152, scanTex_92);
}, 1, "", true));
cogTex_93 = Fn((V _arrowThis4163, int _argc4154, V o_4160, V P_4161, V li_4162, V _a4159, V[] _rest4155) => {
V on_4164 = default;
V R_4165 = default;
V B_4166 = default;
on_4164 = Call(glue_27, V.Undef, o_4160);
R_4165 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("cg25").V((li_4162.IsNullish ? ((V)("m")) : li_4162)).End())));
B_4166 = Call(roles_80, V.Undef, o_4160, P_4161);
InvokeC(B_4166, "forEach", ref _ic[1078], Fn((V _arrowThis4177, int _argc4167, V _a4169, V _a4170, V _a4171, V _a4172, V[] _rest4168) => {
V PA_4178 = default;
V FL_4179 = default;
V FL2_4180 = default;
V WL_4181 = default;
V ST_4182 = default;
V CR_4183 = default;
V Ls_4184 = default;
V S_4174 = default;
V r_4176 = default;
if (_a4169.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4169));
{ V _t4173 = Get(_a4169, "S");
S_4174 = _t4173; }
{ V _t4175 = Get(_a4169, "r");
r_4176 = _t4175; }
if (!(Truthy(GetK(UPH_81, r_4176)))) {
return default;
}
Set(S_4174, "mat", ((V)("lea")));
PA_4178 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4174, "col", ref _ic[1050]), ((V)("#ffe2b8")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.26))).V);
FL_4179 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4174, "col", ref _ic[1051]), ((V)(0.85))), NewObj(1).Put("op", ((V)(0.22))).V);
FL2_4180 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4174, "col", ref _ic[1052]), ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.18))).V);
WL_4181 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4174, "col", ref _ic[1053]), ((V)(0.5))), NewObj(1).Put("op", ((V)(0.85))).V);
ST_4182 = Call(dec_24, V.Undef, ((V)("#f2e2c0")), NewObj(1).Put("op", ((V)(0.75))).V);
CR_4183 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4174, "col", ref _ic[1054]), ((V)(0.86))), NewObj(1).Put("op", ((V)(0.2))).V);
Ls_4184 = Arr(PA_4178, FL_4179, FL2_4180, CR_4183);
InvokeC(GetC(S_4174, "faces", ref _ic[1055]), "forEach", ref _ic[1056], Fn((V _arrowThis4192, int _argc4185, V F_4191, V _a4188, V _a4189, V _a4190, V[] _rest4186) => {
if (Truthy(Call(bigF_82, V.Undef, F_4191, ((V)(30D))))) {
Call(fleck_83, V.Undef, FL_4179, FL2_4180, F_4191, R_4165, ((V)(0.06)), ((V)(0.25)));
}
return default;
}, 1, "", true));
if (SEqS(r_4176, "seat")) {
V fc_4193 = default;
InvokeC(Call(caps_50, V.Undef, S_4174, ((V)(2D))), "forEach", ref _ic[1061], Fn((V _arrowThis4201, int _argc4194, V F_4200, V _a4197, V _a4198, V _a4199, V[] _rest4195) => {
V G_4202 = default;
G_4202 = Call(fr2_39, V.Undef, F_4200);
Call(spot_25, V.Undef, PA_4178, InvokeC(G_4202, "at", ref _ic[1057], ((V)(0D)), ((V)(2D))), GetC(G_4202, "n", ref _ic[1058]), ((V)(12D)), ((V)(12D)), ((V)(0.2)), ((V)(14D)));
Call(spot_25, V.Undef, PA_4178, InvokeC(G_4202, "at", ref _ic[1059], ((V)(0D)), ((V)(2D))), GetC(G_4202, "n", ref _ic[1060]), ((V)(6D)), ((V)(7D)), ((V)(0.2)), ((V)(10D)));
Call(crease_85, V.Undef, CR_4183, F_4200, R_4165, ((V)(3D)), ((V)(26D)), ((V)(30D)), ((V)(7D)));
return default;
}, 1, "", true));
fc_4193 = Call(frontF_86, V.Undef, S_4174);
if (Truthy(fc_4193)) {
Call(wavy_46, V.Undef, PA_4178, fc_4193, FnTup((V _arrowThis4211, int _argc4203, V t_4209, V G_4210, V _a4207, V _a4208, V[] _rest4204) => {
V W_4212 = default;
V H_4213 = default;
{ Tup _t4214 = CallT(WH2_84, V.Undef, G_4210).Listed();
W_4212 = _t4214.Get(0);
H_4213 = _t4214.Get(1);
}
return new Tup(((V)((((-ToNum(W_4212)) / 2D) + (ToNum(W_4212) * ToNum(t_4209))))), ((V)((ToNum(H_4213) * 0.3))));
return default;
}, 2, "", true), ((V)(16D)), ((V)(2.2)), ((V)(1D)));
}
Call(ringL_49, V.Undef, WL_4181, S_4174, ((V)(4D)), ((V)(6D)), ((V)(0.65)), ((V)(0.6)));
Call(stitchRing_87, V.Undef, ST_4182, S_4174, ((V)(3D)), ((V)(6D)));
InvokeC(Ls_4184, "push", ref _ic[1062], WL_4181, ST_4182);
}
if (SEqS(r_4176, "back")) {
InvokeC(Call(caps_50, V.Undef, S_4174, ((V)(2D))), "forEach", ref _ic[1065], Fn((V _arrowThis4222, int _argc4215, V F_4221, V _a4218, V _a4219, V _a4220, V[] _rest4216) => {
V G_4223 = default;
G_4223 = Call(fr2_39, V.Undef, F_4221);
Call(spot_25, V.Undef, PA_4178, InvokeC(G_4223, "at", ref _ic[1063], ((V)(0D)), ((V)(6D))), GetC(G_4223, "n", ref _ic[1064]), ((V)(14D)), ((V)(10D)), ((V)(0D)), ((V)(14D)));
Call(crease_85, V.Undef, CR_4183, F_4221, R_4165, ((V)(2D)), ((V)(32D)), ((V)(16D)), ((V)(9D)));
return default;
}, 1, "", true));
if (((ToNum(GetC(GetC(S_4174, "pts", ref _ic[1066]), "length", ref _ic[1067])) % 5D) == 0D)) {
Call(ringL_49, V.Undef, WL_4181, S_4174, ((V)(3D)), ((V)(5D)), ((V)(0.6)), ((V)(0D)));
Call(stitchRing_87, V.Undef, ST_4182, S_4174, ((V)(2D)), ((V)(5D)));
}
InvokeC(Ls_4184, "push", ref _ic[1068], WL_4181, ST_4182);
}
if (SEqS(r_4176, "roll")) {
InvokeC(GetC(S_4174, "faces", ref _ic[1073]), "forEach", ref _ic[1074], Fn((V _arrowThis4231, int _argc4224, V F_4230, V _a4227, V _a4228, V _a4229, V[] _rest4225) => {
if (((!(Truthy(GetC(F_4230, "cap", ref _ic[1069]))) && GtN(GetIdx(GetC(F_4230, "n", ref _ic[1070]), 1D), 0.55)) && GtN(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_4230, "q", ref _ic[1071]), 3D), GetIdx(GetC(F_4230, "q", ref _ic[1072]), 0D))).V), 30D))) {
Call(wavy_46, V.Undef, PA_4178, F_4230, FnTup((V _arrowThis4240, int _argc4232, V t_4238, V G_4239, V _a4236, V _a4237, V[] _rest4233) => {
V W_4241 = default;
V H_4242 = default;
{ Tup _t4243 = CallT(WH2_84, V.Undef, G_4239).Listed();
W_4241 = _t4243.Get(0);
H_4242 = _t4243.Get(1);
}
return (Gt(W_4241, H_4242) ? new Tup(((V)((((-ToNum(W_4241)) / 2D) + (ToNum(W_4241) * ToNum(t_4238))))), ((V)(((FdLibm.Sin((ToNum(t_4238) * 9D)) * ToNum(H_4242)) * 0.12)))) : new Tup(((V)(((FdLibm.Sin((ToNum(t_4238) * 9D)) * ToNum(W_4241)) * 0.12))), ((V)((((-ToNum(H_4242)) / 2D) + (ToNum(H_4242) * ToNum(t_4238)))))));
return default;
}, 2, "", true), ((V)(20D)), ((V)(2.4)), ((V)(1D)));
}
return default;
}, 1, "", true));
if (((ToNum(GetC(GetC(S_4174, "pts", ref _ic[1075]), "length", ref _ic[1076])) % 4D) == 0D)) {
Call(ringL_49, V.Undef, WL_4181, S_4174, ((V)(0D)), ((V)(4D)), ((V)(0.5)), ((V)(0D)));
Call(ringL_49, V.Undef, WL_4181, S_4174, ((V)(3D)), ((V)(4D)), ((V)(0.5)), ((V)(0D)));
}
InvokeC(Ls_4184, "push", ref _ic[1077], WL_4181);
}
Call(on_4164, V.Undef, S_4174, Ls_4184);
return default;
}, 1, "", true));
InvokeC(InvokeC(B_4166, "filter", ref _ic[1087], Fn((V _arrowThis4304, int _argc4297, V b_4303, V _a4300, V _a4301, V _a4302, V[] _rest4298) => {
return (SEqS(GetC(b_4303, "r", ref _ic[1086]), "pil") ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[1088], Fn((V _arrowThis4253, int _argc4244, V _a4246, V i_4250, V _a4248, V _a4249, V[] _rest4245) => {
V S_4252 = default;
if (_a4246.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4246));
{ V _t4251 = Get(_a4246, "S");
S_4252 = _t4251; }
if (SEqN(i_4250, 0D)) {
V D1_4254 = default;
V D2_4255 = default;
Set(S_4252, "col", ((V)("#ebe3d4")));
D1_4254 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.6))).V);
D2_4255 = Call(dec_24, V.Undef, ((V)("#c9bfae")), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(GetC(S_4252, "faces", ref _ic[1079]), "forEach", ref _ic[1080], Fn((V _arrowThis4263, int _argc4256, V F_4262, V _a4259, V _a4260, V _a4261, V[] _rest4257) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_4262, ((V)(6D)))))) {
return default;
}
Call(dots_48, V.Undef, D1_4254, F_4262, ((V)(1.9)), ((V)(0.5)), NewObj(3).Put("sh", ((V)(0.92))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
Call(dots_48, V.Undef, D2_4255, F_4262, ((V)(1.9)), ((V)(0.36)), NewObj(4).Put("sh", ((V)(0.92))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).Put("off", Arr(((V)(0.95)), ((V)(0.8)))).V);
return default;
}, 1, "", true));
Call(on_4164, V.Undef, S_4252, Arr(D1_4254, D2_4255));
} else {
V H1_4264 = default;
V H2_4265 = default;
V ED_4266 = default;
Set(S_4252, "col", ((V)("#4a4a50")));
H1_4264 = Call(dec_24, V.Undef, ((V)("#6a6a72")), NewObj(1).Put("op", ((V)(0.6))).V);
H2_4265 = Call(dec_24, V.Undef, ((V)("#34343a")), NewObj(1).Put("op", ((V)(0.6))).V);
ED_4266 = Call(dec_24, V.Undef, ((V)("#2a2a2e")), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(GetC(S_4252, "faces", ref _ic[1084]), "forEach", ref _ic[1085], Fn((V _arrowThis4274, int _argc4267, V F_4273, V _a4270, V _a4271, V _a4272, V[] _rest4268) => {
V G_4275 = default;
V E_4276 = default;
if (!(Truthy(Call(bigF_82, V.Undef, F_4273, ((V)(6D)))))) {
return default;
}
G_4275 = Call(fr2_39, V.Undef, F_4273);
E_4276 = Call(ext2_44, V.Undef, GetC(G_4275, "P", ref _ic[1081]));
{
V c_4277 = default;
c_4277 = ((V)((-ToNum(E_4276))));
while (true) {
V c_4277_it = c_4277;
if (!(Lt(c_4277_it, E_4276))) break;
InvokeC(Arr(((V)((PI_22 / 4D))), ((V)(((-PI_22) / 4D)))), "forEach", ref _ic[1082], Fn((V _arrowThis4287, int _argc4279, V a_4285, V j_4286, V _a4283, V _a4284, V[] _rest4280) => {
V x0_4288 = default;
x0_4288 = Add(c_4277_it, ((V)((ToNum(j_4286) * 1.5))));
Call(wavy_46, V.Undef, (Truthy(j_4286) ? H2_4265 : H1_4264), F_4273, FnTup((V _arrowThis4296, int _argc4289, V t_4295, V _a4292, V _a4293, V _a4294, V[] _rest4290) => {
return new Tup(Add(x0_4288, ((V)(((Truthy(j_4286) ? (-1D) : 1D) * 0.5)))), ((V)(((-ToNum(E_4276)) + ((2D * ToNum(E_4276)) * ToNum(t_4295))))));
}, 1, "", true), ((V)(6D)), ((V)(0.5)));
return default;
}, 2, "", true));
c_4277 = c_4277_it;
c_4277 = Add(c_4277, ((V)(3D)));
}
}
Call(hatch_45, V.Undef, H1_4264, F_4273, ((V)((PI_22 / 4D))), ((V)(3D)), ((V)(0.35)), NewObj(1).Put("sh", ((V)(0.92))).V);
Call(hatch_45, V.Undef, H2_4265, F_4273, ((V)(((-PI_22) / 4D))), ((V)(3D)), ((V)(0.35)), NewObj(2).Put("sh", ((V)(0.92))).Put("ph", ((V)(1.5))).V);
if (Truthy(GetC(F_4273, "cap", ref _ic[1083]))) {
Call(outline_47, V.Undef, ED_4266, F_4273, ((V)(0.93)), ((V)(0.4)));
}
return default;
}, 1, "", true));
Call(on_4164, V.Undef, S_4252, Arr(H1_4264, H2_4265, ED_4266));
}
return default;
}, 2, "", true));
if (li_4162.IsNullish) {
V ch_4305 = default;
ch_4305 = GetIdx(InvokeC(InvokeC(B_4166, "filter", ref _ic[1094], Fn((V _arrowThis4322, int _argc4315, V b_4321, V _a4318, V _a4319, V _a4320, V[] _rest4316) => {
return (SEqS(GetC(b_4321, "r", ref _ic[1093]), "seat") ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[1095], Fn((V _arrowThis4314, int _argc4306, V a_4312, V b_4313, V _a4310, V _a4311, V[] _rest4307) => {
return ((V)(((ToNum(GetIdx(GetC(b_4313, "L", ref _ic[1089]), 5D)) - ToNum(GetIdx(GetC(b_4313, "L", ref _ic[1090]), 4D))) - (ToNum(GetIdx(GetC(a_4312, "L", ref _ic[1091]), 5D)) - ToNum(GetIdx(GetC(a_4312, "L", ref _ic[1092]), 4D))))));
}, 2, "", true)), 0D);
if (Truthy((ch_4305 is var _t4323 && !Truthy(_t4323) ? _t4323 : (((ToNum(GetIdx(GetC(ch_4305, "L", ref _ic[1096]), 5D)) - ToNum(GetIdx(GetC(ch_4305, "L", ref _ic[1097]), 4D))) > 75D) ? V.True : V.False)))) {
V BC_4324 = default;
V BL_4325 = default;
V BK_4326 = default;
V BS_4327 = default;
V BF_4328 = default;
V FR_4329 = default;
BC_4324 = ((V)("#7b8088"));
BL_4325 = Call(dec_24, V.Undef, BC_4324);
BK_4326 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, BC_4324, ((V)(0.82))), NewObj(1).Put("op", ((V)(0.5))).V);
BS_4327 = Call(dec_24, V.Undef, ((V)("#efe6d6")), NewObj(1).Put("op", ((V)(0.9))).V);
BF_4328 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, BC_4324, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.7))).V);
FR_4329 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, BC_4324, ((V)(0.9))));
InvokeC(Call(caps_50, V.Undef, GetC(ch_4305, "S", ref _ic[1118]), ((V)(2D))), "forEach", ref _ic[1119], Fn((V _arrowThis4337, int _argc4330, V F_4336, V _a4333, V _a4334, V _a4335, V[] _rest4331) => {
V G_4338 = default;
V W_4339 = default;
V H_4340 = default;
double a0_4341 = 0;
double a1_4342 = 0;
double b0_4343 = 0;
double b1_4344 = 0;
V Q_4345 = default;
G_4338 = Call(fr2_39, V.Undef, F_4336);
{ Tup _t4346 = CallT(WH2_84, V.Undef, G_4338).Listed();
W_4339 = _t4346.Get(0);
H_4340 = _t4346.Get(1);
}
a0_4341 = (((-ToNum(W_4339)) / 2D) + 2.5);
a1_4342 = ((ToNum(W_4339) / 2D) - 2.5);
b0_4343 = (((-ToNum(H_4340)) / 2D) + 3D);
b1_4344 = (b0_4343 + 22D);
Q_4345 = Arr(InvokeC(G_4338, "at", ref _ic[1098], ((V)(a0_4341)), ((V)(b0_4343))), InvokeC(G_4338, "at", ref _ic[1099], ((V)(a1_4342)), ((V)(b0_4343))), InvokeC(G_4338, "at", ref _ic[1100], ((V)((a1_4342 - 0.6))), ((V)(b1_4344))), InvokeC(G_4338, "at", ref _ic[1101], ((V)((a0_4341 + 0.6))), ((V)(b1_4344))));
InvokeC(BL_4325, "poly", ref _ic[1103], Q_4345, GetC(G_4338, "n", ref _ic[1102]));
Call(hatch_45, V.Undef, BK_4326, NewObj(2).Put("q", Q_4345).Put("n", GetC(G_4338, "n", ref _ic[1104])).V, ((V)((PI_22 / 4D))), ((V)(1.4)), ((V)(0.3)), NewObj(1).Put("sh", ((V)(0.95))).V);
InvokeC(Arr(((V)(3D)), ((V)(4.6))), "forEach", ref _ic[1109], Fn((V _arrowThis4354, int _argc4347, V y_4353, V _a4350, V _a4351, V _a4352, V[] _rest4348) => {
return InvokeC(BS_4327, "line", ref _ic[1108], Arr(InvokeC(G_4338, "at", ref _ic[1105], ((V)((a0_4341 + 0.3))), Add(((V)(b0_4343)), y_4353)), InvokeC(G_4338, "at", ref _ic[1106], ((V)((a1_4342 - 0.3))), Add(((V)(b0_4343)), y_4353))), GetC(G_4338, "n", ref _ic[1107]), ((V)(0.7)));
}, 1, "", true));
InvokeC(BF_4328, "line", ref _ic[1113], Arr(InvokeC(G_4338, "at", ref _ic[1110], ((V)((a0_4341 + 0.5))), ((V)((b0_4343 + 11D)))), InvokeC(G_4338, "at", ref _ic[1111], ((V)((a1_4342 - 0.5))), ((V)((b0_4343 + 11.4))))), GetC(G_4338, "n", ref _ic[1112]), ((V)(0.45)));
Call(rep_29, V.Undef, ((V)(Round(((a1_4342 - a0_4341) / 1.3)))), Fn((V _arrowThis4362, int _argc4355, V i_4361, V _a4358, V _a4359, V _a4360, V[] _rest4356) => {
double a_4363 = 0;
a_4363 = ((a0_4341 + 0.6) + (ToNum(i_4361) * 1.3));
InvokeC(FR_4329, "line", ref _ic[1117], Arr(InvokeC(G_4338, "at", ref _ic[1114], ((V)(a_4363)), ((V)((b0_4343 + 0.2)))), InvokeC(G_4338, "at", ref _ic[1115], ((V)((a_4363 + 0.2))), ((V)((b0_4343 - 2D))))), GetC(G_4338, "n", ref _ic[1116]), ((V)(0.35)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_4164, V.Undef, GetC(ch_4305, "S", ref _ic[1120]), Arr(BL_4325, BK_4326, BS_4327, BF_4328, FR_4329));
}
}
return default;
}, 3, "", true);
Set(N_21, "cognac25", Fn((V _arrowThis4371, int _argc4364, V S_4370, V _a4367, V _a4368, V _a4369, V[] _rest4365) => {
return Call(rsWrap_90, V.Undef, S_4370, cogTex_93);
}, 1, "", true));
velTex_94 = Fn((V _arrowThis4381, int _argc4372, V o_4378, V P_4379, V li_4380, V _a4377, V[] _rest4373) => {
V on_4382 = default;
V R_4383 = default;
V F0_4384 = default;
V B_4385 = default;
V nap_4386 = default;
on_4382 = Call(glue_27, V.Undef, o_4378);
R_4383 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("vl25").V(li_4380).End())));
F0_4384 = Call(F0of_69, V.Undef, P_4379);
B_4385 = InvokeC(InvokeC(o_4378, "map", ref _ic[1130], Fn((V _arrowThis4405, int _argc4398, V S_4404, V _a4401, V _a4402, V _a4403, V[] _rest4399) => {
return NewObj(2).Put("S", S_4404).Put("L", Call(bbS_38, V.Undef, S_4404)).V;
}, 1, "", true)), "filter", ref _ic[1131], Fn((V _arrowThis4394, int _argc4387, V b_4393, V _a4390, V _a4391, V _a4392, V[] _rest4388) => {
return (((GetC(GetC(b_4393, "S", ref _ic[1121]), "pts", ref _ic[1122]) is var _t4395 && !Truthy(_t4395) ? _t4395 : GetC(GetC(GetC(b_4393, "S", ref _ic[1123]), "pts", ref _ic[1124]), "length", ref _ic[1125])) is var _t4396 && !Truthy(_t4396) ? _t4396 : (!(Truthy(GetC(GetC(b_4393, "S", ref _ic[1126]), "par", ref _ic[1127]))) ? V.True : V.False)) is var _t4397 && !Truthy(_t4397) ? _t4397 : (!(Truthy(GetC(GetC(b_4393, "S", ref _ic[1128]), "emit", ref _ic[1129]))) ? V.True : V.False));
}, 1, "", true));
nap_4386 = FnTup((V _arrowThis4413, int _argc4406, V S_4412, V _a4409, V _a4410, V _a4411, V[] _rest4407) => {
return new Tup(Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4412, "col", ref _ic[1132]), ((V)("#ffffff")), ((V)(0.22))), NewObj(1).Put("op", ((V)(0.18))).V), Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4412, "col", ref _ic[1133]), ((V)(0.88))), NewObj(1).Put("op", ((V)(0.13))).V));
}, 1, "", true);
InvokeC(B_4385, "forEach", ref _ic[1155], Fn((V _arrowThis4424, int _argc4414, V _a4416, V _a4417, V _a4418, V _a4419, V[] _rest4415) => {
double w_4425 = 0;
double h_4426 = 0;
double d_4427 = 0;
V S_4421 = default;
V L_4423 = default;
if (_a4416.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4416));
{ V _t4420 = Get(_a4416, "S");
S_4421 = _t4420; }
{ V _t4422 = Get(_a4416, "L");
L_4423 = _t4422; }
w_4425 = (ToNum(GetIdx(L_4423, 1D)) - ToNum(GetIdx(L_4423, 0D)));
h_4426 = (ToNum(GetIdx(L_4423, 3D)) - ToNum(GetIdx(L_4423, 2D)));
d_4427 = (ToNum(GetIdx(L_4423, 5D)) - ToNum(GetIdx(L_4423, 4D)));
if (((((SEqN(li_4380, 2D) && ((ToNum(GetC(GetC(S_4421, "pts", ref _ic[1134]), "length", ref _ic[1135])) % 6D) == 0D)) && (w_4425 > 50D)) && (w_4425 < 60D)) && (d_4427 > 60D))) {
V D1_4428 = default;
V D2_4429 = default;
V WL_4430 = default;
V WS_4431 = default;
{ Tup _t4432 = CallT(nap_4386, V.Undef, S_4421).Listed();
D1_4428 = _t4432.Get(0);
D2_4429 = _t4432.Get(1);
}
WL_4430 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4421, "col", ref _ic[1136]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.8))).V);
WS_4431 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4421, "col", ref _ic[1137]), ((V)(0.55))), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(Call(caps_50, V.Undef, S_4421, ((V)(2D))), "forEach", ref _ic[1138], Fn((V _arrowThis4440, int _argc4433, V F_4439, V _a4436, V _a4437, V _a4438, V[] _rest4434) => {
return Call(velvet_58, V.Undef, D1_4428, D2_4429, F_4439, R_4383, ((V)(4D)));
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_4421, ((V)(3D))), "forEach", ref _ic[1140], Fn((V _arrowThis4448, int _argc4441, V F_4447, V _a4444, V _a4445, V _a4446, V[] _rest4442) => {
if (GtN(GetIdx(GetC(F_4447, "n", ref _ic[1139]), 2D), 0.7)) {
Call(velvet_58, V.Undef, D1_4428, D2_4429, F_4447, R_4383, ((V)(2D)));
}
return default;
}, 1, "", true));
Call(ringL_49, V.Undef, WL_4430, S_4421, ((V)(4D)), ((V)(6D)), ((V)(0.7)), ((V)(0.6)));
Call(ringL_49, V.Undef, WS_4431, S_4421, ((V)(3D)), ((V)(6D)), ((V)(0.4)), ((V)(0D)));
Call(on_4382, V.Undef, S_4421, Arr(D1_4428, D2_4429, WS_4431, WL_4430));
return default;
}
if (((SEqN(li_4380, 2D) && (System.Math.Abs((w_4425 - 24D)) < 3D)) && (System.Math.Abs((h_4426 - 24D)) < 3D))) {
V D1_4449 = default;
V D2_4450 = default;
V PG_4451 = default;
V TC_4452 = default;
double zf_4453 = 0;
{ Tup _t4454 = CallT(nap_4386, V.Undef, S_4421).Listed();
D1_4449 = _t4454.Get(0);
D2_4450 = _t4454.Get(1);
}
PG_4451 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4421, "col", ref _ic[1141]), ((V)(0.68))), NewObj(1).Put("op", ((V)(0.85))).V);
TC_4452 = Call(shade_18, V.Undef, GetC(S_4421, "col", ref _ic[1142]), ((V)(0.82)));
InvokeC(Call(caps_50, V.Undef, S_4421, ((V)(2D))), "forEach", ref _ic[1143], Fn((V _arrowThis4462, int _argc4455, V F_4461, V _a4458, V _a4459, V _a4460, V[] _rest4456) => {
Call(velvet_58, V.Undef, D1_4449, D2_4450, F_4461, R_4383, ((V)(3D)));
Call(outline_47, V.Undef, PG_4451, F_4461, ((V)(0.95)), ((V)(0.55)));
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_4421, ((V)(1D))), "forEach", ref _ic[1144], Fn((V _arrowThis4470, int _argc4463, V F_4469, V _a4466, V _a4467, V _a4468, V[] _rest4464) => {
return Call(outline_47, V.Undef, PG_4451, F_4469, ((V)(0.95)), ((V)(0.55)));
}, 1, "", true));
zf_4453 = (ToNum(GetIdx(L_4423, 5D)) - 3D);
InvokeC(Arr(Arr(Add(GetIdx(L_4423, 0D), ((V)(2D))), Add(GetIdx(L_4423, 2D), ((V)(2D))), ((V)(1D))), Arr(((V)((ToNum(GetIdx(L_4423, 1D)) - 2D))), Add(GetIdx(L_4423, 2D), ((V)(2D))), ((V)(1D))), Arr(Add(GetIdx(L_4423, 0D), ((V)(2.4))), ((V)((ToNum(GetIdx(L_4423, 3D)) - 2.4))), ((V)(0D))), Arr(((V)((ToNum(GetIdx(L_4423, 1D)) - 2.4))), ((V)((ToNum(GetIdx(L_4423, 3D)) - 2.4))), ((V)(0D)))), "forEach", ref _ic[1146], Fn((V _arrowThis4484, int _argc4471, V _a4473, V _a4474, V _a4475, V _a4476, V[] _rest4472) => {
V T_4485 = default;
V x_4479 = default;
V y_4481 = default;
V tl_4483 = default;
{ V _t4477 = ListOf(_a4473);
{ V _t4478 = GetIdx(_t4477, 0D);
x_4479 = _t4478; }
{ V _t4480 = GetIdx(_t4477, 1D);
y_4481 = _t4480; }
{ V _t4482 = GetIdx(_t4477, 2D);
tl_4483 = _t4482; }
}
T_4485 = Arr(Call(ball_12, V.Undef, x_4479, y_4481, ((V)(zf_4453)), ((V)(1.1)), TC_4452, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V));
if (Truthy(tl_4483)) {
InvokeC(T_4485, "push", ref _ic[1145], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("el"))).Put("c", Arr(x_4479, ((V)(zf_4453)))).Put("a", ((V)(0.5))).Put("b", ((V)(0.5))).Put("n", ((V)(6D))).Put("rings", Arr(Arr(((V)((ToNum(y_4481) - 4.2))), ((V)(0D)), ((V)(1.4))), Arr(((V)((ToNum(y_4481) - 1.4))), ((V)(0D)), ((V)(0.8))), Arr(((V)((ToNum(y_4481) - 0.8))), ((V)(0D)), ((V)(0.5))))).Put("col", TC_4452).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V));
}
Call(on_4382, V.Undef, S_4421, T_4485, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
Call(on_4382, V.Undef, S_4421, Arr(D1_4449, D2_4450, PG_4451));
return default;
}
if (((SEq(GetC(S_4421, "col", ref _ic[1147]), F0_4384) || SEq(GetC(S_4421, "col", ref _ic[1148]), Call(shade_18, V.Undef, F0_4384, ((V)(0.86))))) || SEq(GetC(S_4421, "col", ref _ic[1149]), Call(mix_19, V.Undef, F0_4384, ((V)("#ffffff")), ((V)(0.09)))))) {
V D1_4486 = default;
V D2_4487 = default;
{ Tup _t4488 = CallT(nap_4386, V.Undef, S_4421).Listed();
D1_4486 = _t4488.Get(0);
D2_4487 = _t4488.Get(1);
}
InvokeC(Call(sides_51, V.Undef, S_4421, ((V)(6D))), "forEach", ref _ic[1153], Fn((V _arrowThis4496, int _argc4489, V F_4495, V _a4492, V _a4493, V _a4494, V[] _rest4490) => {
if ((GtN(GetIdx(GetC(F_4495, "n", ref _ic[1150]), 1D), (-0.3)) && GtN(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_4495, "q", ref _ic[1151]), 1D), GetIdx(GetC(F_4495, "q", ref _ic[1152]), 0D))).V), 6D))) {
Call(velvet_58, V.Undef, D1_4486, D2_4487, F_4495, R_4383, ((V)(2D)));
}
return default;
}, 1, "", true));
if (LtN(GetIdx(L_4423, 2D), 40D)) {
InvokeC(Call(caps_50, V.Undef, S_4421, ((V)(2D))), "forEach", ref _ic[1154], Fn((V _arrowThis4504, int _argc4497, V F_4503, V _a4500, V _a4501, V _a4502, V[] _rest4498) => {
return Call(velvet_58, V.Undef, D1_4486, D2_4487, F_4503, R_4383, ((V)(2D)));
}, 1, "", true));
}
Call(on_4382, V.Undef, S_4421, Arr(D1_4486, D2_4487));
}
return default;
}, 1, "", true));
if ((SEqN(li_4380, 1D) || SEqN(li_4380, 3D))) {
V rl_4505 = default;
rl_4505 = InvokeC(B_4385, "find", ref _ic[1161], Fn((V _arrowThis4513, int _argc4506, V b_4512, V _a4509, V _a4510, V _a4511, V[] _rest4507) => {
return (((SEq(GetC(GetC(b_4512, "S", ref _ic[1156]), "col", ref _ic[1157]), F0_4384) ? V.True : V.False) is var _t4514 && !Truthy(_t4514) ? _t4514 : GetC(Call(caps_50, V.Undef, GetC(b_4512, "S", ref _ic[1158]), ((V)(2D))), "length", ref _ic[1159])) is var _t4515 && !Truthy(_t4515) ? _t4515 : (GtN(GetIdx(GetC(b_4512, "L", ref _ic[1160]), 2D), 40D) ? V.True : V.False));
}, 1, "", true));
if (Truthy(rl_4505)) {
{
V PD_4516 = default;
V PL_4517 = default;
V BT_4518 = default;
PD_4516 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, F0_4384, ((V)(0.62))), NewObj(1).Put("op", ((V)(0.7))).V);
PL_4517 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, F0_4384, ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("op", ((V)(0.4))).V);
BT_4518 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, F0_4384, ((V)(0.55))));
InvokeC(Call(caps_50, V.Undef, GetC(rl_4505, "S", ref _ic[1172]), ((V)(2D))), "forEach", ref _ic[1173], Fn((V _arrowThis4526, int _argc4519, V F_4525, V _a4522, V _a4523, V _a4524, V[] _rest4520) => {
V G_4527 = default;
V W_4528 = default;
V H_4529 = default;
G_4527 = Call(fr2_39, V.Undef, F_4525);
{ Tup _t4530 = CallT(WH2_84, V.Undef, G_4527).Listed();
W_4528 = _t4530.Get(0);
H_4529 = _t4530.Get(1);
}
Call(rep_29, V.Undef, ((V)(14D)), Fn((V _arrowThis4538, int _argc4531, V i_4537, V _a4534, V _a4535, V _a4536, V[] _rest4532) => {
double a_4539 = 0;
double cx_4540 = 0;
double cy_4541 = 0;
a_4539 = (((ToNum(i_4537) / 14D) * 2D) * PI_22);
cx_4540 = FdLibm.Cos(a_4539);
cy_4541 = FdLibm.Sin(a_4539);
InvokeC(PD_4516, "line", ref _ic[1165], Arr(InvokeC(G_4527, "at", ref _ic[1162], ((V)((cx_4540 * 1.4))), ((V)((cy_4541 * 1.4)))), InvokeC(G_4527, "at", ref _ic[1163], ((V)(((cx_4540 * ToNum(W_4528)) * 0.44))), ((V)(((cy_4541 * ToNum(H_4529)) * 0.44))))), GetC(G_4527, "n", ref _ic[1164]), ((V)(0.35)), ((V)(1D)));
InvokeC(PL_4517, "line", ref _ic[1169], Arr(InvokeC(G_4527, "at", ref _ic[1166], ((V)((FdLibm.Cos((a_4539 + 0.12)) * 1.6))), ((V)((FdLibm.Sin((a_4539 + 0.12)) * 1.6)))), InvokeC(G_4527, "at", ref _ic[1167], ((V)(((FdLibm.Cos((a_4539 + 0.12)) * ToNum(W_4528)) * 0.42))), ((V)(((FdLibm.Sin((a_4539 + 0.12)) * ToNum(H_4529)) * 0.42))))), GetC(G_4527, "n", ref _ic[1168]), ((V)(0.3)), ((V)(1D)));
return default;
}, 1, "", true));
Call(spot_25, V.Undef, BT_4518, InvokeC(G_4527, "at", ref _ic[1170], ((V)(0D)), ((V)(0D))), GetC(G_4527, "n", ref _ic[1171]), ((V)(1.5)), ((V)(1.5)), ((V)(0D)), ((V)(10D)));
return default;
}, 1, "", true));
Call(on_4382, V.Undef, GetC(rl_4505, "S", ref _ic[1174]), Arr(PD_4516, PL_4517, BT_4518));
}
if (SEqN(li_4380, 3D)) {
V L_4542 = default;
double x_4543 = 0;
double y_4544 = 0;
double z_4545 = 0;
double yw_4546 = 0;
double c_4547 = 0;
double s_4548 = 0;
V Pt_4549 = default;
V CV_4550 = default;
V PG1_4551 = default;
V TX_4552 = default;
V SP_4553 = default;
L_4542 = GetC(rl_4505, "L", ref _ic[1175]);
x_4543 = (ToNum(Add(GetIdx(L_4542, 0D), GetIdx(L_4542, 1D))) / 2D);
y_4544 = (ToNum(GetIdx(L_4542, 3D)) - 0.15);
z_4545 = 6D;
yw_4546 = 0.35;
c_4547 = FdLibm.Cos(yw_4546);
s_4548 = FdLibm.Sin(yw_4546);
Pt_4549 = FnTup((V _arrowThis4563, int _argc4554, V a_4560, V b_4561, V yy_4562, V _a4559, V[] _rest4555) => {
return new Tup(((V)(((x_4543 + (ToNum(a_4560) * c_4547)) + (ToNum(b_4561) * s_4548)))), yy_4562, ((V)(((z_4545 - (ToNum(a_4560) * s_4548)) + (ToNum(b_4561) * c_4547)))));
}, 3, "", true);
CV_4550 = Call(box_13, V.Undef, ((V)(x_4543)), ((V)(y_4544)), ((V)(z_4545)), ((V)(13D)), ((V)(0.9)), ((V)(17D)), ((V)("#7a2a2a")), NewObj(3).Put("r", ((V)(0.4))).Put("yaw", ((V)(yw_4546))).Put("mat", ((V)("fab"))).V);
PG1_4551 = Call(box_13, V.Undef, ((V)(x_4543)), ((V)((y_4544 + 0.9))), ((V)(z_4545)), ((V)(12D)), ((V)(0.8)), ((V)(16D)), ((V)("#f4ecd8")), NewObj(3).Put("r", ((V)(0.3))).Put("yaw", ((V)(yw_4546))).Put("mat", ((V)("fab"))).V);
TX_4552 = Call(dec_24, V.Undef, ((V)("#8a8072")), NewObj(1).Put("op", ((V)(0.6))).V);
SP_4553 = Call(dec_24, V.Undef, ((V)("#c9bfa8")), NewObj(1).Put("op", ((V)(0.9))).V);
InvokeC(SP_4553, "line", ref _ic[1176], Arr(Call(Pt_4549, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)((y_4544 + 1.75)))), Call(Pt_4549, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((y_4544 + 1.75))))), Y3_37, ((V)(0.35)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[1178], Fn((V _arrowThis4571, int _argc4564, V sg_4570, V _a4567, V _a4568, V _a4569, V[] _rest4565) => {
return Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis4579, int _argc4572, V i_4578, V _a4575, V _a4576, V _a4577, V[] _rest4573) => {
double b_4580 = 0;
b_4580 = ((-6D) + (ToNum(i_4578) * 1.9));
InvokeC(TX_4552, "line", ref _ic[1177], Arr(Call(Pt_4549, V.Undef, ((V)((ToNum(sg_4570) * 1.2))), ((V)(b_4580)), ((V)((y_4544 + 1.75)))), Call(Pt_4549, V.Undef, ((V)((ToNum(sg_4570) * (SEqN(i_4578, 6D) ? 3.5 : 5.2)))), ((V)(b_4580)), ((V)((y_4544 + 1.75))))), Y3_37, ((V)(0.28)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(on_4382, V.Undef, GetC(rl_4505, "S", ref _ic[1179]), Arr(CV_4550, PG1_4551, TX_4552, SP_4553));
}
}
}
return default;
}, 3, "", true);
Set(N_21, "chester25V", Fn((V _arrowThis4588, int _argc4581, V S_4587, V _a4584, V _a4585, V _a4586, V[] _rest4582) => {
return Call(chesWrap_68, V.Undef, S_4587, velTex_94, leaBase_71);
}, 1, "", true));
foldTex_95 = Fn((V _arrowThis4597, int _argc4589, V o_4595, V P_4596, V _a4593, V _a4594, V[] _rest4590) => {
V on_4598 = default;
V R_4599 = default;
V B_4600 = default;
double feet_4601 = 0;
on_4598 = Call(glue_27, V.Undef, o_4595);
R_4599 = Call(R0_28, V.Undef, ((V)("fd25")));
B_4600 = InvokeC(InvokeC(o_4595, "filter", ref _ic[1184], Fn((V _arrowThis4617, int _argc4610, V S_4616, V _a4613, V _a4614, V _a4615, V[] _rest4611) => {
return (((S_4616 is var _t4618 && !Truthy(_t4618) ? _t4618 : GetC(S_4616, "pts", ref _ic[1180])) is var _t4619 && !Truthy(_t4619) ? _t4619 : GetC(GetC(S_4616, "pts", ref _ic[1181]), "length", ref _ic[1182])) is var _t4620 && !Truthy(_t4620) ? _t4620 : (!(Truthy(GetC(S_4616, "par", ref _ic[1183]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[1185], Fn((V _arrowThis4609, int _argc4602, V S_4608, V _a4605, V _a4606, V _a4607, V[] _rest4603) => {
return NewObj(2).Put("S", S_4608).Put("L", Call(bbS_38, V.Undef, S_4608)).V;
}, 1, "", true));
feet_4601 = 0D;
InvokeC(B_4600, "forEach", ref _ic[1251], Fn((V _arrowThis4631, int _argc4621, V _a4623, V _a4624, V _a4625, V _a4626, V[] _rest4622) => {
double w_4632 = 0;
double h_4633 = 0;
double d_4634 = 0;
V S_4628 = default;
V L_4630 = default;
if (_a4623.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4623));
{ V _t4627 = Get(_a4623, "S");
S_4628 = _t4627; }
{ V _t4629 = Get(_a4623, "L");
L_4630 = _t4629; }
w_4632 = (ToNum(GetIdx(L_4630, 1D)) - ToNum(GetIdx(L_4630, 0D)));
h_4633 = (ToNum(GetIdx(L_4630, 3D)) - ToNum(GetIdx(L_4630, 2D)));
d_4634 = (ToNum(GetIdx(L_4630, 5D)) - ToNum(GetIdx(L_4630, 4D)));
if ((SEqS(GetC(S_4628, "mat", ref _ic[1186]), "wood") && (h_4633 < 5D))) {
V G1_4635 = default;
V G2_4636 = default;
V KN_4637 = default;
V SC_4638 = default;
V CV_4639 = default;
V WR_4640 = default;
G1_4635 = Call(dec_24, V.Undef, ((V)("#8e6a3e")), NewObj(1).Put("op", ((V)(0.5))).V);
G2_4636 = Call(dec_24, V.Undef, ((V)("#e2c08e")), NewObj(1).Put("op", ((V)(0.4))).V);
KN_4637 = Call(dec_24, V.Undef, ((V)("#6b4a26")), NewObj(1).Put("op", ((V)(0.7))).V);
SC_4638 = Call(dec_24, V.Undef, ((V)("#f2deb8")), NewObj(1).Put("op", ((V)(0.6))).V);
CV_4639 = Call(dec_24, V.Undef, ((V)("#5a3a1c")), NewObj(1).Put("op", ((V)(0.75))).V);
WR_4640 = Call(dec_24, V.Undef, ((V)("#7a5a34")), NewObj(1).Put("op", ((V)(0.35))).V);
InvokeC(GetC(S_4628, "faces", ref _ic[1187]), "forEach", ref _ic[1188], Fn((V _arrowThis4648, int _argc4641, V F_4647, V _a4644, V _a4645, V _a4646, V[] _rest4642) => {
if (Truthy(Call(bigF_82, V.Undef, F_4647, ((V)(6D))))) {
Call(grain_67, V.Undef, G1_4635, G2_4636, F_4647, R_4599, ((V)(1.1)), KN_4637);
}
return default;
}, 1, "", true));
InvokeC(InvokeC(GetC(S_4628, "faces", ref _ic[1211]), "filter", ref _ic[1212], Fn((V _arrowThis4694, int _argc4687, V F_4693, V _a4690, V _a4691, V _a4692, V[] _rest4688) => {
return ((GtN(GetIdx(GetC(F_4693, "n", ref _ic[1210]), 1D), 0.9) ? V.True : V.False) is var _t4695 && !Truthy(_t4695) ? _t4695 : Call(bigF_82, V.Undef, F_4693, ((V)(200D))));
}, 1, "", true)), "forEach", ref _ic[1213], Fn((V _arrowThis4656, int _argc4649, V F_4655, V _a4652, V _a4653, V _a4654, V[] _rest4650) => {
V G_4657 = default;
G_4657 = Call(fr2_39, V.Undef, F_4655);
Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis4664, int _argc4658, V _a4660, V _a4661, V _a4662, V _a4663, V[] _rest4659) => {
double a_4665 = 0;
double b_4666 = 0;
double th_4667 = 0;
double l_4668 = 0;
a_4665 = ((ToNum(Call(R_4599, V.Undef)) - 0.5) * 30D);
b_4666 = ((ToNum(Call(R_4599, V.Undef)) - 0.5) * 28D);
th_4667 = (ToNum(Call(R_4599, V.Undef)) * PI_22);
l_4668 = (2D + (ToNum(Call(R_4599, V.Undef)) * 5D));
InvokeC(SC_4638, "line", ref _ic[1192], Arr(InvokeC(G_4657, "at", ref _ic[1189], ((V)(a_4665)), ((V)(b_4666))), InvokeC(G_4657, "at", ref _ic[1190], ((V)((a_4665 + (FdLibm.Cos(th_4667) * l_4668)))), ((V)((b_4666 + (FdLibm.Sin(th_4667) * l_4668)))))), GetC(G_4657, "n", ref _ic[1191]), ((V)(0.22)));
return default;
}, 0, "", true));
InvokeC(CV_4639, "line", ref _ic[1195], Call(rep_29, V.Undef, ((V)(17D)), Fn((V _arrowThis4676, int _argc4669, V i_4675, V _a4672, V _a4673, V _a4674, V[] _rest4670) => {
double t_4677 = 0;
t_4677 = (((ToNum(i_4675) / 16D) * 2D) * PI_22);
return InvokeC(G_4657, "at", ref _ic[1193], ((V)((10D + ((((1.8 * 16D) * Pow(FdLibm.Sin(t_4677), 3D)) / 16D) * 1.6)))), ((V)(((-10D) + ((((((13D * FdLibm.Cos(t_4677)) - (5D * FdLibm.Cos((2D * t_4677)))) - (2D * FdLibm.Cos((3D * t_4677)))) - FdLibm.Cos((4D * t_4677))) / 16D) * 2.6)))));
return default;
}, 1, "", true)), GetC(G_4657, "n", ref _ic[1194]), ((V)(0.3)));
InvokeC(CV_4639, "line", ref _ic[1201], Arr(InvokeC(G_4657, "at", ref _ic[1196], ((V)(7.4)), ((V)((-7.6)))), InvokeC(G_4657, "at", ref _ic[1197], ((V)(8.4)), ((V)((-7.6)))), InvokeC(G_4657, "at", ref _ic[1198], ((V)(7.9)), ((V)((-7.6)))), InvokeC(G_4657, "at", ref _ic[1199], ((V)(7.9)), ((V)((-6.2))))), GetC(G_4657, "n", ref _ic[1200]), ((V)(0.25)));
InvokeC(CV_4639, "line", ref _ic[1206], Arr(InvokeC(G_4657, "at", ref _ic[1202], ((V)(11.6)), ((V)((-6.2)))), InvokeC(G_4657, "at", ref _ic[1203], ((V)(11.6)), ((V)((-7.6)))), InvokeC(G_4657, "at", ref _ic[1204], ((V)(12.6)), ((V)((-7.6))))), GetC(G_4657, "n", ref _ic[1205]), ((V)(0.25)));
InvokeC(WR_4640, "line", ref _ic[1209], Call(rep_29, V.Undef, ((V)(21D)), Fn((V _arrowThis4685, int _argc4678, V i_4684, V _a4681, V _a4682, V _a4683, V[] _rest4679) => {
double t_4686 = 0;
t_4686 = ((((ToNum(i_4684) / 20D) * 2D) * PI_22) * 0.92);
return InvokeC(G_4657, "at", ref _ic[1207], ((V)(((-11D) + (FdLibm.Cos(t_4686) * 3D)))), ((V)(((-10D) + (FdLibm.Sin(t_4686) * 3D)))));
return default;
}, 1, "", true)), GetC(G_4657, "n", ref _ic[1208]), ((V)(0.45)));
return default;
}, 1, "", true));
Call(on_4598, V.Undef, S_4628, Arr(G1_4635, G2_4636, KN_4637, SC_4638, CV_4639, WR_4640));
return default;
}
if (SEqS(GetC(S_4628, "mat", ref _ic[1214]), "wood")) {
V CH_4696 = default;
V CG_4697 = default;
V PE_4698 = default;
V ST_4699 = default;
V SL_4700 = default;
V bf_4701 = default;
Set(S_4628, "col", ((V)("#4f8f8a")));
Set(S_4628, "mat", ((V)("paint")));
CH_4696 = Call(dec_24, V.Undef, ((V)("#c49a62")));
CG_4697 = Call(dec_24, V.Undef, ((V)("#8e6a3e")), NewObj(1).Put("op", ((V)(0.5))).V);
PE_4698 = Call(dec_24, V.Undef, ((V)("#3b6f6b")), NewObj(1).Put("op", ((V)(0.6))).V);
ST_4699 = Call(dec_24, V.Undef, ((V)("#f2c94c")));
SL_4700 = Call(dec_24, V.Undef, ((V)("#fff3b0")), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(GetC(S_4628, "faces", ref _ic[1224]), "forEach", ref _ic[1225], Fn((V _arrowThis4709, int _argc4702, V F_4708, V _a4705, V _a4706, V _a4707, V[] _rest4703) => {
V G_4710 = default;
V P2_4711 = default;
V E_4712 = default;
if (!(Truthy(Call(bigF_82, V.Undef, F_4708, ((V)(40D)))))) {
return default;
}
G_4710 = Call(fr2_39, V.Undef, F_4708);
P2_4711 = Call(shrinkP_41, V.Undef, GetC(G_4710, "P", ref _ic[1215]), ((V)(0.86)));
E_4712 = Call(ext2_44, V.Undef, P2_4711);
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis4719, int _argc4713, V _a4715, V _a4716, V _a4717, V _a4718, V[] _rest4714) => {
V q_4720 = default;
double rx_4721 = 0;
double ry_4722 = 0;
double th_4723 = 0;
q_4720 = Arr(((V)((((ToNum(Call(R_4599, V.Undef)) - 0.5) * 2D) * ToNum(E_4712)))), ((V)((((ToNum(Call(R_4599, V.Undef)) - 0.5) * 2D) * ToNum(E_4712)))));
if (!(Truthy(Call(inP_43, V.Undef, P2_4711, q_4720)))) {
return default;
}
rx_4721 = (0.8 + (ToNum(Call(R_4599, V.Undef)) * 2.2));
ry_4722 = (0.5 + (ToNum(Call(R_4599, V.Undef)) * 1.1));
th_4723 = (ToNum(Call(R_4599, V.Undef)) * PI_22);
Call(spot_25, V.Undef, PE_4698, InvokeC(G_4710, "at", ref _ic[1216], GetIdx(q_4720, 0D), GetIdx(q_4720, 1D)), GetC(G_4710, "n", ref _ic[1217]), ((V)((rx_4721 + 0.35))), ((V)((ry_4722 + 0.35))), ((V)(th_4723)), ((V)(9D)));
Call(spot_25, V.Undef, CH_4696, InvokeC(G_4710, "at", ref _ic[1218], GetIdx(q_4720, 0D), GetIdx(q_4720, 1D)), GetC(G_4710, "n", ref _ic[1219]), ((V)(rx_4721)), ((V)(ry_4722)), ((V)(th_4723)), ((V)(9D)));
InvokeC(CG_4697, "line", ref _ic[1223], Arr(InvokeC(G_4710, "at", ref _ic[1220], ((V)((ToNum(GetIdx(q_4720, 0D)) - (rx_4721 * 0.7)))), GetIdx(q_4720, 1D)), InvokeC(G_4710, "at", ref _ic[1221], Add(GetIdx(q_4720, 0D), ((V)((rx_4721 * 0.7)))), GetIdx(q_4720, 1D))), GetC(G_4710, "n", ref _ic[1222]), ((V)(0.15)));
return default;
}, 0, "", true));
return default;
}, 1, "", true));
bf_4701 = GetIdx(InvokeC(GetC(S_4628, "faces", ref _ic[1227]), "filter", ref _ic[1228], Fn((V _arrowThis4731, int _argc4724, V F_4730, V _a4727, V _a4728, V _a4729, V[] _rest4725) => {
return ((GtN(GetIdx(GetC(F_4730, "n", ref _ic[1226]), 2D), 0.9) ? V.True : V.False) is var _t4732 && !Truthy(_t4732) ? _t4732 : Call(bigF_82, V.Undef, F_4730, ((V)(100D))));
}, 1, "", true)), 0D);
if (Truthy(bf_4701)) {
V G_4733 = default;
Tup c_4734 = default;
G_4733 = Call(fr2_39, V.Undef, bf_4701);
c_4734 = new Tup(((V)(11D)), ((V)(2D)));
InvokeC(ST_4699, "poly", ref _ic[1231], Call(rep_29, V.Undef, ((V)(10D)), Fn((V _arrowThis4742, int _argc4735, V i_4741, V _a4738, V _a4739, V _a4740, V[] _rest4736) => {
double a_4743 = 0;
double r_4744 = 0;
a_4743 = (((-PI_22) / 2D) + (((ToNum(i_4741) / 10D) * 2D) * PI_22));
r_4744 = (NumTruthy((ToNum(i_4741) % 2D)) ? 1.1 : 2.6);
return InvokeC(G_4733, "at", ref _ic[1229], Add(c_4734.Get(0), ((V)((FdLibm.Cos(a_4743) * r_4744)))), ((V)((ToNum(c_4734.Get(1)) - (FdLibm.Sin(a_4743) * r_4744)))));
return default;
}, 1, "", true)), GetC(G_4733, "n", ref _ic[1230]));
Call(spot_25, V.Undef, SL_4700, InvokeC(G_4733, "at", ref _ic[1232], ((V)((ToNum(c_4734.Get(0)) - 0.5))), Add(c_4734.Get(1), ((V)(0.6)))), GetC(G_4733, "n", ref _ic[1233]), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
}
Call(on_4598, V.Undef, S_4628, Arr(PE_4698, CH_4696, CG_4697, ST_4699, SL_4700));
return default;
}
if (SEqS(GetC(S_4628, "mat", ref _ic[1234]), "metal")) {
V RU_4745 = default;
V RL_4746 = default;
V SF_4747 = default;
RU_4745 = Call(dec_24, V.Undef, ((V)("#9a5a2e")), NewObj(1).Put("op", ((V)(0.55))).V);
RL_4746 = Call(dec_24, V.Undef, ((V)("#c9874a")), NewObj(1).Put("op", ((V)(0.45))).V);
SF_4747 = Call(dec_24, V.Undef, ((V)("#b9bec4")), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Call(sides_51, V.Undef, S_4628, ((V)(2D))), "forEach", ref _ic[1241], Fn((V _arrowThis4755, int _argc4748, V F_4754, V _a4751, V _a4752, V _a4753, V[] _rest4749) => {
V G_4756 = default;
V W_4757 = default;
V H_4758 = default;
if ((!(Truthy(Call(bigF_82, V.Undef, F_4754, ((V)(3D))))) || LtN(Call(R_4599, V.Undef), 0.55))) {
return default;
}
G_4756 = Call(fr2_39, V.Undef, F_4754);
{ Tup _t4759 = CallT(WH2_84, V.Undef, G_4756).Listed();
W_4757 = _t4759.Get(0);
H_4758 = _t4759.Get(1);
}
Call(rep_29, V.Undef, ((V)(2D)), Fn((V _arrowThis4767, int _argc4760, V k_4766, V _a4763, V _a4764, V _a4765, V[] _rest4761) => {
double b_4768 = 0;
b_4768 = (((ToNum(Call(R_4599, V.Undef)) - 0.5) * ToNum(H_4758)) * 0.8);
Call(spot_25, V.Undef, (Truthy(k_4766) ? RL_4746 : RU_4745), InvokeC(G_4756, "at", ref _ic[1235], ((V)(0D)), ((V)(b_4768))), GetC(G_4756, "n", ref _ic[1236]), ((V)(Min((ToNum(W_4757) * 0.4), 0.5))), ((V)((0.6 + (ToNum(Call(R_4599, V.Undef)) * 1.2)))), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
if (LtN(Call(R_4599, V.Undef), 0.4)) {
InvokeC(SF_4747, "line", ref _ic[1240], Arr(InvokeC(G_4756, "at", ref _ic[1237], ((V)(0D)), ((V)(((-ToNum(H_4758)) * 0.3)))), InvokeC(G_4756, "at", ref _ic[1238], ((V)(0D)), ((V)((((-ToNum(H_4758)) * 0.3) + 2.4))))), GetC(G_4756, "n", ref _ic[1239]), ((V)(Min((ToNum(W_4757) * 0.3), 0.35))));
}
return default;
}, 1, "", true));
Call(on_4598, V.Undef, S_4628, Arr(RU_4745, RL_4746, SF_4747));
if (((LtN(GetIdx(L_4630, 2D), 0.5) && (w_4632 < 5D)) && (h_4633 > 30D))) {
feet_4601++;
if ((feet_4601 != 3D)) {
double cx_4769 = 0;
double cz_4770 = 0;
cx_4769 = (ToNum(Add(GetIdx(L_4630, 0D), GetIdx(L_4630, 1D))) / 2D);
cz_4770 = (ToNum(Add(GetIdx(L_4630, 4D), GetIdx(L_4630, 5D))) / 2D);
Call(on_4598, V.Undef, S_4628, Arr(Call(cyl_14, V.Undef, ((V)(cx_4769)), ((V)(0D)), ((V)(cz_4770)), ((V)(((w_4632 / 2D) + 0.45))), ((V)(1.8)), ((V)("#242428")), NewObj(2).Put("n", ((V)(8D))).Put("mat", ((V)("pl"))).V)));
}
}
if (((GtN(GetIdx(L_4630, 2D), 30D) && (w_4632 < 5D)) && (h_4633 > 30D))) {
double cx_4771 = 0;
double cz_4772 = 0;
V pc_4773 = default;
double sg_4774 = 0;
cx_4771 = (ToNum(Add(GetIdx(L_4630, 0D), GetIdx(L_4630, 1D))) / 2D);
cz_4772 = (ToNum(Add(GetIdx(L_4630, 4D), GetIdx(L_4630, 5D))) / 2D);
pc_4773 = GetC(P_4596, "a", ref _ic[1242]);
sg_4774 = Sign(cx_4771);
Call(on_4598, V.Undef, S_4628, Arr(Call(ball_12, V.Undef, ((V)(cx_4771)), ((V)(43D)), ((V)((cz_4772 + 0.4))), ((V)(1.5)), pc_4773, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("mat", ((V)("fab"))).V), Call(ball_12, V.Undef, ((V)((cx_4771 - (sg_4774 * 0.4)))), ((V)(43.6)), ((V)((cz_4772 + 1.6))), ((V)(1.1)), pc_4773, NewObj(5).Put("sx", ((V)(1.5))).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("mat", ((V)("fab"))).V), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((cx_4771 + (sg_4774 * 0.6)))), ((V)((cz_4772 + 1.4))))).Put("a", ((V)(0.45))).Put("b", ((V)(0.45))).Put("n", ((V)(6D))).Put("rings", Arr(Arr(((V)(37.5)), ((V)(0D)), ((V)(1D))), Arr(((V)(42.4)), ((V)(0D)), ((V)(1D))))).Put("col", Call(shade_18, V.Undef, pc_4773, ((V)(0.9)))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V)));
}
return default;
}
if (SEq(GetC(S_4628, "col", ref _ic[1243]), GetC(P_4596, "a", ref _ic[1244]))) {
V GW_4775 = default;
V GD_4776 = default;
V ED_4777 = default;
Set(S_4628, "col", ((V)("#c8393b")));
GW_4775 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4628, "col", ref _ic[1245]), ((V)("#ffffff")), ((V)(0.85))), NewObj(1).Put("op", ((V)(0.5))).V);
GD_4776 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4628, "col", ref _ic[1246]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.35))).V);
ED_4777 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4628, "col", ref _ic[1247]), ((V)(0.6))), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(GetC(S_4628, "faces", ref _ic[1248]), "forEach", ref _ic[1249], Fn((V _arrowThis4785, int _argc4778, V F_4784, V _a4781, V _a4782, V _a4783, V[] _rest4779) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_4784, ((V)(3D)))))) {
return default;
}
Call(hatch_45, V.Undef, GW_4775, F_4784, ((V)(0D)), ((V)(3.4)), ((V)(1.5)), NewObj(1).Put("sh", ((V)(0.97))).V);
Call(hatch_45, V.Undef, GW_4775, F_4784, ((V)((PI_22 / 2D))), ((V)(3.4)), ((V)(1.5)), NewObj(1).Put("sh", ((V)(0.97))).V);
Call(hatch_45, V.Undef, GD_4776, F_4784, ((V)(0D)), ((V)(3.4)), ((V)(0.25)), NewObj(2).Put("sh", ((V)(0.97))).Put("ph", ((V)(1.7))).V);
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_4628, ((V)(2D))), "forEach", ref _ic[1250], Fn((V _arrowThis4793, int _argc4786, V F_4792, V _a4789, V _a4790, V _a4791, V[] _rest4787) => {
return Call(outline_47, V.Undef, ED_4777, F_4792, ((V)(0.95)), ((V)(0.4)));
}, 1, "", true));
Call(on_4598, V.Undef, S_4628, Arr(GW_4775, GD_4776, ED_4777));
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
Set(N_21, "fold25", Fn((V _arrowThis4801, int _argc4794, V S_4800, V _a4797, V _a4798, V _a4799, V[] _rest4795) => {
V B_4802 = default;
V D_4803 = default;
B_4802 = InvokeC(N_21, "rchair", ref _ic[1252], S_4800);
D_4803 = Object_assign(NewObj(0).V, B_4802);
Set(D_4803, "build", Fn((V _arrowThis4811, int _argc4804, V P_4810, V _a4807, V _a4808, V _a4809, V[] _rest4805) => {
V o_4812 = default;
o_4812 = InvokeC(B_4802, "build", ref _ic[1253], P_4810);
Call(foldTex_95, V.Undef, o_4812, P_4810);
return o_4812;
return default;
}, 1, "", true));
return D_4803;
return default;
}, 1, "", true));
wingGlue_96 = Fn((V _arrowThis4821, int _argc4813, V o_4819, V col_4820, V _a4817, V _a4818, V[] _rest4814) => {
V B_4822 = default;
B_4822 = InvokeC(InvokeC(InvokeC(o_4819, "filter", ref _ic[1259], Fn((V _arrowThis4846, int _argc4839, V S_4845, V _a4842, V _a4843, V _a4844, V[] _rest4840) => {
return ((S_4845 is var _t4847 && !Truthy(_t4847) ? _t4847 : GetC(S_4845, "pts", ref _ic[1256])) is var _t4848 && !Truthy(_t4848) ? _t4848 : GetC(GetC(S_4845, "pts", ref _ic[1257]), "length", ref _ic[1258]));
}, 1, "", true)), "map", ref _ic[1260], Fn((V _arrowThis4838, int _argc4831, V S_4837, V _a4834, V _a4835, V _a4836, V[] _rest4832) => {
return NewObj(2).Put("S", S_4837).Put("L", Call(bbS_38, V.Undef, S_4837)).V;
}, 1, "", true)), "filter", ref _ic[1261], Fn((V _arrowThis4830, int _argc4823, V b_4829, V _a4826, V _a4827, V _a4828, V[] _rest4824) => {
return (!(Truthy(GetC(GetC(b_4829, "S", ref _ic[1254]), "par", ref _ic[1255]))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(B_4822, "filter", ref _ic[1278], Fn((V _arrowThis4873, int _argc4866, V b_4872, V _a4869, V _a4870, V _a4871, V[] _rest4867) => {
return (((SEq(GetC(GetC(b_4872, "S", ref _ic[1273]), "col", ref _ic[1274]), col_4820) && GtN(GetIdx(GetC(b_4872, "L", ref _ic[1275]), 2D), 50D)) && ((ToNum(GetIdx(GetC(b_4872, "L", ref _ic[1276]), 1D)) - ToNum(GetIdx(GetC(b_4872, "L", ref _ic[1277]), 0D))) < 26D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[1279], Fn((V _arrowThis4856, int _argc4849, V w_4855, V _a4852, V _a4853, V _a4854, V[] _rest4850) => {
V r_4857 = default;
r_4857 = InvokeC(B_4822, "find", ref _ic[1270], Fn((V _arrowThis4865, int _argc4858, V b_4864, V _a4861, V _a4862, V _a4863, V[] _rest4859) => {
return ((((!SEq(b_4864, w_4855) && SEq(GetC(GetC(b_4864, "S", ref _ic[1262]), "col", ref _ic[1263]), col_4820)) && (System.Math.Abs((ToNum(GetIdx(GetC(b_4864, "L", ref _ic[1264]), 3D)) - ToNum(GetIdx(GetC(w_4855, "L", ref _ic[1265]), 2D)))) < 1.5)) && (Sign(ToNum(Add(GetIdx(GetC(b_4864, "L", ref _ic[1266]), 0D), GetIdx(GetC(b_4864, "L", ref _ic[1267]), 1D)))) == Sign(ToNum(Add(GetIdx(GetC(w_4855, "L", ref _ic[1268]), 0D), GetIdx(GetC(w_4855, "L", ref _ic[1269]), 1D)))))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(r_4857)) {
Set(GetC(w_4855, "S", ref _ic[1272]), "par", GetC(r_4857, "S", ref _ic[1271]));
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
wingTex_97 = Fn((V _arrowThis4883, int _argc4874, V o_4880, V P_4881, V li_4882, V _a4879, V[] _rest4875) => {
V on_4884 = default;
V R_4885 = default;
V B_4886 = default;
V legC_4887 = default;
V mc_4888 = default;
V WAL_4889 = default;
Call(thrFix_65, V.Undef, o_4880, P_4881);
on_4884 = Call(glue_27, V.Undef, o_4880);
R_4885 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("wg25").V((li_4882.IsNullish ? ((V)("m")) : li_4882)).End())));
B_4886 = Call(roles_80, V.Undef, o_4880, P_4881);
legC_4887 = GetC((InvokeC(B_4886, "find", ref _ic[1281], Fn((V _arrowThis4897, int _argc4890, V b_4896, V _a4893, V _a4894, V _a4895, V[] _rest4891) => {
return (SEqS(GetC(b_4896, "r", ref _ic[1280]), "leg") ? V.True : V.False);
}, 1, "", true)) is var _t4898 && Truthy(_t4898) ? _t4898 : NewObj(0).V), "S", ref _ic[1282]);
mc_4888 = (Truthy(legC_4887) ? GetC(legC_4887, "col", ref _ic[1283]) : V.Null);
WAL_4889 = ((V)("#6b4426"));
InvokeC(B_4886, "forEach", ref _ic[1303], Fn((V _arrowThis4911, int _argc4899, V _a4901, V _a4902, V _a4903, V _a4904, V[] _rest4900) => {
V W1_4912 = default;
V W2_4913 = default;
V F1_4914 = default;
V F2_4915 = default;
V F3_4916 = default;
V WL_4917 = default;
V Ls_4918 = default;
V S_4906 = default;
V L_4908 = default;
V r_4910 = default;
if (_a4901.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4901));
{ V _t4905 = Get(_a4901, "S");
S_4906 = _t4905; }
{ V _t4907 = Get(_a4901, "L");
L_4908 = _t4907; }
{ V _t4909 = Get(_a4901, "r");
r_4910 = _t4909; }
if ((SEqS(r_4910, "leg") || SEqS(r_4910, "rail"))) {
V G1_4919 = default;
V G2_4920 = default;
Set(S_4906, "col", WAL_4889);
Set(S_4906, "mat", ((V)("wood")));
Set(S_4906, "shine", ((V)(0D)));
G1_4919 = Call(dec_24, V.Undef, ((V)("#3e2614")), NewObj(1).Put("op", ((V)(0.5))).V);
G2_4920 = Call(dec_24, V.Undef, ((V)("#9a6a42")), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(GetC(S_4906, "faces", ref _ic[1285]), "forEach", ref _ic[1286], Fn((V _arrowThis4928, int _argc4921, V F_4927, V _a4924, V _a4925, V _a4926, V[] _rest4922) => {
if (Truthy((Call(bigF_82, V.Undef, F_4927, ((V)((SEqS(r_4910, "rail") ? 10D : 2D)))) is var _t4929 && !Truthy(_t4929) ? _t4929 : ((System.Math.Abs(ToNum(GetIdx(GetC(F_4927, "n", ref _ic[1284]), 1D))) < 0.5) ? V.True : V.False)))) {
Call(grain_67, V.Undef, G1_4919, G2_4920, F_4927, R_4885, ((V)((SEqS(r_4910, "rail") ? 0.9 : 0.7))));
}
return default;
}, 1, "", true));
Call(on_4884, V.Undef, S_4906, Arr(G1_4919, G2_4920));
if (SEqS(r_4910, "leg")) {
double cx_4930 = 0;
double cz_4931 = 0;
cx_4930 = (ToNum(Add(GetIdx(L_4908, 0D), GetIdx(L_4908, 1D))) / 2D);
cz_4931 = (ToNum(Add(GetIdx(L_4908, 4D), GetIdx(L_4908, 5D))) / 2D);
Call(on_4884, V.Undef, S_4906, Arr(Call(cyl_14, V.Undef, ((V)(cx_4930)), ((V)((-0.3))), ((V)(cz_4931)), ((V)(((ToNum(GetIdx(L_4908, 1D)) - ToNum(GetIdx(L_4908, 0D))) * 0.36))), ((V)(2.2)), ((V)("#d9a84a")), NewObj(3).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).Put("mat", ((V)("metal"))).V)));
}
return default;
}
if (!(Truthy(GetK(UPH_81, r_4910)))) {
return default;
}
W1_4912 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4906, "col", ref _ic[1287]), ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.28))).V);
W2_4913 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4906, "col", ref _ic[1288]), ((V)(0.78))), NewObj(1).Put("op", ((V)(0.3))).V);
F1_4914 = Call(dec_24, V.Undef, ((V)("#a04a2a")), NewObj(1).Put("op", ((V)(0.32))).V);
F2_4915 = Call(dec_24, V.Undef, ((V)("#fff3d6")), NewObj(1).Put("op", ((V)(0.35))).V);
F3_4916 = Call(dec_24, V.Undef, ((V)("#6a6a2a")), NewObj(1).Put("op", ((V)(0.28))).V);
WL_4917 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4906, "col", ref _ic[1289]), ((V)(0.7))), NewObj(1).Put("op", ((V)(0.75))).V);
Ls_4918 = Arr(W1_4912, W2_4913, F1_4914, F2_4915, F3_4916, WL_4917);
InvokeC(GetC(S_4906, "faces", ref _ic[1290]), "forEach", ref _ic[1291], Fn((V _arrowThis4939, int _argc4932, V F_4938, V _a4935, V _a4936, V _a4937, V[] _rest4933) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_4938, ((V)(6D)))))) {
return default;
}
Call(hatch_45, V.Undef, W1_4912, F_4938, ((V)((PI_22 / 4D))), ((V)(1.2)), ((V)(0.22)), NewObj(1).Put("sh", ((V)(0.98))).V);
Call(hatch_45, V.Undef, W2_4913, F_4938, ((V)(((-PI_22) / 4D))), ((V)(1.2)), ((V)(0.22)), NewObj(1).Put("sh", ((V)(0.98))).V);
Call(fleck_83, V.Undef, F1_4914, F2_4915, F_4938, R_4885, ((V)(0.05)), ((V)(0.22)));
Call(fleck_83, V.Undef, F3_4916, F2_4915, F_4938, R_4885, ((V)(0.03)), ((V)(0.2)));
return default;
}, 1, "", true));
if (SEqS(r_4910, "seat")) {
V CR_4940 = default;
Call(ringL_49, V.Undef, WL_4917, S_4906, ((V)(4D)), ((V)(6D)), ((V)(0.55)), ((V)(0.6)));
CR_4940 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4906, "col", ref _ic[1292]), ((V)(0.82))), NewObj(1).Put("op", ((V)(0.22))).V);
InvokeC(Call(caps_50, V.Undef, S_4906, ((V)(2D))), "forEach", ref _ic[1293], Fn((V _arrowThis4948, int _argc4941, V F_4947, V _a4944, V _a4945, V _a4946, V[] _rest4942) => {
return Call(crease_85, V.Undef, CR_4940, F_4947, R_4885, ((V)(2D)), ((V)(26D)), ((V)(26D)), ((V)(6D)));
}, 1, "", true));
InvokeC(Ls_4918, "push", ref _ic[1294], CR_4940);
}
if ((SEqS(r_4910, "back") && ((ToNum(GetC(GetC(S_4906, "pts", ref _ic[1295]), "length", ref _ic[1296])) % 5D) == 0D))) {
Call(ringL_49, V.Undef, WL_4917, S_4906, ((V)(3D)), ((V)(5D)), ((V)(0.55)), ((V)(0D)));
}
if ((SEqS(r_4910, "roll") && ((ToNum(GetC(GetC(S_4906, "pts", ref _ic[1297]), "length", ref _ic[1298])) % 4D) == 0D))) {
Call(ringL_49, V.Undef, WL_4917, S_4906, ((V)(0D)), ((V)(4D)), ((V)(0.45)), ((V)(0D)));
Call(ringL_49, V.Undef, WL_4917, S_4906, ((V)(3D)), ((V)(4D)), ((V)(0.45)), ((V)(0D)));
}
if ((SEqS(r_4910, "slab") && ((ToNum(GetIdx(L_4908, 1D)) - ToNum(GetIdx(L_4908, 0D))) < 30D))) {
InvokeC(GetC(S_4906, "faces", ref _ic[1301]), "forEach", ref _ic[1302], Fn((V _arrowThis4956, int _argc4949, V F_4955, V _a4952, V _a4953, V _a4954, V[] _rest4950) => {
if (Truthy((GetC(F_4955, "cap", ref _ic[1299]) is var _t4957 && !Truthy(_t4957) ? _t4957 : ((System.Math.Abs(ToNum(GetIdx(GetC(F_4955, "n", ref _ic[1300]), 2D))) > 0.8) ? V.True : V.False)))) {
Call(outline_47, V.Undef, WL_4917, F_4955, ((V)(0.94)), ((V)(0.5)));
}
return default;
}, 1, "", true));
}
Call(on_4884, V.Undef, S_4906, Ls_4918);
return default;
}, 1, "", true));
InvokeC(o_4880, "forEach", ref _ic[1308], Fn((V _arrowThis4965, int _argc4958, V S_4964, V _a4961, V _a4962, V _a4963, V[] _rest4959) => {
if (Truthy(((((S_4964 is var _t4966 && !Truthy(_t4966) ? _t4966 : GetC(S_4964, "par", ref _ic[1304])) is var _t4967 && !Truthy(_t4967) ? _t4967 : (!(Truthy(GetC(S_4964, "emit", ref _ic[1305]))) ? V.True : V.False)) is var _t4968 && !Truthy(_t4968) ? _t4968 : (SEqS(GetC(S_4964, "mat", ref _ic[1306]), "metal") ? V.True : V.False)) is var _t4969 && !Truthy(_t4969) ? _t4969 : (SEq(GetC(S_4964, "col", ref _ic[1307]), mc_4888) ? V.True : V.False)))) {
Set(S_4964, "col", Call(shade_18, V.Undef, WAL_4889, ((V)(1.1))));
Set(S_4964, "mat", ((V)("wood")));
Set(S_4964, "shine", ((V)(0D)));
}
return default;
}, 1, "", true));
if (li_4882.IsNullish) {
Call(armThrow_89, V.Undef, o_4880, B_4886, ((V)(1D)), ((V)("#a24a2c")), ((V)(1D)));
}
Call(wingGlue_96, V.Undef, o_4880, GetC(P_4881, "a", ref _ic[1309]));
return default;
}, 3, "", true);
Set(N_21, "wing25", Fn((V _arrowThis4977, int _argc4970, V S_4976, V _a4973, V _a4974, V _a4975, V[] _rest4971) => {
return Call(rsWrap_90, V.Undef, S_4976, wingTex_97);
}, 1, "", true));
{
V rs0_4978 = default;
rs0_4978 = GetC(N_21, "rsofa", ref _ic[1310]);
Set(N_21, "rsofa", Fn((V _arrowThis4986, int _argc4979, V S_4985, V _a4982, V _a4983, V _a4984, V[] _rest4980) => {
V D_4987 = default;
D_4987 = Call(rs0_4978, V.Undef, S_4985);
if (Truthy((GetC(D_4987, "layers", ref _ic[1311]) is var _t4988 && !Truthy(_t4988) ? _t4988 : (SEqN(GetC(GetC(D_4987, "layers", ref _ic[1312]), "length", ref _ic[1313]), 1D) ? V.True : V.False)))) {
Set(D_4987, "layers", Call(splitL_54, V.Undef, D_4987));
}
return D_4987;
return default;
}, 1, "", true));
}
cylPt_98 = FnTup((V _arrowThis5001, int _argc4989, V cx_4995, V cz_4996, V r_4997, V a_4998, V[] _rest4990) => {
V y_4999 = default;
V k_5000 = default;
y_4999 = (_argc4989 > 4 ? _rest4990[0] : V.Undef);
k_5000 = (_argc4989 > 5 ? _rest4990[1] : V.Undef);
return new Tup(Arr(Add(cx_4995, ((V)((FdLibm.Cos(ToNum(a_4998)) * ToNum(Add(r_4997, (k_5000 is var _t5002 && Truthy(_t5002) ? _t5002 : ((V)(0.06))))))))), y_4999, Add(cz_4996, ((V)((FdLibm.Sin(ToNum(a_4998)) * ToNum(Add(r_4997, (k_5000 is var _t5003 && Truthy(_t5003) ? _t5003 : ((V)(0.06)))))))))), Arr(((V)(FdLibm.Cos(ToNum(a_4998)))), ((V)(0D)), ((V)(FdLibm.Sin(ToNum(a_4998))))));
}, 6, "", true);
ringD_99 = Fn((V _arrowThis5019, int _argc5004, V D_5010, V cx_5011, V cz_5012, V r_5013, V[] _rest5005) => {
V A_5020 = default;
V B2_5021 = default;
V pts_5022 = default;
V nn_5023 = default;
V y_5014 = default;
V w_5015 = default;
V m_5016 = default;
V a0_5017 = default;
V a1_5018 = default;
y_5014 = (_argc5004 > 4 ? _rest5005[0] : V.Undef);
w_5015 = (_argc5004 > 5 ? _rest5005[1] : V.Undef);
m_5016 = (_argc5004 > 6 ? _rest5005[2] : V.Undef);
a0_5017 = (_argc5004 > 7 ? _rest5005[3] : V.Undef);
a1_5018 = (_argc5004 > 8 ? _rest5005[4] : V.Undef);
m_5016 = (m_5016 is var _t5024 && Truthy(_t5024) ? _t5024 : ((V)(28D)));
A_5020 = (a0_5017.IsNullish ? ((V)(0D)) : a0_5017);
B2_5021 = (a1_5018.IsNullish ? ((V)((2D * PI_22))) : a1_5018);
pts_5022 = Arr();
nn_5023 = Arr();
Call(rep_29, V.Undef, Add(m_5016, ((V)(1D))), Fn((V _arrowThis5032, int _argc5025, V i_5031, V _a5028, V _a5029, V _a5030, V[] _rest5026) => {
V p_5033 = default;
V n_5034 = default;
{ V _t5035 = Call(cylPt_98, V.Undef, cx_5011, cz_5012, r_5013, Add(A_5020, ((V)((((ToNum(B2_5021) - ToNum(A_5020)) * ToNum(i_5031)) / ToNum(m_5016))))), y_5014);
{ V _t5036 = ListOf(_t5035);
{ V _t5037 = GetIdx(_t5036, 0D);
p_5033 = _t5037; }
{ V _t5038 = GetIdx(_t5036, 1D);
n_5034 = _t5038; }
} }
InvokeC(pts_5022, "push", ref _ic[1314], p_5033);
InvokeC(nn_5023, "push", ref _ic[1315], n_5034);
return default;
}, 1, "", true));
InvokeC(D_5010, "line", ref _ic[1316], pts_5022, nn_5023, w_5015);
return default;
}, 9, "", true);
Set(N_21, "box25", Fn((V _arrowThis5046, int _argc5039, V S_5045, V _a5042, V _a5043, V _a5044, V[] _rest5040) => {
return NewObj(3).Put("w", ((V)(60D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis5054, int _argc5047, V P_5053, V _a5050, V _a5051, V _a5052, V[] _rest5048) => {
V CB_5055 = default;
V o_5056 = default;
V on_5057 = default;
V R_5058 = default;
double W_5059 = 0;
double H_5060 = 0;
double Dz_5061 = 0;
double E_5062 = 0;
V BX_5063 = default;
V BF_5064 = default;
V BN_5065 = default;
V fp_5066 = default;
V fl_5067 = default;
V FLU_5068 = default;
V FLL_5069 = default;
V SEAM_5070 = default;
V FOLD_5071 = default;
V TP_5072 = default;
V TL_5073 = default;
V TD_5074 = default;
V tape_5075 = default;
V DN_5076 = default;
V DC_5077 = default;
V INK_5078 = default;
V LB_5079 = default;
V BC_5080 = default;
V LT_5081 = default;
V LR_5082 = default;
double bx_5083 = 0;
V HO_5084 = default;
V HR_5085 = default;
V FR_5086 = default;
V MK_5087 = default;
V WS_5088 = default;
V CF_5089 = default;
V FC_5090 = default;
V BL_5091 = default;
V FW_5092 = default;
V FD_5093 = default;
V RM_5094 = default;
V RB_5095 = default;
V RG_5096 = default;
CB_5055 = ((V)("#c49a62"));
o_5056 = Arr();
on_5057 = Call(glue_27, V.Undef, o_5056);
R_5058 = Call(R0_28, V.Undef, ((V)("bx25")));
W_5059 = 28D;
H_5060 = 28D;
Dz_5061 = 21D;
E_5062 = 0.07;
BX_5063 = Call(box_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)(H_5060)), ((V)(42D)), CB_5055, NewObj(1).Put("r", ((V)(1D))).V);
InvokeC(o_5056, "push", ref _ic[1317], BX_5063);
BF_5064 = NewObj(5).Put("f", FnTup((V _arrowThis5105, int _argc5097, V u_5103, V v_5104, V _a5101, V _a5102, V[] _rest5098) => {
return new Tup(u_5103, v_5104, ((V)((Dz_5061 + E_5062))));
}, 2, "f", true)).Put("b", FnTup((V _arrowThis5114, int _argc5106, V u_5112, V v_5113, V _a5110, V _a5111, V[] _rest5107) => {
return new Tup(((V)((-ToNum(u_5112)))), v_5113, ((V)(((-Dz_5061) - E_5062))));
}, 2, "b", true)).Put("r", FnTup((V _arrowThis5123, int _argc5115, V u_5121, V v_5122, V _a5119, V _a5120, V[] _rest5116) => {
return new Tup(((V)((W_5059 + E_5062))), v_5122, ((V)((-ToNum(u_5121)))));
}, 2, "r", true)).Put("l", FnTup((V _arrowThis5132, int _argc5124, V u_5130, V v_5131, V _a5128, V _a5129, V[] _rest5125) => {
return new Tup(((V)(((-W_5059) - E_5062))), v_5131, u_5130);
}, 2, "l", true)).Put("t", FnTup((V _arrowThis5141, int _argc5133, V u_5139, V w_5140, V _a5137, V _a5138, V[] _rest5134) => {
return new Tup(u_5139, ((V)((H_5060 + E_5062))), w_5140);
}, 2, "t", true)).V;
BN_5065 = NewObj(5).Put("f", Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Put("b", Arr(((V)(0D)), ((V)(0D)), ((V)((-1D))))).Put("r", Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))).Put("l", Arr(((V)((-1D))), ((V)(0D)), ((V)(0D)))).Put("t", Arr(((V)(0D)), ((V)(1D)), ((V)(0D)))).V;
fp_5066 = Fn((V _arrowThis5151, int _argc5142, V D_5148, V s_5149, V Q_5150, V _a5147, V[] _rest5143) => {
return InvokeC(D_5148, "poly", ref _ic[1319], InvokeC(Q_5150, "map", ref _ic[1318], Fn((V _arrowThis5159, int _argc5152, V q_5158, V _a5155, V _a5156, V _a5157, V[] _rest5153) => {
return InvokeK(BF_5064, s_5149, GetIdx(q_5158, 0D), GetIdx(q_5158, 1D));
}, 1, "", true)), GetK(BN_5065, s_5149));
}, 3, "", true);
fl_5067 = Fn((V _arrowThis5171, int _argc5160, V D_5166, V s_5167, V Q_5168, V w_5169, V[] _rest5161) => {
V tp_5170 = default;
tp_5170 = (_argc5160 > 4 ? _rest5161[0] : V.Undef);
return InvokeC(D_5166, "line", ref _ic[1321], InvokeC(Q_5168, "map", ref _ic[1320], Fn((V _arrowThis5179, int _argc5172, V q_5178, V _a5175, V _a5176, V _a5177, V[] _rest5173) => {
return InvokeK(BF_5064, s_5167, GetIdx(q_5178, 0D), GetIdx(q_5178, 1D));
}, 1, "", true)), GetK(BN_5065, s_5167), w_5169, tp_5170);
}, 5, "", true);
FLU_5068 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, CB_5055, ((V)(0.86))), NewObj(1).Put("op", ((V)(0.35))).V);
FLL_5069 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, CB_5055, ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("op", ((V)(0.25))).V);
InvokeC(GetC(BX_5063, "faces", ref _ic[1324]), "forEach", ref _ic[1325], Fn((V _arrowThis5187, int _argc5180, V F_5186, V _a5183, V _a5184, V _a5185, V[] _rest5181) => {
if (Truthy(((GetC(F_5186, "cap", ref _ic[1322]) is var _t5188 && Truthy(_t5188) ? _t5188 : ((System.Math.Abs(ToNum(GetIdx(GetC(F_5186, "n", ref _ic[1323]), 1D))) > 0.5) ? V.True : V.False)) is var _t5189 && Truthy(_t5189) ? _t5189 : (!(Truthy(Call(bigF_82, V.Undef, F_5186, ((V)(60D))))) ? V.True : V.False)))) {
return default;
}
Call(hatch_45, V.Undef, Arr(FLU_5068, FLL_5069), F_5186, ((V)((PI_22 / 2D))), ((V)(1.1)), ((V)(0.18)), NewObj(1).Put("sh", ((V)(0.99))).V);
return default;
}, 1, "", true));
SEAM_5070 = Call(dec_24, V.Undef, ((V)("#6b4a26")), NewObj(1).Put("op", ((V)(0.75))).V);
FOLD_5071 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, CB_5055, ((V)(0.8))), NewObj(1).Put("op", ((V)(0.6))).V);
Call(fl_5067, V.Undef, SEAM_5070, ((V)("t")), Arr(Arr(((V)((-27D))), ((V)(0D))), Arr(((V)(27D)), ((V)(0D)))), ((V)(0.5)));
InvokeC(Arr(Arr(((V)("f")), ((V)(20D))), Arr(((V)("b")), ((V)(20D))), Arr(((V)("r")), ((V)(15D))), Arr(((V)("l")), ((V)(15D)))), "forEach", ref _ic[1326], Fn((V _arrowThis5201, int _argc5190, V _a5192, V _a5193, V _a5194, V _a5195, V[] _rest5191) => {
V s_5198 = default;
V a_5200 = default;
{ V _t5196 = ListOf(_a5192);
{ V _t5197 = GetIdx(_t5196, 0D);
s_5198 = _t5197; }
{ V _t5199 = GetIdx(_t5196, 1D);
a_5200 = _t5199; }
}
return Call(fl_5067, V.Undef, FOLD_5071, s_5198, Arr(Arr(((V)(((-ToNum(a_5200)) - 6D))), ((V)(26.6))), Arr(Add(a_5200, ((V)(6D))), ((V)(26.6)))), ((V)(0.3)));
}, 1, "", true));
TP_5072 = Call(dec_24, V.Undef, ((V)("#aeb4ba")));
TL_5073 = Call(dec_24, V.Undef, ((V)("#e6ebee")), NewObj(1).Put("op", ((V)(0.6))).V);
TD_5074 = Call(dec_24, V.Undef, ((V)("#6f767c")), NewObj(1).Put("op", ((V)(0.55))).V);
tape_5075 = Fn((V _arrowThis5211, int _argc5202, V s_5208, V Q_5209, V cr_5210, V _a5207, V[] _rest5203) => {
V a_5212 = default;
V b_5213 = default;
V c_5214 = default;
V d_5215 = default;
Call(fp_5066, V.Undef, TP_5072, s_5208, Q_5209);
{ V _t5216 = Q_5209;
{ V _t5217 = ListOf(_t5216);
{ V _t5218 = GetIdx(_t5217, 0D);
a_5212 = _t5218; }
{ V _t5219 = GetIdx(_t5217, 1D);
b_5213 = _t5219; }
{ V _t5220 = GetIdx(_t5217, 2D);
c_5214 = _t5220; }
{ V _t5221 = GetIdx(_t5217, 3D);
d_5215 = _t5221; }
} }
Call(rep_29, V.Undef, cr_5210, Fn((V _arrowThis5229, int _argc5222, V i_5228, V _a5225, V _a5226, V _a5227, V[] _rest5223) => {
double t_5230 = 0;
V p0_5231 = default;
V p1_5232 = default;
t_5230 = (ToNum(Add(i_5228, ((V)(0.5)))) / ToNum(cr_5210));
p0_5231 = Arr(Add(GetIdx(a_5212, 0D), ((V)(((ToNum(GetIdx(b_5213, 0D)) - ToNum(GetIdx(a_5212, 0D))) * t_5230)))), Add(GetIdx(a_5212, 1D), ((V)(((ToNum(GetIdx(b_5213, 1D)) - ToNum(GetIdx(a_5212, 1D))) * t_5230)))));
p1_5232 = Arr(Add(GetIdx(d_5215, 0D), ((V)(((ToNum(GetIdx(c_5214, 0D)) - ToNum(GetIdx(d_5215, 0D))) * t_5230)))), Add(GetIdx(d_5215, 1D), ((V)(((ToNum(GetIdx(c_5214, 1D)) - ToNum(GetIdx(d_5215, 1D))) * t_5230)))));
Call(fl_5067, V.Undef, (NumTruthy((ToNum(i_5228) % 2D)) ? TL_5073 : TD_5074), s_5208, Arr(p0_5231, Arr(((V)(((ToNum(Add(GetIdx(p0_5231, 0D), GetIdx(p1_5232, 0D))) / 2D) + ((ToNum(Call(R_5058, V.Undef)) - 0.5) * 0.8)))), ((V)((ToNum(Add(GetIdx(p0_5231, 1D), GetIdx(p1_5232, 1D))) / 2D)))), p1_5232), ((V)(0.14)));
return default;
}, 1, "", true));
Call(fl_5067, V.Undef, TL_5073, s_5208, Arr(d_5215, c_5214), ((V)(0.22)));
return default;
}, 3, "", true);
Call(tape_5075, V.Undef, ((V)("t")), Arr(Arr(((V)((-28D))), ((V)((-2.7)))), Arr(((V)(28D)), ((V)((-2.7)))), Arr(((V)(28D)), ((V)(2.7))), Arr(((V)((-28D))), ((V)(2.7)))), ((V)(46D)));
Call(tape_5075, V.Undef, ((V)("r")), InvokeC(InvokeC(Arr(Arr(((V)((-2.7))), ((V)(28D))), Arr(((V)(2.7)), ((V)(28D))), Arr(((V)(2.7)), ((V)(19.5))), Arr(((V)(1.3)), ((V)(20.6))), Arr(((V)(0D)), ((V)(19D))), Arr(((V)((-1.4))), ((V)(20.4))), Arr(((V)((-2.7))), ((V)(19.2)))), "slice", ref _ic[1327], ((V)(0D)), ((V)(4D))), "concat", ref _ic[1328], Arr()), ((V)(6D)));
Call(fp_5066, V.Undef, TP_5072, ((V)("r")), Arr(Arr(((V)(2.7)), ((V)(19.5))), Arr(((V)(1.3)), ((V)(20.6))), Arr(((V)(0D)), ((V)(19D))), Arr(((V)((-1.4))), ((V)(20.4))), Arr(((V)((-2.7))), ((V)(19.2))), Arr(((V)((-2.7))), ((V)(21D))), Arr(((V)(2.7)), ((V)(21D)))));
Call(tape_5075, V.Undef, ((V)("l")), Arr(Arr(((V)((-2.7))), ((V)(28D))), Arr(((V)(2.7)), ((V)(28D))), Arr(((V)(2.7)), ((V)(20D))), Arr(((V)((-2.7))), ((V)(20D)))), ((V)(6D)));
Call(fp_5066, V.Undef, TP_5072, ((V)("l")), Arr(Arr(((V)(2.7)), ((V)(20D))), Arr(((V)(1.6)), ((V)(18.8))), Arr(((V)(0.2)), ((V)(20.2))), Arr(((V)((-1.2))), ((V)(18.7))), Arr(((V)((-2.7))), ((V)(19.6))), Arr(((V)((-2.7))), ((V)(21D))), Arr(((V)(2.7)), ((V)(21D)))));
DN_5076 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, CB_5055, ((V)(0.72))), NewObj(1).Put("op", ((V)(0.45))).V);
DC_5077 = Call(dec_24, V.Undef, ((V)("#6b4a26")), NewObj(1).Put("op", ((V)(0.5))).V);
Call(fp_5066, V.Undef, DN_5076, ((V)("f")), Arr(Arr(((V)(20D)), ((V)(28D))), Arr(((V)(28D)), ((V)(28D))), Arr(((V)(28D)), ((V)(19D))), Arr(((V)(24D)), ((V)(22.5)))));
Call(fl_5067, V.Undef, DC_5077, ((V)("f")), Arr(Arr(((V)(20.5)), ((V)(27.6))), Arr(((V)(24.2)), ((V)(22.8))), Arr(((V)(27.6)), ((V)(19.6)))), ((V)(0.3)));
Call(fl_5067, V.Undef, DC_5077, ((V)("f")), Arr(Arr(((V)(23D)), ((V)(27.6))), Arr(((V)(25.2)), ((V)(24.6))), Arr(((V)(27.6)), ((V)(23.6)))), ((V)(0.22)));
Call(fp_5066, V.Undef, DN_5076, ((V)("t")), Arr(Arr(((V)(20D)), ((V)(21D))), Arr(((V)(28D)), ((V)(21D))), Arr(((V)(28D)), ((V)(15D))), Arr(((V)(23.5)), ((V)(18D)))));
Call(fl_5067, V.Undef, DC_5077, ((V)("t")), Arr(Arr(((V)(21D)), ((V)(20.6))), Arr(((V)(27.6)), ((V)(15.6)))), ((V)(0.25)));
Call(tape_5075, V.Undef, ((V)("f")), Arr(Arr(((V)(15.5)), ((V)(25.6))), Arr(((V)(17.4)), ((V)(27.8))), Arr(((V)(27.8)), ((V)(18.4))), Arr(((V)(25.9)), ((V)(16.2)))), ((V)(14D)));
Call(tape_5075, V.Undef, ((V)("f")), Arr(Arr(((V)(17D)), ((V)(17.4))), Arr(((V)(27.6)), ((V)(26.8))), Arr(((V)(26.2)), ((V)(28D))), Arr(((V)(15.6)), ((V)(18.8)))), ((V)(14D)));
INK_5078 = Call(dec_24, V.Undef, ((V)("#3a2a1c")), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(Arr(((V)((-17D))), ((V)((-9D)))), "forEach", ref _ic[1329], Fn((V _arrowThis5240, int _argc5233, V x_5239, V _a5236, V _a5237, V _a5238, V[] _rest5234) => {
Call(fl_5067, V.Undef, INK_5078, ((V)("f")), Arr(Arr(x_5239, ((V)(14D))), Arr(x_5239, ((V)(21.5)))), ((V)(0.75)));
Call(fp_5066, V.Undef, INK_5078, ((V)("f")), Arr(Arr(((V)((ToNum(x_5239) - 2D))), ((V)(21D))), Arr(Add(x_5239, ((V)(2D))), ((V)(21D))), Arr(x_5239, ((V)(24D)))));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(8D)), Fn((V _arrowThis5248, int _argc5241, V i_5247, V _a5244, V _a5245, V _a5246, V[] _rest5242) => {
return Call(fl_5067, V.Undef, INK_5078, ((V)("f")), Arr(Arr(((V)(((-20D) + (ToNum(i_5247) * 1.6)))), ((V)(11.6))), Arr(((V)(((-19.1) + (ToNum(i_5247) * 1.6)))), ((V)(11.6)))), ((V)(0.55)));
}, 1, "", true));
LB_5079 = Call(dec_24, V.Undef, ((V)("#f6f2e6")));
BC_5080 = Call(dec_24, V.Undef, ((V)("#1f1f22")));
LT_5081 = Call(dec_24, V.Undef, ((V)("#8a8a8e")), NewObj(1).Put("op", ((V)(0.8))).V);
LR_5082 = Call(dec_24, V.Undef, ((V)("#d9483b")));
Call(fp_5066, V.Undef, LB_5079, ((V)("f")), Arr(Arr(((V)((-6D))), ((V)(4D))), Arr(((V)(10D)), ((V)(4D))), Arr(((V)(10D)), ((V)(15D))), Arr(((V)((-6D))), ((V)(15D)))));
Call(fp_5066, V.Undef, LR_5082, ((V)("f")), Arr(Arr(((V)((-6D))), ((V)(13.6))), Arr(((V)(10D)), ((V)(13.6))), Arr(((V)(10D)), ((V)(15D))), Arr(((V)((-6D))), ((V)(15D)))));
bx_5083 = (-5D);
while ((bx_5083 < 3D)) {
double w_5249 = 0;
w_5249 = (0.15 + (ToNum(Call(R_5058, V.Undef)) * 0.45));
Call(fp_5066, V.Undef, BC_5080, ((V)("f")), Arr(Arr(((V)(bx_5083)), ((V)(5D))), Arr(((V)((bx_5083 + w_5249))), ((V)(5D))), Arr(((V)((bx_5083 + w_5249))), ((V)(9D))), Arr(((V)(bx_5083)), ((V)(9D)))));
bx_5083 = (bx_5083 + ((w_5249 + 0.2) + (ToNum(Call(R_5058, V.Undef)) * 0.35)));
}
Call(rep_29, V.Undef, ((V)(3D)), Fn((V _arrowThis5257, int _argc5250, V i_5256, V _a5253, V _a5254, V _a5255, V[] _rest5251) => {
return Call(fl_5067, V.Undef, LT_5081, ((V)("f")), Arr(Arr(((V)((-5D))), ((V)((11.8 - (ToNum(i_5256) * 1.1))))), Arr(((V)((8.5 - (ToNum(i_5256) * 1.6)))), ((V)((11.8 - (ToNum(i_5256) * 1.1)))))), ((V)(0.4)));
}, 1, "", true));
Call(fp_5066, V.Undef, BC_5080, ((V)("f")), Arr(Arr(((V)(4.4)), ((V)(5D))), Arr(((V)(9D)), ((V)(5D))), Arr(((V)(9D)), ((V)(9.6))), Arr(((V)(4.4)), ((V)(9.6)))));
Call(fp_5066, V.Undef, LB_5079, ((V)("f")), Arr(Arr(((V)(5.4)), ((V)(6D))), Arr(((V)(8D)), ((V)(6D))), Arr(((V)(8D)), ((V)(8.6))), Arr(((V)(5.4)), ((V)(8.6)))));
HO_5084 = Call(dec_24, V.Undef, ((V)("#2a1a0e")));
HR_5085 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, CB_5055, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(Arr(((V)("r")), ((V)("l"))), "forEach", ref _ic[1332], Fn((V _arrowThis5265, int _argc5258, V s_5264, V _a5261, V _a5262, V _a5263, V[] _rest5259) => {
V Q_5266 = default;
Q_5266 = Call(rep_29, V.Undef, ((V)(14D)), FnTup((V _arrowThis5274, int _argc5267, V i_5273, V _a5270, V _a5271, V _a5272, V[] _rest5268) => {
double a_5275 = 0;
double c_5276 = 0;
double sn_5277 = 0;
a_5275 = (((ToNum(i_5273) / 14D) * 2D) * PI_22);
c_5276 = FdLibm.Cos(a_5275);
sn_5277 = FdLibm.Sin(a_5275);
return new Tup(((V)(((c_5276 * 4.6) + (Sign(c_5276) * 1.4)))), ((V)((20.5 + (sn_5277 * 1.6)))));
return default;
}, 1, "", true));
Call(fp_5066, V.Undef, HO_5084, s_5264, Q_5266);
Call(fl_5067, V.Undef, HR_5085, s_5264, InvokeC(InvokeC(Q_5266, "slice", ref _ic[1330], ((V)(7D))), "concat", ref _ic[1331], Arr(GetIdx(Q_5266, 0D))), ((V)(0.3)));
return default;
}, 1, "", true));
FR_5086 = Call(dec_24, V.Undef, ((V)("#c8393b")), NewObj(1).Put("op", ((V)(0.85))).V);
Call(fl_5067, V.Undef, FR_5086, ((V)("r")), Arr(Arr(((V)((-11D))), ((V)(6D))), Arr(((V)(9D)), ((V)(6D))), Arr(((V)(9D)), ((V)(14D))), Arr(((V)((-11D))), ((V)(14D))), Arr(((V)((-11D))), ((V)(6D)))), ((V)(0.55)));
Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis5285, int _argc5278, V i_5284, V _a5281, V _a5282, V _a5283, V[] _rest5279) => {
double x_5286 = 0;
x_5286 = ((-9.4) + (ToNum(i_5284) * 2.6));
Call(fl_5067, V.Undef, FR_5086, ((V)("r")), Arr(Arr(((V)(x_5286)), ((V)(8.2))), Arr(((V)(x_5286)), ((V)(11.8)))), ((V)(0.7)));
Call(fl_5067, V.Undef, FR_5086, ((V)("r")), Arr(Arr(((V)(x_5286)), ((V)(11.8))), Arr(((V)((x_5286 + 1.3))), ((V)(11.8)))), ((V)(0.6)));
if (NumTruthy((ToNum(i_5284) % 2D))) {
Call(fl_5067, V.Undef, FR_5086, ((V)("r")), Arr(Arr(((V)(x_5286)), ((V)(10D))), Arr(((V)((x_5286 + 1D))), ((V)(10D)))), ((V)(0.5)));
}
return default;
}, 1, "", true));
Call(fl_5067, V.Undef, FR_5086, ((V)("r")), Arr(Arr(((V)(11.5)), ((V)(14D))), Arr(((V)(14.5)), ((V)(14D))), Arr(((V)(13.6)), ((V)(10.5))), Arr(((V)(12.4)), ((V)(10.5))), Arr(((V)(11.5)), ((V)(14D)))), ((V)(0.4)));
Call(fl_5067, V.Undef, FR_5086, ((V)("r")), Arr(Arr(((V)(13D)), ((V)(10.5))), Arr(((V)(13D)), ((V)(7.4)))), ((V)(0.4)));
Call(fl_5067, V.Undef, FR_5086, ((V)("r")), Arr(Arr(((V)(11.8)), ((V)(7.2))), Arr(((V)(14.2)), ((V)(7.2)))), ((V)(0.4)));
MK_5087 = Call(dec_24, V.Undef, ((V)("#1a1a1e")), NewObj(1).Put("op", ((V)(0.85))).V);
Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis5294, int _argc5287, V i_5293, V _a5290, V _a5291, V _a5292, V[] _rest5288) => {
double x_5295 = 0;
x_5295 = ((-14D) + (ToNum(i_5293) * 3.1));
Call(fl_5067, V.Undef, MK_5087, ((V)("b")), Arr(Arr(((V)(x_5295)), ((V)((15D + ((ToNum(i_5293) % 2D) * 0.6))))), Arr(((V)((x_5295 + 1.2))), ((V)((18.5 + ((ToNum(i_5293) % 3D) * 0.3))))), Arr(((V)((x_5295 + 2.2))), ((V)(15.4)))), ((V)(0.55)), ((V)(1D)));
return default;
}, 1, "", true));
Call(fl_5067, V.Undef, MK_5087, ((V)("b")), Arr(Arr(((V)((-15D))), ((V)(13.2))), Arr(((V)(14D)), ((V)(13.6)))), ((V)(0.4)), ((V)(1D)));
WS_5088 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, CB_5055, ((V)(0.7))), NewObj(1).Put("op", ((V)(0.4))).V);
InvokeC(Arr(((V)("f")), ((V)("r")), ((V)("b"))), "forEach", ref _ic[1334], Fn((V _arrowThis5303, int _argc5296, V s_5302, V _a5299, V _a5300, V _a5301, V[] _rest5297) => {
double a_5304 = 0;
a_5304 = ((SEqS(s_5302, "f") || SEqS(s_5302, "b")) ? 28D : 21D);
Call(fp_5066, V.Undef, WS_5088, s_5302, InvokeC(Arr(Arr(((V)((-a_5304))), ((V)(0.2)))), "concat", ref _ic[1333], Call(rep_29, V.Undef, ((V)(13D)), FnTup((V _arrowThis5312, int _argc5305, V i_5311, V _a5308, V _a5309, V _a5310, V[] _rest5306) => {
return new Tup(((V)(((-a_5304) + (((ToNum(i_5311) * 2D) * a_5304) / 12D)))), ((V)((2.4 + (FdLibm.Sin((ToNum(i_5311) * 1.7)) * 0.9)))));
}, 1, "", true)), Arr(Arr(((V)(a_5304)), ((V)(0.2))))));
return default;
}, 1, "", true));
CF_5089 = Call(dec_24, V.Undef, ((V)("#6b3f22")), NewObj(1).Put("op", ((V)(0.5))).V);
Call(fl_5067, V.Undef, CF_5089, ((V)("t")), Call(rep_29, V.Undef, ((V)(23D)), FnTup((V _arrowThis5320, int _argc5313, V i_5319, V _a5316, V _a5317, V _a5318, V[] _rest5314) => {
double a_5321 = 0;
a_5321 = ((((ToNum(i_5319) / 22D) * 2D) * PI_22) * 0.9);
return new Tup(((V)((15D + (FdLibm.Cos(a_5321) * 3.3)))), ((V)(((-12D) + (FdLibm.Sin(a_5321) * 3.3)))));
return default;
}, 1, "", true)), ((V)(0.5)));
Call(on_5057, V.Undef, BX_5063, Arr(FLU_5068, FLL_5069, WS_5088, FOLD_5071, SEAM_5070, DN_5076, DC_5077, TP_5072, TD_5074, TL_5073, INK_5078, LB_5079, LR_5082, BC_5080, LT_5081, HO_5084, HR_5085, FR_5086, MK_5087, CF_5089));
FC_5090 = ((V)("#7fa8cf"));
BL_5091 = Call(box_13, V.Undef, ((V)((-8D))), ((V)(H_5060)), ((V)(5D)), ((V)(30D)), ((V)(3.2)), ((V)(24D)), FC_5090, NewObj(4).Put("r", ((V)(1.4))).Put("bev", ((V)(1.2))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V);
FW_5092 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.75))).V);
FD_5093 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, FC_5090, ((V)(0.78))), NewObj(1).Put("op", ((V)(0.6))).V);
Call(on_5057, V.Undef, BX_5063, Arr(BL_5091));
InvokeC(Call(caps_50, V.Undef, BL_5091, ((V)(2D))), "forEach", ref _ic[1339], Fn((V _arrowThis5329, int _argc5322, V F_5328, V _a5325, V _a5326, V _a5327, V[] _rest5323) => {
V G_5330 = default;
Call(dots_48, V.Undef, FW_5092, F_5328, ((V)(4.2)), ((V)(0.55)), NewObj(3).Put("sh", ((V)(0.86))).Put("stag", ((V)(1D))).Put("m", ((V)(5D))).V);
G_5330 = Call(fr2_39, V.Undef, F_5328);
InvokeC(FD_5093, "line", ref _ic[1338], Arr(InvokeC(G_5330, "at", ref _ic[1335], ((V)((-14D))), ((V)(2D))), InvokeC(G_5330, "at", ref _ic[1336], ((V)(14D)), ((V)(2.5)))), GetC(G_5330, "n", ref _ic[1337]), ((V)(0.35)));
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, BL_5091, ((V)(1D))), "forEach", ref _ic[1341], Fn((V _arrowThis5338, int _argc5331, V F_5337, V _a5334, V _a5335, V _a5336, V[] _rest5332) => {
if (GtN(GetIdx(GetC(F_5337, "n", ref _ic[1340]), 2D), 0.7)) {
Call(wavy_46, V.Undef, FD_5093, F_5337, FnTup((V _arrowThis5347, int _argc5339, V t_5345, V G_5346, V _a5343, V _a5344, V[] _rest5340) => {
V Wd_5348 = default;
{ Tup _t5349 = CallT(WH2_84, V.Undef, G_5346).Listed();
Wd_5348 = _t5349.Get(0);
}
return new Tup(((V)((((-ToNum(Wd_5348)) / 2D) + (ToNum(Wd_5348) * ToNum(t_5345))))), ((V)((FdLibm.Sin((ToNum(t_5345) * 20D)) * 0.4))));
return default;
}, 2, "", true), ((V)(24D)), ((V)(0.3)));
}
return default;
}, 1, "", true));
RM_5094 = Call(box_13, V.Undef, ((V)((-4D))), ((V)((H_5060 + 3.2))), ((V)(0D)), ((V)(4.4)), ((V)(1.5)), ((V)(12D)), ((V)("#2a2b30")), NewObj(3).Put("r", ((V)(1D))).Put("yaw", ((V)(0.45))).Put("mat", ((V)("pl"))).V);
RB_5095 = Call(dec_24, V.Undef, ((V)("#d9483b")));
RG_5096 = Call(dec_24, V.Undef, ((V)("#9aa1a6")));
Call(on_5057, V.Undef, BL_5091, Arr(FW_5092, FD_5093, RM_5094));
{
double c_5350 = 0;
double s_5351 = 0;
V Pt_5352 = default;
c_5350 = FdLibm.Cos(0.45);
s_5351 = FdLibm.Sin(0.45);
Pt_5352 = FnTup((V _arrowThis5361, int _argc5353, V a_5359, V b_5360, V _a5357, V _a5358, V[] _rest5354) => {
return new Tup(((V)((((-4D) + (ToNum(a_5359) * c_5350)) + (ToNum(b_5360) * s_5351)))), ((V)((H_5060 + 4.78))), ((V)((((-ToNum(a_5359)) * s_5351) + (ToNum(b_5360) * c_5350)))));
}, 2, "", true);
Call(spot_25, V.Undef, RB_5095, Call(Pt_5352, V.Undef, ((V)(0D)), ((V)((-4D)))), Y3_37, ((V)(0.7)), ((V)(0.7)), ((V)(0D)), ((V)(8D)));
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis5369, int _argc5362, V i_5368, V _a5365, V _a5366, V _a5367, V[] _rest5363) => {
return Call(spot_25, V.Undef, RG_5096, Call(Pt_5352, V.Undef, ((V)((NumTruthy((ToNum(i_5368) % 2D)) ? 0.9 : (-0.9)))), ((V)(((-1D) + (System.Math.Floor((ToNum(i_5368) / 2D)) * 1.6))))), Y3_37, ((V)(0.45)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_5057, V.Undef, RM_5094, Arr(RB_5095, RG_5096));
}
return o_5056;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
Set(N_21, "papasan25", Fn((V _arrowThis5377, int _argc5370, V S_5376, V _a5373, V _a5374, V _a5375, V[] _rest5371) => {
return NewObj(6).Put("w", ((V)(84D))).Put("d", ((V)(80D))).Put("round", ((V)(1D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(6D))).Put("h", ((V)(40D))).V)).Put("build", Fn((V _arrowThis5385, int _argc5378, V P_5384, V _a5381, V _a5382, V _a5383, V[] _rest5379) => {
V V_5386 = default;
V RT_5387 = default;
V BK_5388 = default;
V BR_5389 = default;
V o_5390 = default;
V on_5391 = default;
V R_5392 = default;
V BW_5393 = default;
V RIM_5394 = default;
V CU_5395 = default;
V PL_5396 = default;
V W1_5397 = default;
V W2_5398 = default;
V BD_5399 = default;
V RB1_5400 = default;
double ca_5401 = 0;
double cb_5402 = 0;
double cc_5403 = 0;
double cy0_5404 = 0;
V sp_5405 = default;
V D1_5406 = default;
V D2_5407 = default;
V PLT_5408 = default;
V PLL_5409 = default;
V BTN_5410 = default;
V BTH_5411 = default;
V WL_5412 = default;
V PG_5413 = default;
V CH_5414 = default;
V E1_5415 = default;
V E2_5416 = default;
V_5386 = GetC(P_5384, "a", ref _ic[1342]);
RT_5387 = ((V)("#c99a5a"));
BK_5388 = ((V)("#2c2d31"));
BR_5389 = ((V)("#d9a84a"));
o_5390 = Arr();
on_5391 = Call(glue_27, V.Undef, o_5390);
R_5392 = Call(R0_28, V.Undef, ((V)("pp25")));
InvokeC(o_5390, "push", ref _ic[1343], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(3D)), BK_5388, NewObj(3).Put("n", ((V)(22D))).Put("mat", ((V)("metal"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.88))))).V), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(8D)), ((V)(2.4)), BR_5389, NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(5.4)), ((V)(0D)), ((V)(3.4)), ((V)(8D)), BK_5388, NewObj(2).Put("n", ((V)(10D))).Put("mat", ((V)("metal"))).V), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(13.4)), ((V)(2D)), ((V)(12D)), ((V)(2.6)), BR_5389, NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V));
BW_5393 = Call(cyl_14, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(2D)), ((V)(38D)), ((V)(22D)), RT_5387, NewObj(4).Put("n", ((V)(28D))).Put("rz", ((V)(34D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(22D)), ((V)(0D)), ((V)(1D))))).Put("mat", ((V)("wood"))).V);
RIM_5394 = Call(arcW_16, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(2D)), ((V)(39D)), ((V)(35D)), ((V)(2.4)), ((V)(2.4)), ((V)(0D)), ((V)((2D * PI_22))), Call(shade_18, V.Undef, RT_5387, ((V)(0.8))), NewObj(2).Put("n", ((V)(28D))).Put("mat", ((V)("wood"))).V);
CU_5395 = Call(ball_12, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(4D)), ((V)(33D)), V_5386, NewObj(7).Put("sy", ((V)(0.32))).Put("sz", ((V)(0.85))).Put("k", ((V)(6D))).Put("n", ((V)(24D))).Put("soft", ((V)(1D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).V);
PL_5396 = Call(pillowZ_17, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-18D))), ((V)(46D)), ((V)(22D)), ((V)(12D)), Call(shade_18, V.Undef, V_5386, ((V)(1.08))), NewObj(2).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V);
InvokeC(o_5390, "push", ref _ic[1344], BW_5393);
Call(on_5391, V.Undef, BW_5393, Arr(RIM_5394, CU_5395));
Call(on_5391, V.Undef, CU_5395, Arr(PL_5396));
W1_5397 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, RT_5387, ((V)(0.72))), NewObj(1).Put("op", ((V)(0.55))).V);
W2_5398 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, RT_5387, ((V)("#fff1d0")), ((V)(0.35))), NewObj(1).Put("op", ((V)(0.5))).V);
BD_5399 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, RT_5387, ((V)(0.62))), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(GetC(BW_5393, "faces", ref _ic[1346]), "forEach", ref _ic[1347], Fn((V _arrowThis5424, int _argc5417, V F_5423, V _a5420, V _a5421, V _a5422, V[] _rest5418) => {
if (Truthy((GetC(F_5423, "cap", ref _ic[1345]) is var _t5425 && Truthy(_t5425) ? _t5425 : (!(Truthy(Call(bigF_82, V.Undef, F_5423, ((V)(6D))))) ? V.True : V.False)))) {
return default;
}
Call(hatch_45, V.Undef, W1_5397, F_5423, ((V)((PI_22 / 4D))), ((V)(1.8)), ((V)(0.5)), NewObj(1).Put("sh", ((V)(0.98))).V);
Call(hatch_45, V.Undef, W2_5398, F_5423, ((V)(((-PI_22) / 4D))), ((V)(1.8)), ((V)(0.5)), NewObj(2).Put("sh", ((V)(0.98))).Put("ph", ((V)(0.9))).V);
return default;
}, 1, "", true));
InvokeC(Arr(((V)(21D)), ((V)(25.5)), ((V)(30D))), "forEach", ref _ic[1351], Fn((V _arrowThis5433, int _argc5426, V y_5432, V _a5429, V _a5430, V _a5431, V[] _rest5427) => {
double t_5434 = 0;
double k_5435 = 0;
V pts_5436 = default;
V nn_5437 = default;
t_5434 = ((ToNum(y_5432) - 16D) / 22D);
k_5435 = ((t_5434 < 0.36) ? (0.32 + (((0.72 - 0.32) * t_5434) / 0.36)) : ((t_5434 < 0.73) ? (0.72 + ((0.22 * (t_5434 - 0.36)) / 0.37)) : (0.94 + ((0.06 * (t_5434 - 0.73)) / 0.27))));
pts_5436 = Arr();
nn_5437 = Arr();
Call(rep_29, V.Undef, ((V)(49D)), Fn((V _arrowThis5445, int _argc5438, V i_5444, V _a5441, V _a5442, V _a5443, V[] _rest5439) => {
double a_5446 = 0;
a_5446 = (((ToNum(i_5444) / 48D) * 2D) * PI_22);
InvokeC(pts_5436, "push", ref _ic[1348], Arr(((V)((((FdLibm.Cos(a_5446) * 38D) * k_5435) * 1.012))), y_5432, ((V)((2D + (((FdLibm.Sin(a_5446) * 34D) * k_5435) * 1.012))))));
InvokeC(nn_5437, "push", ref _ic[1349], Arr(((V)(FdLibm.Cos(a_5446))), ((V)((-0.3))), ((V)(FdLibm.Sin(a_5446)))));
return default;
}, 1, "", true));
InvokeC(BD_5399, "line", ref _ic[1350], pts_5436, nn_5437, ((V)(0.8)));
return default;
}, 1, "", true));
RB1_5400 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, RT_5387, ((V)(0.6))), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(GetC(RIM_5394, "faces", ref _ic[1352]), "forEach", ref _ic[1353], Fn((V _arrowThis5454, int _argc5447, V F_5453, V _a5450, V _a5451, V _a5452, V[] _rest5448) => {
if (Truthy(Call(bigF_82, V.Undef, F_5453, ((V)(1D))))) {
Call(hatch_45, V.Undef, RB1_5400, F_5453, ((V)((PI_22 / 2.6))), ((V)(0.9)), ((V)(0.22)), NewObj(1).Put("sh", ((V)(0.99))).V);
}
return default;
}, 1, "", true));
Call(on_5391, V.Undef, BW_5393, Arr(W1_5397, W2_5398, BD_5399));
Call(on_5391, V.Undef, RIM_5394, Arr(RB1_5400));
ca_5401 = 33D;
cb_5402 = 28.05;
cc_5403 = 10.56;
cy0_5404 = (32D + cc_5403);
sp_5405 = FnTup((V _arrowThis5464, int _argc5455, V x_5461, V z_5462, V k_5463, V _a5460, V[] _rest5456) => {
double e_5465 = 0;
double y_5466 = 0;
V n_5467 = default;
e_5465 = ((1D - Pow((ToNum(x_5461) / ca_5401), 2D)) - Pow(((ToNum(z_5462) - 4D) / cb_5402), 2D));
y_5466 = (cy0_5404 + (cc_5403 * System.Math.Sqrt(Max(0D, e_5465))));
n_5467 = Call(nz_35, V.Undef, Arr(((V)(((ToNum(x_5461) / ca_5401) / ca_5401))), ((V)((((y_5466 - cy0_5404) / cc_5403) / cc_5403))), ((V)((((ToNum(z_5462) - 4D) / cb_5402) / cb_5402)))));
return new Tup(Call(add_30, V.Undef, Arr(x_5461, ((V)(y_5466)), z_5462), Call(mul_32, V.Undef, n_5467, (k_5463 is var _t5468 && Truthy(_t5468) ? _t5468 : ((V)(0.1))))), n_5467);
return default;
}, 3, "", true);
{ Tup _t5469 = new Tup(Call(dec_24, V.Undef, Call(mix_19, V.Undef, V_5386, ((V)("#ffffff")), ((V)(0.22))), NewObj(1).Put("op", ((V)(0.2))).V), Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5386, ((V)(0.86))), NewObj(1).Put("op", ((V)(0.18))).V)).Listed();
D1_5406 = _t5469.Get(0);
D2_5407 = _t5469.Get(1);
}
PLT_5408 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5386, ((V)(0.68))), NewObj(1).Put("op", ((V)(0.55))).V);
PLL_5409 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, V_5386, ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("op", ((V)(0.35))).V);
BTN_5410 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5386, ((V)(0.5))));
BTH_5411 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, V_5386, ((V)("#ffffff")), ((V)(0.4))), NewObj(1).Put("op", ((V)(0.7))).V);
WL_5412 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5386, ((V)(0.7))), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(GetC(CU_5395, "faces", ref _ic[1355]), "forEach", ref _ic[1356], Fn((V _arrowThis5477, int _argc5470, V F_5476, V _a5473, V _a5474, V _a5475, V[] _rest5471) => {
if (Truthy(((GtN(GetIdx(GetC(F_5476, "n", ref _ic[1354]), 1D), 0.5) ? V.True : V.False) is var _t5478 && !Truthy(_t5478) ? _t5478 : Call(bigF_82, V.Undef, F_5476, ((V)(20D)))))) {
Call(velvet_58, V.Undef, D1_5406, D2_5407, F_5476, R_5392, ((V)(1D)));
}
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(8D)), Fn((V _arrowThis5486, int _argc5479, V i_5485, V _a5482, V _a5483, V _a5484, V[] _rest5480) => {
double a_5487 = 0;
double bx_5488 = 0;
double bz_5489 = 0;
V L_5490 = default;
V L2_5491 = default;
Tup q_5492 = default;
V L3_5493 = default;
a_5487 = ((((ToNum(i_5485) / 8D) * 2D) * PI_22) + 0.2);
bx_5488 = (FdLibm.Cos(a_5487) * 15D);
bz_5489 = (6D + (FdLibm.Sin(a_5487) * 12D));
L_5490 = Call(rep_29, V.Undef, ((V)(9D)), FnTup((V _arrowThis5501, int _argc5494, V j_5500, V _a5497, V _a5498, V _a5499, V[] _rest5495) => {
return CallT(sp_5405, V.Undef, ((V)(((bx_5488 * ToNum(j_5500)) / 8D))), ((V)((6D + (((bz_5489 - 6D) * ToNum(j_5500)) / 8D)))));
}, 1, "", true));
InvokeC(PLT_5408, "line", ref _ic[1359], InvokeC(L_5490, "map", ref _ic[1357], Fn((V _arrowThis5509, int _argc5502, V q_5508, V _a5505, V _a5506, V _a5507, V[] _rest5503) => {
return GetIdx(q_5508, 0D);
}, 1, "", true)), InvokeC(L_5490, "map", ref _ic[1358], Fn((V _arrowThis5517, int _argc5510, V q_5516, V _a5513, V _a5514, V _a5515, V[] _rest5511) => {
return GetIdx(q_5516, 1D);
}, 1, "", true)), ((V)(0.5)), ((V)(1D)));
L2_5491 = Call(rep_29, V.Undef, ((V)(9D)), FnTup((V _arrowThis5525, int _argc5518, V j_5524, V _a5521, V _a5522, V _a5523, V[] _rest5519) => {
return CallT(sp_5405, V.Undef, ((V)((((bx_5488 * ToNum(j_5524)) / 8D) + 0.8))), ((V)(((6D + (((bz_5489 - 6D) * ToNum(j_5524)) / 8D)) + 0.6))));
}, 1, "", true));
InvokeC(PLL_5409, "line", ref _ic[1362], InvokeC(L2_5491, "map", ref _ic[1360], Fn((V _arrowThis5533, int _argc5526, V q_5532, V _a5529, V _a5530, V _a5531, V[] _rest5527) => {
return GetIdx(q_5532, 0D);
}, 1, "", true)), InvokeC(L2_5491, "map", ref _ic[1361], Fn((V _arrowThis5541, int _argc5534, V q_5540, V _a5537, V _a5538, V _a5539, V[] _rest5535) => {
return GetIdx(q_5540, 1D);
}, 1, "", true)), ((V)(0.3)), ((V)(1D)));
q_5492 = CallT(sp_5405, V.Undef, ((V)(bx_5488)), ((V)(bz_5489)), ((V)(0.15)));
Call(spot_25, V.Undef, BTN_5410, q_5492.Get(0), q_5492.Get(1), ((V)(1.2)), ((V)(1.2)), ((V)(0D)), ((V)(8D)));
Call(spot_25, V.Undef, BTH_5411, Call(add_30, V.Undef, q_5492.Get(0), Arr(((V)((-0.3))), ((V)(0.05)), ((V)((-0.3))))), q_5492.Get(1), ((V)(0.45)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
L3_5493 = Call(rep_29, V.Undef, ((V)(7D)), FnTup((V _arrowThis5549, int _argc5542, V j_5548, V _a5545, V _a5546, V _a5547, V[] _rest5543) => {
double t_5550 = 0;
double r_5551 = 0;
t_5550 = ((a_5487 + (PI_22 / 8D)) + ((ToNum(j_5548) - 3D) * 0.07));
r_5551 = (1D + (ToNum(j_5548) * 0D));
return CallT(sp_5405, V.Undef, ((V)((FdLibm.Cos(t_5550) * 22D))), ((V)((6D + (FdLibm.Sin(t_5550) * 17.6)))));
return default;
}, 1, "", true));
InvokeC(PLT_5408, "line", ref _ic[1365], InvokeC(L3_5493, "map", ref _ic[1363], Fn((V _arrowThis5559, int _argc5552, V q2_5558, V _a5555, V _a5556, V _a5557, V[] _rest5553) => {
return GetIdx(q2_5558, 0D);
}, 1, "", true)), InvokeC(L3_5493, "map", ref _ic[1364], Fn((V _arrowThis5567, int _argc5560, V q2_5566, V _a5563, V _a5564, V _a5565, V[] _rest5561) => {
return GetIdx(q2_5566, 1D);
}, 1, "", true)), ((V)(0.3)), ((V)(1D)));
return default;
}, 1, "", true));
{
Tup q_5568 = default;
q_5568 = CallT(sp_5405, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0.15)));
Call(spot_25, V.Undef, BTN_5410, q_5568.Get(0), q_5568.Get(1), ((V)(1.8)), ((V)(1.8)), ((V)(0D)), ((V)(10D)));
Call(spot_25, V.Undef, BTH_5411, Call(add_30, V.Undef, q_5568.Get(0), Arr(((V)((-0.4))), ((V)(0.05)), ((V)((-0.4))))), q_5568.Get(1), ((V)(0.6)), ((V)(0.5)), ((V)(0D)), ((V)(6D)));
}
if (((ToNum(GetC(GetC(CU_5395, "pts", ref _ic[1366]), "length", ref _ic[1367])) % 7D) == 0D)) {
Call(ringL_49, V.Undef, WL_5412, CU_5395, ((V)(3D)), ((V)(7D)), ((V)(0.75)), ((V)(0.2)));
}
Call(on_5391, V.Undef, CU_5395, Arr(D1_5406, D2_5407, PLT_5408, PLL_5409, BTN_5410, BTH_5411, WL_5412));
PG_5413 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5386, ((V)(0.62))), NewObj(1).Put("op", ((V)(0.85))).V);
CH_5414 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5386, ((V)(0.8))), NewObj(1).Put("op", ((V)(0.45))).V);
{ Tup _t5569 = new Tup(Call(dec_24, V.Undef, Call(mix_19, V.Undef, V_5386, ((V)("#ffffff")), ((V)(0.22))), NewObj(1).Put("op", ((V)(0.2))).V), Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5386, ((V)(0.86))), NewObj(1).Put("op", ((V)(0.16))).V)).Listed();
E1_5415 = _t5569.Get(0);
E2_5416 = _t5569.Get(1);
}
InvokeC(GetC(PL_5396, "faces", ref _ic[1374]), "forEach", ref _ic[1375], Fn((V _arrowThis5577, int _argc5570, V F_5576, V _a5573, V _a5574, V _a5575, V[] _rest5571) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_5576, ((V)(20D)))))) {
return default;
}
if (Truthy(GetC(F_5576, "cap", ref _ic[1368]))) {
V G_5578 = default;
Call(velvet_58, V.Undef, E1_5415, E2_5416, F_5576, R_5392, ((V)(2D)));
Call(outline_47, V.Undef, PG_5413, F_5576, ((V)(0.93)), ((V)(0.6)));
G_5578 = Call(fr2_39, V.Undef, F_5576);
InvokeC(Arr(((V)((-11D))), ((V)(0D)), ((V)(11D))), "forEach", ref _ic[1373], Fn((V _arrowThis5586, int _argc5579, V a_5585, V _a5582, V _a5583, V _a5584, V[] _rest5580) => {
return InvokeC(CH_5414, "line", ref _ic[1372], Arr(InvokeC(G_5578, "at", ref _ic[1369], a_5585, ((V)((-8D)))), InvokeC(G_5578, "at", ref _ic[1370], a_5585, ((V)(8D)))), GetC(G_5578, "n", ref _ic[1371]), ((V)(0.45)), ((V)(1D)));
}, 1, "", true));
}
return default;
}, 1, "", true));
Call(on_5391, V.Undef, PL_5396, Arr(E1_5415, E2_5416, PG_5413, CH_5414));
{
double a_5587 = 0;
double x_5588 = 0;
double z_5589 = 0;
V TS_5590 = default;
a_5587 = (PI_22 * 0.72);
x_5588 = (FdLibm.Cos(a_5587) * 39.6);
z_5589 = (2D + (FdLibm.Sin(a_5587) * 35.6));
TS_5590 = ((V)("#e0b34a"));
Call(on_5391, V.Undef, RIM_5394, Arr(Call(ball_12, V.Undef, ((V)(x_5588)), ((V)(35.4)), ((V)(z_5589)), ((V)(1.3)), TS_5590, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("mat", ((V)("fab"))).V), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(x_5588)), ((V)(z_5589)))).Put("a", ((V)(0.6))).Put("b", ((V)(0.6))).Put("n", ((V)(6D))).Put("rings", Arr(Arr(((V)(29.2)), ((V)(0D)), ((V)(1.8))), Arr(((V)(33.4)), ((V)(0D)), ((V)(0.9))), Arr(((V)(35.6)), ((V)(0D)), ((V)(0.5))))).Put("col", Call(shade_18, V.Undef, TS_5590, ((V)(0.9)))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V)));
}
return o_5390;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
Set(N_21, "cattree25", Fn((V _arrowThis5598, int _argc5591, V S_5597, V _a5594, V _a5595, V _a5596, V[] _rest5592) => {
return NewObj(3).Put("w", ((V)(70D))).Put("d", ((V)(60D))).Put("build", Fn((V _arrowThis5606, int _argc5599, V P_5605, V _a5602, V _a5603, V _a5604, V[] _rest5600) => {
V FE_5607 = default;
V BI_5608 = default;
V o_5609 = default;
V on_5610 = default;
V R_5611 = default;
V felt_5612 = default;
V BASE_5613 = default;
V logs_5614 = default;
V LG_5615 = default;
V SI_5616 = default;
V SD_5617 = default;
V SL_5618 = default;
V POD_5619 = default;
V PC_5620 = default;
V PT_5621 = default;
V BED_5622 = default;
FE_5607 = GetC(P_5605, "a", ref _ic[1376]);
BI_5608 = ((V)("#ece6da"));
o_5609 = Arr();
on_5610 = Call(glue_27, V.Undef, o_5609);
R_5611 = Call(R0_28, V.Undef, ((V)("ct25")));
felt_5612 = FnTup((V _arrowThis5631, int _argc5623, V S0_5629, V d0_5630, V _a5627, V _a5628, V[] _rest5624) => {
V F1_5632 = default;
V F2_5633 = default;
F1_5632 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S0_5629, "col", ref _ic[1377]), ((V)(0.86))), NewObj(1).Put("op", ((V)(0.35))).V);
F2_5633 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S0_5629, "col", ref _ic[1378]), ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.3))).V);
InvokeC(GetC(S0_5629, "faces", ref _ic[1379]), "forEach", ref _ic[1380], Fn((V _arrowThis5641, int _argc5634, V F_5640, V _a5637, V _a5638, V _a5639, V[] _rest5635) => {
if (Truthy(Call(bigF_82, V.Undef, F_5640, ((V)(8D))))) {
Call(fleck_83, V.Undef, F1_5632, F2_5633, F_5640, R_5611, (d0_5630 is var _t5642 && Truthy(_t5642) ? _t5642 : ((V)(0.12))), ((V)(0.25)));
}
return default;
}, 1, "", true));
return new Tup(F1_5632, F2_5633);
return default;
}, 2, "", true);
BASE_5613 = Call(box_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(6D)), ((V)(56D)), FE_5607, NewObj(3).Put("r", ((V)(6D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V);
InvokeC(o_5609, "push", ref _ic[1381], BASE_5613);
{
V ST_5643 = default;
ST_5643 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, FE_5607, ((V)("#ffffff")), ((V)(0.55))), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(Call(caps_50, V.Undef, BASE_5613, ((V)(2D))), "forEach", ref _ic[1389], Fn((V _arrowThis5651, int _argc5644, V F_5650, V _a5647, V _a5648, V _a5649, V[] _rest5645) => {
V G_5652 = default;
V P2_5653 = default;
G_5652 = Call(fr2_39, V.Undef, F_5650);
P2_5653 = Call(shrinkP_41, V.Undef, GetC(G_5652, "P", ref _ic[1382]), ((V)(0.9)));
InvokeC(P2_5653, "forEach", ref _ic[1388], Fn((V _arrowThis5662, int _argc5654, V p_5660, V i_5661, V _a5658, V _a5659, V[] _rest5655) => {
V q_5663 = default;
double L_5664 = 0;
double n_5665 = 0;
q_5663 = GetIdx(P2_5653, (ToNum(Add(i_5661, ((V)(1D)))) % ToNum(GetC(P2_5653, "length", ref _ic[1383]))));
L_5664 = Hypot((ToNum(GetIdx(q_5663, 0D)) - ToNum(GetIdx(p_5660, 0D))), (ToNum(GetIdx(q_5663, 1D)) - ToNum(GetIdx(p_5660, 1D))));
n_5665 = Max(1D, System.Math.Floor((L_5664 / 1.6)));
Call(rep_29, V.Undef, ((V)(n_5665)), Fn((V _arrowThis5673, int _argc5666, V k_5672, V _a5669, V _a5670, V _a5671, V[] _rest5667) => {
double t0_5674 = 0;
double t1_5675 = 0;
t0_5674 = (ToNum(k_5672) / n_5665);
t1_5675 = (t0_5674 + (0.55 / n_5665));
InvokeC(ST_5643, "line", ref _ic[1387], Arr(InvokeC(G_5652, "at", ref _ic[1384], Add(GetIdx(p_5660, 0D), ((V)(((ToNum(GetIdx(q_5663, 0D)) - ToNum(GetIdx(p_5660, 0D))) * t0_5674)))), Add(GetIdx(p_5660, 1D), ((V)(((ToNum(GetIdx(q_5663, 1D)) - ToNum(GetIdx(p_5660, 1D))) * t0_5674))))), InvokeC(G_5652, "at", ref _ic[1385], Add(GetIdx(p_5660, 0D), ((V)(((ToNum(GetIdx(q_5663, 0D)) - ToNum(GetIdx(p_5660, 0D))) * t1_5675)))), Add(GetIdx(p_5660, 1D), ((V)(((ToNum(GetIdx(q_5663, 1D)) - ToNum(GetIdx(p_5660, 1D))) * t1_5675)))))), GetC(G_5652, "n", ref _ic[1386]), ((V)(0.3)));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
return default;
}, 1, "", true));
Call(on_5610, V.Undef, BASE_5613, InvokeC(Call(felt_5612, V.Undef, BASE_5613), "concat", ref _ic[1390], Arr(ST_5643)));
}
logs_5614 = Arr(Arr(((V)((-20D))), ((V)(6D)), ((V)(5.5)), ((V)(6D)), ((V)(34D))), Arr(((V)(18D)), ((V)((-8D))), ((V)(6D)), ((V)(6D)), ((V)(94D))), Arr(((V)(22D)), ((V)(16D)), ((V)(4D)), ((V)(6D)), ((V)(50D))));
LG_5615 = InvokeC(logs_5614, "map", ref _ic[1391], Fn((V _arrowThis5693, int _argc5676, V _a5678, V _a5679, V _a5680, V _a5681, V[] _rest5677) => {
V x_5684 = default;
V z_5686 = default;
V r_5688 = default;
V y_5690 = default;
V h_5692 = default;
{ V _t5682 = ListOf(_a5678);
{ V _t5683 = GetIdx(_t5682, 0D);
x_5684 = _t5683; }
{ V _t5685 = GetIdx(_t5682, 1D);
z_5686 = _t5685; }
{ V _t5687 = GetIdx(_t5682, 2D);
r_5688 = _t5687; }
{ V _t5689 = GetIdx(_t5682, 3D);
y_5690 = _t5689; }
{ V _t5691 = GetIdx(_t5682, 4D);
h_5692 = _t5691; }
}
return Call(cyl_14, V.Undef, x_5684, y_5690, z_5686, r_5688, h_5692, BI_5608, NewObj(2).Put("n", ((V)(16D))).Put("mat", ((V)("wood"))).V);
}, 1, "", true));
InvokeSpread(o_5609, "push", new ArrBuilder().Spread(LG_5615).V);
InvokeC(LG_5615, "forEach", ref _ic[1393], Fn((V _arrowThis5702, int _argc5694, V S0_5700, V i_5701, V _a5698, V _a5699, V[] _rest5695) => {
V x_5703 = default;
V z_5704 = default;
V r_5705 = default;
V y_5706 = default;
V h_5707 = default;
V LN_5708 = default;
V LS_5709 = default;
V PE_5710 = default;
V KN_5711 = default;
{ V _t5712 = GetK(logs_5614, i_5701);
{ V _t5713 = ListOf(_t5712);
{ V _t5714 = GetIdx(_t5713, 0D);
x_5703 = _t5714; }
{ V _t5715 = GetIdx(_t5713, 1D);
z_5704 = _t5715; }
{ V _t5716 = GetIdx(_t5713, 2D);
r_5705 = _t5716; }
{ V _t5717 = GetIdx(_t5713, 3D);
y_5706 = _t5717; }
{ V _t5718 = GetIdx(_t5713, 4D);
h_5707 = _t5718; }
} }
LN_5708 = Call(dec_24, V.Undef, ((V)("#2e2a26")), NewObj(1).Put("op", ((V)(0.85))).V);
LS_5709 = Call(dec_24, V.Undef, ((V)("#8a8278")), NewObj(1).Put("op", ((V)(0.5))).V);
PE_5710 = Call(dec_24, V.Undef, ((V)("#fffaf0")), NewObj(1).Put("op", ((V)(0.9))).V);
KN_5711 = Call(dec_24, V.Undef, ((V)("#3a332c")));
Call(rep_29, V.Undef, ((V)(Round((ToNum(h_5707) * 0.9)))), Fn((V _arrowThis5725, int _argc5719, V _a5721, V _a5722, V _a5723, V _a5724, V[] _rest5720) => {
double a_5726 = 0;
V yy_5727 = default;
V p_5728 = default;
V n_5729 = default;
a_5726 = ((ToNum(Call(R_5611, V.Undef)) * 2D) * PI_22);
yy_5727 = Add(Add(y_5706, ((V)(1D))), ((V)((ToNum(Call(R_5611, V.Undef)) * (ToNum(h_5707) - 2D)))));
{ V _t5730 = Call(cylPt_98, V.Undef, x_5703, z_5704, r_5705, ((V)(a_5726)), yy_5727);
{ V _t5731 = ListOf(_t5730);
{ V _t5732 = GetIdx(_t5731, 0D);
p_5728 = _t5732; }
{ V _t5733 = GetIdx(_t5731, 1D);
n_5729 = _t5733; }
} }
Call(spot_25, V.Undef, (LtN(Call(R_5611, V.Undef), 0.7) ? LN_5708 : LS_5709), p_5728, n_5729, ((V)((0.6 + (ToNum(Call(R_5611, V.Undef)) * 1.6)))), ((V)((0.16 + (ToNum(Call(R_5611, V.Undef)) * 0.16)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
Call(rep_29, V.Undef, ((V)(Max(1D, Round((ToNum(h_5707) / 30D))))), Fn((V _arrowThis5740, int _argc5734, V _a5736, V _a5737, V _a5738, V _a5739, V[] _rest5735) => {
double a_5741 = 0;
V yy_5742 = default;
V p_5743 = default;
V n_5744 = default;
V p2_5745 = default;
V p3_5746 = default;
a_5741 = ((ToNum(Call(R_5611, V.Undef)) * 2D) * PI_22);
yy_5742 = Add(Add(y_5706, ((V)(6D))), ((V)((ToNum(Call(R_5611, V.Undef)) * (ToNum(h_5707) - 12D)))));
{ V _t5747 = Call(cylPt_98, V.Undef, x_5703, z_5704, r_5705, ((V)(a_5741)), yy_5742);
{ V _t5748 = ListOf(_t5747);
{ V _t5749 = GetIdx(_t5748, 0D);
p_5743 = _t5749; }
{ V _t5750 = GetIdx(_t5748, 1D);
n_5744 = _t5750; }
} }
Call(spot_25, V.Undef, KN_5711, p_5743, n_5744, ((V)(1.8)), ((V)(0.9)), ((V)(0D)), ((V)(10D)));
{ V _t5751 = Call(cylPt_98, V.Undef, x_5703, z_5704, r_5705, ((V)((a_5741 - 0.25))), Add(yy_5742, ((V)(1.4))));
{ V _t5752 = ListOf(_t5751);
{ V _t5753 = GetIdx(_t5752, 0D);
p2_5745 = _t5753; }
} }
{ V _t5754 = Call(cylPt_98, V.Undef, x_5703, z_5704, r_5705, ((V)((a_5741 + 0.25))), Add(yy_5742, ((V)(1.4))));
{ V _t5755 = ListOf(_t5754);
{ V _t5756 = GetIdx(_t5755, 0D);
p3_5746 = _t5756; }
} }
InvokeC(KN_5711, "line", ref _ic[1392], Arr(p2_5745, Call(add_30, V.Undef, p_5743, Arr(((V)(0D)), ((V)(0.4)), ((V)(0D)))), p3_5746), n_5744, ((V)(0.35)));
return default;
}, 0, "", true));
Call(rep_29, V.Undef, ((V)(Round((ToNum(h_5707) / 16D)))), Fn((V _arrowThis5763, int _argc5757, V _a5759, V _a5760, V _a5761, V _a5762, V[] _rest5758) => {
double a_5764 = 0;
V yy_5765 = default;
a_5764 = ((ToNum(Call(R_5611, V.Undef)) * 2D) * PI_22);
yy_5765 = Add(Add(y_5706, ((V)(4D))), ((V)((ToNum(Call(R_5611, V.Undef)) * (ToNum(h_5707) - 8D)))));
Call(ringD_99, V.Undef, PE_5710, x_5703, z_5704, Add(r_5705, ((V)(0.05))), yy_5765, ((V)(0.45)), ((V)(6D)), ((V)(a_5764)), ((V)((a_5764 + 0.7))));
return default;
}, 0, "", true));
Call(on_5610, V.Undef, S0_5700, Arr(LS_5709, LN_5708, KN_5711, PE_5710));
return default;
}, 2, "", true));
SI_5616 = Call(cyl_14, V.Undef, ((V)(18D)), ((V)(10D)), ((V)((-8D))), ((V)(6.9)), ((V)(44D)), ((V)("#cdb58a")), NewObj(2).Put("n", ((V)(18D))).Put("mat", ((V)("fab"))).V);
SD_5617 = Call(dec_24, V.Undef, ((V)("#9a8456")), NewObj(1).Put("op", ((V)(0.7))).V);
SL_5618 = Call(dec_24, V.Undef, ((V)("#efe0bc")), NewObj(1).Put("op", ((V)(0.5))).V);
Call(on_5610, V.Undef, GetIdx(LG_5615, 1D), Arr(SI_5616));
{
V y_5766 = default;
y_5766 = ((V)(10.6));
while (true) {
V y_5766_it = y_5766;
if (!(LtN(y_5766_it, 54D))) break;
V pts_5768 = default;
V nn_5769 = default;
pts_5768 = Arr();
nn_5769 = Arr();
Call(rep_29, V.Undef, ((V)(25D)), Fn((V _arrowThis5777, int _argc5770, V i_5776, V _a5773, V _a5774, V _a5775, V[] _rest5771) => {
double a_5778 = 0;
V p_5779 = default;
V n_5780 = default;
a_5778 = (((ToNum(i_5776) / 24D) * 2D) * PI_22);
{ V _t5781 = Call(cylPt_98, V.Undef, ((V)(18D)), ((V)((-8D))), ((V)(6.9)), ((V)(a_5778)), Add(y_5766_it, ((V)(((ToNum(i_5776) / 24D) * 0.9)))));
{ V _t5782 = ListOf(_t5781);
{ V _t5783 = GetIdx(_t5782, 0D);
p_5779 = _t5783; }
{ V _t5784 = GetIdx(_t5782, 1D);
n_5780 = _t5784; }
} }
InvokeC(pts_5768, "push", ref _ic[1394], p_5779);
InvokeC(nn_5769, "push", ref _ic[1395], n_5780);
return default;
}, 1, "", true));
InvokeC((NumTruthy((Round((ToNum(y_5766_it) / 0.9)) % 2D)) ? SD_5617 : SL_5618), "line", ref _ic[1396], pts_5768, nn_5769, ((V)(0.3)));
y_5766 = y_5766_it;
y_5766 = Add(y_5766, ((V)(0.9)));
}
}
Call(on_5610, V.Undef, SI_5616, Arr(SD_5617, SL_5618));
POD_5619 = Call(box_13, V.Undef, ((V)((-20D))), ((V)(40D)), ((V)(5D)), ((V)(30D)), ((V)(24D)), ((V)(28D)), FE_5607, NewObj(3).Put("r", ((V)(10D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V);
PC_5620 = Call(box_13, V.Undef, ((V)(22D)), ((V)(56D)), ((V)(16D)), ((V)(24D)), ((V)(3D)), ((V)(24D)), Call(shade_18, V.Undef, FE_5607, ((V)(1.05))), NewObj(2).Put("r", ((V)(11D))).Put("mat", ((V)("fab"))).V);
PT_5621 = Call(cyl_14, V.Undef, ((V)(18D)), ((V)(100D)), ((V)((-8D))), ((V)(17D)), ((V)(4D)), Call(shade_18, V.Undef, FE_5607, ((V)(1.05))), NewObj(2).Put("n", ((V)(22D))).Put("mat", ((V)("fab"))).V);
InvokeC(o_5609, "push", ref _ic[1397], POD_5619, PC_5620, PT_5621);
{
V HO_5785 = default;
V HR_5786 = default;
V STc_5787 = default;
double zf_5788 = 0;
V Q_5789 = default;
HO_5785 = Call(dec_24, V.Undef, ((V)("#2a2420")));
HR_5786 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, FE_5607, ((V)("#ffffff")), ((V)(0.35))));
STc_5787 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, FE_5607, ((V)("#ffffff")), ((V)(0.6))), NewObj(1).Put("op", ((V)(0.85))).V);
zf_5788 = ((5D + 14D) + 0.08);
Q_5789 = Call(rep_29, V.Undef, ((V)(20D)), FnTup((V _arrowThis5797, int _argc5790, V i_5796, V _a5793, V _a5794, V _a5795, V[] _rest5791) => {
double a_5798 = 0;
a_5798 = (((ToNum(i_5796) / 20D) * 2D) * PI_22);
return new Tup(((V)(((-20D) + (FdLibm.Cos(a_5798) * 7.5)))), ((V)((51D + (FdLibm.Sin(a_5798) * 7.8)))), ((V)(zf_5788)));
return default;
}, 1, "", true));
InvokeC(HO_5785, "poly", ref _ic[1398], Q_5789, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(HR_5786, "line", ref _ic[1400], InvokeC(Q_5789, "concat", ref _ic[1399], Arr(GetIdx(Q_5789, 0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.2)));
Call(rep_29, V.Undef, ((V)(20D)), Fn((V _arrowThis5806, int _argc5799, V i_5805, V _a5802, V _a5803, V _a5804, V[] _rest5800) => {
double a_5807 = 0;
double b_5808 = 0;
a_5807 = (((ToNum(Add(i_5805, ((V)(0.3)))) / 20D) * 2D) * PI_22);
b_5808 = (((ToNum(Add(i_5805, ((V)(0.7)))) / 20D) * 2D) * PI_22);
InvokeC(STc_5787, "line", ref _ic[1401], Arr(Arr(((V)(((-20D) + (FdLibm.Cos(a_5807) * 9.4)))), ((V)((51D + (FdLibm.Sin(a_5807) * 9.7)))), ((V)(zf_5788))), Arr(((V)(((-20D) + (FdLibm.Cos(b_5808) * 9.4)))), ((V)((51D + (FdLibm.Sin(b_5808) * 9.7)))), ((V)(zf_5788)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.3)));
return default;
}, 1, "", true));
Call(on_5610, V.Undef, POD_5619, InvokeC(Call(felt_5612, V.Undef, POD_5619), "concat", ref _ic[1402], Arr(HO_5785, HR_5786, STc_5787)));
}
Call(on_5610, V.Undef, PC_5620, Call(felt_5612, V.Undef, PC_5620));
Call(on_5610, V.Undef, PT_5621, Call(felt_5612, V.Undef, PT_5621));
{
V ST_5809 = default;
ST_5809 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, FE_5607, ((V)("#ffffff")), ((V)(0.55))), NewObj(1).Put("op", ((V)(0.85))).V);
Call(rep_29, V.Undef, ((V)(36D)), Fn((V _arrowThis5817, int _argc5810, V i_5816, V _a5813, V _a5814, V _a5815, V[] _rest5811) => {
if (NumTruthy((ToNum(i_5816) % 2D))) {
return default;
}
Call(ringD_99, V.Undef, ST_5809, ((V)(18D)), ((V)((-8D))), ((V)(17D)), ((V)(101.8)), ((V)(0.3)), ((V)(2D)), ((V)((((ToNum(i_5816) / 36D) * 2D) * PI_22))), ((V)((((ToNum(Add(i_5816, ((V)(0.8)))) / 36D) * 2D) * PI_22))));
return default;
}, 1, "", true));
Call(on_5610, V.Undef, PT_5621, Arr(ST_5809));
}
BED_5622 = Fn((V _arrowThis5830, int _argc5818, V x_5824, V y_5825, V z_5826, V w_5827, V[] _rest5819) => {
V C_5831 = default;
V PW_5832 = default;
V d_5828 = default;
V c_5829 = default;
d_5828 = (_argc5818 > 4 ? _rest5819[0] : V.Undef);
c_5829 = (_argc5818 > 5 ? _rest5819[1] : V.Undef);
C_5831 = Call(cush_15, V.Undef, x_5824, y_5825, z_5826, w_5827, ((V)(5D)), d_5828, c_5829, NewObj(2).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V);
PW_5832 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_5829, ((V)(0.78))), NewObj(1).Put("op", ((V)(0.7))).V);
InvokeC(Call(caps_50, V.Undef, C_5831, ((V)(2D))), "forEach", ref _ic[1408], Fn((V _arrowThis5840, int _argc5833, V F_5839, V _a5836, V _a5837, V _a5838, V[] _rest5834) => {
V G_5841 = default;
G_5841 = Call(fr2_39, V.Undef, F_5839);
Call(spot_25, V.Undef, PW_5832, InvokeC(G_5841, "at", ref _ic[1403], ((V)(0D)), ((V)((-1D)))), GetC(G_5841, "n", ref _ic[1404]), ((V)(2.4)), ((V)(2D)), ((V)(0D)), ((V)(10D)));
InvokeC(Arr(Arr(((V)((-2.6))), ((V)(2D))), Arr(((V)((-0.9))), ((V)(3.3))), Arr(((V)(0.9)), ((V)(3.3))), Arr(((V)(2.6)), ((V)(2D)))), "forEach", ref _ic[1407], Fn((V _arrowThis5853, int _argc5842, V _a5844, V _a5845, V _a5846, V _a5847, V[] _rest5843) => {
V a_5850 = default;
V b_5852 = default;
{ V _t5848 = ListOf(_a5844);
{ V _t5849 = GetIdx(_t5848, 0D);
a_5850 = _t5849; }
{ V _t5851 = GetIdx(_t5848, 1D);
b_5852 = _t5851; }
}
return Call(spot_25, V.Undef, PW_5832, InvokeC(G_5841, "at", ref _ic[1405], a_5850, b_5852), GetC(G_5841, "n", ref _ic[1406]), ((V)(0.85)), ((V)(0.95)), ((V)(0D)), ((V)(8D)));
}, 1, "", true));
return default;
}, 1, "", true));
return new ArrBuilder().Add(C_5831).Add(PW_5832).Spread(Call(felt_5612, V.Undef, C_5831, ((V)(0.1)))).V;
return default;
}, 6, "", true);
{
V C1_5854 = default;
V d1_5855 = default;
V C2_5856 = default;
V d2_5857 = default;
{ V _t5858 = Call(BED_5622, V.Undef, ((V)(18D)), ((V)(104D)), ((V)((-8D))), ((V)(26D)), ((V)(24D)), Call(shade_18, V.Undef, FE_5607, ((V)(1.16))));
{ V _t5859 = ListOf(_t5858);
{ V _t5860 = GetIdx(_t5859, 0D);
C1_5854 = _t5860; }
d1_5855 = RestFrom(_t5859, 1);
} }
{ V _t5861 = Call(BED_5622, V.Undef, ((V)((-20D))), ((V)(64D)), ((V)(5D)), ((V)(24D)), ((V)(22D)), Call(shade_18, V.Undef, FE_5607, ((V)(1.16))));
{ V _t5862 = ListOf(_t5861);
{ V _t5863 = GetIdx(_t5862, 0D);
C2_5856 = _t5863; }
d2_5857 = RestFrom(_t5862, 1);
} }
Call(on_5610, V.Undef, PT_5621, Arr(C1_5854));
Call(on_5610, V.Undef, C1_5854, d1_5855);
Call(on_5610, V.Undef, POD_5619, Arr(C2_5856));
Call(on_5610, V.Undef, C2_5856, d2_5857);
}
InvokeC(Arr(Arr(((V)(0.3)), ((V)(64D)), ((V)("#7aa35a"))), Arr(((V)(1.2)), ((V)(74D)), ((V)("#d9a441"))), Arr(((V)(2.4)), ((V)(60D)), ((V)("#c0603a"))), Arr(((V)(3.6)), ((V)(82D)), ((V)("#7aa35a"))), Arr(((V)(4.9)), ((V)(70D)), ((V)("#d9a441")))), "forEach", ref _ic[1411], Fn((V _arrowThis5877, int _argc5864, V _a5866, V _a5867, V _a5868, V _a5869, V[] _rest5865) => {
V L_5878 = default;
V M_5879 = default;
V p0_5880 = default;
V n_5881 = default;
V t_5882 = default;
V up_5883 = default;
V Q_5884 = default;
V a_5872 = default;
V y_5874 = default;
V c_5876 = default;
{ V _t5870 = ListOf(_a5866);
{ V _t5871 = GetIdx(_t5870, 0D);
a_5872 = _t5871; }
{ V _t5873 = GetIdx(_t5870, 1D);
y_5874 = _t5873; }
{ V _t5875 = GetIdx(_t5870, 2D);
c_5876 = _t5875; }
}
L_5878 = Call(dec_24, V.Undef, c_5876);
M_5879 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_5876, ((V)(0.7))), NewObj(1).Put("op", ((V)(0.8))).V);
{ V _t5885 = Call(cylPt_98, V.Undef, ((V)(18D)), ((V)((-8D))), ((V)(6D)), a_5872, y_5874, ((V)(0.12)));
{ V _t5886 = ListOf(_t5885);
{ V _t5887 = GetIdx(_t5886, 0D);
p0_5880 = _t5887; }
{ V _t5888 = GetIdx(_t5886, 1D);
n_5881 = _t5888; }
} }
t_5882 = Call(nz_35, V.Undef, Call(cr_34, V.Undef, n_5881, Y3_37));
up_5883 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
Q_5884 = Call(rep_29, V.Undef, ((V)(12D)), FnTup((V _arrowThis5896, int _argc5889, V i_5895, V _a5892, V _a5893, V _a5894, V[] _rest5890) => {
double s_5897 = 0;
double k_5898 = 0;
s_5897 = (((ToNum(i_5895) / 11D) * 2D) * PI_22);
k_5898 = Pow(FdLibm.Sin((s_5897 / 2D)), 1.2);
return CallT(add_30, V.Undef, p0_5880, Call(add_30, V.Undef, Call(mul_32, V.Undef, up_5883, ((V)((((-FdLibm.Cos((s_5897 / 2D))) * 3.4) + 3.4)))), Call(mul_32, V.Undef, t_5882, ((V)(((FdLibm.Sin(s_5897) * 1.6) * (0.5 + (0.5 * k_5898))))))));
return default;
}, 1, "", true));
InvokeC(L_5878, "poly", ref _ic[1409], Q_5884, n_5881);
InvokeC(M_5879, "line", ref _ic[1410], Arr(p0_5880, Call(add_30, V.Undef, p0_5880, Call(mul_32, V.Undef, up_5883, ((V)(6.4))))), n_5881, ((V)(0.25)));
Call(on_5610, V.Undef, GetIdx(LG_5615, 1D), Arr(L_5878, M_5879));
return default;
}, 1, "", true));
{
V CO_5899 = default;
V BA_5900 = default;
V BS_5901 = default;
CO_5899 = Call(cyl_14, V.Undef, ((V)(30D)), ((V)(82.4)), ((V)(4D)), ((V)(0.35)), ((V)(17.6)), ((V)("#6b4a2a")), NewObj(1).Put("n", ((V)(5D))).V);
BA_5900 = Call(ball_12, V.Undef, ((V)(30D)), ((V)(76D)), ((V)(4D)), ((V)(3.4)), ((V)("#d9483b")), NewObj(4).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("mat", ((V)("fab"))).Put("shine", ((V)(0D))).V);
BS_5901 = Call(dec_24, V.Undef, ((V)("#f6e7c8")), NewObj(1).Put("op", ((V)(0.8))).V);
InvokeC(o_5609, "push", ref _ic[1412], CO_5899);
Call(on_5610, V.Undef, CO_5899, Arr(BA_5900));
Call(spot_25, V.Undef, BS_5901, Arr(((V)(30D)), ((V)(81D)), ((V)(7.3))), Call(nz_35, V.Undef, Arr(((V)(0D)), ((V)(0.4)), ((V)(1D)))), ((V)(0.9)), ((V)(0.9)), ((V)(0D)), ((V)(6D)));
InvokeC(BS_5901, "line", ref _ic[1413], Arr(Arr(((V)(27.5)), ((V)(78D)), ((V)(6.3))), Arr(((V)(32.5)), ((V)(79.5)), ((V)(6.3)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.3)));
Call(on_5610, V.Undef, BA_5900, Arr(BS_5901));
}
return o_5609;
return default;
}, 1, "build", true)).V;
}, 1, "", true));
chesRA_100 = Fn((V _arrowThis5910, int _argc5902, V o_5908, V P_5909, V _a5906, V _a5907, V[] _rest5903) => {
V F0_5911 = default;
V B_5912 = default;
V @out_5913 = default;
V rl_5914 = default;
V ab_5915 = default;
F0_5911 = Call(F0of_69, V.Undef, P_5909);
B_5912 = InvokeC(InvokeC(o_5908, "filter", ref _ic[1418], Fn((V _arrowThis5931, int _argc5924, V S_5930, V _a5927, V _a5928, V _a5929, V[] _rest5925) => {
return (((S_5930 is var _t5932 && !Truthy(_t5932) ? _t5932 : GetC(S_5930, "pts", ref _ic[1414])) is var _t5933 && !Truthy(_t5933) ? _t5933 : GetC(GetC(S_5930, "pts", ref _ic[1415]), "length", ref _ic[1416])) is var _t5934 && !Truthy(_t5934) ? _t5934 : (!(Truthy(GetC(S_5930, "par", ref _ic[1417]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[1419], Fn((V _arrowThis5923, int _argc5916, V S_5922, V _a5919, V _a5920, V _a5921, V[] _rest5917) => {
return NewObj(2).Put("S", S_5922).Put("L", Call(bbS_38, V.Undef, S_5922)).V;
}, 1, "", true));
@out_5913 = Arr();
rl_5914 = InvokeC(B_5912, "find", ref _ic[1425], Fn((V _arrowThis5942, int _argc5935, V b_5941, V _a5938, V _a5939, V _a5940, V[] _rest5936) => {
return (((SEq(GetC(GetC(b_5941, "S", ref _ic[1420]), "col", ref _ic[1421]), F0_5911) && GtN(GetIdx(GetC(b_5941, "L", ref _ic[1422]), 2D), 40D)) && ((ToNum(GetIdx(GetC(b_5941, "L", ref _ic[1423]), 1D)) - ToNum(GetIdx(GetC(b_5941, "L", ref _ic[1424]), 0D))) < 40D)) ? V.True : V.False);
}, 1, "", true));
ab_5915 = InvokeC(B_5912, "find", ref _ic[1431], Fn((V _arrowThis5950, int _argc5943, V b_5949, V _a5946, V _a5947, V _a5948, V[] _rest5944) => {
return (((SEq(GetC(GetC(b_5949, "S", ref _ic[1426]), "col", ref _ic[1427]), F0_5911) && LtN(GetIdx(GetC(b_5949, "L", ref _ic[1428]), 2D), 30D)) && ((ToNum(GetIdx(GetC(b_5949, "L", ref _ic[1429]), 1D)) - ToNum(GetIdx(GetC(b_5949, "L", ref _ic[1430]), 0D))) < 30D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(rl_5914)) {
InvokeC(@out_5913, "push", ref _ic[1432], Object_assign(NewObj(1).Put("r", ((V)("roll"))).V, rl_5914));
}
if (Truthy(ab_5915)) {
InvokeC(@out_5913, "push", ref _ic[1433], Object_assign(NewObj(1).Put("r", ((V)("arm"))).V, ab_5915));
}
return @out_5913;
return default;
}, 2, "", true);
rollTop_101 = Fn((V _arrowThis5960, int _argc5951, V rl_5957, V z_5958, V yw_5959, V _a5956, V[] _rest5952) => {
V L_5961 = default;
double x_5962 = 0;
double y_5963 = 0;
double c_5964 = 0;
double s_5965 = 0;
L_5961 = GetC(rl_5957, "L", ref _ic[1434]);
x_5962 = (ToNum(Add(GetIdx(L_5961, 0D), GetIdx(L_5961, 1D))) / 2D);
y_5963 = (ToNum(GetIdx(L_5961, 3D)) - 0.15);
c_5964 = FdLibm.Cos(ToNum((yw_5959 is var _t5966 && Truthy(_t5966) ? _t5966 : ((V)(0D)))));
s_5965 = FdLibm.Sin(ToNum((yw_5959 is var _t5967 && Truthy(_t5967) ? _t5967 : ((V)(0D)))));
return NewObj(3).Put("x", ((V)(x_5962))).Put("y", ((V)(y_5963))).Put("Pt", FnTup((V _arrowThis5977, int _argc5968, V a_5974, V b_5975, V yy_5976, V _a5973, V[] _rest5969) => {
return new Tup(((V)(((x_5962 + (ToNum(a_5974) * c_5964)) + (ToNum(b_5975) * s_5965)))), (yy_5976.IsNullish ? ((V)(y_5963)) : yy_5976), ((V)(((ToNum(z_5958) - (ToNum(a_5974) * s_5965)) + (ToNum(b_5975) * c_5964)))));
}, 3, "Pt", true)).V;
return default;
}, 3, "", true);
velX_102 = Fn((V _arrowThis5987, int _argc5978, V o_5984, V P_5985, V li_5986, V _a5983, V[] _rest5979) => {
if (SEqN(li_5986, 1D)) {
Call(armThrow_89, V.Undef, o_5984, Call(chesRA_100, V.Undef, o_5984, P_5985), ((V)((-1D))), ((V)("#e2d3b8")), ((V)(1D)));
}
return default;
}, 3, "", true);
leaX_103 = Fn((V _arrowThis5997, int _argc5988, V o_5994, V P_5995, V li_5996, V _a5993, V[] _rest5989) => {
if (SEqN(li_5996, 1D)) {
V ab_5998 = default;
Call(armThrow_89, V.Undef, o_5994, Call(chesRA_100, V.Undef, o_5994, P_5995), ((V)((-1D))), ((V)("#8e2f2a")), ((V)(1D)));
ab_5998 = InvokeC(Call(chesRA_100, V.Undef, o_5994, P_5995), "find", ref _ic[1436], Fn((V _arrowThis6006, int _argc5999, V b_6005, V _a6002, V _a6003, V _a6004, V[] _rest6000) => {
return (SEqS(GetC(b_6005, "r", ref _ic[1435]), "arm") ? V.True : V.False);
}, 1, "", true));
}
if (SEqN(li_5996, 3D)) {
V rl_6007 = default;
V on_6008 = default;
V T_6009 = default;
V BK_6010 = default;
V PG_6011 = default;
V GD_6012 = default;
V GL_6013 = default;
V LN_6014 = default;
V yt_6015 = default;
rl_6007 = InvokeC(Call(chesRA_100, V.Undef, o_5994, P_5995), "find", ref _ic[1438], Fn((V _arrowThis6023, int _argc6016, V b_6022, V _a6019, V _a6020, V _a6021, V[] _rest6017) => {
return (SEqS(GetC(b_6022, "r", ref _ic[1437]), "roll") ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(rl_6007))) {
return default;
}
on_6008 = Call(glue_27, V.Undef, o_5994);
T_6009 = Call(rollTop_101, V.Undef, rl_6007, ((V)(8D)), ((V)((-0.3))));
BK_6010 = Call(box_13, V.Undef, GetC(T_6009, "x", ref _ic[1439]), GetC(T_6009, "y", ref _ic[1440]), ((V)(8D)), ((V)(11D)), ((V)(3.2)), ((V)(15D)), ((V)("#3a2418")), NewObj(3).Put("r", ((V)(0.6))).Put("yaw", ((V)((-0.3)))).Put("mat", ((V)("lea"))).V);
PG_6011 = Call(dec_24, V.Undef, ((V)("#f1e6cc")));
GD_6012 = Call(dec_24, V.Undef, ((V)("#e2b14a")), NewObj(1).Put("shine", ((V)(1D))).V);
GL_6013 = Call(dec_24, V.Undef, ((V)("#2a2a2e")));
LN_6014 = Call(dec_24, V.Undef, ((V)("#cfe8f2")), NewObj(1).Put("op", ((V)(0.5))).V);
yt_6015 = Add(GetC(T_6009, "y", ref _ic[1441]), ((V)(3.25)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[1445], Fn((V _arrowThis6031, int _argc6024, V sg_6030, V _a6027, V _a6028, V _a6029, V[] _rest6025) => {
return Call(rep_29, V.Undef, ((V)(2D)), Fn((V _arrowThis6039, int _argc6032, V k_6038, V _a6035, V _a6036, V _a6037, V[] _rest6033) => {
return InvokeC(GD_6012, "line", ref _ic[1444], Arr(InvokeC(T_6009, "Pt", ref _ic[1442], ((V)((-5.4))), ((V)((ToNum(sg_6030) * (5D - (ToNum(k_6038) * 1.2))))), yt_6015), InvokeC(T_6009, "Pt", ref _ic[1443], ((V)(5.4)), ((V)((ToNum(sg_6030) * (5D - (ToNum(k_6038) * 1.2))))), yt_6015)), Y3_37, ((V)(0.3)));
}, 1, "", true));
}, 1, "", true));
Call(spot_25, V.Undef, GD_6012, InvokeC(T_6009, "Pt", ref _ic[1446], ((V)(0D)), ((V)(0D)), yt_6015), Y3_37, ((V)(2D)), ((V)(2.4)), ((V)(0D)), ((V)(10D)));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))), "forEach", ref _ic[1447], Fn((V _arrowThis6046, int _argc6040, V _a6042, V _a6043, V _a6044, V _a6045, V[] _rest6041) => {

return default;
}, 0, "", true));
InvokeC(Call(sides_51, V.Undef, BK_6010, ((V)(1D))), "forEach", ref _ic[1451], Fn((V _arrowThis6054, int _argc6047, V F_6053, V _a6050, V _a6051, V _a6052, V[] _rest6048) => {
if (((System.Math.Abs(ToNum(GetIdx(GetC(F_6053, "n", ref _ic[1448]), 1D))) < 0.3) && GtN(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetIdx(GetC(F_6053, "q", ref _ic[1449]), 1D), GetIdx(GetC(F_6053, "q", ref _ic[1450]), 0D))).V), 3D))) {
Call(hatch_45, V.Undef, PG_6011, F_6053, ((V)(0D)), ((V)(0.5)), ((V)(0.18)), NewObj(1).Put("sh", ((V)(0.8))).V);
}
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-2.2))), ((V)(2.2))), "forEach", ref _ic[1454], Fn((V _arrowThis6062, int _argc6055, V a_6061, V _a6058, V _a6059, V _a6060, V[] _rest6056) => {
V c0_6063 = default;
c0_6063 = InvokeC(T_6009, "Pt", ref _ic[1452], Add(a_6061, ((V)(0.5))), ((V)((-2D))), Add(yt_6015, ((V)(0.1))));
Call(spot_25, V.Undef, LN_6014, c0_6063, Y3_37, ((V)(1.6)), ((V)(1.3)), ((V)(0D)), ((V)(12D)));
InvokeC(GL_6013, "line", ref _ic[1453], Call(rep_29, V.Undef, ((V)(13D)), FnTup((V _arrowThis6071, int _argc6064, V i_6070, V _a6067, V _a6068, V _a6069, V[] _rest6065) => {
double t_6072 = 0;
t_6072 = (((ToNum(i_6070) / 12D) * 2D) * PI_22);
return CallT(add_30, V.Undef, c0_6063, Arr(((V)((FdLibm.Cos(t_6072) * 1.7))), ((V)(0D)), ((V)((FdLibm.Sin(t_6072) * 1.4)))));
return default;
}, 1, "", true)), Y3_37, ((V)(0.3)));
return default;
}, 1, "", true));
InvokeC(GL_6013, "line", ref _ic[1457], Arr(InvokeC(T_6009, "Pt", ref _ic[1455], ((V)((-0.6))), ((V)((-2D))), Add(yt_6015, ((V)(0.1)))), InvokeC(T_6009, "Pt", ref _ic[1456], ((V)(0.6)), ((V)((-2D))), Add(yt_6015, ((V)(0.1))))), Y3_37, ((V)(0.25)));
InvokeC(GL_6013, "line", ref _ic[1460], Arr(InvokeC(T_6009, "Pt", ref _ic[1458], ((V)((-3.8))), ((V)((-2D))), Add(yt_6015, ((V)(0.1)))), InvokeC(T_6009, "Pt", ref _ic[1459], ((V)((-4.6))), ((V)(4D)), Add(yt_6015, ((V)(0.1))))), Y3_37, ((V)(0.22)));
InvokeC(GL_6013, "line", ref _ic[1463], Arr(InvokeC(T_6009, "Pt", ref _ic[1461], ((V)(4.4)), ((V)((-2D))), Add(yt_6015, ((V)(0.1)))), InvokeC(T_6009, "Pt", ref _ic[1462], ((V)(5.2)), ((V)(4D)), Add(yt_6015, ((V)(0.1))))), Y3_37, ((V)(0.22)));
Call(on_6008, V.Undef, GetC(rl_6007, "S", ref _ic[1464]), Arr(BK_6010));
Call(on_6008, V.Undef, BK_6010, Arr(PG_6011, GD_6012, LN_6014, GL_6013));
}
return default;
}, 3, "", true);
bouX_104 = Fn((V _arrowThis6082, int _argc6073, V o_6079, V P_6080, V li_6081, V _a6078, V[] _rest6074) => {
if (SEqN(li_6081, 1D)) {
Call(armThrow_89, V.Undef, o_6079, Call(chesRA_100, V.Undef, o_6079, P_6080), ((V)((-1D))), ((V)("#f4efe4")), ((V)("fur")));
}
if (SEqN(li_6081, 3D)) {
V rl_6083 = default;
V on_6084 = default;
V T_6085 = default;
V TR_6086 = default;
V CA_6087 = default;
V MB_6088 = default;
V PO_6089 = default;
V FL_6090 = default;
V FC_6091 = default;
V WK_6092 = default;
V MS_6093 = default;
V top_6094 = default;
rl_6083 = InvokeC(Call(chesRA_100, V.Undef, o_6079, P_6080), "find", ref _ic[1466], Fn((V _arrowThis6102, int _argc6095, V b_6101, V _a6098, V _a6099, V _a6100, V[] _rest6096) => {
return (SEqS(GetC(b_6101, "r", ref _ic[1465]), "roll") ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(rl_6083))) {
return default;
}
on_6084 = Call(glue_27, V.Undef, o_6079);
T_6085 = Call(rollTop_101, V.Undef, rl_6083, ((V)(10D)), ((V)(0.2)));
TR_6086 = Call(box_13, V.Undef, GetC(T_6085, "x", ref _ic[1467]), GetC(T_6085, "y", ref _ic[1468]), ((V)(10D)), ((V)(12D)), ((V)(1.4)), ((V)(16D)), ((V)("#e3d6bf")), NewObj(3).Put("r", ((V)(1.5))).Put("yaw", ((V)(0.2))).Put("mat", ((V)("stone"))).V);
CA_6087 = Call(cyl_14, V.Undef, ((V)((ToNum(GetC(T_6085, "x", ref _ic[1469])) - 1.5))), Add(GetC(T_6085, "y", ref _ic[1470]), ((V)(1.4))), ((V)(7D)), ((V)(2.6)), ((V)(4.6)), ((V)("#f7f2e8")), NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("cer"))).V);
MB_6088 = Call(box_13, V.Undef, Add(GetC(T_6085, "x", ref _ic[1471]), ((V)(2.2))), Add(GetC(T_6085, "y", ref _ic[1472]), ((V)(1.4))), ((V)(13D)), ((V)(3.4)), ((V)(1.2)), ((V)(5D)), ((V)("#2a2a2e")), NewObj(2).Put("r", ((V)(0.4))).Put("yaw", ((V)(0.5))).V);
PO_6089 = Call(dec_24, V.Undef, ((V)("#b8a888")), NewObj(1).Put("op", ((V)(0.6))).V);
FL_6090 = Call(dec_24, V.Undef, ((V)("#ffcf7a")), NewObj(1).Put("emit", ((V)(1D))).V);
FC_6091 = Call(dec_24, V.Undef, ((V)("#fff4d0")), NewObj(1).Put("emit", ((V)(1D))).V);
WK_6092 = Call(dec_24, V.Undef, ((V)("#3a2a1c")));
MS_6093 = Call(dec_24, V.Undef, ((V)("#c9a35a")));
InvokeC(Call(caps_50, V.Undef, TR_6086, ((V)(2D))), "forEach", ref _ic[1473], Fn((V _arrowThis6110, int _argc6103, V F_6109, V _a6106, V _a6107, V _a6108, V[] _rest6104) => {
return Call(fleck_83, V.Undef, PO_6089, PO_6089, F_6109, Call(R0_28, V.Undef, ((V)("tr25"))), ((V)(0.25)), ((V)(0.3)));
}, 1, "", true));
top_6094 = Add(GetC(T_6085, "y", ref _ic[1474]), ((V)(6.05)));
Call(spot_25, V.Undef, WK_6092, Arr(((V)((ToNum(GetC(T_6085, "x", ref _ic[1475])) - 1.5))), top_6094, ((V)(7D))), Y3_37, ((V)(0.25)), ((V)(0.25)), ((V)(0D)), ((V)(5D)));
InvokeC(FL_6090, "poly", ref _ic[1477], Call(rep_29, V.Undef, ((V)(10D)), FnTup((V _arrowThis6118, int _argc6111, V i_6117, V _a6114, V _a6115, V _a6116, V[] _rest6112) => {
double a_6119 = 0;
a_6119 = (((ToNum(i_6117) / 10D) * 2D) * PI_22);
return new Tup(((V)(((ToNum(GetC(T_6085, "x", ref _ic[1476])) - 1.5) + (FdLibm.Sin(a_6119) * 0.8)))), ((V)(((ToNum(Add(top_6094, ((V)(1.6)))) - (FdLibm.Cos(a_6119) * 1.6)) + ((FdLibm.Cos(a_6119) < 0D) ? ((-FdLibm.Cos(a_6119)) * 1.2) : 0D)))), ((V)(7.3)));
return default;
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(spot_25, V.Undef, FC_6091, Arr(((V)((ToNum(GetC(T_6085, "x", ref _ic[1478])) - 1.5))), Add(top_6094, ((V)(0.9))), ((V)(7.35))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.4)), ((V)(0.7)), ((V)(0D)), ((V)(8D)));
InvokeC(MS_6093, "line", ref _ic[1483], Arr(Arr(Add(GetC(T_6085, "x", ref _ic[1479]), ((V)(1.2))), Add(GetC(T_6085, "y", ref _ic[1480]), ((V)(2.65))), ((V)(12D))), Arr(Add(GetC(T_6085, "x", ref _ic[1481]), ((V)(3.4))), Add(GetC(T_6085, "y", ref _ic[1482]), ((V)(2.65))), ((V)(14D)))), Y3_37, ((V)(0.6)));
Call(on_6084, V.Undef, GetC(rl_6083, "S", ref _ic[1484]), Arr(TR_6086));
Call(on_6084, V.Undef, TR_6086, Arr(PO_6089, CA_6087, MB_6088));
Call(on_6084, V.Undef, CA_6087, Arr(WK_6092, FL_6090, FC_6091));
Call(on_6084, V.Undef, MB_6088, Arr(MS_6093));
}
return default;
}, 3, "", true);
chesX_105 = Fn((V _arrowThis6128, int _argc6120, V lf_6126, V xf_6127, V _a6124, V _a6125, V[] _rest6121) => {
return Fn((V _arrowThis6138, int _argc6129, V o_6135, V P_6136, V li_6137, V _a6134, V[] _rest6130) => {
Call(lf_6126, V.Undef, o_6135, P_6136, li_6137);
Call(xf_6127, V.Undef, o_6135, P_6136, li_6137);
return default;
}, 3, "", true);
}, 2, "", true);
Set(N_21, "chester25V2", Fn((V _arrowThis6146, int _argc6139, V S_6145, V _a6142, V _a6143, V _a6144, V[] _rest6140) => {
return Call(chesWrap_68, V.Undef, S_6145, Call(chesX_105, V.Undef, velTex_94, velX_102), leaBase_71);
}, 1, "", true));
Set(N_21, "chester25L2", Fn((V _arrowThis6154, int _argc6147, V S_6153, V _a6150, V _a6151, V _a6152, V[] _rest6148) => {
return Call(chesWrap_68, V.Undef, S_6153, Call(chesX_105, V.Undef, leaTex_70, leaX_103), leaBase_71);
}, 1, "", true));
Set(N_21, "chester25B2", Fn((V _arrowThis6162, int _argc6155, V S_6161, V _a6158, V _a6159, V _a6160, V[] _rest6156) => {
return Call(chesWrap_68, V.Undef, S_6161, Call(chesX_105, V.Undef, bouTex_72, bouX_104), bouBase_73);
}, 1, "", true));
AL62_106 = Arr(((V)("#fbe8c8")), ((V)("#f7dcb6")), ((V)("#fdeed6")));
Set(N_21, "alab25b", Call(texWrap_78, V.Undef, ((V)("alab24")), ((V)("ala")), NewObj(0).V, Fn((V _arrowThis6171, int _argc6163, V o_6169, V P_6170, V _a6167, V _a6168, V[] _rest6164) => {
V on_6172 = default;
V R_6173 = default;
V @base_6174 = default;
on_6172 = Call(glue_27, V.Undef, o_6169);
R_6173 = Call(R0_28, V.Undef, ((V)("al25b")));
InvokeC(InvokeC(o_6169, "filter", ref _ic[1495], Fn((V _arrowThis6226, int _argc6219, V S_6225, V _a6222, V _a6223, V _a6224, V[] _rest6220) => {
return (((S_6225 is var _t6227 && !Truthy(_t6227) ? _t6227 : GetC(S_6225, "pts", ref _ic[1491])) is var _t6228 && !Truthy(_t6228) ? _t6228 : (!(Truthy(GetC(S_6225, "par", ref _ic[1492]))) ? V.True : V.False)) is var _t6229 && !Truthy(_t6229) ? _t6229 : InvokeC(AL62_106, "includes", ref _ic[1494], GetC(S_6225, "col", ref _ic[1493])));
}, 1, "", true)), "forEach", ref _ic[1496], Fn((V _arrowThis6183, int _argc6175, V S_6181, V i_6182, V _a6179, V _a6180, V[] _rest6176) => {
V VA_6184 = default;
V VW_6185 = default;
V CK_6186 = default;
V CL_6187 = default;
V GC_6188 = default;
VA_6184 = Call(dec_24, V.Undef, ((V)("#d9a066")), NewObj(1).Put("op", ((V)(0.55))).V);
VW_6185 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.6))).V);
CK_6186 = Call(dec_24, V.Undef, ((V)("#c4a47c")), NewObj(1).Put("op", ((V)(0.45))).V);
CL_6187 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.45))).V);
GC_6188 = Call(dec_24, V.Undef, ((V)("#ffd9a0")), NewObj(2).Put("emit", ((V)(1D))).Put("op", ((V)(0.35))).V);
InvokeC(GetC(S_6181, "faces", ref _ic[1485]), "forEach", ref _ic[1486], Fn((V _arrowThis6196, int _argc6189, V F_6195, V _a6192, V _a6193, V _a6194, V[] _rest6190) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_6195, ((V)(4D)))))) {
return default;
}
Call(hatch_45, V.Undef, VA_6184, F_6195, ((V)((0.35 + (ToNum(i_6182) * 0.4)))), ((V)(6.5)), ((V)(0.32)), NewObj(2).Put("sh", ((V)(0.97))).Put("ph", ((V)((ToNum(i_6182) * 1.7)))).V);
Call(hatch_45, V.Undef, VW_6185, F_6195, ((V)(((-0.5) + (ToNum(i_6182) * 0.3)))), ((V)(9D)), ((V)(0.42)), NewObj(2).Put("sh", ((V)(0.97))).Put("ph", ((V)((ToNum(i_6182) * 2.3)))).V);
Call(fleck_83, V.Undef, CL_6187, CL_6187, F_6195, R_6173, ((V)(0.03)), ((V)(0.9)));
if (LtN(Call(R_6173, V.Undef), 0.12)) {
Call(wavy_46, V.Undef, CK_6186, F_6195, FnTup((V _arrowThis6205, int _argc6197, V t_6203, V G_6204, V _a6201, V _a6202, V[] _rest6198) => {
V W_6206 = default;
V H_6207 = default;
{ Tup _t6208 = CallT(WH2_84, V.Undef, G_6204).Listed();
W_6206 = _t6208.Get(0);
H_6207 = _t6208.Get(1);
}
return new Tup(((V)((((-ToNum(W_6206)) * 0.4) + ((ToNum(W_6206) * 0.8) * ToNum(t_6203))))), ((V)((((ToNum(Call(R_6173, V.Undef)) - 0.5) * 0.4) + (FdLibm.Sin((ToNum(t_6203) * 9D)) * 0.5)))));
return default;
}, 2, "", true), ((V)(10D)), ((V)(0.18)));
}
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_6181, ((V)(2D))), "forEach", ref _ic[1490], Fn((V _arrowThis6216, int _argc6209, V F_6215, V _a6212, V _a6213, V _a6214, V[] _rest6210) => {
if (Truthy(((GtN(GetIdx(GetC(F_6215, "n", ref _ic[1487]), 2D), 0.6) ? V.True : V.False) is var _t6217 && !Truthy(_t6217) ? _t6217 : Call(bigF_82, V.Undef, F_6215, ((V)(20D)))))) {
V G_6218 = default;
G_6218 = Call(fr2_39, V.Undef, F_6215);
Call(spot_25, V.Undef, GC_6188, InvokeC(G_6218, "at", ref _ic[1488], ((V)(0D)), ((V)(0D))), GetC(G_6218, "n", ref _ic[1489]), ((V)(2.2)), ((V)(3D)), ((V)(0D)), ((V)(10D)));
}
return default;
}, 1, "", true));
Call(on_6172, V.Undef, S_6181, Arr(GC_6188, VA_6184, VW_6185, CL_6187, CK_6186));
return default;
}, 2, "", true));
@base_6174 = GetIdx(InvokeC(InvokeC(InvokeC(o_6169, "filter", ref _ic[1504], Fn((V _arrowThis6254, int _argc6247, V S_6253, V _a6250, V _a6251, V _a6252, V[] _rest6248) => {
return (((S_6253 is var _t6255 && !Truthy(_t6255) ? _t6255 : GetC(S_6253, "pts", ref _ic[1501])) is var _t6256 && !Truthy(_t6256) ? _t6256 : (!(Truthy(GetC(S_6253, "par", ref _ic[1502]))) ? V.True : V.False)) is var _t6257 && !Truthy(_t6257) ? _t6257 : (SEqS(GetC(S_6253, "mat", ref _ic[1503]), "metal") ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[1505], Fn((V _arrowThis6246, int _argc6239, V S_6245, V _a6242, V _a6243, V _a6244, V[] _rest6240) => {
return NewObj(2).Put("S", S_6245).Put("L", Call(bbS_38, V.Undef, S_6245)).V;
}, 1, "", true)), "sort", ref _ic[1506], Fn((V _arrowThis6238, int _argc6230, V a_6236, V b_6237, V _a6234, V _a6235, V[] _rest6231) => {
return ((V)(((ToNum(GetIdx(GetC(b_6237, "L", ref _ic[1497]), 1D)) - ToNum(GetIdx(GetC(b_6237, "L", ref _ic[1498]), 0D))) - (ToNum(GetIdx(GetC(a_6236, "L", ref _ic[1499]), 1D)) - ToNum(GetIdx(GetC(a_6236, "L", ref _ic[1500]), 0D))))));
}, 2, "", true)), 0D);
if (Truthy(@base_6174)) {
V PT_6258 = default;
V CH_6259 = default;
V L_6260 = default;
double r_6261 = 0;
double cx_6262 = 0;
double cz_6263 = 0;
V CD_6264 = default;
V DM_6265 = default;
V DK_6266 = default;
double a0_6267 = 0;
V p0_6268 = default;
V dm_6269 = default;
PT_6258 = Call(dec_24, V.Undef, ((V)("#5f8a72")), NewObj(1).Put("op", ((V)(0.35))).V);
CH_6259 = Call(dec_24, V.Undef, ((V)("#4a321e")), NewObj(1).Put("op", ((V)(0.5))).V);
L_6260 = GetC(@base_6174, "L", ref _ic[1507]);
r_6261 = ((ToNum(GetIdx(L_6260, 1D)) - ToNum(GetIdx(L_6260, 0D))) / 2D);
cx_6262 = (ToNum(Add(GetIdx(L_6260, 0D), GetIdx(L_6260, 1D))) / 2D);
cz_6263 = (ToNum(Add(GetIdx(L_6260, 4D), GetIdx(L_6260, 5D))) / 2D);
InvokeC(GetC(GetC(@base_6174, "S", ref _ic[1508]), "faces", ref _ic[1509]), "forEach", ref _ic[1510], Fn((V _arrowThis6277, int _argc6270, V F_6276, V _a6273, V _a6274, V _a6275, V[] _rest6271) => {
if (Truthy(Call(bigF_82, V.Undef, F_6276, ((V)(3D))))) {
Call(fleck_83, V.Undef, PT_6258, PT_6258, F_6276, R_6173, ((V)(0.12)), ((V)(0.45)));
}
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(28D)), Fn((V _arrowThis6285, int _argc6278, V i_6284, V _a6281, V _a6282, V _a6283, V[] _rest6279) => {
double a_6286 = 0;
V p_6287 = default;
V n_6288 = default;
a_6286 = (((ToNum(i_6284) / 28D) * 2D) * PI_22);
{ V _t6289 = Call(cylPt_98, V.Undef, ((V)(cx_6262)), ((V)(cz_6263)), ((V)((r_6261 - 0.2))), ((V)(a_6286)), ((V)((ToNum(Add(GetIdx(L_6260, 2D), GetIdx(L_6260, 3D))) / 2D))));
{ V _t6290 = ListOf(_t6289);
{ V _t6291 = GetIdx(_t6290, 0D);
p_6287 = _t6291; }
{ V _t6292 = GetIdx(_t6290, 1D);
n_6288 = _t6292; }
} }
InvokeC(CH_6259, "line", ref _ic[1511], Arr(Call(add_30, V.Undef, p_6287, Arr(((V)(0D)), ((V)((-0.8))), ((V)(0D)))), Call(add_30, V.Undef, p_6287, Arr(((V)(0D)), ((V)(0.8)), ((V)(0D))))), n_6288, ((V)(0.2)));
return default;
}, 1, "", true));
CD_6264 = Call(dec_24, V.Undef, ((V)("#2a2a2e")));
DM_6265 = Call(dec_24, V.Undef, ((V)("#f4f2ee")));
DK_6266 = Call(dec_24, V.Undef, ((V)("#9aa1a6")));
a0_6267 = (PI_22 * 0.25);
{ V _t6293 = Call(cylPt_98, V.Undef, ((V)(cx_6262)), ((V)(cz_6263)), ((V)(r_6261)), ((V)(a0_6267)), Add(GetIdx(L_6260, 2D), ((V)(0.6))));
{ V _t6294 = ListOf(_t6293);
{ V _t6295 = GetIdx(_t6294, 0D);
p0_6268 = _t6295; }
} }
InvokeC(CD_6264, "line", ref _ic[1512], Arr(p0_6268, Call(add_30, V.Undef, p0_6268, Arr(((V)(3D)), ((V)((-0.55))), ((V)(3D)))), Call(add_30, V.Undef, p0_6268, Arr(((V)(9D)), ((V)((-0.55))), ((V)(6D)))), Call(add_30, V.Undef, p0_6268, Arr(((V)(14D)), ((V)((-0.55))), ((V)(12D))))), Y3_37, ((V)(0.6)));
dm_6269 = Call(add_30, V.Undef, p0_6268, Arr(((V)(9D)), ((V)((-0.5))), ((V)(6D))));
InvokeC(DM_6265, "poly", ref _ic[1513], Arr(Call(add_30, V.Undef, dm_6269, Arr(((V)((-1.6))), ((V)(0D)), ((V)((-1D))))), Call(add_30, V.Undef, dm_6269, Arr(((V)(1.6)), ((V)(0D)), ((V)((-1D))))), Call(add_30, V.Undef, dm_6269, Arr(((V)(1.6)), ((V)(0D)), ((V)(1.4)))), Call(add_30, V.Undef, dm_6269, Arr(((V)((-1.6))), ((V)(0D)), ((V)(1.4))))), Y3_37);
Call(spot_25, V.Undef, DK_6266, Call(add_30, V.Undef, dm_6269, Arr(((V)(0D)), ((V)(0.05)), ((V)(0.2)))), Y3_37, ((V)(0.7)), ((V)(0.7)), ((V)(0D)), ((V)(8D)));
Call(on_6172, V.Undef, GetC(@base_6174, "S", ref _ic[1514]), Arr(PT_6258, CH_6259, CD_6264, DM_6265, DK_6266));
}
return default;
}, 2, "", true)));
Set(N_21, "spool25", Call(texWrap_78, V.Undef, ((V)("spool22")), ((V)("spl")), NewObj(0).V, Fn((V _arrowThis6304, int _argc6296, V o_6302, V P_6303, V _a6300, V _a6301, V[] _rest6297) => {
V on_6305 = default;
V R_6306 = default;
V B_6307 = default;
V discs_6308 = default;
V top_6309 = default;
V TY_6310 = default;
V RS_6311 = default;
V SPL_6312 = default;
V CN_6313 = default;
V SO_6314 = default;
V LB_6315 = default;
V LW_6316 = default;
V RB_6317 = default;
V SU_6318 = default;
V NP_6319 = default;
V NT_6320 = default;
V NH_6321 = default;
V CS_6322 = default;
on_6305 = Call(glue_27, V.Undef, o_6302);
R_6306 = Call(R0_28, V.Undef, ((V)("sp25b")));
{
V mg_6323 = default;
mg_6323 = InvokeC(InvokeC(InvokeC(o_6302, "filter", ref _ic[1526], Fn((V _arrowThis6348, int _argc6341, V S_6347, V _a6344, V _a6345, V _a6346, V[] _rest6342) => {
return (((S_6347 is var _t6349 && !Truthy(_t6349) ? _t6349 : GetC(S_6347, "pts", ref _ic[1523])) is var _t6350 && !Truthy(_t6350) ? _t6350 : (!(Truthy(GetC(S_6347, "par", ref _ic[1524]))) ? V.True : V.False)) is var _t6351 && !Truthy(_t6351) ? _t6351 : (SEqS(GetC(S_6347, "col", ref _ic[1525]), "#3f7fc8") ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[1527], Fn((V _arrowThis6340, int _argc6333, V S_6339, V _a6336, V _a6337, V _a6338, V[] _rest6334) => {
return NewObj(2).Put("S", S_6339).Put("L", Call(bbS_38, V.Undef, S_6339)).V;
}, 1, "", true)), "sort", ref _ic[1528], Fn((V _arrowThis6332, int _argc6324, V a_6330, V b_6331, V _a6328, V _a6329, V[] _rest6325) => {
return ((V)((((ToNum(GetIdx(GetC(b_6331, "L", ref _ic[1515]), 1D)) - ToNum(GetIdx(GetC(b_6331, "L", ref _ic[1516]), 0D))) * (ToNum(GetIdx(GetC(b_6331, "L", ref _ic[1517]), 3D)) - ToNum(GetIdx(GetC(b_6331, "L", ref _ic[1518]), 2D)))) - ((ToNum(GetIdx(GetC(a_6330, "L", ref _ic[1519]), 1D)) - ToNum(GetIdx(GetC(a_6330, "L", ref _ic[1520]), 0D))) * (ToNum(GetIdx(GetC(a_6330, "L", ref _ic[1521]), 3D)) - ToNum(GetIdx(GetC(a_6330, "L", ref _ic[1522]), 2D)))))));
}, 2, "", true));
InvokeC(InvokeC(mg_6323, "slice", ref _ic[1531], ((V)(1D))), "forEach", ref _ic[1532], Fn((V _arrowThis6359, int _argc6352, V b_6358, V _a6355, V _a6356, V _a6357, V[] _rest6353) => {
Set(GetC(b_6358, "S", ref _ic[1530]), "par", GetC(GetIdx(mg_6323, 0D), "S", ref _ic[1529]));
return default;
}, 1, "", true));
}
B_6307 = InvokeC(InvokeC(o_6302, "filter", ref _ic[1535], Fn((V _arrowThis6375, int _argc6368, V S_6374, V _a6371, V _a6372, V _a6373, V[] _rest6369) => {
return ((S_6374 is var _t6376 && !Truthy(_t6376) ? _t6376 : GetC(S_6374, "pts", ref _ic[1533])) is var _t6377 && !Truthy(_t6377) ? _t6377 : (!(Truthy(GetC(S_6374, "par", ref _ic[1534]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[1536], Fn((V _arrowThis6367, int _argc6360, V S_6366, V _a6363, V _a6364, V _a6365, V[] _rest6361) => {
return NewObj(2).Put("S", S_6366).Put("L", Call(bbS_38, V.Undef, S_6366)).V;
}, 1, "", true));
discs_6308 = InvokeC(InvokeC(B_6307, "filter", ref _ic[1541], Fn((V _arrowThis6394, int _argc6387, V b_6393, V _a6390, V _a6391, V _a6392, V[] _rest6388) => {
return (((ToNum(GetIdx(GetC(b_6393, "L", ref _ic[1539]), 1D)) - ToNum(GetIdx(GetC(b_6393, "L", ref _ic[1540]), 0D))) > 80D) ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[1542], Fn((V _arrowThis6386, int _argc6378, V a_6384, V b_6385, V _a6382, V _a6383, V[] _rest6379) => {
return ((V)((ToNum(GetIdx(GetC(b_6385, "L", ref _ic[1537]), 3D)) - ToNum(GetIdx(GetC(a_6384, "L", ref _ic[1538]), 3D)))));
}, 2, "", true));
top_6309 = GetIdx(discs_6308, 0D);
if (!(Truthy(top_6309))) {
return default;
}
InvokeC(discs_6308, "forEach", ref _ic[1545], Fn((V _arrowThis6403, int _argc6395, V _a6397, V _a6398, V _a6399, V _a6400, V[] _rest6396) => {
V PL_6404 = default;
V PH_6405 = default;
V S_6402 = default;
if (_a6397.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a6397));
{ V _t6401 = Get(_a6397, "S");
S_6402 = _t6401; }
PL_6404 = Call(dec_24, V.Undef, ((V)("#8a6438")), NewObj(1).Put("op", ((V)(0.45))).V);
PH_6405 = Call(dec_24, V.Undef, ((V)("#f0d29e")), NewObj(1).Put("op", ((V)(0.35))).V);
InvokeC(Call(sides_51, V.Undef, S_6402, ((V)(1D))), "forEach", ref _ic[1544], Fn((V _arrowThis6413, int _argc6406, V F_6412, V _a6409, V _a6410, V _a6411, V[] _rest6407) => {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_6412, "n", ref _ic[1543]), 1D))) < 0.4)) {
Call(hatch_45, V.Undef, Arr(PL_6404, PH_6405), F_6412, ((V)(0D)), ((V)(0.9)), ((V)(0.16)), NewObj(1).Put("sh", ((V)(0.99))).V);
}
return default;
}, 1, "", true));
Call(on_6305, V.Undef, S_6402, Arr(PL_6404, PH_6405));
return default;
}, 1, "", true));
TY_6310 = GetIdx(GetC(top_6309, "L", ref _ic[1546]), 3D);
RS_6311 = Call(dec_24, V.Undef, ((V)("#8a4a22")), NewObj(1).Put("op", ((V)(0.35))).V);
SPL_6312 = Call(dec_24, V.Undef, ((V)("#f4dcae")), NewObj(1).Put("op", ((V)(0.75))).V);
InvokeC(InvokeC(o_6302, "filter", ref _ic[1549], Fn((V _arrowThis6430, int _argc6423, V S_6429, V _a6426, V _a6427, V _a6428, V[] _rest6424) => {
return ((S_6429 is var _t6431 && !Truthy(_t6431) ? _t6431 : (SEqS(GetC(S_6429, "mat", ref _ic[1547]), "metal") ? V.True : V.False)) is var _t6432 && !Truthy(_t6432) ? _t6432 : GetC(S_6429, "pts", ref _ic[1548]));
}, 1, "", true)), "forEach", ref _ic[1550], Fn((V _arrowThis6421, int _argc6414, V S_6420, V _a6417, V _a6418, V _a6419, V[] _rest6415) => {
Tup L_6422 = default;
L_6422 = CallT(bbS_38, V.Undef, S_6420);
if (((System.Math.Abs((ToNum(L_6422.Get(3)) - ToNum(TY_6310))) < 2.5) && ((ToNum(L_6422.Get(1)) - ToNum(L_6422.Get(0))) < 5D))) {
Call(spot_25, V.Undef, RS_6311, Arr(((V)(((ToNum(Add(L_6422.Get(0), L_6422.Get(1))) / 2D) + 0.6))), Add(TY_6310, ((V)(0.06))), ((V)(((ToNum(Add(L_6422.Get(4), L_6422.Get(5))) / 2D) + 0.5)))), Y3_37, ((V)(2.1)), ((V)(1.6)), ((V)(0.4)), ((V)(10D)));
}
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis6439, int _argc6433, V _a6435, V _a6436, V _a6437, V _a6438, V[] _rest6434) => {
double a_6440 = 0;
double r_6441 = 0;
V p_6442 = default;
V n_6443 = default;
a_6440 = ((ToNum(Call(R_6306, V.Undef)) * 2D) * PI_22);
r_6441 = 44.6;
{ V _t6444 = Call(cylPt_98, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(r_6441)), ((V)(a_6440)), ((V)((ToNum(TY_6310) - 1.5))));
{ V _t6445 = ListOf(_t6444);
{ V _t6446 = GetIdx(_t6445, 0D);
p_6442 = _t6446; }
{ V _t6447 = GetIdx(_t6445, 1D);
n_6443 = _t6447; }
} }
InvokeC(SPL_6312, "line", ref _ic[1551], Arr(p_6442, Call(add_30, V.Undef, p_6442, Arr(((V)(((-FdLibm.Sin(a_6440)) * 2.2))), ((V)(0.3)), ((V)((FdLibm.Cos(a_6440) * 2.2)))))), n_6443, ((V)(0.3)));
return default;
}, 0, "", true));
CN_6313 = Call(cyl_14, V.Undef, ((V)((-20D))), TY_6310, ((V)((-14D))), ((V)(4.2)), ((V)(8D)), ((V)("#b9bec4")), NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("metal"))).V);
SO_6314 = Call(dec_24, V.Undef, ((V)("#4a3426")));
LB_6315 = Call(dec_24, V.Undef, ((V)("#d9483b")));
LW_6316 = Call(dec_24, V.Undef, ((V)("#f4ead2")));
RB_6317 = Call(dec_24, V.Undef, ((V)("#8a8f94")), NewObj(1).Put("op", ((V)(0.6))).V);
Call(spot_25, V.Undef, SO_6314, Arr(((V)((-20D))), Add(TY_6310, ((V)(8.06))), ((V)((-14D)))), Y3_37, ((V)(3.8)), ((V)(3.8)), ((V)(0D)), ((V)(12D)));
Call(rep_29, V.Undef, ((V)(14D)), Fn((V _arrowThis6455, int _argc6448, V i_6454, V _a6451, V _a6452, V _a6453, V[] _rest6449) => {
double a_6456 = 0;
a_6456 = (((ToNum(i_6454) / 14D) * 2D) * PI_22);
InvokeC(LB_6315, "line", ref _ic[1552], Arr(Arr(((V)(((-20D) + (FdLibm.Cos(a_6456) * 4.26)))), Add(TY_6310, ((V)(2.4))), ((V)(((-14D) + (FdLibm.Sin(a_6456) * 4.26))))), Arr(((V)(((-20D) + (FdLibm.Cos((a_6456 + ((2D * PI_22) / 14D))) * 4.26)))), Add(TY_6310, ((V)(2.4))), ((V)(((-14D) + (FdLibm.Sin((a_6456 + ((2D * PI_22) / 14D))) * 4.26)))))), Arr(((V)(FdLibm.Cos(a_6456))), ((V)(0D)), ((V)(FdLibm.Sin(a_6456)))), ((V)(3.2)));
return default;
}, 1, "", true));
Call(ringD_99, V.Undef, LW_6316, ((V)((-20D))), ((V)((-14D))), ((V)(4.24)), Add(TY_6310, ((V)(2.6))), ((V)(0.6)), ((V)(16D)), ((V)((PI_22 * 0.25))), ((V)((PI_22 * 0.75))));
InvokeC(Arr(((V)(1D)), ((V)(7.4))), "forEach", ref _ic[1553], Fn((V _arrowThis6464, int _argc6457, V y_6463, V _a6460, V _a6461, V _a6462, V[] _rest6458) => {
return Call(ringD_99, V.Undef, RB_6317, ((V)((-20D))), ((V)((-14D))), ((V)(4.24)), Add(TY_6310, y_6463), ((V)(0.3)), ((V)(20D)));
}, 1, "", true));
SU_6318 = InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(2.6)), ((V)("#6f9a6a"))), Arr(((V)((-1.8))), ((V)(1.2)), ((V)(1.8)), ((V)("#86b07a"))), Arr(((V)(1.9)), ((V)((-1D))), ((V)(1.7)), ((V)("#5f8a5a"))), Arr(((V)(0.6)), ((V)(2D)), ((V)(1.4)), ((V)("#9ac08a")))), "map", ref _ic[1554], Fn((V _arrowThis6480, int _argc6465, V _a6467, V _a6468, V _a6469, V _a6470, V[] _rest6466) => {
V dx_6473 = default;
V dz_6475 = default;
V r_6477 = default;
V c_6479 = default;
{ V _t6471 = ListOf(_a6467);
{ V _t6472 = GetIdx(_t6471, 0D);
dx_6473 = _t6472; }
{ V _t6474 = GetIdx(_t6471, 1D);
dz_6475 = _t6474; }
{ V _t6476 = GetIdx(_t6471, 2D);
r_6477 = _t6476; }
{ V _t6478 = GetIdx(_t6471, 3D);
c_6479 = _t6478; }
}
return Call(ball_12, V.Undef, Add(((V)((-20D))), dx_6473), Add(TY_6310, ((V)(7.8))), Add(((V)((-14D))), dz_6475), r_6477, c_6479, NewObj(4).Put("sy", ((V)(0.75))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("mat", ((V)("pl"))).V);
}, 1, "", true));
NP_6319 = Call(box_13, V.Undef, ((V)(14D)), TY_6310, ((V)(18D)), ((V)(16D)), ((V)(0.9)), ((V)(11D)), ((V)("#ece7dc")), NewObj(2).Put("r", ((V)(0.3))).Put("yaw", ((V)((-0.35)))).V);
NT_6320 = Call(dec_24, V.Undef, ((V)("#4a4a50")), NewObj(1).Put("op", ((V)(0.6))).V);
NH_6321 = Call(dec_24, V.Undef, ((V)("#1f1f22")), NewObj(1).Put("op", ((V)(0.85))).V);
{
double c_6481 = 0;
double s2_6482 = 0;
V Pt_6483 = default;
c_6481 = FdLibm.Cos((-0.35));
s2_6482 = FdLibm.Sin((-0.35));
Pt_6483 = FnTup((V _arrowThis6492, int _argc6484, V a_6490, V b_6491, V _a6488, V _a6489, V[] _rest6485) => {
return new Tup(((V)(((14D + (ToNum(a_6490) * c_6481)) + (ToNum(b_6491) * s2_6482)))), Add(TY_6310, ((V)(0.96))), ((V)(((18D - (ToNum(a_6490) * s2_6482)) + (ToNum(b_6491) * c_6481)))));
}, 2, "", true);
InvokeC(NH_6321, "line", ref _ic[1555], Arr(Call(Pt_6483, V.Undef, ((V)((-6.5))), ((V)((-3.8)))), Call(Pt_6483, V.Undef, ((V)(6.5)), ((V)((-3.8))))), Y3_37, ((V)(1.1)));
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis6500, int _argc6493, V i_6499, V _a6496, V _a6497, V _a6498, V[] _rest6494) => {
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[1557], Fn((V _arrowThis6508, int _argc6501, V sg_6507, V _a6504, V _a6505, V _a6506, V[] _rest6502) => {
return InvokeC(NT_6320, "line", ref _ic[1556], Arr(Call(Pt_6483, V.Undef, ((V)((GtN(sg_6507, 0D) ? 0.6 : (-6.6)))), ((V)(((-1.6) + (ToNum(i_6499) * 0.95))))), Call(Pt_6483, V.Undef, ((V)((GtN(sg_6507, 0D) ? 6.6 : (-0.6)))), ((V)(((-1.6) + (ToNum(i_6499) * 0.95)))))), Y3_37, ((V)(0.3)));
}, 1, "", true));
}, 1, "", true));
InvokeC(NT_6320, "line", ref _ic[1558], Arr(Call(Pt_6483, V.Undef, ((V)(0D)), ((V)((-3D)))), Call(Pt_6483, V.Undef, ((V)(0D)), ((V)(4.8)))), Y3_37, ((V)(0.2)));
}
CS_6322 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1559], Fn((V _arrowThis6516, int _argc6509, V i_6515, V _a6512, V _a6513, V _a6514, V[] _rest6510) => {
return Call(cyl_14, V.Undef, ((V)(24D)), Add(TY_6310, ((V)((ToNum(i_6515) * 0.9)))), ((V)(((-12D) + (ToNum(i_6515) * 0.3)))), ((V)(3.6)), ((V)(0.9)), ((V)((NumTruthy((ToNum(i_6515) % 2D)) ? "#b98a58" : "#c9a46a"))), NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("wood"))).V);
}, 1, "", true));
Call(on_6305, V.Undef, GetC(top_6309, "S", ref _ic[1560]), Arr(CN_6313, NP_6319, GetIdx(CS_6322, 0D)));
Call(on_6305, V.Undef, CN_6313, new ArrBuilder().Add(SO_6314).Add(LB_6315).Add(LW_6316).Add(RB_6317).Spread(SU_6318).V);
Call(on_6305, V.Undef, NP_6319, Arr(NT_6320, NH_6321));
Call(on_6305, V.Undef, GetIdx(CS_6322, 0D), Arr(GetIdx(CS_6322, 1D)));
Call(on_6305, V.Undef, GetIdx(CS_6322, 1D), Arr(GetIdx(CS_6322, 2D)));
return default;
}, 2, "", true)));
Set(N_21, "torch25", Fn((V _arrowThis6524, int _argc6517, V S_6523, V _a6520, V _a6521, V _a6522, V[] _rest6518) => {
V B_6525 = default;
V D_6526 = default;
B_6525 = InvokeC(N_21, "torch24", ref _ic[1561], S_6523);
D_6526 = Object_assign(NewObj(0).V, B_6525);
Set(D_6526, "fx", Fn((V _arrowThis6534, int _argc6527, V c_6533, V _a6530, V _a6531, V _a6532, V[] _rest6528) => {
V b_6535 = default;
V q_6536 = default;
V k_6537 = default;
V m_6538 = default;
b_6535 = (Truthy(GetC(B_6525, "fx", ref _ic[1563])) ? (InvokeC(B_6525, "fx", ref _ic[1562], c_6533) is var _t6539 && Truthy(_t6539) ? _t6539 : NewObj(0).V) : NewObj(0).V);
q_6536 = InvokeC(c_6533, "p", ref _ic[1564], ((V)(8D)), ((V)(136D)), ((V)(12D)));
k_6537 = GetC(c_6533, "k", ref _ic[1565]);
m_6538 = ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_20, V.Undef, GetIdx(q_6536, 0D))).S(" ").V(Call(f1_20, V.Undef, GetIdx(q_6536, 1D))).S(")\"><g><animateMotion dur=\"5.2s\" repeatCount=\"indefinite\" path=\"M0 0C").V(Call(f1_20, V.Undef, ((V)((16D * ToNum(k_6537)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((-8D) * ToNum(k_6537)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((14D * ToNum(k_6537)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((10D * ToNum(k_6537)))))).S(" 0 ").V(Call(f1_20, V.Undef, ((V)((6D * ToNum(k_6537)))))).S("S").V(Call(f1_20, V.Undef, ((V)(((-18D) * ToNum(k_6537)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((-10D) * ToNum(k_6537)))))).S(" 0 0\"/><g transform=\"scale(").V(Call(f1_20, V.Undef, ((V)((ToNum(k_6537) * 0.7))))).S(")\"><ellipse rx=\"0.8\" ry=\"2\" fill=\"#5a4a3a\"/>").V(InvokeC(InvokeC(Arr(((V)("-1")), ((V)("1"))), "map", ref _ic[1566], Fn((V _arrowThis6547, int _argc6540, V sg_6546, V _a6543, V _a6544, V _a6545, V[] _rest6541) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 -0.6C").N((ToNum(sg_6546) * 4D)).S(" -4 ").N((ToNum(sg_6546) * 5D)).S(" 0 ").N((ToNum(sg_6546) * 0.6)).S(" 1Z\" fill=\"#b8a88e\" stroke=\"#6b5a46\" stroke-width=\"0.3\"><animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;0.25 1;1 1\" dur=\"0.14s\" repeatCount=\"indefinite\"/></path>").End()));
}, 1, "", true)), "join", ref _ic[1567], ((V)("")))).S("</g></g></g>").End()));
return Object_assign(NewObj(0).V, b_6535, NewObj(2).Put("front", Add((GetC(b_6535, "front", ref _ic[1568]) is var _t6548 && Truthy(_t6548) ? _t6548 : ((V)(""))), m_6538)).Put("bb", Call(mergeBB_55, V.Undef, GetC(b_6535, "bb", ref _ic[1569]), Arr(((V)((ToNum(GetIdx(q_6536, 0D)) - (24D * ToNum(k_6537))))), ((V)((ToNum(GetIdx(q_6536, 1D)) - (16D * ToNum(k_6537))))), Add(GetIdx(q_6536, 0D), ((V)((24D * ToNum(k_6537))))), Add(GetIdx(q_6536, 1D), ((V)((16D * ToNum(k_6537)))))))).V);
return default;
}, 1, "", true));
return D_6526;
return default;
}, 1, "", true));
PF_107 = NewObj(3).Put("rx", ((V)(33D))).Put("ry", ((V)(21.12))).Put("cy", ((V)(21.12))).V;
pfP_108 = FnTup((V _arrowThis6558, int _argc6549, V th_6555, V ph_6556, V k_6557, V _a6554, V[] _rest6550) => {
double c_6559 = 0;
V p_6560 = default;
V n_6561 = default;
c_6559 = FdLibm.Cos(ToNum(ph_6556));
p_6560 = Arr(((V)(((ToNum(GetC(PF_107, "rx", ref _ic[1570])) * c_6559) * FdLibm.Cos(ToNum(th_6555))))), Add(GetC(PF_107, "cy", ref _ic[1571]), ((V)((ToNum(GetC(PF_107, "ry", ref _ic[1572])) * FdLibm.Sin(ToNum(ph_6556)))))), ((V)(((ToNum(GetC(PF_107, "rx", ref _ic[1573])) * c_6559) * FdLibm.Sin(ToNum(th_6555))))));
n_6561 = Call(nz_35, V.Undef, Arr(((V)(((c_6559 * FdLibm.Cos(ToNum(th_6555))) / ToNum(GetC(PF_107, "rx", ref _ic[1574]))))), ((V)((FdLibm.Sin(ToNum(ph_6556)) / ToNum(GetC(PF_107, "ry", ref _ic[1575]))))), ((V)(((c_6559 * FdLibm.Sin(ToNum(th_6555))) / ToNum(GetC(PF_107, "rx", ref _ic[1576])))))));
return new Tup(Call(add_30, V.Undef, p_6560, Call(mul_32, V.Undef, n_6561, (k_6557.IsNullish ? ((V)(0.12)) : k_6557))), n_6561);
return default;
}, 3, "", true);
pfL_109 = Fn((V _arrowThis6573, int _argc6562, V D_6568, V f_6569, V m_6570, V w_6571, V[] _rest6563) => {
V L_6574 = default;
V tp_6572 = default;
tp_6572 = (_argc6562 > 4 ? _rest6563[0] : V.Undef);
L_6574 = Call(rep_29, V.Undef, Add(m_6570, ((V)(1D))), Fn((V _arrowThis6582, int _argc6575, V i_6581, V _a6578, V _a6579, V _a6580, V[] _rest6576) => {
return Call(f_6569, V.Undef, ((V)((ToNum(i_6581) / ToNum(m_6570)))));
}, 1, "", true));
InvokeC(D_6568, "line", ref _ic[1579], InvokeC(L_6574, "map", ref _ic[1577], Fn((V _arrowThis6590, int _argc6583, V q_6589, V _a6586, V _a6587, V _a6588, V[] _rest6584) => {
return GetIdx(q_6589, 0D);
}, 1, "", true)), InvokeC(L_6574, "map", ref _ic[1578], Fn((V _arrowThis6598, int _argc6591, V q_6597, V _a6594, V _a6595, V _a6596, V[] _rest6592) => {
return GetIdx(q_6597, 1D);
}, 1, "", true)), w_6571, tp_6572);
return default;
}, 5, "", true);
POUFK_110 = NewObj(6).Put("#efe6d4", ((V)("mac"))).Put("#1f6a4c", ((V)("vel"))).Put("#2f4870", ((V)("vel"))).Put("#a8592b", ((V)("lea"))).Put("#b9a6e0", ((V)("bou"))).Put("#d8a531", ((V)("knit"))).V;
hexRGB_111 = FnTup((V _arrowThis6606, int _argc6599, V h_6605, V _a6602, V _a6603, V _a6604, V[] _rest6600) => {
double n_6607 = 0;
n_6607 = ParseInt(InvokeC(((V)(ToStrS(h_6605))), "slice", ref _ic[1580], ((V)(1D)), ((V)(7D))), ((V)(16D)));
return new Tup(((V)(((double)(ToInt32(((double)(ToInt32(n_6607) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(((double)(ToInt32(n_6607) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(n_6607) & ToInt32(255D))))));
return default;
}, 1, "", true);
pfKind_112 = Fn((V _arrowThis6615, int _argc6608, V c_6614, V _a6611, V _a6612, V _a6613, V[] _rest6609) => {
Tup q_6616 = default;
V best_6617 = default;
double bd_6618 = 0;
q_6616 = CallT(hexRGB_111, V.Undef, c_6614);
best_6617 = ((V)("knit"));
bd_6618 = 1000000000D;
InvokeC(Object_keys(POUFK_110), "forEach", ref _ic[1581], Fn((V _arrowThis6626, int _argc6619, V k_6625, V _a6622, V _a6623, V _a6624, V[] _rest6620) => {
Tup p_6627 = default;
double d_6628 = 0;
p_6627 = CallT(hexRGB_111, V.Undef, Call(mix_19, V.Undef, k_6625, ((V)("#ffffff")), ((V)(0.1))));
d_6628 = ((Pow((ToNum(p_6627.Get(0)) - ToNum(q_6616.Get(0))), 2D) + Pow((ToNum(p_6627.Get(1)) - ToNum(q_6616.Get(1))), 2D)) + Pow((ToNum(p_6627.Get(2)) - ToNum(q_6616.Get(2))), 2D));
if ((d_6628 < bd_6618)) {
bd_6618 = d_6628;
best_6617 = GetK(POUFK_110, k_6625);
}
return default;
}, 1, "", true));
return best_6617;
return default;
}, 1, "", true);
Set(N_21, "pouf25", Fn((V _arrowThis6636, int _argc6629, V S_6635, V _a6632, V _a6633, V _a6634, V[] _rest6630) => {
V B_6637 = default;
V D_6638 = default;
B_6637 = InvokeC(N_21, "puffPouf", ref _ic[1582], S_6635);
D_6638 = Object_assign(NewObj(0).V, B_6637);
Set(D_6638, "build", Fn((V _arrowThis6646, int _argc6639, V P_6645, V _a6642, V _a6643, V _a6644, V[] _rest6640) => {
V o_6647 = default;
V on_6648 = default;
V R_6649 = default;
V c_6650 = default;
V kd_6651 = default;
V BL_6652 = default;
double top_6653 = 0;
double lo_6654 = 0;
double hi_6655 = 0;
V Ls_6656 = default;
V WL_6657 = default;
V WH_6658 = default;
V GA_6659 = default;
V LP_6660 = default;
o_6647 = InvokeC(B_6637, "build", ref _ic[1583], P_6645);
on_6648 = Call(glue_27, V.Undef, o_6647);
R_6649 = Call(R0_28, V.Undef, ((V)("pf25")));
c_6650 = GetC(P_6645, "a", ref _ic[1584]);
kd_6651 = Call(pfKind_112, V.Undef, c_6650);
BL_6652 = GetIdx(o_6647, 0D);
top_6653 = (System.Math.PI / 2D);
{
double i_6661 = 0;
i_6661 = (ToNum(GetC(o_6647, "length", ref _ic[1585])) - 1D);
while (true) {
if (!((i_6661 > 0D))) break;
Tup L_6663 = default;
L_6663 = CallT(bbS_38, V.Undef, GetIdx(o_6647, i_6661));
if (((((ToNum(L_6663.Get(1)) - ToNum(L_6663.Get(0))) < 4.5) && GtN(L_6663.Get(2), 36D)) && LtN(L_6663.Get(2), 39D))) {
InvokeC(o_6647, "splice", ref _ic[1586], ((V)(i_6661)), ((V)(1D)));
}
i_6661--;
}
}
InvokeC(InvokeC(o_6647, "slice", ref _ic[1587], ((V)(1D))), "forEach", ref _ic[1588], Fn((V _arrowThis6671, int _argc6664, V S2_6670, V _a6667, V _a6668, V _a6669, V[] _rest6665) => {
Set(S2_6670, "par", BL_6652);
return default;
}, 1, "", true));
lo_6654 = (-0.25);
hi_6655 = 1.32;
Ls_6656 = Arr();
if ((SEqS(kd_6651, "knit") || SEqS(kd_6651, "mac"))) {
V D1_6672 = default;
V D2_6673 = default;
V D3_6674 = default;
D1_6672 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.72))), NewObj(1).Put("op", ((V)(0.7))).V);
D2_6673 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_6650, ((V)("#ffffff")), ((V)(0.35))), NewObj(1).Put("op", ((V)(0.6))).V);
D3_6674 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.86))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Ls_6656, "push", ref _ic[1589], D1_6672, D2_6673, D3_6674);
if (SEqS(kd_6651, "knit")) {
double cols_6675 = 0;
double rows_6676 = 0;
cols_6675 = 30D;
rows_6676 = 11D;
Call(rep_29, V.Undef, ((V)(cols_6675)), Fn((V _arrowThis6684, int _argc6677, V i_6683, V _a6680, V _a6681, V _a6682, V[] _rest6678) => {
double t0_6685 = 0;
t0_6685 = (((ToNum(i_6683) / cols_6675) * 2D) * PI_22);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[1590], Fn((V _arrowThis6693, int _argc6686, V sg_6692, V _a6689, V _a6690, V _a6691, V[] _rest6687) => {
return Call(pfL_109, V.Undef, (LtN(sg_6692, 0D) ? D1_6672 : D2_6673), FnTup((V _arrowThis6701, int _argc6694, V u_6700, V _a6697, V _a6698, V _a6699, V[] _rest6695) => {
double ph_6702 = 0;
double wob_6703 = 0;
ph_6702 = (lo_6654 + ((hi_6655 - lo_6654) * ToNum(u_6700)));
wob_6703 = (((((ToNum(u_6700) * rows_6676) % 1D) < 0.5) ? ((ToNum(u_6700) * rows_6676) % 1D) : (1D - ((ToNum(u_6700) * rows_6676) % 1D))) * 2D);
return CallT(pfP_108, V.Undef, ((V)((t0_6685 + ((ToNum(sg_6692) * (0.035 + (wob_6703 * 0.05))) * Pow(FdLibm.Cos(ph_6702), (-0.2)))))), ((V)(ph_6702)));
return default;
}, 1, "", true), ((V)((rows_6676 * 4D))), ((V)(0.95)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(3D)), Fn((V _arrowThis6711, int _argc6704, V j_6710, V _a6707, V _a6708, V _a6709, V[] _rest6705) => {
return Call(pfL_109, V.Undef, D3_6674, FnTup((V _arrowThis6719, int _argc6712, V u_6718, V _a6715, V _a6716, V _a6717, V[] _rest6713) => {
return CallT(pfP_108, V.Undef, ((V)(((ToNum(u_6718) * 2D) * PI_22))), ((V)(((-0.05) - (ToNum(j_6710) * 0.08)))));
}, 1, "", true), ((V)(96D)), ((V)(0.7)));
}, 1, "", true));
} else {
double n_6720 = 0;
n_6720 = 18D;
Call(rep_29, V.Undef, ((V)(n_6720)), Fn((V _arrowThis6728, int _argc6721, V i_6727, V _a6724, V _a6725, V _a6726, V[] _rest6722) => {
return InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _ic[1591], Fn((V _arrowThis6736, int _argc6729, V sg_6735, V _a6732, V _a6733, V _a6734, V[] _rest6730) => {
return Call(pfL_109, V.Undef, D2_6673, FnTup((V _arrowThis6744, int _argc6737, V u_6743, V _a6740, V _a6741, V _a6742, V[] _rest6738) => {
double ph_6745 = 0;
ph_6745 = ((-0.3) + (1.5 * ToNum(u_6743)));
return CallT(pfP_108, V.Undef, ((V)(((((ToNum(i_6727) / n_6720) * 2D) * PI_22) + ((ToNum(sg_6735) * ToNum(u_6743)) * 1.4)))), ((V)(ph_6745)));
return default;
}, 1, "", true), ((V)(40D)), ((V)(0.8)));
}, 1, "", true));
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(n_6720)), Fn((V _arrowThis6753, int _argc6746, V i_6752, V _a6749, V _a6750, V _a6751, V[] _rest6747) => {
return Call(rep_29, V.Undef, ((V)(3D)), Fn((V _arrowThis6761, int _argc6754, V j_6760, V _a6757, V _a6758, V _a6759, V[] _rest6755) => {
double ph_6762 = 0;
double th_6763 = 0;
V p_6764 = default;
V nn_6765 = default;
ph_6762 = ((-0.3) + ((1.5 * ToNum(Add(j_6760, ((V)(0.5))))) / 3.1));
th_6763 = (((((ToNum(i_6752) / n_6720) * 2D) * PI_22) + (NumTruthy((ToNum(j_6760) % 2D)) ? (PI_22 / n_6720) : 0D)) + (((0.7 * ToNum(Add(j_6760, ((V)(0.5))))) / 3.1) * 0D));
{ Tup _t6766 = CallT(pfP_108, V.Undef, ((V)((th_6763 + ((0.7 * (ToNum(Add(j_6760, ((V)(0.5)))) / 3.1)) * 0D)))), ((V)(ph_6762)), ((V)(0.2))).Listed();
p_6764 = _t6766.Get(0);
nn_6765 = _t6766.Get(1);
}
Call(spot_25, V.Undef, D1_6672, p_6764, nn_6765, ((V)(1.3)), ((V)(1.1)), ((V)(0D)), ((V)(8D)));
Call(spot_25, V.Undef, D2_6673, Call(add_30, V.Undef, p_6764, Call(mul_32, V.Undef, nn_6765, ((V)(0.05)))), nn_6765, ((V)(0.6)), ((V)(0.5)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(rep_29, V.Undef, ((V)((n_6720 * 2D))), Fn((V _arrowThis6774, int _argc6767, V i_6773, V _a6770, V _a6771, V _a6772, V[] _rest6768) => {
V p_6775 = default;
V nn_6776 = default;
{ Tup _t6777 = CallT(pfP_108, V.Undef, ((V)((((ToNum(i_6773) / (n_6720 * 2D)) * 2D) * PI_22))), ((V)((-0.42))), ((V)(0.1))).Listed();
p_6775 = _t6777.Get(0);
nn_6776 = _t6777.Get(1);
}
InvokeC(D3_6674, "line", ref _ic[1592], Arr(p_6775, Call(add_30, V.Undef, p_6775, Arr(((V)(0D)), ((V)((-2.6))), ((V)(0D))))), nn_6776, ((V)(0.5)));
return default;
}, 1, "", true));
}
} else {
if (SEqS(kd_6651, "vel")) {
V D1_6778 = default;
V D2_6779 = default;
V PL_6780 = default;
D1_6778 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_6650, ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("op", ((V)(0.22))).V);
D2_6779 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.82))), NewObj(1).Put("op", ((V)(0.2))).V);
PL_6780 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.68))), NewObj(1).Put("op", ((V)(0.6))).V);
InvokeC(Ls_6656, "push", ref _ic[1593], D1_6778, D2_6779, PL_6780);
Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis6788, int _argc6781, V i_6787, V _a6784, V _a6785, V _a6786, V[] _rest6782) => {
double ph_6789 = 0;
double ph2_6790 = 0;
ph_6789 = ((ToNum(Call(R_6649, V.Undef)) * 0.9) - 0.1);
ph2_6790 = (ToNum(Call(R_6649, V.Undef)) * 6D);
Call(pfL_109, V.Undef, (NumTruthy((ToNum(i_6787) % 2D)) ? D2_6779 : D1_6778), FnTup((V _arrowThis6798, int _argc6791, V u_6797, V _a6794, V _a6795, V _a6796, V[] _rest6792) => {
return CallT(pfP_108, V.Undef, ((V)(((((ToNum(u_6797) * 2D) * PI_22) * 0.45) + ph2_6790))), ((V)((ph_6789 + (FdLibm.Sin(((ToNum(u_6797) * 7D) + ph2_6790)) * 0.08)))));
}, 1, "", true), ((V)(30D)), ((V)((2D + (ToNum(Call(R_6649, V.Undef)) * 2D)))), ((V)(1D)));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(12D)), Fn((V _arrowThis6806, int _argc6799, V i_6805, V _a6802, V _a6803, V _a6804, V[] _rest6800) => {
return Call(pfL_109, V.Undef, PL_6780, FnTup((V _arrowThis6814, int _argc6807, V u_6813, V _a6810, V _a6811, V _a6812, V[] _rest6808) => {
return CallT(pfP_108, V.Undef, ((V)(((((ToNum(i_6805) / 12D) * 2D) * PI_22) + (FdLibm.Sin((ToNum(u_6813) * 3D)) * 0.05)))), ((V)(((top_6653 - 0.08) - (ToNum(u_6813) * 0.62)))));
}, 1, "", true), ((V)(12D)), ((V)(0.6)), ((V)(1D)));
}, 1, "", true));
} else {
if (SEqS(kd_6651, "lea")) {
V PA_6815 = default;
V FL_6816 = default;
V SM_6817 = default;
V ST_6818 = default;
PA_6815 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_6650, ((V)("#ffe2b8")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.25))).V);
FL_6816 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.75))), NewObj(1).Put("op", ((V)(0.28))).V);
SM_6817 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.55))), NewObj(1).Put("op", ((V)(0.8))).V);
ST_6818 = Call(dec_24, V.Undef, ((V)("#f2e2c0")), NewObj(1).Put("op", ((V)(0.85))).V);
InvokeC(Ls_6656, "push", ref _ic[1594], PA_6815, FL_6816, SM_6817, ST_6818);
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis6826, int _argc6819, V i_6825, V _a6822, V _a6823, V _a6824, V[] _rest6820) => {
double t0_6827 = 0;
t0_6827 = (((ToNum(i_6825) / 6D) * 2D) * PI_22);
Call(pfL_109, V.Undef, SM_6817, FnTup((V _arrowThis6835, int _argc6828, V u_6834, V _a6831, V _a6832, V _a6833, V[] _rest6829) => {
return CallT(pfP_108, V.Undef, ((V)(t0_6827)), ((V)(((-0.35) + (((top_6653 - 0.06) + 0.35) * ToNum(u_6834))))));
}, 1, "", true), ((V)(24D)), ((V)(0.6)));
Call(rep_29, V.Undef, ((V)(18D)), Fn((V _arrowThis6843, int _argc6836, V k_6842, V _a6839, V _a6840, V _a6841, V[] _rest6837) => {
double ph_6844 = 0;
ph_6844 = ((-0.3) + ((((top_6653 - 0.15) + 0.3) * ToNum(k_6842)) / 18D));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[1596], Fn((V _arrowThis6852, int _argc6845, V sg_6851, V _a6848, V _a6849, V _a6850, V[] _rest6846) => {
V a_6853 = default;
V b_6854 = default;
V nn_6855 = default;
{ Tup _t6856 = CallT(pfP_108, V.Undef, ((V)((t0_6827 + ((ToNum(sg_6851) * 0.035) / Max(0.2, FdLibm.Cos(ph_6844)))))), ((V)(ph_6844)), ((V)(0.16))).Listed();
a_6853 = _t6856.Get(0);
}
{ Tup _t6857 = CallT(pfP_108, V.Undef, ((V)((t0_6827 + ((ToNum(sg_6851) * 0.035) / Max(0.2, FdLibm.Cos(ph_6844)))))), ((V)((ph_6844 + 0.045))), ((V)(0.16))).Listed();
b_6854 = _t6857.Get(0);
nn_6855 = _t6857.Get(1);
}
InvokeC(ST_6818, "line", ref _ic[1595], Arr(a_6853, b_6854), nn_6855, ((V)(0.3)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(4D)), Fn((V _arrowThis6864, int _argc6858, V _a6860, V _a6861, V _a6862, V _a6863, V[] _rest6859) => {
double th_6865 = 0;
th_6865 = ((ToNum(Call(R_6649, V.Undef)) * 2D) * PI_22);
Call(pfL_109, V.Undef, PA_6815, FnTup((V _arrowThis6873, int _argc6866, V u_6872, V _a6869, V _a6870, V _a6871, V[] _rest6867) => {
return CallT(pfP_108, V.Undef, ((V)((th_6865 + (ToNum(u_6872) * 0.8)))), ((V)((0.5 + (FdLibm.Sin((ToNum(u_6872) * 4D)) * 0.1)))));
}, 1, "", true), ((V)(12D)), ((V)(3D)), ((V)(1D)));
return default;
}, 0, "", true));
Call(rep_29, V.Undef, ((V)(90D)), Fn((V _arrowThis6880, int _argc6874, V _a6876, V _a6877, V _a6878, V _a6879, V[] _rest6875) => {
V p_6881 = default;
V nn_6882 = default;
{ Tup _t6883 = CallT(pfP_108, V.Undef, ((V)(((ToNum(Call(R_6649, V.Undef)) * 2D) * PI_22))), ((V)(((-0.2) + (ToNum(Call(R_6649, V.Undef)) * 1.4)))), ((V)(0.1))).Listed();
p_6881 = _t6883.Get(0);
nn_6882 = _t6883.Get(1);
}
Call(spot_25, V.Undef, FL_6816, p_6881, nn_6882, ((V)(0.3)), ((V)(0.25)), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
} else {
V D1_6884 = default;
V D2_6885 = default;
D1_6884 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_6650, ((V)("#ffffff")), ((V)(0.55))), NewObj(1).Put("op", ((V)(0.65))).V);
D2_6885 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.82))), NewObj(1).Put("op", ((V)(0.5))).V);
InvokeC(Ls_6656, "push", ref _ic[1597], D1_6884, D2_6885);
{
V ph_6886 = default;
ph_6886 = ((V)((-0.3)));
while (true) {
V ph_6886_it = ph_6886;
if (!(LtN(ph_6886_it, (top_6653 - 0.1)))) break;
double n_6888 = 0;
n_6888 = Max(6D, Round((FdLibm.Cos(ToNum(ph_6886_it)) * 74D)));
Call(rep_29, V.Undef, ((V)(n_6888)), Fn((V _arrowThis6896, int _argc6889, V i_6895, V _a6892, V _a6893, V _a6894, V[] _rest6890) => {
double th_6897 = 0;
V p_6898 = default;
V nn_6899 = default;
th_6897 = (((ToNum(Add(i_6895, ((V)(((Round((ToNum(ph_6886_it) / 0.085)) % 2D) * 0.5))))) / n_6888) * 2D) * PI_22);
{ Tup _t6900 = CallT(pfP_108, V.Undef, ((V)(th_6897)), ph_6886_it, ((V)(0.16))).Listed();
p_6898 = _t6900.Get(0);
nn_6899 = _t6900.Get(1);
}
Call(spot_25, V.Undef, (NumTruthy((ToNum(i_6895) % 3D)) ? D1_6884 : D2_6885), p_6898, nn_6899, ((V)(0.7)), ((V)(0.6)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
ph_6886 = ph_6886_it;
ph_6886 = Add(ph_6886, ((V)(0.085)));
}
}
}
}
}
WL_6657 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.66))), NewObj(1).Put("op", ((V)(0.85))).V);
WH_6658 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_6650, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("op", ((V)(0.5))).V);
GA_6659 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6650, ((V)(0.7))), NewObj(1).Put("op", ((V)(0.55))).V);
Call(pfL_109, V.Undef, WL_6657, FnTup((V _arrowThis6908, int _argc6901, V u_6907, V _a6904, V _a6905, V _a6906, V[] _rest6902) => {
return CallT(pfP_108, V.Undef, ((V)(((ToNum(u_6907) * 2D) * PI_22))), ((V)(0D)), ((V)(0.3)));
}, 1, "", true), ((V)(96D)), ((V)(1.1)));
Call(pfL_109, V.Undef, WH_6658, FnTup((V _arrowThis6916, int _argc6909, V u_6915, V _a6912, V _a6913, V _a6914, V[] _rest6910) => {
return CallT(pfP_108, V.Undef, ((V)(((ToNum(u_6915) * 2D) * PI_22))), ((V)(0.035)), ((V)(0.32)));
}, 1, "", true), ((V)(96D)), ((V)(0.35)));
Call(rep_29, V.Undef, ((V)(16D)), Fn((V _arrowThis6924, int _argc6917, V i_6923, V _a6920, V _a6921, V _a6922, V[] _rest6918) => {
return Call(pfL_109, V.Undef, GA_6659, FnTup((V _arrowThis6932, int _argc6925, V u_6931, V _a6928, V _a6929, V _a6930, V[] _rest6926) => {
return CallT(pfP_108, V.Undef, ((V)((((ToNum(i_6923) / 16D) * 2D) * PI_22))), ((V)(((top_6653 - 0.02) - (ToNum(u_6931) * 0.28)))), ((V)(0.14)));
}, 1, "", true), ((V)(6D)), ((V)(0.45)), ((V)(1D)));
}, 1, "", true));
Call(on_6648, V.Undef, BL_6652, InvokeC(Ls_6656, "concat", ref _ic[1598], Arr(WL_6657, WH_6658, GA_6659)));
LP_6660 = Call(solid_11, V.Undef, NewObj(13).Put("ax", ((V)("x"))).Put("sh", ((V)("arc"))).Put("c", Arr(((V)(0D)), ((V)((ToNum(GetC(PF_107, "cy", ref _ic[1599])) - 0.6))))).Put("a", ((V)(2.2))).Put("b", ((V)(2.8))).Put("th", ((V)(0.7))).Put("a0", ((V)(PI_22))).Put("a1", ((V)((PI_22 * 2D)))).Put("n", ((V)(10D))).Put("rings", Arr(Arr(((V)((ToNum(GetC(PF_107, "rx", ref _ic[1600])) - 0.2))), ((V)(0D))), Arr(Add(GetC(PF_107, "rx", ref _ic[1601]), ((V)(0.8))), ((V)(0D))))).Put("col", Call(shade_18, V.Undef, c_6650, ((V)(0.7)))).Put("mat", ((V)("fab"))).Put("noOut", ((V)(1D))).V);
Call(on_6648, V.Undef, BL_6652, Arr(LP_6660));
return o_6647;
return default;
}, 1, "", true));
return D_6638;
return default;
}, 1, "", true));
luxFix_113 = Fn((V _arrowThis6940, int _argc6933, V o_6939, V _a6936, V _a6937, V _a6938, V[] _rest6934) => {
V B_6941 = default;
V top_6942 = default;
V ap_6943 = default;
V rim_6944 = default;
B_6941 = InvokeC(InvokeC(o_6939, "filter", ref _ic[1606], Fn((V _arrowThis6960, int _argc6953, V S_6959, V _a6956, V _a6957, V _a6958, V[] _rest6954) => {
return (((S_6959 is var _t6961 && !Truthy(_t6961) ? _t6961 : GetC(S_6959, "pts", ref _ic[1602])) is var _t6962 && !Truthy(_t6962) ? _t6962 : GetC(GetC(S_6959, "pts", ref _ic[1603]), "length", ref _ic[1604])) is var _t6963 && !Truthy(_t6963) ? _t6963 : (!(Truthy(GetC(S_6959, "par", ref _ic[1605]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[1607], Fn((V _arrowThis6952, int _argc6945, V S_6951, V _a6948, V _a6949, V _a6950, V[] _rest6946) => {
return NewObj(2).Put("S", S_6951).Put("L", Call(bbS_38, V.Undef, S_6951)).V;
}, 1, "", true));
top_6942 = InvokeC(B_6941, "find", ref _ic[1613], Fn((V _arrowThis6971, int _argc6964, V b_6970, V _a6967, V _a6968, V _a6969, V[] _rest6965) => {
return (((SEqS(GetC(GetC(b_6970, "S", ref _ic[1608]), "mat", ref _ic[1609]), "cer") && (System.Math.Abs((ToNum(GetIdx(GetC(b_6970, "L", ref _ic[1610]), 3D)) - 40.8)) < 0.8)) && ((ToNum(GetIdx(GetC(b_6970, "L", ref _ic[1611]), 1D)) - ToNum(GetIdx(GetC(b_6970, "L", ref _ic[1612]), 0D))) > 100D)) ? V.True : V.False);
}, 1, "", true));
ap_6943 = InvokeC(B_6941, "find", ref _ic[1619], Fn((V _arrowThis6979, int _argc6972, V b_6978, V _a6975, V _a6976, V _a6977, V[] _rest6973) => {
return (((SEq(GetC(GetC(b_6978, "S", ref _ic[1614]), "col", ref _ic[1615]), GOLD_23) && (System.Math.Abs((ToNum(GetIdx(GetC(b_6978, "L", ref _ic[1616]), 2D)) - 28D)) < 0.6)) && ((ToNum(GetIdx(GetC(b_6978, "L", ref _ic[1617]), 1D)) - ToNum(GetIdx(GetC(b_6978, "L", ref _ic[1618]), 0D))) > 100D)) ? V.True : V.False);
}, 1, "", true));
rim_6944 = InvokeC(B_6941, "find", ref _ic[1625], Fn((V _arrowThis6987, int _argc6980, V b_6986, V _a6983, V _a6984, V _a6985, V[] _rest6981) => {
return (((SEq(GetC(GetC(b_6986, "S", ref _ic[1620]), "col", ref _ic[1621]), GOLD_23) && (System.Math.Abs((ToNum(GetIdx(GetC(b_6986, "L", ref _ic[1622]), 2D)) - 35D)) < 0.5)) && ((ToNum(GetIdx(GetC(b_6986, "L", ref _ic[1623]), 1D)) - ToNum(GetIdx(GetC(b_6986, "L", ref _ic[1624]), 0D))) > 110D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(top_6942)) {
InvokeC(B_6941, "forEach", ref _ic[1629], Fn((V _arrowThis6995, int _argc6988, V b_6994, V _a6991, V _a6992, V _a6993, V[] _rest6989) => {
if ((!SEq(b_6994, top_6942) && GtN(GetIdx(GetC(b_6994, "L", ref _ic[1626]), 2D), 40.3))) {
Set(GetC(b_6994, "S", ref _ic[1628]), "par", GetC(top_6942, "S", ref _ic[1627]));
}
return default;
}, 1, "", true));
}
if (Truthy(ap_6943)) {
InvokeC(B_6941, "forEach", ref _ic[1642], Fn((V _arrowThis7003, int _argc6996, V b_7002, V _a6999, V _a7000, V _a7001, V[] _rest6997) => {
if (((((((SEq(GetC(GetC(b_7002, "S", ref _ic[1630]), "col", ref _ic[1631]), GOLD_23) && !SEq(b_7002, ap_6943)) && !SEq(b_7002, rim_6944)) && GtN(GetIdx(GetC(b_7002, "L", ref _ic[1632]), 2D), 20D)) && LtN(GetIdx(GetC(b_7002, "L", ref _ic[1633]), 3D), 36D)) && ((ToNum(GetIdx(GetC(b_7002, "L", ref _ic[1634]), 1D)) - ToNum(GetIdx(GetC(b_7002, "L", ref _ic[1635]), 0D))) < 14D)) && (Max(System.Math.Abs(ToNum(Add(GetIdx(GetC(b_7002, "L", ref _ic[1636]), 0D), GetIdx(GetC(b_7002, "L", ref _ic[1637]), 1D)))), System.Math.Abs(ToNum(Add(GetIdx(GetC(b_7002, "L", ref _ic[1638]), 4D), GetIdx(GetC(b_7002, "L", ref _ic[1639]), 5D))))) > 40D))) {
Set(GetC(b_7002, "S", ref _ic[1641]), "par", GetC(ap_6943, "S", ref _ic[1640]));
}
return default;
}, 1, "", true));
}
InvokeC(B_6941, "forEach", ref _ic[1651], Fn((V _arrowThis7011, int _argc7004, V b_7010, V _a7007, V _a7008, V _a7009, V[] _rest7005) => {
if ((((SEq(GetC(GetC(b_7010, "S", ref _ic[1643]), "col", ref _ic[1644]), GOLD_23) && GtN(GetIdx(GetC(b_7010, "L", ref _ic[1645]), 2D), 2D)) && LtN(GetIdx(GetC(b_7010, "L", ref _ic[1646]), 2D), 4D)) && GtN(GetIdx(GetC(b_7010, "L", ref _ic[1647]), 3D), 29D))) {
V y0_7012 = default;
double k_7013 = 0;
y0_7012 = GetIdx(GetC(b_7010, "L", ref _ic[1648]), 2D);
k_7013 = ((27.6 - ToNum(y0_7012)) / (ToNum(GetIdx(GetC(b_7010, "L", ref _ic[1649]), 3D)) - ToNum(y0_7012)));
Call(mvPts_64, V.Undef, GetC(b_7010, "S", ref _ic[1650]), FnTup((V _arrowThis7021, int _argc7014, V p_7020, V _a7017, V _a7018, V _a7019, V[] _rest7015) => {
return new Tup(GetIdx(p_7020, 0D), Add(y0_7012, ((V)(((ToNum(GetIdx(p_7020, 1D)) - ToNum(y0_7012)) * k_7013)))), GetIdx(p_7020, 2D));
}, 1, "", true));
}
return default;
}, 1, "", true));
return default;
}, 1, "", true);
Set(N_21, "luxCoffeeF", Fn((V _arrowThis7029, int _argc7022, V S_7028, V _a7025, V _a7026, V _a7027, V[] _rest7023) => {
V B_7030 = default;
V D_7031 = default;
B_7030 = InvokeC(N_21, "luxCoffee", ref _ic[1652], S_7028);
D_7031 = Object_assign(NewObj(0).V, B_7030);
Set(D_7031, "build", Fn((V _arrowThis7039, int _argc7032, V P_7038, V _a7035, V _a7036, V _a7037, V[] _rest7033) => {
V o_7040 = default;
o_7040 = InvokeC(B_7030, "build", ref _ic[1653], P_7038);
Call(luxFix_113, V.Undef, o_7040);
return o_7040;
return default;
}, 1, "", true));
return D_7031;
return default;
}, 1, "", true));
Set(N_21, "lux25", Call(texWrap_78, V.Undef, ((V)("luxCoffeeF")), ((V)("lx")), NewObj(0).V, Fn((V _arrowThis7049, int _argc7041, V o_7047, V P_7048, V _a7045, V _a7046, V[] _rest7042) => {
V on_7050 = default;
V R_7051 = default;
V B_7052 = default;
V ap_7053 = default;
V top_7054 = default;
V bk_7055 = default;
on_7050 = Call(glue_27, V.Undef, o_7047);
R_7051 = Call(R0_28, V.Undef, ((V)("lx25")));
B_7052 = InvokeC(InvokeC(o_7047, "filter", ref _ic[1658], Fn((V _arrowThis7071, int _argc7064, V S_7070, V _a7067, V _a7068, V _a7069, V[] _rest7065) => {
return (((S_7070 is var _t7072 && !Truthy(_t7072) ? _t7072 : GetC(S_7070, "pts", ref _ic[1654])) is var _t7073 && !Truthy(_t7073) ? _t7073 : GetC(GetC(S_7070, "pts", ref _ic[1655]), "length", ref _ic[1656])) is var _t7074 && !Truthy(_t7074) ? _t7074 : (!(Truthy(GetC(S_7070, "par", ref _ic[1657]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[1659], Fn((V _arrowThis7063, int _argc7056, V S_7062, V _a7059, V _a7060, V _a7061, V[] _rest7057) => {
return NewObj(2).Put("S", S_7062).Put("L", Call(bbS_38, V.Undef, S_7062)).V;
}, 1, "", true));
ap_7053 = InvokeC(B_7052, "find", ref _ic[1665], Fn((V _arrowThis7082, int _argc7075, V b_7081, V _a7078, V _a7079, V _a7080, V[] _rest7076) => {
return (((SEq(GetC(GetC(b_7081, "S", ref _ic[1660]), "col", ref _ic[1661]), GOLD_23) && (System.Math.Abs((ToNum(GetIdx(GetC(b_7081, "L", ref _ic[1662]), 2D)) - 28D)) < 0.6)) && ((ToNum(GetIdx(GetC(b_7081, "L", ref _ic[1663]), 1D)) - ToNum(GetIdx(GetC(b_7081, "L", ref _ic[1664]), 0D))) > 100D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(ap_7053)) {
V SC_7083 = default;
V HL_7084 = default;
V BD_7085 = default;
double a_7086 = 0;
double b_7087 = 0;
double y0_7088 = 0;
double y1_7089 = 0;
V Pp_7090 = default;
V ln_7091 = default;
SC_7083 = Call(dec_24, V.Undef, ((V)("#9a6a14")), NewObj(1).Put("op", ((V)(0.75))).V);
HL_7084 = Call(dec_24, V.Undef, ((V)("#fff1b0")), NewObj(1).Put("op", ((V)(0.6))).V);
BD_7085 = Call(dec_24, V.Undef, ((V)("#fff1b0")), NewObj(1).Put("op", ((V)(0.85))).V);
a_7086 = 54D;
b_7087 = 30D;
y0_7088 = 28D;
y1_7089 = 35D;
Pp_7090 = FnTup((V _arrowThis7101, int _argc7092, V t_7098, V y_7099, V k_7100, V _a7097, V[] _rest7093) => {
return new Tup(Arr(((V)((FdLibm.Cos(ToNum(t_7098)) * ToNum(Add(((V)(a_7086)), (k_7100 is var _t7102 && Truthy(_t7102) ? _t7102 : ((V)(0.12)))))))), y_7099, ((V)((FdLibm.Sin(ToNum(t_7098)) * ToNum(Add(((V)(b_7087)), (k_7100 is var _t7103 && Truthy(_t7103) ? _t7103 : ((V)(0.12))))))))), InvokeC(Arr(((V)((FdLibm.Cos(ToNum(t_7098)) * b_7087))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(t_7098)) * a_7086)))), "map", ref _ic[1666], Fn((V _arrowThis7113, int _argc7104, V v_7110, V i_7111, V A_7112, V _a7109, V[] _rest7105) => {
return ((V)((ToNum(v_7110) / ToNum(InvokeSpread(G("Math"), "hypot", new ArrBuilder().Spread(A_7112).V)))));
}, 3, "", true)));
}, 3, "", true);
ln_7091 = Fn((V _arrowThis7124, int _argc7114, V D_7120, V f_7121, V m_7122, V w_7123, V[] _rest7115) => {
V L_7125 = default;
L_7125 = Call(rep_29, V.Undef, Add(m_7122, ((V)(1D))), Fn((V _arrowThis7133, int _argc7126, V i_7132, V _a7129, V _a7130, V _a7131, V[] _rest7127) => {
return Call(f_7121, V.Undef, ((V)((ToNum(i_7132) / ToNum(m_7122)))));
}, 1, "", true));
InvokeC(D_7120, "line", ref _ic[1669], InvokeC(L_7125, "map", ref _ic[1667], Fn((V _arrowThis7141, int _argc7134, V q_7140, V _a7137, V _a7138, V _a7139, V[] _rest7135) => {
return GetIdx(q_7140, 0D);
}, 1, "", true)), InvokeC(L_7125, "map", ref _ic[1668], Fn((V _arrowThis7149, int _argc7142, V q_7148, V _a7145, V _a7146, V _a7147, V[] _rest7143) => {
return GetIdx(q_7148, 1D);
}, 1, "", true)), w_7123);
return default;
}, 4, "", true);
Call(rep_29, V.Undef, ((V)(14D)), Fn((V _arrowThis7157, int _argc7150, V i_7156, V _a7153, V _a7154, V _a7155, V[] _rest7151) => {
double t0_7158 = 0;
double dt2_7159 = 0;
t0_7158 = (((ToNum(i_7156) / 14D) * 2D) * PI_22);
dt2_7159 = ((2D * PI_22) / 14D);
Call(ln_7091, V.Undef, SC_7083, FnTup((V _arrowThis7167, int _argc7160, V u_7166, V _a7163, V _a7164, V _a7165, V[] _rest7161) => {
return CallT(Pp_7090, V.Undef, ((V)(((t0_7158 + (dt2_7159 * 0.1)) + ((ToNum(u_7166) * dt2_7159) * 0.8)))), ((V)(((y0_7088 + 3.5) + (FdLibm.Sin(((ToNum(u_7166) * PI_22) * 2D)) * 1.6)))));
}, 1, "", true), ((V)(14D)), ((V)(0.45)));
Call(ln_7091, V.Undef, HL_7084, FnTup((V _arrowThis7175, int _argc7168, V u_7174, V _a7171, V _a7172, V _a7173, V[] _rest7169) => {
return CallT(Pp_7090, V.Undef, ((V)(((t0_7158 + (dt2_7159 * 0.12)) + ((ToNum(u_7174) * dt2_7159) * 0.76)))), ((V)(((y0_7088 + 3.9) + (FdLibm.Sin(((ToNum(u_7174) * PI_22) * 2D)) * 1.6)))));
}, 1, "", true), ((V)(14D)), ((V)(0.25)));
InvokeC(Arr(((V)(0.25)), ((V)(0.75))), "forEach", ref _ic[1670], Fn((V _arrowThis7183, int _argc7176, V f_7182, V _a7179, V _a7180, V _a7181, V[] _rest7177) => {
V p_7184 = default;
V n_7185 = default;
{ Tup _t7186 = CallT(Pp_7090, V.Undef, ((V)((t0_7158 + (dt2_7159 * ToNum(f_7182))))), ((V)(((y0_7088 + 3.5) + (LtN(f_7182, 0.5) ? 1.6 : (-1.6))))), ((V)(0.15))).Listed();
p_7184 = _t7186.Get(0);
n_7185 = _t7186.Get(1);
}
Call(spot_25, V.Undef, SC_7083, p_7184, n_7185, ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)(8D)));
Call(spot_25, V.Undef, HL_7084, Call(add_30, V.Undef, p_7184, Arr(((V)(0D)), ((V)(0.2)), ((V)(0D)))), n_7185, ((V)(0.4)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((y0_7088 + 0.8))), ((V)((y1_7089 - 0.8)))), "forEach", ref _ic[1671], Fn((V _arrowThis7194, int _argc7187, V y_7193, V _a7190, V _a7191, V _a7192, V[] _rest7188) => {
return Call(rep_29, V.Undef, ((V)(90D)), Fn((V _arrowThis7202, int _argc7195, V i_7201, V _a7198, V _a7199, V _a7200, V[] _rest7196) => {
V p_7203 = default;
V n_7204 = default;
{ Tup _t7205 = CallT(Pp_7090, V.Undef, ((V)((((ToNum(i_7201) / 90D) * 2D) * PI_22))), y_7193, ((V)(0.14))).Listed();
p_7203 = _t7205.Get(0);
n_7204 = _t7205.Get(1);
}
Call(spot_25, V.Undef, BD_7085, p_7203, n_7204, ((V)(0.42)), ((V)(0.42)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(on_7050, V.Undef, GetC(ap_7053, "S", ref _ic[1672]), Arr(SC_7083, HL_7084, BD_7085));
}
InvokeC(InvokeC(B_7052, "filter", ref _ic[1684], Fn((V _arrowThis7273, int _argc7266, V b_7272, V _a7269, V _a7270, V _a7271, V[] _rest7267) => {
return (((SEq(GetC(GetC(b_7272, "S", ref _ic[1678]), "col", ref _ic[1679]), GOLD_23) && ((ToNum(GetIdx(GetC(b_7272, "L", ref _ic[1680]), 3D)) - ToNum(GetIdx(GetC(b_7272, "L", ref _ic[1681]), 2D))) > 20D)) && ((ToNum(GetIdx(GetC(b_7272, "L", ref _ic[1682]), 1D)) - ToNum(GetIdx(GetC(b_7272, "L", ref _ic[1683]), 0D))) < 8D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[1685], Fn((V _arrowThis7216, int _argc7206, V _a7208, V _a7209, V _a7210, V _a7211, V[] _rest7207) => {
V FD_7217 = default;
V FH_7218 = default;
double cx_7219 = 0;
double cz_7220 = 0;
V S_7213 = default;
V L_7215 = default;
if (_a7208.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a7208));
{ V _t7212 = Get(_a7208, "S");
S_7213 = _t7212; }
{ V _t7214 = Get(_a7208, "L");
L_7215 = _t7214; }
FD_7217 = Call(dec_24, V.Undef, ((V)("#9a6a14")), NewObj(1).Put("op", ((V)(0.6))).V);
FH_7218 = Call(dec_24, V.Undef, ((V)("#fff1b0")), NewObj(1).Put("op", ((V)(0.5))).V);
cx_7219 = (ToNum(Add(GetIdx(L_7215, 0D), GetIdx(L_7215, 1D))) / 2D);
cz_7220 = (ToNum(Add(GetIdx(L_7215, 4D), GetIdx(L_7215, 5D))) / 2D);
Call(rep_29, V.Undef, ((V)(8D)), Fn((V _arrowThis7228, int _argc7221, V i_7227, V _a7224, V _a7225, V _a7226, V[] _rest7222) => {
double a_7229 = 0;
V k_7230 = default;
a_7229 = (((ToNum(i_7227) / 8D) * 2D) * PI_22);
k_7230 = Fn((V _arrowThis7238, int _argc7231, V y_7237, V _a7234, V _a7235, V _a7236, V[] _rest7232) => {
double t_7239 = 0;
t_7239 = ((ToNum(y_7237) - 3D) / 28D);
return ((V)((2.8 * ((t_7239 < 0.25) ? (0.9 - ((0.28 * t_7239) / 0.25)) : ((t_7239 < 0.64) ? (0.62 + ((0.28 * (t_7239 - 0.25)) / 0.39)) : (0.9 + ((0.7 * (t_7239 - 0.64)) / 0.25)))))));
return default;
}, 1, "", true);
InvokeC(FD_7217, "line", ref _ic[1674], InvokeC(Arr(((V)(5D)), ((V)(9D)), ((V)(13D)), ((V)(17D)), ((V)(20D))), "map", ref _ic[1673], FnTup((V _arrowThis7247, int _argc7240, V y_7246, V _a7243, V _a7244, V _a7245, V[] _rest7241) => {
return new Tup(((V)((cx_7219 + (FdLibm.Cos(a_7229) * ToNum(Add(Call(k_7230, V.Undef, y_7246), ((V)(0.06)))))))), y_7246, ((V)((cz_7220 + (FdLibm.Sin(a_7229) * ToNum(Add(Call(k_7230, V.Undef, y_7246), ((V)(0.06)))))))));
}, 1, "", true)), Arr(((V)(FdLibm.Cos(a_7229))), ((V)(0D)), ((V)(FdLibm.Sin(a_7229)))), ((V)(0.35)));
InvokeC(FH_7218, "line", ref _ic[1676], InvokeC(Arr(((V)(5D)), ((V)(9D)), ((V)(13D)), ((V)(17D)), ((V)(20D))), "map", ref _ic[1675], FnTup((V _arrowThis7255, int _argc7248, V y_7254, V _a7251, V _a7252, V _a7253, V[] _rest7249) => {
return new Tup(((V)((cx_7219 + (FdLibm.Cos((a_7229 + 0.2)) * ToNum(Add(Call(k_7230, V.Undef, y_7254), ((V)(0.06)))))))), y_7254, ((V)((cz_7220 + (FdLibm.Sin((a_7229 + 0.2)) * ToNum(Add(Call(k_7230, V.Undef, y_7254), ((V)(0.06)))))))));
}, 1, "", true)), Arr(((V)(FdLibm.Cos((a_7229 + 0.2)))), ((V)(0D)), ((V)(FdLibm.Sin((a_7229 + 0.2))))), ((V)(0.2)));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis7263, int _argc7256, V i_7262, V _a7259, V _a7260, V _a7261, V[] _rest7257) => {
double a_7264 = 0;
double aa_7265 = 0;
a_7264 = ((((-PI_22) / 2D) + ((ToNum(i_7262) - 2D) * 0.35)) + (((cz_7220 > 0D) ? PI_22 : 0D) * 0D));
aa_7265 = (FdLibm.Atan2(cz_7220, cx_7219) + ((ToNum(i_7262) - 2D) * 0.45));
InvokeC(FD_7217, "line", ref _ic[1677], Arr(Arr(((V)((cx_7219 + (FdLibm.Cos(aa_7265) * 4.2)))), ((V)(26.5)), ((V)((cz_7220 + (FdLibm.Sin(aa_7265) * 4.2))))), Arr(((V)((cx_7219 + (FdLibm.Cos(aa_7265) * 3.4)))), ((V)(23D)), ((V)((cz_7220 + (FdLibm.Sin(aa_7265) * 3.4)))))), Arr(((V)(FdLibm.Cos(aa_7265))), ((V)(0D)), ((V)(FdLibm.Sin(aa_7265)))), ((V)(0.5)), ((V)(1D)));
return default;
}, 1, "", true));
Call(on_7050, V.Undef, S_7213, Arr(FD_7217, FH_7218));
return default;
}, 1, "", true));
top_7054 = InvokeC(B_7052, "find", ref _ic[1691], Fn((V _arrowThis7281, int _argc7274, V b_7280, V _a7277, V _a7278, V _a7279, V[] _rest7275) => {
return (((SEqS(GetC(GetC(b_7280, "S", ref _ic[1686]), "mat", ref _ic[1687]), "cer") && (System.Math.Abs((ToNum(GetIdx(GetC(b_7280, "L", ref _ic[1688]), 3D)) - 40.8)) < 0.8)) && ((ToNum(GetIdx(GetC(b_7280, "L", ref _ic[1689]), 1D)) - ToNum(GetIdx(GetC(b_7280, "L", ref _ic[1690]), 0D))) > 100D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(top_7054)) {
V GW_7282 = default;
V GR_7283 = default;
GW_7282 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.55))).V);
GR_7283 = Call(dec_24, V.Undef, ((V)("#d9a84a")), NewObj(1).Put("op", ((V)(0.45))).V);
InvokeC(Call(caps_50, V.Undef, GetC(top_7054, "S", ref _ic[1700]), ((V)(2D))), "forEach", ref _ic[1701], Fn((V _arrowThis7291, int _argc7284, V F_7290, V _a7287, V _a7288, V _a7289, V[] _rest7285) => {
V G_7292 = default;
G_7292 = Call(fr2_39, V.Undef, F_7290);
InvokeC(GW_7282, "line", ref _ic[1695], Arr(InvokeC(G_7292, "at", ref _ic[1692], ((V)((-40D))), ((V)((-14D)))), InvokeC(G_7292, "at", ref _ic[1693], ((V)((-22D))), ((V)((-20D))))), GetC(G_7292, "n", ref _ic[1694]), ((V)(1.2)), ((V)(1D)));
InvokeC(GW_7282, "line", ref _ic[1699], Arr(InvokeC(G_7292, "at", ref _ic[1696], ((V)(26D)), ((V)(16D))), InvokeC(G_7292, "at", ref _ic[1697], ((V)(40D)), ((V)(10D)))), GetC(G_7292, "n", ref _ic[1698]), ((V)(0.8)), ((V)(1D)));
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, GetC(top_7054, "S", ref _ic[1708]), ((V)(1D))), "forEach", ref _ic[1709], Fn((V _arrowThis7300, int _argc7293, V F_7299, V _a7296, V _a7297, V _a7298, V[] _rest7294) => {
if ((System.Math.Abs(ToNum(GetIdx(GetC(F_7299, "n", ref _ic[1702]), 1D))) < 0.3)) {
InvokeC(GR_7283, "line", ref _ic[1707], InvokeC(Arr(GetIdx(GetC(F_7299, "q", ref _ic[1703]), 0D), GetIdx(GetC(F_7299, "q", ref _ic[1704]), 1D)), "map", ref _ic[1705], FnTup((V _arrowThis7308, int _argc7301, V p_7307, V _a7304, V _a7305, V _a7306, V[] _rest7302) => {
return CallT(add_30, V.Undef, p_7307, Arr(((V)(0D)), ((V)(0.4)), ((V)(0D))));
}, 1, "", true)), GetC(F_7299, "n", ref _ic[1706]), ((V)(0.25)));
}
return default;
}, 1, "", true));
Call(on_7050, V.Undef, GetC(top_7054, "S", ref _ic[1710]), Arr(GW_7282, GR_7283));
}
InvokeC(InvokeC(o_7047, "filter", ref _ic[1716], Fn((V _arrowThis7339, int _argc7332, V S_7338, V _a7335, V _a7336, V _a7337, V[] _rest7333) => {
return ((((S_7338 is var _t7340 && !Truthy(_t7340) ? _t7340 : GetC(S_7338, "pts", ref _ic[1712])) is var _t7341 && !Truthy(_t7341) ? _t7341 : (!GetC(S_7338, "op", ref _ic[1713]).IsNullish ? V.True : V.False)) is var _t7342 && !Truthy(_t7342) ? _t7342 : (LtN(GetC(S_7338, "op", ref _ic[1714]), 0.6) ? V.True : V.False)) is var _t7343 && !Truthy(_t7343) ? _t7343 : (SEqS(GetC(S_7338, "mat", ref _ic[1715]), "cer") ? V.True : V.False));
}, 1, "", true)), "forEach", ref _ic[1717], Fn((V _arrowThis7316, int _argc7309, V S_7315, V _a7312, V _a7313, V _a7314, V[] _rest7310) => {
Tup L_7317 = default;
double cx_7318 = 0;
double cz_7319 = 0;
double r_7320 = 0;
V FC_7321 = default;
V FD_7322 = default;
L_7317 = CallT(bbS_38, V.Undef, S_7315);
cx_7318 = (ToNum(Add(L_7317.Get(0), L_7317.Get(1))) / 2D);
cz_7319 = (ToNum(Add(L_7317.Get(4), L_7317.Get(5))) / 2D);
r_7320 = ((ToNum(L_7317.Get(1)) - ToNum(L_7317.Get(0))) / 2D);
if (((r_7320 > 7D) || ((ToNum(L_7317.Get(3)) - ToNum(L_7317.Get(2))) < 3D))) {
return default;
}
FC_7321 = Call(dec_24, V.Undef, ((V)("#ffffff")), NewObj(1).Put("op", ((V)(0.6))).V);
FD_7322 = Call(dec_24, V.Undef, ((V)("#9ab8c8")), NewObj(1).Put("op", ((V)(0.45))).V);
Call(rep_29, V.Undef, ((V)(10D)), Fn((V _arrowThis7330, int _argc7323, V i_7329, V _a7326, V _a7327, V _a7328, V[] _rest7324) => {
double a_7331 = 0;
a_7331 = (((ToNum(i_7329) / 10D) * 2D) * PI_22);
InvokeC((NumTruthy((ToNum(i_7329) % 2D)) ? FD_7322 : FC_7321), "line", ref _ic[1711], Arr(Arr(((V)((cx_7318 + (FdLibm.Cos(a_7331) * ((r_7320 * 0.92) + 0.05))))), Add(L_7317.Get(2), ((V)(0.6))), ((V)((cz_7319 + (FdLibm.Sin(a_7331) * ((r_7320 * 0.92) + 0.05)))))), Arr(((V)((cx_7318 + (FdLibm.Cos(a_7331) * ((r_7320 * 0.98) + 0.05))))), Add(L_7317.Get(2), ((V)(((ToNum(L_7317.Get(3)) - ToNum(L_7317.Get(2))) * 0.55)))), ((V)((cz_7319 + (FdLibm.Sin(a_7331) * ((r_7320 * 0.98) + 0.05))))))), Arr(((V)(FdLibm.Cos(a_7331))), ((V)(0D)), ((V)(FdLibm.Sin(a_7331)))), ((V)(0.28)));
return default;
}, 1, "", true));
Call(ringD_99, V.Undef, FC_7321, ((V)(cx_7318)), ((V)(cz_7319)), ((V)((r_7320 * 0.96))), ((V)((ToNum(L_7317.Get(3)) - 0.2))), ((V)(0.3)), ((V)(20D)));
Call(on_7050, V.Undef, S_7315, Arr(FD_7322, FC_7321));
return default;
}, 1, "", true));
InvokeC(InvokeC(o_7047, "filter", ref _ic[1720], Fn((V _arrowThis7361, int _argc7354, V S_7360, V _a7357, V _a7358, V _a7359, V[] _rest7355) => {
return ((S_7360 is var _t7362 && !Truthy(_t7362) ? _t7362 : GetC(S_7360, "pts", ref _ic[1718])) is var _t7363 && !Truthy(_t7363) ? _t7363 : (SEqS(GetC(S_7360, "col", ref _ic[1719]), "#b8692a") ? V.True : V.False));
}, 1, "", true)), "forEach", ref _ic[1721], Fn((V _arrowThis7351, int _argc7344, V S_7350, V _a7347, V _a7348, V _a7349, V[] _rest7345) => {
Tup L_7352 = default;
V WS_7353 = default;
L_7352 = CallT(bbS_38, V.Undef, S_7350);
WS_7353 = Call(dec_24, V.Undef, ((V)("#e8a660")), NewObj(1).Put("op", ((V)(0.8))).V);
Call(spot_25, V.Undef, WS_7353, Arr(((V)(((ToNum(Add(L_7352.Get(0), L_7352.Get(1))) / 2D) - 0.5))), Add(L_7352.Get(3), ((V)(0.05))), ((V)(((ToNum(Add(L_7352.Get(4), L_7352.Get(5))) / 2D) - 0.4)))), Y3_37, ((V)(((ToNum(L_7352.Get(1)) - ToNum(L_7352.Get(0))) * 0.3))), ((V)(((ToNum(L_7352.Get(5)) - ToNum(L_7352.Get(4))) * 0.22))), ((V)(0D)), ((V)(10D)));
Call(on_7050, V.Undef, S_7350, Arr(WS_7353));
return default;
}, 1, "", true));
bk_7055 = InvokeC(InvokeC(InvokeC(o_7047, "filter", ref _ic[1734], Fn((V _arrowThis7390, int _argc7383, V S_7389, V _a7386, V _a7387, V _a7388, V[] _rest7384) => {
return (((S_7389 is var _t7391 && !Truthy(_t7391) ? _t7391 : GetC(S_7389, "pts", ref _ic[1730])) is var _t7392 && !Truthy(_t7392) ? _t7392 : GetC(GetC(S_7389, "pts", ref _ic[1731]), "length", ref _ic[1732])) is var _t7393 && !Truthy(_t7393) ? _t7393 : (!SEqN(GetC(S_7389, "cv", ref _ic[1733]), 0D) ? V.True : V.False));
}, 1, "", true)), "map", ref _ic[1735], Fn((V _arrowThis7382, int _argc7375, V S_7381, V _a7378, V _a7379, V _a7380, V[] _rest7376) => {
return NewObj(2).Put("S", S_7381).Put("L", Call(bbS_38, V.Undef, S_7381)).V;
}, 1, "", true)), "find", ref _ic[1736], Fn((V _arrowThis7371, int _argc7364, V b_7370, V _a7367, V _a7368, V _a7369, V[] _rest7365) => {
return (((InvokeC(NewRegExp(RX1, "^#[6-8]", ""), "test", ref _ic[1724], GetC(GetC(b_7370, "S", ref _ic[1722]), "col", ref _ic[1723])) is var _t7372 && !Truthy(_t7372) ? _t7372 : (((ToNum(GetIdx(GetC(b_7370, "L", ref _ic[1725]), 3D)) - ToNum(GetIdx(GetC(b_7370, "L", ref _ic[1726]), 2D))) < 5D) ? V.True : V.False)) is var _t7373 && !Truthy(_t7373) ? _t7373 : (((ToNum(GetIdx(GetC(b_7370, "L", ref _ic[1727]), 1D)) - ToNum(GetIdx(GetC(b_7370, "L", ref _ic[1728]), 0D))) > 14D) ? V.True : V.False)) is var _t7374 && !Truthy(_t7374) ? _t7374 : (GtN(GetIdx(GetC(b_7370, "L", ref _ic[1729]), 2D), 40D) ? V.True : V.False));
}, 1, "", true));
if (Truthy(bk_7055)) {
V GT_7394 = default;
GT_7394 = Call(dec_24, V.Undef, ((V)("#f0c24a")), NewObj(1).Put("shine", ((V)(1D))).V);
InvokeC(Call(caps_50, V.Undef, GetC(bk_7055, "S", ref _ic[1757]), ((V)(2D))), "forEach", ref _ic[1758], Fn((V _arrowThis7402, int _argc7395, V F_7401, V _a7398, V _a7399, V _a7400, V[] _rest7396) => {
V G_7403 = default;
G_7403 = Call(fr2_39, V.Undef, F_7401);
InvokeC(GT_7394, "line", ref _ic[1740], Arr(InvokeC(G_7403, "at", ref _ic[1737], ((V)((-5D))), ((V)(3D))), InvokeC(G_7403, "at", ref _ic[1738], ((V)(5D)), ((V)(3D)))), GetC(G_7403, "n", ref _ic[1739]), ((V)(0.6)));
InvokeC(GT_7394, "line", ref _ic[1744], Arr(InvokeC(G_7403, "at", ref _ic[1741], ((V)((-4D))), ((V)(1.6))), InvokeC(G_7403, "at", ref _ic[1742], ((V)(4D)), ((V)(1.6)))), GetC(G_7403, "n", ref _ic[1743]), ((V)(0.3)));
Call(spot_25, V.Undef, GT_7394, InvokeC(G_7403, "at", ref _ic[1745], ((V)(0D)), ((V)((-1.2)))), GetC(G_7403, "n", ref _ic[1746]), ((V)(1.6)), ((V)(1.6)), ((V)(0D)), ((V)(10D)));
InvokeC(GT_7394, "line", ref _ic[1756], InvokeC(InvokeC(Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis7411, int _argc7404, V i_7410, V _a7407, V _a7408, V _a7409, V[] _rest7405) => {
return InvokeC(G_7403, "at", ref _ic[1752], ((V)(((-6.5) + (ToNum(i_7410) * 0D)))), ((V)(0D)));
}, 1, "", true)), "slice", ref _ic[1753], ((V)(0D)), ((V)(0D))), "concat", ref _ic[1754], Arr(InvokeC(G_7403, "at", ref _ic[1747], ((V)((-6.6))), ((V)((-5D)))), InvokeC(G_7403, "at", ref _ic[1748], ((V)(6.6)), ((V)((-5D)))), InvokeC(G_7403, "at", ref _ic[1749], ((V)(6.6)), ((V)(5.4))), InvokeC(G_7403, "at", ref _ic[1750], ((V)((-6.6))), ((V)(5.4))), InvokeC(G_7403, "at", ref _ic[1751], ((V)((-6.6))), ((V)((-5D)))))), GetC(G_7403, "n", ref _ic[1755]), ((V)(0.25)));
return default;
}, 1, "", true));
Call(on_7050, V.Undef, GetC(bk_7055, "S", ref _ic[1759]), Arr(GT_7394));
}
return default;
}, 2, "", true)));
Set(RD_8, "SET25", NewObj(26).Put("LIV-033", NewObj(2).Put("spec", ((V)("pouf25"))).Put("note", ((V)("A round floor pouf that squishes when you sit on it, with a piped welt round the middle, a gathered button on top and a little pull loop. Each colour has its own fabric: chunky cable knit, macram\u00e9 cord with knots and fringe, soft velvet, stitched leather panels or nubby boucl\u00e9."))).V).Put("LIV-111", NewObj(2).Put("spec", ((V)("lux25"))).Put("note", ((V)("A gilded rococo coffee table: an oval white marble top with polished glints over a gold-leaf apron carved with C-scrolls and bead rows, on fluted cabriole legs. A cut-crystal whisky decanter and tumblers on a gold tray, roses, and a leather book with a gilt title."))).V).Put("LIV-107", NewObj(2).Put("spec", ((V)("chester25V2"))).Put("note", ((V)("A deep-buttoned chesterfield in emerald crushed velvet with a soft nap, self piping on the seats and scroll fronts, on ringed walnut bun feet. Two mustard velvet pillows with piping and corner tassels, a chunky oatmeal knit throw over one arm and a paperback left open on the other."))).V).Put("LIV-108", NewObj(2).Put("spec", ((V)("chester25L2"))).Put("note", ((V)("A deep-buttoned chesterfield in pebbled cognac leather, rubbed to a warm patina on the seat fronts and scroll tops, with soft creases where you sit. Dark welts with cream saddle stitching, brass nailheads, turned walnut bun feet, tartan pillows, a red tartan wool throw over one arm and a gilt-banded leather book with reading glasses on the other."))).V).Put("LIV-109", NewObj(2).Put("spec", ((V)("chester25B2"))).Put("note", ((V)("An ivory channel-tufted sofa in nubby boucl\u00e9 on a Calacatta marble plinth with grey and gold veins and a brushed brass band. Mustard velvet pillows, a fluffy sheepskin over one arm and a travertine tray with a lit candle and matches on the other."))).V).Put("LIV-062", NewObj(2).Put("spec", ((V)("alab25b"))).Put("note", ((V)("A totem of six alabaster stones with amber and white veins running round them, cloudy inclusions, hairline cracks and a warm glow from inside, on grooved bronze spacers over a patinated, hand-chiselled bronze base, with a cord and inline dimmer."))).V).Put("LIV-016", NewObj(2).Put("spec", ((V)("spool25"))).Put("note", ((V)("An old cable spool coffee table: layered plywood with rust round the bolts, splinters and stencilled letters, black cable still wound round the drum. A succulent in a tomato tin, a folded newspaper, a stack of wooden coasters and a mug on top."))).V).Put("LIV-002", NewObj(1).Put("spec", ((V)("torch25"))).V).Put("LIV-066", NewObj(2).Put("spec", ((V)("cloudPit25"))).Put("note", ((V)("A curved pit sofa of five puffy boucl\u00e9 modules on oak plinths, each seat with a piped welt, nubby loops all over, a chunky-knit mustard throw over the middle back cushion, a rust cable-knit pillow with pompoms and a fluffy faux-fur pillow."))).V).Put("LIV-013", NewObj(2).Put("spec", ((V)("box25"))).Put("note", ((V)("An old moving box turned footrest: corrugated cardboard held shut with silver duct tape, THIS SIDE UP arrows, a red FRAGILE stamp, a shipping label with a barcode, a crushed corner taped back up, a coffee ring and a water-stained bottom. A folded fleece blanket and the TV remote sit on top."))).V).Put("LIV-050", NewObj(2).Put("spec", ((V)("papasan25"))).Put("note", ((V)("A papasan on a black and brass swivel base: a woven rattan bowl with wrapped rim, a deep velvet cushion with pleats running into buttons, a welt round the edge and a piped velvet back pillow. A gold tassel hangs off the rim."))).V).Put("LIV-054", NewObj(2).Put("spec", ((V)("cattree25"))).Put("note", ((V)("A pet climbing tree of real birch logs with white bark and black marks on a felt base: a sisal-wrapped scratching post, a felt cave with a round door, felt beds with paw prints on the platforms, felt leaves on the logs and a red felt ball on a cord."))).V).Put("LIV-010", NewObj(2).Put("spec", ((V)("fold25"))).Put("note", ((V)("A grey metal folding chair that doesn\u2019t match anything: a scratched pine seat with a carved heart and a water ring, a back slat painted teal and chipped down to the wood with a star sticker, rusty spots on the legs, rubber feet (one is missing) and a red gingham pillow tied on with bows."))).V).Put("LIV-030", NewObj(2).Put("spec", ((V)("wing25"))).Put("note", ((V)("A mid-century wingback in mustard wool tweed flecked with rust, cream and olive, with button-tufted back, self piping on every edge and tapered walnut legs with brass tips. A rust knit throw hangs over one arm."))).V).Put("LIV-006", NewObj(2).Put("spec", ((V)("plaid25"))).Put("note", ((V)("A lumpy thrift-store two-seater in faded brown tartan with green bands and mustard lines, pilled all over. Saggy seats with dents and creases, a spring poking out of one cushion, a duct-tape X, a coffee ring, a corduroy patch sewn on the back, a threadbare arm, one odd wooden leg and a granny-square pillow."))).V).Put("LIV-026", NewObj(2).Put("spec", ((V)("scandi25"))).Put("note", ((V)("A clean Scandinavian three-seater in heathered grey woven fabric with piped welts, button-tufted back cushions and tapered oak legs on an oak rail. A mustard rib-knit pillow, a white pillow with a black zigzag print and an oatmeal waffle-knit throw over one arm."))).V).Put("LIV-046", NewObj(2).Put("spec", ((V)("cognac25"))).Put("note", ((V)("An L-shaped sectional in full-grain cognac leather with a chaise, rubbed to a warm patina on the seats and arms, soft creases, dark welts with cream saddle stitching. A cream boucl\u00e9 pillow, a charcoal herringbone wool pillow and a striped grey wool blanket folded across the chaise."))).V).Put("LIV-082", NewObj(1).Put("spec", ((V)("bio25"))).V).Put("LIV-100", NewObj(1).Put("spec", ((V)("terra25x"))).V).Put("LIV-088", NewObj(1).Put("spec", ((V)("chrono25x"))).V).Put("LIV-099", NewObj(1).Put("spec", ((V)("lev25x"))).V).Put("LIV-068", NewObj(1).Put("spec", ((V)("ikebana25x"))).V).Put("LIV-070", NewObj(2).Put("spec", ((V)("shear25"))).Put("note", ((V)("A low lounge chair in sculpted walnut with flowing grain, little knots and fine edge grain on every piece, holding fluffy cream shearling cushions. Two cognac leather straps run over the back with brass buckles."))).V).Put("LIV-086", NewObj(3).Put("spec", ((V)("lev25"))).Put("live", ((V)("Levitating"))).Put("note", ((V)("A cloud-soft cashmere sofa in fine rib-knit with cable-knit back cushions, floating above a black-glass magnetic pad. The smart-gel seats glow with warm heat nodes and a touch dial sets the warmth; a caramel cashmere throw with fringe drapes over one arm. Magnetic rings rise under it and warm air shimmers over the seats."))).V).Put("LIV-110", NewObj(2).Put("spec", ((V)("chester25"))).Put("note", ((V)("A grand four-seat chesterfield in crushed royal velvet with deep tufting, gold piping and gold nailheads, on a gold-leaf apron with bullion fringe and gilded bun feet. A carved gilt shell crest with acanthus scrolls crowns the back; gold damask pillows and an emerald bolster embroidered with a crown and gold tassels."))).V).Put("LIV-090", NewObj(3).Put("spec", ((V)("throne25"))).Put("live", ((V)("Floating"))).Put("note", ((V)("A floating lounge throne with a gloss carbon-fibre twill shell, quilted perforated leather seat and back with stitched welts, cyan LED loops on the scrolls and wings, speakers in the wings and a glowing crest on the back. Two gyro rings orbit it over a black-glass magnetic pad."))).V).V);
edit24_114 = GetC(RD_8, "edit", ref _ic[1760]);
Set(RD_8, "edit", Fn((V _arrowThis7419, int _argc7412, V rows_7418, V _a7415, V _a7416, V _a7417, V[] _rest7413) => {
return InvokeC(Call(edit24_114, V.Undef, rows_7418), "map", ref _ic[1765], Fn((V _arrowThis7427, int _argc7420, V r_7426, V _a7423, V _a7424, V _a7425, V[] _rest7421) => {
return (Truthy(GetK(GetC(RD_8, "SET25", ref _ic[1763]), GetC(r_7426, "id", ref _ic[1764]))) ? Object_assign(NewObj(0).V, r_7426, GetK(GetC(RD_8, "SET25", ref _ic[1761]), GetC(r_7426, "id", ref _ic[1762]))) : r_7426);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H25", NewObj(12).Put("fr2", fr2_39).Put("clip", clip_42).Put("hatch", hatch_45).Put("wavy", wavy_46).Put("outline", outline_47).Put("dots", dots_48).Put("ringL", ringL_49).Put("caps", caps_50).Put("sides", sides_51).Put("padFx", padFx_53).Put("gyro", gyro_63).Put("bbS", bbS_38).V);
Set(RD_8, "PLUS25", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
