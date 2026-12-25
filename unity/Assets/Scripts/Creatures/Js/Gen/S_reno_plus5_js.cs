// reno-plus5.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus5_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;
        // yT (reno-plus5.js:40), called directly
        static double H634(double x_440) { return (57D - (((x_440 + 59D) * 8D) / 118D)); }
        // top (reno-plus5.js:78), called directly
        static double H707(double u_688) { return (-(57D - ((u_688 * 8D) / 118D))); }
        // bot (reno-plus5.js:78), called directly
        static double H708(double u_696) { return (-(37D - ((u_696 * 4D) / 118D))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("play", "");
RX1 = JsRegExp.Compile("(^|\\|)(on|play)$", "");
RX2 = JsRegExp.Compile("bill", "i");
RX3 = JsRegExp.Compile("[.@*+]", "");
_ic = NewIC(180);
_mc = NewMC(232);
_sh = new Shape[320];
_ln = new string[][] {
new string[] { "v", "kt" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "x", "z", "v", "a", "b" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "b" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "x", "z", "v", "a", "b" },
new string[] { "pinball5", "danceCab", "glowTable", "djBooth" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "n" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "shine" },
new string[] { "r", "shine" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "r", "a" },
new string[] { "a" },
new string[] { "a" },
new string[] { "r", "a" },
new string[] { "a" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "shine" },
new string[] { "shine" },
new string[] { "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "a" },
new string[] { "a" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "r", "a" },
new string[] { "r" },
new string[] { "r" },
new string[] { "a" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "o", "c" },
new string[] { "r", "a" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "op", "r" },
new string[] { "op", "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "a" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n", "shine", "rg" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "a" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "anim", "build" },
new string[] { "op", "k", "n", "shine" },
new string[] { "k", "n" },
new string[] { "n", "shine" },
new string[] { "anim", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "under", "back", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "k", "n", "shine" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "anim", "build" },
new string[] { "r" },
new string[] { "a" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "body", "gear" },
new string[] { "body", "gear" },
new string[] { "body", "gear" },
new string[] { "body", "gear" },
new string[] { "body", "gear" },
new string[] { "body", "gear" },
new string[] { "body", "gear" },
new string[] { "body", "gear" },
new string[] { "table", "plywood", "truss", "altar", "cyber", "ctrl", "vinyl", "quad" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "soft", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "op", "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "op" },
new string[] { "r" },
new string[] { "r", "a" },
new string[] { "a" },
new string[] { "a" },
new string[] { "a" },
new string[] { "a" },
new string[] { "a" },
new string[] { "a" },
new string[] { "defs", "under", "back", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n" },
new string[] { "rz", "n", "rg" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "a" },
new string[] { "a" },
new string[] { "a" },
new string[] { "defs", "front" },
new string[] { "x", "y", "v", "a", "b", "d" },
new string[] { "t", "style", "tint", "pts", "dir", "fl", "cf" },
new string[] { "spec", "play", "live", "note" },
new string[] { "spec", "play", "live", "note" },
new string[] { "spec", "play", "live", "modes", "modeLbl", "note" },
new string[] { "t", "style", "at", "dir" },
new string[] { "spec", "live", "fog", "note" },
new string[] { "t", "style", "at", "dir", "fl" },
new string[] { "spec", "live", "fog", "note" },
new string[] { "t", "style", "at", "dir", "fl", "tint" },
new string[] { "spec", "live", "fog", "note" },
new string[] { "t", "style", "at", "fl", "cf", "tint" },
new string[] { "spec", "live", "fog", "note" },
new string[] { "t", "style", "at", "fl", "tint" },
new string[] { "spec", "live", "fog", "note" },
new string[] { "t", "style", "at", "fl", "tint" },
new string[] { "spec", "live", "fog", "note" },
new string[] { "v" },
new string[] { "spec", "sx", "play", "live", "note" },
new string[] { "v" },
new string[] { "spec", "sx", "play", "live", "note" },
new string[] { "v" },
new string[] { "spec", "sx", "play", "live", "note" },
new string[] { "v" },
new string[] { "spec", "sx", "play", "live", "note" },
new string[] { "v" },
new string[] { "spec", "sx", "play", "live", "note" },
new string[] { "v" },
new string[] { "spec", "sx", "play", "live", "note" },
new string[] { "v" },
new string[] { "spec", "sx", "play", "live", "note" },
new string[] { "v" },
new string[] { "spec", "sx", "play", "live", "note" },
new string[] { "spec", "name", "live", "note" },
new string[] { "CLB-031", "CLB-051", "CLB-071", "CLB-010", "CLB-030", "CLB-050", "CLB-070", "CLB-090", "CLB-082", "CLB-015", "CLB-035", "CLB-055", "CLB-075", "CLB-095", "CLB-038", "CLB-058", "CLB-078", "MOV-011" }
};
Call(Named(boot_82 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic77 = _ic;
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
V prism_19 = default;
V prismZ_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V rep_24 = default;
V rng_25 = default;
V n4_26 = default;
V P2_27 = default;
V mtx_28 = default;
V plane_29 = default;
V planeH_30 = default;
V an_31 = default;
V atS_32 = default;
V BLUR_33 = default;
V bbOf_34 = default;
V mt_35 = default;
V wd_36 = default;
V cer_37 = default;
V pt_38 = default;
V N_39 = default;
V em_40 = default;
double PI_41 = 0;
V SA_42 = default;
V CA_43 = default;
V CH_44 = default;
V GOLD_45 = default;
V TI_46 = default;
V CG_47 = default;
V OB_48 = default;
V OB2_49 = default;
V B_50 = default;
V anK_51 = default;
V anD_52 = default;
V atK_53 = default;
V atL_54 = default;
V surf_55 = default;
V isPlay_56 = default;
V isOn_57 = default;
V modeOf_58 = default;
V kts_59 = default;
V pts_60 = default;
V G_61 = default;
V glowL_62 = default;
V polyD_63 = default;
V flash_64 = default;
V plen_65 = default;
V PL_66 = default;
V plOf_67 = default;
V plBB_68 = default;
V PAW_69 = default;
V pawS_70 = default;
V plume_71 = default;
V FGD_72 = default;
V DJV_73 = default;
V draw4_74 = default;
V DJN_75 = default;
V edit4_76 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic77[0]), "RenoDraw", ref _ic77[1]);
X_9 = GetC(GV("window", ref _ic77[2]), "House3D", ref _ic77[3]);
if (!(Truthy(((((RD_8 is var _t78 && !Truthy(_t78) ? _t78 : GetC(RD_8, "PLUS4", ref _ic77[4])) is var _t79 && !Truthy(_t79) ? _t79 : GetC(RD_8, "H3", ref _ic77[5])) is var _t80 && !Truthy(_t80) ? _t80 : X_9) is var _t81 && !Truthy(_t81) ? _t81 : GetC(X_9, "K", ref _ic77[6]))))) {
Call(GV("setTimeout", ref _ic77[7]), V.Undef, boot_82.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS5", ref _ic77[8]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic77[9]);
{ V _t83 = K_10;
if (_t83.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t83));
{ V _t84 = Get(_t83, "solid");
solid_11 = _t84; }
{ V _t85 = Get(_t83, "box");
box_12 = _t85; }
{ V _t86 = Get(_t83, "cyl");
cyl_13 = _t86; }
{ V _t87 = Get(_t83, "ball");
ball_14 = _t87; }
{ V _t88 = Get(_t83, "slab");
slab_15 = _t88; }
{ V _t89 = Get(_t83, "slabX");
slabX_16 = _t89; }
{ V _t90 = Get(_t83, "arcW");
arcW_17 = _t90; }
{ V _t91 = Get(_t83, "disc");
disc_18 = _t91; }
{ V _t92 = Get(_t83, "prism");
prism_19 = _t92; }
{ V _t93 = Get(_t83, "prismZ");
prismZ_20 = _t93; }
{ V _t94 = Get(_t83, "shade");
shade_21 = _t94; }
{ V _t95 = Get(_t83, "mix");
mix_22 = _t95; }
{ V _t96 = Get(_t83, "f1");
f1_23 = _t96; } }
{ V _t97 = GetC(RD_8, "H3", ref _ic77[10]);
if (_t97.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t97));
{ V _t98 = Get(_t97, "rep");
rep_24 = _t98; }
{ V _t99 = Get(_t97, "rng");
rng_25 = _t99; }
{ V _t100 = Get(_t97, "n4");
n4_26 = _t100; }
{ V _t101 = Get(_t97, "P2");
P2_27 = _t101; }
{ V _t102 = Get(_t97, "mtx");
mtx_28 = _t102; }
{ V _t103 = Get(_t97, "plane");
plane_29 = _t103; }
{ V _t104 = Get(_t97, "planeH");
planeH_30 = _t104; }
{ V _t105 = Get(_t97, "an");
an_31 = _t105; }
{ V _t106 = Get(_t97, "atS");
atS_32 = _t106; }
{ V _t107 = Get(_t97, "BLUR");
BLUR_33 = _t107; }
{ V _t108 = Get(_t97, "bbOf");
bbOf_34 = _t108; }
{ V _t109 = Get(_t97, "mt");
mt_35 = _t109; }
{ V _t110 = Get(_t97, "wd");
wd_36 = _t110; }
{ V _t111 = Get(_t97, "cer");
cer_37 = _t111; }
{ V _t112 = Get(_t97, "pt");
pt_38 = _t112; } }
N_39 = GetC(RD_8, "N", ref _ic77[11]);
em_40 = GetC(GetC(RD_8, "H", ref _ic77[12]), "em", ref _ic77[13]);
PI_41 = System.Math.PI;
SA_42 = GetC(X_9, "SA", ref _ic77[14]);
CA_43 = GetC(X_9, "CA", ref _ic77[15]);
CH_44 = ((V)("#d5dde2"));
GOLD_45 = ((V)("#e2b14a"));
TI_46 = ((V)("#b8bcc4"));
CG_47 = ((V)("#cdb48a"));
OB_48 = ((V)("#141318"));
OB2_49 = ((V)("#211f28"));
B_50 = Fn((V _arrowThis120, int _argc113, V b_119, V _a116, V _a117, V _a118, V[] _rest114) => {
return ((V)((Truthy(b_119) ? JsStrBuf.Begin().S(" begin=\"").V(Call(n4_26, V.Undef, b_119)).S("s\"").End() : "")));
}, 1, "", true);
anK_51 = Fn((V _arrowThis133, int _argc121, V a_127, V v_128, V d_129, V kt_130, V[] _rest122) => {
V b_131 = default;
V dis_132 = default;
b_131 = (_argc121 > 4 ? _rest122[0] : V.Undef);
dis_132 = (_argc121 > 5 ? _rest122[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_127).S("\" values=\"").V(v_128).S("\" keyTimes=\"").V(kt_130).S("\" dur=\"").V(Call(n4_26, V.Undef, d_129)).S("s\"").S((Truthy(dis_132) ? " calcMode=\"discrete\"" : "")).V(Call(B_50, V.Undef, b_131)).S(" repeatCount=\"indefinite\"/>").End()));
}, 6, "", true);
anD_52 = Fn((V _arrowThis144, int _argc134, V a_140, V v_141, V d_142, V b_143, V[] _rest135) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_140).S("\" values=\"").V(v_141).S("\" dur=\"").V(Call(n4_26, V.Undef, d_142)).S("s\" calcMode=\"discrete\"").V(Call(B_50, V.Undef, b_143)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
atK_53 = Fn((V _arrowThis156, int _argc145, V t_151, V v_152, V d_153, V kt_154, V[] _rest146) => {
V b_155 = default;
b_155 = (_argc145 > 4 ? _rest146[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_151).S("\" values=\"").V(v_152).S("\" keyTimes=\"").V(kt_154).S("\" dur=\"").V(Call(n4_26, V.Undef, d_153)).S("s\"").V(Call(B_50, V.Undef, b_155)).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
atL_54 = Fn((V _arrowThis167, int _argc157, V t_163, V v_164, V d_165, V b_166, V[] _rest158) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_163).S("\" values=\"").V(v_164).S("\" dur=\"").V(Call(n4_26, V.Undef, d_165)).S("s\"").V(Call(B_50, V.Undef, b_166)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
surf_55 = Fn((V _arrowThis178, int _argc168, V p_174, V O_175, V U_176, V V_177, V[] _rest169) => {
return Call(mtx_28, V.Undef, Call(p_174, V.Undef, GetI(O_175, 0), GetI(O_175, 1), GetI(O_175, 2)), Call(p_174, V.Undef, Add(GetI(O_175, 0), GetI(U_176, 0)), Add(GetI(O_175, 1), GetI(U_176, 1)), Add(GetI(O_175, 2), GetI(U_176, 2))), Call(p_174, V.Undef, Add(GetI(O_175, 0), GetI(V_177, 0)), Add(GetI(O_175, 1), GetI(V_177, 1)), Add(GetI(O_175, 2), GetI(V_177, 2))));
}, 4, "", true);
isPlay_56 = Fn((V _arrowThis186, int _argc179, V S_185, V _a182, V _a183, V _a184, V[] _rest180) => {
MC[] _mc189 = _mc;
IC[] _ic187 = _ic;
return InvokeC(NewRegExp(RX0, "play", ""), "test", ref _mc189[0], (GetC(S_185, "st", ref _ic187[16]) is var _t188 && Truthy(_t188) ? _t188 : ((V)(""))));
}, 1, "", true);
isOn_57 = Fn((V _arrowThis197, int _argc190, V S_196, V _a193, V _a194, V _a195, V[] _rest191) => {
MC[] _mc200 = _mc;
IC[] _ic198 = _ic;
return InvokeC(NewRegExp(RX1, "(^|\\|)(on|play)$", ""), "test", ref _mc200[1], (GetC(S_196, "st", ref _ic198[17]) is var _t199 && Truthy(_t199) ? _t199 : ((V)(""))));
}, 1, "", true);
modeOf_58 = Fn((V _arrowThis208, int _argc201, V S_207, V _a204, V _a205, V _a206, V[] _rest202) => {
MC[] _mc211 = _mc;
IC[] _ic209 = _ic;
return GetI(InvokeC((GetC(S_207, "st", ref _ic209[18]) is var _t210 && Truthy(_t210) ? _t210 : ((V)(""))), "split", ref _mc211[2], ((V)("|"))), 0);
}, 1, "", true);
kts_59 = Fn((V _arrowThis219, int _argc212, V a_218, V _a215, V _a216, V _a217, V[] _rest213) => {
MC[] _mc220 = _mc;
return InvokeC(InvokeC(a_218, "map", ref _mc220[3], n4_26), "join", ref _mc220[4], ((V)(";")));
}, 1, "", true);
pts_60 = Fn((V _arrowThis228, int _argc221, V a_227, V _a224, V _a225, V _a226, V[] _rest222) => {
MC[] _mc237 = _mc;
return InvokeC(InvokeC(a_227, "map", ref _mc237[5], Fn((V _arrowThis236, int _argc229, V q_235, V _a232, V _a233, V _a234, V[] _rest230) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_235, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_235, 1))).End()));
}, 1, "", true)), "join", ref _mc237[6], ((V)(";")));
}, 1, "", true);
G_61 = Fn((V _arrowThis247, int _argc238, V id_244, V stops_245, V o_246, V _a243, V[] _rest239) => {
MC[] _mc259 = _mc;
IC[] _ic248 = _ic;
return ((V)(JsStrBuf.Begin().S("<").S((Truthy((o_246 is var _t249 && !Truthy(_t249) ? _t249 : GetC(o_246, "r", ref _ic248[19]))) ? "radialGradient" : "linearGradient")).S(" id=\"").V(id_244).S("\"").S((Truthy((o_246 is var _t250 && !Truthy(_t250) ? _t250 : GetC(o_246, "a", ref _ic248[21]))) ? JsStrBuf.Begin().S(" ").V(GetC(o_246, "a", ref _ic248[20])).End() : "")).S(">").V(InvokeC(InvokeC(stops_245, "map", ref _mc259[7], Fn((V _arrowThis258, int _argc251, V s_257, V _a254, V _a255, V _a256, V[] _rest252) => {
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(GetI(s_257, 0)).S("\" stop-color=\"").V(GetI(s_257, 1)).S("\"").S((!GetI(s_257, 2).IsNullish ? JsStrBuf.Begin().S(" stop-opacity=\"").V(GetI(s_257, 2)).S("\"").End() : "")).S("/>").End()));
}, 1, "", true)), "join", ref _mc259[8], ((V)("")))).S("</").S((Truthy((o_246 is var _t260 && !Truthy(_t260) ? _t260 : GetC(o_246, "r", ref _ic248[22]))) ? "radialGradient" : "linearGradient")).S(">").End()));
}, 3, "", true);
glowL_62 = Fn((V _arrowThis271, int _argc261, V d_267, V c_268, V w_269, V f_270, V[] _rest262) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_267).S("\" fill=\"none\" stroke=\"").V(c_268).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_269) * 4.2))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.14\"/><path d=\"").V(d_267).S("\" fill=\"none\" stroke=\"").V(c_268).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_269) * 2.6))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.26\"/><path d=\"").V(d_267).S("\" fill=\"none\" stroke=\"").V(c_268).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, w_269)).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"").V(d_267).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_269) * 0.35))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.85\"/>").End()));
}, 4, "", true);
polyD_63 = Fn((V _arrowThis279, int _argc272, V a_278, V _a275, V _a276, V _a277, V[] _rest273) => {
MC[] _mc280 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(a_278, "map", ref _mc280[9], P2_27), "join", ref _mc280[10], ((V)("L")))).End()));
}, 1, "", true);
flash_64 = Fn((V _arrowThis291, int _argc281, V fs_287, V lo_288, V hi_289, V w_290, V[] _rest282) => {
MC[] _mc314 = _mc;
V q_292 = default;
q_292 = Arr(Arr(((V)(0D)), lo_288));
InvokeC(InvokeC(InvokeC(fs_287, "slice", ref _mc314[12]), "sort", ref _mc314[13], Fn((V _arrowThis313, int _argc305, V a_311, V b_312, V _a309, V _a310, V[] _rest306) => {
return ((V)((ToNum(a_311) - ToNum(b_312))));
}, 2, "", true)), "forEach", ref _mc314[14], Fn((V _arrowThis300, int _argc293, V f_299, V _a296, V _a297, V _a298, V[] _rest294) => {
MC[] _mc304 = _mc;
double a_301 = 0;
double b_302 = 0;
double c_303 = 0;
a_301 = Max(ToNum(Add(GetI(GetIdx(q_292, (ToNum(GetLen(q_292)) - 1D)), 0), ((V)(0.002)))), (ToNum(f_299) - 0.003));
b_302 = (a_301 + 0.003);
c_303 = Min(0.998, ToNum(Add(((V)(b_302)), w_290)));
if ((c_303 <= (b_302 + 0.001))) {
return default;
}
InvokeC(q_292, "push", ref _mc304[11], Arr(((V)(a_301)), lo_288), Arr(((V)(b_302)), hi_289), Arr(((V)(c_303)), lo_288));
return default;
}, 1, "", true));
PushC(q_292, ref _mc314[15], Arr(((V)(1D)), lo_288));
return Lit(ref _sh[0], _ln[0], InvokeC(InvokeC(q_292, "map", ref _mc314[16], Fn((V _arrowThis322, int _argc315, V x_321, V _a318, V _a319, V _a320, V[] _rest316) => {
return GetI(x_321, 1);
}, 1, "", true)), "join", ref _mc314[17], ((V)(";"))), InvokeC(InvokeC(q_292, "map", ref _mc314[18], Fn((V _arrowThis330, int _argc323, V x_329, V _a326, V _a327, V _a328, V[] _rest324) => {
return Call(n4_26, V.Undef, GetI(x_329, 0));
}, 1, "", true)), "join", ref _mc314[19], ((V)(";"))));
return default;
}, 4, "", true);
plen_65 = Fn((V _arrowThis338, int _argc331, V P_337, V _a334, V _a335, V _a336, V[] _rest332) => {
MC[] _mc342 = _mc;
V L_339 = default;
L_339 = Arr(((V)(0D)));
{
double i_340 = 0;
i_340 = 1D;
while (true) {
if (!(Lt(((V)(i_340)), GetLen(P_337)))) break;
PushC(L_339, ref _mc342[20], Add(GetIdx(L_339, (i_340 - 1D)), ((V)(Hypot((ToNum(GetI(GetIdx(P_337, i_340), 0)) - ToNum(GetI(GetIdx(P_337, (i_340 - 1D)), 0))), (ToNum(GetI(GetIdx(P_337, i_340), 1)) - ToNum(GetI(GetIdx(P_337, (i_340 - 1D)), 1))))))));
i_340++;
}
}
return InvokeC(L_339, "map", ref _mc342[21], Fn((V _arrowThis350, int _argc343, V l_349, V _a346, V _a347, V _a348, V[] _rest344) => {
return ((V)((ToNum(l_349) / ToNum(GetIdx(L_339, (ToNum(GetLen(L_339)) - 1D))))));
}, 1, "", true));
return default;
}, 1, "", true);
PL_66 = Lit(ref _sh[9], _ln[9], Arr(Lit(ref _sh[1], _ln[1], ((V)(88D)), ((V)(2D)), ((V)("left")), ((V)("pin")))), Arr(Lit(ref _sh[2], _ln[2], ((V)((-42D))), ((V)(62D)), ((V)("back")), ((V)("dance"))), Lit(ref _sh[3], _ln[3], ((V)(42D)), ((V)(62D)), ((V)("back")), ((V)("dance")), ((V)(0.5)))), FnTup((V _arrowThis358, int _argc351, V st_357, V _a354, V _a355, V _a356, V[] _rest352) => {
MC[] _mc359 = _mc;
return (Truthy(InvokeC(NewRegExp(RX2, "bill", "i"), "test", ref _mc359[22], st_357)) ? new Tup(Lit(ref _sh[4], _ln[4], ((V)((-106D))), ((V)((-2D))), ((V)("right")), ((V)("watch")), ((V)(1D))), Lit(ref _sh[5], _ln[5], ((V)(106D)), ((V)(4D)), ((V)("left")), ((V)("pool")))) : new Tup(Lit(ref _sh[6], _ln[6], ((V)((-106D))), ((V)((-2D))), ((V)("right")), ((V)("hockey")), ((V)(1D))), Lit(ref _sh[7], _ln[7], ((V)(106D)), ((V)(4D)), ((V)("left")), ((V)("hockey")), ((V)(0.5)))));
}, 1, "glowTable", true), Arr(Lit(ref _sh[8], _ln[8], ((V)(0D)), ((V)((-44D))), ((V)("front")), ((V)("dj")), ((V)(1D)))));
plOf_67 = Fn((V _arrowThis368, int _argc360, V k_366, V st_367, V _a364, V _a365, V[] _rest361) => {
V L_369 = default;
L_369 = GetK(PL_66, k_366);
return (string.Equals(Typeof(L_369), "function") ? Call(L_369, V.Undef, (st_367 is var _t370 && Truthy(_t370) ? _t370 : ((V)("")))) : L_369);
return default;
}, 2, "", true);
plBB_68 = Fn((V _arrowThis379, int _argc371, V p_377, V L_378, V _a375, V _a376, V[] _rest372) => {
MC[] _mc390 = _mc;
return InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(L_378, "map", ref _mc390[23], FnTup((V _arrowThis387, int _argc380, V o_386, V _a383, V _a384, V _a385, V[] _rest381) => {
IC[] _ic389 = _ic;
Tup q_388 = default;
q_388 = CallT(p_377, V.Undef, GetC(o_386, "x", ref _ic389[23]), ((V)(0D)), GetC(o_386, "z", ref _ic389[24]));
return new Tup(Arr(((V)((ToNum(q_388.Get(0)) - 40D))), ((V)((ToNum(q_388.Get(1)) - 74D)))), Arr(Add(q_388.Get(0), ((V)(40D))), Add(q_388.Get(1), ((V)(6D)))));
return default;
}, 1, "", true))).V);
}, 2, "", true);
PAW_69 = ((V)("<radialGradient id=\"pwG\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffd9a8\"/><stop offset=\"0.55\" stop-color=\"#eba45e\"/><stop offset=\"1\" stop-color=\"#b8692c\"/></radialGradient>"));
pawS_70 = Fn((V _arrowThis398, int _argc391, V k_397, V _a394, V _a395, V _a396, V[] _rest392) => {
MC[] _mc411 = _mc;
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_397)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((5.8 * ToNum(k_397)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_397)))))).S("\" fill=\"#000000\" opacity=\"0.2\"/><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((5.4 * ToNum(k_397)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((4.2 * ToNum(k_397)))))).S("\" fill=\"url(#pwG)\" stroke=\"#a35a24\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_397)))))).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-3.1))), ((V)((-2.7)))), Arr(((V)(0D)), ((V)((-3.5)))), Arr(((V)(3.1)), ((V)((-2.7))))), "map", ref _mc411[24], Fn((V _arrowThis410, int _argc399, V _a401, V _a402, V _a403, V _a404, V[] _rest400) => {
V x_407 = default;
V y_409 = default;
{ V _t405 = ListOf(_a401);
{ V _t406 = GetIdx(_t405, 0D);
x_407 = _t406; }
{ V _t408 = GetIdx(_t405, 1D);
y_409 = _t408; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(x_407) * ToNum(k_397)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(y_409) * ToNum(k_397)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((1.55 * ToNum(k_397)))))).S("\" fill=\"url(#pwG)\" stroke=\"#a35a24\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.3 * ToNum(k_397)))))).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc411[25], ((V)("")))).S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-1.4) * ToNum(k_397)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-1.2) * ToNum(k_397)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_397)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(k_397)))))).S("\" fill=\"#ffffff\" opacity=\"0.45\"/>").End()));
}, 1, "", true);
SetC(N_39, "pinball5", Fn((V _arrowThis419, int _argc412, V S_418, V _a415, V _a416, V _a417, V[] _rest413) => {
IC[] _ic482 = _ic;
V play_420 = default;
V BODY_421 = default;
V TRIM_422 = default;
V NP_423 = default;
V NC_424 = default;
V NY_425 = default;
double TT_426 = 0;
V yT_427 = default;
V PF_428 = default;
V BUMP_429 = default;
V BALL_430 = default;
V FB_431 = default;
V D_432 = default;
V field_433 = default;
play_420 = Call(isPlay_56, V.Undef, S_418);
BODY_421 = ((V)("#1d1538"));
TRIM_422 = ((V)("#2e2452"));
NP_423 = ((V)("#ff4fb8"));
NC_424 = ((V)("#3ff0ff"));
NY_425 = ((V)("#ffe14f"));
TT_426 = 4.2;
yT_427 = Fn((V _arrowThis441, int _argc434, V x_440, V _a437, V _a438, V _a439, V[] _rest435) => {
return ((V)((57D - ((ToNum(Add(x_440, ((V)(59D)))) * 8D) / 118D))));
}, 1, "", true);
PF_428 = Fn((V _arrowThis449, int _argc442, V p_448, V _a445, V _a446, V _a447, V[] _rest443) => {
return Call(surf_55, V.Undef, p_448, Arr(((V)((-59D))), ((V)(57.3)), ((V)(0D))), Arr(((V)(1D)), ((V)(((-8D) / 118D))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
BUMP_429 = Arr(Arr(((V)(30D)), ((V)((-7D))), ((V)("#ff4f6a"))), Arr(((V)(30D)), ((V)(8D)), ((V)("#ffd84f"))), Arr(((V)(44D)), ((V)(0.5)), ((V)("#3fb8ff"))));
BALL_430 = Arr(Arr(((V)(105D)), ((V)((-4.2)))), Arr(((V)(64D)), ((V)((-13D)))), Arr(((V)(47D)), ((V)((-5.8)))), Arr(((V)(37D)), ((V)(0.6))), Arr(((V)(27D)), ((V)(13.4))), Arr(((V)(17D)), ((V)(3D))), Arr(((V)(36D)), ((V)(15.6))), Arr(((V)(79D)), ((V)(17.4))), Arr(((V)(99.5)), ((V)(6D))), Arr(((V)(58D)), ((V)(9D))), Arr(((V)(26D)), ((V)((-15.4)))), Arr(((V)(14D)), ((V)((-5D)))), Arr(((V)(33D)), ((V)(1.8))), Arr(((V)(74D)), ((V)((-17D)))), Arr(((V)(105D)), ((V)((-4.2)))));
FB_431 = Call(plen_65, V.Undef, BALL_430);
D_432 = Lit(ref _sh[10], _ln[10], ((V)(150D)), ((V)(64D)));
SetC(D_432, "build", Fn((V _arrowThis457, int _argc450, V P_456, V _a453, V _a454, V _a455, V[] _rest451) => {
MC[] _mc481 = _mc;
V o_458 = default;
o_458 = Arr();
InvokeC(Arr(Arr(((V)(50D)), ((V)(33.4))), Arr(((V)((-50D))), ((V)(37.4)))), "forEach", ref _mc481[28], Fn((V _arrowThis470, int _argc459, V _a461, V _a462, V _a463, V _a464, V[] _rest460) => {
MC[] _mc480 = _mc;
V x_467 = default;
V h_469 = default;
{ V _t465 = ListOf(_a461);
{ V _t466 = GetIdx(_t465, 0D);
x_467 = _t466; }
{ V _t468 = GetIdx(_t465, 1D);
h_469 = _t468; }
}
return InvokeC(Arr(((V)((-21D))), ((V)(21D))), "forEach", ref _mc480[27], Fn((V _arrowThis478, int _argc471, V z_477, V _a474, V _a475, V _a476, V[] _rest472) => {
MC[] _mc479 = _mc;
return InvokeC(o_458, "push", ref _mc479[26], Call(cyl_13, V.Undef, x_467, ((V)(0D)), z_477, ((V)(3.6)), ((V)(1.6)), ((V)("#26262c")), Call(mt_35, V.Undef, Lit(ref _sh[11], _ln[11], ((V)(12D))))), Call(cyl_13, V.Undef, x_467, ((V)(1.6)), z_477, ((V)(2D)), ((V)((ToNum(h_469) - 5.2))), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[12], _ln[12], ((V)(10D)), ((V)(1D))))), Call(box_12, V.Undef, x_467, ((V)((ToNum(h_469) - 3.8))), z_477, ((V)(6.4)), ((V)(4D)), ((V)(6.4)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[13], _ln[13], ((V)(1D)), ((V)(1D))))));
}, 1, "", true));
}, 1, "", true));
PushC(o_458, ref _mc481[29], Call(prismZ_20, V.Undef, ((V)((-25D))), ((V)(25D)), Arr(Arr(((V)(59D)), ((V)(33D))), Arr(((V)(59D)), ((V)(49D))), Arr(((V)((-59D))), ((V)(57D))), Arr(((V)((-59D))), ((V)(37D)))), BODY_421, Call(pt_38, V.Undef)));
InvokeC(o_458, "push", ref _mc481[30], Call(slabX_16, V.Undef, ((V)(59.5)), ((V)(34.5)), ((V)(0D)), ((V)(1.2)), ((V)(11D)), ((V)(24D)), ((V)("#2c2c34")), Call(mt_35, V.Undef, Lit(ref _sh[14], _ln[14], ((V)(1D))))), Call(slabX_16, V.Undef, ((V)(60.2)), ((V)(41.4)), ((V)((-5D))), ((V)(0.5)), ((V)(3D)), ((V)(2.2)), NY_425, Call(em_40, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(0.4))))), Call(slabX_16, V.Undef, ((V)(60.2)), ((V)(41.4)), ((V)(5D)), ((V)(0.5)), ((V)(3D)), ((V)(2.2)), NY_425, Call(em_40, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(0.4))))), Call(slabX_16, V.Undef, ((V)(60.2)), ((V)(36.4)), ((V)(0D)), ((V)(0.5)), ((V)(1.8)), ((V)(12D)), ((V)("#70758a")), Call(mt_35, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(0.4))))));
InvokeC(o_458, "push", ref _mc481[31], Call(solid_11, V.Undef, Lit(ref _sh[18], _ln[18], ((V)("x")), ((V)("el")), Arr(((V)((-17D))), ((V)(45.6))), ((V)(0.9)), ((V)(0.9)), ((V)(8D)), Arr(Arr(((V)(59D)), ((V)(0D))), Arr(((V)(64.5)), ((V)(0D)))), CH_44, ((V)("metal")), ((V)(1D)))), Call(ball_14, V.Undef, ((V)(66D)), ((V)(45.6)), ((V)((-17D))), ((V)(2.1)), ((V)("#e8343c")), Lit(ref _sh[19], _ln[19], ((V)(4D)), ((V)(10D)), ((V)(1D)))));
PushC(o_458, ref _mc481[32], Call(disc_18, V.Undef, ((V)(52D)), ((V)(43.2)), ((V)(25D)), ((V)(1.9)), ((V)(1.3)), NP_423, Call(em_40, V.Undef, Lit(ref _sh[20], _ln[20], ((V)(12D))))));
InvokeC(o_458, "push", ref _mc481[33], Call(box_12, V.Undef, ((V)((-55.6))), ((V)(55.4)), ((V)(0D)), ((V)(8D)), ((V)(3.4)), ((V)(48D)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[21], _ln[21], ((V)(1D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)((-56D))), ((V)(58.6)), ((V)(0D)), ((V)(10D)), ((V)(50D)), ((V)(54D)), BODY_421, Call(pt_38, V.Undef, Lit(ref _sh[22], _ln[22], ((V)(2D))))), Call(box_12, V.Undef, ((V)((-56D))), ((V)(108.6)), ((V)(0D)), ((V)(11.4)), ((V)(2.6)), ((V)(55.4)), TRIM_422, Call(mt_35, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(1D))))));
return o_458;
return default;
}, 1, "", true), ref _ic482[25]);
field_433 = Fn((V _arrowThis490, int _argc483, V p_489, V _a486, V _a487, V _a488, V[] _rest484) => {
MC[] _mc502 = _mc;
JsStrBuf f_491 = null;
V flip_492 = default;
f_491 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(PF_428, V.Undef, p_489)).S("\"><g clip-path=\"url(#pbClip)\">").End());
f_491.S("<rect x=\"8\" y=\"-23.4\" width=\"107.5\" height=\"46.8\" fill=\"url(#pbF)\"/><circle cx=\"62\" cy=\"0\" r=\"36\" fill=\"url(#pbGl)\"/>");
f_491.V(InvokeC(Call(rep_24, V.Undef, ((V)(12D)), Fn((V _arrowThis500, int _argc493, V i_499, V _a496, V _a497, V _a498, V[] _rest494) => {
double a_501 = 0;
a_501 = ((ToNum(i_499) * PI_41) / 6D);
return ((V)(JsStrBuf.Begin().S("<path d=\"M62 0L").V(Call(f1_23, V.Undef, ((V)((62D + (FdLibm.Cos((a_501 - 0.09)) * 60D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin((a_501 - 0.09)) * 60D))))).S("L").V(Call(f1_23, V.Undef, ((V)((62D + (FdLibm.Cos((a_501 + 0.09)) * 60D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin((a_501 + 0.09)) * 60D))))).S("Z\" fill=\"#ffffff\" opacity=\"0.06\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc502[34], ((V)(""))));
f_491.V(InvokeC(Call(rep_24, V.Undef, ((V)(26D)), Fn((V _arrowThis510, int _argc503, V i_509, V _a506, V _a507, V _a508, V[] _rest504) => {
V R2_511 = default;
R2_511 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("pbs").V(i_509).End())));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((10D + (ToNum(Call(R2_511, V.Undef)) * 100D)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-22D) + (ToNum(Call(R2_511, V.Undef)) * 44D)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.25 + (ToNum(Call(R2_511, V.Undef)) * 0.4)))))).S("\" fill=\"#ffffff\" opacity=\"0.6\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc502[35], ((V)("")))).S("</g>");
f_491.S("<path d=\"M40 -23 Q11 -23 11 0 Q11 23 40 23\" fill=\"none\" stroke=\"#d5dde2\" stroke-width=\"1.3\"/><path d=\"M24 -18.6H110\" stroke=\"#d5dde2\" stroke-width=\"1\"/>");
InvokeC(Arr(((V)((-10D))), ((V)((-2D))), ((V)(6D)), ((V)(14D))), "forEach", ref _mc502[36], Fn((V _arrowThis519, int _argc512, V b_518, V _a515, V _a516, V _a517, V[] _rest513) => {
return ((V)(f_491.S("<path d=\"M15 ").V(b_518).S("H23\" stroke=\"#d5dde2\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>").Str));
}, 1, "", true));
InvokeC(Arr(((V)((-6D))), ((V)(2D)), ((V)(10D))), "forEach", ref _mc502[37], Fn((V _arrowThis528, int _argc520, V b_526, V i_527, V _a524, V _a525, V[] _rest521) => {
return ((V)(f_491.S("<circle cx=\"19\" cy=\"").V(b_526).S("\" r=\"1.4\" fill=\"").V(NY_425).S("\">").V(Call(anD_52, V.Undef, ((V)("opacity")), ((V)((SEqN(i_527, 0D) ? "1;0.25;0.25" : (SEqN(i_527, 1D) ? "0.25;1;0.25" : "0.25;0.25;1")))), ((V)((Truthy(play_420) ? 0.6 : 1.5))))).S("</circle>").Str));
}, 2, "", true));
Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis536, int _argc529, V i_535, V _a532, V _a533, V _a534, V[] _rest530) => {
MC[] _mc545 = _mc;
return ((V)(f_491.S("<path d=\"M").N((60D + (ToNum(i_535) * 6D))).S(" 0l4.2 -2.8v5.6Z\" fill=\"").V(GetK(Arr(NP_423, NC_424, NY_425, ((V)("#7dff6a"))), i_535)).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\">").V(Call(anD_52, V.Undef, ((V)("opacity")), InvokeC(Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis544, int _argc537, V j_543, V _a540, V _a541, V _a542, V[] _rest538) => {
return ((V)((SEqN(j_543, (3D - ToNum(i_535))) ? 1D : 0.22)));
}, 1, "", true)), "join", ref _mc545[38], ((V)(";"))), ((V)((Truthy(play_420) ? 0.5 : 1.4))))).S("</path>").Str));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(72D)), ((V)(12D))), Arr(((V)(72D)), ((V)((-12D))))), "forEach", ref _mc502[39], Fn((V _arrowThis558, int _argc546, V _a548, V i_552, V _a550, V _a551, V[] _rest547) => {
V a_555 = default;
V b_557 = default;
{ V _t553 = ListOf(_a548);
{ V _t554 = GetIdx(_t553, 0D);
a_555 = _t554; }
{ V _t556 = GetIdx(_t553, 1D);
b_557 = _t556; }
}
return ((V)(f_491.S("<path d=\"M").V(a_555).S(" ").N((ToNum(b_557) - 3D)).S("l0.9 2.1 2.2 0.2-1.7 1.4 0.6 2.2-2-1.2-2 1.2 0.6-2.2-1.7-1.4 2.2-0.2z\" fill=\"").V((Truthy(i_552) ? NC_424 : NP_423)).S("\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.1)), ((V)(((-ToNum(i_552)) * 0.5))))).S("</path>").Str));
}, 2, "", true));
InvokeC(BUMP_429, "forEach", ref _mc502[42], Fn((V _arrowThis573, int _argc559, V _a561, V j_565, V _a563, V _a564, V[] _rest560) => {
MC[] _mc593 = _mc;
IC[] _ic594 = _ic;
V hits_574 = default;
V F_575 = default;
V a_568 = default;
V b_570 = default;
V c_572 = default;
{ V _t566 = ListOf(_a561);
{ V _t567 = GetIdx(_t566, 0D);
a_568 = _t567; }
{ V _t569 = GetIdx(_t566, 1D);
b_570 = _t569; }
{ V _t571 = GetIdx(_t566, 2D);
c_572 = _t571; }
}
hits_574 = InvokeC(InvokeC(BALL_430, "map", ref _mc593[40], Fn((V _arrowThis592, int _argc584, V q_590, V i_591, V _a588, V _a589, V[] _rest585) => {
return ((Hypot((ToNum(GetI(q_590, 0)) - ToNum(a_568)), (ToNum(GetI(q_590, 1)) - ToNum(b_570))) < 9.5) ? GetK(FB_431, i_591) : ((V)((-1D))));
}, 2, "", true)), "filter", ref _mc593[41], Fn((V _arrowThis583, int _argc576, V x_582, V _a579, V _a580, V _a581, V[] _rest577) => {
return (GeN(x_582, 0D) ? V.True : V.False);
}, 1, "", true));
F_575 = Call(flash_64, V.Undef, hits_574, ((V)(0.15)), ((V)(1D)), ((V)(0.08)));
f_491.S("<circle cx=\"").V(a_568).S("\" cy=\"").V(b_570).S("\" r=\"7.4\" fill=\"").V(c_572).S("\" opacity=\"0.15\">").V((Truthy(play_420) ? Call(anK_51, V.Undef, ((V)("opacity")), GetC(F_575, "v", ref _ic594[26]), ((V)(TT_426)), GetC(F_575, "kt", ref _ic594[27])) : Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.1;0.35;0.1")), ((V)(1.6)), ((V)(((-ToNum(j_565)) * 0.5)))))).S("</circle>").S("<circle cx=\"").V(Add(a_568, ((V)(0.6)))).S("\" cy=\"").V(Add(b_570, ((V)(0.6)))).S("\" r=\"5\" fill=\"#000000\" opacity=\"0.35\"/><circle cx=\"").V(a_568).S("\" cy=\"").V(b_570).S("\" r=\"4.7\" fill=\"#f2f2f6\" stroke=\"#8a8fa0\" stroke-width=\"0.4\"/><circle cx=\"").V(a_568).S("\" cy=\"").V(b_570).S("\" r=\"3.4\" fill=\"").V(c_572).S("\" stroke=\"").V(Call(shade_21, V.Undef, c_572, ((V)(0.6)))).S("\" stroke-width=\"0.4\"/><circle cx=\"").N((ToNum(a_568) - 1D)).S("\" cy=\"").N((ToNum(b_570) - 1D)).S("\" r=\"1.1\" fill=\"#ffffff\" opacity=\"0.75\"/>");
return default;
}, 2, "", true));
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _mc502[43], Fn((V _arrowThis602, int _argc595, V sg_601, V _a598, V _a599, V _a600, V[] _rest596) => {
f_491.S("<path d=\"M80 ").N((19.5 * ToNum(sg_601))).S("L94 ").N((13D * ToNum(sg_601))).S("L82 ").N((13.4 * ToNum(sg_601))).S("Z\" fill=\"").V((GtN(sg_601, 0D) ? NP_423 : NC_424)).S("\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linejoin=\"round\"/><path d=\"M84 ").N((GtN(sg_601, 0D) ? 22D : (-18D))).S("L96.6 ").N((16.4 * ToNum(sg_601))).S("\" stroke=\"#d5dde2\" stroke-width=\"1.1\" stroke-linecap=\"round\"/>");
return default;
}, 1, "", true));
f_491.S("<path d=\"M108 -18.6H115.5V23.4H108Z\" fill=\"#241a48\"/><path d=\"M108 -18.6V-6L103 -2.6M108 23.4V8L103 4.4\" fill=\"none\" stroke=\"#d5dde2\" stroke-width=\"0.8\"/>");
flip_492 = Fn((V _arrowThis614, int _argc603, V px_609, V pz_610, V rest_611, V up_612, V[] _rest604) => {
IC[] _ic616 = _ic;
V F_615 = default;
V fs_613 = default;
fs_613 = (_argc603 > 4 ? _rest604[0] : V.Undef);
F_615 = Call(flash_64, V.Undef, fs_613, rest_611, up_612, ((V)(0.06)));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(px_609).S(" ").V(pz_610).S(")\"><g transform=\"rotate(").V(rest_611).S(")\">").S((Truthy(play_420) ? JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"").V(GetC(F_615, "v", ref _ic616[28])).S("\" keyTimes=\"").V(GetC(F_615, "kt", ref _ic616[29])).S("\" dur=\"").N(TT_426).S("s\" repeatCount=\"indefinite\"/>").End() : "")).S("<path d=\"M0.4 -1.9A2.3 2.3 0 0 0 0.4 2.7L12 1.7A1.1 1.1 0 0 0 12 -0.5Z\" fill=\"#000000\" opacity=\"0.3\"/><path d=\"M0 -2.3A2.3 2.3 0 0 0 0 2.3L11.6 1.1A1.1 1.1 0 0 0 11.6 -1.1Z\" fill=\"#f6f6f2\" stroke=\"").V(NP_423).S("\" stroke-width=\"0.7\"/><circle r=\"0.9\" fill=\"#c9ccd6\"/></g></g>").End()));
return default;
}, 5, "", true);
f_491.V(Add(Call(flip_492, V.Undef, ((V)(96D)), ((V)(15D)), ((V)((-51D))), ((V)((-93D))), Arr(GetI(FB_431, 8))), Call(flip_492, V.Undef, ((V)(96D)), ((V)((-15D))), ((V)(51D)), ((V)(93D)), Arr(((V)(0.001))))));
f_491.S((Truthy(play_420) ? JsStrBuf.Begin().S("<circle r=\"1.9\" fill=\"url(#pbBl)\" stroke=\"#6a6f80\" stroke-width=\"0.2\"><animateMotion dur=\"").N(TT_426).S("s\" repeatCount=\"indefinite\" path=\"").V(Call(polyD_63, V.Undef, BALL_430)).S("\"/></circle>").End() : "<circle cx=\"111.5\" cy=\"-21\" r=\"1.9\" fill=\"url(#pbBl)\" stroke=\"#6a6f80\" stroke-width=\"0.2\"/>"));
return ((V)(string.Concat(f_491.Str, "</g>")));
return default;
}, 1, "", true);
SetC(D_432, "layers", Arr(Lit(ref _sh[26], _ln[26], FnTup((V _arrowThis624, int _argc617, V P_623, V _a620, V _a621, V _a622, V[] _rest618) => {
V rl_625 = default;
rl_625 = Fn((V _arrowThis633, int _argc626, V z0_632, V _a629, V _a630, V _a631, V[] _rest627) => {
return Call(prismZ_20, V.Undef, z0_632, Add(z0_632, ((V)(2.6))), Arr(Arr(((V)(59.2)), ((V)(48.6))), Arr(((V)(59.2)), ((V)(51.4))), Arr(((V)((-51D))), ((V)((H634((-51D)) + 2.6)))), Arr(((V)((-51D))), ((V)((H634((-51D)) - 0.4))))), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(1D)))));
}, 1, "", true);
return new Tup(Call(rl_625, V.Undef, ((V)(22.8))), Call(rl_625, V.Undef, ((V)((-25.4)))), Call(box_12, V.Undef, ((V)(57D)), ((V)(48.4)), ((V)(0D)), ((V)(4.6)), ((V)(3.4)), ((V)(52.4)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(1.4)), ((V)(1D))))));
return default;
}, 1, "build", true), Fn((V _arrowThis643, int _argc635, V p_641, V s_642, V _a639, V _a640, V[] _rest636) => {
return Add(Call(field_433, V.Undef, p_641), s_642);
}, 2, "wrap", true))), ref _ic482[30]);
SetC(D_432, "fx", Fn((V _arrowThis651, int _argc644, V c_650, V _a647, V _a648, V _a649, V[] _rest645) => {
MC[] _mc718 = _mc;
IC[] _ic668 = _ic;
V p_652 = default;
V k_653 = default;
JsStrBuf f_654 = null;
V FF_655 = default;
double ZS_656 = 0;
V BGV_657 = default;
V SD_658 = default;
V top_659 = default;
V bot_660 = default;
V band_661 = default;
V BG_662 = default;
JsStrBuf bg_663 = null;
V dmd_664 = default;
Tup fl_665 = default;
V un_666 = default;
V defs_667 = default;
p_652 = GetC(c_650, "p", ref _ic668[31]);
k_653 = GetC(c_650, "k", ref _ic668[32]);
f_654 = new JsStrBuf("");
f_654.S("<g transform=\"").V(Call(PF_428, V.Undef, p_652)).S("\"><rect x=\"8\" y=\"-23\" width=\"107.5\" height=\"46\" fill=\"url(#pbGlass)\"/><path d=\"M14 -21L40 21\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"0.25\"/></g>");
FF_655 = Fn((V _arrowThis678, int _argc669, V O_675, V U_676, V V_677, V _a674, V[] _rest670) => {
Tup a_679 = default;
Tup b_680 = default;
Tup c2_681 = default;
a_679 = CallT(p_652, V.Undef, GetI(O_675, 0), GetI(O_675, 1), GetI(O_675, 2));
b_680 = CallT(p_652, V.Undef, Add(GetI(O_675, 0), GetI(U_676, 0)), Add(GetI(O_675, 1), GetI(U_676, 1)), Add(GetI(O_675, 2), GetI(U_676, 2)));
c2_681 = CallT(p_652, V.Undef, Add(GetI(O_675, 0), GetI(V_677, 0)), Add(GetI(O_675, 1), GetI(V_677, 1)), Add(GetI(O_675, 2), GetI(V_677, 2)));
return (((((ToNum(b_680.Get(0)) - ToNum(a_679.Get(0))) * (ToNum(c2_681.Get(1)) - ToNum(a_679.Get(1)))) - ((ToNum(b_680.Get(1)) - ToNum(a_679.Get(1))) * (ToNum(c2_681.Get(0)) - ToNum(a_679.Get(0))))) > 0D) ? V.True : V.False);
return default;
}, 3, "", true);
ZS_656 = (Truthy(Call(FF_655, V.Undef, Arr(((V)((-59D))), ((V)(0D)), ((V)(25.4))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))) ? 25.4 : (-25.4));
BGV_657 = Call(FF_655, V.Undef, Arr(((V)((-50.8))), ((V)(108.2)), ((V)(25.6))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
SetC(c_650, "pbZ", ((V)(ZS_656)), ref _ic668[33]);
SetC(c_650, "pbBG", BGV_657, ref _ic668[34]);
SD_658 = Call(surf_55, V.Undef, p_652, Arr(((V)((-59D))), ((V)(0D)), ((V)(ZS_656))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
top_659 = Fn((V _arrowThis689, int _argc682, V u_688, V _a685, V _a686, V _a687, V[] _rest683) => {
return ((V)((-(57D - ((ToNum(u_688) * 8D) / 118D)))));
}, 1, "", true);
bot_660 = Fn((V _arrowThis697, int _argc690, V u_696, V _a693, V _a694, V _a695, V[] _rest691) => {
return ((V)((-(37D - ((ToNum(u_696) * 4D) / 118D)))));
}, 1, "", true);
band_661 = Fn((V _arrowThis706, int _argc698, V a_704, V b_705, V _a702, V _a703, V[] _rest699) => {
return ((V)(JsStrBuf.Begin().S("M0 ").V(Call(f1_23, V.Undef, Add(((V)(H707(0D))), a_704))).S("L118 ").V(Call(f1_23, V.Undef, Add(((V)(H707(118D))), a_704))).S("L118 ").V(Call(f1_23, V.Undef, Add(((V)(H707(118D))), b_705))).S("L0 ").V(Call(f1_23, V.Undef, Add(((V)(H707(0D))), b_705))).S("Z").End()));
}, 2, "", true);
f_654.S("<g transform=\"").V(SD_658).S("\"><path d=\"").V(Call(band_661, V.Undef, ((V)(2.6)), ((V)(5.4)))).S("\" fill=\"").V(NP_423).S("\">").V((Truthy(play_420) ? Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.55;1")), ((V)(0.8))) : ((V)("")))).S("</path><path d=\"").V(Call(band_661, V.Undef, ((V)(6.6)), ((V)(7.8)))).S("\" fill=\"").V(NC_424).S("\">").V((Truthy(play_420) ? Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.55")), ((V)(0.8))) : ((V)("")))).S("</path>").S("<path d=\"M28 -48l2.4 5.6 6 0.5-4.6 3.9 1.4 5.9-5.2-3.2-5.2 3.2 1.4-5.9-4.6-3.9 6-0.5z\" fill=\"").V(NY_425).S("\" stroke=\"#ffffff\" stroke-width=\"0.5\"/><path d=\"M60 -46l-6 7h4l-3 6 8-8h-4l3-5z\" fill=\"").V(NC_424).S("\"/><circle cx=\"84\" cy=\"-43\" r=\"1.3\" fill=\"#ffffff\" opacity=\"0.7\"/><circle cx=\"96\" cy=\"-40\" r=\"0.9\" fill=\"#ffffff\" opacity=\"0.6\"/>").S("<path d=\"M0 ").V(Call(f1_23, V.Undef, ((V)(H707(0D))))).S("L118 ").V(Call(f1_23, V.Undef, ((V)(H707(118D))))).S("L118 ").V(Call(f1_23, V.Undef, ((V)(H708(118D))))).S("L0 ").V(Call(f1_23, V.Undef, ((V)(H708(0D))))).S("Z\" fill=\"url(#pbSide)\"/></g>");
BG_662 = Call(surf_55, V.Undef, p_652, Arr(((V)((-50.8))), ((V)(108.2)), ((V)(25.6))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
bg_663 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"1.5\" y=\"1.5\" width=\"48.2\" height=\"32\" rx=\"1.5\" fill=\"url(#pbBG)\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(18D)), Fn((V _arrowThis716, int _argc709, V i_715, V _a712, V _a713, V _a714, V[] _rest710) => {
V R2_717 = default;
R2_717 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("bgs").V(i_715).End())));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((3D + (ToNum(Call(R2_717, V.Undef)) * 45D)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((3D + (ToNum(Call(R2_717, V.Undef)) * 28D)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.2 + (ToNum(Call(R2_717, V.Undef)) * 0.4)))))).S("\" fill=\"#ffffff\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), Call(n4_26, V.Undef, ((V)((1D + (ToNum(Call(R2_717, V.Undef)) * 2D))))), ((V)(((-ToNum(Call(R2_717, V.Undef))) * 2D))))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _mc718[44], ((V)("")))).End());
bg_663.S("<circle cx=\"39\" cy=\"10\" r=\"5.6\" fill=\"url(#pbPl)\"/><ellipse cx=\"39\" cy=\"10.6\" rx=\"9\" ry=\"2\" fill=\"none\" stroke=\"").V(NY_425).S("\" stroke-width=\"0.7\" transform=\"rotate(-14 39 10.6)\"/><path d=\"M9 6l-3 6h3l-2 5 6-7h-3l2-4z\" fill=\"").V(NY_425).S("\"/>");
bg_663.S("<text x=\"25.6\" y=\"25.4\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"8.2\" fill=\"").V(NP_423).S("\" filter=\"url(#pbBl2)\" opacity=\"0.9\">STAR BALL").V((Truthy(play_420) ? Call(anD_52, V.Undef, ((V)("opacity")), ((V)("0.9;0.4")), ((V)(0.5))) : ((V)("")))).S("</text><text x=\"25.6\" y=\"25.4\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"8.2\" fill=\"#ffffff\" stroke=\"").V(NP_423).S("\" stroke-width=\"0.45\">STAR BALL</text>");
bg_663.S("<rect x=\"5\" y=\"36\" width=\"41.4\" height=\"10.6\" rx=\"0.8\" fill=\"#140900\" stroke=\"#3a2a10\" stroke-width=\"0.5\"/>");
dmd_664 = Fn((V _arrowThis727, int _argc719, V t_725, V op_726, V _a723, V _a724, V[] _rest720) => {
return ((V)(JsStrBuf.Begin().S("<text x=\"25.7\" y=\"43.6\" text-anchor=\"middle\" font-family=\"Courier New, monospace\" font-weight=\"700\" font-size=\"5.4\" fill=\"#ff9a2e\" opacity=\"").V(op_726).S("\">").V(t_725).End()));
}, 2, "", true);
if (Truthy(play_420)) {
V SC_728 = default;
V nS_729 = default;
SC_728 = Arr(((V)("1,284,500")), ((V)("1,302,750")), ((V)("1,327,000")), ((V)("1,358,250")), ((V)("JACKPOT!")));
nS_729 = GetLen(SC_728);
InvokeC(SC_728, "forEach", ref _mc718[46], Fn((V _arrowThis738, int _argc730, V t_736, V i_737, V _a734, V _a735, V[] _rest731) => {
MC[] _mc747 = _mc;
return ((V)(bg_663.V(Add(Call(dmd_664, V.Undef, t_736, ((V)((Truthy(i_737) ? 0D : 1D)))), Call(anD_52, V.Undef, ((V)("opacity")), InvokeC(Call(rep_24, V.Undef, nS_729, Fn((V _arrowThis746, int _argc739, V j_745, V _a742, V _a743, V _a744, V[] _rest740) => {
return ((V)((SEq(j_745, i_737) ? 1D : 0D)));
}, 1, "", true)), "join", ref _mc747[45], ((V)(";"))), ((V)((ToNum(nS_729) * 0.84)))))).S("</text>").Str));
}, 2, "", true));
} else {
InvokeC(Arr(((V)("PRESS START")), ((V)("HI 9,870,120"))), "forEach", ref _mc718[47], Fn((V _arrowThis756, int _argc748, V t_754, V i_755, V _a752, V _a753, V[] _rest749) => {
return ((V)(bg_663.V(Add(Call(dmd_664, V.Undef, t_754, ((V)((Truthy(i_755) ? 0D : 1D)))), Call(anD_52, V.Undef, ((V)("opacity")), ((V)((Truthy(i_755) ? "0;1" : "1;0"))), ((V)(3.2))))).S("</text>").Str));
}, 2, "", true));
}
bg_663.S("<rect x=\"5\" y=\"36\" width=\"41.4\" height=\"10.6\" fill=\"url(#pbDot)\"/>");
if (Truthy(BGV_657)) {
f_654.S("<g transform=\"").V(BG_662).S("\">").S(bg_663.Str).S("<rect x=\"1.5\" y=\"1.5\" width=\"48.2\" height=\"32\" rx=\"1.5\" fill=\"url(#pbGlass)\"/></g>");
}
InvokeC(Arr(((V)((-27.4))), ((V)(27.4))), "forEach", ref _mc718[48], Fn((V _arrowThis765, int _argc757, V z_763, V i_764, V _a761, V _a762, V[] _rest758) => {
V a_766 = default;
V b_767 = default;
a_766 = Call(p_652, V.Undef, ((V)((-51D))), ((V)(59D)), z_763);
b_767 = Call(p_652, V.Undef, ((V)((-51D))), ((V)(108D)), z_763);
f_654.S("<g>").V((Truthy(play_420) ? Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.55;1")), ((V)(0.6)), ((V)(((-ToNum(i_764)) * 0.3)))) : ((V)("")))).V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, a_766)).S("L").V(Call(P2_27, V.Undef, b_767)).End())), (Truthy(i_764) ? NC_424 : NP_423), ((V)((1.1 * ToNum(k_653)))), ((V)("pbBl2")))).S("</g>");
return default;
}, 2, "", true));
{
V a_768 = default;
V b_769 = default;
a_768 = Call(p_652, V.Undef, ((V)((-51D))), ((V)(110.6)), ((V)((-27.4))));
b_769 = Call(p_652, V.Undef, ((V)((-51D))), ((V)(110.6)), ((V)(27.4)));
f_654.V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, a_768)).S("L").V(Call(P2_27, V.Undef, b_769)).End())), NY_425, ((V)((1D * ToNum(k_653)))), ((V)("pbBl2"))));
}
fl_665 = CallT(p_652, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_666 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_665.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_665.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((80D * ToNum(k_653)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((80D * ToNum(k_653)) * ToNum(SA_42)) * 0.55))))).S("\" fill=\"").V(NP_423).S("\" opacity=\"").N((Truthy(play_420) ? 0.24 : 0.12)).S("\" filter=\"url(#pbBl2)\">").V((Truthy(play_420) ? Call(an_31, V.Undef, ((V)("fill")), ((V)(JsStrBuf.Begin().V(NP_423).S(";").V(NC_424).S(";").V(NP_423).End())), ((V)(1.6))) : ((V)("")))).S("</ellipse>").End()));
defs_667 = ((V)(JsStrBuf.Begin().V(Add(PAW_69, Call(BLUR_33, V.Undef, ((V)("pbBl2")), ((V)(1.2))))).S("<clipPath id=\"pbClip\"><rect x=\"8\" y=\"-23.4\" width=\"107.5\" height=\"46.8\"/></clipPath>").V(Call(G_61, V.Undef, ((V)("pbF")), Arr(Arr(((V)(0D)), ((V)("#1a0f4a"))), Arr(((V)(0.55)), ((V)("#3a1678"))), Arr(((V)(1D)), ((V)("#121a52")))))).V(Call(G_61, V.Undef, ((V)("pbGl")), Arr(Arr(((V)(0D)), ((V)("#ff4fb8")), ((V)(0.45))), Arr(((V)(1D)), ((V)("#ff4fb8")), ((V)(0D)))), Lit(ref _sh[27], _ln[27], ((V)(1D))))).V(Call(G_61, V.Undef, ((V)("pbBl")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.5)), ((V)("#c9ccd6"))), Arr(((V)(1D)), ((V)("#5a5f70")))), Lit(ref _sh[28], _ln[28], ((V)(1D)), ((V)("cx=\"35%\" cy=\"30%\" r=\"70%\""))))).V(Call(G_61, V.Undef, ((V)("pbGlass")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.42)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.48)), ((V)("#ffffff")), ((V)(0.3))), Arr(((V)(0.56)), ((V)("#ffffff")), ((V)(0.05))), Arr(((V)(0.62)), ((V)("#ffffff")), ((V)(0.18))), Arr(((V)(0.68)), ((V)("#ffffff")), ((V)(0D)))), Lit(ref _sh[29], _ln[29], ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))))).V(Call(G_61, V.Undef, ((V)("pbBG")), Arr(Arr(((V)(0D)), ((V)("#2a0a5a"))), Arr(((V)(0.6)), ((V)("#8a1a8a"))), Arr(((V)(1D)), ((V)("#ff6a3c")))), Lit(ref _sh[30], _ln[30], ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))))).V(Call(G_61, V.Undef, ((V)("pbPl")), Arr(Arr(((V)(0D)), ((V)("#9fe8ff"))), Arr(((V)(1D)), ((V)("#2a5aa8")))), Lit(ref _sh[31], _ln[31], ((V)(1D)), ((V)("cx=\"35%\" cy=\"30%\" r=\"75%\""))))).V(Call(G_61, V.Undef, ((V)("pbSide")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.16))), Arr(((V)(0.4)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.25)))), Lit(ref _sh[32], _ln[32], ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))))).S("<pattern id=\"pbDot\" width=\"0.9\" height=\"0.9\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0H0.9V0.9\" fill=\"none\" stroke=\"#140900\" stroke-width=\"0.28\"/></pattern>").End()));
return Lit(ref _sh[33], _ln[33], defs_667, un_666, ((V)(f_654.Str)), Call(bbOf_34, V.Undef, InvokeC(Arr(Call(p_652, V.Undef, ((V)((-62D))), ((V)(113D)), ((V)((-28D)))), Call(p_652, V.Undef, ((V)((-62D))), ((V)(113D)), ((V)(28D))), Call(p_652, V.Undef, ((V)(66D)), ((V)(0D)), ((V)(26D))), Call(p_652, V.Undef, ((V)(66D)), ((V)(0D)), ((V)((-26D)))), Call(p_652, V.Undef, ((V)((-62D))), ((V)(0D)), ((V)(26D)))), "concat", ref _mc718[49], Call(plBB_68, V.Undef, p_652, GetC(PL_66, "pinball5", ref _ic668[35]))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic482[36]);
return D_432;
return default;
}, 1, "", true), ref _ic77[37]);
SetC(N_39, "danceCab", Fn((V _arrowThis777, int _argc770, V S_776, V _a773, V _a774, V _a775, V[] _rest771) => {
IC[] _ic839 = _ic;
V play_778 = default;
V BODY_779 = default;
V WING_780 = default;
V NC_781 = default;
V NP_782 = default;
V NY_783 = default;
double BEAT_784 = 0;
double CYC_785 = 0;
V CAB_786 = default;
V WG_787 = default;
V PADX_788 = default;
double PZ_789 = 0;
double CELL_790 = 0;
V DIRC_791 = default;
V ROT_792 = default;
V STEPS_793 = default;
V ARW_794 = default;
V CELLS_795 = default;
V D_796 = default;
play_778 = Call(isPlay_56, V.Undef, S_776);
BODY_779 = ((V)("#20232c"));
WING_780 = ((V)("#c9d0d8"));
NC_781 = ((V)("#3ff0ff"));
NP_782 = ((V)("#ff4fb8"));
NY_783 = ((V)("#ffe14f"));
BEAT_784 = 0.36;
CYC_785 = (BEAT_784 * 8D);
CAB_786 = Arr(Arr(((V)((-30D))), ((V)(0D))), Arr(((V)(12D)), ((V)(0D))), Arr(((V)(12D)), ((V)(50D))), Arr(((V)(0D)), ((V)(116D))), Arr(((V)(10D)), ((V)(122D))), Arr(((V)(10D)), ((V)(150D))), Arr(((V)((-30D))), ((V)(150D))));
WG_787 = Arr(Arr(((V)((-32D))), ((V)(0D))), Arr(((V)(16D)), ((V)(0D))), Arr(((V)(16D)), ((V)(52D))), Arr(((V)(4D)), ((V)(116D))), Arr(((V)(14D)), ((V)(121D))), Arr(((V)(14D)), ((V)(152D))), Arr(((V)((-32D))), ((V)(152D))));
PADX_788 = Arr(((V)((-42D))), ((V)(42D)));
PZ_789 = 62D;
CELL_790 = 22D;
DIRC_791 = Arr(((V)("#ff5fc8")), ((V)("#5fb0ff")), ((V)("#5fffb8")), ((V)("#ffd85f")));
ROT_792 = Arr(((V)((-90D))), ((V)(180D)), ((V)(0D)), ((V)(90D)));
STEPS_793 = Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(2D)), ((V)(1D)), ((V)(0D)), ((V)(3D))), Arr(((V)(3D)), ((V)(2D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(0D))));
ARW_794 = ((V)("M0 -2.8L2.8 0H1.2V2.8H-1.2V0H-2.8Z"));
CELLS_795 = Arr(Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(1D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(2D))), Arr(((V)(1D)), ((V)(0D)), ((V)(3D))));
D_796 = Lit(ref _sh[34], _ln[34], ((V)(176D)), ((V)(140D)));
SetC(D_796, "build", Fn((V _arrowThis804, int _argc797, V P_803, V _a800, V _a801, V _a802, V[] _rest798) => {
MC[] _mc820 = _mc;
V o_805 = default;
o_805 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(178D)), ((V)(5D)), ((V)(80D)), ((V)("#2a2c34")), Call(mt_35, V.Undef, Lit(ref _sh[35], _ln[35], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0.6)), ((V)(100.4)), ((V)(176D)), ((V)(3D)), ((V)(0.6)), NC_781, Call(em_40, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(0.3))))));
InvokeC(PADX_788, "forEach", ref _mc820[52], Fn((V _arrowThis813, int _argc806, V px_812, V _a809, V _a810, V _a811, V[] _rest807) => {
MC[] _mc814 = _mc;
PushC(o_805, ref _mc814[50], Call(box_12, V.Undef, px_812, ((V)(5D)), ((V)(PZ_789)), ((V)(72D)), ((V)(1D)), ((V)(72D)), ((V)("#8e96a0")), Call(mt_35, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(2D))))));
{
double i_815 = 0;
i_815 = (-1D);
while (true) {
if (!((i_815 <= 1D))) break;
{
double j_817 = 0;
j_817 = (-1D);
while (true) {
if (!((j_817 <= 1D))) break;
V arrow_819 = default;
arrow_819 = (!SEq(((i_815 == 0D) ? V.True : V.False), ((j_817 == 0D) ? V.True : V.False)) ? V.True : V.False);
PushC(o_805, ref _mc814[51], Call(box_12, V.Undef, Add(px_812, ((V)((i_815 * (CELL_790 + 1D))))), ((V)(6D)), ((V)((PZ_789 + (j_817 * (CELL_790 + 1D))))), ((V)(CELL_790)), ((V)(1.3)), ((V)(CELL_790)), ((V)((Truthy(arrow_819) ? "#1a2433" : "#b9c0c8"))), (Truthy(arrow_819) ? Call(cer_37, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(1.4)), ((V)(0.96)))) : Call(mt_35, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(1.4)), ((V)(1D)))))));
j_817++;
}
}
i_815++;
}
}
return default;
}, 1, "", true));
InvokeC(o_805, "push", ref _mc820[53], Call(prism_19, V.Undef, ((V)((-40D))), ((V)(40D)), CAB_786, BODY_779, Call(pt_38, V.Undef)), Call(prism_19, V.Undef, ((V)((-46D))), ((V)((-40D))), WG_787, WING_780, Call(mt_35, V.Undef, Lit(ref _sh[40], _ln[40], ((V)(1D))))), Call(prism_19, V.Undef, ((V)(40D)), ((V)(46D)), WG_787, WING_780, Call(mt_35, V.Undef, Lit(ref _sh[41], _ln[41], ((V)(1D))))));
InvokeC(Arr(((V)((-22D))), ((V)(22D))), "forEach", ref _mc820[55], Fn((V _arrowThis828, int _argc821, V x_827, V _a824, V _a825, V _a826, V[] _rest822) => {
MC[] _mc829 = _mc;
return InvokeC(o_805, "push", ref _mc829[54], Call(disc_18, V.Undef, x_827, ((V)(28D)), ((V)(12D)), ((V)(10D)), ((V)(1D)), ((V)("#121318")), Call(mt_35, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(20D))))), Call(disc_18, V.Undef, x_827, ((V)(28D)), ((V)(13D)), ((V)(7.4)), ((V)(0.8)), ((V)("#2a2c33")), Lit(ref _sh[43], _ln[43], ((V)(18D)))), Call(disc_18, V.Undef, x_827, ((V)(28D)), ((V)(13.8)), ((V)(2.6)), ((V)(0.8)), ((V)("#44474f")), Call(mt_35, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(12D))))));
}, 1, "", true));
Invoke(o_805, "push", Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(12.6)), ((V)(13D)), ((V)(14D)), ((V)(0.8)), ((V)("#3a3d48")), Call(mt_35, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(1D))))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(13.1)), ((V)(6D)), ((V)(1.6)), ((V)(0.4)), NY_783, Call(em_40, V.Undef, Lit(ref _sh[46], _ln[46], ((V)(0.4))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(47D)), ((V)(16D)), ((V)(80D)), ((V)(4D)), ((V)(10D)), ((V)("#2c2f3a")), Call(mt_35, V.Undef, Lit(ref _sh[47], _ln[47], ((V)(1.5))))), Call(cyl_13, V.Undef, ((V)((-30D))), ((V)(51D)), ((V)(16D)), ((V)(2.4)), ((V)(1.2)), NP_782, Call(em_40, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(12D))))), Call(cyl_13, V.Undef, ((V)(30D)), ((V)(51D)), ((V)(16D)), ((V)(2.4)), ((V)(1.2)), NC_781, Call(em_40, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(12D))))), Call(cyl_13, V.Undef, ((V)((-24D))), ((V)(51D)), ((V)(16D)), ((V)(1.6)), ((V)(1D)), ((V)("#f4f6f8")), Lit(ref _sh[50], _ln[50], ((V)(10D)))), Call(cyl_13, V.Undef, ((V)(24D)), ((V)(51D)), ((V)(16D)), ((V)(1.6)), ((V)(1D)), ((V)("#f4f6f8")), Lit(ref _sh[51], _ln[51], ((V)(10D)))));
PushC(o_805, ref _mc820[56], Call(slab_15, V.Undef, ((V)(0D)), ((V)(123D)), ((V)(10.3)), ((V)(76D)), ((V)(25D)), ((V)(0.6)), ((V)("#140a3a")), Lit(ref _sh[52], _ln[52], ((V)(1D)))));
InvokeC(Arr(((V)((-43D))), ((V)(43D))), "forEach", ref _mc820[58], Fn((V _arrowThis837, int _argc830, V x_836, V _a833, V _a834, V _a835, V[] _rest831) => {
MC[] _mc838 = _mc;
return InvokeC(o_805, "push", ref _mc838[57], Call(cyl_13, V.Undef, x_836, ((V)(152D)), ((V)((-8D))), ((V)(3.8)), ((V)(3D)), ((V)("#2a2c34")), Call(mt_35, V.Undef, Lit(ref _sh[53], _ln[53], ((V)(12D))))), Call(cyl_13, V.Undef, x_836, ((V)(155D)), ((V)((-8D))), ((V)(3D)), ((V)(22D)), ((V)("#f2f8ff")), Call(cer_37, V.Undef, Lit(ref _sh[54], _ln[54], ((V)(14D)), ((V)(0.5))))), Call(cyl_13, V.Undef, x_836, ((V)(177D)), ((V)((-8D))), ((V)(3.8)), ((V)(2.4)), ((V)("#2a2c34")), Call(mt_35, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(12D))))));
}, 1, "", true));
return o_805;
return default;
}, 1, "", true), ref _ic839[38]);
SetC(D_796, "fx", Fn((V _arrowThis847, int _argc840, V c_846, V _a843, V _a844, V _a845, V[] _rest841) => {
MC[] _mc868 = _mc;
IC[] _ic859 = _ic;
V p_848 = default;
V k_849 = default;
JsStrBuf f_850 = null;
JsStrBuf un_851 = null;
V SCR_852 = default;
JsStrBuf s_853 = null;
V MQ_854 = default;
JsStrBuf m_855 = null;
V bl_856 = default;
Tup fl_857 = default;
V defs_858 = default;
p_848 = GetC(c_846, "p", ref _ic859[39]);
k_849 = GetC(c_846, "k", ref _ic859[40]);
f_850 = new JsStrBuf("");
un_851 = JsStrBuf.Local("");
SCR_852 = Call(surf_55, V.Undef, p_848, Arr(((V)((-32D))), ((V)(112D)), ((V)(1.4))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-0.9839))), ((V)(0.1789))));
s_853 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"64\" height=\"57\" rx=\"1.5\" fill=\"url(#dcS)\"/><g transform=\"translate(32 30)\" opacity=\"0.22\"><g>").V(Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(16D)))).V(InvokeC(Call(rep_24, V.Undef, ((V)(8D)), Fn((V _arrowThis867, int _argc860, V i_866, V _a863, V _a864, V _a865, V[] _rest861) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos((((ToNum(i_866) * PI_41) / 4D) - 0.12)) * 50D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin((((ToNum(i_866) * PI_41) / 4D) - 0.12)) * 50D))))).S("L").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos((((ToNum(i_866) * PI_41) / 4D) + 0.12)) * 50D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin((((ToNum(i_866) * PI_41) / 4D) + 0.12)) * 50D))))).S("Z\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc868[59], ((V)("")))).S("</g></g>").End());
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _mc868[63], Fn((V _arrowThis876, int _argc869, V pl_875, V _a872, V _a873, V _a874, V[] _rest870) => {
MC[] _mc908 = _mc;
double x0_877 = 0;
x0_877 = (Truthy(pl_875) ? 39D : 7D);
s_853.S("<rect x=\"").N((x0_877 - 3.6)).S("\" y=\"4\" width=\"24.2\" height=\"52\" rx=\"1\" fill=\"#000000\" opacity=\"0.3\"/><rect x=\"").N((x0_877 - 3.4)).S("\" y=\"1.4\" width=\"24\" height=\"1.8\" rx=\"0.9\" fill=\"#2a2a40\"/><rect x=\"").N((x0_877 - 3.4)).S("\" y=\"1.4\" width=\"17\" height=\"1.8\" rx=\"0.9\" fill=\"url(#dcL)\">").V(Call(an_31, V.Undef, ((V)("width")), ((V)((Truthy(play_778) ? "15;21;18;23;15" : "12;14;12"))), ((V)((Truthy(play_778) ? 2.4 : 4D))))).S("</rect>");
Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis885, int _argc878, V d_884, V _a881, V _a882, V _a883, V[] _rest879) => {
MC[] _mc896 = _mc;
double lx_886 = 0;
V hit_887 = default;
lx_886 = (x0_877 + (ToNum(d_884) * 6D));
hit_887 = InvokeC(InvokeC(GetK(STEPS_793, pl_875), "map", ref _mc896[60], Fn((V _arrowThis895, int _argc888, V v_894, V _a891, V _a892, V _a893, V[] _rest889) => {
return ((V)((SEq(v_894, d_884) ? 1D : 0.18)));
}, 1, "", true)), "join", ref _mc896[61], ((V)(";")));
s_853.S("<g transform=\"translate(").N(lx_886).S(" 7) rotate(").V(GetK(ROT_792, d_884)).S(")\"><path d=\"").V(ARW_794).S("\" fill=\"none\" stroke=\"#c9d0e8\" stroke-width=\"0.6\"/><path d=\"").V(ARW_794).S("\" fill=\"").V(GetK(DIRC_791, d_884)).S("\" opacity=\"0.18\" transform=\"scale(1.25)\">").V(Call(anD_52, V.Undef, ((V)("opacity")), hit_887, ((V)(CYC_785)))).S("</path></g>");
return default;
}, 1, "", true));
InvokeC(GetK(STEPS_793, pl_875), "forEach", ref _mc908[62], Fn((V _arrowThis905, int _argc897, V d_903, V i_904, V _a901, V _a902, V[] _rest898) => {
double lx_906 = 0;
double b_907 = 0;
lx_906 = (x0_877 + (ToNum(d_903) * 6D));
b_907 = ((ToNum(i_904) * BEAT_784) - (CYC_785 / 2D));
s_853.S("<g transform=\"translate(").N(lx_906).S(" 56)\">").V(Call(atK_53, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().N(lx_906).S(" 56;").N(lx_906).S(" 7;").N(lx_906).S(" 7").End())), ((V)(CYC_785)), ((V)("0;0.5;1")), ((V)(b_907)))).V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("1;0")), ((V)(CYC_785)), ((V)("0;0.5")), ((V)(b_907)), ((V)(1D)))).S("<g transform=\"rotate(").V(GetK(ROT_792, d_903)).S(")\"><path d=\"").V(ARW_794).S("\" fill=\"").V(GetK(DIRC_791, d_903)).S("\" stroke=\"#ffffff\" stroke-width=\"0.4\" transform=\"scale(1.1)\"/></g></g>");
return default;
}, 2, "", true));
return default;
}, 1, "", true));
if (Truthy(play_778)) {
s_853.S("<text x=\"32\" y=\"33\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"6.4\" fill=\"#ffe14f\" stroke=\"#ff4fb8\" stroke-width=\"0.35\">PERFECT!!").V(Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.35")), ((V)(BEAT_784)))).S("</text><text x=\"32\" y=\"40\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"3.6\" fill=\"#ffffff\">COMBO 128</text>");
} else {
s_853.S("<text x=\"32\" y=\"32\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"7\" fill=\"#ffffff\" stroke=\"#3ff0ff\" stroke-width=\"0.35\">BEAT STEP</text><text x=\"32\" y=\"40\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"3.6\" fill=\"#ffe14f\">PRESS START").V(Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0")), ((V)(1.2)))).S("</text>");
}
s_853.S("<rect width=\"64\" height=\"57\" rx=\"1.5\" fill=\"url(#dcGl)\"/><rect width=\"64\" height=\"57\" rx=\"1.5\" fill=\"none\" stroke=\"#0b0c10\" stroke-width=\"1.6\"/>");
f_850.S("<g transform=\"").V(SCR_852).S("\">").S(s_853.Str).S("</g>");
MQ_854 = Call(surf_55, V.Undef, p_848, Arr(((V)((-38D))), ((V)(147.6)), ((V)(10.95))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
m_855 = new JsStrBuf("<rect width=\"76\" height=\"23\" rx=\"1.4\" fill=\"url(#dcM)\"/><text x=\"38\" y=\"14.6\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"11\" fill=\"#ffe14f\" stroke=\"#ff4fb8\" stroke-width=\"0.6\" letter-spacing=\"0.4\">BEAT STEP</text><text x=\"38\" y=\"20\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"3.4\" fill=\"#ffffff\" letter-spacing=\"1.2\">2 PLAYER DANCE</text>");
bl_856 = Arr();
Call(rep_24, V.Undef, ((V)(13D)), Fn((V _arrowThis916, int _argc909, V i_915, V _a912, V _a913, V _a914, V[] _rest910) => {
MC[] _mc917 = _mc;
return PushC(bl_856, ref _mc917[64], Arr(((V)((3D + (ToNum(i_915) * 5.83)))), ((V)(1.8))));
}, 1, "", true));
Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis925, int _argc918, V i_924, V _a921, V _a922, V _a923, V[] _rest919) => {
MC[] _mc926 = _mc;
return PushC(bl_856, ref _mc926[65], Arr(((V)(74.2)), ((V)((6.6 + (ToNum(i_924) * 5D))))));
}, 1, "", true));
Call(rep_24, V.Undef, ((V)(13D)), Fn((V _arrowThis934, int _argc927, V i_933, V _a930, V _a931, V _a932, V[] _rest928) => {
MC[] _mc935 = _mc;
return PushC(bl_856, ref _mc935[66], Arr(((V)((73D - (ToNum(i_933) * 5.83)))), ((V)(21.2))));
}, 1, "", true));
Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis943, int _argc936, V i_942, V _a939, V _a940, V _a941, V[] _rest937) => {
MC[] _mc944 = _mc;
return PushC(bl_856, ref _mc944[67], Arr(((V)(1.8)), ((V)((16.6 - (ToNum(i_942) * 5D))))));
}, 1, "", true));
InvokeC(bl_856, "forEach", ref _mc868[69], Fn((V _arrowThis957, int _argc945, V _a947, V i_951, V _a949, V _a950, V[] _rest946) => {
MC[] _mc966 = _mc;
V x_954 = default;
V y_956 = default;
{ V _t952 = ListOf(_a947);
{ V _t953 = GetIdx(_t952, 0D);
x_954 = _t953; }
{ V _t955 = GetIdx(_t952, 1D);
y_956 = _t955; }
}
return ((V)(m_855.S("<circle cx=\"").V(Call(f1_23, V.Undef, x_954)).S("\" cy=\"").V(Call(f1_23, V.Undef, y_956)).S("\" r=\"0.9\" fill=\"#fff6c8\">").V(Call(anD_52, V.Undef, ((V)("opacity")), InvokeC(Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis965, int _argc958, V j_964, V _a961, V _a962, V _a963, V[] _rest959) => {
return ((V)((SEqN(j_964, (ToNum(i_951) % 4D)) ? 1D : 0.25)));
}, 1, "", true)), "join", ref _mc966[68], ((V)(";"))), ((V)((Truthy(play_778) ? 0.32 : 0.8))))).S("</circle>").Str));
}, 2, "", true));
f_850.S("<g transform=\"").V(MQ_854).S("\">").S(m_855.Str).S("<rect width=\"76\" height=\"23\" rx=\"1.4\" fill=\"url(#dcGl)\"/></g>");
InvokeC(Arr(((V)((-43D))), ((V)(43D))), "forEach", ref _mc868[73], Fn((V _arrowThis975, int _argc967, V x_973, V i_974, V _a971, V _a972, V[] _rest968) => {
MC[] _mc990 = _mc;
V pp_976 = default;
Tup q_977 = default;
pp_976 = InvokeC(InvokeC(WG_787, "slice", ref _mc990[70], ((V)(1D)), ((V)(6D))), "map", ref _mc990[71], Fn((V _arrowThis989, int _argc978, V _a980, V _a981, V _a982, V _a983, V[] _rest979) => {
V z_986 = default;
V y_988 = default;
{ V _t984 = ListOf(_a980);
{ V _t985 = GetIdx(_t984, 0D);
z_986 = _t985; }
{ V _t987 = GetIdx(_t984, 1D);
y_988 = _t987; }
}
return Call(p_848, V.Undef, x_973, y_988, Add(z_986, ((V)(0.4))));
}, 1, "", true));
f_850.S("<g>").V((Truthy(play_778) ? Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.5;1")), ((V)((BEAT_784 * 2D))), ((V)(((-ToNum(i_974)) * BEAT_784)))) : ((V)("")))).V(Call(glowL_62, V.Undef, Call(polyD_63, V.Undef, pp_976), (Truthy(i_974) ? NC_781 : NP_782), ((V)((1.1 * ToNum(k_849)))), ((V)("dcB")))).S("</g>");
q_977 = CallT(p_848, V.Undef, x_973, ((V)(166D)), ((V)((-8D))));
f_850.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, q_977.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_977.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_849)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((13D * ToNum(k_849)))))).S("\" fill=\"").V((Truthy(i_974) ? NC_781 : NP_782)).S("\" opacity=\"0.6\" filter=\"url(#dcB)\">").V(Call(an_31, V.Undef, ((V)("fill")), InvokeC(Arr(NP_782, NY_783, NC_781, NP_782), "join", ref _mc990[72], ((V)(";"))), ((V)((Truthy(play_778) ? 1.4 : 4D))), ((V)(((-ToNum(i_974)) * 0.7))))).S("</ellipse>");
return default;
}, 2, "", true));
if (Truthy(play_778)) {
InvokeC(Arr(((V)((-22D))), ((V)(22D))), "forEach", ref _mc868[74], Fn((V _arrowThis999, int _argc991, V x_997, V i_998, V _a995, V _a996, V[] _rest992) => {
Tup q_1000 = default;
q_1000 = CallT(p_848, V.Undef, x_997, ((V)(28D)), ((V)(14D)));
f_850.S("<circle cx=\"").V(Call(f1_23, V.Undef, q_1000.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_1000.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((10D * ToNum(k_849)))))).S("\" fill=\"none\" stroke=\"").V(NC_781).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_849)))))).S("\">").V(Call(an_31, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((8D * ToNum(k_849)))))).S(";").V(Call(f1_23, V.Undef, ((V)((16D * ToNum(k_849)))))).End())), ((V)(BEAT_784)))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(BEAT_784)))).S("</circle>");
return default;
}, 2, "", true));
}
InvokeC(PADX_788, "forEach", ref _mc868[79], Fn((V _arrowThis1009, int _argc1001, V px_1007, V pl_1008, V _a1005, V _a1006, V[] _rest1002) => {
MC[] _mc1044 = _mc;
return InvokeC(CELLS_795, "forEach", ref _mc1044[78], Fn((V _arrowThis1023, int _argc1010, V _a1012, V _a1013, V _a1014, V _a1015, V[] _rest1011) => {
MC[] _mc1035 = _mc;
V g_1024 = default;
V hit_1025 = default;
V idle_1026 = default;
V i_1018 = default;
V j_1020 = default;
V d_1022 = default;
{ V _t1016 = ListOf(_a1012);
{ V _t1017 = GetIdx(_t1016, 0D);
i_1018 = _t1017; }
{ V _t1019 = GetIdx(_t1016, 1D);
j_1020 = _t1019; }
{ V _t1021 = GetIdx(_t1016, 2D);
d_1022 = _t1021; }
}
g_1024 = Call(planeH_30, V.Undef, p_848, ((V)(7.4)), Add(px_1007, ((V)((ToNum(i_1018) * (CELL_790 + 1D))))), ((V)((PZ_789 + (ToNum(j_1020) * (CELL_790 + 1D))))));
hit_1025 = InvokeC(InvokeC(GetK(STEPS_793, pl_1008), "map", ref _mc1035[75], Fn((V _arrowThis1034, int _argc1027, V v_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
return ((V)((SEq(v_1033, d_1022) ? 1D : (Truthy(play_778) ? 0.16 : 0.3))));
}, 1, "", true)), "join", ref _mc1035[76], ((V)(";")));
idle_1026 = InvokeC(Call(rep_24, V.Undef, ((V)(8D)), Fn((V _arrowThis1043, int _argc1036, V t_1042, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
return ((V)((((ToNum(Add(Add(t_1042, d_1022), pl_1008)) % 4D) == 0D) ? 0.85 : 0.25)));
}, 1, "", true)), "join", ref _mc1035[77], ((V)(";")));
f_850.S("<g transform=\"").V(g_1024).S("\"><rect x=\"-10\" y=\"-10\" width=\"20\" height=\"20\" rx=\"1.6\" fill=\"").V(GetK(DIRC_791, d_1022)).S("\" opacity=\"0.3\" filter=\"url(#dcB)\">").V(Call(anD_52, V.Undef, ((V)("opacity")), (Truthy(play_778) ? hit_1025 : idle_1026), ((V)(CYC_785)))).S("</rect><g transform=\"rotate(").V(GetK(ROT_792, d_1022)).S(") scale(2.4)\"><path d=\"").V(ARW_794).S("\" fill=\"").V(GetK(DIRC_791, d_1022)).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\">").V(Call(anD_52, V.Undef, ((V)("opacity")), (Truthy(play_778) ? hit_1025 : idle_1026), ((V)(CYC_785)))).S("</path></g></g>");
return default;
}, 1, "", true));
}, 2, "", true));
fl_857 = CallT(p_848, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(60D)));
un_851.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_857.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_857.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((110D * ToNum(k_849)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((110D * ToNum(k_849)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(NC_781).S("\" opacity=\"").N((Truthy(play_778) ? 0.22 : 0.1)).S("\" filter=\"url(#dcB)\">").V((Truthy(play_778) ? Call(an_31, V.Undef, ((V)("fill")), ((V)(JsStrBuf.Begin().V(NC_781).S(";").V(NP_782).S(";").V(NC_781).End())), ((V)(CYC_785))) : ((V)("")))).S("</ellipse>");
defs_858 = Add(Add(Add(Add(Call(BLUR_33, V.Undef, ((V)("dcB")), ((V)(1.4))), Call(G_61, V.Undef, ((V)("dcS")), Arr(Arr(((V)(0D)), ((V)("#14093a"))), Arr(((V)(0.55)), ((V)("#3a1670"))), Arr(((V)(1D)), ((V)("#0b2a5a")))), Lit(ref _sh[56], _ln[56], ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))))), Call(G_61, V.Undef, ((V)("dcL")), Arr(Arr(((V)(0D)), ((V)("#3ff0ff"))), Arr(((V)(1D)), ((V)("#7dff6a")))))), Call(G_61, V.Undef, ((V)("dcM")), Arr(Arr(((V)(0D)), ((V)("#1a0a4a"))), Arr(((V)(0.5)), ((V)("#6a1a9a"))), Arr(((V)(1D)), ((V)("#1a0a4a")))))), Call(G_61, V.Undef, ((V)("dcGl")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.22))), Arr(((V)(0.35)), ((V)("#ffffff")), ((V)(0.02))), Arr(((V)(0.6)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(1D)), ((V)("#ffffff")), ((V)(0.06)))), Lit(ref _sh[57], _ln[57], ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"")))));
return Lit(ref _sh[58], _ln[58], defs_858, ((V)(un_851.Str)), ((V)(f_850.Str)), Call(bbOf_34, V.Undef, InvokeC(Arr(Call(p_848, V.Undef, ((V)((-47D))), ((V)(180D)), ((V)((-30D)))), Call(p_848, V.Undef, ((V)(47D)), ((V)(180D)), ((V)((-30D)))), Call(p_848, V.Undef, ((V)((-90D))), ((V)(0D)), ((V)(102D))), Call(p_848, V.Undef, ((V)(90D)), ((V)(0D)), ((V)(102D))), Call(p_848, V.Undef, ((V)(90D)), ((V)(0D)), ((V)(18D))), Call(p_848, V.Undef, ((V)((-90D))), ((V)(0D)), ((V)(18D)))), "concat", ref _mc868[80], Call(plBB_68, V.Undef, p_848, GetC(PL_66, "danceCab", ref _ic859[41]))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic839[42]);
return D_796;
return default;
}, 1, "", true), ref _ic77[43]);
SetC(N_39, "glowTable", Fn((V _arrowThis1052, int _argc1045, V S_1051, V _a1048, V _a1049, V _a1050, V[] _rest1046) => {
MC[] _mc1066 = _mc;
IC[] _ic1085 = _ic;
V bill_1053 = default;
V play_1054 = default;
V BODY_1055 = default;
V RAIL_1056 = default;
V LED_1057 = default;
V LED2_1058 = default;
V BRS_1059 = default;
double HX_1060 = 0;
double HZ_1061 = 0;
double SY_1062 = 0;
V D_1063 = default;
V art_1064 = default;
V kOf2_1065 = default;
bill_1053 = InvokeC(NewRegExp(RX2, "bill", "i"), "test", ref _mc1066[81], Call(modeOf_58, V.Undef, S_1051));
play_1054 = Call(isPlay_56, V.Undef, S_1051);
BODY_1055 = ((V)("#4a2c1a"));
RAIL_1056 = ((V)("#5c3822"));
LED_1057 = ((V)((Truthy(bill_1053) ? "#ffb45a" : "#ffd9a0")));
LED2_1058 = ((V)("#f6c070"));
BRS_1059 = ((V)("#c8a050"));
HX_1060 = 75D;
HZ_1061 = 42D;
SY_1062 = 38.6;
D_1063 = Lit(ref _sh[59], _ln[59], ((V)(160D)), ((V)(92D)));
SetC(D_1063, "build", Fn((V _arrowThis1074, int _argc1067, V P_1073, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
MC[] _mc1084 = _mc;
V o_1075 = default;
o_1075 = Arr();
InvokeC(Arr(((V)((-46D))), ((V)(46D))), "forEach", ref _mc1084[82], Fn((V _arrowThis1083, int _argc1076, V x_1082, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
return Invoke(o_1075, "push", Call(box_12, V.Undef, x_1082, ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(4D)), ((V)(62D)), ((V)("#2e1c10")), Call(wd_36, V.Undef, Lit(ref _sh[60], _ln[60], ((V)(2D))))), Call(box_12, V.Undef, x_1082, ((V)(0D)), ((V)(0D)), ((V)(28.4)), ((V)(0.8)), ((V)(62.4)), BRS_1059, Call(mt_35, V.Undef, Lit(ref _sh[61], _ln[61], ((V)(2D)), ((V)(1D))))), Call(box_12, V.Undef, x_1082, ((V)(4D)), ((V)(0D)), ((V)(20D)), ((V)(24D)), ((V)(48D)), BODY_1055, Call(wd_36, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(3D))))), Call(box_12, V.Undef, x_1082, ((V)(4D)), ((V)(0D)), ((V)(21D)), ((V)(1.4)), ((V)(49D)), BRS_1059, Call(mt_35, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(0.6)), ((V)(1D))))), Call(box_12, V.Undef, x_1082, ((V)(20D)), ((V)(24.2)), ((V)(12D)), ((V)(2.6)), ((V)(0.6)), BRS_1059, Call(mt_35, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(0.3)), ((V)(1D))))));
}, 1, "", true));
InvokeC(o_1075, "push", ref _mc1084[83], Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(74D)), ((V)(8D)), ((V)(14D)), BODY_1055, Call(wd_36, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)((2D * HX_1060))), ((V)(10D)), ((V)((2D * HZ_1061))), BODY_1055, Call(wd_36, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(27.4)), ((V)(0D)), ((V)(((2D * HX_1060) + 0.6))), ((V)(1.2)), ((V)(((2D * HZ_1061) + 0.6))), BRS_1059, Call(mt_35, V.Undef, Lit(ref _sh[67], _ln[67], ((V)(3D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(30.6)), ((V)((HZ_1061 + 0.1))), ((V)(36D)), ((V)(5.6)), ((V)(0.8)), ((V)("#0b0c10")), Call(mt_35, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(0.8))))));
return o_1075;
return default;
}, 1, "", true), ref _ic1085[44]);
art_1064 = Fn((V _arrowThis1093, int _argc1086, V p_1092, V _a1089, V _a1090, V _a1091, V[] _rest1087) => {
MC[] _mc1108 = _mc;
JsStrBuf f_1094 = null;
f_1094 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_30, V.Undef, p_1092, ((V)(SY_1062)))).S("\">").End());
if (!(Truthy(bill_1053))) {
f_1094.S("<rect x=\"-69\" y=\"-36\" width=\"138\" height=\"72\" rx=\"3\" fill=\"url(#gtI)\"/><rect x=\"-69\" y=\"-36\" width=\"138\" height=\"72\" rx=\"3\" fill=\"url(#gtH)\" opacity=\"0.6\"/>").S("<path d=\"M0 -36V36\" stroke=\"#b8323a\" stroke-width=\"1.4\"/><path d=\"M-24 -36V36M24 -36V36\" stroke=\"#2a4a8a\" stroke-width=\"0.9\"/><circle r=\"10\" fill=\"none\" stroke=\"#2a4a8a\" stroke-width=\"0.9\"/><circle r=\"1.4\" fill=\"#2a4a8a\"/>").S("<path d=\"M-69 -12A12 12 0 0 1 -69 12M69 -12A12 12 0 0 0 69 12\" fill=\"none\" stroke=\"#b8323a\" stroke-width=\"0.9\"/><rect x=\"-69.6\" y=\"-9\" width=\"2.6\" height=\"18\" fill=\"#0a0b10\"/><rect x=\"67\" y=\"-9\" width=\"2.6\" height=\"18\" fill=\"#0a0b10\"/>");
f_1094.S((Truthy(play_1054) ? "<g><animateMotion dur=\"2.4s\" repeatCount=\"indefinite\" path=\"M-60 0L-22 33L16 -33L58 3L24 33L-14 -33L-60 0\"/><ellipse cx=\"0.5\" cy=\"0.6\" rx=\"3.4\" ry=\"3.4\" fill=\"#000000\" opacity=\"0.25\"/><circle r=\"3.2\" fill=\"#ff3b5c\" stroke=\"#8a1a2a\" stroke-width=\"0.5\"/><circle r=\"1.9\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.6\"/></g>" : "<circle r=\"3.2\" fill=\"#ff3b5c\" stroke=\"#8a1a2a\" stroke-width=\"0.5\"/>"));
} else {
f_1094.S("<rect x=\"-69\" y=\"-36\" width=\"138\" height=\"72\" rx=\"2\" fill=\"url(#gtF)\"/><path d=\"M34 -36V36\" stroke=\"#efe6cc\" stroke-width=\"0.4\" stroke-dasharray=\"2 2\" opacity=\"0.45\"/><circle cx=\"-34\" cy=\"0\" r=\"0.8\" fill=\"#efe6cc\"/><circle cx=\"34\" cy=\"0\" r=\"0.8\" fill=\"#efe6cc\"/>");
InvokeC(Arr(Arr(((V)((-69D))), ((V)((-36D)))), Arr(((V)(0D)), ((V)((-37.5)))), Arr(((V)(69D)), ((V)((-36D)))), Arr(((V)((-69D))), ((V)(36D))), Arr(((V)(0D)), ((V)(37.5))), Arr(((V)(69D)), ((V)(36D)))), "forEach", ref _mc1108[84], Fn((V _arrowThis1107, int _argc1095, V _a1097, V i_1101, V _a1099, V _a1100, V[] _rest1096) => {
V x_1104 = default;
V z_1106 = default;
{ V _t1102 = ListOf(_a1097);
{ V _t1103 = GetIdx(_t1102, 0D);
x_1104 = _t1103; }
{ V _t1105 = GetIdx(_t1102, 1D);
z_1106 = _t1105; }
}
return ((V)(f_1094.S("<circle cx=\"").V(x_1104).S("\" cy=\"").V(z_1106).S("\" r=\"4.6\" fill=\"#120c08\"/><circle cx=\"").V(x_1104).S("\" cy=\"").V(z_1106).S("\" r=\"3.4\" fill=\"#2a1a10\"/><circle cx=\"").V(x_1104).S("\" cy=\"").V(z_1106).S("\" r=\"4.6\" fill=\"none\" stroke=\"").V(BRS_1059).S("\" stroke-width=\"1.1\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.75;1")), ((V)(1.6)), ((V)(((-ToNum(i_1101)) * 0.27))))).S("</circle>").Str));
}, 2, "", true));
}
f_1094.S("<rect x=\"-69\" y=\"-36\" width=\"138\" height=\"72\" rx=\"3\" fill=\"none\" stroke=\"").V(LED_1057).S("\" stroke-width=\"1.4\" opacity=\"0.4\" filter=\"url(#gtB)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.45;0.25;0.45")), ((V)((Truthy(play_1054) ? 1.2 : 3D))))).S("</rect>");
return ((V)(string.Concat(f_1094.Str, "</g>")));
return default;
}, 1, "", true);
SetC(D_1063, "layers", Arr(Lit(ref _sh[73], _ln[73], Fn((V _arrowThis1116, int _argc1109, V P_1115, V _a1112, V _a1113, V _a1114, V[] _rest1110) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)((HZ_1061 - 3D))), ((V)((2D * HX_1060))), ((V)(4.6)), ((V)(6D)), RAIL_1056, Call(wd_36, V.Undef, Lit(ref _sh[69], _ln[69], ((V)(1.4))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)((-(HZ_1061 - 3D)))), ((V)((2D * HX_1060))), ((V)(4.6)), ((V)(6D)), RAIL_1056, Call(wd_36, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(1.4))))), Call(box_12, V.Undef, ((V)((HX_1060 - 3D))), ((V)(38D)), ((V)(0D)), ((V)(6D)), ((V)(4.6)), ((V)(((2D * HZ_1061) - 12D))), RAIL_1056, Call(wd_36, V.Undef, Lit(ref _sh[71], _ln[71], ((V)(1.4))))), Call(box_12, V.Undef, ((V)((-(HX_1060 - 3D)))), ((V)(38D)), ((V)(0D)), ((V)(6D)), ((V)(4.6)), ((V)(((2D * HZ_1061) - 12D))), RAIL_1056, Call(wd_36, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(1.4))))));
}, 1, "build", true), Fn((V _arrowThis1125, int _argc1117, V p_1123, V s_1124, V _a1121, V _a1122, V[] _rest1118) => {
MC[] _mc1145 = _mc;
V k_1126 = default;
JsStrBuf e_1127 = null;
k_1126 = Call(kOf2_1065, V.Undef, p_1123);
e_1127 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(((-HX_1060) + 6D))), ((V)((HZ_1061 - 6D))), ((V)((HX_1060 - 6D))), ((V)((HZ_1061 - 6D)))), Arr(((V)(((-HX_1060) + 6D))), ((V)(((-HZ_1061) + 6D))), ((V)((HX_1060 - 6D))), ((V)(((-HZ_1061) + 6D)))), Arr(((V)((HX_1060 - 6D))), ((V)(((-HZ_1061) + 6D))), ((V)((HX_1060 - 6D))), ((V)((HZ_1061 - 6D)))), Arr(((V)(((-HX_1060) + 6D))), ((V)(((-HZ_1061) + 6D))), ((V)(((-HX_1060) + 6D))), ((V)((HZ_1061 - 6D))))), "forEach", ref _mc1145[85], Fn((V _arrowThis1144, int _argc1128, V _a1130, V i_1134, V _a1132, V _a1133, V[] _rest1129) => {
V a_1137 = default;
V b_1139 = default;
V c2_1141 = default;
V d_1143 = default;
{ V _t1135 = ListOf(_a1130);
{ V _t1136 = GetIdx(_t1135, 0D);
a_1137 = _t1136; }
{ V _t1138 = GetIdx(_t1135, 1D);
b_1139 = _t1138; }
{ V _t1140 = GetIdx(_t1135, 2D);
c2_1141 = _t1140; }
{ V _t1142 = GetIdx(_t1135, 3D);
d_1143 = _t1142; }
}
return ((V)(e_1127.V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, Call(p_1123, V.Undef, a_1137, ((V)(42.7)), b_1139))).S("L").V(Call(P2_27, V.Undef, Call(p_1123, V.Undef, c2_1141, ((V)(42.7)), d_1143))).End())), (NumTruthy((ToNum(i_1134) % 2D)) ? LED2_1058 : LED_1057), ((V)((0.7 * ToNum(k_1126)))), ((V)("gtB")))).Str));
}, 2, "", true));
if (Truthy(bill_1053)) {
Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1153, int _argc1146, V i_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
double x_1154 = 0;
Tup a_1155 = default;
Tup b_1156 = default;
x_1154 = ((-50D) + (ToNum(i_1152) * 20D));
a_1155 = CallT(p_1123, V.Undef, ((V)(x_1154)), ((V)(42.7)), ((V)((HZ_1061 - 3D))));
b_1156 = CallT(p_1123, V.Undef, ((V)(x_1154)), ((V)(42.7)), ((V)(((-HZ_1061) + 3D))));
e_1127.S("<circle cx=\"").V(Call(f1_23, V.Undef, a_1155.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, a_1155.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1126)))))).S("\" fill=\"#ffffff\"/><circle cx=\"").V(Call(f1_23, V.Undef, b_1156.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, b_1156.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1126)))))).S("\" fill=\"#ffffff\"/>");
return default;
}, 1, "", true));
}
return ((V)(JsStrBuf.Begin().V(Add(Call(art_1064, V.Undef, p_1123), s_1124)).S(e_1127.Str).End()));
return default;
}, 2, "wrap", true))), ref _ic1085[45]);
kOf2_1065 = Fn((V _arrowThis1164, int _argc1157, V p_1163, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
return ((V)(((ToNum(CallT(p_1163, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_1163, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(CA_43))));
}, 1, "", true);
SetC(D_1063, "fx", Fn((V _arrowThis1172, int _argc1165, V c_1171, V _a1168, V _a1169, V _a1170, V[] _rest1166) => {
MC[] _mc1235 = _mc;
IC[] _ic1180 = _ic;
V p_1173 = default;
V k_1174 = default;
JsStrBuf f_1175 = null;
V SC_1176 = default;
Tup fl_1177 = default;
V un_1178 = default;
V defs_1179 = default;
p_1173 = GetC(c_1171, "p", ref _ic1180[46]);
k_1174 = GetC(c_1171, "k", ref _ic1180[47]);
f_1175 = new JsStrBuf("");
if (!(Truthy(bill_1053))) {
V H_1181 = default;
Tup FH_1182 = default;
V f3_1183 = default;
V mallet_1184 = default;
H_1181 = Arr(Arr(((V)((-60D))), ((V)(0D))), Arr(((V)((-22D))), ((V)(33D))), Arr(((V)(16D)), ((V)((-33D)))), Arr(((V)(58D)), ((V)(3D))), Arr(((V)(24D)), ((V)(33D))), Arr(((V)((-14D))), ((V)((-33D)))), Arr(((V)((-60D))), ((V)(0D))));
FH_1182 = CallT(plen_65, V.Undef, H_1181);
f3_1183 = FH_1182.Get(3);
mallet_1184 = Fn((V _arrowThis1193, int _argc1185, V col_1191, V kf_1192, V _a1189, V _a1190, V[] _rest1186) => {
MC[] _mc1209 = _mc;
V vals_1194 = default;
vals_1194 = InvokeC(kf_1192, "map", ref _mc1209[86], Fn((V _arrowThis1208, int _argc1195, V _a1197, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
V t_1203 = default;
V x_1205 = default;
V z_1207 = default;
{ V _t1201 = ListOf(_a1197);
{ V _t1202 = GetIdx(_t1201, 0D);
t_1203 = _t1202; }
{ V _t1204 = GetIdx(_t1201, 1D);
x_1205 = _t1204; }
{ V _t1206 = GetIdx(_t1201, 2D);
z_1207 = _t1206; }
}
return Call(p_1173, V.Undef, x_1205, ((V)(SY_1062)), z_1207);
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_27, V.Undef, GetI(vals_1194, 0))).S(")\">").V((Truthy(play_1054) ? Call(atK_53, V.Undef, ((V)("translate")), Call(pts_60, V.Undef, vals_1194), ((V)(2.4)), Call(kts_59, V.Undef, InvokeC(kf_1192, "map", ref _mc1209[87], Fn((V _arrowThis1217, int _argc1210, V q_1216, V _a1213, V _a1214, V _a1215, V[] _rest1211) => {
return GetI(q_1216, 0);
}, 1, "", true)))) : ((V)("")))).S("<ellipse cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_1174)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1174)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((5D * ToNum(k_1174)) * ToNum(SA_42)))))).S("\" fill=\"#000000\" opacity=\"0.25\"/><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1174)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((4.6 * ToNum(k_1174)) * ToNum(SA_42)))))).S("\" fill=\"").V(Call(shade_21, V.Undef, col_1191, ((V)(0.7)))).S("\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-4.6) * ToNum(k_1174)))))).S(" 0V").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1174)))))).S("A").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1174)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((4.6 * ToNum(k_1174)) * ToNum(SA_42)))))).S(" 0 0 1 ").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1174)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1174)))))).S("V0Z\" fill=\"").V(col_1191).S("\"/>").S("<ellipse cy=\"").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1174)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1174)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((4.6 * ToNum(k_1174)) * ToNum(SA_42)))))).S("\" fill=\"").V(Call(mix_22, V.Undef, col_1191, ((V)("#ffffff")), ((V)(0.25)))).S("\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-1.1) * ToNum(k_1174)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((-6.4) * ToNum(k_1174)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * ToNum(k_1174)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((4.8 * ToNum(k_1174)))))).S("\" fill=\"").V(Call(shade_21, V.Undef, col_1191, ((V)(0.85)))).S("\"/><ellipse cy=\"").V(Call(f1_23, V.Undef, ((V)(((-6.6) * ToNum(k_1174)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_1174)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1174)))))).S("\" fill=\"").V(col_1191).S("\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-0.7) * ToNum(k_1174)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-7D) * ToNum(k_1174)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1174)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1174)))))).S("\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
return default;
}, 2, "", true);
f_1175.V(Call(mallet_1184, V.Undef, ((V)("#ffd84f")), (Truthy(play_1054) ? Arr(Arr(((V)(0D)), ((V)((-64D))), ((V)(0D))), Arr(((V)(0.08)), ((V)((-58D))), ((V)(1D))), Arr(((V)(0.4)), ((V)((-64D))), ((V)(12D))), Arr(((V)(0.75)), ((V)((-63D))), ((V)((-10D)))), Arr(((V)(0.93)), ((V)((-67D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-64D))), ((V)(0D)))) : Arr(Arr(((V)(0D)), ((V)((-60D))), ((V)(0D)))))));
f_1175.V(Call(mallet_1184, V.Undef, ((V)("#3fdc6a")), (Truthy(play_1054) ? Arr(Arr(((V)(0D)), ((V)(64D)), ((V)((-8D)))), Arr(((V)((ToNum(f3_1183) - 0.12))), ((V)(66D)), ((V)(5D))), Arr(f3_1183, ((V)(62D)), ((V)(3D))), Arr(Add(f3_1183, ((V)(0.08))), ((V)(57D)), ((V)(2D))), Arr(((V)(0.8)), ((V)(64D)), ((V)(12D))), Arr(((V)(1D)), ((V)(64D)), ((V)((-8D))))) : Arr(Arr(((V)(0D)), ((V)(60D)), ((V)(0D)))))));
if (Truthy(play_1054)) {
InvokeC(Arr(Arr(((V)(0.001)), ((V)((-60D))), ((V)(0D))), Arr(f3_1183, ((V)(58D)), ((V)(3D)))), "forEach", ref _mc1235[88], Fn((V _arrowThis1231, int _argc1218, V _a1220, V _a1221, V _a1222, V _a1223, V[] _rest1219) => {
IC[] _ic1234 = _ic;
Tup q_1232 = default;
V F_1233 = default;
V t_1226 = default;
V x_1228 = default;
V z_1230 = default;
{ V _t1224 = ListOf(_a1220);
{ V _t1225 = GetIdx(_t1224, 0D);
t_1226 = _t1225; }
{ V _t1227 = GetIdx(_t1224, 1D);
x_1228 = _t1227; }
{ V _t1229 = GetIdx(_t1224, 2D);
z_1230 = _t1229; }
}
q_1232 = CallT(p_1173, V.Undef, x_1228, ((V)((SY_1062 + 2D))), z_1230);
F_1233 = Call(flash_64, V.Undef, Arr(t_1226), ((V)(0D)), ((V)(1D)), ((V)(0.06)));
f_1175.S("<circle cx=\"").V(Call(f1_23, V.Undef, q_1232.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_1232.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1174)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(anK_51, V.Undef, ((V)("opacity")), GetC(F_1233, "v", ref _ic1234[48]), ((V)(2.4)), GetC(F_1233, "kt", ref _ic1234[49]))).S("</circle>");
return default;
}, 1, "", true));
}
} else {
V BC_1236 = default;
V R2_1237 = default;
V rack_1238 = default;
V dst_1239 = default;
V KT_1240 = default;
V ballS_1241 = default;
JsStrBuf gd_1242 = null;
V ord_1243 = default;
BC_1236 = Arr(((V)("#ffd84f")), ((V)("#3b7bff")), ((V)("#ff3b5c")), ((V)("#b04bff")), ((V)("#ff9d3c")), ((V)("#3fdc6a")), ((V)("#ff4fb8")), ((V)("#1a1a20")), ((V)("#7df9ff")), ((V)("#c8ff4f")));
R2_1237 = Call(rng_25, V.Undef, ((V)("pool")));
rack_1238 = Arr();
{
double r_1244 = 0;
r_1244 = 0D;
while (true) {
if (!((r_1244 < 4D))) break;
{
double j_1246 = 0;
j_1246 = 0D;
while (true) {
if (!((j_1246 <= r_1244))) break;
PushC(rack_1238, ref _mc1235[89], Arr(((V)(((-30D) - (r_1244 * 4.6)))), ((V)(((j_1246 - (r_1244 / 2D)) * 5.3)))));
j_1246++;
}
}
r_1244++;
}
}
dst_1239 = InvokeC(rack_1238, "map", ref _mc1235[90], FnTup((V _arrowThis1256, int _argc1248, V q_1254, V i_1255, V _a1252, V _a1253, V[] _rest1249) => {
return (SEqN(i_1255, 7D) ? new Tup(((V)((-69D))), ((V)((-36D)))) : (SEqN(i_1255, 3D) ? new Tup(((V)(0D)), ((V)(37.5))) : new Tup(((V)(((-60D) + (ToNum(Call(R2_1237, V.Undef)) * 100D)))), ((V)(((-30D) + (ToNum(Call(R2_1237, V.Undef)) * 60D)))))));
}, 2, "", true));
KT_1240 = ((V)("0;0.28;0.5;0.88;0.94;0.97;1"));
ballS_1241 = Fn((V _arrowThis1266, int _argc1257, V col_1263, V kf_1264, V op_1265, V _a1262, V[] _rest1258) => {
MC[] _mc1281 = _mc;
V vals_1267 = default;
double r_1268 = 0;
vals_1267 = InvokeC(kf_1264, "map", ref _mc1281[91], Fn((V _arrowThis1280, int _argc1269, V _a1271, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
V x_1277 = default;
V z_1279 = default;
{ V _t1275 = ListOf(_a1271);
{ V _t1276 = GetIdx(_t1275, 0D);
x_1277 = _t1276; }
{ V _t1278 = GetIdx(_t1275, 1D);
z_1279 = _t1278; }
}
return Call(p_1173, V.Undef, x_1277, ((V)((SY_1062 + 2.6))), z_1279);
}, 1, "", true));
r_1268 = (2.6 * ToNum(k_1174));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_27, V.Undef, GetI(vals_1267, 0))).S(")\">").V((Truthy(play_1054) ? Add(Call(atK_53, V.Undef, ((V)("translate")), Call(pts_60, V.Undef, vals_1267), ((V)(5D)), KT_1240), Call(anK_51, V.Undef, ((V)("opacity")), (op_1265 is var _t1282 && Truthy(_t1282) ? _t1282 : ((V)("1;1;1;1;0;0;1"))), ((V)(5D)), KT_1240)) : ((V)("")))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((r_1268 * 1.8))))).S("\" fill=\"").V(col_1263).S("\" opacity=\"0.35\" filter=\"url(#gtB)\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)(r_1268)))).S("\" fill=\"url(#gtb").V(InvokeC(col_1263, "slice", ref _mc1281[92], ((V)(1D)))).S(")\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1268) * 0.35))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1268) * 0.4))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_1268 * 0.3))))).S("\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
return default;
}, 3, "", true);
gd_1242 = new JsStrBuf("");
InvokeC(InvokeC(BC_1236, "concat", ref _mc1235[94], ((V)("#f4f6f8"))), "forEach", ref _mc1235[95], Fn((V _arrowThis1290, int _argc1283, V c2_1289, V _a1286, V _a1287, V _a1288, V[] _rest1284) => {
MC[] _mc1291 = _mc;
return ((V)(gd_1242.V(Call(G_61, V.Undef, ((V)(JsStrBuf.Begin().S("gtb").V(InvokeC(c2_1289, "slice", ref _mc1291[93], ((V)(1D)))).End())), Arr(Arr(((V)(0D)), Call(mix_22, V.Undef, c2_1289, ((V)("#ffffff")), ((V)(0.55)))), Arr(((V)(0.6)), c2_1289), Arr(((V)(1D)), Call(shade_21, V.Undef, c2_1289, ((V)(0.55))))), Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)("cx=\"35%\" cy=\"30%\" r=\"70%\""))))).Str));
}, 1, "", true));
f_1175.S("<defs>").S(gd_1242.Str).S("</defs>");
ord_1243 = InvokeC(InvokeC(rack_1238, "map", ref _mc1235[96], Fn((V _arrowThis1309, int _argc1301, V q_1307, V i_1308, V _a1305, V _a1306, V[] _rest1302) => {
return i_1308;
}, 2, "", true)), "sort", ref _mc1235[97], Fn((V _arrowThis1300, int _argc1292, V a_1298, V b_1299, V _a1296, V _a1297, V[] _rest1293) => {
return ((V)((((ToNum(GetI(GetK(rack_1238, a_1298), 1)) * 0.866) + (ToNum(GetI(GetK(rack_1238, a_1298), 0)) * 0.5)) - ((ToNum(GetI(GetK(rack_1238, b_1299), 1)) * 0.866) + (ToNum(GetI(GetK(rack_1238, b_1299), 0)) * 0.5)))));
}, 2, "", true));
InvokeC(ord_1243, "forEach", ref _mc1235[98], Fn((V _arrowThis1317, int _argc1310, V i_1316, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
V q_1318 = default;
V e_1319 = default;
q_1318 = GetK(rack_1238, i_1316);
e_1319 = GetK(dst_1239, i_1316);
f_1175.V(Call(ballS_1241, V.Undef, GetK(BC_1236, i_1316), (Truthy(play_1054) ? Arr(q_1318, q_1318, e_1319, e_1319, e_1319, q_1318, q_1318) : Arr(q_1318)), ((SEqN(i_1316, 7D) || SEqN(i_1316, 3D)) ? ((V)("1;1;0;0;0;0;1")) : V.Null)));
return default;
}, 1, "", true));
f_1175.V(Call(ballS_1241, V.Undef, ((V)("#f4f6f8")), (Truthy(play_1054) ? Arr(Arr(((V)(34D)), ((V)(0D))), Arr(((V)((-25D))), ((V)(0D))), Arr(((V)((-12D))), ((V)(8D))), Arr(((V)((-12D))), ((V)(8D))), Arr(((V)((-12D))), ((V)(8D))), Arr(((V)(34D)), ((V)(0D))), Arr(((V)(34D)), ((V)(0D)))) : Arr(Arr(((V)(34D)), ((V)(0D)))))));
if (Truthy(play_1054)) {
V t_1320 = default;
V u_1321 = default;
double dx_1322 = 0;
double dy_1323 = 0;
V off_1324 = default;
t_1320 = Call(p_1173, V.Undef, ((V)(37.4)), ((V)((SY_1062 + 2.6))), ((V)(0.3)));
u_1321 = Call(p_1173, V.Undef, ((V)(98D)), ((V)((SY_1062 + 7D))), ((V)(3.2)));
dx_1322 = ((ToNum(GetI(u_1321, 0)) - ToNum(GetI(t_1320, 0))) / Hypot((ToNum(GetI(u_1321, 0)) - ToNum(GetI(t_1320, 0))), (ToNum(GetI(u_1321, 1)) - ToNum(GetI(t_1320, 1)))));
dy_1323 = ((ToNum(GetI(u_1321, 1)) - ToNum(GetI(t_1320, 1))) / Hypot((ToNum(GetI(u_1321, 0)) - ToNum(GetI(t_1320, 0))), (ToNum(GetI(u_1321, 1)) - ToNum(GetI(t_1320, 1)))));
off_1324 = Fn((V _arrowThis1332, int _argc1325, V d_1331, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((dx_1322 * ToNum(d_1331)) * ToNum(k_1174)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((dy_1323 * ToNum(d_1331)) * ToNum(k_1174)))))).End()));
}, 1, "", true);
f_1175.S("<g>").V(Call(atK_53, V.Undef, ((V)("translate")), InvokeC(InvokeC(Arr(((V)(6D)), ((V)(13D)), ((V)(0D)), ((V)(1.5)), ((V)(14D)), ((V)(14D)), ((V)(6D))), "map", ref _mc1235[99], off_1324), "join", ref _mc1235[100], ((V)(";"))), ((V)(5D)), ((V)("0;0.11;0.16;0.2;0.4;0.95;1")))).S("<path d=\"M").V(Call(P2_27, V.Undef, t_1320)).S("L").V(Call(P2_27, V.Undef, u_1321)).S("\" stroke=\"#5a3418\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * ToNum(k_1174)))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_27, V.Undef, t_1320)).S("L").V(Call(P2_27, V.Undef, u_1321)).S("\" stroke=\"url(#gtCue)\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_1174)))))).S("\" stroke-linecap=\"round\"/><circle cx=\"").V(Call(f1_23, V.Undef, GetI(t_1320, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(t_1320, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1174)))))).S("\" fill=\"#3b7bff\"/></g>");
}
}
SC_1176 = Call(surf_55, V.Undef, p_1173, Arr(((V)((-18D))), ((V)(35.9)), ((V)((HZ_1061 + 0.6)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_1175.S("<g transform=\"").V(SC_1176).S("\"><rect x=\"1\" y=\"0.6\" width=\"34\" height=\"4.4\" rx=\"0.6\" fill=\"#050608\"/>").S((Truthy(bill_1053) ? JsStrBuf.Begin().S("<text x=\"18\" y=\"4.1\" text-anchor=\"middle\" font-family=\"Courier New, monospace\" font-weight=\"700\" font-size=\"3.6\" fill=\"").V(LED_1057).S("\">8-BALL ").S((Truthy(play_1054) ? "P1" : "--")).S("</text>").End() : JsStrBuf.Begin().S("<text x=\"18\" y=\"4.1\" text-anchor=\"middle\" font-family=\"Courier New, monospace\" font-weight=\"700\" font-size=\"3.6\" fill=\"#ffb45a\">").S((Truthy(play_1054) ? "3 : 2" : "0 : 0")).V((Truthy(play_1054) ? Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.5")), ((V)(0.6))) : ((V)("")))).S("</text>").End())).S("</g>");
fl_1177 = CallT(p_1173, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_1178 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1177.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1177.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((96D * ToNum(k_1174)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((96D * ToNum(k_1174)) * ToNum(SA_42)) * 0.62))))).S("\" fill=\"").V(LED_1057).S("\" opacity=\"").N((Truthy(play_1054) ? 0.32 : 0.2)).S("\" filter=\"url(#gtB)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)((Truthy(play_1054) ? "0.32;0.18;0.32" : "0.2;0.12;0.2"))), ((V)((Truthy(play_1054) ? 1.2 : 3D))))).S("</ellipse>").End()));
defs_1179 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Call(BLUR_33, V.Undef, ((V)("gtB")), ((V)(1.3))), Call(G_61, V.Undef, ((V)("gtI")), Arr(Arr(((V)(0D)), ((V)("#fffdf8"))), Arr(((V)(0.6)), ((V)("#f6f0e6"))), Arr(((V)(1D)), ((V)("#e6dccb")))), Lit(ref _sh[75], _ln[75], ((V)(1D))))), Call(G_61, V.Undef, ((V)("gtF")), Arr(Arr(((V)(0D)), ((V)("#2f7a5a"))), Arr(((V)(0.7)), ((V)("#1f5e44"))), Arr(((V)(1D)), ((V)("#154430")))), Lit(ref _sh[76], _ln[76], ((V)(1D))))), Call(G_61, V.Undef, ((V)("gtCue")), Arr(Arr(((V)(0D)), ((V)("#f4e4c0"))), Arr(((V)(0.7)), ((V)("#c99a5a"))), Arr(((V)(1D)), ((V)("#2a1a10")))), Lit(ref _sh[77], _ln[77], ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"")))))).S("<pattern id=\"gtH\" width=\"3.2\" height=\"3.2\" patternUnits=\"userSpaceOnUse\"><circle cx=\"1.6\" cy=\"1.6\" r=\"0.3\" fill=\"#a8987e\"/></pattern>").End()));
return Lit(ref _sh[78], _ln[78], defs_1179, un_1178, ((V)(f_1175.Str)), Call(bbOf_34, V.Undef, InvokeC(Arr(Call(p_1173, V.Undef, ((V)((-80D))), ((V)(44D)), ((V)((-45D)))), Call(p_1173, V.Undef, ((V)(80D)), ((V)(44D)), ((V)((-45D)))), Call(p_1173, V.Undef, ((V)(80D)), ((V)(0D)), ((V)(46D))), Call(p_1173, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)(46D)))), "concat", ref _mc1235[101], Call(plBB_68, V.Undef, p_1173, Call(plOf_67, V.Undef, ((V)("glowTable")), GetC(S_1051, "st", ref _ic1180[50])))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1085[51]);
return D_1063;
return default;
}, 1, "", true), ref _ic77[52]);
SetC(N_39, "bubbleFan", Fn((V _arrowThis1340, int _argc1333, V S_1339, V _a1336, V _a1337, V _a1338, V[] _rest1334) => {
IC[] _ic1366 = _ic;
V on_1341 = default;
double T_1342 = 0;
double A0_1343 = 0;
double HY_1344 = 0;
double R_1345 = 0;
V PLc_1346 = default;
V PL2_1347 = default;
double NB_1348 = 0;
V D_1349 = default;
on_1341 = Call(isOn_57, V.Undef, S_1339);
T_1342 = 5.6;
A0_1343 = 34D;
HY_1344 = 80D;
R_1345 = 19D;
PLc_1346 = ((V)("#efeadf"));
PL2_1347 = ((V)("#d8d0bf"));
NB_1348 = (Truthy(on_1341) ? 30D : 14D);
D_1349 = Lit(ref _sh[79], _ln[79], ((V)(60D)), ((V)(50D)));
SetC(D_1349, "build", Fn((V _arrowThis1357, int _argc1350, V P_1356, V _a1353, V _a1354, V _a1355, V[] _rest1351) => {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(17D)), ((V)(2D)), PL2_1347, Call(pt_38, V.Undef, Lit(ref _sh[80], _ln[80], ((V)(24D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(16D)), ((V)(4.4)), PLc_1346, Call(pt_38, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4.4)), ((V)(0D)), ((V)(0.72)))))))).Spread(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis1365, int _argc1358, V i_1364, V _a1361, V _a1362, V _a1363, V[] _rest1359) => {
return Call(box_12, V.Undef, ((V)(((-5.2) + (ToNum(i_1364) * 5.2)))), ((V)(3.6)), ((V)(11.6)), ((V)(4.4)), ((V)(2.2)), ((V)(4D)), ((V)((SEqN(i_1364, (Truthy(on_1341) ? 2D : 0D)) ? "#7fd0ff" : "#f7f4ec"))), Call(pt_38, V.Undef, Lit(ref _sh[82], _ln[82], ((V)(0.6)))));
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6.4)), ((V)(0D)), ((V)(2.6)), ((V)(30D)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[83], _ln[83], ((V)(10D)), ((V)(1D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(3.6)), ((V)(3D)), PLc_1346, Call(pt_38, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(12D)))))).Add(Call(slabX_16, V.Undef, ((V)(3.6)), ((V)(37.5)), ((V)(0D)), ((V)(2.4)), ((V)(1.2)), ((V)(1.2)), PL2_1347)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(39D)), ((V)(0D)), ((V)(1.9)), ((V)(27D)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(10D)), ((V)(1D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(64D)), ((V)(0D)), ((V)(4.4)), ((V)(5D)), PLc_1346, Call(pt_38, V.Undef, Lit(ref _sh[86], _ln[86], ((V)(14D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(69D)), ((V)(0D)), ((V)(2.4)), ((V)(5D)), PL2_1347, Call(pt_38, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(10D)))))).V;
}, 1, "", true), ref _ic1366[53]);
SetC(D_1349, "fx", Fn((V _arrowThis1374, int _argc1367, V c_1373, V _a1370, V _a1371, V _a1372, V[] _rest1368) => {
MC[] _mc1430 = _mc;
IC[] _ic1383 = _ic;
V p_1375 = default;
V k_1376 = default;
double NS_1377 = 0;
V th_1378 = default;
V frame_1379 = default;
JsStrBuf f_1380 = null;
V ends_1381 = default;
V defs_1382 = default;
p_1375 = GetC(c_1373, "p", ref _ic1383[54]);
k_1376 = GetC(c_1373, "k", ref _ic1383[55]);
NS_1377 = 16D;
th_1378 = Fn((V _arrowThis1391, int _argc1384, V i_1390, V _a1387, V _a1388, V _a1389, V[] _rest1385) => {
return ((V)((((A0_1343 * FdLibm.Sin((((2D * PI_41) * ToNum(i_1390)) / NS_1377))) * PI_41) / 180D)));
}, 1, "", true);
frame_1379 = Fn((V _arrowThis1399, int _argc1392, V off_1398, V _a1395, V _a1396, V _a1397, V[] _rest1393) => {
MC[] _mc1418 = _mc;
V tr_1400 = default;
V sk_1401 = default;
V sc_1402 = default;
tr_1400 = Arr();
sk_1401 = Arr();
sc_1402 = Arr();
Call(rep_24, V.Undef, ((V)((NS_1377 + 1D))), Fn((V _arrowThis1410, int _argc1403, V i_1409, V _a1406, V _a1407, V _a1408, V[] _rest1404) => {
MC[] _mc1417 = _mc;
V t_1411 = default;
V ph_1412 = default;
Tup d_1413 = default;
V q_1414 = default;
double a_1415 = 0;
double cc_1416 = 0;
t_1411 = Call(th_1378, V.Undef, i_1409);
ph_1412 = t_1411;
d_1413 = new Tup(((V)(FdLibm.Sin(ToNum(Add(t_1411, ((V)((PI_41 / 6D)))))))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(Add(t_1411, ((V)((PI_41 / 6D)))))))));
q_1414 = Call(p_1375, V.Undef, ((V)((ToNum(d_1413.Get(0)) * ToNum(off_1398)))), ((V)(HY_1344)), ((V)((ToNum(d_1413.Get(2)) * ToNum(off_1398)))));
a_1415 = FdLibm.Cos(ToNum(ph_1412));
cc_1416 = ((-ToNum(SA_42)) * FdLibm.Sin(ToNum(ph_1412)));
PushC(tr_1400, ref _mc1417[102], Call(P2_27, V.Undef, q_1414));
PushC(sk_1401, ref _mc1417[103], Call(n4_26, V.Undef, ((V)(((FdLibm.Atan2(cc_1416, a_1415) * 180D) / PI_41)))));
PushC(sc_1402, ref _mc1417[104], ((V)(JsStrBuf.Begin().V(Call(n4_26, V.Undef, ((V)((ToNum(k_1376) * a_1415))))).S(" ").V(Call(n4_26, V.Undef, ((V)((ToNum(k_1376) * ToNum(CA_43)))))).End())));
return default;
}, 1, "", true));
return Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(GetI(tr_1400, 0)).S(")\">").V(Call(atL_54, V.Undef, ((V)("translate")), InvokeC(tr_1400, "join", ref _mc1418[105], ((V)(";"))), ((V)(T_1342)))).S("<g transform=\"skewY(").V(GetI(sk_1401, 0)).S(")\">").V(Call(atL_54, V.Undef, ((V)("skewY")), InvokeC(sk_1401, "join", ref _mc1418[106], ((V)(";"))), ((V)(T_1342)))).S("<g transform=\"scale(").V(GetI(sc_1402, 0)).S(")\">").V(Call(atL_54, V.Undef, ((V)("scale")), InvokeC(sc_1402, "join", ref _mc1418[107], ((V)(";"))), ((V)(T_1342)))).End())), ((V)("</g></g></g>")));
return default;
}, 1, "", true);
f_1380 = new JsStrBuf("");
InvokeC(Arr(((V)((-14D))), ((V)((-11D))), ((V)((-8D))), ((V)((-5D))), ((V)((-2.5)))), "forEach", ref _mc1430[108], Fn((V _arrowThis1427, int _argc1419, V off_1425, V i_1426, V _a1423, V _a1424, V[] _rest1420) => {
IC[] _ic1429 = _ic;
V F_1428 = default;
F_1428 = Call(frame_1379, V.Undef, off_1425);
f_1380.V(GetC(F_1428, "o", ref _ic1429[56])).S("<circle r=\"").N((SEqN(i_1426, 0D) ? 7.5 : 9.4)).S("\" fill=\"url(#bfM)\" stroke=\"").V(Call(shade_21, V.Undef, PL2_1347, ((V)(0.8)))).S("\" stroke-width=\"0.4\"/>").S((SEqN(i_1426, 4D) ? "<circle r=\"9.4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"0.3\"/>" : "")).V(GetC(F_1428, "c", ref _ic1429[57]));
return default;
}, 2, "", true));
{
V F_1431 = default;
F_1431 = Call(frame_1379, V.Undef, ((V)((-0.5))));
f_1380.V(GetC(F_1431, "o", ref _ic1383[58])).S("<circle r=\"").N(R_1345).S("\" fill=\"#dfeaf2\" fill-opacity=\"0.18\" stroke=\"#e7e2d6\" stroke-width=\"1\"/>").V(GetC(F_1431, "c", ref _ic1383[59]));
}
{
V F_1432 = default;
F_1432 = Call(frame_1379, V.Undef, ((V)(1.5)));
f_1380.V(GetC(F_1432, "o", ref _ic1383[60])).S("<circle r=\"17\" fill=\"#bfe2f5\" opacity=\"0.25\"/><g>").V(Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)((Truthy(on_1341) ? 0.32 : 0.5))))).V(InvokeC(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis1440, int _argc1433, V i_1439, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0C5 -4.5 15 -6.5 16.4 -0.6C16 4.6 7 5.4 0 0Z\" fill=\"#8fcbef\" fill-opacity=\"0.78\" stroke=\"#5a9cc4\" stroke-width=\"0.35\" transform=\"rotate(").N((ToNum(i_1439) * 120D)).S(")\"/>").End()));
}, 1, "", true)), "join", ref _mc1430[109], ((V)("")))).S("</g><circle r=\"3.6\" fill=\"").V(PLc_1346).S("\" stroke=\"").V(PL2_1347).S("\" stroke-width=\"0.4\"/>").V(GetC(F_1432, "c", ref _ic1383[61]));
}
{
V F_1441 = default;
JsStrBuf g_1442 = null;
F_1441 = Call(frame_1379, V.Undef, ((V)(4D)));
g_1442 = new JsStrBuf("");
InvokeC(Arr(((V)(R_1345)), ((V)((R_1345 * 0.74))), ((V)((R_1345 * 0.48)))), "forEach", ref _mc1430[110], Fn((V _arrowThis1451, int _argc1443, V r_1449, V i_1450, V _a1447, V _a1448, V[] _rest1444) => {
return ((V)(g_1442.S("<circle r=\"").V(Call(f1_23, V.Undef, r_1449)).S("\" fill=\"none\" stroke=\"#f6f3ec\" stroke-width=\"").N((Truthy(i_1450) ? 0.5 : 1.3)).S("\"/>").Str));
}, 2, "", true));
Call(rep_24, V.Undef, ((V)(18D)), Fn((V _arrowThis1459, int _argc1452, V i_1458, V _a1455, V _a1456, V _a1457, V[] _rest1453) => {
double a_1460 = 0;
a_1460 = ((ToNum(i_1458) * PI_41) / 9D);
g_1442.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos(a_1460) * 4.2))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin(a_1460) * 4.2))))).S("L").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos(a_1460) * R_1345))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin(a_1460) * R_1345))))).S("\" stroke=\"#f6f3ec\" stroke-width=\"0.45\"/>");
return default;
}, 1, "", true));
g_1442.S("<circle r=\"4.4\" fill=\"").V(PLc_1346).S("\" stroke=\"").V(PL2_1347).S("\" stroke-width=\"0.5\"/><circle r=\"2.6\" fill=\"none\" stroke=\"#7fd0ff\" stroke-width=\"0.6\"/><path d=\"M-12 -14A18 18 0 0 1 8 -16\" stroke=\"#ffffff\" stroke-width=\"0.8\" fill=\"none\" opacity=\"0.7\"/>");
f_1380.V(GetC(F_1441, "o", ref _ic1383[62])).S(g_1442.Str).V(GetC(F_1441, "c", ref _ic1383[63]));
}
{
V F_1461 = default;
JsStrBuf g_1462 = null;
F_1461 = Call(frame_1379, V.Undef, ((V)(7.5)));
g_1462 = JsStrBuf.Local("<path d=\"M-3 19L-4.5 27M3 19L4.5 27\" stroke=\"#2fa8b8\" stroke-width=\"1.1\"/><path d=\"M-14 25H14L12 31Q0 33 -12 31Z\" fill=\"#2fa8b8\" stroke=\"#1d7c8a\" stroke-width=\"0.4\"/><path d=\"M-13 26.4H13\" stroke=\"#bff4ff\" stroke-width=\"1.2\" opacity=\"0.8\"/>");
g_1462.S("<g transform=\"translate(0 15)\"><g>").V(Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)((Truthy(on_1341) ? 3.2 : 5D))))).V(InvokeC(Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1470, int _argc1463, V i_1469, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
double a_1471 = 0;
double x_1472 = 0;
double y_1473 = 0;
a_1471 = ((ToNum(i_1469) * PI_41) / 3D);
x_1472 = (FdLibm.Cos(a_1471) * 9D);
y_1473 = (FdLibm.Sin(a_1471) * 9D);
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(Call(f1_23, V.Undef, ((V)((x_1472 * 0.72))))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_1473 * 0.72))))).S("\" stroke=\"#ffc93c\" stroke-width=\"0.9\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_1472)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_1473)))).S("\" r=\"2.6\" fill=\"#dff4ff\" fill-opacity=\"0.35\" stroke=\"#ffc93c\" stroke-width=\"0.8\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc1430[111], ((V)("")))).S("</g><circle r=\"2\" fill=\"#ff9d3c\" stroke=\"#c86a1a\" stroke-width=\"0.3\"/></g>");
f_1380.V(GetC(F_1461, "o", ref _ic1383[64])).S(g_1462.Str).V(GetC(F_1461, "c", ref _ic1383[65]));
}
ends_1381 = Arr();
Call(rep_24, V.Undef, ((V)(NB_1348)), Fn((V _arrowThis1481, int _argc1474, V i_1480, V _a1477, V _a1478, V _a1479, V[] _rest1475) => {
MC[] _mc1504 = _mc;
double t0_1482 = 0;
double t_1483 = 0;
Tup d_1484 = default;
Tup e1_1485 = default;
V R2_1486 = default;
double L_1487 = 0;
double sw_1488 = 0;
double rise_1489 = 0;
V at_1490 = default;
V P0_1491 = default;
V P1_1492 = default;
V P2a_1493 = default;
double r_1494 = 0;
double b_1495 = 0;
t0_1482 = ((ToNum(i_1480) * T_1342) / NB_1348);
t_1483 = ((((A0_1343 * FdLibm.Sin((((2D * PI_41) * t0_1482) / T_1342))) * PI_41) / 180D) + (PI_41 / 6D));
d_1484 = new Tup(((V)(FdLibm.Sin(t_1483))), ((V)(0D)), ((V)(FdLibm.Cos(t_1483))));
e1_1485 = new Tup(((V)(FdLibm.Cos(t_1483))), ((V)(0D)), ((V)((-FdLibm.Sin(t_1483)))));
R2_1486 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("bub").V(i_1480).End())));
L_1487 = (70D + (ToNum(Call(R2_1486, V.Undef)) * 60D));
sw_1488 = ((ToNum(Call(R2_1486, V.Undef)) - 0.5) * 40D);
rise_1489 = (30D + (ToNum(Call(R2_1486, V.Undef)) * 34D));
at_1490 = FnTup((V _arrowThis1503, int _argc1496, V s2_1502, V _a1499, V _a1500, V _a1501, V[] _rest1497) => {
return new Tup(((V)(((ToNum(d_1484.Get(0)) * (9D + (L_1487 * ToNum(s2_1502)))) + ((ToNum(e1_1485.Get(0)) * sw_1488) * ToNum(s2_1502))))), ((V)(((HY_1344 + 1D) + (rise_1489 * Pow(ToNum(s2_1502), 1.2))))), ((V)(((ToNum(d_1484.Get(2)) * (9D + (L_1487 * ToNum(s2_1502)))) + ((ToNum(e1_1485.Get(2)) * sw_1488) * ToNum(s2_1502))))));
}, 1, "", true);
P0_1491 = CallSpread1(p_1375, V.Undef, Call(at_1490, V.Undef, ((V)(0D))));
P1_1492 = CallSpread1(p_1375, V.Undef, Call(at_1490, V.Undef, ((V)(0.45))));
P2a_1493 = CallSpread1(p_1375, V.Undef, Call(at_1490, V.Undef, ((V)(1D))));
r_1494 = ((2.2 + (ToNum(Call(R2_1486, V.Undef)) * 2.6)) * ToNum(k_1376));
PushC(ends_1381, ref _mc1504[112], P2a_1493);
b_1495 = (-(T_1342 - t0_1482));
f_1380.S("<g transform=\"translate(").V(Call(P2_27, V.Undef, P0_1491)).S(")\">").V(Call(atK_53, V.Undef, ((V)("translate")), Call(pts_60, V.Undef, Arr(P0_1491, P1_1492, P2a_1493, P2a_1493)), ((V)(T_1342)), ((V)("0;0.35;0.72;1")), ((V)(b_1495)))).V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("0;1;0.95;0;0")), ((V)(T_1342)), ((V)("0;0.05;0.66;0.72;1")), ((V)(b_1495)))).S("<g>").V(Call(atK_53, V.Undef, ((V)("scale")), ((V)("0.3;1;1.05;1.3;1.3")), ((V)(T_1342)), ((V)("0;0.12;0.66;0.72;1")), ((V)(b_1495)))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(r_1494)))).S("\" fill=\"url(#bfB)\" stroke=\"#ffffff\" stroke-opacity=\"0.75\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.25 * ToNum(k_1376)))))).S("\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1494) * 0.35))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1494) * 0.4))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_1494 * 0.22))))).S("\" fill=\"#ffffff\" opacity=\"0.9\"/></g></g>");
return default;
}, 1, "", true));
defs_1382 = Add(Call(G_61, V.Undef, ((V)("bfM")), Arr(Arr(((V)(0D)), ((V)("#fbf8f1"))), Arr(((V)(0.6)), PLc_1346), Arr(((V)(1D)), ((V)("#b9b09c")))), Lit(ref _sh[89], _ln[89], ((V)(1D)), ((V)("cx=\"38%\" cy=\"32%\" r=\"70%\"")))), Call(G_61, V.Undef, ((V)("bfB")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.04))), Arr(((V)(0.7)), ((V)("#bfefff")), ((V)(0.12))), Arr(((V)(0.86)), ((V)("#ff9ee0")), ((V)(0.3))), Arr(((V)(1D)), ((V)("#7fe0ff")), ((V)(0.5)))), Lit(ref _sh[90], _ln[90], ((V)(1D)))));
return Lit(ref _sh[91], _ln[91], defs_1382, ((V)(f_1380.Str)), Call(bbOf_34, V.Undef, InvokeC(ends_1381, "concat", ref _mc1430[113], Arr(Call(p_1375, V.Undef, ((V)((-24D))), ((V)((HY_1344 + 24D))), ((V)(0D))), Call(p_1375, V.Undef, ((V)(24D)), ((V)((HY_1344 + 24D))), ((V)(0D))), Call(p_1375, V.Undef, ((V)((-20D))), ((V)((HY_1344 - 24D))), ((V)(20D))), Call(p_1375, V.Undef, ((V)(20D)), ((V)((HY_1344 - 24D))), ((V)(20D))), Call(p_1375, V.Undef, ((V)((-18D))), ((V)(0D)), ((V)(18D))), Call(p_1375, V.Undef, ((V)(18D)), ((V)(0D)), ((V)((-18D)))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1366[66]);
return D_1349;
return default;
}, 1, "", true), ref _ic77[67]);
plume_71 = Fn((V _arrowThis1519, int _argc1505, V o_1511, V dir_1512, V n_1513, V L_1514, V[] _rest1506) => {
MC[] _mc1536 = _mc;
V col_1515 = default;
V dur_1516 = default;
V k_1517 = default;
V spread_1518 = default;
col_1515 = (_argc1505 > 4 ? _rest1506[0] : V.Undef);
dur_1516 = (_argc1505 > 5 ? _rest1506[1] : V.Undef);
k_1517 = (_argc1505 > 6 ? _rest1506[2] : V.Undef);
spread_1518 = (_argc1505 > 7 ? _rest1506[3] : V.Undef);
return InvokeC(Call(rep_24, V.Undef, n_1513, Fn((V _arrowThis1527, int _argc1520, V i_1526, V _a1523, V _a1524, V _a1525, V[] _rest1521) => {
V R2_1528 = default;
double b_1529 = 0;
double sp_1530 = 0;
V ex_1531 = default;
double ey_1532 = 0;
double r0_1533 = 0;
double r1_1534 = 0;
R2_1528 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("pl").V(i_1526).V(L_1514).End())));
b_1529 = (((-ToNum(i_1526)) * ToNum(dur_1516)) / ToNum(n_1513));
sp_1530 = ((ToNum(Call(R2_1528, V.Undef)) - 0.5) * ToNum((spread_1518 is var _t1535 && Truthy(_t1535) ? _t1535 : ((V)(0.5)))));
ex_1531 = Add(GetI(o_1511, 0), ((V)((ToNum(Add(GetI(dir_1512, 0), ((V)((sp_1530 * ToNum(GetI(dir_1512, 1))))))) * ToNum(L_1514)))));
ey_1532 = (ToNum(Add(GetI(o_1511, 1), ((V)(((ToNum(GetI(dir_1512, 1)) - (sp_1530 * ToNum(GetI(dir_1512, 0)))) * ToNum(L_1514)))))) - (ToNum(L_1514) * 0.15));
r0_1533 = (2D * ToNum(k_1517));
r1_1534 = ((9D + (ToNum(Call(R2_1528, V.Undef)) * 6D)) * ToNum(k_1517));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(o_1511, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(o_1511, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(r0_1533)))).S("\" fill=\"").V(col_1515).S("\" filter=\"url(#fgB)\">").V(Call(an_31, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(o_1511, 0))).S(";").V(Call(f1_23, V.Undef, ex_1531)).End())), dur_1516, ((V)(b_1529)))).V(Call(an_31, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(o_1511, 1))).S(";").V(Call(f1_23, V.Undef, ((V)(ey_1532)))).End())), dur_1516, ((V)(b_1529)))).V(Call(an_31, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(r0_1533)))).S(";").V(Call(f1_23, V.Undef, ((V)(r1_1534)))).End())), dur_1516, ((V)(b_1529)))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.85;0.5;0")), dur_1516, ((V)(b_1529)))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _mc1536[114], ((V)("")));
}, 8, "", true);
FGD_72 = Add(Call(BLUR_33, V.Undef, ((V)("fgB")), ((V)(2.2))), Call(BLUR_33, V.Undef, ((V)("fgb")), ((V)(0.9))));
SetC(N_39, "fogMini", Fn((V _arrowThis1544, int _argc1537, V S_1543, V _a1540, V _a1541, V _a1542, V[] _rest1538) => {
IC[] _ic1572 = _ic;
V on_1545 = default;
V BK_1546 = default;
V OR_1547 = default;
V D_1548 = default;
on_1545 = Call(isOn_57, V.Undef, S_1543);
BK_1546 = ((V)("#1d1d22"));
OR_1547 = ((V)("#ff8a1e"));
D_1548 = Lit(ref _sh[92], _ln[92], ((V)(70D)), ((V)(48D)));
SetC(D_1548, "build", Fn((V _arrowThis1556, int _argc1549, V P_1555, V _a1552, V _a1553, V _a1554, V[] _rest1550) => {
MC[] _mc1571 = _mc;
V o_1557 = default;
o_1557 = Arr();
InvokeC(Arr(Arr(((V)((-20D))), ((V)((-11D)))), Arr(((V)(16D)), ((V)((-11D)))), Arr(((V)((-20D))), ((V)(11D))), Arr(((V)(16D)), ((V)(11D)))), "forEach", ref _mc1571[116], Fn((V _arrowThis1569, int _argc1558, V _a1560, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
MC[] _mc1570 = _mc;
V x_1566 = default;
V z_1568 = default;
{ V _t1564 = ListOf(_a1560);
{ V _t1565 = GetIdx(_t1564, 0D);
x_1566 = _t1565; }
{ V _t1567 = GetIdx(_t1564, 1D);
z_1568 = _t1567; }
}
return PushC(o_1557, ref _mc1570[115], Call(cyl_13, V.Undef, x_1566, ((V)(0D)), z_1568, ((V)(2D)), ((V)(3D)), ((V)("#111114")), Lit(ref _sh[93], _ln[93], ((V)(10D)))));
}, 1, "", true));
InvokeC(o_1557, "push", ref _mc1571[117], Call(box_12, V.Undef, ((V)((-2D))), ((V)(3D)), ((V)(0D)), ((V)(44D)), ((V)(20D)), ((V)(30D)), BK_1546, Call(mt_35, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(2.5))))), Call(box_12, V.Undef, ((V)((-2D))), ((V)(3.4)), ((V)(0D)), ((V)(44.6)), ((V)(3.6)), ((V)(30.6)), OR_1547, Call(pt_38, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(1D))))), Call(slabX_16, V.Undef, ((V)(20.4)), ((V)(7D)), ((V)(0D)), ((V)(1D)), ((V)(13D)), ((V)(22D)), ((V)("#2b2b31")), Call(mt_35, V.Undef, Lit(ref _sh[96], _ln[96], ((V)(1D))))));
InvokeC(o_1557, "push", ref _mc1571[118], Call(solid_11, V.Undef, Lit(ref _sh[97], _ln[97], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(15D))), ((V)(3.4)), ((V)(3.4)), ((V)(12D)), Arr(Arr(((V)(20.6)), ((V)(0D))), Arr(((V)(25D)), ((V)(0D)), ((V)(0.92)))), CH_44, ((V)("metal")), ((V)(1D)))), Call(solid_11, V.Undef, Lit(ref _sh[98], _ln[98], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(15D))), ((V)(3D)), ((V)(3D)), ((V)(12D)), Arr(Arr(((V)(25D)), ((V)(0D))), Arr(((V)(26.6)), ((V)(0D)), ((V)(0.8)))), ((V)("#c9a046")), ((V)("metal")))));
InvokeC(o_1557, "push", ref _mc1571[119], Call(box_12, V.Undef, ((V)((-14D))), ((V)(23D)), ((V)(0D)), ((V)(3D)), ((V)(6D)), ((V)(4D)), ((V)("#2a2a30")), Call(mt_35, V.Undef, Lit(ref _sh[99], _ln[99], ((V)(1D))))), Call(box_12, V.Undef, ((V)(10D)), ((V)(23D)), ((V)(0D)), ((V)(3D)), ((V)(6D)), ((V)(4D)), ((V)("#2a2a30")), Call(mt_35, V.Undef, Lit(ref _sh[100], _ln[100], ((V)(1D))))), Call(slabX_16, V.Undef, ((V)((-2D))), ((V)(28.4)), ((V)(0D)), ((V)(28D)), ((V)(3.2)), ((V)(5D)), ((V)("#2a2a30")), Call(mt_35, V.Undef, Lit(ref _sh[101], _ln[101], ((V)(1.5))))));
InvokeC(o_1557, "push", ref _mc1571[120], Call(box_12, V.Undef, ((V)((-14D))), ((V)(23D)), ((V)((-8D))), ((V)(12D)), ((V)(13D)), ((V)(11D)), ((V)("#e2d8ff")), Call(cer_37, V.Undef, Lit(ref _sh[102], _ln[102], ((V)(0.4)), ((V)(2D))))), Call(box_12, V.Undef, ((V)((-14D))), ((V)(23.4)), ((V)((-8D))), ((V)(10.6)), ((V)(8.6)), ((V)(9.6)), ((V)("#8f5bd8")), Call(cer_37, V.Undef, Lit(ref _sh[103], _ln[103], ((V)(0.82)), ((V)(1.6))))), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(36D)), ((V)((-8D))), ((V)(2.6)), ((V)(2D)), OR_1547, Call(pt_38, V.Undef, Lit(ref _sh[104], _ln[104], ((V)(12D))))));
InvokeC(o_1557, "push", ref _mc1571[121], Call(box_12, V.Undef, ((V)(28D)), ((V)(0D)), ((V)(24D)), ((V)(10D)), ((V)(3D)), ((V)(6.4)), ((V)("#26262b")), Call(mt_35, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(1.2))))), Call(cyl_13, V.Undef, ((V)(26D)), ((V)(3D)), ((V)(24D)), ((V)(1.5)), ((V)(1D)), ((V)("#e8343c")), Call(em_40, V.Undef, Lit(ref _sh[106], _ln[106], ((V)(10D))))), Call(cyl_13, V.Undef, ((V)(31D)), ((V)(3D)), ((V)(24D)), ((V)(0.7)), ((V)(0.6)), ((V)((Truthy(on_1545) ? "#ffb43c" : "#4fdc6a"))), Call(em_40, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(8D))))));
return o_1557;
return default;
}, 1, "", true), ref _ic1572[68]);
SetC(D_1548, "fx", Fn((V _arrowThis1580, int _argc1573, V c_1579, V _a1576, V _a1577, V _a1578, V[] _rest1574) => {
MC[] _mc1598 = _mc;
IC[] _ic1589 = _ic;
V p_1581 = default;
V k_1582 = default;
JsStrBuf f_1583 = null;
V SD_1584 = default;
JsStrBuf g_1585 = null;
V rm_1586 = default;
V bd_1587 = default;
V nz_1588 = default;
p_1581 = GetC(c_1579, "p", ref _ic1589[69]);
k_1582 = GetC(c_1579, "k", ref _ic1589[70]);
f_1583 = JsStrBuf.Local("");
SD_1584 = Call(plane_29, V.Undef, p_1581, ((V)(15.3)), ((V)(22D)), ((V)((-22D))));
g_1585 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"2\" y=\"3.6\" width=\"40\" height=\"12\" rx=\"1\" fill=\"#26262c\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis1597, int _argc1590, V i_1596, V _a1593, V _a1594, V _a1595, V[] _rest1591) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N((4D + (ToNum(i_1596) * 2.4))).S("\" y=\"5.4\" width=\"1.1\" height=\"8.4\" rx=\"0.5\" fill=\"#0c0c0f\"/>").End()));
}, 1, "", true)), "join", ref _mc1598[122], ((V)("")))).End());
g_1585.S("<circle cx=\"31.5\" cy=\"9.4\" r=\"5.2\" fill=\"").V(OR_1547).S("\" stroke=\"#b85a10\" stroke-width=\"0.4\"/><path d=\"M31.5 4.2q1.2-1.4 2.2-0.6\" stroke=\"#3a7a2a\" stroke-width=\"0.8\" fill=\"none\"/><path d=\"M29 8l1.4-1.4 1.4 1.4zM32.4 8l1.4-1.4 1.4 1.4zM28.6 11q2.9 2.4 5.8 0l-1 0.8-0.9-0.6-0.9 0.6-0.9-0.6-0.9 0.6z\" fill=\"#2a1406\"/>");
g_1585.S("<path d=\"M22 6q1.4-1.2 2.6 0q1.2-1.2 2.6 0q-1.3 0.2-2.6 1.4q-1.3-1.2-2.6-1.4z\" fill=\"#0c0c0f\"/><path d=\"M38 14q1-0.9 2 0q1-0.9 2 0q-1 0.2-2 1q-1-0.8-2-1z\" fill=\"#0c0c0f\"/>");
g_1585.S("<circle cx=\"40\" cy=\"6\" r=\"0.9\" fill=\"").S((Truthy(on_1545) ? "#ffb43c" : "#4fdc6a")).S("\">").V((Truthy(on_1545) ? Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.2")), ((V)(0.6))) : ((V)("")))).S("</circle>");
f_1583.S("<g transform=\"").V(SD_1584).S("\">").S(g_1585.Str).S("</g>");
rm_1586 = Call(p_1581, V.Undef, ((V)(28D)), ((V)(1.5)), ((V)(21D)));
bd_1587 = Call(p_1581, V.Undef, ((V)((-6D))), ((V)(3.5)), ((V)(15.4)));
f_1583.S("<path d=\"M").V(Call(P2_27, V.Undef, rm_1586)).S("Q").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetI(rm_1586, 0), GetI(bd_1587, 0))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((Max(ToNum(GetI(rm_1586, 1)), ToNum(GetI(bd_1587, 1))) + (10D * ToNum(k_1582))))))).S(" ").V(Call(P2_27, V.Undef, bd_1587)).S("\" fill=\"none\" stroke=\"#111114\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1582)))))).S("\"/>");
nz_1588 = Call(p_1581, V.Undef, ((V)(27D)), ((V)(15D)), ((V)(0D)));
f_1583.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(nz_1588, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(nz_1588, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((1.7 * ToNum(k_1582)))))).S("\" fill=\"#0c0c0f\"/>");
if (Truthy(on_1545)) {
Tup o0_1599 = default;
Tup dv_1600 = default;
double L_1601 = 0;
o0_1599 = CallT(p_1581, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dv_1600 = CallT(p_1581, V.Undef, ((V)(1D)), ((V)(0.05)), ((V)(0.3)));
L_1601 = Hypot((ToNum(dv_1600.Get(0)) - ToNum(o0_1599.Get(0))), (ToNum(dv_1600.Get(1)) - ToNum(o0_1599.Get(1))));
f_1583.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(nz_1588, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(nz_1588, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_1582)))))).S("\" fill=\"#ffb43c\" opacity=\"0.5\" filter=\"url(#fgb)\"/>").V(Call(plume_71, V.Undef, nz_1588, Arr(((V)(((ToNum(dv_1600.Get(0)) - ToNum(o0_1599.Get(0))) / L_1601))), ((V)(((ToNum(dv_1600.Get(1)) - ToNum(o0_1599.Get(1))) / L_1601)))), ((V)(7D)), ((V)((34D * ToNum(k_1582)))), ((V)("#eef1f6")), ((V)(1.6)), k_1582, ((V)(0.5))));
}
return Lit(ref _sh[108], _ln[108], FGD_72, ((V)(f_1583.Str)), Call(bbOf_34, V.Undef, Arr(Call(p_1581, V.Undef, ((V)((-26D))), ((V)(40D)), ((V)((-18D)))), Call(p_1581, V.Undef, ((V)(28D)), ((V)(0D)), ((V)(30D))), Call(p_1581, V.Undef, ((V)((-26D))), ((V)(0D)), ((V)(18D))), Call(p_1581, V.Undef, ((V)(70D)), ((V)(30D)), ((V)(20D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1572[71]);
return D_1548;
return default;
}, 1, "", true), ref _ic77[72]);
SetC(N_39, "hazer", Fn((V _arrowThis1609, int _argc1602, V S_1608, V _a1605, V _a1606, V _a1607, V[] _rest1603) => {
IC[] _ic1659 = _ic;
V on_1610 = default;
V UV_1611 = default;
V D_1612 = default;
on_1610 = Call(isOn_57, V.Undef, S_1608);
UV_1611 = ((V)("#9a6bff"));
D_1612 = Lit(ref _sh[109], _ln[109], ((V)(130D)), ((V)(80D)));
SetC(D_1612, "build", Fn((V _arrowThis1620, int _argc1613, V P_1619, V _a1616, V _a1617, V _a1618, V[] _rest1614) => {
MC[] _mc1640 = _mc;
V o_1621 = default;
o_1621 = Arr(Call(box_12, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(0D)), ((V)(64D)), ((V)(18D)), ((V)(40D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[110], _ln[110], ((V)(1.5))))), Call(box_12, V.Undef, ((V)((-14D))), ((V)(8.4)), ((V)(20.2)), ((V)(64D)), ((V)(1.2)), ((V)(0.6)), ((V)("#9aa3a8")), Call(mt_35, V.Undef, Lit(ref _sh[111], _ln[111], ((V)(0.3))))));
InvokeC(Arr(((V)((-44D))), ((V)(16D))), "forEach", ref _mc1640[125], Fn((V _arrowThis1629, int _argc1622, V x_1628, V _a1625, V _a1626, V _a1627, V[] _rest1623) => {
MC[] _mc1639 = _mc;
return InvokeC(Arr(((V)((-19D))), ((V)(19D))), "forEach", ref _mc1639[124], Fn((V _arrowThis1637, int _argc1630, V z_1636, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
MC[] _mc1638 = _mc;
return PushC(o_1621, ref _mc1638[123], Call(box_12, V.Undef, Add(x_1628, ((V)((LtN(x_1628, 0D) ? 1.6 : (-1.6))))), ((V)(0D)), z_1636, ((V)(3.6)), ((V)(18D)), ((V)(3.6)), ((V)("#b9c0c6")), Call(mt_35, V.Undef, Lit(ref _sh[112], _ln[112], ((V)(0.8)), ((V)(1D))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-30D))), ((V)(2D))), "forEach", ref _mc1640[127], Fn((V _arrowThis1648, int _argc1641, V x_1647, V _a1644, V _a1645, V _a1646, V[] _rest1642) => {
MC[] _mc1649 = _mc;
return PushC(o_1621, ref _mc1649[126], Call(slab_15, V.Undef, x_1647, ((V)(10.6)), ((V)(20.6)), ((V)(6D)), ((V)(3D)), ((V)(0.8)), ((V)("#b9c0c6")), Call(mt_35, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(0.6)), ((V)(1D))))));
}, 1, "", true));
InvokeC(o_1621, "push", ref _mc1640[128], Call(box_12, V.Undef, ((V)((-16D))), ((V)(18D)), ((V)(0D)), ((V)(52D)), ((V)(26D)), ((V)(34D)), ((V)("#18191d")), Call(mt_35, V.Undef, Lit(ref _sh[114], _ln[114], ((V)(2.5))))), Call(slabX_16, V.Undef, ((V)(10.4)), ((V)(21D)), ((V)(0D)), ((V)(0.8)), ((V)(20D)), ((V)(26D)), ((V)("#22242a")), Call(mt_35, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(1D))))), Call(slabX_16, V.Undef, ((V)((-16D))), ((V)(44D)), ((V)((-12D))), ((V)(30D)), ((V)(3D)), ((V)(4D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(1.2))))), Call(slabX_16, V.Undef, ((V)((-16D))), ((V)(44D)), ((V)(12D)), ((V)(30D)), ((V)(3D)), ((V)(4D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(1.2))))));
InvokeC(o_1621, "push", ref _mc1640[129], Call(box_12, V.Undef, ((V)((-46D))), ((V)(18D)), ((V)((-8D))), ((V)(10D)), ((V)(18D)), ((V)(10D)), ((V)("#f4f6f8")), Call(cer_37, V.Undef, Lit(ref _sh[118], _ln[118], ((V)(3D)), ((V)(0.92))))), Call(box_12, V.Undef, ((V)((-46D))), ((V)(18.4)), ((V)((-8D))), ((V)(9D)), ((V)(9D)), ((V)(9D)), ((V)("#bfe4ff")), Call(cer_37, V.Undef, Lit(ref _sh[119], _ln[119], ((V)(2.6)), ((V)(0.7))))), Call(cyl_13, V.Undef, ((V)((-46D))), ((V)(36D)), ((V)((-8D))), ((V)(2.4)), ((V)(2.4)), ((V)("#3f7fc8")), Call(pt_38, V.Undef, Lit(ref _sh[120], _ln[120], ((V)(10D))))));
InvokeC(Arr(((V)((-24D))), ((V)(24D))), "forEach", ref _mc1640[130], Fn((V _arrowThis1657, int _argc1650, V z_1656, V _a1653, V _a1654, V _a1655, V[] _rest1651) => {
double x_1658 = 0;
x_1658 = 44D;
Invoke(o_1621, "push", Call(cyl_13, V.Undef, ((V)(x_1658)), ((V)(0D)), z_1656, ((V)(8D)), ((V)(1.6)), ((V)("#1d1e22")), Call(mt_35, V.Undef, Lit(ref _sh[121], _ln[121], ((V)(18D))))), Call(cyl_13, V.Undef, ((V)(x_1658)), ((V)(1.6)), z_1656, ((V)(1.5)), ((V)(28D)), ((V)("#3a3c44")), Call(mt_35, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(8D))))), Call(box_12, V.Undef, ((V)(x_1658)), ((V)(28D)), z_1656, ((V)(18D)), ((V)(3D)), ((V)(3D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(x_1658)), ((V)(30D)), z_1656, ((V)(7.4)), ((V)(13D)), ((V)("#141418")), Call(mt_35, V.Undef, Lit(ref _sh[124], _ln[124], ((V)(20D))))), Call(cyl_13, V.Undef, ((V)(x_1658)), ((V)(32D)), z_1656, ((V)(8.2)), ((V)(1.2)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[125], _ln[125], ((V)(20D))))), Call(cyl_13, V.Undef, ((V)(x_1658)), ((V)(37D)), z_1656, ((V)(8.2)), ((V)(1.2)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[126], _ln[126], ((V)(20D))))), Call(cyl_13, V.Undef, ((V)(x_1658)), ((V)(43D)), z_1656, ((V)(6.6)), ((V)(0.8)), ((V)((Truthy(on_1610) ? "#c9a6ff" : "#3a2a6a"))), Call(em_40, V.Undef, Lit(ref _sh[127], _ln[127], ((V)(18D))))));
return default;
}, 1, "", true));
return o_1621;
return default;
}, 1, "", true), ref _ic1659[73]);
SetC(D_1612, "fx", Fn((V _arrowThis1667, int _argc1660, V c_1666, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
MC[] _mc1684 = _mc;
IC[] _ic1675 = _ic;
V p_1668 = default;
V k_1669 = default;
JsStrBuf f_1670 = null;
JsStrBuf un_1671 = null;
V FR_1672 = default;
V LC_1673 = default;
V defs_1674 = default;
p_1668 = GetC(c_1666, "p", ref _ic1675[74]);
k_1669 = GetC(c_1666, "k", ref _ic1675[75]);
f_1670 = new JsStrBuf("");
un_1671 = new JsStrBuf("");
FR_1672 = Call(surf_55, V.Undef, p_1668, Arr(((V)(10.9)), ((V)(31D)), ((V)(13D))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_1670.S("<g transform=\"").V(FR_1672).S("\"><circle cx=\"13\" cy=\"0\" r=\"9\" fill=\"#0a0a0d\"/><g transform=\"translate(13 0)\"><g>").V((Truthy(on_1610) ? Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(0.25))) : ((V)("")))).V(InvokeC(Call(rep_24, V.Undef, ((V)(5D)), Fn((V _arrowThis1683, int _argc1676, V i_1682, V _a1679, V _a1680, V _a1681, V[] _rest1677) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0C3 -3 7.6 -3 8 0C6 1.6 3 1.2 0 0Z\" fill=\"#3a3c44\" transform=\"rotate(").N((ToNum(i_1682) * 72D)).S(")\"/>").End()));
}, 1, "", true)), "join", ref _mc1684[131], ((V)("")))).S("</g>").V(InvokeC(Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis1692, int _argc1685, V i_1691, V _a1688, V _a1689, V _a1690, V[] _rest1686) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").N((2.2 + (ToNum(i_1691) * 2.2))).S("\" fill=\"none\" stroke=\"#6a6f78\" stroke-width=\"0.45\"/>").End()));
}, 1, "", true)), "join", ref _mc1684[132], ((V)("")))).S("<path d=\"M-9 0H9M0 -9V9\" stroke=\"#6a6f78\" stroke-width=\"0.45\"/></g></g>");
LC_1673 = Call(plane_29, V.Undef, p_1668, ((V)(17.4)), ((V)(40D)), ((V)((-38D))));
f_1670.S("<g transform=\"").V(LC_1673).S("\"><rect x=\"2\" y=\"2\" width=\"20\" height=\"8\" rx=\"1\" fill=\"#0a1830\"/><text x=\"12\" y=\"7.6\" text-anchor=\"middle\" font-family=\"Courier New, monospace\" font-weight=\"700\" font-size=\"3.6\" fill=\"#6ac8ff\">").S((Truthy(on_1610) ? "HAZE 80%" : "READY")).V((Truthy(on_1610) ? Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.6")), ((V)(0.8))) : ((V)("")))).S("</text><rect x=\"26\" y=\"3\" width=\"4\" height=\"2.4\" rx=\"0.6\" fill=\"#3a3c44\"/><rect x=\"31\" y=\"3\" width=\"4\" height=\"2.4\" rx=\"0.6\" fill=\"#3a3c44\"/><circle cx=\"40\" cy=\"5\" r=\"1\" fill=\"").S((Truthy(on_1610) ? "#4fdc6a" : "#ff9d3c")).S("\"/>").S("<text x=\"2\" y=\"16\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"3\" fill=\"#9aa3a8\" letter-spacing=\"0.6\">HZ-1500</text></g>");
InvokeC(Arr(((V)((-24D))), ((V)(24D))), "forEach", ref _mc1684[134], Fn((V _arrowThis1701, int _argc1693, V z_1699, V i_1700, V _a1697, V _a1698, V[] _rest1694) => {
MC[] _mc1716 = _mc;
Tup o_1702 = default;
o_1702 = CallT(p_1668, V.Undef, ((V)(44D)), ((V)(44D)), z_1699);
if (Truthy(on_1610)) {
double L_1703 = 0;
Tup fl_1704 = default;
L_1703 = (120D * ToNum(k_1669));
f_1670.S("<g opacity=\"0.75\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.75;0.5;0.75")), ((V)(1.4)), ((V)(((-ToNum(i_1700)) * 0.7))))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1702.Get(0)) - (6D * ToNum(k_1669))))))).S(" ").V(Call(f1_23, V.Undef, o_1702.Get(1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1702.Get(0)) - (38D * ToNum(k_1669))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1702.Get(1)) - L_1703))))).S("L").V(Call(f1_23, V.Undef, Add(o_1702.Get(0), ((V)((38D * ToNum(k_1669))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1702.Get(1)) - L_1703))))).S("L").V(Call(f1_23, V.Undef, Add(o_1702.Get(0), ((V)((6D * ToNum(k_1669))))))).S(" ").V(Call(f1_23, V.Undef, o_1702.Get(1))).S("Z\" fill=\"url(#hzU)\"/></g>").V(InvokeC(Call(rep_24, V.Undef, ((V)(12D)), Fn((V _arrowThis1712, int _argc1705, V j_1711, V _a1708, V _a1709, V _a1710, V[] _rest1706) => {
V R2_1713 = default;
V x_1714 = default;
double y_1715 = 0;
R2_1713 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("uv").V(i_1700).V(j_1711).End())));
x_1714 = Add(o_1702.Get(0), ((V)((((ToNum(Call(R2_1713, V.Undef)) - 0.5) * 56D) * ToNum(k_1669)))));
y_1715 = (ToNum(o_1702.Get(1)) - ((20D + (ToNum(Call(R2_1713, V.Undef)) * 90D)) * ToNum(k_1669)));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, x_1714)).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_1715)))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_1669)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#d9ff4f")), ((V)("#ff4fb8")), ((V)("#3ff0ff"))), (ToNum(j_1711) % 3D))).S("\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0;1;0")), Call(n4_26, V.Undef, Add(((V)(1.2)), Call(R2_1713, V.Undef))), ((V)(((-ToNum(Call(R2_1713, V.Undef))) * 2D))))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _mc1716[133], ((V)(""))));
fl_1704 = CallT(p_1668, V.Undef, ((V)(44D)), ((V)(0D)), z_1699);
un_1671.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1704.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1704.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((40D * ToNum(k_1669)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((40D * ToNum(k_1669)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(UV_1611).S("\" opacity=\"0.3\" filter=\"url(#fgB)\"/>");
}
f_1670.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, o_1702.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, o_1702.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((6.6 * ToNum(k_1669)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((6.6 * ToNum(k_1669)) * ToNum(SA_42)))))).S("\" fill=\"").S((Truthy(on_1610) ? "#e2d4ff" : "#4a3a7a")).S("\" opacity=\"0.9\"/>");
return default;
}, 2, "", true));
if (Truthy(on_1610)) {
Tup o0_1717 = default;
Tup dv_1718 = default;
double L_1719 = 0;
o0_1717 = CallT(p_1668, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dv_1718 = CallT(p_1668, V.Undef, ((V)(1D)), ((V)(0.1)), ((V)(0.35)));
L_1719 = Hypot((ToNum(dv_1718.Get(0)) - ToNum(o0_1717.Get(0))), (ToNum(dv_1718.Get(1)) - ToNum(o0_1717.Get(1))));
f_1670.V(Call(plume_71, V.Undef, Call(p_1668, V.Undef, ((V)(12D)), ((V)(31D)), ((V)(0D))), Arr(((V)(((ToNum(dv_1718.Get(0)) - ToNum(o0_1717.Get(0))) / L_1719))), ((V)(((ToNum(dv_1718.Get(1)) - ToNum(o0_1717.Get(1))) / L_1719)))), ((V)(9D)), ((V)((40D * ToNum(k_1669)))), ((V)("#efeaff")), ((V)(2.2)), k_1669, ((V)(0.9))));
}
defs_1674 = Add(FGD_72, Call(G_61, V.Undef, ((V)("hzU")), Arr(Arr(((V)(0D)), UV_1611, ((V)(0.7))), Arr(((V)(1D)), UV_1611, ((V)(0D)))), Lit(ref _sh[128], _ln[128], ((V)("x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"")))));
return Lit(ref _sh[129], _ln[129], defs_1674, ((V)(un_1671.Str)), ((V)(f_1670.Str)), Call(bbOf_34, V.Undef, Arr(Call(p_1668, V.Undef, ((V)((-52D))), ((V)(46D)), ((V)((-22D)))), Call(p_1668, V.Undef, ((V)(54D)), ((V)(44D)), ((V)(32D))), Call(p_1668, V.Undef, ((V)((-48D))), ((V)(0D)), ((V)(22D))), Call(p_1668, V.Undef, ((V)(56D)), ((V)(0D)), ((V)((-32D)))), (Truthy(on_1610) ? Call(p_1668, V.Undef, ((V)(44D)), ((V)(160D)), ((V)(0D))) : Call(p_1668, V.Undef, ((V)(44D)), ((V)(46D)), ((V)(0D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1659[76]);
return D_1612;
return default;
}, 1, "", true), ref _ic77[77]);
SetC(N_39, "cryoJets", Fn((V _arrowThis1727, int _argc1720, V S_1726, V _a1723, V _a1724, V _a1725, V[] _rest1721) => {
IC[] _ic1750 = _ic;
V on_1728 = default;
V JX_1729 = default;
double JZ_1730 = 0;
V D_1731 = default;
on_1728 = Call(isOn_57, V.Undef, S_1726);
JX_1729 = Arr(((V)((-40D))), ((V)(40D)));
JZ_1730 = 10D;
D_1731 = Lit(ref _sh[130], _ln[130], ((V)(130D)), ((V)(76D)));
SetC(D_1731, "build", Fn((V _arrowThis1739, int _argc1732, V P_1738, V _a1735, V _a1736, V _a1737, V[] _rest1733) => {
MC[] _mc1749 = _mc;
V o_1740 = default;
o_1740 = Arr();
InvokeC(JX_1729, "forEach", ref _mc1749[135], Fn((V _arrowThis1748, int _argc1741, V x_1747, V _a1744, V _a1745, V _a1746, V[] _rest1742) => {
return Invoke(o_1740, "push", Call(box_12, V.Undef, x_1747, ((V)(0D)), ((V)(JZ_1730)), ((V)(22D)), ((V)(3D)), ((V)(22D)), ((V)("#1d1e22")), Call(mt_35, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(1.5))))), Call(box_12, V.Undef, x_1747, ((V)(3D)), ((V)(JZ_1730)), ((V)(12D)), ((V)(24D)), ((V)(12D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[132], _ln[132], ((V)(2D))))), Call(slab_15, V.Undef, x_1747, ((V)(14D)), ((V)((JZ_1730 + 6.1))), ((V)(8D)), ((V)(6D)), ((V)(0.4)), ((V)("#3f7fc8")), Call(pt_38, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(0.8))))), Call(cyl_13, V.Undef, x_1747, ((V)(27D)), ((V)(JZ_1730)), ((V)(3D)), ((V)(14D)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[134], _ln[134], ((V)(12D)), ((V)(1D))))), Call(cyl_13, V.Undef, x_1747, ((V)(41D)), ((V)(JZ_1730)), ((V)(3.2)), ((V)(5D)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(12D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1.3))))))), Call(cyl_13, V.Undef, x_1747, ((V)(46D)), ((V)(JZ_1730)), ((V)(2.2)), ((V)(0.4)), ((V)("#0c0c10")), Lit(ref _sh[136], _ln[136], ((V)(10D)))));
}, 1, "", true));
Invoke(o_1740, "push", Call(cyl_13, V.Undef, ((V)((-4D))), ((V)(0D)), ((V)((-22D))), ((V)(9.4)), ((V)(76D)), ((V)("#7f8f9c")), Call(mt_35, V.Undef, Lit(ref _sh[137], _ln[137], ((V)(22D)), ((V)(1D))))), Call(ball_14, V.Undef, ((V)((-4D))), ((V)(76D)), ((V)((-22D))), ((V)(9.4)), ((V)("#7f8f9c")), Call(mt_35, V.Undef, Lit(ref _sh[138], _ln[138], ((V)(0.5)), ((V)(5D)), ((V)(22D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)((-4D))), ((V)(44D)), ((V)((-22D))), ((V)(9.8)), ((V)(2D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[139], _ln[139], ((V)(22D))))), Call(cyl_13, V.Undef, ((V)((-4D))), ((V)(80D)), ((V)((-22D))), ((V)(2.4)), ((V)(6D)), GOLD_45, Call(mt_35, V.Undef, Lit(ref _sh[140], _ln[140], ((V)(10D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)((-4D))), ((V)(85D)), ((V)((-22D))), ((V)(8D)), ((V)(2D)), ((V)(2D)), GOLD_45, Call(mt_35, V.Undef, Lit(ref _sh[141], _ln[141], ((V)(0.6))))), Call(disc_18, V.Undef, ((V)((-4D))), ((V)(84D)), ((V)((-19.6))), ((V)(3D)), ((V)(1D)), ((V)("#f4f6f8")), Lit(ref _sh[142], _ln[142], ((V)(14D)))));
Invoke(o_1740, "push", Call(box_12, V.Undef, ((V)(6D)), ((V)(0D)), ((V)(24D)), ((V)(16D)), ((V)(3D)), ((V)(16D)), ((V)("#1d1e22")), Call(mt_35, V.Undef, Lit(ref _sh[143], _ln[143], ((V)(1.5))))), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(3D)), ((V)(24D)), ((V)(5D)), ((V)(30D)), ((V)("#161618")), Call(mt_35, V.Undef, Lit(ref _sh[144], _ln[144], ((V)(18D))))), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(10D)), ((V)(24D)), ((V)(5.4)), ((V)(1.6)), GOLD_45, Call(mt_35, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(18D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(24D)), ((V)(24D)), ((V)(5.4)), ((V)(1.6)), GOLD_45, Call(mt_35, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(18D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(33D)), ((V)(24D)), ((V)(5.8)), ((V)(2D)), GOLD_45, Call(mt_35, V.Undef, Lit(ref _sh[147], _ln[147], ((V)(18D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(34.6)), ((V)(24D)), ((V)(4D)), ((V)(0.5)), ((V)("#0c0c10")), Lit(ref _sh[148], _ln[148], ((V)(14D)))));
return o_1740;
return default;
}, 1, "", true), ref _ic1750[78]);
SetC(D_1731, "fx", Fn((V _arrowThis1758, int _argc1751, V c_1757, V _a1754, V _a1755, V _a1756, V[] _rest1752) => {
MC[] _mc1777 = _mc;
IC[] _ic1767 = _ic;
V p_1759 = default;
V k_1760 = default;
JsStrBuf f_1761 = null;
JsStrBuf un_1762 = null;
V t0_1763 = default;
V gg_1764 = default;
V cm_1765 = default;
V defs_1766 = default;
p_1759 = GetC(c_1757, "p", ref _ic1767[79]);
k_1760 = GetC(c_1757, "k", ref _ic1767[80]);
f_1761 = new JsStrBuf("");
un_1762 = new JsStrBuf("");
t0_1763 = Call(p_1759, V.Undef, ((V)((-4D))), ((V)(2D)), ((V)((-14D))));
InvokeC(JX_1729, "forEach", ref _mc1777[136], Fn((V _arrowThis1775, int _argc1768, V x_1774, V _a1771, V _a1772, V _a1773, V[] _rest1769) => {
V j_1776 = default;
j_1776 = Call(p_1759, V.Undef, x_1774, ((V)(2D)), ((V)((JZ_1730 - 8D))));
f_1761.S("<path d=\"M").V(Call(P2_27, V.Undef, t0_1763)).S("Q").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetI(t0_1763, 0), GetI(j_1776, 0))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((Max(ToNum(GetI(t0_1763, 1)), ToNum(GetI(j_1776, 1))) + (8D * ToNum(k_1760))))))).S(" ").V(Call(P2_27, V.Undef, j_1776)).S("\" fill=\"none\" stroke=\"#0e0e12\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1760)))))).S("\"/><path d=\"M").V(Call(P2_27, V.Undef, t0_1763)).S("Q").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetI(t0_1763, 0), GetI(j_1776, 0))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((Max(ToNum(GetI(t0_1763, 1)), ToNum(GetI(j_1776, 1))) + (8D * ToNum(k_1760))))))).S(" ").V(Call(P2_27, V.Undef, j_1776)).S("\" fill=\"none\" stroke=\"#5a5f6a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1760)))))).S("\"/>");
return default;
}, 1, "", true));
gg_1764 = Call(p_1759, V.Undef, ((V)((-4D))), ((V)(84D)), ((V)((-19D))));
f_1761.S("<path d=\"M").V(Call(P2_27, V.Undef, gg_1764)).S("l").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1760)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-1.2) * ToNum(k_1760)))))).S("\" stroke=\"#e8343c\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1760)))))).S("\"/>");
cm_1765 = Call(p_1759, V.Undef, ((V)(6D)), ((V)(35D)), ((V)(24D)));
Call(rep_24, V.Undef, ((V)(8D)), Fn((V _arrowThis1785, int _argc1778, V i_1784, V _a1781, V _a1782, V _a1783, V[] _rest1779) => {
V R2_1786 = default;
R2_1786 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("cf").V(i_1784).End())));
f_1761.S("<rect x=\"").V(Call(f1_23, V.Undef, Add(GetI(cm_1765, 0), ((V)((((ToNum(Call(R2_1786, V.Undef)) - 0.5) * 6D) * ToNum(k_1760))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(cm_1765, 1)) - ((ToNum(Call(R2_1786, V.Undef)) * 1.5) * ToNum(k_1760))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1760)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1760)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#ff4f6a")), ((V)("#ffd84f")), ((V)("#3ff0ff")), ((V)("#7dff6a"))), (ToNum(i_1784) % 4D))).S("\"/>");
return default;
}, 1, "", true));
if (Truthy(on_1728)) {
InvokeC(JX_1729, "forEach", ref _mc1777[138], Fn((V _arrowThis1795, int _argc1787, V x_1793, V i_1794, V _a1791, V _a1792, V[] _rest1788) => {
MC[] _mc1809 = _mc;
Tup o_1796 = default;
double H_1797 = 0;
Tup fl_1798 = default;
o_1796 = CallT(p_1759, V.Undef, x_1793, ((V)(46D)), ((V)(JZ_1730)));
H_1797 = (130D * ToNum(k_1760));
f_1761.S("<g>").V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("0;1;1;0;0")), ((V)(2.4)), ((V)("0;0.04;0.28;0.42;1")), ((V)(((-ToNum(i_1794)) * 0.08))))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1796.Get(0)) - (2D * ToNum(k_1760))))))).S(" ").V(Call(f1_23, V.Undef, o_1796.Get(1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1796.Get(0)) - (16D * ToNum(k_1760))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1796.Get(1)) - H_1797))))).S("Q").V(Call(f1_23, V.Undef, o_1796.Get(0))).S(" ").V(Call(f1_23, V.Undef, ((V)(((ToNum(o_1796.Get(1)) - H_1797) - (14D * ToNum(k_1760))))))).S(" ").V(Call(f1_23, V.Undef, Add(o_1796.Get(0), ((V)((16D * ToNum(k_1760))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1796.Get(1)) - H_1797))))).S("L").V(Call(f1_23, V.Undef, Add(o_1796.Get(0), ((V)((2D * ToNum(k_1760))))))).S(" ").V(Call(f1_23, V.Undef, o_1796.Get(1))).S("Z\" fill=\"url(#cjP)\" filter=\"url(#fgb)\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis1806, int _argc1799, V j_1805, V _a1802, V _a1803, V _a1804, V[] _rest1800) => {
double y_1807 = 0;
double w_1808 = 0;
y_1807 = (ToNum(o_1796.Get(1)) - (H_1797 * (0.2 + (ToNum(j_1805) * 0.12))));
w_1808 = ((5D + (ToNum(j_1805) * 2D)) * ToNum(k_1760));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, Add(o_1796.Get(0), ((V)(((NumTruthy((ToNum(j_1805) % 2D)) ? 2D : (-2D)) * ToNum(k_1760))))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_1807)))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(w_1808)))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((w_1808 * 0.7))))).S("\" fill=\"#ffffff\" opacity=\"0.55\" filter=\"url(#fgB)\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc1809[137], ((V)("")))).S("</g>");
fl_1798 = CallT(p_1759, V.Undef, x_1793, ((V)(0D)), ((V)(JZ_1730)));
un_1762.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1798.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1798.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((34D * ToNum(k_1760)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((34D * ToNum(k_1760)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"#bfe8ff\" opacity=\"0.4\" filter=\"url(#fgB)\"/>");
return default;
}, 2, "", true));
Call(rep_24, V.Undef, ((V)(26D)), Fn((V _arrowThis1817, int _argc1810, V i_1816, V _a1813, V _a1814, V _a1815, V[] _rest1811) => {
V R2_1818 = default;
double vx_1819 = 0;
double H_1820 = 0;
V x1_1821 = default;
double y1_1822 = 0;
V x2_1823 = default;
double y2_1824 = 0;
double b_1825 = 0;
R2_1818 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("cft").V(i_1816).End())));
vx_1819 = (((ToNum(Call(R2_1818, V.Undef)) - 0.5) * 120D) * ToNum(k_1760));
H_1820 = ((90D + (ToNum(Call(R2_1818, V.Undef)) * 70D)) * ToNum(k_1760));
x1_1821 = Add(GetI(cm_1765, 0), ((V)((vx_1819 * 0.5))));
y1_1822 = (ToNum(GetI(cm_1765, 1)) - H_1820);
x2_1823 = Add(GetI(cm_1765, 0), ((V)(vx_1819)));
y2_1824 = ((ToNum(GetI(cm_1765, 1)) - (H_1820 * 0.3)) + ((ToNum(Call(R2_1818, V.Undef)) * 30D) * ToNum(k_1760)));
b_1825 = ((-1.2) - (ToNum(Call(R2_1818, V.Undef)) * 0.1));
f_1761.S("<rect x=\"0\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1760)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1760)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#ff4f6a")), ((V)("#ffd84f")), ((V)("#3ff0ff")), ((V)("#7dff6a")), ((V)("#b04bff")), ((V)("#ffffff"))), (ToNum(i_1816) % 6D))).S("\">").V(Call(atK_53, V.Undef, ((V)("translate")), Call(pts_60, V.Undef, Arr(cm_1765, cm_1765, Arr(x1_1821, ((V)(y1_1822))), Arr(x2_1823, ((V)(y2_1824))), Arr(x2_1823, ((V)(y2_1824))))), ((V)(2.4)), ((V)("0;0.5;0.66;0.98;1")), ((V)(b_1825)))).V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("0;0;1;0.9;0")), ((V)(2.4)), ((V)("0;0.5;0.52;0.95;1")), ((V)(b_1825)))).S("</rect>");
return default;
}, 1, "", true));
}
defs_1766 = Add(FGD_72, Call(G_61, V.Undef, ((V)("cjP")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.95))), Arr(((V)(0.7)), ((V)("#e6f6ff")), ((V)(0.55))), Arr(((V)(1D)), ((V)("#e6f6ff")), ((V)(0D)))), Lit(ref _sh[149], _ln[149], ((V)("x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"")))));
return Lit(ref _sh[150], _ln[150], defs_1766, ((V)(un_1762.Str)), ((V)(f_1761.Str)), Call(bbOf_34, V.Undef, Arr(Call(p_1759, V.Undef, ((V)((-58D))), ((V)(0D)), ((V)(24D))), Call(p_1759, V.Undef, ((V)(58D)), ((V)(0D)), ((V)(24D))), Call(p_1759, V.Undef, ((V)((-14D))), ((V)(90D)), ((V)((-32D)))), Call(p_1759, V.Undef, ((V)(56D)), ((V)(50D)), ((V)((-4D)))), (Truthy(on_1728) ? Call(p_1759, V.Undef, ((V)(0D)), ((V)(190D)), ((V)(0D))) : Call(p_1759, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)))), (Truthy(on_1728) ? Call(p_1759, V.Undef, ((V)((-90D))), ((V)(120D)), ((V)(20D))) : Call(p_1759, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)))), (Truthy(on_1728) ? Call(p_1759, V.Undef, ((V)(90D)), ((V)(120D)), ((V)(20D))) : Call(p_1759, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1750[81]);
return D_1731;
return default;
}, 1, "", true), ref _ic77[82]);
SetC(N_39, "mistMatrix", Fn((V _arrowThis1833, int _argc1826, V S_1832, V _a1829, V _a1830, V _a1831, V[] _rest1827) => {
MC[] _mc1887 = _mc;
IC[] _ic1855 = _ic;
V on_1834 = default;
V ICE_1835 = default;
V RINGS_1836 = default;
V D_1837 = default;
on_1834 = Call(isOn_57, V.Undef, S_1832);
ICE_1835 = ((V)("#e6f7ff"));
RINGS_1836 = Arr(Arr(((V)(82D)), ((V)(18D)), ((V)(0D))), Arr(((V)(96D)), ((V)(15D)), ((V)(0.9))), Arr(((V)(108D)), ((V)(11D)), ((V)(1.7))));
D_1837 = Lit(ref _sh[151], _ln[151], ((V)(96D)), ((V)(96D)));
SetC(D_1837, "build", Fn((V _arrowThis1845, int _argc1838, V P_1844, V _a1841, V _a1842, V _a1843, V[] _rest1839) => {
MC[] _mc1854 = _mc;
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(33D)), ((V)(3.4)), ((V)("#0c0b10")), Call(cer_37, V.Undef, Lit(ref _sh[152], _ln[152], ((V)(30D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)), ((V)(31D)), ((V)(10D)), OB2_49, Call(cer_37, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(30D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.9)))))))).Add(Call(arcW_17, V.Undef, ((V)(0D)), ((V)(7.6)), ((V)(0D)), ((V)(31.4)), ((V)(31.4)), ((V)(0.8)), ((V)(0.9)), ((V)(0D)), ((V)((2D * PI_41))), CG_47, Call(em_40, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(30D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(13.4)), ((V)(0D)), ((V)(28.4)), ((V)(1.4)), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(30D)), ((V)(1D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14.8)), ((V)(0D)), ((V)(26.6)), ((V)(2D)), OB_48, Call(cer_37, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(28D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(16.8)), ((V)(0D)), ((V)(9.6)), ((V)(52D)), OB_48, Call(cer_37, V.Undef, Lit(ref _sh[157], _ln[157], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.08))), Arr(((V)(52D)), ((V)(0D)), ((V)(0.88)))))))).Spread(InvokeC(Arr(((V)(30D)), ((V)(48D))), "map", ref _mc1854[139], Fn((V _arrowThis1853, int _argc1846, V y_1852, V _a1849, V _a1850, V _a1851, V[] _rest1847) => {
return Call(cyl_13, V.Undef, ((V)(0D)), y_1852, ((V)(0D)), ((V)((9.9 - ((ToNum(y_1852) - 17D) * 0.004)))), ((V)(1.4)), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[158], _ln[158], ((V)(22D)), ((V)(1D)))));
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(68.8)), ((V)(0D)), ((V)(12.4)), ((V)(3D)), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[159], _ln[159], ((V)(24D)), ((V)(1D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(71.8)), ((V)(0D)), ((V)(10.4)), ((V)(1.4)), OB_48, Call(cer_37, V.Undef, Lit(ref _sh[160], _ln[160], ((V)(22D)))))).Add(Call(arcW_17, V.Undef, ((V)(0D)), ((V)(71.8)), ((V)(0D)), ((V)(10.6)), ((V)(10.6)), ((V)(0.5)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_41))), ICE_1835, Call(em_40, V.Undef, Lit(ref _sh[161], _ln[161], ((V)(22D)))))).V;
}, 1, "", true), ref _ic1855[83]);
SetC(D_1837, "layers", InvokeC(RINGS_1836, "map", ref _mc1887[140], Fn((V _arrowThis1869, int _argc1856, V _a1858, V _a1859, V _a1860, V _a1861, V[] _rest1857) => {
V y_1864 = default;
V r_1866 = default;
V ph_1868 = default;
{ V _t1862 = ListOf(_a1858);
{ V _t1863 = GetIdx(_t1862, 0D);
y_1864 = _t1863; }
{ V _t1865 = GetIdx(_t1862, 1D);
r_1866 = _t1865; }
{ V _t1867 = GetIdx(_t1862, 2D);
ph_1868 = _t1867; }
}
return Lit(ref _sh[165], _ln[165], ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -2.4;0 0\" dur=\"3.4s\" begin=\"").N((-ToNum(ph_1868))).S("s\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.42 0 0.58 1;0.42 0 0.58 1\" repeatCount=\"indefinite\"/>").End())), Fn((V _arrowThis1877, int _argc1870, V P_1876, V _a1873, V _a1874, V _a1875, V[] _rest1871) => {
return new ArrBuilder().Add(Call(arcW_17, V.Undef, ((V)(0D)), y_1864, ((V)(0D)), r_1866, r_1866, ((V)(2.4)), ((V)(2.2)), ((V)(0D)), ((V)((2D * PI_41))), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[162], _ln[162], ((V)(28D)), ((V)(1D)))))).Add(Call(arcW_17, V.Undef, ((V)(0D)), Add(y_1864, ((V)(2.2))), ((V)(0D)), ((V)((ToNum(r_1866) - 0.4))), ((V)((ToNum(r_1866) - 0.4))), ((V)(1.2)), ((V)(0.4)), ((V)(0D)), ((V)((2D * PI_41))), OB_48, Call(cer_37, V.Undef, Lit(ref _sh[163], _ln[163], ((V)(28D)))))).Spread(Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1885, int _argc1878, V i_1884, V _a1881, V _a1882, V _a1883, V[] _rest1879) => {
V a_1886 = default;
a_1886 = Add(((V)(((ToNum(i_1884) * PI_41) / 3D))), ph_1868);
return Call(cyl_13, V.Undef, ((V)((FdLibm.Cos(ToNum(a_1886)) * ToNum(r_1866)))), Add(y_1864, ((V)(2.2))), ((V)((FdLibm.Sin(ToNum(a_1886)) * ToNum(r_1866)))), ((V)(0.9)), ((V)(1D)), ICE_1835, Call(em_40, V.Undef, Lit(ref _sh[164], _ln[164], ((V)(8D)))));
return default;
}, 1, "", true))).V;
}, 1, "build", true));
}, 1, "", true)), ref _ic1855[84]);
PushC(GetC(D_1837, "layers", ref _ic1855[85]), ref _mc1887[141], Lit(ref _sh[169], _ln[169], ((V)("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -3.4;0 0\" dur=\"4.2s\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.42 0 0.58 1;0.42 0 0.58 1\" repeatCount=\"indefinite\"/>")), FnTup((V _arrowThis1895, int _argc1888, V P_1894, V _a1891, V _a1892, V _a1893, V[] _rest1889) => {
return new Tup(Call(ball_14, V.Undef, ((V)(0D)), ((V)(116D)), ((V)(0D)), ((V)(9.4)), ((V)("#eef8ff")), Call(cer_37, V.Undef, Lit(ref _sh[166], _ln[166], ((V)(0.4)), ((V)(6D)), ((V)(20D)), ((V)(1D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(120.4)), ((V)(0D)), ((V)(4.4)), ICE_1835, Call(em_40, V.Undef, Lit(ref _sh[167], _ln[167], ((V)(4D)), ((V)(14D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(119.6)), ((V)(0D)), ((V)(9.8)), ((V)(9.8)), ((V)(0.6)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_41))), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[168], _ln[168], ((V)(24D)), ((V)(1D))))));
}, 1, "build", true)));
SetC(D_1837, "fx", Fn((V _arrowThis1903, int _argc1896, V c_1902, V _a1899, V _a1900, V _a1901, V[] _rest1897) => {
MC[] _mc1925 = _mc;
IC[] _ic1914 = _ic;
V p_1904 = default;
V k_1905 = default;
JsStrBuf f_1906 = null;
JsStrBuf bk_1907 = null;
JsStrBuf un_1908 = null;
Tup cg_1909 = default;
Tup oc_1910 = default;
double nb_1911 = 0;
Tup fl_1912 = default;
V defs_1913 = default;
p_1904 = GetC(c_1902, "p", ref _ic1914[86]);
k_1905 = GetC(c_1902, "k", ref _ic1914[87]);
f_1906 = new JsStrBuf("");
bk_1907 = JsStrBuf.Local("");
un_1908 = JsStrBuf.Local("");
cg_1909 = CallT(p_1904, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(0D)));
bk_1907.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, cg_1909.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, cg_1909.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((30D * ToNum(k_1905)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((70D * ToNum(k_1905)))))).S("\" fill=\"url(#mmH)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)((Truthy(on_1834) ? "0.9;1;0.9" : "0.55;0.75;0.55"))), ((V)(4D)))).S("</ellipse>");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1925[142], Fn((V _arrowThis1922, int _argc1915, V s_1921, V _a1918, V _a1919, V _a1920, V[] _rest1916) => {
V a_1923 = default;
V b_1924 = default;
a_1923 = Call(p_1904, V.Undef, ((V)((ToNum(s_1921) * 6.6))), ((V)(19D)), ((V)(6.6)));
b_1924 = Call(p_1904, V.Undef, ((V)((ToNum(s_1921) * 6D))), ((V)(66D)), ((V)(6D)));
f_1906.V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, a_1923)).S("L").V(Call(P2_27, V.Undef, b_1924)).End())), (GtN(s_1921, 0D) ? ICE_1835 : CG_47), ((V)((0.45 * ToNum(k_1905)))), ((V)("mmB"))));
return default;
}, 1, "", true));
oc_1910 = CallT(p_1904, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(0D)));
nb_1911 = (Truthy(on_1834) ? 22D : 12D);
Call(rep_24, V.Undef, ((V)(nb_1911)), Fn((V _arrowThis1933, int _argc1926, V i_1932, V _a1929, V _a1930, V _a1931, V[] _rest1927) => {
V R2_1934 = default;
double rx_1935 = 0;
double ry_1936 = 0;
double cy_1937 = 0;
V d_1938 = default;
double r_1939 = 0;
double b_1940 = 0;
V path_1941 = default;
R2_1934 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("mb").V(i_1932).End())));
rx_1935 = ((16D + (ToNum(Call(R2_1934, V.Undef)) * 18D)) * ToNum(k_1905));
ry_1936 = (rx_1935 * 0.32);
cy_1937 = (ToNum(oc_1910.Get(1)) - (((ToNum(Call(R2_1934, V.Undef)) * 26D) - 10D) * ToNum(k_1905)));
d_1938 = Call(n4_26, V.Undef, ((V)((6D + (ToNum(Call(R2_1934, V.Undef)) * 6D)))));
r_1939 = ((1.4 + (ToNum(Call(R2_1934, V.Undef)) * 2.4)) * ToNum(k_1905));
b_1940 = ((-ToNum(Call(R2_1934, V.Undef))) * ToNum(d_1938));
path_1941 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_23, V.Undef, ((V)((ToNum(oc_1910.Get(0)) - rx_1935))))).S(" ").V(Call(f1_23, V.Undef, ((V)(cy_1937)))).S("A").V(Call(f1_23, V.Undef, ((V)(rx_1935)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1936)))).S(" 0 1 0 ").V(Call(f1_23, V.Undef, Add(oc_1910.Get(0), ((V)(rx_1935))))).S(" ").V(Call(f1_23, V.Undef, ((V)(cy_1937)))).S("A").V(Call(f1_23, V.Undef, ((V)(rx_1935)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1936)))).S(" 0 1 0 ").V(Call(f1_23, V.Undef, ((V)((ToNum(oc_1910.Get(0)) - rx_1935))))).S(" ").V(Call(f1_23, V.Undef, ((V)(cy_1937)))).End()));
f_1906.S("<g><animateMotion dur=\"").V(d_1938).S("s\" begin=\"").V(Call(n4_26, V.Undef, ((V)(b_1940)))).S("s\" repeatCount=\"indefinite\" path=\"").V(path_1941).S("\"/>").V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("1;1;0.25;0.25;1")), d_1938, ((V)("0;0.44;0.54;0.94;1")), ((V)(b_1940)))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(r_1939)))).S("\" fill=\"url(#mmBb)\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.2 * ToNum(k_1905)))))).S("\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1939) * 0.35))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1939) * 0.4))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_1939 * 0.24))))).S("\" fill=\"#ffffff\" opacity=\"0.9\"/></g>");
return default;
}, 1, "", true));
if (Truthy(on_1834)) {
InvokeC(RINGS_1836, "forEach", ref _mc1925[143], Fn((V _arrowThis1956, int _argc1942, V _a1944, V j_1948, V _a1946, V _a1947, V[] _rest1943) => {
V y_1951 = default;
V r_1953 = default;
V ph_1955 = default;
{ V _t1949 = ListOf(_a1944);
{ V _t1950 = GetIdx(_t1949, 0D);
y_1951 = _t1950; }
{ V _t1952 = GetIdx(_t1949, 1D);
r_1953 = _t1952; }
{ V _t1954 = GetIdx(_t1949, 2D);
ph_1955 = _t1954; }
}
return Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1964, int _argc1957, V i_1963, V _a1960, V _a1961, V _a1962, V[] _rest1958) => {
V a_1965 = default;
V q_1966 = default;
V ex_1967 = default;
double ey_1968 = 0;
double b_1969 = 0;
a_1965 = Add(((V)(((ToNum(i_1963) * PI_41) / 3D))), ph_1955);
q_1966 = Call(p_1904, V.Undef, ((V)((FdLibm.Cos(ToNum(a_1965)) * ToNum(r_1953)))), Add(y_1951, ((V)(2.4))), ((V)((FdLibm.Sin(ToNum(a_1965)) * ToNum(r_1953)))));
ex_1967 = Add(GetI(q_1966, 0), ((V)(((FdLibm.Cos((ToNum(a_1965) - (PI_41 / 6D))) * 22D) * ToNum(k_1905)))));
ey_1968 = ((ToNum(GetI(q_1966, 1)) - (10D * ToNum(k_1905))) + ((FdLibm.Sin(ToNum(a_1965)) * 8D) * ToNum(k_1905)));
b_1969 = (-((ToNum(i_1963) * 0.4) + (ToNum(j_1948) * 0.2)));
f_1906.S("<path d=\"M").V(Call(P2_27, V.Undef, q_1966)).S("q").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(k_1905)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-6D) * ToNum(k_1905)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(ex_1967) - ToNum(GetI(q_1966, 0))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ey_1968 - ToNum(GetI(q_1966, 1))))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_1905)))))).S("\" stroke-linecap=\"round\" opacity=\"0\" filter=\"url(#mmB)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), ((V)(2.4)), ((V)(b_1969)))).V(Call(an_31, V.Undef, ((V)("stroke-width")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1D * ToNum(k_1905)))))).S(";").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1905)))))).End())), ((V)(2.4)), ((V)(b_1969)))).S("</path>");
return default;
}, 1, "", true));
}, 2, "", true));
}
fl_1912 = CallT(p_1904, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_1908.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1912.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1912.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((60D * ToNum(k_1905)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((60D * ToNum(k_1905)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(CG_47).S("\" opacity=\"").N((Truthy(on_1834) ? 0.3 : 0.16)).S("\" filter=\"url(#mmB)\"/>");
defs_1913 = Add(Add(Call(BLUR_33, V.Undef, ((V)("mmB")), ((V)(1.2))), Call(G_61, V.Undef, ((V)("mmH")), Arr(Arr(((V)(0D)), ICE_1835, ((V)(0.45))), Arr(((V)(0.6)), ((V)("#bcd8ff")), ((V)(0.12))), Arr(((V)(1D)), ((V)("#bcd8ff")), ((V)(0D)))), Lit(ref _sh[170], _ln[170], ((V)(1D))))), Call(G_61, V.Undef, ((V)("mmBb")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.04))), Arr(((V)(0.7)), ((V)("#cfeeff")), ((V)(0.14))), Arr(((V)(0.86)), ((V)("#f6c8ff")), ((V)(0.32))), Arr(((V)(1D)), ((V)("#9fe6ff")), ((V)(0.52)))), Lit(ref _sh[171], _ln[171], ((V)(1D)))));
return Lit(ref _sh[172], _ln[172], defs_1913, ((V)(un_1908.Str)), ((V)(bk_1907.Str)), ((V)(f_1906.Str)), Call(bbOf_34, V.Undef, Arr(Call(p_1904, V.Undef, ((V)((-36D))), ((V)(160D)), ((V)(0D))), Call(p_1904, V.Undef, ((V)(36D)), ((V)(160D)), ((V)(0D))), Call(p_1904, V.Undef, ((V)((-36D))), ((V)(0D)), ((V)(36D))), Call(p_1904, V.Undef, ((V)(36D)), ((V)(0D)), ((V)((-36D)))), Call(p_1904, V.Undef, ((V)((-36D))), ((V)(0D)), ((V)((-36D)))), Call(p_1904, V.Undef, ((V)(36D)), ((V)(0D)), ((V)(36D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1855[88]);
return D_1837;
return default;
}, 1, "", true), ref _ic77[89]);
SetC(N_39, "bassReactor", Fn((V _arrowThis1977, int _argc1970, V S_1976, V _a1973, V _a1974, V _a1975, V[] _rest1971) => {
IC[] _ic2031 = _ic;
V play_1978 = default;
V ICE_1979 = default;
V WARM_1980 = default;
double TX_1981 = 0;
double TZ_1982 = 0;
V GM_1983 = default;
V DRV_1984 = default;
V D_1985 = default;
play_1978 = Call(isPlay_56, V.Undef, S_1976);
ICE_1979 = ((V)("#e8f4ff"));
WARM_1980 = ((V)("#f2d9a6"));
TX_1981 = 44D;
TZ_1982 = (-6D);
GM_1983 = ((V)("#3a3c44"));
DRV_1984 = Arr(((V)(26D)), ((V)(52D)), ((V)(78D)));
D_1985 = Lit(ref _sh[173], _ln[173], ((V)(150D)), ((V)(70D)));
SetC(D_1985, "build", Fn((V _arrowThis1993, int _argc1986, V P_1992, V _a1989, V _a1990, V _a1991, V[] _rest1987) => {
MC[] _mc2030 = _mc;
V o_1994 = default;
o_1994 = Arr();
InvokeC(Arr(((V)((-TX_1981))), ((V)(TX_1981))), "forEach", ref _mc2030[150], Fn((V _arrowThis2002, int _argc1995, V x_2001, V _a1998, V _a1999, V _a2000, V[] _rest1996) => {
MC[] _mc2003 = _mc;
InvokeC(o_1994, "push", ref _mc2003[144], Call(box_12, V.Undef, x_2001, ((V)(0D)), ((V)(TZ_1982)), ((V)(29D)), ((V)(4D)), ((V)(29D)), ((V)("#0c0c10")), Call(mt_35, V.Undef, Lit(ref _sh[174], _ln[174], ((V)(3D))))), Call(box_12, V.Undef, x_2001, ((V)(4D)), ((V)(TZ_1982)), ((V)(24D)), ((V)(96D)), ((V)(24D)), OB_48, Call(cer_37, V.Undef, Lit(ref _sh[175], _ln[175], ((V)(6D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2003[146], Fn((V _arrowThis2011, int _argc2004, V s_2010, V _a2007, V _a2008, V _a2009, V[] _rest2005) => {
return Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis2019, int _argc2012, V i_2018, V _a2015, V _a2016, V _a2017, V[] _rest2013) => {
MC[] _mc2020 = _mc;
return PushC(o_1994, ref _mc2020[145], Call(box_12, V.Undef, Add(x_2001, ((V)((ToNum(s_2010) * 12.6)))), ((V)((14D + (ToNum(i_2018) * 13.6)))), ((V)(TZ_1982)), ((V)(1.8)), ((V)(8D)), ((V)(19D)), GM_1983, Call(mt_35, V.Undef, Lit(ref _sh[176], _ln[176], ((V)(0.6)), ((V)(1D))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(o_1994, "push", ref _mc2003[147], Call(box_12, V.Undef, x_2001, ((V)(100D)), ((V)(TZ_1982)), ((V)(25.6)), ((V)(3D)), ((V)(25.6)), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(3D)), ((V)(1D))))), Call(box_12, V.Undef, x_2001, ((V)(99.6)), ((V)(TZ_1982)), ((V)(26D)), ((V)(0.6)), ((V)(26D)), CG_47, Call(em_40, V.Undef, Lit(ref _sh[178], _ln[178], ((V)(3D))))), Call(cyl_13, V.Undef, x_2001, ((V)(103D)), ((V)(TZ_1982)), ((V)(7.4)), ((V)(6D)), ((V)("#0c0c10")), Call(cer_37, V.Undef, Lit(ref _sh[179], _ln[179], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1.1))))))), Call(cyl_13, V.Undef, x_2001, ((V)(108.6)), ((V)(TZ_1982)), ((V)(8.4)), ((V)(1.2)), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[180], _ln[180], ((V)(22D)), ((V)(1D))))));
InvokeC(DRV_1984, "forEach", ref _mc2003[149], Fn((V _arrowThis2028, int _argc2021, V y_2027, V _a2024, V _a2025, V _a2026, V[] _rest2022) => {
MC[] _mc2029 = _mc;
return InvokeC(o_1994, "push", ref _mc2029[148], Call(disc_18, V.Undef, x_2001, y_2027, ((V)((TZ_1982 + 12D))), ((V)(8.8)), ((V)(1D)), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[181], _ln[181], ((V)(24D)), ((V)(1D))))), Call(disc_18, V.Undef, x_2001, y_2027, ((V)((TZ_1982 + 13D))), ((V)(7.2)), ((V)(0.8)), ((V)("#0a0a0e")), Call(cer_37, V.Undef, Lit(ref _sh[182], _ln[182], ((V)(22D))))), Call(disc_18, V.Undef, x_2001, y_2027, ((V)((TZ_1982 + 13.8))), ((V)(2.6)), ((V)(1.4)), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[183], _ln[183], ((V)(14D)), ((V)(1D))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_1994, "push", ref _mc2030[151], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(21D)), ((V)(3D)), ((V)("#0c0c10")), Call(mt_35, V.Undef, Lit(ref _sh[184], _ln[184], ((V)(28D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(4D)), ((V)(18D)), ((V)(6D)), OB2_49, Call(cer_37, V.Undef, Lit(ref _sh[185], _ln[185], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.86))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(9D)), ((V)(4D)), ((V)(15.4)), ((V)(1D)), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[186], _ln[186], ((V)(28D)), ((V)(1D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(4D)), ((V)(12D)), ((V)(12D)), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)((2D * PI_41))), ICE_1979, Call(em_40, V.Undef, Lit(ref _sh[187], _ln[187], ((V)(26D))))));
return o_1994;
return default;
}, 1, "", true), ref _ic2031[90]);
SetC(D_1985, "layers", Arr(Lit(ref _sh[191], _ln[191], ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -3;0 0\" dur=\"").N((Truthy(play_1978) ? 0.9 : 3.6)).S("s\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.42 0 0.58 1;0.42 0 0.58 1\" repeatCount=\"indefinite\"/>").End())), FnTup((V _arrowThis2039, int _argc2032, V P_2038, V _a2035, V _a2036, V _a2037, V[] _rest2033) => {
return new Tup(Call(ball_14, V.Undef, ((V)(0D)), ((V)(21D)), ((V)(4D)), ((V)(15D)), ((V)("#0d0d12")), Call(cer_37, V.Undef, Lit(ref _sh[188], _ln[188], ((V)(8D)), ((V)(24D)), ((V)(1D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(35.2)), ((V)(4D)), ((V)(15.3)), ((V)(15.3)), ((V)(0.9)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_41))), TI_46, Call(mt_35, V.Undef, Lit(ref _sh[189], _ln[189], ((V)(28D)), ((V)(1D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(36.6)), ((V)(4D)), ((V)(15.4)), ((V)(15.4)), ((V)(0.4)), ((V)(0.3)), ((V)(0D)), ((V)((2D * PI_41))), WARM_1980, Call(em_40, V.Undef, Lit(ref _sh[190], _ln[190], ((V)(28D))))));
}, 1, "build", true))), ref _ic2031[91]);
SetC(D_1985, "fx", Fn((V _arrowThis2047, int _argc2040, V c_2046, V _a2043, V _a2044, V _a2045, V[] _rest2041) => {
MC[] _mc2088 = _mc;
IC[] _ic2055 = _ic;
V p_2048 = default;
V k_2049 = default;
JsStrBuf f_2050 = null;
JsStrBuf un_2051 = null;
V sp_2052 = default;
Tup fl_2053 = default;
V defs_2054 = default;
p_2048 = GetC(c_2046, "p", ref _ic2055[92]);
k_2049 = GetC(c_2046, "k", ref _ic2055[93]);
f_2050 = new JsStrBuf("");
un_2051 = JsStrBuf.Local("");
InvokeC(Arr(((V)((-TX_1981))), ((V)(TX_1981))), "forEach", ref _mc2088[154], Fn((V _arrowThis2064, int _argc2056, V x_2062, V i_2063, V _a2060, V _a2061, V[] _rest2057) => {
MC[] _mc2087 = _mc;
V a_2065 = default;
V b_2066 = default;
Tup tp_2067 = default;
a_2065 = Call(p_2048, V.Undef, x_2062, ((V)(8D)), ((V)((TZ_1982 + 12.3))));
b_2066 = Call(p_2048, V.Undef, x_2062, ((V)(96D)), ((V)((TZ_1982 + 12.3))));
f_2050.V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, Call(p_2048, V.Undef, ((V)((ToNum(x_2062) - 9.6))), ((V)(9D)), ((V)((TZ_1982 + 12.3)))))).S("L").V(Call(P2_27, V.Undef, Call(p_2048, V.Undef, ((V)((ToNum(x_2062) - 9.6))), ((V)(94D)), ((V)((TZ_1982 + 12.3)))))).End())), ICE_1979, ((V)((0.4 * ToNum(k_2049)))), ((V)("brB"))));
InvokeC(DRV_1984, "forEach", ref _mc2087[153], Fn((V _arrowThis2076, int _argc2068, V y_2074, V j_2075, V _a2072, V _a2073, V[] _rest2069) => {
MC[] _mc2086 = _mc;
V g_2077 = default;
g_2077 = Call(plane_29, V.Undef, p_2048, ((V)((TZ_1982 + 14.2))), y_2074, x_2062);
f_2050.S("<g transform=\"").V(g_2077).S("\"><circle r=\"7.2\" fill=\"url(#brC)\"/><circle r=\"2.2\" fill=\"").V((Truthy(play_1978) ? ICE_1979 : ((V)("#3a3c44")))).S("\" opacity=\"").N((Truthy(play_1978) ? 0.9 : 0.6)).S("\">").V((Truthy(play_1978) ? Call(an_31, V.Undef, ((V)("r")), ((V)("1.8;3;1.8")), ((V)(0.45)), ((V)(((-ToNum(j_2075)) * 0.15)))) : ((V)("")))).S("</circle>").V((Truthy(play_1978) ? InvokeC(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis2085, int _argc2078, V r2_2084, V _a2081, V _a2082, V _a2083, V[] _rest2079) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"8\" fill=\"none\" stroke=\"").V((SEqN(j_2075, 1D) ? WARM_1980 : ICE_1979)).S("\" stroke-width=\"0.6\">").V(Call(an_31, V.Undef, ((V)("r")), ((V)("8;36")), ((V)(1.35)), ((V)((((-ToNum(r2_2084)) * 0.45) - (ToNum(j_2075) * 0.2)))))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(1.35)), ((V)((((-ToNum(r2_2084)) * 0.45) - (ToNum(j_2075) * 0.2)))))).S("</circle>").End()));
}, 1, "", true)), "join", ref _mc2086[152], ((V)(""))) : ((V)("")))).S("</g>");
return default;
}, 2, "", true));
tp_2067 = CallT(p_2048, V.Undef, x_2062, ((V)(109D)), ((V)(TZ_1982)));
if (Truthy(play_1978)) {
f_2050.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(tp_2067.Get(0)) - (4D * ToNum(k_2049))))))).S(" ").V(Call(f1_23, V.Undef, tp_2067.Get(1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(tp_2067.Get(0)) - (16D * ToNum(k_2049))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(tp_2067.Get(1)) - (90D * ToNum(k_2049))))))).S("L").V(Call(f1_23, V.Undef, Add(tp_2067.Get(0), ((V)((16D * ToNum(k_2049))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(tp_2067.Get(1)) - (90D * ToNum(k_2049))))))).S("L").V(Call(f1_23, V.Undef, Add(tp_2067.Get(0), ((V)((4D * ToNum(k_2049))))))).S(" ").V(Call(f1_23, V.Undef, tp_2067.Get(1))).S("Z\" fill=\"url(#brBeam)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.4;1")), ((V)(0.9)), ((V)(((-ToNum(i_2063)) * 0.45))))).S("</path>");
}
return default;
}, 2, "", true));
sp_2052 = Call(p_2048, V.Undef, ((V)(0D)), ((V)(21D)), ((V)(4D)));
f_2050.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(sp_2052, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(sp_2052, 1)) - (3D * ToNum(k_2049))))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((26D * ToNum(k_2049)))))).S("\" fill=\"none\" stroke=\"").V(ICE_1979).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_2049)))))).S("\" opacity=\"0.4\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_2049)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_2049)))))).S("\">").V(Call(atL_54, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(P2_27, V.Undef, sp_2052)).S(";360 ").V(Call(P2_27, V.Undef, sp_2052)).End())), ((V)((Truthy(play_1978) ? 4D : 16D))))).S("</circle>");
un_2051.S("<g transform=\"").V(Call(planeH_30, V.Undef, p_2048, ((V)(0.5)), ((V)(0D)), ((V)(4D)))).S("\">").V(InvokeC(Call(rep_24, V.Undef, ((V)((Truthy(play_1978) ? 4D : 2D))), Fn((V _arrowThis2096, int _argc2089, V j_2095, V _a2092, V _a2093, V _a2094, V[] _rest2090) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"20\" ry=\"20\" fill=\"none\" stroke=\"").V((NumTruthy((ToNum(j_2095) % 2D)) ? WARM_1980 : ICE_1979)).S("\" stroke-width=\"1.1\">").V(Call(an_31, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().S("20;").N((Truthy(play_1978) ? 90D : 46D)).End())), ((V)((Truthy(play_1978) ? 1.8 : 4D))), ((V)(((-ToNum(j_2095)) * (Truthy(play_1978) ? 0.45 : 2D)))))).V(Call(an_31, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().S("20;").N((Truthy(play_1978) ? 90D : 46D)).End())), ((V)((Truthy(play_1978) ? 1.8 : 4D))), ((V)(((-ToNum(j_2095)) * (Truthy(play_1978) ? 0.45 : 2D)))))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.7;0")), ((V)((Truthy(play_1978) ? 1.8 : 4D))), ((V)(((-ToNum(j_2095)) * (Truthy(play_1978) ? 0.45 : 2D)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc2088[155], ((V)("")))).S("</g>");
fl_2053 = CallT(p_2048, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_2051.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_2053.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_2053.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((86D * ToNum(k_2049)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((86D * ToNum(k_2049)) * ToNum(SA_42)) * 0.55))))).S("\" fill=\"").V(ICE_1979).S("\" opacity=\"").N((Truthy(play_1978) ? 0.24 : 0.12)).S("\" filter=\"url(#brB)\"/>");
defs_2054 = Add(Add(Call(BLUR_33, V.Undef, ((V)("brB")), ((V)(1.2))), Call(G_61, V.Undef, ((V)("brC")), Arr(Arr(((V)(0D)), ((V)("#2a2c34"))), Arr(((V)(0.7)), ((V)("#0a0a0e"))), Arr(((V)(1D)), ((V)("#000000")))), Lit(ref _sh[192], _ln[192], ((V)(1D))))), Call(G_61, V.Undef, ((V)("brBeam")), Arr(Arr(((V)(0D)), ICE_1979, ((V)(0.55))), Arr(((V)(1D)), ICE_1979, ((V)(0D)))), Lit(ref _sh[193], _ln[193], ((V)("x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"")))));
return Lit(ref _sh[194], _ln[194], defs_2054, ((V)(un_2051.Str)), ((V)(f_2050.Str)), Call(bbOf_34, V.Undef, Arr(Call(p_2048, V.Undef, ((V)(((-TX_1981) - 16D))), ((V)(112D)), ((V)((TZ_1982 - 14D)))), Call(p_2048, V.Undef, ((V)((TX_1981 + 16D))), ((V)(112D)), ((V)((TZ_1982 - 14D)))), Call(p_2048, V.Undef, ((V)(((-TX_1981) - 16D))), ((V)(0D)), ((V)((TZ_1982 + 16D)))), Call(p_2048, V.Undef, ((V)((TX_1981 + 16D))), ((V)(0D)), ((V)((TZ_1982 + 16D)))), Call(p_2048, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(40D))), (Truthy(play_1978) ? Call(p_2048, V.Undef, ((V)((-TX_1981))), ((V)(200D)), ((V)(TZ_1982))) : Call(p_2048, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)))), (Truthy(play_1978) ? Call(p_2048, V.Undef, ((V)(TX_1981)), ((V)(200D)), ((V)(TZ_1982))) : Call(p_2048, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic2031[94]);
return D_1985;
return default;
}, 1, "", true), ref _ic77[95]);
DJV_73 = Lit(ref _sh[203], _ln[203], Lit(ref _sh[195], _ln[195], ((V)("table")), ((V)("ctrl"))), Lit(ref _sh[196], _ln[196], ((V)("ply")), ((V)("tt"))), Lit(ref _sh[197], _ln[197], ((V)("truss")), ((V)("cdj"))), Lit(ref _sh[198], _ln[198], ((V)("altar")), ((V)("cdj"))), Lit(ref _sh[199], _ln[199], ((V)("cyber")), ((V)("holo"))), Lit(ref _sh[200], _ln[200], ((V)("desk")), ((V)("ctrl"))), Lit(ref _sh[201], _ln[201], ((V)("desk")), ((V)("tt"))), Lit(ref _sh[202], _ln[202], ((V)("deskW")), ((V)("cdj4"))));
SetC(N_39, "djBooth", Fn((V _arrowThis2104, int _argc2097, V S_2103, V _a2100, V _a2101, V _a2102, V[] _rest2098) => {
IC[] _ic2120 = _ic;
V V_2105 = default;
V play_2106 = default;
double W_2107 = 0;
double HW_2108 = 0;
double DD_2109 = 0;
double TOP_2110 = 0;
V LUX_2111 = default;
V CY_2112 = default;
V MG_2113 = default;
V BRS_2114 = default;
V decks_2115 = default;
double DZ_2116 = 0;
double DR_2117 = 0;
double DY_2118 = 0;
V D_2119 = default;
V_2105 = (GetK(DJV_73, GetC(S_2103, "v", ref _ic2120[96])) is var _t2121 && Truthy(_t2121) ? _t2121 : GetC(DJV_73, "plywood", ref _ic2120[97]));
play_2106 = Call(isPlay_56, V.Undef, S_2103);
W_2107 = (SEqS(GetC(V_2105, "body", ref _ic2120[98]), "deskW") ? 140D : 124D);
HW_2108 = (W_2107 / 2D);
DD_2109 = 50D;
TOP_2110 = 40D;
LUX_2111 = (((SEqS(GetC(V_2105, "body", ref _ic2120[99]), "altar") || SEqS(GetC(V_2105, "body", ref _ic2120[100]), "cyber")) || SEqS(GetC(V_2105, "body", ref _ic2120[101]), "deskW")) ? V.True : V.False);
CY_2112 = ((V)((Truthy(LUX_2111) ? "#ffcf8a" : "#3ff0ff")));
MG_2113 = ((V)((Truthy(LUX_2111) ? "#ff9a8a" : "#ff4fb8")));
BRS_2114 = ((V)("#c8a050"));
decks_2115 = (SEqS(GetC(V_2105, "gear", ref _ic2120[104]), "cdj4") ? Arr(((V)((-58D))), ((V)((-30D))), ((V)(30D)), ((V)(58D))) : (SEqS(GetC(V_2105, "gear", ref _ic2120[103]), "tt") ? Arr(((V)((-34D))), ((V)(34D))) : (SEqS(GetC(V_2105, "gear", ref _ic2120[102]), "ctrl") ? Arr(((V)((-22D))), ((V)(22D))) : Arr(((V)((-32D))), ((V)(32D))))));
DZ_2116 = 2D;
DR_2117 = (SEqS(GetC(V_2105, "gear", ref _ic2120[106]), "tt") ? 12D : (SEqS(GetC(V_2105, "gear", ref _ic2120[105]), "ctrl") ? 9D : 10.5));
DY_2118 = (TOP_2110 + (SEqS(GetC(V_2105, "gear", ref _ic2120[109]), "tt") ? 6.6 : (SEqS(GetC(V_2105, "gear", ref _ic2120[108]), "ctrl") ? 3.4 : (SEqS(GetC(V_2105, "gear", ref _ic2120[107]), "holo") ? 3.6 : 7D))));
D_2119 = Lit(ref _sh[204], _ln[204], ((V)((W_2107 + 8D))), ((V)((DD_2109 + 10D))));
SetC(D_2119, "build", Fn((V _arrowThis2129, int _argc2122, V P_2128, V _a2125, V _a2126, V _a2127, V[] _rest2123) => {
MC[] _mc2134 = _mc;
IC[] _ic2133 = _ic;
V o_2130 = default;
V b_2131 = default;
V g_2132 = default;
o_2130 = Arr();
b_2131 = GetC(V_2105, "body", ref _ic2133[110]);
if (SEqS(b_2131, "table")) {
InvokeC(o_2130, "push", ref _mc2134[156], Call(box_12, V.Undef, ((V)(0D)), ((V)(36.6)), ((V)(0D)), ((V)(W_2107)), ((V)(3D)), ((V)(DD_2109)), ((V)("#ecebe6")), Call(pt_38, V.Undef, Lit(ref _sh[205], _ln[205], ((V)(1.5))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(34.6)), ((V)(0D)), ((V)((W_2107 - 8D))), ((V)(2D)), ((V)((DD_2109 - 6D))), ((V)("#8a8f96")), Call(mt_35, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(0.4))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2134[160], Fn((V _arrowThis2142, int _argc2135, V s_2141, V _a2138, V _a2139, V _a2140, V[] _rest2136) => {
MC[] _mc2152 = _mc;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2152[158], Fn((V _arrowThis2150, int _argc2143, V t_2149, V _a2146, V _a2147, V _a2148, V[] _rest2144) => {
MC[] _mc2151 = _mc;
return PushC(o_2130, ref _mc2151[157], Call(cyl_13, V.Undef, ((V)((ToNum(s_2141) * (HW_2108 - 8D)))), ((V)(0D)), ((V)((ToNum(t_2149) * 19D))), ((V)(1.3)), ((V)(34.6)), ((V)("#9aa1a8")), Call(mt_35, V.Undef, Lit(ref _sh[207], _ln[207], ((V)(8D))))));
}, 1, "", true));
PushC(o_2130, ref _mc2152[159], Call(box_12, V.Undef, ((V)((ToNum(s_2141) * (HW_2108 - 8D)))), ((V)(8D)), ((V)(0D)), ((V)(1.6)), ((V)(1.6)), ((V)(38D)), ((V)("#9aa1a8")), Call(mt_35, V.Undef, Lit(ref _sh[208], _ln[208], ((V)(0.6))))));
return default;
}, 1, "", true));
PushC(o_2130, ref _mc2134[161], Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(((DD_2109 / 2D) + 0.6))), ((V)((W_2107 - 6D))), ((V)(30D)), ((V)(0.6)), ((V)("#f1ece0")), Lit(ref _sh[209], _ln[209], ((V)(1D)), ((V)(1D)), ((V)("fab")))));
} else {
if (SEqS(b_2131, "ply")) {
InvokeC(o_2130, "push", ref _mc2134[162], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_2107)), ((V)(38D)), ((V)(DD_2109)), ((V)("#d9b98a")), Call(wd_36, V.Undef, Lit(ref _sh[210], _ln[210], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)((W_2107 + 2D))), ((V)(2D)), ((V)((DD_2109 + 2D))), ((V)("#c49a62")), Call(wd_36, V.Undef, Lit(ref _sh[211], _ln[211], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_2107 + 1D))), ((V)(3D)), ((V)((DD_2109 + 1D))), ((V)("#2a2a2e")), Call(pt_38, V.Undef, Lit(ref _sh[212], _ln[212], ((V)(0.6))))));
} else {
if (SEqS(b_2131, "truss")) {
InvokeC(o_2130, "push", ref _mc2134[163], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-2D))), ((V)((W_2107 - 8D))), ((V)(36D)), ((V)((DD_2109 - 8D))), ((V)("#141519")), Call(mt_35, V.Undef, Lit(ref _sh[213], _ln[213], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)((W_2107 - 2D))), ((V)(4D)), ((V)((DD_2109 - 2D))), ((V)("#1b1c21")), Call(mt_35, V.Undef, Lit(ref _sh[214], _ln[214], ((V)(1D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2134[167], Fn((V _arrowThis2160, int _argc2153, V s_2159, V _a2156, V _a2157, V _a2158, V[] _rest2154) => {
MC[] _mc2179 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2179[166], Fn((V _arrowThis2168, int _argc2161, V t_2167, V _a2164, V _a2165, V _a2166, V[] _rest2162) => {
MC[] _mc2178 = _mc;
return InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _mc2178[165], Fn((V _arrowThis2176, int _argc2169, V e_2175, V _a2172, V _a2173, V _a2174, V[] _rest2170) => {
MC[] _mc2177 = _mc;
return PushC(o_2130, ref _mc2177[164], Call(cyl_13, V.Undef, ((V)((ToNum(s_2159) * ((HW_2108 - 3D) - (ToNum(e_2175) * 4D))))), ((V)(0D)), ((V)((ToNum(t_2167) * ((DD_2109 / 2D) - 3D)))), ((V)(1D)), ((V)(36D)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[215], _ln[215], ((V)(8D)), ((V)(1D))))));
}, 1, "", true));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)(0D)), ((V)(34D))), "forEach", ref _mc2134[170], Fn((V _arrowThis2187, int _argc2180, V y_2186, V _a2183, V _a2184, V _a2185, V[] _rest2181) => {
MC[] _mc2197 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2197[169], Fn((V _arrowThis2195, int _argc2188, V t_2194, V _a2191, V _a2192, V _a2193, V[] _rest2189) => {
MC[] _mc2196 = _mc;
return PushC(o_2130, ref _mc2196[168], Call(solid_11, V.Undef, Lit(ref _sh[216], _ln[216], ((V)("x")), ((V)("el")), Arr(((V)((ToNum(t_2194) * ((DD_2109 / 2D) - 3D)))), Add(y_2186, ((V)(1D)))), ((V)(1D)), ((V)(1D)), ((V)(8D)), Arr(Arr(((V)(((-HW_2108) + 3D))), ((V)(0D))), Arr(((V)((HW_2108 - 3D))), ((V)(0D)))), CH_44, ((V)("metal")), ((V)(1D)))));
}, 1, "", true));
}, 1, "", true));
PushC(o_2130, ref _mc2134[171], Call(slab_15, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(((DD_2109 / 2D) + 0.2))), ((V)((W_2107 - 4D))), ((V)(32D)), ((V)(1.2)), ((V)("#cfe8f2")), Call(cer_37, V.Undef, Lit(ref _sh[217], _ln[217], ((V)(0.26)), ((V)(1D))))));
} else {
if (SEqS(b_2131, "altar")) {
Invoke(o_2130, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_2107)), ((V)(2.6)), ((V)((DD_2109 + 2D))), ((V)("#0a0a0d")), Call(cer_37, V.Undef, Lit(ref _sh[218], _ln[218], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(W_2107)), ((V)(0.8)), ((V)((DD_2109 + 2D))), BRS_2114, Call(mt_35, V.Undef, Lit(ref _sh[219], _ln[219], ((V)(1D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)), ((V)(W_2107)), ((V)(0.6)), ((V)((DD_2109 + 2D))), ((V)("#0a0a0d")), Call(cer_37, V.Undef, Lit(ref _sh[220], _ln[220], ((V)(1D))))), Call(prism_19, V.Undef, ((V)((-HW_2108))), ((V)(HW_2108)), Arr(Arr(((V)(((-DD_2109) / 2D))), ((V)(4D))), Arr(((V)(((DD_2109 / 2D) - 6D))), ((V)(4D))), Arr(((V)(((DD_2109 / 2D) + 1D))), ((V)(16D))), Arr(((V)(((DD_2109 / 2D) - 3D))), ((V)(38D))), Arr(((V)(((-DD_2109) / 2D))), ((V)(38D)))), OB_48, Call(cer_37, V.Undef)), Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)((W_2107 + 1D))), ((V)(0.8)), ((V)((DD_2109 + 1D))), BRS_2114, Call(mt_35, V.Undef, Lit(ref _sh[221], _ln[221], ((V)(0.8)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(38.8)), ((V)(0D)), ((V)((W_2107 + 1D))), ((V)(1.2)), ((V)((DD_2109 + 1D))), ((V)("#2e2418")), Call(mt_35, V.Undef, Lit(ref _sh[222], _ln[222], ((V)(0.8)), ((V)(1D))))));
} else {
if (SEqS(b_2131, "cyber")) {
InvokeC(o_2130, "push", ref _mc2134[172], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_2107 + 6D))), ((V)(3.4)), ((V)((DD_2109 + 8D))), ((V)("#141216")), Call(cer_37, V.Undef, Lit(ref _sh[223], _ln[223], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)), ((V)((W_2107 + 6D))), ((V)(0.8)), ((V)((DD_2109 + 8D))), BRS_2114, Call(mt_35, V.Undef, Lit(ref _sh[224], _ln[224], ((V)(3D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(4.2)), ((V)(0D)), ((V)((W_2107 + 6D))), ((V)(0.8)), ((V)((DD_2109 + 8D))), ((V)("#141216")), Call(cer_37, V.Undef, Lit(ref _sh[225], _ln[225], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(((DD_2109 / 2D) + 3.6))), ((V)((W_2107 + 4D))), ((V)(0.8)), ((V)(0.6)), CY_2112, Call(em_40, V.Undef, Lit(ref _sh[226], _ln[226], ((V)(0.3))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2134[175], Fn((V _arrowThis2205, int _argc2198, V s_2204, V _a2201, V _a2202, V _a2203, V[] _rest2199) => {
MC[] _mc2215 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2215[174], Fn((V _arrowThis2213, int _argc2206, V t_2212, V _a2209, V _a2210, V _a2211, V[] _rest2207) => {
MC[] _mc2214 = _mc;
return InvokeC(o_2130, "push", ref _mc2214[173], Call(cyl_13, V.Undef, ((V)((ToNum(s_2204) * (HW_2108 - 10D)))), ((V)(5D)), ((V)((ToNum(t_2212) * 14D))), ((V)(3.2)), ((V)(6D)), BRS_2114, Call(mt_35, V.Undef, Lit(ref _sh[227], _ln[227], ((V)(14D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)((ToNum(s_2204) * (HW_2108 - 10D)))), ((V)(11D)), ((V)((ToNum(t_2212) * 14D))), ((V)(1.8)), ((V)(4D)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[228], _ln[228], ((V)(10D)), ((V)(1D))))));
}, 1, "", true));
}, 1, "", true));
Invoke(o_2130, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(0D)), ((V)(W_2107)), ((V)(1.2)), ((V)(DD_2109)), BRS_2114, Call(mt_35, V.Undef, Lit(ref _sh[229], _ln[229], ((V)(4D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(16.2)), ((V)(0D)), ((V)(W_2107)), ((V)(21.8)), ((V)(DD_2109)), ((V)("#1a1418")), Call(cer_37, V.Undef, Lit(ref _sh[230], _ln[230], ((V)(4D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(15.4)), ((V)(((DD_2109 / 2D) + 0.2))), ((V)((W_2107 - 4D))), ((V)(1D)), ((V)(0.6)), CY_2112, Call(em_40, V.Undef, Lit(ref _sh[231], _ln[231], ((V)(0.3))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)((W_2107 + 1D))), ((V)(0.8)), ((V)((DD_2109 + 1D))), BRS_2114, Call(mt_35, V.Undef, Lit(ref _sh[232], _ln[232], ((V)(1D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(38.8)), ((V)(0D)), ((V)((W_2107 + 1D))), ((V)(1.2)), ((V)((DD_2109 + 1D))), ((V)("#2e2418")), Call(mt_35, V.Undef, Lit(ref _sh[233], _ln[233], ((V)(1D)), ((V)(1D))))));
} else {
V gd_2216 = default;
V WN_2217 = default;
gd_2216 = (SEqS(b_2131, "deskW") ? V.True : V.False);
WN_2217 = ((V)("#4a2c1a"));
InvokeC(o_2130, "push", ref _mc2134[176], Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(W_2107)), ((V)(4D)), ((V)((DD_2109 - 4D))), (Truthy(gd_2216) ? WN_2217 : ((V)("#1d1e22"))), (Truthy(gd_2216) ? Call(wd_36, V.Undef, Lit(ref _sh[234], _ln[234], ((V)(1.5)))) : Call(mt_35, V.Undef, Lit(ref _sh[235], _ln[235], ((V)(1.5)))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(39.6)), ((V)(0D)), ((V)((W_2107 + 0.4))), ((V)(0.6)), ((V)((DD_2109 - 3.6))), (Truthy(gd_2216) ? GOLD_45 : ((V)("#2c2e35"))), Call(mt_35, V.Undef, Lit(ref _sh[236], _ln[236], ((V)(1.5)), ((V)(1D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2134[178], Fn((V _arrowThis2225, int _argc2218, V s_2224, V _a2221, V _a2222, V _a2223, V[] _rest2219) => {
MC[] _mc2226 = _mc;
return InvokeC(o_2130, "push", ref _mc2226[177], Call(box_12, V.Undef, ((V)((ToNum(s_2224) * (HW_2108 - 3D)))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(36D)), ((V)((DD_2109 - 8D))), ((V)((Truthy(gd_2216) ? "#3e2416" : "#26282e"))), (Truthy(gd_2216) ? Call(wd_36, V.Undef, Lit(ref _sh[237], _ln[237], ((V)(1D)))) : Call(mt_35, V.Undef, Lit(ref _sh[238], _ln[238], ((V)(1D)))))), Call(box_12, V.Undef, ((V)((ToNum(s_2224) * (HW_2108 - 3D)))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(2D)), ((V)((DD_2109 - 4D))), (Truthy(gd_2216) ? GOLD_45 : ((V)("#3a3c44"))), Call(mt_35, V.Undef, Lit(ref _sh[239], _ln[239], ((V)(0.8))))));
}, 1, "", true));
InvokeC(o_2130, "push", ref _mc2134[179], Call(box_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((-12D))), ((V)((W_2107 - 8D))), ((V)(3D)), ((V)(3D)), (Truthy(gd_2216) ? GOLD_45 : ((V)("#26282e"))), Call(mt_35, V.Undef, Lit(ref _sh[240], _ln[240], ((V)(0.8)), ((V)((Truthy(gd_2216) ? 1D : 0D)))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(((DD_2109 / 2D) - 3D))), ((V)((W_2107 - 6D))), ((V)(1D)), ((V)(0.6)), (Truthy(gd_2216) ? GOLD_45 : CY_2112), Call(em_40, V.Undef, Lit(ref _sh[241], _ln[241], ((V)(0.3))))));
if (SEqS(GetC(V_2105, "gear", ref _ic2133[111]), "tt")) {
InvokeSpread(o_2130, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(((-HW_2108) + 16D))), ((V)(0D)), ((V)(6D)), ((V)(22D)), ((V)(16D)), ((V)(18D)), ((V)("#3a2a1e")), Call(wd_36, V.Undef, Lit(ref _sh[242], _ln[242], ((V)(1D)))))).Spread(Call(rep_24, V.Undef, ((V)(8D)), Fn((V _arrowThis2234, int _argc2227, V i_2233, V _a2230, V _a2231, V _a2232, V[] _rest2228) => {
return Call(slab_15, V.Undef, ((V)((((-HW_2108) + 7.6) + (ToNum(i_2233) * 2.4)))), ((V)(2D)), ((V)(6D)), ((V)(0.8)), ((V)(18D)), ((V)(15D)), GetK(Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#f2c14a")), ((V)("#2c2d31")), ((V)("#4f9a4a")), ((V)("#e3946a")), ((V)("#8f7bff")), ((V)("#f4f1ea"))), i_2233), Call(pt_38, V.Undef, Lit(ref _sh[243], _ln[243], ((V)(0.3)))));
}, 1, "", true))).V);
}
}
}
}
}
}
g_2132 = GetC(V_2105, "gear", ref _ic2133[112]);
if (SEqS(g_2132, "ctrl")) {
InvokeSpread(o_2130, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(TOP_2110)), ((V)(DZ_2116)), ((V)(76D)), ((V)(3.4)), ((V)(32D)), ((V)("#1a1b20")), Call(mt_35, V.Undef, Lit(ref _sh[244], _ln[244], ((V)(2D)))))).Spread(InvokeC(decks_2115, "map", ref _mc2134[180], Fn((V _arrowThis2242, int _argc2235, V x_2241, V _a2238, V _a2239, V _a2240, V[] _rest2236) => {
return Call(cyl_13, V.Undef, x_2241, ((V)((TOP_2110 + 3.4))), ((V)((DZ_2116 + 2D))), ((V)(DR_2117)), ((V)(0.1)), ((V)("#2c2e35")), Call(mt_35, V.Undef, Lit(ref _sh[245], _ln[245], ((V)(24D)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(((-HW_2108) + 14D))), ((V)(TOP_2110)), ((V)((-10D))), ((V)(18D)), ((V)(7D)), ((V)(14D)), ((V)("#9aa3a8")), Call(mt_35, V.Undef, Lit(ref _sh[246], _ln[246], ((V)(1D)))))).Add(Call(slab_15, V.Undef, ((V)(((-HW_2108) + 14D))), ((V)((TOP_2110 + 7D))), ((V)((-16.6))), ((V)(22D)), ((V)(13D)), ((V)(0.8)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[247], _ln[247], ((V)(1D)))))).V);
} else {
if (SEqS(g_2132, "tt")) {
InvokeC(decks_2115, "forEach", ref _mc2134[182], Fn((V _arrowThis2250, int _argc2243, V x_2249, V _a2246, V _a2247, V _a2248, V[] _rest2244) => {
MC[] _mc2251 = _mc;
return InvokeC(o_2130, "push", ref _mc2251[181], Call(box_12, V.Undef, x_2249, ((V)(TOP_2110)), ((V)(DZ_2116)), ((V)(36D)), ((V)(5D)), ((V)(32D)), ((V)("#2a2b30")), Call(mt_35, V.Undef, Lit(ref _sh[248], _ln[248], ((V)(1.5))))), Call(cyl_13, V.Undef, ((V)((ToNum(x_2249) - 2D))), ((V)((TOP_2110 + 5D))), ((V)((DZ_2116 + 1D))), ((V)(13D)), ((V)(1.6)), ((V)("#c9cdd2")), Call(mt_35, V.Undef, Lit(ref _sh[249], _ln[249], ((V)(26D)), ((V)(1D))))), Call(cyl_13, V.Undef, Add(x_2249, ((V)(13D))), ((V)((TOP_2110 + 5D))), ((V)((DZ_2116 - 10D))), ((V)(2D)), ((V)(2D)), CH_44, Call(mt_35, V.Undef, Lit(ref _sh[250], _ln[250], ((V)(10D))))), Call(box_12, V.Undef, Add(x_2249, ((V)(14D))), ((V)((TOP_2110 + 5D))), ((V)((DZ_2116 + 9D))), ((V)(2D)), ((V)(1D)), ((V)(7D)), ((V)("#5a5f6a")), Call(mt_35, V.Undef, Lit(ref _sh[251], _ln[251], ((V)(0.4))))));
}, 1, "", true));
PushC(o_2130, ref _mc2134[183], Call(box_12, V.Undef, ((V)(0D)), ((V)(TOP_2110)), ((V)(DZ_2116)), ((V)(24D)), ((V)(6D)), ((V)(30D)), ((V)("#1d1e22")), Call(mt_35, V.Undef, Lit(ref _sh[252], _ln[252], ((V)(1.5))))));
} else {
if ((SEqS(g_2132, "cdj") || SEqS(g_2132, "cdj4"))) {
InvokeC(decks_2115, "forEach", ref _mc2134[185], Fn((V _arrowThis2259, int _argc2252, V x_2258, V _a2255, V _a2256, V _a2257, V[] _rest2253) => {
MC[] _mc2260 = _mc;
return InvokeC(o_2130, "push", ref _mc2260[184], Call(box_12, V.Undef, x_2258, ((V)(TOP_2110)), ((V)(DZ_2116)), ((V)((SEqS(g_2132, "cdj4") ? 26D : 30D))), ((V)(6D)), ((V)(36D)), ((V)("#1f2026")), Call(mt_35, V.Undef, Lit(ref _sh[253], _ln[253], ((V)(2D))))), Call(cyl_13, V.Undef, x_2258, ((V)((TOP_2110 + 6D))), ((V)((DZ_2116 + 3D))), ((V)(DR_2117)), ((V)(0.8)), ((V)("#3a3c44")), Call(mt_35, V.Undef, Lit(ref _sh[254], _ln[254], ((V)(26D)), ((V)(1D))))), Call(slab_15, V.Undef, x_2258, ((V)((TOP_2110 + 6D))), ((V)((DZ_2116 - 13D))), ((V)((SEqS(g_2132, "cdj4") ? 18D : 22D))), ((V)(6D)), ((V)(1D)), ((V)("#0b0c10")), Lit(ref _sh[255], _ln[255], ((V)(0.8)))));
}, 1, "", true));
PushC(o_2130, ref _mc2134[186], Call(box_12, V.Undef, ((V)(0D)), ((V)(TOP_2110)), ((V)(DZ_2116)), ((V)((SEqS(g_2132, "cdj4") ? 30D : 24D))), ((V)(7D)), ((V)(36D)), ((V)("#1a1b20")), Call(mt_35, V.Undef, Lit(ref _sh[256], _ln[256], ((V)(1.5))))));
if (SEqS(g_2132, "cdj4")) {
Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis2268, int _argc2261, V i_2267, V _a2264, V _a2265, V _a2266, V[] _rest2262) => {
MC[] _mc2269 = _mc;
return PushC(o_2130, ref _mc2269[187], Call(cyl_13, V.Undef, ((V)(((-9D) + (ToNum(i_2267) * 6D)))), ((V)((TOP_2110 + 7D))), ((V)((DZ_2116 - 4D))), ((V)(2.4)), ((V)(2.6)), GOLD_45, Call(mt_35, V.Undef, Lit(ref _sh[257], _ln[257], ((V)(14D)), ((V)(1D))))));
}, 1, "", true));
}
if (SEqS(GetC(V_2105, "body", ref _ic2133[113]), "truss")) {
InvokeC(o_2130, "push", ref _mc2134[188], Call(box_12, V.Undef, ((V)(((-HW_2108) + 10D))), ((V)(TOP_2110)), ((V)((-14D))), ((V)(14D)), ((V)(6D)), ((V)(12D)), ((V)("#9aa3a8")), Call(mt_35, V.Undef, Lit(ref _sh[258], _ln[258], ((V)(1D))))), Call(slab_15, V.Undef, ((V)(((-HW_2108) + 10D))), ((V)((TOP_2110 + 6D))), ((V)((-19.6))), ((V)(18D)), ((V)(11D)), ((V)(0.8)), ((V)("#2a2c33")), Call(mt_35, V.Undef, Lit(ref _sh[259], _ln[259], ((V)(1D))))));
}
} else {
if (SEqS(g_2132, "holo")) {
InvokeC(decks_2115, "forEach", ref _mc2134[190], Fn((V _arrowThis2277, int _argc2270, V x_2276, V _a2273, V _a2274, V _a2275, V[] _rest2271) => {
MC[] _mc2278 = _mc;
return InvokeC(o_2130, "push", ref _mc2278[189], Call(box_12, V.Undef, x_2276, ((V)(TOP_2110)), ((V)(DZ_2116)), ((V)(30D)), ((V)(2.4)), ((V)(30D)), ((V)("#1a1418")), Call(cer_37, V.Undef, Lit(ref _sh[260], _ln[260], ((V)(2D))))), Call(cyl_13, V.Undef, x_2276, ((V)((TOP_2110 + 2.4))), ((V)(DZ_2116)), ((V)(11.4)), ((V)(0.6)), CY_2112, Call(em_40, V.Undef, Lit(ref _sh[261], _ln[261], ((V)(26D)), ((V)(0.6))))));
}, 1, "", true));
PushC(o_2130, ref _mc2134[191], Call(box_12, V.Undef, ((V)(0D)), ((V)(TOP_2110)), ((V)(DZ_2116)), ((V)(22D)), ((V)(3D)), ((V)(30D)), ((V)("#1a1418")), Call(cer_37, V.Undef, Lit(ref _sh[262], _ln[262], ((V)(1.5))))));
}
}
}
}
return o_2130;
return default;
}, 1, "", true), ref _ic2120[114]);
SetC(D_2119, "fx", Fn((V _arrowThis2286, int _argc2279, V c_2285, V _a2282, V _a2283, V _a2284, V[] _rest2280) => {
MC[] _mc2331 = _mc;
IC[] _ic2296 = _ic;
V p_2287 = default;
V k_2288 = default;
JsStrBuf f_2289 = null;
JsStrBuf un_2290 = null;
V bk_2291 = default;
V g_2292 = default;
double FZ_2293 = 0;
V FP_2294 = default;
V defs_2295 = default;
p_2287 = GetC(c_2285, "p", ref _ic2296[115]);
k_2288 = GetC(c_2285, "k", ref _ic2296[116]);
f_2289 = new JsStrBuf("");
un_2290 = JsStrBuf.Local("");
bk_2291 = ((V)(""));
g_2292 = GetC(V_2105, "gear", ref _ic2296[117]);
InvokeC(decks_2115, "forEach", ref _mc2331[193], Fn((V _arrowThis2305, int _argc2297, V x_2303, V i_2304, V _a2301, V _a2302, V[] _rest2298) => {
MC[] _mc2319 = _mc;
V cx_2306 = default;
double cz_2307 = 0;
V M_2308 = default;
V spin_2309 = default;
JsStrBuf s_2310 = null;
cx_2306 = (SEqS(g_2292, "tt") ? ((V)((ToNum(x_2303) - 2D))) : x_2303);
cz_2307 = (DZ_2116 + (SEqS(g_2292, "tt") ? 1D : (SEqS(g_2292, "holo") ? 0D : (SEqS(g_2292, "ctrl") ? 2D : 3D))));
M_2308 = Call(planeH_30, V.Undef, p_2287, ((V)(DY_2118)), cx_2306, ((V)(cz_2307)));
spin_2309 = (Truthy(play_2106) ? Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)((SEqS(g_2292, "tt") ? 1.8 : 2.4))), ((V)(((-ToNum(i_2304)) * 0.3)))) : ((V)("")));
s_2310 = JsStrBuf.Local("");
if (SEqS(g_2292, "tt")) {
s_2310.Set(JsStrBuf.Begin().S("<circle r=\"").N(DR_2117).S("\" fill=\"#0d0d10\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(5D)), Fn((V _arrowThis2318, int _argc2311, V j_2317, V _a2314, V _a2315, V _a2316, V[] _rest2312) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(((DR_2117 - 1.6) - (ToNum(j_2317) * 1.4)))))).S("\" fill=\"none\" stroke=\"#2c2c32\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _mc2319[192], ((V)("")))).S("<g>").V(spin_2309).S("<circle r=\"4.2\" fill=\"").V(GetIdx(Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#f2c14a")), ((V)("#4f9a4a"))), (ToNum(i_2304) % 4D))).S("\"/><path d=\"M0 -4.2V-").N(DR_2117).S("\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"0.5\"/><path d=\"M-1.6 -2.2h3.2\" stroke=\"#ffffff\" stroke-width=\"0.5\"/></g><circle r=\"0.6\" fill=\"#d5dde2\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-DR_2117) * 0.7))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-DR_2117) * 0.45))))).S("A").N(DR_2117).S(" ").N(DR_2117).S(" 0 0 1 ").V(Call(f1_23, V.Undef, ((V)((DR_2117 * 0.2))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-DR_2117) * 0.95))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.25\"/>").End());
} else {
if (SEqS(g_2292, "holo")) {
s_2310.Set(JsStrBuf.Begin().S("<g>").V((Truthy(play_2106) ? Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(1.6)), ((V)(((-ToNum(i_2304)) * 0.4)))) : Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(8D))))).S("<circle r=\"").N(DR_2117).S("\" fill=\"none\" stroke=\"").V(CY_2112).S("\" stroke-width=\"0.8\" stroke-dasharray=\"3 1.4\" opacity=\"0.9\"/><circle r=\"").N((DR_2117 - 3D)).S("\" fill=\"none\" stroke=\"").V(MG_2113).S("\" stroke-width=\"0.5\" stroke-dasharray=\"1 1.6\"/></g><circle r=\"3\" fill=\"").V(CY_2112).S("\" opacity=\"0.5\"/>").End());
} else {
s_2310.Set(JsStrBuf.Begin().S("<circle r=\"").N(DR_2117).S("\" fill=\"url(#djJ)\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((DR_2117 - 2.2))))).S("\" fill=\"#202228\" stroke=\"#4a4d58\" stroke-width=\"0.3\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((DR_2117 * 0.42))))).S("\" fill=\"#0b0c10\" stroke=\"").V((Truthy(play_2106) ? CY_2112 : ((V)("#3a3c44")))).S("\" stroke-width=\"0.5\"/><g>").V(spin_2309).S("<path d=\"M0 ").V(Call(f1_23, V.Undef, ((V)(((-DR_2117) * 0.42))))).S("V").V(Call(f1_23, V.Undef, ((V)(((-DR_2117) * 0.2))))).S("\" stroke=\"").V((Truthy(play_2106) ? CY_2112 : ((V)("#6a6f78")))).S("\" stroke-width=\"0.7\"/><circle cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-DR_2117) + 1.1))))).S("\" r=\"0.5\" fill=\"#9aa3a8\"/></g>").End());
}
}
f_2289.S("<g transform=\"").V(M_2308).S("\">").S(s_2310.Str).S("</g>");
if (SEqS(g_2292, "tt")) {
V pv_2320 = default;
V tip_2321 = default;
pv_2320 = Call(p_2287, V.Undef, Add(x_2303, ((V)(13D))), ((V)((TOP_2110 + 7D))), ((V)((DZ_2116 - 10D))));
tip_2321 = Call(p_2287, V.Undef, ((V)(((ToNum(x_2303) - 2D) + (DR_2117 * 0.55)))), ((V)((DY_2118 + 0.6))), ((V)(((DZ_2116 + 1D) + (DR_2117 * 0.25)))));
f_2289.S("<path d=\"M").V(Call(P2_27, V.Undef, pv_2320)).S("L").V(Call(P2_27, V.Undef, tip_2321)).S("\" stroke=\"#d5dde2\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_2288)))))).S("\" stroke-linecap=\"round\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(tip_2321, 0)) - (1.2 * ToNum(k_2288))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(tip_2321, 1)) - (0.8 * ToNum(k_2288))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2288)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_2288)))))).S("\" fill=\"#2a2b30\"/>");
}
if ((SEqS(g_2292, "cdj") || SEqS(g_2292, "cdj4"))) {
V sc_2322 = default;
sc_2322 = Call(surf_55, V.Undef, p_2287, Arr(((V)((ToNum(x_2303) - 9D))), ((V)((TOP_2110 + 12D))), ((V)((DZ_2116 - 12.4)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_2289.S("<g transform=\"").V(sc_2322).S("\"><rect x=\"0.6\" y=\"0.6\" width=\"16.8\" height=\"4.8\" rx=\"0.5\" fill=\"#0a1830\"/><path d=\"M1.4 3H16.6\" stroke=\"#ff9d3c\" stroke-width=\"0.4\"/><path d=\"").V(Call(polyD_63, V.Undef, Call(rep_24, V.Undef, ((V)(16D)), FnTup((V _arrowThis2330, int _argc2323, V j_2329, V _a2326, V _a2327, V _a2328, V[] _rest2324) => {
return new Tup(Add(((V)(1.4)), j_2329), ((V)((3D + (FdLibm.Sin(ToNum(Add(((V)((ToNum(j_2329) * 1.7))), i_2304))) * 1.4)))));
}, 1, "", true)))).S("\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.35\"/>").S((Truthy(play_2106) ? JsStrBuf.Begin().S("<rect x=\"1.4\" y=\"1\" width=\"0.4\" height=\"4\" fill=\"#ffffff\">").V(Call(an_31, V.Undef, ((V)("x")), ((V)("1.4;16.4")), ((V)(2.4)), ((V)(((-ToNum(i_2304)) * 0.6))))).S("</rect>").End() : "")).S("</g>");
}
return default;
}, 2, "", true));
{
double mw_2332 = 0;
double my_2333 = 0;
V M_2334 = default;
JsStrBuf s_2335 = null;
double nch_2336 = 0;
mw_2332 = (SEqS(g_2292, "cdj4") ? 30D : (SEqS(g_2292, "tt") ? 24D : (SEqS(g_2292, "ctrl") ? 24D : 22D)));
my_2333 = ((TOP_2110 + (SEqS(g_2292, "tt") ? 6D : (SEqS(g_2292, "ctrl") ? 3.4 : (SEqS(g_2292, "holo") ? 3D : 7D)))) + 0.1);
M_2334 = Call(planeH_30, V.Undef, p_2287, ((V)(my_2333)), ((V)(0D)), ((V)(DZ_2116)));
s_2335 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((((-mw_2332) / 2D) + 1.4))))).S("\" y=\"-13\" width=\"").V(Call(f1_23, V.Undef, ((V)((mw_2332 - 2.8))))).S("\" height=\"26\" rx=\"1\" fill=\"").S((SEqS(g_2292, "holo") ? "#0a1a24" : "#111216")).S("\" opacity=\"0.9\"/>").End());
nch_2336 = (SEqS(g_2292, "cdj4") ? 4D : 2D);
Call(rep_24, V.Undef, ((V)(nch_2336)), Fn((V _arrowThis2344, int _argc2337, V i_2343, V _a2340, V _a2341, V _a2342, V[] _rest2338) => {
MC[] _mc2354 = _mc;
double x_2345 = 0;
x_2345 = ((((-mw_2332) / 2D) + 4D) + ((ToNum(i_2343) * (mw_2332 - 8D)) / Max(1D, (nch_2336 - 1D))));
s_2335.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(x_2345)))).S(" -2V7\" stroke=\"#000000\" stroke-width=\"1\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)((x_2345 - 1.4))))).S("\" y=\"").N((Truthy(play_2106) ? 0D : 3D)).S("\" width=\"2.8\" height=\"1.4\" rx=\"0.3\" fill=\"#e8eaee\">").V((Truthy(play_2106) ? Call(an_31, V.Undef, ((V)("y")), ((V)("0;4;1;3;0")), ((V)(1.8)), ((V)(((-ToNum(i_2343)) * 0.4)))) : ((V)("")))).S("</rect>").V(InvokeC(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis2353, int _argc2346, V j_2352, V _a2349, V _a2350, V _a2351, V[] _rest2347) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_2345)))).S("\" cy=\"").N(((-11D) + (ToNum(j_2352) * 3D))).S("\" r=\"1.1\" fill=\"").V((SEqS(g_2292, "cdj4") ? GOLD_45 : ((V)("#3a3c44")))).S("\" stroke=\"#9aa3a8\" stroke-width=\"0.2\"/>").End()));
}, 1, "", true)), "join", ref _mc2354[194], ((V)("")))).V(InvokeC(Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis2362, int _argc2355, V j_2361, V _a2358, V _a2359, V _a2360, V[] _rest2356) => {
MC[] _mc2371 = _mc;
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((x_2345 + 2.1))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((6D - (ToNum(j_2361) * 1.3)))))).S("\" width=\"1\" height=\"0.9\" fill=\"").S((GtN(j_2361, 4D) ? "#ff3b3b" : (GtN(j_2361, 3D) ? "#ffd84f" : "#4fdc6a"))).S("\" opacity=\"0.25\">").V((Truthy(play_2106) ? Call(anD_52, V.Undef, ((V)("opacity")), InvokeC(Call(rep_24, V.Undef, ((V)(5D)), Fn((V _arrowThis2370, int _argc2363, V t_2369, V _a2366, V _a2367, V _a2368, V[] _rest2364) => {
return ((V)((Ge(((V)(((((ToNum(t_2369) * 7D) + (ToNum(j_2361) * 3D)) + (ToNum(i_2343) * 5D)) % 6D))), j_2361) ? 1D : 0.2)));
}, 1, "", true)), "join", ref _mc2371[195], ((V)(";"))), ((V)(0.5)), ((V)(((-ToNum(i_2343)) * 0.13)))) : ((V)("")))).S("</rect>").End()));
}, 1, "", true)), "join", ref _mc2354[196], ((V)(""))));
return default;
}, 1, "", true));
s_2335.S("<path d=\"M-6 10.6H6\" stroke=\"#000000\" stroke-width=\"1.2\"/><g transform=\"translate(0 10.6)\"><rect x=\"-1\" y=\"-1.3\" width=\"2\" height=\"2.6\" rx=\"0.3\" fill=\"#e8eaee\">").V((Truthy(play_2106) ? Call(an_31, V.Undef, ((V)("x")), ((V)("-1;-6;3;-5;4;-1")), ((V)(1.2))) : ((V)("")))).S("</rect></g>");
f_2289.S("<g transform=\"").V(M_2334).S("\">").S(s_2335.Str).S("</g>");
}
if ((SEqS(g_2292, "ctrl") || (SEqS(g_2292, "cdj") && SEqS(GetC(V_2105, "body", ref _ic2296[118]), "truss")))) {
double lx_2372 = 0;
double ly_2373 = 0;
double lz_2374 = 0;
V sc_2375 = default;
lx_2372 = ((-HW_2108) + (SEqS(g_2292, "ctrl") ? 14D : 10D));
ly_2373 = (TOP_2110 + (SEqS(g_2292, "ctrl") ? 7D : 6D));
lz_2374 = (SEqS(g_2292, "ctrl") ? (-16.1) : (-19.1));
sc_2375 = Call(surf_55, V.Undef, p_2287, Arr(((V)((lx_2372 - 9.5))), ((V)((ly_2373 + 11.6))), ((V)(lz_2374))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_2289.S("<g transform=\"").V(sc_2375).S("\"><rect x=\"0.6\" y=\"0.6\" width=\"17.8\" height=\"10\" rx=\"0.5\" fill=\"#0b1426\"/>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc2331[197], Fn((V _arrowThis2383, int _argc2376, V j_2382, V _a2379, V _a2380, V _a2381, V[] _rest2377) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(polyD_63, V.Undef, Call(rep_24, V.Undef, ((V)(17D)), FnTup((V _arrowThis2391, int _argc2384, V t_2390, V _a2387, V _a2388, V _a2389, V[] _rest2385) => {
return new Tup(Add(((V)(1.2)), t_2390), ((V)(((3.4 + (ToNum(j_2382) * 4D)) + (FdLibm.Sin(((ToNum(t_2390) * 1.3) + (ToNum(j_2382) * 2D))) * 1.2)))));
}, 1, "", true)))).S("\" fill=\"none\" stroke=\"").V((Truthy(j_2382) ? MG_2113 : CY_2112)).S("\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[198], ((V)("")))).S((Truthy(play_2106) ? JsStrBuf.Begin().S("<rect x=\"9\" y=\"1\" width=\"0.3\" height=\"9.4\" fill=\"#ffffff\">").V(Call(an_31, V.Undef, ((V)("x")), ((V)("2;16")), ((V)(2D)))).S("</rect>").End() : "")).S("</g>");
}
FZ_2293 = (SEqS(GetC(V_2105, "body", ref _ic2296[121]), "table") ? ((DD_2109 / 2D) + 1D) : (SEqS(GetC(V_2105, "body", ref _ic2296[120]), "truss") ? ((DD_2109 / 2D) + 0.9) : (SEqS(GetC(V_2105, "body", ref _ic2296[119]), "altar") ? ((DD_2109 / 2D) + 1.1) : ((DD_2109 / 2D) + 0.25))));
FP_2294 = Fn((V _arrowThis2400, int _argc2392, V y_2398, V x0_2399, V _a2396, V _a2397, V[] _rest2393) => {
return Call(plane_29, V.Undef, p_2287, ((V)(FZ_2293)), y_2398, x0_2399);
}, 2, "", true);
if (SEqS(GetC(V_2105, "body", ref _ic2296[122]), "table")) {
JsStrBuf s_2401 = null;
s_2401 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"M0 0H").N((W_2107 - 6D)).S("V30H0Z\" fill=\"url(#djSh)\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis2409, int _argc2402, V i_2408, V _a2405, V _a2406, V _a2407, V[] _rest2403) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((10D + (ToNum(i_2408) * 19D))).S(" 0Q").N((13D + (ToNum(i_2408) * 19D))).S(" 15 ").N((9D + (ToNum(i_2408) * 19D))).S(" 30\" stroke=\"#c9bfa8\" stroke-width=\"0.6\" fill=\"none\" opacity=\"0.6\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[199], ((V)("")))).End());
s_2401.S("<text x=\"").N(((W_2107 / 2D) - 3D)).S("\" y=\"19\" text-anchor=\"middle\" font-family=\"Comic Sans MS, Marker Felt, cursive\" font-weight=\"700\" font-size=\"12\" fill=\"#1d1d22\" transform=\"rotate(-3 ").N((W_2107 / 2D)).S(" 16)\">DJ SQUISH</text>").V(InvokeC(Call(rep_24, V.Undef, ((V)(5D)), Fn((V _arrowThis2417, int _argc2410, V i_2416, V _a2413, V _a2414, V _a2415, V[] _rest2411) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((34D + (ToNum(i_2416) * 13D))).S(" ").N((20D + (ToNum(i_2416) % 2D))).S("v").N((3D + (ToNum(i_2416) % 3D))).S("\" stroke=\"#1d1d22\" stroke-width=\"0.7\" stroke-linecap=\"round\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[200], ((V)(""))));
s_2401.S("<path d=\"M92 0L95 6L91 11L96 17L93 24\" fill=\"none\" stroke=\"#8a7f68\" stroke-width=\"0.9\"/><path d=\"M92.5 0L95 6L91 11L96 17L93 24L94.6 23L97.4 16.6L92.6 11L96.6 6L94 0Z\" fill=\"#2a2620\" opacity=\"0.6\"/>");
s_2401.S("<rect x=\"-2\" y=\"-1\" width=\"10\" height=\"4\" fill=\"#b9bdc4\" opacity=\"0.92\" transform=\"rotate(-12 3 1)\"/><rect x=\"").N((W_2107 - 14D)).S("\" y=\"-1\" width=\"10\" height=\"4\" fill=\"#b9bdc4\" opacity=\"0.92\" transform=\"rotate(10 ").N((W_2107 - 9D)).S(" 1)\"/><path d=\"M14 8l1 2 2 0.2-1.6 1.4 0.6 2-2-1-1.8 1 0.4-2-1.4-1.4 2-0.2z\" fill=\"#f2c14a\"/>");
f_2289.S("<g transform=\"").V(Call(FP_2294, V.Undef, ((V)(36D)), ((V)(((-HW_2108) + 3D))))).S("\">").S(s_2401.Str).S("</g>");
} else {
if (SEqS(GetC(V_2105, "body", ref _ic2296[123]), "ply")) {
JsStrBuf s_2418 = null;
s_2418 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"").N(W_2107).S("\" height=\"38\" fill=\"url(#djPly)\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis2426, int _argc2419, V i_2425, V _a2422, V _a2423, V _a2424, V[] _rest2420) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 ").N((4D + (ToNum(i_2425) * 5D))).S("Q").N((W_2107 / 2D)).S(" ").N(((3D + (ToNum(i_2425) * 5D)) + (NumTruthy((ToNum(i_2425) % 2D)) ? 1.5 : (-1D)))).S(" ").N(W_2107).S(" ").N((5D + (ToNum(i_2425) * 5D))).S("\" stroke=\"#b8925e\" stroke-width=\"0.4\" fill=\"none\" opacity=\"0.6\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[201], ((V)("")))).End());
{
V BB_2427 = default;
double cx0_2428 = 0;
double cy0_2429 = 0;
BB_2427 = Arr(Arr(((V)((-16D))), ((V)(0D)), ((V)(7.4))), Arr(((V)((-6D))), ((V)((-3D))), ((V)(8.6))), Arr(((V)(5D)), ((V)((-1D))), ((V)(8D))), Arr(((V)(15D)), ((V)(1D)), ((V)(7D))), Arr(((V)((-10D))), ((V)(6D)), ((V)(6D))), Arr(((V)(9D)), ((V)(6D)), ((V)(6.4))), Arr(((V)(22D)), ((V)(4D)), ((V)(5D))));
cx0_2428 = (W_2107 / 2D);
cy0_2429 = 19D;
s_2418.S("<g transform=\"rotate(-4 ").N(cx0_2428).S(" ").N(cy0_2429).S(")\">").V(InvokeC(InvokeC(BB_2427, "map", ref _mc2331[202], Fn((V _arrowThis2443, int _argc2430, V _a2432, V _a2433, V _a2434, V _a2435, V[] _rest2431) => {
V x_2438 = default;
V y_2440 = default;
V r_2442 = default;
{ V _t2436 = ListOf(_a2432);
{ V _t2437 = GetIdx(_t2436, 0D);
x_2438 = _t2437; }
{ V _t2439 = GetIdx(_t2436, 1D);
y_2440 = _t2439; }
{ V _t2441 = GetIdx(_t2436, 2D);
r_2442 = _t2441; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Add(Add(((V)(cx0_2428)), x_2438), ((V)(1.2)))).S("\" cy=\"").V(Add(Add(((V)(cy0_2429)), y_2440), ((V)(1.4)))).S("\" r=\"").V(Add(r_2442, ((V)(1.2)))).S("\" fill=\"#1d1d22\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[203], ((V)("")))).V(InvokeC(InvokeC(BB_2427, "map", ref _mc2331[204], Fn((V _arrowThis2457, int _argc2444, V _a2446, V _a2447, V _a2448, V _a2449, V[] _rest2445) => {
V x_2452 = default;
V y_2454 = default;
V r_2456 = default;
{ V _t2450 = ListOf(_a2446);
{ V _t2451 = GetIdx(_t2450, 0D);
x_2452 = _t2451; }
{ V _t2453 = GetIdx(_t2450, 1D);
y_2454 = _t2453; }
{ V _t2455 = GetIdx(_t2450, 2D);
r_2456 = _t2455; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Add(((V)(cx0_2428)), x_2452)).S("\" cy=\"").V(Add(((V)(cy0_2429)), y_2454)).S("\" r=\"").V(Add(r_2456, ((V)(0.9)))).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[205], ((V)("")))).V(InvokeC(InvokeC(BB_2427, "map", ref _mc2331[206], Fn((V _arrowThis2471, int _argc2458, V _a2460, V _a2461, V _a2462, V _a2463, V[] _rest2459) => {
V x_2466 = default;
V y_2468 = default;
V r_2470 = default;
{ V _t2464 = ListOf(_a2460);
{ V _t2465 = GetIdx(_t2464, 0D);
x_2466 = _t2465; }
{ V _t2467 = GetIdx(_t2464, 1D);
y_2468 = _t2467; }
{ V _t2469 = GetIdx(_t2464, 2D);
r_2470 = _t2469; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Add(((V)(cx0_2428)), x_2466)).S("\" cy=\"").V(Add(((V)(cy0_2429)), y_2468)).S("\" r=\"").V(r_2470).S("\" fill=\"url(#djGr)\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[207], ((V)("")))).V(InvokeC(InvokeC(BB_2427, "map", ref _mc2331[208], Fn((V _arrowThis2485, int _argc2472, V _a2474, V _a2475, V _a2476, V _a2477, V[] _rest2473) => {
V x_2480 = default;
V y_2482 = default;
V r_2484 = default;
{ V _t2478 = ListOf(_a2474);
{ V _t2479 = GetIdx(_t2478, 0D);
x_2480 = _t2479; }
{ V _t2481 = GetIdx(_t2478, 1D);
y_2482 = _t2481; }
{ V _t2483 = GetIdx(_t2478, 2D);
r_2484 = _t2483; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(((V)(cx0_2428)), x_2480)) - (ToNum(r_2484) * 0.55)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(((V)(cy0_2429)), y_2482)) - (ToNum(r_2484) * 0.2)))))).S("q").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2484) * 0.2))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-ToNum(r_2484)) * 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2484) * 0.6))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-ToNum(r_2484)) * 0.55))))).S("\" stroke=\"#ffffff\" stroke-width=\"0.9\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.85\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[209], ((V)("")))).S("<path d=\"M").N((cx0_2428 - 26D)).S(" ").N((cy0_2429 - 2D)).S("l-5 -3m5 6l-6 1\" stroke=\"#1d1d22\" stroke-width=\"1\" stroke-linecap=\"round\"/><path d=\"M").N((cx0_2428 + 28D)).S(" ").N((cy0_2429 - 6D)).S("l5 -4m-4 8l6 -1\" stroke=\"#1d1d22\" stroke-width=\"1\" stroke-linecap=\"round\"/></g>");
}
InvokeC(Arr(Arr(((V)(3D)), ((V)(3D))), Arr(((V)((W_2107 - 3D))), ((V)(3D))), Arr(((V)(3D)), ((V)(35D))), Arr(((V)((W_2107 - 3D))), ((V)(35D))), Arr(((V)((W_2107 / 2D))), ((V)(3D))), Arr(((V)((W_2107 / 2D))), ((V)(35D)))), "forEach", ref _mc2331[210], Fn((V _arrowThis2497, int _argc2486, V _a2488, V _a2489, V _a2490, V _a2491, V[] _rest2487) => {
V x_2494 = default;
V y_2496 = default;
{ V _t2492 = ListOf(_a2488);
{ V _t2493 = GetIdx(_t2492, 0D);
x_2494 = _t2493; }
{ V _t2495 = GetIdx(_t2492, 1D);
y_2496 = _t2495; }
}
return ((V)(s_2418.S("<circle cx=\"").V(x_2494).S("\" cy=\"").V(y_2496).S("\" r=\"0.8\" fill=\"#8a8f96\" stroke=\"#4a4d52\" stroke-width=\"0.25\"/><path d=\"M").N((ToNum(x_2494) - 0.5)).S(" ").V(y_2496).S("h1\" stroke=\"#4a4d52\" stroke-width=\"0.25\"/>").Str));
}, 1, "", true));
s_2418.S("<rect x=\"22\" y=\"4\" width=\"9\" height=\"6\" rx=\"0.6\" fill=\"#f4f1ea\" transform=\"rotate(8 26 7)\"/><circle cx=\"26.4\" cy=\"7\" r=\"1.8\" fill=\"#d9363b\" transform=\"rotate(8 26 7)\"/><rect x=\"").N((W_2107 - 44D)).S("\" y=\"28\" width=\"8\" height=\"8\" rx=\"4\" fill=\"#ffd84f\" opacity=\"0.9\"/><path d=\"M").N((W_2107 - 42D)).S(" 32.6q2 1.6 4 0\" stroke=\"#1d1d22\" stroke-width=\"0.5\" fill=\"none\"/>");
Call(rep_24, V.Undef, ((V)(14D)), Fn((V _arrowThis2505, int _argc2498, V i_2504, V _a2501, V _a2502, V _a2503, V[] _rest2499) => {
V R3_2506 = default;
R3_2506 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("ply").V(i_2504).End())));
s_2418.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(Call(R3_2506, V.Undef)) * W_2107))))).S(" ").V(Call(f1_23, V.Undef, ((V)((32D + (ToNum(Call(R3_2506, V.Undef)) * 6D)))))).S("l").V(Call(f1_23, V.Undef, ((V)((2D + (ToNum(Call(R3_2506, V.Undef)) * 6D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((ToNum(Call(R3_2506, V.Undef)) - 0.5) * 1.4))))).S("\" stroke=\"#3a2a1a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.3 + (ToNum(Call(R3_2506, V.Undef)) * 0.5)))))).S("\" opacity=\"0.35\"/>");
return default;
}, 1, "", true));
s_2418.V(InvokeC(Call(rep_24, V.Undef, ((V)(9D)), Fn((V _arrowThis2514, int _argc2507, V i_2513, V _a2510, V _a2511, V _a2512, V[] _rest2508) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((((W_2107 / 2D) - 22D) + (ToNum(i_2513) * 5.5))).S(" ").N((26D + (ToNum(i_2513) % 3D))).S("v").N((3D + ((ToNum(i_2513) * 7D) % 5D))).S("\" stroke=\"").V(GetIdx(Arr(((V)("#ff4fb8")), ((V)("#3ff0ff")), ((V)("#ffd84f"))), (ToNum(i_2513) % 3D))).S("\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>").End()));
}, 1, "", true)), "join", ref _mc2331[211], ((V)(""))));
s_2418.S("<path d=\"M8 30q6-14 14-6t12-8\" fill=\"none\" stroke=\"#3ff0ff\" stroke-width=\"2.2\" stroke-linecap=\"round\"/><path d=\"M").N((W_2107 - 30D)).S(" 10l4 8 8 1-6 5 2 8-8-4-7 4 2-8-6-5 8-1z\" fill=\"#ffd84f\" stroke=\"#1d1d22\" stroke-width=\"0.6\"/><path d=\"M").N((W_2107 - 14D)).S(" 30c-3-6 3-10 0-16\" stroke=\"#ff4fb8\" stroke-width=\"1.8\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"14\" cy=\"10\" r=\"3\" fill=\"#7dff6a\" opacity=\"0.85\"/>");
Call(rep_24, V.Undef, ((V)(30D)), Fn((V _arrowThis2522, int _argc2515, V i_2521, V _a2518, V _a2519, V _a2520, V[] _rest2516) => {
V R2_2523 = default;
R2_2523 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("spr").V(i_2521).End())));
s_2418.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(Call(R2_2523, V.Undef)) * W_2107))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(Call(R2_2523, V.Undef)) * 36D))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.2 + (ToNum(Call(R2_2523, V.Undef)) * 0.4)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#ff4fb8")), ((V)("#3ff0ff")), ((V)("#1d1d22"))), (ToNum(i_2521) % 3D))).S("\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
f_2289.S("<g transform=\"").V(Call(FP_2294, V.Undef, ((V)(38D)), ((V)((-HW_2108))))).S("\">").S(s_2418.Str).S("</g>");
} else {
if (SEqS(GetC(V_2105, "body", ref _ic2296[124]), "truss")) {
V s_2524 = default;
s_2524 = ((V)(JsStrBuf.Begin().S("<rect width=\"").N((W_2107 - 4D)).S("\" height=\"32\" rx=\"1\" fill=\"url(#djAc)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)((Truthy(play_2106) ? "1;0.6;1" : "0.7;0.85;0.7"))), ((V)((Truthy(play_2106) ? 0.9 : 3D))))).S("</rect><text x=\"").N(((W_2107 / 2D) - 2D)).S("\" y=\"20\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-size=\"9\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"0.5\" opacity=\"0.8\" letter-spacing=\"2\">SQUISH</text><rect width=\"").N((W_2107 - 4D)).S("\" height=\"32\" rx=\"1\" fill=\"none\" stroke=\"").V(CY_2112).S("\" stroke-width=\"0.8\" opacity=\"0.9\"/>").End()));
f_2289.S("<g transform=\"").V(Call(FP_2294, V.Undef, ((V)(34D)), ((V)(((-HW_2108) + 2D))))).S("\">").V(s_2524).S("</g>");
} else {
if (SEqS(GetC(V_2105, "body", ref _ic2296[125]), "altar")) {
V R2_2525 = default;
double cols_2526 = 0;
double rows_2527 = 0;
double cw_2528 = 0;
double rh_2529 = 0;
JsStrBuf s_2530 = null;
R2_2525 = Call(rng_25, V.Undef, ((V)("alt")));
cols_2526 = 9D;
rows_2527 = 3D;
cw_2528 = (W_2107 / cols_2526);
rh_2529 = 12D;
s_2530 = JsStrBuf.Local("");
{
double r_2531 = 0;
r_2531 = 0D;
while (true) {
if (!((r_2531 < rows_2527))) break;
{
double i_2533 = 0;
i_2533 = 0D;
while (true) {
if (!((i_2533 < cols_2526))) break;
double x_2535 = 0;
double y_2536 = 0;
double j_2537 = 0;
V tri_2538 = default;
V tri2_2539 = default;
V mirror_2540 = default;
x_2535 = (i_2533 * cw_2528);
y_2536 = ((r_2531 * rh_2529) + ((r_2531 == 2D) ? 0D : 0D));
j_2537 = ((ToNum(Call(R2_2525, V.Undef)) - 0.5) * 3D);
tri_2538 = Arr(Arr(((V)(x_2535)), ((V)(y_2536))), Arr(((V)((x_2535 + cw_2528))), ((V)((y_2536 + (j_2537 * 0.5))))), Arr(((V)(((x_2535 + (cw_2528 * 0.5)) + j_2537))), ((V)((y_2536 + rh_2529)))));
tri2_2539 = Arr(Arr(((V)((x_2535 + cw_2528))), ((V)((y_2536 + (j_2537 * 0.5))))), Arr(((V)(((x_2535 + (cw_2528 * 1.5)) + j_2537))), ((V)((y_2536 + rh_2529)))), Arr(((V)(((x_2535 + (cw_2528 * 0.5)) + j_2537))), ((V)((y_2536 + rh_2529)))));
mirror_2540 = (LtN(Call(R2_2525, V.Undef), 0.3) ? V.True : V.False);
s_2530.S("<path d=\"").V(Call(polyD_63, V.Undef, tri_2538)).S("Z\" fill=\"").V((Truthy(mirror_2540) ? ((V)("url(#djMi)")) : Call(mix_22, V.Undef, OB_48, ((V)("#3a3026")), ((V)((ToNum(Call(R2_2525, V.Undef)) * 0.6)))))).S("\" stroke=\"#8a6c3a\" stroke-width=\"0.3\"/>").S(((i_2533 < (cols_2526 - 1D)) ? JsStrBuf.Begin().S("<path d=\"").V(Call(polyD_63, V.Undef, tri2_2539)).S("Z\" fill=\"").V(Call(mix_22, V.Undef, OB_48, ((V)("#2e261e")), Call(R2_2525, V.Undef))).S("\" stroke=\"#8a6c3a\" stroke-width=\"0.3\"/>").End() : ""));
if (Truthy(mirror_2540)) {
s_2530.S("<path d=\"").V(Call(polyD_63, V.Undef, tri_2538)).S("Z\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0;0.6;0")), ((V)(2.6)), ((V)(((-ToNum(Call(R2_2525, V.Undef))) * 2.6))))).S("</path>");
}
i_2533++;
}
}
r_2531++;
}
}
s_2530.S("<path d=\"M0 6L").N(W_2107).S(" 30M0 30L").N(W_2107).S(" 4\" stroke=\"").S((Truthy(play_2106) ? "#ffd28a" : "#b8945a")).S("\" stroke-width=\"0.6\" stroke-dasharray=\"6 60\" fill=\"none\">").V(Call(an_31, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-132")), ((V)((Truthy(play_2106) ? 1.4 : 4D))))).S("</path>");
f_2289.S("<g transform=\"").V(Call(FP_2294, V.Undef, ((V)(37D)), ((V)((-HW_2108))))).S("\"><g clip-path=\"url(#djAlt)\">").S(s_2530.Str).S("</g></g>");
} else {
if (SEqS(GetC(V_2105, "body", ref _ic2296[126]), "cyber")) {
Tup hc_2541 = default;
Tup fl_2542 = default;
hc_2541 = CallT(p_2287, V.Undef, ((V)(0D)), ((V)((TOP_2110 + 1D))), ((V)(0D)));
f_2289.S("<g opacity=\"0.85\"><ellipse cx=\"").V(Call(f1_23, V.Undef, hc_2541.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, hc_2541.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((HW_2108 + 14D) * ToNum(k_2288)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((((HW_2108 + 14D) * ToNum(k_2288)) * ToNum(SA_42)) * 0.62))))).S("\" fill=\"none\" stroke=\"").V(CY_2112).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_2288)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_2288)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_2288)))))).S("\">").V(Call(an_31, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;").V(Call(f1_23, V.Undef, ((V)(((-32D) * ToNum(k_2288)))))).End())), ((V)((Truthy(play_2106) ? 0.8 : 3D))))).S("</ellipse><ellipse cx=\"").V(Call(f1_23, V.Undef, hc_2541.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(hc_2541.Get(1)) - (8D * ToNum(k_2288))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((HW_2108 + 8D) * ToNum(k_2288)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((((HW_2108 + 8D) * ToNum(k_2288)) * ToNum(SA_42)) * 0.62))))).S("\" fill=\"none\" stroke=\"").V(MG_2113).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_2288)))))).S("\" opacity=\"0.6\"/></g>");
fl_2542 = CallT(p_2287, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)));
un_2290.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_2542.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_2542.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((HW_2108 * 1.1) * ToNum(k_2288)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((((HW_2108 * 1.1) * ToNum(k_2288)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(CY_2112).S("\" opacity=\"0.35\" filter=\"url(#djB)\"/>");
}
}
}
}
}
if (Truthy(play_2106)) {
double n_2543 = 0;
double ew_2544 = 0;
double x0_2545 = 0;
double bw_2546 = 0;
double ey_2547 = 0;
double eh_2548 = 0;
double yb_2549 = 0;
JsStrBuf s_2550 = null;
n_2543 = 22D;
ew_2544 = (W_2107 * 0.62);
x0_2545 = ((-ew_2544) / 2D);
bw_2546 = (ew_2544 / n_2543);
ey_2547 = (SEqS(GetC(V_2105, "body", ref _ic2296[129]), "table") ? 3D : (SEqS(GetC(V_2105, "body", ref _ic2296[128]), "ply") ? 3.2 : (SEqS(GetC(V_2105, "body", ref _ic2296[127]), "altar") ? 3D : 4D)));
eh_2548 = (SEqS(GetC(V_2105, "body", ref _ic2296[130]), "truss") ? 12D : 8D);
yb_2549 = (((TOP_2110 - ey_2547) - 1D) - eh_2548);
s_2550 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((x0_2545 - 1.2))))).S("\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, ((V)((ew_2544 + 2.4))))).S("\" height=\"").N((eh_2548 + 2D)).S("\" rx=\"1\" fill=\"#08090c\" opacity=\"0.88\"/>").End());
Call(rep_24, V.Undef, ((V)(n_2543)), Fn((V _arrowThis2558, int _argc2551, V i_2557, V _a2554, V _a2555, V _a2556, V[] _rest2552) => {
MC[] _mc2570 = _mc;
IC[] _ic2562 = _ic;
V R2_2559 = default;
V hs_2560 = default;
V h0_2561 = default;
R2_2559 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("eq").V(i_2557).V(GetC(S_2103, "v", ref _ic2562[131])).End())));
hs_2560 = Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis2569, int _argc2563, V _a2565, V _a2566, V _a2567, V _a2568, V[] _rest2564) => {
return Call(f1_23, V.Undef, ((V)((1D + (ToNum(Call(R2_2559, V.Undef)) * (eh_2548 - 1D))))));
}, 0, "", true));
h0_2561 = (Truthy(play_2106) ? GetI(hs_2560, 0) : ((V)("1")));
s_2550.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((x0_2545 + (ToNum(i_2557) * bw_2546)) + 0.3))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((eh_2548 + 1D) - ToNum(h0_2561)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((bw_2546 - 0.6))))).S("\" height=\"").V(h0_2561).S("\" fill=\"url(#").S((Truthy(LUX_2111) ? "djEqW" : "djEq")).S(")\">").V((Truthy(play_2106) ? Add(Call(an_31, V.Undef, ((V)("height")), InvokeC(InvokeC(hs_2560, "concat", ref _mc2570[212], GetI(hs_2560, 0)), "join", ref _mc2570[213], ((V)(";"))), Call(n4_26, V.Undef, ((V)((0.7 + (ToNum(Call(R2_2559, V.Undef)) * 0.5)))))), Call(an_31, V.Undef, ((V)("y")), InvokeC(InvokeC(InvokeC(hs_2560, "concat", ref _mc2570[214], GetI(hs_2560, 0)), "map", ref _mc2570[215], Fn((V _arrowThis2578, int _argc2571, V h_2577, V _a2574, V _a2575, V _a2576, V[] _rest2572) => {
return Call(f1_23, V.Undef, ((V)(((eh_2548 + 1D) - ToNum(h_2577)))));
}, 1, "", true)), "join", ref _mc2570[216], ((V)(";"))), Call(n4_26, V.Undef, ((V)((0.7 + (ToNum(Call(R2_2559, V.Undef)) * 0.5))))))) : Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.4")), ((V)(2.4)), ((V)(((-ToNum(i_2557)) * 0.1)))))).S("</rect>");
return default;
}, 1, "", true));
f_2289.S("<g transform=\"").V(Call(plane_29, V.Undef, p_2287, ((V)((FZ_2293 + 0.2))), ((V)(((yb_2549 + eh_2548) + 2D))), ((V)(0D)))).S("\">").S(s_2550.Str).S("</g>");
}
if (Truthy(play_2106)) {
Tup fl_2579 = default;
Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis2587, int _argc2580, V i_2586, V _a2583, V _a2584, V _a2585, V[] _rest2581) => {
double s_2588 = 0;
V st_2589 = default;
V R2_2590 = default;
double dx_2591 = 0;
double dy_2592 = 0;
double b_2593 = 0;
s_2588 = (NumTruthy((ToNum(i_2586) % 2D)) ? 1D : (-1D));
st_2589 = Call(p_2287, V.Undef, ((V)((s_2588 * (HW_2108 + 4D)))), ((V)((TOP_2110 + 14D))), ((V)(12D)));
R2_2590 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("nt").V(i_2586).End())));
dx_2591 = ((s_2588 * (14D + (ToNum(Call(R2_2590, V.Undef)) * 18D))) * ToNum(k_2288));
dy_2592 = ((-(50D + (ToNum(Call(R2_2590, V.Undef)) * 30D))) * ToNum(k_2288));
b_2593 = ((-ToNum(i_2586)) * 0.45);
f_2289.S("<g transform=\"translate(").V(Call(P2_27, V.Undef, st_2589)).S(")\">").V(Call(atL_54, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().V(Call(P2_27, V.Undef, st_2589)).S(";").V(Call(f1_23, V.Undef, Add(GetI(st_2589, 0), ((V)(dx_2591))))).S(" ").V(Call(f1_23, V.Undef, Add(GetI(st_2589, 1), ((V)(dy_2592))))).End())), ((V)(2.7)), ((V)(b_2593)))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), ((V)(2.7)), ((V)(b_2593)))).S("<g transform=\"scale(").V(Call(n4_26, V.Undef, ((V)((ToNum(k_2288) * 1.1))))).S(")\"><path d=\"M0 0V-7L5 -8.6V-1.6\" fill=\"none\" stroke=\"").V(GetIdx(Arr(CY_2112, MG_2113, ((V)("#ffd84f"))), (ToNum(i_2586) % 3D))).S("\" stroke-width=\"1\"/><ellipse cx=\"-1.3\" cy=\"0.2\" rx=\"1.6\" ry=\"1.2\" fill=\"").V(GetIdx(Arr(CY_2112, MG_2113, ((V)("#ffd84f"))), (ToNum(i_2586) % 3D))).S("\"/><ellipse cx=\"3.7\" cy=\"-1.4\" rx=\"1.6\" ry=\"1.2\" fill=\"").V(GetIdx(Arr(CY_2112, MG_2113, ((V)("#ffd84f"))), (ToNum(i_2586) % 3D))).S("\"/></g></g>");
return default;
}, 1, "", true));
un_2290.S("<g transform=\"").V(Call(planeH_30, V.Undef, p_2287, ((V)(0.4)), ((V)(0D)), ((V)(0D)))).S("\">").V(InvokeC(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis2601, int _argc2594, V j_2600, V _a2597, V _a2598, V _a2599, V[] _rest2595) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").N(HW_2108).S("\" ry=\"").N((DD_2109 * 0.8)).S("\" fill=\"none\" stroke=\"").V((NumTruthy((ToNum(j_2600) % 2D)) ? MG_2113 : CY_2112)).S("\" stroke-width=\"1.4\">").V(Call(an_31, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().N(HW_2108).S(";").N((HW_2108 + 70D)).End())), ((V)(2.1)), ((V)(((-ToNum(j_2600)) * 0.7))))).V(Call(an_31, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().N((DD_2109 * 0.8)).S(";").N(((DD_2109 * 0.8) + 70D)).End())), ((V)(2.1)), ((V)(((-ToNum(j_2600)) * 0.7))))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(2.1)), ((V)(((-ToNum(j_2600)) * 0.7))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc2331[217], ((V)("")))).S("</g>");
fl_2579 = CallT(p_2287, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_2290.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_2579.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_2579.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((HW_2108 * 1.4) * ToNum(k_2288)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((((HW_2108 * 1.4) * ToNum(k_2288)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(MG_2113).S("\" opacity=\"0.2\" filter=\"url(#djB)\">").V(Call(an_31, V.Undef, ((V)("fill")), ((V)(JsStrBuf.Begin().V(MG_2113).S(";").V(CY_2112).S(";").V(MG_2113).End())), ((V)(2.4)))).S("</ellipse>");
}
defs_2295 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Add(Add(Add(Add(Add(PAW_69, Call(BLUR_33, V.Undef, ((V)("djB")), ((V)(1.4)))), Call(G_61, V.Undef, ((V)("djJ")), Arr(Arr(((V)(0D)), ((V)("#5a5f6a"))), Arr(((V)(0.5)), ((V)("#2a2c33"))), Arr(((V)(1D)), ((V)("#14151a")))), Lit(ref _sh[263], _ln[263], ((V)(1D)), ((V)("cx=\"40%\" cy=\"35%\" r=\"70%\""))))), Call(G_61, V.Undef, ((V)("djEq")), Arr(Arr(((V)(0D)), ((V)("#ff4fb8"))), Arr(((V)(0.5)), ((V)("#ffd84f"))), Arr(((V)(1D)), ((V)("#3ff0ff")))), Lit(ref _sh[264], _ln[264], ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))))), Call(G_61, V.Undef, ((V)("djEqW")), Arr(Arr(((V)(0D)), ((V)("#fff0c8"))), Arr(((V)(0.5)), ((V)("#ffd28a"))), Arr(((V)(1D)), ((V)("#e8945a")))), Lit(ref _sh[265], _ln[265], ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))))), Call(G_61, V.Undef, ((V)("djSh")), Arr(Arr(((V)(0D)), ((V)("#f6f2e8"))), Arr(((V)(0.5)), ((V)("#ece4d2"))), Arr(((V)(1D)), ((V)("#d9cfb8")))), Lit(ref _sh[266], _ln[266], ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))))), Call(G_61, V.Undef, ((V)("djPly")), Arr(Arr(((V)(0D)), ((V)("#e2c496"))), Arr(((V)(1D)), ((V)("#c9a46e")))), Lit(ref _sh[267], _ln[267], ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))))), Call(G_61, V.Undef, ((V)("djGr")), Arr(Arr(((V)(0D)), ((V)("#ff4fb8"))), Arr(((V)(0.5)), ((V)("#ffd84f"))), Arr(((V)(1D)), ((V)("#3ff0ff")))))), Call(G_61, V.Undef, ((V)("djAc")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.55))), Arr(((V)(0.5)), ((V)("#f2f0ec")), ((V)(0.3))), Arr(((V)(1D)), ((V)("#ffe6c4")), ((V)(0.5)))), Lit(ref _sh[268], _ln[268], ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))))), Call(G_61, V.Undef, ((V)("djMi")), Arr(Arr(((V)(0D)), ((V)("#fff6e6"))), Arr(((V)(0.45)), ((V)("#b8a68a"))), Arr(((V)(0.55)), ((V)("#f2e6d0"))), Arr(((V)(1D)), ((V)("#7a6a54")))), Lit(ref _sh[269], _ln[269], ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"")))))).S("<clipPath id=\"djAlt\"><rect width=\"").N(W_2107).S("\" height=\"34\"/></clipPath>").End()));
return Lit(ref _sh[270], _ln[270], defs_2295, ((V)(un_2290.Str)), bk_2291, ((V)(f_2289.Str)), Call(bbOf_34, V.Undef, InvokeC(Arr(Call(p_2287, V.Undef, ((V)(((-HW_2108) - 6D))), ((V)((TOP_2110 + 20D))), ((V)((((-DD_2109) / 2D) - 6D)))), Call(p_2287, V.Undef, ((V)((HW_2108 + 6D))), ((V)((TOP_2110 + 20D))), ((V)((((-DD_2109) / 2D) - 6D)))), Call(p_2287, V.Undef, ((V)(((-HW_2108) - 6D))), ((V)(0D)), ((V)(((DD_2109 / 2D) + 6D)))), Call(p_2287, V.Undef, ((V)((HW_2108 + 6D))), ((V)(0D)), ((V)(((DD_2109 / 2D) + 6D)))), Call(p_2287, V.Undef, ((V)(((-HW_2108) - 30D))), ((V)((TOP_2110 + 70D))), ((V)(12D))), Call(p_2287, V.Undef, ((V)((HW_2108 + 30D))), ((V)((TOP_2110 + 70D))), ((V)(12D)))), "concat", ref _mc2331[218], Call(plBB_68, V.Undef, p_2287, GetC(PL_66, "djBooth", ref _ic2296[132]))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2120[133]);
return D_2119;
return default;
}, 1, "", true), ref _ic77[134]);
SetC(N_39, "microLux", Fn((V _arrowThis2609, int _argc2602, V S_2608, V _a2605, V _a2606, V _a2607, V[] _rest2603) => {
IC[] _ic2650 = _ic;
V OAK_2610 = default;
V GR_2611 = default;
V SS_2612 = default;
V D_2613 = default;
OAK_2610 = ((V)("#c99a62"));
GR_2611 = ((V)("#2b2d31"));
SS_2612 = ((V)("#cfd3d8"));
D_2613 = Lit(ref _sh[271], _ln[271], ((V)(58D)), ((V)(48D)));
SetC(D_2613, "build", Fn((V _arrowThis2621, int _argc2614, V P_2620, V _a2617, V _a2618, V _a2619, V[] _rest2615) => {
MC[] _mc2636 = _mc;
V o_2622 = default;
o_2622 = Arr();
InvokeC(Arr(Arr(((V)((-12D))), ((V)((-10D)))), Arr(((V)(12D)), ((V)((-10D)))), Arr(((V)((-12D))), ((V)(10D))), Arr(((V)(12D)), ((V)(10D)))), "forEach", ref _mc2636[220], Fn((V _arrowThis2634, int _argc2623, V _a2625, V _a2626, V _a2627, V _a2628, V[] _rest2624) => {
MC[] _mc2635 = _mc;
V x_2631 = default;
V z_2633 = default;
{ V _t2629 = ListOf(_a2625);
{ V _t2630 = GetIdx(_t2629, 0D);
x_2631 = _t2630; }
{ V _t2632 = GetIdx(_t2629, 1D);
z_2633 = _t2632; }
}
return PushC(o_2622, ref _mc2635[219], Call(cyl_13, V.Undef, x_2631, ((V)(0D)), z_2633, ((V)(1.3)), ((V)(36D)), ((V)("#1d1d20")), Call(mt_35, V.Undef, Lit(ref _sh[272], _ln[272], ((V)(8D))))));
}, 1, "", true));
InvokeC(o_2622, "push", ref _mc2636[221], Call(arcW_17, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(0D)), ((V)(13.4)), ((V)(11.4)), ((V)(1.1)), ((V)(1.1)), ((V)(0D)), ((V)((2D * PI_41))), ((V)("#1d1d20")), Call(mt_35, V.Undef, Lit(ref _sh[273], _ln[273], ((V)(24D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(20D)), ((V)(3.2)), OAK_2610, Call(wd_36, V.Undef, Lit(ref _sh[274], _ln[274], ((V)(16.5)), ((V)(30D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(2.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.2)), ((V)(0D)), ((V)(0.97))))))));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-11D)))), Arr(((V)(17D)), ((V)((-11D)))), Arr(((V)((-17D))), ((V)(11D))), Arr(((V)(17D)), ((V)(11D)))), "forEach", ref _mc2636[223], Fn((V _arrowThis2648, int _argc2637, V _a2639, V _a2640, V _a2641, V _a2642, V[] _rest2638) => {
MC[] _mc2649 = _mc;
V x_2645 = default;
V z_2647 = default;
{ V _t2643 = ListOf(_a2639);
{ V _t2644 = GetIdx(_t2643, 0D);
x_2645 = _t2644; }
{ V _t2646 = GetIdx(_t2643, 1D);
z_2647 = _t2646; }
}
return PushC(o_2622, ref _mc2649[222], Call(cyl_13, V.Undef, x_2645, ((V)(39.2)), z_2647, ((V)(1.4)), ((V)(0.8)), ((V)("#111114")), Lit(ref _sh[275], _ln[275], ((V)(8D)))));
}, 1, "", true));
Invoke(o_2622, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(44D)), ((V)(25D)), ((V)(31D)), GR_2611, Call(mt_35, V.Undef, Lit(ref _sh[276], _ln[276], ((V)(3.4))))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(40.4)), ((V)(15.6)), ((V)(43.2)), ((V)(24.2)), ((V)(0.6)), SS_2612, Call(mt_35, V.Undef, Lit(ref _sh[277], _ln[277], ((V)(3.2)), ((V)(1D))))), Call(slab_15, V.Undef, ((V)((-5.2))), ((V)(41.4)), ((V)(16.1)), ((V)(32D)), ((V)(22.2)), ((V)(0.7)), ((V)("#0c0d10")), Call(cer_37, V.Undef, Lit(ref _sh[278], _ln[278], ((V)(2.2))))), Call(slab_15, V.Undef, ((V)(16.2)), ((V)(41.4)), ((V)(16.1)), ((V)(9.2)), ((V)(22.2)), ((V)(0.7)), ((V)("#141518")), Call(cer_37, V.Undef, Lit(ref _sh[279], _ln[279], ((V)(1.8))))), Call(box_12, V.Undef, ((V)(10.4)), ((V)(43D)), ((V)(16.6)), ((V)(0.8)), ((V)(18D)), ((V)(1.2)), SS_2612, Call(mt_35, V.Undef, Lit(ref _sh[280], _ln[280], ((V)(0.4)), ((V)(1D))))));
return o_2622;
return default;
}, 1, "", true), ref _ic2650[135]);
SetC(D_2613, "fx", Fn((V _arrowThis2658, int _argc2651, V c_2657, V _a2654, V _a2655, V _a2656, V[] _rest2652) => {
MC[] _mc2674 = _mc;
IC[] _ic2665 = _ic;
V p_2659 = default;
V k_2660 = default;
JsStrBuf f_2661 = null;
JsStrBuf v_2662 = null;
V tp_2663 = default;
V defs_2664 = default;
p_2659 = GetC(c_2657, "p", ref _ic2665[136]);
k_2660 = GetC(c_2657, "k", ref _ic2665[137]);
f_2661 = JsStrBuf.Local("");
f_2661.S("<g transform=\"").V(Call(plane_29, V.Undef, p_2659, ((V)(16.9)), ((V)(61.4)), ((V)((-19D))))).S("\"><rect x=\"0.6\" y=\"0.6\" width=\"26\" height=\"17\" rx=\"1.6\" fill=\"url(#mlW)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.8;1;0.8")), ((V)(2.2)))).S("</rect><g transform=\"translate(13.6 13.4)\"><ellipse rx=\"9\" ry=\"1.8\" fill=\"#ffffff\" opacity=\"0.3\"/><g>").V(Call(atS_32, V.Undef, ((V)("scale")), ((V)("1 1;0.6 1;1 1")), ((V)(3D)))).S("<path d=\"M-3.6 0L-3 -6Q0 -7.6 3 -6L3.6 0Z\" fill=\"#f6efdc\" stroke=\"#cbb48a\" stroke-width=\"0.3\"/><g>").V(Call(atS_32, V.Undef, ((V)("scale")), ((V)("1 1;1.06 1.12;1 1")), ((V)(1.4)))).S("<rect x=\"-2.8\" y=\"-4.6\" width=\"5.6\" height=\"1.6\" fill=\"#d9363b\"/></g></g></g>").S("<rect x=\"0.6\" y=\"0.6\" width=\"26\" height=\"17\" rx=\"1.6\" fill=\"url(#mlG)\"/><path d=\"M4 2L10 17\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.18\"/></g>");
f_2661.S("<g transform=\"").V(Call(plane_29, V.Undef, p_2659, ((V)(16.9)), ((V)(62.4)), ((V)(12.2)))).S("\"><rect x=\"0.6\" y=\"1\" width=\"7.2\" height=\"3.4\" rx=\"0.6\" fill=\"#05070a\"/><text x=\"4.2\" y=\"3.6\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"2.5\" fill=\"#7fe8ff\">1:30").V(Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.55")), ((V)(1D)))).S("</text>").S("<circle cx=\"4.2\" cy=\"9.4\" r=\"2.6\" fill=\"none\" stroke=\"#7fe8ff\" stroke-width=\"0.35\" opacity=\"0.8\"/><circle cx=\"4.2\" cy=\"9.4\" r=\"1.9\" fill=\"#1d1f24\" stroke=\"").V(SS_2612).S("\" stroke-width=\"0.3\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis2673, int _argc2666, V i_2672, V _a2669, V _a2670, V _a2671, V[] _rest2667) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N((1.8 + (ToNum(i_2672) * 1.6))).S("\" cy=\"14.6\" r=\"0.5\" fill=\"#9aa3a8\"/>").End()));
}, 1, "", true)), "join", ref _mc2674[224], ((V)("")))).S("<rect x=\"1.4\" y=\"17\" width=\"5.6\" height=\"2\" rx=\"0.5\" fill=\"none\" stroke=\"#4fdc6a\" stroke-width=\"0.3\"/></g>");
v_2662 = new JsStrBuf("");
Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis2682, int _argc2675, V i_2681, V _a2678, V _a2679, V _a2680, V[] _rest2676) => {
return ((V)(v_2662.S("<path d=\"M").N((3D + (ToNum(i_2681) * 3.4))).S(" 4V15\" stroke=\"#1a1b1e\" stroke-width=\"0.7\" stroke-linecap=\"round\"/>").Str));
}, 1, "", true));
f_2661.S("<g transform=\"").V(InvokeC(GetC(RD_8, "H3", ref _ic2665[138]), "planeX", ref _mc2674[225], p_2659, ((V)(22.15)), ((V)(62D)), ((V)((-10D))))).S("\">").S(v_2662.Str).S("</g>");
tp_2663 = Call(surf_55, V.Undef, p_2659, Arr(((V)((-22D))), ((V)(65.1)), ((V)((-15.5)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
f_2661.S("<g transform=\"").V(tp_2663).S("\"><rect x=\"1\" y=\"1\" width=\"42\" height=\"29\" rx=\"3\" fill=\"url(#mlT)\"/></g>");
defs_2664 = Add(Add(Call(G_61, V.Undef, ((V)("mlW")), Arr(Arr(((V)(0D)), ((V)("#ffe6a8"))), Arr(((V)(0.6)), ((V)("#f2b45a"))), Arr(((V)(1D)), ((V)("#8a4f1e")))), Lit(ref _sh[281], _ln[281], ((V)(1D)), ((V)("cx=\"50%\" cy=\"65%\" r=\"75%\"")))), Call(G_61, V.Undef, ((V)("mlG")), Arr(Arr(((V)(0D)), ((V)("#0a0b0e")), ((V)(0.55))), Arr(((V)(0.4)), ((V)("#0a0b0e")), ((V)(0.2))), Arr(((V)(0.55)), ((V)("#ffffff")), ((V)(0.12))), Arr(((V)(0.6)), ((V)("#0a0b0e")), ((V)(0.25))), Arr(((V)(1D)), ((V)("#0a0b0e")), ((V)(0.55)))), Lit(ref _sh[282], _ln[282], ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))))), Call(G_61, V.Undef, ((V)("mlT")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.18))), Arr(((V)(0.5)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.15)))), Lit(ref _sh[283], _ln[283], ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"")))));
return Lit(ref _sh[284], _ln[284], defs_2664, ((V)(f_2661.Str)));
return default;
}, 1, "", true), ref _ic2650[139]);
return D_2613;
return default;
}, 1, "", true), ref _ic77[140]);
draw4_74 = GetC(RD_8, "draw", ref _ic77[141]);
SetC(RD_8, "draw", Fn((V _arrowThis2691, int _argc2683, V r_2689, V o_2690, V _a2687, V _a2688, V[] _rest2684) => {
MC[] _mc2697 = _mc;
IC[] _ic2693 = _ic;
V res_2692 = default;
res_2692 = Call(draw4_74, V.Undef, r_2689, o_2690);
if (Truthy(((!(Truthy(res_2692)) ? V.True : V.False) is var _t2694 && Truthy(_t2694) ? _t2694 : GetC(res_2692, "_p5", ref _ic2693[142])))) {
return res_2692;
}
SetC(res_2692, "_p5", ((V)(1D)), ref _ic2693[143]);
try {
V p_2695 = default;
V sp_2696 = default;
p_2695 = InvokeC(RD_8, "projOf", ref _mc2697[226], ((V)(1D)));
sp_2696 = (Truthy(GetC(r_2689, "spec", ref _ic2693[145])) ? GetI(InvokeC(GetC(r_2689, "spec", ref _ic2693[144]), "split", ref _mc2697[227], NewRegExp(RX3, "[.@*+]", "")), 0) : ((V)("")));
if (Truthy((GetK(PL_66, sp_2696) is var _t2698 && !Truthy(_t2698) ? _t2698 : GetC(res_2692, "bb", ref _ic2693[146])))) {
SetC(res_2692, "players", InvokeC(Call(plOf_67, V.Undef, sp_2696, (o_2690 is var _t2710 && !Truthy(_t2710) ? _t2710 : GetC(o_2690, "st", ref _ic2693[153]))), "map", ref _mc2697[228], Fn((V _arrowThis2706, int _argc2699, V q_2705, V _a2702, V _a2703, V _a2704, V[] _rest2700) => {
IC[] _ic2708 = _ic;
Tup s_2707 = default;
s_2707 = CallT(p_2695, V.Undef, GetC(q_2705, "x", ref _ic2708[147]), ((V)(0D)), GetC(q_2705, "z", ref _ic2708[148]));
return Lit(ref _sh[285], _ln[285], s_2707.Get(0), s_2707.Get(1), GetC(q_2705, "v", ref _ic2708[149]), GetC(q_2705, "a", ref _ic2708[150]), (!(!(Truthy(GetC(q_2705, "b", ref _ic2708[151])))) ? V.True : V.False), (GetC(q_2705, "d", ref _ic2708[152]) is var _t2709 && Truthy(_t2709) ? _t2709 : ((V)(0D))));
return default;
}, 1, "", true)), ref _ic2693[154]);
}
if (Truthy((GetC(r_2689, "fog", ref _ic2693[155]) is var _t2711 && !Truthy(_t2711) ? _t2711 : GetC(res_2692, "bb", ref _ic2693[156])))) {
V F_2712 = default;
V pr_2713 = default;
Tup o0_2714 = default;
Tup dv_2715 = default;
V dl_2716 = default;
F_2712 = GetC(r_2689, "fog", ref _ic2693[157]);
pr_2713 = Fn((V _arrowThis2724, int _argc2717, V q_2723, V _a2720, V _a2721, V _a2722, V[] _rest2718) => {
return Call(p_2695, V.Undef, GetI(q_2723, 0), GetI(q_2723, 1), GetI(q_2723, 2));
}, 1, "", true);
o0_2714 = CallT(p_2695, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dv_2715 = CallT(pr_2713, V.Undef, (GetC(F_2712, "dir", ref _ic2693[158]) is var _t2725 && Truthy(_t2725) ? _t2725 : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
dl_2716 = (((V)(Hypot((ToNum(dv_2715.Get(0)) - ToNum(o0_2714.Get(0))), (ToNum(dv_2715.Get(1)) - ToNum(o0_2714.Get(1)))))) is var _t2726 && Truthy(_t2726) ? _t2726 : ((V)(1D)));
SetC(res_2692, "fog", Lit(ref _sh[286], _ln[286], GetC(F_2712, "t", ref _ic2693[159]), GetC(F_2712, "style", ref _ic2693[160]), GetC(F_2712, "tint", ref _ic2693[161]), InvokeC(GetC(F_2712, "at", ref _ic2693[162]), "map", ref _mc2697[229], pr_2713), Arr(((V)(((ToNum(dv_2715.Get(0)) - ToNum(o0_2714.Get(0))) / ToNum(dl_2716)))), ((V)(((ToNum(dv_2715.Get(1)) - ToNum(o0_2714.Get(1))) / ToNum(dl_2716))))), Call(pr_2713, V.Undef, (GetC(F_2712, "fl", ref _ic2693[163]) is var _t2727 && Truthy(_t2727) ? _t2727 : Arr(GetI(GetI(GetC(F_2712, "at", ref _ic2693[164]), 0), 0), ((V)(0D)), GetI(GetI(GetC(F_2712, "at", ref _ic2693[165]), 0), 2)))), (Truthy(GetC(F_2712, "cf", ref _ic2693[167])) ? Call(pr_2713, V.Undef, GetC(F_2712, "cf", ref _ic2693[166])) : V.Null)), ref _ic2693[168]);
}
} catch (System.Exception _ex2728) {
V e_2729 = default;
e_2729 = Caught(_ex2728);
InvokeC(GV("console", ref _ic2693[170]), "warn", ref _mc2697[230], ((V)("reno plus5")), GetC(r_2689, "id", ref _ic2693[169]), e_2729);
}
return res_2692;
return default;
}, 2, "", true), ref _ic77[171]);
DJN_75 = ((V)("Tap the booth and a creature steps up in boss shades and a studio headset: one paw holding the ear cup, the other pumping the crowd, head bobbing to the beat while the decks spin and the EQ pumps."));
SetC(RD_8, "SET5", Lit(ref _sh[319], _ln[319], Lit(ref _sh[287], _ln[287], ((V)("pinball5")), ((V)("pin")), ((V)("Playable")), ((V)("A classic pinball cabinet: angled playfield under glass, two flippers, three pop bumpers, slingshots, a lit backglass with a score display and neon trim. Tap to play a ball."))), Lit(ref _sh[288], _ln[288], ((V)("danceCab")), ((V)("dance")), ((V)("2-player")), ((V)("An upright rhythm cabinet with a big screen, light-up marquee and two floor pads. Arrows scroll up the screen and the pad panels light on the beat. Tap and two creatures dance."))), Lit(ref _sh[289], _ln[289], ((V)("glowTable")), ((V)("table")), ((V)("2-player")), Arr(((V)("Air Hockey")), ((V)("Billiards"))), ((V)("GAME")), ((V)("A flip-top glow table: an icy air-hockey surface or a UV billiards felt with LED pockets. Tap and two creatures play a live match."))), Lit(ref _sh[291], _ln[291], ((V)("bubbleFan")), ((V)("Blows bubbles")), Lit(ref _sh[290], _ln[290], ((V)(1D)), ((V)("bubble")), Arr(Arr(((V)(0D)), ((V)(82D)), ((V)(10D)))), Arr(((V)(0.5)), ((V)(0.25)), ((V)(0.87)))), ((V)("A retro floor fan that turns side to side, with a bubble-wand wheel spinning through a soap tray in front of the grille. Tap to switch on more bubbles."))), Lit(ref _sh[293], _ln[293], ((V)("fogMini")), ((V)("Fog \u00b7 light")), Lit(ref _sh[292], _ln[292], ((V)(2D)), ((V)("jet")), Arr(Arr(((V)(27D)), ((V)(15D)), ((V)(0D)))), Arr(((V)(1D)), ((V)(0.05)), ((V)(0.3))), Arr(((V)(40D)), ((V)(0D)), ((V)(10D)))), ((V)("A small Halloween fog machine with a carry handle, fluid tank and wired remote. Tap for short, light puffs that clear quickly."))), Lit(ref _sh[295], _ln[295], ((V)("hazer")), ((V)("Haze \u00b7 medium")), Lit(ref _sh[294], _ln[294], ((V)(3D)), ((V)("haze")), Arr(Arr(((V)(12D)), ((V)(31D)), ((V)(0D)))), Arr(((V)(1D)), ((V)(0.1)), ((V)(0.35))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)("#f2efff")), ((V)("#d6c8ff")), ((V)("#f6f6fa")))), ((V)("A pro hazer on a road case with two UV blacklight cannons. Tap for a wider haze that settles into a low fog bank under UV light."))), Lit(ref _sh[297], _ln[297], ((V)("cryoJets")), ((V)("CO2 \u00b7 heavy")), Lit(ref _sh[296], _ln[296], ((V)(4D)), ((V)("up")), Arr(Arr(((V)((-40D))), ((V)(47D)), ((V)(10D))), Arr(((V)(40D)), ((V)(47D)), ((V)(10D)))), Arr(((V)(0D)), ((V)(0D)), ((V)(16D))), Arr(((V)(6D)), ((V)(36D)), ((V)(24D))), Arr(((V)("#ffffff")), ((V)("#e6f4ff")))), ((V)("Two cryo CO2 jets on a steel tank shoot freezing white columns, and a confetti cannon fires on the beat. Tap for dense bursts and a thick, lasting floor fog."))), Lit(ref _sh[299], _ln[299], ((V)("mistMatrix")), ((V)("Mist \u00b7 max")), Lit(ref _sh[298], _ln[298], ((V)(5D)), ((V)("mist")), Arr(Arr(((V)(0D)), ((V)(84D)), ((V)(0D))), Arr(((V)(0D)), ((V)(98D)), ((V)(0D))), Arr(((V)(0D)), ((V)(110D)), ((V)(0D)))), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)("#f6fbff")), ((V)("#eaf2ff")), ((V)("#fff4e6")))), ((V)("An obsidian and titanium column with three floating mist rings and a zero-gravity bubble cloud. Tap for the densest, longest-lasting mist in the club."))), Lit(ref _sh[301], _ln[301], ((V)("bassReactor")), ((V)("Bass + haze")), Lit(ref _sh[300], _ln[300], ((V)(5D)), ((V)("ring")), Arr(Arr(((V)(0D)), ((V)(6D)), ((V)(4D)))), Arr(((V)(0D)), ((V)(0D)), ((V)(4D))), Arr(((V)("#eef6ff")), ((V)("#f6ead6")))), ((V)("Twin obsidian reactor towers with titanium drivers and a black-glass sub sphere levitating between them. Tap to play: sonic beams pulse and a haze ring rolls out across the floor."))), Lit(ref _sh[303], _ln[303], ((V)("djBooth")), Lit(ref _sh[302], _ln[302], ((V)("table"))), ((V)("dj")), ((V)("DJ set")), ((V)(JsStrBuf.Begin().S("A folding table with a cracked bed-sheet banner and a cheap 2-deck controller. ").V(DJN_75).End()))), Lit(ref _sh[305], _ln[305], ((V)("djBooth")), Lit(ref _sh[304], _ln[304], ((V)("plywood"))), ((V)("dj")), ((V)("DJ set")), ((V)(JsStrBuf.Begin().S("A plywood booth with a graffiti front, two turntables and a club mixer. ").V(DJN_75).End()))), Lit(ref _sh[307], _ln[307], ((V)("djBooth")), Lit(ref _sh[306], _ln[306], ((V)("truss"))), ((V)("dj")), ((V)("DJ set")), ((V)(JsStrBuf.Begin().S("Brushed aluminium truss with an edge-lit acrylic shield, two CDJs, a mixer and a laptop. ").V(DJN_75).End()))), Lit(ref _sh[309], _ln[309], ((V)("djBooth")), Lit(ref _sh[308], _ln[308], ((V)("altar"))), ((V)("dj")), ((V)("DJ set")), ((V)(JsStrBuf.Begin().S("A faceted obsidian altar with mirror shards and projection-mapped light lines. ").V(DJN_75).End()))), Lit(ref _sh[311], _ln[311], ((V)("djBooth")), Lit(ref _sh[310], _ln[310], ((V)("cyber"))), ((V)("dj")), ((V)("DJ set")), ((V)(JsStrBuf.Begin().S("A booth lifted on hydraulic pistons, with holographic jog rings and a 360\u00b0 hologram halo. ").V(DJN_75).End()))), Lit(ref _sh[313], _ln[313], ((V)("djBooth")), Lit(ref _sh[312], _ln[312], ((V)("ctrl"))), ((V)("dj")), ((V)("DJ set")), ((V)(JsStrBuf.Begin().S("A 2-channel controller and laptop on a black DJ desk. ").V(DJN_75).End()))), Lit(ref _sh[315], _ln[315], ((V)("djBooth")), Lit(ref _sh[314], _ln[314], ((V)("vinyl"))), ((V)("dj")), ((V)("DJ set")), ((V)(JsStrBuf.Begin().S("Two direct-drive turntables and a 4-channel mixer, with a crate of records under the desk. ").V(DJN_75).End()))), Lit(ref _sh[317], _ln[317], ((V)("djBooth")), Lit(ref _sh[316], _ln[316], ((V)("quad"))), ((V)("dj")), ((V)("DJ set")), ((V)(JsStrBuf.Begin().S("Four flagship CDJs around a gold rotary mixer on a wide gold-trimmed desk. ").V(DJN_75).End()))), Lit(ref _sh[318], _ln[318], ((V)("microLux")), ((V)("Compact Graphite Microwave on an Oak Stool")), ((V)("Popping")), ((V)("A modern compact microwave: graphite body, flush black-glass door, touch strip with a glowing timer, on a round oak stool. Popcorn puffs up inside.")))), ref _ic77[172]);
edit4_76 = GetC(RD_8, "edit", ref _ic77[173]);
SetC(RD_8, "edit", Fn((V _arrowThis2737, int _argc2730, V rows_2736, V _a2733, V _a2734, V _a2735, V[] _rest2731) => {
MC[] _mc2747 = _mc;
return InvokeC(Call(edit4_76, V.Undef, rows_2736), "map", ref _mc2747[231], Fn((V _arrowThis2745, int _argc2738, V r_2744, V _a2741, V _a2742, V _a2743, V[] _rest2739) => {
IC[] _ic2746 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET5", ref _ic2746[176]), GetC(r_2744, "id", ref _ic2746[177]))) ? Object_assign(NewObj(0).V, r_2744, GetK(GetC(RD_8, "SET5", ref _ic2746[174]), GetC(r_2744, "id", ref _ic2746[175]))) : r_2744);
}, 1, "", true));
}, 1, "", true), ref _ic77[178]);
SetC(RD_8, "PLUS5", ((V)(1D)), ref _ic77[179]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
