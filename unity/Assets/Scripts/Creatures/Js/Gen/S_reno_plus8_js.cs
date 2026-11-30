// reno-plus8.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus8_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(115);
_mc = NewMC(148);
_sh = new Shape[183];
_ln = new string[][] {
new string[] { "mat", "soft" },
new string[] { "k", "n", "shine" },
new string[] { "w", "d", "round" },
new string[] { "n", "rg" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "k", "n", "soft", "sy" },
new string[] { "sx" },
new string[] { "build", "wrap" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "r", "bev" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "build", "wrap" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n", "rz" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "k", "n", "sy" },
new string[] { "k", "n" },
new string[] { "build", "wrap" },
new string[] { "defs", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "glow" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "sx", "sy", "sz", "k", "n" },
new string[] { "n", "rz", "rg" },
new string[] { "k", "n", "sy" },
new string[] { "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "n", "rz" },
new string[] { "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "round" },
new string[] { "n", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "ax", "sh", "c", "a", "b", "yaw", "n", "rings", "col", "mat" },
new string[] { "build", "wrap" },
new string[] { "build", "wrap" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "n", "shine", "rg" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "build", "wrap" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sx", "sy", "sz", "k", "n" },
new string[] { "sx", "sy", "sz", "k", "n" },
new string[] { "sx", "sy", "sz", "k", "n" },
new string[] { "build", "wrap" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "round" },
new string[] { "n", "shine", "rg" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "i", "a", "b", "m", "dep" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "n" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "kind", "modes", "modeLbl", "live", "note" },
new string[] { "spec", "kind", "modes", "modeLbl", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "name", "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "name", "spec", "note" },
new string[] { "YRD-031", "YRD-067", "YRD-071", "YRD-064", "YRD-027", "YRD-047", "YRD-050", "YRD-070", "YRD-013", "YRD-033", "YRD-006", "YRD-029", "YRD-069", "YRD-009", "YRD-049", "YRD-012" },
new string[] { "fb", "kOf", "LEAF", "LEAFT", "sprinkle", "fruitOn", "sway", "flower5", "stageOf", "V3", "LT", "dot" }
};
Call(Named(boot_79 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic74 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cyl_13 = default;
V ball_14 = default;
V arcW_15 = default;
V prism_16 = default;
V prismZ_17 = default;
V f1_18 = default;
V rep_19 = default;
V rng_20 = default;
V n4_21 = default;
V P2_22 = default;
V planeH_23 = default;
V plane_24 = default;
V planeX_25 = default;
V an_26 = default;
V BLUR_27 = default;
V bbOf_28 = default;
V mt_29 = default;
V wd_30 = default;
V cer_31 = default;
V pt_32 = default;
V tex_33 = default;
V atV_34 = default;
V once_35 = default;
V onceT_36 = default;
V G_37 = default;
V L_38 = default;
V ellPts_39 = default;
V lp_40 = default;
V sp_41 = default;
V quad_42 = default;
V planeT_43 = default;
V facing_44 = default;
V tube_45 = default;
V curve_46 = default;
V water_47 = default;
V WP_48 = default;
V WDEF_49 = default;
V FDEF_50 = default;
V smoke_51 = default;
V glowE_52 = default;
V isPlay_53 = default;
V N_54 = default;
double PI_55 = 0;
V GOLD_56 = default;
V CH_57 = default;
V B_58 = default;
V fb_59 = default;
V kOf_60 = default;
V V3_61 = default;
V LT_62 = default;
V dot_63 = default;
V LEAF_64 = default;
V LEAFT_65 = default;
V sprinkle_66 = default;
V fruitOn_67 = default;
V sway_68 = default;
V flower5_69 = default;
V stageOf_70 = default;
V GROW_71 = default;
V GROWT_72 = default;
V edit7_73 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic74[0]), "RenoDraw", ref _ic74[1]);
X_9 = GetC(GV("window", ref _ic74[2]), "House3D", ref _ic74[3]);
if (!(Truthy(((((RD_8 is var _t75 && !Truthy(_t75) ? _t75 : GetC(RD_8, "PLUS7", ref _ic74[4])) is var _t76 && !Truthy(_t76) ? _t76 : GetC(RD_8, "H7", ref _ic74[5])) is var _t77 && !Truthy(_t77) ? _t77 : X_9) is var _t78 && !Truthy(_t78) ? _t78 : GetC(X_9, "K", ref _ic74[6]))))) {
Call(GV("setTimeout", ref _ic74[7]), V.Undef, boot_79.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS8", ref _ic74[8]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic74[9]);
{ V _t80 = K_10;
if (_t80.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t80));
{ V _t81 = Get(_t80, "solid");
solid_11 = _t81; }
{ V _t82 = Get(_t80, "box");
box_12 = _t82; }
{ V _t83 = Get(_t80, "cyl");
cyl_13 = _t83; }
{ V _t84 = Get(_t80, "ball");
ball_14 = _t84; }
{ V _t85 = Get(_t80, "arcW");
arcW_15 = _t85; }
{ V _t86 = Get(_t80, "prism");
prism_16 = _t86; }
{ V _t87 = Get(_t80, "prismZ");
prismZ_17 = _t87; }
{ V _t88 = Get(_t80, "f1");
f1_18 = _t88; } }
{ V _t89 = GetC(RD_8, "H3", ref _ic74[10]);
if (_t89.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t89));
{ V _t90 = Get(_t89, "rep");
rep_19 = _t90; }
{ V _t91 = Get(_t89, "rng");
rng_20 = _t91; }
{ V _t92 = Get(_t89, "n4");
n4_21 = _t92; }
{ V _t93 = Get(_t89, "P2");
P2_22 = _t93; }
{ V _t94 = Get(_t89, "planeH");
planeH_23 = _t94; }
{ V _t95 = Get(_t89, "plane");
plane_24 = _t95; }
{ V _t96 = Get(_t89, "planeX");
planeX_25 = _t96; }
{ V _t97 = Get(_t89, "an");
an_26 = _t97; }
{ V _t98 = Get(_t89, "BLUR");
BLUR_27 = _t98; }
{ V _t99 = Get(_t89, "bbOf");
bbOf_28 = _t99; }
{ V _t100 = Get(_t89, "mt");
mt_29 = _t100; }
{ V _t101 = Get(_t89, "wd");
wd_30 = _t101; }
{ V _t102 = Get(_t89, "cer");
cer_31 = _t102; }
{ V _t103 = Get(_t89, "pt");
pt_32 = _t103; }
{ V _t104 = Get(_t89, "tex");
tex_33 = _t104; } }
{ V _t105 = GetC(RD_8, "H7", ref _ic74[11]);
if (_t105.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t105));
{ V _t106 = Get(_t105, "atV");
atV_34 = _t106; }
{ V _t107 = Get(_t105, "once");
once_35 = _t107; }
{ V _t108 = Get(_t105, "onceT");
onceT_36 = _t108; }
{ V _t109 = Get(_t105, "G");
G_37 = _t109; }
{ V _t110 = Get(_t105, "L");
L_38 = _t110; }
{ V _t111 = Get(_t105, "ellPts");
ellPts_39 = _t111; }
{ V _t112 = Get(_t105, "lp");
lp_40 = _t112; }
{ V _t113 = Get(_t105, "sp");
sp_41 = _t113; }
{ V _t114 = Get(_t105, "quad");
quad_42 = _t114; }
{ V _t115 = Get(_t105, "planeT");
planeT_43 = _t115; }
{ V _t116 = Get(_t105, "facing");
facing_44 = _t116; }
{ V _t117 = Get(_t105, "tube");
tube_45 = _t117; }
{ V _t118 = Get(_t105, "curve");
curve_46 = _t118; }
{ V _t119 = Get(_t105, "water");
water_47 = _t119; }
{ V _t120 = Get(_t105, "WP");
WP_48 = _t120; }
{ V _t121 = Get(_t105, "WDEF");
WDEF_49 = _t121; }
{ V _t122 = Get(_t105, "FDEF");
FDEF_50 = _t122; }
{ V _t123 = Get(_t105, "smoke");
smoke_51 = _t123; }
{ V _t124 = Get(_t105, "glowE");
glowE_52 = _t124; }
{ V _t125 = Get(_t105, "isPlay");
isPlay_53 = _t125; } }
N_54 = GetC(RD_8, "N", ref _ic74[12]);
PI_55 = System.Math.PI;
GOLD_56 = ((V)("#e2b14a"));
CH_57 = ((V)("#d5dde2"));
B_58 = Fn((V _arrowThis133, int _argc126, V b_132, V _a129, V _a130, V _a131, V[] _rest127) => {
return ((V)((Truthy(b_132) ? string.Concat(" begin=\"", ToStr(Call(n4_21, V.Undef, b_132)), "s\"") : "")));
}, 1, "", true);
fb_59 = Fn((V _arrowThis141, int _argc134, V o_140, V _a137, V _a138, V _a139, V[] _rest135) => {
return Object_assign(Lit(ref _sh[0], _ln[0], ((V)("fab")), ((V)(1D))), (o_140 is var _t142 && Truthy(_t142) ? _t142 : NewObj(0).V));
}, 1, "", true);
kOf_60 = Fn((V _arrowThis150, int _argc143, V p_149, V _a146, V _a147, V _a148, V[] _rest144) => {
IC[] _ic151 = _ic;
return ((V)(((ToNum(CallT(p_149, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_149, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(GetC(X_9, "CA", ref _ic151[13])))));
}, 1, "", true);
V3_61 = Arr(((V)(0.394)), ((V)(0.616)), ((V)(0.682)));
LT_62 = Arr(((V)((-0.42))), ((V)(0.8)), ((V)(0.43)));
dot_63 = Fn((V _arrowThis160, int _argc152, V a_158, V b_159, V _a156, V _a157, V[] _rest153) => {
return ((V)((((ToNum(GetI(a_158, 0)) * ToNum(GetI(b_159, 0))) + (ToNum(GetI(a_158, 1)) * ToNum(GetI(b_159, 1)))) + (ToNum(GetI(a_158, 2)) * ToNum(GetI(b_159, 2))))));
}, 2, "", true);
LEAF_64 = ((V)(string.Concat("<pattern id=\"q8lf\" width=\"7\" height=\"6\" patternUnits=\"userSpaceOnUse\"><path d=\"M1 2.4q1.4-1.6 3 0q-1.6 1.2-3 0Z\" fill=\"#ffffff\" fill-opacity=\"0.3\"/><path d=\"M4 5q1.3-1.4 2.8 0q-1.4 1.1-2.8 0Z\" fill=\"#000000\" fill-opacity=\"0.22\"/><path d=\"M0.4 5.2q1-1 2 0M5 1.2q0.8-0.8 1.6 0\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.3\" fill=\"none\"/></pattern>", "<pattern id=\"q8lf2\" width=\"11\" height=\"9\" patternUnits=\"userSpaceOnUse\"><path d=\"M1 3q2.2-2.4 4.6 0q-2.4 1.8-4.6 0Z\" fill=\"#000000\" fill-opacity=\"0.16\"/><path d=\"M6 7.4q2-2 4.2 0q-2.2 1.6-4.2 0Z\" fill=\"#ffffff\" fill-opacity=\"0.2\"/></pattern>", "<pattern id=\"q8wv\" width=\"3\" height=\"3\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.75H3M0 2.25H3\" stroke=\"#5a3a1a\" stroke-opacity=\"0.35\" stroke-width=\"0.5\"/><path d=\"M0.75 0V0.75M2.25 0.75V2.25M0.75 2.25V3\" stroke=\"#ffffff\" stroke-opacity=\"0.22\" stroke-width=\"0.45\"/></pattern>")));
LEAFT_65 = Fn((V _arrowThis168, int _argc161, V s_167, V _a164, V _a165, V _a166, V[] _rest162) => {
return Call(tex_33, V.Undef, s_167, Arr(Arr(((V)("q8lf")), ((V)(0.9))), Arr(((V)("q8lf2")), ((V)(0.6)))));
}, 1, "", true);
sprinkle_66 = Fn((V _arrowThis182, int _argc169, V p_175, V k_176, V cl_177, V cols_178, V[] _rest170) => {
MC[] _mc228 = _mc;
V R_183 = default;
JsStrBuf s_184 = null;
V seed_179 = default;
V per_180 = default;
V sz_181 = default;
seed_179 = (_argc169 > 4 ? _rest170[0] : V.Undef);
per_180 = (_argc169 > 5 ? _rest170[1] : V.Undef);
sz_181 = (_argc169 > 6 ? _rest170[2] : V.Undef);
R_183 = Call(rng_20, V.Undef, seed_179);
s_184 = new JsStrBuf("");
sz_181 = (sz_181 is var _t185 && Truthy(_t185) ? _t185 : ((V)(1D)));
InvokeC(cl_177, "forEach", ref _mc228[1], Fn((V _arrowThis201, int _argc186, V _a188, V _a189, V _a190, V _a191, V[] _rest187) => {
V x_194 = default;
V y_196 = default;
V z_198 = default;
V r_200 = default;
{ V _t192 = ListOf(_a188);
{ V _t193 = GetIdx(_t192, 0D);
x_194 = _t193; }
{ V _t195 = GetIdx(_t192, 1D);
y_196 = _t195; }
{ V _t197 = GetIdx(_t192, 2D);
z_198 = _t197; }
{ V _t199 = GetIdx(_t192, 3D);
r_200 = _t199; }
}
return Call(rep_19, V.Undef, (per_180 is var _t202 && Truthy(_t202) ? _t202 : ((V)(10D))), Fn((V _arrowThis209, int _argc203, V _a205, V _a206, V _a207, V _a208, V[] _rest204) => {
MC[] _mc227 = _mc;
IC[] _ic218 = _ic;
V d_210 = default;
V q_211 = default;
V li_212 = default;
V c_213 = default;
d_210 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
{
double t_214 = 0;
t_214 = 0D;
while (true) {
if (!((t_214 < 8D))) break;
V c_216 = default;
V l_217 = default;
c_216 = Arr(((V)(((ToNum(Call(R_183, V.Undef)) * 2D) - 1D))), ((V)(((ToNum(Call(R_183, V.Undef)) * 2D) - 1D))), ((V)(((ToNum(Call(R_183, V.Undef)) * 2D) - 1D))));
l_217 = InvokeSpread(GV("Math", ref _ic218[14]), "hypot", new ArrBuilder().Spread(c_216).V);
if ((GtN(l_217, 0.3) && LtN(l_217, 1D))) {
d_210 = InvokeC(c_216, "map", ref _mc227[0], Fn((V _arrowThis226, int _argc219, V v_225, V _a222, V _a223, V _a224, V[] _rest220) => {
return ((V)((ToNum(v_225) / ToNum(l_217))));
}, 1, "", true));
break;
}
t_214++;
}
}
if (LtN(Call(dot_63, V.Undef, d_210, V3_61), 0.2)) {
return default;
}
q_211 = Call(p_175, V.Undef, Add(x_194, ((V)((ToNum(GetI(d_210, 0)) * ToNum(r_200))))), Add(y_196, ((V)(((ToNum(GetI(d_210, 1)) * ToNum(r_200)) * 0.94)))), Add(z_198, ((V)((ToNum(GetI(d_210, 2)) * ToNum(r_200))))));
li_212 = Call(dot_63, V.Undef, d_210, LT_62);
c_213 = (GtN(li_212, 0.45) ? GetI(cols_178, 2) : (GtN(li_212, 0D) ? GetI(cols_178, 1) : GetI(cols_178, 0)));
s_184.S(string.Concat("<path d=\"M0 0q", ToStr(Call(f1_18, V.Undef, ((V)((1.3 * ToNum(sz_181)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-1.1) * ToNum(sz_181)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((2.8 * ToNum(sz_181)))))), " 0q", ToStr(Call(f1_18, V.Undef, ((V)(((-1.4) * ToNum(sz_181)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((1.1 * ToNum(sz_181)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-2.8) * ToNum(sz_181)))))), " 0Z\" fill=\"", ToStr(c_213), "\" transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_211)), ") rotate(", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(Call(R_183, V.Undef)) * 360D))))), ") scale(", ToStr(Call(n4_21, V.Undef, k_176)), ")\"/>"));
return default;
}, 0, "", true));
}, 1, "", true));
return ((V)(s_184.Str));
return default;
}, 7, "", true);
fruitOn_67 = Fn((V _arrowThis242, int _argc229, V o_235, V cl_236, V n_237, V col_238, V[] _rest230) => {
V R_243 = default;
V r_239 = default;
V seed_240 = default;
V o2_241 = default;
r_239 = (_argc229 > 4 ? _rest230[0] : V.Undef);
seed_240 = (_argc229 > 5 ? _rest230[1] : V.Undef);
o2_241 = (_argc229 > 6 ? _rest230[2] : V.Undef);
R_243 = Call(rng_20, V.Undef, seed_240);
Call(rep_19, V.Undef, n_237, Fn((V _arrowThis251, int _argc244, V i_250, V _a247, V _a248, V _a249, V[] _rest245) => {
MC[] _mc275 = _mc;
IC[] _ic266 = _ic;
V x_252 = default;
V y_253 = default;
V z_254 = default;
V rr_255 = default;
V d_256 = default;
{ V _t257 = GetIdx(cl_236, (ToNum(i_250) % ToNum(GetLen(cl_236))));
{ V _t258 = ListOf(_t257);
{ V _t259 = GetIdx(_t258, 0D);
x_252 = _t259; }
{ V _t260 = GetIdx(_t258, 1D);
y_253 = _t260; }
{ V _t261 = GetIdx(_t258, 2D);
z_254 = _t261; }
{ V _t262 = GetIdx(_t258, 3D);
rr_255 = _t262; }
} }
d_256 = V.Undef;
{
double t_263 = 0;
t_263 = 0D;
while (true) {
if (!((t_263 < 10D))) break;
V l_265 = default;
d_256 = Arr(((V)(((ToNum(Call(R_243, V.Undef)) * 2D) - 1D))), ((V)(((ToNum(Call(R_243, V.Undef)) * 0.8) - 0.5))), ((V)(((ToNum(Call(R_243, V.Undef)) * 2D) - 1D))));
l_265 = InvokeSpread(GV("Math", ref _ic266[15]), "hypot", new ArrBuilder().Spread(d_256).V);
d_256 = InvokeC(d_256, "map", ref _mc275[2], Fn((V _arrowThis274, int _argc267, V v_273, V _a270, V _a271, V _a272, V[] _rest268) => {
return ((V)((ToNum(v_273) / ToNum(l_265))));
}, 1, "", true));
if (GtN(Call(dot_63, V.Undef, d_256, V3_61), 0.1)) {
break;
}
t_263++;
}
}
PushC(o_235, ref _mc275[3], Call(ball_14, V.Undef, Add(x_252, ((V)(((ToNum(GetI(d_256, 0)) * ToNum(rr_255)) * 0.96)))), Add(y_253, ((V)(((ToNum(GetI(d_256, 1)) * ToNum(rr_255)) * 0.9)))), Add(z_254, ((V)(((ToNum(GetI(d_256, 2)) * ToNum(rr_255)) * 0.96)))), r_239, col_238, Object_assign(Lit(ref _sh[1], _ln[1], ((V)(3D)), ((V)(10D)), ((V)(1D))), (o2_241 is var _t276 && Truthy(_t276) ? _t276 : NewObj(0).V))));
return default;
}, 1, "", true));
return default;
}, 7, "", true);
sway_68 = Fn((V _arrowThis290, int _argc277, V p_283, V x_284, V y_285, V z_286, V[] _rest278) => {
V q_291 = default;
V a_287 = default;
V d_288 = default;
V b_289 = default;
a_287 = (_argc277 > 4 ? _rest278[0] : V.Undef);
d_288 = (_argc277 > 5 ? _rest278[1] : V.Undef);
b_289 = (_argc277 > 6 ? _rest278[2] : V.Undef);
q_291 = Call(p_283, V.Undef, x_284, y_285, z_286);
return Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)(string.Concat(NumStr((-ToNum(a_287))), " ", ToStr(Call(P2_22, V.Undef, q_291))))), ((V)(string.Concat(ToStr(a_287), " ", ToStr(Call(P2_22, V.Undef, q_291))))), ((V)(string.Concat(NumStr((-ToNum(a_287))), " ", ToStr(Call(P2_22, V.Undef, q_291)))))), d_288, b_289);
return default;
}, 7, "", true);
flower5_69 = Fn((V _arrowThis303, int _argc292, V q_298, V k_299, V s_300, V col_301, V[] _rest293) => {
MC[] _mc312 = _mc;
V mid_302 = default;
mid_302 = (_argc292 > 4 ? _rest293[0] : V.Undef);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_298)), ") scale(", ToStr(Call(n4_21, V.Undef, ((V)((ToNum(k_299) * ToNum(s_300)))))), ")\">", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis311, int _argc304, V i_310, V _a307, V _a308, V _a309, V[] _rest305) => {
return ((V)(string.Concat("<ellipse cx=\"0\" cy=\"-1.1\" rx=\"0.75\" ry=\"1.1\" fill=\"", ToStr(col_301), "\" transform=\"rotate(", NumStr((ToNum(i_310) * 72D)), ")\"/>")));
}, 1, "", true)), "join", ref _mc312[4], ((V)("")))), "<circle r=\"0.55\" fill=\"", ToStr((mid_302 is var _t313 && Truthy(_t313) ? _t313 : ((V)("#ffd23a")))), "\"/></g>")));
}, 5, "", true);
stageOf_70 = Fn((V _arrowThis321, int _argc314, V S_320, V _a317, V _a318, V _a319, V[] _rest315) => {
MC[] _mc326 = _mc;
IC[] _ic323 = _ic;
V M_322 = default;
M_322 = ((GetC(S_320, "row", ref _ic323[16]) is var _t324 && !Truthy(_t324) ? _t324 : GetC(GetC(S_320, "row", ref _ic323[17]), "modes", ref _ic323[18])) is var _t325 && Truthy(_t325) ? _t325 : Arr());
return ((V)(Max(0D, ToNum(InvokeC(M_322, "indexOf", ref _mc326[5], GetC(S_320, "st", ref _ic323[19]))))));
return default;
}, 1, "", true);
SetC(N_54, "lemon8", Fn((V _arrowThis334, int _argc327, V S_333, V _a330, V _a331, V _a332, V[] _rest328) => {
IC[] _ic355 = _ic;
V CL_335 = default;
V GR_336 = default;
V D_337 = default;
CL_335 = Arr(Arr(((V)(0D)), ((V)(66D)), ((V)(0D)), ((V)(16D))), Arr(((V)((-15D))), ((V)(58D)), ((V)(4D)), ((V)(12.5))), Arr(((V)(15D)), ((V)(60D)), ((V)((-2D))), ((V)(13D))), Arr(((V)((-7D))), ((V)(79D)), ((V)((-6D))), ((V)(12.5))), Arr(((V)(9D)), ((V)(77D)), ((V)(7D)), ((V)(12D))), Arr(((V)((-18D))), ((V)(71D)), ((V)((-5D))), ((V)(10D))), Arr(((V)(18D)), ((V)(72D)), ((V)(8D)), ((V)(10D))), Arr(((V)(2D)), ((V)(54D)), ((V)(12D)), ((V)(11D))), Arr(((V)(0D)), ((V)(88D)), ((V)(2D)), ((V)(9.5))), Arr(((V)((-4D))), ((V)(62D)), ((V)(14D)), ((V)(9D))));
GR_336 = Arr(((V)("#2f6a2a")), ((V)("#3f8a34")), ((V)("#5aa844")));
D_337 = Lit(ref _sh[2], _ln[2], ((V)(60D)), ((V)(60D)), ((V)(1D)));
SetC(D_337, "build", Fn((V _arrowThis345, int _argc338, V P_344, V _a341, V _a342, V _a343, V[] _rest339) => {
MC[] _mc354 = _mc;
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(24D)), ((V)("#9a6a3c")), Call(wd_30, V.Undef, Lit(ref _sh[3], _ln[3], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.88))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D))), Arr(((V)(24D)), ((V)(0D)), ((V)(0.96)))))))).Spread(InvokeC(Arr(((V)(4D)), ((V)(19D))), "map", ref _mc354[6], Fn((V _arrowThis353, int _argc346, V y_352, V _a349, V _a350, V _a351, V[] _rest347) => {
return Call(arcW_15, V.Undef, ((V)(0D)), y_352, ((V)(0D)), ((V)(20.6)), ((V)(20.6)), ((V)(1.2)), ((V)(2.2)), ((V)(4.4)), ((V)((4.4 + (2D * PI_55)))), ((V)("#3a3c42")), Call(mt_29, V.Undef, Lit(ref _sh[4], _ln[4], ((V)(30D)), ((V)(1D)))));
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(23D)), ((V)(0D)), ((V)(18.6)), ((V)(1.2)), ((V)("#4a3424")), Call(pt_32, V.Undef, Lit(ref _sh[5], _ln[5], ((V)(26D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(23D)), ((V)(0D)), ((V)(2.6)), ((V)(26D)), ((V)("#7a5a3e")), Call(wd_30, V.Undef, Lit(ref _sh[6], _ln[6], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.25))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(26D)), ((V)(0D)), ((V)(0.75)))))))).V;
}, 1, "", true), ref _ic355[20]);
SetC(D_337, "layers", Arr(Lit(ref _sh[9], _ln[9], Fn((V _arrowThis363, int _argc356, V P_362, V _a359, V _a360, V _a361, V[] _rest357) => {
MC[] _mc382 = _mc;
V o_364 = default;
o_364 = InvokeC(CL_335, "map", ref _mc382[7], Fn((V _arrowThis381, int _argc365, V _a367, V i_371, V _a369, V _a370, V[] _rest366) => {
V x_374 = default;
V y_376 = default;
V z_378 = default;
V r_380 = default;
{ V _t372 = ListOf(_a367);
{ V _t373 = GetIdx(_t372, 0D);
x_374 = _t373; }
{ V _t375 = GetIdx(_t372, 1D);
y_376 = _t375; }
{ V _t377 = GetIdx(_t372, 2D);
z_378 = _t377; }
{ V _t379 = GetIdx(_t372, 3D);
r_380 = _t379; }
}
return Call(ball_14, V.Undef, x_374, y_376, z_378, r_380, GetIdx(GR_336, (ToNum(i_371) % 3D)), Call(pt_32, V.Undef, Lit(ref _sh[7], _ln[7], ((V)(5D)), ((V)(14D)), ((V)(1D)), ((V)(0.9)))));
}, 2, "", true));
Call(fruitOn_67, V.Undef, o_364, CL_335, ((V)(11D)), ((V)("#f6d23a")), ((V)(2.5)), ((V)("lem")), Lit(ref _sh[8], _ln[8], ((V)(1.15))));
return o_364;
return default;
}, 1, "build", true), Fn((V _arrowThis391, int _argc383, V p_389, V s_390, V _a387, V _a388, V[] _rest384) => {
MC[] _mc413 = _mc;
V k_392 = default;
JsStrBuf br_393 = null;
JsStrBuf bl_394 = null;
V R_395 = default;
k_392 = Call(kOf_60, V.Undef, p_389);
br_393 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-12D))), ((V)(58D)), ((V)(4D))), Arr(((V)(12D)), ((V)(60D)), ((V)((-2D)))), Arr(((V)(0D)), ((V)(70D)), ((V)(0D))), Arr(((V)(8D)), ((V)(74D)), ((V)(6D))), Arr(((V)((-6D))), ((V)(76D)), ((V)((-6D))))), "forEach", ref _mc413[9], Fn((V _arrowThis403, int _argc396, V c_402, V _a399, V _a400, V _a401, V[] _rest397) => {
MC[] _mc412 = _mc;
return ((V)(br_393.V(Call(tube_45, V.Undef, InvokeC(Call(curve_46, V.Undef, Arr(((V)(0D)), ((V)(48D)), ((V)(0D))), Arr(((V)((ToNum(GetI(c_402, 0)) * 0.3))), ((V)(54D)), ((V)((ToNum(GetI(c_402, 2)) * 0.3)))), c_402, ((V)(5D))), "map", ref _mc412[8], Fn((V _arrowThis411, int _argc404, V q_410, V _a407, V _a408, V _a409, V[] _rest405) => {
return CallSpread1(p_389, V.Undef, q_410);
}, 1, "", true)), ((V)(1.6)), k_392, ((V)("#7a5a3e")), ((V)("#b08a64")), ((V)("#3a2a1a")))).Str));
}, 1, "", true));
bl_394 = new JsStrBuf("");
R_395 = Call(rng_20, V.Undef, ((V)("lbl")));
Call(rep_19, V.Undef, ((V)(7D)), Fn((V _arrowThis421, int _argc414, V i_420, V _a417, V _a418, V _a419, V[] _rest415) => {
V c_422 = default;
c_422 = GetK(CL_335, i_420);
bl_394.V(Call(flower5_69, V.Undef, Call(p_389, V.Undef, Add(GetI(c_422, 0), ((V)(((ToNum(Call(R_395, V.Undef)) - 0.5) * 8D)))), Add(GetI(c_422, 1), ((V)((ToNum(GetI(c_422, 3)) * 0.6)))), Add(GetI(c_422, 2), ((V)((ToNum(GetI(c_422, 3)) * 0.7))))), k_392, ((V)(0.9)), ((V)("#fffaf0")), ((V)("#f2c14a"))));
return default;
}, 1, "", true));
return ((V)(string.Concat("<g>", ToStr(Call(sway_68, V.Undef, p_389, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(1.1)), ((V)(5.2)))), br_393.Str, ToStr(Call(LEAFT_65, V.Undef, s_390)), ToStr(Call(sprinkle_66, V.Undef, p_389, k_392, CL_335, InvokeC(GR_336, "map", ref _mc413[11], Fn((V _arrowThis430, int _argc423, V c_429, V _a426, V _a427, V _a428, V[] _rest424) => {
MC[] _mc431 = _mc;
IC[] _ic432 = _ic;
return (Truthy(GetC(K_10, "shade", ref _ic432[21])) ? InvokeC(K_10, "shade", ref _mc431[10], c_429, ((V)(1.15))) : c_429);
}, 1, "", true)), ((V)("lml")), ((V)(14D)), ((V)(1.15)))), bl_394.Str, "</g>")));
return default;
}, 2, "wrap", true))), ref _ic355[22]);
SetC(D_337, "fx", Fn((V _arrowThis440, int _argc433, V c_439, V _a436, V _a437, V _a438, V[] _rest434) => {
MC[] _mc464 = _mc;
IC[] _ic444 = _ic;
V p_441 = default;
V k_442 = default;
JsStrBuf f_443 = null;
p_441 = GetC(c_439, "p", ref _ic444[23]);
k_442 = GetC(c_439, "k", ref _ic444[24]);
f_443 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(16D)), Fn((V _arrowThis452, int _argc445, V i_451, V _a448, V _a449, V _a450, V[] _rest446) => {
double th_453 = 0;
th_453 = (((ToNum(i_451) / 16D) * 2D) * PI_55);
if (LtN(Call(facing_44, V.Undef, ((V)(th_453))), 0.05)) {
return default;
}
f_443.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, Call(p_441, V.Undef, ((V)((20.4 * FdLibm.Sin(th_453)))), ((V)(0.6)), ((V)((20.4 * FdLibm.Cos(th_453))))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_441, V.Undef, ((V)((20.4 * FdLibm.Sin(th_453)))), ((V)(23.4)), ((V)((20.4 * FdLibm.Cos(th_453))))))), "\" stroke=\"#5a3a1e\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.5 * ToNum(k_442)))))), "\" opacity=\"0.55\"/>"));
return default;
}, 1, "", true));
f_443.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_441, ((V)(24.3)))), "\">", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(18D)), Fn((V _arrowThis461, int _argc454, V i_460, V _a457, V _a458, V _a459, V[] _rest455) => {
double a_462 = 0;
double r_463 = 0;
a_462 = (ToNum(i_460) * 2.4);
r_463 = (4D + ((ToNum(i_460) % 6D) * 2.3));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, ((V)((r_463 * FdLibm.Cos(a_462)))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)((r_463 * FdLibm.Sin(a_462)))))), "\" rx=\"1.6\" ry=\"0.9\" fill=\"", (NumTruthy((ToNum(i_460) % 2D)) ? "#7a5434" : "#5e4028"), "\" transform=\"rotate(", NumStr((ToNum(i_460) * 37D)), " ", ToStr(Call(f1_18, V.Undef, ((V)((r_463 * FdLibm.Cos(a_462)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((r_463 * FdLibm.Sin(a_462)))))), ")\"/>")));
return default;
}, 1, "", true)), "join", ref _mc464[12], ((V)("")))), "</g>"));
return Lit(ref _sh[10], _ln[10], LEAF_64, ((V)(f_443.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_441, V.Undef, ((V)((-28D))), ((V)(0D)), ((V)((-28D)))), Call(p_441, V.Undef, ((V)(28D)), ((V)(0D)), ((V)(28D))), Call(p_441, V.Undef, ((V)((-28D))), ((V)(0D)), ((V)(28D))), Call(p_441, V.Undef, ((V)(28D)), ((V)(0D)), ((V)((-28D)))), Call(p_441, V.Undef, ((V)(0D)), ((V)(102D)), ((V)(0D))), Call(p_441, V.Undef, ((V)((-36D))), ((V)(72D)), ((V)(0D))), Call(p_441, V.Undef, ((V)(36D)), ((V)(72D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic355[25]);
return D_337;
return default;
}, 1, "", true), ref _ic74[26]);
SetC(N_54, "parterre8", Fn((V _arrowThis472, int _argc465, V S_471, V _a468, V _a469, V _a470, V[] _rest466) => {
IC[] _ic486 = _ic;
double W_473 = 0;
double DZ_474 = 0;
V HG_475 = default;
V HG2_476 = default;
V D_477 = default;
W_473 = 74D;
DZ_474 = 50D;
HG_475 = ((V)("#3f7a34"));
HG2_476 = ((V)("#4f8f3e"));
D_477 = Lit(ref _sh[11], _ln[11], ((V)(160D)), ((V)(110D)));
SetC(D_477, "build", FnTup((V _arrowThis485, int _argc478, V P_484, V _a481, V _a482, V _a483, V[] _rest479) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(((2D * W_473) + 4D))), ((V)(1.4)), ((V)(((2D * DZ_474) + 4D))), ((V)("#d9cdb2")), Call(pt_32, V.Undef, Lit(ref _sh[12], _ln[12], ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(9D)), ((V)("#c4683a")), Call(pt_32, V.Undef, Lit(ref _sh[13], _ln[13], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))), Arr(((V)(9D)), ((V)(0D)), ((V)(1.08))))))));
}, 1, "", true), ref _ic486[27]);
SetC(D_477, "layers", Arr(Lit(ref _sh[20], _ln[20], Fn((V _arrowThis494, int _argc487, V P_493, V _a490, V _a491, V _a492, V[] _rest488) => {
MC[] _mc522 = _mc;
V o_495 = default;
V H2_496 = default;
o_495 = Arr();
H2_496 = Fn((V _arrowThis507, int _argc497, V x_503, V z_504, V w_505, V d_506, V[] _rest498) => {
MC[] _mc508 = _mc;
return PushC(o_495, ref _mc508[13], Call(box_12, V.Undef, x_503, ((V)(1.4)), z_504, w_505, ((V)(7D)), d_506, HG_475, Call(fb_59, V.Undef, Lit(ref _sh[14], _ln[14], ((V)(3.2)), ((V)(2.4))))));
}, 4, "", true);
Call(H2_496, V.Undef, ((V)(0D)), ((V)((DZ_474 - 2D))), ((V)((2D * W_473))), ((V)(4.4)));
Call(H2_496, V.Undef, ((V)(0D)), ((V)(((-DZ_474) + 2D))), ((V)((2D * W_473))), ((V)(4.4)));
Call(H2_496, V.Undef, ((V)(((-W_473) + 2D))), ((V)(0D)), ((V)(4.4)), ((V)(((2D * DZ_474) - 8D))));
Call(H2_496, V.Undef, ((V)((W_473 - 2D))), ((V)(0D)), ((V)(4.4)), ((V)(((2D * DZ_474) - 8D))));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc522[15], Fn((V _arrowThis520, int _argc509, V _a511, V _a512, V _a513, V _a514, V[] _rest510) => {
MC[] _mc521 = _mc;
V sx_517 = default;
V sz_519 = default;
{ V _t515 = ListOf(_a511);
{ V _t516 = GetIdx(_t515, 0D);
sx_517 = _t516; }
{ V _t518 = GetIdx(_t515, 1D);
sz_519 = _t518; }
}
Call(H2_496, V.Undef, ((V)(((ToNum(sx_517) * W_473) / 2D))), ((V)(((ToNum(sz_519) * DZ_474) / 2D))), ((V)(4D)), ((V)((DZ_474 - 14D))));
Call(H2_496, V.Undef, ((V)((ToNum(sx_517) * (W_473 / 2D)))), ((V)((ToNum(sz_519) * (DZ_474 / 2D)))), ((V)((W_473 - 22D))), ((V)(4D)));
InvokeC(o_495, "push", ref _mc521[14], Call(ball_14, V.Undef, ((V)((ToNum(sx_517) * (W_473 - 10D)))), ((V)(12D)), ((V)((ToNum(sz_519) * (DZ_474 - 10D)))), ((V)(5.6)), HG2_476, Call(fb_59, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(5D)), ((V)(12D))))), Call(cyl_13, V.Undef, ((V)((ToNum(sx_517) * (W_473 - 10D)))), ((V)(1.4)), ((V)((ToNum(sz_519) * (DZ_474 - 10D)))), ((V)(1.2)), ((V)(6D)), ((V)("#6a4a2a")), Call(wd_30, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(6D))))));
return default;
}, 1, "", true));
InvokeC(o_495, "push", ref _mc522[16], Call(ball_14, V.Undef, ((V)(0D)), ((V)(18.6)), ((V)(0D)), ((V)(8.4)), HG2_476, Call(fb_59, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(5D)), ((V)(14D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(5.4)), HG2_476, Call(fb_59, V.Undef, Lit(ref _sh[18], _ln[18], ((V)(5D)), ((V)(12D))))));
Call(rep_19, V.Undef, ((V)(20D)), Fn((V _arrowThis530, int _argc523, V i_529, V _a526, V _a527, V _a528, V[] _rest524) => {
MC[] _mc532 = _mc;
double t_531 = 0;
t_531 = (((ToNum(i_529) / 20D) * 2D) * PI_55);
PushC(o_495, ref _mc532[17], Call(ball_14, V.Undef, ((V)((20D * FdLibm.Cos(t_531)))), ((V)(4.4)), ((V)((14D * FdLibm.Sin(t_531)))), ((V)(3.2)), HG2_476, Call(fb_59, V.Undef, Lit(ref _sh[19], _ln[19], ((V)(3D)), ((V)(8D))))));
return default;
}, 1, "", true));
return o_495;
return default;
}, 1, "build", true), Fn((V _arrowThis541, int _argc533, V p_539, V s_540, V _a537, V _a538, V[] _rest534) => {
return Call(LEAFT_65, V.Undef, s_540);
}, 2, "wrap", true))), ref _ic486[28]);
SetC(D_477, "fx", Fn((V _arrowThis549, int _argc542, V c_548, V _a545, V _a546, V _a547, V[] _rest543) => {
MC[] _mc566 = _mc;
IC[] _ic556 = _ic;
V p_550 = default;
V k_551 = default;
JsStrBuf f_552 = null;
JsStrBuf bk_553 = null;
V arch_554 = default;
V R_555 = default;
p_550 = GetC(c_548, "p", ref _ic556[29]);
k_551 = GetC(c_548, "k", ref _ic556[30]);
f_552 = new JsStrBuf("");
bk_553 = new JsStrBuf("");
f_552.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_550, ((V)(1.5)))), "\" opacity=\"0.6\">", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(60D)), Fn((V _arrowThis564, int _argc557, V i_563, V _a560, V _a561, V _a562, V[] _rest558) => {
V R_565 = default;
R_565 = Call(Call(rng_20, V.Undef, ((V)(JsStrBuf.Begin().S("grv").V(i_563).End()))), V.Undef);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-W_473) + ((ToNum(i_563) * 37D) % 148D)))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-DZ_474) + ((ToNum(i_563) * 53D) % 100D)))))), "\" r=\"", ToStr(Call(f1_18, V.Undef, Add(((V)(0.5)), R_565))), "\" fill=\"#b8ab8e\"/>")));
return default;
}, 1, "", true)), "join", ref _mc566[18], ((V)("")))), "</g>"));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc566[20], Fn((V _arrowThis579, int _argc567, V _a569, V j_573, V _a571, V _a572, V[] _rest568) => {
V R_580 = default;
V sx_576 = default;
V sz_578 = default;
{ V _t574 = ListOf(_a569);
{ V _t575 = GetIdx(_t574, 0D);
sx_576 = _t575; }
{ V _t577 = GetIdx(_t574, 1D);
sz_578 = _t577; }
}
R_580 = Call(rng_20, V.Undef, ((V)(JsStrBuf.Begin().S("rose").V(j_573).End())));
Call(rep_19, V.Undef, ((V)(9D)), Fn((V _arrowThis588, int _argc581, V i_587, V _a584, V _a585, V _a586, V[] _rest582) => {
MC[] _mc600 = _mc;
double x_589 = 0;
double z_590 = 0;
V q_591 = default;
x_589 = (ToNum(sx_576) * ((W_473 / 2D) + ((ToNum(Call(R_580, V.Undef)) - 0.5) * 30D)));
z_590 = (ToNum(sz_578) * ((DZ_474 / 2D) + ((ToNum(Call(R_580, V.Undef)) - 0.5) * 22D)));
q_591 = Call(p_550, V.Undef, ((V)(x_589)), ((V)(4D)), ((V)(z_590)));
f_552.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_591)), ") scale(", ToStr(Call(n4_21, V.Undef, k_551)), ")\"><ellipse cx=\"0\" cy=\"0.6\" rx=\"3.4\" ry=\"1.6\" fill=\"#2f5a26\"/><path d=\"M-2.4 0q1-2.6 2.4-1.2q1.4-1.4 2.4 1.2\" fill=\"#3f7a34\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis599, int _argc592, V m_598, V _a595, V _a596, V _a597, V[] _rest593) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(((ToNum(m_598) - 1D) * 1.6)), "\" cy=\"", NumStr(((-1.6) - (ToNum(m_598) % 2D))), "\" r=\"1.2\" fill=\"", ToStr(GetIdx(Arr(((V)("#e8345a")), ((V)("#f27aa0")), ((V)("#c81e44"))), (ToNum(Add(i_587, m_598)) % 3D))), "\"/><circle cx=\"", NumStr((((ToNum(m_598) - 1D) * 1.6) - 0.3)), "\" cy=\"", NumStr(((-1.9) - (ToNum(m_598) % 2D))), "\" r=\"0.4\" fill=\"#ffd0dc\"/>")));
}, 1, "", true)), "join", ref _mc600[19], ((V)("")))), "</g>"));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
arch_554 = Fn((V _arrowThis608, int _argc601, V side_607, V _a604, V _a605, V _a606, V[] _rest602) => {
return Call(rep_19, V.Undef, ((V)(13D)), FnTup((V _arrowThis616, int _argc609, V i_615, V _a612, V _a613, V _a614, V[] _rest610) => {
double a_617 = 0;
a_617 = (PI_55 - ((ToNum(i_615) / 12D) * PI_55));
return new Tup(((V)(((ToNum(side_607) * 3D) + (22D * FdLibm.Cos(a_617))))), ((V)((30D + (22D * FdLibm.Sin(a_617))))), ((V)(((-DZ_474) - 2D))));
return default;
}, 1, "", true));
}, 1, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc566[24], Fn((V _arrowThis625, int _argc618, V s_624, V _a621, V _a622, V _a623, V[] _rest619) => {
MC[] _mc637 = _mc;
V pts_626 = default;
V t_627 = default;
pts_626 = InvokeC(InvokeC(Arr(Arr(((V)((-22D))), ((V)(0D)), ((V)((((-DZ_474) - 2D) + (ToNum(s_624) * 3D))))), Arr(((V)((-22D))), ((V)(30D)), ((V)((((-DZ_474) - 2D) + (ToNum(s_624) * 3D)))))), "concat", ref _mc637[21], Call(rep_19, V.Undef, ((V)(13D)), FnTup((V _arrowThis635, int _argc628, V i_634, V _a631, V _a632, V _a633, V[] _rest629) => {
double a_636 = 0;
a_636 = (PI_55 - ((ToNum(i_634) / 12D) * PI_55));
return new Tup(((V)((22D * FdLibm.Cos(a_636)))), ((V)((30D + (22D * FdLibm.Sin(a_636))))), ((V)((((-DZ_474) - 2D) + (ToNum(s_624) * 3D)))));
return default;
}, 1, "", true))), "concat", ref _mc637[22], Arr(Arr(((V)(22D)), ((V)(0D)), ((V)((((-DZ_474) - 2D) + (ToNum(s_624) * 3D)))))));
t_627 = Call(tube_45, V.Undef, InvokeC(pts_626, "map", ref _mc637[23], Fn((V _arrowThis645, int _argc638, V q_644, V _a641, V _a642, V _a643, V[] _rest639) => {
return CallSpread1(p_550, V.Undef, q_644);
}, 1, "", true)), ((V)(1D)), k_551, ((V)("#f4f2ea")), ((V)("#ffffff")), ((V)("#6a6a60")));
if (LtN(s_624, 0D)) {
bk_553.V(t_627);
} else {
f_552.V(t_627);
}
return default;
}, 1, "", true));
_ = arch_554;
R_555 = Call(rng_20, V.Undef, ((V)("arch")));
Call(rep_19, V.Undef, ((V)(34D)), Fn((V _arrowThis653, int _argc646, V i_652, V _a649, V _a650, V _a651, V[] _rest647) => {
double u_654 = 0;
V a_655 = default;
V q_656 = default;
u_654 = (ToNum(i_652) / 33D);
a_655 = ((u_654 < 0.22) ? V.Null : ((V)((PI_55 - (((u_654 - 0.22) / 0.56) * PI_55)))));
q_656 = ((u_654 < 0.22) ? Call(p_550, V.Undef, ((V)((-22D))), ((V)(((u_654 / 0.22) * 30D))), ((V)(((-DZ_474) - 0.5)))) : ((u_654 > 0.78) ? Call(p_550, V.Undef, ((V)(22D)), ((V)((((1D - u_654) / 0.22) * 30D))), ((V)(((-DZ_474) - 0.5)))) : Call(p_550, V.Undef, ((V)((22D * FdLibm.Cos(ToNum(a_655))))), ((V)((30D + (22D * FdLibm.Sin(ToNum(a_655)))))), ((V)(((-DZ_474) - 0.5))))));
f_552.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_656)), ") scale(", ToStr(Call(n4_21, V.Undef, k_551)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)("-6")), ((V)("6")), ((V)("-6"))), ((V)((4D + (ToNum(Call(R_555, V.Undef)) * 2D)))), ((V)(((-ToNum(Call(R_555, V.Undef))) * 3D))))), "<path d=\"M0 0q1.6-2.2 3.4-0.4q-1.6 1.6-3.4 0.4Z\" fill=\"", (GtN(Call(R_555, V.Undef), 0.5) ? "#3f7a34" : "#5a9a44"), "\" transform=\"rotate(", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(Call(R_555, V.Undef)) * 360D))))), ")\"/>", (((ToNum(i_652) % 3D) == 0D) ? string.Concat("<circle cx=\"1\" cy=\"-1\" r=\"1.5\" fill=\"", (GtN(Call(R_555, V.Undef), 0.5) ? "#f27aa0" : "#e8345a"), "\"/><circle cx=\"0.7\" cy=\"-1.3\" r=\"0.5\" fill=\"#ffd0dc\"/>") : ""), "</g></g>"));
return default;
}, 1, "", true));
return Lit(ref _sh[21], _ln[21], LEAF_64, ((V)(bk_553.Str)), ((V)(f_552.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_550, V.Undef, ((V)(((-W_473) - 4D))), ((V)(0D)), ((V)(((-DZ_474) - 4D)))), Call(p_550, V.Undef, ((V)((W_473 + 4D))), ((V)(0D)), ((V)((DZ_474 + 4D)))), Call(p_550, V.Undef, ((V)(((-W_473) - 4D))), ((V)(0D)), ((V)((DZ_474 + 4D)))), Call(p_550, V.Undef, ((V)((W_473 + 4D))), ((V)(0D)), ((V)(((-DZ_474) - 4D)))), Call(p_550, V.Undef, ((V)(0D)), ((V)(56D)), ((V)((-DZ_474)))), Call(p_550, V.Undef, ((V)((-26D))), ((V)(40D)), ((V)((-DZ_474)))), Call(p_550, V.Undef, ((V)(26D)), ((V)(40D)), ((V)((-DZ_474))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic486[31]);
return D_477;
return default;
}, 1, "", true), ref _ic74[32]);
SetC(N_54, "grove8", Fn((V _arrowThis664, int _argc657, V S_663, V _a660, V _a661, V _a662, V[] _rest658) => {
IC[] _ic678 = _ic;
V OL_665 = default;
V OG_666 = default;
V D_667 = default;
V CY_668 = default;
V CYG_669 = default;
OL_665 = Arr(Arr(((V)((-6D))), ((V)(72D)), ((V)(0D)), ((V)(15D))), Arr(((V)(10D)), ((V)(66D)), ((V)(6D)), ((V)(13D))), Arr(((V)((-20D))), ((V)(62D)), ((V)(6D)), ((V)(11D))), Arr(((V)(4D)), ((V)(84D)), ((V)((-6D))), ((V)(12D))), Arr(((V)(20D)), ((V)(76D)), ((V)((-4D))), ((V)(10.5))), Arr(((V)((-16D))), ((V)(82D)), ((V)((-8D))), ((V)(10.5))), Arr(((V)((-2D))), ((V)(60D)), ((V)(14D)), ((V)(10D))), Arr(((V)((-26D))), ((V)(72D)), ((V)((-2D))), ((V)(9D))), Arr(((V)(14D)), ((V)(86D)), ((V)(4D)), ((V)(9D))), Arr(((V)(26D)), ((V)(66D)), ((V)(6D)), ((V)(8.5))), Arr(((V)((-10D))), ((V)(92D)), ((V)(0D)), ((V)(8D))));
OG_666 = Arr(((V)("#6f8a5a")), ((V)("#8fa878")), ((V)("#b4c8a0")));
D_667 = Lit(ref _sh[22], _ln[22], ((V)(140D)), ((V)(90D)));
CY_668 = Arr(Arr(((V)(46D)), ((V)((-18D))), ((V)(84D)), ((V)(9D))), Arr(((V)(54D)), ((V)(22D)), ((V)(70D)), ((V)(8D))));
CYG_669 = Arr(((V)("#1f3a22")), ((V)("#2f5232")), ((V)("#46704a")));
SetC(D_667, "build", FnTup((V _arrowThis677, int _argc670, V P_676, V _a673, V _a674, V _a675, V[] _rest671) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(62D)), ((V)(1.6)), ((V)("#d8ccb0")), Call(pt_32, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(36D)), ((V)(38D))))), Call(ball_14, V.Undef, ((V)((-2D))), ((V)(1D)), ((V)(2D)), ((V)(9D)), ((V)("#6a5a48")), Call(wd_30, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(1.5)), ((V)(0.6)), ((V)(4D)), ((V)(12D))))));
}, 1, "", true), ref _ic678[33]);
SetC(D_667, "layers", Arr(Lit(ref _sh[29], _ln[29], Fn((V _arrowThis686, int _argc679, V P_685, V _a682, V _a683, V _a684, V[] _rest680) => {
MC[] _mc705 = _mc;
V o_687 = default;
o_687 = Arr();
InvokeC(CY_668, "forEach", ref _mc705[26], Fn((V _arrowThis703, int _argc688, V _a690, V _a691, V _a692, V _a693, V[] _rest689) => {
MC[] _mc704 = _mc;
V x_696 = default;
V z_698 = default;
V h_700 = default;
V r_702 = default;
{ V _t694 = ListOf(_a690);
{ V _t695 = GetIdx(_t694, 0D);
x_696 = _t695; }
{ V _t697 = GetIdx(_t694, 1D);
z_698 = _t697; }
{ V _t699 = GetIdx(_t694, 2D);
h_700 = _t699; }
{ V _t701 = GetIdx(_t694, 3D);
r_702 = _t701; }
}
return InvokeC(o_687, "push", ref _mc704[25], Call(cyl_13, V.Undef, x_696, ((V)(1D)), z_698, ((V)(1.8)), ((V)(6D)), ((V)("#5a4632")), Call(wd_30, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(8D))))), Call(cyl_13, V.Undef, x_696, ((V)(5D)), z_698, r_702, h_700, GetI(CYG_669, 1), Call(fb_59, V.Undef, Lit(ref _sh[26], _ln[26], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)((ToNum(h_700) * 0.12))), ((V)(0D)), ((V)(0.92))), Arr(((V)((ToNum(h_700) * 0.35))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(h_700) * 0.65))), ((V)(0D)), ((V)(0.78))), Arr(((V)((ToNum(h_700) * 0.88))), ((V)(0D)), ((V)(0.36))), Arr(h_700, ((V)(0D)), ((V)(0.05))))))));
}, 1, "", true));
InvokeC(OL_665, "forEach", ref _mc705[28], Fn((V _arrowThis722, int _argc706, V _a708, V i_712, V _a710, V _a711, V[] _rest707) => {
MC[] _mc723 = _mc;
V x_715 = default;
V y_717 = default;
V z_719 = default;
V r_721 = default;
{ V _t713 = ListOf(_a708);
{ V _t714 = GetIdx(_t713, 0D);
x_715 = _t714; }
{ V _t716 = GetIdx(_t713, 1D);
y_717 = _t716; }
{ V _t718 = GetIdx(_t713, 2D);
z_719 = _t718; }
{ V _t720 = GetIdx(_t713, 3D);
r_721 = _t720; }
}
return PushC(o_687, ref _mc723[27], Call(ball_14, V.Undef, x_715, y_717, z_719, r_721, GetIdx(OG_666, (ToNum(i_712) % 2D)), Call(fb_59, V.Undef, Lit(ref _sh[27], _ln[27], ((V)(5D)), ((V)(14D)), ((V)(0.72))))));
}, 2, "", true));
Call(fruitOn_67, V.Undef, o_687, OL_665, ((V)(14D)), ((V)("#2a2430")), ((V)(1.1)), ((V)("olv")), Lit(ref _sh[28], _ln[28], ((V)(2D)), ((V)(6D))));
return o_687;
return default;
}, 1, "build", true), Fn((V _arrowThis732, int _argc724, V p_730, V s_731, V _a728, V _a729, V[] _rest725) => {
MC[] _mc768 = _mc;
V k_733 = default;
JsStrBuf tr_734 = null;
k_733 = Call(kOf_60, V.Undef, p_730);
tr_734 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-4D))), ((V)(0D))), Arr(((V)(3D)), ((V)(2D))), Arr(((V)(0D)), ((V)((-3D))))), "forEach", ref _mc768[30], Fn((V _arrowThis747, int _argc735, V _a737, V j_741, V _a739, V _a740, V[] _rest736) => {
MC[] _mc767 = _mc;
V pts_748 = default;
V dx_744 = default;
V dz_746 = default;
{ V _t742 = ListOf(_a737);
{ V _t743 = GetIdx(_t742, 0D);
dx_744 = _t743; }
{ V _t745 = GetIdx(_t742, 1D);
dz_746 = _t745; }
}
pts_748 = Call(rep_19, V.Undef, ((V)(9D)), FnTup((V _arrowThis756, int _argc749, V i_755, V _a752, V _a753, V _a754, V[] _rest750) => {
double t_757 = 0;
double a_758 = 0;
t_757 = (ToNum(i_755) / 8D);
a_758 = ((t_757 * 3.6) + (ToNum(j_741) * 2.1));
return new Tup(((V)((((ToNum(dx_744) * (1D - t_757)) + ((FdLibm.Cos(a_758) * 3.4) * (1D - (t_757 * 0.4)))) + ((ToNum(GetK(Arr(((V)((-8D))), ((V)(8D)), ((V)(2D))), j_741)) * t_757) * t_757)))), ((V)((2D + (t_757 * 58D)))), ((V)((((ToNum(dz_746) * (1D - t_757)) + ((FdLibm.Sin(a_758) * 3.4) * (1D - (t_757 * 0.4)))) + ((ToNum(GetK(Arr(((V)(2D)), ((V)(4D)), ((V)((-6D)))), j_741)) * t_757) * t_757)))));
return default;
}, 1, "", true));
tr_734.V(Call(tube_45, V.Undef, InvokeC(pts_748, "map", ref _mc767[29], Fn((V _arrowThis766, int _argc759, V q_765, V _a762, V _a763, V _a764, V[] _rest760) => {
return CallSpread1(p_730, V.Undef, q_765);
}, 1, "", true)), ((V)((4.6 - (ToNum(j_741) * 0.8)))), k_733, GetK(Arr(((V)("#7a6a58")), ((V)("#8a7a66")), ((V)("#6a5a4a"))), j_741), ((V)("#c8b8a0")), ((V)("#2e261e"))));
return default;
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-20D))), ((V)(62D)), ((V)(6D))), Arr(((V)(18D)), ((V)(76D)), ((V)((-4D)))), Arr(((V)(4D)), ((V)(82D)), ((V)((-6D))))), "forEach", ref _mc768[32], Fn((V _arrowThis776, int _argc769, V c_775, V _a772, V _a773, V _a774, V[] _rest770) => {
MC[] _mc785 = _mc;
return ((V)(tr_734.V(Call(tube_45, V.Undef, InvokeC(Call(curve_46, V.Undef, Arr(((V)(0D)), ((V)(56D)), ((V)(0D))), Arr(((V)((ToNum(GetI(c_775, 0)) * 0.4))), ((V)(62D)), ((V)((ToNum(GetI(c_775, 2)) * 0.4)))), c_775, ((V)(5D))), "map", ref _mc785[31], Fn((V _arrowThis784, int _argc777, V q_783, V _a780, V _a781, V _a782, V[] _rest778) => {
return CallSpread1(p_730, V.Undef, q_783);
}, 1, "", true)), ((V)(1.8)), k_733, ((V)("#7a6a58")), ((V)("#b8a890")), ((V)("#2e261e")))).Str));
}, 1, "", true));
return ((V)(string.Concat("<g>", ToStr(Call(sway_68, V.Undef, p_730, ((V)(50D)), ((V)(6D)), ((V)((-4D))), ((V)(0.7)), ((V)(6.4)))), tr_734.Str, ToStr(Call(LEAFT_65, V.Undef, s_731)), ToStr(Call(sprinkle_66, V.Undef, p_730, k_733, OL_665, Arr(((V)("#6a8456")), ((V)("#9ab286")), ((V)("#c8d8b4"))), ((V)("ols")), ((V)(16D)), ((V)(1.05)))), ToStr(Call(sprinkle_66, V.Undef, p_730, k_733, InvokeC(CY_668, "map", ref _mc768[33], Fn((V _arrowThis801, int _argc786, V _a788, V _a789, V _a790, V _a791, V[] _rest787) => {
V x_794 = default;
V z_796 = default;
V h_798 = default;
V r_800 = default;
{ V _t792 = ListOf(_a788);
{ V _t793 = GetIdx(_t792, 0D);
x_794 = _t793; }
{ V _t795 = GetIdx(_t792, 1D);
z_796 = _t795; }
{ V _t797 = GetIdx(_t792, 2D);
h_798 = _t797; }
{ V _t799 = GetIdx(_t792, 3D);
r_800 = _t799; }
}
return Arr(x_794, ((V)((5D + (ToNum(h_798) * 0.4)))), z_796, ((V)((ToNum(r_800) * 0.9))));
}, 1, "", true)), CYG_669, ((V)("cys")), ((V)(26D)), ((V)(0.8)))), "</g>")));
return default;
}, 2, "wrap", true))), ref _ic678[34]);
SetC(D_667, "fx", Fn((V _arrowThis809, int _argc802, V c_808, V _a805, V _a806, V _a807, V[] _rest803) => {
MC[] _mc837 = _mc;
IC[] _ic813 = _ic;
V p_810 = default;
V k_811 = default;
JsStrBuf f_812 = null;
p_810 = GetC(c_808, "p", ref _ic813[35]);
k_811 = GetC(c_808, "k", ref _ic813[36]);
f_812 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-40D))), ((V)(20D))), Arr(((V)((-30D))), ((V)(28D))), Arr(((V)(24D)), ((V)(26D))), Arr(((V)((-48D))), ((V)(6D))), Arr(((V)(36D)), ((V)(24D)))), "forEach", ref _mc837[35], Fn((V _arrowThis826, int _argc814, V _a816, V i_820, V _a818, V _a819, V[] _rest815) => {
MC[] _mc836 = _mc;
V q_827 = default;
V x_823 = default;
V z_825 = default;
{ V _t821 = ListOf(_a816);
{ V _t822 = GetIdx(_t821, 0D);
x_823 = _t822; }
{ V _t824 = GetIdx(_t821, 1D);
z_825 = _t824; }
}
q_827 = Call(p_810, V.Undef, x_823, ((V)(1.6)), z_825);
f_812.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_827)), ") scale(", ToStr(Call(n4_21, V.Undef, k_811)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)("-4")), ((V)("4")), ((V)("-4"))), ((V)((3D + (ToNum(i_820) * 0.4)))), ((V)((-ToNum(i_820)))))), ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(7D)), Fn((V _arrowThis835, int _argc828, V j_834, V _a831, V _a832, V _a833, V[] _rest829) => {
return ((V)(string.Concat("<path d=\"M0 0Q", ToStr(Call(f1_18, V.Undef, ((V)(((ToNum(j_834) - 3D) * 1.4))))), " -5 ", ToStr(Call(f1_18, V.Undef, ((V)(((ToNum(j_834) - 3D) * 2.2))))), " -9\" stroke=\"#7a9a5a\" stroke-width=\"0.6\" fill=\"none\"/><ellipse cx=\"", ToStr(Call(f1_18, V.Undef, ((V)(((ToNum(j_834) - 3D) * 2.2))))), "\" cy=\"-10.6\" rx=\"0.8\" ry=\"2\" fill=\"", (NumTruthy((ToNum(j_834) % 2D)) ? "#9a7ad8" : "#b49af0"), "\"/>")));
}, 1, "", true)), "join", ref _mc836[34], ((V)("")))), "</g></g>"));
return default;
}, 2, "", true));
return Lit(ref _sh[30], _ln[30], LEAF_64, ((V)(f_812.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_810, V.Undef, ((V)((-64D))), ((V)(0D)), ((V)((-40D)))), Call(p_810, V.Undef, ((V)(64D)), ((V)(0D)), ((V)(40D))), Call(p_810, V.Undef, ((V)((-64D))), ((V)(0D)), ((V)(40D))), Call(p_810, V.Undef, ((V)(64D)), ((V)(0D)), ((V)((-40D)))), Call(p_810, V.Undef, ((V)(0D)), ((V)(98D)), ((V)(0D))), Call(p_810, V.Undef, ((V)(44D)), ((V)(92D)), ((V)((-16D)))), Call(p_810, V.Undef, ((V)((-36D))), ((V)(76D)), ((V)(6D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic678[37]);
return D_667;
return default;
}, 1, "", true), ref _ic74[38]);
SetC(N_54, "zen8", Fn((V _arrowThis845, int _argc838, V S_844, V _a841, V _a842, V _a843, V[] _rest839) => {
IC[] _ic907 = _ic;
V LS_846 = default;
V LS2_847 = default;
V D_848 = default;
V lantern_849 = default;
LS_846 = ((V)("#d8cfbc"));
LS2_847 = ((V)("#c8bea8"));
D_848 = Lit(ref _sh[32], _ln[32], ((V)(150D)), ((V)(100D)), Fn((V _arrowThis856, int _argc850, V _a852, V _a853, V _a854, V _a855, V[] _rest851) => {
return Lit(ref _sh[31], _ln[31], ((V)(26D)), ((V)(40D)));
}, 0, "glow", true));
lantern_849 = Fn((V _arrowThis866, int _argc857, V o_863, V x_864, V z_865, V _a862, V[] _rest858) => {
Invoke(o_863, "push", Call(cyl_13, V.Undef, x_864, ((V)(0D)), z_865, ((V)(7D)), ((V)(3D)), LS2_847, Call(pt_32, V.Undef, Lit(ref _sh[33], _ln[33], ((V)(8D))))), Call(cyl_13, V.Undef, x_864, ((V)(3D)), z_865, ((V)(3D)), ((V)(14D)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[34], _ln[34], ((V)(8D))))), Call(cyl_13, V.Undef, x_864, ((V)(17D)), z_865, ((V)(6D)), ((V)(2D)), LS2_847, Call(pt_32, V.Undef, Lit(ref _sh[35], _ln[35], ((V)(8D))))), Call(box_12, V.Undef, x_864, ((V)(19D)), z_865, ((V)(9D)), ((V)(8D)), ((V)(9D)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(0.8))))), Call(cyl_13, V.Undef, x_864, ((V)(27D)), z_865, ((V)(10D)), ((V)(4D)), LS2_847, Call(pt_32, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.34))))))), Call(cyl_13, V.Undef, x_864, ((V)(31D)), z_865, ((V)(2.4)), ((V)(2D)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(8D))))), Call(ball_14, V.Undef, x_864, ((V)(34D)), z_865, ((V)(2.4)), LS2_847, Call(pt_32, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(1.4)), ((V)(3D)), ((V)(8D))))));
return default;
}, 3, "", true);
SetC(D_848, "build", Fn((V _arrowThis874, int _argc867, V P_873, V _a870, V _a871, V _a872, V[] _rest868) => {
MC[] _mc891 = _mc;
V o_875 = default;
o_875 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(148D)), ((V)(1.2)), ((V)(98D)), ((V)("#e8e2d4")), Call(pt_32, V.Undef, Lit(ref _sh[40], _ln[40], ((V)(2D))))));
Invoke(o_875, "push", Call(cyl_13, V.Undef, ((V)(0D)), ((V)(1.2)), ((V)((-18D))), ((V)(18D)), ((V)(5D)), LS2_847, Call(pt_32, V.Undef, Lit(ref _sh[41], _ln[41], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.92))))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(9D)), ((V)((-18D))), ((V)(15D)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(1.05)), ((V)(0.42)), ((V)(0.8)), ((V)(4D)), ((V)(16D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(10D)), ((V)((-21D))), ((V)(9.5)), ((V)(18D)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(18D)), ((V)(7.5)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.08))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.72))))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(31.6)), ((V)((-21D))), ((V)(6.2)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(5D)), ((V)(14D)), ((V)(1.08))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(38.6)), ((V)((-21D))), ((V)(2.6)), LS2_847, Call(pt_32, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(3D)), ((V)(10D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(13.6)), ((V)((-13.6))), ((V)(4.6)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[46], _ln[46], ((V)(1.4)), ((V)(0.5)), ((V)(3D)), ((V)(10D))))), Call(ball_14, V.Undef, ((V)((-9.6))), ((V)(22D)), ((V)((-20.6))), ((V)(3.2)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[47], _ln[47], ((V)(1.6)), ((V)(3D)), ((V)(8D))))), Call(ball_14, V.Undef, ((V)(9.6)), ((V)(22D)), ((V)((-20.6))), ((V)(3.2)), LS_846, Call(pt_32, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(1.6)), ((V)(3D)), ((V)(8D))))));
Call(lantern_849, V.Undef, o_875, ((V)((-48D))), ((V)((-26D))));
Call(lantern_849, V.Undef, o_875, ((V)(50D)), ((V)((-22D))));
InvokeC(Arr(Arr(((V)((-30D))), ((V)(22D)), ((V)(9D))), Arr(((V)((-6D))), ((V)(30D)), ((V)(8D))), Arr(((V)(20D)), ((V)(26D)), ((V)(9D)))), "forEach", ref _mc891[37], Fn((V _arrowThis889, int _argc876, V _a878, V _a879, V _a880, V _a881, V[] _rest877) => {
MC[] _mc890 = _mc;
V x_884 = default;
V z_886 = default;
V r_888 = default;
{ V _t882 = ListOf(_a878);
{ V _t883 = GetIdx(_t882, 0D);
x_884 = _t883; }
{ V _t885 = GetIdx(_t882, 1D);
z_886 = _t885; }
{ V _t887 = GetIdx(_t882, 2D);
r_888 = _t887; }
}
return PushC(o_875, ref _mc890[36], Call(cyl_13, V.Undef, x_884, ((V)(1.2)), z_886, r_888, ((V)(1.4)), ((V)("#9a9488")), Call(pt_32, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(12D)), ((V)((ToNum(r_888) * 0.7)))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-60D))), ((V)(20D)), ((V)(9D))), Arr(((V)(58D)), ((V)(30D)), ((V)(7D))), Arr(((V)((-52D))), ((V)((-40D))), ((V)(7D))), Arr(((V)(40D)), ((V)(2D)), ((V)(5D)))), "forEach", ref _mc891[39], Fn((V _arrowThis905, int _argc892, V _a894, V _a895, V _a896, V _a897, V[] _rest893) => {
MC[] _mc906 = _mc;
V x_900 = default;
V z_902 = default;
V r_904 = default;
{ V _t898 = ListOf(_a894);
{ V _t899 = GetIdx(_t898, 0D);
x_900 = _t899; }
{ V _t901 = GetIdx(_t898, 1D);
z_902 = _t901; }
{ V _t903 = GetIdx(_t898, 2D);
r_904 = _t903; }
}
return PushC(o_875, ref _mc906[38], Call(ball_14, V.Undef, x_900, ((V)(0.8)), z_902, r_904, ((V)("#5f8a3e")), Call(fb_59, V.Undef, Lit(ref _sh[50], _ln[50], ((V)(0.5)), ((V)(4D)), ((V)(12D))))));
}, 1, "", true));
InvokeC(o_875, "push", ref _mc891[40], Call(ball_14, V.Undef, ((V)(40D)), ((V)(1D)), ((V)((-40D))), ((V)(9D)), ((V)("#8a8478")), Call(pt_32, V.Undef, Lit(ref _sh[51], _ln[51], ((V)(1.4)), ((V)(0.8)), ((V)(4D)), ((V)(12D))))), Call(ball_14, V.Undef, ((V)((-24D))), ((V)(1D)), ((V)((-40D))), ((V)(6D)), ((V)("#7a756a")), Call(pt_32, V.Undef, Lit(ref _sh[52], _ln[52], ((V)(1.2)), ((V)(0.9)), ((V)(4D)), ((V)(10D))))));
return o_875;
return default;
}, 1, "", true), ref _ic907[39]);
SetC(D_848, "fx", Fn((V _arrowThis915, int _argc908, V c_914, V _a911, V _a912, V _a913, V[] _rest909) => {
MC[] _mc955 = _mc;
IC[] _ic922 = _ic;
V p_916 = default;
V k_917 = default;
JsStrBuf f_918 = null;
JsStrBuf un_919 = null;
JsStrBuf rk_920 = null;
V q_921 = default;
p_916 = GetC(c_914, "p", ref _ic922[40]);
k_917 = GetC(c_914, "k", ref _ic922[41]);
f_918 = new JsStrBuf("");
un_919 = JsStrBuf.Local("");
rk_920 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(15D)), Fn((V _arrowThis930, int _argc923, V i_929, V _a926, V _a927, V _a928, V[] _rest924) => {
double z_931 = 0;
z_931 = ((-46D) + (ToNum(i_929) * 6.4));
rk_920.S(string.Concat("<path d=\"M-72 ", ToStr(Call(f1_18, V.Undef, ((V)(z_931)))), "Q-36 ", ToStr(Call(f1_18, V.Undef, ((V)((z_931 + 1.2))))), " 0 ", ToStr(Call(f1_18, V.Undef, ((V)(z_931)))), "T72 ", ToStr(Call(f1_18, V.Undef, ((V)(z_931)))), "\" stroke=\"#c8bfae\" stroke-width=\"0.9\" fill=\"none\"/><path d=\"M-72 ", ToStr(Call(f1_18, V.Undef, ((V)((z_931 + 0.9))))), "Q-36 ", ToStr(Call(f1_18, V.Undef, ((V)((z_931 + 2.1))))), " 0 ", ToStr(Call(f1_18, V.Undef, ((V)((z_931 + 0.9))))), "T72 ", ToStr(Call(f1_18, V.Undef, ((V)((z_931 + 0.9))))), "\" stroke=\"#ffffff\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.7\"/>"));
return default;
}, 1, "", true));
f_918.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_916, ((V)(1.25)))), "\"><g clip-path=\"url(#z8c)\">", rk_920.Str, "</g>", ToStr(InvokeC(InvokeC(Arr(Arr(((V)(40D)), ((V)((-40D))), ((V)(13D))), Arr(((V)((-24D))), ((V)((-40D))), ((V)(9D)))), "map", ref _mc955[42], Fn((V _arrowThis945, int _argc932, V _a934, V _a935, V _a936, V _a937, V[] _rest933) => {
MC[] _mc954 = _mc;
V x_940 = default;
V z_942 = default;
V r_944 = default;
{ V _t938 = ListOf(_a934);
{ V _t939 = GetIdx(_t938, 0D);
x_940 = _t939; }
{ V _t941 = GetIdx(_t938, 1D);
z_942 = _t941; }
{ V _t943 = GetIdx(_t938, 2D);
r_944 = _t943; }
}
return InvokeC(Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis953, int _argc946, V j_952, V _a949, V _a950, V _a951, V[] _rest947) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_940), "\" cy=\"", ToStr(z_942), "\" rx=\"", ToStr(Add(r_944, ((V)((ToNum(j_952) * 3.4))))), "\" ry=\"", NumStr((ToNum(Add(r_944, ((V)((ToNum(j_952) * 3.4))))) * 0.8)), "\" fill=\"none\" stroke=\"#c8bfae\" stroke-width=\"0.9\"/>")));
}, 1, "", true)), "join", ref _mc954[41], ((V)("")));
}, 1, "", true)), "join", ref _mc955[43], ((V)("")))), "</g>"));
InvokeC(Arr(Arr(((V)((-48D))), ((V)((-26D)))), Arr(((V)(50D)), ((V)((-22D))))), "forEach", ref _mc955[44], Fn((V _arrowThis968, int _argc956, V _a958, V i_962, V _a960, V _a961, V[] _rest957) => {
Tup q_969 = default;
V u_970 = default;
Tup g_971 = default;
V x_965 = default;
V z_967 = default;
{ V _t963 = ListOf(_a958);
{ V _t964 = GetIdx(_t963, 0D);
x_965 = _t964; }
{ V _t966 = GetIdx(_t963, 1D);
z_967 = _t966; }
}
q_969 = CallT(p_916, V.Undef, x_965, ((V)(23D)), Add(z_967, ((V)(4.6))));
u_970 = k_917;
f_918.S(string.Concat("<rect x=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(q_969.Get(0)) - (2.4 * ToNum(u_970))))))), "\" y=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(q_969.Get(1)) - (2.6 * ToNum(u_970))))))), "\" width=\"", ToStr(Call(f1_18, V.Undef, ((V)((4.8 * ToNum(u_970)))))), "\" height=\"", ToStr(Call(f1_18, V.Undef, ((V)((5D * ToNum(u_970)))))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(u_970)))))), "\" fill=\"#ffd27a\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.82;0.95;0.75")), ((V)(2.2)), ((V)((-ToNum(i_962)))))), "</rect>"));
g_971 = CallT(p_916, V.Undef, x_965, ((V)(23D)), z_967);
f_918.S(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, g_971.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, g_971.Get(1))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((14D * ToNum(u_970)))))), "\" fill=\"url(#f7g)\" opacity=\"0.65\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.5;0.75;0.55")), ((V)(2.4)), ((V)((-ToNum(i_962)))))), "</circle>"));
return default;
}, 2, "", true));
q_921 = Call(p_916, V.Undef, ((V)(0D)), ((V)(33D)), ((V)((-15.2))));
f_918.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_921)), ") scale(", ToStr(Call(n4_21, V.Undef, k_917)), ")\"><path d=\"M-2.4 -1.2q1 -0.7 1.8 0M0.6 -1.2q1 -0.7 1.8 0\" stroke=\"#8a8270\" stroke-width=\"0.5\" fill=\"none\"/><path d=\"M-1 2.4q1 0.6 2 0\" stroke=\"#8a8270\" stroke-width=\"0.45\" fill=\"none\"/></g>"));
un_919.V(Call(glowE_52, V.Undef, p_916, ((V)(0D)), ((V)(0D)), ((V)((-18D))), ((V)(30D)), ((V)(20D)), ((V)("#ffe6a8")), ((V)(0.2))));
return Lit(ref _sh[53], _ln[53], ((V)(JsStrBuf.Begin().V(FDEF_50).S(string.Concat("<clipPath id=\"z8c\"><path d=\"M-72 -48H72V48H-72Z M20 -40a20 16 0 1 0 40 0a20 16 0 1 0 -40 0Z M-38 -40a14 11 0 1 0 28 0a14 11 0 1 0 -28 0Z\" clip-rule=\"evenodd\"/></clipPath>", "")).End())), ((V)(un_919.Str)), ((V)(f_918.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_916, V.Undef, ((V)((-76D))), ((V)(0D)), ((V)((-50D)))), Call(p_916, V.Undef, ((V)(76D)), ((V)(0D)), ((V)(50D))), Call(p_916, V.Undef, ((V)((-76D))), ((V)(0D)), ((V)(50D))), Call(p_916, V.Undef, ((V)(76D)), ((V)(0D)), ((V)((-50D)))), Call(p_916, V.Undef, ((V)(0D)), ((V)(46D)), ((V)((-21D)))), Call(p_916, V.Undef, ((V)((-48D))), ((V)(40D)), ((V)((-26D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic907[42]);
return D_848;
return default;
}, 1, "", true), ref _ic74[43]);
SetC(N_54, "cedarBed8", Fn((V _arrowThis979, int _argc972, V S_978, V _a975, V _a976, V _a977, V[] _rest973) => {
IC[] _ic1050 = _ic;
V si_980 = default;
V CED_981 = default;
V CED2_982 = default;
double W_983 = 0;
double DZ_984 = 0;
double H_985 = 0;
V D_986 = default;
si_980 = Call(stageOf_70, V.Undef, S_978);
CED_981 = ((V)("#b9733e"));
CED2_982 = ((V)("#cf8f55"));
W_983 = 50D;
DZ_984 = 24D;
H_985 = 16D;
D_986 = Lit(ref _sh[54], _ln[54], ((V)(120D)), ((V)(70D)));
SetC(D_986, "build", Fn((V _arrowThis994, int _argc987, V P_993, V _a990, V _a991, V _a992, V[] _rest988) => {
MC[] _mc1018 = _mc;
V o_995 = default;
o_995 = Arr();
InvokeC(Arr(Arr(((V)(0D)), ((V)(DZ_984))), Arr(((V)(0D)), ((V)((-DZ_984))))), "forEach", ref _mc1018[47], Fn((V _arrowThis1007, int _argc996, V _a998, V _a999, V _a1000, V _a1001, V[] _rest997) => {
MC[] _mc1017 = _mc;
V x_1004 = default;
V z_1006 = default;
{ V _t1002 = ListOf(_a998);
{ V _t1003 = GetIdx(_t1002, 0D);
x_1004 = _t1003; }
{ V _t1005 = GetIdx(_t1002, 1D);
z_1006 = _t1005; }
}
return InvokeC(Arr(((V)(0D)), ((V)(8D))), "forEach", ref _mc1017[46], Fn((V _arrowThis1015, int _argc1008, V y_1014, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
MC[] _mc1016 = _mc;
return PushC(o_995, ref _mc1016[45], Call(box_12, V.Undef, x_1004, y_1014, z_1006, ((V)((2D * W_983))), ((V)(7.6)), ((V)(3D)), (Truthy(y_1014) ? CED2_982 : CED_981), Call(wd_30, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(0.6))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-W_983))), ((V)(W_983))), "forEach", ref _mc1018[50], Fn((V _arrowThis1026, int _argc1019, V x_1025, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
MC[] _mc1036 = _mc;
return InvokeC(Arr(((V)(0D)), ((V)(8D))), "forEach", ref _mc1036[49], Fn((V _arrowThis1034, int _argc1027, V y_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
MC[] _mc1035 = _mc;
return PushC(o_995, ref _mc1035[48], Call(box_12, V.Undef, x_1025, y_1033, ((V)(0D)), ((V)(3D)), ((V)(7.6)), ((V)(((2D * DZ_984) - 3D))), (Truthy(y_1033) ? CED2_982 : CED_981), Call(wd_30, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(0.6))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-W_983))), ((V)((-DZ_984)))), Arr(((V)(W_983)), ((V)((-DZ_984)))), Arr(((V)((-W_983))), ((V)(DZ_984))), Arr(((V)(W_983)), ((V)(DZ_984)))), "forEach", ref _mc1018[52], Fn((V _arrowThis1048, int _argc1037, V _a1039, V _a1040, V _a1041, V _a1042, V[] _rest1038) => {
MC[] _mc1049 = _mc;
V x_1045 = default;
V z_1047 = default;
{ V _t1043 = ListOf(_a1039);
{ V _t1044 = GetIdx(_t1043, 0D);
x_1045 = _t1044; }
{ V _t1046 = GetIdx(_t1043, 1D);
z_1047 = _t1046; }
}
return InvokeC(o_995, "push", ref _mc1049[51], Call(box_12, V.Undef, x_1045, ((V)(0D)), z_1047, ((V)(4.4)), ((V)((H_985 + 2D))), ((V)(4.4)), ((V)("#a8683a")), Call(wd_30, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(0.6))))), Call(box_12, V.Undef, x_1045, ((V)((H_985 + 2D))), z_1047, ((V)(5.4)), ((V)(1.2)), ((V)(5.4)), CED2_982, Call(wd_30, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(0.4))))));
}, 1, "", true));
PushC(o_995, ref _mc1018[53], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(((2D * W_983) - 3D))), ((V)((H_985 - 2.4))), ((V)(((2D * DZ_984) - 3D))), ((V)("#3a2a1e")), Call(pt_32, V.Undef, Lit(ref _sh[59], _ln[59], ((V)(0.4))))));
return o_995;
return default;
}, 1, "", true), ref _ic1050[44]);
SetC(D_986, "fx", Fn((V _arrowThis1058, int _argc1051, V c_1057, V _a1054, V _a1055, V _a1056, V[] _rest1052) => {
MC[] _mc1075 = _mc;
IC[] _ic1066 = _ic;
V p_1059 = default;
V k_1060 = default;
JsStrBuf f_1061 = null;
V rows_1062 = default;
V cols_1063 = default;
V grow_1064 = default;
V plant_1065 = default;
p_1059 = GetC(c_1057, "p", ref _ic1066[45]);
k_1060 = GetC(c_1057, "k", ref _ic1066[46]);
f_1061 = new JsStrBuf("");
f_1061.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1059, ((V)((H_985 - 2.3))))), "\">", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis1074, int _argc1067, V i_1073, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
return ((V)(string.Concat("<path d=\"M", NumStr(((-W_983) + 4D)), " ", NumStr(((-14D) + (ToNum(i_1073) * 14D))), "H", NumStr((W_983 - 4D)), "\" stroke=\"#2a1c12\" stroke-width=\"2.4\" opacity=\"0.6\"/><path d=\"M", NumStr(((-W_983) + 4D)), " ", NumStr(((-15D) + (ToNum(i_1073) * 14D))), "H", NumStr((W_983 - 4D)), "\" stroke=\"#5a4230\" stroke-width=\"0.8\" opacity=\"0.7\"/>")));
}, 1, "", true)), "join", ref _mc1075[54], ((V)("")))), ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(40D)), Fn((V _arrowThis1083, int _argc1076, V i_1082, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)((((-W_983) + 4D) + ((ToNum(i_1082) * 23D) % ((2D * W_983) - 8D))))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)((((-DZ_984) + 4D) + ((ToNum(i_1082) * 17D) % ((2D * DZ_984) - 8D))))))), "\" r=\"0.6\" fill=\"#6a5240\"/>")));
}, 1, "", true)), "join", ref _mc1075[55], ((V)("")))), "</g>"));
InvokeC(Arr(Arr(((V)((DZ_984 + 1.55))), ((V)(1D)))), "forEach", ref _mc1075[57], Fn((V _arrowThis1090, int _argc1084, V _a1086, V _a1087, V _a1088, V _a1089, V[] _rest1085) => {
MC[] _mc1099 = _mc;
return InvokeC(Arr(((V)(3.8)), ((V)(11.8))), "forEach", ref _mc1099[56], Fn((V _arrowThis1098, int _argc1091, V y_1097, V _a1094, V _a1095, V _a1096, V[] _rest1092) => {
return ((V)(f_1061.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_1059, ((V)((DZ_984 + 1.55))), y_1097, ((V)((-W_983))))), "\"><path d=\"M2 0H", NumStr(((2D * W_983) - 2D)), "M8 1.6H", NumStr(((2D * W_983) - 12D)), "\" stroke=\"#7a4522\" stroke-width=\"0.3\" opacity=\"0.6\"/></g>")).Str));
}, 1, "", true));
}, 0, "", true));
rows_1062 = Arr(((V)((-14D))), ((V)(0D)), ((V)(14D)));
cols_1063 = Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis1107, int _argc1100, V i_1106, V _a1103, V _a1104, V _a1105, V[] _rest1101) => {
return ((V)(((-40D) + (ToNum(i_1106) * 16D))));
}, 1, "", true));
grow_1064 = Fn((V _arrowThis1115, int _argc1108, V d_1114, V _a1111, V _a1112, V _a1113, V[] _rest1109) => {
return ((V)((SEqN(si_980, 4D) ? "" : string.Concat("<animateTransform attributeName=\"transform\" type=\"scale\" values=\"0.6;1.08;1\" keyTimes=\"0;0.6;1\" dur=\"0.7s\"", ToStr(Call(B_58, V.Undef, d_1114)), " fill=\"freeze\" additive=\"sum\"/>"))));
}, 1, "", true);
plant_1065 = Fn((V _arrowThis1126, int _argc1116, V x_1122, V z_1123, V row_1124, V i_1125, V[] _rest1117) => {
MC[] _mc1139 = _mc;
V q_1127 = default;
double d_1128 = 0;
JsStrBuf g_1129 = null;
if (SEqN(si_980, 4D)) {
return ((V)(""));
}
q_1127 = Call(p_1059, V.Undef, x_1122, ((V)((H_985 - 2.3))), z_1123);
d_1128 = ((ToNum(i_1125) % 6D) * 0.06);
g_1129 = JsStrBuf.Local("");
if (SEqN(si_980, 0D)) {
g_1129.Set((((ToNum(i_1125) % 6D) == 0D) ? string.Concat("<path d=\"M0 0V-6\" stroke=\"#c9a070\" stroke-width=\"0.5\"/><rect x=\"-2.4\" y=\"-9.6\" width=\"4.8\" height=\"3.6\" rx=\"0.4\" fill=\"#fffaf0\" stroke=\"#9a8a6a\" stroke-width=\"0.2\"/><circle cy=\"-7.8\" r=\"1\" fill=\"", ToStr(GetK(Arr(((V)("#e8343c")), ((V)("#7ab854")), ((V)("#ff8a2a"))), row_1124)), "\"/>") : string.Concat("<ellipse rx=\"1.4\" ry=\"0.6\" fill=\"#2a1c12\"/><circle cx=\"-0.5\" cy=\"-0.3\" r=\"0.35\" fill=\"#d8c08a\"/><circle cx=\"0.6\" cy=\"-0.1\" r=\"0.35\" fill=\"#d8c08a\"/>", "")));
} else {
if (SEqN(si_980, 1D)) {
g_1129.Set(string.Concat("<path d=\"M0 0V-3.2\" stroke=\"#6fae44\" stroke-width=\"0.5\"/><path d=\"M0 -3Q-2.6 -4.8 -3 -2.6Q-1.4 -2 0 -3ZM0 -3Q2.6 -4.8 3 -2.6Q1.4 -2 0 -3Z\" fill=\"#8fd060\"/>", ""));
} else {
if (SEqN(row_1124, 0D)) {
V t_1130 = default;
t_1130 = (GeN(si_980, 3D) ? V.True : V.False);
g_1129.Set(string.Concat("<path d=\"M0 0V-24\" stroke=\"#c9a070\" stroke-width=\"0.7\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)((SEqN(si_980, 2D) ? 4D : 6D))), Fn((V _arrowThis1138, int _argc1131, V j_1137, V _a1134, V _a1135, V _a1136, V[] _rest1132) => {
return ((V)(string.Concat("<path d=\"M0 ", NumStr(((-4D) - (ToNum(j_1137) * 3.4))), "q", NumStr((NumTruthy((ToNum(j_1137) % 2D)) ? 4D : (-4D))), " -2 ", NumStr((NumTruthy((ToNum(j_1137) % 2D)) ? 6D : (-6D))), " 0q", NumStr((NumTruthy((ToNum(j_1137) % 2D)) ? (-3D) : 3D)), " 1.6 ", NumStr((NumTruthy((ToNum(j_1137) % 2D)) ? (-6D) : 6D)), " 0Z\" fill=\"", (NumTruthy((ToNum(j_1137) % 2D)) ? "#3f8a34" : "#5aa844"), "\"/>")));
}, 1, "", true)), "join", ref _mc1139[58], ((V)("")))), ToStr((Truthy(t_1130) ? InvokeC(InvokeC(Arr(Arr(((V)((-3D))), ((V)((-10D)))), Arr(((V)(3D)), ((V)((-14D)))), Arr(((V)((-2.6))), ((V)((-18D)))), Arr(((V)(2.4)), ((V)((-7D))))), "map", ref _mc1139[59], Fn((V _arrowThis1151, int _argc1140, V _a1142, V _a1143, V _a1144, V _a1145, V[] _rest1141) => {
V u_1148 = default;
V v_1150 = default;
{ V _t1146 = ListOf(_a1142);
{ V _t1147 = GetIdx(_t1146, 0D);
u_1148 = _t1147; }
{ V _t1149 = GetIdx(_t1146, 1D);
v_1150 = _t1149; }
}
return ((V)(string.Concat("<circle cx=\"", ToStr(u_1148), "\" cy=\"", ToStr(v_1150), "\" r=\"2.1\" fill=\"#e8343c\"/><ellipse cx=\"", NumStr((ToNum(u_1148) - 0.6)), "\" cy=\"", NumStr((ToNum(v_1150) - 0.7)), "\" rx=\"0.7\" ry=\"0.45\" fill=\"#ffffff\" opacity=\"0.6\"/><path d=\"M", NumStr((ToNum(u_1148) - 0.8)), " ", NumStr((ToNum(v_1150) - 2D)), "l0.8 0.6l0.8 -0.6\" stroke=\"#3f8a34\" stroke-width=\"0.4\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc1139[60], ((V)(""))) : ((V)(""))))));
} else {
if (SEqN(row_1124, 1D)) {
double r_1152 = 0;
r_1152 = (SEqN(si_980, 2D) ? 3.4 : 4.6);
g_1129.Set(JsStrBuf.Begin().V(InvokeC(Call(rep_19, V.Undef, ((V)(7D)), Fn((V _arrowThis1160, int _argc1153, V j_1159, V _a1156, V _a1157, V _a1158, V[] _rest1154) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, ((V)(((FdLibm.Cos((ToNum(j_1159) * 0.9)) * r_1152) * 0.5))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)((((-r_1152) * 0.6) + ((FdLibm.Sin((ToNum(j_1159) * 0.9)) * r_1152) * 0.25)))))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((r_1152 * 0.62))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((r_1152 * 0.42))))), "\" fill=\"", ToStr(GetIdx(Arr(((V)("#9ad86a")), ((V)("#7ac050")), ((V)("#b4e88a"))), (ToNum(j_1159) % 3D))), "\" stroke=\"#5a9a3a\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _mc1139[61], ((V)("")))).S(string.Concat("<ellipse cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-r_1152) * 0.7))))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((r_1152 * 0.35))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((r_1152 * 0.3))))), "\" fill=\"#d8f2b0\"/>")).End());
} else {
g_1129.Set(string.Concat((GeN(si_980, 3D) ? "<path d=\"M-1.4 0L0 4L1.4 0Z\" fill=\"#ff8a2a\" transform=\"translate(0 -1)\"/>" : ""), ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis1168, int _argc1161, V j_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
return ((V)(string.Concat("<path d=\"M0 0Q", NumStr(((ToNum(j_1167) - 2D) * 1.6)), " -4 ", NumStr(((ToNum(j_1167) - 2D) * 2.4)), " ", NumStr((-(SEqN(si_980, 2D) ? 6D : 9D))), "\" stroke=\"#5aa844\" stroke-width=\"0.8\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc1139[62], ((V)(""))))));
}
}
}
}
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_1127)), ") scale(", ToStr(Call(n4_21, V.Undef, k_1060)), ")\"><g>", ToStr(Call(grow_1064, V.Undef, ((V)(d_1128)))), g_1129.Str, "</g></g>")));
return default;
}, 4, "", true);
InvokeC(rows_1062, "forEach", ref _mc1075[64], Fn((V _arrowThis1177, int _argc1169, V z_1175, V row_1176, V _a1173, V _a1174, V[] _rest1170) => {
MC[] _mc1188 = _mc;
return InvokeC(cols_1063, "forEach", ref _mc1188[63], Fn((V _arrowThis1186, int _argc1178, V x_1184, V i_1185, V _a1182, V _a1183, V[] _rest1179) => {
if (Truthy(((SEqN(row_1176, 0D) ? V.True : V.False) is var _t1187 && !Truthy(_t1187) ? _t1187 : ((V)((ToNum(i_1185) % 2D)))))) {
return default;
}
f_1061.V(Call(plant_1065, V.Undef, Add(x_1184, ((V)((SEqN(row_1176, 1D) ? 6D : 0D)))), z_1175, row_1176, i_1185));
return default;
}, 2, "", true));
}, 2, "", true));
if (SEqN(si_980, 4D)) {
V q_1189 = default;
q_1189 = Call(p_1059, V.Undef, ((V)((W_983 + 18D))), ((V)(0D)), ((V)(10D)));
f_1061.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_1189)), ") scale(", ToStr(Call(n4_21, V.Undef, k_1060)), ")\"><ellipse cy=\"0.6\" rx=\"11\" ry=\"3\" fill=\"#000000\" opacity=\"0.15\"/><path d=\"M-9 -8H9L7 0H-7Z\" fill=\"#c9965a\" stroke=\"#7a5430\" stroke-width=\"0.4\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(4D)), Fn((V _arrowThis1197, int _argc1190, V j_1196, V _a1193, V _a1194, V _a1195, V[] _rest1191) => {
return ((V)(string.Concat("<path d=\"M-8.4 ", NumStr(((-6.4) + (ToNum(j_1196) * 1.8))), "H8.4\" stroke=\"#9a6a3a\" stroke-width=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc1075[65], ((V)("")))), "<path d=\"M-8 -8Q0 -22 8 -8\" stroke=\"#9a6a3a\" stroke-width=\"1.2\" fill=\"none\"/>")).V(InvokeC(InvokeC(Arr(Arr(((V)((-5D))), ((V)((-10D))), ((V)("#e8343c")), ((V)(2.4))), Arr(((V)((-1D))), ((V)((-11D))), ((V)("#e8343c")), ((V)(2.4))), Arr(((V)(3D)), ((V)((-10D))), ((V)("#9ad86a")), ((V)(3.2))), Arr(((V)(6.4)), ((V)((-9.4))), ((V)("#ff8a2a")), ((V)(1.8))), Arr(((V)((-6.6))), ((V)((-9D))), ((V)("#ff8a2a")), ((V)(1.8)))), "map", ref _mc1075[66], Fn((V _arrowThis1214, int _argc1198, V _a1200, V j_1204, V _a1202, V _a1203, V[] _rest1199) => {
V u_1207 = default;
V v_1209 = default;
V col_1211 = default;
V r_1213 = default;
{ V _t1205 = ListOf(_a1200);
{ V _t1206 = GetIdx(_t1205, 0D);
u_1207 = _t1206; }
{ V _t1208 = GetIdx(_t1205, 1D);
v_1209 = _t1208; }
{ V _t1210 = GetIdx(_t1205, 2D);
col_1211 = _t1210; }
{ V _t1212 = GetIdx(_t1205, 3D);
r_1213 = _t1212; }
}
return ((V)(string.Concat("<g opacity=\"0\">", ToStr(Call(once_35, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.2)), ((V)((0.2 + (ToNum(j_1204) * 0.18)))))), "<circle cx=\"", ToStr(u_1207), "\" cy=\"", ToStr(v_1209), "\" r=\"", ToStr(r_1213), "\" fill=\"", ToStr(col_1211), "\">", ToStr(Call(once_35, V.Undef, ((V)("cy")), ((V)(string.Concat(NumStr((ToNum(v_1209) - 30D)), ";", NumStr((ToNum(v_1209) - 6D)), ";", ToStr(v_1209)))), ((V)("0;0.7;1")), ((V)(0.5)), ((V)((0.2 + (ToNum(j_1204) * 0.18)))))), "</circle></g>")));
}, 2, "", true)), "join", ref _mc1075[67], ((V)("")))).S("</g>");
}
return Lit(ref _sh[60], _ln[60], ((V)("")), ((V)(f_1061.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1059, V.Undef, ((V)(((-W_983) - 4D))), ((V)(0D)), ((V)(((-DZ_984) - 4D)))), Call(p_1059, V.Undef, ((V)((W_983 + 4D))), ((V)(0D)), ((V)((DZ_984 + 4D)))), Call(p_1059, V.Undef, ((V)(((-W_983) - 4D))), ((V)(0D)), ((V)((DZ_984 + 4D)))), Call(p_1059, V.Undef, ((V)((W_983 + 4D))), ((V)(0D)), ((V)(((-DZ_984) - 4D)))), Call(p_1059, V.Undef, ((V)((-40D))), ((V)((H_985 + 30D))), ((V)((-14D)))), Call(p_1059, V.Undef, ((V)((W_983 + 32D))), ((V)(0D)), ((V)(10D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1050[47]);
return D_986;
return default;
}, 1, "", true), ref _ic74[48]);
SetC(N_54, "tower8", Fn((V _arrowThis1222, int _argc1215, V S_1221, V _a1218, V _a1219, V _a1220, V[] _rest1216) => {
MC[] _mc1257 = _mc;
IC[] _ic1324 = _ic;
V si_1223 = default;
V TC_1224 = default;
V TC2_1225 = default;
V T_1226 = default;
V POCK_1227 = default;
V D_1228 = default;
V tier_1229 = default;
V soil_1230 = default;
si_1223 = Call(stageOf_70, V.Undef, S_1221);
TC_1224 = ((V)("#c4683a"));
TC2_1225 = ((V)("#b05a30"));
T_1226 = Arr(Arr(((V)(0D)), ((V)(26D)), ((V)(22D))), Arr(((V)(22D)), ((V)(19D)), ((V)(18D))), Arr(((V)(40D)), ((V)(13D)), ((V)(15D))));
POCK_1227 = Arr();
InvokeC(T_1226, "forEach", ref _mc1257[69], Fn((V _arrowThis1245, int _argc1231, V _a1233, V ti_1237, V _a1235, V _a1236, V[] _rest1232) => {
double n_1246 = 0;
V y_1240 = default;
V r_1242 = default;
V h_1244 = default;
{ V _t1238 = ListOf(_a1233);
{ V _t1239 = GetIdx(_t1238, 0D);
y_1240 = _t1239; }
{ V _t1241 = GetIdx(_t1238, 1D);
r_1242 = _t1241; }
{ V _t1243 = GetIdx(_t1238, 2D);
h_1244 = _t1243; }
}
n_1246 = (SEqN(ti_1237, 2D) ? 0D : 6D);
Call(rep_19, V.Undef, ((V)(n_1246)), Fn((V _arrowThis1254, int _argc1247, V i_1253, V _a1250, V _a1251, V _a1252, V[] _rest1248) => {
MC[] _mc1256 = _mc;
double th_1255 = 0;
th_1255 = ((((ToNum(i_1253) / n_1246) * 2D) * PI_55) + (ToNum(ti_1237) * 0.5));
PushC(POCK_1227, ref _mc1256[68], Arr(((V)(th_1255)), Add(r_1242, ((V)(1.6))), Add(y_1240, ((V)((ToNum(h_1244) * 0.6)))), ti_1237));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
D_1228 = Lit(ref _sh[61], _ln[61], ((V)(64D)), ((V)(64D)), ((V)(1D)));
tier_1229 = Fn((V _arrowThis1265, int _argc1258, V ti_1264, V _a1261, V _a1262, V _a1263, V[] _rest1259) => {
MC[] _mc1275 = _mc;
V o_1266 = default;
V y_1267 = default;
V r_1268 = default;
V h_1269 = default;
o_1266 = Arr();
{ V _t1270 = GetK(T_1226, ti_1264);
{ V _t1271 = ListOf(_t1270);
{ V _t1272 = GetIdx(_t1271, 0D);
y_1267 = _t1272; }
{ V _t1273 = GetIdx(_t1271, 1D);
r_1268 = _t1273; }
{ V _t1274 = GetIdx(_t1271, 2D);
h_1269 = _t1274; }
} }
PushC(o_1266, ref _mc1275[70], Call(cyl_13, V.Undef, ((V)(0D)), y_1267, ((V)(0D)), r_1268, h_1269, TC_1224, Call(pt_32, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)((ToNum(h_1269) - 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(h_1269) - 2.6))), ((V)(0D)), ((V)(1.08))), Arr(h_1269, ((V)(0D)), ((V)(1.08))))))));
InvokeC(InvokeC(POCK_1227, "filter", ref _mc1275[72], Fn((V _arrowThis1298, int _argc1291, V q_1297, V _a1294, V _a1295, V _a1296, V[] _rest1292) => {
return (SEq(GetI(q_1297, 3), ti_1264) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc1275[73], Fn((V _arrowThis1289, int _argc1276, V _a1278, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
MC[] _mc1290 = _mc;
V th_1284 = default;
V r_1286 = default;
V y_1288 = default;
{ V _t1282 = ListOf(_a1278);
{ V _t1283 = GetIdx(_t1282, 0D);
th_1284 = _t1283; }
{ V _t1285 = GetIdx(_t1282, 1D);
r_1286 = _t1285; }
{ V _t1287 = GetIdx(_t1282, 2D);
y_1288 = _t1287; }
}
return InvokeC(o_1266, "push", ref _mc1290[71], Call(ball_14, V.Undef, ((V)((ToNum(r_1286) * FdLibm.Sin(ToNum(th_1284))))), ((V)((ToNum(y_1288) - 2D))), ((V)((ToNum(r_1286) * FdLibm.Cos(ToNum(th_1284))))), ((V)(4.2)), TC2_1225, Call(pt_32, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(0.8)), ((V)(4D)), ((V)(12D))))), Call(solid_11, V.Undef, Lit(ref _sh[64], _ln[64], ((V)("y")), ((V)("el")), Arr(((V)((ToNum(Add(r_1286, ((V)(1D)))) * FdLibm.Sin(ToNum(th_1284))))), ((V)((ToNum(Add(r_1286, ((V)(1D)))) * FdLibm.Cos(ToNum(th_1284)))))), ((V)(3.6)), ((V)(2.6)), ((V)((-ToNum(th_1284)))), ((V)(12D)), Arr(Arr(Add(y_1288, ((V)(1.2))), ((V)(0D))), Arr(Add(y_1288, ((V)(2D))), ((V)(0D)))), TC_1224, ((V)("paint")))));
}, 1, "", true));
return o_1266;
return default;
}, 1, "", true);
soil_1230 = Fn((V _arrowThis1307, int _argc1299, V p_1305, V ti_1306, V _a1303, V _a1304, V[] _rest1300) => {
V y_1308 = default;
V r_1309 = default;
V h_1310 = default;
{ V _t1311 = GetK(T_1226, ti_1306);
{ V _t1312 = ListOf(_t1311);
{ V _t1313 = GetIdx(_t1312, 0D);
y_1308 = _t1313; }
{ V _t1314 = GetIdx(_t1312, 1D);
r_1309 = _t1314; }
{ V _t1315 = GetIdx(_t1312, 2D);
h_1310 = _t1315; }
} }
return ((V)(string.Concat("<path d=\"", ToStr(Call(sp_41, V.Undef, p_1305, Call(ellPts_39, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((ToNum(r_1309) * 1.02))), ((V)((ToNum(r_1309) * 1.02))), ((V)(40D))), Add(y_1308, h_1310))), "\" fill=\"#3a2a1e\"/><path d=\"", ToStr(Call(sp_41, V.Undef, p_1305, Call(ellPts_39, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((ToNum(r_1309) * 0.7))), ((V)((ToNum(r_1309) * 0.7))), ((V)(30D))), Add(y_1308, h_1310))), "\" fill=\"#2a1c12\" opacity=\"0.5\"/>")));
return default;
}, 2, "", true);
SetC(D_1228, "build", Fn((V _arrowThis1323, int _argc1316, V P_1322, V _a1319, V _a1320, V _a1321, V[] _rest1317) => {
return Call(tier_1229, V.Undef, ((V)(0D)));
}, 1, "", true), ref _ic1324[49]);
SetC(D_1228, "layers", Arr(Lit(ref _sh[65], _ln[65], Fn((V _arrowThis1332, int _argc1325, V P_1331, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
return Call(tier_1229, V.Undef, ((V)(1D)));
}, 1, "build", true), Fn((V _arrowThis1341, int _argc1333, V p_1339, V s_1340, V _a1337, V _a1338, V[] _rest1334) => {
return Add(Call(soil_1230, V.Undef, p_1339, ((V)(0D))), s_1340);
}, 2, "wrap", true)), Lit(ref _sh[66], _ln[66], Fn((V _arrowThis1349, int _argc1342, V P_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
return Call(tier_1229, V.Undef, ((V)(2D)));
}, 1, "build", true), Fn((V _arrowThis1358, int _argc1350, V p_1356, V s_1357, V _a1354, V _a1355, V[] _rest1351) => {
return Add(Call(soil_1230, V.Undef, p_1356, ((V)(1D))), s_1357);
}, 2, "wrap", true))), ref _ic1324[50]);
SetC(D_1228, "fx", Fn((V _arrowThis1366, int _argc1359, V c_1365, V _a1362, V _a1363, V _a1364, V[] _rest1360) => {
MC[] _mc1451 = _mc;
IC[] _ic1372 = _ic;
V p_1367 = default;
V k_1368 = default;
V f_1369 = default;
V berry_1370 = default;
V tq_1371 = default;
p_1367 = GetC(c_1365, "p", ref _ic1372[51]);
k_1368 = GetC(c_1365, "k", ref _ic1372[52]);
f_1369 = Call(soil_1230, V.Undef, p_1367, ((V)(2D)));
berry_1370 = Fn((V _arrowThis1382, int _argc1373, V q_1379, V ripe_1380, V s_1381, V _a1378, V[] _rest1374) => {
MC[] _mc1391 = _mc;
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_1379)), ") scale(", ToStr(Call(n4_21, V.Undef, ((V)((ToNum(k_1368) * ToNum(s_1381)))))), ")\"><path d=\"M0 0Q-2.4 -0.2 -2 2.4Q-1 4.8 0 5.2Q1 4.8 2 2.4Q2.4 -0.2 0 0Z\" fill=\"", (Truthy(ripe_1380) ? "#e8243c" : (SEqN(si_1223, 2D) ? "#c8e08a" : "#f0f0d0")), "\"/>", ToStr((Truthy(ripe_1380) ? InvokeC(Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis1390, int _argc1383, V j_1389, V _a1386, V _a1387, V _a1388, V[] _rest1384) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)((((ToNum(j_1389) % 3D) - 1D) * 1D))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.6 + (System.Math.Floor((ToNum(j_1389) / 3D)) * 1.6)))))), "\" r=\"0.22\" fill=\"#ffe06a\"/>")));
}, 1, "", true)), "join", ref _mc1391[74], ((V)(""))) : ((V)("")))), "<path d=\"M-1.4 0L0 -1L1.4 0L0 0.6Z\" fill=\"#3f8a34\"/></g>")));
}, 3, "", true);
InvokeC(InvokeC(InvokeC(POCK_1227, "slice", ref _mc1451[78]), "sort", ref _mc1451[79], Fn((V _arrowThis1450, int _argc1442, V a_1448, V b_1449, V _a1446, V _a1447, V[] _rest1443) => {
return ((V)((ToNum(Call(facing_44, V.Undef, GetI(a_1448, 0))) - ToNum(Call(facing_44, V.Undef, GetI(b_1449, 0))))));
}, 2, "", true)), "forEach", ref _mc1451[80], Fn((V _arrowThis1408, int _argc1392, V _a1394, V i_1398, V _a1396, V _a1397, V[] _rest1393) => {
MC[] _mc1428 = _mc;
V fc_1409 = default;
V q_1410 = default;
V th_1401 = default;
V r_1403 = default;
V y_1405 = default;
V ti_1407 = default;
{ V _t1399 = ListOf(_a1394);
{ V _t1400 = GetIdx(_t1399, 0D);
th_1401 = _t1400; }
{ V _t1402 = GetIdx(_t1399, 1D);
r_1403 = _t1402; }
{ V _t1404 = GetIdx(_t1399, 2D);
y_1405 = _t1404; }
{ V _t1406 = GetIdx(_t1399, 3D);
ti_1407 = _t1406; }
}
fc_1409 = Call(facing_44, V.Undef, th_1401);
if (LtN(fc_1409, (-0.25))) {
return default;
}
q_1410 = Call(p_1367, V.Undef, ((V)((ToNum(Add(r_1403, ((V)(1D)))) * FdLibm.Sin(ToNum(th_1401))))), Add(y_1405, ((V)(1.8))), ((V)((ToNum(Add(r_1403, ((V)(1D)))) * FdLibm.Cos(ToNum(th_1401))))));
f_1369 = ((V)(JsStrBuf.Begin().V(f_1369).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_1410)), ") scale(", ToStr(Call(n4_21, V.Undef, k_1368)), ")\"><ellipse rx=\"3.2\" ry=\"1.3\" fill=\"#2a1c12\"/>", (SEqN(si_1223, 0D) ? "<path d=\"M0 0V-2.4\" stroke=\"#6fae44\" stroke-width=\"0.5\"/><path d=\"M0 -2.2q-1.6-1.4-2.2 0q1 0.6 2.2 0ZM0 -2.2q1.6-1.4 2.2 0q-1 0.6-2.2 0Z\" fill=\"#8fd060\"/>" : string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)("-4")), ((V)("4")), ((V)("-4"))), ((V)(3.6)), ((V)(((-ToNum(i_1398)) * 0.3))))), ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis1418, int _argc1411, V j_1417, V _a1414, V _a1415, V _a1416, V[] _rest1412) => {
MC[] _mc1427 = _mc;
return ((V)(string.Concat("<g transform=\"rotate(", NumStr(((-40D) + (ToNum(j_1417) * 40D))), ")\"><path d=\"M0 0V-4\" stroke=\"#4f8a34\" stroke-width=\"0.4\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis1426, int _argc1419, V m_1425, V _a1422, V _a1423, V _a1424, V[] _rest1420) => {
return ((V)(string.Concat("<path d=\"M0 -4Q", NumStr(((-2.2) + (ToNum(m_1425) * 2.2))), " -7.4 ", NumStr(((-1.4) + (ToNum(m_1425) * 1.4))), " -4.2Z\" fill=\"", (SEqN(m_1425, 1D) ? "#3f8a34" : "#5aa844"), "\" stroke=\"#2f6a26\" stroke-width=\"0.15\"/>")));
}, 1, "", true)), "join", ref _mc1427[75], ((V)("")))), "</g>")));
}, 1, "", true)), "join", ref _mc1428[76], ((V)("")))), "</g>", ToStr((SEqN(si_1223, 1D) ? Call(flower5_69, V.Undef, Arr(((V)(1.4)), ((V)((-2.2)))), ((V)(1D)), ((V)(0.9)), ((V)("#ffffff"))) : ((V)("")))))), "</g>")).End()));
if ((GeN(si_1223, 2D) && LtN(si_1223, 4D))) {
InvokeC(Arr(Arr(((V)((-1.6))), ((V)(0.2))), Arr(((V)(1.5)), ((V)(0.6)))), "forEach", ref _mc1428[77], Fn((V _arrowThis1440, int _argc1429, V _a1431, V _a1432, V _a1433, V _a1434, V[] _rest1430) => {
V b0_1441 = default;
V du_1437 = default;
V dy_1439 = default;
{ V _t1435 = ListOf(_a1431);
{ V _t1436 = GetIdx(_t1435, 0D);
du_1437 = _t1436; }
{ V _t1438 = GetIdx(_t1435, 1D);
dy_1439 = _t1438; }
}
b0_1441 = Call(p_1367, V.Undef, ((V)(((ToNum(Add(r_1403, ((V)(1.8)))) * FdLibm.Sin(ToNum(th_1401))) + (ToNum(du_1437) * FdLibm.Cos(ToNum(th_1401)))))), ((V)((ToNum(Add(y_1405, ((V)(2D)))) - ToNum(dy_1439)))), ((V)(((ToNum(Add(r_1403, ((V)(1.8)))) * FdLibm.Cos(ToNum(th_1401))) - (ToNum(du_1437) * FdLibm.Sin(ToNum(th_1401)))))));
f_1369 = Add(f_1369, Call(berry_1370, V.Undef, b0_1441, (SEqN(si_1223, 3D) ? V.True : V.False), ((V)(0.75))));
return default;
}, 1, "", true));
}
return default;
}, 2, "", true));
tq_1371 = Call(p_1367, V.Undef, ((V)(0D)), Add(GetI(GetI(T_1226, 2), 0), GetI(GetI(T_1226, 2), 2)), ((V)(0D)));
f_1369 = ((V)(JsStrBuf.Begin().V(f_1369).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, tq_1371)), ") scale(", ToStr(Call(n4_21, V.Undef, k_1368)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)("-3")), ((V)("3")), ((V)("-3"))), ((V)(4D)))), ToStr(InvokeC(Call(rep_19, V.Undef, ((V)((SEqN(si_1223, 0D) ? 3D : 9D))), Fn((V _arrowThis1459, int _argc1452, V j_1458, V _a1455, V _a1456, V _a1457, V[] _rest1453) => {
MC[] _mc1470 = _mc;
double a_1460 = 0;
double l_1461 = 0;
a_1460 = ((ToNum(j_1458) * 0.7) - 2.8);
l_1461 = (SEqN(si_1223, 0D) ? 3D : (LtN(si_1223, 3D) ? 8D : 11D));
return ((V)(string.Concat("<path d=\"M0 0Q", ToStr(Call(f1_18, V.Undef, ((V)((a_1460 * 2D))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-l_1461) * 0.5))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((a_1460 * 3D))))), " ", NumStr((-l_1461)), "\" stroke=\"", (NumTruthy((ToNum(j_1458) % 3D)) ? "#4f7a3a" : "#5a8a6a"), "\" stroke-width=\"0.6\" fill=\"none\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis1469, int _argc1462, V m_1468, V _a1465, V _a1466, V _a1467, V[] _rest1463) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, ((V)(((a_1460 * 3D) * (0.4 + (ToNum(m_1468) * 0.3))))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-l_1461) * (0.4 + (ToNum(m_1468) * 0.3))))))), "\" rx=\"", NumStr((NumTruthy((ToNum(j_1458) % 3D)) ? 1.4 : 0.5)), "\" ry=\"", NumStr((NumTruthy((ToNum(j_1458) % 3D)) ? 0.8 : 1.6)), "\" fill=\"", (NumTruthy((ToNum(j_1458) % 3D)) ? "#5aa844" : "#6a8a6a"), "\"/>")));
}, 1, "", true)), "join", ref _mc1470[81], ((V)("")))))));
return default;
}, 1, "", true)), "join", ref _mc1451[82], ((V)("")))), "</g></g>")).End()));
if (SEqN(si_1223, 4D)) {
V q_1471 = default;
q_1471 = Call(p_1367, V.Undef, ((V)(30D)), ((V)(0D)), ((V)(14D)));
f_1369 = ((V)(JsStrBuf.Begin().V(f_1369).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_1471)), ") scale(", ToStr(Call(n4_21, V.Undef, k_1368)), ")\"><ellipse cy=\"0.4\" rx=\"8\" ry=\"2\" fill=\"#000000\" opacity=\"0.15\"/><path d=\"M-7 -4.6H7Q6.4 0 0 0.4Q-6.4 0 -7 -4.6Z\" fill=\"#2f6fb0\" stroke=\"#1a3f6a\" stroke-width=\"0.3\"/><ellipse cy=\"-4.6\" rx=\"7\" ry=\"1.6\" fill=\"#f4efe6\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(7D)), Fn((V _arrowThis1479, int _argc1472, V j_1478, V _a1475, V _a1476, V _a1477, V[] _rest1473) => {
return ((V)(string.Concat("<g opacity=\"0\">", ToStr(Call(once_35, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.2)), ((V)((0.2 + (ToNum(j_1478) * 0.15)))))), "<g transform=\"translate(", NumStr(((-4.4) + ((ToNum(j_1478) % 4D) * 2.8))), " ", NumStr(((-5D) - (System.Math.Floor((ToNum(j_1478) / 4D)) * 2D))), ")\"><path d=\"M0 0Q-1.6 0 -1.4 1.8Q-0.6 3.4 0 3.6Q0.6 3.4 1.4 1.8Q1.6 0 0 0Z\" fill=\"#e8243c\"/><path d=\"M-1 0L0 -0.8L1 0Z\" fill=\"#3f8a34\"/></g></g>")));
}, 1, "", true)), "join", ref _mc1451[83], ((V)("")))), "</g>")).End()));
}
return Lit(ref _sh[67], _ln[67], ((V)("")), f_1369, Call(bbOf_28, V.Undef, Arr(Call(p_1367, V.Undef, ((V)((-32D))), ((V)(0D)), ((V)((-32D)))), Call(p_1367, V.Undef, ((V)(32D)), ((V)(0D)), ((V)(32D))), Call(p_1367, V.Undef, ((V)((-32D))), ((V)(0D)), ((V)(32D))), Call(p_1367, V.Undef, ((V)(32D)), ((V)(0D)), ((V)((-32D)))), Call(p_1367, V.Undef, ((V)(0D)), ((V)(66D)), ((V)(0D))), Call(p_1367, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(14D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1324[53]);
return D_1228;
return default;
}, 1, "", true), ref _ic74[54]);
SetC(N_54, "eggSwing", Fn((V _arrowThis1487, int _argc1480, V S_1486, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
IC[] _ic1500 = _ic;
V HK_1488 = default;
double TOPY_1489 = 0;
V RAT_1490 = default;
V D_1491 = default;
HK_1488 = Arr(((V)(0D)), ((V)(104D)), ((V)((-6D))));
TOPY_1489 = 78D;
RAT_1490 = ((V)("#b8864e"));
D_1491 = Lit(ref _sh[69], _ln[69], ((V)(80D)), ((V)(70D)), Arr(Lit(ref _sh[68], _ln[68], ((V)(0D)), ((V)(6D)), ((V)(32D)))));
SetC(D_1491, "build", FnTup((V _arrowThis1499, int _argc1492, V P_1498, V _a1495, V _a1496, V _a1497, V[] _rest1493) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-6D))), ((V)(19D)), ((V)(2D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(28D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.4)), ((V)(0D)), ((V)(0.97))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.88))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((-6D))), ((V)(3.4)), ((V)(1.6)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[71], _ln[71], ((V)(12D))))));
}, 1, "", true), ref _ic1500[55]);
SetC(D_1491, "layers", Arr(Lit(ref _sh[74], _ln[74], FnTup((V _arrowThis1508, int _argc1501, V P_1507, V _a1504, V _a1505, V _a1506, V[] _rest1502) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(23D)), ((V)(56D)), RAT_1490, Call(fb_59, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(30D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(26D)), ((V)(0D)), ((V)(1D))), Arr(((V)(40D)), ((V)(0D)), ((V)(0.92))), Arr(((V)(50D)), ((V)(0D)), ((V)(0.66))), Arr(((V)(56D)), ((V)(0D)), ((V)(0.22))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(TOPY_1489)), ((V)(0D)), ((V)(2.6)), ((V)(2D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(10D))))));
}, 1, "build", true), Fn((V _arrowThis1517, int _argc1509, V p_1515, V s_1516, V _a1513, V _a1514, V[] _rest1510) => {
MC[] _mc1537 = _mc;
V k_1518 = default;
V hk_1519 = default;
double TM_1520 = 0;
V mouth_1521 = default;
V inner_1522 = default;
V cush_1523 = default;
V chain_1524 = default;
k_1518 = Call(kOf_60, V.Undef, p_1515);
hk_1519 = CallSpread1(p_1515, V.Undef, HK_1488);
TM_1520 = (PI_55 / 6D);
mouth_1521 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_19, V.Undef, ((V)(33D)), Fn((V _arrowThis1532, int _argc1525, V i_1531, V _a1528, V _a1529, V _a1530, V[] _rest1526) => {
double a_1533 = 0;
double u_1534 = 0;
double y_1535 = 0;
double R_1536 = 0;
a_1533 = (((ToNum(i_1531) / 32D) * 2D) * PI_55);
u_1534 = (13D * FdLibm.Sin(a_1533));
y_1535 = (48D + (17D * FdLibm.Cos(a_1533)));
R_1536 = 21.4;
return Call(P2_22, V.Undef, Call(p_1515, V.Undef, ((V)((R_1536 * FdLibm.Sin((TM_1520 + (u_1534 / R_1536)))))), ((V)(y_1535)), ((V)((R_1536 * FdLibm.Cos((TM_1520 + (u_1534 / R_1536))))))));
return default;
}, 1, "", true)), "join", ref _mc1537[84], ((V)("L")))).S("Z").End()));
inner_1522 = ((V)(string.Concat("<path d=\"", ToStr(mouth_1521), "\" fill=\"#5a3a1e\"/><path d=\"", ToStr(mouth_1521), "\" fill=\"url(#e8in)\"/>")));
cush_1523 = Call(Fn((V _arrowThis1544, int _argc1538, V _a1540, V _a1541, V _a1542, V _a1543, V[] _rest1539) => {
Tup q_1545 = default;
Tup q2_1546 = default;
q_1545 = CallT(p_1515, V.Undef, ((V)(9D)), ((V)(34D)), ((V)(15.6)));
q2_1546 = CallT(p_1515, V.Undef, ((V)(4D)), ((V)(48D)), ((V)(4D)));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, q2_1546.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, q2_1546.Get(1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((10D * ToNum(k_1518)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((12D * ToNum(k_1518)))))), "\" fill=\"#f2ece0\" stroke=\"#c8bca4\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1518)))))), "\"/><ellipse cx=\"", ToStr(Call(f1_18, V.Undef, q_1545.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, q_1545.Get(1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((13D * ToNum(k_1518)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((5D * ToNum(k_1518)))))), "\" fill=\"#f6f1e6\" stroke=\"#c8bca4\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1518)))))), "\"/><ellipse cx=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(q_1545.Get(0)) - (3D * ToNum(k_1518))))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(q_1545.Get(1)) - (1.4 * ToNum(k_1518))))))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((5D * ToNum(k_1518)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.4 * ToNum(k_1518)))))), "\" fill=\"#ffffff\" opacity=\"0.6\"/>")));
return default;
}, 0, "", true), V.Undef);
chain_1524 = InvokeC(Call(rep_19, V.Undef, ((V)(9D)), Fn((V _arrowThis1554, int _argc1547, V i_1553, V _a1550, V _a1551, V _a1552, V[] _rest1548) => {
V a_1555 = default;
V q_1556 = default;
a_1555 = Arr(GetI(HK_1488, 0), ((V)((ToNum(GetI(HK_1488, 1)) - ((ToNum(i_1553) * ((ToNum(GetI(HK_1488, 1)) - TOPY_1489) - 2D)) / 8D)))), Add(GetI(HK_1488, 2), ((V)(((ToNum(i_1553) / 8D) * 6D)))));
q_1556 = CallSpread1(p_1515, V.Undef, a_1555);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, GetI(q_1556, 0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, GetI(q_1556, 1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)(((NumTruthy((ToNum(i_1553) % 2D)) ? 0.6 : 1.1) * ToNum(k_1518)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.5 * ToNum(k_1518)))))), "\" fill=\"none\" stroke=\"#c9d0d6\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_1518)))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1537[85], ((V)("")));
return ((V)(string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)(string.Concat("-2.6 ", ToStr(Call(P2_22, V.Undef, hk_1519))))), ((V)(string.Concat("2.6 ", ToStr(Call(P2_22, V.Undef, hk_1519))))), ((V)(string.Concat("-2.6 ", ToStr(Call(P2_22, V.Undef, hk_1519)))))), ((V)(4.6)))), ToStr(chain_1524), "<g>", ToStr(Call(tex_33, V.Undef, s_1516, Arr(Arr(((V)("q8wv")), ((V)(0.95)))))), "</g>", ToStr(inner_1522), "<clipPath id=\"e8m\"><path d=\"", ToStr(mouth_1521), "\"/></clipPath><g clip-path=\"url(#e8m)\">", ToStr(cush_1523), "</g><path d=\"", ToStr(mouth_1521), "\" fill=\"none\" stroke=\"#8a5a2a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.4 * ToNum(k_1518)))))), "\"/></g>")));
return default;
}, 2, "wrap", true))), ref _ic1500[56]);
SetC(D_1491, "fx", Fn((V _arrowThis1564, int _argc1557, V c_1563, V _a1560, V _a1561, V _a1562, V[] _rest1558) => {
MC[] _mc1578 = _mc;
IC[] _ic1569 = _ic;
V p_1565 = default;
V k_1566 = default;
V st0_1567 = default;
V stand_1568 = default;
p_1565 = GetC(c_1563, "p", ref _ic1569[57]);
k_1566 = GetC(c_1563, "k", ref _ic1569[58]);
st0_1567 = Arr(Call(p_1565, V.Undef, ((V)(0D)), ((V)(4D)), ((V)((-26D)))), Call(p_1565, V.Undef, ((V)(0D)), ((V)(60D)), ((V)((-34D)))), Call(p_1565, V.Undef, ((V)(0D)), ((V)(100D)), ((V)((-26D)))), CallSpread1(p_1565, V.Undef, HK_1488));
stand_1568 = Call(tube_45, V.Undef, InvokeC(InvokeC(Arr(Call(p_1565, V.Undef, ((V)(0D)), ((V)(3D)), ((V)((-6D)))), Call(p_1565, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)((-28D))))), "concat", ref _mc1578[87], InvokeC(Call(curve_46, V.Undef, Arr(((V)(0D)), ((V)(2.6)), ((V)((-28D)))), Arr(((V)(0D)), ((V)(70D)), ((V)((-40D)))), Arr(((V)(0D)), ((V)(104D)), ((V)((-22D)))), ((V)(10D))), "map", ref _mc1578[86], Fn((V _arrowThis1577, int _argc1570, V q_1576, V _a1573, V _a1574, V _a1575, V[] _rest1571) => {
return CallSpread1(p_1565, V.Undef, q_1576);
}, 1, "", true))), "concat", ref _mc1578[88], Arr(Call(p_1565, V.Undef, ((V)(0D)), ((V)(106D)), ((V)((-12D)))), CallSpread1(p_1565, V.Undef, HK_1488))), ((V)(2.4)), k_1566, ((V)("#2a2b30")), ((V)("#8a8f98")));
_ = st0_1567;
return Lit(ref _sh[75], _ln[75], Add(LEAF_64, Call(L_38, V.Undef, ((V)("e8in")), Arr(Arr(((V)(0D)), ((V)("#2a1a0c")), ((V)(0.85))), Arr(((V)(1D)), ((V)("#7a5430")), ((V)(0.3)))))), stand_1568, ((V)("")), Call(bbOf_28, V.Undef, Arr(Call(p_1565, V.Undef, ((V)((-28D))), ((V)(0D)), ((V)((-40D)))), Call(p_1565, V.Undef, ((V)(28D)), ((V)(0D)), ((V)(22D))), Call(p_1565, V.Undef, ((V)(0D)), ((V)(112D)), ((V)((-24D)))), Call(p_1565, V.Undef, ((V)((-28D))), ((V)(0D)), ((V)(22D))), Call(p_1565, V.Undef, ((V)(28D)), ((V)(0D)), ((V)((-40D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1500[59]);
return D_1491;
return default;
}, 1, "", true), ref _ic74[60]);
SetC(N_54, "porchSwing", Fn((V _arrowThis1586, int _argc1579, V S_1585, V _a1582, V _a1583, V _a1584, V[] _rest1580) => {
IC[] _ic1615 = _ic;
V CED_1587 = default;
V CED2_1588 = default;
double BX_1589 = 0;
double BZ_1590 = 0;
double BY_1591 = 0;
double BEAM_1592 = 0;
V D_1593 = default;
V corners_1594 = default;
V cush_1595 = default;
CED_1587 = ((V)("#b9733e"));
CED2_1588 = ((V)("#cf8f55"));
BX_1589 = 40D;
BZ_1590 = 18D;
BY_1591 = 22D;
BEAM_1592 = 92D;
D_1593 = Lit(ref _sh[78], _ln[78], ((V)(130D)), ((V)(70D)), Arr(Lit(ref _sh[76], _ln[76], ((V)((-14D))), ((V)(2D)), ((V)((BY_1591 + 9D)))), Lit(ref _sh[77], _ln[77], ((V)(14D)), ((V)(2D)), ((V)((BY_1591 + 9D))))));
SetC(D_1593, "build", Fn((V _arrowThis1603, int _argc1596, V P_1602, V _a1599, V _a1600, V _a1601, V[] _rest1597) => {
MC[] _mc1614 = _mc;
V o_1604 = default;
o_1604 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1614[90], Fn((V _arrowThis1612, int _argc1605, V s_1611, V _a1608, V _a1609, V _a1610, V[] _rest1606) => {
MC[] _mc1613 = _mc;
InvokeC(o_1604, "push", ref _mc1613[89], Call(box_12, V.Undef, ((V)((ToNum(s_1611) * 54D))), ((V)(0D)), ((V)((-24D))), ((V)(5D)), ((V)(BEAM_1592)), ((V)(5D)), CED_1587, Call(wd_30, V.Undef, Lit(ref _sh[79], _ln[79], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((ToNum(s_1611) * 54D))), ((V)(0D)), ((V)(24D)), ((V)(5D)), ((V)(BEAM_1592)), ((V)(5D)), CED_1587, Call(wd_30, V.Undef, Lit(ref _sh[80], _ln[80], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((ToNum(s_1611) * 54D))), ((V)(0D)), ((V)(0D)), ((V)(5D)), ((V)(6D)), ((V)(58D)), CED2_1588, Call(wd_30, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((ToNum(s_1611) * 54D))), ((V)((BEAM_1592 - 8D))), ((V)(0D)), ((V)(5D)), ((V)(6D)), ((V)(54D)), CED2_1588, Call(wd_30, V.Undef, Lit(ref _sh[82], _ln[82], ((V)(0.8))))));
return default;
}, 1, "", true));
PushC(o_1604, ref _mc1614[91], Call(box_12, V.Undef, ((V)(0D)), ((V)(BEAM_1592)), ((V)(0D)), ((V)(118D)), ((V)(6D)), ((V)(7D)), CED2_1588, Call(wd_30, V.Undef, Lit(ref _sh[83], _ln[83], ((V)(0.8))))));
return o_1604;
return default;
}, 1, "", true), ref _ic1615[61]);
corners_1594 = Arr(Arr(((V)(((-BX_1589) + 2D))), ((V)(((-BZ_1590) + 2D)))), Arr(((V)((BX_1589 - 2D))), ((V)(((-BZ_1590) + 2D)))), Arr(((V)(((-BX_1589) + 2D))), ((V)((BZ_1590 - 2D)))), Arr(((V)((BX_1589 - 2D))), ((V)((BZ_1590 - 2D)))));
SetC(D_1593, "layers", Arr(Lit(ref _sh[91], _ln[91], Fn((V _arrowThis1623, int _argc1616, V P_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
MC[] _mc1625 = _mc;
V o_1624 = default;
o_1624 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(BY_1591)), ((V)(0D)), ((V)((2D * BX_1589))), ((V)(4D)), ((V)((2D * BZ_1590))), CED_1587, Call(wd_30, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(0.8))))), Call(cush_1595, V.Undef, ((V)(0D)), ((V)((BY_1591 + 4D))), ((V)(1.5)), ((V)(((2D * BX_1589) - 6D))), ((V)(6D)), ((V)(((2D * BZ_1590) - 7D))), ((V)("#f2ece0"))), Call(box_12, V.Undef, ((V)(0D)), ((V)((BY_1591 + 4D))), ((V)(((-BZ_1590) + 1.6))), ((V)(((2D * BX_1589) - 6.2))), ((V)(18D)), ((V)(3D)), CED2_1588, Call(wd_30, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(((-BX_1589) + 1.6))), ((V)((BY_1591 + 4D))), ((V)(1.5)), ((V)(3D)), ((V)(10D)), ((V)(((2D * BZ_1590) - 3D))), CED2_1588, Call(wd_30, V.Undef, Lit(ref _sh[86], _ln[86], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((BX_1589 - 1.6))), ((V)((BY_1591 + 4D))), ((V)(1.5)), ((V)(3D)), ((V)(10D)), ((V)(((2D * BZ_1590) - 3D))), CED2_1588, Call(wd_30, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(0.8))))));
InvokeC(o_1624, "push", ref _mc1625[92], Call(ball_14, V.Undef, ((V)((-26D))), ((V)((BY_1591 + 10D))), ((V)(((-BZ_1590) + 6D))), ((V)(6D)), ((V)("#7aa8c8")), Call(fb_59, V.Undef, Lit(ref _sh[88], _ln[88], ((V)(1.2)), ((V)(1D)), ((V)(0.5)), ((V)(4D)), ((V)(12D))))), Call(ball_14, V.Undef, ((V)(24D)), ((V)((BY_1591 + 10D))), ((V)(((-BZ_1590) + 6D))), ((V)(6D)), ((V)("#e8b45a")), Call(fb_59, V.Undef, Lit(ref _sh[89], _ln[89], ((V)(1.2)), ((V)(1D)), ((V)(0.5)), ((V)(4D)), ((V)(12D))))), Call(ball_14, V.Undef, ((V)((-2D))), ((V)((BY_1591 + 10D))), ((V)(((-BZ_1590) + 7D))), ((V)(5D)), ((V)("#f4efe6")), Call(fb_59, V.Undef, Lit(ref _sh[90], _ln[90], ((V)(1.3)), ((V)(0.9)), ((V)(0.5)), ((V)(4D)), ((V)(12D))))));
return o_1624;
return default;
}, 1, "build", true), Fn((V _arrowThis1634, int _argc1626, V p_1632, V s_1633, V _a1630, V _a1631, V[] _rest1627) => {
MC[] _mc1654 = _mc;
V k_1635 = default;
JsStrBuf rb_1636 = null;
JsStrBuf rf_1637 = null;
V pv_1638 = default;
k_1635 = Call(kOf_60, V.Undef, p_1632);
rb_1636 = new JsStrBuf("");
rf_1637 = new JsStrBuf("");
InvokeC(corners_1594, "forEach", ref _mc1654[93], Fn((V _arrowThis1650, int _argc1639, V _a1641, V _a1642, V _a1643, V _a1644, V[] _rest1640) => {
V top_1651 = default;
V bot_1652 = default;
V t_1653 = default;
V x_1647 = default;
V z_1649 = default;
{ V _t1645 = ListOf(_a1641);
{ V _t1646 = GetIdx(_t1645, 0D);
x_1647 = _t1646; }
{ V _t1648 = GetIdx(_t1645, 1D);
z_1649 = _t1648; }
}
top_1651 = Arr(((V)((ToNum(x_1647) * 1.05))), ((V)(BEAM_1592)), ((V)(0D)));
bot_1652 = Arr(x_1647, ((V)((BY_1591 + 2D))), z_1649);
t_1653 = ((V)(JsStrBuf.Begin().V(Call(tube_45, V.Undef, Arr(CallSpread1(p_1632, V.Undef, top_1651), CallSpread1(p_1632, V.Undef, bot_1652)), ((V)(0.9)), k_1635, ((V)("#e8dcc0")), ((V)("#ffffff")), ((V)("#8a7a5a")))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, GetI(CallSpread1(p_1632, V.Undef, bot_1652), 0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, GetI(CallSpread1(p_1632, V.Undef, bot_1652), 1))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.3 * ToNum(k_1635)))))), "\" fill=\"none\" stroke=\"#c9d0d6\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_1635)))))), "\"/>")).End()));
if (LtN(z_1649, 0D)) {
rb_1636.V(t_1653);
} else {
rf_1637.V(t_1653);
}
return default;
}, 1, "", true));
pv_1638 = Call(p_1632, V.Undef, ((V)(0D)), ((V)(BEAM_1592)), ((V)(0D)));
return ((V)(string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)(string.Concat("-1.6 ", ToStr(Call(P2_22, V.Undef, pv_1638))))), ((V)(string.Concat("1.6 ", ToStr(Call(P2_22, V.Undef, pv_1638))))), ((V)(string.Concat("-1.6 ", ToStr(Call(P2_22, V.Undef, pv_1638)))))), ((V)(3.8)))), rb_1636.Str, ToStr(s_1633), rf_1637.Str, "</g>")));
return default;
}, 2, "wrap", true))), ref _ic1615[62]);
cush_1595 = Fn((V _arrowThis1668, int _argc1655, V x_1661, V y_1662, V z_1663, V w_1664, V[] _rest1656) => {
V h_1665 = default;
V d_1666 = default;
V c_1667 = default;
h_1665 = (_argc1655 > 4 ? _rest1656[0] : V.Undef);
d_1666 = (_argc1655 > 5 ? _rest1656[1] : V.Undef);
c_1667 = (_argc1655 > 6 ? _rest1656[2] : V.Undef);
return Invoke(K_10, "cush", x_1661, y_1662, z_1663, w_1664, h_1665, d_1666, c_1667, Call(fb_59, V.Undef, NewObj(0).V));
}, 7, "", true);
SetC(D_1593, "fx", Fn((V _arrowThis1676, int _argc1669, V c_1675, V _a1672, V _a1673, V _a1674, V[] _rest1670) => {
MC[] _mc1677 = _mc;
return Lit(ref _sh[92], _ln[92], ((V)("")), ((V)("")), Call(bbOf_28, V.Undef, Arr(InvokeC(c_1675, "p", ref _mc1677[94], ((V)((-60D))), ((V)(0D)), ((V)((-30D)))), InvokeC(c_1675, "p", ref _mc1677[95], ((V)(60D)), ((V)(0D)), ((V)(30D))), InvokeC(c_1675, "p", ref _mc1677[96], ((V)((-60D))), ((V)((BEAM_1592 + 8D))), ((V)((-30D)))), InvokeC(c_1675, "p", ref _mc1677[97], ((V)(60D)), ((V)((BEAM_1592 + 8D))), ((V)(30D))), InvokeC(c_1675, "p", ref _mc1677[98], ((V)((-60D))), ((V)(0D)), ((V)(30D))), InvokeC(c_1675, "p", ref _mc1677[99], ((V)(60D)), ((V)(0D)), ((V)((-30D))))), ((V)(3D))));
}, 1, "", true), ref _ic1615[63]);
return D_1593;
return default;
}, 1, "", true), ref _ic74[64]);
SetC(N_54, "blockBench", Fn((V _arrowThis1685, int _argc1678, V S_1684, V _a1681, V _a1682, V _a1683, V[] _rest1679) => {
IC[] _ic1735 = _ic;
V CB_1686 = default;
V PL_1687 = default;
V D_1688 = default;
CB_1686 = ((V)("#a9a8a2"));
PL_1687 = ((V)("#d8b98a"));
D_1688 = Lit(ref _sh[95], _ln[95], ((V)(110D)), ((V)(40D)), Arr(Lit(ref _sh[93], _ln[93], ((V)((-16D))), ((V)(2D)), ((V)(17D))), Lit(ref _sh[94], _ln[94], ((V)(16D)), ((V)(2D)), ((V)(17D)))));
SetC(D_1688, "build", Fn((V _arrowThis1696, int _argc1689, V P_1695, V _a1692, V _a1693, V _a1694, V[] _rest1690) => {
MC[] _mc1707 = _mc;
V o_1697 = default;
o_1697 = Arr();
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _mc1707[101], Fn((V _arrowThis1705, int _argc1698, V x_1704, V _a1701, V _a1702, V _a1703, V[] _rest1699) => {
MC[] _mc1706 = _mc;
return InvokeC(o_1697, "push", ref _mc1706[100], Call(box_12, V.Undef, x_1704, ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(7.6)), ((V)(15D)), CB_1686, Call(pt_32, V.Undef, Lit(ref _sh[96], _ln[96], ((V)(0.5))))), Call(box_12, V.Undef, x_1704, ((V)(7.6)), ((V)(0D)), ((V)(16D)), ((V)(7.6)), ((V)(15D)), CB_1686, Call(pt_32, V.Undef, Lit(ref _sh[97], _ln[97], ((V)(0.5))))));
}, 1, "", true));
InvokeC(Arr(((V)((-5D))), ((V)(0.2)), ((V)(5.4))), "forEach", ref _mc1707[103], Fn((V _arrowThis1715, int _argc1708, V z_1714, V _a1711, V _a1712, V _a1713, V[] _rest1709) => {
MC[] _mc1716 = _mc;
return PushC(o_1697, ref _mc1716[102], Call(box_12, V.Undef, ((V)(0D)), ((V)(15.2)), z_1714, ((V)(96D)), ((V)(1.8)), ((V)(4.8)), PL_1687, Call(wd_30, V.Undef, Lit(ref _sh[98], _ln[98], ((V)(0.4))))));
}, 1, "", true));
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _mc1707[105], Fn((V _arrowThis1724, int _argc1717, V x_1723, V _a1720, V _a1721, V _a1722, V[] _rest1718) => {
MC[] _mc1725 = _mc;
return InvokeC(o_1697, "push", ref _mc1725[104], Call(box_12, V.Undef, ((V)((ToNum(x_1723) - 4D))), ((V)(17D)), ((V)((-5.4))), ((V)(3.6)), ((V)(24.2)), ((V)(1.8)), PL_1687, Call(wd_30, V.Undef, Lit(ref _sh[99], _ln[99], ((V)(0.3))))), Call(box_12, V.Undef, Add(x_1723, ((V)(4D))), ((V)(17D)), ((V)((-5.4))), ((V)(3.6)), ((V)(24.2)), ((V)(1.8)), PL_1687, Call(wd_30, V.Undef, Lit(ref _sh[100], _ln[100], ((V)(0.3))))));
}, 1, "", true));
InvokeC(Arr(((V)(28D)), ((V)(36D))), "forEach", ref _mc1707[107], Fn((V _arrowThis1733, int _argc1726, V y_1732, V _a1729, V _a1730, V _a1731, V[] _rest1727) => {
MC[] _mc1734 = _mc;
return PushC(o_1697, ref _mc1734[106], Call(box_12, V.Undef, ((V)(0D)), y_1732, ((V)((-3.6))), ((V)(96D)), ((V)(4.8)), ((V)(1.8)), PL_1687, Call(wd_30, V.Undef, Lit(ref _sh[101], _ln[101], ((V)(0.4))))));
}, 1, "", true));
return o_1697;
return default;
}, 1, "", true), ref _ic1735[65]);
SetC(D_1688, "fx", Fn((V _arrowThis1743, int _argc1736, V c_1742, V _a1739, V _a1740, V _a1741, V[] _rest1737) => {
MC[] _mc1764 = _mc;
IC[] _ic1746 = _ic;
V p_1744 = default;
JsStrBuf f_1745 = null;
p_1744 = GetC(c_1742, "p", ref _ic1746[66]);
f_1745 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _mc1764[109], Fn((V _arrowThis1754, int _argc1747, V x_1753, V _a1750, V _a1751, V _a1752, V[] _rest1748) => {
MC[] _mc1763 = _mc;
return InvokeC(Arr(((V)(0D)), ((V)(7.6))), "forEach", ref _mc1763[108], Fn((V _arrowThis1762, int _argc1755, V y_1761, V _a1758, V _a1759, V _a1760, V[] _rest1756) => {
return ((V)(f_1745.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_1744, ((V)(7.55)), Add(y_1761, ((V)(7.6))), ((V)((ToNum(x_1753) - 8D))))), "\"><rect x=\"2\" y=\"1.4\" width=\"5\" height=\"4.8\" rx=\"0.6\" fill=\"#6a6964\"/><rect x=\"9\" y=\"1.4\" width=\"5\" height=\"4.8\" rx=\"0.6\" fill=\"#6a6964\"/><rect x=\"2\" y=\"1.4\" width=\"5\" height=\"1\" fill=\"#4a4946\"/><rect x=\"9\" y=\"1.4\" width=\"5\" height=\"1\" fill=\"#4a4946\"/></g>")).Str));
}, 1, "", true));
}, 1, "", true));
f_1745.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1744, ((V)(17.05)))), "\">", ToStr(InvokeC(InvokeC(Arr(((V)((-5D))), ((V)(0.2)), ((V)(5.4))), "map", ref _mc1764[110], Fn((V _arrowThis1772, int _argc1765, V z_1771, V _a1768, V _a1769, V _a1770, V[] _rest1766) => {
return ((V)(string.Concat("<path d=\"M-46 ", ToStr(z_1771), "H46\" stroke=\"#a8875a\" stroke-width=\"0.3\"/><circle cx=\"-44\" cy=\"", ToStr(z_1771), "\" r=\"0.5\" fill=\"#6a6a6a\"/><circle cx=\"44\" cy=\"", ToStr(z_1771), "\" r=\"0.5\" fill=\"#6a6a6a\"/>")));
}, 1, "", true)), "join", ref _mc1764[111], ((V)("")))), "</g>"));
return Lit(ref _sh[102], _ln[102], ((V)("")), ((V)(f_1745.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1744, V.Undef, ((V)((-50D))), ((V)(0D)), ((V)((-10D)))), Call(p_1744, V.Undef, ((V)(50D)), ((V)(0D)), ((V)(10D))), Call(p_1744, V.Undef, ((V)((-50D))), ((V)(42D)), ((V)((-6D)))), Call(p_1744, V.Undef, ((V)(50D)), ((V)(42D)), ((V)((-6D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1735[67]);
return D_1688;
return default;
}, 1, "", true), ref _ic74[68]);
SetC(N_54, "parkBench", Fn((V _arrowThis1780, int _argc1773, V S_1779, V _a1776, V _a1777, V _a1778, V[] _rest1774) => {
IC[] _ic1813 = _ic;
V IR_1781 = default;
V OAK_1782 = default;
V D_1783 = default;
IR_1781 = ((V)("#1f2124"));
OAK_1782 = ((V)("#c08a52"));
D_1783 = Lit(ref _sh[105], _ln[105], ((V)(110D)), ((V)(44D)), Arr(Lit(ref _sh[103], _ln[103], ((V)((-18D))), ((V)(2D)), ((V)(17D))), Lit(ref _sh[104], _ln[104], ((V)(18D)), ((V)(2D)), ((V)(17D)))));
SetC(D_1783, "build", Fn((V _arrowThis1791, int _argc1784, V P_1790, V _a1787, V _a1788, V _a1789, V[] _rest1785) => {
V o_1792 = default;
o_1792 = Arr();
Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis1800, int _argc1793, V i_1799, V _a1796, V _a1797, V _a1798, V[] _rest1794) => {
MC[] _mc1801 = _mc;
return PushC(o_1792, ref _mc1801[112], Call(box_12, V.Undef, ((V)(0D)), ((V)(15.4)), ((V)(((-7D) + (ToNum(i_1799) * 4.2)))), ((V)(88D)), ((V)(1.8)), ((V)(3.4)), OAK_1782, Call(wd_30, V.Undef, Lit(ref _sh[106], _ln[106], ((V)(0.5))))));
}, 1, "", true));
Call(rep_19, V.Undef, ((V)(4D)), Fn((V _arrowThis1809, int _argc1802, V i_1808, V _a1805, V _a1806, V _a1807, V[] _rest1803) => {
MC[] _mc1812 = _mc;
double y_1810 = 0;
double z_1811 = 0;
y_1810 = (21D + (ToNum(i_1808) * 5.6));
z_1811 = ((-9.8) - (ToNum(i_1808) * 0.8));
PushC(o_1792, ref _mc1812[113], Call(box_12, V.Undef, ((V)(0D)), ((V)(y_1810)), ((V)(z_1811)), ((V)(88D)), ((V)(4.2)), ((V)(1.6)), OAK_1782, Call(wd_30, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(0.4))))));
return default;
}, 1, "", true));
return o_1792;
return default;
}, 1, "", true), ref _ic1813[69]);
SetC(D_1783, "fx", Fn((V _arrowThis1821, int _argc1814, V c_1820, V _a1817, V _a1818, V _a1819, V[] _rest1815) => {
MC[] _mc1877 = _mc;
IC[] _ic1826 = _ic;
V p_1822 = default;
V k_1823 = default;
JsStrBuf f_1824 = null;
JsStrBuf bk_1825 = null;
p_1822 = GetC(c_1820, "p", ref _ic1826[70]);
k_1823 = GetC(c_1820, "k", ref _ic1826[71]);
f_1824 = new JsStrBuf("");
bk_1825 = new JsStrBuf("");
InvokeC(Arr(((V)((-43D))), ((V)(43D))), "forEach", ref _mc1877[116], Fn((V _arrowThis1834, int _argc1827, V x_1833, V _a1830, V _a1831, V _a1832, V[] _rest1828) => {
MC[] _mc1858 = _mc;
V P3_1835 = default;
V s2_1836 = default;
P3_1835 = Fn((V _arrowThis1844, int _argc1837, V a_1843, V _a1840, V _a1841, V _a1842, V[] _rest1838) => {
MC[] _mc1857 = _mc;
return InvokeC(a_1843, "map", ref _mc1857[114], Fn((V _arrowThis1856, int _argc1845, V _a1847, V _a1848, V _a1849, V _a1850, V[] _rest1846) => {
V z_1853 = default;
V y_1855 = default;
{ V _t1851 = ListOf(_a1847);
{ V _t1852 = GetIdx(_t1851, 0D);
z_1853 = _t1852; }
{ V _t1854 = GetIdx(_t1851, 1D);
y_1855 = _t1854; }
}
return Call(p_1822, V.Undef, x_1833, y_1855, z_1853);
}, 1, "", true));
}, 1, "", true);
s2_1836 = Add(Add(Add(Call(tube_45, V.Undef, Call(P3_1835, V.Undef, Arr(Arr(((V)(11D)), ((V)(0D))), Arr(((V)(9D)), ((V)(15D))), Arr(((V)(10.6)), ((V)(23.6))))), ((V)(1.8)), k_1823, IR_1781, ((V)("#6a6e76"))), Call(tube_45, V.Undef, Call(P3_1835, V.Undef, Arr(Arr(((V)((-12D))), ((V)(0D))), InvokeC(Arr(((V)((-9D))), ((V)(15D))), "concat", ref _mc1858[115]), Arr(((V)((-10.4))), ((V)(22D))), Arr(((V)((-12.6))), ((V)(33D))), Arr(((V)((-14.6))), ((V)(44D))))), ((V)(1.8)), k_1823, IR_1781, ((V)("#6a6e76")))), Call(tube_45, V.Undef, Call(P3_1835, V.Undef, Arr(Arr(((V)((-10D))), ((V)(15D))), Arr(((V)(9.4)), ((V)(15D))))), ((V)(1.5)), k_1823, IR_1781, ((V)("#6a6e76")))), Call(tube_45, V.Undef, Call(P3_1835, V.Undef, Arr(Arr(((V)((-10.6))), ((V)(24D))), Arr(((V)(12D)), ((V)(24D))), Arr(((V)(13.4)), ((V)(22.4))))), ((V)(1.7)), k_1823, IR_1781, ((V)("#6a6e76"))));
s2_1836 = ((V)(JsStrBuf.Begin().V(s2_1836).V(Add(Call(tube_45, V.Undef, Call(P3_1835, V.Undef, Call(rep_19, V.Undef, ((V)(9D)), FnTup((V _arrowThis1866, int _argc1859, V i_1865, V _a1862, V _a1863, V _a1864, V[] _rest1860) => {
double a_1867 = 0;
a_1867 = (((ToNum(i_1865) / 8D) * 2D) * PI_55);
return new Tup(((V)(((-1D) + (FdLibm.Cos(a_1867) * 3.2)))), ((V)((7.4 + (FdLibm.Sin(a_1867) * 3.2)))));
return default;
}, 1, "", true))), ((V)(0.6)), k_1823, IR_1781, ((V)("#6a6e76"))), Call(tube_45, V.Undef, Call(P3_1835, V.Undef, Call(rep_19, V.Undef, ((V)(7D)), FnTup((V _arrowThis1875, int _argc1868, V i_1874, V _a1871, V _a1872, V _a1873, V[] _rest1869) => {
double a_1876 = 0;
a_1876 = (PI_55 + (((ToNum(i_1874) / 6D) * PI_55) * 1.4));
return new Tup(((V)(((-11.6) + (FdLibm.Cos(a_1876) * 1.6)))), ((V)((36D + (FdLibm.Sin(a_1876) * 1.6)))));
return default;
}, 1, "", true))), ((V)(0.5)), k_1823, IR_1781, ((V)("#6a6e76"))))).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, CallT(p_1822, V.Undef, x_1833, ((V)(0D)), ((V)(11D))).Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, CallT(p_1822, V.Undef, x_1833, ((V)(0D)), ((V)(11D))).Get(1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((2D * ToNum(k_1823)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.9 * ToNum(k_1823)))))), "\" fill=\"#141416\"/>")).End()));
if (LtN(x_1833, 0D)) {
bk_1825.V(s2_1836);
} else {
f_1824.V(s2_1836);
}
return default;
}, 1, "", true));
return Lit(ref _sh[108], _ln[108], ((V)("")), ((V)(bk_1825.Str)), ((V)(f_1824.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1822, V.Undef, ((V)((-48D))), ((V)(0D)), ((V)((-16D)))), Call(p_1822, V.Undef, ((V)(48D)), ((V)(0D)), ((V)(16D))), Call(p_1822, V.Undef, ((V)((-48D))), ((V)(46D)), ((V)((-16D)))), Call(p_1822, V.Undef, ((V)(48D)), ((V)(46D)), ((V)((-16D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1813[72]);
return D_1783;
return default;
}, 1, "", true), ref _ic74[73]);
SetC(N_54, "lawnChairs", Fn((V _arrowThis1885, int _argc1878, V S_1884, V _a1881, V _a1882, V _a1883, V[] _rest1879) => {
IC[] _ic1934 = _ic;
V RS_1886 = default;
V D_1887 = default;
V chair_1888 = default;
RS_1886 = ((V)("#f2efe8"));
D_1887 = Lit(ref _sh[111], _ln[111], ((V)(110D)), ((V)(50D)), Arr(Lit(ref _sh[109], _ln[109], ((V)((-24D))), ((V)(2D)), ((V)(15D))), Lit(ref _sh[110], _ln[110], ((V)(24D)), ((V)(2D)), ((V)(15D)))));
chair_1888 = Fn((V _arrowThis1897, int _argc1889, V o_1895, V cx_1896, V _a1893, V _a1894, V[] _rest1890) => {
MC[] _mc1911 = _mc;
InvokeC(Arr(Arr(((V)((-9D))), ((V)(8D))), Arr(((V)(9D)), ((V)(8D)))), "forEach", ref _mc1911[118], Fn((V _arrowThis1909, int _argc1898, V _a1900, V _a1901, V _a1902, V _a1903, V[] _rest1899) => {
MC[] _mc1910 = _mc;
V x_1906 = default;
V z_1908 = default;
{ V _t1904 = ListOf(_a1900);
{ V _t1905 = GetIdx(_t1904, 0D);
x_1906 = _t1905; }
{ V _t1907 = GetIdx(_t1904, 1D);
z_1908 = _t1907; }
}
return PushC(o_1895, ref _mc1910[117], Call(box_12, V.Undef, Add(cx_1896, x_1906), ((V)(0D)), z_1908, ((V)(2.6)), ((V)(14D)), ((V)(2.6)), RS_1886, Call(pt_32, V.Undef, Lit(ref _sh[112], _ln[112], ((V)(1D))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-9D))), ((V)((-8D)))), Arr(((V)(9D)), ((V)((-8D))))), "forEach", ref _mc1911[120], Fn((V _arrowThis1923, int _argc1912, V _a1914, V _a1915, V _a1916, V _a1917, V[] _rest1913) => {
MC[] _mc1924 = _mc;
V x_1920 = default;
V z_1922 = default;
{ V _t1918 = ListOf(_a1914);
{ V _t1919 = GetIdx(_t1918, 0D);
x_1920 = _t1919; }
{ V _t1921 = GetIdx(_t1918, 1D);
z_1922 = _t1921; }
}
return PushC(o_1895, ref _mc1924[119], Call(box_12, V.Undef, Add(cx_1896, x_1920), ((V)(0D)), z_1922, ((V)(2.6)), ((V)(14D)), ((V)(2.6)), RS_1886, Call(pt_32, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(1D))))));
}, 1, "", true));
Invoke(o_1895, "push", Invoke(K_10, "cush", cx_1896, ((V)(13D)), ((V)(0.6)), ((V)(22D)), ((V)(2.6)), ((V)(19D)), RS_1886, Call(pt_32, V.Undef, Lit(ref _sh[114], _ln[114], ((V)(3D))))), Call(prism_16, V.Undef, ((V)((ToNum(cx_1896) - 10.6))), Add(cx_1896, ((V)(10.6))), Arr(Arr(((V)((-9.6))), ((V)(15D))), Arr(((V)((-7.4))), ((V)(15D))), Arr(((V)((-10.4))), ((V)(38D))), Arr(((V)((-12.8))), ((V)(38D)))), RS_1886, Call(pt_32, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(3D))))), Call(box_12, V.Undef, ((V)((ToNum(cx_1896) - 11D))), ((V)(21D)), ((V)(0D)), ((V)(2.2)), ((V)(1.6)), ((V)(18D)), RS_1886, Call(pt_32, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(0.8))))), Call(box_12, V.Undef, Add(cx_1896, ((V)(11D))), ((V)(21D)), ((V)(0D)), ((V)(2.2)), ((V)(1.6)), ((V)(18D)), RS_1886, Call(pt_32, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((ToNum(cx_1896) - 11D))), ((V)(14D)), ((V)(8.4)), ((V)(2D)), ((V)(7D)), ((V)(2D)), RS_1886, Call(pt_32, V.Undef, Lit(ref _sh[118], _ln[118], ((V)(0.8))))), Call(box_12, V.Undef, Add(cx_1896, ((V)(11D))), ((V)(14D)), ((V)(8.4)), ((V)(2D)), ((V)(7D)), ((V)(2D)), RS_1886, Call(pt_32, V.Undef, Lit(ref _sh[119], _ln[119], ((V)(0.8))))));
return default;
}, 2, "", true);
SetC(D_1887, "build", Fn((V _arrowThis1932, int _argc1925, V P_1931, V _a1928, V _a1929, V _a1930, V[] _rest1926) => {
V o_1933 = default;
o_1933 = Arr();
Call(chair_1888, V.Undef, o_1933, ((V)((-24D))));
Call(chair_1888, V.Undef, o_1933, ((V)(24D)));
return o_1933;
return default;
}, 1, "", true), ref _ic1934[74]);
SetC(D_1887, "fx", Fn((V _arrowThis1942, int _argc1935, V c_1941, V _a1938, V _a1939, V _a1940, V[] _rest1936) => {
MC[] _mc1967 = _mc;
IC[] _ic1946 = _ic;
V p_1943 = default;
V k_1944 = default;
JsStrBuf f_1945 = null;
p_1943 = GetC(c_1941, "p", ref _ic1946[75]);
k_1944 = GetC(c_1941, "k", ref _ic1946[76]);
f_1945 = new JsStrBuf("");
InvokeC(Arr(((V)((-24D))), ((V)(24D))), "forEach", ref _mc1967[121], Fn((V _arrowThis1954, int _argc1947, V cx_1953, V _a1950, V _a1951, V _a1952, V[] _rest1948) => {
Call(rep_19, V.Undef, ((V)(4D)), Fn((V _arrowThis1962, int _argc1955, V i_1961, V _a1958, V _a1959, V _a1960, V[] _rest1956) => {
double y_1963 = 0;
double z_1964 = 0;
V a_1965 = default;
V b_1966 = default;
y_1963 = (22D + (ToNum(i_1961) * 3.6));
z_1964 = (((-9D) - ((y_1963 - 15D) * (2.6 / 23D))) - 0.4);
a_1965 = Call(p_1943, V.Undef, ((V)((ToNum(cx_1953) - 7D))), ((V)(y_1963)), ((V)((z_1964 + 0.1))));
b_1966 = Call(p_1943, V.Undef, Add(cx_1953, ((V)(7D))), ((V)(y_1963)), ((V)((z_1964 + 0.1))));
f_1945.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, a_1965)), "L", ToStr(Call(P2_22, V.Undef, b_1966)), "\" stroke=\"#b9b4aa\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.1 * ToNum(k_1944)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, a_1965)), "L", ToStr(Call(P2_22, V.Undef, b_1966)), "\" stroke=\"#d6d1c6\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.5 * ToNum(k_1944)))))), "\" stroke-linecap=\"round\" transform=\"translate(0 ", ToStr(Call(f1_18, V.Undef, ((V)((0.5 * ToNum(k_1944)))))), ")\"/>"));
return default;
}, 1, "", true));
f_1945.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1943, ((V)(15.7)), cx_1953, ((V)(0.6)))), "\"><path d=\"M-6 -4L-3 1L-5 5\" stroke=\"#c9c3b6\" stroke-width=\"0.3\" fill=\"none\"/></g>"));
return default;
}, 1, "", true));
return Lit(ref _sh[120], _ln[120], ((V)("")), ((V)(f_1945.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1943, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)((-14D)))), Call(p_1943, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(14D))), Call(p_1943, V.Undef, ((V)((-40D))), ((V)(40D)), ((V)((-14D)))), Call(p_1943, V.Undef, ((V)(40D)), ((V)(40D)), ((V)((-14D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1934[77]);
return D_1887;
return default;
}, 1, "", true), ref _ic74[78]);
SetC(N_54, "umbrella8", Fn((V _arrowThis1975, int _argc1968, V S_1974, V _a1971, V _a1972, V _a1973, V[] _rest1969) => {
IC[] _ic1990 = _ic;
double R_1976 = 0;
double TOP_1977 = 0;
double RIM_1978 = 0;
V C1_1979 = default;
V C2_1980 = default;
V D_1981 = default;
R_1976 = 46D;
TOP_1977 = 84D;
RIM_1978 = 72D;
C1_1979 = ((V)("#2f86c8"));
C2_1980 = ((V)("#fbf7ee"));
D_1981 = Lit(ref _sh[121], _ln[121], ((V)(100D)), ((V)(100D)), ((V)(1D)));
SetC(D_1981, "build", FnTup((V _arrowThis1989, int _argc1982, V P_1988, V _a1985, V _a1986, V _a1987, V[] _rest1983) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(3.6)), ((V)("#2c2e33")), Call(mt_29, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(24D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.95))), Arr(((V)(3.6)), ((V)(0D)), ((V)(0.6))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3.6)), ((V)(0D)), ((V)(1.6)), ((V)((TOP_1977 - 3.6))), ((V)("#e8e4dc")), Call(mt_29, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(10D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(2.6)), ((V)(6D)), ((V)("#c9d0d6")), Call(mt_29, V.Undef, Lit(ref _sh[124], _ln[124], ((V)(10D)), ((V)(1D))))));
}, 1, "", true), ref _ic1990[79]);
SetC(D_1981, "fx", Fn((V _arrowThis1998, int _argc1991, V c_1997, V _a1994, V _a1995, V _a1996, V[] _rest1992) => {
MC[] _mc2039 = _mc;
IC[] _ic2007 = _ic;
V p_1999 = default;
V k_2000 = default;
JsStrBuf f_2001 = null;
JsStrBuf bk_2002 = null;
V rimP_2003 = default;
V panels_2004 = default;
Tup T0_2005 = default;
V cq_2006 = default;
p_1999 = GetC(c_1997, "p", ref _ic2007[80]);
k_2000 = GetC(c_1997, "k", ref _ic2007[81]);
f_2001 = new JsStrBuf("");
bk_2002 = new JsStrBuf("");
rimP_2003 = FnTup((V _arrowThis2015, int _argc2008, V i_2014, V _a2011, V _a2012, V _a2013, V[] _rest2009) => {
double a_2016 = 0;
a_2016 = ((((ToNum(i_2014) / 8D) * 2D) * PI_55) + (PI_55 / 8D));
return new Tup(((V)((R_1976 * FdLibm.Cos(a_2016)))), ((V)(RIM_1978)), ((V)((R_1976 * FdLibm.Sin(a_2016)))));
return default;
}, 1, "", true);
panels_2004 = InvokeC(Call(rep_19, V.Undef, ((V)(8D)), Fn((V _arrowThis2034, int _argc2027, V i_2033, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
V a_2035 = default;
V b_2036 = default;
V m_2037 = default;
double dep_2038 = 0;
a_2035 = Call(rimP_2003, V.Undef, i_2033);
b_2036 = Call(rimP_2003, V.Undef, Add(i_2033, ((V)(1D))));
m_2037 = Arr(((V)(((ToNum(Add(GetI(a_2035, 0), GetI(b_2036, 0))) / 2D) * 0.98))), ((V)((RIM_1978 + 1.6))), ((V)(((ToNum(Add(GetI(a_2035, 2), GetI(b_2036, 2))) / 2D) * 0.98))));
dep_2038 = ((ToNum(GetI(m_2037, 0)) * 0.5) + (ToNum(GetI(m_2037, 2)) * 0.866));
return Lit(ref _sh[125], _ln[125], i_2033, a_2035, b_2036, m_2037, ((V)(dep_2038)));
return default;
}, 1, "", true)), "sort", ref _mc2039[122], Fn((V _arrowThis2025, int _argc2017, V u_2023, V v_2024, V _a2021, V _a2022, V[] _rest2018) => {
IC[] _ic2026 = _ic;
return ((V)((ToNum(GetC(u_2023, "dep", ref _ic2026[82])) - ToNum(GetC(v_2024, "dep", ref _ic2026[83])))));
}, 2, "", true));
Call(rep_19, V.Undef, ((V)(8D)), Fn((V _arrowThis2047, int _argc2040, V i_2046, V _a2043, V _a2044, V _a2045, V[] _rest2041) => {
Tup a_2048 = default;
a_2048 = CallT(rimP_2003, V.Undef, i_2046);
bk_2002.V(Add(Call(tube_45, V.Undef, Arr(Call(p_1999, V.Undef, ((V)(0D)), ((V)((TOP_1977 - 1D))), ((V)(0D))), Call(p_1999, V.Undef, ((V)((ToNum(a_2048.Get(0)) * 0.98))), ((V)((RIM_1978 - 0.4))), ((V)((ToNum(a_2048.Get(2)) * 0.98))))), ((V)(0.6)), k_2000, ((V)("#d8d2c4")), ((V)("#ffffff")), ((V)("#6a6a60"))), Call(tube_45, V.Undef, Arr(Call(p_1999, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(0D))), Call(p_1999, V.Undef, ((V)((ToNum(a_2048.Get(0)) * 0.45))), ((V)((RIM_1978 - 4D))), ((V)((ToNum(a_2048.Get(2)) * 0.45))))), ((V)(0.45)), k_2000, ((V)("#d8d2c4")), ((V)("#ffffff")), ((V)("#6a6a60")))));
return default;
}, 1, "", true));
InvokeC(panels_2004, "forEach", ref _mc2039[123], Fn((V _arrowThis2063, int _argc2049, V _a2051, V _a2052, V _a2053, V _a2054, V[] _rest2050) => {
V col_2064 = default;
double lit_2065 = 0;
V A_2066 = default;
V Bq_2067 = default;
V M_2068 = default;
V T0_2069 = default;
V fr_2070 = default;
V i_2056 = default;
V a_2058 = default;
V b_2060 = default;
V m_2062 = default;
if (_a2051.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2051));
{ V _t2055 = Get(_a2051, "i");
i_2056 = _t2055; }
{ V _t2057 = Get(_a2051, "a");
a_2058 = _t2057; }
{ V _t2059 = Get(_a2051, "b");
b_2060 = _t2059; }
{ V _t2061 = Get(_a2051, "m");
m_2062 = _t2061; }
col_2064 = (NumTruthy((ToNum(i_2056) % 2D)) ? C1_1979 : C2_1980);
lit_2065 = (0.5 + (0.5 * Max((-1D), Min(1D, ((-(((ToNum(Add(GetI(a_2058, 0), GetI(b_2060, 0))) * 0.5) * 0.4) - ((ToNum(Add(GetI(a_2058, 2), GetI(b_2060, 2))) * 0.5) * 0.2))) / R_1976)))));
A_2066 = CallSpread1(p_1999, V.Undef, a_2058);
Bq_2067 = CallSpread1(p_1999, V.Undef, b_2060);
M_2068 = CallSpread1(p_1999, V.Undef, m_2062);
T0_2069 = Call(p_1999, V.Undef, ((V)(0D)), ((V)(TOP_1977)), ((V)(0D)));
f_2001.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, T0_2069)), "L", ToStr(Call(P2_22, V.Undef, A_2066)), "Q", ToStr(Call(P2_22, V.Undef, M_2068)), " ", ToStr(Call(P2_22, V.Undef, Bq_2067)), "Z\" fill=\"", ToStr(col_2064), "\" stroke=\"#8a8478\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_2000)))))), "\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, T0_2069)), "L", ToStr(Call(P2_22, V.Undef, A_2066)), "Q", ToStr(Call(P2_22, V.Undef, M_2068)), " ", ToStr(Call(P2_22, V.Undef, Bq_2067)), "Z\" fill=\"", ((lit_2065 > 0.55) ? "#ffffff" : "#000000"), "\" opacity=\"", ToStr(Call(n4_21, V.Undef, ((V)((System.Math.Abs((lit_2065 - 0.55)) * 0.35))))), "\"/>"));
fr_2070 = Call(facing_44, V.Undef, ((V)(FdLibm.Atan2(ToNum(GetI(m_2062, 0)), ToNum(GetI(m_2062, 2))))));
if (GtN(fr_2070, (-0.1))) {
JsStrBuf v_2071 = null;
v_2071 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis2079, int _argc2072, V j_2078, V _a2075, V _a2076, V _a2077, V[] _rest2073) => {
double t0_2080 = 0;
double t1_2081 = 0;
V q0_2082 = default;
V q1_2083 = default;
t0_2080 = (ToNum(j_2078) / 5D);
t1_2081 = (ToNum(Add(j_2078, ((V)(1D)))) / 5D);
q0_2082 = Call(p_1999, V.Undef, Add(GetI(a_2058, 0), ((V)(((ToNum(GetI(b_2060, 0)) - ToNum(GetI(a_2058, 0))) * t0_2080)))), ((V)(RIM_1978)), Add(GetI(a_2058, 2), ((V)(((ToNum(GetI(b_2060, 2)) - ToNum(GetI(a_2058, 2))) * t0_2080)))));
q1_2083 = Call(p_1999, V.Undef, Add(GetI(a_2058, 0), ((V)(((ToNum(GetI(b_2060, 0)) - ToNum(GetI(a_2058, 0))) * t1_2081)))), ((V)(RIM_1978)), Add(GetI(a_2058, 2), ((V)(((ToNum(GetI(b_2060, 2)) - ToNum(GetI(a_2058, 2))) * t1_2081)))));
v_2071.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, q0_2082)), "L", ToStr(Call(P2_22, V.Undef, q1_2083)), "Q", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(Add(GetI(q0_2082, 0), GetI(q1_2083, 0))) / 2D))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((ToNum(Add(GetI(q0_2082, 1), GetI(q1_2083, 1))) / 2D) + (4D * ToNum(k_2000))))))), " ", ToStr(Call(P2_22, V.Undef, q0_2082)), "Z\" fill=\"", ToStr((SEq(col_2064, C1_1979) ? C2_1980 : C1_1979)), "\" stroke=\"#8a8478\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.2 * ToNum(k_2000)))))), "\"/>"));
return default;
}, 1, "", true));
f_2001.S(v_2071.Str);
}
return default;
}, 1, "", true));
T0_2005 = CallT(p_1999, V.Undef, ((V)(0D)), ((V)(TOP_1977)), ((V)(0D)));
f_2001.S(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, T0_2005.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(T0_2005.Get(1)) - (2D * ToNum(k_2000))))))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((2.4 * ToNum(k_2000)))))), "\" fill=\"#e8e4dc\" stroke=\"#8a8478\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_2000)))))), "\"/>"));
cq_2006 = Call(p_1999, V.Undef, ((V)(2.6)), ((V)(33D)), ((V)(0D)));
bk_2002.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, cq_2006)), "l", ToStr(Call(f1_18, V.Undef, ((V)((4D * ToNum(k_2000)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((1D * ToNum(k_2000)))))), "l0 ", ToStr(Call(f1_18, V.Undef, ((V)((3D * ToNum(k_2000)))))), "\" stroke=\"#c9d0d6\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.7 * ToNum(k_2000)))))), "\" fill=\"none\"/><circle cx=\"", ToStr(Call(f1_18, V.Undef, Add(GetI(cq_2006, 0), ((V)((4D * ToNum(k_2000))))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, Add(GetI(cq_2006, 1), ((V)((4D * ToNum(k_2000))))))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((1D * ToNum(k_2000)))))), "\" fill=\"#2c2e33\"/>"));
return Lit(ref _sh[126], _ln[126], ((V)("")), ((V)("")), ((V)(string.Concat(bk_2002.Str, string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)(string.Concat("0 ", ToStr(Call(f1_18, V.Undef, ((V)(((-0.6) * ToNum(k_2000))))))))), ((V)("0 0"))), ((V)(3.4)))), f_2001.Str, "</g>")))), Call(bbOf_28, V.Undef, Arr(Call(p_1999, V.Undef, ((V)(((-R_1976) - 2D))), ((V)((RIM_1978 - 4D))), ((V)(((-R_1976) - 2D)))), Call(p_1999, V.Undef, ((V)((R_1976 + 2D))), ((V)((RIM_1978 - 4D))), ((V)((R_1976 + 2D)))), Call(p_1999, V.Undef, ((V)(((-R_1976) - 2D))), ((V)((RIM_1978 - 4D))), ((V)((R_1976 + 2D)))), Call(p_1999, V.Undef, ((V)((R_1976 + 2D))), ((V)((RIM_1978 - 4D))), ((V)(((-R_1976) - 2D)))), Call(p_1999, V.Undef, ((V)(0D)), ((V)((TOP_1977 + 4D))), ((V)(0D))), Call(p_1999, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(14D))), Call(p_1999, V.Undef, ((V)(14D)), ((V)(0D)), ((V)((-14D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1990[84]);
return D_1981;
return default;
}, 1, "", true), ref _ic74[85]);
SetC(N_54, "cabana8", Fn((V _arrowThis2091, int _argc2084, V S_2090, V _a2087, V _a2088, V _a2089, V[] _rest2085) => {
IC[] _ic2120 = _ic;
double W_2092 = 0;
double DZ_2093 = 0;
double H_2094 = 0;
V AL_2095 = default;
V D_2096 = default;
W_2092 = 60D;
DZ_2093 = 40D;
H_2094 = 66D;
AL_2095 = ((V)("#3a3d42"));
D_2096 = Lit(ref _sh[129], _ln[129], ((V)(130D)), ((V)(90D)), Arr(Lit(ref _sh[127], _ln[127], ((V)((-16D))), ((V)(4D)), ((V)(14D))), Lit(ref _sh[128], _ln[128], ((V)(14D)), ((V)(4D)), ((V)(14D)))));
SetC(D_2096, "build", Fn((V _arrowThis2104, int _argc2097, V P_2103, V _a2100, V _a2101, V _a2102, V[] _rest2098) => {
MC[] _mc2119 = _mc;
V o_2105 = default;
o_2105 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(((2D * W_2092) + 8D))), ((V)(1.4)), ((V)(((2D * DZ_2093) + 8D))), ((V)("#cfc7b6")), Call(cer_31, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(1D))))));
InvokeC(Arr(Arr(((V)((-W_2092))), ((V)((-DZ_2093)))), Arr(((V)(W_2092)), ((V)((-DZ_2093)))), Arr(((V)((-W_2092))), ((V)(DZ_2093))), Arr(((V)(W_2092)), ((V)(DZ_2093)))), "forEach", ref _mc2119[125], Fn((V _arrowThis2117, int _argc2106, V _a2108, V _a2109, V _a2110, V _a2111, V[] _rest2107) => {
MC[] _mc2118 = _mc;
V x_2114 = default;
V z_2116 = default;
{ V _t2112 = ListOf(_a2108);
{ V _t2113 = GetIdx(_t2112, 0D);
x_2114 = _t2113; }
{ V _t2115 = GetIdx(_t2112, 1D);
z_2116 = _t2115; }
}
return PushC(o_2105, ref _mc2118[124], Call(box_12, V.Undef, x_2114, ((V)(1.4)), z_2116, ((V)(5D)), ((V)(H_2094)), ((V)(5D)), AL_2095, Call(mt_29, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(0.8))))));
}, 1, "", true));
InvokeC(o_2105, "push", ref _mc2119[126], Call(box_12, V.Undef, ((V)(0D)), ((V)(H_2094)), ((V)(DZ_2093)), ((V)(((2D * W_2092) + 5D))), ((V)(7D)), ((V)(5D)), AL_2095, Call(mt_29, V.Undef, Lit(ref _sh[132], _ln[132], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(H_2094)), ((V)((-DZ_2093))), ((V)(((2D * W_2092) + 5D))), ((V)(7D)), ((V)(5D)), AL_2095, Call(mt_29, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((-W_2092))), ((V)(H_2094)), ((V)(0D)), ((V)(5D)), ((V)(7D)), ((V)((2D * DZ_2093))), AL_2095, Call(mt_29, V.Undef, Lit(ref _sh[134], _ln[134], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(W_2092)), ((V)(H_2094)), ((V)(0D)), ((V)(5D)), ((V)(7D)), ((V)((2D * DZ_2093))), AL_2095, Call(mt_29, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(0.8))))));
Invoke(o_2105, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)((-14D))), ((V)(82D)), ((V)(7D)), ((V)(28D)), ((V)("#3a3d42")), Call(mt_29, V.Undef, Lit(ref _sh[136], _ln[136], ((V)(1D))))), Call(box_12, V.Undef, ((V)((-42D))), ((V)(1.4)), ((V)((-14D))), ((V)(6D)), ((V)(17D)), ((V)(28D)), ((V)("#3a3d42")), Call(mt_29, V.Undef, Lit(ref _sh[137], _ln[137], ((V)(1D))))), Call(box_12, V.Undef, ((V)(42D)), ((V)(1.4)), ((V)((-14D))), ((V)(6D)), ((V)(17D)), ((V)(28D)), ((V)("#3a3d42")), Call(mt_29, V.Undef, Lit(ref _sh[138], _ln[138], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)((-27D))), ((V)(90D)), ((V)(22D)), ((V)(4D)), ((V)("#3a3d42")), Call(mt_29, V.Undef, Lit(ref _sh[139], _ln[139], ((V)(1D))))), Invoke(K_10, "cush", ((V)((-19.6))), ((V)(8.4)), ((V)((-12D))), ((V)(38D)), ((V)(6D)), ((V)(24D)), ((V)("#ece6d8")), Call(fb_59, V.Undef, NewObj(0).V)), Invoke(K_10, "cush", ((V)(19.6)), ((V)(8.4)), ((V)((-12D))), ((V)(38D)), ((V)(6D)), ((V)(24D)), ((V)("#ece6d8")), Call(fb_59, V.Undef, NewObj(0).V)), Invoke(K_10, "cush", ((V)((-19.6))), ((V)(14D)), ((V)((-23D))), ((V)(38D)), ((V)(14D)), ((V)(6D)), ((V)("#ece6d8")), Call(fb_59, V.Undef, NewObj(0).V)), Invoke(K_10, "cush", ((V)(19.6)), ((V)(14D)), ((V)((-23D))), ((V)(38D)), ((V)(14D)), ((V)(6D)), ((V)("#ece6d8")), Call(fb_59, V.Undef, NewObj(0).V)), Invoke(K_10, "cush", ((V)((-26D))), ((V)(14D)), ((V)((-18D))), ((V)(12D)), ((V)(10D)), ((V)(5D)), ((V)("#3f6a8a")), Call(fb_59, V.Undef, NewObj(0).V)), Invoke(K_10, "cush", ((V)(26D)), ((V)(14D)), ((V)((-18D))), ((V)(12D)), ((V)(10D)), ((V)(5D)), ((V)("#c8a45a")), Call(fb_59, V.Undef, NewObj(0).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(18D)), ((V)(34D)), ((V)(11D)), ((V)(18D)), ((V)("#8a5a34")), Call(wd_30, V.Undef, Lit(ref _sh[140], _ln[140], ((V)(1D))))));
return o_2105;
return default;
}, 1, "", true), ref _ic2120[86]);
SetC(D_2096, "fx", Fn((V _arrowThis2128, int _argc2121, V c_2127, V _a2124, V _a2125, V _a2126, V[] _rest2122) => {
IC[] _ic2134 = _ic;
V p_2129 = default;
V k_2130 = default;
JsStrBuf f_2131 = null;
JsStrBuf un_2132 = null;
double n_2133 = 0;
p_2129 = GetC(c_2127, "p", ref _ic2134[87]);
k_2130 = GetC(c_2127, "k", ref _ic2134[88]);
f_2131 = new JsStrBuf("");
un_2132 = JsStrBuf.Local("");
f_2131.S(string.Concat("<clipPath id=\"cb8\"><path d=\"", ToStr(Call(quad_42, V.Undef, p_2129, Arr(((V)(((-W_2092) + 2.5))), ((V)((H_2094 + 7D))), ((V)(((-DZ_2093) + 2.5)))), Arr(((V)((W_2092 - 2.5))), ((V)((H_2094 + 7D))), ((V)(((-DZ_2093) + 2.5)))), Arr(((V)((W_2092 - 2.5))), ((V)((H_2094 + 7D))), ((V)((DZ_2093 - 2.5)))), Arr(((V)(((-W_2092) + 2.5))), ((V)((H_2094 + 7D))), ((V)((DZ_2093 - 2.5)))))), "\"/></clipPath><g clip-path=\"url(#cb8)\">"));
n_2133 = 16D;
Call(rep_19, V.Undef, ((V)(n_2133)), Fn((V _arrowThis2142, int _argc2135, V i_2141, V _a2138, V _a2139, V _a2140, V[] _rest2136) => {
double x_2143 = 0;
V A_2144 = default;
V Bv_2145 = default;
V q_2146 = default;
V r_2147 = default;
V sh_2148 = default;
x_2143 = (((-W_2092) + 4D) + ((ToNum(i_2141) * ((2D * W_2092) - 8D)) / (n_2133 - 1D)));
A_2144 = Arr(((V)((x_2143 - 2.6))), ((V)((H_2094 + 5.4))));
Bv_2145 = Arr(((V)((x_2143 + 2.6))), ((V)((H_2094 + 5.4))));
q_2146 = Fn((V _arrowThis2157, int _argc2149, V dx_2155, V dy_2156, V _a2153, V _a2154, V[] _rest2150) => {
return Call(P2_22, V.Undef, Call(p_2129, V.Undef, Add(((V)(x_2143)), dx_2155), Add(((V)((H_2094 + 5.4))), dy_2156), ((V)(((-DZ_2093) + 2D)))));
}, 2, "", true);
r_2147 = Fn((V _arrowThis2166, int _argc2158, V dx_2164, V dy_2165, V _a2162, V _a2163, V[] _rest2159) => {
return Call(P2_22, V.Undef, Call(p_2129, V.Undef, Add(((V)(x_2143)), dx_2164), Add(((V)((H_2094 + 5.4))), dy_2165), ((V)((DZ_2093 - 2D)))));
}, 2, "", true);
sh_2148 = Fn((V _arrowThis2174, int _argc2167, V t_2173, V _a2170, V _a2171, V _a2172, V[] _rest2168) => {
return ((V)(string.Concat("M", ToStr(Call(q_2146, V.Undef, ((V)(((-3.2) * ToNum(t_2173)))), ((V)((1.6 * (1D - ToNum(t_2173))))))), "L", ToStr(Call(r_2147, V.Undef, ((V)(((-3.2) * ToNum(t_2173)))), ((V)((1.6 * (1D - ToNum(t_2173))))))), "L", ToStr(Call(r_2147, V.Undef, ((V)((3.2 * ToNum(t_2173)))), ((V)(((-1.6) * (1D - ToNum(t_2173))))))), "L", ToStr(Call(q_2146, V.Undef, ((V)((3.2 * ToNum(t_2173)))), ((V)(((-1.6) * (1D - ToNum(t_2173))))))), "Z")));
}, 1, "", true);
_ = A_2144;
_ = Bv_2145;
f_2131.S(string.Concat("<path d=\"", ToStr(Call(sh_2148, V.Undef, ((V)(1D)))), "\" fill=\"#e2e4e8\" stroke=\"#6a6e76\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_2130)))))), "\"><animate attributeName=\"d\" values=\"", ToStr(Call(sh_2148, V.Undef, ((V)(1D)))), ";", ToStr(Call(sh_2148, V.Undef, ((V)(1D)))), ";", ToStr(Call(sh_2148, V.Undef, ((V)(0.18)))), ";", ToStr(Call(sh_2148, V.Undef, ((V)(0.18)))), ";", ToStr(Call(sh_2148, V.Undef, ((V)(1D)))), "\" keyTimes=\"0;0.35;0.5;0.85;1\" dur=\"14s\" repeatCount=\"indefinite\"/></path>"));
return default;
}, 1, "", true));
f_2131.S("</g>");
f_2131.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, Call(p_2129, V.Undef, ((V)(((-W_2092) + 3D))), ((V)((H_2094 + 0.4))), ((V)((DZ_2093 - 2.4)))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_2129, V.Undef, ((V)((W_2092 - 3D))), ((V)((H_2094 + 0.4))), ((V)((DZ_2093 - 2.4)))))), "\" stroke=\"#fff2c8\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.9 * ToNum(k_2130)))))), "\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(3D)))), "</path>"));
un_2132.V(Call(glowE_52, V.Undef, p_2129, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(50D)), ((V)(34D)), ((V)("#fff2c8")), ((V)(0.18))));
return Lit(ref _sh[141], _ln[141], FDEF_50, ((V)(un_2132.Str)), ((V)(f_2131.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2129, V.Undef, ((V)(((-W_2092) - 6D))), ((V)(0D)), ((V)(((-DZ_2093) - 6D)))), Call(p_2129, V.Undef, ((V)((W_2092 + 6D))), ((V)(0D)), ((V)((DZ_2093 + 6D)))), Call(p_2129, V.Undef, ((V)(((-W_2092) - 6D))), ((V)(0D)), ((V)((DZ_2093 + 6D)))), Call(p_2129, V.Undef, ((V)((W_2092 + 6D))), ((V)(0D)), ((V)(((-DZ_2093) - 6D)))), Call(p_2129, V.Undef, ((V)(0D)), ((V)((H_2094 + 10D))), ((V)((-DZ_2093)))), Call(p_2129, V.Undef, ((V)(0D)), ((V)((H_2094 + 10D))), ((V)(DZ_2093)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2120[89]);
return D_2096;
return default;
}, 1, "", true), ref _ic74[90]);
SetC(N_54, "sail8", Fn((V _arrowThis2182, int _argc2175, V S_2181, V _a2178, V _a2179, V _a2180, V[] _rest2176) => {
IC[] _ic2221 = _ic;
V PO_2183 = default;
V WD_2184 = default;
V D_2185 = default;
PO_2183 = Arr(Arr(((V)((-52D))), ((V)((-28D))), ((V)(74D))), Arr(((V)(50D)), ((V)((-34D))), ((V)(66D))), Arr(((V)(10D)), ((V)(36D)), ((V)(56D))));
WD_2184 = ((V)("#9a6a3c"));
D_2185 = Lit(ref _sh[143], _ln[143], ((V)(120D)), ((V)(90D)), Arr(Lit(ref _sh[142], _ln[142], ((V)((-6D))), ((V)(0D)), ((V)(0D)))));
SetC(D_2185, "build", Fn((V _arrowThis2193, int _argc2186, V P_2192, V _a2189, V _a2190, V _a2191, V[] _rest2187) => {
MC[] _mc2206 = _mc;
return InvokeC(InvokeC(PO_2183, "map", ref _mc2206[128], Fn((V _arrowThis2220, int _argc2207, V _a2209, V _a2210, V _a2211, V _a2212, V[] _rest2208) => {
V x_2215 = default;
V z_2217 = default;
V h_2219 = default;
{ V _t2213 = ListOf(_a2209);
{ V _t2214 = GetIdx(_t2213, 0D);
x_2215 = _t2214; }
{ V _t2216 = GetIdx(_t2213, 1D);
z_2217 = _t2216; }
{ V _t2218 = GetIdx(_t2213, 2D);
h_2219 = _t2218; }
}
return Call(box_12, V.Undef, x_2215, ((V)(0D)), z_2217, ((V)(5D)), h_2219, ((V)(5D)), WD_2184, Call(wd_30, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(0.8)))));
}, 1, "", true)), "concat", ref _mc2206[129], InvokeC(PO_2183, "map", ref _mc2206[127], Fn((V _arrowThis2205, int _argc2194, V _a2196, V _a2197, V _a2198, V _a2199, V[] _rest2195) => {
V x_2202 = default;
V z_2204 = default;
{ V _t2200 = ListOf(_a2196);
{ V _t2201 = GetIdx(_t2200, 0D);
x_2202 = _t2201; }
{ V _t2203 = GetIdx(_t2200, 1D);
z_2204 = _t2203; }
}
return Call(cyl_13, V.Undef, x_2202, ((V)(0D)), z_2204, ((V)(5.6)), ((V)(2D)), ((V)("#7a7468")), Call(pt_32, V.Undef, Lit(ref _sh[144], _ln[144], ((V)(10D)))));
}, 1, "", true)));
}, 1, "", true), ref _ic2221[91]);
SetC(D_2185, "fx", Fn((V _arrowThis2229, int _argc2222, V c_2228, V _a2225, V _a2226, V _a2227, V[] _rest2223) => {
MC[] _mc2254 = _mc;
IC[] _ic2239 = _ic;
V p_2230 = default;
V k_2231 = default;
JsStrBuf f_2232 = null;
V C_2233 = default;
V mid_2234 = default;
V cen_2235 = default;
V sh_2236 = default;
V s0_2237 = default;
V cc_2238 = default;
p_2230 = GetC(c_2228, "p", ref _ic2239[92]);
k_2231 = GetC(c_2228, "k", ref _ic2239[93]);
f_2232 = new JsStrBuf("");
C_2233 = InvokeC(PO_2183, "map", ref _mc2254[130], FnTup((V _arrowThis2253, int _argc2240, V _a2242, V _a2243, V _a2244, V _a2245, V[] _rest2241) => {
V x_2248 = default;
V z_2250 = default;
V h_2252 = default;
{ V _t2246 = ListOf(_a2242);
{ V _t2247 = GetIdx(_t2246, 0D);
x_2248 = _t2247; }
{ V _t2249 = GetIdx(_t2246, 1D);
z_2250 = _t2249; }
{ V _t2251 = GetIdx(_t2246, 2D);
h_2252 = _t2251; }
}
return new Tup(((V)((ToNum(x_2248) * 0.9))), ((V)((ToNum(h_2252) - 3D))), ((V)((ToNum(z_2250) * 0.9))));
}, 1, "", true));
mid_2234 = FnTup((V _arrowThis2264, int _argc2255, V a_2261, V b_2262, V s_2263, V _a2260, V[] _rest2256) => {
return new Tup(((V)(((ToNum(Add(GetI(a_2261, 0), GetI(b_2262, 0))) / 2D) * ToNum(s_2263)))), ((V)(((ToNum(Add(GetI(a_2261, 1), GetI(b_2262, 1))) / 2D) + 2D))), ((V)(((ToNum(Add(GetI(a_2261, 2), GetI(b_2262, 2))) / 2D) * ToNum(s_2263)))));
}, 3, "", true);
cen_2235 = Arr(((V)(0D)), ((V)(58D)), ((V)((-6D))));
sh_2236 = Fn((V _arrowThis2272, int _argc2265, V bl_2271, V _a2268, V _a2269, V _a2270, V[] _rest2266) => {
MC[] _mc2285 = _mc;
V d_2273 = default;
d_2273 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2285[131], Fn((V _arrowThis2281, int _argc2274, V i_2280, V _a2277, V _a2278, V _a2279, V[] _rest2275) => {
V a_2282 = default;
V b_2283 = default;
Tup m_2284 = default;
a_2282 = GetK(C_2233, i_2280);
b_2283 = GetIdx(C_2233, (ToNum(Add(i_2280, ((V)(1D)))) % 3D));
m_2284 = CallT(mid_2234, V.Undef, a_2282, b_2283, ((V)(0.8)));
return ((V)(string.Concat(ToStr(Call(P2_22, V.Undef, CallSpread1(p_2230, V.Undef, a_2282))), "Q", ToStr(Call(P2_22, V.Undef, Call(p_2230, V.Undef, m_2284.Get(0), m_2284.Get(1), m_2284.Get(2)))), " ")));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("M").V(GetI(d_2273, 0)).V(Call(P2_22, V.Undef, CallSpread1(p_2230, V.Undef, GetI(C_2233, 1)))).S("Q").V(Call(P2_22, V.Undef, CallSpread1(p_2230, V.Undef, Call(mid_2234, V.Undef, GetI(C_2233, 1), GetI(C_2233, 2), ((V)(0.8)))))).S(" ").V(Call(P2_22, V.Undef, CallSpread1(p_2230, V.Undef, GetI(C_2233, 2)))).S("Q").V(Call(P2_22, V.Undef, CallSpread1(p_2230, V.Undef, Call(mid_2234, V.Undef, GetI(C_2233, 2), GetI(C_2233, 0), ((V)(0.8)))))).S(" ").V(Call(P2_22, V.Undef, CallSpread1(p_2230, V.Undef, GetI(C_2233, 0)))).S("Z").End()));
_ = bl_2271;
return default;
}, 1, "", true);
s0_2237 = Call(sh_2236, V.Undef);
cc_2238 = CallSpread1(p_2230, V.Undef, cen_2235);
f_2232.S(string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)(string.Concat("0 ", ToStr(Call(f1_18, V.Undef, ((V)(((-1.4) * ToNum(k_2231))))))))), ((V)("0 0"))), ((V)(3.6)))), "<path d=\"", ToStr(s0_2237), "\" fill=\"#f6f0e2\" stroke=\"#b8ad96\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.5 * ToNum(k_2231)))))), "\"/><path d=\"", ToStr(s0_2237), "\" fill=\"url(#sl8)\"/><circle cx=\"", ToStr(Call(f1_18, V.Undef, GetI(cc_2238, 0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, GetI(cc_2238, 1))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((30D * ToNum(k_2231)))))), "\" fill=\"#ffffff\" opacity=\"0.18\"/></g>"));
InvokeC(PO_2183, "forEach", ref _mc2254[132], Fn((V _arrowThis2300, int _argc2286, V _a2288, V i_2292, V _a2290, V _a2291, V[] _rest2287) => {
V a_2301 = default;
V b_2302 = default;
V x_2295 = default;
V z_2297 = default;
V h_2299 = default;
{ V _t2293 = ListOf(_a2288);
{ V _t2294 = GetIdx(_t2293, 0D);
x_2295 = _t2294; }
{ V _t2296 = GetIdx(_t2293, 1D);
z_2297 = _t2296; }
{ V _t2298 = GetIdx(_t2293, 2D);
h_2299 = _t2298; }
}
a_2301 = GetK(C_2233, i_2292);
b_2302 = Arr(x_2295, ((V)((ToNum(h_2299) - 1D))), z_2297);
f_2232.V(Call(tube_45, V.Undef, Arr(CallSpread1(p_2230, V.Undef, a_2301), CallSpread1(p_2230, V.Undef, b_2302)), ((V)(0.7)), k_2231, ((V)("#d5dde2")), ((V)("#ffffff")), ((V)("#5a5e66")))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, GetI(CallSpread1(p_2230, V.Undef, a_2301), 0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, GetI(CallSpread1(p_2230, V.Undef, a_2301), 1))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.4 * ToNum(k_2231)))))), "\" fill=\"none\" stroke=\"#9aa1ad\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_2231)))))), "\"/>"));
return default;
}, 2, "", true));
return Lit(ref _sh[146], _ln[146], Call(L_38, V.Undef, ((V)("sl8")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.25))), Arr(((V)(0.6)), ((V)("#000000")), ((V)(0D))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.18)))), ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))), ((V)(f_2232.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2230, V.Undef, ((V)((-58D))), ((V)(0D)), ((V)((-34D)))), Call(p_2230, V.Undef, ((V)(58D)), ((V)(0D)), ((V)(40D))), Call(p_2230, V.Undef, ((V)((-58D))), ((V)(80D)), ((V)((-34D)))), Call(p_2230, V.Undef, ((V)(56D)), ((V)(72D)), ((V)((-40D)))), Call(p_2230, V.Undef, ((V)(12D)), ((V)(0D)), ((V)(42D))), Call(p_2230, V.Undef, ((V)(12D)), ((V)(60D)), ((V)(42D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2221[94]);
return D_2185;
return default;
}, 1, "", true), ref _ic74[95]);
SetC(N_54, "wisteria8", Fn((V _arrowThis2310, int _argc2303, V S_2309, V _a2306, V _a2307, V _a2308, V[] _rest2304) => {
IC[] _ic2349 = _ic;
double W_2311 = 0;
double DZ_2312 = 0;
double H_2313 = 0;
V CED_2314 = default;
V CED2_2315 = default;
V D_2316 = default;
W_2311 = 54D;
DZ_2312 = 34D;
H_2313 = 70D;
CED_2314 = ((V)("#a8683a"));
CED2_2315 = ((V)("#c08050"));
D_2316 = Lit(ref _sh[149], _ln[149], ((V)(130D)), ((V)(90D)), Arr(Lit(ref _sh[147], _ln[147], ((V)((-12D))), ((V)(0D)), ((V)(14D))), Lit(ref _sh[148], _ln[148], ((V)(12D)), ((V)(0D)), ((V)(14D)))));
SetC(D_2316, "build", Fn((V _arrowThis2324, int _argc2317, V P_2323, V _a2320, V _a2321, V _a2322, V[] _rest2318) => {
MC[] _mc2339 = _mc;
V o_2325 = default;
o_2325 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(((2D * W_2311) + 10D))), ((V)(1.2)), ((V)(((2D * DZ_2312) + 10D))), ((V)("#d8ccb0")), Call(pt_32, V.Undef, Lit(ref _sh[150], _ln[150], ((V)(1D))))));
InvokeC(Arr(Arr(((V)((-W_2311))), ((V)((-DZ_2312)))), Arr(((V)(W_2311)), ((V)((-DZ_2312)))), Arr(((V)((-W_2311))), ((V)(DZ_2312))), Arr(((V)(W_2311)), ((V)(DZ_2312)))), "forEach", ref _mc2339[134], Fn((V _arrowThis2337, int _argc2326, V _a2328, V _a2329, V _a2330, V _a2331, V[] _rest2327) => {
MC[] _mc2338 = _mc;
V x_2334 = default;
V z_2336 = default;
{ V _t2332 = ListOf(_a2328);
{ V _t2333 = GetIdx(_t2332, 0D);
x_2334 = _t2333; }
{ V _t2335 = GetIdx(_t2332, 1D);
z_2336 = _t2335; }
}
return InvokeC(o_2325, "push", ref _mc2338[133], Call(box_12, V.Undef, x_2334, ((V)(1.2)), z_2336, ((V)(6D)), ((V)(H_2313)), ((V)(6D)), CED_2314, Call(wd_30, V.Undef, Lit(ref _sh[151], _ln[151], ((V)(0.8))))), Call(box_12, V.Undef, x_2334, ((V)(1.2)), z_2336, ((V)(8D)), ((V)(6D)), ((V)(8D)), CED2_2315, Call(wd_30, V.Undef, Lit(ref _sh[152], _ln[152], ((V)(0.8))))));
}, 1, "", true));
InvokeC(o_2325, "push", ref _mc2339[135], Call(box_12, V.Undef, ((V)(0D)), ((V)(H_2313)), ((V)((-DZ_2312))), ((V)(((2D * W_2311) + 20D))), ((V)(7D)), ((V)(4D)), CED2_2315, Call(wd_30, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(0.6))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(H_2313)), ((V)(DZ_2312)), ((V)(((2D * W_2311) + 20D))), ((V)(7D)), ((V)(4D)), CED2_2315, Call(wd_30, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(0.6))))));
Call(rep_19, V.Undef, ((V)(7D)), Fn((V _arrowThis2347, int _argc2340, V i_2346, V _a2343, V _a2344, V _a2345, V[] _rest2341) => {
MC[] _mc2348 = _mc;
return PushC(o_2325, ref _mc2348[136], Call(box_12, V.Undef, ((V)(((-W_2311) + (ToNum(i_2346) * ((2D * W_2311) / 6D))))), ((V)((H_2313 + 7D))), ((V)(0D)), ((V)(3D)), ((V)(5D)), ((V)(((2D * DZ_2312) + 18D))), CED_2314, Call(wd_30, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(0.5))))));
}, 1, "", true));
InvokeC(o_2325, "push", ref _mc2339[137], Invoke(K_10, "cush", ((V)(0D)), ((V)(1.2)), ((V)((-6D))), ((V)(54D)), ((V)(12D)), ((V)(20D)), ((V)("#e8e2d4")), Call(fb_59, V.Undef, NewObj(0).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.2)), ((V)(16D)), ((V)(26D)), ((V)(10D)), ((V)(14D)), ((V)("#8a8478")), Call(pt_32, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(1D))))));
return o_2325;
return default;
}, 1, "", true), ref _ic2349[96]);
SetC(D_2316, "fx", Fn((V _arrowThis2357, int _argc2350, V c_2356, V _a2353, V _a2354, V _a2355, V[] _rest2351) => {
MC[] _mc2440 = _mc;
IC[] _ic2365 = _ic;
V p_2358 = default;
V k_2359 = default;
JsStrBuf f_2360 = null;
V bk_2361 = default;
V R_2362 = default;
JsStrBuf lv_2363 = null;
JsStrBuf rc_2364 = null;
p_2358 = GetC(c_2356, "p", ref _ic2365[97]);
k_2359 = GetC(c_2356, "k", ref _ic2365[98]);
f_2360 = new JsStrBuf("");
bk_2361 = ((V)(""));
R_2362 = Call(rng_20, V.Undef, ((V)("wis")));
lv_2363 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(70D)), Fn((V _arrowThis2373, int _argc2366, V i_2372, V _a2369, V _a2370, V _a2371, V[] _rest2367) => {
double x_2374 = 0;
double z_2375 = 0;
V q_2376 = default;
x_2374 = ((ToNum(Call(R_2362, V.Undef)) - 0.5) * ((2D * W_2311) + 12D));
z_2375 = ((ToNum(Call(R_2362, V.Undef)) - 0.5) * ((2D * DZ_2312) + 14D));
q_2376 = Call(p_2358, V.Undef, ((V)(x_2374)), ((V)(((H_2313 + 12D) + (ToNum(Call(R_2362, V.Undef)) * 2D)))), ((V)(z_2375)));
lv_2363.S(string.Concat("<path d=\"M0 0q2-2.2 4.4-0.4q-2.2 1.8-4.4 0.4Z\" fill=\"", ToStr(GetIdx(Arr(((V)("#4f8a3a")), ((V)("#6aa84a")), ((V)("#3f7a2e"))), (ToNum(i_2372) % 3D))), "\" transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_2376)), ") rotate(", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(Call(R_2362, V.Undef)) * 360D))))), ") scale(", ToStr(Call(n4_21, V.Undef, ((V)((ToNum(k_2359) * 1.2))))), ")\"/>"));
return default;
}, 1, "", true));
rc_2364 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(26D)), Fn((V _arrowThis2384, int _argc2377, V i_2383, V _a2380, V _a2381, V _a2382, V[] _rest2378) => {
double x_2385 = 0;
double z_2386 = 0;
V q_2387 = default;
double L0_2388 = 0;
JsStrBuf g_2389 = null;
x_2385 = ((ToNum(Call(R_2362, V.Undef)) - 0.5) * ((2D * W_2311) + 8D));
z_2386 = ((ToNum(Call(R_2362, V.Undef)) - 0.5) * ((2D * DZ_2312) + 8D));
q_2387 = Call(p_2358, V.Undef, ((V)(x_2385)), ((V)((H_2313 + 6D))), ((V)(z_2386)));
L0_2388 = (10D + (ToNum(Call(R_2362, V.Undef)) * 9D));
g_2389 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(12D)), Fn((V _arrowThis2397, int _argc2390, V j_2396, V _a2393, V _a2394, V _a2395, V[] _rest2391) => {
double t_2398 = 0;
t_2398 = (ToNum(j_2396) / 11D);
g_2389.S(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)((((ToNum(Call(R_2362, V.Undef)) - 0.5) * 2D) * (1D - t_2398)))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)((t_2398 * L0_2388))))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)(((1.5 - t_2398) * 1.3))))), "\" fill=\"", ToStr(GetIdx(Arr(((V)("#b49af0")), ((V)("#9a7ad8")), ((V)("#c8b4f8")), ((V)("#8a6ac8"))), (ToNum(j_2396) % 4D))), "\"/>"));
return default;
}, 1, "", true));
rc_2364.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_2387)), ") scale(", ToStr(Call(n4_21, V.Undef, k_2359)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)("-5")), ((V)("5")), ((V)("-5"))), ((V)((3D + (ToNum(Call(R_2362, V.Undef)) * 2D)))), ((V)(((-ToNum(Call(R_2362, V.Undef))) * 3D))))), "<path d=\"M0 0V3\" stroke=\"#5a8a3a\" stroke-width=\"0.4\"/>", g_2389.Str, "</g></g>"));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-W_2311))), ((V)(DZ_2312))), Arr(((V)(W_2311)), ((V)(DZ_2312)))), "forEach", ref _mc2440[143], Fn((V _arrowThis2410, int _argc2399, V _a2401, V _a2402, V _a2403, V _a2404, V[] _rest2400) => {
MC[] _mc2422 = _mc;
V pts_2411 = default;
V x_2407 = default;
V z_2409 = default;
{ V _t2405 = ListOf(_a2401);
{ V _t2406 = GetIdx(_t2405, 0D);
x_2407 = _t2406; }
{ V _t2408 = GetIdx(_t2405, 1D);
z_2409 = _t2408; }
}
pts_2411 = Call(rep_19, V.Undef, ((V)(16D)), Fn((V _arrowThis2419, int _argc2412, V i_2418, V _a2415, V _a2416, V _a2417, V[] _rest2413) => {
double t_2420 = 0;
double a_2421 = 0;
t_2420 = (ToNum(i_2418) / 15D);
a_2421 = (t_2420 * 8D);
return Call(p_2358, V.Undef, Add(x_2407, ((V)((FdLibm.Cos(a_2421) * 3.6)))), ((V)((2D + (t_2420 * (H_2313 - 2D))))), Add(z_2409, ((V)((FdLibm.Sin(a_2421) * 3.6)))));
return default;
}, 1, "", true));
f_2360.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(pts_2411, "map", ref _mc2422[138], P2_22), "join", ref _mc2422[139], ((V)("L")))), "\" fill=\"none\" stroke=\"#6a4a2a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((1D * ToNum(k_2359)))))), "\"/>")).V(InvokeC(InvokeC(InvokeC(pts_2411, "filter", ref _mc2422[140], Fn((V _arrowThis2439, int _argc2431, V q_2437, V i_2438, V _a2435, V _a2436, V[] _rest2432) => {
return (((ToNum(i_2438) % 3D) == 1D) ? V.True : V.False);
}, 2, "", true)), "map", ref _mc2422[141], Fn((V _arrowThis2430, int _argc2423, V q_2429, V _a2426, V _a2427, V _a2428, V[] _rest2424) => {
return ((V)(string.Concat("<path d=\"M0 0q2-2 4 0q-2 1.6-4 0Z\" fill=\"#5a9a44\" transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_2429)), ") scale(", ToStr(Call(n4_21, V.Undef, k_2359)), ")\"/>")));
}, 1, "", true)), "join", ref _mc2422[142], ((V)(""))));
return default;
}, 1, "", true));
f_2360.S(lv_2363.Str).S(rc_2364.Str);
return Lit(ref _sh[157], _ln[157], ((V)("")), bk_2361, ((V)(f_2360.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2358, V.Undef, ((V)(((-W_2311) - 12D))), ((V)(0D)), ((V)(((-DZ_2312) - 12D)))), Call(p_2358, V.Undef, ((V)((W_2311 + 12D))), ((V)(0D)), ((V)((DZ_2312 + 12D)))), Call(p_2358, V.Undef, ((V)(((-W_2311) - 12D))), ((V)((H_2313 + 16D))), ((V)((DZ_2312 + 12D)))), Call(p_2358, V.Undef, ((V)((W_2311 + 12D))), ((V)((H_2313 + 16D))), ((V)(((-DZ_2312) - 12D)))), Call(p_2358, V.Undef, ((V)(((-W_2311) - 12D))), ((V)(0D)), ((V)((DZ_2312 + 12D)))), Call(p_2358, V.Undef, ((V)((W_2311 + 12D))), ((V)(0D)), ((V)(((-DZ_2312) - 12D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2349[99]);
return D_2316;
return default;
}, 1, "", true), ref _ic74[100]);
SetC(N_54, "shed8", Fn((V _arrowThis2448, int _argc2441, V S_2447, V _a2444, V _a2445, V _a2446, V[] _rest2442) => {
IC[] _ic2477 = _ic;
double W_2449 = 0;
double DZ_2450 = 0;
double HF_2451 = 0;
double HB_2452 = 0;
V CED_2453 = default;
V BK_2454 = default;
V D_2455 = default;
W_2449 = 44D;
DZ_2450 = 30D;
HF_2451 = 70D;
HB_2452 = 58D;
CED_2453 = ((V)("#c08a56"));
BK_2454 = ((V)("#26272b"));
D_2455 = Lit(ref _sh[158], _ln[158], ((V)(110D)), ((V)(80D)));
SetC(D_2455, "build", Fn((V _arrowThis2463, int _argc2456, V P_2462, V _a2459, V _a2460, V _a2461, V[] _rest2457) => {
MC[] _mc2476 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(((2D * W_2449) + 16D))), ((V)(1.2)), ((V)(((2D * DZ_2450) + 20D))), ((V)("#b9b2a4")), Call(pt_32, V.Undef, Lit(ref _sh[159], _ln[159], ((V)(1D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(1.2)), ((V)(0D)), ((V)((2D * W_2449))), ((V)(HB_2452)), ((V)((2D * DZ_2450))), CED_2453, Call(wd_30, V.Undef, Lit(ref _sh[160], _ln[160], ((V)(0.4)))))).Add(Call(prism_16, V.Undef, ((V)((-W_2449))), ((V)(W_2449)), Arr(Arr(((V)((-DZ_2450))), ((V)((HB_2452 + 1.2)))), Arr(((V)(DZ_2450)), ((V)((HB_2452 + 1.2)))), Arr(((V)(DZ_2450)), ((V)((HF_2451 + 1.2)))), Arr(((V)((-DZ_2450))), ((V)((HB_2452 + 1.2))))), CED_2453, Call(wd_30, V.Undef, NewObj(0).V))).Add(Call(prism_16, V.Undef, ((V)(((-W_2449) - 3D))), ((V)((W_2449 + 3D))), Arr(Arr(((V)(((-DZ_2450) - 4D))), ((V)((HB_2452 + 1D)))), Arr(((V)((DZ_2450 + 5D))), ((V)((HF_2451 + 1D)))), Arr(((V)((DZ_2450 + 5D))), ((V)((HF_2451 + 3.4)))), Arr(((V)(((-DZ_2450) - 4D))), ((V)((HB_2452 + 3.4))))), BK_2454, Call(mt_29, V.Undef, Lit(ref _sh[161], _ln[161], ((V)(1D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(1.2)), ((V)((DZ_2450 + 0.6))), ((V)(((2D * W_2449) + 1D))), ((V)(2.4)), ((V)(1.2)), BK_2454, Call(mt_29, V.Undef, Lit(ref _sh[162], _ln[162], ((V)(0.3)))))).Spread(InvokeC(Arr(Arr(((V)((-W_2449))), ((V)((-DZ_2450)))), Arr(((V)(W_2449)), ((V)((-DZ_2450)))), Arr(((V)((-W_2449))), ((V)(DZ_2450))), Arr(((V)(W_2449)), ((V)(DZ_2450)))), "map", ref _mc2476[144], Fn((V _arrowThis2475, int _argc2464, V _a2466, V _a2467, V _a2468, V _a2469, V[] _rest2465) => {
V x_2472 = default;
V z_2474 = default;
{ V _t2470 = ListOf(_a2466);
{ V _t2471 = GetIdx(_t2470, 0D);
x_2472 = _t2471; }
{ V _t2473 = GetIdx(_t2470, 1D);
z_2474 = _t2473; }
}
return Call(box_12, V.Undef, x_2472, ((V)(1.2)), z_2474, ((V)(2.4)), ((V)((HB_2452 + (GtN(z_2474, 0D) ? 12D : 0D)))), ((V)(2.4)), BK_2454, Call(mt_29, V.Undef, Lit(ref _sh[163], _ln[163], ((V)(0.3)))));
}, 1, "", true))).V;
}, 1, "", true), ref _ic2477[101]);
SetC(D_2455, "fx", Fn((V _arrowThis2485, int _argc2478, V c_2484, V _a2481, V _a2482, V _a2483, V[] _rest2479) => {
MC[] _mc2508 = _mc;
IC[] _ic2491 = _ic;
V p_2486 = default;
V k_2487 = default;
JsStrBuf f_2488 = null;
JsStrBuf fr_2489 = null;
JsStrBuf sd_2490 = null;
p_2486 = GetC(c_2484, "p", ref _ic2491[102]);
k_2487 = GetC(c_2484, "k", ref _ic2491[103]);
f_2488 = JsStrBuf.Local("");
fr_2489 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(22D)), Fn((V _arrowThis2499, int _argc2492, V i_2498, V _a2495, V _a2496, V _a2497, V[] _rest2493) => {
return ((V)(fr_2489.S(string.Concat("<path d=\"M", ToStr(Call(f1_18, V.Undef, ((V)((2D + (ToNum(i_2498) * 4D)))))), " 0V", NumStr((HB_2452 - 1D)), "\" stroke=\"#8a5a30\" stroke-width=\"0.35\" opacity=\"0.7\"/>")).Str));
}, 1, "", true));
fr_2489.S(string.Concat("<rect x=\"", NumStr((W_2449 - 13D)), "\" y=\"", NumStr((HB_2452 - 52D)), "\" width=\"26\" height=\"50\" fill=\"", ToStr(BK_2454), "\"/><rect x=\"", NumStr((W_2449 - 11D)), "\" y=\"", NumStr((HB_2452 - 50D)), "\" width=\"22\" height=\"47\" fill=\"#3a2a1e\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(8D)), Fn((V _arrowThis2507, int _argc2500, V i_2506, V _a2503, V _a2504, V _a2505, V[] _rest2501) => {
return ((V)(string.Concat("<path d=\"M", NumStr((W_2449 - 11D)), " ", NumStr(((HB_2452 - 47D) + (ToNum(i_2506) * 5.6))), "H", NumStr((W_2449 + 11D)), "\" stroke=\"#2a1c12\" stroke-width=\"0.5\"/>")));
}, 1, "", true)), "join", ref _mc2508[145], ((V)("")))), "<rect x=\"", NumStr((W_2449 + 6D)), "\" y=\"", NumStr((HB_2452 - 28D)), "\" width=\"1.4\" height=\"9\" rx=\"0.7\" fill=\"#c9d0d6\"/>"));
fr_2489.S(string.Concat("<rect x=\"6\" y=\"", NumStr((HB_2452 - 50D)), "\" width=\"22\" height=\"16\" fill=\"", ToStr(BK_2454), "\"/><rect x=\"7.2\" y=\"", NumStr((HB_2452 - 48.8)), "\" width=\"19.6\" height=\"13.6\" fill=\"url(#sh8g)\"/><path d=\"M17 ", NumStr((HB_2452 - 48.8)), "V", NumStr((HB_2452 - 35.2)), "\" stroke=\"", ToStr(BK_2454), "\" stroke-width=\"1\"/>"));
f_2488.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_2486, ((V)((DZ_2450 + 0.05))), ((V)((HB_2452 + 1.2))), ((V)((-W_2449))))), "\">", fr_2489.Str, "</g>"));
sd_2490 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(15D)), Fn((V _arrowThis2516, int _argc2509, V i_2515, V _a2512, V _a2513, V _a2514, V[] _rest2510) => {
return ((V)(sd_2490.S(string.Concat("<path d=\"M", ToStr(Call(f1_18, V.Undef, ((V)((2D + (ToNum(i_2515) * 4D)))))), " 0V", NumStr((HB_2452 - 1D)), "\" stroke=\"#8a5a30\" stroke-width=\"0.35\" opacity=\"0.6\"/>")).Str));
}, 1, "", true));
sd_2490.S(string.Concat("<rect x=\"16\" y=\"", NumStr((HB_2452 - 54D)), "\" width=\"30\" height=\"7\" fill=\"", ToStr(BK_2454), "\"/><rect x=\"17\" y=\"", NumStr((HB_2452 - 53D)), "\" width=\"28\" height=\"5\" fill=\"url(#sh8g)\"/>"));
f_2488.S(string.Concat("<g transform=\"", ToStr(Call(planeX_25, V.Undef, p_2486, ((V)((W_2449 + 0.05))), ((V)((HB_2452 + 1.2))), ((V)(DZ_2450)))), "\"><g transform=\"scale(-1 1)\">", sd_2490.Str, "</g></g>"));
{
V q_2517 = default;
q_2517 = Call(p_2486, V.Undef, ((V)((W_2449 - 22D))), ((V)(0D)), ((V)((DZ_2450 + 10D))));
f_2488.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_2517)), ") scale(", ToStr(Call(n4_21, V.Undef, k_2487)), ")\"><path d=\"M-5 -10H5L4 0H-4Z\" fill=\"#2a2b30\"/><path d=\"M-5 -10H5\" stroke=\"#55575e\" stroke-width=\"0.6\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(9D)), Fn((V _arrowThis2525, int _argc2518, V j_2524, V _a2521, V _a2522, V _a2523, V[] _rest2519) => {
return ((V)(string.Concat("<path d=\"M0 -10Q", NumStr(((ToNum(j_2524) - 4D) * 1.6)), " -18 ", NumStr(((ToNum(j_2524) - 4D) * 2.6)), " -24\" stroke=\"", (NumTruthy((ToNum(j_2524) % 2D)) ? "#4f8a3a" : "#6aa84a"), "\" stroke-width=\"1.2\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc2508[146], ((V)("")))), "</g>"));
}
return Lit(ref _sh[164], _ln[164], Call(L_38, V.Undef, ((V)("sh8g")), Arr(Arr(((V)(0D)), ((V)("#cfe8f2"))), Arr(((V)(0.5)), ((V)("#8fb8cc"))), Arr(((V)(1D)), ((V)("#e8f6fb")))), ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))), ((V)(f_2488.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2486, V.Undef, ((V)(((-W_2449) - 8D))), ((V)(0D)), ((V)(((-DZ_2450) - 10D)))), Call(p_2486, V.Undef, ((V)((W_2449 + 8D))), ((V)(0D)), ((V)((DZ_2450 + 12D)))), Call(p_2486, V.Undef, ((V)(((-W_2449) - 4D))), ((V)((HB_2452 + 4D))), ((V)(((-DZ_2450) - 4D)))), Call(p_2486, V.Undef, ((V)((W_2449 + 4D))), ((V)((HF_2451 + 4D))), ((V)((DZ_2450 + 6D)))), Call(p_2486, V.Undef, ((V)(((-W_2449) - 8D))), ((V)(0D)), ((V)((DZ_2450 + 12D)))), Call(p_2486, V.Undef, ((V)((W_2449 + 8D))), ((V)(0D)), ((V)(((-DZ_2450) - 10D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2477[104]);
return D_2455;
return default;
}, 1, "", true), ref _ic74[105]);
GROW_71 = Arr(((V)("Seeds")), ((V)("Sprouts")), ((V)("Leafy")), ((V)("Ripe")), ((V)("Harvest")));
GROWT_72 = Arr(((V)("Planted")), ((V)("Flowering")), ((V)("Green berries")), ((V)("Ripe")), ((V)("Harvest")));
SetC(RD_8, "SET8", Lit(ref _sh[181], _ln[181], Lit(ref _sh[165], _ln[165], ((V)("lemon8")), ((V)("Swaying")), ((V)("A dwarf Meyer lemon in an oak half-barrel with steel hoops and bark mulch. A lush, rounded canopy of glossy dark leaves (lit from the top, darker underneath) on three branching limbs, hung with bright lemons and white blossoms. It sways gently in the breeze."))), Lit(ref _sh[166], _ln[166], ((V)("parterre8")), ((V)("Roses swaying")), ((V)("A formal French parterre: clipped boxwood borders and knot hedges, cone topiaries, a ring of boxwood balls round a terracotta-potted topiary, four beds of red and pink roses on pale gravel, and a white iron arch at the back covered in climbing roses."))), Lit(ref _sh[167], _ln[167], ((V)("grove8")), ((V)("Swaying")), ((V)("An ancient olive with a gnarled trunk of three braided limbs and an airy silver-green crown dotted with black olives, beside two tall Italian cypresses, with lavender tufts on pale gravel."))), Lit(ref _sh[168], _ln[168], ((V)("zen8")), ((V)("Lanterns glowing")), ((V)("A raked-gravel zen garden: a seated limestone Buddha on a lotus base, two stone pagoda lanterns with warm flickering windows, stepping stones, moss mounds and rocks ringed by raked circles."))), Lit(ref _sh[169], _ln[169], ((V)("cedarBed8")), ((V)("grow")), GROW_71, ((V)("STAGE")), ((V)("Tap to grow")), ((V)("A clean cedar raised bed with corner posts and dark soil furrows. Tap to grow: seeds with plant tags, sprouts, leafy plants, then ripe tomatoes on stakes, lettuce heads and carrots. The last tap harvests everything into a basket and the bed starts again."))), Lit(ref _sh[170], _ln[170], ((V)("tower8")), ((V)("grow")), GROWT_72, ((V)("STAGE")), ((V)("Tap to grow")), ((V)("Three stacked terracotta pots with planting pockets all round. The strawberry plants grow inside each pocket and their berries hang over the lip; herbs fill the top. Tap to grow: planted, flowering, green berries, ripe red berries, then harvest into a bowl and replant."))), Lit(ref _sh[171], _ln[171], ((V)("eggSwing")), ((V)("Gently swinging")), ((V)("A woven rattan egg chair with a cream seat cushion and back pillow. It hangs from a curved black steel stand by a chain that is fixed to the top of the egg, and swings gently."))), Lit(ref _sh[172], _ln[172], ((V)("porchSwing")), ((V)("Gently swinging")), ((V)("A cedar daybed swing on its own timber frame. Four ropes run from the top beam down to the corners of the bed frame, so the bed hangs from them properly. Soft mattress and throw pillows; it sways slowly. Seats 2."))), Lit(ref _sh[173], _ln[173], ((V)("blockBench")), ((V)("Two stacks of cinderblocks with 2x4 planks laid across for the seat and a two-board backrest screwed to posts that drop into the block holes (the backrest sits in front of its posts). Seats 2."))), Lit(ref _sh[174], _ln[174], ((V)("parkBench")), ((V)("A classic park bench: black cast-iron side frames with scroll detail and warm oak slats for the seat and the curved back (the back slats sit in front of the iron posts). Seats 2."))), Lit(ref _sh[175], _ln[175], ((V)("lawnChairs")), ((V)("A pair of white resin lawn chairs with slatted backs, arms and four legs each. The backrests sit in front of their back legs. Seats 2."))), Lit(ref _sh[176], _ln[176], ((V)("umbrella8")), ((V)("Canopy breathing")), ((V)("A crank-open patio umbrella with a weighted base, a crank handle on the pole, eight ribs and a blue-and-white striped canopy with a scalloped valance."))), Lit(ref _sh[177], _ln[177], ((V)("cabana8")), ((V)("Louvers moving")), ((V)("A charcoal aluminium bioclimatic pergola: the roof louvers tilt open and shut on their motor, a warm LED strip runs round the frame, and inside there is a deep lounge sofa with cushions and a teak coffee table. Seats 2."))), Lit(ref _sh[178], _ln[178], ((V)("Tensioned Canvas Shade Sail on Timber Posts")), ((V)("sail8")), ((V)("Sail breathing")), ((V)("A clean triangular canvas shade sail with curved edges, tensioned from three timber posts by stainless turnbuckles. The sail breathes gently in the breeze."))), Lit(ref _sh[179], _ln[179], ((V)("wisteria8")), ((V)("Wisteria swaying")), ((V)("A cedar pergola with notched rafters, a leafy vine canopy on top and long lilac wisteria racemes hanging down that sway in the breeze. Vines spiral up the front posts. A cushioned bench and stone table sit underneath. Seats 2."))), Lit(ref _sh[180], _ln[180], ((V)("Modern Cedar & Black Steel Garden Shed")), ((V)("shed8")), ((V)("A modern garden shed: vertical cedar cladding, a black steel mono-pitch roof and trim, a black-framed door, glass clerestory windows and a tall planter by the door, on a gravel apron.")))), ref _ic74[106]);
edit7_73 = GetC(RD_8, "edit", ref _ic74[107]);
SetC(RD_8, "edit", Fn((V _arrowThis2533, int _argc2526, V rows_2532, V _a2529, V _a2530, V _a2531, V[] _rest2527) => {
MC[] _mc2543 = _mc;
return InvokeC(Call(edit7_73, V.Undef, rows_2532), "map", ref _mc2543[147], Fn((V _arrowThis2541, int _argc2534, V r_2540, V _a2537, V _a2538, V _a2539, V[] _rest2535) => {
IC[] _ic2542 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET8", ref _ic2542[110]), GetC(r_2540, "id", ref _ic2542[111]))) ? Object_assign(NewObj(0).V, r_2540, GetK(GetC(RD_8, "SET8", ref _ic2542[108]), GetC(r_2540, "id", ref _ic2542[109]))) : r_2540);
}, 1, "", true));
}, 1, "", true), ref _ic74[112]);
SetC(RD_8, "H8", Lit(ref _sh[182], _ln[182], fb_59, kOf_60, LEAF_64, LEAFT_65, sprinkle_66, fruitOn_67, sway_68, flower5_69, stageOf_70, V3_61, LT_62, dot_63), ref _ic74[113]);
SetC(RD_8, "PLUS8", ((V)(1D)), ref _ic74[114]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
