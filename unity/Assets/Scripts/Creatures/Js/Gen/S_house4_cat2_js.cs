// house4-cat2.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house4_cat2_js
    {


        static readonly IC[] _ic = new IC[292];
        public static void Run()
        {
Call(Named(boot_106 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V X_8 = default;
V K_9 = default;
V solid_10 = default;
V box_11 = default;
V cyl_12 = default;
V ball_13 = default;
V slab_14 = default;
V slabX_15 = default;
V arcW_16 = default;
V disc_17 = default;
V pillowY_18 = default;
V pillowZ_19 = default;
V mix_20 = default;
V shade_21 = default;
V prism_22 = default;
V prismZ_23 = default;
V NE_24 = default;
V GOLD_25 = default;
V CH_26 = default;
V CR_27 = default;
V WH_28 = default;
V DK_29 = default;
V TIN_30 = default;
V OLD_31 = default;
V OLD2_32 = default;
V INK_33 = default;
V LEAF_34 = default;
V LEAF2_35 = default;
V RB6_36 = default;
V MT_37 = default;
V FR_38 = default;
V polyY_39 = default;
V starP_40 = default;
V rotS_41 = default;
V lg_42 = default;
V jewel_43 = default;
V spr_44 = default;
V drips_45 = default;
V scr_46 = default;
V pot_47 = default;
V cone_48 = default;
V fish_49 = default;
V RUGD_50 = default;
V rugB_51 = default;
double SD_52 = 0;
V sH_53 = default;
V seatXs_54 = default;
V sty_55 = default;
V glue_56 = default;
V seg_57 = default;
V corner_58 = default;
V sit_59 = default;
V sect_60 = default;
V lsofa_61 = default;
V usofa_62 = default;
V longSofa_63 = default;
V modEnd_64 = default;
V modMid_65 = default;
V modCorner_66 = default;
V pit_67 = default;
V beanpile_68 = default;
V chaise_69 = default;
V tvGlow_70 = default;
V tvstand_71 = default;
V miniTV_72 = default;
V wallTV_73 = default;
V projector_74 = default;
V SPB_75 = default;
V RING_76 = default;
V spk_77 = default;
V spkTower_78 = default;
V spkWall_79 = default;
V sub_80 = default;
V smokeSpk_81 = default;
V partyBox_82 = default;
V tableLamp_83 = default;
V sconce_84 = default;
V lantern_85 = default;
V neonSign_86 = default;
V mushLamp_87 = default;
V leafB_88 = default;
V cactus_89 = default;
V monstera_90 = default;
V sunflower_91 = default;
V bonsai_92 = default;
V flowerPot_93 = default;
V pottedPalm_94 = default;
V succulent_95 = default;
V tankSmall_96 = default;
V aquaBig_97 = default;
V aquaCol_98 = default;
V pinball_99 = default;
V claw_100 = default;
V racer_101 = default;
V consoleSet_102 = default;
V handheld_103 = default;
if (_self1.IsNullish) _self1 = GlobalV;
X_8 = GetC(G("window"), "House3D", ref _ic[0]);
if (!(Truthy(((X_8 is var _t104 && !Truthy(_t104) ? _t104 : GetC(X_8, "ITEMS", ref _ic[1])) is var _t105 && !Truthy(_t105) ? _t105 : GetC(X_8, "ARCH", ref _ic[2]))))) {
Call(G("setTimeout"), V.Undef, boot_106.v, ((V)(20D)));
return default;
}
if (Truthy(GetC(X_8, "A2", ref _ic[3]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic[4]);
{ V _t107 = K_9;
if (_t107.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t107));
{ V _t108 = Get(_t107, "solid");
solid_10 = _t108; }
{ V _t109 = Get(_t107, "box");
box_11 = _t109; }
{ V _t110 = Get(_t107, "cyl");
cyl_12 = _t110; }
{ V _t111 = Get(_t107, "ball");
ball_13 = _t111; }
{ V _t112 = Get(_t107, "slab");
slab_14 = _t112; }
{ V _t113 = Get(_t107, "slabX");
slabX_15 = _t113; }
{ V _t114 = Get(_t107, "arcW");
arcW_16 = _t114; }
{ V _t115 = Get(_t107, "disc");
disc_17 = _t115; }
{ V _t116 = Get(_t107, "pillowY");
pillowY_18 = _t116; }
{ V _t117 = Get(_t107, "pillowZ");
pillowZ_19 = _t117; }
{ V _t118 = Get(_t107, "mix");
mix_20 = _t118; }
{ V _t119 = Get(_t107, "shade");
shade_21 = _t119; }
{ V _t120 = Get(_t107, "prism");
prism_22 = _t120; }
{ V _t121 = Get(_t107, "prismZ");
prismZ_23 = _t121; } }
NE_24 = GetC(K_9, "NEON", ref _ic[5]);
GOLD_25 = ((V)("#e2b14a"));
CH_26 = ((V)("#d5dde2"));
CR_27 = ((V)("#fffaf1"));
WH_28 = ((V)("#ffffff"));
DK_29 = ((V)("#36373c"));
TIN_30 = ((V)("#a9b0b4"));
OLD_31 = ((V)("#9b7f62"));
OLD2_32 = ((V)("#a88660"));
INK_33 = ((V)("#2b2f3a"));
LEAF_34 = ((V)("#5fa556"));
LEAF2_35 = ((V)("#7cbd62"));
RB6_36 = Arr(((V)("#e2554a")), ((V)("#ffa940")), ((V)("#ffd23f")), ((V)("#7fc66a")), ((V)("#5cc8f0")), ((V)("#8f7bff")));
MT_37 = NewObj(6).Put("junk", TIN_30).Put("cot", ((V)("#c9b48e"))).Put("retro", CH_26).Put("mod", DK_29).Put("candy", ((V)("#fff1a0"))).Put("royal", GOLD_25).V;
FR_38 = Fn((V _arrowThis130, int _argc122, V k_128, V P_129, V _a126, V _a127, V[] _rest123) => {
return (SEqS(k_128, "junk") ? OLD_31 : (SEqS(k_128, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_128, "candy") ? GetC(P_129, "b", ref _ic[6]) : (SEqS(k_128, "retro") ? CR_27 : GetC(P_129, "w", ref _ic[7])))));
}, 2, "", true);
polyY_39 = Fn((V _arrowThis143, int _argc131, V pts_137, V y_138, V h_139, V col_140, V[] _rest132) => {
V o_142 = default;
{ V _t141 = (_argc131 > 4 ? _rest132[0] : V.Undef); if (_t141.IsUndef) _t141 = NewObj(0).V;
o_142 = _t141; }
return Call(solid_10, V.Undef, Object_assign(NewObj(7).Put("ax", ((V)("y"))).Put("sh", ((V)("poly"))).Put("c", Arr(((V)(0D)), ((V)(0D)))).Put("pts", pts_137).Put("rings", Arr(Arr(y_138, ((V)(0D))), Arr(Add(y_138, h_139), ((V)(0D))))).Put("col", col_140).Put("cv", ((V)(0D))).V, o_142));
}, 5, "", true);
starP_40 = Fn((V _arrowThis157, int _argc144, V n_150, V R_151, V r_152, V _a149, V[] _rest145) => {
V rz_154 = default;
V a0_156 = default;
{ V _t153 = _a149; if (_t153.IsUndef) _t153 = ((V)(1D));
rz_154 = _t153; }
{ V _t155 = (_argc144 > 4 ? _rest145[0] : V.Undef); if (_t155.IsUndef) _t155 = ((V)(((-System.Math.PI) / 2D)));
a0_156 = _t155; }
return Array_from(NewObj(1).Put("length", ((V)((ToNum(n_150) * 2D)))).V, FnTup((V _arrowThis166, int _argc158, V __164, V i_165, V _a162, V _a163, V[] _rest159) => {
V a_167 = default;
V q_168 = default;
a_167 = Add(a0_156, ((V)(((ToNum(i_165) * System.Math.PI) / ToNum(n_150)))));
q_168 = (NumTruthy((ToNum(i_165) % 2D)) ? r_152 : R_151);
return new Tup(((V)((ToNum(q_168) * FdLibm.Cos(ToNum(a_167))))), ((V)(((ToNum(q_168) * FdLibm.Sin(ToNum(a_167))) * ToNum(rz_154)))));
return default;
}, 2, "", true));
}, 5, "", true);
rotS_41 = Fn((V _arrowThis181, int _argc169, V list_175, V deg_176, V _a173, V _a174, V[] _rest170) => {
double t_182 = 0;
double c_183 = 0;
double s_184 = 0;
V P_185 = default;
V N_186 = default;
V dx_178 = default;
V dz_180 = default;
{ V _t177 = _a173; if (_t177.IsUndef) _t177 = ((V)(0D));
dx_178 = _t177; }
{ V _t179 = _a174; if (_t179.IsUndef) _t179 = ((V)(0D));
dz_180 = _t179; }
t_182 = ((ToNum(deg_176) * System.Math.PI) / 180D);
c_183 = FdLibm.Cos(t_182);
s_184 = FdLibm.Sin(t_182);
P_185 = FnTup((V _arrowThis194, int _argc187, V p_193, V _a190, V _a191, V _a192, V[] _rest188) => {
return new Tup(Add(((V)(((ToNum(GetIdx(p_193, 0D)) * c_183) + (ToNum(GetIdx(p_193, 2D)) * s_184)))), dx_178), GetIdx(p_193, 1D), Add(((V)((((-ToNum(GetIdx(p_193, 0D))) * s_184) + (ToNum(GetIdx(p_193, 2D)) * c_183)))), dz_180));
}, 1, "", true);
N_186 = FnTup((V _arrowThis202, int _argc195, V n_201, V _a198, V _a199, V _a200, V[] _rest196) => {
return new Tup(((V)(((ToNum(GetIdx(n_201, 0D)) * c_183) + (ToNum(GetIdx(n_201, 2D)) * s_184)))), GetIdx(n_201, 1D), ((V)((((-ToNum(GetIdx(n_201, 0D))) * s_184) + (ToNum(GetIdx(n_201, 2D)) * c_183)))));
}, 1, "", true);
InvokeC(list_175, "forEach", ref _ic[15], Fn((V _arrowThis210, int _argc203, V S_209, V _a206, V _a207, V _a208, V[] _rest204) => {
Set(S_209, "pts", InvokeC(GetC(S_209, "pts", ref _ic[8]), "map", ref _ic[9], P_185));
InvokeC(GetC(S_209, "faces", ref _ic[13]), "forEach", ref _ic[14], Fn((V _arrowThis218, int _argc211, V F_217, V _a214, V _a215, V _a216, V[] _rest212) => {
Set(F_217, "q", InvokeC(GetC(F_217, "q", ref _ic[10]), "map", ref _ic[11], P_185));
Set(F_217, "n", Call(N_186, V.Undef, GetC(F_217, "n", ref _ic[12])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
return list_175;
return default;
}, 4, "", true);
lg_42 = Fn((V _arrowThis232, int _argc219, V k_225, V P_226, V x_227, V z_228, V[] _rest220) => {
V h_229 = default;
V r_231 = default;
h_229 = (_argc219 > 4 ? _rest220[0] : V.Undef);
{ V _t230 = (_argc219 > 5 ? _rest220[1] : V.Undef); if (_t230.IsUndef) _t230 = ((V)(3.5));
r_231 = _t230; }
return InvokeC(Arr(Arr(((V)((-ToNum(x_227)))), ((V)((-ToNum(z_228))))), Arr(x_227, ((V)((-ToNum(z_228))))), Arr(((V)((-ToNum(x_227)))), z_228), Arr(x_227, z_228)), "map", ref _ic[17], Fn((V _arrowThis245, int _argc233, V _a235, V i_239, V _a237, V _a238, V[] _rest234) => {
V a_242 = default;
V b_244 = default;
{ V _t240 = ListOf(_a235);
{ V _t241 = GetIdx(_t240, 0D);
a_242 = _t241; }
{ V _t243 = GetIdx(_t240, 1D);
b_244 = _t243; }
}
return (SEqS(k_225, "junk") ? Call(box_11, V.Undef, a_242, ((V)(0D)), b_244, ((V)((ToNum(r_231) * 2.2))), h_229, ((V)((ToNum(r_231) * 2.2))), OLD_31, NewObj(1).Put("r", ((V)(1D))).V) : (SEqS(k_225, "retro") ? Call(cyl_12, V.Undef, a_242, ((V)(0D)), b_244, ((V)((ToNum(r_231) * 0.7))), h_229, CH_26, NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(h_229, ((V)(0D)), ((V)(1D))))).V) : (SEqS(k_225, "mod") ? Call(cyl_12, V.Undef, a_242, ((V)(0D)), b_244, ((V)((ToNum(r_231) * 0.5))), h_229, DK_29, NewObj(1).Put("n", ((V)(6D))).V) : (SEqS(k_225, "candy") ? Call(ball_13, V.Undef, a_242, ((V)(0D)), b_244, ((V)(Max(4D, (ToNum(r_231) * 1.2)))), GetIdx(NE_24, (ToNum(Add(i_239, ((V)(1D)))) % 6D)), NewObj(3).Put("sy", ((V)(Max(0.6, (ToNum(h_229) / (2D * Max(4D, (ToNum(r_231) * 1.2)))))))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V) : (SEqS(k_225, "royal") ? Call(cyl_12, V.Undef, a_242, ((V)(0D)), b_244, ((V)((ToNum(r_231) * 0.8))), h_229, GOLD_25, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(h_229, ((V)(0D)), ((V)(1.15))))).V) : Call(cyl_12, V.Undef, a_242, ((V)(0D)), b_244, r_231, h_229, GetC(P_226, "wD", ref _ic[16]), NewObj(1).Put("n", ((V)(10D))).V))))));
}, 2, "", true));
}, 6, "", true);
jewel_43 = Fn((V _arrowThis257, int _argc246, V x_252, V y_253, V z_254, V _a251, V[] _rest247) => {
V r_256 = default;
{ V _t255 = _a251; if (_t255.IsUndef) _t255 = ((V)(4D));
r_256 = _t255; }
return Call(ball_13, V.Undef, x_252, y_253, z_254, r_256, GOLD_25);
}, 4, "", true);
spr_44 = Fn((V _arrowThis271, int _argc258, V x_264, V y_265, V z_266, V w_267, V[] _rest259) => {
V d_268 = default;
V n_270 = default;
d_268 = (_argc258 > 4 ? _rest259[0] : V.Undef);
{ V _t269 = (_argc258 > 5 ? _rest259[1] : V.Undef); if (_t269.IsUndef) _t269 = ((V)(8D));
n_270 = _t269; }
return Array_from(NewObj(1).Put("length", n_270).V, Fn((V _arrowThis280, int _argc272, V __278, V i_279, V _a276, V _a277, V[] _rest273) => {
return Call(ball_13, V.Undef, Add(x_264, ((V)((((((ToNum(i_279) * 37D) % 100D) / 100D) - 0.5) * ToNum(w_267))))), y_265, Add(z_266, ((V)((((((ToNum(i_279) * 61D) % 100D) / 100D) - 0.5) * ToNum(d_268))))), ((V)(2D)), GetIdx(NE_24, (ToNum(i_279) % 6D)), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.6))).V);
}, 2, "", true));
}, 6, "", true);
drips_45 = Fn((V _arrowThis294, int _argc281, V x_287, V y_288, V z_289, V w_290, V[] _rest282) => {
V col_291 = default;
V n_293 = default;
col_291 = (_argc281 > 4 ? _rest282[0] : V.Undef);
{ V _t292 = (_argc281 > 5 ? _rest282[1] : V.Undef); if (_t292.IsUndef) _t292 = ((V)(5D));
n_293 = _t292; }
return Array_from(NewObj(1).Put("length", n_293).V, Fn((V _arrowThis303, int _argc295, V __301, V i_302, V _a299, V _a300, V[] _rest296) => {
return Call(ball_13, V.Undef, ((V)(((ToNum(x_287) - (ToNum(w_290) / 2D)) + ((ToNum(w_290) * ToNum(Add(i_302, ((V)(0.5))))) / ToNum(n_293))))), ((V)(((ToNum(y_288) - 7D) - ((ToNum(i_302) % 2D) * 4D)))), z_289, ((V)(4D)), col_291, NewObj(3).Put("sy", ((V)(1.5))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V);
}, 2, "", true));
}, 6, "", true);
scr_46 = FnTup((V _arrowThis317, int _argc304, V x_310, V y_311, V z_312, V w_313, V[] _rest305) => {
double r_318 = 0;
V h_314 = default;
V on_315 = default;
V c1_316 = default;
h_314 = (_argc304 > 4 ? _rest305[0] : V.Undef);
on_315 = (_argc304 > 5 ? _rest305[1] : V.Undef);
c1_316 = (_argc304 > 6 ? _rest305[2] : V.Undef);
if (!(Truthy(on_315))) {
return new Tup(Call(box_11, V.Undef, x_310, y_311, z_312, w_313, h_314, ((V)(0.8)), ((V)("#2b3140")), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)((ToNum(x_310) - (ToNum(w_313) * 0.22)))), Add(y_311, ((V)((ToNum(h_314) * 0.64)))), Add(z_312, ((V)(0.5))), ((V)((ToNum(w_313) * 0.3))), ((V)((ToNum(h_314) * 0.1))), ((V)(0.3)), ((V)("#46516a")), NewObj(1).Put("r", ((V)(2D))).V));
}
r_318 = Min(ToNum(w_313), ToNum(h_314));
return Tup.Of(Arr(Call(box_11, V.Undef, x_310, y_311, z_312, w_313, h_314, ((V)(0.8)), ((V)("#a8e2ff")), NewObj(3).Put("r", ((V)(3D))).Put("emit", ((V)(1D))).Put("scr", ((V)(1D))).V), Call(box_11, V.Undef, x_310, y_311, Add(z_312, ((V)(0.5))), w_313, ((V)((ToNum(h_314) * 0.34))), ((V)(0.4)), ((V)("#8fd17a")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V), Call(disc_17, V.Undef, Add(x_310, ((V)((ToNum(w_313) * 0.3)))), Add(y_311, ((V)((ToNum(h_314) * 0.72)))), Add(z_312, ((V)(0.9))), ((V)((r_318 * 0.13))), ((V)(0.3)), ((V)("#ffe066")), NewObj(1).Put("emit", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)((ToNum(x_310) - (ToNum(w_313) * 0.1)))), Add(y_311, ((V)((ToNum(h_314) * 0.3)))), Add(z_312, ((V)(1.2))), ((V)((r_318 * 0.2))), ((V)(0.5)), (c1_316 is var _t319 && Truthy(_t319) ? _t319 : ((V)("#ffa940"))), NewObj(2).Put("emit", ((V)(1D))).Put("part", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)(((ToNum(x_310) - (ToNum(w_313) * 0.1)) - (r_318 * 0.07)))), Add(y_311, ((V)((ToNum(h_314) * 0.34)))), Add(z_312, ((V)(1.9))), ((V)((r_318 * 0.035))), ((V)(0.3)), INK_33, NewObj(1).Put("part", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)(((ToNum(x_310) - (ToNum(w_313) * 0.1)) + (r_318 * 0.07)))), Add(y_311, ((V)((ToNum(h_314) * 0.34)))), Add(z_312, ((V)(1.9))), ((V)((r_318 * 0.035))), ((V)(0.3)), INK_33, NewObj(1).Put("part", ((V)(1D))).V)));
return default;
}, 7, "", true);
pot_47 = Fn((V _arrowThis332, int _argc320, V k_326, V P_327, V r_328, V h_329, V[] _rest321) => {
V o_333 = default;
V y_331 = default;
{ V _t330 = (_argc320 > 4 ? _rest321[0] : V.Undef); if (_t330.IsUndef) _t330 = ((V)(0D));
y_331 = _t330; }
o_333 = Arr();
if (SEqS(k_326, "junk")) {
InvokeC(o_333, "push", ref _ic[18], Call(cyl_12, V.Undef, ((V)(0D)), y_331, ((V)(0D)), r_328, h_329, TIN_30, NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_12, V.Undef, ((V)(0D)), Add(y_331, ((V)((ToNum(h_329) * 0.3)))), ((V)(0D)), Add(r_328, ((V)(0.4))), ((V)((ToNum(h_329) * 0.35))), ((V)("#c9a85a")), NewObj(1).Put("n", ((V)(12D))).V));
} else {
if (SEqS(k_326, "cot")) {
InvokeC(o_333, "push", ref _ic[19], Call(cyl_12, V.Undef, ((V)(0D)), y_331, ((V)(0D)), ((V)((ToNum(r_328) * 0.8))), h_329, ((V)("#c97a4a")), NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(h_329, ((V)(0D)), ((V)(1D))))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)((ToNum(Add(y_331, h_329)) - 4D))), ((V)(0D)), Add(r_328, ((V)(1.5))), ((V)(5D)), ((V)("#d68a58")), NewObj(1).Put("n", ((V)(12D))).V));
} else {
if (SEqS(k_326, "retro")) {
InvokeC(o_333, "push", ref _ic[20], Call(cyl_12, V.Undef, ((V)(0D)), y_331, ((V)(0D)), r_328, h_329, CR_27, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(h_329, ((V)(0D)), ((V)(1D))))).V), Call(cyl_12, V.Undef, ((V)(0D)), Add(y_331, ((V)((ToNum(h_329) * 0.55)))), ((V)(0D)), ((V)((ToNum(r_328) * 0.95))), ((V)(4D)), ((V)("#e2554a")), NewObj(1).Put("n", ((V)(12D))).V));
} else {
if (SEqS(k_326, "mod")) {
InvokeC(o_333, "push", ref _ic[21], Call(cyl_12, V.Undef, ((V)(0D)), y_331, ((V)(0D)), r_328, h_329, ((V)("#d8d4cc")), NewObj(1).Put("n", ((V)(14D))).V));
} else {
if (SEqS(k_326, "candy")) {
InvokeC(o_333, "push", ref _ic[23], Call(cyl_12, V.Undef, ((V)(0D)), y_331, ((V)(0D)), ((V)((ToNum(r_328) * 0.82))), h_329, GetC(P_327, "a", ref _ic[22]), NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(h_329, ((V)(0D)), ((V)(1D))))).V));
{
double i_334 = 0;
i_334 = 0D;
while (true) {
if (!((i_334 < 6D))) break;
double a_336 = 0;
a_336 = (((i_334 / 6D) * System.Math.PI) * 2D);
InvokeC(o_333, "push", ref _ic[24], Call(box_11, V.Undef, ((V)(((ToNum(r_328) * 0.95) * FdLibm.Cos(a_336)))), Add(y_331, ((V)(2D))), ((V)(((ToNum(r_328) * 0.95) * FdLibm.Sin(a_336)))), ((V)(2D)), ((V)((ToNum(h_329) - 4D))), ((V)(2D)), WH_28, NewObj(1).Put("r", ((V)(1D))).V));
i_334++;
}
}
} else {
InvokeC(o_333, "push", ref _ic[25], Call(cyl_12, V.Undef, ((V)(0D)), y_331, ((V)(0D)), ((V)((ToNum(r_328) * 0.7))), ((V)((ToNum(h_329) * 0.3))), ((V)("#f4f1ea")), NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_12, V.Undef, ((V)(0D)), Add(y_331, ((V)((ToNum(h_329) * 0.3)))), ((V)(0D)), r_328, ((V)((ToNum(h_329) * 0.7))), ((V)("#f4f1ea")), NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)((ToNum(h_329) * 0.7))), ((V)(0D)), ((V)(1D))))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)((ToNum(Add(y_331, h_329)) - 3D))), ((V)(0D)), Add(r_328, ((V)(1D))), ((V)(3D)), GOLD_25, NewObj(1).Put("n", ((V)(14D))).V));
}
}
}
}
}
return o_333;
return default;
}, 5, "", true);
cone_48 = FnTup((V _arrowThis350, int _argc337, V x_343, V y_344, V z_345, V r_346, V[] _rest338) => {
V cc_347 = default;
V ring_348 = default;
V on_349 = default;
cc_347 = (_argc337 > 4 ? _rest338[0] : V.Undef);
ring_348 = (_argc337 > 5 ? _rest338[1] : V.Undef);
on_349 = (_argc337 > 6 ? _rest338[2] : V.Undef);
return new Tup(Call(disc_17, V.Undef, x_343, y_344, z_345, r_346, ((V)(2D)), cc_347, NewObj(2).Put("top", ((V)(3D))).Put("part", ((V)(1D))).V), Call(disc_17, V.Undef, x_343, y_344, Add(z_345, ((V)(2.2))), ((V)((ToNum(r_346) * 0.36))), ((V)(1.2)), ring_348, NewObj(2).Put("part", ((V)(1D))).Put("emit", ((V)((Truthy(on_349) ? 1D : 0D)))).V));
}, 7, "", true);
fish_49 = FnTup((V _arrowThis362, int _argc351, V x_357, V y_358, V z_359, V s_360, V[] _rest352) => {
V col_361 = default;
col_361 = (_argc351 > 4 ? _rest352[0] : V.Undef);
return new Tup(Call(ball_13, V.Undef, x_357, y_358, z_359, ((V)((5D * ToNum(s_360)))), col_361, NewObj(6).Put("sx", ((V)(1.6))).Put("sy", ((V)(0.9))).Put("sz", ((V)(0.7))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("part", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)((ToNum(x_357) - (8D * ToNum(s_360))))), Add(y_358, ((V)((4.5 * ToNum(s_360))))), z_359, ((V)((3.6 * ToNum(s_360)))), ((V)(1D)), col_361, NewObj(1).Put("part", ((V)(1D))).V), Call(disc_17, V.Undef, Add(x_357, ((V)((3.5 * ToNum(s_360))))), Add(y_358, ((V)((5.5 * ToNum(s_360))))), Add(z_359, ((V)((3.2 * ToNum(s_360))))), ((V)((1.1 * ToNum(s_360)))), ((V)(0.4)), INK_33, NewObj(1).Put("part", ((V)(1D))).V));
}, 5, "", true);
RUGD_50 = NewObj(11).Put("runner", Arr(((V)(250D)), ((V)(70D)))).Put("round", Arr(((V)(180D)), ((V)(180D)))).Put("face", Arr(((V)(170D)), ((V)(150D)))).Put("record", Arr(((V)(170D)), ((V)(170D)))).Put("hex", Arr(((V)(180D)), ((V)(160D)))).Put("star", Arr(((V)(180D)), ((V)(170D)))).Put("flower", Arr(((V)(180D)), ((V)(170D)))).Put("shag", Arr(((V)(180D)), ((V)(130D)))).Put("oval", Arr(((V)(200D)), ((V)(130D)))).Put("rainbow", Arr(((V)(200D)), ((V)(120D)))).Put("spiral", Arr(((V)(176D)), ((V)(176D)))).V;
rugB_51 = FnTup((V _arrowThis374, int _argc363, V v_369, V k_370, V P_371, V W_372, V[] _rest364) => {
V a_375 = default;
V b_376 = default;
V c3_377 = default;
double R_378 = 0;
double Rz_379 = 0;
V o_380 = default;
V D_373 = default;
D_373 = (_argc363 > 4 ? _rest364[0] : V.Undef);
a_375 = GetC(P_371, "a", ref _ic[26]);
b_376 = GetC(P_371, "b", ref _ic[27]);
c3_377 = (SEqS(k_370, "royal") ? GOLD_25 : (SEqS(k_370, "candy") ? GetIdx(NE_24, 2D) : GetC(P_371, "w", ref _ic[28])));
R_378 = (ToNum(W_372) / 2D);
Rz_379 = (ToNum(D_373) / 2D);
o_380 = Arr();
if ((SEqS(v_369, "oval") || SEqS(v_369, "round"))) {
InvokeC(o_380, "push", ref _ic[29], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(R_378)), ((V)(2D)), a_375, NewObj(2).Put("rz", ((V)(Rz_379))).Put("n", ((V)(24D))).V));
InvokeC(Arr(((V)(0.84)), ((V)(0.66)), ((V)(0.48)), ((V)(0.28))), "forEach", ref _ic[31], Fn((V _arrowThis389, int _argc381, V f_387, V i_388, V _a385, V _a386, V[] _rest382) => {
return InvokeC(o_380, "push", ref _ic[30], Call(cyl_12, V.Undef, ((V)(0D)), ((V)((2D + (ToNum(i_388) * 0.6)))), ((V)(0D)), ((V)((R_378 * ToNum(f_387)))), ((V)(0.6)), GetK(Arr(b_376, CR_27, c3_377, a_375), i_388), NewObj(2).Put("rz", ((V)((Rz_379 * ToNum(f_387))))).Put("n", ((V)(22D))).V));
}, 2, "", true));
if (SEqS(v_369, "round")) {
{
double i_390 = 0;
i_390 = 0D;
while (true) {
if (!((i_390 < 14D))) break;
double t_392 = 0;
t_392 = (((i_390 / 14D) * System.Math.PI) * 2D);
InvokeC(o_380, "push", ref _ic[32], Call(cyl_12, V.Undef, ((V)(((R_378 * 0.92) * FdLibm.Cos(t_392)))), ((V)(2D)), ((V)(((Rz_379 * 0.92) * FdLibm.Sin(t_392)))), ((V)(4D)), ((V)(0.6)), c3_377, NewObj(1).Put("n", ((V)(8D))).V));
i_390++;
}
}
}
if (SEqS(k_370, "royal")) {
InvokeSpread(o_380, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _ic[33], Fn((V _arrowThis400, int _argc393, V i_399, V _a396, V _a397, V _a398, V[] _rest394) => {
return Call(jewel_43, V.Undef, ((V)(((R_378 * 0.66) * FdLibm.Cos(((ToNum(i_399) * 1.571) + 0.785))))), ((V)(2D)), ((V)(((Rz_379 * 0.66) * FdLibm.Sin(((ToNum(i_399) * 1.571) + 0.785))))), ((V)(3.5)));
}, 1, "", true))).V);
}
return Tup.Of(o_380);
}
if (SEqS(v_369, "runner")) {
InvokeC(o_380, "push", ref _ic[34], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), W_372, ((V)(2D)), D_373, a_375, NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(((-ToNum(D_373)) * 0.36))), ((V)((ToNum(W_372) - 12D))), ((V)(0.6)), ((V)(6D)), b_376, NewObj(1).Put("r", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((ToNum(D_373) * 0.36))), ((V)((ToNum(W_372) - 12D))), ((V)(0.6)), ((V)(6D)), b_376, NewObj(1).Put("r", ((V)(1D))).V));
{
V i_401 = default;
i_401 = ((V)((-2D)));
while (true) {
V i_401_it = i_401;
if (!(LeN(i_401_it, 2D))) break;
InvokeC(o_380, "push", ref _ic[36], Call(polyY_39, V.Undef, InvokeC(Arr(Arr(((V)((-16D))), ((V)(0D))), Arr(((V)(0D)), ((V)((-16D)))), Arr(((V)(16D)), ((V)(0D))), Arr(((V)(0D)), ((V)(16D)))), "map", ref _ic[35], FnTup((V _arrowThis414, int _argc403, V _a405, V _a406, V _a407, V _a408, V[] _rest404) => {
V x_411 = default;
V z_413 = default;
{ V _t409 = ListOf(_a405);
{ V _t410 = GetIdx(_t409, 0D);
x_411 = _t410; }
{ V _t412 = GetIdx(_t409, 1D);
z_413 = _t412; }
}
return new Tup(Add(x_411, ((V)((ToNum(i_401_it) * 46D)))), z_413);
}, 1, "", true)), ((V)(2D)), ((V)(0.6)), (NumTruthy((ToNum(i_401_it) % 2D)) ? c3_377 : CR_27)));
i_401 = i_401_it;
PostInc(ref i_401, 1D);
}
}
{
V i_415 = default;
i_415 = ((V)(0D));
while (true) {
V i_415_it = i_415;
if (!(LtN(i_415_it, 9D))) break;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[38], Fn((V _arrowThis424, int _argc417, V s_423, V _a420, V _a421, V _a422, V[] _rest418) => {
return InvokeC(o_380, "push", ref _ic[37], Call(box_11, V.Undef, ((V)((ToNum(s_423) * ((ToNum(W_372) / 2D) + 3D)))), ((V)(0D)), ((V)(((((-ToNum(D_373)) / 2D) + 5D) + ((ToNum(i_415_it) * (ToNum(D_373) - 10D)) / 8D)))), ((V)(6D)), ((V)(1.2)), ((V)(2.4)), CR_27, NewObj(1).Put("r", ((V)(0.5))).V));
}, 1, "", true));
i_415 = i_415_it;
PostInc(ref i_415, 1D);
}
}
return Tup.Of(o_380);
}
if (SEqS(v_369, "check")) {
InvokeC(o_380, "push", ref _ic[39], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), W_372, ((V)(2D)), D_373, a_375, NewObj(1).Put("r", ((V)(4D))).V));
{
double i_425 = 0;
i_425 = 0D;
while (true) {
if (!((i_425 < 6D))) break;
{
double j_427 = 0;
j_427 = 0D;
while (true) {
if (!((j_427 < 4D))) break;
if (NumTruthy(((i_425 + j_427) % 2D))) {
InvokeC(o_380, "push", ref _ic[40], Call(box_11, V.Undef, ((V)(((((-ToNum(W_372)) / 2D) + (ToNum(W_372) / 12D)) + ((i_425 * ToNum(W_372)) / 6D)))), ((V)(2D)), ((V)(((((-ToNum(D_373)) / 2D) + (ToNum(D_373) / 8D)) + ((j_427 * ToNum(D_373)) / 4D)))), ((V)(((ToNum(W_372) / 6D) - 2D))), ((V)(0.6)), ((V)(((ToNum(D_373) / 4D) - 2D))), (SEqS(k_370, "retro") ? INK_33 : b_376), NewObj(1).Put("r", ((V)(1D))).V));
}
j_427++;
}
}
i_425++;
}
}
return Tup.Of(o_380);
}
if (SEqS(v_369, "stripe")) {
InvokeC(o_380, "push", ref _ic[41], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), W_372, ((V)(2D)), D_373, CR_27, NewObj(1).Put("r", ((V)(4D))).V));
{
double i_429 = 0;
i_429 = 0D;
while (true) {
if (!((i_429 < 7D))) break;
InvokeC(o_380, "push", ref _ic[42], Call(box_11, V.Undef, ((V)(((((-ToNum(W_372)) / 2D) + (ToNum(W_372) / 14D)) + ((i_429 * ToNum(W_372)) / 7D)))), ((V)(2D)), ((V)(0D)), ((V)(((ToNum(W_372) / 7D) - 4D))), ((V)(0.6)), ((V)((ToNum(D_373) - 8D))), GetIdx(Arr(a_375, b_376, c3_377), (i_429 % 3D)), NewObj(1).Put("r", ((V)(1D))).V));
i_429++;
}
}
return Tup.Of(o_380);
}
if (SEqS(v_369, "shag")) {
InvokeC(o_380, "push", ref _ic[43], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(R_378)), ((V)(2D)), a_375, NewObj(2).Put("rz", ((V)(Rz_379))).Put("n", ((V)(22D))).V));
{
double i_431 = 0;
i_431 = 0D;
while (true) {
if (!((i_431 < 44D))) break;
double t_433 = 0;
double rr_434 = 0;
t_433 = (i_431 * 2.4);
rr_434 = (System.Math.Sqrt(((i_431 + 0.5) / 44D)) * 0.9);
InvokeC(o_380, "push", ref _ic[45], Call(ball_13, V.Undef, ((V)(((rr_434 * R_378) * FdLibm.Cos(t_433)))), ((V)(1D)), ((V)(((rr_434 * Rz_379) * FdLibm.Sin(t_433)))), ((V)(6.5)), (SEqS(k_370, "candy") ? GetIdx(NE_24, (i_431 % 6D)) : (NumTruthy((i_431 % 3D)) ? a_375 : GetC(P_371, "aL", ref _ic[44]))), NewObj(3).Put("sy", ((V)(0.45))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
i_431++;
}
}
return Tup.Of(o_380);
}
if (SEqS(v_369, "rainbow")) {
InvokeC(o_380, "push", ref _ic[46], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), W_372, ((V)(2D)), D_373, CR_27, NewObj(1).Put("r", ((V)(12D))).V));
{
double i_435 = 0;
i_435 = 0D;
while (true) {
if (!((i_435 < 6D))) break;
double rO_437 = 0;
rO_437 = ((R_378 - 10D) - (i_435 * 12D));
InvokeC(o_380, "push", ref _ic[47], Call(arcW_16, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((Rz_379 - 10D))), ((V)(rO_437)), ((V)((((ToNum(D_373) - 22D) * rO_437) / (R_378 - 10D)))), ((V)(11D)), ((V)(0.6)), ((V)(System.Math.PI)), ((V)((System.Math.PI * 2D))), GetIdx(RB6_36, i_435), NewObj(1).Put("n", ((V)(16D))).V));
i_435++;
}
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[49], Fn((V _arrowThis445, int _argc438, V s_444, V _a441, V _a442, V _a443, V[] _rest439) => {
return InvokeC(o_380, "push", ref _ic[48], Call(ball_13, V.Undef, ((V)((ToNum(s_444) * (R_378 - 26D)))), ((V)(2D)), ((V)((Rz_379 - 18D))), ((V)(12D)), WH_28, NewObj(2).Put("sy", ((V)(0.3))).Put("k", ((V)(3D))).V), Call(ball_13, V.Undef, ((V)((ToNum(s_444) * (R_378 - 40D)))), ((V)(2D)), ((V)((Rz_379 - 12D))), ((V)(10D)), WH_28, NewObj(2).Put("sy", ((V)(0.3))).Put("k", ((V)(3D))).V));
}, 1, "", true));
return Tup.Of(o_380);
}
if (SEqS(v_369, "star")) {
InvokeC(o_380, "push", ref _ic[50], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(R_378)), ((V)(2D)), a_375, NewObj(2).Put("rz", ((V)(Rz_379))).Put("n", ((V)(24D))).V), Call(polyY_39, V.Undef, Call(starP_40, V.Undef, ((V)(5D)), ((V)((R_378 * 0.8))), ((V)((R_378 * 0.34))), ((V)((Rz_379 / R_378)))), ((V)(2D)), ((V)(0.6)), b_376), Call(polyY_39, V.Undef, Call(starP_40, V.Undef, ((V)(5D)), ((V)((R_378 * 0.3))), ((V)((R_378 * 0.13))), ((V)((Rz_379 / R_378)))), ((V)(2.6)), ((V)(0.6)), c3_377));
{
double i_446 = 0;
i_446 = 0D;
while (true) {
if (!((i_446 < 10D))) break;
double t_448 = 0;
t_448 = ((((i_446 / 10D) * System.Math.PI) * 2D) + 0.3);
InvokeC(o_380, "push", ref _ic[51], Call(cyl_12, V.Undef, ((V)(((R_378 * 0.9) * FdLibm.Cos(t_448)))), ((V)(2D)), ((V)(((Rz_379 * 0.9) * FdLibm.Sin(t_448)))), ((V)(3D)), ((V)(0.6)), CR_27, NewObj(1).Put("n", ((V)(8D))).V));
i_446++;
}
}
return Tup.Of(o_380);
}
if (SEqS(v_369, "face")) {
Invoke(o_380, "push", Call(cyl_12, V.Undef, ((V)(((-R_378) * 0.6))), ((V)(0D)), ((V)(((-Rz_379) * 0.72))), ((V)((R_378 * 0.3))), ((V)(2D)), a_375, NewObj(2).Put("rz", ((V)((Rz_379 * 0.28)))).Put("n", ((V)(14D))).V), Call(cyl_12, V.Undef, ((V)((R_378 * 0.6))), ((V)(0D)), ((V)(((-Rz_379) * 0.72))), ((V)((R_378 * 0.3))), ((V)(2D)), a_375, NewObj(2).Put("rz", ((V)((Rz_379 * 0.28)))).Put("n", ((V)(14D))).V), Call(cyl_12, V.Undef, ((V)(((-R_378) * 0.6))), ((V)(2D)), ((V)(((-Rz_379) * 0.72))), ((V)((R_378 * 0.16))), ((V)(0.6)), GetC(P_371, "b", ref _ic[52]), NewObj(2).Put("rz", ((V)((Rz_379 * 0.15)))).Put("n", ((V)(12D))).V), Call(cyl_12, V.Undef, ((V)((R_378 * 0.6))), ((V)(2D)), ((V)(((-Rz_379) * 0.72))), ((V)((R_378 * 0.16))), ((V)(0.6)), GetC(P_371, "b", ref _ic[53]), NewObj(2).Put("rz", ((V)((Rz_379 * 0.15)))).Put("n", ((V)(12D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(R_378)), ((V)(2D)), a_375, NewObj(2).Put("rz", ((V)(Rz_379))).Put("n", ((V)(26D))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[55], Fn((V _arrowThis456, int _argc449, V s_455, V _a452, V _a453, V _a454, V[] _rest450) => {
return InvokeC(o_380, "push", ref _ic[54], Call(cyl_12, V.Undef, ((V)(((ToNum(s_455) * R_378) * 0.34))), ((V)(2D)), ((V)(((-Rz_379) * 0.08))), ((V)((R_378 * 0.14))), ((V)(0.6)), INK_33, NewObj(2).Put("rz", ((V)((Rz_379 * 0.18)))).Put("n", ((V)(14D))).V), Call(cyl_12, V.Undef, ((V)((((ToNum(s_455) * R_378) * 0.34) - 3D))), ((V)(2.6)), ((V)(((-Rz_379) * 0.16))), ((V)((R_378 * 0.05))), ((V)(0.6)), WH_28, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_12, V.Undef, ((V)(((ToNum(s_455) * R_378) * 0.58))), ((V)(2D)), ((V)((Rz_379 * 0.26))), ((V)((R_378 * 0.12))), ((V)(0.6)), ((V)("#ffa36a")), NewObj(2).Put("rz", ((V)((Rz_379 * 0.08)))).Put("n", ((V)(12D))).V));
}, 1, "", true));
InvokeC(o_380, "push", ref _ic[56], Call(arcW_16, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((Rz_379 * 0.12))), ((V)((R_378 * 0.2))), ((V)((Rz_379 * 0.17))), ((V)(4D)), ((V)(0.6)), ((V)((System.Math.PI * 0.12))), ((V)((System.Math.PI * 0.88))), INK_33, NewObj(1).Put("n", ((V)(10D))).V));
return Tup.Of(o_380);
}
if (SEqS(v_369, "map")) {
InvokeC(o_380, "push", ref _ic[57], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), W_372, ((V)(2D)), D_373, ((V)("#f1e3c0")), NewObj(1).Put("r", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((((-ToNum(D_373)) / 2D) + 4D))), ((V)((ToNum(W_372) - 8D))), ((V)(0.6)), ((V)(3D)), ((V)("#c9a86a"))), Call(box_11, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(((ToNum(D_373) / 2D) - 4D))), ((V)((ToNum(W_372) - 8D))), ((V)(0.6)), ((V)(3D)), ((V)("#c9a86a"))));
InvokeC(Arr(Arr(((V)((-46D))), ((V)((-12D))), ((V)(40D)), ((V)(28D))), Arr(((V)(48D)), ((V)(20D)), ((V)(34D)), ((V)(24D)))), "forEach", ref _ic[59], Fn((V _arrowThis472, int _argc457, V _a459, V _a460, V _a461, V _a462, V[] _rest458) => {
V x_465 = default;
V z_467 = default;
V r_469 = default;
V rz_471 = default;
{ V _t463 = ListOf(_a459);
{ V _t464 = GetIdx(_t463, 0D);
x_465 = _t464; }
{ V _t466 = GetIdx(_t463, 1D);
z_467 = _t466; }
{ V _t468 = GetIdx(_t463, 2D);
r_469 = _t468; }
{ V _t470 = GetIdx(_t463, 3D);
rz_471 = _t470; }
}
return InvokeC(o_380, "push", ref _ic[58], Call(cyl_12, V.Undef, x_465, ((V)(2D)), z_467, r_469, ((V)(0.6)), ((V)("#e8cf8a")), NewObj(2).Put("rz", rz_471).Put("n", ((V)(16D))).V), Call(cyl_12, V.Undef, x_465, ((V)(2.6)), z_467, ((V)((ToNum(r_469) * 0.78))), ((V)(0.6)), ((V)("#9fc684")), NewObj(2).Put("rz", ((V)((ToNum(rz_471) * 0.75)))).Put("n", ((V)(16D))).V), Call(ball_13, V.Undef, ((V)((ToNum(x_465) - 6D))), ((V)(3.2)), ((V)((ToNum(z_467) - 4D))), ((V)(7D)), ((V)("#6f9e50")), NewObj(2).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).V));
}, 1, "", true));
{
double i_473 = 0;
i_473 = 0D;
while (true) {
if (!((i_473 < 6D))) break;
double u_475 = 0;
double x_476 = 0;
double z_477 = 0;
u_475 = (i_473 / 5D);
x_476 = ((-26D) + (u_475 * 60D));
z_477 = (((-2D) + (FdLibm.Sin((u_475 * 3.1)) * 14D)) + (u_475 * 12D));
InvokeC(o_380, "push", ref _ic[60], Call(box_11, V.Undef, ((V)(x_476)), ((V)(2D)), ((V)(z_477)), ((V)(7D)), ((V)(0.6)), ((V)(2.6)), ((V)("#b8714a")), NewObj(2).Put("r", ((V)(1D))).Put("yaw", ((V)(0.5))).V));
i_473++;
}
}
InvokeC(o_380, "push", ref _ic[62], Call(box_11, V.Undef, ((V)(52D)), ((V)(3.2)), ((V)(16D)), ((V)(18D)), ((V)(0.6)), ((V)(3.4)), ((V)("#e2554a")), NewObj(2).Put("r", ((V)(1D))).Put("yaw", ((V)(0.785))).V), Call(box_11, V.Undef, ((V)(52D)), ((V)(3.2)), ((V)(16D)), ((V)(18D)), ((V)(0.6)), ((V)(3.4)), ((V)("#e2554a")), NewObj(2).Put("r", ((V)(1D))).Put("yaw", ((V)((-0.785)))).V), Call(polyY_39, V.Undef, InvokeC(Call(starP_40, V.Undef, ((V)(4D)), ((V)(14D)), ((V)(4D))), "map", ref _ic[61], FnTup((V _arrowThis489, int _argc478, V _a480, V _a481, V _a482, V _a483, V[] _rest479) => {
V x_486 = default;
V z_488 = default;
{ V _t484 = ListOf(_a480);
{ V _t485 = GetIdx(_t484, 0D);
x_486 = _t485; }
{ V _t487 = GetIdx(_t484, 1D);
z_488 = _t487; }
}
return new Tup(((V)((ToNum(x_486) - 76D))), Add(z_488, ((V)(34D))));
}, 1, "", true)), ((V)(2D)), ((V)(0.6)), ((V)("#4a6fd6"))));
return Tup.Of(o_380);
}
if (SEqS(v_369, "flower")) {
InvokeC(o_380, "push", ref _ic[63], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(R_378)), ((V)(2D)), CR_27, NewObj(2).Put("rz", ((V)(Rz_379))).Put("n", ((V)(24D))).V));
{
double i_490 = 0;
i_490 = 0D;
while (true) {
if (!((i_490 < 6D))) break;
double t_492 = 0;
t_492 = (((i_490 / 6D) * System.Math.PI) * 2D);
InvokeC(o_380, "push", ref _ic[64], Call(cyl_12, V.Undef, ((V)(((R_378 * 0.5) * FdLibm.Cos(t_492)))), ((V)(2D)), ((V)(((Rz_379 * 0.5) * FdLibm.Sin(t_492)))), ((V)((R_378 * 0.3))), ((V)(0.6)), (NumTruthy((i_490 % 2D)) ? a_375 : b_376), NewObj(3).Put("rz", ((V)((R_378 * 0.17)))).Put("n", ((V)(14D))).Put("yaw", ((V)(t_492))).V));
i_490++;
}
}
InvokeC(o_380, "push", ref _ic[65], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)((R_378 * 0.22))), ((V)(0.6)), c3_377, NewObj(2).Put("rz", ((V)((Rz_379 * 0.22)))).Put("n", ((V)(16D))).V));
return Tup.Of(o_380);
}
if ((SEqS(v_369, "record") || SEqS(v_369, "spiral"))) {
V rec_493 = default;
rec_493 = (SEqS(v_369, "record") ? V.True : V.False);
InvokeC(o_380, "push", ref _ic[66], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(R_378)), ((V)(2D)), (Truthy(rec_493) ? INK_33 : a_375), NewObj(2).Put("rz", ((V)(Rz_379))).Put("n", ((V)(26D))).V));
{
double i_494 = 0;
i_494 = 0D;
while (true) {
if (!((i_494 < 5D))) break;
double f_496 = 0;
f_496 = (0.9 - (i_494 * 0.12));
InvokeC(o_380, "push", ref _ic[67], Call(arcW_16, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)((R_378 * f_496))), ((V)((Rz_379 * f_496))), ((V)((Truthy(rec_493) ? 1.4 : 9D))), ((V)(0.6)), ((V)((i_494 * 0.8))), ((V)(((i_494 * 0.8) + (Truthy(rec_493) ? (System.Math.PI * 2D) : (System.Math.PI * 1.5))))), (Truthy(rec_493) ? ((V)("#4a4f58")) : GetIdx(Arr(b_376, c3_377, CR_27), (i_494 % 3D))), NewObj(1).Put("n", ((V)(18D))).V));
i_494++;
}
}
InvokeC(o_380, "push", ref _ic[68], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)((R_378 * 0.26))), ((V)(0.6)), (Truthy(rec_493) ? ((V)("#e2554a")) : b_376), NewObj(2).Put("rz", ((V)((Rz_379 * 0.26)))).Put("n", ((V)(16D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(3.2)), ((V)(0D)), ((V)(3D)), ((V)(0.4)), CR_27, NewObj(1).Put("n", ((V)(8D))).V));
return Tup.Of(o_380);
}
if (SEqS(v_369, "hex")) {
V hx_497 = default;
hx_497 = Fn((V _arrowThis505, int _argc498, V f_504, V _a501, V _a502, V _a503, V[] _rest499) => {
return Array_from(NewObj(1).Put("length", ((V)(6D))).V, FnTup((V _arrowThis514, int _argc506, V __512, V i_513, V _a510, V _a511, V[] _rest507) => {
return new Tup(((V)(((R_378 * ToNum(f_504)) * FdLibm.Cos(((ToNum(i_513) * System.Math.PI) / 3D))))), ((V)(((Rz_379 * ToNum(f_504)) * FdLibm.Sin(((ToNum(i_513) * System.Math.PI) / 3D))))));
}, 2, "", true));
}, 1, "", true);
InvokeC(o_380, "push", ref _ic[69], Call(polyY_39, V.Undef, Call(hx_497, V.Undef, ((V)(1D))), ((V)(0D)), ((V)(2D)), a_375, NewObj(1).Put("cv", ((V)(1D))).V), Call(polyY_39, V.Undef, Call(hx_497, V.Undef, ((V)(0.72))), ((V)(2D)), ((V)(0.6)), b_376), Call(polyY_39, V.Undef, Call(hx_497, V.Undef, ((V)(0.36))), ((V)(2.6)), ((V)(0.6)), c3_377));
{
double i_515 = 0;
i_515 = 0D;
while (true) {
if (!((i_515 < 6D))) break;
double t_517 = 0;
t_517 = (((i_515 * System.Math.PI) / 3D) + (System.Math.PI / 6D));
InvokeC(o_380, "push", ref _ic[70], Call(cyl_12, V.Undef, ((V)(((R_378 * 0.62) * FdLibm.Cos(t_517)))), ((V)(2.6)), ((V)(((Rz_379 * 0.62) * FdLibm.Sin(t_517)))), ((V)(6D)), ((V)(0.6)), CR_27, NewObj(1).Put("n", ((V)(6D))).V));
i_515++;
}
}
return Tup.Of(o_380);
}
if (SEqS(v_369, "zig")) {
InvokeC(o_380, "push", ref _ic[71], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), W_372, ((V)(2D)), D_373, CR_27, NewObj(1).Put("r", ((V)(4D))).V));
{
double r_518 = 0;
r_518 = 0D;
while (true) {
if (!((r_518 < 4D))) break;
double z0_520 = 0;
V top_521 = default;
V bot_522 = default;
z0_520 = ((((-ToNum(D_373)) / 2D) + 16D) + ((r_518 * (ToNum(D_373) - 24D)) / 4D));
top_521 = Arr();
bot_522 = Arr();
{
double i_523 = 0;
i_523 = 0D;
while (true) {
if (!((i_523 <= 8D))) break;
double x_525 = 0;
double zz_526 = 0;
x_525 = ((((-ToNum(W_372)) / 2D) + 8D) + ((i_523 * (ToNum(W_372) - 16D)) / 8D));
zz_526 = (z0_520 + (NumTruthy((i_523 % 2D)) ? (-7D) : 7D));
InvokeC(top_521, "push", ref _ic[72], Arr(((V)(x_525)), ((V)(zz_526))));
InvokeC(bot_522, "push", ref _ic[73], Arr(((V)(x_525)), ((V)((zz_526 + 9D)))));
i_523++;
}
}
InvokeC(o_380, "push", ref _ic[76], Call(polyY_39, V.Undef, InvokeC(top_521, "concat", ref _ic[75], InvokeC(bot_522, "reverse", ref _ic[74])), ((V)(2D)), ((V)(0.6)), GetIdx(Arr(a_375, b_376, c3_377, a_375), r_518)));
r_518++;
}
}
return Tup.Of(o_380);
}
return new Tup(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), W_372, ((V)(2D)), D_373, a_375, NewObj(1).Put("r", ((V)(6D))).V));
return default;
}, 5, "", true);
SD_52 = 86D;
sH_53 = Fn((V _arrowThis534, int _argc527, V k_533, V _a530, V _a531, V _a532, V[] _rest528) => {
return ((V)((SEqS(k_533, "junk") ? 34D : 40D)));
}, 1, "", true);
seatXs_54 = Fn((V _arrowThis545, int _argc535, V len_541, V n_542, V aL_543, V aR_544, V[] _rest536) => {
double x0_546 = 0;
double sw_547 = 0;
x0_546 = (((-ToNum(len_541)) / 2D) + (Truthy(aL_543) ? 24D : 0D));
sw_547 = ((ToNum(len_541) - (Truthy(aL_543) ? 24D : 0D)) - (Truthy(aR_544) ? 24D : 0D));
return Array_from(NewObj(1).Put("length", n_542).V, Fn((V _arrowThis556, int _argc548, V __554, V i_555, V _a552, V _a553, V[] _rest549) => {
return ((V)((x0_546 + ((sw_547 / ToNum(n_542)) * ToNum(Add(i_555, ((V)(0.5))))))));
}, 2, "", true));
return default;
}, 4, "", true);
sty_55 = Fn((V _arrowThis564, int _argc557, V k_563, V _a560, V _a561, V _a562, V[] _rest558) => {
return NewObj(3).Put("by", ((V)((SEqS(k_563, "junk") ? 0D : 7D)))).Put("bh", ((V)((SEqS(k_563, "mod") ? 44D : (SEqS(k_563, "royal") ? 66D : 56D))))).Put("br", ((V)((SEqS(k_563, "mod") ? 8D : (SEqS(k_563, "candy") ? 26D : (SEqS(k_563, "retro") ? 12D : 20D)))))).V;
}, 1, "", true);
glue_56 = Fn((V _arrowThis572, int _argc565, V o_571, V _a568, V _a569, V _a570, V[] _rest566) => {
return Fn((V _arrowThis582, int _argc573, V p_579, V L_580, V fn_581, V _a578, V[] _rest574) => {
return InvokeC(L_580, "map", ref _ic[78], Fn((V _arrowThis590, int _argc583, V q_589, V _a586, V _a587, V _a588, V[] _rest584) => {
Set(q_589, "par", p_579);
if (Truthy(fn_581)) {
Set(q_589, "fn", fn_581);
}
InvokeC(o_571, "push", ref _ic[77], q_589);
return q_589;
return default;
}, 1, "", true));
}, 3, "", true);
}, 1, "", true);
seg_57 = Fn((V _arrowThis603, int _argc591, V S_597, V P_598, V len_599, V n_600, V[] _rest592) => {
V k_604 = default;
V by_605 = default;
V bh_606 = default;
V br_607 = default;
V o_608 = default;
V on_609 = default;
V F_610 = default;
double bH_611 = 0;
double AI_612 = 0;
double xa_613 = 0;
double xb_614 = 0;
double xm_615 = 0;
double cw_616 = 0;
V BS_617 = default;
V BK_618 = default;
V aL_601 = default;
V aR_602 = default;
aL_601 = (_argc591 > 4 ? _rest592[0] : V.Undef);
aR_602 = (_argc591 > 5 ? _rest592[1] : V.Undef);
k_604 = GetC(S_597, "k", ref _ic[79]);
{ V _t619 = Call(sty_55, V.Undef, k_604);
if (_t619.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t619));
{ V _t620 = Get(_t619, "by");
by_605 = _t620; }
{ V _t621 = Get(_t619, "bh");
bh_606 = _t621; }
{ V _t622 = Get(_t619, "br");
br_607 = _t622; } }
o_608 = Arr();
on_609 = Call(glue_56, V.Undef, o_608);
F_610 = Arr(((V)(0D)), ((V)(0D)), ((V)(1D)));
bH_611 = (SEqS(k_604, "junk") ? 14D : 18D);
AI_612 = (SEqS(k_604, "candy") ? 26D : 24D);
if (!SEqS(k_604, "junk")) {
InvokeSpread(o_608, "push", new ArrBuilder().Spread(Call(lg_42, V.Undef, k_604, P_598, ((V)(((ToNum(len_599) / 2D) - 12D))), ((V)(32D)), ((V)(7D)))).V);
}
xa_613 = (((-ToNum(len_599)) / 2D) + (Truthy(aL_601) ? AI_612 : 2D));
xb_614 = ((ToNum(len_599) / 2D) - (Truthy(aR_602) ? AI_612 : 2D));
xm_615 = ((xa_613 + xb_614) / 2D);
cw_616 = ((xb_614 - xa_613) / ToNum(n_600));
BS_617 = Call(box_11, V.Undef, ((V)(xm_615)), by_605, ((V)(7D)), ((V)((xb_614 - xa_613))), ((V)(bH_611)), ((V)(70D)), GetC(P_598, "aD", ref _ic[80]), NewObj(2).Put("r", ((V)((SEqS(k_604, "mod") ? 5D : 10D)))).Put("bev", ((V)(4D))).V);
BK_618 = Call(slab_14, V.Undef, ((V)(xm_615)), by_605, ((V)((-35D))), ((V)((xb_614 - xa_613))), Add(bh_606, ((V)(7D))), ((V)(14D)), GetC(P_598, "a", ref _ic[81]), NewObj(2).Put("r", br_607).Put("soft", ((V)(1D))).V);
InvokeC(o_608, "push", ref _ic[82], BS_617, BK_618);
if (SEqS(k_604, "royal")) {
InvokeC(o_608, "push", ref _ic[83], Call(slab_14, V.Undef, ((V)(0D)), Add(by_605, ((V)(5D))), ((V)((-43D))), len_599, Add(bh_606, ((V)(6D))), ((V)(2D)), GOLD_25, NewObj(1).Put("r", Add(br_607, ((V)(3D)))).V));
}
if (SEqS(k_604, "retro")) {
Call(on_609, V.Undef, BK_618, Arr(Call(box_11, V.Undef, ((V)(xm_615)), Add(Add(by_605, ((V)(7D))), bh_606), ((V)((-35D))), ((V)(((xb_614 - xa_613) - 20D))), ((V)(1.4)), ((V)(12D)), CH_26, NewObj(1).Put("r", ((V)(1D))).V)));
}
{
double i_623 = 0;
i_623 = 0D;
while (true) {
if (!(Lt(((V)(i_623)), n_600))) break;
double x_625 = 0;
V BC_626 = default;
x_625 = (xa_613 + (cw_616 * (i_623 + 0.5)));
InvokeC(o_608, "push", ref _ic[86], Call(pillowY_18, V.Undef, ((V)(x_625)), Add(by_605, ((V)(bH_611))), ((V)(16D)), ((V)((cw_616 - 2D))), ((V)((SEqS(k_604, "mod") ? 13D : 16D))), ((V)(52D)), (Truthy(((SEqS(k_604, "junk") ? V.True : V.False) is var _t627 && !Truthy(_t627) ? _t627 : ((V)((i_623 % 2D))))) ? GetC(P_598, "b", ref _ic[84]) : GetC(P_598, "aL", ref _ic[85]))));
BC_626 = (SEqS(k_604, "mod") ? Call(box_11, V.Undef, ((V)(x_625)), Add(by_605, ((V)(bH_611))), ((V)((-21D))), ((V)((cw_616 - 4D))), ((V)(38D)), ((V)(14D)), GetC(P_598, "aL", ref _ic[87]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(3D))).V) : Call(pillowZ_19, V.Undef, ((V)(x_625)), Add(by_605, ((V)(bH_611))), ((V)((-19D))), ((V)((cw_616 - 2D))), ((V)(44D)), ((V)(18D)), GetC(P_598, "aL", ref _ic[88])));
InvokeC(o_608, "push", ref _ic[89], BC_626);
if (SEqS(k_604, "royal")) {
Call(on_609, V.Undef, BC_626, InvokeC(Arr(((V)((-0.25))), ((V)(0.25))), "map", ref _ic[90], Fn((V _arrowThis635, int _argc628, V f_634, V _a631, V _a632, V _a633, V[] _rest629) => {
return Call(ball_13, V.Undef, ((V)((x_625 + (cw_616 * ToNum(f_634))))), Add(by_605, ((V)(40D))), ((V)((-9.6))), ((V)(2.2)), GOLD_25, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.5))).V);
}, 1, "", true)), F_610);
}
i_623++;
}
}
InvokeC(Arr(Arr(aL_601, ((V)((-1D)))), Arr(aR_602, ((V)(1D)))), "forEach", ref _ic[94], Fn((V _arrowThis647, int _argc636, V _a638, V _a639, V _a640, V _a641, V[] _rest637) => {
double x_648 = 0;
V a_644 = default;
V s_646 = default;
{ V _t642 = ListOf(_a638);
{ V _t643 = GetIdx(_t642, 0D);
a_644 = _t643; }
{ V _t645 = GetIdx(_t642, 1D);
s_646 = _t645; }
}
if (!(Truthy(a_644))) {
return default;
}
x_648 = (ToNum(s_646) * ((ToNum(len_599) / 2D) - 12D));
InvokeC(o_608, "push", ref _ic[93], (SEqS(k_604, "candy") ? Call(ball_13, V.Undef, ((V)(x_648)), ((V)((ToNum(by_605) - 2D))), ((V)(2D)), ((V)(20D)), GetC(P_598, "b", ref _ic[91]), NewObj(5).Put("sx", ((V)(0.7))).Put("sy", ((V)(1.05))).Put("sz", ((V)(2.1))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).V) : Call(slab_14, V.Undef, ((V)(x_648)), by_605, ((V)(2D)), ((V)(24D)), ((V)((SEqS(k_604, "mod") ? 32D : 42D))), ((V)(86D)), GetC(P_598, "a", ref _ic[92]), NewObj(2).Put("r", ((V)((SEqS(k_604, "mod") ? 4D : 12D)))).Put("soft", ((V)(1D))).V)));
return default;
}, 1, "", true));
if (SEqS(k_604, "candy")) {
Call(on_609, V.Undef, BK_618, Call(spr_44, V.Undef, ((V)(xm_615)), Add(Add(by_605, ((V)(5D))), bh_606), ((V)((-35D))), ((V)(((xb_614 - xa_613) - 30D))), ((V)(6D)), ((V)(Max(4D, Round((ToNum(len_599) / 34D)))))));
}
if (SEqS(k_604, "junk")) {
Call(on_609, V.Undef, BS_617, Arr(Call(box_11, V.Undef, ((V)(((-ToNum(len_599)) * 0.2))), Add(by_605, ((V)(4D))), ((V)(42.6)), ((V)(16D)), ((V)(8D)), ((V)(1D)), ((V)("#c9a85a")), NewObj(1).Put("r", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((ToNum(len_599) * 0.26))), Add(by_605, ((V)(5D))), ((V)(42.6)), ((V)(12D)), ((V)(7D)), ((V)(1D)), ((V)("#8fa8a0")), NewObj(1).Put("r", ((V)(1D))).V)), F_610);
}
return o_608;
return default;
}, 6, "", true);
corner_58 = Fn((V _arrowThis657, int _argc649, V S_655, V P_656, V _a653, V _a654, V[] _rest650) => {
V k_658 = default;
V by_659 = default;
V bh_660 = default;
V br_661 = default;
V o_662 = default;
k_658 = GetC(S_655, "k", ref _ic[95]);
{ V _t663 = Call(sty_55, V.Undef, k_658);
if (_t663.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t663));
{ V _t664 = Get(_t663, "by");
by_659 = _t664; }
{ V _t665 = Get(_t663, "bh");
bh_660 = _t665; }
{ V _t666 = Get(_t663, "br");
br_661 = _t666; } }
o_662 = Arr();
if (!SEqS(k_658, "junk")) {
InvokeSpread(o_662, "push", new ArrBuilder().Spread(Call(lg_42, V.Undef, k_658, P_656, ((V)(30D)), ((V)(30D)), ((V)(7D)))).V);
}
Invoke(o_662, "push", Call(box_11, V.Undef, ((V)(0D)), by_659, ((V)(0D)), ((V)(SD_52)), ((V)((SEqS(k_658, "junk") ? 14D : 18D))), ((V)(SD_52)), GetC(P_656, "aD", ref _ic[96]), NewObj(2).Put("r", ((V)(10D))).Put("bev", ((V)(4D))).V), Call(slab_14, V.Undef, ((V)((-3D))), Add(by_659, ((V)(7D))), ((V)((-35D))), ((V)((SD_52 - 6D))), bh_660, ((V)(14D)), GetC(P_656, "a", ref _ic[97]), NewObj(2).Put("r", br_661).Put("soft", ((V)(1D))).V), Call(slabX_15, V.Undef, ((V)(35D)), Add(by_659, ((V)(7D))), ((V)(4D)), ((V)(14D)), bh_660, ((V)((SD_52 - 8D))), GetC(P_656, "a", ref _ic[98]), NewObj(1).Put("r", ((V)(Min(ToNum(br_661), 10D)))).V), Call(pillowY_18, V.Undef, ((V)((-4D))), Add(by_659, ((V)(16D))), ((V)(4D)), ((V)(62D)), ((V)((SEqS(k_658, "mod") ? 13D : 16D))), ((V)(62D)), GetC(P_656, "aL", ref _ic[99])), Call(pillowZ_19, V.Undef, ((V)((-6D))), Add(by_659, ((V)(26D))), ((V)((-22D))), ((V)(56D)), ((V)(36D)), ((V)(16D)), GetC(P_656, "aL", ref _ic[100])), Call(box_11, V.Undef, ((V)(22D)), Add(by_659, ((V)(26D))), ((V)(4D)), ((V)(14D)), ((V)(32D)), ((V)(54D)), GetC(P_656, "aL", ref _ic[101]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(3D))).V));
if (SEqS(k_658, "royal")) {
InvokeC(o_662, "push", ref _ic[102], Call(jewel_43, V.Undef, ((V)(36D)), Add(Add(by_659, bh_660), ((V)(6D))), ((V)((-36D))), ((V)(5D))));
}
if (SEqS(k_658, "candy")) {
InvokeSpread(o_662, "push", new ArrBuilder().Spread(Call(spr_44, V.Undef, ((V)(0D)), Add(Add(by_659, bh_660), ((V)(4D))), ((V)((-35D))), ((V)(60D)), ((V)(6D)), ((V)(4D)))).V);
}
return o_662;
return default;
}, 2, "", true);
sit_59 = Fn((V _arrowThis677, int _argc667, V x_673, V z_674, V f_675, V k_676, V[] _rest668) => {
return NewObj(4).Put("x", x_673).Put("z", z_674).Put("h", Call(sH_53, V.Undef, k_676)).Put("f", f_675).V;
}, 4, "", true);
sect_60 = Fn((V _arrowThis689, int _argc678, V S_684, V W_685, V D_686, V nM_687, V[] _rest679) => {
V k_690 = default;
V by_691 = default;
V bh_692 = default;
double bH_693 = 0;
double aH_694 = 0;
V hasL_695 = default;
double wl_696 = 0;
double wz_697 = 0;
double T_698 = 0;
double BCd_699 = 0;
double AW_700 = 0;
double x0_701 = 0;
double x1_702 = 0;
double cw_703 = 0;
V mx_704 = default;
V seats_705 = default;
double z0_706 = 0;
double zB_707 = 0;
double zC_708 = 0;
double z1_709 = 0;
double zA_710 = 0;
V sides_688 = default;
sides_688 = (_argc678 > 4 ? _rest679[0] : V.Undef);
k_690 = GetC(S_684, "k", ref _ic[103]);
{ V _t711 = Call(sty_55, V.Undef, k_690);
if (_t711.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t711));
{ V _t712 = Get(_t711, "by");
by_691 = _t712; }
{ V _t713 = Get(_t711, "bh");
bh_692 = _t713; } }
bH_693 = (SEqS(k_690, "junk") ? 14D : 18D);
aH_694 = (SEqS(k_690, "mod") ? 32D : 42D);
hasL_695 = InvokeC(sides_688, "includes", ref _ic[104], ((V)((-1D))));
wl_696 = ((ToNum(D_686) - SD_52) - 24D);
wz_697 = ((((-ToNum(D_686)) / 2D) + SD_52) + (wl_696 / 2D));
T_698 = 14D;
BCd_699 = 18D;
AW_700 = 24D;
x0_701 = (Truthy(hasL_695) ? (((-ToNum(W_685)) / 2D) + SD_52) : (((-ToNum(W_685)) / 2D) + AW_700));
x1_702 = ((ToNum(W_685) / 2D) - SD_52);
cw_703 = ((x1_702 - x0_701) / ToNum(nM_687));
mx_704 = Array_from(NewObj(1).Put("length", nM_687).V, Fn((V _arrowThis722, int _argc714, V __720, V i_721, V _a718, V _a719, V[] _rest715) => {
return ((V)((x0_701 + (cw_703 * ToNum(Add(i_721, ((V)(0.5))))))));
}, 2, "", true));
seats_705 = InvokeC(mx_704, "map", ref _ic[105], Fn((V _arrowThis730, int _argc723, V x_729, V _a726, V _a727, V _a728, V[] _rest724) => {
return Call(sit_59, V.Undef, x_729, ((V)((((-ToNum(D_686)) / 2D) + 53D))), ((V)(0D)), k_690);
}, 1, "", true));
InvokeC(sides_688, "forEach", ref _ic[107], Fn((V _arrowThis738, int _argc731, V s_737, V _a734, V _a735, V _a736, V[] _rest732) => {
return InvokeC(seats_705, "push", ref _ic[106], Call(sit_59, V.Undef, ((V)((ToNum(s_737) * ((ToNum(W_685) / 2D) - 50D)))), ((V)((((-ToNum(D_686)) / 2D) + 50D))), ((V)(((-45D) * ToNum(s_737)))), k_690), Call(sit_59, V.Undef, ((V)((ToNum(s_737) * ((ToNum(W_685) / 2D) - 53D)))), ((V)(wz_697)), ((V)(((-90D) * ToNum(s_737)))), k_690));
}, 1, "", true));
z0_706 = ((-ToNum(D_686)) / 2D);
zB_707 = (z0_706 + T_698);
zC_708 = (zB_707 + BCd_699);
z1_709 = (z0_706 + SD_52);
zA_710 = ((ToNum(D_686) / 2D) - AW_700);
return NewObj(5).Put("w", W_685).Put("d", D_686).Put("act", ((V)("sit"))).Put("seats", seats_705).Put("build", Fn((V _arrowThis746, int _argc739, V P_745, V _a742, V _a743, V _a744, V[] _rest740) => {
V o_747 = default;
V on_748 = default;
V F_749 = default;
double sm_750 = 0;
V yb_751 = default;
V BH_752 = default;
V span_753 = default;
V back_754 = default;
V @base_755 = default;
V seat_756 = default;
V bcush_757 = default;
V scush_758 = default;
V arm_759 = default;
V MB_760 = default;
o_747 = Arr();
on_748 = Call(glue_56, V.Undef, o_747);
F_749 = Arr(((V)(0D)), ((V)(0D)), ((V)(1D)));
sm_750 = (SEqS(k_690, "mod") ? 13D : 16D);
yb_751 = Add(by_691, ((V)(bH_693)));
BH_752 = Add(bh_692, ((V)(7D)));
span_753 = FnTup((V _arrowThis769, int _argc761, V a_767, V b_768, V _a765, V _a766, V[] _rest762) => {
return new Tup(((V)(Min(ToNum(a_767), ToNum(b_768)))), ((V)(Max(ToNum(a_767), ToNum(b_768)))));
}, 2, "", true);
back_754 = Fn((V _arrowThis780, int _argc770, V xa_776, V xb_777, V za_778, V zb_779, V[] _rest771) => {
V B_781 = default;
B_781 = Call(box_11, V.Undef, ((V)((ToNum(Add(xa_776, xb_777)) / 2D))), by_691, ((V)((ToNum(Add(za_778, zb_779)) / 2D))), ((V)((ToNum(xb_777) - ToNum(xa_776)))), BH_752, ((V)((ToNum(zb_779) - ToNum(za_778)))), GetC(P_745, "a", ref _ic[108]), NewObj(2).Put("r", ((V)(2D))).Put("soft", ((V)(1D))).V);
InvokeC(o_747, "push", ref _ic[109], B_781);
if (SEqS(k_690, "royal")) {
Call(on_748, V.Undef, B_781, Arr(Call(box_11, V.Undef, ((V)((ToNum(Add(xa_776, xb_777)) / 2D))), Add(by_691, BH_752), ((V)((ToNum(Add(za_778, zb_779)) / 2D))), ((V)((ToNum(xb_777) - ToNum(xa_776)))), ((V)(3D)), ((V)((ToNum(zb_779) - ToNum(za_778)))), GOLD_25, NewObj(1).Put("r", ((V)(1D))).V)));
}
if (SEqS(k_690, "retro")) {
Call(on_748, V.Undef, B_781, Arr(Call(box_11, V.Undef, ((V)((ToNum(Add(xa_776, xb_777)) / 2D))), Add(by_691, BH_752), ((V)((ToNum(Add(za_778, zb_779)) / 2D))), ((V)(Max(2D, ((ToNum(xb_777) - ToNum(xa_776)) - 6D)))), ((V)(1.4)), ((V)(Max(2D, ((ToNum(zb_779) - ToNum(za_778)) - 6D)))), CH_26, NewObj(1).Put("r", ((V)(1D))).V)));
}
if (SEqS(k_690, "candy")) {
Call(on_748, V.Undef, B_781, Call(spr_44, V.Undef, ((V)((ToNum(Add(xa_776, xb_777)) / 2D))), ((V)((ToNum(Add(by_691, BH_752)) - 2D))), ((V)((ToNum(Add(za_778, zb_779)) / 2D))), ((V)(Max(4D, ((ToNum(xb_777) - ToNum(xa_776)) - 8D)))), ((V)(Max(2D, ((ToNum(zb_779) - ToNum(za_778)) - 6D)))), ((V)(Max(2D, Round((Max((ToNum(xb_777) - ToNum(xa_776)), (ToNum(zb_779) - ToNum(za_778))) / 34D)))))));
}
return B_781;
return default;
}, 4, "", true);
@base_755 = Fn((V _arrowThis792, int _argc782, V xa_788, V xb_789, V za_790, V zb_791, V[] _rest783) => {
V B_793 = default;
B_793 = Call(box_11, V.Undef, ((V)((ToNum(Add(xa_788, xb_789)) / 2D))), by_691, ((V)((ToNum(Add(za_790, zb_791)) / 2D))), ((V)((ToNum(xb_789) - ToNum(xa_788)))), ((V)(bH_693)), ((V)((ToNum(zb_791) - ToNum(za_790)))), GetC(P_745, "aD", ref _ic[110]), NewObj(1).Put("r", ((V)(1D))).V);
InvokeC(o_747, "push", ref _ic[111], B_793);
return B_793;
return default;
}, 4, "", true);
seat_756 = Fn((V _arrowThis805, int _argc794, V xa_800, V xb_801, V za_802, V zb_803, V[] _rest795) => {
V col_804 = default;
col_804 = (_argc794 > 4 ? _rest795[0] : V.Undef);
return InvokeC(o_747, "push", ref _ic[113], Call(pillowY_18, V.Undef, ((V)((ToNum(Add(xa_800, xb_801)) / 2D))), yb_751, ((V)((ToNum(Add(za_802, zb_803)) / 2D))), ((V)(((ToNum(xb_801) - ToNum(xa_800)) - 1D))), ((V)(sm_750)), ((V)(((ToNum(zb_803) - ToNum(za_802)) - 1D))), (col_804 is var _t806 && Truthy(_t806) ? _t806 : GetC(P_745, "aL", ref _ic[112]))));
}, 5, "", true);
bcush_757 = Fn((V _arrowThis815, int _argc807, V xa_813, V xb_814, V _a811, V _a812, V[] _rest808) => {
double x_816 = 0;
double w_817 = 0;
V C_818 = default;
x_816 = (ToNum(Add(xa_813, xb_814)) / 2D);
w_817 = (ToNum(xb_814) - ToNum(xa_813));
C_818 = (SEqS(k_690, "mod") ? Call(box_11, V.Undef, ((V)(x_816)), yb_751, ((V)((((zB_707 + zC_708) / 2D) - 2D))), ((V)((w_817 - 4D))), ((V)(38D)), ((V)((BCd_699 - 4D))), GetC(P_745, "aL", ref _ic[114]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(3D))).V) : Call(pillowZ_19, V.Undef, ((V)(x_816)), yb_751, ((V)(((zB_707 + zC_708) / 2D))), ((V)((w_817 - 1D))), ((V)(44D)), ((V)(BCd_699)), GetC(P_745, "aL", ref _ic[115])));
InvokeC(o_747, "push", ref _ic[116], C_818);
return C_818;
return default;
}, 2, "", true);
scush_758 = Fn((V _arrowThis828, int _argc819, V xc_825, V za_826, V zb_827, V _a824, V[] _rest820) => {
return InvokeC(o_747, "push", ref _ic[119], (SEqS(k_690, "mod") ? Call(box_11, V.Undef, xc_825, yb_751, ((V)((ToNum(Add(za_826, zb_827)) / 2D))), ((V)((BCd_699 - 4D))), ((V)(38D)), ((V)(((ToNum(zb_827) - ToNum(za_826)) - 4D))), GetC(P_745, "aL", ref _ic[117]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(3D))).V) : CallT(rotS_41, V.Undef, Arr(Call(pillowZ_19, V.Undef, ((V)(0D)), yb_751, ((V)(0D)), ((V)(((ToNum(zb_827) - ToNum(za_826)) - 1D))), ((V)(44D)), ((V)(BCd_699)), GetC(P_745, "aL", ref _ic[118]))), ((V)((-90D))), xc_825, ((V)((ToNum(Add(za_826, zb_827)) / 2D)))).Get(0)));
}, 3, "", true);
arm_759 = Fn((V _arrowThis839, int _argc829, V xa_835, V xb_836, V za_837, V zb_838, V[] _rest830) => {
double x_840 = 0;
double z_841 = 0;
double w_842 = 0;
double d_843 = 0;
V A_844 = default;
x_840 = (ToNum(Add(xa_835, xb_836)) / 2D);
z_841 = (ToNum(Add(za_837, zb_838)) / 2D);
w_842 = (ToNum(xb_836) - ToNum(xa_835));
d_843 = (ToNum(zb_838) - ToNum(za_837));
A_844 = (SEqS(k_690, "candy") ? Call(ball_13, V.Undef, ((V)(x_840)), ((V)((ToNum(by_691) - 2D))), ((V)(z_841)), ((V)(20D)), GetC(P_745, "b", ref _ic[120]), NewObj(5).Put("sx", ((V)((w_842 / 40D)))).Put("sy", ((V)(1.05))).Put("sz", ((V)((d_843 / 40D)))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).V) : Call(slab_14, V.Undef, ((V)(x_840)), by_691, ((V)(z_841)), ((V)(w_842)), ((V)(aH_694)), ((V)(d_843)), GetC(P_745, "a", ref _ic[121]), NewObj(2).Put("r", ((V)((SEqS(k_690, "mod") ? 4D : 12D)))).Put("soft", ((V)(1D))).V));
InvokeC(o_747, "push", ref _ic[122], A_844);
return A_844;
return default;
}, 4, "", true);
if (!SEqS(k_690, "junk")) {
InvokeSpread(o_747, "push", new ArrBuilder().Spread(Call(rotS_41, V.Undef, Call(lg_42, V.Undef, k_690, P_745, ((V)(((ToNum(W_685) / 2D) - 20D))), ((V)(((SD_52 / 2D) - 10D))), ((V)(7D))), ((V)(0D)), ((V)(0D)), ((V)((((-ToNum(D_686)) / 2D) + (SD_52 / 2D)))))).V);
InvokeC(sides_688, "forEach", ref _ic[123], Fn((V _arrowThis852, int _argc845, V s_851, V _a848, V _a849, V _a850, V[] _rest846) => {
return InvokeSpread(o_747, "push", new ArrBuilder().Spread(Call(rotS_41, V.Undef, Call(lg_42, V.Undef, k_690, P_745, ((V)((((SD_52 - T_698) / 2D) - 8D))), ((V)(((wl_696 / 2D) + 2D))), ((V)(7D))), ((V)(0D)), ((V)((ToNum(s_851) * ((ToNum(W_685) / 2D) - ((SD_52 + T_698) / 2D))))), ((V)((wz_697 + 12D))))).V);
}, 1, "", true));
}
if (!(Truthy(hasL_695))) {
Call(arm_759, V.Undef, ((V)(((-ToNum(W_685)) / 2D))), ((V)((((-ToNum(W_685)) / 2D) + AW_700))), ((V)(z0_706)), ((V)(z1_709)));
}
MB_760 = InvokeC(mx_704, "map", ref _ic[127], Fn((V _arrowThis861, int _argc853, V x_859, V i_860, V _a857, V _a858, V[] _rest854) => {
double xa_862 = 0;
V xb_863 = default;
V B_864 = default;
V C_865 = default;
xa_862 = (ToNum(x_859) - (cw_703 / 2D));
xb_863 = Add(x_859, ((V)((cw_703 / 2D))));
Call(back_754, V.Undef, ((V)(xa_862)), xb_863, ((V)(z0_706)), ((V)(zB_707)));
B_864 = Call(@base_755, V.Undef, ((V)(xa_862)), xb_863, ((V)(zB_707)), ((V)(z1_709)));
C_865 = Call(bcush_757, V.Undef, ((V)(xa_862)), xb_863);
Call(seat_756, V.Undef, ((V)(xa_862)), xb_863, ((V)(zC_708)), ((V)(z1_709)), (Truthy(((SEqS(k_690, "junk") ? V.True : V.False) is var _t866 && !Truthy(_t866) ? _t866 : ((V)((ToNum(i_860) % 2D))))) ? GetC(P_745, "b", ref _ic[124]) : GetC(P_745, "aL", ref _ic[125])));
if (SEqS(k_690, "royal")) {
Call(on_748, V.Undef, C_865, InvokeC(Arr(((V)((-0.25))), ((V)(0.25))), "map", ref _ic[126], Fn((V _arrowThis874, int _argc867, V f_873, V _a870, V _a871, V _a872, V[] _rest868) => {
return Call(ball_13, V.Undef, Add(x_859, ((V)((cw_703 * ToNum(f_873))))), Add(by_691, ((V)(40D))), ((V)((zC_708 + 0.4))), ((V)(2.2)), GOLD_25, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.5))).V);
}, 1, "", true)), F_749);
}
return B_864;
return default;
}, 2, "", true));
InvokeC(sides_688, "forEach", ref _ic[128], Fn((V _arrowThis882, int _argc875, V s_881, V _a878, V _a879, V _a880, V[] _rest876) => {
V ca_883 = default;
V cb_884 = default;
V ba_885 = default;
V bb_886 = default;
V ka_887 = default;
V kb_888 = default;
double xs_889 = 0;
V A_890 = default;
{ Tup _t891 = CallT(span_753, V.Undef, ((V)((ToNum(s_881) * ((ToNum(W_685) / 2D) - SD_52)))), ((V)((ToNum(s_881) * (ToNum(W_685) / 2D))))).Listed();
ca_883 = _t891.Get(0);
cb_884 = _t891.Get(1);
}
{ Tup _t892 = CallT(span_753, V.Undef, ((V)((ToNum(s_881) * ((ToNum(W_685) / 2D) - SD_52)))), ((V)((ToNum(s_881) * ((ToNum(W_685) / 2D) - T_698))))).Listed();
ba_885 = _t892.Get(0);
bb_886 = _t892.Get(1);
}
{ Tup _t893 = CallT(span_753, V.Undef, ((V)((ToNum(s_881) * ((ToNum(W_685) / 2D) - SD_52)))), ((V)((ToNum(s_881) * (((ToNum(W_685) / 2D) - T_698) - BCd_699))))).Listed();
ka_887 = _t893.Get(0);
kb_888 = _t893.Get(1);
}
xs_889 = (ToNum(s_881) * (((ToNum(W_685) / 2D) - T_698) - (BCd_699 / 2D)));
Call(back_754, V.Undef, ca_883, cb_884, ((V)(z0_706)), ((V)(zB_707)));
CallSpread(back_754, V.Undef, new ArrBuilder().Spread(Call(span_753, V.Undef, ((V)((ToNum(s_881) * ((ToNum(W_685) / 2D) - T_698)))), ((V)((ToNum(s_881) * (ToNum(W_685) / 2D)))))).Add(((V)(zB_707))).Add(((V)(zA_710))).V);
Call(@base_755, V.Undef, ba_885, bb_886, ((V)(zB_707)), ((V)(z1_709)));
Call(@base_755, V.Undef, ba_885, bb_886, ((V)(z1_709)), ((V)(zA_710)));
Call(bcush_757, V.Undef, ka_887, kb_888);
A_890 = Call(arm_759, V.Undef, ca_883, cb_884, ((V)(zA_710)), ((V)((ToNum(D_686) / 2D))));
if (SEqS(k_690, "royal")) {
Call(on_748, V.Undef, A_890, Arr(Call(ball_13, V.Undef, ((V)((ToNum(s_881) * ((ToNum(W_685) / 2D) - (SD_52 / 2D))))), ((V)((ToNum(Add(by_691, ((V)(aH_694)))) - 2D))), ((V)(((ToNum(D_686) / 2D) - 12D))), ((V)(4D)), GOLD_25)));
}
return default;
}, 1, "", true));
if (SEqS(k_690, "junk")) {
InvokeC(Arr(Arr(((V)(((-ToNum(W_685)) * 0.18))), ((V)(16D)), ((V)(8D)), ((V)("#c9a85a"))), Arr(((V)((ToNum(W_685) * 0.1))), ((V)(12D)), ((V)(7D)), ((V)("#8fa8a0")))), "forEach", ref _ic[130], Fn((V _arrowThis909, int _argc894, V _a896, V _a897, V _a898, V _a899, V[] _rest895) => {
V j_910 = default;
double bd_911 = 0;
V x_902 = default;
V w_904 = default;
V h_906 = default;
V col_908 = default;
{ V _t900 = ListOf(_a896);
{ V _t901 = GetIdx(_t900, 0D);
x_902 = _t901; }
{ V _t903 = GetIdx(_t900, 1D);
w_904 = _t903; }
{ V _t905 = GetIdx(_t900, 2D);
h_906 = _t905; }
{ V _t907 = GetIdx(_t900, 3D);
col_908 = _t907; }
}
j_910 = ((V)(0D));
bd_911 = 1000000000D;
InvokeC(mx_704, "forEach", ref _ic[129], Fn((V _arrowThis920, int _argc912, V m_918, V i_919, V _a916, V _a917, V[] _rest913) => {
if ((System.Math.Abs((ToNum(m_918) - ToNum(x_902))) < bd_911)) {
bd_911 = System.Math.Abs((ToNum(m_918) - ToNum(x_902)));
j_910 = i_919;
}
return default;
}, 2, "", true));
Call(on_748, V.Undef, GetK(MB_760, j_910), Arr(Call(box_11, V.Undef, ((V)(Max((((ToNum(GetK(mx_704, j_910)) - (cw_703 / 2D)) + (ToNum(w_904) / 2D)) + 1D), Min(((ToNum(Add(GetK(mx_704, j_910), ((V)((cw_703 / 2D))))) - (ToNum(w_904) / 2D)) - 1D), ToNum(x_902))))), Add(by_691, ((V)(4D))), ((V)((z1_709 + 0.6))), w_904, h_906, ((V)(1D)), col_908, NewObj(1).Put("r", ((V)(1D))).V)), F_749);
return default;
}, 1, "", true));
}
return o_747;
return default;
}, 1, "build", true)).V;
return default;
}, 5, "", true);
lsofa_61 = Fn((V _arrowThis928, int _argc921, V S_927, V _a924, V _a925, V _a926, V[] _rest922) => {
return Call(sect_60, V.Undef, S_927, ((V)(270D)), ((V)(182D)), ((V)(2D)), Arr(((V)(1D))));
}, 1, "", true);
usofa_62 = Fn((V _arrowThis936, int _argc929, V S_935, V _a932, V _a933, V _a934, V[] _rest930) => {
return Call(sect_60, V.Undef, S_935, ((V)(330D)), ((V)(182D)), ((V)(2D)), Arr(((V)((-1D))), ((V)(1D))));
}, 1, "", true);
longSofa_63 = Fn((V _arrowThis944, int _argc937, V S_943, V _a940, V _a941, V _a942, V[] _rest938) => {
double n_945 = 0;
double len_946 = 0;
n_945 = Min(4D, ToNum((GetC(S_943, "n", ref _ic[131]) is var _t947 && Truthy(_t947) ? _t947 : ((V)(4D)))));
len_946 = ((n_945 * 50D) + 48D);
return NewObj(5).Put("w", ((V)(len_946))).Put("d", ((V)(90D))).Put("act", ((V)("sit"))).Put("seats", InvokeC(Call(seatXs_54, V.Undef, ((V)(len_946)), ((V)(n_945)), ((V)(1D)), ((V)(1D))), "map", ref _ic[133], Fn((V _arrowThis955, int _argc948, V x_954, V _a951, V _a952, V _a953, V[] _rest949) => {
return Call(sit_59, V.Undef, x_954, ((V)(12D)), ((V)(0D)), GetC(S_943, "k", ref _ic[132]));
}, 1, "", true))).Put("build", Fn((V _arrowThis963, int _argc956, V P_962, V _a959, V _a960, V _a961, V[] _rest957) => {
return Call(seg_57, V.Undef, S_943, P_962, ((V)(len_946)), ((V)(n_945)), ((V)(1D)), ((V)(1D)));
}, 1, "build", true)).V;
return default;
}, 1, "", true);
modEnd_64 = Fn((V _arrowThis971, int _argc964, V S_970, V _a967, V _a968, V _a969, V[] _rest965) => {
return NewObj(5).Put("w", ((V)(98D))).Put("d", ((V)(90D))).Put("act", ((V)("sit"))).Put("seats", Arr(Call(sit_59, V.Undef, ((V)(12D)), ((V)(12D)), ((V)(0D)), GetC(S_970, "k", ref _ic[134])))).Put("build", Fn((V _arrowThis979, int _argc972, V P_978, V _a975, V _a976, V _a977, V[] _rest973) => {
return Call(seg_57, V.Undef, S_970, P_978, ((V)(98D)), ((V)(1D)), ((V)(1D)), ((V)(0D)));
}, 1, "build", true)).V;
}, 1, "", true);
modMid_65 = Fn((V _arrowThis987, int _argc980, V S_986, V _a983, V _a984, V _a985, V[] _rest981) => {
return NewObj(5).Put("w", ((V)(74D))).Put("d", ((V)(90D))).Put("act", ((V)("sit"))).Put("seats", Arr(Call(sit_59, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), GetC(S_986, "k", ref _ic[135])))).Put("build", Fn((V _arrowThis995, int _argc988, V P_994, V _a991, V _a992, V _a993, V[] _rest989) => {
return Call(seg_57, V.Undef, S_986, P_994, ((V)(74D)), ((V)(1D)), ((V)(0D)), ((V)(0D)));
}, 1, "build", true)).V;
}, 1, "", true);
modCorner_66 = Fn((V _arrowThis1003, int _argc996, V S_1002, V _a999, V _a1000, V _a1001, V[] _rest997) => {
return NewObj(5).Put("w", ((V)(SD_52))).Put("d", ((V)(SD_52))).Put("act", ((V)("sit"))).Put("seats", Arr(Call(sit_59, V.Undef, ((V)((-6D))), ((V)(8D)), ((V)((-45D))), GetC(S_1002, "k", ref _ic[136])))).Put("build", Fn((V _arrowThis1011, int _argc1004, V P_1010, V _a1007, V _a1008, V _a1009, V[] _rest1005) => {
return Call(corner_58, V.Undef, S_1002, P_1010);
}, 1, "build", true)).V;
}, 1, "", true);
pit_67 = Fn((V _arrowThis1019, int _argc1012, V S_1018, V _a1015, V _a1016, V _a1017, V[] _rest1013) => {
V k_1020 = default;
double R_1021 = 0;
double Rz_1022 = 0;
double a0_1023 = 0;
double a1_1024 = 0;
double N_1025 = 0;
V by_1026 = default;
V ph_1027 = default;
k_1020 = GetC(S_1018, "k", ref _ic[137]);
R_1021 = 124D;
Rz_1022 = 100D;
a0_1023 = (System.Math.PI * 0.82);
a1_1024 = (System.Math.PI * 2.18);
N_1025 = 7D;
{ V _t1028 = Call(sty_55, V.Undef, k_1020);
if (_t1028.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1028));
{ V _t1029 = Get(_t1028, "by");
by_1026 = _t1029; } }
ph_1027 = InvokeC(Arr(((V)(0.92)), ((V)(1.18)), ((V)(1.5)), ((V)(1.82)), ((V)(2.08))), "map", ref _ic[138], Fn((V _arrowThis1037, int _argc1030, V f_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
return ((V)((ToNum(f_1036) * System.Math.PI)));
}, 1, "", true));
return NewObj(6).Put("w", ((V)((R_1021 * 2D)))).Put("d", ((V)((Rz_1022 * 2D)))).Put("round", ((V)(1D))).Put("act", ((V)("sit"))).Put("seats", InvokeC(ph_1027, "map", ref _ic[139], Fn((V _arrowThis1045, int _argc1038, V t_1044, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
return NewObj(4).Put("x", ((V)(((R_1021 - 30D) * FdLibm.Cos(ToNum(t_1044)))))).Put("z", ((V)(((Rz_1022 - 28D) * FdLibm.Sin(ToNum(t_1044)))))).Put("h", ((V)((ToNum(Call(sH_53, V.Undef, k_1020)) - 4D)))).Put("f", ((V)(((FdLibm.Atan2((-FdLibm.Cos(ToNum(t_1044))), (-FdLibm.Sin(ToNum(t_1044)))) * 180D) / System.Math.PI)))).V;
}, 1, "", true))).Put("build", Fn((V _arrowThis1053, int _argc1046, V P_1052, V _a1049, V _a1050, V _a1051, V[] _rest1047) => {
V o_1054 = default;
V on_1055 = default;
V TB_1056 = default;
o_1054 = Arr();
on_1055 = Call(glue_56, V.Undef, o_1054);
{
double i_1057 = 0;
i_1057 = 0D;
while (true) {
if (!((i_1057 < N_1025))) break;
double t0_1059 = 0;
double t1_1060 = 0;
t0_1059 = (a0_1023 + (((a1_1024 - a0_1023) * i_1057) / N_1025));
t1_1060 = (a0_1023 + (((a1_1024 - a0_1023) * (i_1057 + 1D)) / N_1025));
InvokeC(o_1054, "push", ref _ic[143], Call(arcW_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(R_1021)), ((V)(Rz_1022)), ((V)(42D)), Add(by_1026, ((V)(14D))), ((V)(t0_1059)), ((V)(t1_1060)), GetC(P_1052, "aD", ref _ic[140]), NewObj(1).Put("n", ((V)(3D))).V), Call(arcW_16, V.Undef, ((V)(0D)), Add(by_1026, ((V)(14D))), ((V)(0D)), ((V)(R_1021)), ((V)(Rz_1022)), ((V)(42D)), ((V)(10D)), ((V)((t0_1059 + 0.01))), ((V)((t1_1060 - 0.01))), GetC(P_1052, "aL", ref _ic[141]), NewObj(2).Put("n", ((V)(3D))).Put("soft", ((V)(1D))).V), Call(arcW_16, V.Undef, ((V)(0D)), Add(by_1026, ((V)(24D))), ((V)(0D)), ((V)(R_1021)), ((V)(Rz_1022)), ((V)(13D)), ((V)(28D)), ((V)(t0_1059)), ((V)(t1_1060)), GetC(P_1052, "a", ref _ic[142]), NewObj(1).Put("n", ((V)(3D))).V));
i_1057++;
}
}
TB_1056 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(34D)), ((V)(26D)), GetC(P_1052, "b", ref _ic[144]), NewObj(3).Put("rz", ((V)(26D))).Put("n", ((V)(18D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(22D)), ((V)(0D)), ((V)(1D))), Arr(((V)(26D)), ((V)(0D)), ((V)(0.85))))).V);
InvokeC(o_1054, "push", ref _ic[145], TB_1056);
if (SEqS(k_1020, "royal")) {
InvokeC(o_1054, "push", ref _ic[146], Call(arcW_16, V.Undef, ((V)(0D)), Add(by_1026, ((V)(52D))), ((V)(0D)), ((V)((R_1021 + 1D))), ((V)((Rz_1022 + 1D))), ((V)(4D)), ((V)(3D)), ((V)(a0_1023)), ((V)(a1_1024)), GOLD_25, NewObj(1).Put("n", ((V)(14D))).V));
Call(on_1055, V.Undef, TB_1056, Arr(Call(jewel_43, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(4D)), ((V)(6D)))));
}
if (SEqS(k_1020, "candy")) {
Call(on_1055, V.Undef, TB_1056, Call(spr_44, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(4D)), ((V)(40D)), ((V)(30D)), ((V)(6D))));
}
return o_1054;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "", true);
beanpile_68 = Fn((V _arrowThis1068, int _argc1061, V S_1067, V _a1064, V _a1065, V _a1066, V[] _rest1062) => {
V k_1069 = default;
V B_1070 = default;
k_1069 = GetC(S_1067, "k", ref _ic[147]);
B_1070 = Arr(Arr(((V)((-52D))), ((V)((-18D))), ((V)(32D))), Arr(((V)(44D)), ((V)((-24D))), ((V)(30D))), Arr(((V)((-6D))), ((V)(20D)), ((V)(28D))), Arr(((V)(62D)), ((V)(30D)), ((V)(24D))));
return NewObj(5).Put("w", ((V)(200D))).Put("d", ((V)(130D))).Put("act", ((V)("sit"))).Put("seats", InvokeC(B_1070, "map", ref _ic[148], Fn((V _arrowThis1084, int _argc1071, V _a1073, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
V x_1079 = default;
V z_1081 = default;
V r_1083 = default;
{ V _t1077 = ListOf(_a1073);
{ V _t1078 = GetIdx(_t1077, 0D);
x_1079 = _t1078; }
{ V _t1080 = GetIdx(_t1077, 1D);
z_1081 = _t1080; }
{ V _t1082 = GetIdx(_t1077, 2D);
r_1083 = _t1082; }
}
return NewObj(3).Put("x", x_1079).Put("z", Add(z_1081, ((V)(4D)))).Put("h", ((V)((ToNum(r_1083) * 0.95)))).V;
}, 1, "", true))).Put("build", Fn((V _arrowThis1092, int _argc1085, V P_1091, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
return InvokeC(InvokeC(B_1070, "map", ref _ic[153], Fn((V _arrowThis1107, int _argc1093, V _a1095, V i_1099, V _a1097, V _a1098, V[] _rest1094) => {
V x_1102 = default;
V z_1104 = default;
V r_1106 = default;
{ V _t1100 = ListOf(_a1095);
{ V _t1101 = GetIdx(_t1100, 0D);
x_1102 = _t1101; }
{ V _t1103 = GetIdx(_t1100, 1D);
z_1104 = _t1103; }
{ V _t1105 = GetIdx(_t1100, 2D);
r_1106 = _t1105; }
}
return Call(ball_13, V.Undef, x_1102, ((V)(0D)), z_1104, r_1106, (SEqS(k_1069, "candy") ? GetK(NE_24, GetK(Arr(((V)(0D)), ((V)(2D)), ((V)(4D)), ((V)(1D))), i_1099)) : GetK(Arr(GetC(P_1091, "a", ref _ic[149]), GetC(P_1091, "b", ref _ic[150]), GetC(P_1091, "aL", ref _ic[151]), GetC(P_1091, "w", ref _ic[152])), i_1099)), NewObj(4).Put("sy", ((V)(0.62))).Put("k", ((V)(7D))).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V);
}, 2, "", true)), "concat", ref _ic[154], (SEqS(k_1069, "junk") ? Arr(Call(box_11, V.Undef, ((V)((-40D))), ((V)(24D)), ((V)(10D)), ((V)(14D)), ((V)(8D)), ((V)(1D)), ((V)("#c9a85a")), NewObj(1).Put("r", ((V)(1D))).V)) : Arr()));
}, 1, "build", true)).V;
return default;
}, 1, "", true);
chaise_69 = Fn((V _arrowThis1115, int _argc1108, V S_1114, V _a1111, V _a1112, V _a1113, V[] _rest1109) => {
V k_1116 = default;
V by_1117 = default;
k_1116 = GetC(S_1114, "k", ref _ic[155]);
{ V _t1118 = Call(sty_55, V.Undef, k_1116);
if (_t1118.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1118));
{ V _t1119 = Get(_t1118, "by");
by_1117 = _t1119; } }
return NewObj(5).Put("w", ((V)(176D))).Put("d", ((V)(74D))).Put("act", ((V)("nap"))).Put("seats", Arr(NewObj(4).Put("x", ((V)(14D))).Put("z", ((V)(2D))).Put("h", ((V)(32D))).Put("k", ((V)("nap"))).V)).Put("build", Fn((V _arrowThis1127, int _argc1120, V P_1126, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
V o_1128 = default;
o_1128 = Arr();
if (!SEqS(k_1116, "junk")) {
InvokeSpread(o_1128, "push", new ArrBuilder().Spread(Call(lg_42, V.Undef, k_1116, P_1126, ((V)(76D)), ((V)(28D)), ((V)(8D)))).V);
}
InvokeC(o_1128, "push", ref _ic[160], Call(box_11, V.Undef, ((V)(0D)), by_1117, ((V)(0D)), ((V)(172D)), ((V)(14D)), ((V)(70D)), GetC(P_1126, "aD", ref _ic[156]), NewObj(2).Put("r", ((V)(10D))).Put("bev", ((V)(3D))).V), Call(pillowY_18, V.Undef, ((V)(6D)), Add(by_1117, ((V)(12D))), ((V)(0D)), ((V)(156D)), ((V)(14D)), ((V)(64D)), GetC(P_1126, "aL", ref _ic[157])), Call(slab_14, V.Undef, ((V)((-76D))), Add(by_1117, ((V)(4D))), ((V)(0D)), ((V)(24D)), ((V)(56D)), ((V)(72D)), GetC(P_1126, "a", ref _ic[158]), NewObj(2).Put("r", ((V)(14D))).Put("soft", ((V)(1D))).V), Call(pillowZ_19, V.Undef, ((V)((-56D))), Add(by_1117, ((V)(22D))), ((V)(0D)), ((V)(26D)), ((V)(26D)), ((V)(60D)), GetC(P_1126, "b", ref _ic[159])));
if (SEqS(k_1116, "royal")) {
InvokeSpread(o_1128, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)((ToNum(by_1117) - 1D))), ((V)(0D)), ((V)(176D)), ((V)(3D)), ((V)(74D)), GOLD_25, NewObj(1).Put("r", ((V)(10D))).V)).Spread(InvokeC(Arr(((V)((-40D))), ((V)(0D)), ((V)(40D))), "map", ref _ic[161], Fn((V _arrowThis1136, int _argc1129, V x_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
return Call(ball_13, V.Undef, x_1135, Add(by_1117, ((V)(26D))), ((V)(32D)), ((V)(2.4)), GOLD_25, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).V);
}
if (SEqS(k_1116, "junk")) {
InvokeSpread(o_1128, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)((-60D))), ((V)(0D)), ((V)(60D))), "map", ref _ic[162], Fn((V _arrowThis1144, int _argc1137, V x_1143, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
return Call(box_11, V.Undef, x_1143, ((V)(0D)), ((V)(0D)), ((V)(6D)), Add(by_1117, ((V)(6D))), ((V)(70D)), OLD_31, NewObj(1).Put("r", ((V)(1D))).V);
}, 1, "", true))).V);
}
return o_1128;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "", true);
tvGlow_70 = Fn((V _arrowThis1152, int _argc1145, V v_1151, V _a1148, V _a1149, V _a1150, V[] _rest1146) => {
return (SEqS(v_1151, "on") ? NewObj(3).Put("y", ((V)(76D))).Put("r", ((V)(70D))).Put("c", ((V)("url(#gNeon)"))).V : V.Null);
}, 1, "", true);
tvstand_71 = Fn((V _arrowThis1160, int _argc1153, V S_1159, V _a1156, V _a1157, V _a1158, V[] _rest1154) => {
return NewObj(7).Put("w", ((V)(150D))).Put("d", ((V)(56D))).Put("act", ((V)("watch"))).Put("anim", ((V)("tv"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(118D))).V).Put("glow", tvGlow_70).Put("build", Fn((V _arrowThis1169, int _argc1161, V P_1167, V v_1168, V _a1165, V _a1166, V[] _rest1162) => {
V k_1170 = default;
V on_1171 = default;
V o_1172 = default;
k_1170 = GetC(S_1159, "k", ref _ic[163]);
on_1171 = (SEqS(v_1168, "on") ? V.True : V.False);
o_1172 = Arr();
if (SEqS(k_1170, "junk")) {
InvokeSpread(o_1172, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(110D)), ((V)(34D)), ((V)(46D)), OLD_31, NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(23.4)), ((V)(104D)), ((V)(4D)), ((V)(1D)), Call(shade_21, V.Undef, OLD_31, ((V)(0.8))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(23.4)), ((V)(104D)), ((V)(4D)), ((V)(1D)), Call(shade_21, V.Undef, OLD_31, ((V)(0.8))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(34D)), ((V)((-2D))), ((V)(76D)), ((V)(58D)), ((V)(44D)), ((V)("#7a7066")), NewObj(2).Put("r", ((V)(8D))).Put("bev", ((V)(2D))).V)).Spread(Call(scr_46, V.Undef, ((V)((-6D))), ((V)(42D)), ((V)(20.6)), ((V)(52D)), ((V)(40D)), on_1171, GetC(P_1167, "b", ref _ic[164]))).Add(Call(box_11, V.Undef, ((V)(26D)), ((V)(46D)), ((V)(20.8)), ((V)(8D)), ((V)(30D)), ((V)(1D)), ((V)("#5a5048")), NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(ball_13, V.Undef, ((V)(26D)), ((V)(74D)), ((V)(21D)), ((V)(2.6)), ((V)("#c9a85a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).Add(Call(box_11, V.Undef, ((V)((-8D))), ((V)(92D)), ((V)((-2D))), ((V)(2D)), ((V)(24D)), ((V)(2D)), DK_29, NewObj(1).Put("yaw", ((V)(0.4))).V)).Add(Call(box_11, V.Undef, ((V)(8D)), ((V)(92D)), ((V)((-2D))), ((V)(2D)), ((V)(22D)), ((V)(2D)), DK_29)).Add(Call(ball_13, V.Undef, ((V)((-10D))), ((V)(114D)), ((V)((-2D))), ((V)(2.4)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).V);
return o_1172;
}
if (SEqS(k_1170, "cot")) {
InvokeSpread(o_1172, "push", new ArrBuilder().Spread(Call(lg_42, V.Undef, k_1170, P_1167, ((V)(62D)), ((V)(20D)), ((V)(8D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(140D)), ((V)(38D)), ((V)(50D)), GetC(P_1167, "w", ref _ic[165]), NewObj(2).Put("r", ((V)(4D))).Put("bev", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)((-34D))), ((V)(12D)), ((V)(25.4)), ((V)(62D)), ((V)(30D)), ((V)(1D)), Call(shade_21, V.Undef, GetC(P_1167, "w", ref _ic[166]), ((V)(0.9))), NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(box_11, V.Undef, ((V)(34D)), ((V)(12D)), ((V)(25.4)), ((V)(62D)), ((V)(30D)), ((V)(1D)), Call(shade_21, V.Undef, GetC(P_1167, "w", ref _ic[167]), ((V)(0.9))), NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(ball_13, V.Undef, ((V)((-6D))), ((V)(26D)), ((V)(26D)), ((V)(2D)), GOLD_25)).Add(Call(ball_13, V.Undef, ((V)(6D)), ((V)(26D)), ((V)(26D)), ((V)(2D)), GOLD_25)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(0D)), ((V)(20D)), ((V)(6D)), ((V)(14D)), Call(shade_21, V.Undef, GetC(P_1167, "w", ref _ic[168]), ((V)(0.7))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(104D)), ((V)(66D)), ((V)(8D)), Call(shade_21, V.Undef, GetC(P_1167, "w", ref _ic[169]), ((V)(0.78))), NewObj(1).Put("r", ((V)(4D))).V)).Spread(Call(scr_46, V.Undef, ((V)(0D)), ((V)(57D)), ((V)(4.4)), ((V)(92D)), ((V)(56D)), on_1171, GetC(P_1167, "b", ref _ic[170]))).Add(Call(ball_13, V.Undef, ((V)((-40D))), ((V)(46D)), ((V)(14D)), ((V)(8D)), LEAF_34, NewObj(1).Put("sy", ((V)(0.8))).V)).V);
return o_1172;
}
if (SEqS(k_1170, "retro")) {
InvokeSpread(o_1172, "push", new ArrBuilder().Spread(Call(lg_42, V.Undef, k_1170, P_1167, ((V)(60D)), ((V)(18D)), ((V)(16D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(140D)), ((V)(36D)), ((V)(48D)), GetC(P_1167, "a", ref _ic[171]), NewObj(2).Put("r", ((V)(10D))).Put("bev", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(42D)), ((V)(20D)), ((V)(24.4)), ((V)(44D)), ((V)(28D)), ((V)(0.8)), ((V)("#c9b48e")), NewObj(1).Put("r", ((V)(4D))).V)).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _ic[172], Fn((V _arrowThis1180, int _argc1173, V i_1179, V _a1176, V _a1177, V _a1178, V[] _rest1174) => {
return Call(box_11, V.Undef, ((V)(42D)), ((V)((23D + (ToNum(i_1179) * 6D)))), ((V)(25D)), ((V)(40D)), ((V)(1.4)), ((V)(0.4)), ((V)("#a88660")));
}, 1, "", true))).Add(Call(slab_14, V.Undef, ((V)((-14D))), ((V)(52D)), ((V)(0D)), ((V)(92D)), ((V)(66D)), ((V)(40D)), CR_27, NewObj(1).Put("r", ((V)(18D))).V)).Spread(Call(scr_46, V.Undef, ((V)((-14D))), ((V)(59D)), ((V)(20.4)), ((V)(74D)), ((V)(50D)), on_1171, GetC(P_1167, "b", ref _ic[173]))).Spread(InvokeC(Arr(((V)((-34D))), ((V)((-22D)))), "map", ref _ic[174], Fn((V _arrowThis1188, int _argc1181, V x_1187, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
return Call(box_11, V.Undef, x_1187, ((V)(118D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(2D)), CH_26, NewObj(1).Put("yaw", ((V)((LtN(x_1187, (-30D)) ? 0.5 : (-0.5))))).V);
}, 1, "", true))).V);
return o_1172;
}
if (SEqS(k_1170, "mod")) {
InvokeSpread(o_1172, "push", new ArrBuilder().Spread(Call(lg_42, V.Undef, k_1170, P_1167, ((V)(66D)), ((V)(18D)), ((V)(10D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(150D)), ((V)(26D)), ((V)(46D)), GetC(P_1167, "a", ref _ic[175]), NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(23.4)), ((V)(140D)), ((V)(18D)), ((V)(0.6)), Call(shade_21, V.Undef, GetC(P_1167, "a", ref _ic[176]), ((V)(0.9))), NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(36D)), ((V)((-6D))), ((V)(30D)), ((V)(4D)), ((V)(18D)), DK_29, NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-6D))), ((V)(6D)), ((V)(10D)), ((V)(4D)), DK_29)).Add(Call(slab_14, V.Undef, ((V)(0D)), ((V)(46D)), ((V)((-6D))), ((V)(136D)), ((V)(80D)), ((V)(4D)), ((V)("#24262c")), NewObj(1).Put("r", ((V)(3D))).V)).Spread(Call(scr_46, V.Undef, ((V)(0D)), ((V)(50D)), ((V)((-3.6))), ((V)(128D)), ((V)(72D)), on_1171, GetC(P_1167, "b", ref _ic[177]))).V);
return o_1172;
}
if (SEqS(k_1170, "candy")) {
InvokeSpread(o_1172, "push", new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(22D)), GetC(P_1167, "a", ref _ic[178]), NewObj(2).Put("rz", ((V)(26D))).Put("n", ((V)(20D))).V)).Spread(Call(drips_45, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(26D)), ((V)(110D)), CR_27, ((V)(7D)))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(56D)), ((V)(16D)), GetC(P_1167, "b", ref _ic[179]), NewObj(2).Put("rz", ((V)(22D))).Put("n", ((V)(20D))).V)).Spread(Call(spr_44, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(90D)), ((V)(20D)), ((V)(8D)))).Add(Call(slab_14, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(100D)), ((V)(70D)), ((V)(22D)), GetC(P_1167, "b", ref _ic[180]), NewObj(1).Put("r", ((V)(26D))).V)).Spread(Call(scr_46, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(11.4)), ((V)(80D)), ((V)(52D)), on_1171, GetC(P_1167, "a", ref _ic[181]))).Add(Call(ball_13, V.Undef, ((V)((-40D))), ((V)(104D)), ((V)(0D)), ((V)(9D)), GetC(P_1167, "a", ref _ic[182]))).Add(Call(ball_13, V.Undef, ((V)(40D)), ((V)(104D)), ((V)(0D)), ((V)(9D)), GetC(P_1167, "a", ref _ic[183]))).V);
return o_1172;
}
InvokeSpread(o_1172, "push", new ArrBuilder().Spread(Call(lg_42, V.Undef, k_1170, P_1167, ((V)(62D)), ((V)(20D)), ((V)(10D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(144D)), ((V)(40D)), ((V)(50D)), ((V)("#f4f1ea")), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(148D)), ((V)(3D)), ((V)(54D)), GOLD_25, NewObj(1).Put("r", ((V)(6D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(148D)), ((V)(3D)), ((V)(54D)), GOLD_25, NewObj(1).Put("r", ((V)(6D))).V)).Add(Call(jewel_43, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(26D)), ((V)(4D)))).Add(Call(slab_14, V.Undef, ((V)(0D)), ((V)(54D)), ((V)((-2D))), ((V)(116D)), ((V)(76D)), ((V)(8D)), GOLD_25, NewObj(1).Put("r", ((V)(6D))).V)).Spread(Call(scr_46, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(2.4)), ((V)(100D)), ((V)(62D)), on_1171, ((V)("#8f7bff")))).Add(Call(jewel_43, V.Undef, ((V)(0D)), ((V)(134D)), ((V)((-2D))), ((V)(6D)))).V);
return o_1172;
return default;
}, 2, "build", true)).V;
}, 1, "", true);
miniTV_72 = Fn((V _arrowThis1196, int _argc1189, V S_1195, V _a1192, V _a1193, V _a1194, V[] _rest1190) => {
return NewObj(8).Put("w", ((V)(48D))).Put("d", ((V)(36D))).Put("small", ((V)(1D))).Put("act", ((V)("watch"))).Put("anim", ((V)("tv"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(70D))).V).Put("glow", tvGlow_70).Put("build", Fn((V _arrowThis1205, int _argc1197, V P_1203, V v_1204, V _a1201, V _a1202, V[] _rest1198) => {
V k_1206 = default;
V on_1207 = default;
V c_1208 = default;
k_1206 = GetC(S_1195, "k", ref _ic[184]);
on_1207 = (SEqS(v_1204, "on") ? V.True : V.False);
c_1208 = (SEqS(k_1206, "junk") ? ((V)("#7a7066")) : (SEqS(k_1206, "royal") ? GOLD_25 : GetC(P_1203, "a", ref _ic[185])));
return new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(36D)), ((V)(32D)), c_1208, NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V)).Spread(Call(scr_46, V.Undef, ((V)((-4D))), ((V)(6D)), ((V)(16.2)), ((V)(28D)), ((V)(24D)), on_1207, GetC(P_1203, "b", ref _ic[186]))).Add(Call(ball_13, V.Undef, ((V)(14D)), ((V)(20D)), ((V)(16.4)), ((V)(2.2)), CR_27, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).Add(Call(ball_13, V.Undef, ((V)(14D)), ((V)(12D)), ((V)(16.4)), ((V)(2.2)), CR_27, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).Add(Call(box_11, V.Undef, ((V)((-6D))), ((V)(36D)), ((V)(0D)), ((V)(1.6)), ((V)(16D)), ((V)(1.6)), DK_29, NewObj(1).Put("yaw", ((V)(0.5))).V)).Add(Call(box_11, V.Undef, ((V)(6D)), ((V)(36D)), ((V)(0D)), ((V)(1.6)), ((V)(14D)), ((V)(1.6)), DK_29)).V;
return default;
}, 2, "build", true)).V;
}, 1, "", true);
wallTV_73 = Fn((V _arrowThis1216, int _argc1209, V S_1215, V _a1212, V _a1213, V _a1214, V[] _rest1210) => {
return NewObj(9).Put("w", ((V)(150D))).Put("d", ((V)(10D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(40D))).Put("act", ((V)("watch"))).Put("anim", ((V)("tv"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(150D))).V).Put("glow", tvGlow_70).Put("build", Fn((V _arrowThis1225, int _argc1217, V P_1223, V v_1224, V _a1221, V _a1222, V[] _rest1218) => {
V k_1226 = default;
V on_1227 = default;
V fc_1228 = default;
V o_1229 = default;
k_1226 = GetC(S_1215, "k", ref _ic[187]);
on_1227 = (SEqS(v_1224, "on") ? V.True : V.False);
fc_1228 = (SEqS(k_1226, "royal") ? GOLD_25 : (SEqS(k_1226, "candy") ? GetC(P_1223, "b", ref _ic[188]) : (SEqS(k_1226, "cot") ? Call(shade_21, V.Undef, GetC(P_1223, "w", ref _ic[189]), ((V)(0.8))) : (SEqS(k_1226, "retro") ? CR_27 : ((V)("#24262c"))))));
o_1229 = new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(20D)), ((V)((-4D))), ((V)(34D)), ((V)(34D)), ((V)(3D)), DK_29, NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(140D)), ((V)(80D)), ((V)(5D)), fc_1228, NewObj(1).Put("r", ((V)((SEqS(k_1226, "candy") ? 18D : (SEqS(k_1226, "retro") ? 12D : 4D))))).V)).Spread(Call(scr_46, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(3.8)), ((V)(128D)), ((V)(70D)), on_1227, GetC(P_1223, "a", ref _ic[190]))).V;
if (SEqS(k_1226, "royal")) {
InvokeC(o_1229, "push", ref _ic[191], Call(jewel_43, V.Undef, ((V)(0D)), ((V)(82D)), ((V)(1D)), ((V)(5D))));
}
if (SEqS(k_1226, "candy")) {
InvokeSpread(o_1229, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)((-50D))), ((V)((-20D))), ((V)(20D)), ((V)(50D))), "map", ref _ic[192], Fn((V _arrowThis1238, int _argc1230, V x_1236, V i_1237, V _a1234, V _a1235, V[] _rest1231) => {
return Call(ball_13, V.Undef, x_1236, ((V)(74D)), ((V)(3D)), ((V)(4D)), GetK(NE_24, i_1237));
}, 2, "", true))).V);
}
return o_1229;
return default;
}, 2, "build", true)).V;
}, 1, "", true);
projector_74 = Fn((V _arrowThis1246, int _argc1239, V S_1245, V _a1242, V _a1243, V _a1244, V[] _rest1240) => {
return NewObj(9).Put("w", ((V)(236D))).Put("d", ((V)(10D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(24D))).Put("act", ((V)("watch"))).Put("anim", ((V)("tv"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(170D))).V).Put("glow", Fn((V _arrowThis1254, int _argc1247, V v_1253, V _a1250, V _a1251, V _a1252, V[] _rest1248) => {
return (SEqS(v_1253, "on") ? NewObj(3).Put("y", ((V)(60D))).Put("r", ((V)(110D))).Put("c", ((V)("url(#gNeon)"))).V : V.Null);
}, 1, "glow", true)).Put("build", Fn((V _arrowThis1263, int _argc1255, V P_1261, V v_1262, V _a1259, V _a1260, V[] _rest1256) => {
V k_1264 = default;
V on_1265 = default;
V mt_1266 = default;
V o_1267 = default;
k_1264 = GetC(S_1245, "k", ref _ic[193]);
on_1265 = (SEqS(v_1262, "on") ? V.True : V.False);
mt_1266 = GetK(MT_37, k_1264);
o_1267 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(110D)), ((V)(2D)), ((V)(232D)), ((V)(9D)), ((V)(9D)), (SEqS(k_1264, "mod") ? DK_29 : mt_1266), NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(1D)), ((V)(214D)), ((V)(104D)), ((V)(1D)), ((V)("#f4f4f0")), NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(218D)), ((V)(5D)), ((V)(4D)), mt_1266, NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)((-10D))), ((V)(3D)), ((V)(3D)), ((V)(10D)), mt_1266, NewObj(1).Put("n", ((V)(6D))).V));
if (Truthy(on_1265)) {
InvokeSpread(o_1267, "push", new ArrBuilder().Spread(Call(scr_46, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(2.2)), ((V)(204D)), ((V)(96D)), (true ? V.True : V.False), GetC(P_1261, "b", ref _ic[194]))).V);
} else {
InvokeC(o_1267, "push", ref _ic[195], Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(1.8)), ((V)(200D)), ((V)(92D)), ((V)(0.4)), ((V)("#e8e8e2")), NewObj(1).Put("r", ((V)(2D))).V));
}
if (SEqS(k_1264, "retro")) {
InvokeSpread(o_1267, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)((-90D))), ((V)((-60D))), ((V)((-30D))), ((V)(0D)), ((V)(30D)), ((V)(60D)), ((V)(90D))), "map", ref _ic[196], Fn((V _arrowThis1276, int _argc1268, V x_1274, V i_1275, V _a1272, V _a1273, V[] _rest1269) => {
return Call(ball_13, V.Undef, x_1274, ((V)(118D)), ((V)(6D)), ((V)(3.5)), GetIdx(NE_24, (ToNum(i_1275) % 6D)), NewObj(3).Put("emit", ((V)(1D))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 2, "", true))).V);
}
if (SEqS(k_1264, "royal")) {
InvokeC(o_1267, "push", ref _ic[197], Call(slab_14, V.Undef, ((V)((-112D))), ((V)(0D)), ((V)(4D)), ((V)(12D)), ((V)(118D)), ((V)(4D)), ((V)("#7a2a3a")), NewObj(1).Put("r", ((V)(4D))).V), Call(slab_14, V.Undef, ((V)(112D)), ((V)(0D)), ((V)(4D)), ((V)(12D)), ((V)(118D)), ((V)(4D)), ((V)("#7a2a3a")), NewObj(1).Put("r", ((V)(4D))).V), Call(jewel_43, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(6D)), ((V)(5D))));
}
return o_1267;
return default;
}, 2, "build", true)).V;
}, 1, "", true);
SPB_75 = Fn((V _arrowThis1285, int _argc1277, V k_1283, V P_1284, V _a1281, V _a1282, V[] _rest1278) => {
return (SEqS(k_1283, "junk") ? ((V)("#5a5f6a")) : (SEqS(k_1283, "cot") ? GetC(P_1284, "w", ref _ic[198]) : (SEqS(k_1283, "retro") ? CR_27 : (SEqS(k_1283, "mod") ? ((V)("#2f2f3a")) : (SEqS(k_1283, "candy") ? GetC(P_1284, "a", ref _ic[199]) : ((V)("#f4f1ea")))))));
}, 2, "", true);
RING_76 = Fn((V _arrowThis1293, int _argc1286, V k_1292, V _a1289, V _a1290, V _a1291, V[] _rest1287) => {
return (SEqS(k_1292, "royal") ? GOLD_25 : ((V)((SEqS(k_1292, "candy") ? "#fff1a0" : (SEqS(k_1292, "retro") ? "#e2554a" : "#4fe0d0")))));
}, 1, "", true);
spk_77 = Fn((V _arrowThis1301, int _argc1294, V o_1300, V _a1297, V _a1298, V _a1299, V[] _rest1295) => {
return Object_assign(NewObj(5).Put("act", ((V)("party"))).Put("anim", ((V)("pulse"))).Put("party", ((V)(1D))).Put("bass", ((V)(1D))).Put("glow", Fn((V _arrowThis1309, int _argc1302, V v_1308, V _a1305, V _a1306, V _a1307, V[] _rest1303) => {
return (SEqS(v_1308, "on") ? NewObj(3).Put("y", ((V)(70D))).Put("r", ((V)(90D))).Put("c", ((V)("url(#gNeon)"))).V : V.Null);
}, 1, "glow", true)).V, o_1300);
}, 1, "", true);
spkTower_78 = Fn((V _arrowThis1317, int _argc1310, V S_1316, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
return Call(spk_77, V.Undef, NewObj(4).Put("w", ((V)(70D))).Put("d", ((V)(50D))).Put("pivot", Arr(((V)(0D)), ((V)(75D)), ((V)(24D)))).Put("build", Fn((V _arrowThis1326, int _argc1318, V P_1324, V v_1325, V _a1322, V _a1323, V[] _rest1319) => {
V k_1327 = default;
V on_1328 = default;
V b_1329 = default;
V rg_1330 = default;
V o_1331 = default;
k_1327 = GetC(S_1316, "k", ref _ic[200]);
on_1328 = (SEqS(v_1325, "on") ? V.True : V.False);
b_1329 = Call(SPB_75, V.Undef, k_1327, P_1324);
rg_1330 = Call(RING_76, V.Undef, k_1327);
o_1331 = Arr();
InvokeC(o_1331, "push", ref _ic[201], (SEqS(k_1327, "candy") ? Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(64D)), ((V)(150D)), ((V)(46D)), b_1329, NewObj(1).Put("r", ((V)(30D))).V) : Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(64D)), ((V)(150D)), ((V)(46D)), b_1329, NewObj(2).Put("r", ((V)((SEqS(k_1327, "retro") ? 14D : 6D)))).Put("bev", ((V)(2D))).V)));
InvokeSpread(o_1331, "push", new ArrBuilder().Spread(Call(cone_48, V.Undef, ((V)(0D)), ((V)(124D)), ((V)(23.2)), ((V)(11D)), ((V)("#3b3e46")), rg_1330, on_1328)).Spread(Call(cone_48, V.Undef, ((V)(0D)), ((V)(86D)), ((V)(23.2)), ((V)(19D)), ((V)("#3b3e46")), rg_1330, on_1328)).Spread(Call(cone_48, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(23.2)), ((V)(24D)), ((V)("#3b3e46")), rg_1330, on_1328)).V);
InvokeC(Arr(((V)((-29D))), ((V)(29D))), "forEach", ref _ic[203], Fn((V _arrowThis1339, int _argc1332, V x_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
return InvokeC(o_1331, "push", ref _ic[202], Call(box_11, V.Undef, x_1338, ((V)(6D)), ((V)(23.6)), ((V)(2.6)), ((V)(138D)), ((V)(0.6)), (Truthy(on_1328) ? GetIdx(NE_24, (GtN(x_1338, 0D) ? 4D : 0D)) : Call(shade_21, V.Undef, b_1329, ((V)(0.8)))), NewObj(1).Put("emit", ((V)((Truthy(on_1328) ? 1D : 0D)))).V));
}, 1, "", true));
if (SEqS(k_1327, "royal")) {
InvokeC(o_1331, "push", ref _ic[204], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(68D)), ((V)(4D)), ((V)(50D)), GOLD_25, NewObj(1).Put("r", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(146D)), ((V)(0D)), ((V)(68D)), ((V)(4D)), ((V)(50D)), GOLD_25, NewObj(1).Put("r", ((V)(6D))).V), Call(jewel_43, V.Undef, ((V)(0D)), ((V)(150D)), ((V)(0D)), ((V)(7D))));
}
if (SEqS(k_1327, "candy")) {
InvokeSpread(o_1331, "push", new ArrBuilder().Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(140D)), ((V)(0D)), ((V)(16D)), ((V)("#e2554a")))).Spread(Call(spr_44, V.Undef, ((V)(0D)), ((V)(150D)), ((V)(0D)), ((V)(30D)), ((V)(20D)), ((V)(5D)))).V);
}
if (SEqS(k_1327, "retro")) {
InvokeC(o_1331, "push", ref _ic[205], Call(box_11, V.Undef, ((V)(0D)), ((V)(146D)), ((V)(0D)), ((V)(66D)), ((V)(4D)), ((V)(48D)), CH_26, NewObj(1).Put("r", ((V)(8D))).V));
}
if (SEqS(k_1327, "junk")) {
InvokeC(o_1331, "push", ref _ic[206], Call(box_11, V.Undef, ((V)((-18D))), ((V)(102D)), ((V)(23.6)), ((V)(12D)), ((V)(8D)), ((V)(0.6)), ((V)("#c9a85a")), NewObj(1).Put("r", ((V)(1D))).V));
}
return o_1331;
return default;
}, 2, "build", true)).V);
}, 1, "", true);
spkWall_79 = Fn((V _arrowThis1347, int _argc1340, V S_1346, V _a1343, V _a1344, V _a1345, V[] _rest1341) => {
return Call(spk_77, V.Undef, NewObj(4).Put("w", ((V)(214D))).Put("d", ((V)(52D))).Put("pivot", Arr(((V)(0D)), ((V)(70D)), ((V)(26D)))).Put("build", Fn((V _arrowThis1356, int _argc1348, V P_1354, V v_1355, V _a1352, V _a1353, V[] _rest1349) => {
V k_1357 = default;
V on_1358 = default;
V b_1359 = default;
V rg_1360 = default;
V o_1361 = default;
k_1357 = GetC(S_1346, "k", ref _ic[207]);
on_1358 = (SEqS(v_1355, "on") ? V.True : V.False);
b_1359 = Call(SPB_75, V.Undef, k_1357, P_1354);
rg_1360 = Call(RING_76, V.Undef, k_1357);
o_1361 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(0D)), ((V)(1D))), "forEach", ref _ic[209], Fn((V _arrowThis1369, int _argc1362, V i_1368, V _a1365, V _a1366, V _a1367, V[] _rest1363) => {
return InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _ic[208], Fn((V _arrowThis1377, int _argc1370, V j_1376, V _a1373, V _a1374, V _a1375, V[] _rest1371) => {
double x_1378 = 0;
double y_1379 = 0;
V big_1380 = default;
x_1378 = (ToNum(i_1368) * 70D);
y_1379 = (ToNum(j_1376) * 72D);
big_1380 = (SEqN(j_1376, 0D) ? V.True : V.False);
InvokeSpread(o_1361, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(x_1378)), ((V)(y_1379)), ((V)(0D)), ((V)(68D)), ((V)(70D)), ((V)(48D)), (SEqS(k_1357, "junk") ? ((V)((NumTruthy((ToNum(Add(i_1368, j_1376)) % 2D)) ? "#b89a74" : "#a88660"))) : b_1359), NewObj(2).Put("r", ((V)(5D))).Put("bev", ((V)(2D))).V)).Spread(Call(cone_48, V.Undef, ((V)(x_1378)), ((V)((y_1379 + 35D))), ((V)(24.2)), ((V)((Truthy(big_1380) ? 26D : 18D))), ((V)("#3b3e46")), rg_1360, on_1358)).V);
if (!(Truthy(big_1380))) {
InvokeSpread(o_1361, "push", new ArrBuilder().Spread(Call(cone_48, V.Undef, ((V)((x_1378 + 22D))), ((V)((y_1379 + 58D))), ((V)(24.2)), ((V)(6D)), ((V)("#3b3e46")), rg_1360, on_1358)).V);
}
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(o_1361, "push", ref _ic[210], Call(box_11, V.Undef, ((V)(0D)), ((V)(144D)), ((V)(0D)), ((V)(206D)), ((V)(5D)), ((V)(48D)), (SEqS(k_1357, "royal") ? GOLD_25 : Call(shade_21, V.Undef, b_1359, ((V)(0.8)))), NewObj(1).Put("r", ((V)(3D))).V));
{
double i_1381 = 0;
i_1381 = 0D;
while (true) {
if (!((i_1381 < 9D))) break;
InvokeC(o_1361, "push", ref _ic[211], Call(ball_13, V.Undef, ((V)(((-96D) + (i_1381 * 24D)))), ((V)(149D)), ((V)(18D)), ((V)(3.4)), (Truthy(on_1358) ? GetIdx(NE_24, (i_1381 % 6D)) : ((V)("#6a6f78"))), NewObj(3).Put("emit", ((V)((Truthy(on_1358) ? 1D : 0D)))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
i_1381++;
}
}
if (SEqS(k_1357, "royal")) {
InvokeC(o_1361, "push", ref _ic[212], Call(jewel_43, V.Undef, ((V)(0D)), ((V)(150D)), ((V)(0D)), ((V)(8D))));
}
if (SEqS(k_1357, "junk")) {
InvokeC(o_1361, "push", ref _ic[213], Call(box_11, V.Undef, ((V)(70D)), ((V)(138D)), ((V)(0D)), ((V)(60D)), ((V)(6D)), ((V)(44D)), ((V)("#c9b48e")), NewObj(1).Put("r", ((V)(1D))).V));
}
return o_1361;
return default;
}, 2, "build", true)).V);
}, 1, "", true);
sub_80 = Fn((V _arrowThis1390, int _argc1383, V S_1389, V _a1386, V _a1387, V _a1388, V[] _rest1384) => {
return Call(spk_77, V.Undef, NewObj(5).Put("w", ((V)(104D))).Put("d", ((V)(92D))).Put("pivot", Arr(((V)(0D)), ((V)(48D)), ((V)(46D)))).Put("pk", ((V)(2.2))).Put("build", Fn((V _arrowThis1399, int _argc1391, V P_1397, V v_1398, V _a1395, V _a1396, V[] _rest1392) => {
V k_1400 = default;
V on_1401 = default;
V b_1402 = default;
V o_1403 = default;
k_1400 = GetC(S_1389, "k", ref _ic[214]);
on_1401 = (SEqS(v_1398, "on") ? V.True : V.False);
b_1402 = Call(SPB_75, V.Undef, k_1400, P_1397);
o_1403 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(98D)), ((V)(96D)), ((V)(88D)), b_1402, NewObj(2).Put("r", ((V)(9D))).Put("bev", ((V)(3D))).V), Call(disc_17, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(44D)), ((V)(42D)), ((V)(1.4)), Call(shade_21, V.Undef, b_1402, ((V)(0.7)))), Call(disc_17, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(45.2)), ((V)(38D)), ((V)(3D)), ((V)("#30333a")), NewObj(2).Put("top", ((V)(6D))).Put("part", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(48.6)), ((V)(15D)), ((V)(3D)), Call(RING_76, V.Undef, k_1400), NewObj(3).Put("part", ((V)(1D))).Put("emit", ((V)((Truthy(on_1401) ? 1D : 0D)))).Put("top", ((V)(2D))).V));
InvokeC(Arr(((V)((-36D))), ((V)(36D))), "forEach", ref _ic[216], Fn((V _arrowThis1411, int _argc1404, V x_1410, V _a1407, V _a1408, V _a1409, V[] _rest1405) => {
return InvokeC(o_1403, "push", ref _ic[215], Call(disc_17, V.Undef, x_1410, ((V)(12D)), ((V)(44.2)), ((V)(5D)), ((V)(1D)), ((V)("#1e2026"))));
}, 1, "", true));
if (SEqS(k_1400, "royal")) {
InvokeC(o_1403, "push", ref _ic[217], Call(prismZ_23, V.Undef, ((V)((-6D))), ((V)(6D)), Arr(Arr(((V)((-22D))), ((V)(96D))), Arr(((V)((-14D))), ((V)(118D))), Arr(((V)((-6D))), ((V)(104D))), Arr(((V)(0D)), ((V)(122D))), Arr(((V)(6D)), ((V)(104D))), Arr(((V)(14D)), ((V)(118D))), Arr(((V)(22D)), ((V)(96D)))), GOLD_25), Call(jewel_43, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(0D)), ((V)(4D))));
}
if (SEqS(k_1400, "candy")) {
InvokeSpread(o_1403, "push", new ArrBuilder().Spread(Call(drips_45, V.Undef, ((V)(0D)), ((V)(96D)), ((V)(44D)), ((V)(80D)), GetC(P_1397, "b", ref _ic[218]), ((V)(6D)))).V);
}
return o_1403;
return default;
}, 2, "build", true)).V);
}, 1, "", true);
smokeSpk_81 = Fn((V _arrowThis1419, int _argc1412, V S_1418, V _a1415, V _a1416, V _a1417, V[] _rest1413) => {
return Call(spk_77, V.Undef, NewObj(5).Put("w", ((V)(82D))).Put("d", ((V)(58D))).Put("pivot", Arr(((V)(0D)), ((V)(60D)), ((V)(26D)))).Put("smoke", ((V)(1D))).Put("build", Fn((V _arrowThis1428, int _argc1420, V P_1426, V v_1427, V _a1424, V _a1425, V[] _rest1421) => {
V k_1429 = default;
V on_1430 = default;
V b_1431 = default;
V rg_1432 = default;
V o_1433 = default;
k_1429 = GetC(S_1418, "k", ref _ic[219]);
on_1430 = (SEqS(v_1427, "on") ? V.True : V.False);
b_1431 = Call(SPB_75, V.Undef, k_1429, P_1426);
rg_1432 = Call(RING_76, V.Undef, k_1429);
o_1433 = new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(76D)), ((V)(120D)), ((V)(52D)), b_1431, NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V)).Spread(Call(cone_48, V.Undef, ((V)(0D)), ((V)(84D)), ((V)(26.2)), ((V)(18D)), ((V)("#3b3e46")), rg_1432, on_1430)).Spread(Call(cone_48, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(26.2)), ((V)(26D)), ((V)("#3b3e46")), rg_1432, on_1430)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(0D)), ((V)(66D)), ((V)(10D)), ((V)(40D)), DK_29, NewObj(1).Put("r", ((V)(3D))).V)).V;
{
double i_1434 = 0;
i_1434 = 0D;
while (true) {
if (!((i_1434 < 4D))) break;
InvokeC(o_1433, "push", ref _ic[220], Call(ball_13, V.Undef, ((V)(((-24D) + (i_1434 * 16D)))), ((V)(130D)), ((V)(6D)), ((V)(5.5)), (Truthy(on_1430) ? GetIdx(NE_24, ((i_1434 * 2D) % 6D)) : ((V)("#7a7f88"))), NewObj(4).Put("emit", ((V)((Truthy(on_1430) ? 1D : 0D)))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("part", ((V)(1D))).V));
i_1434++;
}
}
InvokeC(o_1433, "push", ref _ic[221], Call(cyl_12, V.Undef, ((V)((-30D))), ((V)(120D)), ((V)((-12D))), ((V)(5D)), ((V)(18D)), ((V)("#8a8f94")), NewObj(1).Put("n", ((V)(8D))).V), Call(ball_13, V.Undef, ((V)((-30D))), ((V)(138D)), ((V)((-12D))), ((V)(5D)), CR_27, NewObj(1).Put("sy", ((V)(0.8))).V));
if (SEqS(k_1429, "royal")) {
InvokeC(o_1433, "push", ref _ic[222], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(4D)), ((V)(56D)), GOLD_25, NewObj(1).Put("r", ((V)(6D))).V), Call(jewel_43, V.Undef, ((V)(0D)), ((V)(118D)), ((V)(26D)), ((V)(4D))));
}
return o_1433;
return default;
}, 2, "build", true)).V);
}, 1, "", true);
partyBox_82 = Fn((V _arrowThis1443, int _argc1436, V S_1442, V _a1439, V _a1440, V _a1441, V[] _rest1437) => {
return Call(spk_77, V.Undef, NewObj(4).Put("w", ((V)(96D))).Put("d", ((V)(62D))).Put("pivot", Arr(((V)(0D)), ((V)(50D)), ((V)(30D)))).Put("build", Fn((V _arrowThis1452, int _argc1444, V P_1450, V v_1451, V _a1448, V _a1449, V[] _rest1445) => {
V k_1453 = default;
V on_1454 = default;
V b_1455 = default;
V o_1456 = default;
k_1453 = GetC(S_1442, "k", ref _ic[223]);
on_1454 = (SEqS(v_1451, "on") ? V.True : V.False);
b_1455 = Call(SPB_75, V.Undef, k_1453, P_1450);
o_1456 = new ArrBuilder().Add(Call(ball_13, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(0D)), ((V)(9D)), DK_29, NewObj(1).Put("sy", ((V)(0.9))).V)).Add(Call(ball_13, V.Undef, ((V)(34D)), ((V)(0D)), ((V)(0D)), ((V)(9D)), DK_29, NewObj(1).Put("sy", ((V)(0.9))).V)).Add(Call(slab_14, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(92D)), ((V)(86D)), ((V)(56D)), b_1455, NewObj(1).Put("r", ((V)(22D))).V)).Add(Call(disc_17, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(28D)), ((V)(32D)), ((V)(1D)), (Truthy(on_1454) ? GetIdx(NE_24, 5D) : Call(shade_21, V.Undef, b_1455, ((V)(0.8)))), NewObj(2).Put("emit", ((V)((Truthy(on_1454) ? 1D : 0D)))).Put("part", ((V)(1D))).V)).Spread(Call(cone_48, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(29.2)), ((V)(26D)), ((V)("#30333a")), Call(RING_76, V.Undef, k_1453), on_1454)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(94D)), ((V)(0D)), ((V)(54D)), ((V)(6D)), ((V)(10D)), DK_29, NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(box_11, V.Undef, ((V)((-26D))), ((V)(86D)), ((V)(0D)), ((V)(4D)), ((V)(12D)), ((V)(6D)), DK_29)).Add(Call(box_11, V.Undef, ((V)(26D)), ((V)(86D)), ((V)(0D)), ((V)(4D)), ((V)(12D)), ((V)(6D)), DK_29)).V;
if (SEqS(k_1453, "candy")) {
InvokeSpread(o_1456, "push", new ArrBuilder().Spread(Call(spr_44, V.Undef, ((V)(0D)), ((V)(94D)), ((V)(0D)), ((V)(70D)), ((V)(30D)), ((V)(6D)))).V);
}
return o_1456;
return default;
}, 2, "build", true)).V);
}, 1, "", true);
tableLamp_83 = Fn((V _arrowThis1464, int _argc1457, V S_1463, V _a1460, V _a1461, V _a1462, V[] _rest1458) => {
return NewObj(6).Put("w", ((V)(34D))).Put("d", ((V)(34D))).Put("small", ((V)(1D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis1471, int _argc1465, V _a1467, V _a1468, V _a1469, V _a1470, V[] _rest1466) => {
return NewObj(2).Put("y", ((V)(52D))).Put("r", ((V)(54D))).V;
}, 0, "glow", true)).Put("build", FnTup((V _arrowThis1479, int _argc1472, V P_1478, V _a1475, V _a1476, V _a1477, V[] _rest1473) => {
V k_1480 = default;
k_1480 = GetC(S_1463, "k", ref _ic[224]);
if (SEqS(k_1480, "junk")) {
return new Tup(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(22D)), ((V)("#bfe0e4")), NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.6))))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(1.4)), ((V)(18D)), ((V)("#8a8f94")), NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(15D)), ((V)(18D)), ((V)("#e8dcc0")), NewObj(3).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.6))))).Put("emit", ((V)(1D))).V));
}
if (SEqS(k_1480, "cot")) {
return Tup.Of(Arr(Call(ball_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(11D)), GetC(P_1478, "a", ref _ic[225]), NewObj(1).Put("sy", ((V)(1.1))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(1.6)), ((V)(12D)), GetC(P_1478, "wD", ref _ic[226]), NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(17D)), ((V)(20D)), ((V)("#fff6dc")), NewObj(3).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.62))))).Put("emit", ((V)(1D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(17.4)), ((V)(2.4)), GetC(P_1478, "b", ref _ic[227]), NewObj(1).Put("n", ((V)(14D))).V)));
}
if (SEqS(k_1480, "retro")) {
return Tup.Of(Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(3D)), CH_26, NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(2D)), ((V)(26D)), CH_26, NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(16D)), ((V)(18D)), ((V)("#ffd23f")), NewObj(3).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))))).Put("emit", ((V)(1D))).V), Call(ball_13, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(3D)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
}
if (SEqS(k_1480, "mod")) {
return new Tup(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(14D)), DK_29, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.5))))).V), Call(ball_13, V.Undef, ((V)(0D)), ((V)(13D)), ((V)(0D)), ((V)(13D)), ((V)("#fff6dc")), NewObj(1).Put("emit", ((V)(1D))).V));
}
if (SEqS(k_1480, "candy")) {
return Tup.Of(new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(14D)), GetC(P_1478, "a", ref _ic[228]), NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(13D)), ((V)("#fff6dc")), NewObj(2).Put("sy", ((V)(0.8))).Put("emit", ((V)(1D))).V)).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(4D)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).Spread(Call(spr_44, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(14D)), ((V)(14D)), ((V)(4D)))).V);
}
return Tup.Of(new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(4D)), GOLD_25, NewObj(1).Put("n", ((V)(12D))).V)).Spread(InvokeC(Arr(((V)(8D)), ((V)(14D)), ((V)(20D))), "map", ref _ic[229], Fn((V _arrowThis1488, int _argc1481, V y_1487, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
return Call(ball_13, V.Undef, ((V)(0D)), y_1487, ((V)(0D)), ((V)(5D)), ((V)("#dff2fb")), NewObj(3).Put("emit", ((V)(1D))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V);
}, 1, "", true))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(1.6)), ((V)(8D)), GOLD_25, NewObj(1).Put("n", ((V)(6D))).V)).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(16D)), ((V)(18D)), ((V)("#7a1e2c")), NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.6))))).V)).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(16.4)), ((V)(2D)), GOLD_25, NewObj(1).Put("n", ((V)(14D))).V)).V);
return default;
}, 1, "build", true)).V;
}, 1, "", true);
sconce_84 = Fn((V _arrowThis1496, int _argc1489, V S_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
return NewObj(6).Put("w", ((V)(40D))).Put("d", ((V)(12D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(62D))).Put("glow", Fn((V _arrowThis1503, int _argc1497, V _a1499, V _a1500, V _a1501, V _a1502, V[] _rest1498) => {
return NewObj(2).Put("y", ((V)(22D))).Put("r", ((V)(50D))).V;
}, 0, "glow", true)).Put("build", FnTup((V _arrowThis1511, int _argc1504, V P_1510, V _a1507, V _a1508, V _a1509, V[] _rest1505) => {
V k_1512 = default;
V mt_1513 = default;
k_1512 = GetC(S_1495, "k", ref _ic[230]);
mt_1513 = GetK(MT_37, k_1512);
if (SEqS(k_1512, "mod")) {
return new Tup(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(90D)), ((V)(8D)), ((V)(6D)), DK_29, NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3.4)), ((V)(86D)), ((V)(4D)), ((V)(1D)), ((V)("#fff6dc")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V));
}
return Tup.Of(new ArrBuilder().Add(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(14D)), ((V)(26D)), ((V)(3D)), mt_1513, NewObj(1).Put("r", ((V)(6D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(4D)), ((V)(3D)), ((V)(3D)), ((V)(12D)), mt_1513)).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(10D)), ((V)(9D)), ((V)(14D)), (SEqS(k_1512, "candy") ? GetC(P_1510, "a", ref _ic[231]) : ((V)((SEqS(k_1512, "cot") ? "#fff6dc" : "#fff1c8")))), NewObj(3).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))))).Put("emit", ((V)(1D))).V)).Spread((SEqS(k_1512, "royal") ? Arr(Call(jewel_43, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(10D)), ((V)(3D)))) : Arr())).V);
return default;
}, 1, "build", true)).V;
}, 1, "", true);
lantern_85 = Fn((V _arrowThis1521, int _argc1514, V S_1520, V _a1517, V _a1518, V _a1519, V[] _rest1515) => {
return NewObj(5).Put("w", ((V)(44D))).Put("d", ((V)(44D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis1528, int _argc1522, V _a1524, V _a1525, V _a1526, V _a1527, V[] _rest1523) => {
return NewObj(2).Put("y", ((V)(120D))).Put("r", ((V)(80D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1536, int _argc1529, V P_1535, V _a1532, V _a1533, V _a1534, V[] _rest1530) => {
V k_1537 = default;
V mt_1538 = default;
k_1537 = GetC(S_1520, "k", ref _ic[232]);
mt_1538 = GetK(MT_37, k_1537);
if (SEqS(k_1537, "retro")) {
return new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(4D)), CH_26, NewObj(1).Put("n", ((V)(12D))).V)).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(1.8)), ((V)(112D)), CH_26, NewObj(1).Put("n", ((V)(6D))).V)).Spread(InvokeC(Arr(Arr(((V)((-14D))), ((V)(108D))), Arr(((V)(12D)), ((V)(124D))), Arr(((V)(0D)), ((V)(140D)))), "map", ref _ic[233], Fn((V _arrowThis1551, int _argc1539, V _a1541, V i_1545, V _a1543, V _a1544, V[] _rest1540) => {
V x_1548 = default;
V y_1550 = default;
{ V _t1546 = ListOf(_a1541);
{ V _t1547 = GetIdx(_t1546, 0D);
x_1548 = _t1547; }
{ V _t1549 = GetIdx(_t1546, 1D);
y_1550 = _t1549; }
}
return Call(ball_13, V.Undef, x_1548, y_1550, ((V)(0D)), ((V)(8D)), GetK(Arr(((V)("#ffd23f")), ((V)("#5cc8f0")), ((V)("#e2554a"))), i_1545), NewObj(1).Put("emit", ((V)(1D))).V);
}, 2, "", true))).Add(Call(cyl_12, V.Undef, ((V)((-6D))), ((V)(104D)), ((V)(0D)), ((V)(1D)), ((V)(10D)), CH_26, NewObj(1).Put("n", ((V)(4D))).V)).Add(Call(cyl_12, V.Undef, ((V)(6D)), ((V)(118D)), ((V)(0D)), ((V)(1D)), ((V)(10D)), CH_26, NewObj(1).Put("n", ((V)(4D))).V)).V;
}
return Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(4D)), mt_1538, NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(2D)), ((V)(104D)), (SEqS(k_1537, "cot") ? GetC(P_1535, "wD", ref _ic[234]) : mt_1538), NewObj(1).Put("n", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(108D)), ((V)(0D)), ((V)(22D)), ((V)(26D)), ((V)(22D)), ((V)("#fff2b8")), NewObj(2).Put("r", ((V)(3D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(106D)), ((V)(0D)), ((V)(26D)), ((V)(3D)), ((V)(26D)), mt_1538, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(134D)), ((V)(0D)), ((V)(26D)), ((V)(3D)), ((V)(26D)), mt_1538, NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(137D)), ((V)(0D)), ((V)(8D)), ((V)(6D)), mt_1538, NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.3))))).V));
return default;
}, 1, "build", true)).V;
}, 1, "", true);
neonSign_86 = Fn((V _arrowThis1559, int _argc1552, V S_1558, V _a1555, V _a1556, V _a1557, V[] _rest1553) => {
return NewObj(6).Put("w", ((V)(110D))).Put("d", ((V)(10D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(50D))).Put("glow", Fn((V _arrowThis1566, int _argc1560, V _a1562, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
return NewObj(3).Put("y", ((V)(30D))).Put("r", ((V)(70D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1574, int _argc1567, V P_1573, V _a1570, V _a1571, V _a1572, V[] _rest1568) => {
V k_1575 = default;
V o_1576 = default;
V c_1577 = default;
V st_1578 = default;
k_1575 = GetC(S_1558, "k", ref _ic[235]);
o_1576 = Arr(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(104D)), ((V)(62D)), ((V)(3D)), (SEqS(k_1575, "candy") ? ((V)("#3b2e5a")) : INK_33), NewObj(1).Put("r", ((V)(8D))).V));
c_1577 = ((V)((SEqS(k_1575, "candy") ? "#ffd23f" : "#4fe0d0")));
if (SEqS(k_1575, "candy")) {
{
double i_1579 = 0;
i_1579 = 0D;
while (true) {
if (!((i_1579 < 16D))) break;
double t_1581 = 0;
t_1581 = (((i_1579 / 16D) * System.Math.PI) * 2D);
InvokeC(o_1576, "push", ref _ic[236], Call(ball_13, V.Undef, ((V)(((-14D) + (16D * FdLibm.Cos(t_1581))))), ((V)(((34D + (16D * FdLibm.Sin(t_1581))) - 3D))), ((V)(2D)), ((V)(2.6)), GetIdx(NE_24, (i_1579 % 6D)), NewObj(3).Put("emit", ((V)(1D))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
i_1579++;
}
}
{
double i_1582 = 0;
i_1582 = 0D;
while (true) {
if (!((i_1582 < 5D))) break;
InvokeC(o_1576, "push", ref _ic[237], Call(ball_13, V.Undef, ((V)((-14D))), ((V)((6D + (i_1582 * 3D)))), ((V)(2D)), ((V)(2D)), WH_28, NewObj(3).Put("emit", ((V)(1D))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
i_1582++;
}
}
InvokeSpread(o_1576, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[238], Fn((V _arrowThis1591, int _argc1584, V i_1590, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
return Call(ball_13, V.Undef, ((V)((18D + (ToNum(i_1590) * 10D)))), ((V)(30D)), ((V)(2D)), ((V)(3D)), ((V)("#4fe0d0")), NewObj(3).Put("emit", ((V)(1D))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).V);
return o_1576;
}
st_1578 = Call(starP_40, V.Undef, ((V)(5D)), ((V)(22D)), ((V)(9D)));
{
double i_1592 = 0;
i_1592 = 0D;
while (true) {
if (!((i_1592 < 10D))) break;
V a_1594 = default;
V b_1595 = default;
a_1594 = GetIdx(st_1578, i_1592);
b_1595 = GetIdx(st_1578, ((i_1592 + 1D) % 10D));
{
double j_1596 = 0;
j_1596 = 0D;
while (true) {
if (!((j_1596 < 3D))) break;
double u_1598 = 0;
u_1598 = (j_1596 / 3D);
InvokeC(o_1576, "push", ref _ic[239], Call(ball_13, V.Undef, Add(Add(((V)((-24D))), GetIdx(a_1594, 0D)), ((V)(((ToNum(GetIdx(b_1595, 0D)) - ToNum(GetIdx(a_1594, 0D))) * u_1598)))), ((V)(((31D - ToNum(Add(GetIdx(a_1594, 1D), ((V)(((ToNum(GetIdx(b_1595, 1D)) - ToNum(GetIdx(a_1594, 1D))) * u_1598)))))) - 2.5))), ((V)(2D)), ((V)(2.2)), c_1577, NewObj(3).Put("emit", ((V)(1D))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
j_1596++;
}
}
i_1592++;
}
}
{
double i_1599 = 0;
i_1599 = 0D;
while (true) {
if (!((i_1599 < 6D))) break;
InvokeC(o_1576, "push", ref _ic[240], Call(ball_13, V.Undef, ((V)((14D + (i_1599 * 6D)))), ((V)((26D + (FdLibm.Sin((i_1599 * 1.4)) * 8D)))), ((V)(2D)), ((V)(2.2)), ((V)("#ffa940")), NewObj(3).Put("emit", ((V)(1D))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
i_1599++;
}
}
return o_1576;
return default;
}, 1, "build", true)).V;
}, 1, "", true);
mushLamp_87 = Fn((V _arrowThis1608, int _argc1601, V S_1607, V _a1604, V _a1605, V _a1606, V[] _rest1602) => {
return NewObj(5).Put("w", ((V)(56D))).Put("d", ((V)(56D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis1615, int _argc1609, V _a1611, V _a1612, V _a1613, V _a1614, V[] _rest1610) => {
return NewObj(2).Put("y", ((V)(40D))).Put("r", ((V)(70D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1623, int _argc1616, V P_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
return new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(40D)), CR_27, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(40D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(0D)), ((V)(30D)), ((V)("#fff6dc")), NewObj(2).Put("sy", ((V)(0.18))).Put("emit", ((V)(1D))).V)).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(30D)), GetC(P_1622, "a", ref _ic[241]), NewObj(1).Put("sy", ((V)(0.62))).V)).Spread(InvokeC(Arr(Arr(((V)((-14D))), ((V)(44D)), ((V)(18D))), Arr(((V)(12D)), ((V)(50D)), ((V)(16D))), Arr(((V)(0D)), ((V)(56D)), ((V)(4D))), Arr(((V)(22D)), ((V)(40D)), ((V)(10D)))), "map", ref _ic[242], Fn((V _arrowThis1637, int _argc1624, V _a1626, V _a1627, V _a1628, V _a1629, V[] _rest1625) => {
V x_1632 = default;
V y_1634 = default;
V z_1636 = default;
{ V _t1630 = ListOf(_a1626);
{ V _t1631 = GetIdx(_t1630, 0D);
x_1632 = _t1631; }
{ V _t1633 = GetIdx(_t1630, 1D);
y_1634 = _t1633; }
{ V _t1635 = GetIdx(_t1630, 2D);
z_1636 = _t1635; }
}
return Call(ball_13, V.Undef, x_1632, y_1634, z_1636, ((V)(4D)), WH_28, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).V;
}, 1, "build", true)).V;
}, 1, "", true);
leafB_88 = Fn((V _arrowThis1650, int _argc1638, V x_1644, V y_1645, V z_1646, V s_1647, V[] _rest1639) => {
V yaw_1648 = default;
V col_1649 = default;
yaw_1648 = (_argc1638 > 4 ? _rest1639[0] : V.Undef);
col_1649 = (_argc1638 > 5 ? _rest1639[1] : V.Undef);
return Call(ball_13, V.Undef, x_1644, y_1645, z_1646, ((V)((12D * ToNum(s_1647)))), col_1649, NewObj(6).Put("sx", ((V)(1.8))).Put("sy", ((V)(0.18))).Put("sz", ((V)(0.9))).Put("yaw", yaw_1648).Put("k", ((V)(3D))).Put("n", ((V)(12D))).V);
}, 6, "", true);
cactus_89 = Fn((V _arrowThis1658, int _argc1651, V S_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
return NewObj(4).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis1666, int _argc1659, V P_1665, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
return new ArrBuilder().Spread(Call(pot_47, V.Undef, GetC(S_1657, "k", ref _ic[243]), P_1665, ((V)(14D)), ((V)(18D)))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(9D)), ((V)(50D)), ((V)("#5fa556")), NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(44D)), ((V)(0D)), ((V)(1D))), Arr(((V)(50D)), ((V)(0D)), ((V)(0.5))))).V)).Add(Call(cyl_12, V.Undef, ((V)((-12D))), ((V)(34D)), ((V)(0D)), ((V)(4D)), ((V)(14D)), ((V)("#5fa556")), NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.4))))).V)).Add(Call(box_11, V.Undef, ((V)((-8D))), ((V)(34D)), ((V)(0D)), ((V)(8D)), ((V)(6D)), ((V)(6D)), ((V)("#5fa556")), NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(cyl_12, V.Undef, ((V)(11D)), ((V)(42D)), ((V)(0D)), ((V)(4D)), ((V)(12D)), ((V)("#5fa556")), NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.4))))).V)).Add(Call(box_11, V.Undef, ((V)(8D)), ((V)(40D)), ((V)(0D)), ((V)(7D)), ((V)(5D)), ((V)(6D)), ((V)("#5fa556")), NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(64D)), ((V)(0D)), ((V)(4.5)), ((V)((SEqS(GetC(S_1657, "k", ref _ic[244]), "retro") ? "#ffd23f" : "#ffa940"))), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).V;
}, 1, "build", true)).V;
}, 1, "", true);
monstera_90 = Fn((V _arrowThis1674, int _argc1667, V S_1673, V _a1670, V _a1671, V _a1672, V[] _rest1668) => {
return NewObj(4).Put("w", ((V)(70D))).Put("d", ((V)(70D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis1682, int _argc1675, V P_1681, V _a1678, V _a1679, V _a1680, V[] _rest1676) => {
V o_1683 = default;
o_1683 = new ArrBuilder().Spread(Call(pot_47, V.Undef, GetC(S_1673, "k", ref _ic[245]), P_1681, ((V)(22D)), ((V)(30D)))).V;
InvokeC(Arr(Arr(((V)(0D)), ((V)(60D)), ((V)(0D)), ((V)(1.3)), ((V)(0D))), Arr(((V)((-24D))), ((V)(52D)), ((V)(8D)), ((V)(1.1)), ((V)(0.6))), Arr(((V)(24D)), ((V)(54D)), ((V)(6D)), ((V)(1.1)), ((V)((-0.6)))), Arr(((V)((-14D))), ((V)(76D)), ((V)((-8D))), ((V)(1D)), ((V)(1.2))), Arr(((V)(16D)), ((V)(80D)), ((V)((-6D))), ((V)(1.05)), ((V)((-1.1)))), Arr(((V)(0D)), ((V)(92D)), ((V)(4D)), ((V)(0.9)), ((V)(0.2))), Arr(((V)((-30D))), ((V)(70D)), ((V)((-4D))), ((V)(0.85)), ((V)(2D)))), "forEach", ref _ic[247], Fn((V _arrowThis1702, int _argc1684, V _a1686, V i_1690, V _a1688, V _a1689, V[] _rest1685) => {
V x_1693 = default;
V y_1695 = default;
V z_1697 = default;
V s_1699 = default;
V a_1701 = default;
{ V _t1691 = ListOf(_a1686);
{ V _t1692 = GetIdx(_t1691, 0D);
x_1693 = _t1692; }
{ V _t1694 = GetIdx(_t1691, 1D);
y_1695 = _t1694; }
{ V _t1696 = GetIdx(_t1691, 2D);
z_1697 = _t1696; }
{ V _t1698 = GetIdx(_t1691, 3D);
s_1699 = _t1698; }
{ V _t1700 = GetIdx(_t1691, 4D);
a_1701 = _t1700; }
}
return InvokeC(o_1683, "push", ref _ic[246], Call(cyl_12, V.Undef, ((V)((ToNum(x_1693) * 0.4))), ((V)(28D)), ((V)((ToNum(z_1697) * 0.4))), ((V)(1.4)), ((V)((ToNum(y_1695) - 28D))), ((V)("#4a8a46")), NewObj(1).Put("n", ((V)(5D))).V), Call(leafB_88, V.Undef, x_1693, y_1695, z_1697, s_1699, a_1701, (NumTruthy((ToNum(i_1690) % 2D)) ? LEAF_34 : LEAF2_35)));
}, 2, "", true));
return o_1683;
return default;
}, 1, "build", true)).V;
}, 1, "", true);
sunflower_91 = Fn((V _arrowThis1710, int _argc1703, V S_1709, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
return NewObj(4).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis1718, int _argc1711, V P_1717, V _a1714, V _a1715, V _a1716, V[] _rest1712) => {
return new ArrBuilder().Spread(Call(pot_47, V.Undef, GetC(S_1709, "k", ref _ic[248]), P_1717, ((V)(13D)), ((V)(18D)))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(0D)), ((V)(1.8)), ((V)(76D)), ((V)("#4a8a46")), NewObj(1).Put("n", ((V)(6D))).V)).Add(Call(leafB_88, V.Undef, ((V)((-10D))), ((V)(46D)), ((V)(4D)), ((V)(0.7)), ((V)(0.4)), LEAF_34)).Add(Call(leafB_88, V.Undef, ((V)(10D)), ((V)(62D)), ((V)(2D)), ((V)(0.7)), ((V)((-0.4))), LEAF2_35)).Add(Call(disc_17, V.Undef, ((V)(0D)), ((V)(100D)), ((V)(4D)), ((V)(18D)), ((V)(2D)), ((V)("#ffd23f")), NewObj(1).Put("top", ((V)(1D))).V)).Add(Call(disc_17, V.Undef, ((V)(0D)), ((V)(100D)), ((V)(6D)), ((V)(9D)), ((V)(2D)), ((V)("#8a5a34")), NewObj(1).Put("top", ((V)(1D))).V)).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[249], Fn((V _arrowThis1726, int _argc1719, V i_1725, V _a1722, V _a1723, V _a1724, V[] _rest1720) => {
return Call(disc_17, V.Undef, ((V)(((-3D) + (ToNum(i_1725) * 3D)))), ((V)((102D - ((ToNum(i_1725) % 2D) * 3D)))), ((V)(8.2)), ((V)(1D)), ((V)(0.4)), ((V)("#5b3b22")));
}, 1, "", true))).V;
}, 1, "build", true)).V;
}, 1, "", true);
bonsai_92 = Fn((V _arrowThis1734, int _argc1727, V S_1733, V _a1730, V _a1731, V _a1732, V[] _rest1728) => {
return NewObj(4).Put("w", ((V)(46D))).Put("d", ((V)(30D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis1742, int _argc1735, V P_1741, V _a1738, V _a1739, V _a1740, V[] _rest1736) => {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(8D)), ((V)(28D)), ((V)((SEqS(GetC(S_1733, "k", ref _ic[250]), "royal") ? "#f4f1ea" : "#6a8ab0"))), NewObj(1).Put("r", ((V)(4D))).V), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(3D)), ((V)(20D)), ((V)("#8a5a34")), NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.8))))).V), Call(ball_13, V.Undef, ((V)((-10D))), ((V)(24D)), ((V)(0D)), ((V)(10D)), LEAF_34, NewObj(1).Put("sy", ((V)(0.6))).V), Call(ball_13, V.Undef, ((V)(10D)), ((V)(30D)), ((V)(2D)), ((V)(9D)), LEAF2_35, NewObj(1).Put("sy", ((V)(0.6))).V), Call(ball_13, V.Undef, ((V)(0D)), ((V)(34D)), ((V)((-2D))), ((V)(8D)), LEAF_34, NewObj(1).Put("sy", ((V)(0.6))).V));
}, 1, "build", true)).V;
}, 1, "", true);
flowerPot_93 = Fn((V _arrowThis1750, int _argc1743, V S_1749, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
return NewObj(4).Put("w", ((V)(46D))).Put("d", ((V)(46D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis1758, int _argc1751, V P_1757, V _a1754, V _a1755, V _a1756, V[] _rest1752) => {
V k_1759 = default;
V o_1760 = default;
k_1759 = GetC(S_1749, "k", ref _ic[251]);
o_1760 = new ArrBuilder().Spread(Call(pot_47, V.Undef, k_1759, P_1757, ((V)(16D)), ((V)(22D)))).V;
InvokeC(Arr(Arr(((V)((-8D))), ((V)(50D)), ((V)(2D))), Arr(((V)(8D)), ((V)(54D)), ((V)((-2D)))), Arr(((V)(0D)), ((V)(62D)), ((V)(4D))), Arr(((V)((-14D))), ((V)(42D)), ((V)((-4D)))), Arr(((V)(14D)), ((V)(44D)), ((V)(4D)))), "forEach", ref _ic[255], Fn((V _arrowThis1775, int _argc1761, V _a1763, V i_1767, V _a1765, V _a1766, V[] _rest1762) => {
V x_1770 = default;
V y_1772 = default;
V z_1774 = default;
{ V _t1768 = ListOf(_a1763);
{ V _t1769 = GetIdx(_t1768, 0D);
x_1770 = _t1769; }
{ V _t1771 = GetIdx(_t1768, 1D);
y_1772 = _t1771; }
{ V _t1773 = GetIdx(_t1768, 2D);
z_1774 = _t1773; }
}
InvokeC(o_1760, "push", ref _ic[252], Call(cyl_12, V.Undef, ((V)((ToNum(x_1770) * 0.5))), ((V)(20D)), ((V)((ToNum(z_1774) * 0.5))), ((V)(1.2)), ((V)((ToNum(y_1772) - 20D))), ((V)("#4a8a46")), NewObj(1).Put("n", ((V)(5D))).V));
if (SEqS(k_1759, "candy")) {
InvokeC(o_1760, "push", ref _ic[253], Call(disc_17, V.Undef, x_1770, y_1772, z_1774, ((V)(8D)), ((V)(2.4)), GetK(NE_24, i_1767), NewObj(1).Put("top", ((V)(1D))).V), Call(disc_17, V.Undef, x_1770, y_1772, Add(z_1774, ((V)(2.6))), ((V)(4D)), ((V)(0.6)), WH_28));
} else {
InvokeSpread(o_1760, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _ic[254], Fn((V _arrowThis1783, int _argc1776, V j_1782, V _a1779, V _a1780, V _a1781, V[] _rest1777) => {
return Call(ball_13, V.Undef, Add(x_1770, ((V)((4.5 * FdLibm.Cos((ToNum(j_1782) * 1.26)))))), ((V)((ToNum(y_1772) - 3D))), Add(z_1774, ((V)((4.5 * FdLibm.Sin((ToNum(j_1782) * 1.26)))))), ((V)(3.6)), (SEqS(k_1759, "royal") ? GetIdx(Arr(((V)("#f4f1ea")), ((V)("#7a1e2c"))), (ToNum(i_1767) % 2D)) : GetIdx(RB6_36, (ToNum(Add(i_1767, ((V)(1D)))) % 6D))), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).Add(Call(ball_13, V.Undef, x_1770, ((V)((ToNum(y_1772) - 2D))), z_1774, ((V)(2.6)), ((V)("#ffd23f")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).V);
}
return default;
}, 2, "", true));
InvokeC(o_1760, "push", ref _ic[256], Call(leafB_88, V.Undef, ((V)((-10D))), ((V)(26D)), ((V)(6D)), ((V)(0.6)), ((V)(0.6)), LEAF_34), Call(leafB_88, V.Undef, ((V)(10D)), ((V)(26D)), ((V)((-4D))), ((V)(0.6)), ((V)((-0.6))), LEAF2_35));
return o_1760;
return default;
}, 1, "build", true)).V;
}, 1, "", true);
pottedPalm_94 = Fn((V _arrowThis1791, int _argc1784, V S_1790, V _a1787, V _a1788, V _a1789, V[] _rest1785) => {
return NewObj(4).Put("w", ((V)(70D))).Put("d", ((V)(70D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis1799, int _argc1792, V P_1798, V _a1795, V _a1796, V _a1797, V[] _rest1793) => {
V o_1800 = default;
o_1800 = new ArrBuilder().Spread(Call(pot_47, V.Undef, GetC(S_1790, "k", ref _ic[257]), P_1798, ((V)(22D)), ((V)(28D)))).V;
{
double i_1801 = 0;
i_1801 = 0D;
while (true) {
if (!((i_1801 < 5D))) break;
InvokeC(o_1800, "push", ref _ic[258], Call(cyl_12, V.Undef, ((V)(0D)), ((V)((28D + (i_1801 * 16D)))), ((V)(0D)), ((V)((6D - (i_1801 * 0.4)))), ((V)(16D)), ((V)((NumTruthy((i_1801 % 2D)) ? "#a8804a" : "#b8925a"))), NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.15))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.9))))).V));
i_1801++;
}
}
{
double i_1803 = 0;
i_1803 = 0D;
while (true) {
if (!((i_1803 < 7D))) break;
double a_1805 = 0;
a_1805 = (((i_1803 / 7D) * System.Math.PI) * 2D);
InvokeC(o_1800, "push", ref _ic[259], Call(ball_13, V.Undef, ((V)((30D * FdLibm.Cos(a_1805)))), ((V)((98D - ((i_1803 % 2D) * 8D)))), ((V)((20D * FdLibm.Sin(a_1805)))), ((V)(16D)), (NumTruthy((i_1803 % 2D)) ? LEAF_34 : LEAF2_35), NewObj(6).Put("sx", ((V)(2D))).Put("sy", ((V)(0.16))).Put("sz", ((V)(0.6))).Put("yaw", ((V)((-a_1805)))).Put("k", ((V)(3D))).Put("n", ((V)(12D))).V));
i_1803++;
}
}
InvokeC(o_1800, "push", ref _ic[260], Call(ball_13, V.Undef, ((V)(0D)), ((V)(104D)), ((V)(0D)), ((V)(7D)), LEAF2_35));
return o_1800;
return default;
}, 1, "build", true)).V;
}, 1, "", true);
succulent_95 = Fn((V _arrowThis1813, int _argc1806, V S_1812, V _a1809, V _a1810, V _a1811, V[] _rest1807) => {
return NewObj(5).Put("w", ((V)(30D))).Put("d", ((V)(30D))).Put("small", ((V)(1D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis1821, int _argc1814, V P_1820, V _a1817, V _a1818, V _a1819, V[] _rest1815) => {
return new ArrBuilder().Spread(Call(pot_47, V.Undef, GetC(S_1812, "k", ref _ic[261]), P_1820, ((V)(10D)), ((V)(12D)))).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D)), ((V)(6D))), "map", ref _ic[262], Fn((V _arrowThis1829, int _argc1822, V i_1828, V _a1825, V _a1826, V _a1827, V[] _rest1823) => {
return Call(ball_13, V.Undef, ((V)((6D * FdLibm.Cos((ToNum(i_1828) * 0.9))))), ((V)((12D + ((ToNum(i_1828) % 2D) * 2D)))), ((V)((6D * FdLibm.Sin((ToNum(i_1828) * 0.9))))), ((V)(4.5)), ((V)((NumTruthy((ToNum(i_1828) % 2D)) ? "#8fc9a0" : "#a8d8b0"))), NewObj(3).Put("sy", ((V)(0.9))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V);
}, 1, "", true))).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(0D)), ((V)(4D)), ((V)("#c8e8c0")), NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)).V;
}, 1, "build", true)).V;
}, 1, "", true);
tankSmall_96 = Fn((V _arrowThis1837, int _argc1830, V S_1836, V _a1833, V _a1834, V _a1835, V[] _rest1831) => {
return NewObj(6).Put("w", ((V)(46D))).Put("d", ((V)(40D))).Put("small", ((V)(1D))).Put("round", ((V)(1D))).Put("anim", ((V)("fish"))).Put("build", Fn((V _arrowThis1845, int _argc1838, V P_1844, V _a1841, V _a1842, V _a1843, V[] _rest1839) => {
return new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(4D)), (SEqS(GetC(S_1836, "k", ref _ic[263]), "royal") ? GOLD_25 : ((V)("#d8d4cc"))), NewObj(1).Put("n", ((V)(12D))).V)).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(20D)), ((V)("#bfe8f6")), NewObj(2).Put("sy", ((V)(0.92))).Put("emit", ((V)(1D))).V)).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(13D)), ((V)(4D)), ((V)("#e8cf8a")), NewObj(1).Put("n", ((V)(12D))).V)).Add(Call(ball_13, V.Undef, ((V)((-8D))), ((V)(8D)), ((V)(4D)), ((V)(4D)), LEAF_34, NewObj(3).Put("sy", ((V)(2.2))).Put("k", ((V)(4D))).Put("n", ((V)(8D))).V)).Spread(Call(fish_49, V.Undef, ((V)(2D)), ((V)(18D)), ((V)(10D)), ((V)(1D)), (SEqS(GetC(S_1836, "k", ref _ic[264]), "candy") ? GetIdx(NE_24, 1D) : ((V)("#ffa940"))))).V;
}, 1, "build", true)).V;
}, 1, "", true);
aquaBig_97 = Fn((V _arrowThis1853, int _argc1846, V S_1852, V _a1849, V _a1850, V _a1851, V[] _rest1847) => {
return NewObj(4).Put("w", ((V)(150D))).Put("d", ((V)(56D))).Put("anim", ((V)("fish"))).Put("build", Fn((V _arrowThis1861, int _argc1854, V P_1860, V _a1857, V _a1858, V _a1859, V[] _rest1855) => {
V k_1862 = default;
V c_1863 = default;
V o_1864 = default;
k_1862 = GetC(S_1852, "k", ref _ic[265]);
c_1863 = Call(FR_38, V.Undef, k_1862, P_1860);
o_1864 = Arr();
Invoke(o_1864, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(146D)), ((V)(44D)), ((V)(52D)), c_1863, NewObj(2).Put("r", ((V)(4D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)((-36D))), ((V)(6D)), ((V)(26.4)), ((V)(64D)), ((V)(32D)), ((V)(1D)), Call(shade_21, V.Undef, c_1863, ((V)(0.9))), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(36D)), ((V)(6D)), ((V)(26.4)), ((V)(64D)), ((V)(32D)), ((V)(1D)), Call(shade_21, V.Undef, c_1863, ((V)(0.9))), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(140D)), ((V)(66D)), ((V)(46D)), ((V)("#8fd8f2")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(140D)), ((V)(8D)), ((V)(46D)), ((V)("#e8cf8a")), NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(110D)), ((V)(0D)), ((V)(146D)), ((V)(6D)), ((V)(52D)), (SEqS(k_1862, "royal") ? GOLD_25 : Call(shade_21, V.Undef, c_1863, ((V)(0.85)))), NewObj(1).Put("r", ((V)(3D))).V));
InvokeC(Arr(Arr(((V)((-52D))), ((V)(4D))), Arr(((V)((-38D))), ((V)((-6D)))), Arr(((V)(44D)), ((V)(2D))), Arr(((V)(56D)), ((V)((-8D))))), "forEach", ref _ic[267], Fn((V _arrowThis1877, int _argc1865, V _a1867, V i_1871, V _a1869, V _a1870, V[] _rest1866) => {
V x_1874 = default;
V z_1876 = default;
{ V _t1872 = ListOf(_a1867);
{ V _t1873 = GetIdx(_t1872, 0D);
x_1874 = _t1873; }
{ V _t1875 = GetIdx(_t1872, 1D);
z_1876 = _t1875; }
}
return InvokeC(o_1864, "push", ref _ic[266], Call(ball_13, V.Undef, x_1874, ((V)(52D)), z_1876, ((V)(6D)), (NumTruthy((ToNum(i_1871) % 2D)) ? LEAF_34 : LEAF2_35), NewObj(3).Put("sy", ((V)(3.2))).Put("k", ((V)(4D))).Put("n", ((V)(8D))).V));
}, 2, "", true));
InvokeC(o_1864, "push", ref _ic[268], Call(ball_13, V.Undef, ((V)(10D)), ((V)(52D)), ((V)((-8D))), ((V)(8D)), ((V)("#c9a86a")), NewObj(1).Put("sy", ((V)(0.7))).V), Call(box_11, V.Undef, ((V)(18D)), ((V)(52D)), ((V)((-10D))), ((V)(14D)), ((V)(12D)), ((V)(8D)), ((V)("#b8925a")), NewObj(1).Put("r", ((V)(2D))).V));
InvokeSpread(o_1864, "push", new ArrBuilder().Spread(Call(fish_49, V.Undef, ((V)((-24D))), ((V)(78D)), ((V)(24D)), ((V)(1.2)), ((V)("#ffa940")))).Spread(Call(fish_49, V.Undef, ((V)(20D)), ((V)(66D)), ((V)(24D)), ((V)(1D)), ((V)("#5cc8f0")))).Spread(Call(fish_49, V.Undef, ((V)((-4D))), ((V)(92D)), ((V)(24D)), ((V)(0.9)), ((V)("#ffd23f")))).Spread(Call(fish_49, V.Undef, ((V)(34D)), ((V)(86D)), ((V)(24D)), ((V)(0.8)), (SEqS(k_1862, "royal") ? GOLD_25 : ((V)("#8f7bff"))))).V);
if (SEqS(k_1862, "royal")) {
InvokeC(o_1864, "push", ref _ic[269], Call(jewel_43, V.Undef, ((V)(0D)), ((V)(116D)), ((V)(0D)), ((V)(6D))));
}
return o_1864;
return default;
}, 1, "build", true)).V;
}, 1, "", true);
aquaCol_98 = Fn((V _arrowThis1885, int _argc1878, V S_1884, V _a1881, V _a1882, V _a1883, V[] _rest1879) => {
return NewObj(5).Put("w", ((V)(60D))).Put("d", ((V)(60D))).Put("round", ((V)(1D))).Put("anim", ((V)("fish"))).Put("build", Fn((V _arrowThis1893, int _argc1886, V P_1892, V _a1889, V _a1890, V _a1891, V[] _rest1887) => {
return new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(14D)), GetC(P_1892, "b", ref _ic[270]), NewObj(1).Put("n", ((V)(16D))).V)).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(22D)), ((V)(104D)), ((V)("#9fdcf4")), NewObj(2).Put("n", ((V)(18D))).Put("emit", ((V)(1D))).V)).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(22D)), ((V)(8D)), ((V)("#fff1a0")), NewObj(1).Put("n", ((V)(18D))).V)).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(118D)), ((V)(0D)), ((V)(26D)), ((V)(10D)), GetC(P_1892, "b", ref _ic[271]), NewObj(1).Put("n", ((V)(16D))).V)).Spread(Call(spr_44, V.Undef, ((V)(0D)), ((V)(128D)), ((V)(0D)), ((V)(30D)), ((V)(30D)), ((V)(6D)))).Spread(Call(fish_49, V.Undef, ((V)((-4D))), ((V)(50D)), ((V)(20D)), ((V)(1D)), GetIdx(NE_24, 0D))).Spread(Call(fish_49, V.Undef, ((V)(4D)), ((V)(80D)), ((V)(20D)), ((V)(0.9)), GetIdx(NE_24, 3D))).Spread(Call(fish_49, V.Undef, ((V)((-2D))), ((V)(100D)), ((V)(20D)), ((V)(0.8)), GetIdx(NE_24, 4D))).V;
}, 1, "build", true)).V;
}, 1, "", true);
pinball_99 = Fn((V _arrowThis1901, int _argc1894, V S_1900, V _a1897, V _a1898, V _a1899, V[] _rest1895) => {
return NewObj(5).Put("w", ((V)(76D))).Put("d", ((V)(128D))).Put("act", ((V)("play"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(80D))).V).Put("build", Fn((V _arrowThis1909, int _argc1902, V P_1908, V _a1905, V _a1906, V _a1907, V[] _rest1903) => {
V k_1910 = default;
V b_1911 = default;
V o_1912 = default;
k_1910 = GetC(S_1900, "k", ref _ic[272]);
b_1911 = Call(FR_38, V.Undef, k_1910, P_1908);
o_1912 = new ArrBuilder().Spread(Call(lg_42, V.Undef, k_1910, P_1908, ((V)(30D)), ((V)(52D)), ((V)(38D)), ((V)(3D)))).V;
InvokeC(o_1912, "push", ref _ic[274], Call(prism_22, V.Undef, ((V)((-34D))), ((V)(34D)), Arr(Arr(((V)((-60D))), ((V)(38D))), Arr(((V)(60D)), ((V)(50D))), Arr(((V)(60D)), ((V)(58D))), Arr(((V)((-60D))), ((V)(46D)))), b_1911), Call(prism_22, V.Undef, ((V)((-30D))), ((V)(30D)), Arr(Arr(((V)((-56D))), ((V)(46.4))), Arr(((V)(56D)), ((V)(58.4))), Arr(((V)(56D)), ((V)(59.4))), Arr(((V)((-56D))), ((V)(47.4)))), (SEqS(k_1910, "candy") ? GetC(P_1908, "a", ref _ic[273]) : ((V)("#2b4a8a"))), NewObj(1).Put("emit", ((V)(1D))).V));
InvokeC(Arr(Arr(((V)((-12D))), ((V)((-30D)))), Arr(((V)(12D)), ((V)((-24D)))), Arr(((V)(0D)), ((V)((-6D))))), "forEach", ref _ic[276], Fn((V _arrowThis1925, int _argc1913, V _a1915, V i_1919, V _a1917, V _a1918, V[] _rest1914) => {
V x_1922 = default;
V z_1924 = default;
{ V _t1920 = ListOf(_a1915);
{ V _t1921 = GetIdx(_t1920, 0D);
x_1922 = _t1921; }
{ V _t1923 = GetIdx(_t1920, 1D);
z_1924 = _t1923; }
}
return InvokeC(o_1912, "push", ref _ic[275], Call(cyl_12, V.Undef, x_1922, ((V)(((52D + (ToNum(Add(z_1924, ((V)(60D)))) * 0.1)) - 5D))), z_1924, ((V)(6D)), ((V)(6D)), GetIdx(NE_24, (ToNum(i_1919) * 2D)), NewObj(2).Put("n", ((V)(10D))).Put("emit", ((V)(1D))).V));
}, 2, "", true));
InvokeC(o_1912, "push", ref _ic[277], Call(ball_13, V.Undef, ((V)(6D)), ((V)(56D)), ((V)(24D)), ((V)(3D)), CH_26, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
InvokeC(o_1912, "push", ref _ic[278], Call(box_11, V.Undef, ((V)(0D)), ((V)(50D)), ((V)((-62D))), ((V)(68D)), ((V)(60D)), ((V)(12D)), b_1911, NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(58D)), ((V)((-55.6))), ((V)(58D)), ((V)(44D)), ((V)(0.8)), ((V)((SEqS(k_1910, "royal") ? "#8f7bff" : "#ffa940"))), NewObj(2).Put("r", ((V)(3D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(70D)), ((V)((-55D))), ((V)(40D)), ((V)(10D)), ((V)(0.6)), ((V)("#fff1a8")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V));
if (SEqS(k_1910, "royal")) {
InvokeC(o_1912, "push", ref _ic[279], Call(jewel_43, V.Undef, ((V)(0D)), ((V)(112D)), ((V)((-62D))), ((V)(5D))));
}
return o_1912;
return default;
}, 1, "build", true)).V;
}, 1, "", true);
claw_100 = Fn((V _arrowThis1933, int _argc1926, V S_1932, V _a1929, V _a1930, V _a1931, V[] _rest1927) => {
return NewObj(5).Put("w", ((V)(84D))).Put("d", ((V)(84D))).Put("act", ((V)("play"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(64D))).V).Put("build", Fn((V _arrowThis1941, int _argc1934, V P_1940, V _a1937, V _a1938, V _a1939, V[] _rest1935) => {
V k_1942 = default;
V b_1943 = default;
V o_1944 = default;
k_1942 = GetC(S_1932, "k", ref _ic[280]);
b_1943 = (SEqS(k_1942, "candy") ? GetC(P_1940, "a", ref _ic[281]) : (SEqS(k_1942, "royal") ? ((V)("#f4f1ea")) : GetC(P_1940, "a", ref _ic[282])));
o_1944 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(44D)), ((V)(80D)), b_1943, NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(74D)), ((V)(74D)), ((V)(74D)), ((V)("#d8f3ff")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V));
{
double i_1945 = 0;
i_1945 = 0D;
while (true) {
if (!((i_1945 < 9D))) break;
InvokeC(o_1944, "push", ref _ic[283], Call(ball_13, V.Undef, ((V)(((-24D) + ((i_1945 % 3D) * 22D)))), ((V)((44D + (((i_1945 * 7D) % 3D) * 4D)))), ((V)(((-18D) + (System.Math.Floor((i_1945 / 3D)) * 18D)))), ((V)(9D)), GetIdx(NE_24, (i_1945 % 6D)), NewObj(2).Put("k", ((V)(5D))).Put("n", ((V)(12D))).V));
i_1945++;
}
}
Invoke(o_1944, "push", Call(cyl_12, V.Undef, ((V)(8D)), ((V)(82D)), ((V)(4D)), ((V)(0.8)), ((V)(32D)), CH_26, NewObj(1).Put("n", ((V)(4D))).V), Call(ball_13, V.Undef, ((V)(8D)), ((V)(78D)), ((V)(4D)), ((V)(4D)), CH_26, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(118D)), ((V)(0D)), ((V)(84D)), ((V)(18D)), ((V)(84D)), b_1943, NewObj(1).Put("r", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(122D)), ((V)(42.4)), ((V)(60D)), ((V)(10D)), ((V)(0.8)), ((V)("#fff1a8")), NewObj(2).Put("r", ((V)(3D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((-20D))), ((V)(30D)), ((V)(40.4)), ((V)(20D)), ((V)(8D)), ((V)(3D)), DK_29, NewObj(1).Put("r", ((V)(2D))).V), Call(ball_13, V.Undef, ((V)((-20D))), ((V)(38D)), ((V)(40D)), ((V)(3D)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)(22D)), ((V)(22D)), ((V)(40.4)), ((V)(14D)), ((V)(14D)), ((V)(1D)), ((V)("#3b3b3b")), NewObj(1).Put("r", ((V)(2D))).V));
if (SEqS(k_1942, "candy")) {
InvokeSpread(o_1944, "push", new ArrBuilder().Spread(Call(drips_45, V.Undef, ((V)(0D)), ((V)(136D)), ((V)(42D)), ((V)(70D)), GetC(P_1940, "b", ref _ic[284]), ((V)(6D)))).V);
}
return o_1944;
return default;
}, 1, "build", true)).V;
}, 1, "", true);
racer_101 = Fn((V _arrowThis1954, int _argc1947, V S_1953, V _a1950, V _a1951, V _a1952, V[] _rest1948) => {
return NewObj(5).Put("w", ((V)(120D))).Put("d", ((V)(120D))).Put("act", ((V)("ride"))).Put("seats", Arr(NewObj(5).Put("x", ((V)(0D))).Put("z", ((V)(26D))).Put("h", ((V)(30D))).Put("k", ((V)("ride"))).Put("f", ((V)(180D))).V)).Put("build", Fn((V _arrowThis1962, int _argc1955, V P_1961, V _a1958, V _a1959, V _a1960, V[] _rest1956) => {
V k_1963 = default;
V b_1964 = default;
k_1963 = GetC(S_1953, "k", ref _ic[285]);
b_1964 = (SEqS(k_1963, "royal") ? ((V)("#f4f1ea")) : GetC(P_1961, "a", ref _ic[286]));
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(116D)), ((V)(10D)), ((V)(100D)), DK_29, NewObj(1).Put("r", ((V)(8D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(30D)), ((V)(50D)), ((V)(18D)), ((V)(44D)), b_1964, NewObj(2).Put("r", ((V)(8D))).Put("bev", ((V)(2D))).V), Call(slab_14, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(54D)), ((V)(50D)), ((V)(50D)), ((V)(12D)), b_1964, NewObj(2).Put("r", ((V)(14D))).Put("soft", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)((-30D))), ((V)(100D)), ((V)(88D)), ((V)(40D)), b_1964, NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(44D)), ((V)((-9.6))), ((V)(84D)), ((V)(48D)), ((V)(1D)), ((V)("#5ad0ff")), NewObj(2).Put("r", ((V)(3D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(58D)), ((V)((-9D))), ((V)(40D)), ((V)(6D)), ((V)(0.6)), ((V)("#ffd23f")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V), Call(disc_17, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(12D)), ((V)(3D)), ((V)("#30333a")), NewObj(1).Put("top", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(98D)), ((V)((-30D))), ((V)(104D)), ((V)(12D)), ((V)(44D)), (SEqS(k_1963, "royal") ? GOLD_25 : ((V)("#e2554a"))), NewObj(1).Put("r", ((V)(4D))).V));
return default;
}, 1, "build", true)).V;
}, 1, "", true);
consoleSet_102 = Fn((V _arrowThis1972, int _argc1965, V S_1971, V _a1968, V _a1969, V _a1970, V[] _rest1966) => {
return NewObj(4).Put("w", ((V)(46D))).Put("d", ((V)(34D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis1980, int _argc1973, V P_1979, V _a1976, V _a1977, V _a1978, V[] _rest1974) => {
return Arr(Call(box_11, V.Undef, ((V)((-6D))), ((V)(0D)), ((V)((-4D))), ((V)(30D)), ((V)(10D)), ((V)(22D)), ((V)((SEqS(GetC(S_1971, "k", ref _ic[287]), "mod") ? "#e9e5dc" : "#5a5f6a"))), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)((-6D))), ((V)(10D)), ((V)((-4D))), ((V)(26D)), ((V)(1D)), ((V)(18D)), ((V)("#4fe0d0")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V), Call(ball_13, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(10D)), ((V)(7D)), DK_29, NewObj(4).Put("sx", ((V)(1.4))).Put("sy", ((V)(0.5))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V), Call(ball_13, V.Undef, ((V)(10D)), ((V)(3.4)), ((V)(13D)), ((V)(1.6)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V), Call(ball_13, V.Undef, ((V)(18D)), ((V)(3.4)), ((V)(13D)), ((V)(1.6)), ((V)("#5cc8f0")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
}, 1, "build", true)).V;
}, 1, "", true);
handheld_103 = Fn((V _arrowThis1988, int _argc1981, V S_1987, V _a1984, V _a1985, V _a1986, V[] _rest1982) => {
return NewObj(4).Put("w", ((V)(26D))).Put("d", ((V)(16D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis1996, int _argc1989, V P_1995, V _a1992, V _a1993, V _a1994, V[] _rest1990) => {
return Arr(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(36D)), ((V)(6D)), GetC(P_1995, "a", ref _ic[288]), NewObj(1).Put("r", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(3.2)), ((V)(16D)), ((V)(14D)), ((V)(0.6)), ((V)("#9fe0a0")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V), Call(ball_13, V.Undef, ((V)((-5D))), ((V)(6D)), ((V)(3D)), ((V)(2.4)), DK_29, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(ball_13, V.Undef, ((V)(5D)), ((V)(8D)), ((V)(3D)), ((V)(2D)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V), Call(ball_13, V.Undef, ((V)(8D)), ((V)(4D)), ((V)(3D)), ((V)(2D)), ((V)("#ffd23f")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
}, 1, "build", true)).V;
}, 1, "", true);
Set(X_8, "A2", NewObj(39).Put("rug2", Fn((V _arrowThis2004, int _argc1997, V S_2003, V _a2000, V _a2001, V _a2002, V[] _rest1998) => {
V v_2005 = default;
V dm_2006 = default;
v_2005 = GetC(S_2003, "v", ref _ic[289]);
dm_2006 = (GetK(RUGD_50, v_2005) is var _t2007 && Truthy(_t2007) ? _t2007 : Arr(((V)(200D)), ((V)(130D))));
return NewObj(6).Put("w", GetIdx(dm_2006, 0D)).Put("d", GetIdx(dm_2006, 1D)).Put("round", ((V)((Truthy(InvokeC(Arr(((V)("round")), ((V)("face")), ((V)("record")), ((V)("spiral")), ((V)("flower")), ((V)("shag")), ((V)("oval")), ((V)("star")), ((V)("hex"))), "includes", ref _ic[290], v_2005)) ? 1D : 0D)))).Put("flat", ((V)(1D))).Put("noBlock", ((V)(1D))).Put("build", Fn((V _arrowThis2015, int _argc2008, V P_2014, V _a2011, V _a2012, V _a2013, V[] _rest2009) => {
return Call(rugB_51, V.Undef, v_2005, GetC(S_2003, "k", ref _ic[291]), P_2014, GetIdx(dm_2006, 0D), GetIdx(dm_2006, 1D));
}, 1, "build", true)).V;
return default;
}, 1, "rug2", true)).Put("lsofa", lsofa_61).Put("usofa", usofa_62).Put("longSofa", longSofa_63).Put("modEnd", modEnd_64).Put("modMid", modMid_65).Put("modCorner", modCorner_66).Put("pit", pit_67).Put("beanpile", beanpile_68).Put("chaise", chaise_69).Put("tvstand", tvstand_71).Put("miniTV", miniTV_72).Put("wallTV", wallTV_73).Put("projector", projector_74).Put("spkTower", spkTower_78).Put("spkWall", spkWall_79).Put("sub", sub_80).Put("smokeSpk", smokeSpk_81).Put("partyBox", partyBox_82).Put("tableLamp", tableLamp_83).Put("sconce", sconce_84).Put("lantern", lantern_85).Put("neonSign", neonSign_86).Put("mushLamp", mushLamp_87).Put("cactus", cactus_89).Put("monstera", monstera_90).Put("sunflower", sunflower_91).Put("bonsai", bonsai_92).Put("flowerPot", flowerPot_93).Put("pottedPalm", pottedPalm_94).Put("succulent", succulent_95).Put("tankSmall", tankSmall_96).Put("aquaBig", aquaBig_97).Put("aquaCol", aquaCol_98).Put("pinball", pinball_99).Put("claw", claw_100).Put("racer", racer_101).Put("consoleSet", consoleSet_102).Put("handheld", handheld_103).V);
Set(X_8, "H2", NewObj(27).Put("NE", NE_24).Put("GOLD", GOLD_25).Put("CH", CH_26).Put("CR", CR_27).Put("WH", WH_28).Put("DK", DK_29).Put("TIN", TIN_30).Put("OLD", OLD_31).Put("OLD2", OLD2_32).Put("INK", INK_33).Put("LEAF", LEAF_34).Put("LEAF2", LEAF2_35).Put("RB6", RB6_36).Put("MT", MT_37).Put("FR", FR_38).Put("polyY", polyY_39).Put("starP", starP_40).Put("rotS", rotS_41).Put("lg", lg_42).Put("jewel", jewel_43).Put("spr", spr_44).Put("drips", drips_45).Put("pot", pot_47).Put("leafB", leafB_88).Put("fish", fish_49).Put("cone", cone_48).Put("scr", scr_46).V);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
