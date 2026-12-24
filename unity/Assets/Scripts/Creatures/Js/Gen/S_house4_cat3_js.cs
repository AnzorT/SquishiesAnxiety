// house4-cat3.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house4_cat3_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^tb", "");
_ic = NewIC(181);
_mc = NewMC(120);
_sh = new Shape[218];
_ln = new string[][] {
new string[] { "r", "zb" },
new string[] { "zb" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "zb" },
new string[] { "zb" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "zb" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n", "zb" },
new string[] { "zb" },
new string[] { "zb" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "r" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "part" },
new string[] { "part" },
new string[] { "part" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n", "zb" },
new string[] { "k", "n" },
new string[] { "w", "d", "mount", "elev", "anim", "pivot", "build" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "w", "d", "mount", "elev", "top", "build" },
new string[] { "emit" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "r" },
new string[] { "r", "emit" },
new string[] { "emit", "k", "n", "zb" },
new string[] { "r" },
new string[] { "r", "emit" },
new string[] { "k", "n" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sy" },
new string[] { "sy" },
new string[] { "sy" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "w", "d", "top", "build" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "w", "d", "top", "build" },
new string[] { "w", "d", "small", "round", "build" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sy" },
new string[] { "round" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "sy" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "sy" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "round" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "round" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sx", "sy", "sz" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "round" },
new string[] { "n", "zb", "emit", "rg" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "sz" },
new string[] { "sy" },
new string[] { "sy" },
new string[] { "yaw" },
new string[] { "r" },
new string[] { "emit" },
new string[] { "n" },
new string[] { "round" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "emit", "zb" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col" },
new string[] { "r" },
new string[] { "n" },
new string[] { "sy", "emit", "k", "n" },
new string[] { "y", "r" },
new string[] { "glow", "round" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "part" },
new string[] { "k", "n", "part" },
new string[] { "n", "rg", "part" },
new string[] { "round" },
new string[] { "n", "rg" },
new string[] { "yaw" },
new string[] { "r" },
new string[] { "yaw" },
new string[] { "r" },
new string[] { "sx" },
new string[] { "r" },
new string[] { "round" },
new string[] { "n", "emit" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r", "emit" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "sy", "emit" },
new string[] { "n" },
new string[] { "round" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "poster", "gallery", "wallClock", "wallShelf", "mirror", "bookcase", "lowShelf", "tbVase", "tbBooks", "tbFruit", "tbCake", "tbTeapot", "tbToaster", "tbMixer", "tbJar", "tbClock", "tbRadio", "tbGlobe", "tbSnow", "tbTrophy", "tbCandles", "tbBox", "tbCup", "tbDuck", "tbPerfume", "tbSoap" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "n" },
new string[] { "v" },
new string[] { "v" },
new string[] { "n" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "n" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "k" },
new string[] { "n", "cat", "price", "cols", "lv", "band", "arch", "room", "start", "id" },
new string[] { "id", "n", "room", "lv", "band", "arch", "price", "start", "hidden", "surf" },
new string[] { "tv", "tvstand", "miniTV", "wallTV", "projector" },
new string[] { "x", "z" },
new string[] { "poster", "gallery", "wallClock", "mirror", "wallShelf", "sconce", "neonSign", "tableLamp", "bonsai", "succulent", "tankSmall", "consoleSet", "handheld" },
new string[] { "x", "z" },
new string[] { "bowl", "bar" }
};
Call(Named(boot_107 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc1261 = _mc;
IC[] _ic102 = _ic;
V X_8 = default;
V K_9 = default;
V H2_10 = default;
V solid_11 = default;
V box_12 = default;
V cyl_13 = default;
V ball_14 = default;
V slab_15 = default;
V disc_16 = default;
V prism_17 = default;
V prismZ_18 = default;
V shade_19 = default;
V mix_20 = default;
V NE_21 = default;
V GOLD_22 = default;
V CH_23 = default;
V CR_24 = default;
V WH_25 = default;
V DK_26 = default;
V TIN_27 = default;
V OLD_28 = default;
V INK_29 = default;
V LEAF_30 = default;
V LEAF2_31 = default;
V RB6_32 = default;
V MT_33 = default;
V starP_34 = default;
V jewel_35 = default;
V spr_36 = default;
V drips_37 = default;
double PI_38 = 0;
V GL_39 = default;
V zr_40 = default;
V P__41 = default;
V D__42 = default;
V E__43 = default;
V T__44 = default;
V A__45 = default;
V star_46 = default;
V bar_47 = default;
V rnd_48 = default;
V FC_49 = default;
V frame_50 = default;
V art_51 = default;
V poster_52 = default;
V gallery_53 = default;
V handsAt_54 = default;
V wallClock_55 = default;
V wallShelf_56 = default;
V glass_57 = default;
V mirror_58 = default;
V BC_59 = default;
V books_60 = default;
V bookcase_61 = default;
V lowShelf_62 = default;
V T_63 = default;
V vaseFlw_64 = default;
V tbVase_65 = default;
V tbBooks_66 = default;
V tbFruit_67 = default;
V tbCake_68 = default;
V tbTeapot_69 = default;
V tbToaster_70 = default;
V tbMixer_71 = default;
V tbJar_72 = default;
V tbClock_73 = default;
V tbRadio_74 = default;
V tbGlobe_75 = default;
V tbSnow_76 = default;
V tbTrophy_77 = default;
V tbCandles_78 = default;
V tbBox_79 = default;
V tbCup_80 = default;
V duck_81 = default;
V tbDuck_82 = default;
V tbPerfume_83 = default;
V tbSoap_84 = default;
V A3_85 = default;
V L_86 = default;
V Kt_87 = default;
V B_88 = default;
V R_89 = default;
V Dn_90 = default;
V Y_91 = default;
V NEW_92 = default;
V WT_93 = default;
V AA_94 = default;
V BK_95 = default;
V HOSTA_96 = default;
V TOPS_97 = default;
V TVZ_98 = default;
V TVLV_99 = default;
V DECZ_100 = default;
V ROOMFIX_101 = default;
if (_self1.IsNullish) _self1 = GlobalV;
X_8 = GetC(GV("window", ref _ic102[0]), "House3D", ref _ic102[1]);
if (!(Truthy(((((X_8 is var _t103 && !Truthy(_t103) ? _t103 : GetC(X_8, "A2", ref _ic102[2])) is var _t104 && !Truthy(_t104) ? _t104 : GetC(X_8, "ITEMS", ref _ic102[3])) is var _t105 && !Truthy(_t105) ? _t105 : GetC(X_8, "bandOf", ref _ic102[4])) is var _t106 && !Truthy(_t106) ? _t106 : GetC(X_8, "pal", ref _ic102[5]))))) {
Call(GV("setTimeout", ref _ic102[6]), V.Undef, boot_107.v, ((V)(20D)));
return default;
}
if (Truthy(GetC(X_8, "EXT", ref _ic102[7]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic102[8]);
H2_10 = GetC(X_8, "H2", ref _ic102[9]);
{ V _t108 = K_9;
if (_t108.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t108));
{ V _t109 = Get(_t108, "solid");
solid_11 = _t109; }
{ V _t110 = Get(_t108, "box");
box_12 = _t110; }
{ V _t111 = Get(_t108, "cyl");
cyl_13 = _t111; }
{ V _t112 = Get(_t108, "ball");
ball_14 = _t112; }
{ V _t113 = Get(_t108, "slab");
slab_15 = _t113; }
{ V _t114 = Get(_t108, "disc");
disc_16 = _t114; }
{ V _t115 = Get(_t108, "prism");
prism_17 = _t115; }
{ V _t116 = Get(_t108, "prismZ");
prismZ_18 = _t116; }
{ V _t117 = Get(_t108, "shade");
shade_19 = _t117; }
{ V _t118 = Get(_t108, "mix");
mix_20 = _t118; } }
{ V _t119 = H2_10;
if (_t119.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t119));
{ V _t120 = Get(_t119, "NE");
NE_21 = _t120; }
{ V _t121 = Get(_t119, "GOLD");
GOLD_22 = _t121; }
{ V _t122 = Get(_t119, "CH");
CH_23 = _t122; }
{ V _t123 = Get(_t119, "CR");
CR_24 = _t123; }
{ V _t124 = Get(_t119, "WH");
WH_25 = _t124; }
{ V _t125 = Get(_t119, "DK");
DK_26 = _t125; }
{ V _t126 = Get(_t119, "TIN");
TIN_27 = _t126; }
{ V _t127 = Get(_t119, "OLD");
OLD_28 = _t127; }
{ V _t128 = Get(_t119, "INK");
INK_29 = _t128; }
{ V _t129 = Get(_t119, "LEAF");
LEAF_30 = _t129; }
{ V _t130 = Get(_t119, "LEAF2");
LEAF2_31 = _t130; }
{ V _t131 = Get(_t119, "RB6");
RB6_32 = _t131; }
{ V _t132 = Get(_t119, "MT");
MT_33 = _t132; }
{ V _t133 = Get(_t119, "starP");
starP_34 = _t133; }
{ V _t134 = Get(_t119, "jewel");
jewel_35 = _t134; }
{ V _t135 = Get(_t119, "spr");
spr_36 = _t135; }
{ V _t136 = Get(_t119, "drips");
drips_37 = _t136; } }
PI_38 = System.Math.PI;
GL_39 = ((V)("#cfeaf5"));
zr_40 = FnTup((V _arrowThis144, int _argc137, V n_143, V _a140, V _a141, V _a142, V[] _rest138) => {
return new Tup(Arr(((V)(((ToNum(n_143) * 0.5) - 0.25))), ((V)(0D))), Arr(((V)(((ToNum(n_143) * 0.5) + 0.25))), ((V)(0D))));
}, 1, "", true);
P__41 = Fn((V _arrowThis159, int _argc145, V x_151, V y_152, V w_153, V h_154, V[] _rest146) => {
V n_155 = default;
V col_156 = default;
V o_158 = default;
n_155 = (_argc145 > 4 ? _rest146[0] : V.Undef);
col_156 = (_argc145 > 5 ? _rest146[1] : V.Undef);
{ V _t157 = (_argc145 > 6 ? _rest146[2] : V.Undef); if (_t157.IsUndef) _t157 = NewObj(0).V;
o_158 = _t157; }
return Call(slab_15, V.Undef, x_151, y_152, ((V)((ToNum(n_155) * 0.5))), w_153, h_154, ((V)(0.5)), col_156, Object_assign(Lit(ref _sh[0], _ln[0], ((V)(2D)), ((V)((ToNum(n_155) * 140D)))), o_158));
}, 7, "", true);
D__42 = Fn((V _arrowThis173, int _argc160, V x_166, V y_167, V r_168, V n_169, V[] _rest161) => {
V col_170 = default;
V o_172 = default;
col_170 = (_argc160 > 4 ? _rest161[0] : V.Undef);
{ V _t171 = (_argc160 > 5 ? _rest161[1] : V.Undef); if (_t171.IsUndef) _t171 = NewObj(0).V;
o_172 = _t171; }
return Call(disc_16, V.Undef, x_166, y_167, ((V)(((ToNum(n_169) * 0.5) - 0.25))), r_168, ((V)(0.5)), col_170, Object_assign(Lit(ref _sh[1], _ln[1], ((V)((ToNum(n_169) * 140D)))), o_172));
}, 6, "", true);
E__43 = Fn((V _arrowThis188, int _argc174, V x_180, V y_181, V a_182, V b_183, V[] _rest175) => {
V n_184 = default;
V col_185 = default;
V o_187 = default;
n_184 = (_argc174 > 4 ? _rest175[0] : V.Undef);
col_185 = (_argc174 > 5 ? _rest175[1] : V.Undef);
{ V _t186 = (_argc174 > 6 ? _rest175[2] : V.Undef); if (_t186.IsUndef) _t186 = NewObj(0).V;
o_187 = _t186; }
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[2], _ln[2], ((V)("z")), ((V)("el")), Arr(x_180, y_181), a_182, b_183, ((V)(20D)), Call(zr_40, V.Undef, n_184), col_185, ((V)((ToNum(n_184) * 140D)))), o_187));
}, 7, "", true);
T__44 = Fn((V _arrowThis200, int _argc189, V pts_195, V n_196, V col_197, V _a194, V[] _rest190) => {
V o_199 = default;
{ V _t198 = _a194; if (_t198.IsUndef) _t198 = NewObj(0).V;
o_199 = _t198; }
return Call(prismZ_18, V.Undef, ((V)(((ToNum(n_196) * 0.5) - 0.25))), ((V)(((ToNum(n_196) * 0.5) + 0.25))), pts_195, col_197, Object_assign(Lit(ref _sh[3], _ln[3], ((V)((ToNum(n_196) * 140D)))), o_199));
}, 4, "", true);
A__45 = Fn((V _arrowThis215, int _argc201, V x_207, V y_208, V r_209, V th_210, V[] _rest202) => {
V a0_211 = default;
V a1_212 = default;
V n_213 = default;
V col_214 = default;
a0_211 = (_argc201 > 4 ? _rest202[0] : V.Undef);
a1_212 = (_argc201 > 5 ? _rest202[1] : V.Undef);
n_213 = (_argc201 > 6 ? _rest202[2] : V.Undef);
col_214 = (_argc201 > 7 ? _rest202[3] : V.Undef);
return Call(solid_11, V.Undef, Lit(ref _sh[4], _ln[4], ((V)("z")), ((V)("arc")), Arr(x_207, y_208), r_209, r_209, th_210, a0_211, a1_212, ((V)(18D)), Call(zr_40, V.Undef, n_213), col_214, ((V)((ToNum(n_213) * 140D)))));
}, 8, "", true);
star_46 = Fn((V _arrowThis227, int _argc216, V x_222, V y_223, V R_224, V n_225, V[] _rest217) => {
MC[] _mc240 = _mc;
V col_226 = default;
col_226 = (_argc216 > 4 ? _rest217[0] : V.Undef);
return Call(T__44, V.Undef, InvokeC(Call(starP_34, V.Undef, ((V)(5D)), R_224, ((V)((ToNum(R_224) * 0.45))), ((V)(1D)), ((V)((PI_38 / 2D)))), "map", ref _mc240[0], FnTup((V _arrowThis239, int _argc228, V _a230, V _a231, V _a232, V _a233, V[] _rest229) => {
V a_236 = default;
V b_238 = default;
{ V _t234 = ListOf(_a230);
{ V _t235 = GetIdx(_t234, 0D);
a_236 = _t235; }
{ V _t237 = GetIdx(_t234, 1D);
b_238 = _t237; }
}
return new Tup(Add(x_222, a_236), Add(y_223, b_238));
}, 1, "", true)), n_225, col_226);
}, 5, "", true);
bar_47 = Fn((V _arrowThis255, int _argc241, V x0_247, V y0_248, V x1_249, V y1_250, V[] _rest242) => {
double dx_256 = 0;
double dy_257 = 0;
V L_258 = default;
double nx_259 = 0;
double ny_260 = 0;
V t_251 = default;
V n_252 = default;
V col_253 = default;
V o_254 = default;
t_251 = (_argc241 > 4 ? _rest242[0] : V.Undef);
n_252 = (_argc241 > 5 ? _rest242[1] : V.Undef);
col_253 = (_argc241 > 6 ? _rest242[2] : V.Undef);
o_254 = (_argc241 > 7 ? _rest242[3] : V.Undef);
dx_256 = (ToNum(x1_249) - ToNum(x0_247));
dy_257 = (ToNum(y1_250) - ToNum(y0_248));
L_258 = (((V)(Hypot(dx_256, dy_257))) is var _t261 && Truthy(_t261) ? _t261 : ((V)(1D)));
nx_259 = ((((-dy_257) / ToNum(L_258)) * ToNum(t_251)) / 2D);
ny_260 = (((dx_256 / ToNum(L_258)) * ToNum(t_251)) / 2D);
return Call(T__44, V.Undef, Arr(Arr(Add(x0_247, ((V)(nx_259))), Add(y0_248, ((V)(ny_260)))), Arr(Add(x1_249, ((V)(nx_259))), Add(y1_250, ((V)(ny_260)))), Arr(((V)((ToNum(x1_249) - nx_259))), ((V)((ToNum(y1_250) - ny_260)))), Arr(((V)((ToNum(x0_247) - nx_259))), ((V)((ToNum(y0_248) - ny_260))))), n_252, col_253, o_254);
return default;
}, 8, "", true);
rnd_48 = Fn((V _arrowThis269, int _argc262, V s_268, V _a265, V _a266, V _a267, V[] _rest263) => {
V v_270 = default;
v_270 = s_268;
return Fn((V _arrowThis277, int _argc271, V _a273, V _a274, V _a275, V _a276, V[] _rest272) => {
return ((V)((ToNum((v_270 = ((V)((((ToNum(v_270) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
return default;
}, 1, "", true);
FC_49 = Fn((V _arrowThis286, int _argc278, V k_284, V P_285, V _a282, V _a283, V[] _rest279) => {
IC[] _ic287 = _ic;
return (SEqS(k_284, "junk") ? OLD_28 : (SEqS(k_284, "cot") ? GetC(P_285, "w", ref _ic287[10]) : (SEqS(k_284, "retro") ? CH_23 : (SEqS(k_284, "mod") ? DK_26 : (SEqS(k_284, "candy") ? GetC(P_285, "b", ref _ic287[11]) : GOLD_22)))));
}, 2, "", true);
frame_50 = Fn((V _arrowThis300, int _argc288, V k_294, V P_295, V W_296, V H_297, V[] _rest289) => {
MC[] _mc316 = _mc;
V o_301 = default;
V fc_302 = default;
double t_303 = 0;
V y0_299 = default;
{ V _t298 = (_argc288 > 4 ? _rest289[0] : V.Undef); if (_t298.IsUndef) _t298 = ((V)(0D));
y0_299 = _t298; }
o_301 = Arr();
fc_302 = Call(FC_49, V.Undef, k_294, P_295);
if (SEqS(k_294, "junk")) {
InvokeSpread(o_301, "push", new ArrBuilder().Add(Call(slab_15, V.Undef, ((V)(0D)), y0_299, ((V)((-1D))), W_296, H_297, ((V)(2D)), ((V)("#f3ead2")), Lit(ref _sh[5], _ln[5], ((V)(1D))))).Spread(InvokeC(Arr(Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D))))), "map", ref _mc316[1], Fn((V _arrowThis315, int _argc304, V _a306, V _a307, V _a308, V _a309, V[] _rest305) => {
V a_312 = default;
V b_314 = default;
{ V _t310 = ListOf(_a306);
{ V _t311 = GetIdx(_t310, 0D);
a_312 = _t311; }
{ V _t313 = GetIdx(_t310, 1D);
b_314 = _t313; }
}
return Call(P__41, V.Undef, ((V)((ToNum(a_312) * ((ToNum(W_296) / 2D) - 4D)))), Add(y0_299, ((V)((GtN(b_314, 0D) ? (ToNum(H_297) - 7D) : (-1D))))), ((V)(12D)), ((V)(8D)), ((V)(9D)), ((V)("#f6e7a8")), Lit(ref _sh[6], _ln[6], ((V)(1D))));
}, 1, "", true))).V);
return o_301;
}
t_303 = ((SEqS(k_294, "cot") || SEqS(k_294, "royal")) ? 5D : 3D);
PushC(o_301, ref _mc316[2], Call(slab_15, V.Undef, ((V)(0D)), ((V)((ToNum(y0_299) - t_303))), ((V)((-2D))), Add(W_296, ((V)((t_303 * 2D)))), Add(H_297, ((V)((t_303 * 2D)))), ((V)(4D)), fc_302, Lit(ref _sh[7], _ln[7], ((V)((SEqS(k_294, "retro") ? 8D : (SEqS(k_294, "candy") ? 10D : 2D)))))));
if (SEqS(k_294, "mod")) {
PushC(o_301, ref _mc316[3], Call(P__41, V.Undef, ((V)(0D)), y0_299, W_296, H_297, ((V)(0.6)), WH_25, Lit(ref _sh[8], _ln[8], ((V)(0D)))));
}
if (SEqS(k_294, "candy")) {
double n_317 = 0;
n_317 = Round((ToNum(Add(W_296, H_297)) / 7D));
{
double i_318 = 0;
i_318 = 0D;
while (true) {
if (!((i_318 < n_317))) break;
double u_320 = 0;
double p_321 = 0;
double x_322 = 0;
V y_323 = default;
u_320 = (i_318 / n_317);
p_321 = ((u_320 * 2D) * ToNum(Add(W_296, H_297)));
x_322 = (Lt(((V)(p_321)), W_296) ? (((-ToNum(W_296)) / 2D) + p_321) : (Lt(((V)(p_321)), Add(W_296, H_297)) ? (ToNum(W_296) / 2D) : (Lt(((V)(p_321)), Add(((V)((2D * ToNum(W_296)))), H_297)) ? ((ToNum(W_296) / 2D) - ((p_321 - ToNum(W_296)) - ToNum(H_297))) : ((-ToNum(W_296)) / 2D))));
y_323 = (Lt(((V)(p_321)), W_296) ? ((V)((ToNum(y0_299) - t_303))) : (Lt(((V)(p_321)), Add(W_296, H_297)) ? ((V)(((ToNum(y0_299) - t_303) + (p_321 - ToNum(W_296))))) : (Lt(((V)(p_321)), Add(((V)((2D * ToNum(W_296)))), H_297)) ? Add(Add(y0_299, H_297), ((V)(t_303))) : ((V)((ToNum(Add(Add(y0_299, H_297), ((V)(t_303)))) - ((p_321 - (2D * ToNum(W_296))) - ToNum(H_297))))))));
PushC(o_301, ref _mc316[4], Call(ball_14, V.Undef, ((V)(x_322)), ((V)((ToNum(y_323) - 3D))), ((V)(1D)), ((V)(3.4)), GetIdx(NE_21, (i_318 % 6D)), Lit(ref _sh[9], _ln[9], ((V)(3D)), ((V)(8D)), ((V)(1400D)))));
i_318++;
}
}
}
if (SEqS(k_294, "royal")) {
InvokeSpread(o_301, "push", new ArrBuilder().Spread(InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "map", ref _mc316[5], Fn((V _arrowThis335, int _argc324, V _a326, V _a327, V _a328, V _a329, V[] _rest325) => {
V a_332 = default;
V b_334 = default;
{ V _t330 = ListOf(_a326);
{ V _t331 = GetIdx(_t330, 0D);
a_332 = _t331; }
{ V _t333 = GetIdx(_t330, 1D);
b_334 = _t333; }
}
return Call(ball_14, V.Undef, ((V)((ToNum(a_332) * ((ToNum(W_296) / 2D) + 2D)))), ((V)((ToNum(Add(y0_299, (GtN(b_334, 0D) ? Add(H_297, ((V)(2D))) : ((V)((-2D)))))) - 3D))), ((V)(1D)), ((V)(4D)), GOLD_22, Lit(ref _sh[10], _ln[10], ((V)(1400D))));
}, 1, "", true))).Add(Call(ball_14, V.Undef, ((V)(0D)), Add(Add(y0_299, H_297), ((V)(4D))), ((V)(1D)), ((V)(4.5)), ((V)("#7a1e2c")), Lit(ref _sh[11], _ln[11], ((V)(1500D))))).V);
}
return o_301;
return default;
}, 5, "", true);
art_51 = FnTup((V _arrowThis347, int _argc336, V v_342, V P_343, V W_344, V H_345, V[] _rest337) => {
MC[] _mc369 = _mc;
IC[] _ic368 = _ic;
V o_348 = default;
double cx_349 = 0;
V Y_350 = default;
V X__351 = default;
V y0_346 = default;
y0_346 = (_argc336 > 4 ? _rest337[0] : V.Undef);
o_348 = Arr();
cx_349 = 0D;
Y_350 = Fn((V _arrowThis359, int _argc352, V f_358, V _a355, V _a356, V _a357, V[] _rest353) => {
return Add(y0_346, ((V)((ToNum(H_345) * ToNum(f_358)))));
}, 1, "", true);
X__351 = Fn((V _arrowThis367, int _argc360, V f_366, V _a363, V _a364, V _a365, V[] _rest361) => {
return ((V)((ToNum(W_344) * ToNum(f_366))));
}, 1, "", true);
if (SEqS(v_342, "pal")) {
Invoke(o_348, "push", Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, H_345, ((V)(1D)), GetC(P_343, "aL", ref _ic368[12])), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.22)))), Call(Y_350, V.Undef, ((V)(0.62))), ((V)((ToNum(W_344) * 0.11))), ((V)(2D)), GetC(P_343, "b", ref _ic368[13])), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.22))), Call(Y_350, V.Undef, ((V)(0.62))), ((V)((ToNum(W_344) * 0.11))), ((V)(2D)), GetC(P_343, "b", ref _ic368[14])), Call(D__42, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.44))), ((V)((ToNum(W_344) * 0.32))), ((V)(3D)), GetC(P_343, "b", ref _ic368[15])), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.11)))), Call(Y_350, V.Undef, ((V)(0.48))), ((V)(2.6)), ((V)(4D)), INK_29), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.11))), Call(Y_350, V.Undef, ((V)(0.48))), ((V)(2.6)), ((V)(4D)), INK_29), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.1)))), Call(Y_350, V.Undef, ((V)(0.5))), ((V)(0.9)), ((V)(5D)), WH_25), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.12))), Call(Y_350, V.Undef, ((V)(0.5))), ((V)(0.9)), ((V)(5D)), WH_25), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.2)))), Call(Y_350, V.Undef, ((V)(0.4))), ((V)(3D)), ((V)(4D)), ((V)("#ffa36a"))), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.2))), Call(Y_350, V.Undef, ((V)(0.4))), ((V)(3D)), ((V)(4D)), ((V)("#ffa36a"))), Call(A__45, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.42))), ((V)(4D)), ((V)(1.4)), ((V)((PI_38 * 1.15))), ((V)((PI_38 * 1.85))), ((V)(4D)), INK_29), Call(P__41, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.06))), ((V)((ToNum(W_344) * 0.7))), ((V)((ToNum(H_345) * 0.1))), ((V)(2D)), GetC(P_343, "a", ref _ic368[16])));
return Tup.Of(o_348);
}
if (SEqS(v_342, "stars")) {
InvokeC(o_348, "push", ref _mc369[6], Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, H_345, ((V)(1D)), ((V)("#2b3a6a"))), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.22))), Call(Y_350, V.Undef, ((V)(0.76))), ((V)((ToNum(W_344) * 0.15))), ((V)(2D)), ((V)("#ffe9a8"))), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.29))), Call(Y_350, V.Undef, ((V)(0.8))), ((V)((ToNum(W_344) * 0.13))), ((V)(3D)), ((V)("#2b3a6a"))));
InvokeC(Arr(Arr(((V)((-0.25))), ((V)(0.7)), ((V)(5D))), Arr(((V)((-0.05))), ((V)(0.5)), ((V)(3.5))), Arr(((V)(0.2)), ((V)(0.36)), ((V)(4.5))), Arr(((V)((-0.28))), ((V)(0.24)), ((V)(3D))), Arr(((V)(0.02)), ((V)(0.16)), ((V)(2.6))), Arr(((V)(0.3)), ((V)(0.12)), ((V)(2.6)))), "forEach", ref _mc369[8], Fn((V _arrowThis383, int _argc370, V _a372, V _a373, V _a374, V _a375, V[] _rest371) => {
MC[] _mc384 = _mc;
V a_378 = default;
V b_380 = default;
V r_382 = default;
{ V _t376 = ListOf(_a372);
{ V _t377 = GetIdx(_t376, 0D);
a_378 = _t377; }
{ V _t379 = GetIdx(_t376, 1D);
b_380 = _t379; }
{ V _t381 = GetIdx(_t376, 2D);
r_382 = _t381; }
}
return PushC(o_348, ref _mc384[7], Call(star_46, V.Undef, Call(X__351, V.Undef, a_378), Call(Y_350, V.Undef, b_380), r_382, ((V)(2D)), ((V)("#ffd23f"))));
}, 1, "", true));
PushC(o_348, ref _mc369[9], Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, ((V)((ToNum(H_345) * 0.12))), ((V)(2D)), ((V)("#3e5a3a")), Lit(ref _sh[12], _ln[12], ((V)(0D)))));
return Tup.Of(o_348);
}
if (SEqS(v_342, "rainbow")) {
PushC(o_348, ref _mc369[10], Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, H_345, ((V)(1D)), CR_24));
InvokeC(RB6_32, "forEach", ref _mc369[12], Fn((V _arrowThis393, int _argc385, V c_391, V i_392, V _a389, V _a390, V[] _rest386) => {
MC[] _mc394 = _mc;
return PushC(o_348, ref _mc394[11], Call(A__45, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.34))), ((V)(((ToNum(W_344) * 0.42) - (ToNum(i_392) * 3.2)))), ((V)(3.2)), ((V)(0D)), ((V)(PI_38)), ((V)(2D)), c_391));
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc369[14], Fn((V _arrowThis402, int _argc395, V s_401, V _a398, V _a399, V _a400, V[] _rest396) => {
MC[] _mc403 = _mc;
return InvokeC(o_348, "push", ref _mc403[13], Call(D__42, V.Undef, ((V)(((ToNum(s_401) * ToNum(W_344)) * 0.32))), Call(Y_350, V.Undef, ((V)(0.32))), ((V)(5D)), ((V)(3D)), WH_25), Call(D__42, V.Undef, ((V)(((ToNum(s_401) * ToNum(W_344)) * 0.22))), Call(Y_350, V.Undef, ((V)(0.3))), ((V)(4D)), ((V)(3D)), WH_25));
}, 1, "", true));
return Tup.Of(o_348);
}
if (SEqS(v_342, "music")) {
Invoke(o_348, "push", Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, H_345, ((V)(1D)), ((V)("#3b2e5a"))), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.08)))), Call(Y_350, V.Undef, ((V)(0.42))), ((V)((ToNum(W_344) * 0.13))), ((V)(2D)), ((V)("#ffd23f"))), Call(P__41, V.Undef, Call(X__351, V.Undef, ((V)(0.03))), Call(Y_350, V.Undef, ((V)(0.42))), ((V)(3D)), ((V)((ToNum(H_345) * 0.4))), ((V)(2D)), ((V)("#ffd23f")), Lit(ref _sh[13], _ln[13], ((V)(1D)))), Call(T__44, V.Undef, Arr(Arr(Call(X__351, V.Undef, ((V)(0.03))), Call(Y_350, V.Undef, ((V)(0.82)))), Arr(Call(X__351, V.Undef, ((V)(0.25))), Call(Y_350, V.Undef, ((V)(0.72)))), Arr(Call(X__351, V.Undef, ((V)(0.25))), Call(Y_350, V.Undef, ((V)(0.64)))), Arr(Call(X__351, V.Undef, ((V)(0.03))), Call(Y_350, V.Undef, ((V)(0.72))))), ((V)(2D)), ((V)("#ffd23f"))), Call(star_46, V.Undef, Call(X__351, V.Undef, ((V)((-0.3)))), Call(Y_350, V.Undef, ((V)(0.82))), ((V)(3.4)), ((V)(2D)), ((V)("#4fe0d0"))), Call(star_46, V.Undef, Call(X__351, V.Undef, ((V)(0.3))), Call(Y_350, V.Undef, ((V)(0.36))), ((V)(2.8)), ((V)(2D)), ((V)("#ff9d4a"))));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc369[16], Fn((V _arrowThis411, int _argc404, V i_410, V _a407, V _a408, V _a409, V[] _rest405) => {
MC[] _mc412 = _mc;
return PushC(o_348, ref _mc412[15], Call(P__41, V.Undef, ((V)(0D)), Add(Call(Y_350, V.Undef, ((V)(0.08))), ((V)((ToNum(i_410) * 4D)))), ((V)((ToNum(W_344) * (0.7 - (ToNum(i_410) * 0.15))))), ((V)(2.4)), ((V)(2D)), GetIdx(NE_21, (ToNum(i_410) * 2D)), Lit(ref _sh[14], _ln[14], ((V)(1D)))));
}, 1, "", true));
return Tup.Of(o_348);
}
if (SEqS(v_342, "sunset")) {
InvokeC(Arr(((V)("#ffcf6a")), ((V)("#ffa94a")), ((V)("#ff8a5a"))), "forEach", ref _mc369[18], Fn((V _arrowThis421, int _argc413, V c_419, V i_420, V _a417, V _a418, V[] _rest414) => {
MC[] _mc422 = _mc;
return PushC(o_348, ref _mc422[17], Call(P__41, V.Undef, ((V)(0D)), Add(y0_346, ((V)((ToNum(H_345) * (0.45 + (ToNum(i_420) * 0.18)))))), W_344, ((V)((ToNum(H_345) * (0.55 - (ToNum(i_420) * 0.18))))), ((V)((1D + (ToNum(i_420) * 0.3)))), c_419, Lit(ref _sh[15], _ln[15], ((V)(1D)))));
}, 2, "", true));
InvokeC(o_348, "push", ref _mc369[19], Call(D__42, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.48))), ((V)((ToNum(W_344) * 0.2))), ((V)(2.2)), ((V)("#fff1a0"))), Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, ((V)((ToNum(H_345) * 0.46))), ((V)(3D)), ((V)("#4a8ad6")), Lit(ref _sh[16], _ln[16], ((V)(1D)))), Call(P__41, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.3))), ((V)((ToNum(W_344) * 0.6))), ((V)(1.6)), ((V)(4D)), ((V)("#9fd0ff"))), Call(P__41, V.Undef, Call(X__351, V.Undef, ((V)((-0.1)))), Call(Y_350, V.Undef, ((V)(0.18))), ((V)((ToNum(W_344) * 0.4))), ((V)(1.6)), ((V)(4D)), ((V)("#9fd0ff"))));
return Tup.Of(o_348);
}
if (SEqS(v_342, "fruit")) {
Invoke(o_348, "push", Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, H_345, ((V)(1D)), CR_24), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.16)))), Call(Y_350, V.Undef, ((V)(0.62))), ((V)((ToNum(W_344) * 0.17))), ((V)(2D)), ((V)("#ffa940"))), Call(T__44, V.Undef, Arr(Arr(Call(X__351, V.Undef, ((V)((-0.16)))), Call(Y_350, V.Undef, ((V)(0.75)))), Arr(Call(X__351, V.Undef, ((V)((-0.02)))), Call(Y_350, V.Undef, ((V)(0.83)))), Arr(Call(X__351, V.Undef, ((V)((-0.1)))), Call(Y_350, V.Undef, ((V)(0.74))))), ((V)(3D)), LEAF_30), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.16))), Call(Y_350, V.Undef, ((V)(0.36))), ((V)((ToNum(W_344) * 0.17))), ((V)(2D)), ((V)("#e2554a"))), Call(P__41, V.Undef, Call(X__351, V.Undef, ((V)(0.16))), Call(Y_350, V.Undef, ((V)(0.46))), ((V)(1.6)), ((V)(6D)), ((V)(3D)), ((V)("#8a5a34"))), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.18)))), Call(Y_350, V.Undef, ((V)(0.26))), ((V)((ToNum(W_344) * 0.12))), ((V)(2D)), ((V)("#a6d65a"))), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.18)))), Call(Y_350, V.Undef, ((V)(0.35))), ((V)((ToNum(W_344) * 0.08))), ((V)(2D)), ((V)("#a6d65a"))));
return Tup.Of(o_348);
}
if (SEqS(v_342, "movie")) {
PushC(o_348, ref _mc369[20], Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, H_345, ((V)(1D)), INK_29));
{
V i_423 = default;
i_423 = ((V)(0D));
while (true) {
V i_423_it = i_423;
if (!(LtN(i_423_it, 7D))) break;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc369[22], Fn((V _arrowThis432, int _argc425, V s_431, V _a428, V _a429, V _a430, V[] _rest426) => {
MC[] _mc433 = _mc;
return PushC(o_348, ref _mc433[21], Call(P__41, V.Undef, ((V)((ToNum(s_431) * ((ToNum(W_344) / 2D) - 4D)))), Add(Add(y0_346, ((V)(4D))), ((V)(((ToNum(i_423_it) * (ToNum(H_345) - 10D)) / 6D)))), ((V)(4D)), ((V)(3D)), ((V)(2D)), WH_25, Lit(ref _sh[17], _ln[17], ((V)(0.5)))));
}, 1, "", true));
i_423 = i_423_it;
PostInc(ref i_423, 1D);
}
}
Invoke(o_348, "push", Call(P__41, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.22))), ((V)((ToNum(W_344) - 18D))), ((V)((ToNum(H_345) * 0.62))), ((V)(2D)), ((V)("#ffa940"))), Call(D__42, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.44))), ((V)((ToNum(W_344) * 0.17))), ((V)(3D)), INK_29), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.12)))), Call(Y_350, V.Undef, ((V)(0.6))), ((V)((ToNum(W_344) * 0.07))), ((V)(3D)), INK_29), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.12))), Call(Y_350, V.Undef, ((V)(0.6))), ((V)((ToNum(W_344) * 0.07))), ((V)(3D)), INK_29), Call(P__41, V.Undef, ((V)(0D)), Call(Y_350, V.Undef, ((V)(0.06))), ((V)((ToNum(W_344) * 0.56))), ((V)((ToNum(H_345) * 0.08))), ((V)(2D)), ((V)("#ffd23f"))));
return Tup.Of(o_348);
}
if (SEqS(v_342, "map")) {
InvokeC(o_348, "push", ref _mc369[23], Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, H_345, ((V)(1D)), ((V)("#f1e3c0"))), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)((-0.18)))), Call(Y_350, V.Undef, ((V)(0.66))), ((V)((ToNum(W_344) * 0.18))), ((V)(2D)), ((V)("#9fc684"))), Call(D__42, V.Undef, Call(X__351, V.Undef, ((V)(0.2))), Call(Y_350, V.Undef, ((V)(0.3))), ((V)((ToNum(W_344) * 0.16))), ((V)(2D)), ((V)("#9fc684"))));
{
double i_434 = 0;
i_434 = 0D;
while (true) {
if (!((i_434 < 5D))) break;
double u_436 = 0;
u_436 = (i_434 / 4D);
PushC(o_348, ref _mc369[24], Call(P__41, V.Undef, Call(X__351, V.Undef, ((V)(((-0.12) + (u_436 * 0.3))))), Call(Y_350, V.Undef, ((V)((0.56 - (u_436 * 0.24))))), ((V)(3.4)), ((V)(1.6)), ((V)(3D)), ((V)("#b8714a")), Lit(ref _sh[18], _ln[18], ((V)(0.5)))));
i_434++;
}
}
InvokeC(o_348, "push", ref _mc369[25], Call(bar_47, V.Undef, Call(X__351, V.Undef, ((V)(0.14))), Call(Y_350, V.Undef, ((V)(0.24))), Call(X__351, V.Undef, ((V)(0.26))), Call(Y_350, V.Undef, ((V)(0.36))), ((V)(2.4)), ((V)(4D)), ((V)("#e2554a"))), Call(bar_47, V.Undef, Call(X__351, V.Undef, ((V)(0.14))), Call(Y_350, V.Undef, ((V)(0.36))), Call(X__351, V.Undef, ((V)(0.26))), Call(Y_350, V.Undef, ((V)(0.24))), ((V)(2.4)), ((V)(4D)), ((V)("#e2554a"))), Call(star_46, V.Undef, Call(X__351, V.Undef, ((V)((-0.3)))), Call(Y_350, V.Undef, ((V)(0.16))), ((V)(4D)), ((V)(3D)), ((V)("#4a6fd6"))));
return Tup.Of(o_348);
}
return new Tup(Call(P__41, V.Undef, ((V)(0D)), y0_346, W_344, H_345, ((V)(1D)), GetC(P_343, "aL", ref _ic368[17])));
return default;
}, 5, "", true);
poster_52 = Fn((V _arrowThis444, int _argc437, V S_443, V _a440, V _a441, V _a442, V[] _rest438) => {
IC[] _ic448 = _ic;
V k_445 = default;
double W_446 = 0;
double Hh_447 = 0;
k_445 = GetC(S_443, "k", ref _ic448[18]);
W_446 = 62D;
Hh_447 = 82D;
return Lit(ref _sh[19], _ln[19], ((V)(76D)), ((V)(8D)), ((V)("wall")), ((V)(36D)), Fn((V _arrowThis456, int _argc449, V P_455, V _a452, V _a453, V _a454, V[] _rest450) => {
IC[] _ic457 = _ic;
return new ArrBuilder().Spread(Call(frame_50, V.Undef, k_445, P_455, ((V)(W_446)), ((V)(Hh_447)), ((V)(6D)))).Spread(Call(art_51, V.Undef, GetC(S_443, "v", ref _ic457[19]), P_455, ((V)(W_446)), ((V)(Hh_447)), ((V)(6D)))).V;
}, 1, "build", true));
return default;
}, 1, "", true);
gallery_53 = Fn((V _arrowThis465, int _argc458, V S_464, V _a461, V _a462, V _a463, V[] _rest459) => {
return Lit(ref _sh[21], _ln[21], ((V)(110D)), ((V)(8D)), ((V)("wall")), ((V)(44D)), Fn((V _arrowThis473, int _argc466, V P_472, V _a469, V _a470, V _a471, V[] _rest467) => {
MC[] _mc536 = _mc;
IC[] _ic476 = _ic;
V k_474 = default;
V o_475 = default;
k_474 = GetC(S_464, "k", ref _ic476[20]);
o_475 = Arr();
InvokeC(Arr(Arr(((V)((-36D))), ((V)(12D)), ((V)(26D)), ((V)(32D)), ((V)("sun"))), Arr(((V)(2D)), ((V)(4D)), ((V)(34D)), ((V)(44D)), ((V)("pal"))), Arr(((V)(38D)), ((V)(18D)), ((V)(24D)), ((V)(28D)), ((V)("heart")))), "forEach", ref _mc536[33], Fn((V _arrowThis494, int _argc477, V _a479, V _a480, V _a481, V _a482, V[] _rest478) => {
MC[] _mc534 = _mc;
IC[] _ic535 = _ic;
V fr_495 = default;
V x_485 = default;
V y_487 = default;
V w_489 = default;
V h_491 = default;
V v_493 = default;
{ V _t483 = ListOf(_a479);
{ V _t484 = GetIdx(_t483, 0D);
x_485 = _t484; }
{ V _t486 = GetIdx(_t483, 1D);
y_487 = _t486; }
{ V _t488 = GetIdx(_t483, 2D);
w_489 = _t488; }
{ V _t490 = GetIdx(_t483, 3D);
h_491 = _t490; }
{ V _t492 = GetIdx(_t483, 4D);
v_493 = _t492; }
}
fr_495 = Call(frame_50, V.Undef, k_474, P_472, w_489, h_491, y_487);
InvokeC(fr_495, "forEach", ref _mc534[30], Fn((V _arrowThis503, int _argc496, V s_502, V _a499, V _a500, V _a501, V[] _rest497) => {
MC[] _mc525 = _mc;
IC[] _ic505 = _ic;
V U_504 = default;
U_504 = New(GV("Set", ref _ic505[22]), GetC(s_502, "pts", ref _ic505[21]));
InvokeC(GetC(s_502, "faces", ref _ic505[24]), "forEach", ref _mc525[28], Fn((V _arrowThis513, int _argc506, V F_512, V _a509, V _a510, V _a511, V[] _rest507) => {
MC[] _mc524 = _mc;
IC[] _ic523 = _ic;
return InvokeC(GetC(F_512, "q", ref _ic523[23]), "forEach", ref _mc524[27], Fn((V _arrowThis521, int _argc514, V p_520, V _a517, V _a518, V _a519, V[] _rest515) => {
MC[] _mc522 = _mc;
return InvokeC(U_504, "add", ref _mc522[26], p_520);
}, 1, "", true));
}, 1, "", true));
InvokeC(U_504, "forEach", ref _mc525[29], Fn((V _arrowThis533, int _argc526, V p_532, V _a529, V _a530, V _a531, V[] _rest527) => {
return OpSetK(p_532, ((V)(0D)), 0, x_485);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeSpread(o_475, "push", new ArrBuilder().Spread(fr_495).V);
if (SEqS(v_493, "sun")) {
InvokeC(o_475, "push", ref _mc534[31], Call(P__41, V.Undef, x_485, y_487, w_489, h_491, ((V)(1D)), ((V)("#bfe4ff"))), Call(D__42, V.Undef, x_485, Add(y_487, ((V)((ToNum(h_491) * 0.6)))), ((V)((ToNum(w_489) * 0.2))), ((V)(2D)), ((V)("#ffd23f"))), Call(P__41, V.Undef, x_485, y_487, w_489, ((V)((ToNum(h_491) * 0.3))), ((V)(2D)), LEAF2_31, Lit(ref _sh[20], _ln[20], ((V)(1D)))));
} else {
if (SEqS(v_493, "pal")) {
Invoke(o_475, "push", Call(P__41, V.Undef, x_485, y_487, w_489, h_491, ((V)(1D)), GetC(P_472, "aL", ref _ic535[25])), Call(D__42, V.Undef, x_485, Add(y_487, ((V)((ToNum(h_491) * 0.42)))), ((V)((ToNum(w_489) * 0.3))), ((V)(2D)), GetC(P_472, "b", ref _ic535[26])), Call(D__42, V.Undef, ((V)((ToNum(x_485) - 4D))), Add(y_487, ((V)((ToNum(h_491) * 0.46)))), ((V)(1.8)), ((V)(3D)), INK_29), Call(D__42, V.Undef, Add(x_485, ((V)(4D))), Add(y_487, ((V)((ToNum(h_491) * 0.46)))), ((V)(1.8)), ((V)(3D)), INK_29), Call(A__45, V.Undef, x_485, Add(y_487, ((V)((ToNum(h_491) * 0.4)))), ((V)(3D)), ((V)(1.1)), ((V)((PI_38 * 1.15))), ((V)((PI_38 * 1.85))), ((V)(3D)), INK_29));
} else {
InvokeC(o_475, "push", ref _mc534[32], Call(P__41, V.Undef, x_485, y_487, w_489, h_491, ((V)(1D)), CR_24), Call(D__42, V.Undef, ((V)((ToNum(x_485) - 3.6))), Add(y_487, ((V)((ToNum(h_491) * 0.56)))), ((V)(4.4)), ((V)(2D)), ((V)("#e2554a"))), Call(D__42, V.Undef, Add(x_485, ((V)(3.6))), Add(y_487, ((V)((ToNum(h_491) * 0.56)))), ((V)(4.4)), ((V)(2D)), ((V)("#e2554a"))), Call(T__44, V.Undef, Arr(Arr(((V)((ToNum(x_485) - 8D))), Add(y_487, ((V)((ToNum(h_491) * 0.53))))), Arr(Add(x_485, ((V)(8D))), Add(y_487, ((V)((ToNum(h_491) * 0.53))))), Arr(x_485, Add(y_487, ((V)((ToNum(h_491) * 0.26)))))), ((V)(2D)), ((V)("#e2554a"))));
}
}
return default;
}, 1, "", true));
return o_475;
return default;
}, 1, "build", true));
}, 1, "", true);
handsAt_54 = FnTup((V _arrowThis546, int _argc537, V cy_543, V R_544, V z_545, V _a542, V[] _rest538) => {
return new Tup(Call(bar_47, V.Undef, ((V)(0D)), cy_543, ((V)(0D)), Add(cy_543, ((V)((ToNum(R_544) * 0.5)))), ((V)(2.6)), z_545, INK_29, Lit(ref _sh[22], _ln[22], ((V)(1D)))), Call(bar_47, V.Undef, ((V)(0D)), cy_543, ((V)((ToNum(R_544) * 0.62))), Add(cy_543, ((V)((ToNum(R_544) * 0.36)))), ((V)(1.8)), Add(z_545, ((V)(1D))), INK_29, Lit(ref _sh[23], _ln[23], ((V)(1D)))), Call(D__42, V.Undef, ((V)(0D)), cy_543, ((V)(2.2)), Add(z_545, ((V)(2D))), ((V)("#e2554a")), Lit(ref _sh[24], _ln[24], ((V)(1D)))));
}, 3, "", true);
wallClock_55 = Fn((V _arrowThis554, int _argc547, V S_553, V _a550, V _a551, V _a552, V[] _rest548) => {
IC[] _ic558 = _ic;
V k_555 = default;
double cy_556 = 0;
double R_557 = 0;
k_555 = GetC(S_553, "k", ref _ic558[27]);
cy_556 = (SEqS(k_555, "cot") ? 60D : 26D);
R_557 = (SEqS(k_555, "cot") ? 13D : 22D);
return Lit(ref _sh[29], _ln[29], ((V)(((SEqS(k_555, "retro") || SEqS(k_555, "royal")) ? 76D : 54D))), ((V)(8D)), ((V)("wall")), ((V)((SEqS(k_555, "cot") ? 16D : 64D))), ((V)("clock")), Arr(((V)(0D)), ((V)(cy_556)), ((V)(4D))), Fn((V _arrowThis566, int _argc559, V P_565, V _a562, V _a563, V _a564, V[] _rest560) => {
MC[] _mc582 = _mc;
IC[] _ic568 = _ic;
V o_567 = default;
o_567 = Arr();
if (SEqS(k_555, "cot")) {
Invoke(o_567, "push", Call(prismZ_18, V.Undef, ((V)((-4D))), ((V)(0D)), Arr(Arr(((V)((-24D))), ((V)(36D))), Arr(((V)(24D)), ((V)(36D))), Arr(((V)(24D)), ((V)(72D))), Arr(((V)(0D)), ((V)(92D))), Arr(((V)((-24D))), ((V)(72D)))), GetC(P_565, "w", ref _ic568[28])), Call(T__44, V.Undef, Arr(Arr(((V)((-28D))), ((V)(70D))), Arr(((V)(0D)), ((V)(96D))), Arr(((V)(0D)), ((V)(90D))), Arr(((V)((-24D))), ((V)(68D)))), ((V)(1D)), GetC(P_565, "b", ref _ic568[29])), Call(T__44, V.Undef, Arr(Arr(((V)(28D)), ((V)(70D))), Arr(((V)(0D)), ((V)(96D))), Arr(((V)(0D)), ((V)(90D))), Arr(((V)(24D)), ((V)(68D)))), ((V)(1D)), GetC(P_565, "b", ref _ic568[30])), Call(P__41, V.Undef, ((V)(0D)), ((V)(76D)), ((V)(10D)), ((V)(9D)), ((V)(1D)), Call(shade_19, V.Undef, GetC(P_565, "w", ref _ic568[31]), ((V)(0.7))), Lit(ref _sh[25], _ln[25], ((V)(1D)))), Call(D__42, V.Undef, ((V)(0D)), ((V)(82D)), ((V)(2.6)), ((V)(2D)), ((V)("#ffd23f"))));
InvokeC(Arr(Arr(((V)((-8D))), ((V)(8D))), Arr(((V)(8D)), ((V)(14D)))), "forEach", ref _mc582[35], Fn((V _arrowThis580, int _argc569, V _a571, V _a572, V _a573, V _a574, V[] _rest570) => {
MC[] _mc581 = _mc;
V x_577 = default;
V y_579 = default;
{ V _t575 = ListOf(_a571);
{ V _t576 = GetIdx(_t575, 0D);
x_577 = _t576; }
{ V _t578 = GetIdx(_t575, 1D);
y_579 = _t578; }
}
return InvokeC(o_567, "push", ref _mc581[34], Call(P__41, V.Undef, x_577, y_579, ((V)(1.2)), ((V)((36D - ToNum(y_579)))), ((V)(0.5)), ((V)("#8a8f94")), Lit(ref _sh[26], _ln[26], ((V)(0D)))), Call(E__43, V.Undef, x_577, y_579, ((V)(3.4)), ((V)(6D)), ((V)(1D)), ((V)("#8a5a34"))));
}, 1, "", true));
{
V i_583 = default;
i_583 = ((V)(0D));
while (true) {
V i_583_it = i_583;
if (!(LtN(i_583_it, 4D))) break;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc582[37], Fn((V _arrowThis592, int _argc585, V s_591, V _a588, V _a589, V _a590, V[] _rest586) => {
MC[] _mc593 = _mc;
return PushC(o_567, ref _mc593[36], Call(T__44, V.Undef, Arr(Arr(((V)((ToNum(s_591) * 22D))), ((V)((40D + (ToNum(i_583_it) * 6D))))), Arr(((V)((ToNum(s_591) * 28D))), ((V)((43D + (ToNum(i_583_it) * 6D))))), Arr(((V)((ToNum(s_591) * 22D))), ((V)((46D + (ToNum(i_583_it) * 6D)))))), ((V)(1D)), LEAF2_31));
}, 1, "", true));
i_583 = i_583_it;
PostInc(ref i_583, 1D);
}
}
PushC(o_567, ref _mc582[38], Call(D__42, V.Undef, ((V)(0D)), ((V)(cy_556)), ((V)(R_557)), ((V)(1D)), CR_24));
} else {
if ((SEqS(k_555, "retro") || SEqS(k_555, "royal"))) {
V rc_594 = default;
rc_594 = (SEqS(k_555, "royal") ? GOLD_22 : CH_23);
{
double i_595 = 0;
i_595 = 0D;
while (true) {
if (!((i_595 < 12D))) break;
double a_597 = 0;
double L_598 = 0;
a_597 = (((i_595 / 12D) * PI_38) * 2D);
L_598 = (NumTruthy((i_595 % 2D)) ? 30D : 36D);
InvokeC(o_567, "push", ref _mc582[39], Call(bar_47, V.Undef, ((V)((FdLibm.Cos(a_597) * 12D))), ((V)((cy_556 + (FdLibm.Sin(a_597) * 12D)))), ((V)((FdLibm.Cos(a_597) * L_598))), ((V)((cy_556 + (FdLibm.Sin(a_597) * L_598)))), ((V)(3D)), ((V)(0D)), rc_594), Call(ball_14, V.Undef, ((V)((FdLibm.Cos(a_597) * L_598))), ((V)(((cy_556 + (FdLibm.Sin(a_597) * L_598)) - 3D))), ((V)(0D)), ((V)(3D)), (NumTruthy((i_595 % 2D)) ? rc_594 : ((V)((SEqS(k_555, "royal") ? "#7a1e2c" : "#e2554a")))), Lit(ref _sh[27], _ln[27], ((V)(3D)), ((V)(8D)), ((V)(100D)))));
i_595++;
}
}
InvokeC(o_567, "push", ref _mc582[40], Call(disc_16, V.Undef, ((V)(0D)), ((V)(cy_556)), ((V)((-4D))), ((V)(17D)), ((V)(4D)), rc_594), Call(D__42, V.Undef, ((V)(0D)), ((V)(cy_556)), ((V)(14D)), ((V)(1D)), ((V)((SEqS(k_555, "royal") ? "#f4f1ea" : "#5cc8c0")))));
} else {
V rim_599 = default;
rim_599 = (SEqS(k_555, "junk") ? TIN_27 : (SEqS(k_555, "mod") ? DK_26 : ((V)("#c98d52"))));
InvokeC(o_567, "push", ref _mc582[41], Call(disc_16, V.Undef, ((V)(0D)), ((V)(cy_556)), ((V)((-4D))), ((V)(R_557)), ((V)(4D)), rim_599), Call(D__42, V.Undef, ((V)(0D)), ((V)(cy_556)), ((V)((R_557 - 3D))), ((V)(1D)), (SEqS(k_555, "candy") ? ((V)("#d9a066")) : (SEqS(k_555, "mod") ? WH_25 : ((V)("#f3ead2"))))));
if (SEqS(k_555, "candy")) {
PushC(o_567, ref _mc582[42], Call(A__45, V.Undef, ((V)(0D)), ((V)(cy_556)), ((V)((R_557 - 2D))), ((V)(3.4)), ((V)(0D)), ((V)((PI_38 * 2D))), ((V)(2D)), GetC(P_565, "a", ref _ic568[32])));
InvokeC(Arr(Arr(((V)((-8D))), ((V)(6D))), Arr(((V)(9D)), ((V)(4D))), Arr(((V)((-4D))), ((V)((-9D)))), Arr(((V)(8D)), ((V)((-8D)))), Arr(((V)((-11D))), ((V)((-3D))))), "forEach", ref _mc582[44], Fn((V _arrowThis611, int _argc600, V _a602, V _a603, V _a604, V _a605, V[] _rest601) => {
MC[] _mc612 = _mc;
V x_608 = default;
V y_610 = default;
{ V _t606 = ListOf(_a602);
{ V _t607 = GetIdx(_t606, 0D);
x_608 = _t607; }
{ V _t609 = GetIdx(_t606, 1D);
y_610 = _t609; }
}
return PushC(o_567, ref _mc612[43], Call(D__42, V.Undef, x_608, Add(((V)(cy_556)), y_610), ((V)(1.8)), ((V)(2D)), ((V)("#6b3f22"))));
}, 1, "", true));
InvokeSpread(o_567, "push", new ArrBuilder().Spread(Call(spr_36, V.Undef, ((V)(0D)), ((V)((cy_556 + R_557))), ((V)(1D)), ((V)(R_557)), ((V)(1D)), ((V)(5D)))).V);
}
if (SEqS(k_555, "junk")) {
InvokeC(o_567, "push", ref _mc582[45], Call(bar_47, V.Undef, ((V)((-10D))), ((V)((cy_556 + 14D))), ((V)((-2D))), ((V)((cy_556 + 4D))), ((V)(0.8)), ((V)(2D)), ((V)("#8a8f94"))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(((cy_556 + R_557) - 2D))), ((V)(0D)), ((V)(3D)), TIN_27, Lit(ref _sh[28], _ln[28], ((V)(3D)), ((V)(8D)))));
}
}
}
{
double i_613 = 0;
i_613 = 0D;
while (true) {
if (!((i_613 < 12D))) break;
double a_615 = 0;
double rr_616 = 0;
a_615 = (((i_613 / 12D) * PI_38) * 2D);
rr_616 = ((SEqS(k_555, "retro") || SEqS(k_555, "royal")) ? 11D : (R_557 - 6.5));
PushC(o_567, ref _mc582[46], (Truthy(((SEqS(k_555, "mod") ? V.True : V.False) is var _t617 && !Truthy(_t617) ? _t617 : ((V)((i_613 % 3D))))) ? V.Null : Call(D__42, V.Undef, ((V)((FdLibm.Cos(a_615) * rr_616))), ((V)((cy_556 + (FdLibm.Sin(a_615) * rr_616)))), ((V)((NumTruthy((i_613 % 3D)) ? 0.9 : 1.5))), ((V)(2D)), INK_29)));
i_613++;
}
}
InvokeSpread(o_567, "push", new ArrBuilder().Spread(Call(handsAt_54, V.Undef, ((V)(cy_556)), ((V)(((SEqS(k_555, "retro") || SEqS(k_555, "royal")) ? 14D : (R_557 - 3D)))), ((V)(3D)))).V);
return InvokeC(o_567, "filter", ref _mc582[47], GV("Boolean", ref _ic568[33]));
return default;
}, 1, "build", true));
return default;
}, 1, "", true);
wallShelf_56 = Fn((V _arrowThis625, int _argc618, V S_624, V _a621, V _a622, V _a623, V[] _rest619) => {
return Lit(ref _sh[34], _ln[34], ((V)(98D)), ((V)(26D)), ((V)("wall")), ((V)(46D)), ((V)(19D)), Fn((V _arrowThis633, int _argc626, V P_632, V _a629, V _a630, V _a631, V[] _rest627) => {
MC[] _mc640 = _mc;
IC[] _ic637 = _ic;
V k_634 = default;
V c_635 = default;
V o_636 = default;
k_634 = GetC(S_624, "k", ref _ic637[34]);
c_635 = (SEqS(k_634, "junk") ? OLD_28 : (SEqS(k_634, "cot") ? GetC(P_632, "w", ref _ic637[35]) : (SEqS(k_634, "retro") ? CH_23 : (SEqS(k_634, "mod") ? ((V)("#e0bb86")) : (SEqS(k_634, "candy") ? GetC(P_632, "a", ref _ic637[36]) : ((V)("#f4f1ea")))))));
o_636 = Arr();
if (SEqS(k_634, "candy")) {
{
double i_638 = 0;
i_638 = 0D;
while (true) {
if (!((i_638 < 6D))) break;
PushC(o_636, ref _mc640[48], Call(ball_14, V.Undef, ((V)(((-40D) + (i_638 * 16D)))), ((V)((8D + ((i_638 % 2D) * 2D)))), ((V)(0D)), ((V)(10D)), (NumTruthy((i_638 % 2D)) ? WH_25 : GetC(P_632, "aL", ref _ic637[37])), Lit(ref _sh[30], _ln[30], ((V)(0.6)), ((V)(4D)), ((V)(12D)))));
i_638++;
}
}
PushC(o_636, ref _mc640[49], Call(box_12, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(96D)), ((V)(5D)), ((V)(24D)), WH_25, Lit(ref _sh[31], _ln[31], ((V)(8D)))));
return o_636;
}
PushC(o_636, ref _mc640[50], Call(box_12, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(94D)), ((V)((SEqS(k_634, "mod") ? 6D : 5D))), ((V)(24D)), c_635, Lit(ref _sh[32], _ln[32], ((V)((SEqS(k_634, "retro") ? 6D : 2D))), ((V)(1D)))));
if (!SEqS(k_634, "mod")) {
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _mc640[52], Fn((V _arrowThis648, int _argc641, V x_647, V _a644, V _a645, V _a646, V[] _rest642) => {
MC[] _mc649 = _mc;
return PushC(o_636, ref _mc649[51], Call(prism_17, V.Undef, ((V)((ToNum(x_647) - 1.6))), Add(x_647, ((V)(1.6))), Arr(Arr(((V)((-12D))), ((V)(14D))), Arr(((V)(8D)), ((V)(14D))), Arr(((V)((-12D))), ((V)((SEqS(k_634, "royal") ? (-4D) : 0D))))), (SEqS(k_634, "royal") ? GOLD_22 : (SEqS(k_634, "retro") ? CH_23 : (SEqS(k_634, "junk") ? ((V)("#8a8f94")) : Call(shade_19, V.Undef, c_635, ((V)(0.8))))))));
}, 1, "", true));
}
if (SEqS(k_634, "royal")) {
InvokeC(o_636, "push", ref _mc640[53], Call(box_12, V.Undef, ((V)(0D)), ((V)(13D)), ((V)(0D)), ((V)(98D)), ((V)(2D)), ((V)(26D)), GOLD_22, Lit(ref _sh[33], _ln[33], ((V)(3D)))), Call(jewel_35, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(12D)), ((V)(2.6))));
}
if (SEqS(k_634, "cot")) {
{
double i_650 = 0;
i_650 = 0D;
while (true) {
if (!((i_650 < 9D))) break;
PushC(o_636, ref _mc640[54], Call(D__42, V.Undef, ((V)(((-40D) + (i_650 * 10D)))), ((V)(11.5)), ((V)(2.6)), ((V)(((12D * 2D) + 1D))), Call(shade_19, V.Undef, c_635, ((V)(0.9)))));
i_650++;
}
}
}
return o_636;
return default;
}, 1, "build", true));
}, 1, "", true);
glass_57 = Fn((V _arrowThis664, int _argc652, V o_658, V x_659, V y_660, V a_661, V[] _rest653) => {
MC[] _mc665 = _mc;
V b_662 = default;
V n_663 = default;
b_662 = (_argc652 > 4 ? _rest653[0] : V.Undef);
n_663 = (_argc652 > 5 ? _rest653[1] : V.Undef);
InvokeC(o_658, "push", ref _mc665[55], Call(E__43, V.Undef, x_659, y_660, a_661, b_662, n_663, GL_39, Lit(ref _sh[35], _ln[35], ((V)(1D)))), Call(bar_47, V.Undef, ((V)((ToNum(x_659) - (ToNum(a_661) * 0.5)))), ((V)((ToNum(y_660) - (ToNum(b_662) * 0.1)))), ((V)((ToNum(x_659) - (ToNum(a_661) * 0.05)))), Add(y_660, ((V)((ToNum(b_662) * 0.55)))), ((V)(Max(2D, (ToNum(a_661) * 0.14)))), Add(n_663, ((V)(1D))), WH_25), Call(bar_47, V.Undef, ((V)((ToNum(x_659) - (ToNum(a_661) * 0.15)))), ((V)((ToNum(y_660) - (ToNum(b_662) * 0.35)))), Add(x_659, ((V)((ToNum(a_661) * 0.18)))), Add(y_660, ((V)((ToNum(b_662) * 0.2)))), ((V)(Max(1.2, (ToNum(a_661) * 0.07)))), Add(n_663, ((V)(1D))), WH_25));
return o_658;
return default;
}, 6, "", true);
mirror_58 = Fn((V _arrowThis673, int _argc666, V S_672, V _a669, V _a670, V _a671, V[] _rest667) => {
IC[] _ic675 = _ic;
V k_674 = default;
k_674 = GetC(S_672, "k", ref _ic675[38]);
return Lit(ref _sh[45], _ln[45], ((V)((SEqS(k_674, "retro") ? 80D : 60D))), ((V)(8D)), ((V)("wall")), ((V)((SEqS(k_674, "mod") ? 16D : 36D))), Fn((V _arrowThis683, int _argc676, V P_682, V _a679, V _a680, V _a681, V[] _rest677) => {
MC[] _mc685 = _mc;
IC[] _ic686 = _ic;
V o_684 = default;
o_684 = Arr();
if (SEqS(k_674, "junk")) {
PushC(o_684, ref _mc685[56], Call(disc_16, V.Undef, ((V)(0D)), ((V)(26D)), ((V)((-4D))), ((V)(24D)), ((V)(4D)), TIN_27));
Call(glass_57, V.Undef, o_684, ((V)(0D)), ((V)(26D)), ((V)(21D)), ((V)(21D)), ((V)(1D)));
InvokeC(o_684, "push", ref _mc685[57], Call(bar_47, V.Undef, ((V)((-6D))), ((V)(40D)), ((V)(4D)), ((V)(22D)), ((V)(0.9)), ((V)(3D)), ((V)("#7a8a94"))), Call(bar_47, V.Undef, ((V)(4D)), ((V)(22D)), ((V)((-2D))), ((V)(12D)), ((V)(0.9)), ((V)(3D)), ((V)("#7a8a94"))), Call(P__41, V.Undef, ((V)(14D)), ((V)(38D)), ((V)(12D)), ((V)(4D)), ((V)(4D)), ((V)("#f6e7a8")), Lit(ref _sh[36], _ln[36], ((V)(1D)))));
return o_684;
}
if (SEqS(k_674, "cot")) {
PushC(o_684, ref _mc685[58], Call(solid_11, V.Undef, Lit(ref _sh[37], _ln[37], ((V)("z")), ((V)("el")), Arr(((V)(0D)), ((V)(32D))), ((V)(24D)), ((V)(32D)), ((V)(22D)), Arr(Arr(((V)((-4D))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)))), GetC(P_682, "w", ref _ic686[39]))));
Call(glass_57, V.Undef, o_684, ((V)(0D)), ((V)(32D)), ((V)(19D)), ((V)(27D)), ((V)(1D)));
PushC(o_684, ref _mc685[59], Call(D__42, V.Undef, ((V)(0D)), ((V)(66D)), ((V)(3.4)), ((V)(2D)), GetC(P_682, "b", ref _ic686[40])));
return o_684;
}
if (SEqS(k_674, "retro")) {
InvokeC(o_684, "push", ref _mc685[60], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-2D))), ((V)(76D)), ((V)(64D)), ((V)(4D)), CH_23, Lit(ref _sh[38], _ln[38], ((V)(12D)))), Call(P__41, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(60D)), ((V)(52D)), ((V)(1D)), GL_39, Lit(ref _sh[39], _ln[39], ((V)(8D)), ((V)(1D)))), Call(bar_47, V.Undef, ((V)((-20D))), ((V)(14D)), ((V)((-6D))), ((V)(48D)), ((V)(5D)), ((V)(2D)), WH_25), Call(bar_47, V.Undef, ((V)((-6D))), ((V)(16D)), ((V)(2D)), ((V)(34D)), ((V)(2.4)), ((V)(2D)), WH_25));
{
double i_687 = 0;
i_687 = 0D;
while (true) {
if (!((i_687 < 12D))) break;
double p_689 = 0;
double x_690 = 0;
double y_691 = 0;
p_689 = (i_687 / 12D);
x_690 = ((p_689 < 0.25) ? (-34D) : ((p_689 < 0.5) ? ((-30D) + (((p_689 - 0.25) * 4D) * 60D)) : ((p_689 < 0.75) ? 34D : (30D - (((p_689 - 0.75) * 4D) * 60D)))));
y_691 = ((p_689 < 0.25) ? (6D + ((p_689 * 4D) * 52D)) : ((p_689 < 0.5) ? 60D : ((p_689 < 0.75) ? (60D - (((p_689 - 0.5) * 4D) * 52D)) : 3D)));
PushC(o_684, ref _mc685[61], Call(ball_14, V.Undef, ((V)(x_690)), ((V)((y_691 - 3D))), ((V)(1D)), ((V)(3.2)), ((V)("#fff3c4")), Lit(ref _sh[40], _ln[40], ((V)(1D)), ((V)(3D)), ((V)(8D)), ((V)(600D)))));
i_687++;
}
}
return o_684;
}
if (SEqS(k_674, "mod")) {
InvokeC(o_684, "push", ref _mc685[62], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-2D))), ((V)(46D)), ((V)(96D)), ((V)(4D)), DK_26, Lit(ref _sh[41], _ln[41], ((V)(22D)))), Call(P__41, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(40D)), ((V)(90D)), ((V)(1D)), GL_39, Lit(ref _sh[42], _ln[42], ((V)(19D)), ((V)(1D)))), Call(bar_47, V.Undef, ((V)((-12D))), ((V)(16D)), ((V)(0D)), ((V)(70D)), ((V)(4D)), ((V)(2D)), WH_25), Call(bar_47, V.Undef, ((V)((-2D))), ((V)(30D)), ((V)(6D)), ((V)(52D)), ((V)(2D)), ((V)(2D)), WH_25));
return o_684;
}
if (SEqS(k_674, "candy")) {
{
double i_692 = 0;
i_692 = 0D;
while (true) {
if (!((i_692 < 10D))) break;
double a_694 = 0;
a_694 = (((i_692 / 10D) * PI_38) * 2D);
PushC(o_684, ref _mc685[63], Call(ball_14, V.Undef, ((V)((FdLibm.Cos(a_694) * 24D))), ((V)(((30D + (FdLibm.Sin(a_694) * 24D)) - 8D))), ((V)((-1D))), ((V)(9D)), (NumTruthy((i_692 % 2D)) ? WH_25 : GetC(P_682, "aL", ref _ic686[41])), Lit(ref _sh[43], _ln[43], ((V)(4D)), ((V)(12D)))));
i_692++;
}
}
Call(glass_57, V.Undef, o_684, ((V)(0D)), ((V)(30D)), ((V)(20D)), ((V)(20D)), ((V)(3D)));
return o_684;
}
PushC(o_684, ref _mc685[64], Call(solid_11, V.Undef, Lit(ref _sh[44], _ln[44], ((V)("z")), ((V)("el")), Arr(((V)(0D)), ((V)(32D))), ((V)(26D)), ((V)(34D)), ((V)(22D)), Arr(Arr(((V)((-4D))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)))), GOLD_22)));
Call(glass_57, V.Undef, o_684, ((V)(0D)), ((V)(32D)), ((V)(20D)), ((V)(28D)), ((V)(1D)));
InvokeC(o_684, "push", ref _mc685[65], Call(T__44, V.Undef, Arr(Arr(((V)((-12D))), ((V)(64D))), Arr(((V)((-12D))), ((V)(76D))), Arr(((V)((-6D))), ((V)(70D))), Arr(((V)(0D)), ((V)(80D))), Arr(((V)(6D)), ((V)(70D))), Arr(((V)(12D)), ((V)(76D))), Arr(((V)(12D)), ((V)(64D)))), ((V)(2D)), GOLD_22), Call(D__42, V.Undef, ((V)(0D)), ((V)(72D)), ((V)(2.6)), ((V)(3D)), ((V)("#7a1e2c"))), Call(D__42, V.Undef, ((V)((-26D))), ((V)(32D)), ((V)(3D)), ((V)(2D)), ((V)("#7a1e2c"))), Call(D__42, V.Undef, ((V)(26D)), ((V)(32D)), ((V)(3D)), ((V)(2D)), ((V)("#7a1e2c"))));
return o_684;
return default;
}, 1, "build", true));
return default;
}, 1, "", true);
BC_59 = Arr(((V)("#e2554a")), ((V)("#4a6fd6")), ((V)("#ffd23f")), ((V)("#7fc66a")), ((V)("#8f7bff")), ((V)("#ffa940")), ((V)("#5cc8c0")), ((V)("#f4f1ea")));
books_60 = Fn((V _arrowThis709, int _argc695, V o_701, V x0_702, V x1_703, V y_704, V[] _rest696) => {
MC[] _mc713 = _mc;
V x_710 = default;
V z_705 = default;
V hMax_706 = default;
V r_707 = default;
V cols_708 = default;
z_705 = (_argc695 > 4 ? _rest696[0] : V.Undef);
hMax_706 = (_argc695 > 5 ? _rest696[1] : V.Undef);
r_707 = (_argc695 > 6 ? _rest696[2] : V.Undef);
cols_708 = (_argc695 > 7 ? _rest696[3] : V.Undef);
x_710 = x0_702;
while (LtN(x_710, (ToNum(x1_703) - 4D))) {
double w_711 = 0;
double h_712 = 0;
w_711 = (4D + System.Math.Floor((ToNum(Call(r_707, V.Undef)) * 5D)));
h_712 = (ToNum(hMax_706) * (0.72 + (ToNum(Call(r_707, V.Undef)) * 0.28)));
if (Gt(Add(x_710, ((V)(w_711))), x1_703)) {
break;
}
if ((LtN(Call(r_707, V.Undef), 0.12) && Lt(Add(x_710, ((V)(12D))), x1_703))) {
PushC(o_701, ref _mc713[66], Call(box_12, V.Undef, Add(x_710, ((V)(6D))), y_704, z_705, ((V)(12D)), ((V)(5D)), ((V)((h_712 * 0.7))), GetIdx(cols_708, System.Math.Floor((ToNum(Call(r_707, V.Undef)) * ToNum(GetLen(cols_708))))), Lit(ref _sh[46], _ln[46], ((V)(1D)))));
x_710 = Add(x_710, ((V)(14D)));
continue;
}
PushC(o_701, ref _mc713[67], Call(box_12, V.Undef, Add(x_710, ((V)((w_711 / 2D)))), y_704, z_705, ((V)(w_711)), ((V)(h_712)), ((V)(18D)), GetIdx(cols_708, System.Math.Floor((ToNum(Call(r_707, V.Undef)) * ToNum(GetLen(cols_708))))), Lit(ref _sh[47], _ln[47], ((V)(1D)))));
x_710 = Add(x_710, ((V)((w_711 + 0.6))));
}
return default;
}, 8, "", true);
bookcase_61 = Fn((V _arrowThis721, int _argc714, V S_720, V _a717, V _a718, V _a719, V[] _rest715) => {
IC[] _ic725 = _ic;
V k_722 = default;
double Hh_723 = 0;
double W_724 = 0;
k_722 = GetC(S_720, "k", ref _ic725[42]);
Hh_723 = (SEqS(k_722, "royal") ? 166D : (SEqS(k_722, "mod") ? 132D : 150D));
W_724 = (SEqS(k_722, "mod") ? 120D : 96D);
return Lit(ref _sh[59], _ln[59], ((V)((W_724 + 8D))), ((V)(36D)), ((V)((Hh_723 + 1D))), Fn((V _arrowThis733, int _argc726, V P_732, V _a729, V _a730, V _a731, V[] _rest727) => {
MC[] _mc741 = _mc;
IC[] _ic740 = _ic;
V c_734 = default;
V r_735 = default;
V cols_736 = default;
V o_737 = default;
double n_738 = 0;
double gap_739 = 0;
c_734 = (SEqS(k_722, "junk") ? OLD_28 : (SEqS(k_722, "cot") ? GetC(P_732, "w", ref _ic740[43]) : (SEqS(k_722, "retro") ? GetC(P_732, "a", ref _ic740[44]) : (SEqS(k_722, "mod") ? ((V)("#e0bb86")) : (SEqS(k_722, "candy") ? GetC(P_732, "a", ref _ic740[45]) : ((V)("#f4f1ea")))))));
r_735 = Call(rnd_48, V.Undef, ((V)((7D + Hh_723))));
cols_736 = (SEqS(k_722, "candy") ? InvokeC(NE_21, "concat", ref _mc741[68], Arr(WH_25)) : (SEqS(k_722, "royal") ? Arr(((V)("#7a1e2c")), ((V)("#1f5a44")), ((V)("#4b2763")), GOLD_22, ((V)("#f3ead6"))) : BC_59));
o_737 = Arr();
if (SEqS(k_722, "mod")) {
PushC(o_737, ref _mc741[69], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-15D))), ((V)(W_724)), ((V)(Hh_723)), ((V)(4D)), Call(shade_19, V.Undef, c_734, ((V)(0.88)))));
{
double i_742 = 0;
i_742 = 0D;
while (true) {
if (!((i_742 <= 3D))) break;
InvokeC(o_737, "push", ref _mc741[70], Call(box_12, V.Undef, ((V)(0D)), ((V)(((i_742 * (Hh_723 - 4D)) / 3D))), ((V)(0D)), ((V)(W_724)), ((V)(4D)), ((V)(32D)), c_734, Lit(ref _sh[48], _ln[48], ((V)(1D)))), Call(box_12, V.Undef, ((V)(((((-W_724) / 2D) + 2D) + ((i_742 * (W_724 - 4D)) / 3D)))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(Hh_723)), ((V)(32D)), c_734));
i_742++;
}
}
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2D)), ((V)(1D))), Arr(((V)(1D)), ((V)(2D)))), "forEach", ref _mc741[71], Fn((V _arrowThis755, int _argc744, V _a746, V _a747, V _a748, V _a749, V[] _rest745) => {
V a_752 = default;
V b_754 = default;
{ V _t750 = ListOf(_a746);
{ V _t751 = GetIdx(_t750, 0D);
a_752 = _t751; }
{ V _t753 = GetIdx(_t750, 1D);
b_754 = _t753; }
}
return Call(books_60, V.Undef, o_737, ((V)(((((-W_724) / 2D) + 6D) + ((ToNum(a_752) * (W_724 - 4D)) / 3D)))), ((V)((((-W_724) / 2D) + ((ToNum(Add(a_752, ((V)(1D)))) * (W_724 - 4D)) / 3D)))), ((V)((4D + ((ToNum(b_754) * (Hh_723 - 4D)) / 3D)))), ((V)(2D)), ((V)(30D)), r_735, Arr(((V)("#c46a4a")), ((V)("#d9d5cd")), ((V)("#2c2d31")), WH_25, ((V)("#8e9a84"))));
}, 1, "", true));
InvokeC(o_737, "push", ref _mc741[72], Call(ball_14, V.Undef, ((V)(((((-W_724) / 2D) + 2D) + ((W_724 - 4D) / 6D)))), ((V)((4D + ((Hh_723 - 4D) / 3D)))), ((V)(0D)), ((V)(9D)), ((V)("#d8d4cc")), Lit(ref _sh[49], _ln[49], ((V)(1D)))), Call(ball_14, V.Undef, ((V)(((((-W_724) / 2D) + 2D) + ((W_724 - 4D) / 6D)))), ((V)((20D + ((Hh_723 - 4D) / 3D)))), ((V)(0D)), ((V)(9D)), LEAF_30, Lit(ref _sh[50], _ln[50], ((V)(0.8)))), Call(ball_14, V.Undef, ((V)(((W_724 / 2D) - ((W_724 - 4D) / 6D)))), ((V)(4D)), ((V)(0D)), ((V)(10D)), ((V)("#e8b04a")), Lit(ref _sh[51], _ln[51], ((V)(0.9)))));
return o_737;
}
Invoke(o_737, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-15D))), ((V)(W_724)), ((V)(Hh_723)), ((V)(4D)), Call(shade_19, V.Undef, c_734, ((V)(0.85)))), Call(box_12, V.Undef, ((V)((((-W_724) / 2D) - 2D))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(Hh_723)), ((V)(34D)), c_734, Lit(ref _sh[52], _ln[52], ((V)(1D)))), Call(box_12, V.Undef, ((V)(((W_724 / 2D) + 2D))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(Hh_723)), ((V)(34D)), c_734, Lit(ref _sh[53], _ln[53], ((V)(1D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)((Hh_723 - 5D))), ((V)(0D)), ((V)((W_724 + 10D))), ((V)(6D)), ((V)(36D)), c_734, Lit(ref _sh[54], _ln[54], ((V)(2D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_724 + 8D))), ((V)(8D)), ((V)(34D)), Call(shade_19, V.Undef, c_734, ((V)(0.9))), Lit(ref _sh[55], _ln[55], ((V)(1D)))));
n_738 = 4D;
gap_739 = ((Hh_723 - 13D) / n_738);
{
double i_756 = 0;
i_756 = 0D;
while (true) {
if (!((i_756 < n_738))) break;
double y_758 = 0;
y_758 = (8D + (i_756 * gap_739));
if (NumTruthy(i_756)) {
PushC(o_737, ref _mc741[73], Call(box_12, V.Undef, ((V)(0D)), ((V)((y_758 - 3D))), ((V)(0D)), ((V)(W_724)), ((V)(3D)), ((V)(32D)), c_734));
}
Call(books_60, V.Undef, o_737, ((V)((((-W_724) / 2D) + 2D))), ((V)(((W_724 / 2D) - 2D))), ((V)(y_758)), ((V)(2D)), ((V)((gap_739 - 8D))), r_735, cols_736);
i_756++;
}
}
if (SEqS(k_722, "junk")) {
PushC(o_737, ref _mc741[74], Call(box_12, V.Undef, ((V)((-20D))), ((V)((Hh_723 + 1D))), ((V)(2D)), ((V)(14D)), ((V)(10D)), ((V)(1D)), ((V)("#c9a85a")), Lit(ref _sh[56], _ln[56], ((V)(1D)))));
}
if (SEqS(k_722, "cot")) {
{
double i_759 = 0;
i_759 = 0D;
while (true) {
if (!((i_759 < 7D))) break;
PushC(o_737, ref _mc741[75], Call(D__42, V.Undef, ((V)(((((-W_724) / 2D) + 8D) + ((i_759 * (W_724 - 16D)) / 6D)))), ((V)((Hh_723 - 9D))), ((V)(3D)), ((V)(37D)), Call(shade_19, V.Undef, c_734, ((V)(0.92)))));
i_759++;
}
}
}
if (SEqS(k_722, "retro")) {
PushC(o_737, ref _mc741[76], Call(box_12, V.Undef, ((V)(0D)), ((V)(Hh_723)), ((V)(0D)), ((V)((W_724 + 12D))), ((V)(3D)), ((V)(38D)), CH_23, Lit(ref _sh[57], _ln[57], ((V)(4D)))));
}
if (SEqS(k_722, "candy")) {
InvokeSpread(o_737, "push", new ArrBuilder().Spread(Call(drips_37, V.Undef, ((V)(0D)), ((V)(Hh_723)), ((V)(18D)), ((V)(W_724)), GetC(P_732, "b", ref _ic740[46]), ((V)(6D)))).Spread(Call(spr_36, V.Undef, ((V)(0D)), ((V)((Hh_723 + 1D))), ((V)(0D)), ((V)((W_724 - 10D))), ((V)(26D)), ((V)(7D)))).V);
}
if (SEqS(k_722, "royal")) {
InvokeC(o_737, "push", ref _mc741[77], Call(prismZ_18, V.Undef, ((V)((-4D))), ((V)(4D)), Arr(Arr(((V)((-30D))), ((V)(Hh_723))), Arr(((V)((-20D))), ((V)((Hh_723 + 14D)))), Arr(((V)((-8D))), ((V)((Hh_723 + 6D)))), Arr(((V)(0D)), ((V)((Hh_723 + 20D)))), Arr(((V)(8D)), ((V)((Hh_723 + 6D)))), Arr(((V)(20D)), ((V)((Hh_723 + 14D)))), Arr(((V)(30D)), ((V)(Hh_723)))), GOLD_22), Call(jewel_35, V.Undef, ((V)(0D)), ((V)((Hh_723 + 20D))), ((V)(0D)), ((V)(4D))), Call(box_12, V.Undef, ((V)(0D)), ((V)((Hh_723 - 6D))), ((V)(0D)), ((V)((W_724 + 12D))), ((V)(2D)), ((V)(38D)), GOLD_22, Lit(ref _sh[58], _ln[58], ((V)(2D)))));
}
return o_737;
return default;
}, 1, "build", true));
return default;
}, 1, "", true);
lowShelf_62 = Fn((V _arrowThis768, int _argc761, V S_767, V _a764, V _a765, V _a766, V[] _rest762) => {
return Lit(ref _sh[66], _ln[66], ((V)(128D)), ((V)(40D)), ((V)(56D)), Fn((V _arrowThis776, int _argc769, V P_775, V _a772, V _a773, V _a774, V[] _rest770) => {
MC[] _mc787 = _mc;
IC[] _ic780 = _ic;
V k_777 = default;
V c_778 = default;
V o_779 = default;
k_777 = GetC(S_767, "k", ref _ic780[47]);
c_778 = (SEqS(k_777, "cot") ? GetC(P_775, "w", ref _ic780[48]) : (SEqS(k_777, "mod") ? ((V)("#e9e5dc")) : (SEqS(k_777, "candy") ? WH_25 : GetC(P_775, "w", ref _ic780[49]))));
o_779 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(124D)), ((V)(56D)), ((V)(38D)), c_778, Lit(ref _sh[60], _ln[60], ((V)(4D)), ((V)(2D)))));
{
double i_781 = 0;
i_781 = 0D;
while (true) {
if (!((i_781 < 4D))) break;
{
double j_783 = 0;
j_783 = 0D;
while (true) {
if (!((j_783 < 2D))) break;
double x_785 = 0;
double y_786 = 0;
x_785 = ((-45D) + (i_781 * 30D));
y_786 = (5D + (j_783 * 25D));
PushC(o_779, ref _mc787[78], Call(box_12, V.Undef, ((V)(x_785)), ((V)(y_786)), ((V)(17.4)), ((V)(26D)), ((V)(21D)), ((V)(1D)), Call(shade_19, V.Undef, c_778, ((V)(0.72))), Lit(ref _sh[61], _ln[61], ((V)(2D)))));
if (NumTruthy(((i_781 + j_783) % 2D))) {
InvokeC(o_779, "push", ref _mc787[79], Call(box_12, V.Undef, ((V)(x_785)), ((V)(y_786)), ((V)(14.4)), ((V)(24D)), ((V)(16D)), ((V)(9D)), (SEqS(k_777, "candy") ? GetIdx(NE_21, ((i_781 + (j_783 * 4D)) % 6D)) : GetIdx(Arr(GetC(P_775, "a", ref _ic780[50]), GetC(P_775, "b", ref _ic780[51]), ((V)("#7fc66a")), ((V)("#ffa940"))), ((i_781 + j_783) % 4D))), Lit(ref _sh[62], _ln[62], ((V)(3D)))), Call(box_12, V.Undef, ((V)(x_785)), ((V)((y_786 + 10D))), ((V)(19.2)), ((V)(10D)), ((V)(3D)), ((V)(0.6)), WH_25, Lit(ref _sh[63], _ln[63], ((V)(1D)))));
} else {
InvokeC(o_779, "push", ref _mc787[80], Call(ball_14, V.Undef, ((V)((x_785 - 4D))), ((V)(y_786)), ((V)(12D)), ((V)(6D)), GetIdx(NE_21, (((i_781 * 2D) + j_783) % 6D)), Lit(ref _sh[64], _ln[64], ((V)(4D)), ((V)(10D)))), Call(box_12, V.Undef, ((V)((x_785 + 6D))), ((V)(y_786)), ((V)(12D)), ((V)(8D)), ((V)(8D)), ((V)(8D)), GetIdx(RB6_32, ((i_781 + (j_783 * 3D)) % 6D)), Lit(ref _sh[65], _ln[65], ((V)(1D)))));
}
j_783++;
}
}
i_781++;
}
}
if (SEqS(k_777, "candy")) {
InvokeSpread(o_779, "push", new ArrBuilder().Spread(Call(drips_37, V.Undef, ((V)(0D)), ((V)(56D)), ((V)(19D)), ((V)(110D)), GetC(P_775, "a", ref _ic780[52]), ((V)(7D)))).V);
}
return o_779;
return default;
}, 1, "build", true));
}, 1, "", true);
T_63 = Fn((V _arrowThis799, int _argc788, V w_794, V d_795, V b_796, V _a793, V[] _rest789) => {
V o_798 = default;
{ V _t797 = _a793; if (_t797.IsUndef) _t797 = NewObj(0).V;
o_798 = _t797; }
return Object_assign(Lit(ref _sh[67], _ln[67], w_794, d_795, ((V)(1D)), ((V)(1D)), b_796), o_798);
}, 4, "", true);
vaseFlw_64 = Fn((V _arrowThis809, int _argc800, V o_806, V y_807, V cols_808, V _a805, V[] _rest801) => {
MC[] _mc826 = _mc;
return InvokeC(Arr(Arr(((V)((-5D))), ((V)(12D)), ((V)(2D))), Arr(((V)(5D)), ((V)(14D)), ((V)((-2D)))), Arr(((V)(0D)), ((V)(18D)), ((V)(3D)))), "forEach", ref _mc826[82], Fn((V _arrowThis824, int _argc810, V _a812, V i_816, V _a814, V _a815, V[] _rest811) => {
MC[] _mc825 = _mc;
V x_819 = default;
V h_821 = default;
V z_823 = default;
{ V _t817 = ListOf(_a812);
{ V _t818 = GetIdx(_t817, 0D);
x_819 = _t818; }
{ V _t820 = GetIdx(_t817, 1D);
h_821 = _t820; }
{ V _t822 = GetIdx(_t817, 2D);
z_823 = _t822; }
}
return InvokeC(o_806, "push", ref _mc825[81], Call(cyl_13, V.Undef, ((V)((ToNum(x_819) * 0.4))), y_807, ((V)((ToNum(z_823) * 0.4))), ((V)(0.9)), h_821, ((V)("#4a8a46")), Lit(ref _sh[68], _ln[68], ((V)(4D)))), Call(ball_14, V.Undef, x_819, Add(y_807, h_821), z_823, ((V)(4D)), GetIdx(cols_808, (ToNum(i_816) % ToNum(GetLen(cols_808)))), Lit(ref _sh[69], _ln[69], ((V)(3D)), ((V)(8D)))), Call(ball_14, V.Undef, x_819, Add(Add(y_807, h_821), ((V)(1D))), Add(z_823, ((V)(2D))), ((V)(1.6)), ((V)("#ffd23f")), Lit(ref _sh[70], _ln[70], ((V)(3D)), ((V)(6D)))));
}, 2, "", true));
}, 3, "", true);
tbVase_65 = Fn((V _arrowThis834, int _argc827, V S_833, V _a830, V _a831, V _a832, V[] _rest828) => {
return Call(T_63, V.Undef, ((V)(26D)), ((V)(26D)), Fn((V _arrowThis842, int _argc835, V P_841, V _a838, V _a839, V _a840, V[] _rest836) => {
MC[] _mc846 = _mc;
IC[] _ic845 = _ic;
V k_843 = default;
V o_844 = default;
k_843 = GetC(S_833, "k", ref _ic845[53]);
o_844 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(22D)), (SEqS(k_843, "royal") ? ((V)("#f4f1ea")) : GetC(P_841, "a", ref _ic845[54])), Lit(ref _sh[71], _ln[71], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.7)))))));
if (SEqS(k_843, "royal")) {
InvokeC(o_844, "push", ref _mc846[83], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(8.2)), ((V)(3D)), ((V)("#7a1e2c")), Lit(ref _sh[72], _ln[72], ((V)(14D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(0D)), ((V)(4.4)), ((V)(2D)), GOLD_22, Lit(ref _sh[73], _ln[73], ((V)(12D)))));
}
Call(vaseFlw_64, V.Undef, o_844, ((V)(20D)), (SEqS(k_843, "royal") ? Arr(((V)("#7a1e2c")), WH_25, ((V)("#e2b14a"))) : Arr(GetC(P_841, "b", ref _ic845[55]), ((V)("#ffa940")), ((V)("#e2554a")))));
return o_844;
return default;
}, 1, "", true));
}, 1, "", true);
tbBooks_66 = Fn((V _arrowThis854, int _argc847, V S_853, V _a850, V _a851, V _a852, V[] _rest848) => {
return Call(T_63, V.Undef, ((V)(32D)), ((V)(24D)), Fn((V _arrowThis862, int _argc855, V P_861, V _a858, V _a859, V _a860, V[] _rest856) => {
IC[] _ic864 = _ic;
Tup c_863 = default;
c_863 = (SEqS(GetC(S_853, "k", ref _ic864[56]), "royal") ? new Tup(((V)("#7a2a3a")), ((V)("#2f6a4a")), ((V)("#7a1e2c"))) : new Tup(GetC(P_861, "a", ref _ic864[57]), GetC(P_861, "b", ref _ic864[58]), ((V)("#ffa940"))));
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(5D)), ((V)(20D)), c_863.Get(0), Lit(ref _sh[74], _ln[74], ((V)(1D))))).Add(Call(box_12, V.Undef, ((V)(1D)), ((V)(5D)), ((V)(0D)), ((V)(26D)), ((V)(5D)), ((V)(19D)), c_863.Get(1), Lit(ref _sh[75], _ln[75], ((V)(1D))))).Add(Call(box_12, V.Undef, ((V)((-1D))), ((V)(10D)), ((V)(0D)), ((V)(24D)), ((V)(4D)), ((V)(18D)), c_863.Get(2), Lit(ref _sh[76], _ln[76], ((V)(1D))))).Spread((SEqS(GetC(S_853, "k", ref _ic864[59]), "royal") ? Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0.5)), ((V)(10.2)), ((V)(22D)), ((V)(4D)), ((V)(0.4)), GOLD_22), Call(box_12, V.Undef, ((V)(1D)), ((V)(5.5)), ((V)(9.7)), ((V)(20D)), ((V)(4D)), ((V)(0.4)), GOLD_22)) : Arr())).Add(Call(ball_14, V.Undef, ((V)(4D)), ((V)(14D)), ((V)(2D)), ((V)(4D)), GetC(P_861, "b", ref _ic864[60]), Lit(ref _sh[77], _ln[77], ((V)(0.6))))).V;
return default;
}, 1, "", true), Lit(ref _sh[78], _ln[78], ((V)(0D))));
}, 1, "", true);
tbFruit_67 = Fn((V _arrowThis872, int _argc865, V S_871, V _a868, V _a869, V _a870, V[] _rest866) => {
return Call(T_63, V.Undef, ((V)(40D)), ((V)(40D)), Fn((V _arrowThis880, int _argc873, V P_879, V _a876, V _a877, V _a878, V[] _rest874) => {
MC[] _mc899 = _mc;
IC[] _ic883 = _ic;
V k_881 = default;
V o_882 = default;
k_881 = GetC(S_871, "k", ref _ic883[61]);
o_882 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(3D)), (SEqS(k_881, "mod") ? ((V)("#d8eef4")) : GetC(P_879, "a", ref _ic883[62])), Lit(ref _sh[79], _ln[79], ((V)(12D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(18D)), ((V)(9D)), (SEqS(k_881, "mod") ? ((V)("#d8eef4")) : GetC(P_879, "a", ref _ic883[63])), Lit(ref _sh[80], _ln[80], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.45))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D)))))));
InvokeC(Arr(Arr(((V)((-7D))), ((V)(0D)), ((V)("#e2554a"))), Arr(((V)(6D)), ((V)((-3D))), ((V)("#ffa940"))), Arr(((V)(0D)), ((V)(6D)), ((V)("#a6d65a"))), Arr(((V)((-2D))), ((V)((-6D))), ((V)("#ffd23f")))), "forEach", ref _mc899[85], Fn((V _arrowThis897, int _argc884, V _a886, V _a887, V _a888, V _a889, V[] _rest885) => {
MC[] _mc898 = _mc;
V x_892 = default;
V z_894 = default;
V c_896 = default;
{ V _t890 = ListOf(_a886);
{ V _t891 = GetIdx(_t890, 0D);
x_892 = _t891; }
{ V _t893 = GetIdx(_t890, 1D);
z_894 = _t893; }
{ V _t895 = GetIdx(_t890, 2D);
c_896 = _t895; }
}
return PushC(o_882, ref _mc898[84], Call(ball_14, V.Undef, x_892, ((V)(7D)), z_894, ((V)(6D)), c_896, Lit(ref _sh[81], _ln[81], ((V)(4D)), ((V)(10D)))));
}, 1, "", true));
InvokeC(o_882, "push", ref _mc899[86], Call(ball_14, V.Undef, ((V)(2D)), ((V)(13D)), ((V)(0D)), ((V)(4D)), ((V)("#8f7bff")), Lit(ref _sh[82], _ln[82], ((V)(1.4)), ((V)(4D)), ((V)(10D)))), Call(cyl_13, V.Undef, ((V)((-7D))), ((V)(18D)), ((V)(0D)), ((V)(0.6)), ((V)(3D)), ((V)("#6b4a2a")), Lit(ref _sh[83], _ln[83], ((V)(4D)))));
return o_882;
return default;
}, 1, "", true));
}, 1, "", true);
tbCake_68 = Fn((V _arrowThis907, int _argc900, V S_906, V _a903, V _a904, V _a905, V[] _rest901) => {
return Call(T_63, V.Undef, ((V)(40D)), ((V)(40D)), Fn((V _arrowThis915, int _argc908, V P_914, V _a911, V _a912, V _a913, V[] _rest909) => {
MC[] _mc933 = _mc;
IC[] _ic918 = _ic;
V k_916 = default;
V o_917 = default;
k_916 = GetC(S_906, "k", ref _ic918[64]);
o_917 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(5D)), ((V)(12D)), (SEqS(k_916, "royal") ? GOLD_22 : CR_24), Lit(ref _sh[84], _ln[84], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(18D)), ((V)(2D)), (SEqS(k_916, "royal") ? GOLD_22 : CR_24), Lit(ref _sh[85], _ln[85], ((V)(18D)))));
if (SEqS(k_916, "candy")) {
InvokeC(Arr(Arr(((V)((-8D))), ((V)(0D))), Arr(((V)(8D)), ((V)(0D))), Arr(((V)(0D)), ((V)(8D))), Arr(((V)(0D)), ((V)((-8D))))), "forEach", ref _mc933[88], Fn((V _arrowThis931, int _argc919, V _a921, V i_925, V _a923, V _a924, V[] _rest920) => {
MC[] _mc932 = _mc;
V x_928 = default;
V z_930 = default;
{ V _t926 = ListOf(_a921);
{ V _t927 = GetIdx(_t926, 0D);
x_928 = _t927; }
{ V _t929 = GetIdx(_t926, 1D);
z_930 = _t929; }
}
return InvokeC(o_917, "push", ref _mc932[87], Call(cyl_13, V.Undef, x_928, ((V)(14D)), z_930, ((V)(5D)), ((V)(5D)), ((V)("#d9a066")), Lit(ref _sh[86], _ln[86], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D)))))), Call(ball_14, V.Undef, x_928, ((V)(18D)), z_930, ((V)(5.5)), GetK(NE_21, i_925), Lit(ref _sh[87], _ln[87], ((V)(0.8)), ((V)(4D)), ((V)(10D)))));
}, 2, "", true));
InvokeC(o_917, "push", ref _mc933[89], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(5D)), ((V)(5D)), ((V)("#d9a066")), Lit(ref _sh[88], _ln[88], ((V)(10D)))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(6D)), GetI(NE_21, 4), Lit(ref _sh[89], _ln[89], ((V)(0.8)))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(0D)), ((V)(2.4)), ((V)("#e2554a")), Lit(ref _sh[90], _ln[90], ((V)(3D)), ((V)(8D)))));
return o_917;
}
InvokeSpread(o_917, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(14D)), ((V)(10D)), ((V)("#f3d9a6")), Lit(ref _sh[91], _ln[91], ((V)(18D))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(14.4)), ((V)(3D)), (SEqS(k_916, "retro") ? ((V)("#e2554a")) : GetC(P_914, "b", ref _ic918[65])), Lit(ref _sh[92], _ln[92], ((V)(18D))))).Spread(Call(drips_37, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(13D)), ((V)(20D)), (SEqS(k_916, "retro") ? ((V)("#e2554a")) : GetC(P_914, "b", ref _ic918[66])), ((V)(4D)))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(9D)), ((V)(7D)), ((V)("#f3d9a6")), Lit(ref _sh[93], _ln[93], ((V)(16D))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(9.4)), ((V)(2D)), CR_24, Lit(ref _sh[94], _ln[94], ((V)(16D))))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(0D)), ((V)(2.6)), ((V)("#e2554a")), Lit(ref _sh[95], _ln[95], ((V)(3D)), ((V)(8D))))).V);
if (SEqS(k_916, "royal")) {
InvokeC(o_917, "push", ref _mc933[90], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(18.4)), ((V)(1.4)), ((V)("#7a1e2c")), Lit(ref _sh[96], _ln[96], ((V)(18D)))), Call(jewel_35, V.Undef, ((V)(0D)), ((V)(35D)), ((V)(0D)), ((V)(3D))));
}
return o_917;
return default;
}, 1, "", true));
}, 1, "", true);
tbTeapot_69 = Fn((V _arrowThis941, int _argc934, V S_940, V _a937, V _a938, V _a939, V[] _rest935) => {
return Call(T_63, V.Undef, ((V)(36D)), ((V)(26D)), Fn((V _arrowThis949, int _argc942, V P_948, V _a945, V _a946, V _a947, V[] _rest943) => {
MC[] _mc954 = _mc;
IC[] _ic953 = _ic;
V k_950 = default;
V c_951 = default;
V o_952 = default;
k_950 = GetC(S_940, "k", ref _ic953[67]);
c_951 = (SEqS(k_950, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_950, "junk") ? ((V)("#b7c9c4")) : GetC(P_948, "a", ref _ic953[68])));
o_952 = Arr(Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(11D)), c_951, Lit(ref _sh[97], _ln[97], ((V)(0.85)))), Call(prism_17, V.Undef, ((V)(9D)), ((V)(18D)), Arr(Arr(((V)((-1.5))), ((V)(6D))), Arr(((V)(1.5)), ((V)(6D))), Arr(((V)(1D)), ((V)(16D))), Arr(((V)((-1D))), ((V)(16D)))), c_951), Call(solid_11, V.Undef, Lit(ref _sh[98], _ln[98], ((V)("z")), ((V)("arc")), Arr(((V)((-11D))), ((V)(9D))), ((V)(6D)), ((V)(6D)), ((V)(2D)), ((V)((PI_38 * 0.5))), ((V)((PI_38 * 1.5))), ((V)(10D)), Arr(Arr(((V)((-1.2))), ((V)(0D))), Arr(((V)(1.2)), ((V)(0D)))), c_951)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(17D)), ((V)(0D)), ((V)(5D)), ((V)(2D)), c_951, Lit(ref _sh[99], _ln[99], ((V)(12D)))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(19D)), ((V)(0D)), ((V)(2.4)), (SEqS(k_950, "royal") ? GOLD_22 : GetC(P_948, "b", ref _ic953[69])), Lit(ref _sh[100], _ln[100], ((V)(3D)), ((V)(8D)))));
if (SEqS(k_950, "royal")) {
PushC(o_952, ref _mc954[91], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(7D)), ((V)(0D)), ((V)(10.4)), ((V)(1.6)), GOLD_22, Lit(ref _sh[101], _ln[101], ((V)(16D)))));
}
if (SEqS(k_950, "junk")) {
PushC(o_952, ref _mc954[92], Call(D__42, V.Undef, ((V)(4D)), ((V)(6D)), ((V)(2D)), ((V)(25D)), ((V)("#8a9a96"))));
}
if (!SEqS(k_950, "junk")) {
PushC(o_952, ref _mc954[93], Call(cyl_13, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(8D)), ((V)(4D)), ((V)(5D)), c_951, Lit(ref _sh[102], _ln[102], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D)))))));
}
return o_952;
return default;
}, 1, "", true), Lit(ref _sh[103], _ln[103], ((V)(0D))));
}, 1, "", true);
tbToaster_70 = Fn((V _arrowThis962, int _argc955, V S_961, V _a958, V _a959, V _a960, V[] _rest956) => {
return Call(T_63, V.Undef, ((V)(34D)), ((V)(22D)), Fn((V _arrowThis971, int _argc963, V P_969, V v_970, V _a967, V _a968, V[] _rest964) => {
MC[] _mc976 = _mc;
IC[] _ic975 = _ic;
V k_972 = default;
V c_973 = default;
V o_974 = default;
k_972 = GetC(S_961, "k", ref _ic975[70]);
c_973 = (SEqS(k_972, "junk") ? TIN_27 : (SEqS(k_972, "retro") ? CH_23 : GetC(P_969, "a", ref _ic975[71])));
o_974 = Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(20D)), ((V)(18D)), c_973, Lit(ref _sh[104], _ln[104], ((V)(8D)))), Call(box_12, V.Undef, ((V)((-5D))), ((V)(20D)), ((V)(0D)), ((V)(4D)), ((V)(0.6)), ((V)(12D)), DK_26, Lit(ref _sh[105], _ln[105], ((V)(1D)))), Call(box_12, V.Undef, ((V)(5D)), ((V)(20D)), ((V)(0D)), ((V)(4D)), ((V)(0.6)), ((V)(12D)), DK_26, Lit(ref _sh[106], _ln[106], ((V)(1D)))), Call(box_12, V.Undef, ((V)(15.4)), ((V)(6D)), ((V)(0D)), ((V)(2D)), ((V)(8D)), ((V)(3D)), DK_26, Lit(ref _sh[107], _ln[107], ((V)(1D)))), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(2D)), ((V)(9D)), ((V)(1.6)), DK_26, Lit(ref _sh[108], _ln[108], ((V)(3D)), ((V)(6D)))), Call(ball_14, V.Undef, ((V)(14D)), ((V)(2D)), ((V)(9D)), ((V)(1.6)), DK_26, Lit(ref _sh[109], _ln[109], ((V)(3D)), ((V)(6D)))));
InvokeC(o_974, "push", ref _mc976[94], Call(box_12, V.Undef, ((V)((-5D))), ((V)(14D)), ((V)(0D)), ((V)(3D)), ((V)(10D)), ((V)(11D)), ((V)("#e0a65a")), Lit(ref _sh[110], _ln[110], ((V)(2D)))), Call(box_12, V.Undef, ((V)(5D)), ((V)(16D)), ((V)(0D)), ((V)(3D)), ((V)(10D)), ((V)(11D)), ((V)("#d0904a")), Lit(ref _sh[111], _ln[111], ((V)(2D)))));
if (SEqS(k_972, "junk")) {
PushC(o_974, ref _mc976[95], Call(D__42, V.Undef, ((V)((-6D))), ((V)(10D)), ((V)(2.4)), ((V)(19D)), ((V)("#8a8f94"))));
}
return o_974;
return default;
}, 2, "", true), Lit(ref _sh[112], _ln[112], ((V)(0D))));
}, 1, "", true);
tbMixer_71 = Fn((V _arrowThis984, int _argc977, V S_983, V _a980, V _a981, V _a982, V[] _rest978) => {
return Call(T_63, V.Undef, ((V)(38D)), ((V)(26D)), Fn((V _arrowThis992, int _argc985, V P_991, V _a988, V _a989, V _a990, V[] _rest986) => {
IC[] _ic994 = _ic;
V c_993 = default;
c_993 = (SEqS(GetC(S_983, "k", ref _ic994[73]), "mod") ? ((V)("#6a707c")) : GetC(P_991, "a", ref _ic994[72]));
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(34D)), ((V)(4D)), ((V)(22D)), c_993, Lit(ref _sh[113], _ln[113], ((V)(5D)))), Call(box_12, V.Undef, ((V)((-12D))), ((V)(4D)), ((V)(0D)), ((V)(10D)), ((V)(26D)), ((V)(14D)), c_993, Lit(ref _sh[114], _ln[114], ((V)(4D)))), Call(ball_14, V.Undef, ((V)((-2D))), ((V)(26D)), ((V)(0D)), ((V)(9D)), c_993, Lit(ref _sh[115], _ln[115], ((V)(2.1)), ((V)(0.7)), ((V)(0.9)))), Call(cyl_13, V.Undef, ((V)(8D)), ((V)(4D)), ((V)(0D)), ((V)(9D)), ((V)(14D)), CH_23, Lit(ref _sh[116], _ln[116], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_13, V.Undef, ((V)(8D)), ((V)(18D)), ((V)(0D)), ((V)(0.8)), ((V)(8D)), CH_23, Lit(ref _sh[117], _ln[117], ((V)(4D)))), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(30D)), ((V)(7D)), ((V)(1.6)), CR_24, Lit(ref _sh[118], _ln[118], ((V)(3D)), ((V)(6D)))));
return default;
}, 1, "", true), Lit(ref _sh[119], _ln[119], ((V)(0D))));
}, 1, "", true);
tbJar_72 = Fn((V _arrowThis1002, int _argc995, V S_1001, V _a998, V _a999, V _a1000, V[] _rest996) => {
return Call(T_63, V.Undef, ((V)(28D)), ((V)(28D)), Fn((V _arrowThis1010, int _argc1003, V P_1009, V _a1006, V _a1007, V _a1008, V[] _rest1004) => {
MC[] _mc1017 = _mc;
IC[] _ic1014 = _ic;
V k_1011 = default;
V cand_1012 = default;
V o_1013 = default;
k_1011 = GetC(S_1001, "k", ref _ic1014[74]);
cand_1012 = (SEqS(k_1011, "candy") ? V.True : V.False);
o_1013 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)(22D)), (SEqS(k_1011, "junk") ? TIN_27 : ((V)("#e6f6ff"))), Lit(ref _sh[120], _ln[120], ((V)(16D)), ((V)((-500D))), ((V)((SEqS(k_1011, "junk") ? 0D : 1D))), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))), Arr(((V)(20D)), ((V)(0D)), ((V)(1D))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.8)))))));
if (!SEqS(k_1011, "junk")) {
{
double i_1015 = 0;
i_1015 = 0D;
while (true) {
if (!((i_1015 < 6D))) break;
PushC(o_1013, ref _mc1017[96], (Truthy(cand_1012) ? Call(ball_14, V.Undef, ((V)(((-5D) + ((i_1015 % 3D) * 5D)))), ((V)((3D + (System.Math.Floor((i_1015 / 3D)) * 7D)))), ((V)(6D)), ((V)(3.4)), GetIdx(NE_21, i_1015), Lit(ref _sh[121], _ln[121], ((V)(3D)), ((V)(8D)))) : Call(disc_16, V.Undef, ((V)(((-5D) + ((i_1015 % 3D) * 5D)))), ((V)((5D + (System.Math.Floor((i_1015 / 3D)) * 7D)))), ((V)(9D)), ((V)(3.6)), ((V)(1.4)), ((V)("#d9a066")))));
i_1015++;
}
}
}
InvokeC(o_1013, "push", ref _mc1017[97], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(9D)), ((V)(4D)), (SEqS(k_1011, "junk") ? ((V)("#c9a85a")) : GetC(P_1009, "b", ref _ic1014[75])), Lit(ref _sh[122], _ln[122], ((V)(14D)))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(3D)), (SEqS(k_1011, "junk") ? ((V)("#c9a85a")) : GetC(P_1009, "b", ref _ic1014[76])), Lit(ref _sh[123], _ln[123], ((V)(3D)), ((V)(8D)))));
if (SEqS(k_1011, "junk")) {
PushC(o_1013, ref _mc1017[98], Call(box_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(11D)), ((V)(12D)), ((V)(8D)), ((V)(0.6)), ((V)("#e2554a")), Lit(ref _sh[124], _ln[124], ((V)(1D)))));
}
return o_1013;
return default;
}, 1, "", true));
}, 1, "", true);
tbClock_73 = Fn((V _arrowThis1025, int _argc1018, V S_1024, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
return Call(T_63, V.Undef, ((V)(28D)), ((V)(18D)), Fn((V _arrowThis1033, int _argc1026, V P_1032, V _a1029, V _a1030, V _a1031, V[] _rest1027) => {
IC[] _ic1034 = _ic;
return Arr(Call(ball_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(10D)), GetC(P_1032, "a", ref _ic1034[77]), Lit(ref _sh[125], _ln[125], ((V)(0.6)))), Call(D__42, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(7.4)), ((V)(13D)), CR_24), Call(D__42, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(1.2)), ((V)(15D)), INK_29), Call(bar_47, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(21D)), ((V)(1.2)), ((V)(15D)), INK_29), Call(bar_47, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(4D)), ((V)(16D)), ((V)(1D)), ((V)(15D)), INK_29), Call(ball_14, V.Undef, ((V)((-7D))), ((V)(23D)), ((V)(0D)), ((V)(4D)), GetC(P_1032, "b", ref _ic1034[78]), Lit(ref _sh[126], _ln[126], ((V)(0.7)))), Call(ball_14, V.Undef, ((V)(7D)), ((V)(23D)), ((V)(0D)), ((V)(4D)), GetC(P_1032, "b", ref _ic1034[79]), Lit(ref _sh[127], _ln[127], ((V)(0.7)))), Call(box_12, V.Undef, ((V)((-6D))), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(6D)), ((V)(2D)), DK_26, Lit(ref _sh[128], _ln[128], ((V)(0.3)))), Call(box_12, V.Undef, ((V)(6D)), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(6D)), ((V)(2D)), DK_26));
}, 1, "", true));
}, 1, "", true);
tbRadio_74 = Fn((V _arrowThis1042, int _argc1035, V S_1041, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
return Call(T_63, V.Undef, ((V)(36D)), ((V)(18D)), Fn((V _arrowThis1050, int _argc1043, V P_1049, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
IC[] _ic1051 = _ic;
return Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(34D)), ((V)(22D)), ((V)(14D)), GetC(P_1049, "a", ref _ic1051[80]), Lit(ref _sh[129], _ln[129], ((V)(9D)))), Call(D__42, V.Undef, ((V)((-7D))), ((V)(11D)), ((V)(6D)), ((V)(15D)), Call(shade_19, V.Undef, GetC(P_1049, "a", ref _ic1051[81]), ((V)(0.7)))), Call(D__42, V.Undef, ((V)((-7D))), ((V)(11D)), ((V)(4D)), ((V)(16D)), ((V)("#c9b48e"))), Call(P__41, V.Undef, ((V)(9D)), ((V)(13D)), ((V)(10D)), ((V)(5D)), ((V)(15D)), ((V)("#fff1a8")), Lit(ref _sh[130], _ln[130], ((V)(1D)))), Call(D__42, V.Undef, ((V)(6D)), ((V)(6D)), ((V)(1.8)), ((V)(16D)), CH_23), Call(D__42, V.Undef, ((V)(12D)), ((V)(6D)), ((V)(1.8)), ((V)(16D)), CH_23), Call(cyl_13, V.Undef, ((V)(12D)), ((V)(22D)), ((V)(0D)), ((V)(0.6)), ((V)(14D)), CH_23, Lit(ref _sh[131], _ln[131], ((V)(4D)))));
}, 1, "", true), Lit(ref _sh[132], _ln[132], ((V)(0D))));
}, 1, "", true);
tbGlobe_75 = Fn((V _arrowThis1059, int _argc1052, V S_1058, V _a1055, V _a1056, V _a1057, V[] _rest1053) => {
return Call(T_63, V.Undef, ((V)(28D)), ((V)(28D)), Fn((V _arrowThis1067, int _argc1060, V P_1066, V _a1063, V _a1064, V _a1065, V[] _rest1061) => {
IC[] _ic1068 = _ic;
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(3D)), (SEqS(GetC(S_1058, "k", ref _ic1068[82]), "royal") ? GOLD_22 : ((V)("#c98d52"))), Lit(ref _sh[133], _ln[133], ((V)(12D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(1.4)), ((V)(6D)), ((V)("#c98d52")), Lit(ref _sh[134], _ln[134], ((V)(6D)))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(11D)), ((V)("#5cc8f0"))), Call(ball_14, V.Undef, ((V)((-4D))), ((V)(18D)), ((V)(7D)), ((V)(4D)), ((V)("#7fc66a")), Lit(ref _sh[135], _ln[135], ((V)(0.5)), ((V)(3D)), ((V)(8D)))), Call(ball_14, V.Undef, ((V)(5D)), ((V)(12D)), ((V)(8D)), ((V)(3.4)), ((V)("#7fc66a")), Lit(ref _sh[136], _ln[136], ((V)(0.5)), ((V)(3D)), ((V)(8D)))), Call(solid_11, V.Undef, Lit(ref _sh[137], _ln[137], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)(19D))), ((V)(13D)), ((V)(13D)), ((V)(1.6)), ((V)((PI_38 * 0.6))), ((V)((PI_38 * 1.6))), ((V)(12D)), Arr(Arr(((V)((-0.8))), ((V)(0D))), Arr(((V)(0.8)), ((V)(0D)))), (SEqS(GetC(S_1058, "k", ref _ic1068[83]), "royal") ? GOLD_22 : CH_23))));
}, 1, "", true));
}, 1, "", true);
tbSnow_76 = Fn((V _arrowThis1076, int _argc1069, V S_1075, V _a1072, V _a1073, V _a1074, V[] _rest1070) => {
return Call(T_63, V.Undef, ((V)(26D)), ((V)(26D)), Fn((V _arrowThis1084, int _argc1077, V P_1083, V _a1080, V _a1081, V _a1082, V[] _rest1078) => {
MC[] _mc1098 = _mc;
IC[] _ic1085 = _ic;
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(7D)), GetC(P_1083, "b", ref _ic1085[84]), Lit(ref _sh[138], _ln[138], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.8))))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(7D)), ((V)(0D)), ((V)(7D)), ((V)(2D)), WH_25, Lit(ref _sh[139], _ln[139], ((V)(12D))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(2D)), ((V)(3D)), ((V)("#8a5a34")), Lit(ref _sh[140], _ln[140], ((V)(6D))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(5D)), ((V)(10D)), LEAF_30, Lit(ref _sh[141], _ln[141], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0D))))))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(11D)), ((V)("#e8f6ff")), Lit(ref _sh[142], _ln[142], ((V)(1D)), ((V)((-500D)))))).Spread(InvokeC(Arr(Arr(((V)((-4D))), ((V)(14D))), Arr(((V)(3D)), ((V)(18D))), Arr(((V)(5D)), ((V)(10D))), Arr(((V)((-2D))), ((V)(22D)))), "map", ref _mc1098[99], Fn((V _arrowThis1097, int _argc1086, V _a1088, V _a1089, V _a1090, V _a1091, V[] _rest1087) => {
V x_1094 = default;
V y_1096 = default;
{ V _t1092 = ListOf(_a1088);
{ V _t1093 = GetIdx(_t1092, 0D);
x_1094 = _t1093; }
{ V _t1095 = GetIdx(_t1092, 1D);
y_1096 = _t1095; }
}
return Call(D__42, V.Undef, x_1094, y_1096, ((V)(1D)), ((V)(22D)), WH_25);
}, 1, "", true))).V;
}, 1, "", true));
}, 1, "", true);
tbTrophy_77 = Fn((V _arrowThis1106, int _argc1099, V S_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
return Call(T_63, V.Undef, ((V)(26D)), ((V)(22D)), Fn((V _arrowThis1114, int _argc1107, V P_1113, V _a1110, V _a1111, V _a1112, V[] _rest1108) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(18D)), ((V)(6D)), ((V)(14D)), ((V)("#5a4030")), Lit(ref _sh[143], _ln[143], ((V)(2D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(2D)), ((V)(8D)), GOLD_22, Lit(ref _sh[144], _ln[144], ((V)(8D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(10D)), ((V)(14D)), GOLD_22, Lit(ref _sh[145], _ln[145], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.3))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D)))))), Call(solid_11, V.Undef, Lit(ref _sh[146], _ln[146], ((V)("z")), ((V)("arc")), Arr(((V)((-10D))), ((V)(22D))), ((V)(5D)), ((V)(5D)), ((V)(1.8)), ((V)((PI_38 * 0.5))), ((V)((PI_38 * 1.5))), ((V)(8D)), Arr(Arr(((V)((-1D))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)))), GOLD_22)), Call(solid_11, V.Undef, Lit(ref _sh[147], _ln[147], ((V)("z")), ((V)("arc")), Arr(((V)(10D)), ((V)(22D))), ((V)(5D)), ((V)(5D)), ((V)(1.8)), ((V)(((-PI_38) * 0.5))), ((V)((PI_38 * 0.5))), ((V)(8D)), Arr(Arr(((V)((-1D))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)))), GOLD_22)), Call(star_46, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(3D)), ((V)(16D)), ((V)("#ffd23f"))));
}, 1, "", true));
}, 1, "", true);
tbCandles_78 = Fn((V _arrowThis1122, int _argc1115, V S_1121, V _a1118, V _a1119, V _a1120, V[] _rest1116) => {
return Call(T_63, V.Undef, ((V)(32D)), ((V)(22D)), Fn((V _arrowThis1130, int _argc1123, V P_1129, V _a1126, V _a1127, V _a1128, V[] _rest1124) => {
MC[] _mc1146 = _mc;
IC[] _ic1132 = _ic;
V o_1131 = default;
o_1131 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(3D)), ((V)(18D)), (SEqS(GetC(S_1121, "k", ref _ic1132[86]), "royal") ? GOLD_22 : GetC(P_1129, "b", ref _ic1132[85])), Lit(ref _sh[148], _ln[148], ((V)(6D)))));
InvokeC(Arr(Arr(((V)((-9D))), ((V)(16D))), Arr(((V)(0D)), ((V)(24D))), Arr(((V)(9D)), ((V)(12D)))), "forEach", ref _mc1146[101], Fn((V _arrowThis1144, int _argc1133, V _a1135, V _a1136, V _a1137, V _a1138, V[] _rest1134) => {
MC[] _mc1145 = _mc;
V x_1141 = default;
V h_1143 = default;
{ V _t1139 = ListOf(_a1135);
{ V _t1140 = GetIdx(_t1139, 0D);
x_1141 = _t1140; }
{ V _t1142 = GetIdx(_t1139, 1D);
h_1143 = _t1142; }
}
return InvokeC(o_1131, "push", ref _mc1145[100], Call(cyl_13, V.Undef, x_1141, ((V)(3D)), ((V)(0D)), ((V)(3.4)), h_1143, CR_24, Lit(ref _sh[149], _ln[149], ((V)(10D)))), Call(ball_14, V.Undef, x_1141, Add(Add(((V)(3D)), h_1143), ((V)(1D))), ((V)(0D)), ((V)(2.4)), ((V)("#ffb340")), Lit(ref _sh[150], _ln[150], ((V)(1.7)), ((V)(1D)), ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
return o_1131;
return default;
}, 1, "", true), Lit(ref _sh[152], _ln[152], Fn((V _arrowThis1153, int _argc1147, V _a1149, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
return Lit(ref _sh[151], _ln[151], ((V)(30D)), ((V)(34D)));
}, 0, "glow", true), ((V)(0D))));
}, 1, "", true);
tbBox_79 = Fn((V _arrowThis1161, int _argc1154, V S_1160, V _a1157, V _a1158, V _a1159, V[] _rest1155) => {
return Call(T_63, V.Undef, ((V)(30D)), ((V)(22D)), Fn((V _arrowThis1169, int _argc1162, V P_1168, V _a1165, V _a1166, V _a1167, V[] _rest1163) => {
IC[] _ic1170 = _ic;
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(12D)), ((V)(18D)), (SEqS(GetC(S_1160, "k", ref _ic1170[88]), "royal") ? ((V)("#7a1e2c")) : GetC(P_1168, "a", ref _ic1170[87])), Lit(ref _sh[153], _ln[153], ((V)(2D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(29D)), ((V)(2D)), ((V)(19D)), GOLD_22, Lit(ref _sh[154], _ln[154], ((V)(2D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(9.2)), ((V)(4D)), ((V)(4D)), ((V)(0.6)), GOLD_22, Lit(ref _sh[155], _ln[155], ((V)(1D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(0.8)), ((V)(6D)), GOLD_22, Lit(ref _sh[156], _ln[156], ((V)(4D)), ((V)(1D)))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(0D)), ((V)(2.6)), ((V)("#f4f1ea")), Lit(ref _sh[157], _ln[157], ((V)(3D)), ((V)(8D)), ((V)(1D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(4D)), ((V)(3D)), ((V)("#cdb8f5")), Lit(ref _sh[158], _ln[158], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.3)))), ((V)(1D)))));
}, 1, "", true), Lit(ref _sh[159], _ln[159], ((V)(0D))));
}, 1, "", true);
tbCup_80 = Fn((V _arrowThis1178, int _argc1171, V S_1177, V _a1174, V _a1175, V _a1176, V[] _rest1172) => {
return Call(T_63, V.Undef, ((V)(22D)), ((V)(22D)), Fn((V _arrowThis1186, int _argc1179, V P_1185, V _a1182, V _a1183, V _a1184, V[] _rest1180) => {
MC[] _mc1188 = _mc;
IC[] _ic1187 = _ic;
return InvokeC(Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(12D)), GetC(P_1185, "a", ref _ic1187[90]), Lit(ref _sh[160], _ln[160], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D)))))), Call(box_12, V.Undef, ((V)((-2D))), ((V)(10D)), ((V)(0D)), ((V)(1.6)), ((V)(14D)), ((V)(1.6)), ((V)("#4fe0d0")), Lit(ref _sh[161], _ln[161], ((V)(0.2)))), Call(box_12, V.Undef, ((V)((-2.6))), ((V)(24D)), ((V)(0D)), ((V)(2.6)), ((V)(4D)), ((V)(2.4)), WH_25, Lit(ref _sh[162], _ln[162], ((V)(1D)))), Call(box_12, V.Undef, ((V)(2D)), ((V)(10D)), ((V)(0D)), ((V)(1.6)), ((V)(12D)), ((V)(1.6)), ((V)("#ffa940")), Lit(ref _sh[163], _ln[163], ((V)((-0.2))))), Call(box_12, V.Undef, ((V)(2.4)), ((V)(22D)), ((V)(0D)), ((V)(2.6)), ((V)(4D)), ((V)(2.4)), WH_25, Lit(ref _sh[164], _ln[164], ((V)(1D)))), (SEqS(GetC(S_1177, "k", ref _ic1187[92]), "junk") ? Call(D__42, V.Undef, ((V)(3D)), ((V)(5D)), ((V)(1.6)), ((V)(13D)), Call(shade_19, V.Undef, GetC(P_1185, "a", ref _ic1187[91]), ((V)(0.8)))) : V.Null)), "filter", ref _mc1188[102], GV("Boolean", ref _ic1187[89]));
}, 1, "", true));
}, 1, "", true);
duck_81 = Fn((V _arrowThis1199, int _argc1189, V x_1195, V z_1196, V s_1197, V col_1198, V[] _rest1190) => {
return Arr(Call(ball_14, V.Undef, x_1195, ((V)(0D)), z_1196, ((V)((6D * ToNum(s_1197)))), col_1198, Lit(ref _sh[165], _ln[165], ((V)(1.25)))), Call(ball_14, V.Undef, Add(x_1195, ((V)((3D * ToNum(s_1197))))), ((V)((8D * ToNum(s_1197)))), z_1196, ((V)((4D * ToNum(s_1197)))), col_1198), Call(box_12, V.Undef, Add(x_1195, ((V)((7.4 * ToNum(s_1197))))), ((V)((9D * ToNum(s_1197)))), z_1196, ((V)((3.6 * ToNum(s_1197)))), ((V)((1.6 * ToNum(s_1197)))), ((V)((2.6 * ToNum(s_1197)))), ((V)("#ff9d4a")), Lit(ref _sh[166], _ln[166], ((V)(0.8)))), Call(D__42, V.Undef, Add(x_1195, ((V)((4D * ToNum(s_1197))))), ((V)((11D * ToNum(s_1197)))), ((V)(0.8)), ((V)(Round(((2D * ToNum(Add(z_1196, ((V)((4D * ToNum(s_1197))))))) + 1.5)))), INK_29));
}, 4, "", true);
tbDuck_82 = Fn((V _arrowThis1207, int _argc1200, V S_1206, V _a1203, V _a1204, V _a1205, V[] _rest1201) => {
return Call(T_63, V.Undef, ((V)(40D)), ((V)(22D)), Fn((V _arrowThis1215, int _argc1208, V P_1214, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
IC[] _ic1216 = _ic;
return (SEqS(GetC(S_1206, "k", ref _ic1216[93]), "candy") ? new ArrBuilder().Spread(Call(duck_81, V.Undef, ((V)((-12D))), ((V)((-2D))), ((V)(1.1)), GetI(NE_21, 1))).Spread(Call(duck_81, V.Undef, ((V)(2D)), ((V)(2D)), ((V)(0.9)), GetI(NE_21, 4))).Spread(Call(duck_81, V.Undef, ((V)(14D)), ((V)((-1D))), ((V)(0.75)), GetI(NE_21, 3))).V : new ArrBuilder().Spread(Call(duck_81, V.Undef, ((V)((-12D))), ((V)((-2D))), ((V)(1.1)), ((V)("#ffd23f")))).Spread(Call(duck_81, V.Undef, ((V)(2D)), ((V)(2D)), ((V)(0.9)), ((V)("#ffd23f")))).Spread(Call(duck_81, V.Undef, ((V)(13D)), ((V)((-1D))), ((V)(0.7)), ((V)("#ffe680")))).V);
}, 1, "", true), Lit(ref _sh[167], _ln[167], ((V)(0D))));
}, 1, "", true);
tbPerfume_83 = Fn((V _arrowThis1224, int _argc1217, V S_1223, V _a1220, V _a1221, V _a1222, V[] _rest1218) => {
return Call(T_63, V.Undef, ((V)(34D)), ((V)(20D)), Fn((V _arrowThis1232, int _argc1225, V P_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
IC[] _ic1234 = _ic;
V g_1233 = default;
g_1233 = ((V)((SEqS(GetC(S_1223, "k", ref _ic1234[94]), "royal") ? "#f6e2e6" : "#e8f6ff")));
return Arr(Call(cyl_13, V.Undef, ((V)((-10D))), ((V)(0D)), ((V)(0D)), ((V)(5D)), ((V)(12D)), g_1233, Lit(ref _sh[168], _ln[168], ((V)(10D)), ((V)(1D)))), Call(cyl_13, V.Undef, ((V)((-10D))), ((V)(12D)), ((V)(0D)), ((V)(2D)), ((V)(3D)), GOLD_22, Lit(ref _sh[169], _ln[169], ((V)(6D)))), Call(ball_14, V.Undef, ((V)((-10D))), ((V)(15D)), ((V)(0D)), ((V)(2.4)), (SEqS(GetC(S_1223, "k", ref _ic1234[96]), "royal") ? ((V)("#7a1e2c")) : GetC(P_1231, "a", ref _ic1234[95])), Lit(ref _sh[170], _ln[170], ((V)(3D)), ((V)(8D)))), Call(box_12, V.Undef, ((V)(2D)), ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(16D)), ((V)(6D)), g_1233, Lit(ref _sh[171], _ln[171], ((V)(2D)), ((V)(1D)))), Call(cyl_13, V.Undef, ((V)(2D)), ((V)(16D)), ((V)(0D)), ((V)(1.6)), ((V)(3D)), GOLD_22, Lit(ref _sh[172], _ln[172], ((V)(6D)))), Call(ball_14, V.Undef, ((V)(2D)), ((V)(19D)), ((V)(0D)), ((V)(3D)), GOLD_22, Lit(ref _sh[173], _ln[173], ((V)(3D)), ((V)(8D)))), Call(ball_14, V.Undef, ((V)(13D)), ((V)(0D)), ((V)(0D)), ((V)(5D)), GetC(P_1231, "b", ref _ic1234[97]), Lit(ref _sh[174], _ln[174], ((V)(1.1)), ((V)(1D)))), Call(cyl_13, V.Undef, ((V)(13D)), ((V)(10D)), ((V)(0D)), ((V)(1.4)), ((V)(4D)), GOLD_22, Lit(ref _sh[175], _ln[175], ((V)(6D)))));
return default;
}, 1, "", true), Lit(ref _sh[176], _ln[176], ((V)(0D))));
}, 1, "", true);
tbSoap_84 = Fn((V _arrowThis1242, int _argc1235, V S_1241, V _a1238, V _a1239, V _a1240, V[] _rest1236) => {
return Call(T_63, V.Undef, ((V)(22D)), ((V)(22D)), Fn((V _arrowThis1250, int _argc1243, V P_1249, V _a1246, V _a1247, V _a1248, V[] _rest1244) => {
IC[] _ic1251 = _ic;
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(16D)), GetC(P_1249, "a", ref _ic1251[98]), Lit(ref _sh[177], _ln[177], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.7)))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(1.6)), ((V)(4D)), DK_26, Lit(ref _sh[178], _ln[178], ((V)(6D)))), Call(box_12, V.Undef, ((V)(3D)), ((V)(20D)), ((V)(0D)), ((V)(7D)), ((V)(2D)), ((V)(2D)), DK_26, Lit(ref _sh[179], _ln[179], ((V)(1D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(6D)), ((V)(7D)), ((V)(5D)), ((V)(0.6)), WH_25, Lit(ref _sh[180], _ln[180], ((V)(1D)))));
}, 1, "", true));
}, 1, "", true);
A3_85 = Lit(ref _sh[181], _ln[181], poster_52, gallery_53, wallClock_55, wallShelf_56, mirror_58, bookcase_61, lowShelf_62, tbVase_65, tbBooks_66, tbFruit_67, tbCake_68, tbTeapot_69, tbToaster_70, tbMixer_71, tbJar_72, tbClock_73, tbRadio_74, tbGlobe_75, tbSnow_76, tbTrophy_77, tbCandles_78, tbBox_79, tbCup_80, tbDuck_82, tbPerfume_83, tbSoap_84);
L_86 = ((V)("living"));
Kt_87 = ((V)("kitchen"));
B_88 = ((V)("bathroom"));
R_89 = ((V)("bedroom"));
Dn_90 = ((V)("dance"));
Y_91 = ((V)("backyard"));
NEW_92 = Arr(Arr(((V)(1D)), ((V)("x_pPal")), ((V)("Taped Comic Poster")), L_86, ((V)("poster")), Lit(ref _sh[182], _ln[182], ((V)("pal")))), Arr(((V)(1D)), ((V)("x_rRunner")), ((V)("Rag Runner")), L_86, ((V)("rug2")), Lit(ref _sh[183], _ln[183], ((V)("runner")))), Arr(((V)(1D)), ((V)("x_jarLamp")), ((V)("Jar Table Lamp")), L_86, ((V)("tableLamp"))), Arr(((V)(2D)), ((V)("x_tinClock")), ((V)("Tin Wall Clock")), L_86, ((V)("wallClock"))), Arr(((V)(2D)), ((V)("x_toastJ")), ((V)("Dented Toaster")), Kt_87, ((V)("tbToaster"))), Arr(((V)(2D)), ((V)("x_sackPile")), ((V)("Sack Bean Pile")), L_86, ((V)("beanpile"))), Arr(((V)(2D)), ((V)("x_telly")), ((V)("Tiny Telly")), L_86, ((V)("miniTV"))), Arr(((V)(2D)), ((V)("x_canCactus")), ((V)("Tin Can Cactus")), L_86, ((V)("cactus"))), Arr(((V)(3D)), ((V)("x_plank")), ((V)("Plank Shelf")), L_86, ((V)("wallShelf"))), Arr(((V)(3D)), ((V)("x_teaJ")), ((V)("Chipped Teapot")), Kt_87, ((V)("tbTeapot"))), Arr(((V)(3D)), ((V)("x_kRag")), ((V)("Kitchen Rag Mat")), Kt_87, ((V)("rug2")), Lit(ref _sh[184], _ln[184], ((V)("stripe")))), Arr(((V)(3D)), ((V)("x_crateBooks")), ((V)("Crate Bookcase")), L_86, ((V)("bookcase"))), Arr(((V)(3D)), ((V)("x_tinSconce")), ((V)("Tin Sconce")), L_86, ((V)("sconce"))), Arr(((V)(4D)), ((V)("x_crackMir")), ((V)("Cracked Mirror")), B_88, ((V)("mirror"))), Arr(((V)(4D)), ((V)("x_mug")), ((V)("Toothbrush Mug")), B_88, ((V)("tbCup"))), Arr(((V)(4D)), ((V)("x_bRag")), ((V)("Bath Rag Rug")), B_88, ((V)("rug2")), Lit(ref _sh[185], _ln[185], ((V)("oval")))), Arr(((V)(4D)), ((V)("x_jamBowl")), ((V)("Jam Jar Fishbowl")), L_86, ((V)("tankSmall"))), Arr(((V)(4D)), ((V)("x_tinJar")), ((V)("Cookie Tin")), Kt_87, ((V)("tbJar"))), Arr(((V)(5D)), ((V)("x_oldBox")), ((V)("Old Party Box")), L_86, ((V)("partyBox"))), Arr(((V)(5D)), ((V)("x_crateTV")), ((V)("TV Crate Stand")), L_86, ((V)("tvstand"))), Arr(((V)(5D)), ((V)("x_lumpBed")), ((V)("Lumpy Daybed")), R_89, ((V)("chaise"))), Arr(((V)(5D)), ((V)("x_pMap")), ((V)("Old Map Poster")), L_86, ((V)("poster")), Lit(ref _sh[186], _ln[186], ((V)("map")))), Arr(((V)(5D)), ((V)("x_bookJ")), ((V)("Book Stack")), L_86, ((V)("tbBooks"))), Arr(((V)(5D)), ((V)("x_snaps")), ((V)("Snapshot Wall")), L_86, ((V)("gallery"))), Arr(((V)(6D)), ((V)("x_cotL")), ((V)("Cottage Corner Sofa")), L_86, ((V)("lsofa"))), Arr(((V)(6D)), ((V)("x_pFruit")), ((V)("Fruit Print")), Kt_87, ((V)("poster")), Lit(ref _sh[187], _ln[187], ((V)("fruit")))), Arr(((V)(6D)), ((V)("x_braidR")), ((V)("Braided Round Rug")), R_89, ((V)("rug2")), Lit(ref _sh[188], _ln[188], ((V)("round")))), Arr(((V)(6D)), ((V)("x_pleatLamp")), ((V)("Pleated Lamp")), R_89, ((V)("tableLamp"))), Arr(((V)(6D)), ((V)("x_alarm")), ((V)("Twin-Bell Alarm")), R_89, ((V)("tbClock"))), Arr(((V)(7D)), ((V)("x_cotEnd")), ((V)("Cottage Sofa End")), L_86, ((V)("modEnd"))), Arr(((V)(7D)), ((V)("x_cotMid")), ((V)("Cottage Sofa Middle")), L_86, ((V)("modMid"))), Arr(((V)(7D)), ((V)("x_cotCorner")), ((V)("Cottage Sofa Corner")), L_86, ((V)("modCorner"))), Arr(((V)(7D)), ((V)("x_cuckoo")), ((V)("Cuckoo Clock")), L_86, ((V)("wallClock"))), Arr(((V)(7D)), ((V)("x_cakeC")), ((V)("Cake Stand")), Kt_87, ((V)("tbCake"))), Arr(((V)(7D)), ((V)("x_fruitC")), ((V)("Fruit Bowl")), Kt_87, ((V)("tbFruit"))), Arr(((V)(8D)), ((V)("x_cotDay")), ((V)("Cottage Daybed")), R_89, ((V)("chaise"))), Arr(((V)(8D)), ((V)("x_ovalMir")), ((V)("Oval Wood Mirror")), R_89, ((V)("mirror"))), Arr(((V)(8D)), ((V)("x_monst")), ((V)("Monstera")), L_86, ((V)("monstera"))), Arr(((V)(8D)), ((V)("x_sunfl")), ((V)("Sunflower Pot")), Y_91, ((V)("sunflower"))), Arr(((V)(8D)), ((V)("x_gLantern")), ((V)("Garden Lantern")), Y_91, ((V)("lantern"))), Arr(((V)(8D)), ((V)("x_picnicRad")), ((V)("Picnic Radio")), Y_91, ((V)("partyBox"))), Arr(((V)(9D)), ((V)("x_cotTV")), ((V)("Cottage TV Cabinet")), L_86, ((V)("tvstand"))), Arr(((V)(9D)), ((V)("x_spiceSh")), ((V)("Spice Shelf")), Kt_87, ((V)("wallShelf"))), Arr(((V)(9D)), ((V)("x_mixerC")), ((V)("Stand Mixer")), Kt_87, ((V)("tbMixer"))), Arr(((V)(9D)), ((V)("x_toyCub")), ((V)("Toy Cubby")), R_89, ((V)("lowShelf"))), Arr(((V)(9D)), ((V)("x_ducks")), ((V)("Rubber Duck Trio")), B_88, ((V)("tbDuck"))), Arr(((V)(9D)), ((V)("x_daisyR")), ((V)("Daisy Bath Rug")), B_88, ((V)("rug2")), Lit(ref _sh[189], _ln[189], ((V)("flower")))), Arr(((V)(10D)), ((V)("x_cotLib")), ((V)("Cottage Library")), L_86, ((V)("bookcase"))), Arr(((V)(10D)), ((V)("x_famPics")), ((V)("Family Photos")), L_86, ((V)("gallery"))), Arr(((V)(10D)), ((V)("x_goldfish")), ((V)("Goldfish Bowl")), L_86, ((V)("tankSmall"))), Arr(((V)(10D)), ((V)("x_bedTV")), ((V)("Bedside TV")), R_89, ((V)("miniTV"))), Arr(((V)(10D)), ((V)("x_candSc")), ((V)("Candle Sconce")), L_86, ((V)("sconce"))), Arr(((V)(10D)), ((V)("x_succC")), ((V)("Succulent")), R_89, ((V)("succulent"))), Arr(((V)(11D)), ((V)("x_horse")), ((V)("Diner Horseshoe Sofa")), L_86, ((V)("usofa"))), Arr(((V)(11D)), ((V)("x_pRock")), ((V)("Rock Concert Poster")), L_86, ((V)("poster")), Lit(ref _sh[190], _ln[190], ((V)("music")))), Arr(((V)(11D)), ((V)("x_recRug")), ((V)("Record Rug")), Dn_90, ((V)("rug2")), Lit(ref _sh[191], _ln[191], ((V)("record")))), Arr(((V)(11D)), ((V)("x_spkWall")), ((V)("Speaker Wall")), Dn_90, ((V)("spkWall"))), Arr(((V)(11D)), ((V)("x_burstClk")), ((V)("Starburst Clock")), L_86, ((V)("wallClock"))), Arr(((V)(12D)), ((V)("x_chkRun")), ((V)("Checker Runner")), Kt_87, ((V)("rug2")), Lit(ref _sh[192], _ln[192], ((V)("check")))), Arr(((V)(12D)), ((V)("x_chromeToast")), ((V)("Chrome Toaster")), Kt_87, ((V)("tbToaster"))), Arr(((V)(12D)), ((V)("x_chromeSh")), ((V)("Chrome Shelf")), Kt_87, ((V)("wallShelf"))), Arr(((V)(12D)), ((V)("x_cookieJar")), ((V)("Cookie Jar")), Kt_87, ((V)("tbJar"))), Arr(((V)(12D)), ((V)("x_retroCon")), ((V)("Retro TV Console")), L_86, ((V)("tvstand"))), Arr(((V)(12D)), ((V)("x_atomCact")), ((V)("Atomic Cactus")), L_86, ((V)("cactus"))), Arr(((V)(13D)), ((V)("x_pinball")), ((V)("Pinball Machine")), Dn_90, ((V)("pinball"))), Arr(((V)(13D)), ((V)("x_neonStar")), ((V)("Neon Star Sign")), Dn_90, ((V)("neonSign"))), Arr(((V)(13D)), ((V)("x_boothRow")), ((V)("Diner Booth Row")), L_86, ((V)("longSofa")), Lit(ref _sh[193], _ln[193], ((V)(4D)))), Arr(((V)(13D)), ((V)("x_lobbyPalm")), ((V)("Lobby Palm")), L_86, ((V)("pottedPalm"))), Arr(((V)(13D)), ((V)("x_atomLamp")), ((V)("Atomic Lamp")), L_86, ((V)("tableLamp"))), Arr(((V)(14D)), ((V)("x_hollyMir")), ((V)("Hollywood Mirror")), B_88, ((V)("mirror"))), Arr(((V)(14D)), ((V)("x_perfR")), ((V)("Perfume Bottles")), B_88, ((V)("tbPerfume"))), Arr(((V)(14D)), ((V)("x_pMovie")), ((V)("Movie Poster")), R_89, ((V)("poster")), Lit(ref _sh[194], _ln[194], ((V)("movie")))), Arr(((V)(14D)), ((V)("x_radioR")), ((V)("Tabletop Radio")), R_89, ((V)("tbRadio"))), Arr(((V)(14D)), ((V)("x_starRug")), ((V)("Star Rug")), R_89, ((V)("rug2")), Lit(ref _sh[195], _ln[195], ((V)("star")))), Arr(((V)(14D)), ((V)("x_jetDay")), ((V)("Jet-Age Daybed")), R_89, ((V)("chaise"))), Arr(((V)(15D)), ((V)("x_driveIn")), ((V)("Drive-In Screen")), Y_91, ((V)("projector"))), Arr(((V)(15D)), ((V)("x_rWallTV")), ((V)("Rounded Wall TV")), L_86, ((V)("wallTV"))), Arr(((V)(15D)), ((V)("x_bubPost")), ((V)("Bubble Lamp Post")), Dn_90, ((V)("lantern"))), Arr(((V)(15D)), ((V)("x_recCovers")), ((V)("Record Covers")), L_86, ((V)("gallery"))), Arr(((V)(15D)), ((V)("x_chromeSc")), ((V)("Chrome Sconce")), L_86, ((V)("sconce"))), Arr(((V)(15D)), ((V)("x_cakeDome")), ((V)("Diner Cake Dome")), Kt_87, ((V)("tbCake"))), Arr(((V)(16D)), ((V)("x_modBench")), ((V)("Modern Bench Sofa")), L_86, ((V)("longSofa")), Lit(ref _sh[196], _ln[196], ((V)(3D)))), Arr(((V)(16D)), ((V)("x_bigWallTV")), ((V)("Big Wall TV")), L_86, ((V)("wallTV"))), Arr(((V)(16D)), ((V)("x_hexRug")), ((V)("Hex Rug")), L_86, ((V)("rug2")), Lit(ref _sh[197], _ln[197], ((V)("hex")))), Arr(((V)(16D)), ((V)("x_tallMonst")), ((V)("Tall Monstera")), L_86, ((V)("monstera"))), Arr(((V)(16D)), ((V)("x_budVase")), ((V)("Bud Vase")), L_86, ((V)("tbVase"))), Arr(((V)(17D)), ((V)("x_modEnd")), ((V)("Modular Sofa End")), L_86, ((V)("modEnd"))), Arr(((V)(17D)), ((V)("x_modMid")), ((V)("Modular Sofa Middle")), L_86, ((V)("modMid"))), Arr(((V)(17D)), ((V)("x_modCorner")), ((V)("Modular Sofa Corner")), L_86, ((V)("modCorner"))), Arr(((V)(17D)), ((V)("x_modL")), ((V)("L-Shape Sofa")), L_86, ((V)("lsofa"))), Arr(((V)(17D)), ((V)("x_floatSh")), ((V)("Floating Shelf")), L_86, ((V)("wallShelf"))), Arr(((V)(17D)), ((V)("x_bonsai")), ((V)("Bonsai")), L_86, ((V)("bonsai"))), Arr(((V)(18D)), ((V)("x_screen")), ((V)("Movie Screen")), L_86, ((V)("projector"))), Arr(((V)(18D)), ((V)("x_aqua")), ((V)("Big Aquarium")), L_86, ((V)("aquaBig"))), Arr(((V)(18D)), ((V)("x_console")), ((V)("Game Console")), L_86, ((V)("consoleSet"))), Arr(((V)(18D)), ((V)("x_racer")), ((V)("Racing Sim")), Dn_90, ((V)("racer"))), Arr(((V)(18D)), ((V)("x_sub")), ((V)("Subwoofer")), Dn_90, ((V)("sub"))), Arr(((V)(18D)), ((V)("x_cubeLib")), ((V)("Cube Library")), L_86, ((V)("bookcase"))), Arr(((V)(19D)), ((V)("x_pitM")), ((V)("Round Pit Sofa")), L_86, ((V)("pit"))), Arr(((V)(19D)), ((V)("x_pSunset")), ((V)("Gallery Print")), R_89, ((V)("poster")), Lit(ref _sh[198], _ln[198], ((V)("sunset")))), Arr(((V)(19D)), ((V)("x_archMir")), ((V)("Arch Mirror")), R_89, ((V)("mirror"))), Arr(((V)(19D)), ((V)("x_zigRug")), ((V)("Zigzag Rug")), R_89, ((V)("rug2")), Lit(ref _sh[199], _ln[199], ((V)("zig")))), Arr(((V)(19D)), ((V)("x_orbLamp")), ((V)("Orb Lamp")), R_89, ((V)("tableLamp"))), Arr(((V)(19D)), ((V)("x_globe")), ((V)("Desk Globe")), R_89, ((V)("tbGlobe"))), Arr(((V)(20D)), ((V)("x_fogSpk")), ((V)("Fog Speaker")), Dn_90, ((V)("smokeSpk"))), Arr(((V)(20D)), ((V)("x_lightBar")), ((V)("Light Bar")), L_86, ((V)("sconce"))), Arr(((V)(20D)), ((V)("x_galM")), ((V)("Gallery Frames")), L_86, ((V)("gallery"))), Arr(((V)(20D)), ((V)("x_glassFruit")), ((V)("Glass Fruit Bowl")), Kt_87, ((V)("tbFruit"))), Arr(((V)(20D)), ((V)("x_soap")), ((V)("Soap Pump")), B_88, ((V)("tbSoap"))), Arr(((V)(20D)), ((V)("x_lowSh")), ((V)("Low Shelf")), R_89, ((V)("lowShelf"))), Arr(((V)(20D)), ((V)("x_minClk")), ((V)("Minimal Clock")), L_86, ((V)("wallClock"))), Arr(((V)(21D)), ((V)("x_candyU")), ((V)("Candy U-Sofa")), L_86, ((V)("usofa"))), Arr(((V)(21D)), ((V)("x_rainRug")), ((V)("Rainbow Rug")), L_86, ((V)("rug2")), Lit(ref _sh[200], _ln[200], ((V)("rainbow")))), Arr(((V)(21D)), ((V)("x_gumTV")), ((V)("Gumdrop Wall TV")), L_86, ((V)("wallTV"))), Arr(((V)(21D)), ((V)("x_pSweet")), ((V)("Sweet Pal Poster")), L_86, ((V)("poster")), Lit(ref _sh[201], _ln[201], ((V)("pal")))), Arr(((V)(21D)), ((V)("x_mushLamp")), ((V)("Mushroom Lamp")), R_89, ((V)("mushLamp"))), Arr(((V)(22D)), ((V)("x_marshPit")), ((V)("Marshmallow Pit")), L_86, ((V)("pit"))), Arr(((V)(22D)), ((V)("x_gumPile")), ((V)("Gumdrop Bean Pile")), L_86, ((V)("beanpile"))), Arr(((V)(22D)), ((V)("x_taffyDay")), ((V)("Taffy Daybed")), R_89, ((V)("chaise"))), Arr(((V)(22D)), ((V)("x_shag")), ((V)("Shaggy Rug")), R_89, ((V)("rug2")), Lit(ref _sh[202], _ln[202], ((V)("shag")))), Arr(((V)(22D)), ((V)("x_tubeTank")), ((V)("Bubble Tube Tank")), L_86, ((V)("aquaCol"))), Arr(((V)(22D)), ((V)("x_cupTower")), ((V)("Cupcake Tower")), Kt_87, ((V)("tbCake"))), Arr(((V)(23D)), ((V)("x_claw")), ((V)("Claw Machine")), Dn_90, ((V)("claw"))), Arr(((V)(23D)), ((V)("x_neonLolly")), ((V)("Neon Lollipop")), Dn_90, ((V)("neonSign"))), Arr(((V)(23D)), ((V)("x_jellyBox")), ((V)("Jelly Party Box")), Dn_90, ((V)("partyBox"))), Arr(((V)(23D)), ((V)("x_handheld")), ((V)("Handheld Game")), L_86, ((V)("handheld"))), Arr(((V)(23D)), ((V)("x_snowG")), ((V)("Snow Globe")), R_89, ((V)("tbSnow"))), Arr(((V)(23D)), ((V)("x_cookieClk")), ((V)("Cookie Clock")), R_89, ((V)("wallClock"))), Arr(((V)(24D)), ((V)("x_faceRug")), ((V)("Pal Face Rug")), R_89, ((V)("rug2")), Lit(ref _sh[203], _ln[203], ((V)("face")))), Arr(((V)(24D)), ((V)("x_cloudMir")), ((V)("Cloud Mirror")), R_89, ((V)("mirror"))), Arr(((V)(24D)), ((V)("x_cloudSh")), ((V)("Cloud Shelf")), R_89, ((V)("wallShelf"))), Arr(((V)(24D)), ((V)("x_candyCub")), ((V)("Candy Cubby")), R_89, ((V)("lowShelf"))), Arr(((V)(24D)), ((V)("x_duckPar")), ((V)("Duck Parade")), B_88, ((V)("tbDuck"))), Arr(((V)(24D)), ((V)("x_candyJar")), ((V)("Candy Jar")), Kt_87, ((V)("tbJar"))), Arr(((V)(24D)), ((V)("x_lollyFl")), ((V)("Lolly Flowers")), L_86, ((V)("flowerPot"))), Arr(((V)(25D)), ((V)("x_candyLib")), ((V)("Candy Bookcase")), L_86, ((V)("bookcase"))), Arr(((V)(25D)), ((V)("x_candyTV")), ((V)("Candy TV Stand")), L_86, ((V)("tvstand"))), Arr(((V)(25D)), ((V)("x_doodles")), ((V)("Doodle Frames")), L_86, ((V)("gallery"))), Arr(((V)(25D)), ((V)("x_spiral")), ((V)("Spiral Rug")), Dn_90, ((V)("rug2")), Lit(ref _sh[204], _ln[204], ((V)("spiral")))), Arr(((V)(25D)), ((V)("x_gumSc")), ((V)("Gumdrop Sconce")), L_86, ((V)("sconce"))), Arr(((V)(25D)), ((V)("x_sugSucc")), ((V)("Sugar Succulent")), L_86, ((V)("succulent"))), Arr(((V)(25D)), ((V)("x_gumLamp")), ((V)("Gumdrop Lamp")), L_86, ((V)("tableLamp"))), Arr(((V)(26D)), ((V)("x_grand")), ((V)("Royal Settee")), L_86, ((V)("longSofa")), Lit(ref _sh[205], _ln[205], ((V)(3D)))), Arr(((V)(26D)), ((V)("x_royOval")), ((V)("Royal Oval Rug")), L_86, ((V)("rug2")), Lit(ref _sh[206], _ln[206], ((V)("oval")))), Arr(((V)(26D)), ((V)("x_sunClk")), ((V)("Sunburst Clock")), L_86, ((V)("wallClock"))), Arr(((V)(26D)), ((V)("x_porcVase")), ((V)("Porcelain Vase")), L_86, ((V)("tbVase"))), Arr(((V)(26D)), ((V)("x_pStars")), ((V)("Starry Sky Painting")), L_86, ((V)("poster")), Lit(ref _sh[207], _ln[207], ((V)("stars")))), Arr(((V)(27D)), ((V)("x_palU")), ((V)("Palace U-Sofa")), L_86, ((V)("usofa"))), Arr(((V)(27D)), ((V)("x_gildTV")), ((V)("Gilded Wall TV")), L_86, ((V)("wallTV"))), Arr(((V)(27D)), ((V)("x_palAqua")), ((V)("Palace Aquarium")), L_86, ((V)("aquaBig"))), Arr(((V)(27D)), ((V)("x_palPalm")), ((V)("Palace Palm")), L_86, ((V)("pottedPalm"))), Arr(((V)(27D)), ((V)("x_crysLamp")), ((V)("Crystal Lamp")), L_86, ((V)("tableLamp"))), Arr(((V)(27D)), ((V)("x_trophy")), ((V)("Golden Trophy")), R_89, ((V)("tbTrophy"))), Arr(((V)(28D)), ((V)("x_royDay")), ((V)("Royal Daybed")), R_89, ((V)("chaise"))), Arr(((V)(28D)), ((V)("x_gildMir")), ((V)("Gilded Mirror")), R_89, ((V)("mirror"))), Arr(((V)(28D)), ((V)("x_royStar")), ((V)("Royal Star Rug")), R_89, ((V)("rug2")), Lit(ref _sh[208], _ln[208], ((V)("star")))), Arr(((V)(28D)), ((V)("x_candles")), ((V)("Candle Trio")), R_89, ((V)("tbCandles"))), Arr(((V)(28D)), ((V)("x_musicBox")), ((V)("Music Box")), R_89, ((V)("tbBox"))), Arr(((V)(28D)), ((V)("x_crysPerf")), ((V)("Crystal Perfumes")), B_88, ((V)("tbPerfume"))), Arr(((V)(29D)), ((V)("x_cinema")), ((V)("Royal Cinema")), Dn_90, ((V)("projector"))), Arr(((V)(29D)), ((V)("x_royTower")), ((V)("Royal Speaker Tower")), Dn_90, ((V)("spkTower"))), Arr(((V)(29D)), ((V)("x_royPit")), ((V)("Royal Pit Sofa")), L_86, ((V)("pit"))), Arr(((V)(29D)), ((V)("x_palLib")), ((V)("Palace Library")), L_86, ((V)("bookcase"))), Arr(((V)(29D)), ((V)("x_royGal")), ((V)("Royal Gallery")), L_86, ((V)("gallery"))), Arr(((V)(29D)), ((V)("x_goldTea")), ((V)("Gold Tea Set")), Kt_87, ((V)("tbTeapot"))), Arr(((V)(30D)), ((V)("x_goldSh")), ((V)("Gold Shelf")), L_86, ((V)("wallShelf"))), Arr(((V)(30D)), ((V)("x_gildSc")), ((V)("Gilded Sconce")), L_86, ((V)("sconce"))), Arr(((V)(30D)), ((V)("x_royBouq")), ((V)("Royal Bouquet")), L_86, ((V)("flowerPot"))), Arr(((V)(30D)), ((V)("x_mapRug")), ((V)("Treasure Map Rug")), R_89, ((V)("rug2")), Lit(ref _sh[209], _ln[209], ((V)("map")))), Arr(((V)(30D)), ((V)("x_royCake")), ((V)("Royal Cake Dome")), Kt_87, ((V)("tbCake"))), Arr(((V)(30D)), ((V)("x_leather")), ((V)("Leather Books")), L_86, ((V)("tbBooks"))));
WT_93 = NewObj(46).Put("lsofa", ((V)(2.6))).Put("usofa", ((V)(3.2))).Put("longSofa", ((V)(3D))).Put("modEnd", ((V)(1D))).Put("modMid", ((V)(0.8))).Put("modCorner", ((V)(0.9))).Put("pit", ((V)(3D))).Put("beanpile", ((V)(1.6))).Put("chaise", ((V)(1.6))).Put("tvstand", ((V)(1.6))).Put("miniTV", ((V)(0.7))).Put("wallTV", ((V)(1.8))).Put("projector", ((V)(2.4))).Put("spkWall", ((V)(2D))).Put("sub", ((V)(1.2))).Put("smokeSpk", ((V)(1.4))).Put("partyBox", ((V)(0.9))).Put("spkTower", ((V)(1.2))).Put("tableLamp", ((V)(0.5))).Put("sconce", ((V)(0.5))).Put("lantern", ((V)(0.8))).Put("neonSign", ((V)(1D))).Put("mushLamp", ((V)(0.8))).Put("cactus", ((V)(0.5))).Put("monstera", ((V)(0.8))).Put("sunflower", ((V)(0.5))).Put("bonsai", ((V)(0.6))).Put("flowerPot", ((V)(0.5))).Put("pottedPalm", ((V)(0.9))).Put("succulent", ((V)(0.3))).Put("tankSmall", ((V)(0.6))).Put("aquaBig", ((V)(2.2))).Put("aquaCol", ((V)(1.8))).Put("pinball", ((V)(2D))).Put("claw", ((V)(2.2))).Put("racer", ((V)(2.4))).Put("consoleSet", ((V)(0.9))).Put("handheld", ((V)(0.6))).Put("rug2", ((V)(0.7))).Put("poster", ((V)(0.4))).Put("wallClock", ((V)(0.5))).Put("wallShelf", ((V)(0.5))).Put("mirror", ((V)(0.6))).Put("gallery", ((V)(0.6))).Put("bookcase", ((V)(1.3))).Put("lowShelf", ((V)(1D))).V;
AA_94 = Object_assign(NewObj(0).V, GetC(X_8, "A2", ref _ic102[99]), A3_85);
BK_95 = NewObj(0).V;
InvokeC(GetC(X_8, "BANDS", ref _ic102[101]), "forEach", ref _mc1261[103], Fn((V _arrowThis1259, int _argc1252, V b_1258, V _a1255, V _a1256, V _a1257, V[] _rest1253) => {
IC[] _ic1260 = _ic;
return SetK(BK_95, GetC(b_1258, "k", ref _ic1260[100]), b_1258);
}, 1, "", true));
InvokeC(NEW_92, "forEach", ref _mc1261[106], Fn((V _arrowThis1281, int _argc1262, V _a1264, V _a1265, V _a1266, V _a1267, V[] _rest1263) => {
MC[] _mc1286 = _mc;
IC[] _ic1287 = _ic;
V band_1282 = default;
V S_1283 = default;
V D_1284 = default;
double price_1285 = 0;
V lv_1270 = default;
V id_1272 = default;
V n_1274 = default;
V room_1276 = default;
V arch_1278 = default;
V ex_1280 = default;
{ V _t1268 = ListOf(_a1264);
{ V _t1269 = GetIdx(_t1268, 0D);
lv_1270 = _t1269; }
{ V _t1271 = GetIdx(_t1268, 1D);
id_1272 = _t1271; }
{ V _t1273 = GetIdx(_t1268, 2D);
n_1274 = _t1273; }
{ V _t1275 = GetIdx(_t1268, 3D);
room_1276 = _t1275; }
{ V _t1277 = GetIdx(_t1268, 4D);
arch_1278 = _t1277; }
{ V _t1279 = GetIdx(_t1268, 5D);
ex_1280 = _t1279; }
}
band_1282 = GetC(InvokeC(X_8, "bandOf", ref _mc1286[104], lv_1270), "k", ref _ic1287[102]);
S_1283 = Object_assign(Lit(ref _sh[210], _ln[210], band_1282), (ex_1280 is var _t1288 && Truthy(_t1288) ? _t1288 : NewObj(0).V));
D_1284 = InvokeK(AA_94, arch_1278, S_1283);
price_1285 = (Round((((50D + (ToNum(lv_1270) * 28D)) * ToNum((GetK(WT_93, arch_1278) is var _t1289 && Truthy(_t1289) ? _t1289 : ((V)(0.3))))) / 10D)) * 10D);
Object_assign(D_1284, Lit(ref _sh[211], _ln[211], n_1274, room_1276, ((V)(price_1285)), GetC(GetK(BK_95, band_1282), "cols", ref _ic1287[103]), lv_1270, band_1282, arch_1278, room_1276, (false ? V.True : V.False), id_1272));
if (Truthy((GetC(D_1284, "mount", ref _ic1287[104]) is var _t1290 && Truthy(_t1290) ? _t1290 : GetC(D_1284, "small", ref _ic1287[105])))) {
SetC(D_1284, "noBlock", ((V)(1D)), ref _ic1287[106]);
}
SetK(GetC(X_8, "CAT", ref _ic1287[107]), id_1272, D_1284);
PushC(GetC(X_8, "ITEMS", ref _ic1287[108]), ref _mc1286[105], Lit(ref _sh[212], _ln[212], id_1272, n_1274, room_1276, lv_1270, band_1282, arch_1278, ((V)(price_1285)), (false ? V.True : V.False), (false ? V.True : V.False), (false ? V.True : V.False)));
return default;
}, 1, "", true));
InvokeC(GetC(X_8, "ITEMS", ref _ic102[111]), "sort", ref _mc1261[107], Fn((V _arrowThis1299, int _argc1291, V a_1297, V b_1298, V _a1295, V _a1296, V[] _rest1292) => {
IC[] _ic1300 = _ic;
return ((V)((ToNum(GetC(a_1297, "lv", ref _ic1300[109])) - ToNum(GetC(b_1298, "lv", ref _ic1300[110])))));
}, 2, "", true));
Object_assign(GetC(X_8, "ARCH", ref _ic102[112]), AA_94);
HOSTA_96 = Arr(((V)("coffee")), ((V)("table")), ((V)("counter")), ((V)("nightstand")), ((V)("dresser")), ((V)("desk")), ((V)("chest")), ((V)("shelf")), ((V)("bar")), ((V)("bookcase")), ((V)("lowShelf")), ((V)("wallShelf")));
TOPS_97 = NewObj(0).V;
SetC(X_8, "topOf", Fn((V _arrowThis1308, int _argc1301, V t_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
MC[] _mc1312 = _mc;
IC[] _ic1311 = _ic;
V D_1309 = default;
V v_1310 = default;
if (HasProperty(TOPS_97, t_1307)) {
return GetK(TOPS_97, t_1307);
}
D_1309 = GetK(GetC(X_8, "CAT", ref _ic1311[113]), t_1307);
v_1310 = ((V)(0D));
if (Truthy((D_1309 is var _t1313 && !Truthy(_t1313) ? _t1313 : InvokeC(HOSTA_96, "includes", ref _mc1312[108], GetC(D_1309, "arch", ref _ic1311[114]))))) {
if (Truthy(GetC(D_1309, "top", ref _ic1311[115]))) {
v_1310 = GetC(D_1309, "top", ref _ic1311[116]);
} else {
try {
InvokeC(InvokeC(D_1309, "build", ref _mc1312[111], InvokeC(X_8, "pal", ref _mc1312[110], D_1309, ((V)(0D))), ((V)(""))), "forEach", ref _mc1312[112], Fn((V _arrowThis1321, int _argc1314, V S_1320, V _a1317, V _a1318, V _a1319, V[] _rest1315) => {
MC[] _mc1336 = _mc;
IC[] _ic1335 = _ic;
double a_1322 = 0;
double b_1323 = 0;
double c_1324 = 0;
double d_1325 = 0;
double y_1326 = 0;
a_1322 = 1000000000D;
b_1323 = (-1000000000D);
c_1324 = 1000000000D;
d_1325 = (-1000000000D);
y_1326 = (-1000000000D);
InvokeC(GetC(S_1320, "pts", ref _ic1335[117]), "forEach", ref _mc1336[109], Fn((V _arrowThis1334, int _argc1327, V p_1333, V _a1330, V _a1331, V _a1332, V[] _rest1328) => {
a_1322 = Min(a_1322, ToNum(GetI(p_1333, 0)));
b_1323 = Max(b_1323, ToNum(GetI(p_1333, 0)));
c_1324 = Min(c_1324, ToNum(GetI(p_1333, 2)));
d_1325 = Max(d_1325, ToNum(GetI(p_1333, 2)));
y_1326 = Max(y_1326, ToNum(GetI(p_1333, 1)));
return default;
}, 1, "", true));
if (((((b_1323 - a_1322) >= (ToNum(GetC(D_1309, "w", ref _ic1335[118])) * 0.45)) && ((d_1325 - c_1324) >= (ToNum(GetC(D_1309, "d", ref _ic1335[119])) * 0.3))) && (y_1326 < 200D))) {
v_1310 = ((V)(Max(ToNum(v_1310), y_1326)));
}
return default;
}, 1, "", true));
} catch (System.Exception _ex1337) {
V e_1338 = default;
e_1338 = Caught(_ex1337);

}
}
}
return SetK(TOPS_97, t_1307, ((V)((ToNum(v_1310) * ToNum(((D_1309 is var _t1339 && !Truthy(_t1339) ? _t1339 : GetC(D_1309, "zs", ref _ic1311[120])) is var _t1340 && Truthy(_t1340) ? _t1340 : ((V)(1D))))))));
return default;
}, 1, "", true), ref _ic102[121]);
TVZ_98 = Lit(ref _sh[213], _ln[213], ((V)(1.35)), ((V)(1.35)), ((V)(1.6)), ((V)(1.4)), ((V)(1.2)));
TVLV_99 = Fn((V _arrowThis1348, int _argc1341, V D_1347, V _a1344, V _a1345, V _a1346, V[] _rest1342) => {
IC[] _ic1349 = _ic;
return ((V)((Truthy(GetC(D_1347, "small", ref _ic1349[123])) ? 1D : (1D + (Max(0D, Min(1D, ((ToNum((GetC(D_1347, "lv", ref _ic1349[122]) is var _t1350 && Truthy(_t1350) ? _t1350 : ((V)(1D)))) - 6D) / 24D))) * 0.9)))));
}, 1, "", true);
InvokeC(Object_values(GetC(X_8, "CAT", ref _ic102[143])), "forEach", ref _mc1261[113], Fn((V _arrowThis1358, int _argc1351, V D_1357, V _a1354, V _a1355, V _a1356, V[] _rest1352) => {
IC[] _ic1360 = _ic;
double f_1359 = 0;
if (Truthy((((!(Truthy(GetK(TVZ_98, GetC(D_1357, "arch", ref _ic1360[124])))) ? V.True : V.False) is var _t1361 && Truthy(_t1361) ? _t1361 : GetC(D_1357, "zs", ref _ic1360[125])) is var _t1362 && Truthy(_t1362) ? _t1362 : ((SEqS(GetC(D_1357, "arch", ref _ic1360[126]), "tv") && SEqS(GetC(D_1357, "id", ref _ic1360[127]), "radio")) ? V.True : V.False)))) {
return default;
}
f_1359 = (ToNum(GetK(TVZ_98, GetC(D_1357, "arch", ref _ic1360[128]))) * ToNum(Call(TVLV_99, V.Undef, D_1357)));
SetC(D_1357, "zs", ((V)(f_1359)), ref _ic1360[129]);
if (Truthy((GetC(D_1357, "mount", ref _ic1360[130]) is var _t1363 && !Truthy(_t1363) ? _t1363 : GetC(D_1357, "elev", ref _ic1360[131])))) {
SetC(D_1357, "elev", ((V)(Round((ToNum(GetC(D_1357, "elev", ref _ic1360[132])) / System.Math.Sqrt(ToNum(Call(TVLV_99, V.Undef, D_1357))))))), ref _ic1360[133]);
}
OpSetC(D_1357, "w", 2, ((V)(f_1359)), ref _ic1360[134]);
OpSetC(D_1357, "d", 2, ((V)(f_1359)), ref _ic1360[135]);
if (Truthy(GetC(D_1357, "use", ref _ic1360[136]))) {
SetC(D_1357, "use", Object_assign(NewObj(0).V, GetC(D_1357, "use", ref _ic1360[137]), Lit(ref _sh[214], _ln[214], ((V)((ToNum(GetC(GetC(D_1357, "use", ref _ic1360[138]), "x", ref _ic1360[139])) * f_1359))), ((V)((ToNum(GetC(GetC(D_1357, "use", ref _ic1360[140]), "z", ref _ic1360[141])) * f_1359))))), ref _ic1360[142]);
}
return default;
}, 1, "", true));
DECZ_100 = Lit(ref _sh[215], _ln[215], ((V)(1.5)), ((V)(1.5)), ((V)(1.5)), ((V)(1.45)), ((V)(1.35)), ((V)(1.4)), ((V)(1.4)), ((V)(1.3)), ((V)(1.4)), ((V)(1.6)), ((V)(1.35)), ((V)(1.5)), ((V)(1.6)));
InvokeC(Object_values(GetC(X_8, "CAT", ref _ic102[159])), "forEach", ref _mc1261[115], Fn((V _arrowThis1371, int _argc1364, V D_1370, V _a1367, V _a1368, V _a1369, V[] _rest1365) => {
MC[] _mc1377 = _mc;
IC[] _ic1373 = _ic;
V f_1372 = default;
if (Truthy((GetC(D_1370, "zs", ref _ic1373[144]) is var _t1375 && Truthy(_t1375) ? _t1375 : (!(Truthy((GetC(D_1370, "mount", ref _ic1373[145]) is var _t1374 && Truthy(_t1374) ? _t1374 : GetC(D_1370, "small", ref _ic1373[146])))) ? V.True : V.False)))) {
return default;
}
f_1372 = (GetK(DECZ_100, GetC(D_1370, "arch", ref _ic1373[147])) is var _t1378 && Truthy(_t1378) ? _t1378 : ((V)((Truthy(InvokeC(NewRegExp(RX0, "^tb", ""), "test", ref _mc1377[114], (GetC(D_1370, "arch", ref _ic1373[148]) is var _t1376 && Truthy(_t1376) ? _t1376 : ((V)(""))))) ? 1.55 : 0D))));
if (!(Truthy(f_1372))) {
return default;
}
SetC(D_1370, "zs", f_1372, ref _ic1373[149]);
OpSetC(D_1370, "w", 2, f_1372, ref _ic1373[150]);
OpSetC(D_1370, "d", 2, f_1372, ref _ic1373[151]);
if (Truthy(GetC(D_1370, "use", ref _ic1373[152]))) {
SetC(D_1370, "use", Object_assign(NewObj(0).V, GetC(D_1370, "use", ref _ic1373[153]), Lit(ref _sh[216], _ln[216], ((V)((ToNum(GetC(GetC(D_1370, "use", ref _ic1373[154]), "x", ref _ic1373[155])) * ToNum(f_1372)))), ((V)((ToNum(GetC(GetC(D_1370, "use", ref _ic1373[156]), "z", ref _ic1373[157])) * ToNum(f_1372)))))), ref _ic1373[158]);
}
return default;
}, 1, "", true));
ROOMFIX_101 = Lit(ref _sh[217], _ln[217], ((V)("kitchen")), ((V)("kitchen")));
InvokeC(Object_values(GetC(X_8, "CAT", ref _ic102[166])), "forEach", ref _mc1261[116], Fn((V _arrowThis1386, int _argc1379, V D_1385, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
IC[] _ic1388 = _ic;
V r_1387 = default;
r_1387 = GetK(ROOMFIX_101, GetC(D_1385, "arch", ref _ic1388[160]));
if (Truthy((r_1387 is var _t1389 && !Truthy(_t1389) ? _t1389 : (!SEq(GetC(D_1385, "room", ref _ic1388[161]), r_1387) ? V.True : V.False)))) {
SetC(D_1385, "room", r_1387, ref _ic1388[162]);
if (Truthy((GetC(D_1385, "cat", ref _ic1388[163]) is var _t1390 && !Truthy(_t1390) ? _t1390 : (!SEqS(GetC(D_1385, "cat", ref _ic1388[164]), "style") ? V.True : V.False)))) {
SetC(D_1385, "cat", r_1387, ref _ic1388[165]);
}
}
return default;
}, 1, "", true));
InvokeC(GetC(X_8, "ITEMS", ref _ic102[170]), "forEach", ref _mc1261[117], Fn((V _arrowThis1398, int _argc1391, V m_1397, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
IC[] _ic1400 = _ic;
V r_1399 = default;
r_1399 = ((!(Truthy(GetC(m_1397, "surf", ref _ic1400[167]))) ? V.True : V.False) is var _t1401 && !Truthy(_t1401) ? _t1401 : GetK(ROOMFIX_101, GetC(m_1397, "arch", ref _ic1400[168])));
if (Truthy(r_1399)) {
SetC(m_1397, "room", r_1399, ref _ic1400[169]);
}
return default;
}, 1, "", true));
{
double i_1402 = 0;
i_1402 = (ToNum(GetLen(GetC(X_8, "ITEMS", ref _ic102[171]))) - 1D);
while (true) {
if (!((i_1402 >= 0D))) break;
V m_1404 = default;
V S_1405 = default;
m_1404 = GetIdx(GetC(X_8, "ITEMS", ref _ic102[172]), i_1402);
S_1405 = GetK(GetC(X_8, "SURF", ref _ic102[173]), GetC(m_1404, "id", ref _ic102[174]));
if (Truthy((S_1405 is var _t1406 && !Truthy(_t1406) ? _t1406 : (SEqS(GetC(S_1405, "arch", ref _ic102[175]), "door") ? V.True : V.False)))) {
InvokeC(GetC(X_8, "ITEMS", ref _ic102[176]), "splice", ref _mc1261[118], ((V)(i_1402)), ((V)(1D)));
}
i_1402--;
}
}
InvokeC(Object_values(GetC(X_8, "SURF", ref _ic102[179])), "forEach", ref _mc1261[119], Fn((V _arrowThis1414, int _argc1407, V S_1413, V _a1410, V _a1411, V _a1412, V[] _rest1408) => {
IC[] _ic1415 = _ic;
if (SEqS(GetC(S_1413, "arch", ref _ic1415[177]), "door")) {
SetC(S_1413, "hidden", ((V)(1D)), ref _ic1415[178]);
}
return default;
}, 1, "", true));
SetC(X_8, "EXT", ((V)(1D)), ref _ic102[180]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
