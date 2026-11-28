// house4-cat.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house4_cat_js
    {


        static readonly IC[] _ic = new IC[670];
        public static void Run()
        {
Call(Named(boot_59 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V X_8 = default;
V K_9 = default;
V solid_10 = default;
V box_11 = default;
V cush_12 = default;
V cyl_13 = default;
V ball_14 = default;
V slab_15 = default;
V slabX_16 = default;
V arcW_17 = default;
V disc_18 = default;
V pillowY_19 = default;
V pillowZ_20 = default;
V quarters_21 = default;
V mix_22 = default;
V shade_23 = default;
V prism_24 = default;
V prismZ_25 = default;
V NE_26 = default;
V GOLD_27 = default;
V CH_28 = default;
V CR_29 = default;
V WH_30 = default;
V DK_31 = default;
V TIN_32 = default;
V OLD_33 = default;
V OLD2_34 = default;
V SCR_35 = default;
V BANDS_36 = default;
V BK_37 = default;
V legs_38 = default;
V spr_39 = default;
V drips_40 = default;
V patch_41 = default;
V jewel_42 = default;
V knob_43 = default;
V book_44 = default;
V flame_45 = default;
V sideL_46 = default;
V couch_47 = default;
V A_48 = default;
V prismX_49 = default;
V S__50 = default;
V Y__51 = default;
V LV_52 = default;
V HIDDEN_53 = default;
V WT_54 = default;
V SURF_55 = default;
V ITEMS_56 = default;
V add_57 = default;
if (_self1.IsNullish) _self1 = GlobalV;
X_8 = GetC(G("window"), "House3D", ref _ic[0]);
if (!(Truthy((X_8 is var _t58 && !Truthy(_t58) ? _t58 : GetC(X_8, "K", ref _ic[1]))))) {
Call(G("setTimeout"), V.Undef, boot_59.v, ((V)(20D)));
return default;
}
if (Truthy(GetC(X_8, "ITEMS", ref _ic[2]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic[3]);
{ V _t60 = K_9;
if (_t60.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t60));
{ V _t61 = Get(_t60, "solid");
solid_10 = _t61; }
{ V _t62 = Get(_t60, "box");
box_11 = _t62; }
{ V _t63 = Get(_t60, "cush");
cush_12 = _t63; }
{ V _t64 = Get(_t60, "cyl");
cyl_13 = _t64; }
{ V _t65 = Get(_t60, "ball");
ball_14 = _t65; }
{ V _t66 = Get(_t60, "slab");
slab_15 = _t66; }
{ V _t67 = Get(_t60, "slabX");
slabX_16 = _t67; }
{ V _t68 = Get(_t60, "arcW");
arcW_17 = _t68; }
{ V _t69 = Get(_t60, "disc");
disc_18 = _t69; }
{ V _t70 = Get(_t60, "pillowY");
pillowY_19 = _t70; }
{ V _t71 = Get(_t60, "pillowZ");
pillowZ_20 = _t71; }
{ V _t72 = Get(_t60, "quarters");
quarters_21 = _t72; }
{ V _t73 = Get(_t60, "mix");
mix_22 = _t73; }
{ V _t74 = Get(_t60, "shade");
shade_23 = _t74; }
{ V _t75 = Get(_t60, "prism");
prism_24 = _t75; }
{ V _t76 = Get(_t60, "prismZ");
prismZ_25 = _t76; } }
NE_26 = GetC(K_9, "NEON", ref _ic[4]);
GOLD_27 = ((V)("#e2b14a"));
CH_28 = ((V)("#d5dde2"));
CR_29 = ((V)("#fffaf1"));
WH_30 = ((V)("#ffffff"));
DK_31 = ((V)("#36373c"));
TIN_32 = ((V)("#a9b0b4"));
OLD_33 = ((V)("#9b7f62"));
OLD2_34 = ((V)("#a88660"));
SCR_35 = ((V)("#6cc6ee"));
BANDS_36 = Arr(NewObj(5).Put("k", ((V)("junk"))).Put("n", ((V)("Junk & Thrift"))).Put("lv", Arr(((V)(1D)), ((V)(5D)))).Put("ui", ((V)("#a88a6a"))).Put("cols", Arr(NewObj(3).Put("a", ((V)("#a99a84"))).Put("b", ((V)("#c9a85a"))).Put("w", ((V)("#9a7550"))).V, NewObj(3).Put("a", ((V)("#8fa8a0"))).Put("b", ((V)("#b8714a"))).Put("w", ((V)("#8a6a48"))).V, NewObj(3).Put("a", ((V)("#c4a27a"))).Put("b", ((V)("#8fa8a0"))).Put("w", ((V)("#a88660"))).V)).V, NewObj(5).Put("k", ((V)("cot"))).Put("n", ((V)("Cozy Cottage"))).Put("lv", Arr(((V)(6D)), ((V)(10D)))).Put("ui", ((V)("#7fb565"))).Put("cols", Arr(NewObj(3).Put("a", ((V)("#9fc684"))).Put("b", ((V)("#fffaf1"))).Put("w", ((V)("#d49a60"))).V, NewObj(3).Put("a", ((V)("#e3946a"))).Put("b", ((V)("#f2c255"))).Put("w", ((V)("#c98d58"))).V, NewObj(3).Put("a", ((V)("#84b6c9"))).Put("b", ((V)("#fffaf1"))).Put("w", ((V)("#e0b07a"))).V)).V, NewObj(5).Put("k", ((V)("retro"))).Put("n", ((V)("Retro Diner"))).Put("lv", Arr(((V)(11D)), ((V)(15D)))).Put("ui", ((V)("#e2554a"))).Put("cols", Arr(NewObj(3).Put("a", ((V)("#e2554a"))).Put("b", ((V)("#fffaf1"))).Put("w", ((V)("#d5dde2"))).V, NewObj(3).Put("a", ((V)("#5cc8c0"))).Put("b", ((V)("#ffd23f"))).Put("w", ((V)("#d5dde2"))).V, NewObj(3).Put("a", ((V)("#ffd23f"))).Put("b", ((V)("#e2554a"))).Put("w", ((V)("#d5dde2"))).V)).V, NewObj(5).Put("k", ((V)("mod"))).Put("n", ((V)("Modern"))).Put("lv", Arr(((V)(16D)), ((V)(20D)))).Put("ui", ((V)("#3a3c42"))).Put("cols", Arr(NewObj(3).Put("a", ((V)("#d9d5cd"))).Put("b", ((V)("#2c2d31"))).Put("w", ((V)("#c9a37a"))).V, NewObj(3).Put("a", ((V)("#3e4046"))).Put("b", ((V)("#c8c2b6"))).Put("w", ((V)("#d8bb92"))).V, NewObj(3).Put("a", ((V)("#8e9a84"))).Put("b", ((V)("#f1eee8"))).Put("w", ((V)("#2c2d31"))).V)).V, NewObj(5).Put("k", ((V)("candy"))).Put("n", ((V)("Dreamy Candy"))).Put("lv", Arr(((V)(21D)), ((V)(25D)))).Put("ui", ((V)("#a98be8"))).Put("cols", Arr(NewObj(3).Put("a", ((V)("#bff0dc"))).Put("b", ((V)("#cdb8f5"))).Put("w", ((V)("#fff1a0"))).V, NewObj(3).Put("a", ((V)("#cdb8f5"))).Put("b", ((V)("#fff1a0"))).Put("w", ((V)("#bfe4ff"))).V, NewObj(3).Put("a", ((V)("#bfe4ff"))).Put("b", ((V)("#ffcfa8"))).Put("w", ((V)("#bff0dc"))).V)).V, NewObj(5).Put("k", ((V)("royal"))).Put("n", ((V)("Royal Palace"))).Put("lv", Arr(((V)(26D)), ((V)(30D)))).Put("ui", ((V)("#7a1e2c"))).Put("cols", Arr(NewObj(3).Put("a", ((V)("#7f2030"))).Put("b", ((V)("#e2b14a"))).Put("w", ((V)("#f3ead6"))).V, NewObj(3).Put("a", ((V)("#1f5a44"))).Put("b", ((V)("#e2b14a"))).Put("w", ((V)("#5e321f"))).V, NewObj(3).Put("a", ((V)("#4b2763"))).Put("b", ((V)("#e2b14a"))).Put("w", ((V)("#f3ead6"))).V)).V);
BK_37 = NewObj(0).V;
InvokeC(BANDS_36, "forEach", ref _ic[6], Fn((V _arrowThis84, int _argc77, V b_83, V _a80, V _a81, V _a82, V[] _rest78) => {
return SetK(BK_37, GetC(b_83, "k", ref _ic[5]), b_83);
}, 1, "", true));
legs_38 = Fn((V _arrowThis98, int _argc85, V S_91, V P_92, V x_93, V z_94, V[] _rest86) => {
V o_99 = default;
V h_95 = default;
V r_97 = default;
h_95 = (_argc85 > 4 ? _rest86[0] : V.Undef);
{ V _t96 = (_argc85 > 5 ? _rest86[1] : V.Undef); if (_t96.IsUndef) _t96 = ((V)(4D));
r_97 = _t96; }
o_99 = Arr();
InvokeC(Arr(Arr(((V)((-ToNum(x_93)))), ((V)((-ToNum(z_94))))), Arr(x_93, ((V)((-ToNum(z_94))))), Arr(((V)((-ToNum(x_93)))), z_94), Arr(x_93, z_94)), "forEach", ref _ic[19], Fn((V _arrowThis112, int _argc100, V _a102, V i_106, V _a104, V _a105, V[] _rest101) => {
V a_109 = default;
V b_111 = default;
{ V _t107 = ListOf(_a102);
{ V _t108 = GetIdx(_t107, 0D);
a_109 = _t108; }
{ V _t110 = GetIdx(_t107, 1D);
b_111 = _t110; }
}
if (SEqS(GetC(S_91, "k", ref _ic[7]), "junk")) {
InvokeC(o_99, "push", ref _ic[8], (SEqN(i_106, 3D) ? Call(cyl_13, V.Undef, a_109, ((V)(0D)), b_111, ((V)((ToNum(r_97) * 1.3))), h_95, TIN_32, NewObj(1).Put("n", ((V)(10D))).V) : Call(box_11, V.Undef, a_109, ((V)(0D)), b_111, ((V)((ToNum(r_97) * 2.4))), h_95, ((V)((ToNum(r_97) * 2.4))), OLD_33, NewObj(1).Put("r", ((V)(1D))).V)));
} else {
if (SEqS(GetC(S_91, "k", ref _ic[9]), "cot")) {
InvokeC(o_99, "push", ref _ic[11], Call(cyl_13, V.Undef, a_109, ((V)(0D)), b_111, r_97, h_95, GetC(P_92, "wD", ref _ic[10]), NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)((ToNum(h_95) * 0.3))), ((V)(0D)), ((V)(1.15))), Arr(((V)((ToNum(h_95) * 0.55))), ((V)(0D)), ((V)(0.75))), Arr(h_95, ((V)(0D)), ((V)(1D))))).V));
} else {
if (SEqS(GetC(S_91, "k", ref _ic[12]), "retro")) {
InvokeC(o_99, "push", ref _ic[13], Call(cyl_13, V.Undef, a_109, ((V)(0D)), b_111, ((V)((ToNum(r_97) * 0.75))), h_95, CH_28, NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(h_95, ((V)(0D)), ((V)(1D))))).V));
} else {
if (SEqS(GetC(S_91, "k", ref _ic[14]), "mod")) {
InvokeC(o_99, "push", ref _ic[15], Call(cyl_13, V.Undef, a_109, ((V)(0D)), b_111, ((V)((ToNum(r_97) * 0.55))), h_95, DK_31, NewObj(1).Put("n", ((V)(6D))).V));
} else {
if (SEqS(GetC(S_91, "k", ref _ic[16]), "candy")) {
double R_113 = 0;
R_113 = Max((ToNum(r_97) * 1.3), 4D);
InvokeC(o_99, "push", ref _ic[17], Call(ball_14, V.Undef, a_109, ((V)(0D)), b_111, ((V)(R_113)), GetK(NE_26, Add(i_106, ((V)(1D)))), NewObj(3).Put("sy", ((V)(Max(0.6, (ToNum(h_95) / (2D * R_113)))))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V));
} else {
double hh_114 = 0;
hh_114 = Max(1D, (ToNum(h_95) - (ToNum(r_97) * 1.2)));
InvokeC(o_99, "push", ref _ic[18], Call(cyl_13, V.Undef, a_109, ((V)((ToNum(r_97) * 1.2))), b_111, ((V)((ToNum(r_97) * 0.8))), ((V)(hh_114)), GOLD_27, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(hh_114)), ((V)(0D)), ((V)(1.15))))).V), Call(ball_14, V.Undef, a_109, ((V)(0D)), b_111, ((V)((ToNum(r_97) * 1.1))), GOLD_27, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V));
}
}
}
}
}
return default;
}, 2, "", true));
return o_99;
return default;
}, 6, "", true);
spr_39 = Fn((V _arrowThis128, int _argc115, V x_121, V y_122, V z_123, V w_124, V[] _rest116) => {
V o_129 = default;
V d_125 = default;
V n_127 = default;
d_125 = (_argc115 > 4 ? _rest116[0] : V.Undef);
{ V _t126 = (_argc115 > 5 ? _rest116[1] : V.Undef); if (_t126.IsUndef) _t126 = ((V)(10D));
n_127 = _t126; }
o_129 = Arr();
{
double i_130 = 0;
i_130 = 0D;
while (true) {
if (!(Lt(((V)(i_130)), n_127))) break;
double u_132 = 0;
double v_133 = 0;
u_132 = ((((i_130 * 37D) % 100D) / 100D) - 0.5);
v_133 = ((((i_130 * 61D) % 100D) / 100D) - 0.5);
InvokeC(o_129, "push", ref _ic[20], Call(ball_14, V.Undef, Add(x_121, ((V)((u_132 * ToNum(w_124))))), y_122, Add(z_123, ((V)((v_133 * ToNum(d_125))))), ((V)(2D)), GetIdx(NE_26, (i_130 % 6D)), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sy", ((V)(0.6))).V));
i_130++;
}
}
return o_129;
return default;
}, 6, "", true);
drips_40 = Fn((V _arrowThis147, int _argc134, V x_140, V y_141, V z_142, V w_143, V[] _rest135) => {
V o_148 = default;
V col_144 = default;
V n_146 = default;
col_144 = (_argc134 > 4 ? _rest135[0] : V.Undef);
{ V _t145 = (_argc134 > 5 ? _rest135[1] : V.Undef); if (_t145.IsUndef) _t145 = ((V)(5D));
n_146 = _t145; }
o_148 = Arr();
{
double i_149 = 0;
i_149 = 0D;
while (true) {
if (!(Lt(((V)(i_149)), n_146))) break;
InvokeC(o_148, "push", ref _ic[21], Call(ball_14, V.Undef, ((V)(((ToNum(x_140) - (ToNum(w_143) / 2D)) + ((ToNum(w_143) * (i_149 + 0.5)) / ToNum(n_146))))), ((V)(((ToNum(y_141) - 7D) - ((i_149 % 2D) * 4D)))), z_142, ((V)(4D)), col_144, NewObj(3).Put("sy", ((V)(1.5))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V));
i_149++;
}
}
return o_148;
return default;
}, 6, "", true);
patch_41 = Fn((V _arrowThis163, int _argc151, V x_157, V y_158, V z_159, V w_160, V[] _rest152) => {
V h_161 = default;
V col_162 = default;
h_161 = (_argc151 > 4 ? _rest152[0] : V.Undef);
col_162 = (_argc151 > 5 ? _rest152[1] : V.Undef);
return Call(box_11, V.Undef, x_157, y_158, z_159, w_160, h_161, ((V)(1.2)), col_162, NewObj(1).Put("r", ((V)(2D))).V);
}, 6, "", true);
jewel_42 = Fn((V _arrowThis175, int _argc164, V x_170, V y_171, V z_172, V _a169, V[] _rest165) => {
V r_174 = default;
{ V _t173 = _a169; if (_t173.IsUndef) _t173 = ((V)(5D));
r_174 = _t173; }
return Call(ball_14, V.Undef, x_170, y_171, z_172, r_174, GOLD_27);
}, 4, "", true);
knob_43 = Fn((V _arrowThis188, int _argc176, V S_182, V x_183, V y_184, V z_185, V[] _rest177) => {
V r_187 = default;
{ V _t186 = (_argc176 > 4 ? _rest177[0] : V.Undef); if (_t186.IsUndef) _t186 = ((V)(2.4));
r_187 = _t186; }
return Call(ball_14, V.Undef, x_183, y_184, z_185, r_187, (SEqS(GetC(S_182, "k", ref _ic[26]), "candy") ? GetK(NE_26, Add((GtN(x_183, 0D) ? V.True : V.False), ((V)(3D)))) : ((SEqS(GetC(S_182, "k", ref _ic[24]), "retro") || SEqS(GetC(S_182, "k", ref _ic[25]), "mod")) ? (SEqS(GetC(S_182, "k", ref _ic[22]), "mod") ? DK_31 : CH_28) : (SEqS(GetC(S_182, "k", ref _ic[23]), "junk") ? ((V)("#8a8f94")) : GOLD_27))), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 5, "", true);
book_44 = FnTup((V _arrowThis199, int _argc189, V x_195, V y_196, V z_197, V C_198, V[] _rest190) => {
return new Tup(Call(box_11, V.Undef, x_195, y_196, z_197, ((V)(26D)), ((V)(4D)), ((V)(18D)), GetIdx(C_198, 0D), NewObj(1).Put("r", ((V)(1D))).V), Call(box_11, V.Undef, Add(x_195, ((V)(1D))), Add(y_196, ((V)(4D))), z_197, ((V)(22D)), ((V)(4D)), ((V)(16D)), GetIdx(C_198, 1D), NewObj(1).Put("r", ((V)(1D))).V));
}, 4, "", true);
flame_45 = FnTup((V _arrowThis211, int _argc200, V x_206, V y_207, V z_208, V _a205, V[] _rest201) => {
V s_210 = default;
{ V _t209 = _a205; if (_t209.IsUndef) _t209 = ((V)(1D));
s_210 = _t209; }
return new Tup(Call(ball_14, V.Undef, x_206, y_207, z_208, ((V)((4D * ToNum(s_210)))), ((V)("#ffb347")), NewObj(4).Put("sy", ((V)(1.6))).Put("emit", ((V)(1D))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V), Call(ball_14, V.Undef, x_206, Add(y_207, ((V)((2D * ToNum(s_210))))), Add(z_208, ((V)(1D))), ((V)((2.2 * ToNum(s_210)))), ((V)("#fff1a8")), NewObj(4).Put("sy", ((V)(1.5))).Put("emit", ((V)(1D))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 4, "", true);
sideL_46 = FnTup((V _arrowThis223, int _argc212, V x_218, V y_219, V h_220, V d_221, V[] _rest213) => {
V col_222 = default;
col_222 = (_argc212 > 4 ? _rest213[0] : V.Undef);
return new Tup(Call(box_11, V.Undef, x_218, y_219, ((V)(0D)), ((V)(4D)), h_220, d_221, col_222, NewObj(1).Put("r", ((V)(1D))).V));
}, 5, "", true);
couch_47 = Fn((V _arrowThis232, int _argc224, V S_230, V n_231, V _a228, V _a229, V[] _rest225) => {
double W_233 = 0;
double ax_234 = 0;
V cx_235 = default;
V k_236 = default;
V fix_237 = default;
W_233 = (SEqN(n_231, 2D) ? 196D : 122D);
ax_234 = ((W_233 / 2D) - 14D);
cx_235 = (SEqN(n_231, 2D) ? Arr(((V)((-36D))), ((V)(36D))) : Arr(((V)(0D))));
k_236 = GetC(S_230, "k", ref _ic[27]);
fix_237 = GetC(S_230, "fix", ref _ic[28]);
return NewObj(5).Put("w", ((V)(W_233))).Put("d", ((V)(90D))).Put("act", ((V)("sit"))).Put("seats", InvokeC(cx_235, "map", ref _ic[29], Fn((V _arrowThis245, int _argc238, V x_244, V _a241, V _a242, V _a243, V[] _rest239) => {
return NewObj(3).Put("x", x_244).Put("z", ((V)(12D))).Put("h", ((V)((SEqS(k_236, "junk") ? 34D : 40D)))).V;
}, 1, "", true))).Put("build", Fn((V _arrowThis253, int _argc246, V P_252, V _a249, V _a250, V _a251, V[] _rest247) => {
V o_254 = default;
double by_255 = 0;
double bH_256 = 0;
double IH_257 = 0;
V on_258 = default;
V F_259 = default;
double bh_260 = 0;
double br_261 = 0;
double st_262 = 0;
V BK_263 = default;
V SC_264 = default;
V BC_265 = default;
V AR_266 = default;
o_254 = Arr();
by_255 = (SEqS(k_236, "junk") ? 0D : 7D);
bH_256 = (SEqS(k_236, "junk") ? 14D : 18D);
IH_257 = (ax_234 - (SEqS(k_236, "candy") ? 14D : 12D));
on_258 = Fn((V _arrowThis276, int _argc267, V p_273, V L_274, V fn_275, V _a272, V[] _rest268) => {
return InvokeC(L_274, "map", ref _ic[31], Fn((V _arrowThis284, int _argc277, V q_283, V _a280, V _a281, V _a282, V[] _rest278) => {
Set(q_283, "par", p_273);
if (Truthy(fn_275)) {
Set(q_283, "fn", fn_275);
}
InvokeC(o_254, "push", ref _ic[30], q_283);
return q_283;
return default;
}, 1, "", true));
}, 3, "", true);
F_259 = Arr(((V)(0D)), ((V)(0D)), ((V)(1D)));
if (!SEqS(k_236, "junk")) {
InvokeSpread(o_254, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_230, P_252, ((V)(((W_233 / 2D) - 12D))), ((V)(34D)), ((V)(7D)))).V);
}
bh_260 = (SEqS(k_236, "mod") ? 44D : (SEqS(k_236, "royal") ? 72D : 58D));
br_261 = (SEqS(k_236, "mod") ? 8D : (SEqS(k_236, "retro") ? 12D : (SEqS(k_236, "candy") ? 30D : 24D)));
st_262 = ((by_255 + bH_256) + 16D);
InvokeC(o_254, "push", ref _ic[33], Call(box_11, V.Undef, ((V)(0D)), ((V)(by_255)), ((V)(7D)), ((V)((2D * IH_257))), ((V)(bH_256)), ((V)(70D)), GetC(P_252, "aD", ref _ic[32]), NewObj(2).Put("r", ((V)((SEqS(k_236, "mod") ? 6D : 12D)))).Put("bev", ((V)(4D))).V));
BK_263 = Call(slab_15, V.Undef, ((V)(0D)), ((V)(by_255)), ((V)((-35D))), ((V)((2D * IH_257))), ((V)((bh_260 + 7D))), ((V)(14D)), GetC(P_252, "a", ref _ic[34]), NewObj(2).Put("r", ((V)(br_261))).Put("soft", ((V)(1D))).V);
InvokeC(o_254, "push", ref _ic[35], BK_263);
if (SEqS(k_236, "royal")) {
V G_285 = default;
G_285 = Call(slab_15, V.Undef, ((V)(0D)), ((V)((by_255 + 5D))), ((V)((-43D))), ((V)((W_233 - 4D))), ((V)((bh_260 + 8D))), ((V)(2D)), GOLD_27, NewObj(1).Put("r", ((V)((br_261 + 4D)))).V);
InvokeC(o_254, "push", ref _ic[36], G_285);
Call(on_258, V.Undef, G_285, Arr(Call(jewel_42, V.Undef, ((V)(0D)), ((V)(((by_255 + bh_260) + 10D))), ((V)((-40D))), ((V)(6D)))));
}
if (SEqS(k_236, "retro")) {
Call(on_258, V.Undef, BK_263, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(((by_255 + 7D) + bh_260))), ((V)((-35D))), ((V)(((2D * IH_257) - 24D))), ((V)(1.4)), ((V)(12D)), CH_28, NewObj(1).Put("r", ((V)(1D))).V)));
}
SC_264 = Arr();
BC_265 = Arr();
InvokeC(cx_235, "forEach", ref _ic[44], Fn((V _arrowThis294, int _argc286, V x_292, V i_293, V _a290, V _a291, V[] _rest287) => {
double sag_295 = 0;
double w_296 = 0;
sag_295 = (((SEqS(k_236, "junk") && !(Truthy(fix_237))) && SEqN(i_293, (ToNum(GetC(cx_235, "length", ref _ic[37])) - 1D))) ? (-5D) : 0D);
w_296 = ((SEqN(n_231, 2D) ? (2D * Min((IH_257 - System.Math.Abs(ToNum(x_292))), System.Math.Abs(ToNum(x_292)))) : (2D * IH_257)) - 2D);
InvokeC(o_254, "push", ref _ic[40], SetK(SC_264, i_293, Call(pillowY_19, V.Undef, x_292, ((V)((by_255 + bH_256))), ((V)(16D)), ((V)(w_296)), ((V)(((SEqS(k_236, "mod") ? 13D : 16D) + sag_295))), ((V)(52D)), (Truthy((((SEqS(k_236, "junk") ? V.True : V.False) is var _t297 && !Truthy(_t297) ? _t297 : i_293) is var _t298 && !Truthy(_t298) ? _t298 : (!(Truthy(fix_237)) ? V.True : V.False))) ? GetC(P_252, "b", ref _ic[38]) : GetC(P_252, "aL", ref _ic[39])))));
InvokeC(o_254, "push", ref _ic[43], SetK(BC_265, i_293, (SEqS(k_236, "mod") ? Call(box_11, V.Undef, x_292, ((V)((by_255 + bH_256))), ((V)((-21D))), ((V)((w_296 - 4D))), ((V)(38D)), ((V)(14D)), GetC(P_252, "aL", ref _ic[41]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(3D))).V) : Call(pillowZ_20, V.Undef, x_292, ((V)((by_255 + bH_256))), ((V)((-19D))), ((V)(w_296)), ((V)((40D + sag_295))), ((V)(18D)), GetC(P_252, "aL", ref _ic[42])))));
return default;
}, 2, "", true));
AR_266 = NewObj(0).V;
if (SEqS(k_236, "candy")) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[47], Fn((V _arrowThis306, int _argc299, V s_305, V _a302, V _a303, V _a304, V[] _rest300) => {
return InvokeC(o_254, "push", ref _ic[46], SetK(AR_266, s_305, Call(ball_14, V.Undef, ((V)((ToNum(s_305) * (ax_234 + 2D)))), ((V)((by_255 - 2D))), ((V)(2D)), ((V)(22D)), GetC(P_252, "b", ref _ic[45]), NewObj(5).Put("sx", ((V)(0.72))).Put("sy", ((V)(1.1))).Put("sz", ((V)(2D))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).V)));
}, 1, "", true));
} else {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[50], Fn((V _arrowThis314, int _argc307, V s_313, V _a310, V _a311, V _a312, V[] _rest308) => {
return InvokeC(o_254, "push", ref _ic[49], SetK(AR_266, s_313, Call(slab_15, V.Undef, ((V)((ToNum(s_313) * ax_234))), ((V)(by_255)), ((V)(2D)), ((V)(24D)), ((V)((SEqS(k_236, "mod") ? 32D : 44D))), ((V)(86D)), GetC(P_252, "a", ref _ic[48]), NewObj(2).Put("r", ((V)((SEqS(k_236, "mod") ? 4D : 12D)))).Put("soft", ((V)(1D))).V)));
}, 1, "", true));
}
if ((SEqS(k_236, "junk") && !(Truthy(fix_237)))) {
Call(on_258, V.Undef, GetIdx(AR_266, (-1D)), Arr(Call(patch_41, V.Undef, ((V)(((-ax_234) + 3D))), ((V)((by_255 + 18D))), ((V)(45.6)), ((V)(12D)), ((V)(12D)), GetC(P_252, "b", ref _ic[51]))), F_259);
Call(on_258, V.Undef, GetIdx(SC_264, 0D), Arr(Call(patch_41, V.Undef, ((V)((ToNum(GetIdx(cx_235, 0D)) - 12D))), ((V)((by_255 + 19D))), ((V)(42.6)), ((V)(18D)), ((V)(8D)), ((V)("#c9a85a")))), F_259);
Call(on_258, V.Undef, GetIdx(AR_266, 1D), Arr(Call(patch_41, V.Undef, ((V)((ax_234 - 4D))), ((V)((by_255 + 28D))), ((V)(45.6)), ((V)(10D)), ((V)(8D)), ((V)("#8fa8a0")))), F_259);
}
if (Truthy(fix_237)) {
double j_315 = 0;
V x_316 = default;
j_315 = (SEqN(n_231, 2D) ? 1D : 0D);
x_316 = GetIdx(cx_235, j_315);
Call(on_258, V.Undef, GetIdx(SC_264, j_315), Arr(Call(pillowY_19, V.Undef, x_316, ((V)((st_262 - 1D))), ((V)(4D)), ((V)(56D)), ((V)(8D)), ((V)(30D)), GetC(P_252, "b", ref _ic[52]))));
Call(on_258, V.Undef, GetIdx(SC_264, j_315), Arr(Call(box_11, V.Undef, x_316, ((V)(((by_255 + bH_256) + 2D))), ((V)(42.6)), ((V)(56D)), ((V)(14D)), ((V)(1.2)), GetC(P_252, "b", ref _ic[53]), NewObj(1).Put("r", ((V)(3D))).V)), F_259);
}
if (SEqS(k_236, "cot")) {
double px_317 = 0;
V TP_318 = default;
px_317 = (ToNum(GetIdx(cx_235, 0D)) - (SEqN(n_231, 2D) ? 12D : 0D));
{ Tup _t319 = CallT(on_258, V.Undef, GetIdx(SC_264, 0D), Arr(Call(pillowZ_20, V.Undef, ((V)(px_317)), ((V)(st_262)), ((V)((-5D))), ((V)(30D)), ((V)(28D)), ((V)(10D)), GetC(P_252, "b", ref _ic[54])))).Listed();
TP_318 = _t319.Get(0);
}
Call(on_258, V.Undef, TP_318, Arr(Call(ball_14, V.Undef, ((V)(px_317)), ((V)((st_262 + 11D))), ((V)((-0.2))), ((V)(3D)), GetC(P_252, "a", ref _ic[55]), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.5))).V)), F_259);
}
if (SEqS(k_236, "candy")) {
Call(on_258, V.Undef, BK_263, Call(spr_39, V.Undef, ((V)(0D)), ((V)(((by_255 + 5D) + bh_260))), ((V)((-35D))), ((V)(((2D * IH_257) - 30D))), ((V)(8D)), ((V)(9D))));
}
if (SEqS(k_236, "royal")) {
InvokeC(cx_235, "forEach", ref _ic[57], Fn((V _arrowThis328, int _argc320, V x_326, V i_327, V _a324, V _a325, V[] _rest321) => {
return Call(on_258, V.Undef, GetK(BC_265, i_327), InvokeC(Arr(((V)((-22D))), ((V)(0D)), ((V)(22D))), "map", ref _ic[56], Fn((V _arrowThis336, int _argc329, V t_335, V _a332, V _a333, V _a334, V[] _rest330) => {
return Call(ball_14, V.Undef, Add(x_326, t_335), ((V)((by_255 + 40D))), ((V)((-9.6))), ((V)(2.4)), GOLD_27, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.5))).V);
}, 1, "", true)), F_259);
}, 2, "", true));
}
if (SEqS(k_236, "mod")) {
Call(on_258, V.Undef, GetIdx(SC_264, (ToNum(GetC(cx_235, "length", ref _ic[58])) - 1D)), Arr(Call(pillowZ_20, V.Undef, Add(GetIdx(cx_235, (ToNum(GetC(cx_235, "length", ref _ic[59])) - 1D)), ((V)(14D))), ((V)((st_262 - 3D))), ((V)((-5D))), ((V)(28D)), ((V)(26D)), ((V)(9D)), GetC(P_252, "b", ref _ic[60]))));
}
return o_254;
return default;
}, 1, "build", true)).V;
return default;
}, 2, "", true);
A_48 = NewObj(51).Put("sofa", Fn((V _arrowThis344, int _argc337, V S_343, V _a340, V _a341, V _a342, V[] _rest338) => {
return Call(couch_47, V.Undef, S_343, ((V)(2D)));
}, 1, "sofa", true)).Put("armchair", Fn((V _arrowThis352, int _argc345, V S_351, V _a348, V _a349, V _a350, V[] _rest346) => {
return Call(couch_47, V.Undef, S_351, ((V)(1D)));
}, 1, "armchair", true)).Put("coffee", Fn((V _arrowThis360, int _argc353, V S_359, V _a356, V _a357, V _a358, V[] _rest354) => {
return NewObj(4).Put("w", ((V)(122D))).Put("d", ((V)(66D))).Put("round", ((V)((Truthy(((SEqS(GetC(S_359, "k", ref _ic[61]), "candy") ? V.True : V.False) is var _t361 && Truthy(_t361) ? _t361 : GetC(S_359, "spool", ref _ic[62]))) ? 1D : 0D)))).Put("build", Fn((V _arrowThis369, int _argc362, V P_368, V _a365, V _a366, V _a367, V[] _rest363) => {
V k_370 = default;
V o_371 = default;
double h_372 = 0;
k_370 = GetC(S_359, "k", ref _ic[63]);
o_371 = Arr();
if (Truthy(GetC(S_359, "spool", ref _ic[64]))) {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(6D)), OLD2_34, NewObj(2).Put("rz", ((V)(30D))).Put("n", ((V)(20D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(18D)), ((V)(22D)), OLD_33, NewObj(1).Put("n", ((V)(14D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(48D)), ((V)(7D)), OLD2_34, NewObj(2).Put("rz", ((V)(33D))).Put("n", ((V)(20D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(35D)), ((V)(0D)), ((V)(40D)), ((V)(0.6)), ((V)("#c4a882")), NewObj(2).Put("rz", ((V)(27D))).Put("n", ((V)(18D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(35.6)), ((V)(4D)), ((V)(7D)), ((V)(10D)), CR_29, NewObj(1).Put("n", ((V)(10D))).V)).Spread(Call(book_44, V.Undef, ((V)(16D)), ((V)(35.6)), ((V)((-4D))), Arr(((V)("#8fa8a0")), ((V)("#c9a85a"))))).V;
}
if (SEqS(k_370, "junk")) {
InvokeC(Arr(((V)((-30D))), ((V)(30D))), "forEach", ref _ic[65], Fn((V _arrowThis381, int _argc373, V x_379, V i_380, V _a377, V _a378, V[] _rest374) => {
V c_382 = default;
c_382 = (Truthy(i_380) ? OLD2_34 : OLD_33);
Invoke(o_371, "push", Call(box_11, V.Undef, x_379, ((V)(0D)), ((V)((-23D))), ((V)(56D)), ((V)(30D)), ((V)(4D)), Call(shade_23, V.Undef, c_382, ((V)(0.85)))), Call(box_11, V.Undef, ((V)((ToNum(x_379) - 26D))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(30D)), ((V)(50D)), c_382), Call(box_11, V.Undef, Add(x_379, ((V)(26D))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(30D)), ((V)(50D)), c_382), Call(box_11, V.Undef, x_379, ((V)(6D)), ((V)(23D)), ((V)(56D)), ((V)(7D)), ((V)(4D)), c_382), Call(box_11, V.Undef, x_379, ((V)(18D)), ((V)(23D)), ((V)(56D)), ((V)(7D)), ((V)(4D)), c_382), Call(box_11, V.Undef, x_379, ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(3D)), ((V)(46D)), Call(shade_23, V.Undef, c_382, ((V)(0.7)))));
return default;
}, 2, "", true));
InvokeC(o_371, "push", ref _ic[66], Call(box_11, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(126D)), ((V)(4D)), ((V)(56D)), ((V)("#b89a74")), NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_13, V.Undef, ((V)(26D)), ((V)(34D)), ((V)(4D)), ((V)(5D)), ((V)(9D)), TIN_32, NewObj(1).Put("n", ((V)(10D))).V), Call(box_11, V.Undef, ((V)((-24D))), ((V)(34D)), ((V)((-2D))), ((V)(26D)), ((V)(2D)), ((V)(18D)), ((V)("#e8dcc0")), NewObj(1).Put("r", ((V)(1D))).V));
return o_371;
}
if (SEqS(k_370, "retro")) {
return new ArrBuilder().Spread(Call(legs_38, V.Undef, S_359, P_368, ((V)(40D)), ((V)(16D)), ((V)(24D)), ((V)(4D)))).Add(Call(cyl_13, V.Undef, ((V)((-24D))), ((V)(24D)), ((V)(0D)), ((V)(40D)), ((V)(7D)), GetC(P_368, "a", ref _ic[67]), NewObj(2).Put("rz", ((V)(28D))).Put("n", ((V)(18D))).V)).Add(Call(cyl_13, V.Undef, ((V)(26D)), ((V)(24D)), ((V)(3D)), ((V)(34D)), ((V)(7D)), GetC(P_368, "a", ref _ic[68]), NewObj(2).Put("rz", ((V)(24D))).Put("n", ((V)(18D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-24D))), ((V)(31D)), ((V)(0D)), ((V)(37D)), ((V)(0.6)), GetC(P_368, "aL", ref _ic[69]), NewObj(2).Put("rz", ((V)(25D))).Put("n", ((V)(18D))).V)).Add(Call(ball_14, V.Undef, ((V)(28D)), ((V)(31D)), ((V)(2D)), ((V)(6D)), GetC(P_368, "b", ref _ic[70]))).Add(Call(cyl_13, V.Undef, ((V)((-30D))), ((V)(31D)), ((V)(4D)), ((V)(6D)), ((V)(8D)), CH_28, NewObj(1).Put("n", ((V)(10D))).V)).V;
}
if (SEqS(k_370, "candy")) {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(12D)), GetC(P_368, "a", ref _ic[71]), NewObj(3).Put("rz", ((V)(32D))).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(4D))), Arr(((V)(5D)), ((V)(0D))), Arr(((V)(12D)), ((V)(4D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(47D)), ((V)(8D)), CR_29, NewObj(2).Put("rz", ((V)(28D))).Put("n", ((V)(20D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(0D)), ((V)(52D)), ((V)(12D)), GetC(P_368, "a", ref _ic[72]), NewObj(3).Put("rz", ((V)(32D))).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(4D))), Arr(((V)(7D)), ((V)(0D))), Arr(((V)(12D)), ((V)(6D))))).V)).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(64D)), ((V)(32D)), ((V)(11D)))).V;
}
h_372 = (SEqS(k_370, "mod") ? 24D : 28D);
InvokeSpread(o_371, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_359, P_368, ((V)(50D)), ((V)(22D)), ((V)(h_372)), ((V)(3.5)))).V);
InvokeC(o_371, "push", ref _ic[74], Call(box_11, V.Undef, ((V)(0D)), ((V)(h_372)), ((V)(0D)), ((V)(122D)), ((V)((SEqS(k_370, "mod") ? 6D : 8D))), ((V)(66D)), (SEqS(k_370, "royal") ? ((V)("#f4f1ea")) : GetC(P_368, "w", ref _ic[73])), NewObj(2).Put("r", ((V)((SEqS(k_370, "mod") ? 4D : 12D)))).Put("bev", ((V)(2D))).V));
if (SEqS(k_370, "royal")) {
Invoke(o_371, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)((h_372 - 3D))), ((V)(0D)), ((V)(125D)), ((V)(3D)), ((V)(69D)), GOLD_27, NewObj(1).Put("r", ((V)(12D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_372 + 8D))), ((V)(0D)), ((V)(16D)), ((V)(7D)), GOLD_27, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(8D))), Arr(((V)(7D)), ((V)(0D))))).V), Call(ball_14, V.Undef, ((V)((-5D))), ((V)((h_372 + 13D))), ((V)(0D)), ((V)(6D)), ((V)("#e85a3a"))), Call(ball_14, V.Undef, ((V)(6D)), ((V)((h_372 + 13D))), ((V)(3D)), ((V)(6D)), ((V)("#9fc684"))), Call(ball_14, V.Undef, ((V)(0D)), ((V)((h_372 + 16D))), ((V)((-4D))), ((V)(5D)), ((V)("#8f7bff"))));
} else {
if (SEqS(k_370, "cot")) {
InvokeC(o_371, "push", ref _ic[78], Call(cyl_13, V.Undef, ((V)((-24D))), ((V)((h_372 + 8D))), ((V)((-2D))), ((V)(18D)), ((V)(0.6)), CR_29, NewObj(1).Put("n", ((V)(16D))).V), Call(cyl_13, V.Undef, ((V)((-24D))), ((V)((h_372 + 8.6))), ((V)((-2D))), ((V)(9D)), ((V)(10D)), GetC(P_368, "b", ref _ic[75]), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(3D))), Arr(((V)(5D)), ((V)(0D))), Arr(((V)(10D)), ((V)(2D))))).V), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)((h_372 + 13D))), ((V)((-2D))), ((V)(2D)), ((V)(2D)), GetC(P_368, "b", ref _ic[76]), NewObj(1).Put("n", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(26D)), ((V)((h_372 + 8D))), ((V)(4D)), ((V)(28D)), ((V)(4D)), ((V)(20D)), GetC(P_368, "a", ref _ic[77]), NewObj(1).Put("r", ((V)(2D))).V));
} else {
InvokeSpread(o_371, "push", new ArrBuilder().Spread(Call(book_44, V.Undef, ((V)((-26D))), ((V)((h_372 + 6D))), ((V)((-4D))), Arr(GetC(P_368, "b", ref _ic[79]), CR_29))).Add(Call(cyl_13, V.Undef, ((V)(28D)), ((V)((h_372 + 6D))), ((V)(6D)), ((V)(5D)), ((V)(12D)), ((V)("#c9c9c4")), NewObj(1).Put("n", ((V)(10D))).V)).Add(Call(ball_14, V.Undef, ((V)(28D)), ((V)((h_372 + 18D))), ((V)(6D)), ((V)(6D)), ((V)("#8fc176")))).V);
}
}
return o_371;
return default;
}, 1, "build", true)).V;
}, 1, "coffee", true)).Put("tv", Fn((V _arrowThis390, int _argc383, V S_389, V _a386, V _a387, V _a388, V[] _rest384) => {
return NewObj(4).Put("w", ((V)(110D))).Put("d", ((V)(44D))).Spread((Truthy(GetC(S_389, "radio", ref _ic[80])) ? NewObj(0).V : NewObj(3).Put("act", ((V)("watch"))).Put("anim", ((V)("tv"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(112D))).V).V)).Put("build", Fn((V _arrowThis398, int _argc391, V P_397, V _a394, V _a395, V _a396, V[] _rest392) => {
V k_399 = default;
V o_400 = default;
V lg_401 = default;
double cy_402 = 0;
double ch_403 = 0;
double sy_404 = 0;
k_399 = GetC(S_389, "k", ref _ic[81]);
o_400 = Arr();
if (Truthy(GetC(S_389, "radio", ref _ic[82]))) {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(74D)), ((V)(92D)), ((V)(36D)), OLD2_34, NewObj(2).Put("r", ((V)(4D))).Put("bev", ((V)(2D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(0D)), ((V)(74D)), ((V)(34D)), ((V)(36D)), OLD2_34, NewObj(1).Put("r", ((V)(30D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(18.4)), ((V)(56D)), ((V)(34D)), ((V)(1D)), ((V)("#c9b48e")), NewObj(1).Put("r", ((V)(6D))).V), Call(disc_18, V.Undef, ((V)((-14D))), ((V)(32D)), ((V)(18D)), ((V)(7D)), ((V)(1.4)), ((V)("#5a4a40"))), Call(disc_18, V.Undef, ((V)(14D)), ((V)(32D)), ((V)(18D)), ((V)(7D)), ((V)(1.4)), ((V)("#5a4a40"))), Call(box_11, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(18.4)), ((V)(56D)), ((V)(16D)), ((V)(1D)), OLD_33, NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(18.4)), ((V)(40D)), ((V)(6D)), ((V)(1D)), ((V)("#e8dcc0")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V));
}
if (SEqS(k_399, "junk")) {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(70D)), ((V)(30D)), ((V)(40D)), OLD_33, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(20.3)), ((V)(64D)), ((V)(1.6)), ((V)(0.8)), ((V)("#7d6248"))), Call(box_11, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(62D)), ((V)(48D)), ((V)(40D)), ((V)("#8a7d6c")), NewObj(2).Put("r", ((V)(10D))).Put("bev", ((V)(3D))).V), Call(box_11, V.Undef, ((V)((-7D))), ((V)(36D)), ((V)(20.2)), ((V)(42D)), ((V)(34D)), ((V)(1D)), ((V)("#9fc6c0")), NewObj(3).Put("r", ((V)(9D))).Put("emit", ((V)(1D))).Put("scr", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(22D)), ((V)(58D)), ((V)(20D)), ((V)(3D)), ((V)("#5a4a40")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(ball_14, V.Undef, ((V)(22D)), ((V)(46D)), ((V)(20D)), ((V)(3D)), ((V)("#5a4a40")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)((-10D))), ((V)(78D)), ((V)((-4D))), ((V)(1.2)), ((V)(24D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_13, V.Undef, ((V)(12D)), ((V)(78D)), ((V)((-4D))), ((V)(1.2)), ((V)(20D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V), Call(ball_14, V.Undef, ((V)((-10D))), ((V)(101D)), ((V)((-4D))), ((V)(2D)), CH_28, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(patch_41, V.Undef, ((V)((-28D))), ((V)(36D)), ((V)(20.6)), ((V)(8D)), ((V)(14D)), ((V)("#c9a85a"))));
}
lg_401 = ((SEqS(k_399, "retro") || SEqS(k_399, "mod")) ? V.True : V.False);
cy_402 = (Truthy(lg_401) ? 10D : 0D);
ch_403 = (SEqS(k_399, "mod") ? 16D : 30D);
if (Truthy(lg_401)) {
InvokeSpread(o_400, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_389, P_397, ((V)(46D)), ((V)(14D)), ((V)(10D)), ((V)(3D)))).V);
}
InvokeC(o_400, "push", ref _ic[85], Call(box_11, V.Undef, ((V)(0D)), ((V)(cy_402)), ((V)(0D)), ((V)(110D)), ((V)(ch_403)), ((V)(40D)), (SEqS(k_399, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_399, "candy") ? GetC(P_397, "b", ref _ic[83]) : GetC(P_397, "w", ref _ic[84]))), NewObj(2).Put("r", ((V)((SEqS(k_399, "candy") ? 14D : 5D)))).Put("bev", ((V)(2D))).V));
if (!SEqS(k_399, "mod")) {
InvokeC(o_400, "push", ref _ic[88], Call(box_11, V.Undef, ((V)((-27D))), ((V)((cy_402 + 4D))), ((V)(20.4)), ((V)(50D)), ((V)((ch_403 - 8D))), ((V)(1D)), (SEqS(k_399, "royal") ? GOLD_27 : GetC(P_397, "wL", ref _ic[86])), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(27D)), ((V)((cy_402 + 4D))), ((V)(20.4)), ((V)(50D)), ((V)((ch_403 - 8D))), ((V)(1D)), (SEqS(k_399, "royal") ? GOLD_27 : GetC(P_397, "wL", ref _ic[87])), NewObj(1).Put("r", ((V)(3D))).V));
} else {
InvokeC(o_400, "push", ref _ic[90], Call(box_11, V.Undef, ((V)(0D)), ((V)((cy_402 + 4D))), ((V)(20.4)), ((V)(100D)), ((V)(3D)), ((V)(0.6)), GetC(P_397, "b", ref _ic[89]), NewObj(1).Put("r", ((V)(1D))).V));
}
sy_404 = (cy_402 + ch_403);
if (SEqS(k_399, "retro")) {
InvokeSpread(o_400, "push", new ArrBuilder().Spread(InvokeC(Call(legs_38, V.Undef, S_389, P_397, ((V)(18D)), ((V)(4D)), ((V)(6D)), ((V)(2D))), "map", ref _ic[91], Fn((V _arrowThis412, int _argc405, V s_411, V _a408, V _a409, V _a410, V[] _rest406) => {
return s_411;
}, 1, "", true))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)((sy_404 + 6D))), ((V)((-4D))), ((V)(80D)), ((V)(56D)), ((V)(24D)), GetC(P_397, "a", ref _ic[92]), NewObj(2).Put("r", ((V)(20D))).Put("bev", ((V)(5D))).V)).Add(Call(box_11, V.Undef, ((V)((-8D))), ((V)((sy_404 + 14D))), ((V)(8.4)), ((V)(52D)), ((V)(40D)), ((V)(1D)), SCR_35, NewObj(3).Put("r", ((V)(12D))).Put("emit", ((V)(1D))).Put("scr", ((V)(1D))).V)).Add(Call(ball_14, V.Undef, ((V)(30D)), ((V)((sy_404 + 42D))), ((V)(8D)), ((V)(3.5)), CH_28, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).Add(Call(ball_14, V.Undef, ((V)(30D)), ((V)((sy_404 + 28D))), ((V)(8D)), ((V)(3.5)), CH_28, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-14D))), ((V)((sy_404 + 62D))), ((V)((-4D))), ((V)(1D)), ((V)(18D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V)).Add(Call(cyl_13, V.Undef, ((V)(14D)), ((V)((sy_404 + 62D))), ((V)((-4D))), ((V)(1D)), ((V)(18D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V)).V);
} else {
if (SEqS(k_399, "mod")) {
InvokeC(o_400, "push", ref _ic[93], Call(box_11, V.Undef, ((V)(0D)), ((V)(sy_404)), ((V)((-6D))), ((V)(104D)), ((V)(58D)), ((V)(5D)), ((V)("#2f2f3a")), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)((sy_404 + 3D))), ((V)((-3.4))), ((V)(98D)), ((V)(52D)), ((V)(0.6)), SCR_35, NewObj(3).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).Put("scr", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(18D)), ((V)((sy_404 + 8D))), ((V)((-3D))), ((V)(44D)), ((V)(12D)), ((V)(0.4)), ((V)("#9fc684")), NewObj(2).Put("r", ((V)(6D))).Put("emit", ((V)(1D))).V));
} else {
if (SEqS(k_399, "candy")) {
InvokeSpread(o_400, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(sy_404)), ((V)((-4D))), ((V)(92D)), ((V)(60D)), ((V)(18D)), GetC(P_397, "a", ref _ic[94]), NewObj(2).Put("r", ((V)(26D))).Put("bev", ((V)(5D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)((sy_404 + 9D))), ((V)(5.4)), ((V)(70D)), ((V)(42D)), ((V)(0.8)), SCR_35, NewObj(3).Put("r", ((V)(16D))).Put("emit", ((V)(1D))).Put("scr", ((V)(1D))).V)).Add(Call(ball_14, V.Undef, ((V)((-36D))), ((V)((sy_404 + 56D))), ((V)((-4D))), ((V)(8D)), GetIdx(NE_26, 1D))).Add(Call(ball_14, V.Undef, ((V)(36D)), ((V)((sy_404 + 56D))), ((V)((-4D))), ((V)(8D)), GetIdx(NE_26, 4D))).Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)((sy_404 + 60D))), ((V)(5D)), ((V)(70D)), GetC(P_397, "aL", ref _ic[95]), ((V)(5D)))).V);
} else {
if (SEqS(k_399, "royal")) {
Invoke(o_400, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(sy_404)), ((V)((-6D))), ((V)(102D)), ((V)(64D)), ((V)(6D)), GOLD_27, NewObj(1).Put("r", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)((sy_404 + 5D))), ((V)((-2.8))), ((V)(92D)), ((V)(54D)), ((V)(0.6)), SCR_35, NewObj(3).Put("r", ((V)(4D))).Put("emit", ((V)(1D))).Put("scr", ((V)(1D))).V), Call(jewel_42, V.Undef, ((V)(0D)), ((V)((sy_404 + 64D))), ((V)((-6D))), ((V)(6D))), Call(ball_14, V.Undef, ((V)((-50D))), ((V)((sy_404 + 60D))), ((V)((-6D))), ((V)(4D)), GOLD_27), Call(ball_14, V.Undef, ((V)(50D)), ((V)((sy_404 + 60D))), ((V)((-6D))), ((V)(4D)), GOLD_27));
} else {
InvokeC(o_400, "push", ref _ic[97], Call(box_11, V.Undef, ((V)(0D)), ((V)(sy_404)), ((V)((-4D))), ((V)(86D)), ((V)(58D)), ((V)(16D)), GetC(P_397, "wD", ref _ic[96]), NewObj(2).Put("r", ((V)(8D))).Put("bev", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)((sy_404 + 7D))), ((V)(4.2)), ((V)(70D)), ((V)(44D)), ((V)(0.8)), SCR_35, NewObj(3).Put("r", ((V)(6D))).Put("emit", ((V)(1D))).Put("scr", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(16D)), ((V)((sy_404 + 12D))), ((V)(4.8)), ((V)(30D)), ((V)(10D)), ((V)(0.4)), ((V)("#e9f7fd")), NewObj(2).Put("r", ((V)(5D))).Put("emit", ((V)(1D))).V));
}
}
}
}
return o_400;
return default;
}, 1, "build", true)).V;
}, 1, "tv", true)).Put("shelf", Fn((V _arrowThis420, int _argc413, V S_419, V _a416, V _a417, V _a418, V[] _rest414) => {
return NewObj(3).Put("w", ((V)(102D))).Put("d", ((V)(36D))).Put("build", Fn((V _arrowThis428, int _argc421, V P_427, V _a424, V _a425, V _a426, V[] _rest422) => {
V k_429 = default;
V o_430 = default;
V C_431 = default;
V fc_432 = default;
double H_433 = 0;
double th_434 = 0;
k_429 = GetC(S_419, "k", ref _ic[98]);
o_430 = Arr();
C_431 = Arr(((V)("#e3946a")), ((V)("#84b6c9")), ((V)("#f2c255")), ((V)("#9fc684")), ((V)("#8f86c9")), ((V)("#fffaf1")));
if (SEqS(k_429, "junk")) {
InvokeC(Arr(Arr(((V)((-24D))), ((V)(0D)), OLD_33), Arr(((V)(24D)), ((V)(0D)), OLD2_34), Arr(((V)((-12D))), ((V)(36D)), ((V)("#b89a74")))), "forEach", ref _ic[99], Fn((V _arrowThis449, int _argc435, V _a437, V i_441, V _a439, V _a440, V[] _rest436) => {
V x_444 = default;
V y_446 = default;
V c_448 = default;
{ V _t442 = ListOf(_a437);
{ V _t443 = GetIdx(_t442, 0D);
x_444 = _t443; }
{ V _t445 = GetIdx(_t442, 1D);
y_446 = _t445; }
{ V _t447 = GetIdx(_t442, 2D);
c_448 = _t447; }
}
Invoke(o_430, "push", Call(box_11, V.Undef, x_444, y_446, ((V)((-15D))), ((V)(46D)), ((V)(36D)), ((V)(4D)), Call(shade_23, V.Undef, c_448, ((V)(0.8)))), Call(box_11, V.Undef, ((V)((ToNum(x_444) - 21D))), y_446, ((V)(0D)), ((V)(4D)), ((V)(36D)), ((V)(34D)), c_448), Call(box_11, V.Undef, Add(x_444, ((V)(21D))), y_446, ((V)(0D)), ((V)(4D)), ((V)(36D)), ((V)(34D)), c_448), Call(box_11, V.Undef, x_444, y_446, ((V)(0D)), ((V)(46D)), ((V)(4D)), ((V)(34D)), c_448), Call(box_11, V.Undef, x_444, Add(y_446, ((V)(32D))), ((V)(0D)), ((V)(46D)), ((V)(4D)), ((V)(34D)), c_448), Call(box_11, V.Undef, ((V)((ToNum(x_444) - 8D))), Add(y_446, ((V)(4D))), ((V)((-2D))), ((V)(8D)), ((V)((24D - (ToNum(i_441) * 3D)))), ((V)(22D)), GetK(C_431, i_441), NewObj(1).Put("r", ((V)(1D))).V), Call(box_11, V.Undef, Add(x_444, ((V)(2D))), Add(y_446, ((V)(4D))), ((V)((-2D))), ((V)(7D)), ((V)(27D)), ((V)(22D)), GetK(C_431, Add(i_441, ((V)(2D)))), NewObj(1).Put("r", ((V)(1D))).V));
return default;
}, 2, "", true));
InvokeC(o_430, "push", ref _ic[100], Call(cyl_13, V.Undef, ((V)(24D)), ((V)(36D)), ((V)(0D)), ((V)(7D)), ((V)(11D)), TIN_32, NewObj(1).Put("n", ((V)(10D))).V), Call(ball_14, V.Undef, ((V)(24D)), ((V)(45D)), ((V)(0D)), ((V)(9D)), ((V)("#8fc176"))));
return o_430;
}
fc_432 = (SEqS(k_429, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_429, "mod") ? DK_31 : (SEqS(k_429, "retro") ? GetC(P_427, "a", ref _ic[101]) : (SEqS(k_429, "candy") ? GetC(P_427, "a", ref _ic[102]) : GetC(P_427, "w", ref _ic[103])))));
H_433 = (SEqS(k_429, "mod") ? 120D : 130D);
th_434 = (SEqS(k_429, "mod") ? 3D : 8D);
InvokeC(o_430, "push", ref _ic[104], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-14D))), ((V)(86D)), ((V)(H_433)), ((V)(6D)), (SEqS(k_429, "mod") ? ((V)("#e9e5dc")) : Call(shade_23, V.Undef, fc_432, ((V)(0.8)))), NewObj(1).Put("r", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((-46D))), ((V)(0D)), ((V)(0D)), ((V)(th_434)), ((V)(H_433)), ((V)(34D)), fc_432, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(46D)), ((V)(0D)), ((V)(0D)), ((V)(th_434)), ((V)(H_433)), ((V)(34D)), fc_432, NewObj(1).Put("r", ((V)(2D))).V));
if (SEqS(k_429, "candy")) {
InvokeSpread(o_430, "push", new ArrBuilder().Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)((H_433 - 8D))), ((V)(0D)), ((V)(102D)), ((V)(26D)), ((V)(36D)), GetC(P_427, "a", ref _ic[105]), NewObj(1).Put("r", ((V)(18D))).V)).Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)((H_433 - 6D))), ((V)(18D)), ((V)(90D)), GetC(P_427, "aL", ref _ic[106]), ((V)(6D)))).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)((H_433 + 18D))), ((V)(0D)), ((V)(60D)), ((V)(14D)), ((V)(6D)))).V);
} else {
InvokeC(o_430, "push", ref _ic[107], Call(box_11, V.Undef, ((V)(0D)), ((V)((H_433 - 4D))), ((V)(0D)), ((V)(102D)), ((V)(6D)), ((V)(36D)), fc_432, NewObj(2).Put("r", ((V)(3D))).Put("bev", ((V)(1.5))).V));
}
if (SEqS(k_429, "royal")) {
InvokeC(o_430, "push", ref _ic[108], Call(box_11, V.Undef, ((V)(0D)), ((V)((H_433 + 2D))), ((V)(0D)), ((V)(102D)), ((V)(3D)), ((V)(36D)), GOLD_27, NewObj(1).Put("r", ((V)(3D))).V), Call(jewel_42, V.Undef, ((V)(0D)), ((V)((H_433 + 5D))), ((V)(0D)), ((V)(7D))), Call(jewel_42, V.Undef, ((V)((-46D))), ((V)((H_433 + 5D))), ((V)(0D)), ((V)(4D))), Call(jewel_42, V.Undef, ((V)(46D)), ((V)((H_433 + 5D))), ((V)(0D)), ((V)(4D))));
}
if (SEqS(k_429, "retro")) {
InvokeC(o_430, "push", ref _ic[109], Call(box_11, V.Undef, ((V)(0D)), ((V)((H_433 - 10D))), ((V)(17.6)), ((V)(96D)), ((V)(3D)), ((V)(1D)), CH_28));
}
InvokeC(Arr(((V)(0D)), ((V)(42D)), ((V)(84D))), "forEach", ref _ic[113], Fn((V _arrowThis458, int _argc450, V y_456, V s_457, V _a454, V _a455, V[] _rest451) => {
double x_459 = 0;
double i_460 = 0;
InvokeC(o_430, "push", ref _ic[110], Call(box_11, V.Undef, ((V)(0D)), y_456, ((V)(1D)), ((V)(86D)), ((V)((SEqS(k_429, "mod") ? 3D : 4D))), ((V)(30D)), (SEqS(k_429, "mod") ? DK_31 : fc_432), NewObj(1).Put("r", ((V)(1D))).V));
x_459 = (-38D);
i_460 = 0D;
while (true) {
double w_461 = 0;
double h_462 = 0;
w_461 = (7D + (((i_460 * 5D) + (ToNum(s_457) * 3D)) % 4D));
h_462 = (24D + ((ToNum(Add(((V)((i_460 * 7D))), s_457)) % 4D) * 3D));
if (((x_459 + w_461) > (SEqN(s_457, 1D) ? 14D : 38D))) {
break;
}
InvokeC(o_430, "push", ref _ic[111], Call(box_11, V.Undef, ((V)((x_459 + (w_461 / 2D)))), Add(y_456, ((V)(4D))), ((V)((-1D))), ((V)(w_461)), ((V)(h_462)), ((V)(22D)), GetIdx(C_431, ((i_460 + (ToNum(s_457) * 2D)) % 6D)), NewObj(1).Put("r", ((V)(1D))).V));
x_459 = (x_459 + (w_461 + 1D));
i_460++;
}
if (SEqN(s_457, 1D)) {
InvokeC(o_430, "push", ref _ic[112], (SEqS(k_429, "royal") ? Call(jewel_42, V.Undef, ((V)(28D)), Add(y_456, ((V)(4D))), ((V)(0D)), ((V)(8D))) : Call(ball_14, V.Undef, ((V)(28D)), Add(y_456, ((V)(4D))), ((V)(0D)), ((V)(8D)), (SEqS(k_429, "candy") ? GetIdx(NE_26, 1D) : ((V)("#9fc684"))))));
}
return default;
}, 2, "", true));
if (SEqS(k_429, "mod")) {
InvokeC(o_430, "push", ref _ic[114], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(86D)), ((V)(3D)), ((V)(30D)), DK_31));
}
return o_430;
return default;
}, 1, "build", true)).V;
}, 1, "shelf", true)).Put("lamp", Fn((V _arrowThis470, int _argc463, V S_469, V _a466, V _a467, V _a468, V[] _rest464) => {
return NewObj(5).Put("w", ((V)(44D))).Put("d", ((V)(44D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis477, int _argc471, V _a473, V _a474, V _a475, V _a476, V[] _rest472) => {
return NewObj(2).Put("y", ((V)((SEqS(GetC(S_469, "k", ref _ic[115]), "royal") ? 92D : 108D)))).Put("r", ((V)(80D))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis485, int _argc478, V P_484, V _a481, V _a482, V _a483, V[] _rest479) => {
V k_486 = default;
k_486 = GetC(S_469, "k", ref _ic[116]);
if (SEqS(k_486, "junk")) {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(24D)), ((V)(4D)), ((V)(24D)), ((V)("#8a8f94")), NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(1.6)), ((V)(92D)), ((V)("#8a8f94")), NewObj(1).Put("n", ((V)(6D))).V), Call(ball_14, V.Undef, ((V)(0D)), ((V)(84D)), ((V)(3D)), ((V)(5D)), ((V)("#fff1a8")), NewObj(1).Put("emit", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)(2D)), ((V)(90D)), ((V)(2D)), ((V)(18D)), ((V)(20D)), ((V)("#c9b48e")), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(20D)), ((V)(7D))))).V), Call(patch_41, V.Undef, ((V)((-8D))), ((V)(96D)), ((V)(14D)), ((V)(6D)), ((V)(8D)), ((V)("#a99a84"))));
}
if (SEqS(k_486, "retro")) {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(28D)), CH_28, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(28D)), ((V)(8D))))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(11D)), ((V)(54D)), ((V)("#ffb347")), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(26D)), ((V)(0D)), ((V)(1D))), Arr(((V)(54D)), ((V)(0D)), ((V)(0.55))))).Put("emit", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)((-3D))), ((V)(38D)), ((V)(0D)), ((V)(4.5)), GetC(P_484, "a", ref _ic[117]), NewObj(1).Put("emit", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(3D)), ((V)(54D)), ((V)(1D)), ((V)(3.5)), GetC(P_484, "a", ref _ic[118]), NewObj(1).Put("emit", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)((-1D))), ((V)(66D)), ((V)(0D)), ((V)(3D)), GetC(P_484, "a", ref _ic[119]), NewObj(1).Put("emit", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(82D)), ((V)(0D)), ((V)(6D)), ((V)(10D)), CH_28, NewObj(1).Put("top", ((V)(3D))).V));
}
if (SEqS(k_486, "mod")) {
V o_487 = default;
o_487 = Arr(Call(box_11, V.Undef, ((V)(26D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(6D)), ((V)(22D)), DK_31, NewObj(1).Put("r", ((V)(3D))).V));
{
double i_488 = 0;
i_488 = 0D;
while (true) {
if (!((i_488 <= 16D))) break;
double t_490 = 0;
t_490 = (((i_488 / 16D) * System.Math.PI) * 0.62);
InvokeC(o_487, "push", ref _ic[120], Call(ball_14, V.Undef, ((V)((26D - (44D * (1D - FdLibm.Cos(t_490)))))), ((V)(((6D + (120D * FdLibm.Sin(t_490))) - 3.4))), ((V)(0D)), ((V)(3.6)), DK_31, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(10D))).V));
i_488++;
}
}
InvokeC(o_487, "push", ref _ic[122], Call(cyl_13, V.Undef, ((V)((-16D))), ((V)(100D)), ((V)(0D)), ((V)(17D)), ((V)(14D)), GetC(P_484, "a", ref _ic[121]), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(10D))))).V), Call(ball_14, V.Undef, ((V)((-16D))), ((V)(96D)), ((V)(0D)), ((V)(5D)), ((V)("#fff1a8")), NewObj(1).Put("emit", ((V)(1D))).V));
return o_487;
}
if (SEqS(k_486, "candy")) {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(5D)), GetC(P_484, "b", ref _ic[123])), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(2.4)), ((V)(82D)), WH_30, NewObj(1).Put("n", ((V)(8D))).V), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(84D)), ((V)(0D)), ((V)(14D)), ((V)("#fffdf5")), NewObj(1).Put("emit", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(10D)), ((V)(82D)), ((V)(2D)), ((V)(16D)), ((V)("#fffdf5")), NewObj(1).Put("emit", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(0D)), ((V)(96D)), ((V)((-2D))), ((V)(16D)), ((V)("#fffdf5")), NewObj(1).Put("emit", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)((-4D))), ((V)(86D)), ((V)(12D)), ((V)(3D)), GetIdx(NE_26, 1D), NewObj(1).Put("emit", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(8D)), ((V)(92D)), ((V)(12D)), ((V)(3D)), GetIdx(NE_26, 4D), NewObj(1).Put("emit", ((V)(1D))).V));
}
if (SEqS(k_486, "royal")) {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(6D)), GOLD_27, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(6D)), ((V)(6D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(3D)), ((V)(70D)), GOLD_27, NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(70D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(72D)), ((V)(0D)), ((V)(56D)), ((V)(4D)), ((V)(5D)), GOLD_27, NewObj(1).Put("r", ((V)(2D))).V)).Spread(InvokeC(Arr(((V)((-26D))), ((V)(0D)), ((V)(26D))), "flatMap", ref _ic[124], Fn((V _arrowThis498, int _argc491, V x_497, V _a494, V _a495, V _a496, V[] _rest492) => {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, x_497, ((V)(76D)), ((V)(0D)), ((V)(3.5)), ((V)(3D)), GOLD_27, NewObj(1).Put("n", ((V)(8D))).V)).Add(Call(cyl_13, V.Undef, x_497, ((V)(79D)), ((V)(0D)), ((V)(2.4)), ((V)(14D)), CR_29, NewObj(1).Put("n", ((V)(8D))).V)).Spread(Call(flame_45, V.Undef, x_497, ((V)(93D)), ((V)(0D)), ((V)(0.9)))).V;
}, 1, "", true))).V;
}
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(4D)), GetC(P_484, "wD", ref _ic[125]))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(2.5)), ((V)(100D)), GetC(P_484, "wD", ref _ic[126]), NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(100D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(98D)), ((V)(0D)), ((V)(24D)), ((V)(30D)), GetC(P_484, "a", ref _ic[127]), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(30D)), ((V)(8D))))).V)).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D)), ((V)(6D)), ((V)(7D))), "map", ref _ic[129], Fn((V _arrowThis506, int _argc499, V i_505, V _a502, V _a503, V _a504, V[] _rest500) => {
return Call(ball_14, V.Undef, ((V)((24D * FdLibm.Cos((ToNum(i_505) * 0.785))))), ((V)(94D)), ((V)((24D * FdLibm.Sin((ToNum(i_505) * 0.785))))), ((V)(2.4)), GetC(P_484, "b", ref _ic[128]), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).V;
return default;
}, 1, "build", true)).V;
}, 1, "lamp", true)).Put("plant", Fn((V _arrowThis514, int _argc507, V S_513, V _a510, V _a511, V _a512, V[] _rest508) => {
return NewObj(4).Put("w", ((V)((SEqS(GetC(S_513, "k", ref _ic[130]), "cot") ? 70D : 50D)))).Put("d", ((V)((SEqS(GetC(S_513, "k", ref _ic[131]), "cot") ? 34D : 50D)))).Put("round", ((V)((SEqS(GetC(S_513, "k", ref _ic[132]), "cot") ? 0D : 1D)))).Put("build", Fn((V _arrowThis522, int _argc515, V P_521, V _a518, V _a519, V _a520, V[] _rest516) => {
V k_523 = default;
k_523 = GetC(S_513, "k", ref _ic[133]);
if (SEqS(k_523, "junk")) {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(20D)), TIN_32, NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(0D)), ((V)(12.5)), ((V)(2D)), ((V)("#c9cfd2")), NewObj(1).Put("n", ((V)(12D))).V), Call(ball_14, V.Undef, ((V)((-6D))), ((V)(20D)), ((V)(0D)), ((V)(7D)), ((V)("#9fc684")), NewObj(1).Put("sy", ((V)(1.5))).V), Call(ball_14, V.Undef, ((V)(6D)), ((V)(22D)), ((V)(2D)), ((V)(6D)), ((V)("#8fc176")), NewObj(1).Put("sy", ((V)(1.4))).V), Call(ball_14, V.Undef, ((V)(0D)), ((V)(28D)), ((V)((-3D))), ((V)(5D)), ((V)("#a8d48a")), NewObj(1).Put("sy", ((V)(1.4))).V));
}
if (SEqS(k_523, "cot")) {
return new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(22D)), ((V)(30D)), GetC(P_521, "w", ref _ic[134]), NewObj(2).Put("r", ((V)(3D))).Put("bev", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(60D)), ((V)(0.6)), ((V)(24D)), ((V)("#6a4020")))).Spread(InvokeC(Arr(((V)((-22D))), ((V)(0D)), ((V)(22D))), "flatMap", ref _ic[135], FnTup((V _arrowThis532, int _argc524, V x_530, V i_531, V _a528, V _a529, V[] _rest525) => {
return new Tup(Call(ball_14, V.Undef, x_530, ((V)(20D)), ((V)(0D)), ((V)(10D)), GetK(Arr(((V)("#7ab45c")), ((V)("#8fc176")), ((V)("#a8d48a"))), i_531), NewObj(1).Put("sy", ((V)(1.3))).V), Call(ball_14, V.Undef, ((V)((ToNum(x_530) - 4D))), ((V)(36D)), ((V)(4D)), ((V)(3D)), (SEqN(i_531, 1D) ? CR_29 : ((V)("#c4a0e0"))), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 2, "", true))).V;
}
if (SEqS(k_523, "retro")) {
return new ArrBuilder().Spread(Call(legs_38, V.Undef, S_513, P_521, ((V)(9D)), ((V)(9D)), ((V)(14D)), ((V)(2.5)))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(16D)), ((V)(18D)), GetC(P_521, "a", ref _ic[136]), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(0D)), ((V)(8D)), ((V)(34D)), ((V)("#6fae50")), NewObj(2).Put("n", ((V)(10D))).Put("top", ((V)(6D))).V)).Add(Call(ball_14, V.Undef, ((V)((-14D))), ((V)(44D)), ((V)(0D)), ((V)(5D)), ((V)("#6fae50")), NewObj(1).Put("sy", ((V)(2D))).V)).Add(Call(ball_14, V.Undef, ((V)(12D)), ((V)(50D)), ((V)(0D)), ((V)(5D)), ((V)("#6fae50")), NewObj(1).Put("sy", ((V)(1.8))).V)).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(66D)), ((V)(0D)), ((V)(3D)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)).V;
}
if (SEqS(k_523, "mod")) {
V o_533 = default;
o_533 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(17D)), ((V)(30D)), ((V)("#c9c9c4")), NewObj(1).Put("n", ((V)(16D))).V));
InvokeC(Arr(Arr(((V)((-8D))), ((V)(70D)), ((V)(0.2))), Arr(((V)(0D)), ((V)(84D)), ((V)((-0.3)))), Arr(((V)(8D)), ((V)(66D)), ((V)(0.6))), Arr(((V)((-2D))), ((V)(58D)), ((V)(1.2))), Arr(((V)(6D)), ((V)(76D)), ((V)(2.2)))), "forEach", ref _ic[138], Fn((V _arrowThis548, int _argc534, V _a536, V i_540, V _a538, V _a539, V[] _rest535) => {
V x_543 = default;
V h_545 = default;
V y_547 = default;
{ V _t541 = ListOf(_a536);
{ V _t542 = GetIdx(_t541, 0D);
x_543 = _t542; }
{ V _t544 = GetIdx(_t541, 1D);
h_545 = _t544; }
{ V _t546 = GetIdx(_t541, 2D);
y_547 = _t546; }
}
return InvokeC(o_533, "push", ref _ic[137], Call(box_11, V.Undef, x_543, ((V)(28D)), ((V)((((ToNum(i_540) % 2D) * 4D) - 2D))), ((V)(7D)), ((V)((ToNum(h_545) - 20D))), ((V)(3D)), ((V)((NumTruthy((ToNum(i_540) % 2D)) ? "#5a9a54" : "#6fae50"))), NewObj(2).Put("r", ((V)(3D))).Put("yaw", y_547).V));
}, 2, "", true));
return o_533;
}
if (SEqS(k_523, "candy")) {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(22D)), GetC(P_521, "b", ref _ic[139]), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(22D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(2.4)), ((V)(40D)), WH_30, NewObj(1).Put("n", ((V)(8D))).V)).Add(Call(disc_18, V.Undef, ((V)(0D)), ((V)(70D)), ((V)((-3D))), ((V)(20D)), ((V)(6D)), GetC(P_521, "a", ref _ic[140]), NewObj(1).Put("top", ((V)(2D))).V)).Add(Call(disc_18, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(3D)), ((V)(13D)), ((V)(0.6)), GetC(P_521, "w", ref _ic[141]))).Add(Call(disc_18, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(3.6)), ((V)(6D)), ((V)(0.6)), CR_29)).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(18D)), ((V)(18D)), ((V)(5D)))).V;
}
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(8D)), ((V)("#f4f1ea"))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(18D)), ((V)(30D)), ((V)("#f4f1ea")), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(16D)), ((V)(0D)), ((V)(1.1))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.9))))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(19.5)), ((V)(3D)), GOLD_27), Call(ball_14, V.Undef, ((V)((-15D))), ((V)(34D)), ((V)(6D)), ((V)(14D)), ((V)("#5a9a54")), NewObj(1).Put("sy", ((V)(0.8))).V), Call(ball_14, V.Undef, ((V)(15D)), ((V)(36D)), ((V)(4D)), ((V)(14D)), ((V)("#5a9a54")), NewObj(1).Put("sy", ((V)(0.8))).V), Call(ball_14, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(18D)), ((V)("#6fae50"))), Call(ball_14, V.Undef, ((V)((-4D))), ((V)(60D)), ((V)((-4D))), ((V)(11D)), ((V)("#8fc176"))), Call(ball_14, V.Undef, ((V)(8D)), ((V)(56D)), ((V)(8D)), ((V)(10D)), ((V)("#8fc176"))));
return default;
}, 1, "build", true)).V;
}, 1, "plant", true)).Put("rug", Fn((V _arrowThis556, int _argc549, V S_555, V _a552, V _a553, V _a554, V[] _rest550) => {
return NewObj(6).Put("w", ((V)(((SEqS(GetC(S_555, "k", ref _ic[142]), "cot") || SEqS(GetC(S_555, "k", ref _ic[143]), "candy")) ? 180D : 200D)))).Put("d", ((V)(((SEqS(GetC(S_555, "k", ref _ic[144]), "cot") || SEqS(GetC(S_555, "k", ref _ic[145]), "candy")) ? 124D : 130D)))).Put("round", ((V)(((SEqS(GetC(S_555, "k", ref _ic[146]), "cot") || SEqS(GetC(S_555, "k", ref _ic[147]), "candy")) ? 1D : 0D)))).Put("flat", ((V)(1D))).Put("noBlock", ((V)(1D))).Put("build", FnTup((V _arrowThis564, int _argc557, V P_563, V _a560, V _a561, V _a562, V[] _rest558) => {
V k_565 = default;
k_565 = GetC(S_555, "k", ref _ic[148]);
if (SEqS(k_565, "junk")) {
return Tup.Of(new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(190D)), ((V)(2D)), ((V)(120D)), GetC(P_563, "a", ref _ic[149]), NewObj(1).Put("r", ((V)(6D))).V)).Spread(InvokeC(Arr(((V)((-44D))), ((V)((-22D))), ((V)(0D)), ((V)(22D)), ((V)(44D))), "map", ref _ic[152], Fn((V _arrowThis574, int _argc566, V z_572, V i_573, V _a570, V _a571, V[] _rest567) => {
return Call(box_11, V.Undef, ((V)(0D)), ((V)(2D)), z_572, ((V)(180D)), ((V)(0.6)), ((V)(12D)), GetK(Arr(GetC(P_563, "b", ref _ic[150]), ((V)("#8fa8a0")), CR_29, ((V)("#b8714a")), GetC(P_563, "b", ref _ic[151])), i_573), NewObj(1).Put("r", ((V)(2D))).V);
}, 2, "", true))).Add(Call(patch_41, V.Undef, ((V)((-60D))), ((V)(2.6)), ((V)(0D)), ((V)(1D)), ((V)(1D)), GetC(P_563, "a", ref _ic[153]))).V);
}
if (SEqS(k_565, "cot")) {
return Tup.Of(Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(90D)), ((V)(2D)), GetC(P_563, "a", ref _ic[154]), NewObj(2).Put("rz", ((V)(62D))).Put("n", ((V)(24D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(76D)), ((V)(0.6)), CR_29, NewObj(2).Put("rz", ((V)(52D))).Put("n", ((V)(24D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(62D)), ((V)(0.6)), GetC(P_563, "b", ref _ic[155]), NewObj(2).Put("rz", ((V)(42D))).Put("n", ((V)(22D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3.2)), ((V)(0D)), ((V)(46D)), ((V)(0.6)), GetC(P_563, "a", ref _ic[156]), NewObj(2).Put("rz", ((V)(31D))).Put("n", ((V)(20D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3.8)), ((V)(0D)), ((V)(28D)), ((V)(0.6)), CR_29, NewObj(2).Put("rz", ((V)(19D))).Put("n", ((V)(16D))).V)));
}
if (SEqS(k_565, "retro")) {
V o_575 = default;
o_575 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(200D)), ((V)(2D)), ((V)(130D)), ((V)("#3d4048")), NewObj(1).Put("r", ((V)(6D))).V));
{
double i_576 = 0;
i_576 = 0D;
while (true) {
if (!((i_576 < 6D))) break;
{
double j_578 = 0;
j_578 = 0D;
while (true) {
if (!((j_578 < 4D))) break;
if ((((i_576 + j_578) % 2D) == 0D)) {
InvokeC(o_575, "push", ref _ic[157], Call(box_11, V.Undef, ((V)(((-80D) + (32D * i_576)))), ((V)(2D)), ((V)(((-45D) + (30D * j_578)))), ((V)(31D)), ((V)(0.6)), ((V)(29D)), CR_29, NewObj(1).Put("r", ((V)(1D))).V));
}
j_578++;
}
}
i_576++;
}
}
return Tup.Of(o_575);
}
if (SEqS(k_565, "mod")) {
return new Tup(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(200D)), ((V)(2D)), ((V)(130D)), GetC(P_563, "a", ref _ic[158]), NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(176D)), ((V)(0.6)), ((V)(106D)), Call(shade_23, V.Undef, GetC(P_563, "a", ref _ic[159]), ((V)(0.9))), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(30D)), ((V)(176D)), ((V)(0.6)), ((V)(8D)), GetC(P_563, "b", ref _ic[160]), NewObj(1).Put("r", ((V)(1D))).V));
}
if (SEqS(k_565, "candy")) {
return Tup.Of(new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(90D)), ((V)(3D)), GetC(P_563, "a", ref _ic[161]), NewObj(3).Put("rz", ((V)(62D))).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(3D))), Arr(((V)(3D)), ((V)(0D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(70D)), ((V)(0.6)), GetC(P_563, "b", ref _ic[162]), NewObj(2).Put("rz", ((V)(48D))).Put("n", ((V)(22D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3.6)), ((V)(0D)), ((V)(40D)), ((V)(0.6)), GetC(P_563, "w", ref _ic[163]), NewObj(2).Put("rz", ((V)(27D))).Put("n", ((V)(18D))).V)).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(130D)), ((V)(70D)), ((V)(12D)))).V);
}
return Tup.Of(Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(200D)), ((V)(2D)), ((V)(130D)), GetC(P_563, "a", ref _ic[164]), NewObj(1).Put("r", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(186D)), ((V)(0.6)), ((V)(116D)), GOLD_27, NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(176D)), ((V)(0.6)), ((V)(106D)), GetC(P_563, "a", ref _ic[165]), NewObj(1).Put("r", ((V)(3D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3.2)), ((V)(0D)), ((V)(34D)), ((V)(0.6)), GOLD_27, NewObj(2).Put("rz", ((V)(24D))).Put("n", ((V)(16D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3.8)), ((V)(0D)), ((V)(24D)), ((V)(0.6)), (SEq(GetC(P_563, "b", ref _ic[167]), GOLD_27) ? CR_29 : GetC(P_563, "b", ref _ic[166])), NewObj(2).Put("rz", ((V)(16D))).Put("n", ((V)(14D))).V)));
return default;
}, 1, "build", true)).V;
}, 1, "rug", true)).Put("mat", Fn((V _arrowThis587, int _argc580, V S_586, V _a583, V _a584, V _a585, V[] _rest581) => {
return NewObj(5).Put("w", ((V)(120D))).Put("d", ((V)(72D))).Put("flat", ((V)(1D))).Put("noBlock", ((V)(1D))).Put("build", Fn((V _arrowThis595, int _argc588, V P_594, V _a591, V _a592, V _a593, V[] _rest589) => {
return new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(120D)), ((V)(3D)), ((V)(72D)), GetC(P_594, "a", ref _ic[168]), NewObj(1).Put("r", ((V)(14D))).V)).Spread(InvokeC(Arr(((V)((-36D))), ((V)((-12D))), ((V)(12D)), ((V)(36D))), "flatMap", ref _ic[171], Fn((V _arrowThis603, int _argc596, V x_602, V _a599, V _a600, V _a601, V[] _rest597) => {
return InvokeC(Arr(((V)((-16D))), ((V)(0D)), ((V)(16D))), "map", ref _ic[170], Fn((V _arrowThis611, int _argc604, V z_610, V _a607, V _a608, V _a609, V[] _rest605) => {
return Call(cyl_13, V.Undef, x_602, ((V)(3D)), z_610, ((V)(4D)), ((V)(0.6)), Call(shade_23, V.Undef, GetC(P_594, "a", ref _ic[169]), ((V)(0.86))), NewObj(1).Put("n", ((V)(8D))).V);
}, 1, "", true));
}, 1, "", true))).V;
}, 1, "build", true)).V;
}, 1, "mat", true)).Put("pouf", Fn((V _arrowThis619, int _argc612, V S_618, V _a615, V _a616, V _a617, V[] _rest613) => {
return NewObj(6).Put("w", ((V)((SEqS(GetC(S_618, "k", ref _ic[172]), "junk") ? 96D : 70D)))).Put("d", ((V)((SEqS(GetC(S_618, "k", ref _ic[173]), "junk") ? 86D : 70D)))).Put("round", ((V)(1D))).Put("act", ((V)((SEqS(GetC(S_618, "k", ref _ic[174]), "junk") ? "nap" : "sit")))).Put("seats", Arr(NewObj(4).Put("x", ((V)(0D))).Put("z", ((V)((SEqS(GetC(S_618, "k", ref _ic[175]), "junk") ? 10D : 0D)))).Put("h", ((V)((SEqS(GetC(S_618, "k", ref _ic[176]), "junk") ? 34D : 36D)))).Put("k", ((V)((SEqS(GetC(S_618, "k", ref _ic[177]), "junk") ? "nap" : "sit")))).V)).Put("build", Fn((V _arrowThis627, int _argc620, V P_626, V _a623, V _a624, V _a625, V[] _rest621) => {
return (SEqS(GetC(S_618, "k", ref _ic[181]), "junk") ? Arr(Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-14D))), ((V)(32D)), ((V)("#c4a882")), NewObj(5).Put("sx", ((V)(1.3))).Put("sy", ((V)(1.15))).Put("sz", ((V)(0.95))).Put("k", ((V)(8D))).Put("n", ((V)(20D))).V), Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(36D)), ((V)("#c4a882")), NewObj(5).Put("sx", ((V)(1.28))).Put("sy", ((V)(0.55))).Put("sz", ((V)(0.92))).Put("k", ((V)(8D))).Put("n", ((V)(20D))).V), Call(patch_41, V.Undef, ((V)((-18D))), ((V)(22D)), ((V)(42D)), ((V)(16D)), ((V)(12D)), GetC(P_626, "b", ref _ic[178])), Call(ball_14, V.Undef, ((V)(26D)), ((V)(64D)), ((V)((-18D))), ((V)(6D)), ((V)("#b39a6c")), NewObj(1).Put("sy", ((V)(1.4))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(43D)), ((V)(30D)), ((V)(6D)), ((V)(1D)), ((V)("#a88a66")), NewObj(1).Put("r", ((V)(2D))).V)) : new ArrBuilder().Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(32D)), GetC(P_626, "a", ref _ic[179]), NewObj(4).Put("sy", ((V)(0.62))).Put("k", ((V)(7D))).Put("n", ((V)(20D))).Put("shine", ((V)(1D))).V)).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D)), ((V)(6D)), ((V)(7D))), "map", ref _ic[180], Fn((V _arrowThis635, int _argc628, V i_634, V _a631, V _a632, V _a633, V[] _rest629) => {
return Call(ball_14, V.Undef, ((V)((22D * FdLibm.Cos((ToNum(i_634) * 0.8))))), ((V)((30D + ((ToNum(i_634) % 2D) * 3D)))), ((V)((22D * FdLibm.Sin((ToNum(i_634) * 0.8))))), ((V)(2.4)), WH_30, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).V);
}, 1, "build", true)).V;
}, 1, "pouf", true)).Put("bowl", Fn((V _arrowThis643, int _argc636, V S_642, V _a639, V _a640, V _a641, V[] _rest637) => {
return NewObj(7).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)(1D))).Put("noBlock", ((V)(1D))).Put("act", ((V)("feed"))).Put("use", NewObj(2).Put("x", ((V)(42D))).Put("z", ((V)(6D))).V).Put("build", Fn((V _arrowThis651, int _argc644, V P_650, V _a647, V _a648, V _a649, V[] _rest645) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(18D)), ((V)(12D)), (SEqS(GetC(S_642, "k", ref _ic[183]), "junk") ? TIN_32 : GetC(P_650, "a", ref _ic[182])), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(6D))), Arr(((V)(10D)), ((V)(0D))), Arr(((V)(12D)), ((V)(0D))))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(15D)), ((V)(0.8)), ((V)("#c98a52"))), Call(ball_14, V.Undef, ((V)((-5D))), ((V)(12D)), ((V)((-2D))), ((V)(2.8)), ((V)("#a86b36")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(ball_14, V.Undef, ((V)(4D)), ((V)(12D)), ((V)(3D)), ((V)(2.8)), ((V)("#e2ad74")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(ball_14, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-5D))), ((V)(2.6)), ((V)("#c98a52")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), (SEqS(GetC(S_642, "k", ref _ic[185]), "junk") ? Call(patch_41, V.Undef, ((V)((-10D))), ((V)(3D)), ((V)(17D)), ((V)(6D)), ((V)(5D)), ((V)("#8a8f94"))) : Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.2)), GetC(P_650, "a", ref _ic[184]))));
}, 1, "build", true)).V;
}, 1, "bowl", true)).Put("fridge", Fn((V _arrowThis659, int _argc652, V S_658, V _a655, V _a656, V _a657, V[] _rest653) => {
V k_660 = default;
double H_661 = 0;
double Wd_662 = 0;
k_660 = GetC(S_658, "k", ref _ic[186]);
H_661 = (SEqS(k_660, "junk") ? 110D : (SEqS(k_660, "mod") ? 146D : 136D));
Wd_662 = (SEqS(k_660, "mod") ? 84D : 70D);
return NewObj(5).Put("w", ((V)(Wd_662))).Put("d", ((V)(60D))).Put("act", ((V)("snack"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(62D))).V).Put("build", Fn((V _arrowThis671, int _argc663, V P_669, V v_670, V _a667, V _a668, V[] _rest664) => {
V op_672 = default;
double t_673 = 0;
V o_674 = default;
V body_675 = default;
op_672 = (SEqS(v_670, "open") ? V.True : V.False);
t_673 = ((100D * System.Math.PI) / 180D);
o_674 = Arr();
body_675 = (SEqS(k_660, "junk") ? OLD2_34 : (SEqS(k_660, "royal") ? ((V)("#f4f1ea")) : GetC(P_669, "a", ref _ic[187])));
if ((SEqS(k_660, "mod") || SEqS(k_660, "junk"))) {
InvokeC(o_674, "push", ref _ic[188], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Wd_662)), ((V)(4D)), ((V)(56D)), DK_31, NewObj(1).Put("r", ((V)(3D))).V));
} else {
InvokeSpread(o_674, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_658, P_669, ((V)(26D)), ((V)(22D)), ((V)(4D)), ((V)(3D)))).V);
}
InvokeC(o_674, "push", ref _ic[189], ((SEqS(k_660, "retro") || SEqS(k_660, "candy")) ? Call(slab_15, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(Wd_662)), ((V)(H_661)), ((V)(60D)), body_675, NewObj(2).Put("r", ((V)(28D))).Put("rb", ((V)(6D))).V) : Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(Wd_662)), ((V)(H_661)), ((V)(60D)), body_675, NewObj(2).Put("r", ((V)((SEqS(k_660, "mod") ? 4D : 12D)))).Put("bev", ((V)(4D))).V)));
if (SEqS(k_660, "junk")) {
Invoke(o_674, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(30.4)), ((V)(64D)), ((V)(2D)), ((V)(0.8)), ((V)("#7d6248"))), Call(box_11, V.Undef, ((V)(22D)), ((V)(74D)), ((V)(31D)), ((V)(8D)), ((V)(10D)), ((V)(3D)), GOLD_27, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(22D)), ((V)(36D)), ((V)(31D)), ((V)(8D)), ((V)(10D)), ((V)(3D)), GOLD_27, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)((-31D))), ((V)(90D)), ((V)(31D)), ((V)(4D)), ((V)(8D)), ((V)(3D)), ((V)("#8a8f94"))), Call(box_11, V.Undef, ((V)((-31D))), ((V)(20D)), ((V)(31D)), ((V)(4D)), ((V)(8D)), ((V)(3D)), ((V)("#8a8f94"))), Call(patch_41, V.Undef, ((V)((-14D))), ((V)(80D)), ((V)(30.6)), ((V)(14D)), ((V)(10D)), ((V)("#c9a85a"))));
} else {
if (SEqS(k_660, "mod")) {
InvokeC(o_674, "push", ref _ic[190], Call(box_11, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(30.4)), ((V)(1.4)), ((V)((H_661 - 8D))), ((V)(0.8)), Call(shade_23, V.Undef, body_675, ((V)(0.8)))), Call(box_11, V.Undef, ((V)((-5D))), ((V)(70D)), ((V)(31D)), ((V)(3D)), ((V)(40D)), ((V)(3D)), CH_28, NewObj(1).Put("r", ((V)(1.5))).V), Call(box_11, V.Undef, ((V)(5D)), ((V)(70D)), ((V)(31D)), ((V)(3D)), ((V)(40D)), ((V)(3D)), CH_28, NewObj(1).Put("r", ((V)(1.5))).V), Call(box_11, V.Undef, ((V)((-22D))), ((V)(92D)), ((V)(30.6)), ((V)(18D)), ((V)(26D)), ((V)(0.8)), ((V)("#5a6270")), NewObj(1).Put("r", ((V)(3D))).V));
} else {
InvokeC(o_674, "push", ref _ic[191], Call(box_11, V.Undef, ((V)(0D)), ((V)(93D)), ((V)(30.2)), ((V)((Wd_662 - 4D))), ((V)(2D)), ((V)(0.8)), Call(shade_23, V.Undef, body_675, ((V)(0.85))), NewObj(1).Put("r", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(24D)), ((V)(102D)), ((V)(31D)), ((V)(5D)), ((V)(24D)), ((V)(3D)), (SEqS(k_660, "royal") ? GOLD_27 : (SEqS(k_660, "retro") ? CH_28 : ((V)("#fbf7ee")))), NewObj(1).Put("r", ((V)(2D))).V));
if (!(Truthy(op_672))) {
InvokeC(o_674, "push", ref _ic[192], Call(box_11, V.Undef, ((V)(24D)), ((V)(44D)), ((V)(31D)), ((V)(5D)), ((V)(40D)), ((V)(3D)), (SEqS(k_660, "royal") ? GOLD_27 : (SEqS(k_660, "retro") ? CH_28 : ((V)("#fbf7ee")))), NewObj(1).Put("r", ((V)(2D))).V));
}
}
}
if (SEqS(k_660, "retro")) {
InvokeC(o_674, "push", ref _ic[193], Call(box_11, V.Undef, ((V)(0D)), ((V)(130D)), ((V)(30.6)), ((V)(40D)), ((V)(5D)), ((V)(0.8)), CH_28, NewObj(1).Put("r", ((V)(2D))).V));
}
if (SEqS(k_660, "candy")) {
InvokeSpread(o_674, "push", new ArrBuilder().Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)((H_661 + 4D))), ((V)(26D)), ((V)(66D)), GetC(P_669, "b", ref _ic[194]), ((V)(6D)))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)((H_661 + 2D))), ((V)(0D)), ((V)(9D)), ((V)("#e2554a")))).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(H_661)), ((V)(0D)), ((V)(40D)), ((V)(30D)), ((V)(6D)))).V);
}
if (SEqS(k_660, "royal")) {
InvokeC(o_674, "push", ref _ic[195], Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)((Wd_662 + 2D))), ((V)(6D)), ((V)(62D)), GOLD_27, NewObj(1).Put("r", ((V)(12D))).V), Call(jewel_42, V.Undef, ((V)(0D)), ((V)((H_661 + 4D))), ((V)(0D)), ((V)(7D))), Call(disc_18, V.Undef, ((V)((-14D))), ((V)(112D)), ((V)(30D)), ((V)(7D)), ((V)(1D)), GOLD_27));
}
if (SEqS(k_660, "cot")) {
InvokeC(o_674, "push", ref _ic[196], Call(box_11, V.Undef, ((V)((-14D))), ((V)(50D)), ((V)(30.4)), ((V)(14D)), ((V)(10D)), ((V)(1D)), CR_29, NewObj(1).Put("r", ((V)(2D))).V), Call(ball_14, V.Undef, ((V)((-18D))), ((V)(70D)), ((V)(30D)), ((V)(4D)), ((V)("#e3946a")), NewObj(1).Put("sz", ((V)(0.4))).V));
}
if (Truthy(op_672)) {
Invoke(o_674, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(30.6)), ((V)((Wd_662 - 12D))), ((V)(78D)), ((V)(1D)), ((V)("#fff8e2")), NewObj(2).Put("r", ((V)(4D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(31.4)), ((V)((Wd_662 - 14D))), ((V)(2D)), ((V)(1D)), ((V)("#e6d6b4"))), Call(box_11, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(31.4)), ((V)((Wd_662 - 14D))), ((V)(2D)), ((V)(1D)), ((V)("#e6d6b4"))), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(12D)), ((V)(32D)), ((V)(6D)), ((V)("#e85a3a"))), Call(ball_14, V.Undef, ((V)(10D)), ((V)(12D)), ((V)(32D)), ((V)(7D)), ((V)("#ffb347"))), Call(box_11, V.Undef, ((V)(14D)), ((V)(38D)), ((V)(32D)), ((V)(14D)), ((V)(14D)), ((V)(2D)), CR_29, NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(38D)), ((V)(32D)), ((V)(5D)), ((V)(14D)), ((V)("#84b6c9")), NewObj(1).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)((((-Wd_662) / 2D) + (33D * FdLibm.Cos(t_673))))), ((V)(8D)), ((V)((30D + (33D * FdLibm.Sin(t_673))))), ((V)((Wd_662 - 4D))), ((V)(84D)), ((V)(6D)), body_675, NewObj(2).Put("r", ((V)(10D))).Put("yaw", ((V)(t_673))).V));
}
return o_674;
return default;
}, 2, "build", true)).V;
return default;
}, 1, "fridge", true)).Put("stove", Fn((V _arrowThis683, int _argc676, V S_682, V _a679, V _a680, V _a681, V[] _rest677) => {
return NewObj(5).Put("w", ((V)(82D))).Put("d", ((V)(62D))).Put("act", ((V)("cook"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(60D))).V).Put("build", Fn((V _arrowThis692, int _argc684, V P_690, V v_691, V _a688, V _a689, V[] _rest685) => {
V k_693 = default;
V on_694 = default;
V o_695 = default;
V body_696 = default;
V top_697 = default;
k_693 = GetC(S_682, "k", ref _ic[197]);
on_694 = (SEqS(v_691, "on") ? V.True : V.False);
o_695 = Arr();
body_696 = (SEqS(k_693, "junk") ? ((V)("#5a5450")) : (SEqS(k_693, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_693, "mod") ? ((V)("#e9e5dc")) : (SEqS(k_693, "cot") ? ((V)("#f4ead8")) : GetC(P_690, "a", ref _ic[198])))));
top_697 = ((V)((SEqS(k_693, "mod") ? "#2b2b33" : "#4a3a30")));
InvokeC(o_695, "push", ref _ic[199], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(64D)), ((V)(60D)), body_696, NewObj(2).Put("r", ((V)((SEqS(k_693, "mod") ? 3D : 8D)))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(64D)), ((V)(0D)), ((V)(82D)), ((V)(4D)), ((V)(62D)), top_697, NewObj(1).Put("r", ((V)(4D))).V));
if (SEqS(k_693, "junk")) {
InvokeC(o_695, "push", ref _ic[200], Call(cyl_13, V.Undef, ((V)((-26D))), ((V)(68D)), ((V)((-22D))), ((V)(6D)), ((V)(70D)), ((V)("#6a625c")), NewObj(1).Put("n", ((V)(10D))).V), Call(patch_41, V.Undef, ((V)(24D)), ((V)(40D)), ((V)(30.4)), ((V)(12D)), ((V)(9D)), ((V)("#b8714a"))), Call(patch_41, V.Undef, ((V)((-20D))), ((V)(14D)), ((V)(30.4)), ((V)(10D)), ((V)(8D)), ((V)("#b8714a"))));
} else {
if (SEqS(k_693, "candy")) {
InvokeSpread(o_695, "push", new ArrBuilder().Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(68D)), ((V)((-27D))), ((V)(82D)), ((V)(30D)), ((V)(8D)), GetC(P_690, "b", ref _ic[201]), NewObj(2).Put("r", ((V)(14D))).Put("soft", ((V)(1D))).V)).Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(98D)), ((V)((-23D))), ((V)(70D)), GetC(P_690, "bL", ref _ic[202]), ((V)(5D)))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(96D)), ((V)((-27D))), ((V)(7D)), ((V)("#e2554a")))).V);
} else {
InvokeC(o_695, "push", ref _ic[203], Call(slab_15, V.Undef, ((V)(0D)), ((V)(68D)), ((V)((-27D))), ((V)(80D)), ((V)((SEqS(k_693, "mod") ? 8D : 22D))), ((V)(6D)), (SEqS(k_693, "royal") ? GOLD_27 : body_696), NewObj(1).Put("r", ((V)(6D))).V));
}
}
InvokeC(Arr(((V)((-20D))), ((V)(20D))), "forEach", ref _ic[205], Fn((V _arrowThis705, int _argc698, V x_704, V _a701, V _a702, V _a703, V[] _rest699) => {
return InvokeC(o_695, "push", ref _ic[204], Call(cyl_13, V.Undef, x_704, ((V)(68D)), ((V)(6D)), ((V)(11D)), ((V)(1D)), ((V)((SEqS(k_693, "mod") ? "#3d3d48" : "#2b211b")))));
}, 1, "", true));
if (Truthy(on_694)) {
InvokeC(Arr(((V)((-20D))), ((V)(20D))), "forEach", ref _ic[207], Fn((V _arrowThis713, int _argc706, V x_712, V _a709, V _a710, V _a711, V[] _rest707) => {
return InvokeC(o_695, "push", ref _ic[206], Call(cyl_13, V.Undef, x_712, ((V)(69D)), ((V)(6D)), ((V)(9.5)), ((V)(0.5)), ((V)("#ff8a3a")), NewObj(1).Put("emit", ((V)(1D))).V));
}, 1, "", true));
}
InvokeC(o_695, "push", ref _ic[213], Call(cyl_13, V.Undef, ((V)((-20D))), ((V)(69.5)), ((V)(6D)), ((V)(13D)), ((V)(18D)), (SEqS(k_693, "junk") ? TIN_32 : ((SEq(GetC(P_690, "b", ref _ic[210]), CR_29) || SEqS(GetC(P_690, "b", ref _ic[211]), "#fffaf1")) ? GetC(P_690, "a", ref _ic[208]) : GetC(P_690, "b", ref _ic[209])))), Call(cyl_13, V.Undef, ((V)((-20D))), ((V)(87.5)), ((V)(6D)), ((V)(13D)), ((V)(3D)), Call(shade_23, V.Undef, (SEqS(k_693, "junk") ? TIN_32 : GetC(P_690, "b", ref _ic[212])), ((V)(0.86))), NewObj(1).Put("top", ((V)(5D))).V), Call(cyl_13, V.Undef, ((V)(20D)), ((V)(69.5)), ((V)(6D)), ((V)(12D)), ((V)(4D)), ((V)("#3b3b3b"))), Call(box_11, V.Undef, ((V)(37D)), ((V)(70D)), ((V)(6D)), ((V)(16D)), ((V)(3D)), ((V)(4D)), ((V)("#3b3b3b")), NewObj(1).Put("r", ((V)(1.5))).V));
InvokeC(o_695, "push", ref _ic[214], Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(30.5)), ((V)(64D)), ((V)(40D)), ((V)(1.2)), ((V)((SEqS(k_693, "mod") ? "#2b2b33" : "#3b2e28"))), NewObj(1).Put("r", ((V)(5D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(31.4)), ((V)(48D)), ((V)(26D)), ((V)(0.8)), ((V)((Truthy(on_694) ? "#ffb347" : "#5a4a40"))), NewObj(2).Put("r", ((V)(4D))).Put("emit", ((V)((Truthy(on_694) ? 1D : 0D)))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(30.5)), ((V)(58D)), ((V)(3D)), ((V)(1.2)), (SEqS(k_693, "royal") ? GOLD_27 : (SEqS(k_693, "retro") ? CH_28 : ((V)("#cbbca2")))), NewObj(1).Put("r", ((V)(1.5))).V));
InvokeC(Arr(((V)((-24D))), ((V)((-8D))), ((V)(8D)), ((V)(24D))), "forEach", ref _ic[216], Fn((V _arrowThis721, int _argc714, V x_720, V _a717, V _a718, V _a719, V[] _rest715) => {
return InvokeC(o_695, "push", ref _ic[215], Call(knob_43, V.Undef, S_682, x_720, ((V)(58D)), ((V)(30.6)), ((V)(2.6))));
}, 1, "", true));
if (SEqS(k_693, "retro")) {
InvokeC(o_695, "push", ref _ic[217], Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(30.6)), ((V)(76D)), ((V)(3D)), ((V)(0.8)), CH_28, NewObj(1).Put("r", ((V)(1D))).V));
}
if (SEqS(k_693, "royal")) {
InvokeC(o_695, "push", ref _ic[218], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(82D)), ((V)(5D)), ((V)(62D)), GOLD_27, NewObj(1).Put("r", ((V)(8D))).V), Call(jewel_42, V.Undef, ((V)(0D)), ((V)(90D)), ((V)((-27D))), ((V)(6D))));
}
return o_695;
return default;
}, 2, "build", true)).V;
}, 1, "stove", true)).Put("counter", Fn((V _arrowThis729, int _argc722, V S_728, V _a725, V _a726, V _a727, V[] _rest723) => {
return NewObj(5).Put("w", ((V)(124D))).Put("d", ((V)(54D))).Put("act", (Truthy(GetC(S_728, "sink", ref _ic[219])) ? ((V)("wash")) : V.Undef)).Put("use", (Truthy(GetC(S_728, "sink", ref _ic[220])) ? NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(54D))).V : V.Undef)).Put("build", Fn((V _arrowThis737, int _argc730, V P_736, V _a733, V _a734, V _a735, V[] _rest731) => {
V k_738 = default;
V o_739 = default;
V body_740 = default;
V top_741 = default;
k_738 = GetC(S_728, "k", ref _ic[221]);
o_739 = Arr();
body_740 = (SEqS(k_738, "junk") ? GetC(P_736, "a", ref _ic[222]) : (SEqS(k_738, "royal") ? ((V)("#f4f1ea")) : GetC(P_736, "a", ref _ic[223])));
top_741 = (SEqS(k_738, "junk") ? ((V)("#b89a74")) : (SEqS(k_738, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_738, "mod") ? ((V)("#3d4048")) : (SEqS(k_738, "retro") ? GetC(P_736, "b", ref _ic[224]) : (SEqS(k_738, "candy") ? GetC(P_736, "b", ref _ic[225]) : ((V)("#f4ead8")))))));
if (SEqS(k_738, "mod")) {
InvokeC(o_739, "push", ref _ic[226], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(116D)), ((V)(6D)), ((V)(46D)), DK_31, NewObj(1).Put("r", ((V)(2D))).V));
}
InvokeC(o_739, "push", ref _ic[227], Call(box_11, V.Undef, ((V)(0D)), ((V)((SEqS(k_738, "mod") ? 6D : 0D))), ((V)(0D)), ((V)(120D)), ((V)((SEqS(k_738, "mod") ? 42D : 48D))), ((V)(50D)), body_740, NewObj(1).Put("r", ((V)((SEqS(k_738, "mod") ? 3D : (SEqS(k_738, "candy") ? 12D : 4D))))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(124D)), ((V)(6D)), ((V)(54D)), top_741, NewObj(2).Put("r", ((V)(4D))).Put("bev", ((V)(1.5))).V));
if (SEqS(k_738, "junk")) {
InvokeC(o_739, "push", ref _ic[231], Call(box_11, V.Undef, ((V)((-30D))), ((V)(6D)), ((V)(25D)), ((V)(52D)), ((V)(36D)), ((V)(1.2)), GetC(P_736, "aL", ref _ic[228]), NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(32D)), ((V)(6D)), ((V)(34D)), ((V)(50D)), ((V)(36D)), ((V)(2D)), GetC(P_736, "aL", ref _ic[229]), NewObj(2).Put("r", ((V)(4D))).Put("yaw", ((V)((-0.5)))).V), Call(patch_41, V.Undef, ((V)((-36D))), ((V)(30D)), ((V)(25.8)), ((V)(12D)), ((V)(8D)), GetC(P_736, "b", ref _ic[230])), Call(cyl_13, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(34D)), ((V)(8D)), ((V)(12D)), TIN_32, NewObj(1).Put("n", ((V)(10D))).V));
} else {
if (SEqS(k_738, "mod")) {
InvokeC(o_739, "push", ref _ic[232], Call(box_11, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(25.2)), ((V)(1D)), ((V)(20D)), ((V)(0.8)), Call(shade_23, V.Undef, body_740, ((V)(0.8)))), Call(box_11, V.Undef, ((V)((-30D))), ((V)(44D)), ((V)(25.6)), ((V)(30D)), ((V)(2D)), ((V)(1.4)), CH_28), Call(box_11, V.Undef, ((V)(30D)), ((V)(44D)), ((V)(25.6)), ((V)(30D)), ((V)(2D)), ((V)(1.4)), CH_28));
} else {
InvokeC(o_739, "push", ref _ic[235], Call(box_11, V.Undef, ((V)((-30D))), ((V)(6D)), ((V)(25D)), ((V)(52D)), ((V)(36D)), ((V)(1.2)), GetC(P_736, "aL", ref _ic[233]), NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(30D)), ((V)(6D)), ((V)(25D)), ((V)(52D)), ((V)(36D)), ((V)(1.2)), GetC(P_736, "aL", ref _ic[234]), NewObj(1).Put("r", ((V)(4D))).V));
InvokeC(o_739, "push", ref _ic[236], Call(knob_43, V.Undef, S_728, ((V)((-6D))), ((V)(28D)), ((V)(26D))), Call(knob_43, V.Undef, S_728, ((V)(6D)), ((V)(28D)), ((V)(26D))));
}
}
if (SEqS(k_738, "retro")) {
InvokeC(o_739, "push", ref _ic[237], Call(box_11, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(27.2)), ((V)(124D)), ((V)(2.4)), ((V)(0.8)), CH_28));
}
if (SEqS(k_738, "candy")) {
InvokeSpread(o_739, "push", new ArrBuilder().Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(27D)), ((V)(110D)), GetC(P_736, "bL", ref _ic[238]), ((V)(7D)))).V);
}
if (SEqS(k_738, "royal")) {
InvokeC(o_739, "push", ref _ic[239], Call(box_11, V.Undef, ((V)(0D)), ((V)(47D)), ((V)(0D)), ((V)(125D)), ((V)(2D)), ((V)(55D)), GOLD_27, NewObj(1).Put("r", ((V)(4D))).V));
}
if (Truthy(GetC(S_728, "sink", ref _ic[240]))) {
InvokeC(o_739, "push", ref _ic[241], Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(54D)), ((V)(0D)), ((V)(22D)), ((V)(0.8)), ((V)("#9aa8ae")), NewObj(2).Put("rz", ((V)(16D))).Put("n", ((V)(14D))).V), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(54D)), ((V)((-20D))), ((V)(3D)), ((V)(14D)), (SEqS(k_738, "royal") ? GOLD_27 : CH_28), NewObj(1).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)((-14D))), ((V)(66D)), ((V)((-14D))), ((V)(4D)), ((V)(3D)), ((V)(12D)), (SEqS(k_738, "royal") ? GOLD_27 : CH_28), NewObj(1).Put("r", ((V)(1.5))).V), (SEqS(k_738, "junk") ? Call(cyl_13, V.Undef, ((V)(30D)), ((V)(54D)), ((V)(0D)), ((V)(12D)), ((V)(14D)), TIN_32, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))))).V) : Call(cyl_13, V.Undef, ((V)(32D)), ((V)(54D)), ((V)(2D)), ((V)(7D)), ((V)(10D)), CR_29, NewObj(1).Put("n", ((V)(10D))).V)));
} else {
Invoke(o_739, "push", Call(cyl_13, V.Undef, ((V)((-28D))), ((V)(54D)), ((V)(0D)), ((V)(14D)), ((V)(7D)), CR_29, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(6D))), Arr(((V)(7D)), ((V)(0D))))).V), Call(ball_14, V.Undef, ((V)((-32D))), ((V)(59D)), ((V)(0D)), ((V)(5D)), ((V)("#ffb347"))), Call(ball_14, V.Undef, ((V)((-24D))), ((V)(59D)), ((V)(3D)), ((V)(5D)), ((V)("#e85a3a"))), Call(cyl_13, V.Undef, ((V)(30D)), ((V)(54D)), ((V)((-8D))), ((V)(6D)), ((V)(14D)), CR_29, NewObj(1).Put("n", ((V)(10D))).V), Call(cyl_13, V.Undef, ((V)(30D)), ((V)(68D)), ((V)((-8D))), ((V)(6D)), ((V)(3D)), (SEqS(k_738, "junk") ? TIN_32 : (SEq(GetC(P_736, "b", ref _ic[244]), CR_29) ? GetC(P_736, "a", ref _ic[242]) : GetC(P_736, "b", ref _ic[243]))), NewObj(1).Put("n", ((V)(10D))).V));
}
return o_739;
return default;
}, 1, "build", true)).V;
}, 1, "counter", true)).Put("hutch", Fn((V _arrowThis749, int _argc742, V S_748, V _a745, V _a746, V _a747, V[] _rest743) => {
return NewObj(3).Put("w", ((V)(104D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis757, int _argc750, V P_756, V _a753, V _a754, V _a755, V[] _rest751) => {
V k_758 = default;
V c_759 = default;
V o_760 = default;
k_758 = GetC(S_748, "k", ref _ic[245]);
c_759 = (SEqS(k_758, "junk") ? ((V)("#8fa8a0")) : GetC(P_756, "w", ref _ic[246]));
o_760 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(104D)), ((V)(54D)), ((V)(46D)), c_759, NewObj(2).Put("r", ((V)(4D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(0D)), ((V)(108D)), ((V)(4D)), ((V)(48D)), Call(shade_23, V.Undef, c_759, ((V)(0.9))), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(58D)), ((V)((-16D))), ((V)(96D)), ((V)(74D)), ((V)(6D)), Call(shade_23, V.Undef, c_759, ((V)(0.85)))), Call(box_11, V.Undef, ((V)((-46D))), ((V)(58D)), ((V)((-8D))), ((V)(6D)), ((V)(74D)), ((V)(22D)), c_759), Call(box_11, V.Undef, ((V)(46D)), ((V)(58D)), ((V)((-8D))), ((V)(6D)), ((V)(74D)), ((V)(22D)), c_759), Call(box_11, V.Undef, ((V)(0D)), ((V)(130D)), ((V)((-8D))), ((V)(104D)), ((V)(8D)), ((V)(26D)), c_759, NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(92D)), ((V)((-6D))), ((V)(92D)), ((V)(3D)), ((V)(18D)), c_759));
InvokeC(o_760, "push", ref _ic[247], Call(box_11, V.Undef, ((V)((-25D))), ((V)(6D)), ((V)(23.2)), ((V)(46D)), ((V)(42D)), ((V)(1.2)), Call(mix_22, V.Undef, c_759, ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(25D)), ((V)(6D)), ((V)(23.2)), ((V)(46D)), ((V)(42D)), ((V)(1.2)), Call(mix_22, V.Undef, c_759, ((V)("#ffffff")), ((V)(0.25))), NewObj(1).Put("r", ((V)(4D))).V), Call(knob_43, V.Undef, S_748, ((V)((-5D))), ((V)(28D)), ((V)(24D))), Call(knob_43, V.Undef, S_748, ((V)(5D)), ((V)(28D)), ((V)(24D))));
InvokeC(Arr(((V)((-30D))), ((V)((-10D))), ((V)(10D)), ((V)(30D))), "forEach", ref _ic[251], Fn((V _arrowThis769, int _argc761, V x_767, V i_768, V _a765, V _a766, V[] _rest762) => {
return InvokeC(o_760, "push", ref _ic[250], Call(disc_18, V.Undef, x_767, ((V)(74D)), ((V)((-12D))), ((V)(8D)), ((V)(1.2)), (NumTruthy((ToNum(i_768) % 2D)) ? GetC(P_756, "b", ref _ic[248]) : CR_29), NewObj(1).Put("top", ((V)(1D))).V), Call(disc_18, V.Undef, x_767, ((V)(108D)), ((V)((-12D))), ((V)(7D)), ((V)(1.2)), (NumTruthy((ToNum(i_768) % 2D)) ? CR_29 : GetC(P_756, "b", ref _ic[249])), NewObj(1).Put("top", ((V)(1D))).V));
}, 2, "", true));
if (SEqS(k_758, "junk")) {
InvokeC(o_760, "push", ref _ic[252], Call(patch_41, V.Undef, ((V)(30D)), ((V)(30D)), ((V)(24D)), ((V)(10D)), ((V)(8D)), ((V)("#c9a85a"))), Call(box_11, V.Undef, ((V)((-25D))), ((V)(6D)), ((V)(24.4)), ((V)(2D)), ((V)(42D)), ((V)(0.6)), ((V)("#7d6248"))));
}
return o_760;
return default;
}, 1, "build", true)).V;
}, 1, "hutch", true)).Put("table", Fn((V _arrowThis777, int _argc770, V S_776, V _a773, V _a774, V _a775, V[] _rest771) => {
V k_778 = default;
V round_779 = default;
double W_780 = 0;
double D_781 = 0;
k_778 = GetC(S_776, "k", ref _ic[253]);
round_779 = ((SEqS(k_778, "retro") || SEqS(k_778, "candy")) ? V.True : V.False);
W_780 = (SEqS(k_778, "royal") ? 160D : 120D);
D_781 = (Truthy(round_779) ? 100D : 76D);
return NewObj(4).Put("w", ((V)(W_780))).Put("d", ((V)(D_781))).Put("round", ((V)((Truthy(round_779) ? 1D : 0D)))).Put("build", Fn((V _arrowThis789, int _argc782, V P_788, V _a785, V _a786, V _a787, V[] _rest783) => {
V o_790 = default;
double h_791 = 0;
o_790 = Arr();
h_791 = 48D;
if (Truthy(round_779)) {
InvokeC(o_790, "push", ref _ic[256], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(4D)), (SEqS(k_778, "retro") ? CH_28 : GetC(P_788, "b", ref _ic[254]))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(6D)), ((V)((h_791 - 4D))), (SEqS(k_778, "retro") ? CH_28 : GetC(P_788, "b", ref _ic[255])), NewObj(1).Put("n", ((V)(10D))).V));
InvokeC(o_790, "push", ref _ic[258], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(h_791)), ((V)(0D)), ((V)(52D)), ((V)(7D)), (SEqS(k_778, "candy") ? ((V)("#d49a60")) : GetC(P_788, "a", ref _ic[257])), NewObj(3).Put("rz", ((V)(46D))).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(2D))), Arr(((V)(4D)), ((V)(0D))), Arr(((V)(7D)), ((V)(2D))))).V));
if (SEqS(k_778, "retro")) {
Invoke(o_790, "push", Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_791 + 6.5))), ((V)(0D)), ((V)(51D)), ((V)(0.6)), GetC(P_788, "b", ref _ic[259]), NewObj(2).Put("rz", ((V)(45D))).Put("n", ((V)(20D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_791 - 0.5))), ((V)(0D)), ((V)(53D)), ((V)(2.4)), CH_28, NewObj(2).Put("rz", ((V)(47D))).Put("n", ((V)(20D))).V), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)((h_791 + 7D))), ((V)(0D)), ((V)(5D)), ((V)(12D)), CR_29, NewObj(1).Put("n", ((V)(10D))).V), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)((h_791 + 19D))), ((V)(0D)), ((V)(1.4)), ((V)(8D)), ((V)("#e2554a")), NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_13, V.Undef, ((V)(14D)), ((V)((h_791 + 7D))), ((V)(6D)), ((V)(10D)), ((V)(2D)), CR_29, NewObj(1).Put("n", ((V)(12D))).V), Call(ball_14, V.Undef, ((V)(14D)), ((V)((h_791 + 9D))), ((V)(6D)), ((V)(6D)), ((V)("#ffb347")), NewObj(1).Put("sy", ((V)(0.5))).V));
} else {
InvokeSpread(o_790, "push", new ArrBuilder().Spread(InvokeC(Arr(Arr(((V)((-24D))), ((V)((-10D)))), Arr(((V)(18D)), ((V)(14D))), Arr(((V)(6D)), ((V)((-24D)))), Arr(((V)((-10D))), ((V)(22D))), Arr(((V)(30D)), ((V)((-6D))))), "map", ref _ic[260], Fn((V _arrowThis803, int _argc792, V _a794, V _a795, V _a796, V _a797, V[] _rest793) => {
V x_800 = default;
V z_802 = default;
{ V _t798 = ListOf(_a794);
{ V _t799 = GetIdx(_t798, 0D);
x_800 = _t799; }
{ V _t801 = GetIdx(_t798, 1D);
z_802 = _t801; }
}
return Call(ball_14, V.Undef, x_800, ((V)((h_791 + 6D))), z_802, ((V)(4D)), ((V)("#6a4020")), NewObj(1).Put("sy", ((V)(0.5))).V);
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_791 + 7D))), ((V)(0D)), ((V)(22D)), ((V)(2D)), GetC(P_788, "a", ref _ic[261]), NewObj(1).Put("n", ((V)(14D))).V)).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)((h_791 + 9D))), ((V)(0D)), ((V)(30D)), ((V)(20D)), ((V)(6D)))).V);
}
return o_790;
}
if (SEqS(k_778, "junk")) {
InvokeC(Arr(Arr(((V)((-50D))), ((V)((-30D)))), Arr(((V)(50D)), ((V)((-30D)))), Arr(((V)((-50D))), ((V)(30D))), Arr(((V)(50D)), ((V)(30D)))), "forEach", ref _ic[263], Fn((V _arrowThis815, int _argc804, V _a806, V _a807, V _a808, V _a809, V[] _rest805) => {
V x_812 = default;
V z_814 = default;
{ V _t810 = ListOf(_a806);
{ V _t811 = GetIdx(_t810, 0D);
x_812 = _t811; }
{ V _t813 = GetIdx(_t810, 1D);
z_814 = _t813; }
}
return InvokeC(o_790, "push", ref _ic[262], Call(cyl_13, V.Undef, x_812, ((V)(0D)), z_814, ((V)(1.8)), ((V)(h_791)), ((V)("#8a8f94")), NewObj(1).Put("n", ((V)(6D))).V));
}, 1, "", true));
InvokeC(o_790, "push", ref _ic[264], Call(box_11, V.Undef, ((V)(0D)), ((V)(h_791)), ((V)(0D)), ((V)(120D)), ((V)(4D)), ((V)(76D)), ((V)("#c9c1b0")), NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)((-20D))), ((V)((h_791 + 4D))), ((V)(0D)), ((V)(40D)), ((V)(1D)), ((V)(30D)), ((V)("#e8e4dc")), NewObj(2).Put("r", ((V)(1D))).Put("yaw", ((V)(0.2))).V), Call(cyl_13, V.Undef, ((V)(26D)), ((V)((h_791 + 4D))), ((V)(8D)), ((V)(6D)), ((V)(10D)), TIN_32, NewObj(1).Put("n", ((V)(10D))).V));
return o_790;
}
InvokeSpread(o_790, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_776, P_788, ((V)(((W_780 / 2D) - 10D))), ((V)(28D)), ((V)(h_791)), ((V)(4D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(h_791)), ((V)(0D)), ((V)(W_780)), ((V)(6D)), ((V)(76D)), (SEqS(k_778, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_778, "mod") ? ((V)("#cfe8f0")) : GetC(P_788, "w", ref _ic[265]))), NewObj(2).Put("r", ((V)((SEqS(k_778, "mod") ? 4D : 8D)))).Put("bev", ((V)(2D))).V)).V);
if (SEqS(k_778, "cot")) {
InvokeSpread(o_790, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)((h_791 + 6D))), ((V)(0D)), ((V)(88D)), ((V)(0.8)), ((V)(80D)), GetC(P_788, "b", ref _ic[266]), NewObj(1).Put("r", ((V)(2D))).V)).Spread(InvokeC(Arr(((V)((-33D))), ((V)((-11D))), ((V)(11D)), ((V)(33D))), "map", ref _ic[268], Fn((V _arrowThis824, int _argc816, V x_822, V i_823, V _a820, V _a821, V[] _rest817) => {
return Call(box_11, V.Undef, x_822, ((V)((h_791 + 6.8))), ((V)(0D)), ((V)(11D)), ((V)(0.4)), ((V)(80D)), GetC(P_788, "a", ref _ic[267]), NewObj(1).Put("r", ((V)(1D))).V);
}, 2, "", true))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_791 + 7D))), ((V)(0D)), ((V)(7D)), ((V)(14D)), CR_29, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(8D)), ((V)(0D)), ((V)(1.1))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.6))))).V)).Add(Call(ball_14, V.Undef, ((V)((-3D))), ((V)((h_791 + 21D))), ((V)(0D)), ((V)(4D)), ((V)("#e3946a")))).Add(Call(ball_14, V.Undef, ((V)(4D)), ((V)((h_791 + 22D))), ((V)(2D)), ((V)(4D)), ((V)("#f2c255")))).V);
} else {
if (SEqS(k_778, "mod")) {
InvokeC(o_790, "push", ref _ic[269], Call(cyl_13, V.Undef, ((V)(20D)), ((V)((h_791 + 6D))), ((V)(0D)), ((V)(10D)), ((V)(2D)), ((V)("#e9e5dc")), NewObj(1).Put("n", ((V)(12D))).V), Call(ball_14, V.Undef, ((V)(20D)), ((V)((h_791 + 8D))), ((V)(0D)), ((V)(5D)), ((V)("#9fc684"))), Call(cyl_13, V.Undef, ((V)((-22D))), ((V)((h_791 + 6D))), ((V)((-6D))), ((V)(4D)), ((V)(10D)), ((V)("#c9c9c4")), NewObj(1).Put("n", ((V)(8D))).V));
} else {
InvokeC(o_790, "push", ref _ic[270], Call(box_11, V.Undef, ((V)(0D)), ((V)((h_791 + 6D))), ((V)(0D)), ((V)(150D)), ((V)(1D)), ((V)(60D)), CR_29, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)((h_791 - 2D))), ((V)(0D)), ((V)(162D)), ((V)(3D)), ((V)(78D)), GOLD_27, NewObj(1).Put("r", ((V)(8D))).V));
InvokeC(Arr(((V)((-40D))), ((V)(0D)), ((V)(40D))), "forEach", ref _ic[272], Fn((V _arrowThis833, int _argc825, V x_831, V i_832, V _a829, V _a830, V[] _rest826) => {
if (SEqN(i_832, 1D)) {
InvokeSpread(o_790, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, x_831, ((V)((h_791 + 7D))), ((V)(0D)), ((V)(5D)), ((V)(20D)), GOLD_27, NewObj(2).Put("n", ((V)(8D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.6))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(20D)), ((V)(0D)), ((V)(1D))))).V)).Spread(Call(flame_45, V.Undef, x_831, ((V)((h_791 + 27D))), ((V)(0D)), ((V)(0.8)))).V);
} else {
InvokeC(o_790, "push", ref _ic[271], Call(cyl_13, V.Undef, x_831, ((V)((h_791 + 7D))), ((V)(0D)), ((V)(12D)), ((V)(2D)), WH_30, NewObj(1).Put("n", ((V)(12D))).V), Call(ball_14, V.Undef, x_831, ((V)((h_791 + 9D))), ((V)(0D)), ((V)(6D)), ((V)((LtN(x_831, 0D) ? "#e85a3a" : "#9fc684")))));
}
return default;
}, 2, "", true));
}
}
return o_790;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "table", true)).Put("chair", Fn((V _arrowThis841, int _argc834, V S_840, V _a837, V _a838, V _a839, V[] _rest835) => {
return NewObj(5).Put("w", ((V)(48D))).Put("d", ((V)(48D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(3D))).Put("h", ((V)((SEqS(GetC(S_840, "k", ref _ic[273]), "candy") ? 38D : 40D)))).V)).Put("build", Fn((V _arrowThis849, int _argc842, V P_848, V _a845, V _a846, V _a847, V[] _rest843) => {
V k_850 = default;
V o_851 = default;
V lc_852 = default;
V sc_853 = default;
k_850 = GetC(S_840, "k", ref _ic[274]);
o_851 = Arr();
if (SEqS(k_850, "candy")) {
return new ArrBuilder().Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(22D)), GetC(P_848, "a", ref _ic[275]), NewObj(3).Put("sy", ((V)(0.8))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).V)).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(22D)), ((V)((-18D))), ((V)(18D)), GetC(P_848, "b", ref _ic[276]), NewObj(4).Put("sy", ((V)(1.1))).Put("sz", ((V)(0.5))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).V)).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(6D)), ((V)(22D)), ((V)(16D)), ((V)(5D)))).V;
}
if (SEqS(k_850, "mod")) {
return new ArrBuilder().Spread(Call(legs_38, V.Undef, S_840, P_848, ((V)(17D)), ((V)(17D)), ((V)(26D)), ((V)(3D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(2D)), ((V)(46D)), ((V)(8D)), ((V)(44D)), GetC(P_848, "a", ref _ic[277]), NewObj(2).Put("r", ((V)(14D))).Put("bev", ((V)(4D))).V)).Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(30D)), ((V)((-20D))), ((V)(46D)), ((V)(34D)), ((V)(6D)), GetC(P_848, "a", ref _ic[278]), NewObj(2).Put("r", ((V)(18D))).Put("soft", ((V)(1D))).V)).V;
}
lc_852 = (SEqS(k_850, "retro") ? CH_28 : (SEqS(k_850, "royal") ? GOLD_27 : GetC(P_848, "wD", ref _ic[279])));
sc_853 = (SEqS(k_850, "junk") ? ((V)("#b89a74")) : (SEqS(k_850, "royal") ? ((V)("#f4f1ea")) : GetC(P_848, "w", ref _ic[280])));
InvokeSpread(o_851, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_840, P_848, ((V)(18D)), ((V)(18D)), ((V)(26D)), ((V)(3D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(48D)), ((V)(6D)), ((V)(48D)), (SEqS(k_850, "retro") ? CH_28 : sc_853), NewObj(2).Put("r", ((V)(8D))).Put("bev", ((V)(2D))).V)).Add(Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(2D)), ((V)(40D)), ((V)(8D)), ((V)(38D)), (SEqS(k_850, "junk") ? ((V)("#8fa8a0")) : GetC(P_848, "a", ref _ic[281])))).V);
if (SEqS(k_850, "retro")) {
InvokeC(o_851, "push", ref _ic[283], Call(cyl_13, V.Undef, ((V)((-19D))), ((V)(32D)), ((V)((-21D))), ((V)(2.4)), ((V)(30D)), CH_28, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)(19D)), ((V)(32D)), ((V)((-21D))), ((V)(2.4)), ((V)(30D)), CH_28, NewObj(1).Put("n", ((V)(8D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(50D)), ((V)((-21D))), ((V)(46D)), ((V)(24D)), ((V)(8D)), GetC(P_848, "a", ref _ic[282]), NewObj(2).Put("r", ((V)(12D))).Put("soft", ((V)(1D))).V));
} else {
if (SEqS(k_850, "royal")) {
InvokeC(o_851, "push", ref _ic[285], Call(slab_15, V.Undef, ((V)(0D)), ((V)(30D)), ((V)((-22D))), ((V)(48D)), ((V)(66D)), ((V)(6D)), GetC(P_848, "a", ref _ic[284]), NewObj(2).Put("r", ((V)(24D))).Put("soft", ((V)(1D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(28D)), ((V)((-25.5))), ((V)(52D)), ((V)(72D)), ((V)(2D)), GOLD_27, NewObj(1).Put("r", ((V)(26D))).V), Call(jewel_42, V.Undef, ((V)(0D)), ((V)(100D)), ((V)((-23D))), ((V)(5D))));
} else {
InvokeC(o_851, "push", ref _ic[286], Call(cyl_13, V.Undef, ((V)((-19D))), ((V)(32D)), ((V)((-21D))), ((V)(3D)), ((V)(40D)), lc_852, NewObj(1).Put("n", ((V)(10D))).V), Call(cyl_13, V.Undef, ((V)(19D)), ((V)(32D)), ((V)((-21D))), ((V)(3D)), ((V)(40D)), lc_852, NewObj(1).Put("n", ((V)(10D))).V));
if (SEqS(k_850, "junk")) {
InvokeC(o_851, "push", ref _ic[287], Call(slab_15, V.Undef, ((V)(0D)), ((V)(46D)), ((V)((-21D))), ((V)(38D)), ((V)(6D)), ((V)(4D)), OLD2_34, NewObj(1).Put("r", ((V)(3D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(62D)), ((V)((-21D))), ((V)(48D)), ((V)(12D)), ((V)(6D)), OLD_33, NewObj(1).Put("r", ((V)(4D))).V));
} else {
InvokeC(o_851, "push", ref _ic[288], Call(slab_15, V.Undef, ((V)(0D)), ((V)(46D)), ((V)((-21D))), ((V)(38D)), ((V)(5D)), ((V)(4D)), sc_853, NewObj(1).Put("r", ((V)(3D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(56D)), ((V)((-21D))), ((V)(38D)), ((V)(5D)), ((V)(4D)), sc_853, NewObj(1).Put("r", ((V)(3D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(66D)), ((V)((-21D))), ((V)(48D)), ((V)(12D)), ((V)(6D)), sc_853, NewObj(1).Put("r", ((V)(6D))).V));
}
}
}
return o_851;
return default;
}, 1, "build", true)).V;
}, 1, "chair", true)).Put("stool", Fn((V _arrowThis861, int _argc854, V S_860, V _a857, V _a858, V _a859, V[] _rest855) => {
V k_862 = default;
double h_863 = 0;
k_862 = GetC(S_860, "k", ref _ic[289]);
h_863 = (SEqS(k_862, "junk") ? 30D : (SEqS(k_862, "mod") ? 52D : (SEqS(k_862, "royal") ? 34D : 33D)));
return NewObj(6).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)((!SEqS(k_862, "junk") ? 1D : 0D)))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(0D))).Put("h", ((V)((h_863 + 8D)))).V)).Put("build", Fn((V _arrowThis871, int _argc864, V P_870, V _a867, V _a868, V _a869, V[] _rest865) => {
if (SEqS(k_862, "junk")) {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(38D)), ((V)(h_863)), ((V)(38D)), GetC(P_870, "b", ref _ic[290]), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(19.3)), ((V)(34D)), ((V)(3D)), ((V)(0.8)), Call(shade_23, V.Undef, GetC(P_870, "b", ref _ic[291]), ((V)(0.7)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(19.3)), ((V)(34D)), ((V)(3D)), ((V)(0.8)), Call(shade_23, V.Undef, GetC(P_870, "b", ref _ic[292]), ((V)(0.7)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(19.3)), ((V)(34D)), ((V)(3D)), ((V)(0.8)), Call(shade_23, V.Undef, GetC(P_870, "b", ref _ic[293]), ((V)(0.7)))), Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(h_863)), ((V)(0D)), ((V)(34D)), ((V)(6D)), ((V)(34D)), GetC(P_870, "a", ref _ic[294])));
}
if ((SEqS(k_862, "retro") || SEqS(k_862, "mod"))) {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(3D)), (SEqS(k_862, "mod") ? DK_31 : CH_28)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(2.6)), ((V)((h_863 - 3D))), (SEqS(k_862, "mod") ? DK_31 : CH_28), NewObj(1).Put("n", ((V)(8D))).V), (SEqS(k_862, "mod") ? Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_863 * 0.45))), ((V)(0D)), ((V)(12D)), ((V)(1.6)), DK_31, NewObj(1).Put("n", ((V)(12D))).V) : Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_863 - 4D))), ((V)(0D)), ((V)(18D)), ((V)(3D)), CH_28)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(h_863)), ((V)(0D)), ((V)(19D)), ((V)(9D)), GetC(P_870, "a", ref _ic[295]), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5D)), ((V)(0D))), Arr(((V)(9D)), ((V)(4D))))).Put("soft", ((V)(1D))).V));
}
if (SEqS(k_862, "candy")) {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(3D)), GetC(P_870, "b", ref _ic[296])), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(2.6)), ((V)((h_863 - 3D))), WH_30, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(h_863)), ((V)(0D)), ((V)(20D)), ((V)(8D)), GetC(P_870, "a", ref _ic[297]), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5D)), ((V)(0D))), Arr(((V)(8D)), ((V)(5D))))).Put("soft", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_863 + 8D))), ((V)(0D)), ((V)(12D)), ((V)(0.6)), GetC(P_870, "w", ref _ic[298]), NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_863 + 8.6))), ((V)(0D)), ((V)(5D)), ((V)(0.6)), CR_29, NewObj(1).Put("n", ((V)(10D))).V));
}
return new ArrBuilder().Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[299], Fn((V _arrowThis879, int _argc872, V i_878, V _a875, V _a876, V _a877, V[] _rest873) => {
return Call(cyl_13, V.Undef, ((V)((12D * FdLibm.Cos(((ToNum(i_878) * 2.094) + 0.5))))), ((V)(0D)), ((V)((12D * FdLibm.Sin(((ToNum(i_878) * 2.094) + 0.5))))), ((V)(2.6)), ((V)(h_863)), (SEqS(k_862, "royal") ? GOLD_27 : ((V)("#a86b36"))), NewObj(1).Put("n", ((V)(8D))).V);
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(h_863)), ((V)(0D)), ((V)(19D)), ((V)(9D)), GetC(P_870, "a", ref _ic[300]), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5D)), ((V)(0D))), Arr(((V)(9D)), ((V)(4D))))).Put("soft", ((V)(1D))).V)).Spread((SEqS(k_862, "royal") ? Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_863 - 1D))), ((V)(0D)), ((V)(20D)), ((V)(2D)), GOLD_27), Call(ball_14, V.Undef, ((V)(0D)), ((V)((h_863 + 8D))), ((V)(0D)), ((V)(2.6)), GOLD_27, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)) : Arr())).V;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "stool", true)).Put("tub", Fn((V _arrowThis887, int _argc880, V S_886, V _a883, V _a884, V _a885, V[] _rest881) => {
V k_888 = default;
V box__889 = default;
k_888 = GetC(S_886, "k", ref _ic[301]);
box__889 = ((SEqS(k_888, "retro") || SEqS(k_888, "mod")) ? V.True : V.False);
return NewObj(6).Put("w", ((V)(172D))).Put("d", ((V)(90D))).Put("act", ((V)("bath"))).Put("inside", Arr(((V)(0D)), ((V)(14D)), ((V)(0D)))).Put("seats", Arr(NewObj(4).Put("x", ((V)((-36D)))).Put("z", ((V)(0D))).Put("h", ((V)(14D))).Put("k", ((V)("bath"))).V, NewObj(4).Put("x", ((V)(36D))).Put("z", ((V)(0D))).Put("h", ((V)(14D))).Put("k", ((V)("bath"))).V)).Put("build", Fn((V _arrowThis897, int _argc890, V P_896, V _a893, V _a894, V _a895, V[] _rest891) => {
V o_898 = default;
V sh_899 = default;
V bub_900 = default;
o_898 = Arr();
sh_899 = (SEqS(k_888, "junk") ? TIN_32 : (SEqS(k_888, "royal") ? GOLD_27 : (SEqS(k_888, "cot") ? ((V)("#ffffff")) : GetC(P_896, "a", ref _ic[302]))));
if (SEqS(k_888, "junk")) {
InvokeC(o_898, "push", ref _ic[303], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(74D)), ((V)(4D)), Call(shade_23, V.Undef, TIN_32, ((V)(0.9))), NewObj(2).Put("rz", ((V)(36D))).Put("n", ((V)(20D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(70D)), ((V)(18D)), ((V)("#b9dbe4")), NewObj(3).Put("rz", ((V)(32D))).Put("n", ((V)(20D))).Put("emit", ((V)(1D))).V));
InvokeSpread(o_898, "push", new ArrBuilder().Spread(Call(quarters_21, V.Undef, Fn((V _arrowThis909, int _argc901, V a0_907, V a1_908, V _a905, V _a906, V[] _rest902) => {
return Call(arcW_17, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(78D)), ((V)(40D)), ((V)(6D)), ((V)(30D)), a0_907, a1_908, TIN_32);
}, 2, "", true))).V);
InvokeSpread(o_898, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)((-82D))), ((V)(18D)), ((V)(0D)), ((V)(6D)), ((V)(8D)), ((V)(16D)), ((V)("#8a8f94")), NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(82D)), ((V)(18D)), ((V)(0D)), ((V)(6D)), ((V)(8D)), ((V)(16D)), ((V)("#8a8f94")), NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(patch_41, V.Undef, ((V)((-20D))), ((V)(10D)), ((V)(40.6)), ((V)(12D)), ((V)(8D)), ((V)("#b8714a")))).Spread(InvokeC(Arr(Arr(((V)((-30D))), ((V)(6D)), ((V)(6D))), Arr(((V)(20D)), ((V)((-10D))), ((V)(5D))), Arr(((V)(40D)), ((V)(8D)), ((V)(5D)))), "map", ref _ic[304], Fn((V _arrowThis923, int _argc910, V _a912, V _a913, V _a914, V _a915, V[] _rest911) => {
V x_918 = default;
V z_920 = default;
V r_922 = default;
{ V _t916 = ListOf(_a912);
{ V _t917 = GetIdx(_t916, 0D);
x_918 = _t917; }
{ V _t919 = GetIdx(_t916, 1D);
z_920 = _t919; }
{ V _t921 = GetIdx(_t916, 2D);
r_922 = _t921; }
}
return Call(ball_14, V.Undef, x_918, ((V)(20D)), z_920, r_922, WH_30);
}, 1, "", true))).V);
return o_898;
}
if (Truthy(box__889)) {
double y0_924 = 0;
y0_924 = (SEqS(k_888, "retro") ? 8D : 0D);
if (SEqS(k_888, "retro")) {
InvokeSpread(o_898, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_886, P_896, ((V)(66D)), ((V)(28D)), ((V)(8D)), ((V)(4D)))).V);
}
Invoke(o_898, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(y0_924)), ((V)(0D)), ((V)(166D)), ((V)(6D)), ((V)(84D)), sh_899, NewObj(1).Put("r", ((V)(18D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((y0_924 + 6D))), ((V)(0D)), ((V)(74D)), ((V)(22D)), ((V)("#a9def0")), NewObj(3).Put("rz", ((V)(32D))).Put("n", ((V)(20D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(y0_924)), ((V)((-38D))), ((V)(166D)), ((V)(36D)), ((V)(8D)), sh_899, NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(y0_924)), ((V)(38D)), ((V)(166D)), ((V)(36D)), ((V)(8D)), sh_899, NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)((-79D))), ((V)(y0_924)), ((V)(0D)), ((V)(8D)), ((V)(36D)), ((V)(68D)), sh_899, NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(79D)), ((V)(y0_924)), ((V)(0D)), ((V)(8D)), ((V)(36D)), ((V)(68D)), sh_899, NewObj(1).Put("r", ((V)(4D))).V));
if (SEqS(k_888, "retro")) {
InvokeC(o_898, "push", ref _ic[305], Call(box_11, V.Undef, ((V)(0D)), ((V)((y0_924 + 30D))), ((V)(42.4)), ((V)(160D)), ((V)(3D)), ((V)(0.8)), CH_28));
} else {
InvokeC(o_898, "push", ref _ic[306], Call(box_11, V.Undef, ((V)((-60D))), ((V)((y0_924 + 36D))), ((V)((-36D))), ((V)(30D)), ((V)(4D)), ((V)(12D)), ((V)("#e9e5dc")), NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_13, V.Undef, ((V)((-72D))), ((V)((y0_924 + 36D))), ((V)((-38D))), ((V)(2.4)), ((V)(18D)), CH_28, NewObj(1).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)((-66D))), ((V)((y0_924 + 52D))), ((V)((-38D))), ((V)(12D)), ((V)(3D)), ((V)(4D)), CH_28, NewObj(1).Put("r", ((V)(1.5))).V));
}
} else {
V ft_925 = default;
ft_925 = (SEqS(k_888, "royal") ? GOLD_27 : (SEqS(k_888, "candy") ? GetC(P_896, "b", ref _ic[307]) : ((SEq(GetC(P_896, "b", ref _ic[309]), CR_29) || SEqS(GetC(P_896, "b", ref _ic[310]), "#fffaf1")) ? ((V)("#c9d3d8")) : GetC(P_896, "b", ref _ic[308]))));
InvokeSpread(o_898, "push", new ArrBuilder().Add(Call(ball_14, V.Undef, ((V)((-64D))), ((V)(0D)), ((V)((-26D))), ((V)(5D)), ft_925)).Add(Call(ball_14, V.Undef, ((V)(64D)), ((V)(0D)), ((V)((-26D))), ((V)(5D)), ft_925)).Add(Call(ball_14, V.Undef, ((V)((-64D))), ((V)(0D)), ((V)(26D)), ((V)(5D)), ft_925)).Add(Call(ball_14, V.Undef, ((V)(64D)), ((V)(0D)), ((V)(26D)), ((V)(5D)), ft_925)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(82D)), ((V)(6D)), sh_899, NewObj(2).Put("rz", ((V)(40D))).Put("n", ((V)(20D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(77D)), ((V)(26D)), ((V)("#a9def0")), NewObj(3).Put("rz", ((V)(35D))).Put("n", ((V)(20D))).Put("emit", ((V)(1D))).V)).Spread(Call(quarters_21, V.Undef, Fn((V _arrowThis934, int _argc926, V a0_932, V a1_933, V _a930, V _a931, V[] _rest927) => {
return Call(arcW_17, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(85D)), ((V)(44D)), ((V)(8D)), ((V)(38D)), a0_932, a1_933, sh_899);
}, 2, "", true))).Add(Call(cyl_13, V.Undef, ((V)((-72D))), ((V)(44D)), ((V)(0D)), ((V)(3D)), ((V)(14D)), (SEqS(k_888, "royal") ? GOLD_27 : ((V)("#c9d3d8"))), NewObj(1).Put("n", ((V)(8D))).V)).Add(Call(box_11, V.Undef, ((V)((-66D))), ((V)(55D)), ((V)(0D)), ((V)(12D)), ((V)(3D)), ((V)(4D)), (SEqS(k_888, "royal") ? GOLD_27 : ((V)("#c9d3d8"))), NewObj(1).Put("r", ((V)(1.5))).V)).V);
if (SEqS(k_888, "royal")) {
InvokeC(o_898, "push", ref _ic[311], Call(jewel_42, V.Undef, ((V)((-72D))), ((V)(58D)), ((V)(0D)), ((V)(4D))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(43.5)), ((V)(0D)), ((V)(86D)), ((V)(1.5)), ((V)("#fff1a8")), NewObj(2).Put("rz", ((V)(45D))).Put("n", ((V)(20D))).V));
}
}
bub_900 = (SEqS(k_888, "candy") ? Arr(Arr(((V)((-40D))), ((V)(10D)), ((V)(9D))), Arr(((V)((-26D))), ((V)((-14D))), ((V)(8D))), Arr(((V)(30D)), ((V)(12D)), ((V)(10D))), Arr(((V)(46D)), ((V)((-8D))), ((V)(8D))), Arr(((V)(0D)), ((V)(18D)), ((V)(8D))), Arr(((V)((-10D))), ((V)((-20D))), ((V)(7D))), Arr(((V)(58D)), ((V)(12D)), ((V)(7D))), Arr(((V)((-56D))), ((V)((-4D))), ((V)(7D))), Arr(((V)(14D)), ((V)((-4D))), ((V)(9D))), Arr(((V)((-14D))), ((V)(6D)), ((V)(7D)))) : Arr(Arr(((V)((-40D))), ((V)(10D)), ((V)(7D))), Arr(((V)((-28D))), ((V)((-14D))), ((V)(6D))), Arr(((V)(30D)), ((V)(12D)), ((V)(8D))), Arr(((V)(46D)), ((V)((-8D))), ((V)(6D))), Arr(((V)(0D)), ((V)(18D)), ((V)(6D))), Arr(((V)(58D)), ((V)(12D)), ((V)(5D)))));
InvokeC(bub_900, "forEach", ref _ic[313], Fn((V _arrowThis949, int _argc935, V _a937, V i_941, V _a939, V _a940, V[] _rest936) => {
V x_944 = default;
V z_946 = default;
V r_948 = default;
{ V _t942 = ListOf(_a937);
{ V _t943 = GetIdx(_t942, 0D);
x_944 = _t943; }
{ V _t945 = GetIdx(_t942, 1D);
z_946 = _t945; }
{ V _t947 = GetIdx(_t942, 2D);
r_948 = _t947; }
}
return InvokeC(o_898, "push", ref _ic[312], Call(ball_14, V.Undef, x_944, ((V)(29D)), z_946, r_948, (SEqS(k_888, "candy") ? GetIdx(Arr(WH_30, ((V)("#e6ddff")), ((V)("#d8f3ff"))), (ToNum(i_941) % 3D)) : WH_30)));
}, 2, "", true));
return o_898;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "tub", true)).Put("bsink", Fn((V _arrowThis957, int _argc950, V S_956, V _a953, V _a954, V _a955, V[] _rest951) => {
return NewObj(6).Put("w", ((V)(60D))).Put("d", ((V)(50D))).Put("round", ((V)(1D))).Put("act", ((V)("wash"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(44D))).V).Put("build", Fn((V _arrowThis965, int _argc958, V P_964, V _a961, V _a962, V _a963, V[] _rest959) => {
V k_966 = default;
V fc_967 = default;
V pc_968 = default;
k_966 = GetC(S_956, "k", ref _ic[314]);
fc_967 = (SEqS(k_966, "royal") ? GOLD_27 : CH_28);
if (SEqS(k_966, "junk")) {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(40D)), TIN_32, NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(40D)), ((V)(0D)), ((V)(1D))))).Put("n", ((V)(12D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(26D)), ((V)(12D)), CR_29, NewObj(2).Put("rz", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(20D)), ((V)(0.6)), ((V)("#cfe6ee")), NewObj(1).Put("rz", ((V)(14D))).V), Call(patch_41, V.Undef, ((V)(10D)), ((V)(44D)), ((V)(19.6)), ((V)(6D)), ((V)(6D)), ((V)("#a99a84"))), Call(cyl_13, V.Undef, ((V)(16D)), ((V)(52D)), ((V)((-10D))), ((V)(5D)), ((V)(9D)), ((V)("#c9a85a")), NewObj(1).Put("n", ((V)(8D))).V));
}
if (SEqS(k_966, "cot")) {
return new ArrBuilder().Spread(Call(legs_38, V.Undef, S_956, P_964, ((V)(22D)), ((V)(16D)), ((V)(40D)), ((V)(3D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(58D)), ((V)(5D)), ((V)(44D)), GetC(P_964, "w", ref _ic[315]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(1.5))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(45D)), ((V)(0D)), ((V)(20D)), ((V)(9D)), WH_30, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(18D)), ((V)(45D)), ((V)((-10D))), ((V)(6D)), ((V)(16D)), GetC(P_964, "a", ref _ic[316]), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.9))))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(50D)), ((V)(3D)), ((V)(38D)), GetC(P_964, "w", ref _ic[317]), NewObj(1).Put("r", ((V)(2D))).V)).V;
}
if (SEqS(k_966, "mod")) {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(8D)), ((V)(44D)), DK_31, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(66D)), ((V)(34D)), ((V)(44D)), GetC(P_964, "w", ref _ic[318]), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(22.2)), ((V)(60D)), ((V)(1D)), ((V)(0.8)), Call(shade_23, V.Undef, GetC(P_964, "w", ref _ic[319]), ((V)(0.8)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(68D)), ((V)(4D)), ((V)(46D)), ((V)("#e9e5dc")), NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(2D)), ((V)(16D)), ((V)(10D)), WH_30, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(46D)), ((V)((-16D))), ((V)(2D)), ((V)(20D)), DK_31, NewObj(1).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(64D)), ((V)((-10D))), ((V)(3D)), ((V)(2D)), ((V)(12D)), DK_31, NewObj(1).Put("r", ((V)(1D))).V));
}
if (SEqS(k_966, "candy")) {
return new ArrBuilder().Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(18D)), GetC(P_964, "b", ref _ic[320]), NewObj(3).Put("sy", ((V)(1.2))).Put("k", ((V)(6D))).Put("n", ((V)(14D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(30D)), ((V)(14D)), GetC(P_964, "a", ref _ic[321]), NewObj(2).Put("rz", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(0D)), ((V)(24D)), ((V)(0.6)), ((V)("#cfe6ee")), NewObj(1).Put("rz", ((V)(18D))).V)).Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(22D)), ((V)(40D)), GetC(P_964, "aL", ref _ic[322]), ((V)(4D)))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(54D)), ((V)((-17D))), ((V)(3D)), ((V)(12D)), GetC(P_964, "w", ref _ic[323]), NewObj(1).Put("n", ((V)(8D))).V)).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(18D)), ((V)(14D)), ((V)(4D)))).V;
}
pc_968 = (SEqS(k_966, "royal") ? ((V)("#f4f1ea")) : GetC(P_964, "a", ref _ic[324]));
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(46D)), pc_968, NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(46D)), ((V)(0D)), ((V)(1D))))).Put("n", ((V)(12D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(30D)), ((V)(14D)), pc_968, NewObj(2).Put("rz", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(24D)), ((V)(0.6)), ((V)("#cfe6ee")), NewObj(1).Put("rz", ((V)(18D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(58D)), ((V)((-17D))), ((V)(3D)), ((V)(12D)), fc_967, NewObj(1).Put("n", ((V)(8D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(68D)), ((V)((-12D))), ((V)(4D)), ((V)(3D)), ((V)(10D)), fc_967, NewObj(1).Put("r", ((V)(1.5))).V)).Add(Call(cyl_13, V.Undef, ((V)(18D)), ((V)(58D)), ((V)((-14D))), ((V)(4D)), ((V)(8D)), ((V)((SEqS(k_966, "royal") ? "#8f7bff" : "#f2c255"))), NewObj(1).Put("n", ((V)(8D))).V)).Spread((SEqS(k_966, "royal") ? Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(4D)), GOLD_27), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(56D)), ((V)(0D)), ((V)(31D)), ((V)(2D)), GOLD_27, NewObj(1).Put("rz", ((V)(25D))).V)) : (SEqS(k_966, "retro") ? Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(0D)), ((V)(31D)), ((V)(2D)), CH_28, NewObj(1).Put("rz", ((V)(25D))).V)) : Arr()))).V;
return default;
}, 1, "build", true)).V;
}, 1, "bsink", true)).Put("basket", Fn((V _arrowThis976, int _argc969, V S_975, V _a972, V _a973, V _a974, V[] _rest970) => {
return NewObj(4).Put("w", ((V)(50D))).Put("d", ((V)(50D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis984, int _argc977, V P_983, V _a980, V _a981, V _a982, V[] _rest978) => {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(36D)), (SEqS(GetC(S_975, "k", ref _ic[326]), "junk") ? ((V)("#c4a882")) : GetC(P_983, "w", ref _ic[325])), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(36D)), ((V)(0D)), ((V)(1D))))).Put("n", ((V)(14D))).V)).Spread(InvokeC(Arr(((V)(8D)), ((V)(18D)), ((V)(28D))), "map", ref _ic[329], Fn((V _arrowThis992, int _argc985, V y_991, V _a988, V _a989, V _a990, V[] _rest986) => {
return Call(cyl_13, V.Undef, ((V)(0D)), y_991, ((V)(0D)), ((V)(((20D * (0.82 + ((0.18 * ToNum(y_991)) / 36D))) + 0.4))), ((V)(1.4)), Call(shade_23, V.Undef, (SEqS(GetC(S_975, "k", ref _ic[328]), "junk") ? ((V)("#c4a882")) : GetC(P_983, "w", ref _ic[327])), ((V)(0.8))), NewObj(1).Put("n", ((V)(14D))).V);
}, 1, "", true))).Add(Call(ball_14, V.Undef, ((V)((-6D))), ((V)(32D)), ((V)(2D)), ((V)(9D)), GetC(P_983, "a", ref _ic[330]), NewObj(1).Put("sy", ((V)(0.7))).V)).Add(Call(ball_14, V.Undef, ((V)(6D)), ((V)(33D)), ((V)((-2D))), ((V)(8D)), (SEq(GetC(P_983, "b", ref _ic[332]), CR_29) ? ((V)("#84b6c9")) : GetC(P_983, "b", ref _ic[331])), NewObj(1).Put("sy", ((V)(0.7))).V)).Add(Call(ball_14, V.Undef, ((V)(2D)), ((V)(38D)), ((V)(4D)), ((V)(6D)), CR_29, NewObj(1).Put("sy", ((V)(0.6))).V)).V;
}, 1, "build", true)).V;
}, 1, "basket", true)).Put("rack", Fn((V _arrowThis1000, int _argc993, V S_999, V _a996, V _a997, V _a998, V[] _rest994) => {
return NewObj(3).Put("w", ((V)(74D))).Put("d", ((V)(30D))).Put("build", Fn((V _arrowThis1008, int _argc1001, V P_1007, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
V k_1009 = default;
V pc_1010 = default;
V o_1011 = default;
k_1009 = GetC(S_999, "k", ref _ic[333]);
pc_1010 = (SEqS(k_1009, "junk") ? ((V)("#8a8f94")) : (SEqS(k_1009, "royal") ? GOLD_27 : (SEqS(k_1009, "mod") ? DK_31 : (SEqS(k_1009, "candy") ? WH_30 : (SEqS(k_1009, "retro") ? CH_28 : GetC(P_1007, "wD", ref _ic[334]))))));
o_1011 = Arr(Call(box_11, V.Undef, ((V)((-32D))), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(4D)), ((V)(24D)), pc_1010, NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(4D)), ((V)(24D)), pc_1010, NewObj(1).Put("r", ((V)(3D))).V), Call(cyl_13, V.Undef, ((V)((-32D))), ((V)(4D)), ((V)(0D)), ((V)(2.4)), ((V)(80D)), pc_1010, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)(32D)), ((V)(4D)), ((V)(0D)), ((V)(2.4)), ((V)(80D)), pc_1010, NewObj(1).Put("n", ((V)(8D))).V));
if (SEqS(k_1009, "mod")) {
InvokeC(Arr(((V)(30D)), ((V)(46D)), ((V)(62D))), "forEach", ref _ic[336], Fn((V _arrowThis1019, int _argc1012, V y_1018, V _a1015, V _a1016, V _a1017, V[] _rest1013) => {
return InvokeC(o_1011, "push", ref _ic[335], Call(slabX_16, V.Undef, ((V)(0D)), y_1018, ((V)(0D)), ((V)(66D)), ((V)(3D)), ((V)(3D)), pc_1010, NewObj(1).Put("r", ((V)(1.5))).V));
}, 1, "", true));
} else {
InvokeC(o_1011, "push", ref _ic[337], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(80D)), ((V)(0D)), ((V)(70D)), ((V)(4D)), ((V)(4D)), pc_1010, NewObj(1).Put("r", ((V)(2D))).V), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(66D)), ((V)(3D)), ((V)(3D)), pc_1010, NewObj(1).Put("r", ((V)(1.5))).V));
}
InvokeC(o_1011, "push", ref _ic[343], Call(slab_15, V.Undef, ((V)((-12D))), ((V)(30D)), ((V)(2D)), ((V)(30D)), ((V)(52D)), ((V)(4D)), (SEqS(k_1009, "candy") ? GetC(P_1007, "a", ref _ic[338]) : GetC(P_1007, "a", ref _ic[339])), NewObj(2).Put("r", ((V)(6D))).Put("soft", ((V)(1D))).V), Call(slab_15, V.Undef, ((V)(14D)), ((V)(40D)), ((V)(3D)), ((V)(26D)), ((V)(42D)), ((V)(4D)), (SEqS(k_1009, "junk") ? ((V)("#c9a85a")) : (SEq(GetC(P_1007, "b", ref _ic[341]), CR_29) ? ((V)("#84b6c9")) : GetC(P_1007, "b", ref _ic[340]))), NewObj(2).Put("r", ((V)(6D))).Put("soft", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((-12D))), ((V)(34D)), ((V)(4.2)), ((V)(26D)), ((V)(3D)), ((V)(0.6)), Call(shade_23, V.Undef, GetC(P_1007, "a", ref _ic[342]), ((V)(0.85)))));
if (SEqS(k_1009, "candy")) {
InvokeC(o_1011, "push", ref _ic[344], Call(ball_14, V.Undef, ((V)((-32D))), ((V)(84D)), ((V)(0D)), ((V)(5D)), GetIdx(NE_26, 1D)), Call(ball_14, V.Undef, ((V)(32D)), ((V)(84D)), ((V)(0D)), ((V)(5D)), GetIdx(NE_26, 4D)));
}
if (SEqS(k_1009, "royal")) {
InvokeC(o_1011, "push", ref _ic[345], Call(jewel_42, V.Undef, ((V)((-32D))), ((V)(84D)), ((V)(0D)), ((V)(4D))), Call(jewel_42, V.Undef, ((V)(32D)), ((V)(84D)), ((V)(0D)), ((V)(4D))));
}
return o_1011;
return default;
}, 1, "build", true)).V;
}, 1, "rack", true)).Put("shower", Fn((V _arrowThis1027, int _argc1020, V S_1026, V _a1023, V _a1024, V _a1025, V[] _rest1021) => {
return NewObj(6).Put("w", ((V)(90D))).Put("d", ((V)(86D))).Put("act", ((V)("wash"))).Put("use", NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(6D))).Put("inside", ((V)(1D))).V).Put("inside", Arr(((V)(0D)), ((V)(6D)), ((V)(0D)))).Put("build", Fn((V _arrowThis1035, int _argc1028, V P_1034, V _a1031, V _a1032, V _a1033, V[] _rest1029) => {
V k_1036 = default;
V pc_1037 = default;
V wall_1038 = default;
V o_1039 = default;
k_1036 = GetC(S_1026, "k", ref _ic[346]);
pc_1037 = (SEqS(k_1036, "royal") ? GOLD_27 : (SEqS(k_1036, "junk") ? ((V)("#8a8f94")) : (SEqS(k_1036, "mod") ? DK_31 : CH_28)));
wall_1038 = (SEqS(k_1036, "junk") ? ((V)("#e8e1ca")) : (SEqS(k_1036, "royal") ? ((V)("#f4f1ea")) : WH_30));
o_1039 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(90D)), ((V)(6D)), ((V)(86D)), (SEqS(k_1036, "candy") ? GetC(P_1034, "b", ref _ic[347]) : wall_1038), NewObj(1).Put("r", ((V)(6D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(30D)), ((V)(0.6)), ((V)("#b9dbe4")), NewObj(1).Put("rz", ((V)(28D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-40D))), ((V)(88D)), ((V)(150D)), ((V)(6D)), wall_1038, NewObj(1).Put("r", ((V)(2D))).V));
{
double y_1040 = 0;
y_1040 = 20D;
while (true) {
if (!((y_1040 < 150D))) break;
InvokeC(o_1039, "push", ref _ic[348], Call(box_11, V.Undef, ((V)(0D)), ((V)(y_1040)), ((V)((-36.8))), ((V)(86D)), ((V)(1D)), ((V)(0.6)), (SEqS(k_1036, "candy") ? GetIdx(NE_26, (((double)(ToInt32((y_1040 / 18D)) | ToInt32(0D))) % 6D)) : Call(shade_23, V.Undef, wall_1038, ((V)(0.9))))));
y_1040 = (y_1040 + 18D);
}
}
InvokeC(o_1039, "push", ref _ic[349], Call(cyl_13, V.Undef, ((V)((-28D))), ((V)(6D)), ((V)((-36D))), ((V)(2D)), ((V)(128D)), pc_1037, NewObj(1).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)((-14D))), ((V)(132D)), ((V)((-34D))), ((V)(30D)), ((V)(3D)), ((V)(3D)), pc_1037, NewObj(1).Put("r", ((V)(1.5))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(124D)), ((V)((-30D))), ((V)((SEqS(k_1036, "mod") ? 14D : 8D))), ((V)(6D)), pc_1037, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V), Call(box_11, V.Undef, ((V)((-28D))), ((V)(64D)), ((V)((-34D))), ((V)(8D)), ((V)(6D)), ((V)(4D)), pc_1037, NewObj(1).Put("r", ((V)(2D))).V));
if (SEqS(k_1036, "mod")) {
InvokeC(o_1039, "push", ref _ic[350], Call(box_11, V.Undef, ((V)(28D)), ((V)(6D)), ((V)(0D)), ((V)(2D)), ((V)(150D)), ((V)(80D)), ((V)("#cfe8f0")), NewObj(1).Put("r", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(41D)), ((V)(56D)), ((V)(150D)), ((V)(2D)), ((V)("#cfe8f0")), NewObj(1).Put("r", ((V)(1D))).V));
} else {
InvokeC(o_1039, "push", ref _ic[352], Call(cyl_13, V.Undef, ((V)((-44D))), ((V)(6D)), ((V)(40D)), ((V)(1.6)), ((V)(152D)), pc_1037, NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_13, V.Undef, ((V)(44D)), ((V)(6D)), ((V)(40D)), ((V)(1.6)), ((V)(152D)), pc_1037, NewObj(1).Put("n", ((V)(6D))).V), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(156D)), ((V)(40D)), ((V)(92D)), ((V)(3D)), ((V)(3D)), pc_1037, NewObj(1).Put("r", ((V)(1.5))).V), Call(slab_15, V.Undef, ((V)((-24D))), ((V)(30D)), ((V)(40D)), ((V)(40D)), ((V)(124D)), ((V)(4D)), (SEqS(k_1036, "junk") ? ((V)("#c9a85a")) : GetC(P_1034, "a", ref _ic[351])), NewObj(2).Put("r", ((V)(6D))).Put("soft", ((V)(1D))).V));
if (SEqS(k_1036, "candy")) {
InvokeSpread(o_1039, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _ic[353], Fn((V _arrowThis1049, int _argc1042, V i_1048, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
return Call(box_11, V.Undef, ((V)((-24D))), ((V)((50D + (ToNum(i_1048) * 20D)))), ((V)(42.2)), ((V)(40D)), ((V)(8D)), ((V)(0.6)), GetK(NE_26, i_1048), NewObj(1).Put("r", ((V)(2D))).V);
}, 1, "", true))).V);
}
if (SEqS(k_1036, "junk")) {
InvokeC(o_1039, "push", ref _ic[354], Call(patch_41, V.Undef, ((V)((-30D))), ((V)(80D)), ((V)(42.2)), ((V)(12D)), ((V)(10D)), ((V)("#8fa8a0"))));
}
}
if (SEqS(k_1036, "royal")) {
InvokeC(o_1039, "push", ref _ic[355], Call(jewel_42, V.Undef, ((V)(0D)), ((V)(158D)), ((V)((-40D))), ((V)(6D))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(92D)), ((V)(3D)), ((V)(88D)), GOLD_27, NewObj(1).Put("r", ((V)(6D))).V));
}
return o_1039;
return default;
}, 1, "build", true)).V;
}, 1, "shower", true)).Put("bed", Fn((V _arrowThis1057, int _argc1050, V S_1056, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
V k_1058 = default;
k_1058 = GetC(S_1056, "k", ref _ic[356]);
return NewObj(5).Put("w", ((V)(140D))).Put("d", ((V)(186D))).Put("act", ((V)("nap"))).Put("seats", Arr(NewObj(4).Put("x", ((V)((-30D)))).Put("z", ((V)((-30D)))).Put("h", ((V)((SEqS(k_1058, "junk") ? 26D : (SEqS(k_1058, "mod") ? 36D : 46D))))).Put("k", ((V)("nap"))).V, NewObj(4).Put("x", ((V)(30D))).Put("z", ((V)((-30D)))).Put("h", ((V)((SEqS(k_1058, "junk") ? 26D : (SEqS(k_1058, "mod") ? 36D : 46D))))).Put("k", ((V)("nap"))).V)).Put("build", Fn((V _arrowThis1066, int _argc1059, V P_1065, V _a1062, V _a1063, V _a1064, V[] _rest1060) => {
V o_1067 = default;
V fr_1068 = default;
V lo_1069 = default;
double y0_1070 = 0;
o_1067 = Arr();
if (SEqS(k_1058, "junk")) {
return Arr(Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(134D)), ((V)(20D)), ((V)(176D)), ((V)("#e8e1ca"))), Call(patch_41, V.Undef, ((V)((-40D))), ((V)(6D)), ((V)(92.2)), ((V)(18D)), ((V)(8D)), ((V)("#c4a882"))), Call(cush_12, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(36D)), ((V)(130D)), ((V)(10D)), ((V)(104D)), GetC(P_1065, "a", ref _ic[357]), NewObj(1).Put("r", ((V)(14D))).V), Call(pillowY_19, V.Undef, ((V)((-26D))), ((V)(20D)), ((V)((-62D))), ((V)(54D)), ((V)(10D)), ((V)(30D)), ((V)("#f1ead6"))), Call(pillowY_19, V.Undef, ((V)(28D)), ((V)(18D)), ((V)((-58D))), ((V)(44D)), ((V)(8D)), ((V)(26D)), GetC(P_1065, "b", ref _ic[358])), Call(box_11, V.Undef, ((V)((-50D))), ((V)(26D)), ((V)(40D)), ((V)(22D)), ((V)(1D)), ((V)(20D)), GetC(P_1065, "b", ref _ic[359]), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(30D)), ((V)(26D)), ((V)(60D)), ((V)(18D)), ((V)(1D)), ((V)(16D)), ((V)("#8fa8a0")), NewObj(1).Put("r", ((V)(3D))).V));
}
fr_1068 = (SEqS(k_1058, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_1058, "retro") ? GetC(P_1065, "b", ref _ic[360]) : (SEqS(k_1058, "candy") ? GetC(P_1065, "b", ref _ic[361]) : GetC(P_1065, "w", ref _ic[362]))));
lo_1069 = (SEqS(k_1058, "mod") ? V.True : V.False);
if (Truthy(lo_1069)) {
InvokeC(o_1067, "push", ref _ic[364], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(156D)), ((V)(14D)), ((V)(196D)), GetC(P_1065, "w", ref _ic[363]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(136D)), ((V)(4D)), ((V)(176D)), DK_31, NewObj(1).Put("r", ((V)(4D))).V));
} else {
InvokeSpread(o_1067, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_1056, P_1065, ((V)(62D)), ((V)(84D)), ((V)(6D)), ((V)(4D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(4D)), ((V)(136D)), ((V)(18D)), ((V)(172D)), fr_1068, NewObj(2).Put("r", ((V)(10D))).Put("bev", ((V)(3D))).V)).V);
}
y0_1070 = (Truthy(lo_1069) ? 0D : 0D);
Invoke(o_1067, "push", Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(((20D + y0_1070) - (Truthy(lo_1069) ? 6D : 0D)))), ((V)(6D)), ((V)(128D)), ((V)(14D)), ((V)(164D)), WH_30), Call(box_11, V.Undef, ((V)(0D)), ((V)((18D - (Truthy(lo_1069) ? 6D : 0D)))), ((V)(30D)), ((V)(134D)), ((V)(26D)), ((V)(114D)), GetC(P_1065, "a", ref _ic[365]), NewObj(3).Put("r", ((V)(14D))).Put("bev", ((V)(7D))).Put("soft", ((V)(1D))).V), Call(pillowY_19, V.Undef, ((V)(0D)), ((V)((41D - (Truthy(lo_1069) ? 6D : 0D)))), ((V)((-25D))), ((V)(134D)), ((V)(6D)), ((V)(16D)), Call(mix_22, V.Undef, GetC(P_1065, "a", ref _ic[366]), ((V)("#ffffff")), ((V)(0.55)))), Call(pillowY_19, V.Undef, ((V)((-30D))), ((V)((33D - (Truthy(lo_1069) ? 6D : 0D)))), ((V)((-60D))), ((V)(50D)), ((V)(12D)), ((V)(28D)), WH_30), Call(pillowY_19, V.Undef, ((V)(30D)), ((V)((33D - (Truthy(lo_1069) ? 6D : 0D)))), ((V)((-60D))), ((V)(50D)), ((V)(12D)), ((V)(28D)), WH_30));
if (SEqS(k_1058, "cot")) {
InvokeC(Arr(Arr(((V)((-44D))), ((V)(10D))), Arr(((V)(0D)), ((V)(40D))), Arr(((V)(44D)), ((V)(10D))), Arr(((V)((-22D))), ((V)(70D))), Arr(((V)(22D)), ((V)(70D))), Arr(((V)((-44D))), ((V)(60D))), Arr(((V)(44D)), ((V)(50D)))), "forEach", ref _ic[369], Fn((V _arrowThis1083, int _argc1071, V _a1073, V i_1077, V _a1075, V _a1076, V[] _rest1072) => {
V x_1080 = default;
V z_1082 = default;
{ V _t1078 = ListOf(_a1073);
{ V _t1079 = GetIdx(_t1078, 0D);
x_1080 = _t1079; }
{ V _t1081 = GetIdx(_t1078, 1D);
z_1082 = _t1081; }
}
return InvokeC(o_1067, "push", ref _ic[368], Call(box_11, V.Undef, x_1080, ((V)(44.2)), z_1082, ((V)(26D)), ((V)(0.6)), ((V)(22D)), GetIdx(Arr(GetC(P_1065, "b", ref _ic[367]), ((V)("#f2c255")), ((V)("#84b6c9")), ((V)("#e3946a"))), (ToNum(i_1077) % 4D)), NewObj(1).Put("r", ((V)(2D))).V));
}, 2, "", true));
}
if (SEqS(k_1058, "candy")) {
InvokeC(Arr(((V)((-50D))), ((V)((-25D))), ((V)(0D)), ((V)(25D)), ((V)(50D))), "forEach", ref _ic[371], Fn((V _arrowThis1092, int _argc1084, V x_1090, V i_1091, V _a1088, V _a1089, V[] _rest1085) => {
return InvokeC(o_1067, "push", ref _ic[370], Call(ball_14, V.Undef, x_1090, ((V)(20D)), ((V)((-92D))), ((V)((20D - (System.Math.Abs((ToNum(i_1091) - 2D)) * 2D)))), ((V)("#fffdf5")), NewObj(1).Put("sz", ((V)(0.6))).V));
}, 2, "", true));
InvokeSpread(o_1067, "push", new ArrBuilder().Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(30D)), ((V)(110D)), ((V)(90D)), ((V)(12D)))).V);
} else {
if (SEqS(k_1058, "royal")) {
InvokeC(o_1067, "push", ref _ic[373], Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-91D))), ((V)(140D)), ((V)(76D)), ((V)(10D)), GetC(P_1065, "a", ref _ic[372]), NewObj(2).Put("r", ((V)(40D))).Put("soft", ((V)(1D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(4D)), ((V)((-96.5))), ((V)(146D)), ((V)(82D)), ((V)(2D)), GOLD_27, NewObj(1).Put("r", ((V)(42D))).V), Call(jewel_42, V.Undef, ((V)(0D)), ((V)(86D)), ((V)((-93D))), ((V)(7D))));
InvokeC(Arr(Arr(((V)((-68D))), ((V)((-88D)))), Arr(((V)(68D)), ((V)((-88D)))), Arr(((V)((-68D))), ((V)(88D))), Arr(((V)(68D)), ((V)(88D)))), "forEach", ref _ic[375], Fn((V _arrowThis1104, int _argc1093, V _a1095, V _a1096, V _a1097, V _a1098, V[] _rest1094) => {
V x_1101 = default;
V z_1103 = default;
{ V _t1099 = ListOf(_a1095);
{ V _t1100 = GetIdx(_t1099, 0D);
x_1101 = _t1100; }
{ V _t1102 = GetIdx(_t1099, 1D);
z_1103 = _t1102; }
}
return InvokeC(o_1067, "push", ref _ic[374], Call(cyl_13, V.Undef, x_1101, ((V)(0D)), z_1103, ((V)(4D)), ((V)(168D)), GOLD_27, NewObj(1).Put("n", ((V)(10D))).V), Call(jewel_42, V.Undef, x_1101, ((V)(196D)), z_1103, ((V)(4D))));
}, 1, "", true));
InvokeSpread(o_1067, "push", new ArrBuilder().Add(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(166D)), ((V)((-88D))), ((V)(140D)), ((V)(5D)), ((V)(5D)), GOLD_27, NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(166D)), ((V)(88D)), ((V)(140D)), ((V)(5D)), ((V)(5D)), GOLD_27, NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)((-68D))), ((V)(166D)), ((V)(0D)), ((V)(5D)), ((V)(5D)), ((V)(176D)), GOLD_27, NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(68D)), ((V)(166D)), ((V)(0D)), ((V)(5D)), ((V)(5D)), ((V)(176D)), GOLD_27, NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(140D)), ((V)((-88D))), ((V)(136D)), ((V)(28D)), ((V)(4D)), GetC(P_1065, "a", ref _ic[376]), NewObj(2).Put("r", ((V)(10D))).Put("soft", ((V)(1D))).V)).Add(Call(slab_15, V.Undef, ((V)((-64D))), ((V)(40D)), ((V)((-84D))), ((V)(18D)), ((V)(126D)), ((V)(4D)), GetC(P_1065, "a", ref _ic[377]), NewObj(2).Put("r", ((V)(8D))).Put("soft", ((V)(1D))).V)).Add(Call(slab_15, V.Undef, ((V)(64D)), ((V)(40D)), ((V)((-84D))), ((V)(18D)), ((V)(126D)), ((V)(4D)), GetC(P_1065, "a", ref _ic[378]), NewObj(2).Put("r", ((V)(8D))).Put("soft", ((V)(1D))).V)).Spread(InvokeC(Arr(((V)((-48D))), ((V)((-16D))), ((V)(16D)), ((V)(48D))), "map", ref _ic[379], Fn((V _arrowThis1112, int _argc1105, V x_1111, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
return Call(ball_14, V.Undef, x_1111, ((V)(140D)), ((V)((-85D))), ((V)(3D)), GOLD_27, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).V);
} else {
if (SEqS(k_1058, "retro")) {
InvokeC(o_1067, "push", ref _ic[381], Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-91D))), ((V)(140D)), ((V)(70D)), ((V)(12D)), GetC(P_1065, "a", ref _ic[380]), NewObj(2).Put("r", ((V)(46D))).Put("soft", ((V)(1D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(50D)), ((V)((-84.6))), ((V)(110D)), ((V)(4D)), ((V)(1D)), CH_28, NewObj(1).Put("r", ((V)(2D))).V));
} else {
if (Truthy(lo_1069)) {
InvokeC(o_1067, "push", ref _ic[384], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-96D))), ((V)(156D)), ((V)(48D)), ((V)(8D)), GetC(P_1065, "w", ref _ic[382]), NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)((-84D))), ((V)(0D)), ((V)((-60D))), ((V)(30D)), ((V)(30D)), ((V)(40D)), GetC(P_1065, "w", ref _ic[383]), NewObj(1).Put("r", ((V)(3D))).V));
} else {
Invoke(o_1067, "push", Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-91D))), ((V)(136D)), ((V)(60D)), ((V)(10D)), GetC(P_1065, "w", ref _ic[385]), NewObj(2).Put("r", ((V)(30D))).Put("soft", ((V)(1D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(26D)), ((V)((-85.6))), ((V)(106D)), ((V)(32D)), ((V)(1.4)), GetC(P_1065, "wL", ref _ic[386]), NewObj(1).Put("r", ((V)(16D))).V), Call(cyl_13, V.Undef, ((V)((-70D))), ((V)(0D)), ((V)((-90D))), ((V)(6D)), ((V)(72D)), GetC(P_1065, "wD", ref _ic[387]), NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_13, V.Undef, ((V)(70D)), ((V)(0D)), ((V)((-90D))), ((V)(6D)), ((V)(72D)), GetC(P_1065, "wD", ref _ic[388]), NewObj(1).Put("n", ((V)(12D))).V), Call(ball_14, V.Undef, ((V)((-70D))), ((V)(72D)), ((V)((-90D))), ((V)(7D)), GetC(P_1065, "wD", ref _ic[389])), Call(ball_14, V.Undef, ((V)(70D)), ((V)(72D)), ((V)((-90D))), ((V)(7D)), GetC(P_1065, "wD", ref _ic[390])));
}
}
}
}
if ((!(Truthy(lo_1069)) && !SEqS(k_1058, "royal"))) {
InvokeC(o_1067, "push", ref _ic[391], Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(90D)), ((V)(140D)), ((V)(30D)), ((V)(8D)), fr_1068, NewObj(2).Put("r", ((V)(10D))).Put("soft", ((V)(1D))).V));
}
return o_1067;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "bed", true)).Put("nightstand", Fn((V _arrowThis1120, int _argc1113, V S_1119, V _a1116, V _a1117, V _a1118, V[] _rest1114) => {
return NewObj(5).Put("w", ((V)(48D))).Put("d", ((V)(42D))).Put("act", ((V)("lights"))).Put("glow", Fn((V _arrowThis1128, int _argc1121, V v_1127, V _a1124, V _a1125, V _a1126, V[] _rest1122) => {
return (SEqS(v_1127, "on") ? NewObj(2).Put("y", ((V)(72D))).Put("r", ((V)(70D))).V : V.Null);
}, 1, "glow", true)).Put("build", Fn((V _arrowThis1137, int _argc1129, V P_1135, V v_1136, V _a1133, V _a1134, V[] _rest1130) => {
V k_1138 = default;
V on_1139 = default;
V o_1140 = default;
V c_1141 = default;
double lg_1142 = 0;
double y0_1143 = 0;
double ty_1144 = 0;
k_1138 = GetC(S_1119, "k", ref _ic[392]);
on_1139 = (SEqS(v_1136, "on") ? V.True : V.False);
o_1140 = Arr();
if (SEqS(k_1138, "junk")) {
InvokeSpread(o_1140, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-19D))), ((V)(46D)), ((V)(46D)), ((V)(4D)), Call(shade_23, V.Undef, OLD_33, ((V)(0.85))))).Add(Call(box_11, V.Undef, ((V)((-21D))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)(40D)), OLD_33)).Add(Call(box_11, V.Undef, ((V)(21D)), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)(40D)), OLD_33)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(46D)), ((V)(4D)), ((V)(40D)), OLD_33)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(46D)), ((V)(4D)), ((V)(40D)), OLD_33)).Spread(Call(book_44, V.Undef, ((V)((-2D))), ((V)(4D)), ((V)((-2D))), Arr(((V)("#8fa8a0")), ((V)("#c9a85a"))))).Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(46D)), ((V)(0D)), ((V)(9D)), ((V)(2D)), TIN_32, NewObj(1).Put("n", ((V)(10D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(48D)), ((V)(0D)), ((V)(4D)), ((V)(12D)), CR_29, NewObj(1).Put("n", ((V)(10D))).V)).V);
if (Truthy(on_1139)) {
InvokeSpread(o_1140, "push", new ArrBuilder().Spread(Call(flame_45, V.Undef, ((V)((-6D))), ((V)(60D)), ((V)(0D)))).V);
}
return o_1140;
}
c_1141 = (SEqS(k_1138, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_1138, "candy") ? GetC(P_1135, "a", ref _ic[393]) : GetC(P_1135, "w", ref _ic[394])));
lg_1142 = (((!SEqS(k_1138, "cot") && !SEqS(k_1138, "royal")) && !SEqS(k_1138, "mod")) ? 0D : 8D);
y0_1143 = (SEqS(k_1138, "mod") ? 14D : lg_1142);
if (SEqS(k_1138, "mod")) {
InvokeC(o_1140, "push", ref _ic[395], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(14D)), DK_31, NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(2D)), DK_31));
} else {
if (NumTruthy(lg_1142)) {
InvokeSpread(o_1140, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_1119, P_1135, ((V)(18D)), ((V)(14D)), ((V)(lg_1142)), ((V)(3D)))).V);
}
}
InvokeC(o_1140, "push", ref _ic[396], Call(box_11, V.Undef, ((V)(0D)), ((V)(y0_1143)), ((V)(0D)), ((V)(48D)), ((V)((SEqS(k_1138, "mod") ? 32D : 40D))), ((V)(42D)), c_1141, NewObj(2).Put("r", ((V)((SEqS(k_1138, "candy") ? 12D : 5D)))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)((y0_1143 + 20D))), ((V)(21D)), ((V)(40D)), ((V)((SEqS(k_1138, "mod") ? 8D : 14D))), ((V)(1.2)), Call(mix_22, V.Undef, c_1141, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("r", ((V)(3D))).V), Call(knob_43, V.Undef, S_1119, ((V)(0D)), ((V)((y0_1143 + 25D))), ((V)(21.8))));
if (!SEqS(k_1138, "mod")) {
InvokeC(o_1140, "push", ref _ic[397], Call(box_11, V.Undef, ((V)(0D)), ((V)((y0_1143 + 4D))), ((V)(21D)), ((V)(40D)), ((V)(14D)), ((V)(1.2)), Call(mix_22, V.Undef, c_1141, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("r", ((V)(3D))).V), Call(knob_43, V.Undef, S_1119, ((V)(0D)), ((V)((y0_1143 + 9D))), ((V)(21.8))));
}
ty_1144 = (y0_1143 + (SEqS(k_1138, "mod") ? 32D : 40D));
if (SEqS(k_1138, "candy")) {
InvokeSpread(o_1140, "push", new ArrBuilder().Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(ty_1144)), ((V)(21D)), ((V)(40D)), GetC(P_1135, "b", ref _ic[398]), ((V)(4D)))).Add(Call(ball_14, V.Undef, ((V)((-6D))), ((V)(ty_1144)), ((V)((-4D))), ((V)(10D)), GetC(P_1135, "b", ref _ic[399]), NewObj(1).Put("sy", ((V)(0.6))).V)).Add(Call(ball_14, V.Undef, ((V)((-6D))), ((V)((ty_1144 + 10D))), ((V)((-4D))), ((V)(4D)), ((V)("#e2554a")))).V);
}
if (SEqS(k_1138, "royal")) {
InvokeSpread(o_1140, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)((ty_1144 - 2D))), ((V)(0D)), ((V)(50D)), ((V)(3D)), ((V)(44D)), GOLD_27, NewObj(1).Put("r", ((V)(5D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(ty_1144)), ((V)((-4D))), ((V)(7D)), ((V)(3D)), GOLD_27)).Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)((ty_1144 + 3D))), ((V)((-4D))), ((V)(2D)), ((V)(10D)), GOLD_27, NewObj(1).Put("n", ((V)(8D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)((ty_1144 + 13D))), ((V)((-4D))), ((V)(3D)), ((V)(10D)), CR_29, NewObj(1).Put("n", ((V)(8D))).V)).Spread((Truthy(on_1139) ? Call(flame_45, V.Undef, ((V)((-6D))), ((V)((ty_1144 + 23D))), ((V)((-4D)))) : Arr())).V);
} else {
if (!SEqS(k_1138, "candy")) {
InvokeC(o_1140, "push", ref _ic[403], Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(ty_1144)), ((V)((-4D))), ((V)(8D)), ((V)(3D)), (SEqS(k_1138, "retro") ? CH_28 : GetC(P_1135, "b", ref _ic[400]))), Call(cyl_13, V.Undef, ((V)((-6D))), ((V)((ty_1144 + 3D))), ((V)((-4D))), ((V)(2D)), ((V)(14D)), (SEqS(k_1138, "retro") ? CH_28 : GetC(P_1135, "wD", ref _ic[401])), NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)((-6D))), ((V)((ty_1144 + 14D))), ((V)((-4D))), ((V)((SEqS(k_1138, "retro") ? 10D : 14D))), ((V)(16D)), (Truthy(on_1139) ? ((V)("#fff1a8")) : (SEqS(k_1138, "retro") ? GetC(P_1135, "a", ref _ic[402]) : ((V)("#fff4cc")))), (SEqS(k_1138, "retro") ? NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.7))))).Put("emit", on_1139).V : NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(16D)), ((V)(5D))))).Put("emit", on_1139).V)));
} else {
if (Truthy(on_1139)) {
InvokeC(o_1140, "push", ref _ic[404], Call(ball_14, V.Undef, ((V)((-6D))), ((V)((ty_1144 + 6D))), ((V)((-4D))), ((V)(6D)), ((V)("#fff1a8")), NewObj(1).Put("emit", ((V)(1D))).V));
}
}
}
return o_1140;
return default;
}, 2, "build", true)).V;
}, 1, "nightstand", true)).Put("wardrobe", Fn((V _arrowThis1152, int _argc1145, V S_1151, V _a1148, V _a1149, V _a1150, V[] _rest1146) => {
return NewObj(3).Put("w", ((V)(106D))).Put("d", ((V)(54D))).Put("build", Fn((V _arrowThis1160, int _argc1153, V P_1159, V _a1156, V _a1157, V _a1158, V[] _rest1154) => {
V k_1161 = default;
V o_1162 = default;
V c_1163 = default;
V dL_1164 = default;
double y0_1165 = 0;
k_1161 = GetC(S_1151, "k", ref _ic[405]);
o_1162 = Arr();
c_1163 = (SEqS(k_1161, "junk") ? OLD2_34 : (SEqS(k_1161, "royal") ? ((V)("#f4f1ea")) : ((SEqS(k_1161, "candy") || SEqS(k_1161, "retro")) ? GetC(P_1159, "a", ref _ic[406]) : GetC(P_1159, "w", ref _ic[407]))));
dL_1164 = Call(mix_22, V.Undef, c_1163, ((V)("#ffffff")), ((V)(0.25)));
if (SEqS(k_1161, "mod")) {
Invoke(o_1162, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(104D)), ((V)(156D)), ((V)(52D)), c_1163, NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)((-24D))), ((V)(6D)), ((V)(26.6)), ((V)(52D)), ((V)(146D)), ((V)(1.2)), dL_1164, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(24D)), ((V)(6D)), ((V)(27.8)), ((V)(52D)), ((V)(146D)), ((V)(1.2)), Call(mix_22, V.Undef, c_1163, ((V)("#ffffff")), ((V)(0.1))), NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)((-4D))), ((V)(60D)), ((V)(27.6)), ((V)(2D)), ((V)(40D)), ((V)(1.4)), DK_31), Call(box_11, V.Undef, ((V)(4D)), ((V)(60D)), ((V)(28.8)), ((V)(2D)), ((V)(40D)), ((V)(1.4)), DK_31));
return o_1162;
}
if (!SEqS(k_1161, "junk")) {
InvokeSpread(o_1162, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_1151, P_1159, ((V)(42D)), ((V)(18D)), ((V)(6D)), ((V)(3D)))).V);
}
y0_1165 = (SEqS(k_1161, "junk") ? 0D : 6D);
InvokeC(o_1162, "push", ref _ic[408], ((SEqS(k_1161, "candy") || SEqS(k_1161, "retro")) ? Call(slab_15, V.Undef, ((V)(0D)), ((V)(y0_1165)), ((V)(0D)), ((V)(100D)), ((V)(152D)), ((V)(50D)), c_1163, NewObj(2).Put("r", ((V)(40D))).Put("rb", ((V)(6D))).V) : Call(box_11, V.Undef, ((V)(0D)), ((V)(y0_1165)), ((V)(0D)), ((V)(100D)), ((V)(152D)), ((V)(50D)), c_1163, NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(3D))).V)));
if (SEqS(k_1161, "junk")) {
Invoke(o_1162, "push", Call(box_11, V.Undef, ((V)((-25D))), ((V)(8D)), ((V)(25.3)), ((V)(46D)), ((V)(136D)), ((V)(1.2)), dL_1164, NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(30D)), ((V)(8D)), ((V)(34D)), ((V)(44D)), ((V)(136D)), ((V)(2D)), dL_1164, NewObj(2).Put("r", ((V)(4D))).Put("yaw", ((V)((-0.45)))).V), Call(patch_41, V.Undef, ((V)((-30D))), ((V)(100D)), ((V)(26.2)), ((V)(14D)), ((V)(12D)), ((V)("#8fa8a0"))), Call(patch_41, V.Undef, ((V)((-20D))), ((V)(30D)), ((V)(26.2)), ((V)(10D)), ((V)(10D)), ((V)("#c9a85a"))), Call(ball_14, V.Undef, ((V)((-5D))), ((V)(76D)), ((V)(26D)), ((V)(2.6)), ((V)("#8a8f94")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(152D)), ((V)(0D)), ((V)(104D)), ((V)(6D)), ((V)(54D)), Call(shade_23, V.Undef, c_1163, ((V)(0.85))), NewObj(1).Put("r", ((V)(3D))).V));
} else {
InvokeC(o_1162, "push", ref _ic[409], Call(box_11, V.Undef, ((V)((-25D))), ((V)((y0_1165 + 8D))), ((V)(25.3)), ((V)(46D)), ((V)(((SEqS(k_1161, "candy") || SEqS(k_1161, "retro")) ? 116D : 136D))), ((V)(1.2)), dL_1164, NewObj(1).Put("r", ((V)((SEqS(k_1161, "candy") ? 16D : 4D)))).V), Call(box_11, V.Undef, ((V)(25D)), ((V)((y0_1165 + 8D))), ((V)(25.3)), ((V)(46D)), ((V)(((SEqS(k_1161, "candy") || SEqS(k_1161, "retro")) ? 116D : 136D))), ((V)(1.2)), dL_1164, NewObj(1).Put("r", ((V)((SEqS(k_1161, "candy") ? 16D : 4D)))).V), Call(knob_43, V.Undef, S_1151, ((V)((-5D))), ((V)((y0_1165 + 74D))), ((V)(26D)), ((V)(2.8))), Call(knob_43, V.Undef, S_1151, ((V)(5D)), ((V)((y0_1165 + 74D))), ((V)(26D)), ((V)(2.8))));
if ((!SEqS(k_1161, "candy") && !SEqS(k_1161, "retro"))) {
InvokeC(o_1162, "push", ref _ic[410], Call(box_11, V.Undef, ((V)(0D)), ((V)((y0_1165 + 152D))), ((V)(0D)), ((V)(106D)), ((V)(8D)), ((V)(54D)), (SEqS(k_1161, "royal") ? GOLD_27 : Call(shade_23, V.Undef, c_1163, ((V)(0.85)))), NewObj(1).Put("r", ((V)(4D))).V));
}
}
if (SEqS(k_1161, "candy")) {
InvokeSpread(o_1162, "push", new ArrBuilder().Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)((y0_1165 + 150D))), ((V)(22D)), ((V)(80D)), GetC(P_1159, "b", ref _ic[411]), ((V)(6D)))).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)((y0_1165 + 154D))), ((V)(0D)), ((V)(50D)), ((V)(30D)), ((V)(6D)))).V);
}
if (SEqS(k_1161, "royal")) {
Invoke(o_1162, "push", Call(jewel_42, V.Undef, ((V)(0D)), ((V)((y0_1165 + 160D))), ((V)(0D)), ((V)(8D))), Call(jewel_42, V.Undef, ((V)((-48D))), ((V)((y0_1165 + 160D))), ((V)(0D)), ((V)(4D))), Call(jewel_42, V.Undef, ((V)(48D)), ((V)((y0_1165 + 160D))), ((V)(0D)), ((V)(4D))), Call(box_11, V.Undef, ((V)((-25D))), ((V)((y0_1165 + 70D))), ((V)(26D)), ((V)(30D)), ((V)(30D)), ((V)(0.6)), GOLD_27, NewObj(1).Put("r", ((V)(12D))).V), Call(box_11, V.Undef, ((V)(25D)), ((V)((y0_1165 + 70D))), ((V)(26D)), ((V)(30D)), ((V)(30D)), ((V)(0.6)), GOLD_27, NewObj(1).Put("r", ((V)(12D))).V));
}
if (SEqS(k_1161, "retro")) {
InvokeC(o_1162, "push", ref _ic[412], Call(box_11, V.Undef, ((V)(0D)), ((V)((y0_1165 + 20D))), ((V)(25.4)), ((V)(96D)), ((V)(3D)), ((V)(0.8)), CH_28));
}
return o_1162;
return default;
}, 1, "build", true)).V;
}, 1, "wardrobe", true)).Put("dresser", Fn((V _arrowThis1173, int _argc1166, V S_1172, V _a1169, V _a1170, V _a1171, V[] _rest1167) => {
return NewObj(3).Put("w", ((V)(104D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis1181, int _argc1174, V P_1180, V _a1177, V _a1178, V _a1179, V[] _rest1175) => {
V k_1182 = default;
V c_1183 = default;
V low_1184 = default;
double H_1185 = 0;
V o_1186 = default;
double y0_1187 = 0;
double n_1188 = 0;
double ty_1189 = 0;
k_1182 = GetC(S_1172, "k", ref _ic[413]);
c_1183 = (SEqS(k_1182, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_1182, "candy") ? GetC(P_1180, "a", ref _ic[414]) : GetC(P_1180, "w", ref _ic[415])));
low_1184 = (SEqS(k_1182, "mod") ? V.True : V.False);
H_1185 = (Truthy(low_1184) ? 40D : 60D);
o_1186 = Arr();
if (!(Truthy(low_1184))) {
InvokeSpread(o_1186, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_1172, P_1180, ((V)(44D)), ((V)(16D)), ((V)(6D)), ((V)(3D)))).V);
} else {
InvokeSpread(o_1186, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_1172, P_1180, ((V)(44D)), ((V)(16D)), ((V)(14D)), ((V)(3D)))).V);
}
y0_1187 = (Truthy(low_1184) ? 14D : 6D);
InvokeC(o_1186, "push", ref _ic[416], Call(box_11, V.Undef, ((V)(0D)), ((V)(y0_1187)), ((V)(0D)), ((V)(104D)), ((V)(H_1185)), ((V)(46D)), c_1183, NewObj(2).Put("r", ((V)((SEqS(k_1182, "candy") ? 12D : 5D)))).Put("bev", ((V)(2D))).V));
n_1188 = (Truthy(low_1184) ? 2D : 3D);
{
double i_1190 = 0;
i_1190 = 0D;
while (true) {
if (!((i_1190 < n_1188))) break;
double hh_1192 = 0;
hh_1192 = ((H_1185 - 8D) / n_1188);
InvokeC(o_1186, "push", ref _ic[417], Call(box_11, V.Undef, ((V)(0D)), ((V)(((y0_1187 + 4D) + (i_1190 * hh_1192)))), ((V)(23.2)), ((V)(94D)), ((V)((hh_1192 - 4D))), ((V)(1.2)), Call(mix_22, V.Undef, c_1183, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("r", ((V)(3D))).V), Call(knob_43, V.Undef, S_1172, ((V)((-24D))), ((V)(((((y0_1187 + 4D) + (i_1190 * hh_1192)) + (hh_1192 / 2D)) - 2D))), ((V)(24D))), Call(knob_43, V.Undef, S_1172, ((V)(24D)), ((V)(((((y0_1187 + 4D) + (i_1190 * hh_1192)) + (hh_1192 / 2D)) - 2D))), ((V)(24D))));
i_1190++;
}
}
ty_1189 = (y0_1187 + H_1185);
InvokeC(o_1186, "push", ref _ic[418], Call(box_11, V.Undef, ((V)(0D)), ((V)((ty_1189 - 2D))), ((V)(0D)), ((V)(106D)), ((V)(4D)), ((V)(48D)), (SEqS(k_1182, "royal") ? GOLD_27 : Call(shade_23, V.Undef, c_1183, ((V)(0.9)))), NewObj(1).Put("r", ((V)(4D))).V));
if (!(Truthy(low_1184))) {
InvokeC(o_1186, "push", ref _ic[422], Call(disc_18, V.Undef, ((V)(0D)), ((V)((ty_1189 + 26D))), ((V)((-18D))), ((V)(22D)), ((V)(3D)), (SEqS(k_1182, "royal") ? GOLD_27 : (SEqS(k_1182, "candy") ? GetC(P_1180, "b", ref _ic[419]) : GetC(P_1180, "wD", ref _ic[420])))), Call(disc_18, V.Undef, ((V)(0D)), ((V)((ty_1189 + 26D))), ((V)((-15D))), ((V)(18D)), ((V)(0.6)), ((V)("#cfe6ee"))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(ty_1189)), ((V)((-18D))), ((V)(6D)), ((V)(6D)), (SEqS(k_1182, "royal") ? GOLD_27 : GetC(P_1180, "wD", ref _ic[421]))));
}
InvokeC(o_1186, "push", ref _ic[425], Call(cyl_13, V.Undef, ((V)(32D)), ((V)((ty_1189 + 2D))), ((V)(4D)), ((V)(6D)), ((V)(12D)), (SEqS(k_1182, "candy") ? GetC(P_1180, "b", ref _ic[423]) : CR_29), NewObj(1).Put("n", ((V)(10D))).V), Call(ball_14, V.Undef, ((V)((-30D))), ((V)((ty_1189 + 2D))), ((V)(6D)), ((V)(5D)), (SEqS(k_1182, "candy") ? GetIdx(NE_26, 3D) : GetC(P_1180, "b", ref _ic[424]))));
if (SEqS(k_1182, "candy")) {
InvokeSpread(o_1186, "push", new ArrBuilder().Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(ty_1189)), ((V)(23D)), ((V)(90D)), GetC(P_1180, "b", ref _ic[426]), ((V)(6D)))).V);
}
if (SEqS(k_1182, "royal")) {
InvokeC(o_1186, "push", ref _ic[427], Call(jewel_42, V.Undef, ((V)(0D)), ((V)((ty_1189 + 50D))), ((V)((-18D))), ((V)(5D))));
}
return o_1186;
return default;
}, 1, "build", true)).V;
}, 1, "dresser", true)).Put("desk", Fn((V _arrowThis1200, int _argc1193, V S_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
return NewObj(5).Put("w", ((V)(116D))).Put("d", ((V)(58D))).Put("act", ((V)("play"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(50D))).V).Put("build", Fn((V _arrowThis1208, int _argc1201, V P_1207, V _a1204, V _a1205, V _a1206, V[] _rest1202) => {
V k_1209 = default;
V c_1210 = default;
V o_1211 = default;
k_1209 = GetC(S_1199, "k", ref _ic[428]);
c_1210 = (SEqS(k_1209, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_1209, "candy") ? GetC(P_1207, "a", ref _ic[429]) : GetC(P_1207, "w", ref _ic[430])));
o_1211 = Arr();
if (SEqS(k_1209, "retro")) {
Invoke(o_1211, "push", Call(cyl_13, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(4D)), CH_28, NewObj(1).Put("rz", ((V)(16D))).V), Call(cyl_13, V.Undef, ((V)((-34D))), ((V)(4D)), ((V)(0D)), ((V)(4D)), ((V)(44D)), CH_28, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)(34D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(4D)), CH_28, NewObj(1).Put("rz", ((V)(16D))).V), Call(cyl_13, V.Undef, ((V)(34D)), ((V)(4D)), ((V)(0D)), ((V)(4D)), ((V)(44D)), CH_28, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(58D)), ((V)(6D)), GetC(P_1207, "a", ref _ic[431]), NewObj(2).Put("rz", ((V)(29D))).Put("n", ((V)(22D))).V));
} else {
InvokeSpread(o_1211, "push", new ArrBuilder().Spread(Call(legs_38, V.Undef, S_1199, P_1207, ((V)(50D)), ((V)(22D)), ((V)(48D)), ((V)(3.5)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(116D)), ((V)(6D)), ((V)(58D)), c_1210, NewObj(2).Put("r", ((V)((SEqS(k_1209, "candy") ? 14D : 4D)))).Put("bev", ((V)(2D))).V)).V);
if (!SEqS(k_1209, "mod")) {
InvokeC(o_1211, "push", ref _ic[432], Call(box_11, V.Undef, ((V)((-34D))), ((V)(30D)), ((V)(2D)), ((V)(44D)), ((V)(18D)), ((V)(52D)), c_1210, NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)((-34D))), ((V)(33D)), ((V)(28.2)), ((V)(38D)), ((V)(12D)), ((V)(1D)), Call(mix_22, V.Undef, c_1210, ((V)("#ffffff")), ((V)(0.3))), NewObj(1).Put("r", ((V)(3D))).V), Call(knob_43, V.Undef, S_1199, ((V)((-34D))), ((V)(38D)), ((V)(29D))));
}
}
InvokeSpread(o_1211, "push", new ArrBuilder().Spread(Call(book_44, V.Undef, ((V)(28D)), ((V)(54D)), ((V)(6D)), Arr((SEq(GetC(P_1207, "b", ref _ic[434]), CR_29) ? ((V)("#84b6c9")) : GetC(P_1207, "b", ref _ic[433])), CR_29))).Add(Call(cyl_13, V.Undef, ((V)((-36D))), ((V)(54D)), ((V)((-14D))), ((V)(7D)), ((V)(3D)), (SEqS(k_1209, "mod") ? DK_31 : GetC(P_1207, "b", ref _ic[435])))).Add(Call(cyl_13, V.Undef, ((V)((-36D))), ((V)(57D)), ((V)((-14D))), ((V)(1.6)), ((V)(22D)), (SEqS(k_1209, "mod") ? DK_31 : CH_28), NewObj(1).Put("n", ((V)(6D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-30D))), ((V)(76D)), ((V)((-14D))), ((V)(9D)), ((V)(8D)), (SEqS(k_1209, "mod") ? DK_31 : GetC(P_1207, "b", ref _ic[436])), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.5))))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(54D)), ((V)((-10D))), ((V)(30D)), ((V)(2D)), ((V)(22D)), CR_29, NewObj(1).Put("r", ((V)(1D))).V)).Add(Call(cyl_13, V.Undef, ((V)(10D)), ((V)(54D)), ((V)((-16D))), ((V)(3D)), ((V)(10D)), ((V)("#e3946a")), NewObj(1).Put("n", ((V)(6D))).V)).V);
if (SEqS(k_1209, "candy")) {
InvokeSpread(o_1211, "push", new ArrBuilder().Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(29D)), ((V)(100D)), GetC(P_1207, "b", ref _ic[437]), ((V)(7D)))).V);
}
if (SEqS(k_1209, "royal")) {
InvokeC(o_1211, "push", ref _ic[438], Call(box_11, V.Undef, ((V)(0D)), ((V)(47D)), ((V)(0D)), ((V)(118D)), ((V)(2D)), ((V)(60D)), GOLD_27, NewObj(1).Put("r", ((V)(4D))).V), Call(jewel_42, V.Undef, ((V)((-36D))), ((V)(84D)), ((V)((-14D))), ((V)(3D))));
}
return o_1211;
return default;
}, 1, "build", true)).V;
}, 1, "desk", true)).Put("chest", Fn((V _arrowThis1219, int _argc1212, V S_1218, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
return NewObj(5).Put("w", ((V)(94D))).Put("d", ((V)(58D))).Put("act", ((V)("play"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(54D))).V).Put("build", Fn((V _arrowThis1227, int _argc1220, V P_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
return new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(90D)), ((V)(44D)), ((V)(54D)), GetC(P_1226, "w", ref _ic[439]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(94D)), ((V)(10D)), ((V)(58D)), GetC(P_1226, "a", ref _ic[440]), NewObj(2).Put("r", ((V)(8D))).Put("bev", ((V)(3D))).V)).Spread(InvokeC(Arr(Arr(((V)((-30D))), ((V)(10D))), Arr(((V)(0D)), ((V)(40D))), Arr(((V)(30D)), ((V)(20D)))), "map", ref _ic[442], Fn((V _arrowThis1240, int _argc1228, V _a1230, V i_1234, V _a1232, V _a1233, V[] _rest1229) => {
V x_1237 = default;
V z_1239 = default;
{ V _t1235 = ListOf(_a1230);
{ V _t1236 = GetIdx(_t1235, 0D);
x_1237 = _t1236; }
{ V _t1238 = GetIdx(_t1235, 1D);
z_1239 = _t1238; }
}
return Call(box_11, V.Undef, x_1237, ((V)(54D)), ((V)((ToNum(z_1239) - 28D))), ((V)(22D)), ((V)(0.6)), ((V)(18D)), GetK(Arr(GetC(P_1226, "b", ref _ic[441]), ((V)("#f2c255")), ((V)("#84b6c9"))), i_1234), NewObj(1).Put("r", ((V)(2D))).V);
}, 2, "", true))).Add(Call(ball_14, V.Undef, ((V)((-18D))), ((V)(50D)), ((V)((-8D))), ((V)(11D)), ((V)("#c98d58")))).Add(Call(ball_14, V.Undef, ((V)((-26D))), ((V)(68D)), ((V)((-8D))), ((V)(4D)), ((V)("#c98d58")))).Add(Call(ball_14, V.Undef, ((V)((-10D))), ((V)(68D)), ((V)((-8D))), ((V)(4D)), ((V)("#c98d58")))).Add(Call(ball_14, V.Undef, ((V)(22D)), ((V)(54D)), ((V)(0D)), ((V)(8D)), ((V)("#e3946a")))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(27.2)), ((V)(26D)), ((V)(10D)), ((V)(1D)), GetC(P_1226, "b", ref _ic[443]), NewObj(1).Put("r", ((V)(3D))).V)).V;
}, 1, "build", true)).V;
}, 1, "chest", true)).Put("swing", Fn((V _arrowThis1248, int _argc1241, V S_1247, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
V k_1249 = default;
k_1249 = GetC(S_1247, "k", ref _ic[444]);
return NewObj(7).Put("w", ((V)(184D))).Put("d", ((V)(56D))).Put("act", ((V)("swing"))).Put("anim", ((V)("swing"))).Put("pivot", Arr(((V)(0D)), ((V)(146D)), ((V)(0D)))).Put("seats", Arr(NewObj(4).Put("x", ((V)(0D))).Put("z", ((V)(0D))).Put("h", ((V)((SEqS(k_1249, "junk") ? 36D : 42D)))).Put("k", ((V)("swing"))).V)).Put("build", Fn((V _arrowThis1257, int _argc1250, V P_1256, V _a1253, V _a1254, V _a1255, V[] _rest1251) => {
V fc_1258 = default;
V o_1259 = default;
fc_1258 = (SEqS(k_1249, "junk") ? OLD_33 : (SEqS(k_1249, "royal") ? GOLD_27 : (SEqS(k_1249, "candy") ? WH_30 : (SEqS(k_1249, "retro") ? CH_28 : ((V)("#a86b36"))))));
o_1259 = Arr();
InvokeC(Arr(((V)((-80D))), ((V)(80D))), "forEach", ref _ic[447], Fn((V _arrowThis1267, int _argc1260, V x_1266, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
return InvokeC(Arr(((V)((-20D))), ((V)(20D))), "forEach", ref _ic[446], Fn((V _arrowThis1275, int _argc1268, V z_1274, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
return InvokeC(o_1259, "push", ref _ic[445], Call(cyl_13, V.Undef, x_1266, ((V)(0D)), z_1274, ((V)(4D)), ((V)(148D)), fc_1258, NewObj(1).Put("n", ((V)(8D))).V));
}, 1, "", true));
}, 1, "", true));
if (SEqS(k_1249, "candy")) {
InvokeC(Arr(((V)((-80D))), ((V)(80D))), "forEach", ref _ic[451], Fn((V _arrowThis1283, int _argc1276, V x_1282, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
return InvokeC(Arr(((V)((-20D))), ((V)(20D))), "forEach", ref _ic[450], Fn((V _arrowThis1291, int _argc1284, V z_1290, V _a1287, V _a1288, V _a1289, V[] _rest1285) => {
return InvokeC(Arr(((V)(20D)), ((V)(50D)), ((V)(80D)), ((V)(110D)), ((V)(140D))), "forEach", ref _ic[449], Fn((V _arrowThis1299, int _argc1292, V y_1298, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
return InvokeC(o_1259, "push", ref _ic[448], Call(cyl_13, V.Undef, x_1282, y_1298, z_1290, ((V)(4.4)), ((V)(7D)), ((V)("#e2554a")), NewObj(1).Put("n", ((V)(8D))).V));
}, 1, "", true));
}, 1, "", true));
}, 1, "", true));
}
InvokeC(o_1259, "push", ref _ic[454], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(146D)), ((V)((-20D))), ((V)(172D)), ((V)(6D)), ((V)(6D)), fc_1258, NewObj(1).Put("r", ((V)(2D))).V), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(146D)), ((V)(20D)), ((V)(172D)), ((V)(6D)), ((V)(6D)), fc_1258, NewObj(1).Put("r", ((V)(2D))).V), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(148D)), ((V)(0D)), ((V)(184D)), ((V)(9D)), ((V)(46D)), (SEqS(k_1249, "junk") ? OLD2_34 : (SEqS(k_1249, "royal") ? GetC(P_1256, "a", ref _ic[452]) : (SEqS(k_1249, "candy") ? GetC(P_1256, "a", ref _ic[453]) : ((V)("#c98d58"))))), NewObj(1).Put("r", ((V)(4D))).V));
if (SEqS(k_1249, "royal")) {
InvokeC(o_1259, "push", ref _ic[455], Call(jewel_42, V.Undef, ((V)((-80D))), ((V)(157D)), ((V)(0D)), ((V)(6D))), Call(jewel_42, V.Undef, ((V)(80D)), ((V)(157D)), ((V)(0D)), ((V)(6D))));
}
if (SEqS(k_1249, "junk")) {
InvokeSpread(o_1259, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(1.6)), ((V)(106D)), ((V)("#8a6a3e")), NewObj(2).Put("n", ((V)(6D))).Put("part", ((V)(1D))).V)).Spread(Call(quarters_21, V.Undef, Fn((V _arrowThis1308, int _argc1300, V a0_1306, V a1_1307, V _a1304, V _a1305, V[] _rest1301) => {
return Call(arcW_17, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(24D)), ((V)(24D)), ((V)(9D)), ((V)(12D)), a0_1306, a1_1307, ((V)("#3b3b3b")), NewObj(1).Put("part", ((V)(1D))).V);
}, 2, "", true))).V);
} else {
InvokeC(o_1259, "push", ref _ic[457], Call(cyl_13, V.Undef, ((V)((-18D))), ((V)(40D)), ((V)(0D)), ((V)(1.4)), ((V)(106D)), (SEqS(k_1249, "royal") ? GOLD_27 : ((V)("#8a6a3e"))), NewObj(2).Put("n", ((V)(6D))).Put("part", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)(18D)), ((V)(40D)), ((V)(0D)), ((V)(1.4)), ((V)(106D)), (SEqS(k_1249, "royal") ? GOLD_27 : ((V)("#8a6a3e"))), NewObj(2).Put("n", ((V)(6D))).Put("part", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(50D)), ((V)(6D)), ((V)(24D)), GetC(P_1256, "a", ref _ic[456]), NewObj(2).Put("r", ((V)(4D))).Put("part", ((V)(1D))).V));
}
return o_1259;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "swing", true)).Put("sandbox", Fn((V _arrowThis1316, int _argc1309, V S_1315, V _a1312, V _a1313, V _a1314, V[] _rest1310) => {
return NewObj(6).Put("w", ((V)(132D))).Put("d", ((V)(100D))).Put("act", ((V)("dig"))).Put("inside", Arr(((V)(0D)), ((V)(10D)), ((V)(0D)))).Put("use", NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(0D))).Put("inside", ((V)(1D))).V).Put("build", Fn((V _arrowThis1324, int _argc1317, V P_1323, V _a1320, V _a1321, V _a1322, V[] _rest1318) => {
V k_1325 = default;
V fc_1326 = default;
V sand_1327 = default;
V o_1328 = default;
k_1325 = GetC(S_1315, "k", ref _ic[458]);
fc_1326 = (SEqS(k_1325, "junk") ? OLD_33 : (SEqS(k_1325, "candy") ? GetC(P_1323, "a", ref _ic[459]) : GetC(P_1323, "w", ref _ic[460])));
sand_1327 = ((V)((SEqS(k_1325, "candy") ? "#fff1c8" : "#f3dca0")));
o_1328 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(116D)), ((V)(12D)), ((V)(84D)), sand_1327, NewObj(1).Put("r", ((V)(4D))).V), Call(ball_14, V.Undef, ((V)((-24D))), ((V)(12D)), ((V)((-12D))), ((V)(18D)), Call(shade_23, V.Undef, sand_1327, ((V)(0.94))), NewObj(1).Put("sy", ((V)(0.35))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-46D))), ((V)(132D)), ((V)(16D)), ((V)(8D)), fc_1326, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)((-62D))), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(16D)), ((V)(84D)), fc_1326, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(62D)), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(16D)), ((V)(84D)), fc_1326, NewObj(1).Put("r", ((V)(2D))).V));
if (SEqS(k_1325, "junk")) {
InvokeC(o_1328, "push", ref _ic[461], Call(box_11, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(46D)), ((V)(64D)), ((V)(16D)), ((V)(8D)), fc_1326, NewObj(1).Put("r", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(50D)), ((V)(40D)), ((V)(12D)), ((V)(8D)), OLD2_34, NewObj(2).Put("r", ((V)(2D))).Put("yaw", ((V)(0.2))).V), Call(ball_14, V.Undef, ((V)(56D)), ((V)(12D)), ((V)((-40D))), ((V)(7D)), ((V)("#8fc176")), NewObj(1).Put("sy", ((V)(1.4))).V), Call(ball_14, V.Undef, ((V)((-60D))), ((V)(14D)), ((V)(38D)), ((V)(6D)), ((V)("#8fc176")), NewObj(1).Put("sy", ((V)(1.4))).V));
} else {
InvokeC(o_1328, "push", ref _ic[462], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(46D)), ((V)(132D)), ((V)(16D)), ((V)(8D)), fc_1326, NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_13, V.Undef, ((V)(34D)), ((V)(12D)), ((V)(10D)), ((V)(8D)), ((V)(12D)), ((V)("#7cc4e8")), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D))))).Put("n", ((V)(10D))).V), Call(box_11, V.Undef, ((V)(16D)), ((V)(12D)), ((V)(22D)), ((V)(4D)), ((V)(2D)), ((V)(20D)), ((V)("#e3946a")), NewObj(1).Put("yaw", ((V)(0.6))).V));
}
if (SEqS(k_1325, "candy")) {
InvokeSpread(o_1328, "push", new ArrBuilder().Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(90D)), ((V)(60D)), ((V)(10D)))).V);
}
return o_1328;
return default;
}, 1, "build", true)).V;
}, 1, "sandbox", true)).Put("pool", Fn((V _arrowThis1336, int _argc1329, V S_1335, V _a1332, V _a1333, V _a1334, V[] _rest1330) => {
V k_1337 = default;
V rect_1338 = default;
k_1337 = GetC(S_1335, "k", ref _ic[463]);
rect_1338 = (SEqS(k_1337, "mod") ? V.True : V.False);
return NewObj(7).Put("w", ((V)(150D))).Put("d", ((V)(110D))).Put("round", ((V)((Truthy(rect_1338) ? 0D : 1D)))).Put("act", ((V)("splash"))).Put("inside", Arr(((V)(0D)), ((V)(4D)), ((V)(0D)))).Put("seats", Arr(NewObj(4).Put("x", ((V)((-26D)))).Put("z", ((V)(0D))).Put("h", ((V)(4D))).Put("k", ((V)("splash"))).V, NewObj(4).Put("x", ((V)(26D))).Put("z", ((V)(0D))).Put("h", ((V)(4D))).Put("k", ((V)("splash"))).V)).Put("build", Fn((V _arrowThis1346, int _argc1339, V P_1345, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
V o_1347 = default;
double wl_1348 = 0;
V rc_1349 = default;
o_1347 = Arr();
if (Truthy(rect_1338)) {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(132D)), ((V)(12D)), ((V)(92D)), ((V)("#8fdcf5")), NewObj(2).Put("r", ((V)(6D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-50D))), ((V)(150D)), ((V)(18D)), ((V)(10D)), GetC(P_1345, "a", ref _ic[464]), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(50D)), ((V)(150D)), ((V)(18D)), ((V)(10D)), GetC(P_1345, "a", ref _ic[465]), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)((-70D))), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(18D)), ((V)(90D)), GetC(P_1345, "a", ref _ic[466]), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(70D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(18D)), ((V)(90D)), GetC(P_1345, "a", ref _ic[467]), NewObj(1).Put("r", ((V)(3D))).V), Call(cyl_13, V.Undef, ((V)((-50D))), ((V)(18D)), ((V)((-50D))), ((V)(2D)), ((V)(26D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V), Call(box_11, V.Undef, ((V)((-50D))), ((V)(40D)), ((V)((-46D))), ((V)(4D)), ((V)(3D)), ((V)(10D)), CH_28));
}
wl_1348 = (SEqS(k_1337, "junk") ? 9D : 13D);
rc_1349 = (SEqS(k_1337, "junk") ? ((V)("#8fa8a0")) : (SEqS(k_1337, "royal") ? ((V)("#f4f1ea")) : GetC(P_1345, "a", ref _ic[468])));
InvokeSpread(o_1347, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(62D)), ((V)(wl_1348)), ((V)("#8fdcf5")), NewObj(3).Put("rz", ((V)(42D))).Put("n", ((V)(20D))).Put("emit", ((V)(1D))).V)).Spread(Call(quarters_21, V.Undef, Fn((V _arrowThis1358, int _argc1350, V a0_1356, V a1_1357, V _a1354, V _a1355, V[] _rest1351) => {
return Call(arcW_17, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(75D)), ((V)(55D)), ((V)(16D)), ((V)(20D)), a0_1356, a1_1357, rc_1349, NewObj(1).Put("n", ((V)(6D))).V);
}, 2, "", true))).Spread(Call(quarters_21, V.Undef, Fn((V _arrowThis1367, int _argc1359, V a0_1365, V a1_1366, V _a1363, V _a1364, V[] _rest1360) => {
return Call(arcW_17, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(0D)), ((V)(73D)), ((V)(53D)), ((V)(12D)), ((V)(4D)), a0_1365, a1_1366, (SEqS(k_1337, "royal") ? GOLD_27 : CR_29), NewObj(1).Put("n", ((V)(6D))).V);
}, 2, "", true))).V);
if (SEqS(k_1337, "junk")) {
InvokeC(o_1347, "push", ref _ic[469], Call(patch_41, V.Undef, ((V)((-30D))), ((V)(6D)), ((V)(55.4)), ((V)(14D)), ((V)(10D)), ((V)("#c9a85a"))), Call(patch_41, V.Undef, ((V)(36D)), ((V)(8D)), ((V)(52D)), ((V)(12D)), ((V)(8D)), ((V)("#b8714a"))), Call(box_11, V.Undef, ((V)(60D)), ((V)(0D)), ((V)(30D)), ((V)(20D)), ((V)(2D)), ((V)(16D)), ((V)("#8fdcf5")), NewObj(2).Put("r", ((V)(6D))).Put("emit", ((V)(1D))).V));
}
if (SEqS(k_1337, "candy")) {
InvokeSpread(o_1347, "push", new ArrBuilder().Spread(Call(quarters_21, V.Undef, Fn((V _arrowThis1376, int _argc1368, V a0_1374, V a1_1375, V _a1372, V _a1373, V[] _rest1369) => {
return Call(arcW_17, V.Undef, ((V)((-30D))), ((V)(wl_1348)), ((V)((-8D))), ((V)(18D)), ((V)(14D)), ((V)(9D)), ((V)(6D)), a0_1374, a1_1375, GetC(P_1345, "b", ref _ic[470]), NewObj(1).Put("n", ((V)(5D))).V);
}, 2, "", true))).V);
}
if (SEqS(k_1337, "royal")) {
InvokeC(o_1347, "push", ref _ic[471], Call(jewel_42, V.Undef, ((V)(0D)), ((V)(24D)), ((V)((-55D))), ((V)(5D))));
}
return o_1347;
return default;
}, 1, "build", true)).V;
return default;
}, 1, "pool", true)).Put("bench", Fn((V _arrowThis1384, int _argc1377, V S_1383, V _a1380, V _a1381, V _a1382, V[] _rest1378) => {
V k_1385 = default;
k_1385 = GetC(S_1383, "k", ref _ic[472]);
return (SEqS(k_1385, "mod") ? NewObj(5).Put("w", ((V)(80D))).Put("d", ((V)(170D))).Put("act", ((V)("nap"))).Put("seats", Arr(NewObj(4).Put("x", ((V)(0D))).Put("z", ((V)(24D))).Put("h", ((V)(30D))).Put("k", ((V)("nap"))).V)).Put("build", Fn((V _arrowThis1393, int _argc1386, V P_1392, V _a1389, V _a1390, V _a1391, V[] _rest1387) => {
return new ArrBuilder().Spread(Call(legs_38, V.Undef, S_1383, P_1392, ((V)(32D)), ((V)(72D)), ((V)(16D)), ((V)(3D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(78D)), ((V)(8D)), ((V)(166D)), GetC(P_1392, "w", ref _ic[473]), NewObj(1).Put("r", ((V)(4D))).V)).Add(Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(24D)), ((V)(72D)), ((V)(8D)), ((V)(110D)), GetC(P_1392, "a", ref _ic[474]))).Add(Call(prism_24, V.Undef, ((V)((-36D))), ((V)(36D)), Arr(Arr(((V)((-82D))), ((V)(24D))), Arr(((V)((-34D))), ((V)(24D))), Arr(((V)((-70D))), ((V)(70D))), Arr(((V)((-84D))), ((V)(66D)))), GetC(P_1392, "a", ref _ic[475]), NewObj(1).Put("soft", ((V)(1D))).V)).Add(Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)(52D)), ((V)((-64D))), ((V)(50D)), ((V)(18D)), ((V)(8D)), GetC(P_1392, "b", ref _ic[476]))).V;
}, 1, "build", true)).V : NewObj(5).Put("w", ((V)(144D))).Put("d", ((V)(50D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)((-34D)))).Put("z", ((V)(2D))).Put("h", ((V)(30D))).V, NewObj(3).Put("x", ((V)(34D))).Put("z", ((V)(2D))).Put("h", ((V)(30D))).V)).Put("build", Fn((V _arrowThis1401, int _argc1394, V P_1400, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
return new ArrBuilder().Spread(Call(legs_38, V.Undef, S_1383, P_1400, ((V)(60D)), ((V)(16D)), ((V)(22D)), ((V)(3.5)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(144D)), ((V)(8D)), ((V)(46D)), GetC(P_1400, "w", ref _ic[477]), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-62D))), ((V)(30D)), ((V)((-21D))), ((V)(3D)), ((V)(34D)), GetC(P_1400, "wD", ref _ic[478]), NewObj(1).Put("n", ((V)(10D))).V)).Add(Call(cyl_13, V.Undef, ((V)(62D)), ((V)(30D)), ((V)((-21D))), ((V)(3D)), ((V)(34D)), GetC(P_1400, "wD", ref _ic[479]), NewObj(1).Put("n", ((V)(10D))).V)).Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-21D))), ((V)(118D)), ((V)(10D)), ((V)(5D)), GetC(P_1400, "w", ref _ic[480]), NewObj(1).Put("r", ((V)(5D))).V)).Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(54D)), ((V)((-21D))), ((V)(118D)), ((V)(10D)), ((V)(5D)), GetC(P_1400, "w", ref _ic[481]), NewObj(1).Put("r", ((V)(5D))).V)).Add(Call(slab_15, V.Undef, ((V)((-70D))), ((V)(30D)), ((V)(0D)), ((V)(6D)), ((V)(14D)), ((V)(40D)), GetC(P_1400, "wD", ref _ic[482]), NewObj(1).Put("r", ((V)(6D))).V)).Add(Call(slab_15, V.Undef, ((V)(70D)), ((V)(30D)), ((V)(0D)), ((V)(6D)), ((V)(14D)), ((V)(40D)), GetC(P_1400, "wD", ref _ic[483]), NewObj(1).Put("r", ((V)(6D))).V)).Add(Call(pillowY_19, V.Undef, ((V)((-34D))), ((V)(30D)), ((V)(2D)), ((V)(44D)), ((V)(6D)), ((V)(36D)), GetC(P_1400, "a", ref _ic[484]))).V;
}, 1, "build", true)).V);
return default;
}, 1, "bench", true)).Put("hammock", Fn((V _arrowThis1409, int _argc1402, V S_1408, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
return NewObj(7).Put("w", ((V)(200D))).Put("d", ((V)(50D))).Put("act", ((V)("nap"))).Put("anim", ((V)("swing"))).Put("pivot", Arr(((V)(0D)), ((V)(110D)), ((V)(0D)))).Put("seats", Arr(NewObj(4).Put("x", ((V)(0D))).Put("z", ((V)(0D))).Put("h", ((V)(44D))).Put("k", ((V)("nap"))).V)).Put("build", Fn((V _arrowThis1417, int _argc1410, V P_1416, V _a1413, V _a1414, V _a1415, V[] _rest1411) => {
return new ArrBuilder().Add(Call(box_11, V.Undef, ((V)((-92D))), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(4D)), ((V)(30D)), GetC(P_1416, "wD", ref _ic[485]), NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(box_11, V.Undef, ((V)(92D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(4D)), ((V)(30D)), GetC(P_1416, "wD", ref _ic[486]), NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-92D))), ((V)(4D)), ((V)(0D)), ((V)(4D)), ((V)(110D)), GetC(P_1416, "w", ref _ic[487]), NewObj(1).Put("n", ((V)(8D))).V)).Add(Call(cyl_13, V.Undef, ((V)(92D)), ((V)(4D)), ((V)(0D)), ((V)(4D)), ((V)(110D)), GetC(P_1416, "w", ref _ic[488]), NewObj(1).Put("n", ((V)(8D))).V)).Add(Call(ball_14, V.Undef, ((V)((-92D))), ((V)(112D)), ((V)(0D)), ((V)(5D)), GetC(P_1416, "wD", ref _ic[489]))).Add(Call(ball_14, V.Undef, ((V)(92D)), ((V)(112D)), ((V)(0D)), ((V)(5D)), GetC(P_1416, "wD", ref _ic[490]))).Add(Call(prismZ_25, V.Undef, ((V)((-1D))), ((V)(1D)), Arr(Arr(((V)((-90D))), ((V)(108D))), Arr(((V)((-86D))), ((V)(110D))), Arr(((V)((-50D))), ((V)(52D))), Arr(((V)((-56D))), ((V)(50D)))), ((V)("#c4a882")), NewObj(1).Put("part", ((V)(1D))).V)).Add(Call(prismZ_25, V.Undef, ((V)((-1D))), ((V)(1D)), Arr(Arr(((V)(90D)), ((V)(108D))), Arr(((V)(86D)), ((V)(110D))), Arr(((V)(50D)), ((V)(52D))), Arr(((V)(56D)), ((V)(50D)))), ((V)("#c4a882")), NewObj(1).Put("part", ((V)(1D))).V)).Add(Call(cush_12, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(112D)), ((V)(14D)), ((V)(38D)), GetC(P_1416, "a", ref _ic[491]), NewObj(2).Put("r", ((V)(14D))).Put("part", ((V)(1D))).V)).Spread(InvokeC(Arr(((V)((-40D))), ((V)((-20D))), ((V)(0D)), ((V)(20D)), ((V)(40D))), "map", ref _ic[493], Fn((V _arrowThis1425, int _argc1418, V x_1424, V _a1421, V _a1422, V _a1423, V[] _rest1419) => {
return Call(box_11, V.Undef, x_1424, ((V)(47.5)), ((V)(0D)), ((V)(8D)), ((V)(0.6)), ((V)(36D)), GetC(P_1416, "b", ref _ic[492]), NewObj(2).Put("r", ((V)(1D))).Put("part", ((V)(1D))).V);
}, 1, "", true))).Add(Call(pillowY_19, V.Undef, ((V)((-40D))), ((V)(46D)), ((V)(0D)), ((V)(26D)), ((V)(8D)), ((V)(24D)), CR_29, NewObj(1).Put("part", ((V)(1D))).V)).V;
}, 1, "build", true)).V;
}, 1, "hammock", true)).Put("slide", Fn((V _arrowThis1433, int _argc1426, V S_1432, V _a1429, V _a1430, V _a1431, V[] _rest1427) => {
return NewObj(5).Put("w", ((V)(180D))).Put("d", ((V)(50D))).Put("act", ((V)("slide"))).Put("use", NewObj(2).Put("x", ((V)(102D))).Put("z", ((V)(8D))).V).Put("build", Fn((V _arrowThis1441, int _argc1434, V P_1440, V _a1437, V _a1438, V _a1439, V[] _rest1435) => {
V k_1442 = default;
V fc_1443 = default;
V rc_1444 = default;
V o_1445 = default;
k_1442 = GetC(S_1432, "k", ref _ic[494]);
fc_1443 = (SEqS(k_1442, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_1442, "candy") ? WH_30 : (SEqS(k_1442, "retro") ? CH_28 : GetC(P_1440, "w", ref _ic[495]))));
rc_1444 = (SEqS(k_1442, "candy") ? GetC(P_1440, "a", ref _ic[496]) : GetC(P_1440, "a", ref _ic[497]));
o_1445 = Arr();
InvokeC(Arr(((V)((-14D))), ((V)(14D))), "forEach", ref _ic[499], Fn((V _arrowThis1453, int _argc1446, V z_1452, V _a1449, V _a1450, V _a1451, V[] _rest1447) => {
return InvokeC(o_1445, "push", ref _ic[498], Call(cyl_13, V.Undef, ((V)((-76D))), ((V)(0D)), z_1452, ((V)(2.6)), ((V)(92D)), fc_1443, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)((-46D))), ((V)(0D)), z_1452, ((V)(3.5)), ((V)(92D)), fc_1443, NewObj(1).Put("n", ((V)(8D))).V));
}, 1, "", true));
{
double y_1454 = 0;
y_1454 = 14D;
while (true) {
if (!((y_1454 < 90D))) break;
InvokeC(o_1445, "push", ref _ic[500], Call(slabX_16, V.Undef, ((V)((-76D))), ((V)(y_1454)), ((V)(0D)), ((V)(3D)), ((V)(3D)), ((V)(30D)), fc_1443, NewObj(1).Put("r", ((V)(1D))).V));
y_1454 = (y_1454 + 15D);
}
}
InvokeC(o_1445, "push", ref _ic[504], Call(box_11, V.Undef, ((V)((-60D))), ((V)(86D)), ((V)(0D)), ((V)(36D)), ((V)(6D)), ((V)(34D)), (SEqS(k_1442, "royal") ? GOLD_27 : (SEq(GetC(P_1440, "b", ref _ic[503]), CR_29) ? GetC(P_1440, "aD", ref _ic[501]) : GetC(P_1440, "b", ref _ic[502]))), NewObj(1).Put("r", ((V)(3D))).V));
if (SEqS(k_1442, "candy")) {
InvokeSpread(o_1445, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D))), "map", ref _ic[505], Fn((V _arrowThis1463, int _argc1456, V i_1462, V _a1459, V _a1460, V _a1461, V[] _rest1457) => {
return Call(prismZ_25, V.Undef, ((V)((-13D))), ((V)(13D)), Arr(Arr(((V)(((-42D) + (ToNum(i_1462) * 22D)))), ((V)((92D - (ToNum(i_1462) * 15.5))))), Arr(((V)(((-20D) + (ToNum(i_1462) * 22D)))), ((V)((92D - (ToNum(Add(i_1462, ((V)(1D)))) * 15.5))))), Arr(((V)(((-20D) + (ToNum(i_1462) * 22D)))), ((V)((98D - (ToNum(Add(i_1462, ((V)(1D)))) * 15.5))))), Arr(((V)(((-42D) + (ToNum(i_1462) * 22D)))), ((V)((98D - (ToNum(i_1462) * 15.5)))))), GetK(NE_26, i_1462));
}, 1, "", true))).V);
} else {
InvokeC(o_1445, "push", ref _ic[506], Call(prismZ_25, V.Undef, ((V)((-13D))), ((V)(13D)), Arr(Arr(((V)((-42D))), ((V)(92D))), Arr(((V)(90D)), ((V)(0D))), Arr(((V)(90D)), ((V)(6D))), Arr(((V)((-42D))), ((V)(98D)))), rc_1444), Call(prismZ_25, V.Undef, ((V)((-15D))), ((V)((-11D))), Arr(Arr(((V)((-42D))), ((V)(98D))), Arr(((V)(90D)), ((V)(6D))), Arr(((V)(90D)), ((V)(14D))), Arr(((V)((-42D))), ((V)(106D)))), Call(shade_23, V.Undef, rc_1444, ((V)(0.9)))), Call(prismZ_25, V.Undef, ((V)(11D)), ((V)(15D)), Arr(Arr(((V)((-42D))), ((V)(98D))), Arr(((V)(90D)), ((V)(6D))), Arr(((V)(90D)), ((V)(14D))), Arr(((V)((-42D))), ((V)(106D)))), Call(shade_23, V.Undef, rc_1444, ((V)(0.9)))));
}
if (SEqS(k_1442, "royal")) {
InvokeC(o_1445, "push", ref _ic[508], Call(prismX_49, V.Undef, ((V)((-78D))), ((V)((-42D))), Arr(Arr(((V)((-18D))), ((V)(92D))), Arr(((V)(18D)), ((V)(92D))), Arr(((V)(0D)), ((V)(126D)))), GetC(P_1440, "a", ref _ic[507])), Call(jewel_42, V.Undef, ((V)((-60D))), ((V)(126D)), ((V)(0D)), ((V)(6D))), Call(prismZ_25, V.Undef, ((V)((-13D))), ((V)(13D)), Arr(Arr(((V)(90D)), ((V)(0D))), Arr(((V)(100D)), ((V)(0D))), Arr(((V)(100D)), ((V)(6D))), Arr(((V)(90D)), ((V)(6D)))), GOLD_27));
}
if (SEqS(k_1442, "retro")) {
InvokeC(o_1445, "push", ref _ic[509], Call(cyl_13, V.Undef, ((V)((-60D))), ((V)(92D)), ((V)(0D)), ((V)(3D)), ((V)(34D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V), Call(disc_18, V.Undef, ((V)((-60D))), ((V)(120D)), ((V)(0D)), ((V)(10D)), ((V)(1.4)), ((V)("#ffd23f"))));
}
return o_1445;
return default;
}, 1, "build", true)).V;
}, 1, "slide", true)).Put("seesaw", Fn((V _arrowThis1471, int _argc1464, V S_1470, V _a1467, V _a1468, V _a1469, V[] _rest1465) => {
return NewObj(7).Put("w", ((V)(180D))).Put("d", ((V)(40D))).Put("act", ((V)("ride"))).Put("anim", ((V)("rock"))).Put("pivot", Arr(((V)(0D)), ((V)(28D)), ((V)(0D)))).Put("seats", Arr(NewObj(4).Put("x", ((V)((-66D)))).Put("z", ((V)(0D))).Put("h", ((V)(34D))).Put("k", ((V)("ride"))).V, NewObj(4).Put("x", ((V)(66D))).Put("z", ((V)(0D))).Put("h", ((V)(34D))).Put("k", ((V)("ride"))).V)).Put("build", Fn((V _arrowThis1479, int _argc1472, V P_1478, V _a1475, V _a1476, V _a1477, V[] _rest1473) => {
V k_1480 = default;
k_1480 = GetC(S_1470, "k", ref _ic[510]);
return Arr(Call(prismZ_25, V.Undef, ((V)((-12D))), ((V)(12D)), Arr(Arr(((V)((-20D))), ((V)(0D))), Arr(((V)(20D)), ((V)(0D))), Arr(((V)(0D)), ((V)(28D)))), (SEqS(k_1480, "retro") ? CH_28 : GetC(P_1478, "w", ref _ic[511]))), Call(box_11, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(180D)), ((V)(6D)), ((V)(20D)), GetC(P_1478, "a", ref _ic[512]), NewObj(2).Put("r", ((V)(4D))).Put("part", ((V)(1D))).V), Call(pillowY_19, V.Undef, ((V)((-66D))), ((V)(32D)), ((V)(0D)), ((V)(30D)), ((V)(5D)), ((V)(20D)), GetC(P_1478, "b", ref _ic[513]), NewObj(1).Put("part", ((V)(1D))).V), Call(pillowY_19, V.Undef, ((V)(66D)), ((V)(32D)), ((V)(0D)), ((V)(30D)), ((V)(5D)), ((V)(20D)), GetC(P_1478, "b", ref _ic[514]), NewObj(1).Put("part", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)((-50D))), ((V)(32D)), ((V)(0D)), ((V)(2D)), ((V)(18D)), (SEqS(k_1480, "retro") ? CH_28 : GetC(P_1478, "wD", ref _ic[515])), NewObj(2).Put("n", ((V)(6D))).Put("part", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)(50D)), ((V)(32D)), ((V)(0D)), ((V)(2D)), ((V)(18D)), (SEqS(k_1480, "retro") ? CH_28 : GetC(P_1478, "wD", ref _ic[516])), NewObj(2).Put("n", ((V)(6D))).Put("part", ((V)(1D))).V), Call(slabX_16, V.Undef, ((V)((-50D))), ((V)(48D)), ((V)(0D)), ((V)(4D)), ((V)(3D)), ((V)(22D)), (SEqS(k_1480, "retro") ? CH_28 : GetC(P_1478, "wD", ref _ic[517])), NewObj(2).Put("r", ((V)(1.5))).Put("part", ((V)(1D))).V), Call(slabX_16, V.Undef, ((V)(50D)), ((V)(48D)), ((V)(0D)), ((V)(4D)), ((V)(3D)), ((V)(22D)), (SEqS(k_1480, "retro") ? CH_28 : GetC(P_1478, "wD", ref _ic[518])), NewObj(2).Put("r", ((V)(1.5))).Put("part", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(5D)), ((V)("#ffd23f")), NewObj(1).Put("part", ((V)(1D))).V));
return default;
}, 1, "build", true)).V;
}, 1, "seesaw", true)).Put("stand", Fn((V _arrowThis1488, int _argc1481, V S_1487, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
return NewObj(5).Put("w", ((V)(120D))).Put("d", ((V)(60D))).Put("act", ((V)("snack"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(56D))).V).Put("build", Fn((V _arrowThis1496, int _argc1489, V P_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
V o_1497 = default;
o_1497 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(116D)), ((V)(50D)), ((V)(52D)), (SEqS(GetC(P_1495, "w", ref _ic[520]), "#d5dde2") ? CR_29 : GetC(P_1495, "w", ref _ic[519])), NewObj(2).Put("r", ((V)(3D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(120D)), ((V)(5D)), ((V)(56D)), (SEq(GetC(P_1495, "b", ref _ic[522]), CR_29) ? ((V)("#ffd23f")) : GetC(P_1495, "b", ref _ic[521])), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(26.4)), ((V)(90D)), ((V)(22D)), ((V)(1D)), ((V)("#ffd23f")), NewObj(1).Put("r", ((V)(6D))).V), Call(cyl_13, V.Undef, ((V)((-56D))), ((V)(55D)), ((V)((-24D))), ((V)(2.6)), ((V)(66D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_13, V.Undef, ((V)(56D)), ((V)(55D)), ((V)((-24D))), ((V)(2.6)), ((V)(66D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V));
{
double i_1498 = 0;
i_1498 = 0D;
while (true) {
if (!((i_1498 < 6D))) break;
InvokeC(o_1497, "push", ref _ic[524], Call(box_11, V.Undef, ((V)(((-50D) + (i_1498 * 20D)))), ((V)(120D)), ((V)((-12D))), ((V)(20D)), ((V)(4D)), ((V)(36D)), (NumTruthy((i_1498 % 2D)) ? CR_29 : GetC(P_1495, "a", ref _ic[523])), NewObj(1).Put("r", ((V)(1D))).V));
i_1498++;
}
}
InvokeSpread(o_1497, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)((-26D))), ((V)(55D)), ((V)(4D)), ((V)(9D)), ((V)(22D)), ((V)("#fff4b8")), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(22D)), ((V)(0D)), ((V)(1D))))).Put("n", ((V)(12D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-26D))), ((V)(77D)), ((V)(4D)), ((V)(9D)), ((V)(2D)), ((V)("#fff1a0")), NewObj(1).Put("n", ((V)(12D))).V)).Spread(InvokeC(Arr(((V)(0D)), ((V)(16D)), ((V)(32D))), "map", ref _ic[525], Fn((V _arrowThis1507, int _argc1500, V x_1506, V _a1503, V _a1504, V _a1505, V[] _rest1501) => {
return Call(cyl_13, V.Undef, x_1506, ((V)(55D)), ((V)(10D)), ((V)(4.5)), ((V)(11D)), ((V)("#ffe680")), NewObj(1).Put("n", ((V)(8D))).V);
}, 1, "", true))).Add(Call(ball_14, V.Undef, ((V)(38D)), ((V)(55D)), ((V)((-6D))), ((V)(7D)), ((V)("#ffd23f")))).Add(Call(ball_14, V.Undef, ((V)(28D)), ((V)(55D)), ((V)((-12D))), ((V)(6D)), ((V)("#ffd23f")))).V);
return o_1497;
return default;
}, 1, "build", true)).V;
}, 1, "stand", true)).Put("grill", Fn((V _arrowThis1515, int _argc1508, V S_1514, V _a1511, V _a1512, V _a1513, V[] _rest1509) => {
return NewObj(7).Put("w", ((V)(90D))).Put("d", ((V)(70D))).Put("round", ((V)(((SEqS(GetC(S_1514, "k", ref _ic[526]), "mod") || SEqS(GetC(S_1514, "k", ref _ic[527]), "retro")) ? 1D : 0D)))).Put("act", ((V)("cook"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(54D))).V).Put("glow", Fn((V _arrowThis1523, int _argc1516, V v_1522, V _a1519, V _a1520, V _a1521, V[] _rest1517) => {
return ((SEqS(GetC(S_1514, "k", ref _ic[528]), "mod") || SEqS(v_1522, "on")) ? NewObj(2).Put("y", ((V)(30D))).Put("r", ((V)(60D))).V : V.Null);
}, 1, "glow", true)).Put("build", Fn((V _arrowThis1532, int _argc1524, V P_1530, V v_1531, V _a1528, V _a1529, V[] _rest1525) => {
V k_1533 = default;
V on_1534 = default;
V o_1535 = default;
k_1533 = GetC(S_1514, "k", ref _ic[529]);
on_1534 = (SEqS(v_1531, "on") ? V.True : V.False);
o_1535 = Arr();
if (SEqS(k_1533, "mod")) {
{
double i_1536 = 0;
i_1536 = 0D;
while (true) {
if (!((i_1536 < 10D))) break;
double a_1538 = 0;
a_1538 = (((i_1536 / 10D) * System.Math.PI) * 2D);
InvokeC(o_1535, "push", ref _ic[530], Call(ball_14, V.Undef, ((V)((34D * FdLibm.Cos(a_1538)))), ((V)(0D)), ((V)((26D * FdLibm.Sin(a_1538)))), ((V)(9D)), ((V)((NumTruthy((i_1536 % 2D)) ? "#b8b2a6" : "#a59f94"))), NewObj(3).Put("sy", ((V)(0.8))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V));
i_1536++;
}
}
InvokeSpread(o_1535, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(4D)), ((V)("#5a4a40")), NewObj(1).Put("rz", ((V)(18D))).V)).Add(Call(box_11, V.Undef, ((V)((-8D))), ((V)(4D)), ((V)(0D)), ((V)(30D)), ((V)(5D)), ((V)(6D)), ((V)("#8a5a34")), NewObj(2).Put("r", ((V)(2D))).Put("yaw", ((V)(0.6))).V)).Add(Call(box_11, V.Undef, ((V)(8D)), ((V)(4D)), ((V)(2D)), ((V)(30D)), ((V)(5D)), ((V)(6D)), ((V)("#8a5a34")), NewObj(2).Put("r", ((V)(2D))).Put("yaw", ((V)((-0.6)))).V)).Spread(Call(flame_45, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)((Truthy(on_1534) ? 2.2 : 1.6))))).Spread(Call(flame_45, V.Undef, ((V)((-8D))), ((V)(8D)), ((V)(4D)), ((V)((Truthy(on_1534) ? 1.4 : 1D))))).Spread(Call(flame_45, V.Undef, ((V)(8D)), ((V)(8D)), ((V)((-3D))), ((V)((Truthy(on_1534) ? 1.4 : 1D))))).V);
return o_1535;
}
if (SEqS(k_1533, "retro")) {
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _ic[532], Fn((V _arrowThis1546, int _argc1539, V i_1545, V _a1542, V _a1543, V _a1544, V[] _rest1540) => {
return InvokeC(o_1535, "push", ref _ic[531], Call(cyl_13, V.Undef, ((V)((22D * FdLibm.Cos(((ToNum(i_1545) * 2.094) + 0.5))))), ((V)(0D)), ((V)((18D * FdLibm.Sin(((ToNum(i_1545) * 2.094) + 0.5))))), ((V)(2D)), ((V)(40D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V));
}, 1, "", true));
InvokeC(o_1535, "push", ref _ic[534], Call(ball_14, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(30D)), GetC(P_1530, "a", ref _ic[533]), NewObj(3).Put("sy", ((V)(0.5))).Put("k", ((V)(6D))).Put("n", ((V)(18D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(31D)), ((V)(2D)), CH_28));
if (Truthy(on_1534)) {
InvokeC(o_1535, "push", ref _ic[535], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(26D)), ((V)(1D)), ((V)("#ff8a3a")), NewObj(1).Put("emit", ((V)(1D))).V));
} else {
InvokeC(o_1535, "push", ref _ic[537], Call(ball_14, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(30D)), GetC(P_1530, "a", ref _ic[536]), NewObj(3).Put("sy", ((V)(0.45))).Put("k", ((V)(6D))).Put("n", ((V)(18D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(68D)), ((V)(0D)), ((V)(3D)), ((V)(5D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V));
}
return o_1535;
}
InvokeSpread(o_1535, "push", new ArrBuilder().Spread(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-20D)))), Arr(((V)(36D)), ((V)((-20D)))), Arr(((V)((-36D))), ((V)(20D))), Arr(((V)(36D)), ((V)(20D)))), "map", ref _ic[538], Fn((V _arrowThis1558, int _argc1547, V _a1549, V _a1550, V _a1551, V _a1552, V[] _rest1548) => {
V x_1555 = default;
V z_1557 = default;
{ V _t1553 = ListOf(_a1549);
{ V _t1554 = GetIdx(_t1553, 0D);
x_1555 = _t1554; }
{ V _t1556 = GetIdx(_t1553, 1D);
z_1557 = _t1556; }
}
return Call(cyl_13, V.Undef, x_1555, ((V)(0D)), z_1557, ((V)(2D)), ((V)(32D)), ((V)("#5a5450")), NewObj(1).Put("n", ((V)(6D))).V);
}, 1, "", true))).Add(Call(solid_10, V.Undef, NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(50D)))).Put("a", ((V)(28D))).Put("b", ((V)(22D))).Put("n", ((V)(16D))).Put("rings", Arr(Arr(((V)((-42D))), ((V)(0D))), Arr(((V)(42D)), ((V)(0D))))).Put("col", (SEqS(k_1533, "junk") ? ((V)("#6a625c")) : GetC(P_1530, "a", ref _ic[539]))).V)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(84D)), ((V)(2D)), ((V)(54D)), ((V)("#3b3b3b")), NewObj(1).Put("r", ((V)(2D))).V)).V);
if (SEqS(k_1533, "junk")) {
InvokeC(o_1535, "push", ref _ic[540], Call(patch_41, V.Undef, ((V)((-20D))), ((V)(40D)), ((V)(27D)), ((V)(12D)), ((V)(10D)), ((V)("#b8714a"))), Call(patch_41, V.Undef, ((V)(16D)), ((V)(56D)), ((V)(27D)), ((V)(10D)), ((V)(8D)), ((V)("#b8714a"))));
}
if (Truthy(on_1534)) {
InvokeSpread(o_1535, "push", new ArrBuilder().Spread(Call(flame_45, V.Undef, ((V)((-16D))), ((V)(50D)), ((V)(0D)), ((V)(1.2)))).Spread(Call(flame_45, V.Undef, ((V)(14D)), ((V)(50D)), ((V)(4D)), ((V)(1.2)))).V);
}
InvokeC(o_1535, "push", ref _ic[541], Call(box_11, V.Undef, ((V)((-12D))), ((V)(52D)), ((V)((-2D))), ((V)(18D)), ((V)(4D)), ((V)(8D)), ((V)("#a86b36")), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(12D)), ((V)(52D)), ((V)(6D)), ((V)(18D)), ((V)(4D)), ((V)(8D)), ((V)("#a86b36")), NewObj(1).Put("r", ((V)(3D))).V));
return o_1535;
return default;
}, 2, "build", true)).V;
}, 1, "grill", true)).Put("tramp", Fn((V _arrowThis1566, int _argc1559, V S_1565, V _a1562, V _a1563, V _a1564, V[] _rest1560) => {
return NewObj(7).Put("w", ((V)(150D))).Put("d", ((V)(120D))).Put("round", ((V)(1D))).Put("act", ((V)("bounce"))).Put("inside", Arr(((V)(0D)), ((V)(30D)), ((V)(0D)))).Put("use", NewObj(4).Put("x", ((V)(0D))).Put("z", ((V)(0D))).Put("inside", ((V)(1D))).Put("h", ((V)(30D))).V).Put("build", Fn((V _arrowThis1574, int _argc1567, V P_1573, V _a1570, V _a1571, V _a1572, V[] _rest1568) => {
V k_1575 = default;
V o_1576 = default;
k_1575 = GetC(S_1565, "k", ref _ic[542]);
o_1576 = Arr();
{
double i_1577 = 0;
i_1577 = 0D;
while (true) {
if (!((i_1577 < 6D))) break;
double a_1579 = 0;
a_1579 = (((i_1577 / 6D) * System.Math.PI) * 2D);
InvokeC(o_1576, "push", ref _ic[543], Call(cyl_13, V.Undef, ((V)((64D * FdLibm.Cos(a_1579)))), ((V)(0D)), ((V)((50D * FdLibm.Sin(a_1579)))), ((V)(2.6)), ((V)(28D)), (SEqS(k_1575, "candy") ? GetIdx(NE_26, i_1577) : DK_31), NewObj(1).Put("n", ((V)(6D))).V));
i_1577++;
}
}
InvokeC(o_1576, "push", ref _ic[547], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(72D)), ((V)(6D)), (SEqS(k_1575, "candy") ? GetC(P_1573, "b", ref _ic[544]) : GetC(P_1573, "a", ref _ic[545])), NewObj(2).Put("rz", ((V)(56D))).Put("n", ((V)(24D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(31.5)), ((V)(0D)), ((V)(60D)), ((V)(0.6)), (SEqS(k_1575, "candy") ? GetC(P_1573, "a", ref _ic[546]) : ((V)("#3d4048"))), NewObj(2).Put("rz", ((V)(46D))).Put("n", ((V)(22D))).V));
if (SEqS(k_1575, "candy")) {
InvokeSpread(o_1576, "push", new ArrBuilder().Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(0D)), ((V)(80D)), ((V)(60D)), ((V)(8D)))).V);
} else {
InvokeC(o_1576, "push", ref _ic[548], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(0D)), ((V)(30D)), ((V)(0.4)), Call(shade_23, V.Undef, ((V)("#3d4048")), ((V)(1.3))), NewObj(2).Put("rz", ((V)(23D))).Put("n", ((V)(18D))).V));
}
return o_1576;
return default;
}, 1, "build", true)).V;
}, 1, "tramp", true)).Put("house", Fn((V _arrowThis1587, int _argc1580, V S_1586, V _a1583, V _a1584, V _a1585, V[] _rest1581) => {
return NewObj(5).Put("w", ((V)(130D))).Put("d", ((V)(100D))).Put("act", ((V)("play"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(62D))).V).Put("build", Fn((V _arrowThis1595, int _argc1588, V P_1594, V _a1591, V _a1592, V _a1593, V[] _rest1589) => {
V k_1596 = default;
V wall_1597 = default;
V roof_1598 = default;
V o_1599 = default;
k_1596 = GetC(S_1586, "k", ref _ic[549]);
wall_1597 = (SEqS(k_1596, "candy") ? ((V)("#c98d52")) : (SEqS(k_1596, "royal") ? ((V)("#f4f1ea")) : GetC(P_1594, "a", ref _ic[550])));
roof_1598 = (SEqS(k_1596, "candy") ? CR_29 : (SEqS(k_1596, "royal") ? (SEq(GetC(P_1594, "b", ref _ic[552]), GOLD_27) ? ((V)("#4a6fd6")) : GetC(P_1594, "a", ref _ic[551])) : (SEqS(GetC(P_1594, "b", ref _ic[554]), "#f5f3ef") ? DK_31 : GetC(P_1594, "b", ref _ic[553]))));
o_1599 = Arr();
InvokeC(o_1599, "push", ref _ic[555], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(110D)), ((V)(78D)), ((V)(80D)), wall_1597, NewObj(1).Put("r", ((V)(4D))).V));
if (SEqS(k_1596, "mod")) {
InvokeC(o_1599, "push", ref _ic[556], Call(prism_24, V.Undef, ((V)((-60D))), ((V)(60D)), Arr(Arr(((V)((-48D))), ((V)(76D))), Arr(((V)(48D)), ((V)(76D))), Arr(((V)(48D)), ((V)(96D))), Arr(((V)((-48D))), ((V)(80D)))), roof_1598));
} else {
InvokeC(o_1599, "push", ref _ic[557], Call(prism_24, V.Undef, ((V)((-62D))), ((V)(62D)), Arr(Arr(((V)((-50D))), ((V)(76D))), Arr(((V)(50D)), ((V)(76D))), Arr(((V)(0D)), ((V)(122D)))), roof_1598));
}
if (SEqS(k_1596, "royal")) {
Invoke(o_1599, "push", Call(cyl_13, V.Undef, ((V)((-58D))), ((V)(0D)), ((V)(42D)), ((V)(12D)), ((V)(130D)), wall_1597, NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_13, V.Undef, ((V)((-58D))), ((V)(130D)), ((V)(42D)), ((V)(14D)), ((V)(26D)), GetC(P_1594, "a", ref _ic[558]), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(26D)), ((V)(13D))))).V), Call(jewel_42, V.Undef, ((V)((-58D))), ((V)(156D)), ((V)(42D)), ((V)(4D))), Call(cyl_13, V.Undef, ((V)(58D)), ((V)(0D)), ((V)(42D)), ((V)(12D)), ((V)(130D)), wall_1597, NewObj(1).Put("n", ((V)(12D))).V), Call(cyl_13, V.Undef, ((V)(58D)), ((V)(130D)), ((V)(42D)), ((V)(14D)), ((V)(26D)), GetC(P_1594, "a", ref _ic[559]), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(26D)), ((V)(13D))))).V), Call(jewel_42, V.Undef, ((V)(58D)), ((V)(156D)), ((V)(42D)), ((V)(4D))));
}
Invoke(o_1599, "push", Call(box_11, V.Undef, ((V)((-18D))), ((V)(0D)), ((V)(40.4)), ((V)(28D)), ((V)(48D)), ((V)(1D)), (SEqS(k_1596, "candy") ? GetC(P_1594, "a", ref _ic[560]) : Call(shade_23, V.Undef, wall_1597, ((V)(0.7)))), NewObj(1).Put("r", ((V)(12D))).V), Call(ball_14, V.Undef, ((V)((-10D))), ((V)(22D)), ((V)(41D)), ((V)(2.4)), GOLD_27, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)(24D)), ((V)(34D)), ((V)(40.4)), ((V)(30D)), ((V)(26D)), ((V)(1D)), ((V)("#cfe8f4")), NewObj(1).Put("r", ((V)((SEqS(k_1596, "royal") ? 13D : 3D)))).V), Call(box_11, V.Undef, ((V)(24D)), ((V)(34D)), ((V)(41.2)), ((V)(2D)), ((V)(26D)), ((V)(0.6)), CR_29), Call(box_11, V.Undef, ((V)(24D)), ((V)(46D)), ((V)(41.2)), ((V)(30D)), ((V)(2D)), ((V)(0.6)), CR_29));
if (SEqS(k_1596, "candy")) {
InvokeSpread(o_1599, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)((-36D))), ((V)(0D)), ((V)(36D))), "map", ref _ic[561], Fn((V _arrowThis1608, int _argc1600, V x_1606, V i_1607, V _a1604, V _a1605, V[] _rest1601) => {
return Call(ball_14, V.Undef, x_1606, ((V)(70D)), ((V)(40D)), ((V)(5D)), GetIdx(NE_26, (ToNum(i_1607) * 2D)));
}, 2, "", true))).Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(78D)), ((V)(41D)), ((V)(100D)), CR_29, ((V)(7D)))).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(112D)), ((V)(0D)), ((V)(40D)), ((V)(40D)), ((V)(6D)))).V);
}
if (SEqS(k_1596, "mod")) {
InvokeC(o_1599, "push", ref _ic[562], Call(box_11, V.Undef, ((V)(24D)), ((V)(34D)), ((V)(40.4)), ((V)(44D)), ((V)(34D)), ((V)(1D)), ((V)("#cfe8f4")), NewObj(1).Put("r", ((V)(2D))).V));
}
return o_1599;
return default;
}, 1, "build", true)).V;
}, 1, "house", true)).Put("merry", Fn((V _arrowThis1616, int _argc1609, V S_1615, V _a1612, V _a1613, V _a1614, V[] _rest1610) => {
return NewObj(8).Put("w", ((V)(140D))).Put("d", ((V)(120D))).Put("round", ((V)(1D))).Put("act", ((V)("ride"))).Put("anim", ((V)("rock"))).Put("pivot", Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))).Put("seats", Arr(NewObj(4).Put("x", ((V)((-36D)))).Put("z", ((V)(10D))).Put("h", ((V)(14D))).Put("k", ((V)("ride"))).V, NewObj(4).Put("x", ((V)(36D))).Put("z", ((V)(10D))).Put("h", ((V)(14D))).Put("k", ((V)("ride"))).V)).Put("build", Fn((V _arrowThis1624, int _argc1617, V P_1623, V _a1620, V _a1621, V _a1622, V[] _rest1618) => {
V k_1625 = default;
V o_1626 = default;
k_1625 = GetC(S_1615, "k", ref _ic[563]);
o_1626 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(6D)), DK_31, NewObj(1).Put("rz", ((V)(16D))).V));
InvokeC(o_1626, "push", ref _ic[565], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(66D)), ((V)(8D)), (SEqS(k_1625, "royal") ? ((V)("#f4f1ea")) : GetC(P_1623, "a", ref _ic[564])), NewObj(3).Put("rz", ((V)(52D))).Put("n", ((V)(24D))).Put("part", ((V)(1D))).V));
{
double i_1627 = 0;
i_1627 = 0D;
while (true) {
if (!((i_1627 < 6D))) break;
double a_1629 = 0;
a_1629 = ((((i_1627 / 6D) * System.Math.PI) * 2D) + 0.3);
InvokeC(o_1626, "push", ref _ic[566], Call(box_11, V.Undef, ((V)((40D * FdLibm.Cos(a_1629)))), ((V)(14D)), ((V)((32D * FdLibm.Sin(a_1629)))), ((V)(20D)), ((V)(0.6)), ((V)(14D)), (SEqS(k_1625, "royal") ? GOLD_27 : GetIdx(NE_26, i_1627)), NewObj(3).Put("r", ((V)(4D))).Put("part", ((V)(1D))).Put("yaw", ((V)((-a_1629)))).V));
i_1627++;
}
}
InvokeC(o_1626, "push", ref _ic[567], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(4D)), ((V)((SEqS(k_1625, "royal") ? 110D : 40D))), (SEqS(k_1625, "royal") ? GOLD_27 : CH_28), NewObj(2).Put("n", ((V)(8D))).Put("part", ((V)(1D))).V));
if (SEqS(k_1625, "royal")) {
InvokeC(o_1626, "push", ref _ic[570], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(110D)), ((V)(0D)), ((V)(70D)), ((V)(6D)), GetC(P_1623, "a", ref _ic[568]), NewObj(3).Put("rz", ((V)(54D))).Put("n", ((V)(24D))).Put("part", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(116D)), ((V)(0D)), ((V)(70D)), ((V)(22D)), GetC(P_1623, "a", ref _ic[569]), NewObj(4).Put("rz", ((V)(54D))).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(22D)), ((V)(60D))))).Put("part", ((V)(1D))).V), Call(jewel_42, V.Undef, ((V)(0D)), ((V)(136D)), ((V)(0D)), ((V)(7D))));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _ic[572], Fn((V _arrowThis1637, int _argc1630, V i_1636, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
double a_1638 = 0;
a_1638 = ((((ToNum(i_1636) / 4D) * System.Math.PI) * 2D) + 0.78);
InvokeC(o_1626, "push", ref _ic[571], Call(cyl_13, V.Undef, ((V)((56D * FdLibm.Cos(a_1638)))), ((V)(14D)), ((V)((44D * FdLibm.Sin(a_1638)))), ((V)(2D)), ((V)(96D)), GOLD_27, NewObj(2).Put("n", ((V)(6D))).Put("part", ((V)(1D))).V));
return default;
}, 1, "", true));
} else {
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _ic[574], Fn((V _arrowThis1646, int _argc1639, V i_1645, V _a1642, V _a1643, V _a1644, V[] _rest1640) => {
double a_1647 = 0;
a_1647 = ((((ToNum(i_1645) / 4D) * System.Math.PI) * 2D) + 0.78);
InvokeC(o_1626, "push", ref _ic[573], Call(cyl_13, V.Undef, ((V)((46D * FdLibm.Cos(a_1647)))), ((V)(14D)), ((V)((36D * FdLibm.Sin(a_1647)))), ((V)(1.8)), ((V)(30D)), (SEqS(k_1625, "candy") ? WH_30 : CH_28), NewObj(2).Put("n", ((V)(6D))).Put("part", ((V)(1D))).V));
return default;
}, 1, "", true));
if (SEqS(k_1625, "candy")) {
InvokeSpread(o_1626, "push", new ArrBuilder().Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(50D)), GetC(P_1623, "b", ref _ic[575]), NewObj(3).Put("sy", ((V)(0.32))).Put("sz", ((V)(0.8))).Put("part", ((V)(1D))).V)).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D))), "map", ref _ic[576], Fn((V _arrowThis1655, int _argc1648, V i_1654, V _a1651, V _a1652, V _a1653, V[] _rest1649) => {
return Call(ball_14, V.Undef, ((V)((30D * FdLibm.Cos((ToNum(i_1654) * 1.05))))), ((V)(58D)), ((V)((22D * FdLibm.Sin((ToNum(i_1654) * 1.05))))), ((V)(6D)), GetK(NE_26, i_1654), NewObj(1).Put("part", ((V)(1D))).V);
}, 1, "", true))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(64D)), ((V)(0D)), ((V)(8D)), ((V)("#e2554a")), NewObj(1).Put("part", ((V)(1D))).V)).V);
} else {
InvokeC(o_1626, "push", ref _ic[578], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(0D)), ((V)(48D)), ((V)(3D)), CH_28, NewObj(3).Put("rz", ((V)(38D))).Put("n", ((V)(20D))).Put("part", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(10D)), GetC(P_1623, "b", ref _ic[577]), NewObj(1).Put("part", ((V)(1D))).V));
}
}
return o_1626;
return default;
}, 1, "build", true)).V;
}, 1, "merry", true)).Put("fountain", Fn((V _arrowThis1663, int _argc1656, V S_1662, V _a1659, V _a1660, V _a1661, V[] _rest1657) => {
return NewObj(6).Put("w", ((V)(150D))).Put("d", ((V)(120D))).Put("round", ((V)(1D))).Put("act", ((V)("wash"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(70D))).V).Put("build", Fn((V _arrowThis1671, int _argc1664, V P_1670, V _a1667, V _a1668, V _a1669, V[] _rest1665) => {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(72D)), ((V)(22D)), ((V)("#f4f1ea")), NewObj(3).Put("rz", ((V)(56D))).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(18D)), ((V)(0D))), Arr(((V)(22D)), ((V)(3D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(66D)), ((V)(0.6)), ((V)("#8fdcf5")), NewObj(3).Put("rz", ((V)(50D))).Put("n", ((V)(22D))).Put("emit", ((V)(1D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(74D)), ((V)(4D)), GOLD_27, NewObj(2).Put("rz", ((V)(58D))).Put("n", ((V)(24D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(9D)), ((V)(46D)), ((V)("#f4f1ea")), NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(46D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(68D)), ((V)(0D)), ((V)(34D)), ((V)(10D)), ((V)("#f4f1ea")), NewObj(2).Put("rz", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(78D)), ((V)(0D)), ((V)(30D)), ((V)(0.6)), ((V)("#8fdcf5")), NewObj(2).Put("rz", ((V)(24D))).Put("emit", ((V)(1D))).V)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(78D)), ((V)(0D)), ((V)(6D)), ((V)(26D)), GOLD_27, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(26D)), ((V)(0D)), ((V)(0.6))))).V)).Add(Call(jewel_42, V.Undef, ((V)(0D)), ((V)(104D)), ((V)(0D)), ((V)(7D)))).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D))), "map", ref _ic[579], Fn((V _arrowThis1679, int _argc1672, V i_1678, V _a1675, V _a1676, V _a1677, V[] _rest1673) => {
double a_1680 = 0;
a_1680 = (((ToNum(i_1678) / 6D) * System.Math.PI) * 2D);
return Call(ball_14, V.Undef, ((V)((28D * FdLibm.Cos(a_1680)))), ((V)(30D)), ((V)((22D * FdLibm.Sin(a_1680)))), ((V)(4D)), ((V)("#bfe8f6")), NewObj(2).Put("sy", ((V)(2.2))).Put("emit", ((V)(1D))).V);
return default;
}, 1, "", true))).Spread(InvokeC(Arr(Arr(((V)((-40D))), ((V)(10D))), Arr(((V)(40D)), ((V)((-6D)))), Arr(((V)(10D)), ((V)(34D)))), "map", ref _ic[580], Fn((V _arrowThis1692, int _argc1681, V _a1683, V _a1684, V _a1685, V _a1686, V[] _rest1682) => {
V x_1689 = default;
V z_1691 = default;
{ V _t1687 = ListOf(_a1683);
{ V _t1688 = GetIdx(_t1687, 0D);
x_1689 = _t1688; }
{ V _t1690 = GetIdx(_t1687, 1D);
z_1691 = _t1690; }
}
return Call(ball_14, V.Undef, x_1689, ((V)(22D)), z_1691, ((V)(5D)), WH_30, NewObj(1).Put("sy", ((V)(0.5))).V);
}, 1, "", true))).V;
}, 1, "build", true)).V;
}, 1, "fountain", true)).Put("tree", Fn((V _arrowThis1700, int _argc1693, V S_1699, V _a1696, V _a1697, V _a1698, V[] _rest1694) => {
return NewObj(4).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis1708, int _argc1701, V P_1707, V _a1704, V _a1705, V _a1706, V[] _rest1702) => {
return (SEqS(GetC(S_1699, "k", ref _ic[592]), "candy") ? new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(100D)), WH_30, NewObj(1).Put("n", ((V)(10D))).V)).Spread(InvokeC(Arr(((V)(20D)), ((V)(50D)), ((V)(80D))), "map", ref _ic[581], Fn((V _arrowThis1716, int _argc1709, V y_1715, V _a1712, V _a1713, V _a1714, V[] _rest1710) => {
return Call(cyl_13, V.Undef, ((V)(0D)), y_1715, ((V)(0D)), ((V)(6.4)), ((V)(8D)), ((V)("#e2554a")), NewObj(1).Put("n", ((V)(10D))).V);
}, 1, "", true))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(96D)), ((V)(0D)), ((V)(40D)), GetC(P_1707, "a", ref _ic[582]))).Add(Call(ball_14, V.Undef, ((V)((-30D))), ((V)(88D)), ((V)(14D)), ((V)(22D)), GetC(P_1707, "b", ref _ic[583]))).Add(Call(ball_14, V.Undef, ((V)(30D)), ((V)(92D)), ((V)(10D)), ((V)(24D)), GetC(P_1707, "w", ref _ic[584]))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(134D)), ((V)((-2D))), ((V)(22D)), GetC(P_1707, "b", ref _ic[585]))).Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(20D)), ((V)(50D)), ((V)(20D)), ((V)(8D)))).Spread(InvokeC(Arr(Arr(((V)((-20D))), ((V)(120D)), ((V)(36D))), Arr(((V)(24D)), ((V)(112D)), ((V)(34D))), Arr(((V)(4D)), ((V)(146D)), ((V)(18D)))), "map", ref _ic[586], Fn((V _arrowThis1731, int _argc1717, V _a1719, V i_1723, V _a1721, V _a1722, V[] _rest1718) => {
V x_1726 = default;
V y_1728 = default;
V z_1730 = default;
{ V _t1724 = ListOf(_a1719);
{ V _t1725 = GetIdx(_t1724, 0D);
x_1726 = _t1725; }
{ V _t1727 = GetIdx(_t1724, 1D);
y_1728 = _t1727; }
{ V _t1729 = GetIdx(_t1724, 2D);
z_1730 = _t1729; }
}
return Call(ball_14, V.Undef, x_1726, y_1728, z_1730, ((V)(5D)), GetIdx(NE_26, (ToNum(i_1723) * 2D)));
}, 2, "", true))).V : Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(112D)), ((V)("#a86b36")), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(4D))), Arr(((V)(10D)), ((V)(0D))), Arr(((V)(112D)), ((V)(3D))))).Put("n", ((V)(10D))).V), Call(ball_14, V.Undef, ((V)(0D)), ((V)(104D)), ((V)(0D)), ((V)(46D)), GetC(P_1707, "a", ref _ic[587])), Call(ball_14, V.Undef, ((V)((-40D))), ((V)(96D)), ((V)(10D)), ((V)(32D)), GetC(P_1707, "a", ref _ic[588])), Call(ball_14, V.Undef, ((V)(40D)), ((V)(100D)), ((V)(6D)), ((V)(34D)), GetC(P_1707, "a", ref _ic[589])), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(150D)), ((V)((-6D))), ((V)(30D)), GetC(P_1707, "aL", ref _ic[590])), Call(ball_14, V.Undef, ((V)(18D)), ((V)(146D)), ((V)(10D)), ((V)(28D)), GetC(P_1707, "aL", ref _ic[591])), Call(ball_14, V.Undef, ((V)((-22D))), ((V)(128D)), ((V)(40D)), ((V)(5D)), ((V)("#ffb347"))), Call(ball_14, V.Undef, ((V)(26D)), ((V)(118D)), ((V)(38D)), ((V)(5D)), ((V)("#ffb347")))));
}, 1, "build", true)).V;
}, 1, "tree", true)).Put("bush", Fn((V _arrowThis1739, int _argc1732, V S_1738, V _a1735, V _a1736, V _a1737, V[] _rest1733) => {
return NewObj(4).Put("w", ((V)(60D))).Put("d", ((V)(60D))).Put("round", ((V)(1D))).Put("build", Fn((V _arrowThis1747, int _argc1740, V P_1746, V _a1743, V _a1744, V _a1745, V[] _rest1741) => {
return (SEqS(GetC(S_1738, "k", ref _ic[596]), "royal") ? Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(26D)), ((V)("#f4f1ea")), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(26D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(23D)), ((V)(3D)), GOLD_27), Call(ball_14, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(24D)), ((V)("#6fae50"))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(0D)), ((V)(18D)), ((V)("#7ab45c"))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(104D)), ((V)(0D)), ((V)(12D)), ((V)("#8fc176"))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(2D)), ((V)(80D)), ((V)("#a86b36")), NewObj(1).Put("n", ((V)(6D))).V), Call(jewel_42, V.Undef, ((V)(0D)), ((V)(128D)), ((V)(0D)), ((V)(5D)))) : Arr(Call(ball_14, V.Undef, ((V)((-22D))), ((V)(0D)), ((V)(8D)), ((V)(18D)), GetC(P_1746, "aD", ref _ic[593])), Call(ball_14, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(6D)), ((V)(18D)), GetC(P_1746, "aD", ref _ic[594])), Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), GetC(P_1746, "a", ref _ic[595]), NewObj(1).Put("sy", ((V)(0.9))).V), Call(ball_14, V.Undef, ((V)((-8D))), ((V)(40D)), ((V)(18D)), ((V)(3.5)), CR_29, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(ball_14, V.Undef, ((V)(10D)), ((V)(36D)), ((V)(19D)), ((V)(3.5)), ((V)("#f2c255")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
}, 1, "build", true)).V;
}, 1, "bush", true)).Put("stage", Fn((V _arrowThis1755, int _argc1748, V S_1754, V _a1751, V _a1752, V _a1753, V[] _rest1749) => {
return NewObj(5).Put("w", ((V)(220D))).Put("d", ((V)(90D))).Put("act", ((V)("perform"))).Put("seats", Arr(NewObj(4).Put("x", ((V)((-50D)))).Put("z", ((V)(0D))).Put("h", ((V)(24D))).Put("k", ((V)("perform"))).V, NewObj(4).Put("x", ((V)(50D))).Put("z", ((V)(0D))).Put("h", ((V)(24D))).Put("k", ((V)("perform"))).V)).Put("build", Fn((V _arrowThis1763, int _argc1756, V P_1762, V _a1759, V _a1760, V _a1761, V[] _rest1757) => {
V k_1764 = default;
V o_1765 = default;
k_1764 = GetC(S_1754, "k", ref _ic[597]);
o_1765 = Arr();
if (SEqS(k_1764, "junk")) {
InvokeC(Arr(((V)((-82D))), ((V)((-27D))), ((V)(28D)), ((V)(83D))), "forEach", ref _ic[599], Fn((V _arrowThis1774, int _argc1766, V x_1772, V i_1773, V _a1770, V _a1771, V[] _rest1767) => {
return InvokeC(o_1765, "push", ref _ic[598], Call(box_11, V.Undef, x_1772, ((V)(0D)), ((V)(0D)), ((V)(54D)), ((V)(18D)), ((V)(88D)), (NumTruthy((ToNum(i_1773) % 2D)) ? OLD_33 : OLD2_34), NewObj(1).Put("r", ((V)(1D))).V), Call(box_11, V.Undef, x_1772, ((V)(6D)), ((V)(44.4)), ((V)(50D)), ((V)(3D)), ((V)(0.8)), ((V)("#7d6248"))));
}, 2, "", true));
InvokeC(o_1765, "push", ref _ic[600], Call(box_11, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(0D)), ((V)(222D)), ((V)(4D)), ((V)(90D)), ((V)("#b89a74")), NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_13, V.Undef, ((V)((-90D))), ((V)(22D)), ((V)((-36D))), ((V)(1.4)), ((V)(50D)), ((V)("#8a8f94")), NewObj(1).Put("n", ((V)(6D))).V), Call(ball_14, V.Undef, ((V)((-90D))), ((V)(70D)), ((V)((-36D))), ((V)(5D)), ((V)("#fff1a8")), NewObj(1).Put("emit", ((V)(1D))).V));
return o_1765;
}
InvokeC(o_1765, "push", ref _ic[603], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(220D)), ((V)(24D)), ((V)(90D)), (SEqS(k_1764, "royal") ? ((V)("#f4f1ea")) : GetC(P_1762, "a", ref _ic[601])), NewObj(2).Put("r", ((V)(12D))).Put("bev", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(70D)), ((V)(10D)), ((V)(16D)), (SEqS(k_1764, "royal") ? GOLD_27 : GetC(P_1762, "aD", ref _ic[602])), NewObj(1).Put("r", ((V)(4D))).V));
if (SEqS(k_1764, "royal")) {
InvokeSpread(o_1765, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(23D)), ((V)(0D)), ((V)(214D)), ((V)(2D)), ((V)(84D)), GetC(P_1762, "a", ref _ic[604]), NewObj(1).Put("r", ((V)(10D))).V)).Add(Call(slab_15, V.Undef, ((V)((-96D))), ((V)(24D)), ((V)((-40D))), ((V)(30D)), ((V)(120D)), ((V)(8D)), GetC(P_1762, "a", ref _ic[605]), NewObj(2).Put("r", ((V)(10D))).Put("soft", ((V)(1D))).V)).Add(Call(slab_15, V.Undef, ((V)(96D)), ((V)(24D)), ((V)((-40D))), ((V)(30D)), ((V)(120D)), ((V)(8D)), GetC(P_1762, "a", ref _ic[606]), NewObj(2).Put("r", ((V)(10D))).Put("soft", ((V)(1D))).V)).Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(136D)), ((V)((-40D))), ((V)(222D)), ((V)(18D)), ((V)(10D)), GetC(P_1762, "a", ref _ic[607]), NewObj(2).Put("r", ((V)(6D))).Put("soft", ((V)(1D))).V)).Spread(InvokeC(Arr(((V)((-60D))), ((V)((-20D))), ((V)(20D)), ((V)(60D))), "map", ref _ic[608], Fn((V _arrowThis1782, int _argc1775, V x_1781, V _a1778, V _a1779, V _a1780, V[] _rest1776) => {
return Call(jewel_42, V.Undef, x_1781, ((V)(150D)), ((V)((-38D))), ((V)(4D)));
}, 1, "", true))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(224D)), ((V)(4D)), ((V)(94D)), GOLD_27, NewObj(1).Put("r", ((V)(12D))).V)).V);
} else {
InvokeSpread(o_1765, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D)), ((V)(6D)), ((V)(7D)), ((V)(8D))), "map", ref _ic[609], Fn((V _arrowThis1790, int _argc1783, V i_1789, V _a1786, V _a1787, V _a1788, V[] _rest1784) => {
return Call(ball_14, V.Undef, ((V)(((-96D) + (24D * ToNum(i_1789))))), ((V)(8D)), ((V)(45.4)), ((V)(3.5)), (SEqS(k_1764, "candy") ? GetIdx(NE_26, (ToNum(Add(i_1789, ((V)(2D)))) % 6D)) : GetIdx(NE_26, (ToNum(i_1789) % 6D))), NewObj(3).Put("emit", ((V)(1D))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).V);
}
if (SEqS(k_1764, "mod")) {
InvokeC(o_1765, "push", ref _ic[610], Call(box_11, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(44D)), ((V)(216D)), ((V)(2D)), ((V)(2D)), ((V)("#4fe0d0")), NewObj(1).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(24D)), ((V)((-44D))), ((V)(216D)), ((V)(2D)), ((V)(2D)), ((V)("#8f7bff")), NewObj(1).Put("emit", ((V)(1D))).V));
}
if (SEqS(k_1764, "candy")) {
InvokeSpread(o_1765, "push", new ArrBuilder().Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(180D)), ((V)(60D)), ((V)(14D)))).Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(46D)), ((V)(200D)), GetC(P_1762, "aL", ref _ic[611]), ((V)(10D)))).V);
}
return o_1765;
return default;
}, 1, "build", true)).V;
}, 1, "stage", true)).Put("speaker", Fn((V _arrowThis1798, int _argc1791, V S_1797, V _a1794, V _a1795, V _a1796, V[] _rest1792) => {
return NewObj(3).Put("w", ((V)((SEqS(GetC(S_1797, "k", ref _ic[612]), "junk") ? 70D : 54D)))).Put("d", ((V)(40D))).Put("build", Fn((V _arrowThis1806, int _argc1799, V P_1805, V _a1802, V _a1803, V _a1804, V[] _rest1800) => {
V k_1807 = default;
V body_1808 = default;
V cone_1809 = default;
V o_1810 = default;
V ys_1811 = default;
k_1807 = GetC(S_1797, "k", ref _ic[613]);
if (SEqS(k_1807, "junk")) {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(70D)), ((V)(36D)), ((V)(30D)), ((V)("#5a5f6a")), NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V), Call(disc_18, V.Undef, ((V)((-18D))), ((V)(16D)), ((V)(15D)), ((V)(11D)), ((V)(2D)), ((V)("#3b3e46")), NewObj(1).Put("top", ((V)(2D))).V), Call(disc_18, V.Undef, ((V)(18D)), ((V)(16D)), ((V)(15D)), ((V)(11D)), ((V)(2D)), ((V)("#3b3e46")), NewObj(1).Put("top", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(15.2)), ((V)(16D)), ((V)(6D)), ((V)(1D)), ((V)("#9fc6c0")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(50D)), ((V)(4D)), ((V)(4D)), DK_31, NewObj(1).Put("r", ((V)(2D))).V), Call(cyl_13, V.Undef, ((V)((-24D))), ((V)(36D)), ((V)(0D)), ((V)(2D)), ((V)(6D)), DK_31, NewObj(1).Put("n", ((V)(6D))).V), Call(cyl_13, V.Undef, ((V)(24D)), ((V)(36D)), ((V)(0D)), ((V)(2D)), ((V)(6D)), DK_31, NewObj(1).Put("n", ((V)(6D))).V), Call(patch_41, V.Undef, ((V)((-28D))), ((V)(28D)), ((V)(15.6)), ((V)(8D)), ((V)(6D)), ((V)("#c9a85a"))));
}
body_1808 = (SEqS(k_1807, "royal") ? GOLD_27 : (SEqS(k_1807, "candy") ? GetC(P_1805, "a", ref _ic[614]) : (SEqS(k_1807, "mod") ? ((V)("#2f2f3a")) : GetC(P_1805, "a", ref _ic[615]))));
cone_1809 = (SEqS(k_1807, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_1807, "candy") ? GetC(P_1805, "b", ref _ic[616]) : ((V)("#5a5f96"))));
o_1810 = Arr((SEqS(k_1807, "candy") ? Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(54D)), ((V)(100D)), ((V)(40D)), body_1808, NewObj(1).Put("r", ((V)(26D))).V) : Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(54D)), ((V)((SEqS(k_1807, "mod") ? 120D : 96D))), ((V)(40D)), body_1808, NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V)));
ys_1811 = (SEqS(k_1807, "mod") ? Arr(((V)(96D)), ((V)(64D)), ((V)(30D))) : Arr(((V)(66D)), ((V)(28D))));
InvokeC(ys_1811, "forEach", ref _ic[619], Fn((V _arrowThis1820, int _argc1812, V y_1818, V i_1819, V _a1816, V _a1817, V[] _rest1813) => {
return InvokeC(o_1810, "push", ref _ic[618], Call(disc_18, V.Undef, ((V)(0D)), y_1818, ((V)(20D)), ((V)((SEqN(i_1819, (ToNum(GetC(ys_1811, "length", ref _ic[617])) - 1D)) ? 19D : 14D))), ((V)(2D)), cone_1809, NewObj(1).Put("top", ((V)(3D))).V), Call(disc_18, V.Undef, ((V)(0D)), y_1818, ((V)(22D)), ((V)(6D)), ((V)(1D)), ((V)((SEqS(k_1807, "royal") ? "#8f7bff" : "#4fe0d0"))), NewObj(1).Put("emit", ((V)(1D))).V));
}, 2, "", true));
if (SEqS(k_1807, "royal")) {
InvokeC(o_1810, "push", ref _ic[620], Call(jewel_42, V.Undef, ((V)(0D)), ((V)(96D)), ((V)(0D)), ((V)(7D))));
}
if (SEqS(k_1807, "candy")) {
InvokeSpread(o_1810, "push", new ArrBuilder().Spread(InvokeC(Arr(Arr(((V)((-14D))), ((V)(100D))), Arr(((V)(12D)), ((V)(102D))), Arr(((V)(0D)), ((V)(108D)))), "map", ref _ic[621], Fn((V _arrowThis1832, int _argc1821, V _a1823, V _a1824, V _a1825, V _a1826, V[] _rest1822) => {
V x_1829 = default;
V y_1831 = default;
{ V _t1827 = ListOf(_a1823);
{ V _t1828 = GetIdx(_t1827, 0D);
x_1829 = _t1828; }
{ V _t1830 = GetIdx(_t1827, 1D);
y_1831 = _t1830; }
}
return Call(ball_14, V.Undef, x_1829, ((V)((ToNum(y_1831) - 10D))), ((V)(0D)), ((V)(12D)), ((V)("#fffdf5")));
}, 1, "", true))).V);
}
if (SEqS(k_1807, "retro")) {
InvokeC(o_1810, "push", ref _ic[622], Call(box_11, V.Undef, ((V)(0D)), ((V)(92D)), ((V)(20.4)), ((V)(50D)), ((V)(3D)), ((V)(0.8)), CH_28), Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(20.4)), ((V)(50D)), ((V)(3D)), ((V)(0.8)), CH_28));
}
return o_1810;
return default;
}, 1, "build", true)).V;
}, 1, "speaker", true)).Put("juke", Fn((V _arrowThis1840, int _argc1833, V S_1839, V _a1836, V _a1837, V _a1838, V[] _rest1834) => {
return NewObj(5).Put("w", ((V)(64D))).Put("d", ((V)(44D))).Put("act", ((V)("party"))).Put("glow", Fn((V _arrowThis1848, int _argc1841, V v_1847, V _a1844, V _a1845, V _a1846, V[] _rest1842) => {
return (SEqS(v_1847, "on") ? NewObj(3).Put("y", ((V)(70D))).Put("r", ((V)(95D))).Put("c", ((V)("url(#gNeon)"))).V : V.Null);
}, 1, "glow", true)).Put("build", Fn((V _arrowThis1857, int _argc1849, V P_1855, V v_1856, V _a1853, V _a1854, V[] _rest1850) => {
V k_1858 = default;
V on_1859 = default;
V body_1860 = default;
V glow_1861 = default;
V o_1862 = default;
k_1858 = GetC(S_1839, "k", ref _ic[623]);
on_1859 = (SEqS(v_1856, "on") ? V.True : V.False);
if (SEqS(k_1858, "junk")) {
return new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-19D))), ((V)(62D)), ((V)(46D)), ((V)(4D)), Call(shade_23, V.Undef, OLD_33, ((V)(0.85))))).Add(Call(box_11, V.Undef, ((V)((-29D))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)(40D)), OLD_33)).Add(Call(box_11, V.Undef, ((V)(29D)), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)(40D)), OLD_33)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(62D)), ((V)(4D)), ((V)(40D)), OLD_33)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(62D)), ((V)(4D)), ((V)(40D)), OLD_33)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(0D)), ((V)(56D)), ((V)(12D)), ((V)(38D)), ((V)("#8a5a34")), NewObj(1).Put("r", ((V)(3D))).V)).Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(58D)), ((V)(2D)), ((V)(15D)), ((V)(1.4)), ((V)("#2b2b2b")))).Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(59.4)), ((V)(2D)), ((V)(5D)), ((V)(0.6)), ((V)("#e3946a")))).Add(Call(cyl_13, V.Undef, ((V)(20D)), ((V)(58D)), ((V)(12D)), ((V)(2D)), ((V)(10D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V)).Add(Call(cyl_13, V.Undef, ((V)(14D)), ((V)(58D)), ((V)((-12D))), ((V)(3D)), ((V)(26D)), GOLD_27, NewObj(1).Put("n", ((V)(8D))).V)).Add(Call(cyl_13, V.Undef, ((V)(14D)), ((V)(84D)), ((V)((-12D))), ((V)(16D)), ((V)(14D)), GOLD_27, NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.2))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))))).V)).Spread(Call(book_44, V.Undef, ((V)(0D)), ((V)(4D)), ((V)((-2D))), Arr(((V)("#8fa8a0")), ((V)("#c9a85a"))))).V;
}
body_1860 = (SEqS(k_1858, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_1858, "candy") ? GetC(P_1855, "b", ref _ic[624]) : ((V)("#a86b36"))));
glow_1861 = (SEqS(k_1858, "candy") ? GetC(P_1855, "a", ref _ic[625]) : ((V)((SEqS(k_1858, "royal") ? "#8f7bff" : "#ffa940"))));
o_1862 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(64D)), ((V)(70D)), ((V)(44D)), body_1860, NewObj(2).Put("r", ((V)(8D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(22D)), ((V)(52D)), ((V)(58D)), ((V)(1.5)), glow_1861, NewObj(1).Put("r", ((V)(6D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(0D)), ((V)(64D)), ((V)(36D)), ((V)(44D)), glow_1861, NewObj(2).Put("r", ((V)(32D))).Put("soft", ((V)(1D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(74D)), ((V)(22.6)), ((V)(46D)), ((V)(26D)), ((V)(1.5)), ((V)((Truthy(on_1859) ? "#fff1a8" : "#ffe2a6"))), NewObj(2).Put("r", ((V)(23D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(23.4)), ((V)(40D)), ((V)(18D)), ((V)(0.8)), Call(shade_23, V.Undef, body_1860, ((V)(0.6))), NewObj(1).Put("r", ((V)(3D))).V), Call(disc_18, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(22.8)), ((V)(8D)), ((V)(1.2)), ((V)("#3b2e28"))), Call(disc_18, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(24D)), ((V)(2.5)), ((V)(0.8)), GOLD_27));
if (SEqS(k_1858, "royal")) {
InvokeC(o_1862, "push", ref _ic[627], Call(prismZ_25, V.Undef, ((V)((-4D))), ((V)(4D)), InvokeC(Arr(Arr(((V)(0D)), ((V)(122D))), Arr(((V)(5D)), ((V)(110D))), Arr(((V)(16D)), ((V)(108D))), Arr(((V)(7D)), ((V)(100D))), Arr(((V)(10D)), ((V)(88D))), Arr(((V)(0D)), ((V)(95D))), Arr(((V)((-10D))), ((V)(88D))), Arr(((V)((-7D))), ((V)(100D))), Arr(((V)((-16D))), ((V)(108D))), Arr(((V)((-5D))), ((V)(110D)))), "filter", ref _ic[626], Fn((V _arrowThis1871, int _argc1863, V p_1869, V i_1870, V _a1867, V _a1868, V[] _rest1864) => {
return (((ToNum(i_1870) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true)), GOLD_27), Call(jewel_42, V.Undef, ((V)(0D)), ((V)(106D)), ((V)(0D)), ((V)(4D))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(4D)), ((V)(46D)), GOLD_27, NewObj(1).Put("r", ((V)(8D))).V));
}
if (SEqS(k_1858, "candy")) {
InvokeSpread(o_1862, "push", new ArrBuilder().Spread(Call(spr_39, V.Undef, ((V)(0D)), ((V)(104D)), ((V)(0D)), ((V)(40D)), ((V)(30D)), ((V)(7D)))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(104D)), ((V)(0D)), ((V)(8D)), ((V)("#e2554a")))).V);
}
if (SEqS(k_1858, "retro")) {
InvokeC(o_1862, "push", ref _ic[628], Call(box_11, V.Undef, ((V)((-26D))), ((V)(6D)), ((V)(23D)), ((V)(3D)), ((V)(58D)), ((V)(1D)), CH_28), Call(box_11, V.Undef, ((V)(26D)), ((V)(6D)), ((V)(23D)), ((V)(3D)), ((V)(58D)), ((V)(1D)), CH_28));
}
return o_1862;
return default;
}, 2, "build", true)).V;
}, 1, "juke", true)).Put("arcade", Fn((V _arrowThis1879, int _argc1872, V S_1878, V _a1875, V _a1876, V _a1877, V[] _rest1873) => {
return NewObj(5).Put("w", ((V)(70D))).Put("d", ((V)(60D))).Put("act", ((V)("play"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(54D))).V).Put("build", Fn((V _arrowThis1887, int _argc1880, V P_1886, V _a1883, V _a1884, V _a1885, V[] _rest1881) => {
V k_1888 = default;
V body_1889 = default;
V o_1890 = default;
k_1888 = GetC(S_1878, "k", ref _ic[629]);
body_1889 = (SEqS(k_1888, "candy") ? GetC(P_1886, "a", ref _ic[630]) : (SEqS(k_1888, "royal") ? ((V)("#f4f1ea")) : GetC(P_1886, "a", ref _ic[631])));
o_1890 = Arr();
InvokeC(o_1890, "push", ref _ic[632], Call(prism_24, V.Undef, ((V)((-30D))), ((V)(30D)), Arr(Arr(((V)((-24D))), ((V)(0D))), Arr(((V)(24D)), ((V)(0D))), Arr(((V)(24D)), ((V)(62D))), Arr(((V)(14D)), ((V)(112D))), Arr(((V)((-24D))), ((V)(120D)))), body_1889), Call(box_11, V.Undef, ((V)((-31D))), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(118D)), ((V)(48D)), (SEqS(k_1888, "royal") ? GOLD_27 : Call(shade_23, V.Undef, body_1889, ((V)(0.8))))), Call(box_11, V.Undef, ((V)(31D)), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(118D)), ((V)(48D)), (SEqS(k_1888, "royal") ? GOLD_27 : Call(shade_23, V.Undef, body_1889, ((V)(0.8))))));
Invoke(o_1890, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(74D)), ((V)(14D)), ((V)(46D)), ((V)(32D)), ((V)(2D)), ((V)("#2b2b33")), NewObj(1).Put("r", ((V)(4D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(77D)), ((V)(15.2)), ((V)(40D)), ((V)(26D)), ((V)(0.6)), ((V)((SEqS(k_1888, "candy") ? "#bfe4ff" : "#5ad0ff"))), NewObj(2).Put("r", ((V)(3D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)((-6D))), ((V)(86D)), ((V)(15.8)), ((V)(14D)), ((V)(6D)), ((V)(0.4)), ((V)("#ffd23f")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(22D)), ((V)(56D)), ((V)(5D)), ((V)(18D)), DK_31, NewObj(1).Put("r", ((V)(3D))).V), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(65D)), ((V)(24D)), ((V)(3D)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(65D)), ((V)(24D)), ((V)(1D)), ((V)(6D)), DK_31, NewObj(1).Put("n", ((V)(6D))).V), Call(ball_14, V.Undef, ((V)(6D)), ((V)(65D)), ((V)(24D)), ((V)(3D)), GetIdx(NE_26, 0D), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(ball_14, V.Undef, ((V)(16D)), ((V)(65D)), ((V)(22D)), ((V)(3D)), GetIdx(NE_26, 1D), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(110D)), ((V)(4D)), ((V)(50D)), ((V)(12D)), ((V)(2D)), ((V)("#fff1a8")), NewObj(2).Put("r", ((V)(3D))).Put("emit", ((V)(1D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(24.2)), ((V)(20D)), ((V)(14D)), ((V)(0.8)), ((V)("#3b3b3b")), NewObj(1).Put("r", ((V)(2D))).V));
if (SEqS(k_1888, "candy")) {
InvokeSpread(o_1890, "push", new ArrBuilder().Spread(Call(drips_40, V.Undef, ((V)(0D)), ((V)(120D)), ((V)((-6D))), ((V)(46D)), GetC(P_1886, "b", ref _ic[633]), ((V)(5D)))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(118D)), ((V)((-6D))), ((V)(8D)), ((V)("#e2554a")))).V);
}
if (SEqS(k_1888, "royal")) {
InvokeC(o_1890, "push", ref _ic[634], Call(jewel_42, V.Undef, ((V)(0D)), ((V)(122D)), ((V)((-14D))), ((V)(6D))));
}
return o_1890;
return default;
}, 1, "build", true)).V;
}, 1, "arcade", true)).Put("dj", Fn((V _arrowThis1898, int _argc1891, V S_1897, V _a1894, V _a1895, V _a1896, V[] _rest1892) => {
return NewObj(5).Put("w", ((V)(130D))).Put("d", ((V)(56D))).Put("act", ((V)("party"))).Put("glow", Fn((V _arrowThis1906, int _argc1899, V v_1905, V _a1902, V _a1903, V _a1904, V[] _rest1900) => {
return (SEqS(v_1905, "on") ? NewObj(3).Put("y", ((V)(60D))).Put("r", ((V)(100D))).Put("c", ((V)("url(#gNeon)"))).V : V.Null);
}, 1, "glow", true)).Put("build", Fn((V _arrowThis1915, int _argc1907, V P_1913, V v_1914, V _a1911, V _a1912, V[] _rest1908) => {
V k_1916 = default;
V on_1917 = default;
V body_1918 = default;
V o_1919 = default;
k_1916 = GetC(S_1897, "k", ref _ic[635]);
on_1917 = (SEqS(v_1914, "on") ? V.True : V.False);
body_1918 = (SEqS(k_1916, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_1916, "mod") ? ((V)("#2f2f3a")) : GetC(P_1913, "a", ref _ic[636])));
o_1919 = Arr();
InvokeC(o_1919, "push", ref _ic[637], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(130D)), ((V)(50D)), ((V)(52D)), body_1918, NewObj(2).Put("r", ((V)(6D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(134D)), ((V)(6D)), ((V)(56D)), (SEqS(k_1916, "royal") ? GOLD_27 : ((V)("#3d4048"))), NewObj(1).Put("r", ((V)(4D))).V));
{
double i_1920 = 0;
i_1920 = 0D;
while (true) {
if (!((i_1920 < 6D))) break;
InvokeC(o_1919, "push", ref _ic[638], Call(box_11, V.Undef, ((V)(((-50D) + (i_1920 * 20D)))), ((V)(10D)), ((V)(26.4)), ((V)(16D)), ((V)(30D)), ((V)(1D)), (SEqS(k_1916, "royal") ? GetIdx(Arr(((V)("#cfe6f7")), ((V)("#ffffff"))), (i_1920 % 2D)) : GetIdx(NE_26, i_1920)), NewObj(2).Put("r", ((V)(3D))).Put("emit", ((V)((Truthy(on_1917) ? 1D : 0D)))).V));
i_1920++;
}
}
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _ic[640], Fn((V _arrowThis1929, int _argc1922, V x_1928, V _a1925, V _a1926, V _a1927, V[] _rest1923) => {
return InvokeC(o_1919, "push", ref _ic[639], Call(cyl_13, V.Undef, x_1928, ((V)(56D)), ((V)(4D)), ((V)(18D)), ((V)(2D)), ((V)("#2b2b2b"))), Call(cyl_13, V.Undef, x_1928, ((V)(58D)), ((V)(4D)), ((V)(6D)), ((V)(0.6)), (SEqS(k_1916, "royal") ? GOLD_27 : ((V)("#4fe0d0"))), NewObj(1).Put("emit", ((V)(1D))).V), Call(cyl_13, V.Undef, Add(x_1928, ((V)(14D))), ((V)(58D)), ((V)((-8D))), ((V)(1.4)), ((V)(6D)), CH_28, NewObj(1).Put("n", ((V)(6D))).V));
}, 1, "", true));
InvokeC(o_1919, "push", ref _ic[641], Call(box_11, V.Undef, ((V)(0D)), ((V)(56D)), ((V)(4D)), ((V)(24D)), ((V)(3D)), ((V)(20D)), ((V)("#5a5f6a")), NewObj(1).Put("r", ((V)(2D))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(56D)), ((V)((-18D))), ((V)(34D)), ((V)(22D)), ((V)(2D)), ((V)("#3d4048")), NewObj(1).Put("r", ((V)(3D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(59D)), ((V)((-16.6))), ((V)(30D)), ((V)(18D)), ((V)(0.4)), ((V)("#6cc6ee")), NewObj(2).Put("r", ((V)(2D))).Put("emit", ((V)(1D))).V));
if (SEqS(k_1916, "royal")) {
InvokeC(o_1919, "push", ref _ic[642], Call(jewel_42, V.Undef, ((V)((-60D))), ((V)(56D)), ((V)(22D)), ((V)(4D))), Call(jewel_42, V.Undef, ((V)(60D)), ((V)(56D)), ((V)(22D)), ((V)(4D))));
}
if (SEqS(k_1916, "mod")) {
InvokeC(o_1919, "push", ref _ic[643], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26.6)), ((V)(126D)), ((V)(3D)), ((V)(0.6)), ((V)("#4fe0d0")), NewObj(1).Put("emit", ((V)(1D))).V));
}
return o_1919;
return default;
}, 2, "build", true)).V;
}, 1, "dj", true)).Put("pillar", Fn((V _arrowThis1937, int _argc1930, V S_1936, V _a1933, V _a1934, V _a1935, V[] _rest1931) => {
return NewObj(5).Put("w", ((V)(44D))).Put("d", ((V)(44D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis1944, int _argc1938, V _a1940, V _a1941, V _a1942, V _a1943, V[] _rest1939) => {
return NewObj(3).Put("y", ((V)(70D))).Put("r", ((V)(70D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1952, int _argc1945, V P_1951, V _a1948, V _a1949, V _a1950, V[] _rest1946) => {
V k_1953 = default;
V c_1954 = default;
V o_1955 = default;
k_1953 = GetC(S_1936, "k", ref _ic[644]);
c_1954 = (SEqS(k_1953, "royal") ? ((V)("#cfe6f7")) : (SEqS(k_1953, "mod") ? ((V)("#4fe0d0")) : GetC(P_1951, "a", ref _ic[645])));
o_1955 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(8D)), (SEqS(k_1953, "royal") ? GOLD_27 : DK_31)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(15D)), ((V)(110D)), c_1954, NewObj(2).Put("n", ((V)(16D))).Put("emit", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(118D)), ((V)(0D)), ((V)(20D)), ((V)(8D)), (SEqS(k_1953, "royal") ? GOLD_27 : DK_31)));
{
double y_1956 = 0;
y_1956 = 22D;
while (true) {
if (!((y_1956 < 118D))) break;
InvokeC(o_1955, "push", ref _ic[646], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(y_1956)), ((V)(0D)), ((V)(15.6)), ((V)(2D)), (SEqS(k_1953, "candy") ? GetIdx(NE_26, (((double)(ToInt32((y_1956 / 18D)) | ToInt32(0D))) % 6D)) : Call(mix_22, V.Undef, c_1954, ((V)("#ffffff")), ((V)(0.5)))), NewObj(2).Put("n", ((V)(16D))).Put("emit", ((V)(1D))).V));
y_1956 = (y_1956 + 18D);
}
}
if (SEqS(k_1953, "royal")) {
InvokeC(o_1955, "push", ref _ic[647], Call(jewel_42, V.Undef, ((V)(0D)), ((V)(126D)), ((V)(0D)), ((V)(8D))));
}
if (SEqS(k_1953, "candy")) {
InvokeC(o_1955, "push", ref _ic[649], Call(ball_14, V.Undef, ((V)(0D)), ((V)(126D)), ((V)(0D)), ((V)(14D)), GetC(P_1951, "b", ref _ic[648])));
}
return o_1955;
return default;
}, 1, "build", true)).V;
}, 1, "pillar", true)).Put("bar", Fn((V _arrowThis1965, int _argc1958, V S_1964, V _a1961, V _a1962, V _a1963, V[] _rest1959) => {
return NewObj(5).Put("w", ((V)(140D))).Put("d", ((V)(56D))).Put("act", ((V)("snack"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(54D))).V).Put("build", Fn((V _arrowThis1973, int _argc1966, V P_1972, V _a1969, V _a1970, V _a1971, V[] _rest1967) => {
V o_1974 = default;
o_1974 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(136D)), ((V)(50D)), ((V)(48D)), GetC(P_1972, "a", ref _ic[650]), NewObj(2).Put("r", ((V)(8D))).Put("bev", ((V)(2D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(140D)), ((V)(6D)), ((V)(54D)), (SEqS(GetC(P_1972, "b", ref _ic[652]), "#fffaf1") ? CR_29 : GetC(P_1972, "b", ref _ic[651])), NewObj(1).Put("r", ((V)(6D))).V), Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(24.4)), ((V)(130D)), ((V)(3D)), ((V)(0.8)), CH_28), Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(24.4)), ((V)(130D)), ((V)(3D)), ((V)(0.8)), CH_28));
InvokeC(Arr(((V)((-46D))), ((V)((-24D)))), "forEach", ref _ic[654], Fn((V _arrowThis1983, int _argc1975, V x_1981, V i_1982, V _a1979, V _a1980, V[] _rest1976) => {
return InvokeC(o_1974, "push", ref _ic[653], Call(cyl_13, V.Undef, x_1981, ((V)(56D)), ((V)(6D)), ((V)(6D)), ((V)(18D)), ((V)("#e2554a")), NewObj(2).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))))).Put("n", ((V)(10D))).V), Call(cyl_13, V.Undef, x_1981, ((V)(74D)), ((V)(6D)), ((V)(6.5)), ((V)(3D)), CR_29, NewObj(1).Put("n", ((V)(10D))).V), Call(cyl_13, V.Undef, Add(x_1981, ((V)(3D))), ((V)(74D)), ((V)(6D)), ((V)(0.8)), ((V)(12D)), ((V)("#e2554a")), NewObj(1).Put("n", ((V)(4D))).V), Call(ball_14, V.Undef, x_1981, ((V)(77D)), ((V)(6D)), ((V)(2.4)), ((V)("#e2554a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 2, "", true));
InvokeSpread(o_1974, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(20D)), ((V)(56D)), ((V)(0D)), ((V)(13D)), ((V)(16D)), ((V)("#e2554a")), NewObj(1).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D))))).V)).Spread(InvokeC(Arr(Arr(((V)(16D)), ((V)(0D))), Arr(((V)(24D)), ((V)(3D))), Arr(((V)(20D)), ((V)((-4D)))), Arr(((V)(14D)), ((V)(4D))), Arr(((V)(26D)), ((V)((-2D))))), "map", ref _ic[655], Fn((V _arrowThis1995, int _argc1984, V _a1986, V _a1987, V _a1988, V _a1989, V[] _rest1985) => {
V x_1992 = default;
V z_1994 = default;
{ V _t1990 = ListOf(_a1986);
{ V _t1991 = GetIdx(_t1990, 0D);
x_1992 = _t1991; }
{ V _t1993 = GetIdx(_t1990, 1D);
z_1994 = _t1993; }
}
return Call(ball_14, V.Undef, x_1992, ((V)(70D)), z_1994, ((V)(4D)), ((V)("#fff6d6")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V);
}, 1, "", true))).Add(Call(box_11, V.Undef, ((V)(48D)), ((V)(56D)), ((V)(0D)), ((V)(30D)), ((V)(3D)), ((V)(20D)), CR_29, NewObj(1).Put("r", ((V)(2D))).V)).Add(Call(ball_14, V.Undef, ((V)(42D)), ((V)(59D)), ((V)(0D)), ((V)(5D)), ((V)("#c98d52")), NewObj(1).Put("sy", ((V)(0.6))).V)).Add(Call(ball_14, V.Undef, ((V)(54D)), ((V)(59D)), ((V)(2D)), ((V)(5D)), ((V)("#c98d52")), NewObj(1).Put("sy", ((V)(0.6))).V)).V);
return o_1974;
return default;
}, 1, "build", true)).V;
}, 1, "bar", true)).V;
prismX_49 = prism_24;
S__50 = ((V)("style"));
Y__51 = ((V)("backyard"));
LV_52 = Arr(Arr(Arr(((V)("saggySofa")), ((V)("Saggy Sofa")), ((V)("living")), ((V)("sofa")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("crateTable")), ((V)("Crate Table")), ((V)("living")), ((V)("coffee")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("boxTV")), ((V)("Box TV")), ((V)("living")), ((V)("tv")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("dentedBowl")), ((V)("Dented Bowl")), ((V)("living")), ((V)("bowl")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("w_peel")), ((V)("Peeling Wallpaper")), S__50, ((V)("s:wall")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("f_boards")), ((V)("Creaky Boards")), S__50, ((V)("s:floor")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("win_crack")), ((V)("Cracked Window")), S__50, ((V)("s:win")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("l_bulb")), ((V)("Bare Bulb")), S__50, ((V)("s:light")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V)), Arr(Arr(((V)("icebox")), ((V)("Old Icebox")), ((V)("kitchen")), ((V)("fridge")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("rustyStove")), ((V)("Rusty Stove")), ((V)("kitchen")), ((V)("stove")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("wobblyCounter")), ((V)("Wobbly Counter")), ((V)("kitchen")), ((V)("counter")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("crateStool")), ((V)("Milk Crate Stool")), ((V)("kitchen")), ((V)("stool")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("patchedChair")), ((V)("Patched Armchair")), ((V)("living")), ((V)("armchair")), ((V)("junk"))), Arr(((V)("ragRug")), ((V)("Rag Rug")), ((V)("living")), ((V)("rug")), ((V)("junk"))), Arr(((V)("d_plank")), ((V)("Plank Door")), S__50, ((V)("s:door")), ((V)("junk"))), Arr(((V)("tinPlant")), ((V)("Tin Can Sprout")), ((V)("living")), ((V)("plant")), ((V)("junk")))), Arr(Arr(((V)("palletShelf")), ((V)("Crate Shelf")), ((V)("living")), ((V)("shelf")), ((V)("junk"))), Arr(((V)("thriftLamp")), ((V)("Thrift Lamp")), ((V)("living")), ((V)("lamp")), ((V)("junk"))), Arr(((V)("foldTable")), ((V)("Folding Table")), ((V)("kitchen")), ((V)("table")), ((V)("junk"))), Arr(((V)("oddChair")), ((V)("Odd Chair")), ((V)("kitchen")), ((V)("chair")), ((V)("junk"))), Arr(((V)("bucketSink")), ((V)("Bucket Sink")), ((V)("kitchen")), ((V)("counter")), ((V)("junk")), NewObj(1).Put("sink", ((V)(1D))).V), Arr(((V)("w_plaster")), ((V)("Patched Plaster")), S__50, ((V)("s:wall")), ((V)("junk"))), Arr(((V)("f_lino")), ((V)("Old Linoleum")), S__50, ((V)("s:floor")), ((V)("junk"))), Arr(((V)("a_cards")), ((V)("Postcard Wall")), S__50, ((V)("s:art")), ((V)("junk")))), Arr(Arr(((V)("washtub")), ((V)("Tin Washtub")), ((V)("bathroom")), ((V)("tub")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("chipBasin")), ((V)("Chipped Basin")), ((V)("bathroom")), ((V)("bsink")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("oldBasket")), ((V)("Laundry Basket")), ((V)("bathroom")), ((V)("basket")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("sackBag")), ((V)("Potato Sack Beanbag")), ((V)("living")), ((V)("pouf")), ((V)("junk"))), Arr(((V)("towelHook")), ((V)("Towel Hooks")), ((V)("bathroom")), ((V)("rack")), ((V)("junk"))), Arr(((V)("l_jar")), ((V)("Jar Lantern")), S__50, ((V)("s:light")), ((V)("junk"))), Arr(((V)("win_oil")), ((V)("Oilcloth Curtains")), S__50, ((V)("s:win")), ((V)("junk"))), Arr(((V)("bathMat")), ((V)("Rubber Bath Mat")), ((V)("bathroom")), ((V)("mat")), ((V)("junk")))), Arr(Arr(((V)("thriftSofa")), ((V)("Thrift Store Sofa")), ((V)("living")), ((V)("sofa")), ((V)("junk")), NewObj(1).Put("fix", ((V)(1D))).V), Arr(((V)("spoolTable")), ((V)("Cable Spool Table")), ((V)("living")), ((V)("coffee")), ((V)("junk")), NewObj(1).Put("spool", ((V)(1D))).V), Arr(((V)("radio")), ((V)("Radio Cabinet")), ((V)("living")), ((V)("tv")), ((V)("junk")), NewObj(1).Put("radio", ((V)(1D))).V), Arr(((V)("paintHutch")), ((V)("Painted Hutch")), ((V)("kitchen")), ((V)("hutch")), ((V)("junk"))), Arr(((V)("bathStool")), ((V)("Bath Stool")), ((V)("bathroom")), ((V)("stool")), ((V)("junk"))), Arr(((V)("oldShower")), ((V)("Pipe Shower")), ((V)("bathroom")), ((V)("shower")), ((V)("junk"))), Arr(((V)("t_ging")), ((V)("Gingham Trim")), S__50, ((V)("s:trim")), ((V)("junk"))), Arr(((V)("a_map")), ((V)("Old Map Poster")), S__50, ((V)("s:art")), ((V)("junk")))), Arr(Arr(((V)("oldMattress")), ((V)("Old Mattress")), ((V)("bedroom")), ((V)("bed")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("crateStand")), ((V)("Crate Nightstand")), ((V)("bedroom")), ((V)("nightstand")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("rickWard")), ((V)("Rickety Wardrobe")), ((V)("bedroom")), ((V)("wardrobe")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("floralSofa")), ((V)("Floral Loveseat")), ((V)("living")), ((V)("sofa")), ((V)("cot"))), Arr(((V)("ginghamChair")), ((V)("Gingham Armchair")), ((V)("living")), ((V)("armchair")), ((V)("cot"))), Arr(((V)("w_daisy")), ((V)("Daisy Wallpaper")), S__50, ((V)("s:wall")), ((V)("cot"))), Arr(((V)("f_oak")), ((V)("Honey Oak Floor")), S__50, ((V)("s:floor")), ((V)("cot"))), Arr(((V)("win_lace")), ((V)("Lace Curtains")), S__50, ((V)("s:win")), ((V)("cot")))), Arr(Arr(((V)("cotFridge")), ((V)("Butter Fridge")), ((V)("kitchen")), ((V)("fridge")), ((V)("cot"))), Arr(((V)("enamelStove")), ((V)("Enamel Stove")), ((V)("kitchen")), ((V)("stove")), ((V)("cot"))), Arr(((V)("farmCounter")), ((V)("Farmhouse Counter")), ((V)("kitchen")), ((V)("counter")), ((V)("cot"))), Arr(((V)("cotBed")), ((V)("Patchwork Bed")), ((V)("bedroom")), ((V)("bed")), ((V)("cot"))), Arr(((V)("quiltChest")), ((V)("Quilt Chest")), ((V)("bedroom")), ((V)("chest")), ((V)("cot"))), Arr(((V)("braidRug")), ((V)("Braided Rug")), ((V)("living")), ((V)("rug")), ((V)("cot"))), Arr(((V)("a_flowers")), ((V)("Pressed Flowers")), S__50, ((V)("s:art")), ((V)("cot"))), Arr(((V)("l_wicker")), ((V)("Wicker Pendant")), S__50, ((V)("s:light")), ((V)("cot")))), Arr(Arr(((V)("tireSwing")), ((V)("Tire Swing")), Y__51, ((V)("swing")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("oldSandbox")), ((V)("Old Sandbox")), Y__51, ((V)("sandbox")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("leakyPool")), ((V)("Leaky Paddling Pool")), Y__51, ((V)("pool")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("y_picket")), ((V)("Picket Fence")), Y__51, ((V)("s:fence")), ((V)("cot"))), Arr(((V)("g_clover")), ((V)("Clover Lawn")), Y__51, ((V)("s:ground")), ((V)("cot"))), Arr(((V)("cotStand")), ((V)("Cottage Nightstand")), ((V)("bedroom")), ((V)("nightstand")), ((V)("cot"))), Arr(((V)("cotWard")), ((V)("Cottage Wardrobe")), ((V)("bedroom")), ((V)("wardrobe")), ((V)("cot"))), Arr(((V)("wickerChair")), ((V)("Reading Armchair")), ((V)("bedroom")), ((V)("armchair")), ((V)("cot")))), Arr(Arr(((V)("clawTub")), ((V)("Clawfoot Tub")), ((V)("bathroom")), ((V)("tub")), ((V)("cot"))), Arr(((V)("washstand")), ((V)("Washstand")), ((V)("bathroom")), ((V)("bsink")), ((V)("cot"))), Arr(((V)("towelLadder")), ((V)("Towel Stand")), ((V)("bathroom")), ((V)("rack")), ((V)("cot"))), Arr(((V)("swingSet")), ((V)("Wooden Swing Set")), Y__51, ((V)("swing")), ((V)("cot"))), Arr(((V)("gardenBench")), ((V)("Garden Bench")), Y__51, ((V)("bench")), ((V)("cot"))), Arr(((V)("herbBox")), ((V)("Herb Planter")), ((V)("kitchen")), ((V)("plant")), ((V)("cot"))), Arr(((V)("w_tile")), ((V)("Cottage Tiles")), S__50, ((V)("s:wall")), ((V)("cot"))), Arr(((V)("t_pastel")), ((V)("Pastel Trim")), S__50, ((V)("s:trim")), ((V)("cot")))), Arr(Arr(((V)("cotTable")), ((V)("Farm Table")), ((V)("kitchen")), ((V)("table")), ((V)("cot"))), Arr(((V)("ladderChair")), ((V)("Ladder-back Chair")), ((V)("kitchen")), ((V)("chair")), ((V)("cot"))), Arr(((V)("cotShelf")), ((V)("Cottage Bookcase")), ((V)("living")), ((V)("shelf")), ((V)("cot"))), Arr(((V)("fringeLamp")), ((V)("Fringe Lamp")), ((V)("living")), ((V)("lamp")), ((V)("cot"))), Arr(((V)("cotDresser")), ((V)("Chest of Drawers")), ((V)("bedroom")), ((V)("dresser")), ((V)("cot"))), Arr(((V)("win_flower")), ((V)("Flower Box Window")), S__50, ((V)("s:win")), ((V)("cot"))), Arr(((V)("hammock")), ((V)("Rope Hammock")), Y__51, ((V)("hammock")), ((V)("cot"))), Arr(((V)("d_arch")), ((V)("Arched Door")), S__50, ((V)("s:door")), ((V)("cot")))), Arr(Arr(((V)("crateStage")), ((V)("Pallet Stage")), ((V)("dance")), ((V)("stage")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("boombox")), ((V)("Boombox")), ((V)("dance")), ((V)("speaker")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("recPlayer")), ((V)("Record Player")), ((V)("dance")), ((V)("juke")), ((V)("junk")), NewObj(1).Put("start", ((V)(1D))).V), Arr(((V)("boothSofa")), ((V)("Diner Booth Sofa")), ((V)("living")), ((V)("sofa")), ((V)("retro"))), Arr(((V)("vinylChair")), ((V)("Vinyl Armchair")), ((V)("living")), ((V)("armchair")), ((V)("retro"))), Arr(((V)("f_check")), ((V)("Checker Floor")), S__50, ((V)("s:floor")), ((V)("retro"))), Arr(((V)("w_burst")), ((V)("Starburst Wallpaper")), S__50, ((V)("s:wall")), ((V)("retro"))), Arr(((V)("l_neon")), ((V)("Neon Ring Light")), S__50, ((V)("s:light")), ((V)("retro")))), Arr(Arr(((V)("dinerFridge")), ((V)("Diner Fridge")), ((V)("kitchen")), ((V)("fridge")), ((V)("retro"))), Arr(((V)("chromeStove")), ((V)("Chrome Range")), ((V)("kitchen")), ((V)("stove")), ((V)("retro"))), Arr(((V)("sodaCounter")), ((V)("Soda Counter")), ((V)("kitchen")), ((V)("counter")), ((V)("retro"))), Arr(((V)("spinStool")), ((V)("Spin Stool")), ((V)("kitchen")), ((V)("stool")), ((V)("retro"))), Arr(((V)("formicaTable")), ((V)("Formica Table")), ((V)("kitchen")), ((V)("table")), ((V)("retro"))), Arr(((V)("dinerChair")), ((V)("Diner Chair")), ((V)("kitchen")), ((V)("chair")), ((V)("retro"))), Arr(((V)("a_clock")), ((V)("Atomic Clock")), S__50, ((V)("s:art")), ((V)("retro"))), Arr(((V)("win_port")), ((V)("Porthole Window")), S__50, ((V)("s:win")), ((V)("retro")))), Arr(Arr(((V)("jukebox")), ((V)("Jukebox")), ((V)("dance")), ((V)("juke")), ((V)("retro"))), Arr(((V)("arcade")), ((V)("Arcade Cabinet")), ((V)("dance")), ((V)("arcade")), ((V)("retro"))), Arr(((V)("l_disco")), ((V)("Disco Ball")), S__50, ((V)("s:light")), ((V)("retro"))), Arr(((V)("f_lightup")), ((V)("Light-Up Tiles")), S__50, ((V)("s:floor")), ((V)("retro"))), Arr(((V)("retroTV")), ((V)("Rounded TV")), ((V)("living")), ((V)("tv")), ((V)("retro"))), Arr(((V)("lavaLamp")), ((V)("Lava Lamp")), ((V)("living")), ((V)("lamp")), ((V)("retro"))), Arr(((V)("kidneyTable")), ((V)("Boomerang Table")), ((V)("living")), ((V)("coffee")), ((V)("retro"))), Arr(((V)("a_records")), ((V)("Record Wall")), S__50, ((V)("s:art")), ((V)("retro")))), Arr(Arr(((V)("pastelTub")), ((V)("Pastel Tub")), ((V)("bathroom")), ((V)("tub")), ((V)("retro"))), Arr(((V)("mintSink")), ((V)("Diner Sink")), ((V)("bathroom")), ((V)("bsink")), ((V)("retro"))), Arr(((V)("retroBed")), ((V)("Jet-Age Bed")), ((V)("bedroom")), ((V)("bed")), ((V)("retro"))), Arr(((V)("retroStand")), ((V)("Jet-Age Nightstand")), ((V)("bedroom")), ((V)("nightstand")), ((V)("retro"))), Arr(((V)("tulipDesk")), ((V)("Tulip Desk")), ((V)("bedroom")), ((V)("desk")), ((V)("retro"))), Arr(((V)("retroWard")), ((V)("Jet-Age Wardrobe")), ((V)("bedroom")), ((V)("wardrobe")), ((V)("retro"))), Arr(((V)("t_stripe")), ((V)("Racing Stripe Trim")), S__50, ((V)("s:trim")), ((V)("retro"))), Arr(((V)("d_jet")), ((V)("Jet-Age Door")), S__50, ((V)("s:door")), ((V)("retro")))), Arr(Arr(((V)("rocketSlide")), ((V)("Rocket Slide")), Y__51, ((V)("slide")), ((V)("retro"))), Arr(((V)("seesaw")), ((V)("Seesaw")), Y__51, ((V)("seesaw")), ((V)("retro"))), Arr(((V)("kiddiePool")), ((V)("Kiddie Pool")), Y__51, ((V)("pool")), ((V)("retro"))), Arr(((V)("lemonStand")), ((V)("Lemonade Stand")), Y__51, ((V)("stand")), ((V)("retro"))), Arr(((V)("kettleGrill")), ((V)("Kettle Grill")), Y__51, ((V)("grill")), ((V)("retro"))), Arr(((V)("speakerTower")), ((V)("Speaker Tower")), ((V)("dance")), ((V)("speaker")), ((V)("retro"))), Arr(((V)("snackBar")), ((V)("Snack Bar")), ((V)("dance")), ((V)("bar")), ((V)("retro"))), Arr(((V)("yl_tiki")), ((V)("Party String Lights")), Y__51, ((V)("s:ylight")), ((V)("retro")))), Arr(Arr(((V)("sectional")), ((V)("Low Sectional")), ((V)("living")), ((V)("sofa")), ((V)("mod"))), Arr(((V)("loungeChair")), ((V)("Lounge Chair")), ((V)("living")), ((V)("armchair")), ((V)("mod"))), Arr(((V)("slabTable")), ((V)("Slab Coffee Table")), ((V)("living")), ((V)("coffee")), ((V)("mod"))), Arr(((V)("flatTV")), ((V)("Flat TV")), ((V)("living")), ((V)("tv")), ((V)("mod"))), Arr(((V)("cubeShelf")), ((V)("Cube Shelf")), ((V)("living")), ((V)("shelf")), ((V)("mod"))), Arr(((V)("arcLamp")), ((V)("Arc Lamp")), ((V)("living")), ((V)("lamp")), ((V)("mod"))), Arr(((V)("snakePlant")), ((V)("Snake Plant")), ((V)("living")), ((V)("plant")), ((V)("mod"))), Arr(((V)("f_herring")), ((V)("Herringbone Floor")), S__50, ((V)("s:floor")), ((V)("mod")))), Arr(Arr(((V)("smartFridge")), ((V)("Double Fridge")), ((V)("kitchen")), ((V)("fridge")), ((V)("mod"))), Arr(((V)("induction")), ((V)("Induction Range")), ((V)("kitchen")), ((V)("stove")), ((V)("mod"))), Arr(((V)("island")), ((V)("Kitchen Island")), ((V)("kitchen")), ((V)("counter")), ((V)("mod"))), Arr(((V)("barStool")), ((V)("Bar Stool")), ((V)("kitchen")), ((V)("stool")), ((V)("mod"))), Arr(((V)("glassTable")), ((V)("Glass Table")), ((V)("kitchen")), ((V)("table")), ((V)("mod"))), Arr(((V)("shellChair")), ((V)("Moulded Chair")), ((V)("kitchen")), ((V)("chair")), ((V)("mod"))), Arr(((V)("w_linen")), ((V)("Linen Wall")), S__50, ((V)("s:wall")), ((V)("mod"))), Arr(((V)("l_globe")), ((V)("Globe Pendant")), S__50, ((V)("s:light")), ((V)("mod")))), Arr(Arr(((V)("soakTub")), ((V)("Soaking Tub")), ((V)("bathroom")), ((V)("tub")), ((V)("mod"))), Arr(((V)("vanity")), ((V)("Vessel Vanity")), ((V)("bathroom")), ((V)("bsink")), ((V)("mod"))), Arr(((V)("rainShower")), ((V)("Rain Shower")), ((V)("bathroom")), ((V)("shower")), ((V)("mod"))), Arr(((V)("towelRail")), ((V)("Towel Rail")), ((V)("bathroom")), ((V)("rack")), ((V)("mod"))), Arr(((V)("platBed")), ((V)("Platform Bed")), ((V)("bedroom")), ((V)("bed")), ((V)("mod"))), Arr(((V)("floatStand")), ((V)("Pedestal Nightstand")), ((V)("bedroom")), ((V)("nightstand")), ((V)("mod"))), Arr(((V)("slideWard")), ((V)("Sliding Wardrobe")), ((V)("bedroom")), ((V)("wardrobe")), ((V)("mod"))), Arr(((V)("win_big")), ((V)("Picture Window")), S__50, ((V)("s:win")), ((V)("mod")))), Arr(Arr(((V)("trampoline")), ((V)("Trampoline")), Y__51, ((V)("tramp")), ((V)("mod"))), Arr(((V)("modHouse")), ((V)("Modern Playhouse")), Y__51, ((V)("house")), ((V)("mod"))), Arr(((V)("lounger")), ((V)("Sun Lounger")), Y__51, ((V)("bench")), ((V)("mod"))), Arr(((V)("firePit")), ((V)("Fire Pit")), Y__51, ((V)("grill")), ((V)("mod"))), Arr(((V)("splashPool")), ((V)("Splash Pool")), Y__51, ((V)("pool")), ((V)("mod"))), Arr(((V)("y_slat")), ((V)("Slat Fence")), Y__51, ((V)("s:fence")), ((V)("mod"))), Arr(((V)("g_patio")), ((V)("Stone Patio")), Y__51, ((V)("s:ground")), ((V)("mod"))), Arr(((V)("modDesk")), ((V)("Writing Desk")), ((V)("bedroom")), ((V)("desk")), ((V)("mod")))), Arr(Arr(((V)("djBooth")), ((V)("DJ Booth")), ((V)("dance")), ((V)("dj")), ((V)("mod"))), Arr(((V)("ledPillar")), ((V)("LED Pillar")), ((V)("dance")), ((V)("pillar")), ((V)("mod"))), Arr(((V)("glowStage")), ((V)("Glow Stage")), ((V)("dance")), ((V)("stage")), ((V)("mod"))), Arr(((V)("soundTower")), ((V)("Sound Tower")), ((V)("dance")), ((V)("speaker")), ((V)("mod"))), Arr(((V)("a_canvas")), ((V)("Gallery Canvas")), S__50, ((V)("s:art")), ((V)("mod"))), Arr(((V)("t_min")), ((V)("Minimal Trim")), S__50, ((V)("s:trim")), ((V)("mod"))), Arr(((V)("d_flush")), ((V)("Flush Door")), S__50, ((V)("s:door")), ((V)("mod"))), Arr(((V)("lowDresser")), ((V)("Low Dresser")), ((V)("bedroom")), ((V)("dresser")), ((V)("mod")))), Arr(Arr(((V)("marshSofa")), ((V)("Marshmallow Sofa")), ((V)("living")), ((V)("sofa")), ((V)("candy"))), Arr(((V)("gumPouf")), ((V)("Gumdrop Pouf")), ((V)("living")), ((V)("pouf")), ((V)("candy"))), Arr(((V)("macaronTable")), ((V)("Macaron Table")), ((V)("living")), ((V)("coffee")), ((V)("candy"))), Arr(((V)("cloudLamp")), ((V)("Cloud Lamp")), ((V)("living")), ((V)("lamp")), ((V)("candy"))), Arr(((V)("lollyPlant")), ((V)("Lollipop Plant")), ((V)("living")), ((V)("plant")), ((V)("candy"))), Arr(((V)("w_candy")), ((V)("Candy Stripe Wall")), S__50, ((V)("s:wall")), ((V)("candy"))), Arr(((V)("f_wafer")), ((V)("Wafer Floor")), S__50, ((V)("s:floor")), ((V)("candy"))), Arr(((V)("gummyRug")), ((V)("Gummy Rug")), ((V)("living")), ((V)("rug")), ((V)("candy")))), Arr(Arr(((V)("iceFridge")), ((V)("Ice-Cream Fridge")), ((V)("kitchen")), ((V)("fridge")), ((V)("candy"))), Arr(((V)("cupOven")), ((V)("Cupcake Oven")), ((V)("kitchen")), ((V)("stove")), ((V)("candy"))), Arr(((V)("candyCounter")), ((V)("Candy Counter")), ((V)("kitchen")), ((V)("counter")), ((V)("candy"))), Arr(((V)("cookieTable")), ((V)("Cookie Table")), ((V)("kitchen")), ((V)("table")), ((V)("candy"))), Arr(((V)("lollyStool")), ((V)("Lollipop Stool")), ((V)("kitchen")), ((V)("stool")), ((V)("candy"))), Arr(((V)("gumChair")), ((V)("Gumdrop Chair")), ((V)("kitchen")), ((V)("chair")), ((V)("candy"))), Arr(((V)("l_sprinkle")), ((V)("Sprinkle Lights")), S__50, ((V)("s:light")), ((V)("candy"))), Arr(((V)("win_bonbon")), ((V)("Bonbon Window")), S__50, ((V)("s:win")), ((V)("candy")))), Arr(Arr(((V)("bubbleTub")), ((V)("Bubble Tub")), ((V)("bathroom")), ((V)("tub")), ((V)("candy"))), Arr(((V)("gumSink")), ((V)("Gumball Sink")), ((V)("bathroom")), ((V)("bsink")), ((V)("candy"))), Arr(((V)("rainbowShower")), ((V)("Rainbow Shower")), ((V)("bathroom")), ((V)("shower")), ((V)("candy"))), Arr(((V)("taffyRack")), ((V)("Taffy Towel Rack")), ((V)("bathroom")), ((V)("rack")), ((V)("candy"))), Arr(((V)("cloudBed")), ((V)("Cloud Bed")), ((V)("bedroom")), ((V)("bed")), ((V)("candy"))), Arr(((V)("cupStand")), ((V)("Cupcake Nightstand")), ((V)("bedroom")), ((V)("nightstand")), ((V)("candy"))), Arr(((V)("candyWard")), ((V)("Candy Wardrobe")), ((V)("bedroom")), ((V)("wardrobe")), ((V)("candy"))), Arr(((V)("a_rainbow")), ((V)("Rainbow Art")), S__50, ((V)("s:art")), ((V)("candy")))), Arr(Arr(((V)("rainbowSlide")), ((V)("Rainbow Slide")), Y__51, ((V)("slide")), ((V)("candy"))), Arr(((V)("candySwing")), ((V)("Candy Cane Swing")), Y__51, ((V)("swing")), ((V)("candy"))), Arr(((V)("gumballGo")), ((V)("Gumball Spinner")), Y__51, ((V)("merry")), ((V)("candy"))), Arr(((V)("jellyTramp")), ((V)("Jelly Trampoline")), Y__51, ((V)("tramp")), ((V)("candy"))), Arr(((V)("gingerHouse")), ((V)("Gingerbread House")), Y__51, ((V)("house")), ((V)("candy"))), Arr(((V)("lollyTree")), ((V)("Lollipop Tree")), Y__51, ((V)("tree")), ((V)("candy"))), Arr(((V)("y_cane")), ((V)("Candy Cane Fence")), Y__51, ((V)("s:fence")), ((V)("candy"))), Arr(((V)("g_mint")), ((V)("Mint Meadow")), Y__51, ((V)("s:ground")), ((V)("candy")))), Arr(Arr(((V)("jellyStage")), ((V)("Jellybean Stage")), ((V)("dance")), ((V)("stage")), ((V)("candy"))), Arr(((V)("candyJuke")), ((V)("Candy Jukebox")), ((V)("dance")), ((V)("juke")), ((V)("candy"))), Arr(((V)("cloudSpeaker")), ((V)("Cloud Speaker")), ((V)("dance")), ((V)("speaker")), ((V)("candy"))), Arr(((V)("sweetArcade")), ((V)("Sweet Arcade")), ((V)("dance")), ((V)("arcade")), ((V)("candy"))), Arr(((V)("gummyPillar")), ((V)("Gummy Light Pillar")), ((V)("dance")), ((V)("pillar")), ((V)("candy"))), Arr(((V)("t_frost")), ((V)("Frosted Trim")), S__50, ((V)("s:trim")), ((V)("candy"))), Arr(((V)("d_ginger")), ((V)("Gingerbread Door")), S__50, ((V)("s:door")), ((V)("candy"))), Arr(((V)("candyDresser")), ((V)("Candy Dresser")), ((V)("bedroom")), ((V)("dresser")), ((V)("candy")))), Arr(Arr(((V)("throneSofa")), ((V)("Velvet Throne Sofa")), ((V)("living")), ((V)("sofa")), ((V)("royal"))), Arr(((V)("royalChair")), ((V)("Royal Armchair")), ((V)("living")), ((V)("armchair")), ((V)("royal"))), Arr(((V)("marbleTable")), ((V)("Marble Table")), ((V)("living")), ((V)("coffee")), ((V)("royal"))), Arr(((V)("royalTV")), ((V)("Gilded Screen")), ((V)("living")), ((V)("tv")), ((V)("royal"))), Arr(((V)("goldShelf")), ((V)("Golden Bookcase")), ((V)("living")), ((V)("shelf")), ((V)("royal"))), Arr(((V)("candelabra")), ((V)("Candelabra")), ((V)("living")), ((V)("lamp")), ((V)("royal"))), Arr(((V)("palmUrn")), ((V)("Palace Fern")), ((V)("living")), ((V)("plant")), ((V)("royal"))), Arr(((V)("w_damask")), ((V)("Damask Wallpaper")), S__50, ((V)("s:wall")), ((V)("royal")))), Arr(Arr(((V)("royalFridge")), ((V)("Royal Fridge")), ((V)("kitchen")), ((V)("fridge")), ((V)("royal"))), Arr(((V)("palaceRange")), ((V)("Palace Range")), ((V)("kitchen")), ((V)("stove")), ((V)("royal"))), Arr(((V)("marbleCounter")), ((V)("Marble Counter")), ((V)("kitchen")), ((V)("counter")), ((V)("royal"))), Arr(((V)("banquet")), ((V)("Banquet Table")), ((V)("kitchen")), ((V)("table")), ((V)("royal"))), Arr(((V)("throneChair")), ((V)("Throne Chair")), ((V)("kitchen")), ((V)("chair")), ((V)("royal"))), Arr(((V)("velvetStool")), ((V)("Velvet Stool")), ((V)("kitchen")), ((V)("stool")), ((V)("royal"))), Arr(((V)("l_chand")), ((V)("Crystal Chandelier")), S__50, ((V)("s:light")), ((V)("royal"))), Arr(((V)("f_marble")), ((V)("Marble Floor")), S__50, ((V)("s:floor")), ((V)("royal")))), Arr(Arr(((V)("goldTub")), ((V)("Golden Tub")), ((V)("bathroom")), ((V)("tub")), ((V)("royal"))), Arr(((V)("marbleBasin")), ((V)("Marble Basin")), ((V)("bathroom")), ((V)("bsink")), ((V)("royal"))), Arr(((V)("crystalShower")), ((V)("Crystal Shower")), ((V)("bathroom")), ((V)("shower")), ((V)("royal"))), Arr(((V)("canopyBed")), ((V)("Canopy Bed")), ((V)("bedroom")), ((V)("bed")), ((V)("royal"))), Arr(((V)("royalStand")), ((V)("Royal Nightstand")), ((V)("bedroom")), ((V)("nightstand")), ((V)("royal"))), Arr(((V)("armoire")), ((V)("Grand Armoire")), ((V)("bedroom")), ((V)("wardrobe")), ((V)("royal"))), Arr(((V)("win_arch")), ((V)("Palace Window")), S__50, ((V)("s:win")), ((V)("royal"))), Arr(((V)("a_portrait")), ((V)("Royal Portrait")), S__50, ((V)("s:art")), ((V)("royal")))), Arr(Arr(((V)("castleSlide")), ((V)("Castle Slide")), Y__51, ((V)("slide")), ((V)("royal"))), Arr(((V)("royalSwing")), ((V)("Royal Swing")), Y__51, ((V)("swing")), ((V)("royal"))), Arr(((V)("skyFountain")), ((V)("Sky Fountain")), Y__51, ((V)("fountain")), ((V)("royal"))), Arr(((V)("carousel")), ((V)("Carousel")), Y__51, ((V)("merry")), ((V)("royal"))), Arr(((V)("castleHouse")), ((V)("Castle Playhouse")), Y__51, ((V)("house")), ((V)("royal"))), Arr(((V)("topiary")), ((V)("Topiary")), Y__51, ((V)("bush")), ((V)("royal"))), Arr(((V)("y_gold")), ((V)("Golden Gate Fence")), Y__51, ((V)("s:fence")), ((V)("royal"))), Arr(((V)("g_cloud")), ((V)("Cloud Lawn")), Y__51, ((V)("s:ground")), ((V)("royal")))), Arr(Arr(((V)("royalStage")), ((V)("Royal Stage")), ((V)("dance")), ((V)("stage")), ((V)("royal"))), Arr(((V)("starJuke")), ((V)("Star Jukebox")), ((V)("dance")), ((V)("juke")), ((V)("royal"))), Arr(((V)("goldSpeaker")), ((V)("Golden Speaker")), ((V)("dance")), ((V)("speaker")), ((V)("royal"))), Arr(((V)("crystalDJ")), ((V)("Crystal DJ Booth")), ((V)("dance")), ((V)("dj")), ((V)("royal"))), Arr(((V)("skyPillar")), ((V)("Sky Pillar")), ((V)("dance")), ((V)("pillar")), ((V)("royal"))), Arr(((V)("t_gold")), ((V)("Gold Leaf Trim")), S__50, ((V)("s:trim")), ((V)("royal"))), Arr(((V)("d_palace")), ((V)("Palace Door")), S__50, ((V)("s:door")), ((V)("royal"))), Arr(((V)("f_ballroom")), ((V)("Starry Ballroom")), S__50, ((V)("s:floor")), ((V)("royal")))));
HIDDEN_53 = Arr(Arr(((V)("t_scuff")), ((V)("Scuffed Trim")), S__50, ((V)("s:trim")), ((V)("junk"))), Arr(((V)("d_scuff")), ((V)("Scuffed Door")), S__50, ((V)("s:door")), ((V)("junk"))), Arr(((V)("a_none")), ((V)("Bare Wall")), S__50, ((V)("s:art")), ((V)("junk"))), Arr(((V)("y_broken")), ((V)("Broken Fence")), Y__51, ((V)("s:fence")), ((V)("junk"))), Arr(((V)("g_patchy")), ((V)("Patchy Lawn")), Y__51, ((V)("s:ground")), ((V)("junk"))), Arr(((V)("yl_none")), ((V)("No Lights")), Y__51, ((V)("s:ylight")), ((V)("junk"))));
WT_54 = NewObj(61).Put("sofa", ((V)(1.8))).Put("armchair", ((V)(1.3))).Put("coffee", ((V)(1D))).Put("tv", ((V)(1.6))).Put("shelf", ((V)(1.3))).Put("lamp", ((V)(0.8))).Put("plant", ((V)(0.5))).Put("rug", ((V)(0.7))).Put("mat", ((V)(0.5))).Put("pouf", ((V)(0.8))).Put("bowl", ((V)(0.3))).Put("fridge", ((V)(1.8))).Put("stove", ((V)(1.6))).Put("counter", ((V)(1.2))).Put("hutch", ((V)(1.3))).Put("table", ((V)(1.2))).Put("chair", ((V)(0.7))).Put("stool", ((V)(0.5))).Put("tub", ((V)(2D))).Put("bsink", ((V)(1.1))).Put("basket", ((V)(0.4))).Put("rack", ((V)(0.5))).Put("shower", ((V)(1.6))).Put("bed", ((V)(2D))).Put("nightstand", ((V)(0.7))).Put("wardrobe", ((V)(1.5))).Put("dresser", ((V)(1.2))).Put("desk", ((V)(1.1))).Put("chest", ((V)(0.9))).Put("swing", ((V)(1.8))).Put("sandbox", ((V)(1.2))).Put("pool", ((V)(1.6))).Put("bench", ((V)(1D))).Put("hammock", ((V)(1.2))).Put("slide", ((V)(1.8))).Put("seesaw", ((V)(1.3))).Put("stand", ((V)(1.2))).Put("grill", ((V)(1.1))).Put("tramp", ((V)(1.8))).Put("house", ((V)(2.2))).Put("merry", ((V)(2D))).Put("fountain", ((V)(2D))).Put("tree", ((V)(1.2))).Put("bush", ((V)(0.6))).Put("stage", ((V)(2.2))).Put("speaker", ((V)(0.9))).Put("juke", ((V)(1.8))).Put("arcade", ((V)(1.8))).Put("dj", ((V)(2.2))).Put("pillar", ((V)(1D))).Put("bar", ((V)(1.3))).Put("wall", ((V)(1.2))).Put("floor", ((V)(1.3))).Put("trim", ((V)(0.6))).Put("win", ((V)(0.9))).Put("light", ((V)(0.7))).Put("art", ((V)(0.6))).Put("door", ((V)(0.8))).Put("fence", ((V)(1.2))).Put("ground", ((V)(1.3))).Put("ylight", ((V)(0.8))).V;
SURF_55 = NewObj(0).V;
ITEMS_56 = Arr();
add_57 = Fn((V _arrowThis2005, int _argc1996, V row_2002, V lv_2003, V hidden_2004, V _a2001, V[] _rest1997) => {
V id_2006 = default;
V n_2007 = default;
V room_2008 = default;
V arch_2009 = default;
V band_2010 = default;
V ex_2011 = default;
V e_2012 = default;
V isS_2013 = default;
V kind_2014 = default;
double price_2015 = 0;
V meta_2016 = default;
{ V _t2017 = row_2002;
{ V _t2018 = ListOf(_t2017);
{ V _t2019 = GetIdx(_t2018, 0D);
id_2006 = _t2019; }
{ V _t2020 = GetIdx(_t2018, 1D);
n_2007 = _t2020; }
{ V _t2021 = GetIdx(_t2018, 2D);
room_2008 = _t2021; }
{ V _t2022 = GetIdx(_t2018, 3D);
arch_2009 = _t2022; }
{ V _t2023 = GetIdx(_t2018, 4D);
band_2010 = _t2023; }
{ V _t2024 = GetIdx(_t2018, 5D);
ex_2011 = _t2024; }
} }
e_2012 = (ex_2011 is var _t2025 && Truthy(_t2025) ? _t2025 : NewObj(0).V);
isS_2013 = InvokeC(arch_2009, "startsWith", ref _ic[656], ((V)("s:")));
kind_2014 = (Truthy(isS_2013) ? InvokeC(arch_2009, "slice", ref _ic[657], ((V)(2D))) : arch_2009);
price_2015 = (Truthy((GetC(e_2012, "start", ref _ic[658]) is var _t2027 && Truthy(_t2027) ? _t2027 : hidden_2004)) ? 0D : (Round((((50D + (ToNum(lv_2003) * 28D)) * ToNum((GetK(WT_54, kind_2014) is var _t2026 && Truthy(_t2026) ? _t2026 : ((V)(1D))))) / 10D)) * 10D));
meta_2016 = NewObj(10).Put("id", id_2006).Put("n", n_2007).Put("room", room_2008).Put("lv", lv_2003).Put("band", band_2010).Put("arch", kind_2014).Put("price", ((V)(price_2015))).Put("start", (!(!(Truthy(GetC(e_2012, "start", ref _ic[659])))) ? V.True : V.False)).Put("hidden", (!(!(Truthy(hidden_2004))) ? V.True : V.False)).Put("surf", isS_2013).V;
if (Truthy(isS_2013)) {
SetK(SURF_55, id_2006, meta_2016);
} else {
V S_2028 = default;
V D_2029 = default;
S_2028 = Object_assign(NewObj(1).Put("k", band_2010).V, e_2012);
D_2029 = InvokeK(A_48, kind_2014, S_2028);
Object_assign(D_2029, NewObj(10).Put("n", n_2007).Put("cat", room_2008).Put("price", ((V)(price_2015))).Put("cols", GetC(GetK(BK_37, band_2010), "cols", ref _ic[660])).Put("lv", lv_2003).Put("band", band_2010).Put("arch", kind_2014).Put("room", room_2008).Put("start", (!(!(Truthy(GetC(e_2012, "start", ref _ic[661])))) ? V.True : V.False)).Put("id", id_2006).V);
SetK(GetC(X_8, "CAT", ref _ic[662]), id_2006, D_2029);
}
if (!(Truthy(hidden_2004))) {
InvokeC(ITEMS_56, "push", ref _ic[663], meta_2016);
}
return default;
}, 3, "", true);
InvokeC(LV_52, "forEach", ref _ic[665], Fn((V _arrowThis2038, int _argc2030, V rows_2036, V i_2037, V _a2034, V _a2035, V[] _rest2031) => {
return InvokeC(rows_2036, "forEach", ref _ic[664], Fn((V _arrowThis2046, int _argc2039, V r_2045, V _a2042, V _a2043, V _a2044, V[] _rest2040) => {
return Call(add_57, V.Undef, r_2045, Add(i_2037, ((V)(1D))));
}, 1, "", true));
}, 2, "", true));
InvokeC(HIDDEN_53, "forEach", ref _ic[666], Fn((V _arrowThis2054, int _argc2047, V r_2053, V _a2050, V _a2051, V _a2052, V[] _rest2048) => {
return Call(add_57, V.Undef, r_2053, ((V)(0D)), ((V)(1D)));
}, 1, "", true));
Set(X_8, "BANDS", BANDS_36);
Set(X_8, "SURF", SURF_55);
Set(X_8, "ITEMS", ITEMS_56);
Set(X_8, "ARCH", A_48);
Set(X_8, "bandOf", Fn((V _arrowThis2062, int _argc2055, V lv_2061, V _a2058, V _a2059, V _a2060, V[] _rest2056) => {
return (InvokeC(BANDS_36, "find", ref _ic[669], Fn((V _arrowThis2070, int _argc2063, V b_2069, V _a2066, V _a2067, V _a2068, V[] _rest2064) => {
return ((Ge(lv_2061, GetIdx(GetC(b_2069, "lv", ref _ic[667]), 0D)) && Le(lv_2061, GetIdx(GetC(b_2069, "lv", ref _ic[668]), 1D))) ? V.True : V.False);
}, 1, "", true)) is var _t2071 && Truthy(_t2071) ? _t2071 : GetIdx(BANDS_36, 0D));
}, 1, "", true));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
