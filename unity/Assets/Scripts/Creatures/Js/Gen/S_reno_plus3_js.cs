// reno-plus3.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus3_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // n4 (reno-plus3.js:12), called directly
        static double H725(double v_644) { return (Round((v_644 * 10000D)) / 10000D); }
        // yb (reno-plus3.js:228), called directly
        static double H2180(double r_2153) { return ((7D + 12D) + ((r_2153 > 15D) ? 3D : 0D)); }
        // lz (reno-plus3.js:265), called directly
        static double H2503(double y_2395) { return (50D - ((y_2395 / 132D) * 28D)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("<path d=\"([^\"]+)\" fill=\"url\\(#h[SR][^\"]*\\)\"[^>]*\\/>", "g");
_ic = NewIC(161);
_mc = NewMC(244);
_sh = new Shape[431];
_ln = new string[][] {
new string[] { "mat" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "mat", "soft" },
new string[] { "mat" },
new string[] { "length" },
new string[] { "id", "d" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "act", "seats" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "pleat" },
new string[] { "back", "build", "wrap" },
new string[] { "cell" },
new string[] { "back", "build", "wrap" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col" },
new string[] { "build", "wrap" },
new string[] { "cell" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sy", "k", "n" },
new string[] { "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front" },
new string[] { "c", "pts" },
new string[] { "ax", "sh", "c", "pts", "rings", "col" },
new string[] { "t0", "t1", "t" },
new string[] { "x", "z", "h", "f" },
new string[] { "w", "d", "act", "seats" },
new string[] { "sx", "sy", "sz", "soft", "mat", "yaw" },
new string[] { "defs" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "act", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "rz", "n" },
new string[] { "rz", "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "soft", "mat" },
new string[] { "soft", "mat" },
new string[] { "soft", "mat" },
new string[] { "sx", "sy", "sz", "soft", "mat", "k", "n" },
new string[] { "soft", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "soft", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "r", "soft", "mat" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build" },
new string[] { "defs", "under", "front" },
new string[] { "y", "r", "c" },
new string[] { "w", "d", "glow" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "sy", "op", "n" },
new string[] { "k" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k" },
new string[] { "build", "wrap" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "y", "r", "c" },
new string[] { "w", "d", "mount", "elev", "glow" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "defs", "front", "bb" },
new string[] { "N", "O", "W", "S", "H", "I", "G" },
new string[] { "g", "t" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "defs", "front" },
new string[] { "w", "d", "mount", "elev", "glow", "build", "fx" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "k" },
new string[] { "op", "n", "k", "shine" },
new string[] { "build", "wrap" },
new string[] { "defs", "under" },
new string[] { "rz", "n" },
new string[] { "rz", "n" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "back", "build" },
new string[] { "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build" },
new string[] { "r" },
new string[] { "build" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build" },
new string[] { "r" },
new string[] { "y", "r", "c" },
new string[] { "w", "d", "layers", "build", "glow" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "soft", "mat" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "k" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "noOut", "n" },
new string[] { "r", "noOut" },
new string[] { "r", "shine" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "op" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "shine" },
new string[] { "rz", "n", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "k" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "op", "rg" },
new string[] { "n", "op" },
new string[] { "n", "op" },
new string[] { "n", "k", "sy", "op" },
new string[] { "n", "op" },
new string[] { "n", "op" },
new string[] { "op", "r" },
new string[] { "front" },
new string[] { "w", "d", "small", "build", "fx" },
new string[] { "x", "z", "h" },
new string[] { "back", "build" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "back", "build", "wrap" },
new string[] { "build" },
new string[] { "defs" },
new string[] { "w", "d", "act", "seats", "build", "layers", "fx" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "apple", "orange", "straw", "grapes", "kiwi", "can", "cakeSlice" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "op", "r" },
new string[] { "op", "r" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "op" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "defs", "front" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "sy", "sz", "k", "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "shine" },
new string[] { "k", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "k", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "r" },
new string[] { "rz", "n", "shine" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "k", "n", "shine" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "roam", "build", "fx" },
new string[] { "x", "y" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "k", "n", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "g", "o" },
new string[] { "r" },
new string[] { "r" },
new string[] { "back", "build", "wrap" },
new string[] { "r" },
new string[] { "back", "build" },
new string[] { "build", "wrap" },
new string[] { "build" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "defs" },
new string[] { "w", "d", "build", "layers", "fx" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n", "sy" },
new string[] { "sy", "k", "n", "noOut", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "n", "noOut" },
new string[] { "build", "wrap" },
new string[] { "front" },
new string[] { "w", "d", "small", "build", "layers", "fx" },
new string[] { "r", "soft" },
new string[] { "r" },
new string[] { "r", "soft" },
new string[] { "r", "soft" },
new string[] { "n", "shine" },
new string[] { "n", "op" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "front" },
new string[] { "w", "d", "small", "topH", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "rz", "n", "rg" },
new string[] { "n" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "defs", "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "concrete", "obsidian", "track", "aurora", "blackWall", "blackLed" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "s3", "live" },
new string[] { "spec", "live" },
new string[] { "s3", "live" },
new string[] { "s3", "live" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "colors", "live", "note" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec", "live" },
new string[] { "spec", "live" },
new string[] { "spec" },
new string[] { "s3" },
new string[] { "n", "wood" },
new string[] { "spec", "sx" },
new string[] { "n", "gold" },
new string[] { "spec", "sx" },
new string[] { "n", "leather", "wood" },
new string[] { "spec", "sx" },
new string[] { "n", "st", "boucle", "plinth", "pil" },
new string[] { "spec", "sx" },
new string[] { "n" },
new string[] { "spec", "sx", "colors" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec", "sx" },
new string[] { "spec", "live" },
new string[] { "spec", "live" },
new string[] { "spec" },
new string[] { "MOV-086", "MOV-098", "MOV-081", "MOV-038", "MOV-095", "MOV-035", "MOV-090", "MOV-093", "MOV-077", "MOV-068", "MOV-063", "MOV-087", "MOV-011", "MOV-005", "LIV-107", "LIV-110", "LIV-108", "LIV-109", "LIV-066", "LIV-067", "LIV-047", "LIV-075", "LIV-070", "LIV-087", "LIV-088", "LIV-048" },
new string[] { "id", "slotName", "name", "s3", "note", "add" },
new string[] { "live" },
new string[] { "rep", "rng", "n4", "P2", "mtx", "plane", "planeX", "planeH", "kOf", "an", "anS", "at", "atS", "BLUR", "bbOf", "tex", "PATS", "mt", "wd", "cer", "fb", "pt", "throwP", "seatC" },
new string[] { "PLUS3", "H3" }
};
Call(Named(boot_531 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic527 = _ic;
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
V N_24 = default;
V em_25 = default;
V GOLD_26 = default;
V CH_27 = default;
V WH_28 = default;
V GL_29 = default;
double PI_30 = 0;
V SA_31 = default;
V CA_32 = default;
V mt_33 = default;
V wd_34 = default;
V cer_35 = default;
V fb_36 = default;
V pt_37 = default;
V rep_38 = default;
V hash_39 = default;
V rng_40 = default;
V n4_41 = default;
V P2_42 = default;
V mtx_43 = default;
V plane_44 = default;
V planeX_45 = default;
V planeH_46 = default;
V kOf_47 = default;
V kt_48 = default;
V SPL_49 = default;
V B_50 = default;
V an_51 = default;
V anS_52 = default;
V anD_53 = default;
V at_54 = default;
V atS_55 = default;
V BLUR_56 = default;
V bbOf_57 = default;
V HULL_58 = default;
V tex_59 = default;
V PATS_60 = default;
double CID_61 = 0;
V clipR_62 = default;
V tuft_63 = default;
V chan_64 = default;
V pleats_65 = default;
V nailRow_66 = default;
V seatC_67 = default;
V throwP_68 = default;
V veinsSVG_69 = default;
V NF_70 = default;
V word_71 = default;
V tube_72 = default;
V BOOKC_73 = default;
V shelfBooks_74 = default;
V apple_75 = default;
V orange_76 = default;
V straw_77 = default;
V grapes_78 = default;
V kiwi_79 = default;
V can_80 = default;
V cakeSlice_81 = default;
V px_82 = default;
V PU_83 = default;
V concreteFloor_84 = default;
V obsidianWall_85 = default;
V trackLight_86 = default;
V auroraHalo_87 = default;
V NEO_88 = default;
V blackWall_89 = default;
V blackLedFloor_90 = default;
V SURF3_91 = default;
V draw2_92 = default;
V LEATHER_93 = default;
V BOUC_94 = default;
V edit2_95 = default;
V ADD3_96 = default;
if (_self1.IsNullish) _self1 = GlobalV;
tuft_63 = Fn((V _self97, int _argc98, V w_104, V h_105, V col_106, V btn_107, V[] _rest99) => {
IC[] _ic123 = _ic;
V cell_109 = default;
double C_110 = 0;
double R_111 = 0;
double du_112 = 0;
double dv_113 = 0;
double v0_114 = 0;
V cl_115 = default;
V cr_116 = default;
JsStrBuf puff_117 = null;
JsStrBuf crs_118 = null;
JsStrBuf bt_119 = null;
JsStrBuf pl_120 = null;
V odd_121 = default;
V o_108 = default;
if (_self97.IsNullish) _self97 = GlobalV;
o_108 = (_argc98 > 4 ? _rest99[0] : V.Undef);
o_108 = (o_108 is var _t122 && Truthy(_t122) ? _t122 : NewObj(0).V);
cell_109 = (GetC(o_108, "cell", ref _ic123[0]) is var _t124 && Truthy(_t124) ? _t124 : ((V)(15D)));
C_110 = Max(2D, Round((ToNum(w_104) / ToNum(cell_109))));
R_111 = Max(1D, Round((ToNum(h_105) / (ToNum(cell_109) * 0.8))));
du_112 = (ToNum(w_104) / (2D * C_110));
dv_113 = (ToNum(h_105) / ((2D * R_111) + 1D));
v0_114 = (dv_113 * 0.95);
cl_115 = Call(clipR_62, V.Undef, w_104, h_105);
cr_116 = Call(shade_21, V.Undef, col_106, ((V)(0.45)));
puff_117 = JsStrBuf.Local("");
crs_118 = JsStrBuf.Local("");
bt_119 = JsStrBuf.Local("");
pl_120 = JsStrBuf.Local("");
odd_121 = Fn((V _arrowThis133, int _argc125, V i_131, V j_132, V _a129, V _a130, V[] _rest126) => {
return (((((ToNum(Add(i_131, j_132)) % 2D) + 2D) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true);
{
double j_134 = 0;
j_134 = (-1D);
while (true) {
if (!((j_134 <= ((2D * R_111) + 1D)))) break;
{
double i_136 = 0;
i_136 = (-1D);
while (true) {
if (!((i_136 <= ((2D * C_110) + 1D)))) break;
double x_138 = 0;
double y_139 = 0;
x_138 = (i_136 * du_112);
y_139 = (v0_114 + (j_134 * dv_113));
if (Truthy(Call(odd_121, V.Undef, ((V)(i_136)), ((V)(j_134))))) {
puff_117.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((x_138 - du_112))))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_139)))).S("L").V(Call(f1_23, V.Undef, ((V)(x_138)))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_139 - dv_113))))).S("L").V(Call(f1_23, V.Undef, ((V)((x_138 + du_112))))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_139)))).S("L").V(Call(f1_23, V.Undef, ((V)(x_138)))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_139 + dv_113))))).S("Z\" fill=\"url(#p3puff)\"/>");
} else {
crs_118.S("M").V(Call(f1_23, V.Undef, ((V)(x_138)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_139)))).S("L").V(Call(f1_23, V.Undef, ((V)((x_138 + du_112))))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_139 + dv_113))))).S("M").V(Call(f1_23, V.Undef, ((V)(x_138)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_139)))).S("L").V(Call(f1_23, V.Undef, ((V)((x_138 + du_112))))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_139 - dv_113)))));
if (((((x_138 > 0.5) && (x_138 < (ToNum(w_104) - 0.5))) && (y_139 > 0.5)) && (y_139 < (ToNum(h_105) - 0.5)))) {
bt_119.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_138)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((y_139 + 0.25))))).S("\" r=\"2.2\" fill=\"#000000\" opacity=\"0.32\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_138)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_139)))).S("\" r=\"1.35\" fill=\"").V(btn_107).S("\" stroke=\"").V(Call(shade_21, V.Undef, btn_107, ((V)(0.55)))).S("\" stroke-width=\"0.3\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)((x_138 - 0.4))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((y_139 - 0.45))))).S("\" r=\"0.45\" fill=\"#ffffff\" opacity=\"0.7\"/>");
if (Truthy((GetC(o_108, "pleat", ref _ic123[1]) is var _t140 && !Truthy(_t140) ? _t140 : (((y_139 + dv_113) > (ToNum(h_105) - 0.5)) ? V.True : V.False)))) {
pl_120.S("M").V(Call(f1_23, V.Undef, ((V)(x_138)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_139)))).S("L").V(Call(f1_23, V.Undef, ((V)((x_138 - (du_112 * 0.35)))))).S(" ").V(Call(f1_23, V.Undef, h_105)).S("M").V(Call(f1_23, V.Undef, ((V)(x_138)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_139)))).S("L").V(Call(f1_23, V.Undef, ((V)((x_138 + (du_112 * 0.35)))))).S(" ").V(Call(f1_23, V.Undef, h_105));
}
}
}
i_136++;
}
}
j_134++;
}
}
return ((V)(JsStrBuf.Begin().S("<defs>").V(GetC(cl_115, "d", ref _ic123[2])).S("</defs><g clip-path=\"url(#").V(GetC(cl_115, "id", ref _ic123[3])).S(")\">").S(puff_117.Str).S("<path d=\"").S(crs_118.Str).S("\" transform=\"translate(0 0.6)\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.14\" stroke-width=\"0.5\"/><path d=\"").S(crs_118.Str).S(pl_120.Str).S("\" fill=\"none\" stroke=\"").V(cr_116).S("\" stroke-opacity=\"0.9\" stroke-width=\"0.65\" stroke-linecap=\"round\"/>").S(bt_119.Str).S("</g>").End()));
return default;
}, 5, "tuft", false);
chan_64 = Fn((V _self141, int _argc142, V w_148, V h_149, V col_150, V cw_151, V[] _rest143) => {
IC[] _ic166 = _ic;
double n_152 = 0;
double c_153 = 0;
V cl_154 = default;
JsStrBuf s_155 = null;
JsStrBuf sm_156 = null;
if (_self141.IsNullish) _self141 = GlobalV;
n_152 = Max(3D, Round((ToNum(w_148) / ToNum((cw_151 is var _t157 && Truthy(_t157) ? _t157 : ((V)(9D)))))));
c_153 = (ToNum(w_148) / n_152);
cl_154 = Call(clipR_62, V.Undef, w_148, h_149);
s_155 = new JsStrBuf("");
sm_156 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(n_152)), Fn((V _arrowThis165, int _argc158, V i_164, V _a161, V _a162, V _a163, V[] _rest159) => {
s_155.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(i_164) * c_153))))).S("\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, ((V)(c_153)))).S("\" height=\"").V(Call(f1_23, V.Undef, h_149)).S("\" fill=\"url(#p3chan)\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(i_164, ((V)(0.5)))) * c_153))))).S("\" cy=\"2.6\" rx=\"").V(Call(f1_23, V.Undef, ((V)((c_153 * 0.36))))).S("\" ry=\"1.6\" fill=\"#ffffff\" opacity=\"0.2\"/>");
if (Truthy(i_164)) {
sm_156.S("M").V(Call(f1_23, V.Undef, ((V)((ToNum(i_164) * c_153))))).S(" 0V").V(Call(f1_23, V.Undef, h_149));
}
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<defs>").V(GetC(cl_154, "d", ref _ic166[4])).S("</defs><g clip-path=\"url(#").V(GetC(cl_154, "id", ref _ic166[5])).S(")\">").S(s_155.Str).S("<path d=\"").S(sm_156.Str).S("\" fill=\"none\" stroke=\"").V(Call(shade_21, V.Undef, col_150, ((V)(0.5)))).S("\" stroke-width=\"0.75\"/><path d=\"").S(sm_156.Str).S("\" transform=\"translate(0.7 0)\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.16\" stroke-width=\"0.4\"/></g>").End()));
return default;
}, 4, "chan", false);
concreteFloor_84 = Fn((V _self167, int _argc168, V _a170, V _a171, V _a172, V _a173, V[] _rest169) => {
MC[] _mc278 = _mc;
V R_174 = default;
V T_175 = default;
JsStrBuf s_176 = null;
V J_177 = default;
JsStrBuf cr_178 = null;
double u_179 = 0;
double v_180 = 0;
V cable_181 = default;
V tape_182 = default;
V c1_183 = default;
V c2_184 = default;
if (_self167.IsNullish) _self167 = GlobalV;
R_174 = Call(rng_40, V.Undef, ((V)("concrete5")));
T_175 = ((V)("M14 0H66L80 56H0Z"));
s_176 = new JsStrBuf(JsStrBuf.Begin().S("<defs><linearGradient id=\"cf0\" x1=\"0\" y1=\"0\" x2=\"0.3\" y2=\"1\"><stop offset=\"0\" stop-color=\"#aba79f\"/><stop offset=\"1\" stop-color=\"#8f8b84\"/></linearGradient><clipPath id=\"cfc\"><path d=\"").V(T_175).S("\"/></clipPath>").V(Call(BLUR_56, V.Undef, ((V)("cfb")), ((V)(2D)))).S("</defs><g clip-path=\"url(#cfc)\"><path d=\"").V(T_175).S("\" fill=\"url(#cf0)\"/>").End());
s_176.S("<g filter=\"url(#cfb)\">");
Call(rep_38, V.Undef, ((V)(18D)), Fn((V _arrowThis192, int _argc185, V i_191, V _a188, V _a189, V _a190, V[] _rest186) => {
Tup q_193 = default;
q_193 = CallT(px_82, V.Undef, Call(R_174, V.Undef), Call(R_174, V.Undef));
s_176.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, q_193.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_193.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D + (ToNum(Call(R_174, V.Undef)) * 9D)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2D + (ToNum(Call(R_174, V.Undef)) * 4D)))))).S("\" fill=\"").S((NumTruthy((ToNum(i_191) % 2D)) ? "#bdb9b0" : "#7f7b74")).S("\" opacity=\"0.35\"/>");
return default;
}, 1, "", true));
s_176.S("</g>");
Call(rep_38, V.Undef, ((V)(90D)), Fn((V _arrowThis201, int _argc194, V i_200, V _a197, V _a198, V _a199, V[] _rest195) => {
Tup q_202 = default;
q_202 = CallT(px_82, V.Undef, Call(R_174, V.Undef), Call(R_174, V.Undef));
s_176.S("<circle cx=\"").V(Call(f1_23, V.Undef, q_202.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_202.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.12 + (ToNum(Call(R_174, V.Undef)) * 0.25)))))).S("\" fill=\"").S((NumTruthy((ToNum(i_200) % 3D)) ? "#6f6b65" : "#d4d0c8")).S("\" opacity=\"0.5\"/>");
return default;
}, 1, "", true));
J_177 = Fn((V _arrowThis211, int _argc203, V a_209, V b_210, V _a207, V _a208, V[] _rest204) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(a_209).S("L").V(b_210).S("\" stroke=\"#6b675f\" stroke-width=\"0.5\"/><path d=\"M").V(a_209).S("L").V(b_210).S("\" stroke=\"#cfcbc2\" stroke-width=\"0.3\" transform=\"translate(0.45 0.35)\"/>").End()));
}, 2, "", true);
s_176.V(Add(Add(Call(J_177, V.Undef, Call(PU_83, V.Undef, ((V)((1D / 3D))), ((V)(0D))), Call(PU_83, V.Undef, ((V)((1D / 3D))), ((V)(1D)))), Call(J_177, V.Undef, Call(PU_83, V.Undef, ((V)((2D / 3D))), ((V)(0D))), Call(PU_83, V.Undef, ((V)((2D / 3D))), ((V)(1D))))), Call(J_177, V.Undef, Call(PU_83, V.Undef, ((V)(0D)), ((V)(0.45))), Call(PU_83, V.Undef, ((V)(1D)), ((V)(0.45))))));
cr_178 = new JsStrBuf(JsStrBuf.Begin().S("M").V(Call(PU_83, V.Undef, ((V)(0.55)), ((V)(0.12)))).End());
u_179 = 0.55;
v_180 = 0.12;
Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis218, int _argc212, V _a214, V _a215, V _a216, V _a217, V[] _rest213) => {
u_179 = (u_179 + ((ToNum(Call(R_174, V.Undef)) - 0.45) * 0.05));
v_180 = (v_180 + (0.035 + (ToNum(Call(R_174, V.Undef)) * 0.02)));
cr_178.S("L").V(Call(PU_83, V.Undef, ((V)(u_179)), ((V)(v_180))));
return default;
}, 0, "", true));
s_176.S("<path d=\"").S(cr_178.Str).S("\" fill=\"none\" stroke=\"#5f5b55\" stroke-width=\"0.32\" opacity=\"0.8\"/><path d=\"").S(cr_178.Str).S("\" fill=\"none\" stroke=\"#d8d4cc\" stroke-width=\"0.2\" transform=\"translate(0.3 0.25)\" opacity=\"0.6\"/>");
cable_181 = Fn((V _arrowThis228, int _argc219, V pts_225, V col_226, V w_227, V _a224, V[] _rest220) => {
JsStrBuf d_229 = null;
d_229 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(PU_83, V.Undef, GetI(GetI(pts_225, 0), 0), GetI(GetI(pts_225, 0), 1))).End());
{
double i_230 = 0;
i_230 = 1D;
while (true) {
if (!((i_230 < (ToNum(GetLen(pts_225)) - 1D)))) break;
Tup m_232 = default;
m_232 = new Tup(((V)((ToNum(Add(GetI(GetIdx(pts_225, i_230), 0), GetI(GetIdx(pts_225, (i_230 + 1D)), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetIdx(pts_225, i_230), 1), GetI(GetIdx(pts_225, (i_230 + 1D)), 1))) / 2D))));
d_229.S("Q").V(Call(PU_83, V.Undef, GetI(GetIdx(pts_225, i_230), 0), GetI(GetIdx(pts_225, i_230), 1))).S(" ").V(Call(PU_83, V.Undef, m_232.Get(0), m_232.Get(1)));
i_230++;
}
}
d_229.S("L").V(Call(PU_83, V.Undef, GetI(GetIdx(pts_225, (ToNum(GetLen(pts_225)) - 1D)), 0), GetI(GetIdx(pts_225, (ToNum(GetLen(pts_225)) - 1D)), 1)));
return ((V)(JsStrBuf.Begin().S("<path d=\"").S(d_229.Str).S("\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.28\" stroke-width=\"").V(Add(w_227, ((V)(0.6)))).S("\" transform=\"translate(0.4 0.5)\" stroke-linecap=\"round\"/><path d=\"").S(d_229.Str).S("\" fill=\"none\" stroke=\"").V(col_226).S("\" stroke-width=\"").V(w_227).S("\" stroke-linecap=\"round\"/><path d=\"").S(d_229.Str).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.3\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_227) * 0.3))))).S("\" transform=\"translate(-0.2 -0.25)\" stroke-linecap=\"round\"/>").End()));
return default;
}, 3, "", true);
tape_182 = Fn((V _arrowThis243, int _argc233, V u_239, V v_240, V du_241, V dv_242, V[] _rest234) => {
MC[] _mc261 = _mc;
V L_244 = default;
double tu_245 = 0;
double tv_246 = 0;
double nu_247 = 0;
double nv_248 = 0;
double a_249 = 0;
double b_250 = 0;
V C_251 = default;
L_244 = (((V)(Hypot(ToNum(du_241), ToNum(dv_242)))) is var _t252 && Truthy(_t252) ? _t252 : ((V)(1D)));
tu_245 = (ToNum(du_241) / ToNum(L_244));
tv_246 = (ToNum(dv_242) / ToNum(L_244));
nu_247 = (-tv_246);
nv_248 = tu_245;
a_249 = 0.05;
b_250 = 0.022;
C_251 = Arr(Arr(((V)((ToNum(Add(u_239, ((V)((nu_247 * a_249))))) - (tu_245 * b_250)))), ((V)((ToNum(Add(v_240, ((V)(((nv_248 * a_249) * 1.4))))) - (tv_246 * b_250))))), Arr(Add(Add(u_239, ((V)((nu_247 * a_249)))), ((V)((tu_245 * b_250)))), Add(Add(v_240, ((V)(((nv_248 * a_249) * 1.4)))), ((V)((tv_246 * b_250))))), Arr(((V)(((ToNum(u_239) - (nu_247 * a_249)) + (tu_245 * b_250)))), ((V)(((ToNum(v_240) - ((nv_248 * a_249) * 1.4)) + (tv_246 * b_250))))), Arr(((V)(((ToNum(u_239) - (nu_247 * a_249)) - (tu_245 * b_250)))), ((V)(((ToNum(v_240) - ((nv_248 * a_249) * 1.4)) - (tv_246 * b_250))))));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(C_251, "map", ref _mc261[0], Fn((V _arrowThis260, int _argc253, V q_259, V _a256, V _a257, V _a258, V[] _rest254) => {
return Call(PU_83, V.Undef, GetI(q_259, 0), GetI(q_259, 1));
}, 1, "", true)), "join", ref _mc261[1], ((V)("L")))).S("Z\" fill=\"#c3c6c9\" stroke=\"#8f9297\" stroke-width=\"0.25\" opacity=\"0.95\"/><path d=\"M").V(Call(PU_83, V.Undef, ((V)((ToNum(Add(GetI(GetI(C_251, 0), 0), GetI(GetI(C_251, 1), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetI(C_251, 0), 1), GetI(GetI(C_251, 1), 1))) / 2D))))).S("L").V(Call(PU_83, V.Undef, ((V)((ToNum(Add(GetI(GetI(C_251, 2), 0), GetI(GetI(C_251, 3), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetI(C_251, 2), 1), GetI(GetI(C_251, 3), 1))) / 2D))))).S("\" stroke=\"#e4e6e8\" stroke-width=\"0.3\" opacity=\"0.8\"/>").End()));
return default;
}, 4, "", true);
c1_183 = Arr(Arr(((V)(0.08)), ((V)((-0.05)))), Arr(((V)(0.1)), ((V)(0.35))), Arr(((V)(0.12)), ((V)(0.62))), Arr(((V)(0.22)), ((V)(0.78))), Arr(((V)(0.5)), ((V)(0.82))), Arr(((V)(1.05)), ((V)(0.84))));
c2_184 = Arr(Arr(((V)(0.7)), ((V)((-0.05)))), Arr(((V)(0.74)), ((V)(0.3))), Arr(((V)(0.78)), ((V)(0.55))), Arr(((V)(0.9)), ((V)(0.62))), Arr(((V)(1.05)), ((V)(0.64))));
s_176.V(Add(Call(cable_181, V.Undef, c1_183, ((V)("#1e1f22")), ((V)(1.15))), Call(cable_181, V.Undef, c2_184, ((V)("#e8742a")), ((V)(0.95)))));
InvokeC(Arr(Arr(((V)(0.1)), ((V)(0.18)), ((V)(0.02)), ((V)(1D))), Arr(((V)(0.12)), ((V)(0.52)), ((V)(0.02)), ((V)(1D))), Arr(((V)(0.36)), ((V)(0.81)), ((V)(1D)), ((V)(0.05))), Arr(((V)(0.74)), ((V)(0.83)), ((V)(1D)), ((V)(0.02))), Arr(((V)(0.745)), ((V)(0.15)), ((V)(0.04)), ((V)(1D))), Arr(((V)(0.86)), ((V)(0.61)), ((V)(1D)), ((V)(0.2)))), "forEach", ref _mc278[2], Fn((V _arrowThis277, int _argc262, V _a264, V _a265, V _a266, V _a267, V[] _rest263) => {
V u_270 = default;
V v_272 = default;
V du_274 = default;
V dv_276 = default;
{ V _t268 = ListOf(_a264);
{ V _t269 = GetIdx(_t268, 0D);
u_270 = _t269; }
{ V _t271 = GetIdx(_t268, 1D);
v_272 = _t271; }
{ V _t273 = GetIdx(_t268, 2D);
du_274 = _t273; }
{ V _t275 = GetIdx(_t268, 3D);
dv_276 = _t275; }
}
return ((V)(s_176.V(Call(tape_182, V.Undef, u_270, v_272, du_274, dv_276)).Str));
}, 1, "", true));
return ((V)(string.Concat(s_176.Str, "</g>")));
return default;
}, 0, "concreteFloor", false);
obsidianWall_85 = Fn((V _self279, int _argc280, V _a282, V _a283, V _a284, V _a285, V[] _rest281) => {
V R_286 = default;
JsStrBuf s_287 = null;
if (_self279.IsNullish) _self279 = GlobalV;
R_286 = Call(rng_40, V.Undef, ((V)("obsidian")));
s_287 = new JsStrBuf("<defs><linearGradient id=\"og0\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1d1b24\"/><stop offset=\"1\" stop-color=\"#0c0b10\"/></linearGradient><pattern id=\"ofab\" width=\"1.6\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.4\" cy=\"0.4\" r=\"0.22\" fill=\"#ffffff\" fill-opacity=\"0.035\"/><circle cx=\"1.2\" cy=\"1.2\" r=\"0.22\" fill=\"#000000\" fill-opacity=\"0.3\"/></pattern><linearGradient id=\"osh\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"1\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs>");
s_287.S("<rect width=\"80\" height=\"56\" fill=\"#08070b\"/>");
{
double j_288 = 0;
j_288 = 0D;
while (true) {
if (!((j_288 < 4D))) break;
{
double i_290 = 0;
i_290 = 0D;
while (true) {
if (!((i_290 < 5D))) break;
double x_292 = 0;
double y_293 = 0;
double w_294 = 0;
double h_295 = 0;
double a_296 = 0;
double gx_297 = 0;
x_292 = ((i_290 * 16D) + 0.5);
y_293 = ((j_288 * 14D) + 0.5);
w_294 = 15D;
h_295 = 13D;
s_287.S("<rect x=\"").N(x_292).S("\" y=\"").N(y_293).S("\" width=\"").N(w_294).S("\" height=\"").N(h_295).S("\" rx=\"0.9\" fill=\"url(#og0)\"/><path d=\"M").N((x_292 + 0.5)).S(" ").N(((y_293 + h_295) - 0.6)).S("V").N((y_293 + 0.5)).S("H").N(((x_292 + w_294) - 0.6)).S("\" fill=\"none\" stroke=\"#3a3842\" stroke-width=\"0.45\"/><path d=\"M").N((x_292 + 0.6)).S(" ").N(((y_293 + h_295) - 0.4)).S("H").N(((x_292 + w_294) - 0.4)).S("V").N((y_293 + 0.6)).S("\" fill=\"none\" stroke=\"#020203\" stroke-width=\"0.55\"/>");
a_296 = ((ToNum(Call(R_286, V.Undef)) * 0.8) - 0.4);
gx_297 = ((x_292 + 2D) + (ToNum(Call(R_286, V.Undef)) * 9D));
s_287.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(gx_297)))).S(" ").N((y_293 + 1D)).S("L").V(Call(f1_23, V.Undef, ((V)((gx_297 + 3D))))).S(" ").N((y_293 + 1D)).S("L").V(Call(f1_23, V.Undef, ((V)(((gx_297 + 3D) + (h_295 * a_296)))))).S(" ").N(((y_293 + h_295) - 1D)).S("L").V(Call(f1_23, V.Undef, ((V)((gx_297 + (h_295 * a_296)))))).S(" ").N(((y_293 + h_295) - 1D)).S("Z\" fill=\"#ffffff\" opacity=\"").V(Call(f1_23, V.Undef, ((V)((0.012 + (ToNum(Call(R_286, V.Undef)) * 0.022)))))).S("\"/>");
i_290++;
}
}
j_288++;
}
}
s_287.S("<rect width=\"80\" height=\"56\" fill=\"url(#ofab)\"/>");
Call(rep_38, V.Undef, ((V)(78D)), Fn((V _arrowThis305, int _argc298, V i_304, V _a301, V _a302, V _a303, V[] _rest299) => {
MC[] _mc312 = _mc;
double x_306 = 0;
double y_307 = 0;
double r_308 = 0;
V col_309 = default;
V d_310 = default;
double b_311 = 0;
x_306 = (ToNum(Call(R_286, V.Undef)) * 80D);
y_307 = (ToNum(Call(R_286, V.Undef)) * 56D);
r_308 = (0.16 + (ToNum(Call(R_286, V.Undef)) * 0.3));
col_309 = GetIdx(Arr(((V)("#ffffff")), ((V)("#d6e8ff")), ((V)("#fff2d6")), ((V)("#cfe0ff"))), (ToNum(i_304) % 4D));
d_310 = InvokeC(((V)((1.6 + (ToNum(Call(R_286, V.Undef)) * 2.8)))), "toFixed", ref _mc312[3], ((V)(2D)));
b_311 = (-(ToNum(Call(R_286, V.Undef)) * 4D));
if ((r_308 > 0.38)) {
s_287.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_306)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_307)))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_308 * 3D))))).S("\" fill=\"").V(col_309).S("\" opacity=\"0.15\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.04;0.22;0.04")), d_310, ((V)(b_311)))).S("</circle>");
}
s_287.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_306)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_307)))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(r_308)))).S("\" fill=\"").V(col_309).S("\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.25;1;0.25")), d_310, ((V)(b_311)))).S("</circle>");
return default;
}, 1, "", true));
s_287.S("<g opacity=\"0\"><rect x=\"-6\" y=\"-0.3\" width=\"12\" height=\"0.6\" rx=\"0.3\" fill=\"url(#osh)\" transform=\"translate(14 8) rotate(24)\"/>").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)(9D)), ((V)(0D)), ((V)("0;0.78;0.82;0.88;1")))).V(Call(at_54, V.Undef, ((V)("translate")), ((V)("0 0;0 0;14 7;24 12;24 12")), ((V)(9D)))).S("</g>");
return ((V)(s_287.Str));
return default;
}, 0, "obsidianWall", false);
trackLight_86 = Fn((V _self313, int _argc314, V _a316, V _a317, V _a318, V _a319, V[] _rest315) => {
MC[] _mc329 = _mc;
JsStrBuf s_320 = null;
if (_self313.IsNullish) _self313 = GlobalV;
s_320 = new JsStrBuf("<defs><linearGradient id=\"tcone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3cf\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-color=\"#fff3cf\" stop-opacity=\"0\"/></linearGradient><linearGradient id=\"tcan\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#4a4d55\"/><stop offset=\"0.35\" stop-color=\"#2a2c32\"/><stop offset=\"1\" stop-color=\"#121316\"/></linearGradient><radialGradient id=\"tlens\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"1\" stop-color=\"#ffd98a\"/></radialGradient></defs>");
InvokeC(Arr(((V)(14D)), ((V)(66D))), "forEach", ref _mc329[4], Fn((V _arrowThis328, int _argc321, V x_327, V _a324, V _a325, V _a326, V[] _rest322) => {
return ((V)(s_320.S("<path d=\"M").V(x_327).S(" 0V8\" stroke=\"#6a6d75\" stroke-width=\"0.6\"/><rect x=\"").N((ToNum(x_327) - 2D)).S("\" y=\"-0.2\" width=\"4\" height=\"1.4\" rx=\"0.4\" fill=\"#2a2c32\"/>").Str));
}, 1, "", true));
s_320.S("<path d=\"M8 9L11 7.3H75L72 9Z\" fill=\"#3a3c42\" stroke=\"#121316\" stroke-width=\"0.3\"/><rect x=\"8\" y=\"9\" width=\"64\" height=\"3.6\" fill=\"#1d1e22\" stroke=\"#0a0a0c\" stroke-width=\"0.3\"/><path d=\"M8.4 9.3H71.6\" stroke=\"#6a6d75\" stroke-width=\"0.35\"/><path d=\"M72 9L75 7.3V10.9L72 12.6Z\" fill=\"#141518\"/>");
InvokeC(Arr(Arr(((V)(18D)), ((V)((-16D)))), Arr(((V)(33D)), ((V)(8D))), Arr(((V)(48D)), ((V)((-8D)))), Arr(((V)(63D)), ((V)(15D)))), "forEach", ref _mc329[7], Fn((V _arrowThis342, int _argc330, V _a332, V i_336, V _a334, V _a335, V[] _rest331) => {
MC[] _mc352 = _mc;
double b_343 = 0;
V x_339 = default;
V a_341 = default;
{ V _t337 = ListOf(_a332);
{ V _t338 = GetIdx(_t337, 0D);
x_339 = _t338; }
{ V _t340 = GetIdx(_t337, 1D);
a_341 = _t340; }
}
b_343 = (-(ToNum(i_336) * 1.4));
s_320.S("<rect x=\"").N((ToNum(x_339) - 1.6)).S("\" y=\"12.6\" width=\"3.2\" height=\"2\" fill=\"#2a2b30\"/><g transform=\"rotate(").V(a_341).S(" ").V(x_339).S(" 19)\"><path d=\"M").N((ToNum(x_339) - 2.4)).S(" 26.4L").N((ToNum(x_339) - 12D)).S(" 60H").V(Add(x_339, ((V)(12D)))).S("L").V(Add(x_339, ((V)(2.4)))).S(" 26.4Z\" fill=\"url(#tcone)\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.15;0.7;0.15")), ((V)(6.4)), ((V)(b_343)))).S("</path>").S("<path d=\"M").N((ToNum(x_339) - 4.4)).S(" 14.6V20M").V(Add(x_339, ((V)(4.4)))).S(" 14.6V20M").N((ToNum(x_339) - 4.4)).S(" 14.6H").V(Add(x_339, ((V)(4.4)))).S("\" fill=\"none\" stroke=\"#2a2b30\" stroke-width=\"1.1\" stroke-linecap=\"round\"/><rect x=\"").N((ToNum(x_339) - 3.6)).S("\" y=\"15.6\" width=\"7.2\" height=\"10.5\" rx=\"1.6\" fill=\"url(#tcan)\" stroke=\"#0a0a0c\" stroke-width=\"0.3\"/>").V(InvokeC(InvokeC(Arr(((V)(16.8)), ((V)(17.9)), ((V)(19D)), ((V)(20.1))), "map", ref _mc352[5], Fn((V _arrowThis351, int _argc344, V y_350, V _a347, V _a348, V _a349, V[] _rest345) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(x_339) - 3.2)).S(" ").V(y_350).S("H").V(Add(x_339, ((V)(3.2)))).S("\" stroke=\"#5a5d64\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _mc352[6], ((V)("")))).S("<circle cx=\"").N((ToNum(x_339) - 4.4)).S("\" cy=\"19.6\" r=\"0.7\" fill=\"#6a6d75\"/><circle cx=\"").V(Add(x_339, ((V)(4.4)))).S("\" cy=\"19.6\" r=\"0.7\" fill=\"#6a6d75\"/>").S("<ellipse cx=\"").V(x_339).S("\" cy=\"26.1\" rx=\"3.7\" ry=\"1.25\" fill=\"#0e0f12\" stroke=\"#6a6d75\" stroke-width=\"0.35\"/><ellipse cx=\"").V(x_339).S("\" cy=\"26.1\" rx=\"2.7\" ry=\"0.9\" fill=\"url(#tlens)\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.35;1;0.35")), ((V)(6.4)), ((V)(b_343)))).S("</ellipse></g>");
return default;
}, 2, "", true));
s_320.S("<circle cx=\"74\" cy=\"10.8\" r=\"0.5\" fill=\"#ffd66b\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), ((V)(6.4)))).S("</circle>");
return ((V)(s_320.Str));
return default;
}, 0, "trackLight", false);
auroraHalo_87 = Fn((V _self353, int _argc354, V _a356, V _a357, V _a358, V _a359, V[] _rest355) => {
MC[] _mc385 = _mc;
double cx_360 = 0;
double cy_361 = 0;
double rx_362 = 0;
double ry_363 = 0;
V CS_364 = default;
V pt2_365 = default;
JsStrBuf s_366 = null;
V rib_367 = default;
if (_self353.IsNullish) _self353 = GlobalV;
cx_360 = 40D;
cy_361 = 17D;
rx_362 = 27D;
ry_363 = 7D;
CS_364 = Arr(((V)("#5effb0")), ((V)("#4fe0d0")), ((V)("#8f7bff")), ((V)("#ff6ad5")), ((V)("#6ac8ff")), ((V)("#5effb0")));
pt2_365 = FnTup((V _arrowThis375, int _argc368, V a_374, V _a371, V _a372, V _a373, V[] _rest369) => {
return new Tup(((V)((cx_360 + (rx_362 * FdLibm.Cos(ToNum(a_374)))))), ((V)((cy_361 + (ry_363 * FdLibm.Sin(ToNum(a_374)))))));
}, 1, "", true);
s_366 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(Call(BLUR_56, V.Undef, ((V)("ab")), ((V)(1.2)))).V(InvokeC(Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis383, int _argc376, V i_382, V _a379, V _a380, V _a381, V[] _rest377) => {
MC[] _mc384 = _mc;
return ((V)(JsStrBuf.Begin().S("<linearGradient id=\"au").V(i_382).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"").V(GetK(CS_364, i_382)).S("\" stop-opacity=\"0.85\">").V(Call(an_51, V.Undef, ((V)("stop-color")), InvokeC(InvokeC(InvokeC(CS_364, "slice", ref _mc384[9], i_382), "concat", ref _mc384[10], InvokeC(CS_364, "slice", ref _mc384[8], ((V)(0D)), Add(i_382, ((V)(1D))))), "join", ref _mc384[11], ((V)(";"))), ((V)(9D)), ((V)((-ToNum(i_382)))))).S("</stop><stop offset=\"0.55\" stop-color=\"").V(GetK(CS_364, Add(i_382, ((V)(1D))))).S("\" stop-opacity=\"0.35\">").V(Call(an_51, V.Undef, ((V)("stop-color")), InvokeC(InvokeC(InvokeC(CS_364, "slice", ref _mc384[13], Add(i_382, ((V)(1D)))), "concat", ref _mc384[14], InvokeC(CS_364, "slice", ref _mc384[12], ((V)(0D)), Add(i_382, ((V)(2D))))), "join", ref _mc384[15], ((V)(";"))), ((V)(9D)), ((V)((-ToNum(i_382)))))).S("</stop><stop offset=\"1\" stop-color=\"").V(GetK(CS_364, Add(i_382, ((V)(1D))))).S("\" stop-opacity=\"0\"/></linearGradient>").End()));
}, 1, "", true)), "join", ref _mc385[16], ((V)("")))).S("<pattern id=\"aur\" width=\"1.6\" height=\"30\" patternUnits=\"userSpaceOnUse\"><rect width=\"0.5\" height=\"30\" fill=\"#ffffff\" opacity=\"0.22\"/></pattern></defs>").End());
InvokeC(Arr(Arr(((V)(22D)), ((V)(0D)), ((V)(17D)), ((V)(15D))), Arr(((V)(58D)), ((V)(0D)), ((V)(63D)), ((V)(15D))), Arr(((V)(40D)), ((V)(0D)), ((V)(40D)), ((V)(10D)))), "forEach", ref _mc385[17], Fn((V _arrowThis401, int _argc386, V _a388, V _a389, V _a390, V _a391, V[] _rest387) => {
V a_394 = default;
V b_396 = default;
V c_398 = default;
V d_400 = default;
{ V _t392 = ListOf(_a388);
{ V _t393 = GetIdx(_t392, 0D);
a_394 = _t393; }
{ V _t395 = GetIdx(_t392, 1D);
b_396 = _t395; }
{ V _t397 = GetIdx(_t392, 2D);
c_398 = _t397; }
{ V _t399 = GetIdx(_t392, 3D);
d_400 = _t399; }
}
return ((V)(s_366.S("<path d=\"M").V(a_394).S(" ").V(b_396).S("L").V(c_398).S(" ").V(d_400).S("\" stroke=\"#9aa3a8\" stroke-width=\"0.35\"/>").Str));
}, 1, "", true));
rib_367 = Fn((V _arrowThis413, int _argc402, V a0_408, V a1_409, V h_410, V i_411, V[] _rest403) => {
MC[] _mc448 = _mc;
V fr_414 = default;
V v_415 = default;
V front_412 = default;
front_412 = (_argc402 > 4 ? _rest403[0] : V.Undef);
fr_414 = Fn((V _arrowThis423, int _argc416, V ph_422, V _a419, V _a420, V _a421, V[] _rest417) => {
MC[] _mc447 = _mc;
V top_424 = default;
V bot_425 = default;
top_424 = Call(rep_38, V.Undef, ((V)(9D)), FnTup((V _arrowThis433, int _argc426, V k_432, V _a429, V _a430, V _a431, V[] _rest427) => {
return CallT(pt2_365, V.Undef, Add(a0_408, ((V)((((ToNum(a1_409) - ToNum(a0_408)) * ToNum(k_432)) / 8D)))));
}, 1, "", true));
bot_425 = InvokeC(top_424, "map", ref _mc447[18], FnTup((V _arrowThis446, int _argc434, V _a436, V k_440, V _a438, V _a439, V[] _rest435) => {
V x_443 = default;
V y_445 = default;
{ V _t441 = ListOf(_a436);
{ V _t442 = GetIdx(_t441, 0D);
x_443 = _t442; }
{ V _t444 = GetIdx(_t441, 1D);
y_445 = _t444; }
}
return new Tup(Add(x_443, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(k_440) * 0.8))), ph_422))) * 2.4)))), Add(y_445, ((V)((ToNum(h_410) * (0.75 + (0.25 * FdLibm.Sin(((ToNum(k_440) * 1.1) + (ToNum(ph_422) * 1.3))))))))));
}, 2, "", true));
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(top_424, "map", ref _mc447[19], P2_42), "join", ref _mc447[20], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(bot_425, "reverse", ref _mc447[21]), "map", ref _mc447[22], P2_42), "join", ref _mc447[23], ((V)("L")))).S("Z").End()));
return default;
}, 1, "", true);
v_415 = InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1.6)), ((V)(3.2)), ((V)(0D))), "map", ref _mc448[24], fr_414), "join", ref _mc448[25], ((V)(";")));
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(fr_414, V.Undef, ((V)(0D)))).S("\" fill=\"url(#au").V(i_411).S(")\" opacity=\"").N((Truthy(front_412) ? 0.75 : 0.55)).S("\">").V(Call(anS_52, V.Undef, ((V)("d")), v_415, ((V)((6D + (ToNum(i_411) * 0.7)))), ((V)((-ToNum(i_411)))))).S("</path><path d=\"").V(Call(fr_414, V.Undef, ((V)(0D)))).S("\" fill=\"url(#aur)\" opacity=\"0.35\">").V(Call(anS_52, V.Undef, ((V)("d")), v_415, ((V)((6D + (ToNum(i_411) * 0.7)))), ((V)((-ToNum(i_411)))))).S("</path>").End()));
return default;
}, 5, "", true);
s_366.V(Add(Call(rib_367, V.Undef, ((V)((PI_30 * 1.05))), ((V)((PI_30 * 1.6))), ((V)(20D)), ((V)(0D))), Call(rib_367, V.Undef, ((V)((PI_30 * 1.45))), ((V)((PI_30 * 1.95))), ((V)(24D)), ((V)(1D)))));
s_366.S("<path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(PI_30))))).S("A").N(rx_362).S(" ").N(ry_363).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(0D))))).S("\" fill=\"none\" stroke=\"#7d858e\" stroke-width=\"2\"/><path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(PI_30))))).S("A").N(rx_362).S(" ").N(ry_363).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(0D))))).S("\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"0.7\" stroke-dasharray=\"3 2\" filter=\"url(#ab)\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-30")), ((V)(2.4)))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.6;0.95;0.45;1;0.5")), ((V)(1.4)))).S("</path>");
s_366.V(Add(Add(Call(rib_367, V.Undef, ((V)((PI_30 * 0.02))), ((V)((PI_30 * 0.5))), ((V)(26D)), ((V)(2D)), ((V)(1D))), Call(rib_367, V.Undef, ((V)((PI_30 * 0.45))), ((V)((PI_30 * 0.98))), ((V)(23D)), ((V)(3D)), ((V)(1D)))), Call(rib_367, V.Undef, ((V)((PI_30 * 0.25))), ((V)((PI_30 * 0.75))), ((V)(30D)), ((V)(4D)), ((V)(1D)))));
s_366.S("<path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(0D))))).S("A").N(rx_362).S(" ").N(ry_363).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(PI_30))))).S("\" fill=\"none\" stroke=\"#c9d0d6\" stroke-width=\"2.2\"/><path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(0D))))).S("A").N(rx_362).S(" ").N(ry_363).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(PI_30))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\" transform=\"translate(0 -0.7)\" opacity=\"0.8\"/><path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(0D))))).S("A").N(rx_362).S(" ").N(ry_363).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_365, V.Undef, ((V)(PI_30))))).S("\" fill=\"none\" stroke=\"#5effb0\" stroke-width=\"0.8\" stroke-dasharray=\"2 1.6\" transform=\"translate(0 0.9)\" filter=\"url(#ab)\">").V(Call(an_51, V.Undef, ((V)("stroke")), InvokeC(CS_364, "join", ref _mc385[26], ((V)(";"))), ((V)(8D)))).V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;30")), ((V)(2D)))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.5;1;0.7;0.6")), ((V)(1.1)))).S("</path>");
Call(rep_38, V.Undef, ((V)(8D)), Fn((V _arrowThis456, int _argc449, V i_455, V _a452, V _a453, V _a454, V[] _rest450) => {
return ((V)(s_366.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((16D + (ToNum(i_455) * 6.6)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((28D + ((ToNum(i_455) % 3D) * 6D)))))).S("\" r=\"0.45\" fill=\"#ffffff\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)((2D + ((ToNum(i_455) % 3D) * 0.5)))), ((V)(((-ToNum(i_455)) * 0.4))))).S("</circle>").Str));
}, 1, "", true));
return ((V)(s_366.Str));
return default;
}, 0, "auroraHalo", false);
blackWall_89 = Fn((V _self457, int _argc458, V _a460, V _a461, V _a462, V _a463, V[] _rest459) => {
JsStrBuf s_464 = null;
if (_self457.IsNullish) _self457 = GlobalV;
s_464 = JsStrBuf.Local("<defs><linearGradient id=\"bw0\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1c1c21\"/><stop offset=\"1\" stop-color=\"#0b0b0d\"/></linearGradient><pattern id=\"bwt\" width=\"1.4\" height=\"1.4\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.35\" cy=\"0.35\" r=\"0.2\" fill=\"#ffffff\" fill-opacity=\"0.03\"/><circle cx=\"1.05\" cy=\"1.05\" r=\"0.2\" fill=\"#000000\" fill-opacity=\"0.35\"/></pattern><linearGradient id=\"bwsh\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient><clipPath id=\"bwc\"><rect width=\"80\" height=\"56\" rx=\"4\"/></clipPath></defs><g clip-path=\"url(#bwc)\"><rect width=\"80\" height=\"56\" fill=\"url(#bw0)\"/>");
{
double i_465 = 0;
i_465 = 0D;
while (true) {
if (!((i_465 < 6D))) break;
double x_467 = 0;
x_467 = ((i_465 * 80D) / 6D);
s_464.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((x_467 + 0.4))))).S("\" y=\"0.4\" width=\"").V(Call(f1_23, V.Undef, ((V)(((80D / 6D) - 0.8))))).S("\" height=\"51\" rx=\"0.5\" fill=\"url(#bwsh)\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)(x_467)))).S(" 0V52\" stroke=\"#000000\" stroke-width=\"0.7\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)((x_467 + 0.5))))).S(" 0V52\" stroke=\"#2c2c33\" stroke-width=\"0.25\"/>");
i_465++;
}
}
return ((V)(string.Concat(s_464.Str, "<rect width=\"80\" height=\"56\" fill=\"url(#bwt)\"/><rect y=\"52\" width=\"80\" height=\"4\" fill=\"#050506\"/><path d=\"M0 52H80\" stroke=\"#30303a\" stroke-width=\"0.4\"/></g>")));
return default;
}, 0, "blackWall", false);
blackLedFloor_90 = Fn((V _self468, int _argc469, V _a471, V _a472, V _a473, V _a474, V[] _rest470) => {
MC[] _mc526 = _mc;
V T_475 = default;
double C_476 = 0;
double R_477 = 0;
double Y0_478 = 0;
double Y1_479 = 0;
double XB_480 = 0;
double SL_481 = 0;
V q_482 = default;
V quad_483 = default;
JsStrBuf s_484 = null;
JsStrBuf t_485 = null;
if (_self468.IsNullish) _self468 = GlobalV;
T_475 = ((V)("M14 0H66L80 56H0Z"));
C_476 = 12D;
R_477 = 6D;
Y0_478 = 5.4;
Y1_479 = 53.8;
XB_480 = 15.6;
SL_481 = 0.25;
q_482 = Fn((V _arrowThis494, int _argc486, V u_492, V v_493, V _a490, V _a491, V[] _rest487) => {
double y_495 = 0;
double L_496 = 0;
double Rr_497 = 0;
y_495 = (Y0_478 + ((Y1_479 - Y0_478) * ToNum(v_493)));
L_496 = (XB_480 + ((Y1_479 - y_495) * SL_481));
Rr_497 = (80D - L_496);
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((L_496 + ((Rr_497 - L_496) * ToNum(u_492))))))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_495)))).End()));
return default;
}, 2, "", true);
quad_483 = Fn((V _arrowThis508, int _argc498, V a_504, V b_505, V c_506, V d_507, V[] _rest499) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(q_482, V.Undef, a_504, b_505)).S("L").V(Call(q_482, V.Undef, c_506, b_505)).S("L").V(Call(q_482, V.Undef, c_506, d_507)).S("L").V(Call(q_482, V.Undef, a_504, d_507)).S("Z").End()));
}, 4, "", true);
s_484 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs>").V(Call(BLUR_56, V.Undef, ((V)("blf")), ((V)(1.2)))).S("<clipPath id=\"blc\"><path d=\"").V(T_475).S("\"/></clipPath><linearGradient id=\"bl0\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#0d0d10\"/><stop offset=\"1\" stop-color=\"#050506\"/></linearGradient><linearGradient id=\"blsh\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.2\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><g clip-path=\"url(#blc)\"><path d=\"").V(T_475).S("\" fill=\"url(#bl0)\"/>").End());
t_485 = JsStrBuf.Local("");
{
double j_509 = 0;
j_509 = 0D;
while (true) {
if (!((j_509 < R_477))) break;
{
double i_511 = 0;
i_511 = 0D;
while (true) {
if (!((i_511 < C_476))) break;
double k_513 = 0;
V seq_514 = default;
double b_515 = 0;
double gu_516 = 0;
double gv_517 = 0;
k_513 = ((i_511 + (j_509 * 2D)) % ToNum(GetLen(NEO_88)));
seq_514 = InvokeC(InvokeC(Call(rep_38, V.Undef, GetLen(NEO_88), Fn((V _arrowThis525, int _argc518, V m_524, V _a521, V _a522, V _a523, V[] _rest519) => {
return GetIdx(NEO_88, (ToNum(Add(((V)(k_513)), m_524)) % ToNum(GetLen(NEO_88))));
}, 1, "", true)), "concat", ref _mc526[27], GetIdx(NEO_88, k_513)), "join", ref _mc526[28], ((V)(";")));
b_515 = (-ToNum(InvokeC(((V)(((i_511 + j_509) * 0.18))), "toFixed", ref _mc526[29], ((V)(2D)))));
gu_516 = (0.09 / C_476);
gv_517 = (0.1 / R_477);
t_485.S("<path d=\"").V(Call(quad_483, V.Undef, ((V)(((i_511 / C_476) + gu_516))), ((V)(((j_509 / R_477) + gv_517))), ((V)((((i_511 + 1D) / C_476) - gu_516))), ((V)((((j_509 + 1D) / R_477) - gv_517))))).S("\" fill=\"").V(GetIdx(NEO_88, k_513)).S("\">").V(Call(an_51, V.Undef, ((V)("fill")), seq_514, ((V)(5.6)), ((V)(b_515)))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.4)), InvokeC(((V)((b_515 * 0.5))), "toFixed", ref _mc526[30], ((V)(2D))))).S("</path>");
i_511++;
}
}
j_509++;
}
}
s_484.S("<path d=\"").V(Call(quad_483, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))).S("\" fill=\"#000000\"/><g filter=\"url(#blf)\" opacity=\"0.5\">").S(t_485.Str).S("</g>").S(t_485.Str).S("<path d=\"").V(Call(quad_483, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))).S("\" fill=\"url(#blsh)\"/><path d=\"").V(Call(quad_483, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#000000\" stroke-width=\"0.35\"/>");
return ((V)(string.Concat(s_484.Str, "</g>")));
return default;
}, 0, "blackLedFloor", false);
RD_8 = GetC(GV("window", ref _ic527[6]), "RenoDraw", ref _ic527[7]);
X_9 = GetC(GV("window", ref _ic527[8]), "House3D", ref _ic527[9]);
if (!(Truthy((((RD_8 is var _t528 && !Truthy(_t528) ? _t528 : GetC(RD_8, "PLUS2", ref _ic527[10])) is var _t529 && !Truthy(_t529) ? _t529 : X_9) is var _t530 && !Truthy(_t530) ? _t530 : GetC(X_9, "K", ref _ic527[11]))))) {
Call(GV("setTimeout", ref _ic527[12]), V.Undef, boot_531.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS3", ref _ic527[13]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic527[14]);
{ V _t532 = K_10;
if (_t532.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t532));
{ V _t533 = Get(_t532, "solid");
solid_11 = _t533; }
{ V _t534 = Get(_t532, "box");
box_12 = _t534; }
{ V _t535 = Get(_t532, "cyl");
cyl_13 = _t535; }
{ V _t536 = Get(_t532, "ball");
ball_14 = _t536; }
{ V _t537 = Get(_t532, "slab");
slab_15 = _t537; }
{ V _t538 = Get(_t532, "slabX");
slabX_16 = _t538; }
{ V _t539 = Get(_t532, "arcW");
arcW_17 = _t539; }
{ V _t540 = Get(_t532, "disc");
disc_18 = _t540; }
{ V _t541 = Get(_t532, "prism");
prism_19 = _t541; }
{ V _t542 = Get(_t532, "prismZ");
prismZ_20 = _t542; }
{ V _t543 = Get(_t532, "shade");
shade_21 = _t543; }
{ V _t544 = Get(_t532, "mix");
mix_22 = _t544; }
{ V _t545 = Get(_t532, "f1");
f1_23 = _t545; } }
N_24 = GetC(RD_8, "N", ref _ic527[15]);
em_25 = GetC(GetC(RD_8, "H", ref _ic527[16]), "em", ref _ic527[17]);
GOLD_26 = ((V)("#e2b14a"));
CH_27 = ((V)("#d5dde2"));
WH_28 = ((V)("#ffffff"));
GL_29 = ((V)("#cfe8f2"));
PI_30 = System.Math.PI;
SA_31 = GetC(X_9, "SA", ref _ic527[18]);
CA_32 = GetC(X_9, "CA", ref _ic527[19]);
mt_33 = Fn((V _arrowThis553, int _argc546, V o_552, V _a549, V _a550, V _a551, V[] _rest547) => {
return Object_assign(Lit(ref _sh[0], _ln[0], ((V)("metal"))), (o_552 is var _t554 && Truthy(_t554) ? _t554 : NewObj(0).V));
}, 1, "", true);
wd_34 = Fn((V _arrowThis562, int _argc555, V o_561, V _a558, V _a559, V _a560, V[] _rest556) => {
return Object_assign(Lit(ref _sh[1], _ln[1], ((V)("wood"))), (o_561 is var _t563 && Truthy(_t563) ? _t563 : NewObj(0).V));
}, 1, "", true);
cer_35 = Fn((V _arrowThis571, int _argc564, V o_570, V _a567, V _a568, V _a569, V[] _rest565) => {
return Object_assign(Lit(ref _sh[2], _ln[2], ((V)("cer"))), (o_570 is var _t572 && Truthy(_t572) ? _t572 : NewObj(0).V));
}, 1, "", true);
fb_36 = Fn((V _arrowThis580, int _argc573, V o_579, V _a576, V _a577, V _a578, V[] _rest574) => {
return Object_assign(Lit(ref _sh[3], _ln[3], ((V)("fab")), ((V)(1D))), (o_579 is var _t581 && Truthy(_t581) ? _t581 : NewObj(0).V));
}, 1, "", true);
pt_37 = Fn((V _arrowThis589, int _argc582, V o_588, V _a585, V _a586, V _a587, V[] _rest583) => {
return Object_assign(Lit(ref _sh[4], _ln[4], ((V)("paint"))), (o_588 is var _t590 && Truthy(_t590) ? _t590 : NewObj(0).V));
}, 1, "", true);
rep_38 = Fn((V _arrowThis599, int _argc591, V n_597, V f_598, V _a595, V _a596, V[] _rest592) => {
return Array_from(Lit(ref _sh[5], _ln[5], n_597), Fn((V _arrowThis608, int _argc600, V __606, V i_607, V _a604, V _a605, V[] _rest601) => {
return Call(f_598, V.Undef, i_607);
}, 2, "", true));
}, 2, "", true);
hash_39 = Fn((V _arrowThis616, int _argc609, V s_615, V _a612, V _a613, V _a614, V[] _rest610) => {
MC[] _mc620 = _mc;
double h_617 = 0;
h_617 = 7D;
{
foreach (V _k618 in new JsIter(((V)(ToStrS(s_615))))) {
V ch_619 = default;
ch_619 = _k618;
h_617 = ((double)(ToInt32(ToNum(Add(((V)((h_617 * 31D))), InvokeC(ch_619, "charCodeAt", ref _mc620[31], ((V)(0D)))))) | ToInt32(0D)));
}
}
return ((V)(System.Math.Abs(h_617)));
return default;
}, 1, "", true);
rng_40 = Fn((V _arrowThis628, int _argc621, V s_627, V _a624, V _a625, V _a626, V[] _rest622) => {
V h_629 = default;
h_629 = (Call(hash_39, V.Undef, s_627) is var _t630 && Truthy(_t630) ? _t630 : ((V)(1D)));
return Fn((V _arrowThis637, int _argc631, V _a633, V _a634, V _a635, V _a636, V[] _rest632) => {
h_629 = ((V)(((double)(ToInt32(((ToNum(h_629) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_629)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
n4_41 = Fn((V _arrowThis645, int _argc638, V v_644, V _a641, V _a642, V _a643, V[] _rest639) => {
return ((V)((Round((ToNum(v_644) * 10000D)) / 10000D)));
}, 1, "", true);
P2_42 = Fn((V _arrowThis653, int _argc646, V q_652, V _a649, V _a650, V _a651, V[] _rest647) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_652, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_652, 1))).End()));
}, 1, "", true);
mtx_43 = Fn((V _arrowThis663, int _argc654, V o_660, V a_661, V b_662, V _a659, V[] _rest655) => {
MC[] _mc664 = _mc;
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetI(a_661, 0)) - ToNum(GetI(o_660, 0))))), ((V)((ToNum(GetI(a_661, 1)) - ToNum(GetI(o_660, 1))))), ((V)((ToNum(GetI(b_662, 0)) - ToNum(GetI(o_660, 0))))), ((V)((ToNum(GetI(b_662, 1)) - ToNum(GetI(o_660, 1))))), GetI(o_660, 0), GetI(o_660, 1)), "map", ref _mc664[32], n4_41), "join", ref _mc664[33], ((V)(" ")))).S(")").End()));
}, 3, "", true);
plane_44 = Fn((V _arrowThis675, int _argc665, V p_671, V z_672, V y_673, V x0_674, V[] _rest666) => {
x0_674 = (x0_674 is var _t676 && Truthy(_t676) ? _t676 : ((V)(0D)));
if (((ToNum(CallT(p_671, V.Undef, x0_674, y_673, Add(z_672, ((V)(1D)))).Get(1)) - ToNum(CallT(p_671, V.Undef, x0_674, y_673, z_672).Get(1))) <= 0.002)) {
return ((V)("scale(0)"));
}
return Call(mtx_43, V.Undef, Call(p_671, V.Undef, x0_674, y_673, z_672), Call(p_671, V.Undef, Add(x0_674, ((V)(1D))), y_673, z_672), Call(p_671, V.Undef, x0_674, ((V)((ToNum(y_673) - 1D))), z_672));
return default;
}, 4, "", true);
planeX_45 = Fn((V _arrowThis687, int _argc677, V p_683, V x_684, V y_685, V z0_686, V[] _rest678) => {
return (((ToNum(CallT(p_683, V.Undef, Add(x_684, ((V)(1D))), y_685, z0_686).Get(1)) - ToNum(CallT(p_683, V.Undef, x_684, y_685, z0_686).Get(1))) <= 0.002) ? ((V)("scale(0)")) : Call(mtx_43, V.Undef, Call(p_683, V.Undef, x_684, y_685, z0_686), Call(p_683, V.Undef, x_684, y_685, Add(z0_686, ((V)(1D)))), Call(p_683, V.Undef, x_684, ((V)((ToNum(y_685) - 1D))), z0_686)));
}, 4, "", true);
planeH_46 = Fn((V _arrowThis698, int _argc688, V p_694, V y_695, V x0_696, V z0_697, V[] _rest689) => {
x0_696 = (x0_696 is var _t699 && Truthy(_t699) ? _t699 : ((V)(0D)));
z0_697 = (z0_697 is var _t700 && Truthy(_t700) ? _t700 : ((V)(0D)));
return Call(mtx_43, V.Undef, Call(p_694, V.Undef, x0_696, y_695, z0_697), Call(p_694, V.Undef, Add(x0_696, ((V)(1D))), y_695, z0_697), Call(p_694, V.Undef, x0_696, y_695, Add(z0_697, ((V)(1D)))));
return default;
}, 4, "", true);
kOf_47 = Fn((V _arrowThis708, int _argc701, V p_707, V _a704, V _a705, V _a706, V[] _rest702) => {
return ((V)(((ToNum(CallT(p_707, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_707, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(CA_32))));
}, 1, "", true);
kt_48 = Fn((V _arrowThis716, int _argc709, V n_715, V _a712, V _a713, V _a714, V[] _rest710) => {
MC[] _mc726 = _mc;
return InvokeC(Call(rep_38, V.Undef, Add(n_715, ((V)(1D))), Fn((V _arrowThis724, int _argc717, V i_723, V _a720, V _a721, V _a722, V[] _rest718) => {
return ((V)(H725((ToNum(i_723) / ToNum(n_715)))));
}, 1, "", true)), "join", ref _mc726[34], ((V)(";")));
}, 1, "", true);
SPL_49 = Fn((V _arrowThis734, int _argc727, V n_733, V _a730, V _a731, V _a732, V[] _rest728) => {
MC[] _mc742 = _mc;
return ((V)(JsStrBuf.Begin().S(" calcMode=\"spline\" keyTimes=\"").V(Call(kt_48, V.Undef, n_733)).S("\" keySplines=\"").V(InvokeC(Call(rep_38, V.Undef, n_733, Fn((V _arrowThis741, int _argc735, V _a737, V _a738, V _a739, V _a740, V[] _rest736) => {
return ((V)("0.42 0 0.58 1"));
}, 0, "", true)), "join", ref _mc742[35], ((V)(";")))).S("\"").End()));
}, 1, "", true);
B_50 = Fn((V _arrowThis750, int _argc743, V b_749, V _a746, V _a747, V _a748, V[] _rest744) => {
return ((V)((Truthy(b_749) ? JsStrBuf.Begin().S(" begin=\"").N(H725(ToNum(b_749))).S("s\"").End() : "")));
}, 1, "", true);
an_51 = Fn((V _arrowThis762, int _argc751, V a_757, V v_758, V d_759, V b_760, V[] _rest752) => {
V kts_761 = default;
kts_761 = (_argc751 > 4 ? _rest752[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_757).S("\" values=\"").V(v_758).S("\" dur=\"").V(d_759).S("s\"").S((Truthy(kts_761) ? JsStrBuf.Begin().S(" keyTimes=\"").V(kts_761).S("\"").End() : "")).V(Call(B_50, V.Undef, b_760)).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
anS_52 = Fn((V _arrowThis773, int _argc763, V a_769, V v_770, V d_771, V b_772, V[] _rest764) => {
MC[] _mc774 = _mc;
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_769).S("\" values=\"").V(v_770).S("\" dur=\"").V(d_771).S("s\"").V(Call(SPL_49, V.Undef, ((V)((ToNum(GetLen(InvokeC(v_770, "split", ref _mc774[36], ((V)(";"))))) - 1D))))).V(Call(B_50, V.Undef, b_772)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
anD_53 = Fn((V _arrowThis785, int _argc775, V a_781, V v_782, V d_783, V b_784, V[] _rest776) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_781).S("\" values=\"").V(v_782).S("\" dur=\"").V(d_783).S("s\" calcMode=\"discrete\"").V(Call(B_50, V.Undef, b_784)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
at_54 = Fn((V _arrowThis796, int _argc786, V t_792, V v_793, V d_794, V b_795, V[] _rest787) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_792).S("\" values=\"").V(v_793).S("\" dur=\"").V(d_794).S("s\"").V(Call(B_50, V.Undef, b_795)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
atS_55 = Fn((V _arrowThis807, int _argc797, V t_803, V v_804, V d_805, V b_806, V[] _rest798) => {
MC[] _mc808 = _mc;
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_803).S("\" values=\"").V(v_804).S("\" dur=\"").V(d_805).S("s\"").V(Call(SPL_49, V.Undef, ((V)((ToNum(GetLen(InvokeC(v_804, "split", ref _mc808[37], ((V)(";"))))) - 1D))))).V(Call(B_50, V.Undef, b_806)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
BLUR_56 = Fn((V _arrowThis817, int _argc809, V id_815, V s_816, V _a813, V _a814, V[] _rest810) => {
return ((V)(JsStrBuf.Begin().S("<filter id=\"").V(id_815).S("\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"").V(s_816).S("\"/></filter>").End()));
}, 2, "", true);
bbOf_57 = Fn((V _arrowThis826, int _argc818, V pts_824, V m_825, V _a822, V _a823, V[] _rest819) => {
MC[] _mc840 = _mc;
double a_827 = 0;
double b_828 = 0;
double c_829 = 0;
double d_830 = 0;
m_825 = (m_825 is var _t831 && Truthy(_t831) ? _t831 : ((V)(4D)));
a_827 = 1000000000D;
b_828 = 1000000000D;
c_829 = (-1000000000D);
d_830 = (-1000000000D);
InvokeC(pts_824, "forEach", ref _mc840[38], Fn((V _arrowThis839, int _argc832, V q_838, V _a835, V _a836, V _a837, V[] _rest833) => {
a_827 = Min(a_827, ToNum(GetI(q_838, 0)));
b_828 = Min(b_828, ToNum(GetI(q_838, 1)));
c_829 = Max(c_829, ToNum(GetI(q_838, 0)));
d_830 = Max(d_830, ToNum(GetI(q_838, 1)));
return default;
}, 1, "", true));
return Arr(((V)((a_827 - ToNum(m_825)))), ((V)((b_828 - ToNum(m_825)))), Add(((V)(c_829)), m_825), Add(((V)(d_830)), m_825));
return default;
}, 2, "", true);
HULL_58 = NewRegExp(RX0, "<path d=\"([^\"]+)\" fill=\"url\\(#h[SR][^\"]*\\)\"[^>]*\\/>", "g");
tex_59 = Fn((V _arrowThis849, int _argc841, V s_847, V pats_848, V _a845, V _a846, V[] _rest842) => {
MC[] _mc862 = _mc;
V hs_850 = default;
V o_851 = default;
hs_850 = Arr();
InvokeC(s_847, "replace", ref _mc862[40], HULL_58, Fn((V _arrowThis860, int _argc852, V m_858, V d_859, V _a856, V _a857, V[] _rest853) => {
MC[] _mc861 = _mc;
PushC(hs_850, ref _mc861[39], d_859);
return m_858;
return default;
}, 2, "", true));
if (!(Truthy(GetLen(hs_850)))) {
return s_847;
}
o_851 = s_847;
InvokeC(pats_848, "forEach", ref _mc862[43], Fn((V _arrowThis874, int _argc863, V _a865, V _a866, V _a867, V _a868, V[] _rest864) => {
MC[] _mc883 = _mc;
V id_871 = default;
V op_873 = default;
{ V _t869 = ListOf(_a865);
{ V _t870 = GetIdx(_t869, 0D);
id_871 = _t870; }
{ V _t872 = GetIdx(_t869, 1D);
op_873 = _t872; }
}
o_851 = ((V)(JsStrBuf.Begin().V(o_851).S("<g opacity=\"").V(op_873).S("\">").V(InvokeC(InvokeC(hs_850, "map", ref _mc883[41], Fn((V _arrowThis882, int _argc875, V d_881, V _a878, V _a879, V _a880, V[] _rest876) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_881).S("\" fill=\"url(#").V(id_871).S(")\"/>").End()));
}, 1, "", true)), "join", ref _mc883[42], ((V)("")))).S("</g>").End()));
return default;
}, 1, "", true));
return o_851;
return default;
}, 2, "", true);
PATS_60 = ((V)(JsStrBuf.Begin().S("<pattern id=\"p3bou\" width=\"3.4\" height=\"3.4\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.9\" cy=\"0.9\" r=\"0.62\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.55\" stroke-width=\"0.36\"/><circle cx=\"2.5\" cy=\"2.4\" r=\"0.7\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.16\" stroke-width=\"0.36\"/><circle cx=\"2.6\" cy=\"0.8\" r=\"0.42\" fill=\"#ffffff\" fill-opacity=\"0.3\"/><circle cx=\"0.9\" cy=\"2.6\" r=\"0.46\" fill=\"#000000\" fill-opacity=\"0.09\"/></pattern>").S("<pattern id=\"p3she\" width=\"4.2\" height=\"3.6\" patternUnits=\"userSpaceOnUse\"><path d=\"M0.3 1.7q0.7-1.3 1.4 0t1.4 0\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.65\" stroke-width=\"0.5\" stroke-linecap=\"round\"/><path d=\"M1.6 3.3q0.7-1.2 1.4 0t1.4 0\" fill=\"none\" stroke=\"#6a5a40\" stroke-opacity=\"0.25\" stroke-width=\"0.5\" stroke-linecap=\"round\"/></pattern>").S("<pattern id=\"p3lea\" width=\"10\" height=\"8\" patternUnits=\"userSpaceOnUse\"><path d=\"M0.6 2.4q2-0.7 3.8 0.3M5.2 5.8q1.9 0.5 3.6-0.4M2 6.6q0.8-0.4 1.6 0\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.16\" stroke-width=\"0.32\"/><circle cx=\"7.6\" cy=\"1.6\" r=\"0.3\" fill=\"#000000\" fill-opacity=\"0.12\"/><circle cx=\"3.2\" cy=\"4.4\" r=\"0.25\" fill=\"#ffffff\" fill-opacity=\"0.14\"/></pattern>").S("<linearGradient id=\"p3vel\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"0.32\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.72\" stop-color=\"#000000\" stop-opacity=\"0.16\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0.12\"/></linearGradient>").S("<radialGradient id=\"p3puff\" cx=\"45%\" cy=\"40%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.26\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.3\"/></radialGradient>").S("<linearGradient id=\"p3chan\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.24\"/><stop offset=\"0.42\" stop-color=\"#ffffff\" stop-opacity=\"0.22\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.24\"/></linearGradient>").S("<radialGradient id=\"p3nail\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#fff4c8\"/><stop offset=\"0.5\" stop-color=\"#d4a548\"/><stop offset=\"1\" stop-color=\"#7a5a1e\"/></radialGradient>").S("<linearGradient id=\"p3glass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.55\"/><stop offset=\"0.58\" stop-color=\"#ffffff\" stop-opacity=\"0.08\"/><stop offset=\"0.66\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"0.7\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"p3gold\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#fff6c8\"/><stop offset=\"0.45\" stop-color=\"#f0c24a\"/><stop offset=\"1\" stop-color=\"#9a6a14\"/></radialGradient>").End()));
CID_61 = 0D;
clipR_62 = Fn((V _arrowThis893, int _argc884, V w_890, V h_891, V r_892, V _a889, V[] _rest885) => {
V id_894 = default;
id_894 = ((V)(JsStrBuf.Begin().S("p3c").N(++CID_61).End()));
return Lit(ref _sh[6], _ln[6], id_894, ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_894).S("\"><rect x=\"0\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, w_890)).S("\" height=\"").V(Call(f1_23, V.Undef, h_891)).S("\" rx=\"").V((r_892 is var _t895 && Truthy(_t895) ? _t895 : ((V)(1.5)))).S("\"/></clipPath>").End())));
return default;
}, 3, "", true);
pleats_65 = Fn((V _arrowThis906, int _argc896, V rx_902, V ry_903, V col_904, V btn_905, V[] _rest897) => {
JsStrBuf d_907 = null;
d_907 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(11D)), Fn((V _arrowThis915, int _argc908, V i_914, V _a911, V _a912, V _a913, V[] _rest909) => {
double a_916 = 0;
a_916 = (PI_30 * (0.92 + (ToNum(i_914) * 0.116)));
d_907.S("M0 ").V(Call(f1_23, V.Undef, ((V)((ToNum(ry_903) * 0.3))))).S("L").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Cos(a_916) * ToNum(rx_902)) * 0.94))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Sin(a_916) * ToNum(ry_903)) * 0.94)))));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, rx_902)).S("\" ry=\"").V(Call(f1_23, V.Undef, ry_903)).S("\" fill=\"url(#p3puff)\" opacity=\"0.8\"/><path d=\"").S(d_907.Str).S("\" fill=\"none\" stroke=\"").V(Call(shade_21, V.Undef, col_904, ((V)(0.48)))).S("\" stroke-width=\"0.55\" stroke-linecap=\"round\"/><circle cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(ry_903) * 0.3))))).S("\" r=\"1.5\" fill=\"").V(btn_905).S("\" stroke=\"").V(Call(shade_21, V.Undef, btn_905, ((V)(0.55)))).S("\" stroke-width=\"0.3\"/>").End()));
return default;
}, 4, "", true);
nailRow_66 = Fn((V _arrowThis925, int _argc917, V pts_923, V sp_924, V _a921, V _a922, V[] _rest918) => {
JsStrBuf s_926 = null;
s_926 = JsStrBuf.Local("");
{
double i_927 = 0;
i_927 = 0D;
while (true) {
if (!((i_927 < (ToNum(GetLen(pts_923)) - 1D)))) break;
V a_929 = default;
V b_930 = default;
double L_931 = 0;
double m_932 = 0;
a_929 = GetIdx(pts_923, i_927);
b_930 = GetIdx(pts_923, (i_927 + 1D));
L_931 = Hypot((ToNum(GetI(b_930, 0)) - ToNum(GetI(a_929, 0))), (ToNum(GetI(b_930, 1)) - ToNum(GetI(a_929, 1))));
m_932 = Max(1D, Round((L_931 / ToNum(sp_924))));
{
double k_933 = 0;
k_933 = 0D;
while (true) {
if (!((k_933 < m_932))) break;
double t_935 = 0;
t_935 = (k_933 / m_932);
s_926.S("<circle cx=\"").V(Call(f1_23, V.Undef, Add(GetI(a_929, 0), ((V)(((ToNum(GetI(b_930, 0)) - ToNum(GetI(a_929, 0))) * t_935)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetI(a_929, 1), ((V)(((ToNum(GetI(b_930, 1)) - ToNum(GetI(a_929, 1))) * t_935)))))).S("\" r=\"0.78\" fill=\"url(#p3nail)\" stroke=\"#5a3e12\" stroke-width=\"0.2\"/>");
k_933++;
}
}
i_927++;
}
}
return ((V)(s_926.Str));
return default;
}, 2, "", true);
seatC_67 = Fn((V _arrowThis950, int _argc936, V x_942, V y_943, V z_944, V w_945, V[] _rest937) => {
V h_946 = default;
V d_947 = default;
V col_948 = default;
V o_949 = default;
h_946 = (_argc936 > 4 ? _rest937[0] : V.Undef);
d_947 = (_argc936 > 5 ? _rest937[1] : V.Undef);
col_948 = (_argc936 > 6 ? _rest937[2] : V.Undef);
o_949 = (_argc936 > 7 ? _rest937[3] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[7], _ln[7], ((V)("y")), ((V)("rr")), Arr(x_942, z_944), ((V)((ToNum(w_945) / 2D))), ((V)((ToNum(d_947) / 2D))), ((V)((Min(ToNum(w_945), ToNum(d_947)) * 0.15))), Arr(Arr(y_943, ((V)(1.4)), ((V)(0.97))), Arr(Add(y_943, ((V)(1.4))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_943, h_946)) - 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_943, h_946)) - 1D))), ((V)(1.4)), ((V)(0.99))), Arr(Add(y_943, h_946), ((V)(4.2)), ((V)(0.95))), Arr(Add(Add(y_943, h_946), ((V)(1.6))), ((V)(10D)), ((V)(0.85)))), col_948, ((V)(1D)), ((V)("fab"))), (o_949 is var _t951 && Truthy(_t951) ? _t951 : NewObj(0).V)));
}, 8, "", true);
throwP_68 = Fn((V _arrowThis964, int _argc952, V x_958, V y_959, V z_960, V s_961, V[] _rest953) => {
V col_962 = default;
V o_963 = default;
col_962 = (_argc952 > 4 ? _rest953[0] : V.Undef);
o_963 = (_argc952 > 5 ? _rest953[1] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[8], _ln[8], ((V)("z")), ((V)("rr")), Arr(x_958, Add(y_959, ((V)((ToNum(s_961) / 2D))))), ((V)((ToNum(s_961) / 2D))), ((V)((ToNum(s_961) / 2D))), ((V)((ToNum(s_961) * 0.3))), Arr(Arr(((V)((ToNum(z_960) - 4.5))), ((V)(4D)), ((V)(0.82))), Arr(((V)((ToNum(z_960) - 2.6))), ((V)(1D)), ((V)(0.97))), Arr(z_960, ((V)(0D)), ((V)(1D))), Arr(Add(z_960, ((V)(2.6))), ((V)(1D)), ((V)(0.97))), Arr(Add(z_960, ((V)(4.5))), ((V)(4D)), ((V)(0.82)))), col_962, ((V)(1D)), ((V)("fab"))), (o_963 is var _t965 && Truthy(_t965) ? _t965 : NewObj(0).V)));
}, 6, "", true);
veinsSVG_69 = Fn((V _arrowThis977, int _argc966, V R_972, V w_973, V h_974, V n_975, V[] _rest967) => {
JsStrBuf s_978 = null;
V col_976 = default;
col_976 = (_argc966 > 4 ? _rest967[0] : V.Undef);
s_978 = new JsStrBuf("");
Call(rep_38, V.Undef, n_975, Fn((V _arrowThis985, int _argc979, V _a981, V _a982, V _a983, V _a984, V[] _rest980) => {
double x_986 = 0;
double y_987 = 0;
JsStrBuf d_988 = null;
x_986 = (ToNum(Call(R_972, V.Undef)) * ToNum(w_973));
y_987 = (ToNum(Call(R_972, V.Undef)) * ToNum(h_974));
d_988 = new JsStrBuf(JsStrBuf.Begin().S("M").V(Call(f1_23, V.Undef, ((V)(x_986)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_987)))).End());
Call(rep_38, V.Undef, ((V)(4D)), Fn((V _arrowThis995, int _argc989, V _a991, V _a992, V _a993, V _a994, V[] _rest990) => {
double nx_996 = 0;
double ny_997 = 0;
nx_996 = ((x_986 + 6D) + (ToNum(Call(R_972, V.Undef)) * 14D));
ny_997 = (y_987 + ((ToNum(Call(R_972, V.Undef)) - 0.4) * 6D));
d_988.S("Q").V(Call(f1_23, V.Undef, ((V)((((x_986 + nx_996) / 2D) + ((ToNum(Call(R_972, V.Undef)) - 0.5) * 4D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((((y_987 + ny_997) / 2D) + ((ToNum(Call(R_972, V.Undef)) - 0.5) * 4D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(nx_996)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ny_997))));
x_986 = nx_996;
y_987 = ny_997;
return default;
}, 0, "", true));
s_978.S("<path d=\"").S(d_988.Str).S("\" fill=\"none\" stroke=\"").V((col_976 is var _t998 && Truthy(_t998) ? _t998 : ((V)("#b9ae98")))).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.25 + (ToNum(Call(R_972, V.Undef)) * 0.35)))))).S("\" opacity=\"0.6\"/>");
return default;
}, 0, "", true));
return ((V)(s_978.Str));
return default;
}, 5, "", true);
SetC(N_24, "chester", Fn((V _arrowThis1006, int _argc999, V S_1005, V _a1002, V _a1003, V _a1004, V[] _rest1000) => {
MC[] _mc1097 = _mc;
IC[] _ic1040 = _ic;
V n_1007 = default;
V ch_1008 = default;
V gold_1009 = default;
V lea_1010 = default;
V bou_1011 = default;
V mar_1012 = default;
double SW_1013 = 0;
double AW_1014 = 0;
double Wd_1015 = 0;
double Dp_1016 = 0;
double B0_1017 = 0;
double RT_1018 = 0;
double ST_1019 = 0;
double CT_1020 = 0;
double TOP_1021 = 0;
double BZ0_1022 = 0;
double BZ1_1023 = 0;
double ZF_1024 = 0;
V xs_1025 = default;
double xl_1026 = 0;
double xr_1027 = 0;
V legc_1028 = default;
V F_1029 = default;
V BT_1030 = default;
V pats_1031 = default;
double rollY_1032 = 0;
double rA_1033 = 0;
double rB_1034 = 0;
V rX_1035 = default;
double z0_1036 = 0;
V arm_1037 = default;
V D_1038 = default;
V pal_1039 = default;
n_1007 = (GetC(S_1005, "n", ref _ic1040[20]) is var _t1041 && Truthy(_t1041) ? _t1041 : ((V)(3D)));
ch_1008 = (SEqS(GetC(S_1005, "st", ref _ic1040[21]), "channel") ? V.True : V.False);
gold_1009 = (!(!(Truthy(GetC(S_1005, "gold", ref _ic1040[22])))) ? V.True : V.False);
lea_1010 = (!(!(Truthy(GetC(S_1005, "leather", ref _ic1040[23])))) ? V.True : V.False);
bou_1011 = (!(!(Truthy(GetC(S_1005, "boucle", ref _ic1040[24])))) ? V.True : V.False);
mar_1012 = GetC(S_1005, "plinth", ref _ic1040[25]);
SW_1013 = 58D;
AW_1014 = (Truthy(ch_1008) ? 21D : 24D);
Wd_1015 = ((ToNum(n_1007) * SW_1013) + (AW_1014 * 2D));
Dp_1016 = 94D;
B0_1017 = (Truthy(mar_1012) ? 13D : 9D);
RT_1018 = (B0_1017 + 13D);
ST_1019 = (RT_1018 + 9D);
CT_1020 = (ST_1019 + 13D);
TOP_1021 = (RT_1018 + (Truthy(ch_1008) ? 50D : 46D));
BZ0_1022 = ((-Dp_1016) / 2D);
BZ1_1023 = (BZ0_1022 + 18D);
ZF_1024 = (Dp_1016 / 2D);
xs_1025 = Call(rep_38, V.Undef, n_1007, Fn((V _arrowThis1049, int _argc1042, V i_1048, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
return ((V)(((((-Wd_1015) / 2D) + AW_1014) + (SW_1013 * ToNum(Add(i_1048, ((V)(0.5))))))));
}, 1, "", true));
xl_1026 = (((-Wd_1015) / 2D) + AW_1014);
xr_1027 = ((Wd_1015 / 2D) - AW_1014);
legc_1028 = (Truthy(gold_1009) ? GOLD_26 : (GetC(S_1005, "wood", ref _ic1040[26]) is var _t1050 && Truthy(_t1050) ? _t1050 : ((V)("#4a2c1a"))));
F_1029 = Fn((V _arrowThis1058, int _argc1051, V P_1057, V _a1054, V _a1055, V _a1056, V[] _rest1052) => {
IC[] _ic1059 = _ic;
return ((GetC(P_1057, "c", ref _ic1059[27]) is var _t1060 && !Truthy(_t1060) ? _t1060 : GetC(GetC(P_1057, "c", ref _ic1059[28]), "a", ref _ic1059[29])) is var _t1061 && Truthy(_t1061) ? _t1061 : GetC(P_1057, "a", ref _ic1059[30]));
}, 1, "", true);
BT_1030 = Fn((V _arrowThis1069, int _argc1062, V P_1068, V _a1065, V _a1066, V _a1067, V[] _rest1063) => {
return (Truthy(gold_1009) ? ((V)("#f0c24a")) : Call(shade_21, V.Undef, Call(F_1029, V.Undef, P_1068), ((V)((Truthy(lea_1010) ? 0.62 : 0.72)))));
}, 1, "", true);
pats_1031 = (Truthy(lea_1010) ? Arr(Arr(((V)("p3lea")), ((V)(0.8))), Arr(((V)("p3vel")), ((V)(0.6)))) : (Truthy(bou_1011) ? Arr(Arr(((V)("p3bou")), ((V)(0.55))), Arr(((V)("p3vel")), ((V)(0.3)))) : Arr(Arr(((V)("p3vel")), ((V)(0.55))))));
rollY_1032 = (TOP_1021 - (Truthy(ch_1008) ? 5D : 6D));
rA_1033 = (Truthy(ch_1008) ? (AW_1014 / 2D) : ((AW_1014 / 2D) + 3.2));
rB_1034 = (Truthy(ch_1008) ? 6D : 7.6);
rX_1035 = Fn((V _arrowThis1077, int _argc1070, V sg_1076, V _a1073, V _a1074, V _a1075, V[] _rest1071) => {
return ((V)((ToNum(sg_1076) * (((Wd_1015 / 2D) - (AW_1014 / 2D)) + (Truthy(ch_1008) ? 0D : 3D)))));
}, 1, "", true);
z0_1036 = (BZ0_1022 + 3D);
arm_1037 = FnTup((V _arrowThis1086, int _argc1078, V P_1084, V sg_1085, V _a1082, V _a1083, V[] _rest1079) => {
V f_1087 = default;
double x_1088 = 0;
f_1087 = Call(F_1029, V.Undef, P_1084);
x_1088 = (ToNum(sg_1085) * ((Wd_1015 / 2D) - (AW_1014 / 2D)));
return new Tup(Call(box_12, V.Undef, ((V)(x_1088)), ((V)(RT_1018)), ((V)(((z0_1036 + ZF_1024) / 2D))), ((V)(AW_1014)), ((V)((rollY_1032 - RT_1018))), ((V)((ZF_1024 - z0_1036))), f_1087, Call(fb_36, V.Undef, Lit(ref _sh[9], _ln[9], ((V)(5D))))), Call(solid_11, V.Undef, Call(fb_36, V.Undef, Lit(ref _sh[10], _ln[10], ((V)("z")), ((V)("el")), Arr(Call(rX_1035, V.Undef, sg_1085), ((V)(rollY_1032))), ((V)(rA_1033)), ((V)(rB_1034)), ((V)(18D)), Arr(Arr(((V)(z0_1036)), ((V)(0D)), ((V)(0.9))), Arr(((V)((z0_1036 + 2.5))), ((V)(0D)), ((V)(1D))), Arr(((V)((ZF_1024 - 0.5))), ((V)(0D)), ((V)(1D))), Arr(((V)((ZF_1024 + 2D))), ((V)(0D)), ((V)(0.9)))), f_1087))));
return default;
}, 2, "", true);
D_1038 = Lit(ref _sh[12], _ln[12], ((V)((Wd_1015 + (Truthy(ch_1008) ? 4D : 10D)))), ((V)((Dp_1016 + 6D))), ((V)("sit")), InvokeC(xs_1025, "map", ref _mc1097[44], Fn((V _arrowThis1096, int _argc1089, V x_1095, V _a1092, V _a1093, V _a1094, V[] _rest1090) => {
return Lit(ref _sh[11], _ln[11], x_1095, ((V)(((BZ1_1023 + ZF_1024) / 2D))), ((V)((CT_1020 + 1D))));
}, 1, "", true)));
pal_1039 = Fn((V _arrowThis1104, int _argc1098, V _a1100, V _a1101, V _a1102, V _a1103, V[] _rest1099) => {
MC[] _mc1105 = _mc;
return InvokeC(X_9, "pal", ref _mc1105[45], D_1038, ((V)(0D)));
}, 0, "", true);
SetC(D_1038, "layers", Arr(Lit(ref _sh[16], _ln[16], ((V)(1D)), FnTup((V _arrowThis1113, int _argc1106, V P_1112, V _a1109, V _a1110, V _a1111, V[] _rest1107) => {
V f_1114 = default;
f_1114 = Call(F_1029, V.Undef, P_1112);
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(RT_1018)), ((V)(((BZ0_1022 + BZ1_1023) / 2D))), ((V)((Wd_1015 - 2D))), ((V)(((TOP_1021 - RT_1018) - 4D))), ((V)((BZ1_1023 - BZ0_1022))), f_1114, Call(fb_36, V.Undef, Lit(ref _sh[13], _ln[13], ((V)(4D))))), Call(solid_11, V.Undef, Call(fb_36, V.Undef, Lit(ref _sh[14], _ln[14], ((V)("x")), ((V)("el")), Arr(((V)(((BZ0_1022 + BZ1_1023) / 2D))), ((V)((TOP_1021 - 4D)))), ((V)((((BZ1_1023 - BZ0_1022) / 2D) + 0.6))), ((V)(5D)), ((V)(16D)), Arr(Arr(((V)((((-Wd_1015) / 2D) + 1D))), ((V)(0D)), ((V)(0.82))), Arr(((V)((((-Wd_1015) / 2D) + 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)(((Wd_1015 / 2D) - 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)(((Wd_1015 / 2D) - 1D))), ((V)(0D)), ((V)(0.82)))), f_1114))));
return default;
}, 1, "build", true), Fn((V _arrowThis1123, int _argc1115, V p_1121, V s_1122, V _a1119, V _a1120, V[] _rest1116) => {
V P_1124 = default;
V f_1125 = default;
double w_1126 = 0;
double h_1127 = 0;
P_1124 = Call(pal_1039, V.Undef);
f_1125 = Call(F_1029, V.Undef, P_1124);
w_1126 = (xr_1027 - xl_1026);
h_1127 = ((TOP_1021 - 9.5) - (ST_1019 + 1D));
return ((V)(JsStrBuf.Begin().V(Call(tex_59, V.Undef, s_1122, pats_1031)).S("<g transform=\"").V(Call(plane_44, V.Undef, p_1121, ((V)((BZ1_1023 + 0.1))), ((V)((TOP_1021 - 9.5))), ((V)(xl_1026)))).S("\">").V((Truthy(ch_1008) ? Call(chan_64, V.Undef, ((V)(w_1126)), ((V)(h_1127)), f_1125) : Call(tuft_63, V.Undef, ((V)(w_1126)), ((V)(h_1127)), f_1125, Call(BT_1030, V.Undef, P_1124), Lit(ref _sh[15], _ln[15], ((V)(1D)))))).S("</g>").End()));
return default;
}, 2, "wrap", true)), Lit(ref _sh[18], _ln[18], ((V)(1D)), FnTup((V _arrowThis1135, int _argc1128, V P_1134, V _a1131, V _a1132, V _a1133, V[] _rest1129) => {
return CallT(arm_1037, V.Undef, P_1134, ((V)((-1D))));
}, 1, "build", true), Fn((V _arrowThis1144, int _argc1136, V p_1142, V s_1143, V _a1140, V _a1141, V[] _rest1137) => {
V P_1145 = default;
V f_1146 = default;
V o_1147 = default;
P_1145 = Call(pal_1039, V.Undef);
f_1146 = Call(F_1029, V.Undef, P_1145);
o_1147 = Call(tex_59, V.Undef, s_1143, pats_1031);
if (!(Truthy(ch_1008))) {
double h_1148 = 0;
h_1148 = (((rollY_1032 - rB_1034) - 0.6) - (ST_1019 + 1D));
o_1147 = ((V)(JsStrBuf.Begin().V(o_1147).S("<g transform=\"").V(Call(planeX_45, V.Undef, p_1142, ((V)((xl_1026 + 0.1))), ((V)(((rollY_1032 - rB_1034) - 0.6))), ((V)((BZ1_1023 + 1D))))).S("\">").V(Call(tuft_63, V.Undef, ((V)(((ZF_1024 - BZ1_1023) - 3D))), ((V)(h_1148)), f_1146, Call(BT_1030, V.Undef, P_1145), Lit(ref _sh[17], _ln[17], ((V)(13D))))).S("</g><g transform=\"").V(Call(plane_44, V.Undef, p_1142, ((V)((ZF_1024 + 2.1))), ((V)(rollY_1032)), Call(rX_1035, V.Undef, ((V)((-1D)))))).S("\">").V(Call(pleats_65, V.Undef, ((V)((rA_1033 * 0.88))), ((V)((rB_1034 * 0.88))), f_1146, Call(BT_1030, V.Undef, P_1145))).S("</g>").End()));
}
if (Truthy(lea_1010)) {
o_1147 = ((V)(JsStrBuf.Begin().V(o_1147).S("<g transform=\"").V(Call(plane_44, V.Undef, p_1142, ((V)((ZF_1024 + 0.25))), ((V)(0D)), ((V)((((-Wd_1015) / 2D) + (AW_1014 / 2D)))))).S("\">").V(Call(nailRow_66, V.Undef, Arr(Arr(((V)((((-AW_1014) / 2D) + 1.6))), ((V)((-(RT_1018 + 1.5))))), Arr(((V)((((-AW_1014) / 2D) + 1.6))), ((V)((-(rollY_1032 - rB_1034))))), Arr(((V)(((AW_1014 / 2D) - 1.6))), ((V)((-(rollY_1032 - rB_1034))))), Arr(((V)(((AW_1014 / 2D) - 1.6))), ((V)((-(RT_1018 + 1.5)))))), ((V)(2.3)))).S("</g>").End()));
}
return o_1147;
return default;
}, 2, "wrap", true)), Lit(ref _sh[20], _ln[20], Fn((V _arrowThis1156, int _argc1149, V P_1155, V _a1152, V _a1153, V _a1154, V[] _rest1150) => {
MC[] _mc1170 = _mc;
IC[] _ic1171 = _ic;
V f_1157 = default;
V fl_1158 = default;
V o_1159 = default;
V pc_1160 = default;
f_1157 = Call(F_1029, V.Undef, P_1155);
fl_1158 = Call(mix_22, V.Undef, f_1157, ((V)("#ffffff")), ((V)((Truthy(lea_1010) ? 0.05 : 0.09))));
o_1159 = Arr();
InvokeC(xs_1025, "forEach", ref _mc1170[47], Fn((V _arrowThis1168, int _argc1161, V x_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
MC[] _mc1169 = _mc;
return PushC(o_1159, ref _mc1169[46], Call(seatC_67, V.Undef, x_1167, ((V)(ST_1019)), ((V)((((BZ1_1023 + ZF_1024) / 2D) + 1D))), ((V)((SW_1013 - 2D))), ((V)((CT_1020 - ST_1019))), ((V)(((ZF_1024 - BZ1_1023) - 1D))), fl_1158));
}, 1, "", true));
pc_1160 = (GetC(S_1005, "pil", ref _ic1171[31]) is var _t1172 && Truthy(_t1172) ? _t1172 : ((V)((Truthy(lea_1010) ? "#e9dcc0" : (Truthy(gold_1009) ? "#e9c66a" : (Truthy(bou_1011) ? "#c9a35a" : "#d8b25a"))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1170[49], Fn((V _arrowThis1180, int _argc1173, V sg_1179, V _a1176, V _a1177, V _a1178, V[] _rest1174) => {
MC[] _mc1181 = _mc;
return PushC(o_1159, ref _mc1181[48], Call(throwP_68, V.Undef, ((V)((ToNum(sg_1179) * (((Wd_1015 / 2D) - AW_1014) - 16D)))), ((V)((CT_1020 - 1.5))), ((V)((BZ1_1023 + 5.2))), ((V)(24D)), (LtN(sg_1179, 0D) ? pc_1160 : Call(shade_21, V.Undef, pc_1160, ((V)(0.9))))));
}, 1, "", true));
if (GeN(n_1007, 4D)) {
PushC(o_1159, ref _mc1170[50], Call(solid_11, V.Undef, Call(fb_36, V.Undef, Lit(ref _sh[19], _ln[19], ((V)("z")), ((V)("rr")), Arr(((V)(0D)), ((V)((CT_1020 + 7D)))), ((V)(17D)), ((V)(7.5)), ((V)(6D)), Arr(Arr(((V)((BZ1_1023 + 0.6))), ((V)(3D)), ((V)(0.82))), Arr(((V)((BZ1_1023 + 2.6))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((BZ1_1023 + 5D))), ((V)(0D)), ((V)(1D))), Arr(((V)((BZ1_1023 + 7.4))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((BZ1_1023 + 9.4))), ((V)(3D)), ((V)(0.82)))), (Truthy(gold_1009) ? ((V)("#1f4f3e")) : Call(shade_21, V.Undef, pc_1160, ((V)(1.08))))))));
}
return o_1159;
return default;
}, 1, "build", true), Fn((V _arrowThis1190, int _argc1182, V p_1188, V s_1189, V _a1186, V _a1187, V[] _rest1183) => {
return Call(tex_59, V.Undef, s_1189, pats_1031);
}, 2, "wrap", true)), Lit(ref _sh[22], _ln[22], FnTup((V _arrowThis1198, int _argc1191, V P_1197, V _a1194, V _a1195, V _a1196, V[] _rest1192) => {
return CallT(arm_1037, V.Undef, P_1197, ((V)(1D)));
}, 1, "build", true), Fn((V _arrowThis1207, int _argc1199, V p_1205, V s_1206, V _a1203, V _a1204, V[] _rest1200) => {
V P_1208 = default;
V f_1209 = default;
V o_1210 = default;
P_1208 = Call(pal_1039, V.Undef);
f_1209 = Call(F_1029, V.Undef, P_1208);
o_1210 = Call(tex_59, V.Undef, s_1206, pats_1031);
if (!(Truthy(ch_1008))) {
double h_1211 = 0;
h_1211 = (((rollY_1032 - rB_1034) - 0.6) - (RT_1018 + 1.5));
o_1210 = ((V)(JsStrBuf.Begin().V(o_1210).S("<g transform=\"").V(Call(planeX_45, V.Undef, p_1205, ((V)(((Wd_1015 / 2D) + 0.1))), ((V)(((rollY_1032 - rB_1034) - 0.6))), ((V)((z0_1036 + 1.5))))).S("\">").V(Call(tuft_63, V.Undef, ((V)(((ZF_1024 - z0_1036) - 3D))), ((V)(h_1211)), f_1209, Call(BT_1030, V.Undef, P_1208), Lit(ref _sh[21], _ln[21], ((V)(13D))))).S("</g><g transform=\"").V(Call(plane_44, V.Undef, p_1205, ((V)((ZF_1024 + 2.1))), ((V)(rollY_1032)), Call(rX_1035, V.Undef, ((V)(1D))))).S("\">").V(Call(pleats_65, V.Undef, ((V)((rA_1033 * 0.88))), ((V)((rB_1034 * 0.88))), f_1209, Call(BT_1030, V.Undef, P_1208))).S("</g>").End()));
}
if (Truthy(lea_1010)) {
o_1210 = ((V)(JsStrBuf.Begin().V(o_1210).S("<g transform=\"").V(Call(plane_44, V.Undef, p_1205, ((V)((ZF_1024 + 0.25))), ((V)(0D)), ((V)(((Wd_1015 / 2D) - (AW_1014 / 2D)))))).S("\">").V(Call(nailRow_66, V.Undef, Arr(Arr(((V)((((-AW_1014) / 2D) + 1.6))), ((V)((-(RT_1018 + 1.5))))), Arr(((V)((((-AW_1014) / 2D) + 1.6))), ((V)((-(rollY_1032 - rB_1034))))), Arr(((V)(((AW_1014 / 2D) - 1.6))), ((V)((-(rollY_1032 - rB_1034))))), Arr(((V)(((AW_1014 / 2D) - 1.6))), ((V)((-(RT_1018 + 1.5)))))), ((V)(2.3)))).S("</g>").End()));
}
return o_1210;
return default;
}, 2, "wrap", true))), ref _ic1040[32]);
SetC(D_1038, "build", Fn((V _arrowThis1219, int _argc1212, V P_1218, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
MC[] _mc1222 = _mc;
V f_1220 = default;
V o_1221 = default;
f_1220 = Call(F_1029, V.Undef, P_1218);
o_1221 = Arr();
if (Truthy(mar_1012)) {
InvokeC(o_1221, "push", ref _mc1222[51], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_1015 + 8D))), ((V)((B0_1017 - 3.2))), ((V)((Dp_1016 + 6D))), mar_1012, Call(cer_35, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((B0_1017 - 3.2))), ((V)(0D)), ((V)((Wd_1015 + 1D))), ((V)(3D)), ((V)((Dp_1016 - 1D))), GOLD_26, Call(mt_33, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(1.5))))));
} else {
double lx_1223 = 0;
double lz_1224 = 0;
V L_1225 = default;
lx_1223 = ((Wd_1015 / 2D) - 8D);
lz_1224 = ((Dp_1016 / 2D) - 9D);
L_1225 = Arr(Arr(((V)((-lx_1223))), ((V)((-lz_1224)))), Arr(((V)(lx_1223)), ((V)((-lz_1224)))), Arr(((V)((-lx_1223))), ((V)(lz_1224))), Arr(((V)(lx_1223)), ((V)(lz_1224))));
if (GeN(n_1007, 4D)) {
InvokeC(L_1225, "push", ref _mc1222[52], Arr(((V)(0D)), ((V)(lz_1224))), Arr(((V)(0D)), ((V)((-lz_1224)))));
}
InvokeC(L_1225, "forEach", ref _mc1222[54], Fn((V _arrowThis1237, int _argc1226, V _a1228, V _a1229, V _a1230, V _a1231, V[] _rest1227) => {
MC[] _mc1238 = _mc;
V x_1234 = default;
V z_1236 = default;
{ V _t1232 = ListOf(_a1228);
{ V _t1233 = GetIdx(_t1232, 0D);
x_1234 = _t1233; }
{ V _t1235 = GetIdx(_t1232, 1D);
z_1236 = _t1235; }
}
return InvokeC(o_1221, "push", ref _mc1238[53], Call(ball_14, V.Undef, x_1234, ((V)(0.6)), z_1236, ((V)(4.2)), legc_1028, Object_assign(Lit(ref _sh[25], _ln[25], ((V)(0.92)), ((V)(6D)), ((V)(14D))), (Truthy(gold_1009) ? Call(mt_33, V.Undef, Lit(ref _sh[26], _ln[26], ((V)(1D)))) : Call(wd_34, V.Undef)))), Call(cyl_13, V.Undef, x_1234, ((V)(0D)), z_1236, ((V)(2.2)), ((V)(0.8)), ((V)("#1d140c")), Lit(ref _sh[27], _ln[27], ((V)(10D)))), Call(cyl_13, V.Undef, x_1234, ((V)(7.8)), z_1236, ((V)(3.4)), ((V)((B0_1017 - 7.8))), legc_1028, (Truthy(gold_1009) ? Call(mt_33, V.Undef, Lit(ref _sh[28], _ln[28], ((V)(12D)))) : Call(wd_34, V.Undef, Lit(ref _sh[29], _ln[29], ((V)(12D)))))));
}, 1, "", true));
}
InvokeC(o_1221, "push", ref _mc1222[55], Call(box_12, V.Undef, ((V)(0D)), ((V)(B0_1017)), ((V)(0D)), ((V)(Wd_1015)), ((V)((RT_1018 - B0_1017))), ((V)(Dp_1016)), (Truthy(gold_1009) ? GOLD_26 : f_1220), (Truthy(gold_1009) ? Call(mt_33, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(3D)))) : Call(fb_36, V.Undef, Lit(ref _sh[31], _ln[31], ((V)(4D)))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)((RT_1018 - 1.6))), ((V)((ZF_1024 + 0.35))), ((V)((Wd_1015 - 4D))), ((V)(1.6)), ((V)(1.4)), Call(shade_21, V.Undef, f_1220, ((V)(0.78))), Call(fb_36, V.Undef, Lit(ref _sh[32], _ln[32], ((V)(0.7))))));
InvokeC(o_1221, "push", ref _mc1222[56], Call(box_12, V.Undef, ((V)(0D)), ((V)(RT_1018)), ((V)(((BZ1_1023 + ZF_1024) / 2D))), ((V)((xr_1027 - xl_1026))), ((V)((ST_1019 - RT_1018))), ((V)((ZF_1024 - BZ1_1023))), Call(shade_21, V.Undef, f_1220, ((V)(0.86))), Call(fb_36, V.Undef, Lit(ref _sh[33], _ln[33], ((V)(3D))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)((ST_1019 - 1.2))), ((V)((ZF_1024 + 0.3))), ((V)(((xr_1027 - xl_1026) - 2D))), ((V)(1.2)), ((V)(1.2)), Call(shade_21, V.Undef, f_1220, ((V)(0.74))), Call(fb_36, V.Undef, Lit(ref _sh[34], _ln[34], ((V)(0.6))))));
return o_1221;
return default;
}, 1, "", true), ref _ic1040[33]);
SetC(D_1038, "fx", Fn((V _arrowThis1246, int _argc1239, V c_1245, V _a1242, V _a1243, V _a1244, V[] _rest1240) => {
IC[] _ic1250 = _ic;
V p_1247 = default;
V R_1248 = default;
JsStrBuf fr_1249 = null;
p_1247 = GetC(c_1245, "p", ref _ic1250[34]);
R_1248 = Call(rng_40, V.Undef, (GetC(S_1005, "nm", ref _ic1250[35]) is var _t1251 && Truthy(_t1251) ? _t1251 : ((V)("ch"))));
fr_1249 = JsStrBuf.Local("");
if (Truthy(gold_1009)) {
double h_1252 = 0;
double w_1253 = 0;
JsStrBuf s_1254 = null;
h_1252 = ((RT_1018 - B0_1017) - 2.4);
w_1253 = Wd_1015;
s_1254 = JsStrBuf.Local("");
{
double u_1255 = 0;
u_1255 = 2D;
while (true) {
if (!((u_1255 < (w_1253 - 1D)))) break;
s_1254.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(u_1255)))).S("\" cy=\"1.1\" r=\"0.55\" fill=\"#fff1b0\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(u_1255)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((h_1252 - 0.8))))).S("\" r=\"0.55\" fill=\"#fff1b0\"/>");
u_1255 = (u_1255 + 2.3);
}
}
{
double u_1257 = 0;
u_1257 = 6D;
while (true) {
if (!((u_1257 < (w_1253 - 6D)))) break;
if ((System.Math.Abs((u_1257 - (w_1253 / 2D))) < 14D)) {
goto _cont1258;
}
s_1254.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(u_1257)))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 * 0.55))))).S("c2 -3.2 5 -3.2 6 0s-2 3 -3 1.2\" fill=\"none\" stroke=\"#9a6a14\" stroke-width=\"0.55\"/>");
_cont1258: ;
u_1257 = (u_1257 + 12D);
}
}
s_1254.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) - 11D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 / 2D))))).S("C").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) - 6D))))).S(" -0.5 ").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) - 2D))))).S(" -0.5 ").V(Call(f1_23, V.Undef, ((V)((w_1253 / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 / 2D))))).S("C").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) + 2D))))).S(" -0.5 ").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) + 6D))))).S(" -0.5 ").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) + 11D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 / 2D))))).S("C").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) + 6D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 + 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) + 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 + 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)((w_1253 / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 / 2D))))).S("C").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) - 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 + 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) - 6D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 + 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((w_1253 / 2D) - 11D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1252 / 2D))))).S("Z\" fill=\"url(#p3gold)\" stroke=\"#9a6a14\" stroke-width=\"0.5\"/>");
fr_1249.S("<g transform=\"").V(Call(plane_44, V.Undef, p_1247, ((V)((ZF_1024 + 0.12))), ((V)((RT_1018 - 1.8))), ((V)(((-Wd_1015) / 2D))))).S("\">").S(s_1254.Str).S("</g>");
}
if (Truthy(lea_1010)) {
fr_1249.S("<g transform=\"").V(Call(plane_44, V.Undef, p_1247, ((V)((ZF_1024 + 1.2))), ((V)(0D)), ((V)(0D)))).S("\">").V(Call(nailRow_66, V.Undef, Arr(Arr(((V)((((-Wd_1015) / 2D) + 2D))), ((V)((-(RT_1018 - 3.4))))), Arr(((V)(((Wd_1015 / 2D) - 2D))), ((V)((-(RT_1018 - 3.4)))))), ((V)(2.4)))).S("</g>");
}
if (Truthy(mar_1012)) {
fr_1249.S("<g transform=\"").V(Call(plane_44, V.Undef, p_1247, ((V)(((Dp_1016 / 2D) + 3.06))), ((V)((B0_1017 - 3.4))), ((V)((((-Wd_1015) / 2D) - 4D))))).S("\">").V(Call(veinsSVG_69, V.Undef, R_1248, ((V)((Wd_1015 + 8D))), ((V)((B0_1017 - 3.4))), ((V)(9D)))).S("<rect x=\"0\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, ((V)((Wd_1015 + 8D))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((B0_1017 - 3.4))))).S("\" fill=\"url(#p3glass)\" opacity=\"0.5\"/></g>");
}
return Lit(ref _sh[35], _ln[35], PATS_60, ((V)(fr_1249.Str)));
return default;
}, 1, "", true), ref _ic1040[36]);
return D_1038;
return default;
}, 1, "", true), ref _ic527[37]);
SetC(N_24, "cloudPit", Fn((V _arrowThis1266, int _argc1259, V S_1265, V _a1262, V _a1263, V _a1264, V[] _rest1260) => {
MC[] _mc1406 = _mc;
IC[] _ic1282 = _ic;
V n_1267 = default;
double a0_1268 = 0;
double a1_1269 = 0;
double da_1270 = 0;
double RF_1271 = 0;
double RO_1272 = 0;
double RB_1273 = 0;
double zc_1274 = 0;
V F_1275 = default;
V Pp_1276 = default;
V wedge_1277 = default;
V wsol_1278 = default;
V puffR_1279 = default;
V mods_1280 = default;
V D_1281 = default;
n_1267 = (GetC(S_1265, "n", ref _ic1282[38]) is var _t1283 && Truthy(_t1283) ? _t1283 : ((V)(5D)));
a0_1268 = (PI_30 * 0.95);
a1_1269 = (PI_30 * 2.05);
da_1270 = ((a1_1269 - a0_1268) / ToNum(n_1267));
RF_1271 = 54D;
RO_1272 = 126D;
RB_1273 = 104D;
zc_1274 = ((RO_1272 - (FdLibm.Sin((PI_30 - a0_1268)) * RO_1272)) / 2D);
F_1275 = Fn((V _arrowThis1291, int _argc1284, V P_1290, V _a1287, V _a1288, V _a1289, V[] _rest1285) => {
IC[] _ic1292 = _ic;
return ((GetC(P_1290, "c", ref _ic1292[39]) is var _t1293 && !Truthy(_t1293) ? _t1293 : GetC(GetC(P_1290, "c", ref _ic1292[40]), "a", ref _ic1292[41])) is var _t1294 && Truthy(_t1294) ? _t1294 : GetC(P_1290, "a", ref _ic1292[42]));
}, 1, "", true);
Pp_1276 = FnTup((V _arrowThis1303, int _argc1295, V r_1301, V t_1302, V _a1299, V _a1300, V[] _rest1296) => {
return new Tup(((V)((FdLibm.Cos(ToNum(t_1302)) * ToNum(r_1301)))), ((V)((zc_1274 + (FdLibm.Sin(ToNum(t_1302)) * ToNum(r_1301))))));
}, 2, "", true);
wedge_1277 = Fn((V _arrowThis1316, int _argc1304, V r0_1310, V r1_1311, V t0_1312, V t1_1313, V[] _rest1305) => {
MC[] _mc1357 = _mc;
double tm_1317 = 0;
V C_1318 = default;
V o_1319 = default;
double d1_1320 = 0;
double d0_1321 = 0;
V bz_1322 = default;
V arc_1323 = default;
V rc_1314 = default;
V m_1315 = default;
rc_1314 = (_argc1304 > 4 ? _rest1305[0] : V.Undef);
m_1315 = (_argc1304 > 5 ? _rest1305[1] : V.Undef);
tm_1317 = (ToNum(Add(t0_1312, t1_1313)) / 2D);
C_1318 = Call(Pp_1276, V.Undef, ((V)((ToNum(Add(r0_1310, r1_1311)) / 2D))), ((V)(tm_1317)));
o_1319 = Arr();
d1_1320 = (ToNum(rc_1314) / ToNum(r1_1311));
d0_1321 = (ToNum(rc_1314) / ToNum(r0_1310));
bz_1322 = Fn((V _arrowThis1333, int _argc1324, V a_1330, V k_1331, V b_1332, V _a1329, V[] _rest1325) => {
MC[] _mc1343 = _mc;
return InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "forEach", ref _mc1343[58], Fn((V _arrowThis1341, int _argc1334, V s_1340, V _a1337, V _a1338, V _a1339, V[] _rest1335) => {
MC[] _mc1342 = _mc;
return PushC(o_1319, ref _mc1342[57], Arr(((V)((((((1D - ToNum(s_1340)) * (1D - ToNum(s_1340))) * ToNum(GetI(a_1330, 0))) + (((2D * (1D - ToNum(s_1340))) * ToNum(s_1340)) * ToNum(GetI(k_1331, 0)))) + ((ToNum(s_1340) * ToNum(s_1340)) * ToNum(GetI(b_1332, 0)))))), ((V)((((((1D - ToNum(s_1340)) * (1D - ToNum(s_1340))) * ToNum(GetI(a_1330, 1))) + (((2D * (1D - ToNum(s_1340))) * ToNum(s_1340)) * ToNum(GetI(k_1331, 1)))) + ((ToNum(s_1340) * ToNum(s_1340)) * ToNum(GetI(b_1332, 1))))))));
}, 1, "", true));
}, 3, "", true);
arc_1323 = Fn((V _arrowThis1353, int _argc1344, V r_1350, V ta_1351, V tb_1352, V _a1349, V[] _rest1345) => {
MC[] _mc1356 = _mc;
{
double i_1354 = 0;
i_1354 = 0D;
while (true) {
if (!(Le(((V)(i_1354)), m_1315))) break;
PushC(o_1319, ref _mc1356[59], Call(Pp_1276, V.Undef, r_1350, Add(ta_1351, ((V)((((ToNum(tb_1352) - ToNum(ta_1351)) * i_1354) / ToNum(m_1315)))))));
i_1354++;
}
}
return default;
}, 3, "", true);
PushC(o_1319, ref _mc1357[60], Call(Pp_1276, V.Undef, ((V)((ToNum(r1_1311) - ToNum(rc_1314)))), t0_1312));
Call(bz_1322, V.Undef, Call(Pp_1276, V.Undef, ((V)((ToNum(r1_1311) - ToNum(rc_1314)))), t0_1312), Call(Pp_1276, V.Undef, r1_1311, t0_1312), Call(Pp_1276, V.Undef, r1_1311, Add(t0_1312, ((V)(d1_1320)))));
Call(arc_1323, V.Undef, r1_1311, Add(t0_1312, ((V)(d1_1320))), ((V)((ToNum(t1_1313) - d1_1320))));
Call(bz_1322, V.Undef, Call(Pp_1276, V.Undef, r1_1311, ((V)((ToNum(t1_1313) - d1_1320)))), Call(Pp_1276, V.Undef, r1_1311, t1_1313), Call(Pp_1276, V.Undef, ((V)((ToNum(r1_1311) - ToNum(rc_1314)))), t1_1313));
PushC(o_1319, ref _mc1357[61], Call(Pp_1276, V.Undef, Add(r0_1310, rc_1314), t1_1313));
Call(bz_1322, V.Undef, Call(Pp_1276, V.Undef, Add(r0_1310, rc_1314), t1_1313), Call(Pp_1276, V.Undef, r0_1310, t1_1313), Call(Pp_1276, V.Undef, r0_1310, ((V)((ToNum(t1_1313) - d0_1321)))));
Call(arc_1323, V.Undef, r0_1310, ((V)((ToNum(t1_1313) - d0_1321))), Add(t0_1312, ((V)(d0_1321))));
Call(bz_1322, V.Undef, Call(Pp_1276, V.Undef, r0_1310, Add(t0_1312, ((V)(d0_1321)))), Call(Pp_1276, V.Undef, r0_1310, t0_1312), Call(Pp_1276, V.Undef, Add(r0_1310, rc_1314), t0_1312));
return Lit(ref _sh[36], _ln[36], C_1318, InvokeC(o_1319, "map", ref _mc1357[62], FnTup((V _arrowThis1365, int _argc1358, V p_1364, V _a1361, V _a1362, V _a1363, V[] _rest1359) => {
return new Tup(((V)((ToNum(GetI(p_1364, 0)) - ToNum(GetI(C_1318, 0))))), ((V)((ToNum(GetI(p_1364, 1)) - ToNum(GetI(C_1318, 1))))));
}, 1, "", true)));
return default;
}, 6, "", true);
wsol_1278 = Fn((V _arrowThis1376, int _argc1366, V W_1372, V rings_1373, V col_1374, V o_1375, V[] _rest1367) => {
IC[] _ic1377 = _ic;
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[37], _ln[37], ((V)("y")), ((V)("poly")), GetC(W_1372, "c", ref _ic1377[43]), GetC(W_1372, "pts", ref _ic1377[44]), rings_1373, col_1374), o_1375));
}, 4, "", true);
puffR_1279 = Fn((V _arrowThis1387, int _argc1378, V y0_1384, V y1_1385, V top_1386, V _a1383, V[] _rest1379) => {
return Arr(Arr(y0_1384, ((V)(0D)), ((V)(0.95))), Arr(Add(y0_1384, ((V)(3D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(y1_1385) - (Truthy(top_1386) ? 7D : 5D)))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(y1_1385) - (Truthy(top_1386) ? 3D : 2D)))), ((V)(0D)), ((V)((Truthy(top_1386) ? 0.94 : 0.97)))), Arr(y1_1385, ((V)(0D)), ((V)((Truthy(top_1386) ? 0.8 : 0.88)))));
}, 3, "", true);
mods_1280 = Call(rep_38, V.Undef, n_1267, Fn((V _arrowThis1395, int _argc1388, V i_1394, V _a1391, V _a1392, V _a1393, V[] _rest1389) => {
return Lit(ref _sh[38], _ln[38], ((V)((a0_1268 + (da_1270 * ToNum(i_1394))))), ((V)((a0_1268 + (da_1270 * ToNum(Add(i_1394, ((V)(1D)))))))), ((V)((a0_1268 + (da_1270 * ToNum(Add(i_1394, ((V)(0.5)))))))));
}, 1, "", true));
D_1281 = Lit(ref _sh[40], _ln[40], ((V)(((RO_1272 * 2D) + 4D))), ((V)(((RO_1272 + (FdLibm.Sin((PI_30 - a0_1268)) * RO_1272)) + 4D))), ((V)("sit")), InvokeC(mods_1280, "map", ref _mc1406[63], Fn((V _arrowThis1403, int _argc1396, V m_1402, V _a1399, V _a1400, V _a1401, V[] _rest1397) => {
IC[] _ic1405 = _ic;
Tup q_1404 = default;
q_1404 = CallT(Pp_1276, V.Undef, ((V)(80D)), GetC(m_1402, "t", ref _ic1405[45]));
return Lit(ref _sh[39], _ln[39], q_1404.Get(0), q_1404.Get(1), ((V)(26D)), ((V)(((FdLibm.Atan2((-FdLibm.Cos(ToNum(GetC(m_1402, "t", ref _ic1405[46])))), (-FdLibm.Sin(ToNum(GetC(m_1402, "t", ref _ic1405[47]))))) * 180D) / PI_30))));
return default;
}, 1, "", true)));
SetC(D_1281, "build", Fn((V _arrowThis1414, int _argc1407, V P_1413, V _a1410, V _a1411, V _a1412, V[] _rest1408) => {
MC[] _mc1441 = _mc;
V f_1415 = default;
V sc_1416 = default;
V bc_1417 = default;
V o_1418 = default;
V backs_1419 = default;
f_1415 = Call(F_1275, V.Undef, P_1413);
sc_1416 = Call(mix_22, V.Undef, f_1415, ((V)("#ffffff")), ((V)(0.06)));
bc_1417 = Call(shade_21, V.Undef, f_1415, ((V)(0.97)));
o_1418 = Arr();
backs_1419 = Arr();
InvokeC(mods_1280, "forEach", ref _mc1441[69], Fn((V _arrowThis1427, int _argc1420, V m_1426, V _a1423, V _a1424, V _a1425, V[] _rest1421) => {
MC[] _mc1429 = _mc;
IC[] _ic1428 = _ic;
PushC(o_1418, ref _mc1429[64], Call(wsol_1278, V.Undef, Call(wedge_1277, V.Undef, ((V)(60D)), ((V)(120D)), Add(GetC(m_1426, "t0", ref _ic1428[48]), ((V)(0.012))), ((V)((ToNum(GetC(m_1426, "t1", ref _ic1428[49])) - 0.012))), ((V)(4D)), ((V)(5D))), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.97))), Arr(((V)(4.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.98)))), ((V)("#3a332c")), Call(wd_34, V.Undef)));
PushC(o_1418, ref _mc1429[65], Call(wsol_1278, V.Undef, Call(wedge_1277, V.Undef, ((V)(RF_1271)), ((V)(RO_1272)), GetC(m_1426, "t0", ref _ic1428[50]), GetC(m_1426, "t1", ref _ic1428[51]), ((V)(9D)), ((V)(6D))), Call(puffR_1279, V.Undef, ((V)(5D)), ((V)(26D))), sc_1416, Call(fb_36, V.Undef)));
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _mc1429[68], Fn((V _arrowThis1437, int _argc1430, V h_1436, V _a1433, V _a1434, V _a1435, V[] _rest1431) => {
MC[] _mc1440 = _mc;
IC[] _ic1439 = _ic;
V b_1438 = default;
b_1438 = Call(wsol_1278, V.Undef, Call(wedge_1277, V.Undef, ((V)(RB_1273)), ((V)(RO_1272)), Add(GetC(m_1426, "t0", ref _ic1439[52]), ((V)(((da_1270 * ToNum(h_1436)) / 2D)))), Add(GetC(m_1426, "t0", ref _ic1439[53]), ((V)(((da_1270 * ToNum(Add(h_1436, ((V)(1D))))) / 2D)))), ((V)(6D)), ((V)(4D))), Call(puffR_1279, V.Undef, ((V)(26.1)), ((V)(55D)), ((V)(1D))), bc_1417, Call(fb_36, V.Undef));
PushC(backs_1419, ref _mc1440[66], b_1438);
PushC(o_1418, ref _mc1440[67], b_1438);
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((a0_1268 + (da_1270 * 0.28)))), GetI(backs_1419, 0), ((V)("#b9a48a"))), Arr(((V)((a1_1269 - (da_1270 * 0.28)))), GetIdx(backs_1419, (ToNum(GetLen(backs_1419)) - 1D)), ((V)("#c9a35a")))), "forEach", ref _mc1441[71], Fn((V _arrowThis1455, int _argc1442, V _a1444, V _a1445, V _a1446, V _a1447, V[] _rest1443) => {
MC[] _mc1459 = _mc;
IC[] _ic1458 = _ic;
Tup q_1456 = default;
V b_1457 = default;
V t_1450 = default;
V par_1452 = default;
V col_1454 = default;
{ V _t1448 = ListOf(_a1444);
{ V _t1449 = GetIdx(_t1448, 0D);
t_1450 = _t1449; }
{ V _t1451 = GetIdx(_t1448, 1D);
par_1452 = _t1451; }
{ V _t1453 = GetIdx(_t1448, 2D);
col_1454 = _t1453; }
}
q_1456 = CallT(Pp_1276, V.Undef, ((V)(97D)), t_1450);
b_1457 = Call(ball_14, V.Undef, q_1456.Get(0), ((V)(26.2)), q_1456.Get(1), ((V)(10D)), col_1454, Lit(ref _sh[41], _ln[41], ((V)(1.1)), ((V)(0.92)), ((V)(0.62)), ((V)(1D)), ((V)("fab")), Add(t_1450, ((V)((PI_30 / 2D))))));
SetC(b_1457, "par", par_1452, ref _ic1458[54]);
SetC(b_1457, "fn", Arr(((V)((-FdLibm.Cos(ToNum(t_1450))))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(t_1450)))))), ref _ic1458[55]);
PushC(o_1418, ref _mc1459[70], b_1457);
return default;
}, 1, "", true));
return o_1418;
return default;
}, 1, "", true), ref _ic1282[56]);
SetC(D_1281, "fx", Fn((V _arrowThis1466, int _argc1460, V _a1462, V _a1463, V _a1464, V _a1465, V[] _rest1461) => {
return Lit(ref _sh[42], _ln[42], PATS_60);
}, 0, "", true), ref _ic1282[57]);
return D_1281;
return default;
}, 1, "", true), ref _ic527[58]);
SetC(N_24, "vipPods", Fn((V _arrowThis1474, int _argc1467, V S_1473, V _a1470, V _a1471, V _a1472, V[] _rest1468) => {
MC[] _mc1540 = _mc;
IC[] _ic1493 = _ic;
V n_1475 = default;
double PW_1476 = 0;
double CW_1477 = 0;
double Wd_1478 = 0;
V xs_1479 = default;
V cxs_1480 = default;
V SHL_1481 = default;
V GUN_1482 = default;
V CY_1483 = default;
V F_1484 = default;
V u_1485 = default;
V nv_1486 = default;
V S0_1487 = default;
V S1_1488 = default;
V add_1489 = default;
V D_1490 = default;
V pod_1491 = default;
V con_1492 = default;
n_1475 = (GetC(S_1473, "n", ref _ic1493[59]) is var _t1494 && Truthy(_t1494) ? _t1494 : ((V)(3D)));
PW_1476 = 62D;
CW_1477 = 13D;
Wd_1478 = ((ToNum(n_1475) * PW_1476) + (ToNum(Add(n_1475, ((V)(1D)))) * CW_1477));
xs_1479 = Call(rep_38, V.Undef, n_1475, Fn((V _arrowThis1502, int _argc1495, V i_1501, V _a1498, V _a1499, V _a1500, V[] _rest1496) => {
return ((V)((((((-Wd_1478) / 2D) + CW_1477) + (PW_1476 / 2D)) + (ToNum(i_1501) * (PW_1476 + CW_1477)))));
}, 1, "", true));
cxs_1480 = Call(rep_38, V.Undef, Add(n_1475, ((V)(1D))), Fn((V _arrowThis1510, int _argc1503, V i_1509, V _a1506, V _a1507, V _a1508, V[] _rest1504) => {
return ((V)(((((-Wd_1478) / 2D) + (CW_1477 / 2D)) + (ToNum(i_1509) * (PW_1476 + CW_1477)))));
}, 1, "", true));
SHL_1481 = ((V)("#e9ebee"));
GUN_1482 = ((V)("#2a2d34"));
CY_1483 = ((V)("#4fe0ff"));
F_1484 = Fn((V _arrowThis1518, int _argc1511, V P_1517, V _a1514, V _a1515, V _a1516, V[] _rest1512) => {
IC[] _ic1519 = _ic;
return ((GetC(P_1517, "c", ref _ic1519[60]) is var _t1520 && !Truthy(_t1520) ? _t1520 : GetC(GetC(P_1517, "c", ref _ic1519[61]), "a", ref _ic1519[62])) is var _t1521 && Truthy(_t1521) ? _t1521 : ((V)("#2a2a30")));
}, 1, "", true);
u_1485 = Arr(((V)((-0.433))), ((V)(0.9)));
nv_1486 = Arr(((V)(0.9)), ((V)(0.433)));
S0_1487 = Arr(((V)((-26D))), ((V)(34D)));
S1_1488 = Arr(((V)((-52D))), ((V)(88D)));
add_1489 = FnTup((V _arrowThis1531, int _argc1522, V a_1528, V b_1529, V k_1530, V _a1527, V[] _rest1523) => {
return new Tup(Add(GetI(a_1528, 0), ((V)((ToNum(GetI(b_1529, 0)) * ToNum(k_1530))))), Add(GetI(a_1528, 1), ((V)((ToNum(GetI(b_1529, 1)) * ToNum(k_1530))))));
}, 3, "", true);
D_1490 = Lit(ref _sh[44], _ln[44], ((V)((Wd_1478 + 8D))), ((V)(132D)), ((V)("sit")), InvokeC(xs_1479, "map", ref _mc1540[72], Fn((V _arrowThis1539, int _argc1532, V x_1538, V _a1535, V _a1536, V _a1537, V[] _rest1533) => {
return Lit(ref _sh[43], _ln[43], x_1538, ((V)(2D)), ((V)(44D)));
}, 1, "", true)));
SetC(D_1490, "build", Fn((V _arrowThis1548, int _argc1541, V P_1547, V _a1544, V _a1545, V _a1546, V[] _rest1542) => {
MC[] _mc1572 = _mc;
V o_1549 = default;
o_1549 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)((Wd_1478 + 6D))), ((V)(4D)), ((V)(122D)), ((V)("#1c1d22")), Call(mt_33, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(65.2)), ((V)((Wd_1478 + 2D))), ((V)(1.2)), ((V)(0.8)), CY_1483, Call(em_25, V.Undef, Lit(ref _sh[46], _ln[46], ((V)(0.3))))));
InvokeC(xs_1479, "forEach", ref _mc1572[76], Fn((V _arrowThis1557, int _argc1550, V x_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
MC[] _mc1558 = _mc;
InvokeC(o_1549, "push", ref _mc1558[73], Call(cyl_13, V.Undef, x_1556, ((V)(4D)), ((V)((-4D))), ((V)(22D)), ((V)(5D)), GUN_1482, Call(mt_33, V.Undef, Lit(ref _sh[47], _ln[47], ((V)(17D)), ((V)(24D))))), Call(cyl_13, V.Undef, x_1556, ((V)(9D)), ((V)((-4D))), ((V)(19D)), ((V)(0.8)), CY_1483, Call(em_25, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(14.6)), ((V)(24D))))));
InvokeC(Arr(Arr(((V)((-12D))), ((V)((-14D)))), Arr(((V)(12D)), ((V)((-14D)))), Arr(((V)(0D)), ((V)(8D)))), "forEach", ref _mc1558[75], Fn((V _arrowThis1570, int _argc1559, V _a1561, V _a1562, V _a1563, V _a1564, V[] _rest1560) => {
MC[] _mc1571 = _mc;
V dx_1567 = default;
V dz_1569 = default;
{ V _t1565 = ListOf(_a1561);
{ V _t1566 = GetIdx(_t1565, 0D);
dx_1567 = _t1566; }
{ V _t1568 = GetIdx(_t1565, 1D);
dz_1569 = _t1568; }
}
return InvokeC(o_1549, "push", ref _mc1571[74], Call(cyl_13, V.Undef, Add(x_1556, dx_1567), ((V)(9.8)), Add(((V)((-4D))), dz_1569), ((V)(2.5)), ((V)(11D)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(10D)), ((V)(1D))))), Call(cyl_13, V.Undef, Add(x_1556, dx_1567), ((V)(12.6)), Add(((V)((-4D))), dz_1569), ((V)(3.3)), ((V)(2.4)), ((V)("#16171b")), Lit(ref _sh[50], _ln[50], ((V)(10D)))));
}, 1, "", true));
return default;
}, 1, "", true));
return o_1549;
return default;
}, 1, "", true), ref _ic1493[63]);
pod_1491 = Fn((V _arrowThis1581, int _argc1573, V x_1579, V i_1580, V _a1577, V _a1578, V[] _rest1574) => {
return Lit(ref _sh[63], _ln[63], Fn((V _arrowThis1589, int _argc1582, V P_1588, V _a1585, V _a1586, V _a1587, V[] _rest1583) => {
MC[] _mc1595 = _mc;
V L_1590 = default;
V LL_1591 = default;
V o_1592 = default;
double hw_1593 = 0;
Tup H_1594 = default;
L_1590 = Call(F_1484, V.Undef, P_1588);
LL_1591 = Call(mix_22, V.Undef, L_1590, ((V)("#ffffff")), ((V)(0.08)));
o_1592 = Arr();
hw_1593 = (PW_1476 / 2D);
InvokeC(o_1592, "push", ref _mc1595[77], Call(box_12, V.Undef, x_1579, ((V)(20D)), ((V)((-2D))), ((V)((PW_1476 - 8D))), ((V)(13D)), ((V)(54D)), SHL_1481, Call(cer_35, V.Undef, Lit(ref _sh[51], _ln[51], ((V)(9D))))), Call(box_12, V.Undef, x_1579, ((V)(21D)), ((V)(25D)), ((V)((PW_1476 - 12D))), ((V)(1D)), ((V)(1D)), CY_1483, Call(em_25, V.Undef, Lit(ref _sh[52], _ln[52], ((V)(0.3))))));
PushC(o_1592, ref _mc1595[78], Call(prism_19, V.Undef, ((V)(((ToNum(x_1579) - hw_1593) + 7D))), ((V)((ToNum(Add(x_1579, ((V)(hw_1593)))) - 7D))), Arr(Arr(((V)((-25D))), ((V)(33D))), Arr(((V)(25D)), ((V)(36D))), Arr(((V)(25D)), ((V)(44.5))), Arr(((V)((-25D))), ((V)(41.5)))), LL_1591, Lit(ref _sh[53], _ln[53], ((V)(1D)), ((V)("paint")))));
InvokeC(o_1592, "push", ref _mc1595[79], Call(prism_19, V.Undef, ((V)(((ToNum(x_1579) - hw_1593) + 3D))), ((V)((ToNum(Add(x_1579, ((V)(hw_1593)))) - 3D))), Arr(Call(add_1489, V.Undef, S0_1487, nv_1486, ((V)((-5D)))), Call(add_1489, V.Undef, S1_1488, nv_1486, ((V)((-5D)))), S1_1488, S0_1487), SHL_1481, Call(cer_35, V.Undef)), Call(prism_19, V.Undef, ((V)(((ToNum(x_1579) - hw_1593) + 8D))), ((V)((ToNum(Add(x_1579, ((V)(hw_1593)))) - 8D))), Arr(S0_1487, S1_1488, Call(add_1489, V.Undef, S1_1488, nv_1486, ((V)(8D))), Call(add_1489, V.Undef, S0_1487, nv_1486, ((V)(8D)))), L_1590, Lit(ref _sh[54], _ln[54], ((V)(1D)), ((V)("paint")))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1595[81], Fn((V _arrowThis1603, int _argc1596, V sg_1602, V _a1599, V _a1600, V _a1601, V[] _rest1597) => {
MC[] _mc1604 = _mc;
return PushC(o_1592, ref _mc1604[80], Call(prism_19, V.Undef, ((V)((ToNum(Add(x_1579, ((V)((ToNum(sg_1602) * (hw_1593 - 8D)))))) - (GtN(sg_1602, 0D) ? 0D : 3.4)))), Add(Add(x_1579, ((V)((ToNum(sg_1602) * (hw_1593 - 8D))))), ((V)((GtN(sg_1602, 0D) ? 3.4 : 0D)))), Arr(Call(add_1489, V.Undef, S0_1487, nv_1486, ((V)(0.4))), Call(add_1489, V.Undef, S1_1488, nv_1486, ((V)(0.4))), Call(add_1489, V.Undef, S1_1488, nv_1486, ((V)(11D))), Call(add_1489, V.Undef, S0_1487, nv_1486, ((V)(11D)))), Call(shade_21, V.Undef, L_1590, ((V)(0.9))), Lit(ref _sh[55], _ln[55], ((V)(1D)), ((V)("paint")))));
}, 1, "", true));
H_1594 = CallT(add_1489, V.Undef, Call(add_1489, V.Undef, S1_1488, nv_1486, ((V)(11D))), u_1485, ((V)((-9D))));
PushC(o_1592, ref _mc1595[82], Call(ball_14, V.Undef, x_1579, ((V)((ToNum(H_1594.Get(1)) - 5.5))), H_1594.Get(0), ((V)(13D)), LL_1591, Lit(ref _sh[56], _ln[56], ((V)(1.25)), ((V)(0.5)), ((V)(0.55)), ((V)(1D)), ((V)("paint")), ((V)(6D)), ((V)(16D)))));
InvokeC(o_1592, "push", ref _mc1595[83], Call(prism_19, V.Undef, ((V)(((ToNum(x_1579) - hw_1593) + 7D))), ((V)((ToNum(Add(x_1579, ((V)(hw_1593)))) - 7D))), Arr(Arr(((V)(22D)), ((V)(30D))), Arr(((V)(60D)), ((V)(37D))), Arr(((V)(61D)), ((V)(40D))), Arr(((V)(22D)), ((V)(34D)))), SHL_1481, Call(cer_35, V.Undef)), Call(prism_19, V.Undef, ((V)(((ToNum(x_1579) - hw_1593) + 8D))), ((V)((ToNum(Add(x_1579, ((V)(hw_1593)))) - 8D))), Arr(Arr(((V)(24D)), ((V)(34.5))), Arr(((V)(61D)), ((V)(40.5))), Arr(((V)(61D)), ((V)(48D))), Arr(((V)(24D)), ((V)(43.5)))), LL_1591, Lit(ref _sh[57], _ln[57], ((V)(1D)), ((V)("paint")))), Call(box_12, V.Undef, x_1579, ((V)(38D)), ((V)(63.4)), ((V)((PW_1476 - 18D))), ((V)(2.4)), ((V)(2.4)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(1D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1595[85], Fn((V _arrowThis1612, int _argc1605, V sg_1611, V _a1608, V _a1609, V _a1610, V[] _rest1606) => {
MC[] _mc1614 = _mc;
V ax_1613 = default;
ax_1613 = Add(x_1579, ((V)((ToNum(sg_1611) * (hw_1593 - 3.5)))));
InvokeC(o_1592, "push", ref _mc1614[84], Call(box_12, V.Undef, ax_1613, ((V)(30D)), ((V)((-6D))), ((V)(7D)), ((V)(19D)), ((V)(54D)), SHL_1481, Call(cer_35, V.Undef, Lit(ref _sh[59], _ln[59], ((V)(3D))))), Call(box_12, V.Undef, ax_1613, ((V)(49D)), ((V)((-6D))), ((V)(8D)), ((V)(3D)), ((V)(52D)), L_1590, Lit(ref _sh[60], _ln[60], ((V)(1.5)), ((V)(1D)), ((V)("paint")))), Call(slab_15, V.Undef, ax_1613, ((V)(38D)), ((V)(21.4)), ((V)(5D)), ((V)(6D)), ((V)(0.6)), ((V)("#0e1a24")), Lit(ref _sh[61], _ln[61], ((V)(1D)))), Call(slab_15, V.Undef, ax_1613, ((V)(39D)), ((V)(21.9)), ((V)(3.6)), ((V)(4D)), ((V)(0.3)), CY_1483, Call(em_25, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(0.6))))));
return default;
}, 1, "", true));
return o_1592;
return default;
}, 1, "build", true), Fn((V _arrowThis1623, int _argc1615, V p_1621, V s_1622, V _a1619, V _a1620, V[] _rest1616) => {
MC[] _mc1631 = _mc;
IC[] _ic1641 = _ic;
V L_1624 = default;
V q_1625 = default;
double w_1626 = 0;
Tup O_1627 = default;
V cl_1628 = default;
JsStrBuf ch_1629 = null;
V pm_1630 = default;
L_1624 = Call(F_1484, V.Undef, InvokeC(X_9, "pal", ref _mc1631[86], D_1490, ((V)(0D))));
q_1625 = Call(p_1621, V.Undef, x_1579, ((V)(20D)), ((V)((-2D))));
w_1626 = (PW_1476 - 16D);
O_1627 = CallT(add_1489, V.Undef, Call(add_1489, V.Undef, S1_1488, nv_1486, ((V)(8.1))), u_1485, ((V)((-0.5))));
cl_1628 = Call(clipR_62, V.Undef, ((V)(w_1626)), ((V)(46D)), ((V)(3D)));
ch_1629 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(7D)), Fn((V _arrowThis1639, int _argc1632, V j_1638, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
double v_1640 = 0;
v_1640 = (5D + (ToNum(j_1638) * 6D));
ch_1629.S("<path d=\"M0 ").N(v_1640).S("H").N(w_1626).S("\" stroke=\"").V(Call(shade_21, V.Undef, L_1624, ((V)(0.5)))).S("\" stroke-width=\"0.7\"/><path d=\"M0 ").N((v_1640 + 0.7)).S("H").N(w_1626).S("\" stroke=\"#ffffff\" stroke-opacity=\"0.16\" stroke-width=\"0.45\"/><path d=\"M1 ").N((v_1640 - 1.6)).S("H").N((w_1626 - 1D)).S("\" stroke=\"").V(Call(shade_21, V.Undef, L_1624, ((V)(1.6)))).S("\" stroke-opacity=\"0.35\" stroke-width=\"0.25\" stroke-dasharray=\"1 0.8\"/>");
return default;
}, 1, "", true));
pm_1630 = Call(mtx_43, V.Undef, Call(p_1621, V.Undef, ((V)((ToNum(x_1579) - (w_1626 / 2D)))), O_1627.Get(1), O_1627.Get(0)), Call(p_1621, V.Undef, ((V)(((ToNum(x_1579) - (w_1626 / 2D)) + 1D))), O_1627.Get(1), O_1627.Get(0)), Call(p_1621, V.Undef, ((V)((ToNum(x_1579) - (w_1626 / 2D)))), ((V)((ToNum(O_1627.Get(1)) - ToNum(GetI(u_1485, 1))))), ((V)((ToNum(O_1627.Get(0)) - ToNum(GetI(u_1485, 0)))))));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(P2_42, V.Undef, q_1625)).S(";-1.3 ").V(Call(P2_42, V.Undef, q_1625)).S(";0.9 ").V(Call(P2_42, V.Undef, q_1625)).S(";-0.5 ").V(Call(P2_42, V.Undef, q_1625)).S(";0 ").V(Call(P2_42, V.Undef, q_1625)).End())), ((V)(4.6)), ((V)(((-ToNum(i_1580)) * 1.3))))).V(Call(tex_59, V.Undef, s_1622, Arr(Arr(((V)("p3lea")), ((V)(0.85))), Arr(((V)("p3vel")), ((V)(0.8)))))).S("<g transform=\"").V(pm_1630).S("\"><defs>").V(GetC(cl_1628, "d", ref _ic1641[64])).S("</defs><g clip-path=\"url(#").V(GetC(cl_1628, "id", ref _ic1641[65])).S(")\">").S(ch_1629.Str).S("</g></g></g>").End()));
return default;
}, 2, "wrap", true));
}, 2, "", true);
con_1492 = Fn((V _arrowThis1649, int _argc1642, V cx_1648, V _a1645, V _a1646, V _a1647, V[] _rest1643) => {
return Lit(ref _sh[73], _ln[73], Fn((V _arrowThis1657, int _argc1650, V P_1656, V _a1653, V _a1654, V _a1655, V[] _rest1651) => {
V L_1658 = default;
L_1658 = Call(F_1484, V.Undef, P_1656);
return Arr(Call(box_12, V.Undef, cx_1648, ((V)(4D)), ((V)((-6D))), ((V)((CW_1477 - 1.5))), ((V)(46D)), ((V)(70D)), GUN_1482, Call(mt_33, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(3D))))), Call(box_12, V.Undef, cx_1648, ((V)(50D)), ((V)((-6D))), ((V)(CW_1477)), ((V)(3D)), ((V)(72D)), L_1658, Lit(ref _sh[65], _ln[65], ((V)(2D)), ((V)(1D)), ((V)("paint")))), Call(arcW_17, V.Undef, cx_1648, ((V)(53D)), ((V)(16D)), ((V)(4.2)), ((V)(4.2)), ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_30))), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(16D))))), Call(cyl_13, V.Undef, cx_1648, ((V)(53D)), ((V)(16D)), ((V)(3.3)), ((V)(11D)), ((V)("#d9363b")), Call(pt_37, V.Undef, Lit(ref _sh[67], _ln[67], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(11D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_13, V.Undef, cx_1648, ((V)(64D)), ((V)(16D)), ((V)(3.5)), ((V)(1D)), ((V)("#ffffff")), Lit(ref _sh[68], _ln[68], ((V)(14D)))), Call(cyl_13, V.Undef, Add(cx_1648, ((V)(1D))), ((V)(65D)), ((V)(16D)), ((V)(0.45)), ((V)(6D)), ((V)("#ffffff")), Lit(ref _sh[69], _ln[69], ((V)(4D)))), Call(slab_15, V.Undef, cx_1648, ((V)(38D)), ((V)(29.4)), ((V)((CW_1477 - 4D))), ((V)(8D)), ((V)(0.6)), ((V)("#0e1a24")), Lit(ref _sh[70], _ln[70], ((V)(1D)))), Call(slab_15, V.Undef, cx_1648, ((V)(39.2)), ((V)(29.9)), ((V)((CW_1477 - 6D))), ((V)(5.6)), ((V)(0.3)), CY_1483, Call(em_25, V.Undef, Lit(ref _sh[71], _ln[71], ((V)(1D))))), Call(box_12, V.Undef, cx_1648, ((V)(5D)), ((V)(29.2)), ((V)((CW_1477 - 3D))), ((V)(1D)), ((V)(0.6)), CY_1483, Call(em_25, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(0.3))))));
return default;
}, 1, "build", true));
}, 1, "", true);
SetC(D_1490, "layers", Arr(), ref _ic1493[66]);
InvokeC(cxs_1480, "forEach", ref _mc1540[89], Fn((V _arrowThis1667, int _argc1659, V cx_1665, V i_1666, V _a1663, V _a1664, V[] _rest1660) => {
MC[] _mc1669 = _mc;
IC[] _ic1668 = _ic;
PushC(GetC(D_1490, "layers", ref _ic1668[67]), ref _mc1669[87], Call(con_1492, V.Undef, cx_1665));
if (Lt(i_1666, n_1475)) {
PushC(GetC(D_1490, "layers", ref _ic1668[68]), ref _mc1669[88], Call(pod_1491, V.Undef, GetK(xs_1479, i_1666), i_1666));
}
return default;
}, 2, "", true));
SetC(D_1490, "fx", Fn((V _arrowThis1677, int _argc1670, V c_1676, V _a1673, V _a1674, V _a1675, V[] _rest1671) => {
MC[] _mc1691 = _mc;
IC[] _ic1681 = _ic;
V p_1678 = default;
JsStrBuf un_1679 = null;
V tick_1680 = default;
p_1678 = GetC(c_1676, "p", ref _ic1681[69]);
un_1679 = new JsStrBuf("");
InvokeC(xs_1479, "forEach", ref _mc1691[90], Fn((V _arrowThis1690, int _argc1682, V x_1688, V i_1689, V _a1686, V _a1687, V[] _rest1683) => {
return ((V)(un_1679.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_1678, ((V)(4.2)), x_1688, ((V)((-4D))))).S("\"><ellipse rx=\"34\" ry=\"30\" fill=\"#4fe0ff\" opacity=\"0.12\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.06;0.22;0.06")), ((V)(2.3)), ((V)(((-ToNum(i_1689)) * 0.7))))).S("</ellipse></g>").Str));
}, 2, "", true));
tick_1680 = InvokeC(InvokeC(xs_1479, "map", ref _mc1691[91], Fn((V _arrowThis1700, int _argc1692, V x_1698, V i_1699, V _a1696, V _a1697, V[] _rest1693) => {
Tup q_1701 = default;
q_1701 = CallT(p_1678, V.Undef, ((V)((ToNum(x_1698) - 9D))), ((V)(40.2)), ((V)(22D)));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, q_1701.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_1701.Get(1))).S("\" r=\"0.6\" fill=\"#ffffff\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(1.2)), ((V)(((-ToNum(i_1699)) * 0.4))))).S("</circle>").End()));
return default;
}, 2, "", true)), "join", ref _mc1691[92], ((V)("")));
return Lit(ref _sh[74], _ln[74], PATS_60, ((V)(un_1679.Str)), tick_1680);
return default;
}, 1, "", true), ref _ic1493[70]);
return D_1490;
return default;
}, 1, "", true), ref _ic527[71]);
SetC(N_24, "qHolo", Fn((V _arrowThis1709, int _argc1702, V S_1708, V _a1705, V _a1706, V _a1707, V[] _rest1703) => {
IC[] _ic1754 = _ic;
V G_1710 = default;
V CY_1711 = default;
V NODES_1712 = default;
V SAT_1713 = default;
V D_1714 = default;
G_1710 = ((V)("#2b2e36"));
CY_1711 = ((V)("#7ff0ff"));
NODES_1712 = Arr(Arr(((V)((-22D))), ((V)((-16D)))), Arr(((V)(22D)), ((V)((-16D)))), Arr(((V)((-22D))), ((V)(16D))), Arr(((V)(22D)), ((V)(16D))));
SAT_1713 = Call(rep_38, V.Undef, ((V)(3D)), FnTup((V _arrowThis1722, int _argc1715, V i_1721, V _a1718, V _a1719, V _a1720, V[] _rest1716) => {
double a_1723 = 0;
a_1723 = ((PI_30 / 2D) + (((ToNum(i_1721) * 2D) * PI_30) / 3D));
return new Tup(((V)((FdLibm.Cos(a_1723) * 19D))), ((V)((FdLibm.Sin(a_1723) * 19D))));
return default;
}, 1, "", true));
D_1714 = Lit(ref _sh[76], _ln[76], ((V)(86D)), ((V)(80D)), Fn((V _arrowThis1730, int _argc1724, V _a1726, V _a1727, V _a1728, V _a1729, V[] _rest1725) => {
return Lit(ref _sh[75], _ln[75], ((V)(80D)), ((V)(62D)), ((V)("url(#gNeon)")));
}, 0, "glow", true));
SetC(D_1714, "build", Fn((V _arrowThis1738, int _argc1731, V P_1737, V _a1734, V _a1735, V _a1736, V[] _rest1732) => {
MC[] _mc1753 = _mc;
V o_1739 = default;
o_1739 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(37D)), ((V)(3D)), ((V)("#1c1d22")), Call(mt_33, V.Undef, Lit(ref _sh[77], _ln[77], ((V)(6D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(37D)), ((V)(37D)), ((V)(1.4)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_30))), CY_1711, Call(em_25, V.Undef, Lit(ref _sh[78], _ln[78], ((V)(6D))))));
InvokeC(NODES_1712, "forEach", ref _mc1753[94], Fn((V _arrowThis1751, int _argc1740, V _a1742, V _a1743, V _a1744, V _a1745, V[] _rest1741) => {
MC[] _mc1752 = _mc;
V x_1748 = default;
V z_1750 = default;
{ V _t1746 = ListOf(_a1742);
{ V _t1747 = GetIdx(_t1746, 0D);
x_1748 = _t1747; }
{ V _t1749 = GetIdx(_t1746, 1D);
z_1750 = _t1749; }
}
return InvokeC(o_1739, "push", ref _mc1752[93], Call(cyl_13, V.Undef, x_1748, ((V)(3D)), z_1750, ((V)(6D)), ((V)(7D)), G_1710, Call(mt_33, V.Undef, Lit(ref _sh[79], _ln[79], ((V)(14D))))), Call(cyl_13, V.Undef, x_1748, ((V)(10D)), z_1750, ((V)(6.3)), ((V)(0.9)), CY_1711, Call(em_25, V.Undef, Lit(ref _sh[80], _ln[80], ((V)(14D))))), Call(cyl_13, V.Undef, x_1748, ((V)(10.9)), z_1750, ((V)(2.6)), ((V)(6D)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(10D)), ((V)(1D))))));
}, 1, "", true));
return o_1739;
return default;
}, 1, "", true), ref _ic1754[72]);
SetC(D_1714, "layers", Arr(Lit(ref _sh[94], _ln[94], Fn((V _arrowThis1762, int _argc1755, V P_1761, V _a1758, V _a1759, V _a1760, V[] _rest1756) => {
MC[] _mc1774 = _mc;
V o_1763 = default;
o_1763 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(32D)), ((V)(5.6)), G_1710, Call(mt_33, V.Undef, Lit(ref _sh[82], _ln[82], ((V)(6D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(21.6)), ((V)(0D)), ((V)(32.8)), ((V)(1D)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[83], _ln[83], ((V)(6D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22.6)), ((V)(0D)), ((V)(24D)), ((V)(2.4)), ((V)("#1a1c22")), Call(mt_33, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(24D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(25D)), ((V)(0D)), ((V)(24D)), ((V)(24D)), ((V)(1.2)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_30))), CY_1711, Call(em_25, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(24D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(25D)), ((V)(0D)), ((V)(10D)), ((V)(9D)), ((V)("#23252c")), Call(mt_33, V.Undef, Lit(ref _sh[86], _ln[86], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.1))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.9))))))));
InvokeC(Arr(((V)(34D)), ((V)(37D)), ((V)(40D))), "forEach", ref _mc1774[96], Fn((V _arrowThis1772, int _argc1764, V y_1770, V i_1771, V _a1768, V _a1769, V[] _rest1765) => {
MC[] _mc1773 = _mc;
return InvokeC(o_1763, "push", ref _mc1773[95], Call(cyl_13, V.Undef, ((V)(0D)), y_1770, ((V)(0D)), ((V)((8.6 - (ToNum(i_1771) * 1.2)))), ((V)(2D)), ((V)("#bfefff")), Call(cer_35, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(20D)), ((V)(0.55))))), Call(cyl_13, V.Undef, ((V)(0D)), Add(y_1770, ((V)(2D))), ((V)(0D)), ((V)((6.4 - ToNum(i_1771)))), ((V)(1D)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[88], _ln[88], ((V)(16D))))));
}, 2, "", true));
InvokeC(o_1763, "push", ref _mc1774[97], Call(ball_14, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)(5.4)), ((V)("#dffaff")), Call(cer_35, V.Undef, Lit(ref _sh[89], _ln[89], ((V)(0.6)), ((V)(0.7)), ((V)(16D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(43.8)), ((V)(0D)), ((V)(2.6)), CY_1711, Call(em_25, V.Undef, Lit(ref _sh[90], _ln[90], ((V)(4D))))));
InvokeC(SAT_1713, "forEach", ref _mc1774[99], Fn((V _arrowThis1786, int _argc1775, V _a1777, V _a1778, V _a1779, V _a1780, V[] _rest1776) => {
MC[] _mc1787 = _mc;
V x_1783 = default;
V z_1785 = default;
{ V _t1781 = ListOf(_a1777);
{ V _t1782 = GetIdx(_t1781, 0D);
x_1783 = _t1782; }
{ V _t1784 = GetIdx(_t1781, 1D);
z_1785 = _t1784; }
}
return InvokeC(o_1763, "push", ref _mc1787[98], Call(cyl_13, V.Undef, x_1783, ((V)(25D)), z_1785, ((V)(3.6)), ((V)(8D)), G_1710, Call(mt_33, V.Undef, Lit(ref _sh[91], _ln[91], ((V)(12D))))), Call(cyl_13, V.Undef, x_1783, ((V)(33D)), z_1785, ((V)(3.9)), ((V)(1.2)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[92], _ln[92], ((V)(12D))))), Call(ball_14, V.Undef, x_1783, ((V)(34.2)), z_1785, ((V)(2.3)), CY_1711, Call(em_25, V.Undef, Lit(ref _sh[93], _ln[93], ((V)(3D))))));
}, 1, "", true));
return o_1763;
return default;
}, 1, "build", true), Fn((V _arrowThis1796, int _argc1788, V p_1794, V s_1795, V _a1792, V _a1793, V[] _rest1789) => {
MC[] _mc1820 = _mc;
V k_1797 = default;
V q_1798 = default;
Tup a_1799 = default;
Tup b_1800 = default;
V pl_1801 = default;
double w0_1802 = 0;
double w1_1803 = 0;
double R_1804 = 0;
JsStrBuf h_1805 = null;
k_1797 = Call(kOf_47, V.Undef, p_1794);
q_1798 = Call(p_1794, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)));
a_1799 = CallT(p_1794, V.Undef, ((V)(0D)), ((V)(47D)), ((V)(0D)));
b_1800 = CallT(p_1794, V.Undef, ((V)(0D)), ((V)(112D)), ((V)(0D)));
pl_1801 = Call(p_1794, V.Undef, ((V)(0D)), ((V)(82D)), ((V)(0D)));
w0_1802 = (5D * ToNum(k_1797));
w1_1803 = (34D * ToNum(k_1797));
R_1804 = (14D * ToNum(k_1797));
h_1805 = new JsStrBuf("");
h_1805.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(a_1799.Get(0)) - w0_1802))))).S(" ").V(Call(f1_23, V.Undef, a_1799.Get(1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(b_1800.Get(0)) - w1_1803))))).S(" ").V(Call(f1_23, V.Undef, b_1800.Get(1))).S("L").V(Call(f1_23, V.Undef, Add(b_1800.Get(0), ((V)(w1_1803))))).S(" ").V(Call(f1_23, V.Undef, b_1800.Get(1))).S("L").V(Call(f1_23, V.Undef, Add(a_1799.Get(0), ((V)(w0_1802))))).S(" ").V(Call(f1_23, V.Undef, a_1799.Get(1))).S("Z\" fill=\"url(#qcone)\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.8;0.95;0.75")), ((V)(2.2)))).S("</path>");
InvokeC(SAT_1713, "forEach", ref _mc1820[100], Fn((V _arrowThis1818, int _argc1806, V _a1808, V i_1812, V _a1810, V _a1811, V[] _rest1807) => {
V e_1819 = default;
V x_1815 = default;
V z_1817 = default;
{ V _t1813 = ListOf(_a1808);
{ V _t1814 = GetIdx(_t1813, 0D);
x_1815 = _t1814; }
{ V _t1816 = GetIdx(_t1813, 1D);
z_1817 = _t1816; }
}
e_1819 = Call(p_1794, V.Undef, x_1815, ((V)(36.5)), z_1817);
h_1805.S("<path d=\"M").V(Call(P2_42, V.Undef, e_1819)).S("L").V(Call(P2_42, V.Undef, pl_1801)).S("\" stroke=\"#bff8ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1797)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_1797)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1797)))))).S("\" opacity=\"0.7\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((10D * ToNum(k_1797)))))).End())), ((V)(0.6)), ((V)(((-ToNum(i_1812)) * 0.2))))).S("</path>");
return default;
}, 2, "", true));
h_1805.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_1794, ((V)(64D)))).S("\"><ellipse rx=\"27\" ry=\"27\" fill=\"none\" stroke=\"#8fe8ff\" stroke-width=\"4.4\" stroke-dasharray=\"5 1.4\" opacity=\"0.32\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-64")), ((V)(5D)))).S("</ellipse><ellipse rx=\"27\" ry=\"27\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\" stroke-dasharray=\"1 1.6\" opacity=\"0.6\" transform=\"scale(1.07)\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-52")), ((V)(5D)))).S("</ellipse><ellipse rx=\"27\" ry=\"27\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\" stroke-dasharray=\"1 1.6\" opacity=\"0.6\" transform=\"scale(0.93)\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-52")), ((V)(5D)))).S("</ellipse></g>");
h_1805.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, pl_1801)).S(")\"><g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-3D) * ToNum(k_1797)))))).S(";0 0").End())), ((V)(3D)))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(R_1804)))).S("\" fill=\"url(#qpl)\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1797)))))).S("\"/>");
Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis1828, int _argc1821, V i_1827, V _a1824, V _a1825, V _a1826, V[] _rest1822) => {
return ((V)(h_1805.S("<ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)(R_1804)))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(R_1804)))).S("\" fill=\"none\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_1797)))))).S("\" opacity=\"0.7\">").V(Call(an_51, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(R_1804)))).S(";").V(Call(f1_23, V.Undef, ((V)((R_1804 * 0.05))))).S(";").V(Call(f1_23, V.Undef, ((V)(R_1804)))).End())), ((V)(4.2)), ((V)(((-ToNum(i_1827)) * 1.4))))).S("</ellipse>").Str));
}, 1, "", true));
InvokeC(Arr(((V)((-0.5))), ((V)(0D)), ((V)(0.5))), "forEach", ref _mc1820[101], Fn((V _arrowThis1836, int _argc1829, V t_1835, V _a1832, V _a1833, V _a1834, V[] _rest1830) => {
return ((V)(h_1805.S("<ellipse cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(t_1835) * R_1804))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((R_1804 * System.Math.Sqrt((1D - (ToNum(t_1835) * ToNum(t_1835))))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((R_1804 * 0.22) * System.Math.Sqrt((1D - (ToNum(t_1835) * ToNum(t_1835))))))))).S("\" fill=\"none\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.3 * ToNum(k_1797)))))).S("\" opacity=\"0.6\"/>").Str));
}, 1, "", true));
h_1805.S("<g transform=\"rotate(-14)\"><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((R_1804 * 1.75))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((R_1804 * 0.42))))).S("\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1797)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((4D * ToNum(k_1797)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.5 * ToNum(k_1797)))))).S("\" opacity=\"0.8\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((40D * ToNum(k_1797)))))).End())), ((V)(3D)))).S("</ellipse><circle r=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1797)))))).S("\" fill=\"#ffffff\"><animateMotion dur=\"4s\" repeatCount=\"indefinite\" path=\"M").V(Call(f1_23, V.Undef, ((V)((R_1804 * 1.75))))).S(" 0A").V(Call(f1_23, V.Undef, ((V)((R_1804 * 1.75))))).S(" ").V(Call(f1_23, V.Undef, ((V)((R_1804 * 0.42))))).S(" 0 1 1 ").V(Call(f1_23, V.Undef, ((V)(((-R_1804) * 1.75))))).S(" 0A").V(Call(f1_23, V.Undef, ((V)((R_1804 * 1.75))))).S(" ").V(Call(f1_23, V.Undef, ((V)((R_1804 * 0.42))))).S(" 0 1 1 ").V(Call(f1_23, V.Undef, ((V)((R_1804 * 1.75))))).S(" 0\"/></circle></g>");
Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis1844, int _argc1837, V i_1843, V _a1840, V _a1841, V _a1842, V[] _rest1838) => {
return ((V)(h_1805.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((-R_1804))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((-R_1804) + ((ToNum(i_1843) * R_1804) / 3D)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((2D * R_1804))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1797)))))).S("\" fill=\"#ffffff\" opacity=\"0.25\">").V(Call(an_51, V.Undef, ((V)("y")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((-R_1804))))).S(";").V(Call(f1_23, V.Undef, ((V)(R_1804)))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1843)) * 0.4))))).S("</rect>").Str));
}, 1, "", true));
h_1805.S("</g></g>");
Call(rep_38, V.Undef, ((V)(10D)), Fn((V _arrowThis1852, int _argc1845, V i_1851, V _a1848, V _a1849, V _a1850, V[] _rest1846) => {
MC[] _mc1858 = _mc;
double x_1853 = 0;
double z_1854 = 0;
Tup e0_1855 = default;
Tup e1_1856 = default;
V d_1857 = default;
x_1853 = (((ToNum(i_1851) % 5D) - 2D) * 9D);
z_1854 = (NumTruthy((ToNum(i_1851) % 2D)) ? 6D : (-6D));
e0_1855 = CallT(p_1794, V.Undef, ((V)(x_1853)), ((V)(48D)), ((V)(z_1854)));
e1_1856 = CallT(p_1794, V.Undef, ((V)((x_1853 * 1.6))), ((V)(110D)), ((V)(z_1854)));
d_1857 = InvokeC(((V)((2.4 + ((ToNum(i_1851) % 3D) * 0.5)))), "toFixed", ref _mc1858[102], ((V)(1D)));
h_1805.S("<circle cx=\"").V(Call(f1_23, V.Undef, e0_1855.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, e0_1855.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1797)))))).S("\" fill=\"#e8fdff\">").V(Call(an_51, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, e0_1855.Get(1))).S(";").V(Call(f1_23, V.Undef, e1_1856.Get(1))).End())), d_1857, ((V)(((-ToNum(i_1851)) * 0.37))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_1857, ((V)(((-ToNum(i_1851)) * 0.37))))).S("</circle>");
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(P2_42, V.Undef, q_1798)).S(";-1.6 ").V(Call(P2_42, V.Undef, q_1798)).S(";1.2 ").V(Call(P2_42, V.Undef, q_1798)).S(";-0.8 ").V(Call(P2_42, V.Undef, q_1798)).S(";0 ").V(Call(P2_42, V.Undef, q_1798)).End())), ((V)(3.6)))).V(Call(atS_55, V.Undef, ((V)("translate")), ((V)("0 0;0 -1.2;0 0.4;0 -0.8;0 0")), ((V)(3.6)))).V(s_1795).S(h_1805.Str).S("</g>").End()));
return default;
}, 2, "wrap", true))), ref _ic1754[73]);
SetC(D_1714, "fx", Fn((V _arrowThis1866, int _argc1859, V c_1865, V _a1862, V _a1863, V _a1864, V[] _rest1860) => {
MC[] _mc1906 = _mc;
IC[] _ic1874 = _ic;
V p_1867 = default;
V k_1868 = default;
JsStrBuf un_1869 = null;
JsStrBuf f_1870 = null;
V top_1871 = default;
V l_1872 = default;
V r_1873 = default;
p_1867 = GetC(c_1865, "p", ref _ic1874[74]);
k_1868 = GetC(c_1865, "k", ref _ic1874[75]);
un_1869 = new JsStrBuf("");
f_1870 = new JsStrBuf("");
InvokeC(NODES_1712, "forEach", ref _mc1906[104], Fn((V _arrowThis1887, int _argc1875, V _a1877, V i_1881, V _a1879, V _a1880, V[] _rest1876) => {
MC[] _mc1896 = _mc;
V x_1884 = default;
V z_1886 = default;
{ V _t1882 = ListOf(_a1877);
{ V _t1883 = GetIdx(_t1882, 0D);
x_1884 = _t1883; }
{ V _t1885 = GetIdx(_t1882, 1D);
z_1886 = _t1885; }
}
un_1869.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_1867, ((V)(3.2)), x_1884, z_1886)).S("\">").V(InvokeC(Call(rep_38, V.Undef, ((V)(2D)), Fn((V _arrowThis1895, int _argc1888, V j_1894, V _a1891, V _a1892, V _a1893, V[] _rest1889) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"6\" ry=\"6\" fill=\"none\" stroke=\"#7ff0ff\" stroke-width=\"0.8\">").V(Call(an_51, V.Undef, ((V)("rx")), ((V)("6;18")), ((V)(2D)), ((V)((((-ToNum(i_1881)) * 0.5) - ToNum(j_1894)))))).V(Call(an_51, V.Undef, ((V)("ry")), ((V)("6;18")), ((V)(2D)), ((V)((((-ToNum(i_1881)) * 0.5) - ToNum(j_1894)))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(2D)), ((V)((((-ToNum(i_1881)) * 0.5) - ToNum(j_1894)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc1896[103], ((V)("")))).S("</g>");
Call(rep_38, V.Undef, ((V)(2D)), Fn((V _arrowThis1904, int _argc1897, V j_1903, V _a1900, V _a1901, V _a1902, V[] _rest1898) => {
Tup e_1905 = default;
e_1905 = CallT(p_1867, V.Undef, x_1884, ((V)(10D)), z_1886);
f_1870.S("<circle cx=\"").V(Call(f1_23, V.Undef, e_1905.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, e_1905.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * ToNum(k_1868)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_51, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, e_1905.Get(1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(e_1905.Get(1)) - (22D * ToNum(k_1868))))))).End())), ((V)(3D)), ((V)((((-ToNum(i_1881)) * 0.8) - (ToNum(j_1903) * 1.5)))))).V(Call(an_51, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1868)))))).S(";").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1868)))))).End())), ((V)(3D)), ((V)((((-ToNum(i_1881)) * 0.8) - (ToNum(j_1903) * 1.5)))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;0.35;0")), ((V)(3D)), ((V)((((-ToNum(i_1881)) * 0.8) - (ToNum(j_1903) * 1.5)))))).S("</circle>");
return default;
}, 1, "", true));
return default;
}, 2, "", true));
top_1871 = Call(p_1867, V.Undef, ((V)(0D)), ((V)(116D)), ((V)(0D)));
l_1872 = Call(p_1867, V.Undef, ((V)((-40D))), ((V)(60D)), ((V)(0D)));
r_1873 = Call(p_1867, V.Undef, ((V)(40D)), ((V)(60D)), ((V)(0D)));
return Lit(ref _sh[95], _ln[95], ((V)("<linearGradient id=\"qcone\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8fe8ff\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#8fe8ff\" stop-opacity=\"0.02\"/></linearGradient><radialGradient id=\"qpl\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#e8fdff\" stop-opacity=\"0.85\"/><stop offset=\"0.6\" stop-color=\"#6fd8ff\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#3a8fd8\" stop-opacity=\"0.25\"/></radialGradient>")), ((V)(un_1869.Str)), ((V)(f_1870.Str)), Call(bbOf_57, V.Undef, Arr(top_1871, l_1872, r_1873), ((V)(6D))));
return default;
}, 1, "", true), ref _ic1754[76]);
return D_1714;
return default;
}, 1, "", true), ref _ic527[77]);
SetC(N_24, "reelSculpt", Fn((V _arrowThis1914, int _argc1907, V S_1913, V _a1910, V _a1911, V _a1912, V[] _rest1908) => {
IC[] _ic1941 = _ic;
V RL_1915 = default;
V D_1916 = default;
RL_1915 = Arr(Arr(((V)((-30D))), ((V)(46D)), ((V)(21D)), ((V)(7D))), Arr(((V)(30D)), ((V)(58D)), ((V)(16D)), ((V)((-5.5)))));
D_1916 = Lit(ref _sh[97], _ln[97], ((V)(124D)), ((V)(14D)), ((V)("wall")), ((V)(46D)), Fn((V _arrowThis1923, int _argc1917, V _a1919, V _a1920, V _a1921, V _a1922, V[] _rest1918) => {
return Lit(ref _sh[96], _ln[96], ((V)(52D)), ((V)(70D)), ((V)("url(#gNeon)")));
}, 0, "glow", true));
SetC(D_1916, "build", Fn((V _arrowThis1931, int _argc1924, V P_1930, V _a1927, V _a1928, V _a1929, V[] _rest1925) => {
MC[] _mc1940 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-4D))), ((V)(116D)), ((V)(5D)), ((V)(6D)), ((V)("#23252e")), Call(mt_33, V.Undef, Lit(ref _sh[98], _ln[98], ((V)(2D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)((-0.7))), ((V)(108D)), ((V)(1.4)), ((V)(0.6)), ((V)("#8fe8ff")), Call(em_25, V.Undef, Lit(ref _sh[99], _ln[99], ((V)(0.4)))))).Spread(InvokeC(Arr(((V)((-44D))), ((V)(44D))), "map", ref _mc1940[105], Fn((V _arrowThis1939, int _argc1932, V x_1938, V _a1935, V _a1936, V _a1937, V[] _rest1933) => {
return Call(cyl_13, V.Undef, x_1938, ((V)(5D)), ((V)((-4D))), ((V)(2D)), ((V)(1.2)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[100], _ln[100], ((V)(10D)))));
}, 1, "", true))).V;
}, 1, "", true), ref _ic1941[78]);
SetC(D_1916, "fx", Fn((V _arrowThis1949, int _argc1942, V c_1948, V _a1945, V _a1946, V _a1947, V[] _rest1943) => {
MC[] _mc1984 = _mc;
IC[] _ic1953 = _ic;
V p_1950 = default;
JsStrBuf f_1951 = null;
V fs_1952 = default;
p_1950 = GetC(c_1948, "p", ref _ic1953[79]);
f_1951 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_1950, ((V)(2D)), ((V)(0D)))).S("\">").End());
f_1951.S("<path d=\"M-56 -5L-70 -96H70L56 -5Z\" fill=\"url(#rbeam)\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.5;0.9;0.5")), ((V)(3D)))).S("</path>");
InvokeC(RL_1915, "forEach", ref _mc1984[107], Fn((V _arrowThis1970, int _argc1954, V _a1956, V i_1960, V _a1958, V _a1959, V[] _rest1955) => {
MC[] _mc1983 = _mc;
V cx_1971 = default;
double cy_1972 = 0;
V ho_1973 = default;
V x_1963 = default;
V y_1965 = default;
V r_1967 = default;
V d_1969 = default;
{ V _t1961 = ListOf(_a1956);
{ V _t1962 = GetIdx(_t1961, 0D);
x_1963 = _t1962; }
{ V _t1964 = GetIdx(_t1961, 1D);
y_1965 = _t1964; }
{ V _t1966 = GetIdx(_t1961, 2D);
r_1967 = _t1966; }
{ V _t1968 = GetIdx(_t1961, 3D);
d_1969 = _t1968; }
}
cx_1971 = x_1963;
cy_1972 = (-ToNum(y_1965));
ho_1973 = InvokeC(Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis1981, int _argc1974, V j_1980, V _a1977, V _a1978, V _a1979, V[] _rest1975) => {
double a_1982 = 0;
a_1982 = (((ToNum(j_1980) * 2D) * PI_30) / 5D);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Cos(a_1982) * ToNum(r_1967)) * 0.55))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Sin(a_1982) * ToNum(r_1967)) * 0.55))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1967) * 0.22))))).S("\" fill=\"#06222e\" fill-opacity=\"0.55\" stroke=\"#e8fdff\" stroke-width=\"0.6\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc1983[106], ((V)("")));
f_1951.S("<g transform=\"translate(").V(cx_1971).S(" ").N(cy_1972).S(")\"><g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)("0 0;0 -3;0 0")), ((V)(3.4)), ((V)(((-ToNum(i_1960)) * 1.2))))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1967) * 1.25))))).S("\" fill=\"#8fe8ff\" opacity=\"0.25\" filter=\"url(#rbl)\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.15;0.45;0.15")), ((V)(2.4)), ((V)((-ToNum(i_1960)))))).S("</circle><g>").V(Call(at_54, V.Undef, ((V)("rotate")), ((V)((GtN(d_1969, 0D) ? "0;360" : "360;0"))), ((V)(System.Math.Abs(ToNum(d_1969)))))).S("<circle r=\"").V(r_1967).S("\" fill=\"url(#rdisc)\" stroke=\"#e8fdff\" stroke-width=\"1.4\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1967) - 2.4))))).S("\" fill=\"none\" stroke=\"#8fe8ff\" stroke-width=\"0.6\" stroke-dasharray=\"1.6 1.2\"/>").V(ho_1973).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1967) * 0.16))))).S("\" fill=\"#e8fdff\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1967) * 0.07))))).S("\" fill=\"#06222e\"/></g>").S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-ToNum(r_1967)) * 0.35))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-ToNum(r_1967)) * 0.4))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1967) * 0.35))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1967) * 0.18))))).S("\" fill=\"#ffffff\" opacity=\"0.35\" transform=\"rotate(-30)\"/></g></g>");
return default;
}, 2, "", true));
fs_1952 = ((V)("M-30 -25C-6 -16 4 -84 30 -74C48 -66 52 -38 30 -42"));
f_1951.S("<path d=\"").V(fs_1952).S("\" fill=\"none\" stroke=\"#8fe8ff\" stroke-width=\"5.2\" opacity=\"0.35\"/><path d=\"").V(fs_1952).S("\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"5.2\" stroke-dasharray=\"4.4 1\" opacity=\"0.28\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-21")), ((V)(1.4)))).S("</path><path d=\"").V(fs_1952).S("\" fill=\"none\" stroke=\"#06222e\" stroke-width=\"0.9\" stroke-dasharray=\"0.9 1.3\" transform=\"translate(0 1.8)\" opacity=\"0.7\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-22")), ((V)(1.4)))).S("</path><path d=\"").V(fs_1952).S("\" fill=\"none\" stroke=\"#06222e\" stroke-width=\"0.9\" stroke-dasharray=\"0.9 1.3\" transform=\"translate(0 -1.8)\" opacity=\"0.7\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-22")), ((V)(1.4)))).S("</path>");
Call(rep_38, V.Undef, ((V)(8D)), Fn((V _arrowThis1992, int _argc1985, V i_1991, V _a1988, V _a1989, V _a1990, V[] _rest1986) => {
return ((V)(f_1951.S("<circle cx=\"").N(((-50D) + (ToNum(i_1991) * 14D))).S("\" cy=\"-8\" r=\"0.8\" fill=\"#e8fdff\">").V(Call(an_51, V.Undef, ((V)("cy")), ((V)("-8;-90")), ((V)((3D + ((ToNum(i_1991) % 3D) * 0.6)))), ((V)(((-ToNum(i_1991)) * 0.5))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)((3D + ((ToNum(i_1991) % 3D) * 0.6)))), ((V)(((-ToNum(i_1991)) * 0.5))))).S("</circle>").Str));
}, 1, "", true));
f_1951.S("</g>");
return Lit(ref _sh[101], _ln[101], ((V)(JsStrBuf.Begin().V(Call(BLUR_56, V.Undef, ((V)("rbl")), ((V)(3D)))).S("<linearGradient id=\"rbeam\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8fe8ff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#8fe8ff\" stop-opacity=\"0\"/></linearGradient><radialGradient id=\"rdisc\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#e8fdff\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-color=\"#3ab8e8\" stop-opacity=\"0.35\"/></radialGradient>").End())), ((V)(f_1951.Str)), Call(bbOf_57, V.Undef, Arr(Call(p_1950, V.Undef, ((V)((-72D))), ((V)(100D)), ((V)(2D))), Call(p_1950, V.Undef, ((V)(72D)), ((V)(100D)), ((V)(2D))), Call(p_1950, V.Undef, ((V)((-72D))), ((V)(0D)), ((V)(2D))), Call(p_1950, V.Undef, ((V)(72D)), ((V)(0D)), ((V)(2D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1941[80]);
return D_1916;
return default;
}, 1, "", true), ref _ic527[81]);
NF_70 = Lit(ref _sh[102], _ln[102], ((V)("M0 10V0L6 10V0")), ((V)("M3 0C6.8 0 6.8 10 3 10C-0.8 10 -0.8 0 3 0Z")), ((V)("M0 0L1.6 10L3 3.6L4.4 10L6 0")), ((V)("M5.8 1.7C5 0.4 4 0 3 0C1.1 0 0.1 1.1 0.1 2.6C0.1 5.2 6 4.6 6 7.5C6 9 4.8 10 3 10C1.8 10 0.6 9.4 0 8.2")), ((V)("M0 0V10M6 0V10M0 5H6")), ((V)("M1 0V10")), ((V)("M5.8 1.9C5.1 0.6 4.1 0 3 0C0.8 0 0 2.4 0 5C0 7.6 0.8 10 3 10C5 10 6 8.6 6 6.6V5.8H3.4")));
word_71 = Fn((V _arrowThis2004, int _argc1993, V str_1999, V x_2000, V y_2001, V s_2002, V[] _rest1994) => {
MC[] _mc2026 = _mc;
JsStrBuf o_2005 = null;
V cx_2006 = default;
V W_2007 = default;
V tot_2008 = default;
V gap_2003 = default;
gap_2003 = (_argc1993 > 4 ? _rest1994[0] : V.Undef);
o_2005 = new JsStrBuf("");
cx_2006 = ((V)(0D));
W_2007 = Fn((V _arrowThis2016, int _argc2009, V ch_2015, V _a2012, V _a2013, V _a2014, V[] _rest2010) => {
return ((V)((SEqS(ch_2015, "I") ? 2D : 6D)));
}, 1, "", true);
tot_2008 = InvokeC(InvokeC(str_1999, "split", ref _mc2026[108], ((V)(""))), "reduce", ref _mc2026[109], Fn((V _arrowThis2025, int _argc2017, V a_2023, V ch_2024, V _a2021, V _a2022, V[] _rest2018) => {
return Add(Add(a_2023, Call(W_2007, V.Undef, ch_2024)), gap_2003);
}, 2, "", true), ((V)((-ToNum(gap_2003)))));
cx_2006 = ((V)(((-ToNum(tot_2008)) / 2D)));
InvokeC(InvokeC(str_1999, "split", ref _mc2026[110], ((V)(""))), "forEach", ref _mc2026[111], Fn((V _arrowThis2034, int _argc2027, V ch_2033, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
o_2005.S("<path d=\"").V(GetK(NF_70, ch_2033)).S("\" transform=\"translate(").V(Call(f1_23, V.Undef, cx_2006)).S(" 0)\"/>");
cx_2006 = Add(cx_2006, Add(Call(W_2007, V.Undef, ch_2033), gap_2003));
return default;
}, 1, "", true));
return Lit(ref _sh[103], _ln[103], ((V)(o_2005.Str)), ((V)(JsStrBuf.Begin().S("translate(").V(x_2000).S(" ").V(y_2001).S(") scale(").V(s_2002).S(")").End())));
return default;
}, 5, "", true);
tube_72 = Fn((V _arrowThis2046, int _argc2035, V g_2041, V t_2042, V col_2043, V s_2044, V[] _rest2036) => {
V extra_2045 = default;
extra_2045 = (_argc2035 > 4 ? _rest2036[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(t_2042).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\">").V((extra_2045 is var _t2047 && Truthy(_t2047) ? _t2047 : ((V)("")))).S("<g stroke=\"").V(col_2043).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((3.6 / ToNum(s_2044)))))).S("\" opacity=\"0.55\" filter=\"url(#nbl)\">").V(g_2041).S("</g><g stroke=\"").V(col_2043).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.7 / ToNum(s_2044)))))).S("\">").V(g_2041).S("</g><g stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 / ToNum(s_2044)))))).S("\" opacity=\"0.85\">").V(g_2041).S("</g></g>").End()));
}, 5, "", true);
SetC(N_24, "neonShow", Fn((V _arrowThis2055, int _argc2048, V S_2054, V _a2051, V _a2052, V _a2053, V[] _rest2049) => {
return Lit(ref _sh[110], _ln[110], ((V)(124D)), ((V)(10D)), ((V)("wall")), ((V)(50D)), Fn((V _arrowThis2062, int _argc2056, V _a2058, V _a2059, V _a2060, V _a2061, V[] _rest2057) => {
return Lit(ref _sh[104], _ln[104], ((V)(32D)), ((V)(76D)), ((V)("url(#npink)")));
}, 0, "glow", true), Fn((V _arrowThis2070, int _argc2063, V P_2069, V _a2066, V _a2067, V _a2068, V[] _rest2064) => {
MC[] _mc2083 = _mc;
return new ArrBuilder().Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1.5))), ((V)(116D)), ((V)(64D)), ((V)(3D)), ((V)("#1c1a2a")), Call(pt_37, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(6D)))))).Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0.3)), ((V)(110D)), ((V)(60D)), ((V)(0.6)), ((V)("#14121e")), Call(pt_37, V.Undef, Lit(ref _sh[106], _ln[106], ((V)(5D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)((-6D))), ((V)((-2D))), ((V)(22D)), ((V)(6D)), ((V)(4D)), ((V)("#4a4c52")), Call(mt_33, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(1D)))))).Spread(InvokeC(Arr(Arr(((V)((-50D))), ((V)(6D))), Arr(((V)(50D)), ((V)(6D))), Arr(((V)((-50D))), ((V)(58D))), Arr(((V)(50D)), ((V)(58D)))), "map", ref _mc2083[112], Fn((V _arrowThis2082, int _argc2071, V _a2073, V _a2074, V _a2075, V _a2076, V[] _rest2072) => {
V x_2079 = default;
V y_2081 = default;
{ V _t2077 = ListOf(_a2073);
{ V _t2078 = GetIdx(_t2077, 0D);
x_2079 = _t2078; }
{ V _t2080 = GetIdx(_t2077, 1D);
y_2081 = _t2080; }
}
return Call(disc_18, V.Undef, x_2079, y_2081, ((V)(0.6)), ((V)(1.4)), ((V)(1.6)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[108], _ln[108], ((V)(10D)))));
}, 1, "", true))).V;
}, 1, "build", true), Fn((V _arrowThis2091, int _argc2084, V c_2090, V _a2087, V _a2088, V _a2089, V[] _rest2085) => {
MC[] _mc2109 = _mc;
IC[] _ic2096 = _ic;
V p_2092 = default;
JsStrBuf f_2093 = null;
V A_2094 = default;
V Bw_2095 = default;
p_2092 = GetC(c_2090, "p", ref _ic2096[82]);
f_2093 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_2092, ((V)(1.2)), ((V)(64D)))).S("\">").End());
f_2093.V(Call(tube_72, V.Undef, ((V)("<rect x=\"-52\" y=\"5\" width=\"104\" height=\"54\" rx=\"7\" stroke-dasharray=\"40 1.4 30 1.4 70 1.4 50 1.4\"/>")), ((V)("")), ((V)("#ffb347")), ((V)(1D)), ((V)(""))));
A_2094 = Call(word_71, V.Undef, ((V)("NOW")), ((V)(0D)), ((V)(13D)), ((V)(1.6)), ((V)(2.4)));
Bw_2095 = Call(word_71, V.Undef, ((V)("SHOWING")), ((V)(0D)), ((V)(37D)), ((V)(1.2)), ((V)(1.8)));
f_2093.S("<g>").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("1;1;0.25;1;0.5;1;1")), ((V)(4.6)), ((V)(0D)), ((V)("0;0.62;0.64;0.66;0.69;0.72;1")))).V(Call(tube_72, V.Undef, GetC(A_2094, "g", ref _ic2096[83]), GetC(A_2094, "t", ref _ic2096[84]), ((V)("#ff4fa3")), ((V)(1.6)))).S("</g>");
f_2093.S("<g>").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.92;1;0.95;1;0.92")), ((V)(0.18)))).V(Call(tube_72, V.Undef, GetC(Bw_2095, "g", ref _ic2096[85]), GetC(Bw_2095, "t", ref _ic2096[86]), ((V)("#4fe8ff")), ((V)(1.2)))).S("</g>");
f_2093.V(Call(tube_72, V.Undef, ((V)("<path d=\"M-40 31H-24M24 31H40M-36 28L-40 31L-36 34M36 28L40 31L36 34\"/>")), ((V)("")), ((V)("#ffd66b")), ((V)(1D))));
InvokeC(Arr(Arr(((V)((-30D))), ((V)(22D))), Arr(((V)(30D)), ((V)(22D))), Arr(((V)((-44D))), ((V)(47D))), Arr(((V)(44D)), ((V)(47D))), Arr(((V)((-10D))), ((V)(52D))), Arr(((V)(10D)), ((V)(52D)))), "forEach", ref _mc2109[113], Fn((V _arrowThis2108, int _argc2097, V _a2099, V _a2100, V _a2101, V _a2102, V[] _rest2098) => {
V x_2105 = default;
V y_2107 = default;
{ V _t2103 = ListOf(_a2099);
{ V _t2104 = GetIdx(_t2103, 0D);
x_2105 = _t2104; }
{ V _t2106 = GetIdx(_t2103, 1D);
y_2107 = _t2106; }
}
return ((V)(f_2093.S("<rect x=\"").N((ToNum(x_2105) - 1.2)).S("\" y=\"").N((ToNum(y_2107) - 0.6)).S("\" width=\"2.4\" height=\"1.2\" rx=\"0.3\" fill=\"#8a8d94\"/>").Str));
}, 1, "", true));
f_2093.S("</g>");
return Lit(ref _sh[109], _ln[109], ((V)(JsStrBuf.Begin().V(Call(BLUR_56, V.Undef, ((V)("nbl")), ((V)(1.3)))).S("<radialGradient id=\"npink\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ff6ab8\" stop-opacity=\"0.45\"/><stop offset=\"0.6\" stop-color=\"#4fe8ff\" stop-opacity=\"0.12\"/><stop offset=\"1\" stop-color=\"#4fe8ff\" stop-opacity=\"0\"/></radialGradient>").End())), ((V)(f_2093.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic527[87]);
SetC(N_24, "sphereAudio", Fn((V _arrowThis2117, int _argc2110, V S_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
MC[] _mc2230 = _mc;
IC[] _ic2146 = _ic;
V SP_2118 = default;
V D_2119 = default;
V yb_2120 = default;
SP_2118 = Arr(Arr(((V)((-46D))), ((V)(12D)), ((V)(13D)), ((V)(0.6))), Arr(((V)(0D)), ((V)((-4D))), ((V)(20D)), ((V)(0D))), Arr(((V)(46D)), ((V)(12D)), ((V)(13D)), ((V)(1.3))));
D_2119 = Lit(ref _sh[111], _ln[111], ((V)(140D)), ((V)(70D)));
SetC(D_2119, "build", Fn((V _arrowThis2128, int _argc2121, V P_2127, V _a2124, V _a2125, V _a2126, V[] _rest2122) => {
MC[] _mc2145 = _mc;
V o_2129 = default;
o_2129 = Arr();
InvokeC(SP_2118, "forEach", ref _mc2145[115], Fn((V _arrowThis2143, int _argc2130, V _a2132, V _a2133, V _a2134, V _a2135, V[] _rest2131) => {
MC[] _mc2144 = _mc;
V x_2138 = default;
V z_2140 = default;
V r_2142 = default;
{ V _t2136 = ListOf(_a2132);
{ V _t2137 = GetIdx(_t2136, 0D);
x_2138 = _t2137; }
{ V _t2139 = GetIdx(_t2136, 1D);
z_2140 = _t2139; }
{ V _t2141 = GetIdx(_t2136, 2D);
r_2142 = _t2141; }
}
return InvokeC(o_2129, "push", ref _mc2144[114], Call(cyl_13, V.Undef, x_2138, ((V)(0D)), z_2140, Add(r_2142, ((V)(4D))), ((V)(3D)), ((V)("#121318")), Call(cer_35, V.Undef, Lit(ref _sh[112], _ln[112], ((V)(22D))))), Call(cyl_13, V.Undef, x_2138, ((V)(3D)), z_2140, Add(r_2142, ((V)(1D))), ((V)(3.4)), ((V)("#1d1f26")), Call(mt_33, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(0.82))))))), Call(arcW_17, V.Undef, x_2138, ((V)(6.4)), z_2140, ((V)((ToNum(r_2142) * 0.75))), ((V)((ToNum(r_2142) * 0.75))), ((V)(1.1)), ((V)(0.7)), ((V)(0D)), ((V)((2D * PI_30))), ((V)("#6ac8ff")), Call(em_25, V.Undef, Lit(ref _sh[114], _ln[114], ((V)(22D))))), Call(cyl_13, V.Undef, x_2138, ((V)(6.4)), z_2140, ((V)((ToNum(r_2142) * 0.4))), ((V)(0.6)), ((V)("#2c2f38")), Call(mt_33, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(16D))))));
}, 1, "", true));
return o_2129;
return default;
}, 1, "", true), ref _ic2146[88]);
yb_2120 = Fn((V _arrowThis2154, int _argc2147, V r_2153, V _a2150, V _a2151, V _a2152, V[] _rest2148) => {
return ((V)(((7D + 12D) + (GtN(r_2153, 15D) ? 3D : 0D))));
}, 1, "", true);
SetC(D_2119, "layers", InvokeC(SP_2118, "map", ref _mc2230[118], Fn((V _arrowThis2170, int _argc2155, V _a2157, V _a2158, V _a2159, V _a2160, V[] _rest2156) => {
V x_2163 = default;
V z_2165 = default;
V r_2167 = default;
V ph_2169 = default;
{ V _t2161 = ListOf(_a2157);
{ V _t2162 = GetIdx(_t2161, 0D);
x_2163 = _t2162; }
{ V _t2164 = GetIdx(_t2161, 1D);
z_2165 = _t2164; }
{ V _t2166 = GetIdx(_t2161, 2D);
r_2167 = _t2166; }
{ V _t2168 = GetIdx(_t2161, 3D);
ph_2169 = _t2168; }
}
return Lit(ref _sh[120], _ln[120], Fn((V _arrowThis2178, int _argc2171, V P_2177, V _a2174, V _a2175, V _a2176, V[] _rest2172) => {
double y_2179 = 0;
y_2179 = H2180(ToNum(r_2167));
return Arr(Call(cyl_13, V.Undef, x_2163, ((V)((y_2179 - 1.6))), z_2165, ((V)((ToNum(r_2167) * 0.2))), ((V)(2.2)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(12D)), ((V)(1D))))), Call(cyl_13, V.Undef, x_2163, ((V)((y_2179 + 0.4))), z_2165, ((V)(0.7)), ((V)((ToNum(r_2167) * 0.78))), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(6D))))), Call(ball_14, V.Undef, x_2163, ((V)((y_2179 + (ToNum(r_2167) * 0.78)))), z_2165, ((V)((ToNum(r_2167) * 0.22))), ((V)("#c9a6ff")), Call(em_25, V.Undef, Lit(ref _sh[118], _ln[118], ((V)(5D))))), Call(ball_14, V.Undef, x_2163, ((V)(y_2179)), z_2165, r_2167, ((V)("#cfeaff")), Call(cer_35, V.Undef, Lit(ref _sh[119], _ln[119], ((V)(0.26)), ((V)(22D)), ((V)(9D)), ((V)(1D))))));
return default;
}, 1, "build", true), Fn((V _arrowThis2189, int _argc2181, V p_2187, V s_2188, V _a2185, V _a2186, V[] _rest2182) => {
V k_2190 = default;
double y_2191 = 0;
V c0_2192 = default;
double Rs_2193 = 0;
V R_2194 = default;
JsStrBuf a_2195 = null;
k_2190 = Call(kOf_47, V.Undef, p_2187);
y_2191 = H2180(ToNum(r_2167));
c0_2192 = Call(p_2187, V.Undef, x_2163, Add(((V)(y_2191)), r_2167), z_2165);
Rs_2193 = ((ToNum(r_2167) * ToNum(k_2190)) * 0.93);
R_2194 = Call(rng_40, V.Undef, ((V)(JsStrBuf.Begin().S("arc").V(x_2163).End())));
a_2195 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis2203, int _argc2196, V j_2202, V _a2199, V _a2200, V _a2201, V[] _rest2197) => {
MC[] _mc2229 = _mc;
V vs_2204 = default;
vs_2204 = Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis2211, int _argc2205, V _a2207, V _a2208, V _a2209, V _a2210, V[] _rest2206) => {
double ph2_2212 = 0;
V e_2213 = default;
JsStrBuf d_2214 = null;
ph2_2212 = ((ToNum(j_2202) * 1.26) + (ToNum(Call(R_2194, V.Undef)) * 0.5));
e_2213 = Arr(Add(GetI(c0_2192, 0), ((V)((FdLibm.Cos(ph2_2212) * Rs_2193)))), Add(GetI(c0_2192, 1), ((V)(((FdLibm.Sin(ph2_2212) * Rs_2193) * 0.98)))));
d_2214 = new JsStrBuf(JsStrBuf.Begin().S("M").V(Call(P2_42, V.Undef, c0_2192)).End());
Call(rep_38, V.Undef, ((V)(4D)), Fn((V _arrowThis2222, int _argc2215, V m_2221, V _a2218, V _a2219, V _a2220, V[] _rest2216) => {
double t_2223 = 0;
double nx_2224 = 0;
double ny_2225 = 0;
V L_2226 = default;
double jj_2227 = 0;
t_2223 = (ToNum(Add(m_2221, ((V)(1D)))) / 5D);
nx_2224 = (-(ToNum(GetI(e_2213, 1)) - ToNum(GetI(c0_2192, 1))));
ny_2225 = (ToNum(GetI(e_2213, 0)) - ToNum(GetI(c0_2192, 0)));
L_2226 = (((V)(Hypot(nx_2224, ny_2225))) is var _t2228 && Truthy(_t2228) ? _t2228 : ((V)(1D)));
jj_2227 = (((ToNum(Call(R_2194, V.Undef)) - 0.5) * 0.35) * Rs_2193);
d_2214.S("L").V(Call(f1_23, V.Undef, Add(Add(GetI(c0_2192, 0), ((V)(((ToNum(GetI(e_2213, 0)) - ToNum(GetI(c0_2192, 0))) * t_2223)))), ((V)(((nx_2224 / ToNum(L_2226)) * jj_2227)))))).S(" ").V(Call(f1_23, V.Undef, Add(Add(GetI(c0_2192, 1), ((V)(((ToNum(GetI(e_2213, 1)) - ToNum(GetI(c0_2192, 1))) * t_2223)))), ((V)(((ny_2225 / ToNum(L_2226)) * jj_2227))))));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S(d_2214.Str).S("L").V(Call(P2_42, V.Undef, e_2213)).End()));
return default;
}, 0, "", true));
a_2195.S("<path d=\"").V(GetI(vs_2204, 0)).S("\" fill=\"none\" stroke=\"#b48cff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2190)))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.28\">").V(Call(anD_53, V.Undef, ((V)("d")), InvokeC(vs_2204, "join", ref _mc2229[116], ((V)(";"))), ((V)(0.36)), ((V)(((-ToNum(j_2202)) * 0.07))))).S("</path><path d=\"").V(GetI(vs_2204, 0)).S("\" fill=\"none\" stroke=\"#f4ecff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.45 * ToNum(k_2190)))))).S("\">").V(Call(anD_53, V.Undef, ((V)("d")), InvokeC(vs_2204, "join", ref _mc2229[117], ((V)(";"))), ((V)(0.36)), ((V)(((-ToNum(j_2202)) * 0.07))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("1;0.4;1;0.7;1")), ((V)(0.5)), ((V)(((-ToNum(j_2202)) * 0.1))))).S("</path>");
return default;
}, 1, "", true));
a_2195.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(c0_2192, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(c0_2192, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(r_2167) * 0.75) * ToNum(k_2190)))))).S("\" fill=\"url(#sbg)\" opacity=\"0.6\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.2;0.45;0.25;0.4;0.2")), ((V)(0.9)))).S("</circle>");
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-3.4) * ToNum(k_2190)))))).S(";0 0").End())), ((V)(3.4)), ((V)((-ToNum(ph_2169)))))).V(s_2188).S(a_2195.Str).S("</g>").End()));
return default;
}, 2, "wrap", true));
}, 1, "", true)), ref _ic2146[89]);
SetC(D_2119, "fx", Fn((V _arrowThis2238, int _argc2231, V c_2237, V _a2234, V _a2235, V _a2236, V[] _rest2232) => {
MC[] _mc2266 = _mc;
IC[] _ic2241 = _ic;
V p_2239 = default;
JsStrBuf f_2240 = null;
p_2239 = GetC(c_2237, "p", ref _ic2241[90]);
f_2240 = new JsStrBuf("");
InvokeC(SP_2118, "forEach", ref _mc2266[120], Fn((V _arrowThis2256, int _argc2242, V _a2244, V i_2248, V _a2246, V _a2247, V[] _rest2243) => {
MC[] _mc2265 = _mc;
V x_2251 = default;
V z_2253 = default;
V r_2255 = default;
{ V _t2249 = ListOf(_a2244);
{ V _t2250 = GetIdx(_t2249, 0D);
x_2251 = _t2250; }
{ V _t2252 = GetIdx(_t2249, 1D);
z_2253 = _t2252; }
{ V _t2254 = GetIdx(_t2249, 2D);
r_2255 = _t2254; }
}
f_2240.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_2239, ((V)(7.4)), x_2251, z_2253)).S("\">").V(InvokeC(Call(rep_38, V.Undef, ((V)(2D)), Fn((V _arrowThis2264, int _argc2257, V j_2263, V _a2260, V _a2261, V _a2262, V[] _rest2258) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2255) * 0.6))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2255) * 0.6))))).S("\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.7\">").V(Call(an_51, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((ToNum(r_2255) * 0.5))))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2255) * 1.3))))).End())), ((V)(1.8)), ((V)((((-ToNum(i_2248)) * 0.4) - (ToNum(j_2263) * 0.9)))))).V(Call(an_51, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((ToNum(r_2255) * 0.5))))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2255) * 1.3))))).End())), ((V)(1.8)), ((V)((((-ToNum(i_2248)) * 0.4) - (ToNum(j_2263) * 0.9)))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(1.8)), ((V)((((-ToNum(i_2248)) * 0.4) - (ToNum(j_2263) * 0.9)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc2265[119], ((V)("")))).S("</g>");
return default;
}, 2, "", true));
return Lit(ref _sh[121], _ln[121], ((V)("<radialGradient id=\"sbg\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#b48cff\" stop-opacity=\"0.9\"/><stop offset=\"0.45\" stop-color=\"#b48cff\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#b48cff\" stop-opacity=\"0\"/></radialGradient>")), ((V)(f_2240.Str)));
return default;
}, 1, "", true), ref _ic2146[91]);
return D_2119;
return default;
}, 1, "", true), ref _ic527[92]);
SetC(N_24, "coneHearth", Fn((V _arrowThis2274, int _argc2267, V S_2273, V _a2270, V _a2271, V _a2272, V[] _rest2268) => {
V BK_2275 = default;
BK_2275 = ((V)("#2a2b2e"));
return Lit(ref _sh[135], _ln[135], ((V)(110D)), ((V)(84D)), Fn((V _arrowThis2283, int _argc2276, V P_2282, V _a2279, V _a2280, V _a2281, V[] _rest2277) => {
MC[] _mc2300 = _mc;
V o_2284 = default;
o_2284 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(3D)), ((V)("#3a3c40")), Call(cer_35, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(31D)), ((V)(28D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(33D)), ((V)(0.8)), ((V)("#55585e")), Call(cer_35, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(28D)), ((V)(28D))))));
Invoke(o_2284, "push", Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(26D)), ((V)(30D)), BK_2275, Call(pt_37, V.Undef, Lit(ref _sh[124], _ln[124], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(13D)), ((V)(0D)), ((V)(1D))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.6))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D)), ((V)(15.8)), ((V)(30D)), BK_2275, Call(pt_37, V.Undef, Lit(ref _sh[125], _ln[125], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.32))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(89.6)), ((V)(0D)), ((V)(5.2)), ((V)(104D)), BK_2275, Call(pt_37, V.Undef, Lit(ref _sh[126], _ln[126], ((V)(16D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(188D)), ((V)(0D)), ((V)(9D)), ((V)(3.4)), BK_2275, Call(pt_37, V.Undef, Lit(ref _sh[127], _ln[127], ((V)(16D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(0D)), ((V)(5.7)), ((V)(1.4)), ((V)("#3e4045")), Call(mt_33, V.Undef, Lit(ref _sh[128], _ln[128], ((V)(16D))))));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D))), Arr(((V)(2D)), ((V)(0D))), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)(1.5)), ((V)(1D))), Arr(((V)(1D)), ((V)(2D)))), "forEach", ref _mc2300[122], Fn((V _arrowThis2296, int _argc2285, V _a2287, V _a2288, V _a2289, V _a2290, V[] _rest2286) => {
MC[] _mc2299 = _mc;
double x_2297 = 0;
double y_2298 = 0;
V i_2293 = default;
V j_2295 = default;
{ V _t2291 = ListOf(_a2287);
{ V _t2292 = GetIdx(_t2291, 0D);
i_2293 = _t2292; }
{ V _t2294 = GetIdx(_t2291, 1D);
j_2295 = _t2294; }
}
x_2297 = (46D + (ToNum(i_2293) * 7.6));
y_2298 = ((4D + 3.8) + (ToNum(j_2295) * 6.8));
InvokeC(o_2284, "push", ref _mc2299[121], Call(solid_11, V.Undef, Lit(ref _sh[129], _ln[129], ((V)("z")), ((V)("el")), Arr(((V)(x_2297)), ((V)(y_2298))), ((V)(3.8)), ((V)(3.6)), ((V)(12D)), Arr(Arr(((V)((-14D))), ((V)(0D))), Arr(((V)(12D)), ((V)(0D)))), ((V)((SEqN(j_2295, 2D) ? "#7a5234" : "#8a5a34"))), ((V)("wood")))), Call(disc_18, V.Undef, ((V)(x_2297)), ((V)(y_2298)), ((V)(12D)), ((V)(3.2)), ((V)(0.4)), ((V)("#d9b48a")), Call(wd_34, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(12D)), ((V)(1D))))));
return default;
}, 1, "", true));
InvokeSpread(o_2284, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(53.6)), ((V)(0D)), ((V)((-15D))), ((V)(26D)), ((V)(1.2)), ((V)(1.4)), BK_2275, Call(mt_33, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(0.4)))))).Add(Call(box_12, V.Undef, ((V)(53.6)), ((V)(0D)), ((V)(13D)), ((V)(26D)), ((V)(1.2)), ((V)(1.4)), BK_2275, Call(mt_33, V.Undef, Lit(ref _sh[132], _ln[132], ((V)(0.4)))))).Spread(InvokeC(Arr(((V)(41.8)), ((V)(65.4))), "map", ref _mc2300[123], Fn((V _arrowThis2308, int _argc2301, V x_2307, V _a2304, V _a2305, V _a2306, V[] _rest2302) => {
return Call(box_12, V.Undef, x_2307, ((V)(0D)), ((V)((-1D))), ((V)(1.2)), ((V)(14D)), ((V)(28D)), BK_2275, Call(mt_33, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(0.4)))));
}, 1, "", true))).V);
return o_2284;
return default;
}, 1, "build", true), Fn((V _arrowThis2316, int _argc2309, V c_2315, V _a2312, V _a2313, V _a2314, V[] _rest2310) => {
MC[] _mc2324 = _mc;
IC[] _ic2323 = _ic;
V p_2317 = default;
V k_2318 = default;
V q_2319 = default;
JsStrBuf f_2320 = null;
V F_2321 = default;
Tup g_2322 = default;
p_2317 = GetC(c_2315, "p", ref _ic2323[93]);
k_2318 = GetC(c_2315, "k", ref _ic2323[94]);
q_2319 = Call(p_2317, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(22.6)));
f_2320 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_2319)).S(")\"><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((15D * ToNum(k_2318)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((9.5 * ToNum(k_2318)))))).S("\" fill=\"#141210\" stroke=\"#4a4c52\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.1 * ToNum(k_2318)))))).S("\"/><ellipse cy=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_2318)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((12D * ToNum(k_2318)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.5 * ToNum(k_2318)))))).S("\" fill=\"url(#chot)\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.75;0.95;0.6")), ((V)(1.8)))).S("</ellipse>").S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-9D) * ToNum(k_2318)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_2318)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((18D * ToNum(k_2318)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_2318)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(k_2318)))))).S("\" fill=\"#5a3418\" transform=\"rotate(-6)\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-8D) * ToNum(k_2318)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((4.4 * ToNum(k_2318)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((16D * ToNum(k_2318)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2318)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_2318)))))).S("\" fill=\"#6a3e1e\" transform=\"rotate(8)\"/></g>").End());
F_2321 = InvokeC(GetC(RD_8, "H", ref _ic2323[95]), "fire", ref _mc2324[124], c_2315, Arr(Arr(((V)((-3D))), ((V)(40D)), ((V)(21D)), ((V)(0.55))), Arr(((V)(3.5)), ((V)(40.5)), ((V)(21.5)), ((V)(0.48)))));
f_2320.S("<g clip-path=\"url(#cclip)\">").V(GetC(F_2321, "over", ref _ic2323[96])).S("</g>");
g_2322 = CallT(p_2317, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)));
f_2320.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, g_2322.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, g_2322.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((30D * ToNum(k_2318)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((14D * ToNum(k_2318)))))).S("\" fill=\"#ff9a3a\" opacity=\"0.12\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.08;0.18;0.1")), ((V)(1.6)))).S("</ellipse>");
return Lit(ref _sh[134], _ln[134], ((V)(JsStrBuf.Begin().S("<radialGradient id=\"chot\" cx=\"50%\" cy=\"70%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#ffcf6a\"/><stop offset=\"0.5\" stop-color=\"#ff7a22\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#3a1a0a\" stop-opacity=\"0\"/></radialGradient><clipPath id=\"cclip\"><ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_2319, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_2319, 1)) - (5D * ToNum(k_2318))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((15D * ToNum(k_2318)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((14.5 * ToNum(k_2318)))))).S("\"/></clipPath>").End())), ((V)(f_2320.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic527[97]);
BOOKC_73 = Arr(((V)("#7f2030")), ((V)("#1f4f3e")), ((V)("#2b3f7a")), ((V)("#c99a2e")), ((V)("#5a2a5e")), ((V)("#e9dfcc")), ((V)("#3a2a22")), ((V)("#a8592b")), ((V)("#2c2d31")), ((V)("#6b8fb8")), ((V)("#9fb58c")), ((V)("#d9483b")));
shelfBooks_74 = Fn((V _arrowThis2339, int _argc2325, V o_2331, V R_2332, V x0_2333, V x1_2334, V[] _rest2326) => {
MC[] _mc2348 = _mc;
V x_2340 = default;
V y_2335 = default;
V zb_2336 = default;
V dmax_2337 = default;
V hmax_2338 = default;
y_2335 = (_argc2325 > 4 ? _rest2326[0] : V.Undef);
zb_2336 = (_argc2325 > 5 ? _rest2326[1] : V.Undef);
dmax_2337 = (_argc2325 > 6 ? _rest2326[2] : V.Undef);
hmax_2338 = (_argc2325 > 7 ? _rest2326[3] : V.Undef);
x_2340 = Add(x0_2333, ((V)(0.6)));
while (LtN(x_2340, (ToNum(x1_2334) - 2D))) {
V k_2341 = default;
double w_2342 = 0;
double h_2343 = 0;
double d_2344 = 0;
V col_2345 = default;
V zf_2346 = default;
k_2341 = Call(R_2332, V.Undef);
if ((LtN(k_2341, 0.08) && ((ToNum(x1_2334) - ToNum(x_2340)) > 14D))) {
V t_2347 = default;
t_2347 = Call(R_2332, V.Undef);
if (LtN(t_2347, 0.5)) {
PushC(o_2331, ref _mc2348[125], Call(cyl_13, V.Undef, Add(x_2340, ((V)(4D))), y_2335, Add(zb_2336, ((V)((ToNum(dmax_2337) / 2D)))), ((V)(3.2)), ((V)((ToNum(hmax_2338) * 0.55))), GetIdx(Arr(((V)("#e9e4da")), ((V)("#3f6a8a")), ((V)("#c8693f"))), System.Math.Floor((ToNum(Call(R_2332, V.Undef)) * 3D))), Call(cer_35, V.Undef, Lit(ref _sh[136], _ln[136], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)((ToNum(hmax_2338) * 0.3))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(hmax_2338) * 0.55))), ((V)(0D)), ((V)(0.5))))))));
} else {
InvokeC(o_2331, "push", ref _mc2348[126], Call(cyl_13, V.Undef, Add(x_2340, ((V)(4D))), y_2335, Add(zb_2336, ((V)((ToNum(dmax_2337) / 2D)))), ((V)(2.6)), ((V)(1.4)), ((V)("#3a2a22")), Call(wd_34, V.Undef, Lit(ref _sh[137], _ln[137], ((V)(10D))))), Call(ball_14, V.Undef, Add(x_2340, ((V)(4D))), Add(y_2335, ((V)(1.4))), Add(zb_2336, ((V)((ToNum(dmax_2337) / 2D)))), ((V)(3.6)), ((V)("#6b8fb8")), Lit(ref _sh[138], _ln[138], ((V)(6D)), ((V)(12D)))));
}
x_2340 = Add(x_2340, ((V)(9D)));
continue;
}
if ((LtN(k_2341, 0.16) && ((ToNum(x1_2334) - ToNum(x_2340)) > 14D))) {
double w_2349 = 0;
w_2349 = (11D + (ToNum(Call(R_2332, V.Undef)) * 3D));
Call(rep_38, V.Undef, ((V)((3D + System.Math.Floor((ToNum(Call(R_2332, V.Undef)) * 3D))))), Fn((V _arrowThis2357, int _argc2350, V j_2356, V _a2353, V _a2354, V _a2355, V[] _rest2351) => {
MC[] _mc2358 = _mc;
return PushC(o_2331, ref _mc2358[127], Call(box_12, V.Undef, Add(x_2340, ((V)((w_2349 / 2D)))), Add(y_2335, ((V)((ToNum(j_2356) * 2.6)))), Add(zb_2336, ((V)((ToNum(dmax_2337) / 2D)))), ((V)((w_2349 - (ToNum(j_2356) * 0.6)))), ((V)(2.4)), ((V)(((ToNum(dmax_2337) - 2D) - (ToNum(j_2356) * 0.4)))), GetIdx(BOOKC_73, System.Math.Floor((ToNum(Call(R_2332, V.Undef)) * 12D))), Call(pt_37, V.Undef, Lit(ref _sh[139], _ln[139], ((V)(0.5))))));
}, 1, "", true));
x_2340 = Add(x_2340, ((V)((w_2349 + 1D))));
continue;
}
w_2342 = (2.4 + (ToNum(Call(R_2332, V.Undef)) * 2.6));
h_2343 = (ToNum(hmax_2338) * (0.7 + (ToNum(Call(R_2332, V.Undef)) * 0.28)));
d_2344 = (ToNum(dmax_2337) - (ToNum(Call(R_2332, V.Undef)) * 3D));
col_2345 = GetIdx(BOOKC_73, System.Math.Floor((ToNum(Call(R_2332, V.Undef)) * 12D)));
zf_2346 = Add(zb_2336, ((V)(d_2344)));
PushC(o_2331, ref _mc2348[128], Call(box_12, V.Undef, Add(x_2340, ((V)((w_2342 / 2D)))), y_2335, Add(zb_2336, ((V)((d_2344 / 2D)))), ((V)(w_2342)), ((V)(h_2343)), ((V)(d_2344)), col_2345, Call(pt_37, V.Undef, Lit(ref _sh[140], _ln[140], ((V)(0.5))))));
if (LtN(Call(R_2332, V.Undef), 0.7)) {
InvokeC(Arr(((V)(0.78)), ((V)(0.18))), "forEach", ref _mc2348[130], Fn((V _arrowThis2366, int _argc2359, V t_2365, V _a2362, V _a2363, V _a2364, V[] _rest2360) => {
MC[] _mc2367 = _mc;
return PushC(o_2331, ref _mc2367[129], Call(box_12, V.Undef, Add(x_2340, ((V)((w_2342 / 2D)))), Add(y_2335, ((V)((h_2343 * ToNum(t_2365))))), Add(zf_2346, ((V)(0.15))), ((V)((w_2342 * 0.86))), ((V)(0.7)), ((V)(0.3)), GOLD_26, Call(mt_33, V.Undef, Lit(ref _sh[141], _ln[141], ((V)(0D)), ((V)(1D))))));
}, 1, "", true));
}
x_2340 = Add(x_2340, ((V)((w_2342 + 0.2))));
}
return default;
}, 8, "", true);
SetC(N_24, "library", Fn((V _arrowThis2375, int _argc2368, V S_2374, V _a2371, V _a2372, V _a2373, V[] _rest2369) => {
MC[] _mc2432 = _mc;
IC[] _ic2397 = _ic;
double W_2376 = 0;
double H_2377 = 0;
double DD_2378 = 0;
V WAL_2379 = default;
V WD_2380 = default;
V ys_2381 = default;
V bays_2382 = default;
double zb_2383 = 0;
double LX_2384 = 0;
V lz_2385 = default;
V R_2386 = default;
V lev_2387 = default;
V L_2388 = default;
W_2376 = 170D;
H_2377 = 150D;
DD_2378 = 38D;
WAL_2379 = ((V)("#5b3820"));
WD_2380 = ((V)("#4a2c18"));
ys_2381 = Arr(((V)(10D)), ((V)(38D)), ((V)(66D)), ((V)(94D)), ((V)(122D)));
bays_2382 = Arr(Arr(((V)((((-W_2376) / 2D) + 6D))), ((V)((-27D)))), Arr(((V)((-24.5))), ((V)(24.5))), Arr(((V)(27D)), ((V)(((W_2376 / 2D) - 6D)))));
zb_2383 = (((-DD_2378) / 2D) + 3D);
LX_2384 = 32D;
lz_2385 = Fn((V _arrowThis2396, int _argc2389, V y_2395, V _a2392, V _a2393, V _a2394, V[] _rest2390) => {
return ((V)((50D - ((ToNum(y_2395) / 132D) * 28D))));
}, 1, "", true);
R_2386 = Call(rng_40, V.Undef, ((V)(JsStrBuf.Begin().S("lib").V((GetC(S_2374, "nm", ref _ic2397[98]) is var _t2398 && Truthy(_t2398) ? _t2398 : ((V)("")))).End())));
lev_2387 = InvokeC(ys_2381, "map", ref _mc2432[134], Fn((V _arrowThis2407, int _argc2399, V y_2405, V j_2406, V _a2403, V _a2404, V[] _rest2400) => {
MC[] _mc2419 = _mc;
V o_2408 = default;
double top_2409 = 0;
o_2408 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(y_2405) - 2.4))), ((V)(0D)), ((V)((W_2376 - 10D))), ((V)(2.4)), ((V)((DD_2378 - 2D))), WAL_2379, Call(wd_34, V.Undef, Lit(ref _sh[142], _ln[142], ((V)(0.6))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(y_2405) - 2.4))), ((V)(((DD_2378 / 2D) - 0.6))), ((V)((W_2376 - 10D))), ((V)(2.4)), ((V)(0.9)), Call(shade_21, V.Undef, WAL_2379, ((V)(1.15))), Call(wd_34, V.Undef, Lit(ref _sh[143], _ln[143], ((V)(0.3)), ((V)(1D))))));
top_2409 = (LtN(j_2406, 4D) ? (ToNum(GetK(ys_2381, Add(j_2406, ((V)(1D))))) - 2.4) : H_2377);
InvokeC(Arr(((V)((-25.75))), ((V)(25.75))), "forEach", ref _mc2419[132], Fn((V _arrowThis2417, int _argc2410, V x_2416, V _a2413, V _a2414, V _a2415, V[] _rest2411) => {
MC[] _mc2418 = _mc;
return PushC(o_2408, ref _mc2418[131], Call(box_12, V.Undef, x_2416, y_2405, ((V)(0D)), ((V)(2.5)), ((V)((top_2409 - ToNum(y_2405)))), ((V)((DD_2378 - 2D))), WAL_2379, Call(wd_34, V.Undef, Lit(ref _sh[144], _ln[144], ((V)(0.4))))));
}, 1, "", true));
InvokeC(bays_2382, "forEach", ref _mc2419[133], Fn((V _arrowThis2431, int _argc2420, V _a2422, V _a2423, V _a2424, V _a2425, V[] _rest2421) => {
V a_2428 = default;
V b_2430 = default;
{ V _t2426 = ListOf(_a2422);
{ V _t2427 = GetIdx(_t2426, 0D);
a_2428 = _t2427; }
{ V _t2429 = GetIdx(_t2426, 1D);
b_2430 = _t2429; }
}
return Call(shelfBooks_74, V.Undef, o_2408, R_2386, a_2428, b_2430, y_2405, ((V)(zb_2383)), ((V)((DD_2378 - 9D))), ((V)(Min(24D, ((top_2409 - ToNum(y_2405)) - 3D)))));
}, 1, "", true));
return o_2408;
return default;
}, 2, "", true));
L_2388 = Arr(Lit(ref _sh[147], _ln[147], ((V)(1D)), FnTup((V _arrowThis2440, int _argc2433, V P_2439, V _a2436, V _a2437, V _a2438, V[] _rest2434) => {
return new Tup(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((((-DD_2378) / 2D) + 1D))), ((V)((W_2376 - 4D))), ((V)(H_2377)), ((V)(2D)), WD_2380, Call(wd_34, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(1D))))), Call(box_12, V.Undef, ((V)((-((W_2376 / 2D) - 3D)))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(H_2377)), ((V)(DD_2378)), WAL_2379, Call(wd_34, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(1.5))))));
}, 1, "build", true)));
InvokeC(lev_2387, "forEach", ref _mc2432[136], Fn((V _arrowThis2448, int _argc2441, V o_2447, V _a2444, V _a2445, V _a2446, V[] _rest2442) => {
MC[] _mc2457 = _mc;
return PushC(L_2388, ref _mc2457[135], Lit(ref _sh[148], _ln[148], Fn((V _arrowThis2456, int _argc2449, V P_2455, V _a2452, V _a2453, V _a2454, V[] _rest2450) => {
return o_2447;
}, 1, "build", true)));
}, 1, "", true));
InvokeC(L_2388, "push", ref _mc2432[137], Lit(ref _sh[152], _ln[152], FnTup((V _arrowThis2465, int _argc2458, V P_2464, V _a2461, V _a2462, V _a2463, V[] _rest2459) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(H_2377)), ((V)(0D)), ((V)((W_2376 + 4D))), ((V)(4D)), ((V)((DD_2378 + 4D))), WAL_2379, Call(wd_34, V.Undef, Lit(ref _sh[149], _ln[149], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_2377 + 4D))), ((V)((-1D))), ((V)((W_2376 + 8D))), ((V)(2.6)), ((V)((DD_2378 + 8D))), Call(shade_21, V.Undef, WAL_2379, ((V)(1.08))), Call(wd_34, V.Undef, Lit(ref _sh[150], _ln[150], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_2377 - 1.2))), ((V)(((DD_2378 / 2D) - 1D))), ((V)((W_2376 - 10D))), ((V)(1D)), ((V)(0.6)), ((V)("#ffe9b0")), Call(em_25, V.Undef, Lit(ref _sh[151], _ln[151], ((V)(0.3))))));
}, 1, "build", true)), Lit(ref _sh[154], _ln[154], FnTup((V _arrowThis2473, int _argc2466, V P_2472, V _a2469, V _a2470, V _a2471, V[] _rest2467) => {
return new Tup(Call(box_12, V.Undef, ((V)(((W_2376 / 2D) - 3D))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(H_2377)), ((V)(DD_2378)), WAL_2379, Call(wd_34, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(1.5))))));
}, 1, "build", true)));
PushC(L_2388, ref _mc2432[142], Lit(ref _sh[160], _ln[160], Fn((V _arrowThis2481, int _argc2474, V P_2480, V _a2477, V _a2478, V _a2479, V[] _rest2475) => {
MC[] _mc2493 = _mc;
V o_2482 = default;
double ry_2483 = 0;
double rz_2484 = 0;
o_2482 = Arr();
ry_2483 = 134D;
rz_2484 = 22D;
InvokeSpread(o_2482, "push", new ArrBuilder().Add(Call(solid_11, V.Undef, Lit(ref _sh[155], _ln[155], ((V)("x")), ((V)("el")), Arr(((V)(rz_2484)), ((V)(ry_2483))), ((V)(1.4)), ((V)(1.4)), ((V)(10D)), Arr(Arr(((V)((((-W_2376) / 2D) + 4D))), ((V)(0D))), Arr(((V)(((W_2376 / 2D) - 4D))), ((V)(0D)))), ((V)("#d4a548")), ((V)("metal")), ((V)(1D))))).Spread(InvokeC(Arr(((V)((((-W_2376) / 2D) + 8D))), ((V)(0D)), ((V)(((W_2376 / 2D) - 8D)))), "map", ref _mc2493[138], Fn((V _arrowThis2492, int _argc2485, V x_2491, V _a2488, V _a2489, V _a2490, V[] _rest2486) => {
return Call(box_12, V.Undef, x_2491, ((V)((ry_2483 - 1D))), ((V)((19.5 - 2D))), ((V)(2D)), ((V)(2.4)), ((V)(5D)), ((V)("#b8862e")), Call(mt_33, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(0.6)))));
}, 1, "", true))).V);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2493[140], Fn((V _arrowThis2501, int _argc2494, V sg_2500, V _a2497, V _a2498, V _a2499, V[] _rest2495) => {
MC[] _mc2504 = _mc;
double x_2502 = 0;
x_2502 = (LX_2384 + (ToNum(sg_2500) * 10D));
InvokeC(o_2482, "push", ref _mc2504[139], Call(prism_19, V.Undef, ((V)((x_2502 - 1.3))), ((V)((x_2502 + 1.3))), Arr(Arr(((V)((H2503(0D) + 1.6))), ((V)(0D))), Arr(((V)((H2503(0D) + 4.2))), ((V)(0D))), Arr(((V)((H2503(132D) + 2.6))), ((V)(132D))), Arr(((V)(H2503(132D))), ((V)(132D)))), ((V)("#7a4a2a")), Call(wd_34, V.Undef)), Call(solid_11, V.Undef, Lit(ref _sh[157], _ln[157], ((V)("x")), ((V)("el")), Arr(((V)((H2503(0D) + 2.9))), ((V)(2.6))), ((V)(2.6)), ((V)(2.6)), ((V)(12D)), Arr(Arr(((V)((x_2502 - 1.6))), ((V)(0D))), Arr(((V)((x_2502 + 1.6))), ((V)(0D)))), ((V)("#2c2d31")), ((V)("metal")))), Call(box_12, V.Undef, ((V)(x_2502)), ((V)(131D)), ((V)((H2503(132D) - 0.4))), ((V)(2D)), ((V)(4D)), ((V)(3D)), ((V)("#b8862e")), Call(mt_33, V.Undef, Lit(ref _sh[158], _ln[158], ((V)(0.6))))));
return default;
}, 1, "", true));
Call(rep_38, V.Undef, ((V)(8D)), Fn((V _arrowThis2512, int _argc2505, V i_2511, V _a2508, V _a2509, V _a2510, V[] _rest2506) => {
MC[] _mc2514 = _mc;
double y_2513 = 0;
y_2513 = (14D + (ToNum(i_2511) * 15.5));
PushC(o_2482, ref _mc2514[141], Call(slabX_16, V.Undef, ((V)(LX_2384)), ((V)(y_2513)), ((V)((H2503(y_2513) + 1.6))), ((V)(18.4)), ((V)(1.6)), ((V)(2.6)), ((V)("#8a5a34")), Call(wd_34, V.Undef, Lit(ref _sh[159], _ln[159], ((V)(0.6))))));
return default;
}, 1, "", true));
return o_2482;
return default;
}, 1, "build", true)));
return Lit(ref _sh[163], _ln[163], ((V)((W_2376 + 6D))), ((V)((DD_2378 + 30D))), L_2388, FnTup((V _arrowThis2522, int _argc2515, V P_2521, V _a2518, V _a2519, V _a2520, V[] _rest2516) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_2376 - 6D))), ((V)(8D)), ((V)((DD_2378 - 4D))), Call(shade_21, V.Undef, WAL_2379, ((V)(0.85))), Call(wd_34, V.Undef, Lit(ref _sh[161], _ln[161], ((V)(1D))))));
}, 1, "build", true), Fn((V _arrowThis2529, int _argc2523, V _a2525, V _a2526, V _a2527, V _a2528, V[] _rest2524) => {
return Lit(ref _sh[162], _ln[162], ((V)(120D)), ((V)(70D)), ((V)("url(#gWarm)")));
}, 0, "glow", true));
return default;
}, 1, "", true), ref _ic527[99]);
SetC(N_24, "archBook", Fn((V _arrowThis2537, int _argc2530, V S_2536, V _a2533, V _a2534, V _a2535, V[] _rest2531) => {
double W_2538 = 0;
double H_2539 = 0;
double DD_2540 = 0;
V PNT_2541 = default;
V OAK_2542 = default;
V bays_2543 = default;
double ZF_2544 = 0;
double SPR_2545 = 0;
W_2538 = 176D;
H_2539 = 148D;
DD_2540 = 34D;
PNT_2541 = ((V)("#ece4d4"));
OAK_2542 = ((V)("#c8925a"));
bays_2543 = Arr(Arr(((V)((-58D))), ((V)(25D)), ((V)("b"))), Arr(((V)(0D)), ((V)(30D)), ((V)("n"))), Arr(((V)(58D)), ((V)(25D)), ((V)("b"))));
ZF_2544 = (DD_2540 / 2D);
SPR_2545 = 106D;
return Lit(ref _sh[179], _ln[179], ((V)((W_2538 + 6D))), ((V)((DD_2540 + 6D))), Fn((V _arrowThis2553, int _argc2546, V P_2552, V _a2549, V _a2550, V _a2551, V[] _rest2547) => {
MC[] _mc2559 = _mc;
IC[] _ic2557 = _ic;
V R_2554 = default;
V o_2555 = default;
double zb_2556 = 0;
R_2554 = Call(rng_40, V.Undef, ((V)(JsStrBuf.Begin().S("arch").V((GetC(S_2536, "nm", ref _ic2557[100]) is var _t2558 && Truthy(_t2558) ? _t2558 : ((V)("")))).End())));
o_2555 = Arr();
zb_2556 = (((-DD_2540) / 2D) + 2.5);
InvokeC(o_2555, "push", ref _mc2559[143], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((((-DD_2540) / 2D) + 1D))), ((V)((W_2538 - 4D))), ((V)(H_2539)), ((V)(2D)), ((V)("#d9cfbc")), Call(pt_37, V.Undef, Lit(ref _sh[164], _ln[164], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_2538)), ((V)(9D)), ((V)(DD_2540)), PNT_2541, Call(pt_37, V.Undef, Lit(ref _sh[165], _ln[165], ((V)(1D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2559[145], Fn((V _arrowThis2567, int _argc2560, V sg_2566, V _a2563, V _a2564, V _a2565, V[] _rest2561) => {
MC[] _mc2568 = _mc;
return PushC(o_2555, ref _mc2568[144], Call(box_12, V.Undef, ((V)((ToNum(sg_2566) * ((W_2538 / 2D) - 3D)))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(H_2539)), ((V)(DD_2540)), PNT_2541, Call(pt_37, V.Undef, Lit(ref _sh[166], _ln[166], ((V)(1D))))));
}, 1, "", true));
InvokeC(o_2555, "push", ref _mc2559[146], Call(box_12, V.Undef, ((V)(0D)), ((V)(H_2539)), ((V)(0D)), ((V)((W_2538 + 4D))), ((V)(4D)), ((V)((DD_2540 + 4D))), PNT_2541, Call(pt_37, V.Undef, Lit(ref _sh[167], _ln[167], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_2539 + 4D))), ((V)((-1D))), ((V)((W_2538 + 8D))), ((V)(3D)), ((V)((DD_2540 + 8D))), Call(mix_22, V.Undef, PNT_2541, ((V)("#ffffff")), ((V)(0.3))), Call(pt_37, V.Undef, Lit(ref _sh[168], _ln[168], ((V)(1D))))));
InvokeC(bays_2543, "forEach", ref _mc2559[150], Fn((V _arrowThis2582, int _argc2569, V _a2571, V _a2572, V _a2573, V _a2574, V[] _rest2570) => {
MC[] _mc2592 = _mc;
V x_2577 = default;
V hw_2579 = default;
V t_2581 = default;
{ V _t2575 = ListOf(_a2571);
{ V _t2576 = GetIdx(_t2575, 0D);
x_2577 = _t2576; }
{ V _t2578 = GetIdx(_t2575, 1D);
hw_2579 = _t2578; }
{ V _t2580 = GetIdx(_t2575, 2D);
t_2581 = _t2580; }
}
if (SEqS(t_2581, "b")) {
InvokeC(Arr(((V)(36D)), ((V)(64D)), ((V)(92D)), ((V)(118D))), "forEach", ref _mc2592[148], Fn((V _arrowThis2590, int _argc2583, V y_2589, V _a2586, V _a2587, V _a2588, V[] _rest2584) => {
MC[] _mc2591 = _mc;
return PushC(o_2555, ref _mc2591[147], Call(box_12, V.Undef, x_2577, ((V)((ToNum(y_2589) - 2.2))), ((V)((-1D))), ((V)((ToNum(hw_2579) * 2D))), ((V)(2.2)), ((V)((DD_2540 - 6D))), OAK_2542, Call(wd_34, V.Undef, Lit(ref _sh[169], _ln[169], ((V)(0.5))))));
}, 1, "", true));
InvokeC(Arr(((V)(9D)), ((V)(36D)), ((V)(64D)), ((V)(92D)), ((V)(118D))), "forEach", ref _mc2592[149], Fn((V _arrowThis2600, int _argc2593, V y_2599, V _a2596, V _a2597, V _a2598, V[] _rest2594) => {
return Call(shelfBooks_74, V.Undef, o_2555, R_2554, ((V)((ToNum(x_2577) - ToNum(hw_2579)))), Add(x_2577, hw_2579), y_2599, ((V)(zb_2556)), ((V)((DD_2540 - 10D))), ((V)(24D)));
}, 1, "", true));
} else {
Invoke(o_2555, "push", Call(box_12, V.Undef, x_2577, ((V)(9D)), ((V)(0D)), ((V)((ToNum(hw_2579) * 2D))), ((V)(22D)), ((V)((DD_2540 - 4D))), PNT_2541, Call(pt_37, V.Undef, Lit(ref _sh[170], _ln[170], ((V)(1D))))), Call(solid_11, V.Undef, Lit(ref _sh[171], _ln[171], ((V)("y")), ((V)("rr")), Arr(x_2577, ((V)(1D))), ((V)((ToNum(hw_2579) - 1D))), ((V)(((DD_2540 / 2D) - 3D))), ((V)(6D)), Arr(Arr(((V)(31D)), ((V)(1.4)), ((V)(0.97))), Arr(((V)(32.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(37D)), ((V)(0D)), ((V)(1D))), Arr(((V)(39D)), ((V)(3D)), ((V)(0.94))), Arr(((V)(40D)), ((V)(7D)), ((V)(0.84)))), ((V)("#6b8fb8")), ((V)(1D)), ((V)("fab")))), Call(solid_11, V.Undef, Lit(ref _sh[172], _ln[172], ((V)("x")), ((V)("el")), Arr(((V)((zb_2556 + 6D))), ((V)(46D))), ((V)(6D)), ((V)(6D)), ((V)(14D)), Arr(Arr(((V)(((ToNum(x_2577) - ToNum(hw_2579)) + 2D))), ((V)(0D)), ((V)(0.75))), Arr(((V)(((ToNum(x_2577) - ToNum(hw_2579)) + 4D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(x_2577, hw_2579)) - 4D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(x_2577, hw_2579)) - 2D))), ((V)(0D)), ((V)(0.75)))), ((V)("#e9d9b0")), ((V)(1D)), ((V)("fab")))), Call(throwP_68, V.Undef, ((V)((ToNum(x_2577) - 14D))), ((V)(39D)), ((V)((zb_2556 + 13D))), ((V)(18D)), ((V)("#c99a2e"))), Call(throwP_68, V.Undef, Add(x_2577, ((V)(15D))), ((V)(39D)), ((V)((zb_2556 + 13D))), ((V)(16D)), ((V)("#efe4cc"))), Call(box_12, V.Undef, x_2577, ((V)(98D)), ((V)((zb_2556 + 0.6))), ((V)(2.4)), ((V)(2.4)), ((V)(3D)), GOLD_26, Call(mt_33, V.Undef, Lit(ref _sh[173], _ln[173], ((V)(0.6))))), Call(cyl_13, V.Undef, x_2577, ((V)(92D)), ((V)((zb_2556 + 4D))), ((V)(4.2)), ((V)(6D)), ((V)("#fff2c8")), Lit(ref _sh[174], _ln[174], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D)))))), Call(ball_14, V.Undef, x_2577, ((V)(93D)), ((V)((zb_2556 + 4D))), ((V)(1.6)), ((V)("#ffe9a0")), Call(em_25, V.Undef, Lit(ref _sh[175], _ln[175], ((V)(3D))))), Call(slab_15, V.Undef, x_2577, ((V)(56D)), ((V)((zb_2556 + 0.3))), ((V)(30D)), ((V)(24D)), ((V)(1D)), ((V)("#3a2a22")), Call(wd_34, V.Undef, Lit(ref _sh[176], _ln[176], ((V)(0.6))))), Call(slab_15, V.Undef, x_2577, ((V)(58D)), ((V)((zb_2556 + 1D))), ((V)(26D)), ((V)(20D)), ((V)(0.4)), ((V)("#9fb58c")), Call(pt_37, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(0.4))))));
}
return default;
}, 1, "", true));
return o_2555;
return default;
}, 1, "build", true), Fn((V _arrowThis2608, int _argc2601, V c_2607, V _a2604, V _a2605, V _a2606, V[] _rest2602) => {
MC[] _mc2631 = _mc;
IC[] _ic2615 = _ic;
V p_2609 = default;
V open_2610 = default;
V frame_2611 = default;
V mold_2612 = default;
V key_2613 = default;
V f_2614 = default;
p_2609 = GetC(c_2607, "p", ref _ic2615[101]);
open_2610 = InvokeC(InvokeC(bays_2543, "map", ref _mc2631[151], Fn((V _arrowThis2629, int _argc2616, V _a2618, V _a2619, V _a2620, V _a2621, V[] _rest2617) => {
double bot_2630 = 0;
V x_2624 = default;
V hw_2626 = default;
V t_2628 = default;
{ V _t2622 = ListOf(_a2618);
{ V _t2623 = GetIdx(_t2622, 0D);
x_2624 = _t2623; }
{ V _t2625 = GetIdx(_t2622, 1D);
hw_2626 = _t2625; }
{ V _t2627 = GetIdx(_t2622, 2D);
t_2628 = _t2627; }
}
bot_2630 = (SEqS(t_2628, "n") ? 9D : 9D);
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_2624) - ToNum(hw_2626))).S(" ").N((H_2539 - bot_2630)).S("V").N((H_2539 - SPR_2545)).S("A").V(hw_2626).S(" ").V(hw_2626).S(" 0 0 1 ").V(Add(x_2624, hw_2626)).S(" ").N((H_2539 - SPR_2545)).S("V").N((H_2539 - bot_2630)).S("Z").End()));
return default;
}, 1, "", true)), "join", ref _mc2631[152], ((V)("")));
frame_2611 = ((V)(JsStrBuf.Begin().S("M").N(((-W_2538) / 2D)).S(" 0H").N((W_2538 / 2D)).S("V").N(H_2539).S("H").N(((-W_2538) / 2D)).S("Z").V(open_2610).End()));
mold_2612 = InvokeC(InvokeC(bays_2543, "map", ref _mc2631[153], Fn((V _arrowThis2643, int _argc2632, V _a2634, V _a2635, V _a2636, V _a2637, V[] _rest2633) => {
V x_2640 = default;
V hw_2642 = default;
{ V _t2638 = ListOf(_a2634);
{ V _t2639 = GetIdx(_t2638, 0D);
x_2640 = _t2639; }
{ V _t2641 = GetIdx(_t2638, 1D);
hw_2642 = _t2641; }
}
return ((V)(JsStrBuf.Begin().S("M").N(((ToNum(x_2640) - ToNum(hw_2642)) - 1.6)).S(" ").N((H_2539 - 9D)).S("V").N((H_2539 - SPR_2545)).S("A").V(Add(hw_2642, ((V)(1.6)))).S(" ").V(Add(hw_2642, ((V)(1.6)))).S(" 0 0 1 ").V(Add(Add(x_2640, hw_2642), ((V)(1.6)))).S(" ").N((H_2539 - SPR_2545)).S("V").N((H_2539 - 9D)).End()));
}, 1, "", true)), "join", ref _mc2631[154], ((V)("")));
key_2613 = InvokeC(InvokeC(bays_2543, "map", ref _mc2631[155], Fn((V _arrowThis2655, int _argc2644, V _a2646, V _a2647, V _a2648, V _a2649, V[] _rest2645) => {
V x_2652 = default;
V hw_2654 = default;
{ V _t2650 = ListOf(_a2646);
{ V _t2651 = GetIdx(_t2650, 0D);
x_2652 = _t2651; }
{ V _t2653 = GetIdx(_t2650, 1D);
hw_2654 = _t2653; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(x_2652) - 3D)).S(" ").V(Call(f1_23, V.Undef, ((V)((((H_2539 - SPR_2545) - ToNum(hw_2654)) - 3.5))))).S("H").V(Add(x_2652, ((V)(3D)))).S("L").V(Add(x_2652, ((V)(2D)))).S(" ").V(Call(f1_23, V.Undef, ((V)((((H_2539 - SPR_2545) - ToNum(hw_2654)) + 3D))))).S("H").N((ToNum(x_2652) - 2D)).S("Z\" fill=\"#f6f0e4\" stroke=\"#c9bfae\" stroke-width=\"0.4\"/>").End()));
}, 1, "", true)), "join", ref _mc2631[156], ((V)("")));
f_2614 = ((V)(JsStrBuf.Begin().S("<defs><clipPath id=\"abcl\"><path transform=\"").V(Call(plane_44, V.Undef, p_2609, ((V)((ZF_2544 + 0.2))), ((V)(H_2539)), ((V)(0D)))).S("\" d=\"").V(open_2610).S("\"/></clipPath></defs><g clip-path=\"url(#abcl)\"><g transform=\"").V(Call(plane_44, V.Undef, p_2609, ((V)((ZF_2544 - 4D))), ((V)(H_2539)), ((V)(0D)))).S("\"><path d=\"").V(frame_2611).S("\" fill=\"#c9bfae\" fill-rule=\"evenodd\"/></g></g><g transform=\"").V(Call(plane_44, V.Undef, p_2609, ((V)((ZF_2544 + 0.2))), ((V)(H_2539)), ((V)(0D)))).S("\"><path d=\"").V(frame_2611).S("\" fill=\"").V(PNT_2541).S("\" fill-rule=\"evenodd\" stroke=\"#a89c88\" stroke-width=\"0.8\"/><path d=\"").V(frame_2611).S("\" fill=\"url(#p3glass)\" fill-rule=\"evenodd\" opacity=\"0.35\"/><path d=\"").V(mold_2612).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.9\" opacity=\"0.8\"/><path d=\"").V(mold_2612).S("\" fill=\"none\" stroke=\"#b9ad98\" stroke-width=\"0.4\" transform=\"translate(0.9 0.9)\"/>").V(key_2613).S("</g>").End()));
return Lit(ref _sh[178], _ln[178], PATS_60, f_2614);
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic527[102]);
SetC(N_24, "vault", Fn((V _arrowThis2663, int _argc2656, V S_2662, V _a2659, V _a2660, V _a2661, V[] _rest2657) => {
double W_2664 = 0;
double H_2665 = 0;
double DD_2666 = 0;
V FR_2667 = default;
V ys_2668 = default;
double ZF_2669 = 0;
V STEEL_2670 = default;
W_2664 = 112D;
H_2665 = 160D;
DD_2666 = 36D;
FR_2667 = ((V)("#2b2622"));
ys_2668 = Arr(((V)(10D)), ((V)(42D)), ((V)(74D)), ((V)(106D)), ((V)(138D)));
ZF_2669 = (DD_2666 / 2D);
STEEL_2670 = Arr(((V)("#aab3bb")), ((V)("#7d858e")), ((V)("#d4a548")), ((V)("#9a3a3a")), ((V)("#3f6aa8")), ((V)("#c9ced3")), ((V)("#5a5e66")), ((V)("#b07a2a")));
return Lit(ref _sh[202], _ln[202], ((V)((W_2664 + 6D))), ((V)((DD_2666 + 6D))), Fn((V _arrowThis2677, int _argc2671, V _a2673, V _a2674, V _a2675, V _a2676, V[] _rest2672) => {
return Lit(ref _sh[180], _ln[180], ((V)(80D)), ((V)(70D)), ((V)("url(#gWarm)")));
}, 0, "glow", true), Fn((V _arrowThis2685, int _argc2678, V P_2684, V _a2681, V _a2682, V _a2683, V[] _rest2679) => {
MC[] _mc2688 = _mc;
V R_2686 = default;
V o_2687 = default;
R_2686 = Call(rng_40, V.Undef, ((V)("vault")));
o_2687 = Arr();
InvokeC(o_2687, "push", ref _mc2688[157], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((((-DD_2666) / 2D) + 1D))), ((V)((W_2664 - 2D))), ((V)(H_2665)), ((V)(2D)), ((V)("#1a1820")), Call(fb_36, V.Undef, Lit(ref _sh[181], _ln[181], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_2664)), ((V)(6D)), ((V)(DD_2666)), FR_2667, Call(mt_33, V.Undef, Lit(ref _sh[182], _ln[182], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_2665 - 4D))), ((V)(0D)), ((V)(W_2664)), ((V)(6D)), ((V)(DD_2666)), FR_2667, Call(mt_33, V.Undef, Lit(ref _sh[183], _ln[183], ((V)(1D))))));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc2688[159], Fn((V _arrowThis2700, int _argc2689, V _a2691, V _a2692, V _a2693, V _a2694, V[] _rest2690) => {
MC[] _mc2701 = _mc;
V a_2697 = default;
V b_2699 = default;
{ V _t2695 = ListOf(_a2691);
{ V _t2696 = GetIdx(_t2695, 0D);
a_2697 = _t2696; }
{ V _t2698 = GetIdx(_t2695, 1D);
b_2699 = _t2698; }
}
return PushC(o_2687, ref _mc2701[158], Call(box_12, V.Undef, ((V)((ToNum(a_2697) * ((W_2664 / 2D) - 1.8)))), ((V)(6D)), ((V)((ToNum(b_2699) * ((DD_2666 / 2D) - 1.8)))), ((V)(3.6)), ((V)((H_2665 - 10D))), ((V)(3.6)), FR_2667, Call(mt_33, V.Undef, Lit(ref _sh[184], _ln[184], ((V)(0.6))))));
}, 1, "", true));
InvokeC(InvokeC(ys_2668, "slice", ref _mc2688[161], ((V)(1D))), "forEach", ref _mc2688[162], Fn((V _arrowThis2709, int _argc2702, V y_2708, V _a2705, V _a2706, V _a2707, V[] _rest2703) => {
MC[] _mc2710 = _mc;
return InvokeC(o_2687, "push", ref _mc2710[160], Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(y_2708) - 1.2))), ((V)((-1D))), ((V)((W_2664 - 6D))), ((V)(1.2)), ((V)((DD_2666 - 6D))), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[185], _ln[185], ((V)(0.4)), ((V)(0.4))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(y_2708) - 2.1))), ((V)((ZF_2669 - 5D))), ((V)((W_2664 - 8D))), ((V)(0.8)), ((V)(0.8)), ((V)("#fff1c8")), Call(em_25, V.Undef, Lit(ref _sh[186], _ln[186], ((V)(0.3))))));
}, 1, "", true));
InvokeC(ys_2668, "forEach", ref _mc2688[165], Fn((V _arrowThis2719, int _argc2711, V y_2717, V j_2718, V _a2715, V _a2716, V[] _rest2712) => {
MC[] _mc2722 = _mc;
double x_2720 = 0;
double z_2721 = 0;
if (SEqN(j_2718, 4D)) {
return default;
}
x_2720 = (((-W_2664) / 2D) + 6D);
z_2721 = (-4D);
InvokeC(o_2687, "push", ref _mc2722[163], Call(box_12, V.Undef, ((V)((((-W_2664) / 2D) + 26D))), y_2717, ((V)((z_2721 + 2D))), ((V)(12D)), ((V)(2D)), ((V)(6D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[187], _ln[187], ((V)(0.6))))), Call(slab_15, V.Undef, ((V)((((-W_2664) / 2D) + 26D))), Add(y_2717, ((V)(2D))), ((V)((z_2721 + 2D))), ((V)(15D)), ((V)(21D)), ((V)(1.6)), GetIdx(STEEL_2670, ((ToNum(j_2718) * 3D) % 8D)), Call(mt_33, V.Undef, Lit(ref _sh[188], _ln[188], ((V)(0.8)), ((V)(1D))))), Call(disc_18, V.Undef, ((V)(((((-W_2664) / 2D) + 26D) + (NumTruthy((ToNum(j_2718) % 2D)) ? 3D : (-3D))))), Add(y_2717, ((V)(14D))), ((V)((z_2721 + 2.9))), ((V)(3.6)), ((V)(0.3)), GetK(Arr(((V)("#ffd66b")), ((V)("#e8fdff")), ((V)("#ff9d4a")), ((V)("#a6f06a"))), j_2718), Lit(ref _sh[189], _ln[189], ((V)(1D)), ((V)(14D)))), Call(box_12, V.Undef, ((V)((((-W_2664) / 2D) + 26D))), Add(y_2717, ((V)(5D))), ((V)((z_2721 + 2.95))), ((V)(11D)), ((V)(1.6)), ((V)(0.3)), ((V)("#14151a")), Lit(ref _sh[190], _ln[190], ((V)(0.2)), ((V)(1D)))));
x_2720 = (((-W_2664) / 2D) + 36D);
while ((x_2720 < ((W_2664 / 2D) - 6D))) {
double w_2723 = 0;
V col_2724 = default;
w_2723 = (1.5 + (ToNum(Call(R_2686, V.Undef)) * 0.5));
col_2724 = GetIdx(STEEL_2670, System.Math.Floor((ToNum(Call(R_2686, V.Undef)) * 8D)));
InvokeC(o_2687, "push", ref _mc2722[164], Call(box_12, V.Undef, ((V)((x_2720 + (w_2723 / 2D)))), y_2717, ((V)(z_2721)), ((V)(w_2723)), ((V)(19D)), ((V)(13.5)), col_2724, Call(mt_33, V.Undef, Lit(ref _sh[191], _ln[191], ((V)(0.3)), ((V)(1D))))), Call(box_12, V.Undef, ((V)((x_2720 + (w_2723 / 2D)))), Add(y_2717, ((V)(14D))), ((V)((z_2721 + 6.9))), ((V)((w_2723 * 0.7))), ((V)(2.6)), ((V)(0.3)), ((V)((LtN(Call(R_2686, V.Undef), 0.5) ? "#ffffff" : "#14151a"))), Lit(ref _sh[192], _ln[192], ((V)(0D)), ((V)(1D)))));
x_2720 = (x_2720 + (w_2723 + 0.25));
}
return default;
}, 2, "", true));
InvokeC(ys_2668, "forEach", ref _mc2688[167], Fn((V _arrowThis2732, int _argc2725, V y_2731, V _a2728, V _a2729, V _a2730, V[] _rest2726) => {
MC[] _mc2733 = _mc;
return InvokeC(o_2687, "push", ref _mc2733[166], Call(cyl_13, V.Undef, ((V)((-20D))), Add(y_2731, ((V)(26.6))), ((V)((-6D))), ((V)(1.8)), ((V)(0.8)), ((V)("#fff6dc")), Call(em_25, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(10D))))), Call(cyl_13, V.Undef, ((V)(20D)), Add(y_2731, ((V)(26.6))), ((V)((-6D))), ((V)(1.8)), ((V)(0.8)), ((V)("#fff6dc")), Call(em_25, V.Undef, Lit(ref _sh[194], _ln[194], ((V)(10D))))));
}, 1, "", true));
InvokeC(o_2687, "push", ref _mc2688[168], Call(slab_15, V.Undef, ((V)(((-W_2664) / 4D))), ((V)(6D)), ((V)((ZF_2669 - 0.4))), ((V)(((W_2664 / 2D) - 2D))), ((V)((H_2665 - 10D))), ((V)(0.8)), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[195], _ln[195], ((V)(0.6)), ((V)(0.14))))), Call(slab_15, V.Undef, ((V)((W_2664 / 4D))), ((V)(6D)), ((V)((ZF_2669 - 0.4))), ((V)(((W_2664 / 2D) - 2D))), ((V)((H_2665 - 10D))), ((V)(0.8)), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[196], _ln[196], ((V)(0.6)), ((V)(0.14))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2688[170], Fn((V _arrowThis2741, int _argc2734, V sg_2740, V _a2737, V _a2738, V _a2739, V[] _rest2735) => {
MC[] _mc2742 = _mc;
return InvokeC(o_2687, "push", ref _mc2742[169], Call(box_12, V.Undef, ((V)((ToNum(sg_2740) * 0.9))), ((V)(6D)), ((V)((ZF_2669 + 0.2))), ((V)(1.8)), ((V)((H_2665 - 10D))), ((V)(1.8)), FR_2667, Call(mt_33, V.Undef, Lit(ref _sh[197], _ln[197], ((V)(0.4))))), Call(cyl_13, V.Undef, ((V)((ToNum(sg_2740) * 4D))), ((V)(50D)), ((V)((ZF_2669 + 2.2))), ((V)(0.7)), ((V)(60D)), ((V)("#d4a548")), Call(mt_33, V.Undef, Lit(ref _sh[198], _ln[198], ((V)(8D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)((ToNum(sg_2740) * 4D))), ((V)(50D)), ((V)((ZF_2669 + 0.6))), ((V)(1.2)), ((V)(1.2)), ((V)(2.2)), ((V)("#d4a548")), Call(mt_33, V.Undef, Lit(ref _sh[199], _ln[199], ((V)(0.3))))), Call(box_12, V.Undef, ((V)((ToNum(sg_2740) * 4D))), ((V)(109D)), ((V)((ZF_2669 + 0.6))), ((V)(1.2)), ((V)(1.2)), ((V)(2.2)), ((V)("#d4a548")), Call(mt_33, V.Undef, Lit(ref _sh[200], _ln[200], ((V)(0.3))))));
}, 1, "", true));
return o_2687;
return default;
}, 1, "build", true), Fn((V _arrowThis2750, int _argc2743, V c_2749, V _a2746, V _a2747, V _a2748, V[] _rest2744) => {
MC[] _mc2768 = _mc;
IC[] _ic2756 = _ic;
V p_2751 = default;
double w_2752 = 0;
double h_2753 = 0;
V cl_2754 = default;
JsStrBuf f_2755 = null;
p_2751 = GetC(c_2749, "p", ref _ic2756[103]);
w_2752 = ((W_2664 / 2D) - 2D);
h_2753 = (H_2665 - 10D);
cl_2754 = Call(clipR_62, V.Undef, ((V)(w_2752)), ((V)(h_2753)), ((V)(0.6)));
f_2755 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2768[171], Fn((V _arrowThis2765, int _argc2757, V sg_2763, V i_2764, V _a2761, V _a2762, V[] _rest2758) => {
IC[] _ic2767 = _ic;
V cl2_2766 = default;
cl2_2766 = Call(clipR_62, V.Undef, ((V)(w_2752)), ((V)(h_2753)), ((V)(0.6)));
f_2755.S("<g transform=\"").V(Call(plane_44, V.Undef, p_2751, ((V)((ZF_2669 + 0.1))), ((V)((H_2665 - 4D))), ((V)((LtN(sg_2763, 0D) ? (((-W_2664) / 2D) + 1D) : 1D))))).S("\"><defs>").V(GetC(cl2_2766, "d", ref _ic2767[104])).S("</defs><g clip-path=\"url(#").V(GetC(cl2_2766, "id", ref _ic2767[105])).S(")\"><rect x=\"-40\" y=\"0\" width=\"").N((w_2752 + 80D)).S("\" height=\"").N(h_2753).S("\" fill=\"url(#p3glass)\" opacity=\"0.8\">").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)("-30 0;30 0;-30 0")), ((V)(9D)), ((V)(((-ToNum(i_2764)) * 3D))))).S("</rect><path d=\"M2 2V").N((h_2753 - 2D)).S("\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.45\"/></g></g>");
return default;
}, 2, "", true));
return Lit(ref _sh[201], _ln[201], PATS_60, ((V)(f_2755.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic527[106]);
SetC(N_24, "awardSet", Fn((V _arrowThis2776, int _argc2769, V S_2775, V _a2772, V _a2773, V _a2774, V[] _rest2770) => {
V G_2777 = default;
V gm_2778 = default;
G_2777 = ((V)("#e8b830"));
gm_2778 = Fn((V _arrowThis2786, int _argc2779, V o_2785, V _a2782, V _a2783, V _a2784, V[] _rest2780) => {
return Call(mt_33, V.Undef, Object_assign(Lit(ref _sh[203], _ln[203], ((V)(1D))), (o_2785 is var _t2787 && Truthy(_t2787) ? _t2787 : NewObj(0).V)));
}, 1, "", true);
return Lit(ref _sh[225], _ln[225], ((V)(56D)), ((V)(36D)), ((V)(1D)), Fn((V _arrowThis2795, int _argc2788, V P_2794, V _a2791, V _a2792, V _a2793, V[] _rest2789) => {
MC[] _mc2797 = _mc;
V o_2796 = default;
o_2796 = Arr();
PushC(o_2796, ref _mc2797[172], Call(cyl_13, V.Undef, ((V)(8D)), ((V)(0D)), ((V)(4D)), ((V)(15D)), ((V)(1.2)), ((V)("#c9ced3")), Call(mt_33, V.Undef, Lit(ref _sh[204], _ln[204], ((V)(9D)), ((V)(24D)), ((V)(1D))))));
InvokeC(o_2796, "push", ref _mc2797[173], Call(box_12, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((-2D))), ((V)(16D)), ((V)(6D)), ((V)(14D)), ((V)("#16161a")), Call(cer_35, V.Undef, Lit(ref _sh[205], _ln[205], ((V)(1D))))), Call(box_12, V.Undef, ((V)((-14D))), ((V)(6D)), ((V)((-2D))), ((V)(12D)), ((V)(3D)), ((V)(10D)), ((V)("#22222a")), Call(cer_35, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(0.8))))), Call(slab_15, V.Undef, ((V)((-14D))), ((V)(1.4)), ((V)(5.3)), ((V)(9D)), ((V)(3.2)), ((V)(0.4)), G_2777, Call(gm_2778, V.Undef, Lit(ref _sh[207], _ln[207], ((V)(0.3))))));
InvokeC(o_2796, "push", ref _mc2797[174], Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(9D)), ((V)((-2D))), ((V)(2.8)), ((V)(1.4)), G_2777, Call(gm_2778, V.Undef, Lit(ref _sh[208], _ln[208], ((V)(12D))))), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(10.4)), ((V)((-2D))), ((V)(2.4)), ((V)(14D)), G_2777, Call(gm_2778, V.Undef, Lit(ref _sh[209], _ln[209], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.15))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.85))))))), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(24.4)), ((V)((-2D))), ((V)(2.1)), ((V)(6D)), G_2777, Call(gm_2778, V.Undef, Lit(ref _sh[210], _ln[210], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.9))))))), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(30.2)), ((V)((-2D))), ((V)(2.1)), G_2777, Call(gm_2778, V.Undef, Lit(ref _sh[211], _ln[211], ((V)(6D)), ((V)(12D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2797[176], Fn((V _arrowThis2805, int _argc2798, V sg_2804, V _a2801, V _a2802, V _a2803, V[] _rest2799) => {
MC[] _mc2806 = _mc;
return InvokeC(o_2796, "push", ref _mc2806[175], Call(cyl_13, V.Undef, ((V)(((-14D) + (ToNum(sg_2804) * 2.6)))), ((V)(27D)), ((V)((-2D))), ((V)(0.75)), ((V)(9D)), G_2777, Call(gm_2778, V.Undef, Lit(ref _sh[212], _ln[212], ((V)(6D))))), Call(ball_14, V.Undef, ((V)(((-14D) + (ToNum(sg_2804) * 2.6)))), ((V)(35.6)), ((V)((-2D))), ((V)(0.9)), G_2777, Call(gm_2778, V.Undef, Lit(ref _sh[213], _ln[213], ((V)(3D))))));
}, 1, "", true));
InvokeSpread(o_2796, "push", new ArrBuilder().Add(Call(disc_18, V.Undef, ((V)((-14D))), ((V)(41D)), ((V)((-2.6))), ((V)(5.4)), ((V)(1.4)), G_2777, Call(gm_2778, V.Undef, Lit(ref _sh[214], _ln[214], ((V)(18D)))))).Spread(Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis2814, int _argc2807, V i_2813, V _a2810, V _a2811, V _a2812, V[] _rest2808) => {
double a_2815 = 0;
a_2815 = ((((ToNum(i_2813) * 2D) * PI_30) / 5D) - (PI_30 / 2D));
return Call(disc_18, V.Undef, ((V)(((-14D) + (FdLibm.Cos(a_2815) * 3D)))), ((V)((41D + (FdLibm.Sin(a_2815) * 3D)))), ((V)((-1.15))), ((V)(1.1)), ((V)(0.2)), ((V)("#7a5414")), Lit(ref _sh[215], _ln[215], ((V)(8D)), ((V)(1D))));
return default;
}, 1, "", true))).Add(Call(disc_18, V.Undef, ((V)((-14D))), ((V)(41D)), ((V)((-1.1))), ((V)(1D)), ((V)(0.3)), ((V)("#fff1b0")), Lit(ref _sh[216], _ln[216], ((V)(8D)), ((V)(1D))))).V);
InvokeC(o_2796, "push", ref _mc2797[177], Call(cyl_13, V.Undef, ((V)(10D)), ((V)(1.2)), ((V)(0D)), ((V)(6.2)), ((V)(15D)), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[217], _ln[217], ((V)(8D)), ((V)(0.34)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))), Arr(((V)(13D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(15D)), ((V)(0D)), ((V)(0.32))))))), Call(cyl_13, V.Undef, ((V)(10D)), ((V)(1.6)), ((V)(0D)), ((V)(5.4)), ((V)(9.4)), ((V)("#c27a2a")), Lit(ref _sh[218], _ln[218], ((V)(8D)), ((V)(0.75)))), Call(cyl_13, V.Undef, ((V)(10D)), ((V)(16.2)), ((V)(0D)), ((V)(1.9)), ((V)(3.6)), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[219], _ln[219], ((V)(8D)), ((V)(0.45))))), Call(ball_14, V.Undef, ((V)(10D)), ((V)(19.6)), ((V)(0D)), ((V)(2.6)), ((V)("#e8f6ff")), Call(cer_35, V.Undef, Lit(ref _sh[220], _ln[220], ((V)(8D)), ((V)(3D)), ((V)(1.25)), ((V)(0.65))))));
InvokeC(Arr(Arr(((V)(2D)), ((V)(9D))), Arr(((V)(18D)), ((V)(8D)))), "forEach", ref _mc2797[179], Fn((V _arrowThis2827, int _argc2816, V _a2818, V _a2819, V _a2820, V _a2821, V[] _rest2817) => {
MC[] _mc2828 = _mc;
V x_2824 = default;
V z_2826 = default;
{ V _t2822 = ListOf(_a2818);
{ V _t2823 = GetIdx(_t2822, 0D);
x_2824 = _t2823; }
{ V _t2825 = GetIdx(_t2822, 1D);
z_2826 = _t2825; }
}
return InvokeC(o_2796, "push", ref _mc2828[178], Call(cyl_13, V.Undef, x_2824, ((V)(1.2)), z_2826, ((V)(3D)), ((V)(5.4)), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[221], _ln[221], ((V)(8D)), ((V)(0.35))))), Call(cyl_13, V.Undef, x_2824, ((V)(1.6)), z_2826, ((V)(2.6)), ((V)(1.8)), ((V)("#c27a2a")), Lit(ref _sh[222], _ln[222], ((V)(8D)), ((V)(0.8)))), Call(box_12, V.Undef, Add(x_2824, ((V)(0.6))), ((V)(3.4)), ((V)((ToNum(z_2826) - 0.4))), ((V)(1.6)), ((V)(1.4)), ((V)(1.6)), ((V)("#eaf6ff")), Call(cer_35, V.Undef, Lit(ref _sh[223], _ln[223], ((V)(0.6)), ((V)(0.3))))));
}, 1, "", true));
return o_2796;
return default;
}, 1, "build", true), Fn((V _arrowThis2836, int _argc2829, V c_2835, V _a2832, V _a2833, V _a2834, V[] _rest2830) => {
MC[] _mc2858 = _mc;
IC[] _ic2840 = _ic;
V p_2837 = default;
V k_2838 = default;
JsStrBuf f_2839 = null;
p_2837 = GetC(c_2835, "p", ref _ic2840[107]);
k_2838 = GetC(c_2835, "k", ref _ic2840[108]);
f_2839 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(10D)), ((V)(6D)), ((V)(6.1))), Arr(((V)(10D)), ((V)(10D)), ((V)(6.1)))), "forEach", ref _mc2858[180], Fn((V _arrowThis2855, int _argc2841, V _a2843, V i_2847, V _a2845, V _a2846, V[] _rest2842) => {
V a_2856 = default;
V b_2857 = default;
V x_2850 = default;
V y_2852 = default;
V z_2854 = default;
{ V _t2848 = ListOf(_a2843);
{ V _t2849 = GetIdx(_t2848, 0D);
x_2850 = _t2849; }
{ V _t2851 = GetIdx(_t2848, 1D);
y_2852 = _t2851; }
{ V _t2853 = GetIdx(_t2848, 2D);
z_2854 = _t2853; }
}
a_2856 = Call(p_2837, V.Undef, ((V)((ToNum(x_2850) - 2D))), y_2852, z_2854);
b_2857 = Call(p_2837, V.Undef, ((V)((ToNum(x_2850) - 2D))), Add(y_2852, ((V)(7D))), z_2854);
f_2839.S("<path d=\"M").V(Call(P2_42, V.Undef, a_2856)).S("L").V(Call(P2_42, V.Undef, b_2857)).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_2838)))))).S("\" opacity=\"0.7\"/>");
return default;
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-14D))), ((V)(44D)), ((V)(0D))), Arr(((V)((-16D))), ((V)(28D)), ((V)(1D))), Arr(((V)(10D)), ((V)(21D)), ((V)(2D)))), "forEach", ref _mc2858[181], Fn((V _arrowThis2871, int _argc2859, V _a2861, V i_2865, V _a2863, V _a2864, V[] _rest2860) => {
V q_2872 = default;
V x_2868 = default;
V y_2870 = default;
{ V _t2866 = ListOf(_a2861);
{ V _t2867 = GetIdx(_t2866, 0D);
x_2868 = _t2867; }
{ V _t2869 = GetIdx(_t2866, 1D);
y_2870 = _t2869; }
}
q_2872 = Call(p_2837, V.Undef, x_2868, y_2870, ((V)(2D)));
f_2839.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_2872)).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(k_2838) * 0.7))))).S(")\"><path d=\"M0 -4L1 -1L4 0L1 1L0 4L-1 1L-4 0L-1 -1Z\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(2.2)), ((V)(((-ToNum(i_2865)) * 0.7))))).S("</path></g>");
return default;
}, 2, "", true));
return Lit(ref _sh[224], _ln[224], ((V)(f_2839.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic527[109]);
SetC(N_24, "shearChair", Fn((V _arrowThis2880, int _argc2873, V S_2879, V _a2876, V _a2877, V _a2878, V[] _rest2874) => {
V WAL_2881 = default;
V SHE_2882 = default;
V nv_2883 = default;
V F0_2884 = default;
V F1_2885 = default;
V add_2886 = default;
V B0_2887 = default;
V B1_2888 = default;
V side_2889 = default;
WAL_2881 = ((V)("#5b3820"));
SHE_2882 = ((V)("#efe6d6"));
nv_2883 = Arr(((V)(0.958)), ((V)(0.29)));
F0_2884 = Arr(((V)((-22D))), ((V)(30D)));
F1_2885 = Arr(((V)((-36D))), ((V)(76D)));
add_2886 = FnTup((V _arrowThis2899, int _argc2890, V a_2896, V b_2897, V k_2898, V _a2895, V[] _rest2891) => {
return new Tup(Add(GetI(a_2896, 0), ((V)((ToNum(GetI(b_2897, 0)) * ToNum(k_2898))))), Add(GetI(a_2896, 1), ((V)((ToNum(GetI(b_2897, 1)) * ToNum(k_2898))))));
}, 3, "", true);
B0_2887 = Call(add_2886, V.Undef, F0_2884, nv_2883, ((V)((-9D))));
B1_2888 = Call(add_2886, V.Undef, F1_2885, nv_2883, ((V)((-9D))));
side_2889 = Fn((V _arrowThis2907, int _argc2900, V sg_2906, V _a2903, V _a2904, V _a2905, V[] _rest2901) => {
double x0_2908 = 0;
double x1_2909 = 0;
double a_2910 = 0;
double b_2911 = 0;
x0_2908 = (ToNum(sg_2906) * 34D);
x1_2909 = (ToNum(sg_2906) * 39D);
a_2910 = Min(x0_2908, x1_2909);
b_2911 = Max(x0_2908, x1_2909);
return Arr(Call(prism_19, V.Undef, ((V)(a_2910)), ((V)(b_2911)), Arr(Arr(((V)((-34D))), ((V)(0D))), Arr(((V)(36D)), ((V)(0D))), Arr(((V)(38D)), ((V)(4D))), Arr(((V)((-36D))), ((V)(4D)))), WAL_2881, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)(a_2910)), ((V)(b_2911)), Arr(Arr(((V)(22D)), ((V)(4D))), Arr(((V)(30D)), ((V)(4D))), Arr(((V)(27D)), ((V)(31D))), Arr(((V)(19D)), ((V)(31D)))), WAL_2881, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)(a_2910)), ((V)(b_2911)), Arr(Arr(((V)((-31D))), ((V)(4D))), Arr(((V)((-23D))), ((V)(4D))), Arr(((V)((-19D))), ((V)(31D))), Arr(((V)((-27D))), ((V)(31D)))), WAL_2881, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)((a_2910 - 0.5))), ((V)((b_2911 + 0.5))), Arr(Arr(((V)((-30D))), ((V)(31D))), Arr(((V)(34D)), ((V)(33D))), Arr(((V)(36D)), ((V)(37D))), Arr(((V)(34D)), ((V)(39D))), Arr(((V)((-31D))), ((V)(37D)))), Call(shade_21, V.Undef, WAL_2881, ((V)(1.08))), Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)(a_2910)), ((V)(b_2911)), Arr(Call(add_2886, V.Undef, B0_2887, nv_2883, ((V)((-3.4)))), Call(add_2886, V.Undef, B1_2888, nv_2883, ((V)((-3.4)))), Call(add_2886, V.Undef, B1_2888, nv_2883, ((V)(0.6))), Call(add_2886, V.Undef, B0_2887, nv_2883, ((V)(0.6)))), WAL_2881, Call(wd_34, V.Undef)));
return default;
}, 1, "", true);
return Lit(ref _sh[233], _ln[233], ((V)(84D)), ((V)(92D)), ((V)("sit")), Arr(Lit(ref _sh[226], _ln[226], ((V)(0D)), ((V)(4D)), ((V)(34D)))), Fn((V _arrowThis2919, int _argc2912, V P_2918, V _a2915, V _a2916, V _a2917, V[] _rest2913) => {
return Arr();
}, 1, "build", true), Arr(Lit(ref _sh[227], _ln[227], ((V)(1D)), Fn((V _arrowThis2927, int _argc2920, V P_2926, V _a2923, V _a2924, V _a2925, V[] _rest2921) => {
return Call(side_2889, V.Undef, ((V)((-1D))));
}, 1, "build", true)), Lit(ref _sh[230], _ln[230], ((V)(1D)), Fn((V _arrowThis2935, int _argc2928, V P_2934, V _a2931, V _a2932, V _a2933, V[] _rest2929) => {
return Arr(Call(prism_19, V.Undef, ((V)((-34D))), ((V)(34D)), Arr(Arr(((V)((-28D))), ((V)(14D))), Arr(((V)(32D)), ((V)(18D))), Arr(((V)(32D)), ((V)(22D))), Arr(((V)((-28D))), ((V)(18D)))), WAL_2881, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)((-35D))), ((V)(35D)), Arr(Call(add_2886, V.Undef, B0_2887, nv_2883, ((V)((-3D)))), Call(add_2886, V.Undef, B1_2888, nv_2883, ((V)((-3D)))), B1_2888, B0_2887), WAL_2881, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)((-33D))), ((V)(33D)), Arr(Arr(((V)((-26D))), ((V)(18D))), Arr(((V)(31D)), ((V)(22D))), Arr(((V)(33D)), ((V)(30D))), Arr(((V)(30D)), ((V)(33.5))), Arr(((V)((-26D))), ((V)(30D)))), SHE_2882, Call(fb_36, V.Undef)), Call(solid_11, V.Undef, Call(fb_36, V.Undef, Lit(ref _sh[228], _ln[228], ((V)("x")), ((V)("el")), Arr(((V)(30.5)), ((V)(28D))), ((V)(4.2)), ((V)(4.8)), ((V)(14D)), Arr(Arr(((V)((-33D))), ((V)(0D)), ((V)(0.8))), Arr(((V)((-31D))), ((V)(0D)), ((V)(1D))), Arr(((V)(31D)), ((V)(0D)), ((V)(1D))), Arr(((V)(33D)), ((V)(0D)), ((V)(0.8)))), Call(mix_22, V.Undef, SHE_2882, ((V)("#ffffff")), ((V)(0.15)))))), Call(prism_19, V.Undef, ((V)((-32D))), ((V)(32D)), Arr(F0_2884, F1_2885, B1_2888, B0_2887), SHE_2882, Call(fb_36, V.Undef)), Call(solid_11, V.Undef, Call(fb_36, V.Undef, Lit(ref _sh[229], _ln[229], ((V)("x")), ((V)("el")), Arr(((V)((ToNum(GetI(F1_2885, 0)) - 3D))), ((V)((ToNum(GetI(F1_2885, 1)) - 3D)))), ((V)(6D)), ((V)(5D)), ((V)(14D)), Arr(Arr(((V)((-32D))), ((V)(0D)), ((V)(0.8))), Arr(((V)((-30D))), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(1D))), Arr(((V)(32D)), ((V)(0D)), ((V)(0.8)))), Call(mix_22, V.Undef, SHE_2882, ((V)("#ffffff")), ((V)(0.12)))))));
}, 1, "build", true), Fn((V _arrowThis2944, int _argc2936, V p_2942, V s_2943, V _a2940, V _a2941, V[] _rest2937) => {
return Call(tex_59, V.Undef, s_2943, Arr(Arr(((V)("p3she")), ((V)(1D))), Arr(((V)("p3vel")), ((V)(0.3)))));
}, 2, "wrap", true)), Lit(ref _sh[231], _ln[231], Fn((V _arrowThis2952, int _argc2945, V P_2951, V _a2948, V _a2949, V _a2950, V[] _rest2946) => {
return Call(side_2889, V.Undef, ((V)(1D)));
}, 1, "build", true))), Fn((V _arrowThis2959, int _argc2953, V _a2955, V _a2956, V _a2957, V _a2958, V[] _rest2954) => {
return Lit(ref _sh[232], _ln[232], PATS_60);
}, 0, "fx", true));
return default;
}, 1, "", true), ref _ic527[110]);
apple_75 = FnTup((V _arrowThis2971, int _argc2960, V x_2966, V y_2967, V z_2968, V col_2969, V[] _rest2961) => {
V s_2970 = default;
s_2970 = (_argc2960 > 4 ? _rest2961[0] : V.Undef);
s_2970 = (s_2970 is var _t2972 && Truthy(_t2972) ? _t2972 : ((V)(1D)));
return new Tup(Call(ball_14, V.Undef, x_2966, y_2967, z_2968, ((V)((5.2 * ToNum(s_2970)))), col_2969, Lit(ref _sh[234], _ln[234], ((V)(0.9)), ((V)(6D)), ((V)(14D)))), Call(cyl_13, V.Undef, x_2966, Add(y_2967, ((V)((9D * ToNum(s_2970))))), z_2968, ((V)(0.5)), ((V)((2.6 * ToNum(s_2970)))), ((V)("#5a3a20")), Lit(ref _sh[235], _ln[235], ((V)(4D)))), Call(ball_14, V.Undef, Add(x_2966, ((V)((1.8 * ToNum(s_2970))))), Add(y_2967, ((V)((10.4 * ToNum(s_2970))))), z_2968, ((V)((1.8 * ToNum(s_2970)))), ((V)("#5fa84a")), Lit(ref _sh[236], _ln[236], ((V)(1.5)), ((V)(0.35)), ((V)(3D)), ((V)(8D)))));
return default;
}, 5, "", true);
orange_76 = FnTup((V _arrowThis2983, int _argc2973, V x_2979, V y_2980, V z_2981, V s_2982, V[] _rest2974) => {
s_2982 = (s_2982 is var _t2984 && Truthy(_t2984) ? _t2984 : ((V)(1D)));
return new Tup(Call(ball_14, V.Undef, x_2979, y_2980, z_2981, ((V)((5.4 * ToNum(s_2982)))), ((V)("#f2932c")), Lit(ref _sh[237], _ln[237], ((V)(6D)), ((V)(14D)))), Call(ball_14, V.Undef, x_2979, Add(y_2980, ((V)((10.4 * ToNum(s_2982))))), z_2981, ((V)((0.9 * ToNum(s_2982)))), ((V)("#6a8a3a")), Lit(ref _sh[238], _ln[238], ((V)(3D)), ((V)(6D)))));
return default;
}, 4, "", true);
straw_77 = FnTup((V _arrowThis2995, int _argc2985, V x_2991, V y_2992, V z_2993, V s_2994, V[] _rest2986) => {
s_2994 = (s_2994 is var _t2996 && Truthy(_t2996) ? _t2996 : ((V)(1D)));
return new Tup(Call(ball_14, V.Undef, x_2991, y_2992, z_2993, ((V)((2.4 * ToNum(s_2994)))), ((V)("#d9283b")), Lit(ref _sh[239], _ln[239], ((V)(1.2)), ((V)(4D)), ((V)(10D)))), Call(ball_14, V.Undef, x_2991, Add(y_2992, ((V)((5.2 * ToNum(s_2994))))), z_2993, ((V)((1.9 * ToNum(s_2994)))), ((V)("#4f9a3a")), Lit(ref _sh[240], _ln[240], ((V)(0.35)), ((V)(2D)), ((V)(8D)), ((V)(0D)))));
return default;
}, 4, "", true);
grapes_78 = Fn((V _arrowThis3007, int _argc2997, V x_3003, V y_3004, V z_3005, V col_3006, V[] _rest2998) => {
MC[] _mc3024 = _mc;
V o_3008 = default;
o_3008 = Arr();
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(2.6)), ((V)(0D)), ((V)(1D))), Arr(((V)((-2.6))), ((V)(0D)), ((V)(1D))), Arr(((V)(1.3)), ((V)(2.3)), ((V)(0D))), Arr(((V)((-1.3))), ((V)(2.3)), ((V)(0D))), Arr(((V)(0D)), ((V)(4.4)), ((V)(1D))), Arr(((V)(1.4)), ((V)((-2.2))), ((V)(1D))), Arr(((V)((-1.4))), ((V)((-2.2))), ((V)(0D)))), "forEach", ref _mc3024[183], Fn((V _arrowThis3022, int _argc3009, V _a3011, V _a3012, V _a3013, V _a3014, V[] _rest3010) => {
MC[] _mc3023 = _mc;
V dx_3017 = default;
V dy_3019 = default;
V dz_3021 = default;
{ V _t3015 = ListOf(_a3011);
{ V _t3016 = GetIdx(_t3015, 0D);
dx_3017 = _t3016; }
{ V _t3018 = GetIdx(_t3015, 1D);
dy_3019 = _t3018; }
{ V _t3020 = GetIdx(_t3015, 2D);
dz_3021 = _t3020; }
}
return PushC(o_3008, ref _mc3023[182], Call(ball_14, V.Undef, Add(x_3003, dx_3017), ((V)((ToNum(Add(y_3004, ((V)(6D)))) - ToNum(dy_3019)))), Add(z_3005, ((V)((ToNum(dz_3021) * 1.8)))), ((V)(1.9)), col_3006, Lit(ref _sh[241], _ln[241], ((V)(4D)), ((V)(10D)))));
}, 1, "", true));
PushC(o_3008, ref _mc3024[184], Call(cyl_13, V.Undef, x_3003, Add(y_3004, ((V)(12.4))), z_3005, ((V)(0.4)), ((V)(2.4)), ((V)("#6b4a20")), Lit(ref _sh[242], _ln[242], ((V)(4D)))));
return o_3008;
return default;
}, 4, "", true);
kiwi_79 = FnTup((V _arrowThis3034, int _argc3025, V x_3031, V y_3032, V z_3033, V _a3030, V[] _rest3026) => {
return new Tup(Call(cyl_13, V.Undef, x_3031, y_3032, z_3033, ((V)(3.8)), ((V)(1.6)), ((V)("#8a6a3a")), Lit(ref _sh[243], _ln[243], ((V)(14D)))), Call(cyl_13, V.Undef, x_3031, Add(y_3032, ((V)(1.6))), z_3033, ((V)(3.4)), ((V)(0.3)), ((V)("#8fc23a")), Lit(ref _sh[244], _ln[244], ((V)(14D)))), Call(cyl_13, V.Undef, x_3031, Add(y_3032, ((V)(1.9))), z_3033, ((V)(1.2)), ((V)(0.2)), ((V)("#f4f2d6")), Lit(ref _sh[245], _ln[245], ((V)(10D)), ((V)(1D)))));
}, 3, "", true);
can_80 = FnTup((V _arrowThis3045, int _argc3035, V x_3041, V y_3042, V z_3043, V col_3044, V[] _rest3036) => {
return new Tup(Call(cyl_13, V.Undef, x_3041, y_3042, z_3043, ((V)(2.3)), ((V)(7.6)), col_3044, Call(mt_33, V.Undef, Lit(ref _sh[246], _ln[246], ((V)(14D)), ((V)(1D))))), Call(cyl_13, V.Undef, x_3041, Add(y_3042, ((V)(7.6))), z_3043, ((V)(2D)), ((V)(0.6)), ((V)("#d5dde2")), Call(mt_33, V.Undef, Lit(ref _sh[247], _ln[247], ((V)(12D))))));
}, 4, "", true);
cakeSlice_81 = Fn((V _arrowThis3057, int _argc3046, V x_3052, V y_3053, V z_3054, V c1_3055, V[] _rest3047) => {
V c2_3056 = default;
c2_3056 = (_argc3046 > 4 ? _rest3047[0] : V.Undef);
return new ArrBuilder().Add(Call(prism_19, V.Undef, ((V)((ToNum(x_3052) - 3D))), Add(x_3052, ((V)(3D))), Arr(Arr(((V)((ToNum(z_3054) - 4D))), y_3053), Arr(Add(z_3054, ((V)(4D))), y_3053), Arr(Add(z_3054, ((V)(4D))), Add(y_3053, ((V)(3.4)))), Arr(((V)((ToNum(z_3054) - 4D))), Add(y_3053, ((V)(3.4))))), c1_3055, Call(pt_37, V.Undef))).Add(Call(prism_19, V.Undef, ((V)((ToNum(x_3052) - 3D))), Add(x_3052, ((V)(3D))), Arr(Arr(((V)((ToNum(z_3054) - 4D))), Add(y_3053, ((V)(3.4)))), Arr(Add(z_3054, ((V)(4D))), Add(y_3053, ((V)(3.4)))), Arr(Add(z_3054, ((V)(4D))), Add(y_3053, ((V)(4.4)))), Arr(((V)((ToNum(z_3054) - 4D))), Add(y_3053, ((V)(4.4))))), ((V)("#fff6ea")), Call(pt_37, V.Undef))).Add(Call(prism_19, V.Undef, ((V)((ToNum(x_3052) - 3D))), Add(x_3052, ((V)(3D))), Arr(Arr(((V)((ToNum(z_3054) - 4D))), Add(y_3053, ((V)(4.4)))), Arr(Add(z_3054, ((V)(4D))), Add(y_3053, ((V)(4.4)))), Arr(Add(z_3054, ((V)(4D))), Add(y_3053, ((V)(7.4)))), Arr(((V)((ToNum(z_3054) - 4D))), Add(y_3053, ((V)(7.4))))), c1_3055, Call(pt_37, V.Undef))).Add(Call(prism_19, V.Undef, ((V)((ToNum(x_3052) - 3.2))), Add(x_3052, ((V)(3.2))), Arr(Arr(((V)((ToNum(z_3054) - 4.2))), Add(y_3053, ((V)(7.4)))), Arr(Add(z_3054, ((V)(4.2))), Add(y_3053, ((V)(7.4)))), Arr(Add(z_3054, ((V)(4D))), Add(y_3053, ((V)(8.6)))), Arr(((V)((ToNum(z_3054) - 4D))), Add(y_3053, ((V)(8.6))))), c2_3056, Call(pt_37, V.Undef))).Spread(Call(straw_77, V.Undef, x_3052, Add(y_3053, ((V)(8.6))), z_3054, ((V)(0.55)))).V;
}, 5, "", true);
SetC(RD_8, "FOOD3", Lit(ref _sh[248], _ln[248], apple_75, orange_76, straw_77, grapes_78, kiwi_79, can_80, cakeSlice_81), ref _ic527[111]);
SetC(N_24, "smartConsole", Fn((V _arrowThis3065, int _argc3058, V S_3064, V _a3061, V _a3062, V _a3063, V[] _rest3059) => {
double W_3066 = 0;
double D2_3067 = 0;
double TH_3068 = 0;
V BODY_3069 = default;
V TOPC_3070 = default;
V FRZ_3071 = default;
W_3066 = 132D;
D2_3067 = 62D;
TH_3068 = 40D;
BODY_3069 = ((V)("#2b2d33"));
TOPC_3070 = ((V)("#1d2027"));
FRZ_3071 = ((V)("#e8f6ff"));
return Lit(ref _sh[275], _ln[275], ((V)((W_3066 + 6D))), ((V)((D2_3067 + 6D))), ((V)((TH_3068 + 1D))), ((V)(50D)), Fn((V _arrowThis3079, int _argc3072, V P_3078, V _a3075, V _a3076, V _a3077, V[] _rest3073) => {
MC[] _mc3084 = _mc;
V o_3080 = default;
double z0_3081 = 0;
double z1_3082 = 0;
V cc_3083 = default;
o_3080 = Arr();
z0_3081 = ((-D2_3067) / 2D);
z1_3082 = (D2_3067 / 2D);
InvokeC(o_3080, "push", ref _mc3084[185], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_3066 - 10D))), ((V)(4D)), ((V)((D2_3067 - 8D))), ((V)("#141519")), Call(mt_33, V.Undef, Lit(ref _sh[249], _ln[249], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)((((-D2_3067) / 2D) + 2D))), ((V)(W_3066)), ((V)(33D)), ((V)(4D)), BODY_3069, Call(mt_33, V.Undef, Lit(ref _sh[250], _ln[250], ((V)(1.5))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3084[187], Fn((V _arrowThis3092, int _argc3085, V sg_3091, V _a3088, V _a3089, V _a3090, V[] _rest3086) => {
MC[] _mc3093 = _mc;
return PushC(o_3080, ref _mc3093[186], Call(box_12, V.Undef, ((V)((ToNum(sg_3091) * ((W_3066 / 2D) - 2D)))), ((V)(4D)), ((V)(0D)), ((V)(4D)), ((V)(33D)), ((V)(D2_3067)), BODY_3069, Call(mt_33, V.Undef, Lit(ref _sh[251], _ln[251], ((V)(1.5))))));
}, 1, "", true));
Invoke(o_3080, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)((W_3066 - 4D))), ((V)(2D)), ((V)((D2_3067 - 2D))), BODY_3069, Call(mt_33, V.Undef, Lit(ref _sh[252], _ln[252], ((V)(1D))))), Call(box_12, V.Undef, ((V)((-39D))), ((V)(20.6)), ((V)(0D)), ((V)(46D)), ((V)(1D)), ((V)((D2_3067 - 4D))), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[253], _ln[253], ((V)(0.4)), ((V)(0.4))))), Call(box_12, V.Undef, ((V)(39D)), ((V)(20.6)), ((V)(0D)), ((V)(46D)), ((V)(1D)), ((V)((D2_3067 - 4D))), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[254], _ln[254], ((V)(0.4)), ((V)(0.4))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((((-D2_3067) / 2D) + 4.2))), ((V)((W_3066 - 8D))), ((V)(30D)), ((V)(0.4)), FRZ_3071, Call(em_25, V.Undef, Lit(ref _sh[255], _ln[255], ((V)(0.4)), ((V)(0.9))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(30D)), ((V)(21D)), ((V)((D2_3067 - 2D))), BODY_3069, Call(mt_33, V.Undef, Lit(ref _sh[256], _ln[256], ((V)(1D))))), Call(box_12, V.Undef, ((V)((-8.6))), ((V)(25D)), ((V)(0D)), ((V)(0.8)), ((V)(12D)), ((V)(38D)), FRZ_3071, Call(cer_35, V.Undef, Lit(ref _sh[257], _ln[257], ((V)(0.3))))), Call(box_12, V.Undef, ((V)(8.6)), ((V)(25D)), ((V)(0D)), ((V)(0.8)), ((V)(12D)), ((V)(38D)), FRZ_3071, Call(cer_35, V.Undef, Lit(ref _sh[258], _ln[258], ((V)(0.3))))));
cc_3083 = Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#4f9a4a")), ((V)("#f2c14a")), ((V)("#2c2d31")), ((V)("#ff9d4a")));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3084[190], Fn((V _arrowThis3102, int _argc3094, V sg_3100, V i_3101, V _a3098, V _a3099, V[] _rest3095) => {
MC[] _mc3112 = _mc;
double cx_3103 = 0;
cx_3103 = (ToNum(sg_3100) * 39D);
Call(rep_38, V.Undef, ((V)(4D)), Fn((V _arrowThis3111, int _argc3104, V j_3110, V _a3107, V _a3108, V _a3109, V[] _rest3105) => {
return InvokeSpread(o_3080, "push", new ArrBuilder().Spread(Call(can_80, V.Undef, ((V)(((cx_3103 - 16D) + (ToNum(j_3110) * 5.6)))), ((V)(6D)), ((V)(((-10D) + ((ToNum(j_3110) % 2D) * 4D)))), GetIdx(cc_3083, (ToNum(Add(j_3110, ((V)((ToNum(i_3101) * 2D))))) % 6D)))).V);
}, 1, "", true));
InvokeC(o_3080, "push", ref _mc3112[188], Call(box_12, V.Undef, ((V)((cx_3103 + 13D))), ((V)(6D)), ((V)((-4D))), ((V)(10D)), ((V)(8D)), ((V)(6D)), ((V)((LtN(sg_3100, 0D) ? "#d9363b" : "#f2c94c"))), Call(pt_37, V.Undef, Lit(ref _sh[259], _ln[259], ((V)(0.6))))), Call(box_12, V.Undef, ((V)((cx_3103 + 13D))), ((V)(14D)), ((V)((-4D))), ((V)(8D)), ((V)(4D)), ((V)(5D)), ((V)("#ffffff")), Call(pt_37, V.Undef, Lit(ref _sh[260], _ln[260], ((V)(0.6))))));
if (Truthy(i_3101)) {
InvokeSpread(o_3080, "push", new ArrBuilder().Spread(Call(cakeSlice_81, V.Undef, ((V)((cx_3103 - 10D))), ((V)(21.6)), ((V)((-2D))), ((V)("#efc88a")), ((V)("#f6c6d2")))).Spread(Call(cakeSlice_81, V.Undef, ((V)((cx_3103 + 2D))), ((V)(21.6)), ((V)((-4D))), ((V)("#6b3a22")), ((V)("#3a2010")))).Spread(Call(grapes_78, V.Undef, ((V)((cx_3103 + 14D))), ((V)(21.6)), ((V)((-2D))), ((V)("#6b3a8a")))).V);
} else {
InvokeSpread(o_3080, "push", new ArrBuilder().Spread(Call(apple_75, V.Undef, ((V)((cx_3103 - 12D))), ((V)(21.6)), ((V)((-4D))), ((V)("#d9363b")), ((V)(0.9)))).Spread(Call(orange_76, V.Undef, ((V)((cx_3103 - 1D))), ((V)(21.6)), ((V)((-6D))), ((V)(0.9)))).Spread(Call(apple_75, V.Undef, ((V)((cx_3103 + 9D))), ((V)(21.6)), ((V)((-2D))), ((V)("#9fcf4a")), ((V)(0.85)))).Spread(Call(straw_77, V.Undef, ((V)((cx_3103 + 15D))), ((V)(21.6)), ((V)(2D)), ((V)(0.9)))).Spread(Call(straw_77, V.Undef, ((V)((cx_3103 + 3D))), ((V)(21.6)), ((V)(4D)), ((V)(0.8)))).V);
}
InvokeC(o_3080, "push", ref _mc3112[189], Call(slab_15, V.Undef, ((V)(cx_3103)), ((V)(5D)), ((V)((z1_3082 - 0.6))), ((V)(46D)), ((V)(31D)), ((V)(1D)), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[261], _ln[261], ((V)(1.2)), ((V)(0.18))))), Call(box_12, V.Undef, ((V)(cx_3103)), ((V)(30D)), ((V)((z1_3082 + 0.3))), ((V)(30D)), ((V)(1.6)), ((V)(1.8)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[262], _ln[262], ((V)(0.8)), ((V)(1D))))));
return default;
}, 2, "", true));
InvokeC(o_3080, "push", ref _mc3084[191], Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((z1_3082 - 0.6))), ((V)(26D)), ((V)(29D)), ((V)(1.2)), ((V)("#16181d")), Call(mt_33, V.Undef, Lit(ref _sh[263], _ln[263], ((V)(1D))))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(24D)), ((V)((z1_3082 + 0.2))), ((V)(16D)), ((V)(7D)), ((V)(0.4)), ((V)("#0e1a24")), Lit(ref _sh[264], _ln[264], ((V)(0.8)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(25D)), ((V)((z1_3082 + 0.55))), ((V)(13D)), ((V)(5D)), ((V)(0.2)), ((V)("#6ac8ff")), Call(em_25, V.Undef, Lit(ref _sh[265], _ln[265], ((V)(0.6)), ((V)(0.85))))));
InvokeC(o_3080, "push", ref _mc3084[192], Call(box_12, V.Undef, ((V)((-37D))), ((V)(37D)), ((V)(0D)), ((V)(58D)), ((V)(3D)), ((V)(D2_3067)), TOPC_3070, Call(cer_35, V.Undef, Lit(ref _sh[266], _ln[266], ((V)(1.5)), ((V)(0.95))))), Call(box_12, V.Undef, ((V)(37D)), ((V)(37D)), ((V)(0D)), ((V)(58D)), ((V)(3D)), ((V)(D2_3067)), TOPC_3070, Call(cer_35, V.Undef, Lit(ref _sh[267], _ln[267], ((V)(1.5)), ((V)(0.95))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(37D)), ((V)((((-D2_3067) / 2D) + 6D))), ((V)(16D)), ((V)(3D)), ((V)(12D)), TOPC_3070, Call(cer_35, V.Undef, Lit(ref _sh[268], _ln[268], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(37D)), ((V)(((D2_3067 / 2D) - 6D))), ((V)(16D)), ((V)(3D)), ((V)(12D)), TOPC_3070, Call(cer_35, V.Undef, Lit(ref _sh[269], _ln[269], ((V)(1D))))));
InvokeSpread(o_3080, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(16D)), ((V)(1D)), ((V)(38D)), FRZ_3071, Call(cer_35, V.Undef, Lit(ref _sh[270], _ln[270], ((V)(1D)))))).Spread(Call(apple_75, V.Undef, ((V)((-4D))), ((V)(27D)), ((V)((-9D))), ((V)("#c42a30")), ((V)(0.7)))).Spread(Call(orange_76, V.Undef, ((V)(4D)), ((V)(27D)), ((V)((-8D))), ((V)(0.68)))).Spread(Call(grapes_78, V.Undef, ((V)((-3D))), ((V)(27D)), ((V)(4D)), ((V)("#7fb84a")))).Spread(Call(kiwi_79, V.Undef, ((V)(5D)), ((V)(27D)), ((V)(6D)))).Spread(Call(straw_77, V.Undef, ((V)((-5D))), ((V)(27D)), ((V)(12D)), ((V)(0.7)))).Spread(Call(straw_77, V.Undef, ((V)(4D)), ((V)(27D)), ((V)(13D)), ((V)(0.65)))).V);
PushC(o_3080, ref _mc3084[193], Call(box_12, V.Undef, ((V)(0D)), ((V)(39.6)), ((V)(0D)), ((V)(16.4)), ((V)(0.6)), ((V)(38.4)), GL_29, Call(cer_35, V.Undef, Lit(ref _sh[271], _ln[271], ((V)(0.4)), ((V)(0.2))))));
InvokeC(o_3080, "push", ref _mc3084[194], Call(box_12, V.Undef, ((V)((-46D))), ((V)(40D)), ((V)(4D)), ((V)(8D)), ((V)(0.6)), ((V)(15D)), ((V)("#14151a")), Lit(ref _sh[272], _ln[272], ((V)(1.2)))), Call(slab_15, V.Undef, ((V)((-46D))), ((V)(40.1)), ((V)(4D)), ((V)(6.6)), ((V)(0.3)), ((V)(13D)), ((V)("#3a6ac8")), Call(em_25, V.Undef, Lit(ref _sh[273], _ln[273], ((V)(1D)), ((V)(0.5))))));
return o_3080;
return default;
}, 1, "build", true), Fn((V _arrowThis3120, int _argc3113, V c_3119, V _a3116, V _a3117, V _a3118, V[] _rest3114) => {
MC[] _mc3138 = _mc;
IC[] _ic3124 = _ic;
V p_3121 = default;
JsStrBuf f_3122 = null;
V q_3123 = default;
p_3121 = GetC(c_3119, "p", ref _ic3124[112]);
f_3122 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-46D))), ((V)((-14D)))), Arr(((V)((-26D))), ((V)(8D))), Arr(((V)(26D)), ((V)(8D))), Arr(((V)(46D)), ((V)((-12D))))), "forEach", ref _mc3138[195], Fn((V _arrowThis3137, int _argc3125, V _a3127, V i_3131, V _a3129, V _a3130, V[] _rest3126) => {
V x_3134 = default;
V z_3136 = default;
{ V _t3132 = ListOf(_a3127);
{ V _t3133 = GetIdx(_t3132, 0D);
x_3134 = _t3133; }
{ V _t3135 = GetIdx(_t3132, 1D);
z_3136 = _t3135; }
}
return ((V)(f_3122.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_3121, ((V)(40.2)), x_3134, z_3136)).S("\"><circle r=\"5.2\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.6\" opacity=\"0.8\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), ((V)(2.4)), ((V)(((-ToNum(i_3131)) * 0.6))))).S("</circle><circle r=\"3\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.4\" opacity=\"0.6\"/></g>").Str));
}, 2, "", true));
f_3122.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_3121, ((V)(40.2)), ((V)((-60D))), ((V)((-26D))))).S("\">").V(InvokeC(Call(rep_38, V.Undef, ((V)(10D)), Fn((V _arrowThis3146, int _argc3139, V i_3145, V _a3142, V _a3143, V _a3144, V[] _rest3140) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N((ToNum(i_3145) * 4D)).S("\" y=\"0\" width=\"2.6\" height=\"1.2\" rx=\"0.6\" fill=\"#6ac8ff\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.25;1;0.25")), ((V)(1.6)), ((V)(((-ToNum(i_3145)) * 0.16))))).S("</rect>").End()));
}, 1, "", true)), "join", ref _mc3138[196], ((V)("")))).S("</g>");
q_3123 = Call(p_3121, V.Undef, ((V)(0D)), ((V)(25.6)), ((V)(((D2_3067 / 2D) + 0.7))));
f_3122.S("<g transform=\"").V(Call(plane_44, V.Undef, p_3121, ((V)(((D2_3067 / 2D) + 0.7))), ((V)(30.6)), ((V)((-6.5))))).S("\"><text x=\"6.5\" y=\"3.6\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3\" fill=\"#e8fdff\">4\u00b0C</text></g>");
InvokeC(Arr(((V)((-39D))), ((V)(39D))), "forEach", ref _mc3138[198], Fn((V _arrowThis3155, int _argc3147, V x_3153, V i_3154, V _a3151, V _a3152, V[] _rest3148) => {
MC[] _mc3164 = _mc;
return ((V)(f_3122.S("<g transform=\"").V(Call(plane_44, V.Undef, p_3121, ((V)(((D2_3067 / 2D) + 0.2))), ((V)(36D)), ((V)((ToNum(x_3153) - 23D))))).S("\"><rect width=\"46\" height=\"31\" rx=\"1.2\" fill=\"url(#p3glass)\" opacity=\"0.7\"/>").V(InvokeC(Call(rep_38, V.Undef, ((V)(8D)), Fn((V _arrowThis3163, int _argc3156, V j_3162, V _a3159, V _a3160, V _a3161, V[] _rest3157) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N((4D + ((ToNum(j_3162) * 13D) % 40D))).S("\" cy=\"").N((5D + ((ToNum(j_3162) * 7D) % 22D))).S("\" r=\"0.5\" fill=\"#ffffff\" opacity=\"0.6\"/>").End()));
}, 1, "", true)), "join", ref _mc3164[197], ((V)("")))).S("</g>").Str));
}, 2, "", true));
Call(rep_38, V.Undef, ((V)(4D)), Fn((V _arrowThis3172, int _argc3165, V i_3171, V _a3168, V _a3169, V _a3170, V[] _rest3166) => {
Tup a_3173 = default;
a_3173 = CallT(p_3121, V.Undef, ((V)(((-6D) + (ToNum(i_3171) * 4D)))), ((V)(40D)), ((V)(((-10D) + ((ToNum(i_3171) % 2D) * 20D)))));
f_3122.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, a_3173.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, a_3173.Get(1))).S("\" rx=\"3\" ry=\"1.6\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_51, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, a_3173.Get(1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(a_3173.Get(1)) - 12D))))).End())), ((V)(3D)), ((V)(((-ToNum(i_3171)) * 0.8))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;0.4;0")), ((V)(3D)), ((V)(((-ToNum(i_3171)) * 0.8))))).V(Call(an_51, V.Undef, ((V)("rx")), ((V)("2;6")), ((V)(3D)), ((V)(((-ToNum(i_3171)) * 0.8))))).S("</ellipse>");
return default;
}, 1, "", true));
return Lit(ref _sh[274], _ln[274], PATS_60, ((V)(f_3122.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic527[113]);
SetC(N_24, "robButler", Fn((V _arrowThis3181, int _argc3174, V S_3180, V _a3177, V _a3178, V _a3179, V[] _rest3175) => {
V WHT_3182 = default;
V CY_3183 = default;
V CHR_3184 = default;
WHT_3182 = ((V)("#eef0f3"));
CY_3183 = ((V)("#4fe0ff"));
CHR_3184 = ((V)("#cfd6dc"));
return Lit(ref _sh[305], _ln[305], ((V)(64D)), ((V)(64D)), ((V)(1D)), Fn((V _arrowThis3192, int _argc3185, V P_3191, V _a3188, V _a3189, V _a3190, V[] _rest3186) => {
MC[] _mc3206 = _mc;
V o_3193 = default;
o_3193 = Arr();
Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis3201, int _argc3194, V i_3200, V _a3197, V _a3198, V _a3199, V[] _rest3195) => {
MC[] _mc3205 = _mc;
double a_3202 = 0;
double x_3203 = 0;
double z_3204 = 0;
a_3202 = ((((ToNum(i_3200) * 2D) * PI_30) / 3D) + (PI_30 / 2D));
x_3203 = (FdLibm.Cos(a_3202) * 14D);
z_3204 = (FdLibm.Sin(a_3202) * 14D);
PushC(o_3193, ref _mc3205[199], Call(solid_11, V.Undef, Lit(ref _sh[276], _ln[276], ((V)("x")), ((V)("el")), Arr(((V)(z_3204)), ((V)(4D))), ((V)(4D)), ((V)(4D)), ((V)(12D)), Arr(Arr(((V)((x_3203 - 1.6))), ((V)(0D))), Arr(((V)((x_3203 + 1.6))), ((V)(0D)))), ((V)("#2c2d31")), ((V)("metal")))));
return default;
}, 1, "", true));
InvokeC(o_3193, "push", ref _mc3206[200], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(20.5)), ((V)(3D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[277], _ln[277], ((V)(24D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(20D)), ((V)(8D)), WHT_3182, Call(cer_35, V.Undef, Lit(ref _sh[278], _ln[278], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.98))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.9))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(18D)), ((V)(0.9)), CY_3183, Call(em_25, V.Undef, Lit(ref _sh[279], _ln[279], ((V)(24D))))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(19.4)), ((V)(12D)), ((V)(3D)), ((V)(0.6)), ((V)("#14151a")), Lit(ref _sh[280], _ln[280], ((V)(1.4)))));
Invoke(o_3193, "push", Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14.9)), ((V)(0D)), ((V)(7D)), ((V)(15D)), CHR_3184, Call(mt_33, V.Undef, Lit(ref _sh[281], _ln[281], ((V)(16D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(29.9)), ((V)(0D)), ((V)(7.6)), ((V)(1.4)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[282], _ln[282], ((V)(16D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(31.3)), ((V)(0D)), ((V)(5.6)), ((V)(12D)), CHR_3184, Call(mt_33, V.Undef, Lit(ref _sh[283], _ln[283], ((V)(16D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(43.3)), ((V)(0D)), ((V)(6.2)), ((V)(1.2)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[284], _ln[284], ((V)(16D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(44.5)), ((V)(0D)), ((V)(4.3)), ((V)(9D)), CHR_3184, Call(mt_33, V.Undef, Lit(ref _sh[285], _ln[285], ((V)(14D)), ((V)(1D))))));
InvokeSpread(o_3193, "push", new ArrBuilder().Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(13D)), WHT_3182, Call(cer_35, V.Undef, Lit(ref _sh[286], _ln[286], ((V)(0.8)), ((V)(0.85)), ((V)(7D)), ((V)(18D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(72D)), ((V)(0D)), ((V)(3D)), ((V)(3D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[287], _ln[287], ((V)(12D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(74.6)), ((V)(1D)), ((V)(20D)), ((V)(13D)), ((V)(10D)), ((V)("#1a1c22")), Call(mt_33, V.Undef, Lit(ref _sh[288], _ln[288], ((V)(4D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(74.2)), ((V)(1D)), ((V)(21D)), ((V)(1D)), ((V)(10.6)), WHT_3182, Call(cer_35, V.Undef, Lit(ref _sh[289], _ln[289], ((V)(4D)))))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc3206[201], Fn((V _arrowThis3214, int _argc3207, V sg_3213, V _a3210, V _a3211, V _a3212, V[] _rest3208) => {
return Call(ball_14, V.Undef, ((V)((ToNum(sg_3213) * 10.8))), ((V)(78D)), ((V)(1D)), ((V)(2.4)), CHR_3184, Call(mt_33, V.Undef, Lit(ref _sh[290], _ln[290], ((V)(4D)), ((V)(1D)))));
}, 1, "", true))).V);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3206[202], Fn((V _arrowThis3222, int _argc3215, V sg_3221, V _a3218, V _a3219, V _a3220, V[] _rest3216) => {
double x_3223 = 0;
x_3223 = (ToNum(sg_3221) * 13.6);
Invoke(o_3193, "push", Call(ball_14, V.Undef, ((V)(x_3223)), ((V)(62D)), ((V)(0D)), ((V)(3.4)), CHR_3184, Call(mt_33, V.Undef, Lit(ref _sh[291], _ln[291], ((V)(5D)), ((V)(1D))))), Call(solid_11, V.Undef, Lit(ref _sh[292], _ln[292], ((V)("z")), ((V)("el")), Arr(((V)(x_3223)), ((V)(64.4))), ((V)(1.9)), ((V)(1.9)), ((V)(10D)), Arr(Arr(((V)(1D)), ((V)(0D))), Arr(((V)(12D)), ((V)(0D)))), WHT_3182, ((V)("cer")))), Call(ball_14, V.Undef, ((V)(x_3223)), ((V)(62.2)), ((V)(12.6)), ((V)(2.4)), CHR_3184, Call(mt_33, V.Undef, Lit(ref _sh[293], _ln[293], ((V)(4D)), ((V)(1D))))), Call(solid_11, V.Undef, Lit(ref _sh[294], _ln[294], ((V)("z")), ((V)("el")), Arr(((V)(x_3223)), ((V)(64.6))), ((V)(1.6)), ((V)(1.6)), ((V)(10D)), Arr(Arr(((V)(14D)), ((V)(0D))), Arr(((V)(21D)), ((V)(0D)))), ((V)("#2c2d31")), ((V)("metal")))), Call(box_12, V.Undef, ((V)((x_3223 - (ToNum(sg_3221) * 1D)))), ((V)(63D)), ((V)(22.2)), ((V)(3D)), ((V)(2.6)), ((V)(3D)), CHR_3184, Call(mt_33, V.Undef, Lit(ref _sh[295], _ln[295], ((V)(0.8))))));
return default;
}, 1, "", true));
InvokeC(o_3193, "push", ref _mc3206[203], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(65.6)), ((V)(22D)), ((V)(15D)), ((V)(1.4)), CHR_3184, Call(mt_33, V.Undef, Lit(ref _sh[296], _ln[296], ((V)(10D)), ((V)(24D)), ((V)(1D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(67D)), ((V)(22D)), ((V)(15D)), ((V)(10D)), ((V)(0.8)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_30))), ((V)("#9aa3a8")), Call(mt_33, V.Undef, Lit(ref _sh[297], _ln[297], ((V)(24D))))));
InvokeSpread(o_3193, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(67D)), ((V)(22D)), ((V)(3.6)), ((V)(9D)), ((V)("#ffffff")), Call(pt_37, V.Undef, Lit(ref _sh[298], _ln[298], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D)))))))).Spread(Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis3231, int _argc3224, V i_3230, V _a3227, V _a3228, V _a3229, V[] _rest3225) => {
return Call(ball_14, V.Undef, ((V)(((-6D) + (((ToNum(i_3230) % 3D) - 1D) * 2D)))), ((V)((75.6 + (GtN(i_3230, 2D) ? 1.4 : 0D)))), ((V)((22D + ((ToNum(i_3230) % 2D) * 1.6)))), ((V)(1.4)), ((V)("#fff6dc")), Lit(ref _sh[299], _ln[299], ((V)(3D)), ((V)(7D)), ((V)(0D))));
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(6D)), ((V)(67D)), ((V)(20D)), ((V)(2.6)), ((V)(9D)), ((V)("#d9363b")), Call(pt_37, V.Undef, Lit(ref _sh[300], _ln[300], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D)))))))).Add(Call(cyl_13, V.Undef, ((V)(6D)), ((V)(76D)), ((V)(20D)), ((V)(2.8)), ((V)(0.8)), ((V)("#ffffff")), Lit(ref _sh[301], _ln[301], ((V)(12D))))).Add(Call(cyl_13, V.Undef, ((V)(6.8)), ((V)(76.8)), ((V)(20D)), ((V)(0.4)), ((V)(5D)), ((V)("#ffffff")), Lit(ref _sh[302], _ln[302], ((V)(4D))))).Add(Call(box_12, V.Undef, ((V)(4D)), ((V)(67D)), ((V)(27D)), ((V)(8D)), ((V)(0.6)), ((V)(5D)), ((V)("#ffffff")), Lit(ref _sh[303], _ln[303], ((V)(0.5))))).V);
return o_3193;
return default;
}, 1, "build", true), Fn((V _arrowThis3239, int _argc3232, V c_3238, V _a3235, V _a3236, V _a3237, V[] _rest3233) => {
MC[] _mc3252 = _mc;
IC[] _ic3243 = _ic;
V p_3240 = default;
JsStrBuf f_3241 = null;
V q_3242 = default;
p_3240 = GetC(c_3238, "p", ref _ic3243[114]);
f_3241 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_3240, ((V)(6.15)), ((V)(85.8)), ((V)((-8D))))).S("\">").V(InvokeC(InvokeC(Arr(((V)(4.6)), ((V)(11.4))), "map", ref _mc3252[204], Fn((V _arrowThis3251, int _argc3244, V x_3250, V _a3247, V _a3248, V _a3249, V[] _rest3245) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_3250).S("\" cy=\"4.6\" rx=\"1.6\" ry=\"2\" fill=\"#4fe0ff\">").V(Call(an_51, V.Undef, ((V)("ry")), ((V)("2;2;0.2;2;2")), ((V)(4D)), ((V)(0D)), ((V)("0;0.9;0.93;0.96;1")))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc3252[205], ((V)("")))).S("<path d=\"M5.4 8.2Q8 9.8 10.6 8.2\" fill=\"none\" stroke=\"#4fe0ff\" stroke-width=\"0.6\" stroke-linecap=\"round\"/></g>").End());
q_3242 = Call(p_3240, V.Undef, ((V)(0D)), ((V)(14.4)), ((V)(0D)));
f_3241.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_3240, ((V)(14.5)))).S("\"><ellipse rx=\"18\" ry=\"18\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\" stroke-dasharray=\"6 50\" opacity=\"0.8\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-113")), ((V)(2D)))).S("</ellipse></g>");
return Lit(ref _sh[304], _ln[304], ((V)(f_3241.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic527[115]);
SetC(N_24, "archiveWall", Fn((V _arrowThis3260, int _argc3253, V S_3259, V _a3256, V _a3257, V _a3258, V[] _rest3254) => {
MC[] _mc3451 = _mc;
double W_3261 = 0;
double H_3262 = 0;
double DD_3263 = 0;
V FRM_3264 = default;
V EDG_3265 = default;
double COLS_3266 = 0;
double ROWS_3267 = 0;
double cw_3268 = 0;
double rh_3269 = 0;
double x0_3270 = 0;
double y0_3271 = 0;
V LED_3272 = default;
V cell_3273 = default;
V R_3274 = default;
double zb_3275 = 0;
V rows_3276 = default;
W_3261 = 172D;
H_3262 = 150D;
DD_3263 = 24D;
FRM_3264 = ((V)("#34363c"));
EDG_3265 = ((V)("#b9c0c8"));
COLS_3266 = 5D;
ROWS_3267 = 4D;
cw_3268 = ((W_3261 - 8D) / COLS_3266);
rh_3269 = ((H_3262 - 14D) / ROWS_3267);
x0_3270 = (((-W_3261) / 2D) + 4D);
y0_3271 = 10D;
LED_3272 = Arr(((V)("#6ac8ff")), ((V)("#ffd66b")), ((V)("#b48cff")), ((V)("#4fe0d0")), ((V)("#ff9d4a")));
cell_3273 = Fn((V _arrowThis3285, int _argc3277, V i_3283, V j_3284, V _a3281, V _a3282, V[] _rest3278) => {
return Lit(ref _sh[306], _ln[306], ((V)((x0_3270 + (cw_3268 * ToNum(Add(i_3283, ((V)(0.5)))))))), ((V)((y0_3271 + (rh_3269 * ToNum(j_3284))))));
}, 2, "", true);
R_3274 = Call(rng_40, V.Undef, ((V)("arch2")));
zb_3275 = (((-DD_3263) / 2D) + 3D);
rows_3276 = Call(rep_38, V.Undef, ((V)(ROWS_3267)), Fn((V _arrowThis3293, int _argc3286, V j_3292, V _a3289, V _a3290, V _a3291, V[] _rest3287) => {
MC[] _mc3296 = _mc;
V o_3294 = default;
V g_3295 = default;
o_3294 = Arr();
g_3295 = Arr();
if (Truthy(j_3292)) {
InvokeC(g_3295, "push", ref _mc3296[206], Call(box_12, V.Undef, ((V)(0D)), ((V)(((y0_3271 + (rh_3269 * ToNum(j_3292))) - 1.2))), ((V)(0D)), ((V)((W_3261 - 6D))), ((V)(2.4)), ((V)((DD_3263 - 1D))), FRM_3264, Call(mt_33, V.Undef, Lit(ref _sh[307], _ln[307], ((V)(0.4))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(((y0_3271 + (rh_3269 * ToNum(j_3292))) - 1.2))), ((V)(((DD_3263 / 2D) - 0.2))), ((V)((W_3261 - 6D))), ((V)(2.4)), ((V)(0.7)), EDG_3265, Call(mt_33, V.Undef, Lit(ref _sh[308], _ln[308], ((V)(0.2)), ((V)(1D))))));
}
Call(rep_38, V.Undef, ((V)((COLS_3266 - 1D))), Fn((V _arrowThis3304, int _argc3297, V i_3303, V _a3300, V _a3301, V _a3302, V[] _rest3298) => {
MC[] _mc3307 = _mc;
double hh_3305 = 0;
double yy_3306 = 0;
hh_3305 = ((rh_3269 - (Truthy(j_3292) ? 1.2 : 0D)) - (LtN(j_3292, (ROWS_3267 - 1D)) ? 1.2 : 0D));
yy_3306 = ((y0_3271 + (rh_3269 * ToNum(j_3292))) + (Truthy(j_3292) ? 1.2 : 0D));
InvokeC(o_3294, "push", ref _mc3307[207], Call(box_12, V.Undef, ((V)((x0_3270 + (cw_3268 * ToNum(Add(i_3303, ((V)(1D)))))))), ((V)(yy_3306)), ((V)(0D)), ((V)(2.4)), ((V)(hh_3305)), ((V)((DD_3263 - 1D))), FRM_3264, Call(mt_33, V.Undef, Lit(ref _sh[309], _ln[309], ((V)(0.3))))), Call(box_12, V.Undef, ((V)((x0_3270 + (cw_3268 * ToNum(Add(i_3303, ((V)(1D)))))))), ((V)(yy_3306)), ((V)(((DD_3263 / 2D) - 0.2))), ((V)(2.4)), ((V)(hh_3305)), ((V)(0.7)), EDG_3265, Call(mt_33, V.Undef, Lit(ref _sh[310], _ln[310], ((V)(0.2)), ((V)(1D))))));
return default;
}, 1, "", true));
Call(rep_38, V.Undef, ((V)(COLS_3266)), Fn((V _arrowThis3315, int _argc3308, V i_3314, V _a3311, V _a3312, V _a3313, V[] _rest3309) => {
MC[] _mc3324 = _mc;
V x_3316 = default;
V y_3317 = default;
V b_3318 = default;
double t_3319 = 0;
double zc_3320 = 0;
{ V _t3321 = Call(cell_3273, V.Undef, i_3314, j_3292);
if (_t3321.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3321));
{ V _t3322 = Get(_t3321, "x");
x_3316 = _t3322; }
{ V _t3323 = Get(_t3321, "y");
y_3317 = _t3323; } }
b_3318 = Add(y_3317, ((V)(1.2)));
t_3319 = System.Math.Floor((ToNum(Call(R_3274, V.Undef)) * 5D));
zc_3320 = (zb_3275 + 7D);
PushC(o_3294, ref _mc3324[208], Call(box_12, V.Undef, x_3316, ((V)((ToNum(Add(b_3318, ((V)(rh_3269)))) - 3.4))), ((V)(((DD_3263 / 2D) - 3D))), ((V)((cw_3268 - 6D))), ((V)(0.7)), ((V)(0.8)), ((V)("#ffffff")), Call(em_25, V.Undef, Lit(ref _sh[311], _ln[311], ((V)(0.3))))));
if ((t_3319 == 0D)) {
Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis3332, int _argc3325, V k_3331, V _a3328, V _a3329, V _a3330, V[] _rest3326) => {
MC[] _mc3333 = _mc;
return InvokeC(o_3294, "push", ref _mc3333[209], Call(box_12, V.Undef, ((V)(((ToNum(x_3316) - 8D) + (ToNum(k_3331) * 8D)))), b_3318, ((V)(zc_3320)), ((V)(7D)), ((V)(9D)), ((V)(12D)), GetK(Arr(((V)("#d8cdb8")), ((V)("#c9bba0")), ((V)("#e2d6c0"))), k_3331), Call(pt_37, V.Undef, Lit(ref _sh[312], _ln[312], ((V)(0.5))))), Call(slab_15, V.Undef, ((V)(((ToNum(x_3316) - 8D) + (ToNum(k_3331) * 8D)))), Add(b_3318, ((V)(5D))), ((V)((zc_3320 + 6.2))), ((V)(4D)), ((V)(2D)), ((V)(0.3)), ((V)("#ffffff")), Lit(ref _sh[313], _ln[313], ((V)(0.2)), ((V)(1D)))));
}, 1, "", true));
} else {
if ((t_3319 == 1D)) {
Call(shelfBooks_74, V.Undef, o_3294, R_3274, ((V)(((ToNum(x_3316) - (cw_3268 / 2D)) + 2D))), ((V)((ToNum(Add(x_3316, ((V)((cw_3268 / 2D))))) - 2D))), b_3318, ((V)((zb_3275 + 1D))), ((V)(14D)), ((V)((rh_3269 - 7D))));
} else {
if ((t_3319 == 2D)) {
InvokeC(o_3294, "push", ref _mc3324[210], Call(cyl_13, V.Undef, ((V)((ToNum(x_3316) - 4D))), b_3318, ((V)(zc_3320)), ((V)(4.6)), ((V)(14D)), GetIdx(Arr(((V)("#2c2d31")), ((V)("#e9e4da")), ((V)("#3f6a8a"))), System.Math.Floor((ToNum(Call(R_3274, V.Undef)) * 3D))), Call(cer_35, V.Undef, Lit(ref _sh[314], _ln[314], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.75))))))), Call(cyl_13, V.Undef, Add(x_3316, ((V)(6D))), b_3318, ((V)((zc_3320 + 2D))), ((V)(3D)), ((V)(8D)), ((V)("#c8693f")), Call(cer_35, V.Undef, Lit(ref _sh[315], _ln[315], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))))));
} else {
if ((t_3319 == 3D)) {
InvokeC(o_3294, "push", ref _mc3324[211], Call(box_12, V.Undef, x_3316, b_3318, ((V)(zc_3320)), ((V)(10D)), ((V)(4D)), ((V)(10D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[316], _ln[316], ((V)(0.6))))), Call(ball_14, V.Undef, x_3316, Add(b_3318, ((V)(4D))), ((V)(zc_3320)), ((V)(6D)), GetIdx(Arr(((V)("#d4a548")), ((V)("#d5dde2")), ((V)("#e9e4da"))), System.Math.Floor((ToNum(Call(R_3274, V.Undef)) * 3D))), Call(mt_33, V.Undef, Lit(ref _sh[317], _ln[317], ((V)(7D)), ((V)(16D)), ((V)(1D))))));
} else {
InvokeC(o_3294, "push", ref _mc3324[212], Call(box_12, V.Undef, x_3316, b_3318, ((V)(zc_3320)), ((V)(14D)), ((V)(2D)), ((V)(10D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[318], _ln[318], ((V)(0.5))))), Call(box_12, V.Undef, ((V)((ToNum(x_3316) - 2D))), Add(b_3318, ((V)(2D))), ((V)(zc_3320)), ((V)(6D)), ((V)(10D)), ((V)(6D)), ((V)("#e9e4da")), Call(cer_35, V.Undef, Lit(ref _sh[319], _ln[319], ((V)(0.5))))), Call(box_12, V.Undef, Add(x_3316, ((V)(3D))), Add(b_3318, ((V)(2D))), ((V)((zc_3320 - 1D))), ((V)(4D)), ((V)(16D)), ((V)(4D)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, Lit(ref _sh[320], _ln[320], ((V)(0.5))))));
}
}
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[321], _ln[321], g_3295, o_3294);
return default;
}, 1, "", true));
return Lit(ref _sh[342], _ln[342], ((V)((W_3261 + 6D))), ((V)((DD_3263 + 20D))), FnTup((V _arrowThis3341, int _argc3334, V P_3340, V _a3337, V _a3338, V _a3339, V[] _rest3335) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_3261)), ((V)(y0_3271)), ((V)(DD_3263)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[322], _ln[322], ((V)(1D))))));
}, 1, "build", true), new ArrBuilder().Add(Lit(ref _sh[324], _ln[324], ((V)(1D)), FnTup((V _arrowThis3349, int _argc3342, V P_3348, V _a3345, V _a3346, V _a3347, V[] _rest3343) => {
return new Tup(Call(slab_15, V.Undef, ((V)(0D)), ((V)(y0_3271)), ((V)((((-DD_3263) / 2D) + 1D))), ((V)((W_3261 - 4D))), ((V)(((H_3262 - 4D) - y0_3271))), ((V)(2D)), ((V)("#1c1e24")), Call(pt_37, V.Undef, Lit(ref _sh[323], _ln[323], ((V)(0.6))))));
}, 1, "build", true), Fn((V _arrowThis3358, int _argc3350, V p_3356, V s_3357, V _a3354, V _a3355, V[] _rest3351) => {
JsStrBuf g_3359 = null;
g_3359 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_3356, ((V)((((-DD_3263) / 2D) + 2.1))), ((V)(0D)), ((V)(0D)))).S("\">").End());
Call(rep_38, V.Undef, ((V)(ROWS_3267)), Fn((V _arrowThis3367, int _argc3360, V j_3366, V _a3363, V _a3364, V _a3365, V[] _rest3361) => {
return Call(rep_38, V.Undef, ((V)(COLS_3266)), Fn((V _arrowThis3375, int _argc3368, V i_3374, V _a3371, V _a3372, V _a3373, V[] _rest3369) => {
MC[] _mc3392 = _mc;
V x_3376 = default;
V y_3377 = default;
V c0_3378 = default;
V seq_3379 = default;
double b_3380 = 0;
{ V _t3381 = Call(cell_3273, V.Undef, i_3374, j_3366);
if (_t3381.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3381));
{ V _t3382 = Get(_t3381, "x");
x_3376 = _t3382; }
{ V _t3383 = Get(_t3381, "y");
y_3377 = _t3383; } }
c0_3378 = GetIdx(LED_3272, (ToNum(Add(i_3374, j_3366)) % 5D));
seq_3379 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis3391, int _argc3384, V k_3390, V _a3387, V _a3388, V _a3389, V[] _rest3385) => {
return GetIdx(LED_3272, (ToNum(Add(Add(i_3374, j_3366), k_3390)) % 5D));
}, 1, "", true)), "join", ref _mc3392[213], ((V)(";")))).S(";").V(c0_3378).End()));
b_3380 = (-((ToNum(i_3374) * 0.45) + (ToNum(j_3366) * 0.3)));
g_3359.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(x_3376) - (cw_3268 / 2D)) + 2D))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((-(ToNum(Add(y_3377, ((V)(rh_3269)))) - 1.6)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((cw_3268 - 4D))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((rh_3269 - 3.2))))).S("\" rx=\"1\" fill=\"url(#awg").N((ToNum(Add(i_3374, j_3366)) % 5D)).S(")\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.55")), ((V)(3.2)), ((V)(b_3380)))).S("</rect>");
return default;
}, 1, "", true));
}, 1, "", true));
return ((V)(JsStrBuf.Begin().V(s_3357).S(g_3359.Str).S("</g>").End()));
return default;
}, 2, "wrap", true))).Add(Lit(ref _sh[326], _ln[326], ((V)(1D)), FnTup((V _arrowThis3400, int _argc3393, V P_3399, V _a3396, V _a3397, V _a3398, V[] _rest3394) => {
return new Tup(Call(box_12, V.Undef, ((V)((-((W_3261 / 2D) - 2D)))), ((V)(y0_3271)), ((V)(0D)), ((V)(4D)), ((V)(((H_3262 - 4D) - y0_3271))), ((V)(DD_3263)), FRM_3264, Call(mt_33, V.Undef, Lit(ref _sh[325], _ln[325], ((V)(0.8))))));
}, 1, "build", true))).Spread(InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(rows_3276, "map", ref _mc3451[214], FnTup((V _arrowThis3409, int _argc3401, V r_3407, V j_3408, V _a3405, V _a3406, V[] _rest3402) => {
return new Tup(Lit(ref _sh[327], _ln[327], Fn((V _arrowThis3417, int _argc3410, V P_3416, V _a3413, V _a3414, V _a3415, V[] _rest3411) => {
IC[] _ic3418 = _ic;
return GetC(r_3407, "g", ref _ic3418[116]);
}, 1, "build", true), Fn((V _arrowThis3427, int _argc3419, V p_3425, V s_3426, V _a3423, V _a3424, V[] _rest3420) => {
JsStrBuf gl_3428 = null;
gl_3428 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(COLS_3266)), Fn((V _arrowThis3436, int _argc3429, V i_3435, V _a3432, V _a3433, V _a3434, V[] _rest3430) => {
V x_3437 = default;
V y_3438 = default;
{ V _t3439 = Call(cell_3273, V.Undef, i_3435, j_3408);
if (_t3439.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3439));
{ V _t3440 = Get(_t3439, "x");
x_3437 = _t3440; }
{ V _t3441 = Get(_t3439, "y");
y_3438 = _t3441; } }
gl_3428.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_3425, Add(y_3438, ((V)(1.25))), x_3437, ((V)(0D)))).S("\"><rect x=\"").V(Call(f1_23, V.Undef, ((V)((((-cw_3268) / 2D) + 1.4))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((((-DD_3263) / 2D) + 1D))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((cw_3268 - 2.8))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((DD_3263 - 2D))))).S("\" fill=\"url(#awf").N((ToNum(Add(i_3435, j_3408)) % 5D)).S(")\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.45;0.95;0.45")), ((V)(3.2)), ((V)((-((ToNum(i_3435) * 0.45) + (ToNum(j_3408) * 0.3))))))).S("</rect></g>");
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().V(s_3426).S(gl_3428.Str).End()));
return default;
}, 2, "wrap", true)), Lit(ref _sh[328], _ln[328], Fn((V _arrowThis3449, int _argc3442, V P_3448, V _a3445, V _a3446, V _a3447, V[] _rest3443) => {
IC[] _ic3450 = _ic;
return GetC(r_3407, "o", ref _ic3450[117]);
}, 1, "build", true)));
}, 2, "", true))).V)).Add(Lit(ref _sh[333], _ln[333], Fn((V _arrowThis3459, int _argc3452, V P_3458, V _a3455, V _a3456, V _a3457, V[] _rest3453) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)((H_3262 - 4D))), ((V)(0D)), ((V)(W_3261)), ((V)(4D)), ((V)(DD_3263)), FRM_3264, Call(mt_33, V.Undef, Lit(ref _sh[329], _ln[329], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_3262 - 4D))), ((V)(((DD_3263 / 2D) - 0.1))), ((V)(W_3261)), ((V)(4D)), ((V)(0.7)), EDG_3265, Call(mt_33, V.Undef, Lit(ref _sh[330], _ln[330], ((V)(0.3)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(((W_3261 / 2D) - 2D))), ((V)(y0_3271)), ((V)(0D)), ((V)(4D)), ((V)(((H_3262 - 4D) - y0_3271))), ((V)(DD_3263)), FRM_3264, Call(mt_33, V.Undef, Lit(ref _sh[331], _ln[331], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_3262 - 8D))), ((V)(((DD_3263 / 2D) + 4D))), ((V)((W_3261 - 8D))), ((V)(3D)), ((V)(3D)), CH_27, Call(mt_33, V.Undef, Lit(ref _sh[332], _ln[332], ((V)(0.8))))));
}, 1, "build", true))).Add(Lit(ref _sh[336], _ln[336], FnTup((V _arrowThis3467, int _argc3460, V P_3466, V _a3463, V _a3464, V _a3465, V[] _rest3461) => {
return new Tup(Call(box_12, V.Undef, ((V)((((-W_3261) / 2D) + 22D))), ((V)((H_3262 - 11D))), ((V)(((DD_3263 / 2D) + 4D))), ((V)(6D)), ((V)(6D)), ((V)(5D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[334], _ln[334], ((V)(1D))))), Call(box_12, V.Undef, ((V)((((-W_3261) / 2D) + 22D))), ((V)(12D)), ((V)(((DD_3263 / 2D) + 4D))), ((V)(2.4)), ((V)((H_3262 - 22D))), ((V)(2.4)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, Lit(ref _sh[335], _ln[335], ((V)(0.5))))));
}, 1, "build", true), Fn((V _arrowThis3476, int _argc3468, V p_3474, V s_3475, V _a3472, V _a3473, V[] _rest3469) => {
Tup e_3477 = default;
Tup o0_3478 = default;
double dx_3479 = 0;
double dy_3480 = 0;
V T_3481 = default;
e_3477 = CallT(p_3474, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D)));
o0_3478 = CallT(p_3474, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_3479 = (ToNum(e_3477.Get(0)) - ToNum(o0_3478.Get(0)));
dy_3480 = (ToNum(e_3477.Get(1)) - ToNum(o0_3478.Get(1)));
T_3481 = Fn((V _arrowThis3489, int _argc3482, V d_3488, V _a3485, V _a3486, V _a3487, V[] _rest3483) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((dx_3479 * ToNum(d_3488)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((dy_3480 * ToNum(d_3488)))))).End()));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(Call(T_3481, V.Undef, ((V)(0D)))).S(";").V(Call(T_3481, V.Undef, ((V)(64D)))).S(";").V(Call(T_3481, V.Undef, ((V)(64D)))).S(";").V(Call(T_3481, V.Undef, ((V)(124D)))).S(";").V(Call(T_3481, V.Undef, ((V)(124D)))).S(";0 0").End())), ((V)(14D)))).V(s_3475).S("</g>").End()));
return default;
}, 2, "wrap", true))).Add(Lit(ref _sh[340], _ln[340], FnTup((V _arrowThis3497, int _argc3490, V P_3496, V _a3493, V _a3494, V _a3495, V[] _rest3491) => {
return new Tup(Call(box_12, V.Undef, ((V)((((-W_3261) / 2D) + 22D))), ((V)(70D)), ((V)(((DD_3263 / 2D) + 6D))), ((V)(9D)), ((V)(6D)), ((V)(8D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, Lit(ref _sh[337], _ln[337], ((V)(1.2))))), Call(box_12, V.Undef, ((V)((((-W_3261) / 2D) + 22D))), ((V)(64D)), ((V)(((DD_3263 / 2D) + 8D))), ((V)(7D)), ((V)(6D)), ((V)(7D)), ((V)("#d8cdb8")), Call(pt_37, V.Undef, Lit(ref _sh[338], _ln[338], ((V)(0.5))))), Call(box_12, V.Undef, ((V)((((-W_3261) / 2D) + 22D))), ((V)(72.6)), ((V)(((DD_3263 / 2D) + 10.1))), ((V)(4D)), ((V)(1D)), ((V)(0.4)), ((V)("#4fe0ff")), Call(em_25, V.Undef, Lit(ref _sh[339], _ln[339], ((V)(0.2))))));
}, 1, "build", true), Fn((V _arrowThis3506, int _argc3498, V p_3504, V s_3505, V _a3502, V _a3503, V[] _rest3499) => {
Tup e_3507 = default;
Tup o0_3508 = default;
double dx_3509 = 0;
double dy_3510 = 0;
V k_3511 = default;
V T_3512 = default;
V Y_3513 = default;
e_3507 = CallT(p_3504, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D)));
o0_3508 = CallT(p_3504, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_3509 = (ToNum(e_3507.Get(0)) - ToNum(o0_3508.Get(0)));
dy_3510 = (ToNum(e_3507.Get(1)) - ToNum(o0_3508.Get(1)));
k_3511 = Call(kOf_47, V.Undef, p_3504);
T_3512 = Fn((V _arrowThis3521, int _argc3514, V d_3520, V _a3517, V _a3518, V _a3519, V[] _rest3515) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((dx_3509 * ToNum(d_3520)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((dy_3510 * ToNum(d_3520)))))).End()));
}, 1, "", true);
Y_3513 = Fn((V _arrowThis3529, int _argc3522, V d_3528, V _a3525, V _a3526, V _a3527, V[] _rest3523) => {
return ((V)(JsStrBuf.Begin().S("0 ").V(Call(f1_23, V.Undef, ((V)((((-ToNum(d_3528)) * ToNum(k_3511)) * ToNum(CA_32)))))).End()));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(Call(T_3512, V.Undef, ((V)(0D)))).S(";").V(Call(T_3512, V.Undef, ((V)(64D)))).S(";").V(Call(T_3512, V.Undef, ((V)(64D)))).S(";").V(Call(T_3512, V.Undef, ((V)(124D)))).S(";").V(Call(T_3512, V.Undef, ((V)(124D)))).S(";0 0").End())), ((V)(14D)))).S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().V(Call(Y_3513, V.Undef, ((V)((-40D))))).S(";").V(Call(Y_3513, V.Undef, ((V)(30D)))).S(";").V(Call(Y_3513, V.Undef, ((V)(30D)))).S(";").V(Call(Y_3513, V.Undef, ((V)((-20D))))).S(";").V(Call(Y_3513, V.Undef, ((V)((-20D))))).S(";").V(Call(Y_3513, V.Undef, ((V)(45D)))).S(";").V(Call(Y_3513, V.Undef, ((V)((-40D))))).End())), ((V)(14D)))).V(s_3505).S("</g></g>").End()));
return default;
}, 2, "wrap", true))).V, Fn((V _arrowThis3537, int _argc3530, V c_3536, V _a3533, V _a3534, V _a3535, V[] _rest3531) => {
MC[] _mc3547 = _mc;
return Lit(ref _sh[341], _ln[341], InvokeC(InvokeC(LED_3272, "map", ref _mc3547[215], Fn((V _arrowThis3546, int _argc3538, V col_3544, V i_3545, V _a3542, V _a3543, V[] _rest3539) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"awg").V(i_3545).S("\" cx=\"50%\" cy=\"20%\" r=\"85%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.9\"/><stop offset=\"0.35\" stop-color=\"").V(col_3544).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V(col_3544).S("\" stop-opacity=\"0.15\"/></radialGradient><linearGradient id=\"awf").V(i_3545).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"").V(col_3544).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V(col_3544).S("\" stop-opacity=\"0.1\"/></linearGradient>").End()));
}, 2, "", true)), "join", ref _mc3547[216], ((V)(""))));
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic527[118]);
SetC(N_24, "chrono", Fn((V _arrowThis3555, int _argc3548, V S_3554, V _a3551, V _a3552, V _a3553, V[] _rest3549) => {
return Lit(ref _sh[354], _ln[354], ((V)(60D)), ((V)(34D)), ((V)(1D)), Fn((V _arrowThis3563, int _argc3556, V P_3562, V _a3559, V _a3560, V _a3561, V[] _rest3557) => {
MC[] _mc3566 = _mc;
V o_3564 = default;
V R_3565 = default;
o_3564 = Arr();
R_3565 = Call(rng_40, V.Undef, ((V)("met")));
InvokeC(o_3564, "push", ref _mc3566[217], Call(box_12, V.Undef, ((V)((-12D))), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(5D)), ((V)(20D)), ((V)("#16161a")), Call(cer_35, V.Undef, Lit(ref _sh[343], _ln[343], ((V)(2D))))), Call(arcW_17, V.Undef, ((V)((-12D))), ((V)(5D)), ((V)(0D)), ((V)(7D)), ((V)(7D)), ((V)(1.2)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_30))), ((V)("#d4a548")), Call(mt_33, V.Undef, Lit(ref _sh[344], _ln[344], ((V)(20D))))), Call(cyl_13, V.Undef, ((V)((-12D))), ((V)(5D)), ((V)(0D)), ((V)(4.2)), ((V)(0.6)), ((V)("#6ac8ff")), Call(em_25, V.Undef, Lit(ref _sh[345], _ln[345], ((V)(16D))))));
InvokeC(o_3564, "push", ref _mc3566[218], Call(cyl_13, V.Undef, ((V)(15D)), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(3D)), ((V)("#3a2416")), Call(wd_34, V.Undef, Lit(ref _sh[346], _ln[346], ((V)(18D))))), Call(cyl_13, V.Undef, ((V)(15D)), ((V)(3D)), ((V)(0D)), ((V)(1.4)), ((V)(4D)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, Lit(ref _sh[347], _ln[347], ((V)(8D))))));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(5.4))), Arr(((V)((-3D))), ((V)(1.6)), ((V)(2D)), ((V)(3.8))), Arr(((V)(3.4)), ((V)(2.4)), ((V)((-1.6))), ((V)(3.6))), Arr(((V)(1D)), ((V)(4.4)), ((V)(1.6)), ((V)(3.4))), Arr(((V)((-2D))), ((V)(3.8)), ((V)((-2.4))), ((V)(3D))), Arr(((V)(2.6)), ((V)(0.4)), ((V)(3D)), ((V)(2.8)))), "forEach", ref _mc3566[220], Fn((V _arrowThis3582, int _argc3567, V _a3569, V _a3570, V _a3571, V _a3572, V[] _rest3568) => {
MC[] _mc3583 = _mc;
V dx_3575 = default;
V dy_3577 = default;
V dz_3579 = default;
V r_3581 = default;
{ V _t3573 = ListOf(_a3569);
{ V _t3574 = GetIdx(_t3573, 0D);
dx_3575 = _t3574; }
{ V _t3576 = GetIdx(_t3573, 1D);
dy_3577 = _t3576; }
{ V _t3578 = GetIdx(_t3573, 2D);
dz_3579 = _t3578; }
{ V _t3580 = GetIdx(_t3573, 3D);
r_3581 = _t3580; }
}
return PushC(o_3564, ref _mc3583[219], Call(ball_14, V.Undef, Add(((V)(15D)), dx_3575), Add(((V)(6D)), dy_3577), dz_3579, r_3581, ((V)("#4b4a4c")), Call(mt_33, V.Undef, Lit(ref _sh[348], _ln[348], ((V)(4D)), ((V)(9D)), ((V)(0.85))))));
}, 1, "", true));
Call(rep_38, V.Undef, ((V)(7D)), Fn((V _arrowThis3590, int _argc3584, V _a3586, V _a3587, V _a3588, V _a3589, V[] _rest3585) => {
MC[] _mc3591 = _mc;
return PushC(o_3564, ref _mc3591[221], Call(ball_14, V.Undef, ((V)((15D + ((ToNum(Call(R_3565, V.Undef)) - 0.5) * 9D)))), ((V)((8D + (ToNum(Call(R_3565, V.Undef)) * 6D)))), ((V)((3.4 + (ToNum(Call(R_3565, V.Undef)) * 1.6)))), ((V)((0.9 + (ToNum(Call(R_3565, V.Undef)) * 0.8)))), ((V)("#2e2d30")), Lit(ref _sh[349], _ln[349], ((V)(0.4)), ((V)(2D)), ((V)(8D)), ((V)(1D)), ((V)(0D)))));
}, 0, "", true));
return o_3564;
return default;
}, 1, "build", true), Arr(Lit(ref _sh[352], _ln[352], FnTup((V _arrowThis3599, int _argc3592, V P_3598, V _a3595, V _a3596, V _a3597, V[] _rest3593) => {
return new Tup(Call(ball_14, V.Undef, ((V)((-12D))), ((V)(14D)), ((V)(0D)), ((V)(5.4)), ((V)("#d5dde2")), Call(mt_33, V.Undef, Lit(ref _sh[350], _ln[350], ((V)(8D)), ((V)(18D)), ((V)(1D))))), Call(disc_18, V.Undef, ((V)((-12D))), ((V)(19.4)), ((V)(5D)), ((V)(3.2)), ((V)(0.3)), ((V)("#fffaf1")), Lit(ref _sh[351], _ln[351], ((V)(18D)), ((V)(1D)))));
}, 1, "build", true), Fn((V _arrowThis3608, int _argc3600, V p_3606, V s_3607, V _a3604, V _a3605, V[] _rest3601) => {
V k_3609 = default;
V q_3610 = default;
double R_3611 = 0;
V ring_3612 = default;
V r2_3613 = default;
k_3609 = Call(kOf_47, V.Undef, p_3606);
q_3610 = Call(p_3606, V.Undef, ((V)((-12D))), ((V)(19.4)), ((V)(0D)));
R_3611 = (9D * ToNum(k_3609));
ring_3612 = Fn((V _arrowThis3626, int _argc3614, V rx_3620, V ry_3621, V rot_3622, V col_3623, V[] _rest3615) => {
V w_3624 = default;
V d_3625 = default;
w_3624 = (_argc3614 > 4 ? _rest3615[0] : V.Undef);
d_3625 = (_argc3614 > 5 ? _rest3615[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"rotate(").V(rot_3622).S(")\"><ellipse rx=\"").V(Call(f1_23, V.Undef, rx_3620)).S("\" ry=\"").V(Call(f1_23, V.Undef, ry_3621)).S("\" fill=\"none\" stroke=\"#6a4a12\" stroke-width=\"").V(Call(f1_23, V.Undef, Add(w_3624, ((V)(0.5))))).S("\"/><ellipse rx=\"").V(Call(f1_23, V.Undef, rx_3620)).S("\" ry=\"").V(Call(f1_23, V.Undef, ry_3621)).S("\" fill=\"none\" stroke=\"").V(col_3623).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, w_3624)).S("\"/><ellipse rx=\"").V(Call(f1_23, V.Undef, rx_3620)).S("\" ry=\"").V(Call(f1_23, V.Undef, ry_3621)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_3624) * 0.3))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(rx_3620) * 0.8))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(rx_3620) * 5D))))).S("\" opacity=\"0.8\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((ToNum(rx_3620) * 6.3))))).End())), d_3625)).S("</ellipse></g>").End()));
}, 6, "", true);
r2_3613 = ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_3610)).S(")\">").V(Call(ring_3612, V.Undef, ((V)(R_3611)), ((V)((R_3611 * 0.32))), ((V)((-18D))), ((V)("#e8c25a")), ((V)((0.9 * ToNum(k_3609)))), ((V)(3D)))).S("<g>").S("<ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((R_3611 * 0.86))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((R_3611 * 0.86))))).S("\" fill=\"none\" stroke=\"#c9ced3\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_3609)))))).S("\">").V(Call(anS_52, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((R_3611 * 0.86))))).S(";").V(Call(f1_23, V.Undef, ((V)((R_3611 * 0.08))))).S(";").V(Call(f1_23, V.Undef, ((V)((R_3611 * 0.86))))).End())), ((V)(5D)))).S("</ellipse></g>").V(Call(ring_3612, V.Undef, ((V)((R_3611 * 1.12))), ((V)((R_3611 * 0.42))), ((V)(24D)), ((V)("#d4a548")), ((V)((0.7 * ToNum(k_3609)))), ((V)(4.4)))).S("<g transform=\"rotate(-18)\"><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)(R_3611)))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((R_3611 * 0.32))))).S("\" fill=\"none\" stroke=\"#3a2a10\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.25 * ToNum(k_3609)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((0.25 * ToNum(k_3609)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_3609)))))).S("\"/></g>").S("<line x1=\"0\" y1=\"0\" x2=\"0\" y2=\"").V(Call(f1_23, V.Undef, ((V)(((-2.4) * ToNum(k_3609)))))).S("\" stroke=\"#2c2d31\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_3609)))))).S("\" transform=\"translate(").V(Call(f1_23, V.Undef, ((V)(0D)))).S(" ").V(Call(f1_23, V.Undef, ((V)(0D)))).S(")\">").V(Call(at_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(6D)))).S("</line><line x1=\"0\" y1=\"0\" x2=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_3609)))))).S("\" y2=\"0\" stroke=\"#2c2d31\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.45 * ToNum(k_3609)))))).S("\">").V(Call(at_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(40D)))).S("</line></g>").End()));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-2.6) * ToNum(k_3609)))))).S(";0 0").End())), ((V)(3.2)))).V(s_3607).V(r2_3613).S("</g>").End()));
return default;
}, 2, "wrap", true))), Fn((V _arrowThis3634, int _argc3627, V c_3633, V _a3630, V _a3631, V _a3632, V[] _rest3628) => {
IC[] _ic3640 = _ic;
V p_3635 = default;
V q_3636 = default;
V k_3637 = default;
JsStrBuf f_3638 = null;
V g_3639 = default;
p_3635 = GetC(c_3633, "p", ref _ic3640[119]);
q_3636 = Call(p_3635, V.Undef, ((V)(15D)), ((V)(9D)), ((V)(5.4)));
k_3637 = GetC(c_3633, "k", ref _ic3640[120]);
f_3638 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_3636)).S(") scale(").V(Call(f1_23, V.Undef, k_3637)).S(")\"><path d=\"M-2.6 -2.4L2.8 -3L3.2 2.2L-2.2 2.8Z\" fill=\"#c9ced3\" stroke=\"#6b6f7a\" stroke-width=\"0.3\"/><path d=\"M-2 -2L2.6 2M-1 -2.6L3 1M-2.4 0L0.6 2.6M-2.2 1.6L2.6 -2.2M-0.6 2.6L3 -0.6M-2.6 -1L0.6 -2.8\" stroke=\"#8a8f96\" stroke-width=\"0.22\"/></g>").End());
g_3639 = Call(p_3635, V.Undef, ((V)((-12D))), ((V)(5.6)), ((V)(0D)));
f_3638.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_3635, ((V)(5.6)), ((V)((-12D))), ((V)(0D)))).S("\"><ellipse rx=\"5\" ry=\"5\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.5\">").V(Call(an_51, V.Undef, ((V)("rx")), ((V)("3;8")), ((V)(1.8)))).V(Call(an_51, V.Undef, ((V)("ry")), ((V)("3;8")), ((V)(1.8)))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(1.8)))).S("</ellipse></g>");
Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis3648, int _argc3641, V i_3647, V _a3644, V _a3645, V _a3646, V[] _rest3642) => {
Tup s_3649 = default;
s_3649 = CallT(p_3635, V.Undef, ((V)((15D + ((ToNum(i_3647) - 1D) * 3D)))), ((V)((10D + (ToNum(i_3647) * 1.6)))), ((V)(4D)));
f_3638.S("<circle cx=\"").V(Call(f1_23, V.Undef, s_3649.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, s_3649.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_3637)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(2.4)), ((V)(((-ToNum(i_3647)) * 0.8))))).S("</circle>");
return default;
}, 1, "", true));
return Lit(ref _sh[353], _ln[353], ((V)(f_3638.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic527[121]);
SetC(N_24, "artBooks", Fn((V _arrowThis3657, int _argc3650, V S_3656, V _a3653, V _a3654, V _a3655, V[] _rest3651) => {
V BKS_3658 = default;
BKS_3658 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(5.2)), ((V)(30D)), ((V)("#2f4870")), ((V)("MODERN ART"))), Arr(((V)((-1.6))), ((V)(5.2)), ((V)(31D)), ((V)(4.6)), ((V)(26D)), ((V)("#7f2030")), ((V)("BAUHAUS"))), Arr(((V)(1.2)), ((V)(9.8)), ((V)(27D)), ((V)(4D)), ((V)(22D)), ((V)("#1f4f3e")), ((V)("MATISSE"))));
return Lit(ref _sh[366], _ln[366], ((V)(52D)), ((V)(40D)), ((V)(1D)), ((V)(14D)), Fn((V _arrowThis3666, int _argc3659, V P_3665, V _a3662, V _a3663, V _a3664, V[] _rest3660) => {
MC[] _mc3692 = _mc;
V o_3667 = default;
double y_3668 = 0;
double mx_3669 = 0;
double mz_3670 = 0;
o_3667 = Arr();
InvokeC(BKS_3658, "forEach", ref _mc3692[223], Fn((V _arrowThis3690, int _argc3671, V _a3673, V _a3674, V _a3675, V _a3676, V[] _rest3672) => {
MC[] _mc3691 = _mc;
V dx_3679 = default;
V y_3681 = default;
V w_3683 = default;
V t_3685 = default;
V d_3687 = default;
V col_3689 = default;
{ V _t3677 = ListOf(_a3673);
{ V _t3678 = GetIdx(_t3677, 0D);
dx_3679 = _t3678; }
{ V _t3680 = GetIdx(_t3677, 1D);
y_3681 = _t3680; }
{ V _t3682 = GetIdx(_t3677, 2D);
w_3683 = _t3682; }
{ V _t3684 = GetIdx(_t3677, 3D);
t_3685 = _t3684; }
{ V _t3686 = GetIdx(_t3677, 4D);
d_3687 = _t3686; }
{ V _t3688 = GetIdx(_t3677, 5D);
col_3689 = _t3688; }
}
InvokeC(o_3667, "push", ref _mc3691[222], Call(box_12, V.Undef, dx_3679, y_3681, ((V)(0D)), w_3683, ((V)(0.9)), d_3687, col_3689, Call(fb_36, V.Undef, Lit(ref _sh[355], _ln[355], ((V)(0.6)), ((V)(0D))))), Call(box_12, V.Undef, Add(dx_3679, ((V)(0.6))), Add(y_3681, ((V)(0.9))), ((V)((-0.4))), ((V)((ToNum(w_3683) - 2.4))), ((V)((ToNum(t_3685) - 1.8))), ((V)((ToNum(d_3687) - 2.4))), ((V)("#f6efe0")), Call(pt_37, V.Undef, Lit(ref _sh[356], _ln[356], ((V)(0.3))))), Call(box_12, V.Undef, dx_3679, ((V)((ToNum(Add(y_3681, t_3685)) - 0.9))), ((V)(0D)), w_3683, ((V)(0.9)), d_3687, col_3689, Call(fb_36, V.Undef, Lit(ref _sh[357], _ln[357], ((V)(0.6)), ((V)(0D))))), Call(box_12, V.Undef, dx_3679, y_3681, ((V)(((ToNum(d_3687) / 2D) - 0.7))), w_3683, t_3685, ((V)(1.4)), Call(shade_21, V.Undef, col_3689, ((V)(0.92))), Call(fb_36, V.Undef, Lit(ref _sh[358], _ln[358], ((V)(0.7)), ((V)(0D))))));
return default;
}, 1, "", true));
y_3668 = 13.8;
mx_3669 = (-2D);
mz_3670 = (-3D);
InvokeC(o_3667, "push", ref _mc3692[224], Call(arcW_17, V.Undef, ((V)(mx_3669)), ((V)(y_3668)), ((V)(mz_3670)), ((V)(6.4)), ((V)(6.4)), ((V)(1.3)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_30))), ((V)("#d4a548")), Call(mt_33, V.Undef, Lit(ref _sh[359], _ln[359], ((V)(24D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(mx_3669)), ((V)((y_3668 + 0.3))), ((V)(mz_3670)), ((V)(5.2)), ((V)(0.7)), ((V)("#dff2fb")), Call(cer_35, V.Undef, Lit(ref _sh[360], _ln[360], ((V)(22D)), ((V)(0.4))))), Call(solid_11, V.Undef, Lit(ref _sh[361], _ln[361], ((V)("x")), ((V)("el")), Arr(((V)((mz_3670 + 1.6))), ((V)((y_3668 + 0.9)))), ((V)(1.1)), ((V)(1.1)), ((V)(10D)), Arr(Arr(((V)((mx_3669 + 6.2))), ((V)(0D)), ((V)(0.9))), Arr(((V)((mx_3669 + 9D))), ((V)(0D)), ((V)(1D)))), ((V)("#d4a548")), ((V)("metal")), ((V)(1D)))), Call(solid_11, V.Undef, Lit(ref _sh[362], _ln[362], ((V)("x")), ((V)("el")), Arr(((V)((mz_3670 + 2.4))), ((V)((y_3668 + 1D)))), ((V)(1.5)), ((V)(1.5)), ((V)(12D)), Arr(Arr(((V)((mx_3669 + 9D))), ((V)(0D)), ((V)(1D))), Arr(((V)((mx_3669 + 19D))), ((V)(0D)), ((V)(1.1))), Arr(((V)((mx_3669 + 20D))), ((V)(0D)), ((V)(0.7)))), ((V)("#3a2416")), ((V)("wood")), ((V)(1D)))));
InvokeC(o_3667, "push", ref _mc3692[225], Call(box_12, V.Undef, ((V)((-8D))), ((V)(9.6)), ((V)(12.9)), ((V)(1.6)), ((V)(0.3)), ((V)(4D)), ((V)("#c8303a")), Lit(ref _sh[363], _ln[363], ((V)(0D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)((-8D))), ((V)(5.2)), ((V)(14.6)), ((V)(1.6)), ((V)(4.6)), ((V)(0.3)), ((V)("#c8303a")), Lit(ref _sh[364], _ln[364], ((V)(0D)), ((V)(1D)))));
return o_3667;
return default;
}, 1, "build", true), Fn((V _arrowThis3700, int _argc3693, V c_3699, V _a3696, V _a3697, V _a3698, V[] _rest3694) => {
MC[] _mc3736 = _mc;
IC[] _ic3704 = _ic;
V p_3701 = default;
JsStrBuf f_3702 = null;
V q_3703 = default;
p_3701 = GetC(c_3699, "p", ref _ic3704[122]);
f_3702 = new JsStrBuf("");
InvokeC(BKS_3658, "forEach", ref _mc3736[226], Fn((V _arrowThis3726, int _argc3705, V _a3707, V _a3708, V _a3709, V _a3710, V[] _rest3706) => {
JsStrBuf pl_3727 = null;
V dx_3713 = default;
V y_3715 = default;
V w_3717 = default;
V t_3719 = default;
V d_3721 = default;
V col_3723 = default;
V title_3725 = default;
{ V _t3711 = ListOf(_a3707);
{ V _t3712 = GetIdx(_t3711, 0D);
dx_3713 = _t3712; }
{ V _t3714 = GetIdx(_t3711, 1D);
y_3715 = _t3714; }
{ V _t3716 = GetIdx(_t3711, 2D);
w_3717 = _t3716; }
{ V _t3718 = GetIdx(_t3711, 3D);
t_3719 = _t3718; }
{ V _t3720 = GetIdx(_t3711, 4D);
d_3721 = _t3720; }
{ V _t3722 = GetIdx(_t3711, 5D);
col_3723 = _t3722; }
{ V _t3724 = GetIdx(_t3711, 6D);
title_3725 = _t3724; }
}
f_3702.S("<g transform=\"").V(Call(plane_44, V.Undef, p_3701, ((V)(((ToNum(d_3721) / 2D) + 0.75))), Add(y_3715, t_3719), ((V)((ToNum(dx_3713) - (ToNum(w_3717) / 2D)))))).S("\"><rect x=\"1\" y=\"0.5\" width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_3717) - 2D))))).S("\" height=\"0.35\" fill=\"#e2b14a\"/><rect x=\"1\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(t_3719) - 0.85))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_3717) - 2D))))).S("\" height=\"0.35\" fill=\"#e2b14a\"/><text x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_3717) / 2D))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(t_3719) / 2D) + 1.05))))).S("\" text-anchor=\"middle\" font-family=\"Georgia, 'Times New Roman', serif\" font-weight=\"700\" font-size=\"").V(Call(f1_23, V.Undef, ((V)(Min(2.8, (ToNum(t_3719) * 0.62)))))).S("\" letter-spacing=\"0.4\" fill=\"#f2d27a\">").V(title_3725).S("</text></g>");
pl_3727 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis3735, int _argc3728, V j_3734, V _a3731, V _a3732, V _a3733, V[] _rest3729) => {
return ((V)(pl_3727.S("<path d=\"M0 ").V(Call(f1_23, V.Undef, ((V)((1.1 + ((ToNum(j_3734) * (ToNum(t_3719) - 2.2)) / 4D)))))).S("H").V(Call(f1_23, V.Undef, ((V)((ToNum(d_3721) - 3D))))).S("\" stroke=\"#d8ccb2\" stroke-width=\"0.18\"/>").Str));
}, 1, "", true));
f_3702.S("<g transform=\"").V(Call(planeX_45, V.Undef, p_3701, ((V)((ToNum(Add(dx_3713, ((V)((ToNum(w_3717) / 2D))))) - 1.15))), ((V)((ToNum(Add(y_3715, t_3719)) - 0.9))), ((V)((((-ToNum(d_3721)) / 2D) + 1D))))).S("\">").S(pl_3727.Str).S("</g>");
return default;
}, 1, "", true));
q_3703 = Call(p_3701, V.Undef, ((V)((-3.5))), ((V)(14.6)), ((V)((-4D))));
f_3702.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_3703)).S(")\"><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-3D) * ToNum(GetC(c_3699, "k", ref _ic3704[123]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-0.6) * ToNum(GetC(c_3699, "k", ref _ic3704[124]))))))).S("Q").V(Call(f1_23, V.Undef, ((V)(((-1D) * ToNum(GetC(c_3699, "k", ref _ic3704[125]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-2.6) * ToNum(GetC(c_3699, "k", ref _ic3704[126]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(GetC(c_3699, "k", ref _ic3704[127]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-1.8) * ToNum(GetC(c_3699, "k", ref _ic3704[128]))))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(GetC(c_3699, "k", ref _ic3704[129]))))))).S("\" opacity=\"0.8\"/></g>");
return Lit(ref _sh[365], _ln[365], ((V)(f_3702.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic527[130]);
SetC(N_24, "microClean", Fn((V _arrowThis3744, int _argc3737, V S_3743, V _a3740, V _a3741, V _a3742, V[] _rest3738) => {
return Lit(ref _sh[385], _ln[385], ((V)(56D)), ((V)(48D)), Fn((V _arrowThis3752, int _argc3745, V P_3751, V _a3748, V _a3749, V _a3750, V[] _rest3746) => {
MC[] _mc3769 = _mc;
V o_3753 = default;
V BEE_3754 = default;
V SS_3755 = default;
o_3753 = Arr();
BEE_3754 = ((V)("#d6a46a"));
SS_3755 = ((V)("#c9cdd2"));
InvokeC(Arr(Arr(((V)((-13D))), ((V)((-10D)))), Arr(((V)(13D)), ((V)((-10D)))), Arr(((V)((-13D))), ((V)(10D))), Arr(((V)(13D)), ((V)(10D)))), "forEach", ref _mc3769[228], Fn((V _arrowThis3767, int _argc3756, V _a3758, V _a3759, V _a3760, V _a3761, V[] _rest3757) => {
MC[] _mc3768 = _mc;
V x_3764 = default;
V z_3766 = default;
{ V _t3762 = ListOf(_a3758);
{ V _t3763 = GetIdx(_t3762, 0D);
x_3764 = _t3763; }
{ V _t3765 = GetIdx(_t3762, 1D);
z_3766 = _t3765; }
}
return PushC(o_3753, ref _mc3768[227], Call(cyl_13, V.Undef, x_3764, ((V)(0D)), z_3766, ((V)(1.9)), ((V)(38D)), BEE_3754, Call(wd_34, V.Undef, Lit(ref _sh[367], _ln[367], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(38D)), ((V)(0D)), ((V)(1.1))))))));
}, 1, "", true));
InvokeC(o_3753, "push", ref _mc3769[229], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(12D)), ((V)((-10D))), ((V)(26D)), ((V)(2.2)), ((V)(2.2)), BEE_3754, Call(wd_34, V.Undef, Lit(ref _sh[368], _ln[368], ((V)(0.8))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(10D)), ((V)(26D)), ((V)(2.2)), ((V)(2.2)), BEE_3754, Call(wd_34, V.Undef, Lit(ref _sh[369], _ln[369], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((-13D))), ((V)(16D)), ((V)(0D)), ((V)(2.2)), ((V)(2.2)), ((V)(20D)), BEE_3754, Call(wd_34, V.Undef, Lit(ref _sh[370], _ln[370], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(13D)), ((V)(16D)), ((V)(0D)), ((V)(2.2)), ((V)(2.2)), ((V)(20D)), BEE_3754, Call(wd_34, V.Undef, Lit(ref _sh[371], _ln[371], ((V)(0.8))))));
PushC(o_3753, ref _mc3769[230], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(20D)), ((V)(3.4)), BEE_3754, Call(wd_34, V.Undef, Lit(ref _sh[372], _ln[372], ((V)(16D)), ((V)(26D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.97))), Arr(((V)(2.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(0.96))))))));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-11D)))), Arr(((V)(17D)), ((V)((-11D)))), Arr(((V)((-17D))), ((V)(11D))), Arr(((V)(17D)), ((V)(11D)))), "forEach", ref _mc3769[232], Fn((V _arrowThis3781, int _argc3770, V _a3772, V _a3773, V _a3774, V _a3775, V[] _rest3771) => {
MC[] _mc3782 = _mc;
V x_3778 = default;
V z_3780 = default;
{ V _t3776 = ListOf(_a3772);
{ V _t3777 = GetIdx(_t3776, 0D);
x_3778 = _t3777; }
{ V _t3779 = GetIdx(_t3776, 1D);
z_3780 = _t3779; }
}
return PushC(o_3753, ref _mc3782[231], Call(cyl_13, V.Undef, x_3778, ((V)(41.4)), z_3780, ((V)(1.4)), ((V)(1D)), ((V)("#1d1d20")), Lit(ref _sh[373], _ln[373], ((V)(8D)))));
}, 1, "", true));
Invoke(o_3753, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(42.4)), ((V)(0D)), ((V)(44D)), ((V)(25D)), ((V)(30D)), SS_3755, Call(mt_33, V.Undef, Lit(ref _sh[374], _ln[374], ((V)(2.5)), ((V)(0D))))), Call(slab_15, V.Undef, ((V)((-6D))), ((V)(44.6)), ((V)(15.3)), ((V)(29D)), ((V)(20.6)), ((V)(0.6)), ((V)("#16181c")), Call(cer_35, V.Undef, Lit(ref _sh[375], _ln[375], ((V)(2D))))), Call(slab_15, V.Undef, ((V)((-7D))), ((V)(47D)), ((V)(15.75)), ((V)(22D)), ((V)(15D)), ((V)(0.3)), ((V)("#2a2010")), Lit(ref _sh[376], _ln[376], ((V)(1.4)), ((V)(1D)))), Call(slab_15, V.Undef, ((V)(14.6)), ((V)(44.6)), ((V)(15.3)), ((V)(10.4)), ((V)(20.6)), ((V)(0.6)), ((V)("#1d1f24")), Call(cer_35, V.Undef, Lit(ref _sh[377], _ln[377], ((V)(1.4))))), Call(box_12, V.Undef, ((V)(8D)), ((V)(46D)), ((V)(16.4)), ((V)(1.4)), ((V)(16D)), ((V)(1.4)), ((V)("#e3e7eb")), Call(mt_33, V.Undef, Lit(ref _sh[378], _ln[378], ((V)(0.6)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(8D)), ((V)(46D)), ((V)(15.6)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, Lit(ref _sh[379], _ln[379], ((V)(0.2))))), Call(box_12, V.Undef, ((V)(8D)), ((V)(61D)), ((V)(15.6)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, Lit(ref _sh[380], _ln[380], ((V)(0.2))))));
PushC(o_3753, ref _mc3769[233], Call(slab_15, V.Undef, ((V)(14.6)), ((V)(59D)), ((V)(15.7)), ((V)(8D)), ((V)(3.6)), ((V)(0.3)), ((V)("#0a1a14")), Lit(ref _sh[381], _ln[381], ((V)(0.6)), ((V)(1D)))));
Call(rep_38, V.Undef, ((V)(9D)), Fn((V _arrowThis3790, int _argc3783, V i_3789, V _a3786, V _a3787, V _a3788, V[] _rest3784) => {
MC[] _mc3791 = _mc;
return PushC(o_3753, ref _mc3791[234], Call(slab_15, V.Undef, ((V)((12D + ((ToNum(i_3789) % 3D) * 2.6)))), ((V)((47.6 + (System.Math.Floor((ToNum(i_3789) / 3D)) * 3D)))), ((V)(15.75)), ((V)(1.8)), ((V)(1.8)), ((V)(0.3)), ((V)((SEqN(i_3789, 8D) ? "#4fc86a" : "#3a3d44"))), Lit(ref _sh[382], _ln[382], ((V)(0.6)), ((V)(1D)))));
}, 1, "", true));
PushC(o_3753, ref _mc3769[235], Call(cyl_13, V.Undef, ((V)(14.6)), ((V)(56.6)), ((V)(15.6)), ((V)(1.6)), ((V)(0.4)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, Lit(ref _sh[383], _ln[383], ((V)(12D))))));
return o_3753;
return default;
}, 1, "build", true), Fn((V _arrowThis3799, int _argc3792, V c_3798, V _a3795, V _a3796, V _a3797, V[] _rest3793) => {
IC[] _ic3803 = _ic;
V p_3800 = default;
JsStrBuf f_3801 = null;
JsStrBuf v_3802 = null;
p_3800 = GetC(c_3798, "p", ref _ic3803[131]);
f_3801 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_3800, ((V)(15.95)), ((V)(62D)), ((V)((-18D))))).S("\"><rect width=\"22\" height=\"15\" rx=\"1.4\" fill=\"url(#mwin)\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.75")), ((V)(2D)))).S("</rect><g transform=\"translate(11 9.6)\"><ellipse rx=\"6.5\" ry=\"1.4\" fill=\"#ffffff\" opacity=\"0.35\"/><g>").V(Call(atS_55, V.Undef, ((V)("scale")), ((V)("1 1;0.55 1;1 1")), ((V)(2.6)))).S("<path d=\"M-3.2 0L-2.6 -5.2Q0 -6.4 2.6 -5.2L3.2 0Z\" fill=\"#f4ecd8\" stroke=\"#c8b48a\" stroke-width=\"0.3\"/><rect x=\"-2.4\" y=\"-3.6\" width=\"4.8\" height=\"1.4\" fill=\"#d9363b\"/></g></g><rect width=\"22\" height=\"15\" rx=\"1.4\" fill=\"url(#p3glass)\" opacity=\"0.6\"/></g>").End());
f_3801.S("<g transform=\"").V(Call(plane_44, V.Undef, p_3800, ((V)(15.9)), ((V)(62.6)), ((V)(10.6)))).S("\"><text x=\"4\" y=\"2.6\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"2.6\" fill=\"#7fe8a0\">1:30").V(Call(anD_53, V.Undef, ((V)("opacity")), ((V)("1;0.4")), ((V)(1D)))).S("</text></g>");
v_3802 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis3811, int _argc3804, V i_3810, V _a3807, V _a3808, V _a3809, V[] _rest3805) => {
return ((V)(v_3802.S("<path d=\"M").N((3D + (ToNum(i_3810) * 3.6))).S(" 3V14\" stroke=\"#8a9096\" stroke-width=\"0.7\"/>").Str));
}, 1, "", true));
f_3801.S("<g transform=\"").V(Call(planeX_45, V.Undef, p_3800, ((V)(22.1)), ((V)(64D)), ((V)((-10D))))).S("\">").S(v_3802.Str).S("</g>");
return Lit(ref _sh[384], _ln[384], ((V)(JsStrBuf.Begin().V(PATS_60).S("<radialGradient id=\"mwin\" cx=\"50%\" cy=\"55%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffe6a0\"/><stop offset=\"0.7\" stop-color=\"#e8a84a\"/><stop offset=\"1\" stop-color=\"#5a3a14\"/></radialGradient>").End())), ((V)(f_3801.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic527[132]);
px_82 = FnTup((V _arrowThis3820, int _argc3812, V u_3818, V v_3819, V _a3816, V _a3817, V[] _rest3813) => {
return new Tup(((V)(((14D - (14D * ToNum(v_3819))) + ((52D + (28D * ToNum(v_3819))) * ToNum(u_3818))))), ((V)((ToNum(v_3819) * 56D))));
}, 2, "", true);
PU_83 = Fn((V _arrowThis3829, int _argc3821, V u_3827, V v_3828, V _a3825, V _a3826, V[] _rest3822) => {
return Call(P2_42, V.Undef, Call(px_82, V.Undef, u_3827, v_3828));
}, 2, "", true);
NEO_88 = Arr(((V)("#ff3fb4")), ((V)("#a64dff")), ((V)("#3f8cff")), ((V)("#2fe0ff")), ((V)("#3fff9a")), ((V)("#ffe23f")), ((V)("#ff8a2f")));
SURF3_91 = Lit(ref _sh[386], _ln[386], concreteFloor_84, obsidianWall_85, trackLight_86, auroraHalo_87, blackWall_89, blackLedFloor_90);
draw2_92 = GetC(RD_8, "draw", ref _ic527[133]);
SetC(RD_8, "draw", Fn((V _arrowThis3838, int _argc3830, V r_3836, V o_3837, V _a3834, V _a3835, V[] _rest3831) => {
MC[] _mc3850 = _mc;
IC[] _ic3840 = _ic;
V res_3839 = default;
res_3839 = Call(draw2_92, V.Undef, r_3836, o_3837);
if (Truthy(((!(Truthy(res_3839)) ? V.True : V.False) is var _t3841 && Truthy(_t3841) ? _t3841 : GetC(res_3839, "_p3", ref _ic3840[134])))) {
return res_3839;
}
SetC(res_3839, "_p3", ((V)(1D)), ref _ic3840[135]);
try {
V f_3842 = default;
f_3842 = (GetC(r_3836, "s3", ref _ic3840[136]) is var _t3843 && !Truthy(_t3843) ? _t3843 : GetK(SURF3_91, GetC(r_3836, "s3", ref _ic3840[137])));
if (Truthy(((f_3842 is var _t3844 && !Truthy(_t3844) ? _t3844 : GetC(res_3839, "surf", ref _ic3840[138])) is var _t3845 && !Truthy(_t3845) ? _t3845 : GetC(res_3839, "vb", ref _ic3840[139])))) {
V v_3846 = default;
double k_3847 = 0;
V tx_3848 = default;
V ty_3849 = default;
v_3846 = InvokeC(InvokeC(GetC(res_3839, "vb", ref _ic3840[141]), "split", ref _mc3850[236], ((V)(" "))), "map", ref _mc3850[237], GV("Number", ref _ic3840[140]));
k_3847 = Min((ToNum(GetI(v_3846, 2)) / 80D), (ToNum(GetI(v_3846, 3)) / 56D));
tx_3848 = Add(GetI(v_3846, 0), ((V)(((ToNum(GetI(v_3846, 2)) - (80D * k_3847)) / 2D))));
ty_3849 = Add(GetI(v_3846, 1), ((V)(((ToNum(GetI(v_3846, 3)) - (56D * k_3847)) / 2D))));
SetC(res_3839, "svg", InvokeC(RD_8, "svgDoc", ref _mc3850[238], GetC(res_3839, "vb", ref _ic3840[142]), Arr(), ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H725(ToNum(tx_3848))).S(" ").N(H725(ToNum(ty_3849))).S(") scale(").N(H725(k_3847)).S(")\">").V(Call(f_3842, V.Undef)).S("</g>").End()))), ref _ic3840[143]);
SetC(res_3839, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic3840[146]), V.Undef, GetC(res_3839, "svg", ref _ic3840[145]))).End())), ref _ic3840[147]);
}
} catch (System.Exception _ex3851) {
V e_3852 = default;
e_3852 = Caught(_ex3851);
InvokeC(GV("console", ref _ic3840[149]), "warn", ref _mc3850[239], ((V)("reno plus3")), GetC(r_3836, "id", ref _ic3840[148]), e_3852);
}
return res_3839;
return default;
}, 2, "", true), ref _ic527[150]);
LEATHER_93 = Arr(Lit(ref _sh[387], _ln[387], ((V)("Midnight Black")), ((V)("#2a2a30"))), Lit(ref _sh[388], _ln[388], ((V)("Cognac")), ((V)("#9a4f26"))), Lit(ref _sh[389], _ln[389], ((V)("Oxblood")), ((V)("#6e2a24"))), Lit(ref _sh[390], _ln[390], ((V)("Ivory")), ((V)("#e4dccb"))));
BOUC_94 = Arr(Lit(ref _sh[391], _ln[391], ((V)("Cream Boucl\u00e9")), ((V)("#ece5d6"))), Lit(ref _sh[392], _ln[392], ((V)("Oat Boucl\u00e9")), ((V)("#d9cbb0"))), Lit(ref _sh[393], _ln[393], ((V)("Sage Boucl\u00e9")), ((V)("#b8c4a8"))), Lit(ref _sh[394], _ln[394], ((V)("Taupe Boucl\u00e9")), ((V)("#c2b4a4"))));
SetC(RD_8, "SET3", Lit(ref _sh[426], _ln[426], Lit(ref _sh[395], _ln[395], ((V)("qHolo")), ((V)("Live hologram")), ((V)("A lens stack and three satellite emitters project a spinning planet and a film-strip ring. The platform rocks on four 4DX motion nodes."))), Lit(ref _sh[396], _ln[396], ((V)("reelSculpt")), ((V)("Spinning reels")), ((V)("Two holographic film reels float and spin above a wall emitter, with film running between them."))), Lit(ref _sh[397], _ln[397], ((V)("obsidian")), ((V)("Twinkling stars"))), Lit(ref _sh[398], _ln[398], ((V)("neonShow")), ((V)("Flickering neon"))), Lit(ref _sh[399], _ln[399], ((V)("aurora")), ((V)("Live aurora"))), Lit(ref _sh[400], _ln[400], ((V)("track")), ((V)("Dimming spots"))), Lit(ref _sh[401], _ln[401], ((V)("sphereAudio")), ((V)("Plasma arcs")), ((V)("Three glass spheres float over magnetic bases, with plasma arcs crackling inside."))), Lit(ref _sh[402], _ln[402], ((V)("vipPods")), LEATHER_93, ((V)("Motion sync")), ((V)("Three reclining leather pods on motion actuators, with lit consoles and cup holders between them."))), Lit(ref _sh[403], _ln[403], ((V)("vault"))), Lit(ref _sh[404], _ln[404], ((V)("awardSet"))), Lit(ref _sh[405], _ln[405], ((V)("smartConsole")), ((V)("Chilled"))), Lit(ref _sh[406], _ln[406], ((V)("robButler")), ((V)("Rolls around"))), Lit(ref _sh[407], _ln[407], ((V)("microClean"))), Lit(ref _sh[408], _ln[408], ((V)("concrete"))), Lit(ref _sh[410], _ln[410], ((V)("chester")), Lit(ref _sh[409], _ln[409], ((V)(3D)), ((V)("#4a2c1a")))), Lit(ref _sh[412], _ln[412], ((V)("chester")), Lit(ref _sh[411], _ln[411], ((V)(4D)), ((V)(1D)))), Lit(ref _sh[414], _ln[414], ((V)("chester")), Lit(ref _sh[413], _ln[413], ((V)(3D)), ((V)(1D)), ((V)("#3a2416")))), Lit(ref _sh[416], _ln[416], ((V)("chester")), Lit(ref _sh[415], _ln[415], ((V)(3D)), ((V)("channel")), ((V)(1D)), ((V)("#f2efea")), ((V)("#c9a35a")))), Lit(ref _sh[418], _ln[418], ((V)("cloudPit")), Lit(ref _sh[417], _ln[417], ((V)(5D))), BOUC_94), Lit(ref _sh[419], _ln[419], ((V)("library"))), Lit(ref _sh[420], _ln[420], ((V)("archBook"))), Lit(ref _sh[421], _ln[421], ((V)("coneHearth"))), Lit(ref _sh[422], _ln[422], ((V)("shearChair")), NewObj(0).V), Lit(ref _sh[423], _ln[423], ((V)("archiveWall")), ((V)("Robot arm"))), Lit(ref _sh[424], _ln[424], ((V)("chrono")), ((V)("Levitating"))), Lit(ref _sh[425], _ln[425], ((V)("artBooks")))), ref _ic527[151]);
edit2_95 = GetC(RD_8, "edit", ref _ic527[152]);
ADD3_96 = Arr(Arr(((V)(113D)), ((V)(1D)), ((V)("Wall Surface")), ((V)("Matte Black Club Walls")), ((V)("blackWall")), ((V)("A deep matte black wall that makes every light in the room pop."))), Arr(((V)(114D)), ((V)(2D)), ((V)("Floor Surface")), ((V)("Black LED Light-Up Dance Floor")), ((V)("blackLed")), ((V)("A black floor with a light-up LED tile grid set 10 px in from every edge. The tiles cycle through neon colours in a wave."))));
SetC(RD_8, "edit", Fn((V _arrowThis3860, int _argc3853, V rows_3859, V _a3856, V _a3857, V _a3858, V[] _rest3854) => {
MC[] _mc3871 = _mc;
V R_3861 = default;
R_3861 = InvokeC(Call(edit2_95, V.Undef, rows_3859), "map", ref _mc3871[240], Fn((V _arrowThis3869, int _argc3862, V r_3868, V _a3865, V _a3866, V _a3867, V[] _rest3863) => {
IC[] _ic3870 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET3", ref _ic3870[155]), GetC(r_3868, "id", ref _ic3870[156]))) ? Object_assign(NewObj(0).V, r_3868, GetK(GetC(RD_8, "SET3", ref _ic3870[153]), GetC(r_3868, "id", ref _ic3870[154]))) : r_3868);
}, 1, "", true));
InvokeC(ADD3_96, "forEach", ref _mc3871[243], Fn((V _arrowThis3891, int _argc3872, V _a3874, V _a3875, V _a3876, V _a3877, V[] _rest3873) => {
MC[] _mc3902 = _mc;
V b_3892 = default;
V num_3880 = default;
V slot_3882 = default;
V slotName_3884 = default;
V name_3886 = default;
V s3_3888 = default;
V note_3890 = default;
{ V _t3878 = ListOf(_a3874);
{ V _t3879 = GetIdx(_t3878, 0D);
num_3880 = _t3879; }
{ V _t3881 = GetIdx(_t3878, 1D);
slot_3882 = _t3881; }
{ V _t3883 = GetIdx(_t3878, 2D);
slotName_3884 = _t3883; }
{ V _t3885 = GetIdx(_t3878, 3D);
name_3886 = _t3885; }
{ V _t3887 = GetIdx(_t3878, 4D);
s3_3888 = _t3887; }
{ V _t3889 = GetIdx(_t3878, 5D);
note_3890 = _t3889; }
}
b_3892 = InvokeC(rows_3859, "find", ref _mc3902[241], Fn((V _arrowThis3900, int _argc3893, V r_3899, V _a3896, V _a3897, V _a3898, V[] _rest3894) => {
IC[] _ic3901 = _ic;
return (((SEqS(GetC(r_3899, "room", ref _ic3901[157]), "CLB") && SEqN(GetC(r_3899, "tier", ref _ic3901[158]), 3D)) && SEq(GetC(r_3899, "slot", ref _ic3901[159]), slot_3882)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(b_3892)) {
PushC(R_3861, ref _mc3902[242], Object_assign(NewObj(0).V, b_3892, Lit(ref _sh[427], _ln[427], ((V)(JsStrBuf.Begin().S("CLB-").V(num_3880).End())), slotName_3884, name_3886, s3_3888, note_3890, ((V)(1D))), (SEqS(s3_3888, "blackLed") ? Lit(ref _sh[428], _ln[428], ((V)("Live LED"))) : NewObj(0).V)));
}
return default;
}, 1, "", true));
return R_3861;
return default;
}, 1, "", true), ref _ic527[160]);
Object_assign(RD_8, Lit(ref _sh[430], _ln[430], ((V)(1D)), Lit(ref _sh[429], _ln[429], rep_38, rng_40, n4_41, P2_42, mtx_43, plane_44, planeX_45, planeH_46, kOf_47, an_51, anS_52, at_54, atS_55, BLUR_56, bbOf_57, tex_59, PATS_60, mt_33, wd_34, cer_35, fb_36, pt_37, throwP_68, seatC_67)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
