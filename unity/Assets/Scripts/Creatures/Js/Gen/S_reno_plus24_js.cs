// reno-plus24.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus24_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // rr (reno-plus24.js:56), called directly
        static double H618(double y_598) { return (6D * ((y_598 < 4D) ? (0.45 + ((0.5 * y_598) / 4D)) : (0.95 + ((1.3 * (y_598 - 4D)) / 9D)))); }
        // sl (reno-plus24.js:56), called directly
        static double H630(double y_606) { return ((y_606 < 4D) ? 0.75 : 0.867); }
        // r (reno-plus24.js:144), called directly
        static double H1326(double y_1315) { return ((9D * (0.9 + ((0.1 * (y_1315 - 13.7)) / 9D))) + 0.04); }
        // rV (reno-plus24.js:612), called directly
        static double H5131(double y_5057) { return (6D * ((y_5057 < 7D) ? (0.86 + ((0.14 * y_5057) / 7D)) : (1D - ((0.34 * (y_5057 - 7D)) / 13D)))); }
        // rC (reno-plus24.js:697), called directly
        static double H5985(double y_5902) { return (10D * (0.8 + ((0.2 * (y_5902 - 1D)) / 14D))); }
        // rS (reno-plus24.js:749), called directly
        static double H6342(double y_6316) { return (15.2 * (0.72 + ((0.28 * (y_6316 - 33D)) / 5D))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^<g transform=\"translate\\([^\"]*\\) scale\\([^\"]*\\)\">.*?<\\/g>", "");
_ic = NewIC(159);
_mc = NewMC(467);
_sh = new Shape[467];
_ln = new string[][] {
new string[] { "faces", "pts", "col", "cv", "zb", "noOut" },
new string[] { "q", "n" },
new string[] { "q", "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "noOut" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "op" },
new string[] { "r", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "yaw" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit" },
new string[] { "op" },
new string[] { "n" },
new string[] { "r", "h", "dx", "y" },
new string[] { "op", "emit" },
new string[] { "op", "emit" },
new string[] { "op", "emit" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit", "op" },
new string[] { "op" },
new string[] { "sy", "k", "n", "shine", "mat" },
new string[] { "n", "noOut" },
new string[] { "sy", "k", "n", "emit", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "op" },
new string[] { "r" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sx", "sy", "k", "n", "yaw" },
new string[] { "n", "noOut" },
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
new string[] { "sy", "k", "n", "mat", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n", "shine" },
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
new string[] { "mat", "n" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n", "mat", "yaw" },
new string[] { "op" },
new string[] { "fx" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit" },
new string[] { "emit", "op" },
new string[] { "emit" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "op" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "mat", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "mat", "n" },
new string[] { "n", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit" },
new string[] { "emit" },
new string[] { "emit" },
new string[] { "build" },
new string[] { "op" },
new string[] { "emit" },
new string[] { "n", "noOut" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "k", "n", "sy" },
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
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit" },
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
new string[] { "emit", "op" },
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
new string[] { "emit" },
new string[] { "emit" },
new string[] { "emit" },
new string[] { "emit" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "col", "cx", "cz", "yaw", "y", "w", "d" },
new string[] { "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r", "yaw", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "front" },
new string[] { "w", "d", "small", "topH", "build", "fx" },
new string[] { "n", "shine", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "mat", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "defs", "back", "front" },
new string[] { "w", "d", "small", "topH", "build", "fx" },
new string[] { "r", "yaw", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r" },
new string[] { "op" },
new string[] { "n", "shine" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "op", "shine" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "op" },
new string[] { "k", "n" },
new string[] { "front" },
new string[] { "w", "d", "small", "topH", "build", "fx" },
new string[] { "r", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "op", "shine", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "k", "n", "sy" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "sx", "sy", "sz", "k", "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "sx", "sy", "sz", "k", "n" },
new string[] { "sx", "sy", "sz", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "n", "mat", "shine", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "k", "n", "mat" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "defs", "front" },
new string[] { "w", "d", "small", "topH", "build", "fx" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit", "op" },
new string[] { "r" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "r" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "build" },
new string[] { "fx", "build", "layers" },
new string[] { "pl" },
new string[] { "n", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "op" },
new string[] { "n" },
new string[] { "k", "n", "sy" },
new string[] { "build" },
new string[] { "pl" },
new string[] { "n", "shine", "rg" },
new string[] { "n", "rg" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit", "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "emit", "op" },
new string[] { "emit", "op" },
new string[] { "sy", "k", "n" },
new string[] { "n", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "emit", "op" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "k", "n" },
new string[] { "build" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build", "layers", "fx" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "LIV-002", "LIV-042", "LIV-062", "LIV-082", "LIV-023", "LIV-063", "LIV-083", "LIV-056", "LIV-076", "LIV-019", "LIV-039", "LIV-059", "LIV-015", "LIV-055", "LIV-095", "LIV-008", "LIV-028", "LIV-048", "LIV-068", "LIV-088", "LIV-020", "LIV-100", "LIV-099" },
new string[] { "dec", "spot", "elP", "wv", "at", "rrect", "ext", "ringY", "ringC" }
};
Call(Named(boot_64 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic58 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V box_11 = default;
V cyl_12 = default;
V ball_13 = default;
V shade_14 = default;
V mix_15 = default;
V N_16 = default;
double PI_17 = 0;
V BR_18 = default;
V CH_19 = default;
V tilt_20 = default;
V rotF_21 = default;
V rod_22 = default;
V pipe_23 = default;
V M__24 = default;
V W__25 = default;
V F__26 = default;
V PL_27 = default;
V rep_28 = default;
V band_29 = default;
V R0_30 = default;
V glue_31 = default;
V rp_32 = default;
V book_33 = default;
V add_34 = default;
V sub_35 = default;
V mul_36 = default;
V cr_37 = default;
V nz_38 = default;
V X3_39 = default;
V Y3_40 = default;
V Z3_41 = default;
V cN_42 = default;
V wv_43 = default;
V dec_44 = default;
V elP_45 = default;
V spot_46 = default;
V rrect_47 = default;
V bb_48 = default;
V at_49 = default;
V ext_50 = default;
V ringY_51 = default;
V ringC_52 = default;
V ST62_53 = default;
V grainX_54 = default;
V speck_55 = default;
V seg_56 = default;
V edit23_57 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic58[0]), "RenoDraw", ref _ic58[1]);
X_9 = GetC(GV("window", ref _ic58[2]), "House3D", ref _ic58[3]);
if (!(Truthy((((((RD_8 is var _t59 && !Truthy(_t59) ? _t59 : GetC(RD_8, "PLUS23", ref _ic58[4])) is var _t60 && !Truthy(_t60) ? _t60 : GetC(RD_8, "H22", ref _ic58[5])) is var _t61 && !Truthy(_t61) ? _t61 : GetC(RD_8, "H16", ref _ic58[6])) is var _t62 && !Truthy(_t62) ? _t62 : X_9) is var _t63 && !Truthy(_t63) ? _t63 : GetC(X_9, "K", ref _ic58[7]))))) {
Call(GV("setTimeout", ref _ic58[8]), V.Undef, boot_64.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS24", ref _ic58[9]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic58[10]);
{ V _t65 = K_10;
if (_t65.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t65));
{ V _t66 = Get(_t65, "box");
box_11 = _t66; }
{ V _t67 = Get(_t65, "cyl");
cyl_12 = _t67; }
{ V _t68 = Get(_t65, "ball");
ball_13 = _t68; }
{ V _t69 = Get(_t65, "shade");
shade_14 = _t69; }
{ V _t70 = Get(_t65, "mix");
mix_15 = _t70; } }
N_16 = GetC(RD_8, "N", ref _ic58[11]);
PI_17 = System.Math.PI;
BR_18 = ((V)("#d4a548"));
CH_19 = ((V)("#d5dde2"));
{ V _t71 = GetC(RD_8, "H16", ref _ic58[12]);
if (_t71.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t71));
{ V _t72 = Get(_t71, "tilt");
tilt_20 = _t72; }
{ V _t73 = Get(_t71, "rotF");
rotF_21 = _t73; }
{ V _t74 = Get(_t71, "rod");
rod_22 = _t74; }
{ V _t75 = Get(_t71, "pipe");
pipe_23 = _t75; }
{ V _t76 = Get(_t71, "M_");
M__24 = _t76; }
{ V _t77 = Get(_t71, "W_");
W__25 = _t77; }
{ V _t78 = Get(_t71, "F_");
F__26 = _t78; }
{ V _t79 = Get(_t71, "PL");
PL_27 = _t79; }
{ V _t80 = Get(_t71, "rep");
rep_28 = _t80; } }
{ V _t81 = GetC(RD_8, "H22", ref _ic58[13]);
if (_t81.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t81));
{ V _t82 = Get(_t81, "band");
band_29 = _t82; }
{ V _t83 = Get(_t81, "R0");
R0_30 = _t83; }
{ V _t84 = Get(_t81, "glue");
glue_31 = _t84; }
{ V _t85 = Get(_t81, "rp");
rp_32 = _t85; }
{ V _t86 = Get(_t81, "book");
book_33 = _t86; } }
add_34 = FnTup((V _arrowThis95, int _argc87, V a_93, V b_94, V _a91, V _a92, V[] _rest88) => {
return new Tup(Add(GetI(a_93, 0), GetI(b_94, 0)), Add(GetI(a_93, 1), GetI(b_94, 1)), Add(GetI(a_93, 2), GetI(b_94, 2)));
}, 2, "", true);
sub_35 = FnTup((V _arrowThis104, int _argc96, V a_102, V b_103, V _a100, V _a101, V[] _rest97) => {
return new Tup(((V)((ToNum(GetI(a_102, 0)) - ToNum(GetI(b_103, 0))))), ((V)((ToNum(GetI(a_102, 1)) - ToNum(GetI(b_103, 1))))), ((V)((ToNum(GetI(a_102, 2)) - ToNum(GetI(b_103, 2))))));
}, 2, "", true);
mul_36 = FnTup((V _arrowThis113, int _argc105, V a_111, V k_112, V _a109, V _a110, V[] _rest106) => {
return new Tup(((V)((ToNum(GetI(a_111, 0)) * ToNum(k_112)))), ((V)((ToNum(GetI(a_111, 1)) * ToNum(k_112)))), ((V)((ToNum(GetI(a_111, 2)) * ToNum(k_112)))));
}, 2, "", true);
cr_37 = FnTup((V _arrowThis122, int _argc114, V a_120, V b_121, V _a118, V _a119, V[] _rest115) => {
return new Tup(((V)(((ToNum(GetI(a_120, 1)) * ToNum(GetI(b_121, 2))) - (ToNum(GetI(a_120, 2)) * ToNum(GetI(b_121, 1)))))), ((V)(((ToNum(GetI(a_120, 2)) * ToNum(GetI(b_121, 0))) - (ToNum(GetI(a_120, 0)) * ToNum(GetI(b_121, 2)))))), ((V)(((ToNum(GetI(a_120, 0)) * ToNum(GetI(b_121, 1))) - (ToNum(GetI(a_120, 1)) * ToNum(GetI(b_121, 0)))))));
}, 2, "", true);
nz_38 = FnTup((V _arrowThis130, int _argc123, V a_129, V _a126, V _a127, V _a128, V[] _rest124) => {
V L_131 = default;
L_131 = (((V)(Hypot(ToNum(GetI(a_129, 0)), ToNum(GetI(a_129, 1)), ToNum(GetI(a_129, 2))))) is var _t132 && Truthy(_t132) ? _t132 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(a_129, 0)) / ToNum(L_131)))), ((V)((ToNum(GetI(a_129, 1)) / ToNum(L_131)))), ((V)((ToNum(GetI(a_129, 2)) / ToNum(L_131)))));
return default;
}, 1, "", true);
X3_39 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)));
Y3_40 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
Z3_41 = Arr(((V)(0D)), ((V)(0D)), ((V)(1D)));
cN_42 = FnTup((V _arrowThis140, int _argc133, V a_139, V _a136, V _a137, V _a138, V[] _rest134) => {
return new Tup(((V)(FdLibm.Cos(ToNum(a_139)))), ((V)(0D)), ((V)(FdLibm.Sin(ToNum(a_139)))));
}, 1, "", true);
wv_43 = Fn((V _arrowThis149, int _argc141, V m_147, V f_148, V _a145, V _a146, V[] _rest142) => {
return Call(rep_28, V.Undef, Add(m_147, ((V)(1D))), Fn((V _arrowThis157, int _argc150, V i_156, V _a153, V _a154, V _a155, V[] _rest151) => {
return Call(f_148, V.Undef, ((V)((ToNum(i_156) / ToNum(m_147)))));
}, 1, "", true));
}, 2, "", true);
dec_44 = Fn((V _arrowThis166, int _argc158, V col_164, V o_165, V _a162, V _a163, V[] _rest159) => {
IC[] _ic221 = _ic;
V S_167 = default;
double LF_168 = 0;
S_167 = Object_assign(Lit(ref _sh[0], _ln[0], Arr(), Arr(), col_164, ((V)(0D)), ((V)(0D)), ((V)(1D))), (o_165 is var _t169 && Truthy(_t169) ? _t169 : NewObj(0).V));
LF_168 = 0.05;
SetC(S_167, "line", Fn((V _arrowThis180, int _argc170, V P_176, V Nn_177, V w_178, V tp_179, V[] _rest171) => {
MC[] _mc206 = _mc;
IC[] _ic210 = _ic;
V n_181 = default;
V nn_182 = default;
V L_183 = default;
n_181 = GetLen(P_176);
if (LtN(n_181, 2D)) {
return S_167;
}
nn_182 = Fn((V _arrowThis191, int _argc184, V i_190, V _a187, V _a188, V _a189, V[] _rest185) => {
return (GetI(Nn_177, 0).IsArr ? GetK(Nn_177, i_190) : Nn_177);
}, 1, "", true);
L_183 = InvokeC(P_176, "map", ref _mc206[0], FnTup((V _arrowThis200, int _argc192, V p_198, V i_199, V _a196, V _a197, V[] _rest193) => {
V t_201 = default;
V q_202 = default;
V sd_203 = default;
double k_204 = 0;
V b_205 = default;
t_201 = Call(nz_38, V.Undef, Call(sub_35, V.Undef, GetIdx(P_176, Min((ToNum(n_181) - 1D), ToNum(Add(i_199, ((V)(1D)))))), GetIdx(P_176, Max(0D, (ToNum(i_199) - 1D)))));
q_202 = Call(nn_182, V.Undef, i_199);
sd_203 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, t_201, q_202));
k_204 = (((Truthy(tp_179) ? Max(0.2, FdLibm.Sin(((PI_17 * ToNum(i_199)) / (ToNum(n_181) - 1D)))) : 1D) * ToNum(w_178)) / 2D);
b_205 = Call(add_34, V.Undef, p_198, Call(mul_36, V.Undef, q_202, ((V)(LF_168))));
return new Tup(Call(add_34, V.Undef, b_205, Call(mul_36, V.Undef, sd_203, ((V)(k_204)))), Call(add_34, V.Undef, b_205, Call(mul_36, V.Undef, sd_203, ((V)((-k_204))))));
return default;
}, 2, "", true));
{
double i_207 = 0;
i_207 = 0D;
while (true) {
if (!((i_207 < (ToNum(n_181) - 1D)))) break;
V q_209 = default;
q_209 = Arr(GetI(GetIdx(L_183, i_207), 0), GetI(GetIdx(L_183, (i_207 + 1D)), 0), GetI(GetIdx(L_183, (i_207 + 1D)), 1), GetI(GetIdx(L_183, i_207), 1));
PushC(GetC(S_167, "faces", ref _ic210[14]), ref _mc206[1], Lit(ref _sh[1], _ln[1], q_209, Call(nz_38, V.Undef, Call(add_34, V.Undef, Call(nn_182, V.Undef, ((V)(i_207))), Call(nn_182, V.Undef, ((V)((i_207 + 1D))))))));
InvokeC(q_209, "forEach", ref _mc206[4], Fn((V _arrowThis218, int _argc211, V p_217, V _a214, V _a215, V _a216, V[] _rest212) => {
MC[] _mc219 = _mc;
IC[] _ic220 = _ic;
return PushC(GetC(S_167, "pts", ref _ic220[15]), ref _mc219[3], InvokeC(p_217, "slice", ref _mc219[2]));
}, 1, "", true));
i_207++;
}
}
return S_167;
return default;
}, 4, "", true), ref _ic221[16]);
SetC(S_167, "poly", Fn((V _arrowThis230, int _argc222, V P_228, V n_229, V _a226, V _a227, V[] _rest223) => {
MC[] _mc240 = _mc;
IC[] _ic241 = _ic;
V q_231 = default;
q_231 = InvokeC(P_228, "map", ref _mc240[5], FnTup((V _arrowThis239, int _argc232, V p_238, V _a235, V _a236, V _a237, V[] _rest233) => {
return CallT(add_34, V.Undef, p_238, Call(mul_36, V.Undef, n_229, ((V)(LF_168))));
}, 1, "", true));
PushC(GetC(S_167, "faces", ref _ic241[17]), ref _mc240[7], Lit(ref _sh[2], _ln[2], q_231, InvokeC(n_229, "slice", ref _mc240[6])));
InvokeC(q_231, "forEach", ref _mc240[10], Fn((V _arrowThis249, int _argc242, V p_248, V _a245, V _a246, V _a247, V[] _rest243) => {
MC[] _mc250 = _mc;
IC[] _ic251 = _ic;
return PushC(GetC(S_167, "pts", ref _ic251[18]), ref _mc250[9], InvokeC(p_248, "slice", ref _mc250[8]));
}, 1, "", true));
return S_167;
return default;
}, 2, "", true), ref _ic221[19]);
return S_167;
return default;
}, 2, "", true);
elP_45 = Fn((V _arrowThis264, int _argc252, V c_258, V u_259, V v_260, V rx_261, V[] _rest253) => {
V ry_262 = default;
V m_263 = default;
ry_262 = (_argc252 > 4 ? _rest253[0] : V.Undef);
m_263 = (_argc252 > 5 ? _rest253[1] : V.Undef);
return Call(rep_28, V.Undef, (m_263 is var _t265 && Truthy(_t265) ? _t265 : ((V)(10D))), FnTup((V _arrowThis273, int _argc266, V i_272, V _a269, V _a270, V _a271, V[] _rest267) => {
double a_274 = 0;
a_274 = (((ToNum(i_272) / ToNum((m_263 is var _t275 && Truthy(_t275) ? _t275 : ((V)(10D))))) * 2D) * PI_17);
return CallT(add_34, V.Undef, c_258, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_259, ((V)((FdLibm.Cos(a_274) * ToNum(rx_261))))), Call(mul_36, V.Undef, v_260, ((V)((FdLibm.Sin(a_274) * ToNum(ry_262)))))));
return default;
}, 1, "", true));
}, 6, "", true);
spot_46 = Fn((V _arrowThis289, int _argc276, V D_282, V c_283, V n_284, V rx_285, V[] _rest277) => {
MC[] _mc296 = _mc;
V u_290 = default;
V v_291 = default;
V ry_286 = default;
V rot_287 = default;
V m_288 = default;
ry_286 = (_argc276 > 4 ? _rest277[0] : V.Undef);
rot_287 = (_argc276 > 5 ? _rest277[1] : V.Undef);
m_288 = (_argc276 > 6 ? _rest277[2] : V.Undef);
u_290 = ((System.Math.Abs(ToNum(GetI(n_284, 1))) > 0.9) ? X3_39 : Call(nz_38, V.Undef, Call(cr_37, V.Undef, Y3_40, n_284)));
v_291 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, n_284, u_290));
if (Truthy(rot_287)) {
double a_292 = 0;
double b_293 = 0;
V u2_294 = default;
a_292 = FdLibm.Cos(ToNum(rot_287));
b_293 = FdLibm.Sin(ToNum(rot_287));
u2_294 = Call(add_34, V.Undef, Call(mul_36, V.Undef, u_290, ((V)(a_292))), Call(mul_36, V.Undef, v_291, ((V)(b_293))));
v_291 = Call(add_34, V.Undef, Call(mul_36, V.Undef, v_291, ((V)(a_292))), Call(mul_36, V.Undef, u_290, ((V)((-b_293)))));
u_290 = u2_294;
}
return InvokeC(D_282, "poly", ref _mc296[11], Call(elP_45, V.Undef, c_283, u_290, v_291, rx_285, ry_286, (m_288 is var _t295 && Truthy(_t295) ? _t295 : ((V)(8D)))), n_284);
return default;
}, 7, "", true);
rrect_47 = Fn((V _arrowThis311, int _argc297, V cx_303, V y_304, V cz_305, V w_306, V[] _rest298) => {
MC[] _mc332 = _mc;
double c_312 = 0;
double s_313 = 0;
V d_307 = default;
V yaw_308 = default;
V ox_309 = default;
V oz_310 = default;
d_307 = (_argc297 > 4 ? _rest298[0] : V.Undef);
yaw_308 = (_argc297 > 5 ? _rest298[1] : V.Undef);
ox_309 = (_argc297 > 6 ? _rest298[2] : V.Undef);
oz_310 = (_argc297 > 7 ? _rest298[3] : V.Undef);
c_312 = FdLibm.Cos(ToNum((yaw_308 is var _t314 && Truthy(_t314) ? _t314 : ((V)(0D)))));
s_313 = FdLibm.Sin(ToNum((yaw_308 is var _t315 && Truthy(_t315) ? _t315 : ((V)(0D)))));
ox_309 = (ox_309 is var _t316 && Truthy(_t316) ? _t316 : ((V)(0D)));
oz_310 = (oz_310 is var _t317 && Truthy(_t317) ? _t317 : ((V)(0D)));
return InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D)))), "map", ref _mc332[12], FnTup((V _arrowThis329, int _argc318, V _a320, V _a321, V _a322, V _a323, V[] _rest319) => {
V u_330 = default;
V v_331 = default;
V a_326 = default;
V b_328 = default;
{ V _t324 = ListOf(_a320);
{ V _t325 = GetIdx(_t324, 0D);
a_326 = _t325; }
{ V _t327 = GetIdx(_t324, 1D);
b_328 = _t327; }
}
u_330 = Add(ox_309, ((V)(((ToNum(a_326) * ToNum(w_306)) / 2D))));
v_331 = Add(oz_310, ((V)(((ToNum(b_328) * ToNum(d_307)) / 2D))));
return new Tup(((V)((ToNum(Add(cx_303, ((V)((ToNum(u_330) * c_312))))) - (ToNum(v_331) * s_313)))), y_304, Add(Add(cz_305, ((V)((ToNum(u_330) * s_313)))), ((V)((ToNum(v_331) * c_312)))));
return default;
}, 1, "", true));
return default;
}, 8, "", true);
bb_48 = Fn((V _arrowThis340, int _argc333, V S_339, V _a336, V _a337, V _a338, V[] _rest334) => {
MC[] _mc353 = _mc;
IC[] _ic352 = _ic;
V L_341 = default;
L_341 = Arr(((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))));
InvokeC(GetC(S_339, "pts", ref _ic352[20]), "forEach", ref _mc353[13], Fn((V _arrowThis349, int _argc342, V p_348, V _a345, V _a346, V _a347, V[] _rest343) => {
{
double k_350 = 0;
k_350 = 0D;
while (true) {
if (!((k_350 < 3D))) break;
if (Lt(GetIdx(p_348, k_350), GetIdx(L_341, (2D * k_350)))) {
SetIdx(L_341, (2D * k_350), GetIdx(p_348, k_350));
}
if (Gt(GetIdx(p_348, k_350), GetIdx(L_341, ((2D * k_350) + 1D)))) {
SetIdx(L_341, ((2D * k_350) + 1D), GetIdx(p_348, k_350));
}
k_350++;
}
}
return default;
}, 1, "", true));
return L_341;
return default;
}, 1, "", true);
at_49 = Fn((V _arrowThis365, int _argc354, V o_360, V p_361, V col_362, V m_363, V[] _rest355) => {
MC[] _mc383 = _mc;
V best_366 = default;
double bv_367 = 0;
V all_364 = default;
all_364 = (_argc354 > 4 ? _rest355[0] : V.Undef);
m_363 = (m_363.IsNullish ? ((V)(0.6)) : m_363);
best_366 = V.Null;
bv_367 = 1000000000000000000D;
InvokeC(o_360, "forEach", ref _mc383[14], Fn((V _arrowThis375, int _argc368, V S_374, V _a371, V _a372, V _a373, V[] _rest369) => {
IC[] _ic378 = _ic;
Tup L_376 = default;
double v_377 = 0;
if (Truthy((((GetC(S_374, "par", ref _ic378[21]) is var _t379 && !Truthy(_t379) ? _t379 : (!(Truthy(all_364)) ? V.True : V.False)) is var _t381 && Truthy(_t381) ? _t381 : (col_362 is var _t380 && !Truthy(_t380) ? _t380 : (!SEq(GetC(S_374, "col", ref _ic378[22]), col_362) ? V.True : V.False))) is var _t382 && Truthy(_t382) ? _t382 : (!(Truthy(GetC(S_374, "pts", ref _ic378[23]))) ? V.True : V.False)))) {
return default;
}
L_376 = CallT(bb_48, V.Undef, S_374);
if ((((((LtN(GetI(p_361, 0), (ToNum(L_376.Get(0)) - ToNum(m_363))) || Gt(GetI(p_361, 0), Add(L_376.Get(1), m_363))) || LtN(GetI(p_361, 1), (ToNum(L_376.Get(2)) - ToNum(m_363)))) || Gt(GetI(p_361, 1), Add(L_376.Get(3), m_363))) || LtN(GetI(p_361, 2), (ToNum(L_376.Get(4)) - ToNum(m_363)))) || Gt(GetI(p_361, 2), Add(L_376.Get(5), m_363)))) {
return default;
}
v_377 = ((((ToNum(L_376.Get(1)) - ToNum(L_376.Get(0))) + 0.1) * ((ToNum(L_376.Get(3)) - ToNum(L_376.Get(2))) + 0.1)) * ((ToNum(L_376.Get(5)) - ToNum(L_376.Get(4))) + 0.1));
if ((v_377 < bv_367)) {
bv_367 = v_377;
best_366 = S_374;
}
return default;
}, 1, "", true));
return best_366;
return default;
}, 5, "", true);
ext_50 = Fn((V _arrowThis393, int _argc384, V src_390, V f_391, V more_392, V _a389, V[] _rest385) => {
return Fn((V _arrowThis401, int _argc394, V S_400, V _a397, V _a398, V _a399, V[] _rest395) => {
IC[] _ic405 = _ic;
V B_402 = default;
V D_403 = default;
B_402 = InvokeK(N_16, src_390, S_400);
D_403 = Object_assign(NewObj(0).V, B_402, (more_392 is var _t404 && Truthy(_t404) ? _t404 : NewObj(0).V));
if (Truthy(GetC(B_402, "build", ref _ic405[24]))) {
SetC(D_403, "build", Fn((V _arrowThis413, int _argc406, V _a408, V _a409, V _a410, V _a411, V[] _rest407) => {
V o_414 = default;
V a_412 = default;
a_412 = RestArgs(0, _argc406, _a408, _a409, _a410, _a411, _rest407);
o_414 = InvokeSpread(B_402, "build", new ArrBuilder().Spread(a_412).V);
Call(f_391, V.Undef, o_414, Call(glue_31, V.Undef, o_414), Call(R0_30, V.Undef, ((V)(JsStrBuf.Begin().V(src_390).S("24").End()))));
return o_414;
return default;
}, 1, "", true), ref _ic405[25]);
}
return D_403;
return default;
}, 1, "", true);
}, 3, "", true);
ringY_51 = Fn((V _arrowThis428, int _argc415, V D_421, V cx_422, V cz_423, V r_424, V[] _rest416) => {
MC[] _mc438 = _mc;
V y_425 = default;
V w_426 = default;
V m_427 = default;
y_425 = (_argc415 > 4 ? _rest416[0] : V.Undef);
w_426 = (_argc415 > 5 ? _rest416[1] : V.Undef);
m_427 = (_argc415 > 6 ? _rest416[2] : V.Undef);
return InvokeC(D_421, "line", ref _mc438[15], Call(wv_43, V.Undef, (m_427 is var _t429 && Truthy(_t429) ? _t429 : ((V)(40D))), FnTup((V _arrowThis437, int _argc430, V t_436, V _a433, V _a434, V _a435, V[] _rest431) => {
return new Tup(Add(cx_422, ((V)((FdLibm.Cos(((ToNum(t_436) * 2D) * PI_17)) * ToNum(r_424))))), y_425, Add(cz_423, ((V)((FdLibm.Sin(((ToNum(t_436) * 2D) * PI_17)) * ToNum(r_424))))));
}, 1, "", true)), Y3_40, w_426);
}, 7, "", true);
ringC_52 = Fn((V _arrowThis454, int _argc439, V D_445, V cx_446, V cz_447, V r_448, V[] _rest440) => {
MC[] _mc475 = _mc;
V y_449 = default;
V w_450 = default;
V m_451 = default;
V wob_452 = default;
V ph_453 = default;
y_449 = (_argc439 > 4 ? _rest440[0] : V.Undef);
w_450 = (_argc439 > 5 ? _rest440[1] : V.Undef);
m_451 = (_argc439 > 6 ? _rest440[2] : V.Undef);
wob_452 = (_argc439 > 7 ? _rest440[3] : V.Undef);
ph_453 = (_argc439 > 8 ? _rest440[4] : V.Undef);
return InvokeC(D_445, "line", ref _mc475[16], Call(wv_43, V.Undef, (m_451 is var _t455 && Truthy(_t455) ? _t455 : ((V)(40D))), FnTup((V _arrowThis463, int _argc456, V t_462, V _a459, V _a460, V _a461, V[] _rest457) => {
double a_464 = 0;
a_464 = ((ToNum(t_462) * 2D) * PI_17);
return new Tup(Add(cx_446, ((V)((FdLibm.Cos(a_464) * ToNum(r_448))))), Add(y_449, ((V)((Truthy(wob_452) ? (ToNum(wob_452) * FdLibm.Sin(ToNum(Add(((V)((a_464 * 3D))), (ph_453 is var _t465 && Truthy(_t465) ? _t465 : ((V)(0D))))))) : 0D)))), Add(cz_447, ((V)((FdLibm.Sin(a_464) * ToNum(r_448))))));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, (m_451 is var _t466 && Truthy(_t466) ? _t466 : ((V)(40D))), FnTup((V _arrowThis474, int _argc467, V t_473, V _a470, V _a471, V _a472, V[] _rest468) => {
return CallT(cN_42, V.Undef, ((V)(((ToNum(t_473) * 2D) * PI_17))));
}, 1, "", true)), w_450);
}, 9, "", true);
SetC(N_16, "torch24", Call(ext_50, V.Undef, ((V)("torch22")), Fn((V _arrowThis485, int _argc476, V o_482, V on_483, V R_484, V _a481, V[] _rest477) => {
MC[] _mc519 = _mc;
V ST_486 = default;
double TA_487 = 0;
V piv_488 = default;
V RT_489 = default;
V P_490 = default;
V BS_491 = default;
V PO_492 = default;
V TP_493 = default;
V SH_494 = default;
V CD_495 = default;
ST_486 = ((V)("#8a8f94"));
TA_487 = (-0.22);
piv_488 = Arr(((V)(7D)), ((V)(121D)), ((V)(7D)));
RT_489 = Call(rotF_21, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TA_487)));
P_490 = Fn((V _arrowThis503, int _argc496, V v_502, V _a499, V _a500, V _a501, V[] _rest497) => {
return Call(rp_32, V.Undef, RT_489, piv_488, v_502);
}, 1, "", true);
BS_491 = Call(at_49, V.Undef, o_482, Arr(((V)(9D)), ((V)(1D)), ((V)(0D))), ST_486);
if (Truthy(BS_491)) {
V d1_504 = default;
V d2_505 = default;
V d3_506 = default;
V SK_507 = default;
V SK2_508 = default;
V SK3_509 = default;
d1_504 = Call(dec_44, V.Undef, ((V)("#dfe4e8")), Lit(ref _sh[3], _ln[3], ((V)(0.5))));
d2_505 = Call(dec_44, V.Undef, ((V)("#3e3428")), Lit(ref _sh[4], _ln[4], ((V)(0.55))));
d3_506 = Call(dec_44, V.Undef, ((V)("#9a5a2e")), Lit(ref _sh[5], _ln[5], ((V)(0.6))));
InvokeC(Arr(((V)(4D)), ((V)(5.6)), ((V)(7.2)), ((V)(8.8)), ((V)(10D))), "forEach", ref _mc519[17], Fn((V _arrowThis518, int _argc510, V r_516, V k_517, V _a514, V _a515, V[] _rest511) => {
return Call(ringY_51, V.Undef, d1_504, ((V)(0D)), ((V)(0D)), r_516, ((V)(3D)), ((V)((NumTruthy((ToNum(k_517) % 2D)) ? 0.12 : 0.2))), ((V)(48D)));
}, 2, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis526, int _argc520, V _a522, V _a523, V _a524, V _a525, V[] _rest521) => {
MC[] _mc532 = _mc;
double a_527 = 0;
double r_528 = 0;
double L_529 = 0;
V b_530 = default;
V p_531 = default;
a_527 = ((ToNum(Call(R_484, V.Undef)) * 2D) * PI_17);
r_528 = (4.4 + (ToNum(Call(R_484, V.Undef)) * 5D));
L_529 = (1.2 + (ToNum(Call(R_484, V.Undef)) * 2D));
b_530 = Add(((V)((a_527 + 1.3))), Call(R_484, V.Undef));
p_531 = Arr(((V)((FdLibm.Cos(a_527) * r_528))), ((V)(3D)), ((V)((FdLibm.Sin(a_527) * r_528))));
InvokeC(d2_505, "line", ref _mc532[18], Arr(p_531, Call(add_34, V.Undef, p_531, Arr(((V)((FdLibm.Cos(ToNum(b_530)) * L_529))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(b_530)) * L_529)))))), Y3_40, ((V)(0.18)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis539, int _argc533, V _a535, V _a536, V _a537, V _a538, V[] _rest534) => {
double a_540 = 0;
double r_541 = 0;
a_540 = ((ToNum(Call(R_484, V.Undef)) * 2D) * PI_17);
r_541 = (4.2 + (ToNum(Call(R_484, V.Undef)) * 5.6));
Call(spot_46, V.Undef, d3_506, Arr(((V)((FdLibm.Cos(a_540) * r_541))), ((V)(3D)), ((V)((FdLibm.Sin(a_540) * r_541)))), Y3_40, ((V)((0.3 + (ToNum(Call(R_484, V.Undef)) * 0.6)))), ((V)((0.2 + (ToNum(Call(R_484, V.Undef)) * 0.35)))), ((V)((ToNum(Call(R_484, V.Undef)) * 3D))));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis548, int _argc542, V _a544, V _a545, V _a546, V _a547, V[] _rest543) => {
double a_549 = 0;
a_549 = ((ToNum(Call(R_484, V.Undef)) * 2D) * PI_17);
Call(spot_46, V.Undef, d3_506, Arr(((V)((FdLibm.Cos(a_549) * 11.9))), ((V)(1.4)), ((V)((FdLibm.Sin(a_549) * 11.9)))), Call(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(a_549))), ((V)(0.78)), ((V)(FdLibm.Sin(a_549))))), ((V)((0.6 + (ToNum(Call(R_484, V.Undef)) * 0.6)))), ((V)(0.3)), ((V)(0D)));
return default;
}, 0, "", true));
SK_507 = Call(dec_44, V.Undef, ((V)("#f28a3a")));
InvokeC(SK_507, "poly", ref _mc519[19], Call(elP_45, V.Undef, Arr(((V)(5D)), ((V)(3D)), ((V)((-4.6)))), X3_39, Z3_41, ((V)(2.2)), ((V)(1.5)), ((V)(14D))), Y3_40);
SK2_508 = Call(dec_44, V.Undef, ((V)("#fff4dc")));
InvokeC(SK2_508, "poly", ref _mc519[20], Call(elP_45, V.Undef, Arr(((V)(5D)), ((V)(3D)), ((V)((-4.6)))), X3_39, Z3_41, ((V)(1.5)), ((V)(0.95)), ((V)(12D))), Y3_40);
SK3_509 = Call(dec_44, V.Undef, ((V)("#5a3a22")));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis557, int _argc550, V i_556, V _a553, V _a554, V _a555, V[] _rest551) => {
MC[] _mc558 = _mc;
return InvokeC(SK3_509, "line", ref _mc558[21], Arr(Arr(((V)((4.1 + (ToNum(i_556) * 0.42)))), ((V)(3D)), ((V)((-5.1)))), Arr(((V)((4.1 + (ToNum(i_556) * 0.42)))), ((V)(3D)), ((V)((-4.1))))), Y3_40, ((V)((NumTruthy((ToNum(i_556) % 2D)) ? 0.12 : 0.22))));
}, 1, "", true));
Call(on_483, V.Undef, BS_491, Arr(Call(band_29, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13.06)), ((V)(0.9)), ((V)("#2a2b30")), Lit(ref _sh[6], _ln[6], ((V)(26D)), ((V)(1D)))), d1_504, d2_505, d3_506, SK_507, SK2_508, SK3_509));
}
PO_492 = Call(at_49, V.Undef, o_482, Arr(((V)(0.4)), ((V)(27D)), ((V)(0.2))), ST_486);
if (Truthy(PO_492)) {
double y_559 = 0;
double x_560 = 0;
double z_561 = 0;
V d_562 = default;
y_559 = 33D;
x_560 = ((0.8 * (y_559 - 5.4)) / 42.6);
z_561 = ((0.4 * (y_559 - 5.4)) / 42.6);
d_562 = Call(dec_44, V.Undef, ((V)("#8a4a24")), Lit(ref _sh[7], _ln[7], ((V)(0.6))));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis569, int _argc563, V _a565, V _a566, V _a567, V _a568, V[] _rest564) => {
double a_570 = 0;
double yy_571 = 0;
double xx_572 = 0;
double zz_573 = 0;
a_570 = ((ToNum(Call(R_484, V.Undef)) * 2D) * PI_17);
yy_571 = (8D + (ToNum(Call(R_484, V.Undef)) * 36D));
xx_572 = ((0.8 * (yy_571 - 5.4)) / 42.6);
zz_573 = ((0.4 * (yy_571 - 5.4)) / 42.6);
Call(spot_46, V.Undef, d_562, Arr(((V)((xx_572 + FdLibm.Cos(a_570)))), ((V)(yy_571)), ((V)((zz_573 + FdLibm.Sin(a_570))))), Call(cN_42, V.Undef, ((V)(a_570))), ((V)(0.32)), ((V)((0.5 + (ToNum(Call(R_484, V.Undef)) * 0.7)))), ((V)(0D)));
return default;
}, 0, "", true));
Call(on_483, V.Undef, PO_492, Arr(d_562, Call(cyl_12, V.Undef, ((V)(x_560)), ((V)((y_559 - 1.7))), ((V)(z_561)), ((V)(1.8)), ((V)(3.4)), ((V)("#2a2b30")), Call(PL_27, V.Undef, Lit(ref _sh[8], _ln[8], ((V)(12D))))), Call(band_29, V.Undef, ((V)(x_560)), ((V)((y_559 + 1.1))), ((V)(z_561)), ((V)(1.82)), ((V)(0.35)), ((V)("#5c6166")), Lit(ref _sh[9], _ln[9], ((V)(12D)), ((V)(1D))))));
Call(on_483, V.Undef, PO_492, Arr(Call(box_11, V.Undef, ((V)(x_560)), ((V)((y_559 - 0.8))), ((V)((z_561 + 1.9))), ((V)(1.3)), ((V)(1.4)), ((V)(1.2)), ((V)("#e8e2d4")), Call(PL_27, V.Undef, Lit(ref _sh[10], _ln[10], ((V)(0.4)))))), Z3_41);
}
TP_493 = Call(at_49, V.Undef, o_482, Arr(((V)(0.3)), ((V)(62D)), ((V)(0.5))), ((V)("#b9bec4")), ((V)(0.6)), ((V)(1D)));
if (Truthy(TP_493)) {
V d_574 = default;
d_574 = Call(dec_44, V.Undef, ((V)("#7d8288")), Lit(ref _sh[11], _ln[11], ((V)(0.55))));
InvokeC(Arr(((V)(60.9)), ((V)(62.4)), ((V)(63.8))), "forEach", ref _mc519[22], Fn((V _arrowThis583, int _argc575, V y_581, V k_582, V _a579, V _a580, V[] _rest576) => {
return Call(ringC_52, V.Undef, d_574, ((V)(0.3)), ((V)(0.5)), ((V)(1.62)), y_581, ((V)(0.16)), ((V)(16D)), ((V)(0.25)), k_582);
}, 2, "", true));
Call(on_483, V.Undef, TP_493, Arr(d_574));
Call(on_483, V.Undef, TP_493, Arr(Call(tilt_20, V.Undef, Call(box_11, V.Undef, ((V)(1.95)), ((V)(59.6)), ((V)(1.2)), ((V)(0.25)), ((V)(2.4)), ((V)(1.4)), ((V)("#c6cbd0")), Lit(ref _sh[12], _ln[12], ((V)(0.2)), ((V)(1D)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.25)), Arr(((V)(1.9)), ((V)(62D)), ((V)(1.2))))), X3_39);
}
SH_494 = Call(at_49, V.Undef, o_482, Call(P_490, V.Undef, Arr(((V)(7D)), ((V)(125D)), ((V)(7D)))), ((V)("#eadcbe")), ((V)(0.6)), ((V)(1D)));
if (Truthy(SH_494)) {
V rr_584 = default;
V sl_585 = default;
V pt_586 = default;
V nn_587 = default;
V RB_588 = default;
V HL_589 = default;
V SC_590 = default;
V CK_591 = default;
rr_584 = Fn((V _arrowThis599, int _argc592, V y_598, V _a595, V _a596, V _a597, V[] _rest593) => {
return ((V)((6D * (LtN(y_598, 4D) ? (0.45 + ((0.5 * ToNum(y_598)) / 4D)) : (0.95 + ((1.3 * (ToNum(y_598) - 4D)) / 9D))))));
}, 1, "", true);
sl_585 = Fn((V _arrowThis607, int _argc600, V y_606, V _a603, V _a604, V _a605, V[] _rest601) => {
return ((V)((LtN(y_606, 4D) ? 0.75 : 0.867)));
}, 1, "", true);
pt_586 = Fn((V _arrowThis617, int _argc608, V a_614, V y_615, V k_616, V _a613, V[] _rest609) => {
return Call(P_490, V.Undef, Arr(((V)((7D + ((FdLibm.Cos(ToNum(a_614)) * H618(ToNum(y_615))) * ToNum((k_616 is var _t619 && Truthy(_t619) ? _t619 : ((V)(1.01)))))))), Add(((V)(118D)), y_615), ((V)((7D + ((FdLibm.Sin(ToNum(a_614)) * H618(ToNum(y_615))) * ToNum((k_616 is var _t620 && Truthy(_t620) ? _t620 : ((V)(1.01))))))))));
}, 3, "", true);
nn_587 = Fn((V _arrowThis629, int _argc621, V a_627, V y_628, V _a625, V _a626, V[] _rest622) => {
return Call(RT_489, V.Undef, Call(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(ToNum(a_627)))), ((V)((-H630(ToNum(y_628))))), ((V)(FdLibm.Sin(ToNum(a_627)))))));
}, 2, "", true);
RB_588 = Call(dec_44, V.Undef, ((V)("#cdbb94")), Lit(ref _sh[13], _ln[13], ((V)(0.75))));
HL_589 = Call(dec_44, V.Undef, ((V)("#fff8e6")), Lit(ref _sh[14], _ln[14], ((V)(0.6))));
Call(rep_28, V.Undef, ((V)(20D)), Fn((V _arrowThis638, int _argc631, V i_637, V _a634, V _a635, V _a636, V[] _rest632) => {
MC[] _mc657 = _mc;
double a_639 = 0;
V Y_640 = default;
a_639 = (((ToNum(i_637) / 20D) * 2D) * PI_17);
Y_640 = Call(wv_43, V.Undef, ((V)(8D)), Fn((V _arrowThis648, int _argc641, V t_647, V _a644, V _a645, V _a646, V[] _rest642) => {
return ((V)((0.6 + (ToNum(t_647) * 12D))));
}, 1, "", true));
InvokeC(RB_588, "line", ref _mc657[25], InvokeC(Y_640, "map", ref _mc657[23], Fn((V _arrowThis656, int _argc649, V y_655, V _a652, V _a653, V _a654, V[] _rest650) => {
return Call(pt_586, V.Undef, ((V)(a_639)), y_655);
}, 1, "", true)), InvokeC(Y_640, "map", ref _mc657[24], Fn((V _arrowThis665, int _argc658, V y_664, V _a661, V _a662, V _a663, V[] _rest659) => {
return Call(nn_587, V.Undef, ((V)(a_639)), y_664);
}, 1, "", true)), ((V)(0.3)));
InvokeC(HL_589, "line", ref _mc657[28], InvokeC(Y_640, "map", ref _mc657[26], Fn((V _arrowThis673, int _argc666, V y_672, V _a669, V _a670, V _a671, V[] _rest667) => {
return Call(pt_586, V.Undef, ((V)((a_639 + 0.07))), y_672);
}, 1, "", true)), InvokeC(Y_640, "map", ref _mc657[27], Fn((V _arrowThis681, int _argc674, V y_680, V _a677, V _a678, V _a679, V[] _rest675) => {
return Call(nn_587, V.Undef, ((V)((a_639 + 0.07))), y_680);
}, 1, "", true)), ((V)(0.14)));
return default;
}, 1, "", true));
SC_590 = Call(dec_44, V.Undef, ((V)("#a8743a")), Lit(ref _sh[15], _ln[15], ((V)(0.35))));
Call(spot_46, V.Undef, SC_590, Call(pt_586, V.Undef, ((V)(2.4)), ((V)(10.4))), Call(nn_587, V.Undef, ((V)(2.4)), ((V)(10.4))), ((V)(2.6)), ((V)(1.4)), ((V)(0D)));
Call(spot_46, V.Undef, SC_590, Call(pt_586, V.Undef, ((V)(2.4)), ((V)(10.8))), Call(nn_587, V.Undef, ((V)(2.4)), ((V)(10.8))), ((V)(1.3)), ((V)(0.7)), ((V)(0D)));
CK_591 = Call(dec_44, V.Undef, ((V)("#6a5a40")), Lit(ref _sh[16], _ln[16], ((V)(0.8))));
InvokeC(CK_591, "line", ref _mc519[29], Arr(Call(pt_586, V.Undef, ((V)(1.25)), ((V)(12.6))), Call(pt_586, V.Undef, ((V)(1.32)), ((V)(11D))), Call(pt_586, V.Undef, ((V)(1.24)), ((V)(9.6))), Call(pt_586, V.Undef, ((V)(1.36)), ((V)(8.2))), Call(pt_586, V.Undef, ((V)(1.3)), ((V)(7D)))), Arr(Call(nn_587, V.Undef, ((V)(1.25)), ((V)(12D))), Call(nn_587, V.Undef, ((V)(1.3)), ((V)(11D))), Call(nn_587, V.Undef, ((V)(1.25)), ((V)(9.6))), Call(nn_587, V.Undef, ((V)(1.35)), ((V)(8.2))), Call(nn_587, V.Undef, ((V)(1.3)), ((V)(7D)))), ((V)(0.3)), ((V)(1D)));
Call(on_483, V.Undef, SH_494, Arr(RB_588, HL_589, SC_590, CK_591));
}
CD_495 = Call(at_49, V.Undef, o_482, Arr(((V)((-3D))), ((V)(0.8)), ((V)((-15D)))), ((V)("#3a3b40")));
if (Truthy(CD_495)) {
V LD_682 = default;
LD_682 = Call(dec_44, V.Undef, ((V)("#d9443a")));
InvokeC(LD_682, "poly", ref _mc519[30], Call(elP_45, V.Undef, Arr(((V)((-3D))), ((V)(1.4)), ((V)((-15D)))), X3_39, Z3_41, ((V)(0.5)), ((V)(0.5)), ((V)(8D))), Y3_40);
Call(on_483, V.Undef, CD_495, Arr(Call(box_11, V.Undef, ((V)((-3D))), ((V)(0D)), ((V)((-15D))), ((V)(2.2)), ((V)(1.4)), ((V)(3.6)), ((V)("#f2efe6")), Call(PL_27, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(0.6)), ((V)(0.785))))), LD_682));
}
return default;
}, 3, "", true)), ref _ic58[26]);
SetC(N_16, "arc24", Call(ext_50, V.Undef, ((V)("arc22")), Fn((V _arrowThis692, int _argc683, V o_689, V on_690, V R_691, V _a688, V[] _rest684) => {
MC[] _mc833 = _mc;
V MB_693 = default;
double BX_694 = 0;
double BZ_695 = 0;
double DX_696 = 0;
double DZ_697 = 0;
double DY_698 = 0;
V bez_699 = default;
V BS_700 = default;
V HB_701 = default;
V DM_702 = default;
V CD_703 = default;
MB_693 = ((V)("#f4f1ec"));
BX_694 = (-40D);
BZ_695 = (-8D);
DX_696 = 30D;
DZ_697 = 8D;
DY_698 = 92D;
bez_699 = Fn((V _arrowThis711, int _argc704, V t_710, V _a707, V _a708, V _a709, V[] _rest705) => {
MC[] _mc722 = _mc;
V Q_712 = default;
double u_713 = 0;
Q_712 = Arr(Arr(((V)(BX_694)), ((V)(12D)), ((V)(BZ_695))), Arr(((V)(BX_694)), ((V)(156D)), ((V)(BZ_695))), Arr(((V)(DX_696)), ((V)(158D)), ((V)(DZ_697))), Arr(((V)(DX_696)), ((V)((DY_698 + 14D))), ((V)(DZ_697))));
u_713 = (1D - ToNum(t_710));
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc722[31], Fn((V _arrowThis721, int _argc714, V k_720, V _a717, V _a718, V _a719, V[] _rest715) => {
return ((V)(((((((u_713 * u_713) * u_713) * ToNum(GetK(GetI(Q_712, 0), k_720))) + ((((3D * u_713) * u_713) * ToNum(t_710)) * ToNum(GetK(GetI(Q_712, 1), k_720)))) + ((((3D * u_713) * ToNum(t_710)) * ToNum(t_710)) * ToNum(GetK(GetI(Q_712, 2), k_720)))) + (((ToNum(t_710) * ToNum(t_710)) * ToNum(t_710)) * ToNum(GetK(GetI(Q_712, 3), k_720))))));
}, 1, "", true));
return default;
}, 1, "", true);
BS_700 = Call(at_49, V.Undef, o_689, Arr(((V)((BX_694 + 8D))), ((V)(5D)), ((V)(BZ_695))), MB_693);
if (Truthy(BS_700)) {
V V1_723 = default;
V V2_724 = default;
double h_725 = 0;
V vn_726 = default;
V FZ_727 = default;
V BK_728 = default;
V FX_729 = default;
V FXm_730 = default;
V TPf_731 = default;
V SP_732 = default;
V1_723 = Call(dec_44, V.Undef, ((V)("#9d958a")), Lit(ref _sh[18], _ln[18], ((V)(0.7))));
V2_724 = Call(dec_44, V.Undef, ((V)("#c2bbb0")), Lit(ref _sh[19], _ln[19], ((V)(0.6))));
h_725 = 13D;
vn_726 = Fn((V _arrowThis749, int _argc733, V D_739, V f_740, V n_741, V u0_742, V[] _rest734) => {
MC[] _mc758 = _mc;
V v0_743 = default;
V u1_744 = default;
V v1_745 = default;
V w_746 = default;
V amp_747 = default;
V ph_748 = default;
v0_743 = (_argc733 > 4 ? _rest734[0] : V.Undef);
u1_744 = (_argc733 > 5 ? _rest734[1] : V.Undef);
v1_745 = (_argc733 > 6 ? _rest734[2] : V.Undef);
w_746 = (_argc733 > 7 ? _rest734[3] : V.Undef);
amp_747 = (_argc733 > 8 ? _rest734[4] : V.Undef);
ph_748 = (_argc733 > 9 ? _rest734[5] : V.Undef);
return InvokeC(D_739, "line", ref _mc758[32], Call(wv_43, V.Undef, ((V)(14D)), Fn((V _arrowThis757, int _argc750, V t_756, V _a753, V _a754, V _a755, V[] _rest751) => {
return Call(f_740, V.Undef, Add(Add(u0_742, ((V)(((ToNum(u1_744) - ToNum(u0_742)) * ToNum(t_756))))), ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_756) * 9D))), ph_748))) * ToNum(amp_747)) * 0.4)))), Add(Add(v0_743, ((V)(((ToNum(v1_745) - ToNum(v0_743)) * ToNum(t_756))))), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_756) * 6.3))), ph_748))) * ToNum(amp_747))))));
}, 1, "", true)), n_741, w_746, ((V)(1D)));
}, 10, "", true);
FZ_727 = FnTup((V _arrowThis767, int _argc759, V u_765, V v_766, V _a763, V _a764, V[] _rest760) => {
return new Tup(Add(((V)(BX_694)), u_765), v_766, ((V)((BZ_695 + h_725))));
}, 2, "", true);
BK_728 = FnTup((V _arrowThis776, int _argc768, V u_774, V v_775, V _a772, V _a773, V[] _rest769) => {
return new Tup(((V)((BX_694 - ToNum(u_774)))), v_775, ((V)((BZ_695 - h_725))));
}, 2, "", true);
FX_729 = FnTup((V _arrowThis785, int _argc777, V u_783, V v_784, V _a781, V _a782, V[] _rest778) => {
return new Tup(((V)((BX_694 + h_725))), v_784, ((V)((BZ_695 - ToNum(u_783)))));
}, 2, "", true);
FXm_730 = FnTup((V _arrowThis794, int _argc786, V u_792, V v_793, V _a790, V _a791, V[] _rest787) => {
return new Tup(((V)((BX_694 - h_725))), v_793, Add(((V)(BZ_695)), u_792));
}, 2, "", true);
TPf_731 = FnTup((V _arrowThis803, int _argc795, V u_801, V v_802, V _a799, V _a800, V[] _rest796) => {
return new Tup(Add(((V)(BX_694)), u_801), ((V)(11D)), Add(((V)(BZ_695)), v_802));
}, 2, "", true);
Call(vn_726, V.Undef, V1_723, FZ_727, Z3_41, ((V)((-10.4))), ((V)(9.4)), ((V)(10.4)), ((V)(2D)), ((V)(0.42)), ((V)(0.8)), ((V)(1D)));
Call(vn_726, V.Undef, V2_724, FZ_727, Z3_41, ((V)((-3D))), ((V)(7D)), ((V)(6D)), ((V)(0.8)), ((V)(0.22)), ((V)(0.6)), ((V)(2D)));
Call(vn_726, V.Undef, V2_724, FZ_727, Z3_41, ((V)(2D)), ((V)(9.6)), ((V)(10.4)), ((V)(6D)), ((V)(0.18)), ((V)(0.5)), ((V)(3D)));
Call(vn_726, V.Undef, V1_723, FX_729, X3_39, ((V)((-10.4))), ((V)(2D)), ((V)(10.4)), ((V)(9.4)), ((V)(0.4)), ((V)(0.8)), ((V)(4D)));
Call(vn_726, V.Undef, V2_724, FX_729, X3_39, ((V)((-4D))), ((V)(3.5)), ((V)(4D)), ((V)(1D)), ((V)(0.2)), ((V)(0.5)), ((V)(5D)));
Call(vn_726, V.Undef, V1_723, FXm_730, Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)((-10.4))), ((V)(6D)), ((V)(10.4)), ((V)(3D)), ((V)(0.35)), ((V)(0.7)), ((V)(6D)));
Call(vn_726, V.Undef, V1_723, BK_728, Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)((-10.4))), ((V)(3D)), ((V)(10.4)), ((V)(9D)), ((V)(0.35)), ((V)(0.7)), ((V)(7D)));
Call(vn_726, V.Undef, V1_723, TPf_731, Y3_40, ((V)((-10.4))), ((V)(6D)), ((V)(10.4)), ((V)((-9D))), ((V)(0.3)), ((V)(0.8)), ((V)(8D)));
Call(vn_726, V.Undef, V2_724, TPf_731, Y3_40, ((V)((-8D))), ((V)((-10D))), ((V)(4D)), ((V)(10D)), ((V)(0.18)), ((V)(0.6)), ((V)(9D)));
Call(vn_726, V.Undef, V2_724, TPf_731, Y3_40, ((V)(3D)), ((V)(10D)), ((V)(10D)), ((V)((-2D))), ((V)(0.16)), ((V)(0.5)), ((V)(10D)));
SP_732 = Call(dec_44, V.Undef, ((V)("#b7afa2")), Lit(ref _sh[20], _ln[20], ((V)(0.5))));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis810, int _argc804, V _a806, V _a807, V _a808, V _a809, V[] _rest805) => {
return Call(spot_46, V.Undef, SP_732, Arr(((V)((BX_694 + ((ToNum(Call(R_691, V.Undef)) - 0.5) * 20D)))), ((V)(11D)), ((V)((BZ_695 + ((ToNum(Call(R_691, V.Undef)) - 0.5) * 20D))))), Y3_40, ((V)((0.3 + (ToNum(Call(R_691, V.Undef)) * 0.5)))), ((V)((0.2 + (ToNum(Call(R_691, V.Undef)) * 0.3)))), ((V)((ToNum(Call(R_691, V.Undef)) * 3D))), ((V)(6D)));
}, 0, "", true));
Call(on_690, V.Undef, BS_700, Arr(V2_724, V1_723, SP_732));
}
HB_701 = Call(at_49, V.Undef, o_689, Arr(((V)((BX_694 + 2.6))), ((V)(12.6)), ((V)(BZ_695))), CH_19);
if (Truthy(HB_701)) {
V KN_811 = default;
KN_811 = Call(dec_44, V.Undef, ((V)("#8e989f")), Lit(ref _sh[21], _ln[21], ((V)(0.65))));
Call(rep_28, V.Undef, ((V)(18D)), Fn((V _arrowThis819, int _argc812, V i_818, V _a815, V _a816, V _a817, V[] _rest813) => {
MC[] _mc821 = _mc;
double a_820 = 0;
a_820 = (((ToNum(i_818) / 18D) * 2D) * PI_17);
InvokeC(KN_811, "line", ref _mc821[33], Arr(Arr(((V)((BX_694 + (FdLibm.Cos(a_820) * 2.83)))), ((V)(11.5)), ((V)((BZ_695 + (FdLibm.Sin(a_820) * 2.83))))), Arr(((V)((BX_694 + (FdLibm.Cos(a_820) * 2.83)))), ((V)(14D)), ((V)((BZ_695 + (FdLibm.Sin(a_820) * 2.83)))))), Call(cN_42, V.Undef, ((V)(a_820))), ((V)(0.22)));
return default;
}, 1, "", true));
Call(on_690, V.Undef, HB_701, Arr(KN_811));
}
InvokeC(Arr(((V)(0.24)), ((V)(0.52)), ((V)(0.8))), "forEach", ref _mc833[34], Fn((V _arrowThis829, int _argc822, V t_828, V _a825, V _a826, V _a827, V[] _rest823) => {
V p_830 = default;
V d_831 = default;
V S_832 = default;
p_830 = Call(bez_699, V.Undef, t_828);
d_831 = Call(nz_38, V.Undef, Call(sub_35, V.Undef, Call(bez_699, V.Undef, Add(t_828, ((V)(0.01)))), p_830));
S_832 = Call(at_49, V.Undef, o_689, p_830, CH_19, ((V)(0.4)));
if (Truthy(S_832)) {
Call(on_690, V.Undef, S_832, Arr(Call(rod_22, V.Undef, Call(add_34, V.Undef, p_830, Call(mul_36, V.Undef, d_831, ((V)((-1.1))))), Call(add_34, V.Undef, p_830, Call(mul_36, V.Undef, d_831, ((V)(1.1)))), ((V)(1.75)), ((V)("#b4bec5")), Call(M__24, V.Undef, Lit(ref _sh[22], _ln[22], ((V)(10D))))), Call(rod_22, V.Undef, Call(add_34, V.Undef, p_830, Call(mul_36, V.Undef, d_831, ((V)((-1.5))))), Call(add_34, V.Undef, p_830, Call(mul_36, V.Undef, d_831, ((V)((-1.1))))), ((V)(1.5)), ((V)("#8e989f")), Call(M__24, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(10D)), ((V)(1D)))))));
}
return default;
}, 1, "", true));
DM_702 = Call(at_49, V.Undef, o_689, Arr(((V)((DX_696 + 11D))), ((V)((DY_698 + 2D))), ((V)(DZ_697))), CH_19);
if (Truthy(DM_702)) {
V pf_834 = default;
V rr_835 = default;
V sl_836 = default;
V pt_837 = default;
V nn_838 = default;
V H1_839 = default;
V S1_840 = default;
V RF_841 = default;
V RK_842 = default;
pf_834 = Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0.96))), Arr(((V)(8D)), ((V)(0.8))), Arr(((V)(11D)), ((V)(0.55))), Arr(((V)(13D)), ((V)(0.25))), Arr(((V)(14D)), ((V)(0.08))));
rr_835 = Fn((V _arrowThis850, int _argc843, V y_849, V _a846, V _a847, V _a848, V[] _rest844) => {
{
double i_851 = 0;
i_851 = 0D;
while (true) {
if (!((i_851 < 5D))) break;
if (Le(y_849, GetI(GetIdx(pf_834, (i_851 + 1D)), 0))) {
V y0_853 = default;
V a_854 = default;
V y1_855 = default;
V b_856 = default;
{ V _t857 = GetIdx(pf_834, i_851);
{ V _t858 = ListOf(_t857);
{ V _t859 = GetIdx(_t858, 0D);
y0_853 = _t859; }
{ V _t860 = GetIdx(_t858, 1D);
a_854 = _t860; }
} }
{ V _t861 = GetIdx(pf_834, (i_851 + 1D));
{ V _t862 = ListOf(_t861);
{ V _t863 = GetIdx(_t862, 0D);
y1_855 = _t863; }
{ V _t864 = GetIdx(_t862, 1D);
b_856 = _t864; }
} }
return ((V)((14D * ToNum(Add(a_854, ((V)((((ToNum(b_856) - ToNum(a_854)) * (ToNum(y_849) - ToNum(y0_853))) / (ToNum(y1_855) - ToNum(y0_853))))))))));
}
i_851++;
}
}
return ((V)(1D));
return default;
}, 1, "", true);
sl_836 = Fn((V _arrowThis872, int _argc865, V y_871, V _a868, V _a869, V _a870, V[] _rest866) => {
return ((V)(((ToNum(Call(rr_835, V.Undef, ((V)(Min(14D, ToNum(Add(y_871, ((V)(0.2))))))))) - ToNum(Call(rr_835, V.Undef, ((V)(Max(0D, (ToNum(y_871) - 0.2))))))) / 0.4)));
}, 1, "", true);
pt_837 = FnTup((V _arrowThis881, int _argc873, V a_879, V y_880, V _a877, V _a878, V[] _rest874) => {
return new Tup(((V)((DX_696 + ((FdLibm.Cos(ToNum(a_879)) * ToNum(Call(rr_835, V.Undef, y_880))) * 1.004)))), Add(((V)(DY_698)), y_880), ((V)((DZ_697 + ((FdLibm.Sin(ToNum(a_879)) * ToNum(Call(rr_835, V.Undef, y_880))) * 1.004)))));
}, 2, "", true);
nn_838 = FnTup((V _arrowThis890, int _argc882, V a_888, V y_889, V _a886, V _a887, V[] _rest883) => {
return CallT(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(ToNum(a_888)))), ((V)((-ToNum(Call(sl_836, V.Undef, y_889))))), ((V)(FdLibm.Sin(ToNum(a_888))))));
}, 2, "", true);
H1_839 = Call(dec_44, V.Undef, ((V)("#30353a")), Lit(ref _sh[24], _ln[24], ((V)(0.85))));
Call(rep_28, V.Undef, ((V)(18D)), Fn((V _arrowThis898, int _argc891, V i_897, V _a894, V _a895, V _a896, V[] _rest892) => {
MC[] _mc903 = _mc;
double a_899 = 0;
V n_900 = default;
V u_901 = default;
V v_902 = default;
a_899 = (((ToNum(i_897) / 18D) * 2D) * PI_17);
n_900 = Call(nn_838, V.Undef, ((V)(a_899)), ((V)(9.6)));
u_901 = Arr(((V)((-FdLibm.Sin(a_899)))), ((V)(0D)), ((V)(FdLibm.Cos(a_899))));
v_902 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, n_900, u_901));
InvokeC(H1_839, "poly", ref _mc903[35], Call(elP_45, V.Undef, Call(pt_837, V.Undef, ((V)(a_899)), ((V)(9.6))), u_901, v_902, ((V)(0.5)), ((V)(0.5)), ((V)(8D))), n_900);
return default;
}, 1, "", true));
S1_840 = Call(dec_44, V.Undef, ((V)("#7d878e")), Lit(ref _sh[25], _ln[25], ((V)(0.6))));
InvokeC(S1_840, "line", ref _mc833[36], Call(wv_43, V.Undef, ((V)(36D)), FnTup((V _arrowThis911, int _argc904, V t_910, V _a907, V _a908, V _a909, V[] _rest905) => {
return CallT(pt_837, V.Undef, ((V)(((ToNum(t_910) * 2D) * PI_17))), ((V)(3.2)));
}, 1, "", true)), Call(wv_43, V.Undef, ((V)(36D)), FnTup((V _arrowThis919, int _argc912, V t_918, V _a915, V _a916, V _a917, V[] _rest913) => {
return CallT(nn_838, V.Undef, ((V)(((ToNum(t_918) * 2D) * PI_17))), ((V)(3.2)));
}, 1, "", true)), ((V)(0.3)));
RF_841 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[26], _ln[26], ((V)(0.7))));
RK_842 = Call(dec_44, V.Undef, ((V)("#5d666d")), Lit(ref _sh[27], _ln[27], ((V)(0.32))));
InvokeC(Arr(Arr(((V)(2.5)), ((V)(1.6)), RF_841), Arr(((V)(1D)), ((V)(2.4)), RK_842)), "forEach", ref _mc833[40], Fn((V _arrowThis933, int _argc920, V _a922, V _a923, V _a924, V _a925, V[] _rest921) => {
MC[] _mc951 = _mc;
V Y_934 = default;
V a_928 = default;
V w_930 = default;
V D_932 = default;
{ V _t926 = ListOf(_a922);
{ V _t927 = GetIdx(_t926, 0D);
a_928 = _t927; }
{ V _t929 = GetIdx(_t926, 1D);
w_930 = _t929; }
{ V _t931 = GetIdx(_t926, 2D);
D_932 = _t931; }
}
Y_934 = Call(wv_43, V.Undef, ((V)(10D)), Fn((V _arrowThis942, int _argc935, V t_941, V _a938, V _a939, V _a940, V[] _rest936) => {
return ((V)((0.8 + (ToNum(t_941) * 10.6))));
}, 1, "", true));
InvokeC(D_932, "line", ref _mc951[39], InvokeC(Y_934, "map", ref _mc951[37], FnTup((V _arrowThis950, int _argc943, V y_949, V _a946, V _a947, V _a948, V[] _rest944) => {
return CallT(pt_837, V.Undef, a_928, y_949);
}, 1, "", true)), InvokeC(Y_934, "map", ref _mc951[38], FnTup((V _arrowThis959, int _argc952, V y_958, V _a955, V _a956, V _a957, V[] _rest953) => {
return CallT(nn_838, V.Undef, a_928, y_958);
}, 1, "", true)), w_930, ((V)(1D)));
return default;
}, 1, "", true));
Call(on_690, V.Undef, DM_702, Arr(S1_840, RK_842, RF_841, H1_839));
}
CD_703 = Call(at_49, V.Undef, o_689, Arr(((V)((BX_694 - 7D))), ((V)(0.6)), ((V)((BZ_695 - 21D)))), ((V)("#3a3b40")));
if (Truthy(CD_703)) {
V LD_960 = default;
V RG2_961 = default;
LD_960 = Call(dec_44, V.Undef, ((V)("#ff6a4a")), Lit(ref _sh[28], _ln[28], ((V)(1D))));
InvokeC(LD_960, "poly", ref _mc833[41], Call(elP_45, V.Undef, Arr(((V)((BX_694 - 8.4))), ((V)(1.62)), ((V)((BZ_695 - 25.6)))), X3_39, Z3_41, ((V)(0.5)), ((V)(0.5)), ((V)(8D))), Y3_40);
RG2_961 = Call(dec_44, V.Undef, ((V)("#5a5c62")), Lit(ref _sh[29], _ln[29], ((V)(0.8))));
Call(ringY_51, V.Undef, RG2_961, ((V)((BX_694 - 8.4))), ((V)((BZ_695 - 25.6))), ((V)(1.8)), ((V)(1.62)), ((V)(0.25)), ((V)(20D)));
Call(on_690, V.Undef, CD_703, Arr(Call(cyl_12, V.Undef, ((V)((BX_694 - 8.4))), ((V)(0D)), ((V)((BZ_695 - 25.6))), ((V)(2.6)), ((V)(1.6)), ((V)("#2a2b30")), Call(PL_27, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(16D))))), RG2_961, LD_960));
}
return default;
}, 3, "", true)), ref _ic58[27]);
ST62_53 = Arr(Arr(((V)(11D)), ((V)(15D)), ((V)(0.6))), Arr(((V)(13.5)), ((V)(19D)), ((V)((-1D)))), Arr(((V)(9D)), ((V)(13D)), ((V)(1.2))), Arr(((V)(12D)), ((V)(21D)), ((V)(0D))), Arr(((V)(8D)), ((V)(12D)), ((V)((-0.6)))), Arr(((V)(10.5)), ((V)(17D)), ((V)(0.5))));
SetC(N_16, "alab24", Call(ext_50, V.Undef, ((V)("alab22")), Fn((V _arrowThis971, int _argc962, V o_968, V on_969, V R_970, V _a967, V[] _rest963) => {
MC[] _mc993 = _mc;
V BRZ_972 = default;
V AL_973 = default;
V y_974 = default;
V L_975 = default;
V pf_976 = default;
V BS_977 = default;
BRZ_972 = ((V)("#7a5534"));
AL_973 = Arr(((V)("#fbe8c8")), ((V)("#f7dcb6")), ((V)("#fdeed6")));
y_974 = ((V)(4.6));
L_975 = InvokeC(ST62_53, "map", ref _mc993[42], Fn((V _arrowThis991, int _argc978, V _a980, V _a981, V _a982, V _a983, V[] _rest979) => {
V s_992 = default;
V r_986 = default;
V h_988 = default;
V dx_990 = default;
{ V _t984 = ListOf(_a980);
{ V _t985 = GetIdx(_t984, 0D);
r_986 = _t985; }
{ V _t987 = GetIdx(_t984, 1D);
h_988 = _t987; }
{ V _t989 = GetIdx(_t984, 2D);
dx_990 = _t989; }
}
s_992 = Lit(ref _sh[31], _ln[31], r_986, h_988, dx_990, y_974);
y_974 = Add(y_974, Add(h_988, ((V)(2.4))));
return s_992;
return default;
}, 1, "", true));
pf_976 = Fn((V _arrowThis1001, int _argc994, V t_1000, V _a997, V _a998, V _a999, V[] _rest995) => {
V Kk_1002 = default;
Kk_1002 = Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(0.18)), ((V)(0.9))), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)(0.82)), ((V)(0.9))), Arr(((V)(1D)), ((V)(0.5))));
{
double i_1003 = 0;
i_1003 = 0D;
while (true) {
if (!((i_1003 < 4D))) break;
if (Le(t_1000, GetI(GetIdx(Kk_1002, (i_1003 + 1D)), 0))) {
return Add(GetI(GetIdx(Kk_1002, i_1003), 1), ((V)((((ToNum(GetI(GetIdx(Kk_1002, (i_1003 + 1D)), 1)) - ToNum(GetI(GetIdx(Kk_1002, i_1003), 1))) * (ToNum(t_1000) - ToNum(GetI(GetIdx(Kk_1002, i_1003), 0)))) / (ToNum(GetI(GetIdx(Kk_1002, (i_1003 + 1D)), 0)) - ToNum(GetI(GetIdx(Kk_1002, i_1003), 0)))))));
}
i_1003++;
}
}
return ((V)(0.5));
return default;
}, 1, "", true);
InvokeC(L_975, "forEach", ref _mc993[46], Fn((V _arrowThis1013, int _argc1005, V s_1011, V i_1012, V _a1009, V _a1010, V[] _rest1006) => {
IC[] _ic1021 = _ic;
V S_1014 = default;
V pt_1015 = default;
V nn_1016 = default;
V V1_1017 = default;
V V2_1018 = default;
V V3_1019 = default;
V SP_1020 = default;
S_1014 = Call(at_49, V.Undef, o_968, Arr(Add(GetC(s_1011, "dx", ref _ic1021[28]), ((V)((ToNum(GetC(s_1011, "r", ref _ic1021[29])) * 0.6)))), Add(GetC(s_1011, "y", ref _ic1021[30]), ((V)((ToNum(GetC(s_1011, "h", ref _ic1021[31])) / 2D)))), ((V)(0D))), GetIdx(AL_973, (ToNum(i_1012) % 3D)));
if (!(Truthy(S_1014))) {
return default;
}
pt_1015 = FnTup((V _arrowThis1030, int _argc1022, V a_1028, V t_1029, V _a1026, V _a1027, V[] _rest1023) => {
IC[] _ic1032 = _ic;
double f_1031 = 0;
f_1031 = (ToNum(Call(pf_976, V.Undef, t_1029)) * 1.01);
return new Tup(Add(GetC(s_1011, "dx", ref _ic1032[32]), ((V)(((FdLibm.Cos(ToNum(a_1028)) * ToNum(GetC(s_1011, "r", ref _ic1032[33]))) * f_1031)))), Add(GetC(s_1011, "y", ref _ic1032[34]), ((V)((ToNum(GetC(s_1011, "h", ref _ic1032[35])) * ToNum(t_1029))))), ((V)((((FdLibm.Sin(ToNum(a_1028)) * ToNum(GetC(s_1011, "r", ref _ic1032[36]))) * 0.86) * f_1031))));
return default;
}, 2, "", true);
nn_1016 = FnTup((V _arrowThis1040, int _argc1033, V a_1039, V _a1036, V _a1037, V _a1038, V[] _rest1034) => {
IC[] _ic1041 = _ic;
return CallT(nz_38, V.Undef, Arr(((V)((FdLibm.Cos(ToNum(a_1039)) / ToNum(GetC(s_1011, "r", ref _ic1041[37]))))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(a_1039)) / (ToNum(GetC(s_1011, "r", ref _ic1041[38])) * 0.86))))));
}, 1, "", true);
V1_1017 = Call(dec_44, V.Undef, ((V)("#d79a66")), Lit(ref _sh[32], _ln[32], ((V)(0.5)), ((V)(1D))));
V2_1018 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[33], _ln[33], ((V)(0.75)), ((V)(1D))));
V3_1019 = Call(dec_44, V.Undef, ((V)("#e9c89c")), Lit(ref _sh[34], _ln[34], ((V)(0.4)), ((V)(1D))));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis1048, int _argc1042, V _a1044, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
double a_1049 = 0;
double t_1050 = 0;
a_1049 = ((ToNum(Call(R_970, V.Undef)) * 2D) * PI_17);
t_1050 = (0.18 + (ToNum(Call(R_970, V.Undef)) * 0.64));
Call(spot_46, V.Undef, V3_1019, Call(pt_1015, V.Undef, ((V)(a_1049)), ((V)(t_1050))), Call(nn_1016, V.Undef, ((V)(a_1049))), ((V)((0.8 + (ToNum(Call(R_970, V.Undef)) * 1.6)))), ((V)((0.4 + (ToNum(Call(R_970, V.Undef)) * 0.8)))), ((V)(((ToNum(Call(R_970, V.Undef)) - 0.5) * 0.8))));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis1058, int _argc1051, V k_1057, V _a1054, V _a1055, V _a1056, V[] _rest1052) => {
MC[] _mc1086 = _mc;
double a0_1059 = 0;
double da_1060 = 0;
double t0_1061 = 0;
double amp_1062 = 0;
double ph_1063 = 0;
V D_1064 = default;
V T_1065 = default;
a0_1059 = ((ToNum(Call(R_970, V.Undef)) * 2D) * PI_17);
da_1060 = (1.2 + (ToNum(Call(R_970, V.Undef)) * 1.8));
t0_1061 = (0.22 + (ToNum(Call(R_970, V.Undef)) * 0.56));
amp_1062 = (0.06 + (ToNum(Call(R_970, V.Undef)) * 0.12));
ph_1063 = (ToNum(Call(R_970, V.Undef)) * 6D);
D_1064 = (NumTruthy((ToNum(k_1057) % 2D)) ? V2_1018 : V1_1017);
T_1065 = Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis1073, int _argc1066, V u_1072, V _a1069, V _a1070, V _a1071, V[] _rest1067) => {
return new Tup(((V)((a0_1059 + (da_1060 * ToNum(u_1072))))), ((V)(Min(0.88, Max(0.12, ((t0_1061 + (amp_1062 * FdLibm.Sin(((ToNum(u_1072) * 7D) + ph_1063)))) + (0.05 * FdLibm.Sin(((ToNum(u_1072) * 19D) + ph_1063)))))))));
}, 1, "", true));
InvokeC(D_1064, "line", ref _mc1086[45], InvokeC(T_1065, "map", ref _mc1086[43], FnTup((V _arrowThis1085, int _argc1074, V _a1076, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
V a_1082 = default;
V t_1084 = default;
{ V _t1080 = ListOf(_a1076);
{ V _t1081 = GetIdx(_t1080, 0D);
a_1082 = _t1081; }
{ V _t1083 = GetIdx(_t1080, 1D);
t_1084 = _t1083; }
}
return CallT(pt_1015, V.Undef, a_1082, t_1084);
}, 1, "", true)), InvokeC(T_1065, "map", ref _mc1086[44], FnTup((V _arrowThis1096, int _argc1087, V _a1089, V _a1090, V _a1091, V _a1092, V[] _rest1088) => {
V a_1095 = default;
{ V _t1093 = ListOf(_a1089);
{ V _t1094 = GetIdx(_t1093, 0D);
a_1095 = _t1094; }
}
return CallT(nn_1016, V.Undef, a_1095);
}, 1, "", true)), ((V)((NumTruthy((ToNum(k_1057) % 2D)) ? 0.22 : 0.42))), ((V)(1D)));
return default;
}, 1, "", true));
Call(on_969, V.Undef, S_1014, Arr(V3_1019, V1_1017, V2_1018));
SP_1020 = Call(at_49, V.Undef, o_968, Arr(((V)(((ToNum(GetC(s_1011, "dx", ref _ic1021[39])) * 0.5) + 3.1))), Add(Add(GetC(s_1011, "y", ref _ic1021[40]), GetC(s_1011, "h", ref _ic1021[41])), ((V)(1.2))), ((V)(0D))), BRZ_972);
if (Truthy(SP_1020)) {
V G_1097 = default;
V HL_1098 = default;
G_1097 = Call(dec_44, V.Undef, ((V)("#3e2a1a")), Lit(ref _sh[35], _ln[35], ((V)(0.75))));
HL_1098 = Call(dec_44, V.Undef, ((V)("#c9925a")), Lit(ref _sh[36], _ln[36], ((V)(0.6))));
Call(ringC_52, V.Undef, G_1097, ((V)((ToNum(GetC(s_1011, "dx", ref _ic1021[42])) * 0.5))), ((V)(0D)), ((V)(3.43)), Add(Add(GetC(s_1011, "y", ref _ic1021[43]), GetC(s_1011, "h", ref _ic1021[44])), ((V)(1.2))), ((V)(0.32)), ((V)(24D)));
Call(ringC_52, V.Undef, HL_1098, ((V)((ToNum(GetC(s_1011, "dx", ref _ic1021[45])) * 0.5))), ((V)(0D)), ((V)(3.43)), Add(Add(GetC(s_1011, "y", ref _ic1021[46]), GetC(s_1011, "h", ref _ic1021[47])), ((V)(0.5))), ((V)(0.2)), ((V)(24D)));
Call(on_969, V.Undef, SP_1020, Arr(G_1097, HL_1098));
}
return default;
}, 2, "", true));
BS_977 = Call(at_49, V.Undef, o_968, Arr(((V)(11D)), ((V)(2D)), ((V)(0D))), BRZ_972);
if (Truthy(BS_977)) {
V PA_1099 = default;
V EN_1100 = default;
V HL_1101 = default;
PA_1099 = Call(dec_44, V.Undef, ((V)("#6f9a80")), Lit(ref _sh[37], _ln[37], ((V)(0.5))));
EN_1100 = Call(dec_44, V.Undef, ((V)("#3e2a1a")), Lit(ref _sh[38], _ln[38], ((V)(0.7))));
HL_1101 = Call(dec_44, V.Undef, ((V)("#c9925a")), Lit(ref _sh[39], _ln[39], ((V)(0.55))));
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis1108, int _argc1102, V _a1104, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
double a_1109 = 0;
double r_1110 = 0;
a_1109 = ((ToNum(Call(R_970, V.Undef)) * 2D) * PI_17);
r_1110 = (4D + (ToNum(Call(R_970, V.Undef)) * 7.6));
Call(spot_46, V.Undef, PA_1099, Arr(((V)((FdLibm.Cos(a_1109) * r_1110))), ((V)(4.6)), ((V)((FdLibm.Sin(a_1109) * r_1110)))), Y3_40, ((V)((0.4 + (ToNum(Call(R_970, V.Undef)) * 0.9)))), ((V)((0.3 + (ToNum(Call(R_970, V.Undef)) * 0.5)))), ((V)((ToNum(Call(R_970, V.Undef)) * 3D))));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(10D)), Fn((V _arrowThis1117, int _argc1111, V _a1113, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
double a_1118 = 0;
a_1118 = ((ToNum(Call(R_970, V.Undef)) * 2D) * PI_17);
Call(spot_46, V.Undef, PA_1099, Arr(((V)((FdLibm.Cos(a_1118) * 13.4))), ((V)((0.8 + (ToNum(Call(R_970, V.Undef)) * 3D)))), ((V)((FdLibm.Sin(a_1118) * 13.4)))), Call(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(a_1118))), ((V)(0.3)), ((V)(FdLibm.Sin(a_1118))))), ((V)((0.5 + (ToNum(Call(R_970, V.Undef)) * 0.8)))), ((V)((0.3 + (ToNum(Call(R_970, V.Undef)) * 0.4)))), ((V)(0D)));
return default;
}, 0, "", true));
Call(ringY_51, V.Undef, EN_1100, ((V)(0D)), ((V)(0D)), ((V)(11.6)), ((V)(4.6)), ((V)(0.3)), ((V)(48D)));
Call(ringY_51, V.Undef, EN_1100, ((V)(0D)), ((V)(0D)), ((V)(10.4)), ((V)(4.6)), ((V)(0.2)), ((V)(48D)));
Call(ringY_51, V.Undef, HL_1101, ((V)(0D)), ((V)(0D)), ((V)(12.2)), ((V)(4.6)), ((V)(0.22)), ((V)(48D)));
Call(on_969, V.Undef, BS_977, Arr(PA_1099, EN_1100, HL_1101));
}
return default;
}, 3, "", true)), ref _ic58[48]);
SetC(N_16, "bio24", Call(ext_50, V.Undef, ((V)("bio22")), Fn((V _arrowThis1128, int _argc1119, V o_1125, V on_1126, V R_1127, V _a1124, V[] _rest1120) => {
MC[] _mc1181 = _mc;
V POT_1129 = default;
V PT_1130 = default;
V RB_1131 = default;
V RS_1132 = default;
V GL_1133 = default;
V PO_1134 = default;
V RIB_1135 = default;
V DR_1136 = default;
V DH_1137 = default;
V CP_1138 = default;
POT_1129 = ((V)("#2b3436"));
PT_1130 = Call(at_49, V.Undef, o_1125, Arr(((V)(14D)), ((V)(8D)), ((V)(0D))), POT_1129);
if (!(Truthy(PT_1130))) {
return default;
}
RB_1131 = Call(dec_44, V.Undef, ((V)("#4a5a5f")), Lit(ref _sh[40], _ln[40], ((V)(0.9))));
RS_1132 = Call(dec_44, V.Undef, ((V)("#161c1e")), Lit(ref _sh[41], _ln[41], ((V)(0.8))));
GL_1133 = Call(dec_44, V.Undef, ((V)("#5cf2b0")), Lit(ref _sh[42], _ln[42], ((V)(1D)), ((V)(0.9))));
PO_1134 = Call(dec_44, V.Undef, ((V)("#1a2022")), Lit(ref _sh[43], _ln[43], ((V)(0.6))));
Call(ringC_52, V.Undef, RB_1131, ((V)(0D)), ((V)(0D)), ((V)(15.03)), ((V)(3D)), ((V)(0.6)), ((V)(40D)));
Call(ringC_52, V.Undef, RS_1132, ((V)(0D)), ((V)(0D)), ((V)(15.03)), ((V)(3.7)), ((V)(0.28)), ((V)(40D)));
Call(ringC_52, V.Undef, RB_1131, ((V)(0D)), ((V)(0D)), ((V)(15.03)), ((V)(13.2)), ((V)(0.6)), ((V)(40D)));
Call(ringC_52, V.Undef, RS_1132, ((V)(0D)), ((V)(0D)), ((V)(15.03)), ((V)(12.5)), ((V)(0.28)), ((V)(40D)));
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis1146, int _argc1139, V i_1145, V _a1142, V _a1143, V _a1144, V[] _rest1140) => {
MC[] _mc1150 = _mc;
double a_1147 = 0;
V c_1148 = default;
V u_1149 = default;
a_1147 = ((((ToNum(i_1145) / 12D) * 2D) * PI_17) + 0.13);
c_1148 = Arr(((V)((FdLibm.Cos(a_1147) * 15.03))), ((V)(8D)), ((V)((FdLibm.Sin(a_1147) * 15.03))));
u_1149 = Arr(((V)((-FdLibm.Sin(a_1147)))), ((V)(0D)), ((V)(FdLibm.Cos(a_1147))));
InvokeC(GL_1133, "line", ref _mc1150[47], (NumTruthy((ToNum(i_1145) % 2D)) ? Arr(Call(add_34, V.Undef, c_1148, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_1149, ((V)((-1D)))), Arr(((V)(0D)), ((V)((-1.8))), ((V)(0D))))), Call(add_34, V.Undef, c_1148, Arr(((V)(0D)), ((V)(1.8)), ((V)(0D)))), Call(add_34, V.Undef, c_1148, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_1149, ((V)(1D))), Arr(((V)(0D)), ((V)((-1.8))), ((V)(0D)))))) : Arr(Call(add_34, V.Undef, c_1148, Arr(((V)(0D)), ((V)((-1.8))), ((V)(0D)))), Call(add_34, V.Undef, c_1148, Arr(((V)(0D)), ((V)(1.8)), ((V)(0D)))))), Call(cN_42, V.Undef, ((V)(a_1147))), ((V)(0.34)));
if (!(NumTruthy((ToNum(i_1145) % 2D)))) {
InvokeC(GL_1133, "line", ref _mc1150[48], Arr(Call(add_34, V.Undef, c_1148, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_1149, ((V)((-0.9)))), Arr(((V)(0D)), ((V)(0.3)), ((V)(0D))))), Call(add_34, V.Undef, c_1148, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_1149, ((V)(0.9))), Arr(((V)(0D)), ((V)(0.3)), ((V)(0D)))))), Call(cN_42, V.Undef, ((V)(a_1147))), ((V)(0.3)));
}
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(40D)), Fn((V _arrowThis1157, int _argc1151, V _a1153, V _a1154, V _a1155, V _a1156, V[] _rest1152) => {
double a_1158 = 0;
double y_1159 = 0;
a_1158 = ((ToNum(Call(R_1127, V.Undef)) * 2D) * PI_17);
y_1159 = (1D + (ToNum(Call(R_1127, V.Undef)) * 14D));
Call(spot_46, V.Undef, PO_1134, Arr(((V)((FdLibm.Cos(a_1158) * 15.03))), ((V)(y_1159)), ((V)((FdLibm.Sin(a_1158) * 15.03)))), Call(cN_42, V.Undef, ((V)(a_1158))), ((V)((0.2 + (ToNum(Call(R_1127, V.Undef)) * 0.35)))), ((V)((0.15 + (ToNum(Call(R_1127, V.Undef)) * 0.2)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
Call(on_1126, V.Undef, PT_1130, Arr(RB_1131, RS_1132, GL_1133, PO_1134));
Call(rep_28, V.Undef, ((V)(16D)), Fn((V _arrowThis1167, int _argc1160, V i_1166, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
double a_1168 = 0;
double r_1169 = 0;
a_1168 = ((((ToNum(i_1166) / 16D) * 2D) * PI_17) + (ToNum(Call(R_1127, V.Undef)) * 0.2));
r_1169 = (12.4 + (ToNum(Call(R_1127, V.Undef)) * 0.8));
Call(on_1126, V.Undef, PT_1130, Arr(Call(ball_13, V.Undef, ((V)((FdLibm.Cos(a_1168) * r_1169))), ((V)(17.2)), ((V)((FdLibm.Sin(a_1168) * r_1169))), ((V)((1.4 + (ToNum(Call(R_1127, V.Undef)) * 0.7)))), GetIdx(Arr(((V)("#4f8a3e")), ((V)("#6fae5a")), ((V)("#3e7a3a"))), (ToNum(i_1166) % 3D)), Lit(ref _sh[44], _ln[44], ((V)(0.6)), ((V)(3D)), ((V)(8D)), ((V)(0D)), ((V)("fab"))))), Call(cN_42, V.Undef, ((V)(a_1168))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(0.6)), ((V)(2.3)), ((V)(4.4))), "forEach", ref _mc1181[49], Fn((V _arrowThis1178, int _argc1170, V a_1176, V i_1177, V _a1174, V _a1175, V[] _rest1171) => {
double x_1179 = 0;
double z_1180 = 0;
x_1179 = (FdLibm.Cos(ToNum(a_1176)) * 12.6);
z_1180 = (FdLibm.Sin(ToNum(a_1176)) * 12.6);
Call(on_1126, V.Undef, PT_1130, Arr(Call(cyl_12, V.Undef, ((V)(x_1179)), ((V)(17.8)), ((V)(z_1180)), ((V)(0.35)), ((V)((2.4 + (ToNum(i_1177) * 0.4)))), ((V)("#e8fff2")), Lit(ref _sh[45], _ln[45], ((V)(6D)), ((V)(1D)))), Call(ball_13, V.Undef, ((V)(x_1179)), ((V)((19.9 + (ToNum(i_1177) * 0.4)))), ((V)(z_1180)), ((V)((1D + (ToNum(i_1177) * 0.15)))), GetK(Arr(((V)("#7fd8ff")), ((V)("#b48cff")), ((V)("#9affdc"))), i_1177), Lit(ref _sh[46], _ln[46], ((V)(0.55)), ((V)(3D)), ((V)(8D)), ((V)(1D)), ((V)(1D))))), Call(cN_42, V.Undef, a_1176));
return default;
}, 2, "", true));
RIB_1135 = Call(dec_44, V.Undef, BR_18, Lit(ref _sh[47], _ln[47], ((V)(0.9))));
DR_1136 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[48], _ln[48], ((V)(0.55))));
DH_1137 = Call(dec_44, V.Undef, ((V)("#9fe8ff")), Lit(ref _sh[49], _ln[49], ((V)(0.35))));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis1189, int _argc1182, V i_1188, V _a1185, V _a1186, V _a1187, V[] _rest1183) => {
MC[] _mc1191 = _mc;
double a_1190 = 0;
a_1190 = ((PI_17 / 4D) + ((ToNum(i_1188) * PI_17) / 2D));
InvokeC(RIB_1135, "line", ref _mc1191[50], Arr(Arr(((V)((FdLibm.Cos(a_1190) * 10.75))), ((V)(17.4)), ((V)((FdLibm.Sin(a_1190) * 10.75)))), Arr(((V)((FdLibm.Cos(a_1190) * 10.75))), ((V)(113D)), ((V)((FdLibm.Sin(a_1190) * 10.75))))), Call(cN_42, V.Undef, ((V)(a_1190))), ((V)(0.8)));
return default;
}, 1, "", true));
Call(ringC_52, V.Undef, RIB_1135, ((V)(0D)), ((V)(0D)), ((V)(10.75)), ((V)(65D)), ((V)(0.9)), ((V)(40D)));
Call(ringC_52, V.Undef, RIB_1135, ((V)(0D)), ((V)(0D)), ((V)(10.75)), ((V)(18D)), ((V)(0.9)), ((V)(40D)));
Call(rep_28, V.Undef, ((V)(36D)), Fn((V _arrowThis1198, int _argc1192, V _a1194, V _a1195, V _a1196, V _a1197, V[] _rest1193) => {
double a_1199 = 0;
double y_1200 = 0;
a_1199 = ((ToNum(Call(R_1127, V.Undef)) * 2D) * PI_17);
y_1200 = (22D + (ToNum(Call(R_1127, V.Undef)) * 88D));
Call(spot_46, V.Undef, DR_1136, Arr(((V)((FdLibm.Cos(a_1199) * 10.66))), ((V)(y_1200)), ((V)((FdLibm.Sin(a_1199) * 10.66)))), Call(cN_42, V.Undef, ((V)(a_1199))), ((V)((0.18 + (ToNum(Call(R_1127, V.Undef)) * 0.25)))), ((V)((0.25 + (ToNum(Call(R_1127, V.Undef)) * 0.35)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis1208, int _argc1201, V i_1207, V _a1204, V _a1205, V _a1206, V[] _rest1202) => {
MC[] _mc1210 = _mc;
double a_1209 = 0;
a_1209 = (2.2 + (ToNum(i_1207) * 0.12));
InvokeC(DH_1137, "line", ref _mc1210[51], Arr(Arr(((V)((FdLibm.Cos(a_1209) * 10.66))), ((V)(24D)), ((V)((FdLibm.Sin(a_1209) * 10.66)))), Arr(((V)((FdLibm.Cos(a_1209) * 10.66))), ((V)(106D)), ((V)((FdLibm.Sin(a_1209) * 10.66))))), Call(cN_42, V.Undef, ((V)(a_1209))), ((V)((SEqN(i_1207, 1D) ? 1.4 : 0.4))));
return default;
}, 1, "", true));
Call(on_1126, V.Undef, PT_1130, Arr(DH_1137, RIB_1135, DR_1136));
CP_1138 = Call(at_49, V.Undef, o_1125, Arr(((V)(11.3)), ((V)(114.6)), ((V)(0D))), BR_18, ((V)(0.6)), ((V)(1D)));
if (Truthy(CP_1138)) {
V VT_1211 = default;
VT_1211 = Call(dec_44, V.Undef, ((V)("#3a2a14")), Lit(ref _sh[50], _ln[50], ((V)(0.8))));
Call(rep_28, V.Undef, ((V)(24D)), Fn((V _arrowThis1219, int _argc1212, V i_1218, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
MC[] _mc1221 = _mc;
double a_1220 = 0;
a_1220 = (((ToNum(i_1218) / 24D) * 2D) * PI_17);
InvokeC(VT_1211, "line", ref _mc1221[52], Arr(Arr(((V)((FdLibm.Cos(a_1220) * 11.63))), ((V)(113.9)), ((V)((FdLibm.Sin(a_1220) * 11.63)))), Arr(((V)((FdLibm.Cos(a_1220) * 11.63))), ((V)(115.6)), ((V)((FdLibm.Sin(a_1220) * 11.63))))), Call(cN_42, V.Undef, ((V)(a_1220))), ((V)(0.4)));
return default;
}, 1, "", true));
Call(on_1126, V.Undef, CP_1138, Arr(VT_1211));
}
return default;
}, 3, "", true)), ref _ic58[49]);
SetC(N_16, "iron24", Call(ext_50, V.Undef, ((V)("iron22")), Fn((V _arrowThis1231, int _argc1222, V o_1228, V on_1229, V R_1230, V _a1227, V[] _rest1223) => {
MC[] _mc1302 = _mc;
V IR_1232 = default;
V GL_1233 = default;
double W_1234 = 0;
double Dp_1235 = 0;
double H_1236 = 0;
V edge_1237 = default;
V streak_1238 = default;
V TP_1239 = default;
V SH_1240 = default;
V BK_1241 = default;
V TR_1242 = default;
V FR_1243 = default;
V PH_1244 = default;
V PG_1245 = default;
V PF_1246 = default;
V MT_1247 = default;
IR_1232 = ((V)("#25262a"));
GL_1233 = ((V)("#cfe6ee"));
W_1234 = 118D;
Dp_1235 = 28D;
H_1236 = 56D;
edge_1237 = Fn((V _arrowThis1258, int _argc1248, V y0_1254, V h_1255, V w2_1256, V d2_1257, V[] _rest1249) => {
MC[] _mc1260 = _mc;
V E_1259 = default;
E_1259 = Call(dec_44, V.Undef, ((V)("#78c4a8")), Lit(ref _sh[51], _ln[51], ((V)(0.85))));
InvokeC(InvokeC(InvokeC(InvokeC(E_1259, "poly", ref _mc1260[53], Arr(Arr(((V)((-ToNum(w2_1256)))), y0_1254, d2_1257), Arr(w2_1256, y0_1254, d2_1257), Arr(w2_1256, Add(y0_1254, h_1255), d2_1257), Arr(((V)((-ToNum(w2_1256)))), Add(y0_1254, h_1255), d2_1257)), Z3_41), "poly", ref _mc1260[54], Arr(Arr(w2_1256, y0_1254, ((V)((-ToNum(d2_1257))))), Arr(((V)((-ToNum(w2_1256)))), y0_1254, ((V)((-ToNum(d2_1257))))), Arr(((V)((-ToNum(w2_1256)))), Add(y0_1254, h_1255), ((V)((-ToNum(d2_1257))))), Arr(w2_1256, Add(y0_1254, h_1255), ((V)((-ToNum(d2_1257)))))), Call(mul_36, V.Undef, Z3_41, ((V)((-1D))))), "poly", ref _mc1260[55], Arr(Arr(w2_1256, y0_1254, d2_1257), Arr(w2_1256, y0_1254, ((V)((-ToNum(d2_1257))))), Arr(w2_1256, Add(y0_1254, h_1255), ((V)((-ToNum(d2_1257))))), Arr(w2_1256, Add(y0_1254, h_1255), d2_1257)), X3_39), "poly", ref _mc1260[56], Arr(Arr(((V)((-ToNum(w2_1256)))), y0_1254, ((V)((-ToNum(d2_1257))))), Arr(((V)((-ToNum(w2_1256)))), y0_1254, d2_1257), Arr(((V)((-ToNum(w2_1256)))), Add(y0_1254, h_1255), d2_1257), Arr(((V)((-ToNum(w2_1256)))), Add(y0_1254, h_1255), ((V)((-ToNum(d2_1257)))))), Call(mul_36, V.Undef, X3_39, ((V)((-1D)))));
return E_1259;
return default;
}, 4, "", true);
streak_1238 = Fn((V _arrowThis1269, int _argc1261, V y_1267, V d2_1268, V _a1265, V _a1266, V[] _rest1262) => {
MC[] _mc1284 = _mc;
V E_1270 = default;
E_1270 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[52], _ln[52], ((V)(0.5))));
InvokeC(Arr(Arr(((V)((-40D))), ((V)(8D))), Arr(((V)((-24D))), ((V)(3D))), Arr(((V)(26D)), ((V)(6D)))), "forEach", ref _mc1284[58], Fn((V _arrowThis1282, int _argc1271, V _a1273, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
MC[] _mc1283 = _mc;
V x_1279 = default;
V wd_1281 = default;
{ V _t1277 = ListOf(_a1273);
{ V _t1278 = GetIdx(_t1277, 0D);
x_1279 = _t1278; }
{ V _t1280 = GetIdx(_t1277, 1D);
wd_1281 = _t1280; }
}
return InvokeC(E_1270, "poly", ref _mc1283[57], Arr(Arr(x_1279, y_1267, d2_1268), Arr(Add(x_1279, wd_1281), y_1267, d2_1268), Arr(((V)((ToNum(Add(x_1279, wd_1281)) - 12D))), y_1267, ((V)((-ToNum(d2_1268))))), Arr(((V)((ToNum(x_1279) - 12D))), y_1267, ((V)((-ToNum(d2_1268)))))), Y3_40);
}, 1, "", true));
return E_1270;
return default;
}, 2, "", true);
TP_1239 = Call(at_49, V.Undef, o_1228, Arr(((V)(0D)), ((V)((H_1236 + 0.6))), ((V)(0D))), GL_1233);
SH_1240 = Call(at_49, V.Undef, o_1228, Arr(((V)(0D)), ((V)(13.2)), ((V)(0D))), GL_1233);
if (Truthy(TP_1239)) {
Call(on_1229, V.Undef, TP_1239, Arr(Call(edge_1237, V.Undef, ((V)((H_1236 + 0.15))), ((V)(0.9)), ((V)(((W_1234 / 2D) + 1D))), ((V)(((Dp_1235 / 2D) + 1D)))), Call(streak_1238, V.Undef, ((V)((H_1236 + 1.2))), ((V)(((Dp_1235 / 2D) - 0.5))))));
}
if (Truthy(SH_1240)) {
Call(on_1229, V.Undef, SH_1240, Arr(Call(edge_1237, V.Undef, ((V)(12.85)), ((V)(0.7)), ((V)(((W_1234 / 2D) - 2D))), ((V)(((Dp_1235 / 2D) - 2D)))), Call(streak_1238, V.Undef, ((V)(13.7)), ((V)(((Dp_1235 / 2D) - 3D))))));
}
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1302[61], Fn((V _arrowThis1296, int _argc1285, V _a1287, V _a1288, V _a1289, V _a1290, V[] _rest1286) => {
MC[] _mc1301 = _mc;
double x_1297 = 0;
double z_1298 = 0;
V L_1299 = default;
V HL_1300 = default;
V sx_1293 = default;
V sz_1295 = default;
{ V _t1291 = ListOf(_a1287);
{ V _t1292 = GetIdx(_t1291, 0D);
sx_1293 = _t1292; }
{ V _t1294 = GetIdx(_t1291, 1D);
sz_1295 = _t1294; }
}
x_1297 = (ToNum(sx_1293) * ((W_1234 / 2D) - 1D));
z_1298 = (ToNum(sz_1295) * ((Dp_1235 / 2D) - 1D));
L_1299 = Call(at_49, V.Undef, o_1228, Arr(((V)(x_1297)), ((V)(30D)), ((V)(z_1298))), IR_1232);
if (!(Truthy(L_1299))) {
return default;
}
HL_1300 = Call(dec_44, V.Undef, ((V)("#6a6d74")), Lit(ref _sh[53], _ln[53], ((V)(0.8))));
InvokeC(InvokeC(HL_1300, "line", ref _mc1301[59], Arr(Arr(((V)((x_1297 - 0.45))), ((V)(1.4)), ((V)((z_1298 + 0.9)))), Arr(((V)((x_1297 - 0.45))), ((V)((H_1236 - 2.2))), ((V)((z_1298 + 0.9))))), Z3_41, ((V)(0.25))), "line", ref _mc1301[60], Arr(Arr(((V)((x_1297 + 0.9))), ((V)(1.4)), ((V)((z_1298 - 0.45)))), Arr(((V)((x_1297 + 0.9))), ((V)((H_1236 - 2.2))), ((V)((z_1298 - 0.45))))), X3_39, ((V)(0.2)));
Call(on_1229, V.Undef, L_1299, Arr(Call(cyl_12, V.Undef, ((V)(x_1297)), ((V)(0D)), ((V)(z_1298)), ((V)(1.35)), ((V)(1D)), ((V)("#8a8f94")), Call(M__24, V.Undef, Lit(ref _sh[54], _ln[54], ((V)(10D))))), HL_1300));
return default;
}, 1, "", true));
BK_1241 = Call(at_49, V.Undef, o_1228, Arr(((V)((-21.5))), ((V)(18D)), ((V)(0D))), ((V)("#c9a06a")));
if (Truthy(BK_1241)) {
V r_1303 = default;
V P3_1304 = default;
V A_1305 = default;
V B2_1306 = default;
V TH_1307 = default;
V KN_1308 = default;
r_1303 = Fn((V _arrowThis1316, int _argc1309, V y_1315, V _a1312, V _a1313, V _a1314, V[] _rest1310) => {
return ((V)(((9D * (0.9 + ((0.1 * (ToNum(y_1315) - 13.7)) / 9D))) + 0.04)));
}, 1, "", true);
P3_1304 = FnTup((V _arrowThis1325, int _argc1317, V a_1323, V y_1324, V _a1321, V _a1322, V[] _rest1318) => {
return new Tup(((V)(((-30D) + (FdLibm.Cos(ToNum(a_1323)) * H1326(ToNum(y_1324)))))), y_1324, ((V)((FdLibm.Sin(ToNum(a_1323)) * H1326(ToNum(y_1324))))));
}, 2, "", true);
A_1305 = Call(dec_44, V.Undef, ((V)("#7a5636")), Lit(ref _sh[55], _ln[55], ((V)(0.85))));
B2_1306 = Call(dec_44, V.Undef, ((V)("#e6c48e")), Lit(ref _sh[56], _ln[56], ((V)(0.9))));
Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis1334, int _argc1327, V i_1333, V _a1330, V _a1331, V _a1332, V[] _rest1328) => {
MC[] _mc1349 = _mc;
double a_1335 = 0;
a_1335 = (((ToNum(i_1333) / 30D) * 2D) * PI_17);
InvokeC(Arr(Arr(((V)(14.1)), ((V)(17.9))), Arr(((V)(19.5)), ((V)(21.5)))), "forEach", ref _mc1349[63], Fn((V _arrowThis1347, int _argc1336, V _a1338, V _a1339, V _a1340, V _a1341, V[] _rest1337) => {
MC[] _mc1348 = _mc;
V y0_1344 = default;
V y1_1346 = default;
{ V _t1342 = ListOf(_a1338);
{ V _t1343 = GetIdx(_t1342, 0D);
y0_1344 = _t1343; }
{ V _t1345 = GetIdx(_t1342, 1D);
y1_1346 = _t1345; }
}
return InvokeC(A_1305, "line", ref _mc1348[62], Arr(Call(P3_1304, V.Undef, ((V)(a_1335)), y0_1344), Call(P3_1304, V.Undef, ((V)(a_1335)), y1_1346)), Call(cN_42, V.Undef, ((V)(a_1335))), ((V)(0.3)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(14.7)), ((V)(15.9)), ((V)(17.1)), ((V)(20D)), ((V)(21D))), "forEach", ref _mc1302[65], Fn((V _arrowThis1358, int _argc1350, V y_1356, V k_1357, V _a1354, V _a1355, V[] _rest1351) => {
return Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis1366, int _argc1359, V i_1365, V _a1362, V _a1363, V _a1364, V[] _rest1360) => {
MC[] _mc1369 = _mc;
double a0_1367 = 0;
double a1_1368 = 0;
a0_1367 = (((ToNum(Add(i_1365, ((V)(((ToNum(k_1357) % 2D) * 0.5))))) / 30D) * 2D) * PI_17);
a1_1368 = (a0_1367 + 0.16);
InvokeC(B2_1306, "line", ref _mc1369[64], Arr(Call(P3_1304, V.Undef, ((V)(a0_1367)), y_1356), Call(P3_1304, V.Undef, ((V)(((a0_1367 + a1_1368) / 2D))), Add(y_1356, ((V)(0.1)))), Call(P3_1304, V.Undef, ((V)(a1_1368)), y_1356)), Arr(Call(cN_42, V.Undef, ((V)(a0_1367))), Call(cN_42, V.Undef, ((V)(((a0_1367 + a1_1368) / 2D)))), Call(cN_42, V.Undef, ((V)(a1_1368)))), ((V)(0.8)));
return default;
}, 1, "", true));
}, 2, "", true));
TH_1307 = Call(box_11, V.Undef, ((V)((-30D))), ((V)(22.3)), ((V)((-0.5))), ((V)(11D)), ((V)(2.4)), ((V)(10D)), ((V)("#c96f5a")), Call(F__26, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(3.4)))));
KN_1308 = Call(dec_44, V.Undef, ((V)("#a8503e")), Lit(ref _sh[58], _ln[58], ((V)(0.75))));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis1377, int _argc1370, V i_1376, V _a1373, V _a1374, V _a1375, V[] _rest1371) => {
MC[] _mc1386 = _mc;
return InvokeC(KN_1308, "line", ref _mc1386[66], Call(wv_43, V.Undef, ((V)(8D)), FnTup((V _arrowThis1385, int _argc1378, V t_1384, V _a1381, V _a1382, V _a1383, V[] _rest1379) => {
return new Tup(((V)(((-35D) + (ToNum(t_1384) * 10D)))), ((V)(24.72)), ((V)((((-4.5) + (ToNum(i_1376) * 2D)) + (NumTruthy((System.Math.Floor((ToNum(t_1384) * 8D)) % 2D)) ? 0.5 : (-0.5))))));
}, 1, "", true)), Y3_40, ((V)(0.3)));
}, 1, "", true));
Call(on_1229, V.Undef, BK_1241, Arr(A_1305, B2_1306, TH_1307));
Call(on_1229, V.Undef, TH_1307, Arr(KN_1308));
}
InvokeC(Arr(Arr(((V)("#2f5a8a")), ((V)(0D))), Arr(((V)("#e0b04c")), ((V)(1D))), Arr(((V)("#c4643a")), ((V)(2D)))), "forEach", ref _mc1302[69], Fn((V _arrowThis1398, int _argc1387, V _a1389, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
MC[] _mc1403 = _mc;
V B_1399 = default;
V yaw_1400 = default;
V E_1401 = default;
V G_1402 = default;
V col_1395 = default;
V i_1397 = default;
{ V _t1393 = ListOf(_a1389);
{ V _t1394 = GetIdx(_t1393, 0D);
col_1395 = _t1394; }
{ V _t1396 = GetIdx(_t1393, 1D);
i_1397 = _t1396; }
}
B_1399 = Call(at_49, V.Undef, o_1228, Arr(((V)(26D)), ((V)(((13.7 + (ToNum(i_1397) * 2.6)) + 1.3))), ((V)(0D))), col_1395);
if (!(Truthy(B_1399))) {
return default;
}
yaw_1400 = GetK(Arr(((V)(0D)), ((V)(0.1)), ((V)((-0.08)))), i_1397);
E_1401 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_1395, ((V)(0.6))), Lit(ref _sh[59], _ln[59], ((V)(0.9))));
G_1402 = Call(dec_44, V.Undef, ((V)("#e2b14a")), Lit(ref _sh[60], _ln[60], ((V)(0.95))));
InvokeC(E_1401, "poly", ref _mc1403[67], Call(rrect_47, V.Undef, ((V)(26D)), ((V)((13.7 + (ToNum(Add(i_1397, ((V)(1D)))) * 2.6)))), ((V)(0D)), ((V)(22D)), ((V)(1.4)), yaw_1400, ((V)(0D)), ((V)((-5.2)))), Y3_40);
InvokeC(G_1402, "poly", ref _mc1403[68], Call(rrect_47, V.Undef, ((V)(26D)), ((V)((13.7 + (ToNum(Add(i_1397, ((V)(1D)))) * 2.6)))), ((V)(0D)), ((V)(8D)), ((V)(0.5)), yaw_1400, ((V)((-5D))), ((V)(3D))), Y3_40);
Call(on_1229, V.Undef, B_1399, Arr(E_1401, G_1402));
return default;
}, 1, "", true));
TR_1242 = Call(at_49, V.Undef, o_1228, Arr(((V)(28D)), ((V)((H_1236 + 1.6))), ((V)(0D))), BR_18);
if (Truthy(TR_1242)) {
V KY_1404 = default;
V KB_1405 = default;
KY_1404 = Call(dec_44, V.Undef, ((V)("#c9ced3")));
KB_1405 = Call(dec_44, V.Undef, ((V)("#b88a2a")));
InvokeC(InvokeC(KY_1404, "poly", ref _mc1302[70], Call(elP_45, V.Undef, Arr(((V)(24D)), ((V)((H_1236 + 2.12))), ((V)((-2.6)))), X3_39, Z3_41, ((V)(1.3)), ((V)(1.3)), ((V)(10D))), Y3_40), "poly", ref _mc1302[71], Call(rrect_47, V.Undef, ((V)(26.6)), ((V)((H_1236 + 2.12))), ((V)((-2.6))), ((V)(3.8)), ((V)(0.9)), ((V)(0.15))), Y3_40);
InvokeC(InvokeC(KB_1405, "poly", ref _mc1302[72], Call(elP_45, V.Undef, Arr(((V)(24D)), ((V)((H_1236 + 2.16))), ((V)((-2.6)))), X3_39, Z3_41, ((V)(0.6)), ((V)(0.6)), ((V)(8D))), Y3_40), "poly", ref _mc1302[73], Call(rrect_47, V.Undef, ((V)(32D)), ((V)((H_1236 + 2.12))), ((V)(2.2)), ((V)(2.4)), ((V)(2.4)), ((V)(0.4))), Y3_40);
Call(on_1229, V.Undef, TR_1242, Arr(KY_1404, KB_1405, Call(cyl_12, V.Undef, ((V)(33.6)), ((V)((H_1236 + 2.1))), ((V)((-2.6))), ((V)(1.3)), ((V)(0.3)), ((V)("#c99a3a")), Call(M__24, V.Undef, Lit(ref _sh[61], _ln[61], ((V)(12D)))))));
}
if (Truthy(TP_1239)) {
V EV_1406 = default;
V EF_1407 = default;
V STM_1408 = default;
V Q_1409 = default;
EV_1406 = Call(dec_44, V.Undef, ((V)("#f6f0e2")));
EF_1407 = Call(dec_44, V.Undef, ((V)("#c9bea6")), Lit(ref _sh[62], _ln[62], ((V)(0.9))));
STM_1408 = Call(dec_44, V.Undef, ((V)("#d9483b")));
Q_1409 = Call(rrect_47, V.Undef, ((V)((-8D))), ((V)((H_1236 + 1.2))), ((V)(5D)), ((V)(14D)), ((V)(9D)), ((V)((-0.12))));
InvokeC(EV_1406, "poly", ref _mc1302[74], Q_1409, Y3_40);
InvokeC(EF_1407, "line", ref _mc1302[75], Arr(GetI(Q_1409, 3), Call(add_34, V.Undef, Call(mul_36, V.Undef, Call(add_34, V.Undef, GetI(Q_1409, 2), GetI(Q_1409, 3)), ((V)(0.5))), Call(mul_36, V.Undef, Call(sub_35, V.Undef, Call(add_34, V.Undef, GetI(Q_1409, 0), GetI(Q_1409, 1)), Call(add_34, V.Undef, GetI(Q_1409, 2), GetI(Q_1409, 3))), ((V)(0.22)))), GetI(Q_1409, 2)), Y3_40, ((V)(0.3)));
InvokeC(STM_1408, "poly", ref _mc1302[76], Call(rrect_47, V.Undef, ((V)((-8D))), ((V)((H_1236 + 1.22))), ((V)(5D)), ((V)(2.4)), ((V)(2.8)), ((V)((-0.12))), ((V)(4.6)), ((V)((-2.4)))), Y3_40);
Call(on_1229, V.Undef, TP_1239, Arr(EV_1406, EF_1407, STM_1408));
}
FR_1243 = Call(tilt_20, V.Undef, Call(box_11, V.Undef, ((V)(6D)), ((V)((H_1236 + 1.2))), ((V)((-8D))), ((V)(11D)), ((V)(8.6)), ((V)(1D)), ((V)("#2c2d31")), Call(W__25, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(0.4))))), X3_39, ((V)((-0.12))), Arr(((V)(6D)), ((V)((H_1236 + 1.2))), ((V)((-8.5)))));
PushC(o_1228, ref _mc1302[77], FR_1243);
PH_1244 = Call(dec_44, V.Undef, ((V)("#9fd0ee")));
PG_1245 = Call(dec_44, V.Undef, ((V)("#7fb25a")));
PF_1246 = Call(dec_44, V.Undef, ((V)("#f2c94a")));
MT_1247 = Call(dec_44, V.Undef, ((V)("#f6f0e2")));
InvokeC(MT_1247, "poly", ref _mc1302[78], Arr(Arr(((V)(1.4)), ((V)((H_1236 + 2.1))), ((V)((-7.45)))), Arr(((V)(10.6)), ((V)((H_1236 + 2.1))), ((V)((-7.45)))), Arr(((V)(10.6)), ((V)((H_1236 + 9D))), ((V)((-7.45)))), Arr(((V)(1.4)), ((V)((H_1236 + 9D))), ((V)((-7.45))))), Z3_41);
InvokeC(PH_1244, "poly", ref _mc1302[79], Arr(Arr(((V)(2.4)), ((V)((H_1236 + 4.6))), ((V)((-7.4)))), Arr(((V)(9.6)), ((V)((H_1236 + 4.6))), ((V)((-7.4)))), Arr(((V)(9.6)), ((V)((H_1236 + 8.2))), ((V)((-7.4)))), Arr(((V)(2.4)), ((V)((H_1236 + 8.2))), ((V)((-7.4))))), Z3_41);
InvokeC(PG_1245, "poly", ref _mc1302[80], Arr(Arr(((V)(2.4)), ((V)((H_1236 + 2.9))), ((V)((-7.4)))), Arr(((V)(9.6)), ((V)((H_1236 + 2.9))), ((V)((-7.4)))), Arr(((V)(9.6)), ((V)((H_1236 + 4.8))), ((V)((-7.4)))), Arr(((V)(6D)), ((V)((H_1236 + 5.6))), ((V)((-7.4)))), Arr(((V)(2.4)), ((V)((H_1236 + 4.4))), ((V)((-7.4))))), Z3_41);
InvokeC(InvokeC(PF_1246, "poly", ref _mc1302[81], Call(elP_45, V.Undef, Arr(((V)(4.4)), ((V)((H_1236 + 4.6))), ((V)((-7.36)))), X3_39, Y3_40, ((V)(0.6)), ((V)(1.4)), ((V)(8D))), Z3_41), "poly", ref _mc1302[82], Call(elP_45, V.Undef, Arr(((V)(7.4)), ((V)((H_1236 + 4.4))), ((V)((-7.36)))), X3_39, Y3_40, ((V)(0.6)), ((V)(1.2)), ((V)(8D))), Z3_41);
Call(on_1229, V.Undef, FR_1243, InvokeC(Arr(MT_1247, PH_1244, PG_1245, PF_1246), "map", ref _mc1302[83], Fn((V _arrowThis1417, int _argc1410, V D_1416, V _a1413, V _a1414, V _a1415, V[] _rest1411) => {
return Call(tilt_20, V.Undef, D_1416, X3_39, ((V)((-0.12))), Arr(((V)(6D)), ((V)((H_1236 + 1.2))), ((V)((-8.5)))));
}, 1, "", true)));
return default;
}, 3, "", true)), ref _ic58[50]);
SetC(N_16, "burl24", Call(ext_50, V.Undef, ((V)("burl22")), Fn((V _arrowThis1427, int _argc1418, V o_1424, V on_1425, V R_1426, V _a1423, V[] _rest1419) => {
MC[] _mc1496 = _mc;
V BU_1428 = default;
double TY_1429 = 0;
double YT_1430 = 0;
V TP_1431 = default;
V OR_1432 = default;
BU_1428 = ((V)("#a2653a"));
TY_1429 = 52D;
YT_1430 = (TY_1429 + 4D);
TP_1431 = Call(at_49, V.Undef, o_1424, Arr(((V)(0D)), ((V)((TY_1429 + 2D))), ((V)(0D))), BU_1428);
if (Truthy(TP_1431)) {
V G1_1433 = default;
V G2_1434 = default;
V EY_1435 = default;
V RG2_1436 = default;
V RG3_1437 = default;
V GLs_1438 = default;
G1_1433 = Call(dec_44, V.Undef, ((V)("#5a2c12")), Lit(ref _sh[64], _ln[64], ((V)(0.42))));
G2_1434 = Call(dec_44, V.Undef, ((V)("#d8a066")), Lit(ref _sh[65], _ln[65], ((V)(0.38))));
EY_1435 = Call(dec_44, V.Undef, ((V)("#3a1a08")), Lit(ref _sh[66], _ln[66], ((V)(0.85))));
RG2_1436 = Call(dec_44, V.Undef, ((V)("#c88a52")), Lit(ref _sh[67], _ln[67], ((V)(0.55))));
RG3_1437 = Call(dec_44, V.Undef, ((V)("#6e3a1c")), Lit(ref _sh[68], _ln[68], ((V)(0.5))));
Call(rep_28, V.Undef, ((V)(16D)), Fn((V _arrowThis1446, int _argc1439, V k_1445, V _a1442, V _a1443, V _a1444, V[] _rest1440) => {
MC[] _mc1460 = _mc;
double z0_1447 = 0;
double ph_1448 = 0;
double a1_1449 = 0;
double f1_1450 = 0;
z0_1447 = ((-14.5) + (ToNum(k_1445) * 1.95));
ph_1448 = (ToNum(Call(R_1426, V.Undef)) * 6D);
a1_1449 = (0.6 + (ToNum(Call(R_1426, V.Undef)) * 0.9));
f1_1450 = (0.08 + (ToNum(Call(R_1426, V.Undef)) * 0.05));
InvokeC((NumTruthy((ToNum(k_1445) % 3D)) ? G1_1433 : G2_1434), "line", ref _mc1460[84], Call(wv_43, V.Undef, ((V)(44D)), FnTup((V _arrowThis1458, int _argc1451, V t_1457, V _a1454, V _a1455, V _a1456, V[] _rest1452) => {
double x_1459 = 0;
x_1459 = ((-59D) + (118D * ToNum(t_1457)));
return new Tup(((V)(x_1459)), ((V)(YT_1430)), ((V)(Max((-15.3), Min(15.3, ((z0_1447 + (a1_1449 * FdLibm.Sin(((x_1459 * f1_1450) + ph_1448)))) + (0.6 * FdLibm.Sin(((x_1459 * 0.31) + (ph_1448 * 2D))))))))));
return default;
}, 1, "", true)), Y3_40, ((V)((NumTruthy((ToNum(k_1445) % 3D)) ? 0.26 : 0.4))));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(40D)), Fn((V _arrowThis1467, int _argc1461, V _a1463, V _a1464, V _a1465, V _a1466, V[] _rest1462) => {
MC[] _mc1487 = _mc;
double cx_1468 = 0;
double cz_1469 = 0;
double rx_1470 = 0;
double rz_1471 = 0;
cx_1468 = ((ToNum(Call(R_1426, V.Undef)) - 0.5) * 108D);
cz_1469 = ((ToNum(Call(R_1426, V.Undef)) - 0.5) * 24D);
rx_1470 = (0.8 + (ToNum(Call(R_1426, V.Undef)) * 0.4));
rz_1471 = (0.55 + (ToNum(Call(R_1426, V.Undef)) * 0.25));
Call(rep_28, V.Undef, ((V)((2D + System.Math.Floor((ToNum(Call(R_1426, V.Undef)) * 4D))))), Fn((V _arrowThis1478, int _argc1472, V _a1474, V _a1475, V _a1476, V _a1477, V[] _rest1473) => {
return Call(spot_46, V.Undef, EY_1435, Arr(((V)((cx_1468 + ((ToNum(Call(R_1426, V.Undef)) - 0.5) * 1.4)))), ((V)(YT_1430)), ((V)((cz_1469 + ((ToNum(Call(R_1426, V.Undef)) - 0.5) * 0.9))))), Y3_40, ((V)((0.12 + (ToNum(Call(R_1426, V.Undef)) * 0.16)))), ((V)((0.1 + (ToNum(Call(R_1426, V.Undef)) * 0.1)))), ((V)((ToNum(Call(R_1426, V.Undef)) * 3D))), ((V)(6D)));
}, 0, "", true));
InvokeC(RG2_1436, "line", ref _mc1487[85], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis1486, int _argc1479, V t_1485, V _a1482, V _a1483, V _a1484, V[] _rest1480) => {
return new Tup(((V)((cx_1468 + (FdLibm.Cos(((ToNum(t_1485) * 2D) * PI_17)) * rx_1470)))), ((V)(YT_1430)), ((V)((cz_1469 + (FdLibm.Sin(((ToNum(t_1485) * 2D) * PI_17)) * rz_1471)))));
}, 1, "", true)), Y3_40, ((V)(0.22)));
InvokeC(RG3_1437, "line", ref _mc1487[86], Call(wv_43, V.Undef, ((V)(18D)), FnTup((V _arrowThis1495, int _argc1488, V t_1494, V _a1491, V _a1492, V _a1493, V[] _rest1489) => {
return new Tup(((V)((cx_1468 + ((FdLibm.Cos(((ToNum(t_1494) * 2D) * PI_17)) * rx_1470) * 1.7)))), ((V)(YT_1430)), ((V)((cz_1469 + ((FdLibm.Sin(((ToNum(t_1494) * 2D) * PI_17)) * rz_1471) * 1.6)))));
}, 1, "", true)), Y3_40, ((V)(0.18)));
return default;
}, 0, "", true));
GLs_1438 = Call(dec_44, V.Undef, ((V)("#fff4e0")), Lit(ref _sh[69], _ln[69], ((V)(0.24))));
InvokeC(InvokeC(GLs_1438, "poly", ref _mc1496[87], Arr(Arr(((V)((-50D))), ((V)(YT_1430)), ((V)(15D))), Arr(((V)((-38D))), ((V)(YT_1430)), ((V)(15D))), Arr(((V)((-24D))), ((V)(YT_1430)), ((V)((-15D)))), Arr(((V)((-36D))), ((V)(YT_1430)), ((V)((-15D))))), Y3_40), "poly", ref _mc1496[88], Arr(Arr(((V)(10D)), ((V)(YT_1430)), ((V)(15D))), Arr(((V)(14D)), ((V)(YT_1430)), ((V)(15D))), Arr(((V)(28D)), ((V)(YT_1430)), ((V)((-15D)))), Arr(((V)(24D)), ((V)(YT_1430)), ((V)((-15D))))), Y3_40);
Call(on_1425, V.Undef, TP_1431, Arr(G1_1433, G2_1434, RG3_1437, RG2_1436, EY_1435, GLs_1438));
}
InvokeC(Arr(((V)((-52D))), ((V)(52D))), "forEach", ref _mc1496[97], Fn((V _arrowThis1504, int _argc1497, V x_1503, V _a1500, V _a1501, V _a1502, V[] _rest1498) => {
MC[] _mc1529 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1529[96], Fn((V _arrowThis1512, int _argc1505, V sz_1511, V _a1508, V _a1509, V _a1510, V[] _rest1506) => {
MC[] _mc1528 = _mc;
double z_1513 = 0;
V L_1514 = default;
V F_1515 = default;
V Hh_1516 = default;
double y0_1517 = 0;
double y1_1518 = 0;
z_1513 = (ToNum(sz_1511) * 13D);
L_1514 = Call(at_49, V.Undef, o_1424, Arr(x_1503, ((V)(20D)), ((V)(z_1513))), BR_18);
if (!(Truthy(L_1514))) {
return default;
}
F_1515 = Call(dec_44, V.Undef, ((V)("#9a7428")), Lit(ref _sh[70], _ln[70], ((V)(0.65))));
Hh_1516 = Call(dec_44, V.Undef, ((V)("#fff0b8")), Lit(ref _sh[71], _ln[71], ((V)(0.75))));
y0_1517 = 3.4;
y1_1518 = (TY_1429 - 3.4);
InvokeC(Arr(((V)((-0.6))), ((V)(0.6))), "forEach", ref _mc1528[93], Fn((V _arrowThis1526, int _argc1519, V d_1525, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
MC[] _mc1527 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(F_1515, "line", ref _mc1527[89], Arr(Arr(Add(x_1503, d_1525), ((V)(y0_1517)), ((V)((z_1513 + 1.3)))), Arr(Add(x_1503, d_1525), ((V)(y1_1518)), ((V)((z_1513 + 1.3))))), Z3_41, ((V)(0.2))), "line", ref _mc1527[90], Arr(Arr(Add(x_1503, d_1525), ((V)(y0_1517)), ((V)((z_1513 - 1.3)))), Arr(Add(x_1503, d_1525), ((V)(y1_1518)), ((V)((z_1513 - 1.3))))), Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)(0.2))), "line", ref _mc1527[91], Arr(Arr(Add(x_1503, ((V)(1.3))), ((V)(y0_1517)), Add(((V)(z_1513)), d_1525)), Arr(Add(x_1503, ((V)(1.3))), ((V)(y1_1518)), Add(((V)(z_1513)), d_1525))), X3_39, ((V)(0.2))), "line", ref _mc1527[92], Arr(Arr(((V)((ToNum(x_1503) - 1.3))), ((V)(y0_1517)), Add(((V)(z_1513)), d_1525)), Arr(((V)((ToNum(x_1503) - 1.3))), ((V)(y1_1518)), Add(((V)(z_1513)), d_1525))), Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)(0.2)));
return default;
}, 1, "", true));
InvokeC(InvokeC(Hh_1516, "line", ref _mc1528[94], Arr(Arr(((V)((ToNum(x_1503) - 1D))), ((V)(y0_1517)), ((V)((z_1513 + 1.3)))), Arr(((V)((ToNum(x_1503) - 1D))), ((V)(y1_1518)), ((V)((z_1513 + 1.3))))), Z3_41, ((V)(0.25))), "line", ref _mc1528[95], Arr(Arr(((V)((ToNum(x_1503) - 1.3))), ((V)(y0_1517)), ((V)((z_1513 + 1D)))), Arr(((V)((ToNum(x_1503) - 1.3))), ((V)(y1_1518)), ((V)((z_1513 + 1D))))), Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)(0.25)));
Call(on_1425, V.Undef, L_1514, Arr(F_1515, Hh_1516));
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)("#e0b04c")), ((V)((-37D))), ((V)((-0.6)))), Arr(((V)("#d9663a")), ((V)((-31D))), ((V)((-0.6)))), Arr(((V)("#e86fa8")), ((V)((-37D))), ((V)(4.6))), Arr(((V)("#4f9a4a")), ((V)((-31D))), ((V)(4.6)))), "forEach", ref _mc1496[99], Fn((V _arrowThis1544, int _argc1530, V _a1532, V i_1536, V _a1534, V _a1535, V[] _rest1531) => {
MC[] _mc1547 = _mc;
V F_1545 = default;
double tp_1546 = 0;
V col_1539 = default;
V x_1541 = default;
V z_1543 = default;
{ V _t1537 = ListOf(_a1532);
{ V _t1538 = GetIdx(_t1537, 0D);
col_1539 = _t1538; }
{ V _t1540 = GetIdx(_t1537, 1D);
x_1541 = _t1540; }
{ V _t1542 = GetIdx(_t1537, 2D);
z_1543 = _t1542; }
}
F_1545 = Call(at_49, V.Undef, o_1424, Arr(x_1541, ((V)((TY_1429 + 9.6))), z_1543), col_1539);
if (!(Truthy(F_1545))) {
return default;
}
tp_1546 = (TY_1429 + 12.2);
Call(on_1425, V.Undef, F_1545, InvokeC(Arr(Call(rod_22, V.Undef, Arr(x_1541, ((V)((tp_1546 - 0.3))), z_1543), Arr(Add(x_1541, ((V)(0.3))), ((V)((tp_1546 + 1.3))), ((V)((ToNum(z_1543) - 0.2)))), ((V)(0.22)), ((V)("#5a3a1a")), Lit(ref _sh[73], _ln[73], ((V)(5D)), ((V)(1D))))), "concat", ref _mc1547[98], (NumTruthy((ToNum(i_1536) % 2D)) ? Arr(Call(ball_13, V.Undef, Add(x_1541, ((V)(0.6))), ((V)((tp_1546 + 0.6))), ((V)((ToNum(z_1543) - 0.6))), ((V)(0.9)), ((V)("#5f9a4a")), Lit(ref _sh[72], _ln[72], ((V)(1.6)), ((V)(0.35)), ((V)(3D)), ((V)(8D)), ((V)(0.6))))) : Arr())));
if (SEqN(i_1536, 1D)) {
V DP_1548 = default;
DP_1548 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_1539, ((V)(0.78))), Lit(ref _sh[74], _ln[74], ((V)(0.6))));
Call(rep_28, V.Undef, ((V)(18D)), Fn((V _arrowThis1555, int _argc1549, V _a1551, V _a1552, V _a1553, V _a1554, V[] _rest1550) => {
double a_1556 = 0;
double b_1557 = 0;
V n_1558 = default;
a_1556 = ((ToNum(Call(R_1426, V.Undef)) * 2D) * PI_17);
b_1557 = ((ToNum(Call(R_1426, V.Undef)) - 0.3) * 1.2);
n_1558 = Arr(((V)((FdLibm.Cos(a_1556) * FdLibm.Cos(b_1557)))), ((V)(FdLibm.Sin(b_1557))), ((V)((FdLibm.Sin(a_1556) * FdLibm.Cos(b_1557)))));
Call(spot_46, V.Undef, DP_1548, Call(add_34, V.Undef, Arr(x_1541, ((V)((TY_1429 + 9.6))), z_1543), Call(mul_36, V.Undef, n_1558, ((V)(2.62)))), n_1558, ((V)(0.16)), ((V)(0.16)), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_1425, V.Undef, F_1545, Arr(DP_1548));
}
return default;
}, 2, "", true));
OR_1432 = Call(at_49, V.Undef, o_1424, Arr(((V)(36D)), ((V)((TY_1429 + 14D))), ((V)((-2D)))), ((V)("#e9e3d8")));
if (Truthy(OR_1432)) {
V c_1559 = default;
V V_1560 = default;
V V2_1561 = default;
c_1559 = Arr(((V)(36D)), ((V)((TY_1429 + 14D))), ((V)((-2D))));
V_1560 = Call(dec_44, V.Undef, ((V)("#a39a88")), Lit(ref _sh[75], _ln[75], ((V)(0.65))));
V2_1561 = Call(dec_44, V.Undef, ((V)("#c8bfae")), Lit(ref _sh[76], _ln[76], ((V)(0.6))));
InvokeC(Arr(Arr(((V)(0.5)), ((V)(0.3)), V_1560, ((V)(0.4))), Arr(((V)(1.6)), ((V)((-0.4))), V2_1561, ((V)(0.24))), Arr(((V)(2.6)), ((V)(0.9)), V_1560, ((V)(0.22)))), "forEach", ref _mc1496[102], Fn((V _arrowThis1577, int _argc1562, V _a1564, V _a1565, V _a1566, V _a1567, V[] _rest1563) => {
MC[] _mc1598 = _mc;
V e1_1578 = default;
V e2_1579 = default;
V Q_1580 = default;
V yaw_1570 = default;
V tl_1572 = default;
V D_1574 = default;
V w_1576 = default;
{ V _t1568 = ListOf(_a1564);
{ V _t1569 = GetIdx(_t1568, 0D);
yaw_1570 = _t1569; }
{ V _t1571 = GetIdx(_t1568, 1D);
tl_1572 = _t1571; }
{ V _t1573 = GetIdx(_t1568, 2D);
D_1574 = _t1573; }
{ V _t1575 = GetIdx(_t1568, 3D);
w_1576 = _t1575; }
}
e1_1578 = Arr(((V)(FdLibm.Cos(ToNum(yaw_1570)))), ((V)((FdLibm.Sin(ToNum(tl_1572)) * 0.4))), ((V)(FdLibm.Sin(ToNum(yaw_1570)))));
e2_1579 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, e1_1578, Arr(((V)(0D)), ((V)(1D)), ((V)(0.2)))));
Q_1580 = Call(wv_43, V.Undef, ((V)(40D)), FnTup((V _arrowThis1588, int _argc1581, V t_1587, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
double a_1589 = 0;
a_1589 = ((ToNum(t_1587) * 2D) * PI_17);
return CallT(nz_38, V.Undef, Call(add_34, V.Undef, Call(mul_36, V.Undef, e1_1578, ((V)(FdLibm.Cos(a_1589)))), Call(mul_36, V.Undef, e2_1579, ((V)((FdLibm.Sin(a_1589) + (0.15 * FdLibm.Sin((a_1589 * 5D)))))))));
return default;
}, 1, "", true));
InvokeC(D_1574, "line", ref _mc1598[101], InvokeC(Q_1580, "map", ref _mc1598[100], FnTup((V _arrowThis1597, int _argc1590, V n_1596, V _a1593, V _a1594, V _a1595, V[] _rest1591) => {
return CallT(add_34, V.Undef, c_1559, Call(mul_36, V.Undef, n_1596, ((V)(7.04))));
}, 1, "", true)), Q_1580, w_1576);
return default;
}, 1, "", true));
Call(on_1425, V.Undef, OR_1432, Arr(V_1560, V2_1561));
}
InvokeC(Arr(Arr(((V)("#1f3a4a")), ((V)(0D))), Arr(((V)("#e0d4b8")), ((V)(1D)))), "forEach", ref _mc1496[105], Fn((V _arrowThis1610, int _argc1599, V _a1601, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
MC[] _mc1614 = _mc;
V B_1611 = default;
V yaw_1612 = default;
V E_1613 = default;
V col_1607 = default;
V i_1609 = default;
{ V _t1605 = ListOf(_a1601);
{ V _t1606 = GetIdx(_t1605, 0D);
col_1607 = _t1606; }
{ V _t1608 = GetIdx(_t1605, 1D);
i_1609 = _t1608; }
}
B_1611 = Call(at_49, V.Undef, o_1424, Arr(((V)(10D)), ((V)((((TY_1429 + 4D) + (ToNum(i_1609) * 3.2)) + 1.6))), ((V)(4D))), col_1607);
if (!(Truthy(B_1611))) {
return default;
}
yaw_1612 = GetK(Arr(((V)(0D)), ((V)(0.08))), i_1609);
E_1613 = Call(dec_44, V.Undef, ((V)((Truthy(i_1609) ? "#b44a3a" : "#e2b14a"))), Lit(ref _sh[77], _ln[77], ((V)(0.9))));
InvokeC(InvokeC(E_1613, "poly", ref _mc1614[103], Call(rrect_47, V.Undef, ((V)(10D)), ((V)(((TY_1429 + 4D) + (ToNum(Add(i_1609, ((V)(1D)))) * 3.2)))), ((V)(4D)), ((V)(14D)), ((V)(1.2)), yaw_1612, ((V)(0D)), ((V)(5D))), Y3_40), "poly", ref _mc1614[104], Call(rrect_47, V.Undef, ((V)(10D)), ((V)(((TY_1429 + 4D) + (ToNum(Add(i_1609, ((V)(1D)))) * 3.2)))), ((V)(4D)), ((V)(10D)), ((V)(5D)), yaw_1612, ((V)(0D)), ((V)((-1.5)))), Y3_40);
Call(on_1425, V.Undef, B_1611, Arr(E_1613));
return default;
}, 1, "", true));
return default;
}, 3, "", true)), ref _ic58[51]);
SetC(N_16, "liquid24", Call(ext_50, V.Undef, ((V)("liquid22")), Fn((V _arrowThis1624, int _argc1615, V o_1621, V on_1622, V R_1623, V _a1620, V[] _rest1616) => {
MC[] _mc1731 = _mc;
double Dp_1625 = 0;
double TY_1626 = 0;
V legR_1627 = default;
V ip_1628 = default;
V TP_1629 = default;
V VS_1630 = default;
Dp_1625 = 32D;
TY_1626 = 46D;
legR_1627 = FnTup((V _arrowThis1638, int _argc1631, V sx_1637, V _a1634, V _a1635, V _a1636, V[] _rest1632) => {
return new Tup(Arr(Arr(((V)(0D)), ((V)((ToNum(sx_1637) * 36D))), ((V)(0D)), ((V)(15D)), ((V)(10D))), Arr(((V)(2.4)), ((V)((ToNum(sx_1637) * 36D))), ((V)(0D)), ((V)(14D)), ((V)(9.4))), Arr(((V)(5D)), ((V)((ToNum(sx_1637) * 35D))), ((V)(0D)), ((V)(9D)), ((V)(6.4)))), Arr(Arr(((V)(5D)), ((V)((ToNum(sx_1637) * 35D))), ((V)(0D)), ((V)(8.4)), ((V)(6D))), Arr(((V)(16D)), ((V)((ToNum(sx_1637) * 31.6))), ((V)(1D)), ((V)(4.4)), ((V)(3.6))), Arr(((V)(28D)), ((V)((ToNum(sx_1637) * 30.6))), ((V)(0D)), ((V)(3.8)), ((V)(3.2)))), Arr(Arr(((V)(28D)), ((V)((ToNum(sx_1637) * 30.6))), ((V)(0D)), ((V)(3.8)), ((V)(3.2))), Arr(((V)(37D)), ((V)((ToNum(sx_1637) * 33D))), ((V)((-1D))), ((V)(7D)), ((V)(5D))), Arr(((V)(43D)), ((V)((ToNum(sx_1637) * 36D))), ((V)(0D)), ((V)(13D)), ((V)(8.6))), Arr(((V)(46D)), ((V)((ToNum(sx_1637) * 37D))), ((V)(0D)), ((V)(16D)), ((V)(10.4)))));
}, 1, "", true);
ip_1628 = Fn((V _arrowThis1647, int _argc1639, V Rg_1645, V y_1646, V _a1643, V _a1644, V[] _rest1640) => {
MC[] _mc1662 = _mc;
{
double i_1648 = 0;
i_1648 = 0D;
while (true) {
if (!((i_1648 < (ToNum(GetLen(Rg_1645)) - 1D)))) break;
if (Le(y_1646, GetI(GetIdx(Rg_1645, (i_1648 + 1D)), 0))) {
V A_1650 = default;
V B_1651 = default;
double t_1652 = 0;
A_1650 = GetIdx(Rg_1645, i_1648);
B_1651 = GetIdx(Rg_1645, (i_1648 + 1D));
t_1652 = ((ToNum(y_1646) - ToNum(GetI(A_1650, 0))) / (ToNum(GetI(B_1651, 0)) - ToNum(GetI(A_1650, 0))));
return InvokeC(A_1650, "map", ref _mc1662[106], Fn((V _arrowThis1661, int _argc1653, V v_1659, V k_1660, V _a1657, V _a1658, V[] _rest1654) => {
return Add(v_1659, ((V)(((ToNum(GetK(B_1651, k_1660)) - ToNum(v_1659)) * t_1652))));
}, 2, "", true));
}
i_1648++;
}
}
return GetIdx(Rg_1645, (ToNum(GetLen(Rg_1645)) - 1D));
return default;
}, 2, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1731[112], Fn((V _arrowThis1670, int _argc1663, V sx_1669, V _a1666, V _a1667, V _a1668, V[] _rest1664) => {
MC[] _mc1730 = _mc;
return InvokeC(Call(legR_1627, V.Undef, sx_1669), "forEach", ref _mc1730[111], Fn((V _arrowThis1678, int _argc1671, V Rg_1677, V _a1674, V _a1675, V _a1676, V[] _rest1672) => {
MC[] _mc1729 = _mc;
V y0_1679 = default;
V y1_1680 = default;
Tup mid_1681 = default;
V S_1682 = default;
double sc_1683 = 0;
V Wt_1684 = default;
V Dk_1685 = default;
V Bl_1686 = default;
y0_1679 = GetI(GetI(Rg_1677, 0), 0);
y1_1680 = GetI(GetIdx(Rg_1677, (ToNum(GetLen(Rg_1677)) - 1D)), 0);
mid_1681 = CallT(ip_1628, V.Undef, Rg_1677, ((V)((ToNum(Add(y0_1679, y1_1680)) / 2D))));
S_1682 = Call(at_49, V.Undef, o_1621, Arr(mid_1681.Get(1), mid_1681.Get(0), mid_1681.Get(2)), CH_19);
if (!(Truthy(S_1682))) {
return default;
}
sc_1683 = Max(0.35, Min(1D, (ToNum(mid_1681.Get(3)) / 9D)));
Wt_1684 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[78], _ln[78], ((V)(0.85))));
Dk_1685 = Call(dec_44, V.Undef, ((V)("#4d575e")), Lit(ref _sh[79], _ln[79], ((V)(0.55))));
Bl_1686 = Call(dec_44, V.Undef, ((V)("#9fb4c4")), Lit(ref _sh[80], _ln[80], ((V)(0.55))));
InvokeC(Arr(Arr(((V)(2.35)), Wt_1684, ((V)(0.9))), Arr(((V)(2.05)), Wt_1684, ((V)(0.35))), Arr(((V)(1.15)), Dk_1685, ((V)(1.6))), Arr(((V)(0.5)), Bl_1686, ((V)(1.2))), Arr(((V)((-0.7))), Dk_1685, ((V)(1.2))), Arr(((V)((-2.4))), Bl_1686, ((V)(1D)))), "forEach", ref _mc1729[110], Fn((V _arrowThis1700, int _argc1687, V _a1689, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
MC[] _mc1719 = _mc;
V Y_1701 = default;
V t_1695 = default;
V D_1697 = default;
V w_1699 = default;
{ V _t1693 = ListOf(_a1689);
{ V _t1694 = GetIdx(_t1693, 0D);
t_1695 = _t1694; }
{ V _t1696 = GetIdx(_t1693, 1D);
D_1697 = _t1696; }
{ V _t1698 = GetIdx(_t1693, 2D);
w_1699 = _t1698; }
}
Y_1701 = Call(wv_43, V.Undef, ((V)(10D)), Fn((V _arrowThis1709, int _argc1702, V u_1708, V _a1705, V _a1706, V _a1707, V[] _rest1703) => {
return Add(Add(y0_1679, ((V)(0.2))), ((V)((((ToNum(y1_1680) - ToNum(y0_1679)) - 0.4) * ToNum(u_1708)))));
}, 1, "", true));
InvokeC(D_1697, "line", ref _mc1719[109], InvokeC(Y_1701, "map", ref _mc1719[107], FnTup((V _arrowThis1717, int _argc1710, V y_1716, V _a1713, V _a1714, V _a1715, V[] _rest1711) => {
Tup q_1718 = default;
q_1718 = CallT(ip_1628, V.Undef, Rg_1677, y_1716);
return new Tup(Add(q_1718.Get(1), ((V)(((FdLibm.Cos(ToNum(t_1695)) * ToNum(q_1718.Get(3))) * 1.01)))), y_1716, Add(q_1718.Get(2), ((V)(((FdLibm.Sin(ToNum(t_1695)) * ToNum(q_1718.Get(4))) * 1.01)))));
return default;
}, 1, "", true)), InvokeC(Y_1701, "map", ref _mc1719[108], FnTup((V _arrowThis1727, int _argc1720, V y_1726, V _a1723, V _a1724, V _a1725, V[] _rest1721) => {
Tup q_1728 = default;
q_1728 = CallT(ip_1628, V.Undef, Rg_1677, y_1726);
return CallT(nz_38, V.Undef, Arr(((V)((FdLibm.Cos(ToNum(t_1695)) / ToNum(q_1728.Get(3))))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(t_1695)) / ToNum(q_1728.Get(4)))))));
return default;
}, 1, "", true)), ((V)((ToNum(w_1699) * sc_1683))));
return default;
}, 1, "", true));
Call(on_1622, V.Undef, S_1682, Arr(Bl_1686, Dk_1685, Wt_1684));
return default;
}, 1, "", true));
}, 1, "", true));
TP_1629 = Call(at_49, V.Undef, o_1621, Arr(((V)(0D)), ((V)((TY_1626 + 2.3))), ((V)(0D))), CH_19);
if (Truthy(TP_1629)) {
double yT_1732 = 0;
V Dk_1733 = default;
V Bl_1734 = default;
V Wt_1735 = default;
V FL_1736 = default;
V FD_1737 = default;
yT_1732 = (TY_1626 + 4.6);
Dk_1733 = Call(dec_44, V.Undef, ((V)("#6c777f")), Lit(ref _sh[81], _ln[81], ((V)(0.42))));
Bl_1734 = Call(dec_44, V.Undef, ((V)("#a9c0d2")), Lit(ref _sh[82], _ln[82], ((V)(0.4))));
Wt_1735 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[83], _ln[83], ((V)(0.75))));
FL_1736 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[84], _ln[84], ((V)(0.8))));
FD_1737 = Call(dec_44, V.Undef, ((V)("#5d666d")), Lit(ref _sh[85], _ln[85], ((V)(0.5))));
InvokeC(Dk_1733, "poly", ref _mc1731[114], InvokeC(Call(wv_43, V.Undef, ((V)(20D)), FnTup((V _arrowThis1753, int _argc1746, V t_1752, V _a1749, V _a1750, V _a1751, V[] _rest1747) => {
return new Tup(((V)(((-44D) + (88D * ToNum(t_1752))))), ((V)(yT_1732)), ((V)(((-1D) + (FdLibm.Sin((ToNum(t_1752) * 7D)) * 1.2)))));
}, 1, "", true)), "concat", ref _mc1731[113], Call(wv_43, V.Undef, ((V)(20D)), FnTup((V _arrowThis1745, int _argc1738, V t_1744, V _a1741, V _a1742, V _a1743, V[] _rest1739) => {
return new Tup(((V)((44D - (88D * ToNum(t_1744))))), ((V)(yT_1732)), ((V)(((-5.5) + FdLibm.Sin(((ToNum(t_1744) * 5D) + 1D))))));
}, 1, "", true))), Y3_40);
InvokeC(Bl_1734, "poly", ref _mc1731[116], InvokeC(Call(wv_43, V.Undef, ((V)(20D)), FnTup((V _arrowThis1769, int _argc1762, V t_1768, V _a1765, V _a1766, V _a1767, V[] _rest1763) => {
return new Tup(((V)(((-44D) + (88D * ToNum(t_1768))))), ((V)(yT_1732)), ((V)(((-6D) + FdLibm.Sin(((ToNum(t_1768) * 5D) + 1D))))));
}, 1, "", true)), "concat", ref _mc1731[115], Call(wv_43, V.Undef, ((V)(20D)), FnTup((V _arrowThis1761, int _argc1754, V t_1760, V _a1757, V _a1758, V _a1759, V[] _rest1755) => {
return new Tup(((V)((44D - (88D * ToNum(t_1760))))), ((V)(yT_1732)), ((V)(((-12D) + (FdLibm.Sin(((ToNum(t_1760) * 4D) + 2D)) * 0.6)))));
}, 1, "", true))), Y3_40);
InvokeC(InvokeC(Wt_1735, "poly", ref _mc1731[117], Arr(Arr(((V)((-38D))), ((V)(yT_1732)), ((V)(12D))), Arr(((V)((-30D))), ((V)(yT_1732)), ((V)(12D))), Arr(((V)((-18D))), ((V)(yT_1732)), ((V)((-12D)))), Arr(((V)((-26D))), ((V)(yT_1732)), ((V)((-12D))))), Y3_40), "poly", ref _mc1731[118], Arr(Arr(((V)(18D)), ((V)(yT_1732)), ((V)(12D))), Arr(((V)(21D)), ((V)(yT_1732)), ((V)(12D))), Arr(((V)(33D)), ((V)(yT_1732)), ((V)((-12D)))), Arr(((V)(30D)), ((V)(yT_1732)), ((V)((-12D))))), Y3_40);
InvokeC(FL_1736, "line", ref _mc1731[119], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis1777, int _argc1770, V t_1776, V _a1773, V _a1774, V _a1775, V[] _rest1771) => {
return new Tup(((V)(((-44D) + (88D * ToNum(t_1776))))), ((V)((TY_1626 + 1.5))), ((V)((Dp_1625 / 2D))));
}, 1, "", true)), Z3_41, ((V)(0.5)));
InvokeC(FD_1737, "line", ref _mc1731[120], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis1785, int _argc1778, V t_1784, V _a1781, V _a1782, V _a1783, V[] _rest1779) => {
return new Tup(((V)(((-44D) + (88D * ToNum(t_1784))))), ((V)((TY_1626 + 0.6))), ((V)((Dp_1625 / 2D))));
}, 1, "", true)), Z3_41, ((V)(0.6)));
Call(on_1622, V.Undef, TP_1629, InvokeC(Arr(Bl_1734, Dk_1733, Wt_1735, FD_1737, FL_1736), "concat", ref _mc1731[122], InvokeC(Arr(((V)((-30D))), ((V)((-6D))), ((V)(38D))), "map", ref _mc1731[121], Fn((V _arrowThis1794, int _argc1786, V x_1792, V i_1793, V _a1790, V _a1791, V[] _rest1787) => {
return Call(ball_13, V.Undef, x_1792, ((V)(((TY_1626 - 2D) - (ToNum(i_1793) * 0.5)))), ((V)(((Dp_1625 / 2D) - 2.2))), ((V)(0.8)), CH_19, Lit(ref _sh[86], _ln[86], ((V)(1.7)), ((V)(4D)), ((V)(10D)), ((V)("metal")), ((V)(1D))));
}, 2, "", true))));
}
VS_1630 = Call(at_49, V.Undef, o_1621, Arr(((V)((-20D))), ((V)((TY_1626 + 10D))), ((V)((-4D)))), ((V)("#2a2b30")));
if (Truthy(VS_1630)) {
V t0_1795 = default;
V BW_1796 = default;
V b1_1797 = default;
V b2_1798 = default;
t0_1795 = Arr(((V)((-20D))), ((V)((TY_1626 + 16.6))), ((V)((-4D))));
BW_1796 = ((V)("#5a4030"));
b1_1797 = Call(pipe_23, V.Undef, Arr(t0_1795, Arr(((V)((-22D))), ((V)((TY_1626 + 26D))), ((V)((-4.6)))), Arr(((V)((-25D))), ((V)((TY_1626 + 34D))), ((V)((-5D)))), Arr(((V)((-27D))), ((V)((TY_1626 + 40D))), ((V)((-3.6))))), ((V)(0.32)), BW_1796, Lit(ref _sh[87], _ln[87], ((V)(5D))));
b2_1798 = Call(pipe_23, V.Undef, Arr(t0_1795, Arr(((V)((-17D))), ((V)((TY_1626 + 25D))), ((V)((-3.6)))), Arr(((V)((-14.6))), ((V)((TY_1626 + 31D))), ((V)((-4.4)))), Arr(((V)((-12.6))), ((V)((TY_1626 + 35D))), ((V)((-6D))))), ((V)(0.28)), BW_1796, Lit(ref _sh[88], _ln[88], ((V)(5D))));
Call(on_1622, V.Undef, VS_1630, InvokeC(b1_1797, "concat", ref _mc1731[124], b2_1798, InvokeC(Arr(Arr(((V)((-25D))), ((V)((TY_1626 + 34D))), ((V)((-5D)))), Arr(((V)((-27D))), ((V)((TY_1626 + 40D))), ((V)((-3.6)))), Arr(((V)((-22.6))), ((V)((TY_1626 + 28D))), ((V)((-4.4)))), Arr(((V)((-14.6))), ((V)((TY_1626 + 31D))), ((V)((-4.4)))), Arr(((V)((-12.6))), ((V)((TY_1626 + 35D))), ((V)((-6D)))), Arr(((V)((-16.6))), ((V)((TY_1626 + 26.6))), ((V)((-3.8))))), "map", ref _mc1731[123], Fn((V _arrowThis1807, int _argc1799, V p_1805, V i_1806, V _a1803, V _a1804, V[] _rest1800) => {
return Call(ball_13, V.Undef, Add(GetI(p_1805, 0), ((V)(0.5))), GetI(p_1805, 1), GetI(p_1805, 2), ((V)((0.75 + ((ToNum(i_1806) % 2D) * 0.25)))), ((V)((NumTruthy((ToNum(i_1806) % 3D)) ? "#f6efe2" : "#e8d4c0"))), Lit(ref _sh[89], _ln[89], ((V)(3D)), ((V)(8D)), ((V)(0D))));
}, 2, "", true))));
}
return default;
}, 3, "", true)), ref _ic58[52]);
SetC(N_16, "live24", Call(ext_50, V.Undef, ((V)("live22")), Fn((V _arrowThis1817, int _argc1808, V o_1814, V on_1815, V R_1816, V _a1813, V[] _rest1809) => {
MC[] _mc1887 = _mc;
IC[] _ic2106 = _ic;
V WAL_1818 = default;
V SAP_1819 = default;
V ST_1820 = default;
double TY_1821 = 0;
double YT_1822 = 0;
V outl_1823 = default;
V pin_1824 = default;
V SW_1825 = default;
V HW_1826 = default;
V BW_1827 = default;
V CF_1828 = default;
V CU_1829 = default;
WAL_1818 = ((V)("#6e4226"));
SAP_1819 = ((V)("#d9b07c"));
ST_1820 = ((V)("#232428"));
TY_1821 = 26.4;
YT_1822 = (TY_1821 + 4D);
outl_1823 = Fn((V _arrowThis1839, int _argc1830, V a_1836, V b_1837, V g_1838, V _a1835, V[] _rest1831) => {
return Call(rep_28, V.Undef, ((V)(32D)), FnTup((V _arrowThis1847, int _argc1840, V i_1846, V _a1843, V _a1844, V _a1845, V[] _rest1841) => {
double t_1848 = 0;
double c_1849 = 0;
double s_1850 = 0;
double w_1851 = 0;
t_1848 = (((ToNum(i_1846) / 32D) * 2D) * PI_17);
c_1849 = FdLibm.Cos(t_1848);
s_1850 = FdLibm.Sin(t_1848);
w_1851 = (1D + ((ToNum(g_1838) * ((0.05 * FdLibm.Sin(((5D * t_1848) + 1D))) + (0.03 * FdLibm.Sin(((9D * t_1848) + 2D))))) * System.Math.Abs(s_1850)));
return new Tup(((V)(((ToNum(a_1836) * Sign(c_1849)) * Pow(System.Math.Abs(c_1849), 0.32)))), ((V)((((ToNum(b_1837) * w_1851) * Sign(s_1850)) * Pow(System.Math.Abs(s_1850), 0.8)))));
return default;
}, 1, "", true));
}, 3, "", true);
pin_1824 = Fn((V _arrowThis1861, int _argc1852, V P_1858, V x_1859, V z_1860, V _a1857, V[] _rest1853) => {
V c_1862 = default;
c_1862 = (false ? V.True : V.False);
{
double i_1863 = 0;
double j_1864 = 0;
i_1863 = 0D;
j_1864 = (ToNum(GetLen(P_1858)) - 1D);
while (true) {
if (!(Lt(((V)(i_1863)), GetLen(P_1858)))) break;
V xi_1866 = default;
V zi_1867 = default;
V xj_1868 = default;
V zj_1869 = default;
{ V _t1870 = GetIdx(P_1858, i_1863);
{ V _t1871 = ListOf(_t1870);
{ V _t1872 = GetIdx(_t1871, 0D);
xi_1866 = _t1872; }
{ V _t1873 = GetIdx(_t1871, 1D);
zi_1867 = _t1873; }
} }
{ V _t1874 = GetIdx(P_1858, j_1864);
{ V _t1875 = ListOf(_t1874);
{ V _t1876 = GetIdx(_t1875, 0D);
xj_1868 = _t1876; }
{ V _t1877 = GetIdx(_t1875, 1D);
zj_1869 = _t1877; }
} }
if ((!SEq((Gt(zi_1867, z_1860) ? V.True : V.False), (Gt(zj_1869, z_1860) ? V.True : V.False)) && Lt(x_1859, Add(((V)((((ToNum(xj_1868) - ToNum(xi_1866)) * (ToNum(z_1860) - ToNum(zi_1867))) / (ToNum(zj_1869) - ToNum(zi_1867))))), xi_1866)))) {
c_1862 = (!(Truthy(c_1862)) ? V.True : V.False);
}
j_1864 = i_1863++;
}
}
return c_1862;
return default;
}, 3, "", true);
SW_1825 = Call(at_49, V.Undef, o_1814, Arr(((V)(40D)), ((V)((TY_1821 + 1.5))), ((V)(0D))), SAP_1819);
HW_1826 = (SW_1825 is var _t1888 && !Truthy(_t1888) ? _t1888 : InvokeC(o_1814, "find", ref _mc1887[125], Fn((V _arrowThis1885, int _argc1878, V S_1884, V _a1881, V _a1882, V _a1883, V[] _rest1879) => {
IC[] _ic1886 = _ic;
return ((SEq(GetC(S_1884, "col", ref _ic1886[53]), WAL_1818) && SEq(GetC(S_1884, "par", ref _ic1886[54]), SW_1825)) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(HW_1826)) {
V IN_1889 = default;
V G1_1890 = default;
V G2_1891 = default;
V KN_1892 = default;
V KR_1893 = default;
V CK_1894 = default;
V SH_1895 = default;
V knots_1896 = default;
V BT_1897 = default;
IN_1889 = Call(outl_1823, V.Undef, ((V)(54D)), ((V)(23.4)), ((V)(1.4)));
G1_1890 = Call(dec_44, V.Undef, ((V)("#3a1f0e")), Lit(ref _sh[90], _ln[90], ((V)(0.5))));
G2_1891 = Call(dec_44, V.Undef, ((V)("#a06a3c")), Lit(ref _sh[91], _ln[91], ((V)(0.45))));
KN_1892 = Call(dec_44, V.Undef, ((V)("#24120a")), Lit(ref _sh[92], _ln[92], ((V)(0.85))));
KR_1893 = Call(dec_44, V.Undef, ((V)("#4a2a14")), Lit(ref _sh[93], _ln[93], ((V)(0.6))));
CK_1894 = Call(dec_44, V.Undef, ((V)("#1c0f06")), Lit(ref _sh[94], _ln[94], ((V)(0.92))));
SH_1895 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[95], _ln[95], ((V)(0.12))));
knots_1896 = Arr(Arr(((V)(18D)), ((V)(8D)), ((V)(1.6)), ((V)(1D))), Arr(((V)((-36D))), ((V)((-9D))), ((V)(1.1)), ((V)(0.7))));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis1905, int _argc1898, V k_1904, V _a1901, V _a1902, V _a1903, V[] _rest1899) => {
MC[] _mc1940 = _mc;
double z0_1906 = 0;
double ph_1907 = 0;
V D_1908 = default;
V cur_1909 = default;
V fl_1910 = default;
z0_1906 = (((-22D) + (ToNum(k_1904) * 3.4)) + (ToNum(Call(R_1816, V.Undef)) - 0.5));
ph_1907 = (ToNum(Call(R_1816, V.Undef)) * 6D);
D_1908 = (NumTruthy((ToNum(k_1904) % 2D)) ? G2_1891 : G1_1890);
cur_1909 = Arr();
fl_1910 = Fn((V _arrowThis1917, int _argc1911, V _a1913, V _a1914, V _a1915, V _a1916, V[] _rest1912) => {
MC[] _mc1918 = _mc;
if (GtN(GetLen(cur_1909), 1D)) {
InvokeC(D_1908, "line", ref _mc1918[126], cur_1909, Y3_40, ((V)((NumTruthy((ToNum(k_1904) % 2D)) ? 0.3 : 0.4))), ((V)(1D)));
}
cur_1909 = Arr();
return default;
}, 0, "", true);
{
double i_1919 = 0;
i_1919 = 0D;
while (true) {
if (!((i_1919 <= 60D))) break;
double x_1921 = 0;
double z_1922 = 0;
x_1921 = ((-54D) + (i_1919 * 1.8));
z_1922 = ((z0_1906 + (1.6 * FdLibm.Sin(((x_1921 * 0.06) + ph_1907)))) + (0.7 * FdLibm.Sin(((x_1921 * 0.17) + (2D * ph_1907)))));
InvokeC(knots_1896, "forEach", ref _mc1940[127], Fn((V _arrowThis1936, int _argc1923, V _a1925, V _a1926, V _a1927, V _a1928, V[] _rest1924) => {
double d_1937 = 0;
double f_1938 = 0;
V kx_1931 = default;
V kz_1933 = default;
V a_1935 = default;
{ V _t1929 = ListOf(_a1925);
{ V _t1930 = GetIdx(_t1929, 0D);
kx_1931 = _t1930; }
{ V _t1932 = GetIdx(_t1929, 1D);
kz_1933 = _t1932; }
{ V _t1934 = GetIdx(_t1929, 2D);
a_1935 = _t1934; }
}
d_1937 = (z_1922 - ToNum(kz_1933));
f_1938 = FdLibm.Exp(((-((x_1921 - ToNum(kx_1931)) * (x_1921 - ToNum(kx_1931)))) / (30D * ToNum(a_1935))));
if ((System.Math.Abs(d_1937) < 7D)) {
z_1922 = (z_1922 + (((Sign(ToNum((((V)(d_1937)) is var _t1939 && Truthy(_t1939) ? _t1939 : ((V)(1D))))) * f_1938) * (7D - System.Math.Abs(d_1937))) * 0.6));
}
return default;
}, 1, "", true));
if (Truthy(Call(pin_1824, V.Undef, IN_1889, ((V)(x_1921)), ((V)(z_1922))))) {
PushC(cur_1909, ref _mc1940[128], Arr(((V)(x_1921)), ((V)(YT_1822)), ((V)(z_1922))));
} else {
Call(fl_1910, V.Undef);
}
i_1919++;
}
}
Call(fl_1910, V.Undef);
return default;
}, 1, "", true));
InvokeC(knots_1896, "forEach", ref _mc1887[131], Fn((V _arrowThis1956, int _argc1941, V _a1943, V _a1944, V _a1945, V _a1946, V[] _rest1942) => {
MC[] _mc1974 = _mc;
V x_1949 = default;
V z_1951 = default;
V a_1953 = default;
V b_1955 = default;
{ V _t1947 = ListOf(_a1943);
{ V _t1948 = GetIdx(_t1947, 0D);
x_1949 = _t1948; }
{ V _t1950 = GetIdx(_t1947, 1D);
z_1951 = _t1950; }
{ V _t1952 = GetIdx(_t1947, 2D);
a_1953 = _t1952; }
{ V _t1954 = GetIdx(_t1947, 3D);
b_1955 = _t1954; }
}
Call(spot_46, V.Undef, KN_1892, Arr(x_1949, ((V)(YT_1822)), z_1951), Y3_40, a_1953, b_1955, ((V)(0.1)), ((V)(12D)));
InvokeC(Arr(((V)(1.7)), ((V)(2.5)), ((V)(3.4))), "forEach", ref _mc1974[130], Fn((V _arrowThis1964, int _argc1957, V k_1963, V _a1960, V _a1961, V _a1962, V[] _rest1958) => {
MC[] _mc1973 = _mc;
return InvokeC(KR_1893, "line", ref _mc1973[129], Call(wv_43, V.Undef, ((V)(22D)), FnTup((V _arrowThis1972, int _argc1965, V t_1971, V _a1968, V _a1969, V _a1970, V[] _rest1966) => {
return new Tup(Add(x_1949, ((V)(((FdLibm.Cos(((ToNum(t_1971) * 2D) * PI_17)) * ToNum(a_1953)) * ToNum(k_1963))))), ((V)(YT_1822)), Add(z_1951, ((V)((((FdLibm.Sin(((ToNum(t_1971) * 2D) * PI_17)) * ToNum(b_1955)) * ToNum(k_1963)) * 1.25)))));
}, 1, "", true)), Y3_40, ((V)(0.22)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(CK_1894, "line", ref _mc1887[132], Arr(Arr(((V)((-12D))), ((V)(YT_1822)), ((V)(23.6))), Arr(((V)((-12.6))), ((V)(YT_1822)), ((V)(20D))), Arr(((V)((-11.4))), ((V)(YT_1822)), ((V)(14D))), Arr(((V)((-12.2))), ((V)(YT_1822)), ((V)(9.6))), Arr(((V)((-11.6))), ((V)(YT_1822)), ((V)(6.6))), Arr(((V)((-12.6))), ((V)(YT_1822)), ((V)(3.4))), Arr(((V)((-13.6))), ((V)(YT_1822)), ((V)((-1.6)))), Arr(((V)((-14.2))), ((V)(YT_1822)), ((V)((-5D))))), Y3_40, ((V)(0.6)), ((V)(1D)));
InvokeC(SH_1895, "poly", ref _mc1887[133], Arr(Arr(((V)((-40D))), ((V)(YT_1822)), ((V)(18D))), Arr(((V)((-30D))), ((V)(YT_1822)), ((V)(18D))), Arr(((V)((-14D))), ((V)(YT_1822)), ((V)((-16D)))), Arr(((V)((-24D))), ((V)(YT_1822)), ((V)((-16D))))), Y3_40);
BT_1897 = InvokeC(o_1814, "filter", ref _mc1887[134], Fn((V _arrowThis1982, int _argc1975, V S_1981, V _a1978, V _a1979, V _a1980, V[] _rest1976) => {
IC[] _ic1983 = _ic;
return ((SEq(GetC(S_1981, "par", ref _ic1983[55]), HW_1826) && SEqS(GetC(S_1981, "col", ref _ic1983[56]), "#2e1a0c")) ? V.True : V.False);
}, 1, "", true));
InvokeC(BT_1897, "forEach", ref _mc1887[137], Fn((V _arrowThis1991, int _argc1984, V S_1990, V _a1987, V _a1988, V _a1989, V[] _rest1985) => {
MC[] _mc1992 = _mc;
return InvokeC(o_1814, "splice", ref _mc1992[136], InvokeC(o_1814, "indexOf", ref _mc1992[135], S_1990), ((V)(1D)));
}, 1, "", true));
Call(on_1815, V.Undef, HW_1826, Arr(G1_1890, G2_1891, KR_1893, KN_1892, SH_1895, CK_1894));
InvokeC(BT_1897, "forEach", ref _mc1887[139], Fn((V _arrowThis2000, int _argc1993, V S_1999, V _a1996, V _a1997, V _a1998, V[] _rest1994) => {
MC[] _mc2001 = _mc;
return PushC(o_1814, ref _mc2001[138], S_1999);
}, 1, "", true));
}
if (Truthy(SW_1825)) {
V SR_2002 = default;
V SL_2003 = default;
V BKk_2004 = default;
V close_2005 = default;
SR_2002 = Call(dec_44, V.Undef, ((V)("#b8844e")), Lit(ref _sh[96], _ln[96], ((V)(0.6))));
SL_2003 = Call(dec_44, V.Undef, ((V)("#f2d4a4")), Lit(ref _sh[97], _ln[97], ((V)(0.6))));
BKk_2004 = Call(dec_44, V.Undef, ((V)("#4a2e18")), Lit(ref _sh[98], _ln[98], ((V)(0.7))));
close_2005 = Fn((V _arrowThis2013, int _argc2006, V P_2012, V _a2009, V _a2010, V _a2011, V[] _rest2007) => {
MC[] _mc2014 = _mc;
return InvokeC(P_2012, "concat", ref _mc2014[140], Arr(GetI(P_2012, 0)));
}, 1, "", true);
InvokeC(SR_2002, "line", ref _mc1887[142], InvokeC(Call(close_2005, V.Undef, Call(outl_1823, V.Undef, ((V)(56D)), ((V)(26.3)), ((V)(1.2)))), "map", ref _mc1887[141], FnTup((V _arrowThis2026, int _argc2015, V _a2017, V _a2018, V _a2019, V _a2020, V[] _rest2016) => {
V x_2023 = default;
V z_2025 = default;
{ V _t2021 = ListOf(_a2017);
{ V _t2022 = GetIdx(_t2021, 0D);
x_2023 = _t2022; }
{ V _t2024 = GetIdx(_t2021, 1D);
z_2025 = _t2024; }
}
return new Tup(x_2023, ((V)((TY_1821 + 3D))), z_2025);
}, 1, "", true)), Y3_40, ((V)(0.3)));
InvokeC(SL_2003, "line", ref _mc1887[144], InvokeC(Call(close_2005, V.Undef, Call(outl_1823, V.Undef, ((V)(56.6)), ((V)(27.3)), ((V)(1.1)))), "map", ref _mc1887[143], FnTup((V _arrowThis2038, int _argc2027, V _a2029, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
V x_2035 = default;
V z_2037 = default;
{ V _t2033 = ListOf(_a2029);
{ V _t2034 = GetIdx(_t2033, 0D);
x_2035 = _t2034; }
{ V _t2036 = GetIdx(_t2033, 1D);
z_2037 = _t2036; }
}
return new Tup(x_2035, ((V)((TY_1821 + 3D))), z_2037);
}, 1, "", true)), Y3_40, ((V)(0.22)));
InvokeC(Call(outl_1823, V.Undef, ((V)(56.7)), ((V)(27.4)), ((V)(1.1))), "forEach", ref _mc1887[145], Fn((V _arrowThis2051, int _argc2039, V _a2041, V i_2045, V _a2043, V _a2044, V[] _rest2040) => {
V x_2048 = default;
V z_2050 = default;
{ V _t2046 = ListOf(_a2041);
{ V _t2047 = GetIdx(_t2046, 0D);
x_2048 = _t2047; }
{ V _t2049 = GetIdx(_t2046, 1D);
z_2050 = _t2049; }
}
if (((ToNum(i_2045) % 3D) == 0D)) {
Call(spot_46, V.Undef, BKk_2004, Arr(x_2048, ((V)((TY_1821 + 3D))), z_2050), Y3_40, ((V)((0.6 + (ToNum(Call(R_1816, V.Undef)) * 0.6)))), ((V)(0.3)), ((V)((FdLibm.Atan2(ToNum(z_2050), ToNum(x_2048)) + (PI_17 / 2D)))), ((V)(6D)));
}
return default;
}, 2, "", true));
Call(on_1815, V.Undef, SW_1825, Arr(SR_2002, SL_2003, BKk_2004));
}
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _mc1887[149], Fn((V _arrowThis2059, int _argc2052, V x_2058, V _a2055, V _a2056, V _a2057, V[] _rest2053) => {
MC[] _mc2071 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2071[148], Fn((V _arrowThis2067, int _argc2060, V sz_2066, V _a2063, V _a2064, V _a2065, V[] _rest2061) => {
MC[] _mc2070 = _mc;
V L_2068 = default;
V HL_2069 = default;
L_2068 = Call(at_49, V.Undef, o_1814, Arr(x_2058, ((V)(12D)), ((V)((ToNum(sz_2066) * 20D)))), ST_1820);
if (!(Truthy(L_2068))) {
return default;
}
HL_2069 = Call(dec_44, V.Undef, ((V)("#5a5c62")), Lit(ref _sh[99], _ln[99], ((V)(0.85))));
InvokeC(InvokeC(HL_2069, "line", ref _mc2070[146], Arr(Arr(((V)((ToNum(x_2058) - 0.8))), ((V)(3D)), ((V)(((ToNum(sz_2066) * 20D) + 1.5)))), Arr(((V)((ToNum(x_2058) - 0.8))), ((V)((TY_1821 - 3D))), ((V)(((ToNum(sz_2066) * 20D) + 1.5))))), Z3_41, ((V)(0.3))), "line", ref _mc2070[147], Arr(Arr(Add(x_2058, ((V)(1.5))), ((V)(3D)), ((V)(((ToNum(sz_2066) * 20D) - 0.8)))), Arr(Add(x_2058, ((V)(1.5))), ((V)((TY_1821 - 3D))), ((V)(((ToNum(sz_2066) * 20D) - 0.8))))), X3_39, ((V)(0.25)));
Call(on_1815, V.Undef, L_2068, Arr(HL_2069));
return default;
}, 1, "", true));
}, 1, "", true));
BW_1827 = Call(at_49, V.Undef, o_1814, Arr(((V)(33D)), ((V)((TY_1821 + 6D))), ((V)((-4D)))), ((V)("#8a5a34")));
if (Truthy(BW_1827)) {
V L1_2072 = default;
V L2_2073 = default;
L1_2072 = Call(dec_44, V.Undef, ((V)("#a87448")), Lit(ref _sh[100], _ln[100], ((V)(0.7))));
L2_2073 = Call(dec_44, V.Undef, ((V)("#5e3a1e")), Lit(ref _sh[101], _ln[101], ((V)(0.6))));
Call(ringC_52, V.Undef, L1_2072, ((V)(26D)), ((V)((-4D))), ((V)(8.5)), ((V)((TY_1821 + 6.2))), ((V)(0.35)), ((V)(36D)));
Call(ringC_52, V.Undef, L2_2073, ((V)(26D)), ((V)((-4D))), ((V)(8.95)), ((V)((TY_1821 + 7.6))), ((V)(0.3)), ((V)(36D)));
Call(ringC_52, V.Undef, L1_2072, ((V)(26D)), ((V)((-4D))), ((V)(7.4)), ((V)((TY_1821 + 5D))), ((V)(0.25)), ((V)(36D)));
Call(on_1815, V.Undef, BW_1827, Arr(L2_2073, L1_2072));
}
InvokeC(Arr(Arr(((V)("#5f9a4a")), ((V)(23D)), ((V)((-5D)))), Arr(((V)("#7fb25a")), ((V)(26D)), ((V)((-2.4)))), Arr(((V)("#4f8a3e")), ((V)(29D)), ((V)((-5D))))), "forEach", ref _mc1887[150], Fn((V _arrowThis2087, int _argc2074, V _a2076, V _a2077, V _a2078, V _a2079, V[] _rest2075) => {
V M_2088 = default;
V c_2089 = default;
V D1_2090 = default;
V D2_2091 = default;
V col_2082 = default;
V x_2084 = default;
V z_2086 = default;
{ V _t2080 = ListOf(_a2076);
{ V _t2081 = GetIdx(_t2080, 0D);
col_2082 = _t2081; }
{ V _t2083 = GetIdx(_t2080, 1D);
x_2084 = _t2083; }
{ V _t2085 = GetIdx(_t2080, 2D);
z_2086 = _t2085; }
}
M_2088 = Call(at_49, V.Undef, o_1814, Arr(x_2084, ((V)((TY_1821 + 10.4))), z_2086), col_2082);
if (!(Truthy(M_2088))) {
return default;
}
c_2089 = Arr(x_2084, ((V)((TY_1821 + 10.4))), z_2086);
D1_2090 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_2082, ((V)(0.7))), Lit(ref _sh[102], _ln[102], ((V)(0.7))));
D2_2091 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_2082, ((V)(1.3))), Lit(ref _sh[103], _ln[103], ((V)(0.7))));
Call(rep_28, V.Undef, ((V)(22D)), Fn((V _arrowThis2099, int _argc2092, V j_2098, V _a2095, V _a2096, V _a2097, V[] _rest2093) => {
double a_2100 = 0;
double b_2101 = 0;
V n_2102 = default;
a_2100 = ((ToNum(Call(R_1816, V.Undef)) * 2D) * PI_17);
b_2101 = ((ToNum(Call(R_1816, V.Undef)) - 0.2) * 1.3);
n_2102 = Arr(((V)((FdLibm.Cos(a_2100) * FdLibm.Cos(b_2101)))), ((V)(FdLibm.Sin(b_2101))), ((V)((FdLibm.Sin(a_2100) * FdLibm.Cos(b_2101)))));
Call(spot_46, V.Undef, (NumTruthy((ToNum(j_2098) % 2D)) ? D1_2090 : D2_2091), Call(add_34, V.Undef, c_2089, Call(mul_36, V.Undef, n_2102, ((V)(3.02)))), n_2102, ((V)(0.3)), ((V)(0.3)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
Call(on_1815, V.Undef, M_2088, Arr(D1_2090, D2_2091));
return default;
}, 1, "", true));
CF_1828 = Call(at_49, V.Undef, o_1814, Arr(((V)((-30D))), ((V)((TY_1821 + 9.85))), ((V)((-6D)))), ((V)("#5a3418")));
CU_1829 = Call(at_49, V.Undef, o_1814, Arr(((V)((-27.5))), ((V)((TY_1821 + 6D))), ((V)((-6D)))), ((V)("#f2efe8")));
if (Truthy(CF_1828)) {
V LA_2103 = default;
LA_2103 = Call(dec_44, V.Undef, ((V)("#e8d2b0")));
InvokeC(LA_2103, "poly", ref _mc1887[151], Arr(Arr(((V)((-30D))), ((V)((TY_1821 + 10D))), ((V)((-4.6)))), Arr(((V)((-31.3))), ((V)((TY_1821 + 10D))), ((V)((-6D)))), Arr(((V)((-31.2))), ((V)((TY_1821 + 10D))), ((V)((-7D)))), Arr(((V)((-30.5))), ((V)((TY_1821 + 10D))), ((V)((-7.4)))), Arr(((V)((-30D))), ((V)((TY_1821 + 10D))), ((V)((-6.8)))), Arr(((V)((-29.5))), ((V)((TY_1821 + 10D))), ((V)((-7.4)))), Arr(((V)((-28.8))), ((V)((TY_1821 + 10D))), ((V)((-7D)))), Arr(((V)((-28.7))), ((V)((TY_1821 + 10D))), ((V)((-6D))))), Y3_40);
Call(on_1815, V.Undef, CF_1828, Arr(LA_2103));
}
if (Truthy(CU_1829)) {
Call(on_1815, V.Undef, CU_1829, Call(pipe_23, V.Undef, Arr(Arr(((V)((-27.1))), ((V)((TY_1821 + 8.4))), ((V)((-6D)))), Arr(((V)((-25.2))), ((V)((TY_1821 + 8D))), ((V)((-6D)))), Arr(((V)((-25.2))), ((V)((TY_1821 + 5.8))), ((V)((-6D)))), Arr(((V)((-27.1))), ((V)((TY_1821 + 5.4))), ((V)((-6D))))), ((V)(0.5)), ((V)("#f2efe8")), Lit(ref _sh[104], _ln[104], ((V)("cer")), ((V)(5D)))));
}
if (Truthy(HW_1826)) {
V BKs_2104 = default;
V T_2105 = default;
Call(on_1815, V.Undef, HW_1826, Arr(Call(rod_22, V.Undef, Arr(((V)((-24D))), ((V)((YT_1822 + 0.3))), ((V)((-2.6)))), Arr(((V)((-20D))), ((V)((YT_1822 + 0.3))), ((V)(1.8))), ((V)(0.25)), CH_19, Call(M__24, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(5D))))), Call(ball_13, V.Undef, ((V)((-24.6))), ((V)(YT_1822)), ((V)((-3.4))), ((V)(1D)), CH_19, Lit(ref _sh[106], _ln[106], ((V)(0.7)), ((V)(0.3)), ((V)(3D)), ((V)(8D)), ((V)("metal")), ((V)(0.8))))));
BKs_2104 = Call(book_33, V.Undef, ((V)((-4D))), ((V)(YT_1822)), ((V)((-12D))), ((V)(18D)), ((V)(2.4)), ((V)(13D)), ((V)("#3f6a5a")), ((V)(0.25)));
SetC(GetI(BKs_2104, 0), "par", HW_1826, ref _ic2106[57]);
InvokeC(o_1814, "push", ref _mc1887[152], GetI(BKs_2104, 0), GetI(BKs_2104, 1));
T_2105 = Call(dec_44, V.Undef, ((V)("#e2b14a")), Lit(ref _sh[107], _ln[107], ((V)(0.9))));
InvokeC(T_2105, "poly", ref _mc1887[153], Call(rrect_47, V.Undef, ((V)((-4D))), ((V)((YT_1822 + 2.4))), ((V)((-12D))), ((V)(10D)), ((V)(1D)), ((V)(0.25)), ((V)(0D)), ((V)(2D))), Y3_40);
Call(Call(glue_31, V.Undef, o_1814), V.Undef, GetI(BKs_2104, 0), Arr(T_2105));
}
return default;
}, 3, "", true), Lit(ref _sh[108], _ln[108], V.Undef)), ref _ic58[58]);
SetC(N_16, "drum24", Call(ext_50, V.Undef, ((V)("drum22")), Fn((V _arrowThis2116, int _argc2107, V o_2113, V on_2114, V R_2115, V _a2112, V[] _rest2108) => {
MC[] _mc2243 = _mc;
V TV_2117 = default;
V BZ_2118 = default;
V T_2119 = default;
V B_2120 = default;
V BW_2121 = default;
V BK_2122 = default;
TV_2117 = ((V)("#eadcc2"));
BZ_2118 = ((V)("#4e3e32"));
T_2119 = Call(at_49, V.Undef, o_2113, Arr(((V)(16D)), ((V)(15D)), ((V)((-6D)))), TV_2117);
if (Truthy(T_2119)) {
double cx_2123 = 0;
double cz_2124 = 0;
double r_2125 = 0;
V P_2126 = default;
V S1_2127 = default;
V S2_2128 = default;
V PO_2129 = default;
V TVn_2130 = default;
V BV_2131 = default;
cx_2123 = (-12D);
cz_2124 = (-6D);
r_2125 = 30.02;
P_2126 = FnTup((V _arrowThis2140, int _argc2132, V a_2138, V y_2139, V _a2136, V _a2137, V[] _rest2133) => {
return new Tup(((V)((cx_2123 + (FdLibm.Cos(ToNum(a_2138)) * r_2125)))), y_2139, ((V)((cz_2124 + (FdLibm.Sin(ToNum(a_2138)) * r_2125)))));
}, 2, "", true);
S1_2127 = Call(dec_44, V.Undef, ((V)("#c2aa80")), Lit(ref _sh[109], _ln[109], ((V)(0.6))));
S2_2128 = Call(dec_44, V.Undef, ((V)("#fbf3e4")), Lit(ref _sh[110], _ln[110], ((V)(0.65))));
PO_2129 = Call(dec_44, V.Undef, ((V)("#a89070")), Lit(ref _sh[111], _ln[111], ((V)(0.75))));
Call(rep_28, V.Undef, ((V)(13D)), Fn((V _arrowThis2148, int _argc2141, V k_2147, V _a2144, V _a2145, V _a2146, V[] _rest2142) => {
MC[] _mc2173 = _mc;
double y0_2149 = 0;
double ph_2150 = 0;
V D_2151 = default;
double w_2152 = 0;
double a_2153 = 0;
double end_2154 = 0;
y0_2149 = ((1.8 + (ToNum(k_2147) * 2.15)) + ((ToNum(Call(R_2115, V.Undef)) - 0.5) * 0.6));
ph_2150 = (ToNum(Call(R_2115, V.Undef)) * 6D);
D_2151 = (((ToNum(k_2147) % 3D) == 1D) ? S2_2128 : S1_2127);
w_2152 = (((ToNum(k_2147) % 3D) == 1D) ? 0.32 : (0.2 + (ToNum(Call(R_2115, V.Undef)) * 0.22)));
a_2153 = ((ToNum(Call(R_2115, V.Undef)) * 2D) * PI_17);
end_2154 = (a_2153 + (2D * PI_17));
while ((a_2153 < (end_2154 - 0.3))) {
double len_2155 = 0;
V A_2156 = default;
len_2155 = Min((end_2154 - a_2153), (0.5 + (ToNum(Call(R_2115, V.Undef)) * 1.6)));
A_2156 = Call(wv_43, V.Undef, ((V)(Max(3D, System.Math.Ceiling((len_2155 * 10D))))), Fn((V _arrowThis2164, int _argc2157, V t_2163, V _a2160, V _a2161, V _a2162, V[] _rest2158) => {
return ((V)((a_2153 + (len_2155 * ToNum(t_2163)))));
}, 1, "", true));
InvokeC(D_2151, "line", ref _mc2173[156], InvokeC(A_2156, "map", ref _mc2173[154], FnTup((V _arrowThis2172, int _argc2165, V q_2171, V _a2168, V _a2169, V _a2170, V[] _rest2166) => {
return CallT(P_2126, V.Undef, q_2171, ((V)(((y0_2149 + (0.35 * FdLibm.Sin(((ToNum(q_2171) * 3D) + ph_2150)))) + (0.2 * FdLibm.Sin(((ToNum(q_2171) * 11D) + ph_2150)))))));
}, 1, "", true)), InvokeC(A_2156, "map", ref _mc2173[155], cN_42), ((V)(w_2152)), ((V)(1D)));
a_2153 = (a_2153 + ((len_2155 + 0.15) + (ToNum(Call(R_2115, V.Undef)) * 0.5)));
}
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(80D)), Fn((V _arrowThis2180, int _argc2174, V _a2176, V _a2177, V _a2178, V _a2179, V[] _rest2175) => {
double a_2181 = 0;
double y_2182 = 0;
a_2181 = ((ToNum(Call(R_2115, V.Undef)) * 2D) * PI_17);
y_2182 = (1D + (ToNum(Call(R_2115, V.Undef)) * 28D));
Call(spot_46, V.Undef, PO_2129, Call(P_2126, V.Undef, ((V)(a_2181)), ((V)(y_2182))), Call(cN_42, V.Undef, ((V)(a_2181))), ((V)((0.25 + (ToNum(Call(R_2115, V.Undef)) * 0.7)))), ((V)((0.12 + (ToNum(Call(R_2115, V.Undef)) * 0.18)))), ((V)(0D)), ((V)(6D)));
return default;
}, 0, "", true));
TVn_2130 = Call(dec_44, V.Undef, ((V)("#cdb894")), Lit(ref _sh[112], _ln[112], ((V)(0.55))));
BV_2131 = Call(dec_44, V.Undef, ((V)("#fff8ec")), Lit(ref _sh[113], _ln[113], ((V)(0.7))));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2190, int _argc2183, V k_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
MC[] _mc2210 = _mc;
double z0_2191 = 0;
double ph_2192 = 0;
V L_2193 = default;
z0_2191 = (((-26D) + (ToNum(k_2189) * 9D)) + (ToNum(Call(R_2115, V.Undef)) * 3D));
ph_2192 = (ToNum(Call(R_2115, V.Undef)) * 6D);
L_2193 = InvokeC(Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis2209, int _argc2202, V t_2208, V _a2205, V _a2206, V _a2207, V[] _rest2203) => {
return new Tup(((V)(((cx_2123 - 28D) + (56D * ToNum(t_2208))))), ((V)(30D)), ((V)(((cz_2124 + z0_2191) + (1.6 * FdLibm.Sin(((ToNum(t_2208) * 6D) + ph_2192)))))));
}, 1, "", true)), "filter", ref _mc2210[157], Fn((V _arrowThis2201, int _argc2194, V p_2200, V _a2197, V _a2198, V _a2199, V[] _rest2195) => {
return ((Hypot((ToNum(GetI(p_2200, 0)) - cx_2123), (ToNum(GetI(p_2200, 2)) - cz_2124)) < 28.5) ? V.True : V.False);
}, 1, "", true));
if (GtN(GetLen(L_2193), 1D)) {
InvokeC(TVn_2130, "line", ref _mc2210[158], L_2193, Y3_40, ((V)(0.3)), ((V)(1D)));
}
return default;
}, 1, "", true));
Call(ringY_51, V.Undef, BV_2131, ((V)(cx_2123)), ((V)(cz_2124)), ((V)(29.4)), ((V)(30D)), ((V)(0.5)), ((V)(56D)));
Call(on_2114, V.Undef, T_2119, Arr(S1_2127, S2_2128, PO_2129, TVn_2130, BV_2131));
}
B_2120 = Call(at_49, V.Undef, o_2113, Arr(((V)(48D)), ((V)(10D)), ((V)(16D))), BZ_2118);
if (Truthy(B_2120)) {
V BL_2211 = default;
V BD_2212 = default;
V TR_2213 = default;
BL_2211 = Call(dec_44, V.Undef, ((V)("#6e5a48")), Lit(ref _sh[114], _ln[114], ((V)(0.5))));
BD_2212 = Call(dec_44, V.Undef, ((V)("#2e241e")), Lit(ref _sh[115], _ln[115], ((V)(0.35))));
TR_2213 = Call(dec_44, V.Undef, ((V)("#7a6654")), Lit(ref _sh[116], _ln[116], ((V)(0.45))));
Call(rep_28, V.Undef, ((V)(80D)), Fn((V _arrowThis2221, int _argc2214, V i_2220, V _a2217, V _a2218, V _a2219, V[] _rest2215) => {
MC[] _mc2225 = _mc;
double a_2222 = 0;
double y0_2223 = 0;
double y1_2224 = 0;
a_2222 = ((((ToNum(i_2220) / 80D) * 2D) * PI_17) + (ToNum(Call(R_2115, V.Undef)) * 0.03));
y0_2223 = (0.4 + (ToNum(Call(R_2115, V.Undef)) * 3D));
y1_2224 = (19.8 - (ToNum(Call(R_2115, V.Undef)) * 4D));
InvokeC(BL_2211, "line", ref _mc2225[159], Arr(Arr(((V)((32D + (FdLibm.Cos(a_2222) * 17.02)))), ((V)(y0_2223)), ((V)((16D + (FdLibm.Sin(a_2222) * 17.02))))), Arr(((V)((32D + (FdLibm.Cos(a_2222) * 17.02)))), ((V)(y1_2224)), ((V)((16D + (FdLibm.Sin(a_2222) * 17.02)))))), Call(cN_42, V.Undef, ((V)(a_2222))), ((V)((0.14 + (ToNum(Call(R_2115, V.Undef)) * 0.12)))));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis2232, int _argc2226, V _a2228, V _a2229, V _a2230, V _a2231, V[] _rest2227) => {
double a_2233 = 0;
double y_2234 = 0;
a_2233 = ((ToNum(Call(R_2115, V.Undef)) * 2D) * PI_17);
y_2234 = (2D + (ToNum(Call(R_2115, V.Undef)) * 16D));
Call(spot_46, V.Undef, BD_2212, Arr(((V)((32D + (FdLibm.Cos(a_2233) * 17.03)))), ((V)(y_2234)), ((V)((16D + (FdLibm.Sin(a_2233) * 17.03))))), Call(cN_42, V.Undef, ((V)(a_2233))), ((V)((1.2 + (ToNum(Call(R_2115, V.Undef)) * 2.4)))), ((V)((0.8 + (ToNum(Call(R_2115, V.Undef)) * 1.6)))), ((V)(0D)));
return default;
}, 0, "", true));
InvokeC(Arr(((V)(8D)), ((V)(9.6)), ((V)(11.2)), ((V)(12.8)), ((V)(14.4)), ((V)(15.8))), "forEach", ref _mc2243[160], Fn((V _arrowThis2242, int _argc2235, V rr_2241, V _a2238, V _a2239, V _a2240, V[] _rest2236) => {
return Call(ringY_51, V.Undef, TR_2213, ((V)(32D)), ((V)(16D)), rr_2241, ((V)(21D)), ((V)(0.18)), ((V)(40D)));
}, 1, "", true));
Call(on_2114, V.Undef, B_2120, Arr(BL_2211, BD_2212, TR_2213));
}
BW_2121 = Call(at_49, V.Undef, o_2113, Arr(((V)((32D + 6D))), ((V)(23D)), ((V)(16D))), ((V)("#f2efe8")));
if (Truthy(BW_2121)) {
Call(on_2114, V.Undef, BW_2121, Arr(Call(ball_13, V.Undef, ((V)(30.4)), ((V)(25D)), ((V)(15.2)), ((V)(2D)), ((V)("#6b6e70")), Lit(ref _sh[117], _ln[117], ((V)(0.5)), ((V)(4D)), ((V)(10D)))), Call(ball_13, V.Undef, ((V)(33.6)), ((V)(25D)), ((V)(17.4)), ((V)(1.6)), ((V)("#a29484")), Lit(ref _sh[118], _ln[118], ((V)(0.5)), ((V)(4D)), ((V)(10D)))), Call(ball_13, V.Undef, ((V)(33.8)), ((V)(25D)), ((V)(13.4)), ((V)(1.3)), ((V)("#3e4144")), Lit(ref _sh[119], _ln[119], ((V)(0.55)), ((V)(4D)), ((V)(10D))))));
}
BK_2122 = Call(at_49, V.Undef, o_2113, Arr(((V)((-28D))), ((V)(31.3)), ((V)(4D))), ((V)("#2f4f5a")));
if (Truthy(BK_2122)) {
V E_2244 = default;
E_2244 = Call(dec_44, V.Undef, ((V)("#e2b14a")), Lit(ref _sh[120], _ln[120], ((V)(0.9))));
InvokeC(InvokeC(E_2244, "poly", ref _mc2243[161], Call(rrect_47, V.Undef, ((V)((-28D))), ((V)(32.6)), ((V)(4D)), ((V)(12D)), ((V)(1D)), ((V)(0.2)), ((V)(0D)), ((V)((-3D)))), Y3_40), "poly", ref _mc2243[162], Call(rrect_47, V.Undef, ((V)((-28D))), ((V)(32.6)), ((V)(4D)), ((V)(7D)), ((V)(0.6)), ((V)(0.2)), ((V)(0D)), ((V)((-1.2)))), Y3_40);
Call(on_2114, V.Undef, BK_2122, Arr(E_2244));
}
return default;
}, 3, "", true)), ref _ic58[59]);
SetC(N_16, "crate24", Call(ext_50, V.Undef, ((V)("crate22")), Fn((V _arrowThis2254, int _argc2245, V o_2251, V on_2252, V R_2253, V _a2250, V[] _rest2246) => {
MC[] _mc2318 = _mc;
V RED_2255 = default;
double W_2256 = 0;
double H_2257 = 0;
double Dp_2258 = 0;
double zf_2259 = 0;
double xf_2260 = 0;
V C_2261 = default;
V CU_2262 = default;
V PH_2263 = default;
V CB_2264 = default;
RED_2255 = ((V)("#d9363b"));
W_2256 = 34D;
H_2257 = 30D;
Dp_2258 = 30D;
zf_2259 = (Dp_2258 / 2D);
xf_2260 = (W_2256 / 2D);
C_2261 = Call(at_49, V.Undef, o_2251, Arr(((V)(0D)), ((V)(15D)), ((V)(0D))), RED_2255);
if (Truthy(C_2261)) {
V LT_2265 = default;
V DK_2266 = default;
V SC_2267 = default;
V XZ_2268 = default;
V LB_2269 = default;
V LC_2270 = default;
LT_2265 = Call(dec_44, V.Undef, ((V)("#f2777a")), Lit(ref _sh[121], _ln[121], ((V)(0.9))));
DK_2266 = Call(dec_44, V.Undef, ((V)("#6e1216")), Lit(ref _sh[122], _ln[122], ((V)(0.6))));
SC_2267 = Call(dec_44, V.Undef, ((V)("#f6e6e0")), Lit(ref _sh[123], _ln[123], ((V)(0.35))));
XZ_2268 = Call(mul_36, V.Undef, X3_39, ((V)(1D)));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis2278, int _argc2271, V i_2277, V _a2274, V _a2275, V _a2276, V[] _rest2272) => {
return Call(rep_28, V.Undef, ((V)(2D)), Fn((V _arrowThis2286, int _argc2279, V j_2285, V _a2282, V _a2283, V _a2284, V[] _rest2280) => {
MC[] _mc2289 = _mc;
double x_2287 = 0;
double y_2288 = 0;
x_2287 = ((-10D) + (ToNum(i_2277) * 10D));
y_2288 = (6D + (ToNum(j_2285) * 10D));
InvokeC(LT_2265, "line", ref _mc2289[163], Arr(Arr(((V)((x_2287 - 3D))), ((V)((y_2288 + 0.25))), ((V)((zf_2259 + 0.25)))), Arr(((V)((x_2287 + 3D))), ((V)((y_2288 + 0.25))), ((V)((zf_2259 + 0.25))))), Z3_41, ((V)(0.5)));
InvokeC(InvokeC(DK_2266, "line", ref _mc2289[164], Arr(Arr(((V)((x_2287 - 3D))), ((V)((y_2288 + 6.75))), ((V)((zf_2259 + 0.25)))), Arr(((V)((x_2287 + 3D))), ((V)((y_2288 + 6.75))), ((V)((zf_2259 + 0.25))))), Z3_41, ((V)(0.5))), "line", ref _mc2289[165], Arr(Arr(((V)((x_2287 - 3.25))), ((V)((y_2288 + 1D))), ((V)((zf_2259 + 0.25)))), Arr(((V)((x_2287 - 3.25))), ((V)((y_2288 + 6.5))), ((V)((zf_2259 + 0.25))))), Z3_41, ((V)(0.4)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis2297, int _argc2290, V i_2296, V _a2293, V _a2294, V _a2295, V[] _rest2291) => {
return Call(rep_28, V.Undef, ((V)(2D)), Fn((V _arrowThis2305, int _argc2298, V j_2304, V _a2301, V _a2302, V _a2303, V[] _rest2299) => {
MC[] _mc2308 = _mc;
double z_2306 = 0;
double y_2307 = 0;
z_2306 = ((-9D) + (ToNum(i_2296) * 9D));
y_2307 = (6D + (ToNum(j_2304) * 10D));
InvokeC(LT_2265, "line", ref _mc2308[166], Arr(Arr(((V)((xf_2260 + 0.25))), ((V)((y_2307 + 0.25))), ((V)((z_2306 - 2.7)))), Arr(((V)((xf_2260 + 0.25))), ((V)((y_2307 + 0.25))), ((V)((z_2306 + 2.7))))), XZ_2268, ((V)(0.5)));
InvokeC(DK_2266, "line", ref _mc2308[167], Arr(Arr(((V)((xf_2260 + 0.25))), ((V)((y_2307 + 6.75))), ((V)((z_2306 - 2.7)))), Arr(((V)((xf_2260 + 0.25))), ((V)((y_2307 + 6.75))), ((V)((z_2306 + 2.7))))), XZ_2268, ((V)(0.5)));
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _mc2318[172], Fn((V _arrowThis2316, int _argc2309, V s_2315, V _a2312, V _a2313, V _a2314, V[] _rest2310) => {
MC[] _mc2317 = _mc;
InvokeC(LT_2265, "line", ref _mc2317[168], Arr(Arr(((V)((ToNum(s_2315) * (xf_2260 - 2.2)))), ((V)(1.5)), ((V)(zf_2259))), Arr(((V)((ToNum(s_2315) * (xf_2260 - 2.2)))), ((V)((H_2257 - 2D))), ((V)(zf_2259)))), Z3_41, ((V)(0.5)));
InvokeC(DK_2266, "line", ref _mc2317[169], Arr(Arr(((V)((ToNum(s_2315) * (xf_2260 - 3.1)))), ((V)(1.5)), ((V)(zf_2259))), Arr(((V)((ToNum(s_2315) * (xf_2260 - 3.1)))), ((V)((H_2257 - 2D))), ((V)(zf_2259)))), Z3_41, ((V)(0.35)));
InvokeC(LT_2265, "line", ref _mc2317[170], Arr(Arr(((V)(xf_2260)), ((V)(1.5)), ((V)((ToNum(s_2315) * (zf_2259 - 2.2))))), Arr(((V)(xf_2260)), ((V)((H_2257 - 2D))), ((V)((ToNum(s_2315) * (zf_2259 - 2.2)))))), XZ_2268, ((V)(0.5)));
InvokeC(DK_2266, "line", ref _mc2317[171], Arr(Arr(((V)(xf_2260)), ((V)(1.5)), ((V)((ToNum(s_2315) * (zf_2259 - 3.1))))), Arr(((V)(xf_2260)), ((V)((H_2257 - 2D))), ((V)((ToNum(s_2315) * (zf_2259 - 3.1)))))), XZ_2268, ((V)(0.35)));
return default;
}, 1, "", true));
InvokeC(InvokeC(LT_2265, "line", ref _mc2318[173], Arr(Arr(((V)(((-xf_2260) + 2.4))), ((V)((H_2257 - 1.1))), ((V)(zf_2259))), Arr(((V)((xf_2260 - 2.4))), ((V)((H_2257 - 1.1))), ((V)(zf_2259)))), Z3_41, ((V)(0.5))), "line", ref _mc2318[174], Arr(Arr(((V)(xf_2260)), ((V)((H_2257 - 1.1))), ((V)(((-zf_2259) + 2.4)))), Arr(((V)(xf_2260)), ((V)((H_2257 - 1.1))), ((V)((zf_2259 - 2.4))))), XZ_2268, ((V)(0.5)));
InvokeC(InvokeC(InvokeC(DK_2266, "line", ref _mc2318[175], Arr(Arr(((V)(((-xf_2260) + 2.4))), ((V)((H_2257 - 2.2))), ((V)(zf_2259))), Arr(((V)((xf_2260 - 2.4))), ((V)((H_2257 - 2.2))), ((V)(zf_2259)))), Z3_41, ((V)(0.35))), "line", ref _mc2318[176], Arr(Arr(((V)(((-xf_2260) + 2.4))), ((V)(1.3)), ((V)(zf_2259))), Arr(((V)((xf_2260 - 2.4))), ((V)(1.3)), ((V)(zf_2259)))), Z3_41, ((V)(0.5))), "line", ref _mc2318[177], Arr(Arr(((V)(xf_2260)), ((V)(1.3)), ((V)(((-zf_2259) + 2.4)))), Arr(((V)(xf_2260)), ((V)(1.3)), ((V)((zf_2259 - 2.4))))), XZ_2268, ((V)(0.5)));
Call(rep_28, V.Undef, ((V)(10D)), Fn((V _arrowThis2325, int _argc2319, V _a2321, V _a2322, V _a2323, V _a2324, V[] _rest2320) => {
MC[] _mc2330 = _mc;
double x_2326 = 0;
double y_2327 = 0;
double a_2328 = 0;
double L_2329 = 0;
x_2326 = ((ToNum(Call(R_2253, V.Undef)) - 0.5) * 28D);
y_2327 = (2D + (ToNum(Call(R_2253, V.Undef)) * 26D));
a_2328 = ((ToNum(Call(R_2253, V.Undef)) - 0.5) * 0.8);
L_2329 = (1D + (ToNum(Call(R_2253, V.Undef)) * 3D));
InvokeC(SC_2267, "line", ref _mc2330[178], Arr(Arr(((V)(x_2326)), ((V)(y_2327)), ((V)((zf_2259 + 0.1)))), Arr(((V)((x_2326 + (FdLibm.Cos(a_2328) * L_2329)))), ((V)((y_2327 + (FdLibm.Sin(a_2328) * L_2329)))), ((V)((zf_2259 + 0.1))))), Z3_41, ((V)(0.2)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis2337, int _argc2331, V _a2333, V _a2334, V _a2335, V _a2336, V[] _rest2332) => {
MC[] _mc2342 = _mc;
double z_2338 = 0;
double y_2339 = 0;
double a_2340 = 0;
double L_2341 = 0;
z_2338 = ((ToNum(Call(R_2253, V.Undef)) - 0.5) * 26D);
y_2339 = (2D + (ToNum(Call(R_2253, V.Undef)) * 26D));
a_2340 = ((ToNum(Call(R_2253, V.Undef)) - 0.5) * 0.8);
L_2341 = (1D + (ToNum(Call(R_2253, V.Undef)) * 3D));
InvokeC(SC_2267, "line", ref _mc2342[179], Arr(Arr(((V)((xf_2260 + 0.1))), ((V)(y_2339)), ((V)(z_2338))), Arr(((V)((xf_2260 + 0.1))), ((V)((y_2339 + (FdLibm.Sin(a_2340) * L_2341)))), ((V)((z_2338 + (FdLibm.Cos(a_2340) * L_2341)))))), XZ_2268, ((V)(0.2)));
return default;
}, 0, "", true));
LB_2269 = Call(dec_44, V.Undef, ((V)("#f4f0e6")));
LC_2270 = Call(dec_44, V.Undef, ((V)("#2a2d34")));
InvokeC(LB_2269, "poly", ref _mc2318[180], Arr(Arr(((V)((xf_2260 + 0.3))), ((V)(13.3)), ((V)((-5D)))), Arr(((V)((xf_2260 + 0.3))), ((V)(13.3)), ((V)(5D))), Arr(((V)((xf_2260 + 0.3))), ((V)(15.7)), ((V)(5D))), Arr(((V)((xf_2260 + 0.3))), ((V)(15.7)), ((V)((-5D))))), XZ_2268);
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis2350, int _argc2343, V i_2349, V _a2346, V _a2347, V _a2348, V[] _rest2344) => {
MC[] _mc2351 = _mc;
return InvokeC(LC_2270, "line", ref _mc2351[181], Arr(Arr(((V)((xf_2260 + 0.3))), ((V)(13.7)), ((V)(((-1D) + (ToNum(i_2349) * 0.45))))), Arr(((V)((xf_2260 + 0.3))), ((V)(15.3)), ((V)(((-1D) + (ToNum(i_2349) * 0.45)))))), XZ_2268, ((V)((NumTruthy((ToNum(i_2349) % 3D)) ? 0.14 : 0.28))));
}, 1, "", true));
InvokeC(LC_2270, "line", ref _mc2318[182], Arr(Arr(((V)((xf_2260 + 0.3))), ((V)(14.5)), ((V)((-4.4)))), Arr(((V)((xf_2260 + 0.3))), ((V)(14.5)), ((V)((-2D))))), XZ_2268, ((V)(0.3)));
Call(on_2252, V.Undef, C_2261, Arr(LT_2265, DK_2266, SC_2267, LB_2269, LC_2270));
}
CU_2262 = Call(at_49, V.Undef, o_2251, Arr(((V)(9D)), ((V)((H_2257 + 5.6))), ((V)(4D))), ((V)("#fbf6ec")));
if (Truthy(CU_2262)) {
V YW_2352 = default;
V RD2_2353 = default;
V TX_2354 = default;
V rr_2355 = default;
YW_2352 = Call(dec_44, V.Undef, ((V)("#f2c230")));
RD2_2353 = Call(dec_44, V.Undef, ((V)("#e8402a")));
TX_2354 = Call(dec_44, V.Undef, ((V)("#3a2a22")), Lit(ref _sh[124], _ln[124], ((V)(0.8))));
rr_2355 = Fn((V _arrowThis2363, int _argc2356, V y_2362, V _a2359, V _a2360, V _a2361, V[] _rest2357) => {
return ((V)(((4.6 * (0.78 + ((0.22 * (ToNum(y_2362) - H_2257)) / 8.4))) + 0.03)));
}, 1, "", true);
InvokeC(YW_2352, "line", ref _mc2318[183], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis2371, int _argc2364, V t_2370, V _a2367, V _a2368, V _a2369, V[] _rest2365) => {
double a_2372 = 0;
a_2372 = ((ToNum(t_2370) * 2D) * PI_17);
return new Tup(((V)((5D + (FdLibm.Cos(a_2372) * ToNum(Call(rr_2355, V.Undef, ((V)((H_2257 + 6.4))))))))), ((V)(((H_2257 + 6.4) + (FdLibm.Sin((a_2372 * 6D)) * 0.35)))), ((V)((4D + (FdLibm.Sin(a_2372) * ToNum(Call(rr_2355, V.Undef, ((V)((H_2257 + 6.4))))))))));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis2380, int _argc2373, V t_2379, V _a2376, V _a2377, V _a2378, V[] _rest2374) => {
return CallT(cN_42, V.Undef, ((V)(((ToNum(t_2379) * 2D) * PI_17))));
}, 1, "", true)), ((V)(0.9)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2388, int _argc2381, V i_2387, V _a2384, V _a2385, V _a2386, V[] _rest2382) => {
double a_2389 = 0;
a_2389 = (0.4 + (ToNum(i_2387) * 0.3));
Call(spot_46, V.Undef, RD2_2353, Arr(((V)((5D + (FdLibm.Cos(a_2389) * ToNum(Call(rr_2355, V.Undef, ((V)((H_2257 + 1.6))))))))), ((V)((H_2257 + 1.6))), ((V)((4D + (FdLibm.Sin(a_2389) * ToNum(Call(rr_2355, V.Undef, ((V)((H_2257 + 1.6)))))))))), Call(cN_42, V.Undef, ((V)(a_2389))), ((V)(0.35)), ((V)(0.35)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(1.2)), ((V)(1.7)), ((V)(2.2))), "forEach", ref _mc2318[185], Fn((V _arrowThis2398, int _argc2390, V a_2396, V i_2397, V _a2394, V _a2395, V[] _rest2391) => {
MC[] _mc2399 = _mc;
return InvokeC(TX_2354, "line", ref _mc2399[184], Arr(Arr(((V)((5D + (FdLibm.Cos(ToNum(a_2396)) * ToNum(Call(rr_2355, V.Undef, ((V)((H_2257 + 7.4))))))))), ((V)(((H_2257 + 7.4) - (ToNum(i_2397) * 0.02)))), ((V)((4D + (FdLibm.Sin(ToNum(a_2396)) * ToNum(Call(rr_2355, V.Undef, ((V)((H_2257 + 7.4)))))))))), Arr(((V)((5D + (FdLibm.Cos(ToNum(Add(a_2396, ((V)(0.3))))) * ToNum(Call(rr_2355, V.Undef, ((V)((H_2257 + 7.4))))))))), ((V)((H_2257 + 7.4))), ((V)((4D + (FdLibm.Sin(ToNum(Add(a_2396, ((V)(0.3))))) * ToNum(Call(rr_2355, V.Undef, ((V)((H_2257 + 7.4))))))))))), Call(cN_42, V.Undef, Add(a_2396, ((V)(0.15)))), ((V)(0.3)));
}, 2, "", true));
Call(on_2252, V.Undef, CU_2262, Arr(YW_2352, RD2_2353, TX_2354));
}
PH_2263 = Call(at_49, V.Undef, o_2251, Arr(((V)((-6D))), ((V)((H_2257 + 0.35))), ((V)((-6D)))), ((V)("#2a2d34")));
if (Truthy(PH_2263)) {
V SCR_2400 = default;
V BAR_2401 = default;
V IC_2402 = default;
SCR_2400 = Call(dec_44, V.Undef, ((V)("#5d8fd8")), Lit(ref _sh[125], _ln[125], ((V)(1D))));
BAR_2401 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[126], _ln[126], ((V)(1D)), ((V)(0.85))));
IC_2402 = Call(dec_44, V.Undef, ((V)("#9fe27a")), Lit(ref _sh[127], _ln[127], ((V)(1D))));
InvokeC(SCR_2400, "poly", ref _mc2318[186], Call(rrect_47, V.Undef, ((V)((-6D))), ((V)((H_2257 + 0.72))), ((V)((-6D))), ((V)(3.8)), ((V)(8D)), ((V)(0.4))), Y3_40);
InvokeC(BAR_2401, "poly", ref _mc2318[187], Call(rrect_47, V.Undef, ((V)((-6D))), ((V)((H_2257 + 0.74))), ((V)((-6D))), ((V)(3.2)), ((V)(1.2)), ((V)(0.4)), ((V)(0D)), ((V)((-2.6)))), Y3_40);
InvokeC(InvokeC(IC_2402, "poly", ref _mc2318[188], Call(rrect_47, V.Undef, ((V)((-6D))), ((V)((H_2257 + 0.74))), ((V)((-6D))), ((V)(0.9)), ((V)(0.9)), ((V)(0.4)), ((V)((-1D))), ((V)(0.6))), Y3_40), "poly", ref _mc2318[189], Call(rrect_47, V.Undef, ((V)((-6D))), ((V)((H_2257 + 0.74))), ((V)((-6D))), ((V)(0.9)), ((V)(0.9)), ((V)(0.4)), ((V)(0.4)), ((V)(0.6))), Y3_40);
Call(on_2252, V.Undef, PH_2263, Arr(SCR_2400, BAR_2401, IC_2402));
}
CB_2264 = Call(at_49, V.Undef, o_2251, Arr(((V)((((-W_2256) / 2D) - 0.8))), ((V)(15D)), ((V)(7D))), ((V)("#f4f4f4")));
if (Truthy(CB_2264)) {
Call(on_2252, V.Undef, CB_2264, Arr(Call(box_11, V.Undef, ((V)((((-W_2256) / 2D) - 0.8))), ((V)(1D)), ((V)(8.1)), ((V)(1.6)), ((V)(2.6)), ((V)(1.4)), ((V)("#f4f4f4")), Call(PL_27, V.Undef, Lit(ref _sh[128], _ln[128], ((V)(0.4))))), Call(rod_22, V.Undef, Arr(((V)((((-W_2256) / 2D) - 1.3))), ((V)(0.2)), ((V)(8.1))), Arr(((V)((((-W_2256) / 2D) - 1.3))), ((V)(1.1)), ((V)(8.1))), ((V)(0.18)), ((V)("#c9ced3")), Call(M__24, V.Undef, Lit(ref _sh[129], _ln[129], ((V)(4D))))), Call(rod_22, V.Undef, Arr(((V)((((-W_2256) / 2D) - 0.3))), ((V)(0.2)), ((V)(8.1))), Arr(((V)((((-W_2256) / 2D) - 0.3))), ((V)(1.1)), ((V)(8.1))), ((V)(0.18)), ((V)("#c9ced3")), Call(M__24, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(4D)))))));
}
return default;
}, 3, "", true)), ref _ic58[60]);
SetC(N_16, "bistro24", Call(ext_50, V.Undef, ((V)("bistro22")), Fn((V _arrowThis2412, int _argc2403, V o_2409, V on_2410, V R_2411, V _a2408, V[] _rest2404) => {
MC[] _mc2445 = _mc;
V WH_2413 = default;
V TP_2414 = default;
V SM_2415 = default;
V BS_2416 = default;
V TU_2417 = default;
V VS_2418 = default;
V SAU_2419 = default;
V CUP_2420 = default;
V RIM_2421 = default;
V SR_2422 = default;
WH_2413 = ((V)("#f7f5f0"));
TP_2414 = Call(at_49, V.Undef, o_2409, Arr(((V)(15D)), ((V)(37D)), ((V)(0D))), WH_2413);
if (Truthy(TP_2414)) {
V E_2423 = default;
V Gs_2424 = default;
V Sd_2425 = default;
V Rf_2426 = default;
E_2423 = Call(dec_44, V.Undef, ((V)("#cfccc4")), Lit(ref _sh[131], _ln[131], ((V)(0.6))));
Gs_2424 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[132], _ln[132], ((V)(0.95))));
Sd_2425 = Call(dec_44, V.Undef, ((V)("#dcd8cf")), Lit(ref _sh[133], _ln[133], ((V)(0.55))));
Rf_2426 = Call(dec_44, V.Undef, ((V)("#e3e0d8")), Lit(ref _sh[134], _ln[134], ((V)(0.6))));
Call(ringY_51, V.Undef, E_2423, ((V)(0D)), ((V)(0D)), ((V)(18.3)), ((V)(38.4)), ((V)(0.35)), ((V)(48D)));
Call(ringC_52, V.Undef, Sd_2425, ((V)(0D)), ((V)(0D)), ((V)(19.02)), ((V)(36.5)), ((V)(0.6)), ((V)(48D)));
InvokeC(Rf_2426, "poly", ref _mc2445[191], InvokeC(Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2443, int _argc2436, V t_2442, V _a2439, V _a2440, V _a2441, V[] _rest2437) => {
double a_2444 = 0;
a_2444 = (3.6 + (ToNum(t_2442) * 1.6));
return new Tup(((V)((FdLibm.Cos(a_2444) * 16.5))), ((V)(38.4)), ((V)((FdLibm.Sin(a_2444) * 16.5))));
return default;
}, 1, "", true)), "concat", ref _mc2445[190], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2434, int _argc2427, V t_2433, V _a2430, V _a2431, V _a2432, V[] _rest2428) => {
double a_2435 = 0;
a_2435 = (5.2 - (ToNum(t_2433) * 1.6));
return new Tup(((V)((FdLibm.Cos(a_2435) * 12.5))), ((V)(38.4)), ((V)((FdLibm.Sin(a_2435) * 12.5))));
return default;
}, 1, "", true))), Y3_40);
InvokeC(Gs_2424, "poly", ref _mc2445[192], Arr(Arr(((V)((-14D))), ((V)(38.4)), ((V)(8D))), Arr(((V)((-10D))), ((V)(38.4)), ((V)(10D))), Arr(((V)(4D)), ((V)(38.4)), ((V)((-12D)))), Arr(((V)(0D)), ((V)(38.4)), ((V)((-14D))))), Y3_40);
Call(on_2410, V.Undef, TP_2414, Arr(E_2423, Rf_2426, Gs_2424, Sd_2425));
}
SM_2415 = Call(at_49, V.Undef, o_2409, Arr(((V)(2.8)), ((V)(17D)), ((V)(0D))), WH_2413);
if (Truthy(SM_2415)) {
V HL_2446 = default;
V SD_2447 = default;
HL_2446 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[135], _ln[135], ((V)(0.95))));
SD_2447 = Call(dec_44, V.Undef, ((V)("#d6d2c9")), Lit(ref _sh[136], _ln[136], ((V)(0.6))));
InvokeC(Arr(Arr(((V)(2.5)), HL_2446, ((V)(0.6))), Arr(((V)(0.9)), SD_2447, ((V)(0.8))), Arr(((V)((-0.3))), SD_2447, ((V)(0.5)))), "forEach", ref _mc2445[194], Fn((V _arrowThis2461, int _argc2448, V _a2450, V _a2451, V _a2452, V _a2453, V[] _rest2449) => {
MC[] _mc2462 = _mc;
V a_2456 = default;
V D_2458 = default;
V w_2460 = default;
{ V _t2454 = ListOf(_a2450);
{ V _t2455 = GetIdx(_t2454, 0D);
a_2456 = _t2455; }
{ V _t2457 = GetIdx(_t2454, 1D);
D_2458 = _t2457; }
{ V _t2459 = GetIdx(_t2454, 2D);
w_2460 = _t2459; }
}
return InvokeC(D_2458, "line", ref _mc2462[193], Arr(Arr(((V)((FdLibm.Cos(ToNum(a_2456)) * 3.02))), ((V)(7D)), ((V)((FdLibm.Sin(ToNum(a_2456)) * 3.02)))), Arr(((V)((FdLibm.Cos(ToNum(a_2456)) * 3.02))), ((V)(28D)), ((V)((FdLibm.Sin(ToNum(a_2456)) * 3.02))))), Call(cN_42, V.Undef, a_2456), w_2460);
}, 1, "", true));
Call(on_2410, V.Undef, SM_2415, Arr(SD_2447, HL_2446));
}
BS_2416 = Call(at_49, V.Undef, o_2409, Arr(((V)(12.4)), ((V)(1D)), ((V)(0D))), WH_2413);
if (Truthy(BS_2416)) {
V GR_2463 = default;
GR_2463 = Call(dec_44, V.Undef, ((V)("#cfccc4")), Lit(ref _sh[137], _ln[137], ((V)(0.6))));
Call(ringY_51, V.Undef, GR_2463, ((V)(0D)), ((V)(0D)), ((V)(11.4)), ((V)(2.4)), ((V)(0.3)), ((V)(48D)));
Call(on_2410, V.Undef, BS_2416, Arr(Call(band_29, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13.04)), ((V)(0.5)), ((V)("#8a8780")), Lit(ref _sh[138], _ln[138], ((V)(30D)), ((V)(1D)))), GR_2463));
}
TU_2417 = Call(at_49, V.Undef, o_2409, Arr(((V)((-4.2))), ((V)(55D)), ((V)((-2.4)))), ((V)("#ff6f8a")));
if (Truthy(TU_2417)) {
V STM_2464 = default;
InvokeC(Arr(((V)(0D)), ((V)(2.1)), ((V)(4.2))), "forEach", ref _mc2445[195], Fn((V _arrowThis2473, int _argc2465, V a_2471, V i_2472, V _a2469, V _a2470, V[] _rest2466) => {
return Call(on_2410, V.Undef, TU_2417, Arr(Call(ball_13, V.Undef, ((V)(((-4.2) + (FdLibm.Cos(ToNum(a_2471)) * 1.1)))), ((V)(53.6)), ((V)(((-2.4) + (FdLibm.Sin(ToNum(a_2471)) * 1.1)))), ((V)(1.45)), ((V)((NumTruthy((ToNum(i_2472) % 2D)) ? "#f2557a" : "#ff8fa6"))), Lit(ref _sh[139], _ln[139], ((V)(1.75)), ((V)(4D)), ((V)(10D))))), Call(cN_42, V.Undef, a_2471));
}, 2, "", true));
STM_2464 = Call(at_49, V.Undef, o_2409, Arr(((V)((-4.6))), ((V)(49D)), ((V)((-2.2)))), ((V)("#5f9a4a")));
if (Truthy(STM_2464)) {
Call(on_2410, V.Undef, STM_2464, Arr(Call(ball_13, V.Undef, ((V)((-3D))), ((V)(47.2)), ((V)((-2.8))), ((V)(1.3)), ((V)("#5f9a4a")), Lit(ref _sh[140], _ln[140], ((V)(0.6)), ((V)(1.9)), ((V)(3D)), ((V)(8D))))));
}
}
VS_2418 = Call(at_49, V.Undef, o_2409, Arr(((V)((-3D))), ((V)(42D)), ((V)((-2D)))), ((V)("#bfe2ee")));
if (Truthy(VS_2418)) {
V WL_2474 = default;
WL_2474 = Call(dec_44, V.Undef, ((V)("#8fc4dc")), Lit(ref _sh[141], _ln[141], ((V)(0.8))));
Call(ringC_52, V.Undef, WL_2474, ((V)((-5D))), ((V)((-2D))), ((V)(2.45)), ((V)(43.5)), ((V)(0.3)), ((V)(20D)));
Call(on_2410, V.Undef, VS_2418, Arr(WL_2474));
}
SAU_2419 = Call(cyl_12, V.Undef, ((V)(8D)), ((V)(38.4)), ((V)((-7.5))), ((V)(4.4)), ((V)(0.6)), ((V)("#f2ede4")), Lit(ref _sh[142], _ln[142], ((V)(18D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(0.6)), ((V)(0D)), ((V)(1D))))));
CUP_2420 = Call(cyl_12, V.Undef, ((V)(8D)), ((V)(39D)), ((V)((-7.5))), ((V)(2.7)), ((V)(3.4)), ((V)("#eef3f6")), Lit(ref _sh[143], _ln[143], ((V)(16D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(3.4)), ((V)(0D)), ((V)(1D))))));
InvokeC(o_2409, "push", ref _mc2445[196], SAU_2419, CUP_2420);
RIM_2421 = Call(dec_44, V.Undef, ((V)("#e2b14a")), Lit(ref _sh[144], _ln[144], ((V)(0.9))));
Call(ringC_52, V.Undef, RIM_2421, ((V)(8D)), ((V)((-7.5))), ((V)(2.72)), ((V)(42.1)), ((V)(0.25)), ((V)(20D)));
SR_2422 = Call(dec_44, V.Undef, ((V)("#e2b14a")), Lit(ref _sh[145], _ln[145], ((V)(0.9))));
Call(ringY_51, V.Undef, SR_2422, ((V)(8D)), ((V)((-7.5))), ((V)(3.9)), ((V)(39D)), ((V)(0.2)), ((V)(24D)));
Call(Call(glue_31, V.Undef, o_2409), V.Undef, SAU_2419, Arr(SR_2422));
Call(Call(glue_31, V.Undef, o_2409), V.Undef, CUP_2420, InvokeC(Arr(Call(cyl_12, V.Undef, ((V)(8D)), ((V)(42.2)), ((V)((-7.5))), ((V)(2.45)), ((V)(0.2)), ((V)("#b8743a")), Lit(ref _sh[147], _ln[147], ((V)(14D)), ((V)(1D)))), RIM_2421), "concat", ref _mc2445[197], Call(pipe_23, V.Undef, Arr(Arr(((V)(10.6)), ((V)(41.6)), ((V)((-7.5)))), Arr(((V)(12.2)), ((V)(41.2)), ((V)((-7.5)))), Arr(((V)(12.2)), ((V)(39.8)), ((V)((-7.5)))), Arr(((V)(10.4)), ((V)(39.5)), ((V)((-7.5))))), ((V)(0.32)), ((V)("#eef3f6")), Lit(ref _sh[146], _ln[146], ((V)("cer")), ((V)(5D))))));
return default;
}, 3, "", true)), ref _ic58[61]);
SetC(N_16, "tambour24", Call(ext_50, V.Undef, ((V)("tambour22")), Fn((V _arrowThis2484, int _argc2475, V o_2481, V on_2482, V R_2483, V _a2480, V[] _rest2476) => {
MC[] _mc2539 = _mc;
V OK_2485 = default;
V OL_2486 = default;
V OD_2487 = default;
double W_2488 = 0;
double Dp_2489 = 0;
double BY_2490 = 0;
double BH_2491 = 0;
double TY_2492 = 0;
V TP_2493 = default;
V BD_2494 = default;
double yaw_2495 = 0;
double c_2496 = 0;
double s_2497 = 0;
V BKs_2498 = default;
V RB_2499 = default;
V fz_2500 = default;
V fn_2501 = default;
V TT_2502 = default;
OK_2485 = ((V)("#cd9a60"));
OL_2486 = Call(shade_14, V.Undef, OK_2485, ((V)(1.12)));
OD_2487 = Call(shade_14, V.Undef, OK_2485, ((V)(0.7)));
W_2488 = 40D;
Dp_2489 = 36D;
BY_2490 = 6D;
BH_2491 = 36D;
TY_2492 = ((BY_2490 + BH_2491) + 2.4);
TP_2493 = Call(at_49, V.Undef, o_2481, Arr(((V)(0D)), ((V)((TY_2492 - 1.2))), ((V)(0D))), OL_2486);
BD_2494 = Call(at_49, V.Undef, o_2481, Arr(((V)(0D)), ((V)((BY_2490 + (BH_2491 / 2D)))), ((V)(0D))), OK_2485);
if (Truthy(TP_2493)) {
V G1_2503 = default;
V G2_2504 = default;
V KN_2505 = default;
V WR_2506 = default;
G1_2503 = Call(dec_44, V.Undef, ((V)("#a0703c")), Lit(ref _sh[148], _ln[148], ((V)(0.5))));
G2_2504 = Call(dec_44, V.Undef, ((V)("#f2cc94")), Lit(ref _sh[149], _ln[149], ((V)(0.45))));
KN_2505 = Call(dec_44, V.Undef, ((V)("#6a4220")), Lit(ref _sh[150], _ln[150], ((V)(0.75))));
WR_2506 = Call(dec_44, V.Undef, ((V)("#9a7044")), Lit(ref _sh[151], _ln[151], ((V)(0.3))));
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis2514, int _argc2507, V k_2513, V _a2510, V _a2511, V _a2512, V[] _rest2508) => {
MC[] _mc2530 = _mc;
double z0_2515 = 0;
double ph_2516 = 0;
z0_2515 = ((-17.5) + (ToNum(k_2513) * 3.1));
ph_2516 = (ToNum(Call(R_2483, V.Undef)) * 6D);
InvokeC((NumTruthy((ToNum(k_2513) % 2D)) ? G2_2504 : G1_2503), "line", ref _mc2530[198], Call(wv_43, V.Undef, ((V)(26D)), FnTup((V _arrowThis2524, int _argc2517, V t_2523, V _a2520, V _a2521, V _a2522, V[] _rest2518) => {
double x_2525 = 0;
double z_2526 = 0;
double d_2527 = 0;
double f_2528 = 0;
x_2525 = ((-20D) + (40D * ToNum(t_2523)));
z_2526 = ((z0_2515 + (0.9 * FdLibm.Sin(((x_2525 * 0.12) + ph_2516)))) + (0.4 * FdLibm.Sin(((x_2525 * 0.4) + ph_2516))));
d_2527 = (z_2526 - (-9D));
f_2528 = FdLibm.Exp(((-((x_2525 - 10D) * (x_2525 - 10D))) / 18D));
if ((System.Math.Abs(d_2527) < 5D)) {
z_2526 = (z_2526 + (((Sign(ToNum((((V)(d_2527)) is var _t2529 && Truthy(_t2529) ? _t2529 : ((V)(1D))))) * f_2528) * (5D - System.Math.Abs(d_2527))) * 0.6));
}
return new Tup(((V)(x_2525)), ((V)(TY_2492)), ((V)(Max((-18.6), Min(18.6, z_2526)))));
return default;
}, 1, "", true)), Y3_40, ((V)((NumTruthy((ToNum(k_2513) % 2D)) ? 0.28 : 0.36))), ((V)(1D)));
return default;
}, 1, "", true));
Call(spot_46, V.Undef, KN_2505, Arr(((V)(10D)), ((V)(TY_2492)), ((V)((-9D)))), Y3_40, ((V)(0.9)), ((V)(0.55)), ((V)(0D)), ((V)(10D)));
InvokeC(KN_2505, "line", ref _mc2539[199], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2538, int _argc2531, V t_2537, V _a2534, V _a2535, V _a2536, V[] _rest2532) => {
return new Tup(((V)((10D + (FdLibm.Cos(((ToNum(t_2537) * 2D) * PI_17)) * 1.6)))), ((V)(TY_2492)), ((V)(((-9D) + (FdLibm.Sin(((ToNum(t_2537) * 2D) * PI_17)) * 1.1)))));
}, 1, "", true)), Y3_40, ((V)(0.2)));
Call(ringY_51, V.Undef, WR_2506, ((V)((-9D))), ((V)(7D)), ((V)(3D)), ((V)(TY_2492)), ((V)(0.35)), ((V)(24D)));
Call(on_2482, V.Undef, TP_2493, Arr(G1_2503, G2_2504, WR_2506, KN_2505));
}
if (Truthy(BD_2494)) {
V G1_2540 = default;
V G2_2541 = default;
V SL_2542 = default;
G1_2540 = Call(dec_44, V.Undef, ((V)("#9a6a38")), Lit(ref _sh[152], _ln[152], ((V)(0.45))));
G2_2541 = Call(dec_44, V.Undef, ((V)("#ecc28a")), Lit(ref _sh[153], _ln[153], ((V)(0.4))));
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _mc2539[201], Fn((V _arrowThis2550, int _argc2543, V s_2549, V _a2546, V _a2547, V _a2548, V[] _rest2544) => {
return Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2558, int _argc2551, V k_2557, V _a2554, V _a2555, V _a2556, V[] _rest2552) => {
MC[] _mc2570 = _mc;
double z0_2559 = 0;
double ph_2560 = 0;
z0_2559 = ((-14D) + (ToNum(k_2557) * 5.6));
ph_2560 = (ToNum(Call(R_2483, V.Undef)) * 6D);
InvokeC((NumTruthy((ToNum(k_2557) % 2D)) ? G2_2541 : G1_2540), "line", ref _mc2570[200], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis2568, int _argc2561, V t_2567, V _a2564, V _a2565, V _a2566, V[] _rest2562) => {
double y_2569 = 0;
y_2569 = ((BY_2490 + 1D) + ((BH_2491 - 2D) * ToNum(t_2567)));
return new Tup(((V)(((ToNum(s_2549) * W_2488) / 2D))), ((V)(y_2569)), ((V)((z0_2559 + (0.8 * FdLibm.Sin(((y_2569 * 0.2) + ph_2560)))))));
return default;
}, 1, "", true)), Call(mul_36, V.Undef, X3_39, s_2549), ((V)(0.3)), ((V)(1D)));
return default;
}, 1, "", true));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2578, int _argc2571, V k_2577, V _a2574, V _a2575, V _a2576, V[] _rest2572) => {
MC[] _mc2590 = _mc;
double x0_2579 = 0;
double ph_2580 = 0;
x0_2579 = ((-16D) + (ToNum(k_2577) * 6.4));
ph_2580 = (ToNum(Call(R_2483, V.Undef)) * 6D);
InvokeC(G1_2540, "line", ref _mc2590[202], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis2588, int _argc2581, V t_2587, V _a2584, V _a2585, V _a2586, V[] _rest2582) => {
double y_2589 = 0;
y_2589 = ((BY_2490 + 1D) + ((BH_2491 - 2D) * ToNum(t_2587)));
return new Tup(((V)((x0_2579 + (0.8 * FdLibm.Sin(((y_2589 * 0.2) + ph_2580)))))), ((V)(y_2589)), ((V)(((-Dp_2489) / 2D))));
return default;
}, 1, "", true)), Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)(0.3)), ((V)(1D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((BY_2490 + 1.2))), ((V)(((BY_2490 + BH_2491) - 1.4)))), "forEach", ref _mc2539[205], Fn((V _arrowThis2599, int _argc2591, V y_2597, V k_2598, V _a2595, V _a2596, V[] _rest2592) => {
MC[] _mc2608 = _mc;
InvokeC(G1_2540, "line", ref _mc2608[203], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2607, int _argc2600, V t_2606, V _a2603, V _a2604, V _a2605, V[] _rest2601) => {
return new Tup(((V)(((-18.4) + (36.8 * ToNum(t_2606))))), Add(y_2597, ((V)((0.3 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_2606) * 9D))), k_2598))))))), ((V)((Dp_2489 / 2D))));
}, 1, "", true)), Z3_41, ((V)(0.25)), ((V)(1D)));
InvokeC(G2_2541, "line", ref _mc2608[204], Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis2616, int _argc2609, V t_2615, V _a2612, V _a2613, V _a2614, V[] _rest2610) => {
return new Tup(((V)(((-18.4) + (36.8 * ToNum(t_2615))))), Add(Add(y_2597, ((V)(0.8))), ((V)((0.25 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_2615) * 7D))), k_2598))))))), ((V)((Dp_2489 / 2D))));
}, 1, "", true)), Z3_41, ((V)(0.2)), ((V)(1D)));
return default;
}, 2, "", true));
SL_2542 = Call(dec_44, V.Undef, ((V)("#f6d6a4")), Lit(ref _sh[154], _ln[154], ((V)(0.75))));
Call(rep_28, V.Undef, ((V)(10D)), Fn((V _arrowThis2624, int _argc2617, V i_2623, V _a2620, V _a2621, V _a2622, V[] _rest2618) => {
MC[] _mc2627 = _mc;
double x_2625 = 0;
double a_2626 = 0;
x_2625 = ((-0.6) + (ToNum(i_2623) * 2.3));
a_2626 = 2D;
InvokeC(SL_2542, "line", ref _mc2627[206], Arr(Arr(((V)((x_2625 + (FdLibm.Cos(a_2626) * 1.16)))), ((V)((BY_2490 + 3.4))), ((V)((((Dp_2489 / 2D) + 0.05) + (FdLibm.Sin(a_2626) * 1.16))))), Arr(((V)((x_2625 + (FdLibm.Cos(a_2626) * 1.16)))), ((V)(((BY_2490 + BH_2491) - 3.4))), ((V)((((Dp_2489 / 2D) + 0.05) + (FdLibm.Sin(a_2626) * 1.16)))))), Call(cN_42, V.Undef, ((V)(a_2626))), ((V)(0.3)));
return default;
}, 1, "", true));
Call(on_2482, V.Undef, BD_2494, Arr(G1_2540, G2_2541, SL_2542));
}
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc2539[207], Fn((V _arrowThis2639, int _argc2628, V _a2630, V _a2631, V _a2632, V _a2633, V[] _rest2629) => {
double x_2640 = 0;
double z_2641 = 0;
V L_2642 = default;
V sx_2636 = default;
V sz_2638 = default;
{ V _t2634 = ListOf(_a2630);
{ V _t2635 = GetIdx(_t2634, 0D);
sx_2636 = _t2635; }
{ V _t2637 = GetIdx(_t2634, 1D);
sz_2638 = _t2637; }
}
x_2640 = (ToNum(sx_2636) * ((W_2488 / 2D) - 4D));
z_2641 = (ToNum(sz_2638) * ((Dp_2489 / 2D) - 4D));
L_2642 = Call(at_49, V.Undef, o_2481, Arr(((V)(x_2640)), ((V)((BY_2490 / 2D))), ((V)(z_2641))), OD_2487);
if (Truthy(L_2642)) {
Call(on_2482, V.Undef, L_2642, Arr(Call(cyl_12, V.Undef, ((V)(x_2640)), ((V)(0D)), ((V)(z_2641)), ((V)(2.15)), ((V)(1.4)), BR_18, Call(M__24, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(10D)))))));
}
return default;
}, 1, "", true));
yaw_2495 = (-0.2);
c_2496 = FdLibm.Cos(yaw_2495);
s_2497 = FdLibm.Sin(yaw_2495);
BKs_2498 = Call(book_33, V.Undef, ((V)((-9D))), ((V)(TY_2492)), ((V)((-5D))), ((V)(14D)), ((V)(2D)), ((V)(10D)), ((V)("#7f2030")), ((V)(yaw_2495)));
InvokeC(o_2481, "push", ref _mc2539[208], GetI(BKs_2498, 0), GetI(BKs_2498, 1));
RB_2499 = Call(dec_44, V.Undef, ((V)("#e2b14a")));
fz_2500 = FnTup((V _arrowThis2651, int _argc2643, V u_2649, V y_2650, V _a2647, V _a2648, V[] _rest2644) => {
return new Tup(((V)((((-9D) + (ToNum(u_2649) * c_2496)) - (5D * s_2497)))), y_2650, ((V)((((-5D) + (ToNum(u_2649) * s_2497)) + (5D * c_2496)))));
}, 2, "", true);
fn_2501 = Arr(((V)((-s_2497))), ((V)(0D)), ((V)(c_2496)));
InvokeC(InvokeC(RB_2499, "line", ref _mc2539[209], Arr(Arr(((V)((((-9D) + (2D * c_2496)) - (1D * s_2497)))), ((V)((TY_2492 + 2D))), ((V)((((-5D) + (2D * s_2497)) + (1D * c_2496))))), Call(fz_2500, V.Undef, ((V)(2.4)), ((V)((TY_2492 + 2D))))), Y3_40, ((V)(0.5))), "line", ref _mc2539[210], Arr(Call(fz_2500, V.Undef, ((V)(2.4)), ((V)((TY_2492 + 2D)))), Call(fz_2500, V.Undef, ((V)(2.5)), ((V)((TY_2492 + 0.4))))), fn_2501, ((V)(0.5)));
TT_2502 = Call(dec_44, V.Undef, ((V)("#e2b14a")), Lit(ref _sh[156], _ln[156], ((V)(0.9))));
InvokeC(TT_2502, "poly", ref _mc2539[211], Call(rrect_47, V.Undef, ((V)((-9D))), ((V)((TY_2492 + 2D))), ((V)((-5D))), ((V)(8D)), ((V)(0.8)), ((V)(yaw_2495)), ((V)(0D)), ((V)((-2D)))), Y3_40);
Call(Call(glue_31, V.Undef, o_2481), V.Undef, GetI(BKs_2498, 0), Arr(TT_2502, RB_2499));
return default;
}, 3, "", true)), ref _ic58[62]);
SetC(N_16, "lev24", Fn((V _arrowThis2659, int _argc2652, V S_2658, V _a2655, V _a2656, V _a2657, V[] _rest2653) => {
MC[] _mc2665 = _mc;
IC[] _ic2737 = _ic;
V B_2660 = default;
V CY_2661 = default;
V WH_2662 = default;
double TY_2663 = 0;
V D_2664 = default;
B_2660 = InvokeC(N_16, "lev22", ref _mc2665[212], S_2658);
CY_2661 = ((V)("#7fe8ff"));
WH_2662 = ((V)("#f2f4f8"));
TY_2663 = 26D;
D_2664 = Object_assign(NewObj(0).V, B_2660);
SetC(D_2664, "layers", InvokeC(GetC(B_2660, "layers", ref _ic2737[63]), "map", ref _mc2665[219], Fn((V _arrowThis2673, int _argc2666, V L_2672, V _a2669, V _a2670, V _a2671, V[] _rest2667) => {
return Object_assign(NewObj(0).V, L_2672, Lit(ref _sh[161], _ln[161], Fn((V _arrowThis2680, int _argc2674, V _a2676, V _a2677, V _a2678, V _a2679, V[] _rest2675) => {
MC[] _mc2685 = _mc;
V o_2681 = default;
V on_2682 = default;
V T_2683 = default;
V PH_2684 = default;
o_2681 = InvokeC(L_2672, "build", ref _mc2685[213]);
on_2682 = Call(glue_31, V.Undef, o_2681);
T_2683 = Call(at_49, V.Undef, o_2681, Arr(((V)(14D)), ((V)((TY_2663 + 1.5))), ((V)(0D))), WH_2662);
if (Truthy(T_2683)) {
V RG2_2686 = default;
V LD_2687 = default;
RG2_2686 = Call(dec_44, V.Undef, ((V)("#cdd4de")), Lit(ref _sh[157], _ln[157], ((V)(0.5))));
LD_2687 = Call(dec_44, V.Undef, CY_2661, Lit(ref _sh[158], _ln[158], ((V)(1D))));
InvokeC(Arr(((V)(13D)), ((V)(14.4)), ((V)(15.8))), "forEach", ref _mc2685[214], Fn((V _arrowThis2695, int _argc2688, V r_2694, V _a2691, V _a2692, V _a2693, V[] _rest2689) => {
return Call(ringY_51, V.Undef, RG2_2686, ((V)(0D)), ((V)(0D)), r_2694, ((V)((TY_2663 + 3D))), ((V)(0.18)), ((V)(48D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(28D)), Fn((V _arrowThis2703, int _argc2696, V i_2702, V _a2699, V _a2700, V _a2701, V[] _rest2697) => {
double a_2704 = 0;
a_2704 = (((ToNum(i_2702) / 28D) * 2D) * PI_17);
Call(spot_46, V.Undef, LD_2687, Arr(((V)((FdLibm.Cos(a_2704) * 17.02))), ((V)((TY_2663 + 1.6))), ((V)((FdLibm.Sin(a_2704) * 17.02)))), Call(cN_42, V.Undef, ((V)(a_2704))), ((V)(0.28)), ((V)(0.28)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
Call(on_2682, V.Undef, T_2683, Arr(RG2_2686, LD_2687));
}
PH_2684 = Call(at_49, V.Undef, o_2681, Arr(((V)(4D)), ((V)((TY_2663 + 4.1))), ((V)(2D))), ((V)("#2a2d34")));
if (Truthy(PH_2684)) {
V cols_2705 = default;
V IC_2706 = default;
V BOLT_2707 = default;
V q_2708 = default;
cols_2705 = Arr(((V)("#ff7a5a")), ((V)("#ffd24a")), ((V)("#7fe27a")), ((V)("#7fc8ff")), ((V)("#c48cff")), ((V)("#ffffff")));
IC_2706 = InvokeC(cols_2705, "map", ref _mc2685[215], Fn((V _arrowThis2716, int _argc2709, V col_2715, V _a2712, V _a2713, V _a2714, V[] _rest2710) => {
return Call(dec_44, V.Undef, col_2715, Lit(ref _sh[159], _ln[159], ((V)(1D))));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis2724, int _argc2717, V i_2723, V _a2720, V _a2721, V _a2722, V[] _rest2718) => {
MC[] _mc2725 = _mc;
return InvokeC(GetK(IC_2706, i_2723), "poly", ref _mc2725[216], Call(rrect_47, V.Undef, ((V)(4D)), ((V)((TY_2663 + 4.6))), ((V)(2D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(((-1.3) + ((ToNum(i_2723) % 3D) * 1.3)))), ((V)(((-3D) + (System.Math.Floor((ToNum(i_2723) / 3D)) * 1.5))))), Y3_40);
}, 1, "", true));
BOLT_2707 = Call(dec_44, V.Undef, ((V)("#9affb0")), Lit(ref _sh[160], _ln[160], ((V)(1D))));
q_2708 = FnTup((V _arrowThis2734, int _argc2726, V u_2732, V v_2733, V _a2730, V _a2731, V[] _rest2727) => {
double c_2735 = 0;
double s_2736 = 0;
c_2735 = FdLibm.Cos(0.3);
s_2736 = FdLibm.Sin(0.3);
return new Tup(((V)(((4D + (ToNum(u_2732) * c_2735)) - (ToNum(v_2733) * s_2736)))), ((V)((TY_2663 + 4.62))), ((V)(((2D + (ToNum(u_2732) * s_2736)) + (ToNum(v_2733) * c_2735)))));
return default;
}, 2, "", true);
InvokeC(BOLT_2707, "poly", ref _mc2685[217], Arr(Call(q_2708, V.Undef, ((V)(0.3)), ((V)(0.6))), Call(q_2708, V.Undef, ((V)((-0.6))), ((V)(2.2))), Call(q_2708, V.Undef, ((V)(0D)), ((V)(2.2))), Call(q_2708, V.Undef, ((V)((-0.4))), ((V)(3.6))), Call(q_2708, V.Undef, ((V)(0.7)), ((V)(1.8))), Call(q_2708, V.Undef, ((V)(0.1)), ((V)(1.8)))), Y3_40);
Call(on_2682, V.Undef, PH_2684, InvokeC(IC_2706, "concat", ref _mc2685[218], Arr(BOLT_2707)));
}
return o_2681;
return default;
}, 0, "build", true)));
}, 1, "", true)), ref _ic2737[64]);
SetC(D_2664, "build", Fn((V _arrowThis2744, int _argc2738, V _a2740, V _a2741, V _a2742, V _a2743, V[] _rest2739) => {
MC[] _mc2748 = _mc;
V o_2745 = default;
V on_2746 = default;
V BS_2747 = default;
o_2745 = InvokeC(B_2660, "build", ref _mc2748[220]);
on_2746 = Call(glue_31, V.Undef, o_2745);
BS_2747 = Call(at_49, V.Undef, o_2745, Arr(((V)(12D)), ((V)(1.7)), ((V)(0D))), ((V)("#23262d")));
if (Truthy(BS_2747)) {
V VT_2749 = default;
V LDs_2750 = default;
VT_2749 = Call(dec_44, V.Undef, ((V)("#0e1013")), Lit(ref _sh[162], _ln[162], ((V)(0.9))));
LDs_2750 = InvokeC(Arr(((V)("#7fe27a")), CY_2661, ((V)("#ffb84a"))), "map", ref _mc2748[221], Fn((V _arrowThis2758, int _argc2751, V col_2757, V _a2754, V _a2755, V _a2756, V[] _rest2752) => {
return Call(dec_44, V.Undef, col_2757, Lit(ref _sh[163], _ln[163], ((V)(1D))));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(24D)), Fn((V _arrowThis2766, int _argc2759, V i_2765, V _a2762, V _a2763, V _a2764, V[] _rest2760) => {
MC[] _mc2768 = _mc;
double a_2767 = 0;
a_2767 = (((ToNum(i_2765) / 24D) * 2D) * PI_17);
InvokeC(VT_2749, "line", ref _mc2768[222], Arr(Arr(((V)((FdLibm.Cos(a_2767) * 9.6))), ((V)(3.4)), ((V)((FdLibm.Sin(a_2767) * 9.6)))), Arr(((V)((FdLibm.Cos(a_2767) * 11D))), ((V)(3.4)), ((V)((FdLibm.Sin(a_2767) * 11D))))), Y3_40, ((V)(0.35)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.25))), ((V)(0D)), ((V)(0.25))), "forEach", ref _mc2748[223], Fn((V _arrowThis2777, int _argc2769, V d_2775, V i_2776, V _a2773, V _a2774, V[] _rest2770) => {
V a_2778 = default;
a_2778 = Add(((V)((PI_17 / 2D))), d_2775);
Call(spot_46, V.Undef, GetK(LDs_2750, i_2776), Arr(((V)((FdLibm.Cos(ToNum(a_2778)) * 12.25))), ((V)(1.7)), ((V)((FdLibm.Sin(ToNum(a_2778)) * 12.25)))), Call(nz_38, V.Undef, Arr(((V)(FdLibm.Cos(ToNum(a_2778)))), ((V)(0.45)), ((V)(FdLibm.Sin(ToNum(a_2778)))))), ((V)(0.3)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
return default;
}, 2, "", true));
Call(on_2746, V.Undef, BS_2747, InvokeC(Arr(Call(band_29, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13.03)), ((V)(0.6)), ((V)("#0e1013")), Lit(ref _sh[164], _ln[164], ((V)(28D)), ((V)(1D)))), VT_2749), "concat", ref _mc2748[224], LDs_2750));
}
return o_2745;
return default;
}, 0, "", true), ref _ic2737[65]);
return D_2664;
return default;
}, 1, "", true), ref _ic58[66]);
grainX_54 = Fn((V _arrowThis2795, int _argc2779, V D1_2785, V D2_2786, V x0_2787, V x1_2788, V[] _rest2780) => {
V y_2789 = default;
V z0_2790 = default;
V z1_2791 = default;
V n_2792 = default;
V R_2793 = default;
V w_2794 = default;
y_2789 = (_argc2779 > 4 ? _rest2780[0] : V.Undef);
z0_2790 = (_argc2779 > 5 ? _rest2780[1] : V.Undef);
z1_2791 = (_argc2779 > 6 ? _rest2780[2] : V.Undef);
n_2792 = (_argc2779 > 7 ? _rest2780[3] : V.Undef);
R_2793 = (_argc2779 > 8 ? _rest2780[4] : V.Undef);
w_2794 = (_argc2779 > 9 ? _rest2780[5] : V.Undef);
return Call(rep_28, V.Undef, n_2792, Fn((V _arrowThis2803, int _argc2796, V k_2802, V _a2799, V _a2800, V _a2801, V[] _rest2797) => {
MC[] _mc2817 = _mc;
V zc_2804 = default;
double ph_2805 = 0;
double a_2806 = 0;
zc_2804 = Add(z0_2790, ((V)((((ToNum(z1_2791) - ToNum(z0_2790)) * ToNum(Add(k_2802, ((V)(0.5))))) / ToNum(n_2792)))));
ph_2805 = (ToNum(Call(R_2793, V.Undef)) * 6D);
a_2806 = (0.3 + (ToNum(Call(R_2793, V.Undef)) * 0.6));
InvokeC((NumTruthy((ToNum(k_2802) % 2D)) ? D2_2786 : D1_2785), "line", ref _mc2817[225], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis2814, int _argc2807, V t_2813, V _a2810, V _a2811, V _a2812, V[] _rest2808) => {
V x_2815 = default;
x_2815 = Add(x0_2787, ((V)(((ToNum(x1_2788) - ToNum(x0_2787)) * ToNum(t_2813)))));
return new Tup(x_2815, y_2789, ((V)(Max(ToNum(Add(z0_2790, ((V)(0.2)))), Min((ToNum(z1_2791) - 0.2), ToNum(Add(Add(zc_2804, ((V)((a_2806 * FdLibm.Sin(((ToNum(x_2815) * 0.09) + ph_2805)))))), ((V)((0.3 * FdLibm.Sin(((ToNum(x_2815) * 0.27) + (ph_2805 * 2D)))))))))))));
return default;
}, 1, "", true)), Y3_40, ((V)((ToNum((w_2794 is var _t2816 && Truthy(_t2816) ? _t2816 : ((V)(0.3)))) * (0.7 + (ToNum(Call(R_2793, V.Undef)) * 0.6))))), ((V)(1D)));
return default;
}, 1, "", true));
}, 10, "", true);
speck_55 = Fn((V _arrowThis2832, int _argc2818, V D_2824, V cnt_2825, V f_2826, V nrm_2827, V[] _rest2819) => {
V r0_2828 = default;
V r1_2829 = default;
V R_2830 = default;
V m_2831 = default;
r0_2828 = (_argc2818 > 4 ? _rest2819[0] : V.Undef);
r1_2829 = (_argc2818 > 5 ? _rest2819[1] : V.Undef);
R_2830 = (_argc2818 > 6 ? _rest2819[2] : V.Undef);
m_2831 = (_argc2818 > 7 ? _rest2819[3] : V.Undef);
return Call(rep_28, V.Undef, cnt_2825, Fn((V _arrowThis2839, int _argc2833, V _a2835, V _a2836, V _a2837, V _a2838, V[] _rest2834) => {
V p_2840 = default;
V r_2841 = default;
p_2840 = Call(f_2826, V.Undef, Call(R_2830, V.Undef), Call(R_2830, V.Undef));
r_2841 = Add(r0_2828, ((V)((ToNum(Call(R_2830, V.Undef)) * (ToNum(r1_2829) - ToNum(r0_2828))))));
if (Truthy(p_2840)) {
Call(spot_46, V.Undef, D_2824, p_2840, nrm_2827, r_2841, ((V)((ToNum(r_2841) * (0.6 + (ToNum(Call(R_2830, V.Undef)) * 0.4))))), ((V)((ToNum(Call(R_2830, V.Undef)) * 3D))), (m_2831 is var _t2842 && Truthy(_t2842) ? _t2842 : ((V)(6D))));
}
return default;
}, 0, "", true));
}, 8, "", true);
seg_56 = Fn((V _arrowThis2854, int _argc2843, V D_2849, V A_2850, V B_2851, V n_2852, V[] _rest2844) => {
MC[] _mc2855 = _mc;
V w_2853 = default;
w_2853 = (_argc2843 > 4 ? _rest2844[0] : V.Undef);
return InvokeC(D_2849, "line", ref _mc2855[226], Arr(A_2850, B_2851), n_2852, w_2853);
}, 5, "", true);
SetC(N_16, "faux24", Call(ext_50, V.Undef, ((V)("faux23")), Fn((V _arrowThis2865, int _argc2856, V o_2862, V on_2863, V R_2864, V _a2861, V[] _rest2857) => {
MC[] _mc2898 = _mc;
V MO_2866 = default;
double OY_2867 = 0;
double HY_2868 = 0;
double MY_2869 = 0;
double ZF_2870 = 0;
double ZB_2871 = 0;
V mZ_2872 = default;
V HE_2873 = default;
V PLf_2874 = default;
V PRt_2875 = default;
V LT_2876 = default;
V star_2877 = default;
V side_2878 = default;
V BK_2879 = default;
V MT_2880 = default;
V HT_2881 = default;
V GR_2882 = default;
MO_2866 = ((V)("#d8cbb6"));
OY_2867 = 45.4;
HY_2868 = 4D;
MY_2869 = 74D;
ZF_2870 = 15D;
ZB_2871 = (ZF_2870 + 0.7);
mZ_2872 = Call(mul_36, V.Undef, Z3_41, ((V)((-1D))));
HE_2873 = Call(at_49, V.Undef, o_2862, Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), ((V)("#6f6a64")));
if (Truthy(HE_2873)) {
V TL_2883 = default;
V SP_2884 = default;
V SPd_2885 = default;
V CK_2886 = default;
V CP_2887 = default;
V xs_2888 = default;
V zs_2889 = default;
TL_2883 = InvokeC(Arr(((V)("#7c766e")), ((V)("#635d56")), ((V)("#746d64")), ((V)("#5c5751")), ((V)("#6b655d"))), "map", ref _mc2898[227], Fn((V _arrowThis2897, int _argc2890, V c_2896, V _a2893, V _a2894, V _a2895, V[] _rest2891) => {
return Call(dec_44, V.Undef, c_2896, Lit(ref _sh[165], _ln[165], ((V)(0.55))));
}, 1, "", true));
SP_2884 = Call(dec_44, V.Undef, ((V)("#8f8a82")), Lit(ref _sh[166], _ln[166], ((V)(0.6))));
SPd_2885 = Call(dec_44, V.Undef, ((V)("#45413c")), Lit(ref _sh[167], _ln[167], ((V)(0.6))));
CK_2886 = Call(dec_44, V.Undef, ((V)("#2e2b28")), Lit(ref _sh[168], _ln[168], ((V)(0.85))));
CP_2887 = Call(dec_44, V.Undef, ((V)("#a8a299")), Lit(ref _sh[169], _ln[169], ((V)(0.85))));
xs_2888 = Arr(((V)((-64D))), ((V)((-48D))), ((V)((-32D))), ((V)((-16D))), ((V)(0D)), ((V)(16D)), ((V)(32D)), ((V)(48D)), ((V)(64D)));
zs_2889 = Arr(((V)((-15D))), ((V)((-5D))), ((V)(4D)), ((V)(13D)), ((V)(23D)));
InvokeC(InvokeC(xs_2888, "slice", ref _mc2898[231], ((V)(0D)), ((V)((-1D)))), "forEach", ref _mc2898[232], Fn((V _arrowThis2907, int _argc2899, V x0_2905, V i_2906, V _a2903, V _a2904, V[] _rest2900) => {
MC[] _mc2920 = _mc;
return InvokeC(InvokeC(zs_2889, "slice", ref _mc2920[229], ((V)(0D)), ((V)((-1D)))), "forEach", ref _mc2920[230], Fn((V _arrowThis2916, int _argc2908, V z0_2914, V j_2915, V _a2912, V _a2913, V[] _rest2909) => {
MC[] _mc2919 = _mc;
V x1_2917 = default;
V z1_2918 = default;
x1_2917 = GetK(xs_2888, Add(i_2906, ((V)(1D))));
z1_2918 = GetK(zs_2889, Add(j_2915, ((V)(1D))));
InvokeC(GetIdx(TL_2883, (((ToNum(i_2906) * 3D) + (ToNum(j_2915) * 7D)) % 5D)), "poly", ref _mc2919[228], Arr(Arr(Add(x0_2905, ((V)(0.3))), ((V)(HY_2868)), Add(z0_2914, ((V)(0.3)))), Arr(((V)((ToNum(x1_2917) - 0.3))), ((V)(HY_2868)), Add(z0_2914, ((V)(0.3)))), Arr(((V)((ToNum(x1_2917) - 0.3))), ((V)(HY_2868)), ((V)((ToNum(z1_2918) - 0.3)))), Arr(Add(x0_2905, ((V)(0.3))), ((V)(HY_2868)), ((V)((ToNum(z1_2918) - 0.3))))), Y3_40);
return default;
}, 2, "", true));
}, 2, "", true));
Call(speck_55, V.Undef, SP_2884, ((V)(70D)), FnTup((V _arrowThis2929, int _argc2921, V u_2927, V v_2928, V _a2925, V _a2926, V[] _rest2922) => {
return new Tup(((V)(((-63D) + (ToNum(u_2927) * 126D)))), ((V)(HY_2868)), ((V)(((-14D) + (ToNum(v_2928) * 36D)))));
}, 2, "", true), Y3_40, ((V)(0.15)), ((V)(0.4)), R_2864);
Call(speck_55, V.Undef, SPd_2885, ((V)(50D)), FnTup((V _arrowThis2938, int _argc2930, V u_2936, V v_2937, V _a2934, V _a2935, V[] _rest2931) => {
return new Tup(((V)(((-63D) + (ToNum(u_2936) * 126D)))), ((V)(HY_2868)), ((V)(((-14D) + (ToNum(v_2937) * 36D)))));
}, 2, "", true), Y3_40, ((V)(0.12)), ((V)(0.35)), R_2864);
Call(speck_55, V.Undef, SPd_2885, ((V)(24D)), FnTup((V _arrowThis2947, int _argc2939, V u_2945, V v_2946, V _a2943, V _a2944, V[] _rest2940) => {
return new Tup(((V)(((-63D) + (ToNum(u_2945) * 126D)))), ((V)((0.5 + (ToNum(v_2946) * 3D)))), ((V)(23D)));
}, 2, "", true), Z3_41, ((V)(0.15)), ((V)(0.4)), R_2864);
InvokeC(CK_2886, "line", ref _mc2898[233], Arr(Arr(((V)(6D)), ((V)(HY_2868)), ((V)(22.6))), Arr(((V)(8.4)), ((V)(HY_2868)), ((V)(20D))), Arr(((V)(7.6)), ((V)(HY_2868)), ((V)(17.6))), Arr(((V)(10.4)), ((V)(HY_2868)), ((V)(15.2))), Arr(((V)(11.2)), ((V)(HY_2868)), ((V)(13.4)))), Y3_40, ((V)(0.24)), ((V)(1D)));
InvokeC(InvokeC(CP_2887, "poly", ref _mc2898[234], Arr(Arr(((V)(47.7)), ((V)(HY_2868)), ((V)(22.7))), Arr(((V)(44.6)), ((V)(HY_2868)), ((V)(22.7))), Arr(((V)(45.6)), ((V)(HY_2868)), ((V)(21.4))), Arr(((V)(47.7)), ((V)(HY_2868)), ((V)(20.6)))), Y3_40), "poly", ref _mc2898[235], Arr(Arr(((V)(47.7)), ((V)(3.6)), ((V)(23D))), Arr(((V)(44.6)), ((V)(3.6)), ((V)(23D))), Arr(((V)(45.6)), ((V)(2.4)), ((V)(23D))), Arr(((V)(47.7)), ((V)(2D)), ((V)(23D)))), Z3_41);
Call(on_2863, V.Undef, HE_2873, InvokeC(TL_2883, "concat", ref _mc2898[236], Arr(SP_2884, SPd_2885, CK_2886, CP_2887, Call(ball_13, V.Undef, ((V)((-18D))), ((V)((HY_2868 + 1.35))), ((V)(9D)), ((V)(1.5)), ((V)("#f2efe6")), Call(F__26, V.Undef, Lit(ref _sh[170], _ln[170], ((V)(3D)), ((V)(8D)), ((V)(0.85))))))));
}
PLf_2874 = Call(at_49, V.Undef, o_2862, Arr(((V)((-43D))), ((V)(20D)), ((V)(1D))), MO_2866);
PRt_2875 = Call(at_49, V.Undef, o_2862, Arr(((V)(43D)), ((V)(20D)), ((V)(1D))), MO_2866);
LT_2876 = Call(at_49, V.Undef, o_2862, Arr(((V)(0D)), ((V)(60D)), ((V)(0D))), MO_2866);
if (Truthy(LT_2876)) {
V SM_2948 = default;
V SL_2949 = default;
V NL_2950 = default;
V FD_2951 = default;
V LB_2952 = default;
V BC2_2953 = default;
V RDt_2954 = default;
SM_2948 = Call(dec_44, V.Undef, ((V)("#4a3226")), Lit(ref _sh[171], _ln[171], ((V)(0.55))));
SL_2949 = Call(dec_44, V.Undef, ((V)("#f0dcc6")), Lit(ref _sh[172], _ln[172], ((V)(0.45))));
NL_2950 = Call(dec_44, V.Undef, ((V)("#8d8780")));
FD_2951 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[173], _ln[173], ((V)(0.1))));
Call(spot_46, V.Undef, FD_2951, Arr(((V)((-30D))), ((V)(62D)), ((V)(ZB_2871))), Z3_41, ((V)(18D)), ((V)(8D)), ((V)(0.2)), ((V)(14D)));
Call(spot_46, V.Undef, FD_2951, Arr(((V)((-22D))), ((V)(64D)), ((V)(ZB_2871))), Z3_41, ((V)(9D)), ((V)(4D)), ((V)((-0.1))), ((V)(12D)));
Call(seg_56, V.Undef, SM_2948, Arr(((V)(8D)), ((V)((OY_2867 + 0.4))), ((V)(ZB_2871))), Arr(((V)(8D)), ((V)((MY_2869 - 0.4))), ((V)(ZB_2871))), Z3_41, ((V)(0.25)));
Call(seg_56, V.Undef, SL_2949, Arr(((V)(8.35)), ((V)((OY_2867 + 0.4))), ((V)(ZB_2871))), Arr(((V)(8.35)), ((V)((MY_2869 - 0.4))), ((V)(ZB_2871))), Z3_41, ((V)(0.15)));
InvokeC(Arr(((V)((OY_2867 + 2D))), ((V)((OY_2867 + 9.5))), ((V)((OY_2867 + 17D))), ((V)((OY_2867 + 24.5)))), "forEach", ref _mc2898[237], Fn((V _arrowThis2962, int _argc2955, V y_2961, V _a2958, V _a2959, V _a2960, V[] _rest2956) => {
Call(spot_46, V.Undef, NL_2950, Arr(((V)(8.9)), y_2961, ((V)(ZB_2871))), Z3_41, ((V)(0.32)), ((V)(0.32)), ((V)(0D)), ((V)(6D)));
Call(spot_46, V.Undef, NL_2950, Arr(((V)((-58.6))), y_2961, ((V)(ZB_2871))), Z3_41, ((V)(0.32)), ((V)(0.32)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
LB_2952 = Call(dec_44, V.Undef, ((V)("#f4f0e6")));
BC2_2953 = Call(dec_44, V.Undef, ((V)("#2a2d34")));
RDt_2954 = Call(dec_44, V.Undef, ((V)("#d9483b")));
InvokeC(LB_2952, "poly", ref _mc2898[238], Arr(Arr(((V)(44D)), ((V)(57D)), ((V)((-15D)))), Arr(((V)(30D)), ((V)(57D)), ((V)((-15D)))), Arr(((V)(30D)), ((V)(66D)), ((V)((-15D)))), Arr(((V)(44D)), ((V)(66D)), ((V)((-15D))))), mZ_2872);
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis2970, int _argc2963, V i_2969, V _a2966, V _a2967, V _a2968, V[] _rest2964) => {
return Call(seg_56, V.Undef, BC2_2953, Arr(((V)((42.8 - (ToNum(i_2969) * 0.5)))), ((V)(58D)), ((V)((-15D)))), Arr(((V)((42.8 - (ToNum(i_2969) * 0.5)))), ((V)(61D)), ((V)((-15D)))), mZ_2872, ((V)((NumTruthy((ToNum(i_2969) % 3D)) ? 0.14 : 0.28))));
}, 1, "", true));
Call(seg_56, V.Undef, RDt_2954, Arr(((V)(43D)), ((V)(64.6)), ((V)((-15D)))), Arr(((V)(35D)), ((V)(64.6)), ((V)((-15D)))), mZ_2872, ((V)(0.8)));
Call(seg_56, V.Undef, BC2_2953, Arr(((V)(43D)), ((V)(62.7)), ((V)((-15D)))), Arr(((V)(33D)), ((V)(62.7)), ((V)((-15D)))), mZ_2872, ((V)(0.3)));
Call(on_2863, V.Undef, LT_2876, Arr(FD_2951, SM_2948, SL_2949, NL_2950, LB_2952, BC2_2953, RDt_2954));
}
star_2877 = Fn((V _arrowThis2982, int _argc2971, V D_2977, V c_2978, V r1_2979, V r2_2980, V[] _rest2972) => {
MC[] _mc2993 = _mc;
V rot_2981 = default;
rot_2981 = (_argc2971 > 4 ? _rest2972[0] : V.Undef);
return InvokeC(D_2977, "poly", ref _mc2993[239], Call(rep_28, V.Undef, ((V)(10D)), FnTup((V _arrowThis2990, int _argc2983, V i_2989, V _a2986, V _a2987, V _a2988, V[] _rest2984) => {
V a_2991 = default;
V r_2992 = default;
a_2991 = Add(rot_2981, ((V)(((ToNum(i_2989) * PI_17) / 5D))));
r_2992 = (NumTruthy((ToNum(i_2989) % 2D)) ? r2_2980 : r1_2979);
return new Tup(Add(GetI(c_2978, 0), ((V)((FdLibm.Sin(ToNum(a_2991)) * ToNum(r_2992))))), Add(GetI(c_2978, 1), ((V)((FdLibm.Cos(ToNum(a_2991)) * ToNum(r_2992))))), GetI(c_2978, 2));
return default;
}, 1, "", true)), Z3_41);
}, 5, "", true);
InvokeC(Arr(Arr(PLf_2874, ((V)((-1D)))), Arr(PRt_2875, ((V)(1D)))), "forEach", ref _mc2898[242], Fn((V _arrowThis3005, int _argc2994, V _a2996, V _a2997, V _a2998, V _a2999, V[] _rest2995) => {
MC[] _mc3017 = _mc;
V NL_3006 = default;
V SC_3007 = default;
V L2_3008 = default;
V P_3002 = default;
V s_3004 = default;
{ V _t3000 = ListOf(_a2996);
{ V _t3001 = GetIdx(_t3000, 0D);
P_3002 = _t3001; }
{ V _t3003 = GetIdx(_t3000, 1D);
s_3004 = _t3003; }
}
if (!(Truthy(P_3002))) {
return default;
}
NL_3006 = Call(dec_44, V.Undef, ((V)("#8d8780")));
SC_3007 = Call(dec_44, V.Undef, ((V)("#f2d8c4")), Lit(ref _sh[174], _ln[174], ((V)(0.38))));
InvokeC(Arr(((V)(8D)), ((V)(20D)), ((V)(32D)), ((V)(42D))), "forEach", ref _mc3017[240], Fn((V _arrowThis3016, int _argc3009, V y_3015, V _a3012, V _a3013, V _a3014, V[] _rest3010) => {
return Call(spot_46, V.Undef, NL_3006, Arr(((V)((ToNum(s_3004) * 58.6))), y_3015, ((V)(ZB_2871))), Z3_41, ((V)(0.32)), ((V)(0.32)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis3024, int _argc3018, V _a3020, V _a3021, V _a3022, V _a3023, V[] _rest3019) => {
double x_3025 = 0;
double y_3026 = 0;
double a_3027 = 0;
double L_3028 = 0;
x_3025 = (ToNum(s_3004) * (30D + (ToNum(Call(R_2864, V.Undef)) * 28D)));
y_3026 = (5D + (ToNum(Call(R_2864, V.Undef)) * 9D));
a_3027 = ((ToNum(Call(R_2864, V.Undef)) - 0.5) * 0.5);
L_3028 = (1.5 + (ToNum(Call(R_2864, V.Undef)) * 3D));
Call(seg_56, V.Undef, SC_3007, Arr(((V)(x_3025)), ((V)(y_3026)), ((V)(ZB_2871))), Arr(((V)((x_3025 + (FdLibm.Cos(a_3027) * L_3028)))), ((V)((y_3026 + (FdLibm.Sin(a_3027) * L_3028)))), ((V)(ZB_2871))), Z3_41, ((V)(0.25)));
return default;
}, 0, "", true));
L2_3008 = Arr(SC_3007, NL_3006);
if (LtN(s_3004, 0D)) {
V SH2_3029 = default;
V ST2_3030 = default;
SH2_3029 = Call(dec_44, V.Undef, ((V)("#c99a1a")), Lit(ref _sh[175], _ln[175], ((V)(0.7))));
ST2_3030 = Call(dec_44, V.Undef, ((V)("#f2c230")));
Call(star_2877, V.Undef, SH2_3029, Arr(((V)((-47.8))), ((V)(27.8)), ((V)(ZB_2871))), ((V)(2.6)), ((V)(1.15)), ((V)(0.15)));
Call(star_2877, V.Undef, ST2_3030, Arr(((V)((-48D))), ((V)(28D)), ((V)((ZB_2871 + 0.02)))), ((V)(2.3)), ((V)(1D)), ((V)(0.15)));
InvokeC(L2_3008, "push", ref _mc3017[241], SH2_3029, ST2_3030);
}
Call(on_2863, V.Undef, P_3002, L2_3008);
return default;
}, 1, "", true));
side_2878 = Fn((V _arrowThis3042, int _argc3031, V P_3037, V sx_3038, V y0_3039, V y1_3040, V[] _rest3032) => {
MC[] _mc3068 = _mc;
V n_3043 = default;
double x_3044 = 0;
V S1_3045 = default;
V S2_3046 = default;
V ED_3047 = default;
V SR_3048 = default;
V SS_3049 = default;
V f_3050 = default;
V z0_3041 = default;
z0_3041 = (_argc3031 > 4 ? _rest3032[0] : V.Undef);
if (!(Truthy(P_3037))) {
return default;
}
n_3043 = Call(mul_36, V.Undef, X3_39, sx_3038);
x_3044 = (ToNum(sx_3038) * 60D);
S1_3045 = Call(dec_44, V.Undef, ((V)("#b6a68c")), Lit(ref _sh[176], _ln[176], ((V)(0.6))));
S2_3046 = Call(dec_44, V.Undef, ((V)("#efe6d6")), Lit(ref _sh[177], _ln[177], ((V)(0.6))));
ED_3047 = Call(dec_44, V.Undef, ((V)("#f6f1e8")));
SR_3048 = Call(dec_44, V.Undef, ((V)("#8d8780")));
SS_3049 = Call(dec_44, V.Undef, ((V)("#4a4540")));
f_3050 = FnTup((V _arrowThis3059, int _argc3051, V u_3057, V v_3058, V _a3055, V _a3056, V[] _rest3052) => {
return new Tup(((V)(x_3044)), Add(Add(y0_3039, ((V)(0.5))), ((V)((ToNum(u_3057) * ((ToNum(y1_3040) - ToNum(y0_3039)) - 1D))))), Add(Add(z0_3041, ((V)(0.5))), ((V)((ToNum(v_3058) * ((ZF_2870 - ToNum(z0_3041)) - 1D))))));
}, 2, "", true);
Call(speck_55, V.Undef, S1_3045, ((V)(30D)), f_3050, n_3043, ((V)(0.12)), ((V)(0.35)), R_2864);
Call(speck_55, V.Undef, S2_3046, ((V)(20D)), f_3050, n_3043, ((V)(0.12)), ((V)(0.3)), R_2864);
Call(seg_56, V.Undef, ED_3047, Arr(((V)(x_3044)), Add(y0_3039, ((V)(0.2))), ((V)((ZF_2870 - 0.25)))), Arr(((V)(x_3044)), ((V)((ToNum(y1_3040) - 0.2))), ((V)((ZF_2870 - 0.25)))), n_3043, ((V)(0.4)));
InvokeC(Arr(Add(y0_3039, ((V)(4D))), ((V)((ToNum(y1_3040) - 4D)))), "forEach", ref _mc3068[243], Fn((V _arrowThis3067, int _argc3060, V y_3066, V _a3063, V _a3064, V _a3065, V[] _rest3061) => {
Call(spot_46, V.Undef, SR_3048, Arr(((V)(x_3044)), y_3066, ((V)(0D))), n_3043, ((V)(0.5)), ((V)(0.5)), ((V)(0D)), ((V)(8D)));
Call(seg_56, V.Undef, SS_3049, Arr(((V)(x_3044)), ((V)((ToNum(y_3066) - 0.4))), ((V)(0.3))), Arr(((V)(x_3044)), Add(y_3066, ((V)(0.4))), ((V)((-0.3)))), n_3043, ((V)(0.14)));
return default;
}, 1, "", true));
Call(on_2863, V.Undef, P_3037, Arr(S1_3045, S2_3046, ED_3047, SR_3048, SS_3049));
return default;
}, 5, "", true);
Call(side_2878, V.Undef, PLf_2874, ((V)((-1D))), ((V)(HY_2868)), ((V)(OY_2867)), ((V)((-13D))));
Call(side_2878, V.Undef, LT_2876, ((V)((-1D))), ((V)(OY_2867)), ((V)(MY_2869)), ((V)((-15D))));
Call(side_2878, V.Undef, PRt_2875, ((V)(1D)), ((V)(HY_2868)), ((V)(OY_2867)), ((V)((-13D))));
Call(side_2878, V.Undef, LT_2876, ((V)(1D)), ((V)(OY_2867)), ((V)(MY_2869)), ((V)((-15D))));
BK_2879 = Call(at_49, V.Undef, o_2862, Arr(((V)(0D)), ((V)(20D)), ((V)((-14D)))), ((V)("#1e1c1b")));
if (Truthy(BK_2879)) {
V AR_3069 = default;
V DU_3070 = default;
V SC_3071 = default;
AR_3069 = Call(dec_44, V.Undef, ((V)("#cfc6b6")), Lit(ref _sh[178], _ln[178], ((V)(0.85))));
DU_3070 = Call(dec_44, V.Undef, ((V)("#5a5550")), Lit(ref _sh[179], _ln[179], ((V)(0.35))));
SC_3071 = Call(dec_44, V.Undef, ((V)("#77716a")), Lit(ref _sh[180], _ln[180], ((V)(0.4))));
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _mc2898[245], Fn((V _arrowThis3079, int _argc3072, V x_3078, V _a3075, V _a3076, V _a3077, V[] _rest3073) => {
MC[] _mc3080 = _mc;
InvokeC(AR_3069, "poly", ref _mc3080[244], Arr(Arr(x_3078, ((V)(36D)), ((V)((-15D)))), Arr(((V)((ToNum(x_3078) - 3D))), ((V)(31D)), ((V)((-15D)))), Arr(((V)((ToNum(x_3078) - 1.2))), ((V)(31D)), ((V)((-15D)))), Arr(((V)((ToNum(x_3078) - 1.2))), ((V)(26D)), ((V)((-15D)))), Arr(Add(x_3078, ((V)(1.2))), ((V)(26D)), ((V)((-15D)))), Arr(Add(x_3078, ((V)(1.2))), ((V)(31D)), ((V)((-15D)))), Arr(Add(x_3078, ((V)(3D))), ((V)(31D)), ((V)((-15D))))), mZ_2872);
Call(seg_56, V.Undef, AR_3069, Arr(((V)((ToNum(x_3078) - 4.4))), ((V)(23.4)), ((V)((-15D)))), Arr(Add(x_3078, ((V)(4.4))), ((V)(23.4)), ((V)((-15D)))), mZ_2872, ((V)(0.6)));
Call(seg_56, V.Undef, AR_3069, Arr(((V)((ToNum(x_3078) - 3.4))), ((V)(21.8)), ((V)((-15D)))), Arr(Add(x_3078, ((V)(3.4))), ((V)(21.8)), ((V)((-15D)))), mZ_2872, ((V)(0.5)));
return default;
}, 1, "", true));
Call(speck_55, V.Undef, DU_3070, ((V)(18D)), FnTup((V _arrowThis3089, int _argc3081, V u_3087, V v_3088, V _a3085, V _a3086, V[] _rest3082) => {
return new Tup(((V)(((-24D) + (ToNum(u_3087) * 48D)))), ((V)(((HY_2868 + 0.8) + (ToNum(v_3088) * 10D)))), ((V)((-13D))));
}, 2, "", true), Z3_41, ((V)(0.6)), ((V)(1.6)), R_2864);
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis3096, int _argc3090, V _a3092, V _a3093, V _a3094, V _a3095, V[] _rest3091) => {
double x_3097 = 0;
double y_3098 = 0;
double a_3099 = 0;
double L_3100 = 0;
x_3097 = ((-22D) + (ToNum(Call(R_2864, V.Undef)) * 44D));
y_3098 = ((HY_2868 + 2D) + (ToNum(Call(R_2864, V.Undef)) * 30D));
a_3099 = ((ToNum(Call(R_2864, V.Undef)) - 0.5) * 1.2);
L_3100 = (1.5 + (ToNum(Call(R_2864, V.Undef)) * 3D));
Call(seg_56, V.Undef, SC_3071, Arr(((V)(x_3097)), ((V)(y_3098)), ((V)((-13D)))), Arr(((V)((x_3097 + (FdLibm.Cos(a_3099) * L_3100)))), ((V)((y_3098 + (FdLibm.Sin(a_3099) * L_3100)))), ((V)((-13D)))), Z3_41, ((V)(0.2)));
return default;
}, 0, "", true));
Call(on_2863, V.Undef, BK_2879, Arr(DU_3070, SC_3071, AR_3069));
}
MT_2880 = Call(at_49, V.Undef, o_2862, Arr(((V)(0D)), ((V)((MY_2869 + 2D))), ((V)(2D))), ((V)("#a87a4e")));
if (Truthy(MT_2880)) {
double yT_3101 = 0;
V G1_3102 = default;
V G2_3103 = default;
V KN_3104 = default;
V KR_3105 = default;
V WR_3106 = default;
V SC_3107 = default;
V WX_3108 = default;
V BN_3109 = default;
yT_3101 = (MY_2869 + 4D);
G1_3102 = Call(dec_44, V.Undef, ((V)("#7a5232")), Lit(ref _sh[181], _ln[181], ((V)(0.5))));
G2_3103 = Call(dec_44, V.Undef, ((V)("#c99c66")), Lit(ref _sh[182], _ln[182], ((V)(0.45))));
KN_3104 = Call(dec_44, V.Undef, ((V)("#4a2e18")), Lit(ref _sh[183], _ln[183], ((V)(0.8))));
KR_3105 = Call(dec_44, V.Undef, ((V)("#7a5232")), Lit(ref _sh[184], _ln[184], ((V)(0.5))));
WR_3106 = Call(dec_44, V.Undef, ((V)("#6a4528")), Lit(ref _sh[185], _ln[185], ((V)(0.35))));
SC_3107 = Call(dec_44, V.Undef, ((V)("#e0bb88")), Lit(ref _sh[186], _ln[186], ((V)(0.5))));
WX_3108 = Call(dec_44, V.Undef, ((V)("#f4e9d0")));
BN_3109 = Call(dec_44, V.Undef, ((V)("#2e1c10")), Lit(ref _sh[187], _ln[187], ((V)(0.55))));
Call(grainX_54, V.Undef, G1_3102, G2_3103, ((V)((-64.6))), ((V)(64.6)), ((V)(yT_3101)), ((V)((-15.6))), ((V)(19.6)), ((V)(14D)), R_2864, ((V)(0.32)));
InvokeC(Arr(Arr(((V)((-18D))), ((V)(10D)), ((V)(1.1))), Arr(((V)(44D)), ((V)((-6D))), ((V)(0.8)))), "forEach", ref _mc2898[248], Fn((V _arrowThis3123, int _argc3110, V _a3112, V _a3113, V _a3114, V _a3115, V[] _rest3111) => {
MC[] _mc3141 = _mc;
V x_3118 = default;
V z_3120 = default;
V a_3122 = default;
{ V _t3116 = ListOf(_a3112);
{ V _t3117 = GetIdx(_t3116, 0D);
x_3118 = _t3117; }
{ V _t3119 = GetIdx(_t3116, 1D);
z_3120 = _t3119; }
{ V _t3121 = GetIdx(_t3116, 2D);
a_3122 = _t3121; }
}
Call(spot_46, V.Undef, KN_3104, Arr(x_3118, ((V)(yT_3101)), z_3120), Y3_40, a_3122, ((V)(0.6)), ((V)(0.1)), ((V)(10D)));
InvokeC(Arr(((V)(1.8)), ((V)(2.8))), "forEach", ref _mc3141[247], Fn((V _arrowThis3131, int _argc3124, V k_3130, V _a3127, V _a3128, V _a3129, V[] _rest3125) => {
MC[] _mc3140 = _mc;
return InvokeC(KR_3105, "line", ref _mc3140[246], Call(wv_43, V.Undef, ((V)(18D)), FnTup((V _arrowThis3139, int _argc3132, V t_3138, V _a3135, V _a3136, V _a3137, V[] _rest3133) => {
return new Tup(Add(x_3118, ((V)(((FdLibm.Cos(((ToNum(t_3138) * 2D) * PI_17)) * ToNum(a_3122)) * ToNum(k_3130))))), ((V)(yT_3101)), Add(z_3120, ((V)(((FdLibm.Sin(((ToNum(t_3138) * 2D) * PI_17)) * 0.78) * ToNum(k_3130))))));
}, 1, "", true)), Y3_40, ((V)(0.2)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(ringY_51, V.Undef, WR_3106, ((V)((-6D))), ((V)((-4D))), ((V)(3.4)), ((V)(yT_3101)), ((V)(0.45)), ((V)(28D)));
Call(ringY_51, V.Undef, WR_3106, ((V)((-4.6))), ((V)((-3.2))), ((V)(3.3)), ((V)(yT_3101)), ((V)(0.2)), ((V)(28D)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis3148, int _argc3142, V _a3144, V _a3145, V _a3146, V _a3147, V[] _rest3143) => {
double x_3149 = 0;
double z_3150 = 0;
double a_3151 = 0;
double L_3152 = 0;
x_3149 = ((-60D) + (ToNum(Call(R_2864, V.Undef)) * 120D));
z_3150 = ((-12D) + (ToNum(Call(R_2864, V.Undef)) * 28D));
a_3151 = ((ToNum(Call(R_2864, V.Undef)) - 0.5) * 0.6);
L_3152 = (2D + (ToNum(Call(R_2864, V.Undef)) * 4D));
Call(seg_56, V.Undef, SC_3107, Arr(((V)(x_3149)), ((V)(yT_3101)), ((V)(z_3150))), Arr(((V)((x_3149 + (FdLibm.Cos(a_3151) * L_3152)))), ((V)(yT_3101)), ((V)((z_3150 + (FdLibm.Sin(a_3151) * L_3152))))), Y3_40, ((V)(0.18)));
return default;
}, 0, "", true));
InvokeC(WX_3108, "poly", ref _mc2898[249], Call(rep_28, V.Undef, ((V)(12D)), FnTup((V _arrowThis3160, int _argc3153, V i_3159, V _a3156, V _a3157, V _a3158, V[] _rest3154) => {
double a_3161 = 0;
double r_3162 = 0;
a_3161 = (((ToNum(i_3159) / 12D) * 2D) * PI_17);
r_3162 = ((3.1 + (NumTruthy((ToNum(i_3159) % 3D)) ? 0.4 : (-0.3))) + (SEqN(i_3159, 4D) ? 1.4 : 0D));
return new Tup(((V)((26D + (FdLibm.Cos(a_3161) * r_3162)))), ((V)(yT_3101)), ((V)((4D + (FdLibm.Sin(a_3161) * r_3162)))));
return default;
}, 1, "", true)), Y3_40);
Call(spot_46, V.Undef, BN_3109, Arr(((V)(16D)), ((V)(yT_3101)), ((V)(13D))), Y3_40, ((V)(0.7)), ((V)(0.5)), ((V)(0.4)), ((V)(8D)));
InvokeC(G1_3102, "line", ref _mc2898[250], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis3170, int _argc3163, V t_3169, V _a3166, V _a3167, V _a3168, V[] _rest3164) => {
return new Tup(((V)(((-64.6) + (129.2 * ToNum(t_3169))))), ((V)(((MY_2869 + 0.6) + (0.2 * FdLibm.Sin((ToNum(t_3169) * 17D)))))), ((V)(20D)));
}, 1, "", true)), Z3_41, ((V)(0.25)), ((V)(1D)));
InvokeC(G2_3103, "line", ref _mc2898[251], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis3178, int _argc3171, V t_3177, V _a3174, V _a3175, V _a3176, V[] _rest3172) => {
return new Tup(((V)(((-64.6) + (129.2 * ToNum(t_3177))))), ((V)(((MY_2869 + 3.3) + (0.2 * FdLibm.Sin(((ToNum(t_3177) * 13D) + 1D)))))), ((V)(20D)));
}, 1, "", true)), Z3_41, ((V)(0.22)), ((V)(1D)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2898[253], Fn((V _arrowThis3186, int _argc3179, V s_3185, V _a3182, V _a3183, V _a3184, V[] _rest3180) => {
return Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3194, int _argc3187, V k_3193, V _a3190, V _a3191, V _a3192, V[] _rest3188) => {
MC[] _mc3203 = _mc;
return InvokeC(G1_3102, "line", ref _mc3203[252], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis3202, int _argc3195, V t_3201, V _a3198, V _a3199, V _a3200, V[] _rest3196) => {
return new Tup(((V)((ToNum(s_3185) * 65D))), ((V)(((MY_2869 + 0.5) + (ToNum(t_3201) * 3D)))), ((V)((((-14D) + (ToNum(k_3193) * 11D)) + (FdLibm.Sin((ToNum(t_3201) * PI_17)) * 2.4)))));
}, 1, "", true)), Call(mul_36, V.Undef, X3_39, s_3185), ((V)(0.22)));
}, 1, "", true));
}, 1, "", true));
Call(on_2863, V.Undef, MT_2880, Arr(G1_3102, G2_3103, KR_3105, KN_3104, WR_3106, SC_3107, BN_3109, WX_3108));
}
InvokeC(Arr(Arr(((V)(26D)), ((V)(4D)), ((V)(2.2)), ((V)(5D)), ((V)("#f4e9d0")), ((V)("#fffaf0"))), Arr(((V)(32D)), ((V)(7D)), ((V)(1.8)), ((V)(3.2)), ((V)("#e86f8a")), ((V)("#f6a0b4")))), "forEach", ref _mc2898[255], Fn((V _arrowThis3223, int _argc3204, V _a3206, V _a3207, V _a3208, V _a3209, V[] _rest3205) => {
V C_3224 = default;
V DR_3225 = default;
V x_3212 = default;
V z_3214 = default;
V r_3216 = default;
V h_3218 = default;
V col_3220 = default;
V dc_3222 = default;
{ V _t3210 = ListOf(_a3206);
{ V _t3211 = GetIdx(_t3210, 0D);
x_3212 = _t3211; }
{ V _t3213 = GetIdx(_t3210, 1D);
z_3214 = _t3213; }
{ V _t3215 = GetIdx(_t3210, 2D);
r_3216 = _t3215; }
{ V _t3217 = GetIdx(_t3210, 3D);
h_3218 = _t3217; }
{ V _t3219 = GetIdx(_t3210, 4D);
col_3220 = _t3219; }
{ V _t3221 = GetIdx(_t3210, 5D);
dc_3222 = _t3221; }
}
C_3224 = Call(at_49, V.Undef, o_2862, Arr(x_3212, ((V)(((MY_2869 + 4D) + (ToNum(h_3218) / 2D)))), z_3214), col_3220);
if (!(Truthy(C_3224))) {
return default;
}
DR_3225 = Call(dec_44, V.Undef, dc_3222, Lit(ref _sh[188], _ln[188], ((V)(0.95))));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis3233, int _argc3226, V i_3232, V _a3229, V _a3230, V _a3231, V[] _rest3227) => {
MC[] _mc3245 = _mc;
double a_3234 = 0;
double L_3235 = 0;
V e_3236 = default;
a_3234 = ((0.3 + (ToNum(i_3232) * 1.25)) + (ToNum(Call(R_2864, V.Undef)) * 0.4));
L_3235 = (1D + ((ToNum(Call(R_2864, V.Undef)) * ToNum(h_3218)) * 0.55));
e_3236 = Arr(Add(x_3212, ((V)((FdLibm.Cos(a_3234) * ToNum(r_3216))))), ((V)(((ToNum(Add(((V)((MY_2869 + 4D))), h_3218)) - 0.1) - L_3235))), Add(z_3214, ((V)((FdLibm.Sin(a_3234) * ToNum(r_3216))))));
InvokeC(DR_3225, "line", ref _mc3245[254], Call(wv_43, V.Undef, ((V)(4D)), FnTup((V _arrowThis3244, int _argc3237, V t_3243, V _a3240, V _a3241, V _a3242, V[] _rest3238) => {
return new Tup(Add(x_3212, ((V)((FdLibm.Cos(a_3234) * ToNum(r_3216))))), ((V)(((ToNum(Add(((V)((MY_2869 + 4D))), h_3218)) - 0.1) - (ToNum(t_3243) * L_3235)))), Add(z_3214, ((V)((FdLibm.Sin(a_3234) * ToNum(r_3216))))));
}, 1, "", true)), Call(cN_42, V.Undef, ((V)(a_3234))), ((V)(0.5)));
Call(spot_46, V.Undef, DR_3225, e_3236, Call(cN_42, V.Undef, ((V)(a_3234))), ((V)(0.32)), ((V)(0.38)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
Call(on_2863, V.Undef, C_3224, Arr(DR_3225));
return default;
}, 1, "", true));
HT_2881 = Call(at_49, V.Undef, o_2862, Arr(((V)(0D)), ((V)((HY_2868 + 10D))), ((V)((-1D)))), ((V)("#ece6da")));
if (Truthy(HT_2881)) {
double yT_3246 = 0;
V YL_3247 = default;
V VT_3248 = default;
V TK_3249 = default;
V RDd_3250 = default;
V BD_3251 = default;
V BT2_3252 = default;
V LD_3253 = default;
V WN_3254 = default;
V WT_3255 = default;
yT_3246 = (HY_2868 + 20D);
YL_3247 = Call(dec_44, V.Undef, ((V)("#c9a868")), Lit(ref _sh[189], _ln[189], ((V)(0.25))));
VT_3248 = Call(dec_44, V.Undef, ((V)("#8a847a")), Lit(ref _sh[190], _ln[190], ((V)(0.85))));
TK_3249 = Call(dec_44, V.Undef, ((V)("#5a5650")));
RDd_3250 = Call(dec_44, V.Undef, ((V)("#d9483b")));
BD_3251 = Call(dec_44, V.Undef, ((V)("#b9bec4")));
BT2_3252 = Call(dec_44, V.Undef, ((V)("#3a3a3e")), Lit(ref _sh[191], _ln[191], ((V)(0.8))));
LD_3253 = Call(dec_44, V.Undef, ((V)("#ff3a2a")), Lit(ref _sh[192], _ln[192], ((V)(1D))));
WN_3254 = Call(dec_44, V.Undef, ((V)("#f2c230")));
WT_3255 = Call(dec_44, V.Undef, ((V)("#2a2a2e")));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis3263, int _argc3256, V i_3262, V _a3259, V _a3260, V _a3261, V[] _rest3257) => {
return Call(seg_56, V.Undef, VT_3248, Arr(((V)((-12D))), ((V)(yT_3246)), ((V)(((-6.4) + (ToNum(i_3262) * 0.8))))), Arr(((V)(12D)), ((V)(yT_3246)), ((V)(((-6.4) + (ToNum(i_3262) * 0.8))))), Y3_40, ((V)(0.4)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis3271, int _argc3264, V i_3270, V _a3267, V _a3268, V _a3269, V[] _rest3265) => {
double a_3272 = 0;
double c_3273 = 0;
double s_3274 = 0;
a_3272 = ((PI_17 * 0.75) + (((ToNum(i_3270) * PI_17) * 1.5) / 8D));
c_3273 = FdLibm.Cos(a_3272);
s_3274 = FdLibm.Sin(a_3272);
Call(seg_56, V.Undef, TK_3249, Arr(((V)((10D + (c_3273 * 2.05)))), ((V)(yT_3246)), ((V)((2D + (s_3274 * 2.05))))), Arr(((V)((10D + (c_3273 * (NumTruthy((ToNum(i_3270) % 4D)) ? 2.5 : 2.8))))), ((V)(yT_3246)), ((V)((2D + (s_3274 * (NumTruthy((ToNum(i_3270) % 4D)) ? 2.5 : 2.8)))))), Y3_40, ((V)(0.16)));
return default;
}, 1, "", true));
Call(spot_46, V.Undef, RDd_3250, Arr(((V)(10D)), ((V)((yT_3246 + 1.4))), ((V)(0.9))), Y3_40, ((V)(0.3)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
Call(spot_46, V.Undef, YL_3247, Arr(((V)(0D)), ((V)(21.8)), ((V)(5D))), Z3_41, ((V)(12D)), ((V)(2D)), ((V)(0D)), ((V)(14D)));
InvokeC(BD_3251, "poly", ref _mc2898[256], Arr(Arr(((V)((-4D))), ((V)(21D)), ((V)(5D))), Arr(((V)(4D)), ((V)(21D)), ((V)(5D))), Arr(((V)(4D)), ((V)(22.8)), ((V)(5D))), Arr(((V)((-4D))), ((V)(22.8)), ((V)(5D)))), Z3_41);
Call(seg_56, V.Undef, BT2_3252, Arr(((V)((-3.2))), ((V)(21.9)), ((V)(5D))), Arr(((V)(1.4)), ((V)(21.9)), ((V)(5D))), Z3_41, ((V)(0.55)));
Call(spot_46, V.Undef, BT2_3252, Arr(((V)(2.8)), ((V)(21.9)), ((V)(5D))), Z3_41, ((V)(0.4)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
Call(spot_46, V.Undef, LD_3253, Arr(((V)(10D)), ((V)(22D)), ((V)(5D))), Z3_41, ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(8D)));
InvokeC(WN_3254, "poly", ref _mc2898[257], Arr(Arr(((V)(14D)), ((V)(10D)), ((V)((-4.2)))), Arr(((V)(14D)), ((V)(10D)), ((V)(1.8))), Arr(((V)(14D)), ((V)(15.4)), ((V)((-1.2))))), X3_39);
Call(seg_56, V.Undef, WT_3255, Arr(((V)(14D)), ((V)(11.9)), ((V)((-1.2)))), Arr(((V)(14D)), ((V)(13.9)), ((V)((-1.2)))), X3_39, ((V)(0.4)));
Call(spot_46, V.Undef, WT_3255, Arr(((V)(14D)), ((V)(11D)), ((V)((-1.2)))), X3_39, ((V)(0.24)), ((V)(0.24)), ((V)(0D)), ((V)(6D)));
Call(on_2863, V.Undef, HT_2881, Arr(YL_3247, VT_3248, TK_3249, RDd_3250, BD_3251, BT2_3252, LD_3253, WN_3254, WT_3255));
}
GR_2882 = Call(at_49, V.Undef, o_2862, Arr(((V)(0D)), ((V)((HY_2868 + 9D))), ((V)(5.3))), ((V)("#2b2b2e")), ((V)(0.6)), ((V)(1D)));
if (Truthy(GR_2882)) {
V GW_3275 = default;
GW_3275 = Call(dec_44, V.Undef, ((V)("#a9aeb4")), Lit(ref _sh[193], _ln[193], ((V)(0.9))));
Call(rep_28, V.Undef, ((V)(11D)), Fn((V _arrowThis3283, int _argc3276, V i_3282, V _a3279, V _a3280, V _a3281, V[] _rest3277) => {
return Call(seg_56, V.Undef, GW_3275, Arr(((V)(((-10D) + (ToNum(i_3282) * 2D)))), ((V)((HY_2868 + 3.4))), ((V)(5.66))), Arr(((V)(((-10D) + (ToNum(i_3282) * 2D)))), ((V)((HY_2868 + 15.6))), ((V)(5.66))), Z3_41, ((V)(0.22)));
}, 1, "", true));
Call(seg_56, V.Undef, GW_3275, Arr(((V)((-10.6))), ((V)((HY_2868 + 9.5))), ((V)(5.66))), Arr(((V)(10.6)), ((V)((HY_2868 + 9.5))), ((V)(5.66))), Z3_41, ((V)(0.3)));
Call(on_2863, V.Undef, GR_2882, Arr(GW_3275));
}
return default;
}, 3, "", true)), ref _ic58[67]);
SetC(N_16, "mantel24", Call(ext_50, V.Undef, ((V)("mantel23")), Fn((V _arrowThis3293, int _argc3284, V o_3290, V on_3291, V R_3292, V _a3289, V[] _rest3285) => {
MC[] _mc3340 = _mc;
V PNT_3294 = default;
V PL2_3295 = default;
V SL_3296 = default;
double ZF_3297 = 0;
V HR_3298 = default;
V slate_3299 = default;
V FB_3300 = default;
V MP_3301 = default;
V RT_3302 = default;
V PM_3303 = default;
V nF_3304 = default;
V MF_3305 = default;
V FRb_3306 = default;
V SH_3307 = default;
PNT_3294 = ((V)("#f4f1ea"));
PL2_3295 = Call(mix_15, V.Undef, PNT_3294, ((V)("#ffffff")), ((V)(0.4)));
SL_3296 = ((V)("#2c2e33"));
ZF_3297 = 20D;
HR_3298 = Call(at_49, V.Undef, o_3290, Arr(((V)(0D)), ((V)(1.5)), ((V)(6D))), ((V)("#18191c")));
if (Truthy(HR_3298)) {
V W1_3308 = default;
V G1_3309 = default;
V G2_3310 = default;
V AS_3311 = default;
V RF_3312 = default;
V ft_3313 = default;
V ff_3314 = default;
W1_3308 = Call(dec_44, V.Undef, ((V)("#d8dce0")), Lit(ref _sh[194], _ln[194], ((V)(0.75))));
G1_3309 = Call(dec_44, V.Undef, ((V)("#5a5e66")), Lit(ref _sh[195], _ln[195], ((V)(0.7))));
G2_3310 = Call(dec_44, V.Undef, ((V)("#34373d")), Lit(ref _sh[196], _ln[196], ((V)(0.8))));
AS_3311 = Call(dec_44, V.Undef, ((V)("#8a8580")), Lit(ref _sh[197], _ln[197], ((V)(0.28))));
RF_3312 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[198], _ln[198], ((V)(0.08))));
ft_3313 = FnTup((V _arrowThis3323, int _argc3315, V u_3321, V v_3322, V _a3319, V _a3320, V[] _rest3316) => {
return new Tup(((V)(((-69D) + (ToNum(u_3321) * 138D)))), ((V)(3D)), ((V)(((-19D) + (ToNum(v_3322) * 50D)))));
}, 2, "", true);
ff_3314 = FnTup((V _arrowThis3332, int _argc3324, V u_3330, V v_3331, V _a3328, V _a3329, V[] _rest3325) => {
return new Tup(((V)(((-69D) + (ToNum(u_3330) * 138D)))), ((V)((0.3 + (ToNum(v_3331) * 2.4)))), ((V)(32D)));
}, 2, "", true);
Call(speck_55, V.Undef, G2_3310, ((V)(60D)), ft_3313, Y3_40, ((V)(0.5)), ((V)(1.3)), R_3292);
Call(speck_55, V.Undef, G1_3309, ((V)(80D)), ft_3313, Y3_40, ((V)(0.15)), ((V)(0.45)), R_3292);
Call(speck_55, V.Undef, W1_3308, ((V)(50D)), ft_3313, Y3_40, ((V)(0.08)), ((V)(0.22)), R_3292);
Call(speck_55, V.Undef, G1_3309, ((V)(30D)), ff_3314, Z3_41, ((V)(0.12)), ((V)(0.35)), R_3292);
Call(speck_55, V.Undef, W1_3308, ((V)(16D)), ff_3314, Z3_41, ((V)(0.08)), ((V)(0.2)), R_3292);
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis3339, int _argc3333, V _a3335, V _a3336, V _a3337, V _a3338, V[] _rest3334) => {
return Call(spot_46, V.Undef, AS_3311, Arr(((V)(((-24D) + (ToNum(Call(R_3292, V.Undef)) * 48D)))), ((V)(3D)), ((V)((12D + (ToNum(Call(R_3292, V.Undef)) * 12D))))), Y3_40, ((V)((2D + (ToNum(Call(R_3292, V.Undef)) * 3D)))), ((V)((1D + (ToNum(Call(R_3292, V.Undef)) * 1.4)))), ((V)(((ToNum(Call(R_3292, V.Undef)) - 0.5) * 0.4))), ((V)(10D)));
}, 0, "", true));
InvokeC(InvokeC(RF_3312, "poly", ref _mc3340[258], Arr(Arr(((V)((-60D))), ((V)(3D)), ((V)(32D))), Arr(((V)((-48D))), ((V)(3D)), ((V)(32D))), Arr(((V)((-38D))), ((V)(3D)), ((V)(22.4))), Arr(((V)((-50D))), ((V)(3D)), ((V)(22.4)))), Y3_40), "poly", ref _mc3340[259], Arr(Arr(((V)(20D)), ((V)(3D)), ((V)(32D))), Arr(((V)(24D)), ((V)(3D)), ((V)(32D))), Arr(((V)(34D)), ((V)(3D)), ((V)(22.4))), Arr(((V)(30D)), ((V)(3D)), ((V)(22.4)))), Y3_40);
Call(on_3291, V.Undef, HR_3298, Arr(G2_3310, G1_3309, W1_3308, AS_3311, RF_3312));
}
slate_3299 = Fn((V _arrowThis3352, int _argc3341, V P_3347, V x0_3348, V x1_3349, V y0_3350, V[] _rest3342) => {
V C1_3353 = default;
V C2_3354 = default;
V RS_3355 = default;
V MI_3356 = default;
double A_3357 = 0;
double n_3358 = 0;
V y1_3351 = default;
y1_3351 = (_argc3341 > 4 ? _rest3342[0] : V.Undef);
if (!(Truthy(P_3347))) {
return default;
}
C1_3353 = Call(dec_44, V.Undef, ((V)("#1c1e22")), Lit(ref _sh[199], _ln[199], ((V)(0.7))));
C2_3354 = Call(dec_44, V.Undef, ((V)("#454951")), Lit(ref _sh[200], _ln[200], ((V)(0.6))));
RS_3355 = Call(dec_44, V.Undef, ((V)("#6e5038")), Lit(ref _sh[201], _ln[201], ((V)(0.35))));
MI_3356 = Call(dec_44, V.Undef, ((V)("#8a8f98")), Lit(ref _sh[202], _ln[202], ((V)(0.6))));
A_3357 = ((ToNum(x1_3349) - ToNum(x0_3348)) * (ToNum(y1_3351) - ToNum(y0_3350)));
n_3358 = Max(3D, Round(((ToNum(y1_3351) - ToNum(y0_3350)) / 2.4)));
Call(rep_28, V.Undef, ((V)(n_3358)), Fn((V _arrowThis3366, int _argc3359, V k_3365, V _a3362, V _a3363, V _a3364, V[] _rest3360) => {
MC[] _mc3380 = _mc;
V y_3367 = default;
double ph_3368 = 0;
V x_3369 = default;
y_3367 = Add(Add(y0_3350, ((V)((((ToNum(y1_3351) - ToNum(y0_3350)) * ToNum(Add(k_3365, ((V)(0.5))))) / n_3358)))), ((V)(((ToNum(Call(R_3292, V.Undef)) - 0.5) * 0.6))));
ph_3368 = (ToNum(Call(R_3292, V.Undef)) * 6D);
x_3369 = Add(x0_3348, ((V)((ToNum(Call(R_3292, V.Undef)) * 2D))));
while (LtN(x_3369, (ToNum(x1_3349) - 1D))) {
double L_3370 = 0;
V xa_3371 = default;
L_3370 = Min((ToNum(x1_3349) - ToNum(x_3369)), (2D + (ToNum(Call(R_3292, V.Undef)) * 8D)));
xa_3371 = x_3369;
InvokeC((LtN(Call(R_3292, V.Undef), 0.6) ? C1_3353 : C2_3354), "line", ref _mc3380[260], Call(wv_43, V.Undef, ((V)(6D)), FnTup((V _arrowThis3379, int _argc3372, V t_3378, V _a3375, V _a3376, V _a3377, V[] _rest3373) => {
return new Tup(Add(xa_3371, ((V)((L_3370 * ToNum(t_3378))))), Add(y_3367, ((V)((0.35 * FdLibm.Sin(((ToNum(Add(xa_3371, ((V)((L_3370 * ToNum(t_3378)))))) * 0.5) + ph_3368)))))), ((V)(ZF_3297)));
}, 1, "", true)), Z3_41, ((V)((0.2 + (ToNum(Call(R_3292, V.Undef)) * 0.3)))), ((V)(1D)));
x_3369 = Add(x_3369, ((V)(((L_3370 + 0.5) + (ToNum(Call(R_3292, V.Undef)) * 3D)))));
}
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(Round((A_3357 / 40D)))), Fn((V _arrowThis3387, int _argc3381, V _a3383, V _a3384, V _a3385, V _a3386, V[] _rest3382) => {
return Call(spot_46, V.Undef, RS_3355, Arr(Add(Add(x0_3348, ((V)(0.6))), ((V)((ToNum(Call(R_3292, V.Undef)) * ((ToNum(x1_3349) - ToNum(x0_3348)) - 1.2))))), Add(Add(y0_3350, ((V)(0.6))), ((V)((ToNum(Call(R_3292, V.Undef)) * ((ToNum(y1_3351) - ToNum(y0_3350)) - 1.2))))), ((V)(ZF_3297))), Z3_41, ((V)((0.4 + (ToNum(Call(R_3292, V.Undef)) * 0.9)))), ((V)((0.3 + (ToNum(Call(R_3292, V.Undef)) * 0.5)))), ((V)((ToNum(Call(R_3292, V.Undef)) * 3D))), ((V)(8D)));
}, 0, "", true));
Call(speck_55, V.Undef, MI_3356, ((V)(Round((A_3357 / 12D)))), FnTup((V _arrowThis3396, int _argc3388, V u_3394, V v_3395, V _a3392, V _a3393, V[] _rest3389) => {
return new Tup(Add(x0_3348, ((V)((ToNum(u_3394) * (ToNum(x1_3349) - ToNum(x0_3348)))))), Add(y0_3350, ((V)((ToNum(v_3395) * (ToNum(y1_3351) - ToNum(y0_3350)))))), ((V)(ZF_3297)));
}, 2, "", true), Z3_41, ((V)(0.08)), ((V)(0.2)), R_3292);
Call(on_3291, V.Undef, P_3347, Arr(RS_3355, C1_3353, C2_3354, MI_3356));
return default;
}, 5, "", true);
Call(slate_3299, V.Undef, Call(at_49, V.Undef, o_3290, Arr(((V)((-34D))), ((V)(20D)), ((V)(0D))), SL_3296), ((V)((-37.6))), ((V)((-31.2))), ((V)(3.6)), ((V)(52.2)));
Call(slate_3299, V.Undef, Call(at_49, V.Undef, o_3290, Arr(((V)(34D)), ((V)(20D)), ((V)(0D))), SL_3296), ((V)(31.2)), ((V)(37.6)), ((V)(3.6)), ((V)(52.2)));
Call(slate_3299, V.Undef, Call(at_49, V.Undef, o_3290, Arr(((V)(0D)), ((V)(57D)), ((V)(0D))), SL_3296), ((V)((-37.6))), ((V)(37.6)), ((V)(53.9)), ((V)(60.6)));
FB_3300 = Call(at_49, V.Undef, o_3290, Arr(((V)(0D)), ((V)(20D)), ((V)((-18.5)))), ((V)("#5e3426")));
if (Truthy(FB_3300)) {
V SO_3397 = default;
V SO2_3398 = default;
SO_3397 = Call(dec_44, V.Undef, ((V)("#0a0605")), Lit(ref _sh[203], _ln[203], ((V)(0.3))));
SO2_3398 = Call(dec_44, V.Undef, ((V)("#1a0e0a")), Lit(ref _sh[204], _ln[204], ((V)(0.45))));
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis3406, int _argc3399, V i_3405, V _a3402, V _a3403, V _a3404, V[] _rest3400) => {
MC[] _mc3419 = _mc;
double x_3407 = 0;
double y0_3408 = 0;
double L_3409 = 0;
double ph_3410 = 0;
x_3407 = (((-24D) + (ToNum(i_3405) * 6D)) + ((ToNum(Call(R_3292, V.Undef)) - 0.5) * 2D));
y0_3408 = (16D + (ToNum(Call(R_3292, V.Undef)) * 6D));
L_3409 = (18D + (ToNum(Call(R_3292, V.Undef)) * 14D));
ph_3410 = (ToNum(Call(R_3292, V.Undef)) * 6D);
InvokeC(SO_3397, "line", ref _mc3419[261], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis3418, int _argc3411, V t_3417, V _a3414, V _a3415, V _a3416, V[] _rest3412) => {
return new Tup(((V)((x_3407 + (1.4 * FdLibm.Sin(((ToNum(t_3417) * 4D) + ph_3410)))))), ((V)(Min(52.4, (y0_3408 + (L_3409 * ToNum(t_3417)))))), ((V)((-16.9))));
}, 1, "", true)), Z3_41, ((V)((2D + (ToNum(Call(R_3292, V.Undef)) * 2.4)))), ((V)(1D)));
return default;
}, 1, "", true));
Call(speck_55, V.Undef, SO2_3398, ((V)(14D)), FnTup((V _arrowThis3428, int _argc3420, V u_3426, V v_3427, V _a3424, V _a3425, V[] _rest3421) => {
return new Tup(((V)(((-28D) + (ToNum(u_3426) * 56D)))), ((V)((6D + (ToNum(v_3427) * 12D)))), ((V)((-16.9))));
}, 2, "", true), Z3_41, ((V)(0.6)), ((V)(1.6)), R_3292);
Call(on_3291, V.Undef, FB_3300, Arr(SO_3397, SO2_3398));
}
InvokeC(Arr(Arr(((V)("#6a5442")), Arr(((V)((-20D))), ((V)(11D)), ((V)(6D))), Arr(((V)(20D)), ((V)(11D)), ((V)(6D))), ((V)(2.6))), Arr(((V)("#5e4a3a")), Arr(((V)((-18D))), ((V)(11.2)), ((V)((-6D)))), Arr(((V)(19D)), ((V)(11.6)), ((V)((-6D)))), ((V)(2.8))), Arr(((V)("#725a46")), Arr(((V)((-12D))), ((V)(16.6)), ((V)((-4D)))), Arr(((V)(14D)), ((V)(16D)), ((V)(3D))), ((V)(2.2)))), "forEach", ref _mc3340[268], Fn((V _arrowThis3444, int _argc3429, V _a3431, V _a3432, V _a3433, V _a3434, V[] _rest3430) => {
V L_3445 = default;
V u_3446 = default;
V e2_3447 = default;
V e1_3448 = default;
double len_3449 = 0;
V P_3450 = default;
V BK2_3451 = default;
V BH_3452 = default;
V AS_3453 = default;
V EM_3454 = default;
V col_3437 = default;
V a_3439 = default;
V b_3441 = default;
V r_3443 = default;
{ V _t3435 = ListOf(_a3431);
{ V _t3436 = GetIdx(_t3435, 0D);
col_3437 = _t3436; }
{ V _t3438 = GetIdx(_t3435, 1D);
a_3439 = _t3438; }
{ V _t3440 = GetIdx(_t3435, 2D);
b_3441 = _t3440; }
{ V _t3442 = GetIdx(_t3435, 3D);
r_3443 = _t3442; }
}
L_3445 = Call(at_49, V.Undef, o_3290, Call(mul_36, V.Undef, Call(add_34, V.Undef, a_3439, b_3441), ((V)(0.5))), col_3437);
if (!(Truthy(L_3445))) {
return default;
}
u_3446 = Call(nz_38, V.Undef, Call(sub_35, V.Undef, b_3441, a_3439));
e2_3447 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, u_3446, Y3_40));
e1_3448 = Call(nz_38, V.Undef, Call(cr_37, V.Undef, e2_3447, u_3446));
len_3449 = Hypot((ToNum(GetI(b_3441, 0)) - ToNum(GetI(a_3439, 0))), (ToNum(GetI(b_3441, 1)) - ToNum(GetI(a_3439, 1))), (ToNum(GetI(b_3441, 2)) - ToNum(GetI(a_3439, 2))));
P_3450 = FnTup((V _arrowThis3463, int _argc3455, V t_3461, V th_3462, V _a3459, V _a3460, V[] _rest3456) => {
V n_3464 = default;
n_3464 = Call(add_34, V.Undef, Call(mul_36, V.Undef, e1_3448, ((V)(FdLibm.Cos(ToNum(th_3462))))), Call(mul_36, V.Undef, e2_3447, ((V)(FdLibm.Sin(ToNum(th_3462))))));
return new Tup(Call(add_34, V.Undef, Call(add_34, V.Undef, a_3439, Call(mul_36, V.Undef, u_3446, ((V)((ToNum(t_3461) * len_3449))))), Call(mul_36, V.Undef, n_3464, r_3443)), n_3464);
return default;
}, 2, "", true);
BK2_3451 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_3437, ((V)(0.62))), Lit(ref _sh[205], _ln[205], ((V)(0.8))));
BH_3452 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_3437, ((V)(1.35))), Lit(ref _sh[206], _ln[206], ((V)(0.55))));
AS_3453 = Call(dec_44, V.Undef, ((V)("#e8e2d8")), Lit(ref _sh[207], _ln[207], ((V)(0.75))));
EM_3454 = Call(dec_44, V.Undef, ((V)("#ff7a2a")), Lit(ref _sh[208], _ln[208], ((V)(1D)), ((V)(0.9))));
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis3472, int _argc3465, V i_3471, V _a3468, V _a3469, V _a3470, V[] _rest3466) => {
MC[] _mc3493 = _mc;
double th_3473 = 0;
double t0_3474 = 0;
double t1_3475 = 0;
V Q_3476 = default;
th_3473 = ((((-PI_17) * 0.7) + (((ToNum(i_3471) * PI_17) * 1.4) / 8D)) + ((ToNum(Call(R_3292, V.Undef)) - 0.5) * 0.2));
t0_3474 = (0.04 + (ToNum(Call(R_3292, V.Undef)) * 0.2));
t1_3475 = (0.75 + (ToNum(Call(R_3292, V.Undef)) * 0.2));
Q_3476 = Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis3484, int _argc3477, V s_3483, V _a3480, V _a3481, V _a3482, V[] _rest3478) => {
return CallT(P_3450, V.Undef, ((V)((t0_3474 + ((t1_3475 - t0_3474) * ToNum(s_3483))))), ((V)((th_3473 + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ToNum(s_3483) * 9D))), i_3471))))))));
}, 1, "", true));
InvokeC((NumTruthy((ToNum(i_3471) % 2D)) ? BH_3452 : BK2_3451), "line", ref _mc3493[264], InvokeC(Q_3476, "map", ref _mc3493[262], Fn((V _arrowThis3492, int _argc3485, V q_3491, V _a3488, V _a3489, V _a3490, V[] _rest3486) => {
return GetI(q_3491, 0);
}, 1, "", true)), InvokeC(Q_3476, "map", ref _mc3493[263], Fn((V _arrowThis3501, int _argc3494, V q_3500, V _a3497, V _a3498, V _a3499, V[] _rest3495) => {
return GetI(q_3500, 1);
}, 1, "", true)), ((V)((0.3 + (ToNum(Call(R_3292, V.Undef)) * 0.25)))), ((V)(1D)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis3508, int _argc3502, V _a3504, V _a3505, V _a3506, V _a3507, V[] _rest3503) => {
V p_3509 = default;
V n_3510 = default;
{ Tup _t3511 = CallT(P_3450, V.Undef, ((V)((0.1 + (ToNum(Call(R_3292, V.Undef)) * 0.8)))), ((V)(((ToNum(Call(R_3292, V.Undef)) - 0.5) * 0.9)))).Listed();
p_3509 = _t3511.Get(0);
n_3510 = _t3511.Get(1);
}
Call(spot_46, V.Undef, AS_3453, p_3509, n_3510, ((V)((0.8 + (ToNum(Call(R_3292, V.Undef)) * 1.2)))), ((V)((0.4 + (ToNum(Call(R_3292, V.Undef)) * 0.5)))), ((V)(0D)), ((V)(8D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3519, int _argc3512, V i_3518, V _a3515, V _a3516, V _a3517, V[] _rest3513) => {
MC[] _mc3538 = _mc;
double t_3520 = 0;
V Q_3521 = default;
t_3520 = ((0.2 + (ToNum(i_3518) * 0.26)) + (ToNum(Call(R_3292, V.Undef)) * 0.06));
Q_3521 = Call(wv_43, V.Undef, ((V)(5D)), FnTup((V _arrowThis3529, int _argc3522, V s_3528, V _a3525, V _a3526, V _a3527, V[] _rest3523) => {
return CallT(P_3450, V.Undef, ((V)((t_3520 + (ToNum(s_3528) * 0.08)))), ((V)(((PI_17 * 0.58) + (ToNum(s_3528) * 0.3)))));
}, 1, "", true));
InvokeC(EM_3454, "line", ref _mc3538[267], InvokeC(Q_3521, "map", ref _mc3538[265], Fn((V _arrowThis3537, int _argc3530, V q_3536, V _a3533, V _a3534, V _a3535, V[] _rest3531) => {
return GetI(q_3536, 0);
}, 1, "", true)), InvokeC(Q_3521, "map", ref _mc3538[266], Fn((V _arrowThis3546, int _argc3539, V q_3545, V _a3542, V _a3543, V _a3544, V[] _rest3540) => {
return GetI(q_3545, 1);
}, 1, "", true)), ((V)(0.28)), ((V)(1D)));
return default;
}, 1, "", true));
Call(on_3291, V.Undef, L_3445, Arr(BK2_3451, BH_3452, AS_3453, EM_3454));
return default;
}, 1, "", true));
MP_3301 = Arr(((V)(0D)), ((V)(92D)), ((V)((-16D))));
RT_3302 = Call(rotF_21, V.Undef, X3_39, ((V)((-0.06))));
PM_3303 = Fn((V _arrowThis3554, int _argc3547, V v_3553, V _a3550, V _a3551, V _a3552, V[] _rest3548) => {
return Call(rp_32, V.Undef, RT_3302, MP_3301, v_3553);
}, 1, "", true);
nF_3304 = Call(RT_3302, V.Undef, Z3_41);
MF_3305 = Call(at_49, V.Undef, o_3290, Call(PM_3303, V.Undef, Arr(((V)(0D)), ((V)(112D)), ((V)((-17D))))), ((V)("#c9a04a")));
if (Truthy(MF_3305)) {
V HL_3555 = default;
V DK_3556 = default;
V FX2_3557 = default;
double z_3558 = 0;
V rl_3559 = default;
V bead_3560 = default;
HL_3555 = Call(dec_44, V.Undef, ((V)("#f6dc8a")), Lit(ref _sh[209], _ln[209], ((V)(0.9))));
DK_3556 = Call(dec_44, V.Undef, ((V)("#7a5a22")), Lit(ref _sh[210], _ln[210], ((V)(0.75))));
FX2_3557 = Call(dec_44, V.Undef, ((V)("#8a7a5a")), Lit(ref _sh[211], _ln[211], ((V)(0.3))));
z_3558 = (-16D);
rl_3559 = Fn((V _arrowThis3573, int _argc3561, V D_3567, V x0_3568, V y0_3569, V x1_3570, V[] _rest3562) => {
MC[] _mc3590 = _mc;
V y1_3571 = default;
V w_3572 = default;
y1_3571 = (_argc3561 > 4 ? _rest3562[0] : V.Undef);
w_3572 = (_argc3561 > 5 ? _rest3562[1] : V.Undef);
InvokeC(Arr(Arr(x0_3568, y0_3569, x1_3570, y0_3569), Arr(x1_3570, y0_3569, x1_3570, y1_3571), Arr(x1_3570, y1_3571, x0_3568, y1_3571), Arr(x0_3568, y1_3571, x0_3568, y0_3569)), "forEach", ref _mc3590[269], Fn((V _arrowThis3589, int _argc3574, V _a3576, V _a3577, V _a3578, V _a3579, V[] _rest3575) => {
V a_3582 = default;
V b_3584 = default;
V c_3586 = default;
V d_3588 = default;
{ V _t3580 = ListOf(_a3576);
{ V _t3581 = GetIdx(_t3580, 0D);
a_3582 = _t3581; }
{ V _t3583 = GetIdx(_t3580, 1D);
b_3584 = _t3583; }
{ V _t3585 = GetIdx(_t3580, 2D);
c_3586 = _t3585; }
{ V _t3587 = GetIdx(_t3580, 3D);
d_3588 = _t3587; }
}
return Call(seg_56, V.Undef, D_3567, Call(PM_3303, V.Undef, Arr(a_3582, b_3584, ((V)(z_3558)))), Call(PM_3303, V.Undef, Arr(c_3586, d_3588, ((V)(z_3558)))), nF_3304, w_3572);
}, 1, "", true));
return default;
}, 6, "", true);
Call(rl_3559, V.Undef, DK_3556, ((V)((-20.4))), ((V)(94.6)), ((V)(20.4)), ((V)(129.4)), ((V)(0.4)));
Call(rl_3559, V.Undef, HL_3555, ((V)((-22.6))), ((V)(92.4)), ((V)(22.6)), ((V)(131.6)), ((V)(0.3)));
Call(rl_3559, V.Undef, DK_3556, ((V)((-22.1))), ((V)(92.9)), ((V)(22.1)), ((V)(131.1)), ((V)(0.16)));
bead_3560 = Fn((V _arrowThis3599, int _argc3591, V x_3597, V y_3598, V _a3595, V _a3596, V[] _rest3592) => {
Call(spot_46, V.Undef, DK_3556, Call(PM_3303, V.Undef, Arr(Add(x_3597, ((V)(0.12))), ((V)((ToNum(y_3598) - 0.12))), ((V)(z_3558)))), nF_3304, ((V)(0.36)), ((V)(0.36)), ((V)(0D)), ((V)(6D)));
Call(spot_46, V.Undef, HL_3555, Call(PM_3303, V.Undef, Arr(x_3597, y_3598, ((V)(z_3558)))), nF_3304, ((V)(0.3)), ((V)(0.3)), ((V)(0D)), ((V)(6D)));
return default;
}, 2, "", true);
Call(rep_28, V.Undef, ((V)(19D)), Fn((V _arrowThis3607, int _argc3600, V i_3606, V _a3603, V _a3604, V _a3605, V[] _rest3601) => {
double x_3608 = 0;
x_3608 = ((-18D) + (ToNum(i_3606) * 2D));
Call(bead_3560, V.Undef, ((V)(x_3608)), ((V)(93.5)));
Call(bead_3560, V.Undef, ((V)(x_3608)), ((V)(130.5)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(16D)), Fn((V _arrowThis3616, int _argc3609, V i_3615, V _a3612, V _a3613, V _a3614, V[] _rest3610) => {
double y_3617 = 0;
y_3617 = (97D + (ToNum(i_3615) * 2.05));
Call(bead_3560, V.Undef, ((V)((-21.5))), ((V)(y_3617)));
Call(bead_3560, V.Undef, ((V)(21.5)), ((V)(y_3617)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-21.5))), ((V)(93.5))), Arr(((V)(21.5)), ((V)(93.5))), Arr(((V)((-21.5))), ((V)(130.5))), Arr(((V)(21.5)), ((V)(130.5)))), "forEach", ref _mc3340[270], Fn((V _arrowThis3629, int _argc3618, V _a3620, V _a3621, V _a3622, V _a3623, V[] _rest3619) => {
V x_3626 = default;
V y_3628 = default;
{ V _t3624 = ListOf(_a3620);
{ V _t3625 = GetIdx(_t3624, 0D);
x_3626 = _t3625; }
{ V _t3627 = GetIdx(_t3624, 1D);
y_3628 = _t3627; }
}
Call(spot_46, V.Undef, DK_3556, Call(PM_3303, V.Undef, Arr(Add(x_3626, ((V)(0.2))), ((V)((ToNum(y_3628) - 0.2))), ((V)(z_3558)))), nF_3304, ((V)(1.3)), ((V)(1.3)), ((V)(0D)), ((V)(10D)));
Call(spot_46, V.Undef, HL_3555, Call(PM_3303, V.Undef, Arr(x_3626, y_3628, ((V)(z_3558)))), nF_3304, ((V)(1.15)), ((V)(1.15)), ((V)(0D)), ((V)(10D)));
Call(spot_46, V.Undef, DK_3556, Call(PM_3303, V.Undef, Arr(x_3626, y_3628, ((V)(z_3558)))), nF_3304, ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-18D))), ((V)(97D)), ((V)(2.4))), Arr(((V)(17D)), ((V)(127D)), ((V)(2D))), Arr(((V)((-16.6))), ((V)(126.6)), ((V)(1.2))), Arr(((V)(18D)), ((V)(98.6)), ((V)(1.4)))), "forEach", ref _mc3340[271], Fn((V _arrowThis3643, int _argc3630, V _a3632, V _a3633, V _a3634, V _a3635, V[] _rest3631) => {
V x_3638 = default;
V y_3640 = default;
V r2_3642 = default;
{ V _t3636 = ListOf(_a3632);
{ V _t3637 = GetIdx(_t3636, 0D);
x_3638 = _t3637; }
{ V _t3639 = GetIdx(_t3636, 1D);
y_3640 = _t3639; }
{ V _t3641 = GetIdx(_t3636, 2D);
r2_3642 = _t3641; }
}
return Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis3650, int _argc3644, V _a3646, V _a3647, V _a3648, V _a3649, V[] _rest3645) => {
return Call(spot_46, V.Undef, FX2_3557, Call(PM_3303, V.Undef, Arr(Add(x_3638, ((V)((((ToNum(Call(R_3292, V.Undef)) - 0.5) * ToNum(r2_3642)) * 2D)))), Add(y_3640, ((V)((((ToNum(Call(R_3292, V.Undef)) - 0.5) * ToNum(r2_3642)) * 2D)))), ((V)((-15.9))))), nF_3304, ((V)((0.3 + (ToNum(Call(R_3292, V.Undef)) * 0.6)))), ((V)((0.3 + (ToNum(Call(R_3292, V.Undef)) * 0.5)))), ((V)((ToNum(Call(R_3292, V.Undef)) * 3D))), ((V)(8D)));
}, 0, "", true));
}, 1, "", true));
Call(on_3291, V.Undef, MF_3305, Arr(FX2_3557, DK_3556, HL_3555));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3340[273], Fn((V _arrowThis3658, int _argc3651, V sg_3657, V _a3654, V _a3655, V _a3656, V[] _rest3652) => {
MC[] _mc3691 = _mc;
V P_3659 = default;
double x_3660 = 0;
V n_3661 = default;
V SD_3662 = default;
V HL_3663 = default;
V SC_3664 = default;
V CK_3665 = default;
V pr_3666 = default;
P_3659 = Call(at_49, V.Undef, o_3290, Arr(((V)((ToNum(sg_3657) * 51.5))), ((V)(30D)), ((V)(0D))), PNT_3294);
if (!(Truthy(P_3659))) {
return default;
}
x_3660 = (ToNum(sg_3657) * 65D);
n_3661 = Call(mul_36, V.Undef, X3_39, sg_3657);
SD_3662 = Call(dec_44, V.Undef, ((V)("#c9c4ba")), Lit(ref _sh[212], _ln[212], ((V)(0.75))));
HL_3663 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[213], _ln[213], ((V)(0.9))));
SC_3664 = Call(dec_44, V.Undef, ((V)("#9a958c")), Lit(ref _sh[214], _ln[214], ((V)(0.35))));
CK_3665 = Call(dec_44, V.Undef, ((V)("#a8a398")), Lit(ref _sh[215], _ln[215], ((V)(0.5))));
pr_3666 = Fn((V _arrowThis3679, int _argc3667, V D_3673, V z0_3674, V y0_3675, V z1_3676, V[] _rest3668) => {
V y1_3677 = default;
V w_3678 = default;
y1_3677 = (_argc3667 > 4 ? _rest3668[0] : V.Undef);
w_3678 = (_argc3667 > 5 ? _rest3668[1] : V.Undef);
Call(seg_56, V.Undef, D_3673, Arr(((V)(x_3660)), y0_3675, z0_3674), Arr(((V)(x_3660)), y0_3675, z1_3676), n_3661, w_3678);
Call(seg_56, V.Undef, D_3673, Arr(((V)(x_3660)), y1_3677, z0_3674), Arr(((V)(x_3660)), y1_3677, z1_3676), n_3661, w_3678);
Call(seg_56, V.Undef, D_3673, Arr(((V)(x_3660)), y0_3675, z0_3674), Arr(((V)(x_3660)), y1_3677, z0_3674), n_3661, w_3678);
Call(seg_56, V.Undef, D_3673, Arr(((V)(x_3660)), y0_3675, z1_3676), Arr(((V)(x_3660)), y1_3677, z1_3676), n_3661, w_3678);
return default;
}, 6, "", true);
Call(pr_3666, V.Undef, SD_3662, ((V)((-15D))), ((V)(13D)), ((V)(15D)), ((V)(53D)), ((V)(0.5)));
Call(pr_3666, V.Undef, HL_3663, ((V)((-14.4))), ((V)(13.6)), ((V)(14.4)), ((V)(52.4)), ((V)(0.3)));
Call(seg_56, V.Undef, SD_3662, Arr(((V)(x_3660)), ((V)(9D)), ((V)((-19.6)))), Arr(((V)(x_3660)), ((V)(9D)), ((V)(19.6))), n_3661, ((V)(0.4)));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis3686, int _argc3680, V _a3682, V _a3683, V _a3684, V _a3685, V[] _rest3681) => {
double xx_3687 = 0;
double y_3688 = 0;
double a_3689 = 0;
double L_3690 = 0;
xx_3687 = ((ToNum(sg_3657) * 51.5) + ((ToNum(Call(R_3292, V.Undef)) - 0.5) * 18D));
y_3688 = (3.6 + (ToNum(Call(R_3292, V.Undef)) * 4D));
a_3689 = ((ToNum(Call(R_3292, V.Undef)) - 0.5) * 0.6);
L_3690 = (1.4 + (ToNum(Call(R_3292, V.Undef)) * 2.6));
Call(seg_56, V.Undef, SC_3664, Arr(((V)(xx_3687)), ((V)(y_3688)), ((V)(22.2))), Arr(((V)((xx_3687 + (FdLibm.Cos(a_3689) * L_3690)))), ((V)((y_3688 + (FdLibm.Sin(a_3689) * L_3690)))), ((V)(22.2))), Z3_41, ((V)(0.3)));
return default;
}, 0, "", true));
InvokeC(CK_3665, "line", ref _mc3691[272], Arr(Arr(((V)(x_3660)), ((V)(40D)), ((V)((-8D)))), Arr(((V)(x_3660)), ((V)(37.6)), ((V)((-6.4)))), Arr(((V)(x_3660)), ((V)(36.2)), ((V)((-7.6)))), Arr(((V)(x_3660)), ((V)(33D)), ((V)((-5.8))))), n_3661, ((V)(0.14)));
Call(on_3291, V.Undef, P_3659, Arr(SD_3662, HL_3663, SC_3664, CK_3665));
return default;
}, 1, "", true));
FRb_3306 = Call(at_49, V.Undef, o_3290, Arr(((V)(0D)), ((V)(70D)), ((V)(0D))), PNT_3294);
if (Truthy(FRb_3306)) {
V SW_3692 = default;
V SS_3693 = default;
V CR2_3694 = default;
SW_3692 = Call(dec_44, V.Undef, PL2_3295);
SS_3693 = Call(dec_44, V.Undef, ((V)("#bdb6a8")), Lit(ref _sh[216], _ln[216], ((V)(0.85))));
CR2_3694 = Call(dec_44, V.Undef, ((V)("#b8b2a6")), Lit(ref _sh[217], _ln[217], ((V)(0.4))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3340[278], Fn((V _arrowThis3702, int _argc3695, V sg_3701, V _a3698, V _a3699, V _a3700, V[] _rest3696) => {
MC[] _mc3720 = _mc;
V A_3703 = default;
A_3703 = Call(wv_43, V.Undef, ((V)(16D)), FnTup((V _arrowThis3711, int _argc3704, V t_3710, V _a3707, V _a3708, V _a3709, V[] _rest3705) => {
return new Tup(((V)((ToNum(sg_3701) * (22D + (16D * ToNum(t_3710)))))), ((V)((82D - (6.5 * FdLibm.Sin((PI_17 * ToNum(t_3710))))))), ((V)(ZF_3297)));
}, 1, "", true));
InvokeC(SS_3693, "line", ref _mc3720[275], InvokeC(A_3703, "map", ref _mc3720[274], FnTup((V _arrowThis3719, int _argc3712, V p_3718, V _a3715, V _a3716, V _a3717, V[] _rest3713) => {
return new Tup(GetI(p_3718, 0), ((V)((ToNum(GetI(p_3718, 1)) - 0.7))), ((V)(ZF_3297)));
}, 1, "", true)), Z3_41, ((V)(1.7)), ((V)(1D)));
InvokeC(SW_3692, "line", ref _mc3720[276], A_3703, Z3_41, ((V)(1.8)), ((V)(1D)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis3728, int _argc3721, V k_3727, V _a3724, V _a3725, V _a3726, V[] _rest3722) => {
V p_3729 = default;
p_3729 = GetIdx(A_3703, ((1D + (ToNum(k_3727) * 2D)) + 1D));
Call(seg_56, V.Undef, SS_3693, Arr(((V)((ToNum(GetI(p_3729, 0)) - 0.6))), Add(GetI(p_3729, 1), ((V)(0.7))), ((V)(ZF_3297))), Arr(Add(GetI(p_3729, 0), ((V)(0.6))), ((V)((ToNum(GetI(p_3729, 1)) - 0.7))), ((V)(ZF_3297))), Z3_41, ((V)(0.25)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(22D)), ((V)(38D))), "forEach", ref _mc3720[277], Fn((V _arrowThis3737, int _argc3730, V x0_3736, V _a3733, V _a3734, V _a3735, V[] _rest3731) => {
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3745, int _argc3738, V j_3744, V _a3741, V _a3742, V _a3743, V[] _rest3739) => {
double y_3746 = 0;
y_3746 = (80D - (ToNum(j_3744) * 2.2));
Call(spot_46, V.Undef, SS_3693, Arr(((V)(((ToNum(sg_3701) * ToNum(x0_3736)) + 0.2))), ((V)((y_3746 - 0.3))), ((V)(ZF_3297))), Z3_41, ((V)((0.8 - (ToNum(j_3744) * 0.15)))), ((V)((0.95 - (ToNum(j_3744) * 0.15)))), ((V)(0D)), ((V)(8D)));
Call(spot_46, V.Undef, SW_3692, Arr(((V)((ToNum(sg_3701) * ToNum(x0_3736)))), ((V)(y_3746)), ((V)(ZF_3297))), Z3_41, ((V)((0.72 - (ToNum(j_3744) * 0.15)))), ((V)((0.88 - (ToNum(j_3744) * 0.15)))), ((V)(0D)), ((V)(8D)));
return default;
}, 1, "", true));
Call(spot_46, V.Undef, SS_3693, Arr(((V)(((ToNum(sg_3701) * ToNum(x0_3736)) + 0.2))), ((V)(82.3)), ((V)(ZF_3297))), Z3_41, ((V)(1.3)), ((V)(0.9)), ((V)(0D)), ((V)(10D)));
Call(spot_46, V.Undef, SW_3692, Arr(((V)((ToNum(sg_3701) * ToNum(x0_3736)))), ((V)(82.6)), ((V)(ZF_3297))), Z3_41, ((V)(1.2)), ((V)(0.8)), ((V)(0D)), ((V)(10D)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis3753, int _argc3747, V _a3749, V _a3750, V _a3751, V _a3752, V[] _rest3748) => {
MC[] _mc3764 = _mc;
double x_3754 = 0;
double y_3755 = 0;
x_3754 = ((-38D) + (ToNum(Call(R_3292, V.Undef)) * 76D));
y_3755 = (62D + (ToNum(Call(R_3292, V.Undef)) * 3D));
InvokeC(CR2_3694, "line", ref _mc3764[279], Call(wv_43, V.Undef, ((V)(4D)), FnTup((V _arrowThis3763, int _argc3756, V t_3762, V _a3759, V _a3760, V _a3761, V[] _rest3757) => {
return new Tup(((V)((x_3754 + (ToNum(t_3762) * 3D)))), ((V)((y_3755 + (((((ToNum(t_3762) * 4D) % 2D) > 1D) ? 0.4 : (-0.4)) * ToNum(Add(Call(R_3292, V.Undef), ((V)(0.3)))))))), ((V)(ZF_3297)));
}, 1, "", true)), Z3_41, ((V)(0.12)));
return default;
}, 0, "", true));
Call(on_3291, V.Undef, FRb_3306, Arr(SS_3693, SW_3692, CR2_3694));
}
SH_3307 = Call(at_49, V.Undef, o_3290, Arr(((V)(0D)), ((V)(90D)), ((V)(2D))), PL2_3295);
if (Truthy(SH_3307)) {
V G_3765 = default;
V WX_3766 = default;
V WXs_3767 = default;
G_3765 = Call(dec_44, V.Undef, ((V)("#d8d2c6")), Lit(ref _sh[218], _ln[218], ((V)(0.28))));
WX_3766 = Call(dec_44, V.Undef, ((V)("#fbf6ea")));
WXs_3767 = Call(dec_44, V.Undef, ((V)("#d8d0c0")), Lit(ref _sh[219], _ln[219], ((V)(0.6))));
Call(grainX_54, V.Undef, G_3765, G_3765, ((V)((-69D))), ((V)(69D)), ((V)(92D)), ((V)((-20D))), ((V)(24D)), ((V)(10D)), R_3292, ((V)(0.25)));
InvokeC(Arr(((V)((-54D))), ((V)(54D))), "forEach", ref _mc3340[280], Fn((V _arrowThis3775, int _argc3768, V x_3774, V _a3771, V _a3772, V _a3773, V[] _rest3769) => {
return Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis3782, int _argc3776, V _a3778, V _a3779, V _a3780, V _a3781, V[] _rest3777) => {
double a_3783 = 0;
V c_3784 = default;
a_3783 = ((ToNum(Call(R_3292, V.Undef)) * 2D) * PI_17);
c_3784 = Arr(Add(x_3774, ((V)((FdLibm.Cos(a_3783) * 4.4)))), ((V)(92D)), ((V)((6D + (FdLibm.Sin(a_3783) * 4.4)))));
Call(spot_46, V.Undef, WXs_3767, c_3784, Y3_40, ((V)(0.9)), ((V)(0.7)), ((V)(a_3783)), ((V)(8D)));
Call(spot_46, V.Undef, WX_3766, c_3784, Y3_40, ((V)(0.72)), ((V)(0.55)), ((V)(a_3783)), ((V)(8D)));
return default;
}, 0, "", true));
}, 1, "", true));
Call(on_3291, V.Undef, SH_3307, Arr(G_3765, WXs_3767, WX_3766));
}
InvokeC(Arr(((V)((-54D))), ((V)(54D))), "forEach", ref _mc3340[283], Fn((V _arrowThis3792, int _argc3785, V x_3791, V _a3788, V _a3789, V _a3790, V[] _rest3786) => {
V C_3793 = default;
V DR_3794 = default;
V DS_3795 = default;
C_3793 = Call(at_49, V.Undef, o_3290, Arr(x_3791, ((V)(111D)), ((V)(6D))), ((V)("#f8f2e4")));
if (!(Truthy(C_3793))) {
return default;
}
DR_3794 = Call(dec_44, V.Undef, ((V)("#fffcf4")));
DS_3795 = Call(dec_44, V.Undef, ((V)("#e0d6c4")), Lit(ref _sh[220], _ln[220], ((V)(0.75))));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis3803, int _argc3796, V i_3802, V _a3799, V _a3800, V _a3801, V[] _rest3797) => {
MC[] _mc3824 = _mc;
double a_3804 = 0;
double L_3805 = 0;
V pa_3806 = default;
a_3804 = ((0.4 + (ToNum(i_3802) * 1.6)) + (ToNum(Call(R_3292, V.Undef)) * 0.5));
L_3805 = (1.4 + (ToNum(Call(R_3292, V.Undef)) * 4D));
pa_3806 = FnTup((V _arrowThis3815, int _argc3807, V aa_3813, V t_3814, V _a3811, V _a3812, V[] _rest3808) => {
return new Tup(Add(x_3791, ((V)((FdLibm.Cos(ToNum(aa_3813)) * 1.4)))), ((V)((116.9 - (ToNum(t_3814) * L_3805)))), ((V)((6D + (FdLibm.Sin(ToNum(aa_3813)) * 1.4)))));
}, 2, "", true);
InvokeC(DS_3795, "line", ref _mc3824[281], Call(wv_43, V.Undef, ((V)(4D)), FnTup((V _arrowThis3823, int _argc3816, V t_3822, V _a3819, V _a3820, V _a3821, V[] _rest3817) => {
return CallT(pa_3806, V.Undef, ((V)((a_3804 + 0.12))), t_3822);
}, 1, "", true)), Call(cN_42, V.Undef, ((V)((a_3804 + 0.12)))), ((V)(0.45)));
InvokeC(DR_3794, "line", ref _mc3824[282], Call(wv_43, V.Undef, ((V)(4D)), FnTup((V _arrowThis3832, int _argc3825, V t_3831, V _a3828, V _a3829, V _a3830, V[] _rest3826) => {
return CallT(pa_3806, V.Undef, ((V)(a_3804)), t_3831);
}, 1, "", true)), Call(cN_42, V.Undef, ((V)(a_3804))), ((V)(0.42)));
Call(spot_46, V.Undef, DR_3794, Call(pa_3806, V.Undef, ((V)(a_3804)), ((V)(1D))), Call(cN_42, V.Undef, ((V)(a_3804))), ((V)(0.32)), ((V)(0.4)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
Call(on_3291, V.Undef, C_3793, Arr(DS_3795, DR_3794));
return default;
}, 1, "", true));
return default;
}, 3, "", true)), ref _ic58[68]);
SetC(N_16, "etha24", Call(ext_50, V.Undef, ((V)("etha23")), Fn((V _arrowThis3842, int _argc3833, V o_3839, V on_3840, V R_3841, V _a3838, V[] _rest3834) => {
MC[] _mc3865 = _mc;
V ST_3843 = default;
V GL_3844 = default;
double ZF_3845 = 0;
V SB_3846 = default;
V SC0_3847 = default;
V stones_3848 = default;
V SL_3849 = default;
V BT_3850 = default;
V FP_3851 = default;
V BPn_3852 = default;
V RL_3853 = default;
ST_3843 = ((V)("#1b1d22"));
GL_3844 = ((V)("#d6f0fa"));
ZF_3845 = 20D;
SB_3846 = Call(at_49, V.Undef, o_3839, Arr(((V)(0D)), ((V)(10D)), ((V)(0D))), ST_3843);
SC0_3847 = Arr(((V)("#f4f1ea")), ((V)("#dcd8cf")), ((V)("#b9b4aa")), ((V)("#e8e4dc")));
stones_3848 = (Truthy(SB_3846) ? InvokeC(o_3839, "filter", ref _mc3865[285], Fn((V _arrowThis3861, int _argc3854, V S_3860, V _a3857, V _a3858, V _a3859, V[] _rest3855) => {
MC[] _mc3863 = _mc;
IC[] _ic3862 = _ic;
return ((SEq(GetC(S_3860, "par", ref _ic3862[69]), SB_3846) ? V.True : V.False) is var _t3864 && !Truthy(_t3864) ? _t3864 : InvokeC(SC0_3847, "includes", ref _mc3863[284], GetC(S_3860, "col", ref _ic3862[70])));
}, 1, "", true)) : Arr());
SL_3849 = InvokeC(stones_3848, "map", ref _mc3865[286], Fn((V _arrowThis3873, int _argc3866, V S_3872, V _a3869, V _a3870, V _a3871, V[] _rest3867) => {
Tup L_3874 = default;
L_3874 = CallT(bb_48, V.Undef, S_3872);
return Arr(((V)((ToNum(Add(L_3874.Get(0), L_3874.Get(1))) / 2D))), ((V)((ToNum(Add(L_3874.Get(2), L_3874.Get(3))) / 2D))), ((V)((ToNum(Add(L_3874.Get(4), L_3874.Get(5))) / 2D))), ((V)(((ToNum(L_3874.Get(1)) - ToNum(L_3874.Get(0))) / 2D))), ((V)(((ToNum(L_3874.Get(3)) - ToNum(L_3874.Get(2))) / 2D))));
return default;
}, 1, "", true));
if (Truthy(SB_3846)) {
V MI_3875 = default;
V GR_3876 = default;
V EH_3877 = default;
V ffr_3878 = default;
V ftp_3879 = default;
double zc_3880 = 0;
V FLm_3881 = default;
V FLi_3882 = default;
V LV_3883 = default;
V PW_3884 = default;
MI_3875 = Call(dec_44, V.Undef, ((V)("#c8ccd4")), Lit(ref _sh[221], _ln[221], ((V)(0.55))));
GR_3876 = Call(dec_44, V.Undef, ((V)("#3a3e46")), Lit(ref _sh[222], _ln[222], ((V)(0.7))));
EH_3877 = Call(dec_44, V.Undef, ((V)("#555a64")), Lit(ref _sh[223], _ln[223], ((V)(0.9))));
ffr_3878 = FnTup((V _arrowThis3893, int _argc3885, V u_3891, V v_3892, V _a3889, V _a3890, V[] _rest3886) => {
double x_3894 = 0;
double y_3895 = 0;
x_3894 = ((-55D) + (ToNum(u_3891) * 110D));
y_3895 = (7.2 + (ToNum(v_3892) * 5.8));
return (((((x_3894 > 38D) && (x_3894 < 50D)) && (y_3895 > 8.4)) && (y_3895 < 12.6)) ? Tup.Of(V.Null) : new Tup(((V)(x_3894)), ((V)(y_3895)), ((V)(ZF_3845))));
return default;
}, 2, "", true);
ftp_3879 = FnTup((V _arrowThis3904, int _argc3896, V u_3902, V v_3903, V _a3900, V _a3901, V[] _rest3897) => {
MC[] _mc3915 = _mc;
double x_3905 = 0;
double z_3906 = 0;
x_3905 = ((-55D) + (ToNum(u_3902) * 110D));
z_3906 = ((-19.5) + (ToNum(v_3903) * 39D));
return (Truthy(((((System.Math.Abs(x_3905) < 40.5) && (System.Math.Abs(z_3906) < 5.5)) ? V.True : V.False) is var _t3916 && Truthy(_t3916) ? _t3916 : InvokeC(SL_3849, "some", ref _mc3915[287], Fn((V _arrowThis3914, int _argc3907, V s_3913, V _a3910, V _a3911, V _a3912, V[] _rest3908) => {
return (Lt(((V)(Hypot((x_3905 - ToNum(GetI(s_3913, 0))), (z_3906 - ToNum(GetI(s_3913, 2)))))), Add(GetI(s_3913, 3), ((V)(0.4)))) ? V.True : V.False);
}, 1, "", true)))) ? Tup.Of(V.Null) : new Tup(((V)(x_3905)), ((V)(15D)), ((V)(z_3906))));
return default;
}, 2, "", true);
Call(speck_55, V.Undef, GR_3876, ((V)(50D)), ffr_3878, Z3_41, ((V)(0.2)), ((V)(0.6)), R_3841);
Call(speck_55, V.Undef, MI_3875, ((V)(40D)), ffr_3878, Z3_41, ((V)(0.06)), ((V)(0.16)), R_3841);
Call(speck_55, V.Undef, GR_3876, ((V)(70D)), ftp_3879, Y3_40, ((V)(0.2)), ((V)(0.55)), R_3841);
Call(speck_55, V.Undef, MI_3875, ((V)(50D)), ftp_3879, Y3_40, ((V)(0.06)), ((V)(0.16)), R_3841);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3865[288], Fn((V _arrowThis3924, int _argc3917, V s_3923, V _a3920, V _a3921, V _a3922, V[] _rest3918) => {
V f_3925 = default;
V n_3926 = default;
f_3925 = FnTup((V _arrowThis3935, int _argc3927, V u_3933, V v_3934, V _a3931, V _a3932, V[] _rest3928) => {
return new Tup(((V)((ToNum(s_3923) * 56D))), ((V)((7.2 + (ToNum(v_3934) * 7.4)))), ((V)(((-19.4) + (ToNum(u_3933) * 38.8)))));
}, 2, "", true);
n_3926 = Call(mul_36, V.Undef, X3_39, s_3923);
Call(speck_55, V.Undef, GR_3876, ((V)(14D)), f_3925, n_3926, ((V)(0.2)), ((V)(0.5)), R_3841);
Call(speck_55, V.Undef, MI_3875, ((V)(10D)), f_3925, n_3926, ((V)(0.06)), ((V)(0.16)), R_3841);
Call(seg_56, V.Undef, EH_3877, Arr(((V)((ToNum(s_3923) * 56D))), ((V)(14.7)), ((V)((-19.4)))), Arr(((V)((ToNum(s_3923) * 56D))), ((V)(14.7)), ((V)(19.4))), n_3926, ((V)(0.3)));
Call(seg_56, V.Undef, EH_3877, Arr(((V)((ToNum(s_3923) * 55.7))), ((V)(15D)), ((V)((-19.4)))), Arr(((V)((ToNum(s_3923) * 55.7))), ((V)(15D)), ((V)(19.4))), Y3_40, ((V)(0.3)));
return default;
}, 1, "", true));
Call(seg_56, V.Undef, EH_3877, Arr(((V)((-55.4))), ((V)(15D)), ((V)(19.7))), Arr(((V)(55.4)), ((V)(15D)), ((V)(19.7))), Y3_40, ((V)(0.35)));
Call(seg_56, V.Undef, EH_3877, Arr(((V)((-55.4))), ((V)(14.6)), ((V)(ZF_3845))), Arr(((V)(55.4)), ((V)(14.6)), ((V)(ZF_3845))), Z3_41, ((V)(0.3)));
zc_3880 = (ZF_3845 + 0.15);
FLm_3881 = Call(dec_44, V.Undef, ((V)("#ff9a3a")), Lit(ref _sh[224], _ln[224], ((V)(1D))));
FLi_3882 = Call(dec_44, V.Undef, ((V)("#ffe08a")), Lit(ref _sh[225], _ln[225], ((V)(1D))));
LV_3883 = InvokeC(Arr(((V)("#3ad6a0")), ((V)("#3ad6a0")), ((V)("#ffd24a")), ((V)("#3a4450"))), "map", ref _mc3865[289], Fn((V _arrowThis3944, int _argc3936, V c_3942, V i_3943, V _a3940, V _a3941, V[] _rest3937) => {
return Call(dec_44, V.Undef, c_3942, Lit(ref _sh[226], _ln[226], ((V)((LtN(i_3943, 3D) ? 1D : 0D)))));
}, 2, "", true));
PW_3884 = Call(dec_44, V.Undef, ((V)("#7fe8ff")), Lit(ref _sh[227], _ln[227], ((V)(1D))));
InvokeC(FLm_3881, "poly", ref _mc3865[290], Arr(Arr(((V)(40.8)), ((V)(9.5)), ((V)(zc_3880))), Arr(((V)(41.9)), ((V)(9.5)), ((V)(zc_3880))), Arr(((V)(42.2)), ((V)(10.5)), ((V)(zc_3880))), Arr(((V)(41.5)), ((V)(11.6)), ((V)(zc_3880))), Arr(((V)(41.3)), ((V)(10.8)), ((V)(zc_3880))), Arr(((V)(40.9)), ((V)(11.2)), ((V)(zc_3880))), Arr(((V)(40.5)), ((V)(10.4)), ((V)(zc_3880)))), Z3_41);
InvokeC(FLi_3882, "poly", ref _mc3865[291], Call(elP_45, V.Undef, Arr(((V)(41.4)), ((V)(10D)), ((V)(zc_3880))), X3_39, Y3_40, ((V)(0.3)), ((V)(0.4)), ((V)(6D))), Z3_41);
InvokeC(LV_3883, "forEach", ref _mc3865[293], Fn((V _arrowThis3953, int _argc3945, V D_3951, V i_3952, V _a3949, V _a3950, V[] _rest3946) => {
MC[] _mc3954 = _mc;
return InvokeC(D_3951, "poly", ref _mc3954[292], Arr(Arr(((V)((43.4 + (ToNum(i_3952) * 1.1)))), ((V)(9.6)), ((V)(zc_3880))), Arr(((V)((44.1 + (ToNum(i_3952) * 1.1)))), ((V)(9.6)), ((V)(zc_3880))), Arr(((V)((44.1 + (ToNum(i_3952) * 1.1)))), ((V)((10D + (ToNum(i_3952) * 0.45)))), ((V)(zc_3880))), Arr(((V)((43.4 + (ToNum(i_3952) * 1.1)))), ((V)((10D + (ToNum(i_3952) * 0.45)))), ((V)(zc_3880)))), Z3_41);
}, 2, "", true));
InvokeC(PW_3884, "line", ref _mc3865[294], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis3962, int _argc3955, V t_3961, V _a3958, V _a3959, V _a3960, V[] _rest3956) => {
double a_3963 = 0;
a_3963 = (0.6 + (ToNum(t_3961) * ((2D * PI_17) - 1.2)));
return new Tup(((V)((47.9 + (FdLibm.Sin(a_3963) * 0.55)))), ((V)((10.4 + (FdLibm.Cos(a_3963) * 0.55)))), ((V)(zc_3880)));
return default;
}, 1, "", true)), Z3_41, ((V)(0.18)));
Call(seg_56, V.Undef, PW_3884, Arr(((V)(47.9)), ((V)(10.4)), ((V)(zc_3880))), Arr(((V)(47.9)), ((V)(11.1)), ((V)(zc_3880))), Z3_41, ((V)(0.18)));
Call(on_3840, V.Undef, SB_3846, InvokeC(Arr(GR_3876, MI_3875, EH_3877, FLm_3881, FLi_3882, PW_3884), "concat", ref _mc3865[295], LV_3883));
InvokeC(stones_3848, "forEach", ref _mc3865[296], Fn((V _arrowThis3972, int _argc3964, V S_3970, V i_3971, V _a3968, V _a3969, V[] _rest3965) => {
IC[] _ic3998 = _ic;
V cx_3973 = default;
V cy_3974 = default;
V cz_3975 = default;
V rx_3976 = default;
V ry_3977 = default;
V pt_3978 = default;
V HLs_3979 = default;
V FK_3980 = default;
V p_3981 = default;
V n_3982 = default;
{ V _t3983 = GetK(SL_3849, i_3971);
{ V _t3984 = ListOf(_t3983);
{ V _t3985 = GetIdx(_t3984, 0D);
cx_3973 = _t3985; }
{ V _t3986 = GetIdx(_t3984, 1D);
cy_3974 = _t3986; }
{ V _t3987 = GetIdx(_t3984, 2D);
cz_3975 = _t3987; }
{ V _t3988 = GetIdx(_t3984, 3D);
rx_3976 = _t3988; }
{ V _t3989 = GetIdx(_t3984, 4D);
ry_3977 = _t3989; }
} }
pt_3978 = FnTup((V _arrowThis3997, int _argc3990, V d_3996, V _a3993, V _a3994, V _a3995, V[] _rest3991) => {
d_3996 = Call(nz_38, V.Undef, d_3996);
return new Tup(Arr(Add(cx_3973, ((V)((ToNum(GetI(d_3996, 0)) * ToNum(rx_3976))))), Add(cy_3974, ((V)((ToNum(GetI(d_3996, 1)) * ToNum(ry_3977))))), Add(cz_3975, ((V)((ToNum(GetI(d_3996, 2)) * ToNum(rx_3976)))))), Call(nz_38, V.Undef, Arr(((V)((ToNum(GetI(d_3996, 0)) / ToNum(rx_3976)))), ((V)((ToNum(GetI(d_3996, 1)) / ToNum(ry_3977)))), ((V)((ToNum(GetI(d_3996, 2)) / ToNum(rx_3976)))))));
return default;
}, 1, "", true);
HLs_3979 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[228], _ln[228], ((V)(0.6))));
FK_3980 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, GetC(S_3970, "col", ref _ic3998[71]), ((V)(0.7))), Lit(ref _sh[229], _ln[229], ((V)(0.8))));
{ Tup _t3999 = CallT(pt_3978, V.Undef, Arr(((V)((-0.35))), ((V)(1D)), ((V)((-0.3))))).Listed();
p_3981 = _t3999.Get(0);
n_3982 = _t3999.Get(1);
}
Call(spot_46, V.Undef, HLs_3979, p_3981, n_3982, ((V)((ToNum(rx_3976) * 0.28))), ((V)((ToNum(rx_3976) * 0.18))), ((V)(0.5)), ((V)(8D)));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis4006, int _argc4000, V _a4002, V _a4003, V _a4004, V _a4005, V[] _rest4001) => {
{ Tup _t4007 = CallT(pt_3978, V.Undef, Arr(((V)(((ToNum(Call(R_3841, V.Undef)) - 0.5) * 1.2))), ((V)(1D)), ((V)(((ToNum(Call(R_3841, V.Undef)) - 0.5) * 1.2))))).Listed();
p_3981 = _t4007.Get(0);
n_3982 = _t4007.Get(1);
}
Call(spot_46, V.Undef, FK_3980, p_3981, n_3982, ((V)((0.12 + (ToNum(Call(R_3841, V.Undef)) * 0.12)))), ((V)((0.1 + (ToNum(Call(R_3841, V.Undef)) * 0.08)))), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_3840, V.Undef, S_3970, Arr(FK_3980, HLs_3979));
return default;
}, 2, "", true));
}
BT_3850 = Call(at_49, V.Undef, o_3839, Arr(((V)(0D)), ((V)(16D)), ((V)(0D))), CH_19);
if (Truthy(BT_3850)) {
V B1_4008 = default;
V B2_4009 = default;
V SC_4010 = default;
B1_4008 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[230], _ln[230], ((V)(0.55))));
B2_4009 = Call(dec_44, V.Undef, ((V)("#8e989f")), Lit(ref _sh[231], _ln[231], ((V)(0.5))));
SC_4010 = Call(dec_44, V.Undef, ((V)("#3a3e44")), Lit(ref _sh[232], _ln[232], ((V)(0.85))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3865[297], Fn((V _arrowThis4018, int _argc4011, V s_4017, V _a4014, V _a4015, V _a4016, V[] _rest4012) => {
return Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis4026, int _argc4019, V k_4025, V _a4022, V _a4023, V _a4024, V[] _rest4020) => {
return Call(seg_56, V.Undef, (NumTruthy((ToNum(k_4025) % 2D)) ? B2_4009 : B1_4008), Arr(((V)((-39.4))), ((V)(17D)), ((V)((ToNum(s_4017) * (2.1 + (ToNum(k_4025) * 0.6)))))), Arr(((V)(39.4)), ((V)(17D)), ((V)((ToNum(s_4017) * (2.1 + (ToNum(k_4025) * 0.6)))))), Y3_40, ((V)((0.14 + ((ToNum(k_4025) % 2D) * 0.06)))));
}, 1, "", true));
}, 1, "", true));
Call(seg_56, V.Undef, B1_4008, Arr(((V)((-39.4))), ((V)(16.4)), ((V)(5D))), Arr(((V)(39.4)), ((V)(16.4)), ((V)(5D))), Z3_41, ((V)(0.25)));
InvokeC(Arr(Arr(((V)(38.6)), ((V)(3.3))), Arr(((V)(38.6)), ((V)((-3.3)))), Arr(((V)((-38.6))), ((V)(3.3))), Arr(((V)((-38.6))), ((V)((-3.3))))), "forEach", ref _mc3865[298], Fn((V _arrowThis4038, int _argc4027, V _a4029, V _a4030, V _a4031, V _a4032, V[] _rest4028) => {
V x_4035 = default;
V z_4037 = default;
{ V _t4033 = ListOf(_a4029);
{ V _t4034 = GetIdx(_t4033, 0D);
x_4035 = _t4034; }
{ V _t4036 = GetIdx(_t4033, 1D);
z_4037 = _t4036; }
}
Call(spot_46, V.Undef, SC_4010, Arr(x_4035, ((V)(17D)), z_4037), Y3_40, ((V)(0.38)), ((V)(0.38)), ((V)(0D)), ((V)(8D)));
Call(seg_56, V.Undef, B1_4008, Arr(((V)((ToNum(x_4035) - 0.3))), ((V)(17D)), z_4037), Arr(Add(x_4035, ((V)(0.3))), ((V)(17D)), z_4037), Y3_40, ((V)(0.1)));
return default;
}, 1, "", true));
Call(on_3840, V.Undef, BT_3850, Arr(B2_4009, B1_4008, SC_4010, Call(cyl_12, V.Undef, ((V)(38.6)), ((V)(17D)), ((V)(0D)), ((V)(0.9)), ((V)(0.5)), ((V)("#9aa3aa")), Call(M__24, V.Undef, Lit(ref _sh[233], _ln[233], ((V)(10D)))))));
}
FP_3851 = Call(at_49, V.Undef, o_3839, Arr(((V)(0D)), ((V)(30D)), ((V)(18.7))), GL_3844);
if (Truthy(FP_3851)) {
V SM_4039 = default;
V FPr_4040 = default;
V ED_4041 = default;
SM_4039 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[234], _ln[234], ((V)(0.1))));
FPr_4040 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[235], _ln[235], ((V)(0.18))));
ED_4041 = Call(dec_44, V.Undef, ((V)("#78c4a8")), Lit(ref _sh[236], _ln[236], ((V)(0.8))));
InvokeC(Arr(Arr(((V)((-36D))), ((V)(24D)), ((V)(4D)), ((V)(2.6))), Arr(((V)((-31D))), ((V)(22D)), ((V)(2D)), ((V)(1.4))), Arr(((V)(22D)), ((V)(40D)), ((V)(3D)), ((V)(2D))), Arr(((V)(44D)), ((V)(21D)), ((V)(2.2)), ((V)(1.6)))), "forEach", ref _mc3865[299], Fn((V _arrowThis4057, int _argc4042, V _a4044, V _a4045, V _a4046, V _a4047, V[] _rest4043) => {
V x_4050 = default;
V y_4052 = default;
V rx_4054 = default;
V ry_4056 = default;
{ V _t4048 = ListOf(_a4044);
{ V _t4049 = GetIdx(_t4048, 0D);
x_4050 = _t4049; }
{ V _t4051 = GetIdx(_t4048, 1D);
y_4052 = _t4051; }
{ V _t4053 = GetIdx(_t4048, 2D);
rx_4054 = _t4053; }
{ V _t4055 = GetIdx(_t4048, 3D);
ry_4056 = _t4055; }
}
return Call(spot_46, V.Undef, SM_4039, Arr(x_4050, y_4052, ((V)(19D))), Z3_41, rx_4054, ry_4056, ((V)(0.3)), ((V)(12D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis4065, int _argc4058, V i_4064, V _a4061, V _a4062, V _a4063, V[] _rest4059) => {
MC[] _mc4083 = _mc;
return InvokeC(Arr(((V)(1.2)), ((V)(0.85)), ((V)(0.5))), "forEach", ref _mc4083[301], Fn((V _arrowThis4073, int _argc4066, V k_4072, V _a4069, V _a4070, V _a4071, V[] _rest4067) => {
MC[] _mc4082 = _mc;
return InvokeC(FPr_4040, "line", ref _mc4082[300], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis4081, int _argc4074, V t_4080, V _a4077, V _a4078, V _a4079, V[] _rest4075) => {
return new Tup(((V)(((26D + (ToNum(i_4064) * 1.8)) + ((FdLibm.Cos(((ToNum(t_4080) * 2D) * PI_17)) * ToNum(k_4072)) * 0.8)))), ((V)(((22.5 - (ToNum(i_4064) * 0.5)) + (FdLibm.Sin(((ToNum(t_4080) * 2D) * PI_17)) * ToNum(k_4072))))), ((V)(19D)));
}, 1, "", true)), Z3_41, ((V)(0.1)));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3865[302], Fn((V _arrowThis4091, int _argc4084, V s_4090, V _a4087, V _a4088, V _a4089, V[] _rest4085) => {
return Call(seg_56, V.Undef, ED_4041, Arr(((V)((ToNum(s_4090) * 54D))), ((V)(15.3)), ((V)(18.7))), Arr(((V)((ToNum(s_4090) * 54D))), ((V)(50.4)), ((V)(18.7))), Call(mul_36, V.Undef, X3_39, s_4090), ((V)(0.55)));
}, 1, "", true));
Call(on_3840, V.Undef, FP_3851, Arr(SM_4039, FPr_4040, ED_4041));
}
BPn_3852 = Call(at_49, V.Undef, o_3839, Arr(((V)(0D)), ((V)(30D)), ((V)((-18.7)))), ((V)("#14161a")));
if (Truthy(BPn_3852)) {
V RF_4092 = default;
V RF2_4093 = default;
V DS_4094 = default;
double zb_4095 = 0;
RF_4092 = Call(dec_44, V.Undef, ((V)("#ff9a4a")), Lit(ref _sh[237], _ln[237], ((V)(0.07))));
RF2_4093 = Call(dec_44, V.Undef, ((V)("#ffd9a0")), Lit(ref _sh[238], _ln[238], ((V)(0.16))));
DS_4094 = Call(dec_44, V.Undef, ((V)("#8a8f98")), Lit(ref _sh[239], _ln[239], ((V)(0.25))));
zb_4095 = (-18.4);
Call(spot_46, V.Undef, RF_4092, Arr(((V)(0D)), ((V)(24D)), ((V)(zb_4095))), Z3_41, ((V)(40D)), ((V)(6D)), ((V)(0D)), ((V)(20D)));
Call(spot_46, V.Undef, RF_4092, Arr(((V)(0D)), ((V)(21D)), ((V)(zb_4095))), Z3_41, ((V)(34D)), ((V)(3D)), ((V)(0D)), ((V)(18D)));
InvokeC(RF2_4093, "poly", ref _mc3865[303], Arr(Arr(((V)((-38D))), ((V)(17.4)), ((V)(zb_4095))), Arr(((V)(38D)), ((V)(17.4)), ((V)(zb_4095))), Arr(((V)(38D)), ((V)(18.4)), ((V)(zb_4095))), Arr(((V)((-38D))), ((V)(18.4)), ((V)(zb_4095)))), Z3_41);
Call(speck_55, V.Undef, DS_4094, ((V)(26D)), FnTup((V _arrowThis4104, int _argc4096, V u_4102, V v_4103, V _a4100, V _a4101, V[] _rest4097) => {
return new Tup(((V)(((-52D) + (ToNum(u_4102) * 104D)))), ((V)((16D + (ToNum(v_4103) * 34D)))), ((V)(zb_4095)));
}, 2, "", true), Z3_41, ((V)(0.1)), ((V)(0.3)), R_3841);
Call(on_3840, V.Undef, BPn_3852, Arr(RF_4092, RF2_4093, DS_4094));
}
RL_3853 = Call(at_49, V.Undef, o_3839, Arr(((V)(0D)), ((V)(51D)), ((V)(18.7))), CH_19, ((V)(0.6)), ((V)(1D)));
if (Truthy(RL_3853)) {
V H_4105 = default;
H_4105 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[240], _ln[240], ((V)(0.75))));
Call(seg_56, V.Undef, H_4105, Arr(((V)((-54D))), ((V)(51.1)), ((V)(19.16))), Arr(((V)(54D)), ((V)(51.1)), ((V)(19.16))), Z3_41, ((V)(0.25)));
Call(on_3840, V.Undef, RL_3853, Arr(H_4105));
}
return default;
}, 3, "", true)), ref _ic58[72]);
{
V arcW_4106 = default;
V f1_4107 = default;
V face_4108 = default;
V frame_4109 = default;
V an_4110 = default;
V em_4111 = default;
V fxEll_4112 = default;
V FONT_4113 = default;
V RG_4114 = default;
V ell_4115 = default;
V atS_4116 = default;
V GOLD_4117 = default;
V P2_4118 = default;
V L__4119 = default;
V NL_4120 = default;
V rq_4121 = default;
V cP_4122 = default;
V dash_4123 = default;
V ringL_4124 = default;
V vL_4125 = default;
V band3_4126 = default;
V spotC_4127 = default;
V heart_4128 = default;
V elS_4129 = default;
V flameG_4130 = default;
{ V _t4131 = K_10;
if (_t4131.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4131));
{ V _t4132 = Get(_t4131, "arcW");
arcW_4106 = _t4132; } }
f1_4107 = GetC(K_10, "f1", ref _ic58[73]);
{ V _t4133 = GetC(RD_8, "H23", ref _ic58[74]);
if (_t4133.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4133));
{ V _t4134 = Get(_t4133, "face");
face_4108 = _t4134; } }
{ V _t4135 = GetC(RD_8, "H16", ref _ic58[75]);
if (_t4135.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4135));
{ V _t4136 = Get(_t4135, "frame");
frame_4109 = _t4136; }
{ V _t4137 = Get(_t4135, "an");
an_4110 = _t4137; }
{ V _t4138 = Get(_t4135, "em");
em_4111 = _t4138; }
{ V _t4139 = Get(_t4135, "fxEll");
fxEll_4112 = _t4139; }
{ V _t4140 = Get(_t4135, "FONT");
FONT_4113 = _t4140; } }
{ V _t4141 = GetC(RD_8, "H22", ref _ic58[76]);
if (_t4141.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4141));
{ V _t4142 = Get(_t4141, "RG");
RG_4114 = _t4142; }
{ V _t4143 = Get(_t4141, "ell");
ell_4115 = _t4143; } }
atS_4116 = GetC(GetC(RD_8, "H3", ref _ic58[77]), "atS", ref _ic58[78]);
GOLD_4117 = ((V)("#e2b14a"));
P2_4118 = Fn((V _arrowThis4151, int _argc4144, V q_4150, V _a4147, V _a4148, V _a4149, V[] _rest4145) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_4107, V.Undef, GetI(q_4150, 0))).S(" ").V(Call(f1_4107, V.Undef, GetI(q_4150, 1))).End()));
}, 1, "", true);
L__4119 = Fn((V _arrowThis4161, int _argc4152, V cx_4158, V cz_4159, V yw_4160, V _a4157, V[] _rest4153) => {
double c_4162 = 0;
double s_4163 = 0;
c_4162 = FdLibm.Cos(ToNum((yw_4160 is var _t4164 && Truthy(_t4164) ? _t4164 : ((V)(0D)))));
s_4163 = FdLibm.Sin(ToNum((yw_4160 is var _t4165 && Truthy(_t4165) ? _t4165 : ((V)(0D)))));
return FnTup((V _arrowThis4175, int _argc4166, V u_4172, V y_4173, V v_4174, V _a4171, V[] _rest4167) => {
return new Tup(((V)((ToNum(Add(cx_4158, ((V)((ToNum(u_4172) * c_4162))))) - (ToNum(v_4174) * s_4163)))), y_4173, Add(Add(cz_4159, ((V)((ToNum(u_4172) * s_4163)))), ((V)((ToNum(v_4174) * c_4162)))));
}, 3, "", true);
return default;
}, 3, "", true);
NL_4120 = Fn((V _arrowThis4183, int _argc4176, V yw_4182, V _a4179, V _a4180, V _a4181, V[] _rest4177) => {
double c_4184 = 0;
double s_4185 = 0;
c_4184 = FdLibm.Cos(ToNum((yw_4182 is var _t4186 && Truthy(_t4186) ? _t4186 : ((V)(0D)))));
s_4185 = FdLibm.Sin(ToNum((yw_4182 is var _t4187 && Truthy(_t4187) ? _t4187 : ((V)(0D)))));
return FnTup((V _arrowThis4196, int _argc4188, V u_4194, V v_4195, V _a4192, V _a4193, V[] _rest4189) => {
return new Tup(((V)(((ToNum(u_4194) * c_4184) - (ToNum(v_4195) * s_4185)))), ((V)(0D)), ((V)(((ToNum(u_4194) * s_4185) + (ToNum(v_4195) * c_4184)))));
}, 2, "", true);
return default;
}, 1, "", true);
rq_4121 = Fn((V _arrowThis4209, int _argc4197, V L_4203, V u0_4204, V v0_4205, V u1_4206, V[] _rest4198) => {
V v1_4207 = default;
V y_4208 = default;
v1_4207 = (_argc4197 > 4 ? _rest4198[0] : V.Undef);
y_4208 = (_argc4197 > 5 ? _rest4198[1] : V.Undef);
return Arr(Call(L_4203, V.Undef, u0_4204, y_4208, v0_4205), Call(L_4203, V.Undef, u1_4206, y_4208, v0_4205), Call(L_4203, V.Undef, u1_4206, y_4208, v1_4207), Call(L_4203, V.Undef, u0_4204, y_4208, v1_4207));
}, 6, "", true);
cP_4122 = FnTup((V _arrowThis4221, int _argc4210, V cx_4216, V cz_4217, V r_4218, V a_4219, V[] _rest4211) => {
V y_4220 = default;
y_4220 = (_argc4210 > 4 ? _rest4211[0] : V.Undef);
return new Tup(Add(cx_4216, ((V)((FdLibm.Cos(ToNum(a_4219)) * ToNum(r_4218))))), y_4220, Add(cz_4217, ((V)((FdLibm.Sin(ToNum(a_4219)) * ToNum(r_4218))))));
}, 5, "", true);
dash_4123 = Fn((V _arrowThis4237, int _argc4222, V D_4228, V L_4229, V u0_4230, V v0_4231, V[] _rest4223) => {
MC[] _mc4260 = _mc;
V u1_4232 = default;
V v1_4233 = default;
V y_4234 = default;
V w_4235 = default;
V len_4236 = default;
u1_4232 = (_argc4222 > 4 ? _rest4223[0] : V.Undef);
v1_4233 = (_argc4222 > 5 ? _rest4223[1] : V.Undef);
y_4234 = (_argc4222 > 6 ? _rest4223[2] : V.Undef);
w_4235 = (_argc4222 > 7 ? _rest4223[3] : V.Undef);
len_4236 = (_argc4222 > 8 ? _rest4223[4] : V.Undef);
return InvokeC(Arr(Arr(u0_4230, v0_4231, u1_4232, v0_4231), Arr(u1_4232, v0_4231, u1_4232, v1_4233), Arr(u1_4232, v1_4233, u0_4230, v1_4233), Arr(u0_4230, v1_4233, u0_4230, v0_4231)), "forEach", ref _mc4260[305], Fn((V _arrowThis4253, int _argc4238, V _a4240, V _a4241, V _a4242, V _a4243, V[] _rest4239) => {
MC[] _mc4259 = _mc;
double n_4254 = 0;
V a_4246 = default;
V b_4248 = default;
V c_4250 = default;
V d_4252 = default;
{ V _t4244 = ListOf(_a4240);
{ V _t4245 = GetIdx(_t4244, 0D);
a_4246 = _t4245; }
{ V _t4247 = GetIdx(_t4244, 1D);
b_4248 = _t4247; }
{ V _t4249 = GetIdx(_t4244, 2D);
c_4250 = _t4249; }
{ V _t4251 = GetIdx(_t4244, 3D);
d_4252 = _t4251; }
}
n_4254 = Max(2D, Round((Hypot((ToNum(c_4250) - ToNum(a_4246)), (ToNum(d_4252) - ToNum(b_4248))) / ToNum(len_4236))));
{
double i_4255 = 0;
i_4255 = 0D;
while (true) {
if (!((i_4255 < n_4254))) break;
double t0_4257 = 0;
double t1_4258 = 0;
t0_4257 = (i_4255 / n_4254);
t1_4258 = ((i_4255 + 1D) / n_4254);
InvokeC(D_4228, "line", ref _mc4259[304], Arr(Call(L_4229, V.Undef, Add(a_4246, ((V)(((ToNum(c_4250) - ToNum(a_4246)) * t0_4257)))), y_4234, Add(b_4248, ((V)(((ToNum(d_4252) - ToNum(b_4248)) * t0_4257))))), Call(L_4229, V.Undef, Add(a_4246, ((V)(((ToNum(c_4250) - ToNum(a_4246)) * t1_4258)))), y_4234, Add(b_4248, ((V)(((ToNum(d_4252) - ToNum(b_4248)) * t1_4258)))))), Y3_40, w_4235);
i_4255 = (i_4255 + 2D);
}
}
return default;
}, 1, "", true));
}, 9, "", true);
ringL_4124 = Fn((V _arrowThis4277, int _argc4261, V D_4267, V cx_4268, V cz_4269, V rf_4270, V[] _rest4262) => {
MC[] _mc4295 = _mc;
V y_4271 = default;
V w_4272 = default;
V a0_4273 = default;
V a1_4274 = default;
V m_4275 = default;
V wob_4276 = default;
y_4271 = (_argc4261 > 4 ? _rest4262[0] : V.Undef);
w_4272 = (_argc4261 > 5 ? _rest4262[1] : V.Undef);
a0_4273 = (_argc4261 > 6 ? _rest4262[2] : V.Undef);
a1_4274 = (_argc4261 > 7 ? _rest4262[3] : V.Undef);
m_4275 = (_argc4261 > 8 ? _rest4262[4] : V.Undef);
wob_4276 = (_argc4261 > 9 ? _rest4262[5] : V.Undef);
return InvokeC(D_4267, "line", ref _mc4295[306], Call(wv_43, V.Undef, m_4275, Fn((V _arrowThis4285, int _argc4278, V t_4284, V _a4281, V _a4282, V _a4283, V[] _rest4279) => {
V a_4286 = default;
a_4286 = Add(a0_4273, ((V)(((ToNum(a1_4274) - ToNum(a0_4273)) * ToNum(t_4284)))));
return Call(cP_4122, V.Undef, cx_4268, cz_4269, Call(rf_4270, V.Undef, y_4271), a_4286, Add(y_4271, (Truthy(wob_4276) ? Call(wob_4276, V.Undef, a_4286) : ((V)(0D)))));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, m_4275, FnTup((V _arrowThis4294, int _argc4287, V t_4293, V _a4290, V _a4291, V _a4292, V[] _rest4288) => {
return CallT(cN_42, V.Undef, Add(a0_4273, ((V)(((ToNum(a1_4274) - ToNum(a0_4273)) * ToNum(t_4293))))));
}, 1, "", true)), w_4272);
}, 10, "", true);
vL_4125 = Fn((V _arrowThis4310, int _argc4296, V D_4302, V cx_4303, V cz_4304, V rf_4305, V[] _rest4297) => {
MC[] _mc4320 = _mc;
V a_4306 = default;
V y0_4307 = default;
V y1_4308 = default;
V w_4309 = default;
a_4306 = (_argc4296 > 4 ? _rest4297[0] : V.Undef);
y0_4307 = (_argc4296 > 5 ? _rest4297[1] : V.Undef);
y1_4308 = (_argc4296 > 6 ? _rest4297[2] : V.Undef);
w_4309 = (_argc4296 > 7 ? _rest4297[3] : V.Undef);
return InvokeC(D_4302, "line", ref _mc4320[307], Call(wv_43, V.Undef, ((V)(6D)), Fn((V _arrowThis4318, int _argc4311, V t_4317, V _a4314, V _a4315, V _a4316, V[] _rest4312) => {
V y_4319 = default;
y_4319 = Add(y0_4307, ((V)(((ToNum(y1_4308) - ToNum(y0_4307)) * ToNum(t_4317)))));
return Call(cP_4122, V.Undef, cx_4303, cz_4304, Call(rf_4305, V.Undef, y_4319), a_4306, y_4319);
return default;
}, 1, "", true)), Call(cN_42, V.Undef, a_4306), w_4309);
}, 8, "", true);
band3_4126 = Fn((V _arrowThis4336, int _argc4321, V D_4327, V cx_4328, V cz_4329, V rf_4330, V[] _rest4322) => {
V y0_4331 = default;
V y1_4332 = default;
V a0_4333 = default;
V a1_4334 = default;
V m_4335 = default;
y0_4331 = (_argc4321 > 4 ? _rest4322[0] : V.Undef);
y1_4332 = (_argc4321 > 5 ? _rest4322[1] : V.Undef);
a0_4333 = (_argc4321 > 6 ? _rest4322[2] : V.Undef);
a1_4334 = (_argc4321 > 7 ? _rest4322[3] : V.Undef);
m_4335 = (_argc4321 > 8 ? _rest4322[4] : V.Undef);
return Call(rep_28, V.Undef, m_4335, Fn((V _arrowThis4344, int _argc4337, V i_4343, V _a4340, V _a4341, V _a4342, V[] _rest4338) => {
MC[] _mc4347 = _mc;
V p_4345 = default;
V q_4346 = default;
p_4345 = Add(a0_4333, ((V)((((ToNum(a1_4334) - ToNum(a0_4333)) * ToNum(i_4343)) / ToNum(m_4335)))));
q_4346 = Add(a0_4333, ((V)((((ToNum(a1_4334) - ToNum(a0_4333)) * ToNum(Add(i_4343, ((V)(1D))))) / ToNum(m_4335)))));
InvokeC(D_4327, "poly", ref _mc4347[308], Arr(Call(cP_4122, V.Undef, cx_4328, cz_4329, Call(rf_4330, V.Undef, y0_4331), p_4345, y0_4331), Call(cP_4122, V.Undef, cx_4328, cz_4329, Call(rf_4330, V.Undef, y0_4331), q_4346, y0_4331), Call(cP_4122, V.Undef, cx_4328, cz_4329, Call(rf_4330, V.Undef, y1_4332), q_4346, y1_4332), Call(cP_4122, V.Undef, cx_4328, cz_4329, Call(rf_4330, V.Undef, y1_4332), p_4345, y1_4332)), Call(cN_42, V.Undef, ((V)((ToNum(Add(p_4345, q_4346)) / 2D)))));
return default;
}, 1, "", true));
}, 9, "", true);
spotC_4127 = Fn((V _arrowThis4363, int _argc4348, V D_4354, V cx_4355, V cz_4356, V rf_4357, V[] _rest4349) => {
V a_4358 = default;
V y_4359 = default;
V rx_4360 = default;
V ry_4361 = default;
V rot_4362 = default;
a_4358 = (_argc4348 > 4 ? _rest4349[0] : V.Undef);
y_4359 = (_argc4348 > 5 ? _rest4349[1] : V.Undef);
rx_4360 = (_argc4348 > 6 ? _rest4349[2] : V.Undef);
ry_4361 = (_argc4348 > 7 ? _rest4349[3] : V.Undef);
rot_4362 = (_argc4348 > 8 ? _rest4349[4] : V.Undef);
return Call(spot_46, V.Undef, D_4354, Call(cP_4122, V.Undef, cx_4355, cz_4356, Call(rf_4357, V.Undef, y_4359), a_4358, y_4359), Call(cN_42, V.Undef, a_4358), rx_4360, ry_4361, (rot_4362 is var _t4364 && Truthy(_t4364) ? _t4364 : ((V)(0D))), ((V)(8D)));
}, 9, "", true);
heart_4128 = Fn((V _arrowThis4377, int _argc4365, V D_4371, V cx_4372, V y_4373, V cz_4374, V[] _rest4366) => {
MC[] _mc4389 = _mc;
V s_4375 = default;
V a_4376 = default;
s_4375 = (_argc4365 > 4 ? _rest4366[0] : V.Undef);
a_4376 = (_argc4365 > 5 ? _rest4366[1] : V.Undef);
return InvokeC(D_4371, "poly", ref _mc4389[309], Call(rep_28, V.Undef, ((V)(20D)), FnTup((V _arrowThis4385, int _argc4378, V i_4384, V _a4381, V _a4382, V _a4383, V[] _rest4379) => {
double th_4386 = 0;
double hx_4387 = 0;
double hy_4388 = 0;
th_4386 = (((ToNum(i_4384) / 20D) * 2D) * PI_17);
hx_4387 = Pow(FdLibm.Sin(th_4386), 3D);
hy_4388 = (((((13D * FdLibm.Cos(th_4386)) - (5D * FdLibm.Cos((2D * th_4386)))) - (2D * FdLibm.Cos((3D * th_4386)))) - FdLibm.Cos((4D * th_4386))) / 16D);
return new Tup(Add(cx_4372, ((V)((((hx_4387 * FdLibm.Cos(ToNum(a_4376))) - (hy_4388 * FdLibm.Sin(ToNum(a_4376)))) * ToNum(s_4375))))), y_4373, Add(cz_4374, ((V)((((hx_4387 * FdLibm.Sin(ToNum(a_4376))) + (hy_4388 * FdLibm.Cos(ToNum(a_4376)))) * ToNum(s_4375))))));
return default;
}, 1, "", true)), Y3_40);
}, 6, "", true);
elS_4129 = FnTup((V _arrowThis4401, int _argc4390, V c_4396, V rx_4397, V ry_4398, V rz_4399, V[] _rest4391) => {
V d_4400 = default;
d_4400 = (_argc4390 > 4 ? _rest4391[0] : V.Undef);
d_4400 = Call(nz_38, V.Undef, d_4400);
return new Tup(Arr(Add(GetI(c_4396, 0), ((V)((ToNum(GetI(d_4400, 0)) * ToNum(rx_4397))))), Add(GetI(c_4396, 1), ((V)((ToNum(GetI(d_4400, 1)) * ToNum(ry_4398))))), Add(GetI(c_4396, 2), ((V)((ToNum(GetI(d_4400, 2)) * ToNum(rz_4399)))))), Call(nz_38, V.Undef, Arr(((V)((ToNum(GetI(d_4400, 0)) / ToNum(rx_4397)))), ((V)((ToNum(GetI(d_4400, 1)) / ToNum(ry_4398)))), ((V)((ToNum(GetI(d_4400, 2)) / ToNum(rz_4399)))))));
return default;
}, 5, "", true);
flameG_4130 = Fn((V _arrowThis4411, int _argc4402, V c_4408, V P_4409, V id_4410, V _a4407, V[] _rest4403) => {
MC[] _mc4414 = _mc;
IC[] _ic4415 = _ic;
V q_4412 = default;
V k_4413 = default;
q_4412 = InvokeC(c_4408, "p", ref _mc4414[310], GetI(P_4409, 0), GetI(P_4409, 1), GetI(P_4409, 2));
k_4413 = GetC(c_4408, "k", ref _ic4415[79]);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_4118, V.Undef, q_4412)).S(") scale(").V(Call(f1_4107, V.Undef, k_4413)).S(")\"><ellipse cy=\"-1.4\" rx=\"4.4\" ry=\"4.8\" fill=\"url(#").V(id_4410).S(")\">").V(Call(an_4110, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.5;0.75;0.4")), ((V)(1.6)))).S("</ellipse><g><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;7;-5;4;0\" dur=\"1.5s\" repeatCount=\"indefinite\"/><path d=\"M0 -3.8Q1.7 -1.3 0.5 0.4Q0 0.7 -0.5 0.4Q-1.6 -1 0 -3.8Z\" fill=\"#ffd24a\" stroke=\"#ff8a2a\" stroke-width=\"0.22\"/><path d=\"M0 -1.6Q0.6 -0.6 0.2 0.2Q-0.5 -0.4 0 -1.6Z\" fill=\"#fff6d0\"/></g><ellipse cy=\"0.45\" rx=\"0.35\" ry=\"0.5\" fill=\"#5a8aff\" opacity=\"0.7\"/></g>").End()));
return default;
}, 3, "", true);
SetC(N_16, "coupons25", Fn((V _arrowThis4423, int _argc4416, V S_4422, V _a4419, V _a4420, V _a4421, V[] _rest4417) => {
MC[] _mc4440 = _mc;
V R_4424 = default;
V CC_4425 = default;
V PCs_4426 = default;
V YW_4427 = default;
double TH_4428 = 0;
V SH_4429 = default;
V T_4430 = default;
R_4424 = Call(R0_30, V.Undef, ((V)("coupons25L")));
CC_4425 = Arr(((V)("#efe6cf")), ((V)("#f6e27a")), ((V)("#f4b8c4")), ((V)("#bfe0b0")), ((V)("#f2ead8")), ((V)("#cfe2f2")));
PCs_4426 = Arr(((V)("#d9483b")), ((V)("#2b6fb8")), ((V)("#e07a1a")), ((V)("#3a8a3a")), ((V)("#7a3a9a")), ((V)("#d9483b")));
YW_4427 = Arr(((V)(0.06)), ((V)((-0.14))), ((V)(0.22)), ((V)((-0.05))), ((V)(0.12)), ((V)((-0.18))));
TH_4428 = 0.42;
SH_4429 = InvokeC(CC_4425, "map", ref _mc4440[311], Fn((V _arrowThis4439, int _argc4431, V col_4437, V i_4438, V _a4435, V _a4436, V[] _rest4432) => {
return Lit(ref _sh[241], _ln[241], col_4437, ((V)((6D + ((ToNum(Call(R_4424, V.Undef)) - 0.5) * 2.4)))), ((V)(((-1D) + ((ToNum(Call(R_4424, V.Undef)) - 0.5) * 2D)))), GetK(YW_4427, i_4438), ((V)((ToNum(i_4438) * TH_4428))), ((V)((18D - ((ToNum(i_4438) % 2D) * 1.6)))), ((V)((9.6 + ((ToNum(i_4438) % 3D) * 0.6)))));
}, 2, "", true));
T_4430 = GetIdx(SH_4429, (ToNum(GetLen(SH_4429)) - 1D));
return Lit(ref _sh[263], _ln[263], ((V)(40D)), ((V)(32D)), ((V)(1D)), ((V)(3D)), Fn((V _arrowThis4447, int _argc4441, V _a4443, V _a4444, V _a4445, V _a4446, V[] _rest4442) => {
MC[] _mc4456 = _mc;
IC[] _ic4534 = _ic;
V o_4448 = default;
V on_4449 = default;
V Rr_4450 = default;
V CO_4451 = default;
V TOPC_4452 = default;
V B1_4453 = default;
V B2_4454 = default;
V PEN_4455 = default;
o_4448 = Arr();
on_4449 = Call(glue_31, V.Undef, o_4448);
Rr_4450 = Call(R0_30, V.Undef, ((V)("coupons25")));
CO_4451 = Call(cyl_12, V.Undef, ((V)((-12.5))), ((V)(0D)), ((V)(5D)), ((V)(6.5)), ((V)(0.8)), ((V)("#b98a56")), Lit(ref _sh[242], _ln[242], ((V)(26D)), ((V)("fab"))));
PushC(o_4448, ref _mc4456[312], CO_4451);
{
V D1_4457 = default;
V D2_4458 = default;
V RA_4459 = default;
V RB_4460 = default;
V PR_4461 = default;
V disk_4462 = default;
D1_4457 = Call(dec_44, V.Undef, ((V)("#7a5232")), Lit(ref _sh[243], _ln[243], ((V)(0.75))));
D2_4458 = Call(dec_44, V.Undef, ((V)("#dcb486")), Lit(ref _sh[244], _ln[244], ((V)(0.65))));
RA_4459 = Call(dec_44, V.Undef, ((V)("#5a3018")), Lit(ref _sh[245], _ln[245], ((V)(0.42))));
RB_4460 = Call(dec_44, V.Undef, ((V)("#6a3a1a")), Lit(ref _sh[246], _ln[246], ((V)(0.14))));
PR_4461 = Call(dec_44, V.Undef, ((V)("#7a2a2a")), Lit(ref _sh[247], _ln[247], ((V)(0.16))));
disk_4462 = FnTup((V _arrowThis4471, int _argc4463, V u_4469, V v_4470, V _a4467, V _a4468, V[] _rest4464) => {
double a_4472 = 0;
double r_4473 = 0;
a_4472 = ((ToNum(u_4469) * 2D) * PI_17);
r_4473 = (System.Math.Sqrt(ToNum(v_4470)) * 6.1);
return new Tup(((V)(((-12.5) + (FdLibm.Cos(a_4472) * r_4473)))), ((V)(0.8)), ((V)((5D + (FdLibm.Sin(a_4472) * r_4473)))));
return default;
}, 2, "", true);
Call(speck_55, V.Undef, D1_4457, ((V)(40D)), disk_4462, Y3_40, ((V)(0.06)), ((V)(0.16)), Rr_4450);
Call(speck_55, V.Undef, D2_4458, ((V)(30D)), disk_4462, Y3_40, ((V)(0.06)), ((V)(0.14)), Rr_4450);
Call(rep_28, V.Undef, ((V)(28D)), Fn((V _arrowThis4481, int _argc4474, V i_4480, V _a4477, V _a4478, V _a4479, V[] _rest4475) => {
double a_4482 = 0;
a_4482 = ((((ToNum(i_4480) / 28D) * 2D) * PI_17) + (ToNum(Call(Rr_4450, V.Undef)) * 0.2));
Call(spot_46, V.Undef, D1_4457, Arr(((V)(((-12.5) + (FdLibm.Cos(a_4482) * 6.5)))), ((V)((0.2 + (ToNum(Call(Rr_4450, V.Undef)) * 0.4)))), ((V)((5D + (FdLibm.Sin(a_4482) * 6.5))))), Call(cN_42, V.Undef, ((V)(a_4482))), ((V)(0.18)), ((V)(0.12)), ((V)(0D)), ((V)(5D)));
return default;
}, 1, "", true));
InvokeC(RB_4460, "poly", ref _mc4456[313], Call(elP_45, V.Undef, Arr(((V)((-11.5))), ((V)(0.8)), ((V)(4D))), X3_39, Z3_41, ((V)(3.9)), ((V)(3.9)), ((V)(24D))), Y3_40);
Call(ringY_51, V.Undef, RA_4459, ((V)((-11.5))), ((V)(4D)), ((V)(3.7)), ((V)(0.8)), ((V)(0.32)), ((V)(36D)));
Call(ringY_51, V.Undef, RA_4459, ((V)((-11.1))), ((V)(4.4)), ((V)(3.4)), ((V)(0.8)), ((V)(0.12)), ((V)(30D)));
Call(ringY_51, V.Undef, PR_4461, ((V)((-12.5))), ((V)(5D)), ((V)(5.5)), ((V)(0.8)), ((V)(0.22)), ((V)(40D)));
Call(ringY_51, V.Undef, PR_4461, ((V)((-12.5))), ((V)(5D)), ((V)(4.9)), ((V)(0.8)), ((V)(0.1)), ((V)(40D)));
Call(on_4449, V.Undef, CO_4451, Arr(D1_4457, D2_4458, RB_4460, RA_4459, PR_4461));
}
TOPC_4452 = V.Null;
InvokeC(SH_4429, "forEach", ref _mc4456[319], Fn((V _arrowThis4491, int _argc4483, V s_4489, V i_4490, V _a4487, V _a4488, V[] _rest4484) => {
MC[] _mc4502 = _mc;
IC[] _ic4501 = _ic;
V L_4492 = default;
V C_4493 = default;
V yt_4494 = default;
double hw_4495 = 0;
double hd_4496 = 0;
V DS_4497 = default;
V PB_4498 = default;
V TX_4499 = default;
V SG_4500 = default;
L_4492 = Call(L__4119, V.Undef, GetC(s_4489, "cx", ref _ic4501[80]), GetC(s_4489, "cz", ref _ic4501[81]), GetC(s_4489, "yaw", ref _ic4501[82]));
C_4493 = Call(box_11, V.Undef, GetC(s_4489, "cx", ref _ic4501[83]), GetC(s_4489, "y", ref _ic4501[84]), GetC(s_4489, "cz", ref _ic4501[85]), GetC(s_4489, "w", ref _ic4501[86]), ((V)(TH_4428)), GetC(s_4489, "d", ref _ic4501[87]), GetC(s_4489, "col", ref _ic4501[88]), Lit(ref _sh[248], _ln[248], ((V)(0.15)), GetC(s_4489, "yaw", ref _ic4501[89]), ((V)("fab"))));
PushC(o_4448, ref _mc4502[314], C_4493);
TOPC_4452 = C_4493;
yt_4494 = Add(GetC(s_4489, "y", ref _ic4501[90]), ((V)(TH_4428)));
hw_4495 = ((ToNum(GetC(s_4489, "w", ref _ic4501[91])) / 2D) - 0.8);
hd_4496 = ((ToNum(GetC(s_4489, "d", ref _ic4501[92])) / 2D) - 0.8);
DS_4497 = Call(dec_44, V.Undef, ((V)("#9a9080")), Lit(ref _sh[249], _ln[249], ((V)(0.55))));
PB_4498 = Call(dec_44, V.Undef, GetK(PCs_4426, i_4490));
TX_4499 = Call(dec_44, V.Undef, ((V)("#aaa498")), Lit(ref _sh[250], _ln[250], ((V)(0.6))));
SG_4500 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, GetC(s_4489, "col", ref _ic4501[93]), ((V)(0.86))));
Call(dash_4123, V.Undef, DS_4497, L_4492, ((V)((-hw_4495))), ((V)((-hd_4496))), ((V)(hw_4495)), ((V)(hd_4496)), yt_4494, ((V)(0.06)), ((V)(0.8)));
InvokeC(PB_4498, "poly", ref _mc4502[315], Call(rq_4121, V.Undef, L_4492, ((V)(((-hw_4495) + 0.5))), ((V)(((-hd_4496) + 0.5))), ((V)(((-hw_4495) + 6.2))), ((V)((hd_4496 - 0.5))), yt_4494), Y3_40);
InvokeC((SEqN(i_4490, (ToNum(GetLen(SH_4429)) - 1D)) ? Arr(((V)((-0.3))), ((V)(1.1))) : Arr(((V)((-2.6))), ((V)((-1D))), ((V)(0.6)), ((V)(2.2)))), "forEach", ref _mc4502[316], Fn((V _arrowThis4511, int _argc4503, V v_4509, V k_4510, V _a4507, V _a4508, V[] _rest4504) => {
return Call(seg_56, V.Undef, TX_4499, Call(L_4492, V.Undef, ((V)(((-hw_4495) + 7.2))), yt_4494, v_4509), Call(L_4492, V.Undef, ((V)(((hw_4495 - 1D) - ((ToNum(k_4510) % 2D) * 3D)))), yt_4494, v_4509), Y3_40, ((V)(0.16)));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(1D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(0D))), Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))))), "forEach", ref _mc4502[318], Fn((V _arrowThis4523, int _argc4512, V _a4514, V _a4515, V _a4516, V _a4517, V[] _rest4513) => {
MC[] _mc4529 = _mc;
IC[] _ic4528 = _ic;
V n_4524 = default;
double u_4525 = 0;
double v_4526 = 0;
Tup e_4527 = default;
V a_4520 = default;
V b_4522 = default;
{ V _t4518 = ListOf(_a4514);
{ V _t4519 = GetIdx(_t4518, 0D);
a_4520 = _t4519; }
{ V _t4521 = GetIdx(_t4518, 1D);
b_4522 = _t4521; }
}
n_4524 = Call(Call(NL_4120, V.Undef, GetC(s_4489, "yaw", ref _ic4528[94])), V.Undef, a_4520, b_4522);
u_4525 = ((ToNum(a_4520) * ToNum(GetC(s_4489, "w", ref _ic4528[95]))) / 2D);
v_4526 = ((ToNum(b_4522) * ToNum(GetC(s_4489, "d", ref _ic4528[96]))) / 2D);
e_4527 = (Truthy(a_4520) ? new Tup(((V)(0D)), ((V)(((ToNum(GetC(s_4489, "d", ref _ic4528[97])) / 2D) - 0.3)))) : new Tup(((V)(((ToNum(GetC(s_4489, "w", ref _ic4528[98])) / 2D) - 0.3))), ((V)(0D))));
InvokeC(SG_4500, "line", ref _mc4529[317], Arr(Call(L_4492, V.Undef, ((V)((u_4525 - ToNum(e_4527.Get(0))))), Add(GetC(s_4489, "y", ref _ic4528[99]), ((V)((TH_4428 * 0.5)))), ((V)((v_4526 - ToNum(e_4527.Get(1)))))), Call(L_4492, V.Undef, Add(((V)(u_4525)), e_4527.Get(0)), Add(GetC(s_4489, "y", ref _ic4528[100]), ((V)((TH_4428 * 0.5)))), Add(((V)(v_4526)), e_4527.Get(1)))), n_4524, ((V)(0.12)));
return default;
}, 1, "", true));
Call(on_4449, V.Undef, C_4493, Arr(SG_4500, DS_4497, PB_4498, TX_4499));
return default;
}, 2, "", true));
{
V L_4530 = default;
V yt_4531 = default;
double hd_4532 = 0;
double u_4533 = 0;
L_4530 = Call(L__4119, V.Undef, GetC(T_4430, "cx", ref _ic4534[101]), GetC(T_4430, "cz", ref _ic4534[102]), GetC(T_4430, "yaw", ref _ic4534[103]));
yt_4531 = Add(Add(GetC(T_4430, "y", ref _ic4534[104]), ((V)(TH_4428))), ((V)(0.14)));
hd_4532 = (ToNum(GetC(T_4430, "d", ref _ic4534[105])) / 2D);
u_4533 = 2.4;
Call(on_4449, V.Undef, TOPC_4452, Call(pipe_23, V.Undef, InvokeC(Arr(Arr(((V)(u_4533)), ((V)((hd_4532 - 3.4)))), Arr(((V)(u_4533)), ((V)((hd_4532 + 0.8)))), Arr(((V)((u_4533 + 1.3))), ((V)((hd_4532 + 0.8)))), Arr(((V)((u_4533 + 1.3))), ((V)((hd_4532 - 2.6)))), Arr(((V)((u_4533 + 0.4))), ((V)((hd_4532 - 2.6)))), Arr(((V)((u_4533 + 0.4))), ((V)((hd_4532 + 0.2))))), "map", ref _mc4456[320], Fn((V _arrowThis4546, int _argc4535, V _a4537, V _a4538, V _a4539, V _a4540, V[] _rest4536) => {
V a_4543 = default;
V b_4545 = default;
{ V _t4541 = ListOf(_a4537);
{ V _t4542 = GetIdx(_t4541, 0D);
a_4543 = _t4542; }
{ V _t4544 = GetIdx(_t4541, 1D);
b_4545 = _t4544; }
}
return Call(L_4530, V.Undef, a_4543, yt_4531, b_4545);
}, 1, "", true)), ((V)(0.13)), ((V)("#c9ced3")), Call(M__24, V.Undef, Lit(ref _sh[251], _ln[251], ((V)(5D))))));
}
InvokeC(Arr(((V)((-13.6))), ((V)((-10.6)))), "forEach", ref _mc4456[322], Fn((V _arrowThis4554, int _argc4547, V z_4553, V _a4550, V _a4551, V _a4552, V[] _rest4548) => {
MC[] _mc4555 = _mc;
return PushC(o_4448, ref _mc4555[321], Call(arcW_4106, V.Undef, ((V)((-15D))), ((V)(0D)), z_4553, ((V)(1.7)), ((V)(1.15)), ((V)(0.55)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_17))), ((V)("#e8742a")), Call(PL_27, V.Undef, Lit(ref _sh[252], _ln[252], ((V)(18D))))));
}, 1, "", true));
B1_4453 = Call(box_11, V.Undef, ((V)((-8.2))), ((V)(0D)), ((V)((-11.9))), ((V)(10.4)), ((V)(0.28)), ((V)(1.1)), ((V)("#c9ced3")), Call(M__24, V.Undef, Lit(ref _sh[253], _ln[253], ((V)(0.2)), ((V)(0.08)))));
B2_4454 = Call(box_11, V.Undef, ((V)((-8.2))), ((V)(0.28)), ((V)((-12.3))), ((V)(10.4)), ((V)(0.28)), ((V)(1.1)), ((V)("#d5dde2")), Call(M__24, V.Undef, Lit(ref _sh[254], _ln[254], ((V)(0.2)), ((V)((-0.08))))));
InvokeC(o_4448, "push", ref _mc4456[323], B1_4453, B2_4454);
{
V H1_4556 = default;
H1_4556 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[255], _ln[255], ((V)(0.7))));
Call(seg_56, V.Undef, H1_4556, Arr(((V)((-12.4))), ((V)(0.57)), ((V)((-12.5)))), Arr(((V)((-3.6))), ((V)(0.57)), ((V)((-11.8)))), Y3_40, ((V)(0.14)));
Call(on_4449, V.Undef, B2_4454, Arr(H1_4556, Call(cyl_12, V.Undef, ((V)((-12.3))), ((V)(0.56)), ((V)((-12.1))), ((V)(0.5)), ((V)(0.14)), ((V)("#8a9096")), Call(M__24, V.Undef, Lit(ref _sh[256], _ln[256], ((V)(10D)))))));
}
PEN_4455 = Call(rod_22, V.Undef, Arr(((V)((-3.5))), ((V)(0.55)), ((V)(11.6))), Arr(((V)(11.5)), ((V)(0.55)), ((V)(12.8))), ((V)(0.55)), ((V)("#2b5fb8")), Call(PL_27, V.Undef, Lit(ref _sh[257], _ln[257], ((V)(10D)))));
PushC(o_4448, ref _mc4456[324], PEN_4455);
{
V H2_4557 = default;
H2_4557 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[258], _ln[258], ((V)(0.45))));
Call(seg_56, V.Undef, H2_4557, Arr(((V)((-3.2))), ((V)(1.05)), ((V)(11.5))), Arr(((V)(11.2)), ((V)(1.05)), ((V)(12.7))), Y3_40, ((V)(0.16)));
Call(on_4449, V.Undef, PEN_4455, Arr(H2_4557, Call(rod_22, V.Undef, Arr(((V)(11.5)), ((V)(0.55)), ((V)(12.8))), Arr(((V)(14.2)), ((V)(0.55)), ((V)(13D))), ((V)(0.62)), ((V)("#1d2a44")), Call(PL_27, V.Undef, Lit(ref _sh[259], _ln[259], ((V)(10D))))), Call(rod_22, V.Undef, Arr(((V)((-3.5))), ((V)(0.55)), ((V)(11.6))), Arr(((V)((-4.8))), ((V)(0.55)), ((V)(11.5))), ((V)(0.3)), ((V)("#c9ced3")), Call(M__24, V.Undef, Lit(ref _sh[260], _ln[260], ((V)(8D))))), Call(box_11, V.Undef, ((V)(12.8)), ((V)(1.15)), ((V)(13.45)), ((V)(2.6)), ((V)(0.2)), ((V)(0.32)), ((V)("#c9ced3")), Call(M__24, V.Undef, Lit(ref _sh[261], _ln[261], ((V)(0.1)), ((V)(0.07)))))));
}
return o_4448;
return default;
}, 0, "build", true), Fn((V _arrowThis4565, int _argc4558, V c_4564, V _a4561, V _a4562, V _a4563, V[] _rest4559) => {
IC[] _ic4569 = _ic;
V M_4566 = default;
double hw_4567 = 0;
double px_4568 = 0;
M_4566 = Call(frame_4109, V.Undef, GetC(c_4564, "p", ref _ic4569[106]), Arr(GetC(T_4430, "cx", ref _ic4569[107]), Add(Add(GetC(T_4430, "y", ref _ic4569[108]), ((V)(TH_4428))), ((V)(0.07))), GetC(T_4430, "cz", ref _ic4569[109])), Arr(((V)(FdLibm.Cos(ToNum(GetC(T_4430, "yaw", ref _ic4569[110]))))), ((V)(0D)), ((V)(FdLibm.Sin(ToNum(GetC(T_4430, "yaw", ref _ic4569[111])))))), Arr(((V)((-FdLibm.Sin(ToNum(GetC(T_4430, "yaw", ref _ic4569[112])))))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(GetC(T_4430, "yaw", ref _ic4569[113])))))));
hw_4567 = ((ToNum(GetC(T_4430, "w", ref _ic4569[114])) / 2D) - 0.8);
px_4568 = ((-hw_4567) + 3.35);
return Lit(ref _sh[262], _ln[262], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_4566).S("\"><text x=\"").V(Call(f1_4107, V.Undef, ((V)(px_4568)))).S("\" y=\"0.2\" text-anchor=\"middle\" ").V(FONT_4113).S(" font-size=\"2.5\" fill=\"#fff\">50\u00a2</text><text x=\"").V(Call(f1_4107, V.Undef, ((V)(px_4568)))).S("\" y=\"2.3\" text-anchor=\"middle\" ").V(FONT_4113).S(" font-size=\"1.25\" fill=\"#fff\">OFF</text><text x=\"").V(Call(f1_4107, V.Undef, ((V)(((-hw_4567) + 7.2))))).S("\" y=\"-1.9\" ").V(FONT_4113).S(" font-size=\"1.25\" fill=\"#3a352e\">Squish Mart</text><text x=\"").V(Call(f1_4107, V.Undef, ((V)(((-hw_4567) + 7.2))))).S("\" y=\"3.3\" font-family=\"monospace\" font-size=\"0.85\" fill=\"#b0302a\">EXP 03/09/98</text><g transform=\"translate(").V(Call(f1_4107, V.Undef, ((V)((hw_4567 - 2.8))))).S(" 1.9) rotate(-16)\" opacity=\"0.7\"><rect x=\"-3\" y=\"-0.95\" width=\"6\" height=\"1.9\" rx=\"0.35\" fill=\"none\" stroke=\"#c8303a\" stroke-width=\"0.22\"/><text y=\"0.45\" text-anchor=\"middle\" ").V(FONT_4113).S(" font-size=\"1.15\" fill=\"#c8303a\" letter-spacing=\"0.15\">EXPIRED</text></g></g>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic58[115]);
SetC(N_16, "candle25", Fn((V _arrowThis4577, int _argc4570, V S_4576, V _a4573, V _a4574, V _a4575, V[] _rest4571) => {
double JX_4578 = 0;
double JR_4579 = 0;
double JH_4580 = 0;
double DX_4581 = 0;
double DZ_4582 = 0;
V rJ_4583 = default;
JX_4578 = (-8D);
JR_4579 = 6.5;
JH_4580 = 11D;
DX_4581 = 11D;
DZ_4582 = 0D;
rJ_4583 = Fn((V _arrowThis4591, int _argc4584, V y_4590, V _a4587, V _a4588, V _a4589, V[] _rest4585) => {
return ((V)((JR_4579 * (LtN(y_4590, 0.8) ? (0.95 + ((0.05 * ToNum(y_4590)) / 0.8)) : (GtN(y_4590, (JH_4580 - 0.8)) ? (1D - ((0.07 * ((ToNum(y_4590) - JH_4580) + 0.8)) / 0.8)) : 1D)))));
}, 1, "", true);
return Lit(ref _sh[292], _ln[292], ((V)(44D)), ((V)(40D)), ((V)(1D)), ((V)(12D)), Fn((V _arrowThis4598, int _argc4592, V _a4594, V _a4595, V _a4596, V _a4597, V[] _rest4593) => {
MC[] _mc4608 = _mc;
V o_4599 = default;
V on_4600 = default;
V R_4601 = default;
double fr_4602 = 0;
V J_4603 = default;
V LD_4604 = default;
V DI_4605 = default;
V MB_4606 = default;
V MT_4607 = default;
o_4599 = Arr();
on_4600 = Call(glue_31, V.Undef, o_4599);
R_4601 = Call(R0_30, V.Undef, ((V)("candle25")));
fr_4602 = (PI_17 / 2D);
J_4603 = Call(cyl_12, V.Undef, ((V)(JX_4578)), ((V)(0D)), ((V)(0D)), ((V)(JR_4579)), ((V)(JH_4580)), ((V)("#b8701f")), Lit(ref _sh[264], _ln[264], ((V)(26D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.95))), Arr(((V)(0.8)), ((V)(0D)), ((V)(1D))), Arr(((V)((JH_4580 - 0.8))), ((V)(0D)), ((V)(1D))), Arr(((V)(JH_4580)), ((V)(0D)), ((V)(0.93))))));
PushC(o_4599, ref _mc4608[325], J_4603);
{
V LB_4609 = default;
V LK_4610 = default;
V LV_4611 = default;
V LG_4612 = default;
V HL_4613 = default;
V HL2_4614 = default;
V WX_4615 = default;
V WS_4616 = default;
V RM_4617 = default;
V MP_4618 = default;
LB_4609 = Call(dec_44, V.Undef, ((V)("#dcc092")));
LK_4610 = Call(dec_44, V.Undef, ((V)("#7a6248")), Lit(ref _sh[265], _ln[265], ((V)(0.55))));
LV_4611 = Call(dec_44, V.Undef, ((V)("#8a6ab8")));
LG_4612 = Call(dec_44, V.Undef, ((V)("#6a8a4a")));
HL_4613 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[266], _ln[266], ((V)(0.55))));
HL2_4614 = Call(dec_44, V.Undef, ((V)("#ffe0a8")), Lit(ref _sh[267], _ln[267], ((V)(0.35))));
WX_4615 = Call(dec_44, V.Undef, ((V)("#f3e7cf")));
WS_4616 = Call(dec_44, V.Undef, ((V)("#b89a6a")), Lit(ref _sh[268], _ln[268], ((V)(0.55))));
RM_4617 = Call(dec_44, V.Undef, ((V)("#e8b060")), Lit(ref _sh[269], _ln[269], ((V)(0.7))));
MP_4618 = Call(dec_44, V.Undef, ((V)("#e6d2aa")), Lit(ref _sh[270], _ln[270], ((V)(0.85))));
Call(band3_4126, V.Undef, LB_4609, ((V)(JX_4578)), ((V)(0D)), rJ_4583, ((V)(3D)), ((V)(8.4)), ((V)((fr_4602 - 2.1))), ((V)((fr_4602 + 2.1))), ((V)(20D)));
InvokeC(Arr(((V)(3.4)), ((V)(8D))), "forEach", ref _mc4608[326], Fn((V _arrowThis4626, int _argc4619, V y_4625, V _a4622, V _a4623, V _a4624, V[] _rest4620) => {
return Call(ringL_4124, V.Undef, LK_4610, ((V)(JX_4578)), ((V)(0D)), rJ_4583, y_4625, ((V)(0.08)), ((V)((fr_4602 - 2.05))), ((V)((fr_4602 + 2.05))), ((V)(20D)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(6.8)), ((V)(0.45)), ((V)(0.22))), Arr(((V)(5.6)), ((V)(0.3)), ((V)(0.1)))), "forEach", ref _mc4608[327], Fn((V _arrowThis4640, int _argc4627, V _a4629, V _a4630, V _a4631, V _a4632, V[] _rest4628) => {
V y_4635 = default;
V ha_4637 = default;
V w_4639 = default;
{ V _t4633 = ListOf(_a4629);
{ V _t4634 = GetIdx(_t4633, 0D);
y_4635 = _t4634; }
{ V _t4636 = GetIdx(_t4633, 1D);
ha_4637 = _t4636; }
{ V _t4638 = GetIdx(_t4633, 2D);
w_4639 = _t4638; }
}
return Call(ringL_4124, V.Undef, LK_4610, ((V)(JX_4578)), ((V)(0D)), rJ_4583, y_4635, w_4639, ((V)((fr_4602 - ToNum(ha_4637)))), Add(((V)(fr_4602)), ha_4637), ((V)(6D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis4648, int _argc4641, V i_4647, V _a4644, V _a4645, V _a4646, V[] _rest4642) => {
return Call(spotC_4127, V.Undef, LV_4611, ((V)(JX_4578)), ((V)(0D)), rJ_4583, ((V)(((fr_4602 + 0.95) + ((ToNum(i_4647) % 2D) * 0.05)))), ((V)((4.4 + (ToNum(i_4647) * 0.6)))), ((V)(0.22)), ((V)(0.3)));
}, 1, "", true));
Call(vL_4125, V.Undef, LG_4612, ((V)(JX_4578)), ((V)(0D)), rJ_4583, ((V)((fr_4602 + 0.97))), ((V)(3.8)), ((V)(7.4)), ((V)(0.12)));
Call(vL_4125, V.Undef, HL_4613, ((V)(JX_4578)), ((V)(0D)), rJ_4583, ((V)((fr_4602 + 0.75))), ((V)(1.2)), ((V)((JH_4580 - 1.2))), ((V)(0.5)));
Call(vL_4125, V.Undef, HL2_4614, ((V)(JX_4578)), ((V)(0D)), rJ_4583, ((V)((fr_4602 + 1.05))), ((V)(1.5)), ((V)((JH_4580 - 1.5))), ((V)(0.22)));
Call(vL_4125, V.Undef, HL_4613, ((V)(JX_4578)), ((V)(0D)), rJ_4583, ((V)((fr_4602 - 1.25))), ((V)(2D)), ((V)((JH_4580 - 2D))), ((V)(0.18)));
InvokeC(RM_4617, "line", ref _mc4608[328], Call(wv_43, V.Undef, ((V)(30D)), Fn((V _arrowThis4656, int _argc4649, V t_4655, V _a4652, V _a4653, V _a4654, V[] _rest4650) => {
return Call(cP_4122, V.Undef, ((V)(JX_4578)), ((V)(0D)), ((V)(((JR_4579 * 0.93) - 0.3))), ((V)(((ToNum(t_4655) * 2D) * PI_17))), ((V)(JH_4580)));
}, 1, "", true)), Y3_40, ((V)(0.5)));
InvokeC(WX_4615, "poly", ref _mc4608[329], Call(elP_45, V.Undef, Arr(((V)(JX_4578)), ((V)(JH_4580)), ((V)(0D))), X3_39, Z3_41, ((V)(((JR_4579 * 0.93) - 0.6))), ((V)(((JR_4579 * 0.93) - 0.6))), ((V)(26D))), Y3_40);
InvokeC(WS_4616, "poly", ref _mc4608[331], InvokeC(Call(wv_43, V.Undef, ((V)(14D)), Fn((V _arrowThis4673, int _argc4666, V t_4672, V _a4669, V _a4670, V _a4671, V[] _rest4667) => {
return Call(cP_4122, V.Undef, ((V)(JX_4578)), ((V)(0D)), ((V)(((JR_4579 * 0.93) - 0.6))), ((V)((PI_17 + (ToNum(t_4672) * PI_17)))), ((V)(JH_4580)));
}, 1, "", true)), "concat", ref _mc4608[330], Call(wv_43, V.Undef, ((V)(14D)), FnTup((V _arrowThis4664, int _argc4657, V t_4663, V _a4660, V _a4661, V _a4662, V[] _rest4658) => {
double a_4665 = 0;
a_4665 = ((2D * PI_17) - (ToNum(t_4663) * PI_17));
return new Tup(((V)((JX_4578 + (FdLibm.Cos(a_4665) * ((JR_4579 * 0.93) - 0.6))))), ((V)(JH_4580)), ((V)(((FdLibm.Sin(a_4665) * ((JR_4579 * 0.93) - 0.6)) * 0.55))));
return default;
}, 1, "", true))), Y3_40);
Call(spot_46, V.Undef, MP_4618, Arr(((V)(JX_4578)), ((V)(JH_4580)), ((V)(0.2))), Y3_40, ((V)(3.1)), ((V)(3.1)), ((V)(0D)), ((V)(18D)));
Call(on_4600, V.Undef, J_4603, Arr(LB_4609, LK_4610, LV_4611, LG_4612, HL_4613, HL2_4614, RM_4617, WX_4615, WS_4616, MP_4618, Call(rod_22, V.Undef, Arr(((V)(JX_4578)), ((V)(JH_4580)), ((V)(0D))), Arr(((V)((JX_4578 + 0.15))), ((V)((JH_4580 + 1.5))), ((V)(0D))), ((V)(0.18)), ((V)("#2a2020")), Lit(ref _sh[271], _ln[271], ((V)(4D)))), Call(ball_13, V.Undef, ((V)((JX_4578 + 0.25))), ((V)((JH_4580 + 1.6))), ((V)(0D)), ((V)(0.28)), ((V)("#1a1414")), Lit(ref _sh[272], _ln[272], ((V)(3D)), ((V)(6D))))));
}
LD_4604 = Call(cyl_12, V.Undef, ((V)((JX_4578 - 2D))), ((V)(0D)), ((V)(13.5)), ((V)(6.2)), ((V)(1.3)), ((V)("#c8925a")), Call(W__25, V.Undef, Lit(ref _sh[273], _ln[273], ((V)(26D)))));
PushC(o_4599, ref _mc4608[332], LD_4604);
{
V G1_4674 = default;
V G2_4675 = default;
V BN_4676 = default;
V SL_4677 = default;
G1_4674 = Call(dec_44, V.Undef, ((V)("#9a6a3a")), Lit(ref _sh[274], _ln[274], ((V)(0.5))));
G2_4675 = Call(dec_44, V.Undef, ((V)("#e0b47e")), Lit(ref _sh[275], _ln[275], ((V)(0.5))));
BN_4676 = Call(dec_44, V.Undef, ((V)("#5a3418")), Lit(ref _sh[276], _ln[276], ((V)(0.6))));
SL_4677 = Call(dec_44, V.Undef, ((V)("#e8e2d6")));
InvokeC(Arr(((V)(1.4)), ((V)(2.6)), ((V)(3.6)), ((V)(4.6)), ((V)(5.5))), "forEach", ref _mc4608[334], Fn((V _arrowThis4686, int _argc4678, V r_4684, V i_4685, V _a4682, V _a4683, V[] _rest4679) => {
MC[] _mc4696 = _mc;
return InvokeC((NumTruthy((ToNum(i_4685) % 2D)) ? G2_4675 : G1_4674), "line", ref _mc4696[333], Call(wv_43, V.Undef, ((V)(30D)), FnTup((V _arrowThis4694, int _argc4687, V t_4693, V _a4690, V _a4691, V _a4692, V[] _rest4688) => {
double a_4695 = 0;
a_4695 = ((ToNum(t_4693) * 2D) * PI_17);
return new Tup(((V)(((JX_4578 - 2D) + ((FdLibm.Cos(a_4695) * ToNum(r_4684)) * (1D + (0.06 * FdLibm.Sin(ToNum(Add(((V)((a_4695 * 3D))), i_4685))))))))), ((V)(1.3)), ((V)((13.5 + ((FdLibm.Sin(a_4695) * ToNum(r_4684)) * 0.92)))));
return default;
}, 1, "", true)), Y3_40, ((V)(0.18)));
}, 2, "", true));
Call(ringY_51, V.Undef, BN_4676, ((V)((JX_4578 - 2D))), ((V)(13.5)), ((V)(2.2)), ((V)(1.3)), ((V)(0.14)), ((V)(24D)));
Call(seg_56, V.Undef, BN_4676, Arr(((V)((JX_4578 - 3.2))), ((V)(1.3)), ((V)(13.5))), Arr(((V)((JX_4578 - 0.8))), ((V)(1.3)), ((V)(13.5))), Y3_40, ((V)(0.25)));
Call(ringC_52, V.Undef, SL_4677, ((V)((JX_4578 - 2D))), ((V)(13.5)), ((V)(6.2)), ((V)(0.25)), ((V)(0.3)), ((V)(40D)));
Call(on_4600, V.Undef, LD_4604, Arr(G1_4674, G2_4675, BN_4676, SL_4677));
}
DI_4605 = Call(cyl_12, V.Undef, ((V)(DX_4581)), ((V)(0D)), ((V)(DZ_4582)), ((V)(9D)), ((V)(2.4)), ((V)("#e4dccd")), Lit(ref _sh[277], _ln[277], ((V)(30D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(0.5)), ((V)(0D)), ((V)(0.84))), Arr(((V)(2.4)), ((V)(0D)), ((V)(1D))))));
PushC(o_4599, ref _mc4608[335], DI_4605);
{
V GZ_4697 = default;
V SPk_4698 = default;
V GD_4699 = default;
V BL_4700 = default;
V FT_4701 = default;
V rD_4702 = default;
GZ_4697 = Call(dec_44, V.Undef, ((V)("#f2ece2")));
SPk_4698 = Call(dec_44, V.Undef, ((V)("#8a6a4a")), Lit(ref _sh[278], _ln[278], ((V)(0.45))));
GD_4699 = Call(dec_44, V.Undef, GOLD_4117);
BL_4700 = Call(dec_44, V.Undef, ((V)("#6a98c0")), Lit(ref _sh[279], _ln[279], ((V)(0.6))));
FT_4701 = Call(dec_44, V.Undef, ((V)("#b8ab98")));
rD_4702 = Fn((V _arrowThis4710, int _argc4703, V y_4709, V _a4706, V _a4707, V _a4708, V[] _rest4704) => {
return ((V)((9D * (LtN(y_4709, 0.5) ? (0.72 + (0.24 * ToNum(y_4709))) : (0.84 + ((0.16 * (ToNum(y_4709) - 0.5)) / 1.9))))));
}, 1, "", true);
InvokeC(GZ_4697, "poly", ref _mc4608[336], Call(elP_45, V.Undef, Arr(((V)(DX_4581)), ((V)(2.4)), ((V)(DZ_4582))), X3_39, Z3_41, ((V)(7.8)), ((V)(7.8)), ((V)(28D))), Y3_40);
Call(speck_55, V.Undef, SPk_4698, ((V)(22D)), FnTup((V _arrowThis4719, int _argc4711, V u_4717, V v_4718, V _a4715, V _a4716, V[] _rest4712) => {
double a_4720 = 0;
double r_4721 = 0;
a_4720 = ((ToNum(u_4717) * 2D) * PI_17);
r_4721 = (System.Math.Sqrt(ToNum(v_4718)) * 8.6);
return new Tup(((V)((DX_4581 + (FdLibm.Cos(a_4720) * r_4721)))), ((V)(2.4)), ((V)((DZ_4582 + (FdLibm.Sin(a_4720) * r_4721)))));
return default;
}, 2, "", true), Y3_40, ((V)(0.06)), ((V)(0.16)), R_4601);
InvokeC(BL_4700, "line", ref _mc4608[337], Call(wv_43, V.Undef, ((V)(24D)), FnTup((V _arrowThis4729, int _argc4722, V t_4728, V _a4725, V _a4726, V _a4727, V[] _rest4723) => {
double a_4730 = 0;
a_4730 = ((ToNum(t_4728) * 2D) * PI_17);
return new Tup(((V)((DX_4581 + (FdLibm.Cos(a_4730) * (5.6 + (0.5 * FdLibm.Sin((a_4730 * 5D)))))))), ((V)(2.4)), ((V)((DZ_4582 + (FdLibm.Sin(a_4730) * (5.6 + (0.5 * FdLibm.Sin((a_4730 * 5D)))))))));
return default;
}, 1, "", true)), Y3_40, ((V)(0.3)));
Call(ringY_51, V.Undef, GD_4699, ((V)(DX_4581)), ((V)(DZ_4582)), ((V)(8.85)), ((V)(2.4)), ((V)(0.4)), ((V)(44D)));
Call(ringL_4124, V.Undef, GD_4699, ((V)(DX_4581)), ((V)(DZ_4582)), rD_4702, ((V)(2.2)), ((V)(0.2)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(44D)));
Call(ringL_4124, V.Undef, FT_4701, ((V)(DX_4581)), ((V)(DZ_4582)), rD_4702, ((V)(0.15)), ((V)(0.3)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(40D)));
Call(rep_28, V.Undef, ((V)(18D)), Fn((V _arrowThis4737, int _argc4731, V _a4733, V _a4734, V _a4735, V _a4736, V[] _rest4732) => {
return Call(spotC_4127, V.Undef, SPk_4698, ((V)(DX_4581)), ((V)(DZ_4582)), rD_4702, ((V)(((ToNum(Call(R_4601, V.Undef)) * 2D) * PI_17))), ((V)((0.6 + (ToNum(Call(R_4601, V.Undef)) * 1.4)))), ((V)(0.08)), ((V)(0.08)));
}, 0, "", true));
Call(on_4600, V.Undef, DI_4605, Arr(GZ_4697, BL_4700, SPk_4698, GD_4699, FT_4701, Call(arcW_4106, V.Undef, ((V)((DX_4581 - 2.6))), ((V)(2.4)), ((V)((DZ_4582 + 1.6))), ((V)(1.5)), ((V)(1.5)), ((V)(0.4)), ((V)(0.5)), ((V)(0D)), ((V)((2D * PI_17))), GOLD_4117, Call(M__24, V.Undef, Lit(ref _sh[280], _ln[280], ((V)(18D)), ((V)(1D))))), Call(ball_13, V.Undef, ((V)((DX_4581 - 2.6))), ((V)(3.2)), ((V)((DZ_4582 + 3.2))), ((V)(0.55)), ((V)("#7fd0ff")), Lit(ref _sh[281], _ln[281], ((V)(3D)), ((V)(8D)), ((V)(1D)))), Call(ball_13, V.Undef, ((V)((DX_4581 + 2.6))), ((V)(3.05)), ((V)((DZ_4582 - 2D))), ((V)(0.65)), ((V)("#fbf6ee")), Lit(ref _sh[282], _ln[282], ((V)(3D)), ((V)(8D)), ((V)(1D)))), Call(ball_13, V.Undef, ((V)((DX_4581 + 3.8))), ((V)(3.05)), ((V)((DZ_4582 - 0.8))), ((V)(0.65)), ((V)("#fbf6ee")), Lit(ref _sh[283], _ln[283], ((V)(3D)), ((V)(8D)), ((V)(1D)))), Call(arcW_4106, V.Undef, ((V)((DX_4581 + 1.6))), ((V)(2.4)), ((V)((DZ_4582 + 4.6))), ((V)(1.9)), ((V)(1.6)), ((V)(0.7)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_17))), ((V)("#e86f8a")), Call(F__26, V.Undef, Lit(ref _sh[284], _ln[284], ((V)(16D)))))));
}
MB_4606 = Call(box_11, V.Undef, ((V)(2D)), ((V)(0D)), ((V)(15D)), ((V)(7.4)), ((V)(2D)), ((V)(4.6)), ((V)("#f2ead8")), Lit(ref _sh[285], _ln[285], ((V)(0.2)), ((V)(0.25))));
PushC(o_4599, ref _mc4608[338], MB_4606);
{
V L_4738 = default;
V N2_4739 = default;
V RD2_4740 = default;
V YL_4741 = default;
V BK_4742 = default;
V ST_4743 = default;
L_4738 = Call(L__4119, V.Undef, ((V)(2D)), ((V)(15D)), ((V)(0.25)));
N2_4739 = Call(NL_4120, V.Undef, ((V)(0.25)));
RD2_4740 = Call(dec_44, V.Undef, ((V)("#c8303a")));
YL_4741 = Call(dec_44, V.Undef, ((V)("#f2c230")));
BK_4742 = Call(dec_44, V.Undef, ((V)("#2a2420")), Lit(ref _sh[286], _ln[286], ((V)(0.9))));
ST_4743 = Call(dec_44, V.Undef, ((V)("#6a4a3a")), Lit(ref _sh[287], _ln[287], ((V)(0.85))));
InvokeC(RD2_4740, "poly", ref _mc4608[339], Call(rq_4121, V.Undef, L_4738, ((V)((-3.2))), ((V)((-1.8))), ((V)(3.2)), ((V)(1.8)), ((V)(2D))), Y3_40);
InvokeC(YL_4741, "poly", ref _mc4608[340], Arr(Call(L_4738, V.Undef, ((V)((-1.6))), ((V)(2D)), ((V)((-0.9)))), Call(L_4738, V.Undef, ((V)((-0.6))), ((V)(2D)), ((V)(0.2))), Call(L_4738, V.Undef, ((V)((-1.2))), ((V)(2D)), ((V)(1.1))), Call(L_4738, V.Undef, ((V)((-2D))), ((V)(2D)), ((V)(0.2)))), Y3_40);
InvokeC(Arr(((V)((-0.7))), ((V)(0.4))), "forEach", ref _mc4608[341], Fn((V _arrowThis4752, int _argc4744, V v_4750, V k_4751, V _a4748, V _a4749, V[] _rest4745) => {
return Call(seg_56, V.Undef, BK_4742, Call(L_4738, V.Undef, ((V)(0.2)), ((V)(2D)), v_4750), Call(L_4738, V.Undef, ((V)((2.6 - ToNum(k_4751)))), ((V)(2D)), v_4750), Y3_40, ((V)(0.3)));
}, 2, "", true));
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _mc4608[343], Fn((V _arrowThis4760, int _argc4753, V sg_4759, V _a4756, V _a4757, V _a4758, V[] _rest4754) => {
MC[] _mc4761 = _mc;
return InvokeC(ST_4743, "poly", ref _mc4761[342], Arr(Call(L_4738, V.Undef, ((V)((-3.4))), ((V)(0.35)), ((V)((ToNum(sg_4759) * 2.3)))), Call(L_4738, V.Undef, ((V)(3.4)), ((V)(0.35)), ((V)((ToNum(sg_4759) * 2.3)))), Call(L_4738, V.Undef, ((V)(3.4)), ((V)(1.65)), ((V)((ToNum(sg_4759) * 2.3)))), Call(L_4738, V.Undef, ((V)((-3.4))), ((V)(1.65)), ((V)((ToNum(sg_4759) * 2.3))))), Call(N2_4739, V.Undef, ((V)(0D)), sg_4759));
}, 1, "", true));
Call(on_4600, V.Undef, MB_4606, Arr(RD2_4740, YL_4741, BK_4742, ST_4743));
}
MT_4607 = Call(rod_22, V.Undef, Arr(((V)(7D)), ((V)(0.24)), ((V)(17.8))), Arr(((V)(11.6)), ((V)(0.24)), ((V)(18.6))), ((V)(0.22)), ((V)("#e8d2a0")), Call(W__25, V.Undef, Lit(ref _sh[288], _ln[288], ((V)(5D)))));
PushC(o_4599, ref _mc4608[344], MT_4607);
Call(on_4600, V.Undef, MT_4607, Arr(Call(rod_22, V.Undef, Arr(((V)(7D)), ((V)(0.24)), ((V)(17.8))), Arr(((V)(8.2)), ((V)(0.24)), ((V)(18D))), ((V)(0.24)), ((V)("#2a1c14")), Lit(ref _sh[289], _ln[289], ((V)(5D)))), Call(ball_13, V.Undef, ((V)(6.8)), ((V)(0.3)), ((V)(17.76)), ((V)(0.42)), ((V)("#1a1412")), Lit(ref _sh[290], _ln[290], ((V)(3D)), ((V)(6D))))));
return o_4599;
return default;
}, 0, "build", true), Fn((V _arrowThis4769, int _argc4762, V c_4768, V _a4765, V _a4766, V _a4767, V[] _rest4763) => {
return Lit(ref _sh[291], _ln[291], Add(Call(RG_4114, V.Undef, ((V)("q25cf")), ((V)("#fff3b0")), ((V)("#ffb347")), ((V)(0.8))), Call(RG_4114, V.Undef, ((V)("q25cg")), ((V)("#ffd9a0")), ((V)("#ffb347")), ((V)(0.35)))), Call(fxEll_4112, V.Undef, c_4768, ((V)(JX_4578)), ((V)(0.1)), ((V)(0D)), ((V)(13D)), ((V)("url(#q25cg)")), Call(an_4110, V.Undef, ((V)("opacity")), ((V)("0.5;0.8;0.55;0.8;0.5")), ((V)(1.6)))), Call(flameG_4130, V.Undef, c_4768, Arr(((V)((JX_4578 + 0.25))), ((V)((JH_4580 + 1.85))), ((V)(0D))), ((V)("q25cf"))));
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic58[116]);
SetC(N_16, "books25", Fn((V _arrowThis4777, int _argc4770, V S_4776, V _a4773, V _a4774, V _a4775, V[] _rest4771) => {
V BK_4778 = default;
double TY_4779 = 0;
double mx_4780 = 0;
double mz_4781 = 0;
BK_4778 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(5.2)), ((V)(30D)), ((V)("#2f4870")), ((V)(0D)), ((V)("MODERN ART"))), Arr(((V)((-1.6))), ((V)(5.2)), ((V)(0.5)), ((V)(31D)), ((V)(4.6)), ((V)(26D)), ((V)("#7f2030")), ((V)(0.09)), ((V)("BAUHAUS"))), Arr(((V)(1.2)), ((V)(9.8)), ((V)((-0.6))), ((V)(27D)), ((V)(4D)), ((V)(22D)), ((V)("#1f4f3e")), ((V)((-0.11))), ((V)("MATISSE"))));
TY_4779 = 13.8;
mx_4780 = (-2.5);
mz_4781 = (-3.2);
return Lit(ref _sh[309], _ln[309], ((V)(52D)), ((V)(40D)), ((V)(1D)), ((V)(15D)), Fn((V _arrowThis4788, int _argc4782, V _a4784, V _a4785, V _a4786, V _a4787, V[] _rest4783) => {
MC[] _mc4921 = _mc;
V o_4789 = default;
V on_4790 = default;
V B_4791 = default;
V RNG_4792 = default;
V hd0_4793 = default;
V hd1_4794 = default;
V hd2_4795 = default;
V HW_4796 = default;
o_4789 = Arr();
on_4790 = Call(glue_31, V.Undef, o_4789);
B_4791 = Arr();
InvokeC(BK_4778, "forEach", ref _mc4921[357], Fn((V _arrowThis4820, int _argc4797, V _a4799, V _a4800, V _a4801, V _a4802, V[] _rest4798) => {
MC[] _mc4837 = _mc;
V S1_4821 = default;
V L_4822 = default;
V Nn_4823 = default;
double hw_4824 = 0;
double hd_4825 = 0;
V yb_4826 = default;
double yt_4827 = 0;
V PG_4828 = default;
V PLn_4829 = default;
V GB_4830 = default;
V CW_4831 = default;
V DB_4832 = default;
V WR_4833 = default;
double fu_4834 = 0;
double fv0_4835 = 0;
double fv1_4836 = 0;
V x_4805 = default;
V y_4807 = default;
V z_4809 = default;
V w_4811 = default;
V t_4813 = default;
V d_4815 = default;
V col_4817 = default;
V yaw_4819 = default;
{ V _t4803 = ListOf(_a4799);
{ V _t4804 = GetIdx(_t4803, 0D);
x_4805 = _t4804; }
{ V _t4806 = GetIdx(_t4803, 1D);
y_4807 = _t4806; }
{ V _t4808 = GetIdx(_t4803, 2D);
z_4809 = _t4808; }
{ V _t4810 = GetIdx(_t4803, 3D);
w_4811 = _t4810; }
{ V _t4812 = GetIdx(_t4803, 4D);
t_4813 = _t4812; }
{ V _t4814 = GetIdx(_t4803, 5D);
d_4815 = _t4814; }
{ V _t4816 = GetIdx(_t4803, 6D);
col_4817 = _t4816; }
{ V _t4818 = GetIdx(_t4803, 7D);
yaw_4819 = _t4818; }
}
S1_4821 = Call(box_11, V.Undef, x_4805, y_4807, z_4809, w_4811, t_4813, d_4815, col_4817, Lit(ref _sh[293], _ln[293], ((V)(0.5)), yaw_4819, ((V)("fab"))));
PushC(o_4789, ref _mc4837[345], S1_4821);
PushC(B_4791, ref _mc4837[346], S1_4821);
L_4822 = Call(L__4119, V.Undef, x_4805, z_4809, yaw_4819);
Nn_4823 = Call(NL_4120, V.Undef, yaw_4819);
hw_4824 = (ToNum(w_4811) / 2D);
hd_4825 = (ToNum(d_4815) / 2D);
yb_4826 = Add(y_4807, ((V)(0.75)));
yt_4827 = (ToNum(Add(y_4807, t_4813)) - 0.75);
PG_4828 = Call(dec_44, V.Undef, ((V)("#f4ecd8")));
PLn_4829 = Call(dec_44, V.Undef, ((V)("#cfc2a4")), Lit(ref _sh[294], _ln[294], ((V)(0.85))));
GB_4830 = Call(dec_44, V.Undef, GOLD_4117);
CW_4831 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_4817, ((V)(1.18))), Lit(ref _sh[295], _ln[295], ((V)(0.35))));
DB_4832 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_4817, ((V)(0.72))), Lit(ref _sh[296], _ln[296], ((V)(0.8))));
WR_4833 = Call(dec_44, V.Undef, Call(mix_15, V.Undef, col_4817, ((V)("#ffffff")), ((V)(0.45))), Lit(ref _sh[297], _ln[297], ((V)(0.5))));
InvokeC(Arr(Arr(((V)(hw_4824)), ((V)(((-hd_4825) + 0.6))), ((V)(hw_4824)), ((V)((hd_4825 - 1.4))), ((V)(1D)), ((V)(0D))), Arr(((V)((-hw_4824))), ((V)(((-hd_4825) + 0.6))), ((V)((-hw_4824))), ((V)((hd_4825 - 1.4))), ((V)((-1D))), ((V)(0D))), Arr(((V)(((-hw_4824) + 0.6))), ((V)((-hd_4825))), ((V)((hw_4824 - 0.6))), ((V)((-hd_4825))), ((V)(0D)), ((V)((-1D))))), "forEach", ref _mc4837[349], Fn((V _arrowThis4857, int _argc4838, V _a4840, V _a4841, V _a4842, V _a4843, V[] _rest4839) => {
MC[] _mc4859 = _mc;
V n_4858 = default;
V u0_4846 = default;
V v0_4848 = default;
V u1_4850 = default;
V v1_4852 = default;
V nu_4854 = default;
V nv_4856 = default;
{ V _t4844 = ListOf(_a4840);
{ V _t4845 = GetIdx(_t4844, 0D);
u0_4846 = _t4845; }
{ V _t4847 = GetIdx(_t4844, 1D);
v0_4848 = _t4847; }
{ V _t4849 = GetIdx(_t4844, 2D);
u1_4850 = _t4849; }
{ V _t4851 = GetIdx(_t4844, 3D);
v1_4852 = _t4851; }
{ V _t4853 = GetIdx(_t4844, 4D);
nu_4854 = _t4853; }
{ V _t4855 = GetIdx(_t4844, 5D);
nv_4856 = _t4855; }
}
n_4858 = Call(Nn_4823, V.Undef, nu_4854, nv_4856);
InvokeC(PG_4828, "poly", ref _mc4859[347], Arr(Call(L_4822, V.Undef, u0_4846, yb_4826, v0_4848), Call(L_4822, V.Undef, u1_4850, yb_4826, v1_4852), Call(L_4822, V.Undef, u1_4850, ((V)(yt_4827)), v1_4852), Call(L_4822, V.Undef, u0_4846, ((V)(yt_4827)), v0_4848)), n_4858);
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis4867, int _argc4860, V k_4866, V _a4863, V _a4864, V _a4865, V[] _rest4861) => {
MC[] _mc4869 = _mc;
V yy_4868 = default;
yy_4868 = Add(yb_4826, ((V)((((yt_4827 - ToNum(yb_4826)) * ToNum(Add(k_4866, ((V)(0.5))))) / 4D))));
InvokeC(PLn_4829, "line", ref _mc4869[348], Arr(Call(L_4822, V.Undef, u0_4846, yy_4868, v0_4848), Call(L_4822, V.Undef, u1_4850, yy_4868, v1_4852)), n_4858, ((V)(0.09)));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(Add(y_4807, ((V)(0.55))), ((V)(0.22))), Arr(Add(y_4807, ((V)(0.85))), ((V)(0.1))), Arr(((V)((ToNum(Add(y_4807, t_4813)) - 0.55))), ((V)(0.22))), Arr(((V)((ToNum(Add(y_4807, t_4813)) - 0.85))), ((V)(0.1)))), "forEach", ref _mc4837[351], Fn((V _arrowThis4881, int _argc4870, V _a4872, V _a4873, V _a4874, V _a4875, V[] _rest4871) => {
MC[] _mc4882 = _mc;
V yy_4878 = default;
V ww_4880 = default;
{ V _t4876 = ListOf(_a4872);
{ V _t4877 = GetIdx(_t4876, 0D);
yy_4878 = _t4877; }
{ V _t4879 = GetIdx(_t4876, 1D);
ww_4880 = _t4879; }
}
return InvokeC(GB_4830, "line", ref _mc4882[350], Arr(Call(L_4822, V.Undef, ((V)(((-hw_4824) + 0.8))), yy_4878, ((V)(hd_4825))), Call(L_4822, V.Undef, ((V)((hw_4824 - 0.8))), yy_4878, ((V)(hd_4825)))), Call(Nn_4823, V.Undef, ((V)(0D)), ((V)(1D))), ww_4880);
}, 1, "", true));
InvokeC(DB_4832, "line", ref _mc4837[352], Arr(Call(L_4822, V.Undef, ((V)(((-hw_4824) + 0.5))), Add(y_4807, t_4813), ((V)((hd_4825 - 1.6)))), Call(L_4822, V.Undef, ((V)((hw_4824 - 0.5))), Add(y_4807, t_4813), ((V)((hd_4825 - 1.6))))), Y3_40, ((V)(0.18)));
Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis4890, int _argc4883, V k_4889, V _a4886, V _a4887, V _a4888, V[] _rest4884) => {
MC[] _mc4891 = _mc;
return InvokeC(CW_4831, "line", ref _mc4891[353], Arr(Call(L_4822, V.Undef, ((V)(((-hw_4824) + 0.6))), Add(y_4807, t_4813), ((V)((((-hd_4825) + 2D) + ((ToNum(k_4889) * (ToNum(d_4815) - 4D)) / 6D))))), Call(L_4822, V.Undef, ((V)((hw_4824 - 0.6))), Add(y_4807, t_4813), ((V)((((-hd_4825) + 2D) + ((ToNum(k_4889) * (ToNum(d_4815) - 4D)) / 6D)))))), Y3_40, ((V)(0.08)));
}, 1, "", true));
fu_4834 = (hw_4824 - 2.2);
fv0_4835 = ((-hd_4825) + 2.2);
fv1_4836 = (hd_4825 - 3.2);
InvokeC(Arr(Arr(((V)((-fu_4834))), ((V)(fv0_4835)), ((V)(fu_4834)), ((V)(fv0_4835))), Arr(((V)(fu_4834)), ((V)(fv0_4835)), ((V)(fu_4834)), ((V)(fv1_4836))), Arr(((V)(fu_4834)), ((V)(fv1_4836)), ((V)((-fu_4834))), ((V)(fv1_4836))), Arr(((V)((-fu_4834))), ((V)(fv1_4836)), ((V)((-fu_4834))), ((V)(fv0_4835)))), "forEach", ref _mc4837[355], Fn((V _arrowThis4907, int _argc4892, V _a4894, V _a4895, V _a4896, V _a4897, V[] _rest4893) => {
MC[] _mc4908 = _mc;
V a_4900 = default;
V b_4902 = default;
V c2_4904 = default;
V e_4906 = default;
{ V _t4898 = ListOf(_a4894);
{ V _t4899 = GetIdx(_t4898, 0D);
a_4900 = _t4899; }
{ V _t4901 = GetIdx(_t4898, 1D);
b_4902 = _t4901; }
{ V _t4903 = GetIdx(_t4898, 2D);
c2_4904 = _t4903; }
{ V _t4905 = GetIdx(_t4898, 3D);
e_4906 = _t4905; }
}
return InvokeC(DB_4832, "line", ref _mc4908[354], Arr(Call(L_4822, V.Undef, a_4900, Add(y_4807, t_4813), b_4902), Call(L_4822, V.Undef, c2_4904, Add(y_4807, t_4813), e_4906)), Y3_40, ((V)(0.16)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc4837[356], Fn((V _arrowThis4920, int _argc4909, V _a4911, V _a4912, V _a4913, V _a4914, V[] _rest4910) => {
V a_4917 = default;
V b_4919 = default;
{ V _t4915 = ListOf(_a4911);
{ V _t4916 = GetIdx(_t4915, 0D);
a_4917 = _t4916; }
{ V _t4918 = GetIdx(_t4915, 1D);
b_4919 = _t4918; }
}
return Call(spot_46, V.Undef, WR_4833, Call(L_4822, V.Undef, ((V)((ToNum(a_4917) * (hw_4824 - 0.7)))), Add(y_4807, t_4813), ((V)((ToNum(b_4919) * (hd_4825 - 0.7))))), Y3_40, ((V)(0.9)), ((V)(0.6)), Add(yaw_4819, ((V)(((ToNum(a_4917) * ToNum(b_4919)) * 0.8)))), ((V)(8D)));
}, 1, "", true));
Call(on_4790, V.Undef, S1_4821, Arr(PG_4828, PLn_4829, CW_4831, DB_4832, WR_4833, GB_4830));
return default;
}, 1, "", true));
{
V x_4922 = default;
V y_4923 = default;
V z_4924 = default;
V w_4925 = default;
V t_4926 = default;
V d_4927 = default;
V yaw_4928 = default;
V L_4929 = default;
V RB_4930 = default;
V RB2_4931 = default;
double u_4932 = 0;
double hd_4933 = 0;
{ V _t4934 = GetI(BK_4778, 1);
{ V _t4935 = ListOf(_t4934);
{ V _t4936 = GetIdx(_t4935, 0D);
x_4922 = _t4936; }
{ V _t4937 = GetIdx(_t4935, 1D);
y_4923 = _t4937; }
{ V _t4938 = GetIdx(_t4935, 2D);
z_4924 = _t4938; }
{ V _t4939 = GetIdx(_t4935, 3D);
w_4925 = _t4939; }
{ V _t4940 = GetIdx(_t4935, 4D);
t_4926 = _t4940; }
{ V _t4941 = GetIdx(_t4935, 5D);
d_4927 = _t4941; }
{ V _t4942 = GetIdx(_t4935, 7D);
yaw_4928 = _t4942; }
} }
L_4929 = Call(L__4119, V.Undef, x_4922, z_4924, yaw_4928);
RB_4930 = Call(dec_44, V.Undef, ((V)("#c8303a")));
RB2_4931 = Call(dec_44, V.Undef, ((V)("#c8303a")));
u_4932 = (-6D);
hd_4933 = (ToNum(d_4927) / 2D);
InvokeC(RB_4930, "line", ref _mc4921[358], Arr(Call(L_4929, V.Undef, ((V)(u_4932)), ((V)((ToNum(Add(y_4923, t_4926)) - 0.4))), ((V)((-hd_4933)))), Call(L_4929, V.Undef, ((V)(u_4932)), Add(y_4923, ((V)(0.2))), ((V)((-hd_4933))))), Call(Call(NL_4120, V.Undef, yaw_4928), V.Undef, ((V)(0D)), ((V)((-1D)))), ((V)(0.9)));
InvokeC(RB2_4931, "line", ref _mc4921[359], Arr(Call(L_4929, V.Undef, ((V)(u_4932)), ((V)(5.2)), ((V)((-hd_4933)))), Call(L_4929, V.Undef, ((V)((u_4932 - 0.4))), ((V)(5.2)), ((V)(((-hd_4933) - 1.4)))), Call(L_4929, V.Undef, ((V)((u_4932 - 0.2))), ((V)(5.2)), ((V)(((-hd_4933) - 2.2))))), Y3_40, ((V)(0.9)));
Call(on_4790, V.Undef, GetI(B_4791, 1), Arr(RB_4930));
Call(on_4790, V.Undef, GetI(B_4791, 0), Arr(RB2_4931));
}
{
V PC_4943 = default;
V SP_4944 = default;
V LN_4945 = default;
PC_4943 = CallT(on_4790, V.Undef, GetI(B_4791, 0), Arr(Call(box_11, V.Undef, ((V)(19.2)), ((V)(2D)), ((V)(4D)), ((V)(3.4)), ((V)(0.16)), ((V)(8.6)), ((V)("#f6efe0")), Lit(ref _sh[298], _ln[298], ((V)(0.1)))))).Get(0);
SP_4944 = Call(dec_44, V.Undef, ((V)("#c8303a")));
LN_4945 = Call(dec_44, V.Undef, ((V)("#3a5a9a")), Lit(ref _sh[299], _ln[299], ((V)(0.7))));
InvokeC(SP_4944, "poly", ref _mc4921[360], Arr(Arr(((V)(19.6)), ((V)(2.16)), ((V)(0.4))), Arr(((V)(20.6)), ((V)(2.16)), ((V)(0.4))), Arr(((V)(20.6)), ((V)(2.16)), ((V)(1.6))), Arr(((V)(19.6)), ((V)(2.16)), ((V)(1.6)))), Y3_40);
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis4953, int _argc4946, V k_4952, V _a4949, V _a4950, V _a4951, V[] _rest4947) => {
return Call(seg_56, V.Undef, LN_4945, Arr(((V)(18.2)), ((V)(2.16)), ((V)((3D + (ToNum(k_4952) * 1.4))))), Arr(((V)(20.6)), ((V)(2.16)), ((V)((3D + (ToNum(k_4952) * 1.4))))), Y3_40, ((V)(0.1)));
}, 1, "", true));
Call(on_4790, V.Undef, PC_4943, Arr(SP_4944, LN_4945));
}
RNG_4792 = Call(arcW_4106, V.Undef, ((V)(mx_4780)), ((V)(TY_4779)), ((V)(mz_4781)), ((V)(6.4)), ((V)(6.4)), ((V)(1.2)), ((V)(1.3)), ((V)(0D)), ((V)((2D * PI_17))), BR_18, Call(M__24, V.Undef, Lit(ref _sh[300], _ln[300], ((V)(30D)), ((V)(1D)))));
PushC(o_4789, ref _mc4921[361], RNG_4792);
{
V HL_4954 = default;
V ED_4955 = default;
HL_4954 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[301], _ln[301], ((V)(0.7))));
ED_4955 = Call(dec_44, V.Undef, ((V)("#8a6a22")), Lit(ref _sh[302], _ln[302], ((V)(0.6))));
Call(ringY_51, V.Undef, HL_4954, ((V)(mx_4780)), ((V)(mz_4781)), ((V)(5.95)), ((V)((TY_4779 + 1.3))), ((V)(0.16)), ((V)(30D)));
Call(ringY_51, V.Undef, ED_4955, ((V)(mx_4780)), ((V)(mz_4781)), ((V)(5.5)), ((V)((TY_4779 + 1.3))), ((V)(0.12)), ((V)(30D)));
Call(on_4790, V.Undef, RNG_4792, Arr(HL_4954, ED_4955, Call(cyl_12, V.Undef, ((V)(mx_4780)), ((V)((TY_4779 + 0.1))), ((V)(mz_4781)), ((V)(5.2)), ((V)(0.6)), ((V)("#e6f6fd")), Lit(ref _sh[303], _ln[303], ((V)(26D)), ((V)(0.35)), ((V)(1D))))));
}
hd0_4793 = Arr(((V)((mx_4780 + 6.6))), ((V)((TY_4779 + 1.2))), ((V)((mz_4781 + 1.5))));
hd1_4794 = Arr(((V)((mx_4780 + 8.8))), ((V)((TY_4779 + 1.2))), ((V)((mz_4781 + 2D))));
hd2_4795 = Arr(((V)((mx_4780 + 16D))), ((V)((TY_4779 + 1.2))), ((V)((mz_4781 + 3.8))));
HW_4796 = Call(rod_22, V.Undef, hd1_4794, hd2_4795, ((V)(1.15)), ((V)("#3a2416")), Call(W__25, V.Undef, Lit(ref _sh[304], _ln[304], ((V)(12D)), ((V)(1D)))));
InvokeC(o_4789, "push", ref _mc4921[362], Call(rod_22, V.Undef, hd0_4793, hd1_4794, ((V)(0.85)), BR_18, Call(M__24, V.Undef, Lit(ref _sh[305], _ln[305], ((V)(10D)), ((V)(1D))))), HW_4796);
{
V G_4956 = default;
V d_4957 = default;
G_4956 = Call(dec_44, V.Undef, ((V)("#6a4428")), Lit(ref _sh[306], _ln[306], ((V)(0.6))));
d_4957 = Call(nz_38, V.Undef, Call(sub_35, V.Undef, hd2_4795, hd1_4794));
InvokeC(Arr(((V)((-0.5))), ((V)(0.5))), "forEach", ref _mc4921[364], Fn((V _arrowThis4965, int _argc4958, V s2_4964, V _a4961, V _a4962, V _a4963, V[] _rest4959) => {
MC[] _mc4974 = _mc;
return InvokeC(G_4956, "line", ref _mc4974[363], Call(wv_43, V.Undef, ((V)(6D)), FnTup((V _arrowThis4973, int _argc4966, V t_4972, V _a4969, V _a4970, V _a4971, V[] _rest4967) => {
return CallT(add_34, V.Undef, Call(add_34, V.Undef, hd1_4794, Call(mul_36, V.Undef, d_4957, ((V)((0.4 + (ToNum(t_4972) * 6.6)))))), Arr(((V)(0D)), ((V)(1.16)), ((V)((ToNum(s2_4964) * 0.3)))));
}, 1, "", true)), Y3_40, ((V)(0.1)));
}, 1, "", true));
Call(on_4790, V.Undef, HW_4796, Arr(G_4956, Call(ball_13, V.Undef, Add(GetI(hd2_4795, 0), ((V)(0.2))), GetI(hd2_4795, 1), Add(GetI(hd2_4795, 2), ((V)(0.05))), ((V)(1.15)), BR_18, Call(M__24, V.Undef, Lit(ref _sh[307], _ln[307], ((V)(3D)), ((V)(10D)))))));
}
return o_4789;
return default;
}, 0, "build", true), Fn((V _arrowThis4982, int _argc4975, V c_4981, V _a4978, V _a4979, V _a4980, V[] _rest4976) => {
MC[] _mc5018 = _mc;
IC[] _ic5031 = _ic;
JsStrBuf f_4983 = null;
V q_4984 = default;
V k_4985 = default;
f_4983 = new JsStrBuf("");
InvokeC(BK_4778, "forEach", ref _mc5018[365], Fn((V _arrowThis5012, int _argc4986, V _a4988, V bi_4992, V _a4990, V _a4991, V[] _rest4987) => {
IC[] _ic5017 = _ic;
double cs_5013 = 0;
double sn_5014 = 0;
V L_5015 = default;
V M_5016 = default;
V x_4995 = default;
V y_4997 = default;
V z_4999 = default;
V w_5001 = default;
V t_5003 = default;
V d_5005 = default;
V col_5007 = default;
V yaw_5009 = default;
V title_5011 = default;
{ V _t4993 = ListOf(_a4988);
{ V _t4994 = GetIdx(_t4993, 0D);
x_4995 = _t4994; }
{ V _t4996 = GetIdx(_t4993, 1D);
y_4997 = _t4996; }
{ V _t4998 = GetIdx(_t4993, 2D);
z_4999 = _t4998; }
{ V _t5000 = GetIdx(_t4993, 3D);
w_5001 = _t5000; }
{ V _t5002 = GetIdx(_t4993, 4D);
t_5003 = _t5002; }
{ V _t5004 = GetIdx(_t4993, 5D);
d_5005 = _t5004; }
{ V _t5006 = GetIdx(_t4993, 6D);
col_5007 = _t5006; }
{ V _t5008 = GetIdx(_t4993, 7D);
yaw_5009 = _t5008; }
{ V _t5010 = GetIdx(_t4993, 8D);
title_5011 = _t5010; }
}
cs_5013 = FdLibm.Cos(ToNum(yaw_5009));
sn_5014 = FdLibm.Sin(ToNum(yaw_5009));
if (LtN(Call(face_4108, V.Undef, c_4981, ((V)((-sn_5014))), ((V)(cs_5013))), 0.08)) {
return default;
}
L_5015 = Call(L__4119, V.Undef, x_4995, z_4999, yaw_5009);
M_5016 = Call(frame_4109, V.Undef, GetC(c_4981, "p", ref _ic5017[117]), Call(L_5015, V.Undef, ((V)(((-ToNum(w_5001)) / 2D))), Add(y_4997, t_5003), ((V)(((ToNum(d_5005) / 2D) + 0.06)))), Arr(((V)(cs_5013)), ((V)(0D)), ((V)(sn_5014))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_4983.S("<g transform=\"").V(M_5016).S("\"><text x=\"").V(Call(f1_4107, V.Undef, ((V)((ToNum(w_5001) / 2D))))).S("\" y=\"").V(Call(f1_4107, V.Undef, ((V)(((ToNum(t_5003) / 2D) + 0.95))))).S("\" text-anchor=\"middle\" font-family=\"Georgia, 'Times New Roman', serif\" font-weight=\"700\" font-size=\"").V(Call(f1_4107, V.Undef, ((V)(Min(2.7, (ToNum(t_5003) * 0.58)))))).S("\" letter-spacing=\"0.4\" fill=\"#f2d27a\">").V(title_5011).S("</text><text x=\"").V(Call(f1_4107, V.Undef, ((V)((ToNum(w_5001) - 2.4))))).S("\" y=\"").V(Call(f1_4107, V.Undef, ((V)(((ToNum(t_5003) / 2D) + 0.5))))).S("\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-size=\"1.1\" fill=\"#f2d27a\">").V(GetK(Arr(((V)("I")), ((V)("II")), ((V)("III"))), bi_4992)).S("</text></g>");
return default;
}, 2, "", true));
{
V x_5019 = default;
V z_5020 = default;
V yaw_5021 = default;
V L_5022 = default;
double cs_5023 = 0;
double sn_5024 = 0;
V M_5025 = default;
{ V _t5026 = GetI(BK_4778, 2);
{ V _t5027 = ListOf(_t5026);
{ V _t5028 = GetIdx(_t5027, 0D);
x_5019 = _t5028; }
{ V _t5029 = GetIdx(_t5027, 2D);
z_5020 = _t5029; }
{ V _t5030 = GetIdx(_t5027, 7D);
yaw_5021 = _t5030; }
} }
L_5022 = Call(L__4119, V.Undef, x_5019, z_5020, yaw_5021);
cs_5023 = FdLibm.Cos(ToNum(yaw_5021));
sn_5024 = FdLibm.Sin(ToNum(yaw_5021));
M_5025 = Call(frame_4109, V.Undef, GetC(c_4981, "p", ref _ic5031[118]), Call(L_5022, V.Undef, ((V)(2D)), ((V)((TY_4779 + 0.06))), ((V)(5.6))), Arr(((V)(cs_5023)), ((V)(0D)), ((V)(sn_5024))), Arr(((V)((-sn_5024))), ((V)(0D)), ((V)(cs_5023))));
f_4983.S("<g transform=\"").V(M_5025).S("\"><text text-anchor=\"middle\" font-family=\"Georgia, serif\" font-weight=\"700\" font-size=\"2.2\" letter-spacing=\"0.6\" fill=\"#e2c26a\">MATISSE</text><text y=\"2.1\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-style=\"italic\" font-size=\"1.2\" fill=\"#d8b85a\">the cut-outs</text></g>");
}
q_4984 = InvokeC(c_4981, "p", ref _mc5018[366], ((V)((mx_4780 - 1.5))), ((V)((TY_4779 + 0.8))), ((V)((mz_4781 - 1.5))));
k_4985 = GetC(c_4981, "k", ref _ic5031[119]);
f_4983.S("<path d=\"M").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_4984, 0)) - (2.6 * ToNum(k_4985))))))).S(" ").V(Call(f1_4107, V.Undef, GetI(q_4984, 1))).S("Q").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_4984, 0)) - (0.6 * ToNum(k_4985))))))).S(" ").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_4984, 1)) - (1.8 * ToNum(k_4985))))))).S(" ").V(Call(f1_4107, V.Undef, Add(GetI(q_4984, 0), ((V)((2.6 * ToNum(k_4985))))))).S(" ").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_4984, 1)) - (1.2 * ToNum(k_4985))))))).S("\" fill=\"none\" stroke=\"#fff\" stroke-width=\"").V(Call(f1_4107, V.Undef, ((V)((0.5 * ToNum(k_4985)))))).S("\" opacity=\"0.75\">").V(Call(an_4110, V.Undef, ((V)("opacity")), ((V)("0.35;0.85;0.35")), ((V)(4.5)))).S("</path>");
return Lit(ref _sh[308], _ln[308], ((V)(f_4983.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic58[120]);
SetC(N_16, "ikebana25", Fn((V _arrowThis5039, int _argc5032, V S_5038, V _a5035, V _a5036, V _a5037, V[] _rest5033) => {
double TY_5040 = 0;
double VX_5041 = 0;
double VZ_5042 = 0;
double VH_5043 = 0;
double IX_5044 = 0;
double IZ_5045 = 0;
V rV_5046 = default;
V sb_5047 = default;
V sd_5048 = default;
V sp_5049 = default;
Tup TIP_5050 = default;
TY_5040 = 1.4;
VX_5041 = (-11D);
VZ_5042 = (-3D);
VH_5043 = 20D;
IX_5044 = 11D;
IZ_5045 = 3D;
rV_5046 = Fn((V _arrowThis5058, int _argc5051, V y_5057, V _a5054, V _a5055, V _a5056, V[] _rest5052) => {
return ((V)((6D * (LtN(y_5057, 7D) ? (0.86 + ((0.14 * ToNum(y_5057)) / 7D)) : (1D - ((0.34 * (ToNum(y_5057) - 7D)) / 13D))))));
}, 1, "", true);
sb_5047 = Arr(((V)((IX_5044 + 1D))), ((V)((TY_5040 + 2.6))), ((V)((IZ_5045 - 0.5))));
sd_5048 = Arr(((V)(3.8)), ((V)(11.4)), ((V)((-1.2))));
sp_5049 = FnTup((V _arrowThis5066, int _argc5059, V t_5065, V _a5062, V _a5063, V _a5064, V[] _rest5060) => {
return CallT(add_34, V.Undef, sb_5047, Call(mul_36, V.Undef, sd_5048, t_5065));
}, 1, "", true);
TIP_5050 = CallT(add_34, V.Undef, Call(sp_5049, V.Undef, ((V)(1D))), Arr(((V)(0.9)), ((V)(0.7)), ((V)(0D))));
return Lit(ref _sh[356], _ln[356], ((V)(56D)), ((V)(36D)), ((V)(1D)), ((V)(22D)), Fn((V _arrowThis5073, int _argc5067, V _a5069, V _a5070, V _a5071, V _a5072, V[] _rest5068) => {
MC[] _mc5090 = _mc;
V o_5074 = default;
V on_5075 = default;
V R_5076 = default;
V TR_5077 = default;
V V_5078 = default;
double y0_5079 = 0;
V lerp_5080 = default;
V P1_5081 = default;
V b1_5082 = default;
V P2b_5083 = default;
V b2_5084 = default;
V P3_5085 = default;
V b3_5086 = default;
V ID_5087 = default;
V IB_5088 = default;
V KB_5089 = default;
o_5074 = Arr();
on_5075 = Call(glue_31, V.Undef, o_5074);
R_5076 = Call(R0_30, V.Undef, ((V)("ikebana25")));
TR_5077 = Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(TY_5040)), ((V)(28D)), ((V)("#2c2f35")), Lit(ref _sh[310], _ln[310], ((V)(0.8)), ((V)("cer"))));
PushC(o_5074, ref _mc5090[367], TR_5077);
{
V C1_5091 = default;
V C2_5092 = default;
V EH_5093 = default;
V CA2_5094 = default;
C1_5091 = Call(dec_44, V.Undef, ((V)("#1c1e22")), Lit(ref _sh[311], _ln[311], ((V)(0.7))));
C2_5092 = Call(dec_44, V.Undef, ((V)("#4a4e56")), Lit(ref _sh[312], _ln[312], ((V)(0.6))));
EH_5093 = Call(dec_44, V.Undef, ((V)("#5a5f68")), Lit(ref _sh[313], _ln[313], ((V)(0.9))));
CA2_5094 = Call(dec_44, V.Undef, ((V)("#bfefff")), Lit(ref _sh[314], _ln[314], ((V)(0.22))));
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis5102, int _argc5095, V k_5101, V _a5098, V _a5099, V _a5100, V[] _rest5096) => {
MC[] _mc5116 = _mc;
double z_5103 = 0;
double ph_5104 = 0;
double x_5105 = 0;
z_5103 = (((-12.5) + (ToNum(k_5101) * 3.1)) + (ToNum(Call(R_5076, V.Undef)) - 0.5));
ph_5104 = (ToNum(Call(R_5076, V.Undef)) * 6D);
x_5105 = ((-25D) + (ToNum(Call(R_5076, V.Undef)) * 3D));
while ((x_5105 < 24D)) {
double Lg_5106 = 0;
double xa_5107 = 0;
Lg_5106 = Min((24D - x_5105), (3D + (ToNum(Call(R_5076, V.Undef)) * 9D)));
xa_5107 = x_5105;
InvokeC((LtN(Call(R_5076, V.Undef), 0.6) ? C1_5091 : C2_5092), "line", ref _mc5116[368], Call(wv_43, V.Undef, ((V)(6D)), FnTup((V _arrowThis5115, int _argc5108, V t_5114, V _a5111, V _a5112, V _a5113, V[] _rest5109) => {
return new Tup(((V)((xa_5107 + (Lg_5106 * ToNum(t_5114))))), ((V)(TY_5040)), ((V)((z_5103 + (0.4 * FdLibm.Sin((((xa_5107 + (Lg_5106 * ToNum(t_5114))) * 0.4) + ph_5104)))))));
}, 1, "", true)), Y3_40, ((V)((0.15 + (ToNum(Call(R_5076, V.Undef)) * 0.25)))), ((V)(1D)));
x_5105 = (x_5105 + ((Lg_5106 + 1D) + (ToNum(Call(R_5076, V.Undef)) * 4D)));
}
return default;
}, 1, "", true));
Call(seg_56, V.Undef, EH_5093, Arr(((V)((-25.4))), ((V)(TY_5040)), ((V)(13.8))), Arr(((V)(25.4)), ((V)(TY_5040)), ((V)(13.8))), Y3_40, ((V)(0.3)));
Call(seg_56, V.Undef, EH_5093, Arr(((V)((-25.6))), ((V)((TY_5040 - 0.3))), ((V)(14D))), Arr(((V)(25.6)), ((V)((TY_5040 - 0.3))), ((V)(14D))), Z3_41, ((V)(0.25)));
Call(spot_46, V.Undef, CA2_5094, Arr(((V)((VX_5041 + 2.5))), ((V)(TY_5040)), ((V)((VZ_5042 + 9D)))), Y3_40, ((V)(3.2)), ((V)(1.6)), ((V)(0.3)), ((V)(14D)));
Call(spot_46, V.Undef, CA2_5094, Arr(((V)((VX_5041 + 1.8))), ((V)(TY_5040)), ((V)((VZ_5042 + 8.4)))), Y3_40, ((V)(1.4)), ((V)(0.6)), ((V)(0.3)), ((V)(10D)));
Call(on_5075, V.Undef, TR_5077, Arr(C1_5091, C2_5092, EH_5093, CA2_5094));
}
V_5078 = Call(cyl_12, V.Undef, ((V)(VX_5041)), ((V)(TY_5040)), ((V)(VZ_5042)), ((V)(6D)), ((V)(VH_5043)), ((V)("#e3f3fa")), Lit(ref _sh[315], _ln[315], ((V)(8D)), ((V)(0.45)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))), Arr(((V)(VH_5043)), ((V)(0D)), ((V)(0.66))))));
PushC(o_5074, ref _mc5090[369], V_5078);
{
V FE_5117 = default;
V CU_5118 = default;
V WT_5119 = default;
V STm_5120 = default;
V MO_5121 = default;
V rr_5122 = default;
FE_5117 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[316], _ln[316], ((V)(0.75))));
CU_5118 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[317], _ln[317], ((V)(0.4))));
WT_5119 = Call(dec_44, V.Undef, ((V)("#8fd0ea")), Lit(ref _sh[318], _ln[318], ((V)(0.22))));
STm_5120 = Call(dec_44, V.Undef, ((V)("#4a7a3a")), Lit(ref _sh[319], _ln[319], ((V)(0.5))));
MO_5121 = Call(dec_44, V.Undef, ((V)("#2a4a52")), Lit(ref _sh[320], _ln[320], ((V)(0.55))));
rr_5122 = Fn((V _arrowThis5130, int _argc5123, V y_5129, V _a5126, V _a5127, V _a5128, V[] _rest5124) => {
return ((V)(H5131((ToNum(y_5129) - TY_5040))));
}, 1, "", true);
Call(band3_4126, V.Undef, WT_5119, ((V)(VX_5041)), ((V)(VZ_5042)), rr_5122, ((V)((TY_5040 + 0.6))), ((V)((TY_5040 + 12.5))), ((V)(0D)), ((V)((2D * PI_17))), ((V)(16D)));
InvokeC(Arr(Arr(((V)(((PI_17 / 2D) - 0.25))), ((V)(0.3))), Arr(((V)(((PI_17 / 2D) + 0.2))), ((V)((-0.2)))), Arr(((V)(((PI_17 / 2D) + 0.05))), ((V)(0.5)))), "forEach", ref _mc5090[371], Fn((V _arrowThis5143, int _argc5132, V _a5134, V _a5135, V _a5136, V _a5137, V[] _rest5133) => {
MC[] _mc5161 = _mc;
V a_5140 = default;
V da_5142 = default;
{ V _t5138 = ListOf(_a5134);
{ V _t5139 = GetIdx(_t5138, 0D);
a_5140 = _t5139; }
{ V _t5141 = GetIdx(_t5138, 1D);
da_5142 = _t5141; }
}
return InvokeC(STm_5120, "line", ref _mc5161[370], Call(wv_43, V.Undef, ((V)(6D)), Fn((V _arrowThis5151, int _argc5144, V t_5150, V _a5147, V _a5148, V _a5149, V[] _rest5145) => {
double y_5152 = 0;
y_5152 = ((TY_5040 + 1D) + (ToNum(t_5150) * (VH_5043 - 1.4)));
return Call(cP_4122, V.Undef, ((V)(VX_5041)), ((V)(VZ_5042)), Call(rr_5122, V.Undef, ((V)(y_5152))), Add(a_5140, ((V)(((ToNum(da_5142) * ToNum(t_5150)) * 0.3)))), ((V)(y_5152)));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, ((V)(6D)), FnTup((V _arrowThis5160, int _argc5153, V t_5159, V _a5156, V _a5157, V _a5158, V[] _rest5154) => {
return CallT(cN_42, V.Undef, Add(a_5140, ((V)(((ToNum(da_5142) * ToNum(t_5159)) * 0.3)))));
}, 1, "", true)), ((V)(0.3)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis5169, int _argc5162, V k_5168, V _a5165, V _a5166, V _a5167, V[] _rest5163) => {
MC[] _mc5172 = _mc;
double a0_5170 = 0;
double a1_5171 = 0;
a0_5170 = ((ToNum(k_5168) * PI_17) / 4D);
a1_5171 = (a0_5170 + (PI_17 / 4D));
InvokeC(CU_5118, "line", ref _mc5172[372], Arr(Call(cP_4122, V.Undef, ((V)(VX_5041)), ((V)(VZ_5042)), Call(rr_5122, V.Undef, ((V)((TY_5040 + 1D)))), ((V)(a0_5170)), ((V)((TY_5040 + 1D)))), Call(cP_4122, V.Undef, ((V)(VX_5041)), ((V)(VZ_5042)), Call(rr_5122, V.Undef, ((V)((TY_5040 + 6D)))), ((V)(a1_5171)), ((V)((TY_5040 + 6D))))), Call(cN_42, V.Undef, ((V)((a0_5170 + (PI_17 / 8D))))), ((V)(0.14)));
InvokeC(CU_5118, "line", ref _mc5172[373], Arr(Call(cP_4122, V.Undef, ((V)(VX_5041)), ((V)(VZ_5042)), Call(rr_5122, V.Undef, ((V)((TY_5040 + 1D)))), ((V)(a1_5171)), ((V)((TY_5040 + 1D)))), Call(cP_4122, V.Undef, ((V)(VX_5041)), ((V)(VZ_5042)), Call(rr_5122, V.Undef, ((V)((TY_5040 + 6D)))), ((V)(a0_5170)), ((V)((TY_5040 + 6D))))), Call(cN_42, V.Undef, ((V)((a0_5170 + (PI_17 / 8D))))), ((V)(0.14)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis5180, int _argc5173, V k_5179, V _a5176, V _a5177, V _a5178, V[] _rest5174) => {
return Call(vL_4125, V.Undef, FE_5117, ((V)(VX_5041)), ((V)(VZ_5042)), rr_5122, ((V)(((ToNum(k_5179) * PI_17) / 4D))), ((V)((TY_5040 + 0.2))), ((V)(((TY_5040 + VH_5043) - 0.2))), ((V)(0.16)));
}, 1, "", true));
Call(ringL_4124, V.Undef, FE_5117, ((V)(VX_5041)), ((V)(VZ_5042)), rr_5122, ((V)((TY_5040 + 7D))), ((V)(0.2)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(32D)));
Call(ringL_4124, V.Undef, FE_5117, ((V)(VX_5041)), ((V)(VZ_5042)), rr_5122, ((V)((TY_5040 + 12.5))), ((V)(0.12)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(32D)));
InvokeC(MO_5121, "poly", ref _mc5090[374], Call(elP_45, V.Undef, Arr(((V)(VX_5041)), ((V)((TY_5040 + VH_5043))), ((V)(VZ_5042))), X3_39, Z3_41, ((V)(2.6)), ((V)(2.6)), ((V)(16D))), Y3_40);
Call(on_5075, V.Undef, V_5078, Arr(WT_5119, STm_5120, CU_5118, FE_5117, MO_5121));
}
y0_5079 = (TY_5040 + VH_5043);
lerp_5080 = FnTup((V _arrowThis5190, int _argc5181, V P_5187, V s_5188, V t_5189, V _a5186, V[] _rest5182) => {
return CallT(add_34, V.Undef, GetK(P_5187, s_5188), Call(mul_36, V.Undef, Call(sub_35, V.Undef, GetK(P_5187, Add(s_5188, ((V)(1D)))), GetK(P_5187, s_5188)), t_5189));
}, 3, "", true);
P1_5081 = Arr(Arr(((V)((VX_5041 - 0.8))), ((V)(y0_5079)), ((V)((VZ_5042 - 0.6)))), Arr(((V)((VX_5041 - 2.6))), ((V)((y0_5079 + 8.5))), ((V)((VZ_5042 - 1.3)))), Arr(((V)((VX_5041 - 1.6))), ((V)((y0_5079 + 17D))), ((V)((VZ_5042 - 2D)))), Arr(((V)((VX_5041 + 2.6))), ((V)((y0_5079 + 24.5))), ((V)((VZ_5042 - 2.4)))), Arr(((V)((VX_5041 + 8.4))), ((V)((y0_5079 + 28.4))), ((V)((VZ_5042 - 2D)))));
b1_5082 = Call(pipe_23, V.Undef, P1_5081, ((V)(0.42)), ((V)("#5a4030")), Call(W__25, V.Undef, Lit(ref _sh[321], _ln[321], ((V)(6D)))));
InvokeC(b1_5082, "forEach", ref _mc5090[376], Fn((V _arrowThis5198, int _argc5191, V s_5197, V _a5194, V _a5195, V _a5196, V[] _rest5192) => {
MC[] _mc5199 = _mc;
return PushC(o_5074, ref _mc5199[375], s_5197);
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0.6)), ((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(0.35)), ((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0.8)), ((V)((-1D))), ((V)(1D))), Arr(((V)(2D)), ((V)(0.3)), ((V)(1D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0.7)), ((V)((-1D))), ((V)((-1D)))), Arr(((V)(3D)), ((V)(0.25)), ((V)(1D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0.6)), ((V)((-1D))), ((V)(1D))), Arr(((V)(3D)), ((V)(0.95)), ((V)(1D)), ((V)((-1D))))), "forEach", ref _mc5090[377], Fn((V _arrowThis5216, int _argc5200, V _a5202, V i_5206, V _a5204, V _a5205, V[] _rest5201) => {
Tup p_5217 = default;
V si_5209 = default;
V t_5211 = default;
V sx_5213 = default;
V sz_5215 = default;
{ V _t5207 = ListOf(_a5202);
{ V _t5208 = GetIdx(_t5207, 0D);
si_5209 = _t5208; }
{ V _t5210 = GetIdx(_t5207, 1D);
t_5211 = _t5210; }
{ V _t5212 = GetIdx(_t5207, 2D);
sx_5213 = _t5212; }
{ V _t5214 = GetIdx(_t5207, 3D);
sz_5215 = _t5214; }
}
p_5217 = CallT(add_34, V.Undef, Call(lerp_5080, V.Undef, P1_5081, si_5209, t_5211), Arr(((V)((ToNum(sx_5213) * 0.9))), ((V)(0.3)), ((V)((ToNum(sz_5215) * 0.6)))));
Call(on_5075, V.Undef, GetK(b1_5082, si_5209), (((ToNum(i_5206) % 3D) == 2D) ? Arr(Call(ball_13, V.Undef, p_5217.Get(0), p_5217.Get(1), p_5217.Get(2), ((V)(0.6)), ((V)("#d8507a")), Lit(ref _sh[322], _ln[322], ((V)(3D)), ((V)(8D))))) : Arr(Call(ball_13, V.Undef, p_5217.Get(0), p_5217.Get(1), p_5217.Get(2), ((V)(1.1)), ((V)((NumTruthy((ToNum(i_5206) % 2D)) ? "#f6c2d0" : "#fbe4ea"))), Lit(ref _sh[323], _ln[323], ((V)(3D)), ((V)(9D)), ((V)(0.8)))), Call(ball_13, V.Undef, p_5217.Get(0), Add(p_5217.Get(1), ((V)(0.75))), Add(p_5217.Get(2), ((V)(0.2))), ((V)(0.35)), ((V)("#c83a6a")), Lit(ref _sh[324], _ln[324], ((V)(2D)), ((V)(6D)))))));
return default;
}, 2, "", true));
P2b_5083 = Arr(Arr(((V)((VX_5041 + 0.9))), ((V)(y0_5079)), ((V)((VZ_5042 + 0.5)))), Arr(((V)((VX_5041 + 4.2))), ((V)((y0_5079 + 4.6))), ((V)((VZ_5042 + 1.6)))), Arr(((V)((VX_5041 + 9D))), ((V)((y0_5079 + 7.2))), ((V)((VZ_5042 + 3D)))), Arr(((V)((VX_5041 + 14.4))), ((V)((y0_5079 + 6.6))), ((V)((VZ_5042 + 4D)))));
b2_5084 = Call(pipe_23, V.Undef, P2b_5083, ((V)(0.32)), ((V)("#4a5a2a")), Lit(ref _sh[325], _ln[325], ((V)(6D))));
InvokeC(b2_5084, "forEach", ref _mc5090[379], Fn((V _arrowThis5225, int _argc5218, V s_5224, V _a5221, V _a5222, V _a5223, V[] _rest5219) => {
MC[] _mc5226 = _mc;
return PushC(o_5074, ref _mc5226[378], s_5224);
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0.7)), ((V)(1D))), Arr(((V)(1D)), ((V)(0.3)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0.75)), ((V)(1D))), Arr(((V)(2D)), ((V)(0.4)), ((V)((-1D)))), Arr(((V)(2D)), ((V)(0.9)), ((V)(1D)))), "forEach", ref _mc5090[380], Fn((V _arrowThis5241, int _argc5227, V _a5229, V i_5233, V _a5231, V _a5232, V[] _rest5228) => {
Tup p_5242 = default;
V si_5236 = default;
V t_5238 = default;
V sg_5240 = default;
{ V _t5234 = ListOf(_a5229);
{ V _t5235 = GetIdx(_t5234, 0D);
si_5236 = _t5235; }
{ V _t5237 = GetIdx(_t5234, 1D);
t_5238 = _t5237; }
{ V _t5239 = GetIdx(_t5234, 2D);
sg_5240 = _t5239; }
}
p_5242 = CallT(add_34, V.Undef, Call(lerp_5080, V.Undef, P2b_5083, si_5236, t_5238), Arr(((V)(0D)), ((V)(0.4)), ((V)((ToNum(sg_5240) * 1.3)))));
Call(on_5075, V.Undef, GetK(b2_5084, si_5236), Arr(Call(ball_13, V.Undef, p_5242.Get(0), p_5242.Get(1), p_5242.Get(2), ((V)(1.7)), ((V)((NumTruthy((ToNum(i_5233) % 2D)) ? "#3f7a34" : "#5a9a44"))), Lit(ref _sh[326], _ln[326], ((V)(1.5)), ((V)(0.3)), ((V)(0.75)), ((V)(3D)), ((V)(9D))))));
return default;
}, 2, "", true));
P3_5085 = Arr(Arr(((V)((VX_5041 - 0.4))), ((V)(y0_5079)), ((V)((VZ_5042 + 1.2)))), Arr(((V)((VX_5041 - 3.6))), ((V)((y0_5079 + 2.2))), ((V)((VZ_5042 + 3.4)))), Arr(((V)((VX_5041 - 6.6))), ((V)((y0_5079 + 1.8))), ((V)((VZ_5042 + 5.2)))));
b3_5086 = Call(pipe_23, V.Undef, P3_5085, ((V)(0.32)), ((V)("#3f6a2e")), Lit(ref _sh[327], _ln[327], ((V)(6D))));
InvokeC(b3_5086, "forEach", ref _mc5090[382], Fn((V _arrowThis5250, int _argc5243, V s_5249, V _a5246, V _a5247, V _a5248, V[] _rest5244) => {
MC[] _mc5251 = _mc;
return PushC(o_5074, ref _mc5251[381], s_5249);
}, 1, "", true));
{
Tup fc_5252 = default;
fc_5252 = new Tup(((V)((VX_5041 - 7.6))), ((V)((y0_5079 + 2.2))), ((V)((VZ_5042 + 5.8))));
Call(on_5075, V.Undef, GetI(b3_5086, 1), InvokeC(Arr(Call(ball_13, V.Undef, ((V)((VX_5041 - 4.6))), ((V)((y0_5079 + 2.6))), ((V)((VZ_5042 + 2.6))), ((V)(2D)), ((V)("#2f5a2a")), Lit(ref _sh[330], _ln[330], ((V)(1.4)), ((V)(0.3)), ((V)(0.7)), ((V)(3D)), ((V)(9D)))), Call(ball_13, V.Undef, ((V)((VX_5041 - 5.4))), ((V)((y0_5079 + 2.4))), ((V)((VZ_5042 + 6.4))), ((V)(1.8)), ((V)("#2f5a2a")), Lit(ref _sh[331], _ln[331], ((V)(1.3)), ((V)(0.3)), ((V)(0.7)), ((V)(3D)), ((V)(9D)))), Call(ball_13, V.Undef, fc_5252.Get(0), fc_5252.Get(1), fc_5252.Get(2), ((V)(2.2)), ((V)("#b81e34")), Lit(ref _sh[332], _ln[332], ((V)(0.6)), ((V)(4D)), ((V)(12D))))), "concat", ref _mc5090[383], Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis5260, int _argc5253, V i_5259, V _a5256, V _a5257, V _a5258, V[] _rest5254) => {
double a_5261 = 0;
a_5261 = (((ToNum(i_5259) / 5D) * 2D) * PI_17);
return Call(ball_13, V.Undef, Add(fc_5252.Get(0), ((V)((FdLibm.Cos(a_5261) * 1.5)))), Add(fc_5252.Get(1), ((V)(1.1))), Add(fc_5252.Get(2), ((V)((FdLibm.Sin(a_5261) * 1.5)))), ((V)(1.2)), ((V)((NumTruthy((ToNum(i_5259) % 2D)) ? "#d8283e" : "#e8344a"))), Lit(ref _sh[328], _ln[328], ((V)(0.5)), ((V)(3D)), ((V)(9D))));
return default;
}, 1, "", true)), Arr(Call(ball_13, V.Undef, fc_5252.Get(0), Add(fc_5252.Get(1), ((V)(1.6))), fc_5252.Get(2), ((V)(0.7)), ((V)("#f2c230")), Lit(ref _sh[329], _ln[329], ((V)(3D)), ((V)(8D)))))));
}
ID_5087 = Call(cyl_12, V.Undef, ((V)(IX_5044)), ((V)(TY_5040)), ((V)(IZ_5045)), ((V)(6.4)), ((V)(2.6)), ((V)("#1e1f22")), Lit(ref _sh[333], _ln[333], ((V)(28D)), ((V)("cer")), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(0.8)), ((V)(0D)), ((V)(0.92))), Arr(((V)(2.6)), ((V)(0D)), ((V)(1D))))));
PushC(o_5074, ref _mc5090[384], ID_5087);
{
double yT_5262 = 0;
V SD_5263 = default;
V RK_5264 = default;
V AS_5265 = default;
V RM_5266 = default;
V GL2_5267 = default;
V sx_5268 = default;
V sz_5269 = default;
yT_5262 = (TY_5040 + 2.6);
SD_5263 = Call(dec_44, V.Undef, ((V)("#d9ceb3")));
RK_5264 = Call(dec_44, V.Undef, ((V)("#b3a586")), Lit(ref _sh[334], _ln[334], ((V)(0.9))));
AS_5265 = Call(dec_44, V.Undef, ((V)("#8a8580")), Lit(ref _sh[335], _ln[335], ((V)(0.8))));
RM_5266 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[336], _ln[336], ((V)(0.22))));
GL2_5267 = Call(dec_44, V.Undef, ((V)("#c9a66a")), Lit(ref _sh[337], _ln[337], ((V)(0.5))));
sx_5268 = GetI(sb_5047, 0);
sz_5269 = GetI(sb_5047, 2);
InvokeC(SD_5263, "poly", ref _mc5090[385], Call(elP_45, V.Undef, Arr(((V)(IX_5044)), ((V)(yT_5262)), ((V)(IZ_5045))), X3_39, Z3_41, ((V)(5.6)), ((V)(5.6)), ((V)(28D))), Y3_40);
InvokeC(Arr(((V)(1.2)), ((V)(2.2)), ((V)(3.2))), "forEach", ref _mc5090[386], Fn((V _arrowThis5277, int _argc5270, V r_5276, V _a5273, V _a5274, V _a5275, V[] _rest5271) => {
return Call(ringY_51, V.Undef, RK_5264, sx_5268, sz_5269, r_5276, ((V)(yT_5262)), ((V)(0.16)), ((V)(28D)));
}, 1, "", true));
InvokeC(Arr(((V)(4.1)), ((V)(4.7)), ((V)((-4.3)))), "forEach", ref _mc5090[387], Fn((V _arrowThis5285, int _argc5278, V dz_5284, V _a5281, V _a5282, V _a5283, V[] _rest5279) => {
double h_5286 = 0;
h_5286 = System.Math.Sqrt(Max(0D, ((5.3 * 5.3) - (ToNum(dz_5284) * ToNum(dz_5284)))));
Call(seg_56, V.Undef, RK_5264, Arr(((V)((IX_5044 - h_5286))), ((V)(yT_5262)), Add(((V)(IZ_5045)), dz_5284)), Arr(((V)((IX_5044 + h_5286))), ((V)(yT_5262)), Add(((V)(IZ_5045)), dz_5284)), Y3_40, ((V)(0.16)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0.7)), ((V)(0.4))), Arr(((V)((-0.5))), ((V)(0.8))), Arr(((V)(0.3)), ((V)((-0.7))))), "forEach", ref _mc5090[388], Fn((V _arrowThis5298, int _argc5287, V _a5289, V _a5290, V _a5291, V _a5292, V[] _rest5288) => {
V dx_5295 = default;
V dz_5297 = default;
{ V _t5293 = ListOf(_a5289);
{ V _t5294 = GetIdx(_t5293, 0D);
dx_5295 = _t5294; }
{ V _t5296 = GetIdx(_t5293, 1D);
dz_5297 = _t5296; }
}
return Call(spot_46, V.Undef, AS_5265, Arr(Add(sx_5268, dx_5295), ((V)(yT_5262)), Add(sz_5269, dz_5297)), Y3_40, ((V)(0.3)), ((V)(0.2)), dx_5295, ((V)(6D)));
}, 1, "", true));
Call(ringY_51, V.Undef, RM_5266, ((V)(IX_5044)), ((V)(IZ_5045)), ((V)(6.25)), ((V)(yT_5262)), ((V)(0.25)), ((V)(40D)));
Call(ringC_52, V.Undef, GL2_5267, ((V)(IX_5044)), ((V)(IZ_5045)), ((V)(6.3)), ((V)((TY_5040 + 2.2))), ((V)(0.16)), ((V)(40D)));
Call(on_5075, V.Undef, ID_5087, InvokeC(Arr(SD_5263, RK_5264, AS_5265, RM_5266, GL2_5267, Call(rod_22, V.Undef, Call(sp_5049, V.Undef, ((V)(0D))), Call(sp_5049, V.Undef, ((V)(0.12))), ((V)(0.14)), ((V)("#d8c0a0")), Lit(ref _sh[339], _ln[339], ((V)(4D)))), Call(rod_22, V.Undef, Call(sp_5049, V.Undef, ((V)(0.12))), Call(sp_5049, V.Undef, ((V)(0.93))), ((V)(0.24)), ((V)("#6a2f22")), Lit(ref _sh[340], _ln[340], ((V)(5D)))), Call(rod_22, V.Undef, Call(sp_5049, V.Undef, ((V)(0.93))), Call(sp_5049, V.Undef, ((V)(0.98))), ((V)(0.26)), ((V)("#ff6a2a")), Call(em_4111, V.Undef, Lit(ref _sh[341], _ln[341], ((V)(5D))))), CallSpread(ball_13, V.Undef, new ArrBuilder().Spread(Call(sp_5049, V.Undef, ((V)(0.955)))).Add(((V)(0.33))).Add(((V)("#ff8a3a"))).Add(Call(em_4111, V.Undef, Lit(ref _sh[342], _ln[342], ((V)(3D)), ((V)(6D))))).V)), "concat", ref _mc5090[389], Call(pipe_23, V.Undef, Arr(Call(sp_5049, V.Undef, ((V)(0.98))), Call(add_34, V.Undef, Call(sp_5049, V.Undef, ((V)(1D))), Arr(((V)(0.4)), ((V)(0.4)), ((V)(0D)))), Call(add_34, V.Undef, Call(sp_5049, V.Undef, ((V)(1D))), Arr(((V)(0.9)), ((V)(0.45)), ((V)(0D))))), ((V)(0.2)), ((V)("#a8a39c")), Lit(ref _sh[338], _ln[338], ((V)(5D))))));
}
IB_5088 = Call(box_11, V.Undef, ((V)(15D)), ((V)(TY_5040)), ((V)((-9D))), ((V)(12D)), ((V)(2.4)), ((V)(4.4)), ((V)("#d8b88a")), Call(W__25, V.Undef, Lit(ref _sh[343], _ln[343], ((V)(0.3)))));
PushC(o_5074, ref _mc5090[390], IB_5088);
{
V G_5299 = default;
V LBL_5300 = default;
V SP_5301 = default;
V TX_5302 = default;
double yT_5303 = 0;
G_5299 = Call(dec_44, V.Undef, ((V)("#b8935e")), Lit(ref _sh[344], _ln[344], ((V)(0.6))));
LBL_5300 = Call(dec_44, V.Undef, ((V)("#f4ead8")));
SP_5301 = Call(dec_44, V.Undef, ((V)("#c8303a")));
TX_5302 = Call(dec_44, V.Undef, ((V)("#3a2a22")), Lit(ref _sh[345], _ln[345], ((V)(0.85))));
yT_5303 = (TY_5040 + 2.4);
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis5311, int _argc5304, V k_5310, V _a5307, V _a5308, V _a5309, V[] _rest5305) => {
MC[] _mc5320 = _mc;
return InvokeC(G_5299, "line", ref _mc5320[391], Call(wv_43, V.Undef, ((V)(12D)), FnTup((V _arrowThis5319, int _argc5312, V t_5318, V _a5315, V _a5316, V _a5317, V[] _rest5313) => {
return new Tup(((V)((9.2 + (ToNum(t_5318) * 11.6)))), ((V)(yT_5303)), ((V)((((-10.7) + (ToNum(k_5310) * 1.1)) + (0.15 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_5318) * 9D))), k_5310))))))));
}, 1, "", true)), Y3_40, ((V)(0.12)));
}, 1, "", true));
InvokeC(LBL_5300, "poly", ref _mc5090[392], Arr(Arr(((V)(11D)), ((V)(yT_5303)), ((V)((-10.4)))), Arr(((V)(15.4)), ((V)(yT_5303)), ((V)((-10.4)))), Arr(((V)(15.4)), ((V)(yT_5303)), ((V)((-7.6)))), Arr(((V)(11D)), ((V)(yT_5303)), ((V)((-7.6))))), Y3_40);
InvokeC(SP_5301, "poly", ref _mc5090[393], Call(elP_45, V.Undef, Arr(((V)(16.8)), ((V)(yT_5303)), ((V)((-9D)))), X3_39, Z3_41, ((V)(0.9)), ((V)(0.9)), ((V)(12D))), Y3_40);
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis5328, int _argc5321, V k_5327, V _a5324, V _a5325, V _a5326, V[] _rest5322) => {
return Call(seg_56, V.Undef, TX_5302, Arr(((V)(11.6)), ((V)(yT_5303)), ((V)(((-9.9) + (ToNum(k_5327) * 0.85))))), Arr(((V)((14.8 - ((ToNum(k_5327) % 2D) * 1.2)))), ((V)(yT_5303)), ((V)(((-9.9) + (ToNum(k_5327) * 0.85))))), Y3_40, ((V)(0.22)));
}, 1, "", true));
Call(on_5075, V.Undef, IB_5088, InvokeC(Arr(G_5299, LBL_5300, SP_5301, TX_5302), "concat", ref _mc5090[394], Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis5336, int _argc5329, V k_5335, V _a5332, V _a5333, V _a5334, V[] _rest5330) => {
return Call(rod_22, V.Undef, Arr(((V)(21D)), ((V)(((TY_5040 + 0.8) + ((ToNum(k_5335) % 2D) * 0.7)))), ((V)(((-10D) + (ToNum(k_5335) * 0.6))))), Arr(((V)(23.4)), ((V)(((TY_5040 + 0.8) + ((ToNum(k_5335) % 2D) * 0.7)))), ((V)(((-10.1) + (ToNum(k_5335) * 0.62))))), ((V)(0.22)), ((V)("#7a3a2a")), Lit(ref _sh[346], _ln[346], ((V)(4D))));
}, 1, "", true))));
}
InvokeC(Arr(Arr(((V)(0.5)), ((V)(3.2)), ((V)(0.47)), ((V)("#8a8580"))), Arr(((V)(0.8)), ((V)(2.4)), ((V)(0.48)), ((V)("#a39e96"))), Arr(((V)(0.6)), ((V)(1.7)), ((V)(0.5)), ((V)("#6f6a64")))), "reduce", ref _mc5090[396], Fn((V _arrowThis5354, int _argc5337, V y_5343, V _a5340, V i_5344, V _a5342, V[] _rest5338) => {
MC[] _mc5363 = _mc;
double h_5355 = 0;
double z_5356 = 0;
V c_5357 = default;
V S1_5358 = default;
V HL_5359 = default;
V FK_5360 = default;
V p_5361 = default;
V n_5362 = default;
V x_5347 = default;
V r_5349 = default;
V sy_5351 = default;
V col_5353 = default;
{ V _t5345 = ListOf(_a5340);
{ V _t5346 = GetIdx(_t5345, 0D);
x_5347 = _t5346; }
{ V _t5348 = GetIdx(_t5345, 1D);
r_5349 = _t5348; }
{ V _t5350 = GetIdx(_t5345, 2D);
sy_5351 = _t5350; }
{ V _t5352 = GetIdx(_t5345, 3D);
col_5353 = _t5352; }
}
h_5355 = (ToNum(r_5349) * ToNum(sy_5351));
z_5356 = (9D - (ToNum(i_5344) * 0.15));
c_5357 = Arr(x_5347, Add(y_5343, ((V)(h_5355))), ((V)(z_5356)));
S1_5358 = Call(ball_13, V.Undef, x_5347, Add(y_5343, ((V)(h_5355))), ((V)(z_5356)), r_5349, col_5353, Lit(ref _sh[347], _ln[347], sy_5351, ((V)(4D)), ((V)(12D))));
PushC(o_5074, ref _mc5363[395], S1_5358);
HL_5359 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[348], _ln[348], ((V)(0.45))));
FK_5360 = Call(dec_44, V.Undef, Call(shade_14, V.Undef, col_5353, ((V)(0.7))), Lit(ref _sh[349], _ln[349], ((V)(0.7))));
{ V _t5364 = Call(elS_4129, V.Undef, c_5357, r_5349, ((V)(h_5355)), r_5349, Arr(((V)((-0.35))), ((V)(1D)), ((V)((-0.3)))));
{ V _t5365 = ListOf(_t5364);
{ V _t5366 = GetIdx(_t5365, 0D);
p_5361 = _t5366; }
{ V _t5367 = GetIdx(_t5365, 1D);
n_5362 = _t5367; }
} }
Call(spot_46, V.Undef, HL_5359, p_5361, n_5362, ((V)((ToNum(r_5349) * 0.3))), ((V)((ToNum(r_5349) * 0.16))), ((V)(0.5)), ((V)(8D)));
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis5374, int _argc5368, V _a5370, V _a5371, V _a5372, V _a5373, V[] _rest5369) => {
{ V _t5375 = Call(elS_4129, V.Undef, c_5357, r_5349, ((V)(h_5355)), r_5349, Arr(((V)(((ToNum(Call(R_5076, V.Undef)) - 0.5) * 2D))), Add(((V)(0.3)), Call(R_5076, V.Undef)), ((V)(((ToNum(Call(R_5076, V.Undef)) - 0.3) * 2D)))));
{ V _t5376 = ListOf(_t5375);
{ V _t5377 = GetIdx(_t5376, 0D);
p_5361 = _t5377; }
{ V _t5378 = GetIdx(_t5376, 1D);
n_5362 = _t5378; }
} }
Call(spot_46, V.Undef, FK_5360, p_5361, n_5362, ((V)((0.12 + (ToNum(Call(R_5076, V.Undef)) * 0.14)))), ((V)((0.1 + (ToNum(Call(R_5076, V.Undef)) * 0.08)))), ((V)((ToNum(Call(R_5076, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_5075, V.Undef, S1_5358, Arr(FK_5360, HL_5359));
return Add(y_5343, ((V)((2D * h_5355))));
return default;
}, 3, "", true), ((V)(TY_5040)));
KB_5089 = Call(ball_13, V.Undef, ((V)((-20D))), ((V)((TY_5040 + 3D))), ((V)(8D)), ((V)(3D)), ((V)("#4f7a3a")), Lit(ref _sh[350], _ln[350], ((V)(5D)), ((V)(14D)), ((V)("fab"))));
PushC(o_5074, ref _mc5090[397], KB_5089);
{
V c_5379 = default;
V TW_5380 = default;
V M1_5381 = default;
V M2_5382 = default;
c_5379 = Arr(((V)((-20D))), ((V)((TY_5040 + 3D))), ((V)(8D)));
TW_5380 = Call(dec_44, V.Undef, ((V)("#b89a6a")), Lit(ref _sh[351], _ln[351], ((V)(0.9))));
M1_5381 = Call(dec_44, V.Undef, ((V)("#6f9a4a")), Lit(ref _sh[352], _ln[352], ((V)(0.7))));
M2_5382 = Call(dec_44, V.Undef, ((V)("#2f5a26")), Lit(ref _sh[353], _ln[353], ((V)(0.6))));
InvokeC(Arr(((V)(0.4)), ((V)(1.5)), ((V)(2.6))), "forEach", ref _mc5090[401], Fn((V _arrowThis5390, int _argc5383, V ph_5389, V _a5386, V _a5387, V _a5388, V[] _rest5384) => {
MC[] _mc5410 = _mc;
V Q_5391 = default;
Q_5391 = Call(wv_43, V.Undef, ((V)(24D)), FnTup((V _arrowThis5399, int _argc5392, V t_5398, V _a5395, V _a5396, V _a5397, V[] _rest5393) => {
double a_5400 = 0;
V d_5401 = default;
a_5400 = ((ToNum(t_5398) * 2D) * PI_17);
d_5401 = Arr(((V)((FdLibm.Cos(a_5400) * FdLibm.Cos(ToNum(ph_5389))))), ((V)(FdLibm.Sin(a_5400))), ((V)((FdLibm.Cos(a_5400) * FdLibm.Sin(ToNum(ph_5389))))));
return new Tup(Call(add_34, V.Undef, c_5379, Call(mul_36, V.Undef, d_5401, ((V)(3.02)))), d_5401);
return default;
}, 1, "", true));
InvokeC(TW_5380, "line", ref _mc5410[400], InvokeC(Q_5391, "map", ref _mc5410[398], Fn((V _arrowThis5409, int _argc5402, V q_5408, V _a5405, V _a5406, V _a5407, V[] _rest5403) => {
return GetI(q_5408, 0);
}, 1, "", true)), InvokeC(Q_5391, "map", ref _mc5410[399], Fn((V _arrowThis5418, int _argc5411, V q_5417, V _a5414, V _a5415, V _a5416, V[] _rest5412) => {
return GetI(q_5417, 1);
}, 1, "", true)), ((V)(0.14)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis5425, int _argc5419, V _a5421, V _a5422, V _a5423, V _a5424, V[] _rest5420) => {
V d_5426 = default;
d_5426 = Call(nz_38, V.Undef, Arr(((V)(((ToNum(Call(R_5076, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_5076, V.Undef)) * 1.4) - 0.2))), ((V)(((ToNum(Call(R_5076, V.Undef)) - 0.5) * 2D)))));
Call(spot_46, V.Undef, (LtN(Call(R_5076, V.Undef), 0.5) ? M1_5381 : M2_5382), Call(add_34, V.Undef, c_5379, Call(mul_36, V.Undef, d_5426, ((V)(3D)))), d_5426, ((V)(0.25)), ((V)(0.18)), ((V)((ToNum(Call(R_5076, V.Undef)) * 3D))), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_5075, V.Undef, KB_5089, InvokeC(Arr(M1_5381, M2_5382, TW_5380), "concat", ref _mc5090[402], Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis5434, int _argc5427, V i_5433, V _a5430, V _a5431, V _a5432, V[] _rest5428) => {
double a_5435 = 0;
a_5435 = (ToNum(i_5433) * 2.1);
return Call(ball_13, V.Undef, ((V)(((-20D) + (FdLibm.Cos(a_5435) * 0.8)))), ((V)((TY_5040 + 6.3))), ((V)((8D + (FdLibm.Sin(a_5435) * 0.8)))), ((V)(0.9)), ((V)("#7ab84a")), Lit(ref _sh[354], _ln[354], ((V)(1.4)), ((V)(0.35)), ((V)(3D)), ((V)(8D))));
return default;
}, 1, "", true))));
}
return o_5074;
return default;
}, 0, "build", true), Fn((V _arrowThis5443, int _argc5436, V c_5442, V _a5439, V _a5440, V _a5441, V[] _rest5437) => {
MC[] _mc5448 = _mc;
IC[] _ic5449 = _ic;
V q_5444 = default;
V k_5445 = default;
V g_5446 = default;
V sm_5447 = default;
q_5444 = InvokeC(c_5442, "p", ref _mc5448[403], TIP_5050.Get(0), TIP_5050.Get(1), TIP_5050.Get(2));
k_5445 = GetC(c_5442, "k", ref _ic5449[121]);
g_5446 = InvokeC(c_5442, "p", ref _mc5448[404], ((V)((VX_5041 - 3D))), ((V)((TY_5040 + 10D))), ((V)((VZ_5042 + 5D))));
sm_5447 = ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_4118, V.Undef, q_5444)).S(") scale(").V(Call(f1_4107, V.Undef, k_5445)).S(")\"><g><animateTransform attributeName=\"transform\" type=\"skewX\" values=\"0;7;-5;3;0\" dur=\"6s\" repeatCount=\"indefinite\"/><path d=\"M0 0C-1.5 -4 1.8 -7 0.4 -11S-1.6 -18 0.8 -22S2.6 -28 0.2 -32\" fill=\"none\" stroke=\"url(#q25sm)\" stroke-width=\"0.55\" stroke-linecap=\"round\" stroke-dasharray=\"6 2.4\">").V(Call(an_4110, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-16.8")), ((V)(3.2)))).S("</path><path d=\"M0.2 -6C2 -10 -1 -14 1.4 -19S0 -26 2.2 -30\" fill=\"none\" stroke=\"url(#q25sm)\" stroke-width=\"0.3\" opacity=\"0.7\"/></g></g>").End()));
return Lit(ref _sh[355], _ln[355], ((V)("<linearGradient id=\"q25sm\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"-32\"><stop offset=\"0\" stop-color=\"#ece8e0\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#ece8e0\" stop-opacity=\"0\"/></linearGradient>")), ((V)(JsStrBuf.Begin().V(sm_5447).S("<ellipse cx=\"").V(Call(f1_4107, V.Undef, GetI(g_5446, 0))).S("\" cy=\"").V(Call(f1_4107, V.Undef, GetI(g_5446, 1))).S("\" rx=\"").V(Call(f1_4107, V.Undef, ((V)((0.7 * ToNum(k_5445)))))).S("\" ry=\"").V(Call(f1_4107, V.Undef, ((V)((6D * ToNum(k_5445)))))).S("\" fill=\"#ffffff\" opacity=\"0.3\">").V(Call(an_4110, V.Undef, ((V)("opacity")), ((V)("0.1;0.55;0.1")), ((V)(5D)))).S("</ellipse>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic58[122]);
SetC(N_16, "chrono25", Fn((V _arrowThis5457, int _argc5450, V S_5456, V _a5453, V _a5454, V _a5455, V[] _rest5451) => {
MC[] _mc5460 = _mc;
IC[] _ic5461 = _ic;
V B_5458 = default;
V L0_5459 = default;
B_5458 = InvokeC(N_16, "chrono", ref _mc5460[405], S_5456);
L0_5459 = GetI(GetC(B_5458, "layers", ref _ic5461[123]), 0);
return Object_assign(NewObj(0).V, B_5458, Lit(ref _sh[377], _ln[377], Fn((V _arrowThis5469, int _argc5462, V c_5468, V _a5465, V _a5466, V _a5467, V[] _rest5463) => {
MC[] _mc5471 = _mc;
IC[] _ic5472 = _ic;
V F_5470 = default;
F_5470 = Object_assign(NewObj(0).V, InvokeC(B_5458, "fx", ref _mc5471[406], c_5468));
if (LtN(Call(face_4108, V.Undef, c_5468, ((V)(0D)), ((V)(1D))), 0.05)) {
SetC(F_5470, "front", InvokeC(GetC(F_5470, "front", ref _ic5472[124]), "replace", ref _mc5471[407], NewRegExp(RX0, "^<g transform=\"translate\\([^\"]*\\) scale\\([^\"]*\\)\">.*?<\\/g>", ""), ((V)(""))), ref _ic5472[125]);
}
return F_5470;
return default;
}, 1, "fx", true), Fn((V _arrowThis5480, int _argc5473, V P_5479, V _a5476, V _a5477, V _a5478, V[] _rest5474) => {
MC[] _mc5491 = _mc;
IC[] _ic5542 = _ic;
V o_5481 = default;
V on_5482 = default;
V R_5483 = default;
V MT_5484 = default;
V CEN_5485 = default;
V M0_5486 = default;
V c0_5487 = default;
V BS_5488 = default;
V ST_5489 = default;
V PN_5490 = default;
o_5481 = InvokeC(B_5458, "build", ref _mc5491[408], P_5479);
on_5482 = Call(glue_31, V.Undef, o_5481);
R_5483 = Call(R0_30, V.Undef, ((V)("chrono25")));
MT_5484 = InvokeC(o_5481, "filter", ref _mc5491[409], Fn((V _arrowThis5499, int _argc5492, V S1_5498, V _a5495, V _a5496, V _a5497, V[] _rest5493) => {
IC[] _ic5500 = _ic;
return (((SEqS(GetC(S1_5498, "col", ref _ic5500[126]), "#4b4a4c") || SEqS(GetC(S1_5498, "col", ref _ic5500[127]), "#2e2d30")) && !(Truthy(GetC(S1_5498, "par", ref _ic5500[128])))) ? V.True : V.False);
}, 1, "", true));
CEN_5485 = FnTup((V _arrowThis5508, int _argc5501, V S1_5507, V _a5504, V _a5505, V _a5506, V[] _rest5502) => {
Tup L_5509 = default;
L_5509 = CallT(bb_48, V.Undef, S1_5507);
return new Tup(((V)((ToNum(Add(L_5509.Get(0), L_5509.Get(1))) / 2D))), ((V)((ToNum(Add(L_5509.Get(2), L_5509.Get(3))) / 2D))), ((V)((ToNum(Add(L_5509.Get(4), L_5509.Get(5))) / 2D))));
return default;
}, 1, "", true);
M0_5486 = GetI(MT_5484, 0);
c0_5487 = (M0_5486 is var _t5510 && !Truthy(_t5510) ? _t5510 : Call(CEN_5485, V.Undef, M0_5486));
if (Truthy(M0_5486)) {
InvokeC(InvokeC(MT_5484, "slice", ref _mc5491[410], ((V)(1D))), "forEach", ref _mc5491[411], Fn((V _arrowThis5518, int _argc5511, V S1_5517, V _a5514, V _a5515, V _a5516, V[] _rest5512) => {
IC[] _ic5520 = _ic;
V d_5519 = default;
d_5519 = Call(sub_35, V.Undef, Call(CEN_5485, V.Undef, S1_5517), c0_5487);
SetC(S1_5517, "par", M0_5486, ref _ic5520[129]);
if ((Hypot(ToNum(GetI(d_5519, 0)), ToNum(GetI(d_5519, 1)), ToNum(GetI(d_5519, 2))) > 0.5)) {
SetC(S1_5517, "fn", Call(nz_38, V.Undef, d_5519), ref _ic5520[130]);
}
return default;
}, 1, "", true));
}
{
V PNo_5521 = default;
V STo_5522 = default;
PNo_5521 = InvokeC(o_5481, "find", ref _mc5491[412], Fn((V _arrowThis5530, int _argc5523, V S1_5529, V _a5526, V _a5527, V _a5528, V[] _rest5524) => {
IC[] _ic5531 = _ic;
return ((SEqS(GetC(S1_5529, "col", ref _ic5531[131]), "#9aa3a8") && !(Truthy(GetC(S1_5529, "par", ref _ic5531[132])))) ? V.True : V.False);
}, 1, "", true));
STo_5522 = InvokeC(o_5481, "find", ref _mc5491[413], Fn((V _arrowThis5539, int _argc5532, V S1_5538, V _a5535, V _a5536, V _a5537, V[] _rest5533) => {
IC[] _ic5540 = _ic;
return ((SEqS(GetC(S1_5538, "col", ref _ic5540[133]), "#3a2416") && !(Truthy(GetC(S1_5538, "par", ref _ic5540[134])))) ? V.True : V.False);
}, 1, "", true));
if (Truthy((PNo_5521 is var _t5541 && !Truthy(_t5541) ? _t5541 : STo_5522))) {
SetC(PNo_5521, "par", STo_5522, ref _ic5542[135]);
}
}
BS_5488 = Call(at_49, V.Undef, o_5481, Arr(((V)((-12D))), ((V)(2.5)), ((V)(0D))), ((V)("#16161a")));
ST_5489 = Call(at_49, V.Undef, o_5481, Arr(((V)(15D)), ((V)(1.5)), ((V)(0D))), ((V)("#3a2416")));
PN_5490 = Call(at_49, V.Undef, o_5481, Arr(((V)(15D)), ((V)(5D)), ((V)(0D))), ((V)("#9aa3a8")), ((V)(0.6)), ((V)(1D)));
if (Truthy(BS_5488)) {
double yT_5543 = 0;
V IN_5544 = default;
V TK_5545 = default;
V SH_5546 = default;
V RP_5547 = default;
V GL_5548 = default;
double x0_5549 = 0;
double x1_5550 = 0;
double z0_5551 = 0;
double z1_5552 = 0;
V PQ_5553 = default;
V EN_5554 = default;
yT_5543 = 5D;
IN_5544 = Call(dec_44, V.Undef, BR_18, Lit(ref _sh[357], _ln[357], ((V)(0.95))));
TK_5545 = Call(dec_44, V.Undef, ((V)("#c9a24a")), Lit(ref _sh[358], _ln[358], ((V)(0.9))));
SH_5546 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[359], _ln[359], ((V)(0.07))));
RP_5547 = Call(dec_44, V.Undef, ((V)("#3a3a44")), Lit(ref _sh[360], _ln[360], ((V)(0.6))));
GL_5548 = Call(dec_44, V.Undef, ((V)("#6ac8ff")), Lit(ref _sh[361], _ln[361], ((V)(1D)), ((V)(0.85))));
x0_5549 = (-24.3);
x1_5550 = 0.3;
z0_5551 = (-9.3);
z1_5552 = 9.3;
InvokeC(Arr(Arr(((V)(x0_5549)), ((V)(z0_5551)), ((V)(x1_5550)), ((V)(z0_5551))), Arr(((V)(x1_5550)), ((V)(z0_5551)), ((V)(x1_5550)), ((V)(z1_5552))), Arr(((V)(x1_5550)), ((V)(z1_5552)), ((V)(x0_5549)), ((V)(z1_5552))), Arr(((V)(x0_5549)), ((V)(z1_5552)), ((V)(x0_5549)), ((V)(z0_5551)))), "forEach", ref _mc5491[414], Fn((V _arrowThis5570, int _argc5555, V _a5557, V _a5558, V _a5559, V _a5560, V[] _rest5556) => {
V a_5563 = default;
V b_5565 = default;
V c2_5567 = default;
V d_5569 = default;
{ V _t5561 = ListOf(_a5557);
{ V _t5562 = GetIdx(_t5561, 0D);
a_5563 = _t5562; }
{ V _t5564 = GetIdx(_t5561, 1D);
b_5565 = _t5564; }
{ V _t5566 = GetIdx(_t5561, 2D);
c2_5567 = _t5566; }
{ V _t5568 = GetIdx(_t5561, 3D);
d_5569 = _t5568; }
}
return Call(seg_56, V.Undef, IN_5544, Arr(a_5563, ((V)(yT_5543)), b_5565), Arr(c2_5567, ((V)(yT_5543)), d_5569), Y3_40, ((V)(0.3)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(x0_5549)), ((V)(z0_5551))), Arr(((V)(x1_5550)), ((V)(z0_5551))), Arr(((V)(x0_5549)), ((V)(z1_5552))), Arr(((V)(x1_5550)), ((V)(z1_5552)))), "forEach", ref _mc5491[415], Fn((V _arrowThis5582, int _argc5571, V _a5573, V _a5574, V _a5575, V _a5576, V[] _rest5572) => {
V x_5579 = default;
V z_5581 = default;
{ V _t5577 = ListOf(_a5573);
{ V _t5578 = GetIdx(_t5577, 0D);
x_5579 = _t5578; }
{ V _t5580 = GetIdx(_t5577, 1D);
z_5581 = _t5580; }
}
return Call(spot_46, V.Undef, IN_5544, Arr(x_5579, ((V)(yT_5543)), z_5581), Y3_40, ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(8D)));
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(48D)), Fn((V _arrowThis5590, int _argc5583, V i_5589, V _a5586, V _a5587, V _a5588, V[] _rest5584) => {
double a_5591 = 0;
double l_5592 = 0;
double r0_5593 = 0;
a_5591 = (((ToNum(i_5589) / 48D) * 2D) * PI_17);
l_5592 = (NumTruthy((ToNum(i_5589) % 4D)) ? 0.4 : 0.8);
r0_5593 = 8.4;
Call(seg_56, V.Undef, TK_5545, Arr(((V)(((-12D) + (FdLibm.Cos(a_5591) * r0_5593)))), ((V)(yT_5543)), ((V)((FdLibm.Sin(a_5591) * r0_5593)))), Arr(((V)(((-12D) + (FdLibm.Cos(a_5591) * (r0_5593 + l_5592))))), ((V)(yT_5543)), ((V)((FdLibm.Sin(a_5591) * (r0_5593 + l_5592))))), Y3_40, ((V)((NumTruthy((ToNum(i_5589) % 4D)) ? 0.1 : 0.2))));
return default;
}, 1, "", true));
InvokeC(SH_5546, "poly", ref _mc5491[416], Arr(Arr(((V)((-24D))), ((V)(yT_5543)), ((V)((-2D)))), Arr(((V)((-18D))), ((V)(yT_5543)), ((V)((-9.4)))), Arr(((V)((-14.6))), ((V)(yT_5543)), ((V)((-9.4)))), Arr(((V)((-20.6))), ((V)(yT_5543)), ((V)((-2D))))), Y3_40);
InvokeC(SH_5546, "poly", ref _mc5491[417], Arr(Arr(((V)((-6D))), ((V)(yT_5543)), ((V)(9.4))), Arr(((V)(0D)), ((V)(yT_5543)), ((V)(2D))), Arr(((V)(0.2)), ((V)(yT_5543)), ((V)(4.4))), Arr(((V)((-3.6))), ((V)(yT_5543)), ((V)(9.4)))), Y3_40);
InvokeC(Arr(((V)(2.2)), ((V)(3.2)), ((V)(4.2))), "forEach", ref _mc5491[419], Fn((V _arrowThis5601, int _argc5594, V r_5600, V _a5597, V _a5598, V _a5599, V[] _rest5595) => {
MC[] _mc5611 = _mc;
return InvokeC(RP_5547, "line", ref _mc5611[418], Call(wv_43, V.Undef, ((V)(10D)), FnTup((V _arrowThis5609, int _argc5602, V t_5608, V _a5605, V _a5606, V _a5607, V[] _rest5603) => {
double a_5610 = 0;
a_5610 = (PI_17 + ((ToNum(t_5608) * PI_17) / 2D));
return new Tup(((V)(((-24D) + ((FdLibm.Cos(a_5610) * (-ToNum(r_5600))) * 0.9)))), ((V)(yT_5543)), ((V)((9D + (FdLibm.Sin(a_5610) * ToNum(r_5600))))));
return default;
}, 1, "", true)), Y3_40, ((V)(0.08)));
}, 1, "", true));
InvokeC(Arr(Arr(Z3_41, ((V)(10D)), ((V)(1D))), Arr(Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)((-10D))), ((V)(1D)))), "forEach", ref _mc5491[420], Fn((V _arrowThis5623, int _argc5612, V _a5614, V _a5615, V _a5616, V _a5617, V[] _rest5613) => {
V n_5620 = default;
V z_5622 = default;
{ V _t5618 = ListOf(_a5614);
{ V _t5619 = GetIdx(_t5618, 0D);
n_5620 = _t5619; }
{ V _t5621 = GetIdx(_t5618, 1D);
z_5622 = _t5621; }
}
Call(seg_56, V.Undef, IN_5544, Arr(((V)((-23D))), ((V)(4.2)), z_5622), Arr(((V)((-1D))), ((V)(4.2)), z_5622), n_5620, ((V)(0.25)));
Call(seg_56, V.Undef, GL_5548, Arr(((V)((-22D))), ((V)(0.4)), z_5622), Arr(((V)((-2D))), ((V)(0.4)), z_5622), n_5620, ((V)(0.35)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(X3_39, ((V)(1D))), Arr(Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)((-25D))))), "forEach", ref _mc5491[421], Fn((V _arrowThis5635, int _argc5624, V _a5626, V _a5627, V _a5628, V _a5629, V[] _rest5625) => {
V n_5632 = default;
V x_5634 = default;
{ V _t5630 = ListOf(_a5626);
{ V _t5631 = GetIdx(_t5630, 0D);
n_5632 = _t5631; }
{ V _t5633 = GetIdx(_t5630, 1D);
x_5634 = _t5633; }
}
return Call(seg_56, V.Undef, IN_5544, Arr(x_5634, ((V)(4.2)), ((V)((-8D)))), Arr(x_5634, ((V)(4.2)), ((V)(8D))), n_5632, ((V)(0.25)));
}, 1, "", true));
Call(on_5482, V.Undef, BS_5488, Arr(SH_5546, RP_5547, IN_5544, TK_5545, GL_5548));
PQ_5553 = CallT(on_5482, V.Undef, BS_5488, Arr(Call(box_11, V.Undef, ((V)((-12D))), ((V)(1.1)), ((V)(10D)), ((V)(10D)), ((V)(2.6)), ((V)(0.32)), BR_18, Call(M__24, V.Undef, Lit(ref _sh[362], _ln[362], ((V)(0.2)))))), Z3_41).Get(0);
EN_5554 = Call(dec_44, V.Undef, ((V)("#5a4214")), Lit(ref _sh[363], _ln[363], ((V)(0.85))));
Call(seg_56, V.Undef, EN_5554, Arr(((V)((-15.6))), ((V)(2.9)), ((V)(10.18))), Arr(((V)((-8.4))), ((V)(2.9)), ((V)(10.18))), Z3_41, ((V)(0.26)));
Call(seg_56, V.Undef, EN_5554, Arr(((V)((-14.6))), ((V)(2.1)), ((V)(10.18))), Arr(((V)((-9.4))), ((V)(2.1)), ((V)(10.18))), Z3_41, ((V)(0.16)));
InvokeC(Arr(Arr(((V)((-16.4))), ((V)(1.6))), Arr(((V)((-7.6))), ((V)(1.6))), Arr(((V)((-16.4))), ((V)(3.2))), Arr(((V)((-7.6))), ((V)(3.2)))), "forEach", ref _mc5491[422], Fn((V _arrowThis5647, int _argc5636, V _a5638, V _a5639, V _a5640, V _a5641, V[] _rest5637) => {
V x_5644 = default;
V y_5646 = default;
{ V _t5642 = ListOf(_a5638);
{ V _t5643 = GetIdx(_t5642, 0D);
x_5644 = _t5643; }
{ V _t5645 = GetIdx(_t5642, 1D);
y_5646 = _t5645; }
}
return Call(spot_46, V.Undef, EN_5554, Arr(x_5644, y_5646, ((V)(10.18))), Z3_41, ((V)(0.2)), ((V)(0.2)), ((V)(0D)), ((V)(6D)));
}, 1, "", true));
Call(on_5482, V.Undef, PQ_5553, Arr(EN_5554));
}
if (Truthy(ST_5489)) {
double yT_5648 = 0;
V G1_5649 = default;
V G2_5650 = default;
V HLs_5651 = default;
V PL3_5652 = default;
V EN_5653 = default;
yT_5648 = 3D;
G1_5649 = Call(dec_44, V.Undef, ((V)("#24160c")), Lit(ref _sh[364], _ln[364], ((V)(0.55))));
G2_5650 = Call(dec_44, V.Undef, ((V)("#5a3a22")), Lit(ref _sh[365], _ln[365], ((V)(0.5))));
HLs_5651 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[366], _ln[366], ((V)(0.12))));
InvokeC(Arr(((V)(1.8)), ((V)(3D)), ((V)(4.2)), ((V)(5.4)), ((V)(6.6)), ((V)(7.6))), "forEach", ref _mc5491[424], Fn((V _arrowThis5662, int _argc5654, V r_5660, V i_5661, V _a5658, V _a5659, V[] _rest5655) => {
MC[] _mc5672 = _mc;
return InvokeC((NumTruthy((ToNum(i_5661) % 2D)) ? G2_5650 : G1_5649), "line", ref _mc5672[423], Call(wv_43, V.Undef, ((V)(32D)), FnTup((V _arrowThis5670, int _argc5663, V t_5669, V _a5666, V _a5667, V _a5668, V[] _rest5664) => {
double a_5671 = 0;
a_5671 = ((ToNum(t_5669) * 2D) * PI_17);
return new Tup(((V)((15D + ((FdLibm.Cos(a_5671) * ToNum(r_5660)) * (1D + (0.05 * FdLibm.Sin(ToNum(Add(((V)((a_5671 * 4D))), i_5661))))))))), ((V)(yT_5648)), ((V)(((FdLibm.Sin(a_5671) * ToNum(r_5660)) * (1D + (0.05 * FdLibm.Cos(ToNum(Add(((V)((a_5671 * 3D))), i_5661)))))))));
return default;
}, 1, "", true)), Y3_40, ((V)(0.16)));
}, 2, "", true));
Call(rep_28, V.Undef, ((V)(20D)), Fn((V _arrowThis5680, int _argc5673, V i_5679, V _a5676, V _a5677, V _a5678, V[] _rest5674) => {
return Call(vL_4125, V.Undef, (NumTruthy((ToNum(i_5679) % 2D)) ? G1_5649 : G2_5650), ((V)(15D)), ((V)(0D)), Fn((V _arrowThis5687, int _argc5681, V _a5683, V _a5684, V _a5685, V _a5686, V[] _rest5682) => {
return ((V)(8D));
}, 0, "", true), ((V)(((((ToNum(i_5679) / 20D) * 2D) * PI_17) + (ToNum(Call(R_5483, V.Undef)) * 0.1)))), ((V)(0.2)), ((V)(2.8)), ((V)(0.12)));
}, 1, "", true));
Call(spot_46, V.Undef, HLs_5651, Arr(((V)(12.5)), ((V)(yT_5648)), ((V)((-2.5)))), Y3_40, ((V)(2.4)), ((V)(1.2)), ((V)(0.6)), ((V)(12D)));
Call(on_5482, V.Undef, ST_5489, Arr(G1_5649, G2_5650, HLs_5651));
PL3_5652 = CallT(on_5482, V.Undef, ST_5489, Arr(Call(box_11, V.Undef, ((V)(15D)), ((V)(0.7)), ((V)(7.85)), ((V)(4.4)), ((V)(1.5)), ((V)(0.3)), BR_18, Call(M__24, V.Undef, Lit(ref _sh[367], _ln[367], ((V)(0.2)))))), Z3_41).Get(0);
EN_5653 = Call(dec_44, V.Undef, ((V)("#5a4214")), Lit(ref _sh[368], _ln[368], ((V)(0.85))));
Call(seg_56, V.Undef, EN_5653, Arr(((V)(13.4)), ((V)(1.75)), ((V)(8.18))), Arr(((V)(16.6)), ((V)(1.75)), ((V)(8.18))), Z3_41, ((V)(0.2)));
Call(seg_56, V.Undef, EN_5653, Arr(((V)(13.9)), ((V)(1.2)), ((V)(8.18))), Arr(((V)(16.1)), ((V)(1.2)), ((V)(8.18))), Z3_41, ((V)(0.14)));
Call(on_5482, V.Undef, PL3_5652, Arr(EN_5653));
}
if (Truthy(PN_5490)) {
V BL_5688 = default;
BL_5688 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[369], _ln[369], ((V)(0.4))));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis5696, int _argc5689, V k_5695, V _a5692, V _a5693, V _a5694, V[] _rest5690) => {
return Call(vL_4125, V.Undef, BL_5688, ((V)(15D)), ((V)(0D)), Fn((V _arrowThis5703, int _argc5697, V _a5699, V _a5700, V _a5701, V _a5702, V[] _rest5698) => {
return ((V)(1.4));
}, 0, "", true), ((V)((((PI_17 / 2D) + 0.5) + (ToNum(k_5695) * 0.3)))), ((V)(3.2)), ((V)(6.8)), ((V)(0.1)));
}, 1, "", true));
Call(on_5482, V.Undef, PN_5490, Arr(BL_5688));
}
InvokeC(InvokeC(o_5481, "filter", ref _mc5491[425], Fn((V _arrowThis5765, int _argc5758, V S1_5764, V _a5761, V _a5762, V _a5763, V[] _rest5759) => {
IC[] _ic5766 = _ic;
return ((SEqS(GetC(S1_5764, "col", ref _ic5766[136]), "#4b4a4c") && (!(Truthy(GetC(S1_5764, "par", ref _ic5766[137]))) || SEq(GetC(S1_5764, "par", ref _ic5766[138]), M0_5486))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc5491[426], Fn((V _arrowThis5711, int _argc5704, V S1_5710, V _a5707, V _a5708, V _a5709, V[] _rest5705) => {
Tup L_5712 = default;
V c_5713 = default;
double rx_5714 = 0;
double ry_5715 = 0;
V TH2_5716 = default;
V RS_5717 = default;
V MG_5718 = default;
L_5712 = CallT(bb_48, V.Undef, S1_5710);
c_5713 = Arr(((V)((ToNum(Add(L_5712.Get(0), L_5712.Get(1))) / 2D))), ((V)((ToNum(Add(L_5712.Get(2), L_5712.Get(3))) / 2D))), ((V)((ToNum(Add(L_5712.Get(4), L_5712.Get(5))) / 2D))));
rx_5714 = ((ToNum(L_5712.Get(1)) - ToNum(L_5712.Get(0))) / 2D);
ry_5715 = ((ToNum(L_5712.Get(3)) - ToNum(L_5712.Get(2))) / 2D);
TH2_5716 = Call(dec_44, V.Undef, ((V)("#2a292c")), Lit(ref _sh[370], _ln[370], ((V)(0.65))));
RS_5717 = Call(dec_44, V.Undef, ((V)("#7a4a2a")), Lit(ref _sh[371], _ln[371], ((V)(0.5))));
MG_5718 = Call(dec_44, V.Undef, ((V)("#d5dde2")), Lit(ref _sh[372], _ln[372], ((V)(0.85))));
Call(rep_28, V.Undef, ((V)(Round((rx_5714 * 1.6)))), Fn((V _arrowThis5725, int _argc5719, V _a5721, V _a5722, V _a5723, V _a5724, V[] _rest5720) => {
V p_5726 = default;
V n_5727 = default;
{ V _t5728 = Call(elS_4129, V.Undef, c_5713, ((V)(rx_5714)), ((V)(ry_5715)), ((V)(rx_5714)), Arr(((V)(((ToNum(Call(R_5483, V.Undef)) - 0.5) * 2D))), Add(((V)(0.2)), Call(R_5483, V.Undef)), ((V)(((ToNum(Call(R_5483, V.Undef)) - 0.3) * 2D)))));
{ V _t5729 = ListOf(_t5728);
{ V _t5730 = GetIdx(_t5729, 0D);
p_5726 = _t5730; }
{ V _t5731 = GetIdx(_t5729, 1D);
n_5727 = _t5731; }
} }
Call(spot_46, V.Undef, TH2_5716, p_5726, n_5727, ((V)((rx_5714 * (0.14 + (ToNum(Call(R_5483, V.Undef)) * 0.12))))), ((V)((rx_5714 * (0.1 + (ToNum(Call(R_5483, V.Undef)) * 0.08))))), ((V)((ToNum(Call(R_5483, V.Undef)) * 3D))), ((V)(9D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis5738, int _argc5732, V _a5734, V _a5735, V _a5736, V _a5737, V[] _rest5733) => {
V p_5739 = default;
V n_5740 = default;
{ V _t5741 = Call(elS_4129, V.Undef, c_5713, ((V)(rx_5714)), ((V)(ry_5715)), ((V)(rx_5714)), Arr(((V)(((ToNum(Call(R_5483, V.Undef)) - 0.5) * 2D))), ((V)((ToNum(Call(R_5483, V.Undef)) * 0.8))), Add(((V)(0.4)), Call(R_5483, V.Undef))));
{ V _t5742 = ListOf(_t5741);
{ V _t5743 = GetIdx(_t5742, 0D);
p_5739 = _t5743; }
{ V _t5744 = GetIdx(_t5742, 1D);
n_5740 = _t5744; }
} }
Call(spot_46, V.Undef, RS_5717, p_5739, n_5740, ((V)((0.3 + (ToNum(Call(R_5483, V.Undef)) * 0.4)))), ((V)((0.2 + (ToNum(Call(R_5483, V.Undef)) * 0.3)))), ((V)((ToNum(Call(R_5483, V.Undef)) * 3D))), ((V)(7D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis5751, int _argc5745, V _a5747, V _a5748, V _a5749, V _a5750, V[] _rest5746) => {
V p_5752 = default;
V n_5753 = default;
{ V _t5754 = Call(elS_4129, V.Undef, c_5713, ((V)(rx_5714)), ((V)(ry_5715)), ((V)(rx_5714)), Arr(((V)(((-0.4) + (ToNum(Call(R_5483, V.Undef)) - 0.5)))), ((V)((0.8 + (ToNum(Call(R_5483, V.Undef)) * 0.4)))), ((V)((0.2 + (ToNum(Call(R_5483, V.Undef)) - 0.5))))));
{ V _t5755 = ListOf(_t5754);
{ V _t5756 = GetIdx(_t5755, 0D);
p_5752 = _t5756; }
{ V _t5757 = GetIdx(_t5755, 1D);
n_5753 = _t5757; }
} }
Call(spot_46, V.Undef, MG_5718, p_5752, n_5753, ((V)(0.12)), ((V)(0.08)), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
Call(on_5482, V.Undef, S1_5710, Arr(TH2_5716, RS_5717, MG_5718));
return default;
}, 1, "", true));
return o_5481;
return default;
}, 1, "build", true), Arr(Object_assign(NewObj(0).V, L0_5459, Lit(ref _sh[376], _ln[376], Fn((V _arrowThis5774, int _argc5767, V P_5773, V _a5770, V _a5771, V _a5772, V[] _rest5768) => {
MC[] _mc5781 = _mc;
V o_5775 = default;
V on_5776 = default;
V SP_5777 = default;
V c_5778 = default;
double r_5779 = 0;
V R_5780 = default;
o_5775 = InvokeC(L0_5459, "build", ref _mc5781[427], P_5773);
on_5776 = Call(glue_31, V.Undef, o_5775);
SP_5777 = GetI(o_5775, 0);
c_5778 = Arr(((V)((-12D))), ((V)(14D)), ((V)(0D)));
r_5779 = 5.4;
R_5780 = Call(R0_30, V.Undef, ((V)("chrono25s")));
if (Truthy(SP_5777)) {
V ML_5782 = default;
V EQ_5783 = default;
V TK_5784 = default;
V STr_5785 = default;
V HL_5786 = default;
V gp_5787 = default;
ML_5782 = Call(dec_44, V.Undef, ((V)("#9aa3aa")), Lit(ref _sh[373], _ln[373], ((V)(0.8))));
EQ_5783 = Call(dec_44, V.Undef, GOLD_4117);
TK_5784 = Call(dec_44, V.Undef, ((V)("#6a4a12")));
STr_5785 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[374], _ln[374], ((V)(0.85))));
HL_5786 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[375], _ln[375], ((V)(0.5))));
gp_5787 = FnTup((V _arrowThis5795, int _argc5788, V d_5794, V _a5791, V _a5792, V _a5793, V[] _rest5789) => {
d_5794 = Call(nz_38, V.Undef, d_5794);
return new Tup(Call(add_34, V.Undef, c_5778, Call(mul_36, V.Undef, d_5794, ((V)((r_5779 + 0.02))))), d_5794);
return default;
}, 1, "", true);
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis5803, int _argc5796, V m_5802, V _a5799, V _a5800, V _a5801, V[] _rest5797) => {
MC[] _mc5822 = _mc;
double ph_5804 = 0;
V Q_5805 = default;
ph_5804 = ((ToNum(m_5802) * PI_17) / 6D);
Q_5805 = Call(wv_43, V.Undef, ((V)(24D)), FnTup((V _arrowThis5813, int _argc5806, V t_5812, V _a5809, V _a5810, V _a5811, V[] _rest5807) => {
return CallT(gp_5787, V.Undef, Arr(((V)((FdLibm.Sin((ToNum(t_5812) * PI_17)) * FdLibm.Cos(ph_5804)))), ((V)(FdLibm.Cos((ToNum(t_5812) * PI_17)))), ((V)((FdLibm.Sin((ToNum(t_5812) * PI_17)) * FdLibm.Sin(ph_5804))))));
}, 1, "", true));
InvokeC(ML_5782, "line", ref _mc5822[430], InvokeC(Q_5805, "map", ref _mc5822[428], Fn((V _arrowThis5821, int _argc5814, V q_5820, V _a5817, V _a5818, V _a5819, V[] _rest5815) => {
return GetI(q_5820, 0);
}, 1, "", true)), InvokeC(Q_5805, "map", ref _mc5822[429], Fn((V _arrowThis5830, int _argc5823, V q_5829, V _a5826, V _a5827, V _a5828, V[] _rest5824) => {
return GetI(q_5829, 1);
}, 1, "", true)), ((V)(0.1)));
return default;
}, 1, "", true));
{
V Q_5831 = default;
Q_5831 = Call(wv_43, V.Undef, ((V)(40D)), FnTup((V _arrowThis5839, int _argc5832, V t_5838, V _a5835, V _a5836, V _a5837, V[] _rest5833) => {
return CallT(gp_5787, V.Undef, Arr(((V)(FdLibm.Cos(((ToNum(t_5838) * 2D) * PI_17)))), ((V)(0D)), ((V)(FdLibm.Sin(((ToNum(t_5838) * 2D) * PI_17))))));
}, 1, "", true));
InvokeC(EQ_5783, "line", ref _mc5781[433], InvokeC(Q_5831, "map", ref _mc5781[431], Fn((V _arrowThis5847, int _argc5840, V q_5846, V _a5843, V _a5844, V _a5845, V[] _rest5841) => {
return GetI(q_5846, 0);
}, 1, "", true)), InvokeC(Q_5831, "map", ref _mc5781[432], Fn((V _arrowThis5855, int _argc5848, V q_5854, V _a5851, V _a5852, V _a5853, V[] _rest5849) => {
return GetI(q_5854, 1);
}, 1, "", true)), ((V)(0.45)));
}
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis5863, int _argc5856, V i_5862, V _a5859, V _a5860, V _a5861, V[] _rest5857) => {
MC[] _mc5870 = _mc;
double a_5864 = 0;
V p1_5865 = default;
V n1_5866 = default;
V p2_5867 = default;
a_5864 = (((ToNum(i_5862) / 12D) * 2D) * PI_17);
{ Tup _t5868 = CallT(gp_5787, V.Undef, Arr(((V)(FdLibm.Cos(a_5864))), ((V)(0.14)), ((V)(FdLibm.Sin(a_5864))))).Listed();
p1_5865 = _t5868.Get(0);
n1_5866 = _t5868.Get(1);
}
{ Tup _t5869 = CallT(gp_5787, V.Undef, Arr(((V)(FdLibm.Cos(a_5864))), ((V)((-0.14))), ((V)(FdLibm.Sin(a_5864))))).Listed();
p2_5867 = _t5869.Get(0);
}
InvokeC(TK_5784, "line", ref _mc5870[434], Arr(p1_5865, p2_5867), Arr(n1_5866, n1_5866), ((V)(0.16)));
return default;
}, 1, "", true));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis5877, int _argc5871, V _a5873, V _a5874, V _a5875, V _a5876, V[] _rest5872) => {
V p_5878 = default;
V n_5879 = default;
{ Tup _t5880 = CallT(gp_5787, V.Undef, Arr(((V)(((ToNum(Call(R_5780, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_5780, V.Undef)) - 0.3) * 2D))), ((V)(((ToNum(Call(R_5780, V.Undef)) - 0.5) * 2D))))).Listed();
p_5878 = _t5880.Get(0);
n_5879 = _t5880.Get(1);
}
Call(spot_46, V.Undef, STr_5785, p_5878, n_5879, ((V)(0.12)), ((V)(0.12)), ((V)(0D)), ((V)(5D)));
return default;
}, 0, "", true));
{
V p_5881 = default;
V n_5882 = default;
{ Tup _t5883 = CallT(gp_5787, V.Undef, Arr(((V)((-0.45))), ((V)(0.75)), ((V)(0.5)))).Listed();
p_5881 = _t5883.Get(0);
n_5882 = _t5883.Get(1);
}
Call(spot_46, V.Undef, HL_5786, p_5881, n_5882, ((V)(1.3)), ((V)(0.8)), ((V)(0.6)), ((V)(12D)));
}
Call(on_5776, V.Undef, SP_5777, Arr(ML_5782, EQ_5783, TK_5784, STr_5785, HL_5786));
}
return o_5775;
return default;
}, 1, "build", true))))));
return default;
}, 1, "", true), ref _ic58[139]);
SetC(N_16, "pothos25", Fn((V _arrowThis5891, int _argc5884, V S_5890, V _a5887, V _a5888, V _a5889, V[] _rest5885) => {
MC[] _mc5895 = _mc;
V B_5892 = default;
V rC_5893 = default;
double fr_5894 = 0;
B_5892 = InvokeC(N_16, "flora", ref _mc5895[435], Lit(ref _sh[378], _ln[378], ((V)("pothos"))));
rC_5893 = Fn((V _arrowThis5903, int _argc5896, V y_5902, V _a5899, V _a5900, V _a5901, V[] _rest5897) => {
return ((V)((10D * (0.8 + ((0.2 * (ToNum(y_5902) - 1D)) / 14D)))));
}, 1, "", true);
fr_5894 = (PI_17 / 2D);
return Object_assign(NewObj(0).V, B_5892, Lit(ref _sh[398], _ln[398], Fn((V _arrowThis5910, int _argc5904, V _a5906, V _a5907, V _a5908, V _a5909, V[] _rest5905) => {
MC[] _mc5917 = _mc;
V o_5911 = default;
V on_5912 = default;
V R_5913 = default;
V SA0_5914 = default;
V C_5915 = default;
V SO_5916 = default;
o_5911 = Arr();
on_5912 = Call(glue_31, V.Undef, o_5911);
R_5913 = Call(R0_30, V.Undef, ((V)("pothos25")));
SA0_5914 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(11.6)), ((V)(1D)), ((V)("#f6f1e8")), Call(PL_27, V.Undef, Lit(ref _sh[379], _ln[379], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(1D)), ((V)(0D)), ((V)(1D)))))));
PushC(o_5911, ref _mc5917[436], SA0_5914);
{
V PK_5918 = default;
V PK2_5919 = default;
V PD_5920 = default;
V PDh_5921 = default;
V YL_5922 = default;
V YLv_5923 = default;
V BRw_5924 = default;
V DT_5925 = default;
PK_5918 = Call(dec_44, V.Undef, ((V)("#e86f8a")));
PK2_5919 = Call(dec_44, V.Undef, ((V)("#f6c2cc")));
PD_5920 = Call(dec_44, V.Undef, ((V)("#8fb0c4")), Lit(ref _sh[380], _ln[380], ((V)(0.32))));
PDh_5921 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[381], _ln[381], ((V)(0.35))));
YL_5922 = Call(dec_44, V.Undef, ((V)("#d8c45a")));
YLv_5923 = Call(dec_44, V.Undef, ((V)("#a8943a")), Lit(ref _sh[382], _ln[382], ((V)(0.8))));
BRw_5924 = Call(dec_44, V.Undef, ((V)("#9a6a3a")));
DT_5925 = Call(dec_44, V.Undef, ((V)("#8a7a60")), Lit(ref _sh[383], _ln[383], ((V)(0.25))));
Call(ringY_51, V.Undef, PK_5918, ((V)(0D)), ((V)(0D)), ((V)(10.6)), ((V)(1D)), ((V)(1.1)), ((V)(48D)));
Call(ringY_51, V.Undef, PK2_5919, ((V)(0D)), ((V)(0D)), ((V)(9.4)), ((V)(1D)), ((V)(0.35)), ((V)(48D)));
Call(speck_55, V.Undef, DT_5925, ((V)(16D)), FnTup((V _arrowThis5934, int _argc5926, V u_5932, V v_5933, V _a5930, V _a5931, V[] _rest5927) => {
double a_5935 = 0;
double r_5936 = 0;
a_5935 = ((ToNum(u_5932) * 2D) * PI_17);
r_5936 = (8.4 + (ToNum(v_5933) * 2.8));
return new Tup(((V)((FdLibm.Cos(a_5935) * r_5936))), ((V)(1D)), ((V)((FdLibm.Sin(a_5935) * r_5936))));
return default;
}, 2, "", true), Y3_40, ((V)(0.15)), ((V)(0.4)), R_5913);
InvokeC(PD_5920, "poly", ref _mc5917[437], Call(elP_45, V.Undef, Arr(((V)(6.2)), ((V)(1D)), ((V)(6.4))), X3_39, Z3_41, ((V)(3.2)), ((V)(2D)), ((V)(18D))), Y3_40);
Call(spot_46, V.Undef, PDh_5921, Arr(((V)(5.6)), ((V)(1D)), ((V)(6D))), Y3_40, ((V)(0.9)), ((V)(0.3)), ((V)(0.4)), ((V)(10D)));
Call(heart_4128, V.Undef, YL_5922, ((V)((-7.4))), ((V)(1D)), ((V)(5.8)), ((V)(1.5)), ((V)(0.6)));
Call(seg_56, V.Undef, YLv_5923, Arr(((V)(((-7.4) + (FdLibm.Sin(0.6) * 1.3)))), ((V)(1D)), ((V)((5.8 - (FdLibm.Cos(0.6) * 1.3))))), Arr(((V)(((-7.4) - (FdLibm.Sin(0.6) * 1.1)))), ((V)(1D)), ((V)((5.8 + (FdLibm.Cos(0.6) * 1.1))))), Y3_40, ((V)(0.1)));
Call(heart_4128, V.Undef, BRw_5924, ((V)(8.2)), ((V)(1D)), ((V)((-6D))), ((V)(1.2)), ((V)(2.4)));
Call(on_5912, V.Undef, SA0_5914, Arr(PK_5918, PK2_5919, DT_5925, PD_5920, PDh_5921, YL_5922, YLv_5923, BRw_5924));
}
C_5915 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(10D)), ((V)(14D)), ((V)("#f4f2ec")), Call(PL_27, V.Undef, Lit(ref _sh[384], _ln[384], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D)))))));
PushC(o_5911, ref _mc5917[438], C_5915);
{
V LB_5937 = default;
V WH_5938 = default;
V RDs_5939 = default;
V GRs_5940 = default;
V SD_5941 = default;
V TB_5942 = default;
V RB_5943 = default;
V DR_5944 = default;
V TP_5945 = default;
V CK_5946 = default;
V FO_5947 = default;
V FOh_5948 = default;
V HO_5949 = default;
V NUT_5950 = default;
V BC_5951 = default;
V WD_5952 = default;
V PRc_5953 = default;
V RS_5954 = default;
double bk_5955 = 0;
LB_5937 = Call(dec_44, V.Undef, ((V)("#f3a6b6")));
WH_5938 = Call(dec_44, V.Undef, ((V)("#ffffff")));
RDs_5939 = Call(dec_44, V.Undef, ((V)("#e0303e")));
GRs_5940 = Call(dec_44, V.Undef, ((V)("#4f9a3a")));
SD_5941 = Call(dec_44, V.Undef, ((V)("#ffe58a")));
TB_5942 = Call(dec_44, V.Undef, ((V)("#c83a5a")));
RB_5943 = Call(dec_44, V.Undef, ((V)("#e2ded4")), Lit(ref _sh[385], _ln[385], ((V)(0.9))));
DR_5944 = Call(dec_44, V.Undef, ((V)("#8a7a5a")), Lit(ref _sh[386], _ln[386], ((V)(0.2))));
TP_5945 = Call(dec_44, V.Undef, ((V)("#f2e8b0")), Lit(ref _sh[387], _ln[387], ((V)(0.45))));
CK_5946 = Call(dec_44, V.Undef, ((V)("#9a958c")), Lit(ref _sh[388], _ln[388], ((V)(0.9))));
FO_5947 = Call(dec_44, V.Undef, ((V)("#c9ced3")));
FOh_5948 = Call(dec_44, V.Undef, ((V)("#ffffff")), Lit(ref _sh[389], _ln[389], ((V)(0.75))));
HO_5949 = Call(dec_44, V.Undef, ((V)("#3a3028")), Lit(ref _sh[390], _ln[390], ((V)(0.85))));
NUT_5950 = Call(dec_44, V.Undef, ((V)("#ffffff")));
BC_5951 = Call(dec_44, V.Undef, ((V)("#2a2a2e")));
WD_5952 = Call(dec_44, V.Undef, ((V)("#bcd8e4")), Lit(ref _sh[391], _ln[391], ((V)(0.35))));
PRc_5953 = Call(dec_44, V.Undef, ((V)("#ff8a2a")));
RS_5954 = Call(dec_44, V.Undef, ((V)("#e8e2d6")), Lit(ref _sh[392], _ln[392], ((V)(0.9))));
Call(rep_28, V.Undef, ((V)(28D)), Fn((V _arrowThis5963, int _argc5956, V i_5962, V _a5959, V _a5960, V _a5961, V[] _rest5957) => {
return Call(vL_4125, V.Undef, RB_5943, ((V)(0D)), ((V)(0D)), rC_5893, ((V)((((ToNum(i_5962) / 28D) * 2D) * PI_17))), ((V)(1.3)), ((V)(3.6)), ((V)(0.14)));
}, 1, "", true));
Call(band3_4126, V.Undef, DR_5944, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(1.05)), ((V)(1.8)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(24D)));
Call(band3_4126, V.Undef, LB_5937, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(4D)), ((V)(12.2)), ((V)(0.55)), ((V)(((2D * PI_17) - 0.25))), ((V)(30D)));
InvokeC(Arr(Arr(((V)((-0.05))), ((V)(6D))), Arr(((V)(0.25)), ((V)(9.4)))), "forEach", ref _mc5917[439], Fn((V _arrowThis5975, int _argc5964, V _a5966, V _a5967, V _a5968, V _a5969, V[] _rest5965) => {
V a_5972 = default;
V y_5974 = default;
{ V _t5970 = ListOf(_a5966);
{ V _t5971 = GetIdx(_t5970, 0D);
a_5972 = _t5971; }
{ V _t5973 = GetIdx(_t5970, 1D);
y_5974 = _t5973; }
}
return Call(spotC_4127, V.Undef, RS_5954, ((V)(0D)), ((V)(0D)), rC_5893, a_5972, y_5974, ((V)(1.2)), ((V)(0.6)));
}, 1, "", true));
InvokeC(WH_5938, "line", ref _mc5917[440], Call(wv_43, V.Undef, ((V)(10D)), Fn((V _arrowThis5983, int _argc5976, V t_5982, V _a5979, V _a5980, V _a5981, V[] _rest5977) => {
double y_5984 = 0;
y_5984 = (4D + (8.2 * ToNum(t_5982)));
return Call(cP_4122, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5985(y_5984))), ((V)((0.55 + (0.05 * FdLibm.Sin((ToNum(t_5982) * 40D)))))), ((V)(y_5984)));
return default;
}, 1, "", true)), Call(cN_42, V.Undef, ((V)(0.58))), ((V)(0.24)));
InvokeC(WH_5938, "line", ref _mc5917[441], Call(wv_43, V.Undef, ((V)(36D)), Fn((V _arrowThis5993, int _argc5986, V t_5992, V _a5989, V _a5990, V _a5991, V[] _rest5987) => {
double a_5994 = 0;
a_5994 = (0.62 + (ToNum(t_5992) * ((2D * PI_17) - 0.95)));
return Call(cP_4122, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5985(10.8))), ((V)(a_5994)), ((V)((10.8 + (0.35 * FdLibm.Sin((a_5994 * 6D)))))));
return default;
}, 1, "", true)), Call(wv_43, V.Undef, ((V)(36D)), FnTup((V _arrowThis6002, int _argc5995, V t_6001, V _a5998, V _a5999, V _a6000, V[] _rest5996) => {
return CallT(cN_42, V.Undef, ((V)((0.62 + (ToNum(t_6001) * ((2D * PI_17) - 0.95))))));
}, 1, "", true)), ((V)(0.7)));
InvokeC(Arr(((V)((fr_5894 - 0.6))), ((V)((fr_5894 + 0.34))), ((V)((fr_5894 + 1.25))), ((V)((fr_5894 + 2.3))), ((V)((fr_5894 + 3.4)))), "forEach", ref _mc5917[443], Fn((V _arrowThis6010, int _argc6003, V a_6009, V _a6006, V _a6007, V _a6008, V[] _rest6004) => {
MC[] _mc6023 = _mc;
Call(spotC_4127, V.Undef, RDs_5939, ((V)(0D)), ((V)(0D)), rC_5893, a_6009, ((V)(6.2)), ((V)(1.1)), ((V)(1.35)));
Call(spotC_4127, V.Undef, GRs_5940, ((V)(0D)), ((V)(0D)), rC_5893, a_6009, ((V)(7.55)), ((V)(0.8)), ((V)(0.35)));
InvokeC(Arr(Arr(((V)((-0.04))), ((V)(6.6))), Arr(((V)(0.04)), ((V)(6.1))), Arr(((V)(0D)), ((V)(5.5)))), "forEach", ref _mc6023[442], Fn((V _arrowThis6022, int _argc6011, V _a6013, V _a6014, V _a6015, V _a6016, V[] _rest6012) => {
V da_6019 = default;
V y_6021 = default;
{ V _t6017 = ListOf(_a6013);
{ V _t6018 = GetIdx(_t6017, 0D);
da_6019 = _t6018; }
{ V _t6020 = GetIdx(_t6017, 1D);
y_6021 = _t6020; }
}
return Call(spotC_4127, V.Undef, SD_5941, ((V)(0D)), ((V)(0D)), rC_5893, Add(a_6009, da_6019), y_6021, ((V)(0.12)), ((V)(0.16)));
}, 1, "", true));
return default;
}, 1, "", true));
Call(spotC_4127, V.Undef, WH_5938, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(fr_5894)), ((V)(8.8)), ((V)(2.4)), ((V)(1D)));
Call(ringL_4124, V.Undef, TB_5942, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(8.9)), ((V)(0.36)), ((V)((fr_5894 - 0.17))), ((V)((fr_5894 + 0.17))), ((V)(6D)));
Call(ringL_4124, V.Undef, TB_5942, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(8.35)), ((V)(0.16)), ((V)((fr_5894 - 0.12))), ((V)((fr_5894 + 0.12))), ((V)(4D)));
bk_5955 = ((3D * PI_17) / 2D);
Call(band3_4126, V.Undef, NUT_5950, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(5D)), ((V)(10D)), ((V)((bk_5955 - 0.4))), ((V)((bk_5955 + 0.4))), ((V)(4D)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis6031, int _argc6024, V i_6030, V _a6027, V _a6028, V _a6029, V[] _rest6025) => {
return Call(ringL_4124, V.Undef, BC_5951, ((V)(0D)), ((V)(0D)), rC_5893, ((V)((5.6 + (ToNum(i_6030) * 0.75)))), ((V)((Truthy(i_6030) ? 0.1 : 0.22))), ((V)((bk_5955 - 0.32))), ((V)(((bk_5955 + 0.32) - ((ToNum(i_6030) % 2D) * 0.12)))), ((V)(4D)));
}, 1, "", true));
Call(band3_4126, V.Undef, NUT_5950, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(5D)), ((V)(7.8)), ((V)((bk_5955 + 0.6))), ((V)((bk_5955 + 0.95))), ((V)(3D)));
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis6039, int _argc6032, V i_6038, V _a6035, V _a6036, V _a6037, V[] _rest6033) => {
return Call(vL_4125, V.Undef, BC_5951, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(((bk_5955 + 0.63) + (ToNum(i_6038) * 0.027)))), ((V)(5.4)), ((V)(7.4)), ((V)((NumTruthy((ToNum(i_6038) % 3D)) ? 0.06 : 0.12))));
}, 1, "", true));
Call(spotC_4127, V.Undef, PRc_5953, ((V)(0D)), ((V)(0D)), rC_5893, ((V)((fr_5894 + 0.95))), ((V)(2.6)), ((V)(1.3)), ((V)(0.8)));
Call(ringL_4124, V.Undef, WH_5938, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(2.6)), ((V)(0.18)), ((V)((fr_5894 + 0.88))), ((V)((fr_5894 + 1.02))), ((V)(3D)));
InvokeC(CK_5946, "line", ref _mc5917[444], Call(wv_43, V.Undef, ((V)(6D)), Fn((V _arrowThis6047, int _argc6040, V t_6046, V _a6043, V _a6044, V _a6045, V[] _rest6041) => {
return Call(cP_4122, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5985((8.6 + (5D * ToNum(t_6046)))))), ((V)(((fr_5894 + 1.55) + (0.05 * FdLibm.Sin((ToNum(t_6046) * 12D)))))), ((V)((8.6 + (5D * ToNum(t_6046))))));
}, 1, "", true)), Call(cN_42, V.Undef, ((V)((fr_5894 + 1.55)))), ((V)(0.14)));
Call(band3_4126, V.Undef, TP_5945, ((V)(0D)), ((V)(0D)), rC_5893, ((V)(9.4)), ((V)(12.8)), ((V)((fr_5894 + 1.4))), ((V)((fr_5894 + 1.72))), ((V)(3D)));
InvokeC(FO_5947, "poly", ref _mc5917[446], InvokeC(Arr(Arr(((V)((fr_5894 - 1.25))), ((V)(15D))), Arr(((V)((fr_5894 - 0.7))), ((V)(15D))), Arr(((V)((fr_5894 - 0.82))), ((V)(13.6))), Arr(((V)((fr_5894 - 0.98))), ((V)(12.4))), Arr(((V)((fr_5894 - 1.12))), ((V)(13.4)))), "map", ref _mc5917[445], Fn((V _arrowThis6059, int _argc6048, V _a6050, V _a6051, V _a6052, V _a6053, V[] _rest6049) => {
V a_6056 = default;
V y_6058 = default;
{ V _t6054 = ListOf(_a6050);
{ V _t6055 = GetIdx(_t6054, 0D);
a_6056 = _t6055; }
{ V _t6057 = GetIdx(_t6054, 1D);
y_6058 = _t6057; }
}
return Call(cP_4122, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5985(ToNum(y_6058)))), a_6056, y_6058);
}, 1, "", true)), Call(cN_42, V.Undef, ((V)((fr_5894 - 1D)))));
InvokeC(FOh_5948, "line", ref _mc5917[447], Arr(Call(cP_4122, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5985(14.6))), ((V)((fr_5894 - 1.1))), ((V)(14.6))), Call(cP_4122, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H5985(13.4))), ((V)((fr_5894 - 0.95))), ((V)(13.4)))), Call(cN_42, V.Undef, ((V)((fr_5894 - 1D)))), ((V)(0.12)));
InvokeC(Arr(((V)((fr_5894 + 0.5))), ((V)((fr_5894 - 0.2))), ((V)((fr_5894 + 1.1)))), "forEach", ref _mc5917[448], Fn((V _arrowThis6067, int _argc6060, V a_6066, V _a6063, V _a6064, V _a6065, V[] _rest6061) => {
return Call(spotC_4127, V.Undef, HO_5949, ((V)(0D)), ((V)(0D)), rC_5893, a_6066, ((V)(1.7)), ((V)(0.3)), ((V)(0.3)));
}, 1, "", true));
Call(vL_4125, V.Undef, WD_5952, ((V)(0D)), ((V)(0D)), rC_5893, ((V)((fr_5894 + 0.7))), ((V)(1.4)), ((V)(6D)), ((V)(0.3)));
Call(on_5912, V.Undef, C_5915, Arr(RB_5943, DR_5944, LB_5937, RS_5954, WH_5938, RDs_5939, GRs_5940, SD_5941, TB_5942, NUT_5950, BC_5951, PRc_5953, TP_5945, CK_5946, FO_5947, FOh_5948, HO_5949, WD_5952));
}
Call(on_5912, V.Undef, C_5915, Arr(Call(band_29, V.Undef, ((V)(0D)), ((V)(14.4)), ((V)(0D)), ((V)(10.1)), ((V)(0.6)), ((V)("#ffffff")), Call(PL_27, V.Undef, Lit(ref _sh[393], _ln[393], ((V)(28D)))))));
SO_5916 = CallT(on_5912, V.Undef, C_5915, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(14.92)), ((V)(0D)), ((V)(9.5)), ((V)(0.16)), ((V)("#4a3020")), Lit(ref _sh[394], _ln[394], ((V)(26D)))))).Get(0);
{
V PE_6068 = default;
V DK_6069 = default;
V Y2_6070 = default;
double yS_6071 = 0;
V disk_6072 = default;
PE_6068 = Call(dec_44, V.Undef, ((V)("#f2f0ea")));
DK_6069 = Call(dec_44, V.Undef, ((V)("#2e1c10")), Lit(ref _sh[395], _ln[395], ((V)(0.7))));
Y2_6070 = Call(dec_44, V.Undef, ((V)("#c9b04a")));
yS_6071 = 15.08;
disk_6072 = FnTup((V _arrowThis6081, int _argc6073, V u_6079, V v_6080, V _a6077, V _a6078, V[] _rest6074) => {
double a_6082 = 0;
double r_6083 = 0;
a_6082 = ((ToNum(u_6079) * 2D) * PI_17);
r_6083 = (System.Math.Sqrt(ToNum(v_6080)) * 9D);
return new Tup(((V)((FdLibm.Cos(a_6082) * r_6083))), ((V)(yS_6071)), ((V)((FdLibm.Sin(a_6082) * r_6083))));
return default;
}, 2, "", true);
Call(speck_55, V.Undef, DK_6069, ((V)(40D)), disk_6072, Y3_40, ((V)(0.3)), ((V)(0.8)), R_5913);
Call(speck_55, V.Undef, PE_6068, ((V)(26D)), disk_6072, Y3_40, ((V)(0.15)), ((V)(0.32)), R_5913);
Call(heart_4128, V.Undef, Y2_6070, ((V)((-3.4))), ((V)(yS_6071)), ((V)(4.2)), ((V)(1.6)), ((V)(2.2)));
Call(on_5912, V.Undef, SO_5916, Arr(DK_6069, PE_6068, Y2_6070, Call(rod_22, V.Undef, Arr(((V)(3.2)), ((V)(yS_6071)), ((V)((-2.4)))), Arr(((V)(6.4)), ((V)((yS_6071 + 6.4))), ((V)((-5D)))), ((V)(0.42)), ((V)("#f6a0b4")), Call(PL_27, V.Undef, Lit(ref _sh[396], _ln[396], ((V)(8D))))), Call(ball_13, V.Undef, ((V)(6.5)), ((V)((yS_6071 + 6.6))), ((V)((-5.1))), ((V)(0.6)), ((V)("#f6a0b4")), Call(PL_27, V.Undef, Lit(ref _sh[397], _ln[397], ((V)(3D)), ((V)(8D)), ((V)(0.6)))))));
}
return o_5911;
return default;
}, 0, "build", true)));
return default;
}, 1, "", true), ref _ic58[140]);
SetC(N_16, "terra25", Fn((V _arrowThis6091, int _argc6084, V S_6090, V _a6087, V _a6088, V _a6089, V[] _rest6085) => {
MC[] _mc6102 = _mc;
IC[] _ic6103 = _ic;
V B_6092 = default;
V L0_6093 = default;
double GY_6094 = 0;
double GR_6095 = 0;
double GS_6096 = 0;
V gH_6097 = default;
double OC_6098 = 0;
double OR_6099 = 0;
double LX_6100 = 0;
double LZ_6101 = 0;
B_6092 = InvokeC(N_16, "flora", ref _mc6102[449], Lit(ref _sh[399], _ln[399], ((V)("terrarium"))));
L0_6093 = GetI(GetC(B_6092, "layers", ref _ic6103[141]), 0);
GY_6094 = 40.5;
GR_6095 = 15.6;
GS_6096 = 0.16;
gH_6097 = Fn((V _arrowThis6112, int _argc6104, V x_6110, V z_6111, V _a6108, V _a6109, V[] _rest6105) => {
return ((V)(((GY_6094 + ((GR_6095 * GS_6096) * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_6110) * ToNum(x_6110)) + (ToNum(z_6111) * ToNum(z_6111))) / (GR_6095 * GR_6095))))))) + 0.05)));
}, 2, "", true);
OC_6098 = 37D;
OR_6099 = 32D;
LX_6100 = (-9D);
LZ_6101 = 6.5;
return Object_assign(NewObj(0).V, B_6092, Lit(ref _sh[441], _ln[441], ((V)(64D)), ((V)(56D)), Fn((V _arrowThis6119, int _argc6113, V _a6115, V _a6116, V _a6117, V _a6118, V[] _rest6114) => {
MC[] _mc6125 = _mc;
V o_6120 = default;
V on_6121 = default;
V B1_6122 = default;
V B2_6123 = default;
V EM_6124 = default;
o_6120 = Arr();
on_6121 = Call(glue_31, V.Undef, o_6120);
B1_6122 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(15D)), ((V)(2D)), ((V)("#23252b")), Call(M__24, V.Undef, Lit(ref _sh[400], _ln[400], ((V)(30D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(0.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D)))))));
B2_6123 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(12.6)), ((V)(1.6)), ((V)("#3a3d44")), Call(M__24, V.Undef, Lit(ref _sh[401], _ln[401], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.6)), ((V)(0D)), ((V)(0.94)))))));
InvokeC(o_6120, "push", ref _mc6125[450], B1_6122, B2_6123);
{
V WA_6126 = default;
V WAh_6127 = default;
V RU_6128 = default;
V BRu_6129 = default;
WA_6126 = Call(dec_44, V.Undef, ((V)("#4fb8e8")), Lit(ref _sh[402], _ln[402], ((V)(0.55))));
WAh_6127 = Call(dec_44, V.Undef, ((V)("#d8f4ff")), Lit(ref _sh[403], _ln[403], ((V)(0.5))));
RU_6128 = Call(dec_44, V.Undef, ((V)("#6ac8ff")), Lit(ref _sh[404], _ln[404], ((V)(1D)), ((V)(0.8))));
BRu_6129 = Call(dec_44, V.Undef, ((V)("#8a9098")), Lit(ref _sh[405], _ln[405], ((V)(0.5))));
Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis6137, int _argc6130, V i_6136, V _a6133, V _a6134, V _a6135, V[] _rest6131) => {
return Call(vL_4125, V.Undef, BRu_6129, ((V)(0D)), ((V)(0D)), Fn((V _arrowThis6144, int _argc6138, V _a6140, V _a6141, V _a6142, V _a6143, V[] _rest6139) => {
return ((V)(15D));
}, 0, "", true), ((V)((((ToNum(i_6136) / 30D) * 2D) * PI_17))), ((V)(0.3)), ((V)(1.8)), ((V)(0.08)));
}, 1, "", true));
InvokeC(WA_6126, "line", ref _mc6125[451], Call(wv_43, V.Undef, ((V)(48D)), FnTup((V _arrowThis6152, int _argc6145, V t_6151, V _a6148, V _a6149, V _a6150, V[] _rest6146) => {
return new Tup(((V)((FdLibm.Cos(((ToNum(t_6151) * 2D) * PI_17)) * 13.8))), ((V)(2D)), ((V)((FdLibm.Sin(((ToNum(t_6151) * 2D) * PI_17)) * 13.8))));
}, 1, "", true)), Y3_40, ((V)(1.7)));
Call(ringY_51, V.Undef, WAh_6127, ((V)(0D)), ((V)(0D)), ((V)(13.3)), ((V)(2D)), ((V)(0.15)), ((V)(48D)));
Call(ringY_51, V.Undef, WAh_6127, ((V)(0.4)), ((V)(0.2)), ((V)(14.3)), ((V)(2D)), ((V)(0.1)), ((V)(40D)));
Call(rep_28, V.Undef, ((V)(16D)), Fn((V _arrowThis6160, int _argc6153, V i_6159, V _a6156, V _a6157, V _a6158, V[] _rest6154) => {
double a_6161 = 0;
a_6161 = (((ToNum(i_6159) / 16D) * 2D) * PI_17);
Call(ringL_4124, V.Undef, RU_6128, ((V)(0D)), ((V)(0D)), Fn((V _arrowThis6168, int _argc6162, V _a6164, V _a6165, V _a6166, V _a6167, V[] _rest6163) => {
return ((V)(15D));
}, 0, "", true), ((V)(1.05)), ((V)(0.22)), ((V)((a_6161 - 0.08))), ((V)((a_6161 + 0.08))), ((V)(3D)));
Call(vL_4125, V.Undef, RU_6128, ((V)(0D)), ((V)(0D)), Fn((V _arrowThis6175, int _argc6169, V _a6171, V _a6172, V _a6173, V _a6174, V[] _rest6170) => {
return ((V)(15D));
}, 0, "", true), ((V)((a_6161 + (NumTruthy((ToNum(i_6159) % 2D)) ? 0.05 : (-0.05))))), ((V)(0.7)), ((V)(1.4)), ((V)(0.14)));
return default;
}, 1, "", true));
Call(on_6121, V.Undef, B1_6122, Arr(BRu_6129, WA_6126, WAh_6127, RU_6128));
}
{
V BT_6176 = default;
BT_6176 = Call(dec_44, V.Undef, ((V)("#9aa3aa")), Lit(ref _sh[406], _ln[406], ((V)(0.9))));
Call(rep_28, V.Undef, ((V)(8D)), Fn((V _arrowThis6184, int _argc6177, V i_6183, V _a6180, V _a6181, V _a6182, V[] _rest6178) => {
double a_6185 = 0;
a_6185 = ((((ToNum(i_6183) / 8D) * 2D) * PI_17) + 0.2);
Call(spot_46, V.Undef, BT_6176, Arr(((V)((FdLibm.Cos(a_6185) * 11D))), ((V)(3.6)), ((V)((FdLibm.Sin(a_6185) * 11D)))), Y3_40, ((V)(0.35)), ((V)(0.35)), ((V)(0D)), ((V)(6D)));
return default;
}, 1, "", true));
Call(on_6121, V.Undef, B2_6123, Arr(BT_6176));
}
EM_6124 = CallT(on_6121, V.Undef, B2_6123, Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(3.6)), ((V)(0D)), ((V)(9.6)), ((V)(0.25)), ((V)("#6ac8ff")), Call(em_4111, V.Undef, Lit(ref _sh[407], _ln[407], ((V)(26D))))))).Get(0);
{
V RI_6186 = default;
V HX_6187 = default;
double yT_6188 = 0;
RI_6186 = Call(dec_44, V.Undef, ((V)("#e8fbff")), Lit(ref _sh[408], _ln[408], ((V)(1D)), ((V)(0.7))));
HX_6187 = Call(dec_44, V.Undef, ((V)("#2a8ac8")), Lit(ref _sh[409], _ln[409], ((V)(1D)), ((V)(0.6))));
yT_6188 = 3.85;
Call(rep_28, V.Undef, ((V)(12D)), Fn((V _arrowThis6196, int _argc6189, V i_6195, V _a6192, V _a6193, V _a6194, V[] _rest6190) => {
double a_6197 = 0;
a_6197 = (((ToNum(i_6195) / 12D) * 2D) * PI_17);
Call(seg_56, V.Undef, HX_6187, Arr(((V)((FdLibm.Cos(a_6197) * 3.2))), ((V)(yT_6188)), ((V)((FdLibm.Sin(a_6197) * 3.2)))), Arr(((V)((FdLibm.Cos(a_6197) * 8D))), ((V)(yT_6188)), ((V)((FdLibm.Sin(a_6197) * 8D)))), Y3_40, ((V)(0.14)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(3D)), ((V)(5.6)), ((V)(8.2))), "forEach", ref _mc6125[452], Fn((V _arrowThis6205, int _argc6198, V r_6204, V _a6201, V _a6202, V _a6203, V[] _rest6199) => {
return Call(ringY_51, V.Undef, RI_6186, ((V)(0D)), ((V)(0D)), r_6204, ((V)(yT_6188)), ((V)(0.22)), ((V)(36D)));
}, 1, "", true));
Call(on_6121, V.Undef, EM_6124, Arr(HX_6187, RI_6186));
}
return o_6120;
return default;
}, 0, "build", true), Arr(Object_assign(NewObj(0).V, L0_6093, Lit(ref _sh[439], _ln[439], Fn((V _arrowThis6212, int _argc6206, V _a6208, V _a6209, V _a6210, V _a6211, V[] _rest6207) => {
MC[] _mc6252 = _mc;
V o_6213 = default;
V on_6214 = default;
V R_6215 = default;
V RK_6216 = default;
V SO_6217 = default;
V GRb_6218 = default;
V r1_6219 = default;
V r2_6220 = default;
V r3_6221 = default;
o_6213 = Arr();
on_6214 = Call(glue_31, V.Undef, o_6213);
R_6215 = Call(R0_30, V.Undef, ((V)("terra25i")));
RK_6216 = Call(ball_13, V.Undef, ((V)(0D)), ((V)(26.4)), ((V)(0D)), ((V)(12D)), ((V)("#7a6a5a")), Lit(ref _sh[410], _ln[410], ((V)(0.55)), ((V)(6D)), ((V)(18D))));
SO_6217 = Call(cyl_12, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(0D)), ((V)(15.2)), ((V)(5D)), ((V)("#6e5a44")), Lit(ref _sh[411], _ln[411], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))));
GRb_6218 = Call(ball_13, V.Undef, ((V)(0D)), ((V)(GY_6094)), ((V)(0D)), ((V)(GR_6095)), ((V)("#5a8f3a")), Lit(ref _sh[412], _ln[412], ((V)(GS_6096)), ((V)(3D)), ((V)(22D))));
r1_6219 = Call(ball_13, V.Undef, ((V)((-5D))), ((V)(15D)), ((V)(2.5)), ((V)(5.6)), ((V)("#6a5a4a")), Lit(ref _sh[413], _ln[413], ((V)(0.75)), ((V)(5D)), ((V)(14D))));
r2_6220 = Call(ball_13, V.Undef, ((V)(6D)), ((V)(15.6)), ((V)((-2D))), ((V)(5D)), ((V)("#5a4a3a")), Lit(ref _sh[414], _ln[414], ((V)(0.8)), ((V)(5D)), ((V)(12D))));
r3_6221 = Call(ball_13, V.Undef, ((V)(0.4)), ((V)(8.2)), ((V)(0.4)), ((V)(2.6)), ((V)("#4e4034")), Lit(ref _sh[415], _ln[415], ((V)(4D)), ((V)(10D))));
Invoke(o_6213, "push", RK_6216, SO_6217, GRb_6218, r1_6219, r2_6220, r3_6221);
{
V rK_6222 = default;
V S1_6223 = default;
V S2_6224 = default;
V MS_6225 = default;
V MD_6226 = default;
rK_6222 = Fn((V _arrowThis6234, int _argc6227, V y_6233, V _a6230, V _a6231, V _a6232, V[] _rest6228) => {
return ((V)((12D * System.Math.Sqrt(Max(0.02, (1D - Pow(((ToNum(y_6233) - 26.4) / 6.6), 2D)))))));
}, 1, "", true);
S1_6223 = Call(dec_44, V.Undef, ((V)("#5a4a3c")), Lit(ref _sh[416], _ln[416], ((V)(0.6))));
S2_6224 = Call(dec_44, V.Undef, ((V)("#9a8a78")), Lit(ref _sh[417], _ln[417], ((V)(0.5))));
MS_6225 = Call(dec_44, V.Undef, ((V)("#5f9a3e")), Lit(ref _sh[418], _ln[418], ((V)(0.85))));
MD_6226 = Call(dec_44, V.Undef, ((V)("#3f6f2e")), Lit(ref _sh[419], _ln[419], ((V)(0.8))));
InvokeC(Arr(((V)(21.5)), ((V)(23.6)), ((V)(25.8)), ((V)(28D)), ((V)(30.2))), "forEach", ref _mc6252[453], Fn((V _arrowThis6243, int _argc6235, V y_6241, V i_6242, V _a6239, V _a6240, V[] _rest6236) => {
return Call(ringL_4124, V.Undef, (NumTruthy((ToNum(i_6242) % 2D)) ? S2_6224 : S1_6223), ((V)(0D)), ((V)(0D)), rK_6222, y_6241, ((V)(0.24)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(36D)), Fn((V _arrowThis6251, int _argc6244, V a_6250, V _a6247, V _a6248, V _a6249, V[] _rest6245) => {
return ((V)((0.4 * FdLibm.Sin(ToNum(Add(((V)((ToNum(a_6250) * 3D))), y_6241))))));
}, 1, "", true));
}, 2, "", true));
Call(rep_28, V.Undef, ((V)(14D)), Fn((V _arrowThis6260, int _argc6253, V i_6259, V _a6256, V _a6257, V _a6258, V[] _rest6254) => {
double a_6261 = 0;
a_6261 = ((((ToNum(i_6259) / 14D) * 2D) * PI_17) + (ToNum(Call(R_6215, V.Undef)) * 0.3));
Call(spotC_4127, V.Undef, MS_6225, ((V)(0D)), ((V)(0D)), rK_6222, ((V)(a_6261)), ((V)(31.6)), Add(((V)(1.4)), Call(R_6215, V.Undef)), ((V)(0.6)));
if (NumTruthy((ToNum(i_6259) % 2D))) {
Call(vL_4125, V.Undef, MD_6226, ((V)(0D)), ((V)(0D)), rK_6222, ((V)((a_6261 + 0.05))), ((V)((28.4 + (ToNum(Call(R_6215, V.Undef)) * 1.4)))), ((V)(31.4)), ((V)(0.35)));
}
return default;
}, 1, "", true));
Call(on_6214, V.Undef, RK_6216, Arr(S1_6223, S2_6224, MD_6226, MS_6225));
}
InvokeC(Arr(Arr(r1_6219, Arr(((V)((-5D))), ((V)(15D)), ((V)(2.5))), ((V)(5.6)), ((V)(4.2))), Arr(r2_6220, Arr(((V)(6D)), ((V)(15.6)), ((V)((-2D)))), ((V)(5D)), ((V)(4D)))), "forEach", ref _mc6252[454], Fn((V _arrowThis6277, int _argc6262, V _a6264, V _a6265, V _a6266, V _a6267, V[] _rest6263) => {
V S1_6278 = default;
V MS_6279 = default;
V Sr_6270 = default;
V c_6272 = default;
V rx_6274 = default;
V ry_6276 = default;
{ V _t6268 = ListOf(_a6264);
{ V _t6269 = GetIdx(_t6268, 0D);
Sr_6270 = _t6269; }
{ V _t6271 = GetIdx(_t6268, 1D);
c_6272 = _t6271; }
{ V _t6273 = GetIdx(_t6268, 2D);
rx_6274 = _t6273; }
{ V _t6275 = GetIdx(_t6268, 3D);
ry_6276 = _t6275; }
}
S1_6278 = Call(dec_44, V.Undef, ((V)("#3e3228")), Lit(ref _sh[420], _ln[420], ((V)(0.5))));
MS_6279 = Call(dec_44, V.Undef, ((V)("#5f9a3e")), Lit(ref _sh[421], _ln[421], ((V)(0.75))));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis6286, int _argc6280, V _a6282, V _a6283, V _a6284, V _a6285, V[] _rest6281) => {
V p_6287 = default;
V n_6288 = default;
{ V _t6289 = Call(elS_4129, V.Undef, c_6272, rx_6274, ry_6276, rx_6274, Arr(((V)(((ToNum(Call(R_6215, V.Undef)) - 0.5) * 2D))), ((V)(((ToNum(Call(R_6215, V.Undef)) - 0.6) * 1.6))), ((V)(((ToNum(Call(R_6215, V.Undef)) - 0.5) * 2D)))));
{ V _t6290 = ListOf(_t6289);
{ V _t6291 = GetIdx(_t6290, 0D);
p_6287 = _t6291; }
{ V _t6292 = GetIdx(_t6290, 1D);
n_6288 = _t6292; }
} }
Call(spot_46, V.Undef, S1_6278, p_6287, n_6288, ((V)((0.4 + (ToNum(Call(R_6215, V.Undef)) * 0.5)))), ((V)(0.25)), ((V)((ToNum(Call(R_6215, V.Undef)) * 3D))), ((V)(6D)));
return default;
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis6299, int _argc6293, V _a6295, V _a6296, V _a6297, V _a6298, V[] _rest6294) => {
V p_6300 = default;
V n_6301 = default;
{ V _t6302 = Call(elS_4129, V.Undef, c_6272, rx_6274, ry_6276, rx_6274, Arr(((V)(((ToNum(Call(R_6215, V.Undef)) - 0.5) * 2D))), ((V)(0.7)), ((V)(((ToNum(Call(R_6215, V.Undef)) - 0.5) * 2D)))));
{ V _t6303 = ListOf(_t6302);
{ V _t6304 = GetIdx(_t6303, 0D);
p_6300 = _t6304; }
{ V _t6305 = GetIdx(_t6303, 1D);
n_6301 = _t6305; }
} }
Call(spot_46, V.Undef, MS_6279, p_6300, n_6301, ((V)(0.8)), ((V)(0.4)), ((V)((ToNum(Call(R_6215, V.Undef)) * 3D))), ((V)(7D)));
return default;
}, 0, "", true));
Call(on_6214, V.Undef, Sr_6270, Arr(S1_6278, MS_6279));
return default;
}, 1, "", true));
Call(on_6214, V.Undef, r2_6220, Arr(Call(rod_22, V.Undef, Arr(((V)(9.6)), ((V)(14.6)), ((V)((-3.4)))), Arr(((V)(12.4)), ((V)(13.4)), ((V)((-4.6)))), ((V)(0.7)), ((V)("#b07aff")), Call(em_4111, V.Undef, Lit(ref _sh[422], _ln[422], ((V)(6D))))), Call(rod_22, V.Undef, Arr(((V)(9.2)), ((V)(13D)), ((V)((-2.4)))), Arr(((V)(11.4)), ((V)(11.2)), ((V)((-2.8)))), ((V)(0.5)), ((V)("#d0a8ff")), Call(em_4111, V.Undef, Lit(ref _sh[423], _ln[423], ((V)(6D))))), Call(rod_22, V.Undef, Arr(((V)(8.8)), ((V)(15.8)), ((V)((-4.4)))), Arr(((V)(10.4)), ((V)(17.2)), ((V)((-5.6)))), ((V)(0.45)), ((V)("#9a6aff")), Call(em_4111, V.Undef, Lit(ref _sh[424], _ln[424], ((V)(6D)))))), Arr(((V)(0.9)), ((V)(0D)), ((V)((-0.42)))));
Call(on_6214, V.Undef, r3_6221, Call(pipe_23, V.Undef, Arr(Arr(((V)(0.4)), ((V)(5.8)), ((V)(0.4))), Arr(((V)(0.9)), ((V)(4.9)), ((V)(1D))), Arr(((V)(0.6)), ((V)(4.2)), ((V)(1.6)))), ((V)(0.16)), ((V)("#5a3e28")), Lit(ref _sh[425], _ln[425], ((V)(4D)))));
Call(on_6214, V.Undef, r1_6219, Call(pipe_23, V.Undef, Arr(Arr(((V)((-6D))), ((V)(10.9)), ((V)(4.5))), Arr(((V)((-6.6))), ((V)(8.4)), ((V)(5.4))), Arr(((V)((-6.2))), ((V)(6.6)), ((V)(6.2)))), ((V)(0.14)), ((V)("#5a3e28")), Lit(ref _sh[426], _ln[426], ((V)(4D)))));
{
V rS_6306 = default;
V PB_6307 = default;
V RT_6308 = default;
V FR_6309 = default;
rS_6306 = Fn((V _arrowThis6317, int _argc6310, V y_6316, V _a6313, V _a6314, V _a6315, V[] _rest6311) => {
return ((V)((15.2 * (0.72 + ((0.28 * (ToNum(y_6316) - 33D)) / 5D)))));
}, 1, "", true);
PB_6307 = Call(dec_44, V.Undef, ((V)("#4a3a2a")), Lit(ref _sh[427], _ln[427], ((V)(0.75))));
RT_6308 = Call(dec_44, V.Undef, ((V)("#3a2a1a")), Lit(ref _sh[428], _ln[428], ((V)(0.6))));
FR_6309 = Call(dec_44, V.Undef, ((V)("#4f8a36")));
Call(rep_28, V.Undef, ((V)(30D)), Fn((V _arrowThis6324, int _argc6318, V _a6320, V _a6321, V _a6322, V _a6323, V[] _rest6319) => {
return Call(spotC_4127, V.Undef, PB_6307, ((V)(0D)), ((V)(0D)), rS_6306, ((V)(((ToNum(Call(R_6215, V.Undef)) * 2D) * PI_17))), ((V)((33.6 + (ToNum(Call(R_6215, V.Undef)) * 3.4)))), ((V)(0.28)), ((V)(0.22)));
}, 0, "", true));
Call(rep_28, V.Undef, ((V)(10D)), Fn((V _arrowThis6331, int _argc6325, V _a6327, V _a6328, V _a6329, V _a6330, V[] _rest6326) => {
MC[] _mc6343 = _mc;
double a_6332 = 0;
a_6332 = ((ToNum(Call(R_6215, V.Undef)) * 2D) * PI_17);
InvokeC(RT_6308, "line", ref _mc6343[455], Call(wv_43, V.Undef, ((V)(4D)), Fn((V _arrowThis6340, int _argc6333, V t_6339, V _a6336, V _a6337, V _a6338, V[] _rest6334) => {
double y_6341 = 0;
y_6341 = (34D + (ToNum(t_6339) * 3D));
return Call(cP_4122, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(H6342(y_6341))), ((V)((a_6332 + (0.06 * FdLibm.Sin((ToNum(t_6339) * 6D)))))), ((V)(y_6341)));
return default;
}, 1, "", true)), Call(cN_42, V.Undef, ((V)(a_6332))), ((V)(0.12)));
return default;
}, 0, "", true));
Call(ringL_4124, V.Undef, FR_6309, ((V)(0D)), ((V)(0D)), rS_6306, ((V)(37.6)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_17))), ((V)(48D)), Fn((V _arrowThis6351, int _argc6344, V a_6350, V _a6347, V _a6348, V _a6349, V[] _rest6345) => {
return ((V)((0.25 * FdLibm.Sin((ToNum(a_6350) * 9D)))));
}, 1, "", true));
Call(on_6214, V.Undef, SO_6217, Arr(PB_6307, RT_6308, FR_6309));
}
{
V top_6352 = default;
V LG_6353 = default;
V DG_6354 = default;
V GV_6355 = default;
V STn_6356 = default;
V PO_6357 = default;
V POh_6358 = default;
V LP_6359 = default;
V FLc_6360 = default;
V okP_6361 = default;
double h_6362 = 0;
V WN_6363 = default;
V LB_6364 = default;
top_6352 = FnTup((V _arrowThis6373, int _argc6365, V x_6371, V z_6372, V _a6369, V _a6370, V[] _rest6366) => {
return new Tup(x_6371, Call(gH_6097, V.Undef, x_6371, z_6372), z_6372);
}, 2, "", true);
LG_6353 = Call(dec_44, V.Undef, ((V)("#7ab84a")), Lit(ref _sh[429], _ln[429], ((V)(0.7))));
DG_6354 = Call(dec_44, V.Undef, ((V)("#3f6f2e")), Lit(ref _sh[430], _ln[430], ((V)(0.6))));
GV_6355 = Call(dec_44, V.Undef, ((V)("#e2dccd")));
STn_6356 = Call(dec_44, V.Undef, ((V)("#b8b3aa")));
PO_6357 = Call(dec_44, V.Undef, ((V)("#3a8ac0")), Lit(ref _sh[431], _ln[431], ((V)(0.9))));
POh_6358 = Call(dec_44, V.Undef, ((V)("#cdefff")), Lit(ref _sh[432], _ln[432], ((V)(0.6))));
LP_6359 = Call(dec_44, V.Undef, ((V)("#6fae46")));
FLc_6360 = InvokeC(Arr(((V)("#ffffff")), ((V)("#f6a0b4")), ((V)("#ffe066"))), "map", ref _mc6252[456], Fn((V _arrowThis6381, int _argc6374, V c_6380, V _a6377, V _a6378, V _a6379, V[] _rest6375) => {
return Call(dec_44, V.Undef, c_6380);
}, 1, "", true));
okP_6361 = Fn((V _arrowThis6390, int _argc6382, V x_6388, V z_6389, V _a6386, V _a6387, V[] _rest6383) => {
return ((((Hypot((ToNum(x_6388) - 10.2), (ToNum(z_6389) - 5.2)) > 3.6) && (Hypot((ToNum(x_6388) - LX_6100), (ToNum(z_6389) - LZ_6101)) > 2.6)) && (Hypot(ToNum(x_6388), ToNum(z_6389)) > 3D)) ? V.True : V.False);
}, 2, "", true);
Call(speck_55, V.Undef, LG_6353, ((V)(80D)), FnTup((V _arrowThis6399, int _argc6391, V u_6397, V v_6398, V _a6395, V _a6396, V[] _rest6392) => {
double a_6400 = 0;
double r_6401 = 0;
double x_6402 = 0;
double z_6403 = 0;
a_6400 = ((ToNum(u_6397) * 2D) * PI_17);
r_6401 = (System.Math.Sqrt(ToNum(v_6398)) * 14.8);
x_6402 = (FdLibm.Cos(a_6400) * r_6401);
z_6403 = (FdLibm.Sin(a_6400) * r_6401);
return (Truthy(Call(okP_6361, V.Undef, ((V)(x_6402)), ((V)(z_6403)))) ? CallT(top_6352, V.Undef, ((V)(x_6402)), ((V)(z_6403))) : Tup.Of(V.Null));
return default;
}, 2, "", true), Y3_40, ((V)(0.15)), ((V)(0.42)), R_6215);
Call(speck_55, V.Undef, DG_6354, ((V)(50D)), FnTup((V _arrowThis6412, int _argc6404, V u_6410, V v_6411, V _a6408, V _a6409, V[] _rest6405) => {
double a_6413 = 0;
double r_6414 = 0;
double x_6415 = 0;
double z_6416 = 0;
a_6413 = ((ToNum(u_6410) * 2D) * PI_17);
r_6414 = (System.Math.Sqrt(ToNum(v_6411)) * 14.8);
x_6415 = (FdLibm.Cos(a_6413) * r_6414);
z_6416 = (FdLibm.Sin(a_6413) * r_6414);
return (Truthy(Call(okP_6361, V.Undef, ((V)(x_6415)), ((V)(z_6416)))) ? CallT(top_6352, V.Undef, ((V)(x_6415)), ((V)(z_6416))) : Tup.Of(V.Null));
return default;
}, 2, "", true), Y3_40, ((V)(0.15)), ((V)(0.4)), R_6215);
Call(rep_28, V.Undef, ((V)(28D)), Fn((V _arrowThis6424, int _argc6417, V i_6423, V _a6420, V _a6421, V _a6422, V[] _rest6418) => {
double t_6425 = 0;
double x_6426 = 0;
double z_6427 = 0;
t_6425 = (ToNum(i_6423) / 27D);
x_6426 = (((-12D) + (13D * t_6425)) + ((ToNum(Call(R_6215, V.Undef)) - 0.5) * 1.2));
z_6427 = (((9D - (11D * t_6425)) + (2D * FdLibm.Sin(((t_6425 * PI_17) * 2D)))) + ((ToNum(Call(R_6215, V.Undef)) - 0.5) * 1.2));
if ((Hypot(x_6426, z_6427) > 2.6)) {
Call(spot_46, V.Undef, GV_6355, Call(top_6352, V.Undef, ((V)(x_6426)), ((V)(z_6427))), Y3_40, ((V)((0.3 + (ToNum(Call(R_6215, V.Undef)) * 0.15)))), ((V)(0.24)), ((V)((ToNum(Call(R_6215, V.Undef)) * 3D))), ((V)(6D)));
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-8.6))), ((V)(1.4))), Arr(((V)((-5D))), ((V)((-1.6)))), Arr(((V)((-1.6))), ((V)((-3.4))))), "forEach", ref _mc6252[457], Fn((V _arrowThis6439, int _argc6428, V _a6430, V _a6431, V _a6432, V _a6433, V[] _rest6429) => {
V x_6436 = default;
V z_6438 = default;
{ V _t6434 = ListOf(_a6430);
{ V _t6435 = GetIdx(_t6434, 0D);
x_6436 = _t6435; }
{ V _t6437 = GetIdx(_t6434, 1D);
z_6438 = _t6437; }
}
return Call(spot_46, V.Undef, STn_6356, Call(top_6352, V.Undef, x_6436, z_6438), Y3_40, ((V)(1D)), ((V)(0.75)), x_6436, ((V)(10D)));
}, 1, "", true));
InvokeC(PO_6357, "poly", ref _mc6252[458], Call(elP_45, V.Undef, Call(top_6352, V.Undef, ((V)(10.2)), ((V)(5.2))), X3_39, Z3_41, ((V)(2.8)), ((V)(2D)), ((V)(18D))), Y3_40);
Call(spot_46, V.Undef, POh_6358, Call(top_6352, V.Undef, ((V)(9.4)), ((V)(4.6))), Y3_40, ((V)(1.1)), ((V)(0.35)), ((V)(0.3)), ((V)(10D)));
Call(spot_46, V.Undef, LP_6359, Call(top_6352, V.Undef, ((V)(11.2)), ((V)(5.6))), Y3_40, ((V)(0.6)), ((V)(0.5)), ((V)(0D)), ((V)(8D)));
Call(spot_46, V.Undef, LP_6359, Call(top_6352, V.Undef, ((V)(9.6)), ((V)(6.2))), Y3_40, ((V)(0.45)), ((V)(0.4)), ((V)(0D)), ((V)(8D)));
Call(spot_46, V.Undef, GetI(FLc_6360, 1), Call(top_6352, V.Undef, ((V)(11.1)), ((V)(5.5))), Y3_40, ((V)(0.22)), ((V)(0.22)), ((V)(0D)), ((V)(6D)));
Call(rep_28, V.Undef, ((V)(22D)), Fn((V _arrowThis6447, int _argc6440, V i_6446, V _a6443, V _a6444, V _a6445, V[] _rest6441) => {
double a_6448 = 0;
double r_6449 = 0;
double x_6450 = 0;
double z_6451 = 0;
a_6448 = ((ToNum(Call(R_6215, V.Undef)) * 2D) * PI_17);
r_6449 = (4D + (ToNum(Call(R_6215, V.Undef)) * 10.5));
x_6450 = (FdLibm.Cos(a_6448) * r_6449);
z_6451 = (FdLibm.Sin(a_6448) * r_6449);
if (Truthy(Call(okP_6361, V.Undef, ((V)(x_6450)), ((V)(z_6451))))) {
Call(spot_46, V.Undef, GetIdx(FLc_6360, (ToNum(i_6446) % 3D)), Call(top_6352, V.Undef, ((V)(x_6450)), ((V)(z_6451))), Y3_40, ((V)(0.2)), ((V)(0.2)), ((V)(0D)), ((V)(6D)));
}
return default;
}, 1, "", true));
Call(on_6214, V.Undef, GRb_6218, InvokeC(Arr(DG_6354, LG_6353, GV_6355, STn_6356, PO_6357, POh_6358, LP_6359), "concat", ref _mc6252[459], FLc_6360));
h_6362 = (ToNum(Call(gH_6097, V.Undef, ((V)(LX_6100)), ((V)(LZ_6101)))) - 0.05);
WN_6363 = Call(dec_44, V.Undef, ((V)("#ffb85a")), Lit(ref _sh[433], _ln[433], ((V)(1D)), ((V)(0.95))));
LB_6364 = Call(box_11, V.Undef, ((V)(LX_6100)), ((V)((h_6362 + 2.9))), ((V)(LZ_6101)), ((V)(1.9)), ((V)(1.5)), ((V)(1.9)), ((V)("#a8a399")), Lit(ref _sh[434], _ln[434], ((V)(0.3))));
Call(on_6214, V.Undef, GRb_6218, Arr(Call(cyl_12, V.Undef, ((V)(LX_6100)), ((V)((h_6362 - 0.1))), ((V)(LZ_6101)), ((V)(1.3)), ((V)(0.6)), ((V)("#9a958c")), Lit(ref _sh[435], _ln[435], ((V)(8D)))), Call(box_11, V.Undef, ((V)(LX_6100)), ((V)((h_6362 + 0.5))), ((V)(LZ_6101)), ((V)(0.9)), ((V)(2.4)), ((V)(0.9)), ((V)("#a8a399")), Lit(ref _sh[436], _ln[436], ((V)(0.2)))), LB_6364));
InvokeC(Arr(Arr(Z3_41, ((V)(0D)), ((V)(0.96))), Arr(Call(mul_36, V.Undef, Z3_41, ((V)((-1D)))), ((V)(0D)), ((V)((-0.96)))), Arr(X3_39, ((V)(0.96)), ((V)(0D))), Arr(Call(mul_36, V.Undef, X3_39, ((V)((-1D)))), ((V)((-0.96))), ((V)(0D)))), "forEach", ref _mc6252[461], Fn((V _arrowThis6465, int _argc6452, V _a6454, V _a6455, V _a6456, V _a6457, V[] _rest6453) => {
MC[] _mc6468 = _mc;
V c_6466 = default;
V u_6467 = default;
V n_6460 = default;
V dx_6462 = default;
V dz_6464 = default;
{ V _t6458 = ListOf(_a6454);
{ V _t6459 = GetIdx(_t6458, 0D);
n_6460 = _t6459; }
{ V _t6461 = GetIdx(_t6458, 1D);
dx_6462 = _t6461; }
{ V _t6463 = GetIdx(_t6458, 2D);
dz_6464 = _t6463; }
}
c_6466 = Arr(Add(((V)(LX_6100)), dx_6462), ((V)((h_6362 + 3.65))), Add(((V)(LZ_6101)), dz_6464));
u_6467 = ((System.Math.Abs(ToNum(GetI(n_6460, 0))) > 0.5) ? Z3_41 : X3_39);
InvokeC(WN_6363, "poly", ref _mc6468[460], Arr(Call(add_34, V.Undef, c_6466, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_6467, ((V)((-0.45)))), Arr(((V)(0D)), ((V)((-0.45))), ((V)(0D))))), Call(add_34, V.Undef, c_6466, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_6467, ((V)(0.45))), Arr(((V)(0D)), ((V)((-0.45))), ((V)(0D))))), Call(add_34, V.Undef, c_6466, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_6467, ((V)(0.45))), Arr(((V)(0D)), ((V)(0.45)), ((V)(0D))))), Call(add_34, V.Undef, c_6466, Call(add_34, V.Undef, Call(mul_36, V.Undef, u_6467, ((V)((-0.45)))), Arr(((V)(0D)), ((V)(0.45)), ((V)(0D)))))), n_6460);
return default;
}, 1, "", true));
Call(on_6214, V.Undef, LB_6364, Arr(WN_6363));
Call(on_6214, V.Undef, GRb_6218, Arr(Call(cyl_12, V.Undef, ((V)(LX_6100)), ((V)((h_6362 + 4.4))), ((V)(LZ_6101)), ((V)(2.2)), ((V)(1D)), ((V)("#8a857c")), Lit(ref _sh[437], _ln[437], ((V)(6D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.3)), ((V)(0D)), ((V)(1.05))), Arr(((V)(1D)), ((V)(0D)), ((V)(0.25)))))), Call(ball_13, V.Undef, ((V)(LX_6100)), ((V)((h_6362 + 5.6))), ((V)(LZ_6101)), ((V)(0.35)), ((V)("#8a857c")), Lit(ref _sh[438], _ln[438], ((V)(3D)), ((V)(6D))))));
}
return o_6213;
return default;
}, 0, "build", true)))), Fn((V _arrowThis6476, int _argc6469, V c_6475, V _a6472, V _a6473, V _a6474, V[] _rest6470) => {
MC[] _mc6486 = _mc;
IC[] _ic6487 = _ic;
V F_6477 = default;
V k_6478 = default;
V q_6479 = default;
double Rr_6480 = 0;
V lq_6481 = default;
V pq_6482 = default;
V mv_6483 = default;
V orb_6484 = default;
V bb0_6485 = default;
F_6477 = InvokeC(B_6092, "fx", ref _mc6486[462], c_6475);
k_6478 = GetC(c_6475, "k", ref _ic6487[142]);
q_6479 = InvokeC(c_6475, "p", ref _mc6486[463], ((V)(0D)), ((V)(OC_6098)), ((V)(0D)));
Rr_6480 = (OR_6099 * ToNum(k_6478));
lq_6481 = InvokeC(c_6475, "p", ref _mc6486[464], ((V)(LX_6100)), Add(Call(gH_6097, V.Undef, ((V)(LX_6100)), ((V)(LZ_6101))), ((V)(3.6))), ((V)(LZ_6101)));
pq_6482 = InvokeC(c_6475, "p", ref _mc6486[465], ((V)(10.2)), Call(gH_6097, V.Undef, ((V)(10.2)), ((V)(5.2))), ((V)(5.2)));
mv_6483 = Call(atS_4116, V.Undef, ((V)("translate")), ((V)("0 0;0 -4;0 0")), ((V)(4D)));
orb_6484 = ((V)(JsStrBuf.Begin().S("<g>").V(mv_6483).S("<ellipse cx=\"").V(Call(f1_4107, V.Undef, GetI(lq_6481, 0))).S("\" cy=\"").V(Call(f1_4107, V.Undef, GetI(lq_6481, 1))).S("\" rx=\"").V(Call(f1_4107, V.Undef, ((V)((4D * ToNum(k_6478)))))).S("\" ry=\"").V(Call(f1_4107, V.Undef, ((V)((4D * ToNum(k_6478)))))).S("\" fill=\"url(#q25lg)\">").V(Call(an_4110, V.Undef, ((V)("opacity")), ((V)("0.55;0.9;0.6;0.85;0.55")), ((V)(2.2)))).S("</ellipse>").S("<ellipse cx=\"").V(Call(f1_4107, V.Undef, GetI(pq_6482, 0))).S("\" cy=\"").V(Call(f1_4107, V.Undef, GetI(pq_6482, 1))).S("\" rx=\"").V(Call(f1_4107, V.Undef, ((V)((1.4 * ToNum(k_6478)))))).S("\" ry=\"").V(Call(f1_4107, V.Undef, ((V)(((1.4 * ToNum(k_6478)) * ToNum(GetC(X_9, "SA", ref _ic6487[143]))))))).S("\" fill=\"none\" stroke=\"#e8fbff\" stroke-width=\"").V(Call(f1_4107, V.Undef, ((V)((0.18 * ToNum(k_6478)))))).S("\">").V(Call(an_4110, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_4107, V.Undef, ((V)((0.6 * ToNum(k_6478)))))).S(";").V(Call(f1_4107, V.Undef, ((V)((2.6 * ToNum(k_6478)))))).End())), ((V)(2.4)))).V(Call(an_4110, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_4107, V.Undef, ((V)(((0.6 * ToNum(k_6478)) * ToNum(GetC(X_9, "SA", ref _ic6487[144]))))))).S(";").V(Call(f1_4107, V.Undef, ((V)(((2.6 * ToNum(k_6478)) * ToNum(GetC(X_9, "SA", ref _ic6487[145]))))))).End())), ((V)(2.4)))).V(Call(an_4110, V.Undef, ((V)("opacity")), ((V)("0.9;0")), ((V)(2.4)))).S("</ellipse>").S("<circle cx=\"").V(Call(f1_4107, V.Undef, GetI(q_6479, 0))).S("\" cy=\"").V(Call(f1_4107, V.Undef, GetI(q_6479, 1))).S("\" r=\"").V(Call(f1_4107, V.Undef, ((V)(Rr_6480)))).S("\" fill=\"url(#q25orb)\" stroke=\"#dff6ff\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(f1_4107, V.Undef, ((V)((0.35 * ToNum(k_6478)))))).S("\"/>").S("<path d=\"M").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_6479, 0)) - (Rr_6480 * 0.78)))))).S(" ").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_6479, 1)) - (Rr_6480 * 0.3)))))).S("A").V(Call(f1_4107, V.Undef, ((V)((Rr_6480 * 0.84))))).S(" ").V(Call(f1_4107, V.Undef, ((V)((Rr_6480 * 0.84))))).S(" 0 0 1 ").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_6479, 0)) - (Rr_6480 * 0.18)))))).S(" ").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_6479, 1)) - (Rr_6480 * 0.82)))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_4107, V.Undef, ((V)((1.1 * ToNum(k_6478)))))).S("\" stroke-linecap=\"round\" opacity=\"0.55\"/>").S("<ellipse cx=\"").V(Call(f1_4107, V.Undef, Add(GetI(q_6479, 0), ((V)((Rr_6480 * 0.5)))))).S("\" cy=\"").V(Call(f1_4107, V.Undef, Add(GetI(q_6479, 1), ((V)((Rr_6480 * 0.55)))))).S("\" rx=\"").V(Call(f1_4107, V.Undef, ((V)((Rr_6480 * 0.2))))).S("\" ry=\"").V(Call(f1_4107, V.Undef, ((V)((Rr_6480 * 0.07))))).S("\" transform=\"rotate(-40 ").V(Call(f1_4107, V.Undef, Add(GetI(q_6479, 0), ((V)((Rr_6480 * 0.5)))))).S(" ").V(Call(f1_4107, V.Undef, Add(GetI(q_6479, 1), ((V)((Rr_6480 * 0.55)))))).S(")\" fill=\"#ffffff\" opacity=\"0.25\"/>").S("<circle cx=\"").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_6479, 0)) - (Rr_6480 * 0.5)))))).S("\" cy=\"").V(Call(f1_4107, V.Undef, ((V)((ToNum(GetI(q_6479, 1)) - (Rr_6480 * 0.56)))))).S("\" r=\"").V(Call(f1_4107, V.Undef, ((V)((0.9 * ToNum(k_6478)))))).S("\" fill=\"#ffffff\">").V(Call(an_4110, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)(3.6)))).S("</circle></g>").End()));
bb0_6485 = (GetC(F_6477, "bb", ref _ic6487[146]) is var _t6488 && Truthy(_t6488) ? _t6488 : Arr(GetI(q_6479, 0), GetI(q_6479, 1), GetI(q_6479, 0), GetI(q_6479, 1)));
return Object_assign(NewObj(0).V, F_6477, Lit(ref _sh[440], _ln[440], ((V)(JsStrBuf.Begin().V(Add((GetC(F_6477, "defs", ref _ic6487[147]) is var _t6489 && Truthy(_t6489) ? _t6489 : ((V)(""))), Call(RG_4114, V.Undef, ((V)("q25lg")), ((V)("#ffe2a0")), ((V)("#ffb85a")), ((V)(0.6))))).S("<radialGradient id=\"q25orb\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.06\"/><stop offset=\"0.75\" stop-color=\"#cfeefa\" stop-opacity=\"0.08\"/><stop offset=\"1\" stop-color=\"#9fd8f0\" stop-opacity=\"0.3\"/></radialGradient>").End())), Add((GetC(F_6477, "front", ref _ic6487[148]) is var _t6490 && Truthy(_t6490) ? _t6490 : ((V)(""))), orb_6484), Arr(((V)(Min(ToNum(GetI(bb0_6485, 0)), ((ToNum(GetI(q_6479, 0)) - Rr_6480) - 2D)))), ((V)(Min(ToNum(GetI(bb0_6485, 1)), ((ToNum(GetI(q_6479, 1)) - Rr_6480) - 6D)))), ((V)(Max(ToNum(GetI(bb0_6485, 2)), ToNum(Add(Add(GetI(q_6479, 0), ((V)(Rr_6480))), ((V)(2D))))))), ((V)(Max(ToNum(GetI(bb0_6485, 3)), ToNum(Add(Add(GetI(q_6479, 1), ((V)(Rr_6480))), ((V)(2D))))))))));
return default;
}, 1, "fx", true)));
return default;
}, 1, "", true), ref _ic58[149]);
}
SetC(RD_8, "SET24", Lit(ref _sh[465], _ln[465], Lit(ref _sh[442], _ln[442], ((V)("torch24")), ((V)("A cheap grey torchiere: scuffed, rusty base with a $4.99 sticker, a bent pole with rust streaks and a rotary switch, held together with wrinkled tape, a bendy gooseneck and a ribbed plastic bowl shade with a scorch mark and two cracks. The bulb flickers now and then."))), Lit(ref _sh[443], _ln[443], ((V)("arc24")), ((V)("A chrome arc with jointed collars that rises from a veined white marble block and curves over the sofa, ending in a vented, mirror-shiny dome shade that throws a pool of warm light below. A foot switch on the cord."))), Lit(ref _sh[444], _ln[444], ((V)("alab24")), ((V)("A totem of six smooth alabaster stones with amber and white veins and cloudy inclusions, stacked on grooved bronze spacers over a patinated base. Light glows through the stones and slowly breathes from one to the next."))), Lit(ref _sh[445], _ln[445], ((V)("bio24")), ((V)("A glass column ribbed in brass, misted with drops, on a carved stone pot with glowing runes. A glowing vine spirals up inside, moss and tiny glowing mushrooms ring its foot. Spores drift up and a pulse of light climbs the vine."))), Lit(ref _sh[446], _ln[446], ((V)("iron24")), ((V)("A slim black iron frame with green-edged glass top and shelf: keys, a coin and a letter in the brass tray, a framed photo and a succulent on top, a woven basket with a knit throw and books below."))), Lit(ref _sh[447], _ln[447], ((V)("burl24")), ((V)("A swirly burl-wood top full of tiny burl eyes under a glossy lacquer, on fluted brass legs with a gallery rail at the back. A brass bowl of fruit, a veined stone orb and art books on top."))), Lit(ref _sh[448], _ln[448], ((V)("liquid24")), ((V)("Dripping")), ((V)("A mirror-chrome console that looks poured: its legs flow up like liquid metal into the top, reflecting the room. Drips hang under the edge, a shine sweeps across, ripples spread on the top and a drop drips down into a little puddle. A dried branch in a black vase."))), Lit(ref _sh[449], _ln[449], ((V)("live24")), ((V)("A thick walnut slab with flowing grain around two knots, a resin-filled crack held by two wooden bowties and a pale sapwood rim with bits of bark, on black steel frames. A turned bowl of moss balls, a latte with a heart, a spoon and a book."))), Lit(ref _sh[450], _ln[450], ((V)("drum24")), ((V)("A big cream travertine drum with broken bands and little pores all round, nested with a smaller brushed, smoky bronze drum with a brass rim. A book, a brass orb and a white bowl of river stones."))), Lit(ref _sh[451], _ln[451], ((V)("crate24")), ((V)("A scuffed red plastic milk crate turned upside down, with a barcode sticker on the side, a cup of instant noodles and a fork on top, and a phone whose charger cable hangs over the side."))), Lit(ref _sh[452], _ln[452], ((V)("bistro24")), ((V)("A glossy white tulip table on one slim pedestal, with a bud vase holding a pink tulip, a little book and a cup of tea on a gold-rimmed saucer."))), Lit(ref _sh[453], _ln[453], ((V)("tambour24")), ((V)("A small grained-oak cabinet on brass-capped legs with a fluted tambour door slid half open to show books inside. A glass of water, reading glasses and a novel with a ribbon bookmark on top."))), Lit(ref _sh[454], _ln[454], ((V)("faux24")), ((V)("A drafty fake fireplace: a printed brick panel with a seam, nail heads, a sun-faded patch, scuffs, a gold star sticker and one corner peeling off, on a speckled tile hearth with a cracked tile. In the empty firebox a little space heater glows orange behind its guard, cord trailing past a paper ball. A grainy wood mantel with a water ring, a plastic clock that ticks and a dripping candle that flickers sideways; a sock dries on a pin, swinging in the draft."))), Lit(ref _sh[455], _ln[455], ((V)("mantel24")), ((V)("A classic white mantel: fluted pilasters, carved swags and bellflower drops on the frieze, a dentil crown and panelled sides, over a cleft black slate surround with brass trim and a flecked granite hearth. Ceramic gas logs with white ash and glowing cracks burn on a grate with blue-based flames in a sooty brick firebox behind a brass mesh screen; dripping candles flicker either side of a beaded gilt mirror."))), Lit(ref _sh[456], _ln[456], ((V)("etha24")), ((V)("A honed black basalt slab that seems to float on a warm under-glow, glass on three sides with green edges. A brushed steel burner sends up a row of flames and softly glowing water-vapour mist between glinting river stones; the flames reflect in the dark back glass and a little panel shows the flame level."))), Lit(ref _sh[457], _ln[457], ((V)("coupons25")), ((V)("A little stack of six clipped coupons in faded colours, each with dashed scissor lines and a price box, a paperclip on the top one (50\u00a2 OFF, long EXPIRED). Next to it a cork coaster with an old coffee ring, orange-handled scissors and a ballpoint pen."))), Lit(ref _sh[458], _ln[458], ((V)("candle25")), ((V)("A soy candle in an amber glass jar with a kraft lavender & fig label, a soft melt pool and a flickering flame, its wooden lid beside it. A speckled ceramic dish with a gold rim holds a ring, two pearl studs and a hair tie, next to a matchbox and a burnt match."))), Lit(ref _sh[459], _ln[459], ((V)("books25")), ((V)("Three cloth-bound art books stacked a little crooked, with gilt titles on the spines, debossed covers, worn corners and a red ribbon bookmark, a postcard tucked in the bottom one. A brass magnifying glass with a turned wooden handle lies on top."))), Lit(ref _sh[460], _ln[460], ((V)("ikebana25")), ((V)("A cut-crystal vase holding a plum branch in blossom, a leafy branch and a red camellia, on a cleft slate tray. Beside it an incense stick glows in a black dish of raked sand, its smoke curling up, with a wooden incense box, a little stone cairn and a moss ball."))), Lit(ref _sh[461], _ln[461], ((V)("chrono25")), ((V)("Levitating")), ((V)("A polished steel sphere with meridian lines, a gold equator and tiny stars floats above an obsidian base inlaid with brass and an engraved hour ring, inside armillary rings. Beside it, a rare iron meteorite covered in thumbprint dents sits on a walnut stand with a brass label."))), Lit(ref _sh[462], _ln[462], ((V)("pothos25")), ((V)("A half-wilted pothos in an old strawberry yogurt cup with a torn label, a taped crack, a bit of foil stuck to the rim and holes poked in the bottom, standing on its lid as a saucer with a little puddle and fallen leaves. A pink plastic spoon is stuck in the soil."))), Lit(ref _sh[463], _ln[463], ((V)("terra25")), ((V)("Levitating")), ((V)("A tiny sky island floats inside a glass orb above a glowing base with a water ring: a bonsai on a mossy lawn with a gravel path, stepping stones, a tiny pond with lily pads and a glowing stone lantern. The rocks underneath have moss, roots and glowing crystals, and a little waterfall spills over the edge."))), Lit(ref _sh[464], _ln[464], ((V)("lev24")), ((V)("Floating")), ((V)("A white round top ringed with tiny lights floats over a vented glowing base and gently bobs. Rings of light rise between them and the phone on the top charges wirelessly.")))), ref _ic58[150]);
edit23_57 = GetC(RD_8, "edit", ref _ic58[151]);
SetC(RD_8, "edit", Fn((V _arrowThis6498, int _argc6491, V rows_6497, V _a6494, V _a6495, V _a6496, V[] _rest6492) => {
MC[] _mc6508 = _mc;
return InvokeC(Call(edit23_57, V.Undef, rows_6497), "map", ref _mc6508[466], Fn((V _arrowThis6506, int _argc6499, V r_6505, V _a6502, V _a6503, V _a6504, V[] _rest6500) => {
IC[] _ic6507 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET24", ref _ic6507[154]), GetC(r_6505, "id", ref _ic6507[155]))) ? Object_assign(NewObj(0).V, r_6505, GetK(GetC(RD_8, "SET24", ref _ic6507[152]), GetC(r_6505, "id", ref _ic6507[153]))) : r_6505);
}, 1, "", true));
}, 1, "", true), ref _ic58[156]);
SetC(RD_8, "H24", Lit(ref _sh[466], _ln[466], dec_44, spot_46, elP_45, wv_43, at_49, rrect_47, ext_50, ringY_51, ringC_52), ref _ic58[157]);
SetC(RD_8, "PLUS24", ((V)(1D)), ref _ic58[158]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
