// reno-plus23.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus23_js
    {

        // lz (reno-plus23.js:179), called directly
        static double H1204(double y_1193) { return (34D - ((y_1193 / 145D) * 11D)); }
        // n4 (reno-plus23.js:11), called directly
        static double H1266(double v_154) { return (Round((v_154 * 10000D)) / 10000D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(92);
_mc = NewMC(234);
_sh = new Shape[401];
_ln = new string[][] {
new string[] { "defs", "g" },
new string[] { "back", "build", "wrap" },
new string[] { "build", "wrap" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "mat", "rg" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "k", "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sz", "k", "n", "noOut" },
new string[] { "n" },
new string[] { "r" },
new string[] { "k", "n", "shine" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut", "op" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut", "op" },
new string[] { "r", "noOut", "op" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "n", "noOut" },
new string[] { "r", "noOut", "op" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "noOut" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "noOut", "op" },
new string[] { "n", "op", "shine", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "topH", "topW", "build", "layers", "fx" },
new string[] { "y", "r" },
new string[] { "r" },
new string[] { "n", "rz", "noOut", "op" },
new string[] { "r", "noOut" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "n" },
new string[] { "r", "noOut", "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "soft" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "k", "n", "sy" },
new string[] { "k", "n", "sy" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "op", "sy", "k", "n", "shine" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "n", "mat", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "sx", "sy", "sz", "k", "n" },
new string[] { "build", "wrap" },
new string[] { "defs", "front" },
new string[] { "w", "d", "topH", "topW", "glow", "build", "layers", "fx" },
new string[] { "y", "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "noOut" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "n", "noOut", "mat", "rg" },
new string[] { "r" },
new string[] { "n", "mat", "rg" },
new string[] { "n" },
new string[] { "sx", "sz", "k", "n" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "n", "op" },
new string[] { "defs", "front" },
new string[] { "w", "d", "topH", "topW", "glow", "build", "layers", "fx" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "defs", "front" },
new string[] { "w", "d", "topH", "topW", "glow", "build", "layers", "fx" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "mat", "rg" },
new string[] { "r" },
new string[] { "k", "n", "shine" },
new string[] { "n", "op", "shine" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "op", "noOut" },
new string[] { "n", "shine" },
new string[] { "r", "noOut" },
new string[] { "n", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "front" },
new string[] { "w", "d", "topH", "topW", "build", "layers", "fx" },
new string[] { "y", "r" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "r", "noOut" },
new string[] { "build", "wrap" },
new string[] { "defs", "front" },
new string[] { "w", "d", "glow", "build", "layers", "fx" },
new string[] { "y", "r" },
new string[] { "r", "mat", "bev" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "sx", "k", "n" },
new string[] { "r", "noOut" },
new string[] { "sz", "k", "n", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "soft", "rg" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "n", "noOut" },
new string[] { "defs", "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "y", "r" },
new string[] { "r", "mat", "shine" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut", "op" },
new string[] { "r" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "a", "b", "n" },
new string[] { "a", "b", "n", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "op", "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "r", "noOut", "shine" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "n", "mat", "rg" },
new string[] { "n" },
new string[] { "sz", "k", "n" },
new string[] { "r", "shine" },
new string[] { "n", "noOut" },
new string[] { "defs", "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "y", "r" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "mat", "noOut" },
new string[] { "n" },
new string[] { "n", "mat", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "a", "b", "n", "noOut" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "defs", "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "y", "r" },
new string[] { "r", "mat" },
new string[] { "r", "mat", "shine" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "r", "shine" },
new string[] { "r", "noOut" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "r", "op", "shine" },
new string[] { "r", "op", "shine" },
new string[] { "r", "op", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "under" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "LIV-007", "LIV-027", "LIV-047", "LIV-067", "LIV-087", "LIV-015", "LIV-035", "LIV-055", "LIV-075", "LIV-095" },
new string[] { "bk", "deco", "face", "fw", "qd", "fireIn", "slide", "sway", "BC" }
};
Call(Named(boot_80 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic73 = _ic;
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
V cush_18 = default;
V pillowZ_19 = default;
V solid_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V prismZ_24 = default;
V N_25 = default;
double PI_26 = 0;
V GOLD_27 = default;
V CH_28 = default;
V BR_29 = default;
V tilt_30 = default;
V tiltAll_31 = default;
V rotF_32 = default;
V rod_33 = default;
V pipe_34 = default;
V fxEll_35 = default;
V frame_36 = default;
V an_37 = default;
V FONT_38 = default;
V W__39 = default;
V M__40 = default;
V F__41 = default;
V PL_42 = default;
V G__43 = default;
V em_44 = default;
V rep_45 = default;
V band_46 = default;
V R0_47 = default;
V glue_48 = default;
V rp_49 = default;
V RG_50 = default;
V ell_51 = default;
V TOP_52 = default;
V book_53 = default;
V mug_54 = default;
V sprig_55 = default;
V gmug_56 = default;
V P2_57 = default;
V n4_58 = default;
V face_59 = default;
V fw_60 = default;
V qd_61 = default;
V fireIn_62 = default;
V slide_63 = default;
V AOD_64 = default;
V aoSvg_65 = default;
V backL_66 = default;
V sway_67 = default;
V BC_68 = default;
V deco_69 = default;
V spine_70 = default;
V bk_71 = default;
V edit22_72 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic73[0]), "RenoDraw", ref _ic73[1]);
X_9 = GetC(GV("window", ref _ic73[2]), "House3D", ref _ic73[3]);
if (!(Truthy(((((((RD_8 is var _t74 && !Truthy(_t74) ? _t74 : GetC(RD_8, "PLUS22", ref _ic73[4])) is var _t75 && !Truthy(_t75) ? _t75 : GetC(RD_8, "H22", ref _ic73[5])) is var _t76 && !Truthy(_t76) ? _t76 : GetC(RD_8, "H16", ref _ic73[6])) is var _t77 && !Truthy(_t77) ? _t77 : GetC(RD_8, "H", ref _ic73[7])) is var _t78 && !Truthy(_t78) ? _t78 : X_9) is var _t79 && !Truthy(_t79) ? _t79 : GetC(X_9, "K", ref _ic73[8]))))) {
Call(GV("setTimeout", ref _ic73[9]), V.Undef, boot_80.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS23", ref _ic73[10]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic73[11]);
{ V _t81 = K_10;
if (_t81.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t81));
{ V _t82 = Get(_t81, "box");
box_11 = _t82; }
{ V _t83 = Get(_t81, "cyl");
cyl_12 = _t83; }
{ V _t84 = Get(_t81, "ball");
ball_13 = _t84; }
{ V _t85 = Get(_t81, "slab");
slab_14 = _t85; }
{ V _t86 = Get(_t81, "slabX");
slabX_15 = _t86; }
{ V _t87 = Get(_t81, "arcW");
arcW_16 = _t87; }
{ V _t88 = Get(_t81, "disc");
disc_17 = _t88; }
{ V _t89 = Get(_t81, "cush");
cush_18 = _t89; }
{ V _t90 = Get(_t81, "pillowZ");
pillowZ_19 = _t90; }
{ V _t91 = Get(_t81, "solid");
solid_20 = _t91; }
{ V _t92 = Get(_t81, "shade");
shade_21 = _t92; }
{ V _t93 = Get(_t81, "mix");
mix_22 = _t93; }
{ V _t94 = Get(_t81, "f1");
f1_23 = _t94; } }
prismZ_24 = GetC(K_10, "prismZ", ref _ic73[12]);
N_25 = GetC(RD_8, "N", ref _ic73[13]);
PI_26 = System.Math.PI;
GOLD_27 = ((V)("#e2b14a"));
CH_28 = ((V)("#d5dde2"));
BR_29 = ((V)("#d4a548"));
{ V _t95 = GetC(RD_8, "H16", ref _ic73[14]);
if (_t95.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t95));
{ V _t96 = Get(_t95, "tilt");
tilt_30 = _t96; }
{ V _t97 = Get(_t95, "tiltAll");
tiltAll_31 = _t97; }
{ V _t98 = Get(_t95, "rotF");
rotF_32 = _t98; }
{ V _t99 = Get(_t95, "rod");
rod_33 = _t99; }
{ V _t100 = Get(_t95, "pipe");
pipe_34 = _t100; }
{ V _t101 = Get(_t95, "fxEll");
fxEll_35 = _t101; }
{ V _t102 = Get(_t95, "frame");
frame_36 = _t102; }
{ V _t103 = Get(_t95, "an");
an_37 = _t103; }
{ V _t104 = Get(_t95, "FONT");
FONT_38 = _t104; }
{ V _t105 = Get(_t95, "W_");
W__39 = _t105; }
{ V _t106 = Get(_t95, "M_");
M__40 = _t106; }
{ V _t107 = Get(_t95, "F_");
F__41 = _t107; }
{ V _t108 = Get(_t95, "PL");
PL_42 = _t108; }
{ V _t109 = Get(_t95, "G_");
G__43 = _t109; }
{ V _t110 = Get(_t95, "em");
em_44 = _t110; }
{ V _t111 = Get(_t95, "rep");
rep_45 = _t111; } }
{ V _t112 = GetC(RD_8, "H22", ref _ic73[15]);
if (_t112.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t112));
{ V _t113 = Get(_t112, "band");
band_46 = _t113; }
{ V _t114 = Get(_t112, "R0");
R0_47 = _t114; }
{ V _t115 = Get(_t112, "glue");
glue_48 = _t115; }
{ V _t116 = Get(_t112, "rp");
rp_49 = _t116; }
{ V _t117 = Get(_t112, "RG");
RG_50 = _t117; }
{ V _t118 = Get(_t112, "ell");
ell_51 = _t118; }
{ V _t119 = Get(_t112, "TOP");
TOP_52 = _t119; }
{ V _t120 = Get(_t112, "book");
book_53 = _t120; }
{ V _t121 = Get(_t112, "mug");
mug_54 = _t121; }
{ V _t122 = Get(_t112, "sprig");
sprig_55 = _t122; } }
gmug_56 = Fn((V _arrowThis134, int _argc123, V o_129, V x_130, V y_131, V z_132, V[] _rest124) => {
IC[] _ic139 = _ic;
V i0_135 = default;
V B_136 = default;
V col_133 = default;
col_133 = (_argc123 > 4 ? _rest124[0] : V.Undef);
i0_135 = GetLen(o_129);
Call(mug_54, V.Undef, o_129, x_130, y_131, z_132, col_133);
B_136 = GetK(o_129, i0_135);
{
V i_137 = default;
i_137 = Add(i0_135, ((V)(1D)));
while (true) {
if (!(Lt(i_137, GetLen(o_129)))) break;
SetC(GetK(o_129, i_137), "par", B_136, ref _ic139[16]);
PostInc(ref i_137, 1D);
}
}
return B_136;
return default;
}, 5, "", true);
P2_57 = Fn((V _arrowThis147, int _argc140, V q_146, V _a143, V _a144, V _a145, V[] _rest141) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_146, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_146, 1))).End()));
}, 1, "", true);
n4_58 = Fn((V _arrowThis155, int _argc148, V v_154, V _a151, V _a152, V _a153, V[] _rest149) => {
return ((V)((Round((ToNum(v_154) * 10000D)) / 10000D)));
}, 1, "", true);
face_59 = Fn((V _arrowThis165, int _argc156, V c_162, V nx_163, V nz_164, V _a161, V[] _rest157) => {
MC[] _mc166 = _mc;
IC[] _ic167 = _ic;
return ((V)(((ToNum(GetI(InvokeC(c_162, "p", ref _mc166[0], nx_163, ((V)(0D)), nz_164), 1)) - ToNum(GetI(InvokeC(c_162, "p", ref _mc166[1], ((V)(0D)), ((V)(0D)), ((V)(0D))), 1))) / (ToNum(GetC(c_162, "k", ref _ic167[17])) * ToNum(GetC(X_9, "SA", ref _ic167[18]))))));
}, 3, "", true);
fw_60 = Fn((V _arrowThis177, int _argc168, V p_174, V nx_175, V nz_176, V _a173, V[] _rest169) => {
return ((V)((ToNum(CallT(p_174, V.Undef, (nx_175.IsNullish ? ((V)(0D)) : nx_175), ((V)(0D)), (nz_176.IsNullish ? ((V)(1D)) : nz_176)).Get(1)) - ToNum(CallT(p_174, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)))));
}, 3, "", true);
qd_61 = Fn((V _arrowThis186, int _argc178, V c_184, V P_185, V _a182, V _a183, V[] _rest179) => {
MC[] _mc196 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_185, "map", ref _mc196[3], Fn((V _arrowThis194, int _argc187, V q_193, V _a190, V _a191, V _a192, V[] _rest188) => {
MC[] _mc195 = _mc;
return Call(P2_57, V.Undef, InvokeC(c_184, "p", ref _mc195[2], GetI(q_193, 0), GetI(q_193, 1), GetI(q_193, 2)));
}, 1, "", true)), "join", ref _mc196[4], ((V)("L")))).S("Z").End()));
}, 2, "", true);
fireIn_62 = Fn((V _arrowThis207, int _argc197, V c_203, V id_204, V P_205, V L_206, V[] _rest198) => {
MC[] _mc209 = _mc;
IC[] _ic208 = _ic;
return Lit(ref _sh[0], _ln[0], ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_204).S("\"><path d=\"").V(Call(qd_61, V.Undef, c_203, P_205)).S("\"/></clipPath>").End())), ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#").V(id_204).S(")\">").V(GetC(InvokeC(GetC(RD_8, "H", ref _ic208[19]), "fire", ref _mc209[5], c_203, L_206), "over", ref _ic208[20])).S("</g>").End())));
}, 4, "", true);
slide_63 = Fn((V _arrowThis221, int _argc210, V p_216, V xs_217, V ys_218, V dur_219, V[] _rest211) => {
MC[] _mc244 = _mc;
Tup o0_222 = default;
Tup ex_223 = default;
Tup ey_224 = default;
V T_225 = default;
V kt_220 = default;
kt_220 = (_argc210 > 4 ? _rest211[0] : V.Undef);
o0_222 = CallT(p_216, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
ex_223 = CallT(p_216, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D)));
ey_224 = CallT(p_216, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D)));
T_225 = Fn((V _arrowThis234, int _argc226, V dx_232, V dy_233, V _a230, V _a231, V[] _rest227) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((((ToNum(ex_223.Get(0)) - ToNum(o0_222.Get(0))) * ToNum(dx_232)) + ((ToNum(ey_224.Get(0)) - ToNum(o0_222.Get(0))) * ToNum(dy_233))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((((ToNum(ex_223.Get(1)) - ToNum(o0_222.Get(1))) * ToNum(dx_232)) + ((ToNum(ey_224.Get(1)) - ToNum(o0_222.Get(1))) * ToNum(dy_233))))))).End()));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"").V(InvokeC(InvokeC(xs_217, "map", ref _mc244[6], Fn((V _arrowThis243, int _argc235, V x_241, V i_242, V _a239, V _a240, V[] _rest236) => {
return Call(T_225, V.Undef, x_241, (Truthy(ys_218) ? GetK(ys_218, i_242) : ((V)(0D))));
}, 2, "", true)), "join", ref _mc244[7], ((V)(";")))).S("\" keyTimes=\"").V(kt_220).S("\" dur=\"").V(dur_219).S("s\" calcMode=\"spline\" keySplines=\"").V(InvokeC(Call(rep_45, V.Undef, ((V)((ToNum(GetLen(xs_217)) - 1D))), Fn((V _arrowThis251, int _argc245, V _a247, V _a248, V _a249, V _a250, V[] _rest246) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _mc244[8], ((V)(";")))).S("\" repeatCount=\"indefinite\"/>").End()));
return default;
}, 5, "", true);
AOD_64 = ((V)("<defs><linearGradient id=\"q23aV\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000\" stop-opacity=\"0.55\"/><stop offset=\"0.28\" stop-color=\"#000\" stop-opacity=\"0.16\"/><stop offset=\"0.8\" stop-color=\"#000\" stop-opacity=\"0.06\"/><stop offset=\"1\" stop-color=\"#000\" stop-opacity=\"0.26\"/></linearGradient><linearGradient id=\"q23aH\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000\" stop-opacity=\"0.34\"/><stop offset=\"0.14\" stop-color=\"#000\" stop-opacity=\"0\"/><stop offset=\"0.86\" stop-color=\"#000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000\" stop-opacity=\"0.34\"/></linearGradient></defs>"));
aoSvg_65 = Fn((V _arrowThis260, int _argc252, V p_258, V A_259, V _a256, V _a257, V[] _rest253) => {
MC[] _mc283 = _mc;
V z_261 = default;
V L_262 = default;
if (!(Truthy(A_259))) {
return ((V)(""));
}
{ V _t263 = A_259;
{ V _t264 = ListOf(_t263);
{ V _t265 = GetIdx(_t264, 0D);
z_261 = _t265; }
{ V _t266 = GetIdx(_t264, 1D);
L_262 = _t266; }
} }
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_36, V.Undef, p_258, Arr(((V)(0D)), ((V)(0D)), z_261), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\">").V(AOD_64).V(InvokeC(InvokeC(L_262, "map", ref _mc283[9], Fn((V _arrowThis282, int _argc267, V _a269, V _a270, V _a271, V _a272, V[] _rest268) => {
V a_275 = default;
V b_277 = default;
V c_279 = default;
V d_281 = default;
{ V _t273 = ListOf(_a269);
{ V _t274 = GetIdx(_t273, 0D);
a_275 = _t274; }
{ V _t276 = GetIdx(_t273, 1D);
b_277 = _t276; }
{ V _t278 = GetIdx(_t273, 2D);
c_279 = _t278; }
{ V _t280 = GetIdx(_t273, 3D);
d_281 = _t280; }
}
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(a_275).S("\" y=\"").N((-ToNum(d_281))).S("\" width=\"").N((ToNum(b_277) - ToNum(a_275))).S("\" height=\"").N((ToNum(d_281) - ToNum(c_279))).S("\" fill=\"url(#q23aV)\"/><rect x=\"").V(a_275).S("\" y=\"").N((-ToNum(d_281))).S("\" width=\"").N((ToNum(b_277) - ToNum(a_275))).S("\" height=\"").N((ToNum(d_281) - ToNum(c_279))).S("\" fill=\"url(#q23aH)\"/>").End()));
}, 1, "", true)), "join", ref _mc283[10], ((V)("")))).S("</g>").End()));
return default;
}, 2, "", true);
backL_66 = FnTup((V _arrowThis292, int _argc284, V fn_290, V A_291, V _a288, V _a289, V[] _rest285) => {
return new Tup(Lit(ref _sh[1], _ln[1], ((V)(1D)), fn_290, Fn((V _arrowThis301, int _argc293, V p_299, V s_300, V _a297, V _a298, V[] _rest294) => {
return (GeN(Call(fw_60, V.Undef, p_299), 0D) ? Add(s_300, Call(aoSvg_65, V.Undef, p_299, A_291)) : ((V)("")));
}, 2, "wrap", true)), Lit(ref _sh[2], _ln[2], fn_290, Fn((V _arrowThis310, int _argc302, V p_308, V s_309, V _a306, V _a307, V[] _rest303) => {
return (LtN(Call(fw_60, V.Undef, p_308), 0D) ? s_309 : ((V)("")));
}, 2, "wrap", true)));
}, 2, "", true);
sway_67 = Fn((V _arrowThis320, int _argc311, V q_317, V a_318, V d_319, V _a316, V[] _rest312) => {
MC[] _mc329 = _mc;
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"").V(InvokeC(InvokeC(Arr(((V)(0D)), a_318, ((V)(0D)), ((V)(((-ToNum(a_318)) * 0.8))), ((V)(0D))), "map", ref _mc329[11], Fn((V _arrowThis328, int _argc321, V v_327, V _a324, V _a325, V _a326, V[] _rest322) => {
return ((V)(JsStrBuf.Begin().V(v_327).S(" ").V(Call(P2_57, V.Undef, q_317)).End()));
}, 1, "", true)), "join", ref _mc329[12], ((V)(";")))).S("\" dur=\"").V(d_319).S("s\" calcMode=\"spline\" keyTimes=\"0;0.25;0.5;0.75;1\" keySplines=\"0.45 0 0.55 1;0.45 0 0.55 1;0.45 0 0.55 1;0.45 0 0.55 1\" repeatCount=\"indefinite\"/>").End()));
}, 3, "", true);
BC_68 = Arr(((V)("#7f2030")), ((V)("#1f4f3e")), ((V)("#2b3f7a")), ((V)("#c99a2e")), ((V)("#5a2a5e")), ((V)("#e9dfcc")), ((V)("#3a2a22")), ((V)("#a8592b")), ((V)("#2c2d31")), ((V)("#6b8fb8")), ((V)("#9fb58c")), ((V)("#d9483b")), ((V)("#d8b4a0")), ((V)("#4a6a5a")));
deco_69 = Fn((V _arrowThis343, int _argc330, V o_336, V on_337, V R_338, V x_339, V[] _rest331) => {
MC[] _mc347 = _mc;
double t_344 = 0;
V y_340 = default;
V z_341 = default;
V hm_342 = default;
y_340 = (_argc330 > 4 ? _rest331[0] : V.Undef);
z_341 = (_argc330 > 5 ? _rest331[1] : V.Undef);
hm_342 = (_argc330 > 6 ? _rest331[2] : V.Undef);
t_344 = System.Math.Floor((ToNum(Call(R_338, V.Undef)) * 5D));
if ((t_344 == 0D)) {
double r_345 = 0;
double h_346 = 0;
r_345 = 3.4;
h_346 = Min((ToNum(hm_342) * 0.7), 15D);
PushC(o_336, ref _mc347[13], Call(cyl_12, V.Undef, Add(Add(x_339, ((V)(r_345))), ((V)(0.5))), y_340, z_341, ((V)(r_345)), ((V)(h_346)), GetIdx(Arr(((V)("#e9e4da")), ((V)("#3f6a8a")), ((V)("#c8693f")), ((V)("#2c2d31")), ((V)("#9fb58c"))), System.Math.Floor((ToNum(Call(R_338, V.Undef)) * 5D))), Lit(ref _sh[3], _ln[3], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.66))), Arr(((V)((h_346 * 0.4))), ((V)(0D)), ((V)(1D))), Arr(((V)((h_346 * 0.82))), ((V)(0D)), ((V)(0.5))), Arr(((V)(h_346)), ((V)(0D)), ((V)(0.6)))))));
return ((V)(((2D * r_345) + 1D)));
}
if ((t_344 == 1D)) {
PushC(o_336, ref _mc347[14], Call(cyl_12, V.Undef, Add(x_339, ((V)(4.5))), y_340, z_341, ((V)(3.8)), ((V)(5D)), ((V)("#d86a4a")), Lit(ref _sh[4], _ln[4], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D)))))));
Call(sprig_55, V.Undef, o_336, Add(x_339, ((V)(4.5))), Add(y_340, ((V)(5D))), z_341, R_338, V.Null, ((V)(6D)));
return ((V)(9D));
}
if ((t_344 == 2D)) {
double h_348 = 0;
V pv_349 = default;
V F_350 = default;
h_348 = Min((ToNum(hm_342) * 0.55), 12D);
pv_349 = Arr(Add(x_339, ((V)(5D))), y_340, ((V)((ToNum(z_341) - 2.4))));
F_350 = Call(tilt_30, V.Undef, Call(box_11, V.Undef, Add(x_339, ((V)(5D))), y_340, ((V)((ToNum(z_341) - 3D))), ((V)(10D)), ((V)(h_348)), ((V)(1.2)), ((V)("#2c2d31")), Call(W__39, V.Undef, Lit(ref _sh[5], _ln[5], ((V)(0.4))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.08))), pv_349);
PushC(o_336, ref _mc347[15], F_350);
Call(on_337, V.Undef, F_350, Arr(Call(tilt_30, V.Undef, Call(box_11, V.Undef, Add(x_339, ((V)(5D))), Add(y_340, ((V)(1.4))), ((V)((ToNum(z_341) - 2.35))), ((V)(7D)), ((V)((h_348 - 2.8))), ((V)(0.1)), GetIdx(Arr(((V)("#9fc4d9")), ((V)("#e8c9a0")), ((V)("#b9d6a8"))), System.Math.Floor((ToNum(Call(R_338, V.Undef)) * 3D))), Lit(ref _sh[6], _ln[6], ((V)(0.2)), ((V)(1D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.08))), pv_349)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return ((V)(10D));
}
if ((t_344 == 3D)) {
V G_351 = default;
G_351 = Call(ball_13, V.Undef, Add(x_339, ((V)(4.5))), Add(y_340, ((V)(7.4))), z_341, ((V)(4.4)), ((V)("#4f86b8")), Lit(ref _sh[7], _ln[7], ((V)(6D)), ((V)(14D)), ((V)(1D))));
InvokeC(o_336, "push", ref _mc347[16], Call(cyl_12, V.Undef, Add(x_339, ((V)(4.5))), y_340, z_341, ((V)(3D)), ((V)(1.2)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[8], _ln[8], ((V)(12D))))), Call(rod_33, V.Undef, Arr(Add(x_339, ((V)(4.5))), Add(y_340, ((V)(1.2))), z_341), Arr(Add(x_339, ((V)(4.5))), Add(y_340, ((V)(3D))), z_341), ((V)(0.5)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[9], _ln[9], ((V)(6D))))), G_351);
Call(Call(glue_48, V.Undef, o_336), V.Undef, G_351, InvokeC(Arr(Call(band_46, V.Undef, Add(x_339, ((V)(4.5))), Add(y_340, ((V)(7D))), z_341, ((V)(4.45)), ((V)(0.7)), GOLD_27, Call(M__40, V.Undef, Lit(ref _sh[11], _ln[11], ((V)(20D)))))), "concat", ref _mc347[18], InvokeC(Arr(Arr(((V)((-1.6))), ((V)(1.4))), Arr(((V)(1.8)), ((V)((-0.6))))), "map", ref _mc347[17], Fn((V _arrowThis363, int _argc352, V _a354, V _a355, V _a356, V _a357, V[] _rest353) => {
V dx_360 = default;
V dy_362 = default;
{ V _t358 = ListOf(_a354);
{ V _t359 = GetIdx(_t358, 0D);
dx_360 = _t359; }
{ V _t361 = GetIdx(_t358, 1D);
dy_362 = _t361; }
}
return Call(ball_13, V.Undef, Add(Add(x_339, ((V)(4.5))), dx_360), Add(Add(y_340, ((V)(7.4))), dy_362), Add(z_341, ((V)(3.6))), ((V)(1.7)), ((V)("#7fb25a")), Lit(ref _sh[10], _ln[10], ((V)(0.35)), ((V)(3D)), ((V)(8D)), ((V)(1D))));
}, 1, "", true))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return ((V)(9D));
}
InvokeC(o_336, "push", ref _mc347[19], Call(box_11, V.Undef, Add(x_339, ((V)(3.5))), y_340, z_341, ((V)(7D)), ((V)(3D)), ((V)(7D)), ((V)("#2c2d31")), Call(M__40, V.Undef, Lit(ref _sh[12], _ln[12], ((V)(0.6))))), Call(ball_13, V.Undef, Add(x_339, ((V)(3.5))), Add(y_340, ((V)(6.4))), z_341, ((V)(3.4)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[13], _ln[13], ((V)(5D)), ((V)(12D)), ((V)(1D))))));
return ((V)(7D));
return default;
}, 7, "", true);
spine_70 = Fn((V _arrowThis379, int _argc364, V on_370, V B_371, V R_372, V cx_373, V[] _rest365) => {
MC[] _mc382 = _mc;
double s_380 = 0;
V L_381 = default;
V y_374 = default;
V zf_375 = default;
V w_376 = default;
V h_377 = default;
V col_378 = default;
y_374 = (_argc364 > 4 ? _rest365[0] : V.Undef);
zf_375 = (_argc364 > 5 ? _rest365[1] : V.Undef);
w_376 = (_argc364 > 6 ? _rest365[2] : V.Undef);
h_377 = (_argc364 > 7 ? _rest365[3] : V.Undef);
col_378 = (_argc364 > 8 ? _rest365[4] : V.Undef);
s_380 = System.Math.Floor((ToNum(Call(R_372, V.Undef)) * 5D));
L_381 = Arr(Call(box_11, V.Undef, cx_373, ((V)((ToNum(Add(y_374, h_377)) - 0.55))), zf_375, ((V)((ToNum(w_376) - 0.1))), ((V)(0.55)), ((V)(0.1)), Call(shade_21, V.Undef, col_378, ((V)(0.68))), Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(1D)))), Call(box_11, V.Undef, cx_373, y_374, zf_375, ((V)((ToNum(w_376) - 0.1))), ((V)(0.45)), ((V)(0.1)), Call(shade_21, V.Undef, col_378, ((V)(0.72))), Lit(ref _sh[15], _ln[15], ((V)(0D)), ((V)(1D)))));
if ((s_380 == 0D)) {
InvokeC(L_381, "push", ref _mc382[20], Call(box_11, V.Undef, cx_373, Add(y_374, ((V)((ToNum(h_377) * 0.8)))), zf_375, ((V)((ToNum(w_376) * 0.82))), ((V)(0.7)), ((V)(0.1)), GOLD_27, Call(M__40, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(0D)), ((V)(1D))))), Call(box_11, V.Undef, cx_373, Add(y_374, ((V)((ToNum(h_377) * 0.14)))), zf_375, ((V)((ToNum(w_376) * 0.82))), ((V)(0.5)), ((V)(0.1)), GOLD_27, Call(M__40, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(0D)), ((V)(1D))))), Call(box_11, V.Undef, cx_373, Add(y_374, ((V)((ToNum(h_377) * 0.5)))), zf_375, ((V)((ToNum(w_376) * 0.36))), ((V)((ToNum(h_377) * 0.16))), ((V)(0.1)), Call(shade_21, V.Undef, GOLD_27, ((V)(0.9))), Call(M__40, V.Undef, Lit(ref _sh[18], _ln[18], ((V)(0D)), ((V)(1D))))));
} else {
if ((s_380 == 1D)) {
V ly_383 = default;
ly_383 = Add(y_374, ((V)((ToNum(h_377) * 0.52))));
InvokeC(L_381, "push", ref _mc382[21], Call(box_11, V.Undef, cx_373, ly_383, zf_375, ((V)((ToNum(w_376) * 0.8))), ((V)((ToNum(h_377) * 0.22))), ((V)(0.1)), ((V)("#f2ead8")), Lit(ref _sh[19], _ln[19], ((V)(0.2)), ((V)(1D)))), Call(box_11, V.Undef, cx_373, Add(ly_383, ((V)((ToNum(h_377) * 0.15)))), zf_375, ((V)((ToNum(w_376) * 0.5))), ((V)(0.35)), ((V)(0.1)), ((V)("#3a2a22")), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)(1D)))), Call(box_11, V.Undef, cx_373, Add(ly_383, ((V)((ToNum(h_377) * 0.07)))), zf_375, ((V)((ToNum(w_376) * 0.6))), ((V)(0.35)), ((V)(0.1)), ((V)("#3a2a22")), Lit(ref _sh[21], _ln[21], ((V)(0D)), ((V)(1D)))));
} else {
if ((s_380 == 2D)) {
InvokeC(L_381, "push", ref _mc382[22], Call(box_11, V.Undef, cx_373, Add(y_374, ((V)(0.45))), zf_375, ((V)((ToNum(w_376) - 0.1))), ((V)((ToNum(h_377) * 0.3))), ((V)(0.1)), GetIdx(Arr(((V)("#f2ead8")), ((V)("#2c2d31")), ((V)("#c99a2e")), ((V)("#7f2030"))), System.Math.Floor((ToNum(Call(R_372, V.Undef)) * 4D))), Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(1D)))), Call(box_11, V.Undef, cx_373, Add(y_374, ((V)((ToNum(h_377) * 0.66)))), zf_375, ((V)((ToNum(w_376) * 0.7))), ((V)((ToNum(h_377) * 0.06))), ((V)(0.1)), ((V)("#ffffff")), Lit(ref _sh[23], _ln[23], ((V)(0D)), ((V)(1D)), ((V)(0.7)))));
} else {
if ((s_380 == 3D)) {
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis391, int _argc384, V i_390, V _a387, V _a388, V _a389, V[] _rest385) => {
MC[] _mc392 = _mc;
return PushC(L_381, ref _mc392[23], Call(box_11, V.Undef, cx_373, Add(y_374, ((V)((ToNum(h_377) * (0.74 + (ToNum(i_390) * 0.05)))))), zf_375, ((V)((ToNum(w_376) * 0.8))), ((V)(0.25)), ((V)(0.1)), GOLD_27, Call(M__40, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(1D))))));
}, 1, "", true));
} else {
InvokeC(L_381, "push", ref _mc382[24], Call(box_11, V.Undef, cx_373, Add(y_374, ((V)((ToNum(h_377) * 0.25)))), zf_375, ((V)((ToNum(w_376) * 0.8))), ((V)((ToNum(h_377) * 0.5))), ((V)(0.1)), Call(shade_21, V.Undef, col_378, ((V)(1.22))), Lit(ref _sh[25], _ln[25], ((V)(0.3)), ((V)(1D)))), Call(box_11, V.Undef, cx_373, Add(y_374, ((V)((ToNum(h_377) * 0.5)))), zf_375, ((V)((ToNum(w_376) * 0.5))), ((V)(0.4)), ((V)(0.1)), Call(shade_21, V.Undef, col_378, ((V)(0.6))), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(1D)))));
}
}
}
}
Call(on_370, V.Undef, B_371, L_381, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 9, "", true);
bk_71 = Fn((V _arrowThis410, int _argc393, V o_399, V on_400, V R_401, V x0_402, V[] _rest394) => {
MC[] _mc436 = _mc;
IC[] _ic437 = _ic;
V x_411 = default;
V x1_403 = default;
V y_404 = default;
V zb_405 = default;
V dm_406 = default;
V hm_407 = default;
V dc_408 = default;
V sh_409 = default;
x1_403 = (_argc393 > 4 ? _rest394[0] : V.Undef);
y_404 = (_argc393 > 5 ? _rest394[1] : V.Undef);
zb_405 = (_argc393 > 6 ? _rest394[2] : V.Undef);
dm_406 = (_argc393 > 7 ? _rest394[3] : V.Undef);
hm_407 = (_argc393 > 8 ? _rest394[4] : V.Undef);
dc_408 = (_argc393 > 9 ? _rest394[5] : V.Undef);
sh_409 = (_argc393 > 10 ? _rest394[6] : V.Undef);
x_411 = Add(x0_402, ((V)(0.3)));
if (Truthy(sh_409)) {
Call(on_400, V.Undef, sh_409, Arr(Call(box_11, V.Undef, ((V)((ToNum(Add(x0_402, x1_403)) / 2D))), Add(y_404, ((V)(0.03))), Add(Add(zb_405, dm_406), ((V)(0.6))), ((V)(((ToNum(x1_403) - ToNum(x0_402)) - 1D))), ((V)(0.05)), ((V)(2.4)), ((V)("#000000")), Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)(1D)), ((V)(0.16)))), Call(box_11, V.Undef, ((V)((ToNum(Add(x0_402, x1_403)) / 2D))), Add(y_404, ((V)(0.03))), Add(zb_405, ((V)(2D))), ((V)(((ToNum(x1_403) - ToNum(x0_402)) - 1D))), ((V)(0.05)), ((V)(4D)), ((V)("#000000")), Lit(ref _sh[28], _ln[28], ((V)(0D)), ((V)(1D)), ((V)(0.22))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
}
while (LtN(x_411, (ToNum(x1_403) - 2.4))) {
V k_412 = default;
double room_413 = 0;
double w_414 = 0;
double h_415 = 0;
double d_416 = 0;
V B_417 = default;
k_412 = Call(R_401, V.Undef);
room_413 = ((ToNum(x1_403) - ToNum(x_411)) - 0.3);
if (Truthy(((dc_408 is var _t418 && !Truthy(_t418) ? _t418 : (LtN(k_412, 0.12) ? V.True : V.False)) is var _t419 && !Truthy(_t419) ? _t419 : ((room_413 > 11D) ? V.True : V.False)))) {
x_411 = Add(x_411, Add(Call(dc_408, V.Undef, o_399, on_400, R_401, x_411, y_404, Add(zb_405, ((V)((ToNum(dm_406) / 2D)))), hm_407), ((V)(0.8))));
continue;
}
if ((LtN(k_412, 0.24) && (room_413 > 13D))) {
double w_420 = 0;
V yy_421 = default;
w_420 = (10D + (ToNum(Call(R_401, V.Undef)) * 2.6));
yy_421 = y_404;
Call(rep_45, V.Undef, ((V)((2D + System.Math.Floor((ToNum(Call(R_401, V.Undef)) * 3D))))), Fn((V _arrowThis429, int _argc422, V j_428, V _a425, V _a426, V _a427, V[] _rest423) => {
MC[] _mc435 = _mc;
double t_430 = 0;
double ww_431 = 0;
double dd_432 = 0;
double cx_433 = 0;
V B_434 = default;
t_430 = (1.8 + (ToNum(Call(R_401, V.Undef)) * 1.4));
ww_431 = (w_420 - (ToNum(j_428) * 0.9));
dd_432 = ((ToNum(dm_406) - 2D) - (ToNum(j_428) * 0.8));
cx_433 = (ToNum(Add(x_411, ((V)((w_420 / 2D))))) - (ToNum(j_428) * 0.2));
B_434 = Call(box_11, V.Undef, ((V)(cx_433)), yy_421, Add(zb_405, ((V)((ToNum(dm_406) / 2D)))), ((V)(ww_431)), ((V)(t_430)), ((V)(dd_432)), GetIdx(BC_68, System.Math.Floor((ToNum(Call(R_401, V.Undef)) * ToNum(GetLen(BC_68))))), Lit(ref _sh[29], _ln[29], ((V)(0.4)), ((V)("fab"))));
PushC(o_399, ref _mc435[25], B_434);
Call(on_400, V.Undef, B_434, Arr(Call(box_11, V.Undef, ((V)(cx_433)), Add(yy_421, ((V)(0.3))), Add(Add(Add(zb_405, ((V)((ToNum(dm_406) / 2D)))), ((V)((dd_432 / 2D)))), ((V)(0.05))), ((V)((ww_431 - 1.2))), ((V)((t_430 - 0.6))), ((V)(0.1)), ((V)("#f2ead8")), Lit(ref _sh[30], _ln[30], ((V)(0D)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(cx_433)), Add(yy_421, ((V)((t_430 * 0.45)))), Add(Add(Add(zb_405, ((V)((ToNum(dm_406) / 2D)))), ((V)((dd_432 / 2D)))), ((V)(0.07))), ((V)((ww_431 - 1.4))), ((V)(0.12)), ((V)(0.05)), ((V)("#d8ccb2")), Lit(ref _sh[31], _ln[31], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
yy_421 = Add(yy_421, ((V)(t_430)));
return default;
}, 1, "", true));
x_411 = Add(x_411, ((V)((w_420 + 0.8))));
continue;
}
w_414 = (2.2 + (ToNum(Call(R_401, V.Undef)) * 2.6));
h_415 = (ToNum(hm_407) * (0.62 + (ToNum(Call(R_401, V.Undef)) * 0.34)));
d_416 = (ToNum(dm_406) - (ToNum(Call(R_401, V.Undef)) * 3D));
B_417 = Call(box_11, V.Undef, Add(x_411, ((V)((w_414 / 2D)))), y_404, Add(zb_405, ((V)((d_416 / 2D)))), ((V)(w_414)), ((V)(h_415)), ((V)(d_416)), GetIdx(BC_68, System.Math.Floor((ToNum(Call(R_401, V.Undef)) * ToNum(GetLen(BC_68))))), Lit(ref _sh[32], _ln[32], ((V)(0.4)), ((V)("fab"))));
PushC(o_399, ref _mc436[26], B_417);
Call(spine_70, V.Undef, on_400, B_417, R_401, Add(x_411, ((V)((w_414 / 2D)))), y_404, Add(Add(zb_405, ((V)(d_416))), ((V)(0.05))), ((V)(w_414)), ((V)(h_415)), GetC(B_417, "col", ref _ic437[21]));
Call(on_400, V.Undef, B_417, Arr(Call(box_11, V.Undef, Add(x_411, ((V)((w_414 / 2D)))), Add(Add(y_404, ((V)(h_415))), ((V)(0.02))), ((V)((ToNum(Add(zb_405, ((V)((d_416 / 2D))))) - 0.3))), ((V)((w_414 - 0.5))), ((V)(0.06)), ((V)((d_416 - 1D))), ((V)("#efe4cc")), Lit(ref _sh[33], _ln[33], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
x_411 = Add(x_411, ((V)((w_414 + 0.25))));
}
return default;
}, 11, "", true);
SetC(N_25, "cube23", Fn((V _arrowThis445, int _argc438, V S_444, V _a441, V _a442, V _a443, V[] _rest439) => {
V PB_446 = default;
V CORE_447 = default;
V HB_448 = default;
double W_449 = 0;
double T_450 = 0;
double C_451 = 0;
double H_452 = 0;
double D_453 = 0;
V piv_454 = default;
V RL_455 = default;
PB_446 = ((V)("#ece6d8"));
CORE_447 = ((V)("#b99a6c"));
HB_448 = ((V)("#7a5a3c"));
W_449 = 40D;
T_450 = 1.8;
C_451 = 36D;
H_452 = ((3D * C_451) + (4D * T_450));
D_453 = 30D;
piv_454 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
RL_455 = Fn((V _arrowThis463, int _argc456, V v_462, V _a459, V _a460, V _a461, V[] _rest457) => {
return v_462;
}, 1, "", true);
return Lit(ref _sh[60], _ln[60], ((V)((W_449 + 10D))), ((V)((D_453 + 6D))), ((V)(H_452)), ((V)(24D)), Fn((V _arrowThis470, int _argc464, V _a466, V _a467, V _a468, V _a469, V[] _rest465) => {
MC[] _mc483 = _mc;
V o_471 = default;
V on_472 = default;
V R_473 = default;
V SL_474 = default;
V SR_475 = default;
V SH_476 = default;
V BIN_477 = default;
double y1_478 = 0;
V LB_479 = default;
double y2_480 = 0;
V JAR_481 = default;
V MG_482 = default;
o_471 = Arr();
on_472 = Call(glue_48, V.Undef, o_471);
R_473 = Call(R0_47, V.Undef, ((V)("cube")));
SL_474 = Call(box_11, V.Undef, ((V)((-((W_449 / 2D) - (T_450 / 2D))))), ((V)(0D)), ((V)(0.3)), ((V)(T_450)), ((V)(H_452)), ((V)((D_453 - 0.6))), PB_446, Call(PL_42, V.Undef, Lit(ref _sh[34], _ln[34], ((V)(0.3)))));
SR_475 = Call(box_11, V.Undef, ((V)(((W_449 / 2D) - (T_450 / 2D)))), ((V)(0D)), ((V)(0.3)), ((V)(T_450)), ((V)(H_452)), ((V)((D_453 - 0.6))), PB_446, Call(PL_42, V.Undef, Lit(ref _sh[35], _ln[35], ((V)(0.3)))));
InvokeC(o_471, "push", ref _mc483[27], SL_474, SR_475);
InvokeC(Arr(SL_474, SR_475), "forEach", ref _mc483[28], Fn((V _arrowThis492, int _argc484, V P_490, V i_491, V _a488, V _a489, V[] _rest485) => {
return Call(on_472, V.Undef, P_490, Arr(Call(box_11, V.Undef, ((V)(((Truthy(i_491) ? 1D : (-1D)) * ((W_449 / 2D) - (T_450 / 2D))))), ((V)(0D)), ((V)(0.3)), ((V)((T_450 + 0.12))), ((V)(4.4)), ((V)((D_453 - 0.48))), ((V)("#d9ccb0")), Call(PL_42, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(0.3)), ((V)(1D)))))));
}, 2, "", true));
SH_476 = Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis500, int _argc493, V i_499, V _a496, V _a497, V _a498, V[] _rest494) => {
return Call(box_11, V.Undef, ((V)(0D)), ((V)((ToNum(i_499) * (C_451 + T_450)))), ((V)(0.4)), ((V)((W_449 - (2D * T_450)))), ((V)(T_450)), ((V)((D_453 - 0.8))), PB_446, Call(PL_42, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(0.2)))));
}, 1, "", true));
InvokeC(SH_476, "forEach", ref _mc483[30], Fn((V _arrowThis508, int _argc501, V s_507, V _a504, V _a505, V _a506, V[] _rest502) => {
MC[] _mc509 = _mc;
return PushC(o_471, ref _mc509[29], s_507);
}, 1, "", true));
Call(on_472, V.Undef, GetI(SH_476, 1), Arr(Call(box_11, V.Undef, ((V)((((W_449 / 2D) - T_450) - 2.6))), ((V)((C_451 + T_450))), ((V)(((D_453 / 2D) + 0.05))), ((V)(4.4)), ((V)(T_450)), ((V)(0.1)), CORE_447, Lit(ref _sh[38], _ln[38], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_472, V.Undef, GetI(SH_476, 1), Call(pipe_34, V.Undef, Arr(Arr(((V)((((W_449 / 2D) - T_450) - 4.8))), ((V)((C_451 + (2D * T_450)))), ((V)(((D_453 / 2D) - 0.1)))), Arr(((V)((((W_449 / 2D) - T_450) - 6.4))), ((V)(((C_451 + (2D * T_450)) + 1.4))), ((V)(((D_453 / 2D) + 1.4)))), Arr(((V)((((W_449 / 2D) - T_450) - 7.2))), ((V)(((C_451 + (2D * T_450)) + 3.2))), ((V)(((D_453 / 2D) + 1D))))), ((V)(0.28)), ((V)("#f6f2ea")), Call(PL_42, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(4D)), ((V)(1D))))));
Call(on_472, V.Undef, GetI(SH_476, 3), Arr(Call(box_11, V.Undef, ((V)((((-W_449) / 2D) + 6D))), ((V)((H_452 + 0.02))), ((V)(6D)), ((V)(6D)), ((V)(0.06)), ((V)(4D)), CORE_447, Lit(ref _sh[40], _ln[40], ((V)(1D)), ((V)(1D)), ((V)(0.55))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
BIN_477 = Call(box_11, V.Undef, ((V)(0D)), ((V)(T_450)), ((V)(1.6)), ((V)((C_451 - 2D))), ((V)((C_451 - 4D))), ((V)((D_453 - 6D))), ((V)("#8d9096")), Call(F__41, V.Undef, Lit(ref _sh[41], _ln[41], ((V)(2D)))));
PushC(o_471, ref _mc483[31], BIN_477);
Call(on_472, V.Undef, BIN_477, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(((T_450 + C_451) - 13D))), ((V)(13.65)), ((V)(10D)), ((V)(3.6)), ((V)(0.1)), ((V)("#3a3c40")), Lit(ref _sh[42], _ln[42], ((V)(1.6)), ((V)(1D)))), Call(box_11, V.Undef, ((V)((-10D))), ((V)((T_450 + 6D))), ((V)(13.65)), ((V)(7D)), ((V)(4D)), ((V)(0.1)), ((V)("#f2efe6")), Lit(ref _sh[43], _ln[43], ((V)(0.4)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_472, V.Undef, BIN_477, Arr(Call(box_11, V.Undef, ((V)(9D)), ((V)(((T_450 + C_451) - 4D))), ((V)(7D)), ((V)(4.4)), ((V)(1.2)), ((V)(9D)), ((V)("#e86f5a")), Call(F__41, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(0.6))))), Call(box_11, V.Undef, ((V)(9D)), ((V)(((T_450 + C_451) - 12.4))), ((V)(14.3)), ((V)(4.4)), ((V)(9.6)), ((V)(1.2)), ((V)("#e86f5a")), Call(F__41, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(0.6))))), Call(box_11, V.Undef, ((V)(9D)), ((V)(((T_450 + C_451) - 9D))), ((V)(14.95)), ((V)(4.5)), ((V)(1.2)), ((V)(0.1)), ((V)("#f2efe6")), Lit(ref _sh[46], _ln[46], ((V)(0D)), ((V)(1D))))));
y1_478 = (C_451 + (2D * T_450));
Call(bk_71, V.Undef, o_471, on_472, R_473, ((V)((((-W_449) / 2D) + T_450))), ((V)(10D)), ((V)(y1_478)), ((V)((((-D_453) / 2D) + 0.8))), ((V)(20D)), ((V)(26D)), V.Null, GetI(SH_476, 1));
InvokeC(Arr(SL_474, SR_475), "forEach", ref _mc483[33], Fn((V _arrowThis518, int _argc510, V P_516, V i_517, V _a514, V _a515, V[] _rest511) => {
MC[] _mc528 = _mc;
double xf_519 = 0;
xf_519 = ((Truthy(i_517) ? 1D : (-1D)) * ((W_449 / 2D) - T_450));
Call(on_472, V.Undef, P_516, InvokeC(Arr(((V)(1D)), ((V)(2D))), "map", ref _mc528[32], Fn((V _arrowThis527, int _argc520, V k_526, V _a523, V _a524, V _a525, V[] _rest521) => {
return Call(solid_20, V.Undef, Lit(ref _sh[47], _ln[47], ((V)("x")), ((V)("el")), Arr(((V)(10D)), ((V)(((ToNum(k_526) * (C_451 + T_450)) + (T_450 / 2D))))), ((V)(1.1)), ((V)(1.1)), ((V)(10D)), (Truthy(i_517) ? Arr(Arr(((V)((xf_519 - 0.12))), ((V)(0D))), Arr(((V)(xf_519)), ((V)(0D)))) : Arr(Arr(((V)(xf_519)), ((V)(0D))), Arr(((V)((xf_519 + 0.12))), ((V)(0D))))), ((V)("#c9ced3")), ((V)("metal")), ((V)(1D))));
}, 1, "", true)), Arr(((V)((Truthy(i_517) ? (-1D) : 1D))), ((V)(0D)), ((V)(0D))));
return default;
}, 2, "", true));
LB_479 = Call(box_11, V.Undef, ((V)(12.3)), ((V)(y1_478)), ((V)((-2D))), ((V)(2.6)), ((V)(24D)), ((V)(18D)), ((V)("#2b3f7a")), Lit(ref _sh[48], _ln[48], ((V)(0.4)), ((V)("fab"))));
Call(tilt_30, V.Undef, LB_479, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)((-0.18))), Arr(((V)(13.6)), ((V)(y1_478)), ((V)((-2D)))));
PushC(o_471, ref _mc483[34], LB_479);
y2_480 = ((2D * (C_451 + T_450)) + T_450);
InvokeC(Arr(Arr(((V)("#d9483b")), ((V)(24D)), ((V)(4.2))), Arr(((V)("#3f7fc8")), ((V)(22.6)), ((V)(3.4))), Arr(((V)("#f2c14a")), ((V)(21D)), ((V)(3D)))), "reduce", ref _mc483[36], Fn((V _arrowThis544, int _argc529, V yy_535, V _a532, V i_536, V _a534, V[] _rest530) => {
MC[] _mc546 = _mc;
V G_545 = default;
V col_539 = default;
V w_541 = default;
V h_543 = default;
{ V _t537 = ListOf(_a532);
{ V _t538 = GetIdx(_t537, 0D);
col_539 = _t538; }
{ V _t540 = GetIdx(_t537, 1D);
w_541 = _t540; }
{ V _t542 = GetIdx(_t537, 2D);
h_543 = _t542; }
}
G_545 = Call(box_11, V.Undef, ((V)(((-5D) + (ToNum(i_536) * 0.6)))), yy_535, ((V)((-1D))), w_541, h_543, ((V)((22D - ToNum(i_536)))), col_539, Call(PL_42, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(0.5)))));
PushC(o_471, ref _mc546[35], G_545);
Call(on_472, V.Undef, G_545, Arr(Call(box_11, V.Undef, ((V)(((-5D) + (ToNum(i_536) * 0.6)))), Add(yy_535, ((V)((ToNum(h_543) * 0.5)))), ((V)((((-1D) + ((22D - ToNum(i_536)) / 2D)) + 0.05))), ((V)((ToNum(w_541) - 3D))), ((V)((ToNum(h_543) * 0.36))), ((V)(0.1)), ((V)("#ffffff")), Lit(ref _sh[50], _ln[50], ((V)(0.2)), ((V)(1D)), ((V)(0.8))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return Add(yy_535, h_543);
return default;
}, 3, "", true), ((V)(y2_480)));
JAR_481 = Call(cyl_12, V.Undef, ((V)(12D)), ((V)(y2_480)), ((V)((-2D))), ((V)(4D)), ((V)(11D)), ((V)("#dff2f8")), Lit(ref _sh[51], _ln[51], ((V)(14D)), ((V)(0.42)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.92))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.7))))));
PushC(o_471, ref _mc483[37], JAR_481);
Call(on_472, V.Undef, JAR_481, Arr(Call(cyl_12, V.Undef, ((V)(12D)), ((V)((y2_480 + 0.2))), ((V)((-2D))), ((V)(3.6)), ((V)(4.6)), ((V)("#d4a548")), Call(M__40, V.Undef, Lit(ref _sh[52], _ln[52], ((V)(14D))))), Call(cyl_12, V.Undef, ((V)(12D)), ((V)((y2_480 + 11D))), ((V)((-2D))), ((V)(3D)), ((V)(1.4)), ((V)("#6a6e74")), Call(M__40, V.Undef, Lit(ref _sh[53], _ln[53], ((V)(12D)))))));
MG_482 = Call(gmug_56, V.Undef, o_471, ((V)((-9D))), ((V)(H_452)), ((V)(2D)), ((V)("#4f9a4a")));
InvokeC(Arr(Arr(((V)("#e86f5a")), ((V)((-1.2))), ((V)(0.6))), Arr(((V)("#2b3f7a")), ((V)(0.8)), ((V)((-0.8)))), Arr(((V)("#f2c14a")), ((V)(0D)), ((V)(1D)))), "forEach", ref _mc483[38], Fn((V _arrowThis560, int _argc547, V _a549, V _a550, V _a551, V _a552, V[] _rest548) => {
V col_555 = default;
V dx_557 = default;
V dz_559 = default;
{ V _t553 = ListOf(_a549);
{ V _t554 = GetIdx(_t553, 0D);
col_555 = _t554; }
{ V _t556 = GetIdx(_t553, 1D);
dx_557 = _t556; }
{ V _t558 = GetIdx(_t553, 2D);
dz_559 = _t558; }
}
return Call(Call(glue_48, V.Undef, o_471), V.Undef, MG_482, Arr(Call(rod_33, V.Undef, Arr(Add(((V)((-9D))), dx_557), ((V)((H_452 + 6.4))), Add(((V)(2D)), dz_559)), Arr(((V)(((-9D) + (ToNum(dx_557) * 1.6)))), ((V)((H_452 + 13D))), ((V)((2D + (ToNum(dz_559) * 1.6))))), ((V)(0.35)), col_555, Call(PL_42, V.Undef, Lit(ref _sh[54], _ln[54], ((V)(5D)))))));
}, 1, "", true));
InvokeC(o_471, "push", ref _mc483[39], Call(ball_13, V.Undef, ((V)(8D)), ((V)((H_452 + 3.2))), ((V)(4D)), ((V)(4D)), ((V)("#ffd23a")), Call(PL_42, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(1.25)), ((V)(0.85)), ((V)(5D)), ((V)(12D))))), Call(ball_13, V.Undef, ((V)(10.4)), ((V)((H_452 + 8D))), ((V)(4.4)), ((V)(2.6)), ((V)("#ffd23a")), Call(PL_42, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(4D)), ((V)(10D))))), Call(ball_13, V.Undef, ((V)(13D)), ((V)((H_452 + 7.6))), ((V)(4.4)), ((V)(1.2)), ((V)("#ff8a2a")), Call(PL_42, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(1.3)), ((V)(0.5)), ((V)(3D)), ((V)(8D))))));
return o_471;
return default;
}, 0, "build", true), Call(backL_66, V.Undef, FnTup((V _arrowThis567, int _argc561, V _a563, V _a564, V _a565, V _a566, V[] _rest562) => {
return new Tup(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((((-D_453) / 2D) + 0.3))), ((V)(W_449)), ((V)(H_452)), ((V)(0.6)), HB_448, Call(W__39, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(0D))))));
}, 0, "", true), Arr(((V)((((-D_453) / 2D) + 0.62))), Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis575, int _argc568, V i_574, V _a571, V _a572, V _a573, V[] _rest569) => {
return Arr(((V)((((-W_449) / 2D) + T_450))), ((V)(((W_449 / 2D) - T_450))), ((V)(((ToNum(i_574) * (C_451 + T_450)) + T_450))), ((V)((ToNum(Add(i_574, ((V)(1D)))) * (C_451 + T_450)))));
}, 1, "", true)))), Fn((V _arrowThis583, int _argc576, V c_582, V _a579, V _a580, V _a581, V[] _rest577) => {
IC[] _ic586 = _ic;
V O_584 = default;
V M_585 = default;
if (LtN(Call(face_59, V.Undef, c_582, ((V)(1D)), ((V)(0D))), 0.12)) {
return NewObj(0).V;
}
O_584 = Call(rp_49, V.Undef, RL_455, piv_454, Arr(((V)(((W_449 / 2D) + 0.08))), ((V)(80D)), ((V)(9D))));
M_585 = Call(frame_36, V.Undef, GetC(c_582, "p", ref _ic586[22]), O_584, Call(RL_455, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)((-1D))))), Call(RL_455, V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))));
return Lit(ref _sh[59], _ln[59], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_585).S("\"><g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0 3.5 0;5 3.5 0;-2 3.5 0;3 3.5 0;0 3.5 0\" dur=\"4.6s\" repeatCount=\"indefinite\"/><rect x=\"0\" y=\"0\" width=\"7\" height=\"7\" fill=\"#ffe66b\" stroke=\"#e0c24a\" stroke-width=\"0.2\"/><path d=\"M1.2 2.4H5.6M1.2 3.8H5M1.2 5.2H4.2\" stroke=\"#7a6a3a\" stroke-width=\"0.35\" stroke-linecap=\"round\"/></g></g>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[23]);
SetC(N_25, "pipe23", Fn((V _arrowThis594, int _argc587, V S_593, V _a590, V _a591, V _a592, V[] _rest588) => {
V PN_595 = default;
V IR_596 = default;
double W_597 = 0;
double D_598 = 0;
double TH_599 = 0;
V YS_600 = default;
double PX_601 = 0;
double PZ_602 = 0;
V H_603 = default;
V CN_604 = default;
PN_595 = ((V)("#dca96c"));
IR_596 = ((V)("#2b2c30"));
W_597 = 96D;
D_598 = 30D;
TH_599 = 3.2;
YS_600 = Arr(((V)(7D)), ((V)(42D)), ((V)(77D)), ((V)(112D)), ((V)(147D)));
PX_601 = ((W_597 / 2D) - 6D);
PZ_602 = ((D_598 / 2D) - 5D);
H_603 = Add(GetI(YS_600, 4), ((V)(TH_599)));
CN_604 = Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D))));
return Lit(ref _sh[105], _ln[105], ((V)((W_597 + 6D))), ((V)((D_598 + 8D))), H_603, ((V)(60D)), Fn((V _arrowThis611, int _argc605, V _a607, V _a608, V _a609, V _a610, V[] _rest606) => {
return Lit(ref _sh[61], _ln[61], ((V)(120D)), ((V)(60D)));
}, 0, "glow", true), Fn((V _arrowThis618, int _argc612, V _a614, V _a615, V _a616, V _a617, V[] _rest613) => {
MC[] _mc641 = _mc;
V o_619 = default;
V on_620 = default;
V R_621 = default;
V PK_622 = default;
V y0_623 = default;
V roll_624 = default;
V CF_625 = default;
V y1_626 = default;
V y2_627 = default;
V POT_628 = default;
V CK_629 = default;
V y3_630 = default;
V y4_631 = default;
V CAM_632 = default;
o_619 = Arr();
on_620 = Call(glue_48, V.Undef, o_619);
R_621 = Call(R0_47, V.Undef, ((V)("pipe")));
PK_622 = InvokeC(YS_600, "map", ref _mc641[40], Fn((V _arrowThis640, int _argc633, V y_639, V _a636, V _a637, V _a638, V[] _rest634) => {
return Call(box_11, V.Undef, ((V)(0D)), y_639, ((V)(0D)), ((V)(W_597)), ((V)(TH_599)), ((V)(D_598)), PN_595, Call(W__39, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(0.8)))));
}, 1, "", true));
InvokeC(PK_622, "forEach", ref _mc641[42], Fn((V _arrowThis649, int _argc642, V s_648, V _a645, V _a646, V _a647, V[] _rest643) => {
MC[] _mc650 = _mc;
return PushC(o_619, ref _mc650[41], s_648);
}, 1, "", true));
InvokeC(PK_622, "forEach", ref _mc641[49], Fn((V _arrowThis659, int _argc651, V P_657, V i_658, V _a655, V _a656, V[] _rest652) => {
MC[] _mc676 = _mc;
V y_660 = default;
y_660 = GetK(YS_600, i_658);
Call(on_620, V.Undef, P_657, Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis667, int _argc661, V _a663, V _a664, V _a665, V _a666, V[] _rest662) => {
return Call(cyl_12, V.Undef, ((V)(((ToNum(Call(R_621, V.Undef)) - 0.5) * (W_597 - 20D)))), Add(Add(y_660, ((V)(TH_599))), ((V)(0.02))), ((V)(((ToNum(Call(R_621, V.Undef)) - 0.5) * (D_598 - 10D)))), Add(((V)(1.1)), Call(R_621, V.Undef)), ((V)(0.05)), ((V)("#a06c3a")), Lit(ref _sh[63], _ln[63], ((V)(10D)), ((V)(0.7)), ((V)(1D)), ((V)(0.7))));
}, 0, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_620, V.Undef, P_657, InvokeC(Arr(((V)(0.9)), ((V)(2.2))), "map", ref _mc676[43], Fn((V _arrowThis675, int _argc668, V t_674, V _a671, V _a672, V _a673, V[] _rest669) => {
return Call(slabX_15, V.Undef, ((V)(0D)), Add(y_660, t_674), ((V)(((D_598 / 2D) + 0.05))), ((V)((W_597 - 3D))), ((V)(0.22)), ((V)(0.1)), Call(shade_21, V.Undef, PN_595, ((V)(0.78))), Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(1D))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_620, V.Undef, P_657, InvokeC(InvokeC(CN_604, "map", ref _mc676[45], Fn((V _arrowThis708, int _argc697, V _a699, V _a700, V _a701, V _a702, V[] _rest698) => {
V sx_705 = default;
V sz_707 = default;
{ V _t703 = ListOf(_a699);
{ V _t704 = GetIdx(_t703, 0D);
sx_705 = _t704; }
{ V _t706 = GetIdx(_t703, 1D);
sz_707 = _t706; }
}
return Call(cyl_12, V.Undef, ((V)((ToNum(sx_705) * PX_601))), Add(y_660, ((V)(TH_599))), ((V)((ToNum(sz_707) * PZ_602))), ((V)(2.8)), ((V)(0.7)), IR_596, Call(M__40, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(12D)))));
}, 1, "", true)), "concat", ref _mc676[46], InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(CN_604, "map", ref _mc676[44], Fn((V _arrowThis688, int _argc677, V _a679, V _a680, V _a681, V _a682, V[] _rest678) => {
V sx_685 = default;
V sz_687 = default;
{ V _t683 = ListOf(_a679);
{ V _t684 = GetIdx(_t683, 0D);
sx_685 = _t684; }
{ V _t686 = GetIdx(_t683, 1D);
sz_687 = _t686; }
}
return Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis696, int _argc689, V q_695, V _a692, V _a693, V _a694, V[] _rest690) => {
return Call(ball_13, V.Undef, ((V)(((ToNum(sx_685) * PX_601) + (FdLibm.Cos((((ToNum(q_695) * PI_26) / 2D) + 0.78)) * 2.1)))), Add(Add(y_660, ((V)(TH_599))), ((V)(0.8))), ((V)(((ToNum(sz_687) * PZ_602) + (FdLibm.Sin((((ToNum(q_695) * PI_26) / 2D) + 0.78)) * 2.1)))), ((V)(0.42)), ((V)("#5a5c62")), Call(M__40, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(0.5)), ((V)(2D)), ((V)(6D)), ((V)(1D)))));
}, 1, "", true));
}, 1, "", true))).V)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_620, V.Undef, P_657, InvokeC(Arr(), "concat", ref _mc676[47], Call(rep_45, V.Undef, ((V)(2D)), Fn((V _arrowThis716, int _argc709, V j_715, V _a712, V _a713, V _a714, V[] _rest710) => {
return Call(slabX_15, V.Undef, ((V)(0D)), Add(Add(y_660, ((V)(TH_599))), ((V)(0.02))), ((V)(((((-D_598) / 2D) + 3D) + (ToNum(j_715) * (D_598 - 6D))))), ((V)((W_597 - 2D))), ((V)(0.03)), ((V)(0.9)), Call(shade_21, V.Undef, PN_595, ((V)(0.85))), Lit(ref _sh[67], _ln[67], ((V)(0D)), ((V)(1D)), ((V)(0.6))));
}, 1, "", true))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_620, V.Undef, P_657, InvokeC(CN_604, "map", ref _mc676[48], Fn((V _arrowThis728, int _argc717, V _a719, V _a720, V _a721, V _a722, V[] _rest718) => {
V sx_725 = default;
V sz_727 = default;
{ V _t723 = ListOf(_a719);
{ V _t724 = GetIdx(_t723, 0D);
sx_725 = _t724; }
{ V _t726 = GetIdx(_t723, 1D);
sz_727 = _t726; }
}
return Call(cyl_12, V.Undef, ((V)((ToNum(sx_725) * PX_601))), ((V)((ToNum(y_660) - 0.7))), ((V)((ToNum(sz_727) * PZ_602))), ((V)(2.8)), ((V)(0.7)), IR_596, Call(M__40, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(12D)))));
}, 1, "", true)));
return default;
}, 2, "", true));
InvokeC(CN_604, "forEach", ref _mc641[52], Fn((V _arrowThis740, int _argc729, V _a731, V _a732, V _a733, V _a734, V[] _rest730) => {
MC[] _mc743 = _mc;
double x_741 = 0;
double z_742 = 0;
V sx_737 = default;
V sz_739 = default;
{ V _t735 = ListOf(_a731);
{ V _t736 = GetIdx(_t735, 0D);
sx_737 = _t736; }
{ V _t738 = GetIdx(_t735, 1D);
sz_739 = _t738; }
}
x_741 = (ToNum(sx_737) * PX_601);
z_742 = (ToNum(sz_739) * PZ_602);
InvokeC(o_619, "push", ref _mc743[50], Call(cyl_12, V.Undef, ((V)(x_741)), ((V)(0D)), ((V)(z_742)), ((V)(3.2)), ((V)(0.8)), IR_596, Call(M__40, V.Undef, Lit(ref _sh[69], _ln[69], ((V)(12D))))), Call(cyl_12, V.Undef, ((V)(x_741)), ((V)(0.8)), ((V)(z_742)), ((V)(1.5)), ((V)((ToNum(GetI(YS_600, 0)) - 1.5))), IR_596, Call(M__40, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(10D)), ((V)(1D))))));
{
double i_744 = 0;
i_744 = 0D;
while (true) {
if (!((i_744 < 4D))) break;
V a_746 = default;
double b_747 = 0;
V Pp_748 = default;
a_746 = Add(Add(GetIdx(YS_600, i_744), ((V)(TH_599))), ((V)(0.7)));
b_747 = (ToNum(GetIdx(YS_600, (i_744 + 1D))) - 0.7);
Pp_748 = Call(cyl_12, V.Undef, ((V)(x_741)), a_746, ((V)(z_742)), ((V)(1.5)), ((V)((b_747 - ToNum(a_746)))), IR_596, Call(M__40, V.Undef, Lit(ref _sh[71], _ln[71], ((V)(10D)), ((V)(1D)))));
PushC(o_619, ref _mc743[51], Pp_748);
Call(on_620, V.Undef, Pp_748, Arr(Call(band_46, V.Undef, ((V)(x_741)), ((V)(((ToNum(Add(a_746, ((V)(b_747)))) / 2D) - 0.8))), ((V)(z_742)), ((V)(1.8)), ((V)(1.6)), ((V)("#3a3b40")), Call(M__40, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(12D)))))));
i_744++;
}
}
Call(on_620, V.Undef, GetI(PK_622, 4), Arr(Call(cyl_12, V.Undef, ((V)(x_741)), Add(H_603, ((V)(0.7))), ((V)(z_742)), ((V)(1.9)), ((V)(2.4)), IR_596, Call(M__40, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(10D)))))));
return default;
}, 1, "", true));
y0_623 = Add(GetI(YS_600, 0), ((V)(TH_599)));
roll_624 = Fn((V _arrowThis758, int _argc749, V cz_755, V cy_756, V col_757, V _a754, V[] _rest750) => {
MC[] _mc760 = _mc;
V Rl_759 = default;
Rl_759 = Call(solid_20, V.Undef, Lit(ref _sh[74], _ln[74], ((V)("x")), ((V)("el")), Arr(cz_755, cy_756), ((V)(5.2)), ((V)(5.2)), ((V)(14D)), Arr(Arr(((V)((-38D))), ((V)(0D)), ((V)(0.9))), Arr(((V)((-37.2))), ((V)(0D)), ((V)(1D))), Arr(((V)((-8.8))), ((V)(0D)), ((V)(1D))), Arr(((V)((-8D))), ((V)(0D)), ((V)(0.9)))), col_757, ((V)("fab")), ((V)(1D))));
PushC(o_619, ref _mc760[53], Rl_759);
Call(on_620, V.Undef, Rl_759, InvokeC(Arr(((V)((-30D))), ((V)((-16D)))), "map", ref _mc760[54], Fn((V _arrowThis768, int _argc761, V x_767, V _a764, V _a765, V _a766, V[] _rest762) => {
return Call(solid_20, V.Undef, Lit(ref _sh[75], _ln[75], ((V)("x")), ((V)("el")), Arr(cz_755, cy_756), ((V)(5.3)), ((V)(5.3)), ((V)(14D)), Arr(Arr(x_767, ((V)(0D))), Arr(Add(x_767, ((V)(1.4))), ((V)(0D)))), Call(shade_21, V.Undef, col_757, ((V)(0.72))), ((V)(1D))));
}, 1, "", true)));
return default;
}, 3, "", true);
Call(roll_624, V.Undef, ((V)((-5.4))), Add(y0_623, ((V)(5.2))), ((V)("#d9a23a")));
Call(roll_624, V.Undef, ((V)(5.4)), Add(y0_623, ((V)(5.2))), ((V)("#8fae8a")));
Call(roll_624, V.Undef, ((V)(0D)), Add(y0_623, ((V)(14.25))), ((V)("#c4643a")));
CF_625 = Call(box_11, V.Undef, ((V)(20D)), y0_623, ((V)(0D)), ((V)(30D)), ((V)(11D)), ((V)(20D)), ((V)("#c49660")), Call(W__39, V.Undef, Lit(ref _sh[76], _ln[76], ((V)(0.6)))));
PushC(o_619, ref _mc641[55], CF_625);
Call(on_620, V.Undef, CF_625, Arr(Call(box_11, V.Undef, ((V)(20D)), Add(y0_623, ((V)(6D))), ((V)(10.05)), ((V)(8D)), ((V)(2.2)), ((V)(0.1)), ((V)("#2a1a10")), Lit(ref _sh[77], _ln[77], ((V)(1D)), ((V)(1D)))), Call(slabX_15, V.Undef, ((V)(20D)), Add(y0_623, ((V)(3D))), ((V)(10.05)), ((V)(29D)), ((V)(0.3)), ((V)(0.1)), ((V)("#9a7044")), Lit(ref _sh[78], _ln[78], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_620, V.Undef, CF_625, Arr(Call(box_11, V.Undef, ((V)(20D)), Add(y0_623, ((V)(11.02))), ((V)(0D)), ((V)(27.6)), ((V)(0.05)), ((V)(17.6)), ((V)("#3a2616")), Lit(ref _sh[79], _ln[79], ((V)(0.3)), ((V)(1D))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_620, V.Undef, CF_625, Call(rep_45, V.Undef, ((V)(10D)), Fn((V _arrowThis776, int _argc769, V i_775, V _a772, V _a773, V _a774, V[] _rest770) => {
return Call(box_11, V.Undef, ((V)((8D + (ToNum(i_775) * 2.5)))), Add(y0_623, ((V)(11.05))), ((V)(0D)), ((V)(1.4)), ((V)((SEqN(i_775, 6D) ? 7.6 : 5.8))), ((V)(16.6)), GetIdx(Arr(((V)("#e8402a")), ((V)("#2b3f7a")), ((V)("#f2c14a")), ((V)("#1d1e21")), ((V)("#e9dfcc")), ((V)("#4f9a4a"))), (ToNum(i_775) % 6D)), Call(PL_42, V.Undef, Lit(ref _sh[80], _ln[80], ((V)(0.2)))));
}, 1, "", true)));
y1_626 = Add(GetI(YS_600, 1), ((V)(TH_599)));
Call(bk_71, V.Undef, o_619, on_620, R_621, ((V)((-40D))), ((V)(27.6)), y1_626, ((V)((((-D_598) / 2D) + 1D))), ((V)(22D)), ((V)(28D)), deco_69, GetI(PK_622, 1));
InvokeC(o_619, "push", ref _mc641[56], Call(box_11, V.Undef, ((V)(31D)), y1_626, ((V)((-2D))), ((V)(6D)), ((V)(0.8)), ((V)(12D)), IR_596, Call(M__40, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(0.2))))), Call(box_11, V.Undef, ((V)(28.4)), Add(y1_626, ((V)(0.8))), ((V)((-2D))), ((V)(0.8)), ((V)(13D)), ((V)(12D)), IR_596, Call(M__40, V.Undef, Lit(ref _sh[82], _ln[82], ((V)(0.2))))));
y2_627 = Add(GetI(YS_600, 2), ((V)(TH_599)));
POT_628 = Call(cyl_12, V.Undef, ((V)((-28D))), y2_627, ((V)(0D)), ((V)(6.5)), ((V)(9D)), ((V)("#a8a59e")), Lit(ref _sh[83], _ln[83], ((V)(18D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.84))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))));
PushC(o_619, ref _mc641[57], POT_628);
Call(on_620, V.Undef, POT_628, Arr(Call(cyl_12, V.Undef, ((V)((-28D))), Add(y2_627, ((V)(9D))), ((V)(0D)), ((V)(5.8)), ((V)(0.2)), ((V)("#4a3426")), Lit(ref _sh[84], _ln[84], ((V)(16D)), ((V)(1D))))));
Call(sprig_55, V.Undef, o_619, ((V)((-28D))), Add(y2_627, ((V)(9.2))), ((V)(0D)), R_621, V.Null, ((V)(10D)));
InvokeC(Arr(Arr(((V)("#2b3f7a")), ((V)(22D)), ((V)(2.6))), Arr(((V)("#e9dfcc")), ((V)(20D)), ((V)(2.4))), Arr(((V)("#7f2030")), ((V)(18.6)), ((V)(2.2)))), "reduce", ref _mc641[60], Fn((V _arrowThis791, int _argc777, V yy_783, V _a780, V _a781, V _a782, V[] _rest778) => {
MC[] _mc801 = _mc;
V col_786 = default;
V w_788 = default;
V h_790 = default;
{ V _t784 = ListOf(_a780);
{ V _t785 = GetIdx(_t784, 0D);
col_786 = _t785; }
{ V _t787 = GetIdx(_t784, 1D);
w_788 = _t787; }
{ V _t789 = GetIdx(_t784, 2D);
h_790 = _t789; }
}
InvokeC(Call(book_53, V.Undef, ((V)(22D)), yy_783, ((V)(0D)), w_788, h_790, ((V)(16D)), col_786, ((V)(0D))), "forEach", ref _mc801[59], Fn((V _arrowThis799, int _argc792, V s_798, V _a795, V _a796, V _a797, V[] _rest793) => {
MC[] _mc800 = _mc;
return PushC(o_619, ref _mc800[58], s_798);
}, 1, "", true));
return Add(yy_783, h_790);
return default;
}, 2, "", true), y2_627);
CK_629 = Call(disc_17, V.Undef, ((V)(22D)), Add(y2_627, ((V)(12.4))), ((V)((-1D))), ((V)(5D)), ((V)(3.6)), ((V)("#c8402e")), Call(M__40, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(22D)))));
PushC(o_619, ref _mc641[61], CK_629);
Call(on_620, V.Undef, CK_629, Arr(Call(disc_17, V.Undef, ((V)(22D)), Add(y2_627, ((V)(12.4))), ((V)(2.6)), ((V)(4.2)), ((V)(0.1)), ((V)("#f6f0e2")), Lit(ref _sh[86], _ln[86], ((V)(20D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_619, "push", ref _mc641[62], Call(ball_13, V.Undef, ((V)(18.6)), Add(y2_627, ((V)(18.2))), ((V)(0.8)), ((V)(1.9)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(4D)), ((V)(10D)), ((V)(0.7))))), Call(ball_13, V.Undef, ((V)(25.4)), Add(y2_627, ((V)(18.2))), ((V)(0.8)), ((V)(1.9)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[88], _ln[88], ((V)(4D)), ((V)(10D)), ((V)(0.7))))), Call(rod_33, V.Undef, Arr(((V)(19D)), Add(y2_627, ((V)(7.2))), ((V)(0.8))), Arr(((V)(17.6)), ((V)((ToNum(Add(y2_627, ((V)(7.2)))) - 2.4))), ((V)(0.8))), ((V)(0.5)), ((V)("#2a2a2e")), Call(M__40, V.Undef, Lit(ref _sh[89], _ln[89], ((V)(5D))))), Call(rod_33, V.Undef, Arr(((V)(25D)), Add(y2_627, ((V)(7.2))), ((V)(0.8))), Arr(((V)(26.4)), ((V)((ToNum(Add(y2_627, ((V)(7.2)))) - 2.4))), ((V)(0.8))), ((V)(0.5)), ((V)("#2a2a2e")), Call(M__40, V.Undef, Lit(ref _sh[90], _ln[90], ((V)(5D))))));
y3_630 = Add(GetI(YS_600, 3), ((V)(TH_599)));
Call(bk_71, V.Undef, o_619, on_620, R_621, ((V)((-40D))), ((V)(16D)), y3_630, ((V)((((-D_598) / 2D) + 1D))), ((V)(22D)), ((V)(27D)), V.Null, GetI(PK_622, 3));
InvokeC(o_619, "push", ref _mc641[63], Call(rod_33, V.Undef, Arr(((V)(26D)), ((V)((ToNum(GetI(YS_600, 4)) - 0.1))), ((V)(0D))), Arr(((V)(26D)), ((V)(128.4)), ((V)(0D))), ((V)(0.25)), ((V)("#1d1e21")), Lit(ref _sh[91], _ln[91], ((V)(4D)))), Call(cyl_12, V.Undef, ((V)(26D)), ((V)(124.6)), ((V)(0D)), ((V)(1.4)), ((V)(3.8)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[92], _ln[92], ((V)(10D))))), Call(ball_13, V.Undef, ((V)(26D)), ((V)(120.2)), ((V)(0D)), ((V)(3.6)), ((V)("#ffe8b0")), Lit(ref _sh[93], _ln[93], ((V)(0.55)), ((V)(1.22)), ((V)(6D)), ((V)(14D)), ((V)(1D)))));
Call(deco_69, V.Undef, o_619, on_620, Fn((V _arrowThis808, int _argc802, V _a804, V _a805, V _a806, V _a807, V[] _rest803) => {
return ((V)(0.5));
}, 0, "", true), ((V)(30.5)), y3_630, ((V)(0D)), ((V)(26D)));
y4_631 = H_603;
CAM_632 = Call(box_11, V.Undef, ((V)((-20D))), y4_631, ((V)(0D)), ((V)(14D)), ((V)(8D)), ((V)(7D)), ((V)("#2c2d31")), Lit(ref _sh[94], _ln[94], ((V)(1D)), ((V)("lea"))));
PushC(o_619, ref _mc641[64], CAM_632);
Call(on_620, V.Undef, CAM_632, Arr(Call(disc_17, V.Undef, ((V)((-20D))), Add(y4_631, ((V)(4D))), ((V)(3.5)), ((V)(3.1)), ((V)(2.6)), ((V)("#1a1a1c")), Call(M__40, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(16D))))), Call(slabX_15, V.Undef, ((V)((-20D))), Add(y4_631, ((V)(5.6))), ((V)(3.55)), ((V)(13D)), ((V)(2.2)), ((V)(0.1)), ((V)("#c9ced3")), Call(M__40, V.Undef, Lit(ref _sh[96], _ln[96], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_620, V.Undef, CAM_632, Arr(Call(cyl_12, V.Undef, ((V)((-15D))), Add(y4_631, ((V)(8D))), ((V)(0D)), ((V)(1.3)), ((V)(1.2)), ((V)("#c9ced3")), Call(M__40, V.Undef, Lit(ref _sh[97], _ln[97], ((V)(8D)))))));
InvokeC(o_619, "push", ref _mc641[65], Call(cyl_12, V.Undef, ((V)(18D)), y4_631, ((V)(0D)), ((V)(4D)), ((V)(5D)), ((V)("#e9e4da")), Lit(ref _sh[98], _ln[98], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D)))))), Call(ball_13, V.Undef, ((V)(18D)), Add(y4_631, ((V)(9.2))), ((V)(0D)), ((V)(3D)), ((V)("#4f8a3e")), Lit(ref _sh[99], _ln[99], ((V)(1.6)), ((V)(5D)), ((V)(12D)))), Call(ball_13, V.Undef, ((V)(18D)), Add(y4_631, ((V)(14.4))), ((V)(0D)), ((V)(1.3)), ((V)("#ff6f9a")), Lit(ref _sh[100], _ln[100], ((V)(3D)), ((V)(8D)))));
return o_619;
return default;
}, 0, "build", true), Arr(Lit(ref _sh[103], _ln[103], Fn((V _arrowThis815, int _argc809, V _a811, V _a812, V _a813, V _a814, V[] _rest810) => {
MC[] _mc863 = _mc;
V o_816 = default;
V v_817 = default;
V y2_818 = default;
o_816 = Arr();
v_817 = Fn((V _arrowThis827, int _argc819, V P_825, V sd_826, V _a823, V _a824, V[] _rest820) => {
MC[] _mc837 = _mc;
InvokeC(Call(pipe_34, V.Undef, P_825, ((V)(0.35)), ((V)("#3f7a3a")), Lit(ref _sh[101], _ln[101], ((V)(5D)))), "forEach", ref _mc837[67], Fn((V _arrowThis835, int _argc828, V s_834, V _a831, V _a832, V _a833, V[] _rest829) => {
MC[] _mc836 = _mc;
return PushC(o_816, ref _mc836[66], s_834);
}, 1, "", true));
{
V i_838 = default;
i_838 = ((V)(1D));
while (true) {
V i_838_it = i_838;
if (!(Lt(i_838_it, GetLen(P_825)))) break;
V a_840 = default;
V b_841 = default;
a_840 = GetIdx(P_825, (ToNum(i_838_it) - 1D));
b_841 = GetK(P_825, i_838_it);
InvokeC(Arr(((V)(0.35)), ((V)(0.8))), "forEach", ref _mc837[69], Fn((V _arrowThis850, int _argc842, V t_848, V j_849, V _a846, V _a847, V[] _rest843) => {
MC[] _mc853 = _mc;
Tup q_851 = default;
double s2_852 = 0;
q_851 = new Tup(Add(GetI(a_840, 0), ((V)(((ToNum(GetI(b_841, 0)) - ToNum(GetI(a_840, 0))) * ToNum(t_848))))), Add(GetI(a_840, 1), ((V)(((ToNum(GetI(b_841, 1)) - ToNum(GetI(a_840, 1))) * ToNum(t_848))))), Add(GetI(a_840, 2), ((V)(((ToNum(GetI(b_841, 2)) - ToNum(GetI(a_840, 2))) * ToNum(t_848))))));
s2_852 = (NumTruthy((ToNum(Add(Add(i_838_it, j_849), sd_826)) % 2D)) ? 1D : (-1D));
PushC(o_816, ref _mc853[68], Call(ball_13, V.Undef, Add(q_851.Get(0), ((V)((s2_852 * 1.6)))), ((V)((ToNum(q_851.Get(1)) - 0.6))), Add(q_851.Get(2), ((V)(0.9))), ((V)(1.7)), ((V)((NumTruthy((ToNum(Add(i_838_it, j_849)) % 2D)) ? "#5fae4a" : "#86c46a"))), Lit(ref _sh[102], _ln[102], ((V)(1.2)), ((V)(1.25)), ((V)(0.4)), ((V)(3D)), ((V)(8D)))));
return default;
}, 2, "", true));
i_838 = i_838_it;
PostInc(ref i_838, 1D);
}
}
return default;
}, 2, "", true);
y2_818 = Add(GetI(YS_600, 2), ((V)(TH_599)));
Call(v_817, V.Undef, Arr(Arr(((V)((-31D))), Add(y2_818, ((V)(8.6))), ((V)(4D))), Arr(((V)((-32D))), Add(y2_818, ((V)(5D))), ((V)(11D))), Arr(((V)((-32.6))), Add(y2_818, ((V)(0.8))), ((V)(15.7))), Arr(((V)((-33D))), ((V)((ToNum(y2_818) - 7D))), ((V)(16.3))), Arr(((V)((-32D))), ((V)((ToNum(y2_818) - 16D))), ((V)(16.3))), Arr(((V)((-34D))), ((V)((ToNum(y2_818) - 25D))), ((V)(16.5)))), ((V)(0D)));
Call(v_817, V.Undef, Arr(Arr(((V)((-25D))), Add(y2_818, ((V)(8.6))), ((V)(4D))), Arr(((V)((-24D))), Add(y2_818, ((V)(5D))), ((V)(11D))), Arr(((V)((-23.6))), Add(y2_818, ((V)(0.8))), ((V)(15.7))), Arr(((V)((-23D))), ((V)((ToNum(y2_818) - 6D))), ((V)(16.3))), Arr(((V)((-24.6))), ((V)((ToNum(y2_818) - 15D))), ((V)(16.4)))), ((V)(1D)));
Call(v_817, V.Undef, Arr(Arr(((V)((-28D))), Add(y2_818, ((V)(8.6))), ((V)(5D))), Arr(((V)((-28.4))), Add(y2_818, ((V)(4.4))), ((V)(12D))), Arr(((V)((-28.6))), Add(y2_818, ((V)(0.8))), ((V)(15.7))), Arr(((V)((-29.4))), ((V)((ToNum(y2_818) - 10D))), ((V)(16.4))), Arr(((V)((-28D))), ((V)((ToNum(y2_818) - 22D))), ((V)(16.5))), Arr(((V)((-29.6))), ((V)((ToNum(y2_818) - 31D))), ((V)(16.6)))), ((V)(0D)));
InvokeC(InvokeC(o_816, "slice", ref _mc863[70], ((V)(1D))), "forEach", ref _mc863[71], Fn((V _arrowThis861, int _argc854, V s_860, V _a857, V _a858, V _a859, V[] _rest855) => {
IC[] _ic862 = _ic;
return SetC(s_860, "par", GetI(o_816, 0), ref _ic862[24]);
}, 1, "", true));
return o_816;
return default;
}, 0, "build", true), Fn((V _arrowThis872, int _argc864, V p_870, V s_871, V _a868, V _a869, V[] _rest865) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_870), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(sway_67, V.Undef, Call(p_870, V.Undef, ((V)((-29D))), Add(Add(GetI(YS_600, 2), ((V)(TH_599))), ((V)(0.8))), ((V)(15.7))), ((V)(1.6)), ((V)(7D)))).V(s_871).S("</g>").End() : "")));
}, 2, "wrap", true))), Fn((V _arrowThis880, int _argc873, V c_879, V _a876, V _a877, V _a878, V[] _rest874) => {
MC[] _mc884 = _mc;
IC[] _ic885 = _ic;
V q_881 = default;
V k_882 = default;
JsStrBuf f_883 = null;
q_881 = InvokeC(c_879, "p", ref _mc884[72], ((V)(26D)), ((V)(120.4)), ((V)(0D)));
k_882 = GetC(c_879, "k", ref _ic885[25]);
f_883 = JsStrBuf.Local(JsStrBuf.Begin().V(Call(ell_51, V.Undef, c_879, q_881, ((V)((9D * ToNum(k_882)))), ((V)((10D * ToNum(k_882)))), ((V)("url(#q23eb)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.55;0.8;0.6;0.85;0.55")), ((V)(3.4))), ((V)(0.7)))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_881, 0)) - (1.2 * ToNum(k_882))))))).S(" ").V(Call(f1_23, V.Undef, Add(GetI(q_881, 1), ((V)((1.4 * ToNum(k_882))))))).S("l").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_882)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-2.6) * ToNum(k_882)))))).S("l").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_882)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_882)))))).S("l").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_882)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_882)))))).S("l").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_882)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_882)))))).S("\" fill=\"none\" stroke=\"#ffb53a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_882)))))).S("\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.8;1;0.7;1;0.8")), ((V)(1.3)))).S("</path>").End());
if (GtN(Call(face_59, V.Undef, c_879, ((V)(0D)), ((V)(1D))), 0.1)) {
V M_886 = default;
M_886 = Call(frame_36, V.Undef, GetC(c_879, "p", ref _ic885[26]), Arr(((V)(22D)), Add(Add(GetI(YS_600, 2), ((V)(TH_599))), ((V)(12.4))), ((V)(2.75))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_883.S("<g transform=\"").V(M_886).S("\"><path d=\"M0 0V-2.6M0 0L1.8 0.6\" stroke=\"#2a2a2e\" stroke-width=\"0.45\" stroke-linecap=\"round\"/><path d=\"M0 0V-3.4\" stroke=\"#c8402e\" stroke-width=\"0.2\">").S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"60s\" repeatCount=\"indefinite\"/></path><circle r=\"0.45\" fill=\"#2a2a2e\"/></g>");
}
return Lit(ref _sh[104], _ln[104], Call(RG_50, V.Undef, ((V)("q23eb")), ((V)("#fff2c4")), ((V)("#ffc46a")), ((V)(0.75))), ((V)(f_883.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[27]);
SetC(N_25, "arch23", Fn((V _arrowThis894, int _argc887, V S_893, V _a890, V _a891, V _a892, V[] _rest888) => {
V PNT_895 = default;
V BKP_896 = default;
V OAK_897 = default;
double W_898 = 0;
double H_899 = 0;
double D_900 = 0;
double ZF_901 = 0;
double FT_902 = 0;
V BAYS_903 = default;
PNT_895 = ((V)("#eee7d8"));
BKP_896 = ((V)("#ddd3bf"));
OAK_897 = ((V)("#c8925a"));
W_898 = 176D;
H_899 = 148D;
D_900 = 34D;
ZF_901 = (D_900 / 2D);
FT_902 = 2.4;
BAYS_903 = Arr(Arr(((V)((-58D))), ((V)(24D)), ((V)(108D))), Arr(((V)(0D)), ((V)(29D)), ((V)(106D))), Arr(((V)(58D)), ((V)(24D)), ((V)(108D))));
return Lit(ref _sh[139], _ln[139], ((V)((W_898 + 6D))), ((V)((D_900 + 6D))), ((V)(H_899)), ((V)(110D)), Fn((V _arrowThis910, int _argc904, V _a906, V _a907, V _a908, V _a909, V[] _rest905) => {
return Lit(ref _sh[106], _ln[106], ((V)(100D)), ((V)(56D)));
}, 0, "glow", true), Fn((V _arrowThis917, int _argc911, V _a913, V _a914, V _a915, V _a916, V[] _rest912) => {
MC[] _mc926 = _mc;
V o_918 = default;
V on_919 = default;
V R_920 = default;
double zb_921 = 0;
V HD_922 = default;
V BN_923 = default;
Tup DL_924 = default;
V FS_925 = default;
o_918 = Arr();
on_919 = Call(glue_48, V.Undef, o_918);
R_920 = Call(R0_47, V.Undef, ((V)("arch23")));
zb_921 = (((-D_900) / 2D) + 2.2);
PushC(o_918, ref _mc926[73], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_898)), ((V)(8D)), ((V)(D_900)), PNT_895, Call(PL_42, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(0.6))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc926[75], Fn((V _arrowThis934, int _argc927, V sg_933, V _a930, V _a931, V _a932, V[] _rest928) => {
MC[] _mc935 = _mc;
return InvokeC(o_918, "push", ref _mc935[74], Call(box_11, V.Undef, ((V)((ToNum(sg_933) * ((W_898 / 2D) - 3D)))), ((V)(8D)), ((V)(0D)), ((V)(6D)), ((V)((H_899 - 12D))), ((V)(D_900)), PNT_895, Call(PL_42, V.Undef, Lit(ref _sh[108], _ln[108], ((V)(0.6))))), Call(box_11, V.Undef, ((V)((ToNum(sg_933) * 31.5))), ((V)(8D)), ((V)(1D)), ((V)(5D)), ((V)((H_899 - 12D))), ((V)((D_900 - 2D))), PNT_895, Call(PL_42, V.Undef, Lit(ref _sh[109], _ln[109], ((V)(0.4))))));
}, 1, "", true));
InvokeC(o_918, "push", ref _mc926[76], Call(box_11, V.Undef, ((V)(0D)), ((V)((H_899 - 4D))), ((V)(0.5)), ((V)((W_898 + 4D))), ((V)(4D)), ((V)((D_900 + 1D))), PNT_895, Call(PL_42, V.Undef, Lit(ref _sh[110], _ln[110], ((V)(0.6))))), Call(box_11, V.Undef, ((V)(0D)), ((V)(H_899)), ((V)(0D)), ((V)((W_898 + 8D))), ((V)(2.4)), ((V)((D_900 + 4D))), Call(mix_22, V.Undef, PNT_895, ((V)("#ffffff")), ((V)(0.35))), Call(PL_42, V.Undef, Lit(ref _sh[111], _ln[111], ((V)(0.8))))));
HD_922 = Call(box_11, V.Undef, ((V)(0D)), ((V)(140D)), ((V)((ZF_901 - (FT_902 / 2D)))), ((V)((W_898 - 12D))), ((V)(4D)), ((V)(FT_902)), PNT_895, Call(PL_42, V.Undef, Lit(ref _sh[112], _ln[112], ((V)(0.2)))));
PushC(o_918, ref _mc926[77], HD_922);
InvokeC(BAYS_903, "forEach", ref _mc926[78], Fn((V _arrowThis949, int _argc936, V _a938, V _a939, V _a940, V _a941, V[] _rest937) => {
V ay_950 = default;
double NS_951 = 0;
V cx_944 = default;
V hw_946 = default;
V spr_948 = default;
{ V _t942 = ListOf(_a938);
{ V _t943 = GetIdx(_t942, 0D);
cx_944 = _t943; }
{ V _t945 = GetIdx(_t942, 1D);
hw_946 = _t945; }
{ V _t947 = GetIdx(_t942, 2D);
spr_948 = _t947; }
}
ay_950 = Fn((V _arrowThis959, int _argc952, V x_958, V _a955, V _a956, V _a957, V[] _rest953) => {
return Add(spr_948, ((V)(System.Math.Sqrt(Max(0D, ((ToNum(hw_946) * ToNum(hw_946)) - ((ToNum(x_958) - ToNum(cx_944)) * (ToNum(x_958) - ToNum(cx_944)))))))));
}, 1, "", true);
NS_951 = 10D;
Call(on_919, V.Undef, HD_922, Call(rep_45, V.Undef, ((V)(NS_951)), Fn((V _arrowThis967, int _argc960, V s_966, V _a963, V _a964, V _a965, V[] _rest961) => {
double xa_968 = 0;
double xb_969 = 0;
xa_968 = ((ToNum(cx_944) - ToNum(hw_946)) + (((2D * ToNum(hw_946)) * ToNum(s_966)) / NS_951));
xb_969 = ((ToNum(cx_944) - ToNum(hw_946)) + (((2D * ToNum(hw_946)) * ToNum(Add(s_966, ((V)(1D))))) / NS_951));
return Call(prismZ_24, V.Undef, ((V)((ZF_901 - FT_902))), ((V)(ZF_901)), Arr(Arr(((V)(xa_968)), Call(ay_950, V.Undef, ((V)(xa_968)))), Arr(((V)(xb_969)), Call(ay_950, V.Undef, ((V)(xb_969)))), Arr(((V)(xb_969)), ((V)(140D))), Arr(((V)(xa_968)), ((V)(140D)))), PNT_895, Call(PL_42, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(1D)))));
return default;
}, 1, "", true)));
Call(on_919, V.Undef, HD_922, Call(pipe_34, V.Undef, Call(rep_45, V.Undef, ((V)(13D)), FnTup((V _arrowThis977, int _argc970, V i_976, V _a973, V _a974, V _a975, V[] _rest971) => {
double t_978 = 0;
t_978 = (PI_26 - ((ToNum(i_976) * PI_26) / 12D));
return new Tup(Add(cx_944, ((V)((FdLibm.Cos(t_978) * (ToNum(hw_946) - 0.3))))), Add(spr_948, ((V)((FdLibm.Sin(t_978) * (ToNum(hw_946) - 0.3))))), ((V)((ZF_901 + 0.3))));
return default;
}, 1, "", true)), ((V)(0.55)), Call(mix_22, V.Undef, PNT_895, ((V)("#ffffff")), ((V)(0.5))), Lit(ref _sh[114], _ln[114], ((V)(5D)), ((V)(1D)))));
Call(on_919, V.Undef, HD_922, Arr(Call(box_11, V.Undef, cx_944, ((V)((ToNum(Add(spr_948, hw_946)) - 1.2))), ((V)((ZF_901 + 0.3))), ((V)(5D)), ((V)(7D)), ((V)(0.7)), Call(mix_22, V.Undef, PNT_895, ((V)("#ffffff")), ((V)(0.4))), Call(PL_42, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(0.3)))))));
return default;
}, 1, "", true));
InvokeC(Arr(GetI(BAYS_903, 0), GetI(BAYS_903, 2)), "forEach", ref _mc926[82], Fn((V _arrowThis988, int _argc979, V _a981, V _a982, V _a983, V _a984, V[] _rest980) => {
MC[] _mc1000 = _mc;
V SBs_989 = default;
V cx_987 = default;
{ V _t985 = ListOf(_a981);
{ V _t986 = GetIdx(_t985, 0D);
cx_987 = _t986; }
}
SBs_989 = InvokeC(Arr(((V)(36D)), ((V)(64D)), ((V)(92D))), "map", ref _mc1000[80], Fn((V _arrowThis997, int _argc990, V y_996, V _a993, V _a994, V _a995, V[] _rest991) => {
MC[] _mc999 = _mc;
V SB_998 = default;
SB_998 = Call(box_11, V.Undef, cx_987, y_996, ((V)(0D)), ((V)(48D)), ((V)(2.2)), ((V)(30D)), OAK_897, Call(W__39, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(0.4)))));
PushC(o_918, ref _mc999[79], SB_998);
Call(on_919, V.Undef, SB_998, Arr(Call(slabX_15, V.Undef, cx_987, ((V)((ToNum(y_996) - 0.05))), ((V)(14.6)), ((V)(44D)), ((V)(0.45)), ((V)(0.6)), ((V)("#fff1c8")), Call(em_44, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(0D))))), Call(slabX_15, V.Undef, cx_987, Add(y_996, ((V)(1.1))), ((V)(15.05)), ((V)(47D)), ((V)(0.25)), ((V)(0.1)), Call(shade_21, V.Undef, OAK_897, ((V)(0.78))), Lit(ref _sh[118], _ln[118], ((V)(0D)), ((V)(1D))))));
return SB_998;
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(8D)), ((V)(26D))), Arr(((V)(38.2)), ((V)(24D))), Arr(((V)(66.2)), ((V)(24D))), Arr(((V)(94.2)), ((V)(22D)))), "forEach", ref _mc1000[81], Fn((V _arrowThis1013, int _argc1001, V _a1003, V j_1007, V _a1005, V _a1006, V[] _rest1002) => {
V y_1010 = default;
V hm_1012 = default;
{ V _t1008 = ListOf(_a1003);
{ V _t1009 = GetIdx(_t1008, 0D);
y_1010 = _t1009; }
{ V _t1011 = GetIdx(_t1008, 1D);
hm_1012 = _t1011; }
}
return Call(bk_71, V.Undef, o_918, on_919, R_920, ((V)((ToNum(cx_987) - 24D))), Add(cx_987, ((V)(24D))), y_1010, ((V)(zb_921)), ((V)(24D)), hm_1012, (SEqN(j_1007, 3D) ? deco_69 : (LtN(Call(R_920, V.Undef), 0.6) ? deco_69 : V.Null)), (Truthy(j_1007) ? GetIdx(SBs_989, (ToNum(j_1007) - 1D)) : V.Null));
}, 2, "", true));
return default;
}, 1, "", true));
BN_923 = Call(box_11, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(58D)), ((V)(26D)), ((V)(30D)), PNT_895, Call(PL_42, V.Undef, Lit(ref _sh[119], _ln[119], ((V)(0.5)))));
PushC(o_918, ref _mc926[83], BN_923);
DL_924 = CallT(on_919, V.Undef, BN_923, Arr(Call(box_11, V.Undef, ((V)((-14D))), ((V)(12D)), ((V)(15.35)), ((V)(26D)), ((V)(18D)), ((V)(0.6)), Call(mix_22, V.Undef, PNT_895, ((V)("#ffffff")), ((V)(0.25))), Call(PL_42, V.Undef, Lit(ref _sh[120], _ln[120], ((V)(0.4))))), Call(box_11, V.Undef, ((V)(14D)), ((V)(12D)), ((V)(15.35)), ((V)(26D)), ((V)(18D)), ((V)(0.6)), Call(mix_22, V.Undef, PNT_895, ((V)("#ffffff")), ((V)(0.25))), Call(PL_42, V.Undef, Lit(ref _sh[121], _ln[121], ((V)(0.4)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_919, V.Undef, DL_924.Get(0), Arr(Call(ball_13, V.Undef, ((V)((-14D))), ((V)(21D)), ((V)(16.3)), ((V)(1D)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(3D)), ((V)(8D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_918, "push", ref _mc926[84], Call(cush_18, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0.5)), ((V)(56D)), ((V)(6D)), ((V)(28D)), ((V)("#6b8fb8")), Call(F__41, V.Undef, NewObj(0).V)), Call(pillowZ_19, V.Undef, ((V)((-13D))), ((V)(40D)), ((V)((-10D))), ((V)(20D)), ((V)(18D)), ((V)(8D)), ((V)("#c99a2e")), Call(F__41, V.Undef, NewObj(0).V)), Call(pillowZ_19, V.Undef, ((V)(12D)), ((V)(40D)), ((V)((-10D))), ((V)(18D)), ((V)(16D)), ((V)(8D)), ((V)("#efe4cc")), Call(F__41, V.Undef, NewObj(0).V)));
InvokeC(o_918, "push", ref _mc926[85], Call(box_11, V.Undef, ((V)(16D)), ((V)(40D)), ((V)(4.6)), ((V)(18D)), ((V)(0.8)), ((V)(21D)), ((V)("#c96a4a")), Call(F__41, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(0.4))))), Call(box_11, V.Undef, ((V)(16D)), ((V)(21.4)), ((V)(16.3)), ((V)(18D)), ((V)(19.4)), ((V)(0.8)), ((V)("#c96a4a")), Call(F__41, V.Undef, Lit(ref _sh[124], _ln[124], ((V)(0.4))))));
InvokeC(o_918, "push", ref _mc926[86], Call(box_11, V.Undef, ((V)((-4D))), ((V)(40D)), ((V)(6D)), ((V)(17D)), ((V)(0.4)), ((V)(11.6)), ((V)("#7f2030")), Call(F__41, V.Undef, Lit(ref _sh[125], _ln[125], ((V)(0.3))))), Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)((-8.1))), ((V)(40.4)), ((V)(6D)), ((V)(8D)), ((V)(1.2)), ((V)(11D)), ((V)("#fbf6ea")), Lit(ref _sh[126], _ln[126], ((V)(0.2)), ((V)("fab")))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)((-0.08))), Arr(((V)((-4D))), ((V)(40.4)), ((V)(6D)))), Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)(0.1)), ((V)(40.4)), ((V)(6D)), ((V)(8D)), ((V)(1.2)), ((V)(11D)), ((V)("#fbf6ea")), Lit(ref _sh[127], _ln[127], ((V)(0.2)), ((V)("fab")))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.08)), Arr(((V)((-4D))), ((V)(40.4)), ((V)(6D)))));
InvokeC(o_918, "push", ref _mc926[87], Call(rod_33, V.Undef, Arr(((V)(0D)), ((V)(96D)), ((V)((-14.4)))), Arr(((V)(0D)), ((V)(98.6)), ((V)((-9D)))), ((V)(0.5)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[128], _ln[128], ((V)(6D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(98.6)), ((V)((-9D))), ((V)(3.8)), ((V)(6.4)), ((V)("#fff2c8")), Call(em_44, V.Undef, Lit(ref _sh[129], _ln[129], ((V)(16D)), ((V)(0D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.45))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(6.4)), ((V)(0D)), ((V)(1D))))))));
FS_925 = Call(box_11, V.Undef, ((V)(0D)), ((V)(112D)), ((V)((-9.5))), ((V)(40D)), ((V)(2D)), ((V)(11D)), OAK_897, Call(W__39, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(0.4)))));
PushC(o_918, ref _mc926[88], FS_925);
PushC(o_918, ref _mc926[89], Call(cyl_12, V.Undef, ((V)((-13D))), ((V)(114D)), ((V)((-9.5))), ((V)(3.6)), ((V)(5D)), ((V)("#e9e4da")), Lit(ref _sh[131], _ln[131], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D)))))));
Call(sprig_55, V.Undef, o_918, ((V)((-13D))), ((V)(119D)), ((V)((-9.5))), R_920, V.Null, ((V)(7D)));
Call(on_919, V.Undef, FS_925, InvokeC(Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis1021, int _argc1014, V i_1020, V _a1017, V _a1018, V _a1019, V[] _rest1015) => {
return Call(ball_13, V.Undef, ((V)((((-14.5) + ((ToNum(i_1020) % 2D) * 1.8)) - (ToNum(i_1020) * 0.3)))), ((V)((111D - (ToNum(i_1020) * 2.2)))), ((V)((-2.9))), ((V)(1.5)), ((V)((NumTruthy((ToNum(i_1020) % 2D)) ? "#5fae4a" : "#86c46a"))), Lit(ref _sh[133], _ln[133], ((V)(1.2)), ((V)(0.4)), ((V)(3D)), ((V)(8D))));
}, 1, "", true)), "concat", ref _mc926[90], Arr(Call(rod_33, V.Undef, Arr(((V)((-13.6))), ((V)(112D)), ((V)((-3.6)))), Arr(((V)((-16.4))), ((V)(97.6)), ((V)((-3.2)))), ((V)(0.25)), ((V)("#3f7a3a")), Lit(ref _sh[132], _ln[132], ((V)(4D)))))));
Call(bk_71, V.Undef, o_918, on_919, R_920, ((V)((-6D))), ((V)(18D)), ((V)(114D)), ((V)((-14.8))), ((V)(9D)), ((V)(14D)), V.Null);
return o_918;
return default;
}, 0, "build", true), Call(backL_66, V.Undef, Fn((V _arrowThis1028, int _argc1022, V _a1024, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
MC[] _mc1032 = _mc;
V o_1029 = default;
V on_1030 = default;
V BK_1031 = default;
o_1029 = Arr();
on_1030 = Call(glue_48, V.Undef, o_1029);
BK_1031 = Call(slab_14, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((((-D_900) / 2D) + 1D))), ((V)((W_898 - 12D))), ((V)((H_899 - 12D))), ((V)(2D)), BKP_896, Call(W__39, V.Undef, Lit(ref _sh[134], _ln[134], ((V)(0D)))));
PushC(o_1029, ref _mc1032[91], BK_1031);
Call(on_1030, V.Undef, BK_1031, Call(rep_45, V.Undef, ((V)(13D)), Fn((V _arrowThis1040, int _argc1033, V i_1039, V _a1036, V _a1037, V _a1038, V[] _rest1034) => {
return Call(box_11, V.Undef, ((V)(((-26D) + (ToNum(i_1039) * 4.33)))), ((V)(40D)), ((V)((-14.95))), ((V)(0.4)), ((V)(94D)), ((V)(0.1)), Call(shade_21, V.Undef, BKP_896, ((V)(0.86))), Lit(ref _sh[135], _ln[135], ((V)(0D)), ((V)(1D))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1030, V.Undef, BK_1031, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(92D)), ((V)((-14.7))), ((V)(4.4)), ((V)(8D)), ((V)(0.6)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[136], _ln[136], ((V)(0.4))))), Call(disc_17, V.Undef, ((V)(0D)), ((V)(99D)), ((V)((-14.98))), ((V)(13D)), ((V)(0.05)), ((V)("#fff2c8")), Call(em_44, V.Undef, Lit(ref _sh[137], _ln[137], ((V)(20D)), ((V)(0.3)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_1029;
return default;
}, 0, "", true), Arr(((V)((-14.9))), Arr(Arr(((V)((-82D))), ((V)((-34D))), ((V)(8D)), ((V)(36D))), Arr(((V)((-82D))), ((V)((-34D))), ((V)(38.2)), ((V)(64D))), Arr(((V)((-82D))), ((V)((-34D))), ((V)(66.2)), ((V)(92D))), Arr(((V)((-82D))), ((V)((-34D))), ((V)(94.2)), ((V)(132D))), Arr(((V)(34D)), ((V)(82D)), ((V)(8D)), ((V)(36D))), Arr(((V)(34D)), ((V)(82D)), ((V)(38.2)), ((V)(64D))), Arr(((V)(34D)), ((V)(82D)), ((V)(66.2)), ((V)(92D))), Arr(((V)(34D)), ((V)(82D)), ((V)(94.2)), ((V)(132D))), Arr(((V)((-29D))), ((V)(29D)), ((V)(40D)), ((V)(135D)))))), Fn((V _arrowThis1048, int _argc1041, V c_1047, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
MC[] _mc1053 = _mc;
IC[] _ic1054 = _ic;
V q_1049 = default;
V k_1050 = default;
V M_1051 = default;
V f_1052 = default;
if (LtN(Call(face_59, V.Undef, c_1047, ((V)(0D)), ((V)(1D))), 0.05)) {
return NewObj(0).V;
}
q_1049 = InvokeC(c_1047, "p", ref _mc1053[92], ((V)(0D)), ((V)(104.4)), ((V)((-9D))));
k_1050 = GetC(c_1047, "k", ref _ic1054[28]);
M_1051 = Call(TOP_52, V.Undef, c_1047, ((V)(41.7)), ((V)((-4D))), ((V)(6D)));
f_1052 = Call(ell_51, V.Undef, c_1047, q_1049, ((V)((6D * ToNum(k_1050)))), ((V)((3.4 * ToNum(k_1050)))), ((V)("url(#q23sc)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.5;0.85;0.6;0.9;0.5")), ((V)(5D))), ((V)(0.7)));
f_1052 = ((V)(JsStrBuf.Begin().V(f_1052).S("<g transform=\"").V(M_1051).S("\"><path d=\"M0 -5.4H7.6V5.4H0Z\" fill=\"#fffaf0\" stroke=\"#d9cfb8\" stroke-width=\"0.2\" opacity=\"0\"><animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;1 1;-1 1;-1 1\" keyTimes=\"0;0.7;0.86;1\" dur=\"9s\" repeatCount=\"indefinite\"/>").S("<animate attributeName=\"opacity\" values=\"0;1;1;0\" keyTimes=\"0;0.68;0.86;1\" dur=\"9s\" repeatCount=\"indefinite\"/></path></g>").End()));
return Lit(ref _sh[138], _ln[138], Call(RG_50, V.Undef, ((V)("q23sc")), ((V)("#fff6d0")), ((V)("#ffd88a")), ((V)(0.9))), f_1052);
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[29]);
SetC(N_25, "lib23", Fn((V _arrowThis1062, int _argc1055, V S_1061, V _a1058, V _a1059, V _a1060, V[] _rest1056) => {
MC[] _mc1245 = _mc;
V WAL_1063 = default;
V WD_1064 = default;
V WL_1065 = default;
double W_1066 = 0;
double H_1067 = 0;
double D_1068 = 0;
double ZF_1069 = 0;
V BX_1070 = default;
WAL_1063 = ((V)("#5b3820"));
WD_1064 = ((V)("#4a2c18"));
WL_1065 = Call(shade_21, V.Undef, WAL_1063, ((V)(1.12)));
W_1066 = 170D;
H_1067 = 150D;
D_1068 = 38D;
ZF_1069 = (D_1068 / 2D);
BX_1070 = Arr(Arr(((V)((-53.75))), ((V)(50.5))), Arr(((V)(0D)), ((V)(51D))), Arr(((V)(53.75)), ((V)(50.5))));
return Lit(ref _sh[169], _ln[169], ((V)((W_1066 + 6D))), ((V)((D_1068 + 30D))), ((V)(156.4)), ((V)(110D)), Fn((V _arrowThis1077, int _argc1071, V _a1073, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
return Lit(ref _sh[140], _ln[140], ((V)(120D)), ((V)(80D)), ((V)("url(#gWarm)")));
}, 0, "glow", true), Fn((V _arrowThis1084, int _argc1078, V _a1080, V _a1081, V _a1082, V _a1083, V[] _rest1079) => {
MC[] _mc1090 = _mc;
V o_1085 = default;
V on_1086 = default;
V R_1087 = default;
V LC_1088 = default;
V HD_1089 = default;
o_1085 = Arr();
on_1086 = Call(glue_48, V.Undef, o_1085);
R_1087 = Call(R0_47, V.Undef, ((V)("lib23")));
PushC(o_1085, ref _mc1090[93], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1066)), ((V)(6D)), ((V)(D_1068)), WD_1064, Call(W__39, V.Undef, Lit(ref _sh[141], _ln[141], ((V)(0.6))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1090[95], Fn((V _arrowThis1098, int _argc1091, V sg_1097, V _a1094, V _a1095, V _a1096, V[] _rest1092) => {
MC[] _mc1099 = _mc;
return PushC(o_1085, ref _mc1099[94], Call(box_11, V.Undef, ((V)((ToNum(sg_1097) * ((W_1066 / 2D) - 3D)))), ((V)(6D)), ((V)(0D)), ((V)(6D)), ((V)((H_1067 - 6D))), ((V)(D_1068)), WAL_1063, Call(W__39, V.Undef, Lit(ref _sh[142], _ln[142], ((V)(0.8))))));
}, 1, "", true));
LC_1088 = Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)((W_1066 - 12D))), ((V)(34D)), ((V)(D_1068)), WAL_1063, Call(W__39, V.Undef, Lit(ref _sh[143], _ln[143], ((V)(0.4)))));
PushC(o_1085, ref _mc1090[96], LC_1088);
InvokeC(Arr(((V)((-65D))), ((V)((-39D))), ((V)((-13D))), ((V)(13D)), ((V)(39D)), ((V)(65D))), "forEach", ref _mc1090[97], Fn((V _arrowThis1108, int _argc1100, V x_1106, V i_1107, V _a1104, V _a1105, V[] _rest1101) => {
V DR_1109 = default;
DR_1109 = CallT(on_1086, V.Undef, LC_1088, Arr(Call(box_11, V.Undef, x_1106, ((V)(9D)), ((V)((ZF_1069 + 0.45))), ((V)(24D)), ((V)(28D)), ((V)(0.8)), WAL_1063, Call(W__39, V.Undef, Lit(ref _sh[144], _ln[144], ((V)(0.5)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1086, V.Undef, DR_1109, Arr(Call(box_11, V.Undef, x_1106, ((V)(12D)), ((V)((ZF_1069 + 1.15))), ((V)(18D)), ((V)(22D)), ((V)(0.6)), WL_1065, Call(W__39, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(1D))))), Call(ball_13, V.Undef, Add(x_1106, ((V)((NumTruthy((ToNum(i_1107) % 2D)) ? (-9.6) : 9.6)))), ((V)(24D)), ((V)((ZF_1069 + 1.5))), ((V)(1D)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(3D)), ((V)(8D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 2, "", true));
PushC(o_1085, ref _mc1090[98], Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(1D)), ((V)((W_1066 - 12D))), ((V)(3D)), ((V)((D_1068 + 2D))), WL_1065, Call(W__39, V.Undef, Lit(ref _sh[147], _ln[147], ((V)(0.6))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1090[100], Fn((V _arrowThis1117, int _argc1110, V sg_1116, V _a1113, V _a1114, V _a1115, V[] _rest1111) => {
MC[] _mc1118 = _mc;
return PushC(o_1085, ref _mc1118[99], Call(box_11, V.Undef, ((V)((ToNum(sg_1116) * 27D))), ((V)(43D)), ((V)(1D)), ((V)(3D)), ((V)(99D)), ((V)(36D)), WAL_1063, Call(W__39, V.Undef, Lit(ref _sh[148], _ln[148], ((V)(0.4))))));
}, 1, "", true));
InvokeC(BX_1070, "forEach", ref _mc1090[104], Fn((V _arrowThis1130, int _argc1119, V _a1121, V _a1122, V _a1123, V _a1124, V[] _rest1120) => {
MC[] _mc1142 = _mc;
V SBs_1131 = default;
V cx_1127 = default;
V bw_1129 = default;
{ V _t1125 = ListOf(_a1121);
{ V _t1126 = GetIdx(_t1125, 0D);
cx_1127 = _t1126; }
{ V _t1128 = GetIdx(_t1125, 1D);
bw_1129 = _t1128; }
}
SBs_1131 = InvokeC(Arr(((V)(76D)), ((V)(108D))), "map", ref _mc1142[102], Fn((V _arrowThis1139, int _argc1132, V y_1138, V _a1135, V _a1136, V _a1137, V[] _rest1133) => {
MC[] _mc1141 = _mc;
V SB_1140 = default;
SB_1140 = Call(box_11, V.Undef, cx_1127, y_1138, ((V)(0D)), bw_1129, ((V)(2.4)), ((V)(34D)), WAL_1063, Call(W__39, V.Undef, Lit(ref _sh[149], _ln[149], ((V)(0.4)))));
PushC(o_1085, ref _mc1141[101], SB_1140);
Call(on_1086, V.Undef, SB_1140, Arr(Call(slabX_15, V.Undef, cx_1127, Add(y_1138, ((V)(0.5))), ((V)(17.05)), ((V)((ToNum(bw_1129) - 1D))), ((V)(1.4)), ((V)(0.1)), WL_1065, Lit(ref _sh[150], _ln[150], ((V)(0D)), ((V)(1D)))), Call(slabX_15, V.Undef, cx_1127, Add(y_1138, ((V)(0.35))), ((V)(17.08)), ((V)((ToNum(bw_1129) - 1D))), ((V)(0.2)), ((V)(0.05)), ((V)("#2a170c")), Lit(ref _sh[151], _ln[151], ((V)(0D)), ((V)(1D)))), Call(slabX_15, V.Undef, cx_1127, Add(y_1138, ((V)(2.05))), ((V)(17.08)), ((V)((ToNum(bw_1129) - 1D))), ((V)(0.2)), ((V)(0.05)), ((V)("#2a170c")), Lit(ref _sh[152], _ln[152], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return SB_1140;
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(43D)), ((V)(30D))), Arr(((V)(78.4)), ((V)(27D))), Arr(((V)(110.4)), ((V)(28D)))), "forEach", ref _mc1142[103], Fn((V _arrowThis1155, int _argc1143, V _a1145, V j_1149, V _a1147, V _a1148, V[] _rest1144) => {
V y_1152 = default;
V hm_1154 = default;
{ V _t1150 = ListOf(_a1145);
{ V _t1151 = GetIdx(_t1150, 0D);
y_1152 = _t1151; }
{ V _t1153 = GetIdx(_t1150, 1D);
hm_1154 = _t1153; }
}
return Call(bk_71, V.Undef, o_1085, on_1086, R_1087, ((V)((ToNum(cx_1127) - (ToNum(bw_1129) / 2D)))), Add(cx_1127, ((V)((ToNum(bw_1129) / 2D)))), y_1152, ((V)((-16.8))), ((V)(28D)), hm_1154, deco_69, (Truthy(j_1149) ? GetIdx(SBs_1131, (ToNum(j_1149) - 1D)) : V.Null));
}, 2, "", true));
return default;
}, 1, "", true));
HD_1089 = Call(box_11, V.Undef, ((V)(0D)), ((V)(142D)), ((V)(1D)), ((V)((W_1066 - 12D))), ((V)(8D)), ((V)(36D)), WAL_1063, Call(W__39, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(0.4)))));
PushC(o_1085, ref _mc1090[105], HD_1089);
InvokeC(o_1085, "push", ref _mc1090[106], Call(box_11, V.Undef, ((V)(0D)), ((V)(H_1067)), ((V)(0D)), ((V)((W_1066 + 4D))), ((V)(3D)), ((V)((D_1068 + 4D))), WAL_1063, Call(W__39, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(0.8))))), Call(box_11, V.Undef, ((V)(0D)), ((V)((H_1067 + 3D))), ((V)((-1D))), ((V)((W_1066 + 10D))), ((V)(3.4)), ((V)((D_1068 + 8D))), WL_1065, Call(W__39, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(1D))))));
Call(on_1086, V.Undef, HD_1089, InvokeC(Arr(Call(rod_33, V.Undef, Arr(((V)((-77D))), ((V)(145D)), ((V)(23D))), Arr(((V)(77D)), ((V)(145D)), ((V)(23D))), ((V)(1.2)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[157], _ln[157], ((V)(10D)), ((V)(1D)))))), "concat", ref _mc1090[108], InvokeC(Arr(((V)((-72D))), ((V)((-26D))), ((V)(26D)), ((V)(72D))), "map", ref _mc1090[107], Fn((V _arrowThis1163, int _argc1156, V x_1162, V _a1159, V _a1160, V _a1161, V[] _rest1157) => {
return Call(rod_33, V.Undef, Arr(x_1162, ((V)(145D)), ((V)(19D))), Arr(x_1162, ((V)(145D)), ((V)(21.8))), ((V)(0.6)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(6D)))));
}, 1, "", true))));
InvokeC(BX_1070, "forEach", ref _mc1090[110], Fn((V _arrowThis1173, int _argc1164, V _a1166, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
MC[] _mc1176 = _mc;
V L_1174 = default;
V B_1175 = default;
V cx_1172 = default;
{ V _t1170 = ListOf(_a1166);
{ V _t1171 = GetIdx(_t1170, 0D);
cx_1172 = _t1171; }
}
L_1174 = Arr(Call(rod_33, V.Undef, Arr(((V)((ToNum(cx_1172) - 8D))), ((V)(144D)), ((V)(19D))), Arr(((V)((ToNum(cx_1172) - 8D))), ((V)(141.6)), ((V)(21.6))), ((V)(0.4)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[158], _ln[158], ((V)(5D))))), Call(rod_33, V.Undef, Arr(Add(cx_1172, ((V)(8D))), ((V)(144D)), ((V)(19D))), Arr(Add(cx_1172, ((V)(8D))), ((V)(141.6)), ((V)(21.6))), ((V)(0.4)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[159], _ln[159], ((V)(5D))))));
B_1175 = Call(slabX_15, V.Undef, cx_1172, ((V)(139.6)), ((V)(22.6)), ((V)(24D)), ((V)(2D)), ((V)(3D)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[160], _ln[160], ((V)(0.8)), ((V)(1D)))));
Call(on_1086, V.Undef, HD_1089, InvokeC(L_1174, "concat", ref _mc1176[109], Arr(B_1175)));
Call(on_1086, V.Undef, B_1175, Arr(Call(slabX_15, V.Undef, cx_1172, ((V)(139.7)), ((V)(24.15)), ((V)(22D)), ((V)(0.6)), ((V)(0.1)), ((V)("#fff4d0")), Call(em_44, V.Undef, Lit(ref _sh[161], _ln[161], ((V)(0D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
return o_1085;
return default;
}, 0, "build", true), InvokeC(Call(backL_66, V.Undef, FnTup((V _arrowThis1232, int _argc1226, V _a1228, V _a1229, V _a1230, V _a1231, V[] _rest1227) => {
return new Tup(Call(slab_14, V.Undef, ((V)(0D)), ((V)(43D)), ((V)((((-D_1068) / 2D) + 1D))), ((V)((W_1066 - 12D))), ((V)(99D)), ((V)(2D)), WD_1064, Call(W__39, V.Undef, Lit(ref _sh[167], _ln[167], ((V)(0D))))));
}, 0, "", true), Arr(((V)((-16.95))), InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(BX_1070, "map", ref _mc1245[114], FnTup((V _arrowThis1244, int _argc1233, V _a1235, V _a1236, V _a1237, V _a1238, V[] _rest1234) => {
V cx_1241 = default;
V bw_1243 = default;
{ V _t1239 = ListOf(_a1235);
{ V _t1240 = GetIdx(_t1239, 0D);
cx_1241 = _t1240; }
{ V _t1242 = GetIdx(_t1239, 1D);
bw_1243 = _t1242; }
}
return new Tup(Arr(((V)((ToNum(cx_1241) - (ToNum(bw_1243) / 2D)))), Add(cx_1241, ((V)((ToNum(bw_1243) / 2D)))), ((V)(43D)), ((V)(76D))), Arr(((V)((ToNum(cx_1241) - (ToNum(bw_1243) / 2D)))), Add(cx_1241, ((V)((ToNum(bw_1243) / 2D)))), ((V)(78.4)), ((V)(108D))), Arr(((V)((ToNum(cx_1241) - (ToNum(bw_1243) / 2D)))), Add(cx_1241, ((V)((ToNum(bw_1243) / 2D)))), ((V)(110.4)), ((V)(142D))));
}, 1, "", true))).V))), "concat", ref _mc1245[115], Arr(Lit(ref _sh[166], _ln[166], Fn((V _arrowThis1183, int _argc1177, V _a1179, V _a1180, V _a1181, V _a1182, V[] _rest1178) => {
MC[] _mc1206 = _mc;
V o_1184 = default;
V lz_1185 = default;
V WR_1186 = default;
o_1184 = Arr();
lz_1185 = Fn((V _arrowThis1194, int _argc1187, V y_1193, V _a1190, V _a1191, V _a1192, V[] _rest1188) => {
return ((V)((34D - ((ToNum(y_1193) / 145D) * 11D))));
}, 1, "", true);
WR_1186 = ((V)("#7a4a2a"));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1206[112], Fn((V _arrowThis1202, int _argc1195, V sg_1201, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
MC[] _mc1205 = _mc;
double x_1203 = 0;
x_1203 = (ToNum(sg_1201) * 9D);
InvokeC(o_1184, "push", ref _mc1205[111], Call(rod_33, V.Undef, Arr(((V)(x_1203)), ((V)(2D)), ((V)(H1204(2D)))), Arr(((V)(x_1203)), ((V)(143.4)), ((V)(H1204(143.4)))), ((V)(1.1)), WR_1186, Call(W__39, V.Undef, Lit(ref _sh[162], _ln[162], ((V)(8D))))), Call(ball_13, V.Undef, ((V)(x_1203)), ((V)(1.8)), ((V)(H1204(0D))), ((V)(1.8)), ((V)("#2c2d31")), Call(M__40, V.Undef, Lit(ref _sh[163], _ln[163], ((V)(3D)), ((V)(8D))))), Call(box_11, V.Undef, ((V)(x_1203)), ((V)(142.4)), ((V)(23.2)), ((V)(2D)), ((V)(3.6)), ((V)(2.6)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[164], _ln[164], ((V)(0.6))))));
return default;
}, 1, "", true));
Call(rep_45, V.Undef, ((V)(9D)), Fn((V _arrowThis1214, int _argc1207, V i_1213, V _a1210, V _a1211, V _a1212, V[] _rest1208) => {
MC[] _mc1216 = _mc;
double y_1215 = 0;
y_1215 = (14D + (ToNum(i_1213) * 14.5));
PushC(o_1184, ref _mc1216[113], Call(rod_33, V.Undef, Arr(((V)((-7.9))), ((V)(y_1215)), ((V)(H1204(y_1215)))), Arr(((V)(7.9)), ((V)(y_1215)), ((V)(H1204(y_1215)))), ((V)(0.9)), ((V)("#8a5a34")), Call(W__39, V.Undef, Lit(ref _sh[165], _ln[165], ((V)(6D))))));
return default;
}, 1, "", true));
return o_1184;
return default;
}, 0, "build", true), Fn((V _arrowThis1225, int _argc1217, V p_1223, V s_1224, V _a1221, V _a1222, V[] _rest1218) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_1223), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(slide_63, V.Undef, p_1223, Arr(((V)(0D)), ((V)((-48D))), ((V)((-48D))), ((V)(46D)), ((V)(46D)), ((V)(0D))), V.Null, ((V)(34D)), ((V)("0;0.16;0.36;0.6;0.82;1")))).V(s_1224).S("</g>").End() : "")));
}, 2, "wrap", true)))), Fn((V _arrowThis1253, int _argc1246, V c_1252, V _a1249, V _a1250, V _a1251, V[] _rest1247) => {
MC[] _mc1267 = _mc;
JsStrBuf f_1254 = null;
if (LtN(Call(face_59, V.Undef, c_1252, ((V)(0D)), ((V)(1D))), 0.2)) {
return NewObj(0).V;
}
f_1254 = new JsStrBuf("");
InvokeC(BX_1070, "forEach", ref _mc1267[116], Fn((V _arrowThis1265, int _argc1255, V _a1257, V i_1261, V _a1259, V _a1260, V[] _rest1256) => {
V cx_1264 = default;
{ V _t1262 = ListOf(_a1257);
{ V _t1263 = GetIdx(_t1262, 0D);
cx_1264 = _t1263; }
}
return ((V)(f_1254.S("<path d=\"").V(Call(qd_61, V.Undef, c_1252, Arr(Arr(((V)((ToNum(cx_1264) - 11D))), ((V)(139.4)), ((V)(21D))), Arr(Add(cx_1264, ((V)(11D))), ((V)(139.4)), ((V)(21D))), Arr(Add(cx_1264, ((V)(22D))), ((V)(100D)), ((V)(16D))), Arr(((V)((ToNum(cx_1264) - 22D))), ((V)(100D)), ((V)(16D)))))).S("\" fill=\"url(#q23pl)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.55")), ((V)(7D)), ((V)(H1266(((-ToNum(i_1261)) * 1.6)))))).S("</path>").Str));
}, 2, "", true));
return Lit(ref _sh[168], _ln[168], ((V)("<linearGradient id=\"q23pl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff1c4\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#fff1c4\" stop-opacity=\"0\"/></linearGradient>")), ((V)(f_1254.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[30]);
SetC(N_25, "arc23", Fn((V _arrowThis1275, int _argc1268, V S_1274, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
V FRM_1276 = default;
V EDG_1277 = default;
double W_1278 = 0;
double H_1279 = 0;
double D_1280 = 0;
double COLS_1281 = 0;
double ROWS_1282 = 0;
double x0_1283 = 0;
double y0_1284 = 0;
double cw_1285 = 0;
double rh_1286 = 0;
V LED_1287 = default;
double GX_1288 = 0;
FRM_1276 = ((V)("#2e3036"));
EDG_1277 = ((V)("#b9c0c8"));
W_1278 = 172D;
H_1279 = 150D;
D_1280 = 26D;
COLS_1281 = 5D;
ROWS_1282 = 4D;
x0_1283 = (((-W_1278) / 2D) + 4D);
y0_1284 = 10D;
cw_1285 = ((W_1278 - 8D) / COLS_1281);
rh_1286 = ((H_1279 - 16D) / ROWS_1282);
LED_1287 = Arr(((V)("#cfe9ff")), ((V)("#ffe7c2")), ((V)("#e2d4ff")), ((V)("#c9fff0")), ((V)("#ffd9c9")));
GX_1288 = (x0_1283 + 12D);
return Lit(ref _sh[209], _ln[209], ((V)((W_1278 + 6D))), ((V)((D_1280 + 16D))), ((V)(H_1279)), ((V)(110D)), Fn((V _arrowThis1295, int _argc1289, V _a1291, V _a1292, V _a1293, V _a1294, V[] _rest1290) => {
MC[] _mc1302 = _mc;
V o_1296 = default;
V on_1297 = default;
V R_1298 = default;
V BS_1299 = default;
V BKS_1300 = default;
V TP_1301 = default;
o_1296 = Arr();
on_1297 = Call(glue_48, V.Undef, o_1296);
R_1298 = Call(R0_47, V.Undef, ((V)("arc23")));
BS_1299 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1278)), ((V)(y0_1284)), ((V)(D_1280)), FRM_1276, Call(M__40, V.Undef, Lit(ref _sh[170], _ln[170], ((V)(0.8)))));
PushC(o_1296, ref _mc1302[117], BS_1299);
BKS_1300 = Call(slab_14, V.Undef, ((V)(0D)), ((V)(y0_1284)), ((V)((((-D_1280) / 2D) + 1D))), ((V)((W_1278 - 8D))), ((V)((H_1279 - 16D))), ((V)(2D)), ((V)("#15171c")), Call(M__40, V.Undef, Lit(ref _sh[171], _ln[171], ((V)(0D)))));
PushC(o_1296, ref _mc1302[118], BKS_1300);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1302[120], Fn((V _arrowThis1310, int _argc1303, V sg_1309, V _a1306, V _a1307, V _a1308, V[] _rest1304) => {
MC[] _mc1311 = _mc;
return PushC(o_1296, ref _mc1311[119], Call(box_11, V.Undef, ((V)((ToNum(sg_1309) * ((W_1278 / 2D) - 2D)))), ((V)(y0_1284)), ((V)(0D)), ((V)(4D)), ((V)((H_1279 - 16D))), ((V)(D_1280)), FRM_1276, Call(M__40, V.Undef, Lit(ref _sh[172], _ln[172], ((V)(0.6))))));
}, 1, "", true));
TP_1301 = Call(box_11, V.Undef, ((V)(0D)), ((V)((H_1279 - 6D))), ((V)(0D)), ((V)(W_1278)), ((V)(6D)), ((V)(D_1280)), FRM_1276, Call(M__40, V.Undef, Lit(ref _sh[173], _ln[173], ((V)(0.8)))));
PushC(o_1296, ref _mc1302[121], TP_1301);
Call(on_1297, V.Undef, TP_1301, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)((H_1279 - 4D))), ((V)(((D_1280 / 2D) + 0.05))), ((V)((W_1278 - 2D))), ((V)(1.2)), ((V)(0.1)), EDG_1277, Call(M__40, V.Undef, Lit(ref _sh[174], _ln[174], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(rep_45, V.Undef, ((V)((COLS_1281 - 1D))), Fn((V _arrowThis1319, int _argc1312, V i_1318, V _a1315, V _a1316, V _a1317, V[] _rest1313) => {
MC[] _mc1321 = _mc;
V DV_1320 = default;
DV_1320 = Call(box_11, V.Undef, ((V)((x0_1283 + (cw_1285 * ToNum(Add(i_1318, ((V)(1D)))))))), ((V)(y0_1284)), ((V)(1D)), ((V)(2D)), ((V)((H_1279 - 16D))), ((V)((D_1280 - 2D))), FRM_1276, Call(M__40, V.Undef, Lit(ref _sh[175], _ln[175], ((V)(0.3)))));
PushC(o_1296, ref _mc1321[122], DV_1320);
Call(on_1297, V.Undef, DV_1320, Arr(Call(box_11, V.Undef, ((V)((x0_1283 + (cw_1285 * ToNum(Add(i_1318, ((V)(1D)))))))), ((V)(y0_1284)), ((V)(((D_1280 / 2D) + 0.05))), ((V)(2D)), ((V)((H_1279 - 16D))), ((V)(0.1)), EDG_1277, Call(M__40, V.Undef, Lit(ref _sh[176], _ln[176], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
Call(rep_45, V.Undef, ((V)(COLS_1281)), Fn((V _arrowThis1329, int _argc1322, V i_1328, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
double xa_1330 = 0;
double xb_1331 = 0;
xa_1330 = ((x0_1283 + (cw_1285 * ToNum(i_1328))) + (Truthy(i_1328) ? 1D : 0D));
xb_1331 = ((x0_1283 + (cw_1285 * ToNum(Add(i_1328, ((V)(1D)))))) - (LtN(i_1328, (COLS_1281 - 1D)) ? 1D : 0D));
Call(rep_45, V.Undef, ((V)((ROWS_1282 - 1D))), Fn((V _arrowThis1339, int _argc1332, V j_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
MC[] _mc1341 = _mc;
V SB_1340 = default;
SB_1340 = Call(box_11, V.Undef, ((V)(((xa_1330 + xb_1331) / 2D))), ((V)(((y0_1284 + (rh_1286 * ToNum(Add(j_1338, ((V)(1D)))))) - 1D))), ((V)(1D)), ((V)((xb_1331 - xa_1330))), ((V)(2D)), ((V)((D_1280 - 2D))), FRM_1276, Call(M__40, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(0.2)))));
PushC(o_1296, ref _mc1341[123], SB_1340);
Call(on_1297, V.Undef, SB_1340, Arr(Call(slabX_15, V.Undef, ((V)(((xa_1330 + xb_1331) / 2D))), ((V)(((y0_1284 + (rh_1286 * ToNum(Add(j_1338, ((V)(1D)))))) - 1D))), ((V)(((D_1280 / 2D) + 0.05))), ((V)((xb_1331 - xa_1330))), ((V)(2D)), ((V)(0.1)), EDG_1277, Call(M__40, V.Undef, Lit(ref _sh[178], _ln[178], ((V)(0D)), ((V)(1D))))), Call(box_11, V.Undef, ((V)(((xa_1330 + xb_1331) / 2D))), ((V)(((y0_1284 + (rh_1286 * ToNum(Add(j_1338, ((V)(1D)))))) - 0.6))), ((V)(((D_1280 / 2D) + 0.17))), ((V)(6D)), ((V)(1.2)), ((V)(0.05)), ((V)("#f6f6f2")), Lit(ref _sh[179], _ln[179], ((V)(0.1)), ((V)(1D)))), Call(box_11, V.Undef, ((V)((((xa_1330 + xb_1331) / 2D) - 1D))), ((V)(((y0_1284 + (rh_1286 * ToNum(Add(j_1338, ((V)(1D)))))) - 0.2))), ((V)(((D_1280 / 2D) + 0.2))), ((V)(3D)), ((V)(0.2)), ((V)(0.03)), ((V)("#2c2d31")), Lit(ref _sh[180], _ln[180], ((V)(0D)), ((V)(1D)))), Call(slabX_15, V.Undef, ((V)(((xa_1330 + xb_1331) / 2D))), ((V)(((y0_1284 + (rh_1286 * ToNum(Add(j_1338, ((V)(1D)))))) - 1.4))), ((V)(((D_1280 / 2D) - 1.4))), ((V)(((xb_1331 - xa_1330) - 2D))), ((V)(0.4)), ((V)(0.5)), ((V)("#ffffff")), Call(em_44, V.Undef, Lit(ref _sh[181], _ln[181], ((V)(0D)))))));
return default;
}, 1, "", true));
Call(rep_45, V.Undef, ((V)(ROWS_1282)), Fn((V _arrowThis1349, int _argc1342, V j_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
MC[] _mc1366 = _mc;
double cx_1350 = 0;
double b_1351 = 0;
double t_1352 = 0;
double hh_1353 = 0;
double zc_1354 = 0;
double kind_1355 = 0;
cx_1350 = (x0_1283 + (cw_1285 * ToNum(Add(i_1328, ((V)(0.5))))));
b_1351 = ((y0_1284 + (rh_1286 * ToNum(j_1348))) + (Truthy(j_1348) ? 1D : 0D));
t_1352 = ((y0_1284 + (rh_1286 * ToNum(Add(j_1348, ((V)(1D)))))) - (LtN(j_1348, (ROWS_1282 - 1D)) ? 1D : 0D));
hh_1353 = (t_1352 - b_1351);
zc_1354 = (-1D);
kind_1355 = System.Math.Floor((ToNum(Call(R_1298, V.Undef)) * 6D));
Call(on_1297, V.Undef, BKS_1300, Arr(Call(box_11, V.Undef, ((V)(cx_1350)), ((V)((b_1351 + 1.4))), ((V)((((-D_1280) / 2D) + 2.05))), ((V)((cw_1285 - 6D))), ((V)((hh_1353 - 3.4))), ((V)(0.1)), GetIdx(LED_1287, (ToNum(Add(((V)((ToNum(i_1328) * 2D))), j_1348)) % 5D)), Call(em_44, V.Undef, Lit(ref _sh[182], _ln[182], ((V)(1D)), ((V)(0.55)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
if ((kind_1355 == 0D)) {
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1363, int _argc1356, V k_1362, V _a1359, V _a1360, V _a1361, V[] _rest1357) => {
MC[] _mc1365 = _mc;
V A_1364 = default;
A_1364 = Call(box_11, V.Undef, ((V)(((cx_1350 - 9.4) + (ToNum(k_1362) * 9.4)))), ((V)(b_1351)), ((V)(zc_1354)), ((V)(8.4)), ((V)(10D)), ((V)(15D)), GetK(Arr(((V)("#d8cdb8")), ((V)("#c9bba0")), ((V)("#e2d6c0"))), k_1362), Lit(ref _sh[183], _ln[183], ((V)(0.5)), ((V)("fab"))));
PushC(o_1296, ref _mc1365[124], A_1364);
Call(on_1297, V.Undef, A_1364, Arr(Call(box_11, V.Undef, ((V)(((cx_1350 - 9.4) + (ToNum(k_1362) * 9.4)))), ((V)((b_1351 + 5.4))), ((V)((zc_1354 + 7.55))), ((V)(4.6)), ((V)(2.4)), ((V)(0.1)), ((V)("#ffffff")), Lit(ref _sh[184], _ln[184], ((V)(0.2)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(((cx_1350 - 9.4) + (ToNum(k_1362) * 9.4)))), ((V)((b_1351 + 8D))), ((V)((zc_1354 + 7.55))), ((V)(3.6)), ((V)(1D)), ((V)(0.1)), ((V)("#5a4a3a")), Lit(ref _sh[185], _ln[185], ((V)(0.4)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
} else {
if ((kind_1355 == 1D)) {
Call(bk_71, V.Undef, o_1296, on_1297, R_1298, ((V)(((cx_1350 - (cw_1285 / 2D)) + 1.6))), ((V)(((cx_1350 + (cw_1285 / 2D)) - 1.6))), ((V)(b_1351)), ((V)((((-D_1280) / 2D) + 2.4))), ((V)(15D)), ((V)((hh_1353 - 5D))), V.Null);
} else {
if ((kind_1355 == 2D)) {
InvokeC(o_1296, "push", ref _mc1366[125], Call(cyl_12, V.Undef, ((V)((cx_1350 - 5D))), ((V)(b_1351)), ((V)(zc_1354)), ((V)(4.6)), ((V)(15D)), GetIdx(Arr(((V)("#2c2d31")), ((V)("#e9e4da")), ((V)("#3f6a8a"))), System.Math.Floor((ToNum(Call(R_1298, V.Undef)) * 3D))), Lit(ref _sh[186], _ln[186], ((V)(16D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(15D)), ((V)(0D)), ((V)(0.75)))))), Call(cyl_12, V.Undef, ((V)((cx_1350 + 6D))), ((V)(b_1351)), ((V)((zc_1354 + 2D))), ((V)(3.2)), ((V)(8D)), ((V)("#c8693f")), Lit(ref _sh[187], _ln[187], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D)))))));
} else {
if ((kind_1355 == 3D)) {
InvokeC(o_1296, "push", ref _mc1366[126], Call(box_11, V.Undef, ((V)(cx_1350)), ((V)(b_1351)), ((V)(zc_1354)), ((V)(10D)), ((V)(4D)), ((V)(10D)), ((V)("#1d1e22")), Call(M__40, V.Undef, Lit(ref _sh[188], _ln[188], ((V)(0.6))))), Call(ball_13, V.Undef, ((V)(cx_1350)), ((V)((b_1351 + 10D))), ((V)(zc_1354)), ((V)(6D)), GetIdx(Arr(((V)("#d4a548")), ((V)("#d5dde2")), ((V)("#e9e4da"))), System.Math.Floor((ToNum(Call(R_1298, V.Undef)) * 3D))), Call(M__40, V.Undef, Lit(ref _sh[189], _ln[189], ((V)(7D)), ((V)(16D)), ((V)(1D))))));
} else {
if ((kind_1355 == 4D)) {
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1374, int _argc1367, V k_1373, V _a1370, V _a1371, V _a1372, V[] _rest1368) => {
MC[] _mc1377 = _mc;
double x_1375 = 0;
V J_1376 = default;
x_1375 = ((cx_1350 - 9D) + (ToNum(k_1373) * 9D));
J_1376 = Call(cyl_12, V.Undef, ((V)(x_1375)), ((V)(b_1351)), ((V)(zc_1354)), ((V)(3.4)), ((V)((10D + (ToNum(k_1373) * 2D)))), ((V)("#dff2f8")), Lit(ref _sh[190], _ln[190], ((V)(14D)), ((V)(0.38)), ((V)(1D))));
PushC(o_1296, ref _mc1377[127], J_1376);
Call(on_1297, V.Undef, J_1376, Arr(Call(cyl_12, V.Undef, ((V)(x_1375)), ((V)((b_1351 + 0.3))), ((V)(zc_1354)), ((V)(2.9)), ((V)((5D + (ToNum(k_1373) * 2D)))), GetK(Arr(((V)("#9fcf6a")), ((V)("#ffb45a")), ((V)("#7fb2ff"))), k_1373), Lit(ref _sh[191], _ln[191], ((V)(12D)), ((V)(0.8)))), Call(cyl_12, V.Undef, ((V)(x_1375)), ((V)(((b_1351 + 10D) + (ToNum(k_1373) * 2D)))), ((V)(zc_1354)), ((V)(3D)), ((V)(1.4)), ((V)("#2c2d31")), Call(M__40, V.Undef, Lit(ref _sh[192], _ln[192], ((V)(12D)))))));
return default;
}, 1, "", true));
} else {
InvokeC(o_1296, "push", ref _mc1366[128], Call(box_11, V.Undef, ((V)(cx_1350)), ((V)(b_1351)), ((V)(zc_1354)), ((V)(14D)), ((V)(2D)), ((V)(10D)), ((V)("#1d1e22")), Call(M__40, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(0.5))))), Call(box_11, V.Undef, ((V)(cx_1350)), ((V)((b_1351 + 2D))), ((V)(zc_1354)), ((V)(8D)), ((V)(8D)), ((V)(8D)), ((V)("#9ff0ff")), Call(em_44, V.Undef, Lit(ref _sh[194], _ln[194], ((V)(0.8)), ((V)(0.55)), ((V)(0D))))));
}
}
}
}
}
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_1297, V.Undef, BS_1299, Arr(Call(rod_33, V.Undef, Arr(((V)((-80D))), ((V)(7D)), ((V)(((D_1280 / 2D) + 1.4)))), Arr(((V)(80D)), ((V)(7D)), ((V)(((D_1280 / 2D) + 1.4)))), ((V)(1D)), CH_28, Call(M__40, V.Undef, Lit(ref _sh[195], _ln[195], ((V)(8D)), ((V)(1D))))), Call(box_11, V.Undef, ((V)(68D)), ((V)(2.4)), ((V)(((D_1280 / 2D) + 0.15))), ((V)(16D)), ((V)(4.4)), ((V)(0.2)), ((V)("#0e1a24")), Lit(ref _sh[196], _ln[196], ((V)(0.6)), ((V)(1D))))));
Call(on_1297, V.Undef, TP_1301, Arr(Call(rod_33, V.Undef, Arr(((V)((-80D))), ((V)((H_1279 - 3D))), ((V)(((D_1280 / 2D) + 1.4)))), Arr(((V)(80D)), ((V)((H_1279 - 3D))), ((V)(((D_1280 / 2D) + 1.4)))), ((V)(1D)), CH_28, Call(M__40, V.Undef, Lit(ref _sh[197], _ln[197], ((V)(8D)), ((V)(1D)))))));
return o_1296;
return default;
}, 0, "build", true), Arr(Lit(ref _sh[202], _ln[202], Fn((V _arrowThis1384, int _argc1378, V _a1380, V _a1381, V _a1382, V _a1383, V[] _rest1379) => {
return Arr(Call(box_11, V.Undef, ((V)(GX_1288)), ((V)((y0_1284 - 0.4))), ((V)(((D_1280 / 2D) + 3.6))), ((V)(3D)), ((V)(((H_1279 - (2D * y0_1284)) + 0.8))), ((V)(2.4)), ((V)("#c9ced3")), Call(M__40, V.Undef, Lit(ref _sh[198], _ln[198], ((V)(0.6)), ((V)(1D))))), Call(box_11, V.Undef, ((V)(GX_1288)), ((V)(4.6)), ((V)(((D_1280 / 2D) + 3D))), ((V)(8D)), ((V)(5D)), ((V)(3.6)), ((V)("#2c2d31")), Call(M__40, V.Undef, Lit(ref _sh[199], _ln[199], ((V)(1D))))), Call(box_11, V.Undef, ((V)(GX_1288)), ((V)((H_1279 - 9.6))), ((V)(((D_1280 / 2D) + 3D))), ((V)(8D)), ((V)(5D)), ((V)(3.6)), ((V)("#2c2d31")), Call(M__40, V.Undef, Lit(ref _sh[200], _ln[200], ((V)(1D))))), Call(box_11, V.Undef, ((V)(GX_1288)), ((V)((H_1279 - 8.6))), ((V)(((D_1280 / 2D) + 4.85))), ((V)(4D)), ((V)(1D)), ((V)(0.1)), ((V)("#4fe0ff")), Call(em_44, V.Undef, Lit(ref _sh[201], _ln[201], ((V)(0.3))))));
}, 0, "build", true), Fn((V _arrowThis1393, int _argc1385, V p_1391, V s_1392, V _a1389, V _a1390, V[] _rest1386) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_1391), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(slide_63, V.Undef, p_1391, Arr(((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(66D)), ((V)(132D)), ((V)(132D)), ((V)(0D))), V.Null, ((V)(22D)), ((V)("0;0.1;0.3;0.45;0.65;0.8;1")))).V(s_1392).S("</g>").End() : "")));
}, 2, "wrap", true)), Lit(ref _sh[207], _ln[207], Fn((V _arrowThis1400, int _argc1394, V _a1396, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
MC[] _mc1403 = _mc;
V o_1401 = default;
V A_1402 = default;
o_1401 = Arr();
A_1402 = Call(box_11, V.Undef, ((V)(GX_1288)), ((V)(70D)), ((V)(((D_1280 / 2D) + 7.3))), ((V)(8D)), ((V)(7D)), ((V)(5D)), ((V)("#2c2d31")), Call(M__40, V.Undef, Lit(ref _sh[203], _ln[203], ((V)(1.2)))));
InvokeC(o_1401, "push", ref _mc1403[129], A_1402, Call(box_11, V.Undef, ((V)(GX_1288)), ((V)(62D)), ((V)(((D_1280 / 2D) + 7.3))), ((V)(7D)), ((V)(8D)), ((V)(5D)), ((V)("#d8cdb8")), Lit(ref _sh[204], _ln[204], ((V)(0.5)), ((V)("fab")))));
Call(Call(glue_48, V.Undef, o_1401), V.Undef, A_1402, Arr(Call(box_11, V.Undef, ((V)(GX_1288)), ((V)(73.4)), ((V)(((D_1280 / 2D) + 9.85))), ((V)(4D)), ((V)(1.2)), ((V)(0.1)), ((V)("#4fe0ff")), Call(em_44, V.Undef, Lit(ref _sh[205], _ln[205], ((V)(0.4))))), Call(box_11, V.Undef, ((V)((GX_1288 - 2.6))), ((V)(71D)), ((V)(((D_1280 / 2D) + 9.85))), ((V)(1D)), ((V)(1D)), ((V)(0.1)), ((V)("#ff5a5a")), Call(em_44, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(0.4)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_1401;
return default;
}, 0, "build", true), Fn((V _arrowThis1412, int _argc1404, V p_1410, V s_1411, V _a1408, V _a1409, V[] _rest1405) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_1410), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(slide_63, V.Undef, p_1410, Arr(((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(66D)), ((V)(132D)), ((V)(132D)), ((V)(0D))), V.Null, ((V)(22D)), ((V)("0;0.1;0.3;0.45;0.65;0.8;1")))).S("<g>").V(Call(slide_63, V.Undef, p_1410, Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)((-28D))), ((V)(0D)), ((V)(36D)), ((V)(0D))), ((V)(22D)), ((V)("0;0.2;0.3;0.55;0.65;0.9;1")))).V(s_1411).S("</g></g>").End() : "")));
}, 2, "wrap", true))), Fn((V _arrowThis1420, int _argc1413, V c_1419, V _a1416, V _a1417, V _a1418, V[] _rest1414) => {
JsStrBuf f_1421 = null;
if (LtN(Call(face_59, V.Undef, c_1419, ((V)(0D)), ((V)(1D))), 0.1)) {
return NewObj(0).V;
}
f_1421 = new JsStrBuf("");
Call(rep_45, V.Undef, ((V)(5D)), Fn((V _arrowThis1429, int _argc1422, V i_1428, V _a1425, V _a1426, V _a1427, V[] _rest1423) => {
MC[] _mc1431 = _mc;
IC[] _ic1432 = _ic;
V q_1430 = default;
q_1430 = InvokeC(c_1419, "p", ref _mc1431[130], ((V)((62D + (ToNum(i_1428) * 2.6)))), ((V)(4.6)), ((V)(((D_1280 / 2D) + 0.3))));
f_1421.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(q_1430, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_1430, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(GetC(c_1419, "k", ref _ic1432[31]))))))).S("\" fill=\"").V(GetK(Arr(((V)("#4fe0ff")), ((V)("#7fff9a")), ((V)("#ffd66b")), ((V)("#4fe0ff")), ((V)("#ff7a7a"))), i_1428)).S("\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)(H1266((1.2 + (ToNum(i_1428) * 0.37))))), ((V)(H1266(((-ToNum(i_1428)) * 0.3)))))).S("</circle>");
return default;
}, 1, "", true));
return Lit(ref _sh[208], _ln[208], ((V)(f_1421.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[32]);
SetC(N_25, "faux23", Fn((V _arrowThis1440, int _argc1433, V S_1439, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
V MO_1441 = default;
Tup BRK_1442 = default;
double W_1443 = 0;
double D_1444 = 0;
double OX_1445 = 0;
double OY_1446 = 0;
double HY_1447 = 0;
double MY_1448 = 0;
double ZF_1449 = 0;
MO_1441 = ((V)("#d8cbb6"));
BRK_1442 = new Tup(((V)("#b4553c")), ((V)("#a84a34")), ((V)("#c0634a")));
W_1443 = 120D;
D_1444 = 30D;
OX_1445 = 26D;
OY_1446 = 45.4;
HY_1447 = 4D;
MY_1448 = 74D;
ZF_1449 = (D_1444 / 2D);
return Lit(ref _sh[248], _ln[248], ((V)((W_1443 + 12D))), ((V)((D_1444 + 16D))), Fn((V _arrowThis1456, int _argc1450, V _a1452, V _a1453, V _a1454, V _a1455, V[] _rest1451) => {
return Lit(ref _sh[210], _ln[210], ((V)(14D)), ((V)(60D)));
}, 0, "glow", true), Fn((V _arrowThis1463, int _argc1457, V _a1459, V _a1460, V _a1461, V _a1462, V[] _rest1458) => {
MC[] _mc1473 = _mc;
V o_1464 = default;
V on_1465 = default;
V HE_1466 = default;
V PLf_1467 = default;
V PRt_1468 = default;
V LT_1469 = default;
V MT_1470 = default;
V HT_1471 = default;
V GR_1472 = default;
o_1464 = Arr();
on_1465 = Call(glue_48, V.Undef, o_1464);
HE_1466 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)((W_1443 + 8D))), ((V)(HY_1447)), ((V)((D_1444 + 8D))), ((V)("#6f6a64")), Lit(ref _sh[211], _ln[211], ((V)(0.6)), ((V)("cer"))));
PushC(o_1464, ref _mc1473[131], HE_1466);
Call(on_1465, V.Undef, HE_1466, InvokeC(InvokeC(Arr(((V)((-5D))), ((V)(4D)), ((V)(13D))), "map", ref _mc1473[132], Fn((V _arrowThis1489, int _argc1482, V z_1488, V _a1485, V _a1486, V _a1487, V[] _rest1483) => {
return Call(slabX_15, V.Undef, ((V)(0D)), ((V)((HY_1447 + 0.02))), z_1488, ((V)((W_1443 + 6D))), ((V)(0.05)), ((V)(0.25)), ((V)("#55504a")), Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)(1D))));
}, 1, "", true)), "concat", ref _mc1473[133], Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis1481, int _argc1474, V i_1480, V _a1477, V _a1478, V _a1479, V[] _rest1475) => {
return Call(box_11, V.Undef, ((V)(((-48D) + (ToNum(i_1480) * 16D)))), ((V)((HY_1447 + 0.02))), ((V)(4D)), ((V)(0.25)), ((V)(0.05)), ((V)((D_1444 + 6D))), ((V)("#55504a")), Lit(ref _sh[212], _ln[212], ((V)(0D)), ((V)(1D))));
}, 1, "", true))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
PLf_1467 = Call(box_11, V.Undef, ((V)((-43D))), ((V)(HY_1447)), ((V)(1D)), ((V)(34D)), ((V)((OY_1446 - HY_1447))), ((V)((D_1444 - 2D))), MO_1441, Call(W__39, V.Undef, Lit(ref _sh[214], _ln[214], ((V)(0.4)))));
PRt_1468 = Call(box_11, V.Undef, ((V)(43D)), ((V)(HY_1447)), ((V)(1D)), ((V)(34D)), ((V)((OY_1446 - HY_1447))), ((V)((D_1444 - 2D))), MO_1441, Call(W__39, V.Undef, Lit(ref _sh[215], _ln[215], ((V)(0.4)))));
LT_1469 = Call(box_11, V.Undef, ((V)(0D)), ((V)(OY_1446)), ((V)(0D)), ((V)(W_1443)), ((V)((MY_1448 - OY_1446))), ((V)(D_1444)), MO_1441, Call(W__39, V.Undef, Lit(ref _sh[216], _ln[216], ((V)(0.4)))));
InvokeC(o_1464, "push", ref _mc1473[134], PLf_1467, PRt_1468, LT_1469);
PushC(o_1464, ref _mc1473[135], Call(box_11, V.Undef, ((V)(0D)), ((V)(HY_1447)), ((V)(((-ZF_1449) + 1D))), ((V)(W_1443)), ((V)((OY_1446 - HY_1447))), ((V)(2D)), ((V)("#1e1c1b")), Lit(ref _sh[217], _ln[217], ((V)(0.2)))));
Call(on_1465, V.Undef, PLf_1467, Arr(Call(box_11, V.Undef, ((V)(((-OX_1445) + 0.3))), ((V)(HY_1447)), ((V)(1D)), ((V)(0.6)), ((V)((OY_1446 - HY_1447))), ((V)((D_1444 - 2D))), ((V)("#2a2725")), Lit(ref _sh[218], _ln[218], ((V)(0D)), ((V)(1D))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(on_1465, V.Undef, PRt_1468, Arr(Call(box_11, V.Undef, ((V)((OX_1445 - 0.3))), ((V)(HY_1447)), ((V)(1D)), ((V)(0.6)), ((V)((OY_1446 - HY_1447))), ((V)((D_1444 - 2D))), ((V)("#2a2725")), Lit(ref _sh[219], _ln[219], ((V)(0D)), ((V)(1D))))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))));
Call(on_1465, V.Undef, LT_1469, Arr(Call(box_11, V.Undef, ((V)(54D)), ((V)(66.4)), ((V)((ZF_1449 + 0.05))), ((V)(8.4)), ((V)(7.4)), ((V)(0.1)), ((V)("#c9a676")), Lit(ref _sh[220], _ln[220], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
{
V j_1490 = default;
j_1490 = ((V)(0D));
while (true) {
V j_1490_it = j_1490;
if (!(LtN(j_1490_it, 11D))) break;
double y_1492 = 0;
double off_1493 = 0;
y_1492 = (4.6 + (ToNum(j_1490_it) * 5.9));
off_1493 = (NumTruthy((ToNum(j_1490_it) % 2D)) ? 6.15 : 0D);
{
V k_1494 = default;
k_1494 = ((V)((-1D)));
while (true) {
V k_1494_it = k_1494;
if (!(LtN(k_1494_it, 11D))) break;
double xa_1496 = 0;
double xb_1497 = 0;
xa_1496 = (((-60D) + off_1493) + (ToNum(k_1494_it) * 12.3));
xb_1497 = (xa_1496 + 11.4);
InvokeC(((y_1492 > OY_1446) ? Arr(Arr(((V)((-60D))), ((V)(60D)), LT_1469)) : Arr(Arr(((V)((-60D))), ((V)((-OX_1445))), PLf_1467), Arr(((V)(OX_1445)), ((V)(60D)), PRt_1468))), "forEach", ref _mc1473[137], Fn((V _arrowThis1511, int _argc1498, V _a1500, V _a1501, V _a1502, V _a1503, V[] _rest1499) => {
MC[] _mc1515 = _mc;
double a_1512 = 0;
double b_1513 = 0;
V cc_1514 = default;
V u_1506 = default;
V v_1508 = default;
V P_1510 = default;
{ V _t1504 = ListOf(_a1500);
{ V _t1505 = GetIdx(_t1504, 0D);
u_1506 = _t1505; }
{ V _t1507 = GetIdx(_t1504, 1D);
v_1508 = _t1507; }
{ V _t1509 = GetIdx(_t1504, 2D);
P_1510 = _t1509; }
}
a_1512 = Max(xa_1496, ToNum(Add(u_1506, ((V)(0.3)))));
b_1513 = Min(xb_1497, (ToNum(v_1508) - 0.3));
if (((b_1513 - a_1512) < 1.2)) {
return default;
}
if (((SEq(P_1510, LT_1469) && (b_1513 > 49.6)) && ((y_1492 + 5D) > 66D))) {
return default;
}
cc_1514 = GetIdx(Arr(((V)("#b4553c")), ((V)("#a84a34")), ((V)("#c0634a")), ((V)("#9c4430")), ((V)("#b85e44")), ((V)("#aa5238"))), (((((ToNum(j_1490_it) * 7D) + (ToNum(k_1494_it) * 13D)) % 6D) + 6D) % 6D));
Call(on_1465, V.Undef, P_1510, InvokeC(Arr(Call(box_11, V.Undef, ((V)(((a_1512 + b_1513) / 2D))), ((V)(y_1492)), ((V)((ZF_1449 + 0.2))), ((V)((b_1513 - a_1512))), ((V)(5D)), ((V)(0.4)), cc_1514, Lit(ref _sh[222], _ln[222], ((V)(0.5)), ((V)(1D)), ((V)("cer")))), Call(box_11, V.Undef, ((V)(((a_1512 + b_1513) / 2D))), ((V)((y_1492 + 4.3))), ((V)((ZF_1449 + 0.62))), ((V)(((b_1513 - a_1512) - 0.8))), ((V)(0.4)), ((V)(0.05)), Call(shade_21, V.Undef, cc_1514, ((V)(1.28))), Lit(ref _sh[223], _ln[223], ((V)(0D)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(((a_1512 + b_1513) / 2D))), ((V)((y_1492 + 0.25))), ((V)((ZF_1449 + 0.62))), ((V)(((b_1513 - a_1512) - 0.8))), ((V)(0.35)), ((V)(0.05)), Call(shade_21, V.Undef, cc_1514, ((V)(0.72))), Lit(ref _sh[224], _ln[224], ((V)(0D)), ((V)(1D))))), "concat", ref _mc1515[136], (NumTruthy((ToNum(Add(j_1490_it, k_1494_it)) % 3D)) ? Arr() : Arr(Call(box_11, V.Undef, ((V)((a_1512 + ((b_1513 - a_1512) * 0.3)))), ((V)((y_1492 + 2.2))), ((V)((ZF_1449 + 0.63))), ((V)(0.7)), ((V)(0.5)), ((V)(0.05)), Call(shade_21, V.Undef, cc_1514, ((V)(0.6))), Lit(ref _sh[221], _ln[221], ((V)(0.2)), ((V)(1D))))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
k_1494 = k_1494_it;
PostInc(ref k_1494, 1D);
}
}
j_1490 = j_1490_it;
PostInc(ref j_1490, 1D);
}
}
Call(on_1465, V.Undef, LT_1469, Arr(Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)(54.4)), ((V)(66.4)), ((V)((ZF_1449 + 0.45))), ((V)(9D)), ((V)(7.4)), ((V)(0.3)), BRK_1442.Get(0), Lit(ref _sh[225], _ln[225], ((V)(0.3)), ((V)("cer")))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)((-0.5))), Arr(((V)(49.9)), ((V)(66.4)), ((V)((ZF_1449 + 0.45)))))));
MT_1470 = Call(box_11, V.Undef, ((V)(0D)), ((V)(MY_1448)), ((V)(2D)), ((V)((W_1443 + 10D))), ((V)(4D)), ((V)((D_1444 + 6D))), ((V)("#a87a4e")), Call(W__39, V.Undef, Lit(ref _sh[226], _ln[226], ((V)(0.6)))));
PushC(o_1464, ref _mc1473[138], MT_1470);
Call(on_1465, V.Undef, MT_1470, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)((MY_1448 + 1.2))), ((V)(((D_1444 / 2D) + 5.05))), ((V)((W_1443 + 8D))), ((V)(0.5)), ((V)(0.1)), ((V)("#c9a06a")), Lit(ref _sh[227], _ln[227], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1465, V.Undef, MT_1470, Call(pipe_34, V.Undef, Arr(Arr(((V)(60.4)), ((V)((MY_1448 + 1.8))), ((V)(((D_1444 / 2D) + 5.1)))), Arr(((V)(61.6)), ((V)((MY_1448 + 0.6))), ((V)(((D_1444 / 2D) + 6.2)))), Arr(((V)(62D)), ((V)((MY_1448 - 1.2))), ((V)(((D_1444 / 2D) + 5.6))))), ((V)(0.3)), ((V)("#c9a06a")), Lit(ref _sh[228], _ln[228], ((V)(4D)), ((V)(1D)))));
HT_1471 = Call(box_11, V.Undef, ((V)(0D)), ((V)(HY_1447)), ((V)((-1D))), ((V)(28D)), ((V)(20D)), ((V)(12D)), ((V)("#ece6da")), Call(PL_42, V.Undef, Lit(ref _sh[229], _ln[229], ((V)(2D)))));
PushC(o_1464, ref _mc1473[139], HT_1471);
GR_1472 = CallT(on_1465, V.Undef, HT_1471, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)((HY_1447 + 3D))), ((V)(5.15)), ((V)(22D)), ((V)(13D)), ((V)(0.3)), ((V)("#2b2b2e")), Lit(ref _sh[230], _ln[230], ((V)(1D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1465, V.Undef, GR_1472, Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1523, int _argc1516, V i_1522, V _a1519, V _a1520, V _a1521, V[] _rest1517) => {
return Call(box_11, V.Undef, ((V)(0D)), ((V)(((HY_1447 + 5D) + (ToNum(i_1522) * 3.8)))), ((V)(5.45)), ((V)(19D)), ((V)(1.1)), ((V)(0.3)), ((V)("#ff7a2a")), Call(em_44, V.Undef, Lit(ref _sh[231], _ln[231], ((V)(0.5)))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1465, V.Undef, HT_1471, Arr(Call(box_11, V.Undef, ((V)((-3D))), ((V)((HY_1447 + 20D))), ((V)((-1D))), ((V)(10D)), ((V)(1.4)), ((V)(2D)), ((V)("#d8d0c2")), Call(PL_42, V.Undef, Lit(ref _sh[232], _ln[232], ((V)(0.6))))), Call(cyl_12, V.Undef, ((V)(10D)), ((V)((HY_1447 + 20D))), ((V)(2D)), ((V)(1.6)), ((V)(1.4)), ((V)("#3a3a3e")), Call(PL_42, V.Undef, Lit(ref _sh[233], _ln[233], ((V)(10D)))))));
Call(on_1465, V.Undef, HE_1466, InvokeC(Call(pipe_34, V.Undef, Arr(Arr(((V)((-14.4))), ((V)((HY_1447 + 1.4))), ((V)((-4D)))), Arr(((V)((-20D))), ((V)((HY_1447 + 0.6))), ((V)(2D))), Arr(((V)((-22D))), ((V)((HY_1447 + 0.6))), ((V)(10D))), Arr(((V)((-25D))), ((V)((HY_1447 + 0.6))), ((V)(18D))), Arr(((V)((-34D))), ((V)((HY_1447 + 0.6))), ((V)(21D))), Arr(((V)((-50D))), ((V)((HY_1447 + 0.6))), ((V)(21D)))), ((V)(0.5)), ((V)("#f2efe8")), Call(PL_42, V.Undef, Lit(ref _sh[235], _ln[235], ((V)(5D))))), "concat", ref _mc1473[140], Arr(Call(box_11, V.Undef, ((V)((-52.4))), ((V)(HY_1447)), ((V)(21D)), ((V)(3D)), ((V)(1.6)), ((V)(2.6)), ((V)("#f2efe8")), Call(PL_42, V.Undef, Lit(ref _sh[234], _ln[234], ((V)(0.5))))))));
PushC(o_1464, ref _mc1473[141], Call(ball_13, V.Undef, ((V)(44D)), ((V)((HY_1447 + 1.2))), ((V)(18D)), ((V)(1.8)), ((V)("#a8a29a")), Call(F__41, V.Undef, Lit(ref _sh[236], _ln[236], ((V)(0.6)), ((V)(3D)), ((V)(8D))))));
InvokeC(o_1464, "push", ref _mc1473[142], Call(disc_17, V.Undef, ((V)((-36D))), ((V)(((MY_1448 + 4D) + 6D))), ((V)(6D)), ((V)(6D)), ((V)(1.6)), ((V)("#f2efe8")), Call(PL_42, V.Undef, Lit(ref _sh[237], _ln[237], ((V)(22D))))), Call(box_11, V.Undef, ((V)((-36D))), ((V)((MY_1448 + 4D))), ((V)(6.8)), ((V)(6D)), ((V)(0.8)), ((V)(2D)), ((V)("#d8d0c2")), Call(PL_42, V.Undef, Lit(ref _sh[238], _ln[238], ((V)(0.3))))));
InvokeC(o_1464, "push", ref _mc1473[143], Call(cyl_12, V.Undef, ((V)(26D)), ((V)((MY_1448 + 4D))), ((V)(4D)), ((V)(2.2)), ((V)(5D)), ((V)("#f4e9d0")), Lit(ref _sh[239], _ln[239], ((V)(12D)), ((V)("cer")))), Call(rod_33, V.Undef, Arr(((V)(26D)), ((V)((MY_1448 + 9D))), ((V)(4D))), Arr(((V)(26D)), ((V)((MY_1448 + 10.2))), ((V)(4D))), ((V)(0.18)), ((V)("#2a2020")), Lit(ref _sh[240], _ln[240], ((V)(4D)))), Call(cyl_12, V.Undef, ((V)(32D)), ((V)((MY_1448 + 4D))), ((V)(7D)), ((V)(1.8)), ((V)(3.2)), ((V)("#e86f8a")), Lit(ref _sh[241], _ln[241], ((V)(12D)), ((V)("cer")))));
return o_1464;
return default;
}, 0, "build", true), Arr(Lit(ref _sh[246], _ln[246], Fn((V _arrowThis1530, int _argc1524, V _a1526, V _a1527, V _a1528, V _a1529, V[] _rest1525) => {
MC[] _mc1535 = _mc;
V o_1531 = default;
V on_1532 = default;
double z_1533 = 0;
V L_1534 = default;
o_1531 = Arr();
on_1532 = Call(glue_48, V.Undef, o_1531);
z_1533 = (ZF_1449 + 1.4);
L_1534 = Call(box_11, V.Undef, ((V)(14D)), ((V)(60D)), ((V)(z_1533)), ((V)(4.4)), ((V)(8D)), ((V)(1.4)), ((V)("#e8e2d4")), Call(F__41, V.Undef, Lit(ref _sh[242], _ln[242], ((V)(0.6)))));
InvokeC(o_1531, "push", ref _mc1535[144], L_1534, Call(box_11, V.Undef, ((V)(15.6)), ((V)(56D)), ((V)(z_1533)), ((V)(7.6)), ((V)(4D)), ((V)(1.4)), ((V)("#e8e2d4")), Call(F__41, V.Undef, Lit(ref _sh[243], _ln[243], ((V)(1D))))), Call(ball_13, V.Undef, ((V)(14D)), ((V)(68.6)), ((V)((ZF_1449 + 1.2))), ((V)(0.9)), ((V)("#e8402a")), Call(PL_42, V.Undef, Lit(ref _sh[244], _ln[244], ((V)(3D)), ((V)(8D))))));
Call(on_1532, V.Undef, L_1534, InvokeC(Arr(((V)(62D)), ((V)(65D))), "map", ref _mc1535[145], Fn((V _arrowThis1543, int _argc1536, V y_1542, V _a1539, V _a1540, V _a1541, V[] _rest1537) => {
return Call(box_11, V.Undef, ((V)(14D)), y_1542, ((V)((z_1533 + 0.75))), ((V)(4.5)), ((V)(1D)), ((V)(0.1)), ((V)("#d9483b")), Lit(ref _sh[245], _ln[245], ((V)(0D)), ((V)(1D))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_1531;
return default;
}, 0, "build", true), Fn((V _arrowThis1552, int _argc1544, V p_1550, V s_1551, V _a1548, V _a1549, V[] _rest1545) => {
return ((V)((GtN(Call(fw_60, V.Undef, p_1550), 0D) ? JsStrBuf.Begin().S("<g>").V(Call(sway_67, V.Undef, Call(p_1550, V.Undef, ((V)(14D)), ((V)(68.6)), ((V)((ZF_1449 + 1.2)))), ((V)(5D)), ((V)(3.8)))).V(s_1551).S("</g>").End() : "")));
}, 2, "wrap", true))), Fn((V _arrowThis1560, int _argc1553, V c_1559, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
MC[] _mc1576 = _mc;
IC[] _ic1566 = _ic;
V @out_1561 = default;
V k_1562 = default;
V M_1563 = default;
V q_1564 = default;
V W0_1565 = default;
@out_1561 = Lit(ref _sh[247], _ln[247], ((V)("")), ((V)("")));
if (LtN(Call(face_59, V.Undef, c_1559, ((V)(0D)), ((V)(1D))), 0.05)) {
return @out_1561;
}
k_1562 = GetC(c_1559, "k", ref _ic1566[33]);
OpSetC(@out_1561, "front", 0, ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(qd_61, V.Undef, c_1559, Arr(Arr(((V)((-11D))), ((V)((HY_1447 + 3D))), ((V)(5.6))), Arr(((V)(11D)), ((V)((HY_1447 + 3D))), ((V)(5.6))), Arr(((V)(11D)), ((V)((HY_1447 + 16D))), ((V)(5.6))), Arr(((V)((-11D))), ((V)((HY_1447 + 16D))), ((V)(5.6)))))).S("\" fill=\"#ff8a3a\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.25;0.6;0.4;0.65;0.25")), ((V)(2.8)))).S("</path>").End())), ref _ic1566[34]);
OpSetC(@out_1561, "front", 0, Call(fxEll_35, V.Undef, c_1559, ((V)(0D)), ((V)((HY_1447 + 0.1))), ((V)(12D)), ((V)(18D)), ((V)("url(#q23ht)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.5;0.9;0.6;0.9;0.5")), ((V)(2.8)))), ref _ic1566[35]);
M_1563 = Call(frame_36, V.Undef, GetC(c_1559, "p", ref _ic1566[36]), Arr(((V)((-36D))), ((V)((MY_1448 + 10D))), ((V)(7.7))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
OpSetC(@out_1561, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_1563).S("\"><circle r=\"5\" fill=\"none\" stroke=\"#c9c2b4\" stroke-width=\"0.3\"/>").V(InvokeC(Call(rep_45, V.Undef, ((V)(12D)), Fn((V _arrowThis1574, int _argc1567, V i_1573, V _a1570, V _a1571, V _a1572, V[] _rest1568) => {
double a_1575 = 0;
a_1575 = ((ToNum(i_1573) * PI_26) / 6D);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos(a_1575) * 4.2))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin(a_1575) * 4.2))))).S("\" r=\"0.25\" fill=\"#5a5450\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc1576[146], ((V)("")))).S("<path d=\"M0 0L-1.6 -1.6M0 0V-3.6\" stroke=\"#2a2a2e\" stroke-width=\"0.45\" stroke-linecap=\"round\"/><path d=\"M0 0.8V-3.8\" stroke=\"#d9483b\" stroke-width=\"0.2\"><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"60s\" repeatCount=\"indefinite\"/></path></g>").End())), ref _ic1566[37]);
q_1564 = InvokeC(c_1559, "p", ref _mc1576[147], ((V)(26D)), ((V)((MY_1448 + 12.4))), ((V)(4D)));
OpSetC(@out_1561, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_57, V.Undef, q_1564)).S(") scale(").V(Call(f1_23, V.Undef, k_1562)).S(")\"><ellipse cy=\"-1.4\" rx=\"3.4\" ry=\"3.8\" fill=\"url(#q23cf)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.5;0.75;0.4")), ((V)(1.6)))).S("</ellipse><path d=\"M0 -3.6Q1.6 -1.2 0.4 0.6Q-1.4 0 0 -3.6Z\" fill=\"#ffcf4a\" stroke=\"#ff8a2a\" stroke-width=\"0.2\"><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"-14;-4;-18;-8;-14\" dur=\"1.7s\" repeatCount=\"indefinite\"/></path></g>").End())), ref _ic1566[38]);
W0_1565 = Call(frame_36, V.Undef, GetC(c_1559, "p", ref _ic1566[39]), Arr(((V)((-OX_1445))), ((V)(OY_1446)), ((V)((ZF_1449 + 0.7)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
OpSetC(@out_1561, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(W0_1565).S("\" opacity=\"0.6\"><g><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;3;0;-2;0\" dur=\"5s\" repeatCount=\"indefinite\"/><path d=\"M0 9Q3 6 9 0M0 5Q2.6 3 5 0M0 2Q1 1 2 0M0 9Q4 9 6.4 4.8Q8 3 9 0\" fill=\"none\" stroke=\"#f4f0ea\" stroke-width=\"0.18\"/></g></g>").End())), ref _ic1566[40]);
SetC(@out_1561, "defs", Add(Call(RG_50, V.Undef, ((V)("q23ht")), ((V)("#ffb05a")), ((V)("#ff8a3a")), ((V)(0.5))), Call(RG_50, V.Undef, ((V)("q23cf")), ((V)("#fff3b0")), ((V)("#ffb347")), ((V)(0.8)))), ref _ic1566[41]);
return @out_1561;
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[42]);
SetC(N_25, "stove23", Fn((V _arrowThis1584, int _argc1577, V S_1583, V _a1580, V _a1581, V _a1582, V[] _rest1578) => {
V IRN_1585 = default;
V IRL_1586 = default;
V PAD_1587 = default;
IRN_1585 = ((V)("#26272b"));
IRL_1586 = Call(shade_21, V.Undef, IRN_1585, ((V)(1.35)));
PAD_1587 = ((V)("#3d4046"));
return Lit(ref _sh[288], _ln[288], ((V)(84D)), ((V)(62D)), Fn((V _arrowThis1594, int _argc1588, V _a1590, V _a1591, V _a1592, V _a1593, V[] _rest1589) => {
return Lit(ref _sh[249], _ln[249], ((V)(26D)), ((V)(60D)));
}, 0, "glow", true), Fn((V _arrowThis1601, int _argc1595, V _a1597, V _a1598, V _a1599, V _a1600, V[] _rest1596) => {
MC[] _mc1611 = _mc;
V o_1602 = default;
V on_1603 = default;
V BD_1604 = default;
V DF_1605 = default;
V TP_1606 = default;
V FL_1607 = default;
V KB_1608 = default;
V BA_1609 = default;
V RM_1610 = default;
o_1602 = Arr();
on_1603 = Call(glue_48, V.Undef, o_1602);
PushC(o_1602, ref _mc1611[148], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(78D)), ((V)(3D)), ((V)(56D)), PAD_1587, Lit(ref _sh[250], _ln[250], ((V)(1D)), ((V)("cer")), ((V)(0.8)))));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1611[150], Fn((V _arrowThis1623, int _argc1612, V _a1614, V _a1615, V _a1616, V _a1617, V[] _rest1613) => {
MC[] _mc1624 = _mc;
V sx_1620 = default;
V sz_1622 = default;
{ V _t1618 = ListOf(_a1614);
{ V _t1619 = GetIdx(_t1618, 0D);
sx_1620 = _t1619; }
{ V _t1621 = GetIdx(_t1618, 1D);
sz_1622 = _t1621; }
}
return PushC(o_1602, ref _mc1624[149], Call(cyl_12, V.Undef, ((V)((ToNum(sx_1620) * 19D))), ((V)(3D)), ((V)((ToNum(sz_1622) * 11D))), ((V)(2.6)), ((V)(9D)), IRN_1585, Call(M__40, V.Undef, Lit(ref _sh[251], _ln[251], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))))));
}, 1, "", true));
BD_1604 = Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(48D)), ((V)(34D)), ((V)(30D)), IRN_1585, Call(M__40, V.Undef, Lit(ref _sh[252], _ln[252], ((V)(1.6)))));
PushC(o_1602, ref _mc1611[151], BD_1604);
Call(on_1603, V.Undef, BD_1604, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(15.8)), ((V)(48D)), ((V)(3D)), ((V)(1.6)), IRN_1585, Call(M__40, V.Undef, Lit(ref _sh[253], _ln[253], ((V)(0.6)))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1611[155], Fn((V _arrowThis1632, int _argc1625, V sg_1631, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
MC[] _mc1646 = _mc;
V P_1633 = default;
P_1633 = CallT(on_1603, V.Undef, BD_1604, Arr(Call(box_11, V.Undef, ((V)((ToNum(sg_1631) * 24.05))), ((V)(16D)), ((V)(0D)), ((V)(0.6)), ((V)(26D)), ((V)(24D)), IRL_1586, Call(M__40, V.Undef, Lit(ref _sh[254], _ln[254], ((V)(0.6)))))), Arr(sg_1631, ((V)(0D)), ((V)(0D)))).Get(0);
Call(on_1603, V.Undef, P_1633, InvokeC(InvokeC(Arr(Call(box_11, V.Undef, ((V)((ToNum(sg_1631) * 24.4))), ((V)(19D)), ((V)(0D)), ((V)(0.3)), ((V)(20D)), ((V)(18D)), IRN_1585, Call(M__40, V.Undef, Lit(ref _sh[257], _ln[257], ((V)(2D)), ((V)(1D)))))), "concat", ref _mc1646[153], InvokeC(Arr(Arr(((V)((-6D))), ((V)(29D))), Arr(((V)(6D)), ((V)(29D))), Arr(((V)(0D)), ((V)(23D))), Arr(((V)(0D)), ((V)(35D)))), "map", ref _mc1646[152], Fn((V _arrowThis1645, int _argc1634, V _a1636, V _a1637, V _a1638, V _a1639, V[] _rest1635) => {
V z_1642 = default;
V y_1644 = default;
{ V _t1640 = ListOf(_a1636);
{ V _t1641 = GetIdx(_t1640, 0D);
z_1642 = _t1641; }
{ V _t1643 = GetIdx(_t1640, 1D);
y_1644 = _t1643; }
}
return Call(ball_13, V.Undef, ((V)((ToNum(sg_1631) * 24.5))), y_1644, z_1642, ((V)(1.6)), IRL_1586, Call(M__40, V.Undef, Lit(ref _sh[256], _ln[256], ((V)(0.3)), ((V)(3D)), ((V)(10D)))));
}, 1, "", true))), "concat", ref _mc1646[154], Arr(Call(solid_20, V.Undef, Lit(ref _sh[255], _ln[255], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(29D))), ((V)(3.4)), ((V)(3.4)), ((V)(14D)), Arr(Arr(((V)((ToNum(sg_1631) * 24.5))), ((V)(0D))), Arr(((V)((ToNum(sg_1631) * 24.9))), ((V)(0D)))), IRL_1586, ((V)("metal")))))), Arr(sg_1631, ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true));
Call(on_1603, V.Undef, BD_1604, InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(Arr(((V)((-22.6))), ((V)(22.6))), "map", ref _mc1611[156], Fn((V _arrowThis1654, int _argc1647, V x_1653, V _a1650, V _a1651, V _a1652, V[] _rest1648) => {
return Call(rep_45, V.Undef, ((V)(6D)), Fn((V _arrowThis1662, int _argc1655, V i_1661, V _a1658, V _a1659, V _a1660, V[] _rest1656) => {
return Call(ball_13, V.Undef, x_1653, ((V)((18D + (ToNum(i_1661) * 5D)))), ((V)(15.2)), ((V)(0.55)), IRL_1586, Call(M__40, V.Undef, Lit(ref _sh[258], _ln[258], ((V)(0.5)), ((V)(3D)), ((V)(8D)), ((V)(1D)))));
}, 1, "", true));
}, 1, "", true))).V), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1603, V.Undef, BD_1604, InvokeC(InvokeC(Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(13.4)), ((V)(16.65)), ((V)(10D)), ((V)(1.6)), ((V)(0.1)), GOLD_27, Call(M__40, V.Undef, Lit(ref _sh[261], _ln[261], ((V)(0.2)), ((V)(1D)))))), "concat", ref _mc1611[157], Call(rep_45, V.Undef, ((V)(6D)), Fn((V _arrowThis1678, int _argc1671, V i_1677, V _a1674, V _a1675, V _a1676, V[] _rest1672) => {
return Call(box_11, V.Undef, ((V)(((-20D) + (ToNum(i_1677) * 2.2)))), ((V)(13.2)), ((V)(16.65)), ((V)(1.2)), ((V)(1.4)), ((V)(0.05)), ((V)("#0e0e10")), Lit(ref _sh[260], _ln[260], ((V)(0.4)), ((V)(1D))));
}, 1, "", true))), "concat", ref _mc1611[158], Call(rep_45, V.Undef, ((V)(6D)), Fn((V _arrowThis1670, int _argc1663, V i_1669, V _a1666, V _a1667, V _a1668, V[] _rest1664) => {
return Call(box_11, V.Undef, ((V)((9D + (ToNum(i_1669) * 2.2)))), ((V)(13.2)), ((V)(16.65)), ((V)(1.2)), ((V)(1.4)), ((V)(0.05)), ((V)("#0e0e10")), Lit(ref _sh[259], _ln[259], ((V)(0.4)), ((V)(1D))));
}, 1, "", true))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
DF_1605 = CallT(on_1603, V.Undef, BD_1604, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(17D)), ((V)(15.55)), ((V)(36D)), ((V)(24D)), ((V)(1D)), ((V)("#1d1e21")), Call(M__40, V.Undef, Lit(ref _sh[262], _ln[262], ((V)(0.8)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1603, V.Undef, DF_1605, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(19.4)), ((V)(16.1)), ((V)(29.4)), ((V)(19.2)), ((V)(0.1)), ((V)("#0c0c0d")), Lit(ref _sh[263], _ln[263], ((V)(0.8)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(16.15)), ((V)(28D)), ((V)(18D)), ((V)(0.2)), ((V)("#1a0d08")), Lit(ref _sh[264], _ln[264], ((V)(0.6)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(38.8)), ((V)(16.12)), ((V)(30D)), ((V)(0.5)), ((V)(0.06)), ((V)("#5a5c62")), Lit(ref _sh[265], _ln[265], ((V)(0D)), ((V)(1D)))), Call(cyl_12, V.Undef, ((V)((-18.4))), ((V)(21D)), ((V)(16.4)), ((V)(1D)), ((V)(3D)), ((V)("#3a3b40")), Call(M__40, V.Undef, Lit(ref _sh[266], _ln[266], ((V)(8D))))), Call(cyl_12, V.Undef, ((V)((-18.4))), ((V)(34D)), ((V)(16.4)), ((V)(1D)), ((V)(3D)), ((V)("#3a3b40")), Call(M__40, V.Undef, Lit(ref _sh[267], _ln[267], ((V)(8D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1603, V.Undef, DF_1605, Call(pipe_34, V.Undef, Arr(Arr(((V)(16D)), ((V)(32D)), ((V)(16.05))), Arr(((V)(16D)), ((V)(32D)), ((V)(18.6))), Arr(((V)(16D)), ((V)(25D)), ((V)(18.6))), Arr(((V)(16D)), ((V)(25D)), ((V)(16.05)))), ((V)(0.5)), ((V)("#b9b2a6")), Call(M__40, V.Undef, Lit(ref _sh[268], _ln[268], ((V)(6D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
TP_1606 = Call(box_11, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(0D)), ((V)(54D)), ((V)(2.6)), ((V)(36D)), IRN_1585, Call(M__40, V.Undef, Lit(ref _sh[269], _ln[269], ((V)(1.2)))));
PushC(o_1602, ref _mc1611[159], TP_1606);
Call(on_1603, V.Undef, TP_1606, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(48.6)), ((V)(0D)), ((V)(50D)), ((V)(1.2)), ((V)(32D)), IRL_1586, Call(M__40, V.Undef, Lit(ref _sh[270], _ln[270], ((V)(1D)))))));
PushC(o_1602, ref _mc1611[160], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(48.6)), ((V)((-4D))), ((V)(7.4)), ((V)(4D)), IRN_1585, Call(M__40, V.Undef, Lit(ref _sh[271], _ln[271], ((V)(18D))))));
FL_1607 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(52.6)), ((V)((-4D))), ((V)(6D)), ((V)(96D)), ((V)("#2e2f33")), Call(M__40, V.Undef, Lit(ref _sh[272], _ln[272], ((V)(18D)), ((V)(1D)))));
PushC(o_1602, ref _mc1611[161], FL_1607);
Call(on_1603, V.Undef, FL_1607, InvokeC(InvokeC(Arr(((V)(80D)), ((V)(112D))), "map", ref _mc1611[162], Fn((V _arrowThis1686, int _argc1679, V y_1685, V _a1682, V _a1683, V _a1684, V[] _rest1680) => {
return Call(band_46, V.Undef, ((V)(0D)), y_1685, ((V)((-4D))), ((V)(6.05)), ((V)(1.2)), ((V)("#3e4046")), Call(M__40, V.Undef, Lit(ref _sh[274], _ln[274], ((V)(18D)))));
}, 1, "", true)), "concat", ref _mc1611[163], Arr(Call(rod_33, V.Undef, Arr(((V)(6D)), ((V)(70D)), ((V)((-4D)))), Arr(((V)(9D)), ((V)(70D)), ((V)((-4D)))), ((V)(0.5)), ((V)("#b9b2a6")), Call(M__40, V.Undef, Lit(ref _sh[273], _ln[273], ((V)(5D))))))));
KB_1608 = Call(ball_13, V.Undef, ((V)(14D)), ((V)(54.9)), ((V)(6D)), ((V)(6.4)), ((V)("#c0392b")), Call(M__40, V.Undef, Lit(ref _sh[275], _ln[275], ((V)(0.8)), ((V)(6D)), ((V)(16D)), ((V)(1D)))));
PushC(o_1602, ref _mc1611[164], KB_1608);
Call(on_1603, V.Undef, KB_1608, Arr(Call(cyl_12, V.Undef, ((V)(14D)), ((V)(59.6)), ((V)(6D)), ((V)(2.6)), ((V)(1D)), ((V)("#a8302a")), Call(M__40, V.Undef, Lit(ref _sh[276], _ln[276], ((V)(12D))))), Call(ball_13, V.Undef, ((V)(14D)), ((V)(61.2)), ((V)(6D)), ((V)(1D)), ((V)("#1d1e21")), Call(M__40, V.Undef, Lit(ref _sh[277], _ln[277], ((V)(3D)), ((V)(8D)))))));
InvokeC(Call(pipe_34, V.Undef, Arr(Arr(((V)(19.6)), ((V)(54D)), ((V)(6D))), Arr(((V)(22.6)), ((V)(57.4)), ((V)(6D))), Arr(((V)(24.2)), ((V)(59.2)), ((V)(6D)))), ((V)(0.8)), ((V)("#c0392b")), Call(M__40, V.Undef, Lit(ref _sh[278], _ln[278], ((V)(6D))))), "forEach", ref _mc1611[165], Fn((V _arrowThis1694, int _argc1687, V s_1693, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
return Call(on_1603, V.Undef, KB_1608, Arr(s_1693));
}, 1, "", true));
Call(on_1603, V.Undef, KB_1608, Call(pipe_34, V.Undef, Arr(Arr(((V)(9.4)), ((V)(59D)), ((V)(6D))), Arr(((V)(11D)), ((V)(64D)), ((V)(6D))), Arr(((V)(17D)), ((V)(64D)), ((V)(6D))), Arr(((V)(18.6)), ((V)(59D)), ((V)(6D)))), ((V)(0.45)), ((V)("#1d1e21")), Call(M__40, V.Undef, Lit(ref _sh[279], _ln[279], ((V)(6D))))));
BA_1609 = Call(cyl_12, V.Undef, ((V)((-32D))), ((V)(3D)), ((V)(22D)), ((V)(6D)), ((V)(8D)), ((V)("#b98a58")), Call(F__41, V.Undef, Lit(ref _sh[280], _ln[280], ((V)(18D)), ((V)(0D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D)))))));
PushC(o_1602, ref _mc1611[166], BA_1609);
Call(on_1603, V.Undef, BA_1609, Arr(Call(band_46, V.Undef, ((V)((-32D))), ((V)(9.6)), ((V)(22D)), ((V)(6.05)), ((V)(1.2)), ((V)("#8a6440"))), Call(band_46, V.Undef, ((V)((-32D))), ((V)(4.6)), ((V)(22D)), ((V)(5.5)), ((V)(0.9)), ((V)("#8a6440")))));
InvokeC(Arr(Arr(((V)(20D)), ((V)(13.2))), Arr(((V)(24.2)), ((V)(13.2))), Arr(((V)(22.1)), ((V)(16.9)))), "forEach", ref _mc1611[168], Fn((V _arrowThis1706, int _argc1695, V _a1697, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
MC[] _mc1708 = _mc;
V LG_1707 = default;
V z_1703 = default;
V y_1705 = default;
{ V _t1701 = ListOf(_a1697);
{ V _t1702 = GetIdx(_t1701, 0D);
z_1703 = _t1702; }
{ V _t1704 = GetIdx(_t1701, 1D);
y_1705 = _t1704; }
}
LG_1707 = Call(solid_20, V.Undef, Lit(ref _sh[281], _ln[281], ((V)("x")), ((V)("el")), Arr(z_1703, y_1705), ((V)(2.1)), ((V)(2.1)), ((V)(12D)), Arr(Arr(((V)((-38.5))), ((V)(0D))), Arr(((V)((-25.5))), ((V)(0D)))), ((V)("#ece6da")), ((V)("wood"))));
PushC(o_1602, ref _mc1708[167], LG_1707);
Call(on_1603, V.Undef, LG_1707, Arr(Call(solid_20, V.Undef, Lit(ref _sh[282], _ln[282], ((V)("x")), ((V)("el")), Arr(z_1703, y_1705), ((V)(1.8)), ((V)(1.8)), ((V)(10D)), Arr(Arr(((V)((-25.5))), ((V)(0D))), Arr(((V)((-25.4))), ((V)(0D)))), ((V)("#d9b48a")), ((V)(1D)))), Call(box_11, V.Undef, ((V)((-32D))), Add(y_1705, ((V)(1.6))), z_1703, ((V)(1.6)), ((V)(0.5)), ((V)(1.4)), ((V)("#3a3230")), Lit(ref _sh[283], _ln[283], ((V)(0.2)), ((V)(1D)))), Call(box_11, V.Undef, ((V)((-29D))), Add(y_1705, ((V)(1.7))), Add(z_1703, ((V)(0.6))), ((V)(1D)), ((V)(0.4)), ((V)(1.2)), ((V)("#3a3230")), Lit(ref _sh[284], _ln[284], ((V)(0.2)), ((V)(1D))))));
return default;
}, 1, "", true));
RM_1610 = Call(box_11, V.Undef, ((V)(27D)), ((V)(3D)), ((V)(26D)), ((V)(3.4)), ((V)(1.2)), ((V)(8D)), ((V)("#1d1e21")), Call(PL_42, V.Undef, Lit(ref _sh[285], _ln[285], ((V)(0.6)))));
PushC(o_1602, ref _mc1611[169], RM_1610);
Call(on_1603, V.Undef, RM_1610, Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis1716, int _argc1709, V i_1715, V _a1712, V _a1713, V _a1714, V[] _rest1710) => {
return Call(cyl_12, V.Undef, ((V)(27D)), ((V)(4.2)), ((V)((23.6 + (ToNum(i_1715) * 1.6)))), ((V)(0.5)), ((V)(0.2)), ((V)((Truthy(i_1715) ? "#9aa3a8" : "#d9483b"))), Lit(ref _sh[286], _ln[286], ((V)(6D)), ((V)(1D))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
return o_1602;
return default;
}, 0, "build", true), Fn((V _arrowThis1724, int _argc1717, V c_1723, V _a1720, V _a1721, V _a1722, V[] _rest1718) => {
MC[] _mc1742 = _mc;
IC[] _ic1729 = _ic;
V k_1725 = default;
V @out_1726 = default;
V F_1727 = default;
V lg_1728 = default;
k_1725 = GetC(c_1723, "k", ref _ic1729[43]);
@out_1726 = Lit(ref _sh[287], _ln[287], Call(RG_50, V.Undef, ((V)("q23sg")), ((V)("#ffb05a")), ((V)("#ff7a2a")), ((V)(0.5))), ((V)("")));
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1737, int _argc1730, V i_1736, V _a1733, V _a1734, V _a1735, V[] _rest1731) => {
MC[] _mc1740 = _mc;
IC[] _ic1741 = _ic;
V a_1738 = default;
double b_1739 = 0;
a_1738 = InvokeC(c_1723, "p", ref _mc1740[170], ((V)(24.6)), ((V)(60D)), ((V)(6D)));
b_1739 = H1266(((-ToNum(i_1736)) * 1.3));
OpSetC(@out_1726, "front", 0, ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(a_1738, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(a_1738, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1725)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1725)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_1738, 1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(a_1738, 1)) - (18D * ToNum(k_1725))))))).End())), ((V)(3.9)), ((V)(b_1739)))).V(Call(an_37, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_1738, 0))).S(";").V(Call(f1_23, V.Undef, Add(GetI(a_1738, 0), ((V)((4D * ToNum(k_1725))))))).End())), ((V)(3.9)), ((V)(b_1739)))).V(Call(an_37, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1725)))))).S(";").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1725)))))).End())), ((V)(3.9)), ((V)(b_1739)))).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), ((V)(3.9)), ((V)(b_1739)))).S("</ellipse>").End())), ref _ic1741[44]);
return default;
}, 1, "", true));
if (LtN(Call(face_59, V.Undef, c_1723, ((V)(0D)), ((V)(1D))), 0.05)) {
return @out_1726;
}
F_1727 = Call(fireIn_62, V.Undef, c_1723, ((V)("q23sw")), Arr(Arr(((V)((-14D))), ((V)(20D)), ((V)(16.3))), Arr(((V)(14D)), ((V)(20D)), ((V)(16.3))), Arr(((V)(14D)), ((V)(38D)), ((V)(16.3))), Arr(((V)((-14D))), ((V)(38D)), ((V)(16.3)))), Arr(Arr(((V)((-6D))), ((V)(22.4)), ((V)(12D)), ((V)(0.42))), Arr(((V)(0.5)), ((V)(22.4)), ((V)(12.6)), ((V)(0.5))), Arr(((V)(6.6)), ((V)(22.4)), ((V)(12D)), ((V)(0.42)))));
lg_1728 = InvokeC(c_1723, "p", ref _mc1742[171], ((V)(0D)), ((V)(21.4)), ((V)(16.3)));
OpSetC(@out_1726, "defs", 0, GetC(F_1727, "defs", ref _ic1729[45]), ref _ic1729[46]);
OpSetC(@out_1726, "front", 0, ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#q23sw)\"><ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(lg_1728, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(lg_1728, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((13D * ToNum(k_1725)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((4.4 * ToNum(k_1725)))))).S("\" fill=\"url(#q23sg)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.75;1;0.6")), ((V)(2.2)))).S("</ellipse><rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(lg_1728, 0)) - (10D * ToNum(k_1725))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(lg_1728, 1)) - (2.2 * ToNum(k_1725))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((20D * ToNum(k_1725)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_1725)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1725)))))).S("\" fill=\"#4a2a18\"/>").V(GetC(F_1727, "g", ref _ic1729[47])).S("<path d=\"").V(Call(qd_61, V.Undef, c_1723, Arr(Arr(((V)((-12D))), ((V)(38D)), ((V)(16.3))), Arr(((V)((-6D))), ((V)(38D)), ((V)(16.3))), Arr(((V)((-14D))), ((V)(26D)), ((V)(16.3))), Arr(((V)((-14D))), ((V)(32D)), ((V)(16.3)))))).S("\" fill=\"#ffffff\" opacity=\"0.12\"/></g>").End())), ref _ic1729[48]);
OpSetC(@out_1726, "front", 0, Call(fxEll_35, V.Undef, c_1723, ((V)(0D)), ((V)(3.1)), ((V)(26D)), ((V)(14D)), ((V)("url(#q23sg)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.15;0.32;0.2;0.3;0.15")), ((V)(2.2)))), ref _ic1729[49]);
return @out_1726;
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[50]);
SetC(N_25, "mantel23", Fn((V _arrowThis1750, int _argc1743, V S_1749, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
V PNT_1751 = default;
V PL2_1752 = default;
V SL_1753 = default;
V IRN_1754 = default;
double D_1755 = 0;
double ZF_1756 = 0;
PNT_1751 = ((V)("#f4f1ea"));
PL2_1752 = Call(mix_22, V.Undef, PNT_1751, ((V)("#ffffff")), ((V)(0.4)));
SL_1753 = ((V)("#2c2e33"));
IRN_1754 = ((V)("#26272b"));
D_1755 = 40D;
ZF_1756 = (D_1755 / 2D);
return Lit(ref _sh[347], _ln[347], ((V)(144D)), ((V)(66D)), Fn((V _arrowThis1763, int _argc1757, V _a1759, V _a1760, V _a1761, V _a1762, V[] _rest1758) => {
return Lit(ref _sh[289], _ln[289], ((V)(18D)), ((V)(72D)));
}, 0, "glow", true), Fn((V _arrowThis1770, int _argc1764, V _a1766, V _a1767, V _a1768, V _a1769, V[] _rest1765) => {
MC[] _mc1788 = _mc;
IC[] _ic1814 = _ic;
V o_1771 = default;
V on_1772 = default;
V PI2_1773 = default;
V SLT_1774 = default;
V ST_1775 = default;
V FR_1776 = default;
V FB_1777 = default;
V CR_1778 = default;
V SH5_1779 = default;
V LA_1780 = default;
V LB_1781 = default;
V LC_1782 = default;
V MP_1783 = default;
V RT_1784 = default;
V MF_1785 = default;
V VS_1786 = default;
V CL_1787 = default;
o_1771 = Arr();
on_1772 = Call(glue_48, V.Undef, o_1771);
PushC(o_1771, ref _mc1788[172], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(140D)), ((V)(3D)), ((V)(52D)), ((V)("#18191c")), Lit(ref _sh[290], _ln[290], ((V)(0.8)), ((V)("cer")), ((V)(1D)))));
PI2_1773 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc1788[173], Fn((V _arrowThis1796, int _argc1789, V sg_1795, V _a1792, V _a1793, V _a1794, V[] _rest1790) => {
return Call(box_11, V.Undef, ((V)((ToNum(sg_1795) * 51.5))), ((V)(3D)), ((V)(0D)), ((V)(27D)), ((V)(58D)), ((V)(D_1755)), PNT_1751, Call(PL_42, V.Undef, Lit(ref _sh[291], _ln[291], ((V)(0.4)))));
}, 1, "", true));
SLT_1774 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc1788[174], Fn((V _arrowThis1804, int _argc1797, V sg_1803, V _a1800, V _a1801, V _a1802, V[] _rest1798) => {
return Call(box_11, V.Undef, ((V)((ToNum(sg_1803) * 34D))), ((V)(3D)), ((V)(0D)), ((V)(8D)), ((V)(50D)), ((V)(D_1755)), SL_1753, Lit(ref _sh[292], _ln[292], ((V)(0.2)), ((V)("cer"))));
}, 1, "", true));
ST_1775 = Call(box_11, V.Undef, ((V)(0D)), ((V)(53D)), ((V)(0D)), ((V)(76D)), ((V)(8D)), ((V)(D_1755)), SL_1753, Lit(ref _sh[293], _ln[293], ((V)(0.2)), ((V)("cer"))));
FR_1776 = Call(box_11, V.Undef, ((V)(0D)), ((V)(61D)), ((V)(0D)), ((V)(130D)), ((V)(25D)), ((V)(D_1755)), PNT_1751, Call(PL_42, V.Undef, Lit(ref _sh[294], _ln[294], ((V)(0.4)))));
InvokeC(InvokeC(PI2_1773, "concat", ref _mc1788[176], SLT_1774, Arr(ST_1775, FR_1776)), "forEach", ref _mc1788[177], Fn((V _arrowThis1812, int _argc1805, V s_1811, V _a1808, V _a1809, V _a1810, V[] _rest1806) => {
MC[] _mc1813 = _mc;
return PushC(o_1771, ref _mc1813[175], s_1811);
}, 1, "", true));
FB_1777 = Call(box_11, V.Undef, ((V)(0D)), ((V)(3D)), ((V)((-18.5))), ((V)(60D)), ((V)(50D)), ((V)(3D)), ((V)("#5e3426")), Lit(ref _sh[295], _ln[295], ((V)(0.2)), ((V)("cer"))));
PushC(o_1771, ref _mc1788[178], FB_1777);
Call(on_1772, V.Undef, FB_1777, InvokeC(InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(Call(rep_45, V.Undef, ((V)(8D)), Fn((V _arrowThis1822, int _argc1815, V r_1821, V _a1818, V _a1819, V _a1820, V[] _rest1816) => {
return Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis1830, int _argc1823, V kk_1829, V _a1826, V _a1827, V _a1828, V[] _rest1824) => {
double x0_1831 = 0;
double a_1832 = 0;
double b_1833 = 0;
x0_1831 = ((-30D) + ((ToNum(kk_1829) - ((ToNum(r_1821) % 2D) * 0.5)) * 10D));
a_1832 = Max((-29.8), (x0_1831 + 0.3));
b_1833 = Min(29.8, (x0_1831 + 9.7));
return (((b_1833 - a_1832) > 1D) ? Call(box_11, V.Undef, ((V)(((a_1832 + b_1833) / 2D))), ((V)(((3D + (ToNum(r_1821) * 6.25)) + 0.3))), ((V)((-16.98))), ((V)((b_1833 - a_1832))), ((V)(5.6)), ((V)(0.04)), GetIdx(Arr(((V)("#6a3a2a")), ((V)("#5a3022")), ((V)("#734232")), ((V)("#4e2a1e"))), (((ToNum(r_1821) * 3D) + (ToNum(kk_1829) * 5D)) % 4D)), Lit(ref _sh[296], _ln[296], ((V)(0D)), ((V)(1D)))) : V.Null);
return default;
}, 1, "", true));
}, 1, "", true))).V), "filter", ref _mc1788[179], GV("Boolean", ref _ic1814[51])), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1772, V.Undef, FB_1777, InvokeC(Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis1857, int _argc1850, V r_1856, V _a1853, V _a1854, V _a1855, V[] _rest1851) => {
return Call(slabX_15, V.Undef, ((V)(0D)), ((V)((3D + (ToNum(Add(r_1856, ((V)(1D)))) * 6.25)))), ((V)((-16.95))), ((V)(59D)), ((V)(0.5)), ((V)(0.1)), ((V)("#2a1610")), Lit(ref _sh[298], _ln[298], ((V)(0D)), ((V)(1D))));
}, 1, "", true)), "concat", ref _mc1788[180], InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(Call(rep_45, V.Undef, ((V)(8D)), Fn((V _arrowThis1841, int _argc1834, V r_1840, V _a1837, V _a1838, V _a1839, V[] _rest1835) => {
return Call(rep_45, V.Undef, ((V)(5D)), Fn((V _arrowThis1849, int _argc1842, V kk_1848, V _a1845, V _a1846, V _a1847, V[] _rest1843) => {
return Call(box_11, V.Undef, ((V)(((-30D) + ((ToNum(Add(kk_1848, ((V)(1D)))) - ((ToNum(r_1840) % 2D) * 0.5)) * 10D)))), ((V)((3D + (ToNum(r_1840) * 6.25)))), ((V)((-16.95))), ((V)(0.5)), ((V)(6.25)), ((V)(0.1)), ((V)("#2a1610")), Lit(ref _sh[297], _ln[297], ((V)(0D)), ((V)(1D))));
}, 1, "", true));
}, 1, "", true))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1772, V.Undef, GetI(SLT_1774, 0), Arr(Call(box_11, V.Undef, ((V)((-29.7))), ((V)(3D)), ((V)((-1D))), ((V)(0.6)), ((V)(50D)), ((V)((D_1755 - 6D))), ((V)("#3a2620")), Lit(ref _sh[299], _ln[299], ((V)(0D)), ((V)(1D))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(on_1772, V.Undef, GetI(SLT_1774, 1), Arr(Call(box_11, V.Undef, ((V)(29.7)), ((V)(3D)), ((V)((-1D))), ((V)(0.6)), ((V)(50D)), ((V)((D_1755 - 6D))), ((V)("#3a2620")), Lit(ref _sh[300], _ln[300], ((V)(0D)), ((V)(1D))))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))));
Call(on_1772, V.Undef, GetI(SLT_1774, 0), Arr(Call(box_11, V.Undef, ((V)((-30.4))), ((V)(3D)), ((V)((ZF_1756 + 0.2))), ((V)(1.2)), ((V)(50.6)), ((V)(0.4)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[301], _ln[301], ((V)(0D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1772, V.Undef, GetI(SLT_1774, 1), Arr(Call(box_11, V.Undef, ((V)(30.4)), ((V)(3D)), ((V)((ZF_1756 + 0.2))), ((V)(1.2)), ((V)(50.6)), ((V)(0.4)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[302], _ln[302], ((V)(0D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1772, V.Undef, ST_1775, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(52.4)), ((V)((ZF_1756 + 0.2))), ((V)(62D)), ((V)(1.2)), ((V)(0.4)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[303], _ln[303], ((V)(0D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1772, V.Undef, FB_1777, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc1788[181], Fn((V _arrowThis1865, int _argc1858, V i_1864, V _a1861, V _a1862, V _a1863, V[] _rest1859) => {
return Call(box_11, V.Undef, ((V)(0D)), ((V)((46D - (ToNum(i_1864) * 3D)))), ((V)((-16.9))), ((V)((56D - (ToNum(i_1864) * 10D)))), ((V)((7D + (ToNum(i_1864) * 3D)))), ((V)(0.05)), ((V)("#0a0605")), Lit(ref _sh[304], _ln[304], ((V)(3D)), ((V)(1D)), ((V)(0.28))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1788[182], Fn((V _arrowThis1874, int _argc1866, V sg_1872, V i_1873, V _a1870, V _a1871, V[] _rest1867) => {
double x_1875 = 0;
V PIL_1876 = default;
x_1875 = (ToNum(sg_1872) * 51.5);
PIL_1876 = CallT(on_1772, V.Undef, GetK(PI2_1773, i_1873), Arr(Call(box_11, V.Undef, ((V)(x_1875)), ((V)(3D)), ((V)((ZF_1756 + 0.9))), ((V)(18D)), ((V)(52D)), ((V)(1.8)), PNT_1751, Call(PL_42, V.Undef, Lit(ref _sh[305], _ln[305], ((V)(0.3)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1772, V.Undef, PIL_1876, Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis1884, int _argc1877, V kk_1883, V _a1880, V _a1881, V _a1882, V[] _rest1878) => {
return Call(cyl_12, V.Undef, ((V)((x_1875 + ((ToNum(kk_1883) - 1.5) * 3.6)))), ((V)(11D)), ((V)((ZF_1756 + 1.8))), ((V)(0.8)), ((V)(42D)), Call(shade_21, V.Undef, PNT_1751, ((V)(0.84))), Lit(ref _sh[306], _ln[306], ((V)(8D)), ((V)(1D))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1772, V.Undef, GetK(PI2_1773, i_1873), Arr(Call(box_11, V.Undef, ((V)(x_1875)), ((V)(3D)), ((V)((ZF_1756 + 1.1))), ((V)(21D)), ((V)(6D)), ((V)(2.2)), PL2_1752, Call(PL_42, V.Undef, Lit(ref _sh[307], _ln[307], ((V)(0.3))))), Call(box_11, V.Undef, ((V)(x_1875)), ((V)(55D)), ((V)((ZF_1756 + 1.1))), ((V)(21D)), ((V)(6D)), ((V)(2.2)), PL2_1752, Call(PL_42, V.Undef, Lit(ref _sh[308], _ln[308], ((V)(0.3))))), Call(slabX_15, V.Undef, ((V)(x_1875)), ((V)(5.8)), ((V)((ZF_1756 + 2.35))), ((V)(20D)), ((V)(0.3)), ((V)(0.1)), Call(shade_21, V.Undef, PNT_1751, ((V)(0.8))), Lit(ref _sh[309], _ln[309], ((V)(0D)), ((V)(1D)))), Call(disc_17, V.Undef, ((V)((x_1875 - 8D))), ((V)(58D)), ((V)((ZF_1756 + 3.3))), ((V)(1.6)), ((V)(0.6)), PL2_1752, Lit(ref _sh[310], _ln[310], ((V)(12D)))), Call(disc_17, V.Undef, ((V)((x_1875 + 8D))), ((V)(58D)), ((V)((ZF_1756 + 3.3))), ((V)(1.6)), ((V)(0.6)), PL2_1752, Lit(ref _sh[311], _ln[311], ((V)(12D)))), Call(disc_17, V.Undef, ((V)((x_1875 - 8D))), ((V)(58D)), ((V)((ZF_1756 + 3.9))), ((V)(0.7)), ((V)(0.2)), Call(shade_21, V.Undef, PNT_1751, ((V)(0.8))), Lit(ref _sh[312], _ln[312], ((V)(8D)), ((V)(1D)))), Call(disc_17, V.Undef, ((V)((x_1875 + 8D))), ((V)(58D)), ((V)((ZF_1756 + 3.9))), ((V)(0.7)), ((V)(0.2)), Call(shade_21, V.Undef, PNT_1751, ((V)(0.8))), Lit(ref _sh[313], _ln[313], ((V)(8D)), ((V)(1D))))));
Call(on_1772, V.Undef, FR_1776, Arr(Call(box_11, V.Undef, ((V)(x_1875)), ((V)(61D)), ((V)((ZF_1756 + 1D))), ((V)(21D)), ((V)(25D)), ((V)(2D)), PNT_1751, Call(PL_42, V.Undef, Lit(ref _sh[314], _ln[314], ((V)(0.3))))), Call(disc_17, V.Undef, ((V)(x_1875)), ((V)(73.5)), ((V)((ZF_1756 + 2D))), ((V)(4.5)), ((V)(1D)), PL2_1752, Lit(ref _sh[315], _ln[315], ((V)(16D)))), Call(disc_17, V.Undef, ((V)(x_1875)), ((V)(73.5)), ((V)((ZF_1756 + 3D))), ((V)(1.8)), ((V)(0.6)), Call(shade_21, V.Undef, PNT_1751, ((V)(0.9))), Lit(ref _sh[316], _ln[316], ((V)(10D)), ((V)(1D))))));
return default;
}, 2, "", true));
Call(on_1772, V.Undef, FR_1776, Arr(Call(disc_17, V.Undef, ((V)(0D)), ((V)(73.5)), ((V)(ZF_1756)), ((V)(18D)), ((V)(0.9)), PL2_1752, Lit(ref _sh[317], _ln[317], ((V)(20D)), ((V)(7.5)), ((V)(28D)))), Call(disc_17, V.Undef, ((V)(0D)), ((V)(73.5)), ((V)((ZF_1756 + 0.9))), ((V)(15D)), ((V)(0.3)), Call(shade_21, V.Undef, PNT_1751, ((V)(0.93))), Lit(ref _sh[318], _ln[318], ((V)(15D)), ((V)(4.6)), ((V)(24D)), ((V)(1D))))));
CR_1778 = Call(box_11, V.Undef, ((V)(0D)), ((V)(86D)), ((V)(1D)), ((V)(134D)), ((V)(2D)), ((V)((D_1755 + 2D))), PNT_1751, Call(PL_42, V.Undef, Lit(ref _sh[319], _ln[319], ((V)(0.3)))));
PushC(o_1771, ref _mc1788[183], CR_1778);
Call(on_1772, V.Undef, CR_1778, Call(rep_45, V.Undef, ((V)(26D)), Fn((V _arrowThis1892, int _argc1885, V i_1891, V _a1888, V _a1889, V _a1890, V[] _rest1886) => {
return Call(box_11, V.Undef, ((V)(((-62.5) + (ToNum(i_1891) * 5D)))), ((V)(86.2)), ((V)(22.3)), ((V)(2.6)), ((V)(1.6)), ((V)(0.6)), PL2_1752, Lit(ref _sh[320], _ln[320], ((V)(0.2)), ((V)(1D))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
SH5_1779 = Call(box_11, V.Undef, ((V)(0D)), ((V)(88D)), ((V)(2D)), ((V)(140D)), ((V)(4D)), ((V)((D_1755 + 6D))), PL2_1752, Call(PL_42, V.Undef, Lit(ref _sh[321], _ln[321], ((V)(0.8)))));
PushC(o_1771, ref _mc1788[184], SH5_1779);
Call(on_1772, V.Undef, SH5_1779, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(89.2)), ((V)(25.05)), ((V)(139D)), ((V)(0.3)), ((V)(0.1)), Call(shade_21, V.Undef, PNT_1751, ((V)(0.82))), Lit(ref _sh[322], _ln[322], ((V)(0D)), ((V)(1D)))), Call(slabX_15, V.Undef, ((V)(0D)), ((V)(90.8)), ((V)(25.05)), ((V)(139D)), ((V)(0.25)), ((V)(0.1)), ((V)("#ffffff")), Lit(ref _sh[323], _ln[323], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
PushC(o_1771, ref _mc1788[185], Call(box_11, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(32D)), ((V)(0.4)), ((V)(18D)), ((V)("#ff7a2a")), Call(em_44, V.Undef, Lit(ref _sh[324], _ln[324], ((V)(0.55)), ((V)(2D))))));
InvokeC(Arr(((V)((-18D))), ((V)(18D))), "forEach", ref _mc1788[189], Fn((V _arrowThis1900, int _argc1893, V x_1899, V _a1896, V _a1897, V _a1898, V[] _rest1894) => {
MC[] _mc1901 = _mc;
PushC(o_1771, ref _mc1901[186], Call(rod_33, V.Undef, Arr(x_1899, ((V)(6D)), ((V)((-11D)))), Arr(x_1899, ((V)(6D)), ((V)(11D))), ((V)(0.8)), IRN_1754, Call(M__40, V.Undef, Lit(ref _sh[325], _ln[325], ((V)(8D))))));
InvokeC(Arr(((V)((-10D))), ((V)(10D))), "forEach", ref _mc1901[188], Fn((V _arrowThis1909, int _argc1902, V z_1908, V _a1905, V _a1906, V _a1907, V[] _rest1903) => {
MC[] _mc1910 = _mc;
return PushC(o_1771, ref _mc1910[187], Call(rod_33, V.Undef, Arr(x_1899, ((V)(3D)), z_1908), Arr(x_1899, ((V)(5.2)), z_1908), ((V)(0.7)), IRN_1754, Call(M__40, V.Undef, Lit(ref _sh[326], _ln[326], ((V)(6D))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-8D))), ((V)(8D))), "forEach", ref _mc1788[191], Fn((V _arrowThis1918, int _argc1911, V z_1917, V _a1914, V _a1915, V _a1916, V[] _rest1912) => {
MC[] _mc1919 = _mc;
return PushC(o_1771, ref _mc1919[190], Call(rod_33, V.Undef, Arr(((V)((-20D))), ((V)(7.6)), z_1917), Arr(((V)(20D)), ((V)(7.6)), z_1917), ((V)(0.8)), IRN_1754, Call(M__40, V.Undef, Lit(ref _sh[327], _ln[327], ((V)(8D))))));
}, 1, "", true));
LA_1780 = Call(rod_33, V.Undef, Arr(((V)((-20D))), ((V)(11D)), ((V)(6D))), Arr(((V)(20D)), ((V)(11D)), ((V)(6D))), ((V)(2.6)), ((V)("#6a5442")), Lit(ref _sh[328], _ln[328], ((V)(12D)), ((V)("cer"))));
LB_1781 = Call(rod_33, V.Undef, Arr(((V)((-18D))), ((V)(11.2)), ((V)((-6D)))), Arr(((V)(19D)), ((V)(11.6)), ((V)((-6D)))), ((V)(2.8)), ((V)("#5e4a3a")), Lit(ref _sh[329], _ln[329], ((V)(12D)), ((V)("cer"))));
LC_1782 = Call(rod_33, V.Undef, Arr(((V)((-12D))), ((V)(16.6)), ((V)((-4D)))), Arr(((V)(14D)), ((V)(16D)), ((V)(3D))), ((V)(2.2)), ((V)("#725a46")), Lit(ref _sh[330], _ln[330], ((V)(12D)), ((V)("cer"))));
InvokeC(o_1771, "push", ref _mc1788[192], LA_1780, LB_1781, LC_1782);
Call(on_1772, V.Undef, LA_1780, Arr(Call(solid_20, V.Undef, Lit(ref _sh[331], _ln[331], ((V)("x")), ((V)("el")), Arr(((V)(6D)), ((V)(11D))), ((V)(2.2)), ((V)(2.2)), ((V)(12D)), Arr(Arr(((V)(20D)), ((V)(0D))), Arr(((V)(20.15)), ((V)(0D)))), ((V)("#2a1a12")), ((V)(1D)))), Call(ball_13, V.Undef, ((V)((-6D))), ((V)(13.3)), ((V)(7.4)), ((V)(1.8)), ((V)("#ff8a3a")), Call(em_44, V.Undef, Lit(ref _sh[332], _ln[332], ((V)(0.4)), ((V)(3D)), ((V)(8D))))), Call(ball_13, V.Undef, ((V)(8D)), ((V)(13.2)), ((V)(7.6)), ((V)(1.4)), ((V)("#ff8a3a")), Call(em_44, V.Undef, Lit(ref _sh[333], _ln[333], ((V)(0.4)), ((V)(3D)), ((V)(8D)))))));
MP_1783 = Arr(((V)(0D)), ((V)(92D)), ((V)((-16D))));
RT_1784 = Call(rotF_32, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.06))));
MF_1785 = Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)(0D)), ((V)(92D)), ((V)((-17D))), ((V)(46D)), ((V)(40D)), ((V)(2D)), ((V)("#c9a04a")), Call(M__40, V.Undef, Lit(ref _sh[334], _ln[334], ((V)(0.8))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.06))), MP_1783);
PushC(o_1771, ref _mc1788[193], MF_1785);
Call(on_1772, V.Undef, MF_1785, Arr(Call(tilt_30, V.Undef, Call(box_11, V.Undef, ((V)(0D)), ((V)(95D)), ((V)((-15.95))), ((V)(40D)), ((V)(34D)), ((V)(0.1)), ((V)("#cfe3ea")), Lit(ref _sh[335], _ln[335], ((V)(0.4)), ((V)(1D)), ((V)(1D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.06))), MP_1783)), Call(RT_1784, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))));
InvokeC(Arr(((V)((-54D))), ((V)(54D))), "forEach", ref _mc1788[194], Fn((V _arrowThis1927, int _argc1920, V x_1926, V _a1923, V _a1924, V _a1925, V[] _rest1921) => {
Invoke(o_1771, "push", Call(cyl_12, V.Undef, x_1926, ((V)(92D)), ((V)(6D)), ((V)(3.4)), ((V)(1.4)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[336], _ln[336], ((V)(14D))))), Call(cyl_12, V.Undef, x_1926, ((V)(93.4)), ((V)(6D)), ((V)(1.2)), ((V)(10D)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[337], _ln[337], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.8))))))), Call(cyl_12, V.Undef, x_1926, ((V)(103.4)), ((V)(6D)), ((V)(2.2)), ((V)(1.6)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[338], _ln[338], ((V)(12D))))), Call(cyl_12, V.Undef, x_1926, ((V)(105D)), ((V)(6D)), ((V)(1.4)), ((V)(12D)), ((V)("#f8f2e4")), Lit(ref _sh[339], _ln[339], ((V)(12D)), ((V)("cer")))), Call(rod_33, V.Undef, Arr(x_1926, ((V)(117D)), ((V)(6D))), Arr(x_1926, ((V)(118.2)), ((V)(6D))), ((V)(0.18)), ((V)("#2a2020")), Lit(ref _sh[340], _ln[340], ((V)(4D)))));
return default;
}, 1, "", true));
VS_1786 = Call(cyl_12, V.Undef, ((V)((-32D))), ((V)(92D)), ((V)(4D)), ((V)(4D)), ((V)(12D)), ((V)("#e9e4da")), Lit(ref _sh[341], _ln[341], ((V)(16D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.7))))));
PushC(o_1771, ref _mc1788[195], VS_1786);
Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis1935, int _argc1928, V i_1934, V _a1931, V _a1932, V _a1933, V[] _rest1929) => {
double a_1936 = 0;
V tp_1937 = default;
a_1936 = ((-0.6) + (ToNum(i_1934) * 0.4));
tp_1937 = Arr(((V)(((-32D) + (FdLibm.Sin(a_1936) * 9D)))), ((V)((116D + ((ToNum(i_1934) % 2D) * 3D)))), ((V)((4D + (NumTruthy((ToNum(i_1934) % 2D)) ? 2D : (-2D))))));
Call(on_1772, V.Undef, VS_1786, Arr(Call(rod_33, V.Undef, Arr(((V)((-32D))), ((V)(103D)), ((V)(4D))), tp_1937, ((V)(0.3)), ((V)("#6a7a5a")), Lit(ref _sh[342], _ln[342], ((V)(4D))))));
Call(rep_45, V.Undef, ((V)(3D)), Fn((V _arrowThis1945, int _argc1938, V j_1944, V _a1941, V _a1942, V _a1943, V[] _rest1939) => {
double t_1946 = 0;
t_1946 = (0.45 + (ToNum(j_1944) * 0.25));
Call(on_1772, V.Undef, VS_1786, Arr(Call(ball_13, V.Undef, ((V)((((-32D) + (ToNum(Add(GetI(tp_1937, 0), ((V)(32D)))) * t_1946)) + (NumTruthy((ToNum(j_1944) % 2D)) ? 1.4 : (-1.4))))), ((V)((103D + ((ToNum(GetI(tp_1937, 1)) - 103D) * t_1946)))), ((V)((4D + ((ToNum(GetI(tp_1937, 2)) - 4D) * t_1946)))), ((V)(1.3)), ((V)("#9fb5a0")), Lit(ref _sh[343], _ln[343], ((V)(0.35)), ((V)(3D)), ((V)(8D))))));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)("#2b3f7a")), ((V)(20D)), ((V)(2.8))), Arr(((V)("#e9dfcc")), ((V)(18D)), ((V)(2.4)))), "reduce", ref _mc1788[198], Fn((V _arrowThis1961, int _argc1947, V yy_1953, V _a1950, V _a1951, V _a1952, V[] _rest1948) => {
MC[] _mc1971 = _mc;
V col_1956 = default;
V w_1958 = default;
V h_1960 = default;
{ V _t1954 = ListOf(_a1950);
{ V _t1955 = GetIdx(_t1954, 0D);
col_1956 = _t1955; }
{ V _t1957 = GetIdx(_t1954, 1D);
w_1958 = _t1957; }
{ V _t1959 = GetIdx(_t1954, 2D);
h_1960 = _t1959; }
}
InvokeC(Call(book_53, V.Undef, ((V)(32D)), yy_1953, ((V)(6D)), w_1958, h_1960, ((V)(13D)), col_1956, ((V)(0.05))), "forEach", ref _mc1971[197], Fn((V _arrowThis1969, int _argc1962, V s_1968, V _a1965, V _a1966, V _a1967, V[] _rest1963) => {
MC[] _mc1970 = _mc;
return PushC(o_1771, ref _mc1970[196], s_1968);
}, 1, "", true));
return Add(yy_1953, h_1960);
return default;
}, 2, "", true), ((V)(92D)));
CL_1787 = Call(box_11, V.Undef, ((V)(32D)), ((V)(97.2)), ((V)(6D)), ((V)(6D)), ((V)(7D)), ((V)(4D)), BR_29, Call(M__40, V.Undef, Lit(ref _sh[344], _ln[344], ((V)(0.8)), ((V)(1D)))));
PushC(o_1771, ref _mc1788[199], CL_1787);
Call(on_1772, V.Undef, CL_1787, Arr(Call(disc_17, V.Undef, ((V)(32D)), ((V)(101.2)), ((V)(8.05)), ((V)(2.2)), ((V)(0.1)), ((V)("#f6f0e2")), Lit(ref _sh[345], _ln[345], ((V)(14D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_1771;
return default;
}, 0, "build", true), Fn((V _arrowThis1979, int _argc1972, V c_1978, V _a1975, V _a1976, V _a1977, V[] _rest1973) => {
MC[] _mc1988 = _mc;
IC[] _ic1987 = _ic;
V @out_1980 = default;
V k_1981 = default;
V F_1982 = default;
V ib_1983 = default;
JsStrBuf g_1984 = null;
V RT_1985 = default;
V MO_1986 = default;
@out_1980 = Lit(ref _sh[346], _ln[346], ((V)("")), ((V)("")));
k_1981 = GetC(c_1978, "k", ref _ic1987[52]);
if (LtN(Call(face_59, V.Undef, c_1978, ((V)(0D)), ((V)(1D))), 0.05)) {
return @out_1980;
}
F_1982 = Call(fireIn_62, V.Undef, c_1978, ((V)("q23mf")), Arr(Arr(((V)((-30D))), ((V)(3D)), ((V)(ZF_1756))), Arr(((V)(30D)), ((V)(3D)), ((V)(ZF_1756))), Arr(((V)(30D)), ((V)(53D)), ((V)(ZF_1756))), Arr(((V)((-30D))), ((V)(53D)), ((V)(ZF_1756)))), Arr(Arr(((V)((-12D))), ((V)(12.6)), ((V)(6D)), ((V)(0.7))), Arr(((V)(0D)), ((V)(13.6)), ((V)(4D)), ((V)(0.85))), Arr(((V)(12D)), ((V)(12.6)), ((V)(6D)), ((V)(0.7))), Arr(((V)((-5D))), ((V)(18D)), ((V)((-3D))), ((V)(0.6))), Arr(((V)(6D)), ((V)(18D)), ((V)((-2D))), ((V)(0.62)))));
ib_1983 = InvokeC(c_1978, "p", ref _mc1988[200], ((V)(0D)), ((V)(18D)), ((V)((-4D))));
g_1984 = new JsStrBuf(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(ib_1983, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(ib_1983, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((30D * ToNum(k_1981)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((22D * ToNum(k_1981)))))).S("\" fill=\"url(#q23mi)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.5;0.85;0.6;0.8;0.5")), ((V)(2.4)))).S("</ellipse>").End());
InvokeC(Arr(Arr(((V)((-12D))), ((V)(6D))), Arr(((V)(0D)), ((V)(5D))), Arr(((V)(12D)), ((V)(6D)))), "forEach", ref _mc1988[202], Fn((V _arrowThis2001, int _argc1989, V _a1991, V i_1995, V _a1993, V _a1994, V[] _rest1990) => {
MC[] _mc2003 = _mc;
V q_2002 = default;
V x_1998 = default;
V z_2000 = default;
{ V _t1996 = ListOf(_a1991);
{ V _t1997 = GetIdx(_t1996, 0D);
x_1998 = _t1997; }
{ V _t1999 = GetIdx(_t1996, 1D);
z_2000 = _t1999; }
}
q_2002 = InvokeC(c_1978, "p", ref _mc2003[201], x_1998, ((V)(10.6)), Add(z_2000, ((V)(2.4))));
g_1984.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_2002, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_2002, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1981)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_1981)))))).S("\" fill=\"#5aa8ff\" opacity=\"0.6\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.35;0.75;0.45;0.7;0.35")), ((V)(H1266((1.1 + (ToNum(i_1995) * 0.2))))), ((V)(H1266(((-ToNum(i_1995)) * 0.3)))))).S("</ellipse>");
return default;
}, 2, "", true));
OpSetC(@out_1980, "defs", 0, ((V)(JsStrBuf.Begin().V(Add(Add(GetC(F_1982, "defs", ref _ic1987[53]), Call(RG_50, V.Undef, ((V)("q23mi")), ((V)("#ffb05a")), ((V)("#ff6a2a")), ((V)(0.45)))), Call(RG_50, V.Undef, ((V)("q23mc")), ((V)("#fff3b0")), ((V)("#ffb347")), ((V)(0.8))))).S("<pattern id=\"q23mm\" width=\"2\" height=\"2\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0L2 2M2 0L0 2\" stroke=\"#1d1e21\" stroke-width=\"0.25\"/></pattern>").End())), ref _ic1987[54]);
OpSetC(@out_1980, "front", 0, ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#q23mf)\">").S(g_1984.Str).V(GetC(F_1982, "g", ref _ic1987[55])).S("</g>").End())), ref _ic1987[56]);
InvokeC(Arr(((V)((-54D))), ((V)(54D))), "forEach", ref _mc1988[204], Fn((V _arrowThis2012, int _argc2004, V x_2010, V i_2011, V _a2008, V _a2009, V[] _rest2005) => {
MC[] _mc2014 = _mc;
IC[] _ic2015 = _ic;
V q_2013 = default;
q_2013 = InvokeC(c_1978, "p", ref _mc2014[203], x_2010, ((V)(120.2)), ((V)(6D)));
OpSetC(@out_1980, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_57, V.Undef, q_2013)).S(") scale(").V(Call(f1_23, V.Undef, k_1981)).S(")\"><ellipse cy=\"-1.2\" rx=\"3.2\" ry=\"3.8\" fill=\"url(#q23mc)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.5;0.75;0.4")), ((V)(1.5)), ((V)(H1266(((-ToNum(i_2011)) * 0.5)))))).S("</ellipse><path d=\"M0 -3.4Q1.5 -1 0.4 0.6Q-1.3 0 0 -3.4Z\" fill=\"#ffcf4a\" stroke=\"#ff8a2a\" stroke-width=\"0.2\"><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;7;-5;4;0\" dur=\"1.4s\" begin=\"").N(H1266(((-ToNum(i_2011)) * 0.4))).S("s\" repeatCount=\"indefinite\"/></path></g>").End())), ref _ic2015[57]);
return default;
}, 2, "", true));
RT_1985 = Call(rotF_32, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.06))));
MO_1986 = Call(rp_49, V.Undef, RT_1985, Arr(((V)(0D)), ((V)(92D)), ((V)((-16D)))), Arr(((V)((-20D))), ((V)(129D)), ((V)((-15.85)))));
OpSetC(@out_1980, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_36, V.Undef, GetC(c_1978, "p", ref _ic1987[58]), MO_1986, Call(RT_1985, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))), Call(RT_1985, V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))))).S("\"><clipPath id=\"q23mr\"><rect width=\"40\" height=\"34\" rx=\"0.4\"/></clipPath><g clip-path=\"url(#q23mr)\"><rect x=\"-30\" width=\"14\" height=\"34\" fill=\"#ffffff\" opacity=\"0.35\" transform=\"skewX(-20)\">").V(Call(an_37, V.Undef, ((V)("x")), ((V)("-30;70;70")), ((V)(11D)))).S("</rect></g></g>").End())), ref _ic1987[59]);
if (GtN(Call(face_59, V.Undef, c_1978, ((V)(0D)), ((V)(1D))), 0.3)) {
OpSetC(@out_1980, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_36, V.Undef, GetC(c_1978, "p", ref _ic1987[60]), Arr(((V)((-30D))), ((V)(34D)), ((V)(27D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\"><path d=\"M0 31V6Q30 -3 60 6V31Z\" fill=\"url(#q23mm)\" stroke=\"#b8862e\" stroke-width=\"1.2\"/><path d=\"M0 31V6Q30 -3 60 6V31Z\" fill=\"#000000\" opacity=\"0.12\"/><path d=\"M-1 31H4M56 31H61\" stroke=\"#b8862e\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><circle cx=\"30\" cy=\"0.6\" r=\"1.4\" fill=\"#d4a548\"/></g>").End())), ref _ic1987[61]);
}
return @out_1980;
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[62]);
SetC(N_25, "susp23", Fn((V _arrowThis2023, int _argc2016, V S_2022, V _a2019, V _a2020, V _a2021, V[] _rest2017) => {
V BK_2024 = default;
double OY_2025 = 0;
double OA_2026 = 0;
double OB_2027 = 0;
double OZ_2028 = 0;
BK_2024 = ((V)("#2a2b2e"));
OY_2025 = 42D;
OA_2026 = 14D;
OB_2027 = 10D;
OZ_2028 = 28.95;
return Lit(ref _sh[369], _ln[369], ((V)(132D)), ((V)(84D)), Fn((V _arrowThis2035, int _argc2029, V _a2031, V _a2032, V _a2033, V _a2034, V[] _rest2030) => {
return Lit(ref _sh[348], _ln[348], ((V)(34D)), ((V)(74D)));
}, 0, "glow", true), Fn((V _arrowThis2042, int _argc2036, V _a2038, V _a2039, V _a2040, V _a2041, V[] _rest2037) => {
MC[] _mc2048 = _mc;
IC[] _ic2049 = _ic;
V o_2043 = default;
V on_2044 = default;
V PLT_2045 = default;
V BW_2046 = default;
V ST_2047 = default;
o_2043 = Arr();
on_2044 = Call(glue_48, V.Undef, o_2043);
PLT_2045 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(34D)), ((V)(2.4)), ((V)("#3a3c40")), Lit(ref _sh[349], _ln[349], ((V)(32D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.98))), Arr(((V)(2.4)), ((V)(0D)), ((V)(1D))))));
PushC(o_2043, ref _mc2048[205], PLT_2045);
Call(on_2044, V.Undef, PLT_2045, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(30D)), ((V)(0.3)), ((V)("#55585e")), Lit(ref _sh[350], _ln[350], ((V)(30D)), ((V)("cer")), ((V)(1D)))), Call(band_46, V.Undef, ((V)(0D)), ((V)(0.6)), ((V)(0D)), ((V)(34.05)), ((V)(1.2)), ((V)("#8a8f96")), Call(M__40, V.Undef, Lit(ref _sh[351], _ln[351], ((V)(30D)))))));
BW_2046 = InvokeC(GetC(RD_8, "H16", ref _ic2049[63]), "loft", ref _mc2048[206], Arr(Arr(((V)(22D)), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(6D))), Arr(((V)(24D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(14D))), Arr(((V)(28D)), ((V)(0D)), ((V)(0D)), ((V)(21D)), ((V)(21D))), Arr(((V)(34D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(26D))), Arr(((V)(42D)), ((V)(0D)), ((V)(0D)), ((V)(27D)), ((V)(27D))), Arr(((V)(50D)), ((V)(0D)), ((V)(0D)), ((V)(25D)), ((V)(25D))), Arr(((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(20D))), Arr(((V)(64D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(14D))), Arr(((V)(68D)), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(8D)))), BK_2024, Lit(ref _sh[352], _ln[352], ((V)(32D)), ((V)("metal")), ((V)(1D))));
PushC(o_2043, ref _mc2048[207], BW_2046);
Call(on_2044, V.Undef, BW_2046, Arr(Call(band_46, V.Undef, ((V)(0D)), ((V)(30.6)), ((V)(0D)), ((V)(23.9)), ((V)(0.5)), ((V)("#3e4046")), Call(M__40, V.Undef, Lit(ref _sh[353], _ln[353], ((V)(30D))))), Call(band_46, V.Undef, ((V)(0D)), ((V)(53.5)), ((V)(0D)), ((V)(23.4)), ((V)(0.5)), ((V)("#3e4046")), Call(M__40, V.Undef, Lit(ref _sh[354], _ln[354], ((V)(30D)))))));
Call(on_2044, V.Undef, PLT_2045, Call(rep_45, V.Undef, ((V)(16D)), Fn((V _arrowThis2057, int _argc2050, V i_2056, V _a2053, V _a2054, V _a2055, V[] _rest2051) => {
double a_2058 = 0;
a_2058 = (((ToNum(i_2056) / 16D) * 2D) * PI_26);
return Call(ball_13, V.Undef, ((V)((FdLibm.Cos(a_2058) * 32.4))), ((V)(2.45)), ((V)((FdLibm.Sin(a_2058) * 32.4))), ((V)(0.6)), ((V)("#8a8f96")), Call(M__40, V.Undef, Lit(ref _sh[355], _ln[355], ((V)(0.4)), ((V)(2D)), ((V)(6D)), ((V)(1D)))));
return default;
}, 1, "", true)));
ST_2047 = CallT(on_2044, V.Undef, BW_2046, Arr(Call(solid_20, V.Undef, Lit(ref _sh[356], _ln[356], ((V)("z")), ((V)("el")), Arr(((V)(0D)), ((V)(OY_2025))), ((V)(15.5)), ((V)(11.5)), ((V)(28D)), Arr(Arr(((V)(18D)), ((V)(0D))), Arr(((V)(28D)), ((V)(0D)))), BK_2024, ((V)("metal"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_2044, V.Undef, ST_2047, Arr(Call(solid_20, V.Undef, Lit(ref _sh[357], _ln[357], ((V)("z")), ((V)("el")), Arr(((V)(0D)), ((V)(OY_2025))), ((V)(16.4)), ((V)(12.4)), ((V)(28D)), Arr(Arr(((V)(27.6)), ((V)(0D))), Arr(((V)(28.8)), ((V)(0D)))), ((V)("#3a3b40")), ((V)("metal")), ((V)(1D)))), Call(disc_17, V.Undef, ((V)(0D)), ((V)(OY_2025)), ((V)(28.8)), ((V)(OA_2026)), ((V)(0.15)), ((V)("#120d0a")), Lit(ref _sh[358], _ln[358], ((V)(OA_2026)), ((V)(OB_2027)), ((V)(28D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(o_2043, "push", ref _mc2048[208], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(68D)), ((V)(0D)), ((V)(5.4)), ((V)(118D)), BK_2024, Call(M__40, V.Undef, Lit(ref _sh[359], _ln[359], ((V)(18D)), ((V)(1D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(186D)), ((V)(0D)), ((V)(9D)), ((V)(4D)), ((V)("#3a3b40")), Call(M__40, V.Undef, Lit(ref _sh[360], _ln[360], ((V)(18D))))));
Call(on_2044, V.Undef, GetIdx(o_2043, (ToNum(GetLen(o_2043)) - 2D)), Arr(Call(band_46, V.Undef, ((V)(0D)), ((V)(92D)), ((V)(0D)), ((V)(5.45)), ((V)(1D)), ((V)("#3a3b40")), Call(M__40, V.Undef, Lit(ref _sh[361], _ln[361], ((V)(16D)))))));
InvokeC(Arr(((V)((-12D))), ((V)(10D))), "forEach", ref _mc2048[210], Fn((V _arrowThis2066, int _argc2059, V z_2065, V _a2062, V _a2063, V _a2064, V[] _rest2060) => {
MC[] _mc2067 = _mc;
return PushC(o_2043, ref _mc2067[209], Call(box_11, V.Undef, ((V)(50D)), ((V)(0D)), z_2065, ((V)(26.4)), ((V)(1.2)), ((V)(1.4)), BK_2024, Call(M__40, V.Undef, Lit(ref _sh[362], _ln[362], ((V)(0.3))))));
}, 1, "", true));
InvokeC(Arr(((V)(37.4)), ((V)(62.6))), "forEach", ref _mc2048[213], Fn((V _arrowThis2075, int _argc2068, V x_2074, V _a2071, V _a2072, V _a2073, V[] _rest2069) => {
MC[] _mc2085 = _mc;
return InvokeC(Arr(((V)((-12D))), ((V)(10D))), "forEach", ref _mc2085[212], Fn((V _arrowThis2083, int _argc2076, V z_2082, V _a2079, V _a2080, V _a2081, V[] _rest2077) => {
MC[] _mc2084 = _mc;
return PushC(o_2043, ref _mc2084[211], Call(box_11, V.Undef, x_2074, ((V)(1.2)), z_2082, ((V)(1.2)), ((V)(15D)), ((V)(1.4)), BK_2024, Call(M__40, V.Undef, Lit(ref _sh[363], _ln[363], ((V)(0.3))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(42.4)), ((V)(5D))), Arr(((V)(50D)), ((V)(5D))), Arr(((V)(57.6)), ((V)(5D))), Arr(((V)(46.2)), ((V)(11.58))), Arr(((V)(53.8)), ((V)(11.58))), Arr(((V)(50D)), ((V)(18.16)))), "forEach", ref _mc2048[215], Fn((V _arrowThis2098, int _argc2086, V _a2088, V i_2092, V _a2090, V _a2091, V[] _rest2087) => {
MC[] _mc2100 = _mc;
V LG_2099 = default;
V x_2095 = default;
V y_2097 = default;
{ V _t2093 = ListOf(_a2088);
{ V _t2094 = GetIdx(_t2093, 0D);
x_2095 = _t2094; }
{ V _t2096 = GetIdx(_t2093, 1D);
y_2097 = _t2096; }
}
LG_2099 = Call(solid_20, V.Undef, Lit(ref _sh[364], _ln[364], ((V)("z")), ((V)("el")), Arr(x_2095, y_2097), ((V)(3.8)), ((V)(3.6)), ((V)(12D)), Arr(Arr(((V)((-13D))), ((V)(0D))), Arr(((V)(11D)), ((V)(0D)))), ((V)((NumTruthy((ToNum(i_2092) % 2D)) ? "#7a5234" : "#8a5a34"))), ((V)("wood"))));
PushC(o_2043, ref _mc2100[214], LG_2099);
Call(on_2044, V.Undef, LG_2099, Arr(Call(disc_17, V.Undef, x_2095, y_2097, ((V)(11D)), ((V)(3.2)), ((V)(0.3)), ((V)("#d9b48a")), Call(W__39, V.Undef, Lit(ref _sh[365], _ln[365], ((V)(12D)), ((V)(1D))))), Call(disc_17, V.Undef, x_2095, y_2097, ((V)(11.3)), ((V)(1.8)), ((V)(0.08)), ((V)("#b88a5a")), Lit(ref _sh[366], _ln[366], ((V)(10D)), ((V)(1D)))), Call(disc_17, V.Undef, x_2095, y_2097, ((V)(11.38)), ((V)(0.6)), ((V)(0.06)), ((V)("#8a5a34")), Lit(ref _sh[367], _ln[367], ((V)(8D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 2, "", true));
return o_2043;
return default;
}, 0, "build", true), Fn((V _arrowThis2108, int _argc2101, V c_2107, V _a2104, V _a2105, V _a2106, V[] _rest2102) => {
MC[] _mc2125 = _mc;
IC[] _ic2115 = _ic;
V k_2109 = default;
V @out_2110 = default;
V EP_2111 = default;
V q_2112 = default;
V F_2113 = default;
V hc_2114 = default;
k_2109 = GetC(c_2107, "k", ref _ic2115[64]);
@out_2110 = Lit(ref _sh[368], _ln[368], Add(Call(RG_50, V.Undef, ((V)("q23sh")), ((V)("#ffcf6a")), ((V)("#ff7a22")), ((V)(0.95))), Call(RG_50, V.Undef, ((V)("q23sp")), ((V)("#ffb05a")), ((V)("#ff7a2a")), ((V)(0.45)))), ((V)("")));
OpSetC(@out_2110, "front", 0, Call(fxEll_35, V.Undef, c_2107, ((V)(0D)), ((V)(2.8)), ((V)(14D)), ((V)(20D)), ((V)("url(#q23sp)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.5;0.75;0.4")), ((V)(1.8)))), ref _ic2115[65]);
if (LtN(Call(face_59, V.Undef, c_2107, ((V)(0D)), ((V)(1D))), 0.05)) {
return @out_2110;
}
EP_2111 = Call(rep_45, V.Undef, ((V)(28D)), FnTup((V _arrowThis2123, int _argc2116, V i_2122, V _a2119, V _a2120, V _a2121, V[] _rest2117) => {
double t_2124 = 0;
t_2124 = (((ToNum(i_2122) / 28D) * 2D) * PI_26);
return new Tup(((V)((FdLibm.Cos(t_2124) * OA_2026))), ((V)((OY_2025 + (FdLibm.Sin(t_2124) * OB_2027)))), ((V)(OZ_2028)));
return default;
}, 1, "", true));
q_2112 = InvokeC(c_2107, "p", ref _mc2125[216], ((V)(0D)), ((V)((OY_2025 - 6D))), ((V)(24D)));
F_2113 = InvokeC(GetC(RD_8, "H", ref _ic2115[66]), "fire", ref _mc2125[217], c_2107, Arr(Arr(((V)((-3.4))), ((V)((OY_2025 - 6.4))), ((V)(23D)), ((V)(0.5))), Arr(((V)(3.6)), ((V)((OY_2025 - 6D))), ((V)(23.4)), ((V)(0.44)))));
OpSetC(@out_2110, "defs", 0, ((V)(JsStrBuf.Begin().S("<clipPath id=\"q23so\"><path d=\"").V(Call(qd_61, V.Undef, c_2107, EP_2111)).S("\"/></clipPath>").V(Call(RG_50, V.Undef, ((V)("q23ht2")), ((V)("#c98a4a")), ((V)("#6a4a8a")), ((V)(0.4)))).End())), ref _ic2115[67]);
hc_2114 = InvokeC(c_2107, "p", ref _mc2125[218], ((V)(0D)), ((V)(OY_2025)), ((V)(29D)));
SetC(@out_2110, "front", ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(hc_2114, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(hc_2114, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((24D * ToNum(k_2109)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((19D * ToNum(k_2109)))))).S("\" fill=\"url(#q23ht2)\" opacity=\"0.55\"/>").V(GetC(@out_2110, "front", ref _ic2115[68])).End())), ref _ic2115[69]);
OpSetC(@out_2110, "front", 0, ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#q23so)\"><ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_2112, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_2112, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((13D * ToNum(k_2109)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(k_2109)))))).S("\" fill=\"url(#q23sh)\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.75;0.95;0.6")), ((V)(1.8)))).S("</ellipse><ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_2112, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetI(q_2112, 1), ((V)((2.6 * ToNum(k_2109))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((11D * ToNum(k_2109)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_2109)))))).S("\" fill=\"#8a8580\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_2112, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetI(q_2112, 1), ((V)((2D * ToNum(k_2109))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(k_2109)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_2109)))))).S("\" fill=\"#ff7a2a\" opacity=\"0.6\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.3;0.7;0.4")), ((V)(1.3)))).S("</ellipse>").S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_2112, 0)) - (9D * ToNum(k_2109))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_2112, 1)) - (1.4 * ToNum(k_2109))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((18D * ToNum(k_2109)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_2109)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(k_2109)))))).S("\" fill=\"#5a3418\" transform=\"rotate(-6 ").V(Call(P2_57, V.Undef, q_2112)).S(")\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_2112, 0)) - (8D * ToNum(k_2109))))))).S("\" y=\"").V(Call(f1_23, V.Undef, Add(GetI(q_2112, 1), ((V)((0.2 * ToNum(k_2109))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((16D * ToNum(k_2109)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2109)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_2109)))))).S("\" fill=\"#6a3e1e\" transform=\"rotate(8 ").V(Call(P2_57, V.Undef, q_2112)).S(")\"/>").V(GetC(F_2113, "over", ref _ic2115[70])).S("</g>").End())), ref _ic2115[71]);
Call(rep_45, V.Undef, ((V)(4D)), Fn((V _arrowThis2133, int _argc2126, V i_2132, V _a2129, V _a2130, V _a2131, V[] _rest2127) => {
MC[] _mc2137 = _mc;
IC[] _ic2138 = _ic;
V a_2134 = default;
double b_2135 = 0;
double dx_2136 = 0;
a_2134 = InvokeC(c_2107, "p", ref _mc2137[219], ((V)(((-2D) + (ToNum(i_2132) * 1.4)))), ((V)((OY_2025 + 6D))), ((V)((OZ_2028 + 1D))));
b_2135 = H1266(((-ToNum(i_2132)) * 0.9));
dx_2136 = (((NumTruthy((ToNum(i_2132) % 2D)) ? 1D : (-1D)) * 5D) * ToNum(k_2109));
OpSetC(@out_2110, "front", 0, ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(a_2134, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(a_2134, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.45 * ToNum(k_2109)))))).S("\" fill=\"#ffd66b\" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_2134, 1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(a_2134, 1)) - (26D * ToNum(k_2109))))))).End())), ((V)(2.6)), ((V)(b_2135)))).V(Call(an_37, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_2134, 0))).S(";").V(Call(f1_23, V.Undef, Add(GetI(a_2134, 0), ((V)(dx_2136))))).End())), ((V)(2.6)), ((V)(b_2135)))).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)(2.6)), ((V)(b_2135)))).S("</circle>").End())), ref _ic2138[72]);
return default;
}, 1, "", true));
return @out_2110;
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[73]);
SetC(N_25, "etha23", Fn((V _arrowThis2146, int _argc2139, V S_2145, V _a2142, V _a2143, V _a2144, V[] _rest2140) => {
V ST_2147 = default;
V GL_2148 = default;
double W_2149 = 0;
double D_2150 = 0;
ST_2147 = ((V)("#1b1d22"));
GL_2148 = ((V)("#d6f0fa"));
W_2149 = 112D;
D_2150 = 40D;
return Lit(ref _sh[388], _ln[388], ((V)((W_2149 + 4D))), ((V)((D_2150 + 6D))), Fn((V _arrowThis2157, int _argc2151, V _a2153, V _a2154, V _a2155, V _a2156, V[] _rest2152) => {
return Lit(ref _sh[370], _ln[370], ((V)(8D)), ((V)(70D)));
}, 0, "glow", true), Fn((V _arrowThis2164, int _argc2158, V _a2160, V _a2161, V _a2162, V _a2163, V[] _rest2159) => {
MC[] _mc2173 = _mc;
V o_2165 = default;
V on_2166 = default;
V R_2167 = default;
V SB_2168 = default;
V BT_2169 = default;
V FP_2170 = default;
V BP_2171 = default;
V SP_2172 = default;
o_2165 = Arr();
on_2166 = Call(glue_48, V.Undef, o_2165);
R_2167 = Call(R0_47, V.Undef, ((V)("etha")));
PushC(o_2165, ref _mc2173[220], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(6D)), ((V)(16D)), ((V)("#0d0e10")), Lit(ref _sh[371], _ln[371], ((V)(0.6)), ((V)("cer")))));
SB_2168 = Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(W_2149)), ((V)(9D)), ((V)(D_2150)), ST_2147, Lit(ref _sh[372], _ln[372], ((V)(1.4)), ((V)("cer")), ((V)(1D))));
PushC(o_2165, ref _mc2173[221], SB_2168);
Call(on_2166, V.Undef, SB_2168, InvokeC(Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(6.1)), ((V)(((D_2150 / 2D) + 0.05))), ((V)((W_2149 - 6D))), ((V)(0.6)), ((V)(0.1)), ((V)("#ffb45a")), Call(em_44, V.Undef, Lit(ref _sh[374], _ln[374], ((V)(0D))))), Call(slabX_15, V.Undef, ((V)(0D)), ((V)(13.4)), ((V)(((D_2150 / 2D) + 0.05))), ((V)((W_2149 - 3D))), ((V)(0.5)), ((V)(0.1)), ((V)("#8a8f96")), Call(M__40, V.Undef, Lit(ref _sh[375], _ln[375], ((V)(0D)), ((V)(1D))))), Call(box_11, V.Undef, ((V)(44D)), ((V)(9D)), ((V)(((D_2150 / 2D) + 0.05))), ((V)(10D)), ((V)(3D)), ((V)(0.1)), ((V)("#0e1a24")), Lit(ref _sh[376], _ln[376], ((V)(0.6)), ((V)(1D))))), "concat", ref _mc2173[222], Call(pipe_34, V.Undef, Arr(Arr(((V)((((-W_2149) / 2D) + 2D))), ((V)(11.8)), ((V)(((D_2150 / 2D) + 0.05)))), Arr(((V)((-30D))), ((V)(9.6)), ((V)(((D_2150 / 2D) + 0.05)))), Arr(((V)((-12D))), ((V)(10.6)), ((V)(((D_2150 / 2D) + 0.05)))), Arr(((V)(8D)), ((V)(8.4)), ((V)(((D_2150 / 2D) + 0.05))))), ((V)(0.12)), ((V)("#4a4d55")), Lit(ref _sh[373], _ln[373], ((V)(4D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_2166, V.Undef, SB_2168, InvokeC(Call(pipe_34, V.Undef, Arr(Arr(((V)((((-W_2149) / 2D) + 3D))), ((V)(15.02)), ((V)((-16D)))), Arr(((V)((-36D))), ((V)(15.02)), ((V)((-9D)))), Arr(((V)((-30D))), ((V)(15.02)), ((V)(6D))), Arr(((V)((-44D))), ((V)(15.02)), ((V)(18D)))), ((V)(0.12)), ((V)("#3e4148")), Lit(ref _sh[378], _ln[378], ((V)(4D)), ((V)(1D)))), "concat", ref _mc2173[223], Call(pipe_34, V.Undef, Arr(Arr(((V)(40D)), ((V)(15.02)), ((V)((-18D)))), Arr(((V)(34D)), ((V)(15.02)), ((V)((-6D)))), Arr(((V)(46D)), ((V)(15.02)), ((V)(8D))), Arr(((V)(52D)), ((V)(15.02)), ((V)(17D)))), ((V)(0.1)), ((V)("#3e4148")), Lit(ref _sh[377], _ln[377], ((V)(4D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
BT_2169 = Call(box_11, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(0D)), ((V)(80D)), ((V)(2D)), ((V)(10D)), CH_28, Call(M__40, V.Undef, Lit(ref _sh[379], _ln[379], ((V)(0.6)), ((V)(1D)))));
PushC(o_2165, ref _mc2173[224], BT_2169);
Call(on_2166, V.Undef, BT_2169, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(17.02)), ((V)(0D)), ((V)(74D)), ((V)(0.05)), ((V)(3.4)), ((V)("#0e0e10")), Lit(ref _sh[380], _ln[380], ((V)(0.6)), ((V)(1D))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(rep_45, V.Undef, ((V)(26D)), Fn((V _arrowThis2181, int _argc2174, V i_2180, V _a2177, V _a2178, V _a2179, V[] _rest2175) => {
double side_2182 = 0;
double x_2183 = 0;
double z_2184 = 0;
double r_2185 = 0;
side_2182 = (NumTruthy((ToNum(i_2180) % 2D)) ? 1D : (-1D));
x_2183 = (((-48D) + ((ToNum(i_2180) * 37D) % 96D)) + (ToNum(Call(R_2167, V.Undef)) * 2D));
z_2184 = (side_2182 * (8.4 + (ToNum(Call(R_2167, V.Undef)) * 7.4)));
r_2185 = (1.5 + (ToNum(Call(R_2167, V.Undef)) * 1.1));
Call(on_2166, V.Undef, SB_2168, Arr(Call(ball_13, V.Undef, ((V)(x_2183)), ((V)((15D + (r_2185 * 0.55)))), ((V)(z_2184)), ((V)(r_2185)), GetIdx(Arr(((V)("#f4f1ea")), ((V)("#dcd8cf")), ((V)("#b9b4aa")), ((V)("#e8e4dc"))), (ToNum(i_2180) % 4D)), Lit(ref _sh[381], _ln[381], ((V)(0.55)), ((V)(4D)), ((V)(10D)), ((V)("cer"))))));
return default;
}, 1, "", true));
FP_2170 = Call(slab_14, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(((D_2150 / 2D) - 1.3))), ((V)((W_2149 - 4D))), ((V)(36D)), ((V)(0.6)), GL_2148, Lit(ref _sh[382], _ln[382], ((V)(0.3)), ((V)(0.16)), ((V)(1D))));
BP_2171 = Call(slab_14, V.Undef, ((V)(0D)), ((V)(15D)), ((V)((((-D_2150) / 2D) + 1.3))), ((V)((W_2149 - 4D))), ((V)(36D)), ((V)(0.6)), ((V)("#14161a")), Lit(ref _sh[383], _ln[383], ((V)(0.3)), ((V)(0.92)), ((V)(1D))));
InvokeC(o_2165, "push", ref _mc2173[225], FP_2170, BP_2171);
SP_2172 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc2173[226], Fn((V _arrowThis2193, int _argc2186, V sg_2192, V _a2189, V _a2190, V _a2191, V[] _rest2187) => {
return Call(box_11, V.Undef, ((V)((ToNum(sg_2192) * ((W_2149 / 2D) - 2.3)))), ((V)(15D)), ((V)(0D)), ((V)(0.6)), ((V)(36D)), ((V)((D_2150 - 3.2))), GL_2148, Lit(ref _sh[384], _ln[384], ((V)(0.2)), ((V)(0.16)), ((V)(1D))));
}, 1, "", true));
InvokeC(SP_2172, "forEach", ref _mc2173[228], Fn((V _arrowThis2201, int _argc2194, V s_2200, V _a2197, V _a2198, V _a2199, V[] _rest2195) => {
MC[] _mc2202 = _mc;
return PushC(o_2165, ref _mc2202[227], s_2200);
}, 1, "", true));
Call(on_2166, V.Undef, FP_2170, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(50.6)), ((V)(((D_2150 / 2D) - 1.3))), ((V)((W_2149 - 3.4))), ((V)(0.8)), ((V)(0.9)), CH_28, Call(M__40, V.Undef, Lit(ref _sh[385], _ln[385], ((V)(0.2)))))));
InvokeC(SP_2172, "forEach", ref _mc2173[229], Fn((V _arrowThis2211, int _argc2203, V s_2209, V i_2210, V _a2207, V _a2208, V[] _rest2204) => {
return Call(on_2166, V.Undef, s_2209, Arr(Call(box_11, V.Undef, ((V)(((Truthy(i_2210) ? 1D : (-1D)) * ((W_2149 / 2D) - 2.3)))), ((V)(50.6)), ((V)(0D)), ((V)(0.9)), ((V)(0.8)), ((V)((D_2150 - 3.2))), CH_28, Call(M__40, V.Undef, Lit(ref _sh[386], _ln[386], ((V)(0.2)))))));
}, 2, "", true));
return o_2165;
return default;
}, 0, "build", true), Fn((V _arrowThis2219, int _argc2212, V c_2218, V _a2215, V _a2216, V _a2217, V[] _rest2213) => {
MC[] _mc2233 = _mc;
IC[] _ic2224 = _ic;
V k_2220 = default;
V @out_2221 = default;
V L_2222 = default;
V r_2223 = default;
k_2220 = GetC(c_2218, "k", ref _ic2224[74]);
@out_2221 = Lit(ref _sh[387], _ln[387], Add(Call(RG_50, V.Undef, ((V)("q23eu")), ((V)("#ffb45a")), ((V)("#ff8a2a")), ((V)(0.6))), Call(RG_50, V.Undef, ((V)("q23ev")), ((V)("#ffd9a0")), ((V)("#ffffff")), ((V)(0.7)))), ((V)("")), Call(fxEll_35, V.Undef, c_2218, ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(52D)), ((V)("url(#q23eu)")), Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.55")), ((V)(4D)))));
if (LtN(Call(face_59, V.Undef, c_2218, ((V)(0D)), ((V)(1D))), (-0.25))) {
return @out_2221;
}
L_2222 = Call(rep_45, V.Undef, ((V)(6D)), Fn((V _arrowThis2232, int _argc2225, V i_2231, V _a2228, V _a2229, V _a2230, V[] _rest2226) => {
return Arr(((V)(((-30D) + (ToNum(i_2231) * 12D)))), ((V)(17D)), ((V)(0D)), ((V)((0.5 + ((ToNum(i_2231) % 2D) * 0.08)))));
}, 1, "", true));
OpSetC(@out_2221, "front", 0, GetC(InvokeC(GetC(RD_8, "H", ref _ic2224[75]), "fire", ref _mc2233[230], c_2218, L_2222), "over", ref _ic2224[76]), ref _ic2224[77]);
Call(rep_45, V.Undef, ((V)(7D)), Fn((V _arrowThis2241, int _argc2234, V i_2240, V _a2237, V _a2238, V _a2239, V[] _rest2235) => {
MC[] _mc2245 = _mc;
IC[] _ic2246 = _ic;
V a_2242 = default;
double b_2243 = 0;
double d_2244 = 0;
a_2242 = InvokeC(c_2218, "p", ref _mc2245[231], ((V)(((-33D) + (ToNum(i_2240) * 11D)))), ((V)(22D)), ((V)(0D)));
b_2243 = H1266(((-ToNum(i_2240)) * 0.7));
d_2244 = H1266((3.6 + ((ToNum(i_2240) % 3D) * 0.5)));
OpSetC(@out_2221, "front", 0, ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(a_2242, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(a_2242, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * ToNum(k_2220)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2220)))))).S("\" fill=\"url(#q23ev)\" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_2242, 1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(a_2242, 1)) - (24D * ToNum(k_2220))))))).End())), ((V)(d_2244)), ((V)(b_2243)))).V(Call(an_37, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_2220)))))).S(";").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(k_2220)))))).End())), ((V)(d_2244)), ((V)(b_2243)))).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), ((V)(d_2244)), ((V)(b_2243)))).S("</ellipse>").End())), ref _ic2246[78]);
return default;
}, 1, "", true));
if (GtN(Call(face_59, V.Undef, c_2218, ((V)(0D)), ((V)(1D))), 0.15)) {
OpSetC(@out_2221, "front", 0, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_36, V.Undef, GetC(c_2218, "p", ref _ic2224[79]), Arr(((V)((((-W_2149) / 2D) + 2D))), ((V)(51D)), ((V)(((D_2150 / 2D) - 0.9)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\"><path d=\"M10 0L2 36M16 0L8 36M70 0L62 36\" stroke=\"#ffffff\" stroke-width=\"0.8\" opacity=\"0.28\"/><path d=\"M13 0L5 36\" stroke=\"#ffffff\" stroke-width=\"2.4\" opacity=\"0.1\"/></g>").End())), ref _ic2224[80]);
}
r_2223 = InvokeC(c_2218, "p", ref _mc2233[232], ((V)(0D)), ((V)(15.1)), ((V)(10D)));
OpSetC(@out_2221, "front", 0, ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(r_2223, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(r_2223, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((40D * ToNum(k_2220)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((4D * ToNum(k_2220)))))).S("\" fill=\"#ffb45a\" opacity=\"0.18\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.1;0.24;0.14;0.22;0.1")), ((V)(1.9)))).S("</ellipse>").End())), ref _ic2224[81]);
return @out_2221;
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic73[82]);
SetC(RD_8, "SET23", Lit(ref _sh[399], _ln[399], Lit(ref _sh[389], _ln[389], ((V)("cube23")), ((V)("A cheap white particleboard 3-cube tower. The laminate is peeling off one shelf edge and the feet are swollen. A grey canvas bin with a sock flopping out, a row of books with one leaning over, board games, a coin jar, and a pen mug and rubber duck on top."))), Lit(ref _sh[390], _ln[390], ((V)("pipe23")), ((V)("Edison bulb")), ((V)("Five thick pine planks on black iron pipes with flanges at every board. Blanket rolls and a crate of records at the bottom, books with an iron bookend, a pothos whose vines trail and sway over the front, a red alarm clock ticking, a glowing Edison bulb on its cord and an old camera on top."))), Lit(ref _sh[391], _ln[391], ((V)("arch23")), ((V)("Reading nook")), ((V)("Painted built-in bookcases with three true arches. The side bays are full of books on oak shelves with LED strips. The middle is a window seat with a blue cushion, pillows, a throw, an open book whose pages turn, a brass sconce and a little floating shelf with trailing ivy."))), Lit(ref _sh[392], _ln[392], ((V)("lib23")), ((V)("Rolling ladder")), ((V)("A floor-to-ceiling walnut library: raised-panel cupboards below, three bays of books and curios above, brass picture lights washing the shelves, and a rolling ladder that slowly glides along its brass rail."))), Lit(ref _sh[393], _ln[393], ((V)("arc23")), ((V)("Robot picker")), ((V)("A graphite grid of softly lit niches holding archive boxes, books, specimen jars, vases and sculptures. A robot gantry glides along its rails and the picker rises and falls carrying a box, while status lights blink on the base."))), Lit(ref _sh[394], _ln[394], ((V)("faux23")), ((V)("Space heater")), ((V)("A drafty fake fireplace with a printed brick panel peeling at one corner. Inside the empty firebox a little space heater glows orange, its cord trailing across the hearth. A plastic clock ticks on the mantel, a candle stub flickers sideways and a sock dries on a pin, swinging in the draft."))), Lit(ref _sh[395], _ln[395], ((V)("stove23")), ((V)("Flames + steam")), ((V)("A cast-iron electric stove on cabriole legs over a slate hearth pad, with cast relief side panels and a glass door showing flickering flames over glowing logs. A flue pipe rises behind, a red kettle steams on top, and a basket of birch logs and the remote sit on the pad."))), Lit(ref _sh[396], _ln[396], ((V)("mantel23")), ((V)("Gas fire")), ((V)("A classic white mantel with fluted pilasters, a frieze with a plaque and rosettes and a dentil crown over a black slate surround with brass trim. Ceramic gas logs burn on a grate with blue-based flames behind a brass mesh screen; brass candlesticks flicker either side of a leaning mirror."))), Lit(ref _sh[397], _ln[397], ((V)("susp23")), ((V)("Wood fire")), ((V)("A black steel egg that hangs on its flue over a round slate plate. Real logs burn in its round opening, sparks drift up and the plate glows. A steel holder of split logs stands beside it."))), Lit(ref _sh[398], _ln[398], ((V)("etha23")), ((V)("Floating flames")), ((V)("A black stone slab that seems to float on a warm under-glow, with glass on three sides. A long steel burner sends up a row of flames and softly glowing water-vapour mist between white river stones.")))), ref _ic73[83]);
edit22_72 = GetC(RD_8, "edit", ref _ic73[84]);
SetC(RD_8, "edit", Fn((V _arrowThis2254, int _argc2247, V rows_2253, V _a2250, V _a2251, V _a2252, V[] _rest2248) => {
MC[] _mc2264 = _mc;
return InvokeC(Call(edit22_72, V.Undef, rows_2253), "map", ref _mc2264[233], Fn((V _arrowThis2262, int _argc2255, V r_2261, V _a2258, V _a2259, V _a2260, V[] _rest2256) => {
IC[] _ic2263 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET23", ref _ic2263[87]), GetC(r_2261, "id", ref _ic2263[88]))) ? Object_assign(NewObj(0).V, r_2261, GetK(GetC(RD_8, "SET23", ref _ic2263[85]), GetC(r_2261, "id", ref _ic2263[86]))) : r_2261);
}, 1, "", true));
}, 1, "", true), ref _ic73[89]);
SetC(RD_8, "H23", Lit(ref _sh[400], _ln[400], bk_71, deco_69, face_59, fw_60, qd_61, fireIn_62, slide_63, sway_67, BC_68), ref _ic73[90]);
SetC(RD_8, "PLUS23", ((V)(1D)), ref _ic73[91]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
