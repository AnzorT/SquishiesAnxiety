// reno-plus25.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus25_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^#([0-9a-f]{6})$", "i");
RX1 = JsRegExp.Compile("^#[6-8]", "");
_ic = NewIC(1183);
_mc = NewMC(698);
_sh = new Shape[476];
_ln = new string[][] {
new string[] { "n", "u", "v", "o", "P", "at" },
new string[] { "svg", "bb", "defs" },
new string[] { "build" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit", "op" },
new string[] { "op" },
new string[] { "ph" },
new string[] { "ph" },
new string[] { "stag", "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit" },
new string[] { "emit", "op" },
new string[] { "float" },
new string[] { "build" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh" },
new string[] { "sh", "stag" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "k", "n", "shine", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "noOut" },
new string[] { "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "k", "n", "shine", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "build" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "emit" },
new string[] { "op" },
new string[] { "emit" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "sh", "ph" },
new string[] { "sh", "stag", "m" },
new string[] { "b", "f" },
new string[] { "back", "front", "bb" },
new string[] { "S", "L" },
new string[] { "S", "L" },
new string[] { "n", "float" },
new string[] { "build" },
new string[] { "defs", "under", "back", "front", "bb" },
new string[] { "build" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh", "stag", "m" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "sh", "ph" },
new string[] { "sh", "ph" },
new string[] { "sh", "ph" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh", "stag", "m" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh", "stag", "m" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh", "stag", "m" },
new string[] { "sh", "stag", "m", "off" },
new string[] { "op" },
new string[] { "shine" },
new string[] { "build" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh", "stag", "m" },
new string[] { "sh", "stag", "m", "off" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "build" },
new string[] { "min" },
new string[] { "min" },
new string[] { "min", "amin" },
new string[] { "S", "L" },
new string[] { "build" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh", "stag", "m" },
new string[] { "sh", "stag", "m", "off" },
new string[] { "boucle", "amin" },
new string[] { "op" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "q", "n" },
new string[] { "sh" },
new string[] { "S", "L", "r" },
new string[] { "seat", "back", "roll", "arm", "slab" },
new string[] { "op" },
new string[] { "q", "n" },
new string[] { "sh", "stag", "m" },
new string[] { "q", "n" },
new string[] { "sh" },
new string[] { "q", "n" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "q", "n" },
new string[] { "sh", "stag", "m" },
new string[] { "q", "n" },
new string[] { "sh" },
new string[] { "q", "n" },
new string[] { "sh" },
new string[] { "build" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "sh", "ph" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "shine" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "q", "n" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh", "stag", "m" },
new string[] { "sh", "stag", "m", "off" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "q", "n" },
new string[] { "sh" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "k", "n", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "yaw", "mat" },
new string[] { "r", "yaw", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "mat" },
new string[] { "k", "n", "mat" },
new string[] { "sx", "sy", "k", "n", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "shine", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "r" },
new string[] { "f", "b", "r", "l", "t" },
new string[] { "f", "b", "r", "l", "t" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "bev", "soft", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh", "stag", "m" },
new string[] { "r", "yaw", "mat" },
new string[] { "w", "d", "build" },
new string[] { "x", "z", "h" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "mat", "shine" },
new string[] { "n", "mat" },
new string[] { "n", "mat", "shine" },
new string[] { "n", "rz", "rg", "mat" },
new string[] { "n", "mat" },
new string[] { "sy", "sz", "k", "n", "soft", "shine", "mat" },
new string[] { "mat", "soft" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "k", "n", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "noOut" },
new string[] { "w", "d", "round", "act", "seats", "build" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "soft", "mat" },
new string[] { "op" },
new string[] { "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "soft", "mat" },
new string[] { "r", "mat" },
new string[] { "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "mat", "soft" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "k", "n", "mat", "shine" },
new string[] { "op" },
new string[] { "w", "d", "build" },
new string[] { "S", "L" },
new string[] { "r" },
new string[] { "r" },
new string[] { "x", "y", "Pt" },
new string[] { "r", "yaw", "mat" },
new string[] { "shine" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "r", "yaw", "mat" },
new string[] { "n", "mat" },
new string[] { "r", "yaw" },
new string[] { "op" },
new string[] { "emit" },
new string[] { "emit" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit", "op" },
new string[] { "sh", "ph" },
new string[] { "sh", "ph" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "S", "L" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "mat" },
new string[] { "op" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "r", "yaw" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "mat" },
new string[] { "front", "bb" },
new string[] { "rx", "ry", "cy" },
new string[] { "#efe6d4", "#1f6a4c", "#2f4870", "#a8592b", "#b9a6e0", "#d8a531" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "mat", "noOut" },
new string[] { "S", "L" },
new string[] { "S", "L" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "S", "L" },
new string[] { "shine" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "LIV-033", "LIV-111", "LIV-107", "LIV-108", "LIV-109", "LIV-062", "LIV-016", "LIV-002", "LIV-066", "LIV-013", "LIV-050", "LIV-054", "LIV-010", "LIV-030", "LIV-006", "LIV-026", "LIV-046", "LIV-082", "LIV-100", "LIV-088", "LIV-099", "LIV-068", "LIV-070", "LIV-086", "LIV-110", "LIV-090" },
new string[] { "fr2", "clip", "hatch", "wavy", "outline", "dots", "ringL", "caps", "sides", "padFx", "gyro", "bbS" }
};
Call(Named(boot_122 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic115 = _ic;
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
RD_8 = GetC(GV("window", ref _ic115[0]), "RenoDraw", ref _ic115[1]);
X_9 = GetC(GV("window", ref _ic115[2]), "House3D", ref _ic115[3]);
if (!(Truthy(((((((RD_8 is var _t116 && !Truthy(_t116) ? _t116 : GetC(RD_8, "PLUS24", ref _ic115[4])) is var _t117 && !Truthy(_t117) ? _t117 : GetC(RD_8, "H24", ref _ic115[5])) is var _t118 && !Truthy(_t118) ? _t118 : GetC(RD_8, "H22", ref _ic115[6])) is var _t119 && !Truthy(_t119) ? _t119 : GetC(RD_8, "H16", ref _ic115[7])) is var _t120 && !Truthy(_t120) ? _t120 : X_9) is var _t121 && !Truthy(_t121) ? _t121 : GetC(X_9, "K", ref _ic115[8]))))) {
Call(GV("setTimeout", ref _ic115[9]), V.Undef, boot_122.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS25", ref _ic115[10]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic115[11]);
{ V _t123 = K_10;
if (_t123.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t123));
{ V _t124 = Get(_t123, "solid");
solid_11 = _t124; }
{ V _t125 = Get(_t123, "ball");
ball_12 = _t125; }
{ V _t126 = Get(_t123, "box");
box_13 = _t126; }
{ V _t127 = Get(_t123, "cyl");
cyl_14 = _t127; }
{ V _t128 = Get(_t123, "cush");
cush_15 = _t128; }
{ V _t129 = Get(_t123, "arcW");
arcW_16 = _t129; }
{ V _t130 = Get(_t123, "pillowZ");
pillowZ_17 = _t130; }
{ V _t131 = Get(_t123, "shade");
shade_18 = _t131; }
{ V _t132 = Get(_t123, "mix");
mix_19 = _t132; }
{ V _t133 = Get(_t123, "f1");
f1_20 = _t133; } }
N_21 = GetC(RD_8, "N", ref _ic115[12]);
PI_22 = System.Math.PI;
GOLD_23 = ((V)("#e2b14a"));
{ V _t134 = GetC(RD_8, "H24", ref _ic115[13]);
if (_t134.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t134));
{ V _t135 = Get(_t134, "dec");
dec_24 = _t135; }
{ V _t136 = Get(_t134, "spot");
spot_25 = _t136; }
{ V _t137 = Get(_t134, "at");
at_26 = _t137; } }
{ V _t138 = GetC(RD_8, "H22", ref _ic115[14]);
if (_t138.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t138));
{ V _t139 = Get(_t138, "glue");
glue_27 = _t139; }
{ V _t140 = Get(_t138, "R0");
R0_28 = _t140; } }
{ V _t141 = GetC(RD_8, "H16", ref _ic115[15]);
if (_t141.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t141));
{ V _t142 = Get(_t141, "rep");
rep_29 = _t142; } }
add_30 = FnTup((V _arrowThis151, int _argc143, V a_149, V b_150, V _a147, V _a148, V[] _rest144) => {
return new Tup(Add(GetI(a_149, 0), GetI(b_150, 0)), Add(GetI(a_149, 1), GetI(b_150, 1)), Add(GetI(a_149, 2), GetI(b_150, 2)));
}, 2, "", true);
sub_31 = FnTup((V _arrowThis160, int _argc152, V a_158, V b_159, V _a156, V _a157, V[] _rest153) => {
return new Tup(((V)((ToNum(GetI(a_158, 0)) - ToNum(GetI(b_159, 0))))), ((V)((ToNum(GetI(a_158, 1)) - ToNum(GetI(b_159, 1))))), ((V)((ToNum(GetI(a_158, 2)) - ToNum(GetI(b_159, 2))))));
}, 2, "", true);
mul_32 = FnTup((V _arrowThis169, int _argc161, V a_167, V k_168, V _a165, V _a166, V[] _rest162) => {
return new Tup(((V)((ToNum(GetI(a_167, 0)) * ToNum(k_168)))), ((V)((ToNum(GetI(a_167, 1)) * ToNum(k_168)))), ((V)((ToNum(GetI(a_167, 2)) * ToNum(k_168)))));
}, 2, "", true);
dt_33 = Fn((V _arrowThis178, int _argc170, V a_176, V b_177, V _a174, V _a175, V[] _rest171) => {
return ((V)((((ToNum(GetI(a_176, 0)) * ToNum(GetI(b_177, 0))) + (ToNum(GetI(a_176, 1)) * ToNum(GetI(b_177, 1)))) + (ToNum(GetI(a_176, 2)) * ToNum(GetI(b_177, 2))))));
}, 2, "", true);
cr_34 = FnTup((V _arrowThis187, int _argc179, V a_185, V b_186, V _a183, V _a184, V[] _rest180) => {
return new Tup(((V)(((ToNum(GetI(a_185, 1)) * ToNum(GetI(b_186, 2))) - (ToNum(GetI(a_185, 2)) * ToNum(GetI(b_186, 1)))))), ((V)(((ToNum(GetI(a_185, 2)) * ToNum(GetI(b_186, 0))) - (ToNum(GetI(a_185, 0)) * ToNum(GetI(b_186, 2)))))), ((V)(((ToNum(GetI(a_185, 0)) * ToNum(GetI(b_186, 1))) - (ToNum(GetI(a_185, 1)) * ToNum(GetI(b_186, 0)))))));
}, 2, "", true);
nz_35 = FnTup((V _arrowThis195, int _argc188, V a_194, V _a191, V _a192, V _a193, V[] _rest189) => {
V L_196 = default;
L_196 = (((V)(Hypot(ToNum(GetI(a_194, 0)), ToNum(GetI(a_194, 1)), ToNum(GetI(a_194, 2))))) is var _t197 && Truthy(_t197) ? _t197 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(a_194, 0)) / ToNum(L_196)))), ((V)((ToNum(GetI(a_194, 1)) / ToNum(L_196)))), ((V)((ToNum(GetI(a_194, 2)) / ToNum(L_196)))));
return default;
}, 1, "", true);
X3_36 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)));
Y3_37 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
bbS_38 = Fn((V _arrowThis205, int _argc198, V S_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc218 = _mc;
IC[] _ic217 = _ic;
V L_206 = default;
L_206 = Arr(((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))));
InvokeC(GetC(S_204, "pts", ref _ic217[16]), "forEach", ref _mc218[0], Fn((V _arrowThis214, int _argc207, V p_213, V _a210, V _a211, V _a212, V[] _rest208) => {
{
double k_215 = 0;
k_215 = 0D;
while (true) {
if (!((k_215 < 3D))) break;
if (Lt(GetIdx(p_213, k_215), GetIdx(L_206, (2D * k_215)))) {
SetIdx(L_206, (2D * k_215), GetIdx(p_213, k_215));
}
if (Gt(GetIdx(p_213, k_215), GetIdx(L_206, ((2D * k_215) + 1D)))) {
SetIdx(L_206, ((2D * k_215) + 1D), GetIdx(p_213, k_215));
}
k_215++;
}
}
return default;
}, 1, "", true));
return L_206;
return default;
}, 1, "", true);
fr2_39 = Fn((V _arrowThis226, int _argc219, V F_225, V _a222, V _a223, V _a224, V[] _rest220) => {
MC[] _mc242 = _mc;
IC[] _ic231 = _ic;
V n_227 = default;
V u_228 = default;
V v_229 = default;
V o_230 = default;
n_227 = GetC(F_225, "n", ref _ic231[17]);
u_228 = ((System.Math.Abs(ToNum(GetI(n_227, 1))) > 0.9) ? X3_36 : Call(nz_35, V.Undef, Call(cr_34, V.Undef, Y3_37, n_227)));
v_229 = Call(nz_35, V.Undef, Call(cr_34, V.Undef, n_227, u_228));
o_230 = InvokeC(GetC(F_225, "q", ref _ic231[19]), "reduce", ref _mc242[1], FnTup((V _arrowThis240, int _argc232, V a_238, V p_239, V _a236, V _a237, V[] _rest233) => {
IC[] _ic241 = _ic;
return CallT(add_30, V.Undef, a_238, Call(mul_32, V.Undef, p_239, ((V)((1D / ToNum(GetLen(GetC(F_225, "q", ref _ic241[18]))))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[0], _ln[0], n_227, u_228, v_229, o_230, InvokeC(GetC(F_225, "q", ref _ic231[20]), "map", ref _mc242[2], FnTup((V _arrowThis250, int _argc243, V p_249, V _a246, V _a247, V _a248, V[] _rest244) => {
V d_251 = default;
d_251 = Call(sub_31, V.Undef, p_249, o_230);
return new Tup(Call(dt_33, V.Undef, d_251, u_228), Call(dt_33, V.Undef, d_251, v_229));
return default;
}, 1, "", true)), FnTup((V _arrowThis260, int _argc252, V a_258, V b_259, V _a256, V _a257, V[] _rest253) => {
return CallT(add_30, V.Undef, o_230, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_228, a_258), Call(mul_32, V.Undef, v_229, b_259)));
}, 2, "at", true));
return default;
}, 1, "", true);
area_40 = Fn((V _arrowThis268, int _argc261, V P_267, V _a264, V _a265, V _a266, V[] _rest262) => {
double s_269 = 0;
s_269 = 0D;
{
double i_270 = 0;
i_270 = 0D;
while (true) {
if (!(Lt(((V)(i_270)), GetLen(P_267)))) break;
V a_272 = default;
V b_273 = default;
a_272 = GetIdx(P_267, i_270);
b_273 = GetIdx(P_267, ((i_270 + 1D) % ToNum(GetLen(P_267))));
s_269 = (s_269 + ((ToNum(GetI(a_272, 0)) * ToNum(GetI(b_273, 1))) - (ToNum(GetI(b_273, 0)) * ToNum(GetI(a_272, 1)))));
i_270++;
}
}
return ((V)((s_269 / 2D)));
return default;
}, 1, "", true);
shrinkP_41 = Fn((V _arrowThis282, int _argc274, V P_280, V k_281, V _a278, V _a279, V[] _rest275) => {
MC[] _mc291 = _mc;
return InvokeC(P_280, "map", ref _mc291[3], FnTup((V _arrowThis290, int _argc283, V p_289, V _a286, V _a287, V _a288, V[] _rest284) => {
return new Tup(((V)((ToNum(GetI(p_289, 0)) * ToNum(k_281)))), ((V)((ToNum(GetI(p_289, 1)) * ToNum(k_281)))));
}, 1, "", true));
}, 2, "", true);
clip_42 = FnTup((V _arrowThis301, int _argc292, V P_298, V A_299, V B_300, V _a297, V[] _rest293) => {
double t0_302 = 0;
double t1_303 = 0;
Tup d_304 = default;
double sg_305 = 0;
t0_302 = 0D;
t1_303 = 1D;
d_304 = new Tup(((V)((ToNum(GetI(B_300, 0)) - ToNum(GetI(A_299, 0))))), ((V)((ToNum(GetI(B_300, 1)) - ToNum(GetI(A_299, 1))))));
sg_305 = (GtN(Call(area_40, V.Undef, P_298), 0D) ? 1D : (-1D));
{
double i_306 = 0;
i_306 = 0D;
while (true) {
if (!(Lt(((V)(i_306)), GetLen(P_298)))) break;
V p_308 = default;
V q_309 = default;
Tup e_310 = default;
Tup nn_311 = default;
double num_312 = 0;
double den_313 = 0;
double t_314 = 0;
p_308 = GetIdx(P_298, i_306);
q_309 = GetIdx(P_298, ((i_306 + 1D) % ToNum(GetLen(P_298))));
e_310 = new Tup(((V)((ToNum(GetI(q_309, 0)) - ToNum(GetI(p_308, 0))))), ((V)((ToNum(GetI(q_309, 1)) - ToNum(GetI(p_308, 1))))));
nn_311 = ((sg_305 > 0D) ? new Tup(((V)((-ToNum(e_310.Get(1))))), e_310.Get(0)) : new Tup(e_310.Get(1), ((V)((-ToNum(e_310.Get(0)))))));
num_312 = ((ToNum(nn_311.Get(0)) * (ToNum(GetI(A_299, 0)) - ToNum(GetI(p_308, 0)))) + (ToNum(nn_311.Get(1)) * (ToNum(GetI(A_299, 1)) - ToNum(GetI(p_308, 1)))));
den_313 = ((ToNum(nn_311.Get(0)) * ToNum(d_304.Get(0))) + (ToNum(nn_311.Get(1)) * ToNum(d_304.Get(1))));
if ((System.Math.Abs(den_313) < 1.0e-9)) {
if ((num_312 < 0D)) {
return Tup.Of(V.Null);
}
goto _cont307;
}
t_314 = ((-num_312) / den_313);
if ((den_313 > 0D)) {
t0_302 = Max(t0_302, t_314);
} else {
t1_303 = Min(t1_303, t_314);
}
if ((t0_302 >= t1_303)) {
return Tup.Of(V.Null);
}
_cont307: ;
i_306++;
}
}
return new Tup(Arr(Add(GetI(A_299, 0), ((V)((ToNum(d_304.Get(0)) * t0_302)))), Add(GetI(A_299, 1), ((V)((ToNum(d_304.Get(1)) * t0_302))))), Arr(Add(GetI(A_299, 0), ((V)((ToNum(d_304.Get(0)) * t1_303)))), Add(GetI(A_299, 1), ((V)((ToNum(d_304.Get(1)) * t1_303))))));
return default;
}, 3, "", true);
inP_43 = Fn((V _arrowThis323, int _argc315, V P_321, V x_322, V _a319, V _a320, V[] _rest316) => {
double sg_324 = 0;
sg_324 = (GtN(Call(area_40, V.Undef, P_321), 0D) ? 1D : (-1D));
{
double i_325 = 0;
i_325 = 0D;
while (true) {
if (!(Lt(((V)(i_325)), GetLen(P_321)))) break;
V p_327 = default;
V q_328 = default;
p_327 = GetIdx(P_321, i_325);
q_328 = GetIdx(P_321, ((i_325 + 1D) % ToNum(GetLen(P_321))));
if (((sg_324 * (((ToNum(GetI(q_328, 0)) - ToNum(GetI(p_327, 0))) * (ToNum(GetI(x_322, 1)) - ToNum(GetI(p_327, 1)))) - ((ToNum(GetI(q_328, 1)) - ToNum(GetI(p_327, 1))) * (ToNum(GetI(x_322, 0)) - ToNum(GetI(p_327, 0)))))) < 0D)) {
return (false ? V.True : V.False);
}
i_325++;
}
}
return (true ? V.True : V.False);
return default;
}, 2, "", true);
ext2_44 = Fn((V _arrowThis336, int _argc329, V P_335, V _a332, V _a333, V _a334, V[] _rest330) => {
MC[] _mc346 = _mc;
return InvokeC(P_335, "reduce", ref _mc346[4], Fn((V _arrowThis345, int _argc337, V m_343, V p_344, V _a341, V _a342, V[] _rest338) => {
return ((V)(Max(ToNum(m_343), Hypot(ToNum(GetI(p_344, 0)), ToNum(GetI(p_344, 1))))));
}, 2, "", true), ((V)(0D)));
}, 1, "", true);
hatch_45 = Fn((V _arrowThis359, int _argc347, V Ds_353, V F_354, V ang_355, V sp_356, V[] _rest348) => {
MC[] _mc381 = _mc;
IC[] _ic371 = _ic;
V G_360 = default;
V P_361 = default;
V R_362 = default;
Tup dir_363 = default;
Tup m_364 = default;
V m3_365 = default;
double off_366 = 0;
V L_367 = default;
double k_368 = 0;
double c_369 = 0;
V w_357 = default;
V o_358 = default;
w_357 = (_argc347 > 4 ? _rest348[0] : V.Undef);
o_358 = (_argc347 > 5 ? _rest348[1] : V.Undef);
o_358 = (o_358 is var _t370 && Truthy(_t370) ? _t370 : NewObj(0).V);
G_360 = Call(fr2_39, V.Undef, F_354);
P_361 = Call(shrinkP_41, V.Undef, GetC(G_360, "P", ref _ic371[21]), (GetC(o_358, "sh", ref _ic371[22]) is var _t372 && Truthy(_t372) ? _t372 : ((V)(0.96))));
R_362 = Add(Call(ext2_44, V.Undef, P_361), sp_356);
dir_363 = new Tup(((V)(FdLibm.Cos(ToNum(ang_355)))), ((V)(FdLibm.Sin(ToNum(ang_355)))));
m_364 = new Tup(((V)((-ToNum(dir_363.Get(1))))), dir_363.Get(0));
m3_365 = Call(add_30, V.Undef, Call(mul_32, V.Undef, GetC(G_360, "u", ref _ic371[23]), m_364.Get(0)), Call(mul_32, V.Undef, GetC(G_360, "v", ref _ic371[24]), m_364.Get(1)));
off_366 = (ToNum(Add(((V)((ToNum(Add(Call(dt_33, V.Undef, GetC(G_360, "o", ref _ic371[25]), m3_365), (GetC(o_358, "ph", ref _ic371[26]) is var _t373 && Truthy(_t373) ? _t373 : ((V)(0D))))) % ToNum(sp_356)))), sp_356)) % ToNum(sp_356));
L_367 = (Ds_353.IsArr ? Ds_353 : Arr(Ds_353));
k_368 = System.Math.Floor((ToNum(Add(Call(dt_33, V.Undef, GetC(G_360, "o", ref _ic371[27]), m3_365), (GetC(o_358, "ph", ref _ic371[28]) is var _t374 && Truthy(_t374) ? _t374 : ((V)(0D))))) / ToNum(sp_356)));
c_369 = 0D;
{
V s_375 = default;
s_375 = ((V)(((-ToNum(R_362)) - off_366)));
while (true) {
if (!(Le(s_375, R_362))) break;
V A_377 = default;
V B_378 = default;
V C_379 = default;
A_377 = Arr(((V)(((ToNum(m_364.Get(0)) * ToNum(s_375)) - (ToNum(dir_363.Get(0)) * ToNum(R_362))))), ((V)(((ToNum(m_364.Get(1)) * ToNum(s_375)) - (ToNum(dir_363.Get(1)) * ToNum(R_362))))));
B_378 = Arr(((V)(((ToNum(m_364.Get(0)) * ToNum(s_375)) + (ToNum(dir_363.Get(0)) * ToNum(R_362))))), ((V)(((ToNum(m_364.Get(1)) * ToNum(s_375)) + (ToNum(dir_363.Get(1)) * ToNum(R_362))))));
C_379 = Call(clip_42, V.Undef, P_361, A_377, B_378);
if (!(Truthy(C_379))) {
goto _cont376;
}
if (Lt(((V)(Hypot((ToNum(GetI(GetI(C_379, 1), 0)) - ToNum(GetI(GetI(C_379, 0), 0))), (ToNum(GetI(GetI(C_379, 1), 1)) - ToNum(GetI(GetI(C_379, 0), 1)))))), (GetC(o_358, "min", ref _ic371[29]) is var _t380 && Truthy(_t380) ? _t380 : ((V)(0.6))))) {
goto _cont376;
}
InvokeC(GetIdx(L_367, (ToNum(Add(((V)((k_368 % ToNum(GetLen(L_367))))), GetLen(L_367))) % ToNum(GetLen(L_367)))), "line", ref _mc381[5], Arr(InvokeSpread(G_360, "at", new ArrBuilder().Spread(GetI(C_379, 0)).V), InvokeSpread(G_360, "at", new ArrBuilder().Spread(GetI(C_379, 1)).V)), GetC(G_360, "n", ref _ic371[30]), w_357);
c_369++;
_cont376: ;
s_375 = Add(s_375, sp_356);
k_368++;
}
}
return ((V)(c_369));
return default;
}, 6, "", true);
wavy_46 = Fn((V _arrowThis394, int _argc382, V D_388, V F_389, V f_390, V m_391, V[] _rest383) => {
MC[] _mc413 = _mc;
IC[] _ic399 = _ic;
V G_395 = default;
V P_396 = default;
V run_397 = default;
V flush_398 = default;
V w_392 = default;
V taper_393 = default;
w_392 = (_argc382 > 4 ? _rest383[0] : V.Undef);
taper_393 = (_argc382 > 5 ? _rest383[1] : V.Undef);
G_395 = Call(fr2_39, V.Undef, F_389);
P_396 = Call(shrinkP_41, V.Undef, GetC(G_395, "P", ref _ic399[31]), ((V)(0.94)));
run_397 = Arr();
flush_398 = Fn((V _arrowThis406, int _argc400, V _a402, V _a403, V _a404, V _a405, V[] _rest401) => {
MC[] _mc408 = _mc;
IC[] _ic407 = _ic;
if (GtN(GetLen(run_397), 1D)) {
InvokeC(D_388, "line", ref _mc408[6], run_397, GetC(G_395, "n", ref _ic407[32]), w_392, taper_393);
}
run_397 = Arr();
return default;
}, 0, "", true);
{
double i_409 = 0;
i_409 = 0D;
while (true) {
if (!(Le(((V)(i_409)), m_391))) break;
V q_411 = default;
q_411 = Call(f_390, V.Undef, ((V)((i_409 / ToNum(m_391)))), G_395);
if (Truthy((q_411 is var _t412 && !Truthy(_t412) ? _t412 : Call(inP_43, V.Undef, P_396, q_411)))) {
PushC(run_397, ref _mc413[8], InvokeC(G_395, "at", ref _mc413[7], GetI(q_411, 0), GetI(q_411, 1)));
} else {
Call(flush_398, V.Undef);
}
i_409++;
}
}
Call(flush_398, V.Undef);
return default;
}, 6, "", true);
outline_47 = Fn((V _arrowThis424, int _argc414, V D_420, V F_421, V k_422, V w_423, V[] _rest415) => {
MC[] _mc437 = _mc;
IC[] _ic427 = _ic;
V G_425 = default;
V P_426 = default;
G_425 = Call(fr2_39, V.Undef, F_421);
P_426 = Call(shrinkP_41, V.Undef, GetC(G_425, "P", ref _ic427[33]), k_422);
InvokeC(D_420, "line", ref _mc437[12], InvokeC(InvokeC(P_426, "concat", ref _mc437[10], Arr(GetI(P_426, 0))), "map", ref _mc437[11], Fn((V _arrowThis435, int _argc428, V p_434, V _a431, V _a432, V _a433, V[] _rest429) => {
MC[] _mc436 = _mc;
return InvokeC(G_425, "at", ref _mc436[9], GetI(p_434, 0), GetI(p_434, 1));
}, 1, "", true)), GetC(G_425, "n", ref _ic427[34]), w_423);
return default;
}, 4, "", true);
dots_48 = Fn((V _arrowThis449, int _argc438, V D_444, V F_445, V sp_446, V r_447, V[] _rest439) => {
MC[] _mc464 = _mc;
IC[] _ic455 = _ic;
V G_450 = default;
V P_451 = default;
V R_452 = default;
double c_453 = 0;
V o_448 = default;
o_448 = (_argc438 > 4 ? _rest439[0] : V.Undef);
o_448 = (o_448 is var _t454 && Truthy(_t454) ? _t454 : NewObj(0).V);
G_450 = Call(fr2_39, V.Undef, F_445);
P_451 = Call(shrinkP_41, V.Undef, GetC(G_450, "P", ref _ic455[35]), (GetC(o_448, "sh", ref _ic455[36]) is var _t456 && Truthy(_t456) ? _t456 : ((V)(0.9))));
R_452 = Call(ext2_44, V.Undef, P_451);
c_453 = 0D;
{
V a_457 = default;
a_457 = ((V)((-ToNum(R_452))));
while (true) {
if (!(Le(a_457, R_452))) break;
{
double b_459 = 0;
b_459 = (-ToNum(R_452));
while (true) {
if (!(Le(((V)(b_459)), R_452))) break;
V q_461 = default;
q_461 = Arr(Add(Add(a_457, ((V)((Truthy((((V)((Round((ToNum(Add(((V)(b_459)), R_452)) / (ToNum(sp_446) * ToNum((GetC(o_448, "ry", ref _ic455[37]) is var _t462 && Truthy(_t462) ? _t462 : ((V)(1D))))))) % 2D))) is var _t463 && !Truthy(_t463) ? _t463 : GetC(o_448, "stag", ref _ic455[38]))) ? (ToNum(sp_446) / 2D) : 0D)))), (Truthy(GetC(o_448, "off", ref _ic455[40])) ? GetI(GetC(o_448, "off", ref _ic455[39]), 0) : ((V)(0D)))), Add(((V)(b_459)), (Truthy(GetC(o_448, "off", ref _ic455[42])) ? GetI(GetC(o_448, "off", ref _ic455[41]), 1) : ((V)(0D)))));
if (!(Truthy(Call(inP_43, V.Undef, P_451, q_461)))) {
goto _cont460;
}
Call(spot_25, V.Undef, D_444, InvokeC(G_450, "at", ref _mc464[13], GetI(q_461, 0), GetI(q_461, 1)), GetC(G_450, "n", ref _ic455[43]), r_447, r_447, ((V)(0D)), (GetC(o_448, "m", ref _ic455[44]) is var _t465 && Truthy(_t465) ? _t465 : ((V)(6D))));
c_453++;
_cont460: ;
b_459 = (b_459 + (ToNum(sp_446) * ToNum((GetC(o_448, "ry", ref _ic455[45]) is var _t466 && Truthy(_t466) ? _t466 : ((V)(1D))))));
}
}
a_457 = Add(a_457, sp_446);
}
}
return ((V)(c_453));
return default;
}, 5, "", true);
ringL_49 = Fn((V _arrowThis479, int _argc467, V D_473, V S_474, V k_475, V nr_476, V[] _rest468) => {
MC[] _mc486 = _mc;
IC[] _ic485 = _ic;
double n_480 = 0;
V R_481 = default;
V c_482 = default;
V Nn_483 = default;
V P_484 = default;
V w_477 = default;
V up_478 = default;
w_477 = (_argc467 > 4 ? _rest468[0] : V.Undef);
up_478 = (_argc467 > 5 ? _rest468[1] : V.Undef);
n_480 = (ToNum(GetLen(GetC(S_474, "pts", ref _ic485[46]))) / ToNum(nr_476));
R_481 = InvokeC(GetC(S_474, "pts", ref _ic485[47]), "slice", ref _mc486[14], ((V)((ToNum(k_475) * n_480))), ((V)((ToNum(Add(k_475, ((V)(1D)))) * n_480))));
if (LtN(GetLen(R_481), 3D)) {
return default;
}
c_482 = InvokeC(R_481, "reduce", ref _mc486[15], FnTup((V _arrowThis495, int _argc487, V a_493, V p_494, V _a491, V _a492, V[] _rest488) => {
return CallT(add_30, V.Undef, a_493, Call(mul_32, V.Undef, p_494, ((V)((1D / ToNum(GetLen(R_481)))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
Nn_483 = InvokeC(R_481, "map", ref _mc486[16], FnTup((V _arrowThis503, int _argc496, V p_502, V _a499, V _a500, V _a501, V[] _rest497) => {
return CallT(nz_35, V.Undef, Call(add_30, V.Undef, Call(sub_31, V.Undef, p_502, c_482), Call(mul_32, V.Undef, Y3_37, (up_478.IsNullish ? ((V)(0.4)) : up_478))));
}, 1, "", true));
P_484 = InvokeC(R_481, "map", ref _mc486[17], FnTup((V _arrowThis512, int _argc504, V p_510, V i_511, V _a508, V _a509, V[] _rest505) => {
return CallT(add_30, V.Undef, p_510, Call(mul_32, V.Undef, GetK(Nn_483, i_511), ((V)(0.12))));
}, 2, "", true));
InvokeC(D_473, "line", ref _mc486[20], InvokeC(P_484, "concat", ref _mc486[18], Arr(GetI(P_484, 0))), InvokeC(Nn_483, "concat", ref _mc486[19], Arr(GetI(Nn_483, 0))), w_477);
return default;
}, 6, "", true);
caps_50 = Fn((V _arrowThis521, int _argc513, V S_519, V c_520, V _a517, V _a518, V[] _rest514) => {
MC[] _mc532 = _mc;
IC[] _ic531 = _ic;
return InvokeC(GetC(S_519, "faces", ref _ic531[49]), "filter", ref _mc532[21], Fn((V _arrowThis529, int _argc522, V F_528, V _a525, V _a526, V _a527, V[] _rest523) => {
IC[] _ic530 = _ic;
return (SEq(GetC(F_528, "cap", ref _ic530[48]), c_520) ? V.True : V.False);
}, 1, "", true));
}, 2, "", true);
sides_51 = Fn((V _arrowThis541, int _argc533, V S_539, V minV_540, V _a537, V _a538, V[] _rest534) => {
MC[] _mc553 = _mc;
IC[] _ic552 = _ic;
return InvokeC(GetC(S_539, "faces", ref _ic552[55]), "filter", ref _mc553[22], Fn((V _arrowThis549, int _argc542, V F_548, V _a545, V _a546, V _a547, V[] _rest543) => {
IC[] _ic550 = _ic;
return (((!(Truthy(GetC(F_548, "cap", ref _ic550[50]))) && SEqN(GetLen(GetC(F_548, "q", ref _ic550[51])), 4D)) && Ge(InvokeSpread(GV("Math", ref _ic550[54]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_548, "q", ref _ic550[52]), 3), GetI(GetC(F_548, "q", ref _ic550[53]), 0))).V), (minV_540 is var _t551 && Truthy(_t551) ? _t551 : ((V)(0D))))) ? V.True : V.False);
}, 1, "", true));
}, 2, "", true);
isFab_52 = Fn((V _arrowThis562, int _argc554, V S_560, V P_561, V _a558, V _a559, V[] _rest555) => {
IC[] _ic563 = _ic;
return (((SEq(GetC(S_560, "col", ref _ic563[56]), GetC(P_561, "a", ref _ic563[57])) || SEq(GetC(S_560, "col", ref _ic563[58]), GetC(P_561, "aL", ref _ic563[59]))) || SEq(GetC(S_560, "col", ref _ic563[60]), GetC(P_561, "aD", ref _ic563[61]))) ? V.True : V.False);
}, 2, "", true);
padFx_53 = Fn((V _arrowThis576, int _argc564, V c_570, V a_571, V b_572, V lift_573, V[] _rest565) => {
MC[] _mc635 = _mc;
IC[] _ic590 = _ic;
V p_577 = default;
double m_578 = 0;
V E_579 = default;
V path_580 = default;
V O_581 = default;
V PD_582 = default;
V IN_583 = default;
Tup q0_584 = default;
Tup q1_585 = default;
V dy_586 = default;
JsStrBuf s_587 = null;
V xs_588 = default;
V ys_589 = default;
V id_574 = default;
V col_575 = default;
id_574 = (_argc564 > 4 ? _rest565[0] : V.Undef);
col_575 = (_argc564 > 5 ? _rest565[1] : V.Undef);
p_577 = GetC(c_570, "p", ref _ic590[62]);
m_578 = 40D;
E_579 = Fn((V _arrowThis599, int _argc591, V s_597, V y_598, V _a595, V _a596, V[] _rest592) => {
return Call(rep_29, V.Undef, ((V)(m_578)), Fn((V _arrowThis607, int _argc600, V i_606, V _a603, V _a604, V _a605, V[] _rest601) => {
double t_608 = 0;
t_608 = (((ToNum(i_606) / m_578) * 2D) * PI_22);
return Call(p_577, V.Undef, ((V)(((FdLibm.Cos(t_608) * ToNum(a_571)) * ToNum(s_597)))), y_598, ((V)(((FdLibm.Sin(t_608) * ToNum(b_572)) * ToNum(s_597)))));
return default;
}, 1, "", true));
}, 2, "", true);
path_580 = Fn((V _arrowThis616, int _argc609, V Q_615, V _a612, V _a613, V _a614, V[] _rest610) => {
MC[] _mc625 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_615, "map", ref _mc625[23], Fn((V _arrowThis624, int _argc617, V q_623, V _a620, V _a621, V _a622, V[] _rest618) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(q_623, 0))).S(" ").V(Call(f1_20, V.Undef, GetI(q_623, 1))).End()));
}, 1, "", true)), "join", ref _mc625[24], ((V)("L")))).S("Z").End()));
}, 1, "", true);
O_581 = Call(E_579, V.Undef, ((V)(1.18)), ((V)(0D)));
PD_582 = Call(E_579, V.Undef, ((V)(1D)), ((V)(0D)));
IN_583 = Call(E_579, V.Undef, ((V)(0.8)), ((V)(0.4)));
q0_584 = CallT(p_577, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
q1_585 = CallT(p_577, V.Undef, ((V)(0D)), lift_573, ((V)(0D)));
dy_586 = Call(f1_20, V.Undef, ((V)((ToNum(q1_585.Get(1)) - ToNum(q0_584.Get(1))))));
s_587 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(path_580, V.Undef, O_581)).S("\" fill=\"url(#").V(id_574).S("gl)\" opacity=\"0.6\"><animate attributeName=\"opacity\" values=\"0.35;0.75;0.35\" dur=\"3.2s\" repeatCount=\"indefinite\"/></path>").S("<path d=\"").V(Call(path_580, V.Undef, PD_582)).S("\" fill=\"url(#").V(id_574).S("pd)\" stroke=\"#0d0f14\" stroke-width=\"0.8\"/><path d=\"").V(Call(path_580, V.Undef, IN_583)).S("\" fill=\"none\" stroke=\"").V(col_575).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_570, "k", ref _ic590[63])) * 0.9))))).S("\" opacity=\"0.9\"/>").S("<path d=\"").V(Call(path_580, V.Undef, Call(E_579, V.Undef, ((V)(0.62)), ((V)(0.4))))).S("\" fill=\"none\" stroke=\"").V(col_575).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_570, "k", ref _ic590[64])) * 0.35))))).S("\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_570, "k", ref _ic590[65])) * 2D))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_570, "k", ref _ic590[66])) * 3D))))).S("\" opacity=\"0.7\"><animate attributeName=\"stroke-dashoffset\" values=\"0;").V(Call(f1_20, V.Undef, ((V)(((-ToNum(GetC(c_570, "k", ref _ic590[67]))) * 25D))))).S("\" dur=\"2.4s\" repeatCount=\"indefinite\"/></path>").End());
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _mc635[25], Fn((V _arrowThis633, int _argc626, V i_632, V _a629, V _a630, V _a631, V[] _rest627) => {
IC[] _ic634 = _ic;
s_587.S("<path d=\"").V(Call(path_580, V.Undef, Call(E_579, V.Undef, ((V)((0.7 - (ToNum(i_632) * 0.12)))), ((V)(0.6))))).S("\" fill=\"none\" stroke=\"").V(col_575).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_570, "k", ref _ic634[68])) * 0.5))))).S("\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.7;0\" dur=\"2.6s\" begin=\"").N(((-ToNum(i_632)) * 1.3)).S("s\" repeatCount=\"indefinite\"/><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 ").V(dy_586).S("\" dur=\"2.6s\" begin=\"").N(((-ToNum(i_632)) * 1.3)).S("s\" repeatCount=\"indefinite\"/></path>");
return default;
}, 1, "", true));
xs_588 = InvokeC(O_581, "map", ref _mc635[26], Fn((V _arrowThis643, int _argc636, V q_642, V _a639, V _a640, V _a641, V[] _rest637) => {
return GetI(q_642, 0);
}, 1, "", true));
ys_589 = InvokeC(O_581, "map", ref _mc635[27], Fn((V _arrowThis651, int _argc644, V q_650, V _a647, V _a648, V _a649, V[] _rest645) => {
return GetI(q_650, 1);
}, 1, "", true));
return Lit(ref _sh[1], _ln[1], ((V)(s_587.Str)), Arr(((V)((ToNum(InvokeSpread(GV("Math", ref _ic590[69]), "min", new ArrBuilder().Spread(xs_588).V)) - 2D))), ((V)((ToNum(InvokeSpread(GV("Math", ref _ic590[70]), "min", new ArrBuilder().Spread(ys_589).V)) - 2D))), Add(InvokeSpread(GV("Math", ref _ic590[71]), "max", new ArrBuilder().Spread(xs_588).V), ((V)(2D))), Add(InvokeSpread(GV("Math", ref _ic590[72]), "max", new ArrBuilder().Spread(ys_589).V), ((V)(2D)))), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_574).S("gl\"><stop offset=\"0.55\" stop-color=\"").V(col_575).S("\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"").V(col_575).S("\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"").V(id_574).S("pd\" cx=\"42%\" cy=\"38%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#3a3f4a\"/><stop offset=\"0.6\" stop-color=\"#1b1e25\"/><stop offset=\"1\" stop-color=\"#0b0c10\"/></radialGradient>").End())));
return default;
}, 6, "", true);
splitL_54 = Fn((V _arrowThis659, int _argc652, V B_658, V _a655, V _a656, V _a657, V[] _rest653) => {
MC[] _mc711 = _mc;
IC[] _ic661 = _ic;
V L0_660 = default;
L0_660 = (Truthy((GetC(B_658, "layers", ref _ic661[74]) is var _t662 && !Truthy(_t662) ? _t662 : (SEqN(GetLen(GetC(B_658, "layers", ref _ic661[75])), 1D) ? V.True : V.False))) ? GetI(GetC(B_658, "layers", ref _ic661[73]), 0) : V.Null);
return (Truthy(L0_660) ? InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc711[30], Fn((V _arrowThis670, int _argc663, V k_669, V _a666, V _a667, V _a668, V[] _rest664) => {
return Object_assign(NewObj(0).V, L0_660, Lit(ref _sh[2], _ln[2], Fn((V _arrowThis678, int _argc671, V P_677, V _a674, V _a675, V _a676, V[] _rest672) => {
MC[] _mc682 = _mc;
V all_679 = default;
V isS_680 = default;
V inS_681 = default;
all_679 = InvokeC(L0_660, "build", ref _mc682[28], P_677);
isS_680 = Fn((V _arrowThis690, int _argc683, V Q_689, V _a686, V _a687, V _a688, V[] _rest684) => {
IC[] _ic691 = _ic;
return ((SEq(GetC(Q_689, "col", ref _ic691[76]), GetC(P_677, "a", ref _ic691[77])) && ((ToNum(CallT(bbS_38, V.Undef, Q_689).Get(1)) - ToNum(CallT(bbS_38, V.Undef, Q_689).Get(0))) > 34D)) ? V.True : V.False);
}, 1, "", true);
inS_681 = Fn((V _arrowThis699, int _argc692, V Q_698, V _a695, V _a696, V _a697, V[] _rest693) => {
IC[] _ic700 = _ic;
return (Call(isS_680, V.Undef, Q_698) is var _t702 && Truthy(_t702) ? _t702 : (GetC(Q_698, "par", ref _ic700[78]) is var _t701 && !Truthy(_t701) ? _t701 : Call(isS_680, V.Undef, GetC(Q_698, "par", ref _ic700[79]))));
}, 1, "", true);
return InvokeC(all_679, "filter", ref _mc682[29], Fn((V _arrowThis710, int _argc703, V Q_709, V _a706, V _a707, V _a708, V[] _rest704) => {
return (Truthy(k_669) ? (!(Truthy(Call(inS_681, V.Undef, Q_709))) ? V.True : V.False) : Call(inS_681, V.Undef, Q_709));
}, 1, "", true));
return default;
}, 1, "build", true)));
}, 1, "", true)) : (GetC(B_658, "layers", ref _ic661[80]) is var _t712 && Truthy(_t712) ? _t712 : Arr()));
return default;
}, 1, "", true);
mergeBB_55 = Fn((V _arrowThis721, int _argc713, V A_719, V B_720, V _a717, V _a718, V[] _rest714) => {
return (!(Truthy(A_719)) ? B_720 : Arr(((V)(Min(ToNum(GetI(A_719, 0)), ToNum(GetI(B_720, 0))))), ((V)(Min(ToNum(GetI(A_719, 1)), ToNum(GetI(B_720, 1))))), ((V)(Max(ToNum(GetI(A_719, 2)), ToNum(GetI(B_720, 2))))), ((V)(Max(ToNum(GetI(A_719, 3)), ToNum(GetI(B_720, 3)))))));
}, 2, "", true);
knit_56 = Fn((V _arrowThis733, int _argc722, V o_728, V P_729, V on_730, V S_731, V[] _rest723) => {
MC[] _mc746 = _mc;
IC[] _ic736 = _ic;
V lt_734 = default;
V dk_735 = default;
V R_732 = default;
R_732 = (_argc722 > 4 ? _rest723[0] : V.Undef);
lt_734 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_731, "col", ref _ic736[81]), ((V)(1.1))), Lit(ref _sh[3], _ln[3], ((V)(0.42))));
dk_735 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_731, "col", ref _ic736[82]), ((V)(0.84))), Lit(ref _sh[4], _ln[4], ((V)(0.42))));
InvokeC(Call(sides_51, V.Undef, S_731, ((V)(2.5))), "forEach", ref _mc746[31], Fn((V _arrowThis744, int _argc737, V F_743, V _a740, V _a741, V _a742, V[] _rest738) => {
IC[] _ic745 = _ic;
if ((System.Math.Abs(ToNum(GetI(GetC(F_743, "n", ref _ic745[83]), 1))) < 0.6)) {
Call(hatch_45, V.Undef, Arr(lt_734, dk_735), F_743, ((V)((PI_22 / 2D))), ((V)(1.5)), ((V)(0.42)), Lit(ref _sh[5], _ln[5], ((V)(0.98))));
}
return default;
}, 1, "", true));
Call(on_730, V.Undef, S_731, Arr(lt_734, dk_735));
return default;
}, 5, "", true);
levTex_57 = Fn((V _arrowThis756, int _argc747, V o_753, V P_754, V sofa_755, V _a752, V[] _rest748) => {
MC[] _mc770 = _mc;
V on_757 = default;
V R_758 = default;
V B_759 = default;
V fab_760 = default;
V rolls_761 = default;
on_757 = Call(glue_27, V.Undef, o_753);
R_758 = Call(R0_28, V.Undef, ((V)("lev25")));
B_759 = InvokeC(o_753, "map", ref _mc770[32], Fn((V _arrowThis769, int _argc762, V S_768, V _a765, V _a766, V _a767, V[] _rest763) => {
return Lit(ref _sh[6], _ln[6], S_768, Call(bbS_38, V.Undef, S_768));
}, 1, "", true));
fab_760 = InvokeC(B_759, "filter", ref _mc770[33], Fn((V _arrowThis778, int _argc771, V b_777, V _a774, V _a775, V _a776, V[] _rest772) => {
IC[] _ic779 = _ic;
return (Call(isFab_52, V.Undef, GetC(b_777, "S", ref _ic779[84]), P_754) is var _t780 && !Truthy(_t780) ? _t780 : (!(Truthy(GetC(GetC(b_777, "S", ref _ic779[85]), "par", ref _ic779[86]))) ? V.True : V.False));
}, 1, "", true));
InvokeC(fab_760, "forEach", ref _mc770[34], Fn((V _arrowThis788, int _argc781, V b_787, V _a784, V _a785, V _a786, V[] _rest782) => {
IC[] _ic789 = _ic;
return Call(knit_56, V.Undef, o_753, P_754, on_757, GetC(b_787, "S", ref _ic789[87]), R_758);
}, 1, "", true));
InvokeC(fab_760, "forEach", ref _mc770[40], Fn((V _arrowThis800, int _argc790, V _a792, V _a793, V _a794, V _a795, V[] _rest791) => {
MC[] _mc817 = _mc;
IC[] _ic804 = _ic;
double h_801 = 0;
double d_802 = 0;
double w_803 = 0;
V S_797 = default;
V L_799 = default;
if (_a792.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a792));
{ V _t796 = Get(_a792, "S");
S_797 = _t796; }
{ V _t798 = Get(_a792, "L");
L_799 = _t798; }
h_801 = (ToNum(GetI(L_799, 3)) - ToNum(GetI(L_799, 2)));
d_802 = (ToNum(GetI(L_799, 5)) - ToNum(GetI(L_799, 4)));
w_803 = (ToNum(GetI(L_799, 1)) - ToNum(GetI(L_799, 0)));
if ((((SEq(GetC(S_797, "col", ref _ic804[88]), GetC(P_754, "aL", ref _ic804[89])) && GtN(GetI(L_799, 5), 15D)) && (h_801 < 22D)) && (w_803 > 40D))) {
V G1_805 = default;
V G2_806 = default;
V HT_807 = default;
V WL_808 = default;
G1_805 = Call(dec_24, V.Undef, ((V)("#a9d8ec")), Lit(ref _sh[7], _ln[7], ((V)(0.75))));
G2_806 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[8], _ln[8], ((V)(0.55))));
HT_807 = Call(dec_24, V.Undef, ((V)("#ffb784")), Lit(ref _sh[9], _ln[9], ((V)(1D)), ((V)(0.7))));
WL_808 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_797, "col", ref _ic804[90]), ((V)(0.8))), Lit(ref _sh[10], _ln[10], ((V)(0.7))));
InvokeC(Call(caps_50, V.Undef, S_797, ((V)(2D))), "forEach", ref _mc817[35], Fn((V _arrowThis816, int _argc809, V F_815, V _a812, V _a813, V _a814, V[] _rest810) => {
Call(hatch_45, V.Undef, G1_805, F_815, ((V)(0.9)), ((V)(4.6)), ((V)(0.45)));
Call(hatch_45, V.Undef, G1_805, F_815, ((V)((PI_22 - 0.9))), ((V)(4.6)), ((V)(0.45)));
Call(hatch_45, V.Undef, G2_806, F_815, ((V)(0.9)), ((V)(4.6)), ((V)(0.2)), Lit(ref _sh[11], _ln[11], ((V)(0.4))));
Call(hatch_45, V.Undef, G2_806, F_815, ((V)((PI_22 - 0.9))), ((V)(4.6)), ((V)(0.2)), Lit(ref _sh[12], _ln[12], ((V)(0.4))));
Call(dots_48, V.Undef, HT_807, F_815, ((V)(6.2)), ((V)(0.55)), Lit(ref _sh[13], _ln[13], ((V)(1D)), ((V)(0.86))));
return default;
}, 1, "", true));
if (((ToNum(GetLen(GetC(S_797, "pts", ref _ic804[91]))) % 6D) == 0D)) {
Call(ringL_49, V.Undef, WL_808, S_797, ((V)(4D)), ((V)(6D)), ((V)(0.55)), ((V)(0.6)));
}
Call(on_757, V.Undef, S_797, Arr(G1_805, G2_806, HT_807, WL_808));
} else {
if (((SEq(GetC(S_797, "col", ref _ic804[92]), GetC(P_754, "aL", ref _ic804[93])) && LtN(GetI(L_799, 5), 0D)) && (h_801 > 30D))) {
V CB_818 = default;
V CL_819 = default;
CB_818 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_797, "col", ref _ic804[94]), ((V)(0.74))), Lit(ref _sh[14], _ln[14], ((V)(0.75))));
CL_819 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_797, "col", ref _ic804[95]), ((V)(1.16))), Lit(ref _sh[15], _ln[15], ((V)(0.6))));
InvokeC(Call(caps_50, V.Undef, S_797, ((V)(2D))), "forEach", ref _mc817[39], Fn((V _arrowThis827, int _argc820, V F_826, V _a823, V _a824, V _a825, V[] _rest821) => {
MC[] _mc878 = _mc;
InvokeC(Arr(((V)((-0.25))), ((V)(0.25))), "forEach", ref _mc878[38], Fn((V _arrowThis835, int _argc828, V cx_834, V _a831, V _a832, V _a833, V[] _rest829) => {
V fx_836 = default;
fx_836 = Fn((V _arrowThis845, int _argc837, V ph_843, V D_844, V _a841, V _a842, V[] _rest838) => {
return Call(wavy_46, V.Undef, D_844, F_826, FnTup((V _arrowThis854, int _argc846, V t_852, V G_853, V _a850, V _a851, V[] _rest847) => {
MC[] _mc869 = _mc;
IC[] _ic860 = _ic;
V Pw_855 = default;
V xs_856 = default;
V ys_857 = default;
double W_858 = 0;
double H_859 = 0;
Pw_855 = GetC(G_853, "P", ref _ic860[96]);
xs_856 = InvokeC(Pw_855, "map", ref _mc869[36], Fn((V _arrowThis868, int _argc861, V q_867, V _a864, V _a865, V _a866, V[] _rest862) => {
return GetI(q_867, 0);
}, 1, "", true));
ys_857 = InvokeC(Pw_855, "map", ref _mc869[37], Fn((V _arrowThis877, int _argc870, V q_876, V _a873, V _a874, V _a875, V[] _rest871) => {
return GetI(q_876, 1);
}, 1, "", true));
W_858 = (ToNum(InvokeSpread(GV("Math", ref _ic860[97]), "max", new ArrBuilder().Spread(xs_856).V)) - ToNum(InvokeSpread(GV("Math", ref _ic860[98]), "min", new ArrBuilder().Spread(xs_856).V)));
H_859 = (ToNum(InvokeSpread(GV("Math", ref _ic860[99]), "max", new ArrBuilder().Spread(ys_857).V)) - ToNum(InvokeSpread(GV("Math", ref _ic860[100]), "min", new ArrBuilder().Spread(ys_857).V)));
return new Tup(((V)(((ToNum(cx_834) * W_858) + ((FdLibm.Sin(ToNum(Add(((V)(((ToNum(t_852) * PI_22) * 7D))), ph_843))) * W_858) * 0.06)))), ((V)((((-H_859) / 2D) + (H_859 * ToNum(t_852))))));
return default;
}, 2, "", true), ((V)(42D)), ((V)(1.2)));
}, 2, "", true);
Call(fx_836, V.Undef, ((V)(0D)), CB_818);
Call(fx_836, V.Undef, ((V)(PI_22)), CB_818);
Call(fx_836, V.Undef, ((V)(0.35)), CL_819);
return default;
}, 1, "", true));
Call(hatch_45, V.Undef, CL_819, F_826, ((V)((PI_22 / 2D))), ((V)(2.2)), ((V)(0.3)));
return default;
}, 1, "", true));
Call(on_757, V.Undef, S_797, Arr(CB_818, CL_819));
}
}
return default;
}, 1, "", true));
InvokeC(InvokeC(B_759, "filter", ref _mc770[42], Fn((V _arrowThis906, int _argc899, V b_905, V _a902, V _a903, V _a904, V[] _rest900) => {
IC[] _ic907 = _ic;
return ((((!(Truthy(GetC(GetC(b_905, "S", ref _ic907[110]), "par", ref _ic907[111]))) && !(Truthy(Call(isFab_52, V.Undef, GetC(b_905, "S", ref _ic907[112]), P_754)))) && (System.Math.Abs(((ToNum(GetI(GetC(b_905, "L", ref _ic907[113]), 3)) - ToNum(GetI(GetC(b_905, "L", ref _ic907[114]), 2))) - 24D)) < 3D)) && ((ToNum(GetI(GetC(b_905, "L", ref _ic907[115]), 5)) - ToNum(GetI(GetC(b_905, "L", ref _ic907[116]), 4))) < 11D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc770[43], Fn((V _arrowThis887, int _argc879, V b_885, V i_886, V _a883, V _a884, V[] _rest880) => {
MC[] _mc898 = _mc;
IC[] _ic889 = _ic;
V CB_888 = default;
SetC(GetC(b_885, "S", ref _ic889[101]), "col", ((V)((NumTruthy((ToNum(i_886) % 2D)) ? "#d9c3a0" : "#c79a6b"))), ref _ic889[102]);
SetC(GetC(b_885, "S", ref _ic889[103]), "mat", ((V)("fab")), ref _ic889[104]);
Call(knit_56, V.Undef, o_753, P_754, on_757, GetC(b_885, "S", ref _ic889[105]), R_758);
CB_888 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(GetC(b_885, "S", ref _ic889[106]), "col", ref _ic889[107]), ((V)(0.8))), Lit(ref _sh[16], _ln[16], ((V)(0.5))));
InvokeC(Call(caps_50, V.Undef, GetC(b_885, "S", ref _ic889[108]), ((V)(2D))), "forEach", ref _mc898[41], Fn((V _arrowThis897, int _argc890, V F_896, V _a893, V _a894, V _a895, V[] _rest891) => {
return Call(outline_47, V.Undef, CB_888, F_896, ((V)(0.86)), ((V)(0.5)));
}, 1, "", true));
Call(on_757, V.Undef, GetC(b_885, "S", ref _ic889[109]), Arr(CB_888));
return default;
}, 2, "", true));
if (!(Truthy(sofa_755))) {
return default;
}
rolls_761 = InvokeC(B_759, "filter", ref _mc770[44], Fn((V _arrowThis915, int _argc908, V b_914, V _a911, V _a912, V _a913, V[] _rest909) => {
IC[] _ic916 = _ic;
return (((((SEq(GetC(GetC(b_914, "S", ref _ic916[117]), "col", ref _ic916[118]), GetC(P_754, "a", ref _ic916[119])) && !(Truthy(GetC(GetC(b_914, "S", ref _ic916[120]), "par", ref _ic916[121])))) && ((ToNum(GetI(GetC(b_914, "L", ref _ic916[122]), 1)) - ToNum(GetI(GetC(b_914, "L", ref _ic916[123]), 0))) < 34D)) && ((ToNum(GetI(GetC(b_914, "L", ref _ic916[124]), 5)) - ToNum(GetI(GetC(b_914, "L", ref _ic916[125]), 4))) > 60D)) && GtN(GetI(GetC(b_914, "L", ref _ic916[126]), 2), 30D)) ? V.True : V.False);
}, 1, "", true));
InvokeC(rolls_761, "forEach", ref _mc770[55], Fn((V _arrowThis927, int _argc917, V _a919, V _a920, V _a921, V _a922, V[] _rest918) => {
MC[] _mc967 = _mc;
IC[] _ic966 = _ic;
V left_928 = default;
double zc_929 = 0;
V S_924 = default;
V L_926 = default;
if (_a919.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a919));
{ V _t923 = Get(_a919, "S");
S_924 = _t923; }
{ V _t925 = Get(_a919, "L");
L_926 = _t925; }
left_928 = (((ToNum(Add(GetI(L_926, 0), GetI(L_926, 1))) / 2D) < 0D) ? V.True : V.False);
zc_929 = (ToNum(Add(GetI(L_926, 4), GetI(L_926, 5))) / 2D);
if (Truthy(left_928)) {
V TC_930 = default;
V TH_931 = default;
V TL_932 = default;
V TD_933 = default;
V FR_934 = default;
double z0_935 = 0;
double z1_936 = 0;
V AB_937 = default;
TC_930 = ((V)("#b98d5e"));
TH_931 = Call(dec_24, V.Undef, TC_930);
TL_932 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_930, ((V)(1.12))), Lit(ref _sh[17], _ln[17], ((V)(0.5))));
TD_933 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_930, ((V)(0.8))), Lit(ref _sh[18], _ln[18], ((V)(0.5))));
FR_934 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_930, ((V)(0.9))));
z0_935 = (zc_929 - 2D);
z1_936 = (zc_929 + 20D);
InvokeC(GetC(S_924, "faces", ref _ic966[134]), "forEach", ref _mc967[48], Fn((V _arrowThis945, int _argc938, V F_944, V _a941, V _a942, V _a943, V[] _rest939) => {
MC[] _mc957 = _mc;
IC[] _ic948 = _ic;
V zs_946 = default;
V q_947 = default;
if (Truthy(GetC(F_944, "cap", ref _ic948[127]))) {
return default;
}
zs_946 = InvokeC(GetC(F_944, "q", ref _ic948[128]), "map", ref _mc957[45], Fn((V _arrowThis956, int _argc949, V q_955, V _a952, V _a953, V _a954, V[] _rest950) => {
return GetI(q_955, 2);
}, 1, "", true));
if ((LtN(InvokeSpread(GV("Math", ref _ic948[129]), "max", new ArrBuilder().Spread(zs_946).V), z0_935) || GtN(InvokeSpread(GV("Math", ref _ic948[130]), "min", new ArrBuilder().Spread(zs_946).V), z1_936))) {
return default;
}
if (GtN(GetI(GetC(F_944, "n", ref _ic948[131]), 0), 0.3)) {
return default;
}
q_947 = InvokeC(GetC(F_944, "q", ref _ic948[132]), "map", ref _mc957[46], FnTup((V _arrowThis965, int _argc958, V p_964, V _a961, V _a962, V _a963, V[] _rest959) => {
return new Tup(GetI(p_964, 0), GetI(p_964, 1), ((V)(Max(z0_935, Min(z1_936, ToNum(GetI(p_964, 2)))))));
}, 1, "", true));
if (((System.Math.Abs((ToNum(GetI(GetI(q_947, 0), 2)) - ToNum(GetI(GetI(q_947, 3), 2)))) + System.Math.Abs((ToNum(GetI(GetI(q_947, 1), 2)) - ToNum(GetI(GetI(q_947, 2), 2))))) < 0.5)) {
return default;
}
InvokeC(TH_931, "poly", ref _mc957[47], q_947, GetC(F_944, "n", ref _ic948[133]));
return default;
}, 1, "", true));
Call(on_757, V.Undef, S_924, Arr(TH_931));
AB_937 = InvokeC(B_759, "find", ref _mc967[49], Fn((V _arrowThis975, int _argc968, V b_974, V _a971, V _a972, V _a973, V[] _rest969) => {
IC[] _ic976 = _ic;
return (((((((SEq(GetC(GetC(b_974, "S", ref _ic976[135]), "col", ref _ic976[136]), GetC(P_754, "a", ref _ic976[137])) && !(Truthy(GetC(GetC(b_974, "S", ref _ic976[138]), "par", ref _ic976[139])))) && !SEq(b_974, GetI(rolls_761, 0))) && ((ToNum(GetI(GetC(b_974, "L", ref _ic976[140]), 1)) - ToNum(GetI(GetC(b_974, "L", ref _ic976[141]), 0))) < 34D)) && ((ToNum(GetI(GetC(b_974, "L", ref _ic976[142]), 5)) - ToNum(GetI(GetC(b_974, "L", ref _ic976[143]), 4))) > 60D)) && LtN(GetI(GetC(b_974, "L", ref _ic976[144]), 2), 30D)) && ((ToNum(Add(GetI(GetC(b_974, "L", ref _ic976[145]), 0), GetI(GetC(b_974, "L", ref _ic976[146]), 1))) / 2D) < 0D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(AB_937)) {
V x_977 = default;
V y1_978 = default;
double y0_979 = 0;
V wv_980 = default;
V Q_981 = default;
V TH2_982 = default;
x_977 = GetI(GetC(AB_937, "L", ref _ic966[147]), 0);
y1_978 = GetI(GetC(AB_937, "L", ref _ic966[148]), 3);
y0_979 = (ToNum(y1_978) - 17D);
wv_980 = Fn((V _arrowThis990, int _argc983, V z_989, V _a986, V _a987, V _a988, V[] _rest984) => {
return ((V)((y0_979 + (FdLibm.Sin((ToNum(z_989) * 0.7)) * 1.2))));
}, 1, "", true);
Q_981 = Arr(Arr(x_977, y1_978, ((V)(z0_935))), Arr(x_977, y1_978, ((V)(z1_936))), Arr(x_977, Call(wv_980, V.Undef, ((V)(z1_936))), ((V)((z1_936 - 1.5)))), Arr(x_977, Call(wv_980, V.Undef, ((V)(z0_935))), ((V)((z0_935 + 1.5)))));
TH2_982 = Call(dec_24, V.Undef, TC_930);
InvokeC(TH2_982, "poly", ref _mc967[50], Q_981, Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))));
Call(on_757, V.Undef, GetC(AB_937, "S", ref _ic966[149]), Arr(TH2_982));
Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis998, int _argc991, V i_997, V _a994, V _a995, V _a996, V[] _rest992) => {
MC[] _mc1000 = _mc;
double z_999 = 0;
z_999 = ((z0_935 + 2D) + ((ToNum(i_997) * ((z1_936 - z0_935) - 4D)) / 8D));
InvokeC((NumTruthy((ToNum(i_997) % 2D)) ? TL_932 : TD_933), "line", ref _mc1000[51], Arr(Arr(x_977, ((V)((ToNum(y1_978) - 1D))), ((V)(z_999))), Arr(x_977, Add(Call(wv_980, V.Undef, ((V)(z_999))), ((V)(1D))), ((V)(z_999)))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), ((V)(0.5)));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(14D)), Fn((V _arrowThis1008, int _argc1001, V i_1007, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
MC[] _mc1010 = _mc;
double z_1009 = 0;
z_1009 = ((z0_935 + 2D) + ((ToNum(i_1007) * ((z1_936 - z0_935) - 4D)) / 13D));
InvokeC(FR_934, "line", ref _mc1010[52], Arr(Arr(x_977, Add(Call(wv_980, V.Undef, ((V)(z_1009))), ((V)(0.5))), ((V)(z_1009))), Arr(x_977, ((V)((ToNum(Call(wv_980, V.Undef, ((V)(z_1009)))) - 2.6))), ((V)((z_1009 + 0.2))))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), ((V)(0.32)));
return default;
}, 1, "", true));
Call(on_757, V.Undef, GetC(AB_937, "S", ref _ic966[150]), Arr(TL_932, TD_933, FR_934));
}
} else {
V DL_1011 = default;
V DR_1012 = default;
V DW_1013 = default;
V top_1014 = default;
double x_1015 = 0;
double z_1016 = 0;
V Nn_1017 = default;
DL_1011 = Call(dec_24, V.Undef, ((V)("#1f2227")));
DR_1012 = Call(dec_24, V.Undef, ((V)("#ffcf9a")), Lit(ref _sh[19], _ln[19], ((V)(1D))));
DW_1013 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[20], _ln[20], ((V)(1D)), ((V)(0.8))));
top_1014 = GetI(L_926, 3);
x_1015 = (ToNum(Add(GetI(L_926, 0), GetI(L_926, 1))) / 2D);
z_1016 = (zc_929 + 14D);
Nn_1017 = Y3_37;
InvokeC(DL_1011, "poly", ref _mc967[53], Call(rep_29, V.Undef, ((V)(18D)), FnTup((V _arrowThis1025, int _argc1018, V i_1024, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
double a_1026 = 0;
a_1026 = (((ToNum(i_1024) / 18D) * 2D) * PI_22);
return new Tup(((V)((x_1015 + (FdLibm.Cos(a_1026) * 4.2)))), Add(top_1014, ((V)(0.1))), ((V)((z_1016 + (FdLibm.Sin(a_1026) * 4.2)))));
return default;
}, 1, "", true)), Nn_1017);
InvokeC(DR_1012, "line", ref _mc967[54], Call(rep_29, V.Undef, ((V)(15D)), FnTup((V _arrowThis1034, int _argc1027, V i_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
double a_1035 = 0;
a_1035 = ((PI_22 * 0.75) + (((ToNum(i_1033) / 14D) * PI_22) * 1.1));
return new Tup(((V)((x_1015 + (FdLibm.Cos(a_1035) * 3.4)))), Add(top_1014, ((V)(0.15))), ((V)((z_1016 + (FdLibm.Sin(a_1035) * 3.4)))));
return default;
}, 1, "", true)), Nn_1017, ((V)(0.55)));
Call(spot_25, V.Undef, DW_1013, Arr(((V)(x_1015)), Add(top_1014, ((V)(0.2))), ((V)(z_1016))), Nn_1017, ((V)(0.9)), ((V)(0.9)), ((V)(0D)), ((V)(8D)));
Call(rep_29, V.Undef, ((V)(3D)), Fn((V _arrowThis1043, int _argc1036, V i_1042, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
return Call(spot_25, V.Undef, DR_1012, Arr(((V)(((x_1015 - 2D) + (ToNum(i_1042) * 2D)))), Add(top_1014, ((V)(0.15))), ((V)((z_1016 + 6.2)))), Nn_1017, ((V)(0.35)), ((V)(0.35)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_757, V.Undef, S_924, Arr(DL_1011, DR_1012, DW_1013));
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
SetC(N_21, "lev25", Fn((V _arrowThis1051, int _argc1044, V S_1050, V _a1047, V _a1048, V _a1049, V[] _rest1045) => {
MC[] _mc1055 = _mc;
IC[] _ic1066 = _ic;
V B_1052 = default;
V D_1053 = default;
double by_1054 = 0;
B_1052 = InvokeC(N_21, "rsofa", ref _mc1055[56], Object_assign(NewObj(0).V, S_1050, Lit(ref _sh[21], _ln[21], ((V)(1D)))));
D_1053 = Object_assign(NewObj(0).V, B_1052);
by_1054 = 23D;
SetC(D_1053, "build", Fn((V _arrowThis1063, int _argc1056, V P_1062, V _a1059, V _a1060, V _a1061, V[] _rest1057) => {
MC[] _mc1065 = _mc;
V o_1064 = default;
o_1064 = InvokeC(B_1052, "build", ref _mc1065[57], P_1062);
Call(levTex_57, V.Undef, o_1064, P_1062, ((V)(1D)));
return o_1064;
return default;
}, 1, "", true), ref _ic1066[151]);
SetC(D_1053, "layers", InvokeC(Call(splitL_54, V.Undef, B_1052), "map", ref _mc1055[59], Fn((V _arrowThis1074, int _argc1067, V L_1073, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
return Object_assign(NewObj(0).V, L_1073, Lit(ref _sh[22], _ln[22], Fn((V _arrowThis1082, int _argc1075, V P_1081, V _a1078, V _a1079, V _a1080, V[] _rest1076) => {
MC[] _mc1084 = _mc;
V o_1083 = default;
o_1083 = InvokeC(L_1073, "build", ref _mc1084[58], P_1081);
Call(levTex_57, V.Undef, o_1083, P_1081, ((V)(1D)));
return o_1083;
return default;
}, 1, "build", true)));
}, 1, "", true)), ref _ic1066[152]);
SetC(D_1053, "fx", Fn((V _arrowThis1092, int _argc1085, V c_1091, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
MC[] _mc1117 = _mc;
IC[] _ic1096 = _ic;
V A_1093 = default;
V p_1094 = default;
JsStrBuf fr_1095 = null;
A_1093 = Call(padFx_53, V.Undef, c_1091, ((V)((ToNum(GetC(D_1053, "w", ref _ic1096[153])) * 0.36))), ((V)((ToNum(GetC(D_1053, "d", ref _ic1096[154])) * 0.3))), ((V)((by_1054 - 8D))), ((V)("lv25")), ((V)("#9fe6ff")));
p_1094 = GetC(c_1091, "p", ref _ic1096[155]);
fr_1095 = new JsStrBuf("");
InvokeC((GetC(D_1053, "seats", ref _ic1096[160]) is var _t1116 && Truthy(_t1116) ? _t1116 : Arr()), "forEach", ref _mc1117[60], Fn((V _arrowThis1105, int _argc1097, V s_1103, V i_1104, V _a1101, V _a1102, V[] _rest1098) => {
return Call(rep_29, V.Undef, ((V)(2D)), Fn((V _arrowThis1113, int _argc1106, V j_1112, V _a1109, V _a1110, V _a1111, V[] _rest1107) => {
IC[] _ic1115 = _ic;
Tup q_1114 = default;
q_1114 = CallT(p_1094, V.Undef, ((V)(((ToNum(GetC(s_1103, "x", ref _ic1115[156])) - 8D) + (ToNum(j_1112) * 16D)))), Add(GetC(s_1103, "h", ref _ic1115[157]), ((V)(3D))), ((V)((ToNum(GetC(s_1103, "z", ref _ic1115[158])) - 6D))));
fr_1095.S("<g transform=\"translate(").V(Call(f1_20, V.Undef, q_1114.Get(0))).S(" ").V(Call(f1_20, V.Undef, q_1114.Get(1))).S(") scale(").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1091, "k", ref _ic1115[159])) * 0.9))))).S(")\"><path d=\"M0 0q-2 -4 0 -8t0 -8\" fill=\"none\" stroke=\"#ffd2a6\" stroke-width=\"0.8\" stroke-linecap=\"round\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.55;0\" dur=\"3s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((-((ToNum(i_1104) * 0.9) + (ToNum(j_1112) * 1.5))))))).S("s\" repeatCount=\"indefinite\"/><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -7\" dur=\"3s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((-((ToNum(i_1104) * 0.9) + (ToNum(j_1112) * 1.5))))))).S("s\" repeatCount=\"indefinite\"/></path></g>");
return default;
}, 1, "", true));
}, 2, "", true));
return Lit(ref _sh[23], _ln[23], GetC(A_1093, "defs", ref _ic1096[161]), GetC(A_1093, "svg", ref _ic1096[162]), ((V)(fr_1095.Str)), GetC(A_1093, "bb", ref _ic1096[163]));
return default;
}, 1, "", true), ref _ic1066[164]);
return D_1053;
return default;
}, 1, "", true), ref _ic115[165]);
velvet_58 = Fn((V _arrowThis1129, int _argc1118, V D1_1124, V D2_1125, V F_1126, V R_1127, V[] _rest1119) => {
V n_1128 = default;
n_1128 = (_argc1118 > 4 ? _rest1119[0] : V.Undef);
return Call(rep_29, V.Undef, n_1128, Fn((V _arrowThis1137, int _argc1130, V i_1136, V _a1133, V _a1134, V _a1135, V[] _rest1131) => {
double ph_1138 = 0;
double yy_1139 = 0;
double amp_1140 = 0;
ph_1138 = (ToNum(Call(R_1127, V.Undef)) * 6D);
yy_1139 = ((ToNum(Call(R_1127, V.Undef)) * 0.8) - 0.4);
amp_1140 = (0.05 + (ToNum(Call(R_1127, V.Undef)) * 0.08));
Call(wavy_46, V.Undef, (NumTruthy((ToNum(i_1136) % 2D)) ? D2_1125 : D1_1124), F_1126, FnTup((V _arrowThis1149, int _argc1141, V t_1147, V G_1148, V _a1145, V _a1146, V[] _rest1142) => {
MC[] _mc1163 = _mc;
IC[] _ic1162 = _ic;
V xs_1150 = default;
V ys_1151 = default;
double W_1152 = 0;
double H_1153 = 0;
xs_1150 = InvokeC(GetC(G_1148, "P", ref _ic1162[166]), "map", ref _mc1163[61], Fn((V _arrowThis1161, int _argc1154, V q_1160, V _a1157, V _a1158, V _a1159, V[] _rest1155) => {
return GetI(q_1160, 0);
}, 1, "", true));
ys_1151 = InvokeC(GetC(G_1148, "P", ref _ic1162[167]), "map", ref _mc1163[62], Fn((V _arrowThis1171, int _argc1164, V q_1170, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
return GetI(q_1170, 1);
}, 1, "", true));
W_1152 = (ToNum(InvokeSpread(GV("Math", ref _ic1162[168]), "max", new ArrBuilder().Spread(xs_1150).V)) - ToNum(InvokeSpread(GV("Math", ref _ic1162[169]), "min", new ArrBuilder().Spread(xs_1150).V)));
H_1153 = (ToNum(InvokeSpread(GV("Math", ref _ic1162[170]), "max", new ArrBuilder().Spread(ys_1151).V)) - ToNum(InvokeSpread(GV("Math", ref _ic1162[171]), "min", new ArrBuilder().Spread(ys_1151).V)));
return new Tup(((V)((((-W_1152) / 2D) + (W_1152 * ToNum(t_1147))))), ((V)(((yy_1139 * H_1153) + ((FdLibm.Sin(((ToNum(t_1147) * 5D) + ph_1138)) * H_1153) * amp_1140)))));
return default;
}, 2, "", true), ((V)(24D)), ((V)((1.8 + (ToNum(Call(R_1127, V.Undef)) * 2.2)))), ((V)(1D)));
return default;
}, 1, "", true));
}, 5, "", true);
chesTex_59 = Fn((V _arrowThis1181, int _argc1172, V o_1178, V P_1179, V li_1180, V _a1177, V[] _rest1173) => {
MC[] _mc1207 = _mc;
IC[] _ic1187 = _ic;
V on_1182 = default;
V R_1183 = default;
V F0_1184 = default;
V B_1185 = default;
V sheen_1186 = default;
on_1182 = Call(glue_27, V.Undef, o_1178);
R_1183 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("ch25").V(li_1180).End())));
F0_1184 = ((GetC(P_1179, "c", ref _ic1187[172]) is var _t1188 && !Truthy(_t1188) ? _t1188 : GetC(GetC(P_1179, "c", ref _ic1187[173]), "a", ref _ic1187[174])) is var _t1189 && Truthy(_t1189) ? _t1189 : GetC(P_1179, "a", ref _ic1187[175]));
B_1185 = InvokeC(InvokeC(o_1178, "map", ref _mc1207[63], Fn((V _arrowThis1206, int _argc1199, V S_1205, V _a1202, V _a1203, V _a1204, V[] _rest1200) => {
return Lit(ref _sh[24], _ln[24], S_1205, Call(bbS_38, V.Undef, S_1205));
}, 1, "", true)), "filter", ref _mc1207[64], Fn((V _arrowThis1197, int _argc1190, V b_1196, V _a1193, V _a1194, V _a1195, V[] _rest1191) => {
IC[] _ic1198 = _ic;
return (!(Truthy(GetC(GetC(b_1196, "S", ref _ic1198[176]), "par", ref _ic1198[177]))) ? V.True : V.False);
}, 1, "", true));
sheen_1186 = FnTup((V _arrowThis1215, int _argc1208, V S_1214, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
IC[] _ic1218 = _ic;
V D1_1216 = default;
V D2_1217 = default;
D1_1216 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_1214, "col", ref _ic1218[178]), ((V)("#ffffff")), ((V)(0.2))), Lit(ref _sh[25], _ln[25], ((V)(0.26))));
D2_1217 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_1214, "col", ref _ic1218[179]), ((V)(0.9))), Lit(ref _sh[26], _ln[26], ((V)(0.22))));
return new Tup(D1_1216, D2_1217);
return default;
}, 1, "", true);
InvokeC(B_1185, "forEach", ref _mc1207[76], Fn((V _arrowThis1229, int _argc1219, V _a1221, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
MC[] _mc1248 = _mc;
IC[] _ic1233 = _ic;
double w_1230 = 0;
double h_1231 = 0;
double d_1232 = 0;
V S_1226 = default;
V L_1228 = default;
if (_a1221.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a1221));
{ V _t1225 = Get(_a1221, "S");
S_1226 = _t1225; }
{ V _t1227 = Get(_a1221, "L");
L_1228 = _t1227; }
w_1230 = (ToNum(GetI(L_1228, 1)) - ToNum(GetI(L_1228, 0)));
h_1231 = (ToNum(GetI(L_1228, 3)) - ToNum(GetI(L_1228, 2)));
d_1232 = (ToNum(GetI(L_1228, 5)) - ToNum(GetI(L_1228, 4)));
if (Truthy(((SEq(GetC(S_1226, "col", ref _ic1233[180]), GOLD_23) ? V.True : V.False) is var _t1234 && Truthy(_t1234) ? _t1234 : GetC(S_1226, "emit", ref _ic1233[181])))) {
return default;
}
if (((((SEqN(li_1180, 2D) && ((ToNum(GetLen(GetC(S_1226, "pts", ref _ic1233[182]))) % 6D) == 0D)) && (w_1230 > 50D)) && (w_1230 < 60D)) && (d_1232 > 60D))) {
V D1_1235 = default;
V D2_1236 = default;
V WG_1237 = default;
V WD_1238 = default;
{ Tup _t1239 = CallT(sheen_1186, V.Undef, S_1226).Listed();
D1_1235 = _t1239.Get(0);
D2_1236 = _t1239.Get(1);
}
WG_1237 = Call(dec_24, V.Undef, ((V)("#f0c24a")), Lit(ref _sh[27], _ln[27], ((V)(0.95))));
WD_1238 = Call(dec_24, V.Undef, ((V)("#9a6a14")), Lit(ref _sh[28], _ln[28], ((V)(0.6))));
InvokeC(Call(caps_50, V.Undef, S_1226, ((V)(2D))), "forEach", ref _mc1248[65], Fn((V _arrowThis1247, int _argc1240, V F_1246, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
return Call(velvet_58, V.Undef, D1_1235, D2_1236, F_1246, R_1183, ((V)(5D)));
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_1226, ((V)(3D))), "forEach", ref _mc1248[66], Fn((V _arrowThis1256, int _argc1249, V F_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
IC[] _ic1257 = _ic;
if (((System.Math.Abs(ToNum(GetI(GetC(F_1255, "n", ref _ic1257[183]), 2))) > 0.7) && GtN(GetI(GetC(F_1255, "n", ref _ic1257[184]), 2), 0D))) {
Call(velvet_58, V.Undef, D1_1235, D2_1236, F_1255, R_1183, ((V)(2D)));
}
return default;
}, 1, "", true));
Call(ringL_49, V.Undef, WG_1237, S_1226, ((V)(4D)), ((V)(6D)), ((V)(0.75)), ((V)(0.6)));
Call(ringL_49, V.Undef, WD_1238, S_1226, ((V)(3D)), ((V)(6D)), ((V)(0.35)), ((V)(0D)));
Call(on_1182, V.Undef, S_1226, Arr(D1_1235, D2_1236, WD_1238, WG_1237));
return default;
}
if (((SEqN(li_1180, 2D) && (System.Math.Abs((w_1230 - 24D)) < 3D)) && (System.Math.Abs((h_1231 - 24D)) < 3D))) {
V DM_1258 = default;
V DL_1259 = default;
V TS_1260 = default;
DM_1258 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_1226, "col", ref _ic1233[185]), ((V)(0.72))), Lit(ref _sh[29], _ln[29], ((V)(0.6))));
DL_1259 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_1226, "col", ref _ic1233[186]), ((V)("#ffffff")), ((V)(0.4))), Lit(ref _sh[30], _ln[30], ((V)(0.5))));
TS_1260 = Call(dec_24, V.Undef, ((V)("#9a6a14")), Lit(ref _sh[31], _ln[31], ((V)(0.7))));
InvokeC(Call(caps_50, V.Undef, S_1226, ((V)(2D))), "forEach", ref _mc1248[67], Fn((V _arrowThis1268, int _argc1261, V F_1267, V _a1264, V _a1265, V _a1266, V[] _rest1262) => {
Call(hatch_45, V.Undef, DM_1258, F_1267, ((V)((PI_22 / 4D))), ((V)(5.2)), ((V)(0.3)), Lit(ref _sh[32], _ln[32], ((V)(0.86))));
Call(hatch_45, V.Undef, DM_1258, F_1267, ((V)(((-PI_22) / 4D))), ((V)(5.2)), ((V)(0.3)), Lit(ref _sh[33], _ln[33], ((V)(0.86))));
Call(dots_48, V.Undef, DL_1259, F_1267, ((V)(3.7)), ((V)(0.6)), Lit(ref _sh[34], _ln[34], ((V)(0.8)), ((V)(1D))));
Call(outline_47, V.Undef, TS_1260, F_1267, ((V)(0.95)), ((V)(0.5)));
return default;
}, 1, "", true));
Call(on_1182, V.Undef, S_1226, Arr(DM_1258, DL_1259, TS_1260));
return default;
}
if ((((SEqN(li_1180, 2D) && (w_1230 > 30D)) && (w_1230 < 40D)) && (h_1231 < 18D))) {
V CG_1269 = default;
V CD_1270 = default;
V zf_1271 = default;
CG_1269 = Call(dec_24, V.Undef, ((V)("#f0c24a")), Lit(ref _sh[35], _ln[35], ((V)(0.95))));
CD_1270 = Call(dec_24, V.Undef, ((V)("#0f2c22")), Lit(ref _sh[36], _ln[36], ((V)(0.5))));
InvokeC(Call(caps_50, V.Undef, S_1226, ((V)(2D))), "forEach", ref _mc1248[72], Fn((V _arrowThis1279, int _argc1272, V F_1278, V _a1275, V _a1276, V _a1277, V[] _rest1273) => {
MC[] _mc1293 = _mc;
IC[] _ic1292 = _ic;
V G_1280 = default;
V Q_1281 = default;
G_1280 = Call(fr2_39, V.Undef, F_1278);
Q_1281 = Fn((V _arrowThis1290, int _argc1282, V a_1288, V b_1289, V _a1286, V _a1287, V[] _rest1283) => {
MC[] _mc1291 = _mc;
return InvokeC(G_1280, "at", ref _mc1291[68], a_1288, b_1289);
}, 2, "", true);
InvokeC(CG_1269, "line", ref _mc1293[69], Arr(Call(Q_1281, V.Undef, ((V)((-5D))), ((V)((-2D)))), Call(Q_1281, V.Undef, ((V)((-5D))), ((V)(2.6))), Call(Q_1281, V.Undef, ((V)((-2.5))), ((V)(0.6))), Call(Q_1281, V.Undef, ((V)(0D)), ((V)(3.6))), Call(Q_1281, V.Undef, ((V)(2.5)), ((V)(0.6))), Call(Q_1281, V.Undef, ((V)(5D)), ((V)(2.6))), Call(Q_1281, V.Undef, ((V)(5D)), ((V)((-2D)))), Call(Q_1281, V.Undef, ((V)((-5D))), ((V)((-2D))))), GetC(G_1280, "n", ref _ic1292[187]), ((V)(0.6)));
InvokeC(CG_1269, "line", ref _mc1293[70], Arr(Call(Q_1281, V.Undef, ((V)((-5.4))), ((V)((-3.2)))), Call(Q_1281, V.Undef, ((V)(5.4)), ((V)((-3.2))))), GetC(G_1280, "n", ref _ic1292[188]), ((V)(0.7)));
InvokeC(Arr(((V)((-5D))), ((V)(0D)), ((V)(5D))), "forEach", ref _mc1293[71], Fn((V _arrowThis1301, int _argc1294, V a_1300, V _a1297, V _a1298, V _a1299, V[] _rest1295) => {
IC[] _ic1302 = _ic;
return Call(spot_25, V.Undef, CG_1269, Call(Q_1281, V.Undef, a_1300, ((V)((Truthy(a_1300) ? 3.3 : 4.4)))), GetC(G_1280, "n", ref _ic1302[189]), ((V)(0.55)), ((V)(0.55)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(hatch_45, V.Undef, CD_1270, F_1278, ((V)((PI_22 / 2D))), ((V)(1.8)), ((V)(0.25)), Lit(ref _sh[37], _ln[37], ((V)(0.9))));
return default;
}, 1, "", true));
if (((ToNum(GetLen(GetC(S_1226, "pts", ref _ic1233[190]))) % 5D) == 0D)) {
Call(ringL_49, V.Undef, CG_1269, S_1226, ((V)(3D)), ((V)(5D)), ((V)(0.5)), ((V)(0D)));
}
Call(on_1182, V.Undef, S_1226, Arr(CD_1270, CG_1269));
zf_1271 = GetI(L_1228, 5);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1248[73], Fn((V _arrowThis1310, int _argc1303, V sg_1309, V _a1306, V _a1307, V _a1308, V[] _rest1304) => {
double x_1311 = 0;
V y_1312 = default;
V T_1313 = default;
x_1311 = (ToNum(sg_1309) * ((w_1230 / 2D) - 1.5));
y_1312 = Add(GetI(L_1228, 2), ((V)(1.5)));
T_1313 = Arr(Call(ball_12, V.Undef, ((V)(x_1311)), ((V)((ToNum(y_1312) - 1.4))), ((V)((ToNum(zf_1271) - 1.2))), ((V)(1.2)), ((V)("#f0c24a")), Lit(ref _sh[38], _ln[38], ((V)(3D)), ((V)(8D)), ((V)(1D)), ((V)(1D)))), Call(solid_11, V.Undef, Lit(ref _sh[39], _ln[39], ((V)("y")), ((V)("el")), Arr(((V)(x_1311)), ((V)((ToNum(zf_1271) - 1.2)))), ((V)(0.4)), ((V)(1.5)), ((V)(8D)), Arr(Arr(((V)((ToNum(y_1312) - 7D))), ((V)(0D)), ((V)(1.6))), Arr(((V)((ToNum(y_1312) - 3.2))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(y_1312) - 2.4))), ((V)(0D)), ((V)(0.5)))), ((V)("#d9a83a")), ((V)("metal")), ((V)(1D)))));
Call(on_1182, V.Undef, S_1226, T_1313, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
return default;
}
if ((SEq(GetC(S_1226, "col", ref _ic1233[191]), F0_1184) || SEq(GetC(S_1226, "col", ref _ic1233[192]), Call(shade_18, V.Undef, F0_1184, ((V)(0.86)))))) {
V D1_1314 = default;
V D2_1315 = default;
{ Tup _t1316 = CallT(sheen_1186, V.Undef, S_1226).Listed();
D1_1314 = _t1316.Get(0);
D2_1315 = _t1316.Get(1);
}
InvokeC(Call(sides_51, V.Undef, S_1226, ((V)(6D))), "forEach", ref _mc1248[74], Fn((V _arrowThis1324, int _argc1317, V F_1323, V _a1320, V _a1321, V _a1322, V[] _rest1318) => {
IC[] _ic1325 = _ic;
if ((GtN(GetI(GetC(F_1323, "n", ref _ic1325[193]), 1), (-0.3)) && GtN(InvokeSpread(GV("Math", ref _ic1325[196]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_1323, "q", ref _ic1325[194]), 1), GetI(GetC(F_1323, "q", ref _ic1325[195]), 0))).V), 6D))) {
Call(velvet_58, V.Undef, D1_1314, D2_1315, F_1323, R_1183, ((V)(2D)));
}
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_1226, ((V)(2D))), "forEach", ref _mc1248[75], Fn((V _arrowThis1333, int _argc1326, V F_1332, V _a1329, V _a1330, V _a1331, V[] _rest1327) => {
return Call(velvet_58, V.Undef, D1_1314, D2_1315, F_1332, R_1183, ((V)(2D)));
}, 1, "", true));
Call(on_1182, V.Undef, S_1226, Arr(D1_1314, D2_1315));
}
return default;
}, 1, "", true));
if ((SEqN(li_1180, 1D) || SEqN(li_1180, 3D))) {
V rl_1334 = default;
V ab_1335 = default;
rl_1334 = InvokeC(B_1185, "find", ref _mc1207[77], Fn((V _arrowThis1343, int _argc1336, V b_1342, V _a1339, V _a1340, V _a1341, V[] _rest1337) => {
IC[] _ic1344 = _ic;
return ((((SEq(GetC(GetC(b_1342, "S", ref _ic1344[197]), "col", ref _ic1344[198]), F0_1184) ? V.True : V.False) is var _t1345 && !Truthy(_t1345) ? _t1345 : GetLen(GetC(GetC(b_1342, "S", ref _ic1344[199]), "pts", ref _ic1344[200]))) is var _t1346 && !Truthy(_t1346) ? _t1346 : GetLen(Call(caps_50, V.Undef, GetC(b_1342, "S", ref _ic1344[201]), ((V)(2D))))) is var _t1347 && !Truthy(_t1347) ? _t1347 : (GtN(GetI(GetC(b_1342, "L", ref _ic1344[202]), 2), 50D) ? V.True : V.False));
}, 1, "", true));
ab_1335 = InvokeC(B_1185, "find", ref _mc1207[78], Fn((V _arrowThis1355, int _argc1348, V b_1354, V _a1351, V _a1352, V _a1353, V[] _rest1349) => {
IC[] _ic1356 = _ic;
return ((SEq(GetC(GetC(b_1354, "S", ref _ic1356[203]), "col", ref _ic1356[204]), F0_1184) && LtN(GetI(GetC(b_1354, "L", ref _ic1356[205]), 2), 30D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(rl_1334)) {
V PG_1357 = default;
PG_1357 = Call(dec_24, V.Undef, ((V)("#f0c24a")));
InvokeC(Call(caps_50, V.Undef, GetC(rl_1334, "S", ref _ic1187[206]), ((V)(2D))), "forEach", ref _mc1207[79], Fn((V _arrowThis1365, int _argc1358, V F_1364, V _a1361, V _a1362, V _a1363, V[] _rest1359) => {
return Call(outline_47, V.Undef, PG_1357, F_1364, ((V)(0.93)), ((V)(0.75)));
}, 1, "", true));
Call(on_1182, V.Undef, GetC(rl_1334, "S", ref _ic1187[207]), Arr(PG_1357));
}
if (Truthy(ab_1335)) {
V NL_1366 = default;
V z_1367 = default;
V x0_1368 = default;
double x1_1369 = 0;
V y0_1370 = default;
double y1_1371 = 0;
NL_1366 = Call(dec_24, V.Undef, ((V)("#f3cf62")), Lit(ref _sh[40], _ln[40], ((V)(1D))));
z_1367 = Add(GetI(GetC(ab_1335, "L", ref _ic1187[208]), 5), ((V)(0.06)));
x0_1368 = Add(GetI(GetC(ab_1335, "L", ref _ic1187[209]), 0), ((V)(2D)));
x1_1369 = (ToNum(GetI(GetC(ab_1335, "L", ref _ic1187[210]), 1)) - 2D);
y0_1370 = Add(GetI(GetC(ab_1335, "L", ref _ic1187[211]), 2), ((V)(2D)));
y1_1371 = (ToNum(GetI(GetC(ab_1335, "L", ref _ic1187[212]), 3)) - 2D);
{
V y_1372 = default;
y_1372 = y0_1370;
while (true) {
V y_1372_it = y_1372;
if (!(LeN(y_1372_it, y1_1371))) break;
InvokeC(Arr(x0_1368, ((V)(x1_1369))), "forEach", ref _mc1207[80], Fn((V _arrowThis1381, int _argc1374, V x_1380, V _a1377, V _a1378, V _a1379, V[] _rest1375) => {
return Call(spot_25, V.Undef, NL_1366, Arr(x_1380, y_1372_it, z_1367), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.62)), ((V)(0.62)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
y_1372 = y_1372_it;
y_1372 = Add(y_1372, ((V)(2.7)));
}
}
Call(on_1182, V.Undef, GetC(ab_1335, "S", ref _ic1187[213]), Arr(NL_1366));
}
}
if (SEqN(li_1180, 0D)) {
V rl_1382 = default;
rl_1382 = InvokeC(B_1185, "find", ref _mc1207[81], Fn((V _arrowThis1390, int _argc1383, V b_1389, V _a1386, V _a1387, V _a1388, V[] _rest1384) => {
IC[] _ic1391 = _ic;
return (((SEq(GetC(GetC(b_1389, "S", ref _ic1391[214]), "col", ref _ic1391[215]), F0_1184) && ((ToNum(GetI(GetC(b_1389, "L", ref _ic1391[216]), 1)) - ToNum(GetI(GetC(b_1389, "L", ref _ic1391[217]), 0))) > 200D)) && ((ToNum(GetI(GetC(b_1389, "L", ref _ic1391[218]), 3)) - ToNum(GetI(GetC(b_1389, "L", ref _ic1391[219]), 2))) < 14D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(rl_1382)) {
V L_1392 = default;
double zc_1393 = 0;
V y0_1394 = default;
double a_1395 = 0;
double bb_1396 = 0;
V CR_1397 = default;
V FN_1398 = default;
V FL_1399 = default;
V HL_1400 = default;
V SC_1401 = default;
L_1392 = GetC(rl_1382, "L", ref _ic1187[220]);
zc_1393 = (ToNum(Add(GetI(L_1392, 4), GetI(L_1392, 5))) / 2D);
y0_1394 = Add(GetI(L_1392, 3), ((V)(0.3)));
a_1395 = 14D;
bb_1396 = 10D;
CR_1397 = Call(solid_11, V.Undef, Lit(ref _sh[41], _ln[41], ((V)("z")), ((V)("el")), Arr(((V)(0D)), Add(y0_1394, ((V)(bb_1396)))), ((V)(a_1395)), ((V)(bb_1396)), ((V)(22D)), Arr(Arr(((V)((zc_1393 - 1.1))), ((V)(0.7)), ((V)(0.9))), Arr(((V)((zc_1393 - 0.5))), ((V)(0D))), Arr(((V)((zc_1393 + 0.5))), ((V)(0D))), Arr(((V)((zc_1393 + 1.1))), ((V)(0.7)), ((V)(0.9)))), GOLD_23, ((V)("metal")), ((V)(1D))));
FN_1398 = Call(ball_12, V.Undef, ((V)(0D)), ((V)((ToNum(Add(y0_1394, ((V)((bb_1396 * 2D))))) - 0.6))), ((V)(zc_1393)), ((V)(1.7)), ((V)("#f0c24a")), Lit(ref _sh[42], _ln[42], ((V)(4D)), ((V)(10D)), ((V)(1D)), ((V)("metal"))));
FL_1399 = Call(dec_24, V.Undef, ((V)("#9a6a14")), Lit(ref _sh[43], _ln[43], ((V)(0.75))));
HL_1400 = Call(dec_24, V.Undef, ((V)("#fff1b0")), Lit(ref _sh[44], _ln[44], ((V)(0.6))));
InvokeC(Arr(((V)(1D)), ((V)(2D))), "forEach", ref _mc1207[89], Fn((V _arrowThis1409, int _argc1402, V c0_1408, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
MC[] _mc1444 = _mc;
return InvokeC(Call(caps_50, V.Undef, CR_1397, c0_1408), "forEach", ref _mc1444[88], Fn((V _arrowThis1417, int _argc1410, V F_1416, V _a1413, V _a1414, V _a1415, V[] _rest1411) => {
MC[] _mc1443 = _mc;
IC[] _ic1442 = _ic;
V G_1418 = default;
G_1418 = Call(fr2_39, V.Undef, F_1416);
Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis1426, int _argc1419, V i_1425, V _a1422, V _a1423, V _a1424, V[] _rest1420) => {
MC[] _mc1430 = _mc;
IC[] _ic1431 = _ic;
double t_1427 = 0;
double r0_1428 = 0;
double r1_1429 = 0;
t_1427 = (PI_22 * (0.1 + ((0.8 * ToNum(i_1425)) / 8D)));
r0_1428 = 2.2;
r1_1429 = 9.4;
InvokeC((NumTruthy((ToNum(i_1425) % 2D)) ? HL_1400 : FL_1399), "line", ref _mc1430[84], Arr(InvokeC(G_1418, "at", ref _mc1430[82], ((V)(((FdLibm.Cos(t_1427) * r0_1428) * (SEqN(c0_1408, 1D) ? (-1D) : 1D)))), ((V)((((-bb_1396) + 1.4) + (FdLibm.Sin(t_1427) * r0_1428))))), InvokeC(G_1418, "at", ref _mc1430[83], ((V)(((FdLibm.Cos(t_1427) * r1_1429) * (SEqN(c0_1408, 1D) ? (-1D) : 1D)))), ((V)((((-bb_1396) + 1.4) + (FdLibm.Sin(t_1427) * r1_1429)))))), GetC(G_1418, "n", ref _ic1431[221]), ((V)(0.42)), ((V)(1D)));
return default;
}, 1, "", true));
InvokeC(FL_1399, "line", ref _mc1443[86], Call(rep_29, V.Undef, ((V)(13D)), Fn((V _arrowThis1439, int _argc1432, V i_1438, V _a1435, V _a1436, V _a1437, V[] _rest1433) => {
MC[] _mc1441 = _mc;
double t_1440 = 0;
t_1440 = ((PI_22 * ToNum(i_1438)) / 12D);
return InvokeC(G_1418, "at", ref _mc1441[85], ((V)((FdLibm.Cos(t_1440) * 11D))), ((V)((((-bb_1396) + 1.2) + (FdLibm.Sin(t_1440) * 8.8)))));
return default;
}, 1, "", true)), GetC(G_1418, "n", ref _ic1442[222]), ((V)(0.5)));
Call(spot_25, V.Undef, FL_1399, InvokeC(G_1418, "at", ref _mc1443[87], ((V)(0D)), ((V)(((-bb_1396) + 2D)))), GetC(G_1418, "n", ref _ic1442[223]), ((V)(1.5)), ((V)(1.1)), ((V)(0D)), ((V)(8D)));
return default;
}, 1, "", true));
}, 1, "", true));
SC_1401 = Call(dec_24, V.Undef, ((V)("#f0c24a")), Lit(ref _sh[45], _ln[45], ((V)(0.95))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1207[91], Fn((V _arrowThis1452, int _argc1445, V sg_1451, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
MC[] _mc1463 = _mc;
InvokeC(SC_1401, "line", ref _mc1463[90], Call(rep_29, V.Undef, ((V)(16D)), FnTup((V _arrowThis1460, int _argc1453, V i_1459, V _a1456, V _a1457, V _a1458, V[] _rest1454) => {
double t_1461 = 0;
double x_1462 = 0;
t_1461 = (ToNum(i_1459) / 15D);
x_1462 = (ToNum(sg_1451) * (15D + (t_1461 * 30D)));
return new Tup(((V)(x_1462)), Add(GetI(L_1392, 3), ((V)(0.08))), ((V)((zc_1393 + (FdLibm.Sin(((t_1461 * PI_22) * 2.2)) * 2.4)))));
return default;
}, 1, "", true)), Y3_37, ((V)(0.65)), ((V)(1D)));
Call(rep_29, V.Undef, ((V)(4D)), Fn((V _arrowThis1471, int _argc1464, V j_1470, V _a1467, V _a1468, V _a1469, V[] _rest1465) => {
return Call(spot_25, V.Undef, SC_1401, Arr(((V)((ToNum(sg_1451) * (19D + (ToNum(j_1470) * 7.5))))), Add(GetI(L_1392, 3), ((V)(0.1))), ((V)((zc_1393 + (NumTruthy((ToNum(j_1470) % 2D)) ? 2.6 : (-2.6)))))), Y3_37, ((V)(0.9)), ((V)(0.5)), ((V)((0.5 * ToNum(sg_1451)))), ((V)(6D)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_1182, V.Undef, GetC(rl_1382, "S", ref _ic1187[224]), Arr(CR_1397, FN_1398, SC_1401, FL_1399, HL_1400));
}
}
return default;
}, 3, "", true);
apronTex_60 = Fn((V _arrowThis1480, int _argc1472, V o_1478, V P_1479, V _a1476, V _a1477, V[] _rest1473) => {
MC[] _mc1536 = _mc;
V on_1481 = default;
V AP_1482 = default;
Tup L_1483 = default;
V R_1484 = default;
V LS_1485 = default;
V BO_1486 = default;
V SH_1487 = default;
V FA_1488 = default;
V FB_1489 = default;
V y_1490 = default;
V fr_1491 = default;
on_1481 = Call(glue_27, V.Undef, o_1478);
AP_1482 = Call(at_26, V.Undef, o_1478, Arr(((V)(0D)), ((V)(15D)), ((V)(0D))), GOLD_23);
if (!(Truthy(AP_1482))) {
return default;
}
L_1483 = CallT(bbS_38, V.Undef, AP_1482);
R_1484 = Call(R0_28, V.Undef, ((V)("ap25")));
LS_1485 = Call(dec_24, V.Undef, ((V)("#b8862a")), Lit(ref _sh[46], _ln[46], ((V)(0.32))));
BO_1486 = Call(dec_24, V.Undef, ((V)("#8a2f22")), Lit(ref _sh[47], _ln[47], ((V)(0.55))));
SH_1487 = Call(dec_24, V.Undef, ((V)("#fff1b0")), Lit(ref _sh[48], _ln[48], ((V)(0.35))));
FA_1488 = Call(dec_24, V.Undef, ((V)("#e9b94a")));
FB_1489 = Call(dec_24, V.Undef, ((V)("#b8862a")));
InvokeC(Call(sides_51, V.Undef, AP_1482, ((V)(3D))), "forEach", ref _mc1536[98], Fn((V _arrowThis1499, int _argc1492, V F_1498, V _a1495, V _a1496, V _a1497, V[] _rest1493) => {
MC[] _mc1516 = _mc;
IC[] _ic1507 = _ic;
V fl_1500 = default;
V G_1501 = default;
V P2_1502 = default;
V xs_1503 = default;
V ys_1504 = default;
double W_1505 = 0;
double H_1506 = 0;
fl_1500 = InvokeSpread(GV("Math", ref _ic1507[227]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_1498, "q", ref _ic1507[225]), 1), GetI(GetC(F_1498, "q", ref _ic1507[226]), 0))).V);
if (LtN(fl_1500, 4D)) {
return default;
}
Call(hatch_45, V.Undef, LS_1485, F_1498, ((V)(0D)), ((V)(3.6)), ((V)(0.18)), Lit(ref _sh[49], _ln[49], ((V)(0.99))));
Call(hatch_45, V.Undef, LS_1485, F_1498, ((V)((PI_22 / 2D))), ((V)(4.2)), ((V)(0.18)), Lit(ref _sh[50], _ln[50], ((V)(0.99)), ((V)(1.3))));
G_1501 = Call(fr2_39, V.Undef, F_1498);
P2_1502 = GetC(G_1501, "P", ref _ic1507[228]);
xs_1503 = InvokeC(P2_1502, "map", ref _mc1516[92], Fn((V _arrowThis1515, int _argc1508, V q_1514, V _a1511, V _a1512, V _a1513, V[] _rest1509) => {
return GetI(q_1514, 0);
}, 1, "", true));
ys_1504 = InvokeC(P2_1502, "map", ref _mc1516[93], Fn((V _arrowThis1524, int _argc1517, V q_1523, V _a1520, V _a1521, V _a1522, V[] _rest1518) => {
return GetI(q_1523, 1);
}, 1, "", true));
W_1505 = (ToNum(InvokeSpread(GV("Math", ref _ic1507[229]), "max", new ArrBuilder().Spread(xs_1503).V)) - ToNum(InvokeSpread(GV("Math", ref _ic1507[230]), "min", new ArrBuilder().Spread(xs_1503).V)));
H_1506 = (ToNum(InvokeSpread(GV("Math", ref _ic1507[231]), "max", new ArrBuilder().Spread(ys_1504).V)) - ToNum(InvokeSpread(GV("Math", ref _ic1507[232]), "min", new ArrBuilder().Spread(ys_1504).V)));
Call(rep_29, V.Undef, ((V)(Round((W_1505 / 14D)))), Fn((V _arrowThis1531, int _argc1525, V _a1527, V _a1528, V _a1529, V _a1530, V[] _rest1526) => {
MC[] _mc1534 = _mc;
IC[] _ic1535 = _ic;
double a_1532 = 0;
double b_1533 = 0;
a_1532 = (((-W_1505) / 2D) + (ToNum(Call(R_1484, V.Undef)) * W_1505));
b_1533 = ((LtN(Call(R_1484, V.Undef), 0.5) ? (-1D) : 1D) * ((H_1506 / 2D) - 0.7));
Call(spot_25, V.Undef, BO_1486, InvokeC(G_1501, "at", ref _mc1534[94], ((V)(a_1532)), ((V)(b_1533))), GetC(G_1501, "n", ref _ic1535[233]), ((V)((0.6 + (ToNum(Call(R_1484, V.Undef)) * 1.4)))), ((V)((0.35 + (ToNum(Call(R_1484, V.Undef)) * 0.3)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
InvokeC(SH_1487, "line", ref _mc1516[97], Arr(InvokeC(G_1501, "at", ref _mc1516[95], ((V)((((-W_1505) / 2D) + 1D))), ((V)(((H_1506 / 2D) - 0.6)))), InvokeC(G_1501, "at", ref _mc1516[96], ((V)(((W_1505 / 2D) - 1D))), ((V)(((H_1506 / 2D) - 0.6))))), GetC(G_1501, "n", ref _ic1507[234]), ((V)(0.3)));
return default;
}, 1, "", true));
y_1490 = L_1483.Get(2);
fr_1491 = Fn((V _arrowThis1546, int _argc1537, V P0_1543, V P1_1544, V n_1545, V _a1542, V[] _rest1538) => {
IC[] _ic1548 = _ic;
double cnt_1547 = 0;
cnt_1547 = Round((ToNum(InvokeSpread(GV("Math", ref _ic1548[235]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, P1_1544, P0_1543)).V)) / 1.15));
Call(rep_29, V.Undef, ((V)(cnt_1547)), Fn((V _arrowThis1556, int _argc1549, V i_1555, V _a1552, V _a1553, V _a1554, V[] _rest1550) => {
MC[] _mc1559 = _mc;
V p_1557 = default;
Tup lift_1558 = default;
p_1557 = Call(add_30, V.Undef, P0_1543, Call(mul_32, V.Undef, Call(sub_31, V.Undef, P1_1544, P0_1543), ((V)((ToNum(Add(i_1555, ((V)(0.5)))) / cnt_1547)))));
lift_1558 = CallT(add_30, V.Undef, p_1557, Call(mul_32, V.Undef, n_1545, ((V)(0.25))));
InvokeC((NumTruthy((ToNum(i_1555) % 2D)) ? FB_1489 : FA_1488), "line", ref _mc1559[99], Arr(Arr(lift_1558.Get(0), Add(y_1490, ((V)(0.2))), lift_1558.Get(2)), Arr(lift_1558.Get(0), ((V)((ToNum(y_1490) - 3.4))), lift_1558.Get(2))), n_1545, ((V)(0.62)));
return default;
}, 1, "", true));
return default;
}, 3, "", true);
Call(fr_1491, V.Undef, Arr(Add(L_1483.Get(0), ((V)(2D))), ((V)(0D)), L_1483.Get(5)), Arr(((V)((ToNum(L_1483.Get(1)) - 2D))), ((V)(0D)), L_1483.Get(5)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(fr_1491, V.Undef, Arr(((V)((ToNum(L_1483.Get(1)) - 2D))), ((V)(0D)), L_1483.Get(4)), Arr(Add(L_1483.Get(0), ((V)(2D))), ((V)(0D)), L_1483.Get(4)), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))));
Call(fr_1491, V.Undef, Arr(L_1483.Get(1), ((V)(0D)), ((V)((ToNum(L_1483.Get(5)) - 2D)))), Arr(L_1483.Get(1), ((V)(0D)), Add(L_1483.Get(4), ((V)(2D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(fr_1491, V.Undef, Arr(L_1483.Get(0), ((V)(0D)), Add(L_1483.Get(4), ((V)(2D)))), Arr(L_1483.Get(0), ((V)(0D)), ((V)((ToNum(L_1483.Get(5)) - 2D)))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))));
Call(on_1481, V.Undef, AP_1482, Arr(LS_1485, BO_1486, SH_1487, FA_1488, FB_1489));
return default;
}, 2, "", true);
SetC(N_21, "chester25", Fn((V _arrowThis1567, int _argc1560, V S_1566, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
MC[] _mc1570 = _mc;
IC[] _ic1590 = _ic;
V B_1568 = default;
V D_1569 = default;
B_1568 = InvokeC(N_21, "chester", ref _mc1570[100], S_1566);
D_1569 = Object_assign(NewObj(0).V, B_1568);
SetC(D_1569, "layers", InvokeC(GetC(B_1568, "layers", ref _ic1590[236]), "map", ref _mc1570[102], Fn((V _arrowThis1579, int _argc1571, V L_1577, V i_1578, V _a1575, V _a1576, V[] _rest1572) => {
return Object_assign(NewObj(0).V, L_1577, Lit(ref _sh[51], _ln[51], Fn((V _arrowThis1587, int _argc1580, V P_1586, V _a1583, V _a1584, V _a1585, V[] _rest1581) => {
MC[] _mc1589 = _mc;
V o_1588 = default;
o_1588 = InvokeC(L_1577, "build", ref _mc1589[101], P_1586);
Call(chesTex_59, V.Undef, o_1588, P_1586, i_1578);
return o_1588;
return default;
}, 1, "build", true)));
}, 2, "", true)), ref _ic1590[237]);
SetC(D_1569, "build", Fn((V _arrowThis1598, int _argc1591, V P_1597, V _a1594, V _a1595, V _a1596, V[] _rest1592) => {
MC[] _mc1600 = _mc;
IC[] _ic1601 = _ic;
V o_1599 = default;
o_1599 = InvokeC(B_1568, "build", ref _mc1600[103], P_1597);
if (Truthy(GetC(S_1566, "gold", ref _ic1601[238]))) {
Call(apronTex_60, V.Undef, o_1599, P_1597);
}
return o_1599;
return default;
}, 1, "", true), ref _ic1590[239]);
return D_1569;
return default;
}, 1, "", true), ref _ic115[240]);
CF_61 = ((V)("#26282e"));
thrTex_62 = Fn((V _arrowThis1610, int _argc1602, V o_1608, V P_1609, V _a1606, V _a1607, V[] _rest1603) => {
MC[] _mc1631 = _mc;
V on_1611 = default;
V R_1612 = default;
V B_1613 = default;
on_1611 = Call(glue_27, V.Undef, o_1608);
R_1612 = Call(R0_28, V.Undef, ((V)("th25")));
B_1613 = InvokeC(InvokeC(o_1608, "map", ref _mc1631[104], Fn((V _arrowThis1630, int _argc1623, V S_1629, V _a1626, V _a1627, V _a1628, V[] _rest1624) => {
return Lit(ref _sh[52], _ln[52], S_1629, Call(bbS_38, V.Undef, S_1629));
}, 1, "", true)), "filter", ref _mc1631[105], Fn((V _arrowThis1621, int _argc1614, V b_1620, V _a1617, V _a1618, V _a1619, V[] _rest1615) => {
IC[] _ic1622 = _ic;
return ((!(Truthy(GetC(GetC(b_1620, "S", ref _ic1622[241]), "par", ref _ic1622[242]))) && !(Truthy(GetC(GetC(b_1620, "S", ref _ic1622[243]), "emit", ref _ic1622[244])))) ? V.True : V.False);
}, 1, "", true));
InvokeC(B_1613, "forEach", ref _mc1631[121], Fn((V _arrowThis1642, int _argc1632, V _a1634, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
MC[] _mc1661 = _mc;
IC[] _ic1646 = _ic;
double w_1643 = 0;
double h_1644 = 0;
double d_1645 = 0;
V S_1639 = default;
V L_1641 = default;
if (_a1634.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a1634));
{ V _t1638 = Get(_a1634, "S");
S_1639 = _t1638; }
{ V _t1640 = Get(_a1634, "L");
L_1641 = _t1640; }
w_1643 = (ToNum(GetI(L_1641, 1)) - ToNum(GetI(L_1641, 0)));
h_1644 = (ToNum(GetI(L_1641, 3)) - ToNum(GetI(L_1641, 2)));
d_1645 = (ToNum(GetI(L_1641, 5)) - ToNum(GetI(L_1641, 4)));
if (SEq(GetC(S_1639, "col", ref _ic1646[245]), GetC(P_1609, "a", ref _ic1646[246]))) {
V T1_1647 = default;
V T2_1648 = default;
V CC_1649 = default;
V fc_1650 = default;
SetC(S_1639, "col", CF_61, ref _ic1646[247]);
SetC(S_1639, "mat", ((V)("pl")), ref _ic1646[248]);
SetC(S_1639, "shine", ((V)(1D)), ref _ic1646[249]);
SetC(S_1639, "soft", ((V)(0D)), ref _ic1646[250]);
T1_1647 = Call(dec_24, V.Undef, ((V)("#4a4e57")), Lit(ref _sh[53], _ln[53], ((V)(0.55))));
T2_1648 = Call(dec_24, V.Undef, ((V)("#0d0e11")), Lit(ref _sh[54], _ln[54], ((V)(0.6))));
CC_1649 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[55], _ln[55], ((V)(0.22))));
InvokeC(GetC(S_1639, "faces", ref _ic1646[252]), "forEach", ref _mc1661[106], Fn((V _arrowThis1658, int _argc1651, V F_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
IC[] _ic1660 = _ic;
V G_1659 = default;
G_1659 = Call(fr2_39, V.Undef, F_1657);
if ((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_1659, "P", ref _ic1660[251])))) < 4D)) {
return default;
}
Call(hatch_45, V.Undef, T1_1647, F_1657, ((V)((PI_22 / 4D))), ((V)(1.7)), ((V)(0.4)), Lit(ref _sh[56], _ln[56], ((V)(0.98))));
Call(hatch_45, V.Undef, T2_1648, F_1657, ((V)(((-PI_22) / 4D))), ((V)(1.7)), ((V)(0.4)), Lit(ref _sh[57], _ln[57], ((V)(0.98)), ((V)(0.85))));
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_1639, ((V)(4D))), "forEach", ref _mc1661[109], Fn((V _arrowThis1669, int _argc1662, V F_1668, V _a1665, V _a1666, V _a1667, V[] _rest1663) => {
IC[] _ic1670 = _ic;
if ((GtN(GetI(GetC(F_1668, "n", ref _ic1670[253]), 1), 0.25) || ((System.Math.Abs(ToNum(GetI(GetC(F_1668, "n", ref _ic1670[254]), 2))) > 0.8) && LtN(Call(R_1612, V.Undef), 0.5)))) {
Call(wavy_46, V.Undef, CC_1649, F_1668, FnTup((V _arrowThis1679, int _argc1671, V t_1677, V G_1678, V _a1675, V _a1676, V[] _rest1672) => {
MC[] _mc1693 = _mc;
IC[] _ic1692 = _ic;
V xs_1680 = default;
V ys_1681 = default;
double W_1682 = 0;
double H_1683 = 0;
xs_1680 = InvokeC(GetC(G_1678, "P", ref _ic1692[255]), "map", ref _mc1693[107], Fn((V _arrowThis1691, int _argc1684, V q_1690, V _a1687, V _a1688, V _a1689, V[] _rest1685) => {
return GetI(q_1690, 0);
}, 1, "", true));
ys_1681 = InvokeC(GetC(G_1678, "P", ref _ic1692[256]), "map", ref _mc1693[108], Fn((V _arrowThis1701, int _argc1694, V q_1700, V _a1697, V _a1698, V _a1699, V[] _rest1695) => {
return GetI(q_1700, 1);
}, 1, "", true));
W_1682 = (ToNum(InvokeSpread(GV("Math", ref _ic1692[257]), "max", new ArrBuilder().Spread(xs_1680).V)) - ToNum(InvokeSpread(GV("Math", ref _ic1692[258]), "min", new ArrBuilder().Spread(xs_1680).V)));
H_1683 = (ToNum(InvokeSpread(GV("Math", ref _ic1692[259]), "max", new ArrBuilder().Spread(ys_1681).V)) - ToNum(InvokeSpread(GV("Math", ref _ic1692[260]), "min", new ArrBuilder().Spread(ys_1681).V)));
return new Tup(((V)((((-W_1682) / 2D) + (W_1682 * ToNum(t_1677))))), ((V)((H_1683 * 0.25))));
return default;
}, 2, "", true), ((V)(6D)), ((V)(0.9)), ((V)(1D)));
}
return default;
}, 1, "", true));
Call(on_1611, V.Undef, S_1639, Arr(T1_1647, T2_1648, CC_1649));
fc_1650 = InvokeC(Call(caps_50, V.Undef, S_1639, ((V)(2D))), "filter", ref _mc1661[110], Fn((V _arrowThis1709, int _argc1702, V F_1708, V _a1705, V _a1706, V _a1707, V[] _rest1703) => {
IC[] _ic1710 = _ic;
return (GtN(GetI(GetC(F_1708, "n", ref _ic1710[261]), 2), 0.9) ? V.True : V.False);
}, 1, "", true));
if (Truthy((GetLen(fc_1650) is var _t1711 && !Truthy(_t1711) ? _t1711 : (GtN(GetI(L_1641, 2), 40D) ? V.True : V.False)))) {
V LD_1712 = default;
LD_1712 = Call(dec_24, V.Undef, ((V)("#5fe6ff")), Lit(ref _sh[58], _ln[58], ((V)(1D))));
InvokeC(fc_1650, "forEach", ref _mc1661[111], Fn((V _arrowThis1720, int _argc1713, V F_1719, V _a1716, V _a1717, V _a1718, V[] _rest1714) => {
return Call(outline_47, V.Undef, LD_1712, F_1719, ((V)(0.9)), ((V)(0.55)));
}, 1, "", true));
if ((h_1644 > 20D)) {
V GR_1721 = default;
V GD_1722 = default;
GR_1721 = Call(dec_24, V.Undef, ((V)("#0a0b0d")));
GD_1722 = Call(dec_24, V.Undef, ((V)("#6d7380")), Lit(ref _sh[59], _ln[59], ((V)(0.8))));
InvokeC(fc_1650, "forEach", ref _mc1661[115], Fn((V _arrowThis1730, int _argc1723, V F_1729, V _a1726, V _a1727, V _a1728, V[] _rest1724) => {
MC[] _mc1743 = _mc;
IC[] _ic1742 = _ic;
V G_1731 = default;
G_1731 = Call(fr2_39, V.Undef, F_1729);
InvokeC(GR_1721, "poly", ref _mc1743[113], Call(rep_29, V.Undef, ((V)(16D)), Fn((V _arrowThis1739, int _argc1732, V i_1738, V _a1735, V _a1736, V _a1737, V[] _rest1733) => {
MC[] _mc1741 = _mc;
double a_1740 = 0;
a_1740 = (((ToNum(i_1738) / 16D) * 2D) * PI_22);
return InvokeC(G_1731, "at", ref _mc1741[112], ((V)((FdLibm.Cos(a_1740) * 5.2))), ((V)((2D + (FdLibm.Sin(a_1740) * 5.2)))));
return default;
}, 1, "", true)), GetC(G_1731, "n", ref _ic1742[262]));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis1751, int _argc1744, V i_1750, V _a1747, V _a1748, V _a1749, V[] _rest1745) => {
return Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis1759, int _argc1752, V j_1758, V _a1755, V _a1756, V _a1757, V[] _rest1753) => {
MC[] _mc1762 = _mc;
IC[] _ic1763 = _ic;
double a_1760 = 0;
double b_1761 = 0;
a_1760 = ((-4D) + (ToNum(i_1750) * 2D));
b_1761 = ((-2D) + (ToNum(j_1758) * 2D));
if ((((a_1760 * a_1760) + (b_1761 * b_1761)) < 19D)) {
Call(spot_25, V.Undef, GD_1722, InvokeC(G_1731, "at", ref _mc1762[114], ((V)(a_1760)), ((V)((2D + b_1761)))), GetC(G_1731, "n", ref _ic1763[263]), ((V)(0.38)), ((V)(0.38)), ((V)(0D)), ((V)(5D)));
}
return default;
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_1611, V.Undef, S_1639, Arr(GR_1721, GD_1722));
}
Call(on_1611, V.Undef, S_1639, Arr(LD_1712));
}
if (((w_1643 > 50D) && (h_1644 > 40D))) {
V EM_1764 = default;
EM_1764 = Call(dec_24, V.Undef, ((V)("#5fe6ff")), Lit(ref _sh[60], _ln[60], ((V)(1D))));
InvokeC(Call(caps_50, V.Undef, S_1639, ((V)(1D))), "forEach", ref _mc1661[119], Fn((V _arrowThis1772, int _argc1765, V F_1771, V _a1768, V _a1769, V _a1770, V[] _rest1766) => {
MC[] _mc1787 = _mc;
IC[] _ic1776 = _ic;
V G_1773 = default;
V Q_1774 = default;
double yy_1775 = 0;
if (GtN(GetI(GetC(F_1771, "n", ref _ic1776[264]), 2), (-0.9))) {
return default;
}
G_1773 = Call(fr2_39, V.Undef, F_1771);
Q_1774 = Fn((V _arrowThis1785, int _argc1777, V a_1783, V b_1784, V _a1781, V _a1782, V[] _rest1778) => {
MC[] _mc1786 = _mc;
return InvokeC(G_1773, "at", ref _mc1786[116], a_1783, b_1784);
}, 2, "", true);
yy_1775 = 6D;
InvokeC(EM_1764, "line", ref _mc1787[117], Arr(Call(Q_1774, V.Undef, ((V)((-9D))), ((V)((yy_1775 - 4D)))), Call(Q_1774, V.Undef, ((V)(0D)), ((V)((yy_1775 + 4D)))), Call(Q_1774, V.Undef, ((V)(9D)), ((V)((yy_1775 - 4D))))), GetC(G_1773, "n", ref _ic1776[265]), ((V)(0.9)));
InvokeC(EM_1764, "line", ref _mc1787[118], Arr(Call(Q_1774, V.Undef, ((V)((-6D))), ((V)((yy_1775 - 8D)))), Call(Q_1774, V.Undef, ((V)(0D)), ((V)((yy_1775 - 2.5)))), Call(Q_1774, V.Undef, ((V)(6D)), ((V)((yy_1775 - 8D))))), GetC(G_1773, "n", ref _ic1776[266]), ((V)(0.7)));
Call(spot_25, V.Undef, EM_1764, Call(Q_1774, V.Undef, ((V)(0D)), ((V)((yy_1775 + 7D)))), GetC(G_1773, "n", ref _ic1776[267]), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(8D)));
return default;
}, 1, "", true));
Call(on_1611, V.Undef, S_1639, Arr(EM_1764));
}
return default;
}
if (SEq(GetC(S_1639, "col", ref _ic1646[268]), GetC(P_1609, "aL", ref _ic1646[269]))) {
V QD_1788 = default;
V QL_1789 = default;
V PF_1790 = default;
V WL_1791 = default;
double nr_1792 = 0;
SetC(S_1639, "mat", ((V)("lea")), ref _ic1646[270]);
QD_1788 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_1639, "col", ref _ic1646[271]), ((V)(0.7))), Lit(ref _sh[61], _ln[61], ((V)(0.6))));
QL_1789 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_1639, "col", ref _ic1646[272]), ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[62], _ln[62], ((V)(0.4))));
PF_1790 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_1639, "col", ref _ic1646[273]), ((V)(0.55))), Lit(ref _sh[63], _ln[63], ((V)(0.7))));
WL_1791 = Call(dec_24, V.Undef, ((V)("#d5dde2")), Lit(ref _sh[64], _ln[64], ((V)(0.8))));
InvokeC(Call(caps_50, V.Undef, S_1639, ((V)(2D))), "forEach", ref _mc1661[120], Fn((V _arrowThis1800, int _argc1793, V F_1799, V _a1796, V _a1797, V _a1798, V[] _rest1794) => {
Call(hatch_45, V.Undef, QD_1788, F_1799, ((V)((PI_22 / 4D))), ((V)(5.5)), ((V)(0.5)), Lit(ref _sh[65], _ln[65], ((V)(0.9))));
Call(hatch_45, V.Undef, QD_1788, F_1799, ((V)(((-PI_22) / 4D))), ((V)(5.5)), ((V)(0.5)), Lit(ref _sh[66], _ln[66], ((V)(0.9))));
Call(hatch_45, V.Undef, QL_1789, F_1799, ((V)((PI_22 / 4D))), ((V)(5.5)), ((V)(0.18)), Lit(ref _sh[67], _ln[67], ((V)(0.9)), ((V)(0.5))));
Call(hatch_45, V.Undef, QL_1789, F_1799, ((V)(((-PI_22) / 4D))), ((V)(5.5)), ((V)(0.18)), Lit(ref _sh[68], _ln[68], ((V)(0.9)), ((V)(0.5))));
Call(dots_48, V.Undef, PF_1790, F_1799, ((V)(1.9)), ((V)(0.24)), Lit(ref _sh[69], _ln[69], ((V)(0.82)), ((V)(1D)), ((V)(5D))));
return default;
}, 1, "", true));
nr_1792 = ((h_1644 < 22D) ? 6D : 5D);
if (((ToNum(GetLen(GetC(S_1639, "pts", ref _ic1646[274]))) % nr_1792) == 0D)) {
Call(ringL_49, V.Undef, WL_1791, S_1639, ((V)((nr_1792 - 2D))), ((V)(nr_1792)), ((V)(0.35)), ((V)(((nr_1792 == 6D) ? 0.6 : 0D))));
}
Call(on_1611, V.Undef, S_1639, Arr(QD_1788, QL_1789, PF_1790, WL_1791));
return default;
}
if (SEq(GetC(S_1639, "col", ref _ic1646[275]), GetC(P_1609, "aD", ref _ic1646[276]))) {
SetC(S_1639, "col", ((V)("#1b1d22")), ref _ic1646[277]);
SetC(S_1639, "mat", ((V)("pl")), ref _ic1646[278]);
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
gyro_63 = Fn((V _arrowThis1815, int _argc1801, V c_1807, V R_1808, V y_1809, V zc_1810, V[] _rest1802) => {
MC[] _mc1848 = _mc;
IC[] _ic1826 = _ic;
V p_1816 = default;
double m_1817 = 0;
V Q_1818 = default;
V cy_1819 = default;
V runs_1820 = default;
V cur_1821 = default;
V kind_1822 = default;
V mk_1823 = default;
V xs_1824 = default;
V ys_1825 = default;
V col_1811 = default;
V dur_1812 = default;
V rev_1813 = default;
V tilt_1814 = default;
col_1811 = (_argc1801 > 4 ? _rest1802[0] : V.Undef);
dur_1812 = (_argc1801 > 5 ? _rest1802[1] : V.Undef);
rev_1813 = (_argc1801 > 6 ? _rest1802[2] : V.Undef);
tilt_1814 = (_argc1801 > 7 ? _rest1802[3] : V.Undef);
p_1816 = GetC(c_1807, "p", ref _ic1826[279]);
m_1817 = 56D;
Q_1818 = Call(rep_29, V.Undef, ((V)((m_1817 + 1D))), Fn((V _arrowThis1834, int _argc1827, V i_1833, V _a1830, V _a1831, V _a1832, V[] _rest1828) => {
double t_1835 = 0;
t_1835 = (((ToNum(i_1833) / m_1817) * 2D) * PI_22);
return Call(p_1816, V.Undef, ((V)((FdLibm.Cos(t_1835) * ToNum(R_1808)))), Add(Add(y_1809, ((V)((FdLibm.Sin((t_1835 * 2D)) * 0D)))), ((V)((FdLibm.Sin(t_1835) * ToNum((tilt_1814 is var _t1836 && Truthy(_t1836) ? _t1836 : ((V)(0D)))))))), Add(zc_1810, ((V)((FdLibm.Sin(t_1835) * ToNum(R_1808))))));
return default;
}, 1, "", true));
cy_1819 = CallT(p_1816, V.Undef, ((V)(0D)), y_1809, zc_1810).Get(1);
runs_1820 = Lit(ref _sh[70], _ln[70], Arr(), Arr());
cur_1821 = V.Null;
kind_1822 = V.Null;
InvokeC(Q_1818, "forEach", ref _mc1848[124], Fn((V _arrowThis1844, int _argc1837, V q_1843, V _a1840, V _a1841, V _a1842, V[] _rest1838) => {
MC[] _mc1847 = _mc;
V k_1845 = default;
k_1845 = ((V)((Lt(GetI(q_1843, 1), cy_1819) ? "b" : "f")));
if (!SEq(k_1845, kind_1822)) {
if (Truthy((cur_1821 is var _t1846 && !Truthy(_t1846) ? _t1846 : (GtN(GetLen(cur_1821), 1D) ? V.True : V.False)))) {
PushC(GetK(runs_1820, kind_1822), ref _mc1847[122], cur_1821);
}
cur_1821 = (Truthy(cur_1821) ? Arr(GetIdx(cur_1821, (ToNum(GetLen(cur_1821)) - 1D))) : Arr());
kind_1822 = k_1845;
}
PushC(cur_1821, ref _mc1847[123], q_1843);
return default;
}, 1, "", true));
if (Truthy((cur_1821 is var _t1849 && !Truthy(_t1849) ? _t1849 : (GtN(GetLen(cur_1821), 1D) ? V.True : V.False)))) {
PushC(GetK(runs_1820, kind_1822), ref _mc1848[125], cur_1821);
}
mk_1823 = Fn((V _arrowThis1858, int _argc1850, V L_1856, V op_1857, V _a1854, V _a1855, V[] _rest1851) => {
MC[] _mc1878 = _mc;
return InvokeC(InvokeC(L_1856, "map", ref _mc1878[128], Fn((V _arrowThis1866, int _argc1859, V P_1865, V _a1862, V _a1863, V _a1864, V[] _rest1860) => {
MC[] _mc1876 = _mc;
IC[] _ic1877 = _ic;
V d_1867 = default;
d_1867 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_1865, "map", ref _mc1876[126], Fn((V _arrowThis1875, int _argc1868, V q_1874, V _a1871, V _a1872, V _a1873, V[] _rest1869) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(q_1874, 0))).S(" ").V(Call(f1_20, V.Undef, GetI(q_1874, 1))).End()));
}, 1, "", true)), "join", ref _mc1876[127], ((V)("L")))).End()));
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_1867).S("\" fill=\"none\" stroke=\"#0d0f14\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1807, "k", ref _ic1877[280])) * 1.5))))).S("\" stroke-linecap=\"round\" opacity=\"").N((ToNum(op_1857) * 0.55)).S("\"/><path d=\"").V(d_1867).S("\" fill=\"none\" stroke=\"").V(col_1811).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1807, "k", ref _ic1877[281])) * 0.6))))).S("\" stroke-linecap=\"round\" opacity=\"").N((ToNum(op_1857) * 0.6)).S("\"/><path d=\"").V(d_1867).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1807, "k", ref _ic1877[282])) * 0.75))))).S("\" stroke-linecap=\"round\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1807, "k", ref _ic1877[283])) * 1.6))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(c_1807, "k", ref _ic1877[284])) * 10.4))))).S("\" opacity=\"").V(op_1857).S("\"><animate attributeName=\"stroke-dashoffset\" values=\"0;").V(Call(f1_20, V.Undef, ((V)((((Truthy(rev_1813) ? 1D : (-1D)) * ToNum(GetC(c_1807, "k", ref _ic1877[285]))) * 36D))))).S("\" dur=\"").V(dur_1812).S("s\" repeatCount=\"indefinite\"/></path>").End()));
return default;
}, 1, "", true)), "join", ref _mc1878[129], ((V)("")));
}, 2, "", true);
xs_1824 = InvokeC(Q_1818, "map", ref _mc1848[130], Fn((V _arrowThis1886, int _argc1879, V q_1885, V _a1882, V _a1883, V _a1884, V[] _rest1880) => {
return GetI(q_1885, 0);
}, 1, "", true));
ys_1825 = InvokeC(Q_1818, "map", ref _mc1848[131], Fn((V _arrowThis1894, int _argc1887, V q_1893, V _a1890, V _a1891, V _a1892, V[] _rest1888) => {
return GetI(q_1893, 1);
}, 1, "", true));
return Lit(ref _sh[71], _ln[71], Call(mk_1823, V.Undef, GetC(runs_1820, "b", ref _ic1826[286]), ((V)(0.55))), Call(mk_1823, V.Undef, GetC(runs_1820, "f", ref _ic1826[287]), ((V)(0.95))), Arr(((V)((ToNum(InvokeSpread(GV("Math", ref _ic1826[288]), "min", new ArrBuilder().Spread(xs_1824).V)) - 3D))), ((V)((ToNum(InvokeSpread(GV("Math", ref _ic1826[289]), "min", new ArrBuilder().Spread(ys_1825).V)) - 3D))), Add(InvokeSpread(GV("Math", ref _ic1826[290]), "max", new ArrBuilder().Spread(xs_1824).V), ((V)(3D))), Add(InvokeSpread(GV("Math", ref _ic1826[291]), "max", new ArrBuilder().Spread(ys_1825).V), ((V)(3D)))));
return default;
}, 8, "", true);
mvPts_64 = Fn((V _arrowThis1903, int _argc1895, V S_1901, V f_1902, V _a1899, V _a1900, V[] _rest1896) => {
MC[] _mc1916 = _mc;
IC[] _ic1905 = _ic;
V seen_1904 = default;
seen_1904 = New(GV("Set", ref _ic1905[292]));
InvokeC(GetC(S_1901, "pts", ref _ic1905[293]), "forEach", ref _mc1916[134], Fn((V _arrowThis1913, int _argc1906, V p_1912, V _a1909, V _a1910, V _a1911, V[] _rest1907) => {
MC[] _mc1915 = _mc;
Tup q_1914 = default;
if (Truthy(InvokeC(seen_1904, "has", ref _mc1915[132], p_1912))) {
return default;
}
InvokeC(seen_1904, "add", ref _mc1915[133], p_1912);
q_1914 = CallT(f_1902, V.Undef, p_1912);
SetIdx(p_1912, 0D, q_1914.Get(0));
SetIdx(p_1912, 1D, q_1914.Get(1));
SetIdx(p_1912, 2D, q_1914.Get(2));
return default;
}, 1, "", true));
return default;
}, 2, "", true);
thrFix_65 = Fn((V _arrowThis1925, int _argc1917, V o_1923, V P_1924, V _a1921, V _a1922, V[] _rest1918) => {
MC[] _mc1937 = _mc;
IC[] _ic1962 = _ic;
V B_1926 = default;
V bc_1927 = default;
V st_1928 = default;
B_1926 = InvokeC(o_1923, "map", ref _mc1937[135], Fn((V _arrowThis1936, int _argc1929, V S_1935, V _a1932, V _a1933, V _a1934, V[] _rest1930) => {
return Lit(ref _sh[72], _ln[72], S_1935, Call(bbS_38, V.Undef, S_1935));
}, 1, "", true));
bc_1927 = InvokeC(B_1926, "find", ref _mc1937[136], Fn((V _arrowThis1945, int _argc1938, V b_1944, V _a1941, V _a1942, V _a1943, V[] _rest1939) => {
IC[] _ic1946 = _ic;
return (((SEq(GetC(GetC(b_1944, "S", ref _ic1946[294]), "col", ref _ic1946[295]), GetC(P_1924, "aL", ref _ic1946[296])) && LtN(GetI(GetC(b_1944, "L", ref _ic1946[297]), 5), 0D)) && ((ToNum(GetI(GetC(b_1944, "L", ref _ic1946[298]), 3)) - ToNum(GetI(GetC(b_1944, "L", ref _ic1946[299]), 2))) > 30D)) ? V.True : V.False);
}, 1, "", true));
st_1928 = InvokeC(B_1926, "find", ref _mc1937[137], Fn((V _arrowThis1954, int _argc1947, V b_1953, V _a1950, V _a1951, V _a1952, V[] _rest1948) => {
IC[] _ic1955 = _ic;
return ((SEq(GetC(GetC(b_1953, "S", ref _ic1955[300]), "col", ref _ic1955[301]), GetC(P_1924, "aL", ref _ic1955[302])) && GtN(GetI(GetC(b_1953, "L", ref _ic1955[303]), 5), 15D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(bc_1927)) {
V L_1956 = default;
V z0_1957 = default;
double zt_1958 = 0;
double kz_1959 = 0;
double kx_1960 = 0;
double cx_1961 = 0;
L_1956 = GetC(bc_1927, "L", ref _ic1962[304]);
z0_1957 = GetI(L_1956, 4);
zt_1958 = Min(ToNum(GetI(L_1956, 5)), (ToNum((Truthy(st_1928) ? GetI(GetC(st_1928, "L", ref _ic1962[305]), 4) : GetI(L_1956, 5))) - 0.3));
kz_1959 = ((zt_1958 - ToNum(z0_1957)) / (ToNum(GetI(L_1956, 5)) - ToNum(GetI(L_1956, 4))));
kx_1960 = (26.6 / Max(26.6, ((ToNum(GetI(L_1956, 1)) - ToNum(GetI(L_1956, 0))) / 2D)));
cx_1961 = (ToNum(Add(GetI(L_1956, 0), GetI(L_1956, 1))) / 2D);
Call(mvPts_64, V.Undef, GetC(bc_1927, "S", ref _ic1962[306]), FnTup((V _arrowThis1970, int _argc1963, V p_1969, V _a1966, V _a1967, V _a1968, V[] _rest1964) => {
return new Tup(((V)((cx_1961 + ((ToNum(GetI(p_1969, 0)) - cx_1961) * kx_1960)))), GetI(p_1969, 1), Add(z0_1957, ((V)(((ToNum(GetI(p_1969, 2)) - ToNum(z0_1957)) * kz_1959)))));
}, 1, "", true));
}
if (Truthy(st_1928)) {
V L_1971 = default;
double cx_1972 = 0;
double kx_1973 = 0;
L_1971 = GetC(st_1928, "L", ref _ic1962[307]);
cx_1972 = (ToNum(Add(GetI(L_1971, 0), GetI(L_1971, 1))) / 2D);
kx_1973 = (26.4 / Max(26.4, ((ToNum(GetI(L_1971, 1)) - ToNum(GetI(L_1971, 0))) / 2D)));
Call(mvPts_64, V.Undef, GetC(st_1928, "S", ref _ic1962[308]), FnTup((V _arrowThis1981, int _argc1974, V p_1980, V _a1977, V _a1978, V _a1979, V[] _rest1975) => {
return new Tup(((V)((cx_1972 + ((ToNum(GetI(p_1980, 0)) - cx_1972) * kx_1973)))), GetI(p_1980, 1), GetI(p_1980, 2));
}, 1, "", true));
}
return default;
}, 2, "", true);
thrGlue_66 = Fn((V _arrowThis1990, int _argc1982, V o_1988, V P_1989, V _a1986, V _a1987, V[] _rest1983) => {
MC[] _mc2009 = _mc;
V B_1991 = default;
B_1991 = InvokeC(InvokeC(o_1988, "map", ref _mc2009[138], Fn((V _arrowThis2008, int _argc2001, V S_2007, V _a2004, V _a2005, V _a2006, V[] _rest2002) => {
return Lit(ref _sh[73], _ln[73], S_2007, Call(bbS_38, V.Undef, S_2007));
}, 1, "", true)), "filter", ref _mc2009[139], Fn((V _arrowThis1999, int _argc1992, V b_1998, V _a1995, V _a1996, V _a1997, V[] _rest1993) => {
IC[] _ic2000 = _ic;
return (!(Truthy(GetC(GetC(b_1998, "S", ref _ic2000[309]), "par", ref _ic2000[310]))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(B_1991, "filter", ref _mc2009[141], Fn((V _arrowThis2037, int _argc2030, V b_2036, V _a2033, V _a2034, V _a2035, V[] _rest2031) => {
IC[] _ic2038 = _ic;
return (((SEq(GetC(GetC(b_2036, "S", ref _ic2038[322]), "col", ref _ic2038[323]), CF_61) && GtN(GetI(GetC(b_2036, "L", ref _ic2038[324]), 2), 65D)) && ((ToNum(GetI(GetC(b_2036, "L", ref _ic2038[325]), 1)) - ToNum(GetI(GetC(b_2036, "L", ref _ic2038[326]), 0))) < 26D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc2009[142], Fn((V _arrowThis2017, int _argc2010, V w_2016, V _a2013, V _a2014, V _a2015, V[] _rest2011) => {
MC[] _mc2028 = _mc;
IC[] _ic2029 = _ic;
V r_2018 = default;
r_2018 = InvokeC(B_1991, "find", ref _mc2028[140], Fn((V _arrowThis2026, int _argc2019, V b_2025, V _a2022, V _a2023, V _a2024, V[] _rest2020) => {
IC[] _ic2027 = _ic;
return ((((!SEq(b_2025, w_2016) && SEq(GetC(GetC(b_2025, "S", ref _ic2027[311]), "col", ref _ic2027[312]), CF_61)) && (System.Math.Abs((ToNum(GetI(GetC(b_2025, "L", ref _ic2027[313]), 3)) - ToNum(GetI(GetC(w_2016, "L", ref _ic2027[314]), 2)))) < 1.5)) && (Sign(ToNum(Add(GetI(GetC(b_2025, "L", ref _ic2027[315]), 0), GetI(GetC(b_2025, "L", ref _ic2027[316]), 1)))) == Sign(ToNum(Add(GetI(GetC(w_2016, "L", ref _ic2027[317]), 0), GetI(GetC(w_2016, "L", ref _ic2027[318]), 1)))))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(r_2018)) {
SetC(GetC(w_2016, "S", ref _ic2029[320]), "par", GetC(r_2018, "S", ref _ic2029[319]), ref _ic2029[321]);
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
SetC(N_21, "throne25", Fn((V _arrowThis2046, int _argc2039, V S_2045, V _a2042, V _a2043, V _a2044, V[] _rest2040) => {
MC[] _mc2050 = _mc;
IC[] _ic2061 = _ic;
V B_2047 = default;
V D_2048 = default;
double by_2049 = 0;
B_2047 = InvokeC(N_21, "rsofa", ref _mc2050[143], Object_assign(NewObj(0).V, S_2045, Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(1D)))));
D_2048 = Object_assign(NewObj(0).V, B_2047);
by_2049 = 23D;
SetC(D_2048, "build", Fn((V _arrowThis2058, int _argc2051, V P_2057, V _a2054, V _a2055, V _a2056, V[] _rest2052) => {
MC[] _mc2060 = _mc;
V o_2059 = default;
o_2059 = InvokeC(B_2047, "build", ref _mc2060[144], P_2057);
Call(thrFix_65, V.Undef, o_2059, P_2057);
Call(thrTex_62, V.Undef, o_2059, P_2057);
Call(thrGlue_66, V.Undef, o_2059, P_2057);
return o_2059;
return default;
}, 1, "", true), ref _ic2061[327]);
SetC(D_2048, "layers", InvokeC(Call(splitL_54, V.Undef, B_2047), "map", ref _mc2050[146], Fn((V _arrowThis2069, int _argc2062, V L_2068, V _a2065, V _a2066, V _a2067, V[] _rest2063) => {
return Object_assign(NewObj(0).V, L_2068, Lit(ref _sh[75], _ln[75], Fn((V _arrowThis2077, int _argc2070, V P_2076, V _a2073, V _a2074, V _a2075, V[] _rest2071) => {
MC[] _mc2079 = _mc;
V o_2078 = default;
o_2078 = InvokeC(L_2068, "build", ref _mc2079[145], P_2076);
Call(thrFix_65, V.Undef, o_2078, P_2076);
Call(thrTex_62, V.Undef, o_2078, P_2076);
Call(thrGlue_66, V.Undef, o_2078, P_2076);
return o_2078;
return default;
}, 1, "build", true)));
}, 1, "", true)), ref _ic2061[328]);
SetC(D_2048, "fx", Fn((V _arrowThis2087, int _argc2080, V c_2086, V _a2083, V _a2084, V _a2085, V[] _rest2081) => {
IC[] _ic2091 = _ic;
V A_2088 = default;
V G1_2089 = default;
V G2_2090 = default;
A_2088 = Call(padFx_53, V.Undef, c_2086, ((V)((ToNum(GetC(D_2048, "w", ref _ic2091[329])) * 0.55))), ((V)((ToNum(GetC(D_2048, "d", ref _ic2091[330])) * 0.42))), ((V)((by_2049 - 8D))), ((V)("th25")), ((V)("#5fe6ff")));
G1_2089 = Call(gyro_63, V.Undef, c_2086, ((V)((ToNum(GetC(D_2048, "w", ref _ic2091[331])) * 0.62))), ((V)((by_2049 + 22D))), ((V)(0D)), ((V)("#5fe6ff")), ((V)(2.2)), ((V)(0D)), ((V)(4D)));
G2_2090 = Call(gyro_63, V.Undef, c_2086, ((V)((ToNum(GetC(D_2048, "w", ref _ic2091[332])) * 0.54))), ((V)((by_2049 + 46D))), ((V)((-6D))), ((V)("#d5dde2")), ((V)(3.1)), ((V)(1D)), ((V)((-5D))));
return Lit(ref _sh[76], _ln[76], GetC(A_2088, "defs", ref _ic2091[333]), GetC(A_2088, "svg", ref _ic2091[334]), Add(GetC(G1_2089, "back", ref _ic2091[335]), GetC(G2_2090, "back", ref _ic2091[336])), Add(GetC(G1_2089, "front", ref _ic2091[337]), GetC(G2_2090, "front", ref _ic2091[338])), Call(mergeBB_55, V.Undef, Call(mergeBB_55, V.Undef, GetC(A_2088, "bb", ref _ic2091[339]), GetC(G1_2089, "bb", ref _ic2091[340])), GetC(G2_2090, "bb", ref _ic2091[341])));
return default;
}, 1, "", true), ref _ic2061[342]);
return D_2048;
return default;
}, 1, "", true), ref _ic115[343]);
grain_67 = Fn((V _arrowThis2104, int _argc2092, V D1_2098, V D2_2099, V F_2100, V R_2101, V[] _rest2093) => {
MC[] _mc2125 = _mc;
IC[] _ic2124 = _ic;
V G_2105 = default;
double best_2106 = 0;
double th_2107 = 0;
Tup dir_2108 = default;
Tup m_2109 = default;
V E_2110 = default;
double n_2111 = 0;
V sp_2102 = default;
V KN_2103 = default;
sp_2102 = (_argc2092 > 4 ? _rest2093[0] : V.Undef);
KN_2103 = (_argc2092 > 5 ? _rest2093[1] : V.Undef);
G_2105 = Call(fr2_39, V.Undef, F_2100);
best_2106 = 0D;
th_2107 = 0D;
InvokeC(GetC(G_2105, "P", ref _ic2124[346]), "forEach", ref _mc2125[147], Fn((V _arrowThis2120, int _argc2112, V p_2118, V i_2119, V _a2116, V _a2117, V[] _rest2113) => {
IC[] _ic2123 = _ic;
V q_2121 = default;
double L_2122 = 0;
q_2121 = GetIdx(GetC(G_2105, "P", ref _ic2123[344]), (ToNum(Add(i_2119, ((V)(1D)))) % ToNum(GetLen(GetC(G_2105, "P", ref _ic2123[345])))));
L_2122 = Hypot((ToNum(GetI(q_2121, 0)) - ToNum(GetI(p_2118, 0))), (ToNum(GetI(q_2121, 1)) - ToNum(GetI(p_2118, 1))));
if ((L_2122 > best_2106)) {
best_2106 = L_2122;
th_2107 = FdLibm.Atan2((ToNum(GetI(q_2121, 1)) - ToNum(GetI(p_2118, 1))), (ToNum(GetI(q_2121, 0)) - ToNum(GetI(p_2118, 0))));
}
return default;
}, 2, "", true));
dir_2108 = new Tup(((V)(FdLibm.Cos(th_2107))), ((V)(FdLibm.Sin(th_2107))));
m_2109 = new Tup(((V)((-ToNum(dir_2108.Get(1))))), dir_2108.Get(0));
E_2110 = Call(ext2_44, V.Undef, GetC(G_2105, "P", ref _ic2124[347]));
n_2111 = Max(1D, System.Math.Floor(((2D * ToNum(E_2110)) / ToNum(sp_2102))));
Call(rep_29, V.Undef, ((V)(n_2111)), Fn((V _arrowThis2133, int _argc2126, V k_2132, V _a2129, V _a2130, V _a2131, V[] _rest2127) => {
double s_2134 = 0;
double ph_2135 = 0;
double amp_2136 = 0;
s_2134 = (((-ToNum(E_2110)) + (ToNum(Add(k_2132, ((V)(0.5)))) * ToNum(sp_2102))) + (((ToNum(Call(R_2101, V.Undef)) - 0.5) * ToNum(sp_2102)) * 0.5));
ph_2135 = (ToNum(Call(R_2101, V.Undef)) * 6D);
amp_2136 = (0.2 + (ToNum(Call(R_2101, V.Undef)) * 0.5));
Call(wavy_46, V.Undef, (NumTruthy((ToNum(k_2132) % 2D)) ? D2_2099 : D1_2098), F_2100, FnTup((V _arrowThis2144, int _argc2137, V t_2143, V _a2140, V _a2141, V _a2142, V[] _rest2138) => {
double u_2145 = 0;
double off_2146 = 0;
u_2145 = ((-ToNum(E_2110)) + ((2D * ToNum(E_2110)) * ToNum(t_2143)));
off_2146 = ((s_2134 + (amp_2136 * FdLibm.Sin(((u_2145 * 0.12) + ph_2135)))) + (0.25 * FdLibm.Sin(((u_2145 * 0.41) + (ph_2135 * 2D)))));
return new Tup(((V)(((ToNum(dir_2108.Get(0)) * u_2145) + (ToNum(m_2109.Get(0)) * off_2146)))), ((V)(((ToNum(dir_2108.Get(1)) * u_2145) + (ToNum(m_2109.Get(1)) * off_2146)))));
return default;
}, 1, "", true), ((V)(30D)), ((V)((0.28 * (0.7 + (ToNum(Call(R_2101, V.Undef)) * 0.6))))), ((V)(1D)));
return default;
}, 1, "", true));
if (Truthy(((KN_2103 is var _t2147 && !Truthy(_t2147) ? _t2147 : ((best_2106 > 20D) ? V.True : V.False)) is var _t2148 && !Truthy(_t2148) ? _t2148 : (LtN(Call(R_2101, V.Undef), 0.6) ? V.True : V.False)))) {
double u_2149 = 0;
double v_2150 = 0;
V c_2151 = default;
u_2149 = (((ToNum(Call(R_2101, V.Undef)) - 0.5) * best_2106) * 0.6);
v_2150 = ((ToNum(Call(R_2101, V.Undef)) - 0.5) * 2D);
c_2151 = InvokeC(G_2105, "at", ref _mc2125[148], ((V)(((ToNum(dir_2108.Get(0)) * u_2149) + (ToNum(m_2109.Get(0)) * v_2150)))), ((V)(((ToNum(dir_2108.Get(1)) * u_2149) + (ToNum(m_2109.Get(1)) * v_2150)))));
Call(spot_25, V.Undef, KN_2103, c_2151, GetC(G_2105, "n", ref _ic2124[348]), ((V)(1.3)), ((V)(0.7)), ((V)(th_2107)), ((V)(8D)));
}
return default;
}, 6, "", true);
chesWrap_68 = Fn((V _arrowThis2161, int _argc2152, V S_2158, V lf_2159, V bf_2160, V _a2157, V[] _rest2153) => {
MC[] _mc2164 = _mc;
IC[] _ic2184 = _ic;
V B_2162 = default;
V D_2163 = default;
B_2162 = InvokeC(N_21, "chester", ref _mc2164[149], S_2158);
D_2163 = Object_assign(NewObj(0).V, B_2162);
SetC(D_2163, "layers", InvokeC(GetC(B_2162, "layers", ref _ic2184[349]), "map", ref _mc2164[151], Fn((V _arrowThis2173, int _argc2165, V L_2171, V i_2172, V _a2169, V _a2170, V[] _rest2166) => {
return Object_assign(NewObj(0).V, L_2171, Lit(ref _sh[77], _ln[77], Fn((V _arrowThis2181, int _argc2174, V P_2180, V _a2177, V _a2178, V _a2179, V[] _rest2175) => {
MC[] _mc2183 = _mc;
V o_2182 = default;
o_2182 = InvokeC(L_2171, "build", ref _mc2183[150], P_2180);
Call(lf_2159, V.Undef, o_2182, P_2180, i_2172);
return o_2182;
return default;
}, 1, "build", true)));
}, 2, "", true)), ref _ic2184[350]);
SetC(D_2163, "build", Fn((V _arrowThis2192, int _argc2185, V P_2191, V _a2188, V _a2189, V _a2190, V[] _rest2186) => {
MC[] _mc2194 = _mc;
V o_2193 = default;
o_2193 = InvokeC(B_2162, "build", ref _mc2194[152], P_2191);
Call(bf_2160, V.Undef, o_2193, P_2191);
return o_2193;
return default;
}, 1, "", true), ref _ic2184[351]);
return D_2163;
return default;
}, 3, "", true);
F0of_69 = Fn((V _arrowThis2202, int _argc2195, V P_2201, V _a2198, V _a2199, V _a2200, V[] _rest2196) => {
IC[] _ic2203 = _ic;
return ((GetC(P_2201, "c", ref _ic2203[352]) is var _t2204 && !Truthy(_t2204) ? _t2204 : GetC(GetC(P_2201, "c", ref _ic2203[353]), "a", ref _ic2203[354])) is var _t2205 && Truthy(_t2205) ? _t2205 : GetC(P_2201, "a", ref _ic2203[355]));
}, 1, "", true);
leaTex_70 = Fn((V _arrowThis2215, int _argc2206, V o_2212, V P_2213, V li_2214, V _a2211, V[] _rest2207) => {
MC[] _mc2237 = _mc;
V on_2216 = default;
V R_2217 = default;
V F0_2218 = default;
V B_2219 = default;
on_2216 = Call(glue_27, V.Undef, o_2212);
R_2217 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("le25").V(li_2214).End())));
F0_2218 = Call(F0of_69, V.Undef, P_2213);
B_2219 = InvokeC(InvokeC(o_2212, "map", ref _mc2237[153], Fn((V _arrowThis2236, int _argc2229, V S_2235, V _a2232, V _a2233, V _a2234, V[] _rest2230) => {
return Lit(ref _sh[78], _ln[78], S_2235, Call(bbS_38, V.Undef, S_2235));
}, 1, "", true)), "filter", ref _mc2237[154], Fn((V _arrowThis2227, int _argc2220, V b_2226, V _a2223, V _a2224, V _a2225, V[] _rest2221) => {
IC[] _ic2228 = _ic;
return ((!(Truthy(GetC(GetC(b_2226, "S", ref _ic2228[356]), "par", ref _ic2228[357]))) && !(Truthy(GetC(GetC(b_2226, "S", ref _ic2228[358]), "emit", ref _ic2228[359])))) ? V.True : V.False);
}, 1, "", true));
InvokeC(B_2219, "forEach", ref _mc2237[170], Fn((V _arrowThis2248, int _argc2238, V _a2240, V _a2241, V _a2242, V _a2243, V[] _rest2239) => {
MC[] _mc2288 = _mc;
IC[] _ic2252 = _ic;
double w_2249 = 0;
double h_2250 = 0;
double d_2251 = 0;
V S_2245 = default;
V L_2247 = default;
if (_a2240.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2240));
{ V _t2244 = Get(_a2240, "S");
S_2245 = _t2244; }
{ V _t2246 = Get(_a2240, "L");
L_2247 = _t2246; }
w_2249 = (ToNum(GetI(L_2247, 1)) - ToNum(GetI(L_2247, 0)));
h_2250 = (ToNum(GetI(L_2247, 3)) - ToNum(GetI(L_2247, 2)));
d_2251 = (ToNum(GetI(L_2247, 5)) - ToNum(GetI(L_2247, 4)));
if (((((SEqN(li_2214, 2D) && ((ToNum(GetLen(GetC(S_2245, "pts", ref _ic2252[360]))) % 6D) == 0D)) && (w_2249 > 50D)) && (w_2249 < 60D)) && (d_2251 > 60D))) {
V PA_2253 = default;
V CRD_2254 = default;
V FL_2255 = default;
V WL_2256 = default;
V ST_2257 = default;
PA_2253 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2245, "col", ref _ic2252[361]), ((V)("#ffe2b8")), ((V)(0.3))), Lit(ref _sh[79], _ln[79], ((V)(0.28))));
CRD_2254 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2245, "col", ref _ic2252[362]), ((V)(0.84))), Lit(ref _sh[80], _ln[80], ((V)(0.3))));
FL_2255 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2245, "col", ref _ic2252[363]), ((V)(0.75))), Lit(ref _sh[81], _ln[81], ((V)(0.35))));
WL_2256 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2245, "col", ref _ic2252[364]), ((V)(0.55))), Lit(ref _sh[82], _ln[82], ((V)(0.85))));
ST_2257 = Call(dec_24, V.Undef, ((V)("#f2e2c0")), Lit(ref _sh[83], _ln[83], ((V)(0.75))));
InvokeC(Call(caps_50, V.Undef, S_2245, ((V)(2D))), "forEach", ref _mc2288[157], Fn((V _arrowThis2265, int _argc2258, V F_2264, V _a2261, V _a2262, V _a2263, V[] _rest2259) => {
MC[] _mc2267 = _mc;
IC[] _ic2268 = _ic;
V G_2266 = default;
G_2266 = Call(fr2_39, V.Undef, F_2264);
Call(spot_25, V.Undef, PA_2253, InvokeC(G_2266, "at", ref _mc2267[155], ((V)(0D)), ((V)((-2D)))), GetC(G_2266, "n", ref _ic2268[365]), ((V)(11D)), ((V)(13D)), ((V)(0.2)), ((V)(14D)));
Call(spot_25, V.Undef, PA_2253, InvokeC(G_2266, "at", ref _mc2267[156], ((V)(0D)), ((V)((-2D)))), GetC(G_2266, "n", ref _ic2268[366]), ((V)(6D)), ((V)(8D)), ((V)(0.2)), ((V)(10D)));
Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis2275, int _argc2269, V _a2271, V _a2272, V _a2273, V _a2274, V[] _rest2270) => {
double a_2276 = 0;
double b_2277 = 0;
double th_2278 = 0;
double l_2279 = 0;
a_2276 = ((ToNum(Call(R_2217, V.Undef)) - 0.5) * 30D);
b_2277 = ((ToNum(Call(R_2217, V.Undef)) - 0.5) * 36D);
th_2278 = (ToNum(Call(R_2217, V.Undef)) * PI_22);
l_2279 = (3D + (ToNum(Call(R_2217, V.Undef)) * 5D));
Call(wavy_46, V.Undef, CRD_2254, F_2264, FnTup((V _arrowThis2287, int _argc2280, V t_2286, V _a2283, V _a2284, V _a2285, V[] _rest2281) => {
return new Tup(((V)(((a_2276 + ((FdLibm.Cos(th_2278) * l_2279) * (ToNum(t_2286) - 0.5))) + (FdLibm.Sin((ToNum(t_2286) * PI_22)) * 1.2)))), ((V)((b_2277 + ((FdLibm.Sin(th_2278) * l_2279) * (ToNum(t_2286) - 0.5))))));
}, 1, "", true), ((V)(10D)), ((V)(0.7)), ((V)(1D)));
return default;
}, 0, "", true));
Call(dots_48, V.Undef, FL_2255, F_2264, ((V)(2.6)), ((V)(0.22)), Lit(ref _sh[84], _ln[84], ((V)(0.85)), ((V)(1D)), ((V)(5D))));
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_2245, ((V)(3D))), "forEach", ref _mc2288[160], Fn((V _arrowThis2296, int _argc2289, V F_2295, V _a2292, V _a2293, V _a2294, V[] _rest2290) => {
IC[] _ic2297 = _ic;
if (GtN(GetI(GetC(F_2295, "n", ref _ic2297[367]), 2), 0.7)) {
Call(wavy_46, V.Undef, PA_2253, F_2295, FnTup((V _arrowThis2306, int _argc2298, V t_2304, V G_2305, V _a2302, V _a2303, V[] _rest2299) => {
MC[] _mc2320 = _mc;
IC[] _ic2319 = _ic;
V xs_2307 = default;
V ys_2308 = default;
double W_2309 = 0;
double H_2310 = 0;
xs_2307 = InvokeC(GetC(G_2305, "P", ref _ic2319[368]), "map", ref _mc2320[158], Fn((V _arrowThis2318, int _argc2311, V q_2317, V _a2314, V _a2315, V _a2316, V[] _rest2312) => {
return GetI(q_2317, 0);
}, 1, "", true));
ys_2308 = InvokeC(GetC(G_2305, "P", ref _ic2319[369]), "map", ref _mc2320[159], Fn((V _arrowThis2328, int _argc2321, V q_2327, V _a2324, V _a2325, V _a2326, V[] _rest2322) => {
return GetI(q_2327, 1);
}, 1, "", true));
W_2309 = (ToNum(InvokeSpread(GV("Math", ref _ic2319[370]), "max", new ArrBuilder().Spread(xs_2307).V)) - ToNum(InvokeSpread(GV("Math", ref _ic2319[371]), "min", new ArrBuilder().Spread(xs_2307).V)));
H_2310 = (ToNum(InvokeSpread(GV("Math", ref _ic2319[372]), "max", new ArrBuilder().Spread(ys_2308).V)) - ToNum(InvokeSpread(GV("Math", ref _ic2319[373]), "min", new ArrBuilder().Spread(ys_2308).V)));
return new Tup(((V)((((-W_2309) / 2D) + (W_2309 * ToNum(t_2304))))), ((V)((H_2310 * 0.3))));
return default;
}, 2, "", true), ((V)(16D)), ((V)(2.4)), ((V)(1D)));
}
return default;
}, 1, "", true));
Call(ringL_49, V.Undef, WL_2256, S_2245, ((V)(4D)), ((V)(6D)), ((V)(0.7)), ((V)(0.6)));
{
double n_2329 = 0;
V RG_2330 = default;
V c_2331 = default;
n_2329 = (ToNum(GetLen(GetC(S_2245, "pts", ref _ic2252[374]))) / 6D);
RG_2330 = InvokeC(GetC(S_2245, "pts", ref _ic2252[375]), "slice", ref _mc2288[161], ((V)((3D * n_2329))), ((V)((4D * n_2329))));
c_2331 = InvokeC(RG_2330, "reduce", ref _mc2288[162], FnTup((V _arrowThis2340, int _argc2332, V a_2338, V p_2339, V _a2336, V _a2337, V[] _rest2333) => {
return CallT(add_30, V.Undef, a_2338, Call(mul_32, V.Undef, p_2339, ((V)((1D / ToNum(GetLen(RG_2330)))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
{
double i_2341 = 0;
i_2341 = 0D;
while (true) {
if (!((i_2341 < n_2329))) break;
V p_2343 = default;
V q_2344 = default;
V nn_2345 = default;
p_2343 = GetIdx(RG_2330, i_2341);
q_2344 = GetIdx(RG_2330, ((i_2341 + 1D) % n_2329));
nn_2345 = Call(nz_35, V.Undef, Call(sub_31, V.Undef, p_2343, c_2331));
InvokeC(ST_2257, "line", ref _mc2288[163], Arr(Call(add_30, V.Undef, p_2343, Call(mul_32, V.Undef, nn_2345, ((V)(0.15)))), Call(add_30, V.Undef, q_2344, Call(mul_32, V.Undef, nn_2345, ((V)(0.15))))), nn_2345, ((V)(0.22)));
i_2341 = (i_2341 + 2D);
}
}
}
Call(on_2216, V.Undef, S_2245, Arr(PA_2253, FL_2255, CRD_2254, WL_2256, ST_2257));
return default;
}
if (((SEqN(li_2214, 2D) && (System.Math.Abs((w_2249 - 24D)) < 3D)) && (System.Math.Abs((h_2250 - 24D)) < 3D))) {
V T1_2346 = default;
V T2_2347 = default;
V T3_2348 = default;
V ED_2349 = default;
SetC(S_2245, "col", ((V)("#8e2f2a")), ref _ic2252[376]);
SetC(S_2245, "mat", ((V)("fab")), ref _ic2252[377]);
T1_2346 = Call(dec_24, V.Undef, ((V)("#2f4a36")), Lit(ref _sh[85], _ln[85], ((V)(0.7))));
T2_2347 = Call(dec_24, V.Undef, ((V)("#1d2a22")), Lit(ref _sh[86], _ln[86], ((V)(0.6))));
T3_2348 = Call(dec_24, V.Undef, ((V)("#f2c94a")), Lit(ref _sh[87], _ln[87], ((V)(0.7))));
ED_2349 = Call(dec_24, V.Undef, ((V)("#5a1c18")), Lit(ref _sh[88], _ln[88], ((V)(0.6))));
InvokeC(InvokeC(GetC(S_2245, "faces", ref _ic2252[380]), "filter", ref _mc2288[164], Fn((V _arrowThis2366, int _argc2359, V F_2365, V _a2362, V _a2363, V _a2364, V[] _rest2360) => {
IC[] _ic2367 = _ic;
return ((System.Math.Abs(ToNum(GetI(GetC(F_2365, "n", ref _ic2367[379]), 2))) > 0.35) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc2288[165], Fn((V _arrowThis2357, int _argc2350, V F_2356, V _a2353, V _a2354, V _a2355, V[] _rest2351) => {
IC[] _ic2358 = _ic;
Call(hatch_45, V.Undef, T1_2346, F_2356, ((V)(0D)), ((V)(4.2)), ((V)(1.1)), Lit(ref _sh[89], _ln[89], ((V)(0.86))));
Call(hatch_45, V.Undef, T1_2346, F_2356, ((V)((PI_22 / 2D))), ((V)(4.2)), ((V)(1.1)), Lit(ref _sh[90], _ln[90], ((V)(0.86))));
Call(hatch_45, V.Undef, T2_2347, F_2356, ((V)(0D)), ((V)(4.2)), ((V)(0.45)), Lit(ref _sh[91], _ln[91], ((V)(0.86)), ((V)(2.1))));
Call(hatch_45, V.Undef, T2_2347, F_2356, ((V)((PI_22 / 2D))), ((V)(4.2)), ((V)(0.45)), Lit(ref _sh[92], _ln[92], ((V)(0.86)), ((V)(2.1))));
Call(hatch_45, V.Undef, T3_2348, F_2356, ((V)(0D)), ((V)(8.4)), ((V)(0.18)), Lit(ref _sh[93], _ln[93], ((V)(0.86)), ((V)(1D))));
Call(hatch_45, V.Undef, T3_2348, F_2356, ((V)((PI_22 / 2D))), ((V)(8.4)), ((V)(0.18)), Lit(ref _sh[94], _ln[94], ((V)(0.86)), ((V)(1D))));
if (Truthy(GetC(F_2356, "cap", ref _ic2358[378]))) {
Call(outline_47, V.Undef, ED_2349, F_2356, ((V)(0.92)), ((V)(0.4)));
}
return default;
}, 1, "", true));
Call(on_2216, V.Undef, S_2245, Arr(T1_2346, T2_2347, T3_2348, ED_2349));
return default;
}
if (SEq(GetC(S_2245, "col", ref _ic2252[381]), F0_2218)) {
V PA_2368 = default;
V FL_2369 = default;
double any_2370 = 0;
PA_2368 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2245, "col", ref _ic2252[382]), ((V)("#ffe2b8")), ((V)(0.32))), Lit(ref _sh[95], _ln[95], ((V)(0.3))));
FL_2369 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2245, "col", ref _ic2252[383]), ((V)(0.72))), Lit(ref _sh[96], _ln[96], ((V)(0.3))));
any_2370 = 0D;
InvokeC(Call(sides_51, V.Undef, S_2245, ((V)(5D))), "forEach", ref _mc2288[168], Fn((V _arrowThis2378, int _argc2371, V F_2377, V _a2374, V _a2375, V _a2376, V[] _rest2372) => {
IC[] _ic2379 = _ic;
if ((GtN(GetI(GetC(F_2377, "n", ref _ic2379[384]), 1), 0.55) && GtN(InvokeSpread(GV("Math", ref _ic2379[387]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_2377, "q", ref _ic2379[385]), 3), GetI(GetC(F_2377, "q", ref _ic2379[386]), 0))).V), 30D))) {
Call(wavy_46, V.Undef, PA_2368, F_2377, FnTup((V _arrowThis2388, int _argc2380, V t_2386, V G_2387, V _a2384, V _a2385, V[] _rest2381) => {
MC[] _mc2402 = _mc;
IC[] _ic2401 = _ic;
V ys_2389 = default;
V xs_2390 = default;
double H_2391 = 0;
double W_2392 = 0;
ys_2389 = InvokeC(GetC(G_2387, "P", ref _ic2401[388]), "map", ref _mc2402[166], Fn((V _arrowThis2400, int _argc2393, V q_2399, V _a2396, V _a2397, V _a2398, V[] _rest2394) => {
return GetI(q_2399, 1);
}, 1, "", true));
xs_2390 = InvokeC(GetC(G_2387, "P", ref _ic2401[389]), "map", ref _mc2402[167], Fn((V _arrowThis2410, int _argc2403, V q_2409, V _a2406, V _a2407, V _a2408, V[] _rest2404) => {
return GetI(q_2409, 0);
}, 1, "", true));
H_2391 = (ToNum(InvokeSpread(GV("Math", ref _ic2401[390]), "max", new ArrBuilder().Spread(ys_2389).V)) - ToNum(InvokeSpread(GV("Math", ref _ic2401[391]), "min", new ArrBuilder().Spread(ys_2389).V)));
W_2392 = (ToNum(InvokeSpread(GV("Math", ref _ic2401[392]), "max", new ArrBuilder().Spread(xs_2390).V)) - ToNum(InvokeSpread(GV("Math", ref _ic2401[393]), "min", new ArrBuilder().Spread(xs_2390).V)));
return ((W_2392 > H_2391) ? new Tup(((V)((((-W_2392) / 2D) + (W_2392 * ToNum(t_2386))))), ((V)(((FdLibm.Sin((ToNum(t_2386) * 9D)) * H_2391) * 0.12)))) : new Tup(((V)(((FdLibm.Sin((ToNum(t_2386) * 9D)) * W_2392) * 0.12))), ((V)((((-H_2391) / 2D) + (H_2391 * ToNum(t_2386)))))));
return default;
}, 2, "", true), ((V)(20D)), ((V)(2.6)), ((V)(1D)));
any_2370 = 1D;
}
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_2245, ((V)(8D))), "forEach", ref _mc2288[169], Fn((V _arrowThis2418, int _argc2411, V F_2417, V _a2414, V _a2415, V _a2416, V[] _rest2412) => {
IC[] _ic2419 = _ic;
if (((System.Math.Abs(ToNum(GetI(GetC(F_2417, "n", ref _ic2419[394]), 1))) < 0.5) && GtN(InvokeSpread(GV("Math", ref _ic2419[397]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_2417, "q", ref _ic2419[395]), 1), GetI(GetC(F_2417, "q", ref _ic2419[396]), 0))).V), 10D))) {
Call(dots_48, V.Undef, FL_2369, F_2417, ((V)(3.4)), ((V)(0.24)), Lit(ref _sh[97], _ln[97], ((V)(0.9)), ((V)(1D)), ((V)(5D))));
any_2370 = 1D;
}
return default;
}, 1, "", true));
if (NumTruthy(any_2370)) {
Call(on_2216, V.Undef, S_2245, Arr(PA_2368, FL_2369));
}
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
leaBase_71 = Fn((V _arrowThis2428, int _argc2420, V o_2426, V P_2427, V _a2424, V _a2425, V[] _rest2421) => {
MC[] _mc2449 = _mc;
V on_2429 = default;
V R_2430 = default;
V B_2431 = default;
on_2429 = Call(glue_27, V.Undef, o_2426);
R_2430 = Call(R0_28, V.Undef, ((V)("lb25")));
B_2431 = InvokeC(InvokeC(o_2426, "map", ref _mc2449[171], Fn((V _arrowThis2448, int _argc2441, V S_2447, V _a2444, V _a2445, V _a2446, V[] _rest2442) => {
return Lit(ref _sh[98], _ln[98], S_2447, Call(bbS_38, V.Undef, S_2447));
}, 1, "", true)), "filter", ref _mc2449[172], Fn((V _arrowThis2439, int _argc2432, V b_2438, V _a2435, V _a2436, V _a2437, V[] _rest2433) => {
IC[] _ic2440 = _ic;
return (!(Truthy(GetC(GetC(b_2438, "S", ref _ic2440[398]), "par", ref _ic2440[399]))) ? V.True : V.False);
}, 1, "", true));
InvokeC(B_2431, "forEach", ref _mc2449[175], Fn((V _arrowThis2460, int _argc2450, V _a2452, V _a2453, V _a2454, V _a2455, V[] _rest2451) => {
MC[] _mc2503 = _mc;
IC[] _ic2461 = _ic;
V S_2457 = default;
V L_2459 = default;
if (_a2452.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2452));
{ V _t2456 = Get(_a2452, "S");
S_2457 = _t2456; }
{ V _t2458 = Get(_a2452, "L");
L_2459 = _t2458; }
if (((LtN(GetI(L_2459, 3), 9D) && ((ToNum(GetI(L_2459, 1)) - ToNum(GetI(L_2459, 0))) < 10D)) && GtN(GetLen(GetC(S_2457, "pts", ref _ic2461[400])), 20D))) {
double cx_2462 = 0;
double cz_2463 = 0;
V RN_2464 = default;
V HL_2465 = default;
double yc_2466 = 0;
double r_2467 = 0;
cx_2462 = (ToNum(Add(GetI(L_2459, 0), GetI(L_2459, 1))) / 2D);
cz_2463 = (ToNum(Add(GetI(L_2459, 4), GetI(L_2459, 5))) / 2D);
RN_2464 = Call(dec_24, V.Undef, ((V)("#1f140b")), Lit(ref _sh[99], _ln[99], ((V)(0.6))));
HL_2465 = Call(dec_24, V.Undef, ((V)("#c48a5a")), Lit(ref _sh[100], _ln[100], ((V)(0.5))));
yc_2466 = (ToNum(Add(GetI(L_2459, 2), GetI(L_2459, 3))) / 2D);
r_2467 = ((ToNum(GetI(L_2459, 1)) - ToNum(GetI(L_2459, 0))) / 2D);
if ((r_2467 > 3D)) {
InvokeC(Arr(Arr(((V)(yc_2466)), ((V)((r_2467 + 0.04))), RN_2464, ((V)(0.45))), Arr(((V)((yc_2466 + (r_2467 * 0.5)))), ((V)((r_2467 * 0.88))), HL_2465, ((V)(0.3)))), "forEach", ref _mc2503[174], Fn((V _arrowThis2483, int _argc2468, V _a2470, V _a2471, V _a2472, V _a2473, V[] _rest2469) => {
MC[] _mc2502 = _mc;
V y_2476 = default;
V rr_2478 = default;
V Dd_2480 = default;
V w_2482 = default;
{ V _t2474 = ListOf(_a2470);
{ V _t2475 = GetIdx(_t2474, 0D);
y_2476 = _t2475; }
{ V _t2477 = GetIdx(_t2474, 1D);
rr_2478 = _t2477; }
{ V _t2479 = GetIdx(_t2474, 2D);
Dd_2480 = _t2479; }
{ V _t2481 = GetIdx(_t2474, 3D);
w_2482 = _t2481; }
}
return InvokeC(Dd_2480, "line", ref _mc2502[173], Call(rep_29, V.Undef, ((V)(29D)), FnTup((V _arrowThis2491, int _argc2484, V i_2490, V _a2487, V _a2488, V _a2489, V[] _rest2485) => {
double a_2492 = 0;
a_2492 = (((ToNum(i_2490) / 28D) * 2D) * PI_22);
return new Tup(((V)((cx_2462 + (FdLibm.Cos(a_2492) * ToNum(rr_2478))))), y_2476, ((V)((cz_2463 + (FdLibm.Sin(a_2492) * ToNum(rr_2478))))));
return default;
}, 1, "", true)), Call(rep_29, V.Undef, ((V)(29D)), FnTup((V _arrowThis2500, int _argc2493, V i_2499, V _a2496, V _a2497, V _a2498, V[] _rest2494) => {
double a_2501 = 0;
a_2501 = (((ToNum(i_2499) / 28D) * 2D) * PI_22);
return new Tup(((V)(FdLibm.Cos(a_2501))), ((V)(0D)), ((V)(FdLibm.Sin(a_2501))));
return default;
}, 1, "", true)), w_2482);
}, 1, "", true));
Call(on_2429, V.Undef, S_2457, Arr(RN_2464, HL_2465));
}
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
SetC(N_21, "chester25L", Fn((V _arrowThis2511, int _argc2504, V S_2510, V _a2507, V _a2508, V _a2509, V[] _rest2505) => {
return Call(chesWrap_68, V.Undef, S_2510, leaTex_70, leaBase_71);
}, 1, "", true), ref _ic115[401]);
bouTex_72 = Fn((V _arrowThis2521, int _argc2512, V o_2518, V P_2519, V li_2520, V _a2517, V[] _rest2513) => {
MC[] _mc2544 = _mc;
V on_2522 = default;
V R_2523 = default;
V F0_2524 = default;
V B_2525 = default;
V loops_2526 = default;
on_2522 = Call(glue_27, V.Undef, o_2518);
R_2523 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("bo25").V(li_2520).End())));
F0_2524 = Call(F0of_69, V.Undef, P_2519);
B_2525 = InvokeC(InvokeC(o_2518, "map", ref _mc2544[176], Fn((V _arrowThis2543, int _argc2536, V S_2542, V _a2539, V _a2540, V _a2541, V[] _rest2537) => {
return Lit(ref _sh[101], _ln[101], S_2542, Call(bbS_38, V.Undef, S_2542));
}, 1, "", true)), "filter", ref _mc2544[177], Fn((V _arrowThis2534, int _argc2527, V b_2533, V _a2530, V _a2531, V _a2532, V[] _rest2528) => {
IC[] _ic2535 = _ic;
return ((!(Truthy(GetC(GetC(b_2533, "S", ref _ic2535[402]), "par", ref _ic2535[403]))) && !(Truthy(GetC(GetC(b_2533, "S", ref _ic2535[404]), "emit", ref _ic2535[405])))) ? V.True : V.False);
}, 1, "", true));
loops_2526 = FnTup((V _arrowThis2554, int _argc2545, V S_2551, V F_2552, V sp_2553, V _a2550, V[] _rest2546) => {
IC[] _ic2558 = _ic;
V D1_2555 = default;
V D2_2556 = default;
V G_2557 = default;
D1_2555 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2551, "col", ref _ic2558[406]), ((V)("#ffffff")), ((V)(0.55))), Lit(ref _sh[102], _ln[102], ((V)(0.55))));
D2_2556 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2551, "col", ref _ic2558[407]), ((V)(0.86))), Lit(ref _sh[103], _ln[103], ((V)(0.45))));
Call(dots_48, V.Undef, D1_2555, F_2552, sp_2553, ((V)(0.55)), Lit(ref _sh[104], _ln[104], ((V)(0.92)), ((V)(1D)), ((V)(5D))));
G_2557 = Call(fr2_39, V.Undef, F_2552);
Call(rep_29, V.Undef, ((V)(Round((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2557, "P", ref _ic2558[408])))) / ((ToNum(sp_2553) * ToNum(sp_2553)) * 2.2))))), Fn((V _arrowThis2565, int _argc2559, V _a2561, V _a2562, V _a2563, V _a2564, V[] _rest2560) => {
MC[] _mc2570 = _mc;
IC[] _ic2569 = _ic;
V P2_2566 = default;
V E_2567 = default;
V q_2568 = default;
P2_2566 = Call(shrinkP_41, V.Undef, GetC(G_2557, "P", ref _ic2569[409]), ((V)(0.9)));
E_2567 = Call(ext2_44, V.Undef, P2_2566);
q_2568 = Arr(((V)((((ToNum(Call(R_2523, V.Undef)) - 0.5) * 2D) * ToNum(E_2567)))), ((V)((((ToNum(Call(R_2523, V.Undef)) - 0.5) * 2D) * ToNum(E_2567)))));
if (Truthy(Call(inP_43, V.Undef, P2_2566, q_2568))) {
Call(spot_25, V.Undef, D2_2556, InvokeC(G_2557, "at", ref _mc2570[178], GetI(q_2568, 0), GetI(q_2568, 1)), GetC(G_2557, "n", ref _ic2569[410]), ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(5D)));
}
return default;
}, 0, "", true));
return new Tup(D1_2555, D2_2556);
return default;
}, 3, "", true);
InvokeC(B_2525, "forEach", ref _mc2544[184], Fn((V _arrowThis2581, int _argc2571, V _a2573, V _a2574, V _a2575, V _a2576, V[] _rest2572) => {
MC[] _mc2596 = _mc;
IC[] _ic2585 = _ic;
double w_2582 = 0;
double h_2583 = 0;
double d_2584 = 0;
V S_2578 = default;
V L_2580 = default;
if (_a2573.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2573));
{ V _t2577 = Get(_a2573, "S");
S_2578 = _t2577; }
{ V _t2579 = Get(_a2573, "L");
L_2580 = _t2579; }
w_2582 = (ToNum(GetI(L_2580, 1)) - ToNum(GetI(L_2580, 0)));
h_2583 = (ToNum(GetI(L_2580, 3)) - ToNum(GetI(L_2580, 2)));
d_2584 = (ToNum(GetI(L_2580, 5)) - ToNum(GetI(L_2580, 4)));
if (((((SEqN(li_2520, 2D) && ((ToNum(GetLen(GetC(S_2578, "pts", ref _ic2585[411]))) % 6D) == 0D)) && (w_2582 > 50D)) && (w_2582 < 60D)) && (d_2584 > 60D))) {
V Ls_2586 = default;
V WL_2587 = default;
Ls_2586 = Arr();
InvokeC(Call(caps_50, V.Undef, S_2578, ((V)(2D))), "forEach", ref _mc2596[179], Fn((V _arrowThis2595, int _argc2588, V F_2594, V _a2591, V _a2592, V _a2593, V[] _rest2589) => {
return InvokeSpread(Ls_2586, "push", new ArrBuilder().Spread(Call(loops_2526, V.Undef, S_2578, F_2594, ((V)(2.6)))).V);
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_2578, ((V)(3D))), "forEach", ref _mc2596[180], Fn((V _arrowThis2604, int _argc2597, V F_2603, V _a2600, V _a2601, V _a2602, V[] _rest2598) => {
IC[] _ic2605 = _ic;
if ((GtN(GetI(GetC(F_2603, "n", ref _ic2605[412]), 2), 0.7) && GtN(InvokeSpread(GV("Math", ref _ic2605[415]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_2603, "q", ref _ic2605[413]), 1), GetI(GetC(F_2603, "q", ref _ic2605[414]), 0))).V), 10D))) {
InvokeSpread(Ls_2586, "push", new ArrBuilder().Spread(Call(loops_2526, V.Undef, S_2578, F_2603, ((V)(2.6)))).V);
}
return default;
}, 1, "", true));
WL_2587 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2578, "col", ref _ic2585[416]), ((V)(0.8))), Lit(ref _sh[105], _ln[105], ((V)(0.6))));
Call(ringL_49, V.Undef, WL_2587, S_2578, ((V)(4D)), ((V)(6D)), ((V)(0.6)), ((V)(0.6)));
Call(on_2522, V.Undef, S_2578, InvokeC(Ls_2586, "concat", ref _mc2596[181], Arr(WL_2587)));
return default;
}
if (((SEqN(li_2520, 2D) && (System.Math.Abs((w_2582 - 24D)) < 3D)) && (System.Math.Abs((h_2583 - 24D)) < 3D))) {
V D1_2606 = default;
V D2_2607 = default;
V PG_2608 = default;
{ Tup _t2609 = new Tup(Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_2578, "col", ref _ic2585[417]), ((V)("#ffffff")), ((V)(0.25))), Lit(ref _sh[106], _ln[106], ((V)(0.3)))), Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2578, "col", ref _ic2585[418]), ((V)(0.82))), Lit(ref _sh[107], _ln[107], ((V)(0.25))))).Listed();
D1_2606 = _t2609.Get(0);
D2_2607 = _t2609.Get(1);
}
PG_2608 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_2578, "col", ref _ic2585[419]), ((V)(0.7))), Lit(ref _sh[108], _ln[108], ((V)(0.8))));
InvokeC(Call(caps_50, V.Undef, S_2578, ((V)(2D))), "forEach", ref _mc2596[182], Fn((V _arrowThis2617, int _argc2610, V F_2616, V _a2613, V _a2614, V _a2615, V[] _rest2611) => {
Call(velvet_58, V.Undef, D1_2606, D2_2607, F_2616, R_2523, ((V)(3D)));
Call(outline_47, V.Undef, PG_2608, F_2616, ((V)(0.94)), ((V)(0.55)));
return default;
}, 1, "", true));
Call(on_2522, V.Undef, S_2578, Arr(D1_2606, D2_2607, PG_2608));
return default;
}
if (SEq(GetC(S_2578, "col", ref _ic2585[420]), F0_2524)) {
V Ls_2618 = default;
Ls_2618 = Arr();
InvokeC(GetC(S_2578, "faces", ref _ic2585[424]), "forEach", ref _mc2596[183], Fn((V _arrowThis2626, int _argc2619, V F_2625, V _a2622, V _a2623, V _a2624, V[] _rest2620) => {
IC[] _ic2628 = _ic;
V G_2627 = default;
G_2627 = Call(fr2_39, V.Undef, F_2625);
if ((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2627, "P", ref _ic2628[421])))) < 60D)) {
return default;
}
if ((GtN(GetI(GetC(F_2625, "n", ref _ic2628[422]), 1), 0.4) || ((System.Math.Abs(ToNum(GetI(GetC(F_2625, "n", ref _ic2628[423]), 1))) < 0.5) && (SEqN(li_2520, 1D) || SEqN(li_2520, 3D))))) {
InvokeSpread(Ls_2618, "push", new ArrBuilder().Spread(Call(loops_2526, V.Undef, S_2578, F_2625, ((V)(3D)))).V);
}
return default;
}, 1, "", true));
if (Truthy(GetLen(Ls_2618))) {
Call(on_2522, V.Undef, S_2578, Ls_2618);
}
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
bouBase_73 = Fn((V _arrowThis2637, int _argc2629, V o_2635, V P_2636, V _a2633, V _a2634, V[] _rest2630) => {
MC[] _mc2660 = _mc;
IC[] _ic2715 = _ic;
V on_2638 = default;
V R_2639 = default;
V B_2640 = default;
V pl_2641 = default;
V br_2642 = default;
on_2638 = Call(glue_27, V.Undef, o_2635);
R_2639 = Call(R0_28, V.Undef, ((V)("bb25")));
B_2640 = InvokeC(InvokeC(o_2635, "map", ref _mc2660[185], Fn((V _arrowThis2659, int _argc2652, V S_2658, V _a2655, V _a2656, V _a2657, V[] _rest2653) => {
return Lit(ref _sh[109], _ln[109], S_2658, Call(bbS_38, V.Undef, S_2658));
}, 1, "", true)), "filter", ref _mc2660[186], Fn((V _arrowThis2650, int _argc2643, V b_2649, V _a2646, V _a2647, V _a2648, V[] _rest2644) => {
IC[] _ic2651 = _ic;
return (!(Truthy(GetC(GetC(b_2649, "S", ref _ic2651[425]), "par", ref _ic2651[426]))) ? V.True : V.False);
}, 1, "", true));
pl_2641 = InvokeC(B_2640, "find", ref _mc2660[187], Fn((V _arrowThis2668, int _argc2661, V b_2667, V _a2664, V _a2665, V _a2666, V[] _rest2662) => {
IC[] _ic2669 = _ic;
return (((LtN(GetI(GetC(b_2667, "L", ref _ic2669[427]), 2), 0.5) && ((ToNum(GetI(GetC(b_2667, "L", ref _ic2669[428]), 1)) - ToNum(GetI(GetC(b_2667, "L", ref _ic2669[429]), 0))) > 150D)) && LtN(GetI(GetC(b_2667, "L", ref _ic2669[430]), 3), 12D)) ? V.True : V.False);
}, 1, "", true));
br_2642 = InvokeC(B_2640, "find", ref _mc2660[188], Fn((V _arrowThis2677, int _argc2670, V b_2676, V _a2673, V _a2674, V _a2675, V[] _rest2671) => {
IC[] _ic2678 = _ic;
return ((SEq(GetC(GetC(b_2676, "S", ref _ic2678[431]), "col", ref _ic2678[432]), GOLD_23) && ((ToNum(GetI(GetC(b_2676, "L", ref _ic2678[433]), 1)) - ToNum(GetI(GetC(b_2676, "L", ref _ic2678[434]), 0))) > 150D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(pl_2641)) {
V VG_2679 = default;
V VL_2680 = default;
V VY_2681 = default;
VG_2679 = Call(dec_24, V.Undef, ((V)("#9a958e")), Lit(ref _sh[110], _ln[110], ((V)(0.42))));
VL_2680 = Call(dec_24, V.Undef, ((V)("#b8b2aa")), Lit(ref _sh[111], _ln[111], ((V)(0.3))));
VY_2681 = Call(dec_24, V.Undef, ((V)("#c9a35a")), Lit(ref _sh[112], _ln[112], ((V)(0.55))));
InvokeC(GetC(GetC(pl_2641, "S", ref _ic2715[439]), "faces", ref _ic2715[440]), "forEach", ref _mc2660[189], Fn((V _arrowThis2689, int _argc2682, V F_2688, V _a2685, V _a2686, V _a2687, V[] _rest2683) => {
IC[] _ic2693 = _ic;
V G_2690 = default;
V E_2691 = default;
V up_2692 = default;
if (LtN(GetI(GetC(F_2688, "n", ref _ic2693[435]), 1), (-0.5))) {
return default;
}
G_2690 = Call(fr2_39, V.Undef, F_2688);
if ((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2690, "P", ref _ic2693[436])))) < 20D)) {
return default;
}
E_2691 = Call(ext2_44, V.Undef, GetC(G_2690, "P", ref _ic2693[437]));
up_2692 = (GtN(GetI(GetC(F_2688, "n", ref _ic2693[438]), 1), 0.5) ? V.True : V.False);
Call(rep_29, V.Undef, ((V)((Truthy(up_2692) ? 3D : Max(2D, Round((ToNum(E_2691) / 22D)))))), Fn((V _arrowThis2701, int _argc2694, V k_2700, V _a2697, V _a2698, V _a2699, V[] _rest2695) => {
double ph_2702 = 0;
double s_2703 = 0;
double th_2704 = 0;
V Dd_2705 = default;
ph_2702 = (ToNum(Call(R_2639, V.Undef)) * 6D);
s_2703 = ((ToNum(Call(R_2639, V.Undef)) - 0.5) * (Truthy(up_2692) ? (1.6 * ToNum(E_2691)) : 6D));
th_2704 = ((ToNum(Call(R_2639, V.Undef)) - 0.5) * 0.9);
Dd_2705 = (((ToNum(k_2700) % 3D) == 2D) ? VY_2681 : (NumTruthy((ToNum(k_2700) % 2D)) ? VL_2680 : VG_2679));
Call(wavy_46, V.Undef, Dd_2705, F_2688, FnTup((V _arrowThis2713, int _argc2706, V t_2712, V _a2709, V _a2710, V _a2711, V[] _rest2707) => {
double u_2714 = 0;
u_2714 = ((-ToNum(E_2691)) + ((2D * ToNum(E_2691)) * ToNum(t_2712)));
return new Tup(((V)(((u_2714 * FdLibm.Cos(th_2704)) - ((s_2703 + (FdLibm.Sin(((u_2714 * 0.15) + ph_2702)) * 1.6)) * FdLibm.Sin(th_2704))))), ((V)(((u_2714 * FdLibm.Sin(th_2704)) + ((s_2703 + (FdLibm.Sin(((u_2714 * 0.15) + ph_2702)) * 1.6)) * FdLibm.Cos(th_2704))))));
return default;
}, 1, "", true), ((V)(36D)), ((V)((SEq(Dd_2705, VY_2681) ? 0.45 : (0.35 + (ToNum(Call(R_2639, V.Undef)) * 0.3))))), ((V)(1D)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_2638, V.Undef, GetC(pl_2641, "S", ref _ic2715[441]), Arr(VL_2680, VG_2679, VY_2681));
}
if (Truthy(br_2642)) {
V BL_2716 = default;
V BD_2717 = default;
BL_2716 = Call(dec_24, V.Undef, ((V)("#fff1c0")), Lit(ref _sh[113], _ln[113], ((V)(0.3))));
BD_2717 = Call(dec_24, V.Undef, ((V)("#9a7424")), Lit(ref _sh[114], _ln[114], ((V)(0.25))));
InvokeC(Call(sides_51, V.Undef, GetC(br_2642, "S", ref _ic2715[443]), ((V)(1D))), "forEach", ref _mc2660[190], Fn((V _arrowThis2725, int _argc2718, V F_2724, V _a2721, V _a2722, V _a2723, V[] _rest2719) => {
IC[] _ic2726 = _ic;
if ((System.Math.Abs(ToNum(GetI(GetC(F_2724, "n", ref _ic2726[442]), 1))) < 0.5)) {
Call(hatch_45, V.Undef, Arr(BL_2716, BD_2717), F_2724, ((V)(0D)), ((V)(0.7)), ((V)(0.16)), Lit(ref _sh[115], _ln[115], ((V)(0.98))));
}
return default;
}, 1, "", true));
Call(on_2638, V.Undef, GetC(br_2642, "S", ref _ic2715[444]), Arr(BL_2716, BD_2717));
}
return default;
}, 2, "", true);
SetC(N_21, "chester25B", Fn((V _arrowThis2734, int _argc2727, V S_2733, V _a2730, V _a2731, V _a2732, V[] _rest2728) => {
return Call(chesWrap_68, V.Undef, S_2733, bouTex_72, bouBase_73);
}, 1, "", true), ref _ic115[445]);
shearTex_74 = Fn((V _arrowThis2744, int _argc2735, V o_2741, V P_2742, V li_2743, V _a2740, V[] _rest2736) => {
MC[] _mc2767 = _mc;
V on_2745 = default;
V R_2746 = default;
V WAL_2747 = default;
V SHE_2748 = default;
V B_2749 = default;
on_2745 = Call(glue_27, V.Undef, o_2741);
R_2746 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("sh25").V(li_2743).End())));
WAL_2747 = ((V)("#5b3820"));
SHE_2748 = ((V)("#efe6d6"));
B_2749 = InvokeC(InvokeC(o_2741, "map", ref _mc2767[191], Fn((V _arrowThis2766, int _argc2759, V S_2765, V _a2762, V _a2763, V _a2764, V[] _rest2760) => {
return Lit(ref _sh[116], _ln[116], S_2765, Call(bbS_38, V.Undef, S_2765));
}, 1, "", true)), "filter", ref _mc2767[192], Fn((V _arrowThis2757, int _argc2750, V b_2756, V _a2753, V _a2754, V _a2755, V[] _rest2751) => {
IC[] _ic2758 = _ic;
return (!(Truthy(GetC(GetC(b_2756, "S", ref _ic2758[446]), "par", ref _ic2758[447]))) ? V.True : V.False);
}, 1, "", true));
InvokeC(B_2749, "forEach", ref _mc2767[208], Fn((V _arrowThis2778, int _argc2768, V _a2770, V _a2771, V _a2772, V _a2773, V[] _rest2769) => {
MC[] _mc2810 = _mc;
IC[] _ic2780 = _ic;
V wood_2779 = default;
V S_2775 = default;
V L_2777 = default;
if (_a2770.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a2770));
{ V _t2774 = Get(_a2770, "S");
S_2775 = _t2774; }
{ V _t2776 = Get(_a2770, "L");
L_2777 = _t2776; }
wood_2779 = ((SEq(GetC(S_2775, "col", ref _ic2780[448]), WAL_2747) || SEq(GetC(S_2775, "col", ref _ic2780[449]), Call(shade_18, V.Undef, WAL_2747, ((V)(1.08))))) ? V.True : V.False);
if (Truthy(wood_2779)) {
V G1_2781 = default;
V G2_2782 = default;
V KN_2783 = default;
V ER_2784 = default;
G1_2781 = Call(dec_24, V.Undef, ((V)("#3a2312")), Lit(ref _sh[117], _ln[117], ((V)(0.5))));
G2_2782 = Call(dec_24, V.Undef, ((V)("#8a5a36")), Lit(ref _sh[118], _ln[118], ((V)(0.4))));
KN_2783 = Call(dec_24, V.Undef, ((V)("#2a180c")), Lit(ref _sh[119], _ln[119], ((V)(0.7))));
ER_2784 = Call(dec_24, V.Undef, ((V)("#3a2312")), Lit(ref _sh[120], _ln[120], ((V)(0.45))));
InvokeC(GetC(S_2775, "faces", ref _ic2780[466]), "forEach", ref _mc2810[194], Fn((V _arrowThis2792, int _argc2785, V F_2791, V _a2788, V _a2789, V _a2790, V[] _rest2786) => {
IC[] _ic2795 = _ic;
V G_2793 = default;
double A_2794 = 0;
G_2793 = Call(fr2_39, V.Undef, F_2791);
A_2794 = System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2793, "P", ref _ic2795[450]))));
if ((A_2794 < 6D)) {
return default;
}
if (Truthy(GetC(F_2791, "cap", ref _ic2795[451]))) {
if ((System.Math.Abs(ToNum(GetI(GetC(F_2791, "n", ref _ic2795[452]), 0))) > 0.9)) {
Call(grain_67, V.Undef, G1_2781, G2_2782, F_2791, R_2746, ((V)(1.4)), KN_2783);
}
} else {
V E_2796 = default;
V V_2797 = default;
double m_2798 = 0;
E_2796 = InvokeSpread(GV("Math", ref _ic2795[455]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_2791, "q", ref _ic2795[453]), 1), GetI(GetC(F_2791, "q", ref _ic2795[454]), 0))).V);
V_2797 = InvokeSpread(GV("Math", ref _ic2795[458]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_2791, "q", ref _ic2795[456]), 3), GetI(GetC(F_2791, "q", ref _ic2795[457]), 0))).V);
m_2798 = Max(1D, Round((ToNum(V_2797) / 1.3)));
if (GtN(E_2796, 6D)) {
Call(rep_29, V.Undef, ((V)(m_2798)), Fn((V _arrowThis2806, int _argc2799, V k_2805, V _a2802, V _a2803, V _a2804, V[] _rest2800) => {
MC[] _mc2809 = _mc;
IC[] _ic2808 = _ic;
double f_2807 = 0;
f_2807 = ((ToNum(Add(k_2805, ((V)(0.5)))) / m_2798) + ((ToNum(Call(R_2746, V.Undef)) - 0.5) * 0.15));
InvokeC(ER_2784, "line", ref _mc2809[193], Arr(Call(add_30, V.Undef, GetI(GetC(F_2791, "q", ref _ic2808[459]), 0), Call(mul_32, V.Undef, Call(sub_31, V.Undef, GetI(GetC(F_2791, "q", ref _ic2808[460]), 3), GetI(GetC(F_2791, "q", ref _ic2808[461]), 0)), ((V)(f_2807)))), Call(add_30, V.Undef, GetI(GetC(F_2791, "q", ref _ic2808[462]), 1), Call(mul_32, V.Undef, Call(sub_31, V.Undef, GetI(GetC(F_2791, "q", ref _ic2808[463]), 2), GetI(GetC(F_2791, "q", ref _ic2808[464]), 1)), ((V)(f_2807))))), GetC(F_2791, "n", ref _ic2808[465]), ((V)(0.18)));
return default;
}, 1, "", true));
}
}
return default;
}, 1, "", true));
Call(on_2745, V.Undef, S_2775, Arr(G1_2781, G2_2782, KN_2783, ER_2784));
return default;
}
if (((SEq(GetC(S_2775, "col", ref _ic2780[467]), SHE_2748) || SEq(GetC(S_2775, "col", ref _ic2780[468]), Call(mix_19, V.Undef, SHE_2748, ((V)("#ffffff")), ((V)(0.15))))) || SEq(GetC(S_2775, "col", ref _ic2780[469]), Call(mix_19, V.Undef, SHE_2748, ((V)("#ffffff")), ((V)(0.12)))))) {
V T1_2811 = default;
V T2_2812 = default;
V Ls_2813 = default;
T1_2811 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[121], _ln[121], ((V)(0.55))));
T2_2812 = Call(dec_24, V.Undef, ((V)("#cbbfa8")), Lit(ref _sh[122], _ln[122], ((V)(0.4))));
Ls_2813 = Arr(T1_2811, T2_2812);
InvokeC(GetC(S_2775, "faces", ref _ic2780[473]), "forEach", ref _mc2810[195], Fn((V _arrowThis2821, int _argc2814, V F_2820, V _a2817, V _a2818, V _a2819, V[] _rest2815) => {
IC[] _ic2824 = _ic;
V G_2822 = default;
double A_2823 = 0;
if (Truthy(GetC(F_2820, "cap", ref _ic2824[470]))) {
return default;
}
G_2822 = Call(fr2_39, V.Undef, F_2820);
A_2823 = System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_2822, "P", ref _ic2824[471]))));
if ((A_2823 < 40D)) {
return default;
}
Call(dots_48, V.Undef, T1_2811, F_2820, ((V)(3D)), ((V)(0.8)), Lit(ref _sh[123], _ln[123], ((V)(0.94)), ((V)(1D)), ((V)(6D))));
Call(dots_48, V.Undef, T2_2812, F_2820, ((V)(3D)), ((V)(0.45)), Lit(ref _sh[124], _ln[124], ((V)(0.94)), ((V)(1D)), ((V)(5D)), Arr(((V)(1.5)), ((V)(1.2)))));
Call(wavy_46, V.Undef, T2_2812, F_2820, FnTup((V _arrowThis2833, int _argc2825, V t_2831, V G2_2832, V _a2829, V _a2830, V[] _rest2826) => {
IC[] _ic2835 = _ic;
V E_2834 = default;
E_2834 = Call(ext2_44, V.Undef, GetC(G2_2832, "P", ref _ic2835[472]));
return new Tup(((V)(((-ToNum(E_2834)) + ((2D * ToNum(E_2834)) * ToNum(t_2831))))), ((V)(((FdLibm.Sin((ToNum(t_2831) * 40D)) * 0.7) + ((ToNum(Call(R_2746, V.Undef)) - 0.5) * 4D)))));
return default;
}, 2, "", true), ((V)(40D)), ((V)(0.3)));
return default;
}, 1, "", true));
if ((GtN(GetI(L_2777, 3), 40D) && ((ToNum(GetI(L_2777, 1)) - ToNum(GetI(L_2777, 0))) > 55D))) {
V LS_2836 = default;
V LH_2837 = default;
V BK_2838 = default;
LS_2836 = Call(dec_24, V.Undef, ((V)("#8a4a22")));
LH_2837 = Call(dec_24, V.Undef, ((V)("#c27a45")), Lit(ref _sh[125], _ln[125], ((V)(0.6))));
BK_2838 = Call(dec_24, V.Undef, ((V)("#e2b14a")), Lit(ref _sh[126], _ln[126], ((V)(1D))));
InvokeC(Arr(((V)((-17D))), ((V)(17D))), "forEach", ref _mc2810[206], Fn((V _arrowThis2846, int _argc2839, V xc_2845, V _a2842, V _a2843, V _a2844, V[] _rest2840) => {
MC[] _mc2887 = _mc;
IC[] _ic2886 = _ic;
double x0_2847 = 0;
V x1_2848 = default;
V fc_2849 = default;
x0_2847 = (ToNum(xc_2845) - 2.6);
x1_2848 = Add(xc_2845, ((V)(2.6)));
InvokeC(GetC(S_2775, "faces", ref _ic2886[481]), "forEach", ref _mc2887[201], Fn((V _arrowThis2857, int _argc2850, V F_2856, V _a2853, V _a2854, V _a2855, V[] _rest2851) => {
MC[] _mc2869 = _mc;
IC[] _ic2860 = _ic;
V xs_2858 = default;
V q_2859 = default;
if (Truthy(GetC(F_2856, "cap", ref _ic2860[474]))) {
return default;
}
xs_2858 = InvokeC(GetC(F_2856, "q", ref _ic2860[475]), "map", ref _mc2869[196], Fn((V _arrowThis2868, int _argc2861, V q_2867, V _a2864, V _a2865, V _a2866, V[] _rest2862) => {
return GetI(q_2867, 0);
}, 1, "", true));
if ((Lt(InvokeSpread(GV("Math", ref _ic2860[476]), "max", new ArrBuilder().Spread(xs_2858).V), x1_2848) || GtN(InvokeSpread(GV("Math", ref _ic2860[477]), "min", new ArrBuilder().Spread(xs_2858).V), x0_2847))) {
return default;
}
q_2859 = InvokeC(GetC(F_2856, "q", ref _ic2860[478]), "map", ref _mc2869[197], FnTup((V _arrowThis2877, int _argc2870, V p_2876, V _a2873, V _a2874, V _a2875, V[] _rest2871) => {
return new Tup(((V)(Max(x0_2847, Min(ToNum(x1_2848), ToNum(GetI(p_2876, 0)))))), GetI(p_2876, 1), GetI(p_2876, 2));
}, 1, "", true));
InvokeC(LS_2836, "poly", ref _mc2869[198], q_2859, GetC(F_2856, "n", ref _ic2860[479]));
InvokeC(LH_2837, "line", ref _mc2869[200], InvokeC(Arr(GetI(q_2859, 0), GetI(q_2859, 1)), "map", ref _mc2869[199], FnTup((V _arrowThis2885, int _argc2878, V p_2884, V _a2881, V _a2882, V _a2883, V[] _rest2879) => {
return new Tup(((V)((x0_2847 + 0.6))), GetI(p_2884, 1), GetI(p_2884, 2));
}, 1, "", true)), GetC(F_2856, "n", ref _ic2860[480]), ((V)(0.25)));
return default;
}, 1, "", true));
fc_2849 = GetI(InvokeC(InvokeC(GetC(S_2775, "faces", ref _ic2886[491]), "filter", ref _mc2887[202], Fn((V _arrowThis2905, int _argc2898, V F_2904, V _a2901, V _a2902, V _a2903, V[] _rest2899) => {
IC[] _ic2906 = _ic;
return (((!(Truthy(GetC(F_2904, "cap", ref _ic2906[488]))) && (System.Math.Abs(ToNum(GetI(GetC(F_2904, "n", ref _ic2906[489]), 0))) < 0.01)) && GtN(GetI(GetC(F_2904, "n", ref _ic2906[490]), 2), 0.5)) ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc2887[203], Fn((V _arrowThis2896, int _argc2888, V a_2894, V b_2895, V _a2892, V _a2893, V[] _rest2889) => {
IC[] _ic2897 = _ic;
return ((V)((ToNum(InvokeSpread(GV("Math", ref _ic2897[484]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(b_2895, "q", ref _ic2897[482]), 1), GetI(GetC(b_2895, "q", ref _ic2897[483]), 0))).V)) - ToNum(InvokeSpread(GV("Math", ref _ic2897[487]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(a_2894, "q", ref _ic2897[485]), 1), GetI(GetC(a_2894, "q", ref _ic2897[486]), 0))).V)))));
}, 2, "", true)), 0);
if (Truthy(fc_2849)) {
Tup m0_2907 = default;
V v_2908 = default;
V c_2909 = default;
V u_2910 = default;
m0_2907 = CallT(add_30, V.Undef, GetI(GetC(fc_2849, "q", ref _ic2886[492]), 0), Call(mul_32, V.Undef, Call(sub_31, V.Undef, GetI(GetC(fc_2849, "q", ref _ic2886[493]), 1), GetI(GetC(fc_2849, "q", ref _ic2886[494]), 0)), ((V)(0.62))));
v_2908 = Call(nz_35, V.Undef, Call(sub_31, V.Undef, GetI(GetC(fc_2849, "q", ref _ic2886[495]), 1), GetI(GetC(fc_2849, "q", ref _ic2886[496]), 0)));
c_2909 = Arr(xc_2845, m0_2907.Get(1), m0_2907.Get(2));
u_2910 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)));
InvokeC(BK_2838, "line", ref _mc2887[204], Arr(Call(add_30, V.Undef, c_2909, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2910, ((V)((-3.2)))), Call(mul_32, V.Undef, v_2908, ((V)((-2D)))))), Call(add_30, V.Undef, c_2909, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2910, ((V)(3.2))), Call(mul_32, V.Undef, v_2908, ((V)((-2D)))))), Call(add_30, V.Undef, c_2909, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2910, ((V)(3.2))), Call(mul_32, V.Undef, v_2908, ((V)(2D))))), Call(add_30, V.Undef, c_2909, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2910, ((V)((-3.2)))), Call(mul_32, V.Undef, v_2908, ((V)(2D))))), Call(add_30, V.Undef, c_2909, Call(add_30, V.Undef, Call(mul_32, V.Undef, u_2910, ((V)((-3.2)))), Call(mul_32, V.Undef, v_2908, ((V)((-2D))))))), GetC(fc_2849, "n", ref _ic2886[497]), ((V)(0.6)));
InvokeC(BK_2838, "line", ref _mc2887[205], Arr(Call(add_30, V.Undef, c_2909, Call(mul_32, V.Undef, v_2908, ((V)((-2D))))), Call(add_30, V.Undef, c_2909, Call(mul_32, V.Undef, v_2908, ((V)(2D))))), GetC(fc_2849, "n", ref _ic2886[498]), ((V)(0.4)));
}
return default;
}, 1, "", true));
InvokeC(Ls_2813, "push", ref _mc2810[207], LS_2836, LH_2837, BK_2838);
}
Call(on_2745, V.Undef, S_2775, Ls_2813);
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
SetC(N_21, "shear25", Fn((V _arrowThis2918, int _argc2911, V S_2917, V _a2914, V _a2915, V _a2916, V[] _rest2912) => {
MC[] _mc2921 = _mc;
IC[] _ic2941 = _ic;
V B_2919 = default;
V D_2920 = default;
B_2919 = InvokeC(N_21, "shearChair", ref _mc2921[209], S_2917);
D_2920 = Object_assign(NewObj(0).V, B_2919);
SetC(D_2920, "layers", InvokeC(GetC(B_2919, "layers", ref _ic2941[499]), "map", ref _mc2921[211], Fn((V _arrowThis2930, int _argc2922, V L_2928, V i_2929, V _a2926, V _a2927, V[] _rest2923) => {
return Object_assign(NewObj(0).V, L_2928, Lit(ref _sh[127], _ln[127], Fn((V _arrowThis2938, int _argc2931, V P_2937, V _a2934, V _a2935, V _a2936, V[] _rest2932) => {
MC[] _mc2940 = _mc;
V o_2939 = default;
o_2939 = InvokeC(L_2928, "build", ref _mc2940[210], P_2937);
Call(shearTex_74, V.Undef, o_2939, P_2937, i_2929);
return o_2939;
return default;
}, 1, "build", true)));
}, 2, "", true)), ref _ic2941[500]);
return D_2920;
return default;
}, 1, "", true), ref _ic115[501]);
isDec_75 = Fn((V _arrowThis2949, int _argc2942, V S_2948, V _a2945, V _a2946, V _a2947, V[] _rest2943) => {
IC[] _ic2950 = _ic;
return (((SEqN(GetC(S_2948, "cv", ref _ic2950[502]), 0D) ? V.True : V.False) is var _t2951 && !Truthy(_t2951) ? _t2951 : GetC(S_2948, "noOut", ref _ic2950[503])) is var _t2952 && !Truthy(_t2952) ? _t2952 : (!(Truthy(GetC(S_2948, "mat", ref _ic2950[504]))) ? V.True : V.False));
}, 1, "", true);
lumOf_76 = Fn((V _arrowThis2960, int _argc2953, V c_2959, V _a2956, V _a2957, V _a2958, V[] _rest2954) => {
MC[] _mc2964 = _mc;
V m_2961 = default;
double n_2962 = 0;
m_2961 = InvokeC(NewRegExp(RX0, "^#([0-9a-f]{6})$", "i"), "exec", ref _mc2964[212], (c_2959 is var _t2963 && Truthy(_t2963) ? _t2963 : ((V)(""))));
if (!(Truthy(m_2961))) {
return ((V)(0.5));
}
n_2962 = ParseInt(GetI(m_2961, 1), ((V)(16D)));
return ((V)(((((((double)(ToInt32(((double)(ToInt32(n_2962) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D))) * 0.3) + (((double)(ToInt32(((double)(ToInt32(n_2962) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))) * 0.59)) + (((double)(ToInt32(n_2962) & ToInt32(255D))) * 0.11)) / 255D)));
return default;
}, 1, "", true);
mtex_77 = Fn((V _arrowThis2974, int _argc2965, V o_2971, V tag_2972, V opt_2973, V _a2970, V[] _rest2966) => {
MC[] _mc2979 = _mc;
V on_2975 = default;
V R_2976 = default;
V list_2977 = default;
opt_2973 = (opt_2973 is var _t2978 && Truthy(_t2978) ? _t2978 : NewObj(0).V);
on_2975 = Call(glue_27, V.Undef, o_2971);
R_2976 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("mt25").V(tag_2972).End())));
list_2977 = InvokeC(o_2971, "slice", ref _mc2979[213]);
InvokeC(list_2977, "forEach", ref _mc2979[223], Fn((V _arrowThis2987, int _argc2980, V S_2986, V _a2983, V _a2984, V _a2985, V[] _rest2981) => {
MC[] _mc3033 = _mc;
IC[] _ic2988 = _ic;
if (Truthy((((((((S_2986 is var _t2989 && !Truthy(_t2989) ? _t2989 : GetC(S_2986, "faces", ref _ic2988[505])) is var _t2990 && !Truthy(_t2990) ? _t2990 : (!(Truthy(GetC(S_2986, "par", ref _ic2988[506]))) ? V.True : V.False)) is var _t2991 && !Truthy(_t2991) ? _t2991 : (!(Truthy(GetC(S_2986, "emit", ref _ic2988[507]))) ? V.True : V.False)) is var _t2992 && !Truthy(_t2992) ? _t2992 : (!GetC(S_2986, "op", ref _ic2988[508]).IsNullish ? V.True : V.False)) is var _t2993 && !Truthy(_t2993) ? _t2993 : (LtN(GetC(S_2986, "op", ref _ic2988[509]), 0.95) ? V.True : V.False)) is var _t2994 && !Truthy(_t2994) ? _t2994 : (!(Truthy(Call(isDec_75, V.Undef, S_2986))) ? V.True : V.False)) is var _t2995 && !Truthy(_t2995) ? _t2995 : (!SEqN(GetC(S_2986, "cv", ref _ic2988[510]), 0D) ? V.True : V.False)))) {
Tup L_2996 = default;
double h_2997 = 0;
double w_2998 = 0;
L_2996 = CallT(bbS_38, V.Undef, S_2986);
h_2997 = (ToNum(L_2996.Get(3)) - ToNum(L_2996.Get(2)));
w_2998 = Max((ToNum(L_2996.Get(1)) - ToNum(L_2996.Get(0))), (ToNum(L_2996.Get(5)) - ToNum(L_2996.Get(4))));
if (((h_2997 > 6D) && (w_2998 > 3D))) {
V GL_2999 = default;
V GD_3000 = default;
GL_2999 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[128], _ln[128], ((V)(0.6))));
GD_3000 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[129], _ln[129], ((V)(0.35))));
InvokeC(Call(sides_51, V.Undef, S_2986, ((V)(2D))), "forEach", ref _mc3033[222], Fn((V _arrowThis3008, int _argc3001, V F_3007, V _a3004, V _a3005, V _a3006, V[] _rest3002) => {
MC[] _mc3024 = _mc;
IC[] _ic3023 = _ic;
V G_3009 = default;
V xs_3010 = default;
V ys_3011 = default;
double W_3012 = 0;
double H_3013 = 0;
double fz_3014 = 0;
G_3009 = Call(fr2_39, V.Undef, F_3007);
xs_3010 = InvokeC(GetC(G_3009, "P", ref _ic3023[511]), "map", ref _mc3024[214], Fn((V _arrowThis3022, int _argc3015, V q_3021, V _a3018, V _a3019, V _a3020, V[] _rest3016) => {
return GetI(q_3021, 0);
}, 1, "", true));
ys_3011 = InvokeC(GetC(G_3009, "P", ref _ic3023[512]), "map", ref _mc3024[215], Fn((V _arrowThis3032, int _argc3025, V q_3031, V _a3028, V _a3029, V _a3030, V[] _rest3026) => {
return GetI(q_3031, 1);
}, 1, "", true));
W_3012 = (ToNum(InvokeSpread(GV("Math", ref _ic3023[513]), "max", new ArrBuilder().Spread(xs_3010).V)) - ToNum(InvokeSpread(GV("Math", ref _ic3023[514]), "min", new ArrBuilder().Spread(xs_3010).V)));
H_3013 = (ToNum(InvokeSpread(GV("Math", ref _ic3023[515]), "max", new ArrBuilder().Spread(ys_3011).V)) - ToNum(InvokeSpread(GV("Math", ref _ic3023[516]), "min", new ArrBuilder().Spread(ys_3011).V)));
if (((H_3013 < 5D) || (W_3012 < 0.8))) {
return default;
}
fz_3014 = (ToNum(GetI(GetC(F_3007, "n", ref _ic3023[517]), 2)) - (ToNum(GetI(GetC(F_3007, "n", ref _ic3023[518]), 0)) * 0.6));
if ((fz_3014 > 0.75)) {
InvokeC(GL_2999, "line", ref _mc3024[218], Arr(InvokeC(G_3009, "at", ref _mc3024[216], ((V)(0D)), ((V)(((-H_3013) * 0.42)))), InvokeC(G_3009, "at", ref _mc3024[217], ((V)(0D)), ((V)((H_3013 * 0.42))))), GetC(G_3009, "n", ref _ic3023[519]), ((V)(Min((W_3012 * 0.5), 0.9))));
} else {
if (((fz_3014 > 0.2) && (fz_3014 < 0.45))) {
InvokeC(GD_3000, "line", ref _mc3024[221], Arr(InvokeC(G_3009, "at", ref _mc3024[219], ((V)(0D)), ((V)(((-H_3013) * 0.3)))), InvokeC(G_3009, "at", ref _mc3024[220], ((V)(0D)), ((V)((H_3013 * 0.38))))), GetC(G_3009, "n", ref _ic3023[520]), ((V)(Min((W_3012 * 0.4), 0.45))));
}
}
return default;
}, 1, "", true));
Call(on_2975, V.Undef, S_2986, Arr(GL_2999, GD_3000));
}
}
return default;
}, 1, "", true));
InvokeC(list_2977, "forEach", ref _mc2979[242], Fn((V _arrowThis3041, int _argc3034, V S_3040, V _a3037, V _a3038, V _a3039, V[] _rest3035) => {
MC[] _mc3080 = _mc;
IC[] _ic3050 = _ic;
Tup L_3042 = default;
double sz_3043 = 0;
V mat_3044 = default;
V lu_3045 = default;
V big_3046 = default;
V Ls_3047 = default;
V hiC_3048 = default;
V loC_3049 = default;
if (Truthy(((((((((!(Truthy(S_3040)) || !(Truthy(GetC(S_3040, "faces", ref _ic3050[521])))) ? V.True : V.False) is var _t3051 && Truthy(_t3051) ? _t3051 : GetC(S_3040, "par", ref _ic3050[522])) is var _t3052 && Truthy(_t3052) ? _t3052 : GetC(S_3040, "emit", ref _ic3050[523])) is var _t3053 && Truthy(_t3053) ? _t3053 : GetC(S_3040, "noTex", ref _ic3050[524])) is var _t3054 && Truthy(_t3054) ? _t3054 : ((!GetC(S_3040, "op", ref _ic3050[525]).IsNullish && LtN(GetC(S_3040, "op", ref _ic3050[526]), 0.95)) ? V.True : V.False)) is var _t3055 && Truthy(_t3055) ? _t3055 : Call(isDec_75, V.Undef, S_3040)) is var _t3056 && Truthy(_t3056) ? _t3056 : (SEqN(GetC(S_3040, "cv", ref _ic3050[527]), 0D) ? V.True : V.False)))) {
return default;
}
L_3042 = CallT(bbS_38, V.Undef, S_3040);
sz_3043 = Max((ToNum(L_3042.Get(1)) - ToNum(L_3042.Get(0))), (ToNum(L_3042.Get(3)) - ToNum(L_3042.Get(2))), (ToNum(L_3042.Get(5)) - ToNum(L_3042.Get(4))));
if (Lt(((V)(sz_3043)), (GetC(opt_2973, "min", ref _ic3050[528]) is var _t3057 && Truthy(_t3057) ? _t3057 : ((V)(3.5))))) {
return default;
}
mat_3044 = (GetC(S_3040, "mat", ref _ic3050[529]) is var _t3058 && Truthy(_t3058) ? _t3058 : ((V)((Truthy(GetC(S_3040, "shine", ref _ic3050[530])) ? "metal" : ""))));
lu_3045 = Call(lumOf_76, V.Undef, GetC(S_3040, "col", ref _ic3050[531]));
big_3046 = Fn((V _arrowThis3066, int _argc3059, V F_3065, V _a3062, V _a3063, V _a3064, V[] _rest3060) => {
IC[] _ic3067 = _ic;
return (Gt(((V)(System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(Call(fr2_39, V.Undef, F_3065), "P", ref _ic3067[532])))))), (GetC(opt_2973, "amin", ref _ic3067[533]) is var _t3068 && Truthy(_t3068) ? _t3068 : ((V)(14D)))) ? V.True : V.False);
}, 1, "", true);
Ls_3047 = Arr();
hiC_3048 = Call(mix_19, V.Undef, GetC(S_3040, "col", ref _ic3050[534]), ((V)("#ffffff")), ((V)(0.55)));
loC_3049 = Call(shade_18, V.Undef, GetC(S_3040, "col", ref _ic3050[535]), ((V)((GtN(lu_3045, 0.6) ? 0.78 : 0.6))));
if (SEqS(mat_3044, "metal")) {
V BR1_3069 = default;
V BR2_3070 = default;
V CL_3071 = default;
BR1_3069 = Call(dec_24, V.Undef, hiC_3048, Lit(ref _sh[130], _ln[130], ((V)(0.32))));
BR2_3070 = Call(dec_24, V.Undef, loC_3049, Lit(ref _sh[131], _ln[131], ((V)(0.28))));
CL_3071 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[132], _ln[132], ((V)(0.55))));
InvokeC(GetC(S_3040, "faces", ref _ic3050[536]), "forEach", ref _mc3080[224], Fn((V _arrowThis3079, int _argc3072, V F_3078, V _a3075, V _a3076, V _a3077, V[] _rest3073) => {
if (!(Truthy(Call(big_3046, V.Undef, F_3078)))) {
return default;
}
Call(grain_67, V.Undef, BR1_3069, BR2_3070, F_3078, R_2976, ((V)(Max(0.8, (sz_3043 / 26D)))));
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_3040, ((V)(2D))), "forEach", ref _mc3080[225], Fn((V _arrowThis3088, int _argc3081, V F_3087, V _a3084, V _a3085, V _a3086, V[] _rest3082) => {
IC[] _ic3089 = _ic;
if (Truthy(((GtN(GetI(GetC(F_3087, "n", ref _ic3089[537]), 1), 0.6) ? V.True : V.False) is var _t3090 && !Truthy(_t3090) ? _t3090 : Call(big_3046, V.Undef, F_3087)))) {
Call(outline_47, V.Undef, CL_3071, F_3087, ((V)(0.94)), ((V)(0.3)));
}
return default;
}, 1, "", true));
InvokeC(Ls_3047, "push", ref _mc3080[226], BR1_3069, BR2_3070, CL_3071);
} else {
if (SEqS(mat_3044, "wood")) {
V G1_3091 = default;
V G2_3092 = default;
V KN_3093 = default;
G1_3091 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3040, "col", ref _ic3050[538]), ((V)(0.7))), Lit(ref _sh[133], _ln[133], ((V)(0.45))));
G2_3092 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3040, "col", ref _ic3050[539]), ((V)("#ffffff")), ((V)(0.25))), Lit(ref _sh[134], _ln[134], ((V)(0.35))));
KN_3093 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3040, "col", ref _ic3050[540]), ((V)(0.5))), Lit(ref _sh[135], _ln[135], ((V)(0.65))));
InvokeC(GetC(S_3040, "faces", ref _ic3050[541]), "forEach", ref _mc3080[227], Fn((V _arrowThis3101, int _argc3094, V F_3100, V _a3097, V _a3098, V _a3099, V[] _rest3095) => {
if (Truthy(Call(big_3046, V.Undef, F_3100))) {
Call(grain_67, V.Undef, G1_3091, G2_3092, F_3100, R_2976, ((V)(1.5)), KN_3093);
}
return default;
}, 1, "", true));
InvokeC(Ls_3047, "push", ref _mc3080[228], G1_3091, G2_3092, KN_3093);
} else {
if ((SEqS(mat_3044, "cer") || SEqS(mat_3044, "stone"))) {
V SP1_3102 = default;
V SP2_3103 = default;
V VN_3104 = default;
V CL_3105 = default;
SP1_3102 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3040, "col", ref _ic3050[542]), ((V)(0.7))), Lit(ref _sh[136], _ln[136], ((V)(0.5))));
SP2_3103 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3040, "col", ref _ic3050[543]), ((V)("#ffffff")), ((V)(0.5))), Lit(ref _sh[137], _ln[137], ((V)(0.5))));
VN_3104 = Call(dec_24, V.Undef, (GtN(lu_3045, 0.55) ? Call(shade_18, V.Undef, GetC(S_3040, "col", ref _ic3050[544]), ((V)(0.72))) : Call(mix_19, V.Undef, GetC(S_3040, "col", ref _ic3050[545]), ((V)("#ffffff")), ((V)(0.35)))), Lit(ref _sh[138], _ln[138], ((V)(0.4))));
CL_3105 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[139], _ln[139], ((V)(0.4))));
InvokeC(GetC(S_3040, "faces", ref _ic3050[550]), "forEach", ref _mc3080[230], Fn((V _arrowThis3113, int _argc3106, V F_3112, V _a3109, V _a3110, V _a3111, V[] _rest3107) => {
IC[] _ic3119 = _ic;
V G_3114 = default;
double A_3115 = 0;
V P2_3116 = default;
V E_3117 = default;
double n_3118 = 0;
G_3114 = Call(fr2_39, V.Undef, F_3112);
A_3115 = System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_3114, "P", ref _ic3119[546]))));
if (Lt(((V)(A_3115)), (GetC(opt_2973, "amin", ref _ic3119[547]) is var _t3120 && Truthy(_t3120) ? _t3120 : ((V)(14D))))) {
return default;
}
P2_3116 = Call(shrinkP_41, V.Undef, GetC(G_3114, "P", ref _ic3119[548]), ((V)(0.9)));
E_3117 = Call(ext2_44, V.Undef, P2_3116);
n_3118 = Min(26D, Round((A_3115 / 9D)));
Call(rep_29, V.Undef, ((V)(n_3118)), Fn((V _arrowThis3128, int _argc3121, V k_3127, V _a3124, V _a3125, V _a3126, V[] _rest3122) => {
MC[] _mc3130 = _mc;
IC[] _ic3131 = _ic;
V q_3129 = default;
q_3129 = Arr(((V)((((ToNum(Call(R_2976, V.Undef)) - 0.5) * 2D) * ToNum(E_3117)))), ((V)((((ToNum(Call(R_2976, V.Undef)) - 0.5) * 2D) * ToNum(E_3117)))));
if (Truthy(Call(inP_43, V.Undef, P2_3116, q_3129))) {
Call(spot_25, V.Undef, (NumTruthy((ToNum(k_3127) % 3D)) ? SP1_3102 : SP2_3103), InvokeC(G_3114, "at", ref _mc3130[229], GetI(q_3129, 0), GetI(q_3129, 1)), GetC(G_3114, "n", ref _ic3131[549]), ((V)((0.18 + (ToNum(Call(R_2976, V.Undef)) * 0.32)))), ((V)((0.15 + (ToNum(Call(R_2976, V.Undef)) * 0.2)))), ((V)((ToNum(Call(R_2976, V.Undef)) * 3D))), ((V)(5D)));
}
return default;
}, 1, "", true));
if (((A_3115 > 60D) && LtN(Call(R_2976, V.Undef), 0.7))) {
double ph_3132 = 0;
double s_3133 = 0;
double th_3134 = 0;
ph_3132 = (ToNum(Call(R_2976, V.Undef)) * 6D);
s_3133 = ((ToNum(Call(R_2976, V.Undef)) - 0.5) * ToNum(E_3117));
th_3134 = (ToNum(Call(R_2976, V.Undef)) * PI_22);
Call(wavy_46, V.Undef, VN_3104, F_3112, FnTup((V _arrowThis3142, int _argc3135, V t_3141, V _a3138, V _a3139, V _a3140, V[] _rest3136) => {
double u_3143 = 0;
double w_3144 = 0;
u_3143 = ((-ToNum(E_3117)) + ((2D * ToNum(E_3117)) * ToNum(t_3141)));
w_3144 = (s_3133 + ((FdLibm.Sin(((u_3143 * 0.2) + ph_3132)) * ToNum(E_3117)) * 0.12));
return new Tup(((V)(((u_3143 * FdLibm.Cos(th_3134)) - (w_3144 * FdLibm.Sin(th_3134))))), ((V)(((u_3143 * FdLibm.Sin(th_3134)) + (w_3144 * FdLibm.Cos(th_3134))))));
return default;
}, 1, "", true), ((V)(24D)), ((V)(0.3)), ((V)(1D)));
}
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_3040, ((V)(2D))), "forEach", ref _mc3080[231], Fn((V _arrowThis3152, int _argc3145, V F_3151, V _a3148, V _a3149, V _a3150, V[] _rest3146) => {
IC[] _ic3153 = _ic;
if (Truthy(((GtN(GetI(GetC(F_3151, "n", ref _ic3153[551]), 1), 0.6) ? V.True : V.False) is var _t3154 && !Truthy(_t3154) ? _t3154 : Call(big_3046, V.Undef, F_3151)))) {
Call(outline_47, V.Undef, CL_3105, F_3151, ((V)(0.95)), ((V)(0.25)));
}
return default;
}, 1, "", true));
InvokeC(Ls_3047, "push", ref _mc3080[232], SP1_3102, SP2_3103, VN_3104, CL_3105);
} else {
if ((SEqS(mat_3044, "fab") || SEqS(mat_3044, "lea"))) {
if (Truthy((GetC(opt_2973, "boucle", ref _ic3050[552]) is var _t3155 && !Truthy(_t3155) ? _t3155 : (SEqS(mat_3044, "fab") ? V.True : V.False)))) {
V D1_3156 = default;
V D2_3157 = default;
D1_3156 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3040, "col", ref _ic3050[553]), ((V)("#ffffff")), ((V)(0.6))), Lit(ref _sh[140], _ln[140], ((V)(0.6))));
D2_3157 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3040, "col", ref _ic3050[554]), ((V)(0.84))), Lit(ref _sh[141], _ln[141], ((V)(0.5))));
InvokeC(GetC(S_3040, "faces", ref _ic3050[556]), "forEach", ref _mc3080[233], Fn((V _arrowThis3165, int _argc3158, V F_3164, V _a3161, V _a3162, V _a3163, V[] _rest3159) => {
IC[] _ic3166 = _ic;
if ((!(Truthy(Call(big_3046, V.Undef, F_3164))) || LtN(GetI(GetC(F_3164, "n", ref _ic3166[555]), 1), (-0.3)))) {
return default;
}
Call(dots_48, V.Undef, D1_3156, F_3164, ((V)(2.8)), ((V)(0.6)), Lit(ref _sh[142], _ln[142], ((V)(0.92)), ((V)(1D)), ((V)(5D))));
Call(dots_48, V.Undef, D2_3157, F_3164, ((V)(2.8)), ((V)(0.42)), Lit(ref _sh[143], _ln[143], ((V)(0.92)), ((V)(1D)), ((V)(5D)), Arr(((V)(1.4)), ((V)(1.1)))));
return default;
}, 1, "", true));
InvokeC(Ls_3047, "push", ref _mc3080[234], D1_3156, D2_3157);
} else {
V W1_3167 = default;
V W2_3168 = default;
W1_3167 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3040, "col", ref _ic3050[557]), ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[144], _ln[144], ((V)(0.28))));
W2_3168 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3040, "col", ref _ic3050[558]), ((V)(0.8))), Lit(ref _sh[145], _ln[145], ((V)(0.28))));
InvokeC(GetC(S_3040, "faces", ref _ic3050[559]), "forEach", ref _mc3080[235], Fn((V _arrowThis3176, int _argc3169, V F_3175, V _a3172, V _a3173, V _a3174, V[] _rest3170) => {
if (!(Truthy(Call(big_3046, V.Undef, F_3175)))) {
return default;
}
Call(hatch_45, V.Undef, W1_3167, F_3175, ((V)(0D)), ((V)(1.4)), ((V)(0.22)), Lit(ref _sh[146], _ln[146], ((V)(0.97))));
Call(hatch_45, V.Undef, W2_3168, F_3175, ((V)((PI_22 / 2D))), ((V)(1.4)), ((V)(0.22)), Lit(ref _sh[147], _ln[147], ((V)(0.97))));
return default;
}, 1, "", true));
InvokeC(Ls_3047, "push", ref _mc3080[236], W1_3167, W2_3168);
}
} else {
if ((sz_3043 > 6D)) {
V SH_3177 = default;
V SD_3178 = default;
SH_3177 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[148], _ln[148], ((V)((GtN(lu_3045, 0.6) ? 0.45 : 0.25)))));
SD_3178 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3040, "col", ref _ic3050[560]), ((V)(0.8))), Lit(ref _sh[149], _ln[149], ((V)(0.25))));
InvokeC(Call(caps_50, V.Undef, S_3040, ((V)(2D))), "forEach", ref _mc3080[237], Fn((V _arrowThis3186, int _argc3179, V F_3185, V _a3182, V _a3183, V _a3184, V[] _rest3180) => {
IC[] _ic3187 = _ic;
if (Truthy(((GtN(GetI(GetC(F_3185, "n", ref _ic3187[561]), 1), 0.6) ? V.True : V.False) is var _t3188 && !Truthy(_t3188) ? _t3188 : Call(big_3046, V.Undef, F_3185)))) {
Call(outline_47, V.Undef, SH_3177, F_3185, ((V)(0.93)), ((V)(0.3)));
Call(wavy_46, V.Undef, SH_3177, F_3185, FnTup((V _arrowThis3197, int _argc3189, V t_3195, V G_3196, V _a3193, V _a3194, V[] _rest3190) => {
IC[] _ic3199 = _ic;
V E_3198 = default;
E_3198 = Call(ext2_44, V.Undef, GetC(G_3196, "P", ref _ic3199[562]));
return new Tup(((V)((((-ToNum(E_3198)) * 0.6) + ((ToNum(E_3198) * 0.9) * ToNum(t_3195))))), ((V)((((-ToNum(E_3198)) * 0.25) + ((ToNum(E_3198) * 0.5) * ToNum(t_3195))))));
return default;
}, 2, "", true), ((V)(8D)), ((V)(0.7)), ((V)(1D)));
}
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_3040, ((V)(2D))), "forEach", ref _mc3080[240], Fn((V _arrowThis3207, int _argc3200, V F_3206, V _a3203, V _a3204, V _a3205, V[] _rest3201) => {
IC[] _ic3208 = _ic;
if (Truthy(((((System.Math.Abs(ToNum(GetI(GetC(F_3206, "n", ref _ic3208[563]), 1))) < 0.3) ? V.True : V.False) is var _t3209 && !Truthy(_t3209) ? _t3209 : Call(big_3046, V.Undef, F_3206)) is var _t3210 && !Truthy(_t3210) ? _t3210 : (GtN(GetI(GetC(F_3206, "n", ref _ic3208[564]), 2), 0.3) ? V.True : V.False)))) {
Call(wavy_46, V.Undef, SD_3178, F_3206, FnTup((V _arrowThis3219, int _argc3211, V t_3217, V G_3218, V _a3215, V _a3216, V[] _rest3212) => {
MC[] _mc3231 = _mc;
IC[] _ic3230 = _ic;
V xs_3220 = default;
V ys_3221 = default;
xs_3220 = InvokeC(GetC(G_3218, "P", ref _ic3230[565]), "map", ref _mc3231[238], Fn((V _arrowThis3229, int _argc3222, V q_3228, V _a3225, V _a3226, V _a3227, V[] _rest3223) => {
return GetI(q_3228, 0);
}, 1, "", true));
ys_3221 = InvokeC(GetC(G_3218, "P", ref _ic3230[566]), "map", ref _mc3231[239], Fn((V _arrowThis3239, int _argc3232, V q_3238, V _a3235, V _a3236, V _a3237, V[] _rest3233) => {
return GetI(q_3238, 1);
}, 1, "", true));
return new Tup(((V)(((ToNum(InvokeSpread(GV("Math", ref _ic3230[567]), "min", new ArrBuilder().Spread(xs_3220).V)) * 0.9) + (((ToNum(InvokeSpread(GV("Math", ref _ic3230[568]), "max", new ArrBuilder().Spread(xs_3220).V)) - ToNum(InvokeSpread(GV("Math", ref _ic3230[569]), "min", new ArrBuilder().Spread(xs_3220).V))) * 0.9) * ToNum(t_3217))))), ((V)((ToNum(InvokeSpread(GV("Math", ref _ic3230[570]), "min", new ArrBuilder().Spread(ys_3221).V)) * 0.7))));
return default;
}, 2, "", true), ((V)(4D)), ((V)(0.5)), ((V)(1D)));
}
return default;
}, 1, "", true));
InvokeC(Ls_3047, "push", ref _mc3080[241], SH_3177, SD_3178);
}
}
}
}
}
if (Truthy(GetLen(Ls_3047))) {
Call(on_2975, V.Undef, S_3040, Ls_3047);
}
return default;
}, 1, "", true));
return default;
}, 3, "", true);
texWrap_78 = Fn((V _arrowThis3250, int _argc3240, V src_3246, V tag_3247, V opt_3248, V more_3249, V[] _rest3241) => {
return Fn((V _arrowThis3258, int _argc3251, V S_3257, V _a3254, V _a3255, V _a3256, V[] _rest3252) => {
MC[] _mc3289 = _mc;
IC[] _ic3261 = _ic;
V B_3259 = default;
V D_3260 = default;
B_3259 = InvokeK(N_21, src_3246, S_3257);
D_3260 = Object_assign(NewObj(0).V, B_3259);
if (Truthy(GetC(B_3259, "build", ref _ic3261[571]))) {
SetC(D_3260, "build", Fn((V _arrowThis3269, int _argc3262, V _a3264, V _a3265, V _a3266, V _a3267, V[] _rest3263) => {
V o_3270 = default;
V a_3268 = default;
a_3268 = RestArgs(0, _argc3262, _a3264, _a3265, _a3266, _a3267, _rest3263);
o_3270 = InvokeSpread(B_3259, "build", new ArrBuilder().Spread(a_3268).V);
Call(mtex_77, V.Undef, o_3270, tag_3247, opt_3248);
if (Truthy(more_3249)) {
Call(more_3249, V.Undef, o_3270, GetI(a_3268, 0));
}
return o_3270;
return default;
}, 1, "", true), ref _ic3261[572]);
}
if (Truthy(GetC(B_3259, "layers", ref _ic3261[573]))) {
SetC(D_3260, "layers", InvokeC(GetC(B_3259, "layers", ref _ic3261[574]), "map", ref _mc3289[243], Fn((V _arrowThis3279, int _argc3271, V L_3277, V i_3278, V _a3275, V _a3276, V[] _rest3272) => {
return Object_assign(NewObj(0).V, L_3277, Lit(ref _sh[150], _ln[150], Fn((V _arrowThis3287, int _argc3280, V _a3282, V _a3283, V _a3284, V _a3285, V[] _rest3281) => {
V o_3288 = default;
V a_3286 = default;
a_3286 = RestArgs(0, _argc3280, _a3282, _a3283, _a3284, _a3285, _rest3281);
o_3288 = InvokeSpread(L_3277, "build", new ArrBuilder().Spread(a_3286).V);
Call(mtex_77, V.Undef, o_3288, Add(tag_3247, i_3278), opt_3248);
if (Truthy(more_3249)) {
Call(more_3249, V.Undef, o_3288, GetI(a_3286, 0), i_3278);
}
return o_3288;
return default;
}, 1, "build", true)));
}, 2, "", true)), ref _ic3261[575]);
}
return D_3260;
return default;
}, 1, "", true);
}, 4, "", true);
SetC(N_21, "bio25", Call(texWrap_78, V.Undef, ((V)("bio24")), ((V)("bio"))), ref _ic115[576]);
SetC(N_21, "terra25x", Call(texWrap_78, V.Undef, ((V)("terra25")), ((V)("ter")), Lit(ref _sh[151], _ln[151], ((V)(3D)))), ref _ic115[577]);
SetC(N_21, "chrono25x", Call(texWrap_78, V.Undef, ((V)("chrono25")), ((V)("chr")), Lit(ref _sh[152], _ln[152], ((V)(3D)))), ref _ic115[578]);
SetC(N_21, "lev25x", Call(texWrap_78, V.Undef, ((V)("lev24")), ((V)("lev"))), ref _ic115[579]);
SetC(N_21, "ikebana25x", Call(texWrap_78, V.Undef, ((V)("ikebana25")), ((V)("ike")), Lit(ref _sh[153], _ln[153], ((V)(2.5)), ((V)(8D)))), ref _ic115[580]);
SetC(N_21, "alab25", Call(texWrap_78, V.Undef, ((V)("alab24")), ((V)("ala"))), ref _ic115[581]);
SetC(N_21, "cloudPitP", Fn((V _arrowThis3297, int _argc3290, V S_3296, V _a3293, V _a3294, V _a3295, V[] _rest3291) => {
MC[] _mc3301 = _mc;
IC[] _ic3360 = _ic;
V B_3298 = default;
V D_3299 = default;
V pk_3300 = default;
B_3298 = InvokeC(N_21, "cloudPit", ref _mc3301[244], S_3296);
D_3299 = Object_assign(NewObj(0).V, B_3298);
pk_3300 = Fn((V _arrowThis3309, int _argc3302, V o_3308, V _a3305, V _a3306, V _a3307, V[] _rest3303) => {
MC[] _mc3359 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(o_3308, "filter", ref _mc3359[245], Fn((V _arrowThis3355, int _argc3348, V S2_3354, V _a3351, V _a3352, V _a3353, V[] _rest3349) => {
IC[] _ic3356 = _ic;
return ((S2_3354 is var _t3357 && !Truthy(_t3357) ? _t3357 : GetC(S2_3354, "pts", ref _ic3356[594])) is var _t3358 && !Truthy(_t3358) ? _t3358 : (SEqS(GetC(S2_3354, "mat", ref _ic3356[595]), "fab") ? V.True : V.False));
}, 1, "", true)), "map", ref _mc3359[246], Fn((V _arrowThis3347, int _argc3340, V S2_3346, V _a3343, V _a3344, V _a3345, V[] _rest3341) => {
return Lit(ref _sh[154], _ln[154], S2_3346, Call(bbS_38, V.Undef, S2_3346));
}, 1, "", true)), "filter", ref _mc3359[247], Fn((V _arrowThis3337, int _argc3330, V b_3336, V _a3333, V _a3334, V _a3335, V[] _rest3331) => {
IC[] _ic3338 = _ic;
return (GetC(GetC(b_3336, "S", ref _ic3338[590]), "par", ref _ic3338[591]) is var _t3339 && !Truthy(_t3339) ? _t3339 : ((System.Math.Abs(((ToNum(GetI(GetC(b_3336, "L", ref _ic3338[592]), 3)) - ToNum(GetI(GetC(b_3336, "L", ref _ic3338[593]), 2))) - 18.4)) < 2D) ? V.True : V.False));
}, 1, "", true)), "sort", ref _mc3359[248], Fn((V _arrowThis3328, int _argc3320, V a_3326, V b_3327, V _a3324, V _a3325, V[] _rest3321) => {
IC[] _ic3329 = _ic;
return ((V)((ToNum(GetI(GetC(a_3326, "L", ref _ic3329[588]), 0)) - ToNum(GetI(GetC(b_3327, "L", ref _ic3329[589]), 0)))));
}, 2, "", true)), "forEach", ref _mc3359[249], Fn((V _arrowThis3318, int _argc3310, V b_3316, V i_3317, V _a3314, V _a3315, V[] _rest3311) => {
IC[] _ic3319 = _ic;
SetC(GetC(b_3316, "S", ref _ic3319[582]), "noTex", ((V)(1D)), ref _ic3319[583]);
SetC(GetC(b_3316, "S", ref _ic3319[584]), "col", ((V)((Truthy(i_3317) ? "#f3ede2" : "#b5562f"))), ref _ic3319[585]);
SetC(GetC(b_3316, "S", ref _ic3319[586]), "pk", ((V)((Truthy(i_3317) ? "fur" : "cable"))), ref _ic3319[587]);
return default;
}, 2, "", true));
return o_3308;
return default;
}, 1, "", true);
if (Truthy(GetC(B_3298, "build", ref _ic3360[596]))) {
SetC(D_3299, "build", Fn((V _arrowThis3368, int _argc3361, V P_3367, V _a3364, V _a3365, V _a3366, V[] _rest3362) => {
MC[] _mc3369 = _mc;
return Call(pk_3300, V.Undef, InvokeC(B_3298, "build", ref _mc3369[250], P_3367));
}, 1, "", true), ref _ic3360[597]);
}
if (Truthy(GetC(B_3298, "layers", ref _ic3360[598]))) {
SetC(D_3299, "layers", InvokeC(GetC(B_3298, "layers", ref _ic3360[599]), "map", ref _mc3301[252], Fn((V _arrowThis3377, int _argc3370, V L_3376, V _a3373, V _a3374, V _a3375, V[] _rest3371) => {
return Object_assign(NewObj(0).V, L_3376, Lit(ref _sh[155], _ln[155], Fn((V _arrowThis3385, int _argc3378, V P_3384, V _a3381, V _a3382, V _a3383, V[] _rest3379) => {
MC[] _mc3386 = _mc;
return Call(pk_3300, V.Undef, InvokeC(L_3376, "build", ref _mc3386[251], P_3384));
}, 1, "build", true)));
}, 1, "", true)), ref _ic3360[600]);
}
return D_3299;
return default;
}, 1, "", true), ref _ic115[601]);
pitPil_79 = Fn((V _arrowThis3394, int _argc3387, V o_3393, V _a3390, V _a3391, V _a3392, V[] _rest3388) => {
MC[] _mc3439 = _mc;
V on_3395 = default;
V R_3396 = default;
on_3395 = Call(glue_27, V.Undef, o_3393);
R_3396 = Call(R0_28, V.Undef, ((V)("pk25")));
InvokeC(InvokeC(o_3393, "filter", ref _mc3439[255], Fn((V _arrowThis3436, int _argc3429, V S_3435, V _a3432, V _a3433, V _a3434, V[] _rest3430) => {
IC[] _ic3437 = _ic;
return (S_3435 is var _t3438 && !Truthy(_t3438) ? _t3438 : GetC(S_3435, "pk", ref _ic3437[608]));
}, 1, "", true)), "forEach", ref _mc3439[256], Fn((V _arrowThis3404, int _argc3397, V S_3403, V _a3400, V _a3401, V _a3402, V[] _rest3398) => {
MC[] _mc3418 = _mc;
IC[] _ic3406 = _ic;
V L_3405 = default;
L_3405 = Call(bbS_38, V.Undef, S_3403);
if (SEqS(GetC(S_3403, "pk", ref _ic3406[602]), "cable")) {
V CB_3407 = default;
V CL_3408 = default;
V RB_3409 = default;
CB_3407 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3403, "col", ref _ic3406[603]), ((V)(0.72))), Lit(ref _sh[156], _ln[156], ((V)(0.75))));
CL_3408 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3403, "col", ref _ic3406[604]), ((V)("#ffffff")), ((V)(0.25))), Lit(ref _sh[157], _ln[157], ((V)(0.6))));
RB_3409 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3403, "col", ref _ic3406[605]), ((V)(0.85))), Lit(ref _sh[158], _ln[158], ((V)(0.5))));
InvokeC(GetC(S_3403, "faces", ref _ic3406[606]), "forEach", ref _mc3418[253], Fn((V _arrowThis3417, int _argc3410, V F_3416, V _a3413, V _a3414, V _a3415, V[] _rest3411) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_3416, ((V)(2D)))))) {
return default;
}
Call(hatch_45, V.Undef, RB_3409, F_3416, ((V)((PI_22 / 2D))), ((V)(1.2)), ((V)(0.3)), Lit(ref _sh[159], _ln[159], ((V)(0.95))));
Call(hatch_45, V.Undef, CB_3407, F_3416, ((V)(((PI_22 / 2D) - 0.7))), ((V)(2.4)), ((V)(0.5)), Lit(ref _sh[160], _ln[160], ((V)(0.95))));
Call(hatch_45, V.Undef, CL_3408, F_3416, ((V)(((PI_22 / 2D) + 0.7))), ((V)(2.4)), ((V)(0.4)), Lit(ref _sh[161], _ln[161], ((V)(0.95)), ((V)(1.2))));
return default;
}, 1, "", true));
Call(on_3395, V.Undef, S_3403, Arr(RB_3409, CB_3407, CL_3408));
} else {
V F1_3419 = default;
V F2_3420 = default;
F1_3419 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[162], _ln[162], ((V)(0.7))));
F2_3420 = Call(dec_24, V.Undef, ((V)("#d9cfbe")), Lit(ref _sh[163], _ln[163], ((V)(0.6))));
InvokeC(GetC(S_3403, "faces", ref _ic3406[607]), "forEach", ref _mc3418[254], Fn((V _arrowThis3428, int _argc3421, V F_3427, V _a3424, V _a3425, V _a3426, V[] _rest3422) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_3427, ((V)(3D)))))) {
return default;
}
Call(dots_48, V.Undef, F1_3419, F_3427, ((V)(1.1)), ((V)(0.5)), Lit(ref _sh[164], _ln[164], ((V)(0.96)), ((V)(1D)), ((V)(5D))));
Call(dots_48, V.Undef, F2_3420, F_3427, ((V)(1.1)), ((V)(0.35)), Lit(ref _sh[165], _ln[165], ((V)(0.96)), ((V)(1D)), ((V)(5D)), Arr(((V)(0.55)), ((V)(0.45)))));
return default;
}, 1, "", true));
Call(on_3395, V.Undef, S_3403, Arr(F1_3419, F2_3420));
}
return default;
}, 1, "", true));
return default;
}, 1, "", true);
SetC(N_21, "cloudPit25", Call(texWrap_78, V.Undef, ((V)("cloudPitP")), ((V)("pit")), Lit(ref _sh[166], _ln[166], ((V)(1D)), ((V)(30D))), Fn((V _arrowThis3449, int _argc3440, V o_3446, V P_3447, V li_3448, V _a3445, V[] _rest3441) => {
MC[] _mc3473 = _mc;
IC[] _ic3518 = _ic;
V on_3450 = default;
Call(pitPil_79, V.Undef, o_3446);
if (!li_3448.IsNullish) {
return default;
}
on_3450 = Call(glue_27, V.Undef, o_3446);
InvokeC(InvokeC(o_3446, "filter", ref _mc3473[257], Fn((V _arrowThis3469, int _argc3462, V S_3468, V _a3465, V _a3466, V _a3467, V[] _rest3463) => {
IC[] _ic3470 = _ic;
return ((((!(Truthy(GetC(S_3468, "par", ref _ic3470[610]))) && SEqS(GetC(S_3468, "mat", ref _ic3470[611]), "fab")) ? V.True : V.False) is var _t3471 && !Truthy(_t3471) ? _t3471 : GetC(S_3468, "pts", ref _ic3470[612])) is var _t3472 && !Truthy(_t3472) ? _t3472 : (((ToNum(GetLen(GetC(S_3468, "pts", ref _ic3470[613]))) % 5D) == 0D) ? V.True : V.False));
}, 1, "", true)), "forEach", ref _mc3473[258], Fn((V _arrowThis3458, int _argc3451, V S_3457, V _a3454, V _a3455, V _a3456, V[] _rest3452) => {
IC[] _ic3461 = _ic;
Tup L_3459 = default;
V WL_3460 = default;
L_3459 = CallT(bbS_38, V.Undef, S_3457);
if (((ToNum(L_3459.Get(3)) - ToNum(L_3459.Get(2))) > 25D)) {
return default;
}
WL_3460 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3457, "col", ref _ic3461[609]), ((V)(0.8))), Lit(ref _sh[167], _ln[167], ((V)(0.6))));
Call(ringL_49, V.Undef, WL_3460, S_3457, ((V)(3D)), ((V)(5D)), ((V)(0.6)), ((V)(0.6)));
Call(on_3450, V.Undef, S_3457, Arr(WL_3460));
return default;
}, 1, "", true));
{
V bp_3474 = default;
bp_3474 = GetI(InvokeC(InvokeC(InvokeC(InvokeC(o_3446, "filter", ref _mc3473[259], Fn((V _arrowThis3509, int _argc3502, V S_3508, V _a3505, V _a3506, V _a3507, V[] _rest3503) => {
IC[] _ic3510 = _ic;
return ((!(Truthy(GetC(S_3508, "par", ref _ic3510[620]))) && SEqS(GetC(S_3508, "mat", ref _ic3510[621]), "fab")) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc3473[260], Fn((V _arrowThis3501, int _argc3494, V S_3500, V _a3497, V _a3498, V _a3499, V[] _rest3495) => {
return Lit(ref _sh[168], _ln[168], S_3500, Call(bbS_38, V.Undef, S_3500));
}, 1, "", true)), "filter", ref _mc3473[261], Fn((V _arrowThis3492, int _argc3485, V b_3491, V _a3488, V _a3489, V _a3490, V[] _rest3486) => {
IC[] _ic3493 = _ic;
return (((ToNum(GetI(GetC(b_3491, "L", ref _ic3493[618]), 3)) - ToNum(GetI(GetC(b_3491, "L", ref _ic3493[619]), 2))) > 25D) ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc3473[262], Fn((V _arrowThis3483, int _argc3475, V a_3481, V b_3482, V _a3479, V _a3480, V[] _rest3476) => {
IC[] _ic3484 = _ic;
return ((V)((System.Math.Abs((ToNum(Add(GetI(GetC(a_3481, "L", ref _ic3484[614]), 0), GetI(GetC(a_3481, "L", ref _ic3484[615]), 1))) / 2D)) - System.Math.Abs((ToNum(Add(GetI(GetC(b_3482, "L", ref _ic3484[616]), 0), GetI(GetC(b_3482, "L", ref _ic3484[617]), 1))) / 2D)))));
}, 2, "", true)), 0);
if (Truthy(bp_3474)) {
V TC_3511 = default;
V TH_3512 = default;
V K1_3513 = default;
V K2_3514 = default;
double cx_3515 = 0;
double x0_3516 = 0;
double x1_3517 = 0;
TC_3511 = ((V)("#c9a35a"));
TH_3512 = Call(dec_24, V.Undef, TC_3511);
K1_3513 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3511, ((V)(0.78))), Lit(ref _sh[169], _ln[169], ((V)(0.7))));
K2_3514 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, TC_3511, ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[170], _ln[170], ((V)(0.55))));
cx_3515 = (ToNum(Add(GetI(GetC(bp_3474, "L", ref _ic3518[622]), 0), GetI(GetC(bp_3474, "L", ref _ic3518[623]), 1))) / 2D);
x0_3516 = (cx_3515 - 11D);
x1_3517 = (cx_3515 + 11D);
InvokeC(GetC(GetC(bp_3474, "S", ref _ic3518[633]), "faces", ref _ic3518[634]), "forEach", ref _mc3473[266], Fn((V _arrowThis3526, int _argc3519, V F_3525, V _a3522, V _a3523, V _a3524, V[] _rest3520) => {
MC[] _mc3538 = _mc;
IC[] _ic3529 = _ic;
V xs_3527 = default;
V q_3528 = default;
if (LtN(GetI(GetC(F_3525, "n", ref _ic3529[624]), 1), (-0.2))) {
return default;
}
xs_3527 = InvokeC(GetC(F_3525, "q", ref _ic3529[625]), "map", ref _mc3538[263], Fn((V _arrowThis3537, int _argc3530, V q_3536, V _a3533, V _a3534, V _a3535, V[] _rest3531) => {
return GetI(q_3536, 0);
}, 1, "", true));
if ((LtN(InvokeSpread(GV("Math", ref _ic3529[626]), "max", new ArrBuilder().Spread(xs_3527).V), x0_3516) || GtN(InvokeSpread(GV("Math", ref _ic3529[627]), "min", new ArrBuilder().Spread(xs_3527).V), x1_3517))) {
return default;
}
if ((LtN(GetI(GetC(F_3525, "n", ref _ic3529[628]), 1), 0.5) && LtN(GetI(GetC(F_3525, "n", ref _ic3529[629]), 2), 0.2))) {
return default;
}
q_3528 = InvokeC(GetC(F_3525, "q", ref _ic3529[630]), "map", ref _mc3538[264], FnTup((V _arrowThis3546, int _argc3539, V p_3545, V _a3542, V _a3543, V _a3544, V[] _rest3540) => {
return new Tup(((V)(Max(x0_3516, Min(x1_3517, ToNum(GetI(p_3545, 0)))))), GetI(p_3545, 1), GetI(p_3545, 2));
}, 1, "", true));
InvokeC(TH_3512, "poly", ref _mc3538[265], q_3528, GetC(F_3525, "n", ref _ic3529[631]));
Call(hatch_45, V.Undef, Arr(K1_3513, K2_3514), Lit(ref _sh[171], _ln[171], q_3528, GetC(F_3525, "n", ref _ic3529[632])), ((V)((PI_22 / 2D))), ((V)(1.8)), ((V)(0.7)), Lit(ref _sh[172], _ln[172], ((V)(0.95))));
return default;
}, 1, "", true));
Call(on_3450, V.Undef, GetC(bp_3474, "S", ref _ic3518[635]), Arr(TH_3512, K1_3513, K2_3514));
}
}
return default;
}, 3, "", true)), ref _ic115[636]);
roles_80 = Fn((V _arrowThis3555, int _argc3547, V o_3553, V P_3554, V _a3551, V _a3552, V[] _rest3548) => {
MC[] _mc3583 = _mc;
return InvokeC(InvokeC(o_3553, "filter", ref _mc3583[267], Fn((V _arrowThis3577, int _argc3570, V S_3576, V _a3573, V _a3574, V _a3575, V[] _rest3571) => {
IC[] _ic3578 = _ic;
return ((((S_3576 is var _t3579 && !Truthy(_t3579) ? _t3579 : GetC(S_3576, "pts", ref _ic3578[646])) is var _t3580 && !Truthy(_t3580) ? _t3580 : GetLen(GetC(S_3576, "pts", ref _ic3578[647]))) is var _t3581 && !Truthy(_t3581) ? _t3581 : (!(Truthy(GetC(S_3576, "par", ref _ic3578[648]))) ? V.True : V.False)) is var _t3582 && !Truthy(_t3582) ? _t3582 : (!(Truthy(GetC(S_3576, "emit", ref _ic3578[649]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _mc3583[268], Fn((V _arrowThis3563, int _argc3556, V S_3562, V _a3559, V _a3560, V _a3561, V[] _rest3557) => {
IC[] _ic3569 = _ic;
V L_3564 = default;
double w_3565 = 0;
double h_3566 = 0;
double d_3567 = 0;
V r_3568 = default;
L_3564 = Call(bbS_38, V.Undef, S_3562);
w_3565 = (ToNum(GetI(L_3564, 1)) - ToNum(GetI(L_3564, 0)));
h_3566 = (ToNum(GetI(L_3564, 3)) - ToNum(GetI(L_3564, 2)));
d_3567 = (ToNum(GetI(L_3564, 5)) - ToNum(GetI(L_3564, 4)));
r_3568 = ((V)((((SEq(GetC(S_3562, "col", ref _ic3569[644]), GetC(P_3554, "aL", ref _ic3569[645])) && GtN(GetI(L_3564, 5), 15D)) && (h_3566 < 22D)) ? "seat" : (((SEq(GetC(S_3562, "col", ref _ic3569[642]), GetC(P_3554, "aL", ref _ic3569[643])) && LtN(GetI(L_3564, 5), 0D)) && (h_3566 > 30D)) ? "back" : (SEq(GetC(S_3562, "col", ref _ic3569[640]), GetC(P_3554, "a", ref _ic3569[641])) ? ((((h_3566 < 16D) && (d_3567 > 50D)) && (w_3565 < 34D)) ? "roll" : (((w_3565 < 34D) && (d_3567 > 50D)) ? "arm" : "slab")) : (((((!(Truthy(Call(isFab_52, V.Undef, S_3562, P_3554))) && SEqS(GetC(S_3562, "mat", ref _ic3569[639]), "fab")) && (w_3565 > 17D)) && (w_3565 < 28D)) && (d_3567 < 11D)) ? "pil" : (((SEqS(GetC(S_3562, "mat", ref _ic3569[638]), "metal") && LtN(GetI(L_3564, 2), 0.5)) && (w_3565 < 8D)) ? "leg" : (((SEqS(GetC(S_3562, "mat", ref _ic3569[637]), "metal") && (w_3565 > 40D)) && (h_3566 < 4D)) ? "rail" : ""))))))));
return Lit(ref _sh[173], _ln[173], S_3562, L_3564, r_3568);
return default;
}, 1, "", true));
}, 2, "", true);
UPH_81 = Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
bigF_82 = Fn((V _arrowThis3592, int _argc3584, V F_3590, V a_3591, V _a3588, V _a3589, V[] _rest3585) => {
IC[] _ic3593 = _ic;
return (Gt(((V)(System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(Call(fr2_39, V.Undef, F_3590), "P", ref _ic3593[650])))))), a_3591) ? V.True : V.False);
}, 2, "", true);
fleck_83 = Fn((V _arrowThis3606, int _argc3594, V D1_3600, V D2_3601, V F_3602, V R_3603, V[] _rest3595) => {
IC[] _ic3611 = _ic;
V G_3607 = default;
V P2_3608 = default;
V E_3609 = default;
double n_3610 = 0;
V dens_3604 = default;
V r_3605 = default;
dens_3604 = (_argc3594 > 4 ? _rest3595[0] : V.Undef);
r_3605 = (_argc3594 > 5 ? _rest3595[1] : V.Undef);
G_3607 = Call(fr2_39, V.Undef, F_3602);
P2_3608 = Call(shrinkP_41, V.Undef, GetC(G_3607, "P", ref _ic3611[651]), ((V)(0.92)));
E_3609 = Call(ext2_44, V.Undef, P2_3608);
n_3610 = Min(40D, Round((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(G_3607, "P", ref _ic3611[652])))) * ToNum(dens_3604))));
Call(rep_29, V.Undef, ((V)(n_3610)), Fn((V _arrowThis3619, int _argc3612, V k_3618, V _a3615, V _a3616, V _a3617, V[] _rest3613) => {
MC[] _mc3622 = _mc;
IC[] _ic3623 = _ic;
V q_3620 = default;
q_3620 = Arr(((V)((((ToNum(Call(R_3603, V.Undef)) - 0.5) * 2D) * ToNum(E_3609)))), ((V)((((ToNum(Call(R_3603, V.Undef)) - 0.5) * 2D) * ToNum(E_3609)))));
if (Truthy(Call(inP_43, V.Undef, P2_3608, q_3620))) {
double rr_3621 = 0;
rr_3621 = (ToNum(r_3605) * (0.7 + (ToNum(Call(R_3603, V.Undef)) * 0.6)));
Call(spot_25, V.Undef, (NumTruthy((ToNum(k_3618) % 2D)) ? D2_3601 : D1_3600), InvokeC(G_3607, "at", ref _mc3622[269], GetI(q_3620, 0), GetI(q_3620, 1)), GetC(G_3607, "n", ref _ic3623[653]), ((V)(rr_3621)), ((V)((rr_3621 * 0.85))), ((V)(0D)), ((V)(6D)));
}
return default;
}, 1, "", true));
return default;
}, 6, "", true);
WH2_84 = FnTup((V _arrowThis3631, int _argc3624, V G_3630, V _a3627, V _a3628, V _a3629, V[] _rest3625) => {
MC[] _mc3643 = _mc;
IC[] _ic3642 = _ic;
V xs_3632 = default;
V ys_3633 = default;
xs_3632 = InvokeC(GetC(G_3630, "P", ref _ic3642[654]), "map", ref _mc3643[270], Fn((V _arrowThis3641, int _argc3634, V q_3640, V _a3637, V _a3638, V _a3639, V[] _rest3635) => {
return GetI(q_3640, 0);
}, 1, "", true));
ys_3633 = InvokeC(GetC(G_3630, "P", ref _ic3642[655]), "map", ref _mc3643[271], Fn((V _arrowThis3651, int _argc3644, V q_3650, V _a3647, V _a3648, V _a3649, V[] _rest3645) => {
return GetI(q_3650, 1);
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeSpread(GV("Math", ref _ic3642[656]), "max", new ArrBuilder().Spread(xs_3632).V)) - ToNum(InvokeSpread(GV("Math", ref _ic3642[657]), "min", new ArrBuilder().Spread(xs_3632).V))))), ((V)((ToNum(InvokeSpread(GV("Math", ref _ic3642[658]), "max", new ArrBuilder().Spread(ys_3633).V)) - ToNum(InvokeSpread(GV("Math", ref _ic3642[659]), "min", new ArrBuilder().Spread(ys_3633).V))))));
return default;
}, 1, "", true);
crease_85 = Fn((V _arrowThis3665, int _argc3652, V D_3658, V F_3659, V R_3660, V n_3661, V[] _rest3653) => {
V sx_3662 = default;
V sy_3663 = default;
V l_3664 = default;
sx_3662 = (_argc3652 > 4 ? _rest3653[0] : V.Undef);
sy_3663 = (_argc3652 > 5 ? _rest3653[1] : V.Undef);
l_3664 = (_argc3652 > 6 ? _rest3653[2] : V.Undef);
return Call(rep_29, V.Undef, n_3661, Fn((V _arrowThis3672, int _argc3666, V _a3668, V _a3669, V _a3670, V _a3671, V[] _rest3667) => {
double a_3673 = 0;
double b_3674 = 0;
double th_3675 = 0;
double ll_3676 = 0;
a_3673 = ((ToNum(Call(R_3660, V.Undef)) - 0.5) * ToNum(sx_3662));
b_3674 = ((ToNum(Call(R_3660, V.Undef)) - 0.5) * ToNum(sy_3663));
th_3675 = (ToNum(Call(R_3660, V.Undef)) * PI_22);
ll_3676 = (ToNum(l_3664) * (0.6 + (ToNum(Call(R_3660, V.Undef)) * 0.8)));
Call(wavy_46, V.Undef, D_3658, F_3659, FnTup((V _arrowThis3684, int _argc3677, V t_3683, V _a3680, V _a3681, V _a3682, V[] _rest3678) => {
return new Tup(((V)(((a_3673 + ((FdLibm.Cos(th_3675) * ll_3676) * (ToNum(t_3683) - 0.5))) + (FdLibm.Sin((ToNum(t_3683) * PI_22)) * 1.1)))), ((V)((b_3674 + ((FdLibm.Sin(th_3675) * ll_3676) * (ToNum(t_3683) - 0.5))))));
}, 1, "", true), ((V)(10D)), ((V)(0.55)), ((V)(1D)));
return default;
}, 0, "", true));
}, 7, "", true);
frontF_86 = Fn((V _arrowThis3692, int _argc3685, V S_3691, V _a3688, V _a3689, V _a3690, V[] _rest3686) => {
MC[] _mc3712 = _mc;
return GetI(InvokeC(InvokeC(Call(sides_51, V.Undef, S_3691, ((V)(3D))), "filter", ref _mc3712[272], Fn((V _arrowThis3710, int _argc3703, V F_3709, V _a3706, V _a3707, V _a3708, V[] _rest3704) => {
IC[] _ic3711 = _ic;
return (GtN(GetI(GetC(F_3709, "n", ref _ic3711[662]), 2), 0.7) ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc3712[273], Fn((V _arrowThis3701, int _argc3693, V a_3699, V b_3700, V _a3697, V _a3698, V[] _rest3694) => {
IC[] _ic3702 = _ic;
return ((V)((System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(Call(fr2_39, V.Undef, b_3700), "P", ref _ic3702[660])))) - System.Math.Abs(ToNum(Call(area_40, V.Undef, GetC(Call(fr2_39, V.Undef, a_3699), "P", ref _ic3702[661])))))));
}, 2, "", true)), 0);
}, 1, "", true);
stitchRing_87 = Fn((V _arrowThis3724, int _argc3713, V D_3719, V S_3720, V k_3721, V nr_3722, V[] _rest3714) => {
MC[] _mc3729 = _mc;
IC[] _ic3728 = _ic;
double n_3725 = 0;
V RG_3726 = default;
V c_3727 = default;
V w_3723 = default;
w_3723 = (_argc3713 > 4 ? _rest3714[0] : V.Undef);
n_3725 = (ToNum(GetLen(GetC(S_3720, "pts", ref _ic3728[663]))) / ToNum(nr_3722));
RG_3726 = InvokeC(GetC(S_3720, "pts", ref _ic3728[664]), "slice", ref _mc3729[274], ((V)((ToNum(k_3721) * n_3725))), ((V)((ToNum(Add(k_3721, ((V)(1D)))) * n_3725))));
c_3727 = InvokeC(RG_3726, "reduce", ref _mc3729[275], FnTup((V _arrowThis3738, int _argc3730, V a_3736, V p_3737, V _a3734, V _a3735, V[] _rest3731) => {
return CallT(add_30, V.Undef, a_3736, Call(mul_32, V.Undef, p_3737, ((V)((1D / ToNum(GetLen(RG_3726)))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
{
double i_3739 = 0;
i_3739 = 0D;
while (true) {
if (!((i_3739 < n_3725))) break;
V p_3741 = default;
V q_3742 = default;
V nn_3743 = default;
p_3741 = GetIdx(RG_3726, i_3739);
q_3742 = GetIdx(RG_3726, ((i_3739 + 1D) % n_3725));
nn_3743 = Call(nz_35, V.Undef, Call(sub_31, V.Undef, p_3741, c_3727));
InvokeC(D_3719, "line", ref _mc3729[276], Arr(Call(add_30, V.Undef, p_3741, Call(mul_32, V.Undef, nn_3743, ((V)(0.15)))), Call(add_30, V.Undef, q_3742, Call(mul_32, V.Undef, nn_3743, ((V)(0.15))))), nn_3743, (w_3723 is var _t3744 && Truthy(_t3744) ? _t3744 : ((V)(0.22))));
i_3739 = (i_3739 + 2D);
}
}
return default;
}, 5, "", true);
sideOf_88 = Fn((V _arrowThis3752, int _argc3745, V b_3751, V _a3748, V _a3749, V _a3750, V[] _rest3746) => {
IC[] _ic3753 = _ic;
return ((V)(Sign(ToNum(Add(GetI(GetC(b_3751, "L", ref _ic3753[665]), 0), GetI(GetC(b_3751, "L", ref _ic3753[666]), 1))))));
}, 1, "", true);
armThrow_89 = Fn((V _arrowThis3765, int _argc3754, V o_3760, V B_3761, V sg_3762, V TC_3763, V[] _rest3755) => {
MC[] _mc3795 = _mc;
IC[] _ic3827 = _ic;
V on_3766 = default;
V roll_3767 = default;
V S_3768 = default;
V L_3769 = default;
double zc_3770 = 0;
double z0_3771 = 0;
double z1_3772 = 0;
V TH_3773 = default;
V K1_3774 = default;
V ab_3775 = default;
V x_3776 = default;
V y1_3777 = default;
double y0_3778 = 0;
V wv_3779 = default;
V nn_3780 = default;
V Q_3781 = default;
V T2_3782 = default;
V K2_3783 = default;
V FD_3784 = default;
V FR_3785 = default;
V wk_3764 = default;
wk_3764 = (_argc3754 > 4 ? _rest3755[0] : V.Undef);
on_3766 = Call(glue_27, V.Undef, o_3760);
roll_3767 = InvokeC(B_3761, "find", ref _mc3795[277], Fn((V _arrowThis3793, int _argc3786, V b_3792, V _a3789, V _a3790, V _a3791, V[] _rest3787) => {
IC[] _ic3794 = _ic;
return ((SEqS(GetC(b_3792, "r", ref _ic3794[667]), "roll") && SEq(Call(sideOf_88, V.Undef, b_3792), sg_3762)) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(roll_3767))) {
return default;
}
{ V _t3796 = roll_3767;
if (_t3796.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3796));
{ V _t3797 = Get(_t3796, "S");
S_3768 = _t3797; }
{ V _t3798 = Get(_t3796, "L");
L_3769 = _t3798; } }
zc_3770 = (ToNum(Add(GetI(L_3769, 4), GetI(L_3769, 5))) / 2D);
z0_3771 = (zc_3770 - 2D);
z1_3772 = (zc_3770 + 20D);
TH_3773 = Call(dec_24, V.Undef, TC_3763);
K1_3774 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3763, ((V)(0.8))), Lit(ref _sh[175], _ln[175], ((V)(0.5))));
InvokeC(GetC(S_3768, "faces", ref _ic3827[678]), "forEach", ref _mc3795[281], Fn((V _arrowThis3806, int _argc3799, V F_3805, V _a3802, V _a3803, V _a3804, V[] _rest3800) => {
MC[] _mc3818 = _mc;
IC[] _ic3809 = _ic;
V zs_3807 = default;
V q_3808 = default;
if (Truthy(GetC(F_3805, "cap", ref _ic3809[668]))) {
return default;
}
zs_3807 = InvokeC(GetC(F_3805, "q", ref _ic3809[669]), "map", ref _mc3818[278], Fn((V _arrowThis3817, int _argc3810, V q_3816, V _a3813, V _a3814, V _a3815, V[] _rest3811) => {
return GetI(q_3816, 2);
}, 1, "", true));
if (((LtN(InvokeSpread(GV("Math", ref _ic3809[670]), "max", new ArrBuilder().Spread(zs_3807).V), z0_3771) || GtN(InvokeSpread(GV("Math", ref _ic3809[671]), "min", new ArrBuilder().Spread(zs_3807).V), z1_3772)) || ((ToNum(GetI(GetC(F_3805, "n", ref _ic3809[672]), 0)) * ToNum(sg_3762)) < (-0.3)))) {
return default;
}
q_3808 = InvokeC(GetC(F_3805, "q", ref _ic3809[673]), "map", ref _mc3818[279], FnTup((V _arrowThis3826, int _argc3819, V p_3825, V _a3822, V _a3823, V _a3824, V[] _rest3820) => {
return new Tup(GetI(p_3825, 0), GetI(p_3825, 1), ((V)(Max(z0_3771, Min(z1_3772, ToNum(GetI(p_3825, 2)))))));
}, 1, "", true));
if (((System.Math.Abs((ToNum(GetI(GetI(q_3808, 0), 2)) - ToNum(GetI(GetI(q_3808, 3), 2)))) + System.Math.Abs((ToNum(GetI(GetI(q_3808, 1), 2)) - ToNum(GetI(GetI(q_3808, 2), 2))))) < 0.5)) {
return default;
}
InvokeC(TH_3773, "poly", ref _mc3818[280], q_3808, GetC(F_3805, "n", ref _ic3809[674]));
if (SEqS(wk_3764, "fur")) {
Call(dots_48, V.Undef, K1_3774, Lit(ref _sh[176], _ln[176], q_3808, GetC(F_3805, "n", ref _ic3809[675])), ((V)(1.3)), ((V)(0.55)), Lit(ref _sh[177], _ln[177], ((V)(0.97)), ((V)(1D)), ((V)(5D))));
} else {
if (Truthy(wk_3764)) {
Call(hatch_45, V.Undef, K1_3774, Lit(ref _sh[178], _ln[178], q_3808, GetC(F_3805, "n", ref _ic3809[676])), ((V)(0D)), ((V)(1.7)), ((V)(0.35)), Lit(ref _sh[179], _ln[179], ((V)(0.97))));
Call(hatch_45, V.Undef, K1_3774, Lit(ref _sh[180], _ln[180], q_3808, GetC(F_3805, "n", ref _ic3809[677])), ((V)((PI_22 / 2D))), ((V)(1.7)), ((V)(0.35)), Lit(ref _sh[181], _ln[181], ((V)(0.97))));
}
}
return default;
}, 1, "", true));
Call(on_3766, V.Undef, S_3768, Arr(TH_3773, K1_3774));
ab_3775 = InvokeC(B_3761, "find", ref _mc3795[282], Fn((V _arrowThis3835, int _argc3828, V b_3834, V _a3831, V _a3832, V _a3833, V[] _rest3829) => {
IC[] _ic3836 = _ic;
return ((SEqS(GetC(b_3834, "r", ref _ic3836[679]), "arm") && SEq(Call(sideOf_88, V.Undef, b_3834), sg_3762)) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(ab_3775))) {
return default;
}
x_3776 = (LtN(sg_3762, 0D) ? GetI(GetC(ab_3775, "L", ref _ic3827[680]), 0) : GetI(GetC(ab_3775, "L", ref _ic3827[681]), 1));
y1_3777 = GetI(GetC(ab_3775, "L", ref _ic3827[682]), 3);
y0_3778 = (ToNum(y1_3777) - 18D);
wv_3779 = Fn((V _arrowThis3844, int _argc3837, V z_3843, V _a3840, V _a3841, V _a3842, V[] _rest3838) => {
return ((V)((y0_3778 + (FdLibm.Sin((ToNum(z_3843) * 0.7)) * 1.2))));
}, 1, "", true);
nn_3780 = Arr(sg_3762, ((V)(0D)), ((V)(0D)));
Q_3781 = Arr(Arr(x_3776, y1_3777, ((V)(z0_3771))), Arr(x_3776, y1_3777, ((V)(z1_3772))), Arr(x_3776, Call(wv_3779, V.Undef, ((V)(z1_3772))), ((V)((z1_3772 - 1.5)))), Arr(x_3776, Call(wv_3779, V.Undef, ((V)(z0_3771))), ((V)((z0_3771 + 1.5)))));
T2_3782 = Call(dec_24, V.Undef, TC_3763);
K2_3783 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3763, ((V)(0.8))), Lit(ref _sh[182], _ln[182], ((V)(0.5))));
FD_3784 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3763, ((V)(0.72))), Lit(ref _sh[183], _ln[183], ((V)(0.45))));
FR_3785 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, TC_3763, ((V)(0.86))));
InvokeC(T2_3782, "poly", ref _mc3795[283], Q_3781, nn_3780);
if (SEqS(wk_3764, "fur")) {
Call(dots_48, V.Undef, K2_3783, Lit(ref _sh[184], _ln[184], Q_3781, nn_3780), ((V)(1.3)), ((V)(0.55)), Lit(ref _sh[185], _ln[185], ((V)(0.96)), ((V)(1D)), ((V)(5D))));
} else {
if (Truthy(wk_3764)) {
Call(hatch_45, V.Undef, K2_3783, Lit(ref _sh[186], _ln[186], Q_3781, nn_3780), ((V)(0D)), ((V)(1.7)), ((V)(0.35)), Lit(ref _sh[187], _ln[187], ((V)(0.96))));
Call(hatch_45, V.Undef, K2_3783, Lit(ref _sh[188], _ln[188], Q_3781, nn_3780), ((V)((PI_22 / 2D))), ((V)(1.7)), ((V)(0.35)), Lit(ref _sh[189], _ln[189], ((V)(0.96))));
}
}
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis3852, int _argc3845, V i_3851, V _a3848, V _a3849, V _a3850, V[] _rest3846) => {
MC[] _mc3854 = _mc;
double z_3853 = 0;
z_3853 = ((z0_3771 + 3D) + ((ToNum(i_3851) * ((z1_3772 - z0_3771) - 6D)) / 4D));
InvokeC(FD_3784, "line", ref _mc3854[284], Arr(Arr(x_3776, ((V)((ToNum(y1_3777) - 1D))), ((V)(z_3853))), Arr(x_3776, Add(Call(wv_3779, V.Undef, ((V)(z_3853))), ((V)(1.5))), ((V)(z_3853)))), nn_3780, ((V)(0.5)));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(13D)), Fn((V _arrowThis3862, int _argc3855, V i_3861, V _a3858, V _a3859, V _a3860, V[] _rest3856) => {
MC[] _mc3864 = _mc;
double z_3863 = 0;
z_3863 = ((z0_3771 + 2D) + ((ToNum(i_3861) * ((z1_3772 - z0_3771) - 4D)) / 12D));
InvokeC(FR_3785, "line", ref _mc3864[285], Arr(Arr(x_3776, Add(Call(wv_3779, V.Undef, ((V)(z_3863))), ((V)(0.4))), ((V)(z_3863))), Arr(x_3776, ((V)((ToNum(Call(wv_3779, V.Undef, ((V)(z_3863)))) - 2.4))), ((V)((z_3863 + 0.2))))), nn_3780, ((V)(0.4)));
return default;
}, 1, "", true));
Call(on_3766, V.Undef, GetC(ab_3775, "S", ref _ic3827[683]), Arr(T2_3782, K2_3783, FD_3784, FR_3785));
return default;
}, 5, "", true);
rsWrap_90 = Fn((V _arrowThis3873, int _argc3865, V S_3871, V f_3872, V _a3869, V _a3870, V[] _rest3866) => {
MC[] _mc3876 = _mc;
IC[] _ic3887 = _ic;
V B_3874 = default;
V D_3875 = default;
B_3874 = InvokeC(N_21, "rsofa", ref _mc3876[286], S_3871);
D_3875 = Object_assign(NewObj(0).V, B_3874);
SetC(D_3875, "build", Fn((V _arrowThis3884, int _argc3877, V P_3883, V _a3880, V _a3881, V _a3882, V[] _rest3878) => {
MC[] _mc3886 = _mc;
V o_3885 = default;
o_3885 = InvokeC(B_3874, "build", ref _mc3886[287], P_3883);
Call(f_3872, V.Undef, o_3885, P_3883);
return o_3885;
return default;
}, 1, "", true), ref _ic3887[684]);
SetC(D_3875, "layers", InvokeC(Call(splitL_54, V.Undef, B_3874), "map", ref _mc3876[289], Fn((V _arrowThis3896, int _argc3888, V L_3894, V i_3895, V _a3892, V _a3893, V[] _rest3889) => {
return Object_assign(NewObj(0).V, L_3894, Lit(ref _sh[190], _ln[190], Fn((V _arrowThis3904, int _argc3897, V P_3903, V _a3900, V _a3901, V _a3902, V[] _rest3898) => {
MC[] _mc3906 = _mc;
V o_3905 = default;
o_3905 = InvokeC(L_3894, "build", ref _mc3906[288], P_3903);
Call(f_3872, V.Undef, o_3905, P_3903, i_3895);
return o_3905;
return default;
}, 1, "build", true)));
}, 2, "", true)), ref _ic3887[685]);
return D_3875;
return default;
}, 2, "", true);
plaidTex_91 = Fn((V _arrowThis3916, int _argc3907, V o_3913, V P_3914, V li_3915, V _a3912, V[] _rest3908) => {
MC[] _mc3986 = _mc;
IC[] _ic4029 = _ic;
V on_3917 = default;
V R_3918 = default;
V B_3919 = default;
V seats_3920 = default;
V backs_3921 = default;
on_3917 = Call(glue_27, V.Undef, o_3913);
R_3918 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("pl25").V((li_3915.IsNullish ? ((V)("m")) : li_3915)).End())));
B_3919 = Call(roles_80, V.Undef, o_3913, P_3914);
InvokeC(B_3919, "forEach", ref _mc3986[298], Fn((V _arrowThis3932, int _argc3922, V _a3924, V _a3925, V _a3926, V _a3927, V[] _rest3923) => {
MC[] _mc3958 = _mc;
IC[] _ic3938 = _ic;
V DK_3933 = default;
V LT_3934 = default;
V AC_3935 = default;
V PF_3936 = default;
V Ls_3937 = default;
V S_3929 = default;
V r_3931 = default;
if (_a3924.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a3924));
{ V _t3928 = Get(_a3924, "S");
S_3929 = _t3928; }
{ V _t3930 = Get(_a3924, "r");
r_3931 = _t3930; }
if (!(Truthy(GetK(UPH_81, r_3931)))) {
return default;
}
DK_3933 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, Call(shade_18, V.Undef, GetC(S_3929, "col", ref _ic3938[686]), ((V)(0.55))), ((V)("#2f4a36")), ((V)(0.5))), Lit(ref _sh[191], _ln[191], ((V)(0.42))));
LT_3934 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3929, "col", ref _ic3938[687]), ((V)("#fff3d6")), ((V)(0.6))), Lit(ref _sh[192], _ln[192], ((V)(0.5))));
AC_3935 = Call(dec_24, V.Undef, ((V)("#e7b648")), Lit(ref _sh[193], _ln[193], ((V)(0.55))));
PF_3936 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3929, "col", ref _ic3938[688]), ((V)("#ffffff")), ((V)(0.45))), Lit(ref _sh[194], _ln[194], ((V)(0.32))));
InvokeC(GetC(S_3929, "faces", ref _ic3938[690]), "forEach", ref _mc3958[291], Fn((V _arrowThis3946, int _argc3939, V F_3945, V _a3942, V _a3943, V _a3944, V[] _rest3940) => {
MC[] _mc3955 = _mc;
IC[] _ic3956 = _ic;
if (!(Truthy(Call(bigF_82, V.Undef, F_3945, ((V)(5D)))))) {
return default;
}
InvokeC(Arr(((V)(0D)), ((V)((PI_22 / 2D)))), "forEach", ref _mc3955[290], Fn((V _arrowThis3954, int _argc3947, V a_3953, V _a3950, V _a3951, V _a3952, V[] _rest3948) => {
Call(hatch_45, V.Undef, DK_3933, F_3945, a_3953, ((V)(9D)), ((V)(2.8)), Lit(ref _sh[195], _ln[195], ((V)(0.99))));
Call(hatch_45, V.Undef, LT_3934, F_3945, a_3953, ((V)(9D)), ((V)(0.35)), Lit(ref _sh[196], _ln[196], ((V)(0.99)), ((V)(4.5))));
Call(hatch_45, V.Undef, AC_3935, F_3945, a_3953, ((V)(18D)), ((V)(0.3)), Lit(ref _sh[197], _ln[197], ((V)(0.99)), ((V)(1.2))));
return default;
}, 1, "", true));
if (Truthy((Call(bigF_82, V.Undef, F_3945, ((V)(40D))) is var _t3957 && !Truthy(_t3957) ? _t3957 : (GtN(GetI(GetC(F_3945, "n", ref _ic3956[689]), 1), (-0.2)) ? V.True : V.False)))) {
Call(fleck_83, V.Undef, PF_3936, PF_3936, F_3945, R_3918, ((V)(0.05)), ((V)(0.35)));
}
return default;
}, 1, "", true));
Ls_3937 = Arr(DK_3933, LT_3934, AC_3935, PF_3936);
if (SEqS(r_3931, "seat")) {
V HL_3959 = default;
V DN_3960 = default;
V CR_3961 = default;
V fc_3962 = default;
HL_3959 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_3929, "col", ref _ic3938[691]), ((V)("#ffffff")), ((V)(0.35))), Lit(ref _sh[198], _ln[198], ((V)(0.16))));
DN_3960 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3929, "col", ref _ic3938[692]), ((V)(0.6))), Lit(ref _sh[199], _ln[199], ((V)(0.22))));
CR_3961 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_3929, "col", ref _ic3938[693]), ((V)(0.5))), Lit(ref _sh[200], _ln[200], ((V)(0.45))));
InvokeC(Call(caps_50, V.Undef, S_3929, ((V)(2D))), "forEach", ref _mc3958[296], Fn((V _arrowThis3970, int _argc3963, V F_3969, V _a3966, V _a3967, V _a3968, V[] _rest3964) => {
MC[] _mc3972 = _mc;
IC[] _ic3973 = _ic;
V G_3971 = default;
G_3971 = Call(fr2_39, V.Undef, F_3969);
Call(spot_25, V.Undef, HL_3959, InvokeC(G_3971, "at", ref _mc3972[292], ((V)((-9D))), ((V)(6D))), GetC(G_3971, "n", ref _ic3973[694]), ((V)(11D)), ((V)(9D)), ((V)(0.3)), ((V)(14D)));
Call(spot_25, V.Undef, HL_3959, InvokeC(G_3971, "at", ref _mc3972[293], ((V)(10D)), ((V)((-8D)))), GetC(G_3971, "n", ref _ic3973[695]), ((V)(9D)), ((V)(8D)), ((V)((-0.4))), ((V)(14D)));
Call(spot_25, V.Undef, DN_3960, InvokeC(G_3971, "at", ref _mc3972[294], ((V)(2D)), ((V)((-1D)))), GetC(G_3971, "n", ref _ic3973[696]), ((V)(8D)), ((V)(6D)), ((V)(0.2)), ((V)(12D)));
Call(spot_25, V.Undef, DN_3960, InvokeC(G_3971, "at", ref _mc3972[295], ((V)(2D)), ((V)((-1D)))), GetC(G_3971, "n", ref _ic3973[697]), ((V)(4D)), ((V)(3D)), ((V)(0.2)), ((V)(10D)));
Call(crease_85, V.Undef, CR_3961, F_3969, R_3918, ((V)(5D)), ((V)(34D)), ((V)(36D)), ((V)(7D)));
return default;
}, 1, "", true));
fc_3962 = Call(frontF_86, V.Undef, S_3929);
if (Truthy(fc_3962)) {
Call(wavy_46, V.Undef, CR_3961, fc_3962, FnTup((V _arrowThis3982, int _argc3974, V t_3980, V G_3981, V _a3978, V _a3979, V[] _rest3975) => {
V W_3983 = default;
V H_3984 = default;
{ Tup _t3985 = CallT(WH2_84, V.Undef, G_3981).Listed();
W_3983 = _t3985.Get(0);
H_3984 = _t3985.Get(1);
}
return new Tup(((V)((((-ToNum(W_3983)) / 2D) + (ToNum(W_3983) * ToNum(t_3980))))), ((V)(((ToNum(H_3984) * 0.32) - ((FdLibm.Sin((ToNum(t_3980) * PI_22)) * ToNum(H_3984)) * 0.18)))));
return default;
}, 2, "", true), ((V)(16D)), ((V)(0.5)), ((V)(1D)));
}
InvokeC(Ls_3937, "push", ref _mc3958[297], HL_3959, DN_3960, CR_3961);
}
Call(on_3917, V.Undef, S_3929, Ls_3937);
return default;
}, 1, "", true));
seats_3920 = InvokeC(InvokeC(B_3919, "filter", ref _mc3986[299], Fn((V _arrowThis4004, int _argc3997, V b_4003, V _a4000, V _a4001, V _a4002, V[] _rest3998) => {
IC[] _ic4005 = _ic;
return (SEqS(GetC(b_4003, "r", ref _ic4005[700]), "seat") ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc3986[300], Fn((V _arrowThis3995, int _argc3987, V a_3993, V b_3994, V _a3991, V _a3992, V[] _rest3988) => {
IC[] _ic3996 = _ic;
return ((V)((ToNum(GetI(GetC(a_3993, "L", ref _ic3996[698]), 0)) - ToNum(GetI(GetC(b_3994, "L", ref _ic3996[699]), 0)))));
}, 2, "", true));
backs_3921 = InvokeC(InvokeC(B_3919, "filter", ref _mc3986[301], Fn((V _arrowThis4023, int _argc4016, V b_4022, V _a4019, V _a4020, V _a4021, V[] _rest4017) => {
IC[] _ic4024 = _ic;
return (SEqS(GetC(b_4022, "r", ref _ic4024[703]), "back") ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc3986[302], Fn((V _arrowThis4014, int _argc4006, V a_4012, V b_4013, V _a4010, V _a4011, V[] _rest4007) => {
IC[] _ic4015 = _ic;
return ((V)((ToNum(GetI(GetC(a_4012, "L", ref _ic4015[701]), 0)) - ToNum(GetI(GetC(b_4013, "L", ref _ic4015[702]), 0)))));
}, 2, "", true));
if (Truthy(GetLen(seats_3920))) {
V sl_4025 = default;
V fc_4026 = default;
V sr_4027 = default;
V fr_4028 = default;
sl_4025 = GetI(seats_3920, 0);
fc_4026 = Call(frontF_86, V.Undef, GetC(sl_4025, "S", ref _ic4029[704]));
if (Truthy(fc_4026)) {
V G_4030 = default;
V W_4031 = default;
double x0_4032 = 0;
V HO_4033 = default;
V SP_4034 = default;
V FY_4035 = default;
G_4030 = Call(fr2_39, V.Undef, fc_4026);
{ Tup _t4036 = CallT(WH2_84, V.Undef, G_4030).Listed();
W_4031 = _t4036.Get(0);
}
x0_4032 = ((ToNum(W_4031) / 2D) - 8D);
HO_4033 = Call(dec_24, V.Undef, ((V)("#3a2a20")), Lit(ref _sh[201], _ln[201], ((V)(0.85))));
SP_4034 = Call(dec_24, V.Undef, ((V)("#c3c8cc")), Lit(ref _sh[202], _ln[202], ((V)(1D))));
FY_4035 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(GetC(sl_4025, "S", ref _ic4029[705]), "col", ref _ic4029[706]), ((V)("#fff3d6")), ((V)(0.5))), Lit(ref _sh[203], _ln[203], ((V)(0.8))));
Call(spot_25, V.Undef, HO_4033, InvokeC(G_4030, "at", ref _mc3986[303], ((V)(x0_4032)), ((V)(0.5))), GetC(G_4030, "n", ref _ic4029[707]), ((V)(2.2)), ((V)(1.3)), ((V)(0D)), ((V)(10D)));
InvokeC(SP_4034, "line", ref _mc3986[305], Call(rep_29, V.Undef, ((V)(25D)), Fn((V _arrowThis4044, int _argc4037, V i_4043, V _a4040, V _a4041, V _a4042, V[] _rest4038) => {
MC[] _mc4046 = _mc;
double t_4045 = 0;
t_4045 = (ToNum(i_4043) / 24D);
return InvokeC(G_4030, "at", ref _mc4046[304], ((V)(((x0_4032 + (FdLibm.Sin(((t_4045 * PI_22) * 6D)) * 1.3)) + ((t_4045 - 0.5) * 1.2)))), ((V)(((0.5 + (t_4045 * 1.4)) + (FdLibm.Cos(((t_4045 * PI_22) * 6D)) * 0.55)))));
return default;
}, 1, "", true)), GetC(G_4030, "n", ref _ic4029[708]), ((V)(0.32)));
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis4054, int _argc4047, V i_4053, V _a4050, V _a4051, V _a4052, V[] _rest4048) => {
MC[] _mc4056 = _mc;
IC[] _ic4057 = _ic;
double a_4055 = 0;
a_4055 = (((ToNum(i_4053) / 6D) * 2D) * PI_22);
InvokeC(FY_4035, "line", ref _mc4056[308], Arr(InvokeC(G_4030, "at", ref _mc4056[306], ((V)((x0_4032 + (FdLibm.Cos(a_4055) * 2D)))), ((V)((0.5 + (FdLibm.Sin(a_4055) * 1.2))))), InvokeC(G_4030, "at", ref _mc4056[307], ((V)((x0_4032 + (FdLibm.Cos(a_4055) * 3D)))), ((V)((0.5 + (FdLibm.Sin(a_4055) * 1.8)))))), GetC(G_4030, "n", ref _ic4057[709]), ((V)(0.22)));
return default;
}, 1, "", true));
Call(on_3917, V.Undef, GetC(sl_4025, "S", ref _ic4029[710]), Arr(HO_4033, SP_4034, FY_4035));
}
sr_4027 = GetIdx(seats_3920, (ToNum(GetLen(seats_3920)) - 1D));
fr_4028 = Call(frontF_86, V.Undef, GetC(sr_4027, "S", ref _ic4029[711]));
if (Truthy((fr_4028 is var _t4058 && !Truthy(_t4058) ? _t4058 : (!SEq(sr_4027, sl_4025) ? V.True : V.False)))) {
V G_4059 = default;
V TP_4060 = default;
V TL_4061 = default;
V TE_4062 = default;
G_4059 = Call(fr2_39, V.Undef, fr_4028);
TP_4060 = Call(dec_24, V.Undef, ((V)("#b9bec4")));
TL_4061 = Call(dec_24, V.Undef, ((V)("#e8ecef")), Lit(ref _sh[204], _ln[204], ((V)(0.6))));
TE_4062 = Call(dec_24, V.Undef, ((V)("#80868c")), Lit(ref _sh[205], _ln[205], ((V)(0.6))));
InvokeC(Arr(((V)(0.55)), ((V)((-0.55)))), "forEach", ref _mc3986[314], Fn((V _arrowThis4070, int _argc4063, V a_4069, V _a4066, V _a4067, V _a4068, V[] _rest4064) => {
MC[] _mc4087 = _mc;
IC[] _ic4088 = _ic;
double c_4071 = 0;
double s_4072 = 0;
V Q_4073 = default;
c_4071 = FdLibm.Cos(ToNum(a_4069));
s_4072 = FdLibm.Sin(ToNum(a_4069));
Q_4073 = InvokeC(Arr(Arr(((V)((-5.5))), ((V)((-1.3)))), Arr(((V)(5.5)), ((V)((-1.3)))), Arr(((V)(5.8)), ((V)(1.3))), Arr(((V)((-5.2))), ((V)(1.3)))), "map", ref _mc4087[310], Fn((V _arrowThis4085, int _argc4074, V _a4076, V _a4077, V _a4078, V _a4079, V[] _rest4075) => {
MC[] _mc4086 = _mc;
V x_4082 = default;
V y_4084 = default;
{ V _t4080 = ListOf(_a4076);
{ V _t4081 = GetIdx(_t4080, 0D);
x_4082 = _t4081; }
{ V _t4083 = GetIdx(_t4080, 1D);
y_4084 = _t4083; }
}
return InvokeC(G_4059, "at", ref _mc4086[309], ((V)((((-6D) + (ToNum(x_4082) * c_4071)) - (ToNum(y_4084) * s_4072)))), ((V)(((0.3 + (ToNum(x_4082) * s_4072)) + (ToNum(y_4084) * c_4071)))));
}, 1, "", true));
InvokeC(TP_4060, "poly", ref _mc4087[311], Q_4073, GetC(G_4059, "n", ref _ic4088[712]));
InvokeC(TL_4061, "line", ref _mc4087[312], Arr(GetI(Q_4073, 3), GetI(Q_4073, 2)), GetC(G_4059, "n", ref _ic4088[713]), ((V)(0.25)));
InvokeC(TE_4062, "line", ref _mc4087[313], Arr(GetI(Q_4073, 1), GetI(Q_4073, 2)), GetC(G_4059, "n", ref _ic4088[714]), ((V)(0.2)));
return default;
}, 1, "", true));
Call(on_3917, V.Undef, GetC(sr_4027, "S", ref _ic4029[715]), Arr(TP_4060, TL_4061, TE_4062));
}
if (!SEq(sr_4027, sl_4025)) {
V CF_4089 = default;
V CS_4090 = default;
CF_4089 = Call(dec_24, V.Undef, ((V)("#6b3f22")), Lit(ref _sh[206], _ln[206], ((V)(0.45))));
CS_4090 = Call(dec_24, V.Undef, ((V)("#7a4a2a")), Lit(ref _sh[207], _ln[207], ((V)(0.14))));
InvokeC(Call(caps_50, V.Undef, GetC(sr_4027, "S", ref _ic4029[718]), ((V)(2D))), "forEach", ref _mc3986[318], Fn((V _arrowThis4098, int _argc4091, V F_4097, V _a4094, V _a4095, V _a4096, V[] _rest4092) => {
MC[] _mc4111 = _mc;
IC[] _ic4110 = _ic;
V G_4099 = default;
G_4099 = Call(fr2_39, V.Undef, F_4097);
InvokeC(CF_4089, "line", ref _mc4111[316], Call(rep_29, V.Undef, ((V)(23D)), Fn((V _arrowThis4107, int _argc4100, V i_4106, V _a4103, V _a4104, V _a4105, V[] _rest4101) => {
MC[] _mc4109 = _mc;
double a_4108 = 0;
a_4108 = ((((ToNum(i_4106) / 22D) * 2D) * PI_22) * 0.9);
return InvokeC(G_4099, "at", ref _mc4109[315], ((V)((9D + (FdLibm.Cos(a_4108) * 3.2)))), ((V)((10D + (FdLibm.Sin(a_4108) * 2.8)))));
return default;
}, 1, "", true)), GetC(G_4099, "n", ref _ic4110[716]), ((V)(0.45)));
Call(spot_25, V.Undef, CS_4090, InvokeC(G_4099, "at", ref _mc4111[317], ((V)(9.5)), ((V)(9.6))), GetC(G_4099, "n", ref _ic4110[717]), ((V)(3D)), ((V)(2.6)), ((V)(0D)), ((V)(10D)));
return default;
}, 1, "", true));
Call(on_3917, V.Undef, GetC(sr_4027, "S", ref _ic4029[719]), Arr(CF_4089, CS_4090));
}
}
if (Truthy(GetLen(backs_3921))) {
V bl_4112 = default;
V CD_4113 = default;
V CW_4114 = default;
V SN_4115 = default;
bl_4112 = GetI(backs_3921, 0);
CD_4113 = Call(dec_24, V.Undef, ((V)("#c98f3a")));
CW_4114 = Call(dec_24, V.Undef, ((V)("#9a6a26")), Lit(ref _sh[208], _ln[208], ((V)(0.55))));
SN_4115 = Call(dec_24, V.Undef, ((V)("#f4ead2")), Lit(ref _sh[209], _ln[209], ((V)(0.9))));
InvokeC(Call(caps_50, V.Undef, GetC(bl_4112, "S", ref _ic4029[723]), ((V)(2D))), "forEach", ref _mc3986[323], Fn((V _arrowThis4123, int _argc4116, V F_4122, V _a4119, V _a4120, V _a4121, V[] _rest4117) => {
MC[] _mc4139 = _mc;
IC[] _ic4140 = _ic;
V G_4124 = default;
V Q_4125 = default;
G_4124 = Call(fr2_39, V.Undef, F_4122);
Q_4125 = InvokeC(Arr(Arr(((V)((-13D))), ((V)(1D))), Arr(((V)((-4D))), ((V)(1.6))), Arr(((V)((-4.4))), ((V)(10D))), Arr(((V)((-13.4))), ((V)(9.4)))), "map", ref _mc4139[320], Fn((V _arrowThis4137, int _argc4126, V _a4128, V _a4129, V _a4130, V _a4131, V[] _rest4127) => {
MC[] _mc4138 = _mc;
V a_4134 = default;
V b_4136 = default;
{ V _t4132 = ListOf(_a4128);
{ V _t4133 = GetIdx(_t4132, 0D);
a_4134 = _t4133; }
{ V _t4135 = GetIdx(_t4132, 1D);
b_4136 = _t4135; }
}
return InvokeC(G_4124, "at", ref _mc4138[319], a_4134, b_4136);
}, 1, "", true));
InvokeC(CD_4113, "poly", ref _mc4139[321], Q_4125, GetC(G_4124, "n", ref _ic4140[720]));
Call(hatch_45, V.Undef, CW_4114, Lit(ref _sh[210], _ln[210], Q_4125, GetC(G_4124, "n", ref _ic4140[721])), ((V)((PI_22 / 2D))), ((V)(1D)), ((V)(0.3)), Lit(ref _sh[211], _ln[211], ((V)(0.92))));
Call(rep_29, V.Undef, ((V)(4D)), Fn((V _arrowThis4148, int _argc4141, V e_4147, V _a4144, V _a4145, V _a4146, V[] _rest4142) => {
V A_4149 = default;
V Bq_4150 = default;
A_4149 = GetK(Q_4125, e_4147);
Bq_4150 = GetIdx(Q_4125, (ToNum(Add(e_4147, ((V)(1D)))) % 4D));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis4158, int _argc4151, V k_4157, V _a4154, V _a4155, V _a4156, V[] _rest4152) => {
MC[] _mc4162 = _mc;
IC[] _ic4161 = _ic;
double t0_4159 = 0;
double t1_4160 = 0;
t0_4159 = (ToNum(Add(k_4157, ((V)(0.2)))) / 5D);
t1_4160 = (ToNum(Add(k_4157, ((V)(0.6)))) / 5D);
InvokeC(SN_4115, "line", ref _mc4162[322], Arr(Call(add_30, V.Undef, A_4149, Call(mul_32, V.Undef, Call(sub_31, V.Undef, Bq_4150, A_4149), ((V)(t0_4159)))), Call(add_30, V.Undef, A_4149, Call(mul_32, V.Undef, Call(sub_31, V.Undef, Bq_4150, A_4149), ((V)(t1_4160))))), GetC(G_4124, "n", ref _ic4161[722]), ((V)(0.28)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_3917, V.Undef, GetC(bl_4112, "S", ref _ic4029[724]), Arr(CD_4113, CW_4114, SN_4115));
}
InvokeC(InvokeC(B_3919, "filter", ref _mc3986[330], Fn((V _arrowThis4214, int _argc4207, V b_4213, V _a4210, V _a4211, V _a4212, V[] _rest4208) => {
IC[] _ic4215 = _ic;
return ((SEqS(GetC(b_4213, "r", ref _ic4215[733]), "roll") && GtN(Call(sideOf_88, V.Undef, b_4213), 0D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc3986[331], Fn((V _arrowThis4171, int _argc4163, V _a4165, V _a4166, V _a4167, V _a4168, V[] _rest4164) => {
MC[] _mc4206 = _mc;
IC[] _ic4205 = _ic;
V TB_4172 = default;
V TF_4173 = default;
V S_4170 = default;
if (_a4165.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4165));
{ V _t4169 = Get(_a4165, "S");
S_4170 = _t4169; }
TB_4172 = Call(dec_24, V.Undef, ((V)("#efe2c4")), Lit(ref _sh[212], _ln[212], ((V)(0.42))));
TF_4173 = Call(dec_24, V.Undef, ((V)("#8a6a48")), Lit(ref _sh[213], _ln[213], ((V)(0.6))));
InvokeC(GetC(S_4170, "faces", ref _ic4205[732]), "forEach", ref _mc4206[329], Fn((V _arrowThis4181, int _argc4174, V F_4180, V _a4177, V _a4178, V _a4179, V[] _rest4175) => {
MC[] _mc4194 = _mc;
IC[] _ic4184 = _ic;
V zs_4182 = default;
V G_4183 = default;
if (Truthy((GetC(F_4180, "cap", ref _ic4184[725]) is var _t4185 && Truthy(_t4185) ? _t4185 : (LtN(GetI(GetC(F_4180, "n", ref _ic4184[726]), 1), 0.8) ? V.True : V.False)))) {
return default;
}
zs_4182 = InvokeC(GetC(F_4180, "q", ref _ic4184[727]), "map", ref _mc4194[324], Fn((V _arrowThis4193, int _argc4186, V q_4192, V _a4189, V _a4190, V _a4191, V[] _rest4187) => {
return GetI(q_4192, 2);
}, 1, "", true));
if ((LtN(InvokeSpread(GV("Math", ref _ic4184[728]), "max", new ArrBuilder().Spread(zs_4182).V), 10D) || GtN(InvokeSpread(GV("Math", ref _ic4184[729]), "min", new ArrBuilder().Spread(zs_4182).V), 34D))) {
return default;
}
G_4183 = Call(fr2_39, V.Undef, F_4180);
Call(spot_25, V.Undef, TB_4172, InvokeC(G_4183, "at", ref _mc4194[325], ((V)(0D)), ((V)(0D))), GetC(G_4183, "n", ref _ic4184[730]), ((V)(3.5)), ((V)(5.5)), ((V)(0.1)), ((V)(12D)));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis4202, int _argc4195, V i_4201, V _a4198, V _a4199, V _a4200, V[] _rest4196) => {
MC[] _mc4203 = _mc;
IC[] _ic4204 = _ic;
return InvokeC(TF_4173, "line", ref _mc4203[328], Arr(InvokeC(G_4183, "at", ref _mc4203[326], Add(((V)((-2D))), i_4201), ((V)((-3D)))), InvokeC(G_4183, "at", ref _mc4203[327], Add(((V)((-2.2))), i_4201), ((V)(3D)))), GetC(G_4183, "n", ref _ic4204[731]), ((V)(0.16)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_3917, V.Undef, S_4170, Arr(TB_4172, TF_4173));
return default;
}, 1, "", true));
InvokeC(InvokeC(B_3919, "filter", ref _mc3986[341], Fn((V _arrowThis4300, int _argc4293, V b_4299, V _a4296, V _a4297, V _a4298, V[] _rest4294) => {
IC[] _ic4301 = _ic;
return (SEqS(GetC(b_4299, "r", ref _ic4301[738]), "pil") ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc3986[342], Fn((V _arrowThis4224, int _argc4216, V _a4218, V _a4219, V _a4220, V _a4221, V[] _rest4217) => {
MC[] _mc4237 = _mc;
IC[] _ic4228 = _ic;
V GC_4225 = default;
V DS_4226 = default;
V IN_4227 = default;
V S_4223 = default;
if (_a4218.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4218));
{ V _t4222 = Get(_a4218, "S");
S_4223 = _t4222; }
SetC(S_4223, "col", ((V)("#3b3340")), ref _ic4228[734]);
GC_4225 = Arr(((V)("#e2554a")), ((V)("#f2c94c")), ((V)("#5b8fd0")), ((V)("#7ab86a")), ((V)("#e3946a")), ((V)("#c77dd4")));
DS_4226 = InvokeC(GC_4225, "map", ref _mc4237[332], Fn((V _arrowThis4236, int _argc4229, V c_4235, V _a4232, V _a4233, V _a4234, V[] _rest4230) => {
return Call(dec_24, V.Undef, c_4235);
}, 1, "", true));
IN_4227 = Call(dec_24, V.Undef, ((V)("#f4ead2")));
InvokeC(Arr(((V)(1D)), ((V)(2D))), "forEach", ref _mc4237[339], Fn((V _arrowThis4245, int _argc4238, V c0_4244, V _a4241, V _a4242, V _a4243, V[] _rest4239) => {
MC[] _mc4292 = _mc;
return InvokeC(Call(caps_50, V.Undef, S_4223, c0_4244), "forEach", ref _mc4292[338], Fn((V _arrowThis4253, int _argc4246, V F_4252, V _a4249, V _a4250, V _a4251, V[] _rest4247) => {
V G_4254 = default;
G_4254 = Call(fr2_39, V.Undef, F_4252);
Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis4262, int _argc4255, V k_4261, V _a4258, V _a4259, V _a4260, V[] _rest4256) => {
MC[] _mc4291 = _mc;
IC[] _ic4290 = _ic;
double i_4263 = 0;
double j_4264 = 0;
double cx_4265 = 0;
double cy_4266 = 0;
V sq_4267 = default;
i_4263 = (ToNum(k_4261) % 3D);
j_4264 = System.Math.Floor((ToNum(k_4261) / 3D));
cx_4265 = ((-5.6) + (i_4263 * 5.6));
cy_4266 = ((-5.6) + (j_4264 * 5.6));
sq_4267 = Fn((V _arrowThis4275, int _argc4268, V s_4274, V _a4271, V _a4272, V _a4273, V[] _rest4269) => {
MC[] _mc4289 = _mc;
return InvokeC(Arr(Arr(((V)((-ToNum(s_4274)))), ((V)((-ToNum(s_4274))))), Arr(s_4274, ((V)((-ToNum(s_4274))))), Arr(s_4274, s_4274), Arr(((V)((-ToNum(s_4274)))), s_4274)), "map", ref _mc4289[334], Fn((V _arrowThis4287, int _argc4276, V _a4278, V _a4279, V _a4280, V _a4281, V[] _rest4277) => {
MC[] _mc4288 = _mc;
V a_4284 = default;
V b_4286 = default;
{ V _t4282 = ListOf(_a4278);
{ V _t4283 = GetIdx(_t4282, 0D);
a_4284 = _t4283; }
{ V _t4285 = GetIdx(_t4282, 1D);
b_4286 = _t4285; }
}
return InvokeC(G_4254, "at", ref _mc4288[333], Add(((V)(cx_4265)), a_4284), Add(((V)(cy_4266)), b_4286));
}, 1, "", true));
}, 1, "", true);
InvokeC(GetIdx(DS_4226, (ToNum(Add(k_4261, c0_4244)) % 6D)), "poly", ref _mc4291[335], Call(sq_4267, V.Undef, ((V)(2.45))), GetC(G_4254, "n", ref _ic4290[735]));
InvokeC(IN_4227, "poly", ref _mc4291[336], Call(sq_4267, V.Undef, ((V)(1.1))), GetC(G_4254, "n", ref _ic4290[736]));
InvokeC(GetIdx(DS_4226, (ToNum(Add(Add(k_4261, c0_4244), ((V)(3D)))) % 6D)), "poly", ref _mc4291[337], Call(sq_4267, V.Undef, ((V)(0.5))), GetC(G_4254, "n", ref _ic4290[737]));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
}, 1, "", true));
Call(on_3917, V.Undef, S_4223, InvokeC(DS_4226, "concat", ref _mc4237[340], Arr(IN_4227)));
return default;
}, 1, "", true));
if (li_3915.IsNullish) {
V lg_4302 = default;
lg_4302 = GetI(InvokeC(InvokeC(B_3919, "filter", ref _mc3986[343], Fn((V _arrowThis4321, int _argc4314, V b_4320, V _a4317, V _a4318, V _a4319, V[] _rest4315) => {
IC[] _ic4322 = _ic;
return (SEqS(GetC(b_4320, "r", ref _ic4322[743]), "leg") ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc3986[344], Fn((V _arrowThis4311, int _argc4303, V a_4309, V b_4310, V _a4307, V _a4308, V[] _rest4304) => {
IC[] _ic4312 = _ic;
return (((V)((ToNum(GetI(GetC(b_4310, "L", ref _ic4312[739]), 4)) - ToNum(GetI(GetC(a_4309, "L", ref _ic4312[740]), 4))))) is var _t4313 && Truthy(_t4313) ? _t4313 : ((V)((ToNum(GetI(GetC(b_4310, "L", ref _ic4312[741]), 0)) - ToNum(GetI(GetC(a_4309, "L", ref _ic4312[742]), 0))))));
}, 2, "", true)), 0);
if (Truthy(lg_4302)) {
SetC(GetC(lg_4302, "S", ref _ic4029[744]), "col", ((V)("#8a5a34")), ref _ic4029[745]);
SetC(GetC(lg_4302, "S", ref _ic4029[746]), "mat", ((V)("wood")), ref _ic4029[747]);
}
}
return default;
}, 3, "", true);
SetC(N_21, "plaid25", Fn((V _arrowThis4330, int _argc4323, V S_4329, V _a4326, V _a4327, V _a4328, V[] _rest4324) => {
return Call(rsWrap_90, V.Undef, S_4329, plaidTex_91);
}, 1, "", true), ref _ic115[748]);
scanTex_92 = Fn((V _arrowThis4340, int _argc4331, V o_4337, V P_4338, V li_4339, V _a4336, V[] _rest4332) => {
MC[] _mc4392 = _mc;
V on_4341 = default;
V R_4342 = default;
V B_4343 = default;
on_4341 = Call(glue_27, V.Undef, o_4337);
R_4342 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("sc25").V((li_4339.IsNullish ? ((V)("m")) : li_4339)).End())));
B_4343 = Call(roles_80, V.Undef, o_4337, P_4338);
InvokeC(B_4343, "forEach", ref _mc4392[349], Fn((V _arrowThis4354, int _argc4344, V _a4346, V _a4347, V _a4348, V _a4349, V[] _rest4345) => {
MC[] _mc4374 = _mc;
IC[] _ic4363 = _ic;
V W1_4355 = default;
V W2_4356 = default;
V H1_4357 = default;
V H2_4358 = default;
V WL_4359 = default;
V Ls_4360 = default;
V S_4351 = default;
V r_4353 = default;
if (_a4346.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4346));
{ V _t4350 = Get(_a4346, "S");
S_4351 = _t4350; }
{ V _t4352 = Get(_a4346, "r");
r_4353 = _t4352; }
if ((SEqS(r_4353, "leg") || SEqS(r_4353, "rail"))) {
V G1_4361 = default;
V G2_4362 = default;
SetC(S_4351, "col", ((V)("#c99a62")), ref _ic4363[749]);
SetC(S_4351, "mat", ((V)("wood")), ref _ic4363[750]);
SetC(S_4351, "shine", ((V)(0D)), ref _ic4363[751]);
G1_4361 = Call(dec_24, V.Undef, ((V)("#9a6c3e")), Lit(ref _sh[214], _ln[214], ((V)(0.5))));
G2_4362 = Call(dec_24, V.Undef, ((V)("#e0bb88")), Lit(ref _sh[215], _ln[215], ((V)(0.4))));
InvokeC(GetC(S_4351, "faces", ref _ic4363[753]), "forEach", ref _mc4374[345], Fn((V _arrowThis4371, int _argc4364, V F_4370, V _a4367, V _a4368, V _a4369, V[] _rest4365) => {
IC[] _ic4372 = _ic;
if (Truthy((Call(bigF_82, V.Undef, F_4370, ((V)((SEqS(r_4353, "rail") ? 10D : 2D)))) is var _t4373 && !Truthy(_t4373) ? _t4373 : ((System.Math.Abs(ToNum(GetI(GetC(F_4370, "n", ref _ic4372[752]), 1))) < 0.5) ? V.True : V.False)))) {
Call(grain_67, V.Undef, G1_4361, G2_4362, F_4370, R_4342, ((V)((SEqS(r_4353, "rail") ? 0.9 : 0.7))));
}
return default;
}, 1, "", true));
Call(on_4341, V.Undef, S_4351, Arr(G1_4361, G2_4362));
return default;
}
if (SEqS(r_4353, "pil")) {
return default;
}
if (!(Truthy(GetK(UPH_81, r_4353)))) {
return default;
}
W1_4355 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4351, "col", ref _ic4363[754]), ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[216], _ln[216], ((V)(0.3))));
W2_4356 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4351, "col", ref _ic4363[755]), ((V)(0.8))), Lit(ref _sh[217], _ln[217], ((V)(0.3))));
H1_4357 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4351, "col", ref _ic4363[756]), ((V)(0.8))), Lit(ref _sh[218], _ln[218], ((V)(0.22))));
H2_4358 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4351, "col", ref _ic4363[757]), ((V)("#ffffff")), ((V)(0.55))), Lit(ref _sh[219], _ln[219], ((V)(0.3))));
WL_4359 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4351, "col", ref _ic4363[758]), ((V)(0.74))), Lit(ref _sh[220], _ln[220], ((V)(0.7))));
Ls_4360 = Arr(W1_4355, W2_4356, H1_4357, H2_4358, WL_4359);
InvokeC(GetC(S_4351, "faces", ref _ic4363[759]), "forEach", ref _mc4374[346], Fn((V _arrowThis4382, int _argc4375, V F_4381, V _a4378, V _a4379, V _a4380, V[] _rest4376) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_4381, ((V)(6D)))))) {
return default;
}
Call(hatch_45, V.Undef, W1_4355, F_4381, ((V)(0D)), ((V)(1.3)), ((V)(0.22)), Lit(ref _sh[221], _ln[221], ((V)(0.98))));
Call(hatch_45, V.Undef, W2_4356, F_4381, ((V)((PI_22 / 2D))), ((V)(1.3)), ((V)(0.22)), Lit(ref _sh[222], _ln[222], ((V)(0.98))));
Call(fleck_83, V.Undef, H1_4357, H2_4358, F_4381, R_4342, ((V)(0.07)), ((V)(0.22)));
return default;
}, 1, "", true));
if (SEqS(r_4353, "seat")) {
V CR_4383 = default;
Call(ringL_49, V.Undef, WL_4359, S_4351, ((V)(4D)), ((V)(6D)), ((V)(0.5)), ((V)(0.6)));
CR_4383 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4351, "col", ref _ic4363[760]), ((V)(0.84))), Lit(ref _sh[223], _ln[223], ((V)(0.22))));
InvokeC(Call(caps_50, V.Undef, S_4351, ((V)(2D))), "forEach", ref _mc4374[347], Fn((V _arrowThis4391, int _argc4384, V F_4390, V _a4387, V _a4388, V _a4389, V[] _rest4385) => {
return Call(crease_85, V.Undef, CR_4383, F_4390, R_4342, ((V)(2D)), ((V)(26D)), ((V)(26D)), ((V)(6D)));
}, 1, "", true));
PushC(Ls_4360, ref _mc4374[348], CR_4383);
}
if ((SEqS(r_4353, "back") && ((ToNum(GetLen(GetC(S_4351, "pts", ref _ic4363[761]))) % 5D) == 0D))) {
Call(ringL_49, V.Undef, WL_4359, S_4351, ((V)(3D)), ((V)(5D)), ((V)(0.5)), ((V)(0D)));
}
if ((SEqS(r_4353, "roll") && ((ToNum(GetLen(GetC(S_4351, "pts", ref _ic4363[762]))) % 4D) == 0D))) {
Call(ringL_49, V.Undef, WL_4359, S_4351, ((V)(0D)), ((V)(4D)), ((V)(0.45)), ((V)(0D)));
Call(ringL_49, V.Undef, WL_4359, S_4351, ((V)(3D)), ((V)(4D)), ((V)(0.45)), ((V)(0D)));
}
Call(on_4341, V.Undef, S_4351, Ls_4360);
return default;
}, 1, "", true));
InvokeC(InvokeC(B_4343, "filter", ref _mc4392[353], Fn((V _arrowThis4461, int _argc4454, V b_4460, V _a4457, V _a4458, V _a4459, V[] _rest4455) => {
IC[] _ic4462 = _ic;
return (SEqS(GetC(b_4460, "r", ref _ic4462[770]), "pil") ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc4392[354], Fn((V _arrowThis4402, int _argc4393, V _a4395, V i_4399, V _a4397, V _a4398, V[] _rest4394) => {
MC[] _mc4416 = _mc;
IC[] _ic4406 = _ic;
V S_4401 = default;
if (_a4395.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4395));
{ V _t4400 = Get(_a4395, "S");
S_4401 = _t4400; }
if (SEqN(i_4399, 0D)) {
V RB_4403 = default;
V RL_4404 = default;
V ED_4405 = default;
SetC(S_4401, "col", ((V)("#d9a441")), ref _ic4406[763]);
RB_4403 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4401, "col", ref _ic4406[764]), ((V)(0.8))), Lit(ref _sh[224], _ln[224], ((V)(0.5))));
RL_4404 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4401, "col", ref _ic4406[765]), ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[225], _ln[225], ((V)(0.4))));
ED_4405 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4401, "col", ref _ic4406[766]), ((V)(0.7))), Lit(ref _sh[226], _ln[226], ((V)(0.6))));
InvokeC(GetC(S_4401, "faces", ref _ic4406[768]), "forEach", ref _mc4416[350], Fn((V _arrowThis4414, int _argc4407, V F_4413, V _a4410, V _a4411, V _a4412, V[] _rest4408) => {
IC[] _ic4415 = _ic;
if (Truthy(Call(bigF_82, V.Undef, F_4413, ((V)(4D))))) {
Call(hatch_45, V.Undef, Arr(RB_4403, RL_4404), F_4413, ((V)((PI_22 / 2D))), ((V)(1.2)), ((V)(0.4)), Lit(ref _sh[227], _ln[227], ((V)(0.96))));
}
if (Truthy(GetC(F_4413, "cap", ref _ic4415[767]))) {
Call(outline_47, V.Undef, ED_4405, F_4413, ((V)(0.93)), ((V)(0.4)));
}
return default;
}, 1, "", true));
Call(on_4341, V.Undef, S_4401, Arr(RB_4403, RL_4404, ED_4405));
} else {
V BK_4417 = default;
V ED_4418 = default;
SetC(S_4401, "col", ((V)("#f1eee6")), ref _ic4406[769]);
BK_4417 = Call(dec_24, V.Undef, ((V)("#2b2b2e")), Lit(ref _sh[228], _ln[228], ((V)(0.85))));
ED_4418 = Call(dec_24, V.Undef, ((V)("#c9c4b8")), Lit(ref _sh[229], _ln[229], ((V)(0.6))));
InvokeC(Arr(((V)(1D)), ((V)(2D))), "forEach", ref _mc4416[352], Fn((V _arrowThis4426, int _argc4419, V c0_4425, V _a4422, V _a4423, V _a4424, V[] _rest4420) => {
MC[] _mc4453 = _mc;
return InvokeC(Call(caps_50, V.Undef, S_4401, c0_4425), "forEach", ref _mc4453[351], Fn((V _arrowThis4434, int _argc4427, V F_4433, V _a4430, V _a4431, V _a4432, V[] _rest4428) => {
Call(rep_29, V.Undef, ((V)(4D)), Fn((V _arrowThis4442, int _argc4435, V j_4441, V _a4438, V _a4439, V _a4440, V[] _rest4436) => {
return Call(wavy_46, V.Undef, BK_4417, F_4433, FnTup((V _arrowThis4450, int _argc4443, V t_4449, V _a4446, V _a4447, V _a4448, V[] _rest4444) => {
double s_4451 = 0;
double z_4452 = 0;
s_4451 = ((ToNum(t_4449) * 7D) % 1D);
z_4452 = ((s_4451 < 0.5) ? (s_4451 * 2D) : ((1D - s_4451) * 2D));
return new Tup(((V)(((-8D) + (16D * ToNum(t_4449))))), ((V)((((-6.3) + (ToNum(j_4441) * 4.2)) + (z_4452 * 1.7)))));
return default;
}, 1, "", true), ((V)(42D)), ((V)(0.42)));
}, 1, "", true));
Call(outline_47, V.Undef, ED_4418, F_4433, ((V)(0.93)), ((V)(0.4)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(on_4341, V.Undef, S_4401, Arr(BK_4417, ED_4418));
}
return default;
}, 2, "", true));
InvokeC(o_4337, "forEach", ref _mc4392[355], Fn((V _arrowThis4470, int _argc4463, V S_4469, V _a4466, V _a4467, V _a4468, V[] _rest4464) => {
IC[] _ic4471 = _ic;
if (Truthy(((((S_4469 is var _t4472 && !Truthy(_t4472) ? _t4472 : (SEqS(GetC(S_4469, "mat", ref _ic4471[771]), "metal") ? V.True : V.False)) is var _t4473 && !Truthy(_t4473) ? _t4473 : (!(Truthy(GetC(S_4469, "emit", ref _ic4471[772]))) ? V.True : V.False)) is var _t4474 && !Truthy(_t4474) ? _t4474 : GetC(S_4469, "par", ref _ic4471[773])) is var _t4475 && !Truthy(_t4475) ? _t4475 : (!SEqS(GetC(S_4469, "col", ref _ic4471[774]), "#c99a62") ? V.True : V.False)))) {
SetC(S_4469, "col", ((V)("#b88a55")), ref _ic4471[775]);
SetC(S_4469, "mat", ((V)("wood")), ref _ic4471[776]);
SetC(S_4469, "shine", ((V)(0D)), ref _ic4471[777]);
}
return default;
}, 1, "", true));
if (SEqN(li_4339, 1D)) {
Call(armThrow_89, V.Undef, o_4337, B_4343, ((V)((-1D))), ((V)("#e3d8c4")), ((V)(1D)));
}
return default;
}, 3, "", true);
SetC(N_21, "scandi25", Fn((V _arrowThis4483, int _argc4476, V S_4482, V _a4479, V _a4480, V _a4481, V[] _rest4477) => {
return Call(rsWrap_90, V.Undef, S_4482, scanTex_92);
}, 1, "", true), ref _ic115[778]);
cogTex_93 = Fn((V _arrowThis4493, int _argc4484, V o_4490, V P_4491, V li_4492, V _a4489, V[] _rest4485) => {
MC[] _mc4581 = _mc;
IC[] _ic4668 = _ic;
V on_4494 = default;
V R_4495 = default;
V B_4496 = default;
on_4494 = Call(glue_27, V.Undef, o_4490);
R_4495 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("cg25").V((li_4492.IsNullish ? ((V)("m")) : li_4492)).End())));
B_4496 = Call(roles_80, V.Undef, o_4490, P_4491);
InvokeC(B_4496, "forEach", ref _mc4581[366], Fn((V _arrowThis4507, int _argc4497, V _a4499, V _a4500, V _a4501, V _a4502, V[] _rest4498) => {
MC[] _mc4524 = _mc;
IC[] _ic4515 = _ic;
V PA_4508 = default;
V FL_4509 = default;
V FL2_4510 = default;
V WL_4511 = default;
V ST_4512 = default;
V CR_4513 = default;
V Ls_4514 = default;
V S_4504 = default;
V r_4506 = default;
if (_a4499.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4499));
{ V _t4503 = Get(_a4499, "S");
S_4504 = _t4503; }
{ V _t4505 = Get(_a4499, "r");
r_4506 = _t4505; }
if (!(Truthy(GetK(UPH_81, r_4506)))) {
return default;
}
SetC(S_4504, "mat", ((V)("lea")), ref _ic4515[779]);
PA_4508 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4504, "col", ref _ic4515[780]), ((V)("#ffe2b8")), ((V)(0.3))), Lit(ref _sh[230], _ln[230], ((V)(0.26))));
FL_4509 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4504, "col", ref _ic4515[781]), ((V)(0.85))), Lit(ref _sh[231], _ln[231], ((V)(0.22))));
FL2_4510 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4504, "col", ref _ic4515[782]), ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[232], _ln[232], ((V)(0.18))));
WL_4511 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4504, "col", ref _ic4515[783]), ((V)(0.5))), Lit(ref _sh[233], _ln[233], ((V)(0.85))));
ST_4512 = Call(dec_24, V.Undef, ((V)("#f2e2c0")), Lit(ref _sh[234], _ln[234], ((V)(0.75))));
CR_4513 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4504, "col", ref _ic4515[784]), ((V)(0.86))), Lit(ref _sh[235], _ln[235], ((V)(0.2))));
Ls_4514 = Arr(PA_4508, FL_4509, FL2_4510, CR_4513);
InvokeC(GetC(S_4504, "faces", ref _ic4515[785]), "forEach", ref _mc4524[356], Fn((V _arrowThis4523, int _argc4516, V F_4522, V _a4519, V _a4520, V _a4521, V[] _rest4517) => {
if (Truthy(Call(bigF_82, V.Undef, F_4522, ((V)(30D))))) {
Call(fleck_83, V.Undef, FL_4509, FL2_4510, F_4522, R_4495, ((V)(0.06)), ((V)(0.25)));
}
return default;
}, 1, "", true));
if (SEqS(r_4506, "seat")) {
V fc_4525 = default;
InvokeC(Call(caps_50, V.Undef, S_4504, ((V)(2D))), "forEach", ref _mc4524[359], Fn((V _arrowThis4533, int _argc4526, V F_4532, V _a4529, V _a4530, V _a4531, V[] _rest4527) => {
MC[] _mc4535 = _mc;
IC[] _ic4536 = _ic;
V G_4534 = default;
G_4534 = Call(fr2_39, V.Undef, F_4532);
Call(spot_25, V.Undef, PA_4508, InvokeC(G_4534, "at", ref _mc4535[357], ((V)(0D)), ((V)(2D))), GetC(G_4534, "n", ref _ic4536[786]), ((V)(12D)), ((V)(12D)), ((V)(0.2)), ((V)(14D)));
Call(spot_25, V.Undef, PA_4508, InvokeC(G_4534, "at", ref _mc4535[358], ((V)(0D)), ((V)(2D))), GetC(G_4534, "n", ref _ic4536[787]), ((V)(6D)), ((V)(7D)), ((V)(0.2)), ((V)(10D)));
Call(crease_85, V.Undef, CR_4513, F_4532, R_4495, ((V)(3D)), ((V)(26D)), ((V)(30D)), ((V)(7D)));
return default;
}, 1, "", true));
fc_4525 = Call(frontF_86, V.Undef, S_4504);
if (Truthy(fc_4525)) {
Call(wavy_46, V.Undef, PA_4508, fc_4525, FnTup((V _arrowThis4545, int _argc4537, V t_4543, V G_4544, V _a4541, V _a4542, V[] _rest4538) => {
V W_4546 = default;
V H_4547 = default;
{ Tup _t4548 = CallT(WH2_84, V.Undef, G_4544).Listed();
W_4546 = _t4548.Get(0);
H_4547 = _t4548.Get(1);
}
return new Tup(((V)((((-ToNum(W_4546)) / 2D) + (ToNum(W_4546) * ToNum(t_4543))))), ((V)((ToNum(H_4547) * 0.3))));
return default;
}, 2, "", true), ((V)(16D)), ((V)(2.2)), ((V)(1D)));
}
Call(ringL_49, V.Undef, WL_4511, S_4504, ((V)(4D)), ((V)(6D)), ((V)(0.65)), ((V)(0.6)));
Call(stitchRing_87, V.Undef, ST_4512, S_4504, ((V)(3D)), ((V)(6D)));
InvokeC(Ls_4514, "push", ref _mc4524[360], WL_4511, ST_4512);
}
if (SEqS(r_4506, "back")) {
InvokeC(Call(caps_50, V.Undef, S_4504, ((V)(2D))), "forEach", ref _mc4524[362], Fn((V _arrowThis4556, int _argc4549, V F_4555, V _a4552, V _a4553, V _a4554, V[] _rest4550) => {
MC[] _mc4558 = _mc;
IC[] _ic4559 = _ic;
V G_4557 = default;
G_4557 = Call(fr2_39, V.Undef, F_4555);
Call(spot_25, V.Undef, PA_4508, InvokeC(G_4557, "at", ref _mc4558[361], ((V)(0D)), ((V)(6D))), GetC(G_4557, "n", ref _ic4559[788]), ((V)(14D)), ((V)(10D)), ((V)(0D)), ((V)(14D)));
Call(crease_85, V.Undef, CR_4513, F_4555, R_4495, ((V)(2D)), ((V)(32D)), ((V)(16D)), ((V)(9D)));
return default;
}, 1, "", true));
if (((ToNum(GetLen(GetC(S_4504, "pts", ref _ic4515[789]))) % 5D) == 0D)) {
Call(ringL_49, V.Undef, WL_4511, S_4504, ((V)(3D)), ((V)(5D)), ((V)(0.6)), ((V)(0D)));
Call(stitchRing_87, V.Undef, ST_4512, S_4504, ((V)(2D)), ((V)(5D)));
}
InvokeC(Ls_4514, "push", ref _mc4524[363], WL_4511, ST_4512);
}
if (SEqS(r_4506, "roll")) {
InvokeC(GetC(S_4504, "faces", ref _ic4515[795]), "forEach", ref _mc4524[364], Fn((V _arrowThis4567, int _argc4560, V F_4566, V _a4563, V _a4564, V _a4565, V[] _rest4561) => {
IC[] _ic4568 = _ic;
if (((!(Truthy(GetC(F_4566, "cap", ref _ic4568[790]))) && GtN(GetI(GetC(F_4566, "n", ref _ic4568[791]), 1), 0.55)) && GtN(InvokeSpread(GV("Math", ref _ic4568[794]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_4566, "q", ref _ic4568[792]), 3), GetI(GetC(F_4566, "q", ref _ic4568[793]), 0))).V), 30D))) {
Call(wavy_46, V.Undef, PA_4508, F_4566, FnTup((V _arrowThis4577, int _argc4569, V t_4575, V G_4576, V _a4573, V _a4574, V[] _rest4570) => {
V W_4578 = default;
V H_4579 = default;
{ Tup _t4580 = CallT(WH2_84, V.Undef, G_4576).Listed();
W_4578 = _t4580.Get(0);
H_4579 = _t4580.Get(1);
}
return (Gt(W_4578, H_4579) ? new Tup(((V)((((-ToNum(W_4578)) / 2D) + (ToNum(W_4578) * ToNum(t_4575))))), ((V)(((FdLibm.Sin((ToNum(t_4575) * 9D)) * ToNum(H_4579)) * 0.12)))) : new Tup(((V)(((FdLibm.Sin((ToNum(t_4575) * 9D)) * ToNum(W_4578)) * 0.12))), ((V)((((-ToNum(H_4579)) / 2D) + (ToNum(H_4579) * ToNum(t_4575)))))));
return default;
}, 2, "", true), ((V)(20D)), ((V)(2.4)), ((V)(1D)));
}
return default;
}, 1, "", true));
if (((ToNum(GetLen(GetC(S_4504, "pts", ref _ic4515[796]))) % 4D) == 0D)) {
Call(ringL_49, V.Undef, WL_4511, S_4504, ((V)(0D)), ((V)(4D)), ((V)(0.5)), ((V)(0D)));
Call(ringL_49, V.Undef, WL_4511, S_4504, ((V)(3D)), ((V)(4D)), ((V)(0.5)), ((V)(0D)));
}
PushC(Ls_4514, ref _mc4524[365], WL_4511);
}
Call(on_4494, V.Undef, S_4504, Ls_4514);
return default;
}, 1, "", true));
InvokeC(InvokeC(B_4496, "filter", ref _mc4581[370], Fn((V _arrowThis4646, int _argc4639, V b_4645, V _a4642, V _a4643, V _a4644, V[] _rest4640) => {
IC[] _ic4647 = _ic;
return (SEqS(GetC(b_4645, "r", ref _ic4647[803]), "pil") ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc4581[371], Fn((V _arrowThis4591, int _argc4582, V _a4584, V i_4588, V _a4586, V _a4587, V[] _rest4583) => {
MC[] _mc4603 = _mc;
IC[] _ic4594 = _ic;
V S_4590 = default;
if (_a4584.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4584));
{ V _t4589 = Get(_a4584, "S");
S_4590 = _t4589; }
if (SEqN(i_4588, 0D)) {
V D1_4592 = default;
V D2_4593 = default;
SetC(S_4590, "col", ((V)("#ebe3d4")), ref _ic4594[797]);
D1_4592 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[236], _ln[236], ((V)(0.6))));
D2_4593 = Call(dec_24, V.Undef, ((V)("#c9bfae")), Lit(ref _sh[237], _ln[237], ((V)(0.5))));
InvokeC(GetC(S_4590, "faces", ref _ic4594[798]), "forEach", ref _mc4603[367], Fn((V _arrowThis4602, int _argc4595, V F_4601, V _a4598, V _a4599, V _a4600, V[] _rest4596) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_4601, ((V)(6D)))))) {
return default;
}
Call(dots_48, V.Undef, D1_4592, F_4601, ((V)(1.9)), ((V)(0.5)), Lit(ref _sh[238], _ln[238], ((V)(0.92)), ((V)(1D)), ((V)(5D))));
Call(dots_48, V.Undef, D2_4593, F_4601, ((V)(1.9)), ((V)(0.36)), Lit(ref _sh[239], _ln[239], ((V)(0.92)), ((V)(1D)), ((V)(5D)), Arr(((V)(0.95)), ((V)(0.8)))));
return default;
}, 1, "", true));
Call(on_4494, V.Undef, S_4590, Arr(D1_4592, D2_4593));
} else {
V H1_4604 = default;
V H2_4605 = default;
V ED_4606 = default;
SetC(S_4590, "col", ((V)("#4a4a50")), ref _ic4594[799]);
H1_4604 = Call(dec_24, V.Undef, ((V)("#6a6a72")), Lit(ref _sh[240], _ln[240], ((V)(0.6))));
H2_4605 = Call(dec_24, V.Undef, ((V)("#34343a")), Lit(ref _sh[241], _ln[241], ((V)(0.6))));
ED_4606 = Call(dec_24, V.Undef, ((V)("#2a2a2e")), Lit(ref _sh[242], _ln[242], ((V)(0.6))));
InvokeC(GetC(S_4590, "faces", ref _ic4594[802]), "forEach", ref _mc4603[369], Fn((V _arrowThis4614, int _argc4607, V F_4613, V _a4610, V _a4611, V _a4612, V[] _rest4608) => {
MC[] _mc4638 = _mc;
IC[] _ic4617 = _ic;
V G_4615 = default;
V E_4616 = default;
if (!(Truthy(Call(bigF_82, V.Undef, F_4613, ((V)(6D)))))) {
return default;
}
G_4615 = Call(fr2_39, V.Undef, F_4613);
E_4616 = Call(ext2_44, V.Undef, GetC(G_4615, "P", ref _ic4617[800]));
{
V c_4618 = default;
c_4618 = ((V)((-ToNum(E_4616))));
while (true) {
V c_4618_it = c_4618;
if (!(Lt(c_4618_it, E_4616))) break;
InvokeC(Arr(((V)((PI_22 / 4D))), ((V)(((-PI_22) / 4D)))), "forEach", ref _mc4638[368], Fn((V _arrowThis4628, int _argc4620, V a_4626, V j_4627, V _a4624, V _a4625, V[] _rest4621) => {
V x0_4629 = default;
x0_4629 = Add(c_4618_it, ((V)((ToNum(j_4627) * 1.5))));
Call(wavy_46, V.Undef, (Truthy(j_4627) ? H2_4605 : H1_4604), F_4613, FnTup((V _arrowThis4637, int _argc4630, V t_4636, V _a4633, V _a4634, V _a4635, V[] _rest4631) => {
return new Tup(Add(x0_4629, ((V)(((Truthy(j_4627) ? (-1D) : 1D) * 0.5)))), ((V)(((-ToNum(E_4616)) + ((2D * ToNum(E_4616)) * ToNum(t_4636))))));
}, 1, "", true), ((V)(6D)), ((V)(0.5)));
return default;
}, 2, "", true));
c_4618 = c_4618_it;
c_4618 = Add(c_4618, ((V)(3D)));
}
}
Call(hatch_45, V.Undef, H1_4604, F_4613, ((V)((PI_22 / 4D))), ((V)(3D)), ((V)(0.35)), Lit(ref _sh[243], _ln[243], ((V)(0.92))));
Call(hatch_45, V.Undef, H2_4605, F_4613, ((V)(((-PI_22) / 4D))), ((V)(3D)), ((V)(0.35)), Lit(ref _sh[244], _ln[244], ((V)(0.92)), ((V)(1.5))));
if (Truthy(GetC(F_4613, "cap", ref _ic4617[801]))) {
Call(outline_47, V.Undef, ED_4606, F_4613, ((V)(0.93)), ((V)(0.4)));
}
return default;
}, 1, "", true));
Call(on_4494, V.Undef, S_4590, Arr(H1_4604, H2_4605, ED_4606));
}
return default;
}, 2, "", true));
if (li_4492.IsNullish) {
V ch_4648 = default;
ch_4648 = GetI(InvokeC(InvokeC(B_4496, "filter", ref _mc4581[372], Fn((V _arrowThis4666, int _argc4659, V b_4665, V _a4662, V _a4663, V _a4664, V[] _rest4660) => {
IC[] _ic4667 = _ic;
return (SEqS(GetC(b_4665, "r", ref _ic4667[808]), "seat") ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc4581[373], Fn((V _arrowThis4657, int _argc4649, V a_4655, V b_4656, V _a4653, V _a4654, V[] _rest4650) => {
IC[] _ic4658 = _ic;
return ((V)(((ToNum(GetI(GetC(b_4656, "L", ref _ic4658[804]), 5)) - ToNum(GetI(GetC(b_4656, "L", ref _ic4658[805]), 4))) - (ToNum(GetI(GetC(a_4655, "L", ref _ic4658[806]), 5)) - ToNum(GetI(GetC(a_4655, "L", ref _ic4658[807]), 4))))));
}, 2, "", true)), 0);
if (Truthy((ch_4648 is var _t4669 && !Truthy(_t4669) ? _t4669 : (((ToNum(GetI(GetC(ch_4648, "L", ref _ic4668[809]), 5)) - ToNum(GetI(GetC(ch_4648, "L", ref _ic4668[810]), 4))) > 75D) ? V.True : V.False)))) {
V BC_4670 = default;
V BL_4671 = default;
V BK_4672 = default;
V BS_4673 = default;
V BF_4674 = default;
V FR_4675 = default;
BC_4670 = ((V)("#7b8088"));
BL_4671 = Call(dec_24, V.Undef, BC_4670);
BK_4672 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, BC_4670, ((V)(0.82))), Lit(ref _sh[245], _ln[245], ((V)(0.5))));
BS_4673 = Call(dec_24, V.Undef, ((V)("#efe6d6")), Lit(ref _sh[246], _ln[246], ((V)(0.9))));
BF_4674 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, BC_4670, ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[247], _ln[247], ((V)(0.7))));
FR_4675 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, BC_4670, ((V)(0.9))));
InvokeC(Call(caps_50, V.Undef, GetC(ch_4648, "S", ref _ic4668[816]), ((V)(2D))), "forEach", ref _mc4581[389], Fn((V _arrowThis4683, int _argc4676, V F_4682, V _a4679, V _a4680, V _a4681, V[] _rest4677) => {
MC[] _mc4693 = _mc;
IC[] _ic4694 = _ic;
V G_4684 = default;
V W_4685 = default;
V H_4686 = default;
double a0_4687 = 0;
double a1_4688 = 0;
double b0_4689 = 0;
double b1_4690 = 0;
V Q_4691 = default;
G_4684 = Call(fr2_39, V.Undef, F_4682);
{ Tup _t4692 = CallT(WH2_84, V.Undef, G_4684).Listed();
W_4685 = _t4692.Get(0);
H_4686 = _t4692.Get(1);
}
a0_4687 = (((-ToNum(W_4685)) / 2D) + 2.5);
a1_4688 = ((ToNum(W_4685) / 2D) - 2.5);
b0_4689 = (((-ToNum(H_4686)) / 2D) + 3D);
b1_4690 = (b0_4689 + 22D);
Q_4691 = Arr(InvokeC(G_4684, "at", ref _mc4693[374], ((V)(a0_4687)), ((V)(b0_4689))), InvokeC(G_4684, "at", ref _mc4693[375], ((V)(a1_4688)), ((V)(b0_4689))), InvokeC(G_4684, "at", ref _mc4693[376], ((V)((a1_4688 - 0.6))), ((V)(b1_4690))), InvokeC(G_4684, "at", ref _mc4693[377], ((V)((a0_4687 + 0.6))), ((V)(b1_4690))));
InvokeC(BL_4671, "poly", ref _mc4693[378], Q_4691, GetC(G_4684, "n", ref _ic4694[811]));
Call(hatch_45, V.Undef, BK_4672, Lit(ref _sh[248], _ln[248], Q_4691, GetC(G_4684, "n", ref _ic4694[812])), ((V)((PI_22 / 4D))), ((V)(1.4)), ((V)(0.3)), Lit(ref _sh[249], _ln[249], ((V)(0.95))));
InvokeC(Arr(((V)(3D)), ((V)(4.6))), "forEach", ref _mc4693[382], Fn((V _arrowThis4702, int _argc4695, V y_4701, V _a4698, V _a4699, V _a4700, V[] _rest4696) => {
MC[] _mc4703 = _mc;
IC[] _ic4704 = _ic;
return InvokeC(BS_4673, "line", ref _mc4703[381], Arr(InvokeC(G_4684, "at", ref _mc4703[379], ((V)((a0_4687 + 0.3))), Add(((V)(b0_4689)), y_4701)), InvokeC(G_4684, "at", ref _mc4703[380], ((V)((a1_4688 - 0.3))), Add(((V)(b0_4689)), y_4701))), GetC(G_4684, "n", ref _ic4704[813]), ((V)(0.7)));
}, 1, "", true));
InvokeC(BF_4674, "line", ref _mc4693[385], Arr(InvokeC(G_4684, "at", ref _mc4693[383], ((V)((a0_4687 + 0.5))), ((V)((b0_4689 + 11D)))), InvokeC(G_4684, "at", ref _mc4693[384], ((V)((a1_4688 - 0.5))), ((V)((b0_4689 + 11.4))))), GetC(G_4684, "n", ref _ic4694[814]), ((V)(0.45)));
Call(rep_29, V.Undef, ((V)(Round(((a1_4688 - a0_4687) / 1.3)))), Fn((V _arrowThis4712, int _argc4705, V i_4711, V _a4708, V _a4709, V _a4710, V[] _rest4706) => {
MC[] _mc4714 = _mc;
IC[] _ic4715 = _ic;
double a_4713 = 0;
a_4713 = ((a0_4687 + 0.6) + (ToNum(i_4711) * 1.3));
InvokeC(FR_4675, "line", ref _mc4714[388], Arr(InvokeC(G_4684, "at", ref _mc4714[386], ((V)(a_4713)), ((V)((b0_4689 + 0.2)))), InvokeC(G_4684, "at", ref _mc4714[387], ((V)((a_4713 + 0.2))), ((V)((b0_4689 - 2D))))), GetC(G_4684, "n", ref _ic4715[815]), ((V)(0.35)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(on_4494, V.Undef, GetC(ch_4648, "S", ref _ic4668[817]), Arr(BL_4671, BK_4672, BS_4673, BF_4674, FR_4675));
}
}
return default;
}, 3, "", true);
SetC(N_21, "cognac25", Fn((V _arrowThis4723, int _argc4716, V S_4722, V _a4719, V _a4720, V _a4721, V[] _rest4717) => {
return Call(rsWrap_90, V.Undef, S_4722, cogTex_93);
}, 1, "", true), ref _ic115[818]);
velTex_94 = Fn((V _arrowThis4733, int _argc4724, V o_4730, V P_4731, V li_4732, V _a4729, V[] _rest4725) => {
MC[] _mc4759 = _mc;
IC[] _ic4907 = _ic;
V on_4734 = default;
V R_4735 = default;
V F0_4736 = default;
V B_4737 = default;
V nap_4738 = default;
on_4734 = Call(glue_27, V.Undef, o_4730);
R_4735 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("vl25").V(li_4732).End())));
F0_4736 = Call(F0of_69, V.Undef, P_4731);
B_4737 = InvokeC(InvokeC(o_4730, "map", ref _mc4759[390], Fn((V _arrowThis4758, int _argc4751, V S_4757, V _a4754, V _a4755, V _a4756, V[] _rest4752) => {
return Lit(ref _sh[250], _ln[250], S_4757, Call(bbS_38, V.Undef, S_4757));
}, 1, "", true)), "filter", ref _mc4759[391], Fn((V _arrowThis4746, int _argc4739, V b_4745, V _a4742, V _a4743, V _a4744, V[] _rest4740) => {
IC[] _ic4747 = _ic;
return (((GetC(GetC(b_4745, "S", ref _ic4747[819]), "pts", ref _ic4747[820]) is var _t4748 && !Truthy(_t4748) ? _t4748 : GetLen(GetC(GetC(b_4745, "S", ref _ic4747[821]), "pts", ref _ic4747[822]))) is var _t4749 && !Truthy(_t4749) ? _t4749 : (!(Truthy(GetC(GetC(b_4745, "S", ref _ic4747[823]), "par", ref _ic4747[824]))) ? V.True : V.False)) is var _t4750 && !Truthy(_t4750) ? _t4750 : (!(Truthy(GetC(GetC(b_4745, "S", ref _ic4747[825]), "emit", ref _ic4747[826]))) ? V.True : V.False));
}, 1, "", true));
nap_4738 = FnTup((V _arrowThis4767, int _argc4760, V S_4766, V _a4763, V _a4764, V _a4765, V[] _rest4761) => {
IC[] _ic4768 = _ic;
return new Tup(Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4766, "col", ref _ic4768[827]), ((V)("#ffffff")), ((V)(0.22))), Lit(ref _sh[251], _ln[251], ((V)(0.18)))), Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4766, "col", ref _ic4768[828]), ((V)(0.88))), Lit(ref _sh[252], _ln[252], ((V)(0.13)))));
}, 1, "", true);
InvokeC(B_4737, "forEach", ref _mc4759[400], Fn((V _arrowThis4779, int _argc4769, V _a4771, V _a4772, V _a4773, V _a4774, V[] _rest4770) => {
MC[] _mc4797 = _mc;
IC[] _ic4783 = _ic;
double w_4780 = 0;
double h_4781 = 0;
double d_4782 = 0;
V S_4776 = default;
V L_4778 = default;
if (_a4771.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4771));
{ V _t4775 = Get(_a4771, "S");
S_4776 = _t4775; }
{ V _t4777 = Get(_a4771, "L");
L_4778 = _t4777; }
w_4780 = (ToNum(GetI(L_4778, 1)) - ToNum(GetI(L_4778, 0)));
h_4781 = (ToNum(GetI(L_4778, 3)) - ToNum(GetI(L_4778, 2)));
d_4782 = (ToNum(GetI(L_4778, 5)) - ToNum(GetI(L_4778, 4)));
if (((((SEqN(li_4732, 2D) && ((ToNum(GetLen(GetC(S_4776, "pts", ref _ic4783[829]))) % 6D) == 0D)) && (w_4780 > 50D)) && (w_4780 < 60D)) && (d_4782 > 60D))) {
V D1_4784 = default;
V D2_4785 = default;
V WL_4786 = default;
V WS_4787 = default;
{ Tup _t4788 = CallT(nap_4738, V.Undef, S_4776).Listed();
D1_4784 = _t4788.Get(0);
D2_4785 = _t4788.Get(1);
}
WL_4786 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4776, "col", ref _ic4783[830]), ((V)(0.7))), Lit(ref _sh[253], _ln[253], ((V)(0.8))));
WS_4787 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4776, "col", ref _ic4783[831]), ((V)(0.55))), Lit(ref _sh[254], _ln[254], ((V)(0.4))));
InvokeC(Call(caps_50, V.Undef, S_4776, ((V)(2D))), "forEach", ref _mc4797[392], Fn((V _arrowThis4796, int _argc4789, V F_4795, V _a4792, V _a4793, V _a4794, V[] _rest4790) => {
return Call(velvet_58, V.Undef, D1_4784, D2_4785, F_4795, R_4735, ((V)(4D)));
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_4776, ((V)(3D))), "forEach", ref _mc4797[393], Fn((V _arrowThis4805, int _argc4798, V F_4804, V _a4801, V _a4802, V _a4803, V[] _rest4799) => {
IC[] _ic4806 = _ic;
if (GtN(GetI(GetC(F_4804, "n", ref _ic4806[832]), 2), 0.7)) {
Call(velvet_58, V.Undef, D1_4784, D2_4785, F_4804, R_4735, ((V)(2D)));
}
return default;
}, 1, "", true));
Call(ringL_49, V.Undef, WL_4786, S_4776, ((V)(4D)), ((V)(6D)), ((V)(0.7)), ((V)(0.6)));
Call(ringL_49, V.Undef, WS_4787, S_4776, ((V)(3D)), ((V)(6D)), ((V)(0.4)), ((V)(0D)));
Call(on_4734, V.Undef, S_4776, Arr(D1_4784, D2_4785, WS_4787, WL_4786));
return default;
}
if (((SEqN(li_4732, 2D) && (System.Math.Abs((w_4780 - 24D)) < 3D)) && (System.Math.Abs((h_4781 - 24D)) < 3D))) {
V D1_4807 = default;
V D2_4808 = default;
V PG_4809 = default;
V TC_4810 = default;
double zf_4811 = 0;
{ Tup _t4812 = CallT(nap_4738, V.Undef, S_4776).Listed();
D1_4807 = _t4812.Get(0);
D2_4808 = _t4812.Get(1);
}
PG_4809 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4776, "col", ref _ic4783[833]), ((V)(0.68))), Lit(ref _sh[255], _ln[255], ((V)(0.85))));
TC_4810 = Call(shade_18, V.Undef, GetC(S_4776, "col", ref _ic4783[834]), ((V)(0.82)));
InvokeC(Call(caps_50, V.Undef, S_4776, ((V)(2D))), "forEach", ref _mc4797[394], Fn((V _arrowThis4820, int _argc4813, V F_4819, V _a4816, V _a4817, V _a4818, V[] _rest4814) => {
Call(velvet_58, V.Undef, D1_4807, D2_4808, F_4819, R_4735, ((V)(3D)));
Call(outline_47, V.Undef, PG_4809, F_4819, ((V)(0.95)), ((V)(0.55)));
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_4776, ((V)(1D))), "forEach", ref _mc4797[395], Fn((V _arrowThis4828, int _argc4821, V F_4827, V _a4824, V _a4825, V _a4826, V[] _rest4822) => {
return Call(outline_47, V.Undef, PG_4809, F_4827, ((V)(0.95)), ((V)(0.55)));
}, 1, "", true));
zf_4811 = (ToNum(GetI(L_4778, 5)) - 3D);
InvokeC(Arr(Arr(Add(GetI(L_4778, 0), ((V)(2D))), Add(GetI(L_4778, 2), ((V)(2D))), ((V)(1D))), Arr(((V)((ToNum(GetI(L_4778, 1)) - 2D))), Add(GetI(L_4778, 2), ((V)(2D))), ((V)(1D))), Arr(Add(GetI(L_4778, 0), ((V)(2.4))), ((V)((ToNum(GetI(L_4778, 3)) - 2.4))), ((V)(0D))), Arr(((V)((ToNum(GetI(L_4778, 1)) - 2.4))), ((V)((ToNum(GetI(L_4778, 3)) - 2.4))), ((V)(0D)))), "forEach", ref _mc4797[397], Fn((V _arrowThis4842, int _argc4829, V _a4831, V _a4832, V _a4833, V _a4834, V[] _rest4830) => {
MC[] _mc4844 = _mc;
V T_4843 = default;
V x_4837 = default;
V y_4839 = default;
V tl_4841 = default;
{ V _t4835 = ListOf(_a4831);
{ V _t4836 = GetIdx(_t4835, 0D);
x_4837 = _t4836; }
{ V _t4838 = GetIdx(_t4835, 1D);
y_4839 = _t4838; }
{ V _t4840 = GetIdx(_t4835, 2D);
tl_4841 = _t4840; }
}
T_4843 = Arr(Call(ball_12, V.Undef, x_4837, y_4839, ((V)(zf_4811)), ((V)(1.1)), TC_4810, Lit(ref _sh[256], _ln[256], ((V)(3D)), ((V)(8D)), ((V)(1D)))));
if (Truthy(tl_4841)) {
PushC(T_4843, ref _mc4844[396], Call(solid_11, V.Undef, Lit(ref _sh[257], _ln[257], ((V)("y")), ((V)("el")), Arr(x_4837, ((V)(zf_4811))), ((V)(0.5)), ((V)(0.5)), ((V)(6D)), Arr(Arr(((V)((ToNum(y_4839) - 4.2))), ((V)(0D)), ((V)(1.4))), Arr(((V)((ToNum(y_4839) - 1.4))), ((V)(0D)), ((V)(0.8))), Arr(((V)((ToNum(y_4839) - 0.8))), ((V)(0D)), ((V)(0.5)))), TC_4810, ((V)("fab")), ((V)(1D)))));
}
Call(on_4734, V.Undef, S_4776, T_4843, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
Call(on_4734, V.Undef, S_4776, Arr(D1_4807, D2_4808, PG_4809));
return default;
}
if (((SEq(GetC(S_4776, "col", ref _ic4783[835]), F0_4736) || SEq(GetC(S_4776, "col", ref _ic4783[836]), Call(shade_18, V.Undef, F0_4736, ((V)(0.86))))) || SEq(GetC(S_4776, "col", ref _ic4783[837]), Call(mix_19, V.Undef, F0_4736, ((V)("#ffffff")), ((V)(0.09)))))) {
V D1_4845 = default;
V D2_4846 = default;
{ Tup _t4847 = CallT(nap_4738, V.Undef, S_4776).Listed();
D1_4845 = _t4847.Get(0);
D2_4846 = _t4847.Get(1);
}
InvokeC(Call(sides_51, V.Undef, S_4776, ((V)(6D))), "forEach", ref _mc4797[398], Fn((V _arrowThis4855, int _argc4848, V F_4854, V _a4851, V _a4852, V _a4853, V[] _rest4849) => {
IC[] _ic4856 = _ic;
if ((GtN(GetI(GetC(F_4854, "n", ref _ic4856[838]), 1), (-0.3)) && GtN(InvokeSpread(GV("Math", ref _ic4856[841]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_4854, "q", ref _ic4856[839]), 1), GetI(GetC(F_4854, "q", ref _ic4856[840]), 0))).V), 6D))) {
Call(velvet_58, V.Undef, D1_4845, D2_4846, F_4854, R_4735, ((V)(2D)));
}
return default;
}, 1, "", true));
if (LtN(GetI(L_4778, 2), 40D)) {
InvokeC(Call(caps_50, V.Undef, S_4776, ((V)(2D))), "forEach", ref _mc4797[399], Fn((V _arrowThis4864, int _argc4857, V F_4863, V _a4860, V _a4861, V _a4862, V[] _rest4858) => {
return Call(velvet_58, V.Undef, D1_4845, D2_4846, F_4863, R_4735, ((V)(2D)));
}, 1, "", true));
}
Call(on_4734, V.Undef, S_4776, Arr(D1_4845, D2_4846));
}
return default;
}, 1, "", true));
if ((SEqN(li_4732, 1D) || SEqN(li_4732, 3D))) {
V rl_4865 = default;
rl_4865 = InvokeC(B_4737, "find", ref _mc4759[401], Fn((V _arrowThis4873, int _argc4866, V b_4872, V _a4869, V _a4870, V _a4871, V[] _rest4867) => {
IC[] _ic4874 = _ic;
return (((SEq(GetC(GetC(b_4872, "S", ref _ic4874[842]), "col", ref _ic4874[843]), F0_4736) ? V.True : V.False) is var _t4875 && !Truthy(_t4875) ? _t4875 : GetLen(Call(caps_50, V.Undef, GetC(b_4872, "S", ref _ic4874[844]), ((V)(2D))))) is var _t4876 && !Truthy(_t4876) ? _t4876 : (GtN(GetI(GetC(b_4872, "L", ref _ic4874[845]), 2), 40D) ? V.True : V.False));
}, 1, "", true));
if (Truthy(rl_4865)) {
{
V PD_4877 = default;
V PL_4878 = default;
V BT_4879 = default;
PD_4877 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, F0_4736, ((V)(0.62))), Lit(ref _sh[258], _ln[258], ((V)(0.7))));
PL_4878 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, F0_4736, ((V)("#ffffff")), ((V)(0.25))), Lit(ref _sh[259], _ln[259], ((V)(0.4))));
BT_4879 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, F0_4736, ((V)(0.55))));
InvokeC(Call(caps_50, V.Undef, GetC(rl_4865, "S", ref _ic4907[849]), ((V)(2D))), "forEach", ref _mc4759[409], Fn((V _arrowThis4887, int _argc4880, V F_4886, V _a4883, V _a4884, V _a4885, V[] _rest4881) => {
MC[] _mc4905 = _mc;
IC[] _ic4906 = _ic;
V G_4888 = default;
V W_4889 = default;
V H_4890 = default;
G_4888 = Call(fr2_39, V.Undef, F_4886);
{ Tup _t4891 = CallT(WH2_84, V.Undef, G_4888).Listed();
W_4889 = _t4891.Get(0);
H_4890 = _t4891.Get(1);
}
Call(rep_29, V.Undef, ((V)(14D)), Fn((V _arrowThis4899, int _argc4892, V i_4898, V _a4895, V _a4896, V _a4897, V[] _rest4893) => {
MC[] _mc4903 = _mc;
IC[] _ic4904 = _ic;
double a_4900 = 0;
double cx_4901 = 0;
double cy_4902 = 0;
a_4900 = (((ToNum(i_4898) / 14D) * 2D) * PI_22);
cx_4901 = FdLibm.Cos(a_4900);
cy_4902 = FdLibm.Sin(a_4900);
InvokeC(PD_4877, "line", ref _mc4903[404], Arr(InvokeC(G_4888, "at", ref _mc4903[402], ((V)((cx_4901 * 1.4))), ((V)((cy_4902 * 1.4)))), InvokeC(G_4888, "at", ref _mc4903[403], ((V)(((cx_4901 * ToNum(W_4889)) * 0.44))), ((V)(((cy_4902 * ToNum(H_4890)) * 0.44))))), GetC(G_4888, "n", ref _ic4904[846]), ((V)(0.35)), ((V)(1D)));
InvokeC(PL_4878, "line", ref _mc4903[407], Arr(InvokeC(G_4888, "at", ref _mc4903[405], ((V)((FdLibm.Cos((a_4900 + 0.12)) * 1.6))), ((V)((FdLibm.Sin((a_4900 + 0.12)) * 1.6)))), InvokeC(G_4888, "at", ref _mc4903[406], ((V)(((FdLibm.Cos((a_4900 + 0.12)) * ToNum(W_4889)) * 0.42))), ((V)(((FdLibm.Sin((a_4900 + 0.12)) * ToNum(H_4890)) * 0.42))))), GetC(G_4888, "n", ref _ic4904[847]), ((V)(0.3)), ((V)(1D)));
return default;
}, 1, "", true));
Call(spot_25, V.Undef, BT_4879, InvokeC(G_4888, "at", ref _mc4905[408], ((V)(0D)), ((V)(0D))), GetC(G_4888, "n", ref _ic4906[848]), ((V)(1.5)), ((V)(1.5)), ((V)(0D)), ((V)(10D)));
return default;
}, 1, "", true));
Call(on_4734, V.Undef, GetC(rl_4865, "S", ref _ic4907[850]), Arr(PD_4877, PL_4878, BT_4879));
}
if (SEqN(li_4732, 3D)) {
V L_4908 = default;
double x_4909 = 0;
double y_4910 = 0;
double z_4911 = 0;
double yw_4912 = 0;
double c_4913 = 0;
double s_4914 = 0;
V Pt_4915 = default;
V CV_4916 = default;
V PG1_4917 = default;
V TX_4918 = default;
V SP_4919 = default;
L_4908 = GetC(rl_4865, "L", ref _ic4907[851]);
x_4909 = (ToNum(Add(GetI(L_4908, 0), GetI(L_4908, 1))) / 2D);
y_4910 = (ToNum(GetI(L_4908, 3)) - 0.15);
z_4911 = 6D;
yw_4912 = 0.35;
c_4913 = FdLibm.Cos(yw_4912);
s_4914 = FdLibm.Sin(yw_4912);
Pt_4915 = FnTup((V _arrowThis4929, int _argc4920, V a_4926, V b_4927, V yy_4928, V _a4925, V[] _rest4921) => {
return new Tup(((V)(((x_4909 + (ToNum(a_4926) * c_4913)) + (ToNum(b_4927) * s_4914)))), yy_4928, ((V)(((z_4911 - (ToNum(a_4926) * s_4914)) + (ToNum(b_4927) * c_4913)))));
}, 3, "", true);
CV_4916 = Call(box_13, V.Undef, ((V)(x_4909)), ((V)(y_4910)), ((V)(z_4911)), ((V)(13D)), ((V)(0.9)), ((V)(17D)), ((V)("#7a2a2a")), Lit(ref _sh[260], _ln[260], ((V)(0.4)), ((V)(yw_4912)), ((V)("fab"))));
PG1_4917 = Call(box_13, V.Undef, ((V)(x_4909)), ((V)((y_4910 + 0.9))), ((V)(z_4911)), ((V)(12D)), ((V)(0.8)), ((V)(16D)), ((V)("#f4ecd8")), Lit(ref _sh[261], _ln[261], ((V)(0.3)), ((V)(yw_4912)), ((V)("fab"))));
TX_4918 = Call(dec_24, V.Undef, ((V)("#8a8072")), Lit(ref _sh[262], _ln[262], ((V)(0.6))));
SP_4919 = Call(dec_24, V.Undef, ((V)("#c9bfa8")), Lit(ref _sh[263], _ln[263], ((V)(0.9))));
InvokeC(SP_4919, "line", ref _mc4759[410], Arr(Call(Pt_4915, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)((y_4910 + 1.75)))), Call(Pt_4915, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((y_4910 + 1.75))))), Y3_37, ((V)(0.35)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc4759[412], Fn((V _arrowThis4937, int _argc4930, V sg_4936, V _a4933, V _a4934, V _a4935, V[] _rest4931) => {
return Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis4945, int _argc4938, V i_4944, V _a4941, V _a4942, V _a4943, V[] _rest4939) => {
MC[] _mc4947 = _mc;
double b_4946 = 0;
b_4946 = ((-6D) + (ToNum(i_4944) * 1.9));
InvokeC(TX_4918, "line", ref _mc4947[411], Arr(Call(Pt_4915, V.Undef, ((V)((ToNum(sg_4936) * 1.2))), ((V)(b_4946)), ((V)((y_4910 + 1.75)))), Call(Pt_4915, V.Undef, ((V)((ToNum(sg_4936) * (SEqN(i_4944, 6D) ? 3.5 : 5.2)))), ((V)(b_4946)), ((V)((y_4910 + 1.75))))), Y3_37, ((V)(0.28)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(on_4734, V.Undef, GetC(rl_4865, "S", ref _ic4907[852]), Arr(CV_4916, PG1_4917, TX_4918, SP_4919));
}
}
}
return default;
}, 3, "", true);
SetC(N_21, "chester25V", Fn((V _arrowThis4955, int _argc4948, V S_4954, V _a4951, V _a4952, V _a4953, V[] _rest4949) => {
return Call(chesWrap_68, V.Undef, S_4954, velTex_94, leaBase_71);
}, 1, "", true), ref _ic115[853]);
foldTex_95 = Fn((V _arrowThis4964, int _argc4956, V o_4962, V P_4963, V _a4960, V _a4961, V[] _rest4957) => {
MC[] _mc4989 = _mc;
V on_4965 = default;
V R_4966 = default;
V B_4967 = default;
double feet_4968 = 0;
on_4965 = Call(glue_27, V.Undef, o_4962);
R_4966 = Call(R0_28, V.Undef, ((V)("fd25")));
B_4967 = InvokeC(InvokeC(o_4962, "filter", ref _mc4989[413], Fn((V _arrowThis4984, int _argc4977, V S_4983, V _a4980, V _a4981, V _a4982, V[] _rest4978) => {
IC[] _ic4985 = _ic;
return (((S_4983 is var _t4986 && !Truthy(_t4986) ? _t4986 : GetC(S_4983, "pts", ref _ic4985[854])) is var _t4987 && !Truthy(_t4987) ? _t4987 : GetLen(GetC(S_4983, "pts", ref _ic4985[855]))) is var _t4988 && !Truthy(_t4988) ? _t4988 : (!(Truthy(GetC(S_4983, "par", ref _ic4985[856]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _mc4989[414], Fn((V _arrowThis4976, int _argc4969, V S_4975, V _a4972, V _a4973, V _a4974, V[] _rest4970) => {
return Lit(ref _sh[264], _ln[264], S_4975, Call(bbS_38, V.Undef, S_4975));
}, 1, "", true));
feet_4968 = 0D;
InvokeC(B_4967, "forEach", ref _mc4989[451], Fn((V _arrowThis5000, int _argc4990, V _a4992, V _a4993, V _a4994, V _a4995, V[] _rest4991) => {
MC[] _mc5019 = _mc;
IC[] _ic5004 = _ic;
double w_5001 = 0;
double h_5002 = 0;
double d_5003 = 0;
V S_4997 = default;
V L_4999 = default;
if (_a4992.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a4992));
{ V _t4996 = Get(_a4992, "S");
S_4997 = _t4996; }
{ V _t4998 = Get(_a4992, "L");
L_4999 = _t4998; }
w_5001 = (ToNum(GetI(L_4999, 1)) - ToNum(GetI(L_4999, 0)));
h_5002 = (ToNum(GetI(L_4999, 3)) - ToNum(GetI(L_4999, 2)));
d_5003 = (ToNum(GetI(L_4999, 5)) - ToNum(GetI(L_4999, 4)));
if ((SEqS(GetC(S_4997, "mat", ref _ic5004[857]), "wood") && (h_5002 < 5D))) {
V G1_5005 = default;
V G2_5006 = default;
V KN_5007 = default;
V SC_5008 = default;
V CV_5009 = default;
V WR_5010 = default;
G1_5005 = Call(dec_24, V.Undef, ((V)("#8e6a3e")), Lit(ref _sh[265], _ln[265], ((V)(0.5))));
G2_5006 = Call(dec_24, V.Undef, ((V)("#e2c08e")), Lit(ref _sh[266], _ln[266], ((V)(0.4))));
KN_5007 = Call(dec_24, V.Undef, ((V)("#6b4a26")), Lit(ref _sh[267], _ln[267], ((V)(0.7))));
SC_5008 = Call(dec_24, V.Undef, ((V)("#f2deb8")), Lit(ref _sh[268], _ln[268], ((V)(0.6))));
CV_5009 = Call(dec_24, V.Undef, ((V)("#5a3a1c")), Lit(ref _sh[269], _ln[269], ((V)(0.75))));
WR_5010 = Call(dec_24, V.Undef, ((V)("#7a5a34")), Lit(ref _sh[270], _ln[270], ((V)(0.35))));
InvokeC(GetC(S_4997, "faces", ref _ic5004[858]), "forEach", ref _mc5019[415], Fn((V _arrowThis5018, int _argc5011, V F_5017, V _a5014, V _a5015, V _a5016, V[] _rest5012) => {
if (Truthy(Call(bigF_82, V.Undef, F_5017, ((V)(6D))))) {
Call(grain_67, V.Undef, G1_5005, G2_5006, F_5017, R_4966, ((V)(1.1)), KN_5007);
}
return default;
}, 1, "", true));
InvokeC(InvokeC(GetC(S_4997, "faces", ref _ic5004[865]), "filter", ref _mc5019[432], Fn((V _arrowThis5071, int _argc5064, V F_5070, V _a5067, V _a5068, V _a5069, V[] _rest5065) => {
IC[] _ic5072 = _ic;
return ((GtN(GetI(GetC(F_5070, "n", ref _ic5072[864]), 1), 0.9) ? V.True : V.False) is var _t5073 && !Truthy(_t5073) ? _t5073 : Call(bigF_82, V.Undef, F_5070, ((V)(200D))));
}, 1, "", true)), "forEach", ref _mc5019[433], Fn((V _arrowThis5027, int _argc5020, V F_5026, V _a5023, V _a5024, V _a5025, V[] _rest5021) => {
MC[] _mc5053 = _mc;
IC[] _ic5052 = _ic;
V G_5028 = default;
G_5028 = Call(fr2_39, V.Undef, F_5026);
Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis5035, int _argc5029, V _a5031, V _a5032, V _a5033, V _a5034, V[] _rest5030) => {
MC[] _mc5040 = _mc;
IC[] _ic5041 = _ic;
double a_5036 = 0;
double b_5037 = 0;
double th_5038 = 0;
double l_5039 = 0;
a_5036 = ((ToNum(Call(R_4966, V.Undef)) - 0.5) * 30D);
b_5037 = ((ToNum(Call(R_4966, V.Undef)) - 0.5) * 28D);
th_5038 = (ToNum(Call(R_4966, V.Undef)) * PI_22);
l_5039 = (2D + (ToNum(Call(R_4966, V.Undef)) * 5D));
InvokeC(SC_5008, "line", ref _mc5040[418], Arr(InvokeC(G_5028, "at", ref _mc5040[416], ((V)(a_5036)), ((V)(b_5037))), InvokeC(G_5028, "at", ref _mc5040[417], ((V)((a_5036 + (FdLibm.Cos(th_5038) * l_5039)))), ((V)((b_5037 + (FdLibm.Sin(th_5038) * l_5039)))))), GetC(G_5028, "n", ref _ic5041[859]), ((V)(0.22)));
return default;
}, 0, "", true));
InvokeC(CV_5009, "line", ref _mc5053[420], Call(rep_29, V.Undef, ((V)(17D)), Fn((V _arrowThis5049, int _argc5042, V i_5048, V _a5045, V _a5046, V _a5047, V[] _rest5043) => {
MC[] _mc5051 = _mc;
double t_5050 = 0;
t_5050 = (((ToNum(i_5048) / 16D) * 2D) * PI_22);
return InvokeC(G_5028, "at", ref _mc5051[419], ((V)((10D + ((((1.8 * 16D) * Pow(FdLibm.Sin(t_5050), 3D)) / 16D) * 1.6)))), ((V)(((-10D) + ((((((13D * FdLibm.Cos(t_5050)) - (5D * FdLibm.Cos((2D * t_5050)))) - (2D * FdLibm.Cos((3D * t_5050)))) - FdLibm.Cos((4D * t_5050))) / 16D) * 2.6)))));
return default;
}, 1, "", true)), GetC(G_5028, "n", ref _ic5052[860]), ((V)(0.3)));
InvokeC(CV_5009, "line", ref _mc5053[425], Arr(InvokeC(G_5028, "at", ref _mc5053[421], ((V)(7.4)), ((V)((-7.6)))), InvokeC(G_5028, "at", ref _mc5053[422], ((V)(8.4)), ((V)((-7.6)))), InvokeC(G_5028, "at", ref _mc5053[423], ((V)(7.9)), ((V)((-7.6)))), InvokeC(G_5028, "at", ref _mc5053[424], ((V)(7.9)), ((V)((-6.2))))), GetC(G_5028, "n", ref _ic5052[861]), ((V)(0.25)));
InvokeC(CV_5009, "line", ref _mc5053[429], Arr(InvokeC(G_5028, "at", ref _mc5053[426], ((V)(11.6)), ((V)((-6.2)))), InvokeC(G_5028, "at", ref _mc5053[427], ((V)(11.6)), ((V)((-7.6)))), InvokeC(G_5028, "at", ref _mc5053[428], ((V)(12.6)), ((V)((-7.6))))), GetC(G_5028, "n", ref _ic5052[862]), ((V)(0.25)));
InvokeC(WR_5010, "line", ref _mc5053[431], Call(rep_29, V.Undef, ((V)(21D)), Fn((V _arrowThis5061, int _argc5054, V i_5060, V _a5057, V _a5058, V _a5059, V[] _rest5055) => {
MC[] _mc5063 = _mc;
double t_5062 = 0;
t_5062 = ((((ToNum(i_5060) / 20D) * 2D) * PI_22) * 0.92);
return InvokeC(G_5028, "at", ref _mc5063[430], ((V)(((-11D) + (FdLibm.Cos(t_5062) * 3D)))), ((V)(((-10D) + (FdLibm.Sin(t_5062) * 3D)))));
return default;
}, 1, "", true)), GetC(G_5028, "n", ref _ic5052[863]), ((V)(0.45)));
return default;
}, 1, "", true));
Call(on_4965, V.Undef, S_4997, Arr(G1_5005, G2_5006, KN_5007, SC_5008, CV_5009, WR_5010));
return default;
}
if (SEqS(GetC(S_4997, "mat", ref _ic5004[866]), "wood")) {
V CH_5074 = default;
V CG_5075 = default;
V PE_5076 = default;
V ST_5077 = default;
V SL_5078 = default;
V bf_5079 = default;
SetC(S_4997, "col", ((V)("#4f8f8a")), ref _ic5004[867]);
SetC(S_4997, "mat", ((V)("paint")), ref _ic5004[868]);
CH_5074 = Call(dec_24, V.Undef, ((V)("#c49a62")));
CG_5075 = Call(dec_24, V.Undef, ((V)("#8e6a3e")), Lit(ref _sh[271], _ln[271], ((V)(0.5))));
PE_5076 = Call(dec_24, V.Undef, ((V)("#3b6f6b")), Lit(ref _sh[272], _ln[272], ((V)(0.6))));
ST_5077 = Call(dec_24, V.Undef, ((V)("#f2c94c")));
SL_5078 = Call(dec_24, V.Undef, ((V)("#fff3b0")), Lit(ref _sh[273], _ln[273], ((V)(0.8))));
InvokeC(GetC(S_4997, "faces", ref _ic5004[873]), "forEach", ref _mc5019[439], Fn((V _arrowThis5087, int _argc5080, V F_5086, V _a5083, V _a5084, V _a5085, V[] _rest5081) => {
IC[] _ic5091 = _ic;
V G_5088 = default;
V P2_5089 = default;
V E_5090 = default;
if (!(Truthy(Call(bigF_82, V.Undef, F_5086, ((V)(40D)))))) {
return default;
}
G_5088 = Call(fr2_39, V.Undef, F_5086);
P2_5089 = Call(shrinkP_41, V.Undef, GetC(G_5088, "P", ref _ic5091[869]), ((V)(0.86)));
E_5090 = Call(ext2_44, V.Undef, P2_5089);
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis5098, int _argc5092, V _a5094, V _a5095, V _a5096, V _a5097, V[] _rest5093) => {
MC[] _mc5103 = _mc;
IC[] _ic5104 = _ic;
V q_5099 = default;
double rx_5100 = 0;
double ry_5101 = 0;
double th_5102 = 0;
q_5099 = Arr(((V)((((ToNum(Call(R_4966, V.Undef)) - 0.5) * 2D) * ToNum(E_5090)))), ((V)((((ToNum(Call(R_4966, V.Undef)) - 0.5) * 2D) * ToNum(E_5090)))));
if (!(Truthy(Call(inP_43, V.Undef, P2_5089, q_5099)))) {
return default;
}
rx_5100 = (0.8 + (ToNum(Call(R_4966, V.Undef)) * 2.2));
ry_5101 = (0.5 + (ToNum(Call(R_4966, V.Undef)) * 1.1));
th_5102 = (ToNum(Call(R_4966, V.Undef)) * PI_22);
Call(spot_25, V.Undef, PE_5076, InvokeC(G_5088, "at", ref _mc5103[434], GetI(q_5099, 0), GetI(q_5099, 1)), GetC(G_5088, "n", ref _ic5104[870]), ((V)((rx_5100 + 0.35))), ((V)((ry_5101 + 0.35))), ((V)(th_5102)), ((V)(9D)));
Call(spot_25, V.Undef, CH_5074, InvokeC(G_5088, "at", ref _mc5103[435], GetI(q_5099, 0), GetI(q_5099, 1)), GetC(G_5088, "n", ref _ic5104[871]), ((V)(rx_5100)), ((V)(ry_5101)), ((V)(th_5102)), ((V)(9D)));
InvokeC(CG_5075, "line", ref _mc5103[438], Arr(InvokeC(G_5088, "at", ref _mc5103[436], ((V)((ToNum(GetI(q_5099, 0)) - (rx_5100 * 0.7)))), GetI(q_5099, 1)), InvokeC(G_5088, "at", ref _mc5103[437], Add(GetI(q_5099, 0), ((V)((rx_5100 * 0.7)))), GetI(q_5099, 1))), GetC(G_5088, "n", ref _ic5104[872]), ((V)(0.15)));
return default;
}, 0, "", true));
return default;
}, 1, "", true));
bf_5079 = GetI(InvokeC(GetC(S_4997, "faces", ref _ic5004[875]), "filter", ref _mc5019[440], Fn((V _arrowThis5112, int _argc5105, V F_5111, V _a5108, V _a5109, V _a5110, V[] _rest5106) => {
IC[] _ic5113 = _ic;
return ((GtN(GetI(GetC(F_5111, "n", ref _ic5113[874]), 2), 0.9) ? V.True : V.False) is var _t5114 && !Truthy(_t5114) ? _t5114 : Call(bigF_82, V.Undef, F_5111, ((V)(100D))));
}, 1, "", true)), 0);
if (Truthy(bf_5079)) {
V G_5115 = default;
Tup c_5116 = default;
G_5115 = Call(fr2_39, V.Undef, bf_5079);
c_5116 = new Tup(((V)(11D)), ((V)(2D)));
InvokeC(ST_5077, "poly", ref _mc5019[442], Call(rep_29, V.Undef, ((V)(10D)), Fn((V _arrowThis5124, int _argc5117, V i_5123, V _a5120, V _a5121, V _a5122, V[] _rest5118) => {
MC[] _mc5127 = _mc;
double a_5125 = 0;
double r_5126 = 0;
a_5125 = (((-PI_22) / 2D) + (((ToNum(i_5123) / 10D) * 2D) * PI_22));
r_5126 = (NumTruthy((ToNum(i_5123) % 2D)) ? 1.1 : 2.6);
return InvokeC(G_5115, "at", ref _mc5127[441], Add(c_5116.Get(0), ((V)((FdLibm.Cos(a_5125) * r_5126)))), ((V)((ToNum(c_5116.Get(1)) - (FdLibm.Sin(a_5125) * r_5126)))));
return default;
}, 1, "", true)), GetC(G_5115, "n", ref _ic5004[876]));
Call(spot_25, V.Undef, SL_5078, InvokeC(G_5115, "at", ref _mc5019[443], ((V)((ToNum(c_5116.Get(0)) - 0.5))), Add(c_5116.Get(1), ((V)(0.6)))), GetC(G_5115, "n", ref _ic5004[877]), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
}
Call(on_4965, V.Undef, S_4997, Arr(PE_5076, CH_5074, CG_5075, ST_5077, SL_5078));
return default;
}
if (SEqS(GetC(S_4997, "mat", ref _ic5004[878]), "metal")) {
V RU_5128 = default;
V RL_5129 = default;
V SF_5130 = default;
RU_5128 = Call(dec_24, V.Undef, ((V)("#9a5a2e")), Lit(ref _sh[274], _ln[274], ((V)(0.55))));
RL_5129 = Call(dec_24, V.Undef, ((V)("#c9874a")), Lit(ref _sh[275], _ln[275], ((V)(0.45))));
SF_5130 = Call(dec_24, V.Undef, ((V)("#b9bec4")), Lit(ref _sh[276], _ln[276], ((V)(0.5))));
InvokeC(Call(sides_51, V.Undef, S_4997, ((V)(2D))), "forEach", ref _mc5019[448], Fn((V _arrowThis5138, int _argc5131, V F_5137, V _a5134, V _a5135, V _a5136, V[] _rest5132) => {
MC[] _mc5154 = _mc;
IC[] _ic5155 = _ic;
V G_5139 = default;
V W_5140 = default;
V H_5141 = default;
if ((!(Truthy(Call(bigF_82, V.Undef, F_5137, ((V)(3D))))) || LtN(Call(R_4966, V.Undef), 0.55))) {
return default;
}
G_5139 = Call(fr2_39, V.Undef, F_5137);
{ Tup _t5142 = CallT(WH2_84, V.Undef, G_5139).Listed();
W_5140 = _t5142.Get(0);
H_5141 = _t5142.Get(1);
}
Call(rep_29, V.Undef, ((V)(2D)), Fn((V _arrowThis5150, int _argc5143, V k_5149, V _a5146, V _a5147, V _a5148, V[] _rest5144) => {
MC[] _mc5152 = _mc;
IC[] _ic5153 = _ic;
double b_5151 = 0;
b_5151 = (((ToNum(Call(R_4966, V.Undef)) - 0.5) * ToNum(H_5141)) * 0.8);
Call(spot_25, V.Undef, (Truthy(k_5149) ? RL_5129 : RU_5128), InvokeC(G_5139, "at", ref _mc5152[444], ((V)(0D)), ((V)(b_5151))), GetC(G_5139, "n", ref _ic5153[879]), ((V)(Min((ToNum(W_5140) * 0.4), 0.5))), ((V)((0.6 + (ToNum(Call(R_4966, V.Undef)) * 1.2)))), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
if (LtN(Call(R_4966, V.Undef), 0.4)) {
InvokeC(SF_5130, "line", ref _mc5154[447], Arr(InvokeC(G_5139, "at", ref _mc5154[445], ((V)(0D)), ((V)(((-ToNum(H_5141)) * 0.3)))), InvokeC(G_5139, "at", ref _mc5154[446], ((V)(0D)), ((V)((((-ToNum(H_5141)) * 0.3) + 2.4))))), GetC(G_5139, "n", ref _ic5155[880]), ((V)(Min((ToNum(W_5140) * 0.3), 0.35))));
}
return default;
}, 1, "", true));
Call(on_4965, V.Undef, S_4997, Arr(RU_5128, RL_5129, SF_5130));
if (((LtN(GetI(L_4999, 2), 0.5) && (w_5001 < 5D)) && (h_5002 > 30D))) {
feet_4968++;
if ((feet_4968 != 3D)) {
double cx_5156 = 0;
double cz_5157 = 0;
cx_5156 = (ToNum(Add(GetI(L_4999, 0), GetI(L_4999, 1))) / 2D);
cz_5157 = (ToNum(Add(GetI(L_4999, 4), GetI(L_4999, 5))) / 2D);
Call(on_4965, V.Undef, S_4997, Arr(Call(cyl_14, V.Undef, ((V)(cx_5156)), ((V)(0D)), ((V)(cz_5157)), ((V)(((w_5001 / 2D) + 0.45))), ((V)(1.8)), ((V)("#242428")), Lit(ref _sh[277], _ln[277], ((V)(8D)), ((V)("pl"))))));
}
}
if (((GtN(GetI(L_4999, 2), 30D) && (w_5001 < 5D)) && (h_5002 > 30D))) {
double cx_5158 = 0;
double cz_5159 = 0;
V pc_5160 = default;
double sg_5161 = 0;
cx_5158 = (ToNum(Add(GetI(L_4999, 0), GetI(L_4999, 1))) / 2D);
cz_5159 = (ToNum(Add(GetI(L_4999, 4), GetI(L_4999, 5))) / 2D);
pc_5160 = GetC(P_4963, "a", ref _ic5004[881]);
sg_5161 = Sign(cx_5158);
Call(on_4965, V.Undef, S_4997, Arr(Call(ball_12, V.Undef, ((V)(cx_5158)), ((V)(43D)), ((V)((cz_5159 + 0.4))), ((V)(1.5)), pc_5160, Lit(ref _sh[278], _ln[278], ((V)(3D)), ((V)(8D)), ((V)("fab")))), Call(ball_12, V.Undef, ((V)((cx_5158 - (sg_5161 * 0.4)))), ((V)(43.6)), ((V)((cz_5159 + 1.6))), ((V)(1.1)), pc_5160, Lit(ref _sh[279], _ln[279], ((V)(1.5)), ((V)(0.6)), ((V)(3D)), ((V)(8D)), ((V)("fab")))), Call(solid_11, V.Undef, Lit(ref _sh[280], _ln[280], ((V)("y")), ((V)("el")), Arr(((V)((cx_5158 + (sg_5161 * 0.6)))), ((V)((cz_5159 + 1.4)))), ((V)(0.45)), ((V)(0.45)), ((V)(6D)), Arr(Arr(((V)(37.5)), ((V)(0D)), ((V)(1D))), Arr(((V)(42.4)), ((V)(0D)), ((V)(1D)))), Call(shade_18, V.Undef, pc_5160, ((V)(0.9))), ((V)("fab")), ((V)(1D))))));
}
return default;
}
if (SEq(GetC(S_4997, "col", ref _ic5004[882]), GetC(P_4963, "a", ref _ic5004[883]))) {
V GW_5162 = default;
V GD_5163 = default;
V ED_5164 = default;
SetC(S_4997, "col", ((V)("#c8393b")), ref _ic5004[884]);
GW_5162 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_4997, "col", ref _ic5004[885]), ((V)("#ffffff")), ((V)(0.85))), Lit(ref _sh[281], _ln[281], ((V)(0.5))));
GD_5163 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4997, "col", ref _ic5004[886]), ((V)(0.7))), Lit(ref _sh[282], _ln[282], ((V)(0.35))));
ED_5164 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_4997, "col", ref _ic5004[887]), ((V)(0.6))), Lit(ref _sh[283], _ln[283], ((V)(0.6))));
InvokeC(GetC(S_4997, "faces", ref _ic5004[888]), "forEach", ref _mc5019[449], Fn((V _arrowThis5172, int _argc5165, V F_5171, V _a5168, V _a5169, V _a5170, V[] _rest5166) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_5171, ((V)(3D)))))) {
return default;
}
Call(hatch_45, V.Undef, GW_5162, F_5171, ((V)(0D)), ((V)(3.4)), ((V)(1.5)), Lit(ref _sh[284], _ln[284], ((V)(0.97))));
Call(hatch_45, V.Undef, GW_5162, F_5171, ((V)((PI_22 / 2D))), ((V)(3.4)), ((V)(1.5)), Lit(ref _sh[285], _ln[285], ((V)(0.97))));
Call(hatch_45, V.Undef, GD_5163, F_5171, ((V)(0D)), ((V)(3.4)), ((V)(0.25)), Lit(ref _sh[286], _ln[286], ((V)(0.97)), ((V)(1.7))));
return default;
}, 1, "", true));
InvokeC(Call(caps_50, V.Undef, S_4997, ((V)(2D))), "forEach", ref _mc5019[450], Fn((V _arrowThis5180, int _argc5173, V F_5179, V _a5176, V _a5177, V _a5178, V[] _rest5174) => {
return Call(outline_47, V.Undef, ED_5164, F_5179, ((V)(0.95)), ((V)(0.4)));
}, 1, "", true));
Call(on_4965, V.Undef, S_4997, Arr(GW_5162, GD_5163, ED_5164));
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
SetC(N_21, "fold25", Fn((V _arrowThis5188, int _argc5181, V S_5187, V _a5184, V _a5185, V _a5186, V[] _rest5182) => {
MC[] _mc5191 = _mc;
IC[] _ic5202 = _ic;
V B_5189 = default;
V D_5190 = default;
B_5189 = InvokeC(N_21, "rchair", ref _mc5191[452], S_5187);
D_5190 = Object_assign(NewObj(0).V, B_5189);
SetC(D_5190, "build", Fn((V _arrowThis5199, int _argc5192, V P_5198, V _a5195, V _a5196, V _a5197, V[] _rest5193) => {
MC[] _mc5201 = _mc;
V o_5200 = default;
o_5200 = InvokeC(B_5189, "build", ref _mc5201[453], P_5198);
Call(foldTex_95, V.Undef, o_5200, P_5198);
return o_5200;
return default;
}, 1, "", true), ref _ic5202[889]);
return D_5190;
return default;
}, 1, "", true), ref _ic115[890]);
wingGlue_96 = Fn((V _arrowThis5211, int _argc5203, V o_5209, V col_5210, V _a5207, V _a5208, V[] _rest5204) => {
MC[] _mc5241 = _mc;
V B_5212 = default;
B_5212 = InvokeC(InvokeC(InvokeC(o_5209, "filter", ref _mc5241[454], Fn((V _arrowThis5237, int _argc5230, V S_5236, V _a5233, V _a5234, V _a5235, V[] _rest5231) => {
IC[] _ic5238 = _ic;
return ((S_5236 is var _t5239 && !Truthy(_t5239) ? _t5239 : GetC(S_5236, "pts", ref _ic5238[893])) is var _t5240 && !Truthy(_t5240) ? _t5240 : GetLen(GetC(S_5236, "pts", ref _ic5238[894])));
}, 1, "", true)), "map", ref _mc5241[455], Fn((V _arrowThis5229, int _argc5222, V S_5228, V _a5225, V _a5226, V _a5227, V[] _rest5223) => {
return Lit(ref _sh[287], _ln[287], S_5228, Call(bbS_38, V.Undef, S_5228));
}, 1, "", true)), "filter", ref _mc5241[456], Fn((V _arrowThis5220, int _argc5213, V b_5219, V _a5216, V _a5217, V _a5218, V[] _rest5214) => {
IC[] _ic5221 = _ic;
return (!(Truthy(GetC(GetC(b_5219, "S", ref _ic5221[891]), "par", ref _ic5221[892]))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(B_5212, "filter", ref _mc5241[458], Fn((V _arrowThis5269, int _argc5262, V b_5268, V _a5265, V _a5266, V _a5267, V[] _rest5263) => {
IC[] _ic5270 = _ic;
return (((SEq(GetC(GetC(b_5268, "S", ref _ic5270[906]), "col", ref _ic5270[907]), col_5210) && GtN(GetI(GetC(b_5268, "L", ref _ic5270[908]), 2), 50D)) && ((ToNum(GetI(GetC(b_5268, "L", ref _ic5270[909]), 1)) - ToNum(GetI(GetC(b_5268, "L", ref _ic5270[910]), 0))) < 26D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc5241[459], Fn((V _arrowThis5249, int _argc5242, V w_5248, V _a5245, V _a5246, V _a5247, V[] _rest5243) => {
MC[] _mc5260 = _mc;
IC[] _ic5261 = _ic;
V r_5250 = default;
r_5250 = InvokeC(B_5212, "find", ref _mc5260[457], Fn((V _arrowThis5258, int _argc5251, V b_5257, V _a5254, V _a5255, V _a5256, V[] _rest5252) => {
IC[] _ic5259 = _ic;
return ((((!SEq(b_5257, w_5248) && SEq(GetC(GetC(b_5257, "S", ref _ic5259[895]), "col", ref _ic5259[896]), col_5210)) && (System.Math.Abs((ToNum(GetI(GetC(b_5257, "L", ref _ic5259[897]), 3)) - ToNum(GetI(GetC(w_5248, "L", ref _ic5259[898]), 2)))) < 1.5)) && (Sign(ToNum(Add(GetI(GetC(b_5257, "L", ref _ic5259[899]), 0), GetI(GetC(b_5257, "L", ref _ic5259[900]), 1)))) == Sign(ToNum(Add(GetI(GetC(w_5248, "L", ref _ic5259[901]), 0), GetI(GetC(w_5248, "L", ref _ic5259[902]), 1)))))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(r_5250)) {
SetC(GetC(w_5248, "S", ref _ic5261[904]), "par", GetC(r_5250, "S", ref _ic5261[903]), ref _ic5261[905]);
}
return default;
}, 1, "", true));
return default;
}, 2, "", true);
wingTex_97 = Fn((V _arrowThis5280, int _argc5271, V o_5277, V P_5278, V li_5279, V _a5276, V[] _rest5272) => {
MC[] _mc5296 = _mc;
IC[] _ic5298 = _ic;
V on_5281 = default;
V R_5282 = default;
V B_5283 = default;
V legC_5284 = default;
V mc_5285 = default;
V WAL_5286 = default;
Call(thrFix_65, V.Undef, o_5277, P_5278);
on_5281 = Call(glue_27, V.Undef, o_5277);
R_5282 = Call(R0_28, V.Undef, ((V)(JsStrBuf.Begin().S("wg25").V((li_5279.IsNullish ? ((V)("m")) : li_5279)).End())));
B_5283 = Call(roles_80, V.Undef, o_5277, P_5278);
legC_5284 = GetC((InvokeC(B_5283, "find", ref _mc5296[460], Fn((V _arrowThis5294, int _argc5287, V b_5293, V _a5290, V _a5291, V _a5292, V[] _rest5288) => {
IC[] _ic5295 = _ic;
return (SEqS(GetC(b_5293, "r", ref _ic5295[911]), "leg") ? V.True : V.False);
}, 1, "", true)) is var _t5297 && Truthy(_t5297) ? _t5297 : NewObj(0).V), "S", ref _ic5298[912]);
mc_5285 = (Truthy(legC_5284) ? GetC(legC_5284, "col", ref _ic5298[913]) : V.Null);
WAL_5286 = ((V)("#6b4426"));
InvokeC(B_5283, "forEach", ref _mc5296[466], Fn((V _arrowThis5311, int _argc5299, V _a5301, V _a5302, V _a5303, V _a5304, V[] _rest5300) => {
MC[] _mc5332 = _mc;
IC[] _ic5321 = _ic;
V W1_5312 = default;
V W2_5313 = default;
V F1_5314 = default;
V F2_5315 = default;
V F3_5316 = default;
V WL_5317 = default;
V Ls_5318 = default;
V S_5306 = default;
V L_5308 = default;
V r_5310 = default;
if (_a5301.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a5301));
{ V _t5305 = Get(_a5301, "S");
S_5306 = _t5305; }
{ V _t5307 = Get(_a5301, "L");
L_5308 = _t5307; }
{ V _t5309 = Get(_a5301, "r");
r_5310 = _t5309; }
if ((SEqS(r_5310, "leg") || SEqS(r_5310, "rail"))) {
V G1_5319 = default;
V G2_5320 = default;
SetC(S_5306, "col", WAL_5286, ref _ic5321[914]);
SetC(S_5306, "mat", ((V)("wood")), ref _ic5321[915]);
SetC(S_5306, "shine", ((V)(0D)), ref _ic5321[916]);
G1_5319 = Call(dec_24, V.Undef, ((V)("#3e2614")), Lit(ref _sh[288], _ln[288], ((V)(0.5))));
G2_5320 = Call(dec_24, V.Undef, ((V)("#9a6a42")), Lit(ref _sh[289], _ln[289], ((V)(0.4))));
InvokeC(GetC(S_5306, "faces", ref _ic5321[918]), "forEach", ref _mc5332[461], Fn((V _arrowThis5329, int _argc5322, V F_5328, V _a5325, V _a5326, V _a5327, V[] _rest5323) => {
IC[] _ic5330 = _ic;
if (Truthy((Call(bigF_82, V.Undef, F_5328, ((V)((SEqS(r_5310, "rail") ? 10D : 2D)))) is var _t5331 && !Truthy(_t5331) ? _t5331 : ((System.Math.Abs(ToNum(GetI(GetC(F_5328, "n", ref _ic5330[917]), 1))) < 0.5) ? V.True : V.False)))) {
Call(grain_67, V.Undef, G1_5319, G2_5320, F_5328, R_5282, ((V)((SEqS(r_5310, "rail") ? 0.9 : 0.7))));
}
return default;
}, 1, "", true));
Call(on_5281, V.Undef, S_5306, Arr(G1_5319, G2_5320));
if (SEqS(r_5310, "leg")) {
double cx_5333 = 0;
double cz_5334 = 0;
cx_5333 = (ToNum(Add(GetI(L_5308, 0), GetI(L_5308, 1))) / 2D);
cz_5334 = (ToNum(Add(GetI(L_5308, 4), GetI(L_5308, 5))) / 2D);
Call(on_5281, V.Undef, S_5306, Arr(Call(cyl_14, V.Undef, ((V)(cx_5333)), ((V)((-0.3))), ((V)(cz_5334)), ((V)(((ToNum(GetI(L_5308, 1)) - ToNum(GetI(L_5308, 0))) * 0.36))), ((V)(2.2)), ((V)("#d9a84a")), Lit(ref _sh[290], _ln[290], ((V)(8D)), ((V)(1D)), ((V)("metal"))))));
}
return default;
}
if (!(Truthy(GetK(UPH_81, r_5310)))) {
return default;
}
W1_5312 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S_5306, "col", ref _ic5321[919]), ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[291], _ln[291], ((V)(0.28))));
W2_5313 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_5306, "col", ref _ic5321[920]), ((V)(0.78))), Lit(ref _sh[292], _ln[292], ((V)(0.3))));
F1_5314 = Call(dec_24, V.Undef, ((V)("#a04a2a")), Lit(ref _sh[293], _ln[293], ((V)(0.32))));
F2_5315 = Call(dec_24, V.Undef, ((V)("#fff3d6")), Lit(ref _sh[294], _ln[294], ((V)(0.35))));
F3_5316 = Call(dec_24, V.Undef, ((V)("#6a6a2a")), Lit(ref _sh[295], _ln[295], ((V)(0.28))));
WL_5317 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_5306, "col", ref _ic5321[921]), ((V)(0.7))), Lit(ref _sh[296], _ln[296], ((V)(0.75))));
Ls_5318 = Arr(W1_5312, W2_5313, F1_5314, F2_5315, F3_5316, WL_5317);
InvokeC(GetC(S_5306, "faces", ref _ic5321[922]), "forEach", ref _mc5332[462], Fn((V _arrowThis5342, int _argc5335, V F_5341, V _a5338, V _a5339, V _a5340, V[] _rest5336) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_5341, ((V)(6D)))))) {
return default;
}
Call(hatch_45, V.Undef, W1_5312, F_5341, ((V)((PI_22 / 4D))), ((V)(1.2)), ((V)(0.22)), Lit(ref _sh[297], _ln[297], ((V)(0.98))));
Call(hatch_45, V.Undef, W2_5313, F_5341, ((V)(((-PI_22) / 4D))), ((V)(1.2)), ((V)(0.22)), Lit(ref _sh[298], _ln[298], ((V)(0.98))));
Call(fleck_83, V.Undef, F1_5314, F2_5315, F_5341, R_5282, ((V)(0.05)), ((V)(0.22)));
Call(fleck_83, V.Undef, F3_5316, F2_5315, F_5341, R_5282, ((V)(0.03)), ((V)(0.2)));
return default;
}, 1, "", true));
if (SEqS(r_5310, "seat")) {
V CR_5343 = default;
Call(ringL_49, V.Undef, WL_5317, S_5306, ((V)(4D)), ((V)(6D)), ((V)(0.55)), ((V)(0.6)));
CR_5343 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S_5306, "col", ref _ic5321[923]), ((V)(0.82))), Lit(ref _sh[299], _ln[299], ((V)(0.22))));
InvokeC(Call(caps_50, V.Undef, S_5306, ((V)(2D))), "forEach", ref _mc5332[463], Fn((V _arrowThis5351, int _argc5344, V F_5350, V _a5347, V _a5348, V _a5349, V[] _rest5345) => {
return Call(crease_85, V.Undef, CR_5343, F_5350, R_5282, ((V)(2D)), ((V)(26D)), ((V)(26D)), ((V)(6D)));
}, 1, "", true));
PushC(Ls_5318, ref _mc5332[464], CR_5343);
}
if ((SEqS(r_5310, "back") && ((ToNum(GetLen(GetC(S_5306, "pts", ref _ic5321[924]))) % 5D) == 0D))) {
Call(ringL_49, V.Undef, WL_5317, S_5306, ((V)(3D)), ((V)(5D)), ((V)(0.55)), ((V)(0D)));
}
if ((SEqS(r_5310, "roll") && ((ToNum(GetLen(GetC(S_5306, "pts", ref _ic5321[925]))) % 4D) == 0D))) {
Call(ringL_49, V.Undef, WL_5317, S_5306, ((V)(0D)), ((V)(4D)), ((V)(0.45)), ((V)(0D)));
Call(ringL_49, V.Undef, WL_5317, S_5306, ((V)(3D)), ((V)(4D)), ((V)(0.45)), ((V)(0D)));
}
if ((SEqS(r_5310, "slab") && ((ToNum(GetI(L_5308, 1)) - ToNum(GetI(L_5308, 0))) < 30D))) {
InvokeC(GetC(S_5306, "faces", ref _ic5321[928]), "forEach", ref _mc5332[465], Fn((V _arrowThis5359, int _argc5352, V F_5358, V _a5355, V _a5356, V _a5357, V[] _rest5353) => {
IC[] _ic5360 = _ic;
if (Truthy((GetC(F_5358, "cap", ref _ic5360[926]) is var _t5361 && !Truthy(_t5361) ? _t5361 : ((System.Math.Abs(ToNum(GetI(GetC(F_5358, "n", ref _ic5360[927]), 2))) > 0.8) ? V.True : V.False)))) {
Call(outline_47, V.Undef, WL_5317, F_5358, ((V)(0.94)), ((V)(0.5)));
}
return default;
}, 1, "", true));
}
Call(on_5281, V.Undef, S_5306, Ls_5318);
return default;
}, 1, "", true));
InvokeC(o_5277, "forEach", ref _mc5296[467], Fn((V _arrowThis5369, int _argc5362, V S_5368, V _a5365, V _a5366, V _a5367, V[] _rest5363) => {
IC[] _ic5370 = _ic;
if (Truthy(((((S_5368 is var _t5371 && !Truthy(_t5371) ? _t5371 : GetC(S_5368, "par", ref _ic5370[929])) is var _t5372 && !Truthy(_t5372) ? _t5372 : (!(Truthy(GetC(S_5368, "emit", ref _ic5370[930]))) ? V.True : V.False)) is var _t5373 && !Truthy(_t5373) ? _t5373 : (SEqS(GetC(S_5368, "mat", ref _ic5370[931]), "metal") ? V.True : V.False)) is var _t5374 && !Truthy(_t5374) ? _t5374 : (SEq(GetC(S_5368, "col", ref _ic5370[932]), mc_5285) ? V.True : V.False)))) {
SetC(S_5368, "col", Call(shade_18, V.Undef, WAL_5286, ((V)(1.1))), ref _ic5370[933]);
SetC(S_5368, "mat", ((V)("wood")), ref _ic5370[934]);
SetC(S_5368, "shine", ((V)(0D)), ref _ic5370[935]);
}
return default;
}, 1, "", true));
if (li_5279.IsNullish) {
Call(armThrow_89, V.Undef, o_5277, B_5283, ((V)(1D)), ((V)("#a24a2c")), ((V)(1D)));
}
Call(wingGlue_96, V.Undef, o_5277, GetC(P_5278, "a", ref _ic5298[936]));
return default;
}, 3, "", true);
SetC(N_21, "wing25", Fn((V _arrowThis5382, int _argc5375, V S_5381, V _a5378, V _a5379, V _a5380, V[] _rest5376) => {
return Call(rsWrap_90, V.Undef, S_5381, wingTex_97);
}, 1, "", true), ref _ic115[937]);
{
V rs0_5383 = default;
rs0_5383 = GetC(N_21, "rsofa", ref _ic115[938]);
SetC(N_21, "rsofa", Fn((V _arrowThis5391, int _argc5384, V S_5390, V _a5387, V _a5388, V _a5389, V[] _rest5385) => {
IC[] _ic5393 = _ic;
V D_5392 = default;
D_5392 = Call(rs0_5383, V.Undef, S_5390);
if (Truthy((GetC(D_5392, "layers", ref _ic5393[939]) is var _t5394 && !Truthy(_t5394) ? _t5394 : (SEqN(GetLen(GetC(D_5392, "layers", ref _ic5393[940])), 1D) ? V.True : V.False)))) {
SetC(D_5392, "layers", Call(splitL_54, V.Undef, D_5392), ref _ic5393[941]);
}
return D_5392;
return default;
}, 1, "", true), ref _ic115[942]);
}
cylPt_98 = FnTup((V _arrowThis5407, int _argc5395, V cx_5401, V cz_5402, V r_5403, V a_5404, V[] _rest5396) => {
V y_5405 = default;
V k_5406 = default;
y_5405 = (_argc5395 > 4 ? _rest5396[0] : V.Undef);
k_5406 = (_argc5395 > 5 ? _rest5396[1] : V.Undef);
return new Tup(Arr(Add(cx_5401, ((V)((FdLibm.Cos(ToNum(a_5404)) * ToNum(Add(r_5403, (k_5406 is var _t5408 && Truthy(_t5408) ? _t5408 : ((V)(0.06))))))))), y_5405, Add(cz_5402, ((V)((FdLibm.Sin(ToNum(a_5404)) * ToNum(Add(r_5403, (k_5406 is var _t5409 && Truthy(_t5409) ? _t5409 : ((V)(0.06)))))))))), Arr(((V)(FdLibm.Cos(ToNum(a_5404)))), ((V)(0D)), ((V)(FdLibm.Sin(ToNum(a_5404))))));
}, 6, "", true);
ringD_99 = Fn((V _arrowThis5425, int _argc5410, V D_5416, V cx_5417, V cz_5418, V r_5419, V[] _rest5411) => {
MC[] _mc5446 = _mc;
V A_5426 = default;
V B2_5427 = default;
V pts_5428 = default;
V nn_5429 = default;
V y_5420 = default;
V w_5421 = default;
V m_5422 = default;
V a0_5423 = default;
V a1_5424 = default;
y_5420 = (_argc5410 > 4 ? _rest5411[0] : V.Undef);
w_5421 = (_argc5410 > 5 ? _rest5411[1] : V.Undef);
m_5422 = (_argc5410 > 6 ? _rest5411[2] : V.Undef);
a0_5423 = (_argc5410 > 7 ? _rest5411[3] : V.Undef);
a1_5424 = (_argc5410 > 8 ? _rest5411[4] : V.Undef);
m_5422 = (m_5422 is var _t5430 && Truthy(_t5430) ? _t5430 : ((V)(28D)));
A_5426 = (a0_5423.IsNullish ? ((V)(0D)) : a0_5423);
B2_5427 = (a1_5424.IsNullish ? ((V)((2D * PI_22))) : a1_5424);
pts_5428 = Arr();
nn_5429 = Arr();
Call(rep_29, V.Undef, Add(m_5422, ((V)(1D))), Fn((V _arrowThis5438, int _argc5431, V i_5437, V _a5434, V _a5435, V _a5436, V[] _rest5432) => {
MC[] _mc5445 = _mc;
V p_5439 = default;
V n_5440 = default;
{ V _t5441 = Call(cylPt_98, V.Undef, cx_5417, cz_5418, r_5419, Add(A_5426, ((V)((((ToNum(B2_5427) - ToNum(A_5426)) * ToNum(i_5437)) / ToNum(m_5422))))), y_5420);
{ V _t5442 = ListOf(_t5441);
{ V _t5443 = GetIdx(_t5442, 0D);
p_5439 = _t5443; }
{ V _t5444 = GetIdx(_t5442, 1D);
n_5440 = _t5444; }
} }
PushC(pts_5428, ref _mc5445[468], p_5439);
PushC(nn_5429, ref _mc5445[469], n_5440);
return default;
}, 1, "", true));
InvokeC(D_5416, "line", ref _mc5446[470], pts_5428, nn_5429, w_5421);
return default;
}, 9, "", true);
SetC(N_21, "box25", Fn((V _arrowThis5454, int _argc5447, V S_5453, V _a5450, V _a5451, V _a5452, V[] _rest5448) => {
return Lit(ref _sh[324], _ln[324], ((V)(60D)), ((V)(46D)), Fn((V _arrowThis5462, int _argc5455, V P_5461, V _a5458, V _a5459, V _a5460, V[] _rest5456) => {
MC[] _mc5505 = _mc;
IC[] _ic5602 = _ic;
V CB_5463 = default;
V o_5464 = default;
V on_5465 = default;
V R_5466 = default;
double W_5467 = 0;
double H_5468 = 0;
double Dz_5469 = 0;
double E_5470 = 0;
V BX_5471 = default;
V BF_5472 = default;
V BN_5473 = default;
V fp_5474 = default;
V fl_5475 = default;
V FLU_5476 = default;
V FLL_5477 = default;
V SEAM_5478 = default;
V FOLD_5479 = default;
V TP_5480 = default;
V TL_5481 = default;
V TD_5482 = default;
V tape_5483 = default;
V DN_5484 = default;
V DC_5485 = default;
V INK_5486 = default;
V LB_5487 = default;
V BC_5488 = default;
V LT_5489 = default;
V LR_5490 = default;
double bx_5491 = 0;
V HO_5492 = default;
V HR_5493 = default;
V FR_5494 = default;
V MK_5495 = default;
V WS_5496 = default;
V CF_5497 = default;
V FC_5498 = default;
V BL_5499 = default;
V FW_5500 = default;
V FD_5501 = default;
V RM_5502 = default;
V RB_5503 = default;
V RG_5504 = default;
CB_5463 = ((V)("#c49a62"));
o_5464 = Arr();
on_5465 = Call(glue_27, V.Undef, o_5464);
R_5466 = Call(R0_28, V.Undef, ((V)("bx25")));
W_5467 = 28D;
H_5468 = 28D;
Dz_5469 = 21D;
E_5470 = 0.07;
BX_5471 = Call(box_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)(H_5468)), ((V)(42D)), CB_5463, Lit(ref _sh[300], _ln[300], ((V)(1D))));
PushC(o_5464, ref _mc5505[471], BX_5471);
BF_5472 = Lit(ref _sh[301], _ln[301], FnTup((V _arrowThis5514, int _argc5506, V u_5512, V v_5513, V _a5510, V _a5511, V[] _rest5507) => {
return new Tup(u_5512, v_5513, ((V)((Dz_5469 + E_5470))));
}, 2, "f", true), FnTup((V _arrowThis5523, int _argc5515, V u_5521, V v_5522, V _a5519, V _a5520, V[] _rest5516) => {
return new Tup(((V)((-ToNum(u_5521)))), v_5522, ((V)(((-Dz_5469) - E_5470))));
}, 2, "b", true), FnTup((V _arrowThis5532, int _argc5524, V u_5530, V v_5531, V _a5528, V _a5529, V[] _rest5525) => {
return new Tup(((V)((W_5467 + E_5470))), v_5531, ((V)((-ToNum(u_5530)))));
}, 2, "r", true), FnTup((V _arrowThis5541, int _argc5533, V u_5539, V v_5540, V _a5537, V _a5538, V[] _rest5534) => {
return new Tup(((V)(((-W_5467) - E_5470))), v_5540, u_5539);
}, 2, "l", true), FnTup((V _arrowThis5550, int _argc5542, V u_5548, V w_5549, V _a5546, V _a5547, V[] _rest5543) => {
return new Tup(u_5548, ((V)((H_5468 + E_5470))), w_5549);
}, 2, "t", true));
BN_5473 = Lit(ref _sh[302], _ln[302], Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
fp_5474 = Fn((V _arrowThis5560, int _argc5551, V D_5557, V s_5558, V Q_5559, V _a5556, V[] _rest5552) => {
MC[] _mc5569 = _mc;
return InvokeC(D_5557, "poly", ref _mc5569[473], InvokeC(Q_5559, "map", ref _mc5569[472], Fn((V _arrowThis5568, int _argc5561, V q_5567, V _a5564, V _a5565, V _a5566, V[] _rest5562) => {
return InvokeK(BF_5472, s_5558, GetI(q_5567, 0), GetI(q_5567, 1));
}, 1, "", true)), GetK(BN_5473, s_5558));
}, 3, "", true);
fl_5475 = Fn((V _arrowThis5581, int _argc5570, V D_5576, V s_5577, V Q_5578, V w_5579, V[] _rest5571) => {
MC[] _mc5590 = _mc;
V tp_5580 = default;
tp_5580 = (_argc5570 > 4 ? _rest5571[0] : V.Undef);
return InvokeC(D_5576, "line", ref _mc5590[475], InvokeC(Q_5578, "map", ref _mc5590[474], Fn((V _arrowThis5589, int _argc5582, V q_5588, V _a5585, V _a5586, V _a5587, V[] _rest5583) => {
return InvokeK(BF_5472, s_5577, GetI(q_5588, 0), GetI(q_5588, 1));
}, 1, "", true)), GetK(BN_5473, s_5577), w_5579, tp_5580);
}, 5, "", true);
FLU_5476 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, CB_5463, ((V)(0.86))), Lit(ref _sh[303], _ln[303], ((V)(0.35))));
FLL_5477 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, CB_5463, ((V)("#ffffff")), ((V)(0.25))), Lit(ref _sh[304], _ln[304], ((V)(0.25))));
InvokeC(GetC(BX_5471, "faces", ref _ic5602[945]), "forEach", ref _mc5505[476], Fn((V _arrowThis5598, int _argc5591, V F_5597, V _a5594, V _a5595, V _a5596, V[] _rest5592) => {
IC[] _ic5599 = _ic;
if (Truthy(((GetC(F_5597, "cap", ref _ic5599[943]) is var _t5600 && Truthy(_t5600) ? _t5600 : ((System.Math.Abs(ToNum(GetI(GetC(F_5597, "n", ref _ic5599[944]), 1))) > 0.5) ? V.True : V.False)) is var _t5601 && Truthy(_t5601) ? _t5601 : (!(Truthy(Call(bigF_82, V.Undef, F_5597, ((V)(60D))))) ? V.True : V.False)))) {
return default;
}
Call(hatch_45, V.Undef, Arr(FLU_5476, FLL_5477), F_5597, ((V)((PI_22 / 2D))), ((V)(1.1)), ((V)(0.18)), Lit(ref _sh[305], _ln[305], ((V)(0.99))));
return default;
}, 1, "", true));
SEAM_5478 = Call(dec_24, V.Undef, ((V)("#6b4a26")), Lit(ref _sh[306], _ln[306], ((V)(0.75))));
FOLD_5479 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, CB_5463, ((V)(0.8))), Lit(ref _sh[307], _ln[307], ((V)(0.6))));
Call(fl_5475, V.Undef, SEAM_5478, ((V)("t")), Arr(Arr(((V)((-27D))), ((V)(0D))), Arr(((V)(27D)), ((V)(0D)))), ((V)(0.5)));
InvokeC(Arr(Arr(((V)("f")), ((V)(20D))), Arr(((V)("b")), ((V)(20D))), Arr(((V)("r")), ((V)(15D))), Arr(((V)("l")), ((V)(15D)))), "forEach", ref _mc5505[477], Fn((V _arrowThis5614, int _argc5603, V _a5605, V _a5606, V _a5607, V _a5608, V[] _rest5604) => {
V s_5611 = default;
V a_5613 = default;
{ V _t5609 = ListOf(_a5605);
{ V _t5610 = GetIdx(_t5609, 0D);
s_5611 = _t5610; }
{ V _t5612 = GetIdx(_t5609, 1D);
a_5613 = _t5612; }
}
return Call(fl_5475, V.Undef, FOLD_5479, s_5611, Arr(Arr(((V)(((-ToNum(a_5613)) - 6D))), ((V)(26.6))), Arr(Add(a_5613, ((V)(6D))), ((V)(26.6)))), ((V)(0.3)));
}, 1, "", true));
TP_5480 = Call(dec_24, V.Undef, ((V)("#aeb4ba")));
TL_5481 = Call(dec_24, V.Undef, ((V)("#e6ebee")), Lit(ref _sh[308], _ln[308], ((V)(0.6))));
TD_5482 = Call(dec_24, V.Undef, ((V)("#6f767c")), Lit(ref _sh[309], _ln[309], ((V)(0.55))));
tape_5483 = Fn((V _arrowThis5624, int _argc5615, V s_5621, V Q_5622, V cr_5623, V _a5620, V[] _rest5616) => {
V a_5625 = default;
V b_5626 = default;
V c_5627 = default;
V d_5628 = default;
Call(fp_5474, V.Undef, TP_5480, s_5621, Q_5622);
{ V _t5629 = Q_5622;
{ V _t5630 = ListOf(_t5629);
{ V _t5631 = GetIdx(_t5630, 0D);
a_5625 = _t5631; }
{ V _t5632 = GetIdx(_t5630, 1D);
b_5626 = _t5632; }
{ V _t5633 = GetIdx(_t5630, 2D);
c_5627 = _t5633; }
{ V _t5634 = GetIdx(_t5630, 3D);
d_5628 = _t5634; }
} }
Call(rep_29, V.Undef, cr_5623, Fn((V _arrowThis5642, int _argc5635, V i_5641, V _a5638, V _a5639, V _a5640, V[] _rest5636) => {
double t_5643 = 0;
V p0_5644 = default;
V p1_5645 = default;
t_5643 = (ToNum(Add(i_5641, ((V)(0.5)))) / ToNum(cr_5623));
p0_5644 = Arr(Add(GetI(a_5625, 0), ((V)(((ToNum(GetI(b_5626, 0)) - ToNum(GetI(a_5625, 0))) * t_5643)))), Add(GetI(a_5625, 1), ((V)(((ToNum(GetI(b_5626, 1)) - ToNum(GetI(a_5625, 1))) * t_5643)))));
p1_5645 = Arr(Add(GetI(d_5628, 0), ((V)(((ToNum(GetI(c_5627, 0)) - ToNum(GetI(d_5628, 0))) * t_5643)))), Add(GetI(d_5628, 1), ((V)(((ToNum(GetI(c_5627, 1)) - ToNum(GetI(d_5628, 1))) * t_5643)))));
Call(fl_5475, V.Undef, (NumTruthy((ToNum(i_5641) % 2D)) ? TL_5481 : TD_5482), s_5621, Arr(p0_5644, Arr(((V)(((ToNum(Add(GetI(p0_5644, 0), GetI(p1_5645, 0))) / 2D) + ((ToNum(Call(R_5466, V.Undef)) - 0.5) * 0.8)))), ((V)((ToNum(Add(GetI(p0_5644, 1), GetI(p1_5645, 1))) / 2D)))), p1_5645), ((V)(0.14)));
return default;
}, 1, "", true));
Call(fl_5475, V.Undef, TL_5481, s_5621, Arr(d_5628, c_5627), ((V)(0.22)));
return default;
}, 3, "", true);
Call(tape_5483, V.Undef, ((V)("t")), Arr(Arr(((V)((-28D))), ((V)((-2.7)))), Arr(((V)(28D)), ((V)((-2.7)))), Arr(((V)(28D)), ((V)(2.7))), Arr(((V)((-28D))), ((V)(2.7)))), ((V)(46D)));
Call(tape_5483, V.Undef, ((V)("r")), InvokeC(InvokeC(Arr(Arr(((V)((-2.7))), ((V)(28D))), Arr(((V)(2.7)), ((V)(28D))), Arr(((V)(2.7)), ((V)(19.5))), Arr(((V)(1.3)), ((V)(20.6))), Arr(((V)(0D)), ((V)(19D))), Arr(((V)((-1.4))), ((V)(20.4))), Arr(((V)((-2.7))), ((V)(19.2)))), "slice", ref _mc5505[478], ((V)(0D)), ((V)(4D))), "concat", ref _mc5505[479], Arr()), ((V)(6D)));
Call(fp_5474, V.Undef, TP_5480, ((V)("r")), Arr(Arr(((V)(2.7)), ((V)(19.5))), Arr(((V)(1.3)), ((V)(20.6))), Arr(((V)(0D)), ((V)(19D))), Arr(((V)((-1.4))), ((V)(20.4))), Arr(((V)((-2.7))), ((V)(19.2))), Arr(((V)((-2.7))), ((V)(21D))), Arr(((V)(2.7)), ((V)(21D)))));
Call(tape_5483, V.Undef, ((V)("l")), Arr(Arr(((V)((-2.7))), ((V)(28D))), Arr(((V)(2.7)), ((V)(28D))), Arr(((V)(2.7)), ((V)(20D))), Arr(((V)((-2.7))), ((V)(20D)))), ((V)(6D)));
Call(fp_5474, V.Undef, TP_5480, ((V)("l")), Arr(Arr(((V)(2.7)), ((V)(20D))), Arr(((V)(1.6)), ((V)(18.8))), Arr(((V)(0.2)), ((V)(20.2))), Arr(((V)((-1.2))), ((V)(18.7))), Arr(((V)((-2.7))), ((V)(19.6))), Arr(((V)((-2.7))), ((V)(21D))), Arr(((V)(2.7)), ((V)(21D)))));
DN_5484 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, CB_5463, ((V)(0.72))), Lit(ref _sh[310], _ln[310], ((V)(0.45))));
DC_5485 = Call(dec_24, V.Undef, ((V)("#6b4a26")), Lit(ref _sh[311], _ln[311], ((V)(0.5))));
Call(fp_5474, V.Undef, DN_5484, ((V)("f")), Arr(Arr(((V)(20D)), ((V)(28D))), Arr(((V)(28D)), ((V)(28D))), Arr(((V)(28D)), ((V)(19D))), Arr(((V)(24D)), ((V)(22.5)))));
Call(fl_5475, V.Undef, DC_5485, ((V)("f")), Arr(Arr(((V)(20.5)), ((V)(27.6))), Arr(((V)(24.2)), ((V)(22.8))), Arr(((V)(27.6)), ((V)(19.6)))), ((V)(0.3)));
Call(fl_5475, V.Undef, DC_5485, ((V)("f")), Arr(Arr(((V)(23D)), ((V)(27.6))), Arr(((V)(25.2)), ((V)(24.6))), Arr(((V)(27.6)), ((V)(23.6)))), ((V)(0.22)));
Call(fp_5474, V.Undef, DN_5484, ((V)("t")), Arr(Arr(((V)(20D)), ((V)(21D))), Arr(((V)(28D)), ((V)(21D))), Arr(((V)(28D)), ((V)(15D))), Arr(((V)(23.5)), ((V)(18D)))));
Call(fl_5475, V.Undef, DC_5485, ((V)("t")), Arr(Arr(((V)(21D)), ((V)(20.6))), Arr(((V)(27.6)), ((V)(15.6)))), ((V)(0.25)));
Call(tape_5483, V.Undef, ((V)("f")), Arr(Arr(((V)(15.5)), ((V)(25.6))), Arr(((V)(17.4)), ((V)(27.8))), Arr(((V)(27.8)), ((V)(18.4))), Arr(((V)(25.9)), ((V)(16.2)))), ((V)(14D)));
Call(tape_5483, V.Undef, ((V)("f")), Arr(Arr(((V)(17D)), ((V)(17.4))), Arr(((V)(27.6)), ((V)(26.8))), Arr(((V)(26.2)), ((V)(28D))), Arr(((V)(15.6)), ((V)(18.8)))), ((V)(14D)));
INK_5486 = Call(dec_24, V.Undef, ((V)("#3a2a1c")), Lit(ref _sh[312], _ln[312], ((V)(0.85))));
InvokeC(Arr(((V)((-17D))), ((V)((-9D)))), "forEach", ref _mc5505[480], Fn((V _arrowThis5653, int _argc5646, V x_5652, V _a5649, V _a5650, V _a5651, V[] _rest5647) => {
Call(fl_5475, V.Undef, INK_5486, ((V)("f")), Arr(Arr(x_5652, ((V)(14D))), Arr(x_5652, ((V)(21.5)))), ((V)(0.75)));
Call(fp_5474, V.Undef, INK_5486, ((V)("f")), Arr(Arr(((V)((ToNum(x_5652) - 2D))), ((V)(21D))), Arr(Add(x_5652, ((V)(2D))), ((V)(21D))), Arr(x_5652, ((V)(24D)))));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(8D)), Fn((V _arrowThis5661, int _argc5654, V i_5660, V _a5657, V _a5658, V _a5659, V[] _rest5655) => {
return Call(fl_5475, V.Undef, INK_5486, ((V)("f")), Arr(Arr(((V)(((-20D) + (ToNum(i_5660) * 1.6)))), ((V)(11.6))), Arr(((V)(((-19.1) + (ToNum(i_5660) * 1.6)))), ((V)(11.6)))), ((V)(0.55)));
}, 1, "", true));
LB_5487 = Call(dec_24, V.Undef, ((V)("#f6f2e6")));
BC_5488 = Call(dec_24, V.Undef, ((V)("#1f1f22")));
LT_5489 = Call(dec_24, V.Undef, ((V)("#8a8a8e")), Lit(ref _sh[313], _ln[313], ((V)(0.8))));
LR_5490 = Call(dec_24, V.Undef, ((V)("#d9483b")));
Call(fp_5474, V.Undef, LB_5487, ((V)("f")), Arr(Arr(((V)((-6D))), ((V)(4D))), Arr(((V)(10D)), ((V)(4D))), Arr(((V)(10D)), ((V)(15D))), Arr(((V)((-6D))), ((V)(15D)))));
Call(fp_5474, V.Undef, LR_5490, ((V)("f")), Arr(Arr(((V)((-6D))), ((V)(13.6))), Arr(((V)(10D)), ((V)(13.6))), Arr(((V)(10D)), ((V)(15D))), Arr(((V)((-6D))), ((V)(15D)))));
bx_5491 = (-5D);
while ((bx_5491 < 3D)) {
double w_5662 = 0;
w_5662 = (0.15 + (ToNum(Call(R_5466, V.Undef)) * 0.45));
Call(fp_5474, V.Undef, BC_5488, ((V)("f")), Arr(Arr(((V)(bx_5491)), ((V)(5D))), Arr(((V)((bx_5491 + w_5662))), ((V)(5D))), Arr(((V)((bx_5491 + w_5662))), ((V)(9D))), Arr(((V)(bx_5491)), ((V)(9D)))));
bx_5491 = (bx_5491 + ((w_5662 + 0.2) + (ToNum(Call(R_5466, V.Undef)) * 0.35)));
}
Call(rep_29, V.Undef, ((V)(3D)), Fn((V _arrowThis5670, int _argc5663, V i_5669, V _a5666, V _a5667, V _a5668, V[] _rest5664) => {
return Call(fl_5475, V.Undef, LT_5489, ((V)("f")), Arr(Arr(((V)((-5D))), ((V)((11.8 - (ToNum(i_5669) * 1.1))))), Arr(((V)((8.5 - (ToNum(i_5669) * 1.6)))), ((V)((11.8 - (ToNum(i_5669) * 1.1)))))), ((V)(0.4)));
}, 1, "", true));
Call(fp_5474, V.Undef, BC_5488, ((V)("f")), Arr(Arr(((V)(4.4)), ((V)(5D))), Arr(((V)(9D)), ((V)(5D))), Arr(((V)(9D)), ((V)(9.6))), Arr(((V)(4.4)), ((V)(9.6)))));
Call(fp_5474, V.Undef, LB_5487, ((V)("f")), Arr(Arr(((V)(5.4)), ((V)(6D))), Arr(((V)(8D)), ((V)(6D))), Arr(((V)(8D)), ((V)(8.6))), Arr(((V)(5.4)), ((V)(8.6)))));
HO_5492 = Call(dec_24, V.Undef, ((V)("#2a1a0e")));
HR_5493 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, CB_5463, ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[314], _ln[314], ((V)(0.7))));
InvokeC(Arr(((V)("r")), ((V)("l"))), "forEach", ref _mc5505[483], Fn((V _arrowThis5678, int _argc5671, V s_5677, V _a5674, V _a5675, V _a5676, V[] _rest5672) => {
MC[] _mc5691 = _mc;
V Q_5679 = default;
Q_5679 = Call(rep_29, V.Undef, ((V)(14D)), FnTup((V _arrowThis5687, int _argc5680, V i_5686, V _a5683, V _a5684, V _a5685, V[] _rest5681) => {
double a_5688 = 0;
double c_5689 = 0;
double sn_5690 = 0;
a_5688 = (((ToNum(i_5686) / 14D) * 2D) * PI_22);
c_5689 = FdLibm.Cos(a_5688);
sn_5690 = FdLibm.Sin(a_5688);
return new Tup(((V)(((c_5689 * 4.6) + (Sign(c_5689) * 1.4)))), ((V)((20.5 + (sn_5690 * 1.6)))));
return default;
}, 1, "", true));
Call(fp_5474, V.Undef, HO_5492, s_5677, Q_5679);
Call(fl_5475, V.Undef, HR_5493, s_5677, InvokeC(InvokeC(Q_5679, "slice", ref _mc5691[481], ((V)(7D))), "concat", ref _mc5691[482], Arr(GetI(Q_5679, 0))), ((V)(0.3)));
return default;
}, 1, "", true));
FR_5494 = Call(dec_24, V.Undef, ((V)("#c8393b")), Lit(ref _sh[315], _ln[315], ((V)(0.85))));
Call(fl_5475, V.Undef, FR_5494, ((V)("r")), Arr(Arr(((V)((-11D))), ((V)(6D))), Arr(((V)(9D)), ((V)(6D))), Arr(((V)(9D)), ((V)(14D))), Arr(((V)((-11D))), ((V)(14D))), Arr(((V)((-11D))), ((V)(6D)))), ((V)(0.55)));
Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis5699, int _argc5692, V i_5698, V _a5695, V _a5696, V _a5697, V[] _rest5693) => {
double x_5700 = 0;
x_5700 = ((-9.4) + (ToNum(i_5698) * 2.6));
Call(fl_5475, V.Undef, FR_5494, ((V)("r")), Arr(Arr(((V)(x_5700)), ((V)(8.2))), Arr(((V)(x_5700)), ((V)(11.8)))), ((V)(0.7)));
Call(fl_5475, V.Undef, FR_5494, ((V)("r")), Arr(Arr(((V)(x_5700)), ((V)(11.8))), Arr(((V)((x_5700 + 1.3))), ((V)(11.8)))), ((V)(0.6)));
if (NumTruthy((ToNum(i_5698) % 2D))) {
Call(fl_5475, V.Undef, FR_5494, ((V)("r")), Arr(Arr(((V)(x_5700)), ((V)(10D))), Arr(((V)((x_5700 + 1D))), ((V)(10D)))), ((V)(0.5)));
}
return default;
}, 1, "", true));
Call(fl_5475, V.Undef, FR_5494, ((V)("r")), Arr(Arr(((V)(11.5)), ((V)(14D))), Arr(((V)(14.5)), ((V)(14D))), Arr(((V)(13.6)), ((V)(10.5))), Arr(((V)(12.4)), ((V)(10.5))), Arr(((V)(11.5)), ((V)(14D)))), ((V)(0.4)));
Call(fl_5475, V.Undef, FR_5494, ((V)("r")), Arr(Arr(((V)(13D)), ((V)(10.5))), Arr(((V)(13D)), ((V)(7.4)))), ((V)(0.4)));
Call(fl_5475, V.Undef, FR_5494, ((V)("r")), Arr(Arr(((V)(11.8)), ((V)(7.2))), Arr(((V)(14.2)), ((V)(7.2)))), ((V)(0.4)));
MK_5495 = Call(dec_24, V.Undef, ((V)("#1a1a1e")), Lit(ref _sh[316], _ln[316], ((V)(0.85))));
Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis5708, int _argc5701, V i_5707, V _a5704, V _a5705, V _a5706, V[] _rest5702) => {
double x_5709 = 0;
x_5709 = ((-14D) + (ToNum(i_5707) * 3.1));
Call(fl_5475, V.Undef, MK_5495, ((V)("b")), Arr(Arr(((V)(x_5709)), ((V)((15D + ((ToNum(i_5707) % 2D) * 0.6))))), Arr(((V)((x_5709 + 1.2))), ((V)((18.5 + ((ToNum(i_5707) % 3D) * 0.3))))), Arr(((V)((x_5709 + 2.2))), ((V)(15.4)))), ((V)(0.55)), ((V)(1D)));
return default;
}, 1, "", true));
Call(fl_5475, V.Undef, MK_5495, ((V)("b")), Arr(Arr(((V)((-15D))), ((V)(13.2))), Arr(((V)(14D)), ((V)(13.6)))), ((V)(0.4)), ((V)(1D)));
WS_5496 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, CB_5463, ((V)(0.7))), Lit(ref _sh[317], _ln[317], ((V)(0.4))));
InvokeC(Arr(((V)("f")), ((V)("r")), ((V)("b"))), "forEach", ref _mc5505[485], Fn((V _arrowThis5717, int _argc5710, V s_5716, V _a5713, V _a5714, V _a5715, V[] _rest5711) => {
MC[] _mc5727 = _mc;
double a_5718 = 0;
a_5718 = ((SEqS(s_5716, "f") || SEqS(s_5716, "b")) ? 28D : 21D);
Call(fp_5474, V.Undef, WS_5496, s_5716, InvokeC(Arr(Arr(((V)((-a_5718))), ((V)(0.2)))), "concat", ref _mc5727[484], Call(rep_29, V.Undef, ((V)(13D)), FnTup((V _arrowThis5726, int _argc5719, V i_5725, V _a5722, V _a5723, V _a5724, V[] _rest5720) => {
return new Tup(((V)(((-a_5718) + (((ToNum(i_5725) * 2D) * a_5718) / 12D)))), ((V)((2.4 + (FdLibm.Sin((ToNum(i_5725) * 1.7)) * 0.9)))));
}, 1, "", true)), Arr(Arr(((V)(a_5718)), ((V)(0.2))))));
return default;
}, 1, "", true));
CF_5497 = Call(dec_24, V.Undef, ((V)("#6b3f22")), Lit(ref _sh[318], _ln[318], ((V)(0.5))));
Call(fl_5475, V.Undef, CF_5497, ((V)("t")), Call(rep_29, V.Undef, ((V)(23D)), FnTup((V _arrowThis5735, int _argc5728, V i_5734, V _a5731, V _a5732, V _a5733, V[] _rest5729) => {
double a_5736 = 0;
a_5736 = ((((ToNum(i_5734) / 22D) * 2D) * PI_22) * 0.9);
return new Tup(((V)((15D + (FdLibm.Cos(a_5736) * 3.3)))), ((V)(((-12D) + (FdLibm.Sin(a_5736) * 3.3)))));
return default;
}, 1, "", true)), ((V)(0.5)));
Call(on_5465, V.Undef, BX_5471, Arr(FLU_5476, FLL_5477, WS_5496, FOLD_5479, SEAM_5478, DN_5484, DC_5485, TP_5480, TD_5482, TL_5481, INK_5486, LB_5487, LR_5490, BC_5488, LT_5489, HO_5492, HR_5493, FR_5494, MK_5495, CF_5497));
FC_5498 = ((V)("#7fa8cf"));
BL_5499 = Call(box_13, V.Undef, ((V)((-8D))), ((V)(H_5468)), ((V)(5D)), ((V)(30D)), ((V)(3.2)), ((V)(24D)), FC_5498, Lit(ref _sh[319], _ln[319], ((V)(1.4)), ((V)(1.2)), ((V)(1D)), ((V)("fab"))));
FW_5500 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[320], _ln[320], ((V)(0.75))));
FD_5501 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, FC_5498, ((V)(0.78))), Lit(ref _sh[321], _ln[321], ((V)(0.6))));
Call(on_5465, V.Undef, BX_5471, Arr(BL_5499));
InvokeC(Call(caps_50, V.Undef, BL_5499, ((V)(2D))), "forEach", ref _mc5505[489], Fn((V _arrowThis5744, int _argc5737, V F_5743, V _a5740, V _a5741, V _a5742, V[] _rest5738) => {
MC[] _mc5746 = _mc;
IC[] _ic5747 = _ic;
V G_5745 = default;
Call(dots_48, V.Undef, FW_5500, F_5743, ((V)(4.2)), ((V)(0.55)), Lit(ref _sh[322], _ln[322], ((V)(0.86)), ((V)(1D)), ((V)(5D))));
G_5745 = Call(fr2_39, V.Undef, F_5743);
InvokeC(FD_5501, "line", ref _mc5746[488], Arr(InvokeC(G_5745, "at", ref _mc5746[486], ((V)((-14D))), ((V)(2D))), InvokeC(G_5745, "at", ref _mc5746[487], ((V)(14D)), ((V)(2.5)))), GetC(G_5745, "n", ref _ic5747[946]), ((V)(0.35)));
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, BL_5499, ((V)(1D))), "forEach", ref _mc5505[490], Fn((V _arrowThis5755, int _argc5748, V F_5754, V _a5751, V _a5752, V _a5753, V[] _rest5749) => {
IC[] _ic5756 = _ic;
if (GtN(GetI(GetC(F_5754, "n", ref _ic5756[947]), 2), 0.7)) {
Call(wavy_46, V.Undef, FD_5501, F_5754, FnTup((V _arrowThis5765, int _argc5757, V t_5763, V G_5764, V _a5761, V _a5762, V[] _rest5758) => {
V Wd_5766 = default;
{ Tup _t5767 = CallT(WH2_84, V.Undef, G_5764).Listed();
Wd_5766 = _t5767.Get(0);
}
return new Tup(((V)((((-ToNum(Wd_5766)) / 2D) + (ToNum(Wd_5766) * ToNum(t_5763))))), ((V)((FdLibm.Sin((ToNum(t_5763) * 20D)) * 0.4))));
return default;
}, 2, "", true), ((V)(24D)), ((V)(0.3)));
}
return default;
}, 1, "", true));
RM_5502 = Call(box_13, V.Undef, ((V)((-4D))), ((V)((H_5468 + 3.2))), ((V)(0D)), ((V)(4.4)), ((V)(1.5)), ((V)(12D)), ((V)("#2a2b30")), Lit(ref _sh[323], _ln[323], ((V)(1D)), ((V)(0.45)), ((V)("pl"))));
RB_5503 = Call(dec_24, V.Undef, ((V)("#d9483b")));
RG_5504 = Call(dec_24, V.Undef, ((V)("#9aa1a6")));
Call(on_5465, V.Undef, BL_5499, Arr(FW_5500, FD_5501, RM_5502));
{
double c_5768 = 0;
double s_5769 = 0;
V Pt_5770 = default;
c_5768 = FdLibm.Cos(0.45);
s_5769 = FdLibm.Sin(0.45);
Pt_5770 = FnTup((V _arrowThis5779, int _argc5771, V a_5777, V b_5778, V _a5775, V _a5776, V[] _rest5772) => {
return new Tup(((V)((((-4D) + (ToNum(a_5777) * c_5768)) + (ToNum(b_5778) * s_5769)))), ((V)((H_5468 + 4.78))), ((V)((((-ToNum(a_5777)) * s_5769) + (ToNum(b_5778) * c_5768)))));
}, 2, "", true);
Call(spot_25, V.Undef, RB_5503, Call(Pt_5770, V.Undef, ((V)(0D)), ((V)((-4D)))), Y3_37, ((V)(0.7)), ((V)(0.7)), ((V)(0D)), ((V)(8D)));
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis5787, int _argc5780, V i_5786, V _a5783, V _a5784, V _a5785, V[] _rest5781) => {
return Call(spot_25, V.Undef, RG_5504, Call(Pt_5770, V.Undef, ((V)((NumTruthy((ToNum(i_5786) % 2D)) ? 0.9 : (-0.9)))), ((V)(((-1D) + (System.Math.Floor((ToNum(i_5786) / 2D)) * 1.6))))), Y3_37, ((V)(0.45)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_5465, V.Undef, RM_5502, Arr(RB_5503, RG_5504));
}
return o_5464;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic115[948]);
SetC(N_21, "papasan25", Fn((V _arrowThis5795, int _argc5788, V S_5794, V _a5791, V _a5792, V _a5793, V[] _rest5789) => {
return Lit(ref _sh[353], _ln[353], ((V)(84D)), ((V)(80D)), ((V)(1D)), ((V)("sit")), Arr(Lit(ref _sh[325], _ln[325], ((V)(0D)), ((V)(6D)), ((V)(40D)))), Fn((V _arrowThis5803, int _argc5796, V P_5802, V _a5799, V _a5800, V _a5801, V[] _rest5797) => {
MC[] _mc5836 = _mc;
IC[] _ic5835 = _ic;
V V_5804 = default;
V RT_5805 = default;
V BK_5806 = default;
V BR_5807 = default;
V o_5808 = default;
V on_5809 = default;
V R_5810 = default;
V BW_5811 = default;
V RIM_5812 = default;
V CU_5813 = default;
V PL_5814 = default;
V W1_5815 = default;
V W2_5816 = default;
V BD_5817 = default;
V RB1_5818 = default;
double ca_5819 = 0;
double cb_5820 = 0;
double cc_5821 = 0;
double cy0_5822 = 0;
V sp_5823 = default;
V D1_5824 = default;
V D2_5825 = default;
V PLT_5826 = default;
V PLL_5827 = default;
V BTN_5828 = default;
V BTH_5829 = default;
V WL_5830 = default;
V PG_5831 = default;
V CH_5832 = default;
V E1_5833 = default;
V E2_5834 = default;
V_5804 = GetC(P_5802, "a", ref _ic5835[949]);
RT_5805 = ((V)("#c99a5a"));
BK_5806 = ((V)("#2c2d31"));
BR_5807 = ((V)("#d9a84a"));
o_5808 = Arr();
on_5809 = Call(glue_27, V.Undef, o_5808);
R_5810 = Call(R0_28, V.Undef, ((V)("pp25")));
InvokeC(o_5808, "push", ref _mc5836[491], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(3D)), BK_5806, Lit(ref _sh[326], _ln[326], ((V)(22D)), ((V)("metal")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.88)))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(8D)), ((V)(2.4)), BR_5807, Lit(ref _sh[327], _ln[327], ((V)(16D)), ((V)("metal")), ((V)(1D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(5.4)), ((V)(0D)), ((V)(3.4)), ((V)(8D)), BK_5806, Lit(ref _sh[328], _ln[328], ((V)(10D)), ((V)("metal")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(13.4)), ((V)(2D)), ((V)(12D)), ((V)(2.6)), BR_5807, Lit(ref _sh[329], _ln[329], ((V)(16D)), ((V)("metal")), ((V)(1D)))));
BW_5811 = Call(cyl_14, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(2D)), ((V)(38D)), ((V)(22D)), RT_5805, Lit(ref _sh[330], _ln[330], ((V)(28D)), ((V)(34D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(22D)), ((V)(0D)), ((V)(1D)))), ((V)("wood"))));
RIM_5812 = Call(arcW_16, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(2D)), ((V)(39D)), ((V)(35D)), ((V)(2.4)), ((V)(2.4)), ((V)(0D)), ((V)((2D * PI_22))), Call(shade_18, V.Undef, RT_5805, ((V)(0.8))), Lit(ref _sh[331], _ln[331], ((V)(28D)), ((V)("wood"))));
CU_5813 = Call(ball_12, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(4D)), ((V)(33D)), V_5804, Lit(ref _sh[332], _ln[332], ((V)(0.32)), ((V)(0.85)), ((V)(6D)), ((V)(24D)), ((V)(1D)), ((V)(0D)), ((V)("fab"))));
PL_5814 = Call(pillowZ_17, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-18D))), ((V)(46D)), ((V)(22D)), ((V)(12D)), Call(shade_18, V.Undef, V_5804, ((V)(1.08))), Lit(ref _sh[333], _ln[333], ((V)("fab")), ((V)(1D))));
PushC(o_5808, ref _mc5836[492], BW_5811);
Call(on_5809, V.Undef, BW_5811, Arr(RIM_5812, CU_5813));
Call(on_5809, V.Undef, CU_5813, Arr(PL_5814));
W1_5815 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, RT_5805, ((V)(0.72))), Lit(ref _sh[334], _ln[334], ((V)(0.55))));
W2_5816 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, RT_5805, ((V)("#fff1d0")), ((V)(0.35))), Lit(ref _sh[335], _ln[335], ((V)(0.5))));
BD_5817 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, RT_5805, ((V)(0.62))), Lit(ref _sh[336], _ln[336], ((V)(0.7))));
InvokeC(GetC(BW_5811, "faces", ref _ic5835[951]), "forEach", ref _mc5836[493], Fn((V _arrowThis5844, int _argc5837, V F_5843, V _a5840, V _a5841, V _a5842, V[] _rest5838) => {
IC[] _ic5845 = _ic;
if (Truthy((GetC(F_5843, "cap", ref _ic5845[950]) is var _t5846 && Truthy(_t5846) ? _t5846 : (!(Truthy(Call(bigF_82, V.Undef, F_5843, ((V)(6D))))) ? V.True : V.False)))) {
return default;
}
Call(hatch_45, V.Undef, W1_5815, F_5843, ((V)((PI_22 / 4D))), ((V)(1.8)), ((V)(0.5)), Lit(ref _sh[337], _ln[337], ((V)(0.98))));
Call(hatch_45, V.Undef, W2_5816, F_5843, ((V)(((-PI_22) / 4D))), ((V)(1.8)), ((V)(0.5)), Lit(ref _sh[338], _ln[338], ((V)(0.98)), ((V)(0.9))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(21D)), ((V)(25.5)), ((V)(30D))), "forEach", ref _mc5836[497], Fn((V _arrowThis5854, int _argc5847, V y_5853, V _a5850, V _a5851, V _a5852, V[] _rest5848) => {
MC[] _mc5869 = _mc;
double t_5855 = 0;
double k_5856 = 0;
V pts_5857 = default;
V nn_5858 = default;
t_5855 = ((ToNum(y_5853) - 16D) / 22D);
k_5856 = ((t_5855 < 0.36) ? (0.32 + (((0.72 - 0.32) * t_5855) / 0.36)) : ((t_5855 < 0.73) ? (0.72 + ((0.22 * (t_5855 - 0.36)) / 0.37)) : (0.94 + ((0.06 * (t_5855 - 0.73)) / 0.27))));
pts_5857 = Arr();
nn_5858 = Arr();
Call(rep_29, V.Undef, ((V)(49D)), Fn((V _arrowThis5866, int _argc5859, V i_5865, V _a5862, V _a5863, V _a5864, V[] _rest5860) => {
MC[] _mc5868 = _mc;
double a_5867 = 0;
a_5867 = (((ToNum(i_5865) / 48D) * 2D) * PI_22);
PushC(pts_5857, ref _mc5868[494], Arr(((V)((((FdLibm.Cos(a_5867) * 38D) * k_5856) * 1.012))), y_5853, ((V)((2D + (((FdLibm.Sin(a_5867) * 34D) * k_5856) * 1.012))))));
PushC(nn_5858, ref _mc5868[495], Arr(((V)(FdLibm.Cos(a_5867))), ((V)((-0.3))), ((V)(FdLibm.Sin(a_5867)))));
return default;
}, 1, "", true));
InvokeC(BD_5817, "line", ref _mc5869[496], pts_5857, nn_5858, ((V)(0.8)));
return default;
}, 1, "", true));
RB1_5818 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, RT_5805, ((V)(0.6))), Lit(ref _sh[339], _ln[339], ((V)(0.7))));
InvokeC(GetC(RIM_5812, "faces", ref _ic5835[952]), "forEach", ref _mc5836[498], Fn((V _arrowThis5877, int _argc5870, V F_5876, V _a5873, V _a5874, V _a5875, V[] _rest5871) => {
if (Truthy(Call(bigF_82, V.Undef, F_5876, ((V)(1D))))) {
Call(hatch_45, V.Undef, RB1_5818, F_5876, ((V)((PI_22 / 2.6))), ((V)(0.9)), ((V)(0.22)), Lit(ref _sh[340], _ln[340], ((V)(0.99))));
}
return default;
}, 1, "", true));
Call(on_5809, V.Undef, BW_5811, Arr(W1_5815, W2_5816, BD_5817));
Call(on_5809, V.Undef, RIM_5812, Arr(RB1_5818));
ca_5819 = 33D;
cb_5820 = 28.05;
cc_5821 = 10.56;
cy0_5822 = (32D + cc_5821);
sp_5823 = FnTup((V _arrowThis5887, int _argc5878, V x_5884, V z_5885, V k_5886, V _a5883, V[] _rest5879) => {
double e_5888 = 0;
double y_5889 = 0;
V n_5890 = default;
e_5888 = ((1D - Pow((ToNum(x_5884) / ca_5819), 2D)) - Pow(((ToNum(z_5885) - 4D) / cb_5820), 2D));
y_5889 = (cy0_5822 + (cc_5821 * System.Math.Sqrt(Max(0D, e_5888))));
n_5890 = Call(nz_35, V.Undef, Arr(((V)(((ToNum(x_5884) / ca_5819) / ca_5819))), ((V)((((y_5889 - cy0_5822) / cc_5821) / cc_5821))), ((V)((((ToNum(z_5885) - 4D) / cb_5820) / cb_5820)))));
return new Tup(Call(add_30, V.Undef, Arr(x_5884, ((V)(y_5889)), z_5885), Call(mul_32, V.Undef, n_5890, (k_5886 is var _t5891 && Truthy(_t5891) ? _t5891 : ((V)(0.1))))), n_5890);
return default;
}, 3, "", true);
{ Tup _t5892 = new Tup(Call(dec_24, V.Undef, Call(mix_19, V.Undef, V_5804, ((V)("#ffffff")), ((V)(0.22))), Lit(ref _sh[341], _ln[341], ((V)(0.2)))), Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5804, ((V)(0.86))), Lit(ref _sh[342], _ln[342], ((V)(0.18))))).Listed();
D1_5824 = _t5892.Get(0);
D2_5825 = _t5892.Get(1);
}
PLT_5826 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5804, ((V)(0.68))), Lit(ref _sh[343], _ln[343], ((V)(0.55))));
PLL_5827 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, V_5804, ((V)("#ffffff")), ((V)(0.25))), Lit(ref _sh[344], _ln[344], ((V)(0.35))));
BTN_5828 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5804, ((V)(0.5))));
BTH_5829 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, V_5804, ((V)("#ffffff")), ((V)(0.4))), Lit(ref _sh[345], _ln[345], ((V)(0.7))));
WL_5830 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5804, ((V)(0.7))), Lit(ref _sh[346], _ln[346], ((V)(0.8))));
InvokeC(GetC(CU_5813, "faces", ref _ic5835[954]), "forEach", ref _mc5836[499], Fn((V _arrowThis5900, int _argc5893, V F_5899, V _a5896, V _a5897, V _a5898, V[] _rest5894) => {
IC[] _ic5901 = _ic;
if (Truthy(((GtN(GetI(GetC(F_5899, "n", ref _ic5901[953]), 1), 0.5) ? V.True : V.False) is var _t5902 && !Truthy(_t5902) ? _t5902 : Call(bigF_82, V.Undef, F_5899, ((V)(20D)))))) {
Call(velvet_58, V.Undef, D1_5824, D2_5825, F_5899, R_5810, ((V)(1D)));
}
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(8D)), Fn((V _arrowThis5910, int _argc5903, V i_5909, V _a5906, V _a5907, V _a5908, V[] _rest5904) => {
MC[] _mc5934 = _mc;
double a_5911 = 0;
double bx_5912 = 0;
double bz_5913 = 0;
V L_5914 = default;
V L2_5915 = default;
Tup q_5916 = default;
V L3_5917 = default;
a_5911 = ((((ToNum(i_5909) / 8D) * 2D) * PI_22) + 0.2);
bx_5912 = (FdLibm.Cos(a_5911) * 15D);
bz_5913 = (6D + (FdLibm.Sin(a_5911) * 12D));
L_5914 = Call(rep_29, V.Undef, ((V)(9D)), FnTup((V _arrowThis5925, int _argc5918, V j_5924, V _a5921, V _a5922, V _a5923, V[] _rest5919) => {
return CallT(sp_5823, V.Undef, ((V)(((bx_5912 * ToNum(j_5924)) / 8D))), ((V)((6D + (((bz_5913 - 6D) * ToNum(j_5924)) / 8D)))));
}, 1, "", true));
InvokeC(PLT_5826, "line", ref _mc5934[502], InvokeC(L_5914, "map", ref _mc5934[500], Fn((V _arrowThis5933, int _argc5926, V q_5932, V _a5929, V _a5930, V _a5931, V[] _rest5927) => {
return GetI(q_5932, 0);
}, 1, "", true)), InvokeC(L_5914, "map", ref _mc5934[501], Fn((V _arrowThis5942, int _argc5935, V q_5941, V _a5938, V _a5939, V _a5940, V[] _rest5936) => {
return GetI(q_5941, 1);
}, 1, "", true)), ((V)(0.5)), ((V)(1D)));
L2_5915 = Call(rep_29, V.Undef, ((V)(9D)), FnTup((V _arrowThis5950, int _argc5943, V j_5949, V _a5946, V _a5947, V _a5948, V[] _rest5944) => {
return CallT(sp_5823, V.Undef, ((V)((((bx_5912 * ToNum(j_5949)) / 8D) + 0.8))), ((V)(((6D + (((bz_5913 - 6D) * ToNum(j_5949)) / 8D)) + 0.6))));
}, 1, "", true));
InvokeC(PLL_5827, "line", ref _mc5934[505], InvokeC(L2_5915, "map", ref _mc5934[503], Fn((V _arrowThis5958, int _argc5951, V q_5957, V _a5954, V _a5955, V _a5956, V[] _rest5952) => {
return GetI(q_5957, 0);
}, 1, "", true)), InvokeC(L2_5915, "map", ref _mc5934[504], Fn((V _arrowThis5966, int _argc5959, V q_5965, V _a5962, V _a5963, V _a5964, V[] _rest5960) => {
return GetI(q_5965, 1);
}, 1, "", true)), ((V)(0.3)), ((V)(1D)));
q_5916 = CallT(sp_5823, V.Undef, ((V)(bx_5912)), ((V)(bz_5913)), ((V)(0.15)));
Call(spot_25, V.Undef, BTN_5828, q_5916.Get(0), q_5916.Get(1), ((V)(1.2)), ((V)(1.2)), ((V)(0D)), ((V)(8D)));
Call(spot_25, V.Undef, BTH_5829, Call(add_30, V.Undef, q_5916.Get(0), Arr(((V)((-0.3))), ((V)(0.05)), ((V)((-0.3))))), q_5916.Get(1), ((V)(0.45)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
L3_5917 = Call(rep_29, V.Undef, ((V)(7D)), FnTup((V _arrowThis5974, int _argc5967, V j_5973, V _a5970, V _a5971, V _a5972, V[] _rest5968) => {
double t_5975 = 0;
double r_5976 = 0;
t_5975 = ((a_5911 + (PI_22 / 8D)) + ((ToNum(j_5973) - 3D) * 0.07));
r_5976 = (1D + (ToNum(j_5973) * 0D));
return CallT(sp_5823, V.Undef, ((V)((FdLibm.Cos(t_5975) * 22D))), ((V)((6D + (FdLibm.Sin(t_5975) * 17.6)))));
return default;
}, 1, "", true));
InvokeC(PLT_5826, "line", ref _mc5934[508], InvokeC(L3_5917, "map", ref _mc5934[506], Fn((V _arrowThis5984, int _argc5977, V q2_5983, V _a5980, V _a5981, V _a5982, V[] _rest5978) => {
return GetI(q2_5983, 0);
}, 1, "", true)), InvokeC(L3_5917, "map", ref _mc5934[507], Fn((V _arrowThis5992, int _argc5985, V q2_5991, V _a5988, V _a5989, V _a5990, V[] _rest5986) => {
return GetI(q2_5991, 1);
}, 1, "", true)), ((V)(0.3)), ((V)(1D)));
return default;
}, 1, "", true));
{
Tup q_5993 = default;
q_5993 = CallT(sp_5823, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0.15)));
Call(spot_25, V.Undef, BTN_5828, q_5993.Get(0), q_5993.Get(1), ((V)(1.8)), ((V)(1.8)), ((V)(0D)), ((V)(10D)));
Call(spot_25, V.Undef, BTH_5829, Call(add_30, V.Undef, q_5993.Get(0), Arr(((V)((-0.4))), ((V)(0.05)), ((V)((-0.4))))), q_5993.Get(1), ((V)(0.6)), ((V)(0.5)), ((V)(0D)), ((V)(6D)));
}
if (((ToNum(GetLen(GetC(CU_5813, "pts", ref _ic5835[955]))) % 7D) == 0D)) {
Call(ringL_49, V.Undef, WL_5830, CU_5813, ((V)(3D)), ((V)(7D)), ((V)(0.75)), ((V)(0.2)));
}
Call(on_5809, V.Undef, CU_5813, Arr(D1_5824, D2_5825, PLT_5826, PLL_5827, BTN_5828, BTH_5829, WL_5830));
PG_5831 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5804, ((V)(0.62))), Lit(ref _sh[347], _ln[347], ((V)(0.85))));
CH_5832 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5804, ((V)(0.8))), Lit(ref _sh[348], _ln[348], ((V)(0.45))));
{ Tup _t5994 = new Tup(Call(dec_24, V.Undef, Call(mix_19, V.Undef, V_5804, ((V)("#ffffff")), ((V)(0.22))), Lit(ref _sh[349], _ln[349], ((V)(0.2)))), Call(dec_24, V.Undef, Call(shade_18, V.Undef, V_5804, ((V)(0.86))), Lit(ref _sh[350], _ln[350], ((V)(0.16))))).Listed();
E1_5833 = _t5994.Get(0);
E2_5834 = _t5994.Get(1);
}
InvokeC(GetC(PL_5814, "faces", ref _ic5835[958]), "forEach", ref _mc5836[513], Fn((V _arrowThis6002, int _argc5995, V F_6001, V _a5998, V _a5999, V _a6000, V[] _rest5996) => {
MC[] _mc6015 = _mc;
IC[] _ic6003 = _ic;
if (!(Truthy(Call(bigF_82, V.Undef, F_6001, ((V)(20D)))))) {
return default;
}
if (Truthy(GetC(F_6001, "cap", ref _ic6003[956]))) {
V G_6004 = default;
Call(velvet_58, V.Undef, E1_5833, E2_5834, F_6001, R_5810, ((V)(2D)));
Call(outline_47, V.Undef, PG_5831, F_6001, ((V)(0.93)), ((V)(0.6)));
G_6004 = Call(fr2_39, V.Undef, F_6001);
InvokeC(Arr(((V)((-11D))), ((V)(0D)), ((V)(11D))), "forEach", ref _mc6015[512], Fn((V _arrowThis6012, int _argc6005, V a_6011, V _a6008, V _a6009, V _a6010, V[] _rest6006) => {
MC[] _mc6013 = _mc;
IC[] _ic6014 = _ic;
return InvokeC(CH_5832, "line", ref _mc6013[511], Arr(InvokeC(G_6004, "at", ref _mc6013[509], a_6011, ((V)((-8D)))), InvokeC(G_6004, "at", ref _mc6013[510], a_6011, ((V)(8D)))), GetC(G_6004, "n", ref _ic6014[957]), ((V)(0.45)), ((V)(1D)));
}, 1, "", true));
}
return default;
}, 1, "", true));
Call(on_5809, V.Undef, PL_5814, Arr(E1_5833, E2_5834, PG_5831, CH_5832));
{
double a_6016 = 0;
double x_6017 = 0;
double z_6018 = 0;
V TS_6019 = default;
a_6016 = (PI_22 * 0.72);
x_6017 = (FdLibm.Cos(a_6016) * 39.6);
z_6018 = (2D + (FdLibm.Sin(a_6016) * 35.6));
TS_6019 = ((V)("#e0b34a"));
Call(on_5809, V.Undef, RIM_5812, Arr(Call(ball_12, V.Undef, ((V)(x_6017)), ((V)(35.4)), ((V)(z_6018)), ((V)(1.3)), TS_6019, Lit(ref _sh[351], _ln[351], ((V)(3D)), ((V)(8D)), ((V)("fab")))), Call(solid_11, V.Undef, Lit(ref _sh[352], _ln[352], ((V)("y")), ((V)("el")), Arr(((V)(x_6017)), ((V)(z_6018))), ((V)(0.6)), ((V)(0.6)), ((V)(6D)), Arr(Arr(((V)(29.2)), ((V)(0D)), ((V)(1.8))), Arr(((V)(33.4)), ((V)(0D)), ((V)(0.9))), Arr(((V)(35.6)), ((V)(0D)), ((V)(0.5)))), Call(shade_18, V.Undef, TS_6019, ((V)(0.9))), ((V)("fab")), ((V)(1D))))));
}
return o_5808;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic115[959]);
SetC(N_21, "cattree25", Fn((V _arrowThis6027, int _argc6020, V S_6026, V _a6023, V _a6024, V _a6025, V[] _rest6021) => {
return Lit(ref _sh[376], _ln[376], ((V)(70D)), ((V)(60D)), Fn((V _arrowThis6035, int _argc6028, V P_6034, V _a6031, V _a6032, V _a6033, V[] _rest6029) => {
MC[] _mc6075 = _mc;
IC[] _ic6052 = _ic;
V FE_6036 = default;
V BI_6037 = default;
V o_6038 = default;
V on_6039 = default;
V R_6040 = default;
V felt_6041 = default;
V BASE_6042 = default;
V logs_6043 = default;
V LG_6044 = default;
V SI_6045 = default;
V SD_6046 = default;
V SL_6047 = default;
V POD_6048 = default;
V PC_6049 = default;
V PT_6050 = default;
V BED_6051 = default;
FE_6036 = GetC(P_6034, "a", ref _ic6052[960]);
BI_6037 = ((V)("#ece6da"));
o_6038 = Arr();
on_6039 = Call(glue_27, V.Undef, o_6038);
R_6040 = Call(R0_28, V.Undef, ((V)("ct25")));
felt_6041 = FnTup((V _arrowThis6061, int _argc6053, V S0_6059, V d0_6060, V _a6057, V _a6058, V[] _rest6054) => {
MC[] _mc6074 = _mc;
IC[] _ic6064 = _ic;
V F1_6062 = default;
V F2_6063 = default;
F1_6062 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, GetC(S0_6059, "col", ref _ic6064[961]), ((V)(0.86))), Lit(ref _sh[354], _ln[354], ((V)(0.35))));
F2_6063 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, GetC(S0_6059, "col", ref _ic6064[962]), ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[355], _ln[355], ((V)(0.3))));
InvokeC(GetC(S0_6059, "faces", ref _ic6064[963]), "forEach", ref _mc6074[514], Fn((V _arrowThis6072, int _argc6065, V F_6071, V _a6068, V _a6069, V _a6070, V[] _rest6066) => {
if (Truthy(Call(bigF_82, V.Undef, F_6071, ((V)(8D))))) {
Call(fleck_83, V.Undef, F1_6062, F2_6063, F_6071, R_6040, (d0_6060 is var _t6073 && Truthy(_t6073) ? _t6073 : ((V)(0.12))), ((V)(0.25)));
}
return default;
}, 1, "", true));
return new Tup(F1_6062, F2_6063);
return default;
}, 2, "", true);
BASE_6042 = Call(box_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(6D)), ((V)(56D)), FE_6036, Lit(ref _sh[356], _ln[356], ((V)(6D)), ((V)(1D)), ((V)("fab"))));
PushC(o_6038, ref _mc6075[515], BASE_6042);
{
V ST_6076 = default;
ST_6076 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, FE_6036, ((V)("#ffffff")), ((V)(0.55))), Lit(ref _sh[357], _ln[357], ((V)(0.85))));
InvokeC(Call(caps_50, V.Undef, BASE_6042, ((V)(2D))), "forEach", ref _mc6075[520], Fn((V _arrowThis6084, int _argc6077, V F_6083, V _a6080, V _a6081, V _a6082, V[] _rest6078) => {
MC[] _mc6112 = _mc;
IC[] _ic6087 = _ic;
V G_6085 = default;
V P2_6086 = default;
G_6085 = Call(fr2_39, V.Undef, F_6083);
P2_6086 = Call(shrinkP_41, V.Undef, GetC(G_6085, "P", ref _ic6087[964]), ((V)(0.9)));
InvokeC(P2_6086, "forEach", ref _mc6112[519], Fn((V _arrowThis6096, int _argc6088, V p_6094, V i_6095, V _a6092, V _a6093, V[] _rest6089) => {
V q_6097 = default;
double L_6098 = 0;
double n_6099 = 0;
q_6097 = GetIdx(P2_6086, (ToNum(Add(i_6095, ((V)(1D)))) % ToNum(GetLen(P2_6086))));
L_6098 = Hypot((ToNum(GetI(q_6097, 0)) - ToNum(GetI(p_6094, 0))), (ToNum(GetI(q_6097, 1)) - ToNum(GetI(p_6094, 1))));
n_6099 = Max(1D, System.Math.Floor((L_6098 / 1.6)));
Call(rep_29, V.Undef, ((V)(n_6099)), Fn((V _arrowThis6107, int _argc6100, V k_6106, V _a6103, V _a6104, V _a6105, V[] _rest6101) => {
MC[] _mc6110 = _mc;
IC[] _ic6111 = _ic;
double t0_6108 = 0;
double t1_6109 = 0;
t0_6108 = (ToNum(k_6106) / n_6099);
t1_6109 = (t0_6108 + (0.55 / n_6099));
InvokeC(ST_6076, "line", ref _mc6110[518], Arr(InvokeC(G_6085, "at", ref _mc6110[516], Add(GetI(p_6094, 0), ((V)(((ToNum(GetI(q_6097, 0)) - ToNum(GetI(p_6094, 0))) * t0_6108)))), Add(GetI(p_6094, 1), ((V)(((ToNum(GetI(q_6097, 1)) - ToNum(GetI(p_6094, 1))) * t0_6108))))), InvokeC(G_6085, "at", ref _mc6110[517], Add(GetI(p_6094, 0), ((V)(((ToNum(GetI(q_6097, 0)) - ToNum(GetI(p_6094, 0))) * t1_6109)))), Add(GetI(p_6094, 1), ((V)(((ToNum(GetI(q_6097, 1)) - ToNum(GetI(p_6094, 1))) * t1_6109)))))), GetC(G_6085, "n", ref _ic6111[965]), ((V)(0.3)));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
return default;
}, 1, "", true));
Call(on_6039, V.Undef, BASE_6042, InvokeC(Call(felt_6041, V.Undef, BASE_6042), "concat", ref _mc6075[521], Arr(ST_6076)));
}
logs_6043 = Arr(Arr(((V)((-20D))), ((V)(6D)), ((V)(5.5)), ((V)(6D)), ((V)(34D))), Arr(((V)(18D)), ((V)((-8D))), ((V)(6D)), ((V)(6D)), ((V)(94D))), Arr(((V)(22D)), ((V)(16D)), ((V)(4D)), ((V)(6D)), ((V)(50D))));
LG_6044 = InvokeC(logs_6043, "map", ref _mc6075[522], Fn((V _arrowThis6130, int _argc6113, V _a6115, V _a6116, V _a6117, V _a6118, V[] _rest6114) => {
V x_6121 = default;
V z_6123 = default;
V r_6125 = default;
V y_6127 = default;
V h_6129 = default;
{ V _t6119 = ListOf(_a6115);
{ V _t6120 = GetIdx(_t6119, 0D);
x_6121 = _t6120; }
{ V _t6122 = GetIdx(_t6119, 1D);
z_6123 = _t6122; }
{ V _t6124 = GetIdx(_t6119, 2D);
r_6125 = _t6124; }
{ V _t6126 = GetIdx(_t6119, 3D);
y_6127 = _t6126; }
{ V _t6128 = GetIdx(_t6119, 4D);
h_6129 = _t6128; }
}
return Call(cyl_14, V.Undef, x_6121, y_6127, z_6123, r_6125, h_6129, BI_6037, Lit(ref _sh[358], _ln[358], ((V)(16D)), ((V)("wood"))));
}, 1, "", true));
InvokeSpread(o_6038, "push", new ArrBuilder().Spread(LG_6044).V);
InvokeC(LG_6044, "forEach", ref _mc6075[524], Fn((V _arrowThis6139, int _argc6131, V S0_6137, V i_6138, V _a6135, V _a6136, V[] _rest6132) => {
V x_6140 = default;
V z_6141 = default;
V r_6142 = default;
V y_6143 = default;
V h_6144 = default;
V LN_6145 = default;
V LS_6146 = default;
V PE_6147 = default;
V KN_6148 = default;
{ V _t6149 = GetK(logs_6043, i_6138);
{ V _t6150 = ListOf(_t6149);
{ V _t6151 = GetIdx(_t6150, 0D);
x_6140 = _t6151; }
{ V _t6152 = GetIdx(_t6150, 1D);
z_6141 = _t6152; }
{ V _t6153 = GetIdx(_t6150, 2D);
r_6142 = _t6153; }
{ V _t6154 = GetIdx(_t6150, 3D);
y_6143 = _t6154; }
{ V _t6155 = GetIdx(_t6150, 4D);
h_6144 = _t6155; }
} }
LN_6145 = Call(dec_24, V.Undef, ((V)("#2e2a26")), Lit(ref _sh[359], _ln[359], ((V)(0.85))));
LS_6146 = Call(dec_24, V.Undef, ((V)("#8a8278")), Lit(ref _sh[360], _ln[360], ((V)(0.5))));
PE_6147 = Call(dec_24, V.Undef, ((V)("#fffaf0")), Lit(ref _sh[361], _ln[361], ((V)(0.9))));
KN_6148 = Call(dec_24, V.Undef, ((V)("#3a332c")));
Call(rep_29, V.Undef, ((V)(Round((ToNum(h_6144) * 0.9)))), Fn((V _arrowThis6162, int _argc6156, V _a6158, V _a6159, V _a6160, V _a6161, V[] _rest6157) => {
double a_6163 = 0;
V yy_6164 = default;
V p_6165 = default;
V n_6166 = default;
a_6163 = ((ToNum(Call(R_6040, V.Undef)) * 2D) * PI_22);
yy_6164 = Add(Add(y_6143, ((V)(1D))), ((V)((ToNum(Call(R_6040, V.Undef)) * (ToNum(h_6144) - 2D)))));
{ V _t6167 = Call(cylPt_98, V.Undef, x_6140, z_6141, r_6142, ((V)(a_6163)), yy_6164);
{ V _t6168 = ListOf(_t6167);
{ V _t6169 = GetIdx(_t6168, 0D);
p_6165 = _t6169; }
{ V _t6170 = GetIdx(_t6168, 1D);
n_6166 = _t6170; }
} }
Call(spot_25, V.Undef, (LtN(Call(R_6040, V.Undef), 0.7) ? LN_6145 : LS_6146), p_6165, n_6166, ((V)((0.6 + (ToNum(Call(R_6040, V.Undef)) * 1.6)))), ((V)((0.16 + (ToNum(Call(R_6040, V.Undef)) * 0.16)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
Call(rep_29, V.Undef, ((V)(Max(1D, Round((ToNum(h_6144) / 30D))))), Fn((V _arrowThis6177, int _argc6171, V _a6173, V _a6174, V _a6175, V _a6176, V[] _rest6172) => {
MC[] _mc6194 = _mc;
double a_6178 = 0;
V yy_6179 = default;
V p_6180 = default;
V n_6181 = default;
V p2_6182 = default;
V p3_6183 = default;
a_6178 = ((ToNum(Call(R_6040, V.Undef)) * 2D) * PI_22);
yy_6179 = Add(Add(y_6143, ((V)(6D))), ((V)((ToNum(Call(R_6040, V.Undef)) * (ToNum(h_6144) - 12D)))));
{ V _t6184 = Call(cylPt_98, V.Undef, x_6140, z_6141, r_6142, ((V)(a_6178)), yy_6179);
{ V _t6185 = ListOf(_t6184);
{ V _t6186 = GetIdx(_t6185, 0D);
p_6180 = _t6186; }
{ V _t6187 = GetIdx(_t6185, 1D);
n_6181 = _t6187; }
} }
Call(spot_25, V.Undef, KN_6148, p_6180, n_6181, ((V)(1.8)), ((V)(0.9)), ((V)(0D)), ((V)(10D)));
{ V _t6188 = Call(cylPt_98, V.Undef, x_6140, z_6141, r_6142, ((V)((a_6178 - 0.25))), Add(yy_6179, ((V)(1.4))));
{ V _t6189 = ListOf(_t6188);
{ V _t6190 = GetIdx(_t6189, 0D);
p2_6182 = _t6190; }
} }
{ V _t6191 = Call(cylPt_98, V.Undef, x_6140, z_6141, r_6142, ((V)((a_6178 + 0.25))), Add(yy_6179, ((V)(1.4))));
{ V _t6192 = ListOf(_t6191);
{ V _t6193 = GetIdx(_t6192, 0D);
p3_6183 = _t6193; }
} }
InvokeC(KN_6148, "line", ref _mc6194[523], Arr(p2_6182, Call(add_30, V.Undef, p_6180, Arr(((V)(0D)), ((V)(0.4)), ((V)(0D)))), p3_6183), n_6181, ((V)(0.35)));
return default;
}, 0, "", true));
Call(rep_29, V.Undef, ((V)(Round((ToNum(h_6144) / 16D)))), Fn((V _arrowThis6201, int _argc6195, V _a6197, V _a6198, V _a6199, V _a6200, V[] _rest6196) => {
double a_6202 = 0;
V yy_6203 = default;
a_6202 = ((ToNum(Call(R_6040, V.Undef)) * 2D) * PI_22);
yy_6203 = Add(Add(y_6143, ((V)(4D))), ((V)((ToNum(Call(R_6040, V.Undef)) * (ToNum(h_6144) - 8D)))));
Call(ringD_99, V.Undef, PE_6147, x_6140, z_6141, Add(r_6142, ((V)(0.05))), yy_6203, ((V)(0.45)), ((V)(6D)), ((V)(a_6202)), ((V)((a_6202 + 0.7))));
return default;
}, 0, "", true));
Call(on_6039, V.Undef, S0_6137, Arr(LS_6146, LN_6145, KN_6148, PE_6147));
return default;
}, 2, "", true));
SI_6045 = Call(cyl_14, V.Undef, ((V)(18D)), ((V)(10D)), ((V)((-8D))), ((V)(6.9)), ((V)(44D)), ((V)("#cdb58a")), Lit(ref _sh[362], _ln[362], ((V)(18D)), ((V)("fab"))));
SD_6046 = Call(dec_24, V.Undef, ((V)("#9a8456")), Lit(ref _sh[363], _ln[363], ((V)(0.7))));
SL_6047 = Call(dec_24, V.Undef, ((V)("#efe0bc")), Lit(ref _sh[364], _ln[364], ((V)(0.5))));
Call(on_6039, V.Undef, GetI(LG_6044, 1), Arr(SI_6045));
{
V y_6204 = default;
y_6204 = ((V)(10.6));
while (true) {
V y_6204_it = y_6204;
if (!(LtN(y_6204_it, 54D))) break;
V pts_6206 = default;
V nn_6207 = default;
pts_6206 = Arr();
nn_6207 = Arr();
Call(rep_29, V.Undef, ((V)(25D)), Fn((V _arrowThis6215, int _argc6208, V i_6214, V _a6211, V _a6212, V _a6213, V[] _rest6209) => {
MC[] _mc6223 = _mc;
double a_6216 = 0;
V p_6217 = default;
V n_6218 = default;
a_6216 = (((ToNum(i_6214) / 24D) * 2D) * PI_22);
{ V _t6219 = Call(cylPt_98, V.Undef, ((V)(18D)), ((V)((-8D))), ((V)(6.9)), ((V)(a_6216)), Add(y_6204_it, ((V)(((ToNum(i_6214) / 24D) * 0.9)))));
{ V _t6220 = ListOf(_t6219);
{ V _t6221 = GetIdx(_t6220, 0D);
p_6217 = _t6221; }
{ V _t6222 = GetIdx(_t6220, 1D);
n_6218 = _t6222; }
} }
PushC(pts_6206, ref _mc6223[525], p_6217);
PushC(nn_6207, ref _mc6223[526], n_6218);
return default;
}, 1, "", true));
InvokeC((NumTruthy((Round((ToNum(y_6204_it) / 0.9)) % 2D)) ? SD_6046 : SL_6047), "line", ref _mc6075[527], pts_6206, nn_6207, ((V)(0.3)));
y_6204 = y_6204_it;
y_6204 = Add(y_6204, ((V)(0.9)));
}
}
Call(on_6039, V.Undef, SI_6045, Arr(SD_6046, SL_6047));
POD_6048 = Call(box_13, V.Undef, ((V)((-20D))), ((V)(40D)), ((V)(5D)), ((V)(30D)), ((V)(24D)), ((V)(28D)), FE_6036, Lit(ref _sh[365], _ln[365], ((V)(10D)), ((V)(1D)), ((V)("fab"))));
PC_6049 = Call(box_13, V.Undef, ((V)(22D)), ((V)(56D)), ((V)(16D)), ((V)(24D)), ((V)(3D)), ((V)(24D)), Call(shade_18, V.Undef, FE_6036, ((V)(1.05))), Lit(ref _sh[366], _ln[366], ((V)(11D)), ((V)("fab"))));
PT_6050 = Call(cyl_14, V.Undef, ((V)(18D)), ((V)(100D)), ((V)((-8D))), ((V)(17D)), ((V)(4D)), Call(shade_18, V.Undef, FE_6036, ((V)(1.05))), Lit(ref _sh[367], _ln[367], ((V)(22D)), ((V)("fab"))));
InvokeC(o_6038, "push", ref _mc6075[528], POD_6048, PC_6049, PT_6050);
{
V HO_6224 = default;
V HR_6225 = default;
V STc_6226 = default;
double zf_6227 = 0;
V Q_6228 = default;
HO_6224 = Call(dec_24, V.Undef, ((V)("#2a2420")));
HR_6225 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, FE_6036, ((V)("#ffffff")), ((V)(0.35))));
STc_6226 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, FE_6036, ((V)("#ffffff")), ((V)(0.6))), Lit(ref _sh[368], _ln[368], ((V)(0.85))));
zf_6227 = ((5D + 14D) + 0.08);
Q_6228 = Call(rep_29, V.Undef, ((V)(20D)), FnTup((V _arrowThis6236, int _argc6229, V i_6235, V _a6232, V _a6233, V _a6234, V[] _rest6230) => {
double a_6237 = 0;
a_6237 = (((ToNum(i_6235) / 20D) * 2D) * PI_22);
return new Tup(((V)(((-20D) + (FdLibm.Cos(a_6237) * 7.5)))), ((V)((51D + (FdLibm.Sin(a_6237) * 7.8)))), ((V)(zf_6227)));
return default;
}, 1, "", true));
InvokeC(HO_6224, "poly", ref _mc6075[529], Q_6228, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(HR_6225, "line", ref _mc6075[531], InvokeC(Q_6228, "concat", ref _mc6075[530], Arr(GetI(Q_6228, 0))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.2)));
Call(rep_29, V.Undef, ((V)(20D)), Fn((V _arrowThis6245, int _argc6238, V i_6244, V _a6241, V _a6242, V _a6243, V[] _rest6239) => {
MC[] _mc6248 = _mc;
double a_6246 = 0;
double b_6247 = 0;
a_6246 = (((ToNum(Add(i_6244, ((V)(0.3)))) / 20D) * 2D) * PI_22);
b_6247 = (((ToNum(Add(i_6244, ((V)(0.7)))) / 20D) * 2D) * PI_22);
InvokeC(STc_6226, "line", ref _mc6248[532], Arr(Arr(((V)(((-20D) + (FdLibm.Cos(a_6246) * 9.4)))), ((V)((51D + (FdLibm.Sin(a_6246) * 9.7)))), ((V)(zf_6227))), Arr(((V)(((-20D) + (FdLibm.Cos(b_6247) * 9.4)))), ((V)((51D + (FdLibm.Sin(b_6247) * 9.7)))), ((V)(zf_6227)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.3)));
return default;
}, 1, "", true));
Call(on_6039, V.Undef, POD_6048, InvokeC(Call(felt_6041, V.Undef, POD_6048), "concat", ref _mc6075[533], Arr(HO_6224, HR_6225, STc_6226)));
}
Call(on_6039, V.Undef, PC_6049, Call(felt_6041, V.Undef, PC_6049));
Call(on_6039, V.Undef, PT_6050, Call(felt_6041, V.Undef, PT_6050));
{
V ST_6249 = default;
ST_6249 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, FE_6036, ((V)("#ffffff")), ((V)(0.55))), Lit(ref _sh[369], _ln[369], ((V)(0.85))));
Call(rep_29, V.Undef, ((V)(36D)), Fn((V _arrowThis6257, int _argc6250, V i_6256, V _a6253, V _a6254, V _a6255, V[] _rest6251) => {
if (NumTruthy((ToNum(i_6256) % 2D))) {
return default;
}
Call(ringD_99, V.Undef, ST_6249, ((V)(18D)), ((V)((-8D))), ((V)(17D)), ((V)(101.8)), ((V)(0.3)), ((V)(2D)), ((V)((((ToNum(i_6256) / 36D) * 2D) * PI_22))), ((V)((((ToNum(Add(i_6256, ((V)(0.8)))) / 36D) * 2D) * PI_22))));
return default;
}, 1, "", true));
Call(on_6039, V.Undef, PT_6050, Arr(ST_6249));
}
BED_6051 = Fn((V _arrowThis6270, int _argc6258, V x_6264, V y_6265, V z_6266, V w_6267, V[] _rest6259) => {
MC[] _mc6298 = _mc;
V C_6271 = default;
V PW_6272 = default;
V d_6268 = default;
V c_6269 = default;
d_6268 = (_argc6258 > 4 ? _rest6259[0] : V.Undef);
c_6269 = (_argc6258 > 5 ? _rest6259[1] : V.Undef);
C_6271 = Call(cush_15, V.Undef, x_6264, y_6265, z_6266, w_6267, ((V)(5D)), d_6268, c_6269, Lit(ref _sh[370], _ln[370], ((V)("fab")), ((V)(1D))));
PW_6272 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6269, ((V)(0.78))), Lit(ref _sh[371], _ln[371], ((V)(0.7))));
InvokeC(Call(caps_50, V.Undef, C_6271, ((V)(2D))), "forEach", ref _mc6298[537], Fn((V _arrowThis6280, int _argc6273, V F_6279, V _a6276, V _a6277, V _a6278, V[] _rest6274) => {
MC[] _mc6282 = _mc;
IC[] _ic6283 = _ic;
V G_6281 = default;
G_6281 = Call(fr2_39, V.Undef, F_6279);
Call(spot_25, V.Undef, PW_6272, InvokeC(G_6281, "at", ref _mc6282[534], ((V)(0D)), ((V)((-1D)))), GetC(G_6281, "n", ref _ic6283[966]), ((V)(2.4)), ((V)(2D)), ((V)(0D)), ((V)(10D)));
InvokeC(Arr(Arr(((V)((-2.6))), ((V)(2D))), Arr(((V)((-0.9))), ((V)(3.3))), Arr(((V)(0.9)), ((V)(3.3))), Arr(((V)(2.6)), ((V)(2D)))), "forEach", ref _mc6282[536], Fn((V _arrowThis6295, int _argc6284, V _a6286, V _a6287, V _a6288, V _a6289, V[] _rest6285) => {
MC[] _mc6296 = _mc;
IC[] _ic6297 = _ic;
V a_6292 = default;
V b_6294 = default;
{ V _t6290 = ListOf(_a6286);
{ V _t6291 = GetIdx(_t6290, 0D);
a_6292 = _t6291; }
{ V _t6293 = GetIdx(_t6290, 1D);
b_6294 = _t6293; }
}
return Call(spot_25, V.Undef, PW_6272, InvokeC(G_6281, "at", ref _mc6296[535], a_6292, b_6294), GetC(G_6281, "n", ref _ic6297[967]), ((V)(0.85)), ((V)(0.95)), ((V)(0D)), ((V)(8D)));
}, 1, "", true));
return default;
}, 1, "", true));
return new ArrBuilder().Add(C_6271).Add(PW_6272).Spread(Call(felt_6041, V.Undef, C_6271, ((V)(0.1)))).V;
return default;
}, 6, "", true);
{
V C1_6299 = default;
V d1_6300 = default;
V C2_6301 = default;
V d2_6302 = default;
{ V _t6303 = Call(BED_6051, V.Undef, ((V)(18D)), ((V)(104D)), ((V)((-8D))), ((V)(26D)), ((V)(24D)), Call(shade_18, V.Undef, FE_6036, ((V)(1.16))));
{ V _t6304 = ListOf(_t6303);
{ V _t6305 = GetIdx(_t6304, 0D);
C1_6299 = _t6305; }
d1_6300 = RestFrom(_t6304, 1);
} }
{ V _t6306 = Call(BED_6051, V.Undef, ((V)((-20D))), ((V)(64D)), ((V)(5D)), ((V)(24D)), ((V)(22D)), Call(shade_18, V.Undef, FE_6036, ((V)(1.16))));
{ V _t6307 = ListOf(_t6306);
{ V _t6308 = GetIdx(_t6307, 0D);
C2_6301 = _t6308; }
d2_6302 = RestFrom(_t6307, 1);
} }
Call(on_6039, V.Undef, PT_6050, Arr(C1_6299));
Call(on_6039, V.Undef, C1_6299, d1_6300);
Call(on_6039, V.Undef, POD_6048, Arr(C2_6301));
Call(on_6039, V.Undef, C2_6301, d2_6302);
}
InvokeC(Arr(Arr(((V)(0.3)), ((V)(64D)), ((V)("#7aa35a"))), Arr(((V)(1.2)), ((V)(74D)), ((V)("#d9a441"))), Arr(((V)(2.4)), ((V)(60D)), ((V)("#c0603a"))), Arr(((V)(3.6)), ((V)(82D)), ((V)("#7aa35a"))), Arr(((V)(4.9)), ((V)(70D)), ((V)("#d9a441")))), "forEach", ref _mc6075[540], Fn((V _arrowThis6322, int _argc6309, V _a6311, V _a6312, V _a6313, V _a6314, V[] _rest6310) => {
MC[] _mc6344 = _mc;
V L_6323 = default;
V M_6324 = default;
V p0_6325 = default;
V n_6326 = default;
V t_6327 = default;
V up_6328 = default;
V Q_6329 = default;
V a_6317 = default;
V y_6319 = default;
V c_6321 = default;
{ V _t6315 = ListOf(_a6311);
{ V _t6316 = GetIdx(_t6315, 0D);
a_6317 = _t6316; }
{ V _t6318 = GetIdx(_t6315, 1D);
y_6319 = _t6318; }
{ V _t6320 = GetIdx(_t6315, 2D);
c_6321 = _t6320; }
}
L_6323 = Call(dec_24, V.Undef, c_6321);
M_6324 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_6321, ((V)(0.7))), Lit(ref _sh[372], _ln[372], ((V)(0.8))));
{ V _t6330 = Call(cylPt_98, V.Undef, ((V)(18D)), ((V)((-8D))), ((V)(6D)), a_6317, y_6319, ((V)(0.12)));
{ V _t6331 = ListOf(_t6330);
{ V _t6332 = GetIdx(_t6331, 0D);
p0_6325 = _t6332; }
{ V _t6333 = GetIdx(_t6331, 1D);
n_6326 = _t6333; }
} }
t_6327 = Call(nz_35, V.Undef, Call(cr_34, V.Undef, n_6326, Y3_37));
up_6328 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
Q_6329 = Call(rep_29, V.Undef, ((V)(12D)), FnTup((V _arrowThis6341, int _argc6334, V i_6340, V _a6337, V _a6338, V _a6339, V[] _rest6335) => {
double s_6342 = 0;
double k_6343 = 0;
s_6342 = (((ToNum(i_6340) / 11D) * 2D) * PI_22);
k_6343 = Pow(FdLibm.Sin((s_6342 / 2D)), 1.2);
return CallT(add_30, V.Undef, p0_6325, Call(add_30, V.Undef, Call(mul_32, V.Undef, up_6328, ((V)((((-FdLibm.Cos((s_6342 / 2D))) * 3.4) + 3.4)))), Call(mul_32, V.Undef, t_6327, ((V)(((FdLibm.Sin(s_6342) * 1.6) * (0.5 + (0.5 * k_6343))))))));
return default;
}, 1, "", true));
InvokeC(L_6323, "poly", ref _mc6344[538], Q_6329, n_6326);
InvokeC(M_6324, "line", ref _mc6344[539], Arr(p0_6325, Call(add_30, V.Undef, p0_6325, Call(mul_32, V.Undef, up_6328, ((V)(6.4))))), n_6326, ((V)(0.25)));
Call(on_6039, V.Undef, GetI(LG_6044, 1), Arr(L_6323, M_6324));
return default;
}, 1, "", true));
{
V CO_6345 = default;
V BA_6346 = default;
V BS_6347 = default;
CO_6345 = Call(cyl_14, V.Undef, ((V)(30D)), ((V)(82.4)), ((V)(4D)), ((V)(0.35)), ((V)(17.6)), ((V)("#6b4a2a")), Lit(ref _sh[373], _ln[373], ((V)(5D))));
BA_6346 = Call(ball_12, V.Undef, ((V)(30D)), ((V)(76D)), ((V)(4D)), ((V)(3.4)), ((V)("#d9483b")), Lit(ref _sh[374], _ln[374], ((V)(4D)), ((V)(10D)), ((V)("fab")), ((V)(0D))));
BS_6347 = Call(dec_24, V.Undef, ((V)("#f6e7c8")), Lit(ref _sh[375], _ln[375], ((V)(0.8))));
PushC(o_6038, ref _mc6075[541], CO_6345);
Call(on_6039, V.Undef, CO_6345, Arr(BA_6346));
Call(spot_25, V.Undef, BS_6347, Arr(((V)(30D)), ((V)(81D)), ((V)(7.3))), Call(nz_35, V.Undef, Arr(((V)(0D)), ((V)(0.4)), ((V)(1D)))), ((V)(0.9)), ((V)(0.9)), ((V)(0D)), ((V)(6D)));
InvokeC(BS_6347, "line", ref _mc6075[542], Arr(Arr(((V)(27.5)), ((V)(78D)), ((V)(6.3))), Arr(((V)(32.5)), ((V)(79.5)), ((V)(6.3)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.3)));
Call(on_6039, V.Undef, BA_6346, Arr(BS_6347));
}
return o_6038;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic115[968]);
chesRA_100 = Fn((V _arrowThis6356, int _argc6348, V o_6354, V P_6355, V _a6352, V _a6353, V[] _rest6349) => {
MC[] _mc6382 = _mc;
V F0_6357 = default;
V B_6358 = default;
V @out_6359 = default;
V rl_6360 = default;
V ab_6361 = default;
F0_6357 = Call(F0of_69, V.Undef, P_6355);
B_6358 = InvokeC(InvokeC(o_6354, "filter", ref _mc6382[543], Fn((V _arrowThis6377, int _argc6370, V S_6376, V _a6373, V _a6374, V _a6375, V[] _rest6371) => {
IC[] _ic6378 = _ic;
return (((S_6376 is var _t6379 && !Truthy(_t6379) ? _t6379 : GetC(S_6376, "pts", ref _ic6378[969])) is var _t6380 && !Truthy(_t6380) ? _t6380 : GetLen(GetC(S_6376, "pts", ref _ic6378[970]))) is var _t6381 && !Truthy(_t6381) ? _t6381 : (!(Truthy(GetC(S_6376, "par", ref _ic6378[971]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _mc6382[544], Fn((V _arrowThis6369, int _argc6362, V S_6368, V _a6365, V _a6366, V _a6367, V[] _rest6363) => {
return Lit(ref _sh[377], _ln[377], S_6368, Call(bbS_38, V.Undef, S_6368));
}, 1, "", true));
@out_6359 = Arr();
rl_6360 = InvokeC(B_6358, "find", ref _mc6382[545], Fn((V _arrowThis6390, int _argc6383, V b_6389, V _a6386, V _a6387, V _a6388, V[] _rest6384) => {
IC[] _ic6391 = _ic;
return (((SEq(GetC(GetC(b_6389, "S", ref _ic6391[972]), "col", ref _ic6391[973]), F0_6357) && GtN(GetI(GetC(b_6389, "L", ref _ic6391[974]), 2), 40D)) && ((ToNum(GetI(GetC(b_6389, "L", ref _ic6391[975]), 1)) - ToNum(GetI(GetC(b_6389, "L", ref _ic6391[976]), 0))) < 40D)) ? V.True : V.False);
}, 1, "", true));
ab_6361 = InvokeC(B_6358, "find", ref _mc6382[546], Fn((V _arrowThis6399, int _argc6392, V b_6398, V _a6395, V _a6396, V _a6397, V[] _rest6393) => {
IC[] _ic6400 = _ic;
return (((SEq(GetC(GetC(b_6398, "S", ref _ic6400[977]), "col", ref _ic6400[978]), F0_6357) && LtN(GetI(GetC(b_6398, "L", ref _ic6400[979]), 2), 30D)) && ((ToNum(GetI(GetC(b_6398, "L", ref _ic6400[980]), 1)) - ToNum(GetI(GetC(b_6398, "L", ref _ic6400[981]), 0))) < 30D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(rl_6360)) {
PushC(@out_6359, ref _mc6382[547], Object_assign(Lit(ref _sh[378], _ln[378], ((V)("roll"))), rl_6360));
}
if (Truthy(ab_6361)) {
PushC(@out_6359, ref _mc6382[548], Object_assign(Lit(ref _sh[379], _ln[379], ((V)("arm"))), ab_6361));
}
return @out_6359;
return default;
}, 2, "", true);
rollTop_101 = Fn((V _arrowThis6410, int _argc6401, V rl_6407, V z_6408, V yw_6409, V _a6406, V[] _rest6402) => {
IC[] _ic6416 = _ic;
V L_6411 = default;
double x_6412 = 0;
double y_6413 = 0;
double c_6414 = 0;
double s_6415 = 0;
L_6411 = GetC(rl_6407, "L", ref _ic6416[982]);
x_6412 = (ToNum(Add(GetI(L_6411, 0), GetI(L_6411, 1))) / 2D);
y_6413 = (ToNum(GetI(L_6411, 3)) - 0.15);
c_6414 = FdLibm.Cos(ToNum((yw_6409 is var _t6417 && Truthy(_t6417) ? _t6417 : ((V)(0D)))));
s_6415 = FdLibm.Sin(ToNum((yw_6409 is var _t6418 && Truthy(_t6418) ? _t6418 : ((V)(0D)))));
return Lit(ref _sh[380], _ln[380], ((V)(x_6412)), ((V)(y_6413)), FnTup((V _arrowThis6428, int _argc6419, V a_6425, V b_6426, V yy_6427, V _a6424, V[] _rest6420) => {
return new Tup(((V)(((x_6412 + (ToNum(a_6425) * c_6414)) + (ToNum(b_6426) * s_6415)))), (yy_6427.IsNullish ? ((V)(y_6413)) : yy_6427), ((V)(((ToNum(z_6408) - (ToNum(a_6425) * s_6415)) + (ToNum(b_6426) * c_6414)))));
}, 3, "Pt", true));
return default;
}, 3, "", true);
velX_102 = Fn((V _arrowThis6438, int _argc6429, V o_6435, V P_6436, V li_6437, V _a6434, V[] _rest6430) => {
if (SEqN(li_6437, 1D)) {
Call(armThrow_89, V.Undef, o_6435, Call(chesRA_100, V.Undef, o_6435, P_6436), ((V)((-1D))), ((V)("#e2d3b8")), ((V)(1D)));
}
return default;
}, 3, "", true);
leaX_103 = Fn((V _arrowThis6448, int _argc6439, V o_6445, V P_6446, V li_6447, V _a6444, V[] _rest6440) => {
MC[] _mc6459 = _mc;
IC[] _ic6478 = _ic;
if (SEqN(li_6447, 1D)) {
V ab_6449 = default;
Call(armThrow_89, V.Undef, o_6445, Call(chesRA_100, V.Undef, o_6445, P_6446), ((V)((-1D))), ((V)("#8e2f2a")), ((V)(1D)));
ab_6449 = InvokeC(Call(chesRA_100, V.Undef, o_6445, P_6446), "find", ref _mc6459[549], Fn((V _arrowThis6457, int _argc6450, V b_6456, V _a6453, V _a6454, V _a6455, V[] _rest6451) => {
IC[] _ic6458 = _ic;
return (SEqS(GetC(b_6456, "r", ref _ic6458[983]), "arm") ? V.True : V.False);
}, 1, "", true));
}
if (SEqN(li_6447, 3D)) {
V rl_6460 = default;
V on_6461 = default;
V T_6462 = default;
V BK_6463 = default;
V PG_6464 = default;
V GD_6465 = default;
V GL_6466 = default;
V LN_6467 = default;
V yt_6468 = default;
rl_6460 = InvokeC(Call(chesRA_100, V.Undef, o_6445, P_6446), "find", ref _mc6459[550], Fn((V _arrowThis6476, int _argc6469, V b_6475, V _a6472, V _a6473, V _a6474, V[] _rest6470) => {
IC[] _ic6477 = _ic;
return (SEqS(GetC(b_6475, "r", ref _ic6477[984]), "roll") ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(rl_6460))) {
return default;
}
on_6461 = Call(glue_27, V.Undef, o_6445);
T_6462 = Call(rollTop_101, V.Undef, rl_6460, ((V)(8D)), ((V)((-0.3))));
BK_6463 = Call(box_13, V.Undef, GetC(T_6462, "x", ref _ic6478[985]), GetC(T_6462, "y", ref _ic6478[986]), ((V)(8D)), ((V)(11D)), ((V)(3.2)), ((V)(15D)), ((V)("#3a2418")), Lit(ref _sh[381], _ln[381], ((V)(0.6)), ((V)((-0.3))), ((V)("lea"))));
PG_6464 = Call(dec_24, V.Undef, ((V)("#f1e6cc")));
GD_6465 = Call(dec_24, V.Undef, ((V)("#e2b14a")), Lit(ref _sh[382], _ln[382], ((V)(1D))));
GL_6466 = Call(dec_24, V.Undef, ((V)("#2a2a2e")));
LN_6467 = Call(dec_24, V.Undef, ((V)("#cfe8f2")), Lit(ref _sh[383], _ln[383], ((V)(0.5))));
yt_6468 = Add(GetC(T_6462, "y", ref _ic6478[987]), ((V)(3.25)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc6459[554], Fn((V _arrowThis6486, int _argc6479, V sg_6485, V _a6482, V _a6483, V _a6484, V[] _rest6480) => {
return Call(rep_29, V.Undef, ((V)(2D)), Fn((V _arrowThis6494, int _argc6487, V k_6493, V _a6490, V _a6491, V _a6492, V[] _rest6488) => {
MC[] _mc6495 = _mc;
return InvokeC(GD_6465, "line", ref _mc6495[553], Arr(InvokeC(T_6462, "Pt", ref _mc6495[551], ((V)((-5.4))), ((V)((ToNum(sg_6485) * (5D - (ToNum(k_6493) * 1.2))))), yt_6468), InvokeC(T_6462, "Pt", ref _mc6495[552], ((V)(5.4)), ((V)((ToNum(sg_6485) * (5D - (ToNum(k_6493) * 1.2))))), yt_6468)), Y3_37, ((V)(0.3)));
}, 1, "", true));
}, 1, "", true));
Call(spot_25, V.Undef, GD_6465, InvokeC(T_6462, "Pt", ref _mc6459[555], ((V)(0D)), ((V)(0D)), yt_6468), Y3_37, ((V)(2D)), ((V)(2.4)), ((V)(0D)), ((V)(10D)));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))), "forEach", ref _mc6459[556], Fn((V _arrowThis6502, int _argc6496, V _a6498, V _a6499, V _a6500, V _a6501, V[] _rest6497) => {

return default;
}, 0, "", true));
InvokeC(Call(sides_51, V.Undef, BK_6463, ((V)(1D))), "forEach", ref _mc6459[557], Fn((V _arrowThis6510, int _argc6503, V F_6509, V _a6506, V _a6507, V _a6508, V[] _rest6504) => {
IC[] _ic6511 = _ic;
if (((System.Math.Abs(ToNum(GetI(GetC(F_6509, "n", ref _ic6511[988]), 1))) < 0.3) && GtN(InvokeSpread(GV("Math", ref _ic6511[991]), "hypot", new ArrBuilder().Spread(Call(sub_31, V.Undef, GetI(GetC(F_6509, "q", ref _ic6511[989]), 1), GetI(GetC(F_6509, "q", ref _ic6511[990]), 0))).V), 3D))) {
Call(hatch_45, V.Undef, PG_6464, F_6509, ((V)(0D)), ((V)(0.5)), ((V)(0.18)), Lit(ref _sh[384], _ln[384], ((V)(0.8))));
}
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-2.2))), ((V)(2.2))), "forEach", ref _mc6459[560], Fn((V _arrowThis6519, int _argc6512, V a_6518, V _a6515, V _a6516, V _a6517, V[] _rest6513) => {
MC[] _mc6521 = _mc;
V c0_6520 = default;
c0_6520 = InvokeC(T_6462, "Pt", ref _mc6521[558], Add(a_6518, ((V)(0.5))), ((V)((-2D))), Add(yt_6468, ((V)(0.1))));
Call(spot_25, V.Undef, LN_6467, c0_6520, Y3_37, ((V)(1.6)), ((V)(1.3)), ((V)(0D)), ((V)(12D)));
InvokeC(GL_6466, "line", ref _mc6521[559], Call(rep_29, V.Undef, ((V)(13D)), FnTup((V _arrowThis6529, int _argc6522, V i_6528, V _a6525, V _a6526, V _a6527, V[] _rest6523) => {
double t_6530 = 0;
t_6530 = (((ToNum(i_6528) / 12D) * 2D) * PI_22);
return CallT(add_30, V.Undef, c0_6520, Arr(((V)((FdLibm.Cos(t_6530) * 1.7))), ((V)(0D)), ((V)((FdLibm.Sin(t_6530) * 1.4)))));
return default;
}, 1, "", true)), Y3_37, ((V)(0.3)));
return default;
}, 1, "", true));
InvokeC(GL_6466, "line", ref _mc6459[563], Arr(InvokeC(T_6462, "Pt", ref _mc6459[561], ((V)((-0.6))), ((V)((-2D))), Add(yt_6468, ((V)(0.1)))), InvokeC(T_6462, "Pt", ref _mc6459[562], ((V)(0.6)), ((V)((-2D))), Add(yt_6468, ((V)(0.1))))), Y3_37, ((V)(0.25)));
InvokeC(GL_6466, "line", ref _mc6459[566], Arr(InvokeC(T_6462, "Pt", ref _mc6459[564], ((V)((-3.8))), ((V)((-2D))), Add(yt_6468, ((V)(0.1)))), InvokeC(T_6462, "Pt", ref _mc6459[565], ((V)((-4.6))), ((V)(4D)), Add(yt_6468, ((V)(0.1))))), Y3_37, ((V)(0.22)));
InvokeC(GL_6466, "line", ref _mc6459[569], Arr(InvokeC(T_6462, "Pt", ref _mc6459[567], ((V)(4.4)), ((V)((-2D))), Add(yt_6468, ((V)(0.1)))), InvokeC(T_6462, "Pt", ref _mc6459[568], ((V)(5.2)), ((V)(4D)), Add(yt_6468, ((V)(0.1))))), Y3_37, ((V)(0.22)));
Call(on_6461, V.Undef, GetC(rl_6460, "S", ref _ic6478[992]), Arr(BK_6463));
Call(on_6461, V.Undef, BK_6463, Arr(PG_6464, GD_6465, LN_6467, GL_6466));
}
return default;
}, 3, "", true);
bouX_104 = Fn((V _arrowThis6540, int _argc6531, V o_6537, V P_6538, V li_6539, V _a6536, V[] _rest6532) => {
MC[] _mc6562 = _mc;
IC[] _ic6563 = _ic;
if (SEqN(li_6539, 1D)) {
Call(armThrow_89, V.Undef, o_6537, Call(chesRA_100, V.Undef, o_6537, P_6538), ((V)((-1D))), ((V)("#f4efe4")), ((V)("fur")));
}
if (SEqN(li_6539, 3D)) {
V rl_6541 = default;
V on_6542 = default;
V T_6543 = default;
V TR_6544 = default;
V CA_6545 = default;
V MB_6546 = default;
V PO_6547 = default;
V FL_6548 = default;
V FC_6549 = default;
V WK_6550 = default;
V MS_6551 = default;
V top_6552 = default;
rl_6541 = InvokeC(Call(chesRA_100, V.Undef, o_6537, P_6538), "find", ref _mc6562[570], Fn((V _arrowThis6560, int _argc6553, V b_6559, V _a6556, V _a6557, V _a6558, V[] _rest6554) => {
IC[] _ic6561 = _ic;
return (SEqS(GetC(b_6559, "r", ref _ic6561[993]), "roll") ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(rl_6541))) {
return default;
}
on_6542 = Call(glue_27, V.Undef, o_6537);
T_6543 = Call(rollTop_101, V.Undef, rl_6541, ((V)(10D)), ((V)(0.2)));
TR_6544 = Call(box_13, V.Undef, GetC(T_6543, "x", ref _ic6563[994]), GetC(T_6543, "y", ref _ic6563[995]), ((V)(10D)), ((V)(12D)), ((V)(1.4)), ((V)(16D)), ((V)("#e3d6bf")), Lit(ref _sh[385], _ln[385], ((V)(1.5)), ((V)(0.2)), ((V)("stone"))));
CA_6545 = Call(cyl_14, V.Undef, ((V)((ToNum(GetC(T_6543, "x", ref _ic6563[996])) - 1.5))), Add(GetC(T_6543, "y", ref _ic6563[997]), ((V)(1.4))), ((V)(7D)), ((V)(2.6)), ((V)(4.6)), ((V)("#f7f2e8")), Lit(ref _sh[386], _ln[386], ((V)(12D)), ((V)("cer"))));
MB_6546 = Call(box_13, V.Undef, Add(GetC(T_6543, "x", ref _ic6563[998]), ((V)(2.2))), Add(GetC(T_6543, "y", ref _ic6563[999]), ((V)(1.4))), ((V)(13D)), ((V)(3.4)), ((V)(1.2)), ((V)(5D)), ((V)("#2a2a2e")), Lit(ref _sh[387], _ln[387], ((V)(0.4)), ((V)(0.5))));
PO_6547 = Call(dec_24, V.Undef, ((V)("#b8a888")), Lit(ref _sh[388], _ln[388], ((V)(0.6))));
FL_6548 = Call(dec_24, V.Undef, ((V)("#ffcf7a")), Lit(ref _sh[389], _ln[389], ((V)(1D))));
FC_6549 = Call(dec_24, V.Undef, ((V)("#fff4d0")), Lit(ref _sh[390], _ln[390], ((V)(1D))));
WK_6550 = Call(dec_24, V.Undef, ((V)("#3a2a1c")));
MS_6551 = Call(dec_24, V.Undef, ((V)("#c9a35a")));
InvokeC(Call(caps_50, V.Undef, TR_6544, ((V)(2D))), "forEach", ref _mc6562[571], Fn((V _arrowThis6571, int _argc6564, V F_6570, V _a6567, V _a6568, V _a6569, V[] _rest6565) => {
return Call(fleck_83, V.Undef, PO_6547, PO_6547, F_6570, Call(R0_28, V.Undef, ((V)("tr25"))), ((V)(0.25)), ((V)(0.3)));
}, 1, "", true));
top_6552 = Add(GetC(T_6543, "y", ref _ic6563[1000]), ((V)(6.05)));
Call(spot_25, V.Undef, WK_6550, Arr(((V)((ToNum(GetC(T_6543, "x", ref _ic6563[1001])) - 1.5))), top_6552, ((V)(7D))), Y3_37, ((V)(0.25)), ((V)(0.25)), ((V)(0D)), ((V)(5D)));
InvokeC(FL_6548, "poly", ref _mc6562[572], Call(rep_29, V.Undef, ((V)(10D)), FnTup((V _arrowThis6579, int _argc6572, V i_6578, V _a6575, V _a6576, V _a6577, V[] _rest6573) => {
IC[] _ic6581 = _ic;
double a_6580 = 0;
a_6580 = (((ToNum(i_6578) / 10D) * 2D) * PI_22);
return new Tup(((V)(((ToNum(GetC(T_6543, "x", ref _ic6581[1002])) - 1.5) + (FdLibm.Sin(a_6580) * 0.8)))), ((V)(((ToNum(Add(top_6552, ((V)(1.6)))) - (FdLibm.Cos(a_6580) * 1.6)) + ((FdLibm.Cos(a_6580) < 0D) ? ((-FdLibm.Cos(a_6580)) * 1.2) : 0D)))), ((V)(7.3)));
return default;
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(spot_25, V.Undef, FC_6549, Arr(((V)((ToNum(GetC(T_6543, "x", ref _ic6563[1003])) - 1.5))), Add(top_6552, ((V)(0.9))), ((V)(7.35))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.4)), ((V)(0.7)), ((V)(0D)), ((V)(8D)));
InvokeC(MS_6551, "line", ref _mc6562[573], Arr(Arr(Add(GetC(T_6543, "x", ref _ic6563[1004]), ((V)(1.2))), Add(GetC(T_6543, "y", ref _ic6563[1005]), ((V)(2.65))), ((V)(12D))), Arr(Add(GetC(T_6543, "x", ref _ic6563[1006]), ((V)(3.4))), Add(GetC(T_6543, "y", ref _ic6563[1007]), ((V)(2.65))), ((V)(14D)))), Y3_37, ((V)(0.6)));
Call(on_6542, V.Undef, GetC(rl_6541, "S", ref _ic6563[1008]), Arr(TR_6544));
Call(on_6542, V.Undef, TR_6544, Arr(PO_6547, CA_6545, MB_6546));
Call(on_6542, V.Undef, CA_6545, Arr(WK_6550, FL_6548, FC_6549));
Call(on_6542, V.Undef, MB_6546, Arr(MS_6551));
}
return default;
}, 3, "", true);
chesX_105 = Fn((V _arrowThis6590, int _argc6582, V lf_6588, V xf_6589, V _a6586, V _a6587, V[] _rest6583) => {
return Fn((V _arrowThis6600, int _argc6591, V o_6597, V P_6598, V li_6599, V _a6596, V[] _rest6592) => {
Call(lf_6588, V.Undef, o_6597, P_6598, li_6599);
Call(xf_6589, V.Undef, o_6597, P_6598, li_6599);
return default;
}, 3, "", true);
}, 2, "", true);
SetC(N_21, "chester25V2", Fn((V _arrowThis6608, int _argc6601, V S_6607, V _a6604, V _a6605, V _a6606, V[] _rest6602) => {
return Call(chesWrap_68, V.Undef, S_6607, Call(chesX_105, V.Undef, velTex_94, velX_102), leaBase_71);
}, 1, "", true), ref _ic115[1009]);
SetC(N_21, "chester25L2", Fn((V _arrowThis6616, int _argc6609, V S_6615, V _a6612, V _a6613, V _a6614, V[] _rest6610) => {
return Call(chesWrap_68, V.Undef, S_6615, Call(chesX_105, V.Undef, leaTex_70, leaX_103), leaBase_71);
}, 1, "", true), ref _ic115[1010]);
SetC(N_21, "chester25B2", Fn((V _arrowThis6624, int _argc6617, V S_6623, V _a6620, V _a6621, V _a6622, V[] _rest6618) => {
return Call(chesWrap_68, V.Undef, S_6623, Call(chesX_105, V.Undef, bouTex_72, bouX_104), bouBase_73);
}, 1, "", true), ref _ic115[1011]);
AL62_106 = Arr(((V)("#fbe8c8")), ((V)("#f7dcb6")), ((V)("#fdeed6")));
SetC(N_21, "alab25b", Call(texWrap_78, V.Undef, ((V)("alab24")), ((V)("ala")), NewObj(0).V, Fn((V _arrowThis6633, int _argc6625, V o_6631, V P_6632, V _a6629, V _a6630, V[] _rest6626) => {
MC[] _mc6698 = _mc;
IC[] _ic6741 = _ic;
V on_6634 = default;
V R_6635 = default;
V @base_6636 = default;
on_6634 = Call(glue_27, V.Undef, o_6631);
R_6635 = Call(R0_28, V.Undef, ((V)("al25b")));
InvokeC(InvokeC(o_6631, "filter", ref _mc6698[578], Fn((V _arrowThis6692, int _argc6685, V S_6691, V _a6688, V _a6689, V _a6690, V[] _rest6686) => {
MC[] _mc6696 = _mc;
IC[] _ic6693 = _ic;
return (((S_6691 is var _t6694 && !Truthy(_t6694) ? _t6694 : GetC(S_6691, "pts", ref _ic6693[1015])) is var _t6695 && !Truthy(_t6695) ? _t6695 : (!(Truthy(GetC(S_6691, "par", ref _ic6693[1016]))) ? V.True : V.False)) is var _t6697 && !Truthy(_t6697) ? _t6697 : InvokeC(AL62_106, "includes", ref _mc6696[577], GetC(S_6691, "col", ref _ic6693[1017])));
}, 1, "", true)), "forEach", ref _mc6698[579], Fn((V _arrowThis6645, int _argc6637, V S_6643, V i_6644, V _a6641, V _a6642, V[] _rest6638) => {
MC[] _mc6672 = _mc;
IC[] _ic6671 = _ic;
V VA_6646 = default;
V VW_6647 = default;
V CK_6648 = default;
V CL_6649 = default;
V GC_6650 = default;
VA_6646 = Call(dec_24, V.Undef, ((V)("#d9a066")), Lit(ref _sh[391], _ln[391], ((V)(0.55))));
VW_6647 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[392], _ln[392], ((V)(0.6))));
CK_6648 = Call(dec_24, V.Undef, ((V)("#c4a47c")), Lit(ref _sh[393], _ln[393], ((V)(0.45))));
CL_6649 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[394], _ln[394], ((V)(0.45))));
GC_6650 = Call(dec_24, V.Undef, ((V)("#ffd9a0")), Lit(ref _sh[395], _ln[395], ((V)(1D)), ((V)(0.35))));
InvokeC(GetC(S_6643, "faces", ref _ic6671[1012]), "forEach", ref _mc6672[574], Fn((V _arrowThis6658, int _argc6651, V F_6657, V _a6654, V _a6655, V _a6656, V[] _rest6652) => {
if (!(Truthy(Call(bigF_82, V.Undef, F_6657, ((V)(4D)))))) {
return default;
}
Call(hatch_45, V.Undef, VA_6646, F_6657, ((V)((0.35 + (ToNum(i_6644) * 0.4)))), ((V)(6.5)), ((V)(0.32)), Lit(ref _sh[396], _ln[396], ((V)(0.97)), ((V)((ToNum(i_6644) * 1.7)))));
Call(hatch_45, V.Undef, VW_6647, F_6657, ((V)(((-0.5) + (ToNum(i_6644) * 0.3)))), ((V)(9D)), ((V)(0.42)), Lit(ref _sh[397], _ln[397], ((V)(0.97)), ((V)((ToNum(i_6644) * 2.3)))));
Call(fleck_83, V.Undef, CL_6649, CL_6649, F_6657, R_6635, ((V)(0.03)), ((V)(0.9)));
if (LtN(Call(R_6635, V.Undef), 0.12)) {
Call(wavy_46, V.Undef, CK_6648, F_6657, FnTup((V _arrowThis6667, int _argc6659, V t_6665, V G_6666, V _a6663, V _a6664, V[] _rest6660) => {
V W_6668 = default;
V H_6669 = default;
{ Tup _t6670 = CallT(WH2_84, V.Undef, G_6666).Listed();
W_6668 = _t6670.Get(0);
H_6669 = _t6670.Get(1);
}
return new Tup(((V)((((-ToNum(W_6668)) * 0.4) + ((ToNum(W_6668) * 0.8) * ToNum(t_6665))))), ((V)((((ToNum(Call(R_6635, V.Undef)) - 0.5) * 0.4) + (FdLibm.Sin((ToNum(t_6665) * 9D)) * 0.5)))));
return default;
}, 2, "", true), ((V)(10D)), ((V)(0.18)));
}
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, S_6643, ((V)(2D))), "forEach", ref _mc6672[576], Fn((V _arrowThis6680, int _argc6673, V F_6679, V _a6676, V _a6677, V _a6678, V[] _rest6674) => {
MC[] _mc6684 = _mc;
IC[] _ic6681 = _ic;
if (Truthy(((GtN(GetI(GetC(F_6679, "n", ref _ic6681[1013]), 2), 0.6) ? V.True : V.False) is var _t6682 && !Truthy(_t6682) ? _t6682 : Call(bigF_82, V.Undef, F_6679, ((V)(20D)))))) {
V G_6683 = default;
G_6683 = Call(fr2_39, V.Undef, F_6679);
Call(spot_25, V.Undef, GC_6650, InvokeC(G_6683, "at", ref _mc6684[575], ((V)(0D)), ((V)(0D))), GetC(G_6683, "n", ref _ic6681[1014]), ((V)(2.2)), ((V)(3D)), ((V)(0D)), ((V)(10D)));
}
return default;
}, 1, "", true));
Call(on_6634, V.Undef, S_6643, Arr(GC_6650, VA_6646, VW_6647, CL_6649, CK_6648));
return default;
}, 2, "", true));
@base_6636 = GetI(InvokeC(InvokeC(InvokeC(o_6631, "filter", ref _mc6698[580], Fn((V _arrowThis6724, int _argc6717, V S_6723, V _a6720, V _a6721, V _a6722, V[] _rest6718) => {
IC[] _ic6725 = _ic;
return (((S_6723 is var _t6726 && !Truthy(_t6726) ? _t6726 : GetC(S_6723, "pts", ref _ic6725[1022])) is var _t6727 && !Truthy(_t6727) ? _t6727 : (!(Truthy(GetC(S_6723, "par", ref _ic6725[1023]))) ? V.True : V.False)) is var _t6728 && !Truthy(_t6728) ? _t6728 : (SEqS(GetC(S_6723, "mat", ref _ic6725[1024]), "metal") ? V.True : V.False));
}, 1, "", true)), "map", ref _mc6698[581], Fn((V _arrowThis6716, int _argc6709, V S_6715, V _a6712, V _a6713, V _a6714, V[] _rest6710) => {
return Lit(ref _sh[398], _ln[398], S_6715, Call(bbS_38, V.Undef, S_6715));
}, 1, "", true)), "sort", ref _mc6698[582], Fn((V _arrowThis6707, int _argc6699, V a_6705, V b_6706, V _a6703, V _a6704, V[] _rest6700) => {
IC[] _ic6708 = _ic;
return ((V)(((ToNum(GetI(GetC(b_6706, "L", ref _ic6708[1018]), 1)) - ToNum(GetI(GetC(b_6706, "L", ref _ic6708[1019]), 0))) - (ToNum(GetI(GetC(a_6705, "L", ref _ic6708[1020]), 1)) - ToNum(GetI(GetC(a_6705, "L", ref _ic6708[1021]), 0))))));
}, 2, "", true)), 0);
if (Truthy(@base_6636)) {
V PT_6729 = default;
V CH_6730 = default;
V L_6731 = default;
double r_6732 = 0;
double cx_6733 = 0;
double cz_6734 = 0;
V CD_6735 = default;
V DM_6736 = default;
V DK_6737 = default;
double a0_6738 = 0;
V p0_6739 = default;
V dm_6740 = default;
PT_6729 = Call(dec_24, V.Undef, ((V)("#5f8a72")), Lit(ref _sh[399], _ln[399], ((V)(0.35))));
CH_6730 = Call(dec_24, V.Undef, ((V)("#4a321e")), Lit(ref _sh[400], _ln[400], ((V)(0.5))));
L_6731 = GetC(@base_6636, "L", ref _ic6741[1025]);
r_6732 = ((ToNum(GetI(L_6731, 1)) - ToNum(GetI(L_6731, 0))) / 2D);
cx_6733 = (ToNum(Add(GetI(L_6731, 0), GetI(L_6731, 1))) / 2D);
cz_6734 = (ToNum(Add(GetI(L_6731, 4), GetI(L_6731, 5))) / 2D);
InvokeC(GetC(GetC(@base_6636, "S", ref _ic6741[1026]), "faces", ref _ic6741[1027]), "forEach", ref _mc6698[583], Fn((V _arrowThis6749, int _argc6742, V F_6748, V _a6745, V _a6746, V _a6747, V[] _rest6743) => {
if (Truthy(Call(bigF_82, V.Undef, F_6748, ((V)(3D))))) {
Call(fleck_83, V.Undef, PT_6729, PT_6729, F_6748, R_6635, ((V)(0.12)), ((V)(0.45)));
}
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(28D)), Fn((V _arrowThis6757, int _argc6750, V i_6756, V _a6753, V _a6754, V _a6755, V[] _rest6751) => {
MC[] _mc6765 = _mc;
double a_6758 = 0;
V p_6759 = default;
V n_6760 = default;
a_6758 = (((ToNum(i_6756) / 28D) * 2D) * PI_22);
{ V _t6761 = Call(cylPt_98, V.Undef, ((V)(cx_6733)), ((V)(cz_6734)), ((V)((r_6732 - 0.2))), ((V)(a_6758)), ((V)((ToNum(Add(GetI(L_6731, 2), GetI(L_6731, 3))) / 2D))));
{ V _t6762 = ListOf(_t6761);
{ V _t6763 = GetIdx(_t6762, 0D);
p_6759 = _t6763; }
{ V _t6764 = GetIdx(_t6762, 1D);
n_6760 = _t6764; }
} }
InvokeC(CH_6730, "line", ref _mc6765[584], Arr(Call(add_30, V.Undef, p_6759, Arr(((V)(0D)), ((V)((-0.8))), ((V)(0D)))), Call(add_30, V.Undef, p_6759, Arr(((V)(0D)), ((V)(0.8)), ((V)(0D))))), n_6760, ((V)(0.2)));
return default;
}, 1, "", true));
CD_6735 = Call(dec_24, V.Undef, ((V)("#2a2a2e")));
DM_6736 = Call(dec_24, V.Undef, ((V)("#f4f2ee")));
DK_6737 = Call(dec_24, V.Undef, ((V)("#9aa1a6")));
a0_6738 = (PI_22 * 0.25);
{ V _t6766 = Call(cylPt_98, V.Undef, ((V)(cx_6733)), ((V)(cz_6734)), ((V)(r_6732)), ((V)(a0_6738)), Add(GetI(L_6731, 2), ((V)(0.6))));
{ V _t6767 = ListOf(_t6766);
{ V _t6768 = GetIdx(_t6767, 0D);
p0_6739 = _t6768; }
} }
InvokeC(CD_6735, "line", ref _mc6698[585], Arr(p0_6739, Call(add_30, V.Undef, p0_6739, Arr(((V)(3D)), ((V)((-0.55))), ((V)(3D)))), Call(add_30, V.Undef, p0_6739, Arr(((V)(9D)), ((V)((-0.55))), ((V)(6D)))), Call(add_30, V.Undef, p0_6739, Arr(((V)(14D)), ((V)((-0.55))), ((V)(12D))))), Y3_37, ((V)(0.6)));
dm_6740 = Call(add_30, V.Undef, p0_6739, Arr(((V)(9D)), ((V)((-0.5))), ((V)(6D))));
InvokeC(DM_6736, "poly", ref _mc6698[586], Arr(Call(add_30, V.Undef, dm_6740, Arr(((V)((-1.6))), ((V)(0D)), ((V)((-1D))))), Call(add_30, V.Undef, dm_6740, Arr(((V)(1.6)), ((V)(0D)), ((V)((-1D))))), Call(add_30, V.Undef, dm_6740, Arr(((V)(1.6)), ((V)(0D)), ((V)(1.4)))), Call(add_30, V.Undef, dm_6740, Arr(((V)((-1.6))), ((V)(0D)), ((V)(1.4))))), Y3_37);
Call(spot_25, V.Undef, DK_6737, Call(add_30, V.Undef, dm_6740, Arr(((V)(0D)), ((V)(0.05)), ((V)(0.2)))), Y3_37, ((V)(0.7)), ((V)(0.7)), ((V)(0D)), ((V)(8D)));
Call(on_6634, V.Undef, GetC(@base_6636, "S", ref _ic6741[1028]), Arr(PT_6729, CH_6730, CD_6735, DM_6736, DK_6737));
}
return default;
}, 2, "", true)), ref _ic115[1029]);
SetC(N_21, "spool25", Call(texWrap_78, V.Undef, ((V)("spool22")), ((V)("spl")), NewObj(0).V, Fn((V _arrowThis6777, int _argc6769, V o_6775, V P_6776, V _a6773, V _a6774, V[] _rest6770) => {
MC[] _mc6827 = _mc;
IC[] _ic6896 = _ic;
V on_6778 = default;
V R_6779 = default;
V B_6780 = default;
V discs_6781 = default;
V top_6782 = default;
V TY_6783 = default;
V RS_6784 = default;
V SPL_6785 = default;
V CN_6786 = default;
V SO_6787 = default;
V LB_6788 = default;
V LW_6789 = default;
V RB_6790 = default;
V SU_6791 = default;
V NP_6792 = default;
V NT_6793 = default;
V NH_6794 = default;
V CS_6795 = default;
on_6778 = Call(glue_27, V.Undef, o_6775);
R_6779 = Call(R0_28, V.Undef, ((V)("sp25b")));
{
V mg_6796 = default;
mg_6796 = InvokeC(InvokeC(InvokeC(o_6775, "filter", ref _mc6827[587], Fn((V _arrowThis6822, int _argc6815, V S_6821, V _a6818, V _a6819, V _a6820, V[] _rest6816) => {
IC[] _ic6823 = _ic;
return (((S_6821 is var _t6824 && !Truthy(_t6824) ? _t6824 : GetC(S_6821, "pts", ref _ic6823[1038])) is var _t6825 && !Truthy(_t6825) ? _t6825 : (!(Truthy(GetC(S_6821, "par", ref _ic6823[1039]))) ? V.True : V.False)) is var _t6826 && !Truthy(_t6826) ? _t6826 : (SEqS(GetC(S_6821, "col", ref _ic6823[1040]), "#3f7fc8") ? V.True : V.False));
}, 1, "", true)), "map", ref _mc6827[588], Fn((V _arrowThis6814, int _argc6807, V S_6813, V _a6810, V _a6811, V _a6812, V[] _rest6808) => {
return Lit(ref _sh[401], _ln[401], S_6813, Call(bbS_38, V.Undef, S_6813));
}, 1, "", true)), "sort", ref _mc6827[589], Fn((V _arrowThis6805, int _argc6797, V a_6803, V b_6804, V _a6801, V _a6802, V[] _rest6798) => {
IC[] _ic6806 = _ic;
return ((V)((((ToNum(GetI(GetC(b_6804, "L", ref _ic6806[1030]), 1)) - ToNum(GetI(GetC(b_6804, "L", ref _ic6806[1031]), 0))) * (ToNum(GetI(GetC(b_6804, "L", ref _ic6806[1032]), 3)) - ToNum(GetI(GetC(b_6804, "L", ref _ic6806[1033]), 2)))) - ((ToNum(GetI(GetC(a_6803, "L", ref _ic6806[1034]), 1)) - ToNum(GetI(GetC(a_6803, "L", ref _ic6806[1035]), 0))) * (ToNum(GetI(GetC(a_6803, "L", ref _ic6806[1036]), 3)) - ToNum(GetI(GetC(a_6803, "L", ref _ic6806[1037]), 2)))))));
}, 2, "", true));
InvokeC(InvokeC(mg_6796, "slice", ref _mc6827[590], ((V)(1D))), "forEach", ref _mc6827[591], Fn((V _arrowThis6835, int _argc6828, V b_6834, V _a6831, V _a6832, V _a6833, V[] _rest6829) => {
IC[] _ic6836 = _ic;
SetC(GetC(b_6834, "S", ref _ic6836[1042]), "par", GetC(GetI(mg_6796, 0), "S", ref _ic6836[1041]), ref _ic6836[1043]);
return default;
}, 1, "", true));
}
B_6780 = InvokeC(InvokeC(o_6775, "filter", ref _mc6827[592], Fn((V _arrowThis6852, int _argc6845, V S_6851, V _a6848, V _a6849, V _a6850, V[] _rest6846) => {
IC[] _ic6853 = _ic;
return ((S_6851 is var _t6854 && !Truthy(_t6854) ? _t6854 : GetC(S_6851, "pts", ref _ic6853[1044])) is var _t6855 && !Truthy(_t6855) ? _t6855 : (!(Truthy(GetC(S_6851, "par", ref _ic6853[1045]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _mc6827[593], Fn((V _arrowThis6844, int _argc6837, V S_6843, V _a6840, V _a6841, V _a6842, V[] _rest6838) => {
return Lit(ref _sh[402], _ln[402], S_6843, Call(bbS_38, V.Undef, S_6843));
}, 1, "", true));
discs_6781 = InvokeC(InvokeC(B_6780, "filter", ref _mc6827[594], Fn((V _arrowThis6873, int _argc6866, V b_6872, V _a6869, V _a6870, V _a6871, V[] _rest6867) => {
IC[] _ic6874 = _ic;
return (((ToNum(GetI(GetC(b_6872, "L", ref _ic6874[1048]), 1)) - ToNum(GetI(GetC(b_6872, "L", ref _ic6874[1049]), 0))) > 80D) ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc6827[595], Fn((V _arrowThis6864, int _argc6856, V a_6862, V b_6863, V _a6860, V _a6861, V[] _rest6857) => {
IC[] _ic6865 = _ic;
return ((V)((ToNum(GetI(GetC(b_6863, "L", ref _ic6865[1046]), 3)) - ToNum(GetI(GetC(a_6862, "L", ref _ic6865[1047]), 3)))));
}, 2, "", true));
top_6782 = GetI(discs_6781, 0);
if (!(Truthy(top_6782))) {
return default;
}
InvokeC(discs_6781, "forEach", ref _mc6827[597], Fn((V _arrowThis6883, int _argc6875, V _a6877, V _a6878, V _a6879, V _a6880, V[] _rest6876) => {
MC[] _mc6895 = _mc;
V PL_6884 = default;
V PH_6885 = default;
V S_6882 = default;
if (_a6877.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a6877));
{ V _t6881 = Get(_a6877, "S");
S_6882 = _t6881; }
PL_6884 = Call(dec_24, V.Undef, ((V)("#8a6438")), Lit(ref _sh[403], _ln[403], ((V)(0.45))));
PH_6885 = Call(dec_24, V.Undef, ((V)("#f0d29e")), Lit(ref _sh[404], _ln[404], ((V)(0.35))));
InvokeC(Call(sides_51, V.Undef, S_6882, ((V)(1D))), "forEach", ref _mc6895[596], Fn((V _arrowThis6893, int _argc6886, V F_6892, V _a6889, V _a6890, V _a6891, V[] _rest6887) => {
IC[] _ic6894 = _ic;
if ((System.Math.Abs(ToNum(GetI(GetC(F_6892, "n", ref _ic6894[1050]), 1))) < 0.4)) {
Call(hatch_45, V.Undef, Arr(PL_6884, PH_6885), F_6892, ((V)(0D)), ((V)(0.9)), ((V)(0.16)), Lit(ref _sh[405], _ln[405], ((V)(0.99))));
}
return default;
}, 1, "", true));
Call(on_6778, V.Undef, S_6882, Arr(PL_6884, PH_6885));
return default;
}, 1, "", true));
TY_6783 = GetI(GetC(top_6782, "L", ref _ic6896[1051]), 3);
RS_6784 = Call(dec_24, V.Undef, ((V)("#8a4a22")), Lit(ref _sh[406], _ln[406], ((V)(0.35))));
SPL_6785 = Call(dec_24, V.Undef, ((V)("#f4dcae")), Lit(ref _sh[407], _ln[407], ((V)(0.75))));
InvokeC(InvokeC(o_6775, "filter", ref _mc6827[598], Fn((V _arrowThis6913, int _argc6906, V S_6912, V _a6909, V _a6910, V _a6911, V[] _rest6907) => {
IC[] _ic6914 = _ic;
return ((S_6912 is var _t6915 && !Truthy(_t6915) ? _t6915 : (SEqS(GetC(S_6912, "mat", ref _ic6914[1052]), "metal") ? V.True : V.False)) is var _t6916 && !Truthy(_t6916) ? _t6916 : GetC(S_6912, "pts", ref _ic6914[1053]));
}, 1, "", true)), "forEach", ref _mc6827[599], Fn((V _arrowThis6904, int _argc6897, V S_6903, V _a6900, V _a6901, V _a6902, V[] _rest6898) => {
Tup L_6905 = default;
L_6905 = CallT(bbS_38, V.Undef, S_6903);
if (((System.Math.Abs((ToNum(L_6905.Get(3)) - ToNum(TY_6783))) < 2.5) && ((ToNum(L_6905.Get(1)) - ToNum(L_6905.Get(0))) < 5D))) {
Call(spot_25, V.Undef, RS_6784, Arr(((V)(((ToNum(Add(L_6905.Get(0), L_6905.Get(1))) / 2D) + 0.6))), Add(TY_6783, ((V)(0.06))), ((V)(((ToNum(Add(L_6905.Get(4), L_6905.Get(5))) / 2D) + 0.5)))), Y3_37, ((V)(2.1)), ((V)(1.6)), ((V)(0.4)), ((V)(10D)));
}
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis6923, int _argc6917, V _a6919, V _a6920, V _a6921, V _a6922, V[] _rest6918) => {
MC[] _mc6932 = _mc;
double a_6924 = 0;
double r_6925 = 0;
V p_6926 = default;
V n_6927 = default;
a_6924 = ((ToNum(Call(R_6779, V.Undef)) * 2D) * PI_22);
r_6925 = 44.6;
{ V _t6928 = Call(cylPt_98, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(r_6925)), ((V)(a_6924)), ((V)((ToNum(TY_6783) - 1.5))));
{ V _t6929 = ListOf(_t6928);
{ V _t6930 = GetIdx(_t6929, 0D);
p_6926 = _t6930; }
{ V _t6931 = GetIdx(_t6929, 1D);
n_6927 = _t6931; }
} }
InvokeC(SPL_6785, "line", ref _mc6932[600], Arr(p_6926, Call(add_30, V.Undef, p_6926, Arr(((V)(((-FdLibm.Sin(a_6924)) * 2.2))), ((V)(0.3)), ((V)((FdLibm.Cos(a_6924) * 2.2)))))), n_6927, ((V)(0.3)));
return default;
}, 0, "", true));
CN_6786 = Call(cyl_14, V.Undef, ((V)((-20D))), TY_6783, ((V)((-14D))), ((V)(4.2)), ((V)(8D)), ((V)("#b9bec4")), Lit(ref _sh[408], _ln[408], ((V)(14D)), ((V)("metal"))));
SO_6787 = Call(dec_24, V.Undef, ((V)("#4a3426")));
LB_6788 = Call(dec_24, V.Undef, ((V)("#d9483b")));
LW_6789 = Call(dec_24, V.Undef, ((V)("#f4ead2")));
RB_6790 = Call(dec_24, V.Undef, ((V)("#8a8f94")), Lit(ref _sh[409], _ln[409], ((V)(0.6))));
Call(spot_25, V.Undef, SO_6787, Arr(((V)((-20D))), Add(TY_6783, ((V)(8.06))), ((V)((-14D)))), Y3_37, ((V)(3.8)), ((V)(3.8)), ((V)(0D)), ((V)(12D)));
Call(rep_29, V.Undef, ((V)(14D)), Fn((V _arrowThis6940, int _argc6933, V i_6939, V _a6936, V _a6937, V _a6938, V[] _rest6934) => {
MC[] _mc6942 = _mc;
double a_6941 = 0;
a_6941 = (((ToNum(i_6939) / 14D) * 2D) * PI_22);
InvokeC(LB_6788, "line", ref _mc6942[601], Arr(Arr(((V)(((-20D) + (FdLibm.Cos(a_6941) * 4.26)))), Add(TY_6783, ((V)(2.4))), ((V)(((-14D) + (FdLibm.Sin(a_6941) * 4.26))))), Arr(((V)(((-20D) + (FdLibm.Cos((a_6941 + ((2D * PI_22) / 14D))) * 4.26)))), Add(TY_6783, ((V)(2.4))), ((V)(((-14D) + (FdLibm.Sin((a_6941 + ((2D * PI_22) / 14D))) * 4.26)))))), Arr(((V)(FdLibm.Cos(a_6941))), ((V)(0D)), ((V)(FdLibm.Sin(a_6941)))), ((V)(3.2)));
return default;
}, 1, "", true));
Call(ringD_99, V.Undef, LW_6789, ((V)((-20D))), ((V)((-14D))), ((V)(4.24)), Add(TY_6783, ((V)(2.6))), ((V)(0.6)), ((V)(16D)), ((V)((PI_22 * 0.25))), ((V)((PI_22 * 0.75))));
InvokeC(Arr(((V)(1D)), ((V)(7.4))), "forEach", ref _mc6827[602], Fn((V _arrowThis6950, int _argc6943, V y_6949, V _a6946, V _a6947, V _a6948, V[] _rest6944) => {
return Call(ringD_99, V.Undef, RB_6790, ((V)((-20D))), ((V)((-14D))), ((V)(4.24)), Add(TY_6783, y_6949), ((V)(0.3)), ((V)(20D)));
}, 1, "", true));
SU_6791 = InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(2.6)), ((V)("#6f9a6a"))), Arr(((V)((-1.8))), ((V)(1.2)), ((V)(1.8)), ((V)("#86b07a"))), Arr(((V)(1.9)), ((V)((-1D))), ((V)(1.7)), ((V)("#5f8a5a"))), Arr(((V)(0.6)), ((V)(2D)), ((V)(1.4)), ((V)("#9ac08a")))), "map", ref _mc6827[603], Fn((V _arrowThis6966, int _argc6951, V _a6953, V _a6954, V _a6955, V _a6956, V[] _rest6952) => {
V dx_6959 = default;
V dz_6961 = default;
V r_6963 = default;
V c_6965 = default;
{ V _t6957 = ListOf(_a6953);
{ V _t6958 = GetIdx(_t6957, 0D);
dx_6959 = _t6958; }
{ V _t6960 = GetIdx(_t6957, 1D);
dz_6961 = _t6960; }
{ V _t6962 = GetIdx(_t6957, 2D);
r_6963 = _t6962; }
{ V _t6964 = GetIdx(_t6957, 3D);
c_6965 = _t6964; }
}
return Call(ball_12, V.Undef, Add(((V)((-20D))), dx_6959), Add(TY_6783, ((V)(7.8))), Add(((V)((-14D))), dz_6961), r_6963, c_6965, Lit(ref _sh[410], _ln[410], ((V)(0.75)), ((V)(4D)), ((V)(10D)), ((V)("pl"))));
}, 1, "", true));
NP_6792 = Call(box_13, V.Undef, ((V)(14D)), TY_6783, ((V)(18D)), ((V)(16D)), ((V)(0.9)), ((V)(11D)), ((V)("#ece7dc")), Lit(ref _sh[411], _ln[411], ((V)(0.3)), ((V)((-0.35)))));
NT_6793 = Call(dec_24, V.Undef, ((V)("#4a4a50")), Lit(ref _sh[412], _ln[412], ((V)(0.6))));
NH_6794 = Call(dec_24, V.Undef, ((V)("#1f1f22")), Lit(ref _sh[413], _ln[413], ((V)(0.85))));
{
double c_6967 = 0;
double s2_6968 = 0;
V Pt_6969 = default;
c_6967 = FdLibm.Cos((-0.35));
s2_6968 = FdLibm.Sin((-0.35));
Pt_6969 = FnTup((V _arrowThis6978, int _argc6970, V a_6976, V b_6977, V _a6974, V _a6975, V[] _rest6971) => {
return new Tup(((V)(((14D + (ToNum(a_6976) * c_6967)) + (ToNum(b_6977) * s2_6968)))), Add(TY_6783, ((V)(0.96))), ((V)(((18D - (ToNum(a_6976) * s2_6968)) + (ToNum(b_6977) * c_6967)))));
}, 2, "", true);
InvokeC(NH_6794, "line", ref _mc6827[604], Arr(Call(Pt_6969, V.Undef, ((V)((-6.5))), ((V)((-3.8)))), Call(Pt_6969, V.Undef, ((V)(6.5)), ((V)((-3.8))))), Y3_37, ((V)(1.1)));
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis6986, int _argc6979, V i_6985, V _a6982, V _a6983, V _a6984, V[] _rest6980) => {
MC[] _mc6996 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc6996[606], Fn((V _arrowThis6994, int _argc6987, V sg_6993, V _a6990, V _a6991, V _a6992, V[] _rest6988) => {
MC[] _mc6995 = _mc;
return InvokeC(NT_6793, "line", ref _mc6995[605], Arr(Call(Pt_6969, V.Undef, ((V)((GtN(sg_6993, 0D) ? 0.6 : (-6.6)))), ((V)(((-1.6) + (ToNum(i_6985) * 0.95))))), Call(Pt_6969, V.Undef, ((V)((GtN(sg_6993, 0D) ? 6.6 : (-0.6)))), ((V)(((-1.6) + (ToNum(i_6985) * 0.95)))))), Y3_37, ((V)(0.3)));
}, 1, "", true));
}, 1, "", true));
InvokeC(NT_6793, "line", ref _mc6827[607], Arr(Call(Pt_6969, V.Undef, ((V)(0D)), ((V)((-3D)))), Call(Pt_6969, V.Undef, ((V)(0D)), ((V)(4.8)))), Y3_37, ((V)(0.2)));
}
CS_6795 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc6827[608], Fn((V _arrowThis7004, int _argc6997, V i_7003, V _a7000, V _a7001, V _a7002, V[] _rest6998) => {
return Call(cyl_14, V.Undef, ((V)(24D)), Add(TY_6783, ((V)((ToNum(i_7003) * 0.9)))), ((V)(((-12D) + (ToNum(i_7003) * 0.3)))), ((V)(3.6)), ((V)(0.9)), ((V)((NumTruthy((ToNum(i_7003) % 2D)) ? "#b98a58" : "#c9a46a"))), Lit(ref _sh[414], _ln[414], ((V)(14D)), ((V)("wood"))));
}, 1, "", true));
Call(on_6778, V.Undef, GetC(top_6782, "S", ref _ic6896[1054]), Arr(CN_6786, NP_6792, GetI(CS_6795, 0)));
Call(on_6778, V.Undef, CN_6786, new ArrBuilder().Add(SO_6787).Add(LB_6788).Add(LW_6789).Add(RB_6790).Spread(SU_6791).V);
Call(on_6778, V.Undef, NP_6792, Arr(NT_6793, NH_6794));
Call(on_6778, V.Undef, GetI(CS_6795, 0), Arr(GetI(CS_6795, 1)));
Call(on_6778, V.Undef, GetI(CS_6795, 1), Arr(GetI(CS_6795, 2)));
return default;
}, 2, "", true)), ref _ic115[1055]);
SetC(N_21, "torch25", Fn((V _arrowThis7012, int _argc7005, V S_7011, V _a7008, V _a7009, V _a7010, V[] _rest7006) => {
MC[] _mc7015 = _mc;
IC[] _ic7040 = _ic;
V B_7013 = default;
V D_7014 = default;
B_7013 = InvokeC(N_21, "torch24", ref _mc7015[609], S_7011);
D_7014 = Object_assign(NewObj(0).V, B_7013);
SetC(D_7014, "fx", Fn((V _arrowThis7023, int _argc7016, V c_7022, V _a7019, V _a7020, V _a7021, V[] _rest7017) => {
MC[] _mc7028 = _mc;
IC[] _ic7030 = _ic;
V b_7024 = default;
V q_7025 = default;
V k_7026 = default;
V m_7027 = default;
b_7024 = (Truthy(GetC(B_7013, "fx", ref _ic7030[1056])) ? (InvokeC(B_7013, "fx", ref _mc7028[610], c_7022) is var _t7029 && Truthy(_t7029) ? _t7029 : NewObj(0).V) : NewObj(0).V);
q_7025 = InvokeC(c_7022, "p", ref _mc7028[611], ((V)(8D)), ((V)(136D)), ((V)(12D)));
k_7026 = GetC(c_7022, "k", ref _ic7030[1057]);
m_7027 = ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_20, V.Undef, GetI(q_7025, 0))).S(" ").V(Call(f1_20, V.Undef, GetI(q_7025, 1))).S(")\"><g><animateMotion dur=\"5.2s\" repeatCount=\"indefinite\" path=\"M0 0C").V(Call(f1_20, V.Undef, ((V)((16D * ToNum(k_7026)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((-8D) * ToNum(k_7026)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((14D * ToNum(k_7026)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((10D * ToNum(k_7026)))))).S(" 0 ").V(Call(f1_20, V.Undef, ((V)((6D * ToNum(k_7026)))))).S("S").V(Call(f1_20, V.Undef, ((V)(((-18D) * ToNum(k_7026)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((-10D) * ToNum(k_7026)))))).S(" 0 0\"/><g transform=\"scale(").V(Call(f1_20, V.Undef, ((V)((ToNum(k_7026) * 0.7))))).S(")\"><ellipse rx=\"0.8\" ry=\"2\" fill=\"#5a4a3a\"/>").V(InvokeC(InvokeC(Arr(((V)("-1")), ((V)("1"))), "map", ref _mc7028[612], Fn((V _arrowThis7038, int _argc7031, V sg_7037, V _a7034, V _a7035, V _a7036, V[] _rest7032) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 -0.6C").N((ToNum(sg_7037) * 4D)).S(" -4 ").N((ToNum(sg_7037) * 5D)).S(" 0 ").N((ToNum(sg_7037) * 0.6)).S(" 1Z\" fill=\"#b8a88e\" stroke=\"#6b5a46\" stroke-width=\"0.3\"><animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;0.25 1;1 1\" dur=\"0.14s\" repeatCount=\"indefinite\"/></path>").End()));
}, 1, "", true)), "join", ref _mc7028[613], ((V)("")))).S("</g></g></g>").End()));
return Object_assign(NewObj(0).V, b_7024, Lit(ref _sh[415], _ln[415], Add((GetC(b_7024, "front", ref _ic7030[1058]) is var _t7039 && Truthy(_t7039) ? _t7039 : ((V)(""))), m_7027), Call(mergeBB_55, V.Undef, GetC(b_7024, "bb", ref _ic7030[1059]), Arr(((V)((ToNum(GetI(q_7025, 0)) - (24D * ToNum(k_7026))))), ((V)((ToNum(GetI(q_7025, 1)) - (16D * ToNum(k_7026))))), Add(GetI(q_7025, 0), ((V)((24D * ToNum(k_7026))))), Add(GetI(q_7025, 1), ((V)((16D * ToNum(k_7026)))))))));
return default;
}, 1, "", true), ref _ic7040[1060]);
return D_7014;
return default;
}, 1, "", true), ref _ic115[1061]);
PF_107 = Lit(ref _sh[416], _ln[416], ((V)(33D)), ((V)(21.12)), ((V)(21.12)));
pfP_108 = FnTup((V _arrowThis7050, int _argc7041, V th_7047, V ph_7048, V k_7049, V _a7046, V[] _rest7042) => {
IC[] _ic7054 = _ic;
double c_7051 = 0;
V p_7052 = default;
V n_7053 = default;
c_7051 = FdLibm.Cos(ToNum(ph_7048));
p_7052 = Arr(((V)(((ToNum(GetC(PF_107, "rx", ref _ic7054[1062])) * c_7051) * FdLibm.Cos(ToNum(th_7047))))), Add(GetC(PF_107, "cy", ref _ic7054[1063]), ((V)((ToNum(GetC(PF_107, "ry", ref _ic7054[1064])) * FdLibm.Sin(ToNum(ph_7048)))))), ((V)(((ToNum(GetC(PF_107, "rx", ref _ic7054[1065])) * c_7051) * FdLibm.Sin(ToNum(th_7047))))));
n_7053 = Call(nz_35, V.Undef, Arr(((V)(((c_7051 * FdLibm.Cos(ToNum(th_7047))) / ToNum(GetC(PF_107, "rx", ref _ic7054[1066]))))), ((V)((FdLibm.Sin(ToNum(ph_7048)) / ToNum(GetC(PF_107, "ry", ref _ic7054[1067]))))), ((V)(((c_7051 * FdLibm.Sin(ToNum(th_7047))) / ToNum(GetC(PF_107, "rx", ref _ic7054[1068])))))));
return new Tup(Call(add_30, V.Undef, p_7052, Call(mul_32, V.Undef, n_7053, (k_7049.IsNullish ? ((V)(0.12)) : k_7049))), n_7053);
return default;
}, 3, "", true);
pfL_109 = Fn((V _arrowThis7066, int _argc7055, V D_7061, V f_7062, V m_7063, V w_7064, V[] _rest7056) => {
MC[] _mc7084 = _mc;
V L_7067 = default;
V tp_7065 = default;
tp_7065 = (_argc7055 > 4 ? _rest7056[0] : V.Undef);
L_7067 = Call(rep_29, V.Undef, Add(m_7063, ((V)(1D))), Fn((V _arrowThis7075, int _argc7068, V i_7074, V _a7071, V _a7072, V _a7073, V[] _rest7069) => {
return Call(f_7062, V.Undef, ((V)((ToNum(i_7074) / ToNum(m_7063)))));
}, 1, "", true));
InvokeC(D_7061, "line", ref _mc7084[616], InvokeC(L_7067, "map", ref _mc7084[614], Fn((V _arrowThis7083, int _argc7076, V q_7082, V _a7079, V _a7080, V _a7081, V[] _rest7077) => {
return GetI(q_7082, 0);
}, 1, "", true)), InvokeC(L_7067, "map", ref _mc7084[615], Fn((V _arrowThis7092, int _argc7085, V q_7091, V _a7088, V _a7089, V _a7090, V[] _rest7086) => {
return GetI(q_7091, 1);
}, 1, "", true)), w_7064, tp_7065);
return default;
}, 5, "", true);
POUFK_110 = Lit(ref _sh[417], _ln[417], ((V)("mac")), ((V)("vel")), ((V)("vel")), ((V)("lea")), ((V)("bou")), ((V)("knit")));
hexRGB_111 = FnTup((V _arrowThis7100, int _argc7093, V h_7099, V _a7096, V _a7097, V _a7098, V[] _rest7094) => {
MC[] _mc7102 = _mc;
double n_7101 = 0;
n_7101 = ParseInt(InvokeC(((V)(ToStrS(h_7099))), "slice", ref _mc7102[617], ((V)(1D)), ((V)(7D))), ((V)(16D)));
return new Tup(((V)(((double)(ToInt32(((double)(ToInt32(n_7101) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(((double)(ToInt32(n_7101) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(n_7101) & ToInt32(255D))))));
return default;
}, 1, "", true);
pfKind_112 = Fn((V _arrowThis7110, int _argc7103, V c_7109, V _a7106, V _a7107, V _a7108, V[] _rest7104) => {
MC[] _mc7124 = _mc;
Tup q_7111 = default;
V best_7112 = default;
double bd_7113 = 0;
q_7111 = CallT(hexRGB_111, V.Undef, c_7109);
best_7112 = ((V)("knit"));
bd_7113 = 1000000000D;
InvokeC(Object_keys(POUFK_110), "forEach", ref _mc7124[618], Fn((V _arrowThis7121, int _argc7114, V k_7120, V _a7117, V _a7118, V _a7119, V[] _rest7115) => {
Tup p_7122 = default;
double d_7123 = 0;
p_7122 = CallT(hexRGB_111, V.Undef, Call(mix_19, V.Undef, k_7120, ((V)("#ffffff")), ((V)(0.1))));
d_7123 = ((Pow((ToNum(p_7122.Get(0)) - ToNum(q_7111.Get(0))), 2D) + Pow((ToNum(p_7122.Get(1)) - ToNum(q_7111.Get(1))), 2D)) + Pow((ToNum(p_7122.Get(2)) - ToNum(q_7111.Get(2))), 2D));
if ((d_7123 < bd_7113)) {
bd_7113 = d_7123;
best_7112 = GetK(POUFK_110, k_7120);
}
return default;
}, 1, "", true));
return best_7112;
return default;
}, 1, "", true);
SetC(N_21, "pouf25", Fn((V _arrowThis7132, int _argc7125, V S_7131, V _a7128, V _a7129, V _a7130, V[] _rest7126) => {
MC[] _mc7135 = _mc;
IC[] _ic7438 = _ic;
V B_7133 = default;
V D_7134 = default;
B_7133 = InvokeC(N_21, "puffPouf", ref _mc7135[619], S_7131);
D_7134 = Object_assign(NewObj(0).V, B_7133);
SetC(D_7134, "build", Fn((V _arrowThis7143, int _argc7136, V P_7142, V _a7139, V _a7140, V _a7141, V[] _rest7137) => {
MC[] _mc7158 = _mc;
IC[] _ic7159 = _ic;
V o_7144 = default;
V on_7145 = default;
V R_7146 = default;
V c_7147 = default;
V kd_7148 = default;
V BL_7149 = default;
double top_7150 = 0;
double lo_7151 = 0;
double hi_7152 = 0;
V Ls_7153 = default;
V WL_7154 = default;
V WH_7155 = default;
V GA_7156 = default;
V LP_7157 = default;
o_7144 = InvokeC(B_7133, "build", ref _mc7158[620], P_7142);
on_7145 = Call(glue_27, V.Undef, o_7144);
R_7146 = Call(R0_28, V.Undef, ((V)("pf25")));
c_7147 = GetC(P_7142, "a", ref _ic7159[1069]);
kd_7148 = Call(pfKind_112, V.Undef, c_7147);
BL_7149 = GetI(o_7144, 0);
top_7150 = (System.Math.PI / 2D);
{
double i_7160 = 0;
i_7160 = (ToNum(GetLen(o_7144)) - 1D);
while (true) {
if (!((i_7160 > 0D))) break;
Tup L_7162 = default;
L_7162 = CallT(bbS_38, V.Undef, GetIdx(o_7144, i_7160));
if (((((ToNum(L_7162.Get(1)) - ToNum(L_7162.Get(0))) < 4.5) && GtN(L_7162.Get(2), 36D)) && LtN(L_7162.Get(2), 39D))) {
InvokeC(o_7144, "splice", ref _mc7158[621], ((V)(i_7160)), ((V)(1D)));
}
i_7160--;
}
}
InvokeC(InvokeC(o_7144, "slice", ref _mc7158[622], ((V)(1D))), "forEach", ref _mc7158[623], Fn((V _arrowThis7170, int _argc7163, V S2_7169, V _a7166, V _a7167, V _a7168, V[] _rest7164) => {
IC[] _ic7171 = _ic;
SetC(S2_7169, "par", BL_7149, ref _ic7171[1070]);
return default;
}, 1, "", true));
lo_7151 = (-0.25);
hi_7152 = 1.32;
Ls_7153 = Arr();
if ((SEqS(kd_7148, "knit") || SEqS(kd_7148, "mac"))) {
V D1_7172 = default;
V D2_7173 = default;
V D3_7174 = default;
D1_7172 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.72))), Lit(ref _sh[418], _ln[418], ((V)(0.7))));
D2_7173 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_7147, ((V)("#ffffff")), ((V)(0.35))), Lit(ref _sh[419], _ln[419], ((V)(0.6))));
D3_7174 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.86))), Lit(ref _sh[420], _ln[420], ((V)(0.5))));
InvokeC(Ls_7153, "push", ref _mc7158[624], D1_7172, D2_7173, D3_7174);
if (SEqS(kd_7148, "knit")) {
double cols_7175 = 0;
double rows_7176 = 0;
cols_7175 = 30D;
rows_7176 = 11D;
Call(rep_29, V.Undef, ((V)(cols_7175)), Fn((V _arrowThis7184, int _argc7177, V i_7183, V _a7180, V _a7181, V _a7182, V[] _rest7178) => {
MC[] _mc7204 = _mc;
double t0_7185 = 0;
t0_7185 = (((ToNum(i_7183) / cols_7175) * 2D) * PI_22);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc7204[625], Fn((V _arrowThis7193, int _argc7186, V sg_7192, V _a7189, V _a7190, V _a7191, V[] _rest7187) => {
return Call(pfL_109, V.Undef, (LtN(sg_7192, 0D) ? D1_7172 : D2_7173), FnTup((V _arrowThis7201, int _argc7194, V u_7200, V _a7197, V _a7198, V _a7199, V[] _rest7195) => {
double ph_7202 = 0;
double wob_7203 = 0;
ph_7202 = (lo_7151 + ((hi_7152 - lo_7151) * ToNum(u_7200)));
wob_7203 = (((((ToNum(u_7200) * rows_7176) % 1D) < 0.5) ? ((ToNum(u_7200) * rows_7176) % 1D) : (1D - ((ToNum(u_7200) * rows_7176) % 1D))) * 2D);
return CallT(pfP_108, V.Undef, ((V)((t0_7185 + ((ToNum(sg_7192) * (0.035 + (wob_7203 * 0.05))) * Pow(FdLibm.Cos(ph_7202), (-0.2)))))), ((V)(ph_7202)));
return default;
}, 1, "", true), ((V)((rows_7176 * 4D))), ((V)(0.95)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(3D)), Fn((V _arrowThis7212, int _argc7205, V j_7211, V _a7208, V _a7209, V _a7210, V[] _rest7206) => {
return Call(pfL_109, V.Undef, D3_7174, FnTup((V _arrowThis7220, int _argc7213, V u_7219, V _a7216, V _a7217, V _a7218, V[] _rest7214) => {
return CallT(pfP_108, V.Undef, ((V)(((ToNum(u_7219) * 2D) * PI_22))), ((V)(((-0.05) - (ToNum(j_7211) * 0.08)))));
}, 1, "", true), ((V)(96D)), ((V)(0.7)));
}, 1, "", true));
} else {
double n_7221 = 0;
n_7221 = 18D;
Call(rep_29, V.Undef, ((V)(n_7221)), Fn((V _arrowThis7229, int _argc7222, V i_7228, V _a7225, V _a7226, V _a7227, V[] _rest7223) => {
MC[] _mc7247 = _mc;
return InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _mc7247[626], Fn((V _arrowThis7237, int _argc7230, V sg_7236, V _a7233, V _a7234, V _a7235, V[] _rest7231) => {
return Call(pfL_109, V.Undef, D2_7173, FnTup((V _arrowThis7245, int _argc7238, V u_7244, V _a7241, V _a7242, V _a7243, V[] _rest7239) => {
double ph_7246 = 0;
ph_7246 = ((-0.3) + (1.5 * ToNum(u_7244)));
return CallT(pfP_108, V.Undef, ((V)(((((ToNum(i_7228) / n_7221) * 2D) * PI_22) + ((ToNum(sg_7236) * ToNum(u_7244)) * 1.4)))), ((V)(ph_7246)));
return default;
}, 1, "", true), ((V)(40D)), ((V)(0.8)));
}, 1, "", true));
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(n_7221)), Fn((V _arrowThis7255, int _argc7248, V i_7254, V _a7251, V _a7252, V _a7253, V[] _rest7249) => {
return Call(rep_29, V.Undef, ((V)(3D)), Fn((V _arrowThis7263, int _argc7256, V j_7262, V _a7259, V _a7260, V _a7261, V[] _rest7257) => {
double ph_7264 = 0;
double th_7265 = 0;
V p_7266 = default;
V nn_7267 = default;
ph_7264 = ((-0.3) + ((1.5 * ToNum(Add(j_7262, ((V)(0.5))))) / 3.1));
th_7265 = (((((ToNum(i_7254) / n_7221) * 2D) * PI_22) + (NumTruthy((ToNum(j_7262) % 2D)) ? (PI_22 / n_7221) : 0D)) + (((0.7 * ToNum(Add(j_7262, ((V)(0.5))))) / 3.1) * 0D));
{ Tup _t7268 = CallT(pfP_108, V.Undef, ((V)((th_7265 + ((0.7 * (ToNum(Add(j_7262, ((V)(0.5)))) / 3.1)) * 0D)))), ((V)(ph_7264)), ((V)(0.2))).Listed();
p_7266 = _t7268.Get(0);
nn_7267 = _t7268.Get(1);
}
Call(spot_25, V.Undef, D1_7172, p_7266, nn_7267, ((V)(1.3)), ((V)(1.1)), ((V)(0D)), ((V)(8D)));
Call(spot_25, V.Undef, D2_7173, Call(add_30, V.Undef, p_7266, Call(mul_32, V.Undef, nn_7267, ((V)(0.05)))), nn_7267, ((V)(0.6)), ((V)(0.5)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(rep_29, V.Undef, ((V)((n_7221 * 2D))), Fn((V _arrowThis7276, int _argc7269, V i_7275, V _a7272, V _a7273, V _a7274, V[] _rest7270) => {
MC[] _mc7280 = _mc;
V p_7277 = default;
V nn_7278 = default;
{ Tup _t7279 = CallT(pfP_108, V.Undef, ((V)((((ToNum(i_7275) / (n_7221 * 2D)) * 2D) * PI_22))), ((V)((-0.42))), ((V)(0.1))).Listed();
p_7277 = _t7279.Get(0);
nn_7278 = _t7279.Get(1);
}
InvokeC(D3_7174, "line", ref _mc7280[627], Arr(p_7277, Call(add_30, V.Undef, p_7277, Arr(((V)(0D)), ((V)((-2.6))), ((V)(0D))))), nn_7278, ((V)(0.5)));
return default;
}, 1, "", true));
}
} else {
if (SEqS(kd_7148, "vel")) {
V D1_7281 = default;
V D2_7282 = default;
V PL_7283 = default;
D1_7281 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_7147, ((V)("#ffffff")), ((V)(0.25))), Lit(ref _sh[421], _ln[421], ((V)(0.22))));
D2_7282 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.82))), Lit(ref _sh[422], _ln[422], ((V)(0.2))));
PL_7283 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.68))), Lit(ref _sh[423], _ln[423], ((V)(0.6))));
InvokeC(Ls_7153, "push", ref _mc7158[628], D1_7281, D2_7282, PL_7283);
Call(rep_29, V.Undef, ((V)(7D)), Fn((V _arrowThis7291, int _argc7284, V i_7290, V _a7287, V _a7288, V _a7289, V[] _rest7285) => {
double ph_7292 = 0;
double ph2_7293 = 0;
ph_7292 = ((ToNum(Call(R_7146, V.Undef)) * 0.9) - 0.1);
ph2_7293 = (ToNum(Call(R_7146, V.Undef)) * 6D);
Call(pfL_109, V.Undef, (NumTruthy((ToNum(i_7290) % 2D)) ? D2_7282 : D1_7281), FnTup((V _arrowThis7301, int _argc7294, V u_7300, V _a7297, V _a7298, V _a7299, V[] _rest7295) => {
return CallT(pfP_108, V.Undef, ((V)(((((ToNum(u_7300) * 2D) * PI_22) * 0.45) + ph2_7293))), ((V)((ph_7292 + (FdLibm.Sin(((ToNum(u_7300) * 7D) + ph2_7293)) * 0.08)))));
}, 1, "", true), ((V)(30D)), ((V)((2D + (ToNum(Call(R_7146, V.Undef)) * 2D)))), ((V)(1D)));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(12D)), Fn((V _arrowThis7309, int _argc7302, V i_7308, V _a7305, V _a7306, V _a7307, V[] _rest7303) => {
return Call(pfL_109, V.Undef, PL_7283, FnTup((V _arrowThis7317, int _argc7310, V u_7316, V _a7313, V _a7314, V _a7315, V[] _rest7311) => {
return CallT(pfP_108, V.Undef, ((V)(((((ToNum(i_7308) / 12D) * 2D) * PI_22) + (FdLibm.Sin((ToNum(u_7316) * 3D)) * 0.05)))), ((V)(((top_7150 - 0.08) - (ToNum(u_7316) * 0.62)))));
}, 1, "", true), ((V)(12D)), ((V)(0.6)), ((V)(1D)));
}, 1, "", true));
} else {
if (SEqS(kd_7148, "lea")) {
V PA_7318 = default;
V FL_7319 = default;
V SM_7320 = default;
V ST_7321 = default;
PA_7318 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_7147, ((V)("#ffe2b8")), ((V)(0.3))), Lit(ref _sh[424], _ln[424], ((V)(0.25))));
FL_7319 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.75))), Lit(ref _sh[425], _ln[425], ((V)(0.28))));
SM_7320 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.55))), Lit(ref _sh[426], _ln[426], ((V)(0.8))));
ST_7321 = Call(dec_24, V.Undef, ((V)("#f2e2c0")), Lit(ref _sh[427], _ln[427], ((V)(0.85))));
InvokeC(Ls_7153, "push", ref _mc7158[629], PA_7318, FL_7319, SM_7320, ST_7321);
Call(rep_29, V.Undef, ((V)(6D)), Fn((V _arrowThis7329, int _argc7322, V i_7328, V _a7325, V _a7326, V _a7327, V[] _rest7323) => {
double t0_7330 = 0;
t0_7330 = (((ToNum(i_7328) / 6D) * 2D) * PI_22);
Call(pfL_109, V.Undef, SM_7320, FnTup((V _arrowThis7338, int _argc7331, V u_7337, V _a7334, V _a7335, V _a7336, V[] _rest7332) => {
return CallT(pfP_108, V.Undef, ((V)(t0_7330)), ((V)(((-0.35) + (((top_7150 - 0.06) + 0.35) * ToNum(u_7337))))));
}, 1, "", true), ((V)(24D)), ((V)(0.6)));
Call(rep_29, V.Undef, ((V)(18D)), Fn((V _arrowThis7346, int _argc7339, V k_7345, V _a7342, V _a7343, V _a7344, V[] _rest7340) => {
MC[] _mc7362 = _mc;
double ph_7347 = 0;
ph_7347 = ((-0.3) + ((((top_7150 - 0.15) + 0.3) * ToNum(k_7345)) / 18D));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc7362[631], Fn((V _arrowThis7355, int _argc7348, V sg_7354, V _a7351, V _a7352, V _a7353, V[] _rest7349) => {
MC[] _mc7361 = _mc;
V a_7356 = default;
V b_7357 = default;
V nn_7358 = default;
{ Tup _t7359 = CallT(pfP_108, V.Undef, ((V)((t0_7330 + ((ToNum(sg_7354) * 0.035) / Max(0.2, FdLibm.Cos(ph_7347)))))), ((V)(ph_7347)), ((V)(0.16))).Listed();
a_7356 = _t7359.Get(0);
}
{ Tup _t7360 = CallT(pfP_108, V.Undef, ((V)((t0_7330 + ((ToNum(sg_7354) * 0.035) / Max(0.2, FdLibm.Cos(ph_7347)))))), ((V)((ph_7347 + 0.045))), ((V)(0.16))).Listed();
b_7357 = _t7360.Get(0);
nn_7358 = _t7360.Get(1);
}
InvokeC(ST_7321, "line", ref _mc7361[630], Arr(a_7356, b_7357), nn_7358, ((V)(0.3)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(4D)), Fn((V _arrowThis7369, int _argc7363, V _a7365, V _a7366, V _a7367, V _a7368, V[] _rest7364) => {
double th_7370 = 0;
th_7370 = ((ToNum(Call(R_7146, V.Undef)) * 2D) * PI_22);
Call(pfL_109, V.Undef, PA_7318, FnTup((V _arrowThis7378, int _argc7371, V u_7377, V _a7374, V _a7375, V _a7376, V[] _rest7372) => {
return CallT(pfP_108, V.Undef, ((V)((th_7370 + (ToNum(u_7377) * 0.8)))), ((V)((0.5 + (FdLibm.Sin((ToNum(u_7377) * 4D)) * 0.1)))));
}, 1, "", true), ((V)(12D)), ((V)(3D)), ((V)(1D)));
return default;
}, 0, "", true));
Call(rep_29, V.Undef, ((V)(90D)), Fn((V _arrowThis7385, int _argc7379, V _a7381, V _a7382, V _a7383, V _a7384, V[] _rest7380) => {
V p_7386 = default;
V nn_7387 = default;
{ Tup _t7388 = CallT(pfP_108, V.Undef, ((V)(((ToNum(Call(R_7146, V.Undef)) * 2D) * PI_22))), ((V)(((-0.2) + (ToNum(Call(R_7146, V.Undef)) * 1.4)))), ((V)(0.1))).Listed();
p_7386 = _t7388.Get(0);
nn_7387 = _t7388.Get(1);
}
Call(spot_25, V.Undef, FL_7319, p_7386, nn_7387, ((V)(0.3)), ((V)(0.25)), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
} else {
V D1_7389 = default;
V D2_7390 = default;
D1_7389 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_7147, ((V)("#ffffff")), ((V)(0.55))), Lit(ref _sh[428], _ln[428], ((V)(0.65))));
D2_7390 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.82))), Lit(ref _sh[429], _ln[429], ((V)(0.5))));
InvokeC(Ls_7153, "push", ref _mc7158[632], D1_7389, D2_7390);
{
V ph_7391 = default;
ph_7391 = ((V)((-0.3)));
while (true) {
V ph_7391_it = ph_7391;
if (!(LtN(ph_7391_it, (top_7150 - 0.1)))) break;
double n_7393 = 0;
n_7393 = Max(6D, Round((FdLibm.Cos(ToNum(ph_7391_it)) * 74D)));
Call(rep_29, V.Undef, ((V)(n_7393)), Fn((V _arrowThis7401, int _argc7394, V i_7400, V _a7397, V _a7398, V _a7399, V[] _rest7395) => {
double th_7402 = 0;
V p_7403 = default;
V nn_7404 = default;
th_7402 = (((ToNum(Add(i_7400, ((V)(((Round((ToNum(ph_7391_it) / 0.085)) % 2D) * 0.5))))) / n_7393) * 2D) * PI_22);
{ Tup _t7405 = CallT(pfP_108, V.Undef, ((V)(th_7402)), ph_7391_it, ((V)(0.16))).Listed();
p_7403 = _t7405.Get(0);
nn_7404 = _t7405.Get(1);
}
Call(spot_25, V.Undef, (NumTruthy((ToNum(i_7400) % 3D)) ? D1_7389 : D2_7390), p_7403, nn_7404, ((V)(0.7)), ((V)(0.6)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
ph_7391 = ph_7391_it;
ph_7391 = Add(ph_7391, ((V)(0.085)));
}
}
}
}
}
WL_7154 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.66))), Lit(ref _sh[430], _ln[430], ((V)(0.85))));
WH_7155 = Call(dec_24, V.Undef, Call(mix_19, V.Undef, c_7147, ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[431], _ln[431], ((V)(0.5))));
GA_7156 = Call(dec_24, V.Undef, Call(shade_18, V.Undef, c_7147, ((V)(0.7))), Lit(ref _sh[432], _ln[432], ((V)(0.55))));
Call(pfL_109, V.Undef, WL_7154, FnTup((V _arrowThis7413, int _argc7406, V u_7412, V _a7409, V _a7410, V _a7411, V[] _rest7407) => {
return CallT(pfP_108, V.Undef, ((V)(((ToNum(u_7412) * 2D) * PI_22))), ((V)(0D)), ((V)(0.3)));
}, 1, "", true), ((V)(96D)), ((V)(1.1)));
Call(pfL_109, V.Undef, WH_7155, FnTup((V _arrowThis7421, int _argc7414, V u_7420, V _a7417, V _a7418, V _a7419, V[] _rest7415) => {
return CallT(pfP_108, V.Undef, ((V)(((ToNum(u_7420) * 2D) * PI_22))), ((V)(0.035)), ((V)(0.32)));
}, 1, "", true), ((V)(96D)), ((V)(0.35)));
Call(rep_29, V.Undef, ((V)(16D)), Fn((V _arrowThis7429, int _argc7422, V i_7428, V _a7425, V _a7426, V _a7427, V[] _rest7423) => {
return Call(pfL_109, V.Undef, GA_7156, FnTup((V _arrowThis7437, int _argc7430, V u_7436, V _a7433, V _a7434, V _a7435, V[] _rest7431) => {
return CallT(pfP_108, V.Undef, ((V)((((ToNum(i_7428) / 16D) * 2D) * PI_22))), ((V)(((top_7150 - 0.02) - (ToNum(u_7436) * 0.28)))), ((V)(0.14)));
}, 1, "", true), ((V)(6D)), ((V)(0.45)), ((V)(1D)));
}, 1, "", true));
Call(on_7145, V.Undef, BL_7149, InvokeC(Ls_7153, "concat", ref _mc7158[633], Arr(WL_7154, WH_7155, GA_7156)));
LP_7157 = Call(solid_11, V.Undef, Lit(ref _sh[433], _ln[433], ((V)("x")), ((V)("arc")), Arr(((V)(0D)), ((V)((ToNum(GetC(PF_107, "cy", ref _ic7159[1071])) - 0.6)))), ((V)(2.2)), ((V)(2.8)), ((V)(0.7)), ((V)(PI_22)), ((V)((PI_22 * 2D))), ((V)(10D)), Arr(Arr(((V)((ToNum(GetC(PF_107, "rx", ref _ic7159[1072])) - 0.2))), ((V)(0D))), Arr(Add(GetC(PF_107, "rx", ref _ic7159[1073]), ((V)(0.8))), ((V)(0D)))), Call(shade_18, V.Undef, c_7147, ((V)(0.7))), ((V)("fab")), ((V)(1D))));
Call(on_7145, V.Undef, BL_7149, Arr(LP_7157));
return o_7144;
return default;
}, 1, "", true), ref _ic7438[1074]);
return D_7134;
return default;
}, 1, "", true), ref _ic115[1075]);
luxFix_113 = Fn((V _arrowThis7446, int _argc7439, V o_7445, V _a7442, V _a7443, V _a7444, V[] _rest7440) => {
MC[] _mc7471 = _mc;
V B_7447 = default;
V top_7448 = default;
V ap_7449 = default;
V rim_7450 = default;
B_7447 = InvokeC(InvokeC(o_7445, "filter", ref _mc7471[634], Fn((V _arrowThis7466, int _argc7459, V S_7465, V _a7462, V _a7463, V _a7464, V[] _rest7460) => {
IC[] _ic7467 = _ic;
return (((S_7465 is var _t7468 && !Truthy(_t7468) ? _t7468 : GetC(S_7465, "pts", ref _ic7467[1076])) is var _t7469 && !Truthy(_t7469) ? _t7469 : GetLen(GetC(S_7465, "pts", ref _ic7467[1077]))) is var _t7470 && !Truthy(_t7470) ? _t7470 : (!(Truthy(GetC(S_7465, "par", ref _ic7467[1078]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _mc7471[635], Fn((V _arrowThis7458, int _argc7451, V S_7457, V _a7454, V _a7455, V _a7456, V[] _rest7452) => {
return Lit(ref _sh[434], _ln[434], S_7457, Call(bbS_38, V.Undef, S_7457));
}, 1, "", true));
top_7448 = InvokeC(B_7447, "find", ref _mc7471[636], Fn((V _arrowThis7479, int _argc7472, V b_7478, V _a7475, V _a7476, V _a7477, V[] _rest7473) => {
IC[] _ic7480 = _ic;
return (((SEqS(GetC(GetC(b_7478, "S", ref _ic7480[1079]), "mat", ref _ic7480[1080]), "cer") && (System.Math.Abs((ToNum(GetI(GetC(b_7478, "L", ref _ic7480[1081]), 3)) - 40.8)) < 0.8)) && ((ToNum(GetI(GetC(b_7478, "L", ref _ic7480[1082]), 1)) - ToNum(GetI(GetC(b_7478, "L", ref _ic7480[1083]), 0))) > 100D)) ? V.True : V.False);
}, 1, "", true));
ap_7449 = InvokeC(B_7447, "find", ref _mc7471[637], Fn((V _arrowThis7488, int _argc7481, V b_7487, V _a7484, V _a7485, V _a7486, V[] _rest7482) => {
IC[] _ic7489 = _ic;
return (((SEq(GetC(GetC(b_7487, "S", ref _ic7489[1084]), "col", ref _ic7489[1085]), GOLD_23) && (System.Math.Abs((ToNum(GetI(GetC(b_7487, "L", ref _ic7489[1086]), 2)) - 28D)) < 0.6)) && ((ToNum(GetI(GetC(b_7487, "L", ref _ic7489[1087]), 1)) - ToNum(GetI(GetC(b_7487, "L", ref _ic7489[1088]), 0))) > 100D)) ? V.True : V.False);
}, 1, "", true));
rim_7450 = InvokeC(B_7447, "find", ref _mc7471[638], Fn((V _arrowThis7497, int _argc7490, V b_7496, V _a7493, V _a7494, V _a7495, V[] _rest7491) => {
IC[] _ic7498 = _ic;
return (((SEq(GetC(GetC(b_7496, "S", ref _ic7498[1089]), "col", ref _ic7498[1090]), GOLD_23) && (System.Math.Abs((ToNum(GetI(GetC(b_7496, "L", ref _ic7498[1091]), 2)) - 35D)) < 0.5)) && ((ToNum(GetI(GetC(b_7496, "L", ref _ic7498[1092]), 1)) - ToNum(GetI(GetC(b_7496, "L", ref _ic7498[1093]), 0))) > 110D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(top_7448)) {
InvokeC(B_7447, "forEach", ref _mc7471[639], Fn((V _arrowThis7506, int _argc7499, V b_7505, V _a7502, V _a7503, V _a7504, V[] _rest7500) => {
IC[] _ic7507 = _ic;
if ((!SEq(b_7505, top_7448) && GtN(GetI(GetC(b_7505, "L", ref _ic7507[1094]), 2), 40.3))) {
SetC(GetC(b_7505, "S", ref _ic7507[1096]), "par", GetC(top_7448, "S", ref _ic7507[1095]), ref _ic7507[1097]);
}
return default;
}, 1, "", true));
}
if (Truthy(ap_7449)) {
InvokeC(B_7447, "forEach", ref _mc7471[640], Fn((V _arrowThis7515, int _argc7508, V b_7514, V _a7511, V _a7512, V _a7513, V[] _rest7509) => {
IC[] _ic7516 = _ic;
if (((((((SEq(GetC(GetC(b_7514, "S", ref _ic7516[1098]), "col", ref _ic7516[1099]), GOLD_23) && !SEq(b_7514, ap_7449)) && !SEq(b_7514, rim_7450)) && GtN(GetI(GetC(b_7514, "L", ref _ic7516[1100]), 2), 20D)) && LtN(GetI(GetC(b_7514, "L", ref _ic7516[1101]), 3), 36D)) && ((ToNum(GetI(GetC(b_7514, "L", ref _ic7516[1102]), 1)) - ToNum(GetI(GetC(b_7514, "L", ref _ic7516[1103]), 0))) < 14D)) && (Max(System.Math.Abs(ToNum(Add(GetI(GetC(b_7514, "L", ref _ic7516[1104]), 0), GetI(GetC(b_7514, "L", ref _ic7516[1105]), 1)))), System.Math.Abs(ToNum(Add(GetI(GetC(b_7514, "L", ref _ic7516[1106]), 4), GetI(GetC(b_7514, "L", ref _ic7516[1107]), 5))))) > 40D))) {
SetC(GetC(b_7514, "S", ref _ic7516[1109]), "par", GetC(ap_7449, "S", ref _ic7516[1108]), ref _ic7516[1110]);
}
return default;
}, 1, "", true));
}
InvokeC(B_7447, "forEach", ref _mc7471[641], Fn((V _arrowThis7524, int _argc7517, V b_7523, V _a7520, V _a7521, V _a7522, V[] _rest7518) => {
IC[] _ic7525 = _ic;
if ((((SEq(GetC(GetC(b_7523, "S", ref _ic7525[1111]), "col", ref _ic7525[1112]), GOLD_23) && GtN(GetI(GetC(b_7523, "L", ref _ic7525[1113]), 2), 2D)) && LtN(GetI(GetC(b_7523, "L", ref _ic7525[1114]), 2), 4D)) && GtN(GetI(GetC(b_7523, "L", ref _ic7525[1115]), 3), 29D))) {
V y0_7526 = default;
double k_7527 = 0;
y0_7526 = GetI(GetC(b_7523, "L", ref _ic7525[1116]), 2);
k_7527 = ((27.6 - ToNum(y0_7526)) / (ToNum(GetI(GetC(b_7523, "L", ref _ic7525[1117]), 3)) - ToNum(y0_7526)));
Call(mvPts_64, V.Undef, GetC(b_7523, "S", ref _ic7525[1118]), FnTup((V _arrowThis7535, int _argc7528, V p_7534, V _a7531, V _a7532, V _a7533, V[] _rest7529) => {
return new Tup(GetI(p_7534, 0), Add(y0_7526, ((V)(((ToNum(GetI(p_7534, 1)) - ToNum(y0_7526)) * k_7527)))), GetI(p_7534, 2));
}, 1, "", true));
}
return default;
}, 1, "", true));
return default;
}, 1, "", true);
SetC(N_21, "luxCoffeeF", Fn((V _arrowThis7543, int _argc7536, V S_7542, V _a7539, V _a7540, V _a7541, V[] _rest7537) => {
MC[] _mc7546 = _mc;
IC[] _ic7557 = _ic;
V B_7544 = default;
V D_7545 = default;
B_7544 = InvokeC(N_21, "luxCoffee", ref _mc7546[642], S_7542);
D_7545 = Object_assign(NewObj(0).V, B_7544);
SetC(D_7545, "build", Fn((V _arrowThis7554, int _argc7547, V P_7553, V _a7550, V _a7551, V _a7552, V[] _rest7548) => {
MC[] _mc7556 = _mc;
V o_7555 = default;
o_7555 = InvokeC(B_7544, "build", ref _mc7556[643], P_7553);
Call(luxFix_113, V.Undef, o_7555);
return o_7555;
return default;
}, 1, "", true), ref _ic7557[1119]);
return D_7545;
return default;
}, 1, "", true), ref _ic115[1120]);
SetC(N_21, "lux25", Call(texWrap_78, V.Undef, ((V)("luxCoffeeF")), ((V)("lx")), NewObj(0).V, Fn((V _arrowThis7566, int _argc7558, V o_7564, V P_7565, V _a7562, V _a7563, V[] _rest7559) => {
MC[] _mc7593 = _mc;
IC[] _ic7730 = _ic;
V on_7567 = default;
V R_7568 = default;
V B_7569 = default;
V ap_7570 = default;
V top_7571 = default;
V bk_7572 = default;
on_7567 = Call(glue_27, V.Undef, o_7564);
R_7568 = Call(R0_28, V.Undef, ((V)("lx25")));
B_7569 = InvokeC(InvokeC(o_7564, "filter", ref _mc7593[644], Fn((V _arrowThis7588, int _argc7581, V S_7587, V _a7584, V _a7585, V _a7586, V[] _rest7582) => {
IC[] _ic7589 = _ic;
return (((S_7587 is var _t7590 && !Truthy(_t7590) ? _t7590 : GetC(S_7587, "pts", ref _ic7589[1121])) is var _t7591 && !Truthy(_t7591) ? _t7591 : GetLen(GetC(S_7587, "pts", ref _ic7589[1122]))) is var _t7592 && !Truthy(_t7592) ? _t7592 : (!(Truthy(GetC(S_7587, "par", ref _ic7589[1123]))) ? V.True : V.False));
}, 1, "", true)), "map", ref _mc7593[645], Fn((V _arrowThis7580, int _argc7573, V S_7579, V _a7576, V _a7577, V _a7578, V[] _rest7574) => {
return Lit(ref _sh[435], _ln[435], S_7579, Call(bbS_38, V.Undef, S_7579));
}, 1, "", true));
ap_7570 = InvokeC(B_7569, "find", ref _mc7593[646], Fn((V _arrowThis7601, int _argc7594, V b_7600, V _a7597, V _a7598, V _a7599, V[] _rest7595) => {
IC[] _ic7602 = _ic;
return (((SEq(GetC(GetC(b_7600, "S", ref _ic7602[1124]), "col", ref _ic7602[1125]), GOLD_23) && (System.Math.Abs((ToNum(GetI(GetC(b_7600, "L", ref _ic7602[1126]), 2)) - 28D)) < 0.6)) && ((ToNum(GetI(GetC(b_7600, "L", ref _ic7602[1127]), 1)) - ToNum(GetI(GetC(b_7600, "L", ref _ic7602[1128]), 0))) > 100D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(ap_7570)) {
V SC_7603 = default;
V HL_7604 = default;
V BD_7605 = default;
double a_7606 = 0;
double b_7607 = 0;
double y0_7608 = 0;
double y1_7609 = 0;
V Pp_7610 = default;
V ln_7611 = default;
SC_7603 = Call(dec_24, V.Undef, ((V)("#9a6a14")), Lit(ref _sh[436], _ln[436], ((V)(0.75))));
HL_7604 = Call(dec_24, V.Undef, ((V)("#fff1b0")), Lit(ref _sh[437], _ln[437], ((V)(0.6))));
BD_7605 = Call(dec_24, V.Undef, ((V)("#fff1b0")), Lit(ref _sh[438], _ln[438], ((V)(0.85))));
a_7606 = 54D;
b_7607 = 30D;
y0_7608 = 28D;
y1_7609 = 35D;
Pp_7610 = FnTup((V _arrowThis7621, int _argc7612, V t_7618, V y_7619, V k_7620, V _a7617, V[] _rest7613) => {
MC[] _mc7635 = _mc;
return new Tup(Arr(((V)((FdLibm.Cos(ToNum(t_7618)) * ToNum(Add(((V)(a_7606)), (k_7620 is var _t7622 && Truthy(_t7622) ? _t7622 : ((V)(0.12)))))))), y_7619, ((V)((FdLibm.Sin(ToNum(t_7618)) * ToNum(Add(((V)(b_7607)), (k_7620 is var _t7623 && Truthy(_t7623) ? _t7623 : ((V)(0.12))))))))), InvokeC(Arr(((V)((FdLibm.Cos(ToNum(t_7618)) * b_7607))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(t_7618)) * a_7606)))), "map", ref _mc7635[647], Fn((V _arrowThis7633, int _argc7624, V v_7630, V i_7631, V A_7632, V _a7629, V[] _rest7625) => {
IC[] _ic7634 = _ic;
return ((V)((ToNum(v_7630) / ToNum(InvokeSpread(GV("Math", ref _ic7634[1129]), "hypot", new ArrBuilder().Spread(A_7632).V)))));
}, 3, "", true)));
}, 3, "", true);
ln_7611 = Fn((V _arrowThis7646, int _argc7636, V D_7642, V f_7643, V m_7644, V w_7645, V[] _rest7637) => {
MC[] _mc7664 = _mc;
V L_7647 = default;
L_7647 = Call(rep_29, V.Undef, Add(m_7644, ((V)(1D))), Fn((V _arrowThis7655, int _argc7648, V i_7654, V _a7651, V _a7652, V _a7653, V[] _rest7649) => {
return Call(f_7643, V.Undef, ((V)((ToNum(i_7654) / ToNum(m_7644)))));
}, 1, "", true));
InvokeC(D_7642, "line", ref _mc7664[650], InvokeC(L_7647, "map", ref _mc7664[648], Fn((V _arrowThis7663, int _argc7656, V q_7662, V _a7659, V _a7660, V _a7661, V[] _rest7657) => {
return GetI(q_7662, 0);
}, 1, "", true)), InvokeC(L_7647, "map", ref _mc7664[649], Fn((V _arrowThis7672, int _argc7665, V q_7671, V _a7668, V _a7669, V _a7670, V[] _rest7666) => {
return GetI(q_7671, 1);
}, 1, "", true)), w_7645);
return default;
}, 4, "", true);
Call(rep_29, V.Undef, ((V)(14D)), Fn((V _arrowThis7680, int _argc7673, V i_7679, V _a7676, V _a7677, V _a7678, V[] _rest7674) => {
MC[] _mc7710 = _mc;
double t0_7681 = 0;
double dt2_7682 = 0;
t0_7681 = (((ToNum(i_7679) / 14D) * 2D) * PI_22);
dt2_7682 = ((2D * PI_22) / 14D);
Call(ln_7611, V.Undef, SC_7603, FnTup((V _arrowThis7690, int _argc7683, V u_7689, V _a7686, V _a7687, V _a7688, V[] _rest7684) => {
return CallT(Pp_7610, V.Undef, ((V)(((t0_7681 + (dt2_7682 * 0.1)) + ((ToNum(u_7689) * dt2_7682) * 0.8)))), ((V)(((y0_7608 + 3.5) + (FdLibm.Sin(((ToNum(u_7689) * PI_22) * 2D)) * 1.6)))));
}, 1, "", true), ((V)(14D)), ((V)(0.45)));
Call(ln_7611, V.Undef, HL_7604, FnTup((V _arrowThis7698, int _argc7691, V u_7697, V _a7694, V _a7695, V _a7696, V[] _rest7692) => {
return CallT(Pp_7610, V.Undef, ((V)(((t0_7681 + (dt2_7682 * 0.12)) + ((ToNum(u_7697) * dt2_7682) * 0.76)))), ((V)(((y0_7608 + 3.9) + (FdLibm.Sin(((ToNum(u_7697) * PI_22) * 2D)) * 1.6)))));
}, 1, "", true), ((V)(14D)), ((V)(0.25)));
InvokeC(Arr(((V)(0.25)), ((V)(0.75))), "forEach", ref _mc7710[651], Fn((V _arrowThis7706, int _argc7699, V f_7705, V _a7702, V _a7703, V _a7704, V[] _rest7700) => {
V p_7707 = default;
V n_7708 = default;
{ Tup _t7709 = CallT(Pp_7610, V.Undef, ((V)((t0_7681 + (dt2_7682 * ToNum(f_7705))))), ((V)(((y0_7608 + 3.5) + (LtN(f_7705, 0.5) ? 1.6 : (-1.6))))), ((V)(0.15))).Listed();
p_7707 = _t7709.Get(0);
n_7708 = _t7709.Get(1);
}
Call(spot_25, V.Undef, SC_7603, p_7707, n_7708, ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)(8D)));
Call(spot_25, V.Undef, HL_7604, Call(add_30, V.Undef, p_7707, Arr(((V)(0D)), ((V)(0.2)), ((V)(0D)))), n_7708, ((V)(0.4)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((y0_7608 + 0.8))), ((V)((y1_7609 - 0.8)))), "forEach", ref _mc7593[652], Fn((V _arrowThis7718, int _argc7711, V y_7717, V _a7714, V _a7715, V _a7716, V[] _rest7712) => {
return Call(rep_29, V.Undef, ((V)(90D)), Fn((V _arrowThis7726, int _argc7719, V i_7725, V _a7722, V _a7723, V _a7724, V[] _rest7720) => {
V p_7727 = default;
V n_7728 = default;
{ Tup _t7729 = CallT(Pp_7610, V.Undef, ((V)((((ToNum(i_7725) / 90D) * 2D) * PI_22))), y_7717, ((V)(0.14))).Listed();
p_7727 = _t7729.Get(0);
n_7728 = _t7729.Get(1);
}
Call(spot_25, V.Undef, BD_7605, p_7727, n_7728, ((V)(0.42)), ((V)(0.42)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(on_7567, V.Undef, GetC(ap_7570, "S", ref _ic7730[1130]), Arr(SC_7603, HL_7604, BD_7605));
}
InvokeC(InvokeC(B_7569, "filter", ref _mc7593[658], Fn((V _arrowThis7800, int _argc7793, V b_7799, V _a7796, V _a7797, V _a7798, V[] _rest7794) => {
IC[] _ic7801 = _ic;
return (((SEq(GetC(GetC(b_7799, "S", ref _ic7801[1131]), "col", ref _ic7801[1132]), GOLD_23) && ((ToNum(GetI(GetC(b_7799, "L", ref _ic7801[1133]), 3)) - ToNum(GetI(GetC(b_7799, "L", ref _ic7801[1134]), 2))) > 20D)) && ((ToNum(GetI(GetC(b_7799, "L", ref _ic7801[1135]), 1)) - ToNum(GetI(GetC(b_7799, "L", ref _ic7801[1136]), 0))) < 8D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc7593[659], Fn((V _arrowThis7741, int _argc7731, V _a7733, V _a7734, V _a7735, V _a7736, V[] _rest7732) => {
V FD_7742 = default;
V FH_7743 = default;
double cx_7744 = 0;
double cz_7745 = 0;
V S_7738 = default;
V L_7740 = default;
if (_a7733.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a7733));
{ V _t7737 = Get(_a7733, "S");
S_7738 = _t7737; }
{ V _t7739 = Get(_a7733, "L");
L_7740 = _t7739; }
FD_7742 = Call(dec_24, V.Undef, ((V)("#9a6a14")), Lit(ref _sh[439], _ln[439], ((V)(0.6))));
FH_7743 = Call(dec_24, V.Undef, ((V)("#fff1b0")), Lit(ref _sh[440], _ln[440], ((V)(0.5))));
cx_7744 = (ToNum(Add(GetI(L_7740, 0), GetI(L_7740, 1))) / 2D);
cz_7745 = (ToNum(Add(GetI(L_7740, 4), GetI(L_7740, 5))) / 2D);
Call(rep_29, V.Undef, ((V)(8D)), Fn((V _arrowThis7753, int _argc7746, V i_7752, V _a7749, V _a7750, V _a7751, V[] _rest7747) => {
MC[] _mc7773 = _mc;
double a_7754 = 0;
V k_7755 = default;
a_7754 = (((ToNum(i_7752) / 8D) * 2D) * PI_22);
k_7755 = Fn((V _arrowThis7763, int _argc7756, V y_7762, V _a7759, V _a7760, V _a7761, V[] _rest7757) => {
double t_7764 = 0;
t_7764 = ((ToNum(y_7762) - 3D) / 28D);
return ((V)((2.8 * ((t_7764 < 0.25) ? (0.9 - ((0.28 * t_7764) / 0.25)) : ((t_7764 < 0.64) ? (0.62 + ((0.28 * (t_7764 - 0.25)) / 0.39)) : (0.9 + ((0.7 * (t_7764 - 0.64)) / 0.25)))))));
return default;
}, 1, "", true);
InvokeC(FD_7742, "line", ref _mc7773[654], InvokeC(Arr(((V)(5D)), ((V)(9D)), ((V)(13D)), ((V)(17D)), ((V)(20D))), "map", ref _mc7773[653], FnTup((V _arrowThis7772, int _argc7765, V y_7771, V _a7768, V _a7769, V _a7770, V[] _rest7766) => {
return new Tup(((V)((cx_7744 + (FdLibm.Cos(a_7754) * ToNum(Add(Call(k_7755, V.Undef, y_7771), ((V)(0.06)))))))), y_7771, ((V)((cz_7745 + (FdLibm.Sin(a_7754) * ToNum(Add(Call(k_7755, V.Undef, y_7771), ((V)(0.06)))))))));
}, 1, "", true)), Arr(((V)(FdLibm.Cos(a_7754))), ((V)(0D)), ((V)(FdLibm.Sin(a_7754)))), ((V)(0.35)));
InvokeC(FH_7743, "line", ref _mc7773[656], InvokeC(Arr(((V)(5D)), ((V)(9D)), ((V)(13D)), ((V)(17D)), ((V)(20D))), "map", ref _mc7773[655], FnTup((V _arrowThis7781, int _argc7774, V y_7780, V _a7777, V _a7778, V _a7779, V[] _rest7775) => {
return new Tup(((V)((cx_7744 + (FdLibm.Cos((a_7754 + 0.2)) * ToNum(Add(Call(k_7755, V.Undef, y_7780), ((V)(0.06)))))))), y_7780, ((V)((cz_7745 + (FdLibm.Sin((a_7754 + 0.2)) * ToNum(Add(Call(k_7755, V.Undef, y_7780), ((V)(0.06)))))))));
}, 1, "", true)), Arr(((V)(FdLibm.Cos((a_7754 + 0.2)))), ((V)(0D)), ((V)(FdLibm.Sin((a_7754 + 0.2))))), ((V)(0.2)));
return default;
}, 1, "", true));
Call(rep_29, V.Undef, ((V)(5D)), Fn((V _arrowThis7789, int _argc7782, V i_7788, V _a7785, V _a7786, V _a7787, V[] _rest7783) => {
MC[] _mc7792 = _mc;
double a_7790 = 0;
double aa_7791 = 0;
a_7790 = ((((-PI_22) / 2D) + ((ToNum(i_7788) - 2D) * 0.35)) + (((cz_7745 > 0D) ? PI_22 : 0D) * 0D));
aa_7791 = (FdLibm.Atan2(cz_7745, cx_7744) + ((ToNum(i_7788) - 2D) * 0.45));
InvokeC(FD_7742, "line", ref _mc7792[657], Arr(Arr(((V)((cx_7744 + (FdLibm.Cos(aa_7791) * 4.2)))), ((V)(26.5)), ((V)((cz_7745 + (FdLibm.Sin(aa_7791) * 4.2))))), Arr(((V)((cx_7744 + (FdLibm.Cos(aa_7791) * 3.4)))), ((V)(23D)), ((V)((cz_7745 + (FdLibm.Sin(aa_7791) * 3.4)))))), Arr(((V)(FdLibm.Cos(aa_7791))), ((V)(0D)), ((V)(FdLibm.Sin(aa_7791)))), ((V)(0.5)), ((V)(1D)));
return default;
}, 1, "", true));
Call(on_7567, V.Undef, S_7738, Arr(FD_7742, FH_7743));
return default;
}, 1, "", true));
top_7571 = InvokeC(B_7569, "find", ref _mc7593[660], Fn((V _arrowThis7809, int _argc7802, V b_7808, V _a7805, V _a7806, V _a7807, V[] _rest7803) => {
IC[] _ic7810 = _ic;
return (((SEqS(GetC(GetC(b_7808, "S", ref _ic7810[1137]), "mat", ref _ic7810[1138]), "cer") && (System.Math.Abs((ToNum(GetI(GetC(b_7808, "L", ref _ic7810[1139]), 3)) - 40.8)) < 0.8)) && ((ToNum(GetI(GetC(b_7808, "L", ref _ic7810[1140]), 1)) - ToNum(GetI(GetC(b_7808, "L", ref _ic7810[1141]), 0))) > 100D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(top_7571)) {
V GW_7811 = default;
V GR_7812 = default;
GW_7811 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[441], _ln[441], ((V)(0.55))));
GR_7812 = Call(dec_24, V.Undef, ((V)("#d9a84a")), Lit(ref _sh[442], _ln[442], ((V)(0.45))));
InvokeC(Call(caps_50, V.Undef, GetC(top_7571, "S", ref _ic7730[1144]), ((V)(2D))), "forEach", ref _mc7593[667], Fn((V _arrowThis7820, int _argc7813, V F_7819, V _a7816, V _a7817, V _a7818, V[] _rest7814) => {
MC[] _mc7822 = _mc;
IC[] _ic7823 = _ic;
V G_7821 = default;
G_7821 = Call(fr2_39, V.Undef, F_7819);
InvokeC(GW_7811, "line", ref _mc7822[663], Arr(InvokeC(G_7821, "at", ref _mc7822[661], ((V)((-40D))), ((V)((-14D)))), InvokeC(G_7821, "at", ref _mc7822[662], ((V)((-22D))), ((V)((-20D))))), GetC(G_7821, "n", ref _ic7823[1142]), ((V)(1.2)), ((V)(1D)));
InvokeC(GW_7811, "line", ref _mc7822[666], Arr(InvokeC(G_7821, "at", ref _mc7822[664], ((V)(26D)), ((V)(16D))), InvokeC(G_7821, "at", ref _mc7822[665], ((V)(40D)), ((V)(10D)))), GetC(G_7821, "n", ref _ic7823[1143]), ((V)(0.8)), ((V)(1D)));
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, GetC(top_7571, "S", ref _ic7730[1149]), ((V)(1D))), "forEach", ref _mc7593[670], Fn((V _arrowThis7831, int _argc7824, V F_7830, V _a7827, V _a7828, V _a7829, V[] _rest7825) => {
MC[] _mc7841 = _mc;
IC[] _ic7832 = _ic;
if ((System.Math.Abs(ToNum(GetI(GetC(F_7830, "n", ref _ic7832[1145]), 1))) < 0.3)) {
InvokeC(GR_7812, "line", ref _mc7841[669], InvokeC(Arr(GetI(GetC(F_7830, "q", ref _ic7832[1146]), 0), GetI(GetC(F_7830, "q", ref _ic7832[1147]), 1)), "map", ref _mc7841[668], FnTup((V _arrowThis7840, int _argc7833, V p_7839, V _a7836, V _a7837, V _a7838, V[] _rest7834) => {
return CallT(add_30, V.Undef, p_7839, Arr(((V)(0D)), ((V)(0.4)), ((V)(0D))));
}, 1, "", true)), GetC(F_7830, "n", ref _ic7832[1148]), ((V)(0.25)));
}
return default;
}, 1, "", true));
Call(on_7567, V.Undef, GetC(top_7571, "S", ref _ic7730[1150]), Arr(GW_7811, GR_7812));
}
InvokeC(InvokeC(o_7564, "filter", ref _mc7593[672], Fn((V _arrowThis7873, int _argc7866, V S_7872, V _a7869, V _a7870, V _a7871, V[] _rest7867) => {
IC[] _ic7874 = _ic;
return ((((S_7872 is var _t7875 && !Truthy(_t7875) ? _t7875 : GetC(S_7872, "pts", ref _ic7874[1151])) is var _t7876 && !Truthy(_t7876) ? _t7876 : (!GetC(S_7872, "op", ref _ic7874[1152]).IsNullish ? V.True : V.False)) is var _t7877 && !Truthy(_t7877) ? _t7877 : (LtN(GetC(S_7872, "op", ref _ic7874[1153]), 0.6) ? V.True : V.False)) is var _t7878 && !Truthy(_t7878) ? _t7878 : (SEqS(GetC(S_7872, "mat", ref _ic7874[1154]), "cer") ? V.True : V.False));
}, 1, "", true)), "forEach", ref _mc7593[673], Fn((V _arrowThis7849, int _argc7842, V S_7848, V _a7845, V _a7846, V _a7847, V[] _rest7843) => {
Tup L_7850 = default;
double cx_7851 = 0;
double cz_7852 = 0;
double r_7853 = 0;
V FC_7854 = default;
V FD_7855 = default;
L_7850 = CallT(bbS_38, V.Undef, S_7848);
cx_7851 = (ToNum(Add(L_7850.Get(0), L_7850.Get(1))) / 2D);
cz_7852 = (ToNum(Add(L_7850.Get(4), L_7850.Get(5))) / 2D);
r_7853 = ((ToNum(L_7850.Get(1)) - ToNum(L_7850.Get(0))) / 2D);
if (((r_7853 > 7D) || ((ToNum(L_7850.Get(3)) - ToNum(L_7850.Get(2))) < 3D))) {
return default;
}
FC_7854 = Call(dec_24, V.Undef, ((V)("#ffffff")), Lit(ref _sh[443], _ln[443], ((V)(0.6))));
FD_7855 = Call(dec_24, V.Undef, ((V)("#9ab8c8")), Lit(ref _sh[444], _ln[444], ((V)(0.45))));
Call(rep_29, V.Undef, ((V)(10D)), Fn((V _arrowThis7863, int _argc7856, V i_7862, V _a7859, V _a7860, V _a7861, V[] _rest7857) => {
MC[] _mc7865 = _mc;
double a_7864 = 0;
a_7864 = (((ToNum(i_7862) / 10D) * 2D) * PI_22);
InvokeC((NumTruthy((ToNum(i_7862) % 2D)) ? FD_7855 : FC_7854), "line", ref _mc7865[671], Arr(Arr(((V)((cx_7851 + (FdLibm.Cos(a_7864) * ((r_7853 * 0.92) + 0.05))))), Add(L_7850.Get(2), ((V)(0.6))), ((V)((cz_7852 + (FdLibm.Sin(a_7864) * ((r_7853 * 0.92) + 0.05)))))), Arr(((V)((cx_7851 + (FdLibm.Cos(a_7864) * ((r_7853 * 0.98) + 0.05))))), Add(L_7850.Get(2), ((V)(((ToNum(L_7850.Get(3)) - ToNum(L_7850.Get(2))) * 0.55)))), ((V)((cz_7852 + (FdLibm.Sin(a_7864) * ((r_7853 * 0.98) + 0.05))))))), Arr(((V)(FdLibm.Cos(a_7864))), ((V)(0D)), ((V)(FdLibm.Sin(a_7864)))), ((V)(0.28)));
return default;
}, 1, "", true));
Call(ringD_99, V.Undef, FC_7854, ((V)(cx_7851)), ((V)(cz_7852)), ((V)((r_7853 * 0.96))), ((V)((ToNum(L_7850.Get(3)) - 0.2))), ((V)(0.3)), ((V)(20D)));
Call(on_7567, V.Undef, S_7848, Arr(FD_7855, FC_7854));
return default;
}, 1, "", true));
InvokeC(InvokeC(o_7564, "filter", ref _mc7593[674], Fn((V _arrowThis7896, int _argc7889, V S_7895, V _a7892, V _a7893, V _a7894, V[] _rest7890) => {
IC[] _ic7897 = _ic;
return ((S_7895 is var _t7898 && !Truthy(_t7898) ? _t7898 : GetC(S_7895, "pts", ref _ic7897[1155])) is var _t7899 && !Truthy(_t7899) ? _t7899 : (SEqS(GetC(S_7895, "col", ref _ic7897[1156]), "#b8692a") ? V.True : V.False));
}, 1, "", true)), "forEach", ref _mc7593[675], Fn((V _arrowThis7886, int _argc7879, V S_7885, V _a7882, V _a7883, V _a7884, V[] _rest7880) => {
Tup L_7887 = default;
V WS_7888 = default;
L_7887 = CallT(bbS_38, V.Undef, S_7885);
WS_7888 = Call(dec_24, V.Undef, ((V)("#e8a660")), Lit(ref _sh[445], _ln[445], ((V)(0.8))));
Call(spot_25, V.Undef, WS_7888, Arr(((V)(((ToNum(Add(L_7887.Get(0), L_7887.Get(1))) / 2D) - 0.5))), Add(L_7887.Get(3), ((V)(0.05))), ((V)(((ToNum(Add(L_7887.Get(4), L_7887.Get(5))) / 2D) - 0.4)))), Y3_37, ((V)(((ToNum(L_7887.Get(1)) - ToNum(L_7887.Get(0))) * 0.3))), ((V)(((ToNum(L_7887.Get(5)) - ToNum(L_7887.Get(4))) * 0.22))), ((V)(0D)), ((V)(10D)));
Call(on_7567, V.Undef, S_7885, Arr(WS_7888));
return default;
}, 1, "", true));
bk_7572 = InvokeC(InvokeC(InvokeC(o_7564, "filter", ref _mc7593[677], Fn((V _arrowThis7928, int _argc7921, V S_7927, V _a7924, V _a7925, V _a7926, V[] _rest7922) => {
IC[] _ic7929 = _ic;
return (((S_7927 is var _t7930 && !Truthy(_t7930) ? _t7930 : GetC(S_7927, "pts", ref _ic7929[1164])) is var _t7931 && !Truthy(_t7931) ? _t7931 : GetLen(GetC(S_7927, "pts", ref _ic7929[1165]))) is var _t7932 && !Truthy(_t7932) ? _t7932 : (!SEqN(GetC(S_7927, "cv", ref _ic7929[1166]), 0D) ? V.True : V.False));
}, 1, "", true)), "map", ref _mc7593[678], Fn((V _arrowThis7920, int _argc7913, V S_7919, V _a7916, V _a7917, V _a7918, V[] _rest7914) => {
return Lit(ref _sh[446], _ln[446], S_7919, Call(bbS_38, V.Undef, S_7919));
}, 1, "", true)), "find", ref _mc7593[679], Fn((V _arrowThis7907, int _argc7900, V b_7906, V _a7903, V _a7904, V _a7905, V[] _rest7901) => {
MC[] _mc7909 = _mc;
IC[] _ic7908 = _ic;
return (((InvokeC(NewRegExp(RX1, "^#[6-8]", ""), "test", ref _mc7909[676], GetC(GetC(b_7906, "S", ref _ic7908[1157]), "col", ref _ic7908[1158])) is var _t7910 && !Truthy(_t7910) ? _t7910 : (((ToNum(GetI(GetC(b_7906, "L", ref _ic7908[1159]), 3)) - ToNum(GetI(GetC(b_7906, "L", ref _ic7908[1160]), 2))) < 5D) ? V.True : V.False)) is var _t7911 && !Truthy(_t7911) ? _t7911 : (((ToNum(GetI(GetC(b_7906, "L", ref _ic7908[1161]), 1)) - ToNum(GetI(GetC(b_7906, "L", ref _ic7908[1162]), 0))) > 14D) ? V.True : V.False)) is var _t7912 && !Truthy(_t7912) ? _t7912 : (GtN(GetI(GetC(b_7906, "L", ref _ic7908[1163]), 2), 40D) ? V.True : V.False));
}, 1, "", true));
if (Truthy(bk_7572)) {
V GT_7933 = default;
GT_7933 = Call(dec_24, V.Undef, ((V)("#f0c24a")), Lit(ref _sh[447], _ln[447], ((V)(1D))));
InvokeC(Call(caps_50, V.Undef, GetC(bk_7572, "S", ref _ic7730[1171]), ((V)(2D))), "forEach", ref _mc7593[696], Fn((V _arrowThis7941, int _argc7934, V F_7940, V _a7937, V _a7938, V _a7939, V[] _rest7935) => {
MC[] _mc7943 = _mc;
IC[] _ic7944 = _ic;
V G_7942 = default;
G_7942 = Call(fr2_39, V.Undef, F_7940);
InvokeC(GT_7933, "line", ref _mc7943[682], Arr(InvokeC(G_7942, "at", ref _mc7943[680], ((V)((-5D))), ((V)(3D))), InvokeC(G_7942, "at", ref _mc7943[681], ((V)(5D)), ((V)(3D)))), GetC(G_7942, "n", ref _ic7944[1167]), ((V)(0.6)));
InvokeC(GT_7933, "line", ref _mc7943[685], Arr(InvokeC(G_7942, "at", ref _mc7943[683], ((V)((-4D))), ((V)(1.6))), InvokeC(G_7942, "at", ref _mc7943[684], ((V)(4D)), ((V)(1.6)))), GetC(G_7942, "n", ref _ic7944[1168]), ((V)(0.3)));
Call(spot_25, V.Undef, GT_7933, InvokeC(G_7942, "at", ref _mc7943[686], ((V)(0D)), ((V)((-1.2)))), GetC(G_7942, "n", ref _ic7944[1169]), ((V)(1.6)), ((V)(1.6)), ((V)(0D)), ((V)(10D)));
InvokeC(GT_7933, "line", ref _mc7943[695], InvokeC(InvokeC(Call(rep_29, V.Undef, ((V)(9D)), Fn((V _arrowThis7952, int _argc7945, V i_7951, V _a7948, V _a7949, V _a7950, V[] _rest7946) => {
MC[] _mc7953 = _mc;
return InvokeC(G_7942, "at", ref _mc7953[692], ((V)(((-6.5) + (ToNum(i_7951) * 0D)))), ((V)(0D)));
}, 1, "", true)), "slice", ref _mc7943[693], ((V)(0D)), ((V)(0D))), "concat", ref _mc7943[694], Arr(InvokeC(G_7942, "at", ref _mc7943[687], ((V)((-6.6))), ((V)((-5D)))), InvokeC(G_7942, "at", ref _mc7943[688], ((V)(6.6)), ((V)((-5D)))), InvokeC(G_7942, "at", ref _mc7943[689], ((V)(6.6)), ((V)(5.4))), InvokeC(G_7942, "at", ref _mc7943[690], ((V)((-6.6))), ((V)(5.4))), InvokeC(G_7942, "at", ref _mc7943[691], ((V)((-6.6))), ((V)((-5D)))))), GetC(G_7942, "n", ref _ic7944[1170]), ((V)(0.25)));
return default;
}, 1, "", true));
Call(on_7567, V.Undef, GetC(bk_7572, "S", ref _ic7730[1172]), Arr(GT_7933));
}
return default;
}, 2, "", true)), ref _ic115[1173]);
SetC(RD_8, "SET25", Lit(ref _sh[474], _ln[474], Lit(ref _sh[448], _ln[448], ((V)("pouf25")), ((V)("A round floor pouf that squishes when you sit on it, with a piped welt round the middle, a gathered button on top and a little pull loop. Each colour has its own fabric: chunky cable knit, macram\u00e9 cord with knots and fringe, soft velvet, stitched leather panels or nubby boucl\u00e9."))), Lit(ref _sh[449], _ln[449], ((V)("lux25")), ((V)("A gilded rococo coffee table: an oval white marble top with polished glints over a gold-leaf apron carved with C-scrolls and bead rows, on fluted cabriole legs. A cut-crystal whisky decanter and tumblers on a gold tray, roses, and a leather book with a gilt title."))), Lit(ref _sh[450], _ln[450], ((V)("chester25V2")), ((V)("A deep-buttoned chesterfield in emerald crushed velvet with a soft nap, self piping on the seats and scroll fronts, on ringed walnut bun feet. Two mustard velvet pillows with piping and corner tassels, a chunky oatmeal knit throw over one arm and a paperback left open on the other."))), Lit(ref _sh[451], _ln[451], ((V)("chester25L2")), ((V)("A deep-buttoned chesterfield in pebbled cognac leather, rubbed to a warm patina on the seat fronts and scroll tops, with soft creases where you sit. Dark welts with cream saddle stitching, brass nailheads, turned walnut bun feet, tartan pillows, a red tartan wool throw over one arm and a gilt-banded leather book with reading glasses on the other."))), Lit(ref _sh[452], _ln[452], ((V)("chester25B2")), ((V)("An ivory channel-tufted sofa in nubby boucl\u00e9 on a Calacatta marble plinth with grey and gold veins and a brushed brass band. Mustard velvet pillows, a fluffy sheepskin over one arm and a travertine tray with a lit candle and matches on the other."))), Lit(ref _sh[453], _ln[453], ((V)("alab25b")), ((V)("A totem of six alabaster stones with amber and white veins running round them, cloudy inclusions, hairline cracks and a warm glow from inside, on grooved bronze spacers over a patinated, hand-chiselled bronze base, with a cord and inline dimmer."))), Lit(ref _sh[454], _ln[454], ((V)("spool25")), ((V)("An old cable spool coffee table: layered plywood with rust round the bolts, splinters and stencilled letters, black cable still wound round the drum. A succulent in a tomato tin, a folded newspaper, a stack of wooden coasters and a mug on top."))), Lit(ref _sh[455], _ln[455], ((V)("torch25"))), Lit(ref _sh[456], _ln[456], ((V)("cloudPit25")), ((V)("A curved pit sofa of five puffy boucl\u00e9 modules on oak plinths, each seat with a piped welt, nubby loops all over, a chunky-knit mustard throw over the middle back cushion, a rust cable-knit pillow with pompoms and a fluffy faux-fur pillow."))), Lit(ref _sh[457], _ln[457], ((V)("box25")), ((V)("An old moving box turned footrest: corrugated cardboard held shut with silver duct tape, THIS SIDE UP arrows, a red FRAGILE stamp, a shipping label with a barcode, a crushed corner taped back up, a coffee ring and a water-stained bottom. A folded fleece blanket and the TV remote sit on top."))), Lit(ref _sh[458], _ln[458], ((V)("papasan25")), ((V)("A papasan on a black and brass swivel base: a woven rattan bowl with wrapped rim, a deep velvet cushion with pleats running into buttons, a welt round the edge and a piped velvet back pillow. A gold tassel hangs off the rim."))), Lit(ref _sh[459], _ln[459], ((V)("cattree25")), ((V)("A pet climbing tree of real birch logs with white bark and black marks on a felt base: a sisal-wrapped scratching post, a felt cave with a round door, felt beds with paw prints on the platforms, felt leaves on the logs and a red felt ball on a cord."))), Lit(ref _sh[460], _ln[460], ((V)("fold25")), ((V)("A grey metal folding chair that doesn\u2019t match anything: a scratched pine seat with a carved heart and a water ring, a back slat painted teal and chipped down to the wood with a star sticker, rusty spots on the legs, rubber feet (one is missing) and a red gingham pillow tied on with bows."))), Lit(ref _sh[461], _ln[461], ((V)("wing25")), ((V)("A mid-century wingback in mustard wool tweed flecked with rust, cream and olive, with button-tufted back, self piping on every edge and tapered walnut legs with brass tips. A rust knit throw hangs over one arm."))), Lit(ref _sh[462], _ln[462], ((V)("plaid25")), ((V)("A lumpy thrift-store two-seater in faded brown tartan with green bands and mustard lines, pilled all over. Saggy seats with dents and creases, a spring poking out of one cushion, a duct-tape X, a coffee ring, a corduroy patch sewn on the back, a threadbare arm, one odd wooden leg and a granny-square pillow."))), Lit(ref _sh[463], _ln[463], ((V)("scandi25")), ((V)("A clean Scandinavian three-seater in heathered grey woven fabric with piped welts, button-tufted back cushions and tapered oak legs on an oak rail. A mustard rib-knit pillow, a white pillow with a black zigzag print and an oatmeal waffle-knit throw over one arm."))), Lit(ref _sh[464], _ln[464], ((V)("cognac25")), ((V)("An L-shaped sectional in full-grain cognac leather with a chaise, rubbed to a warm patina on the seats and arms, soft creases, dark welts with cream saddle stitching. A cream boucl\u00e9 pillow, a charcoal herringbone wool pillow and a striped grey wool blanket folded across the chaise."))), Lit(ref _sh[465], _ln[465], ((V)("bio25"))), Lit(ref _sh[466], _ln[466], ((V)("terra25x"))), Lit(ref _sh[467], _ln[467], ((V)("chrono25x"))), Lit(ref _sh[468], _ln[468], ((V)("lev25x"))), Lit(ref _sh[469], _ln[469], ((V)("ikebana25x"))), Lit(ref _sh[470], _ln[470], ((V)("shear25")), ((V)("A low lounge chair in sculpted walnut with flowing grain, little knots and fine edge grain on every piece, holding fluffy cream shearling cushions. Two cognac leather straps run over the back with brass buckles."))), Lit(ref _sh[471], _ln[471], ((V)("lev25")), ((V)("Levitating")), ((V)("A cloud-soft cashmere sofa in fine rib-knit with cable-knit back cushions, floating above a black-glass magnetic pad. The smart-gel seats glow with warm heat nodes and a touch dial sets the warmth; a caramel cashmere throw with fringe drapes over one arm. Magnetic rings rise under it and warm air shimmers over the seats."))), Lit(ref _sh[472], _ln[472], ((V)("chester25")), ((V)("A grand four-seat chesterfield in crushed royal velvet with deep tufting, gold piping and gold nailheads, on a gold-leaf apron with bullion fringe and gilded bun feet. A carved gilt shell crest with acanthus scrolls crowns the back; gold damask pillows and an emerald bolster embroidered with a crown and gold tassels."))), Lit(ref _sh[473], _ln[473], ((V)("throne25")), ((V)("Floating")), ((V)("A floating lounge throne with a gloss carbon-fibre twill shell, quilted perforated leather seat and back with stitched welts, cyan LED loops on the scrolls and wings, speakers in the wings and a glowing crest on the back. Two gyro rings orbit it over a black-glass magnetic pad.")))), ref _ic115[1174]);
edit24_114 = GetC(RD_8, "edit", ref _ic115[1175]);
SetC(RD_8, "edit", Fn((V _arrowThis7961, int _argc7954, V rows_7960, V _a7957, V _a7958, V _a7959, V[] _rest7955) => {
MC[] _mc7971 = _mc;
return InvokeC(Call(edit24_114, V.Undef, rows_7960), "map", ref _mc7971[697], Fn((V _arrowThis7969, int _argc7962, V r_7968, V _a7965, V _a7966, V _a7967, V[] _rest7963) => {
IC[] _ic7970 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET25", ref _ic7970[1178]), GetC(r_7968, "id", ref _ic7970[1179]))) ? Object_assign(NewObj(0).V, r_7968, GetK(GetC(RD_8, "SET25", ref _ic7970[1176]), GetC(r_7968, "id", ref _ic7970[1177]))) : r_7968);
}, 1, "", true));
}, 1, "", true), ref _ic115[1180]);
SetC(RD_8, "H25", Lit(ref _sh[475], _ln[475], fr2_39, clip_42, hatch_45, wavy_46, outline_47, dots_48, ringL_49, caps_50, sides_51, padFx_53, gyro_63, bbS_38), ref _ic115[1181]);
SetC(RD_8, "PLUS25", ((V)(1D)), ref _ic115[1182]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
