// reno-plus17.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus17_js
    {

        // n4 (reno-plus17.js:8), called directly
        static double H184(double v_118) { return (Round((v_118 * 10000D)) / 10000D); }
        // rA (reno-plus17.js:250), called directly
        static double H1595(double y_1582) { return ((12D * (0.8 + ((0.2 * y_1582) / 24D))) + 0.15); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(79);
_mc = NewMC(272);
_sh = new Shape[302];
_ln = new string[][] {
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "yaw" },
new string[] { "n", "noOut", "op" },
new string[] { "r", "yaw" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut", "op" },
new string[] { "sy", "k", "n", "shine", "mat" },
new string[] { "k", "n", "shine", "mat" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "n", "rg" },
new string[] { "r", "bev" },
new string[] { "r", "noOut", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "r", "yaw" },
new string[] { "w", "d", "topH", "topZ", "topW", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op", "shine" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw" },
new string[] { "k", "n", "noOut" },
new string[] { "k", "n", "noOut" },
new string[] { "r", "op", "shine" },
new string[] { "n", "op", "shine", "rg" },
new string[] { "k", "n" },
new string[] { "n", "mat", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "op" },
new string[] { "n", "rg" },
new string[] { "r", "op", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw", "op" },
new string[] { "n", "mat", "rg" },
new string[] { "front" },
new string[] { "w", "d", "topH", "topW", "glow", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "op", "shine" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "n" },
new string[] { "n" },
new string[] { "front", "bb" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n", "sy", "shine" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "sy", "k", "n", "shine", "mat" },
new string[] { "k", "n", "sy" },
new string[] { "k", "n" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "n" },
new string[] { "r" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n", "op", "shine", "rg" },
new string[] { "n", "op" },
new string[] { "r", "op", "yaw" },
new string[] { "r", "op", "yaw" },
new string[] { "n" },
new string[] { "n", "mat", "rg" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "op", "shine", "rg" },
new string[] { "n", "op" },
new string[] { "r", "op", "yaw" },
new string[] { "r", "op", "yaw" },
new string[] { "n" },
new string[] { "front" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "k", "n", "shine" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "k", "n", "sx" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "front" },
new string[] { "w", "d", "roam", "build", "fx" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw", "noOut" },
new string[] { "r", "yaw" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "yaw" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw", "noOut", "op" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n", "sz" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "mat", "rg" },
new string[] { "r" },
new string[] { "r", "yaw" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "op", "shine" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw", "noOut" },
new string[] { "r", "yaw" },
new string[] { "r", "op", "shine", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "r", "op", "noOut", "shine" },
new string[] { "r", "op", "noOut", "shine" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "small", "build", "fx" },
new string[] { "n", "rg", "r" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "yaw", "r" },
new string[] { "yaw", "r", "noOut" },
new string[] { "front" },
new string[] { "w", "d", "small", "build", "fx" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "build", "wrap" },
new string[] { "front" },
new string[] { "w", "d", "small", "build", "layers", "fx" },
new string[] { "r", "bev", "mat" },
new string[] { "r", "bev", "mat" },
new string[] { "r", "noOut" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "k", "n", "sy" },
new string[] { "mat", "n", "rg" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r", "bev", "op", "mat" },
new string[] { "r", "bev", "op" },
new string[] { "n", "op" },
new string[] { "n", "op" },
new string[] { "k", "n", "sy", "op" },
new string[] { "n", "op", "mat" },
new string[] { "r", "op", "yaw" },
new string[] { "n", "op" },
new string[] { "bb", "back", "front" },
new string[] { "w", "d", "small", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "small", "build", "fx" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "MOV-003", "MOV-023", "MOV-043", "MOV-063", "MOV-083", "MOV-007", "MOV-047", "MOV-067", "MOV-087", "MOV-017", "MOV-037", "MOV-057", "MOV-077", "MOV-097", "MOV-008", "MOV-028", "MOV-048", "MOV-068", "MOV-088" }
};
Call(Named(boot_67 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic62 = _ic;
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
V pillowY_19 = default;
V pillowZ_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V N_24 = default;
double PI_25 = 0;
V GOLD_26 = default;
V CH_27 = default;
V xf_28 = default;
V tilt_29 = default;
V tiltAll_30 = default;
V rotF_31 = default;
V rod_32 = default;
V pipe_33 = default;
V fxEll_34 = default;
V frame_35 = default;
V kern_36 = default;
V cup_37 = default;
V holder_38 = default;
V an_39 = default;
V FONT_40 = default;
V W__41 = default;
V M__42 = default;
V F__43 = default;
V L__44 = default;
V PL_45 = default;
V G__46 = default;
V em_47 = default;
V rep_48 = default;
V P2_49 = default;
V n4_50 = default;
V R0_51 = default;
V CASE_52 = default;
V spark_53 = default;
V puffs_54 = default;
V can_55 = default;
V slTilt_56 = default;
V SLP_57 = default;
V slAt_58 = default;
double TX_59 = 0;
double STY_60 = 0;
V edit16_61 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic62[0]), "RenoDraw", ref _ic62[1]);
X_9 = GetC(GV("window", ref _ic62[2]), "House3D", ref _ic62[3]);
if (!(Truthy(((((RD_8 is var _t63 && !Truthy(_t63) ? _t63 : GetC(RD_8, "PLUS16", ref _ic62[4])) is var _t64 && !Truthy(_t64) ? _t64 : GetC(RD_8, "H16", ref _ic62[5])) is var _t65 && !Truthy(_t65) ? _t65 : X_9) is var _t66 && !Truthy(_t66) ? _t66 : GetC(X_9, "K", ref _ic62[6]))))) {
Call(GV("setTimeout", ref _ic62[7]), V.Undef, boot_67.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS17", ref _ic62[8]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic62[9]);
{ V _t68 = K_10;
if (_t68.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t68));
{ V _t69 = Get(_t68, "solid");
solid_11 = _t69; }
{ V _t70 = Get(_t68, "box");
box_12 = _t70; }
{ V _t71 = Get(_t68, "cyl");
cyl_13 = _t71; }
{ V _t72 = Get(_t68, "ball");
ball_14 = _t72; }
{ V _t73 = Get(_t68, "slab");
slab_15 = _t73; }
{ V _t74 = Get(_t68, "slabX");
slabX_16 = _t74; }
{ V _t75 = Get(_t68, "arcW");
arcW_17 = _t75; }
{ V _t76 = Get(_t68, "disc");
disc_18 = _t76; }
{ V _t77 = Get(_t68, "pillowY");
pillowY_19 = _t77; }
{ V _t78 = Get(_t68, "pillowZ");
pillowZ_20 = _t78; }
{ V _t79 = Get(_t68, "shade");
shade_21 = _t79; }
{ V _t80 = Get(_t68, "mix");
mix_22 = _t80; }
{ V _t81 = Get(_t68, "f1");
f1_23 = _t81; } }
N_24 = GetC(RD_8, "N", ref _ic62[10]);
PI_25 = System.Math.PI;
GOLD_26 = ((V)("#e2b14a"));
CH_27 = ((V)("#d5dde2"));
{ V _t82 = GetC(RD_8, "H16", ref _ic62[11]);
if (_t82.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t82));
{ V _t83 = Get(_t82, "xf");
xf_28 = _t83; }
{ V _t84 = Get(_t82, "tilt");
tilt_29 = _t84; }
{ V _t85 = Get(_t82, "tiltAll");
tiltAll_30 = _t85; }
{ V _t86 = Get(_t82, "rotF");
rotF_31 = _t86; }
{ V _t87 = Get(_t82, "rod");
rod_32 = _t87; }
{ V _t88 = Get(_t82, "pipe");
pipe_33 = _t88; }
{ V _t89 = Get(_t82, "fxEll");
fxEll_34 = _t89; }
{ V _t90 = Get(_t82, "frame");
frame_35 = _t90; }
{ V _t91 = Get(_t82, "kern");
kern_36 = _t91; }
{ V _t92 = Get(_t82, "cup");
cup_37 = _t92; }
{ V _t93 = Get(_t82, "holder");
holder_38 = _t93; }
{ V _t94 = Get(_t82, "an");
an_39 = _t94; }
{ V _t95 = Get(_t82, "FONT");
FONT_40 = _t95; }
{ V _t96 = Get(_t82, "W_");
W__41 = _t96; }
{ V _t97 = Get(_t82, "M_");
M__42 = _t97; }
{ V _t98 = Get(_t82, "F_");
F__43 = _t98; }
{ V _t99 = Get(_t82, "L_");
L__44 = _t99; }
{ V _t100 = Get(_t82, "PL");
PL_45 = _t100; }
{ V _t101 = Get(_t82, "G_");
G__46 = _t101; }
{ V _t102 = Get(_t82, "em");
em_47 = _t102; }
{ V _t103 = Get(_t82, "rep");
rep_48 = _t103; } }
P2_49 = Fn((V _arrowThis111, int _argc104, V q_110, V _a107, V _a108, V _a109, V[] _rest105) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_110, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_110, 1))).End()));
}, 1, "", true);
n4_50 = Fn((V _arrowThis119, int _argc112, V v_118, V _a115, V _a116, V _a117, V[] _rest113) => {
return ((V)((Round((ToNum(v_118) * 10000D)) / 10000D)));
}, 1, "", true);
R0_51 = Fn((V _arrowThis127, int _argc120, V s_126, V _a123, V _a124, V _a125, V[] _rest121) => {
MC[] _mc131 = _mc;
V h_128 = default;
h_128 = ((V)(7D));
{
foreach (V _k129 in new JsIter(((V)(ToStrS(s_126))))) {
V ch_130 = default;
ch_130 = _k129;
h_128 = ((V)(((double)(ToInt32(ToNum(Add(((V)((ToNum(h_128) * 31D))), InvokeC(ch_130, "charCodeAt", ref _mc131[0], ((V)(0D)))))) | ToInt32(0D)))));
}
}
h_128 = (((V)(System.Math.Abs(ToNum(h_128)))) is var _t132 && Truthy(_t132) ? _t132 : ((V)(1D)));
return Fn((V _arrowThis139, int _argc133, V _a135, V _a136, V _a137, V _a138, V[] _rest134) => {
h_128 = ((V)(((double)(ToInt32(((ToNum(h_128) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_128)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
CASE_52 = Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#f2c94c")), ((V)("#4f9a4a")), ((V)("#8a55c8")), ((V)("#ff9d4a")), ((V)("#2a2d34")), ((V)("#e86fa8")), ((V)("#3fc0c8")));
spark_53 = Fn((V _arrowThis153, int _argc140, V c_146, V x_147, V y_148, V z_149, V[] _rest141) => {
MC[] _mc154 = _mc;
IC[] _ic155 = _ic;
V s_150 = default;
V b_151 = default;
V col_152 = default;
s_150 = (_argc140 > 4 ? _rest141[0] : V.Undef);
b_151 = (_argc140 > 5 ? _rest141[1] : V.Undef);
col_152 = (_argc140 > 6 ? _rest141[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_49, V.Undef, InvokeC(c_146, "p", ref _mc154[1], x_147, y_148, z_149))).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(c_146, "k", ref _ic155[12])) * ToNum((s_150 is var _t156 && Truthy(_t156) ? _t156 : ((V)(1D))))))))).S(")\"><path d=\"M0 -4L1 -1L4 0L1 1L0 4L-1 1L-4 0L-1 -1Z\" fill=\"").V((col_152 is var _t157 && Truthy(_t157) ? _t157 : ((V)("#ffffff")))).S("\" opacity=\"0\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(1.8)), b_151)).S("</path></g>").End()));
}, 7, "", true);
puffs_54 = Fn((V _arrowThis171, int _argc158, V c_164, V x_165, V y_166, V z_167, V[] _rest159) => {
MC[] _mc190 = _mc;
V n_168 = default;
V col_169 = default;
V d_170 = default;
n_168 = (_argc158 > 4 ? _rest159[0] : V.Undef);
col_169 = (_argc158 > 5 ? _rest159[1] : V.Undef);
d_170 = (_argc158 > 6 ? _rest159[2] : V.Undef);
return InvokeC(Call(rep_48, V.Undef, n_168, Fn((V _arrowThis179, int _argc172, V i_178, V _a175, V _a176, V _a177, V[] _rest173) => {
MC[] _mc182 = _mc;
IC[] _ic185 = _ic;
V q_180 = default;
double b_181 = 0;
q_180 = InvokeC(c_164, "p", ref _mc182[2], Add(x_165, ((V)((((ToNum(i_178) % 3D) - 1D) * 2.4)))), y_166, z_167);
b_181 = H184((((-ToNum(i_178)) * ToNum((d_170 is var _t183 && Truthy(_t183) ? _t183 : ((V)(2.4))))) / ToNum(n_168)));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(q_180, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_180, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(GetC(c_164, "k", ref _ic185[13]))))))).S("\" fill=\"").V((col_169 is var _t186 && Truthy(_t186) ? _t186 : ((V)("#ffffff")))).S("\" opacity=\"0\">").V(Call(an_39, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_180, 1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_180, 1)) - (14D * ToNum(GetC(c_164, "k", ref _ic185[14])))))))).End())), (d_170 is var _t187 && Truthy(_t187) ? _t187 : ((V)(2.4))), ((V)(b_181)))).V(Call(an_39, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(GetC(c_164, "k", ref _ic185[15]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((3.4 * ToNum(GetC(c_164, "k", ref _ic185[16]))))))).End())), (d_170 is var _t188 && Truthy(_t188) ? _t188 : ((V)(2.4))), ((V)(b_181)))).V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), (d_170 is var _t189 && Truthy(_t189) ? _t189 : ((V)(2.4))), ((V)(b_181)))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _mc190[3], ((V)("")));
}, 7, "", true);
can_55 = FnTup((V _arrowThis202, int _argc191, V x_197, V y_198, V z_199, V col_200, V[] _rest192) => {
V h_201 = default;
h_201 = (_argc191 > 4 ? _rest192[0] : V.Undef);
return new Tup(Call(cyl_13, V.Undef, x_197, y_198, z_199, ((V)(3.2)), (h_201 is var _t203 && Truthy(_t203) ? _t203 : ((V)(10D))), col_200, Call(M__42, V.Undef, Lit(ref _sh[0], _ln[0], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(0.8)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum((h_201 is var _t204 && Truthy(_t204) ? _t204 : ((V)(10D)))) - 0.8))), ((V)(0D)), ((V)(1D))), Arr((h_201 is var _t205 && Truthy(_t205) ? _t205 : ((V)(10D))), ((V)(0D)), ((V)(0.8))))))), Call(cyl_13, V.Undef, x_197, Add(y_198, ((V)((ToNum((h_201 is var _t206 && Truthy(_t206) ? _t206 : ((V)(10D)))) * 0.42)))), z_199, ((V)(3.25)), ((V)(2D)), ((V)("#ffffff")), Lit(ref _sh[1], _ln[1], ((V)(12D)), ((V)(1D)))), Call(cyl_13, V.Undef, x_197, Add(y_198, (h_201 is var _t207 && Truthy(_t207) ? _t207 : ((V)(10D)))), z_199, ((V)(2.6)), ((V)(0.3)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[2], _ln[2], ((V)(10D)), ((V)(1D))))));
}, 5, "", true);
SetC(N_24, "crate17", Fn((V _arrowThis215, int _argc208, V S_214, V _a211, V _a212, V _a213, V[] _rest209) => {
return Lit(ref _sh[16], _ln[16], ((V)(98D)), ((V)(50D)), ((V)(31D)), ((V)(60D)), Fn((V _arrowThis222, int _argc216, V _a218, V _a219, V _a220, V _a221, V[] _rest217) => {
MC[] _mc273 = _mc;
V o_223 = default;
V BL_224 = default;
V BD_225 = default;
V PLY_226 = default;
o_223 = Arr();
BL_224 = ((V)("#3f7fc8"));
BD_225 = Call(shade_21, V.Undef, BL_224, ((V)(0.68)));
PLY_226 = ((V)("#d9b98a"));
InvokeC(Arr(((V)((-21D))), ((V)(21D))), "forEach", ref _mc273[7], Fn((V _arrowThis234, int _argc227, V x_233, V _a230, V _a231, V _a232, V[] _rest228) => {
MC[] _mc238 = _mc;
double w_235 = 0;
double h_236 = 0;
double d_237 = 0;
w_235 = 40D;
h_236 = 28D;
d_237 = 38D;
InvokeC(o_223, "push", ref _mc238[4], Call(box_12, V.Undef, x_233, ((V)(0D)), ((V)(0D)), ((V)(w_235)), ((V)(h_236)), ((V)(d_237)), BL_224, Call(PL_45, V.Undef, Lit(ref _sh[3], _ln[3], ((V)(3D)), ((V)(1.2))))), Call(box_12, V.Undef, x_233, ((V)(0D)), ((V)(0D)), ((V)((w_235 + 1.4))), ((V)(3.4)), ((V)((d_237 + 1.4))), Call(shade_21, V.Undef, BL_224, ((V)(0.88))), Call(PL_45, V.Undef, Lit(ref _sh[4], _ln[4], ((V)(3.4))))), Call(box_12, V.Undef, x_233, ((V)((h_236 - 3.4))), ((V)(0D)), ((V)((w_235 + 1.4))), ((V)(3.4)), ((V)((d_237 + 1.4))), Call(shade_21, V.Undef, BL_224, ((V)(0.88))), Call(PL_45, V.Undef, Lit(ref _sh[5], _ln[5], ((V)(3.4))))));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis246, int _argc239, V i_245, V _a242, V _a243, V _a244, V[] _rest240) => {
return Call(rep_48, V.Undef, ((V)(2D)), Fn((V _arrowThis254, int _argc247, V j_253, V _a250, V _a251, V _a252, V[] _rest248) => {
MC[] _mc255 = _mc;
return PushC(o_223, ref _mc255[5], Call(box_12, V.Undef, ((V)(((ToNum(x_233) - 12D) + (ToNum(i_245) * 12D)))), ((V)((6D + (ToNum(j_253) * 9.6)))), ((V)(((d_237 / 2D) + 0.05))), ((V)(8.4)), ((V)(6.6)), ((V)(0.4)), BD_225, Lit(ref _sh[6], _ln[6], ((V)(1.6)), ((V)(1D)), ((V)("pl")))));
}, 1, "", true));
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis263, int _argc256, V i_262, V _a259, V _a260, V _a261, V[] _rest257) => {
return Call(rep_48, V.Undef, ((V)(2D)), Fn((V _arrowThis271, int _argc264, V j_270, V _a267, V _a268, V _a269, V[] _rest265) => {
MC[] _mc272 = _mc;
return PushC(o_223, ref _mc272[6], Call(box_12, V.Undef, Add(Add(x_233, ((V)((w_235 / 2D)))), ((V)(0.05))), ((V)((6D + (ToNum(j_270) * 9.6)))), ((V)(((-12D) + (ToNum(i_262) * 12D)))), ((V)(0.4)), ((V)(6.6)), ((V)(8.4)), BD_225, Lit(ref _sh[7], _ln[7], ((V)(1.6)), ((V)(1D)), ((V)("pl")))));
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_223, "push", ref _mc273[8], Call(box_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(1D)), ((V)(94D)), ((V)(2.4)), ((V)(46D)), PLY_226, Call(W__41, V.Undef, Lit(ref _sh[8], _ln[8], ((V)(1D)), ((V)(0.035))))), Call(cyl_13, V.Undef, ((V)(26D)), ((V)(30.45)), ((V)((-10D))), ((V)(5D)), ((V)(0.1)), ((V)("#8a6a40")), Lit(ref _sh[9], _ln[9], ((V)(16D)), ((V)(1D)), ((V)(0.35)))));
InvokeC(o_223, "push", ref _mc273[9], Call(box_12, V.Undef, ((V)((-16D))), ((V)(30.4)), ((V)(3D)), ((V)(32D)), ((V)(3.8)), ((V)(30D)), ((V)("#ead6ae")), Call(PL_45, V.Undef, Lit(ref _sh[10], _ln[10], ((V)(1D)), ((V)((-0.14)))))), Call(cyl_13, V.Undef, ((V)((-16D))), ((V)(34.2)), ((V)(3D)), ((V)(6.4)), ((V)(0.25)), ((V)("#d9363b")), Lit(ref _sh[11], _ln[11], ((V)(16D)), ((V)(1D)))), Call(cyl_13, V.Undef, ((V)((-16D))), ((V)(34.5)), ((V)(3D)), ((V)(4D)), ((V)(0.2)), ((V)("#ffffff")), Lit(ref _sh[12], _ln[12], ((V)(12D)), ((V)(1D)))), Call(cyl_13, V.Undef, ((V)((-24D))), ((V)(34.25)), ((V)(10D)), ((V)(3D)), ((V)(0.1)), ((V)("#c9a060")), Lit(ref _sh[13], _ln[13], ((V)(10D)), ((V)(1D)), ((V)(0.5)))));
InvokeC(Call(can_55, V.Undef, ((V)(20D)), ((V)(30.4)), ((V)(8D)), ((V)("#4f9a4a"))), "forEach", ref _mc273[11], Fn((V _arrowThis281, int _argc274, V s_280, V _a277, V _a278, V _a279, V[] _rest275) => {
MC[] _mc282 = _mc;
return PushC(o_223, ref _mc282[10], s_280);
}, 1, "", true));
InvokeC(o_223, "push", ref _mc273[12], Call(ball_14, V.Undef, ((V)(33D)), ((V)(30.4)), ((V)(12D)), ((V)(3.2)), ((V)("#ffffff")), Lit(ref _sh[14], _ln[14], ((V)(0.8)), ((V)(4D)), ((V)(10D)), ((V)(0D)), ((V)("fab")))), Call(ball_14, V.Undef, ((V)(31D)), ((V)(30.4)), ((V)(15D)), ((V)(2.4)), ((V)("#f3f3f3")), Lit(ref _sh[15], _ln[15], ((V)(3D)), ((V)(8D)), ((V)(0D)), ((V)("fab")))));
return o_223;
return default;
}, 0, "build", true));
}, 1, "", true), ref _ic62[17]);
SetC(N_24, "lift17", Fn((V _arrowThis290, int _argc283, V S_289, V _a286, V _a287, V _a288, V[] _rest284) => {
double W_291 = 0;
double D2_292 = 0;
V OAK_293 = default;
V WH_294 = default;
V LG_295 = default;
double FL_296 = 0;
double TY_297 = 0;
double TZ_298 = 0;
double TD_299 = 0;
W_291 = 96D;
D2_292 = 50D;
OAK_293 = ((V)("#d9a066"));
WH_294 = ((V)("#f4efe6"));
LG_295 = ((V)("#b98048"));
FL_296 = 13D;
TY_297 = 40D;
TZ_298 = (-14D);
TD_299 = 30D;
return Lit(ref _sh[39], _ln[39], ((V)((W_291 + 6D))), ((V)((D2_292 + 14D))), ((V)((TY_297 + 3D))), ((V)(TZ_298)), ((V)(50D)), Fn((V _arrowThis306, int _argc300, V _a302, V _a303, V _a304, V _a305, V[] _rest301) => {
MC[] _mc324 = _mc;
V o_307 = default;
double BX_308 = 0;
double BZ_309 = 0;
V R_310 = default;
o_307 = Arr();
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc324[14], Fn((V _arrowThis322, int _argc311, V _a313, V _a314, V _a315, V _a316, V[] _rest312) => {
MC[] _mc323 = _mc;
V sx_319 = default;
V sz_321 = default;
{ V _t317 = ListOf(_a313);
{ V _t318 = GetIdx(_t317, 0D);
sx_319 = _t318; }
{ V _t320 = GetIdx(_t317, 1D);
sz_321 = _t320; }
}
return PushC(o_307, ref _mc323[13], Call(cyl_13, V.Undef, ((V)((ToNum(sx_319) * ((W_291 / 2D) - 7D)))), ((V)(0D)), ((V)((ToNum(sz_321) * ((D2_292 / 2D) - 7D)))), ((V)(2.6)), ((V)(6D)), LG_295, Call(W__41, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))))));
}, 1, "", true));
InvokeC(o_307, "push", ref _mc324[15], Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(W_291)), ((V)((FL_296 - 6D))), ((V)(D2_292)), WH_294, Call(PL_45, V.Undef, Lit(ref _sh[18], _ln[18], ((V)(2D)), ((V)(1.2))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(FL_296)), ((V)(0D)), ((V)((W_291 - 6D))), ((V)(0.4)), ((V)((D2_292 - 6D))), ((V)("#4a3a40")), Lit(ref _sh[19], _ln[19], ((V)(0.6)), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc324[17], Fn((V _arrowThis332, int _argc325, V sz_331, V _a328, V _a329, V _a330, V[] _rest326) => {
MC[] _mc333 = _mc;
return PushC(o_307, ref _mc333[16], Call(box_12, V.Undef, ((V)(0D)), ((V)(FL_296)), ((V)((ToNum(sz_331) * ((D2_292 / 2D) - 1.5)))), ((V)(W_291)), ((V)((26D - FL_296))), ((V)(3D)), WH_294, Call(PL_45, V.Undef, Lit(ref _sh[20], _ln[20], ((V)(1.2))))));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc324[19], Fn((V _arrowThis341, int _argc334, V sx_340, V _a337, V _a338, V _a339, V[] _rest335) => {
MC[] _mc342 = _mc;
return PushC(o_307, ref _mc342[18], Call(box_12, V.Undef, ((V)((ToNum(sx_340) * ((W_291 / 2D) - 1.5)))), ((V)(FL_296)), ((V)(0D)), ((V)(3D)), ((V)((26D - FL_296))), ((V)((D2_292 - 6D))), WH_294, Call(PL_45, V.Undef, Lit(ref _sh[21], _ln[21], ((V)(0.8))))));
}, 1, "", true));
PushC(o_307, ref _mc324[20], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(9D)), ((V)(((D2_292 / 2D) + 0.05))), ((V)((W_291 - 12D))), ((V)(0.6)), ((V)(0.4)), Call(shade_21, V.Undef, WH_294, ((V)(0.85))), Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(1D)))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc324[22], Fn((V _arrowThis350, int _argc343, V sz_349, V _a346, V _a347, V _a348, V[] _rest344) => {
MC[] _mc351 = _mc;
return PushC(o_307, ref _mc351[21], Call(box_12, V.Undef, ((V)(0D)), ((V)(26D)), ((V)((ToNum(sz_349) * ((D2_292 / 2D) - 1.6)))), ((V)((W_291 + 1D))), ((V)(2.2)), ((V)(3.4)), OAK_293, Call(W__41, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(1D))))));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc324[24], Fn((V _arrowThis359, int _argc352, V sx_358, V _a355, V _a356, V _a357, V[] _rest353) => {
MC[] _mc360 = _mc;
return PushC(o_307, ref _mc360[23], Call(box_12, V.Undef, ((V)((ToNum(sx_358) * ((W_291 / 2D) - 1.6)))), ((V)(26D)), ((V)(0D)), ((V)(3.4)), ((V)(2.2)), ((V)((D2_292 - 5D))), OAK_293, Call(W__41, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(0.8))))));
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(9D)), Fn((V _arrowThis368, int _argc361, V i_367, V _a364, V _a365, V _a366, V[] _rest362) => {
MC[] _mc369 = _mc;
return PushC(o_307, ref _mc369[25], Call(box_12, V.Undef, ((V)(((-38D) + (ToNum(i_367) * 3.1)))), ((V)((FL_296 + 0.4))), ((V)(6D)), ((V)(2.4)), ((V)(12.6)), ((V)(11D)), GetIdx(CASE_52, (ToNum(i_367) % 9D)), Call(PL_45, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(0.4)), ((V)((((ToNum(i_367) % 3D) - 1D) * 0.05)))))));
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(7D)), Fn((V _arrowThis377, int _argc370, V i_376, V _a373, V _a374, V _a375, V[] _rest371) => {
MC[] _mc378 = _mc;
return PushC(o_307, ref _mc378[26], Call(box_12, V.Undef, ((V)((8D + (ToNum(i_376) * 3.1)))), ((V)((FL_296 + 0.4))), ((V)(6D)), ((V)(2.4)), ((V)(12.6)), ((V)(11D)), GetIdx(CASE_52, (ToNum(Add(i_376, ((V)(4D)))) % 9D)), Call(PL_45, V.Undef, Lit(ref _sh[26], _ln[26], ((V)(0.4)), ((V)(((ToNum(i_376) % 2D) * 0.06)))))));
}, 1, "", true));
InvokeC(o_307, "push", ref _mc324[27], Call(box_12, V.Undef, ((V)((-2D))), ((V)((FL_296 + 0.4))), ((V)(9D)), ((V)(10D)), ((V)(1.6)), ((V)(13D)), ((V)("#2a2d34")), Call(PL_45, V.Undef, Lit(ref _sh[27], _ln[27], ((V)(0.4)), ((V)(0.2))))), Call(box_12, V.Undef, ((V)((-1.5))), ((V)((FL_296 + 2D))), ((V)(9D)), ((V)(9.4)), ((V)(1.4)), ((V)(12.4)), ((V)("#e86fa8")), Call(PL_45, V.Undef, Lit(ref _sh[28], _ln[28], ((V)(0.4)), ((V)(0.32))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc324[28], Fn((V _arrowThis386, int _argc379, V sg_385, V _a382, V _a383, V _a384, V[] _rest380) => {
double x_387 = 0;
x_387 = (ToNum(sg_385) * 41.5);
Invoke(o_307, "push", Call(rod_32, V.Undef, Arr(((V)(x_387)), ((V)((FL_296 + 1.8))), ((V)((-4D)))), Arr(((V)(x_387)), ((V)((TY_297 - 1.8))), ((V)((TZ_298 - 10D)))), ((V)(0.8)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[29], _ln[29], ((V)(6D))))), Call(rod_32, V.Undef, Arr(((V)(x_387)), ((V)((FL_296 + 1.8))), ((V)((-18D)))), Arr(((V)(x_387)), ((V)((TY_297 - 1.8))), ((V)((TZ_298 + 8D)))), ((V)(0.8)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(6D))))), Call(ball_14, V.Undef, ((V)(x_387)), ((V)((((FL_296 + TY_297) / 2D) - 0.9))), ((V)((-11D))), ((V)(1.3)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[31], _ln[31], ((V)(2D)), ((V)(8D))))), Call(box_12, V.Undef, ((V)(x_387)), ((V)(FL_296)), ((V)((-11D))), ((V)(3D)), ((V)(1D)), ((V)(16D)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[32], _ln[32], ((V)(0.4))))), Call(box_12, V.Undef, ((V)(x_387)), ((V)((TY_297 - 1D))), ((V)(TZ_298)), ((V)(3D)), ((V)(1D)), ((V)(24D)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[33], _ln[33], ((V)(0.4))))));
return default;
}, 1, "", true));
PushC(o_307, ref _mc324[29], Call(box_12, V.Undef, ((V)(0D)), ((V)(TY_297)), ((V)((TZ_298 - 2D))), ((V)((W_291 - 2D))), ((V)(3D)), ((V)(TD_299)), OAK_293, Call(W__41, V.Undef, Lit(ref _sh[34], _ln[34], ((V)(2D))))));
BX_308 = (-12D);
BZ_309 = (TZ_298 + 4D);
InvokeC(o_307, "push", ref _mc324[30], Call(cyl_13, V.Undef, ((V)(BX_308)), ((V)((TY_297 + 3D))), ((V)(BZ_309)), ((V)(8.4)), ((V)(4.6)), ((V)("#e86f5a")), Call(PL_45, V.Undef, Lit(ref _sh[35], _ln[35], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(4.6)), ((V)(0D)), ((V)(1D))))))), Call(cyl_13, V.Undef, ((V)(BX_308)), ((V)((TY_297 + 7.2))), ((V)(BZ_309)), ((V)(7.6)), ((V)(0.4)), ((V)("#a8402c")), Lit(ref _sh[36], _ln[36], ((V)(16D)), ((V)(1D)))));
R_310 = Call(R0_51, V.Undef, ((V)("chips")));
Call(rep_48, V.Undef, ((V)(9D)), Fn((V _arrowThis395, int _argc388, V i_394, V _a391, V _a392, V _a393, V[] _rest389) => {
MC[] _mc396 = _mc;
return PushC(o_307, ref _mc396[31], Call(ball_14, V.Undef, ((V)((BX_308 + ((ToNum(Call(R_310, V.Undef)) - 0.5) * 10D)))), ((V)(((TY_297 + 7.2) + (ToNum(Call(R_310, V.Undef)) * 2D)))), ((V)((BZ_309 + ((ToNum(Call(R_310, V.Undef)) - 0.5) * 8D)))), ((V)(2.4)), ((V)((NumTruthy((ToNum(i_394) % 2D)) ? "#f2c94c" : "#e8b23a"))), Lit(ref _sh[37], _ln[37], ((V)(0.32)), ((V)(3D)), ((V)(8D)), ((V)(0D)))));
}, 1, "", true));
InvokeC(Call(can_55, V.Undef, ((V)(14D)), ((V)((TY_297 + 3D))), ((V)((TZ_298 + 2D))), ((V)("#d9363b"))), "forEach", ref _mc324[33], Fn((V _arrowThis404, int _argc397, V s_403, V _a400, V _a401, V _a402, V[] _rest398) => {
MC[] _mc405 = _mc;
return PushC(o_307, ref _mc405[32], s_403);
}, 1, "", true));
PushC(o_307, ref _mc324[34], Call(box_12, V.Undef, ((V)(30D)), ((V)((TY_297 + 3D))), ((V)((TZ_298 - 2D))), ((V)(5D)), ((V)(1.8)), ((V)(14D)), ((V)("#3a3b40")), Call(PL_45, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(1.4)), ((V)(0.3))))));
return o_307;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic62[18]);
SetC(N_24, "glass17", Fn((V _arrowThis413, int _argc406, V S_412, V _a409, V _a410, V _a411, V[] _rest407) => {
double W_414 = 0;
double D2_415 = 0;
double H_416 = 0;
V ST_417 = default;
V GL_418 = default;
W_414 = 100D;
D2_415 = 52D;
H_416 = 28D;
ST_417 = ((V)("#26272b"));
GL_418 = ((V)("#5a6470"));
return Lit(ref _sh[54], _ln[54], ((V)((W_414 + 6D))), ((V)((D2_415 + 6D))), ((V)((H_416 + 1.6))), ((V)(60D)), Fn((V _arrowThis425, int _argc419, V _a421, V _a422, V _a423, V _a424, V[] _rest420) => {
MC[] _mc441 = _mc;
V o_426 = default;
V R_427 = default;
o_426 = Arr();
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc441[36], Fn((V _arrowThis439, int _argc428, V _a430, V _a431, V _a432, V _a433, V[] _rest429) => {
MC[] _mc440 = _mc;
V sx_436 = default;
V sz_438 = default;
{ V _t434 = ListOf(_a430);
{ V _t435 = GetIdx(_t434, 0D);
sx_436 = _t435; }
{ V _t437 = GetIdx(_t434, 1D);
sz_438 = _t437; }
}
return PushC(o_426, ref _mc440[35], Call(box_12, V.Undef, ((V)((ToNum(sx_436) * ((W_414 / 2D) - 2D)))), ((V)(0D)), ((V)((ToNum(sz_438) * ((D2_415 / 2D) - 2D)))), ((V)(3D)), ((V)(H_416)), ((V)(3D)), ST_417, Call(M__42, V.Undef, Lit(ref _sh[40], _ln[40], ((V)(0.6))))));
}, 1, "", true));
InvokeC(Arr(((V)((H_416 - 2.4))), ((V)(5D))), "forEach", ref _mc441[41], Fn((V _arrowThis449, int _argc442, V y_448, V _a445, V _a446, V _a447, V[] _rest443) => {
MC[] _mc459 = _mc;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc459[38], Fn((V _arrowThis457, int _argc450, V sz_456, V _a453, V _a454, V _a455, V[] _rest451) => {
MC[] _mc458 = _mc;
return PushC(o_426, ref _mc458[37], Call(slabX_16, V.Undef, ((V)(0D)), y_448, ((V)((ToNum(sz_456) * ((D2_415 / 2D) - 2D)))), ((V)((W_414 - 4D))), ((V)(2.4)), ((V)(2.4)), ST_417, Call(M__42, V.Undef, Lit(ref _sh[41], _ln[41], ((V)(0.4))))));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc459[40], Fn((V _arrowThis467, int _argc460, V sx_466, V _a463, V _a464, V _a465, V[] _rest461) => {
MC[] _mc468 = _mc;
return PushC(o_426, ref _mc468[39], Call(box_12, V.Undef, ((V)((ToNum(sx_466) * ((W_414 / 2D) - 2D)))), y_448, ((V)(0D)), ((V)(2.4)), ((V)(2.4)), ((V)((D2_415 - 4D))), ST_417, Call(M__42, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(0.4))))));
}, 1, "", true));
return default;
}, 1, "", true));
PushC(o_426, ref _mc441[42], Call(box_12, V.Undef, ((V)(0D)), ((V)(7.4)), ((V)(0D)), ((V)((W_414 - 6D))), ((V)(1.2)), ((V)((D2_415 - 6D))), GL_418, Lit(ref _sh[43], _ln[43], ((V)(1D)), ((V)(0.5)), ((V)(1D)))));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc441[44], Fn((V _arrowThis476, int _argc469, V i_475, V _a472, V _a473, V _a474, V[] _rest470) => {
MC[] _mc477 = _mc;
return PushC(o_426, ref _mc477[43], Call(box_12, V.Undef, ((V)(((-24D) + (ToNum(i_475) * 2D)))), ((V)((8.6 + (ToNum(i_475) * 1.6)))), ((V)(2D)), ((V)(18D)), ((V)(1.6)), ((V)(13D)), GetK(Arr(((V)("#3f7fc8")), ((V)("#2a2d34")), ((V)("#d9363b"))), i_475), Call(PL_45, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(0.5)), ((V)(((ToNum(i_475) * 0.12) - 0.1)))))));
}, 1, "", true));
InvokeC(o_426, "push", ref _mc441[45], Call(box_12, V.Undef, ((V)(22D)), ((V)(8.6)), ((V)(4D)), ((V)(16D)), ((V)(3D)), ((V)(9D)), ((V)("#2a2c33")), Call(PL_45, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(3D)), ((V)((-0.3)))))), Call(ball_14, V.Undef, ((V)(18D)), ((V)(11.4)), ((V)(2D)), ((V)(1D)), ((V)("#4fd06a")), Lit(ref _sh[46], _ln[46], ((V)(2D)), ((V)(6D)), ((V)(1D)))), Call(ball_14, V.Undef, ((V)(26D)), ((V)(11.4)), ((V)(6D)), ((V)(1D)), ((V)("#ff5a4a")), Lit(ref _sh[47], _ln[47], ((V)(2D)), ((V)(6D)), ((V)(1D)))));
PushC(o_426, ref _mc441[46], Call(box_12, V.Undef, ((V)(0D)), ((V)(H_416)), ((V)(0D)), ((V)(W_414)), ((V)(1.6)), ((V)(D2_415)), GL_418, Lit(ref _sh[48], _ln[48], ((V)(2D)), ((V)(0.55)), ((V)(1D)))));
PushC(o_426, ref _mc441[47], Call(cyl_13, V.Undef, ((V)((-20D))), ((V)((H_416 + 1.6))), ((V)((-6D))), ((V)(9D)), ((V)(5D)), ((V)("#cfe8f2")), Lit(ref _sh[49], _ln[49], ((V)(18D)), ((V)(0.55)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D)))))));
R_427 = Call(R0_51, V.Undef, ((V)("candy")));
Call(rep_48, V.Undef, ((V)(10D)), Fn((V _arrowThis485, int _argc478, V i_484, V _a481, V _a482, V _a483, V[] _rest479) => {
MC[] _mc486 = _mc;
return PushC(o_426, ref _mc486[48], Call(ball_14, V.Undef, ((V)(((-20D) + ((ToNum(Call(R_427, V.Undef)) - 0.5) * 11D)))), ((V)(((H_416 + 3D) + (ToNum(Call(R_427, V.Undef)) * 2D)))), ((V)(((-6D) + ((ToNum(Call(R_427, V.Undef)) - 0.5) * 9D)))), ((V)(1.6)), GetIdx(CASE_52, (ToNum(i_484) % 6D)), Lit(ref _sh[50], _ln[50], ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
PushC(o_426, ref _mc441[49], Call(cyl_13, V.Undef, ((V)(24D)), ((V)((H_416 + 1.6))), ((V)((-8D))), ((V)(4.6)), ((V)(6D)), ((V)("#e9e2d4")), Lit(ref _sh[51], _ln[51], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D)))))));
Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis494, int _argc487, V i_493, V _a490, V _a491, V _a492, V[] _rest488) => {
MC[] _mc495 = _mc;
return PushC(o_426, ref _mc495[50], Call(ball_14, V.Undef, ((V)((24D + (FdLibm.Cos((ToNum(i_493) * 1.26)) * 2.4)))), ((V)(((H_416 + 7D) + ((ToNum(i_493) % 2D) * 2D)))), ((V)(((-8D) + (FdLibm.Sin((ToNum(i_493) * 1.26)) * 2.4)))), ((V)(2.4)), ((V)((NumTruthy((ToNum(i_493) % 2D)) ? "#6fae5a" : "#86c46a"))), Lit(ref _sh[52], _ln[52], ((V)(1.3)), ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(8D)), ((V)(12D))), Arr(((V)((-6D))), ((V)(14D)))), "forEach", ref _mc441[52], Fn((V _arrowThis507, int _argc496, V _a498, V _a499, V _a500, V _a501, V[] _rest497) => {
MC[] _mc508 = _mc;
V x_504 = default;
V z_506 = default;
{ V _t502 = ListOf(_a498);
{ V _t503 = GetIdx(_t502, 0D);
x_504 = _t503; }
{ V _t505 = GetIdx(_t502, 1D);
z_506 = _t505; }
}
return PushC(o_426, ref _mc508[51], Call(cyl_13, V.Undef, x_504, ((V)((H_416 + 1.6))), z_506, ((V)(4D)), ((V)(0.5)), ((V)("#c9a87a")), Lit(ref _sh[53], _ln[53], ((V)(14D)))));
}, 1, "", true));
return o_426;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic62[19]);
SetC(N_24, "fridgeT17", Fn((V _arrowThis516, int _argc509, V S_515, V _a512, V _a513, V _a514, V[] _rest510) => {
double W_517 = 0;
double D2_518 = 0;
V BODY_519 = default;
V TOPC_520 = default;
V CANS_521 = default;
W_517 = 120D;
D2_518 = 56D;
BODY_519 = ((V)("#2b2d33"));
TOPC_520 = ((V)("#14161c"));
CANS_521 = Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#f2c94c")), ((V)("#4f9a4a")), ((V)("#ff9d4a")), ((V)("#e86fa8")));
return Lit(ref _sh[71], _ln[71], ((V)((W_517 + 6D))), ((V)((D2_518 + 14D))), ((V)(36.4)), ((V)(70D)), Fn((V _arrowThis528, int _argc522, V _a524, V _a525, V _a526, V _a527, V[] _rest523) => {
return Lit(ref _sh[55], _ln[55], ((V)(18D)), ((V)(70D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis535, int _argc529, V _a531, V _a532, V _a533, V _a534, V[] _rest530) => {
MC[] _mc537 = _mc;
V o_536 = default;
o_536 = Arr();
InvokeC(o_536, "push", ref _mc537[53], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_517 - 10D))), ((V)(4D)), ((V)((D2_518 - 10D))), ((V)("#141519")), Call(PL_45, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(1D))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(((D2_518 / 2D) - 4.6))), ((V)((W_517 - 14D))), ((V)(1.2)), ((V)(0.5)), ((V)("#5fc8ff")), Call(em_47, V.Undef)));
InvokeC(o_536, "push", ref _mc537[54], Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(W_517)), ((V)(30D)), ((V)(D2_518)), BODY_519, Call(PL_45, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)((W_517 + 2D))), ((V)(2.4)), ((V)((D2_518 + 2D))), TOPC_520, Call(G__46, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(3D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc537[61], Fn((V _arrowThis545, int _argc538, V sg_544, V _a541, V _a542, V _a543, V[] _rest539) => {
MC[] _mc548 = _mc;
double x_546 = 0;
double zf_547 = 0;
x_546 = (ToNum(sg_544) * 29D);
zf_547 = (D2_518 / 2D);
InvokeC(o_536, "push", ref _mc548[55], Call(box_12, V.Undef, ((V)(x_546)), ((V)(6.4)), ((V)((zf_547 + 2.4))), ((V)(52D)), ((V)(24D)), ((V)(5D)), ((V)("#3a3d44")), Call(PL_45, V.Undef, Lit(ref _sh[59], _ln[59], ((V)(2D))))), Call(box_12, V.Undef, ((V)(x_546)), ((V)(8.4)), ((V)((zf_547 + 4.95))), ((V)(47D)), ((V)(20D)), ((V)(0.4)), ((V)("#cfeeff")), Call(em_47, V.Undef, Lit(ref _sh[60], _ln[60], ((V)(0.95))))));
InvokeC(Arr(Arr(((V)(10.4)), ((V)(0D))), Arr(((V)(19.6)), ((V)(1D)))), "forEach", ref _mc548[57], Fn((V _arrowThis560, int _argc549, V _a551, V _a552, V _a553, V _a554, V[] _rest550) => {
V y_557 = default;
V j_559 = default;
{ V _t555 = ListOf(_a551);
{ V _t556 = GetIdx(_t555, 0D);
y_557 = _t556; }
{ V _t558 = GetIdx(_t555, 1D);
j_559 = _t558; }
}
return Call(rep_48, V.Undef, ((V)(6D)), Fn((V _arrowThis568, int _argc561, V i_567, V _a564, V _a565, V _a566, V[] _rest562) => {
MC[] _mc569 = _mc;
return PushC(o_536, ref _mc569[56], Call(cyl_13, V.Undef, ((V)(((x_546 - 18.5) + (ToNum(i_567) * 7.4)))), y_557, ((V)((zf_547 + 7.6))), ((V)(2.8)), ((V)(8D)), GetIdx(CANS_521, (ToNum(Add(Add(i_567, ((V)((ToNum(j_559) * 2D)))), ((V)((GtN(sg_544, 0D) ? 3D : 0D))))) % 6D)), Call(M__42, V.Undef, Lit(ref _sh[61], _ln[61], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(0.7)), ((V)(0D)), ((V)(1D))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.85))))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(o_536, "push", ref _mc548[58], Call(box_12, V.Undef, ((V)(x_546)), ((V)(6.4)), ((V)((zf_547 + 10.6))), ((V)(52D)), ((V)(24D)), ((V)(0.8)), ((V)("#d8f0ff")), Lit(ref _sh[62], _ln[62], ((V)(1.6)), ((V)(0.28)), ((V)(1D)))), Call(slabX_16, V.Undef, ((V)(x_546)), ((V)(27.2)), ((V)((zf_547 + 11.8))), ((V)(34D)), ((V)(1.6)), ((V)(1.6)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(0.8))))));
InvokeC(Arr(((V)(6.4)), ((V)(29.4))), "forEach", ref _mc548[60], Fn((V _arrowThis577, int _argc570, V y_576, V _a573, V _a574, V _a575, V[] _rest571) => {
MC[] _mc578 = _mc;
return PushC(o_536, ref _mc578[59], Call(slabX_16, V.Undef, ((V)(x_546)), y_576, ((V)((zf_547 + 10.8))), ((V)(52D)), ((V)(1D)), ((V)(1.2)), ((V)("#4a4d55")), Call(PL_45, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(0.4))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_536, "push", ref _mc537[62], Call(cyl_13, V.Undef, ((V)(32D)), ((V)(36.4)), ((V)((-8D))), ((V)(9D)), ((V)(0.6)), ((V)("#1d1f26")), Lit(ref _sh[65], _ln[65], ((V)(20D)))), Call(arcW_17, V.Undef, ((V)(32D)), ((V)(36.6)), ((V)((-8D))), ((V)(8.4)), ((V)(8.4)), ((V)(0.8)), ((V)(0.4)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#5fc8ff")), Call(em_47, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(20D))))), Call(box_12, V.Undef, ((V)(32D)), ((V)(37.2)), ((V)((-8D))), ((V)(7.4)), ((V)(0.9)), ((V)(13.6)), ((V)("#23252c")), Call(PL_45, V.Undef, Lit(ref _sh[67], _ln[67], ((V)(1.6)), ((V)(0.25))))), Call(box_12, V.Undef, ((V)(32D)), ((V)(38.1)), ((V)((-8D))), ((V)(6D)), ((V)(0.2)), ((V)(11.6)), ((V)("#3fa8ff")), Call(em_47, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(1D)), ((V)(0.25)), ((V)(0.75))))));
PushC(o_536, ref _mc537[63], Call(cyl_13, V.Undef, ((V)((-30D))), ((V)(36.4)), ((V)((-6D))), ((V)(10D)), ((V)(4D)), ((V)("#f4efe6")), Lit(ref _sh[69], _ln[69], ((V)(18D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.65))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D)))))));
Call(rep_48, V.Undef, ((V)(8D)), Fn((V _arrowThis586, int _argc579, V i_585, V _a582, V _a583, V _a584, V[] _rest580) => {
MC[] _mc596 = _mc;
return InvokeC(Call(kern_36, V.Undef, ((V)(((-30D) + (FdLibm.Cos((ToNum(i_585) * 0.8)) * 5D)))), ((V)((39.4 + ((ToNum(i_585) % 3D) * 0.8)))), ((V)(((-6D) + (FdLibm.Sin((ToNum(i_585) * 0.8)) * 4D)))), ((V)(1.7)), i_585), "forEach", ref _mc596[65], Fn((V _arrowThis594, int _argc587, V s_593, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc595 = _mc;
return PushC(o_536, ref _mc595[64], s_593);
}, 1, "", true));
}, 1, "", true));
return o_536;
return default;
}, 0, "build", true), Fn((V _arrowThis604, int _argc597, V c_603, V _a600, V _a601, V _a602, V[] _rest598) => {
MC[] _mc606 = _mc;
IC[] _ic607 = _ic;
V q_605 = default;
q_605 = InvokeC(c_603, "p", ref _mc606[66], ((V)(32D)), ((V)(36.8)), ((V)((-8D))));
return Lit(ref _sh[70], _ln[70], ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_605, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_605, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((11D * ToNum(GetC(c_603, "k", ref _ic607[20]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((11D * ToNum(GetC(c_603, "k", ref _ic607[21]))) * ToNum(GetC(X_9, "SA", ref _ic607[22]))))))).S("\" fill=\"none\" stroke=\"#7fd8ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(GetC(c_603, "k", ref _ic607[23]))))))).S("\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0;0.9;0")), ((V)(2D)))).V(Call(an_39, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((8D * ToNum(GetC(c_603, "k", ref _ic607[24]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((13D * ToNum(GetC(c_603, "k", ref _ic607[25]))))))).End())), ((V)(2D)))).V(Call(an_39, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((8D * ToNum(GetC(c_603, "k", ref _ic607[26]))) * ToNum(GetC(X_9, "SA", ref _ic607[27]))))))).S(";").V(Call(f1_23, V.Undef, ((V)(((13D * ToNum(GetC(c_603, "k", ref _ic607[28]))) * ToNum(GetC(X_9, "SA", ref _ic607[29]))))))).End())), ((V)(2D)))).S("</ellipse>").V(Call(puffs_54, V.Undef, c_603, ((V)((-29D))), ((V)(30D)), ((V)(((D2_518 / 2D) + 12D))), ((V)(4D)), ((V)("#e8f8ff")), ((V)(3D)))).V(Call(puffs_54, V.Undef, c_603, ((V)(29D)), ((V)(30D)), ((V)(((D2_518 / 2D) + 12D))), ((V)(4D)), ((V)("#e8f8ff")), ((V)(3D)))).End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic62[30]);
SetC(N_24, "holoT17", Fn((V _arrowThis615, int _argc608, V S_614, V _a611, V _a612, V _a613, V[] _rest609) => {
V WH_616 = default;
double R_617 = 0;
WH_616 = ((V)("#f2f4f8"));
R_617 = 32D;
return Lit(ref _sh[83], _ln[83], ((V)(((2D * R_617) + 8D))), ((V)(((2D * R_617) + 8D))), ((V)(30D)), ((V)(44D)), Fn((V _arrowThis624, int _argc618, V _a620, V _a621, V _a622, V _a623, V[] _rest619) => {
MC[] _mc626 = _mc;
V o_625 = default;
o_625 = Arr();
InvokeC(o_625, "push", ref _mc626[67], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(18D)), ((V)(3D)), WH_616, Call(G__46, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.86))))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(18.4)), ((V)(18.4)), ((V)(0.9)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_47, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(24D))))));
InvokeC(o_625, "push", ref _mc626[68], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(6D)), ((V)(23D)), WH_616, Call(G__46, V.Undef, Lit(ref _sh[74], _ln[74], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(23D)), ((V)(0D)), ((V)(1.4))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(12D)), ((V)(1D)), ((V)("#7ff0ff")), Call(em_47, V.Undef, Lit(ref _sh[75], _ln[75], ((V)(20D))))));
InvokeC(o_625, "push", ref _mc626[69], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(25D)), ((V)(0D)), ((V)(R_617)), ((V)(3.4)), WH_616, Call(G__46, V.Undef, Lit(ref _sh[76], _ln[76], ((V)(30D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(1.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(1D))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(28.4)), ((V)(0D)), ((V)((R_617 - 1.6))), ((V)(1.2)), ((V)("#bfefff")), Lit(ref _sh[77], _ln[77], ((V)(30D)), ((V)(0.5)), ((V)(1D)))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(28.6)), ((V)(0D)), ((V)((R_617 - 0.4))), ((V)((R_617 - 0.4))), ((V)(0.8)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_47, V.Undef, Lit(ref _sh[78], _ln[78], ((V)(30D))))));
Call(rep_48, V.Undef, ((V)(8D)), Fn((V _arrowThis634, int _argc627, V i_633, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc637 = _mc;
double t_635 = 0;
V col_636 = default;
t_635 = (((ToNum(i_633) * PI_25) / 4D) + (PI_25 / 8D));
col_636 = GetIdx(Arr(((V)("#7ff0ff")), ((V)("#ff6fae")), ((V)("#ffd66b")), ((V)("#8fff9e"))), (ToNum(i_633) % 4D));
PushC(o_625, ref _mc637[70], Call(box_12, V.Undef, ((V)((FdLibm.Cos(t_635) * (R_617 - 7D)))), ((V)(29.7)), ((V)((FdLibm.Sin(t_635) * (R_617 - 7D)))), ((V)(5D)), ((V)(0.3)), ((V)(3D)), col_636, Call(em_47, V.Undef, Lit(ref _sh[79], _ln[79], ((V)(0.8)), ((V)((t_635 + (PI_25 / 2D))))))));
return default;
}, 1, "", true));
InvokeC(o_625, "push", ref _mc626[71], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(29.6)), ((V)(0D)), ((V)(5D)), ((V)(0.6)), ((V)("#1a1d2a")), Lit(ref _sh[80], _ln[80], ((V)(16D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30.2)), ((V)(0D)), ((V)(3.6)), ((V)(0.3)), ((V)("#7ff0ff")), Call(em_47, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(14D))))));
return o_625;
return default;
}, 0, "build", true), Fn((V _arrowThis645, int _argc638, V c_644, V _a641, V _a642, V _a643, V[] _rest639) => {
MC[] _mc654 = _mc;
IC[] _ic655 = _ic;
V b_646 = default;
V t_647 = default;
V k_648 = default;
V cx_649 = default;
V cy_650 = default;
JsStrBuf f_651 = null;
double rr_652 = 0;
V hole_653 = default;
b_646 = InvokeC(c_644, "p", ref _mc654[72], ((V)(0D)), ((V)(30.4)), ((V)(0D)));
t_647 = InvokeC(c_644, "p", ref _mc654[73], ((V)(0D)), ((V)(62D)), ((V)(0D)));
k_648 = GetC(c_644, "k", ref _ic655[31]);
cx_649 = Call(f1_23, V.Undef, GetI(t_647, 0));
cy_650 = Call(f1_23, V.Undef, Add(GetI(t_647, 1), ((V)((6D * ToNum(k_648))))));
f_651 = new JsStrBuf("<defs><linearGradient id=\"p17hb\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0\"/></linearGradient><pattern id=\"p17sc\" width=\"4\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"0.7\" fill=\"#ffffff\" opacity=\"0.35\"/></pattern></defs>");
f_651.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(b_646, 0)) - (3.6 * ToNum(k_648))))))).S(" ").V(Call(f1_23, V.Undef, GetI(b_646, 1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(t_647, 0)) - (16D * ToNum(k_648))))))).S(" ").V(Call(f1_23, V.Undef, GetI(t_647, 1))).S("H").V(Call(f1_23, V.Undef, Add(GetI(t_647, 0), ((V)((16D * ToNum(k_648))))))).S("L").V(Call(f1_23, V.Undef, Add(GetI(b_646, 0), ((V)((3.6 * ToNum(k_648))))))).S(" ").V(Call(f1_23, V.Undef, GetI(b_646, 1))).S("Z\" fill=\"url(#p17hb)\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.7;0.95;0.6")), ((V)(2.2)))).S("</path>");
rr_652 = (12D * ToNum(k_648));
hole_653 = Fn((V _arrowThis663, int _argc656, V i_662, V _a659, V _a660, V _a661, V[] _rest657) => {
double a_664 = 0;
a_664 = (((ToNum(i_662) * 2D) * PI_25) / 5D);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Cos(a_664) * rr_652) * 0.55))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Sin(a_664) * rr_652) * 0.55))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((rr_652 * 0.2))))).S("\" fill=\"#0d3a4a\" fill-opacity=\"0.55\"/>").End()));
return default;
}, 1, "", true);
f_651.S("<g transform=\"translate(").V(cx_649).S(" ").V(cy_650).S(")\" opacity=\"0.9\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.85;0.95;0.6;0.95;0.85")), ((V)(1.7)))).S("<g>").S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"6s\" repeatCount=\"indefinite\"/>").S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(rr_652)))).S("\" fill=\"#8ff6ff\" fill-opacity=\"0.45\" stroke=\"#dffcff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_648)))))).S("\"/>").V(InvokeC(Call(rep_48, V.Undef, ((V)(5D)), hole_653), "join", ref _mc654[74], ((V)("")))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((rr_652 * 0.16))))).S("\" fill=\"#dffcff\"/></g>").S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(rr_652)))).S("\" fill=\"url(#p17sc)\"/>").S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((rr_652 * 0.9))))).S(" ").V(Call(f1_23, V.Undef, ((V)((rr_652 * 0.7))))).S("q").V(Call(f1_23, V.Undef, ((V)((rr_652 * 0.6))))).S(" ").V(Call(f1_23, V.Undef, ((V)((rr_652 * 0.3))))).S(" ").V(Call(f1_23, V.Undef, ((V)((rr_652 * 1.1))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-rr_652) * 0.1))))).S("\" stroke=\"#8ff6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_648)))))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.7\"/></g>");
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis672, int _argc665, V i_671, V _a668, V _a669, V _a670, V[] _rest666) => {
MC[] _mc674 = _mc;
V a_673 = default;
a_673 = InvokeC(c_644, "p", ref _mc674[75], ((V)(((-20D) + (ToNum(i_671) * 20D)))), ((V)((44D + ((ToNum(i_671) % 2D) * 6D)))), ((V)(6D)));
f_651.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(a_673, 0)) - (4D * ToNum(k_648))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(a_673, 1)) - (2.4 * ToNum(k_648))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(k_648)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((4.8 * ToNum(k_648)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(k_648)))))).S("\" fill=\"#8ff6ff\" fill-opacity=\"0.18\" stroke=\"#8ff6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_648)))))).S("\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), ((V)((2D + (ToNum(i_671) * 0.4)))), ((V)(((-ToNum(i_671)) * 0.5))))).S("</rect>");
return default;
}, 1, "", true));
return Lit(ref _sh[82], _ln[82], ((V)(f_651.Str)), Arr(((V)((ToNum(GetI(t_647, 0)) - (26D * ToNum(k_648))))), ((V)((ToNum(GetI(t_647, 1)) - (10D * ToNum(k_648))))), Add(GetI(t_647, 0), ((V)((26D * ToNum(k_648))))), Add(GetI(t_647, 1), ((V)((30D * ToNum(k_648)))))));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic62[32]);
SetC(N_24, "tray17", Fn((V _arrowThis682, int _argc675, V S_681, V _a678, V _a679, V _a680, V[] _rest676) => {
V MU_683 = default;
V GT_684 = default;
MU_683 = ((V)("#e8a23a"));
GT_684 = ((V)("#d8b04a"));
return Lit(ref _sh[102], _ln[102], ((V)(50D)), ((V)(40D)), ((V)(33.6)), ((V)(26D)), Fn((V _arrowThis691, int _argc685, V _a687, V _a688, V _a689, V _a690, V[] _rest686) => {
MC[] _mc712 = _mc;
V o_692 = default;
o_692 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc712[79], Fn((V _arrowThis700, int _argc693, V sx_699, V _a696, V _a697, V _a698, V[] _rest694) => {
MC[] _mc702 = _mc;
double x_701 = 0;
x_701 = (ToNum(sx_699) * 17D);
InvokeC(o_692, "push", ref _mc702[76], Call(rod_32, V.Undef, Arr(((V)(x_701)), ((V)(0D)), ((V)((-13D)))), Arr(((V)(x_701)), ((V)(29.4)), ((V)(11D))), ((V)(0.9)), GT_684, Call(M__42, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(6D))))), Call(rod_32, V.Undef, Arr(((V)(x_701)), ((V)(0D)), ((V)(13D))), Arr(((V)(x_701)), ((V)(29.4)), ((V)((-11D)))), ((V)(0.9)), GT_684, Call(M__42, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(6D))))));
InvokeC(Arr(((V)((-13D))), ((V)(13D))), "forEach", ref _mc702[78], Fn((V _arrowThis710, int _argc703, V z_709, V _a706, V _a707, V _a708, V[] _rest704) => {
MC[] _mc711 = _mc;
return PushC(o_692, ref _mc711[77], Call(ball_14, V.Undef, ((V)(x_701)), ((V)((-0.4))), z_709, ((V)(1.4)), ((V)("#3a3530")), Lit(ref _sh[86], _ln[86], ((V)(3D)), ((V)(6D)), ((V)(0.6)), ((V)(0D)))));
}, 1, "", true));
return default;
}, 1, "", true));
PushC(o_692, ref _mc712[80], Call(rod_32, V.Undef, Arr(((V)((-17D))), ((V)(3.4)), ((V)((-12D)))), Arr(((V)(17D)), ((V)(3.4)), ((V)((-12D)))), ((V)(0.8)), GT_684, Call(M__42, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(6D))))));
PushC(o_692, ref _mc712[81], Call(box_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(44D)), ((V)(1.6)), ((V)(32D)), MU_683, Call(PL_45, V.Undef, Lit(ref _sh[88], _ln[88], ((V)(2D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc712[84], Fn((V _arrowThis720, int _argc713, V s_719, V _a716, V _a717, V _a718, V[] _rest714) => {
MC[] _mc721 = _mc;
PushC(o_692, ref _mc721[82], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(31.6)), ((V)((ToNum(s_719) * 15.4))), ((V)(44D)), ((V)(1.6)), ((V)(1.2)), Call(shade_21, V.Undef, MU_683, ((V)(0.82))), Call(PL_45, V.Undef, Lit(ref _sh[89], _ln[89], ((V)(0.5))))));
PushC(o_692, ref _mc721[83], Call(box_12, V.Undef, ((V)((ToNum(s_719) * 21.4))), ((V)(31.6)), ((V)(0D)), ((V)(1.2)), ((V)(1.6)), ((V)(30D)), Call(shade_21, V.Undef, MU_683, ((V)(0.82))), Call(PL_45, V.Undef, Lit(ref _sh[90], _ln[90], ((V)(0.5))))));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-9D)))), Arr(((V)(14D)), ((V)(8D))), Arr(((V)((-15D))), ((V)(9D))), Arr(((V)(15D)), ((V)((-9D))))), "forEach", ref _mc712[86], Fn((V _arrowThis733, int _argc722, V _a724, V _a725, V _a726, V _a727, V[] _rest723) => {
MC[] _mc734 = _mc;
V x_730 = default;
V z_732 = default;
{ V _t728 = ListOf(_a724);
{ V _t729 = GetIdx(_t728, 0D);
x_730 = _t729; }
{ V _t731 = GetIdx(_t728, 1D);
z_732 = _t731; }
}
InvokeC(o_692, "push", ref _mc734[85], Call(cyl_13, V.Undef, x_730, ((V)(31.62)), z_732, ((V)(3.4)), ((V)(0.1)), ((V)("#fff3dc")), Lit(ref _sh[91], _ln[91], ((V)(12D)), ((V)(1D)))), Call(cyl_13, V.Undef, x_730, ((V)(31.7)), z_732, ((V)(1.3)), ((V)(0.1)), ((V)("#e86f2a")), Lit(ref _sh[92], _ln[92], ((V)(10D)), ((V)(1D)))));
return default;
}, 1, "", true));
InvokeC(o_692, "push", ref _mc712[87], Call(box_12, V.Undef, ((V)(1D)), ((V)(31.6)), ((V)(0D)), ((V)(26D)), ((V)(2.2)), ((V)(19D)), ((V)("#c9ced3")), Call(M__42, V.Undef, Lit(ref _sh[93], _ln[93], ((V)(1.6))))), Call(slabX_16, V.Undef, ((V)(1D)), ((V)(31.9)), ((V)((-1D))), ((V)(24D)), ((V)(1.8)), ((V)(0.5)), ((V)("#aeb4ba")), Call(M__42, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(0D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)((-4D))), ((V)(31.9)), ((V)(4.6)), ((V)(0.5)), ((V)(1.8)), ((V)(8D)), ((V)("#aeb4ba")), Call(M__42, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(0D)), ((V)(1D))))));
InvokeC(o_692, "push", ref _mc712[88], Call(ball_14, V.Undef, ((V)(5D)), ((V)(33.2)), ((V)((-5D))), ((V)(4.4)), ((V)("#fffaf0")), Lit(ref _sh[96], _ln[96], ((V)(0.5)), ((V)(4D)), ((V)(12D)), ((V)(0D)), ((V)("fab")))), Call(ball_14, V.Undef, ((V)(4D)), ((V)(35D)), ((V)((-5.6))), ((V)(1D)), ((V)("#ffd34a")), Lit(ref _sh[97], _ln[97], ((V)(2D)), ((V)(6D)), ((V)(0.5)))));
Call(rep_48, V.Undef, ((V)(7D)), Fn((V _arrowThis742, int _argc735, V i_741, V _a738, V _a739, V _a740, V[] _rest736) => {
MC[] _mc743 = _mc;
return PushC(o_692, ref _mc743[89], Call(ball_14, V.Undef, ((V)(((-9D) + ((ToNum(i_741) % 4D) * 2.2)))), ((V)((33.4 + (GtN(i_741, 3D) ? 0.4 : 0D)))), ((V)((3D + (System.Math.Floor((ToNum(i_741) / 4D)) * 2.6)))), ((V)(1.05)), ((V)("#6fbf4a")), Lit(ref _sh[98], _ln[98], ((V)(3D)), ((V)(6D)))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(7D)), ((V)(4D))), Arr(((V)(10.4)), ((V)(5D))), Arr(((V)(8.5)), ((V)(7.4)))), "forEach", ref _mc712[91], Fn((V _arrowThis755, int _argc744, V _a746, V _a747, V _a748, V _a749, V[] _rest745) => {
MC[] _mc756 = _mc;
V x_752 = default;
V z_754 = default;
{ V _t750 = ListOf(_a746);
{ V _t751 = GetIdx(_t750, 0D);
x_752 = _t751; }
{ V _t753 = GetIdx(_t750, 1D);
z_754 = _t753; }
}
return PushC(o_692, ref _mc756[90], Call(ball_14, V.Undef, x_752, ((V)(33.4)), z_754, ((V)(2D)), ((V)("#c8823a")), Lit(ref _sh[99], _ln[99], ((V)(0.6)), ((V)(3D)), ((V)(8D)), ((V)(0D)))));
}, 1, "", true));
InvokeC(o_692, "push", ref _mc712[92], Call(rod_32, V.Undef, Arr(((V)((-11D))), ((V)(32.6)), ((V)((-4D)))), Arr(((V)((-11D))), ((V)(32.6)), ((V)(9D))), ((V)(0.45)), ((V)("#e9ecef")), Call(M__42, V.Undef, Lit(ref _sh[100], _ln[100], ((V)(5D))))), Call(box_12, V.Undef, ((V)((-11D))), ((V)(32.4)), ((V)((-6D))), ((V)(2.2)), ((V)(0.4)), ((V)(3.4)), ((V)("#e9ecef")), Call(M__42, V.Undef, Lit(ref _sh[101], _ln[101], ((V)(0.4))))));
return o_692;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic62[33]);
SetC(N_24, "ctable17", Fn((V _arrowThis764, int _argc757, V S_763, V _a760, V _a761, V _a762, V[] _rest758) => {
V BR_765 = default;
V WAL_766 = default;
BR_765 = ((V)("#d4a548"));
WAL_766 = ((V)("#7a4a2a"));
return Lit(ref _sh[115], _ln[115], ((V)(40D)), ((V)(40D)), ((V)(38.6)), ((V)(22D)), Fn((V _arrowThis773, int _argc767, V _a769, V _a770, V _a771, V _a772, V[] _rest768) => {
MC[] _mc775 = _mc;
V o_774 = default;
o_774 = Arr();
InvokeC(o_774, "push", ref _mc775[93], Call(box_12, V.Undef, ((V)((-2D))), ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(2D)), ((V)(26D)), BR_765, Call(M__42, V.Undef, Lit(ref _sh[103], _ln[103], ((V)(8D))))), Call(box_12, V.Undef, ((V)((-15D))), ((V)(2D)), ((V)(0D)), ((V)(3D)), ((V)(34D)), ((V)(16D)), BR_765, Call(M__42, V.Undef, Lit(ref _sh[104], _ln[104], ((V)(1.2))))), Call(box_12, V.Undef, ((V)((-9D))), ((V)(34D)), ((V)(0D)), ((V)(13D)), ((V)(2D)), ((V)(16D)), BR_765, Call(M__42, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(1.2))))));
InvokeC(o_774, "push", ref _mc775[94], Call(cyl_13, V.Undef, ((V)(1D)), ((V)(36D)), ((V)(0D)), ((V)(17D)), ((V)(2.6)), WAL_766, Call(W__41, V.Undef, Lit(ref _sh[106], _ln[106], ((V)(26D))))), Call(arcW_17, V.Undef, ((V)(1D)), ((V)(36D)), ((V)(0D)), ((V)(17.4)), ((V)(17.4)), ((V)(0.7)), ((V)(2.6)), ((V)(0D)), ((V)((2D * PI_25))), BR_765, Call(M__42, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(26D))))));
InvokeC(o_774, "push", ref _mc775[95], Call(cyl_13, V.Undef, ((V)(6D)), ((V)(38.6)), ((V)(4D)), ((V)(5.2)), ((V)(0.7)), ((V)("#b98a58")), Lit(ref _sh[108], _ln[108], ((V)(16D)), ((V)("fab")))), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(39.3)), ((V)(4D)), ((V)(3.6)), ((V)(12D)), ((V)("#e8f6ff")), Lit(ref _sh[109], _ln[109], ((V)(14D)), ((V)(0.5)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(39.7)), ((V)(4D)), ((V)(3.1)), ((V)(9D)), ((V)("#6a2a12")), Lit(ref _sh[110], _ln[110], ((V)(14D)), ((V)(0.85)))));
InvokeC(o_774, "push", ref _mc775[96], Call(box_12, V.Undef, ((V)(5D)), ((V)(46.6)), ((V)(3D)), ((V)(2.2)), ((V)(2.2)), ((V)(2.2)), ((V)("#ffffff")), Lit(ref _sh[111], _ln[111], ((V)(0.4)), ((V)(0.8)), ((V)(0.4)))), Call(box_12, V.Undef, ((V)(7D)), ((V)(47.4)), ((V)(5D)), ((V)(2D)), ((V)(2D)), ((V)(2D)), ((V)("#ffffff")), Lit(ref _sh[112], _ln[112], ((V)(0.4)), ((V)(0.8)), ((V)(1D)))), Call(rod_32, V.Undef, Arr(((V)(6.6)), ((V)(49D)), ((V)(4D))), Arr(((V)(8.4)), ((V)(56D)), ((V)(2.6))), ((V)(0.5)), ((V)("#ff5a7a")), Call(PL_45, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(4D))))));
PushC(o_774, ref _mc775[97], Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(38.6)), ((V)((-5D))), ((V)(6D)), ((V)(4D)), ((V)("#ffffff")), Lit(ref _sh[114], _ln[114], ((V)(16D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D)))))));
Call(rep_48, V.Undef, ((V)(6D)), Fn((V _arrowThis783, int _argc776, V i_782, V _a779, V _a780, V _a781, V[] _rest777) => {
MC[] _mc793 = _mc;
return InvokeC(Call(kern_36, V.Undef, ((V)(((-6D) + (FdLibm.Cos(ToNum(i_782)) * 3D)))), ((V)((41.6 + (ToNum(i_782) % 2D)))), ((V)(((-5D) + (FdLibm.Sin(ToNum(i_782)) * 2.6)))), ((V)(1.5)), i_782), "forEach", ref _mc793[99], Fn((V _arrowThis791, int _argc784, V s_790, V _a787, V _a788, V _a789, V[] _rest785) => {
MC[] _mc792 = _mc;
return PushC(o_774, ref _mc792[98], s_790);
}, 1, "", true));
}, 1, "", true));
return o_774;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic62[34]);
SetC(N_24, "marbleT17", Fn((V _arrowThis801, int _argc794, V S_800, V _a797, V _a798, V _a799, V[] _rest795) => {
V MB_802 = default;
MB_802 = ((V)("#f3efe8"));
return Lit(ref _sh[129], _ln[129], ((V)(44D)), ((V)(44D)), ((V)(34D)), ((V)(26D)), Fn((V _arrowThis809, int _argc803, V _a805, V _a806, V _a807, V _a808, V[] _rest804) => {
MC[] _mc811 = _mc;
V o_810 = default;
o_810 = Arr();
InvokeC(o_810, "push", ref _mc811[100], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(2.6)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.6)), ((V)(0D)), ((V)(0.82))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(5D)), ((V)(26D)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(26D)), ((V)(0D)), ((V)(1.5))))))));
Call(rep_48, V.Undef, ((V)(8D)), Fn((V _arrowThis819, int _argc812, V i_818, V _a815, V _a816, V _a817, V[] _rest813) => {
MC[] _mc821 = _mc;
double t_820 = 0;
t_820 = ((ToNum(i_818) * PI_25) / 4D);
PushC(o_810, ref _mc821[101], Call(rod_32, V.Undef, Arr(((V)((FdLibm.Cos(t_820) * 4.7))), ((V)(6.6)), ((V)((FdLibm.Sin(t_820) * 4.7)))), Arr(((V)((FdLibm.Cos(t_820) * 4.7))), ((V)(24.6)), ((V)((FdLibm.Sin(t_820) * 4.7)))), ((V)(0.45)), Call(shade_21, V.Undef, GOLD_26, ((V)(0.78))), Call(M__42, V.Undef, Lit(ref _sh[118], _ln[118], ((V)(4D)), ((V)(1D))))));
return default;
}, 1, "", true));
InvokeC(o_810, "push", ref _mc811[102], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(28.6)), ((V)(0D)), ((V)(10D)), ((V)(2.4)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[119], _ln[119], ((V)(18D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(19D)), ((V)(3D)), MB_802, Lit(ref _sh[120], _ln[120], ((V)(28D)), ((V)("cer")))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(19.4)), ((V)(19.4)), ((V)(0.8)), ((V)(3D)), ((V)(0D)), ((V)((2D * PI_25))), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[121], _ln[121], ((V)(28D))))));
InvokeC(o_810, "push", ref _mc811[103], Call(cyl_13, V.Undef, ((V)(4D)), ((V)(34D)), ((V)(2D)), ((V)(6D)), ((V)(0.8)), ((V)("#7fd8ff")), Call(em_47, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(18D))))), Call(cyl_13, V.Undef, ((V)(4D)), ((V)(34.8)), ((V)(2D)), ((V)(3.8)), ((V)(12D)), ((V)("#e8f6ff")), Lit(ref _sh[123], _ln[123], ((V)(14D)), ((V)(0.55)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_13, V.Undef, ((V)(4D)), ((V)(35.2)), ((V)(2D)), ((V)(3.2)), ((V)(8.6)), ((V)("#7a3216")), Lit(ref _sh[124], _ln[124], ((V)(14D)), ((V)(0.85)))));
InvokeC(o_810, "push", ref _mc811[104], Call(box_12, V.Undef, ((V)(3D)), ((V)(42.4)), ((V)(1.4)), ((V)(2.4)), ((V)(2.4)), ((V)(2.4)), ((V)("#f4fbff")), Lit(ref _sh[125], _ln[125], ((V)(0.5)), ((V)(0.85)), ((V)(0.5)))), Call(box_12, V.Undef, ((V)(5.4)), ((V)(43D)), ((V)(3D)), ((V)(2D)), ((V)(2D)), ((V)(2D)), ((V)("#f4fbff")), Lit(ref _sh[126], _ln[126], ((V)(0.5)), ((V)(0.85)), ((V)(1.1)))), Call(disc_18, V.Undef, ((V)(4.6)), ((V)(46.4)), ((V)(5.6)), ((V)(2.6)), ((V)(0.6)), ((V)("#f2d23a")), Lit(ref _sh[127], _ln[127], ((V)(12D)))));
return o_810;
return default;
}, 0, "build", true), Fn((V _arrowThis829, int _argc822, V c_828, V _a825, V _a826, V _a827, V[] _rest823) => {
MC[] _mc833 = _mc;
IC[] _ic851 = _ic;
V q_830 = default;
V V_831 = default;
V veins_832 = default;
q_830 = InvokeC(c_828, "p", ref _mc833[105], ((V)(4D)), ((V)(34.6)), ((V)(2D)));
V_831 = ((V)("<path d=\"M-3 0Q0 -1 3 0\" stroke=\"#b8b2a8\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/>"));
veins_832 = InvokeC(InvokeC(Arr(Arr(((V)((-10D))), ((V)((-6D))), ((V)(0.3))), Arr(((V)((-4D))), ((V)(8D)), ((V)((-0.4)))), Arr(((V)(9D)), ((V)((-9D))), ((V)(0.8)))), "map", ref _mc833[107], Fn((V _arrowThis847, int _argc834, V _a836, V _a837, V _a838, V _a839, V[] _rest835) => {
MC[] _mc849 = _mc;
IC[] _ic850 = _ic;
V o_848 = default;
V x_842 = default;
V z_844 = default;
V a_846 = default;
{ V _t840 = ListOf(_a836);
{ V _t841 = GetIdx(_t840, 0D);
x_842 = _t841; }
{ V _t843 = GetIdx(_t840, 1D);
z_844 = _t843; }
{ V _t845 = GetIdx(_t840, 2D);
a_846 = _t845; }
}
o_848 = InvokeC(c_828, "p", ref _mc849[106], x_842, ((V)(34.05)), z_844);
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_35, V.Undef, GetC(c_828, "p", ref _ic850[35]), Arr(x_842, ((V)(34.05)), z_844), Arr(((V)((FdLibm.Cos(ToNum(a_846)) * 2D))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(a_846)) * 2D)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))).S("\" opacity=\"0.6\">").V(V_831).S("</g>").End()));
return default;
}, 1, "", true)), "join", ref _mc833[108], ((V)("")));
return Lit(ref _sh[128], _ln[128], ((V)(JsStrBuf.Begin().V(veins_832).S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_830, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_830, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(GetC(c_828, "k", ref _ic851[36]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((8D * ToNum(GetC(c_828, "k", ref _ic851[37]))) * ToNum(GetC(X_9, "SA", ref _ic851[38]))))))).S("\" fill=\"#7fd8ff\" opacity=\"0.3\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.15;0.45;0.15")), ((V)(2.4)))).S("</ellipse>").V(Call(puffs_54, V.Undef, c_828, ((V)(4D)), ((V)(36D)), ((V)(6.4)), ((V)(5D)), ((V)("#ffffff")), ((V)(3D)))).V(Call(spark_53, V.Undef, c_828, ((V)(1D)), ((V)(44D)), ((V)(6D)), ((V)(0.4)), ((V)((-0.3))))).V(Call(spark_53, V.Undef, c_828, ((V)(8D)), ((V)(40D)), ((V)(6D)), ((V)(0.35)), ((V)((-1.1))))).End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic62[39]);
SetC(N_24, "bot17", Fn((V _arrowThis859, int _argc852, V S_858, V _a855, V _a856, V _a857, V[] _rest853) => {
V WH_860 = default;
V CY_861 = default;
WH_860 = ((V)("#f2f4f8"));
CY_861 = ((V)("#5fe0ff"));
return Lit(ref _sh[149], _ln[149], ((V)(44D)), ((V)(48D)), ((V)(1D)), Fn((V _arrowThis868, int _argc862, V _a864, V _a865, V _a866, V _a867, V[] _rest863) => {
MC[] _mc870 = _mc;
V o_869 = default;
o_869 = Arr();
InvokeC(o_869, "push", ref _mc870[109], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(1.6)), ((V)(0D)), ((V)(15D)), ((V)(5D)), ((V)("#3a3d44")), Call(PL_45, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.92))))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(15.4)), ((V)(15.4)), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_25))), CY_861, Call(em_47, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(24D))))));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis878, int _argc871, V i_877, V _a874, V _a875, V _a876, V[] _rest872) => {
MC[] _mc880 = _mc;
double t_879 = 0;
t_879 = ((((ToNum(i_877) * 2D) * PI_25) / 3D) + (PI_25 / 2D));
PushC(o_869, ref _mc880[110], Call(ball_14, V.Undef, ((V)((FdLibm.Cos(t_879) * 10D))), ((V)(0D)), ((V)((FdLibm.Sin(t_879) * 10D))), ((V)(2.2)), ((V)("#1d1e22")), Lit(ref _sh[132], _ln[132], ((V)(3D)), ((V)(8D)), ((V)(0D)))));
return default;
}, 1, "", true));
Invoke(o_869, "push", Call(ball_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(15D)), WH_860, Call(G__46, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(1.22)), ((V)(8D)), ((V)(20D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(14D)), ((V)(10D)), ((V)(8D)), ((V)(1.4)), ((V)("#1a1d2a")), Lit(ref _sh[134], _ln[134], ((V)(2.4)))), Call(box_12, V.Undef, ((V)((-2.4))), ((V)(22D)), ((V)(14.8)), ((V)(1.8)), ((V)(1.8)), ((V)(0.4)), ((V)("#ff6fae")), Call(em_47, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(0.9))))), Call(box_12, V.Undef, ((V)(1.2)), ((V)(22D)), ((V)(14.8)), ((V)(1.8)), ((V)(1.8)), ((V)(0.4)), CY_861, Call(em_47, V.Undef, Lit(ref _sh[136], _ln[136], ((V)(0.9))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(19D)), ((V)(14.8)), ((V)(7D)), ((V)(1.2)), ((V)(0.4)), ((V)("#8fff9e")), Call(em_47, V.Undef, Lit(ref _sh[137], _ln[137], ((V)(0.5))))));
InvokeC(o_869, "push", ref _mc870[111], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(41D)), ((V)(0D)), ((V)(7D)), ((V)(3D)), ((V)("#c9ced3")), Call(M__42, V.Undef, Lit(ref _sh[138], _ln[138], ((V)(16D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)(13D)), WH_860, Call(G__46, V.Undef, Lit(ref _sh[139], _ln[139], ((V)(0.86)), ((V)(7D)), ((V)(20D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(47D)), ((V)(9.6)), ((V)(17D)), ((V)(10D)), ((V)(2D)), ((V)("#1a1d2a")), Lit(ref _sh[140], _ln[140], ((V)(4.6)))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc870[113], Fn((V _arrowThis888, int _argc881, V sg_887, V _a884, V _a885, V _a886, V[] _rest882) => {
MC[] _mc889 = _mc;
return PushC(o_869, ref _mc889[112], Call(ball_14, V.Undef, ((V)((ToNum(sg_887) * 12.6))), ((V)(52D)), ((V)(0D)), ((V)(2.6)), ((V)("#c9ced3")), Call(M__42, V.Undef, Lit(ref _sh[141], _ln[141], ((V)(3D)), ((V)(10D)), ((V)(0.6))))));
}, 1, "", true));
InvokeC(o_869, "push", ref _mc870[114], Call(rod_32, V.Undef, Arr(((V)(0D)), ((V)(64.6)), ((V)(0D))), Arr(((V)(0D)), ((V)(71D)), ((V)((-1D)))), ((V)(0.6)), ((V)("#9aa0a6")), Call(M__42, V.Undef, Lit(ref _sh[142], _ln[142], ((V)(6D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(70D)), ((V)((-1D))), ((V)(1.8)), ((V)("#ff5a7a")), Call(em_47, V.Undef, Lit(ref _sh[143], _ln[143], ((V)(3D)), ((V)(8D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc870[117], Fn((V _arrowThis897, int _argc890, V sg_896, V _a893, V _a894, V _a895, V[] _rest891) => {
MC[] _mc907 = _mc;
return InvokeC(Call(pipe_33, V.Undef, Arr(Arr(((V)((ToNum(sg_896) * 13.6))), ((V)(30D)), ((V)(3D))), Arr(((V)((ToNum(sg_896) * 17D))), ((V)(26D)), ((V)(10D))), Arr(((V)((ToNum(sg_896) * 11D))), ((V)(32D)), ((V)(18D)))), ((V)(1.4)), ((V)("#c9ced3")), Call(M__42, V.Undef, Lit(ref _sh[144], _ln[144], ((V)(8D))))), "forEach", ref _mc907[116], Fn((V _arrowThis905, int _argc898, V s_904, V _a901, V _a902, V _a903, V[] _rest899) => {
MC[] _mc906 = _mc;
return PushC(o_869, ref _mc906[115], s_904);
}, 1, "", true));
}, 1, "", true));
InvokeC(o_869, "push", ref _mc870[118], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(33.4)), ((V)(18D)), ((V)(13D)), ((V)(1.4)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(24D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(34.8)), ((V)(18D)), ((V)(13D)), ((V)(13D)), ((V)(0.8)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_25))), CH_27, Call(M__42, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(24D))))));
InvokeC(Call(cup_37, V.Undef, ((V)((-5D))), ((V)(34.8)), ((V)(18D)), ((V)(3.4)), ((V)(10D)), ((V)("#d9363b"))), "forEach", ref _mc870[120], Fn((V _arrowThis915, int _argc908, V s_914, V _a911, V _a912, V _a913, V[] _rest909) => {
MC[] _mc916 = _mc;
return PushC(o_869, ref _mc916[119], s_914);
}, 1, "", true));
PushC(o_869, ref _mc870[121], Call(cyl_13, V.Undef, ((V)(5D)), ((V)(34.8)), ((V)(19D)), ((V)(4D)), ((V)(7D)), ((V)("#ffffff")), Call(PL_45, V.Undef, Lit(ref _sh[147], _ln[147], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))))));
Call(rep_48, V.Undef, ((V)(6D)), Fn((V _arrowThis924, int _argc917, V i_923, V _a920, V _a921, V _a922, V[] _rest918) => {
MC[] _mc934 = _mc;
return InvokeC(Call(kern_36, V.Undef, ((V)((5D + (((ToNum(i_923) % 3D) - 1D) * 2.4)))), ((V)((41.6 + (GtN(i_923, 2D) ? 1.4 : 0D)))), ((V)((19D + (GtN(i_923, 2D) ? 1.6 : (-1D))))), ((V)(1.4)), i_923), "forEach", ref _mc934[123], Fn((V _arrowThis932, int _argc925, V s_931, V _a928, V _a929, V _a930, V[] _rest926) => {
MC[] _mc933 = _mc;
return PushC(o_869, ref _mc933[122], s_931);
}, 1, "", true));
}, 1, "", true));
return o_869;
return default;
}, 0, "build", true), Fn((V _arrowThis942, int _argc935, V c_941, V _a938, V _a939, V _a940, V[] _rest936) => {
MC[] _mc955 = _mc;
IC[] _ic946 = _ic;
V M_943 = default;
V eye_944 = default;
V a_945 = default;
M_943 = Call(frame_35, V.Undef, GetC(c_941, "p", ref _ic946[40]), Arr(((V)(0D)), ((V)(52D)), ((V)(10.7))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
eye_944 = Fn((V _arrowThis954, int _argc947, V x_953, V _a950, V _a951, V _a952, V[] _rest948) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N((ToNum(x_953) - 1.8)).S("\" y=\"-2.4\" width=\"3.6\" height=\"4.4\" rx=\"1.8\" fill=\"#7ff0ff\"><animate attributeName=\"height\" values=\"4.4;4.4;0.6;4.4;4.4\" keyTimes=\"0;0.9;0.94;0.98;1\" dur=\"3.4s\" repeatCount=\"indefinite\"/><animate attributeName=\"y\" values=\"-2.4;-2.4;-0.3;-2.4;-2.4\" keyTimes=\"0;0.9;0.94;0.98;1\" dur=\"3.4s\" repeatCount=\"indefinite\"/></rect>").End()));
}, 1, "", true);
a_945 = InvokeC(c_941, "p", ref _mc955[124], ((V)(0D)), ((V)(72.6)), ((V)((-1D))));
return Lit(ref _sh[148], _ln[148], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_943).S("\">").V(Call(eye_944, V.Undef, ((V)((-4D))))).V(Call(eye_944, V.Undef, ((V)(4D)))).S("<path d=\"M-2.4 3Q0 4.8 2.4 3\" stroke=\"#7ff0ff\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"-6.6\" cy=\"2.6\" r=\"1.1\" fill=\"#ff8fb4\" opacity=\"0.6\"/><circle cx=\"6.6\" cy=\"2.6\" r=\"1.1\" fill=\"#ff8fb4\" opacity=\"0.6\"/></g>").S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(a_945, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetI(a_945, 1), ((V)((1.6 * ToNum(GetC(c_941, "k", ref _ic946[41])))))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((3.6 * ToNum(GetC(c_941, "k", ref _ic946[42]))))))).S("\" fill=\"#ff5a7a\" opacity=\"0\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0;0.6;0")), ((V)(1.4)))).S("</circle>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic62[43]);
SetC(N_24, "brick17", Fn((V _arrowThis963, int _argc956, V S_962, V _a959, V _a960, V _a961, V[] _rest957) => {
V CB_964 = default;
V PN_965 = default;
double W_966 = 0;
double Dd_967 = 0;
double BH_968 = 0;
double TH_969 = 0;
CB_964 = ((V)("#a9a7a1"));
PN_965 = ((V)("#dcb37a"));
W_966 = 104D;
Dd_967 = 24D;
BH_968 = 11D;
TH_969 = 2.4;
return Lit(ref _sh[169], _ln[169], ((V)((W_966 + 6D))), ((V)((Dd_967 + 6D))), ((V)((3D * (BH_968 + TH_969)))), ((V)(50D)), Fn((V _arrowThis976, int _argc970, V _a972, V _a973, V _a974, V _a975, V[] _rest971) => {
MC[] _mc1047 = _mc;
V o_977 = default;
V R_978 = default;
V tape_979 = default;
o_977 = Arr();
R_978 = Call(R0_51, V.Undef, ((V)("vhs")));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis987, int _argc980, V l_986, V _a983, V _a984, V _a985, V[] _rest981) => {
MC[] _mc1007 = _mc;
double y_988 = 0;
y_988 = (ToNum(l_986) * (BH_968 + TH_969));
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _mc1007[128], Fn((V _arrowThis996, int _argc989, V x_995, V _a992, V _a993, V _a994, V[] _rest990) => {
MC[] _mc997 = _mc;
PushC(o_977, ref _mc997[125], Call(box_12, V.Undef, x_995, ((V)(y_988)), ((V)(0D)), ((V)(18D)), ((V)(BH_968)), ((V)((Dd_967 - 2D))), Call(shade_21, V.Undef, CB_964, ((V)((1D - (ToNum(l_986) * 0.03))))), Lit(ref _sh[150], _ln[150], ((V)(0.8)), ((V)("paint")))));
InvokeC(Arr(((V)((-4.2))), ((V)(4.2))), "forEach", ref _mc997[127], Fn((V _arrowThis1005, int _argc998, V dx_1004, V _a1001, V _a1002, V _a1003, V[] _rest999) => {
MC[] _mc1006 = _mc;
return PushC(o_977, ref _mc1006[126], Call(box_12, V.Undef, Add(x_995, dx_1004), ((V)((y_988 + 2.2))), ((V)((((Dd_967 - 2D) / 2D) + 0.05))), ((V)(6D)), ((V)((BH_968 - 4.4))), ((V)(0.3)), ((V)("#5a5853")), Lit(ref _sh[151], _ln[151], ((V)(0.8)), ((V)(1D)))));
}, 1, "", true));
return default;
}, 1, "", true));
PushC(o_977, ref _mc1007[129], Call(box_12, V.Undef, ((V)(0D)), ((V)((y_988 + BH_968))), ((V)(0D)), ((V)(W_966)), ((V)(TH_969)), ((V)(Dd_967)), PN_965, Call(W__41, V.Undef, Lit(ref _sh[152], _ln[152], ((V)(0.8))))));
return default;
}, 1, "", true));
tape_979 = FnTup((V _arrowThis1019, int _argc1008, V x_1014, V y_1015, V z_1016, V yaw_1017, V[] _rest1009) => {
V col_1018 = default;
col_1018 = (_argc1008 > 4 ? _rest1009[0] : V.Undef);
return new Tup(Call(box_12, V.Undef, x_1014, y_1015, z_1016, ((V)(3.4)), ((V)(11.4)), ((V)(17D)), ((V)("#1d1d21")), Call(PL_45, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(0.4)), yaw_1017))), Call(box_12, V.Undef, x_1014, Add(y_1015, ((V)(1.2))), Add(z_1016, ((V)(8.55))), ((V)(3D)), ((V)(9D)), ((V)(0.2)), col_1018, Lit(ref _sh[154], _ln[154], ((V)(0.2)), yaw_1017, ((V)(1D)))));
}, 5, "", true);
Call(rep_48, V.Undef, ((V)(7D)), Fn((V _arrowThis1027, int _argc1020, V i_1026, V _a1023, V _a1024, V _a1025, V[] _rest1021) => {
MC[] _mc1037 = _mc;
return InvokeC(Call(tape_979, V.Undef, ((V)(((-30D) + (ToNum(i_1026) * 4.2)))), ((V)((BH_968 + TH_969))), ((V)(0D)), ((V)(0D)), GetK(CASE_52, i_1026)), "forEach", ref _mc1037[131], Fn((V _arrowThis1035, int _argc1028, V s_1034, V _a1031, V _a1032, V _a1033, V[] _rest1029) => {
MC[] _mc1036 = _mc;
return PushC(o_977, ref _mc1036[130], s_1034);
}, 1, "", true));
}, 1, "", true));
InvokeC(Call(tiltAll_30, V.Undef, Call(tape_979, V.Undef, ((V)(1.6)), ((V)((BH_968 + TH_969))), ((V)(0D)), ((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)((-0.4))), Arr(((V)(3.4)), ((V)((BH_968 + TH_969))), ((V)(0D)))), "forEach", ref _mc1047[133], Fn((V _arrowThis1045, int _argc1038, V s_1044, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
MC[] _mc1046 = _mc;
return PushC(o_977, ref _mc1046[132], s_1044);
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(4D)), Fn((V _arrowThis1055, int _argc1048, V i_1054, V _a1051, V _a1052, V _a1053, V[] _rest1049) => {
MC[] _mc1056 = _mc;
return InvokeC(o_977, "push", ref _mc1056[134], Call(box_12, V.Undef, ((V)(((-18D) + ((ToNum(i_1054) % 2D) * 1.4)))), ((V)(((2D * (BH_968 + TH_969)) + (ToNum(i_1054) * 3.4)))), ((V)(0D)), ((V)(19D)), ((V)(3.4)), ((V)(11D)), ((V)((NumTruthy((ToNum(i_1054) % 2D)) ? "#26262a" : "#1d1d21"))), Call(PL_45, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(0.4)), ((V)(((ToNum(Call(R_978, V.Undef)) - 0.5) * 0.3)))))), Call(box_12, V.Undef, ((V)(((-18D) + ((ToNum(i_1054) % 2D) * 1.4)))), ((V)((((2D * (BH_968 + TH_969)) + (ToNum(i_1054) * 3.4)) + 0.6))), ((V)(5.55)), ((V)(15D)), ((V)(2.2)), ((V)(0.2)), GetK(CASE_52, Add(i_1054, ((V)(3D)))), Lit(ref _sh[156], _ln[156], ((V)(0.2)), ((V)(1D)))));
}, 1, "", true));
InvokeC(o_977, "push", ref _mc1047[135], Call(cyl_13, V.Undef, ((V)(16D)), ((V)((2D * (BH_968 + TH_969)))), ((V)(2D)), ((V)(4.4)), ((V)(8D)), ((V)("#c9ced3")), Call(M__42, V.Undef, Lit(ref _sh[157], _ln[157], ((V)(14D))))), Call(cyl_13, V.Undef, ((V)(16D)), ((V)(((2D * (BH_968 + TH_969)) + 3D))), ((V)(2D)), ((V)(4.5)), ((V)(2.6)), ((V)("#d9363b")), Lit(ref _sh[158], _ln[158], ((V)(14D)), ((V)(1D)))));
Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1064, int _argc1057, V i_1063, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
MC[] _mc1066 = _mc;
double t_1065 = 0;
t_1065 = (ToNum(i_1063) * 1.25);
PushC(o_977, ref _mc1066[136], Call(ball_14, V.Undef, ((V)((16D + (FdLibm.Cos(t_1065) * 2.2)))), ((V)((((2D * (BH_968 + TH_969)) + 8D) + ((ToNum(i_1063) % 2D) * 3D)))), ((V)((2D + (FdLibm.Sin(t_1065) * 2.2)))), ((V)(2.6)), ((V)((NumTruthy((ToNum(i_1063) % 2D)) ? "#5fa84a" : "#79c25a"))), Lit(ref _sh[159], _ln[159], ((V)(1.4)), ((V)(3D)), ((V)(8D)))));
return default;
}, 1, "", true));
{
double y_1067 = 0;
y_1067 = (3D * (BH_968 + TH_969));
InvokeC(o_977, "push", ref _mc1047[137], Call(box_12, V.Undef, ((V)((-10D))), ((V)(y_1067)), ((V)(0D)), ((V)(5D)), ((V)(14D)), ((V)(19D)), ((V)("#f7f3ea")), Call(PL_45, V.Undef, Lit(ref _sh[160], _ln[160], ((V)(0.6))))), Call(box_12, V.Undef, ((V)((-10D))), ((V)((y_1067 + 2D))), ((V)(9.55)), ((V)(4.6)), ((V)(10D)), ((V)(0.2)), ((V)("#ff9d4a")), Lit(ref _sh[161], _ln[161], ((V)(0.2)), ((V)(1D)))), Call(box_12, V.Undef, ((V)((-4D))), ((V)(y_1067)), ((V)(0D)), ((V)(5D)), ((V)(14D)), ((V)(19D)), ((V)("#26262a")), Call(PL_45, V.Undef, Lit(ref _sh[162], _ln[162], ((V)(0.6)), ((V)(0.06))))));
}
InvokeC(o_977, "push", ref _mc1047[138], Call(box_12, V.Undef, ((V)(24D)), ((V)((3D * (BH_968 + TH_969)))), ((V)(0D)), ((V)(22D)), ((V)(9D)), ((V)(10D)), ((V)("#4a4c52")), Call(PL_45, V.Undef, Lit(ref _sh[163], _ln[163], ((V)(1.4))))), Call(cyl_13, V.Undef, ((V)(18D)), ((V)(((3D * (BH_968 + TH_969)) + 4.5))), ((V)(5.1)), ((V)(3.2)), ((V)(0.4)), ((V)("#2a2a2e")), Lit(ref _sh[164], _ln[164], ((V)(14D)))));
InvokeC(o_977, "push", ref _mc1047[139], Call(disc_18, V.Undef, ((V)(18D)), ((V)(((3D * (BH_968 + TH_969)) + 4.5))), ((V)(5.1)), ((V)(3.2)), ((V)(0.5)), ((V)("#2a2a2e")), Lit(ref _sh[165], _ln[165], ((V)(14D)))), Call(disc_18, V.Undef, ((V)(30D)), ((V)(((3D * (BH_968 + TH_969)) + 4.5))), ((V)(5.1)), ((V)(3.2)), ((V)(0.5)), ((V)("#2a2a2e")), Lit(ref _sh[166], _ln[166], ((V)(14D)))), Call(box_12, V.Undef, ((V)(24D)), ((V)(((3D * (BH_968 + TH_969)) + 7D))), ((V)(5.2)), ((V)(5D)), ((V)(1.4)), ((V)(0.3)), ((V)("#7dff9e")), Call(em_47, V.Undef, Lit(ref _sh[167], _ln[167], ((V)(0.4))))), Call(rod_32, V.Undef, Arr(((V)(16D)), ((V)(((3D * (BH_968 + TH_969)) + 9D))), ((V)(0D))), Arr(((V)(32D)), ((V)(((3D * (BH_968 + TH_969)) + 9D))), ((V)(0D))), ((V)(0.6)), ((V)("#9aa0a6")), Call(M__42, V.Undef, Lit(ref _sh[168], _ln[168], ((V)(5D))))));
return o_977;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic62[44]);
SetC(N_24, "dvd17", Fn((V _arrowThis1075, int _argc1068, V S_1074, V _a1071, V _a1072, V _a1073, V[] _rest1069) => {
V ST_1076 = default;
V TY_1077 = default;
double RR_1078 = 0;
ST_1076 = ((V)("#2c2e33"));
TY_1077 = Arr(((V)(6D)), ((V)(28D)), ((V)(50D)), ((V)(72D)));
RR_1078 = 13D;
return Lit(ref _sh[178], _ln[178], ((V)(40D)), ((V)(40D)), Fn((V _arrowThis1085, int _argc1079, V _a1081, V _a1082, V _a1083, V _a1084, V[] _rest1080) => {
MC[] _mc1087 = _mc;
V o_1086 = default;
o_1086 = Arr();
InvokeC(o_1086, "push", ref _mc1087[140], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(2.4)), ST_1076, Call(M__42, V.Undef, Lit(ref _sh[170], _ln[170], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.4)), ((V)(0D)), ((V)(0.9))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(1.4)), ((V)(92D)), CH_27, Call(M__42, V.Undef, Lit(ref _sh[171], _ln[171], ((V)(8D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(93D)), ((V)(0D)), ((V)(3D)), ((V)("#d9363b")), Call(G__46, V.Undef, Lit(ref _sh[172], _ln[172], ((V)(4D)), ((V)(10D))))));
InvokeC(TY_1077, "forEach", ref _mc1087[144], Fn((V _arrowThis1096, int _argc1088, V y_1094, V l_1095, V _a1092, V _a1093, V[] _rest1089) => {
MC[] _mc1097 = _mc;
InvokeC(o_1086, "push", ref _mc1097[141], Call(cyl_13, V.Undef, ((V)(0D)), y_1094, ((V)(0D)), ((V)((RR_1078 + 1D))), ((V)(1D)), ST_1076, Call(M__42, V.Undef, Lit(ref _sh[173], _ln[173], ((V)(22D))))), Call(arcW_17, V.Undef, ((V)(0D)), Add(y_1094, ((V)(13D))), ((V)(0D)), ((V)((RR_1078 + 1D))), ((V)((RR_1078 + 1D))), ((V)(0.8)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_25))), ST_1076, Call(M__42, V.Undef, Lit(ref _sh[174], _ln[174], ((V)(22D))))));
Call(rep_48, V.Undef, ((V)(10D)), Fn((V _arrowThis1105, int _argc1098, V i_1104, V _a1101, V _a1102, V _a1103, V[] _rest1099) => {
MC[] _mc1108 = _mc;
double t_1106 = 0;
V col_1107 = default;
t_1106 = ((((ToNum(i_1104) * 2D) * PI_25) / 10D) + (ToNum(l_1095) * 0.3));
col_1107 = GetIdx(CASE_52, (ToNum(Add(i_1104, ((V)((ToNum(l_1095) * 3D))))) % ToNum(GetLen(CASE_52))));
InvokeC(o_1086, "push", ref _mc1108[142], Call(box_12, V.Undef, ((V)((FdLibm.Cos(t_1106) * (RR_1078 - 2D)))), Add(y_1094, ((V)(1D))), ((V)((FdLibm.Sin(t_1106) * (RR_1078 - 2D)))), ((V)(7.4)), ((V)(11D)), ((V)(1.4)), col_1107, Call(PL_45, V.Undef, Lit(ref _sh[175], _ln[175], ((V)(0.4)), ((V)((t_1106 + (PI_25 / 2D))))))), Call(box_12, V.Undef, ((V)((FdLibm.Cos(t_1106) * (RR_1078 - 1.25)))), Add(y_1094, ((V)(7D))), ((V)((FdLibm.Sin(t_1106) * (RR_1078 - 1.25)))), ((V)(5D)), ((V)(3D)), ((V)(0.1)), ((V)("#ffffff")), Lit(ref _sh[176], _ln[176], ((V)(0.3)), ((V)((t_1106 + (PI_25 / 2D)))), ((V)(1D)), ((V)(0.75)))));
return default;
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(4D)), Fn((V _arrowThis1116, int _argc1109, V i_1115, V _a1112, V _a1113, V _a1114, V[] _rest1110) => {
MC[] _mc1118 = _mc;
double t_1117 = 0;
t_1117 = (((ToNum(i_1115) * PI_25) / 2D) + (PI_25 / 4D));
PushC(o_1086, ref _mc1118[143], Call(rod_32, V.Undef, Arr(((V)((FdLibm.Cos(t_1117) * (RR_1078 + 0.6)))), Add(y_1094, ((V)(1D))), ((V)((FdLibm.Sin(t_1117) * (RR_1078 + 0.6))))), Arr(((V)((FdLibm.Cos(t_1117) * (RR_1078 + 0.6)))), Add(y_1094, ((V)(13.4))), ((V)((FdLibm.Sin(t_1117) * (RR_1078 + 0.6))))), ((V)(0.4)), ST_1076, Call(M__42, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(4D))))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
return o_1086;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic62[45]);
SetC(N_24, "console17", Fn((V _arrowThis1126, int _argc1119, V S_1125, V _a1122, V _a1123, V _a1124, V[] _rest1120) => {
double W_1127 = 0;
double Dd_1128 = 0;
V WAL_1129 = default;
V WL_1130 = default;
V WD_1131 = default;
V BR_1132 = default;
W_1127 = 140D;
Dd_1128 = 40D;
WAL_1129 = ((V)("#7a4a2a"));
WL_1130 = Call(shade_21, V.Undef, WAL_1129, ((V)(1.18)));
WD_1131 = Call(shade_21, V.Undef, WAL_1129, ((V)(0.72)));
BR_1132 = ((V)("#d4a548"));
return Lit(ref _sh[194], _ln[194], ((V)((W_1127 + 8D))), ((V)((Dd_1128 + 8D))), ((V)(42.4)), ((V)(80D)), Fn((V _arrowThis1139, int _argc1133, V _a1135, V _a1136, V _a1137, V _a1138, V[] _rest1134) => {
MC[] _mc1154 = _mc;
V o_1140 = default;
o_1140 = Arr();
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1154[146], Fn((V _arrowThis1152, int _argc1141, V _a1143, V _a1144, V _a1145, V _a1146, V[] _rest1142) => {
MC[] _mc1153 = _mc;
V sx_1149 = default;
V sz_1151 = default;
{ V _t1147 = ListOf(_a1143);
{ V _t1148 = GetIdx(_t1147, 0D);
sx_1149 = _t1148; }
{ V _t1150 = GetIdx(_t1147, 1D);
sz_1151 = _t1150; }
}
return PushC(o_1140, ref _mc1153[145], Call(rod_32, V.Undef, Arr(((V)((ToNum(sx_1149) * ((W_1127 / 2D) - 9D)))), ((V)(12D)), ((V)((ToNum(sz_1151) * ((Dd_1128 / 2D) - 7D))))), Arr(((V)((ToNum(sx_1149) * ((W_1127 / 2D) - 4D)))), ((V)(0D)), ((V)((ToNum(sz_1151) * ((Dd_1128 / 2D) - 3D))))), ((V)(1.8)), WD_1131, Call(W__41, V.Undef, Lit(ref _sh[179], _ln[179], ((V)(8D))))));
}, 1, "", true));
InvokeC(o_1140, "push", ref _mc1154[147], Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(W_1127)), ((V)(28D)), ((V)(Dd_1128)), WAL_1129, Call(W__41, V.Undef, Lit(ref _sh[180], _ln[180], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)((W_1127 + 2D))), ((V)(2.4)), ((V)((Dd_1128 + 2D))), WL_1130, Call(W__41, V.Undef, Lit(ref _sh[181], _ln[181], ((V)(1.6))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1154[151], Fn((V _arrowThis1162, int _argc1155, V sg_1161, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
MC[] _mc1164 = _mc;
double x_1163 = 0;
x_1163 = (ToNum(sg_1161) * 46D);
PushC(o_1140, ref _mc1164[148], Call(box_12, V.Undef, ((V)(x_1163)), ((V)(14D)), ((V)(((Dd_1128 / 2D) + 0.4))), ((V)(44D)), ((V)(24D)), ((V)(1D)), WL_1130, Call(W__41, V.Undef, Lit(ref _sh[182], _ln[182], ((V)(1D))))));
Call(rep_48, V.Undef, ((V)(10D)), Fn((V _arrowThis1172, int _argc1165, V i_1171, V _a1168, V _a1169, V _a1170, V[] _rest1166) => {
MC[] _mc1173 = _mc;
return PushC(o_1140, ref _mc1173[149], Call(box_12, V.Undef, ((V)(((x_1163 - 19.8) + (ToNum(i_1171) * 4.4)))), ((V)(15D)), ((V)(((Dd_1128 / 2D) + 1.1))), ((V)(2.4)), ((V)(22D)), ((V)(0.8)), (NumTruthy((ToNum(i_1171) % 2D)) ? WAL_1129 : Call(shade_21, V.Undef, WAL_1129, ((V)(0.88)))), Call(W__41, V.Undef, Lit(ref _sh[183], _ln[183], ((V)(0.5))))));
}, 1, "", true));
PushC(o_1140, ref _mc1164[150], Call(ball_14, V.Undef, ((V)((x_1163 - (ToNum(sg_1161) * 18D)))), ((V)(25.4)), ((V)(((Dd_1128 / 2D) + 2.2))), ((V)(1.2)), BR_1132, Call(M__42, V.Undef, Lit(ref _sh[184], _ln[184], ((V)(3D)), ((V)(8D)), ((V)(0.6))))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(14D)), ((V)(26D))), "forEach", ref _mc1154[153], Fn((V _arrowThis1181, int _argc1174, V y_1180, V _a1177, V _a1178, V _a1179, V[] _rest1175) => {
MC[] _mc1182 = _mc;
InvokeC(o_1140, "push", ref _mc1182[152], Call(box_12, V.Undef, ((V)(0D)), y_1180, ((V)(((Dd_1128 / 2D) + 0.4))), ((V)(44D)), ((V)(11D)), ((V)(1.2)), WL_1130, Call(W__41, V.Undef, Lit(ref _sh[185], _ln[185], ((V)(1D))))), Call(slabX_16, V.Undef, ((V)(0D)), Add(y_1180, ((V)(7.4))), ((V)(((Dd_1128 / 2D) + 1.4))), ((V)(12D)), ((V)(1.4)), ((V)(1D)), BR_1132, Call(M__42, V.Undef, Lit(ref _sh[186], _ln[186], ((V)(0.6))))));
return default;
}, 1, "", true));
PushC(o_1140, ref _mc1154[154], Call(cyl_13, V.Undef, ((V)((-50D))), ((V)(42.4)), ((V)((-4D))), ((V)(5D)), ((V)(9D)), ((V)("#e9e2d4")), Lit(ref _sh[187], _ln[187], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D)))))));
Call(rep_48, V.Undef, ((V)(7D)), Fn((V _arrowThis1190, int _argc1183, V i_1189, V _a1186, V _a1187, V _a1188, V[] _rest1184) => {
MC[] _mc1192 = _mc;
double t_1191 = 0;
t_1191 = (ToNum(i_1189) * 0.9);
PushC(o_1140, ref _mc1192[155], Call(tilt_29, V.Undef, Call(box_12, V.Undef, ((V)(((-50D) + (FdLibm.Cos(t_1191) * 2.4)))), ((V)(50D)), ((V)(((-4D) + (FdLibm.Sin(t_1191) * 2.4)))), ((V)(2.4)), ((V)(14D)), ((V)(1D)), ((V)((NumTruthy((ToNum(i_1189) % 2D)) ? "#5fa84a" : "#79c25a"))), Lit(ref _sh[188], _ln[188], ((V)(1D)))), Arr(((V)(FdLibm.Sin(t_1191))), ((V)(0D)), ((V)((-FdLibm.Cos(t_1191))))), ((V)(0.45)), Arr(((V)((-50D))), ((V)(50D)), ((V)((-4D))))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc1154[157], Fn((V _arrowThis1200, int _argc1193, V i_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1201 = _mc;
return PushC(o_1140, ref _mc1201[156], Call(box_12, V.Undef, ((V)((40D + (ToNum(i_1199) * 0.8)))), ((V)((42.4 + (ToNum(i_1199) * 1.8)))), ((V)((-2D))), ((V)(16D)), ((V)(1.8)), ((V)(12D)), GetK(Arr(((V)("#3f7fc8")), ((V)("#d9363b")), ((V)("#2a2d34"))), i_1199), Call(PL_45, V.Undef, Lit(ref _sh[189], _ln[189], ((V)(0.5)), ((V)(((ToNum(i_1199) * 0.15) - 0.1)))))));
}, 1, "", true));
InvokeC(o_1140, "push", ref _mc1154[158], Call(cyl_13, V.Undef, ((V)(14D)), ((V)(42.4)), ((V)((-8D))), ((V)(9D)), ((V)(1.4)), ((V)("#1a1a1d")), Lit(ref _sh[190], _ln[190], ((V)(20D)))), Call(cyl_13, V.Undef, ((V)(14D)), ((V)(43.8)), ((V)((-8D))), ((V)(2D)), ((V)(0.6)), ((V)("#e86f5a")), Lit(ref _sh[191], _ln[191], ((V)(10D)))), Call(box_12, V.Undef, ((V)((-6D))), ((V)(42.4)), ((V)((-6D))), ((V)(16D)), ((V)(3D)), ((V)(12D)), ((V)("#26272b")), Call(PL_45, V.Undef, Lit(ref _sh[192], _ln[192], ((V)(1.4))))), Call(ball_14, V.Undef, ((V)((-2D))), ((V)(45.4)), ((V)((-1D))), ((V)(0.8)), ((V)("#5fe0ff")), Call(em_47, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(2D)), ((V)(6D))))));
return o_1140;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic62[46]);
SetC(N_24, "vault17", Fn((V _arrowThis1209, int _argc1202, V S_1208, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
double W_1210 = 0;
double Dd_1211 = 0;
double H_1212 = 0;
V FR_1213 = default;
V STL_1214 = default;
W_1210 = 92D;
Dd_1211 = 34D;
H_1212 = 150D;
FR_1213 = ((V)("#1e1d22"));
STL_1214 = Arr(((V)("#aab3bb")), ((V)("#7d858e")), ((V)("#d4a548")), ((V)("#9a3a3a")), ((V)("#3f6aa8")), ((V)("#c9ced3")), ((V)("#5a5e66")), ((V)("#b07a3a")));
return Lit(ref _sh[212], _ln[212], ((V)((W_1210 + 6D))), ((V)((Dd_1211 + 8D))), Fn((V _arrowThis1221, int _argc1215, V _a1217, V _a1218, V _a1219, V _a1220, V[] _rest1216) => {
MC[] _mc1224 = _mc;
V o_1222 = default;
V sh_1223 = default;
o_1222 = Arr();
InvokeC(o_1222, "push", ref _mc1224[159], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1210)), ((V)(8D)), ((V)(Dd_1211)), FR_1213, Call(PL_45, V.Undef, Lit(ref _sh[195], _ln[195], ((V)(1.5))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_1212 - 6D))), ((V)(0D)), ((V)((W_1210 + 2D))), ((V)(6D)), ((V)((Dd_1211 + 2D))), FR_1213, Call(PL_45, V.Undef, Lit(ref _sh[196], _ln[196], ((V)(1.5))))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((((-Dd_1211) / 2D) + 1.5))), ((V)((W_1210 - 4D))), ((V)((H_1212 - 14D))), ((V)(2D)), ((V)("#2c2a36")), Lit(ref _sh[197], _ln[197], ((V)(1D)), ((V)("pl")))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1224[161], Fn((V _arrowThis1232, int _argc1225, V sg_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
MC[] _mc1233 = _mc;
return PushC(o_1222, ref _mc1233[160], Call(box_12, V.Undef, ((V)((ToNum(sg_1231) * ((W_1210 / 2D) - 2D)))), ((V)(8D)), ((V)(0D)), ((V)(4D)), ((V)((H_1212 - 14D))), ((V)(Dd_1211)), FR_1213, Call(PL_45, V.Undef, Lit(ref _sh[198], _ln[198], ((V)(1D))))));
}, 1, "", true));
sh_1223 = Arr(((V)(8D)), ((V)(35D)), ((V)(62D)), ((V)(89D)), ((V)(116D)));
InvokeC(sh_1223, "forEach", ref _mc1224[166], Fn((V _arrowThis1242, int _argc1234, V y_1240, V l_1241, V _a1238, V _a1239, V[] _rest1235) => {
MC[] _mc1243 = _mc;
if (Truthy(l_1241)) {
PushC(o_1222, ref _mc1243[162], Call(box_12, V.Undef, ((V)(0D)), y_1240, ((V)(0D)), ((V)((W_1210 - 8D))), ((V)(1.2)), ((V)((Dd_1211 - 4D))), ((V)("#cfe8f2")), Lit(ref _sh[199], _ln[199], ((V)(0.5)), ((V)(0.45)), ((V)(1D)))));
}
PushC(o_1222, ref _mc1243[163], Call(slabX_16, V.Undef, ((V)(0D)), Add(y_1240, ((V)(26D))), ((V)(((Dd_1211 / 2D) - 4D))), ((V)((W_1210 - 10D))), ((V)(0.8)), ((V)(0.8)), ((V)("#fff2c8")), Call(em_47, V.Undef)));
Call(rep_48, V.Undef, ((V)(6D)), Fn((V _arrowThis1251, int _argc1244, V i_1250, V _a1247, V _a1248, V _a1249, V[] _rest1245) => {
MC[] _mc1256 = _mc;
double x_1252 = 0;
V col_1253 = default;
double yaw_1254 = 0;
V front_1255 = default;
x_1252 = ((((-W_1210) / 2D) + 13D) + (ToNum(i_1250) * 13.2));
col_1253 = GetIdx(STL_1214, (ToNum(Add(i_1250, ((V)((ToNum(l_1241) * 3D))))) % ToNum(GetLen(STL_1214))));
yaw_1254 = ((SEqN(i_1250, 2D) || SEqN(i_1250, 5D)) ? 0.35 : 0D);
front_1255 = ((yaw_1254 == 0D) ? V.True : V.False);
InvokeC(o_1222, "push", ref _mc1256[164], Call(box_12, V.Undef, ((V)(x_1252)), Add(y_1240, ((V)(1.2))), ((V)((Truthy(front_1255) ? (-4D) : (-2D)))), ((V)(10D)), ((V)((16D - ((ToNum(i_1250) % 2D) * 1.6)))), ((V)(1.6)), col_1253, Call(M__42, V.Undef, Lit(ref _sh[200], _ln[200], ((V)(0.8)), ((V)(yaw_1254))))), Call(box_12, V.Undef, ((V)(x_1252)), Add(Add(y_1240, ((V)(4D))), ((V)((ToNum(i_1250) % 2D)))), ((V)(((Truthy(front_1255) ? (-4D) : (-2D)) + 0.85))), ((V)(7D)), ((V)(6D)), ((V)(0.2)), Call(shade_21, V.Undef, col_1253, ((V)(1.35))), Lit(ref _sh[201], _ln[201], ((V)(0.6)), ((V)(yaw_1254)), ((V)(1D)))));
if (!(Truthy(front_1255))) {
PushC(o_1222, ref _mc1256[165], Call(box_12, V.Undef, ((V)(x_1252)), Add(y_1240, ((V)(1.2))), ((V)(0.6)), ((V)(7D)), ((V)(2D)), ((V)(4D)), ((V)("#2c2e33")), Call(PL_45, V.Undef, Lit(ref _sh[202], _ln[202], ((V)(0.4)), ((V)(yaw_1254))))));
}
return default;
}, 1, "", true));
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1224[173], Fn((V _arrowThis1264, int _argc1257, V sg_1263, V _a1260, V _a1261, V _a1262, V[] _rest1258) => {
MC[] _mc1266 = _mc;
double x_1265 = 0;
x_1265 = (ToNum(sg_1263) * ((W_1210 / 4D) - 0.6));
PushC(o_1222, ref _mc1266[167], Call(box_12, V.Undef, ((V)(x_1265)), ((V)(9D)), ((V)(((Dd_1211 / 2D) + 0.8))), ((V)(((W_1210 / 2D) - 3.6))), ((V)((H_1212 - 16D))), ((V)(0.8)), ((V)("#d6eef8")), Lit(ref _sh[203], _ln[203], ((V)(1D)), ((V)(0.2)), ((V)(1D)), ((V)(1D)))));
InvokeC(Arr(((V)(9D)), ((V)((H_1212 - 9D)))), "forEach", ref _mc1266[169], Fn((V _arrowThis1274, int _argc1267, V y_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
MC[] _mc1275 = _mc;
return PushC(o_1222, ref _mc1275[168], Call(slabX_16, V.Undef, ((V)(x_1265)), ((V)((ToNum(y_1273) - 0.8))), ((V)(((Dd_1211 / 2D) + 1D))), ((V)(((W_1210 / 2D) - 3.6))), ((V)(1.6)), ((V)(1.4)), FR_1213, Call(PL_45, V.Undef, Lit(ref _sh[204], _ln[204], ((V)(0.4))))));
}, 1, "", true));
InvokeC(Arr(((V)((x_1265 - (ToNum(sg_1263) * ((W_1210 / 4D) - 2.4))))), ((V)((x_1265 + (ToNum(sg_1263) * ((W_1210 / 4D) - 2.4)))))), "forEach", ref _mc1266[171], Fn((V _arrowThis1283, int _argc1276, V xx_1282, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
MC[] _mc1284 = _mc;
return PushC(o_1222, ref _mc1284[170], Call(box_12, V.Undef, xx_1282, ((V)(9D)), ((V)(((Dd_1211 / 2D) + 1D))), ((V)(1.6)), ((V)((H_1212 - 18D))), ((V)(1.4)), FR_1213, Call(PL_45, V.Undef, Lit(ref _sh[205], _ln[205], ((V)(0.4))))));
}, 1, "", true));
InvokeC(o_1222, "push", ref _mc1266[172], Call(rod_32, V.Undef, Arr(((V)((ToNum(sg_1263) * 3.4))), ((V)(60D)), ((V)(((Dd_1211 / 2D) + 3D)))), Arr(((V)((ToNum(sg_1263) * 3.4))), ((V)(92D)), ((V)(((Dd_1211 / 2D) + 3D)))), ((V)(0.8)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(6D))))), Call(rod_32, V.Undef, Arr(((V)((ToNum(sg_1263) * 3.4))), ((V)(60D)), ((V)(((Dd_1211 / 2D) + 1.6)))), Arr(((V)((ToNum(sg_1263) * 3.4))), ((V)(60D)), ((V)(((Dd_1211 / 2D) + 3D)))), ((V)(0.6)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[207], _ln[207], ((V)(4D))))), Call(rod_32, V.Undef, Arr(((V)((ToNum(sg_1263) * 3.4))), ((V)(92D)), ((V)(((Dd_1211 / 2D) + 1.6)))), Arr(((V)((ToNum(sg_1263) * 3.4))), ((V)(92D)), ((V)(((Dd_1211 / 2D) + 3D)))), ((V)(0.6)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[208], _ln[208], ((V)(4D))))));
return default;
}, 1, "", true));
InvokeC(o_1222, "push", ref _mc1224[174], Call(box_12, V.Undef, ((V)(((W_1210 / 2D) + 0.4))), ((V)(70D)), ((V)(((Dd_1211 / 2D) - 6D))), ((V)(1.2)), ((V)(9D)), ((V)(6D)), ((V)("#26272b")), Call(PL_45, V.Undef, Lit(ref _sh[209], _ln[209], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(((W_1210 / 2D) + 1.1))), ((V)(76D)), ((V)(((Dd_1211 / 2D) - 6D))), ((V)(0.3)), ((V)(1.6)), ((V)(4D)), ((V)("#7dff9e")), Call(em_47, V.Undef, Lit(ref _sh[210], _ln[210], ((V)(0.3))))));
return o_1222;
return default;
}, 0, "build", true), Fn((V _arrowThis1292, int _argc1285, V c_1291, V _a1288, V _a1289, V _a1290, V[] _rest1286) => {
MC[] _mc1296 = _mc;
IC[] _ic1297 = _ic;
V A_1293 = default;
V B_1294 = default;
V k_1295 = default;
A_1293 = InvokeC(c_1291, "p", ref _mc1296[175], ((V)((((-W_1210) / 2D) + 4D))), ((V)((H_1212 - 10D))), ((V)(((Dd_1211 / 2D) + 1.4))));
B_1294 = InvokeC(c_1291, "p", ref _mc1296[176], ((V)(((W_1210 / 2D) - 4D))), ((V)(10D)), ((V)(((Dd_1211 / 2D) + 1.4))));
k_1295 = GetC(c_1291, "k", ref _ic1297[47]);
return Lit(ref _sh[211], _ln[211], ((V)(JsStrBuf.Begin().S("<defs><clipPath id=\"p17vc\"><path d=\"M").V(Call(P2_49, V.Undef, InvokeC(c_1291, "p", ref _mc1296[177], ((V)((((-W_1210) / 2D) + 3D))), ((V)((H_1212 - 9D))), ((V)(((Dd_1211 / 2D) + 1.4)))))).S("L").V(Call(P2_49, V.Undef, InvokeC(c_1291, "p", ref _mc1296[178], ((V)(((W_1210 / 2D) - 3D))), ((V)((H_1212 - 9D))), ((V)(((Dd_1211 / 2D) + 1.4)))))).S("L").V(Call(P2_49, V.Undef, InvokeC(c_1291, "p", ref _mc1296[179], ((V)(((W_1210 / 2D) - 3D))), ((V)(9D)), ((V)(((Dd_1211 / 2D) + 1.4)))))).S("L").V(Call(P2_49, V.Undef, InvokeC(c_1291, "p", ref _mc1296[180], ((V)((((-W_1210) / 2D) + 3D))), ((V)(9D)), ((V)(((Dd_1211 / 2D) + 1.4)))))).S("Z\"/></clipPath></defs><g clip-path=\"url(#p17vc)\"><rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(A_1293, 0)) - (30D * ToNum(k_1295))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((Min(ToNum(GetI(A_1293, 1)), ToNum(GetI(B_1294, 1))) - (20D * ToNum(k_1295))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((16D * ToNum(k_1295)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((System.Math.Abs((ToNum(GetI(B_1294, 1)) - ToNum(GetI(A_1293, 1)))) + (60D * ToNum(k_1295))))))).S("\" fill=\"#ffffff\" opacity=\"0.22\" transform=\"skewX(-20)\">").V(Call(an_39, V.Undef, ((V)("x")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(A_1293, 0)) - (60D * ToNum(k_1295))))))).S(";").V(Call(f1_23, V.Undef, Add(GetI(B_1294, 0), ((V)((60D * ToNum(k_1295))))))).End())), ((V)(6D)))).S("</rect></g>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic62[48]);
SetC(N_24, "holoLib17", Fn((V _arrowThis1305, int _argc1298, V S_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
V WH_1306 = default;
WH_1306 = ((V)("#eef1f6"));
return Lit(ref _sh[221], _ln[221], ((V)(56D)), ((V)(56D)), Fn((V _arrowThis1313, int _argc1307, V _a1309, V _a1310, V _a1311, V _a1312, V[] _rest1308) => {
return Lit(ref _sh[213], _ln[213], ((V)(40D)), ((V)(60D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis1320, int _argc1314, V _a1316, V _a1317, V _a1318, V _a1319, V[] _rest1315) => {
MC[] _mc1322 = _mc;
V o_1321 = default;
o_1321 = Arr();
InvokeC(o_1321, "push", ref _mc1322[181], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(4D)), WH_1306, Call(G__46, V.Undef, Lit(ref _sh[214], _ln[214], ((V)(26D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.9))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(15D)), ((V)(7D)), WH_1306, Call(G__46, V.Undef, Lit(ref _sh[215], _ln[215], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.82))))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(3.6)), ((V)(0D)), ((V)(22.4)), ((V)(22.4)), ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_47, V.Undef, Lit(ref _sh[216], _ln[216], ((V)(26D))))));
InvokeC(o_1321, "push", ref _mc1322[182], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(0D)), ((V)(11D)), ((V)(1D)), ((V)("#1a1d2a")), Lit(ref _sh[217], _ln[217], ((V)(20D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(8D)), ((V)(0.6)), ((V)("#7ff0ff")), Call(em_47, V.Undef, Lit(ref _sh[218], _ln[218], ((V)(18D))))));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis1330, int _argc1323, V i_1329, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
MC[] _mc1331 = _mc;
return PushC(o_1321, ref _mc1331[183], Call(box_12, V.Undef, ((V)(((-6D) + (ToNum(i_1329) * 6D)))), ((V)(6D)), ((V)(13.6)), ((V)(3.4)), ((V)(1.4)), ((V)(0.6)), GetK(Arr(((V)("#7ff0ff")), ((V)("#ff6fae")), ((V)("#ffd66b"))), i_1329), Call(em_47, V.Undef, Lit(ref _sh[219], _ln[219], ((V)(0.6))))));
}, 1, "", true));
return o_1321;
return default;
}, 0, "build", true), Fn((V _arrowThis1339, int _argc1332, V c_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
MC[] _mc1347 = _mc;
IC[] _ic1346 = _ic;
V k_1340 = default;
V b_1341 = default;
V t_1342 = default;
V ring_1343 = default;
JsStrBuf f_1344 = null;
V s_1345 = default;
k_1340 = GetC(c_1338, "k", ref _ic1346[49]);
b_1341 = InvokeC(c_1338, "p", ref _mc1347[184], ((V)(0D)), ((V)(12.6)), ((V)(0D)));
t_1342 = InvokeC(c_1338, "p", ref _mc1347[185], ((V)(0D)), ((V)(86D)), ((V)(0D)));
ring_1343 = Fn((V _arrowThis1362, int _argc1348, V y_1354, V r_1355, V n_1356, V d_1357, V[] _rest1349) => {
MC[] _mc1367 = _mc;
IC[] _ic1368 = _ic;
V q_1363 = default;
double rx_1364 = 0;
double ry_1365 = 0;
V path_1366 = default;
V rev_1358 = default;
V w_1359 = default;
V h_1360 = default;
V sh_1361 = default;
rev_1358 = (_argc1348 > 4 ? _rest1349[0] : V.Undef);
w_1359 = (_argc1348 > 5 ? _rest1349[1] : V.Undef);
h_1360 = (_argc1348 > 6 ? _rest1349[2] : V.Undef);
sh_1361 = (_argc1348 > 7 ? _rest1349[3] : V.Undef);
q_1363 = InvokeC(c_1338, "p", ref _mc1367[186], ((V)(0D)), y_1354, ((V)(0D)));
rx_1364 = (ToNum(r_1355) * ToNum(k_1340));
ry_1365 = ((ToNum(r_1355) * ToNum(k_1340)) * ToNum(GetC(X_9, "SA", ref _ic1368[50])));
path_1366 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_23, V.Undef, Add(GetI(q_1363, 0), ((V)((Truthy(rev_1358) ? (-rx_1364) : rx_1364)))))).S(" ").V(Call(f1_23, V.Undef, GetI(q_1363, 1))).S("A").V(Call(f1_23, V.Undef, ((V)(rx_1364)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1365)))).S(" 0 1 ").N((Truthy(rev_1358) ? 0D : 1D)).S(" ").V(Call(f1_23, V.Undef, Add(GetI(q_1363, 0), ((V)((Truthy(rev_1358) ? rx_1364 : (-rx_1364))))))).S(" ").V(Call(f1_23, V.Undef, GetI(q_1363, 1))).S("A").V(Call(f1_23, V.Undef, ((V)(rx_1364)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1365)))).S(" 0 1 ").N((Truthy(rev_1358) ? 0D : 1D)).S(" ").V(Call(f1_23, V.Undef, Add(GetI(q_1363, 0), ((V)((Truthy(rev_1358) ? (-rx_1364) : rx_1364)))))).S(" ").V(Call(f1_23, V.Undef, GetI(q_1363, 1))).End()));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_1363, 0)) - rx_1364))))).S(" ").V(Call(f1_23, V.Undef, GetI(q_1363, 1))).S("a").V(Call(f1_23, V.Undef, ((V)(rx_1364)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1365)))).S(" 0 1 0 ").V(Call(f1_23, V.Undef, ((V)((2D * rx_1364))))).S(" 0a").V(Call(f1_23, V.Undef, ((V)(rx_1364)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1365)))).S(" 0 1 0 ").V(Call(f1_23, V.Undef, ((V)(((-2D) * rx_1364))))).S(" 0\" fill=\"none\" stroke=\"#8ff6ff\" stroke-opacity=\"0.35\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1340)))))).S("\"/>").V(InvokeC(Call(rep_48, V.Undef, n_1356, Fn((V _arrowThis1376, int _argc1369, V i_1375, V _a1372, V _a1373, V _a1374, V[] _rest1370) => {
double bg_1377 = 0;
V col_1378 = default;
bg_1377 = H184((((-ToNum(i_1375)) * ToNum(d_1357)) / ToNum(n_1356)));
col_1378 = GetIdx(CASE_52, (ToNum(Add(i_1375, sh_1361)) % ToNum(GetLen(CASE_52))));
return ((V)(JsStrBuf.Begin().S("<g opacity=\"1\"><animateMotion dur=\"").V(d_1357).S("s\" begin=\"").N(bg_1377).S("s\" repeatCount=\"indefinite\" path=\"").V(path_1366).S("\"/><animate attributeName=\"opacity\" values=\"1;1;0.35;0.35;1\" keyTimes=\"0;0.42;0.55;0.92;1\" dur=\"").V(d_1357).S("s\" begin=\"").N(bg_1377).S("s\" repeatCount=\"indefinite\"/>").S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((((-ToNum(w_1359)) / 2D) * ToNum(k_1340)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((((-ToNum(h_1360)) / 2D) * ToNum(k_1340)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_1359) * ToNum(k_1340)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(h_1360) * ToNum(k_1340)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1340)))))).S("\" fill=\"").V(col_1378).S("\" fill-opacity=\"0.75\" stroke=\"#dffcff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1340)))))).S("\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)(((((-ToNum(w_1359)) / 2D) * ToNum(k_1340)) + (1.2 * ToNum(k_1340))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((((ToNum(h_1360) / 2D) * ToNum(k_1340)) - (3.6 * ToNum(k_1340))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(w_1359) - 2.4) * ToNum(k_1340)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1340)))))).S("\" fill=\"#ffffff\" fill-opacity=\"0.7\"/><circle cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((((-ToNum(h_1360)) * 0.12) * ToNum(k_1340)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(w_1359) * 0.22) * ToNum(k_1340)))))).S("\" fill=\"#ffffff\" fill-opacity=\"0.45\"/></g>").End()));
return default;
}, 1, "", true)), "join", ref _mc1367[187], ((V)("")))).End()));
return default;
}, 8, "", true);
f_1344 = JsStrBuf.Local("<defs><linearGradient id=\"p17lb\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0\"/></linearGradient></defs>");
f_1344.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(b_1341, 0)) - (8D * ToNum(k_1340))))))).S(" ").V(Call(f1_23, V.Undef, GetI(b_1341, 1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(t_1342, 0)) - (14D * ToNum(k_1340))))))).S(" ").V(Call(f1_23, V.Undef, GetI(t_1342, 1))).S("H").V(Call(f1_23, V.Undef, Add(GetI(t_1342, 0), ((V)((14D * ToNum(k_1340))))))).S("L").V(Call(f1_23, V.Undef, Add(GetI(b_1341, 0), ((V)((8D * ToNum(k_1340))))))).S(" ").V(Call(f1_23, V.Undef, GetI(b_1341, 1))).S("Z\" fill=\"url(#p17lb)\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.75;0.95;0.6")), ((V)(2.6)))).S("</path>");
f_1344.V(Add(Call(ring_1343, V.Undef, ((V)(34D)), ((V)(24D)), ((V)(8D)), ((V)(12D)), ((V)(0D)), ((V)(8D)), ((V)(11D)), ((V)(0D))), Call(ring_1343, V.Undef, ((V)(60D)), ((V)(18D)), ((V)(6D)), ((V)(9D)), ((V)(1D)), ((V)(7D)), ((V)(9.6)), ((V)(3D)))));
s_1345 = InvokeC(c_1338, "p", ref _mc1347[188], ((V)(0D)), ((V)(80D)), ((V)(0D)));
f_1344.S("<g transform=\"translate(").V(Call(P2_49, V.Undef, s_1345)).S(")\"><g>").S("<animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;0.15 1;1 1\" dur=\"3s\" repeatCount=\"indefinite\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1340)))))).S("\" fill=\"#8ff6ff\" fill-opacity=\"0.3\" stroke=\"#dffcff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1340)))))).S("\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1340)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-2.6) * ToNum(k_1340)))))).S("L").V(Call(f1_23, V.Undef, ((V)((2.8 * ToNum(k_1340)))))).S(" 0L").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1340)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_1340)))))).S("Z\" fill=\"#ffffff\"/></g></g>");
return Lit(ref _sh[220], _ln[220], ((V)(f_1344.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic62[51]);
SetC(N_24, "candy17", Fn((V _arrowThis1386, int _argc1379, V S_1385, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
return Lit(ref _sh[234], _ln[234], ((V)(62D)), ((V)(40D)), ((V)(1D)), Fn((V _arrowThis1393, int _argc1387, V _a1389, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
MC[] _mc1398 = _mc;
V o_1394 = default;
V CC_1395 = default;
double gx_1396 = 0;
double gz_1397 = 0;
o_1394 = Arr();
CC_1395 = Arr(((V)("#d9363b")), ((V)("#f2c94c")), ((V)("#3f7fc8")), ((V)("#4f9a4a")), ((V)("#ff9d4a")), ((V)("#8a55c8")), ((V)("#ff7fb0")));
InvokeC(o_1394, "push", ref _mc1398[189], Call(box_12, V.Undef, ((V)((-10D))), ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(8D)), ((V)(18D)), ((V)("#d9363b")), Call(PL_45, V.Undef, Lit(ref _sh[222], _ln[222], ((V)(1.2))))), Call(box_12, V.Undef, ((V)((-10D))), ((V)(7.6)), ((V)(0D)), ((V)(26D)), ((V)(0.6)), ((V)(16D)), ((V)("#7a1a1e")), Lit(ref _sh[223], _ln[223], ((V)(0.8)), ((V)(1D)))), Call(slabX_16, V.Undef, ((V)((-10D))), ((V)(3D)), ((V)(9.05)), ((V)(24D)), ((V)(2D)), ((V)(0.2)), ((V)("#f2c94c")), Lit(ref _sh[224], _ln[224], ((V)(0D)), ((V)(1D)))));
InvokeC(Call(tiltAll_30, V.Undef, Arr(Call(slab_15, V.Undef, ((V)((-10D))), ((V)(8D)), ((V)((-9D))), ((V)(28D)), ((V)(13D)), ((V)(0.8)), ((V)("#f2c94c")), Call(PL_45, V.Undef, Lit(ref _sh[225], _ln[225], ((V)(1D))))), Call(slab_15, V.Undef, ((V)((-10D))), ((V)(10D)), ((V)((-8.55))), ((V)(22D)), ((V)(9D)), ((V)(0.2)), ((V)("#d9363b")), Lit(ref _sh[226], _ln[226], ((V)(2D)), ((V)(1D))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.4))), Arr(((V)((-10D))), ((V)(8D)), ((V)((-9D))))), "forEach", ref _mc1398[191], Fn((V _arrowThis1406, int _argc1399, V s_1405, V _a1402, V _a1403, V _a1404, V[] _rest1400) => {
MC[] _mc1407 = _mc;
return PushC(o_1394, ref _mc1407[190], s_1405);
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(16D)), Fn((V _arrowThis1415, int _argc1408, V i_1414, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
MC[] _mc1416 = _mc;
return PushC(o_1394, ref _mc1416[192], Call(ball_14, V.Undef, ((V)((((-20D) + ((ToNum(i_1414) % 6D) * 4D)) + ((System.Math.Floor((ToNum(i_1414) / 6D)) % 2D) * 2D)))), ((V)(7.2)), ((V)(((-5D) + (System.Math.Floor((ToNum(i_1414) / 6D)) * 4.6)))), ((V)(1.9)), GetIdx(CC_1395, (ToNum(i_1414) % ToNum(GetLen(CC_1395)))), Lit(ref _sh[227], _ln[227], ((V)(0.6)), ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(8D)), ((V)(12D))), Arr(((V)(11D)), ((V)(7D))), Arr(((V)(4D)), ((V)(16D))), Arr(((V)((-24D))), ((V)(13D)))), "forEach", ref _mc1398[194], Fn((V _arrowThis1429, int _argc1417, V _a1419, V i_1423, V _a1421, V _a1422, V[] _rest1418) => {
MC[] _mc1430 = _mc;
V x_1426 = default;
V z_1428 = default;
{ V _t1424 = ListOf(_a1419);
{ V _t1425 = GetIdx(_t1424, 0D);
x_1426 = _t1425; }
{ V _t1427 = GetIdx(_t1424, 1D);
z_1428 = _t1427; }
}
return PushC(o_1394, ref _mc1430[193], Call(ball_14, V.Undef, x_1426, ((V)(0D)), z_1428, ((V)(1.9)), GetIdx(CC_1395, (ToNum(Add(i_1423, ((V)(2D)))) % ToNum(GetLen(CC_1395)))), Lit(ref _sh[228], _ln[228], ((V)(0.6)), ((V)(3D)), ((V)(8D)))));
}, 2, "", true));
gx_1396 = 20D;
gz_1397 = 8D;
InvokeC(o_1394, "push", ref _mc1398[195], Call(slab_15, V.Undef, ((V)(gx_1396)), ((V)(2.2)), ((V)(gz_1397)), ((V)(20D)), ((V)(7D)), ((V)(0.8)), ((V)("#f5f2ea")), Call(PL_45, V.Undef, Lit(ref _sh[229], _ln[229], ((V)(1.6))))), Call(slab_15, V.Undef, ((V)((gx_1396 - 5D))), ((V)(3.4)), ((V)((gz_1397 + 0.5))), ((V)(7D)), ((V)(4.6)), ((V)(0.3)), ((V)("#ff4a5a")), Lit(ref _sh[230], _ln[230], ((V)(1.4)), ((V)(0.85)), ((V)(1D)), ((V)(1D)))), Call(slab_15, V.Undef, ((V)((gx_1396 + 5D))), ((V)(3.4)), ((V)((gz_1397 + 0.5))), ((V)(7D)), ((V)(4.6)), ((V)(0.3)), ((V)("#3fd0ff")), Lit(ref _sh[231], _ln[231], ((V)(1.4)), ((V)(0.85)), ((V)(1D)), ((V)(1D)))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1398[197], Fn((V _arrowThis1438, int _argc1431, V sg_1437, V _a1434, V _a1435, V _a1436, V[] _rest1432) => {
MC[] _mc1439 = _mc;
return PushC(o_1394, ref _mc1439[196], Call(tilt_29, V.Undef, Call(box_12, V.Undef, ((V)((gx_1396 + (ToNum(sg_1437) * 9.6)))), ((V)(0D)), ((V)((gz_1397 - 8D))), ((V)(0.8)), ((V)(3.4)), ((V)(16D)), ((V)("#f5f2ea")), Call(PL_45, V.Undef, Lit(ref _sh[232], _ln[232], ((V)(0.4))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.05)), Arr(((V)(gx_1396)), ((V)(0D)), ((V)(gz_1397)))));
}, 1, "", true));
return o_1394;
return default;
}, 0, "build", true), Fn((V _arrowThis1447, int _argc1440, V c_1446, V _a1443, V _a1444, V _a1445, V[] _rest1441) => {
MC[] _mc1458 = _mc;
IC[] _ic1448 = _ic;
return Lit(ref _sh[233], _ln[233], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_35, V.Undef, GetC(c_1446, "p", ref _ic1448[52]), InvokeC(Call(Call(rotF_31, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.4)))), V.Undef, Arr(((V)(0D)), ((V)(6.2)), ((V)(0.9)))), "map", ref _mc1458[198], Fn((V _arrowThis1457, int _argc1449, V v_1455, V i_1456, V _a1453, V _a1454, V[] _rest1450) => {
return Add(v_1455, GetK(Arr(((V)((-10D))), ((V)(8D)), ((V)((-9D)))), i_1456));
}, 2, "", true)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Call(Call(rotF_31, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.4)))), V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))))).S("\"><text x=\"0\" y=\"1.4\" text-anchor=\"middle\" ").V(FONT_40).S(" font-size=\"4\" fill=\"#ffffff\" stroke=\"#7a1a1e\" stroke-width=\"0.3\" paint-order=\"stroke\">CANDY</text></g>").End())));
}, 1, "fx", true));
}, 1, "", true), ref _ic62[53]);
SetC(N_24, "pop17", Fn((V _arrowThis1466, int _argc1459, V S_1465, V _a1462, V _a1463, V _a1464, V[] _rest1460) => {
return Lit(ref _sh[241], _ln[241], ((V)(56D)), ((V)(46D)), ((V)(1D)), Fn((V _arrowThis1473, int _argc1467, V _a1469, V _a1470, V _a1471, V _a1472, V[] _rest1468) => {
MC[] _mc1477 = _mc;
V o_1474 = default;
V RED_1475 = default;
V R_1476 = default;
o_1474 = Arr();
RED_1475 = ((V)("#d9363b"));
R_1476 = Call(R0_51, V.Undef, ((V)("pop")));
PushC(o_1474, ref _mc1477[199], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(24D)), ((V)("#fbf6ec")), Call(PL_45, V.Undef, Lit(ref _sh[235], _ln[235], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(24D)), ((V)(0D)), ((V)(1D)))), ((V)(15D))))));
PushC(o_1474, ref _mc1477[200], Call(arcW_17, V.Undef, ((V)(0D)), ((V)(23D)), ((V)(0D)), ((V)(12.6)), ((V)(12.6)), ((V)(1.6)), ((V)(1.8)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#ffffff")), Call(PL_45, V.Undef, Lit(ref _sh[236], _ln[236], ((V)(22D))))));
Call(rep_48, V.Undef, ((V)(30D)), Fn((V _arrowThis1485, int _argc1478, V i_1484, V _a1481, V _a1482, V _a1483, V[] _rest1479) => {
MC[] _mc1498 = _mc;
double a_1486 = 0;
double rr_1487 = 0;
double h_1488 = 0;
a_1486 = ((ToNum(Call(R_1476, V.Undef)) * 2D) * PI_25);
rr_1487 = (System.Math.Sqrt(ToNum(Call(R_1476, V.Undef))) * 11D);
h_1488 = ((24D + ((1D - ((rr_1487 / 11D) * (rr_1487 / 11D))) * 9D)) + (ToNum(Call(R_1476, V.Undef)) * 2D));
InvokeC(Call(kern_36, V.Undef, ((V)((FdLibm.Cos(a_1486) * rr_1487))), ((V)((h_1488 - 2D))), ((V)((FdLibm.Sin(a_1486) * rr_1487))), ((V)(2.3)), i_1484), "forEach", ref _mc1498[202], Fn((V _arrowThis1496, int _argc1489, V s_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
MC[] _mc1497 = _mc;
return PushC(o_1474, ref _mc1497[201], s_1495);
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(4D)), Fn((V _arrowThis1506, int _argc1499, V i_1505, V _a1502, V _a1503, V _a1504, V[] _rest1500) => {
MC[] _mc1507 = _mc;
return PushC(o_1474, ref _mc1507[203], Call(ball_14, V.Undef, ((V)(((ToNum(Call(R_1476, V.Undef)) - 0.5) * 10D))), ((V)((30D + (ToNum(Call(R_1476, V.Undef)) * 4D)))), ((V)(((ToNum(Call(R_1476, V.Undef)) - 0.2) * 8D))), ((V)(1.2)), ((V)("#ffd34a")), Lit(ref _sh[237], _ln[237], ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(16D)), ((V)(0D)), ((V)(12D))), Arr(((V)((-15D))), ((V)(0D)), ((V)(14D))), Arr(((V)(19D)), ((V)(0D)), ((V)((-2D))))), "forEach", ref _mc1477[206], Fn((V _arrowThis1522, int _argc1508, V _a1510, V i_1514, V _a1512, V _a1513, V[] _rest1509) => {
MC[] _mc1532 = _mc;
V x_1517 = default;
V y_1519 = default;
V z_1521 = default;
{ V _t1515 = ListOf(_a1510);
{ V _t1516 = GetIdx(_t1515, 0D);
x_1517 = _t1516; }
{ V _t1518 = GetIdx(_t1515, 1D);
y_1519 = _t1518; }
{ V _t1520 = GetIdx(_t1515, 2D);
z_1521 = _t1520; }
}
return InvokeC(Call(kern_36, V.Undef, x_1517, y_1519, z_1521, ((V)(2D)), i_1514), "forEach", ref _mc1532[205], Fn((V _arrowThis1530, int _argc1523, V s_1529, V _a1526, V _a1527, V _a1528, V[] _rest1524) => {
MC[] _mc1531 = _mc;
return PushC(o_1474, ref _mc1531[204], s_1529);
}, 1, "", true));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(18D)), ((V)(12D)), ((V)(0.4)), ((V)("#f2932c"))), Arr(((V)(24D)), ((V)(4D)), ((V)((-0.3))), ((V)("#ffd66b")))), "forEach", ref _mc1477[208], Fn((V _arrowThis1548, int _argc1533, V _a1535, V _a1536, V _a1537, V _a1538, V[] _rest1534) => {
MC[] _mc1549 = _mc;
V x_1541 = default;
V z_1543 = default;
V yw_1545 = default;
V col_1547 = default;
{ V _t1539 = ListOf(_a1535);
{ V _t1540 = GetIdx(_t1539, 0D);
x_1541 = _t1540; }
{ V _t1542 = GetIdx(_t1539, 1D);
z_1543 = _t1542; }
{ V _t1544 = GetIdx(_t1539, 2D);
yw_1545 = _t1544; }
{ V _t1546 = GetIdx(_t1539, 3D);
col_1547 = _t1546; }
}
return InvokeC(o_1474, "push", ref _mc1549[207], Call(box_12, V.Undef, x_1541, ((V)(0D)), z_1543, ((V)(15D)), ((V)(0.6)), ((V)(7D)), col_1547, Call(PL_45, V.Undef, Lit(ref _sh[238], _ln[238], yw_1545, ((V)(0.6))))), Call(box_12, V.Undef, ((V)((ToNum(x_1541) - (4.4 * FdLibm.Cos(ToNum(yw_1545)))))), ((V)(0.6)), ((V)((ToNum(z_1543) - (4.4 * FdLibm.Sin(ToNum(yw_1545)))))), ((V)(0.4)), ((V)(0.15)), ((V)(6.4)), ((V)("#ffffff")), Lit(ref _sh[239], _ln[239], yw_1545, ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
return o_1474;
return default;
}, 0, "build", true), Fn((V _arrowThis1557, int _argc1550, V c_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
MC[] _mc1608 = _mc;
IC[] _ic1575 = _ic;
V k_1558 = default;
V rA_1559 = default;
V P_1560 = default;
V fac_1561 = default;
double Y0_1562 = 0;
double Y1_1563 = 0;
double st_1564 = 0;
V vis_1565 = default;
V xs_1566 = default;
V x0_1567 = default;
V x1_1568 = default;
V U_1569 = default;
V band_1570 = default;
V inV_1571 = default;
JsStrBuf red_1572 = null;
V hl_1573 = default;
JsStrBuf f_1574 = null;
k_1558 = GetC(c_1556, "k", ref _ic1575[54]);
rA_1559 = Fn((V _arrowThis1583, int _argc1576, V y_1582, V _a1579, V _a1580, V _a1581, V[] _rest1577) => {
return ((V)(((12D * (0.8 + ((0.2 * ToNum(y_1582)) / 24D))) + 0.15)));
}, 1, "", true);
P_1560 = Fn((V _arrowThis1593, int _argc1584, V t_1590, V y_1591, V dr_1592, V _a1589, V[] _rest1585) => {
MC[] _mc1597 = _mc;
V r_1594 = default;
r_1594 = Add(((V)(H1595(ToNum(y_1591)))), (dr_1592 is var _t1596 && Truthy(_t1596) ? _t1596 : ((V)(0D))));
return InvokeC(c_1556, "p", ref _mc1597[209], ((V)((FdLibm.Cos(ToNum(t_1590)) * ToNum(r_1594)))), y_1591, ((V)((FdLibm.Sin(ToNum(t_1590)) * ToNum(r_1594)))));
return default;
}, 3, "", true);
fac_1561 = Fn((V _arrowThis1605, int _argc1598, V t_1604, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
return (((ToNum(CallT(P_1560, V.Undef, t_1604, ((V)(12D)), ((V)(2D))).Get(1)) - ToNum(CallT(P_1560, V.Undef, t_1604, ((V)(12D))).Get(1))) > (0.02 * ToNum(k_1558))) ? V.True : V.False);
}, 1, "", true);
Y0_1562 = 0.7;
Y1_1563 = 22.9;
st_1564 = (PI_25 / 96D);
vis_1565 = Arr();
{
double t_1606 = 0;
t_1606 = 0D;
while (true) {
if (!((t_1606 < (2D * PI_25)))) break;
if (Truthy(Call(fac_1561, V.Undef, ((V)(t_1606))))) {
PushC(vis_1565, ref _mc1608[210], ((V)(t_1606)));
}
t_1606 = (t_1606 + st_1564);
}
}
if (!(Truthy(GetLen(vis_1565)))) {
return NewObj(0).V;
}
xs_1566 = InvokeC(vis_1565, "map", ref _mc1608[211], Fn((V _arrowThis1616, int _argc1609, V t_1615, V _a1612, V _a1613, V _a1614, V[] _rest1610) => {
return CallT(P_1560, V.Undef, t_1615, ((V)(12D))).Get(0);
}, 1, "", true));
x0_1567 = InvokeSpread(GV("Math", ref _ic1575[55]), "min", new ArrBuilder().Spread(xs_1566).V);
x1_1568 = InvokeSpread(GV("Math", ref _ic1575[56]), "max", new ArrBuilder().Spread(xs_1566).V);
U_1569 = Fn((V _arrowThis1624, int _argc1617, V t_1623, V _a1620, V _a1621, V _a1622, V[] _rest1618) => {
return ((V)(((ToNum(CallT(P_1560, V.Undef, t_1623, ((V)(12D))).Get(0)) - ToNum(x0_1567)) / Max(0.001, (ToNum(x1_1568) - ToNum(x0_1567))))));
}, 1, "", true);
band_1570 = Fn((V _arrowThis1632, int _argc1625, V ts_1631, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
MC[] _mc1641 = _mc;
return ((V)((LtN(GetLen(ts_1631), 2D) ? "" : JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(ts_1631, "map", ref _mc1641[212], Fn((V _arrowThis1640, int _argc1633, V t_1639, V _a1636, V _a1637, V _a1638, V[] _rest1634) => {
return Call(P2_49, V.Undef, Call(P_1560, V.Undef, t_1639, ((V)(Y0_1562))));
}, 1, "", true)), "join", ref _mc1641[213], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(ts_1631, "slice", ref _mc1641[214]), "reverse", ref _mc1641[215]), "map", ref _mc1641[216], Fn((V _arrowThis1649, int _argc1642, V t_1648, V _a1645, V _a1646, V _a1647, V[] _rest1643) => {
return Call(P2_49, V.Undef, Call(P_1560, V.Undef, t_1648, ((V)(Y1_1563))));
}, 1, "", true)), "join", ref _mc1641[217], ((V)("L")))).S("Z").End())));
}, 1, "", true);
inV_1571 = Fn((V _arrowThis1658, int _argc1650, V a_1656, V b_1657, V _a1654, V _a1655, V[] _rest1651) => {
MC[] _mc1663 = _mc;
V r_1659 = default;
r_1659 = Arr();
{
V t_1660 = default;
t_1660 = a_1656;
while (true) {
if (!(Le(t_1660, Add(b_1657, ((V)(0.000001)))))) break;
double tt_1662 = 0;
tt_1662 = (((ToNum(t_1660) % (2D * PI_25)) + (2D * PI_25)) % (2D * PI_25));
if (Truthy(Call(fac_1561, V.Undef, ((V)(tt_1662))))) {
PushC(r_1659, ref _mc1663[218], t_1660);
}
t_1660 = Add(t_1660, ((V)((st_1564 / 2D))));
}
}
return r_1659;
return default;
}, 2, "", true);
red_1572 = new JsStrBuf("");
Call(rep_48, V.Undef, ((V)(8D)), Fn((V _arrowThis1671, int _argc1664, V s_1670, V _a1667, V _a1668, V _a1669, V[] _rest1665) => {
double a_1672 = 0;
a_1672 = ((PI_25 / 16D) + ((ToNum(s_1670) * PI_25) / 4D));
red_1572.V(Call(band_1570, V.Undef, Call(inV_1571, V.Undef, ((V)(a_1672)), ((V)((a_1672 + (PI_25 / 8D)))))));
return default;
}, 1, "", true));
hl_1573 = Call(band_1570, V.Undef, InvokeC(InvokeC(vis_1565, "filter", ref _mc1608[219], Fn((V _arrowThis1689, int _argc1682, V t_1688, V _a1685, V _a1686, V _a1687, V[] _rest1683) => {
V u_1690 = default;
u_1690 = Call(U_1569, V.Undef, t_1688);
return ((GtN(u_1690, 0.2) && LtN(u_1690, 0.3)) ? V.True : V.False);
return default;
}, 1, "", true)), "sort", ref _mc1608[220], Fn((V _arrowThis1681, int _argc1673, V a_1679, V b_1680, V _a1677, V _a1678, V[] _rest1674) => {
return ((V)((ToNum(a_1679) - ToNum(b_1680))));
}, 2, "", true)));
f_1574 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs><linearGradient id=\"p17pk\" gradientUnits=\"userSpaceOnUse\" x1=\"").V(Call(f1_23, V.Undef, x0_1567)).S("\" y1=\"0\" x2=\"").V(Call(f1_23, V.Undef, x1_1568)).S("\" y2=\"0\"><stop offset=\"0\" stop-color=\"#f0574c\"/><stop offset=\"0.3\" stop-color=\"#e2403b\"/><stop offset=\"0.75\" stop-color=\"#c62a2d\"/><stop offset=\"1\" stop-color=\"#9c1d24\"/></linearGradient></defs>").End());
f_1574.S("<path d=\"").S(red_1572.Str).S("\" fill=\"url(#p17pk)\"/>").S((Truthy(hl_1573) ? JsStrBuf.Begin().S("<path d=\"").V(hl_1573).S("\" fill=\"#ffffff\" opacity=\"0.22\"/>").End() : ""));
if (Truthy(Call(fac_1561, V.Undef, ((V)((PI_25 / 2D)))))) {
V ts_1691 = default;
ts_1691 = Arr();
{
double t_1692 = 0;
t_1692 = ((PI_25 / 2D) - 0.44);
while (true) {
if (!((t_1692 <= ((PI_25 / 2D) + 0.44)))) break;
PushC(ts_1691, ref _mc1608[221], ((V)(t_1692)));
t_1692 = (t_1692 + 0.04);
}
}
f_1574.S("<path d=\"M").V(InvokeC(InvokeC(ts_1691, "map", ref _mc1608[222], Fn((V _arrowThis1701, int _argc1694, V t_1700, V _a1697, V _a1698, V _a1699, V[] _rest1695) => {
return Call(P2_49, V.Undef, Call(P_1560, V.Undef, t_1700, ((V)(9.4)), ((V)(0.1))));
}, 1, "", true)), "join", ref _mc1608[223], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(ts_1691, "slice", ref _mc1608[224]), "reverse", ref _mc1608[225]), "map", ref _mc1608[226], Fn((V _arrowThis1709, int _argc1702, V t_1708, V _a1705, V _a1706, V _a1707, V[] _rest1703) => {
return Call(P2_49, V.Undef, Call(P_1560, V.Undef, t_1708, ((V)(17.4)), ((V)(0.1))));
}, 1, "", true)), "join", ref _mc1608[227], ((V)("L")))).S("Z\" fill=\"#ffd23f\" stroke=\"#c8202a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1558)))))).S("\" stroke-linejoin=\"round\"/>").S("<g transform=\"").V(Call(frame_35, V.Undef, GetC(c_1556, "p", ref _ic1575[57]), Arr(((V)(0D)), ((V)(13.4)), ((V)((H1595(13.4) + 0.3)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\"><text x=\"0\" y=\"1.3\" text-anchor=\"middle\" ").V(FONT_40).S(" font-size=\"3.6\" fill=\"#c8202a\">POP</text></g>");
}
return Lit(ref _sh[240], _ln[240], ((V)(f_1574.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic62[58]);
slTilt_56 = Call(rotF_31, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.22))));
SLP_57 = Arr(((V)((-6D))), ((V)(0D)), ((V)(0D)));
slAt_58 = Fn((V _arrowThis1717, int _argc1710, V v_1716, V _a1713, V _a1714, V _a1715, V[] _rest1711) => {
MC[] _mc1727 = _mc;
return InvokeC(Call(slTilt_56, V.Undef, v_1716), "map", ref _mc1727[228], Fn((V _arrowThis1726, int _argc1718, V a_1724, V i_1725, V _a1722, V _a1723, V[] _rest1719) => {
return Add(a_1724, GetK(SLP_57, i_1725));
}, 2, "", true));
}, 1, "", true);
SetC(N_24, "director17", Fn((V _arrowThis1735, int _argc1728, V S_1734, V _a1731, V _a1732, V _a1733, V[] _rest1729) => {
return Lit(ref _sh[254], _ln[254], ((V)(70D)), ((V)(40D)), ((V)(1D)), Fn((V _arrowThis1742, int _argc1736, V _a1738, V _a1739, V _a1740, V _a1741, V[] _rest1737) => {
MC[] _mc1746 = _mc;
V o_1743 = default;
V RED_1744 = default;
V mg_1745 = default;
o_1743 = Arr();
RED_1744 = ((V)("#d9363b"));
PushC(o_1743, ref _mc1746[229], Call(box_12, V.Undef, ((V)((-6D))), ((V)(0D)), ((V)(4D)), ((V)(22D)), ((V)(2D)), ((V)(12D)), ((V)("#4a3a2a")), Call(W__41, V.Undef, Lit(ref _sh[242], _ln[242], ((V)(1D))))));
InvokeC(Call(tiltAll_30, V.Undef, Arr(Call(slab_15, V.Undef, ((V)((-6D))), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(21D)), ((V)(2D)), ((V)("#1d1d21")), Call(PL_45, V.Undef, Lit(ref _sh[243], _ln[243], ((V)(1.2))))), Call(slab_15, V.Undef, ((V)((-6D))), ((V)(19.2)), ((V)(0D)), ((V)(30D)), ((V)(2.6)), ((V)(2.2)), ((V)("#f4f4f4")), Call(PL_45, V.Undef, Lit(ref _sh[244], _ln[244], ((V)(0.6)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.22))), SLP_57), "forEach", ref _mc1746[231], Fn((V _arrowThis1754, int _argc1747, V s_1753, V _a1750, V _a1751, V _a1752, V[] _rest1748) => {
MC[] _mc1755 = _mc;
return PushC(o_1743, ref _mc1755[230], s_1753);
}, 1, "", true));
mg_1745 = Arr(Call(solid_11, V.Undef, Call(PL_45, V.Undef, Lit(ref _sh[245], _ln[245], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(7D))), ((V)(2.6)), ((V)(2.6)), ((V)(16D)), Arr(Arr(((V)(12D)), ((V)(0D)), ((V)(1D))), Arr(((V)(16D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(30D)), ((V)(0D)), ((V)(2.5))), Arr(((V)(31D)), ((V)(0D)), ((V)(2.7)))), RED_1744))), Call(solid_11, V.Undef, Call(PL_45, V.Undef, Lit(ref _sh[246], _ln[246], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(7D))), ((V)(7.4)), ((V)(7.4)), ((V)(18D)), Arr(Arr(((V)(30.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(32.2)), ((V)(0D)), ((V)(1D)))), ((V)("#ffffff"))))), Call(solid_11, V.Undef, Call(PL_45, V.Undef, Lit(ref _sh[247], _ln[247], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(7D))), ((V)(2.2)), ((V)(2.2)), ((V)(12D)), Arr(Arr(((V)(8D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D)))), ((V)("#26272b"))))), Call(box_12, V.Undef, ((V)(19D)), ((V)(0.8)), ((V)(0D)), ((V)(3D)), ((V)(4.4)), ((V)(2.4)), ((V)("#26272b")), Call(PL_45, V.Undef, Lit(ref _sh[248], _ln[248], ((V)(0.8))))), Call(solid_11, V.Undef, Call(PL_45, V.Undef, Lit(ref _sh[249], _ln[249], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(7D))), ((V)(6.2)), ((V)(6.2)), ((V)(18D)), Arr(Arr(((V)(32.3)), ((V)(0D)), ((V)(1D))), Arr(((V)(32.5)), ((V)(0D)), ((V)(1D)))), ((V)("#3a3b40")), ((V)(1D))))));
InvokeC(Call(tiltAll_30, V.Undef, mg_1745, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)((-0.5))), Arr(((V)(20D)), ((V)(0D)), ((V)(0D)))), "forEach", ref _mc1746[233], Fn((V _arrowThis1763, int _argc1756, V s_1762, V _a1759, V _a1760, V _a1761, V[] _rest1757) => {
MC[] _mc1772 = _mc;
return PushC(o_1743, ref _mc1772[232], Call(xf_28, V.Undef, s_1762, Fn((V _arrowThis1771, int _argc1764, V v_1770, V _a1767, V _a1768, V _a1769, V[] _rest1765) => {
return v_1770;
}, 1, "", true), V.Null, Arr(((V)((-2D))), ((V)(0D)), ((V)(12D)))));
}, 1, "", true));
return o_1743;
return default;
}, 0, "build", true), Arr(Lit(ref _sh[252], _ln[252], Fn((V _arrowThis1779, int _argc1773, V _a1775, V _a1776, V _a1777, V _a1778, V[] _rest1774) => {
V L_1780 = default;
L_1780 = Arr(Call(box_12, V.Undef, ((V)((-6D))), ((V)(21.8)), ((V)(0D)), ((V)(30D)), ((V)(3.4)), ((V)(2.2)), ((V)("#1d1d21")), Call(PL_45, V.Undef, Lit(ref _sh[250], _ln[250], ((V)(0.6))))));
Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1788, int _argc1781, V i_1787, V _a1784, V _a1785, V _a1786, V[] _rest1782) => {
MC[] _mc1789 = _mc;
return PushC(L_1780, ref _mc1789[234], Call(tilt_29, V.Undef, Call(box_12, V.Undef, ((V)(((-17D) + (ToNum(i_1787) * 5.6)))), ((V)(22D)), ((V)(1.15)), ((V)(2.6)), ((V)(3D)), ((V)(0.2)), ((V)("#f4f4f4")), Lit(ref _sh[251], _ln[251], ((V)(0D)), ((V)(1D)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.6)), Arr(((V)(((-17D) + (ToNum(i_1787) * 5.6)))), ((V)(23.5)), ((V)(1.15)))));
}, 1, "", true));
return Call(tiltAll_30, V.Undef, L_1780, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.22))), SLP_57);
return default;
}, 0, "build", true), Fn((V _arrowThis1798, int _argc1790, V p_1796, V s_1797, V _a1794, V _a1795, V[] _rest1791) => {
Tup h_1799 = default;
V q_1800 = default;
h_1799 = CallT(slAt_58, V.Undef, Arr(((V)((-20.6))), ((V)(21.8)), ((V)(0D))));
q_1800 = Call(p_1796, V.Undef, h_1799.Get(0), h_1799.Get(1), h_1799.Get(2));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_49, V.Undef, q_1800)).S(")\"><g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;-24;-24;0;0\" keyTimes=\"0;0.18;0.62;0.68;1\" dur=\"2.8s\" calcMode=\"spline\" keySplines=\"0.3 0 0.4 1;0 0 1 1;0.7 0 1 1;0 0 1 1\" repeatCount=\"indefinite\"/><g transform=\"translate(").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetI(q_1800, 0))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetI(q_1800, 1))))))).S(")\">").V(s_1797).S("</g></g></g>").End()));
return default;
}, 2, "wrap", true))), Fn((V _arrowThis1808, int _argc1801, V c_1807, V _a1804, V _a1805, V _a1806, V[] _rest1802) => {
MC[] _mc1816 = _mc;
IC[] _ic1815 = _ic;
V O_1809 = default;
V M_1810 = default;
Tup h_1811 = default;
V q_1812 = default;
V k_1813 = default;
V pop_1814 = default;
O_1809 = Call(slAt_58, V.Undef, Arr(((V)((-6D))), ((V)(14D)), ((V)(1.15))));
M_1810 = Call(frame_35, V.Undef, GetC(c_1807, "p", ref _ic1815[59]), O_1809, Call(slTilt_56, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))), Call(slTilt_56, V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))));
h_1811 = CallT(slAt_58, V.Undef, Arr(((V)((-6D))), ((V)(24D)), ((V)(1.4))));
q_1812 = InvokeC(c_1807, "p", ref _mc1816[235], h_1811.Get(0), h_1811.Get(1), h_1811.Get(2));
k_1813 = GetC(c_1807, "k", ref _ic1815[60]);
pop_1814 = InvokeC(Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1824, int _argc1817, V i_1823, V _a1820, V _a1821, V _a1822, V[] _rest1818) => {
double a_1825 = 0;
a_1825 = ((-PI_25) * (0.15 + (ToNum(i_1823) * 0.17)));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_23, V.Undef, Add(GetI(q_1812, 0), ((V)(((FdLibm.Cos(a_1825) * 18D) * ToNum(k_1813))))))).S(" ").V(Call(f1_23, V.Undef, Add(GetI(q_1812, 1), ((V)(((FdLibm.Sin(a_1825) * 9D) * ToNum(k_1813))))))).S("l").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Cos(a_1825) * 4D) * ToNum(k_1813)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Sin(a_1825) * 4D) * ToNum(k_1813)))))).S("\" stroke=\"#ffd23f\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1813)))))).S("\" stroke-linecap=\"round\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0;1;0;0\" keyTimes=\"0;0.67;0.7;0.82;1\" dur=\"2.8s\" repeatCount=\"indefinite\"/></path>").End()));
return default;
}, 1, "", true)), "join", ref _mc1816[236], ((V)("")));
return Lit(ref _sh[253], _ln[253], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_1810).S("\" fill=\"none\" stroke=\"#f4f4f4\" stroke-width=\"0.35\" stroke-linecap=\"round\"><path d=\"M-13 -5H13M-13 1H13M0 -5V7\"/><text x=\"-12\" y=\"-1.4\" ").V(FONT_40).S(" font-size=\"2.6\" fill=\"#f4f4f4\" stroke=\"none\">SCENE 1</text><text x=\"1.4\" y=\"-1.4\" ").V(FONT_40).S(" font-size=\"2.6\" fill=\"#f4f4f4\" stroke=\"none\">TAKE 3</text><text x=\"-12\" y=\"5\" ").V(FONT_40).S(" font-size=\"2.4\" fill=\"#f4f4f4\" stroke=\"none\">SQUISH</text><text x=\"1.4\" y=\"5\" ").V(FONT_40).S(" font-size=\"2.4\" fill=\"#f4f4f4\" stroke=\"none\">MOVIE</text></g>").V(pop_1814).End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic62[61]);
TX_59 = (-8D);
STY_60 = 46D;
SetC(N_24, "trophy17", Fn((V _arrowThis1833, int _argc1826, V S_1832, V _a1829, V _a1830, V _a1831, V[] _rest1827) => {
return Lit(ref _sh[275], _ln[275], ((V)(58D)), ((V)(40D)), ((V)(1D)), Fn((V _arrowThis1840, int _argc1834, V _a1836, V _a1837, V _a1838, V _a1839, V[] _rest1835) => {
MC[] _mc1849 = _mc;
V o_1841 = default;
V BLK_1842 = default;
V GD_1843 = default;
V GL_1844 = default;
V GLS_1845 = default;
V AMB_1846 = default;
double DX_1847 = 0;
double DZ_1848 = 0;
o_1841 = Arr();
BLK_1842 = ((V)("#24202a"));
GD_1843 = Call(shade_21, V.Undef, GOLD_26, ((V)(0.8)));
GL_1844 = Call(shade_21, V.Undef, GOLD_26, ((V)(1.16)));
GLS_1845 = ((V)("#e6f4fb"));
AMB_1846 = ((V)("#c26a1e"));
InvokeC(o_1841, "push", ref _mc1849[237], Call(box_12, V.Undef, ((V)(TX_59)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(5D)), ((V)(18D)), BLK_1842, Lit(ref _sh[255], _ln[255], ((V)(1.6)), ((V)(1D)), ((V)("cer")))), Call(box_12, V.Undef, ((V)(TX_59)), ((V)(5D)), ((V)(0D)), ((V)(15D)), ((V)(4D)), ((V)(13D)), BLK_1842, Lit(ref _sh[256], _ln[256], ((V)(1.4)), ((V)(0.8)), ((V)("cer")))), Call(box_12, V.Undef, ((V)(TX_59)), ((V)(1.2)), ((V)(9.05)), ((V)(12D)), ((V)(2.6)), ((V)(0.4)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[257], _ln[257], ((V)(0.5)), ((V)(1D))))));
InvokeC(o_1841, "push", ref _mc1849[238], Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(9D)), ((V)(0D)), ((V)(5.4)), ((V)(2D)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[258], _ln[258], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.9)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.62))))))), Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(10.8)), ((V)(0D)), ((V)(1.7)), ((V)(5D)), GD_1843, Call(M__42, V.Undef, Lit(ref _sh[259], _ln[259], ((V)(12D))))), Call(ball_14, V.Undef, ((V)(TX_59)), ((V)(12.2)), ((V)(0D)), ((V)(2.6)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[260], _ln[260], ((V)(4D)), ((V)(12D)), ((V)(0.8))))));
PushC(o_1841, ref _mc1849[239], Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(16D)), ((V)(0D)), ((V)(9D)), ((V)(15D)), GOLD_26, Call(G__46, V.Undef, Lit(ref _sh[261], _ln[261], ((V)("metal")), ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.2))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.52))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(13D)), ((V)(0D)), ((V)(1D))), Arr(((V)(15D)), ((V)(0D)), ((V)(1.04))))))));
InvokeC(o_1841, "push", ref _mc1849[240], Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(30.6)), ((V)(0D)), ((V)(9.8)), ((V)(1.4)), GL_1844, Call(M__42, V.Undef, Lit(ref _sh[262], _ln[262], ((V)(24D))))), Call(ball_14, V.Undef, ((V)(TX_59)), ((V)(31.8)), ((V)(0D)), ((V)(8.6)), GOLD_26, Call(M__42, V.Undef, Lit(ref _sh[263], _ln[263], ((V)(0.42)), ((V)(5D)), ((V)(22D))))), Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(35.2)), ((V)(0D)), ((V)(1.4)), ((V)(3.6)), GD_1843, Call(M__42, V.Undef, Lit(ref _sh[264], _ln[264], ((V)(10D))))), Call(ball_14, V.Undef, ((V)(TX_59)), ((V)(37.8)), ((V)(0D)), ((V)(2D)), GL_1844, Call(M__42, V.Undef, Lit(ref _sh[265], _ln[265], ((V)(4D)), ((V)(10D))))));
DX_1847 = 15D;
DZ_1848 = (-7D);
InvokeC(o_1841, "push", ref _mc1849[241], Call(box_12, V.Undef, ((V)(DX_1847)), ((V)(0D)), ((V)(DZ_1848)), ((V)(11D)), ((V)(9.6)), ((V)(11D)), AMB_1846, Lit(ref _sh[266], _ln[266], ((V)(1.8)), ((V)(1D)), ((V)(0.9)), ((V)("pl")))), Call(box_12, V.Undef, ((V)(DX_1847)), ((V)(0D)), ((V)(DZ_1848)), ((V)(12D)), ((V)(15D)), ((V)(12D)), GLS_1845, Call(G__46, V.Undef, Lit(ref _sh[267], _ln[267], ((V)(2.4)), ((V)(3.4)), ((V)(0.48))))));
InvokeC(o_1841, "push", ref _mc1849[242], Call(cyl_13, V.Undef, ((V)(DX_1847)), ((V)(15D)), ((V)(DZ_1848)), ((V)(2.2)), ((V)(4.4)), GLS_1845, Call(G__46, V.Undef, Lit(ref _sh[268], _ln[268], ((V)(12D)), ((V)(0.6))))), Call(cyl_13, V.Undef, ((V)(DX_1847)), ((V)(19D)), ((V)(DZ_1848)), ((V)(3D)), ((V)(1D)), GLS_1845, Call(G__46, V.Undef, Lit(ref _sh[269], _ln[269], ((V)(12D)), ((V)(0.7))))), Call(ball_14, V.Undef, ((V)(DX_1847)), ((V)(19.8)), ((V)(DZ_1848)), ((V)(3.4)), GLS_1845, Call(G__46, V.Undef, Lit(ref _sh[270], _ln[270], ((V)(2D)), ((V)(8D)), ((V)(1.15)), ((V)(0.8))))));
InvokeC(o_1841, "push", ref _mc1849[243], Call(cyl_13, V.Undef, ((V)((DX_1847 + 4D))), ((V)(0D)), ((V)(10D)), ((V)(3.2)), ((V)(3.4)), AMB_1846, Lit(ref _sh[271], _ln[271], ((V)(14D)), ((V)(0.9)), ((V)("pl")))), Call(box_12, V.Undef, ((V)((DX_1847 + 4D))), ((V)(2.4)), ((V)(10D)), ((V)(2.4)), ((V)(2.4)), ((V)(2.4)), ((V)("#f4fbff")), Lit(ref _sh[272], _ln[272], ((V)(0.5)), ((V)(0.9)), ((V)(0.4)))), Call(cyl_13, V.Undef, ((V)((DX_1847 + 4D))), ((V)(0D)), ((V)(10D)), ((V)(3.7)), ((V)(6.4)), GLS_1845, Call(G__46, V.Undef, Lit(ref _sh[273], _ln[273], ((V)(16D)), ((V)(0.45))))));
return o_1841;
return default;
}, 0, "build", true), Fn((V _arrowThis1857, int _argc1850, V c_1856, V _a1853, V _a1854, V _a1855, V[] _rest1851) => {
MC[] _mc1886 = _mc;
IC[] _ic1887 = _ic;
V q_1858 = default;
V k_1859 = default;
double R1_1860 = 0;
double R2_1861 = 0;
V T_1862 = default;
V V_1863 = default;
V pt_1864 = default;
V outl_1865 = default;
V back_1866 = default;
JsStrBuf fac_1867 = null;
V stem_1868 = default;
V o0_1869 = default;
V e1_1870 = default;
double sT_1871 = 0;
V hd_1872 = default;
V nearR_1873 = default;
V hb_1874 = default;
V hB_1875 = default;
V hF_1876 = default;
V bb_1877 = default;
double cT_1878 = 0;
double ac_1879 = 0;
double N2_1880 = 0;
V ON_1881 = default;
V top_1882 = default;
V bot_1883 = default;
JsStrBuf holes_1884 = null;
V band_1885 = default;
q_1858 = InvokeC(c_1856, "p", ref _mc1886[244], ((V)(TX_59)), ((V)(STY_60)), ((V)(0D)));
k_1859 = GetC(c_1856, "k", ref _ic1887[62]);
R1_1860 = (7.6 * ToNum(k_1859));
R2_1861 = (3.1 * ToNum(k_1859));
T_1862 = Call(rep_48, V.Undef, ((V)(5D)), FnTup((V _arrowThis1895, int _argc1888, V i_1894, V _a1891, V _a1892, V _a1893, V[] _rest1889) => {
double a_1896 = 0;
a_1896 = (((-PI_25) / 2D) + (((ToNum(i_1894) * 2D) * PI_25) / 5D));
return new Tup(Add(GetI(q_1858, 0), ((V)((FdLibm.Cos(a_1896) * R1_1860)))), Add(GetI(q_1858, 1), ((V)((FdLibm.Sin(a_1896) * R1_1860)))));
return default;
}, 1, "", true));
V_1863 = Call(rep_48, V.Undef, ((V)(5D)), FnTup((V _arrowThis1904, int _argc1897, V i_1903, V _a1900, V _a1901, V _a1902, V[] _rest1898) => {
double a_1905 = 0;
a_1905 = ((((-PI_25) / 2D) + (PI_25 / 5D)) + (((ToNum(i_1903) * 2D) * PI_25) / 5D));
return new Tup(Add(GetI(q_1858, 0), ((V)((FdLibm.Cos(a_1905) * R2_1861)))), Add(GetI(q_1858, 1), ((V)((FdLibm.Sin(a_1905) * R2_1861)))));
return default;
}, 1, "", true));
pt_1864 = Fn((V _arrowThis1913, int _argc1906, V p_1912, V _a1909, V _a1910, V _a1911, V[] _rest1907) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(p_1912, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(p_1912, 1))).End()));
}, 1, "", true);
outl_1865 = InvokeC(Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1921, int _argc1914, V i_1920, V _a1917, V _a1918, V _a1919, V[] _rest1915) => {
return ((V)(JsStrBuf.Begin().V(Call(pt_1864, V.Undef, GetK(T_1862, i_1920))).S("L").V(Call(pt_1864, V.Undef, GetK(V_1863, i_1920))).End()));
}, 1, "", true)), "join", ref _mc1886[245], ((V)("L")));
back_1866 = InvokeC(Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1929, int _argc1922, V i_1928, V _a1925, V _a1926, V _a1927, V[] _rest1923) => {
return ((V)(JsStrBuf.Begin().V(Call(pt_1864, V.Undef, Arr(Add(GetI(GetK(T_1862, i_1928), 0), ((V)((0.9 * ToNum(k_1859))))), Add(GetI(GetK(T_1862, i_1928), 1), ((V)((1.1 * ToNum(k_1859)))))))).S("L").V(Call(pt_1864, V.Undef, Arr(Add(GetI(GetK(V_1863, i_1928), 0), ((V)((0.9 * ToNum(k_1859))))), Add(GetI(GetK(V_1863, i_1928), 1), ((V)((1.1 * ToNum(k_1859)))))))).End()));
}, 1, "", true)), "join", ref _mc1886[246], ((V)("L")));
fac_1867 = new JsStrBuf("");
Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1937, int _argc1930, V i_1936, V _a1933, V _a1934, V _a1935, V[] _rest1931) => {
MC[] _mc1953 = _mc;
double a_1938 = 0;
a_1938 = (((-PI_25) / 2D) + (((ToNum(i_1936) * 2D) * PI_25) / 5D));
InvokeC(Arr(Arr(GetIdx(V_1863, (ToNum(Add(i_1936, ((V)(4D)))) % 5D)), ((V)((a_1938 - 0.32)))), Arr(GetK(V_1863, i_1936), ((V)((a_1938 + 0.32))))), "forEach", ref _mc1953[247], Fn((V _arrowThis1950, int _argc1939, V _a1941, V _a1942, V _a1943, V _a1944, V[] _rest1940) => {
double l_1951 = 0;
V col_1952 = default;
V v_1947 = default;
V m_1949 = default;
{ V _t1945 = ListOf(_a1941);
{ V _t1946 = GetIdx(_t1945, 0D);
v_1947 = _t1946; }
{ V _t1948 = GetIdx(_t1945, 1D);
m_1949 = _t1948; }
}
l_1951 = (0.5 - (0.5 * ((FdLibm.Cos(ToNum(m_1949)) * 0.6) + (FdLibm.Sin(ToNum(m_1949)) * 0.8))));
col_1952 = Call(mix_22, V.Undef, ((V)("#b8801a")), ((V)("#fff3b0")), ((V)(l_1951)));
fac_1867.S("<path d=\"M").V(Call(pt_1864, V.Undef, q_1858)).S("L").V(Call(pt_1864, V.Undef, GetK(T_1862, i_1936))).S("L").V(Call(pt_1864, V.Undef, v_1947)).S("Z\" fill=\"").V(col_1952).S("\"/>");
return default;
}, 1, "", true));
return default;
}, 1, "", true));
stem_1868 = InvokeC(c_1856, "p", ref _mc1886[248], ((V)(TX_59)), ((V)(39.6)), ((V)(0D)));
o0_1869 = InvokeC(c_1856, "p", ref _mc1886[249], ((V)(0D)), ((V)(0D)), ((V)(0D)));
e1_1870 = InvokeC(c_1856, "p", ref _mc1886[250], ((V)(1D)), ((V)(0D)), ((V)(0D)));
sT_1871 = ((-(ToNum(GetI(e1_1870, 1)) - ToNum(GetI(o0_1869, 1)))) / (ToNum(k_1859) * ToNum(GetC(X_9, "SA", ref _ic1887[63]))));
hd_1872 = Fn((V _arrowThis1961, int _argc1954, V sg_1960, V _a1957, V _a1958, V _a1959, V[] _rest1955) => {
MC[] _mc1977 = _mc;
V P_1962 = default;
JsStrBuf d_1963 = null;
P_1962 = InvokeC(Arr(Arr(((V)(8.2)), ((V)(28.4))), Arr(((V)(12.6)), ((V)(29.6))), Arr(((V)(15D)), ((V)(26.2))), Arr(((V)(13.4)), ((V)(21.2))), Arr(((V)(7.4)), ((V)(18.6)))), "map", ref _mc1977[252], Fn((V _arrowThis1975, int _argc1964, V _a1966, V _a1967, V _a1968, V _a1969, V[] _rest1965) => {
MC[] _mc1976 = _mc;
V x_1972 = default;
V y_1974 = default;
{ V _t1970 = ListOf(_a1966);
{ V _t1971 = GetIdx(_t1970, 0D);
x_1972 = _t1971; }
{ V _t1973 = GetIdx(_t1970, 1D);
y_1974 = _t1973; }
}
return InvokeC(c_1856, "p", ref _mc1976[251], ((V)((TX_59 + (ToNum(sg_1960) * ToNum(x_1972))))), y_1974, ((V)(0D)));
}, 1, "", true));
InvokeC(P_1962, "forEach", ref _mc1977[254], Fn((V _arrowThis1985, int _argc1978, V p_1984, V _a1981, V _a1982, V _a1983, V[] _rest1979) => {
MC[] _mc1986 = _mc;
return PushC(hb_1874, ref _mc1986[253], p_1984);
}, 1, "", true));
d_1963 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(pt_1864, V.Undef, GetI(P_1962, 0))).End());
{
double i_1987 = 0;
i_1987 = 0D;
while (true) {
if (!((i_1987 < (ToNum(GetLen(P_1962)) - 1D)))) break;
V a_1989 = default;
V b_1990 = default;
V e_1991 = default;
V f_1992 = default;
a_1989 = GetIdx(P_1962, Max(0D, (i_1987 - 1D)));
b_1990 = GetIdx(P_1962, i_1987);
e_1991 = GetIdx(P_1962, (i_1987 + 1D));
f_1992 = GetIdx(P_1962, Min((ToNum(GetLen(P_1962)) - 1D), (i_1987 + 2D)));
d_1963.S("C").V(Call(pt_1864, V.Undef, Arr(Add(GetI(b_1990, 0), ((V)(((ToNum(GetI(e_1991, 0)) - ToNum(GetI(a_1989, 0))) / 6D)))), Add(GetI(b_1990, 1), ((V)(((ToNum(GetI(e_1991, 1)) - ToNum(GetI(a_1989, 1))) / 6D))))))).S(" ").V(Call(pt_1864, V.Undef, Arr(((V)((ToNum(GetI(e_1991, 0)) - ((ToNum(GetI(f_1992, 0)) - ToNum(GetI(b_1990, 0))) / 6D)))), ((V)((ToNum(GetI(e_1991, 1)) - ((ToNum(GetI(f_1992, 1)) - ToNum(GetI(b_1990, 1))) / 6D))))))).S(" ").V(Call(pt_1864, V.Undef, e_1991));
i_1987++;
}
}
return ((V)(JsStrBuf.Begin().S("<g fill=\"none\" stroke-linecap=\"round\"><path d=\"").S(d_1963.Str).S("\" stroke=\"#7a5410\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((3.6 * ToNum(k_1859)))))).S("\"/><path d=\"").S(d_1963.Str).S("\" stroke=\"").V(GOLD_26).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.3 * ToNum(k_1859)))))).S("\"/><path d=\"").S(d_1963.Str).S("\" stroke=\"#fff3b0\" stroke-opacity=\"0.8\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1859)))))).S("\" transform=\"translate(").V(Call(f1_23, V.Undef, ((V)(((-0.4) * ToNum(k_1859)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-0.5) * ToNum(k_1859)))))).S(")\"/></g>").End()));
return default;
}, 1, "", true);
nearR_1873 = (((-sT_1871) > 0D) ? V.True : V.False);
hb_1874 = Arr(Arr(((V)(((ToNum(GetI(q_1858, 0)) - R1_1860) - (2D * ToNum(k_1859))))), ((V)(((ToNum(GetI(q_1858, 1)) - R1_1860) - (3D * ToNum(k_1859)))))), Arr(Add(Add(GetI(q_1858, 0), ((V)(R1_1860))), ((V)((4D * ToNum(k_1859))))), GetI(q_1858, 1)));
hB_1875 = Call(hd_1872, V.Undef, ((V)((Truthy(nearR_1873) ? (-1D) : 1D))));
hF_1876 = Call(hd_1872, V.Undef, ((V)((Truthy(nearR_1873) ? 1D : (-1D)))));
bb_1877 = Arr(((V)((ToNum(InvokeSpread(GV("Math", ref _ic1887[64]), "min", new ArrBuilder().Spread(InvokeC(hb_1874, "map", ref _mc1886[255], Fn((V _arrowThis2000, int _argc1993, V p_1999, V _a1996, V _a1997, V _a1998, V[] _rest1994) => {
return GetI(p_1999, 0);
}, 1, "", true))).V)) - (3D * ToNum(k_1859))))), ((V)((ToNum(InvokeSpread(GV("Math", ref _ic1887[65]), "min", new ArrBuilder().Spread(InvokeC(hb_1874, "map", ref _mc1886[256], Fn((V _arrowThis2008, int _argc2001, V p_2007, V _a2004, V _a2005, V _a2006, V[] _rest2002) => {
return GetI(p_2007, 1);
}, 1, "", true))).V)) - (3D * ToNum(k_1859))))), Add(InvokeSpread(GV("Math", ref _ic1887[66]), "max", new ArrBuilder().Spread(InvokeC(hb_1874, "map", ref _mc1886[257], Fn((V _arrowThis2016, int _argc2009, V p_2015, V _a2012, V _a2013, V _a2014, V[] _rest2010) => {
return GetI(p_2015, 0);
}, 1, "", true))).V), ((V)((3D * ToNum(k_1859))))), Add(InvokeSpread(GV("Math", ref _ic1887[67]), "max", new ArrBuilder().Spread(InvokeC(hb_1874, "map", ref _mc1886[258], Fn((V _arrowThis2024, int _argc2017, V p_2023, V _a2020, V _a2021, V _a2022, V[] _rest2018) => {
return GetI(p_2023, 1);
}, 1, "", true))).V), ((V)((3D * ToNum(k_1859))))));
cT_1878 = ((ToNum(GetI(e1_1870, 0)) - ToNum(GetI(o0_1869, 0))) / ToNum(k_1859));
ac_1879 = FdLibm.Atan2(cT_1878, (-sT_1871));
N2_1880 = 24D;
ON_1881 = Fn((V _arrowThis2034, int _argc2025, V a_2031, V y_2032, V r_2033, V _a2030, V[] _rest2026) => {
MC[] _mc2035 = _mc;
return InvokeC(c_1856, "p", ref _mc2035[259], ((V)((TX_59 + (FdLibm.Cos(ToNum(a_2031)) * ToNum(r_2033))))), y_2032, ((V)((FdLibm.Sin(ToNum(a_2031)) * ToNum(r_2033)))));
}, 3, "", true);
top_1882 = Call(rep_48, V.Undef, ((V)((N2_1880 + 1D))), Fn((V _arrowThis2043, int _argc2036, V i_2042, V _a2039, V _a2040, V _a2041, V[] _rest2037) => {
return Call(ON_1881, V.Undef, ((V)(((ac_1879 - (PI_25 / 2D)) + ((ToNum(i_2042) * PI_25) / N2_1880)))), ((V)(27D)), ((V)(8.9)));
}, 1, "", true));
bot_1883 = Call(rep_48, V.Undef, ((V)((N2_1880 + 1D))), Fn((V _arrowThis2051, int _argc2044, V i_2050, V _a2047, V _a2048, V _a2049, V[] _rest2045) => {
return Call(ON_1881, V.Undef, ((V)(((ac_1879 + (PI_25 / 2D)) - ((ToNum(i_2050) * PI_25) / N2_1880)))), ((V)(23.6)), ((V)(8.1)));
}, 1, "", true));
holes_1884 = new JsStrBuf("");
Call(rep_48, V.Undef, ((V)(13D)), Fn((V _arrowThis2059, int _argc2052, V i_2058, V _a2055, V _a2056, V _a2057, V[] _rest2053) => {
MC[] _mc2075 = _mc;
double a_2060 = 0;
double w_2061 = 0;
a_2060 = ((ac_1879 - (PI_25 / 2D)) + ((ToNum(Add(i_2058, ((V)(0.5)))) * PI_25) / 13D));
w_2061 = FdLibm.Cos((a_2060 - ac_1879));
if ((w_2061 < 0.25)) {
return default;
}
InvokeC(Arr(Arr(((V)(24.4)), ((V)(8.3))), Arr(((V)(26.2)), ((V)(8.75)))), "forEach", ref _mc2075[260], Fn((V _arrowThis2073, int _argc2062, V _a2064, V _a2065, V _a2066, V _a2067, V[] _rest2063) => {
Tup p_2074 = default;
V y_2070 = default;
V r_2072 = default;
{ V _t2068 = ListOf(_a2064);
{ V _t2069 = GetIdx(_t2068, 0D);
y_2070 = _t2069; }
{ V _t2071 = GetIdx(_t2068, 1D);
r_2072 = _t2071; }
}
p_2074 = CallT(ON_1881, V.Undef, ((V)(a_2060)), y_2070, r_2072);
holes_1884.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(p_2074.Get(0)) - ((0.45 * ToNum(k_1859)) * w_2061)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(p_2074.Get(1)) - (0.35 * ToNum(k_1859))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)(((0.9 * ToNum(k_1859)) * w_2061))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1859)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((0.15 * ToNum(k_1859)))))).S("\" fill=\"#f4efe2\"/>");
return default;
}, 1, "", true));
return default;
}, 1, "", true));
band_1885 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(InvokeC(top_1882, "concat", ref _mc1886[261], bot_1883), "map", ref _mc1886[262], pt_1864), "join", ref _mc1886[263], ((V)("L")))).S("Z\" fill=\"#2b2a30\" stroke=\"#121116\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_1859)))))).S("\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(top_1882, "map", ref _mc1886[264], pt_1864), "join", ref _mc1886[265], ((V)("L")))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.25\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1859)))))).S("\" transform=\"translate(0 ").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1859)))))).S(")\"/>").S(holes_1884.Str).End()));
return Lit(ref _sh[274], _ln[274], bb_1877, hB_1875, ((V)(JsStrBuf.Begin().V(Add(band_1885, hF_1876)).S("<path d=\"M").V(Call(pt_1864, V.Undef, stem_1868)).S("L").V(Call(pt_1864, V.Undef, Arr(GetI(q_1858, 0), Add(GetI(q_1858, 1), ((V)((R2_1861 * 0.6))))))).S("\" stroke=\"#b8801a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_1859)))))).S("\"/><path d=\"M").V(back_1866).S("Z\" fill=\"#7a5410\" stroke=\"#5e400a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_1859)))))).S("\" stroke-linejoin=\"round\"/>").S(fac_1867.Str).S("<path d=\"M").V(outl_1865).S("Z\" fill=\"none\" stroke=\"#7a5410\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1859)))))).S("\" stroke-linejoin=\"round\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_1858, 0)) - (1.4 * ToNum(k_1859))))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_1858, 1)) - (1.6 * ToNum(k_1859))))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1859)))))).S("\" fill=\"#ffffff\" opacity=\"0.85\"/>").V(InvokeC(Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis2083, int _argc2076, V i_2082, V _a2079, V _a2080, V _a2081, V[] _rest2077) => {
return Call(spark_53, V.Undef, c_1856, Add(((V)(TX_59)), GetK(Arr(((V)((-11D))), ((V)(10D)), ((V)((-13D))), ((V)(13D)), ((V)(2D))), i_2082)), GetK(Arr(((V)(50D)), ((V)(44D)), ((V)(27D)), ((V)(20D)), ((V)(56D))), i_2082), ((V)(0D)), ((V)(0.6)), ((V)(((-ToNum(i_2082)) * 0.38))), ((V)("#fff6c8")));
}, 1, "", true)), "join", ref _mc1886[266], ((V)("")))).End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic62[68]);
SetC(N_24, "mascot17", Fn((V _arrowThis2091, int _argc2084, V S_2090, V _a2087, V _a2088, V _a2089, V[] _rest2085) => {
return Lit(ref _sh[281], _ln[281], ((V)(36D)), ((V)(36D)), ((V)(1D)), Fn((V _arrowThis2098, int _argc2092, V _a2094, V _a2095, V _a2096, V _a2097, V[] _rest2093) => {
MC[] _mc2100 = _mc;
V o_2099 = default;
o_2099 = Arr();
InvokeC(o_2099, "push", ref _mc2100[267], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(4D)), ((V)("#2c2e36")), Call(M__42, V.Undef, Lit(ref _sh[276], _ln[276], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.86))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(5D)), ((V)(0.5)), ((V)("#7ff0ff")), Call(em_47, V.Undef, Lit(ref _sh[277], _ln[277], ((V)(16D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(8.4)), ((V)(8.4)), ((V)(0.6)), ((V)(0.3)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_47, V.Undef, Lit(ref _sh[278], _ln[278], ((V)(20D))))));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis2108, int _argc2101, V i_2107, V _a2104, V _a2105, V _a2106, V[] _rest2102) => {
MC[] _mc2109 = _mc;
return PushC(o_2099, ref _mc2109[268], Call(box_12, V.Undef, ((V)(((-3D) + (ToNum(i_2107) * 3D)))), ((V)(1.6)), ((V)(9.7)), ((V)(1.6)), ((V)(0.9)), ((V)(0.3)), GetK(Arr(((V)("#7dff9e")), ((V)("#7ff0ff")), ((V)("#ff6fae"))), i_2107), Call(em_47, V.Undef, Lit(ref _sh[279], _ln[279], ((V)(0.4))))));
}, 1, "", true));
return o_2099;
return default;
}, 0, "build", true), Fn((V _arrowThis2117, int _argc2110, V c_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
MC[] _mc2125 = _mc;
IC[] _ic2124 = _ic;
V k_2118 = default;
V b_2119 = default;
V q_2120 = default;
V u_2121 = default;
V body_2122 = default;
V arm_2123 = default;
k_2118 = GetC(c_2116, "k", ref _ic2124[69]);
b_2119 = InvokeC(c_2116, "p", ref _mc2125[269], ((V)(0D)), ((V)(4.6)), ((V)(0D)));
q_2120 = InvokeC(c_2116, "p", ref _mc2125[270], ((V)(0D)), ((V)(22D)), ((V)(0D)));
u_2121 = k_2118;
body_2122 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"2\" rx=\"").V(Call(f1_23, V.Undef, ((V)((7D * ToNum(u_2121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.4 * ToNum(u_2121)))))).S("\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-4.6) * ToNum(u_2121)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-4D) * ToNum(u_2121)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_2121)))))).S("\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(u_2121)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-4D) * ToNum(u_2121)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_2121)))))).S("\"/>").End()));
arm_2123 = ((V)(JsStrBuf.Begin().S("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0 ").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(u_2121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_2121)))))).S(";-40 ").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(u_2121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_2121)))))).S(";0 ").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(u_2121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_2121)))))).S("\" dur=\"1.2s\" repeatCount=\"indefinite\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)((8.6 * ToNum(u_2121)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(u_2121)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(u_2121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_2121)))))).S("\"/></g>").End()));
return Lit(ref _sh[280], _ln[280], ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"p17mb\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0\"/></linearGradient><pattern id=\"p17ms\" width=\"4\" height=\"1.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"0.6\" fill=\"#ffffff\" opacity=\"0.4\"/></pattern></defs>").S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(b_2119, 0)) - (4D * ToNum(k_2118))))))).S(" ").V(Call(f1_23, V.Undef, GetI(b_2119, 1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_2120, 0)) - (11D * ToNum(k_2118))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_2120, 1)) - (10D * ToNum(k_2118))))))).S("H").V(Call(f1_23, V.Undef, Add(GetI(q_2120, 0), ((V)((11D * ToNum(k_2118))))))).S("L").V(Call(f1_23, V.Undef, Add(GetI(b_2119, 0), ((V)((4D * ToNum(k_2118))))))).S(" ").V(Call(f1_23, V.Undef, GetI(b_2119, 1))).S("Z\" fill=\"url(#p17mb)\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.7;0.95;0.6")), ((V)(2.2)))).S("</path>").S("<g transform=\"translate(").V(Call(P2_49, V.Undef, q_2120)).S(")\"><g>").S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_2118)))))).S(";0 0\" dur=\"2s\" repeatCount=\"indefinite\"/>").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.9;0.95;0.55;0.95;0.9")), ((V)(1.9)))).S("<g fill=\"#8ff6ff\" fill-opacity=\"0.55\" stroke=\"#dffcff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.45 * ToNum(u_2121)))))).S("\">").V(body_2122).V(arm_2123).S("</g><g fill=\"url(#p17ms)\">").V(body_2122).S("</g>").S("<g fill=\"#0d3a4a\"><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-2.4) * ToNum(u_2121)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_2121)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_2121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(u_2121)))))).S("\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_2121)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_2121)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_2121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(u_2121)))))).S("\"/></g><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-1.4) * ToNum(u_2121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3.6 * ToNum(u_2121)))))).S("Q0 ").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(u_2121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(u_2121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3.6 * ToNum(u_2121)))))).S("\" stroke=\"#0d3a4a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(u_2121)))))).S("\" fill=\"none\" stroke-linecap=\"round\"/></g></g>").End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic62[70]);
SetC(RD_8, "SET17", Lit(ref _sh[301], _ln[301], Lit(ref _sh[282], _ln[282], ((V)("crate17")), ((V)("Two blue milk crates turned upside down with a crooked plywood board on top. A pizza box, a can of soda and a crumpled napkin sit on it."))), Lit(ref _sh[283], _ln[283], ((V)("lift17")), ((V)("A white coffee table whose oak top lifts up and back toward the sofa on chrome scissor arms, opening a storage well packed with movies. A bowl of chips, a soda and the remote wait on the raised top."))), Lit(ref _sh[284], _ln[284], ((V)("glass17")), ((V)("A black steel table with a smoked glass top and a glass shelf underneath holding movie cases and a game controller. A candy bowl, a little plant and two coasters on top."))), Lit(ref _sh[285], _ln[285], ((V)("fridgeT17")), ((V)("Chilled")), ((V)("A charcoal coffee table with two lit glass fridge drawers full of cold cans (a little cold mist drifts out), a wireless charging pad with a phone that pulses, and a bowl of popcorn."))), Lit(ref _sh[286], _ln[286], ((V)("holoT17")), ((V)("Hologram")), ((V)("A round white table on a glowing pedestal, with touch lights round the glass top and a spinning film-reel hologram beaming up from the middle."))), Lit(ref _sh[287], _ln[287], ((V)("tray17")), ((V)("A mustard folding TV tray with flower prints on gold legs, holding a TV dinner: mashed potato, peas, nuggets and a fork."))), Lit(ref _sh[288], _ln[288], ((V)("ctable17")), ((V)("A brass C-shaped side table that slides under the sofa, with a round walnut top, a cola on ice and a bowl of popcorn."))), Lit(ref _sh[289], _ln[289], ((V)("marbleT17")), ((V)("Chilled coaster")), ((V)("A white marble table on a fluted gold pedestal. Its blue glowing coaster keeps a frosty soda with ice and lemon ice-cold, with little puffs of cold rising."))), Lit(ref _sh[290], _ln[290], ((V)("bot17")), ((V)("Rolls around")), ((V)("A round little robot butler on glowing wheels. It blinks, flashes its antenna and carries a tray with a soda and popcorn."))), Lit(ref _sh[291], _ln[291], ((V)("brick17")), ((V)("Grey cinder blocks and pine boards stacked into a shelf, full of VHS tapes (one has tipped over), a plant in a tin can, a SQUISH tape box and an old tape player."))), Lit(ref _sh[292], _ln[292], ((V)("dvd17")), ((V)("A tall wire tower with four round racks of colourful DVDs all the way round, topped with a red knob."))), Lit(ref _sh[293], _ln[293], ((V)("console17")), ((V)("A low walnut media console on splayed legs, with slatted doors, two drawers with brass pulls, and a plant, a record and a stack of movies on top."))), Lit(ref _sh[294], _ln[294], ((V)("vault17")), ((V)("Glass glare")), ((V)("A tall black cabinet with glass doors and lit glass shelves full of shiny metal movie cases, gold handles and a glowing keypad lock."))), Lit(ref _sh[295], _ln[295], ((V)("holoLib17")), ((V)("Orbiting covers")), ((V)("A white pedestal that beams up a hologram library: two rings of glowing movie covers orbit round it and a play button spins on top."))), Lit(ref _sh[296], _ln[296], ((V)("candy17")), ((V)("An open box of colourful candy with its lid flipped up (a few pieces spilled) and a pair of red-and-blue 3D glasses."))), Lit(ref _sh[297], _ln[297], ((V)("pop17")), ((V)("A red-and-white striped bucket overflowing with buttery popcorn, with a few pieces dropped and two ticket stubs."))), Lit(ref _sh[298], _ln[298], ((V)("director17")), ((V)("Clapping")), ((V)("A movie clapperboard (SCENE 1, TAKE 3) that keeps snapping shut with a clap, next to a red director megaphone."))), Lit(ref _sh[299], _ln[299], ((V)("trophy17")), ((V)("Sparkles")), ((V)("A shiny gold award cup with curly handles, a film-strip band and a bevelled gold star on its lid, on a black base with a gold plate, next to a crystal decanter and a glass."))), Lit(ref _sh[300], _ln[300], ((V)("mascot17")), ((V)("Hologram")), ((V)("A little projector puck that beams up a waving hologram buddy.")))), ref _ic62[71]);
edit16_61 = GetC(RD_8, "edit", ref _ic62[72]);
SetC(RD_8, "edit", Fn((V _arrowThis2133, int _argc2126, V rows_2132, V _a2129, V _a2130, V _a2131, V[] _rest2127) => {
MC[] _mc2143 = _mc;
return InvokeC(Call(edit16_61, V.Undef, rows_2132), "map", ref _mc2143[271], Fn((V _arrowThis2141, int _argc2134, V r_2140, V _a2137, V _a2138, V _a2139, V[] _rest2135) => {
IC[] _ic2142 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET17", ref _ic2142[75]), GetC(r_2140, "id", ref _ic2142[76]))) ? Object_assign(NewObj(0).V, r_2140, GetK(GetC(RD_8, "SET17", ref _ic2142[73]), GetC(r_2140, "id", ref _ic2142[74]))) : r_2140);
}, 1, "", true));
}, 1, "", true), ref _ic62[77]);
SetC(RD_8, "PLUS17", ((V)(1D)), ref _ic62[78]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
