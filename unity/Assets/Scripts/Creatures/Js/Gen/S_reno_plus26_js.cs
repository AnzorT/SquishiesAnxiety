// reno-plus26.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus26_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(333);
_mc = NewMC(282);
_sh = new Shape[248];
_ln = new string[][] {
new string[] { "build" },
new string[] { "build" },
new string[] { "n", "AW", "Wd", "xl", "xr", "BZ0", "BZ1", "ZF", "RT", "ST", "CT", "TOP", "rollY", "rB" },
new string[] { "k", "n", "mat", "shine", "noOut" },
new string[] { "sx" },
new string[] { "sz" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "S", "L" },
new string[] { "wrap", "build" },
new string[] { "x", "z", "h" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "mat", "shine" },
new string[] { "n", "mat" },
new string[] { "n", "mat", "shine", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "rz", "rg", "mat" },
new string[] { "q", "n" },
new string[] { "faces", "pts", "col", "cv", "zb", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "sy", "sz", "k", "n", "soft", "shine", "mat" },
new string[] { "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "mat", "soft" },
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
new string[] { "k", "n", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "noOut" },
new string[] { "w", "d", "round", "act", "seats", "build" },
new string[] { "k", "h", "i", "y" },
new string[] { "y", "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "r", "bev", "yaw", "mat" },
new string[] { "n", "mat", "rg" },
new string[] { "k", "n", "mat", "shine" },
new string[] { "n", "mat", "yaw", "rg" },
new string[] { "sy", "sz", "k", "n", "mat", "shine" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "shine", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit", "op" },
new string[] { "n" },
new string[] { "defs", "front" },
new string[] { "w", "d", "round", "glow", "build", "fx" },
new string[] { "star", "heart" },
new string[] { "x", "z" },
new string[] { "r", "bev", "yaw", "mat" },
new string[] { "n", "r", "u", "c" },
new string[] { "n", "r", "u", "c" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "r", "e1", "e2", "col", "w", "tk" },
new string[] { "r", "e1", "e2", "col", "w" },
new string[] { "r", "e1", "e2", "col", "w", "dots" },
new string[] { "b", "f" },
new string[] { "b", "f" },
new string[] { "r", "mat", "shine", "bev" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "shine" },
new string[] { "op" },
new string[] { "n", "shine", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "shine" },
new string[] { "op" },
new string[] { "n" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "S", "c", "r", "ry" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "S", "c", "r", "ry" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "q", "n" },
new string[] { "sh", "ph" },
new string[] { "q", "n" },
new string[] { "sh", "ph" },
new string[] { "k", "n", "shine", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "build", "wrap" },
new string[] { "defs", "under", "front" },
new string[] { "w", "d", "small", "topH", "build", "layers", "fx" },
new string[] { "op" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sy", "sz", "k", "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sz", "k", "n", "mat", "noOut" },
new string[] { "sz", "k", "n", "mat", "noOut" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "k", "n", "mat" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n", "mat", "shine" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "k", "n" },
new string[] { "sx", "k", "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "sh", "ph" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "yaw", "op", "mat", "noOut" },
new string[] { "r", "yaw", "op", "mat", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "k", "n", "shine", "noOut" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "fx" },
new string[] { "sy", "k", "n", "shine", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sy", "k", "n", "shine", "mat", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit", "op" },
new string[] { "r", "shine", "noOut" },
new string[] { "sy", "k", "n", "shine", "mat", "noOut" },
new string[] { "op" },
new string[] { "sh" },
new string[] { "op" },
new string[] { "n", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n", "shine", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n", "shine", "noOut" },
new string[] { "build" },
new string[] { "zs", "w", "d" },
new string[] { "x", "z" },
new string[] { "x", "z", "h" },
new string[] { "spec", "note" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "spec", "colors", "note" },
new string[] { "spec", "note" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "spec", "colors", "note" },
new string[] { "spec", "note" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec" },
new string[] { "LIV-120", "LIV-050", "LIV-062", "LIV-107", "LIV-056", "LIV-007", "LIV-047", "LIV-067", "LIV-087", "LIV-068", "LIV-111", "LIV-083", "LIV-088", "LIV-100" }
};
Call(Named(boot_98 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic90 = _ic;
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
RD_8 = GetC(GV("window", ref _ic90[0]), "RenoDraw", ref _ic90[1]);
X_9 = GetC(GV("window", ref _ic90[2]), "House3D", ref _ic90[3]);
if (!(Truthy((((((((RD_8 is var _t91 && !Truthy(_t91) ? _t91 : GetC(RD_8, "PLUS25", ref _ic90[4])) is var _t92 && !Truthy(_t92) ? _t92 : GetC(RD_8, "H25", ref _ic90[5])) is var _t93 && !Truthy(_t93) ? _t93 : GetC(RD_8, "H24", ref _ic90[6])) is var _t94 && !Truthy(_t94) ? _t94 : GetC(RD_8, "H22", ref _ic90[7])) is var _t95 && !Truthy(_t95) ? _t95 : GetC(RD_8, "H16", ref _ic90[8])) is var _t96 && !Truthy(_t96) ? _t96 : X_9) is var _t97 && !Truthy(_t97) ? _t97 : GetC(X_9, "K", ref _ic90[9]))))) {
Call(GV("setTimeout", ref _ic90[10]), V.Undef, boot_98.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS26", ref _ic90[11]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic90[12]);
{ V _t99 = K_10;
if (_t99.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t99));
{ V _t100 = Get(_t99, "solid");
solid_11 = _t100; }
{ V _t101 = Get(_t99, "ball");
ball_12 = _t101; }
{ V _t102 = Get(_t99, "box");
box_13 = _t102; }
{ V _t103 = Get(_t99, "cyl");
cyl_14 = _t103; }
{ V _t104 = Get(_t99, "arcW");
arcW_15 = _t104; }
{ V _t105 = Get(_t99, "disc");
disc_16 = _t105; }
{ V _t106 = Get(_t99, "pillowZ");
pillowZ_17 = _t106; }
{ V _t107 = Get(_t99, "shade");
shade_18 = _t107; }
{ V _t108 = Get(_t99, "mix");
mix_19 = _t108; }
{ V _t109 = Get(_t99, "f1");
f1_20 = _t109; } }
N_21 = GetC(RD_8, "N", ref _ic90[13]);
PI_22 = System.Math.PI;
GOLD_23 = ((V)("#e2b14a"));
BR_24 = ((V)("#d4a548"));
SA_25 = GetC(X_9, "SA", ref _ic90[14]);
CA_26 = GetC(X_9, "CA", ref _ic90[15]);
{ V _t110 = GetC(RD_8, "H24", ref _ic90[16]);
if (_t110.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t110));
{ V _t111 = Get(_t110, "dec");
dec_27 = _t111; }
{ V _t112 = Get(_t110, "spot");
spot_28 = _t112; }
{ V _t113 = Get(_t110, "elP");
elP_29 = _t113; }
{ V _t114 = Get(_t110, "wv");
wv_30 = _t114; }
{ V _t115 = Get(_t110, "at");
at_31 = _t115; }
{ V _t116 = Get(_t110, "ringY");
ringY_32 = _t116; } }
{ V _t117 = GetC(RD_8, "H22", ref _ic90[17]);
if (_t117.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t117));
{ V _t118 = Get(_t117, "glue");
glue_33 = _t118; }
{ V _t119 = Get(_t117, "R0");
R0_34 = _t119; } }
{ V _t120 = GetC(RD_8, "H16", ref _ic90[18]);
if (_t120.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t120));
{ V _t121 = Get(_t120, "rep");
rep_35 = _t121; }
{ V _t122 = Get(_t120, "rod");
rod_36 = _t122; }
{ V _t123 = Get(_t120, "pipe");
pipe_37 = _t123; }
{ V _t124 = Get(_t120, "tilt");
tilt_38 = _t124; }
{ V _t125 = Get(_t120, "M_");
M__39 = _t125; }
{ V _t126 = Get(_t120, "W_");
W__40 = _t126; }
{ V _t127 = Get(_t120, "F_");
F__41 = _t127; }
{ V _t128 = Get(_t120, "PL");
PL_42 = _t128; }
{ V _t129 = Get(_t120, "em");
em_43 = _t129; }
{ V _t130 = Get(_t120, "bobA");
bobA_44 = _t130; } }
{ V _t131 = GetC(RD_8, "H25", ref _ic90[19]);
if (_t131.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t131));
{ V _t132 = Get(_t131, "fr2");
fr2_45 = _t132; }
{ V _t133 = Get(_t131, "hatch");
hatch_46 = _t133; }
{ V _t134 = Get(_t131, "wavy");
wavy_47 = _t134; }
{ V _t135 = Get(_t131, "outline");
outline_48 = _t135; }
{ V _t136 = Get(_t131, "dots");
dots_49 = _t136; }
{ V _t137 = Get(_t131, "caps");
caps_50 = _t137; }
{ V _t138 = Get(_t131, "sides");
sides_51 = _t138; }
{ V _t139 = Get(_t131, "bbS");
bbS_52 = _t139; } }
add_53 = FnTup((V _arrowThis148, int _argc140, V a_146, V b_147, V _a144, V _a145, V[] _rest141) => {
return new Tup(Add(GetI(a_146, 0), GetI(b_147, 0)), Add(GetI(a_146, 1), GetI(b_147, 1)), Add(GetI(a_146, 2), GetI(b_147, 2)));
}, 2, "", true);
sub_54 = FnTup((V _arrowThis157, int _argc149, V a_155, V b_156, V _a153, V _a154, V[] _rest150) => {
return new Tup(((V)((ToNum(GetI(a_155, 0)) - ToNum(GetI(b_156, 0))))), ((V)((ToNum(GetI(a_155, 1)) - ToNum(GetI(b_156, 1))))), ((V)((ToNum(GetI(a_155, 2)) - ToNum(GetI(b_156, 2))))));
}, 2, "", true);
mul_55 = FnTup((V _arrowThis166, int _argc158, V a_164, V k_165, V _a162, V _a163, V[] _rest159) => {
return new Tup(((V)((ToNum(GetI(a_164, 0)) * ToNum(k_165)))), ((V)((ToNum(GetI(a_164, 1)) * ToNum(k_165)))), ((V)((ToNum(GetI(a_164, 2)) * ToNum(k_165)))));
}, 2, "", true);
cr_56 = FnTup((V _arrowThis175, int _argc167, V a_173, V b_174, V _a171, V _a172, V[] _rest168) => {
return new Tup(((V)(((ToNum(GetI(a_173, 1)) * ToNum(GetI(b_174, 2))) - (ToNum(GetI(a_173, 2)) * ToNum(GetI(b_174, 1)))))), ((V)(((ToNum(GetI(a_173, 2)) * ToNum(GetI(b_174, 0))) - (ToNum(GetI(a_173, 0)) * ToNum(GetI(b_174, 2)))))), ((V)(((ToNum(GetI(a_173, 0)) * ToNum(GetI(b_174, 1))) - (ToNum(GetI(a_173, 1)) * ToNum(GetI(b_174, 0)))))));
}, 2, "", true);
nz_57 = FnTup((V _arrowThis183, int _argc176, V a_182, V _a179, V _a180, V _a181, V[] _rest177) => {
V L_184 = default;
L_184 = (((V)(Hypot(ToNum(GetI(a_182, 0)), ToNum(GetI(a_182, 1)), ToNum(GetI(a_182, 2))))) is var _t185 && Truthy(_t185) ? _t185 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(a_182, 0)) / ToNum(L_184)))), ((V)((ToNum(GetI(a_182, 1)) / ToNum(L_184)))), ((V)((ToNum(GetI(a_182, 2)) / ToNum(L_184)))));
return default;
}, 1, "", true);
X3_58 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)));
Y3_59 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
Z3_60 = Arr(((V)(0D)), ((V)(0D)), ((V)(1D)));
mvPts_61 = Fn((V _arrowThis194, int _argc186, V S_192, V f_193, V _a190, V _a191, V[] _rest187) => {
MC[] _mc208 = _mc;
IC[] _ic197 = _ic;
V seen_195 = default;
V mv_196 = default;
seen_195 = New(GV("Set", ref _ic197[20]));
mv_196 = Fn((V _arrowThis205, int _argc198, V p_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc207 = _mc;
Tup q_206 = default;
if (Truthy(InvokeC(seen_195, "has", ref _mc207[0], p_204))) {
return default;
}
InvokeC(seen_195, "add", ref _mc207[1], p_204);
q_206 = CallT(f_193, V.Undef, p_204);
SetIdx(p_204, 0D, q_206.Get(0));
SetIdx(p_204, 1D, q_206.Get(1));
SetIdx(p_204, 2D, q_206.Get(2));
return default;
}, 1, "", true);
InvokeC(GetC(S_192, "pts", ref _ic197[21]), "forEach", ref _mc208[2], mv_196);
InvokeC(GetC(S_192, "faces", ref _ic197[23]), "forEach", ref _mc208[4], Fn((V _arrowThis216, int _argc209, V F_215, V _a212, V _a213, V _a214, V[] _rest210) => {
MC[] _mc218 = _mc;
IC[] _ic217 = _ic;
return InvokeC(GetC(F_215, "q", ref _ic217[22]), "forEach", ref _mc218[3], mv_196);
}, 1, "", true));
return default;
}, 2, "", true);
drop_62 = Fn((V _arrowThis227, int _argc219, V o_225, V pred_226, V _a223, V _a224, V[] _rest220) => {
MC[] _mc230 = _mc;
IC[] _ic231 = _ic;
V del_228 = default;
double g_229 = 0;
del_228 = New(GV("Set", ref _ic231[24]), InvokeC(o_225, "filter", ref _mc230[5], pred_226));
g_229 = 1D;
while (NumTruthy(g_229)) {
g_229 = 0D;
InvokeC(o_225, "forEach", ref _mc230[9], Fn((V _arrowThis239, int _argc232, V S_238, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc241 = _mc;
IC[] _ic240 = _ic;
if (Truthy(((GetC(S_238, "par", ref _ic240[25]) is var _t242 && !Truthy(_t242) ? _t242 : InvokeC(del_228, "has", ref _mc241[6], GetC(S_238, "par", ref _ic240[26]))) is var _t243 && !Truthy(_t243) ? _t243 : (!(Truthy(InvokeC(del_228, "has", ref _mc241[7], S_238))) ? V.True : V.False)))) {
InvokeC(del_228, "add", ref _mc241[8], S_238);
g_229 = 1D;
}
return default;
}, 1, "", true));
}
{
double i_244 = 0;
i_244 = (ToNum(GetLen(o_225)) - 1D);
while (true) {
if (!((i_244 >= 0D))) break;
if (Truthy(InvokeC(del_228, "has", ref _mc230[10], GetIdx(o_225, i_244)))) {
InvokeC(o_225, "splice", ref _mc230[11], ((V)(i_244)), ((V)(1D)));
}
i_244--;
}
}
return default;
}, 2, "", true);
cen_63 = FnTup((V _arrowThis253, int _argc246, V S_252, V _a249, V _a250, V _a251, V[] _rest247) => {
Tup L_254 = default;
L_254 = CallT(bbS_52, V.Undef, S_252);
return new Tup(((V)((ToNum(Add(L_254.Get(0), L_254.Get(1))) / 2D))), ((V)((ToNum(Add(L_254.Get(2), L_254.Get(3))) / 2D))), ((V)((ToNum(Add(L_254.Get(4), L_254.Get(5))) / 2D))));
return default;
}, 1, "", true);
eS_64 = Fn((V _arrowThis265, int _argc255, V c_261, V a_262, V b_263, V cz_264, V[] _rest256) => {
return FnTup((V _arrowThis273, int _argc266, V d_272, V _a269, V _a270, V _a271, V[] _rest267) => {
Tup u_274 = default;
u_274 = CallT(nz_57, V.Undef, d_272);
return new Tup(Call(add_53, V.Undef, c_261, Arr(((V)((ToNum(u_274.Get(0)) * ToNum(a_262)))), ((V)((ToNum(u_274.Get(1)) * ToNum(b_263)))), ((V)((ToNum(u_274.Get(2)) * ToNum(cz_264)))))), Call(nz_57, V.Undef, Arr(((V)((ToNum(u_274.Get(0)) / ToNum(a_262)))), ((V)((ToNum(u_274.Get(1)) / ToNum(b_263)))), ((V)((ToNum(u_274.Get(2)) / ToNum(cz_264)))))));
return default;
}, 1, "", true);
}, 4, "", true);
lineOn_65 = Fn((V _arrowThis286, int _argc275, V D_281, V f_282, V m_283, V w_284, V[] _rest276) => {
MC[] _mc304 = _mc;
V Q_287 = default;
V tp_285 = default;
tp_285 = (_argc275 > 4 ? _rest276[0] : V.Undef);
Q_287 = Call(rep_35, V.Undef, Add(m_283, ((V)(1D))), Fn((V _arrowThis295, int _argc288, V i_294, V _a291, V _a292, V _a293, V[] _rest289) => {
return Call(f_282, V.Undef, ((V)((ToNum(i_294) / ToNum(m_283)))));
}, 1, "", true));
InvokeC(D_281, "line", ref _mc304[14], InvokeC(Q_287, "map", ref _mc304[12], Fn((V _arrowThis303, int _argc296, V q_302, V _a299, V _a300, V _a301, V[] _rest297) => {
return GetI(q_302, 0);
}, 1, "", true)), InvokeC(Q_287, "map", ref _mc304[13], Fn((V _arrowThis312, int _argc305, V q_311, V _a308, V _a309, V _a310, V[] _rest306) => {
return GetI(q_311, 1);
}, 1, "", true)), w_284, tp_285);
return default;
}, 5, "", true);
plane_66 = Fn((V _arrowThis322, int _argc313, V c_319, V u_320, V v_321, V _a318, V[] _rest314) => {
return FnTup((V _arrowThis331, int _argc323, V a_329, V b_330, V _a327, V _a328, V[] _rest324) => {
return CallT(add_53, V.Undef, c_319, Call(add_53, V.Undef, Call(mul_55, V.Undef, u_320, a_329), Call(mul_55, V.Undef, v_321, b_330)));
}, 2, "", true);
}, 3, "", true);
WH2_67 = FnTup((V _arrowThis339, int _argc332, V G_338, V _a335, V _a336, V _a337, V[] _rest333) => {
MC[] _mc351 = _mc;
IC[] _ic350 = _ic;
V xs_340 = default;
V ys_341 = default;
xs_340 = InvokeC(GetC(G_338, "P", ref _ic350[27]), "map", ref _mc351[15], Fn((V _arrowThis349, int _argc342, V q_348, V _a345, V _a346, V _a347, V[] _rest343) => {
return GetI(q_348, 0);
}, 1, "", true));
ys_341 = InvokeC(GetC(G_338, "P", ref _ic350[28]), "map", ref _mc351[16], Fn((V _arrowThis359, int _argc352, V q_358, V _a355, V _a356, V _a357, V[] _rest353) => {
return GetI(q_358, 1);
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeSpread(GV("Math", ref _ic350[29]), "max", new ArrBuilder().Spread(xs_340).V)) - ToNum(InvokeSpread(GV("Math", ref _ic350[30]), "min", new ArrBuilder().Spread(xs_340).V))))), ((V)((ToNum(InvokeSpread(GV("Math", ref _ic350[31]), "max", new ArrBuilder().Spread(ys_341).V)) - ToNum(InvokeSpread(GV("Math", ref _ic350[32]), "min", new ArrBuilder().Spread(ys_341).V))))));
return default;
}, 1, "", true);
nap_68 = Fn((V _arrowThis371, int _argc360, V D1_366, V D2_367, V F_368, V R_369, V[] _rest361) => {
V n_370 = default;
n_370 = (_argc360 > 4 ? _rest361[0] : V.Undef);
return Call(rep_35, V.Undef, n_370, Fn((V _arrowThis379, int _argc372, V i_378, V _a375, V _a376, V _a377, V[] _rest373) => {
double ph_380 = 0;
double yy_381 = 0;
double amp_382 = 0;
ph_380 = (ToNum(Call(R_369, V.Undef)) * 6D);
yy_381 = ((ToNum(Call(R_369, V.Undef)) * 0.8) - 0.4);
amp_382 = (0.05 + (ToNum(Call(R_369, V.Undef)) * 0.08));
Call(wavy_47, V.Undef, (NumTruthy((ToNum(i_378) % 2D)) ? D2_367 : D1_366), F_368, FnTup((V _arrowThis391, int _argc383, V t_389, V G_390, V _a387, V _a388, V[] _rest384) => {
V W_392 = default;
V H_393 = default;
{ Tup _t394 = CallT(WH2_67, V.Undef, G_390).Listed();
W_392 = _t394.Get(0);
H_393 = _t394.Get(1);
}
return new Tup(((V)((((-ToNum(W_392)) / 2D) + (ToNum(W_392) * ToNum(t_389))))), ((V)(((yy_381 * ToNum(H_393)) + ((FdLibm.Sin(((ToNum(t_389) * 5D) + ph_380)) * ToNum(H_393)) * amp_382)))));
return default;
}, 2, "", true), ((V)(24D)), ((V)((1.6 + (ToNum(Call(R_369, V.Undef)) * 2D)))), ((V)(1D)));
return default;
}, 1, "", true));
}, 5, "", true);
fleck_69 = Fn((V _arrowThis407, int _argc395, V D1_401, V D2_402, V F_403, V R_404, V[] _rest396) => {
V G_408 = default;
V W_409 = default;
V H_410 = default;
V n_405 = default;
V r_406 = default;
n_405 = (_argc395 > 4 ? _rest396[0] : V.Undef);
r_406 = (_argc395 > 5 ? _rest396[1] : V.Undef);
G_408 = Call(fr2_45, V.Undef, F_403);
{ Tup _t411 = CallT(WH2_67, V.Undef, G_408).Listed();
W_409 = _t411.Get(0);
H_410 = _t411.Get(1);
}
Call(rep_35, V.Undef, n_405, Fn((V _arrowThis419, int _argc412, V k_418, V _a415, V _a416, V _a417, V[] _rest413) => {
MC[] _mc423 = _mc;
IC[] _ic424 = _ic;
double a_420 = 0;
double b_421 = 0;
double rr_422 = 0;
a_420 = (((ToNum(Call(R_404, V.Undef)) - 0.5) * ToNum(W_409)) * 0.9);
b_421 = (((ToNum(Call(R_404, V.Undef)) - 0.5) * ToNum(H_410)) * 0.9);
rr_422 = (ToNum(r_406) * (0.6 + (ToNum(Call(R_404, V.Undef)) * 0.8)));
Call(spot_28, V.Undef, (NumTruthy((ToNum(k_418) % 2D)) ? D2_402 : D1_401), InvokeC(G_408, "at", ref _mc423[17], ((V)(a_420)), ((V)(b_421))), GetC(G_408, "n", ref _ic424[33]), ((V)(rr_422)), ((V)((rr_422 * 0.8))), ((V)((ToNum(Call(R_404, V.Undef)) * 3D))), ((V)(6D)));
return default;
}, 1, "", true));
return default;
}, 6, "", true);
grainF_70 = Fn((V _arrowThis437, int _argc425, V D1_431, V D2_432, V F_433, V R_434, V[] _rest426) => {
MC[] _mc458 = _mc;
IC[] _ic457 = _ic;
V G_438 = default;
double best_439 = 0;
double th_440 = 0;
Tup dir_441 = default;
Tup m_442 = default;
V E_443 = default;
double n_444 = 0;
V sp_435 = default;
V w_436 = default;
sp_435 = (_argc425 > 4 ? _rest426[0] : V.Undef);
w_436 = (_argc425 > 5 ? _rest426[1] : V.Undef);
G_438 = Call(fr2_45, V.Undef, F_433);
best_439 = 0D;
th_440 = 0D;
InvokeC(GetC(G_438, "P", ref _ic457[36]), "forEach", ref _mc458[18], Fn((V _arrowThis453, int _argc445, V p_451, V i_452, V _a449, V _a450, V[] _rest446) => {
IC[] _ic456 = _ic;
V q_454 = default;
double L_455 = 0;
q_454 = GetIdx(GetC(G_438, "P", ref _ic456[34]), (ToNum(Add(i_452, ((V)(1D)))) % ToNum(GetLen(GetC(G_438, "P", ref _ic456[35])))));
L_455 = Hypot((ToNum(GetI(q_454, 0)) - ToNum(GetI(p_451, 0))), (ToNum(GetI(q_454, 1)) - ToNum(GetI(p_451, 1))));
if ((L_455 > best_439)) {
best_439 = L_455;
th_440 = FdLibm.Atan2((ToNum(GetI(q_454, 1)) - ToNum(GetI(p_451, 1))), (ToNum(GetI(q_454, 0)) - ToNum(GetI(p_451, 0))));
}
return default;
}, 2, "", true));
dir_441 = new Tup(((V)(FdLibm.Cos(th_440))), ((V)(FdLibm.Sin(th_440))));
m_442 = new Tup(((V)((-ToNum(dir_441.Get(1))))), dir_441.Get(0));
E_443 = InvokeSpread(GV("Math", ref _ic457[38]), "max", new ArrBuilder().Spread(InvokeC(GetC(G_438, "P", ref _ic457[37]), "map", ref _mc458[19], Fn((V _arrowThis466, int _argc459, V q_465, V _a462, V _a463, V _a464, V[] _rest460) => {
return ((V)(Hypot(ToNum(GetI(q_465, 0)), ToNum(GetI(q_465, 1)))));
}, 1, "", true))).V);
n_444 = Max(1D, System.Math.Floor(((2D * ToNum(E_443)) / ToNum(sp_435))));
Call(rep_35, V.Undef, ((V)(n_444)), Fn((V _arrowThis474, int _argc467, V k_473, V _a470, V _a471, V _a472, V[] _rest468) => {
double s_475 = 0;
double ph_476 = 0;
s_475 = (((-ToNum(E_443)) + (ToNum(Add(k_473, ((V)(0.5)))) * ToNum(sp_435))) + (((ToNum(Call(R_434, V.Undef)) - 0.5) * ToNum(sp_435)) * 0.5));
ph_476 = (ToNum(Call(R_434, V.Undef)) * 6D);
Call(wavy_47, V.Undef, (NumTruthy((ToNum(k_473) % 2D)) ? D2_432 : D1_431), F_433, FnTup((V _arrowThis484, int _argc477, V t_483, V _a480, V _a481, V _a482, V[] _rest478) => {
double u_485 = 0;
double off_486 = 0;
u_485 = ((-ToNum(E_443)) + ((2D * ToNum(E_443)) * ToNum(t_483)));
off_486 = (s_475 + (0.4 * FdLibm.Sin(((u_485 * 0.13) + ph_476))));
return new Tup(((V)(((ToNum(dir_441.Get(0)) * u_485) + (ToNum(m_442.Get(0)) * off_486)))), ((V)(((ToNum(dir_441.Get(1)) * u_485) + (ToNum(m_442.Get(1)) * off_486)))));
return default;
}, 1, "", true), ((V)(26D)), ((V)((ToNum((w_436 is var _t487 && Truthy(_t487) ? _t487 : ((V)(0.25)))) * (0.7 + (ToNum(Call(R_434, V.Undef)) * 0.6))))), ((V)(1D)));
return default;
}, 1, "", true));
return default;
}, 6, "", true);
roots_71 = Fn((V _arrowThis495, int _argc488, V o_494, V _a491, V _a492, V _a493, V[] _rest489) => {
MC[] _mc508 = _mc;
return InvokeC(o_494, "filter", ref _mc508[20], Fn((V _arrowThis503, int _argc496, V S_502, V _a499, V _a500, V _a501, V[] _rest497) => {
IC[] _ic504 = _ic;
return (((S_502 is var _t505 && !Truthy(_t505) ? _t505 : GetC(S_502, "pts", ref _ic504[39])) is var _t506 && !Truthy(_t506) ? _t506 : GetLen(GetC(S_502, "pts", ref _ic504[40]))) is var _t507 && !Truthy(_t507) ? _t507 : (!(Truthy(GetC(S_502, "par", ref _ic504[41]))) ? V.True : V.False));
}, 1, "", true));
}, 1, "", true);
{
V ch0_509 = default;
ch0_509 = GetC(N_21, "chester", ref _ic90[42]);
SetC(N_21, "chester", Fn((V _arrowThis517, int _argc510, V S_516, V _a513, V _a514, V _a515, V[] _rest511) => {
MC[] _mc593 = _mc;
IC[] _ic530 = _ic;
V D_518 = default;
V n_519 = default;
V chn_520 = default;
double AW_521 = 0;
double Wd_522 = 0;
double BZ0_523 = 0;
double z0_524 = 0;
double ZF_525 = 0;
double xr_526 = 0;
double kx_527 = 0;
double kz_528 = 0;
V L0_529 = default;
D_518 = Call(ch0_509, V.Undef, S_516);
n_519 = (GetC(S_516, "n", ref _ic530[43]) is var _t531 && Truthy(_t531) ? _t531 : ((V)(3D)));
chn_520 = (SEqS(GetC(S_516, "st", ref _ic530[44]), "channel") ? V.True : V.False);
AW_521 = (Truthy(chn_520) ? 21D : 24D);
Wd_522 = ((ToNum(n_519) * 58D) + (AW_521 * 2D));
BZ0_523 = (-47D);
z0_524 = (BZ0_523 + 3D);
ZF_525 = 47D;
xr_526 = ((Wd_522 / 2D) - AW_521);
kx_527 = ((xr_526 - 0.45) / ((Wd_522 / 2D) - 1D));
kz_528 = ((ZF_525 - BZ0_523) / (ZF_525 - z0_524));
L0_529 = GetC(D_518, "layers", ref _ic530[45]);
SetC(D_518, "layers", InvokeC(L0_529, "map", ref _mc593[25], Fn((V _arrowThis540, int _argc532, V L_538, V i_539, V _a536, V _a537, V[] _rest533) => {
return (SEqN(i_539, 0D) ? Object_assign(NewObj(0).V, L_538, Lit(ref _sh[0], _ln[0], Fn((V _arrowThis548, int _argc541, V P_547, V _a544, V _a545, V _a546, V[] _rest542) => {
MC[] _mc550 = _mc;
V o_549 = default;
o_549 = InvokeC(L_538, "build", ref _mc550[21], P_547);
InvokeC(Call(roots_71, V.Undef, o_549), "forEach", ref _mc550[22], Fn((V _arrowThis558, int _argc551, V S0_557, V _a554, V _a555, V _a556, V[] _rest552) => {
return Call(mvPts_61, V.Undef, S0_557, FnTup((V _arrowThis566, int _argc559, V p_565, V _a562, V _a563, V _a564, V[] _rest560) => {
return new Tup(((V)((ToNum(GetI(p_565, 0)) * kx_527))), GetI(p_565, 1), GetI(p_565, 2));
}, 1, "", true));
}, 1, "", true));
return o_549;
return default;
}, 1, "build", true))) : ((SEqN(i_539, 1D) || SEqN(i_539, 3D)) ? Object_assign(NewObj(0).V, L_538, Lit(ref _sh[1], _ln[1], Fn((V _arrowThis574, int _argc567, V P_573, V _a570, V _a571, V _a572, V[] _rest568) => {
MC[] _mc576 = _mc;
V o_575 = default;
o_575 = InvokeC(L_538, "build", ref _mc576[23], P_573);
InvokeC(Call(roots_71, V.Undef, o_575), "forEach", ref _mc576[24], Fn((V _arrowThis584, int _argc577, V S0_583, V _a580, V _a581, V _a582, V[] _rest578) => {
return Call(mvPts_61, V.Undef, S0_583, FnTup((V _arrowThis592, int _argc585, V p_591, V _a588, V _a589, V _a590, V[] _rest586) => {
return new Tup(GetI(p_591, 0), GetI(p_591, 1), (LtN(GetI(p_591, 2), ZF_525) ? ((V)((ZF_525 - ((ZF_525 - ToNum(GetI(p_591, 2))) * kz_528)))) : GetI(p_591, 2)));
}, 1, "", true));
}, 1, "", true));
return o_575;
return default;
}, 1, "build", true))) : L_538));
}, 2, "", true)), ref _ic530[46]);
SetC(D_518, "geo26", Lit(ref _sh[2], _ln[2], n_519, ((V)(AW_521)), ((V)(Wd_522)), ((V)((-xr_526))), ((V)(xr_526)), ((V)(BZ0_523)), ((V)((BZ0_523 + 18D))), ((V)(ZF_525)), ((V)(22D)), ((V)(31D)), ((V)(44D)), ((V)((22D + (Truthy(chn_520) ? 50D : 46D)))), ((V)(((22D + (Truthy(chn_520) ? 50D : 46D)) - (Truthy(chn_520) ? 5D : 6D)))), ((V)((Truthy(chn_520) ? 6D : 7.6)))), ref _ic530[47]);
return D_518;
return default;
}, 1, "", true), ref _ic90[48]);
}
btn_72 = Fn((V _arrowThis604, int _argc594, V c_600, V n_601, V col_602, V r_603, V[] _rest595) => {
return Call(ball_12, V.Undef, GetI(c_600, 0), ((V)((ToNum(GetI(c_600, 1)) - ToNum(r_603)))), GetI(c_600, 2), r_603, col_602, Object_assign(Lit(ref _sh[3], _ln[3], ((V)(3D)), ((V)(9D)), ((V)("fab")), ((V)(0D)), ((V)(1D))), ((System.Math.Abs(ToNum(GetI(n_601, 0))) > 0.5) ? Lit(ref _sh[4], _ln[4], ((V)(0.45))) : Lit(ref _sh[5], _ln[5], ((V)(0.45))))));
}, 4, "", true);
tuftGrid_73 = Fn((V _arrowThis621, int _argc605, V on_611, V host_612, V PT_613, V n_614, V[] _rest606) => {
MC[] _mc639 = _mc;
IC[] _ic633 = _ic;
V DK_622 = default;
V DM_623 = default;
V HL_624 = default;
V HL2_625 = default;
double cols_626 = 0;
double rows_627 = 0;
double da_628 = 0;
double db_629 = 0;
V G_630 = default;
V B_631 = default;
V BH_632 = default;
V a0_615 = default;
V a1_616 = default;
V b0_617 = default;
V b1_618 = default;
V F0_619 = default;
V pleat_620 = default;
a0_615 = (_argc605 > 4 ? _rest606[0] : V.Undef);
a1_616 = (_argc605 > 5 ? _rest606[1] : V.Undef);
b0_617 = (_argc605 > 6 ? _rest606[2] : V.Undef);
b1_618 = (_argc605 > 7 ? _rest606[3] : V.Undef);
F0_619 = (_argc605 > 8 ? _rest606[4] : V.Undef);
pleat_620 = (_argc605 > 9 ? _rest606[5] : V.Undef);
DK_622 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, F0_619, ((V)(0.5))), Lit(ref _sh[6], _ln[6], ((V)(0.6))));
DM_623 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, F0_619, ((V)(0.38))), Lit(ref _sh[7], _ln[7], ((V)(0.55))));
HL_624 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, F0_619, ((V)("#ffffff")), ((V)(0.32))), Lit(ref _sh[8], _ln[8], ((V)(0.24))));
HL2_625 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, F0_619, ((V)("#ffffff")), ((V)(0.18))), Lit(ref _sh[9], _ln[9], ((V)(0.2))));
cols_626 = Max(2D, Round(((ToNum(a1_616) - ToNum(a0_615)) / 9.2)));
rows_627 = Max(1D, Round(((ToNum(b1_618) - ToNum(b0_617)) / 7.4)));
da_628 = ((ToNum(a1_616) - ToNum(a0_615)) / cols_626);
db_629 = ((ToNum(b1_618) - ToNum(b0_617)) / rows_627);
G_630 = New(GV("Map", ref _ic633[49]));
B_631 = Arr();
{
double j_634 = 0;
j_634 = 0D;
while (true) {
if (!((j_634 <= rows_627))) break;
{
double i_636 = 0;
i_636 = 0D;
while (true) {
if (!((i_636 <= cols_626))) break;
if ((((i_636 + j_634) % 2D) == 0D)) {
V q_638 = default;
q_638 = Arr(Add(a0_615, ((V)((i_636 * da_628)))), Add(b0_617, ((V)((j_634 * db_629)))));
InvokeC(G_630, "set", ref _mc639[26], ((V)(JsStrBuf.Begin().N(i_636).S(",").N(j_634).End())), q_638);
PushC(B_631, ref _mc639[27], Arr(q_638, ((V)(i_636)), ((V)(j_634))));
}
i_636++;
}
}
j_634++;
}
}
{
double j_640 = 0;
j_640 = 0D;
while (true) {
if (!((j_640 <= rows_627))) break;
{
double i_642 = 0;
i_642 = 0D;
while (true) {
if (!((i_642 <= cols_626))) break;
if ((((((((i_642 + j_640) % 2D) == 1D) && (i_642 > 0D)) && (i_642 < cols_626)) && (j_640 > 0D)) && (j_640 < rows_627))) {
Call(spot_28, V.Undef, HL_624, Call(PT_613, V.Undef, ((V)((ToNum(Add(a0_615, ((V)((i_642 * da_628))))) - 0.6))), Add(Add(b0_617, ((V)((j_640 * db_629)))), ((V)(0.5)))), n_614, ((V)((da_628 * 0.32))), ((V)((db_629 * 0.26))), ((V)(0D)), ((V)(10D)));
Call(spot_28, V.Undef, HL2_625, Call(PT_613, V.Undef, ((V)((ToNum(Add(a0_615, ((V)((i_642 * da_628))))) - 0.3))), Add(Add(b0_617, ((V)((j_640 * db_629)))), ((V)(0.3)))), n_614, ((V)((da_628 * 0.5))), ((V)((db_629 * 0.42))), ((V)(0D)), ((V)(12D)));
}
i_642++;
}
}
j_640++;
}
}
InvokeC(B_631, "forEach", ref _mc639[34], Fn((V _arrowThis657, int _argc644, V _a646, V _a647, V _a648, V _a649, V[] _rest645) => {
MC[] _mc672 = _mc;
V q_652 = default;
V i_654 = default;
V j_656 = default;
{ V _t650 = ListOf(_a646);
{ V _t651 = GetIdx(_t650, 0D);
q_652 = _t651; }
{ V _t653 = GetIdx(_t650, 1D);
i_654 = _t653; }
{ V _t655 = GetIdx(_t650, 2D);
j_656 = _t655; }
}
Call(spot_28, V.Undef, DM_623, Call(PT_613, V.Undef, GetI(q_652, 0), GetI(q_652, 1)), n_614, ((V)(2.5)), ((V)(2.1)), ((V)(0D)), ((V)(12D)));
InvokeC(Arr(Arr(((V)(1D)), ((V)(1D))), Arr(((V)(1D)), ((V)((-1D))))), "forEach", ref _mc672[31], Fn((V _arrowThis669, int _argc658, V _a660, V _a661, V _a662, V _a663, V[] _rest659) => {
MC[] _mc671 = _mc;
V t_670 = default;
V di_666 = default;
V dj_668 = default;
{ V _t664 = ListOf(_a660);
{ V _t665 = GetIdx(_t664, 0D);
di_666 = _t665; }
{ V _t667 = GetIdx(_t664, 1D);
dj_668 = _t667; }
}
t_670 = InvokeC(G_630, "get", ref _mc671[28], ((V)(JsStrBuf.Begin().V(Add(i_654, di_666)).S(",").V(Add(j_656, dj_668)).End())));
if (!(Truthy(t_670))) {
return default;
}
InvokeC(DK_622, "line", ref _mc671[29], Arr(Call(PT_613, V.Undef, GetI(q_652, 0), GetI(q_652, 1)), Call(PT_613, V.Undef, GetI(t_670, 0), GetI(t_670, 1))), n_614, ((V)(0.42)));
InvokeC(HL_624, "line", ref _mc671[30], Arr(Call(PT_613, V.Undef, Add(GetI(q_652, 0), ((V)(0.45))), Add(GetI(q_652, 1), ((V)(0.4)))), Call(PT_613, V.Undef, Add(GetI(t_670, 0), ((V)(0.45))), Add(GetI(t_670, 1), ((V)(0.4))))), n_614, ((V)(0.3)));
return default;
}, 1, "", true));
if ((!pleat_620.IsNullish && SEqN(j_656, 0D))) {
InvokeC(DK_622, "line", ref _mc672[32], Arr(Call(PT_613, V.Undef, GetI(q_652, 0), GetI(q_652, 1)), Call(PT_613, V.Undef, GetI(q_652, 0), pleat_620)), n_614, ((V)(0.36)));
InvokeC(HL_624, "line", ref _mc672[33], Arr(Call(PT_613, V.Undef, Add(GetI(q_652, 0), ((V)(0.5))), GetI(q_652, 1)), Call(PT_613, V.Undef, Add(GetI(q_652, 0), ((V)(0.5))), pleat_620)), n_614, ((V)(0.25)));
}
return default;
}, 1, "", true));
Call(on_611, V.Undef, host_612, Arr(HL2_625, HL_624, DM_623, DK_622));
Call(on_611, V.Undef, host_612, InvokeC(B_631, "map", ref _mc639[35], Fn((V _arrowThis682, int _argc673, V _a675, V _a676, V _a677, V _a678, V[] _rest674) => {
V q_681 = default;
{ V _t679 = ListOf(_a675);
{ V _t680 = GetIdx(_t679, 0D);
q_681 = _t680; }
}
return Call(btn_72, V.Undef, Call(add_53, V.Undef, Call(PT_613, V.Undef, GetI(q_681, 0), GetI(q_681, 1)), Call(mul_55, V.Undef, n_614, ((V)(0.2)))), n_614, Call(shade_18, V.Undef, F0_619, ((V)(0.42))), ((V)(1.25)));
}, 1, "", true)), n_614);
BH_632 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, F0_619, ((V)("#ffffff")), ((V)(0.5))), Lit(ref _sh[10], _ln[10], ((V)(0.8))));
InvokeC(B_631, "forEach", ref _mc639[36], Fn((V _arrowThis692, int _argc683, V _a685, V _a686, V _a687, V _a688, V[] _rest684) => {
V q_691 = default;
{ V _t689 = ListOf(_a685);
{ V _t690 = GetIdx(_t689, 0D);
q_691 = _t690; }
}
return Call(spot_28, V.Undef, BH_632, Call(add_53, V.Undef, Call(PT_613, V.Undef, ((V)((ToNum(GetI(q_691, 0)) - 0.35))), Add(GetI(q_691, 1), ((V)(0.35)))), Call(mul_55, V.Undef, n_614, ((V)(0.78)))), n_614, ((V)(0.4)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_611, V.Undef, host_612, Arr(BH_632));
return default;
}, 10, "", true);
SetC(N_21, "chester26V", Fn((V _arrowThis700, int _argc693, V S_699, V _a696, V _a697, V _a698, V[] _rest694) => {
MC[] _mc704 = _mc;
IC[] _ic705 = _ic;
V B_701 = default;
V g_702 = default;
V D_703 = default;
B_701 = InvokeC(N_21, "chester25V2", ref _mc704[37], S_699);
g_702 = GetC(InvokeC(N_21, "chester", ref _mc704[38], S_699), "geo26", ref _ic705[50]);
D_703 = Object_assign(NewObj(0).V, B_701);
SetC(D_703, "layers", InvokeC(GetC(B_701, "layers", ref _ic705[79]), "map", ref _mc704[43], Fn((V _arrowThis714, int _argc706, V L_712, V i_713, V _a710, V _a711, V[] _rest707) => {
return Object_assign(NewObj(0).V, L_712, Lit(ref _sh[12], _ln[12], Fn((V _arrowThis723, int _argc715, V p_721, V s_722, V _a719, V _a720, V[] _rest716) => {
return s_722;
}, 2, "wrap", true), Fn((V _arrowThis731, int _argc724, V P_730, V _a727, V _a728, V _a729, V[] _rest725) => {
MC[] _mc736 = _mc;
IC[] _ic737 = _ic;
V o_732 = default;
V on_733 = default;
V F0_734 = default;
V rs_735 = default;
o_732 = InvokeC(L_712, "build", ref _mc736[39], P_730);
on_733 = Call(glue_33, V.Undef, o_732);
F0_734 = ((GetC(P_730, "c", ref _ic737[51]) is var _t738 && !Truthy(_t738) ? _t738 : GetC(GetC(P_730, "c", ref _ic737[52]), "a", ref _ic737[53])) is var _t739 && Truthy(_t739) ? _t739 : GetC(P_730, "a", ref _ic737[54]));
rs_735 = InvokeC(Call(roots_71, V.Undef, o_732), "map", ref _mc736[40], Fn((V _arrowThis747, int _argc740, V S0_746, V _a743, V _a744, V _a745, V[] _rest741) => {
return Lit(ref _sh[11], _ln[11], S0_746, Call(bbS_52, V.Undef, S0_746));
}, 1, "", true));
if (SEqN(i_713, 0D)) {
V bk_748 = default;
bk_748 = InvokeC(rs_735, "find", ref _mc736[41], Fn((V _arrowThis756, int _argc749, V b_755, V _a752, V _a753, V _a754, V[] _rest750) => {
IC[] _ic757 = _ic;
return ((SEq(GetC(GetC(b_755, "S", ref _ic757[55]), "col", ref _ic757[56]), F0_734) && ((ToNum(GetI(GetC(b_755, "L", ref _ic757[57]), 3)) - ToNum(GetI(GetC(b_755, "L", ref _ic757[58]), 2))) > 20D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(bk_748)) {
Call(tuftGrid_73, V.Undef, on_733, GetC(bk_748, "S", ref _ic737[59]), Call(plane_66, V.Undef, Arr(((V)(0D)), ((V)(0D)), Add(GetC(g_702, "BZ1", ref _ic737[60]), ((V)(0.05)))), X3_58, Y3_59), Z3_60, Add(GetC(g_702, "xl", ref _ic737[61]), ((V)(3.5))), ((V)((ToNum(GetC(g_702, "xr", ref _ic737[62])) - 3.5))), Add(GetC(g_702, "ST", ref _ic737[63]), ((V)(4D))), ((V)((ToNum(GetC(g_702, "TOP", ref _ic737[64])) - 9.5))), F0_734, Add(GetC(g_702, "ST", ref _ic737[65]), ((V)(1D))));
}
}
if ((SEqN(i_713, 1D) || SEqN(i_713, 3D))) {
double sg_758 = 0;
V ab_759 = default;
sg_758 = (SEqN(i_713, 1D) ? (-1D) : 1D);
ab_759 = InvokeC(rs_735, "find", ref _mc736[42], Fn((V _arrowThis767, int _argc760, V b_766, V _a763, V _a764, V _a765, V[] _rest761) => {
IC[] _ic768 = _ic;
return (((SEq(GetC(GetC(b_766, "S", ref _ic768[66]), "col", ref _ic768[67]), F0_734) && LtN(GetI(GetC(b_766, "L", ref _ic768[68]), 2), 30D)) && ((ToNum(GetI(GetC(b_766, "L", ref _ic768[69]), 1)) - ToNum(GetI(GetC(b_766, "L", ref _ic768[70]), 0))) < 30D)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(ab_759)) {
V x_769 = default;
x_769 = ((sg_758 < 0D) ? Add(GetI(GetC(ab_759, "L", ref _ic737[71]), 1), ((V)(0.05))) : ((V)((ToNum(GetI(GetC(ab_759, "L", ref _ic737[72]), 0)) - 0.05))));
Call(tuftGrid_73, V.Undef, on_733, GetC(ab_759, "S", ref _ic737[73]), Call(plane_66, V.Undef, Arr(x_769, ((V)(0D)), ((V)(0D))), Z3_60, Y3_59), Arr(((V)((-sg_758))), ((V)(0D)), ((V)(0D))), Add(GetC(g_702, "BZ1", ref _ic737[74]), ((V)(3.5))), ((V)((ToNum(GetC(g_702, "ZF", ref _ic737[75])) - 5D))), Add(GetC(g_702, "CT", ref _ic737[76]), ((V)(2.5))), ((V)(((ToNum(GetC(g_702, "rollY", ref _ic737[77])) - ToNum(GetC(g_702, "rB", ref _ic737[78]))) - 1.2))), F0_734, V.Null);
}
}
return o_732;
return default;
}, 1, "build", true)));
}, 2, "", true)), ref _ic705[80]);
SetC(D_703, "build", Fn((V _arrowThis777, int _argc770, V P_776, V _a773, V _a774, V _a775, V[] _rest771) => {
MC[] _mc779 = _mc;
V o_778 = default;
o_778 = InvokeC(B_701, "build", ref _mc779[44], P_776);
InvokeC(o_778, "forEach", ref _mc779[45], Fn((V _arrowThis787, int _argc780, V S0_786, V _a783, V _a784, V _a785, V[] _rest781) => {
IC[] _ic788 = _ic;
if (SEqS(GetC(S0_786, "col", ref _ic788[81]), "#1d140c")) {
SetC(S0_786, "col", ((V)("#c9a24a")), ref _ic788[82]);
SetC(S0_786, "mat", ((V)("metal")), ref _ic788[83]);
SetC(S0_786, "shine", ((V)(1D)), ref _ic788[84]);
}
return default;
}, 1, "", true));
return o_778;
return default;
}, 1, "", true), ref _ic705[85]);
return D_703;
return default;
}, 1, "", true), ref _ic90[86]);
SetC(N_21, "papasan26", Fn((V _arrowThis796, int _argc789, V S_795, V _a792, V _a793, V _a794, V[] _rest790) => {
return Lit(ref _sh[50], _ln[50], ((V)(88D)), ((V)(88D)), ((V)(1D)), ((V)("sit")), Arr(Lit(ref _sh[13], _ln[13], ((V)(0D)), ((V)(6D)), ((V)(40D)))), Fn((V _arrowThis804, int _argc797, V P_803, V _a800, V _a801, V _a802, V[] _rest798) => {
MC[] _mc856 = _mc;
IC[] _ic847 = _ic;
V V_805 = default;
V RT_806 = default;
V BK_807 = default;
V BRs_808 = default;
V o_809 = default;
V on_810 = default;
V R_811 = default;
double TL_812 = 0;
V PV_813 = default;
V T_814 = default;
V BW_815 = default;
V OUT_816 = default;
V W1_817 = default;
V W2_818 = default;
V BD_819 = default;
V BDh_820 = default;
V prof_821 = default;
V CU_822 = default;
Tup cc_823 = default;
V sp_824 = default;
V RIM_825 = default;
V RB1_826 = default;
V RB2_827 = default;
V PLW_828 = default;
V D1_829 = default;
V D2_830 = default;
V PLT_831 = default;
V PLL_832 = default;
V BTN_833 = default;
V BTH_834 = default;
V WL_835 = default;
V WH_836 = default;
V SH_837 = default;
V E1_838 = default;
V E2_839 = default;
V PG_840 = default;
V CH_841 = default;
V TS_842 = default;
double ta_843 = 0;
double tx_844 = 0;
double tz_845 = 0;
V TA_846 = default;
V_805 = GetC(P_803, "a", ref _ic847[87]);
RT_806 = ((V)("#c99a5a"));
BK_807 = ((V)("#2c2d31"));
BRs_808 = ((V)("#d9a84a"));
o_809 = Arr();
on_810 = Call(glue_33, V.Undef, o_809);
R_811 = Call(R0_34, V.Undef, ((V)("pp26")));
TL_812 = (-0.38);
PV_813 = Arr(((V)(0D)), ((V)(24D)), ((V)(2D)));
T_814 = Fn((V _arrowThis855, int _argc848, V S0_854, V _a851, V _a852, V _a853, V[] _rest849) => {
return Call(tilt_38, V.Undef, S0_854, X3_58, ((V)(TL_812)), PV_813);
}, 1, "", true);
InvokeC(o_809, "push", ref _mc856[46], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(3D)), BK_807, Lit(ref _sh[14], _ln[14], ((V)(22D)), ((V)("metal")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.88)))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(8D)), ((V)(2.4)), BRs_808, Lit(ref _sh[15], _ln[15], ((V)(16D)), ((V)("metal")), ((V)(1D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(5.4)), ((V)(0D)), ((V)(3.4)), ((V)(9.6)), BK_807, Lit(ref _sh[16], _ln[16], ((V)(10D)), ((V)("metal")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(2D)), ((V)(13D)), ((V)(4D)), BRs_808, Lit(ref _sh[17], _ln[17], ((V)(18D)), ((V)("metal")), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.92)))))));
{
V BB_857 = default;
V ST_858 = default;
V HL_859 = default;
BB_857 = GetI(o_809, 0);
ST_858 = Call(dec_27, V.Undef, ((V)("#5a5c62")), Lit(ref _sh[18], _ln[18], ((V)(0.6))));
HL_859 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[19], _ln[19], ((V)(0.35))));
InvokeC(Arr(((V)(8D)), ((V)(12D)), ((V)(16D)), ((V)(20D))), "forEach", ref _mc856[47], Fn((V _arrowThis868, int _argc860, V r_866, V k_867, V _a864, V _a865, V[] _rest861) => {
return Call(ringY_32, V.Undef, (NumTruthy((ToNum(k_867) % 2D)) ? ST_858 : HL_859), ((V)(0D)), ((V)(0D)), r_866, ((V)(3.02)), ((V)(0.2)), ((V)(40D)));
}, 2, "", true));
Call(on_810, V.Undef, BB_857, Arr(ST_858, HL_859));
}
BW_815 = Call(cyl_14, V.Undef, ((V)(0D)), ((V)(23D)), ((V)(2D)), ((V)(38D)), ((V)(22D)), RT_806, Lit(ref _sh[20], _ln[20], ((V)(30D)), ((V)(34D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(22D)), ((V)(0D)), ((V)(1D)))), ((V)("wood"))));
PushC(o_809, ref _mc856[48], BW_815);
OUT_816 = Lit(ref _sh[22], _ln[22], InvokeC(InvokeC(GetC(BW_815, "faces", ref _ic847[91]), "filter", ref _mc856[52], Fn((V _arrowThis895, int _argc888, V F_894, V _a891, V _a892, V _a893, V[] _rest889) => {
IC[] _ic896 = _ic;
return (!(Truthy(GetC(F_894, "cap", ref _ic896[90]))) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc856[53], Fn((V _arrowThis876, int _argc869, V F_875, V _a872, V _a873, V _a874, V[] _rest870) => {
MC[] _mc887 = _mc;
IC[] _ic886 = _ic;
return Lit(ref _sh[21], _ln[21], InvokeC(GetC(F_875, "q", ref _ic886[88]), "map", ref _mc887[50], Fn((V _arrowThis884, int _argc877, V p_883, V _a880, V _a881, V _a882, V[] _rest878) => {
MC[] _mc885 = _mc;
return InvokeC(p_883, "slice", ref _mc885[49]);
}, 1, "", true)), InvokeC(GetC(F_875, "n", ref _ic886[89]), "slice", ref _mc887[51]));
}, 1, "", true)), Arr(), RT_806, ((V)(0D)), ((V)(0D)), ((V)("wood")));
InvokeC(GetC(OUT_816, "faces", ref _ic847[94]), "forEach", ref _mc856[56], Fn((V _arrowThis904, int _argc897, V F_903, V _a900, V _a901, V _a902, V[] _rest898) => {
MC[] _mc916 = _mc;
IC[] _ic915 = _ic;
return InvokeC(GetC(F_903, "q", ref _ic915[93]), "forEach", ref _mc916[55], Fn((V _arrowThis912, int _argc905, V p_911, V _a908, V _a909, V _a910, V[] _rest906) => {
MC[] _mc914 = _mc;
IC[] _ic913 = _ic;
return PushC(GetC(OUT_816, "pts", ref _ic913[92]), ref _mc914[54], p_911);
}, 1, "", true));
}, 1, "", true));
W1_817 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, RT_806, ((V)(0.68))), Lit(ref _sh[23], _ln[23], ((V)(0.6))));
W2_818 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, RT_806, ((V)("#fff1d0")), ((V)(0.4))), Lit(ref _sh[24], _ln[24], ((V)(0.55))));
BD_819 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, RT_806, ((V)(0.6))), Lit(ref _sh[25], _ln[25], ((V)(0.8))));
BDh_820 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, RT_806, ((V)("#fff1d0")), ((V)(0.3))), Lit(ref _sh[26], _ln[26], ((V)(0.5))));
InvokeC(GetC(OUT_816, "faces", ref _ic847[96]), "forEach", ref _mc856[58], Fn((V _arrowThis924, int _argc917, V F_923, V _a920, V _a921, V _a922, V[] _rest918) => {
MC[] _mc937 = _mc;
IC[] _ic936 = _ic;
if (!((System.Math.Abs(ToNum(InvokeC(GetC(Call(fr2_45, V.Undef, F_923), "P", ref _ic936[95]), "reduce", ref _mc937[57], Fn((V _arrowThis935, int _argc925, V s_931, V p_932, V i_933, V A_934, V[] _rest926) => {
return ((V)((ToNum(Add(s_931, ((V)((ToNum(GetI(p_932, 0)) * ToNum(GetI(GetIdx(A_934, (ToNum(Add(i_933, ((V)(1D)))) % ToNum(GetLen(A_934)))), 1))))))) - (ToNum(GetI(GetIdx(A_934, (ToNum(Add(i_933, ((V)(1D)))) % ToNum(GetLen(A_934)))), 0)) * ToNum(GetI(p_932, 1))))));
}, 4, "", true), ((V)(0D))))) > 4D))) {
return default;
}
Call(hatch_46, V.Undef, W1_817, F_923, ((V)((PI_22 / 4D))), ((V)(1.7)), ((V)(0.55)), Lit(ref _sh[27], _ln[27], ((V)(0.98))));
Call(hatch_46, V.Undef, W2_818, F_923, ((V)(((-PI_22) / 4D))), ((V)(1.7)), ((V)(0.5)), Lit(ref _sh[28], _ln[28], ((V)(0.98)), ((V)(0.85))));
return default;
}, 1, "", true));
prof_821 = Fn((V _arrowThis945, int _argc938, V y_944, V _a941, V _a942, V _a943, V[] _rest939) => {
double t_946 = 0;
t_946 = ((ToNum(y_944) - 23D) / 22D);
return ((V)(((t_946 < 0.36) ? (0.32 + ((0.4 * t_946) / 0.36)) : ((t_946 < 0.73) ? (0.72 + ((0.22 * (t_946 - 0.36)) / 0.37)) : (0.94 + ((0.06 * (t_946 - 0.73)) / 0.27))))));
return default;
}, 1, "", true);
InvokeC(Arr(((V)(27.5)), ((V)(31.5)), ((V)(36D)), ((V)(40.5))), "forEach", ref _mc856[62], Fn((V _arrowThis954, int _argc947, V y_953, V _a950, V _a951, V _a952, V[] _rest948) => {
MC[] _mc975 = _mc;
double k_955 = 0;
V Q_956 = default;
V Nn_957 = default;
k_955 = (ToNum(Call(prof_821, V.Undef, y_953)) * 1.014);
Q_956 = Call(rep_35, V.Undef, ((V)(61D)), FnTup((V _arrowThis965, int _argc958, V i_964, V _a961, V _a962, V _a963, V[] _rest959) => {
double a_966 = 0;
a_966 = (((ToNum(i_964) / 60D) * 2D) * PI_22);
return new Tup(((V)(((FdLibm.Cos(a_966) * 38D) * k_955))), y_953, ((V)((2D + ((FdLibm.Sin(a_966) * 34D) * k_955)))));
return default;
}, 1, "", true));
Nn_957 = Call(rep_35, V.Undef, ((V)(61D)), FnTup((V _arrowThis974, int _argc967, V i_973, V _a970, V _a971, V _a972, V[] _rest968) => {
return CallT(nz_57, V.Undef, Arr(((V)(FdLibm.Cos((((ToNum(i_973) / 60D) * 2D) * PI_22)))), ((V)((-0.3))), ((V)(FdLibm.Sin((((ToNum(i_973) / 60D) * 2D) * PI_22))))));
}, 1, "", true));
InvokeC(BD_819, "line", ref _mc975[59], Q_956, Nn_957, ((V)(1.1)));
InvokeC(BDh_820, "line", ref _mc975[61], InvokeC(Q_956, "map", ref _mc975[60], FnTup((V _arrowThis983, int _argc976, V q_982, V _a979, V _a980, V _a981, V[] _rest977) => {
return new Tup(GetI(q_982, 0), Add(GetI(q_982, 1), ((V)(0.45))), GetI(q_982, 2));
}, 1, "", true)), Nn_957, ((V)(0.3)));
return default;
}, 1, "", true));
CU_822 = Call(ball_12, V.Undef, ((V)(0D)), ((V)(37.4)), ((V)(3D)), ((V)(38.6)), V_805, Lit(ref _sh[29], _ln[29], ((V)(0.2)), ((V)(0.88)), ((V)(6D)), ((V)(28D)), ((V)(1D)), ((V)(0D)), ((V)("fab"))));
cc_823 = new Tup(((V)(0D)), ((V)((37.4 + 7.72))), ((V)(3D)));
sp_824 = FnTup((V _arrowThis993, int _argc984, V x_990, V z_991, V k_992, V _a989, V[] _rest985) => {
double e_994 = 0;
V y_995 = default;
V n_996 = default;
e_994 = ((1D - Pow((ToNum(x_990) / 38.6), 2D)) - Pow(((ToNum(z_991) - 3D) / 33.97), 2D));
y_995 = Add(cc_823.Get(1), ((V)((7.72 * System.Math.Sqrt(Max(0D, e_994))))));
n_996 = Call(nz_57, V.Undef, Arr(((V)(((ToNum(x_990) / 38.6) / 38.6))), ((V)((((ToNum(y_995) - ToNum(cc_823.Get(1))) / 7.72) / 7.72))), ((V)((((ToNum(z_991) - 3D) / 33.97) / 33.97)))));
return new Tup(Call(add_53, V.Undef, Arr(x_990, y_995, z_991), Call(mul_55, V.Undef, n_996, (k_992 is var _t997 && Truthy(_t997) ? _t997 : ((V)(0.1))))), n_996);
return default;
}, 3, "", true);
RIM_825 = Call(arcW_15, V.Undef, ((V)(0D)), ((V)(43.4)), ((V)(2D)), ((V)(39.4)), ((V)(35.4)), ((V)(2.8)), ((V)(2.8)), ((V)(0D)), ((V)((2D * PI_22))), Call(shade_18, V.Undef, RT_806, ((V)(0.84))), Lit(ref _sh[30], _ln[30], ((V)(36D)), ((V)("wood"))));
RB1_826 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, RT_806, ((V)(0.55))), Lit(ref _sh[31], _ln[31], ((V)(0.75))));
RB2_827 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, RT_806, ((V)("#fff1d0")), ((V)(0.35))), Lit(ref _sh[32], _ln[32], ((V)(0.5))));
InvokeC(GetC(RIM_825, "faces", ref _ic847[98]), "forEach", ref _mc856[64], Fn((V _arrowThis1005, int _argc998, V F_1004, V _a1001, V _a1002, V _a1003, V[] _rest999) => {
MC[] _mc1018 = _mc;
IC[] _ic1017 = _ic;
if ((System.Math.Abs(ToNum(InvokeC(GetC(Call(fr2_45, V.Undef, F_1004), "P", ref _ic1017[97]), "reduce", ref _mc1018[63], Fn((V _arrowThis1016, int _argc1006, V s_1012, V p_1013, V i_1014, V A_1015, V[] _rest1007) => {
return ((V)((ToNum(Add(s_1012, ((V)((ToNum(GetI(p_1013, 0)) * ToNum(GetI(GetIdx(A_1015, (ToNum(Add(i_1014, ((V)(1D)))) % ToNum(GetLen(A_1015)))), 1))))))) - (ToNum(GetI(GetIdx(A_1015, (ToNum(Add(i_1014, ((V)(1D)))) % ToNum(GetLen(A_1015)))), 0)) * ToNum(GetI(p_1013, 1))))));
}, 4, "", true), ((V)(0D))))) > 0.6)) {
Call(hatch_46, V.Undef, RB1_826, F_1004, ((V)((PI_22 / 2.5))), ((V)(0.9)), ((V)(0.24)), Lit(ref _sh[33], _ln[33], ((V)(0.99))));
Call(hatch_46, V.Undef, RB2_827, F_1004, ((V)((PI_22 / 2.5))), ((V)(0.9)), ((V)(0.12)), Lit(ref _sh[34], _ln[34], ((V)(0.99)), ((V)(0.45))));
}
return default;
}, 1, "", true));
PLW_828 = Call(pillowZ_17, V.Undef, ((V)(0D)), ((V)(49D)), ((V)((-21D))), ((V)(36D)), ((V)(13D)), ((V)(9D)), Call(shade_18, V.Undef, V_805, ((V)(1.08))), Lit(ref _sh[35], _ln[35], ((V)("fab")), ((V)(1D))));
D1_829 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_805, ((V)("#ffffff")), ((V)(0.24))), Lit(ref _sh[36], _ln[36], ((V)(0.22))));
D2_830 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_805, ((V)(0.84))), Lit(ref _sh[37], _ln[37], ((V)(0.2))));
PLT_831 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_805, ((V)(0.62))), Lit(ref _sh[38], _ln[38], ((V)(0.6))));
PLL_832 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_805, ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[39], _ln[39], ((V)(0.38))));
BTN_833 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_805, ((V)(0.45))));
BTH_834 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_805, ((V)("#ffffff")), ((V)(0.45))), Lit(ref _sh[40], _ln[40], ((V)(0.7))));
WL_835 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_805, ((V)(0.62))), Lit(ref _sh[41], _ln[41], ((V)(0.85))));
WH_836 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_805, ((V)("#ffffff")), ((V)(0.3))), Lit(ref _sh[42], _ln[42], ((V)(0.5))));
SH_837 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[43], _ln[43], ((V)(0.16))));
InvokeC(GetC(CU_822, "faces", ref _ic847[101]), "forEach", ref _mc856[66], Fn((V _arrowThis1026, int _argc1019, V F_1025, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
MC[] _mc1039 = _mc;
IC[] _ic1027 = _ic;
if ((GtN(GetI(GetC(F_1025, "n", ref _ic1027[99]), 1), 0.4) && (System.Math.Abs(ToNum(InvokeC(GetC(Call(fr2_45, V.Undef, F_1025), "P", ref _ic1027[100]), "reduce", ref _mc1039[65], Fn((V _arrowThis1038, int _argc1028, V s_1034, V p_1035, V i_1036, V A_1037, V[] _rest1029) => {
return ((V)((ToNum(Add(s_1034, ((V)((ToNum(GetI(p_1035, 0)) * ToNum(GetI(GetIdx(A_1037, (ToNum(Add(i_1036, ((V)(1D)))) % ToNum(GetLen(A_1037)))), 1))))))) - (ToNum(GetI(GetIdx(A_1037, (ToNum(Add(i_1036, ((V)(1D)))) % ToNum(GetLen(A_1037)))), 0)) * ToNum(GetI(p_1035, 1))))));
}, 4, "", true), ((V)(0D))))) > 40D))) {
Call(nap_68, V.Undef, D1_829, D2_830, F_1025, R_811, ((V)(1D)));
}
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(10D)), Fn((V _arrowThis1047, int _argc1040, V i_1046, V _a1043, V _a1044, V _a1045, V[] _rest1041) => {
double a_1048 = 0;
double ex_1049 = 0;
double ez_1050 = 0;
double bx_1051 = 0;
double bz_1052 = 0;
Tup q_1053 = default;
Tup q2_1054 = default;
a_1048 = ((((ToNum(i_1046) / 10D) * 2D) * PI_22) + 0.15);
ex_1049 = (FdLibm.Cos(a_1048) * 33D);
ez_1050 = (3D + (FdLibm.Sin(a_1048) * 29D));
Call(lineOn_65, V.Undef, PLT_831, FnTup((V _arrowThis1062, int _argc1055, V t_1061, V _a1058, V _a1059, V _a1060, V[] _rest1056) => {
return CallT(sp_824, V.Undef, ((V)((ex_1049 * ToNum(t_1061)))), ((V)((3D + ((ez_1050 - 3D) * ToNum(t_1061))))));
}, 1, "", true), ((V)(12D)), ((V)(0.55)), ((V)(1D)));
Call(lineOn_65, V.Undef, PLL_832, FnTup((V _arrowThis1070, int _argc1063, V t_1069, V _a1066, V _a1067, V _a1068, V[] _rest1064) => {
return CallT(sp_824, V.Undef, ((V)(((ex_1049 * ToNum(t_1069)) + 0.9))), ((V)(((3D + ((ez_1050 - 3D) * ToNum(t_1069))) + 0.6))));
}, 1, "", true), ((V)(12D)), ((V)(0.3)), ((V)(1D)));
bx_1051 = (FdLibm.Cos((a_1048 + (PI_22 / 10D))) * 18D);
bz_1052 = (3D + (FdLibm.Sin((a_1048 + (PI_22 / 10D))) * 15.8));
q_1053 = CallT(sp_824, V.Undef, ((V)(bx_1051)), ((V)(bz_1052)), ((V)(0.15)));
Call(spot_28, V.Undef, BTN_833, q_1053.Get(0), q_1053.Get(1), ((V)(1.2)), ((V)(1.2)), ((V)(0D)), ((V)(8D)));
Call(spot_28, V.Undef, BTH_834, Call(add_53, V.Undef, q_1053.Get(0), Arr(((V)((-0.3))), ((V)(0.06)), ((V)((-0.3))))), q_1053.Get(1), ((V)(0.45)), ((V)(0.38)), ((V)(0D)), ((V)(6D)));
q2_1054 = CallT(sp_824, V.Undef, ((V)((FdLibm.Cos((a_1048 + (PI_22 / 10D))) * 9D))), ((V)((3D + (FdLibm.Sin((a_1048 + (PI_22 / 10D))) * 7.9)))), ((V)(0.12)));
Call(spot_28, V.Undef, SH_837, q2_1054.Get(0), q2_1054.Get(1), ((V)(3.4)), ((V)(2.4)), ((V)(a_1048)), ((V)(10D)));
return default;
}, 1, "", true));
{
Tup q_1071 = default;
q_1071 = CallT(sp_824, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0.15)));
Call(spot_28, V.Undef, BTN_833, q_1071.Get(0), q_1071.Get(1), ((V)(1.8)), ((V)(1.8)), ((V)(0D)), ((V)(10D)));
Call(spot_28, V.Undef, BTH_834, Call(add_53, V.Undef, q_1071.Get(0), Arr(((V)((-0.4))), ((V)(0.06)), ((V)((-0.4))))), q_1071.Get(1), ((V)(0.6)), ((V)(0.5)), ((V)(0D)), ((V)(6D)));
}
{
V Q_1072 = default;
Q_1072 = Call(rep_35, V.Undef, ((V)(73D)), FnTup((V _arrowThis1080, int _argc1073, V i_1079, V _a1076, V _a1077, V _a1078, V[] _rest1074) => {
double a_1081 = 0;
a_1081 = (((ToNum(i_1079) / 72D) * 2D) * PI_22);
return new Tup(Arr(((V)((FdLibm.Cos(a_1081) * 38.8))), Add(cc_823.Get(1), ((V)(0.3))), ((V)((3D + (FdLibm.Sin(a_1081) * 34.15))))), Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(a_1081))), ((V)(0.25)), ((V)(FdLibm.Sin(a_1081))))));
return default;
}, 1, "", true));
InvokeC(WL_835, "line", ref _mc856[69], InvokeC(Q_1072, "map", ref _mc856[67], Fn((V _arrowThis1089, int _argc1082, V q_1088, V _a1085, V _a1086, V _a1087, V[] _rest1083) => {
return GetI(q_1088, 0);
}, 1, "", true)), InvokeC(Q_1072, "map", ref _mc856[68], Fn((V _arrowThis1097, int _argc1090, V q_1096, V _a1093, V _a1094, V _a1095, V[] _rest1091) => {
return GetI(q_1096, 1);
}, 1, "", true)), ((V)(1.1)));
InvokeC(WH_836, "line", ref _mc856[72], InvokeC(Q_1072, "map", ref _mc856[70], FnTup((V _arrowThis1105, int _argc1098, V q_1104, V _a1101, V _a1102, V _a1103, V[] _rest1099) => {
return CallT(add_53, V.Undef, GetI(q_1104, 0), Arr(((V)(0D)), ((V)(0.5)), ((V)(0D))));
}, 1, "", true)), InvokeC(Q_1072, "map", ref _mc856[71], Fn((V _arrowThis1113, int _argc1106, V q_1112, V _a1109, V _a1110, V _a1111, V[] _rest1107) => {
return GetI(q_1112, 1);
}, 1, "", true)), ((V)(0.3)));
}
E1_838 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, V_805, ((V)("#ffffff")), ((V)(0.25))), Lit(ref _sh[44], _ln[44], ((V)(0.22))));
E2_839 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_805, ((V)(0.84))), Lit(ref _sh[45], _ln[45], ((V)(0.18))));
PG_840 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_805, ((V)(0.6))), Lit(ref _sh[46], _ln[46], ((V)(0.85))));
CH_841 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, V_805, ((V)(0.78))), Lit(ref _sh[47], _ln[47], ((V)(0.5))));
InvokeC(GetC(PLW_828, "faces", ref _ic847[104]), "forEach", ref _mc856[77], Fn((V _arrowThis1121, int _argc1114, V F_1120, V _a1117, V _a1118, V _a1119, V[] _rest1115) => {
MC[] _mc1134 = _mc;
IC[] _ic1122 = _ic;
if (Truthy(GetC(F_1120, "cap", ref _ic1122[102]))) {
V G_1123 = default;
Call(nap_68, V.Undef, E1_838, E2_839, F_1120, R_811, ((V)(2D)));
Call(outline_48, V.Undef, PG_840, F_1120, ((V)(0.93)), ((V)(0.6)));
G_1123 = Call(fr2_45, V.Undef, F_1120);
InvokeC(Arr(((V)((-9D))), ((V)((-3D))), ((V)(3D)), ((V)(9D))), "forEach", ref _mc1134[76], Fn((V _arrowThis1131, int _argc1124, V a_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
MC[] _mc1132 = _mc;
IC[] _ic1133 = _ic;
return InvokeC(CH_841, "line", ref _mc1132[75], Arr(InvokeC(G_1123, "at", ref _mc1132[73], a_1130, ((V)((-5.5)))), InvokeC(G_1123, "at", ref _mc1132[74], a_1130, ((V)(5.5)))), GetC(G_1123, "n", ref _ic1133[103]), ((V)(0.45)), ((V)(1D)));
}, 1, "", true));
}
return default;
}, 1, "", true));
TS_842 = ((V)("#e0b34a"));
ta_843 = (PI_22 * 0.74);
tx_844 = (FdLibm.Cos(ta_843) * 39.9);
tz_845 = (2D + (FdLibm.Sin(ta_843) * 35.9));
TA_846 = Arr(Call(ball_12, V.Undef, ((V)(tx_844)), ((V)(42.9)), ((V)(tz_845)), ((V)(1.3)), TS_842, Lit(ref _sh[48], _ln[48], ((V)(3D)), ((V)(8D)), ((V)("fab")))), Call(solid_11, V.Undef, Lit(ref _sh[49], _ln[49], ((V)("y")), ((V)("el")), Arr(((V)(tx_844)), ((V)(tz_845))), ((V)(0.6)), ((V)(0.6)), ((V)(6D)), Arr(Arr(((V)(36.6)), ((V)(0D)), ((V)(1.8))), Arr(((V)(40.8)), ((V)(0D)), ((V)(0.9))), Arr(((V)(43D)), ((V)(0D)), ((V)(0.5)))), Call(shade_18, V.Undef, TS_842, ((V)(0.9))), ((V)("fab")), ((V)(1D)))));
InvokeC(InvokeC(Arr(OUT_816, W1_817, W2_818, BD_819, BDh_820, CU_822, D1_829, D2_830, PLT_831, PLL_832, SH_837, BTN_833, BTH_834, WL_835, WH_836, RIM_825, RB1_826, RB2_827, PLW_828, E1_838, E2_839, PG_840, CH_841), "concat", ref _mc856[78], TA_846), "forEach", ref _mc856[79], T_814);
Call(T_814, V.Undef, BW_815);
Call(on_810, V.Undef, BW_815, Arr(CU_822));
Call(on_810, V.Undef, CU_822, Arr(D1_829, D2_830, SH_837, PLT_831, PLL_832, BTN_833, BTH_834, WL_835, WH_836));
Call(on_810, V.Undef, BW_815, Arr(OUT_816));
Call(on_810, V.Undef, OUT_816, Arr(W1_817, W2_818, BD_819, BDh_820));
Call(on_810, V.Undef, BW_815, Arr(RIM_825));
Call(on_810, V.Undef, RIM_825, InvokeC(Arr(RB1_826, RB2_827), "concat", ref _mc856[80], TA_846));
Call(on_810, V.Undef, BW_815, Arr(PLW_828));
Call(on_810, V.Undef, PLW_828, Arr(E1_838, E2_839, PG_840, CH_841));
return o_809;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic90[105]);
SetC(N_21, "alab26", Fn((V _arrowThis1142, int _argc1135, V S_1141, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
V BRZ_1143 = default;
V AL_1144 = default;
V lay_1145 = default;
BRZ_1143 = ((V)("#6e4a2c"));
AL_1144 = Arr(((V)("#f6dfba")), ((V)("#fbe9cc")), ((V)("#f3d4a6")), ((V)("#fcecd2")), ((V)("#f7e0bc")), ((V)("#fbe6c4")));
lay_1145 = Fn((V _arrowThis1152, int _argc1146, V _a1148, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1170 = _mc;
V y_1153 = default;
V Lr_1154 = default;
y_1153 = ((V)(5.6));
Lr_1154 = Arr();
InvokeC(Arr(Arr(((V)("blk")), ((V)(17D)), ((V)(0D))), Arr(((V)("disc")), ((V)(7D)), ((V)(1D))), Arr(((V)("ball")), ((V)(18D)), ((V)(2D))), Arr(((V)("drum")), ((V)(22D)), ((V)(3D))), Arr(((V)("peb")), ((V)(8.4)), ((V)(4D))), Arr(((V)("bowl")), ((V)(12D)), ((V)(5D)))), "forEach", ref _mc1170[82], Fn((V _arrowThis1168, int _argc1155, V _a1157, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
MC[] _mc1169 = _mc;
V k_1163 = default;
V h_1165 = default;
V i_1167 = default;
{ V _t1161 = ListOf(_a1157);
{ V _t1162 = GetIdx(_t1161, 0D);
k_1163 = _t1162; }
{ V _t1164 = GetIdx(_t1161, 1D);
h_1165 = _t1164; }
{ V _t1166 = GetIdx(_t1161, 2D);
i_1167 = _t1166; }
}
PushC(Lr_1154, ref _mc1169[81], Lit(ref _sh[51], _ln[51], k_1163, h_1165, i_1167, y_1153));
y_1153 = Add(y_1153, Add(h_1165, ((V)((LtN(i_1167, 5D) ? 2.4 : 0D)))));
return default;
}, 1, "", true));
return Lr_1154;
return default;
}, 0, "", true);
return Lit(ref _sh[72], _ln[72], ((V)(40D)), ((V)(40D)), ((V)(1D)), Fn((V _arrowThis1177, int _argc1171, V _a1173, V _a1174, V _a1175, V _a1176, V[] _rest1172) => {
return Lit(ref _sh[52], _ln[52], ((V)(112D)), ((V)(80D)));
}, 0, "glow", true), Fn((V _arrowThis1184, int _argc1178, V _a1180, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
MC[] _mc1192 = _mc;
IC[] _ic1413 = _ic;
V o_1185 = default;
V on_1186 = default;
V R_1187 = default;
V PB_1188 = default;
V PB2_1189 = default;
V Lr_1190 = default;
V parts_1191 = default;
o_1185 = Arr();
on_1186 = Call(glue_33, V.Undef, o_1185);
R_1187 = Call(R0_34, V.Undef, ((V)("alab26")));
PB_1188 = Call(box_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(3.2)), ((V)(26D)), BRZ_1143, Call(M__39, V.Undef, Lit(ref _sh[53], _ln[53], ((V)(2D)), ((V)(0.8)))));
PB2_1189 = Call(box_13, V.Undef, ((V)(0D)), ((V)(3.2)), ((V)(0D)), ((V)(18D)), ((V)(2.4)), ((V)(18D)), Call(shade_18, V.Undef, BRZ_1143, ((V)(1.1))), Call(M__39, V.Undef, Lit(ref _sh[54], _ln[54], ((V)(2D)))));
InvokeC(o_1185, "push", ref _mc1192[83], PB_1188, PB2_1189);
{
V PT_1193 = default;
V BRh_1194 = default;
V CD_1195 = default;
V DM_1196 = default;
V DK_1197 = default;
PT_1193 = Call(dec_27, V.Undef, ((V)("#5f8a72")), Lit(ref _sh[55], _ln[55], ((V)(0.3))));
BRh_1194 = Call(dec_27, V.Undef, ((V)("#c9925a")), Lit(ref _sh[56], _ln[56], ((V)(0.45))));
CD_1195 = Call(dec_27, V.Undef, ((V)("#2a2a2e")));
DM_1196 = Call(dec_27, V.Undef, ((V)("#f4f2ee")));
DK_1197 = Call(dec_27, V.Undef, ((V)("#9aa1a6")));
InvokeC(Call(caps_50, V.Undef, PB_1188, ((V)(2D))), "forEach", ref _mc1192[84], Fn((V _arrowThis1205, int _argc1198, V F_1204, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
Call(fleck_69, V.Undef, PT_1193, PT_1193, F_1204, R_1187, ((V)(30D)), ((V)(0.5)));
Call(outline_48, V.Undef, BRh_1194, F_1204, ((V)(0.94)), ((V)(0.3)));
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, PB_1188, ((V)(1D))), "forEach", ref _mc1192[85], Fn((V _arrowThis1213, int _argc1206, V F_1212, V _a1209, V _a1210, V _a1211, V[] _rest1207) => {
IC[] _ic1214 = _ic;
if ((System.Math.Abs(ToNum(GetI(GetC(F_1212, "n", ref _ic1214[106]), 1))) < 0.3)) {
Call(hatch_46, V.Undef, BRh_1194, F_1212, ((V)(0D)), ((V)(0.8)), ((V)(0.1)), Lit(ref _sh[57], _ln[57], ((V)(0.97))));
}
return default;
}, 1, "", true));
InvokeC(CD_1195, "line", ref _mc1192[86], Arr(Arr(((V)(13.1)), ((V)(0.6)), ((V)(6D))), Arr(((V)(18D)), ((V)(0.4)), ((V)(9D))), Arr(((V)(24D)), ((V)(0.4)), ((V)(16D)))), Y3_59, ((V)(0.6)));
InvokeC(DM_1196, "poly", ref _mc1192[87], Arr(Arr(((V)(17.6)), ((V)(0.5)), ((V)(8D))), Arr(((V)(20.4)), ((V)(0.5)), ((V)(8D))), Arr(((V)(20.4)), ((V)(0.5)), ((V)(10.6))), Arr(((V)(17.6)), ((V)(0.5)), ((V)(10.6)))), Y3_59);
Call(spot_28, V.Undef, DK_1197, Arr(((V)(19D)), ((V)(0.56)), ((V)(9.3))), Y3_59, ((V)(0.7)), ((V)(0.7)), ((V)(0D)), ((V)(8D)));
Call(on_1186, V.Undef, PB_1188, Arr(PT_1193, BRh_1194, CD_1195, DM_1196, DK_1197));
}
Lr_1190 = Call(lay_1145, V.Undef);
parts_1191 = Arr();
InvokeC(Lr_1190, "forEach", ref _mc1192[91], Fn((V _arrowThis1222, int _argc1215, V s_1221, V _a1218, V _a1219, V _a1220, V[] _rest1216) => {
MC[] _mc1227 = _mc;
IC[] _ic1226 = _ic;
V c_1223 = default;
V y_1224 = default;
V P0_1225 = default;
c_1223 = GetK(AL_1144, GetC(s_1221, "i", ref _ic1226[107]));
y_1224 = GetC(s_1221, "y", ref _ic1226[108]);
P0_1225 = V.Undef;
if (SEqS(GetC(s_1221, "k", ref _ic1226[109]), "blk")) {
P0_1225 = Call(box_13, V.Undef, ((V)(0.6)), y_1224, ((V)(0D)), ((V)(19D)), GetC(s_1221, "h", ref _ic1226[110]), ((V)(15D)), c_1223, Lit(ref _sh[58], _ln[58], ((V)(3.2)), ((V)(1.6)), ((V)(0.22)), ((V)("cer"))));
} else {
if (SEqS(GetC(s_1221, "k", ref _ic1226[111]), "disc")) {
P0_1225 = Call(cyl_14, V.Undef, ((V)((-0.4))), y_1224, ((V)(0D)), ((V)(11.6)), GetC(s_1221, "h", ref _ic1226[112]), c_1223, Lit(ref _sh[59], _ln[59], ((V)(26D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(1.4)), ((V)(0D)), ((V)(0.98))), Arr(((V)((ToNum(GetC(s_1221, "h", ref _ic1226[113])) - 1.4))), ((V)(0D)), ((V)(1D))), Arr(GetC(s_1221, "h", ref _ic1226[114]), ((V)(0D)), ((V)(0.88))))));
} else {
if (SEqS(GetC(s_1221, "k", ref _ic1226[115]), "ball")) {
P0_1225 = Call(ball_12, V.Undef, ((V)(0.8)), y_1224, ((V)(0D)), ((V)(9D)), c_1223, Lit(ref _sh[60], _ln[60], ((V)(8D)), ((V)(22D)), ((V)("cer")), ((V)(0D))));
} else {
if (SEqS(GetC(s_1221, "k", ref _ic1226[116]), "drum")) {
P0_1225 = Call(cyl_14, V.Undef, ((V)(0D)), y_1224, ((V)(0D)), ((V)(6.8)), GetC(s_1221, "h", ref _ic1226[117]), c_1223, Lit(ref _sh[61], _ln[61], ((V)(8D)), ((V)("cer")), ((V)(0.2)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1.2)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(GetC(s_1221, "h", ref _ic1226[118])) - 1.2))), ((V)(0D)), ((V)(1D))), Arr(GetC(s_1221, "h", ref _ic1226[119]), ((V)(0D)), ((V)(0.9))))));
} else {
if (SEqS(GetC(s_1221, "k", ref _ic1226[120]), "peb")) {
P0_1225 = Call(ball_12, V.Undef, ((V)((-0.6))), y_1224, ((V)(0.4)), ((V)(10.6)), c_1223, Lit(ref _sh[62], _ln[62], ((V)(0.4)), ((V)(0.86)), ((V)(6D)), ((V)(22D)), ((V)("cer")), ((V)(0D))));
} else {
P0_1225 = Call(cyl_14, V.Undef, ((V)(0D)), y_1224, ((V)(0D)), ((V)(13D)), GetC(s_1221, "h", ref _ic1226[121]), c_1223, Lit(ref _sh[63], _ln[63], ((V)(28D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.36))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.88))), Arr(GetC(s_1221, "h", ref _ic1226[122]), ((V)(0D)), ((V)(1D))))));
}
}
}
}
}
PushC(o_1185, ref _mc1227[88], P0_1225);
PushC(parts_1191, ref _mc1227[89], P0_1225);
if (LtN(GetC(s_1221, "i", ref _ic1226[123]), 5D)) {
PushC(o_1185, ref _mc1227[90], Call(cyl_14, V.Undef, ((V)(0D)), Add(y_1224, GetC(s_1221, "h", ref _ic1226[124])), ((V)(0D)), ((V)(3.2)), ((V)(2.4)), BRZ_1143, Call(M__39, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(12D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.6)), ((V)(0D)), ((V)(0.8))), Arr(((V)(1.8)), ((V)(0D)), ((V)(0.8))), Arr(((V)(2.4)), ((V)(0D)), ((V)(1D))))))));
}
return default;
}, 1, "", true));
InvokeC(parts_1191, "forEach", ref _mc1192[98], Fn((V _arrowThis1236, int _argc1228, V P0_1234, V i_1235, V _a1232, V _a1233, V[] _rest1229) => {
MC[] _mc1307 = _mc;
IC[] _ic1306 = _ic;
V s_1237 = default;
V VA_1238 = default;
V VW_1239 = default;
V CL_1240 = default;
V CK_1241 = default;
V GC_1242 = default;
s_1237 = GetK(Lr_1190, i_1235);
VA_1238 = Call(dec_27, V.Undef, ((V)("#c98a4e")), Lit(ref _sh[65], _ln[65], ((V)(0.38))));
VW_1239 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[66], _ln[66], ((V)(0.55))));
CL_1240 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[67], _ln[67], ((V)(0.42))));
CK_1241 = Call(dec_27, V.Undef, ((V)("#b0906a")), Lit(ref _sh[68], _ln[68], ((V)(0.5))));
GC_1242 = Call(dec_27, V.Undef, ((V)("#ffd9a0")), Lit(ref _sh[69], _ln[69], ((V)(1D)), ((V)(0.3))));
InvokeC(GetC(P0_1234, "faces", ref _ic1306[132]), "forEach", ref _mc1307[97], Fn((V _arrowThis1250, int _argc1243, V F_1249, V _a1246, V _a1247, V _a1248, V[] _rest1244) => {
MC[] _mc1265 = _mc;
IC[] _ic1264 = _ic;
V G_1251 = default;
double A_1252 = 0;
G_1251 = Call(fr2_45, V.Undef, F_1249);
A_1252 = (System.Math.Abs(ToNum(InvokeC(GetC(G_1251, "P", ref _ic1264[125]), "reduce", ref _mc1265[92], Fn((V _arrowThis1263, int _argc1253, V a_1259, V p_1260, V j_1261, V Q_1262, V[] _rest1254) => {
return ((V)((ToNum(Add(a_1259, ((V)((ToNum(GetI(p_1260, 0)) * ToNum(GetI(GetIdx(Q_1262, (ToNum(Add(j_1261, ((V)(1D)))) % ToNum(GetLen(Q_1262)))), 1))))))) - (ToNum(GetI(GetIdx(Q_1262, (ToNum(Add(j_1261, ((V)(1D)))) % ToNum(GetLen(Q_1262)))), 0)) * ToNum(GetI(p_1260, 1))))));
}, 4, "", true), ((V)(0D))))) / 2D);
if ((A_1252 < 3D)) {
return default;
}
if (SEqS(GetC(s_1237, "k", ref _ic1264[126]), "blk")) {
V W_1266 = default;
V H_1267 = default;
double E_1268 = 0;
{ Tup _t1269 = CallT(WH2_67, V.Undef, G_1251).Listed();
W_1266 = _t1269.Get(0);
H_1267 = _t1269.Get(1);
}
E_1268 = Max(ToNum(W_1266), ToNum(H_1267));
Call(rep_35, V.Undef, ((V)(Min(3D, (1D + Round((A_1252 / 60D)))))), Fn((V _arrowThis1277, int _argc1270, V v_1276, V _a1273, V _a1274, V _a1275, V[] _rest1271) => {
double ph_1278 = 0;
double s_1279 = 0;
double th_1280 = 0;
V D0_1281 = default;
ph_1278 = (ToNum(Call(R_1187, V.Undef)) * 6D);
s_1279 = (((ToNum(Call(R_1187, V.Undef)) - 0.5) * E_1268) * 0.7);
th_1280 = ((0.5 + (ToNum(i_1235) * 0.6)) + (ToNum(v_1276) * 1.1));
D0_1281 = (NumTruthy((ToNum(v_1276) % 2D)) ? VW_1239 : VA_1238);
Call(wavy_47, V.Undef, D0_1281, F_1249, FnTup((V _arrowThis1289, int _argc1282, V t_1288, V _a1285, V _a1286, V _a1287, V[] _rest1283) => {
double u_1290 = 0;
double w_1291 = 0;
u_1290 = ((-E_1268) + ((2D * E_1268) * ToNum(t_1288)));
w_1291 = ((s_1279 + ((FdLibm.Sin(((u_1290 * 0.35) + ph_1278)) * E_1268) * 0.1)) + (FdLibm.Sin(((u_1290 * 0.9) + ph_1278)) * 0.3));
return new Tup(((V)(((u_1290 * FdLibm.Cos(th_1280)) - (w_1291 * FdLibm.Sin(th_1280))))), ((V)(((u_1290 * FdLibm.Sin(th_1280)) + (w_1291 * FdLibm.Cos(th_1280))))));
return default;
}, 1, "", true), ((V)(26D)), ((V)((NumTruthy((ToNum(v_1276) % 2D)) ? 0.4 : 0.26))), ((V)(1D)));
return default;
}, 1, "", true));
}
if ((A_1252 > 12D)) {
Call(fleck_69, V.Undef, CL_1240, CL_1240, F_1249, R_1187, ((V)(Min(6D, Round((A_1252 / 12D))))), ((V)(0.8)));
}
if ((SEqS(GetC(s_1237, "k", ref _ic1264[127]), "blk") || SEqS(GetC(s_1237, "k", ref _ic1264[128]), "drum"))) {
Call(rep_35, V.Undef, ((V)(Min(5D, Round((A_1252 / 20D))))), Fn((V _arrowThis1298, int _argc1292, V _a1294, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
MC[] _mc1304 = _mc;
IC[] _ic1305 = _ic;
V W_1299 = default;
V H_1300 = default;
double a_1301 = 0;
double b_1302 = 0;
{ Tup _t1303 = CallT(WH2_67, V.Undef, G_1251).Listed();
W_1299 = _t1303.Get(0);
H_1300 = _t1303.Get(1);
}
a_1301 = (((ToNum(Call(R_1187, V.Undef)) - 0.5) * ToNum(W_1299)) * 0.8);
b_1302 = (((ToNum(Call(R_1187, V.Undef)) - 0.5) * ToNum(H_1300)) * 0.8);
InvokeC(CK_1241, "line", ref _mc1304[95], Arr(InvokeC(G_1251, "at", ref _mc1304[93], ((V)(a_1301)), ((V)(b_1302))), InvokeC(G_1251, "at", ref _mc1304[94], ((V)((a_1301 + 1.4))), ((V)((b_1302 + 0.5))))), GetC(G_1251, "n", ref _ic1305[129]), ((V)(0.22)));
return default;
}, 0, "", true));
}
if ((GtN(GetI(GetC(F_1249, "n", ref _ic1264[130]), 2), 0.6) && (A_1252 > 20D))) {
Call(spot_28, V.Undef, GC_1242, InvokeC(G_1251, "at", ref _mc1265[96], ((V)(0D)), ((V)(0D))), GetC(G_1251, "n", ref _ic1264[131]), ((V)(2.6)), ((V)(3.2)), ((V)(0D)), ((V)(10D)));
}
return default;
}, 1, "", true));
if (!SEqS(GetC(s_1237, "k", ref _ic1306[133]), "blk")) {
V ip_1308 = default;
V h_1309 = default;
V y0_1310 = default;
V RF_1311 = default;
V sp_1312 = default;
ip_1308 = Fn((V _arrowThis1321, int _argc1313, V Q_1319, V y_1320, V _a1317, V _a1318, V[] _rest1314) => {
{
double j_1322 = 0;
j_1322 = 0D;
while (true) {
if (!((j_1322 < (ToNum(GetLen(Q_1319)) - 1D)))) break;
if (Le(y_1320, GetI(GetIdx(Q_1319, (j_1322 + 1D)), 0))) {
return Add(GetI(GetIdx(Q_1319, j_1322), 1), ((V)((((ToNum(GetI(GetIdx(Q_1319, (j_1322 + 1D)), 1)) - ToNum(GetI(GetIdx(Q_1319, j_1322), 1))) * (ToNum(y_1320) - ToNum(GetI(GetIdx(Q_1319, j_1322), 0)))) / (ToNum(GetI(GetIdx(Q_1319, (j_1322 + 1D)), 0)) - ToNum(GetI(GetIdx(Q_1319, j_1322), 0)))))));
}
j_1322++;
}
}
return GetI(GetIdx(Q_1319, (ToNum(GetLen(Q_1319)) - 1D)), 1);
return default;
}, 2, "", true);
h_1309 = GetC(s_1237, "h", ref _ic1306[134]);
y0_1310 = GetC(s_1237, "y", ref _ic1306[135]);
RF_1311 = (SEqS(GetC(s_1237, "k", ref _ic1306[139]), "disc") ? Arr(((V)((-0.4))), ((V)(0D)), Fn((V _arrowThis1331, int _argc1324, V y_1330, V _a1327, V _a1328, V _a1329, V[] _rest1325) => {
return ((V)((11.6 * ToNum(Call(ip_1308, V.Undef, Arr(Arr(((V)(0D)), ((V)(0.86))), Arr(((V)(1.4)), ((V)(0.98))), Arr(((V)((ToNum(h_1309) - 1.4))), ((V)(1D))), Arr(h_1309, ((V)(0.88)))), ((V)((ToNum(y_1330) - ToNum(y0_1310)))))))));
}, 1, "", true), ((V)(1D))) : (SEqS(GetC(s_1237, "k", ref _ic1306[138]), "ball") ? Arr(((V)(0.8)), ((V)(0D)), Fn((V _arrowThis1339, int _argc1332, V y_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
return ((V)(System.Math.Sqrt(Max(0.01, (81D - Pow(((ToNum(y_1338) - ToNum(y0_1310)) - 9D), 2D))))));
}, 1, "", true), ((V)(1D))) : (SEqS(GetC(s_1237, "k", ref _ic1306[137]), "drum") ? Arr(((V)(0D)), ((V)(0D)), Fn((V _arrowThis1346, int _argc1340, V _a1342, V _a1343, V _a1344, V _a1345, V[] _rest1341) => {
return ((V)(6.45));
}, 0, "", true), ((V)(1D))) : (SEqS(GetC(s_1237, "k", ref _ic1306[136]), "peb") ? Arr(((V)((-0.6))), ((V)(0.4)), Fn((V _arrowThis1354, int _argc1347, V y_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
return ((V)((10.6 * System.Math.Sqrt(Max(0.01, (1D - Pow((((ToNum(y_1353) - ToNum(y0_1310)) - 4.24) / 4.24), 2D)))))));
}, 1, "", true), ((V)(0.86))) : Arr(((V)(0D)), ((V)(0D)), Fn((V _arrowThis1362, int _argc1355, V y_1361, V _a1358, V _a1359, V _a1360, V[] _rest1356) => {
return ((V)((13D * ToNum(Call(ip_1308, V.Undef, Arr(Arr(((V)(0D)), ((V)(0.36))), Arr(((V)(3D)), ((V)(0.62))), Arr(((V)(7D)), ((V)(0.88))), Arr(h_1309, ((V)(1D)))), ((V)((ToNum(y_1361) - ToNum(y0_1310)))))))));
}, 1, "", true), ((V)(1D)))))));
sp_1312 = FnTup((V _arrowThis1371, int _argc1363, V a_1369, V y_1370, V _a1367, V _a1368, V[] _rest1364) => {
V r_1372 = default;
r_1372 = Add(InvokeK(RF_1311, ((V)(2D)), y_1370), ((V)(0.06)));
return new Tup(Arr(Add(GetI(RF_1311, 0), ((V)((FdLibm.Cos(ToNum(a_1369)) * ToNum(r_1372))))), y_1370, Add(GetI(RF_1311, 1), ((V)(((FdLibm.Sin(ToNum(a_1369)) * ToNum(r_1372)) * ToNum(GetI(RF_1311, 3))))))), Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(ToNum(a_1369)))), ((V)(0.15)), ((V)((FdLibm.Sin(ToNum(a_1369)) / ToNum(GetI(RF_1311, 3))))))));
return default;
}, 2, "", true);
Call(rep_35, V.Undef, ((V)(((SEqS(GetC(s_1237, "k", ref _ic1306[140]), "disc") || SEqS(GetC(s_1237, "k", ref _ic1306[141]), "peb")) ? 2D : 3D))), Fn((V _arrowThis1380, int _argc1373, V v_1379, V _a1376, V _a1377, V _a1378, V[] _rest1374) => {
double ph_1381 = 0;
double f2_1382 = 0;
V D0_1383 = default;
ph_1381 = (ToNum(Call(R_1187, V.Undef)) * 6D);
f2_1382 = (1D + System.Math.Floor((ToNum(Call(R_1187, V.Undef)) * 2D)));
D0_1383 = (NumTruthy((ToNum(v_1379) % 2D)) ? VW_1239 : VA_1238);
Call(lineOn_65, V.Undef, D0_1383, FnTup((V _arrowThis1391, int _argc1384, V u_1390, V _a1387, V _a1388, V _a1389, V[] _rest1385) => {
double a_1392 = 0;
V yy_1393 = default;
a_1392 = ((ToNum(u_1390) * 2D) * PI_22);
yy_1393 = Add(y0_1310, ((V)((ToNum(h_1309) * ((0.5 + (0.32 * FdLibm.Sin(((a_1392 * f2_1382) + ph_1381)))) + (0.08 * FdLibm.Sin(((a_1392 * 5D) + (ph_1381 * 2D)))))))));
return CallT(sp_1312, V.Undef, ((V)(a_1392)), ((V)(Max(ToNum(Add(y0_1310, ((V)(0.4)))), Min((ToNum(Add(y0_1310, h_1309)) - 0.4), ToNum(yy_1393))))));
return default;
}, 1, "", true), ((V)(64D)), ((V)((NumTruthy((ToNum(v_1379) % 2D)) ? 0.45 : 0.3))), ((V)(0D)));
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis1400, int _argc1394, V _a1396, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
double a0_1401 = 0;
V yy_1402 = default;
a0_1401 = ((ToNum(Call(R_1187, V.Undef)) * 2D) * PI_22);
yy_1402 = Add(y0_1310, ((V)((ToNum(h_1309) * (0.25 + (ToNum(Call(R_1187, V.Undef)) * 0.5))))));
Call(lineOn_65, V.Undef, CK_1241, FnTup((V _arrowThis1410, int _argc1403, V u_1409, V _a1406, V _a1407, V _a1408, V[] _rest1404) => {
return CallT(sp_1312, V.Undef, ((V)((a0_1401 + (ToNum(u_1409) * 0.5)))), Add(yy_1402, ((V)((FdLibm.Sin((ToNum(u_1409) * 9D)) * 0.25)))));
}, 1, "", true), ((V)(8D)), ((V)(0.14)), ((V)(1D)));
return default;
}, 0, "", true));
}
Call(on_1186, V.Undef, P0_1234, Arr(GC_1242, VA_1238, VW_1239, CL_1240, CK_1241));
return default;
}, 2, "", true));
{
V s_1411 = default;
V BW_1412 = default;
s_1411 = GetI(Lr_1190, 5);
BW_1412 = GetI(parts_1191, 5);
Call(on_1186, V.Undef, BW_1412, Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)((ToNum(Add(GetC(s_1411, "y", ref _ic1413[142]), GetC(s_1411, "h", ref _ic1413[143]))) - 0.6))), ((V)(0D)), ((V)(12.2)), ((V)(0.3)), ((V)("#fff1d0")), Call(em_43, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(28D)))))), Y3_59);
}
return o_1185;
return default;
}, 0, "build", true), Fn((V _arrowThis1421, int _argc1414, V c_1420, V _a1417, V _a1418, V _a1419, V[] _rest1415) => {
MC[] _mc1440 = _mc;
IC[] _ic1425 = _ic;
V k_1422 = default;
JsStrBuf f_1423 = null;
V t_1424 = default;
k_1422 = GetC(c_1420, "k", ref _ic1425[144]);
f_1423 = new JsStrBuf("");
InvokeC(Call(lay_1145, V.Undef), "forEach", ref _mc1440[100], Fn((V _arrowThis1434, int _argc1426, V s_1432, V i_1433, V _a1430, V _a1431, V[] _rest1427) => {
MC[] _mc1439 = _mc;
IC[] _ic1438 = _ic;
V q_1435 = default;
double rx_1436 = 0;
double ry_1437 = 0;
q_1435 = InvokeC(c_1420, "p", ref _mc1439[99], ((V)(0D)), Add(GetC(s_1432, "y", ref _ic1438[145]), ((V)((ToNum(GetC(s_1432, "h", ref _ic1438[146])) / 2D)))), ((V)(0D)));
rx_1436 = ((SEqS(GetC(s_1432, "k", ref _ic1438[148]), "drum") ? 6D : (SEqS(GetC(s_1432, "k", ref _ic1438[147]), "ball") ? 8D : 10D)) * ToNum(k_1422));
ry_1437 = ((ToNum(GetC(s_1432, "h", ref _ic1438[149])) * 0.4) * ToNum(k_1422));
f_1423.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetI(q_1435, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(q_1435, 1))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)(rx_1436)))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)(ry_1437)))).S("\" fill=\"url(#q26al)\" opacity=\"0.3\"><animate attributeName=\"opacity\" values=\"0.15;0.6;0.15\" dur=\"4.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)(((-ToNum(i_1433)) * 0.75))))).S("s\" repeatCount=\"indefinite\"/></ellipse>");
return default;
}, 2, "", true));
t_1424 = InvokeC(c_1420, "p", ref _mc1440[101], ((V)(0D)), ((V)(112D)), ((V)(0D)));
f_1423.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetI(t_1424, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(t_1424, 1)) - (6D * ToNum(k_1422))))))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((16D * ToNum(k_1422)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((14D * ToNum(k_1422)))))).S("\" fill=\"url(#q26al)\" opacity=\"0.45\"/>");
return Lit(ref _sh[71], _ln[71], ((V)("<radialGradient id=\"q26al\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.9\"/><stop offset=\"0.45\" stop-color=\"#ffe2b0\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffd08a\" stop-opacity=\"0\"/></radialGradient>")), ((V)(f_1423.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic90[150]);
GLY_74 = NewObj(9).Put("A", Arr(Arr(Arr(((V)((-0.7))), ((V)((-1D)))), Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0.7)), ((V)((-1D))))), Arr(Arr(((V)((-0.38))), ((V)((-0.18)))), Arr(((V)(0.38)), ((V)((-0.18))))))).Put("B", Arr(Arr(Arr(((V)((-0.6))), ((V)((-1D)))), Arr(((V)((-0.6))), ((V)(1D))), Arr(((V)(0.25)), ((V)(1D))), Arr(((V)(0.56)), ((V)(0.76))), Arr(((V)(0.56)), ((V)(0.3))), Arr(((V)(0.25)), ((V)(0.04))), Arr(((V)((-0.6))), ((V)(0.04)))), Arr(Arr(((V)(0.25)), ((V)(0.04))), Arr(((V)(0.66)), ((V)((-0.22)))), Arr(((V)(0.66)), ((V)((-0.74)))), Arr(((V)(0.3)), ((V)((-1D)))), Arr(((V)((-0.6))), ((V)((-1D))))))).Put("C", Arr(Call(rep_35, V.Undef, ((V)(15D)), FnTup((V _arrowThis1448, int _argc1441, V i_1447, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
double a_1449 = 0;
a_1449 = (PI_22 * (0.27 + ((1.46 * ToNum(i_1447)) / 14D)));
return new Tup(((V)((0.72 * FdLibm.Cos(a_1449)))), ((V)(FdLibm.Sin(a_1449))));
return default;
}, 1, "", true)))).Put("D", Arr(Arr(Arr(((V)((-0.6))), ((V)((-1D)))), Arr(((V)((-0.6))), ((V)(1D))), Arr(((V)(0.05)), ((V)(1D))), Arr(((V)(0.5)), ((V)(0.72))), Arr(((V)(0.68)), ((V)(0D))), Arr(((V)(0.5)), ((V)((-0.72)))), Arr(((V)(0.05)), ((V)((-1D)))), Arr(((V)((-0.6))), ((V)((-1D))))))).Put("E", Arr(Arr(Arr(((V)(0.6)), ((V)(1D))), Arr(((V)((-0.6))), ((V)(1D))), Arr(((V)((-0.6))), ((V)((-1D)))), Arr(((V)(0.6)), ((V)((-1D))))), Arr(Arr(((V)((-0.6))), ((V)(0D))), Arr(((V)(0.35)), ((V)(0D)))))).Put("F", Arr(Arr(Arr(((V)(0.6)), ((V)(1D))), Arr(((V)((-0.6))), ((V)(1D))), Arr(((V)((-0.6))), ((V)((-1D))))), Arr(Arr(((V)((-0.6))), ((V)(0.05))), Arr(((V)(0.35)), ((V)(0.05)))))).Put("1", Arr(Arr(Arr(((V)((-0.35))), ((V)(0.62))), Arr(((V)(0.08)), ((V)(1D))), Arr(((V)(0.08)), ((V)((-1D))))), Arr(Arr(((V)((-0.45))), ((V)((-1D)))), Arr(((V)(0.55)), ((V)((-1D))))))).Put("2", Arr(Arr(Arr(((V)((-0.6))), ((V)(0.55))), Arr(((V)((-0.35))), ((V)(0.92))), Arr(((V)(0.05)), ((V)(1D))), Arr(((V)(0.45)), ((V)(0.88))), Arr(((V)(0.62)), ((V)(0.5))), Arr(((V)(0.45)), ((V)(0.08))), Arr(((V)((-0.62))), ((V)((-1D)))), Arr(((V)(0.66)), ((V)((-1D))))))).Put("3", Arr(Arr(Arr(((V)((-0.6))), ((V)(0.78))), Arr(((V)((-0.2))), ((V)(1D))), Arr(((V)(0.3)), ((V)(1D))), Arr(((V)(0.6)), ((V)(0.72))), Arr(((V)(0.5)), ((V)(0.25))), Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(0.52)), ((V)((-0.2)))), Arr(((V)(0.65)), ((V)((-0.62)))), Arr(((V)(0.35)), ((V)((-1D)))), Arr(((V)((-0.2))), ((V)((-1D)))), Arr(((V)((-0.62))), ((V)((-0.78))))))).V;
SHP_75 = Lit(ref _sh[73], _ln[73], Call(rep_35, V.Undef, ((V)(10D)), FnTup((V _arrowThis1457, int _argc1450, V i_1456, V _a1453, V _a1454, V _a1455, V[] _rest1451) => {
double a_1458 = 0;
double r_1459 = 0;
a_1458 = ((PI_22 / 2D) + (((ToNum(i_1456) / 10D) * 2D) * PI_22));
r_1459 = (NumTruthy((ToNum(i_1456) % 2D)) ? 0.42 : 1D);
return new Tup(((V)((FdLibm.Cos(a_1458) * r_1459))), ((V)((FdLibm.Sin(a_1458) * r_1459))));
return default;
}, 1, "", true)), Call(rep_35, V.Undef, ((V)(28D)), FnTup((V _arrowThis1467, int _argc1460, V i_1466, V _a1463, V _a1464, V _a1465, V[] _rest1461) => {
double t_1468 = 0;
t_1468 = (((ToNum(i_1466) / 28D) * 2D) * PI_22);
return new Tup(((V)((Pow(FdLibm.Sin(t_1468), 3D) * 0.95))), ((V)((((((((13D * FdLibm.Cos(t_1468)) - (5D * FdLibm.Cos((2D * t_1468)))) - (2D * FdLibm.Cos((3D * t_1468)))) - FdLibm.Cos((4D * t_1468))) / 16D) * 0.95) + 0.12))));
return default;
}, 1, "", true)));
ABC_ORDER_76 = Arr(((V)("A")), ((V)("B")), ((V)("C")), ((V)("star")), ((V)("D")), ((V)("E")), ((V)("F")), ((V)("heart")), ((V)("1")), ((V)("2")), ((V)("3")), ((V)("star")), ((V)("A")), ((V)("B")), ((V)("heart")), ((V)("C")), ((V)("D")), ((V)("1")), ((V)("E")), ((V)("star")), ((V)("2")), ((V)("F")), ((V)("3")), ((V)("heart")), ((V)("A")), ((V)("C")), ((V)("B")), ((V)("star")), ((V)("E")), ((V)("D")));
SetC(N_21, "abc26", Fn((V _arrowThis1476, int _argc1469, V S_1475, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
return Lit(ref _sh[85], _ln[85], ((V)(90D)), ((V)(66D)), ((V)("play")), Lit(ref _sh[74], _ln[74], ((V)(56D)), ((V)(14D))), Fn((V _arrowThis1483, int _argc1477, V _a1479, V _a1480, V _a1481, V _a1482, V[] _rest1478) => {
MC[] _mc1709 = _mc;
V o_1484 = default;
V on_1485 = default;
V R_1486 = default;
V WD_1487 = default;
V PC_1488 = default;
V BL_1489 = default;
double gi_1490 = 0;
o_1484 = Arr();
on_1485 = Call(glue_33, V.Undef, o_1484);
R_1486 = Call(R0_34, V.Undef, ((V)("abc26")));
WD_1487 = ((V)("#edcb92"));
PC_1488 = Arr(((V)("#e8504a")), ((V)("#3f86d6")), ((V)("#f2b92a")), ((V)("#4caf62")), ((V)("#f08a2e")), ((V)("#8f62cc")));
BL_1489 = Arr(Arr(((V)((-26D))), ((V)(0D)), ((V)((-4D))), ((V)(26D)), ((V)(0.1))), Arr(((V)(5D)), ((V)(0D)), ((V)((-6D))), ((V)(26D)), ((V)((-0.15)))), Arr(((V)((-10D))), ((V)(26D)), ((V)((-5D))), ((V)(26D)), ((V)(0.35))), Arr(((V)((-10D))), ((V)(52D)), ((V)((-5D))), ((V)(16D)), ((V)((-0.3)))), Arr(((V)((-14D))), ((V)(0D)), ((V)(24D)), ((V)(18D)), ((V)((-0.5)))), Arr(((V)(18D)), ((V)(0D)), ((V)(22D)), ((V)(16D)), ((V)(0.25))));
gi_1490 = 0D;
InvokeC(BL_1489, "forEach", ref _mc1709[125], Fn((V _arrowThis1509, int _argc1491, V _a1493, V bi_1497, V _a1495, V _a1496, V[] _rest1492) => {
MC[] _mc1519 = _mc;
V B_1510 = default;
double cy_1511 = 0;
double sy_1512 = 0;
V LX_1513 = default;
V LZ_1514 = default;
double h_1515 = 0;
V C_1516 = default;
V FACES_1517 = default;
V Ds_1518 = default;
V x_1500 = default;
V y_1502 = default;
V z_1504 = default;
V s_1506 = default;
V yw_1508 = default;
{ V _t1498 = ListOf(_a1493);
{ V _t1499 = GetIdx(_t1498, 0D);
x_1500 = _t1499; }
{ V _t1501 = GetIdx(_t1498, 1D);
y_1502 = _t1501; }
{ V _t1503 = GetIdx(_t1498, 2D);
z_1504 = _t1503; }
{ V _t1505 = GetIdx(_t1498, 3D);
s_1506 = _t1505; }
{ V _t1507 = GetIdx(_t1498, 4D);
yw_1508 = _t1507; }
}
B_1510 = Call(box_13, V.Undef, x_1500, y_1502, z_1504, s_1506, s_1506, s_1506, WD_1487, Lit(ref _sh[75], _ln[75], ((V)((ToNum(s_1506) * 0.1))), ((V)((ToNum(s_1506) * 0.07))), yw_1508, ((V)("wood"))));
PushC(o_1484, ref _mc1519[102], B_1510);
cy_1511 = FdLibm.Cos(ToNum(yw_1508));
sy_1512 = FdLibm.Sin(ToNum(yw_1508));
LX_1513 = Arr(((V)(cy_1511)), ((V)(0D)), ((V)(sy_1512)));
LZ_1514 = Arr(((V)((-sy_1512))), ((V)(0D)), ((V)(cy_1511)));
h_1515 = (ToNum(s_1506) / 2D);
C_1516 = Arr(x_1500, Add(y_1502, ((V)(h_1515))), z_1504);
FACES_1517 = InvokeC(InvokeC(Arr(Arr(LZ_1514, LX_1513), Arr(Call(mul_55, V.Undef, LZ_1514, ((V)((-1D)))), Call(mul_55, V.Undef, LX_1513, ((V)((-1D))))), Arr(LX_1513, Call(mul_55, V.Undef, LZ_1514, ((V)((-1D))))), Arr(Call(mul_55, V.Undef, LX_1513, ((V)((-1D)))), LZ_1514)), "map", ref _mc1519[103], Fn((V _arrowThis1531, int _argc1520, V _a1522, V _a1523, V _a1524, V _a1525, V[] _rest1521) => {
V n_1528 = default;
V r_1530 = default;
{ V _t1526 = ListOf(_a1522);
{ V _t1527 = GetIdx(_t1526, 0D);
n_1528 = _t1527; }
{ V _t1529 = GetIdx(_t1526, 1D);
r_1530 = _t1529; }
}
return Lit(ref _sh[77], _ln[77], n_1528, r_1530, Y3_59, Call(add_53, V.Undef, C_1516, Call(mul_55, V.Undef, n_1528, ((V)(h_1515)))));
}, 1, "", true)), "concat", ref _mc1519[104], Arr(Lit(ref _sh[76], _ln[76], Y3_59, LX_1513, Call(mul_55, V.Undef, LZ_1514, ((V)((-1D)))), Arr(x_1500, Add(y_1502, s_1506), z_1504))));
Ds_1518 = Arr();
InvokeC(FACES_1517, "forEach", ref _mc1519[124], Fn((V _arrowThis1540, int _argc1532, V Fc_1538, V fi_1539, V _a1536, V _a1537, V[] _rest1533) => {
MC[] _mc1608 = _mc;
IC[] _ic1567 = _ic;
V P_1541 = default;
V col_1542 = default;
V gc_1543 = default;
V g_1544 = default;
V n_1545 = default;
V GR_1546 = default;
V GL_1547 = default;
V FR_1548 = default;
V FRh_1549 = default;
V SHd_1550 = default;
V GM_1551 = default;
V GH_1552 = default;
V CHp_1553 = default;
V DN_1554 = default;
V sq_1555 = default;
double gs_1556 = 0;
P_1541 = FnTup((V _arrowThis1565, int _argc1557, V a_1563, V b_1564, V _a1561, V _a1562, V[] _rest1558) => {
IC[] _ic1566 = _ic;
return CallT(add_53, V.Undef, GetC(Fc_1538, "c", ref _ic1566[151]), Call(add_53, V.Undef, Call(mul_55, V.Undef, GetC(Fc_1538, "r", ref _ic1566[152]), ((V)((ToNum(a_1563) * h_1515)))), Call(mul_55, V.Undef, GetC(Fc_1538, "u", ref _ic1566[153]), ((V)((ToNum(b_1564) * h_1515))))));
}, 2, "", true);
col_1542 = GetIdx(PC_1488, (ToNum(Add(((V)((ToNum(bi_1497) * 2D))), fi_1539)) % 6D));
gc_1543 = GetIdx(PC_1488, (ToNum(Add(Add(((V)((ToNum(bi_1497) * 2D))), fi_1539), ((V)(3D)))) % 6D));
g_1544 = GetIdx(ABC_ORDER_76, (gi_1490++ % ToNum(GetLen(ABC_ORDER_76))));
n_1545 = GetC(Fc_1538, "n", ref _ic1567[154]);
GR_1546 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, WD_1487, ((V)(0.78))), Lit(ref _sh[78], _ln[78], ((V)(0.45))));
GL_1547 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, WD_1487, ((V)("#ffffff")), ((V)(0.35))), Lit(ref _sh[79], _ln[79], ((V)(0.4))));
FR_1548 = Call(dec_27, V.Undef, col_1542);
FRh_1549 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, col_1542, ((V)("#ffffff")), ((V)(0.4))), Lit(ref _sh[80], _ln[80], ((V)(0.6))));
SHd_1550 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, gc_1543, ((V)(0.55))), Lit(ref _sh[81], _ln[81], ((V)(0.75))));
GM_1551 = Call(dec_27, V.Undef, gc_1543);
GH_1552 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, gc_1543, ((V)("#ffffff")), ((V)(0.5))), Lit(ref _sh[82], _ln[82], ((V)(0.7))));
CHp_1553 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, WD_1487, ((V)("#ffffff")), ((V)(0.5))), Lit(ref _sh[83], _ln[83], ((V)(0.8))));
DN_1554 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, WD_1487, ((V)(0.6))), Lit(ref _sh[84], _ln[84], ((V)(0.4))));
Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis1575, int _argc1568, V k_1574, V _a1571, V _a1572, V _a1573, V[] _rest1569) => {
MC[] _mc1587 = _mc;
double b_1576 = 0;
double ph_1577 = 0;
b_1576 = (((-0.8) + (ToNum(k_1574) * 0.4)) + ((ToNum(Call(R_1486, V.Undef)) - 0.5) * 0.12));
ph_1577 = (ToNum(Call(R_1486, V.Undef)) * 6D);
InvokeC((NumTruthy((ToNum(k_1574) % 2D)) ? GL_1547 : GR_1546), "line", ref _mc1587[105], Call(rep_35, V.Undef, ((V)(9D)), FnTup((V _arrowThis1585, int _argc1578, V i_1584, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
double a_1586 = 0;
a_1586 = ((-0.86) + (ToNum(i_1584) * 0.215));
return CallT(P_1541, V.Undef, ((V)(a_1586)), ((V)((b_1576 + (0.04 * FdLibm.Sin(((a_1586 * 5D) + ph_1577)))))));
return default;
}, 1, "", true)), n_1545, ((V)((h_1515 * 0.035))), ((V)(1D)));
return default;
}, 1, "", true));
sq_1555 = InvokeC(Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis1607, int _argc1600, V i_1606, V _a1603, V _a1604, V _a1605, V[] _rest1601) => {
return GetK(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D))))), i_1606);
}, 1, "", true)), "map", ref _mc1608[106], FnTup((V _arrowThis1599, int _argc1588, V _a1590, V _a1591, V _a1592, V _a1593, V[] _rest1589) => {
V a_1596 = default;
V b_1598 = default;
{ V _t1594 = ListOf(_a1590);
{ V _t1595 = GetIdx(_t1594, 0D);
a_1596 = _t1595; }
{ V _t1597 = GetIdx(_t1594, 1D);
b_1598 = _t1597; }
}
return CallT(P_1541, V.Undef, ((V)((ToNum(a_1596) * 0.74))), ((V)((ToNum(b_1598) * 0.74))));
}, 1, "", true));
InvokeC(FR_1548, "line", ref _mc1608[107], sq_1555, n_1545, ((V)((h_1515 * 0.11))));
InvokeC(FRh_1549, "line", ref _mc1608[109], InvokeC(sq_1555, "map", ref _mc1608[108], FnTup((V _arrowThis1617, int _argc1609, V p_1615, V i_1616, V _a1613, V _a1614, V[] _rest1610) => {
return CallT(P_1541, V.Undef, ((V)((ToNum(GetI(GetK(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D))))), i_1616), 0)) * 0.66))), ((V)((ToNum(GetI(GetK(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D))))), i_1616), 1)) * 0.66))));
}, 2, "", true)), n_1545, ((V)((h_1515 * 0.025))));
gs_1556 = 0.44;
if (Truthy(GetK(SHP_75, g_1544))) {
V Q_1618 = default;
Q_1618 = GetK(SHP_75, g_1544);
InvokeC(SHd_1550, "poly", ref _mc1608[111], InvokeC(Q_1618, "map", ref _mc1608[110], FnTup((V _arrowThis1630, int _argc1619, V _a1621, V _a1622, V _a1623, V _a1624, V[] _rest1620) => {
V a_1627 = default;
V b_1629 = default;
{ V _t1625 = ListOf(_a1621);
{ V _t1626 = GetIdx(_t1625, 0D);
a_1627 = _t1626; }
{ V _t1628 = GetIdx(_t1625, 1D);
b_1629 = _t1628; }
}
return CallT(P_1541, V.Undef, ((V)(((ToNum(a_1627) * gs_1556) + 0.05))), ((V)(((ToNum(b_1629) * gs_1556) - 0.05))));
}, 1, "", true)), n_1545);
InvokeC(GM_1551, "poly", ref _mc1608[113], InvokeC(Q_1618, "map", ref _mc1608[112], FnTup((V _arrowThis1642, int _argc1631, V _a1633, V _a1634, V _a1635, V _a1636, V[] _rest1632) => {
V a_1639 = default;
V b_1641 = default;
{ V _t1637 = ListOf(_a1633);
{ V _t1638 = GetIdx(_t1637, 0D);
a_1639 = _t1638; }
{ V _t1640 = GetIdx(_t1637, 1D);
b_1641 = _t1640; }
}
return CallT(P_1541, V.Undef, ((V)((ToNum(a_1639) * gs_1556))), ((V)((ToNum(b_1641) * gs_1556))));
}, 1, "", true)), n_1545);
InvokeC(GH_1552, "line", ref _mc1608[116], InvokeC(InvokeC(Q_1618, "slice", ref _mc1608[114], ((V)(0D)), ((V)(System.Math.Ceiling((ToNum(GetLen(Q_1618)) / 2D))))), "map", ref _mc1608[115], FnTup((V _arrowThis1654, int _argc1643, V _a1645, V _a1646, V _a1647, V _a1648, V[] _rest1644) => {
V a_1651 = default;
V b_1653 = default;
{ V _t1649 = ListOf(_a1645);
{ V _t1650 = GetIdx(_t1649, 0D);
a_1651 = _t1650; }
{ V _t1652 = GetIdx(_t1649, 1D);
b_1653 = _t1652; }
}
return CallT(P_1541, V.Undef, ((V)((((ToNum(a_1651) * gs_1556) * 0.8) - 0.02))), ((V)((((ToNum(b_1653) * gs_1556) * 0.8) + 0.02))));
}, 1, "", true)), n_1545, ((V)((h_1515 * 0.03))));
} else {
InvokeC(GetK(GLY_74, g_1544), "forEach", ref _mc1608[123], Fn((V _arrowThis1662, int _argc1655, V L_1661, V _a1658, V _a1659, V _a1660, V[] _rest1656) => {
MC[] _mc1675 = _mc;
InvokeC(SHd_1550, "line", ref _mc1675[118], InvokeC(L_1661, "map", ref _mc1675[117], FnTup((V _arrowThis1674, int _argc1663, V _a1665, V _a1666, V _a1667, V _a1668, V[] _rest1664) => {
V a_1671 = default;
V b_1673 = default;
{ V _t1669 = ListOf(_a1665);
{ V _t1670 = GetIdx(_t1669, 0D);
a_1671 = _t1670; }
{ V _t1672 = GetIdx(_t1669, 1D);
b_1673 = _t1672; }
}
return CallT(P_1541, V.Undef, ((V)(((ToNum(a_1671) * gs_1556) + 0.05))), ((V)(((ToNum(b_1673) * gs_1556) - 0.05))));
}, 1, "", true)), n_1545, ((V)((h_1515 * 0.17))));
InvokeC(GM_1551, "line", ref _mc1675[120], InvokeC(L_1661, "map", ref _mc1675[119], FnTup((V _arrowThis1687, int _argc1676, V _a1678, V _a1679, V _a1680, V _a1681, V[] _rest1677) => {
V a_1684 = default;
V b_1686 = default;
{ V _t1682 = ListOf(_a1678);
{ V _t1683 = GetIdx(_t1682, 0D);
a_1684 = _t1683; }
{ V _t1685 = GetIdx(_t1682, 1D);
b_1686 = _t1685; }
}
return CallT(P_1541, V.Undef, ((V)((ToNum(a_1684) * gs_1556))), ((V)((ToNum(b_1686) * gs_1556))));
}, 1, "", true)), n_1545, ((V)((h_1515 * 0.15))));
InvokeC(GH_1552, "line", ref _mc1675[122], InvokeC(L_1661, "map", ref _mc1675[121], FnTup((V _arrowThis1699, int _argc1688, V _a1690, V _a1691, V _a1692, V _a1693, V[] _rest1689) => {
V a_1696 = default;
V b_1698 = default;
{ V _t1694 = ListOf(_a1690);
{ V _t1695 = GetIdx(_t1694, 0D);
a_1696 = _t1695; }
{ V _t1697 = GetIdx(_t1694, 1D);
b_1698 = _t1697; }
}
return CallT(P_1541, V.Undef, ((V)(((ToNum(a_1696) * gs_1556) - 0.025))), ((V)(((ToNum(b_1698) * gs_1556) + 0.03))));
}, 1, "", true)), n_1545, ((V)((h_1515 * 0.035))));
return default;
}, 1, "", true));
}
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis1706, int _argc1700, V _a1702, V _a1703, V _a1704, V _a1705, V[] _rest1701) => {
double e_1707 = 0;
double t_1708 = 0;
e_1707 = (LtN(Call(R_1486, V.Undef), 0.5) ? (-0.9) : 0.9);
t_1708 = ((ToNum(Call(R_1486, V.Undef)) - 0.5) * 1.6);
Call(spot_28, V.Undef, CHp_1553, (LtN(Call(R_1486, V.Undef), 0.5) ? Call(P_1541, V.Undef, ((V)(e_1707)), ((V)(t_1708))) : Call(P_1541, V.Undef, ((V)(t_1708)), ((V)(e_1707)))), n_1545, ((V)((h_1515 * 0.05))), ((V)((h_1515 * 0.035))), ((V)((ToNum(Call(R_1486, V.Undef)) * 3D))), ((V)(6D)));
return default;
}, 0, "", true));
if (LtN(Call(R_1486, V.Undef), 0.5)) {
Call(spot_28, V.Undef, DN_1554, Call(P_1541, V.Undef, ((V)(((ToNum(Call(R_1486, V.Undef)) - 0.5) * 1.1))), ((V)(((ToNum(Call(R_1486, V.Undef)) - 0.5) * 1.1)))), n_1545, ((V)((h_1515 * 0.05))), ((V)((h_1515 * 0.03))), ((V)((ToNum(Call(R_1486, V.Undef)) * 3D))), ((V)(6D)));
}
Invoke(Ds_1518, "push", GR_1546, GL_1547, FR_1548, FRh_1549, SHd_1550, GM_1551, GH_1552, CHp_1553, DN_1554);
return default;
}, 2, "", true));
Call(on_1485, V.Undef, B_1510, Ds_1518);
return default;
}, 2, "", true));
return o_1484;
return default;
}, 0, "build", true));
}, 1, "", true), ref _ic90[155]);
SXc_77 = (-11D);
SYc_78 = 24D;
SRc_79 = 5.6;
MXc_80 = 15D;
CRG_81 = Arr(Lit(ref _sh[86], _ln[86], ((V)(8.8)), X3_58, Z3_60, ((V)("#e2b14a")), ((V)(1.25)), ((V)(24D))), Lit(ref _sh[87], _ln[87], ((V)(8D)), Y3_59, Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(0.75))), ((V)(0D)), ((V)(FdLibm.Sin(0.75))))), ((V)("#d5dbe0")), ((V)(0.8))), Lit(ref _sh[88], _ln[88], ((V)(10.2)), Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(0.3))), ((V)(0D)), ((V)(FdLibm.Sin(0.3))))), Call(nz_57, V.Undef, Arr(((V)(((-FdLibm.Sin(0.3)) * FdLibm.Cos(0.42)))), ((V)(FdLibm.Sin(0.42))), ((V)((FdLibm.Cos(0.3) * FdLibm.Cos(0.42)))))), ((V)("#c9932e")), ((V)(0.65)), ((V)(12D))));
ringsSVG_82 = Fn((V _arrowThis1718, int _argc1710, V p_1716, V k_1717, V _a1714, V _a1715, V[] _rest1711) => {
MC[] _mc1846 = _mc;
Tup o0_1719 = default;
V dep_1720 = default;
V C_1721 = default;
V dc_1722 = default;
V @out_1723 = default;
V pth_1724 = default;
o0_1719 = CallT(p_1716, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dep_1720 = Fn((V _arrowThis1732, int _argc1725, V P_1731, V _a1728, V _a1729, V _a1730, V[] _rest1726) => {
return ((V)(((ToNum(GetI(P_1731, 1)) * ToNum(SA_25)) + (((ToNum(CallT(p_1716, V.Undef, GetI(P_1731, 0), ((V)(0D)), GetI(P_1731, 2)).Get(1)) - ToNum(o0_1719.Get(1))) * ToNum(CA_26)) / (ToNum(SA_25) * ToNum(k_1717))))));
}, 1, "", true);
C_1721 = Arr(((V)(SXc_77)), ((V)(SYc_78)), ((V)(0D)));
dc_1722 = Call(dep_1720, V.Undef, C_1721);
@out_1723 = Lit(ref _sh[89], _ln[89], ((V)("")), ((V)("")));
pth_1724 = Fn((V _arrowThis1740, int _argc1733, V L_1739, V _a1736, V _a1737, V _a1738, V[] _rest1734) => {
MC[] _mc1749 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(L_1739, "map", ref _mc1749[126], Fn((V _arrowThis1748, int _argc1741, V q_1747, V _a1744, V _a1745, V _a1746, V[] _rest1742) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(q_1747, 0))).S(" ").V(Call(f1_20, V.Undef, GetI(q_1747, 1))).End()));
}, 1, "", true)), "join", ref _mc1749[127], ((V)("L")))).End()));
}, 1, "", true);
InvokeC(CRG_81, "forEach", ref _mc1846[135], Fn((V _arrowThis1758, int _argc1750, V Rg_1756, V ri_1757, V _a1754, V _a1755, V[] _rest1751) => {
MC[] _mc1787 = _mc;
IC[] _ic1809 = _ic;
double m_1759 = 0;
V P3_1760 = default;
V runs_1761 = default;
V cur_1762 = default;
V kd_1763 = default;
V nR_1764 = default;
m_1759 = 80D;
P3_1760 = Call(rep_35, V.Undef, ((V)((m_1759 + 1D))), FnTup((V _arrowThis1772, int _argc1765, V i_1771, V _a1768, V _a1769, V _a1770, V[] _rest1766) => {
IC[] _ic1774 = _ic;
double t_1773 = 0;
t_1773 = (((ToNum(i_1771) / m_1759) * 2D) * PI_22);
return CallT(add_53, V.Undef, C_1721, Call(add_53, V.Undef, Call(mul_55, V.Undef, GetC(Rg_1756, "e1", ref _ic1774[156]), ((V)((FdLibm.Cos(t_1773) * ToNum(GetC(Rg_1756, "r", ref _ic1774[157])))))), Call(mul_55, V.Undef, GetC(Rg_1756, "e2", ref _ic1774[158]), ((V)((FdLibm.Sin(t_1773) * ToNum(GetC(Rg_1756, "r", ref _ic1774[159]))))))));
return default;
}, 1, "", true));
runs_1761 = Lit(ref _sh[90], _ln[90], Arr(), Arr());
cur_1762 = V.Null;
kd_1763 = V.Null;
InvokeC(P3_1760, "forEach", ref _mc1787[130], Fn((V _arrowThis1782, int _argc1775, V P_1781, V _a1778, V _a1779, V _a1780, V[] _rest1776) => {
MC[] _mc1786 = _mc;
V q_1783 = default;
V kk_1784 = default;
q_1783 = Call(p_1716, V.Undef, GetI(P_1781, 0), GetI(P_1781, 1), GetI(P_1781, 2));
kk_1784 = ((V)((Gt(Call(dep_1720, V.Undef, P_1781), dc_1722) ? "f" : "b")));
if (!SEq(kk_1784, kd_1763)) {
if (Truthy((cur_1762 is var _t1785 && !Truthy(_t1785) ? _t1785 : (GtN(GetLen(cur_1762), 1D) ? V.True : V.False)))) {
PushC(GetK(runs_1761, kd_1763), ref _mc1786[128], cur_1762);
}
cur_1762 = (Truthy(cur_1762) ? Arr(GetIdx(cur_1762, (ToNum(GetLen(cur_1762)) - 1D))) : Arr());
kd_1763 = kk_1784;
}
PushC(cur_1762, ref _mc1786[129], q_1783);
return default;
}, 1, "", true));
if (Truthy((cur_1762 is var _t1788 && !Truthy(_t1788) ? _t1788 : (GtN(GetLen(cur_1762), 1D) ? V.True : V.False)))) {
PushC(GetK(runs_1761, kd_1763), ref _mc1787[131], cur_1762);
}
InvokeC(Arr(((V)("b")), ((V)("f"))), "forEach", ref _mc1787[133], Fn((V _arrowThis1796, int _argc1789, V s_1795, V _a1792, V _a1793, V _a1794, V[] _rest1790) => {
MC[] _mc1808 = _mc;
return InvokeC(GetK(runs_1761, s_1795), "forEach", ref _mc1808[132], Fn((V _arrowThis1804, int _argc1797, V L_1803, V _a1800, V _a1801, V _a1802, V[] _rest1798) => {
IC[] _ic1807 = _ic;
V d_1805 = default;
double op_1806 = 0;
d_1805 = Call(pth_1724, V.Undef, L_1803);
op_1806 = (SEqS(s_1795, "b") ? 0.75 : 1D);
OpSetK(@out_1723, s_1795, 0, ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_1805).S("\" fill=\"none\" stroke=\"#3a2a10\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(GetC(Rg_1756, "w", ref _ic1807[160]), ((V)(0.55)))) * ToNum(k_1717)))))).S("\" stroke-linecap=\"round\" opacity=\"").N(op_1806).S("\"/><path d=\"").V(d_1805).S("\" fill=\"none\" stroke=\"").V(GetC(Rg_1756, "col", ref _ic1807[161])).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(Rg_1756, "w", ref _ic1807[162])) * ToNum(k_1717)))))).S("\" stroke-linecap=\"round\" opacity=\"").N(op_1806).S("\"/><path d=\"").V(d_1805).S("\" fill=\"none\" stroke=\"#fff6d0\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetC(Rg_1756, "w", ref _ic1807[163])) * 0.28) * ToNum(k_1717)))))).S("\" stroke-linecap=\"round\" opacity=\"").N((op_1806 * 0.7)).S("\"/>").S("<path d=\"").V(d_1805).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetC(Rg_1756, "w", ref _ic1807[164])) * 0.5) * ToNum(k_1717)))))).S("\" stroke-linecap=\"round\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((1.4 * ToNum(k_1717)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((14D * ToNum(k_1717)))))).S("\" opacity=\"").N((SEqS(s_1795, "f") ? 0.9 : 0.4)).S("\"><animate attributeName=\"stroke-dashoffset\" values=\"0;").V(Call(f1_20, V.Undef, ((V)((((NumTruthy((ToNum(ri_1757) % 2D)) ? 1D : (-1D)) * 15.4) * ToNum(k_1717)))))).S("\" dur=\"").V(Add(((V)(2.6)), ri_1757)).S("s\" repeatCount=\"indefinite\"/></path>").End())));
return default;
}, 1, "", true));
}, 1, "", true));
nR_1764 = Call(nz_57, V.Undef, Call(cr_56, V.Undef, GetC(Rg_1756, "e1", ref _ic1809[165]), GetC(Rg_1756, "e2", ref _ic1809[166])));
if (Truthy(GetC(Rg_1756, "tk", ref _ic1809[167]))) {
Call(rep_35, V.Undef, GetC(Rg_1756, "tk", ref _ic1809[168]), Fn((V _arrowThis1817, int _argc1810, V i_1816, V _a1813, V _a1814, V _a1815, V[] _rest1811) => {
IC[] _ic1822 = _ic;
double t_1818 = 0;
V P_1819 = default;
V a_1820 = default;
V b_1821 = default;
t_1818 = (((ToNum(i_1816) / ToNum(GetC(Rg_1756, "tk", ref _ic1822[169]))) * 2D) * PI_22);
P_1819 = Call(add_53, V.Undef, C_1721, Call(add_53, V.Undef, Call(mul_55, V.Undef, GetC(Rg_1756, "e1", ref _ic1822[170]), ((V)((FdLibm.Cos(t_1818) * ToNum(GetC(Rg_1756, "r", ref _ic1822[171])))))), Call(mul_55, V.Undef, GetC(Rg_1756, "e2", ref _ic1822[172]), ((V)((FdLibm.Sin(t_1818) * ToNum(GetC(Rg_1756, "r", ref _ic1822[173]))))))));
a_1820 = CallSpread1(p_1716, V.Undef, Call(add_53, V.Undef, P_1819, Call(mul_55, V.Undef, nR_1764, ((V)((ToNum(GetC(Rg_1756, "w", ref _ic1822[175])) * 0.48))))));
b_1821 = CallSpread1(p_1716, V.Undef, Call(sub_54, V.Undef, P_1819, Call(mul_55, V.Undef, nR_1764, ((V)((ToNum(GetC(Rg_1756, "w", ref _ic1822[177])) * 0.48))))));
OpSetK(@out_1723, ((V)((Gt(Call(dep_1720, V.Undef, P_1819), dc_1722) ? "f" : "b"))), 0, ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_20, V.Undef, GetI(a_1820, 0))).S(" ").V(Call(f1_20, V.Undef, GetI(a_1820, 1))).S("L").V(Call(f1_20, V.Undef, GetI(b_1821, 0))).S(" ").V(Call(f1_20, V.Undef, GetI(b_1821, 1))).S("\" stroke=\"#5a3a0c\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)(((NumTruthy((ToNum(i_1816) % 6D)) ? 0.18 : 0.36) * ToNum(k_1717)))))).S("\"/>").End())));
return default;
}, 1, "", true));
}
if (Truthy(GetC(Rg_1756, "dots", ref _ic1809[178]))) {
Call(rep_35, V.Undef, GetC(Rg_1756, "dots", ref _ic1809[179]), Fn((V _arrowThis1830, int _argc1823, V i_1829, V _a1826, V _a1827, V _a1828, V[] _rest1824) => {
IC[] _ic1834 = _ic;
double t_1831 = 0;
V P_1832 = default;
V q_1833 = default;
t_1831 = (((ToNum(Add(i_1829, ((V)(0.5)))) / ToNum(GetC(Rg_1756, "dots", ref _ic1834[180]))) * 2D) * PI_22);
P_1832 = Call(add_53, V.Undef, C_1721, Call(add_53, V.Undef, Call(mul_55, V.Undef, GetC(Rg_1756, "e1", ref _ic1834[181]), ((V)((FdLibm.Cos(t_1831) * ToNum(GetC(Rg_1756, "r", ref _ic1834[182])))))), Call(mul_55, V.Undef, GetC(Rg_1756, "e2", ref _ic1834[183]), ((V)((FdLibm.Sin(t_1831) * ToNum(GetC(Rg_1756, "r", ref _ic1834[184]))))))));
q_1833 = CallSpread1(p_1716, V.Undef, P_1832);
OpSetK(@out_1723, ((V)((Gt(Call(dep_1720, V.Undef, P_1832), dc_1722) ? "f" : "b"))), 0, ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_20, V.Undef, GetI(q_1833, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(q_1833, 1))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.55 * ToNum(k_1717)))))).S("\" fill=\"#fff1b0\" stroke=\"#7a5a1e\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.15 * ToNum(k_1717)))))).S("\"/>").End())));
return default;
}, 1, "", true));
}
if (SEqN(ri_1757, 1D)) {
InvokeC(Arr(((V)(0D)), ((V)(PI_22))), "forEach", ref _mc1787[134], Fn((V _arrowThis1842, int _argc1835, V t_1841, V _a1838, V _a1839, V _a1840, V[] _rest1836) => {
IC[] _ic1845 = _ic;
V P_1843 = default;
V q_1844 = default;
P_1843 = Call(add_53, V.Undef, C_1721, Call(mul_55, V.Undef, GetC(Rg_1756, "e2", ref _ic1845[185]), ((V)((FdLibm.Cos(ToNum(t_1841)) * ToNum(GetC(Rg_1756, "r", ref _ic1845[186])))))));
q_1844 = CallSpread1(p_1716, V.Undef, P_1843);
OpSetK(@out_1723, ((V)((Gt(Call(dep_1720, V.Undef, P_1843), dc_1722) ? "f" : "b"))), 0, ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_20, V.Undef, GetI(q_1844, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(q_1844, 1))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(k_1717)))))).S("\" fill=\"#f0c24a\" stroke=\"#6a4a12\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.2 * ToNum(k_1717)))))).S("\"/>").End())));
return default;
}, 1, "", true));
}
return default;
}, 2, "", true));
return @out_1723;
return default;
}, 2, "", true);
SetC(N_21, "chrono26", Fn((V _arrowThis1854, int _argc1847, V S_1853, V _a1850, V _a1851, V _a1852, V[] _rest1848) => {
double zf_1855 = 0;
zf_1855 = System.Math.Sqrt(((SRc_79 * SRc_79) - (3.6 * 3.6)));
return Lit(ref _sh[132], _ln[132], ((V)(62D)), ((V)(36D)), ((V)(1D)), ((V)(5D)), Fn((V _arrowThis1862, int _argc1856, V _a1858, V _a1859, V _a1860, V _a1861, V[] _rest1857) => {
MC[] _mc1872 = _mc;
V o_1863 = default;
V on_1864 = default;
V R_1865 = default;
V BS_1866 = default;
V PD_1867 = default;
V STd_1868 = default;
V MC_1869 = default;
V MT_1870 = default;
V LU_1871 = default;
o_1863 = Arr();
on_1864 = Call(glue_33, V.Undef, o_1863);
R_1865 = Call(R0_34, V.Undef, ((V)("chr26")));
BS_1866 = Call(box_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)(4.4)), ((V)(28D)), ((V)("#17171b")), Lit(ref _sh[91], _ln[91], ((V)(2D)), ((V)("cer")), ((V)(1D)), ((V)(0.8))));
PushC(o_1863, ref _mc1872[136], BS_1866);
{
V V1_1873 = default;
V V2_1874 = default;
V IN_1875 = default;
V GL_1876 = default;
V PQ_1877 = default;
V EN_1878 = default;
V1_1873 = Call(dec_27, V.Undef, ((V)("#e8e6e2")), Lit(ref _sh[92], _ln[92], ((V)(0.42))));
V2_1874 = Call(dec_27, V.Undef, ((V)("#8a8a90")), Lit(ref _sh[93], _ln[93], ((V)(0.5))));
IN_1875 = Call(dec_27, V.Undef, BR_24);
GL_1876 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[94], _ln[94], ((V)(0.12))));
InvokeC(Call(caps_50, V.Undef, BS_1866, ((V)(2D))), "forEach", ref _mc1872[139], Fn((V _arrowThis1886, int _argc1879, V F_1885, V _a1882, V _a1883, V _a1884, V[] _rest1880) => {
MC[] _mc1906 = _mc;
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis1894, int _argc1887, V i_1893, V _a1890, V _a1891, V _a1892, V[] _rest1888) => {
MC[] _mc1905 = _mc;
double ph_1895 = 0;
double z0_1896 = 0;
ph_1895 = (ToNum(Call(R_1865, V.Undef)) * 6D);
z0_1896 = ((-10D) + (ToNum(i_1893) * 6.5));
InvokeC((NumTruthy((ToNum(i_1893) % 2D)) ? V2_1874 : V1_1873), "line", ref _mc1905[137], Call(wv_30, V.Undef, ((V)(24D)), FnTup((V _arrowThis1904, int _argc1897, V t_1903, V _a1900, V _a1901, V _a1902, V[] _rest1898) => {
return new Tup(((V)(((-27D) + (54D * ToNum(t_1903))))), ((V)(4.45)), ((V)(((z0_1896 + (2.4 * FdLibm.Sin(((ToNum(t_1903) * 5D) + ph_1895)))) + ((ToNum(t_1903) - 0.5) * 5D)))));
}, 1, "", true)), Y3_59, ((V)((0.25 + (ToNum(Call(R_1865, V.Undef)) * 0.25)))), ((V)(1D)));
return default;
}, 1, "", true));
Call(outline_48, V.Undef, IN_1875, F_1885, ((V)(0.93)), ((V)(0.32)));
InvokeC(GL_1876, "poly", ref _mc1906[138], Arr(Arr(((V)((-26D))), ((V)(4.46)), ((V)((-6D)))), Arr(((V)((-20D))), ((V)(4.46)), ((V)((-13D)))), Arr(((V)((-16D))), ((V)(4.46)), ((V)((-13D)))), Arr(((V)((-22D))), ((V)(4.46)), ((V)((-6D))))), Y3_59);
return default;
}, 1, "", true));
InvokeC(Call(sides_51, V.Undef, BS_1866, ((V)(1D))), "forEach", ref _mc1872[140], Fn((V _arrowThis1914, int _argc1907, V F_1913, V _a1910, V _a1911, V _a1912, V[] _rest1908) => {
IC[] _ic1915 = _ic;
if (GtN(GetI(GetC(F_1913, "n", ref _ic1915[187]), 2), 0.9)) {
Call(wavy_47, V.Undef, V1_1873, F_1913, FnTup((V _arrowThis1924, int _argc1916, V t_1922, V G_1923, V _a1920, V _a1921, V[] _rest1917) => {
V W_1925 = default;
{ Tup _t1926 = CallT(WH2_67, V.Undef, G_1923).Listed();
W_1925 = _t1926.Get(0);
}
return new Tup(((V)((((-ToNum(W_1925)) / 2D) + (ToNum(W_1925) * ToNum(t_1922))))), ((V)((FdLibm.Sin((ToNum(t_1922) * 7D)) * 0.8))));
return default;
}, 2, "", true), ((V)(30D)), ((V)(0.22)), ((V)(1D)));
}
return default;
}, 1, "", true));
Call(on_1864, V.Undef, BS_1866, Arr(GL_1876, V1_1873, V2_1874, IN_1875));
PQ_1877 = CallT(on_1864, V.Undef, BS_1866, Arr(Call(box_13, V.Undef, ((V)(2D)), ((V)(0.9)), ((V)(14.05)), ((V)(14D)), ((V)(2.6)), ((V)(0.34)), BR_24, Call(M__39, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(0.2)), ((V)(1D)))))), Z3_60).Get(0);
EN_1878 = Call(dec_27, V.Undef, ((V)("#5a4214")), Lit(ref _sh[96], _ln[96], ((V)(0.85))));
InvokeC(EN_1878, "line", ref _mc1872[141], Arr(Arr(((V)((-3.6))), ((V)(2.8)), ((V)(14.42))), Arr(((V)(7.6)), ((V)(2.8)), ((V)(14.42)))), Z3_60, ((V)(0.32)));
InvokeC(EN_1878, "line", ref _mc1872[142], Arr(Arr(((V)((-2.4))), ((V)(1.9)), ((V)(14.42))), Arr(((V)(6.4)), ((V)(1.9)), ((V)(14.42)))), Z3_60, ((V)(0.18)));
InvokeC(Arr(Arr(((V)((-4.4))), ((V)(1.4))), Arr(((V)(8.4)), ((V)(1.4))), Arr(((V)((-4.4))), ((V)(3.2))), Arr(((V)(8.4)), ((V)(3.2)))), "forEach", ref _mc1872[143], Fn((V _arrowThis1938, int _argc1927, V _a1929, V _a1930, V _a1931, V _a1932, V[] _rest1928) => {
V x_1935 = default;
V y_1937 = default;
{ V _t1933 = ListOf(_a1929);
{ V _t1934 = GetIdx(_t1933, 0D);
x_1935 = _t1934; }
{ V _t1936 = GetIdx(_t1933, 1D);
y_1937 = _t1936; }
}
return Call(spot_28, V.Undef, EN_1878, Arr(x_1935, y_1937, ((V)(14.42))), Z3_60, ((V)(0.22)), ((V)(0.22)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_1864, V.Undef, PQ_1877, Arr(EN_1878));
}
PD_1867 = Call(cyl_14, V.Undef, ((V)(SXc_77)), ((V)(4.4)), ((V)(0D)), ((V)(8.6)), ((V)(1.8)), ((V)("#c9a24a")), Call(M__39, V.Undef, Lit(ref _sh[97], _ln[97], ((V)(30D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.8)), ((V)(0D)), ((V)(0.94)))))));
PushC(o_1863, ref _mc1872[144], PD_1867);
{
V TK_1939 = default;
V HL_1940 = default;
TK_1939 = Call(dec_27, V.Undef, ((V)("#5a3a0c")), Lit(ref _sh[98], _ln[98], ((V)(0.8))));
HL_1940 = Call(dec_27, V.Undef, ((V)("#fff6d0")), Lit(ref _sh[99], _ln[99], ((V)(0.5))));
Call(rep_35, V.Undef, ((V)(36D)), Fn((V _arrowThis1948, int _argc1941, V i_1947, V _a1944, V _a1945, V _a1946, V[] _rest1942) => {
MC[] _mc1950 = _mc;
double a_1949 = 0;
a_1949 = (((ToNum(i_1947) / 36D) * 2D) * PI_22);
InvokeC(TK_1939, "line", ref _mc1950[145], Arr(Arr(((V)((SXc_77 + (FdLibm.Cos(a_1949) * 7D)))), ((V)(6.22)), ((V)((FdLibm.Sin(a_1949) * 7D)))), Arr(((V)((SXc_77 + (FdLibm.Cos(a_1949) * (NumTruthy((ToNum(i_1947) % 3D)) ? 7.7 : 8.2))))), ((V)(6.22)), ((V)((FdLibm.Sin(a_1949) * (NumTruthy((ToNum(i_1947) % 3D)) ? 7.7 : 8.2)))))), Y3_59, ((V)((NumTruthy((ToNum(i_1947) % 3D)) ? 0.14 : 0.24))));
return default;
}, 1, "", true));
Call(ringY_32, V.Undef, HL_1940, ((V)(SXc_77)), ((V)(0D)), ((V)(8.3)), ((V)(6.22)), ((V)(0.2)), ((V)(48D)));
Call(on_1864, V.Undef, PD_1867, Arr(TK_1939, HL_1940, Call(cyl_14, V.Undef, ((V)(SXc_77)), ((V)(6.2)), ((V)(0D)), ((V)(6.2)), ((V)(0.22)), ((V)("#6ac8ff")), Call(em_43, V.Undef, Lit(ref _sh[100], _ln[100], ((V)(28D)))))));
}
STd_1868 = Call(cyl_14, V.Undef, ((V)(MXc_80)), ((V)(4.4)), ((V)(0D)), ((V)(7.8)), ((V)(2.8)), ((V)("#4a2c18")), Call(W__40, V.Undef, Lit(ref _sh[101], _ln[101], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.8)), ((V)(0D)), ((V)(0.9)))))));
PushC(o_1863, ref _mc1872[146], STd_1868);
{
V G1_1951 = default;
V G2_1952 = default;
V LBp_1953 = default;
V EN_1954 = default;
G1_1951 = Call(dec_27, V.Undef, ((V)("#24160c")), Lit(ref _sh[102], _ln[102], ((V)(0.55))));
G2_1952 = Call(dec_27, V.Undef, ((V)("#7a4e2e")), Lit(ref _sh[103], _ln[103], ((V)(0.5))));
InvokeC(Arr(((V)(1.6)), ((V)(2.8)), ((V)(4D)), ((V)(5.2)), ((V)(6.4))), "forEach", ref _mc1872[148], Fn((V _arrowThis1963, int _argc1955, V r_1961, V i_1962, V _a1959, V _a1960, V[] _rest1956) => {
MC[] _mc1973 = _mc;
return InvokeC((NumTruthy((ToNum(i_1962) % 2D)) ? G2_1952 : G1_1951), "line", ref _mc1973[147], Call(wv_30, V.Undef, ((V)(30D)), FnTup((V _arrowThis1971, int _argc1964, V t_1970, V _a1967, V _a1968, V _a1969, V[] _rest1965) => {
double a_1972 = 0;
a_1972 = ((ToNum(t_1970) * 2D) * PI_22);
return new Tup(((V)((MXc_80 + ((FdLibm.Cos(a_1972) * ToNum(r_1961)) * (1D + (0.05 * FdLibm.Sin(ToNum(Add(((V)((a_1972 * 4D))), i_1962))))))))), ((V)(7.22)), ((V)((FdLibm.Sin(a_1972) * ToNum(r_1961)))));
return default;
}, 1, "", true)), Y3_59, ((V)(0.16)));
}, 2, "", true));
LBp_1953 = CallT(on_1864, V.Undef, STd_1868, Arr(Call(box_13, V.Undef, ((V)(MXc_80)), ((V)(5D)), ((V)(7.6)), ((V)(6D)), ((V)(1.6)), ((V)(0.3)), BR_24, Call(M__39, V.Undef, Lit(ref _sh[104], _ln[104], ((V)(0.2)), ((V)(1D)))))), Z3_60).Get(0);
EN_1954 = Call(dec_27, V.Undef, ((V)("#5a4214")), Lit(ref _sh[105], _ln[105], ((V)(0.85))));
InvokeC(EN_1954, "line", ref _mc1872[149], Arr(Arr(((V)((MXc_80 - 2.4))), ((V)(6D)), ((V)(7.92))), Arr(((V)((MXc_80 + 2.4))), ((V)(6D)), ((V)(7.92)))), Z3_60, ((V)(0.2)));
InvokeC(EN_1954, "line", ref _mc1872[150], Arr(Arr(((V)((MXc_80 - 1.6))), ((V)(5.5)), ((V)(7.92))), Arr(((V)((MXc_80 + 1.6))), ((V)(5.5)), ((V)(7.92)))), Z3_60, ((V)(0.14)));
Call(on_1864, V.Undef, LBp_1953, Arr(EN_1954));
Call(on_1864, V.Undef, STd_1868, Arr(G1_1951, G2_1952, Call(rod_36, V.Undef, Arr(((V)(MXc_80)), ((V)(7.2)), ((V)(0D))), Arr(((V)(MXc_80)), ((V)(9.6)), ((V)(0D))), ((V)(0.55)), ((V)("#9aa3a8")), Call(M__39, V.Undef, Lit(ref _sh[106], _ln[106], ((V)(8D)))))));
}
MC_1869 = Arr(((V)(MXc_80)), ((V)((8.8 + (6D * 0.82)))), ((V)(0D)));
MT_1870 = Call(ball_12, V.Undef, ((V)(MXc_80)), ((V)(8.8)), ((V)(0D)), ((V)(6D)), ((V)("#3b393c")), Lit(ref _sh[107], _ln[107], ((V)(0.82)), ((V)(6D)), ((V)(16D)), ((V)("metal"))));
PushC(o_1863, ref _mc1872[151], MT_1870);
LU_1871 = InvokeC(Arr(Arr(((V)((-2.8))), ((V)(1.8)), ((V)(1.2)), ((V)(4.2))), Arr(((V)(2.8)), ((V)(2.4)), ((V)((-1.4))), ((V)(4D))), Arr(((V)(0.2)), ((V)(3.4)), ((V)((-0.6))), ((V)(3.6)))), "map", ref _mc1872[152], Fn((V _arrowThis1989, int _argc1974, V _a1976, V _a1977, V _a1978, V _a1979, V[] _rest1975) => {
IC[] _ic1992 = _ic;
V c_1990 = default;
V S1_1991 = default;
V dx_1982 = default;
V dy_1984 = default;
V dz_1986 = default;
V r_1988 = default;
{ V _t1980 = ListOf(_a1976);
{ V _t1981 = GetIdx(_t1980, 0D);
dx_1982 = _t1981; }
{ V _t1983 = GetIdx(_t1980, 1D);
dy_1984 = _t1983; }
{ V _t1985 = GetIdx(_t1980, 2D);
dz_1986 = _t1985; }
{ V _t1987 = GetIdx(_t1980, 3D);
r_1988 = _t1987; }
}
c_1990 = Call(add_53, V.Undef, MC_1869, Arr(dx_1982, dy_1984, dz_1986));
S1_1991 = Call(ball_12, V.Undef, GetI(c_1990, 0), ((V)((ToNum(GetI(c_1990, 1)) - (ToNum(r_1988) * 0.85)))), GetI(c_1990, 2), r_1988, ((V)("#403e41")), Lit(ref _sh[108], _ln[108], ((V)(0.85)), ((V)(5D)), ((V)(12D)), ((V)("metal"))));
SetC(S1_1991, "fn", Call(nz_57, V.Undef, Arr(dx_1982, dy_1984, dz_1986)), ref _ic1992[188]);
return Lit(ref _sh[109], _ln[109], S1_1991, c_1990, r_1988, ((V)((ToNum(r_1988) * 0.85))));
return default;
}, 1, "", true));
Call(on_1864, V.Undef, MT_1870, InvokeC(LU_1871, "map", ref _mc1872[153], Fn((V _arrowThis2000, int _argc1993, V l_1999, V _a1996, V _a1997, V _a1998, V[] _rest1994) => {
IC[] _ic2001 = _ic;
return GetC(l_1999, "S", ref _ic2001[189]);
}, 1, "", true)));
InvokeC(LU_1871, "forEach", ref _mc1872[154], Fn((V _arrowThis2009, int _argc2002, V l_2008, V _a2005, V _a2006, V _a2007, V[] _rest2003) => {
IC[] _ic2010 = _ic;
SetC(GetC(l_2008, "S", ref _ic2010[191]), "fn", Call(nz_57, V.Undef, Call(sub_54, V.Undef, GetC(l_2008, "c", ref _ic2010[190]), MC_1869)), ref _ic2010[192]);
return default;
}, 1, "", true));
InvokeC(InvokeC(Arr(Lit(ref _sh[115], _ln[115], MT_1870, MC_1869, ((V)(6D)), ((V)((6D * 0.82))))), "concat", ref _mc1872[155], LU_1871), "forEach", ref _mc1872[156], Fn((V _arrowThis2019, int _argc2011, V l_2017, V li_2018, V _a2015, V _a2016, V[] _rest2012) => {
IC[] _ic2026 = _ic;
V f_2020 = default;
V TP_2021 = default;
V TR_2022 = default;
V RS_2023 = default;
V MG_2024 = default;
V FC_2025 = default;
f_2020 = Call(eS_64, V.Undef, GetC(l_2017, "c", ref _ic2026[193]), GetC(l_2017, "r", ref _ic2026[194]), GetC(l_2017, "ry", ref _ic2026[195]), GetC(l_2017, "r", ref _ic2026[196]));
TP_2021 = Call(dec_27, V.Undef, ((V)("#1f1e21")), Lit(ref _sh[110], _ln[110], ((V)(0.55))));
TR_2022 = Call(dec_27, V.Undef, ((V)("#57555a")), Lit(ref _sh[111], _ln[111], ((V)(0.28))));
RS_2023 = Call(dec_27, V.Undef, ((V)("#8a4e26")), Lit(ref _sh[112], _ln[112], ((V)(0.55))));
MG_2024 = Call(dec_27, V.Undef, ((V)("#e6ebf0")), Lit(ref _sh[113], _ln[113], ((V)(0.9))));
FC_2025 = Call(dec_27, V.Undef, ((V)("#2a2629")), Lit(ref _sh[114], _ln[114], ((V)(0.6))));
Call(rep_35, V.Undef, ((V)(Round((ToNum(GetC(l_2017, "r", ref _ic2026[197])) * 2.2)))), Fn((V _arrowThis2033, int _argc2027, V _a2029, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
IC[] _ic2038 = _ic;
V p0_2034 = default;
V n0_2035 = default;
double rr_2036 = 0;
{ Tup _t2037 = CallT(f_2020, V.Undef, Arr(((V)(((ToNum(Call(R_1865, V.Undef)) - 0.5) * 2D))), Add(((V)(0.1)), Call(R_1865, V.Undef)), ((V)(((ToNum(Call(R_1865, V.Undef)) - 0.4) * 2D))))).Listed();
p0_2034 = _t2037.Get(0);
n0_2035 = _t2037.Get(1);
}
rr_2036 = (ToNum(GetC(l_2017, "r", ref _ic2038[198])) * (0.12 + (ToNum(Call(R_1865, V.Undef)) * 0.1)));
Call(spot_28, V.Undef, TP_2021, p0_2034, n0_2035, ((V)(rr_2036)), ((V)((rr_2036 * 0.8))), ((V)((ToNum(Call(R_1865, V.Undef)) * 3D))), ((V)(9D)));
Call(spot_28, V.Undef, TR_2022, Call(add_53, V.Undef, p0_2034, Call(mul_55, V.Undef, n0_2035, ((V)((-0.01))))), n0_2035, ((V)((rr_2036 * 1.35))), ((V)((rr_2036 * 1.1))), ((V)((ToNum(Call(R_1865, V.Undef)) * 3D))), ((V)(10D)));
return default;
}, 0, "", true));
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis2045, int _argc2039, V _a2041, V _a2042, V _a2043, V _a2044, V[] _rest2040) => {
V p0_2046 = default;
V n0_2047 = default;
{ Tup _t2048 = CallT(f_2020, V.Undef, Arr(((V)(((ToNum(Call(R_1865, V.Undef)) - 0.5) * 2D))), ((V)((ToNum(Call(R_1865, V.Undef)) * 0.8))), Add(((V)(0.3)), Call(R_1865, V.Undef)))).Listed();
p0_2046 = _t2048.Get(0);
n0_2047 = _t2048.Get(1);
}
Call(spot_28, V.Undef, RS_2023, p0_2046, n0_2047, ((V)((0.4 + (ToNum(Call(R_1865, V.Undef)) * 0.5)))), ((V)((0.3 + (ToNum(Call(R_1865, V.Undef)) * 0.3)))), ((V)((ToNum(Call(R_1865, V.Undef)) * 3D))), ((V)(7D)));
return default;
}, 0, "", true));
Call(rep_35, V.Undef, ((V)(10D)), Fn((V _arrowThis2055, int _argc2049, V _a2051, V _a2052, V _a2053, V _a2054, V[] _rest2050) => {
V p0_2056 = default;
V n0_2057 = default;
{ Tup _t2058 = CallT(f_2020, V.Undef, Arr(((V)(((ToNum(Call(R_1865, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_1865, V.Undef)) - 0.3) * 2D))), ((V)(((ToNum(Call(R_1865, V.Undef)) - 0.5) * 2D))))).Listed();
p0_2056 = _t2058.Get(0);
n0_2057 = _t2058.Get(1);
}
Call(spot_28, V.Undef, FC_2025, p0_2056, n0_2057, ((V)(0.25)), ((V)(0.18)), ((V)((ToNum(Call(R_1865, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
if (LtN(li_2018, 2D)) {
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis2065, int _argc2059, V _a2061, V _a2062, V _a2063, V _a2064, V[] _rest2060) => {
V p0_2066 = default;
V n0_2067 = default;
{ Tup _t2068 = CallT(f_2020, V.Undef, Arr(((V)(((-0.5) + (ToNum(Call(R_1865, V.Undef)) - 0.5)))), ((V)((0.7 + (ToNum(Call(R_1865, V.Undef)) * 0.4)))), ((V)((0.3 + (ToNum(Call(R_1865, V.Undef)) - 0.5)))))).Listed();
p0_2066 = _t2068.Get(0);
n0_2067 = _t2068.Get(1);
}
Call(spot_28, V.Undef, MG_2024, p0_2066, n0_2067, ((V)(0.14)), ((V)(0.09)), ((V)((ToNum(Call(R_1865, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
}
Call(on_1864, V.Undef, GetC(l_2017, "S", ref _ic2026[199]), Arr(TR_2022, TP_2021, RS_2023, FC_2025, MG_2024));
return default;
}, 2, "", true));
{
V nC_2069 = default;
V u_2070 = default;
V v_2071 = default;
V c0_2072 = default;
V CF_2073 = default;
V W1_2074 = default;
V W2_2075 = default;
V RM_2076 = default;
V GL_2077 = default;
V Q_2078 = default;
nC_2069 = Call(nz_57, V.Undef, Arr(((V)(0.45)), ((V)(0.2)), ((V)(0.87))));
u_2070 = Call(nz_57, V.Undef, Call(cr_56, V.Undef, Y3_59, nC_2069));
v_2071 = Call(cr_56, V.Undef, nC_2069, u_2070);
c0_2072 = Call(add_53, V.Undef, MC_1869, Call(mul_55, V.Undef, nC_2069, ((V)(4.6))));
CF_2073 = Call(dec_27, V.Undef, ((V)("#a9b0ba")));
W1_2074 = Call(dec_27, V.Undef, ((V)("#545b66")), Lit(ref _sh[116], _ln[116], ((V)(0.85))));
W2_2075 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[117], _ln[117], ((V)(0.8))));
RM_2076 = Call(dec_27, V.Undef, ((V)("#5a585e")), Lit(ref _sh[118], _ln[118], ((V)(0.9))));
GL_2077 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[119], _ln[119], ((V)(0.6))));
Q_2078 = Call(rep_35, V.Undef, ((V)(22D)), FnTup((V _arrowThis2086, int _argc2079, V i_2085, V _a2082, V _a2083, V _a2084, V[] _rest2080) => {
double a_2087 = 0;
double rr_2088 = 0;
a_2087 = (((ToNum(i_2085) / 22D) * 2D) * PI_22);
rr_2088 = (3.7 * ((1D + (0.08 * FdLibm.Sin(((a_2087 * 3D) + 1D)))) + (0.05 * FdLibm.Cos((a_2087 * 5D)))));
return CallT(add_53, V.Undef, c0_2072, Call(add_53, V.Undef, Call(mul_55, V.Undef, u_2070, ((V)((FdLibm.Cos(a_2087) * rr_2088)))), Call(mul_55, V.Undef, v_2071, ((V)(((FdLibm.Sin(a_2087) * rr_2088) * 0.85))))));
return default;
}, 1, "", true));
InvokeC(CF_2073, "poly", ref _mc1872[157], Q_2078, nC_2069);
InvokeC(Arr(((V)(0.3)), ((V)((0.3 + (PI_22 / 3D)))), ((V)((0.3 + ((2D * PI_22) / 3D))))), "forEach", ref _mc1872[158], Fn((V _arrowThis2097, int _argc2089, V a_2095, V j_2096, V _a2093, V _a2094, V[] _rest2090) => {
Call(hatch_46, V.Undef, W1_2074, Lit(ref _sh[120], _ln[120], Q_2078, nC_2069), a_2095, ((V)(0.95)), ((V)(0.24)), Lit(ref _sh[121], _ln[121], ((V)(0.94)), ((V)((ToNum(j_2096) * 0.3)))));
Call(hatch_46, V.Undef, W2_2075, Lit(ref _sh[122], _ln[122], Q_2078, nC_2069), a_2095, ((V)(0.95)), ((V)(0.14)), Lit(ref _sh[123], _ln[123], ((V)(0.94)), ((V)(((ToNum(j_2096) * 0.3) + 0.45)))));
return default;
}, 2, "", true));
InvokeC(RM_2076, "line", ref _mc1872[160], InvokeC(Q_2078, "concat", ref _mc1872[159], Arr(GetI(Q_2078, 0))), nC_2069, ((V)(0.4)));
InvokeC(GL_2077, "line", ref _mc1872[161], Arr(Call(add_53, V.Undef, c0_2072, Call(add_53, V.Undef, Call(mul_55, V.Undef, u_2070, ((V)((-2.6)))), Call(mul_55, V.Undef, v_2071, ((V)(1.6))))), Call(add_53, V.Undef, c0_2072, Call(add_53, V.Undef, Call(mul_55, V.Undef, u_2070, ((V)(1.2))), Call(mul_55, V.Undef, v_2071, ((V)((-2.2))))))), nC_2069, ((V)(0.5)), ((V)(1D)));
Call(on_1864, V.Undef, MT_1870, Arr(CF_2073, W1_2074, W2_2075, RM_2076, GL_2077));
}
return o_1863;
return default;
}, 0, "build", true), Arr(Lit(ref _sh[130], _ln[130], Fn((V _arrowThis2104, int _argc2098, V _a2100, V _a2101, V _a2102, V _a2103, V[] _rest2099) => {
MC[] _mc2120 = _mc;
V o_2105 = default;
V on_2106 = default;
V R_2107 = default;
V c_2108 = default;
V SP_2109 = default;
V gp_2110 = default;
V ML_2111 = default;
V STr_2112 = default;
V CN_2113 = default;
V HL_2114 = default;
V stars_2115 = default;
V DL_2116 = default;
V TK_2117 = default;
V BZ_2118 = default;
double zz_2119 = 0;
o_2105 = Arr();
on_2106 = Call(glue_33, V.Undef, o_2105);
R_2107 = Call(R0_34, V.Undef, ((V)("chr26s")));
c_2108 = Arr(((V)(SXc_77)), ((V)(SYc_78)), ((V)(0D)));
SP_2109 = Call(ball_12, V.Undef, ((V)(SXc_77)), ((V)((SYc_78 - SRc_79))), ((V)(0D)), ((V)(SRc_79)), ((V)("#1c2b52")), Lit(ref _sh[124], _ln[124], ((V)(8D)), ((V)(22D)), ((V)(1D)), ((V)("metal"))));
PushC(o_2105, ref _mc2120[162], SP_2109);
gp_2110 = FnTup((V _arrowThis2128, int _argc2121, V d_2127, V _a2124, V _a2125, V _a2126, V[] _rest2122) => {
d_2127 = Call(nz_57, V.Undef, d_2127);
return new Tup(Call(add_53, V.Undef, c_2108, Call(mul_55, V.Undef, d_2127, ((V)((SRc_79 + 0.02))))), d_2127);
return default;
}, 1, "", true);
ML_2111 = Call(dec_27, V.Undef, ((V)("#c9a24a")), Lit(ref _sh[125], _ln[125], ((V)(0.7))));
STr_2112 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[126], _ln[126], ((V)(0.9))));
CN_2113 = Call(dec_27, V.Undef, ((V)("#9fb4e0")), Lit(ref _sh[127], _ln[127], ((V)(0.5))));
HL_2114 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[128], _ln[128], ((V)(0.45))));
Call(rep_35, V.Undef, ((V)(6D)), Fn((V _arrowThis2136, int _argc2129, V m_2135, V _a2132, V _a2133, V _a2134, V[] _rest2130) => {
double ph_2137 = 0;
ph_2137 = ((ToNum(m_2135) * PI_22) / 6D);
Call(lineOn_65, V.Undef, ML_2111, FnTup((V _arrowThis2145, int _argc2138, V t_2144, V _a2141, V _a2142, V _a2143, V[] _rest2139) => {
return CallT(gp_2110, V.Undef, Arr(((V)((FdLibm.Sin((ToNum(t_2144) * PI_22)) * FdLibm.Cos(ph_2137)))), ((V)(FdLibm.Cos((ToNum(t_2144) * PI_22)))), ((V)((FdLibm.Sin((ToNum(t_2144) * PI_22)) * FdLibm.Sin(ph_2137))))));
}, 1, "", true), ((V)(24D)), ((V)(0.12)));
return default;
}, 1, "", true));
Call(lineOn_65, V.Undef, ML_2111, FnTup((V _arrowThis2153, int _argc2146, V t_2152, V _a2149, V _a2150, V _a2151, V[] _rest2147) => {
return CallT(gp_2110, V.Undef, Arr(((V)(FdLibm.Cos(((ToNum(t_2152) * 2D) * PI_22)))), ((V)(0D)), ((V)(FdLibm.Sin(((ToNum(t_2152) * 2D) * PI_22))))));
}, 1, "", true), ((V)(40D)), ((V)(0.3)));
stars_2115 = Call(rep_35, V.Undef, ((V)(26D)), FnTup((V _arrowThis2160, int _argc2154, V _a2156, V _a2157, V _a2158, V _a2159, V[] _rest2155) => {
return new Tup(((V)(((ToNum(Call(R_2107, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_2107, V.Undef)) - 0.4) * 2D))), ((V)(((ToNum(Call(R_2107, V.Undef)) - 0.5) * 2D))));
}, 0, "", true));
InvokeC(stars_2115, "forEach", ref _mc2120[163], Fn((V _arrowThis2168, int _argc2161, V d_2167, V _a2164, V _a2165, V _a2166, V[] _rest2162) => {
V p0_2169 = default;
V n0_2170 = default;
{ Tup _t2171 = CallT(gp_2110, V.Undef, d_2167).Listed();
p0_2169 = _t2171.Get(0);
n0_2170 = _t2171.Get(1);
}
Call(spot_28, V.Undef, STr_2112, p0_2169, n0_2170, ((V)(0.13)), ((V)(0.13)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis2179, int _argc2172, V i_2178, V _a2175, V _a2176, V _a2177, V[] _rest2173) => {
MC[] _mc2182 = _mc;
Tup a_2180 = default;
Tup b_2181 = default;
a_2180 = CallT(gp_2110, V.Undef, GetIdx(stars_2115, (ToNum(i_2178) * 3D)));
b_2181 = CallT(gp_2110, V.Undef, GetIdx(stars_2115, ((ToNum(i_2178) * 3D) + 1D)));
InvokeC(CN_2113, "line", ref _mc2182[164], Arr(a_2180.Get(0), b_2181.Get(0)), Arr(a_2180.Get(1), b_2181.Get(1)), ((V)(0.08)));
return default;
}, 1, "", true));
{
V p0_2183 = default;
V n0_2184 = default;
{ Tup _t2185 = CallT(gp_2110, V.Undef, Arr(((V)((-0.5))), ((V)(0.72)), ((V)(0.45)))).Listed();
p0_2183 = _t2185.Get(0);
n0_2184 = _t2185.Get(1);
}
Call(spot_28, V.Undef, HL_2114, p0_2183, n0_2184, ((V)(1.4)), ((V)(0.8)), ((V)(0.6)), ((V)(12D)));
}
Call(on_2106, V.Undef, SP_2109, Arr(ML_2111, CN_2113, STr_2112, HL_2114));
DL_2116 = Call(disc_16, V.Undef, ((V)(SXc_77)), ((V)(SYc_78)), ((V)(zf_1855)), ((V)(3.6)), ((V)(0.3)), ((V)("#fbf6ea")), Lit(ref _sh[129], _ln[129], ((V)(24D))));
TK_2117 = Call(dec_27, V.Undef, ((V)("#2a2a30")));
BZ_2118 = Call(dec_27, V.Undef, ((V)("#e2b14a")));
zz_2119 = (zf_1855 + 0.31);
Call(on_2106, V.Undef, SP_2109, Arr(DL_2116), Z3_60);
Call(rep_35, V.Undef, ((V)(12D)), Fn((V _arrowThis2193, int _argc2186, V i_2192, V _a2189, V _a2190, V _a2191, V[] _rest2187) => {
MC[] _mc2196 = _mc;
double a_2194 = 0;
double r0_2195 = 0;
a_2194 = (((ToNum(i_2192) / 12D) * 2D) * PI_22);
r0_2195 = (NumTruthy((ToNum(i_2192) % 3D)) ? 2.9 : 2.5);
InvokeC(TK_2117, "line", ref _mc2196[165], Arr(Arr(((V)((SXc_77 + (FdLibm.Sin(a_2194) * r0_2195)))), ((V)((SYc_78 + (FdLibm.Cos(a_2194) * r0_2195)))), ((V)(zz_2119))), Arr(((V)((SXc_77 + (FdLibm.Sin(a_2194) * 3.25)))), ((V)((SYc_78 + (FdLibm.Cos(a_2194) * 3.25)))), ((V)(zz_2119)))), Z3_60, ((V)((NumTruthy((ToNum(i_2192) % 3D)) ? 0.16 : 0.32))));
return default;
}, 1, "", true));
InvokeC(BZ_2118, "line", ref _mc2120[166], Call(rep_35, V.Undef, ((V)(41D)), FnTup((V _arrowThis2204, int _argc2197, V i_2203, V _a2200, V _a2201, V _a2202, V[] _rest2198) => {
double a_2205 = 0;
a_2205 = (((ToNum(i_2203) / 40D) * 2D) * PI_22);
return new Tup(((V)((SXc_77 + (FdLibm.Cos(a_2205) * 3.55)))), ((V)((SYc_78 + (FdLibm.Sin(a_2205) * 3.55)))), ((V)(zz_2119)));
return default;
}, 1, "", true)), Z3_60, ((V)(0.36)));
Call(on_2106, V.Undef, DL_2116, Arr(TK_2117, BZ_2118));
return o_2105;
return default;
}, 0, "build", true), Fn((V _arrowThis2214, int _argc2206, V p_2212, V s_2213, V _a2210, V _a2211, V[] _rest2207) => {
IC[] _ic2252 = _ic;
double k_2215 = 0;
V RS_2216 = default;
V O_2217 = default;
V o0_2218 = default;
JsStrBuf hd_2219 = null;
k_2215 = ((ToNum(CallT(p_2212, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_2212, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(CA_26));
RS_2216 = Call(ringsSVG_82, V.Undef, p_2212, ((V)(k_2215)));
O_2217 = Arr(((V)(SXc_77)), ((V)(SYc_78)), ((V)((zf_1855 + 0.35))));
o0_2218 = CallSpread1(p_2212, V.Undef, O_2217);
hd_2219 = JsStrBuf.Local("");
if (((ToNum(CallT(p_2212, V.Undef, GetI(O_2217, 0), GetI(O_2217, 1), Add(GetI(O_2217, 2), ((V)(1D)))).Get(1)) - ToNum(GetI(o0_2218, 1))) > 0.002)) {
V mtx_2220 = default;
V M_2221 = default;
V hand_2222 = default;
mtx_2220 = Fn((V _arrowThis2231, int _argc2223, V a_2229, V b_2230, V _a2227, V _a2228, V[] _rest2224) => {
MC[] _mc2240 = _mc;
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetI(a_2229, 0)) - ToNum(GetI(o0_2218, 0))))), ((V)((ToNum(GetI(a_2229, 1)) - ToNum(GetI(o0_2218, 1))))), ((V)((ToNum(GetI(b_2230, 0)) - ToNum(GetI(o0_2218, 0))))), ((V)((ToNum(GetI(b_2230, 1)) - ToNum(GetI(o0_2218, 1))))), GetI(o0_2218, 0), GetI(o0_2218, 1)), "map", ref _mc2240[167], Fn((V _arrowThis2239, int _argc2232, V v_2238, V _a2235, V _a2236, V _a2237, V[] _rest2233) => {
return ((V)((Round((ToNum(v_2238) * 10000D)) / 10000D)));
}, 1, "", true)), "join", ref _mc2240[168], ((V)(" ")))).S(")").End()));
}, 2, "", true);
M_2221 = Call(mtx_2220, V.Undef, Call(p_2212, V.Undef, Add(GetI(O_2217, 0), ((V)(1D))), GetI(O_2217, 1), GetI(O_2217, 2)), Call(p_2212, V.Undef, GetI(O_2217, 0), ((V)((ToNum(GetI(O_2217, 1)) - 1D))), GetI(O_2217, 2)));
hand_2222 = Fn((V _arrowThis2251, int _argc2241, V L_2247, V w_2248, V col_2249, V d_2250, V[] _rest2242) => {
return ((V)(JsStrBuf.Begin().S("<line x1=\"0\" y1=\"0.4\" x2=\"0\" y2=\"").N((-ToNum(L_2247))).S("\" stroke=\"").V(col_2249).S("\" stroke-width=\"").V(w_2248).S("\" stroke-linecap=\"round\"><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"").V(d_2250).S("s\" repeatCount=\"indefinite\"/></line>").End()));
}, 4, "", true);
hd_2219.Set(JsStrBuf.Begin().S("<g transform=\"").V(M_2221).S("\">").V(Call(hand_2222, V.Undef, ((V)(1.8)), ((V)(0.34)), ((V)("#1f2230")), ((V)(120D)))).V(Call(hand_2222, V.Undef, ((V)(2.7)), ((V)(0.22)), ((V)("#1f2230")), ((V)(12D)))).V(Call(hand_2222, V.Undef, ((V)(2.9)), ((V)(0.1)), ((V)("#c8303a")), ((V)(3D)))).S("<circle r=\"0.32\" fill=\"#c9a24a\"/></g>").End());
}
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(bobA_44, V.Undef, Call(f1_20, V.Undef, ((V)((2.2 * k_2215)))), ((V)(3.4)))).V(GetC(RS_2216, "b", ref _ic2252[200])).V(s_2213).S(hd_2219.Str).V(GetC(RS_2216, "f", ref _ic2252[201])).S("</g>").End()));
return default;
}, 2, "wrap", true))), Fn((V _arrowThis2260, int _argc2253, V c_2259, V _a2256, V _a2257, V _a2258, V[] _rest2254) => {
MC[] _mc2278 = _mc;
IC[] _ic2269 = _ic;
V p_2261 = default;
V k_2262 = default;
Tup top_2263 = default;
V q0_2264 = default;
V q1_2265 = default;
V q2_2266 = default;
V q3_2267 = default;
JsStrBuf f_2268 = null;
p_2261 = GetC(c_2259, "p", ref _ic2269[202]);
k_2262 = GetC(c_2259, "k", ref _ic2269[203]);
top_2263 = CallT(p_2261, V.Undef, ((V)(SXc_77)), ((V)(6.3)), ((V)(0D)));
q0_2264 = Call(p_2261, V.Undef, ((V)((SXc_77 - 5.5))), ((V)(6.3)), ((V)(0D)));
q1_2265 = Call(p_2261, V.Undef, ((V)((SXc_77 + 5.5))), ((V)(6.3)), ((V)(0D)));
q2_2266 = Call(p_2261, V.Undef, ((V)((SXc_77 + 3D))), ((V)(((SYc_78 - SRc_79) - 1D))), ((V)(0D)));
q3_2267 = Call(p_2261, V.Undef, ((V)((SXc_77 - 3D))), ((V)(((SYc_78 - SRc_79) - 1D))), ((V)(0D)));
f_2268 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(Arr(q0_2264, q1_2265, q2_2266, q3_2267), "map", ref _mc2278[169], Fn((V _arrowThis2277, int _argc2270, V q_2276, V _a2273, V _a2274, V _a2275, V[] _rest2271) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(q_2276, 0))).S(" ").V(Call(f1_20, V.Undef, GetI(q_2276, 1))).End()));
}, 1, "", true)), "join", ref _mc2278[170], ((V)("L")))).S("Z\" fill=\"url(#q26bm)\" opacity=\"0.5\"><animate attributeName=\"opacity\" values=\"0.25;0.6;0.25\" dur=\"3.4s\" repeatCount=\"indefinite\"/></path>").End());
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis2286, int _argc2279, V i_2285, V _a2282, V _a2283, V _a2284, V[] _rest2280) => {
f_2268.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, top_2263.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, top_2263.Get(1))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((3D * ToNum(k_2262)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)(((3D * ToNum(k_2262)) * ToNum(SA_25)))))).S("\" fill=\"none\" stroke=\"#9fe6ff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(k_2262)))))).S("\" opacity=\"0\"><animate attributeName=\"rx\" values=\"").V(Call(f1_20, V.Undef, ((V)((2D * ToNum(k_2262)))))).S(";").V(Call(f1_20, V.Undef, ((V)((8D * ToNum(k_2262)))))).S("\" dur=\"2.4s\" begin=\"").N(((-ToNum(i_2285)) * 1.2)).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"").V(Call(f1_20, V.Undef, ((V)(((2D * ToNum(k_2262)) * ToNum(SA_25)))))).S(";").V(Call(f1_20, V.Undef, ((V)(((8D * ToNum(k_2262)) * ToNum(SA_25)))))).S("\" dur=\"2.4s\" begin=\"").N(((-ToNum(i_2285)) * 1.2)).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"2.4s\" begin=\"").N(((-ToNum(i_2285)) * 1.2)).S("s\" repeatCount=\"indefinite\"/></ellipse>");
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis2294, int _argc2287, V i_2293, V _a2290, V _a2291, V _a2292, V[] _rest2288) => {
Tup s_2295 = default;
s_2295 = CallT(p_2261, V.Undef, ((V)(((MXc_80 + 2D) + ((ToNum(i_2293) - 1D) * 2.4)))), ((V)((12D + (ToNum(i_2293) * 1.4)))), ((V)(5.2)));
f_2268.S("<circle cx=\"").V(Call(f1_20, V.Undef, s_2295.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, s_2295.Get(1))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.45 * ToNum(k_2262)))))).S("\" fill=\"#ffffff\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;1;0;0\" dur=\"2.6s\" begin=\"").N(((-ToNum(i_2293)) * 0.85)).S("s\" repeatCount=\"indefinite\"/></circle>");
return default;
}, 1, "", true));
return Lit(ref _sh[131], _ln[131], ((V)("<linearGradient id=\"q26bm\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#9fe6ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#9fe6ff\" stop-opacity=\"0\"/></linearGradient>")), ((V)("")), ((V)(f_2268.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic90[204]);
fruitDecor_83 = Fn((V _arrowThis2308, int _argc2296, V D_2302, V f_2303, V R_2304, V n_2305, V[] _rest2297) => {
V r0_2306 = default;
V r1_2307 = default;
r0_2306 = (_argc2296 > 4 ? _rest2297[0] : V.Undef);
r1_2307 = (_argc2296 > 5 ? _rest2297[1] : V.Undef);
return Call(rep_35, V.Undef, n_2305, Fn((V _arrowThis2315, int _argc2309, V _a2311, V _a2312, V _a2313, V _a2314, V[] _rest2310) => {
V p0_2316 = default;
V n0_2317 = default;
{ Tup _t2318 = CallT(f_2303, V.Undef, Arr(((V)(((ToNum(Call(R_2304, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_2304, V.Undef)) - 0.2) * 2D))), ((V)(((ToNum(Call(R_2304, V.Undef)) - 0.5) * 2D))))).Listed();
p0_2316 = _t2318.Get(0);
n0_2317 = _t2318.Get(1);
}
Call(spot_28, V.Undef, D_2302, p0_2316, n0_2317, Add(r0_2306, ((V)((ToNum(Call(R_2304, V.Undef)) * (ToNum(r1_2307) - ToNum(r0_2306)))))), ((V)((ToNum(Add(r0_2306, ((V)((ToNum(Call(R_2304, V.Undef)) * (ToNum(r1_2307) - ToNum(r0_2306))))))) * 0.8))), ((V)((ToNum(Call(R_2304, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
}, 6, "", true);
leaf_84 = FnTup((V _arrowThis2331, int _argc2319, V c_2325, V d_2326, V sd_2327, V L_2328, V[] _rest2320) => {
MC[] _mc2355 = _mc;
V n_2332 = default;
V Q_2333 = default;
V A_2334 = default;
V B2_2335 = default;
V V_2336 = default;
V W_2329 = default;
V col_2330 = default;
W_2329 = (_argc2319 > 4 ? _rest2320[0] : V.Undef);
col_2330 = (_argc2319 > 5 ? _rest2320[1] : V.Undef);
n_2332 = Call(nz_57, V.Undef, Call(cr_56, V.Undef, d_2326, sd_2327));
Q_2333 = InvokeC(Call(rep_35, V.Undef, ((V)(14D)), FnTup((V _arrowThis2353, int _argc2346, V i_2352, V _a2349, V _a2350, V _a2351, V[] _rest2347) => {
double t_2354 = 0;
t_2354 = (ToNum(i_2352) / 13D);
return CallT(add_53, V.Undef, c_2325, Call(add_53, V.Undef, Call(mul_55, V.Undef, d_2326, ((V)((ToNum(L_2328) * t_2354)))), Call(mul_55, V.Undef, sd_2327, ((V)(((ToNum(W_2329) * FdLibm.Sin((t_2354 * PI_22))) * (0.9 + (0.1 * FdLibm.Sin((t_2354 * 9D))))))))));
return default;
}, 1, "", true)), "concat", ref _mc2355[171], Call(rep_35, V.Undef, ((V)(12D)), FnTup((V _arrowThis2344, int _argc2337, V i_2343, V _a2340, V _a2341, V _a2342, V[] _rest2338) => {
double t_2345 = 0;
t_2345 = (1D - (ToNum(Add(i_2343, ((V)(1D)))) / 13D));
return CallT(add_53, V.Undef, c_2325, Call(add_53, V.Undef, Call(mul_55, V.Undef, d_2326, ((V)((ToNum(L_2328) * t_2345)))), Call(mul_55, V.Undef, sd_2327, ((V)(((-ToNum(W_2329)) * FdLibm.Sin((t_2345 * PI_22))))))));
return default;
}, 1, "", true)));
A_2334 = Call(dec_27, V.Undef, col_2330);
B2_2335 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, col_2330, ((V)(0.8))));
V_2336 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, col_2330, ((V)("#ffffff")), ((V)(0.35))), Lit(ref _sh[133], _ln[133], ((V)(0.7))));
InvokeC(A_2334, "poly", ref _mc2355[172], Q_2333, n_2332);
InvokeC(B2_2335, "poly", ref _mc2355[175], InvokeC(InvokeC(Q_2333, "slice", ref _mc2355[173]), "reverse", ref _mc2355[174]), Call(mul_55, V.Undef, n_2332, ((V)((-1D)))));
InvokeC(V_2336, "line", ref _mc2355[176], Arr(c_2325, Call(add_53, V.Undef, c_2325, Call(mul_55, V.Undef, d_2326, ((V)((ToNum(L_2328) * 0.92)))))), n_2332, ((V)(Max(0.1, (ToNum(W_2329) * 0.12)))));
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis2363, int _argc2356, V i_2362, V _a2359, V _a2360, V _a2361, V[] _rest2357) => {
MC[] _mc2366 = _mc;
double t_2364 = 0;
V b_2365 = default;
t_2364 = (0.25 + (ToNum(i_2362) * 0.22));
b_2365 = Call(add_53, V.Undef, c_2325, Call(mul_55, V.Undef, d_2326, ((V)((ToNum(L_2328) * t_2364)))));
InvokeC(V_2336, "line", ref _mc2366[177], Arr(b_2365, Call(add_53, V.Undef, b_2365, Call(add_53, V.Undef, Call(mul_55, V.Undef, d_2326, ((V)((ToNum(L_2328) * 0.12)))), Call(mul_55, V.Undef, sd_2327, ((V)((ToNum(W_2329) * 0.6))))))), n_2332, ((V)(0.08)));
InvokeC(V_2336, "line", ref _mc2366[178], Arr(b_2365, Call(add_53, V.Undef, b_2365, Call(add_53, V.Undef, Call(mul_55, V.Undef, d_2326, ((V)((ToNum(L_2328) * 0.12)))), Call(mul_55, V.Undef, sd_2327, ((V)(((-ToNum(W_2329)) * 0.6))))))), n_2332, ((V)(0.08)));
return default;
}, 1, "", true));
return new Tup(A_2334, B2_2335, V_2336);
return default;
}, 6, "", true);
mkFruit_85 = Fn((V _arrowThis2381, int _argc2367, V o_2373, V on_2374, V R_2375, V kind_2376, V[] _rest2368) => {
MC[] _mc2391 = _mc;
V x_2377 = default;
V y0_2378 = default;
V z_2379 = default;
V r_2380 = default;
x_2377 = (_argc2367 > 4 ? _rest2368[0] : V.Undef);
y0_2378 = (_argc2367 > 5 ? _rest2368[1] : V.Undef);
z_2379 = (_argc2367 > 6 ? _rest2368[2] : V.Undef);
r_2380 = (_argc2367 > 7 ? _rest2368[3] : V.Undef);
if (SEqS(kind_2376, "apple")) {
double sy_2382 = 0;
V A_2383 = default;
V c_2384 = default;
V f_2385 = default;
V ST_2386 = default;
V LT_2387 = default;
V HL_2388 = default;
V DP_2389 = default;
V sT_2390 = default;
sy_2382 = 0.9;
A_2383 = Call(ball_12, V.Undef, x_2377, y0_2378, z_2379, r_2380, ((V)("#c42f2c")), Lit(ref _sh[134], _ln[134], ((V)(sy_2382)), ((V)(6D)), ((V)(16D)), ((V)("pl"))));
c_2384 = Arr(x_2377, Add(y0_2378, ((V)((ToNum(r_2380) * sy_2382)))), z_2379);
f_2385 = Call(eS_64, V.Undef, c_2384, r_2380, ((V)((ToNum(r_2380) * sy_2382))), r_2380);
ST_2386 = Call(dec_27, V.Undef, ((V)("#f0b040")), Lit(ref _sh[135], _ln[135], ((V)(0.35))));
LT_2387 = Call(dec_27, V.Undef, ((V)("#ffe8b0")), Lit(ref _sh[136], _ln[136], ((V)(0.7))));
HL_2388 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[137], _ln[137], ((V)(0.5))));
DP_2389 = Call(dec_27, V.Undef, ((V)("#6a1a14")), Lit(ref _sh[138], _ln[138], ((V)(0.6))));
PushC(o_2373, ref _mc2391[179], A_2383);
Call(rep_35, V.Undef, ((V)(12D)), Fn((V _arrowThis2399, int _argc2392, V i_2398, V _a2395, V _a2396, V _a2397, V[] _rest2393) => {
double a_2400 = 0;
a_2400 = ((((ToNum(i_2398) / 12D) * 2D) * PI_22) + (ToNum(Call(R_2375, V.Undef)) * 0.2));
Call(lineOn_65, V.Undef, ST_2386, Fn((V _arrowThis2408, int _argc2401, V t_2407, V _a2404, V _a2405, V _a2406, V[] _rest2402) => {
return Call(f_2385, V.Undef, Arr(((V)((FdLibm.Cos(a_2400) * FdLibm.Sin((0.25 + (ToNum(t_2407) * 2.4)))))), ((V)(FdLibm.Cos((0.25 + (ToNum(t_2407) * 2.4))))), ((V)((FdLibm.Sin(a_2400) * FdLibm.Sin((0.25 + (ToNum(t_2407) * 2.4))))))));
}, 1, "", true), ((V)(8D)), ((V)(0.35)), ((V)(1D)));
return default;
}, 1, "", true));
Call(fruitDecor_83, V.Undef, LT_2387, f_2385, R_2375, ((V)(14D)), ((V)(0.05)), ((V)(0.08)));
{
V p0_2409 = default;
V n0_2410 = default;
{ Tup _t2411 = CallT(f_2385, V.Undef, Arr(((V)((-0.5))), ((V)(0.65)), ((V)(0.45)))).Listed();
p0_2409 = _t2411.Get(0);
n0_2410 = _t2411.Get(1);
}
Call(spot_28, V.Undef, HL_2388, p0_2409, n0_2410, ((V)((ToNum(r_2380) * 0.32))), ((V)((ToNum(r_2380) * 0.2))), ((V)(0.6)), ((V)(10D)));
}
Call(spot_28, V.Undef, DP_2389, Arr(x_2377, ((V)((ToNum(Add(GetI(c_2384, 1), ((V)((ToNum(r_2380) * sy_2382))))) - 0.15))), z_2379), Y3_59, ((V)((ToNum(r_2380) * 0.22))), ((V)((ToNum(r_2380) * 0.22))), ((V)(0D)), ((V)(10D)));
sT_2390 = Arr(x_2377, ((V)((ToNum(Add(GetI(c_2384, 1), ((V)((ToNum(r_2380) * sy_2382))))) - 0.2))), z_2379);
Call(on_2374, V.Undef, A_2383, InvokeC(Arr(ST_2386, LT_2387, HL_2388, DP_2389, Call(rod_36, V.Undef, sT_2390, Call(add_53, V.Undef, sT_2390, Arr(((V)(0.4)), ((V)(1.8)), ((V)(0.2)))), ((V)(0.16)), ((V)("#5a3a1a")), Lit(ref _sh[139], _ln[139], ((V)(5D))))), "concat", ref _mc2391[180], Call(leaf_84, V.Undef, Call(add_53, V.Undef, sT_2390, Arr(((V)(0.35)), ((V)(1.3)), ((V)(0.15)))), Call(nz_57, V.Undef, Arr(((V)(0.8)), ((V)(0.35)), ((V)(0.3)))), Call(nz_57, V.Undef, Arr(((V)((-0.3))), ((V)(0D)), ((V)(0.9)))), ((V)(2.6)), ((V)(0.9)), ((V)("#4f8a2e")))));
return A_2383;
}
if (SEqS(kind_2376, "orange")) {
V A_2412 = default;
V c_2413 = default;
V f_2414 = default;
V P1_2415 = default;
V P2_2416 = default;
V HL_2417 = default;
V NV_2418 = default;
V tp_2419 = default;
A_2412 = Call(ball_12, V.Undef, x_2377, y0_2378, z_2379, r_2380, ((V)("#f08a1e")), Lit(ref _sh[140], _ln[140], ((V)(0.95)), ((V)(6D)), ((V)(16D)), ((V)("pl"))));
c_2413 = Arr(x_2377, Add(y0_2378, ((V)((ToNum(r_2380) * 0.95)))), z_2379);
f_2414 = Call(eS_64, V.Undef, c_2413, r_2380, ((V)((ToNum(r_2380) * 0.95))), r_2380);
P1_2415 = Call(dec_27, V.Undef, ((V)("#d07214")), Lit(ref _sh[141], _ln[141], ((V)(0.3))));
P2_2416 = Call(dec_27, V.Undef, ((V)("#ffc070")), Lit(ref _sh[142], _ln[142], ((V)(0.3))));
HL_2417 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[143], _ln[143], ((V)(0.45))));
NV_2418 = Call(dec_27, V.Undef, ((V)("#6a7a2a")));
PushC(o_2373, ref _mc2391[181], A_2412);
Call(fruitDecor_83, V.Undef, P1_2415, f_2414, R_2375, ((V)(34D)), ((V)(0.05)), ((V)(0.08)));
Call(fruitDecor_83, V.Undef, P2_2416, f_2414, R_2375, ((V)(12D)), ((V)(0.04)), ((V)(0.06)));
{
V p0_2420 = default;
V n0_2421 = default;
{ Tup _t2422 = CallT(f_2414, V.Undef, Arr(((V)((-0.5))), ((V)(0.6)), ((V)(0.5)))).Listed();
p0_2420 = _t2422.Get(0);
n0_2421 = _t2422.Get(1);
}
Call(spot_28, V.Undef, HL_2417, p0_2420, n0_2421, ((V)((ToNum(r_2380) * 0.3))), ((V)((ToNum(r_2380) * 0.18))), ((V)(0.6)), ((V)(10D)));
}
tp_2419 = Arr(x_2377, Add(Add(GetI(c_2413, 1), ((V)((ToNum(r_2380) * 0.95)))), ((V)(0.02))), z_2379);
InvokeC(NV_2418, "poly", ref _mc2391[182], Call(rep_35, V.Undef, ((V)(10D)), FnTup((V _arrowThis2430, int _argc2423, V i_2429, V _a2426, V _a2427, V _a2428, V[] _rest2424) => {
double a_2431 = 0;
double rr_2432 = 0;
a_2431 = (((ToNum(i_2429) / 10D) * 2D) * PI_22);
rr_2432 = (NumTruthy((ToNum(i_2429) % 2D)) ? 0.25 : 0.6);
return CallT(add_53, V.Undef, tp_2419, Arr(((V)((FdLibm.Cos(a_2431) * rr_2432))), ((V)(0D)), ((V)((FdLibm.Sin(a_2431) * rr_2432)))));
return default;
}, 1, "", true)), Y3_59);
Call(on_2374, V.Undef, A_2412, Arr(P1_2415, P2_2416, HL_2417, NV_2418));
return A_2412;
}
if (SEqS(kind_2376, "lemon")) {
V A_2433 = default;
V c_2434 = default;
V f_2435 = default;
V P1_2436 = default;
V HL_2437 = default;
A_2433 = Call(ball_12, V.Undef, x_2377, y0_2378, z_2379, r_2380, ((V)("#f4d43a")), Lit(ref _sh[144], _ln[144], ((V)(0.88)), ((V)(1.22)), ((V)(6D)), ((V)(16D)), ((V)("pl"))));
c_2434 = Arr(x_2377, Add(y0_2378, ((V)((ToNum(r_2380) * 0.88)))), z_2379);
f_2435 = Call(eS_64, V.Undef, c_2434, r_2380, ((V)((ToNum(r_2380) * 0.88))), ((V)((ToNum(r_2380) * 1.22))));
P1_2436 = Call(dec_27, V.Undef, ((V)("#d8b020")), Lit(ref _sh[145], _ln[145], ((V)(0.3))));
HL_2437 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[146], _ln[146], ((V)(0.5))));
PushC(o_2373, ref _mc2391[183], A_2433);
Call(fruitDecor_83, V.Undef, P1_2436, f_2435, R_2375, ((V)(26D)), ((V)(0.04)), ((V)(0.07)));
{
V p0_2438 = default;
V n0_2439 = default;
{ Tup _t2440 = CallT(f_2435, V.Undef, Arr(((V)((-0.5))), ((V)(0.65)), ((V)(0.4)))).Listed();
p0_2438 = _t2440.Get(0);
n0_2439 = _t2440.Get(1);
}
Call(spot_28, V.Undef, HL_2437, p0_2438, n0_2439, ((V)((ToNum(r_2380) * 0.3))), ((V)((ToNum(r_2380) * 0.2))), ((V)(0.3)), ((V)(10D)));
}
Call(on_2374, V.Undef, A_2433, Arr(P1_2436, HL_2437, Call(ball_12, V.Undef, x_2377, ((V)((ToNum(GetI(c_2434, 1)) - 0.6))), Add(z_2379, ((V)((ToNum(r_2380) * 1.18)))), ((V)(0.75)), ((V)("#e8c42a")), Lit(ref _sh[147], _ln[147], ((V)(1.3)), ((V)(3D)), ((V)(8D)), ((V)("pl")), ((V)(1D)))), Call(ball_12, V.Undef, x_2377, ((V)((ToNum(GetI(c_2434, 1)) - 0.6))), ((V)((ToNum(z_2379) - (ToNum(r_2380) * 1.18)))), ((V)(0.7)), ((V)("#e8c42a")), Lit(ref _sh[148], _ln[148], ((V)(1.3)), ((V)(3D)), ((V)(8D)), ((V)("pl")), ((V)(1D))))));
return A_2433;
}
if (SEqS(kind_2376, "pear")) {
V A_2441 = default;
V c_2442 = default;
V f_2443 = default;
V SPk_2444 = default;
V BLs_2445 = default;
V HL_2446 = default;
V T_2447 = default;
V tc_2448 = default;
V ft_2449 = default;
V sT_2450 = default;
A_2441 = Call(ball_12, V.Undef, x_2377, y0_2378, z_2379, r_2380, ((V)("#a8c84a")), Lit(ref _sh[149], _ln[149], ((V)(0.92)), ((V)(6D)), ((V)(16D)), ((V)("pl"))));
c_2442 = Arr(x_2377, Add(y0_2378, ((V)((ToNum(r_2380) * 0.92)))), z_2379);
f_2443 = Call(eS_64, V.Undef, c_2442, r_2380, ((V)((ToNum(r_2380) * 0.92))), r_2380);
SPk_2444 = Call(dec_27, V.Undef, ((V)("#7a5a2a")), Lit(ref _sh[150], _ln[150], ((V)(0.35))));
BLs_2445 = Call(dec_27, V.Undef, ((V)("#d8603a")), Lit(ref _sh[151], _ln[151], ((V)(0.3))));
HL_2446 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[152], _ln[152], ((V)(0.45))));
PushC(o_2373, ref _mc2391[184], A_2441);
T_2447 = Call(ball_12, V.Undef, ((V)((ToNum(x_2377) - 0.2))), Add(y0_2378, ((V)((ToNum(r_2380) * 1.35)))), Add(z_2379, ((V)(0.1))), ((V)((ToNum(r_2380) * 0.62))), ((V)("#b2cc52")), Lit(ref _sh[153], _ln[153], ((V)(5D)), ((V)(14D)), ((V)("pl"))));
tc_2448 = Arr(((V)((ToNum(x_2377) - 0.2))), Add(Add(y0_2378, ((V)((ToNum(r_2380) * 1.35)))), ((V)((ToNum(r_2380) * 0.62)))), Add(z_2379, ((V)(0.1))));
ft_2449 = Call(eS_64, V.Undef, tc_2448, ((V)((ToNum(r_2380) * 0.62))), ((V)((ToNum(r_2380) * 0.62))), ((V)((ToNum(r_2380) * 0.62))));
Call(fruitDecor_83, V.Undef, SPk_2444, f_2443, R_2375, ((V)(14D)), ((V)(0.04)), ((V)(0.07)));
Call(fruitDecor_83, V.Undef, SPk_2444, ft_2449, R_2375, ((V)(6D)), ((V)(0.04)), ((V)(0.06)));
{
V p0_2451 = default;
V n0_2452 = default;
V p1_2453 = default;
V n1_2454 = default;
{ Tup _t2455 = CallT(f_2443, V.Undef, Arr(((V)(0.6)), ((V)(0.3)), ((V)(0.7)))).Listed();
p0_2451 = _t2455.Get(0);
n0_2452 = _t2455.Get(1);
}
Call(spot_28, V.Undef, BLs_2445, p0_2451, n0_2452, ((V)((ToNum(r_2380) * 0.5))), ((V)((ToNum(r_2380) * 0.4))), ((V)(0.4)), ((V)(12D)));
{ Tup _t2456 = CallT(f_2443, V.Undef, Arr(((V)((-0.6))), ((V)(0.5)), ((V)(0.5)))).Listed();
p1_2453 = _t2456.Get(0);
n1_2454 = _t2456.Get(1);
}
Call(spot_28, V.Undef, HL_2446, p1_2453, n1_2454, ((V)((ToNum(r_2380) * 0.28))), ((V)((ToNum(r_2380) * 0.18))), ((V)(0.6)), ((V)(10D)));
}
sT_2450 = Arr(GetI(tc_2448, 0), Add(GetI(tc_2448, 1), ((V)((ToNum(r_2380) * 0.6)))), GetI(tc_2448, 2));
Call(on_2374, V.Undef, A_2441, Arr(SPk_2444, BLs_2445, HL_2446, T_2447));
Call(on_2374, V.Undef, T_2447, Arr(Call(rod_36, V.Undef, sT_2450, Call(add_53, V.Undef, sT_2450, Arr(((V)((-0.5))), ((V)(1.8)), ((V)(0D)))), ((V)(0.17)), ((V)("#5a3a1a")), Lit(ref _sh[154], _ln[154], ((V)(5D))))));
return A_2441;
}
return V.Null;
return default;
}, 8, "", true);
SetC(N_21, "live26", Fn((V _arrowThis2464, int _argc2457, V S_2463, V _a2460, V _a2461, V _a2462, V[] _rest2458) => {
MC[] _mc2467 = _mc;
IC[] _ic2750 = _ic;
V B_2465 = default;
V D_2466 = default;
B_2465 = InvokeC(N_21, "live24", ref _mc2467[185], S_2463);
D_2466 = Object_assign(NewObj(0).V, B_2465);
SetC(D_2466, "build", Fn((V _arrowThis2475, int _argc2468, V _a2470, V _a2471, V _a2472, V _a2473, V[] _rest2469) => {
MC[] _mc2506 = _mc;
IC[] _ic2509 = _ic;
V o_2476 = default;
V on_2477 = default;
V R_2478 = default;
double TY_2479 = 0;
double YT_2480 = 0;
double yb_2481 = 0;
V SW_2482 = default;
V HW_2483 = default;
V a_2474 = default;
a_2474 = RestArgs(0, _argc2468, _a2470, _a2471, _a2472, _a2473, _rest2469);
o_2476 = InvokeSpread(B_2465, "build", new ArrBuilder().Spread(a_2474).V);
on_2477 = Call(glue_33, V.Undef, o_2476);
R_2478 = Call(R0_34, V.Undef, ((V)("live26")));
TY_2479 = 26.4;
YT_2480 = (TY_2479 + 4D);
Call(drop_62, V.Undef, o_2476, Fn((V _arrowThis2491, int _argc2484, V S0_2490, V _a2487, V _a2488, V _a2489, V[] _rest2485) => {
MC[] _mc2493 = _mc;
IC[] _ic2492 = _ic;
return ((InvokeC(Arr(((V)("#5f9a4a")), ((V)("#7fb25a")), ((V)("#4f8a3e"))), "includes", ref _mc2493[186], GetC(S0_2490, "col", ref _ic2492[205])) is var _t2494 && !Truthy(_t2494) ? _t2494 : (!(Truthy(GetC(S0_2490, "par", ref _ic2492[206]))) ? V.True : V.False)) is var _t2495 && !Truthy(_t2495) ? _t2495 : (!(Truthy(GetC(S0_2490, "emit", ref _ic2492[207]))) ? V.True : V.False));
}, 1, "", true));
{
V BWl_2496 = default;
BWl_2496 = InvokeC(o_2476, "find", ref _mc2506[187], Fn((V _arrowThis2504, int _argc2497, V S0_2503, V _a2500, V _a2501, V _a2502, V[] _rest2498) => {
IC[] _ic2505 = _ic;
return ((SEqS(GetC(S0_2503, "col", ref _ic2505[208]), "#8a5a34") && !(Truthy(GetC(S0_2503, "par", ref _ic2505[209])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(BWl_2496)) {
V fam_2507 = default;
double g2_2508 = 0;
fam_2507 = New(GV("Set", ref _ic2509[210]), Arr(BWl_2496));
g2_2508 = 1D;
while (NumTruthy(g2_2508)) {
g2_2508 = 0D;
InvokeC(o_2476, "forEach", ref _mc2506[191], Fn((V _arrowThis2517, int _argc2510, V S0_2516, V _a2513, V _a2514, V _a2515, V[] _rest2511) => {
MC[] _mc2519 = _mc;
IC[] _ic2518 = _ic;
if (Truthy(((GetC(S0_2516, "par", ref _ic2518[211]) is var _t2520 && !Truthy(_t2520) ? _t2520 : InvokeC(fam_2507, "has", ref _mc2519[188], GetC(S0_2516, "par", ref _ic2518[212]))) is var _t2521 && !Truthy(_t2521) ? _t2521 : (!(Truthy(InvokeC(fam_2507, "has", ref _mc2519[189], S0_2516))) ? V.True : V.False)))) {
InvokeC(fam_2507, "add", ref _mc2519[190], S0_2516);
g2_2508 = 1D;
}
return default;
}, 1, "", true));
}
InvokeC(fam_2507, "forEach", ref _mc2506[192], Fn((V _arrowThis2529, int _argc2522, V S0_2528, V _a2525, V _a2526, V _a2527, V[] _rest2523) => {
return Call(mvPts_61, V.Undef, S0_2528, FnTup((V _arrowThis2537, int _argc2530, V p_2536, V _a2533, V _a2534, V _a2535, V[] _rest2531) => {
return new Tup(((V)((26D + ((ToNum(GetI(p_2536, 0)) - 26D) * 1.22)))), GetI(p_2536, 1), ((V)(((-4D) + (ToNum(Add(GetI(p_2536, 2), ((V)(4D)))) * 1.22)))));
}, 1, "", true));
}, 1, "", true));
}
}
yb_2481 = (TY_2479 + 8.4);
InvokeC(Arr(Arr(((V)("apple")), ((V)(22.6)), ((V)((-7.4)))), Arr(((V)("orange")), ((V)(29.4)), ((V)((-7.4)))), Arr(((V)("pear")), ((V)(22.6)), ((V)((-0.6)))), Arr(((V)("lemon")), ((V)(29.4)), ((V)((-0.6))))), "forEach", ref _mc2506[193], Fn((V _arrowThis2551, int _argc2538, V _a2540, V _a2541, V _a2542, V _a2543, V[] _rest2539) => {
V kd_2546 = default;
V x_2548 = default;
V z_2550 = default;
{ V _t2544 = ListOf(_a2540);
{ V _t2545 = GetIdx(_t2544, 0D);
kd_2546 = _t2545; }
{ V _t2547 = GetIdx(_t2544, 1D);
x_2548 = _t2547; }
{ V _t2549 = GetIdx(_t2544, 2D);
z_2550 = _t2549; }
}
return Call(mkFruit_85, V.Undef, o_2476, on_2477, R_2478, kd_2546, x_2548, ((V)(yb_2481)), z_2550, ((V)((SEqS(kd_2546, "lemon") ? 2.75 : 3.3))));
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(2D)), Fn((V _arrowThis2559, int _argc2552, V j_2558, V _a2555, V _a2556, V _a2557, V[] _rest2553) => {
MC[] _mc2587 = _mc;
double yc_2560 = 0;
double zc_2561 = 0;
double xc_2562 = 0;
double rB_2563 = 0;
V BN_2564 = default;
V cb_2565 = default;
Tup L_2566 = default;
Tup xe_2567 = default;
V RGl_2568 = default;
V RGh_2569 = default;
V SPk_2570 = default;
yc_2560 = ((TY_2479 + 15.4) + (ToNum(j_2558) * 0.15));
zc_2561 = ((-4.6) + (ToNum(j_2558) * 0.25));
xc_2562 = (26D + (ToNum(j_2558) * 0.8));
rB_2563 = (1.3 - (ToNum(j_2558) * 0.08));
BN_2564 = Call(ball_12, V.Undef, ((V)(xc_2562)), ((V)(yc_2560)), ((V)(zc_2561)), ((V)(rB_2563)), ((V)((Truthy(j_2558) ? "#f2cf3e" : "#f6d84e"))), Lit(ref _sh[155], _ln[155], ((V)(4.3)), ((V)(0.92)), ((V)(5D)), ((V)(14D)), ((V)("pl")), ((V)(1D))));
cb_2565 = Fn((V _arrowThis2578, int _argc2571, V x_2577, V _a2574, V _a2575, V _a2576, V[] _rest2572) => {
return ((V)(((ToNum(x_2577) - xc_2562) * (ToNum(x_2577) - xc_2562))));
}, 1, "", true);
Call(mvPts_61, V.Undef, BN_2564, FnTup((V _arrowThis2586, int _argc2579, V p_2585, V _a2582, V _a2583, V _a2584, V[] _rest2580) => {
return new Tup(GetI(p_2585, 0), Add(GetI(p_2585, 1), ((V)((ToNum(Call(cb_2565, V.Undef, GetI(p_2585, 0))) * 0.045)))), Add(GetI(p_2585, 2), ((V)((ToNum(Call(cb_2565, V.Undef, GetI(p_2585, 0))) * 0.02)))));
}, 1, "", true));
PushC(o_2476, ref _mc2587[194], BN_2564);
L_2566 = CallT(bbS_52, V.Undef, BN_2564);
xe_2567 = new Tup(Add(L_2566.Get(0), ((V)(0.5))), ((V)((ToNum(L_2566.Get(1)) - 0.5))));
RGl_2568 = Call(dec_27, V.Undef, ((V)("#c8a028")), Lit(ref _sh[156], _ln[156], ((V)(0.55))));
RGh_2569 = Call(dec_27, V.Undef, ((V)("#fff4b0")), Lit(ref _sh[157], _ln[157], ((V)(0.6))));
SPk_2570 = Call(dec_27, V.Undef, ((V)("#7a5a20")), Lit(ref _sh[158], _ln[158], ((V)(0.45))));
InvokeC(RGl_2568, "line", ref _mc2587[195], Call(rep_35, V.Undef, ((V)(13D)), FnTup((V _arrowThis2595, int _argc2588, V i_2594, V _a2591, V _a2592, V _a2593, V[] _rest2589) => {
V x_2596 = default;
x_2596 = Add(xe_2567.Get(0), ((V)((((ToNum(xe_2567.Get(1)) - ToNum(xe_2567.Get(0))) * ToNum(i_2594)) / 12D))));
return new Tup(x_2596, ((V)(((yc_2560 + (rB_2563 * 1.82)) + (ToNum(Call(cb_2565, V.Undef, x_2596)) * 0.045)))), ((V)(((zc_2561 + (ToNum(Call(cb_2565, V.Undef, x_2596)) * 0.02)) + 0.15))));
return default;
}, 1, "", true)), Call(nz_57, V.Undef, Arr(((V)(0D)), ((V)(1D)), ((V)(0.3)))), ((V)(0.18)));
InvokeC(RGh_2569, "line", ref _mc2587[196], Call(rep_35, V.Undef, ((V)(13D)), FnTup((V _arrowThis2604, int _argc2597, V i_2603, V _a2600, V _a2601, V _a2602, V[] _rest2598) => {
V x_2605 = default;
x_2605 = Add(Add(xe_2567.Get(0), ((V)(1D))), ((V)(((((ToNum(xe_2567.Get(1)) - ToNum(xe_2567.Get(0))) - 2D) * ToNum(i_2603)) / 12D))));
return new Tup(x_2605, ((V)(((yc_2560 + (rB_2563 * 1.6)) + (ToNum(Call(cb_2565, V.Undef, x_2605)) * 0.045)))), ((V)(((zc_2561 + (ToNum(Call(cb_2565, V.Undef, x_2605)) * 0.02)) + (rB_2563 * 0.6)))));
return default;
}, 1, "", true)), Call(nz_57, V.Undef, Arr(((V)(0D)), ((V)(0.6)), ((V)(1D)))), ((V)(0.3)));
Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis2613, int _argc2606, V i_2612, V _a2609, V _a2610, V _a2611, V[] _rest2607) => {
double x_2614 = 0;
x_2614 = ((xc_2562 - 3.5) + (ToNum(i_2612) * 1.8));
Call(spot_28, V.Undef, SPk_2570, Arr(((V)(x_2614)), ((V)(((yc_2560 + (rB_2563 * 1.4)) + (ToNum(Call(cb_2565, V.Undef, ((V)(x_2614)))) * 0.045)))), ((V)(((zc_2561 + (ToNum(Call(cb_2565, V.Undef, ((V)(x_2614)))) * 0.02)) + (rB_2563 * 0.75))))), Call(nz_57, V.Undef, Arr(((V)(0D)), ((V)(0.5)), ((V)(1D)))), ((V)(0.18)), ((V)(0.12)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(on_2477, V.Undef, BN_2564, Arr(RGl_2568, RGh_2569, SPk_2570, Call(ball_12, V.Undef, Add(L_2566.Get(0), ((V)(0.2))), ((V)((((yc_2560 + (rB_2563 * 0.7)) + (ToNum(Call(cb_2565, V.Undef, L_2566.Get(0))) * 0.045)) - 0.4))), ((V)((zc_2561 + (ToNum(Call(cb_2565, V.Undef, L_2566.Get(0))) * 0.02)))), ((V)(0.5)), ((V)("#4a3014")), Lit(ref _sh[159], _ln[159], ((V)(3D)), ((V)(6D)))), Call(ball_12, V.Undef, ((V)((ToNum(L_2566.Get(1)) - 0.3))), ((V)((((yc_2560 + (rB_2563 * 0.7)) + (ToNum(Call(cb_2565, V.Undef, L_2566.Get(1))) * 0.045)) - 0.2))), ((V)((zc_2561 + (ToNum(Call(cb_2565, V.Undef, L_2566.Get(1))) * 0.02)))), ((V)(0.45)), ((V)("#6a4a1a")), Lit(ref _sh[160], _ln[160], ((V)(1.6)), ((V)(3D)), ((V)(6D))))));
return default;
}, 1, "", true));
InvokeC(o_2476, "forEach", ref _mc2506[197], Fn((V _arrowThis2622, int _argc2615, V S0_2621, V _a2618, V _a2619, V _a2620, V[] _rest2616) => {
IC[] _ic2623 = _ic;
if (Truthy(((((SEqN(GetC(S0_2621, "cv", ref _ic2623[213]), 0D) ? V.True : V.False) is var _t2624 && !Truthy(_t2624) ? _t2624 : GetC(S0_2621, "noOut", ref _ic2623[214])) is var _t2625 && !Truthy(_t2625) ? _t2625 : ((SEqS(GetC(S0_2621, "col", ref _ic2623[215]), "#3a1f0e") || SEqS(GetC(S0_2621, "col", ref _ic2623[216]), "#a06a3c")) ? V.True : V.False)) is var _t2626 && !Truthy(_t2626) ? _t2626 : (GeN(GetC(S0_2621, "op", ref _ic2623[217]), 0.45) ? V.True : V.False)))) {
SetC(S0_2621, "op", ((V)(0.3)), ref _ic2623[218]);
}
return default;
}, 1, "", true));
SW_2482 = Call(at_31, V.Undef, o_2476, Arr(((V)(40D)), ((V)((TY_2479 + 1.5))), ((V)(0D))), ((V)("#d9b07c")));
HW_2483 = (SW_2482 is var _t2636 && !Truthy(_t2636) ? _t2636 : InvokeC(o_2476, "find", ref _mc2506[198], Fn((V _arrowThis2634, int _argc2627, V S0_2633, V _a2630, V _a2631, V _a2632, V[] _rest2628) => {
IC[] _ic2635 = _ic;
return ((SEqS(GetC(S0_2633, "col", ref _ic2635[219]), "#6e4226") && SEq(GetC(S0_2633, "par", ref _ic2635[220]), SW_2482)) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(HW_2483)) {
V PO_2637 = default;
V RF_2638 = default;
V WH_2639 = default;
V inside_2640 = default;
V ED_2641 = default;
V EL_2642 = default;
PO_2637 = Call(dec_27, V.Undef, ((V)("#3a1f0e")), Lit(ref _sh[161], _ln[161], ((V)(0.28))));
RF_2638 = Call(dec_27, V.Undef, ((V)("#c08a58")), Lit(ref _sh[162], _ln[162], ((V)(0.35))));
WH_2639 = Call(dec_27, V.Undef, ((V)("#1a0c04")), Lit(ref _sh[163], _ln[163], ((V)(0.85))));
inside_2640 = Fn((V _arrowThis2651, int _argc2643, V x_2649, V z_2650, V _a2647, V _a2648, V[] _rest2644) => {
return (((Pow((System.Math.Abs(ToNum(x_2649)) / 52D), 3D) + Pow((System.Math.Abs(ToNum(z_2650)) / 22D), 2D)) < 1D) ? V.True : V.False);
}, 2, "", true);
Call(rep_35, V.Undef, ((V)(160D)), Fn((V _arrowThis2658, int _argc2652, V _a2654, V _a2655, V _a2656, V _a2657, V[] _rest2653) => {
MC[] _mc2661 = _mc;
double x_2659 = 0;
double z_2660 = 0;
x_2659 = ((ToNum(Call(R_2478, V.Undef)) - 0.5) * 104D);
z_2660 = ((ToNum(Call(R_2478, V.Undef)) - 0.5) * 44D);
if (!(Truthy(Call(inside_2640, V.Undef, ((V)(x_2659)), ((V)(z_2660)))))) {
return default;
}
InvokeC(PO_2637, "line", ref _mc2661[199], Arr(Arr(((V)(x_2659)), ((V)(YT_2480)), ((V)(z_2660))), Arr(((V)(((x_2659 + 0.5) + (ToNum(Call(R_2478, V.Undef)) * 0.8)))), ((V)(YT_2480)), ((V)((z_2660 + ((ToNum(Call(R_2478, V.Undef)) - 0.5) * 0.1)))))), Y3_59, ((V)(0.07)));
return default;
}, 0, "", true));
Call(rep_35, V.Undef, ((V)(26D)), Fn((V _arrowThis2668, int _argc2662, V _a2664, V _a2665, V _a2666, V _a2667, V[] _rest2663) => {
double x_2669 = 0;
double z_2670 = 0;
x_2669 = ((ToNum(Call(R_2478, V.Undef)) - 0.5) * 96D);
z_2670 = ((ToNum(Call(R_2478, V.Undef)) - 0.5) * 40D);
if (!(Truthy(Call(inside_2640, V.Undef, ((V)(x_2669)), ((V)(z_2670)))))) {
return default;
}
Call(spot_28, V.Undef, RF_2638, Arr(((V)(x_2669)), ((V)(YT_2480)), ((V)(z_2670))), Y3_59, ((V)((0.9 + (ToNum(Call(R_2478, V.Undef)) * 1.2)))), ((V)(0.18)), ((V)(0.05)), ((V)(6D)));
return default;
}, 0, "", true));
InvokeC(Arr(Arr(((V)((-26D))), ((V)(12D))), Arr(((V)(38D)), ((V)((-14D)))), Arr(((V)(8D)), ((V)(16D)))), "forEach", ref _mc2506[200], Fn((V _arrowThis2682, int _argc2671, V _a2673, V _a2674, V _a2675, V _a2676, V[] _rest2672) => {
V x_2679 = default;
V z_2681 = default;
{ V _t2677 = ListOf(_a2673);
{ V _t2678 = GetIdx(_t2677, 0D);
x_2679 = _t2678; }
{ V _t2680 = GetIdx(_t2677, 1D);
z_2681 = _t2680; }
}
return Call(spot_28, V.Undef, WH_2639, Arr(x_2679, ((V)(YT_2480)), z_2681), Y3_59, ((V)(0.32)), ((V)(0.28)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_2477, V.Undef, HW_2483, Arr(RF_2638, PO_2637, WH_2639));
ED_2641 = Call(dec_27, V.Undef, ((V)("#3a1f0e")), Lit(ref _sh[164], _ln[164], ((V)(0.45))));
EL_2642 = Call(dec_27, V.Undef, ((V)("#a87448")), Lit(ref _sh[165], _ln[165], ((V)(0.4))));
InvokeC(GetC(HW_2483, "faces", ref _ic2509[222]), "forEach", ref _mc2506[201], Fn((V _arrowThis2690, int _argc2683, V F_2689, V _a2686, V _a2687, V _a2688, V[] _rest2684) => {
IC[] _ic2691 = _ic;
if ((System.Math.Abs(ToNum(GetI(GetC(F_2689, "n", ref _ic2691[221]), 1))) < 0.3)) {
Call(hatch_46, V.Undef, Arr(ED_2641, EL_2642), F_2689, ((V)(0D)), ((V)(0.42)), ((V)(0.1)), Lit(ref _sh[166], _ln[166], ((V)(0.98))));
}
return default;
}, 1, "", true));
Call(on_2477, V.Undef, HW_2483, Arr(ED_2641, EL_2642));
}
if (Truthy(SW_2482)) {
V SD_2692 = default;
V SL_2693 = default;
SD_2692 = Call(dec_27, V.Undef, ((V)("#a87a48")), Lit(ref _sh[167], _ln[167], ((V)(0.5))));
SL_2693 = Call(dec_27, V.Undef, ((V)("#f4dcb0")), Lit(ref _sh[168], _ln[168], ((V)(0.45))));
InvokeC(GetC(SW_2482, "faces", ref _ic2509[224]), "forEach", ref _mc2506[202], Fn((V _arrowThis2701, int _argc2694, V F_2700, V _a2697, V _a2698, V _a2699, V[] _rest2695) => {
IC[] _ic2702 = _ic;
if ((System.Math.Abs(ToNum(GetI(GetC(F_2700, "n", ref _ic2702[223]), 1))) < 0.3)) {
Call(hatch_46, V.Undef, SD_2692, F_2700, ((V)(0D)), ((V)(0.7)), ((V)(0.12)), Lit(ref _sh[169], _ln[169], ((V)(0.98))));
Call(hatch_46, V.Undef, SL_2693, F_2700, ((V)(((PI_22 / 2D) + 0.2))), ((V)(2.6)), ((V)(0.1)), Lit(ref _sh[170], _ln[170], ((V)(0.95)), ((V)(1.1))));
}
return default;
}, 1, "", true));
Call(on_2477, V.Undef, SW_2482, Arr(SD_2692, SL_2693));
}
InvokeC(InvokeC(o_2476, "filter", ref _mc2506[205], Fn((V _arrowThis2747, int _argc2740, V S0_2746, V _a2743, V _a2744, V _a2745, V[] _rest2741) => {
IC[] _ic2748 = _ic;
return (((SEqS(GetC(S0_2746, "col", ref _ic2748[226]), "#232428") && !(Truthy(GetC(S0_2746, "par", ref _ic2748[227])))) ? V.True : V.False) is var _t2749 && !Truthy(_t2749) ? _t2749 : GetC(S0_2746, "pts", ref _ic2748[228]));
}, 1, "", true)), "forEach", ref _mc2506[206], Fn((V _arrowThis2710, int _argc2703, V S0_2709, V _a2706, V _a2707, V _a2708, V[] _rest2704) => {
MC[] _mc2723 = _mc;
V BRu_2711 = default;
V WLd_2712 = default;
Tup L_2713 = default;
BRu_2711 = Call(dec_27, V.Undef, ((V)("#6a6d74")), Lit(ref _sh[171], _ln[171], ((V)(0.45))));
WLd_2712 = Call(dec_27, V.Undef, ((V)("#4a4c52")), Lit(ref _sh[172], _ln[172], ((V)(0.85))));
L_2713 = CallT(bbS_52, V.Undef, S0_2709);
InvokeC(Call(sides_51, V.Undef, S0_2709, ((V)(1D))), "forEach", ref _mc2723[203], Fn((V _arrowThis2721, int _argc2714, V F_2720, V _a2717, V _a2718, V _a2719, V[] _rest2715) => {
IC[] _ic2722 = _ic;
if ((System.Math.Abs(ToNum(GetI(GetC(F_2720, "n", ref _ic2722[225]), 1))) < 0.4)) {
Call(hatch_46, V.Undef, BRu_2711, F_2720, ((V)((((ToNum(L_2713.Get(3)) - ToNum(L_2713.Get(2))) > 10D) ? (PI_22 / 2D) : 0D))), ((V)(0.7)), ((V)(0.08)), Lit(ref _sh[173], _ln[173], ((V)(0.96))));
}
return default;
}, 1, "", true));
if ((((ToNum(L_2713.Get(3)) - ToNum(L_2713.Get(2))) < 3D) && ((ToNum(L_2713.Get(5)) - ToNum(L_2713.Get(4))) > 30D))) {
InvokeC(Arr(Add(L_2713.Get(4), ((V)(1.6))), ((V)((ToNum(L_2713.Get(5)) - 1.6)))), "forEach", ref _mc2723[204], Fn((V _arrowThis2731, int _argc2724, V z_2730, V _a2727, V _a2728, V _a2729, V[] _rest2725) => {
return Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis2739, int _argc2732, V i_2738, V _a2735, V _a2736, V _a2737, V[] _rest2733) => {
return Call(spot_28, V.Undef, WLd_2712, Arr(((V)(((ToNum(Add(L_2713.Get(0), L_2713.Get(1))) / 2D) + 1.55))), Add(Add(L_2713.Get(2), ((V)(0.6))), ((V)((ToNum(i_2738) * 0.45)))), z_2730), X3_58, ((V)(0.4)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
}, 1, "", true));
}
Call(on_2477, V.Undef, S0_2709, Arr(BRu_2711, WLd_2712));
return default;
}, 1, "", true));
return o_2476;
return default;
}, 1, "", true), ref _ic2750[229]);
return D_2466;
return default;
}, 1, "", true), ref _ic90[230]);
{
V lc0_2751 = default;
lc0_2751 = GetC(N_21, "luxCoffee", ref _ic90[231]);
SetC(N_21, "luxCoffee", Fn((V _arrowThis2759, int _argc2752, V S_2758, V _a2755, V _a2756, V _a2757, V[] _rest2753) => {
IC[] _ic3023 = _ic;
V B_2760 = default;
V D_2761 = default;
B_2760 = Call(lc0_2751, V.Undef, S_2758);
D_2761 = Object_assign(NewObj(0).V, B_2760);
SetC(D_2761, "build", Fn((V _arrowThis2769, int _argc2762, V P_2768, V _a2765, V _a2766, V _a2767, V[] _rest2763) => {
MC[] _mc2776 = _mc;
V o_2770 = default;
V on_2771 = default;
V R_2772 = default;
V WAT_2773 = default;
V liq_2774 = default;
V VA_2775 = default;
o_2770 = InvokeC(B_2760, "build", ref _mc2776[207], P_2768);
on_2771 = Call(glue_33, V.Undef, o_2770);
R_2772 = Call(R0_34, V.Undef, ((V)("lux26")));
WAT_2773 = ((V)("#cfeaf6"));
InvokeC(o_2770, "forEach", ref _mc2776[208], Fn((V _arrowThis2784, int _argc2777, V S0_2783, V _a2780, V _a2781, V _a2782, V[] _rest2778) => {
IC[] _ic2788 = _ic;
Tup L_2785 = default;
double cx_2786 = 0;
double cz_2787 = 0;
if ((!SEq(GetC(S0_2783, "col", ref _ic2788[232]), GOLD_23) || !(Truthy(GetC(S0_2783, "pts", ref _ic2788[233]))))) {
return default;
}
L_2785 = CallT(bbS_52, V.Undef, S0_2783);
cx_2786 = (ToNum(Add(L_2785.Get(0), L_2785.Get(1))) / 2D);
cz_2787 = (ToNum(Add(L_2785.Get(4), L_2785.Get(5))) / 2D);
if ((((System.Math.Abs((ToNum(L_2785.Get(2)) - 3D)) < 0.3) && (System.Math.Abs((System.Math.Abs(cx_2786) - 46D)) < 1D)) && (System.Math.Abs((System.Math.Abs(cz_2787) - 22D)) < 1D))) {
Call(mvPts_61, V.Undef, S0_2783, FnTup((V _arrowThis2796, int _argc2789, V p_2795, V _a2792, V _a2793, V _a2794, V[] _rest2790) => {
return new Tup(((V)((ToNum(GetI(p_2795, 0)) - (Sign(cx_2786) * 6D)))), GetI(p_2795, 1), ((V)((ToNum(GetI(p_2795, 2)) - (Sign(cz_2787) * 4.4)))));
}, 1, "", true));
} else {
if (((LtN(L_2785.Get(2), 0.3) && (System.Math.Abs((System.Math.Abs(cx_2786) - 48.8)) < 1D)) && (System.Math.Abs((System.Math.Abs(cz_2787) - 24.2)) < 1D))) {
Call(mvPts_61, V.Undef, S0_2783, FnTup((V _arrowThis2804, int _argc2797, V p_2803, V _a2800, V _a2801, V _a2802, V[] _rest2798) => {
return new Tup(((V)((ToNum(GetI(p_2803, 0)) - (Sign(cx_2786) * 6.6)))), GetI(p_2803, 1), ((V)((ToNum(GetI(p_2803, 2)) - (Sign(cz_2787) * 5D)))));
}, 1, "", true));
}
}
return default;
}, 1, "", true));
liq_2774 = InvokeC(o_2770, "filter", ref _mc2776[209], Fn((V _arrowThis2812, int _argc2805, V S0_2811, V _a2808, V _a2809, V _a2810, V[] _rest2806) => {
IC[] _ic2813 = _ic;
return (SEqS(GetC(S0_2811, "col", ref _ic2813[234]), "#b8692a") ? V.True : V.False);
}, 1, "", true));
InvokeC(liq_2774, "forEach", ref _mc2776[210], Fn((V _arrowThis2821, int _argc2814, V S0_2820, V _a2817, V _a2818, V _a2819, V[] _rest2815) => {
IC[] _ic2822 = _ic;
SetC(S0_2820, "col", WAT_2773, ref _ic2822[235]);
SetC(S0_2820, "op", ((V)(0.55)), ref _ic2822[236]);
SetC(S0_2820, "shine", ((V)(1D)), ref _ic2822[237]);
return default;
}, 1, "", true));
Call(drop_62, V.Undef, o_2770, Fn((V _arrowThis2830, int _argc2823, V S0_2829, V _a2826, V _a2827, V _a2828, V[] _rest2824) => {
MC[] _mc2832 = _mc;
IC[] _ic2831 = _ic;
return InvokeC(Arr(((V)("#c8243a")), ((V)("#f6a8c4")), ((V)("#fff2f6")), ((V)("#e94a6a")), ((V)("#4f8a3a"))), "includes", ref _mc2832[211], GetC(S0_2829, "col", ref _ic2831[238]));
}, 1, "", true));
InvokeC(liq_2774, "forEach", ref _mc2776[213], Fn((V _arrowThis2840, int _argc2833, V S0_2839, V _a2836, V _a2837, V _a2838, V[] _rest2834) => {
MC[] _mc2849 = _mc;
Tup L_2841 = default;
double cx_2842 = 0;
double cz_2843 = 0;
double r_2844 = 0;
V top_2845 = default;
V SU_2846 = default;
V RI_2847 = default;
V ex_2848 = default;
L_2841 = CallT(bbS_52, V.Undef, S0_2839);
cx_2842 = (ToNum(Add(L_2841.Get(0), L_2841.Get(1))) / 2D);
cz_2843 = (ToNum(Add(L_2841.Get(4), L_2841.Get(5))) / 2D);
r_2844 = ((ToNum(L_2841.Get(1)) - ToNum(L_2841.Get(0))) / 2D);
top_2845 = L_2841.Get(3);
SU_2846 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[174], _ln[174], ((V)(0.5))));
RI_2847 = Call(dec_27, V.Undef, ((V)("#9fd0e6")), Lit(ref _sh[175], _ln[175], ((V)(0.6))));
Call(spot_28, V.Undef, SU_2846, Arr(((V)((cx_2842 - (r_2844 * 0.3)))), Add(top_2845, ((V)(0.02))), ((V)((cz_2843 - (r_2844 * 0.2))))), Y3_59, ((V)((r_2844 * 0.4))), ((V)((r_2844 * 0.18))), ((V)(0.4)), ((V)(10D)));
Call(ringY_32, V.Undef, RI_2847, ((V)(cx_2842)), ((V)(cz_2843)), ((V)((r_2844 * 0.92))), Add(top_2845, ((V)(0.02))), ((V)(0.18)), ((V)(24D)));
ex_2848 = Arr(SU_2846, RI_2847);
if ((r_2844 < 3D)) {
InvokeC(ex_2848, "push", ref _mc2849[212], Call(box_13, V.Undef, ((V)((cx_2842 - 0.6))), ((V)((ToNum(top_2845) - 1.1))), ((V)((cz_2843 + 0.4))), ((V)(1.5)), ((V)(1.5)), ((V)(1.5)), ((V)("#eef9ff")), Lit(ref _sh[176], _ln[176], ((V)(0.3)), ((V)(0.5)), ((V)(0.6)), ((V)("cer")), ((V)(1D)))), Call(box_13, V.Undef, ((V)((cx_2842 + 0.7))), ((V)((ToNum(top_2845) - 0.9))), ((V)((cz_2843 - 0.4))), ((V)(1.3)), ((V)(1.3)), ((V)(1.3)), ((V)("#eef9ff")), Lit(ref _sh[177], _ln[177], ((V)(0.3)), ((V)((-0.3))), ((V)(0.6)), ((V)("cer")), ((V)(1D)))), Call(cyl_14, V.Undef, ((V)((cx_2842 + 0.2))), Add(top_2845, ((V)(0.05))), ((V)((cz_2843 + 0.9))), ((V)(1.1)), ((V)(0.25)), ((V)("#f4d43a")), Lit(ref _sh[178], _ln[178], ((V)(12D)), ((V)(1D)))));
}
Call(on_2771, V.Undef, S0_2839, ex_2848);
return default;
}, 1, "", true));
VA_2775 = InvokeC(o_2770, "find", ref _mc2776[214], Fn((V _arrowThis2857, int _argc2850, V S0_2856, V _a2853, V _a2854, V _a2855, V[] _rest2851) => {
IC[] _ic2858 = _ic;
return ((SEqS(GetC(S0_2856, "col", ref _ic2858[239]), "#f4efe6") ? V.True : V.False) is var _t2863 && Truthy(_t2863) ? _t2863 : (((((SEqS(GetC(S0_2856, "mat", ref _ic2858[240]), "cer") ? V.True : V.False) is var _t2859 && !Truthy(_t2859) ? _t2859 : GetC(S0_2856, "pts", ref _ic2858[241])) is var _t2860 && !Truthy(_t2860) ? _t2860 : ((System.Math.Abs((ToNum(CallT(cen_63, V.Undef, S0_2856).Get(0)) - 22D)) < 1D) ? V.True : V.False)) is var _t2861 && !Truthy(_t2861) ? _t2861 : ((System.Math.Abs((ToNum(CallT(bbS_52, V.Undef, S0_2856).Get(2)) - 40.8)) < 0.3) ? V.True : V.False)) is var _t2862 && !Truthy(_t2862) ? _t2862 : (((ToNum(CallT(bbS_52, V.Undef, S0_2856).Get(3)) - ToNum(CallT(bbS_52, V.Undef, S0_2856).Get(2))) > 10D) ? V.True : V.False)));
}, 1, "", true));
if (Truthy(VA_2775)) {
double vx_2864 = 0;
double vz_2865 = 0;
double vy_2866 = 0;
V kids_2867 = default;
V RO_2868 = default;
V RC_2869 = default;
vx_2864 = 22D;
vz_2865 = (-4D);
vy_2866 = 54D;
kids_2867 = Arr();
Call(rep_35, V.Undef, ((V)(9D)), Fn((V _arrowThis2877, int _argc2870, V i_2876, V _a2873, V _a2874, V _a2875, V[] _rest2871) => {
double a_2878 = 0;
V d_2879 = default;
V sd_2880 = default;
V c_2881 = default;
a_2878 = ((((ToNum(i_2876) / 9D) * 2D) * PI_22) + 0.2);
d_2879 = Call(nz_57, V.Undef, Arr(((V)(FdLibm.Cos(a_2878))), ((V)((-0.35))), ((V)(FdLibm.Sin(a_2878)))));
sd_2880 = Call(nz_57, V.Undef, Call(cr_56, V.Undef, Y3_59, d_2879));
c_2881 = Arr(((V)((vx_2864 + (FdLibm.Cos(a_2878) * 2.6)))), ((V)((vy_2866 + 0.8))), ((V)((vz_2865 + (FdLibm.Sin(a_2878) * 2.6)))));
InvokeSpread(kids_2867, "push", new ArrBuilder().Spread(Call(leaf_84, V.Undef, c_2881, d_2879, sd_2880, ((V)(5.2)), ((V)(1.7)), ((V)((NumTruthy((ToNum(i_2876) % 2D)) ? "#3f7a32" : "#4f8a3a"))))).V);
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(7D)), Fn((V _arrowThis2889, int _argc2882, V i_2888, V _a2885, V _a2886, V _a2887, V[] _rest2883) => {
MC[] _mc2893 = _mc;
double a_2890 = 0;
V b_2891 = default;
V t_2892 = default;
a_2890 = ((((ToNum(i_2888) / 7D) * 2D) * PI_22) + 0.6);
b_2891 = Arr(((V)((vx_2864 + (FdLibm.Cos(a_2890) * 1.4)))), ((V)((vy_2866 + 0.5))), ((V)((vz_2865 + (FdLibm.Sin(a_2890) * 1.4)))));
t_2892 = Arr(((V)((vx_2864 + (FdLibm.Cos(a_2890) * 6.4)))), ((V)(((vy_2866 + 4.6) + (ToNum(i_2888) % 3D)))), ((V)((vz_2865 + (FdLibm.Sin(a_2890) * 5.4)))));
PushC(kids_2867, ref _mc2893[215], Call(rod_36, V.Undef, b_2891, t_2892, ((V)(0.1)), ((V)("#6a8a4a")), Lit(ref _sh[179], _ln[179], ((V)(4D)))));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis2901, int _argc2894, V j_2900, V _a2897, V _a2898, V _a2899, V[] _rest2895) => {
MC[] _mc2902 = _mc;
return PushC(kids_2867, ref _mc2902[216], Call(ball_12, V.Undef, Add(GetI(t_2892, 0), ((V)(((ToNum(Call(R_2772, V.Undef)) - 0.5) * 1.6)))), Add(GetI(t_2892, 1), ((V)(((ToNum(Call(R_2772, V.Undef)) - 0.3) * 1.2)))), Add(GetI(t_2892, 2), ((V)(((ToNum(Call(R_2772, V.Undef)) - 0.5) * 1.6)))), ((V)(0.42)), ((V)("#fbfaf4")), Lit(ref _sh[180], _ln[180], ((V)(3D)), ((V)(6D)), ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
return default;
}, 1, "", true));
RO_2868 = InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(2.5)), ((V)("#b8182e"))), Arr(((V)((-3.4))), ((V)((-0.6))), ((V)((-2D))), ((V)(2.1)), ((V)("#e05070"))), Arr(((V)(3.2)), ((V)((-0.8))), ((V)((-1.6))), ((V)(2.1)), ((V)("#f2a8bc"))), Arr(((V)((-2.6))), ((V)((-1D))), ((V)(2.6)), ((V)(2D)), ((V)("#f6c8d4"))), Arr(((V)(2.8)), ((V)((-0.9))), ((V)(2.4)), ((V)(2.2)), ((V)("#c8243a"))), Arr(((V)(0.4)), ((V)(2.2)), ((V)((-3D))), ((V)(1.6)), ((V)("#e94a6a")))), "sort", ref _mc2776[217], Fn((V _arrowThis2911, int _argc2903, V a_2909, V b_2910, V _a2907, V _a2908, V[] _rest2904) => {
return ((V)((ToNum(GetI(a_2909, 2)) - ToNum(GetI(b_2910, 2)))));
}, 2, "", true));
InvokeC(RO_2868, "forEach", ref _mc2776[224], Fn((V _arrowThis2929, int _argc2912, V _a2914, V _a2915, V _a2916, V _a2917, V[] _rest2913) => {
MC[] _mc2955 = _mc;
Tup c_2930 = default;
V CTR_2931 = default;
V PE_2932 = default;
V SPd_2933 = default;
V EDl_2934 = default;
V dx_2920 = default;
V dy_2922 = default;
V dz_2924 = default;
V r_2926 = default;
V col_2928 = default;
{ V _t2918 = ListOf(_a2914);
{ V _t2919 = GetIdx(_t2918, 0D);
dx_2920 = _t2919; }
{ V _t2921 = GetIdx(_t2918, 1D);
dy_2922 = _t2921; }
{ V _t2923 = GetIdx(_t2918, 2D);
dz_2924 = _t2923; }
{ V _t2925 = GetIdx(_t2918, 3D);
r_2926 = _t2925; }
{ V _t2927 = GetIdx(_t2918, 4D);
col_2928 = _t2927; }
}
c_2930 = new Tup(Add(((V)(vx_2864)), dx_2920), Add(((V)((vy_2866 + 2.6))), dy_2922), Add(((V)(vz_2865)), dz_2924));
CTR_2931 = Call(ball_12, V.Undef, c_2930.Get(0), ((V)((ToNum(c_2930.Get(1)) - (ToNum(r_2926) * 0.45)))), c_2930.Get(2), ((V)((ToNum(r_2926) * 0.55))), Call(shade_18, V.Undef, col_2928, ((V)(0.85))), Lit(ref _sh[181], _ln[181], ((V)(0.85)), ((V)(4D)), ((V)(10D)), ((V)(0D))));
PE_2932 = Arr();
Call(rep_35, V.Undef, ((V)(7D)), Fn((V _arrowThis2942, int _argc2935, V i_2941, V _a2938, V _a2939, V _a2940, V[] _rest2936) => {
MC[] _mc2945 = _mc;
V a_2943 = default;
Tup q_2944 = default;
a_2943 = Add(((V)((((ToNum(i_2941) / 7D) * 2D) * PI_22))), dx_2920);
q_2944 = new Tup(Add(c_2930.Get(0), ((V)(((FdLibm.Cos(ToNum(a_2943)) * ToNum(r_2926)) * 0.62)))), ((V)((ToNum(c_2930.Get(1)) - (ToNum(r_2926) * 0.55)))), Add(c_2930.Get(2), ((V)(((FdLibm.Sin(ToNum(a_2943)) * ToNum(r_2926)) * 0.62)))));
PushC(PE_2932, ref _mc2945[218], Call(ball_12, V.Undef, q_2944.Get(0), q_2944.Get(1), q_2944.Get(2), ((V)((ToNum(r_2926) * 0.5))), (NumTruthy((ToNum(i_2941) % 2D)) ? col_2928 : Call(mix_19, V.Undef, col_2928, ((V)("#ffffff")), ((V)(0.12)))), Lit(ref _sh[182], _ln[182], ((V)(0.7)), ((V)(4D)), ((V)(9D)), ((V)(0D)))));
return default;
}, 1, "", true));
InvokeC(PE_2932, "sort", ref _mc2955[219], Fn((V _arrowThis2954, int _argc2946, V p1_2952, V p2_2953, V _a2950, V _a2951, V[] _rest2947) => {
return ((V)((ToNum(CallT(cen_63, V.Undef, p1_2952).Get(2)) - ToNum(CallT(cen_63, V.Undef, p2_2953).Get(2)))));
}, 2, "", true));
SPd_2933 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, col_2928, ((V)(0.55))), Lit(ref _sh[183], _ln[183], ((V)(0.75))));
EDl_2934 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, col_2928, ((V)("#ffffff")), ((V)(0.4))), Lit(ref _sh[184], _ln[184], ((V)(0.6))));
InvokeC(SPd_2933, "line", ref _mc2955[220], Call(rep_35, V.Undef, ((V)(18D)), FnTup((V _arrowThis2963, int _argc2956, V i_2962, V _a2959, V _a2960, V _a2961, V[] _rest2957) => {
double t_2964 = 0;
double a_2965 = 0;
double rr_2966 = 0;
t_2964 = (ToNum(i_2962) / 17D);
a_2965 = ((t_2964 * 4D) * PI_22);
rr_2966 = (0.15 + ((t_2964 * ToNum(r_2926)) * 0.45));
return new Tup(Add(c_2930.Get(0), ((V)((FdLibm.Cos(a_2965) * rr_2966)))), Add(Add(c_2930.Get(1), ((V)(0.03))), ((V)(((1D - t_2964) * 0.2)))), Add(c_2930.Get(2), ((V)((FdLibm.Sin(a_2965) * rr_2966)))));
return default;
}, 1, "", true)), Y3_59, ((V)(0.16)));
InvokeC(EDl_2934, "line", ref _mc2955[221], Call(rep_35, V.Undef, ((V)(18D)), FnTup((V _arrowThis2974, int _argc2967, V i_2973, V _a2970, V _a2971, V _a2972, V[] _rest2968) => {
double t_2975 = 0;
double a_2976 = 0;
double rr_2977 = 0;
t_2975 = (ToNum(i_2973) / 17D);
a_2976 = (((t_2975 * 4D) * PI_22) + 0.4);
rr_2977 = (0.25 + ((t_2975 * ToNum(r_2926)) * 0.45));
return new Tup(Add(c_2930.Get(0), ((V)((FdLibm.Cos(a_2976) * rr_2977)))), Add(Add(c_2930.Get(1), ((V)(0.05))), ((V)(((1D - t_2975) * 0.2)))), Add(c_2930.Get(2), ((V)((FdLibm.Sin(a_2976) * rr_2977)))));
return default;
}, 1, "", true)), Y3_59, ((V)(0.08)));
InvokeSpread(kids_2867, "push", new ArrBuilder().Spread(InvokeC(PE_2932, "filter", ref _mc2955[222], Fn((V _arrowThis2985, int _argc2978, V p1_2984, V _a2981, V _a2982, V _a2983, V[] _rest2979) => {
return (Lt(CallT(cen_63, V.Undef, p1_2984).Get(2), c_2930.Get(2)) ? V.True : V.False);
}, 1, "", true))).Add(CTR_2931).Spread(InvokeC(PE_2932, "filter", ref _mc2955[223], Fn((V _arrowThis2993, int _argc2986, V p1_2992, V _a2989, V _a2990, V _a2991, V[] _rest2987) => {
return (Ge(CallT(cen_63, V.Undef, p1_2992).Get(2), c_2930.Get(2)) ? V.True : V.False);
}, 1, "", true))).V);
Call(on_2771, V.Undef, CTR_2931, Arr(SPd_2933, EDl_2934));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(4.6)), ((V)(3.6)), ((V)((-0.6)))), Arr(((V)((-4.4))), ((V)(4D)), ((V)(0.8)))), "forEach", ref _mc2776[226], Fn((V _arrowThis3007, int _argc2994, V _a2996, V _a2997, V _a2998, V _a2999, V[] _rest2995) => {
MC[] _mc3009 = _mc;
V c_3008 = default;
V dx_3002 = default;
V dy_3004 = default;
V dz_3006 = default;
{ V _t3000 = ListOf(_a2996);
{ V _t3001 = GetIdx(_t3000, 0D);
dx_3002 = _t3001; }
{ V _t3003 = GetIdx(_t3000, 1D);
dy_3004 = _t3003; }
{ V _t3005 = GetIdx(_t3000, 2D);
dz_3006 = _t3005; }
}
c_3008 = Arr(Add(((V)(vx_2864)), dx_3002), Add(((V)(vy_2866)), dy_3004), Add(((V)(vz_2865)), dz_3006));
InvokeC(kids_2867, "push", ref _mc3009[225], Call(rod_36, V.Undef, Arr(((V)((vx_2864 + (ToNum(dx_3002) * 0.4)))), ((V)((vy_2866 + 0.6))), ((V)((vz_2865 + (ToNum(dz_3006) * 0.4))))), c_3008, ((V)(0.12)), ((V)("#4f7a32")), Lit(ref _sh[185], _ln[185], ((V)(4D)))), Call(ball_12, V.Undef, GetI(c_3008, 0), GetI(c_3008, 1), GetI(c_3008, 2), ((V)(0.8)), ((V)("#c8243a")), Lit(ref _sh[186], _ln[186], ((V)(1.4)), ((V)(4D)), ((V)(8D)), ((V)(0D)))), Call(ball_12, V.Undef, GetI(c_3008, 0), ((V)((ToNum(GetI(c_3008, 1)) - 0.3))), GetI(c_3008, 2), ((V)(0.75)), ((V)("#3f7a32")), Lit(ref _sh[187], _ln[187], ((V)(0.6)), ((V)(3D)), ((V)(8D)), ((V)(0D)))));
return default;
}, 1, "", true));
RC_2869 = InvokeC(o_2770, "find", ref _mc2776[227], Fn((V _arrowThis3017, int _argc3010, V S0_3016, V _a3013, V _a3014, V _a3015, V[] _rest3011) => {
IC[] _ic3018 = _ic;
return ((((SEq(GetC(S0_3016, "col", ref _ic3018[242]), GOLD_23) ? V.True : V.False) is var _t3019 && !Truthy(_t3019) ? _t3019 : GetC(S0_3016, "pts", ref _ic3018[243])) is var _t3020 && !Truthy(_t3020) ? _t3020 : ((System.Math.Abs((ToNum(CallT(bbS_52, V.Undef, S0_3016).Get(2)) - 52.8)) < 0.3) ? V.True : V.False)) is var _t3021 && !Truthy(_t3021) ? _t3021 : ((System.Math.Abs((ToNum(CallT(cen_63, V.Undef, S0_3016).Get(0)) - 22D)) < 1D) ? V.True : V.False));
}, 1, "", true));
Call(on_2771, V.Undef, (RC_2869 is var _t3022 && Truthy(_t3022) ? _t3022 : VA_2775), kids_2867);
}
return o_2770;
return default;
}, 1, "", true), ref _ic3023[244]);
return D_2761;
return default;
}, 1, "", true), ref _ic90[245]);
}
SetC(N_21, "liquid26", Fn((V _arrowThis3031, int _argc3024, V S_3030, V _a3027, V _a3028, V _a3029, V[] _rest3025) => {
MC[] _mc3032 = _mc;
return Object_assign(NewObj(0).V, InvokeC(N_21, "liquid24", ref _mc3032[228], S_3030), Lit(ref _sh[188], _ln[188], V.Undef));
}, 1, "", true), ref _ic90[246]);
ikeMore_86 = Fn((V _arrowThis3040, int _argc3033, V o_3039, V _a3036, V _a3037, V _a3038, V[] _rest3034) => {
MC[] _mc3100 = _mc;
V on_3041 = default;
V R_3042 = default;
V KB_3043 = default;
V TR_3044 = default;
V VS_3045 = default;
V IB_3046 = default;
on_3041 = Call(glue_33, V.Undef, o_3039);
R_3042 = Call(R0_34, V.Undef, ((V)("ike26")));
InvokeC(InvokeC(o_3039, "filter", ref _mc3100[231], Fn((V _arrowThis3096, int _argc3089, V S0_3095, V _a3092, V _a3093, V _a3094, V[] _rest3090) => {
IC[] _ic3097 = _ic;
return ((((SEqS(GetC(S0_3095, "col", ref _ic3097[248]), "#f6c2d0") || SEqS(GetC(S0_3095, "col", ref _ic3097[249]), "#fbe4ea")) ? V.True : V.False) is var _t3098 && !Truthy(_t3098) ? _t3098 : GetC(S0_3095, "par", ref _ic3097[250])) is var _t3099 && !Truthy(_t3099) ? _t3099 : GetC(S0_3095, "pts", ref _ic3097[251]));
}, 1, "", true)), "forEach", ref _mc3100[232], Fn((V _arrowThis3055, int _argc3047, V S0_3053, V i_3054, V _a3051, V _a3052, V[] _rest3048) => {
MC[] _mc3088 = _mc;
IC[] _ic3060 = _ic;
Tup c_3056 = default;
V PE_3057 = default;
V ST_3058 = default;
V CT_3059 = default;
c_3056 = CallT(cen_63, V.Undef, S0_3053);
SetC(S0_3053, "col", ((V)("#fff2f5")), ref _ic3060[247]);
PE_3057 = Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis3068, int _argc3061, V j_3067, V _a3064, V _a3065, V _a3066, V[] _rest3062) => {
V a_3069 = default;
a_3069 = Add(((V)((((ToNum(j_3067) / 5D) * 2D) * PI_22))), i_3054);
return Call(ball_12, V.Undef, Add(c_3056.Get(0), ((V)((FdLibm.Cos(ToNum(a_3069)) * 0.85)))), ((V)((ToNum(c_3056.Get(1)) - 0.25))), Add(c_3056.Get(2), ((V)((FdLibm.Sin(ToNum(a_3069)) * 0.85)))), ((V)(0.62)), ((V)((NumTruthy((ToNum(j_3067) % 2D)) ? "#fbd0dc" : "#f8bccd"))), Lit(ref _sh[189], _ln[189], ((V)(0.45)), ((V)(3D)), ((V)(8D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
ST_3058 = Call(dec_27, V.Undef, ((V)("#f2c040")));
CT_3059 = Call(dec_27, V.Undef, ((V)("#e86a92")));
Call(rep_35, V.Undef, ((V)(6D)), Fn((V _arrowThis3077, int _argc3070, V j_3076, V _a3073, V _a3074, V _a3075, V[] _rest3071) => {
double a_3078 = 0;
a_3078 = (((ToNum(j_3076) / 6D) * 2D) * PI_22);
Call(spot_28, V.Undef, ST_3058, Arr(Add(c_3056.Get(0), ((V)((FdLibm.Cos(a_3078) * 0.5)))), Add(c_3056.Get(1), ((V)(0.45))), Add(c_3056.Get(2), ((V)((FdLibm.Sin(a_3078) * 0.5))))), Y3_59, ((V)(0.12)), ((V)(0.12)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(spot_28, V.Undef, CT_3059, Arr(c_3056.Get(0), Add(c_3056.Get(1), ((V)(0.47))), c_3056.Get(2)), Y3_59, ((V)(0.16)), ((V)(0.16)), ((V)(0D)), ((V)(6D)));
Call(on_3041, V.Undef, S0_3053, InvokeC(InvokeC(PE_3057, "sort", ref _mc3088[229], Fn((V _arrowThis3087, int _argc3079, V p1_3085, V p2_3086, V _a3083, V _a3084, V[] _rest3080) => {
return ((V)((ToNum(CallT(cen_63, V.Undef, p1_3085).Get(2)) - ToNum(CallT(cen_63, V.Undef, p2_3086).Get(2)))));
}, 2, "", true)), "concat", ref _mc3088[230], Arr(CT_3059, ST_3058)));
return default;
}, 2, "", true));
InvokeC(InvokeC(o_3039, "filter", ref _mc3100[236], Fn((V _arrowThis3135, int _argc3128, V S0_3134, V _a3131, V _a3132, V _a3133, V[] _rest3129) => {
MC[] _mc3137 = _mc;
IC[] _ic3136 = _ic;
return ((InvokeC(Arr(((V)("#5a4030")), ((V)("#4a5a2a")), ((V)("#3f6a2e"))), "includes", ref _mc3137[235], GetC(S0_3134, "col", ref _ic3136[264])) is var _t3138 && !Truthy(_t3138) ? _t3138 : GetC(S0_3134, "pts", ref _ic3136[265])) is var _t3139 && !Truthy(_t3139) ? _t3139 : (!(Truthy(GetC(S0_3134, "emit", ref _ic3136[266]))) ? V.True : V.False));
}, 1, "", true)), "forEach", ref _mc3100[237], Fn((V _arrowThis3108, int _argc3101, V S0_3107, V _a3104, V _a3105, V _a3106, V[] _rest3102) => {
MC[] _mc3127 = _mc;
IC[] _ic3112 = _ic;
V BK_3109 = default;
V BL_3110 = default;
V LN_3111 = default;
BK_3109 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, GetC(S0_3107, "col", ref _ic3112[252]), ((V)(0.6))), Lit(ref _sh[190], _ln[190], ((V)(0.7))));
BL_3110 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, GetC(S0_3107, "col", ref _ic3112[253]), ((V)("#ffffff")), ((V)(0.35))), Lit(ref _sh[191], _ln[191], ((V)(0.5))));
LN_3111 = Call(dec_27, V.Undef, ((V)("#d8c8a8")), Lit(ref _sh[192], _ln[192], ((V)(0.7))));
InvokeC(Call(sides_51, V.Undef, S0_3107, ((V)(1D))), "forEach", ref _mc3127[234], Fn((V _arrowThis3121, int _argc3113, V F_3119, V j_3120, V _a3117, V _a3118, V[] _rest3114) => {
MC[] _mc3126 = _mc;
IC[] _ic3125 = _ic;
V m0_3122 = default;
V m1_3123 = default;
V L_3124 = default;
if (!SEqN(GetLen(GetC(F_3119, "q", ref _ic3125[254])), 4D)) {
return default;
}
m0_3122 = Call(add_53, V.Undef, GetI(GetC(F_3119, "q", ref _ic3125[255]), 0), Call(mul_55, V.Undef, Call(sub_54, V.Undef, GetI(GetC(F_3119, "q", ref _ic3125[256]), 1), GetI(GetC(F_3119, "q", ref _ic3125[257]), 0)), ((V)(0.5))));
m1_3123 = Call(add_53, V.Undef, GetI(GetC(F_3119, "q", ref _ic3125[258]), 3), Call(mul_55, V.Undef, Call(sub_54, V.Undef, GetI(GetC(F_3119, "q", ref _ic3125[259]), 2), GetI(GetC(F_3119, "q", ref _ic3125[260]), 3)), ((V)(0.5))));
L_3124 = InvokeSpread(GV("Math", ref _ic3125[261]), "hypot", new ArrBuilder().Spread(Call(sub_54, V.Undef, m1_3123, m0_3122)).V);
if (LtN(L_3124, 1.2)) {
return default;
}
InvokeC((NumTruthy((ToNum(j_3120) % 2D)) ? BL_3110 : BK_3109), "line", ref _mc3126[233], Arr(Call(add_53, V.Undef, m0_3122, Call(mul_55, V.Undef, Call(sub_54, V.Undef, m1_3123, m0_3122), ((V)(0.1)))), Call(add_53, V.Undef, m0_3122, Call(mul_55, V.Undef, Call(sub_54, V.Undef, m1_3123, m0_3122), ((V)(0.55)))), Call(add_53, V.Undef, m0_3122, Call(mul_55, V.Undef, Call(sub_54, V.Undef, m1_3123, m0_3122), ((V)(0.9))))), GetC(F_3119, "n", ref _ic3125[262]), ((V)(0.1)));
if ((((ToNum(j_3120) % 3D) == 0D) && LtN(Call(R_3042, V.Undef), 0.6))) {
Call(spot_28, V.Undef, LN_3111, Call(add_53, V.Undef, m0_3122, Call(mul_55, V.Undef, Call(sub_54, V.Undef, m1_3123, m0_3122), ((V)((0.3 + (ToNum(Call(R_3042, V.Undef)) * 0.4)))))), GetC(F_3119, "n", ref _ic3125[263]), ((V)(0.16)), ((V)(0.07)), ((V)(0D)), ((V)(5D)));
}
return default;
}, 2, "", true));
Call(on_3041, V.Undef, S0_3107, Arr(BK_3109, BL_3110, LN_3111));
return default;
}, 1, "", true));
InvokeC(InvokeC(o_3039, "filter", ref _mc3100[242], Fn((V _arrowThis3195, int _argc3188, V S0_3194, V _a3191, V _a3192, V _a3193, V[] _rest3189) => {
MC[] _mc3197 = _mc;
IC[] _ic3196 = _ic;
return (InvokeC(Arr(((V)("#3f7a34")), ((V)("#5a9a44")), ((V)("#2f5a2a"))), "includes", ref _mc3197[241], GetC(S0_3194, "col", ref _ic3196[269])) is var _t3198 && !Truthy(_t3198) ? _t3198 : GetC(S0_3194, "pts", ref _ic3196[270]));
}, 1, "", true)), "forEach", ref _mc3100[243], Fn((V _arrowThis3147, int _argc3140, V S0_3146, V _a3143, V _a3144, V _a3145, V[] _rest3141) => {
MC[] _mc3168 = _mc;
IC[] _ic3158 = _ic;
Tup L_3148 = default;
Tup c_3149 = default;
double a_3150 = 0;
double b_3151 = 0;
V y_3152 = default;
V MR_3153 = default;
V VN_3154 = default;
V HL_3155 = default;
V ax_3156 = default;
V P_3157 = default;
L_3148 = CallT(bbS_52, V.Undef, S0_3146);
c_3149 = CallT(cen_63, V.Undef, S0_3146);
a_3150 = ((ToNum(L_3148.Get(1)) - ToNum(L_3148.Get(0))) / 2D);
b_3151 = ((ToNum(L_3148.Get(5)) - ToNum(L_3148.Get(4))) / 2D);
y_3152 = Add(L_3148.Get(3), ((V)(0.02)));
MR_3153 = Call(dec_27, V.Undef, Call(mix_19, V.Undef, GetC(S0_3146, "col", ref _ic3158[267]), ((V)("#ffffff")), ((V)(0.35))), Lit(ref _sh[193], _ln[193], ((V)(0.75))));
VN_3154 = Call(dec_27, V.Undef, Call(shade_18, V.Undef, GetC(S0_3146, "col", ref _ic3158[268]), ((V)(0.7))), Lit(ref _sh[194], _ln[194], ((V)(0.6))));
HL_3155 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[195], _ln[195], ((V)(0.25))));
ax_3156 = ((a_3150 > b_3151) ? V.True : V.False);
P_3157 = FnTup((V _arrowThis3167, int _argc3159, V u_3165, V v_3166, V _a3163, V _a3164, V[] _rest3160) => {
return (Truthy(ax_3156) ? new Tup(Add(c_3149.Get(0), ((V)((ToNum(u_3165) * a_3150)))), y_3152, Add(c_3149.Get(2), ((V)((ToNum(v_3166) * b_3151))))) : new Tup(Add(c_3149.Get(0), ((V)((ToNum(v_3166) * a_3150)))), y_3152, Add(c_3149.Get(2), ((V)((ToNum(u_3165) * b_3151))))));
}, 2, "", true);
InvokeC(MR_3153, "line", ref _mc3168[238], Arr(Call(P_3157, V.Undef, ((V)((-0.9))), ((V)(0D))), Call(P_3157, V.Undef, ((V)(0.9)), ((V)(0D)))), Y3_59, ((V)(0.14)));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis3176, int _argc3169, V i_3175, V _a3172, V _a3173, V _a3174, V[] _rest3170) => {
MC[] _mc3187 = _mc;
double u_3177 = 0;
u_3177 = ((-0.6) + (ToNum(i_3175) * 0.4));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3187[240], Fn((V _arrowThis3185, int _argc3178, V sg_3184, V _a3181, V _a3182, V _a3183, V[] _rest3179) => {
MC[] _mc3186 = _mc;
return InvokeC(VN_3154, "line", ref _mc3186[239], Arr(Call(P_3157, V.Undef, ((V)(u_3177)), ((V)(0D))), Call(P_3157, V.Undef, ((V)((u_3177 + 0.25))), ((V)((ToNum(sg_3184) * 0.7))))), Y3_59, ((V)(0.07)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(spot_28, V.Undef, HL_3155, Call(P_3157, V.Undef, ((V)((-0.3))), ((V)((-0.3)))), Y3_59, ((V)((Max(a_3150, b_3151) * 0.3))), ((V)((Min(a_3150, b_3151) * 0.25))), ((V)(0D)), ((V)(8D)));
Call(on_3041, V.Undef, S0_3146, Arr(VN_3154, MR_3153, HL_3155));
return default;
}, 1, "", true));
InvokeC(InvokeC(o_3039, "filter", ref _mc3100[245], Fn((V _arrowThis3228, int _argc3221, V S0_3227, V _a3224, V _a3225, V _a3226, V[] _rest3222) => {
IC[] _ic3229 = _ic;
return (((SEqS(GetC(S0_3227, "col", ref _ic3229[271]), "#d8283e") || SEqS(GetC(S0_3227, "col", ref _ic3229[272]), "#e8344a")) ? V.True : V.False) is var _t3230 && !Truthy(_t3230) ? _t3230 : GetC(S0_3227, "pts", ref _ic3229[273]));
}, 1, "", true)), "forEach", ref _mc3100[246], Fn((V _arrowThis3206, int _argc3199, V S0_3205, V _a3202, V _a3203, V _a3204, V[] _rest3200) => {
Tup c_3207 = default;
Tup L_3208 = default;
V VN_3209 = default;
V HL_3210 = default;
c_3207 = CallT(cen_63, V.Undef, S0_3205);
L_3208 = CallT(bbS_52, V.Undef, S0_3205);
VN_3209 = Call(dec_27, V.Undef, ((V)("#8a1424")), Lit(ref _sh[196], _ln[196], ((V)(0.55))));
HL_3210 = Call(dec_27, V.Undef, ((V)("#ff8a9a")), Lit(ref _sh[197], _ln[197], ((V)(0.45))));
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis3218, int _argc3211, V i_3217, V _a3214, V _a3215, V _a3216, V[] _rest3212) => {
MC[] _mc3220 = _mc;
double a_3219 = 0;
a_3219 = (ToNum(i_3217) * 2.1);
InvokeC(VN_3209, "line", ref _mc3220[244], Arr(Arr(c_3207.Get(0), Add(L_3208.Get(3), ((V)(0.02))), c_3207.Get(2)), Arr(Add(c_3207.Get(0), ((V)((FdLibm.Cos(a_3219) * 0.9)))), Add(L_3208.Get(3), ((V)(0.02))), Add(c_3207.Get(2), ((V)((FdLibm.Sin(a_3219) * 0.9)))))), Y3_59, ((V)(0.07)));
return default;
}, 1, "", true));
Call(spot_28, V.Undef, HL_3210, Arr(((V)((ToNum(c_3207.Get(0)) - 0.3))), Add(L_3208.Get(3), ((V)(0.03))), ((V)((ToNum(c_3207.Get(2)) - 0.2)))), Y3_59, ((V)(0.4)), ((V)(0.2)), ((V)(0.5)), ((V)(6D)));
Call(on_3041, V.Undef, S0_3205, Arr(VN_3209, HL_3210));
return default;
}, 1, "", true));
InvokeC(InvokeC(o_3039, "filter", ref _mc3100[247], Fn((V _arrowThis3258, int _argc3251, V S0_3257, V _a3254, V _a3255, V _a3256, V[] _rest3252) => {
IC[] _ic3259 = _ic;
return ((SEqS(GetC(S0_3257, "col", ref _ic3259[274]), "#b81e34") ? V.True : V.False) is var _t3260 && !Truthy(_t3260) ? _t3260 : GetC(S0_3257, "pts", ref _ic3259[275]));
}, 1, "", true)), "forEach", ref _mc3100[248], Fn((V _arrowThis3238, int _argc3231, V S0_3237, V _a3234, V _a3235, V _a3236, V[] _rest3232) => {
Tup c_3239 = default;
Tup L_3240 = default;
V SM_3241 = default;
c_3239 = CallT(cen_63, V.Undef, S0_3237);
L_3240 = CallT(bbS_52, V.Undef, S0_3237);
SM_3241 = Call(dec_27, V.Undef, ((V)("#f2c230")));
Call(rep_35, V.Undef, ((V)(10D)), Fn((V _arrowThis3249, int _argc3242, V i_3248, V _a3245, V _a3246, V _a3247, V[] _rest3243) => {
double a_3250 = 0;
a_3250 = (((ToNum(i_3248) / 10D) * 2D) * PI_22);
Call(spot_28, V.Undef, SM_3241, Arr(Add(c_3239.Get(0), ((V)((FdLibm.Cos(a_3250) * 0.95)))), Add(L_3240.Get(3), ((V)(0.02))), Add(c_3239.Get(2), ((V)((FdLibm.Sin(a_3250) * 0.95))))), Y3_59, ((V)(0.16)), ((V)(0.16)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(on_3041, V.Undef, S0_3237, Arr(SM_3241));
return default;
}, 1, "", true));
KB_3043 = InvokeC(o_3039, "find", ref _mc3100[249], Fn((V _arrowThis3268, int _argc3261, V S0_3267, V _a3264, V _a3265, V _a3266, V[] _rest3262) => {
IC[] _ic3269 = _ic;
return ((SEqS(GetC(S0_3267, "col", ref _ic3269[276]), "#4f7a3a") && !(Truthy(GetC(S0_3267, "par", ref _ic3269[277])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(KB_3043)) {
V c_3270 = default;
V T_3271 = default;
c_3270 = Call(cen_63, V.Undef, KB_3043);
T_3271 = Call(rep_35, V.Undef, ((V)(14D)), Fn((V _arrowThis3279, int _argc3272, V i_3278, V _a3275, V _a3276, V _a3277, V[] _rest3273) => {
double a_3280 = 0;
double el_3281 = 0;
V d_3282 = default;
Tup q_3283 = default;
a_3280 = (ToNum(i_3278) * 2.4);
el_3281 = ((-0.3) + ((ToNum(i_3278) % 5D) * 0.32));
d_3282 = Call(nz_57, V.Undef, Arr(((V)((FdLibm.Cos(a_3280) * FdLibm.Cos(el_3281)))), ((V)((FdLibm.Sin(el_3281) + 0.3))), ((V)((FdLibm.Sin(a_3280) * FdLibm.Cos(el_3281))))));
q_3283 = CallT(add_53, V.Undef, c_3270, Call(mul_55, V.Undef, d_3282, ((V)(2.9))));
return Call(ball_12, V.Undef, q_3283.Get(0), ((V)((ToNum(q_3283.Get(1)) - 0.3))), q_3283.Get(2), ((V)(0.55)), GetIdx(Arr(((V)("#5f9a3e")), ((V)("#3f6f2e")), ((V)("#7ab84a"))), (ToNum(i_3278) % 3D)), Lit(ref _sh[198], _ln[198], ((V)(0.6)), ((V)(3D)), ((V)(7D)), ((V)(0D)), ((V)("fab")), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(T_3271, "forEach", ref _mc3100[250], Fn((V _arrowThis3291, int _argc3284, V S1_3290, V _a3287, V _a3288, V _a3289, V[] _rest3285) => {
IC[] _ic3292 = _ic;
SetC(S1_3290, "fn", Call(nz_57, V.Undef, Call(sub_54, V.Undef, Call(cen_63, V.Undef, S1_3290), c_3270)), ref _ic3292[278]);
return default;
}, 1, "", true));
Call(on_3041, V.Undef, KB_3043, T_3271);
}
TR_3044 = InvokeC(o_3039, "find", ref _mc3100[251], Fn((V _arrowThis3300, int _argc3293, V S0_3299, V _a3296, V _a3297, V _a3298, V[] _rest3294) => {
IC[] _ic3301 = _ic;
return ((SEqS(GetC(S0_3299, "col", ref _ic3301[279]), "#2c2f35") && !(Truthy(GetC(S0_3299, "par", ref _ic3301[280])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(TR_3044)) {
V RS_3302 = default;
V MI_3303 = default;
V CH_3304 = default;
RS_3302 = Call(dec_27, V.Undef, ((V)("#a8643a")), Lit(ref _sh[199], _ln[199], ((V)(0.4))));
MI_3303 = Call(dec_27, V.Undef, ((V)("#c8d0da")), Lit(ref _sh[200], _ln[200], ((V)(0.35))));
CH_3304 = Call(dec_27, V.Undef, ((V)("#5a5f68")), Lit(ref _sh[201], _ln[201], ((V)(0.9))));
InvokeC(Call(caps_50, V.Undef, TR_3044, ((V)(2D))), "forEach", ref _mc3100[252], Fn((V _arrowThis3312, int _argc3305, V F_3311, V _a3308, V _a3309, V _a3310, V[] _rest3306) => {
Call(fleck_69, V.Undef, RS_3302, RS_3302, F_3311, R_3042, ((V)(7D)), ((V)(1.4)));
Call(fleck_69, V.Undef, MI_3303, MI_3303, F_3311, R_3042, ((V)(14D)), ((V)(0.07)));
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(16D)), Fn((V _arrowThis3320, int _argc3313, V i_3319, V _a3316, V _a3317, V _a3318, V[] _rest3314) => {
MC[] _mc3322 = _mc;
V x_3321 = default;
x_3321 = Add(((V)(((-25D) + (ToNum(i_3319) * 3.3)))), Call(R_3042, V.Undef));
InvokeC(CH_3304, "line", ref _mc3322[253], Arr(Arr(x_3321, ((V)(1.42)), ((V)(13.9))), Arr(Add(Add(x_3321, ((V)(1.2))), Call(R_3042, V.Undef)), ((V)(1.42)), ((V)((13.2 + (ToNum(Call(R_3042, V.Undef)) * 0.5)))))), Y3_59, ((V)(0.22)));
InvokeC(CH_3304, "line", ref _mc3322[254], Arr(Arr(x_3321, ((V)(1.42)), ((V)((-13.9)))), Arr(Add(x_3321, ((V)(1.4))), ((V)(1.42)), ((V)(((-13.3) - (ToNum(Call(R_3042, V.Undef)) * 0.4)))))), Y3_59, ((V)(0.2)));
return default;
}, 1, "", true));
Call(on_3041, V.Undef, TR_3044, Arr(RS_3302, MI_3303, CH_3304));
}
VS_3045 = InvokeC(o_3039, "find", ref _mc3100[255], Fn((V _arrowThis3330, int _argc3323, V S0_3329, V _a3326, V _a3327, V _a3328, V[] _rest3324) => {
IC[] _ic3331 = _ic;
return ((SEqS(GetC(S0_3329, "col", ref _ic3331[281]), "#e3f3fa") && !(Truthy(GetC(S0_3329, "par", ref _ic3331[282])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(VS_3045)) {
Tup L_3332 = default;
Tup c_3333 = default;
V SP_3334 = default;
L_3332 = CallT(bbS_52, V.Undef, VS_3045);
c_3333 = CallT(cen_63, V.Undef, VS_3045);
SP_3334 = Call(dec_27, V.Undef, ((V)("#ffffff")), Lit(ref _sh[202], _ln[202], ((V)(1D)), ((V)(0.95))));
InvokeC(Arr(Arr(((V)((-0.4))), ((V)(0.3))), Arr(((V)(0.5)), ((V)((-0.2)))), Arr(((V)(0.1)), ((V)(0.55))), Arr(((V)((-0.6))), ((V)((-0.4))))), "forEach", ref _mc3100[258], Fn((V _arrowThis3346, int _argc3335, V _a3337, V _a3338, V _a3339, V _a3340, V[] _rest3336) => {
MC[] _mc3352 = _mc;
V a_3347 = default;
V y_3348 = default;
double r_3349 = 0;
V p0_3350 = default;
V n0_3351 = default;
V u_3343 = default;
V v_3345 = default;
{ V _t3341 = ListOf(_a3337);
{ V _t3342 = GetIdx(_t3341, 0D);
u_3343 = _t3342; }
{ V _t3344 = GetIdx(_t3341, 1D);
v_3345 = _t3344; }
}
a_3347 = Add(((V)((PI_22 / 2D))), u_3343);
y_3348 = Add(c_3333.Get(1), ((V)(((ToNum(v_3345) * (ToNum(L_3332.Get(3)) - ToNum(L_3332.Get(2)))) * 0.4))));
r_3349 = (((ToNum(L_3332.Get(1)) - ToNum(L_3332.Get(0))) / 2D) * 0.95);
p0_3350 = Arr(Add(c_3333.Get(0), ((V)((FdLibm.Cos(ToNum(a_3347)) * r_3349)))), y_3348, Add(c_3333.Get(2), ((V)((FdLibm.Sin(ToNum(a_3347)) * r_3349)))));
n0_3351 = Arr(((V)(FdLibm.Cos(ToNum(a_3347)))), ((V)(0D)), ((V)(FdLibm.Sin(ToNum(a_3347)))));
InvokeC(SP_3334, "line", ref _mc3352[256], Arr(Call(add_53, V.Undef, p0_3350, Arr(((V)(0D)), ((V)((-0.7))), ((V)(0D)))), Call(add_53, V.Undef, p0_3350, Arr(((V)(0D)), ((V)(0.7)), ((V)(0D))))), n0_3351, ((V)(0.12)));
InvokeC(SP_3334, "line", ref _mc3352[257], Arr(Call(add_53, V.Undef, p0_3350, Call(mul_55, V.Undef, Call(nz_57, V.Undef, Call(cr_56, V.Undef, Y3_59, n0_3351)), ((V)((-0.6))))), Call(add_53, V.Undef, p0_3350, Call(mul_55, V.Undef, Call(nz_57, V.Undef, Call(cr_56, V.Undef, Y3_59, n0_3351)), ((V)(0.6))))), n0_3351, ((V)(0.12)));
return default;
}, 1, "", true));
Call(on_3041, V.Undef, VS_3045, Arr(SP_3334));
}
IB_3046 = InvokeC(o_3039, "find", ref _mc3100[259], Fn((V _arrowThis3360, int _argc3353, V S0_3359, V _a3356, V _a3357, V _a3358, V[] _rest3354) => {
IC[] _ic3361 = _ic;
return ((SEqS(GetC(S0_3359, "col", ref _ic3361[283]), "#d8b88a") && !(Truthy(GetC(S0_3359, "par", ref _ic3361[284])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(IB_3046)) {
Tup L_3362 = default;
L_3362 = CallT(bbS_52, V.Undef, IB_3046);
Call(on_3041, V.Undef, IB_3046, Arr(Call(box_13, V.Undef, ((V)((ToNum(Add(L_3362.Get(0), L_3362.Get(1))) / 2D))), Add(L_3362.Get(2), ((V)(0.7))), Add(L_3362.Get(5), ((V)(0.05))), ((V)(1.6)), ((V)(1.1)), ((V)(0.25)), BR_24, Call(M__39, V.Undef, Lit(ref _sh[203], _ln[203], ((V)(0.15)), ((V)(1D)), ((V)(1D)))))), Z3_60);
}
return o_3039;
return default;
}, 1, "", true);
SetC(N_21, "ikebana26", Fn((V _arrowThis3370, int _argc3363, V S_3369, V _a3366, V _a3367, V _a3368, V[] _rest3364) => {
MC[] _mc3373 = _mc;
IC[] _ic3382 = _ic;
V B_3371 = default;
V D_3372 = default;
B_3371 = InvokeC(N_21, "ikebana25x", ref _mc3373[260], S_3369);
D_3372 = Object_assign(NewObj(0).V, B_3371);
SetC(D_3372, "build", Fn((V _arrowThis3381, int _argc3374, V _a3376, V _a3377, V _a3378, V _a3379, V[] _rest3375) => {
V a_3380 = default;
a_3380 = RestArgs(0, _argc3374, _a3376, _a3377, _a3378, _a3379, _rest3375);
return Call(ikeMore_86, V.Undef, InvokeSpread(B_3371, "build", new ArrBuilder().Spread(a_3380).V));
}, 1, "", true), ref _ic3382[285]);
return D_3372;
return default;
}, 1, "", true), ref _ic90[286]);
terraMore_87 = Fn((V _arrowThis3390, int _argc3383, V o_3389, V _a3386, V _a3387, V _a3388, V[] _rest3384) => {
MC[] _mc3408 = _mc;
V on_3391 = default;
V R_3392 = default;
V GRb_3393 = default;
V RK_3394 = default;
double GY_3395 = 0;
double GRr_3396 = 0;
V gH_3397 = default;
V ok_3398 = default;
on_3391 = Call(glue_33, V.Undef, o_3389);
R_3392 = Call(R0_34, V.Undef, ((V)("ter26")));
GRb_3393 = InvokeC(o_3389, "find", ref _mc3408[261], Fn((V _arrowThis3406, int _argc3399, V S0_3405, V _a3402, V _a3403, V _a3404, V[] _rest3400) => {
IC[] _ic3407 = _ic;
return ((SEqS(GetC(S0_3405, "col", ref _ic3407[287]), "#5a8f3a") && !(Truthy(GetC(S0_3405, "par", ref _ic3407[288])))) ? V.True : V.False);
}, 1, "", true));
RK_3394 = InvokeC(o_3389, "find", ref _mc3408[262], Fn((V _arrowThis3416, int _argc3409, V S0_3415, V _a3412, V _a3413, V _a3414, V[] _rest3410) => {
IC[] _ic3417 = _ic;
return ((SEqS(GetC(S0_3415, "col", ref _ic3417[289]), "#7a6a5a") && !(Truthy(GetC(S0_3415, "par", ref _ic3417[290])))) ? V.True : V.False);
}, 1, "", true));
GY_3395 = 40.5;
GRr_3396 = 15.6;
gH_3397 = Fn((V _arrowThis3426, int _argc3418, V x_3424, V z_3425, V _a3422, V _a3423, V[] _rest3419) => {
return ((V)(((GY_3395 + ((GRr_3396 * 0.16) * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_3424) * ToNum(x_3424)) + (ToNum(z_3425) * ToNum(z_3425))) / (GRr_3396 * GRr_3396))))))) + 0.05)));
}, 2, "", true);
ok_3398 = Fn((V _arrowThis3435, int _argc3427, V x_3433, V z_3434, V _a3431, V _a3432, V[] _rest3428) => {
return ((((((Hypot((ToNum(x_3433) - 10.2), (ToNum(z_3434) - 5.2)) > 4.2) && (Hypot(ToNum(Add(x_3433, ((V)(9D)))), (ToNum(z_3434) - 6.5)) > 3.2)) && (Hypot(ToNum(x_3433), ToNum(z_3434)) > 4D)) && (Hypot(ToNum(x_3433), ToNum(z_3434)) < 14D)) && !(((LtN(x_3433, 2D) && GtN(x_3433, (-13D))) && (System.Math.Abs((ToNum(z_3434) - (9D - ((11D * ToNum(Add(x_3433, ((V)(12D))))) / 13D)))) < 2D)))) ? V.True : V.False);
}, 2, "", true);
if (Truthy(GRb_3393)) {
V kids_3436 = default;
V pts_3437 = default;
double tries_3438 = 0;
V PB_3439 = default;
kids_3436 = Arr();
pts_3437 = Arr();
tries_3438 = 0D;
while ((LtN(GetLen(pts_3437), 16D) && (tries_3438++ < 400D))) {
double a_3440 = 0;
double r_3441 = 0;
double x_3442 = 0;
double z_3443 = 0;
a_3440 = ((ToNum(Call(R_3392, V.Undef)) * 2D) * PI_22);
r_3441 = (4D + (ToNum(Call(R_3392, V.Undef)) * 10D));
x_3442 = (FdLibm.Cos(a_3440) * r_3441);
z_3443 = (FdLibm.Sin(a_3440) * r_3441);
if (Truthy((Call(ok_3398, V.Undef, ((V)(x_3442)), ((V)(z_3443))) is var _t3452 && !Truthy(_t3452) ? _t3452 : InvokeC(pts_3437, "every", ref _mc3408[263], Fn((V _arrowThis3451, int _argc3444, V q_3450, V _a3447, V _a3448, V _a3449, V[] _rest3445) => {
return ((Hypot((ToNum(GetI(q_3450, 0)) - x_3442), (ToNum(GetI(q_3450, 1)) - z_3443)) > 2.6) ? V.True : V.False);
}, 1, "", true))))) {
PushC(pts_3437, ref _mc3408[264], Arr(((V)(x_3442)), ((V)(z_3443))));
}
}
InvokeC(InvokeC(pts_3437, "sort", ref _mc3408[270], Fn((V _arrowThis3520, int _argc3512, V a_3518, V b_3519, V _a3516, V _a3517, V[] _rest3513) => {
return ((V)((ToNum(GetI(a_3518, 1)) - ToNum(GetI(b_3519, 1)))));
}, 2, "", true)), "forEach", ref _mc3408[271], Fn((V _arrowThis3465, int _argc3453, V _a3455, V i_3459, V _a3457, V _a3458, V[] _rest3454) => {
MC[] _mc3473 = _mc;
IC[] _ic3471 = _ic;
V y_3466 = default;
double kd_3467 = 0;
V x_3462 = default;
V z_3464 = default;
{ V _t3460 = ListOf(_a3455);
{ V _t3461 = GetIdx(_t3460, 0D);
x_3462 = _t3461; }
{ V _t3463 = GetIdx(_t3460, 1D);
z_3464 = _t3463; }
}
y_3466 = Call(gH_3397, V.Undef, x_3462, z_3464);
kd_3467 = (ToNum(i_3459) % 4D);
if ((kd_3467 < 2D)) {
double r_3468 = 0;
V M_3469 = default;
V D1_3470 = default;
r_3468 = (0.8 + (ToNum(Call(R_3392, V.Undef)) * 0.6));
M_3469 = Call(ball_12, V.Undef, x_3462, ((V)((ToNum(y_3466) - (r_3468 * 0.3)))), z_3464, ((V)(r_3468)), GetIdx(Arr(((V)("#4f8a30")), ((V)("#6fa83e")), ((V)("#3f7a2a")), ((V)("#86b84a"))), (ToNum(i_3459) % 4D)), Lit(ref _sh[204], _ln[204], ((V)(0.55)), ((V)(4D)), ((V)(10D)), ((V)(0D)), ((V)("fab")), ((V)(1D))));
D1_3470 = Call(dec_27, V.Undef, ((V)("#a8d070")), Lit(ref _sh[205], _ln[205], ((V)(0.6))));
Call(dots_49, V.Undef, D1_3470, (CallT(caps_50, V.Undef, M_3469, ((V)(2D))).Get(0) is var _t3472 && Truthy(_t3472) ? _t3472 : GetI(GetC(M_3469, "faces", ref _ic3471[291]), 0)), ((V)(0.6)), ((V)(0.12)), Lit(ref _sh[206], _ln[206], ((V)(0.8))));
InvokeC(kids_3436, "push", ref _mc3473[265], M_3469, D1_3470);
} else {
if ((kd_3467 == 2D)) {
V FN_3474 = default;
V FL_3475 = default;
FN_3474 = Call(dec_27, V.Undef, ((V)("#3f8a34")));
FL_3475 = Call(dec_27, V.Undef, ((V)("#6fb84a")), Lit(ref _sh[207], _ln[207], ((V)(0.9))));
Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis3483, int _argc3476, V j_3482, V _a3479, V _a3480, V _a3481, V[] _rest3477) => {
MC[] _mc3486 = _mc;
V a_3484 = default;
V e_3485 = default;
a_3484 = Add(((V)((((ToNum(j_3482) / 5D) * 2D) * PI_22))), i_3459);
e_3485 = Arr(Add(x_3462, ((V)((FdLibm.Cos(ToNum(a_3484)) * 2.2)))), Add(y_3466, ((V)(0.9))), Add(z_3464, ((V)((FdLibm.Sin(ToNum(a_3484)) * 2.2)))));
InvokeC(FN_3474, "line", ref _mc3486[266], Arr(Arr(x_3462, y_3466, z_3464), Arr(Add(x_3462, ((V)((FdLibm.Cos(ToNum(a_3484)) * 1.1)))), Add(y_3466, ((V)(0.8))), Add(z_3464, ((V)((FdLibm.Sin(ToNum(a_3484)) * 1.1))))), e_3485), Y3_59, ((V)(0.12)));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis3494, int _argc3487, V k2_3493, V _a3490, V _a3491, V _a3492, V[] _rest3488) => {
MC[] _mc3498 = _mc;
double t_3495 = 0;
V b_3496 = default;
V sd_3497 = default;
t_3495 = (0.3 + (ToNum(k2_3493) * 0.17));
b_3496 = Arr(Add(x_3462, ((V)(((FdLibm.Cos(ToNum(a_3484)) * 2.2) * t_3495)))), Add(y_3466, ((V)((0.9 * Min(1D, (t_3495 * 1.6)))))), Add(z_3464, ((V)(((FdLibm.Sin(ToNum(a_3484)) * 2.2) * t_3495)))));
sd_3497 = Arr(((V)((-FdLibm.Sin(ToNum(a_3484))))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(a_3484)))));
InvokeC(FL_3475, "line", ref _mc3498[267], Arr(Call(add_53, V.Undef, b_3496, Call(mul_55, V.Undef, sd_3497, ((V)((-0.4))))), Call(add_53, V.Undef, b_3496, Call(mul_55, V.Undef, sd_3497, ((V)(0.4))))), Y3_59, ((V)(0.14)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(kids_3436, "push", ref _mc3473[268], FN_3474, FL_3475);
} else {
double h_3499 = 0;
V STm_3500 = default;
V CP_3501 = default;
V WD_3502 = default;
h_3499 = (1.3 + (ToNum(Call(R_3392, V.Undef)) * 0.5));
STm_3500 = Call(cyl_14, V.Undef, x_3462, ((V)((ToNum(y_3466) - 0.1))), z_3464, ((V)(0.28)), ((V)(h_3499)), ((V)("#f2ead8")), Lit(ref _sh[208], _ln[208], ((V)(6D)), ((V)(1D))));
CP_3501 = Call(ball_12, V.Undef, x_3462, ((V)((ToNum(Add(y_3466, ((V)(h_3499)))) - 0.35))), z_3464, ((V)(0.85)), ((V)("#d8342a")), Lit(ref _sh[209], _ln[209], ((V)(0.55)), ((V)(4D)), ((V)(10D))));
WD_3502 = Call(dec_27, V.Undef, ((V)("#ffffff")));
Call(rep_35, V.Undef, ((V)(5D)), Fn((V _arrowThis3510, int _argc3503, V j_3509, V _a3506, V _a3507, V _a3508, V[] _rest3504) => {
V a_3511 = default;
a_3511 = Add(((V)((ToNum(j_3509) * 1.3))), i_3459);
Call(spot_28, V.Undef, WD_3502, Arr(Add(x_3462, ((V)((FdLibm.Cos(ToNum(a_3511)) * 0.45)))), Add(Add(y_3466, ((V)(h_3499))), ((V)(0.12))), Add(z_3464, ((V)((FdLibm.Sin(ToNum(a_3511)) * 0.45))))), Call(nz_57, V.Undef, Arr(((V)((FdLibm.Cos(ToNum(a_3511)) * 0.5))), ((V)(1D)), ((V)((FdLibm.Sin(ToNum(a_3511)) * 0.5))))), ((V)(0.13)), ((V)(0.13)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
InvokeC(kids_3436, "push", ref _mc3473[269], STm_3500, CP_3501, WD_3502);
}
}
return default;
}, 2, "", true));
PB_3439 = InvokeC(Call(rep_35, V.Undef, ((V)(12D)), Fn((V _arrowThis3537, int _argc3530, V i_3536, V _a3533, V _a3534, V _a3535, V[] _rest3531) => {
double a_3538 = 0;
double x_3539 = 0;
double z_3540 = 0;
a_3538 = (((ToNum(i_3536) / 12D) * 2D) * PI_22);
x_3539 = (10.2 + (FdLibm.Cos(a_3538) * 3.2));
z_3540 = (5.2 + (FdLibm.Sin(a_3538) * 2.4));
return Call(ball_12, V.Undef, ((V)(x_3539)), ((V)((ToNum(Call(gH_3397, V.Undef, ((V)(x_3539)), ((V)(z_3540)))) - 0.2))), ((V)(z_3540)), ((V)((0.38 + (ToNum(Call(R_3392, V.Undef)) * 0.2)))), GetIdx(Arr(((V)("#c9c4ba")), ((V)("#a8a399")), ((V)("#e2ddd2"))), (ToNum(i_3536) % 3D)), Lit(ref _sh[210], _ln[210], ((V)(0.6)), ((V)(3D)), ((V)(7D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true)), "sort", ref _mc3408[272], Fn((V _arrowThis3529, int _argc3521, V a_3527, V b_3528, V _a3525, V _a3526, V[] _rest3522) => {
return ((V)((ToNum(CallT(cen_63, V.Undef, a_3527).Get(2)) - ToNum(CallT(cen_63, V.Undef, b_3528).Get(2)))));
}, 2, "", true));
Call(on_3391, V.Undef, GRb_3393, InvokeC(kids_3436, "concat", ref _mc3408[273], PB_3439));
}
InvokeC(InvokeC(o_3389, "filter", ref _mc3408[275], Fn((V _arrowThis3589, int _argc3582, V S0_3588, V _a3585, V _a3586, V _a3587, V[] _rest3583) => {
MC[] _mc3591 = _mc;
IC[] _ic3590 = _ic;
return ((InvokeC(Arr(((V)("#7a6a5a")), ((V)("#6a5a4a")), ((V)("#5a4a3a")), ((V)("#4e4034"))), "includes", ref _mc3591[274], GetC(S0_3588, "col", ref _ic3590[292])) is var _t3592 && !Truthy(_t3592) ? _t3592 : (!(Truthy(GetC(S0_3588, "par", ref _ic3590[293]))) ? V.True : V.False)) is var _t3593 && !Truthy(_t3593) ? _t3593 : GetC(S0_3588, "pts", ref _ic3590[294]));
}, 1, "", true)), "forEach", ref _mc3408[276], Fn((V _arrowThis3548, int _argc3541, V S0_3547, V _a3544, V _a3545, V _a3546, V[] _rest3542) => {
Tup L_3549 = default;
V c_3550 = default;
V f_3551 = default;
V LC_3552 = default;
V LY_3553 = default;
V CK_3554 = default;
L_3549 = CallT(bbS_52, V.Undef, S0_3547);
c_3550 = Call(cen_63, V.Undef, S0_3547);
f_3551 = Call(eS_64, V.Undef, c_3550, ((V)(((ToNum(L_3549.Get(1)) - ToNum(L_3549.Get(0))) / 2D))), ((V)(((ToNum(L_3549.Get(3)) - ToNum(L_3549.Get(2))) / 2D))), ((V)(((ToNum(L_3549.Get(5)) - ToNum(L_3549.Get(4))) / 2D))));
LC_3552 = Call(dec_27, V.Undef, ((V)("#c9d08a")), Lit(ref _sh[211], _ln[211], ((V)(0.7))));
LY_3553 = Call(dec_27, V.Undef, ((V)("#e8d890")), Lit(ref _sh[212], _ln[212], ((V)(0.6))));
CK_3554 = Call(dec_27, V.Undef, ((V)("#3a2e24")), Lit(ref _sh[213], _ln[213], ((V)(0.6))));
Call(rep_35, V.Undef, ((V)(10D)), Fn((V _arrowThis3562, int _argc3555, V i_3561, V _a3558, V _a3559, V _a3560, V[] _rest3556) => {
V p0_3563 = default;
V n0_3564 = default;
{ Tup _t3565 = CallT(f_3551, V.Undef, Arr(((V)(((ToNum(Call(R_3392, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_3392, V.Undef)) - 0.5) * 1.6))), ((V)(((ToNum(Call(R_3392, V.Undef)) - 0.5) * 2D))))).Listed();
p0_3563 = _t3565.Get(0);
n0_3564 = _t3565.Get(1);
}
Call(spot_28, V.Undef, (NumTruthy((ToNum(i_3561) % 2D)) ? LC_3552 : LY_3553), p0_3563, n0_3564, ((V)((0.35 + (ToNum(Call(R_3392, V.Undef)) * 0.4)))), ((V)((0.25 + (ToNum(Call(R_3392, V.Undef)) * 0.3)))), ((V)((ToNum(Call(R_3392, V.Undef)) * 3D))), ((V)(7D)));
return default;
}, 1, "", true));
Call(rep_35, V.Undef, ((V)(4D)), Fn((V _arrowThis3572, int _argc3566, V _a3568, V _a3569, V _a3570, V _a3571, V[] _rest3567) => {
V d0_3573 = default;
d0_3573 = Arr(((V)(((ToNum(Call(R_3392, V.Undef)) - 0.5) * 2D))), ((V)((ToNum(Call(R_3392, V.Undef)) - 0.7))), ((V)(((ToNum(Call(R_3392, V.Undef)) - 0.5) * 2D))));
Call(lineOn_65, V.Undef, CK_3554, Fn((V _arrowThis3581, int _argc3574, V t_3580, V _a3577, V _a3578, V _a3579, V[] _rest3575) => {
return Call(f_3551, V.Undef, Call(add_53, V.Undef, d0_3573, Arr(((V)((ToNum(t_3580) * 0.3))), ((V)((ToNum(t_3580) * 0.4))), ((V)(0D)))));
}, 1, "", true), ((V)(4D)), ((V)(0.12)));
return default;
}, 0, "", true));
Call(on_3391, V.Undef, S0_3547, Arr(LC_3552, LY_3553, CK_3554));
return default;
}, 1, "", true));
if (Truthy(RK_3394)) {
V vines_3594 = default;
vines_3594 = Call(rep_35, V.Undef, ((V)(6D)), Fn((V _arrowThis3602, int _argc3595, V i_3601, V _a3598, V _a3599, V _a3600, V[] _rest3596) => {
MC[] _mc3618 = _mc;
double a_3603 = 0;
double r0_3604 = 0;
V p0_3605 = default;
double L_3606 = 0;
V P3_3607 = default;
V VP_3608 = default;
a_3603 = ((((ToNum(i_3601) / 6D) * 2D) * PI_22) + 0.4);
r0_3604 = 9.6;
p0_3605 = Arr(((V)((FdLibm.Cos(a_3603) * r0_3604))), ((V)(29.6)), ((V)((FdLibm.Sin(a_3603) * r0_3604))));
L_3606 = (5D + ((ToNum(i_3601) % 3D) * 2.2));
P3_3607 = Arr(p0_3605, Arr(((V)((ToNum(GetI(p0_3605, 0)) * 1.06))), ((V)((ToNum(GetI(p0_3605, 1)) - (L_3606 * 0.5)))), ((V)((ToNum(GetI(p0_3605, 2)) * 1.06)))), Arr(((V)(((ToNum(GetI(p0_3605, 0)) * 1.02) + 0.6))), ((V)((ToNum(GetI(p0_3605, 1)) - L_3606))), ((V)((ToNum(GetI(p0_3605, 2)) * 1.02)))));
VP_3608 = Call(pipe_37, V.Undef, P3_3607, ((V)(0.16)), ((V)("#4f7a32")), Lit(ref _sh[214], _ln[214], ((V)(4D))));
return InvokeC(VP_3608, "concat", ref _mc3618[277], Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis3616, int _argc3609, V j_3615, V _a3612, V _a3613, V _a3614, V[] _rest3610) => {
V q_3617 = default;
q_3617 = GetIdx(P3_3607, (1D + (ToNum(j_3615) % 2D)));
return Call(ball_12, V.Undef, Add(GetI(q_3617, 0), ((V)(((ToNum(j_3615) - 1D) * 0.6)))), ((V)((ToNum(Add(GetI(q_3617, 1), ((V)(0.6)))) - (ToNum(j_3615) * 0.9)))), GetI(q_3617, 2), ((V)(0.65)), ((V)((NumTruthy((ToNum(j_3615) % 2D)) ? "#5f9a3e" : "#3f7a2a"))), Lit(ref _sh[215], _ln[215], ((V)(1.3)), ((V)(0.4)), ((V)(3D)), ((V)(7D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true)));
return default;
}, 1, "", true));
Call(on_3391, V.Undef, RK_3394, InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(vines_3594).V));
}
return o_3389;
return default;
}, 1, "", true);
SetC(N_21, "terra26", Fn((V _arrowThis3626, int _argc3619, V S_3625, V _a3622, V _a3623, V _a3624, V[] _rest3620) => {
MC[] _mc3630 = _mc;
IC[] _ic3631 = _ic;
V B_3627 = default;
V D_3628 = default;
V fx0_3629 = default;
B_3627 = InvokeC(N_21, "terra25x", ref _mc3630[278], S_3625);
D_3628 = Object_assign(NewObj(0).V, B_3627);
if (Truthy(GetC(B_3627, "layers", ref _ic3631[295]))) {
SetC(D_3628, "layers", InvokeC(GetC(B_3627, "layers", ref _ic3631[296]), "map", ref _mc3630[279], Fn((V _arrowThis3640, int _argc3632, V L_3638, V i_3639, V _a3636, V _a3637, V[] _rest3633) => {
return Object_assign(NewObj(0).V, L_3638, Lit(ref _sh[216], _ln[216], Fn((V _arrowThis3648, int _argc3641, V _a3643, V _a3644, V _a3645, V _a3646, V[] _rest3642) => {
V o_3649 = default;
V a_3647 = default;
a_3647 = RestArgs(0, _argc3641, _a3643, _a3644, _a3645, _a3646, _rest3642);
o_3649 = InvokeSpread(L_3638, "build", new ArrBuilder().Spread(a_3647).V);
return (SEqN(i_3639, 0D) ? Call(terraMore_87, V.Undef, o_3649) : o_3649);
return default;
}, 1, "build", true)));
}, 2, "", true)), ref _ic3631[297]);
}
fx0_3629 = GetC(B_3627, "fx", ref _ic3631[298]);
SetC(D_3628, "fx", Fn((V _arrowThis3657, int _argc3650, V c_3656, V _a3653, V _a3654, V _a3655, V[] _rest3651) => {
IC[] _ic3663 = _ic;
V F_3658 = default;
V p_3659 = default;
V k_3660 = default;
JsStrBuf f_3661 = null;
F_3658 = (Truthy(fx0_3629) ? Object_assign(NewObj(0).V, (Call(fx0_3629, V.Undef, c_3656) is var _t3662 && Truthy(_t3662) ? _t3662 : NewObj(0).V)) : NewObj(0).V);
p_3659 = GetC(c_3656, "p", ref _ic3663[299]);
k_3660 = GetC(c_3656, "k", ref _ic3663[300]);
f_3661 = new JsStrBuf("");
Call(rep_35, V.Undef, ((V)(3D)), Fn((V _arrowThis3671, int _argc3664, V i_3670, V _a3667, V _a3668, V _a3669, V[] _rest3665) => {
double a_3672 = 0;
double x_3673 = 0;
double z_3674 = 0;
Tup q0_3675 = default;
Tup q1_3676 = default;
V d_3677 = default;
V dx_3678 = default;
a_3672 = ((ToNum(i_3670) * 2.1) + 0.5);
x_3673 = (FdLibm.Cos(a_3672) * 9D);
z_3674 = (FdLibm.Sin(a_3672) * 9D);
q0_3675 = CallT(p_3659, V.Undef, ((V)(x_3673)), ((V)(25D)), ((V)(z_3674)));
q1_3676 = CallT(p_3659, V.Undef, ((V)((FdLibm.Cos(a_3672) * 13.8))), ((V)(2.2)), ((V)((FdLibm.Sin(a_3672) * 13.8))));
d_3677 = Call(f1_20, V.Undef, ((V)((ToNum(q1_3676.Get(1)) - ToNum(q0_3675.Get(1))))));
dx_3678 = Call(f1_20, V.Undef, ((V)((ToNum(q1_3676.Get(0)) - ToNum(q0_3675.Get(0))))));
f_3661.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, q0_3675.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, q0_3675.Get(1))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(k_3660)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((0.55 * ToNum(k_3660)))))).S("\" fill=\"#bfe8ff\" stroke=\"#5aa8d8\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.12 * ToNum(k_3660)))))).S("\" opacity=\"0\"><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;").V(dx_3678).S(" ").V(d_3677).S("\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)(((-ToNum(i_3670)) * 1.1))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;0.95;0.95;0\" keyTimes=\"0;0.1;0.9;1\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)(((-ToNum(i_3670)) * 1.1))))).S("s\" repeatCount=\"indefinite\"/></ellipse>");
f_3661.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, q1_3676.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, q1_3676.Get(1))).S("\" rx=\"1\" ry=\"1\" fill=\"none\" stroke=\"#e8fbff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.18 * ToNum(k_3660)))))).S("\" opacity=\"0\"><animate attributeName=\"rx\" values=\"").V(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(k_3660)))))).S(";").V(Call(f1_20, V.Undef, ((V)((2.4 * ToNum(k_3660)))))).S("\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((((-ToNum(i_3670)) * 1.1) + 1.5))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"").V(Call(f1_20, V.Undef, ((V)(((0.3 * ToNum(k_3660)) * ToNum(SA_25)))))).S(";").V(Call(f1_20, V.Undef, ((V)(((2.4 * ToNum(k_3660)) * ToNum(SA_25)))))).S("\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((((-ToNum(i_3670)) * 1.1) + 1.5))))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.9;0\" dur=\"1.6s\" begin=\"").V(Call(f1_20, V.Undef, ((V)((((-ToNum(i_3670)) * 1.1) + 1.5))))).S("s\" repeatCount=\"indefinite\"/></ellipse>");
return default;
}, 1, "", true));
SetC(F_3658, "front", ((V)(JsStrBuf.Begin().V((GetC(F_3658, "front", ref _ic3663[301]) is var _t3679 && Truthy(_t3679) ? _t3679 : ((V)("")))).S(f_3661.Str).End())), ref _ic3663[302]);
return F_3658;
return default;
}, 1, "", true), ref _ic3631[303]);
return D_3628;
return default;
}, 1, "", true), ref _ic90[304]);
big_88 = Fn((V _arrowThis3688, int _argc3680, V src_3686, V k_3687, V _a3684, V _a3685, V[] _rest3681) => {
return Fn((V _arrowThis3696, int _argc3689, V S_3695, V _a3692, V _a3693, V _a3694, V[] _rest3690) => {
MC[] _mc3710 = _mc;
IC[] _ic3699 = _ic;
V D_3697 = default;
V E_3698 = default;
D_3697 = InvokeK(N_21, src_3686, S_3695);
E_3698 = Object_assign(NewObj(0).V, D_3697, Lit(ref _sh[217], _ln[217], ((V)((ToNum((GetC(D_3697, "zs", ref _ic3699[305]) is var _t3700 && Truthy(_t3700) ? _t3700 : ((V)(1D)))) * ToNum(k_3687)))), ((V)((ToNum(GetC(D_3697, "w", ref _ic3699[306])) * ToNum(k_3687)))), ((V)((ToNum(GetC(D_3697, "d", ref _ic3699[307])) * ToNum(k_3687))))));
if (Truthy(GetC(D_3697, "use", ref _ic3699[308]))) {
SetC(E_3698, "use", Object_assign(NewObj(0).V, GetC(D_3697, "use", ref _ic3699[309]), Lit(ref _sh[218], _ln[218], ((V)((ToNum(GetC(GetC(D_3697, "use", ref _ic3699[310]), "x", ref _ic3699[311])) * ToNum(k_3687)))), ((V)((ToNum(GetC(GetC(D_3697, "use", ref _ic3699[312]), "z", ref _ic3699[313])) * ToNum(k_3687)))))), ref _ic3699[314]);
}
if (Truthy(GetC(D_3697, "seats", ref _ic3699[315]))) {
SetC(E_3698, "seats", InvokeC(GetC(D_3697, "seats", ref _ic3699[319]), "map", ref _mc3710[280], Fn((V _arrowThis3708, int _argc3701, V q_3707, V _a3704, V _a3705, V _a3706, V[] _rest3702) => {
IC[] _ic3709 = _ic;
return Object_assign(NewObj(0).V, q_3707, Lit(ref _sh[219], _ln[219], ((V)((ToNum(GetC(q_3707, "x", ref _ic3709[316])) * ToNum(k_3687)))), ((V)((ToNum(GetC(q_3707, "z", ref _ic3709[317])) * ToNum(k_3687)))), ((V)((ToNum(GetC(q_3707, "h", ref _ic3709[318])) * ToNum(k_3687))))));
}, 1, "", true)), ref _ic3699[320]);
}
return E_3698;
return default;
}, 1, "", true);
}, 2, "", true);
SetC(N_21, "cube26", Call(big_88, V.Undef, ((V)("cube23")), ((V)(1.25))), ref _ic90[321]);
SetC(N_21, "arch26", Call(big_88, V.Undef, ((V)("arch23")), ((V)(1.18))), ref _ic90[322]);
SetC(N_21, "lib26", Call(big_88, V.Undef, ((V)("lib23")), ((V)(1.18))), ref _ic90[323]);
SetC(N_21, "arc26", Call(big_88, V.Undef, ((V)("arc23")), ((V)(1.2))), ref _ic90[324]);
SetC(RD_8, "SET26", Lit(ref _sh[247], _ln[247], Lit(ref _sh[220], _ln[220], ((V)("abc26")), ((V)("Chunky beech toy blocks with painted borders and embossed letters, numbers, stars and hearts on every face, a little chipped from play. Four stacked in a wobbly tower and two loose ones on the floor."))), Lit(ref _sh[227], _ln[227], ((V)("papasan26")), Arr(Lit(ref _sh[221], _ln[221], ((V)("Blush Velvet")), ((V)("#d98c95"))), Lit(ref _sh[222], _ln[222], ((V)("Mustard Velvet")), ((V)("#c99a2e"))), Lit(ref _sh[223], _ln[223], ((V)("Emerald Velvet")), ((V)("#1f6a4c"))), Lit(ref _sh[224], _ln[224], ((V)("Navy Velvet")), ((V)("#2b3f7a"))), Lit(ref _sh[225], _ln[225], ((V)("Rust Velvet")), ((V)("#a8492b"))), Lit(ref _sh[226], _ln[226], ((V)("Ivory Boucl\u00e9")), ((V)("#ece5d6")))), ((V)("A papasan on a black and brass swivel base: the woven rattan bowl tilts back so its high back holds you, with binding bands and a wrapped rim. A deep round velvet cushion with pleats running into buttons and a piped edge, a plump channelled head pillow against the back and a gold tassel on the rim."))), Lit(ref _sh[228], _ln[228], ((V)("alab26")), ((V)("A sculptural totem of six hand-carved alabaster pieces (a rough block, a soft disc, a sphere, a chiselled drum, a river pebble and an open bowl shade) on bronze spacers over a square bronze plinth. Amber and white veins wrap round every stone and the light glows from inside, breathing from stone to stone."))), Lit(ref _sh[236], _ln[236], ((V)("chester26V")), Arr(Lit(ref _sh[229], _ln[229], ((V)("Midnight Sapphire Velvet")), ((V)("#22306a"))), Lit(ref _sh[230], _ln[230], ((V)("Oxblood Velvet")), ((V)("#6a1c26"))), Lit(ref _sh[231], _ln[231], ((V)("Deep Emerald Velvet")), ((V)("#145c40"))), Lit(ref _sh[232], _ln[232], ((V)("Plum Velvet")), ((V)("#4e2052"))), Lit(ref _sh[233], _ln[233], ((V)("Old Gold Velvet")), ((V)("#b8862a"))), Lit(ref _sh[234], _ln[234], ((V)("Dusty Rose Velvet")), ((V)("#c98a8e"))), Lit(ref _sh[235], _ln[235], ((V)("Charcoal Velvet")), ((V)("#3a3a40")))), ((V)("A classic chesterfield in soft velvet with real deep buttoning across the back and inside both arms: buttons in a diamond grid, pleats folding between them and down to the seat. Rolled scroll arms, piped seat cushions, walnut bun feet on brass castors, two velvet pillows with tassels, a knit throw and an open paperback."))), Lit(ref _sh[237], _ln[237], ((V)("live26")), ((V)("A thick walnut slab with flowing grain, fine pores and ray flecks round two knots, a resin-filled crack held by bowties and a pale sapwood rim with bark, on brushed black steel frames. A turned bowl heaped with a red apple, an orange, a lemon, a green pear and two bananas, a latte and a book."))), Lit(ref _sh[238], _ln[238], ((V)("cube26"))), Lit(ref _sh[239], _ln[239], ((V)("arch26"))), Lit(ref _sh[240], _ln[240], ((V)("lib26"))), Lit(ref _sh[241], _ln[241], ((V)("arc26"))), Lit(ref _sh[242], _ln[242], ((V)("ikebana26"))), Lit(ref _sh[243], _ln[243], ((V)("A gilded rococo coffee table: an oval white marble top over a gold-leaf apron carved with C-scrolls and bead rows, on fluted cabriole legs. A cut-crystal carafe of water and two tumblers with ice and lemon on a gold tray, a vase of layered roses with buds, leaves and baby\u2019s breath, and a leather book with a gilt title."))), Lit(ref _sh[244], _ln[244], ((V)("liquid26")), ((V)("")), ((V)("A mirror-chrome console that looks poured: its legs flow up like liquid metal into the top, reflecting the room, with drips frozen under the edge. A dark glass vase with a dried branch and a chrome droplet on top."))), Lit(ref _sh[245], _ln[245], ((V)("chrono26")), ((V)("A black marble plinth with white veins and a brass inlay. On the left a navy enamel clock sphere with a white dial and ticking hands floats over a glowing magnetic pad, held in three brass armillary rings that circle it. On the right a real iron meteorite, pitted and rusty, with a polished cut face showing its silver crystal pattern, on a walnut stand."))), Lit(ref _sh[246], _ln[246], ((V)("terra26")))), ref _ic90[325]);
edit25_89 = GetC(RD_8, "edit", ref _ic90[326]);
SetC(RD_8, "edit", Fn((V _arrowThis3718, int _argc3711, V rows_3717, V _a3714, V _a3715, V _a3716, V[] _rest3712) => {
MC[] _mc3728 = _mc;
return InvokeC(Call(edit25_89, V.Undef, rows_3717), "map", ref _mc3728[281], Fn((V _arrowThis3726, int _argc3719, V r_3725, V _a3722, V _a3723, V _a3724, V[] _rest3720) => {
IC[] _ic3727 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET26", ref _ic3727[329]), GetC(r_3725, "id", ref _ic3727[330]))) ? Object_assign(NewObj(0).V, r_3725, GetK(GetC(RD_8, "SET26", ref _ic3727[327]), GetC(r_3725, "id", ref _ic3727[328]))) : r_3725);
}, 1, "", true));
}, 1, "", true), ref _ic90[331]);
SetC(RD_8, "PLUS26", ((V)(1D)), ref _ic90[332]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
