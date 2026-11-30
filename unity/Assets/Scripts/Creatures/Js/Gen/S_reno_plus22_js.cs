// reno-plus22.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus22_js
    {

        // n4 (reno-plus22.js:9), called directly
        static double H718(double v_109) { return (Round((v_109 * 10000D)) / 10000D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(81);
_mc = NewMC(186);
_sh = new Shape[254];
_ln = new string[][] {
new string[] { "q", "n" },
new string[] { "q", "n", "cap" },
new string[] { "q", "n", "cap" },
new string[] { "faces", "pts", "col", "cv", "zb" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw", "noOut" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "noOut" },
new string[] { "mat", "n" },
new string[] { "sy", "k", "n" },
new string[] { "y", "r" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "mat", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "defs", "front" },
new string[] { "w", "d", "glow", "anim", "build", "fx" },
new string[] { "y", "r" },
new string[] { "n" },
new string[] { "k", "n", "sy", "shine" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "noOut", "mat" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "defs", "under" },
new string[] { "w", "d", "round", "glow", "build", "fx" },
new string[] { "y", "r" },
new string[] { "r", "mat", "bev" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine", "rg" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "defs", "under", "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "r", "h", "dx", "y" },
new string[] { "y", "r" },
new string[] { "n", "rg" },
new string[] { "n", "noOut", "mat", "rz", "rg" },
new string[] { "n" },
new string[] { "defs", "front" },
new string[] { "w", "d", "round", "glow", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "n", "mat", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n", "yaw" },
new string[] { "n", "rg" },
new string[] { "n", "op", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "front" },
new string[] { "w", "d", "round", "glow", "build", "fx" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "r", "noOut", "yaw" },
new string[] { "n", "noOut", "op" },
new string[] { "n", "noOut", "op" },
new string[] { "r", "noOut", "yaw" },
new string[] { "r", "yaw" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op", "shine" },
new string[] { "r", "op", "shine" },
new string[] { "n", "soft", "rg" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "n", "mat", "rg" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "mat", "rg" },
new string[] { "n" },
new string[] { "sy", "sx", "k", "n", "shine" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "bev" },
new string[] { "n", "rz", "noOut", "op" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine", "rg" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "k", "n", "mat" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "n", "shine", "mat" },
new string[] { "n", "shine", "mat" },
new string[] { "n", "shine", "mat" },
new string[] { "r", "shine", "mat", "bev" },
new string[] { "n", "rz", "shine", "mat" },
new string[] { "n", "rz", "shine", "mat" },
new string[] { "k", "n", "sy" },
new string[] { "k", "n", "sy", "mat" },
new string[] { "defs", "front" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "front" },
new string[] { "w", "d", "round", "topH", "topW", "build", "fx" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r", "yaw" },
new string[] { "n", "soft", "rg" },
new string[] { "k", "n", "shine", "sy" },
new string[] { "n", "mat", "rg" },
new string[] { "n" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "yaw", "noOut" },
new string[] { "n", "rg" },
new string[] { "k", "n", "shine" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "noOut" },
new string[] { "front" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "n", "mat" },
new string[] { "n", "noOut" },
new string[] { "n", "rz", "noOut" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "mat", "rg" },
new string[] { "k", "n", "sy" },
new string[] { "w", "d", "topH", "topZ", "topW", "build" },
new string[] { "r", "mat" },
new string[] { "k", "n", "sy", "shine" },
new string[] { "r", "op" },
new string[] { "r", "op", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "r", "bev" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "op", "shine", "rg" },
new string[] { "n" },
new string[] { "k", "n", "sy" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "w", "d", "round", "topH", "topW", "build" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n", "op", "shine", "rg" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "r", "shine" },
new string[] { "n", "noOut", "op" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "defs", "front" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "yaw", "shine" },
new string[] { "r", "yaw", "op" },
new string[] { "anim", "build" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "defs", "back" },
new string[] { "w", "d", "round", "topH", "topW", "glow", "pad", "layers", "build", "fx" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "LIV-002", "LIV-022", "LIV-042", "LIV-062", "LIV-082", "LIV-003", "LIV-023", "LIV-043", "LIV-063", "LIV-083", "LIV-016", "LIV-036", "LIV-056", "LIV-076", "LIV-096", "LIV-019", "LIV-039", "LIV-059", "LIV-079", "LIV-099" },
new string[] { "band", "prism", "R0", "glue", "rp", "RG", "ell", "TOP", "book", "mug", "sprig" }
};
Call(Named(boot_64 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic59 = _ic;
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
V shade_18 = default;
V mix_19 = default;
V f1_20 = default;
V N_21 = default;
double PI_22 = 0;
V GOLD_23 = default;
V CH_24 = default;
V BR_25 = default;
V loft_26 = default;
V tilt_27 = default;
V tiltAll_28 = default;
V rotF_29 = default;
V rod_30 = default;
V pipe_31 = default;
V fxEll_32 = default;
V frame_33 = default;
V bobA_34 = default;
V an_35 = default;
V FONT_36 = default;
V W__37 = default;
V M__38 = default;
V F__39 = default;
V PL_40 = default;
V G__41 = default;
V em_42 = default;
V rep_43 = default;
V P2_44 = default;
V n4_45 = default;
V R0_46 = default;
V rp_47 = default;
V glue_48 = default;
V prism_49 = default;
V band_50 = default;
V RG_51 = default;
V ell_52 = default;
V TOP_53 = default;
V book_54 = default;
V mug_55 = default;
V sprig_56 = default;
V ST62_57 = default;
V edit21_58 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic59[0]), "RenoDraw", ref _ic59[1]);
X_9 = GetC(GV("window", ref _ic59[2]), "House3D", ref _ic59[3]);
if (!(Truthy(((((RD_8 is var _t60 && !Truthy(_t60) ? _t60 : GetC(RD_8, "PLUS21", ref _ic59[4])) is var _t61 && !Truthy(_t61) ? _t61 : GetC(RD_8, "H16", ref _ic59[5])) is var _t62 && !Truthy(_t62) ? _t62 : X_9) is var _t63 && !Truthy(_t63) ? _t63 : GetC(X_9, "K", ref _ic59[6]))))) {
Call(GV("setTimeout", ref _ic59[7]), V.Undef, boot_64.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS22", ref _ic59[8]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic59[9]);
{ V _t65 = K_10;
if (_t65.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t65));
{ V _t66 = Get(_t65, "box");
box_11 = _t66; }
{ V _t67 = Get(_t65, "cyl");
cyl_12 = _t67; }
{ V _t68 = Get(_t65, "ball");
ball_13 = _t68; }
{ V _t69 = Get(_t65, "slab");
slab_14 = _t69; }
{ V _t70 = Get(_t65, "slabX");
slabX_15 = _t70; }
{ V _t71 = Get(_t65, "arcW");
arcW_16 = _t71; }
{ V _t72 = Get(_t65, "disc");
disc_17 = _t72; }
{ V _t73 = Get(_t65, "shade");
shade_18 = _t73; }
{ V _t74 = Get(_t65, "mix");
mix_19 = _t74; }
{ V _t75 = Get(_t65, "f1");
f1_20 = _t75; } }
N_21 = GetC(RD_8, "N", ref _ic59[10]);
PI_22 = System.Math.PI;
GOLD_23 = ((V)("#e2b14a"));
CH_24 = ((V)("#d5dde2"));
BR_25 = ((V)("#d4a548"));
{ V _t76 = GetC(RD_8, "H16", ref _ic59[11]);
if (_t76.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t76));
{ V _t77 = Get(_t76, "loft");
loft_26 = _t77; }
{ V _t78 = Get(_t76, "tilt");
tilt_27 = _t78; }
{ V _t79 = Get(_t76, "tiltAll");
tiltAll_28 = _t79; }
{ V _t80 = Get(_t76, "rotF");
rotF_29 = _t80; }
{ V _t81 = Get(_t76, "rod");
rod_30 = _t81; }
{ V _t82 = Get(_t76, "pipe");
pipe_31 = _t82; }
{ V _t83 = Get(_t76, "fxEll");
fxEll_32 = _t83; }
{ V _t84 = Get(_t76, "frame");
frame_33 = _t84; }
{ V _t85 = Get(_t76, "bobA");
bobA_34 = _t85; }
{ V _t86 = Get(_t76, "an");
an_35 = _t86; }
{ V _t87 = Get(_t76, "FONT");
FONT_36 = _t87; }
{ V _t88 = Get(_t76, "W_");
W__37 = _t88; }
{ V _t89 = Get(_t76, "M_");
M__38 = _t89; }
{ V _t90 = Get(_t76, "F_");
F__39 = _t90; }
{ V _t91 = Get(_t76, "PL");
PL_40 = _t91; }
{ V _t92 = Get(_t76, "G_");
G__41 = _t92; }
{ V _t93 = Get(_t76, "em");
em_42 = _t93; }
{ V _t94 = Get(_t76, "rep");
rep_43 = _t94; } }
P2_44 = Fn((V _arrowThis102, int _argc95, V q_101, V _a98, V _a99, V _a100, V[] _rest96) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(q_101, 0))).S(" ").V(Call(f1_20, V.Undef, GetI(q_101, 1))).End()));
}, 1, "", true);
n4_45 = Fn((V _arrowThis110, int _argc103, V v_109, V _a106, V _a107, V _a108, V[] _rest104) => {
return ((V)((Round((ToNum(v_109) * 10000D)) / 10000D)));
}, 1, "", true);
R0_46 = Fn((V _arrowThis118, int _argc111, V s_117, V _a114, V _a115, V _a116, V[] _rest112) => {
MC[] _mc122 = _mc;
V h_119 = default;
h_119 = ((V)(7D));
{
foreach (V _k120 in new JsIter(((V)(ToStrS(s_117))))) {
V ch_121 = default;
ch_121 = _k120;
h_119 = ((V)(((double)(ToInt32(ToNum(Add(((V)((ToNum(h_119) * 31D))), InvokeC(ch_121, "charCodeAt", ref _mc122[0], ((V)(0D)))))) | ToInt32(0D)))));
}
}
h_119 = (((V)(System.Math.Abs(ToNum(h_119)))) is var _t123 && Truthy(_t123) ? _t123 : ((V)(1D)));
return Fn((V _arrowThis130, int _argc124, V _a126, V _a127, V _a128, V _a129, V[] _rest125) => {
h_119 = ((V)(((double)(ToInt32(((ToNum(h_119) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_119)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
rp_47 = FnTup((V _arrowThis140, int _argc131, V R_137, V p_138, V v_139, V _a136, V[] _rest132) => {
Tup q_141 = default;
q_141 = CallT(R_137, V.Undef, Arr(((V)((ToNum(GetI(v_139, 0)) - ToNum(GetI(p_138, 0))))), ((V)((ToNum(GetI(v_139, 1)) - ToNum(GetI(p_138, 1))))), ((V)((ToNum(GetI(v_139, 2)) - ToNum(GetI(p_138, 2)))))));
return new Tup(Add(q_141.Get(0), GetI(p_138, 0)), Add(q_141.Get(1), GetI(p_138, 1)), Add(q_141.Get(2), GetI(p_138, 2)));
return default;
}, 3, "", true);
glue_48 = Fn((V _arrowThis149, int _argc142, V o_148, V _a145, V _a146, V _a147, V[] _rest143) => {
return Fn((V _arrowThis159, int _argc150, V p_156, V L_157, V fn_158, V _a155, V[] _rest151) => {
MC[] _mc170 = _mc;
return InvokeC(L_157, "map", ref _mc170[2], Fn((V _arrowThis167, int _argc160, V k_166, V _a163, V _a164, V _a165, V[] _rest161) => {
MC[] _mc169 = _mc;
IC[] _ic168 = _ic;
SetC(k_166, "par", p_156, ref _ic168[12]);
if (Truthy(fn_158)) {
SetC(k_166, "fn", fn_158, ref _ic168[13]);
}
PushC(o_148, ref _mc169[1], k_166);
return k_166;
return default;
}, 1, "", true));
}, 3, "", true);
}, 1, "", true);
prism_49 = Fn((V _arrowThis182, int _argc171, V poly_177, V y_178, V h_179, V col_180, V[] _rest172) => {
MC[] _mc201 = _mc;
V n_183 = default;
V B_184 = default;
V T_185 = default;
V faces_186 = default;
double cx_187 = 0;
double cz_188 = 0;
V o_181 = default;
o_181 = (_argc171 > 4 ? _rest172[0] : V.Undef);
n_183 = GetLen(poly_177);
B_184 = InvokeC(poly_177, "map", ref _mc201[3], FnTup((V _arrowThis200, int _argc189, V _a191, V _a192, V _a193, V _a194, V[] _rest190) => {
V x_197 = default;
V z_199 = default;
{ V _t195 = ListOf(_a191);
{ V _t196 = GetIdx(_t195, 0D);
x_197 = _t196; }
{ V _t198 = GetIdx(_t195, 1D);
z_199 = _t198; }
}
return new Tup(x_197, y_178, z_199);
}, 1, "", true));
T_185 = InvokeC(poly_177, "map", ref _mc201[4], FnTup((V _arrowThis213, int _argc202, V _a204, V _a205, V _a206, V _a207, V[] _rest203) => {
V x_210 = default;
V z_212 = default;
{ V _t208 = ListOf(_a204);
{ V _t209 = GetIdx(_t208, 0D);
x_210 = _t209; }
{ V _t211 = GetIdx(_t208, 1D);
z_212 = _t211; }
}
return new Tup(x_210, Add(y_178, h_179), z_212);
}, 1, "", true));
faces_186 = Arr();
cx_187 = 0D;
cz_188 = 0D;
InvokeC(poly_177, "forEach", ref _mc201[5], Fn((V _arrowThis221, int _argc214, V p_220, V _a217, V _a218, V _a219, V[] _rest215) => {
cx_187 = (cx_187 + (ToNum(GetI(p_220, 0)) / ToNum(n_183)));
cz_188 = (cz_188 + (ToNum(GetI(p_220, 1)) / ToNum(n_183)));
return default;
}, 1, "", true));
{
double i_222 = 0;
i_222 = 0D;
while (true) {
if (!(Lt(((V)(i_222)), n_183))) break;
double j_224 = 0;
double dx_225 = 0;
double dz_226 = 0;
V L_227 = default;
V nn_228 = default;
j_224 = ((i_222 + 1D) % ToNum(n_183));
dx_225 = (ToNum(GetI(GetIdx(poly_177, j_224), 0)) - ToNum(GetI(GetIdx(poly_177, i_222), 0)));
dz_226 = (ToNum(GetI(GetIdx(poly_177, j_224), 1)) - ToNum(GetI(GetIdx(poly_177, i_222), 1)));
L_227 = (((V)(Hypot(dx_225, dz_226))) is var _t229 && Truthy(_t229) ? _t229 : ((V)(1D)));
nn_228 = Arr(((V)((dz_226 / ToNum(L_227)))), ((V)(0D)), ((V)(((-dx_225) / ToNum(L_227)))));
if ((((ToNum(GetI(nn_228, 0)) * ((ToNum(Add(GetI(GetIdx(poly_177, i_222), 0), GetI(GetIdx(poly_177, j_224), 0))) / 2D) - cx_187)) + (ToNum(GetI(nn_228, 2)) * ((ToNum(Add(GetI(GetIdx(poly_177, i_222), 1), GetI(GetIdx(poly_177, j_224), 1))) / 2D) - cz_188))) < 0D)) {
nn_228 = InvokeC(nn_228, "map", ref _mc201[6], Fn((V _arrowThis237, int _argc230, V v_236, V _a233, V _a234, V _a235, V[] _rest231) => {
return ((V)((-ToNum(v_236))));
}, 1, "", true));
}
PushC(faces_186, ref _mc201[7], Lit(ref _sh[0], _ln[0], Arr(GetIdx(B_184, i_222), GetIdx(B_184, j_224), GetIdx(T_185, j_224), GetIdx(T_185, i_222)), nn_228));
i_222++;
}
}
InvokeC(faces_186, "push", ref _mc201[8], Lit(ref _sh[1], _ln[1], B_184, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)(1D))), Lit(ref _sh[2], _ln[2], T_185, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(2D))));
return Object_assign(Lit(ref _sh[3], _ln[3], faces_186, InvokeC(B_184, "concat", ref _mc201[9], T_185), col_180, ((V)(1D)), ((V)(0D))), (o_181 is var _t238 && Truthy(_t238) ? _t238 : NewObj(0).V));
return default;
}, 5, "", true);
band_50 = Fn((V _arrowThis252, int _argc239, V x_245, V y_246, V z_247, V r_248, V[] _rest240) => {
MC[] _mc277 = _mc;
IC[] _ic276 = _ic;
V S_253 = default;
V h_249 = default;
V col_250 = default;
V o_251 = default;
h_249 = (_argc239 > 4 ? _rest240[0] : V.Undef);
col_250 = (_argc239 > 5 ? _rest240[1] : V.Undef);
o_251 = (_argc239 > 6 ? _rest240[2] : V.Undef);
S_253 = Call(arcW_16, V.Undef, x_245, y_246, z_247, r_248, r_248, ((V)(0.2)), h_249, ((V)(0D)), ((V)((2D * PI_22))), col_250, Object_assign(Lit(ref _sh[4], _ln[4], ((V)(30D))), (o_251 is var _t254 && Truthy(_t254) ? _t254 : NewObj(0).V)));
SetC(S_253, "faces", InvokeC(GetC(S_253, "faces", ref _ic276[20]), "filter", ref _mc277[11], Fn((V _arrowThis262, int _argc255, V F_261, V _a258, V _a259, V _a260, V[] _rest256) => {
MC[] _mc275 = _mc;
IC[] _ic264 = _ic;
V m_263 = default;
if ((System.Math.Abs(ToNum(GetI(GetC(F_261, "n", ref _ic264[14]), 1))) > 0.5)) {
return (false ? V.True : V.False);
}
m_263 = InvokeC(GetC(F_261, "q", ref _ic264[17]), "reduce", ref _mc275[10], FnTup((V _arrowThis273, int _argc265, V a_271, V q_272, V _a269, V _a270, V[] _rest266) => {
IC[] _ic274 = _ic;
return new Tup(Add(GetI(a_271, 0), ((V)((ToNum(GetI(q_272, 0)) / ToNum(GetLen(GetC(F_261, "q", ref _ic274[15]))))))), Add(GetI(a_271, 1), ((V)((ToNum(GetI(q_272, 2)) / ToNum(GetLen(GetC(F_261, "q", ref _ic274[16]))))))));
}, 2, "", true), Arr(((V)(0D)), ((V)(0D))));
return ((((ToNum(GetI(GetC(F_261, "n", ref _ic264[18]), 0)) * (ToNum(GetI(m_263, 0)) - ToNum(x_245))) + (ToNum(GetI(GetC(F_261, "n", ref _ic264[19]), 2)) * (ToNum(GetI(m_263, 1)) - ToNum(z_247)))) > 0D) ? V.True : V.False);
return default;
}, 1, "", true)), ref _ic276[21]);
return S_253;
return default;
}, 7, "", true);
RG_51 = Fn((V _arrowThis288, int _argc278, V id_284, V c0_285, V c1_286, V o0_287, V[] _rest279) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_284).S("\"><stop offset=\"0\" stop-color=\"").V(c0_285).S("\" stop-opacity=\"").V((o0_287.IsNullish ? ((V)(0.9)) : o0_287)).S("\"/><stop offset=\"1\" stop-color=\"").V((c1_286 is var _t289 && Truthy(_t289) ? _t289 : c0_285)).S("\" stop-opacity=\"0\"/></radialGradient>").End()));
}, 4, "", true);
ell_52 = Fn((V _arrowThis303, int _argc290, V c_296, V q_297, V rx_298, V ry_299, V[] _rest291) => {
V fill_300 = default;
V extra_301 = default;
V op_302 = default;
fill_300 = (_argc290 > 4 ? _rest291[0] : V.Undef);
extra_301 = (_argc290 > 5 ? _rest291[1] : V.Undef);
op_302 = (_argc290 > 6 ? _rest291[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetI(q_297, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(q_297, 1))).S("\" rx=\"").V(Call(f1_20, V.Undef, rx_298)).S("\" ry=\"").V(Call(f1_20, V.Undef, ry_299)).S("\" fill=\"").V(fill_300).S("\"").S((!op_302.IsNullish ? JsStrBuf.Begin().S(" opacity=\"").V(op_302).S("\"").End() : "")).S(">").V((extra_301 is var _t304 && Truthy(_t304) ? _t304 : ((V)("")))).S("</ellipse>").End()));
}, 7, "", true);
TOP_53 = Fn((V _arrowThis315, int _argc305, V c_311, V y_312, V x_313, V z_314, V[] _rest306) => {
IC[] _ic316 = _ic;
return Call(frame_33, V.Undef, GetC(c_311, "p", ref _ic316[22]), Arr((x_313 is var _t317 && Truthy(_t317) ? _t317 : ((V)(0D))), y_312, (z_314 is var _t318 && Truthy(_t318) ? _t318 : ((V)(0D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 4, "", true);
book_54 = FnTup((V _arrowThis333, int _argc319, V x_325, V y_326, V z_327, V w_328, V[] _rest320) => {
IC[] _ic339 = _ic;
double s_334 = 0;
double c_335 = 0;
V B_336 = default;
V P_337 = default;
V h_329 = default;
V d_330 = default;
V col_331 = default;
V yaw_332 = default;
h_329 = (_argc319 > 4 ? _rest320[0] : V.Undef);
d_330 = (_argc319 > 5 ? _rest320[1] : V.Undef);
col_331 = (_argc319 > 6 ? _rest320[2] : V.Undef);
yaw_332 = (_argc319 > 7 ? _rest320[3] : V.Undef);
yaw_332 = (yaw_332 is var _t338 && Truthy(_t338) ? _t338 : ((V)(0D)));
s_334 = FdLibm.Sin(ToNum(yaw_332));
c_335 = FdLibm.Cos(ToNum(yaw_332));
B_336 = Call(box_11, V.Undef, x_325, y_326, z_327, w_328, h_329, d_330, col_331, Call(PL_40, V.Undef, Lit(ref _sh[5], _ln[5], ((V)(0.4)), yaw_332)));
P_337 = Call(box_11, V.Undef, ((V)((ToNum(x_325) - (s_334 * ((ToNum(d_330) / 2D) + 0.03))))), Add(y_326, ((V)(0.35))), Add(z_327, ((V)((c_335 * ((ToNum(d_330) / 2D) + 0.03))))), ((V)((ToNum(w_328) - 1.2))), ((V)((ToNum(h_329) - 0.7))), ((V)(0.06)), ((V)("#f6f0e2")), Lit(ref _sh[6], _ln[6], ((V)(0D)), yaw_332, ((V)(1D))));
SetC(P_337, "par", B_336, ref _ic339[23]);
SetC(P_337, "fn", Arr(((V)((-s_334))), ((V)(0D)), ((V)(c_335))), ref _ic339[24]);
return new Tup(B_336, P_337);
return default;
}, 8, "", true);
mug_55 = Fn((V _arrowThis351, int _argc340, V o_346, V x_347, V y_348, V z_349, V[] _rest341) => {
MC[] _mc352 = _mc;
V col_350 = default;
col_350 = (_argc340 > 4 ? _rest341[0] : V.Undef);
InvokeC(o_346, "push", ref _mc352[12], Call(cyl_12, V.Undef, x_347, y_348, z_349, ((V)(3.4)), ((V)(7D)), col_350, Lit(ref _sh[7], _ln[7], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.92))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_12, V.Undef, x_347, Add(y_348, ((V)(6.7))), z_349, ((V)(2.9)), ((V)(0.3)), ((V)("#5a3418")), Lit(ref _sh[8], _ln[8], ((V)(12D)), ((V)(1D)))));
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(Add(x_347, ((V)(3.1))), Add(y_348, ((V)(5.6))), z_349), Arr(Add(x_347, ((V)(5.4))), Add(y_348, ((V)(5.2))), z_349), Arr(Add(x_347, ((V)(5.4))), Add(y_348, ((V)(2.4))), z_349), Arr(Add(x_347, ((V)(3.1))), Add(y_348, ((V)(2D))), z_349)), ((V)(0.55)), col_350, Lit(ref _sh[9], _ln[9], ((V)("cer")), ((V)(5D)))), "forEach", ref _mc352[14], Fn((V _arrowThis360, int _argc353, V s_359, V _a356, V _a357, V _a358, V[] _rest354) => {
MC[] _mc361 = _mc;
return PushC(o_346, ref _mc361[13], s_359);
}, 1, "", true));
return default;
}, 5, "", true);
sprig_56 = Fn((V _arrowThis375, int _argc362, V o_368, V x_369, V y_370, V z_371, V[] _rest363) => {
V R_372 = default;
V col_373 = default;
V n_374 = default;
R_372 = (_argc362 > 4 ? _rest363[0] : V.Undef);
col_373 = (_argc362 > 5 ? _rest363[1] : V.Undef);
n_374 = (_argc362 > 6 ? _rest363[2] : V.Undef);
return Call(rep_43, V.Undef, (n_374 is var _t376 && Truthy(_t376) ? _t376 : ((V)(7D))), Fn((V _arrowThis384, int _argc377, V i_383, V _a380, V _a381, V _a382, V[] _rest378) => {
MC[] _mc388 = _mc;
double a_385 = 0;
double r_386 = 0;
a_385 = (ToNum(i_383) * 2.4);
r_386 = (1.4 + (ToNum(Call(R_372, V.Undef)) * 2.2));
PushC(o_368, ref _mc388[15], Call(ball_13, V.Undef, Add(x_369, ((V)((FdLibm.Cos(a_385) * r_386)))), Add(y_370, ((V)((ToNum(Call(R_372, V.Undef)) * 3D)))), Add(z_371, ((V)((FdLibm.Sin(a_385) * r_386)))), Add(((V)(1.8)), Call(R_372, V.Undef)), (col_373 is var _t387 && Truthy(_t387) ? _t387 : ((V)((NumTruthy((ToNum(i_383) % 2D)) ? "#6fae5a" : "#86c46a")))), Lit(ref _sh[10], _ln[10], ((V)(1.4)), ((V)(3D)), ((V)(8D)))));
return default;
}, 1, "", true));
}, 7, "", true);
SetC(N_21, "torch22", Fn((V _arrowThis396, int _argc389, V S_395, V _a392, V _a393, V _a394, V[] _rest390) => {
V ST_397 = default;
V SD_398 = default;
V SH_399 = default;
V piv_400 = default;
double TA_401 = 0;
V RT_402 = default;
ST_397 = ((V)("#8a8f94"));
SD_398 = Call(shade_18, V.Undef, ST_397, ((V)(0.72)));
SH_399 = ((V)("#eadcbe"));
piv_400 = Arr(((V)(7D)), ((V)(121D)), ((V)(7D)));
TA_401 = (-0.22);
RT_402 = Call(rotF_29, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_401)));
return Lit(ref _sh[27], _ln[27], ((V)(48D)), ((V)(44D)), Fn((V _arrowThis409, int _argc403, V _a405, V _a406, V _a407, V _a408, V[] _rest404) => {
return Lit(ref _sh[11], _ln[11], ((V)(120D)), ((V)(72D)));
}, 0, "glow", true), Fn((V _arrowThis417, int _argc410, V p_416, V _a413, V _a414, V _a415, V[] _rest411) => {
MC[] _mc428 = _mc;
V q_418 = default;
V v_419 = default;
q_418 = Call(P2_44, V.Undef, Call(p_416, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))));
v_419 = Fn((V _arrowThis427, int _argc420, V a_426, V _a423, V _a424, V _a425, V[] _rest421) => {
return ((V)(JsStrBuf.Begin().V(a_426).S(" ").V(q_418).End()));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1.2)), ((V)(0D)), ((V)((-0.9))), ((V)(0.4)), ((V)(0D))), "map", ref _mc428[16], v_419), "join", ref _mc428[17], ((V)(";")))).S("\" dur=\"5.5s\" calcMode=\"spline\" keyTimes=\"0;0.2;0.45;0.65;0.85;1\" keySplines=\"0.4 0 0.6 1;0.4 0 0.6 1;0.4 0 0.6 1;0.4 0 0.6 1;0.4 0 0.6 1\" repeatCount=\"indefinite\"/>").End()));
return default;
}, 1, "anim", true), Fn((V _arrowThis435, int _argc429, V _a431, V _a432, V _a433, V _a434, V[] _rest430) => {
MC[] _mc443 = _mc;
V o_436 = default;
V on_437 = default;
V PO_438 = default;
V GN_439 = default;
V SHD_440 = default;
V fnT_441 = default;
V fnF_442 = default;
o_436 = Arr();
on_437 = Call(glue_48, V.Undef, o_436);
InvokeC(o_436, "push", ref _mc443[18], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(3D)), ST_397, Call(M__38, V.Undef, Lit(ref _sh[12], _ln[12], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.82))))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(3.4)), ((V)(2.4)), SD_398, Call(M__38, V.Undef, Lit(ref _sh[13], _ln[13], ((V)(10D))))));
PO_438 = Call(pipe_31, V.Undef, Arr(Arr(((V)(0D)), ((V)(5.4)), ((V)(0D))), Arr(((V)(0.8)), ((V)(48D)), ((V)(0.4))), Arr(((V)((-1.3))), ((V)(92D)), ((V)(0.6))), Arr(((V)((-0.6))), ((V)(104D)), ((V)(1D)))), ((V)(1D)), ST_397, Call(M__38, V.Undef, Lit(ref _sh[14], _ln[14], ((V)(8D)))));
InvokeC(PO_438, "forEach", ref _mc443[20], Fn((V _arrowThis451, int _argc444, V s_450, V _a447, V _a448, V _a449, V[] _rest445) => {
MC[] _mc452 = _mc;
return PushC(o_436, ref _mc452[19], s_450);
}, 1, "", true));
Call(on_437, V.Undef, GetI(PO_438, 1), Arr(Call(cyl_12, V.Undef, ((V)(0.3)), ((V)(60D)), ((V)(0.5)), ((V)(1.6)), ((V)(4.6)), ((V)("#b9bec4")), Call(PL_40, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(8D)))))));
GN_439 = Call(pipe_31, V.Undef, Arr(Arr(((V)((-0.6))), ((V)(104D)), ((V)(1D))), Arr(((V)((-0.2))), ((V)(111D)), ((V)(2.4))), Arr(((V)(2.4)), ((V)(117D)), ((V)(4.6))), Arr(((V)(5.6)), ((V)(120.4)), ((V)(6.4)))), ((V)(1.35)), ((V)("#6f7479")), Call(M__38, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(8D)))));
Call(on_437, V.Undef, GetI(PO_438, 2), GN_439);
Call(on_437, V.Undef, GetI(GN_439, 0), Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis460, int _argc453, V i_459, V _a456, V _a457, V _a458, V[] _rest454) => {
return Call(cyl_12, V.Undef, ((V)(((-0.6) + (ToNum(i_459) * 0.15)))), ((V)((105D + (ToNum(i_459) * 2.2)))), ((V)((1D + (ToNum(i_459) * 0.45)))), ((V)(1.75)), ((V)(0.8)), ((V)("#5c6166")), Call(M__38, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(8D)), ((V)(1D)))));
}, 1, "", true)));
Call(on_437, V.Undef, GetI(GN_439, 1), Arr(Call(cyl_12, V.Undef, ((V)(0.6)), ((V)(113D)), ((V)(3.2)), ((V)(1.75)), ((V)(0.8)), ((V)("#5c6166")), Call(M__38, V.Undef, Lit(ref _sh[18], _ln[18], ((V)(8D)), ((V)(1D))))), Call(cyl_12, V.Undef, ((V)(1.6)), ((V)(115.4)), ((V)(4D)), ((V)(1.75)), ((V)(0.8)), ((V)("#5c6166")), Call(M__38, V.Undef, Lit(ref _sh[19], _ln[19], ((V)(8D)), ((V)(1D)))))));
SHD_440 = CallT(on_437, V.Undef, GetI(GN_439, 2), Arr(Call(tilt_27, V.Undef, Call(cyl_12, V.Undef, ((V)(7D)), ((V)(118D)), ((V)(7D)), ((V)(6D)), ((V)(13D)), SH_399, Lit(ref _sh[20], _ln[20], ((V)(22D)), ((V)("pl")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.45))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.95))), Arr(((V)(13D)), ((V)(0D)), ((V)(2.25)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_401)), piv_400))).Get(0);
fnT_441 = Call(RT_402, V.Undef, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
fnF_442 = Call(RT_402, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_437, V.Undef, SHD_440, Arr(Call(tilt_27, V.Undef, Call(band_50, V.Undef, ((V)(7D)), ((V)(129.6)), ((V)(7D)), ((V)(13.45)), ((V)(1.4)), ((V)("#d9b46a")), Lit(ref _sh[21], _ln[21], ((V)(24D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_401)), piv_400), Call(tilt_27, V.Undef, Call(cyl_12, V.Undef, ((V)(7D)), ((V)(131D)), ((V)(7D)), ((V)(12.2)), ((V)(0.3)), ((V)("#fff2c2")), Call(em_42, V.Undef, Lit(ref _sh[22], _ln[22], ((V)(22D))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_401)), piv_400)), fnT_441);
Call(on_437, V.Undef, SHD_440, Call(tiltAll_28, V.Undef, Call(pipe_31, V.Undef, Arr(Arr(((V)(8D)), ((V)(121.6)), ((V)(12.9))), Arr(((V)(6D)), ((V)(124.4)), ((V)(15.4))), Arr(((V)(8.4)), ((V)(126.6)), ((V)(17.6))), Arr(((V)(7.2)), ((V)(129.4)), ((V)(20D)))), ((V)(0.28)), ((V)("#6a5a40")), Lit(ref _sh[23], _ln[23], ((V)(4D)), ((V)(1D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_401)), piv_400), fnF_442);
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(((V)(0D)), ((V)(1D)), ((V)((-12D)))), Arr(((V)((-6D))), ((V)(0.6)), ((V)((-18D)))), Arr(((V)((-14D))), ((V)(0.6)), ((V)((-20D))))), ((V)(0.7)), ((V)("#3a3b40")), Call(PL_40, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(5D))))), "forEach", ref _mc443[22], Fn((V _arrowThis468, int _argc461, V s_467, V _a464, V _a465, V _a466, V[] _rest462) => {
MC[] _mc469 = _mc;
return PushC(o_436, ref _mc469[21], s_467);
}, 1, "", true));
PushC(o_436, ref _mc443[23], Call(box_11, V.Undef, ((V)((-8D))), ((V)(0D)), ((V)((-18.6))), ((V)(3D)), ((V)(1.8)), ((V)(5D)), ((V)("#f2efe6")), Call(PL_40, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(0.8)), ((V)(0.5))))));
return o_436;
return default;
}, 0, "build", true), Fn((V _arrowThis477, int _argc470, V c_476, V _a473, V _a474, V _a475, V[] _rest471) => {
IC[] _ic480 = _ic;
V tc_478 = default;
V k_479 = default;
tc_478 = InvokeSpread(c_476, "p", new ArrBuilder().Spread(Call(rp_47, V.Undef, Call(rotF_29, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.22)))), piv_400, Arr(((V)(7D)), ((V)(131.4)), ((V)(7D))))).V);
k_479 = GetC(c_476, "k", ref _ic480[25]);
return Lit(ref _sh[26], _ln[26], Call(RG_51, V.Undef, ((V)("q22tg")), ((V)("#fff6cc")), ((V)("#ffd27a")), ((V)(0.95))), Call(ell_52, V.Undef, c_476, tc_478, ((V)((13D * ToNum(k_479)))), ((V)((6D * ToNum(k_479)))), ((V)("url(#q22tg)")), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.75;0.95;0.35;0.9;0.6;0.95;0.2;0.85;0.75")), ((V)(2.6))), ((V)(0.8))));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[26]);
SetC(N_21, "tripod22", Fn((V _arrowThis488, int _argc481, V S_487, V _a484, V _a485, V _a486, V[] _rest482) => {
V WD_489 = default;
V LIN_490 = default;
WD_489 = ((V)("#c08a52"));
LIN_490 = ((V)("#f6ecd4"));
return Lit(ref _sh[40], _ln[40], ((V)(60D)), ((V)(56D)), ((V)(1D)), Fn((V _arrowThis497, int _argc491, V _a493, V _a494, V _a495, V _a496, V[] _rest492) => {
return Lit(ref _sh[28], _ln[28], ((V)(104D)), ((V)(80D)));
}, 0, "glow", true), Fn((V _arrowThis504, int _argc498, V _a500, V _a501, V _a502, V _a503, V[] _rest499) => {
MC[] _mc521 = _mc;
V o_505 = default;
V on_506 = default;
V SH_507 = default;
o_505 = Arr();
on_506 = Call(glue_48, V.Undef, o_505);
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis515, int _argc508, V i_514, V _a511, V _a512, V _a513, V[] _rest509) => {
MC[] _mc520 = _mc;
double t_516 = 0;
double fx_517 = 0;
double fz_518 = 0;
V L_519 = default;
t_516 = ((PI_22 / 2D) + (((ToNum(i_514) * 2D) * PI_22) / 3D));
fx_517 = (FdLibm.Cos(t_516) * 24D);
fz_518 = (FdLibm.Sin(t_516) * 24D);
L_519 = Call(rod_30, V.Undef, Arr(((V)(fx_517)), ((V)(0D)), ((V)(fz_518))), Arr(((V)((FdLibm.Cos(t_516) * 4.5))), ((V)(77.4)), ((V)((FdLibm.Sin(t_516) * 4.5)))), ((V)(1.5)), WD_489, Call(W__37, V.Undef, Lit(ref _sh[29], _ln[29], ((V)(8D)))));
PushC(o_505, ref _mc520[24], L_519);
Call(on_506, V.Undef, L_519, Arr(Call(ball_13, V.Undef, ((V)(fx_517)), ((V)((-0.6))), ((V)(fz_518)), ((V)(1.9)), Call(shade_18, V.Undef, WD_489, ((V)(0.7))), Lit(ref _sh[30], _ln[30], ((V)(3D)), ((V)(8D)), ((V)(0.6)), ((V)(0D))))));
return default;
}, 1, "", true));
InvokeC(o_505, "push", ref _mc521[25], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(78D)), ((V)(0D)), ((V)(5.6)), ((V)(7D)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[31], _ln[31], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.6))))))), Call(rod_30, V.Undef, Arr(((V)(0D)), ((V)(85D)), ((V)(0D))), Arr(((V)(0D)), ((V)(93D)), ((V)(0D))), ((V)(0.8)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[32], _ln[32], ((V)(6D))))));
SH_507 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(93D)), ((V)(0D)), ((V)(19D)), ((V)(22D)), LIN_490, Call(em_42, V.Undef, Lit(ref _sh[33], _ln[33], ((V)(30D)), ((V)(0D)), ((V)("fab")))));
PushC(o_505, ref _mc521[26], SH_507);
Call(on_506, V.Undef, SH_507, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(115D)), ((V)(0D)), ((V)(18.2)), ((V)(0.25)), ((V)("#f8d98a")), Call(em_42, V.Undef, Lit(ref _sh[34], _ln[34], ((V)(26D)))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_506, V.Undef, SH_507, Arr(Call(rod_30, V.Undef, Arr(((V)(0D)), ((V)(93.6)), ((V)(19.1))), Arr(((V)(0D)), ((V)(114.4)), ((V)(19.1))), ((V)(0.25)), ((V)("#ddcca8")), Lit(ref _sh[35], _ln[35], ((V)(4D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_506, V.Undef, SH_507, Arr(Call(band_50, V.Undef, ((V)(0D)), ((V)(93D)), ((V)(0D)), ((V)(19.15)), ((V)(1.4)), ((V)("#cbb690"))), Call(band_50, V.Undef, ((V)(0D)), ((V)(113.6)), ((V)(0D)), ((V)(19.15)), ((V)(1.4)), ((V)("#cbb690")))));
Call(on_506, V.Undef, SH_507, Arr(Call(rod_30, V.Undef, Arr(((V)(9D)), ((V)(92.6)), ((V)(6D))), Arr(((V)(9D)), ((V)(85D)), ((V)(6D))), ((V)(0.25)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(4D)), ((V)(1D))))), Call(ball_13, V.Undef, ((V)(9D)), ((V)(83.6)), ((V)(6D)), ((V)(1D)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(3D)), ((V)(8D)))))));
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(((V)((-24D))), ((V)(0.6)), ((V)((-16D)))), Arr(((V)((-28D))), ((V)(0.6)), ((V)((-21D)))), Arr(((V)((-34D))), ((V)(0.6)), ((V)((-24D))))), ((V)(0.6)), ((V)("#3a3b40")), Call(PL_40, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(5D))))), "forEach", ref _mc521[28], Fn((V _arrowThis529, int _argc522, V s_528, V _a525, V _a526, V _a527, V[] _rest523) => {
MC[] _mc530 = _mc;
return PushC(o_505, ref _mc530[27], s_528);
}, 1, "", true));
return o_505;
return default;
}, 0, "build", true), Fn((V _arrowThis538, int _argc531, V c_537, V _a534, V _a535, V _a536, V[] _rest532) => {
return Lit(ref _sh[39], _ln[39], Call(RG_51, V.Undef, ((V)("q22wg")), ((V)("#fff3cf")), ((V)("#ffcf7a")), ((V)(0.5))), Call(fxEll_32, V.Undef, c_537, ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(34D)), ((V)("url(#q22wg)"))));
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[27]);
SetC(N_21, "arc22", Fn((V _arrowThis546, int _argc539, V S_545, V _a542, V _a543, V _a544, V[] _rest540) => {
V MB_547 = default;
double BX_548 = 0;
double BZ_549 = 0;
double DX_550 = 0;
double DZ_551 = 0;
double DY_552 = 0;
V bez_553 = default;
MB_547 = ((V)("#f4f1ec"));
BX_548 = (-40D);
BZ_549 = (-8D);
DX_550 = 30D;
DZ_551 = 8D;
DY_552 = 92D;
bez_553 = Fn((V _arrowThis561, int _argc554, V t_560, V _a557, V _a558, V _a559, V[] _rest555) => {
MC[] _mc572 = _mc;
V P_562 = default;
double u_563 = 0;
P_562 = Arr(Arr(((V)(BX_548)), ((V)(12D)), ((V)(BZ_549))), Arr(((V)(BX_548)), ((V)(156D)), ((V)(BZ_549))), Arr(((V)(DX_550)), ((V)(158D)), ((V)(DZ_551))), Arr(((V)(DX_550)), ((V)((DY_552 + 14D))), ((V)(DZ_551))));
u_563 = (1D - ToNum(t_560));
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc572[29], Fn((V _arrowThis571, int _argc564, V k_570, V _a567, V _a568, V _a569, V[] _rest565) => {
return ((V)(((((((u_563 * u_563) * u_563) * ToNum(GetK(GetI(P_562, 0), k_570))) + ((((3D * u_563) * u_563) * ToNum(t_560)) * ToNum(GetK(GetI(P_562, 1), k_570)))) + ((((3D * u_563) * ToNum(t_560)) * ToNum(t_560)) * ToNum(GetK(GetI(P_562, 2), k_570)))) + (((ToNum(t_560) * ToNum(t_560)) * ToNum(t_560)) * ToNum(GetK(GetI(P_562, 3), k_570))))));
}, 1, "", true));
return default;
}, 1, "", true);
return Lit(ref _sh[52], _ln[52], ((V)(100D)), ((V)(48D)), Fn((V _arrowThis579, int _argc573, V _a575, V _a576, V _a577, V _a578, V[] _rest574) => {
return Lit(ref _sh[41], _ln[41], ((V)(96D)), ((V)(86D)));
}, 0, "glow", true), Fn((V _arrowThis586, int _argc580, V _a582, V _a583, V _a584, V _a585, V[] _rest581) => {
MC[] _mc591 = _mc;
V o_587 = default;
V on_588 = default;
V BS_589 = default;
V DM_590 = default;
o_587 = Arr();
on_588 = Call(glue_48, V.Undef, o_587);
BS_589 = Call(box_11, V.Undef, ((V)(BX_548)), ((V)(0D)), ((V)(BZ_549)), ((V)(26D)), ((V)(11D)), ((V)(26D)), MB_547, Lit(ref _sh[42], _ln[42], ((V)(2.6)), ((V)("cer")), ((V)(1.2))));
PushC(o_587, ref _mc591[30], BS_589);
Call(on_588, V.Undef, BS_589, Arr(Call(rod_30, V.Undef, Arr(((V)((BX_548 - 9D))), ((V)(11.05)), ((V)((BZ_549 - 6D)))), Arr(((V)((BX_548 + 2D))), ((V)(11.05)), ((V)((BZ_549 + 4D)))), ((V)(0.22)), ((V)("#b9b2a6")), Lit(ref _sh[43], _ln[43], ((V)(4D)), ((V)(1D)))), Call(rod_30, V.Undef, Arr(((V)((BX_548 + 2D))), ((V)(11.05)), ((V)((BZ_549 + 4D)))), Arr(((V)((BX_548 + 10D))), ((V)(11.05)), ((V)((BZ_549 + 1D)))), ((V)(0.18)), ((V)("#c4beb2")), Lit(ref _sh[44], _ln[44], ((V)(4D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
PushC(o_587, ref _mc591[31], Call(cyl_12, V.Undef, ((V)(BX_548)), ((V)(11D)), ((V)(BZ_549)), ((V)(2.8)), ((V)(3.4)), CH_24, Call(M__38, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(12D))))));
InvokeC(Call(pipe_31, V.Undef, Call(rep_43, V.Undef, ((V)(13D)), Fn((V _arrowThis608, int _argc601, V i_607, V _a604, V _a605, V _a606, V[] _rest602) => {
return Call(bez_553, V.Undef, ((V)((ToNum(i_607) / 12D))));
}, 1, "", true)), ((V)(1.3)), CH_24, Call(M__38, V.Undef, Lit(ref _sh[46], _ln[46], ((V)(8D))))), "forEach", ref _mc591[33], Fn((V _arrowThis599, int _argc592, V s_598, V _a595, V _a596, V _a597, V[] _rest593) => {
MC[] _mc600 = _mc;
return PushC(o_587, ref _mc600[32], s_598);
}, 1, "", true));
DM_590 = Call(cyl_12, V.Undef, ((V)(DX_550)), ((V)(DY_552)), ((V)(DZ_551)), ((V)(14D)), ((V)(14D)), CH_24, Call(M__38, V.Undef, Lit(ref _sh[47], _ln[47], ((V)(26D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(13D)), ((V)(0D)), ((V)(0.25))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.08)))))));
PushC(o_587, ref _mc591[34], DM_590);
Call(on_588, V.Undef, DM_590, Arr(Call(cyl_12, V.Undef, ((V)(DX_550)), ((V)((DY_552 - 0.5))), ((V)(DZ_551)), ((V)(13.4)), ((V)(0.5)), ((V)("#fff1c0")), Call(em_42, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(26D)))))));
PushC(o_587, ref _mc591[35], Call(ball_13, V.Undef, ((V)((BX_548 + 1.3))), ((V)(40D)), ((V)(BZ_549)), ((V)(2D)), ((V)("#2a2b30")), Lit(ref _sh[49], _ln[49], ((V)(3D)), ((V)(8D)))));
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(((V)(BX_548)), ((V)(1D)), ((V)((BZ_549 - 13D)))), Arr(((V)((BX_548 - 6D))), ((V)(0.6)), ((V)((BZ_549 - 18D)))), Arr(((V)((BX_548 - 8D))), ((V)(0.6)), ((V)((BZ_549 - 24D))))), ((V)(0.6)), ((V)("#3a3b40")), Call(PL_40, V.Undef, Lit(ref _sh[50], _ln[50], ((V)(5D))))), "forEach", ref _mc591[37], Fn((V _arrowThis616, int _argc609, V s_615, V _a612, V _a613, V _a614, V[] _rest610) => {
MC[] _mc617 = _mc;
return PushC(o_587, ref _mc617[36], s_615);
}, 1, "", true));
return o_587;
return default;
}, 0, "build", true), Fn((V _arrowThis625, int _argc618, V c_624, V _a621, V _a622, V _a623, V[] _rest619) => {
MC[] _mc630 = _mc;
IC[] _ic631 = _ic;
V a_626 = default;
V b_627 = default;
V fl_628 = default;
V k_629 = default;
a_626 = InvokeC(c_624, "p", ref _mc630[38], ((V)((DX_550 - 13D))), ((V)((DY_552 - 0.5))), ((V)(DZ_551)));
b_627 = InvokeC(c_624, "p", ref _mc630[39], ((V)((DX_550 + 13D))), ((V)((DY_552 - 0.5))), ((V)(DZ_551)));
fl_628 = InvokeC(c_624, "p", ref _mc630[40], ((V)(DX_550)), ((V)(0D)), ((V)(DZ_551)));
k_629 = GetC(c_624, "k", ref _ic631[28]);
return Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("<linearGradient id=\"q22ac\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff4cc\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#fff4cc\" stop-opacity=\"0\"/></linearGradient>").V(Call(RG_51, V.Undef, ((V)("q22ap")), ((V)("#fff1c4")), ((V)("#ffd27a")), ((V)(0.55)))).End())), Call(fxEll_32, V.Undef, c_624, ((V)(DX_550)), ((V)(0.2)), ((V)(DZ_551)), ((V)(30D)), ((V)("url(#q22ap)"))), ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_44, V.Undef, a_626)).S("L").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(fl_628, 0)) - (30D * ToNum(k_629))))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(fl_628, 1)) - (6D * ToNum(k_629))))))).S("H").V(Call(f1_20, V.Undef, Add(GetI(fl_628, 0), ((V)((30D * ToNum(k_629))))))).S("L").V(Call(P2_44, V.Undef, b_627)).S("Z\" fill=\"url(#q22ac)\" opacity=\"0.7\"/>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[29]);
ST62_57 = Arr(Arr(((V)(11D)), ((V)(15D)), ((V)(0.6))), Arr(((V)(13.5)), ((V)(19D)), ((V)((-1D)))), Arr(((V)(9D)), ((V)(13D)), ((V)(1.2))), Arr(((V)(12D)), ((V)(21D)), ((V)(0D))), Arr(((V)(8D)), ((V)(12D)), ((V)((-0.6)))), Arr(((V)(10.5)), ((V)(17D)), ((V)(0.5))));
SetC(N_21, "alab22", Fn((V _arrowThis639, int _argc632, V S_638, V _a635, V _a636, V _a637, V[] _rest633) => {
V BRZ_640 = default;
V AL_641 = default;
V lay_642 = default;
BRZ_640 = ((V)("#7a5534"));
AL_641 = Arr(((V)("#fbe8c8")), ((V)("#f7dcb6")), ((V)("#fdeed6")));
lay_642 = Fn((V _arrowThis649, int _argc643, V _a645, V _a646, V _a647, V _a648, V[] _rest644) => {
MC[] _mc667 = _mc;
V y_650 = default;
y_650 = ((V)(4.6));
return InvokeC(ST62_57, "map", ref _mc667[41], Fn((V _arrowThis665, int _argc651, V _a653, V i_657, V _a655, V _a656, V[] _rest652) => {
V s_666 = default;
V r_660 = default;
V h_662 = default;
V dx_664 = default;
{ V _t658 = ListOf(_a653);
{ V _t659 = GetIdx(_t658, 0D);
r_660 = _t659; }
{ V _t661 = GetIdx(_t658, 1D);
h_662 = _t661; }
{ V _t663 = GetIdx(_t658, 2D);
dx_664 = _t663; }
}
s_666 = Lit(ref _sh[53], _ln[53], r_660, h_662, dx_664, y_650);
y_650 = Add(y_650, Add(h_662, ((V)(2.4))));
return s_666;
return default;
}, 2, "", true));
return default;
}, 0, "", true);
return Lit(ref _sh[59], _ln[59], ((V)(40D)), ((V)(40D)), ((V)(1D)), Fn((V _arrowThis674, int _argc668, V _a670, V _a671, V _a672, V _a673, V[] _rest669) => {
return Lit(ref _sh[54], _ln[54], ((V)(70D)), ((V)(78D)));
}, 0, "glow", true), Fn((V _arrowThis681, int _argc675, V _a677, V _a678, V _a679, V _a680, V[] _rest676) => {
MC[] _mc683 = _mc;
V o_682 = default;
o_682 = Arr();
PushC(o_682, ref _mc683[42], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(4.6)), BRZ_640, Call(M__38, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4.6)), ((V)(0D)), ((V)(0.9))))))));
InvokeC(Call(lay_642, V.Undef), "forEach", ref _mc683[45], Fn((V _arrowThis692, int _argc684, V s_690, V i_691, V _a688, V _a689, V[] _rest685) => {
MC[] _mc694 = _mc;
IC[] _ic693 = _ic;
PushC(o_682, ref _mc694[43], Call(cyl_12, V.Undef, GetC(s_690, "dx", ref _ic693[30]), GetC(s_690, "y", ref _ic693[31]), ((V)(0D)), GetC(s_690, "r", ref _ic693[32]), GetC(s_690, "h", ref _ic693[33]), GetIdx(AL_641, (ToNum(i_691) % 3D)), Call(em_42, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(24D)), ((V)(0D)), ((V)("cer")), ((V)((ToNum(GetC(s_690, "r", ref _ic693[34])) * 0.86))), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)((ToNum(GetC(s_690, "h", ref _ic693[35])) * 0.18))), ((V)(0D)), ((V)(0.9))), Arr(((V)((ToNum(GetC(s_690, "h", ref _ic693[36])) * 0.5))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(GetC(s_690, "h", ref _ic693[37])) * 0.82))), ((V)(0D)), ((V)(0.9))), Arr(GetC(s_690, "h", ref _ic693[38]), ((V)(0D)), ((V)(0.5))))))));
PushC(o_682, ref _mc694[44], Call(cyl_12, V.Undef, ((V)((ToNum(GetC(s_690, "dx", ref _ic693[39])) * 0.5))), Add(GetC(s_690, "y", ref _ic693[40]), GetC(s_690, "h", ref _ic693[41])), ((V)(0D)), ((V)(3.4)), ((V)(2.4)), BRZ_640, Call(M__38, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(12D))))));
return default;
}, 2, "", true));
return o_682;
return default;
}, 0, "build", true), Fn((V _arrowThis702, int _argc695, V c_701, V _a698, V _a699, V _a700, V[] _rest696) => {
MC[] _mc719 = _mc;
IC[] _ic705 = _ic;
V k_703 = default;
JsStrBuf f_704 = null;
k_703 = GetC(c_701, "k", ref _ic705[42]);
f_704 = new JsStrBuf("");
InvokeC(Call(lay_642, V.Undef), "forEach", ref _mc719[47], Fn((V _arrowThis714, int _argc706, V s_712, V i_713, V _a710, V _a711, V[] _rest707) => {
MC[] _mc717 = _mc;
IC[] _ic716 = _ic;
V q_715 = default;
q_715 = InvokeC(c_701, "p", ref _mc717[46], GetC(s_712, "dx", ref _ic716[43]), Add(GetC(s_712, "y", ref _ic716[44]), ((V)((ToNum(GetC(s_712, "h", ref _ic716[45])) / 2D)))), ((V)(0D)));
f_704.V(Call(ell_52, V.Undef, c_701, q_715, ((V)(((ToNum(GetC(s_712, "r", ref _ic716[46])) * 0.8) * ToNum(k_703)))), ((V)(((ToNum(GetC(s_712, "h", ref _ic716[47])) * 0.42) * ToNum(k_703)))), ((V)("url(#q22al)")), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.25;0.85;0.25")), ((V)(4.2)), ((V)(H718(((-ToNum(i_713)) * 0.7))))), ((V)(0.5))));
return default;
}, 2, "", true));
return Lit(ref _sh[58], _ln[58], Call(RG_51, V.Undef, ((V)("q22al")), ((V)("#ffffff")), ((V)("#ffe2b0")), ((V)(0.9))), ((V)(f_704.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[48]);
SetC(N_21, "bio22", Fn((V _arrowThis727, int _argc720, V S_726, V _a723, V _a724, V _a725, V[] _rest721) => {
V POT_728 = default;
V hel_729 = default;
POT_728 = ((V)("#2b3436"));
hel_729 = FnTup((V _arrowThis737, int _argc730, V t_736, V _a733, V _a734, V _a735, V[] _rest731) => {
double a_738 = 0;
a_738 = ((ToNum(t_736) * 4.2) * PI_22);
return new Tup(((V)((FdLibm.Cos(a_738) * 6D))), ((V)((19D + (ToNum(t_736) * 90D)))), ((V)((FdLibm.Sin(a_738) * 6D))));
return default;
}, 1, "", true);
return Lit(ref _sh[70], _ln[70], ((V)(40D)), ((V)(40D)), ((V)(1D)), Fn((V _arrowThis745, int _argc739, V _a741, V _a742, V _a743, V _a744, V[] _rest740) => {
return Lit(ref _sh[60], _ln[60], ((V)(64D)), ((V)(80D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis752, int _argc746, V _a748, V _a749, V _a750, V _a751, V[] _rest747) => {
MC[] _mc762 = _mc;
V o_753 = default;
V on_754 = default;
V R_755 = default;
V PT_756 = default;
V V_757 = default;
V back_758 = default;
V front_759 = default;
V LV_760 = default;
V MU_761 = default;
o_753 = Arr();
on_754 = Call(glue_48, V.Undef, o_753);
R_755 = Call(R0_46, V.Undef, ((V)("bio")));
PT_756 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(15D)), ((V)(16D)), POT_728, Lit(ref _sh[61], _ln[61], ((V)(26D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D))))));
PushC(o_753, ref _mc762[48], PT_756);
Call(on_754, V.Undef, PT_756, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(14.3)), ((V)(1.2)), ((V)("#38c98a")), Call(em_42, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(24D)))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
V_757 = Call(rep_43, V.Undef, ((V)(25D)), FnTup((V _arrowThis770, int _argc763, V i_769, V _a766, V _a767, V _a768, V[] _rest764) => {
return CallT(hel_729, V.Undef, ((V)((ToNum(i_769) / 24D))));
}, 1, "", true));
back_758 = Arr();
front_759 = Arr();
{
double i_771 = 0;
i_771 = 0D;
while (true) {
if (!((i_771 < 24D))) break;
PushC((LtN(Add(GetI(GetIdx(V_757, i_771), 2), GetI(GetIdx(V_757, (i_771 + 1D)), 2)), 0D) ? back_758 : front_759), ref _mc762[49], Call(rod_30, V.Undef, GetIdx(V_757, i_771), GetIdx(V_757, (i_771 + 1D)), ((V)(0.75)), ((V)("#1f6b4a")), Lit(ref _sh[63], _ln[63], ((V)(5D)))));
i_771++;
}
}
LV_760 = Call(rep_43, V.Undef, ((V)(16D)), Fn((V _arrowThis780, int _argc773, V i_779, V _a776, V _a777, V _a778, V[] _rest774) => {
double t_781 = 0;
Tup p_782 = default;
double a_783 = 0;
t_781 = (ToNum(Add(i_779, ((V)(0.5)))) / 16D);
p_782 = CallT(hel_729, V.Undef, ((V)(t_781)));
a_783 = ((t_781 * 4.2) * PI_22);
return Call(ball_13, V.Undef, Add(p_782.Get(0), ((V)((FdLibm.Cos(a_783) * 2.2)))), p_782.Get(1), Add(p_782.Get(2), ((V)((FdLibm.Sin(a_783) * 2.2)))), ((V)(2.2)), ((V)((NumTruthy((ToNum(i_779) % 2D)) ? "#62f2c4" : "#9affdc"))), Call(em_42, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(1.5)), ((V)(0.55)), ((V)(3D)), ((V)(8D)), ((V)((-a_783))))));
return default;
}, 1, "", true));
MU_761 = InvokeC(Arr(Arr(((V)(0.22)), ((V)("#7fd8ff"))), Arr(((V)(0.55)), ((V)("#b48cff"))), Arr(((V)(0.82)), ((V)("#7fd8ff")))), "map", ref _mc762[50], Fn((V _arrowThis795, int _argc784, V _a786, V _a787, V _a788, V _a789, V[] _rest785) => {
Tup p_796 = default;
V t_792 = default;
V col_794 = default;
{ V _t790 = ListOf(_a786);
{ V _t791 = GetIdx(_t790, 0D);
t_792 = _t791; }
{ V _t793 = GetIdx(_t790, 1D);
col_794 = _t793; }
}
p_796 = CallT(hel_729, V.Undef, t_792);
return Call(cyl_12, V.Undef, ((V)((ToNum(p_796.Get(0)) * 1.3))), p_796.Get(1), ((V)((ToNum(p_796.Get(2)) * 1.3))), ((V)(2.6)), ((V)(2.2)), col_794, Call(em_42, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.4)), ((V)(0D)), ((V)(0.8))), Arr(((V)(2.2)), ((V)(0D)), ((V)(0.2)))))));
return default;
}, 1, "", true));
Call(on_754, V.Undef, PT_756, InvokeC(back_758, "concat", ref _mc762[53], InvokeC(LV_760, "filter", ref _mc762[51], Fn((V _arrowThis805, int _argc797, V s_803, V i_804, V _a801, V _a802, V[] _rest798) => {
return ((FdLibm.Sin((((ToNum(Add(i_804, ((V)(0.5)))) / 16D) * 4.2) * PI_22)) < 0D) ? V.True : V.False);
}, 2, "", true)), front_759, InvokeC(LV_760, "filter", ref _mc762[52], Fn((V _arrowThis814, int _argc806, V s_812, V i_813, V _a810, V _a811, V[] _rest807) => {
return ((FdLibm.Sin((((ToNum(Add(i_813, ((V)(0.5)))) / 16D) * 4.2) * PI_22)) >= 0D) ? V.True : V.False);
}, 2, "", true)), MU_761));
Call(on_754, V.Undef, PT_756, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(17.2)), ((V)(0D)), ((V)(10.6)), ((V)(96D)), ((V)("#d8fbff")), Lit(ref _sh[66], _ln[66], ((V)(24D)), ((V)(0.2)), ((V)(1D))))));
Call(on_754, V.Undef, PT_756, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(113.2)), ((V)(0D)), ((V)(11.6)), ((V)(3D)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[67], _ln[67], ((V)(24D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(116.2)), ((V)(0D)), ((V)(7D)), ((V)(0.6)), ((V)("#9affe8")), Call(em_42, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(18D)))))));
return o_753;
return default;
}, 0, "build", true), Fn((V _arrowThis822, int _argc815, V c_821, V _a818, V _a819, V _a820, V[] _rest816) => {
MC[] _mc851 = _mc;
IC[] _ic827 = _ic;
V R_823 = default;
V k_824 = default;
JsStrBuf f_825 = null;
V path_826 = default;
R_823 = Call(R0_46, V.Undef, ((V)("spore")));
k_824 = GetC(c_821, "k", ref _ic827[49]);
f_825 = new JsStrBuf("");
Call(rep_43, V.Undef, ((V)(9D)), Fn((V _arrowThis835, int _argc828, V i_834, V _a831, V _a832, V _a833, V[] _rest829) => {
MC[] _mc842 = _mc;
double x_836 = 0;
double z_837 = 0;
V a_838 = default;
V b_839 = default;
double d_840 = 0;
double bg_841 = 0;
x_836 = ((ToNum(Call(R_823, V.Undef)) - 0.5) * 12D);
z_837 = ((ToNum(Call(R_823, V.Undef)) - 0.5) * 10D);
a_838 = InvokeC(c_821, "p", ref _mc842[54], ((V)(x_836)), ((V)(22D)), ((V)(z_837)));
b_839 = InvokeC(c_821, "p", ref _mc842[55], ((V)(x_836)), ((V)(108D)), ((V)(z_837)));
d_840 = H718((5D + (ToNum(Call(R_823, V.Undef)) * 3D)));
bg_841 = H718(((-ToNum(Call(R_823, V.Undef))) * 6D));
f_825.S("<circle cx=\"").V(Call(f1_20, V.Undef, GetI(a_838, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(a_838, 1))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(k_824)))))).S("\" fill=\"#c8fff2\" opacity=\"0\">").V(Call(an_35, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(a_838, 1))).S(";").V(Call(f1_20, V.Undef, GetI(b_839, 1))).End())), ((V)(d_840)), ((V)(bg_841)))).V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;0.9;0.9;0")), ((V)(d_840)), ((V)(bg_841)))).S("</circle>");
return default;
}, 1, "", true));
path_826 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_43, V.Undef, ((V)(25D)), Fn((V _arrowThis850, int _argc843, V i_849, V _a846, V _a847, V _a848, V[] _rest844) => {
return Call(P2_44, V.Undef, InvokeSpread(c_821, "p", new ArrBuilder().Spread(Call(hel_729, V.Undef, ((V)((ToNum(i_849) / 24D))))).V));
}, 1, "", true)), "join", ref _mc851[56], ((V)("L")))).End()));
f_825.S("<circle r=\"").V(Call(f1_20, V.Undef, ((V)((2.4 * ToNum(k_824)))))).S("\" fill=\"#e8fff8\" opacity=\"0.9\"><animateMotion path=\"").V(path_826).S("\" dur=\"3.6s\" repeatCount=\"indefinite\"/>").V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), ((V)(3.6)))).S("</circle>");
return Lit(ref _sh[69], _ln[69], ((V)(f_825.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[50]);
SetC(N_21, "trestle22", Fn((V _arrowThis859, int _argc852, V S_858, V _a855, V _a856, V _a857, V[] _rest853) => {
V PLY_860 = default;
V PD_861 = default;
V PN_862 = default;
double W_863 = 0;
double Dp_864 = 0;
double TY_865 = 0;
PLY_860 = ((V)("#dcbd8c"));
PD_861 = Call(shade_18, V.Undef, PLY_860, ((V)(0.74)));
PN_862 = ((V)("#c9a06a"));
W_863 = 124D;
Dp_864 = 34D;
TY_865 = 48D;
return Lit(ref _sh[82], _ln[82], ((V)((W_863 + 4D))), ((V)((Dp_864 + 6D))), ((V)((TY_865 + 2.2))), ((V)(70D)), Fn((V _arrowThis872, int _argc866, V _a868, V _a869, V _a870, V _a871, V[] _rest867) => {
MC[] _mc913 = _mc;
V o_873 = default;
V on_874 = default;
V R_875 = default;
V TP_876 = default;
o_873 = Arr();
on_874 = Call(glue_48, V.Undef, o_873);
R_875 = Call(R0_46, V.Undef, ((V)("ply")));
InvokeC(Arr(((V)((-44D))), ((V)(44D))), "forEach", ref _mc913[63], Fn((V _arrowThis884, int _argc877, V x_883, V _a880, V _a881, V _a882, V[] _rest878) => {
MC[] _mc885 = _mc;
PushC(o_873, ref _mc885[57], Call(box_11, V.Undef, x_883, ((V)((TY_865 - 4D))), ((V)(0D)), ((V)(6D)), ((V)(4D)), ((V)((Dp_864 - 6D))), PN_862, Call(W__37, V.Undef, Lit(ref _sh[71], _ln[71], ((V)(0.6))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc885[60], Fn((V _arrowThis893, int _argc886, V sx_892, V _a889, V _a890, V _a891, V[] _rest887) => {
MC[] _mc903 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc903[59], Fn((V _arrowThis901, int _argc894, V sz_900, V _a897, V _a898, V _a899, V[] _rest895) => {
MC[] _mc902 = _mc;
return PushC(o_873, ref _mc902[58], Call(rod_30, V.Undef, Arr(Add(x_883, ((V)((ToNum(sx_892) * 2.2)))), ((V)((TY_865 - 4.5))), ((V)((ToNum(sz_900) * 11D)))), Arr(Add(x_883, ((V)((ToNum(sx_892) * 7.5)))), ((V)(0D)), ((V)((ToNum(sz_900) * 14D)))), ((V)(1.4)), Call(shade_18, V.Undef, PN_862, ((V)(0.92))), Call(W__37, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(6D))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc885[62], Fn((V _arrowThis911, int _argc904, V sx_910, V _a907, V _a908, V _a909, V[] _rest905) => {
MC[] _mc912 = _mc;
return PushC(o_873, ref _mc912[61], Call(rod_30, V.Undef, Arr(Add(x_883, ((V)((ToNum(sx_910) * 5.2)))), ((V)(14D)), ((V)((-13D)))), Arr(Add(x_883, ((V)((ToNum(sx_910) * 5.2)))), ((V)(14D)), ((V)(13D))), ((V)(0.9)), Call(shade_18, V.Undef, PN_862, ((V)(0.84))), Call(W__37, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(5D))))));
}, 1, "", true));
return default;
}, 1, "", true));
TP_876 = Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_865)), ((V)(0D)), ((V)(W_863)), ((V)(2.2)), ((V)(Dp_864)), PLY_860, Call(W__37, V.Undef, Lit(ref _sh[74], _ln[74], ((V)(0.5)), ((V)(0.02)))));
PushC(o_873, ref _mc913[64], TP_876);
Call(on_874, V.Undef, TP_876, InvokeC(Arr(((V)(0.7)), ((V)(1.45))), "map", ref _mc913[65], Fn((V _arrowThis921, int _argc914, V y_920, V _a917, V _a918, V _a919, V[] _rest915) => {
return Call(slabX_15, V.Undef, ((V)(0D)), Add(((V)(TY_865)), y_920), ((V)(((Dp_864 / 2D) + 0.9))), ((V)((W_863 - 4D))), ((V)(0.3)), ((V)(0.3)), PD_861, Lit(ref _sh[75], _ln[75], ((V)(0D)), ((V)(1D)), ((V)(0.02))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_874, V.Undef, TP_876, Arr(Call(cyl_12, V.Undef, ((V)(20D)), ((V)((TY_865 + 2.22))), ((V)(6D)), ((V)(4D)), ((V)(0.05)), ((V)("#8a5a30")), Lit(ref _sh[76], _ln[76], ((V)(16D)), ((V)(1D)), ((V)(0.3)))), Call(cyl_12, V.Undef, ((V)(26D)), ((V)((TY_865 + 2.22))), ((V)((-3D))), ((V)(3.6)), ((V)(0.05)), ((V)("#8a5a30")), Lit(ref _sh[77], _ln[77], ((V)(16D)), ((V)(1D)), ((V)(0.25)))), Call(box_11, V.Undef, ((V)((-30D))), ((V)((TY_865 + 2.22))), ((V)((-6D))), ((V)(9D)), ((V)(0.05)), ((V)(6D)), ((V)("#f2e27a")), Lit(ref _sh[78], _ln[78], ((V)(0.2)), ((V)(1D)), ((V)(0.3))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(mug_55, V.Undef, o_873, ((V)(40D)), ((V)((TY_865 + 2.2))), ((V)(4D)), ((V)("#e86f5a")));
InvokeC(Arr(Arr(((V)("#f4efe4")), ((V)(0.1))), Arr(((V)("#bcd4f0")), ((V)((-0.12)))), Arr(((V)("#f4c9c9")), ((V)(0.22)))), "forEach", ref _mc913[67], Fn((V _arrowThis934, int _argc922, V _a924, V i_928, V _a926, V _a927, V[] _rest923) => {
MC[] _mc935 = _mc;
V col_931 = default;
V y_933 = default;
{ V _t929 = ListOf(_a924);
{ V _t930 = GetIdx(_t929, 0D);
col_931 = _t930; }
{ V _t932 = GetIdx(_t929, 1D);
y_933 = _t932; }
}
return PushC(o_873, ref _mc935[66], Call(box_11, V.Undef, ((V)(((-40D) + (ToNum(i_928) * 0.8)))), ((V)(((TY_865 + 2.2) + (ToNum(i_928) * 0.6)))), ((V)(4D)), ((V)(16D)), ((V)(0.6)), ((V)(10D)), col_931, Call(PL_40, V.Undef, Lit(ref _sh[79], _ln[79], ((V)(0.2)), y_933))));
}, 2, "", true));
InvokeC(o_873, "push", ref _mc913[68], Call(arcW_16, V.Undef, ((V)((-22D))), ((V)((TY_865 + 2.2))), ((V)(8D)), ((V)(2D)), ((V)(2D)), ((V)(0.5)), ((V)(0.5)), ((V)(0D)), ((V)((2D * PI_22))), CH_24, Call(M__38, V.Undef, Lit(ref _sh[80], _ln[80], ((V)(10D))))), Call(box_11, V.Undef, ((V)((-18.6))), ((V)((TY_865 + 2.2))), ((V)(9.4)), ((V)(4.6)), ((V)(0.5)), ((V)(1.6)), ((V)("#c9a14a")), Call(M__38, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(0.3)), ((V)(0.4))))));
return o_873;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[51]);
SetC(N_21, "iron22", Fn((V _arrowThis943, int _argc936, V S_942, V _a939, V _a940, V _a941, V[] _rest937) => {
V IR_944 = default;
V GL_945 = default;
double W_946 = 0;
double Dp_947 = 0;
double H_948 = 0;
IR_944 = ((V)("#25262a"));
GL_945 = ((V)("#cfe6ee"));
W_946 = 118D;
Dp_947 = 28D;
H_948 = 56D;
return Lit(ref _sh[93], _ln[93], ((V)((W_946 + 4D))), ((V)((Dp_947 + 4D))), ((V)((H_948 + 1.2))), ((V)(66D)), Fn((V _arrowThis955, int _argc949, V _a951, V _a952, V _a953, V _a954, V[] _rest950) => {
MC[] _mc971 = _mc;
V o_956 = default;
V BK_957 = default;
o_956 = Arr();
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc971[70], Fn((V _arrowThis969, int _argc958, V _a960, V _a961, V _a962, V _a963, V[] _rest959) => {
MC[] _mc970 = _mc;
V sx_966 = default;
V sz_968 = default;
{ V _t964 = ListOf(_a960);
{ V _t965 = GetIdx(_t964, 0D);
sx_966 = _t965; }
{ V _t967 = GetIdx(_t964, 1D);
sz_968 = _t967; }
}
return PushC(o_956, ref _mc970[69], Call(box_11, V.Undef, ((V)((ToNum(sx_966) * ((W_946 / 2D) - 1D)))), ((V)(0D)), ((V)((ToNum(sz_968) * ((Dp_947 / 2D) - 1D)))), ((V)(1.8)), ((V)(H_948)), ((V)(1.8)), IR_944, Call(M__38, V.Undef, Lit(ref _sh[83], _ln[83], ((V)(0.3))))));
}, 1, "", true));
InvokeC(Arr(((V)((H_948 - 2D))), ((V)(11D))), "forEach", ref _mc971[75], Fn((V _arrowThis979, int _argc972, V y_978, V _a975, V _a976, V _a977, V[] _rest973) => {
MC[] _mc989 = _mc;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc989[72], Fn((V _arrowThis987, int _argc980, V sz_986, V _a983, V _a984, V _a985, V[] _rest981) => {
MC[] _mc988 = _mc;
return PushC(o_956, ref _mc988[71], Call(slabX_15, V.Undef, ((V)(0D)), y_978, ((V)((ToNum(sz_986) * ((Dp_947 / 2D) - 1D)))), ((V)((W_946 - 3.6))), ((V)(1.8)), ((V)(1.4)), IR_944, Call(M__38, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(0.3))))));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc989[74], Fn((V _arrowThis997, int _argc990, V sx_996, V _a993, V _a994, V _a995, V[] _rest991) => {
MC[] _mc998 = _mc;
return PushC(o_956, ref _mc998[73], Call(box_11, V.Undef, ((V)((ToNum(sx_996) * ((W_946 / 2D) - 1D)))), y_978, ((V)(0D)), ((V)(1.4)), ((V)(1.8)), ((V)((Dp_947 - 3.6))), IR_944, Call(M__38, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(0.3))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_956, "push", ref _mc971[76], Call(box_11, V.Undef, ((V)(0D)), ((V)(12.8)), ((V)(0D)), ((V)((W_946 - 4D))), ((V)(0.9)), ((V)((Dp_947 - 4D))), GL_945, Lit(ref _sh[86], _ln[86], ((V)(0.8)), ((V)(0.42)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(H_948)), ((V)(0D)), ((V)((W_946 + 2D))), ((V)(1.2)), ((V)((Dp_947 + 2D))), GL_945, Lit(ref _sh[87], _ln[87], ((V)(1D)), ((V)(0.45)), ((V)(1D)))));
BK_957 = Call(cyl_12, V.Undef, ((V)((-30D))), ((V)(13.7)), ((V)(0D)), ((V)(9D)), ((V)(9D)), ((V)("#c9a06a")), Call(F__39, V.Undef, Lit(ref _sh[88], _ln[88], ((V)(20D)), ((V)(0D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D)))))));
PushC(o_956, ref _mc971[77], BK_957);
Call(Call(glue_48, V.Undef, o_956), V.Undef, BK_957, Arr(Call(band_50, V.Undef, ((V)((-30D))), ((V)(18D)), ((V)(0D)), ((V)(9.05)), ((V)(1.4)), ((V)("#8a6440"))), Call(band_50, V.Undef, ((V)((-30D))), ((V)(21.6)), ((V)(0D)), ((V)(9.05)), ((V)(1D)), ((V)("#8a6440")))));
InvokeC(Arr(Arr(((V)("#2f5a8a")), ((V)(0D))), Arr(((V)("#e0b04c")), ((V)(0.1))), Arr(((V)("#c4643a")), ((V)((-0.08))))), "forEach", ref _mc971[80], Fn((V _arrowThis1011, int _argc999, V _a1001, V i_1005, V _a1003, V _a1004, V[] _rest1000) => {
MC[] _mc1021 = _mc;
V col_1008 = default;
V y_1010 = default;
{ V _t1006 = ListOf(_a1001);
{ V _t1007 = GetIdx(_t1006, 0D);
col_1008 = _t1007; }
{ V _t1009 = GetIdx(_t1006, 1D);
y_1010 = _t1009; }
}
return InvokeC(Call(book_54, V.Undef, ((V)(26D)), ((V)((13.7 + (ToNum(i_1005) * 2.6)))), ((V)(0D)), ((V)(22D)), ((V)(2.6)), ((V)(15D)), col_1008, y_1010), "forEach", ref _mc1021[79], Fn((V _arrowThis1019, int _argc1012, V s_1018, V _a1015, V _a1016, V _a1017, V[] _rest1013) => {
MC[] _mc1020 = _mc;
return PushC(o_956, ref _mc1020[78], s_1018);
}, 1, "", true));
}, 2, "", true));
InvokeC(o_956, "push", ref _mc971[81], Call(box_11, V.Undef, ((V)(28D)), ((V)((H_948 + 1.2))), ((V)(0D)), ((V)(20D)), ((V)(0.9)), ((V)(11D)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[89], _ln[89], ((V)(1.2))))), Call(arcW_16, V.Undef, ((V)(25D)), ((V)((H_948 + 2.1))), ((V)(0D)), ((V)(1.8)), ((V)(1.8)), ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)((2D * PI_22))), CH_24, Call(M__38, V.Undef, Lit(ref _sh[90], _ln[90], ((V)(10D))))), Call(box_11, V.Undef, ((V)(28.6)), ((V)((H_948 + 2.1))), ((V)(1.4)), ((V)(4.4)), ((V)(0.5)), ((V)(1.4)), ((V)("#c9a14a")), Call(M__38, V.Undef, Lit(ref _sh[91], _ln[91], ((V)(0.3)), ((V)(0.6))))));
PushC(o_956, ref _mc971[82], Call(cyl_12, V.Undef, ((V)((-34D))), ((V)((H_948 + 1.2))), ((V)((-2D))), ((V)(4.2)), ((V)(6D)), ((V)("#f2efe8")), Lit(ref _sh[92], _ln[92], ((V)(16D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D)))))));
Call(sprig_56, V.Undef, o_956, ((V)((-34D))), ((V)((H_948 + 7D))), ((V)((-2D))), Call(R0_46, V.Undef, ((V)("suc"))), V.Null, ((V)(6D)));
return o_956;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[52]);
SetC(N_21, "rattan22", Fn((V _arrowThis1029, int _argc1022, V S_1028, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
V TK_1030 = default;
V TL_1031 = default;
V TD_1032 = default;
V CANE_1033 = default;
double W_1034 = 0;
double Dp_1035 = 0;
double BY_1036 = 0;
double BH_1037 = 0;
TK_1030 = ((V)("#a8683a"));
TL_1031 = Call(shade_18, V.Undef, TK_1030, ((V)(1.14)));
TD_1032 = Call(shade_18, V.Undef, TK_1030, ((V)(0.74)));
CANE_1033 = ((V)("#dcb47a"));
W_1034 = 132D;
Dp_1035 = 36D;
BY_1036 = 14D;
BH_1037 = 40D;
return Lit(ref _sh[106], _ln[106], ((V)((W_1034 + 6D))), ((V)((Dp_1035 + 6D))), ((V)(((BY_1036 + BH_1037) + 2.4))), ((V)(76D)), Fn((V _arrowThis1044, int _argc1038, V _a1040, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
MC[] _mc1063 = _mc;
V o_1045 = default;
V on_1046 = default;
V BD_1047 = default;
double TY_1048 = 0;
V VS_1049 = default;
o_1045 = Arr();
on_1046 = Call(glue_48, V.Undef, o_1045);
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1063[84], Fn((V _arrowThis1061, int _argc1050, V _a1052, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
MC[] _mc1062 = _mc;
V sx_1058 = default;
V sz_1060 = default;
{ V _t1056 = ListOf(_a1052);
{ V _t1057 = GetIdx(_t1056, 0D);
sx_1058 = _t1057; }
{ V _t1059 = GetIdx(_t1056, 1D);
sz_1060 = _t1059; }
}
return PushC(o_1045, ref _mc1062[83], Call(cyl_12, V.Undef, ((V)((ToNum(sx_1058) * ((W_1034 / 2D) - 6D)))), ((V)(0D)), ((V)((ToNum(sz_1060) * ((Dp_1035 / 2D) - 5D)))), ((V)(2.6)), ((V)(BY_1036)), TD_1032, Call(W__37, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(BY_1036)), ((V)(0D)), ((V)(1D))))))));
}, 1, "", true));
BD_1047 = Call(box_11, V.Undef, ((V)(0D)), ((V)(BY_1036)), ((V)(0D)), ((V)(W_1034)), ((V)(BH_1037)), ((V)(Dp_1035)), TK_1030, Call(W__37, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(1.4)))));
PushC(o_1045, ref _mc1063[85], BD_1047);
PushC(o_1045, ref _mc1063[86], Call(box_11, V.Undef, ((V)(0D)), ((V)((BY_1036 + BH_1037))), ((V)(0D)), ((V)((W_1034 + 2D))), ((V)(2.4)), ((V)((Dp_1035 + 2D))), TL_1031, Call(W__37, V.Undef, Lit(ref _sh[96], _ln[96], ((V)(1.2))))));
InvokeC(Arr(((V)((-43D))), ((V)(43D))), "forEach", ref _mc1063[89], Fn((V _arrowThis1071, int _argc1064, V x_1070, V _a1067, V _a1068, V _a1069, V[] _rest1065) => {
MC[] _mc1092 = _mc;
V FR_1072 = default;
V CN_1073 = default;
double hw_1074 = 0;
double hh_1075 = 0;
double cy_1076 = 0;
double zf_1077 = 0;
V L_1078 = default;
FR_1072 = CallT(on_1046, V.Undef, BD_1047, Arr(Call(box_11, V.Undef, x_1070, ((V)((BY_1036 + 3D))), ((V)(((Dp_1035 / 2D) + 0.05))), ((V)(42D)), ((V)((BH_1037 - 6D))), ((V)(0.8)), TD_1032, Call(W__37, V.Undef, Lit(ref _sh[97], _ln[97], ((V)(0.5)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
CN_1073 = CallT(on_1046, V.Undef, FR_1072, Arr(Call(box_11, V.Undef, x_1070, ((V)((BY_1036 + 5.4))), ((V)(((Dp_1035 / 2D) + 0.85))), ((V)(36.4)), ((V)((BH_1037 - 10.8))), ((V)(0.3)), CANE_1033, Lit(ref _sh[98], _ln[98], ((V)(0.3)), ((V)("fab"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
hw_1074 = 18.2;
hh_1075 = ((BH_1037 - 10.8) / 2D);
cy_1076 = ((BY_1036 + 5.4) + hh_1075);
zf_1077 = ((Dp_1035 / 2D) + 1.25);
L_1078 = Arr();
{
V k_1079 = default;
k_1079 = ((V)(((-hw_1074) - hh_1075)));
while (true) {
V k_1079_it = k_1079;
if (!(LeN(k_1079_it, (hw_1074 + hh_1075)))) break;
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _mc1092[88], Fn((V _arrowThis1088, int _argc1081, V sg_1087, V _a1084, V _a1085, V _a1086, V[] _rest1082) => {
MC[] _mc1091 = _mc;
double u0_1089 = 0;
double u1_1090 = 0;
u0_1089 = Max((-hw_1074), (ToNum(k_1079_it) - hh_1075));
u1_1090 = Min(hw_1074, ToNum(Add(k_1079_it, ((V)(hh_1075)))));
if (((u1_1090 - u0_1089) < 1D)) {
return default;
}
PushC(L_1078, ref _mc1091[87], Call(rod_30, V.Undef, Arr(Add(x_1070, ((V)(u0_1089))), ((V)((cy_1076 + (ToNum(sg_1087) * (u0_1089 - ToNum(k_1079_it)))))), ((V)(zf_1077))), Arr(Add(x_1070, ((V)(u1_1090))), ((V)((cy_1076 + (ToNum(sg_1087) * (u1_1090 - ToNum(k_1079_it)))))), ((V)(zf_1077))), ((V)(0.24)), Call(shade_18, V.Undef, CANE_1033, ((V)(0.72))), Lit(ref _sh[99], _ln[99], ((V)(4D)), ((V)(1D)))));
return default;
}, 1, "", true));
k_1079 = k_1079_it;
k_1079 = Add(k_1079, ((V)(3.4)));
}
}
Call(on_1046, V.Undef, CN_1073, L_1078, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1046, V.Undef, FR_1072, Arr(Call(box_11, V.Undef, Add(x_1070, ((V)((LtN(x_1070, 0D) ? 18D : (-18D))))), ((V)((BY_1036 + 18D))), ((V)(((Dp_1035 / 2D) + 0.85))), ((V)(1.2)), ((V)(6D)), ((V)(0.8)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[100], _ln[100], ((V)(0.4)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1100, int _argc1093, V i_1099, V _a1096, V _a1097, V _a1098, V[] _rest1094) => {
V DR_1101 = default;
DR_1101 = CallT(on_1046, V.Undef, BD_1047, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(((BY_1036 + 3D) + (ToNum(i_1099) * 11.4)))), ((V)(((Dp_1035 / 2D) + 0.05))), ((V)(40D)), ((V)(10.4)), ((V)(0.8)), TL_1031, Call(W__37, V.Undef, Lit(ref _sh[101], _ln[101], ((V)(0.4)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1046, V.Undef, DR_1101, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(((BY_1036 + 7.6) + (ToNum(i_1099) * 11.4)))), ((V)(((Dp_1035 / 2D) + 1.25))), ((V)(10D)), ((V)(1.2)), ((V)(0.8)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[102], _ln[102], ((V)(0.4)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
TY_1048 = ((BY_1036 + BH_1037) + 2.4);
VS_1049 = Call(cyl_12, V.Undef, ((V)((-44D))), ((V)(TY_1048)), ((V)((-4D))), ((V)(5.6)), ((V)(16D)), ((V)("#efe7da")), Lit(ref _sh[103], _ln[103], ((V)(18D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.6))))));
PushC(o_1045, ref _mc1063[90], VS_1049);
Call(rep_43, V.Undef, ((V)(5D)), Fn((V _arrowThis1109, int _argc1102, V i_1108, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
double a_1110 = 0;
V tp_1111 = default;
a_1110 = ((-0.5) + (ToNum(i_1108) * 0.25));
tp_1111 = Arr(((V)(((-44D) + (FdLibm.Sin(a_1110) * 18D)))), ((V)(((TY_1048 + 38D) + (FdLibm.Cos(ToNum(i_1108)) * 3D)))), ((V)(((-4D) + (NumTruthy((ToNum(i_1108) % 2D)) ? 3D : (-3D))))));
Call(on_1046, V.Undef, VS_1049, Arr(Call(rod_30, V.Undef, Arr(((V)((-44D))), ((V)((TY_1048 + 14D))), ((V)((-4D)))), tp_1111, ((V)(0.35)), ((V)("#c9b48a")), Lit(ref _sh[104], _ln[104], ((V)(4D)))), Call(ball_13, V.Undef, GetI(tp_1111, 0), ((V)((ToNum(GetI(tp_1111, 1)) - 2D))), GetI(tp_1111, 2), ((V)(3.6)), ((V)("#efe2c4")), Call(F__39, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(2D)), ((V)(0.8)), ((V)(4D)), ((V)(10D)), ((V)(0D)))))));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)("#2f4f5a")), ((V)(0.05))), Arr(((V)("#e8dcc4")), ((V)((-0.06)))), Arr(((V)("#b44a3a")), ((V)(0.12)))), "forEach", ref _mc1063[93], Fn((V _arrowThis1124, int _argc1112, V _a1114, V i_1118, V _a1116, V _a1117, V[] _rest1113) => {
MC[] _mc1134 = _mc;
V col_1121 = default;
V y_1123 = default;
{ V _t1119 = ListOf(_a1114);
{ V _t1120 = GetIdx(_t1119, 0D);
col_1121 = _t1120; }
{ V _t1122 = GetIdx(_t1119, 1D);
y_1123 = _t1122; }
}
return InvokeC(Call(book_54, V.Undef, ((V)(40D)), ((V)((TY_1048 + (ToNum(i_1118) * 3D)))), ((V)(2D)), ((V)(24D)), ((V)(3D)), ((V)(17D)), col_1121, y_1123), "forEach", ref _mc1134[92], Fn((V _arrowThis1132, int _argc1125, V s_1131, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
MC[] _mc1133 = _mc;
return PushC(o_1045, ref _mc1133[91], s_1131);
}, 1, "", true));
}, 2, "", true));
return o_1045;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[53]);
SetC(N_21, "burl22", Fn((V _arrowThis1142, int _argc1135, V S_1141, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
V BU_1143 = default;
double W_1144 = 0;
double Dp_1145 = 0;
double TY_1146 = 0;
BU_1143 = ((V)("#a2653a"));
W_1144 = 124D;
Dp_1145 = 34D;
TY_1146 = 52D;
return Lit(ref _sh[120], _ln[120], ((V)((W_1144 + 4D))), ((V)((Dp_1145 + 4D))), ((V)((TY_1146 + 4D))), ((V)(70D)), Fn((V _arrowThis1153, int _argc1147, V _a1149, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
MC[] _mc1176 = _mc;
V o_1154 = default;
V on_1155 = default;
V R_1156 = default;
V TP_1157 = default;
o_1154 = Arr();
on_1155 = Call(glue_48, V.Undef, o_1154);
R_1156 = Call(R0_46, V.Undef, ((V)("burl")));
InvokeC(Arr(((V)((-52D))), ((V)(52D))), "forEach", ref _mc1176[97], Fn((V _arrowThis1165, int _argc1158, V x_1164, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
MC[] _mc1175 = _mc;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1175[95], Fn((V _arrowThis1173, int _argc1166, V sz_1172, V _a1169, V _a1170, V _a1171, V[] _rest1167) => {
MC[] _mc1174 = _mc;
return PushC(o_1154, ref _mc1174[94], Call(box_11, V.Undef, x_1164, ((V)(2.4)), ((V)((ToNum(sz_1172) * 13D))), ((V)(2.6)), ((V)((TY_1146 - 2.4))), ((V)(2.6)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(0.6)), ((V)(1D))))));
}, 1, "", true));
InvokeC(o_1154, "push", ref _mc1175[96], Call(box_11, V.Undef, x_1164, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)(2.4)), ((V)(30D)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[108], _ln[108], ((V)(0.6)), ((V)(1D))))), Call(box_11, V.Undef, x_1164, ((V)((TY_1146 - 3D))), ((V)(0D)), ((V)(2.6)), ((V)(2.4)), ((V)(24D)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[109], _ln[109], ((V)(0.5))))));
return default;
}, 1, "", true));
PushC(o_1154, ref _mc1176[98], Call(slabX_15, V.Undef, ((V)(0D)), ((V)(9D)), ((V)((-13D))), ((V)(101D)), ((V)(2D)), ((V)(2D)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[110], _ln[110], ((V)(0.5)), ((V)(1D))))));
TP_1157 = Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_1146)), ((V)(0D)), ((V)(W_1144)), ((V)(4D)), ((V)(Dp_1145)), BU_1143, Call(W__37, V.Undef, Lit(ref _sh[111], _ln[111], ((V)(2D)), ((V)(1.2)))));
PushC(o_1154, ref _mc1176[99], TP_1157);
Call(on_1155, V.Undef, TP_1157, Call(rep_43, V.Undef, ((V)(22D)), Fn((V _arrowThis1184, int _argc1177, V i_1183, V _a1180, V _a1181, V _a1182, V[] _rest1178) => {
double x_1185 = 0;
double z_1186 = 0;
double s_1187 = 0;
x_1185 = ((ToNum(Call(R_1156, V.Undef)) - 0.5) * (W_1144 - 14D));
z_1186 = ((ToNum(Call(R_1156, V.Undef)) - 0.5) * (Dp_1145 - 8D));
s_1187 = (1.4 + (ToNum(Call(R_1156, V.Undef)) * 2.6));
return Call(cyl_12, V.Undef, ((V)(x_1185)), ((V)((TY_1146 + 4.02))), ((V)(z_1186)), ((V)((s_1187 * 1.4))), ((V)(0.08)), GetIdx(Arr(((V)("#6e3a1c")), ((V)("#c98c56")), ((V)("#7f4724")), ((V)("#b57540"))), (ToNum(i_1183) % 4D)), Lit(ref _sh[112], _ln[112], ((V)(10D)), ((V)(s_1187)), ((V)(1D)), ((V)(0.7))));
return default;
}, 1, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_1155, V.Undef, TP_1157, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)((TY_1146 + 1D))), ((V)(((Dp_1145 / 2D) + 0.05))), ((V)((W_1144 - 4D))), ((V)(1.4)), ((V)(0.3)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
PushC(o_1154, ref _mc1176[100], Call(rod_30, V.Undef, Arr(((V)((-56D))), ((V)((TY_1146 + 9.6))), ((V)((-15D)))), Arr(((V)(56D)), ((V)((TY_1146 + 9.6))), ((V)((-15D)))), ((V)(0.6)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[114], _ln[114], ((V)(6D))))));
Call(rep_43, V.Undef, ((V)(5D)), Fn((V _arrowThis1195, int _argc1188, V i_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
MC[] _mc1196 = _mc;
return PushC(o_1154, ref _mc1196[101], Call(rod_30, V.Undef, Arr(((V)(((-56D) + (ToNum(i_1194) * 28D)))), ((V)((TY_1146 + 4D))), ((V)((-15D)))), Arr(((V)(((-56D) + (ToNum(i_1194) * 28D)))), ((V)((TY_1146 + 9.6))), ((V)((-15D)))), ((V)(0.45)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(5D))))));
}, 1, "", true));
PushC(o_1154, ref _mc1176[102], Call(cyl_12, V.Undef, ((V)((-34D))), ((V)((TY_1146 + 4D))), ((V)(2D)), ((V)(9D)), ((V)(4.6)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(20D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(2.4)), ((V)(0D)), ((V)(0.9))), Arr(((V)(4.6)), ((V)(0D)), ((V)(1D))))))));
Call(rep_43, V.Undef, ((V)(4D)), Fn((V _arrowThis1204, int _argc1197, V i_1203, V _a1200, V _a1201, V _a1202, V[] _rest1198) => {
MC[] _mc1205 = _mc;
return PushC(o_1154, ref _mc1205[103], Call(ball_13, V.Undef, ((V)(((-34D) + (NumTruthy((ToNum(i_1203) % 2D)) ? 3D : (-3D))))), ((V)((TY_1146 + 7D))), ((V)((2D + (GtN(i_1203, 1D) ? 2.6 : (-2.6))))), ((V)(2.6)), GetK(Arr(((V)("#e0b04c")), ((V)("#d9663a")), ((V)("#e86fa8")), ((V)("#4f9a4a"))), i_1203), Lit(ref _sh[117], _ln[117], ((V)(4D)), ((V)(10D)))));
}, 1, "", true));
InvokeC(o_1154, "push", ref _mc1176[104], Call(cyl_12, V.Undef, ((V)(36D)), ((V)((TY_1146 + 4D))), ((V)((-2D))), ((V)(3D)), ((V)(3D)), ((V)("#2a2b30")), Lit(ref _sh[118], _ln[118], ((V)(12D)))), Call(ball_13, V.Undef, ((V)(36D)), ((V)((TY_1146 + 7D))), ((V)((-2D))), ((V)(7D)), ((V)("#e9e3d8")), Lit(ref _sh[119], _ln[119], ((V)(5D)), ((V)(16D)), ((V)("cer")))));
InvokeC(Arr(Arr(((V)("#1f3a4a")), ((V)(0D))), Arr(((V)("#e0d4b8")), ((V)(0.08)))), "forEach", ref _mc1176[107], Fn((V _arrowThis1218, int _argc1206, V _a1208, V i_1212, V _a1210, V _a1211, V[] _rest1207) => {
MC[] _mc1228 = _mc;
V col_1215 = default;
V y_1217 = default;
{ V _t1213 = ListOf(_a1208);
{ V _t1214 = GetIdx(_t1213, 0D);
col_1215 = _t1214; }
{ V _t1216 = GetIdx(_t1213, 1D);
y_1217 = _t1216; }
}
return InvokeC(Call(book_54, V.Undef, ((V)(10D)), ((V)(((TY_1146 + 4D) + (ToNum(i_1212) * 3.2)))), ((V)(4D)), ((V)(26D)), ((V)(3.2)), ((V)(18D)), col_1215, y_1217), "forEach", ref _mc1228[106], Fn((V _arrowThis1226, int _argc1219, V s_1225, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
MC[] _mc1227 = _mc;
return PushC(o_1154, ref _mc1227[105], s_1225);
}, 1, "", true));
}, 2, "", true));
return o_1154;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[54]);
SetC(N_21, "liquid22", Fn((V _arrowThis1236, int _argc1229, V S_1235, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
double W_1237 = 0;
double Dp_1238 = 0;
double TY_1239 = 0;
V leg_1240 = default;
W_1237 = 120D;
Dp_1238 = 32D;
TY_1239 = 46D;
leg_1240 = FnTup((V _arrowThis1248, int _argc1241, V sx_1247, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
return new Tup(Call(loft_26, V.Undef, Arr(Arr(((V)(0D)), ((V)((ToNum(sx_1247) * 36D))), ((V)(0D)), ((V)(15D)), ((V)(10D))), Arr(((V)(2.4)), ((V)((ToNum(sx_1247) * 36D))), ((V)(0D)), ((V)(14D)), ((V)(9.4))), Arr(((V)(5D)), ((V)((ToNum(sx_1247) * 35D))), ((V)(0D)), ((V)(9D)), ((V)(6.4)))), CH_24, Lit(ref _sh[121], _ln[121], ((V)(22D)), ((V)(1D)), ((V)("metal")))), Call(loft_26, V.Undef, Arr(Arr(((V)(5D)), ((V)((ToNum(sx_1247) * 35D))), ((V)(0D)), ((V)(8.4)), ((V)(6D))), Arr(((V)(16D)), ((V)((ToNum(sx_1247) * 31.6))), ((V)(1D)), ((V)(4.4)), ((V)(3.6))), Arr(((V)(28D)), ((V)((ToNum(sx_1247) * 30.6))), ((V)(0D)), ((V)(3.8)), ((V)(3.2)))), CH_24, Lit(ref _sh[122], _ln[122], ((V)(18D)), ((V)(1D)), ((V)("metal")))), Call(loft_26, V.Undef, Arr(Arr(((V)(28D)), ((V)((ToNum(sx_1247) * 30.6))), ((V)(0D)), ((V)(3.8)), ((V)(3.2))), Arr(((V)(37D)), ((V)((ToNum(sx_1247) * 33D))), ((V)((-1D))), ((V)(7D)), ((V)(5D))), Arr(((V)(43D)), ((V)((ToNum(sx_1247) * 36D))), ((V)(0D)), ((V)(13D)), ((V)(8.6))), Arr(((V)(46D)), ((V)((ToNum(sx_1247) * 37D))), ((V)(0D)), ((V)(16D)), ((V)(10.4)))), CH_24, Lit(ref _sh[123], _ln[123], ((V)(22D)), ((V)(1D)), ((V)("metal")))));
}, 1, "", true);
return Lit(ref _sh[130], _ln[130], ((V)((W_1237 + 4D))), ((V)((Dp_1238 + 6D))), ((V)((TY_1239 + 4.6))), ((V)(66D)), Fn((V _arrowThis1255, int _argc1249, V _a1251, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
MC[] _mc1266 = _mc;
V o_1256 = default;
o_1256 = Arr();
InvokeC(InvokeC(Call(leg_1240, V.Undef, ((V)((-1D)))), "concat", ref _mc1266[109], Call(leg_1240, V.Undef, ((V)(1D)))), "forEach", ref _mc1266[110], Fn((V _arrowThis1264, int _argc1257, V s_1263, V _a1260, V _a1261, V _a1262, V[] _rest1258) => {
MC[] _mc1265 = _mc;
return PushC(o_1256, ref _mc1265[108], s_1263);
}, 1, "", true));
PushC(o_1256, ref _mc1266[111], Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_1239)), ((V)(0D)), ((V)(W_1237)), ((V)(4.6)), ((V)(Dp_1238)), CH_24, Lit(ref _sh[124], _ln[124], ((V)(14D)), ((V)(1D)), ((V)("metal")), ((V)(2D)))));
InvokeC(o_1256, "push", ref _mc1266[112], Call(cyl_12, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(18D)), ((V)(5.4)), ((V)(0.4)), CH_24, Lit(ref _sh[125], _ln[125], ((V)(16D)), ((V)(3D)), ((V)(1D)), ((V)("metal")))), Call(cyl_12, V.Undef, ((V)((-48D))), ((V)(0D)), ((V)(12D)), ((V)(3D)), ((V)(0.3)), CH_24, Lit(ref _sh[126], _ln[126], ((V)(12D)), ((V)(1.8)), ((V)(1D)), ((V)("metal")))));
InvokeC(o_1256, "push", ref _mc1266[113], Call(ball_13, V.Undef, ((V)((-20D))), ((V)((TY_1239 + 4.6))), ((V)((-4D))), ((V)(6D)), ((V)("#2a2b30")), Lit(ref _sh[127], _ln[127], ((V)(5D)), ((V)(16D)), ((V)(1.1)))), Call(ball_13, V.Undef, ((V)(24D)), ((V)((TY_1239 + 4.6))), ((V)((-6D))), ((V)(3.6)), CH_24, Lit(ref _sh[128], _ln[128], ((V)(4D)), ((V)(12D)), ((V)(1.6)), ((V)("metal")))));
return o_1256;
return default;
}, 0, "build", true), Fn((V _arrowThis1274, int _argc1267, V c_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
MC[] _mc1281 = _mc;
IC[] _ic1280 = _ic;
V k_1275 = default;
V a_1276 = default;
V b_1277 = default;
V M_1278 = default;
JsStrBuf f_1279 = null;
k_1275 = GetC(c_1273, "k", ref _ic1280[55]);
a_1276 = InvokeC(c_1273, "p", ref _mc1281[114], ((V)(14D)), ((V)((TY_1239 + 0.4))), ((V)(17.4)));
b_1277 = InvokeC(c_1273, "p", ref _mc1281[115], ((V)(14D)), ((V)(0.6)), ((V)(18D)));
M_1278 = Call(TOP_53, V.Undef, c_1273, ((V)((TY_1239 + 4.62))));
f_1279 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"").V(M_1278).S("\"><g clip-path=\"url(#q22lc)\"><rect x=\"-80\" y=\"-18\" width=\"22\" height=\"36\" fill=\"url(#q22ls)\" transform=\"skewX(-25)\">").V(Call(an_35, V.Undef, ((V)("x")), ((V)("-80;80")), ((V)(4.2)))).S("</rect>").V(InvokeC(Call(rep_43, V.Undef, ((V)(2D)), Fn((V _arrowThis1289, int _argc1282, V i_1288, V _a1285, V _a1286, V _a1287, V[] _rest1283) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"6\" cy=\"2\" rx=\"1\" ry=\"1\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0\">").V(Call(an_35, V.Undef, ((V)("rx")), ((V)("1;14")), ((V)(3D)), ((V)(((-ToNum(i_1288)) * 1.5))))).V(Call(an_35, V.Undef, ((V)("ry")), ((V)("1;9")), ((V)(3D)), ((V)(((-ToNum(i_1288)) * 1.5))))).V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(3D)), ((V)(((-ToNum(i_1288)) * 1.5))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc1281[116], ((V)("")))).S("</g></g>").End());
f_1279.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetI(a_1276, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(a_1276, 1))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((1D * ToNum(k_1275)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((1.4 * ToNum(k_1275)))))).S("\" fill=\"").V(CH_24).S("\" stroke=\"#8a949c\" stroke-width=\"0.3\" opacity=\"0\">").V(Call(an_35, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(a_1276, 1))).S(";").V(Call(f1_20, V.Undef, GetI(a_1276, 1))).S(";").V(Call(f1_20, V.Undef, GetI(b_1277, 1))).End())), ((V)(3.2)))).V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), ((V)(3.2)))).S("</ellipse>");
f_1279.V(InvokeC(Call(ell_52, V.Undef, c_1273, b_1277, ((V)(1D)), ((V)(1D)), ((V)("none")), Add(Add(Call(an_35, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)((1D * ToNum(k_1275)))))).S(";").V(Call(f1_20, V.Undef, ((V)((1D * ToNum(k_1275)))))).S(";").V(Call(f1_20, V.Undef, ((V)((7D * ToNum(k_1275)))))).End())), ((V)(3.2))), Call(an_35, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1275)))))).S(";").V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1275)))))).S(";").V(Call(f1_20, V.Undef, ((V)((3D * ToNum(k_1275)))))).End())), ((V)(3.2)))), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;0;0.8;0")), ((V)(3.2))))), "replace", ref _mc1281[117], ((V)("fill=\"none\"")), ((V)("fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\""))));
return Lit(ref _sh[129], _ln[129], ((V)("<clipPath id=\"q22lc\"><rect x=\"-60\" y=\"-16\" width=\"120\" height=\"32\" rx=\"14\"/></clipPath><linearGradient id=\"q22ls\" x1=\"0\" x2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>")), ((V)(f_1279.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[56]);
SetC(N_21, "spool22", Fn((V _arrowThis1297, int _argc1290, V S_1296, V _a1293, V _a1294, V _a1295, V[] _rest1291) => {
V PLY_1298 = default;
V DR_1299 = default;
double R_1300 = 0;
double TY_1301 = 0;
PLY_1298 = ((V)("#d6ae78"));
DR_1299 = ((V)("#b98a58"));
R_1300 = 46D;
TY_1301 = 28D;
return Lit(ref _sh[140], _ln[140], ((V)(((2D * R_1300) + 4D))), ((V)(((2D * R_1300) + 4D))), ((V)(1D)), ((V)((TY_1301 + 5D))), ((V)(50D)), Fn((V _arrowThis1308, int _argc1302, V _a1304, V _a1305, V _a1306, V _a1307, V[] _rest1303) => {
MC[] _mc1313 = _mc;
V o_1309 = default;
V on_1310 = default;
V DM_1311 = default;
V TP_1312 = default;
o_1309 = Arr();
on_1310 = Call(glue_48, V.Undef, o_1309);
PushC(o_1309, ref _mc1313[118], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((R_1300 - 2D))), ((V)(5D)), PLY_1298, Call(W__37, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(30D))))));
DM_1311 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(17D)), ((V)((TY_1301 - 5D))), DR_1299, Call(W__37, V.Undef, Lit(ref _sh[132], _ln[132], ((V)(22D)))));
PushC(o_1309, ref _mc1313[119], DM_1311);
Call(on_1310, V.Undef, DM_1311, InvokeC(Arr(((V)(9D)), ((V)(13.4)), ((V)(17.8))), "map", ref _mc1313[120], Fn((V _arrowThis1321, int _argc1314, V y_1320, V _a1317, V _a1318, V _a1319, V[] _rest1315) => {
return Call(band_50, V.Undef, ((V)(0D)), y_1320, ((V)(0D)), ((V)(17.5)), ((V)(4D)), ((V)("#2a2a2e")), Call(PL_40, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(24D)))));
}, 1, "", true)));
TP_1312 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(TY_1301)), ((V)(0D)), ((V)(R_1300)), ((V)(5D)), PLY_1298, Call(W__37, V.Undef, Lit(ref _sh[134], _ln[134], ((V)(34D)))));
PushC(o_1309, ref _mc1313[121], TP_1312);
Call(on_1310, V.Undef, TP_1312, InvokeC(Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)((TY_1301 + 5.02))), ((V)(0D)), ((V)(6D)), ((V)(0.1)), ((V)("#5a3a1a")), Lit(ref _sh[136], _ln[136], ((V)(16D)), ((V)(1D))))), "concat", ref _mc1313[122], Call(rep_43, V.Undef, ((V)(8D)), Fn((V _arrowThis1329, int _argc1322, V i_1328, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
double a_1330 = 0;
a_1330 = (((ToNum(i_1328) * PI_22) / 4D) + 0.2);
return Call(cyl_12, V.Undef, ((V)((FdLibm.Cos(a_1330) * 30D))), ((V)((TY_1301 + 5.02))), ((V)((FdLibm.Sin(a_1330) * 30D))), ((V)(1.6)), ((V)(0.6)), ((V)("#8a8f94")), Call(M__38, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(8D)))));
return default;
}, 1, "", true))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_1310, V.Undef, TP_1312, Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1338, int _argc1331, V i_1337, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
return Call(band_50, V.Undef, ((V)(0D)), ((V)(((TY_1301 + 1.2) + (ToNum(i_1337) * 1.3)))), ((V)(0D)), ((V)((R_1300 + 0.05))), ((V)(0.25)), Call(shade_18, V.Undef, PLY_1298, ((V)(0.74))), Lit(ref _sh[137], _ln[137], ((V)(34D)), ((V)(1D))));
}, 1, "", true)));
PushC(o_1309, ref _mc1313[123], Call(cyl_12, V.Undef, ((V)(26D)), ((V)((TY_1301 + 5D))), ((V)((-18D))), ((V)(5D)), ((V)(0.6)), ((V)("#c9a87a")), Lit(ref _sh[138], _ln[138], ((V)(14D)))));
Call(mug_55, V.Undef, o_1309, ((V)(26D)), ((V)((TY_1301 + 5.6))), ((V)((-18D))), ((V)("#3f7fc8")));
return o_1309;
return default;
}, 0, "build", true), Fn((V _arrowThis1346, int _argc1339, V c_1345, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
return Lit(ref _sh[139], _ln[139], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(TOP_53, V.Undef, c_1345, ((V)((TY_1301 + 5.04))))).S("\" opacity=\"0.5\"><text x=\"0\" y=\"33\" text-anchor=\"middle\" ").V(FONT_36).S(" font-size=\"5.4\" fill=\"#5a3a1a\" letter-spacing=\"1.2\">SQUISH CABLE CO.</text><text x=\"-24\" y=\"-24\" text-anchor=\"middle\" ").V(FONT_36).S(" font-size=\"4\" fill=\"#5a3a1a\" transform=\"rotate(-30 -24 -24)\">REEL 07</text></g>").End())));
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[57]);
SetC(N_21, "hairpin22", Fn((V _arrowThis1354, int _argc1347, V S_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
V PN_1355 = default;
V BK_1356 = default;
double W_1357 = 0;
double Dp_1358 = 0;
double TY_1359 = 0;
PN_1355 = ((V)("#e2b57e"));
BK_1356 = ((V)("#232428"));
W_1357 = 104D;
Dp_1358 = 52D;
TY_1359 = 32D;
return Lit(ref _sh[151], _ln[151], ((V)((W_1357 + 4D))), ((V)((Dp_1358 + 4D))), ((V)((TY_1359 + 3D))), ((V)(60D)), Fn((V _arrowThis1366, int _argc1360, V _a1362, V _a1363, V _a1364, V _a1365, V[] _rest1361) => {
MC[] _mc1384 = _mc;
V o_1367 = default;
V R_1368 = default;
o_1367 = Arr();
R_1368 = Call(R0_46, V.Undef, ((V)("hp")));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1384[125], Fn((V _arrowThis1380, int _argc1369, V _a1371, V _a1372, V _a1373, V _a1374, V[] _rest1370) => {
MC[] _mc1383 = _mc;
double x_1381 = 0;
double z_1382 = 0;
V sx_1377 = default;
V sz_1379 = default;
{ V _t1375 = ListOf(_a1371);
{ V _t1376 = GetIdx(_t1375, 0D);
sx_1377 = _t1376; }
{ V _t1378 = GetIdx(_t1375, 1D);
sz_1379 = _t1378; }
}
x_1381 = (ToNum(sx_1377) * ((W_1357 / 2D) - 8D));
z_1382 = (ToNum(sz_1379) * ((Dp_1358 / 2D) - 7D));
InvokeC(o_1367, "push", ref _mc1383[124], Call(rod_30, V.Undef, Arr(((V)((x_1381 - 2.4))), ((V)(TY_1359)), ((V)(z_1382))), Arr(((V)(x_1381)), ((V)(0.6)), ((V)(z_1382))), ((V)(0.55)), BK_1356, Call(M__38, V.Undef, Lit(ref _sh[141], _ln[141], ((V)(6D))))), Call(rod_30, V.Undef, Arr(((V)((x_1381 + 2.4))), ((V)(TY_1359)), ((V)(z_1382))), Arr(((V)(x_1381)), ((V)(0.6)), ((V)(z_1382))), ((V)(0.55)), BK_1356, Call(M__38, V.Undef, Lit(ref _sh[142], _ln[142], ((V)(6D))))), Call(ball_13, V.Undef, ((V)(x_1381)), ((V)(0D)), ((V)(z_1382)), ((V)(0.9)), BK_1356, Call(M__38, V.Undef, Lit(ref _sh[143], _ln[143], ((V)(2D)), ((V)(6D))))));
return default;
}, 1, "", true));
InvokeC(o_1367, "push", ref _mc1384[126], Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)((W_1357 - 24D))), ((V)(2.4)), ((V)((Dp_1358 - 17D))), Call(shade_18, V.Undef, PN_1355, ((V)(0.95))), Call(W__37, V.Undef, Lit(ref _sh[144], _ln[144], ((V)(1.2))))), Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_1359)), ((V)(0D)), ((V)(W_1357)), ((V)(3D)), ((V)(Dp_1358)), PN_1355, Call(W__37, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(2D)), ((V)(0.8))))));
InvokeC(Arr(Arr(((V)("#e86f5a")), ((V)(0.1))), Arr(((V)("#3f7fc8")), ((V)((-0.15)))), Arr(((V)("#f2e27a")), ((V)(0.3)))), "forEach", ref _mc1384[128], Fn((V _arrowThis1397, int _argc1385, V _a1387, V i_1391, V _a1389, V _a1390, V[] _rest1386) => {
MC[] _mc1398 = _mc;
V col_1394 = default;
V y_1396 = default;
{ V _t1392 = ListOf(_a1387);
{ V _t1393 = GetIdx(_t1392, 0D);
col_1394 = _t1393; }
{ V _t1395 = GetIdx(_t1392, 1D);
y_1396 = _t1395; }
}
return PushC(o_1367, ref _mc1398[127], Call(box_11, V.Undef, Add(((V)((-26D))), i_1391), ((V)((12.4 + (ToNum(i_1391) * 0.8)))), ((V)(2D)), ((V)(22D)), ((V)(0.8)), ((V)(16D)), col_1394, Call(PL_40, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(0.2)), y_1396))));
}, 2, "", true));
PushC(o_1367, ref _mc1384[129], Call(cyl_12, V.Undef, ((V)(24D)), ((V)(12.4)), ((V)(0D)), ((V)(10D)), ((V)(8D)), ((V)("#c9a06a")), Call(F__39, V.Undef, Lit(ref _sh[147], _ln[147], ((V)(20D)), ((V)(0D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.88))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))))));
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1406, int _argc1399, V i_1405, V _a1402, V _a1403, V _a1404, V[] _rest1400) => {
MC[] _mc1407 = _mc;
return PushC(o_1367, ref _mc1407[130], Call(ball_13, V.Undef, ((V)((21D + (ToNum(i_1405) * 3D)))), ((V)(19.4)), ((V)(((-1D) + ((ToNum(i_1405) % 2D) * 2D)))), ((V)(3.4)), GetK(Arr(((V)("#f2ead8")), ((V)("#9cbf8a")), ((V)("#e0b04c"))), i_1405), Call(F__39, V.Undef, Lit(ref _sh[148], _ln[148], ((V)(4D)), ((V)(10D)), ((V)(0D)), ((V)(0.8))))));
}, 1, "", true));
PushC(o_1367, ref _mc1384[131], Call(cyl_12, V.Undef, ((V)(34D)), ((V)((TY_1359 + 3D))), ((V)((-12D))), ((V)(5D)), ((V)(7D)), ((V)("#d86a4a")), Lit(ref _sh[149], _ln[149], ((V)(16D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D)))))));
Call(sprig_56, V.Undef, o_1367, ((V)(34D)), ((V)((TY_1359 + 10D))), ((V)((-12D))), R_1368, V.Null, ((V)(8D)));
InvokeC(Arr(Arr(((V)((-30D))), ((V)(10D))), Arr(((V)((-20D))), ((V)(14D)))), "forEach", ref _mc1384[133], Fn((V _arrowThis1419, int _argc1408, V _a1410, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
MC[] _mc1420 = _mc;
V x_1416 = default;
V z_1418 = default;
{ V _t1414 = ListOf(_a1410);
{ V _t1415 = GetIdx(_t1414, 0D);
x_1416 = _t1415; }
{ V _t1417 = GetIdx(_t1414, 1D);
z_1418 = _t1417; }
}
return PushC(o_1367, ref _mc1420[132], Call(cyl_12, V.Undef, x_1416, ((V)((TY_1359 + 3D))), z_1418, ((V)(4D)), ((V)(0.6)), ((V)("#3a3b40")), Lit(ref _sh[150], _ln[150], ((V)(14D)))));
}, 1, "", true));
return o_1367;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[58]);
SetC(N_21, "live22", Fn((V _arrowThis1428, int _argc1421, V S_1427, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
V WAL_1429 = default;
V SAP_1430 = default;
V ST_1431 = default;
double TY_1432 = 0;
V outl_1433 = default;
WAL_1429 = ((V)("#6e4226"));
SAP_1430 = ((V)("#d9b07c"));
ST_1431 = ((V)("#232428"));
TY_1432 = 26.4;
outl_1433 = Fn((V _arrowThis1443, int _argc1434, V a_1440, V b_1441, V g_1442, V _a1439, V[] _rest1435) => {
return Call(rep_43, V.Undef, ((V)(32D)), FnTup((V _arrowThis1451, int _argc1444, V i_1450, V _a1447, V _a1448, V _a1449, V[] _rest1445) => {
double t_1452 = 0;
double c_1453 = 0;
double s_1454 = 0;
double ex_1455 = 0;
double w_1456 = 0;
t_1452 = (((ToNum(i_1450) / 32D) * 2D) * PI_22);
c_1453 = FdLibm.Cos(t_1452);
s_1454 = FdLibm.Sin(t_1452);
ex_1455 = 0.32;
w_1456 = (1D + ((ToNum(g_1442) * ((0.05 * FdLibm.Sin(((5D * t_1452) + 1D))) + (0.03 * FdLibm.Sin(((9D * t_1452) + 2D))))) * System.Math.Abs(s_1454)));
return new Tup(((V)(((ToNum(a_1440) * Sign(c_1453)) * Pow(System.Math.Abs(c_1453), ex_1455)))), ((V)((((ToNum(b_1441) * w_1456) * Sign(s_1454)) * Pow(System.Math.Abs(s_1454), 0.8)))));
return default;
}, 1, "", true));
}, 3, "", true);
return Lit(ref _sh[161], _ln[161], ((V)(118D)), ((V)(62D)), ((V)((TY_1432 + 4D))), ((V)(60D)), Fn((V _arrowThis1463, int _argc1457, V _a1459, V _a1460, V _a1461, V _a1462, V[] _rest1458) => {
MC[] _mc1486 = _mc;
V o_1464 = default;
V on_1465 = default;
V SW_1466 = default;
V HW_1467 = default;
o_1464 = Arr();
on_1465 = Call(glue_48, V.Undef, o_1464);
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _mc1486[137], Fn((V _arrowThis1475, int _argc1468, V x_1474, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
MC[] _mc1485 = _mc;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1485[135], Fn((V _arrowThis1483, int _argc1476, V sz_1482, V _a1479, V _a1480, V _a1481, V[] _rest1477) => {
MC[] _mc1484 = _mc;
return PushC(o_1464, ref _mc1484[134], Call(box_11, V.Undef, x_1474, ((V)(2.4)), ((V)((ToNum(sz_1482) * 20D))), ((V)(3D)), ((V)((TY_1432 - 4.8))), ((V)(3D)), ST_1431, Call(M__38, V.Undef, Lit(ref _sh[152], _ln[152], ((V)(0.5))))));
}, 1, "", true));
InvokeC(o_1464, "push", ref _mc1485[136], Call(box_11, V.Undef, x_1474, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)(2.4)), ((V)(44D)), ST_1431, Call(M__38, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(0.5))))), Call(box_11, V.Undef, x_1474, ((V)((TY_1432 - 2.4))), ((V)(0D)), ((V)(3D)), ((V)(2.4)), ((V)(44D)), ST_1431, Call(M__38, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(0.5))))));
return default;
}, 1, "", true));
SW_1466 = Call(prism_49, V.Undef, Call(outl_1433, V.Undef, ((V)(57D)), ((V)(28D)), ((V)(1D))), ((V)(TY_1432)), ((V)(3D)), SAP_1430, Call(W__37, V.Undef, NewObj(0).V));
PushC(o_1464, ref _mc1486[138], SW_1466);
HW_1467 = CallT(on_1465, V.Undef, SW_1466, Arr(Call(prism_49, V.Undef, Call(outl_1433, V.Undef, ((V)(55D)), ((V)(24.5)), ((V)(1.4))), ((V)((TY_1432 + 3D))), ((V)(1D)), WAL_1429, Call(W__37, V.Undef, NewObj(0).V))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D)))).Get(0);
Call(on_1465, V.Undef, HW_1467, InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc1486[139], Fn((V _arrowThis1494, int _argc1487, V s_1493, V _a1490, V _a1491, V _a1492, V[] _rest1488) => {
return Call(box_11, V.Undef, ((V)(((-12D) + (ToNum(s_1493) * 1.5)))), ((V)((TY_1432 + 4.02))), ((V)(6D)), ((V)(3.2)), ((V)(0.1)), ((V)(2.4)), ((V)("#2e1a0c")), Lit(ref _sh[155], _ln[155], ((V)(0.2)), ((V)((ToNum(s_1493) * 0.5))), ((V)(1D))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
PushC(o_1464, ref _mc1486[140], Call(cyl_12, V.Undef, ((V)(26D)), ((V)((TY_1432 + 4D))), ((V)((-4D))), ((V)(9D)), ((V)(4.4)), ((V)("#8a5a34")), Call(W__37, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.88))), Arr(((V)(4.4)), ((V)(0D)), ((V)(1D))))))));
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1502, int _argc1495, V i_1501, V _a1498, V _a1499, V _a1500, V[] _rest1496) => {
MC[] _mc1503 = _mc;
return PushC(o_1464, ref _mc1503[141], Call(ball_13, V.Undef, ((V)((23D + (ToNum(i_1501) * 3D)))), ((V)((TY_1432 + 7.4))), ((V)(((-5D) + ((ToNum(i_1501) % 2D) * 2.6)))), ((V)(3D)), GetK(Arr(((V)("#5f9a4a")), ((V)("#7fb25a")), ((V)("#4f8a3e"))), i_1501), Call(F__39, V.Undef, Lit(ref _sh[157], _ln[157], ((V)(4D)), ((V)(10D)), ((V)(0D))))));
}, 1, "", true));
InvokeC(o_1464, "push", ref _mc1486[142], Call(cyl_12, V.Undef, ((V)((-30D))), ((V)((TY_1432 + 4D))), ((V)((-6D))), ((V)(3D)), ((V)(6D)), ((V)("#f2efe8")), Lit(ref _sh[158], _ln[158], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_12, V.Undef, ((V)((-30D))), ((V)((TY_1432 + 9.7))), ((V)((-6D))), ((V)(2.5)), ((V)(0.3)), ((V)("#5a3418")), Lit(ref _sh[159], _ln[159], ((V)(12D)), ((V)(1D)))));
return o_1464;
return default;
}, 0, "build", true), Fn((V _arrowThis1511, int _argc1504, V c_1510, V _a1507, V _a1508, V _a1509, V[] _rest1505) => {
return Lit(ref _sh[160], _ln[160], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(TOP_53, V.Undef, c_1510, ((V)((TY_1432 + 4.03))))).S("\" opacity=\"0.55\"><path d=\"M-12 26Q-13 18 -11.5 10T-12 7.4M-12 4.6Q-11 0 -14 -6\" stroke=\"#22120a\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/></g>").End())));
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[59]);
SetC(N_21, "drum22", Fn((V _arrowThis1519, int _argc1512, V S_1518, V _a1515, V _a1516, V _a1517, V[] _rest1513) => {
V TV_1520 = default;
V TVD_1521 = default;
V BZ_1522 = default;
TV_1520 = ((V)("#eadcc2"));
TVD_1521 = ((V)("#d4c09c"));
BZ_1522 = ((V)("#4e3e32"));
return Lit(ref _sh[169], _ln[169], ((V)(98D)), ((V)(76D)), ((V)(30D)), ((V)((-4D))), ((V)(40D)), Fn((V _arrowThis1529, int _argc1523, V _a1525, V _a1526, V _a1527, V _a1528, V[] _rest1524) => {
MC[] _mc1535 = _mc;
V o_1530 = default;
V on_1531 = default;
V R_1532 = default;
V T_1533 = default;
V B_1534 = default;
o_1530 = Arr();
on_1531 = Call(glue_48, V.Undef, o_1530);
R_1532 = Call(R0_46, V.Undef, ((V)("trav")));
T_1533 = Call(cyl_12, V.Undef, ((V)((-12D))), ((V)(0D)), ((V)((-6D))), ((V)(30D)), ((V)(30D)), TV_1520, Lit(ref _sh[162], _ln[162], ((V)(34D)), ((V)("cer"))));
PushC(o_1530, ref _mc1535[143], T_1533);
Call(on_1531, V.Undef, T_1533, InvokeC(Arr(((V)(9.5)), ((V)(21D))), "map", ref _mc1535[144], Fn((V _arrowThis1543, int _argc1536, V y_1542, V _a1539, V _a1540, V _a1541, V[] _rest1537) => {
return Call(band_50, V.Undef, ((V)((-12D))), y_1542, ((V)((-6D))), ((V)(30.05)), ((V)(0.6)), Call(mix_19, V.Undef, TV_1520, TVD_1521, ((V)(0.55))), Lit(ref _sh[163], _ln[163], ((V)(34D)), ((V)(1D))));
}, 1, "", true)));
Call(on_1531, V.Undef, T_1533, Call(rep_43, V.Undef, ((V)(18D)), Fn((V _arrowThis1550, int _argc1544, V _a1546, V _a1547, V _a1548, V _a1549, V[] _rest1545) => {
double a_1551 = 0;
double r_1552 = 0;
a_1551 = ((ToNum(Call(R_1532, V.Undef)) * 2D) * PI_22);
r_1552 = (System.Math.Sqrt(ToNum(Call(R_1532, V.Undef))) * 26D);
return Call(cyl_12, V.Undef, ((V)(((-12D) + (FdLibm.Cos(a_1551) * r_1552)))), ((V)(30.02)), ((V)(((-6D) + (FdLibm.Sin(a_1551) * r_1552)))), ((V)((0.5 + (ToNum(Call(R_1532, V.Undef)) * 0.9)))), ((V)(0.05)), ((V)("#c7b28c")), Lit(ref _sh[164], _ln[164], ((V)(8D)), ((V)((0.4 + (ToNum(Call(R_1532, V.Undef)) * 0.5)))), ((V)(1D))));
return default;
}, 0, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
B_1534 = Call(cyl_12, V.Undef, ((V)(32D)), ((V)(0D)), ((V)(16D)), ((V)(17D)), ((V)(21D)), BZ_1522, Call(M__38, V.Undef, Lit(ref _sh[165], _ln[165], ((V)(28D)), ((V)(1D)))));
PushC(o_1530, ref _mc1535[145], B_1534);
Call(on_1531, V.Undef, B_1534, Arr(Call(band_50, V.Undef, ((V)(32D)), ((V)(20.2)), ((V)(16D)), ((V)(17.05)), ((V)(0.8)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[166], _ln[166], ((V)(28D)))))));
PushC(o_1530, ref _mc1535[146], Call(cyl_12, V.Undef, ((V)(32D)), ((V)(21D)), ((V)(16D)), ((V)(7D)), ((V)(4D)), ((V)("#f2efe8")), Lit(ref _sh[167], _ln[167], ((V)(18D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D)))))));
InvokeC(Call(book_54, V.Undef, ((V)((-28D))), ((V)(30D)), ((V)(4D)), ((V)(22D)), ((V)(2.6)), ((V)(16D)), ((V)("#2f4f5a")), ((V)(0.2))), "forEach", ref _mc1535[148], Fn((V _arrowThis1560, int _argc1553, V s_1559, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
MC[] _mc1561 = _mc;
return PushC(o_1530, ref _mc1561[147], s_1559);
}, 1, "", true));
PushC(o_1530, ref _mc1535[149], Call(ball_13, V.Undef, ((V)((-28D))), ((V)(32.6)), ((V)(4D)), ((V)(2.6)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[168], _ln[168], ((V)(3D)), ((V)(10D)), ((V)(0.6))))));
return o_1530;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[60]);
SetC(N_21, "koi22", Fn((V _arrowThis1569, int _argc1562, V S_1568, V _a1565, V _a1566, V _a1567, V[] _rest1563) => {
double W_1570 = 0;
double Dp_1571 = 0;
double TY_1572 = 0;
W_1570 = 110D;
Dp_1571 = 60D;
TY_1572 = 26D;
return Lit(ref _sh[177], _ln[177], ((V)((W_1570 + 4D))), ((V)((Dp_1571 + 4D))), ((V)((TY_1572 + 2D))), ((V)(60D)), Fn((V _arrowThis1579, int _argc1573, V _a1575, V _a1576, V _a1577, V _a1578, V[] _rest1574) => {
MC[] _mc1584 = _mc;
V o_1580 = default;
V on_1581 = default;
V R_1582 = default;
V PL0_1583 = default;
o_1580 = Arr();
on_1581 = Call(glue_48, V.Undef, o_1580);
R_1582 = Call(R0_46, V.Undef, ((V)("koi")));
PL0_1583 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_1570 - 8D))), ((V)(4D)), ((V)((Dp_1571 - 8D))), ((V)("#2e3338")), Lit(ref _sh[170], _ln[170], ((V)(2D)), ((V)("cer"))));
PushC(o_1580, ref _mc1584[150], PL0_1583);
Call(on_1581, V.Undef, PL0_1583, Call(rep_43, V.Undef, ((V)(26D)), Fn((V _arrowThis1592, int _argc1585, V i_1591, V _a1588, V _a1589, V _a1590, V[] _rest1586) => {
return Call(ball_13, V.Undef, ((V)(((ToNum(Call(R_1582, V.Undef)) - 0.5) * (W_1570 - 20D)))), ((V)(4D)), ((V)(((ToNum(Call(R_1582, V.Undef)) - 0.5) * (Dp_1571 - 18D)))), ((V)((1.6 + (ToNum(Call(R_1582, V.Undef)) * 1.6)))), GetIdx(Arr(((V)("#8a8478")), ((V)("#b8ae9a")), ((V)("#5e5a54"))), (ToNum(i_1591) % 3D)), Lit(ref _sh[171], _ln[171], ((V)(3D)), ((V)(8D)), ((V)(0.6)), ((V)(0D))));
}, 1, "", true)));
Call(on_1581, V.Undef, PL0_1583, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)((W_1570 - 4D))), ((V)((TY_1572 - 4D))), ((V)((Dp_1571 - 4D))), ((V)("#1f7088")), Lit(ref _sh[172], _ln[172], ((V)(3D)), ((V)(0.55))))));
Call(on_1581, V.Undef, PL0_1583, Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(TY_1572)), ((V)(0D)), ((V)(W_1570)), ((V)(2D)), ((V)(Dp_1571)), ((V)("#d6f4fa")), Lit(ref _sh[173], _ln[173], ((V)(3D)), ((V)(0.3)), ((V)(1D))))));
Call(on_1581, V.Undef, PL0_1583, Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)((TY_1572 - 0.4))), ((V)(((Dp_1571 / 2D) + 0.1))), ((V)((W_1570 - 2D))), ((V)(2.4)), ((V)(0.6)), ((V)("#2a2d34")), Call(M__38, V.Undef, Lit(ref _sh[174], _ln[174], ((V)(0.4))))), Call(box_11, V.Undef, ((V)(((W_1570 / 2D) + 0.1))), ((V)((TY_1572 - 0.4))), ((V)(0D)), ((V)(0.6)), ((V)(2.4)), ((V)((Dp_1571 - 2D))), ((V)("#2a2d34")), Call(M__38, V.Undef, Lit(ref _sh[175], _ln[175], ((V)(0.4)))))));
return o_1580;
return default;
}, 0, "build", true), Fn((V _arrowThis1600, int _argc1593, V c_1599, V _a1596, V _a1597, V _a1598, V[] _rest1594) => {
MC[] _mc1640 = _mc;
V M_1601 = default;
V fish_1602 = default;
V swim_1603 = default;
JsStrBuf f_1604 = null;
M_1601 = Call(TOP_53, V.Undef, c_1599, ((V)((TY_1572 - 1D))));
fish_1602 = Fn((V _arrowThis1614, int _argc1605, V col_1611, V spot_1612, V s_1613, V _a1610, V[] _rest1606) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(s_1613).S(")\"><path d=\"M7 0C5 -3 -2 -3.2 -5 -1L-10 -3.4L-8.6 0L-10 3.4L-5 1C-2 3.2 5 3 7 0Z\" fill=\"").V(col_1611).S("\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"0.4\"><animateTransform attributeName=\"transform\" type=\"skewY\" values=\"-6;6;-6\" dur=\"0.9s\" repeatCount=\"indefinite\"/></path><ellipse cx=\"1\" cy=\"-0.6\" rx=\"2.6\" ry=\"1.4\" fill=\"").V(spot_1612).S("\"/><path d=\"M1 -2.6L-1 -5L-2 -2.2Z\" fill=\"").V(col_1611).S("\" opacity=\"0.8\"/></g>").End()));
}, 3, "", true);
swim_1603 = Fn((V _arrowThis1625, int _argc1615, V path_1621, V d_1622, V b_1623, V body_1624, V[] _rest1616) => {
return ((V)(JsStrBuf.Begin().S("<g opacity=\"0.92\">").V(body_1624).S("<animateMotion path=\"").V(path_1621).S("\" dur=\"").V(d_1622).S("s\" begin=\"").V(b_1623).S("s\" rotate=\"auto\" repeatCount=\"indefinite\"/></g>").End()));
}, 4, "", true);
f_1604 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(M_1601).S("\"><g clip-path=\"url(#q22kc)\"><rect x=\"-52\" y=\"-28\" width=\"104\" height=\"56\" fill=\"url(#q22kw)\" opacity=\"0.5\"><animate attributeName=\"opacity\" values=\"0.3;0.6;0.3\" dur=\"3s\" repeatCount=\"indefinite\"/></rect>").End());
f_1604.V(Call(swim_1603, V.Undef, ((V)("M-36 0a36 16 0 1 0 72 0a36 16 0 1 0 -72 0")), ((V)(14D)), ((V)(0D)), Call(fish_1602, V.Undef, ((V)("#ff7a2a")), ((V)("#ffffff")), ((V)(1D)))));
f_1604.V(Call(swim_1603, V.Undef, ((V)("M30 4a28 12 0 1 1 -56 0a28 12 0 1 1 56 0")), ((V)(11D)), ((V)((-3D))), Call(fish_1602, V.Undef, ((V)("#fff6ea")), ((V)("#e8402a")), ((V)(0.85)))));
f_1604.V(Call(swim_1603, V.Undef, ((V)("M-20 -6a22 14 0 1 0 44 0a22 14 0 1 0 -44 0")), ((V)(9D)), ((V)((-5D))), Call(fish_1602, V.Undef, ((V)("#ffc63a")), ((V)("#ff7a2a")), ((V)(0.7)))));
InvokeC(Arr(Arr(((V)((-34D))), ((V)((-14D))), ((V)(7D))), Arr(((V)(30D)), ((V)(14D)), ((V)(6D))), Arr(((V)(38D)), ((V)((-12D))), ((V)(4.6)))), "forEach", ref _mc1640[151], Fn((V _arrowThis1639, int _argc1626, V _a1628, V _a1629, V _a1630, V _a1631, V[] _rest1627) => {
V x_1634 = default;
V y_1636 = default;
V r_1638 = default;
{ V _t1632 = ListOf(_a1628);
{ V _t1633 = GetIdx(_t1632, 0D);
x_1634 = _t1633; }
{ V _t1635 = GetIdx(_t1632, 1D);
y_1636 = _t1635; }
{ V _t1637 = GetIdx(_t1632, 2D);
r_1638 = _t1637; }
}
f_1604.S("<path d=\"M").V(x_1634).S(" ").V(y_1636).S("m0 0l").V(r_1638).S(" -1.6a").V(r_1638).S(" ").V(r_1638).S(" 0 1 1 -1.4 -3.2Z\" fill=\"#4f9a4a\" stroke=\"#2f6a2e\" stroke-width=\"0.4\"/>");
return default;
}, 1, "", true));
f_1604.S("<g transform=\"translate(-30 -16)\"><circle r=\"2.6\" fill=\"#ffb0cc\"/><circle r=\"1.2\" fill=\"#ffe27a\"/></g>");
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1648, int _argc1641, V i_1647, V _a1644, V _a1645, V _a1646, V[] _rest1642) => {
f_1604.S("<ellipse cx=\"").V(GetK(Arr(((V)(10D)), ((V)((-16D))), ((V)(24D))), i_1647)).S("\" cy=\"").V(GetK(Arr(((V)((-8D))), ((V)(10D)), ((V)(6D))), i_1647)).S("\" rx=\"1\" ry=\"1\" fill=\"none\" stroke=\"#e8fbff\" stroke-width=\"0.5\" opacity=\"0\">").V(Call(an_35, V.Undef, ((V)("rx")), ((V)("1;12")), ((V)(3.4)), ((V)(((-ToNum(i_1647)) * 1.1))))).V(Call(an_35, V.Undef, ((V)("ry")), ((V)("1;6")), ((V)(3.4)), ((V)(((-ToNum(i_1647)) * 1.1))))).V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.9;0")), ((V)(3.4)), ((V)(((-ToNum(i_1647)) * 1.1))))).S("</ellipse>");
return default;
}, 1, "", true));
f_1604.S("</g></g>");
return Lit(ref _sh[176], _ln[176], ((V)("<clipPath id=\"q22kc\"><rect x=\"-52\" y=\"-28\" width=\"104\" height=\"56\" rx=\"3\"/></clipPath><pattern id=\"q22kw\" width=\"16\" height=\"8\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 4Q4 1 8 4T16 4\" stroke=\"#bff6ff\" stroke-width=\"0.5\" fill=\"none\"/></pattern>")), ((V)(f_1604.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[61]);
SetC(N_21, "crate22", Fn((V _arrowThis1656, int _argc1649, V S_1655, V _a1652, V _a1653, V _a1654, V[] _rest1650) => {
V RED_1657 = default;
V RD2_1658 = default;
double W_1659 = 0;
double H_1660 = 0;
double Dp_1661 = 0;
RED_1657 = ((V)("#d9363b"));
RD2_1658 = Call(shade_18, V.Undef, RED_1657, ((V)(0.62)));
W_1659 = 34D;
H_1660 = 30D;
Dp_1661 = 30D;
return Lit(ref _sh[189], _ln[189], ((V)((W_1659 + 4D))), ((V)((Dp_1661 + 4D))), ((V)(H_1660)), ((V)(22D)), Fn((V _arrowThis1668, int _argc1662, V _a1664, V _a1665, V _a1666, V _a1667, V[] _rest1663) => {
MC[] _mc1672 = _mc;
V o_1669 = default;
V on_1670 = default;
V C_1671 = default;
o_1669 = Arr();
on_1670 = Call(glue_48, V.Undef, o_1669);
C_1671 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1659)), ((V)(H_1660)), ((V)(Dp_1661)), RED_1657, Call(PL_40, V.Undef, Lit(ref _sh[178], _ln[178], ((V)(2.4)), ((V)(1D)))));
PushC(o_1669, ref _mc1672[152], C_1671);
Call(on_1670, V.Undef, C_1671, InvokeC(InvokeC(Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1680, int _argc1673, V i_1679, V _a1676, V _a1677, V _a1678, V[] _rest1674) => {
return Call(rep_43, V.Undef, ((V)(2D)), Fn((V _arrowThis1688, int _argc1681, V j_1687, V _a1684, V _a1685, V _a1686, V[] _rest1682) => {
return Call(box_11, V.Undef, ((V)(((-10D) + (ToNum(i_1679) * 10D)))), ((V)((6D + (ToNum(j_1687) * 10D)))), ((V)(((Dp_1661 / 2D) + 0.05))), ((V)(7D)), ((V)(7D)), ((V)(0.4)), RD2_1658, Lit(ref _sh[180], _ln[180], ((V)(1.6)), ((V)(1D))));
}, 1, "", true));
}, 1, "", true)), "flat", ref _mc1672[153]), "concat", ref _mc1672[154], Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)((H_1660 - 6D))), ((V)(((Dp_1661 / 2D) + 0.05))), ((V)(12D)), ((V)(2.6)), ((V)(0.4)), RD2_1658, Lit(ref _sh[179], _ln[179], ((V)(1.2)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1670, V.Undef, C_1671, InvokeC(Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1696, int _argc1689, V i_1695, V _a1692, V _a1693, V _a1694, V[] _rest1690) => {
return Call(rep_43, V.Undef, ((V)(2D)), Fn((V _arrowThis1704, int _argc1697, V j_1703, V _a1700, V _a1701, V _a1702, V[] _rest1698) => {
return Call(box_11, V.Undef, ((V)(((W_1659 / 2D) + 0.05))), ((V)((6D + (ToNum(j_1703) * 10D)))), ((V)(((-9D) + (ToNum(i_1695) * 9D)))), ((V)(0.4)), ((V)(7D)), ((V)(6.4)), RD2_1658, Lit(ref _sh[181], _ln[181], ((V)(1.6)), ((V)(1D))));
}, 1, "", true));
}, 1, "", true)), "flat", ref _mc1672[155]), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(on_1670, V.Undef, C_1671, InvokeC(Call(rep_43, V.Undef, ((V)(4D)), Fn((V _arrowThis1712, int _argc1705, V i_1711, V _a1708, V _a1709, V _a1710, V[] _rest1706) => {
return Call(rep_43, V.Undef, ((V)(4D)), Fn((V _arrowThis1720, int _argc1713, V j_1719, V _a1716, V _a1717, V _a1718, V[] _rest1714) => {
return Call(box_11, V.Undef, ((V)(((-11.4) + (ToNum(i_1711) * 7.6)))), ((V)((H_1660 + 0.02))), ((V)(((-10D) + (ToNum(j_1719) * 6.8)))), ((V)(5D)), ((V)(0.06)), ((V)(4.6)), RD2_1658, Lit(ref _sh[182], _ln[182], ((V)(0.8)), ((V)(1D))));
}, 1, "", true));
}, 1, "", true)), "flat", ref _mc1672[156]), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(o_1669, "push", ref _mc1672[157], Call(cyl_12, V.Undef, ((V)(5D)), ((V)(H_1660)), ((V)(4D)), ((V)(4.6)), ((V)(8.4)), ((V)("#fbf6ec")), Call(PL_40, V.Undef, Lit(ref _sh[183], _ln[183], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(8.4)), ((V)(0D)), ((V)(1D))))))), Call(cyl_12, V.Undef, ((V)(5D)), ((V)((H_1660 + 3D))), ((V)(4D)), ((V)(4.4)), ((V)(2.6)), ((V)("#e8402a")), Call(PL_40, V.Undef, Lit(ref _sh[184], _ln[184], ((V)(16D)), ((V)(1D))))), Call(tilt_27, V.Undef, Call(box_11, V.Undef, ((V)(5D)), ((V)((H_1660 + 8.4))), ((V)(4D)), ((V)(9D)), ((V)(0.3)), ((V)(9D)), ((V)("#e8e2d4")), Lit(ref _sh[185], _ln[185], ((V)(3.6)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.5))), Arr(((V)(5D)), ((V)((H_1660 + 8.4))), ((V)((-0.6))))));
PushC(o_1669, ref _mc1672[158], Call(rod_30, V.Undef, Arr(((V)(6D)), ((V)((H_1660 + 6D))), ((V)(4D))), Arr(((V)(9D)), ((V)((H_1660 + 15D))), ((V)(1D))), ((V)(0.3)), ((V)("#f2f2f2")), Call(PL_40, V.Undef, Lit(ref _sh[186], _ln[186], ((V)(4D))))));
InvokeC(Call(pipe_31, V.Undef, Arr(Arr(((V)((-8D))), ((V)((H_1660 + 0.4))), ((V)((-4D)))), Arr(((V)((-14D))), ((V)((H_1660 + 0.4))), ((V)(4D))), Arr(((V)((((-W_1659) / 2D) - 0.8))), ((V)((H_1660 - 2D))), ((V)(6D))), Arr(((V)((((-W_1659) / 2D) - 0.8))), ((V)(4D)), ((V)(8D)))), ((V)(0.4)), ((V)("#f4f4f4")), Call(PL_40, V.Undef, Lit(ref _sh[187], _ln[187], ((V)(4D))))), "forEach", ref _mc1672[160], Fn((V _arrowThis1728, int _argc1721, V s_1727, V _a1724, V _a1725, V _a1726, V[] _rest1722) => {
MC[] _mc1729 = _mc;
return PushC(o_1669, ref _mc1729[159], s_1727);
}, 1, "", true));
PushC(o_1669, ref _mc1672[161], Call(box_11, V.Undef, ((V)((-6D))), ((V)(H_1660)), ((V)((-6D))), ((V)(4.6)), ((V)(0.7)), ((V)(9D)), ((V)("#2a2d34")), Call(PL_40, V.Undef, Lit(ref _sh[188], _ln[188], ((V)(1D)), ((V)(0.4))))));
return o_1669;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[62]);
SetC(N_21, "bistro22", Fn((V _arrowThis1737, int _argc1730, V S_1736, V _a1733, V _a1734, V _a1735, V[] _rest1731) => {
V WH_1738 = default;
WH_1738 = ((V)("#f7f5f0"));
return Lit(ref _sh[199], _ln[199], ((V)(42D)), ((V)(42D)), ((V)(1D)), ((V)(38.4)), ((V)(24D)), Fn((V _arrowThis1745, int _argc1739, V _a1741, V _a1742, V _a1743, V _a1744, V[] _rest1740) => {
MC[] _mc1747 = _mc;
V o_1746 = default;
o_1746 = Arr();
InvokeC(o_1746, "push", ref _mc1747[162], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(2.4)), WH_1738, Call(G__41, V.Undef, Lit(ref _sh[190], _ln[190], ((V)(26D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.4)), ((V)(0D)), ((V)(0.9))))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(10D)), ((V)(4D)), WH_1738, Call(G__41, V.Undef, Lit(ref _sh[191], _ln[191], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.3))))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(6.4)), ((V)(0D)), ((V)(3D)), ((V)(22D)), WH_1738, Call(G__41, V.Undef, Lit(ref _sh[192], _ln[192], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.85))))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(28.4)), ((V)(0D)), ((V)(3D)), ((V)(7.6)), WH_1738, Call(G__41, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(4D)), ((V)(0D)), ((V)(1.6))), Arr(((V)(7.6)), ((V)(0D)), ((V)(3.6))))))));
PushC(o_1746, ref _mc1747[163], Call(cyl_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(19D)), ((V)(2.4)), WH_1738, Call(G__41, V.Undef, Lit(ref _sh[194], _ln[194], ((V)(32D))))));
InvokeC(o_1746, "push", ref _mc1747[164], Call(cyl_12, V.Undef, ((V)((-5D))), ((V)(38.4)), ((V)((-2D))), ((V)(2.4)), ((V)(8D)), ((V)("#bfe2ee")), Lit(ref _sh[195], _ln[195], ((V)(14D)), ((V)(0.6)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.6)))))), Call(rod_30, V.Undef, Arr(((V)((-5D))), ((V)(44D)), ((V)((-2D)))), Arr(((V)((-4.2))), ((V)(54D)), ((V)((-2.4)))), ((V)(0.3)), ((V)("#5f9a4a")), Lit(ref _sh[196], _ln[196], ((V)(4D)))), Call(ball_13, V.Undef, ((V)((-4.2))), ((V)(53.4)), ((V)((-2.4))), ((V)(2D)), ((V)("#ff6f8a")), Lit(ref _sh[197], _ln[197], ((V)(4D)), ((V)(10D)), ((V)(1.3)))), Call(ball_13, V.Undef, ((V)((-6D))), ((V)(49D)), ((V)((-1.6))), ((V)(1.4)), ((V)("#6fae5a")), Lit(ref _sh[198], _ln[198], ((V)(0.6)), ((V)(1.8)), ((V)(3D)), ((V)(8D)))));
InvokeC(Call(book_54, V.Undef, ((V)(5D)), ((V)(38.4)), ((V)(3D)), ((V)(12D)), ((V)(2D)), ((V)(9D)), ((V)("#7fb2c9")), ((V)(0.3))), "forEach", ref _mc1747[166], Fn((V _arrowThis1755, int _argc1748, V s_1754, V _a1751, V _a1752, V _a1753, V[] _rest1749) => {
MC[] _mc1756 = _mc;
return PushC(o_1746, ref _mc1756[165], s_1754);
}, 1, "", true));
return o_1746;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[63]);
SetC(N_21, "tambour22", Fn((V _arrowThis1764, int _argc1757, V S_1763, V _a1760, V _a1761, V _a1762, V[] _rest1758) => {
V OK_1765 = default;
V OL_1766 = default;
V OD_1767 = default;
double W_1768 = 0;
double Dp_1769 = 0;
double BY_1770 = 0;
double BH_1771 = 0;
OK_1765 = ((V)("#cd9a60"));
OL_1766 = Call(shade_18, V.Undef, OK_1765, ((V)(1.12)));
OD_1767 = Call(shade_18, V.Undef, OK_1765, ((V)(0.7)));
W_1768 = 40D;
Dp_1769 = 36D;
BY_1770 = 6D;
BH_1771 = 36D;
return Lit(ref _sh[211], _ln[211], ((V)((W_1768 + 6D))), ((V)((Dp_1769 + 6D))), ((V)(((BY_1770 + BH_1771) + 2.4))), ((V)(24D)), Fn((V _arrowThis1778, int _argc1772, V _a1774, V _a1775, V _a1776, V _a1777, V[] _rest1773) => {
MC[] _mc1797 = _mc;
V o_1779 = default;
V on_1780 = default;
V BD_1781 = default;
V IN_1782 = default;
double TY_1783 = 0;
o_1779 = Arr();
on_1780 = Call(glue_48, V.Undef, o_1779);
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1797[168], Fn((V _arrowThis1795, int _argc1784, V _a1786, V _a1787, V _a1788, V _a1789, V[] _rest1785) => {
MC[] _mc1796 = _mc;
V sx_1792 = default;
V sz_1794 = default;
{ V _t1790 = ListOf(_a1786);
{ V _t1791 = GetIdx(_t1790, 0D);
sx_1792 = _t1791; }
{ V _t1793 = GetIdx(_t1790, 1D);
sz_1794 = _t1793; }
}
return PushC(o_1779, ref _mc1796[167], Call(cyl_12, V.Undef, ((V)((ToNum(sx_1792) * ((W_1768 / 2D) - 4D)))), ((V)(0D)), ((V)((ToNum(sz_1794) * ((Dp_1769 / 2D) - 4D)))), ((V)(2D)), ((V)(BY_1770)), OD_1767, Call(W__37, V.Undef, Lit(ref _sh[200], _ln[200], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(BY_1770)), ((V)(0D)), ((V)(1D))))))));
}, 1, "", true));
BD_1781 = Call(box_11, V.Undef, ((V)(0D)), ((V)(BY_1770)), ((V)(0D)), ((V)(W_1768)), ((V)(BH_1771)), ((V)(Dp_1769)), OK_1765, Call(W__37, V.Undef, Lit(ref _sh[201], _ln[201], ((V)(2D)))));
PushC(o_1779, ref _mc1797[169], BD_1781);
PushC(o_1779, ref _mc1797[170], Call(box_11, V.Undef, ((V)(0D)), ((V)((BY_1770 + BH_1771))), ((V)(0D)), ((V)((W_1768 + 2D))), ((V)(2.4)), ((V)((Dp_1769 + 2D))), OL_1766, Call(W__37, V.Undef, Lit(ref _sh[202], _ln[202], ((V)(1.6))))));
IN_1782 = CallT(on_1780, V.Undef, BD_1781, Arr(Call(box_11, V.Undef, ((V)((-10D))), ((V)((BY_1770 + 3D))), ((V)(((Dp_1769 / 2D) + 0.05))), ((V)(16D)), ((V)((BH_1771 - 6D))), ((V)(0.3)), ((V)("#2a1a10")), Lit(ref _sh[203], _ln[203], ((V)(0.4)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_1780, V.Undef, IN_1782, InvokeC(Arr(Arr(((V)("#3f7fc8")), ((V)(2.2))), Arr(((V)("#e0b04c")), ((V)(2.6))), Arr(((V)("#c4643a")), ((V)(2D))), Arr(((V)("#4f9a4a")), ((V)(2.4)))), "map", ref _mc1797[171], Fn((V _arrowThis1810, int _argc1798, V _a1800, V i_1804, V _a1802, V _a1803, V[] _rest1799) => {
V col_1807 = default;
V w_1809 = default;
{ V _t1805 = ListOf(_a1800);
{ V _t1806 = GetIdx(_t1805, 0D);
col_1807 = _t1806; }
{ V _t1808 = GetIdx(_t1805, 1D);
w_1809 = _t1808; }
}
return Call(box_11, V.Undef, ((V)(((-15.5) + (ToNum(i_1804) * 3D)))), ((V)((BY_1770 + 4D))), ((V)(((Dp_1769 / 2D) + 0.5))), w_1809, ((V)((12D - ((ToNum(i_1804) % 2D) * 1.6)))), ((V)(0.6)), col_1807, Lit(ref _sh[204], _ln[204], ((V)(0.3))));
}, 2, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1780, V.Undef, BD_1781, Call(rep_43, V.Undef, ((V)(10D)), Fn((V _arrowThis1818, int _argc1811, V i_1817, V _a1814, V _a1815, V _a1816, V[] _rest1812) => {
return Call(cyl_12, V.Undef, ((V)(((-0.6) + (ToNum(i_1817) * 2.3)))), ((V)((BY_1770 + 3D))), ((V)(((Dp_1769 / 2D) + 0.05))), ((V)(1.15)), ((V)((BH_1771 - 6D))), (NumTruthy((ToNum(i_1817) % 2D)) ? OL_1766 : OK_1765), Call(W__37, V.Undef, Lit(ref _sh[205], _ln[205], ((V)(8D)))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_1780, V.Undef, BD_1781, Arr(Call(ball_13, V.Undef, ((V)(0.6)), ((V)((BY_1770 + (BH_1771 / 2D)))), ((V)(((Dp_1769 / 2D) + 1.4))), ((V)(1.1)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(3D)), ((V)(8D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
TY_1783 = ((BY_1770 + BH_1771) + 2.4);
InvokeC(o_1779, "push", ref _mc1797[172], Call(cyl_12, V.Undef, ((V)(5D)), ((V)(TY_1783)), ((V)((-3D))), ((V)(3D)), ((V)(8D)), ((V)("#e8f6ff")), Lit(ref _sh[207], _ln[207], ((V)(14D)), ((V)(0.5)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_12, V.Undef, ((V)(5D)), ((V)((TY_1783 + 0.4))), ((V)((-3D))), ((V)(2.6)), ((V)(5.6)), ((V)("#bfe6ff")), Lit(ref _sh[208], _ln[208], ((V)(14D)), ((V)(0.5)))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1797[174], Fn((V _arrowThis1826, int _argc1819, V s_1825, V _a1822, V _a1823, V _a1824, V[] _rest1820) => {
MC[] _mc1827 = _mc;
return PushC(o_1779, ref _mc1827[173], Call(arcW_16, V.Undef, ((V)(((-5D) + (ToNum(s_1825) * 2.6)))), ((V)((TY_1783 + 0.6))), ((V)(4D)), ((V)(2.2)), ((V)(1.4)), ((V)(0.5)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_22))), ((V)("#2a2b30")), Lit(ref _sh[209], _ln[209], ((V)(12D)))));
}, 1, "", true));
PushC(o_1779, ref _mc1797[175], Call(rod_30, V.Undef, Arr(((V)((-5D))), ((V)((TY_1783 + 0.9))), ((V)(4D))), Arr(((V)((-4.6))), ((V)((TY_1783 + 0.9))), ((V)(4D))), ((V)(0.3)), ((V)("#2a2b30")), Lit(ref _sh[210], _ln[210], ((V)(4D)))));
return o_1779;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic59[64]);
SetC(N_21, "marq22", Fn((V _arrowThis1835, int _argc1828, V S_1834, V _a1831, V _a1832, V _a1833, V[] _rest1829) => {
V NM_1836 = default;
V VN_1837 = default;
double W_1838 = 0;
double H_1839 = 0;
NM_1836 = ((V)("#1e1e22"));
VN_1837 = ((V)("#f2efe8"));
W_1838 = 34D;
H_1839 = 40D;
return Lit(ref _sh[218], _ln[218], ((V)((W_1838 + 4D))), ((V)((W_1838 + 4D))), ((V)(H_1839)), ((V)(20D)), Fn((V _arrowThis1846, int _argc1840, V _a1842, V _a1843, V _a1844, V _a1845, V[] _rest1841) => {
MC[] _mc1852 = _mc;
V o_1847 = default;
V on_1848 = default;
V P_1849 = default;
double h_1850 = 0;
V vein_1851 = default;
o_1847 = Arr();
on_1848 = Call(glue_48, V.Undef, o_1847);
P_1849 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1838)), ((V)(H_1839)), ((V)(W_1838)), NM_1836, Lit(ref _sh[212], _ln[212], ((V)(1.2)), ((V)(1D))));
PushC(o_1847, ref _mc1852[176], P_1849);
h_1850 = ((W_1838 / 2D) + 0.05);
vein_1851 = Fn((V _arrowThis1862, int _argc1853, V L_1859, V fn_1860, V r_1861, V _a1858, V[] _rest1854) => {
return Call(on_1848, V.Undef, P_1849, Call(pipe_31, V.Undef, L_1859, (r_1861 is var _t1863 && Truthy(_t1863) ? _t1863 : ((V)(0.3))), VN_1837, Lit(ref _sh[213], _ln[213], ((V)(4D)), ((V)(1D)), ((V)(0.85)))), fn_1860);
}, 3, "", true);
Call(vein_1851, V.Undef, Arr(Arr(((V)((-h_1850))), ((V)(34D)), ((V)(h_1850))), Arr(((V)((-6D))), ((V)(26D)), ((V)(h_1850))), Arr(((V)(2D)), ((V)(27.4)), ((V)(h_1850))), Arr(((V)(h_1850)), ((V)(12D)), ((V)(h_1850)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(vein_1851, V.Undef, Arr(Arr(((V)((-8D))), ((V)(26.4)), ((V)(h_1850))), Arr(((V)((-10D))), ((V)(14D)), ((V)(h_1850))), Arr(((V)((-4D))), ((V)(4D)), ((V)(h_1850)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.16)));
Call(vein_1851, V.Undef, Arr(Arr(((V)(h_1850)), ((V)(12D)), ((V)(h_1850))), Arr(((V)(h_1850)), ((V)(20D)), ((V)(4D))), Arr(((V)(h_1850)), ((V)(26D)), ((V)((-6D)))), Arr(((V)(h_1850)), ((V)(40D)), ((V)((-h_1850))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
Call(vein_1851, V.Undef, Arr(Arr(((V)(h_1850)), ((V)(22D)), ((V)(0D))), Arr(((V)(h_1850)), ((V)(8D)), ((V)((-8D))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.16)));
Call(vein_1851, V.Undef, Arr(Arr(((V)((-h_1850))), ((V)((H_1839 + 0.05))), ((V)((-4D)))), Arr(((V)((-6D))), ((V)((H_1839 + 0.05))), ((V)(2D))), Arr(((V)(4D)), ((V)((H_1839 + 0.05))), ((V)(0D))), Arr(((V)(h_1850)), ((V)((H_1839 + 0.05))), ((V)(h_1850)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(o_1847, "push", ref _mc1852[177], Call(cyl_12, V.Undef, ((V)(3D)), ((V)(H_1839)), ((V)(2D)), ((V)(6D)), ((V)(1D)), BR_25, Call(M__38, V.Undef, Lit(ref _sh[214], _ln[214], ((V)(18D))))), Call(cyl_12, V.Undef, ((V)(3D)), ((V)((H_1839 + 1D))), ((V)(2D)), ((V)(3.2)), ((V)(12D)), ((V)("#fbf6ea")), Lit(ref _sh[215], _ln[215], ((V)(14D)), ((V)("cer")))), Call(rod_30, V.Undef, Arr(((V)(3D)), ((V)((H_1839 + 13D))), ((V)(2D))), Arr(((V)(3D)), ((V)((H_1839 + 14.2))), ((V)(2D))), ((V)(0.2)), ((V)("#2a2020")), Lit(ref _sh[216], _ln[216], ((V)(4D)))));
return o_1847;
return default;
}, 0, "build", true), Fn((V _arrowThis1871, int _argc1864, V c_1870, V _a1867, V _a1868, V _a1869, V[] _rest1865) => {
MC[] _mc1874 = _mc;
IC[] _ic1875 = _ic;
V q_1872 = default;
V k_1873 = default;
q_1872 = InvokeC(c_1870, "p", ref _mc1874[178], ((V)(3D)), ((V)((H_1839 + 16.6))), ((V)(2D)));
k_1873 = GetC(c_1870, "k", ref _ic1875[65]);
return Lit(ref _sh[217], _ln[217], Call(RG_51, V.Undef, ((V)("q22cf")), ((V)("#fff3b0")), ((V)("#ffb347")), ((V)(0.8))), ((V)(JsStrBuf.Begin().V(Call(ell_52, V.Undef, c_1870, q_1872, ((V)((9D * ToNum(k_1873)))), ((V)((9D * ToNum(k_1873)))), ((V)("url(#q22cf)")), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.4;0.75;0.5;0.8;0.4")), ((V)(1.6))), ((V)(0.6)))).S("<path d=\"M").V(Call(f1_20, V.Undef, GetI(q_1872, 0))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_1872, 1)) - (2.6 * ToNum(k_1873))))))).S("q").V(Call(f1_20, V.Undef, ((V)((1.6 * ToNum(k_1873)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((2.2 * ToNum(k_1873)))))).S(" 0 ").V(Call(f1_20, V.Undef, ((V)((3.6 * ToNum(k_1873)))))).S("q").V(Call(f1_20, V.Undef, ((V)(((-1.6) * ToNum(k_1873)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((-1.4) * ToNum(k_1873)))))).S(" 0 ").V(Call(f1_20, V.Undef, ((V)(((-3.6) * ToNum(k_1873)))))).S("Z\" fill=\"#ffcf4a\" stroke=\"#ff8a2a\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.25 * ToNum(k_1873)))))).S("\">").S("<animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;6;-4;3;0\" dur=\"1.4s\" repeatCount=\"indefinite\" additive=\"sum\"/></path>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[66]);
SetC(N_21, "lev22", Fn((V _arrowThis1883, int _argc1876, V S_1882, V _a1879, V _a1880, V _a1881, V[] _rest1877) => {
V WH_1884 = default;
V CY_1885 = default;
double TY_1886 = 0;
WH_1884 = ((V)("#f2f4f8"));
CY_1885 = ((V)("#7fe8ff"));
TY_1886 = 26D;
return Lit(ref _sh[231], _ln[231], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)((TY_1886 + 3D))), ((V)(22D)), Fn((V _arrowThis1893, int _argc1887, V _a1889, V _a1890, V _a1891, V _a1892, V[] _rest1888) => {
return Lit(ref _sh[219], _ln[219], ((V)(14D)), ((V)(46D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Arr(((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(0D))), Arr(Lit(ref _sh[226], _ln[226], Call(bobA_34, V.Undef, ((V)(2.4)), ((V)(3.2))), Fn((V _arrowThis1900, int _argc1894, V _a1896, V _a1897, V _a1898, V _a1899, V[] _rest1895) => {
MC[] _mc1905 = _mc;
V o_1901 = default;
V on_1902 = default;
V T_1903 = default;
V PH_1904 = default;
o_1901 = Arr();
on_1902 = Call(glue_48, V.Undef, o_1901);
T_1903 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(TY_1886)), ((V)(0D)), ((V)(17D)), ((V)(3D)), WH_1884, Call(G__41, V.Undef, Lit(ref _sh[220], _ln[220], ((V)(30D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D)))))));
PushC(o_1901, ref _mc1905[179], T_1903);
Call(on_1902, V.Undef, T_1903, Arr(Call(band_50, V.Undef, ((V)(0D)), ((V)((TY_1886 + 0.4))), ((V)(0D)), ((V)(15.4)), ((V)(0.7)), CY_1885, Call(em_42, V.Undef, Lit(ref _sh[221], _ln[221], ((V)(28D)))))));
Call(on_1902, V.Undef, T_1903, Arr(Call(cyl_12, V.Undef, ((V)(4D)), ((V)((TY_1886 + 3D))), ((V)(2D)), ((V)(6.4)), ((V)(0.5)), ((V)("#1c1f26")), Lit(ref _sh[222], _ln[222], ((V)(18D)))), Call(arcW_16, V.Undef, ((V)(4D)), ((V)((TY_1886 + 3.5))), ((V)(2D)), ((V)(5.6)), ((V)(5.6)), ((V)(0.5)), ((V)(0.2)), ((V)(0D)), ((V)((2D * PI_22))), CY_1885, Call(em_42, V.Undef, Lit(ref _sh[223], _ln[223], ((V)(18D)))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
PH_1904 = Call(box_11, V.Undef, ((V)(4D)), ((V)((TY_1886 + 3.7))), ((V)(2D)), ((V)(5.4)), ((V)(0.8)), ((V)(10.4)), ((V)("#2a2d34")), Lit(ref _sh[224], _ln[224], ((V)(1.4)), ((V)(0.3)), ((V)(1D))));
PushC(o_1901, ref _mc1905[180], PH_1904);
Call(on_1902, V.Undef, PH_1904, Arr(Call(box_11, V.Undef, ((V)(4D)), ((V)((TY_1886 + 4.52))), ((V)(2D)), ((V)(4.6)), ((V)(0.05)), ((V)(9.4)), ((V)("#3a6aa8")), Call(em_42, V.Undef, Lit(ref _sh[225], _ln[225], ((V)(1.1)), ((V)(0.3)), ((V)(0.9)))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
return o_1901;
return default;
}, 0, "build", true))), Fn((V _arrowThis1912, int _argc1906, V _a1908, V _a1909, V _a1910, V _a1911, V[] _rest1907) => {
MC[] _mc1916 = _mc;
V o_1913 = default;
V on_1914 = default;
V B_1915 = default;
o_1913 = Arr();
on_1914 = Call(glue_48, V.Undef, o_1913);
B_1915 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(3.4)), ((V)("#23262d")), Call(G__41, V.Undef, Lit(ref _sh[227], _ln[227], ((V)(26D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(0.88)))))));
PushC(o_1913, ref _mc1916[181], B_1915);
Call(on_1914, V.Undef, B_1915, Arr(Call(arcW_16, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)), ((V)(9D)), ((V)(9D)), ((V)(1.2)), ((V)(0.3)), ((V)(0D)), ((V)((2D * PI_22))), CY_1885, Call(em_42, V.Undef, Lit(ref _sh[228], _ln[228], ((V)(24D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(3.42)), ((V)(0D)), ((V)(3D)), ((V)(0.2)), CY_1885, Call(em_42, V.Undef, Lit(ref _sh[229], _ln[229], ((V)(12D)))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
return o_1913;
return default;
}, 0, "build", true), Fn((V _arrowThis1924, int _argc1917, V c_1923, V _a1920, V _a1921, V _a1922, V[] _rest1918) => {
MC[] _mc1929 = _mc;
IC[] _ic1930 = _ic;
V a_1925 = default;
V b_1926 = default;
V k_1927 = default;
JsStrBuf f_1928 = null;
a_1925 = InvokeC(c_1923, "p", ref _mc1929[182], ((V)(0D)), ((V)(4D)), ((V)(0D)));
b_1926 = InvokeC(c_1923, "p", ref _mc1929[183], ((V)(0D)), ((V)((TY_1886 - 0.4))), ((V)(0D)));
k_1927 = GetC(c_1923, "k", ref _ic1930[67]);
f_1928 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(a_1925, 0)) - (4D * ToNum(k_1927))))))).S(" ").V(Call(f1_20, V.Undef, GetI(a_1925, 1))).S("L").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_1926, 0)) - (12D * ToNum(k_1927))))))).S(" ").V(Call(f1_20, V.Undef, GetI(b_1926, 1))).S("H").V(Call(f1_20, V.Undef, Add(GetI(b_1926, 0), ((V)((12D * ToNum(k_1927))))))).S("L").V(Call(f1_20, V.Undef, Add(GetI(a_1925, 0), ((V)((4D * ToNum(k_1927))))))).S(" ").V(Call(f1_20, V.Undef, GetI(a_1925, 1))).S("Z\" fill=\"url(#q22lb)\">").V(Call(an_35, V.Undef, ((V)("opacity")), ((V)("0.5;0.9;0.5")), ((V)(2.4)))).S("</path>").End());
Call(rep_43, V.Undef, ((V)(3D)), Fn((V _arrowThis1938, int _argc1931, V i_1937, V _a1934, V _a1935, V _a1936, V[] _rest1932) => {
MC[] _mc1941 = _mc;
IC[] _ic1940 = _ic;
double bg_1939 = 0;
bg_1939 = H718(((-ToNum(i_1937)) * 0.8));
f_1928.V(InvokeC(Call(ell_52, V.Undef, c_1923, a_1925, ((V)((4D * ToNum(k_1927)))), ((V)(((4D * ToNum(k_1927)) * ToNum(GetC(X_9, "SA", ref _ic1940[68]))))), ((V)("none")), Add(Add(Add(Call(an_35, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(a_1925, 1))).S(";").V(Call(f1_20, V.Undef, GetI(b_1926, 1))).End())), ((V)(2.4)), ((V)(bg_1939))), Call(an_35, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)((4D * ToNum(k_1927)))))).S(";").V(Call(f1_20, V.Undef, ((V)((13D * ToNum(k_1927)))))).End())), ((V)(2.4)), ((V)(bg_1939)))), Call(an_35, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)(((4D * ToNum(k_1927)) * ToNum(GetC(X_9, "SA", ref _ic1940[69]))))))).S(";").V(Call(f1_20, V.Undef, ((V)(((13D * ToNum(k_1927)) * ToNum(GetC(X_9, "SA", ref _ic1940[70]))))))).End())), ((V)(2.4)), ((V)(bg_1939)))), Call(an_35, V.Undef, ((V)("opacity")), ((V)("0;0.8;0")), ((V)(2.4)), ((V)(bg_1939))))), "replace", ref _mc1941[184], ((V)("fill=\"none\"")), ((V)(JsStrBuf.Begin().S("fill=\"none\" stroke=\"").V(CY_1885).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1927)))))).S("\"").End()))));
return default;
}, 1, "", true));
return Lit(ref _sh[230], _ln[230], ((V)(JsStrBuf.Begin().S("<linearGradient id=\"q22lb\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"").V(CY_1885).S("\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"").V(CY_1885).S("\" stop-opacity=\"0.05\"/></linearGradient>").End())), ((V)(f_1928.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic59[71]);
SetC(RD_8, "SET22", Lit(ref _sh[252], _ln[252], Lit(ref _sh[232], _ln[232], ((V)("torch22")), ((V)("Flickers")), ((V)("A cheap grey torchiere with a slightly bent pole (held together with tape), a bendy gooseneck and an upturned plastic bowl shade with a crack. The bulb flickers now and then."))), Lit(ref _sh[233], _ln[233], ((V)("tripod22")), ((V)("Three oak legs meet at a brass hub under a glowing linen drum shade, with a little pull chain and the cord trailing off one leg."))), Lit(ref _sh[234], _ln[234], ((V)("arc22")), ((V)("A chrome arc that rises from a heavy white marble block and curves over the sofa, ending in a shiny dome shade that throws a pool of warm light below."))), Lit(ref _sh[235], _ln[235], ((V)("alab22")), ((V)("Glowing stones")), ((V)("A totem of six smooth alabaster stones stacked on bronze spacers. Light glows through the stones and slowly breathes from one to the next."))), Lit(ref _sh[236], _ln[236], ((V)("bio22")), ((V)("Living light")), ((V)("A glass column on a stone pot with a glowing vine spiralling up inside, little glowing mushrooms and moss. Spores drift up and a pulse of light climbs the vine."))), Lit(ref _sh[237], _ln[237], ((V)("trestle22")), ((V)("A rough plywood board on two wooden sawhorses, with layered ply edges, mug rings, a sticky note, a pile of mail, keys and a coffee mug."))), Lit(ref _sh[238], _ln[238], ((V)("iron22")), ((V)("A slim black iron frame with a glass top and a glass shelf: a brass key tray and a little succulent on top, a woven basket and books below."))), Lit(ref _sh[239], _ln[239], ((V)("rattan22")), ((V)("A teak credenza on tapered legs with two woven cane doors, three drawers with brass pulls, a vase of pampas and a stack of books on top."))), Lit(ref _sh[240], _ln[240], ((V)("burl22")), ((V)("A swirly burl-wood top with a brass edge on shiny brass legs and a little brass gallery rail at the back. A brass bowl of fruit, a stone orb sculpture and art books on top."))), Lit(ref _sh[241], _ln[241], ((V)("liquid22")), ((V)("Dripping")), ((V)("A mirror-chrome console that looks poured: its legs flow up like liquid metal into the top. A shine sweeps across it, ripples spread on the top and a drop drips down into a little puddle."))), Lit(ref _sh[242], _ln[242], ((V)("spool22")), ((V)("An old cable spool turned into a coffee table: a thick round plywood top with bolts and stencilled letters, black cable still wound round the drum, and a mug on a coaster."))), Lit(ref _sh[243], _ln[243], ((V)("hairpin22")), ((V)("A pine coffee table with a lower shelf on black hairpin legs. Magazines and a basket of yarn below, a terracotta plant and coasters on top."))), Lit(ref _sh[244], _ln[244], ((V)("live22")), ((V)("A thick walnut slab with its natural wavy edge and pale sapwood rim, a small crack held by two wooden bowties, on black steel frames. A wooden bowl of moss balls and a cup of coffee."))), Lit(ref _sh[245], _ln[245], ((V)("drum22")), ((V)("A big cream travertine drum with soft bands and little pores, nested with a smaller smoked-bronze drum with a brass rim. A book, a brass orb and a white bowl."))), Lit(ref _sh[246], _ln[246], ((V)("koi22")), ((V)("Koi swim")), ((V)("A low glass table that is a little pond: three koi swim round under the glass between lily pads and a lotus, the water shimmers and ripples spread across it."))), Lit(ref _sh[247], _ln[247], ((V)("crate22")), ((V)("A red plastic milk crate turned upside down, with a cup of instant noodles and a fork on top, a phone and its charger cable hanging over the side."))), Lit(ref _sh[248], _ln[248], ((V)("bistro22")), ((V)("A glossy white tulip table on one slim pedestal, with a bud vase holding a pink tulip and a little book."))), Lit(ref _sh[249], _ln[249], ((V)("tambour22")), ((V)("A small oak cabinet with a fluted tambour door slid half open to show books inside. A glass of water and reading glasses on top."))), Lit(ref _sh[250], _ln[250], ((V)("marq22")), ((V)("Candle")), ((V)("A solid block of glossy black Nero Marquina marble with white veins running over its faces, with a brass candle holder and a flickering candle."))), Lit(ref _sh[251], _ln[251], ((V)("lev22")), ((V)("Floating")), ((V)("A white round top floats over a glowing base and gently bobs. Rings of light rise between them and the phone on the top charges wirelessly.")))), ref _ic59[72]);
edit21_58 = GetC(RD_8, "edit", ref _ic59[73]);
SetC(RD_8, "edit", Fn((V _arrowThis1949, int _argc1942, V rows_1948, V _a1945, V _a1946, V _a1947, V[] _rest1943) => {
MC[] _mc1959 = _mc;
return InvokeC(Call(edit21_58, V.Undef, rows_1948), "map", ref _mc1959[185], Fn((V _arrowThis1957, int _argc1950, V r_1956, V _a1953, V _a1954, V _a1955, V[] _rest1951) => {
IC[] _ic1958 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET22", ref _ic1958[76]), GetC(r_1956, "id", ref _ic1958[77]))) ? Object_assign(NewObj(0).V, r_1956, GetK(GetC(RD_8, "SET22", ref _ic1958[74]), GetC(r_1956, "id", ref _ic1958[75]))) : r_1956);
}, 1, "", true));
}, 1, "", true), ref _ic59[78]);
SetC(RD_8, "H22", Lit(ref _sh[253], _ln[253], band_50, prism_49, R0_46, glue_48, rp_47, RG_51, ell_52, TOP_53, book_54, mug_55, sprig_56), ref _ic59[79]);
SetC(RD_8, "PLUS22", ((V)(1D)), ref _ic59[80]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
