// reno-plus27.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus27_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;
        static System.Text.RegularExpressions.Regex RX4;
        static System.Text.RegularExpressions.Regex RX5;
        // gk (reno-plus27.js:220), called directly
        static double H782(double u_758, double t_759) { return Max(0D, (1D - Hypot(((u_758 - 0.18) / 0.26), ((t_759 - 0.72) / 0.45)))); }
        // gv (reno-plus27.js:12), called directly
        static double H1502(double t_1492) { return (t_1492 * (0.7 + (0.3 * t_1492))); }
        // wk (reno-plus27.js:12), called directly
        static double H1503(double v_1484) { return ((52D + (28D * v_1484)) / 80D); }
        // sm (reno-plus27.js:901), called directly
        static double H4069(double x_4065) { return ((x_4065 * x_4065) * (3D - (2D * x_4065))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("<ellipse[^>]*\\/>", "g");
RX1 = JsRegExp.Compile("<circle[^>]*\\/>", "");
RX2 = JsRegExp.Compile("\"", "g");
RX3 = JsRegExp.Compile(">", "g");
RX4 = JsRegExp.Compile("<", "g");
RX5 = JsRegExp.Compile("&", "g");
_ic = NewIC(472);
_mc = NewMC(604);
_sh = new Shape[372];
_ln = new string[][] {
new string[] { "10,7", "2,3", "5,0", "0,6" },
new string[] { "x", "y", "z", "q" },
new string[] { "x", "y" },
new string[] { "x", "y" },
new string[] { "x", "y" },
new string[] { "x", "y", "z", "q" },
new string[] { "acou", "bead", "pots", "tray", "onyx" },
new string[] { "acou", "bead", "pots", "tray", "onyx" },
new string[] { "acou", "bead", "pots", "tray", "onyx" },
new string[] { "acou", "bead", "pots", "tray", "onyx" },
new string[] { "mat", "tpat", "gl", "olw", "olo", "olc", "edge" },
new string[] { "olw" },
new string[] { "mat", "pat", "olo" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "c", "w", "h", "d", "col", "r" },
new string[] { "c", "w", "h", "d", "col" },
new string[] { "olw" },
new string[] { "olw" },
new string[] { "olw" },
new string[] { "ol", "op" },
new string[] { "ol", "op" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "ol", "mat" },
new string[] { "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "c", "w", "h", "d", "col", "r", "gl" },
new string[] { "op", "olw" },
new string[] { "op" },
new string[] { "op", "olw" },
new string[] { "mat", "olw" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "mat" },
new string[] { "mat", "olw" },
new string[] { "c", "w", "h", "d", "col", "gl" },
new string[] { "mat", "olw" },
new string[] { "mat", "r2", "olw" },
new string[] { "r2", "olw", "olc" },
new string[] { "r2", "ol", "noCap" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "f", "b" },
new string[] { "f", "b" },
new string[] { "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "ylino", "diner", "quarry", "oak", "cush" },
new string[] { "svg", "room" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "sup", "smat", "board", "defs", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "sup", "smat", "board", "defs", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "sup", "smat", "board", "defs", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "sup", "smat", "board", "defs", "ro" },
new string[] { "a", "d", "g" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "one", "sup", "smat", "board", "defs", "ro" },
new string[] { "k01dry", "k21vin", "k41herr", "k61cop", "k81qtz" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "card", "one" },
new string[] { "basil", "rose", "chive", "thyme", "mint", "pars" },
new string[] { "vb", "s" },
new string[] { "vb", "s" },
new string[] { "vb", "s" },
new string[] { "vb", "s" },
new string[] { "vb", "s" },
new string[] { "n", "mat", "capCol", "cap" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n" },
new string[] { "f" },
new string[] { "c", "ax", "w", "h", "d", "col", "r", "dec" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "c", "w", "h", "d", "col", "r" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "f", "t" },
new string[] { "c", "ax", "w", "h", "d", "col", "r", "dec" },
new string[] { "n", "mat", "capCol" },
new string[] { "n", "capCol" },
new string[] { "n", "capCol" },
new string[] { "n", "mat", "capCol" },
new string[] { "n", "mat", "capCol" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "f", "t", "r" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "f" },
new string[] { "c", "ax", "w", "h", "d", "col", "r", "edge", "dec" },
new string[] { "c", "ax", "w", "h", "d", "col", "r" },
new string[] { "n" },
new string[] { "f" },
new string[] { "t", "r" },
new string[] { "c", "w", "h", "d", "col", "r", "hole", "dec" },
new string[] { "c", "w", "h", "d", "col", "r" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "n", "capCol" },
new string[] { "n" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n" },
new string[] { "n" },
new string[] { "c", "w", "h", "d", "col", "r" },
new string[] { "f", "b" },
new string[] { "c", "ax", "w", "h", "d", "col", "r", "dec" },
new string[] { "c", "ax", "w", "h", "d", "col", "r" },
new string[] { "c", "w", "h", "d", "col", "r" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n", "mat", "capCol", "cap" },
new string[] { "defs", "front", "bb" },
new string[] { "cx", "b", "t", "j" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "k", "n", "shine" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "shine" },
new string[] { "r", "mat", "shine" },
new string[] { "r", "noOut" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "mat" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "n", "mat" },
new string[] { "n", "mat", "rg" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "n", "mat", "shine" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "n", "shine" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "noOut" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat", "rg" },
new string[] { "k", "n" },
new string[] { "n", "mat", "rg" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n", "shine" },
new string[] { "defs", "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "noOut" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "noOut" },
new string[] { "r", "shine" },
new string[] { "r", "mat", "shine" },
new string[] { "r", "yaw", "noOut" },
new string[] { "r", "yaw", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "n", "mat", "shine" },
new string[] { "n" },
new string[] { "k", "n", "shine" },
new string[] { "r", "noOut" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "n", "shine", "rg" },
new string[] { "n", "shine", "rg" },
new string[] { "r", "noOut" },
new string[] { "n", "mat", "shine", "rg" },
new string[] { "n" },
new string[] { "r", "noOut" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "k", "n", "shine", "sy" },
new string[] { "defs", "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "x0", "x1", "y0", "yA", "r" },
new string[] { "y0", "y1", "i" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "n", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "noOut" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "r", "noOut" },
new string[] { "r", "shine" },
new string[] { "defs", "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "n" },
new string[] { "n", "mat", "r2" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n" },
new string[] { "c", "w", "h", "d", "col", "r" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n" },
new string[] { "n", "capCol", "cap" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n" },
new string[] { "n" },
new string[] { "c", "w", "h", "d", "col", "r" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "n", "capCol", "cap" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat", "cap" },
new string[] { "n", "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n", "mat" },
new string[] { "n", "mat", "capCol" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "t", "m", "st", "tm", "ing" },
new string[] { "t", "m", "st", "tm", "ing" },
new string[] { "t", "m", "st", "tm", "ing" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n", "mat" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "col", "r", "dec" },
new string[] { "n" },
new string[] { "defs", "front", "bb" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "s12", "live", "note" },
new string[] { "s12", "live", "note" },
new string[] { "s12", "live", "note" },
new string[] { "s12", "note" },
new string[] { "s12", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "name", "spec", "live", "note" },
new string[] { "f27", "note" },
new string[] { "f27", "note" },
new string[] { "f27", "note" },
new string[] { "f27", "note" },
new string[] { "f27", "live", "note" },
new string[] { "c27", "live", "note" },
new string[] { "c27", "live", "note" },
new string[] { "c27", "note" },
new string[] { "c27", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "c27", "live", "note" },
new string[] { "FLOOR27", "CEIL27", "rrW", "quadW", "dot", "dotD", "walk", "cE", "cHi", "cDoc", "cShade" }
};
Call(Named(boot_1461 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic1450 = _ic;
V RD_8 = default;
V X_9 = default;
V shade_10 = default;
double PI_11 = 0;
V H_12 = default;
V rng_13 = default;
V an_14 = default;
V SPL_15 = default;
V f1_16 = default;
V n4_17 = default;
V rep_18 = default;
V FL_19 = default;
V fblot_20 = default;
V W_21 = default;
V polyW_22 = default;
V lineW_23 = default;
V crvW_24 = default;
V chip_25 = default;
V TR_26 = default;
V wk_27 = default;
V gv_28 = default;
V K_29 = default;
V pt_30 = default;
V quadW_31 = default;
V dot_32 = default;
V dotD_33 = default;
V rrW_34 = default;
V refl_35 = default;
V walk_36 = default;
V heel_37 = default;
V fYlino_38 = default;
V fDiner_39 = default;
V fQuarry_40 = default;
V fOak_41 = default;
V fCush_42 = default;
V band_43 = default;
V mould_44 = default;
V mkV_45 = default;
V CFRM_46 = default;
V at_47 = default;
V P2_48 = default;
V cE_49 = default;
V cHi_50 = default;
V cD_51 = default;
V cEl_52 = default;
V cShade_53 = default;
V cDoc_54 = default;
V cBlots_55 = default;
V cStain_56 = default;
V cWeb_57 = default;
V cAcou_58 = default;
V cBead_59 = default;
V cPots_60 = default;
V cTray_61 = default;
V cOnyx_62 = default;
V CEIL27_63 = default;
V CMEMO_64 = default;
V WALL27_65 = default;
V CB27_66 = default;
V BRASS_67 = default;
V HOOD27_68 = default;
V cardOf27_69 = default;
V N_70 = default;
V cam_71 = default;
V DEF11_72 = default;
V zsort_73 = default;
V lbox_74 = default;
V lcyl_75 = default;
V lsph_76 = default;
V DEF27_77 = default;
V lglow_78 = default;
V lring_79 = default;
V lswing_80 = default;
V lrot_81 = default;
V FLK27_82 = default;
V tube27_83 = default;
V front_84 = default;
V FLOOR27_85 = default;
V MEMO_86 = default;
V draw26_87 = default;
V WMEMO27_88 = default;
V edit26_89 = default;
if (_self1.IsNullish) _self1 = GlobalV;
fYlino_38 = Fn((V _self90, int _argc91, V _a93, V _a94, V _a95, V _a96, V[] _rest92) => {
MC[] _mc145 = _mc;
V R_97 = default;
double NU_98 = 0;
double NV_99 = 0;
double gu_100 = 0;
double gy_101 = 0;
V T_102 = default;
V MISS_103 = default;
V CURL_104 = default;
V CRACK_105 = default;
JsStrBuf s_106 = null;
JsStrBuf hi_107 = null;
JsStrBuf lo_108 = null;
JsStrBuf mL_109 = null;
JsStrBuf mD_110 = null;
JsStrBuf ov_111 = null;
JsStrBuf cr_112 = null;
V miss_113 = default;
V curls_114 = default;
V path_115 = default;
if (_self90.IsNullish) _self90 = GlobalV;
R_97 = Call(rng_13, V.Undef, ((V)("ylino27")));
NU_98 = 12D;
NV_99 = 8D;
gu_100 = 0.0025;
gy_101 = 0.004;
T_102 = Arr(((V)("#e9c75e")), ((V)("#e3bd50")), ((V)("#efcd6a")), ((V)("#dcb348")), ((V)("#e6c25a")), ((V)("#f0d274")));
MISS_103 = ((V)("7,5"));
CURL_104 = Lit(ref _sh[0], _ln[0], ((V)(2D)), ((V)(1D)), ((V)(3D)), ((V)(2D)));
CRACK_105 = Arr(((V)("3,6")), ((V)("8,2")), ((V)("9,5")), ((V)("1,1")), ((V)("6,4")), ((V)("11,3")));
s_106 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#6a5124\"/>");
hi_107 = JsStrBuf.Local("");
lo_108 = JsStrBuf.Local("");
mL_109 = JsStrBuf.Local("");
mD_110 = JsStrBuf.Local("");
ov_111 = new JsStrBuf("");
cr_112 = JsStrBuf.Local("");
miss_113 = V.Null;
curls_114 = Arr();
{
double j_116 = 0;
j_116 = 0D;
while (true) {
if (!((j_116 < NV_99))) break;
{
double i_118 = 0;
i_118 = 0D;
while (true) {
if (!((i_118 < NU_98))) break;
V key_120 = default;
double u0_121 = 0;
double u1_122 = 0;
double y0_123 = 0;
double y1_124 = 0;
V col_125 = default;
double fl_126 = 0;
key_120 = ((V)(JsStrBuf.Begin().N(i_118).S(",").N(j_116).End()));
u0_121 = ((i_118 / NU_98) + gu_100);
u1_122 = (((i_118 + 1D) / NU_98) - gu_100);
y0_123 = ((j_116 / NV_99) + gy_101);
y1_124 = (((j_116 + 1D) / NV_99) - gy_101);
if (SEq(key_120, MISS_103)) {
miss_113 = Arr(((V)(u0_121)), ((V)(y0_123)), ((V)(u1_122)), ((V)(y1_124)));
goto _cont119;
}
col_125 = Call(shade_10, V.Undef, GetIdx(T_102, ((((i_118 * 5D) + (j_116 * 3D)) + ((double)(ToInt32((ToNum(Call(R_97, V.Undef)) * 4D)) | ToInt32(0D)))) % ToNum(GetLen(T_102)))), ((V)((0.94 + (ToNum(Call(R_97, V.Undef)) * 0.09)))));
fl_126 = ((i_118 + j_116) % 2D);
s_106.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)(u0_121)), ((V)(y0_123)), ((V)(u1_122)), ((V)(y1_124)))), "\" fill=\"", ToStr(col_125), "\"/>"));
{
double n_127 = 0;
n_127 = 0D;
while (true) {
if (!((n_127 < 4D))) break;
double a_129 = 0;
double b_130 = 0;
double ph_131 = 0;
V P_132 = default;
a_129 = (0.12 + (ToNum(Call(R_97, V.Undef)) * 0.76));
b_130 = (a_129 + ((ToNum(Call(R_97, V.Undef)) - 0.5) * 0.5));
ph_131 = (ToNum(Call(R_97, V.Undef)) * 6D);
P_132 = Call(rep_18, V.Undef, ((V)(6D)), FnTup((V _arrowThis140, int _argc133, V q_139, V _a136, V _a137, V _a138, V[] _rest134) => {
double t_141 = 0;
double m_142 = 0;
double tu_143 = 0;
double ty_144 = 0;
t_141 = (ToNum(q_139) / 5D);
m_142 = Min(0.95, Max(0.05, ((a_129 + ((b_130 - a_129) * t_141)) + (0.07 * FdLibm.Sin(((t_141 * 7D) + ph_131))))));
tu_143 = (NumTruthy(fl_126) ? m_142 : (0.04 + (t_141 * 0.92)));
ty_144 = (NumTruthy(fl_126) ? (0.04 + (t_141 * 0.92)) : m_142);
return new Tup(((V)((u0_121 + ((u1_122 - u0_121) * tu_143)))), ((V)((y0_123 + ((y1_124 - y0_123) * ty_144)))));
return default;
}, 1, "", true));
if ((n_127 < 2D)) {
mL_109.V(Call(crvW_24, V.Undef, P_132));
} else {
mD_110.V(Call(crvW_24, V.Undef, P_132));
}
n_127++;
}
}
hi_107.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u0_121)), ((V)(y1_124))), Arr(((V)(u0_121)), ((V)(y0_123))), Arr(((V)(u1_122)), ((V)(y0_123))))));
lo_108.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u1_122)), ((V)(y0_123))), Arr(((V)(u1_122)), ((V)(y1_124))), Arr(((V)(u0_121)), ((V)(y1_124))))));
if (!GetK(CURL_104, key_120).IsNullish) {
PushC(curls_114, ref _mc145[0], Arr(((V)(u0_121)), ((V)(y0_123)), ((V)(u1_122)), ((V)(y1_124)), GetK(CURL_104, key_120), col_125));
}
if (Truthy(InvokeC(CRACK_105, "includes", ref _mc145[1], key_120))) {
V P_146 = default;
V q_147 = default;
P_146 = Call(walk_36, V.Undef, R_97, ((V)((u0_121 + ((u1_122 - u0_121) * (0.2 + (ToNum(Call(R_97, V.Undef)) * 0.6)))))), ((V)(y0_123)), ((V)(((ToNum(Call(R_97, V.Undef)) - 0.5) * 0.006))), ((V)(((y1_124 - y0_123) / 5D))), ((V)(5D)), ((V)(0.012)));
SetIdx(GetIdx(P_146, (ToNum(GetLen(P_146)) - 1D)), 1D, ((V)(y1_124)));
cr_112.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, P_146)), "\" stroke=\"#fff0b8\" stroke-width=\"0.2\" fill=\"none\" stroke-linejoin=\"round\" opacity=\"0.8\" transform=\"translate(0.18 0.12)\"/><path d=\"", ToStr(Call(lineW_23, V.Undef, P_146)), "\" stroke=\"#4a3412\" stroke-width=\"0.3\" fill=\"none\" stroke-linejoin=\"round\"/>"));
if (LtN(Call(R_97, V.Undef), 0.6)) {
V q_148 = default;
q_148 = GetI(P_146, 2);
cr_112.S(string.Concat("<path d=\"", ToStr(Call(chip_25, V.Undef, R_97, GetI(q_148, 0), GetI(q_148, 1), ((V)(0.45)), ((V)(5D)))), "\" fill=\"#2c2214\"/>"));
}
q_147 = GetI(P_146, 3);
cr_112.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Call(walk_36, V.Undef, R_97, GetI(q_147, 0), GetI(q_147, 1), ((V)(((LtN(Call(R_97, V.Undef), 0.5) ? (-1D) : 1D) * 0.008))), ((V)(0.012)), ((V)(2D)), ((V)(0.008))))), "\" stroke=\"#4a3412\" stroke-width=\"0.18\" fill=\"none\"/>"));
}
_cont119: ;
i_118++;
}
}
j_116++;
}
}
s_106.S(string.Concat("<path d=\"", mL_109.Str, "\" stroke=\"#fbe49a\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.55\" stroke-linecap=\"round\"/><path d=\"", mD_110.Str, "\" stroke=\"#b88a28\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.5\" stroke-linecap=\"round\"/>"));
s_106.V(InvokeC(Call(rep_18, V.Undef, ((V)(420D)), Fn((V _arrowThis155, int _argc149, V _a151, V _a152, V _a153, V _a154, V[] _rest150) => {
V u_156 = default;
V y_157 = default;
Tup p_158 = default;
u_156 = Call(R_97, V.Undef);
y_157 = Call(R_97, V.Undef);
p_158 = CallT(W_21, V.Undef, u_156, y_157);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, p_158.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_158.Get(1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(((0.08 + (ToNum(Call(R_97, V.Undef)) * 0.14)) * ToNum(Call(K_29, V.Undef, y_157))))))), "\" fill=\"", (LtN(Call(R_97, V.Undef), 0.6) ? "#a9822c" : "#fff3c4"), "\" opacity=\"0.7\"/>")));
return default;
}, 0, "", true)), "join", ref _mc145[2], ((V)(""))));
s_106.V(Call(fblot_20, V.Undef, ((V)("ylino")), ((V)(26D)), Arr(((V)("#f6dc80")), ((V)("#b8902e")), ((V)("#e0bb52"))), ((V)(0.35)), ((V)(6D))));
s_106.S(string.Concat("<path d=\"", hi_107.Str, "\" stroke=\"#fff0b0\" stroke-width=\"0.26\" fill=\"none\" opacity=\"0.75\"/><path d=\"", lo_108.Str, "\" stroke=\"#5e4518\" stroke-width=\"0.34\" fill=\"none\" opacity=\"0.75\"/>")).S(cr_112.Str);
s_106.S(string.Concat("<path d=\"", ToStr(TR_26), "\" fill=\"none\" stroke=\"#6e4e14\" stroke-width=\"8\" opacity=\"0.28\" filter=\"url(#fb3)\"/>"));
s_106.S("<g filter=\"url(#fb2)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis165, int _argc159, V _a161, V _a162, V _a163, V _a164, V[] _rest160) => {
return Call(dot_32, V.Undef, ((V)((0.08 + (ToNum(Call(R_97, V.Undef)) * 0.28)))), ((V)((0.03 + (ToNum(Call(R_97, V.Undef)) * 0.22)))), ((V)((2D + (ToNum(Call(R_97, V.Undef)) * 3D)))), ((V)(string.Concat("fill=\"#8a5414\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.14 + (ToNum(Call(R_97, V.Undef)) * 0.12)))))), "\""))));
}, 0, "", true)), "join", ref _mc145[3], ((V)("")))).S("</g>");
s_106.V(InvokeC(Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis172, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
return Call(dot_32, V.Undef, ((V)((0.06 + (ToNum(Call(R_97, V.Undef)) * 0.34)))), ((V)((0.02 + (ToNum(Call(R_97, V.Undef)) * 0.3)))), ((V)((0.15 + (ToNum(Call(R_97, V.Undef)) * 0.35)))), ((V)(string.Concat("fill=\"#6e3e0c\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_97, V.Undef)) * 0.3)))))), "\""))));
}, 0, "", true)), "join", ref _mc145[4], ((V)(""))));
s_106.V(Add(Call(dot_32, V.Undef, ((V)(0.3)), ((V)(0.2)), ((V)(2.3)), ((V)("fill=\"none\" stroke=\"#5a3410\" stroke-width=\"0.35\" opacity=\"0.45\""))), Call(dot_32, V.Undef, ((V)(0.3)), ((V)(0.2)), ((V)(2D)), ((V)("fill=\"none\" stroke=\"#5a3410\" stroke-width=\"0.18\" opacity=\"0.3\"")))));
path_115 = Call(crvW_24, V.Undef, Arr(Arr(((V)(0.46)), ((V)(1.08))), Arr(((V)(0.5)), ((V)(0.75))), Arr(((V)(0.56)), ((V)(0.45))), Arr(((V)(0.6)), ((V)(0.15))), Arr(((V)(0.6)), ((V)((-0.05))))));
s_106.S(string.Concat("<g filter=\"url(#fb3)\"><path d=\"", ToStr(path_115), "\" stroke=\"#8a6a22\" stroke-width=\"15\" fill=\"none\" opacity=\"0.14\"/><path d=\"", ToStr(path_115), "\" stroke=\"#fff4c8\" stroke-width=\"8\" fill=\"none\" opacity=\"0.32\"/></g>")).V(Call(heel_37, V.Undef, R_97, ((V)(18D)), ((V)(0.35)), ((V)(0.68))));
if (Truthy(miss_113)) {
V u0_173 = default;
V y0_174 = default;
V u1_175 = default;
V y1_176 = default;
JsStrBuf tw_177 = null;
{ V _t178 = miss_113;
{ V _t179 = ListOf(_t178);
{ V _t180 = GetIdx(_t179, 0D);
u0_173 = _t180; }
{ V _t181 = GetIdx(_t179, 1D);
y0_174 = _t181; }
{ V _t182 = GetIdx(_t179, 2D);
u1_175 = _t182; }
{ V _t183 = GetIdx(_t179, 3D);
y1_176 = _t183; }
} }
tw_177 = JsStrBuf.Local("");
{
V n_184 = default;
n_184 = ((V)(0D));
while (true) {
V n_184_it = n_184;
if (!(LtN(n_184_it, 7D))) break;
V yy_186 = default;
yy_186 = Add(y0_174, ((V)((((ToNum(y1_176) - ToNum(y0_174)) * ToNum(Add(n_184_it, ((V)(0.5))))) / 7D))));
tw_177.V(Call(crvW_24, V.Undef, Call(rep_18, V.Undef, ((V)(6D)), FnTup((V _arrowThis194, int _argc187, V q_193, V _a190, V _a191, V _a192, V[] _rest188) => {
return new Tup(Add(u0_173, ((V)((((ToNum(u1_175) - ToNum(u0_173)) * ToNum(q_193)) / 5D)))), Add(yy_186, ((V)((0.006 * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_193) * 1.3))), n_184_it))))))));
}, 1, "", true))));
n_184 = n_184_it;
PostInc(ref n_184, 1D);
}
}
ov_111.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)((ToNum(u0_173) - gu_100))), ((V)((ToNum(y0_174) - gy_101))), Add(u1_175, ((V)(gu_100))), Add(y1_176, ((V)(gy_101))))), "\" fill=\"#241b10\"/><path d=\"", tw_177.Str, "\" stroke=\"#4a3a22\" stroke-width=\"0.4\" fill=\"none\"/><path d=\"", tw_177.Str, "\" stroke=\"#6a5634\" stroke-width=\"0.12\" fill=\"none\" transform=\"translate(0 -0.2)\"/>"));
ov_111.V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis201, int _argc195, V _a197, V _a198, V _a199, V _a200, V[] _rest196) => {
V e_202 = default;
double side_203 = 0;
V u_204 = default;
V y_205 = default;
e_202 = Call(R_97, V.Undef);
side_203 = ((double)(ToInt32((ToNum(Call(R_97, V.Undef)) * 4D)) | ToInt32(0D)));
u_204 = ((side_203 == 0D) ? Add(u0_173, ((V)(0.004))) : ((side_203 == 1D) ? ((V)((ToNum(u1_175) - 0.004))) : Add(u0_173, ((V)(((ToNum(u1_175) - ToNum(u0_173)) * ToNum(e_202)))))));
y_205 = ((side_203 == 2D) ? Add(y0_174, ((V)(0.006))) : ((side_203 == 3D) ? ((V)((ToNum(y1_176) - 0.006))) : Add(y0_174, ((V)(((ToNum(y1_176) - ToNum(y0_174)) * ToNum(e_202)))))));
return ((V)(string.Concat("<path d=\"", ToStr(Call(chip_25, V.Undef, R_97, u_204, y_205, ((V)((0.6 + (ToNum(Call(R_97, V.Undef)) * 0.5)))), ((V)(6D)))), "\" fill=\"", ToStr(GetIdx(T_102, ((double)(ToInt32((ToNum(Call(R_97, V.Undef)) * 6D)) | ToInt32(0D))))), "\" stroke=\"#fff0b8\" stroke-width=\"0.12\"/>")));
return default;
}, 0, "", true)), "join", ref _mc145[5], ((V)(""))));
ov_111.V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis212, int _argc206, V _a208, V _a209, V _a210, V _a211, V[] _rest207) => {
return Call(dot_32, V.Undef, Add(u0_173, ((V)(((ToNum(u1_175) - ToNum(u0_173)) * ToNum(Call(R_97, V.Undef)))))), Add(y0_174, ((V)(((ToNum(y1_176) - ToNum(y0_174)) * ToNum(Call(R_97, V.Undef)))))), ((V)((0.12 + (ToNum(Call(R_97, V.Undef)) * 0.16)))), ((V)(string.Concat("fill=\"", (LtN(Call(R_97, V.Undef), 0.5) ? "#9a8a6a" : "#e8c460"), "\""))));
}, 0, "", true)), "join", ref _mc145[6], ((V)(""))));
ov_111.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)((ToNum(u0_173) - gu_100))), Add(y1_176, ((V)(gy_101)))), Arr(((V)((ToNum(u0_173) - gu_100))), ((V)((ToNum(y0_174) - gy_101)))), Arr(Add(u1_175, ((V)(gu_100))), ((V)((ToNum(y0_174) - gy_101))))))), "\" stroke=\"#000000\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.4\"/>"));
}
InvokeC(curls_114, "forEach", ref _mc145[9], Fn((V _arrowThis232, int _argc213, V _a215, V _a216, V _a217, V _a218, V[] _rest214) => {
MC[] _mc270 = _mc;
double cu_233 = 0;
double cy_234 = 0;
double sx_235 = 0;
double sy_236 = 0;
V tu_237 = default;
V ty_238 = default;
V A_239 = default;
V B_240 = default;
V Pa_241 = default;
V Pb_242 = default;
V Pt_243 = default;
V k_244 = default;
V T2_245 = default;
V lerp_246 = default;
V c1_247 = default;
V c2_248 = default;
V fl_249 = default;
V t1_250 = default;
V t2_251 = default;
V u0_221 = default;
V y0_223 = default;
V u1_225 = default;
V y1_227 = default;
V c_229 = default;
V col_231 = default;
{ V _t219 = ListOf(_a215);
{ V _t220 = GetIdx(_t219, 0D);
u0_221 = _t220; }
{ V _t222 = GetIdx(_t219, 1D);
y0_223 = _t222; }
{ V _t224 = GetIdx(_t219, 2D);
u1_225 = _t224; }
{ V _t226 = GetIdx(_t219, 3D);
y1_227 = _t226; }
{ V _t228 = GetIdx(_t219, 4D);
c_229 = _t228; }
{ V _t230 = GetIdx(_t219, 5D);
col_231 = _t230; }
}
cu_233 = ((ToNum(u1_225) - ToNum(u0_221)) * 0.55);
cy_234 = ((ToNum(y1_227) - ToNum(y0_223)) * 0.55);
sx_235 = ((SEqN(c_229, 1D) || SEqN(c_229, 2D)) ? (-1D) : 1D);
sy_236 = (GeN(c_229, 2D) ? (-1D) : 1D);
tu_237 = ((sx_235 < 0D) ? u1_225 : u0_221);
ty_238 = ((sy_236 < 0D) ? y1_227 : y0_223);
A_239 = Arr(Add(tu_237, ((V)((sx_235 * cu_233)))), ty_238);
B_240 = Arr(tu_237, Add(ty_238, ((V)((sy_236 * cy_234)))));
Pa_241 = CallSpread1(W_21, V.Undef, A_239);
Pb_242 = CallSpread1(W_21, V.Undef, B_240);
Pt_243 = Call(W_21, V.Undef, tu_237, ty_238);
k_244 = Call(K_29, V.Undef, ty_238);
T2_245 = Arr(Add(GetI(Pt_243, 0), ((V)(((sx_235 * 0.9) * ToNum(k_244))))), ((V)((ToNum(GetI(Pt_243, 1)) - (3.4 * ToNum(k_244))))));
lerp_246 = FnTup((V _arrowThis261, int _argc252, V p_258, V q_259, V t_260, V _a257, V[] _rest253) => {
return new Tup(Add(GetI(p_258, 0), ((V)(((ToNum(GetI(q_259, 0)) - ToNum(GetI(p_258, 0))) * ToNum(t_260))))), Add(GetI(p_258, 1), ((V)(((ToNum(GetI(q_259, 1)) - ToNum(GetI(p_258, 1))) * ToNum(t_260))))));
}, 3, "", true);
ov_111.S(string.Concat("<path d=\"", ToStr(Call(polyW_22, V.Undef, Arr(A_239, Arr(tu_237, ty_238), B_240))), "\" fill=\"#2a2012\"/>")).V(InvokeC(InvokeC(Arr(((V)(0.3)), ((V)(0.55)), ((V)(0.8))), "map", ref _mc270[7], Fn((V _arrowThis269, int _argc262, V t_268, V _a265, V _a266, V _a267, V[] _rest263) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, Call(lerp_246, V.Undef, Pa_241, Pt_243, t_268))), "L", ToStr(Call(pt_30, V.Undef, Call(lerp_246, V.Undef, Pb_242, Pt_243, t_268))), "\" stroke=\"#4e3c20\" stroke-width=\"0.22\"/>")));
}, 1, "", true)), "join", ref _mc270[8], ((V)(""))));
ov_111.S(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, Pa_241)), "L", ToStr(Call(f1_16, V.Undef, Add(GetI(Pt_243, 0), ((V)(((sx_235 * 0.4) * ToNum(k_244))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetI(Pt_243, 1), ((V)((0.4 * ToNum(k_244))))))), "L", ToStr(Call(pt_30, V.Undef, Pb_242)), "Z\" fill=\"#000000\" opacity=\"0.4\" filter=\"url(#fb1)\"/>"));
c1_247 = Call(lerp_246, V.Undef, Pa_241, T2_245, ((V)(0.5)));
c2_248 = Call(lerp_246, V.Undef, Pb_242, T2_245, ((V)(0.5)));
fl_249 = ((V)(string.Concat("M", ToStr(Call(pt_30, V.Undef, Pa_241)), "Q", ToStr(Call(f1_16, V.Undef, GetI(c1_247, 0))), " ", ToStr(Call(f1_16, V.Undef, Add(GetI(c1_247, 1), ((V)((0.5 * ToNum(k_244))))))), " ", ToStr(Call(pt_30, V.Undef, T2_245)), "Q", ToStr(Call(f1_16, V.Undef, GetI(c2_248, 0))), " ", ToStr(Call(f1_16, V.Undef, Add(GetI(c2_248, 1), ((V)((0.5 * ToNum(k_244))))))), " ", ToStr(Call(pt_30, V.Undef, Pb_242)), "Z")));
ov_111.S(string.Concat("<path d=\"", ToStr(fl_249), "\" fill=\"#8a6a2a\" transform=\"translate(0 0.35)\"/><path d=\"", ToStr(fl_249), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_231, ((V)(1.07)))), "\"/>"));
t1_250 = Call(lerp_246, V.Undef, T2_245, c1_247, ((V)(0.35)));
t2_251 = Call(lerp_246, V.Undef, T2_245, c2_248, ((V)(0.35)));
ov_111.S(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, T2_245)), "L", ToStr(Call(pt_30, V.Undef, t1_250)), "Q", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Add(GetI(t1_250, 0), GetI(t2_251, 0))) / 2D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Add(GetI(t1_250, 1), GetI(t2_251, 1))) / 2D) - (0.5 * ToNum(k_244))))))), " ", ToStr(Call(pt_30, V.Undef, t2_251)), "Z\" fill=\"#8c867a\"/><path d=\"M", ToStr(Call(pt_30, V.Undef, Pa_241)), "Q", ToStr(Call(f1_16, V.Undef, GetI(c1_247, 0))), " ", ToStr(Call(f1_16, V.Undef, Add(GetI(c1_247, 1), ((V)((0.5 * ToNum(k_244))))))), " ", ToStr(Call(pt_30, V.Undef, T2_245)), "\" stroke=\"#fff4c8\" stroke-width=\"0.2\" fill=\"none\" opacity=\"0.8\"/>"));
return default;
}, 1, "", true));
return Call(FL_19, V.Undef, ((V)(string.Concat(s_106.Str, ov_111.Str))));
return default;
}, 0, "fYlino", false);
fDiner_39 = Fn((V _self271, int _argc272, V _a274, V _a275, V _a276, V _a277, V[] _rest273) => {
MC[] _mc328 = _mc;
V R_278 = default;
double NU_279 = 0;
double NV_280 = 0;
double bu_281 = 0;
double by_282 = 0;
double ua_283 = 0;
double ub_284 = 0;
double ya_285 = 0;
V WT_286 = default;
V BK_287 = default;
double cu_288 = 0;
double cy_289 = 0;
JsStrBuf wh_290 = null;
JsStrBuf bk_291 = null;
JsStrBuf sw_292 = null;
JsStrBuf sb_293 = null;
JsStrBuf hi_294 = null;
JsStrBuf lo_295 = null;
JsStrBuf sc_296 = null;
JsStrBuf s_297 = null;
V RD1_298 = default;
V band_299 = default;
V trim_300 = default;
if (_self271.IsNullish) _self271 = GlobalV;
R_278 = Call(rng_13, V.Undef, ((V)("diner27")));
NU_279 = 12D;
NV_280 = 8D;
bu_281 = 0.032;
by_282 = 0.05;
ua_283 = (bu_281 + 0.008);
ub_284 = ((1D - bu_281) - 0.008);
ya_285 = (by_282 + 0.012);
WT_286 = Arr(((V)("#f4f1e9")), ((V)("#efebe1")), ((V)("#f7f5ef")), ((V)("#ebe6db")));
BK_287 = Arr(((V)("#1d1d21")), ((V)("#232328")), ((V)("#18181b")), ((V)("#28282d")));
cu_288 = ((ub_284 - ua_283) / NU_279);
cy_289 = ((1.03 - ya_285) / NV_280);
wh_290 = JsStrBuf.Local("");
bk_291 = JsStrBuf.Local("");
sw_292 = JsStrBuf.Local("");
sb_293 = JsStrBuf.Local("");
hi_294 = JsStrBuf.Local("");
lo_295 = JsStrBuf.Local("");
sc_296 = JsStrBuf.Local("");
s_297 = JsStrBuf.Local(string.Concat("<defs><clipPath id=\"d27f\"><path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)(ua_283)), ((V)(ya_285)), ((V)(ub_284)), ((V)(1.06)))), "\"/></clipPath></defs><rect width=\"80\" height=\"56\" fill=\"#9a958c\"/>"));
{
double j_301 = 0;
j_301 = 0D;
while (true) {
if (!((j_301 < NV_280))) break;
{
double i_303 = 0;
i_303 = 0D;
while (true) {
if (!((i_303 < NU_279))) break;
double u0_305 = 0;
double u1_306 = 0;
double y0_307 = 0;
double y1_308 = 0;
V w_309 = default;
u0_305 = ((ua_283 + (i_303 * cu_288)) + 0.0015);
u1_306 = ((ua_283 + ((i_303 + 1D) * cu_288)) - 0.0015);
y0_307 = ((ya_285 + (j_301 * cy_289)) + 0.0022);
y1_308 = ((ya_285 + ((j_301 + 1D) * cy_289)) - 0.0022);
w_309 = ((((i_303 + j_301) % 2D) == 0D) ? V.True : V.False);
s_297.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)(u0_305)), ((V)(y0_307)), ((V)(u1_306)), ((V)(y1_308)))), "\" fill=\"", ToStr((Truthy(w_309) ? Call(shade_10, V.Undef, GetIdx(WT_286, ((double)(ToInt32((ToNum(Call(R_278, V.Undef)) * 4D)) | ToInt32(0D)))), ((V)((0.98 + (ToNum(Call(R_278, V.Undef)) * 0.03))))) : GetIdx(BK_287, ((double)(ToInt32((ToNum(Call(R_278, V.Undef)) * 4D)) | ToInt32(0D)))))), "\"/>"));
{
double n_310 = 0;
n_310 = 0D;
while (true) {
if (!((n_310 < (Truthy(w_309) ? 14D : 8D)))) break;
double u_312 = 0;
double y_313 = 0;
V d_314 = default;
u_312 = (u0_305 + ((u1_306 - u0_305) * (0.06 + (ToNum(Call(R_278, V.Undef)) * 0.88))));
y_313 = (y0_307 + ((y1_308 - y0_307) * (0.06 + (ToNum(Call(R_278, V.Undef)) * 0.88))));
d_314 = Call(dotD_33, V.Undef, ((V)(u_312)), ((V)(y_313)), ((V)((0.08 + (ToNum(Call(R_278, V.Undef)) * 0.12)))));
if (Truthy(w_309)) {
if (LtN(Call(R_278, V.Undef), 0.7)) {
wh_290.V(d_314);
} else {
bk_291.V(d_314);
}
} else {
if (LtN(Call(R_278, V.Undef), 0.7)) {
sw_292.V(d_314);
} else {
sb_293.V(d_314);
}
}
n_310++;
}
}
hi_294.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u0_305)), ((V)(y1_308))), Arr(((V)(u0_305)), ((V)(y0_307))), Arr(((V)(u1_306)), ((V)(y0_307))))));
lo_295.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u1_306)), ((V)(y0_307))), Arr(((V)(u1_306)), ((V)(y1_308))), Arr(((V)(u0_305)), ((V)(y1_308))))));
if ((!(Truthy(w_309)) && LtN(Call(R_278, V.Undef), 0.35))) {
double u_315 = 0;
double y_316 = 0;
V p_317 = default;
V k_318 = default;
double l_319 = 0;
u_315 = (u0_305 + ((u1_306 - u0_305) * (0.2 + (ToNum(Call(R_278, V.Undef)) * 0.5))));
y_316 = (y0_307 + ((y1_308 - y0_307) * (0.2 + (ToNum(Call(R_278, V.Undef)) * 0.6))));
p_317 = Call(W_21, V.Undef, ((V)(u_315)), ((V)(y_316)));
k_318 = Call(K_29, V.Undef, ((V)(y_316)));
l_319 = ((1D + (ToNum(Call(R_278, V.Undef)) * 1.6)) * ToNum(k_318));
sc_296.S(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, p_317)), "q", ToStr(Call(f1_16, V.Undef, ((V)((l_319 * 0.5))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.5) * ToNum(k_318)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(l_319)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_278, V.Undef)) - 0.5) * ToNum(k_318)))))), "\" stroke=\"#8a8a90\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 * ToNum(k_318)))))), "\" fill=\"none\" opacity=\"0.5\"/>"));
}
i_303++;
}
}
j_301++;
}
}
s_297.S(string.Concat("<g clip-path=\"url(#d27f)\"><path d=\"", wh_290.Str, "\" fill=\"#c9c2b2\"/><path d=\"", bk_291.Str, "\" fill=\"#8f897c\"/><path d=\"", sw_292.Str, "\" fill=\"#3e3e45\"/><path d=\"", sb_293.Str, "\" fill=\"#55555c\"/>")).S(string.Concat("<path d=\"", hi_294.Str, "\" stroke=\"#ffffff\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.45\"/><path d=\"", lo_295.Str, "\" stroke=\"#000000\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.35\"/>", sc_296.Str, "</g>"));
RD1_298 = ((V)("#c42d36"));
band_299 = Arr(Arr(Arr(((V)(0D)), ((V)((-0.03)))), Arr(((V)(1D)), ((V)((-0.03)))), Arr(((V)((1D - bu_281))), ((V)(by_282))), Arr(((V)(bu_281)), ((V)(by_282)))), Arr(Arr(((V)(0D)), ((V)((-0.03)))), Arr(((V)(bu_281)), ((V)(by_282))), Arr(((V)(bu_281)), ((V)(1.06))), Arr(((V)(0D)), ((V)(1.06)))), Arr(Arr(((V)(1D)), ((V)((-0.03)))), Arr(((V)(1D)), ((V)(1.06))), Arr(((V)((1D - bu_281))), ((V)(1.06))), Arr(((V)((1D - bu_281))), ((V)(by_282)))));
s_297.V(Add(InvokeC(InvokeC(band_299, "map", ref _mc328[10], Fn((V _arrowThis327, int _argc320, V P_326, V _a323, V _a324, V _a325, V[] _rest321) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(polyW_22, V.Undef, P_326)), "\" fill=\"", ToStr(RD1_298), "\"/>")));
}, 1, "", true)), "join", ref _mc328[11], ((V)(""))), InvokeC(Call(rep_18, V.Undef, ((V)(140D)), Fn((V _arrowThis335, int _argc329, V _a331, V _a332, V _a333, V _a334, V[] _rest330) => {
double side_336 = 0;
double y_337 = 0;
V u_338 = default;
side_336 = ((double)(ToInt32((ToNum(Call(R_278, V.Undef)) * 3D)) | ToInt32(0D)));
y_337 = (NumTruthy(side_336) ? (ToNum(Call(R_278, V.Undef)) * 1.05) : ((-0.02) + (ToNum(Call(R_278, V.Undef)) * (by_282 + 0.01))));
u_338 = ((side_336 == 1D) ? ((V)((ToNum(Call(R_278, V.Undef)) * bu_281))) : ((side_336 == 2D) ? ((V)((1D - (ToNum(Call(R_278, V.Undef)) * bu_281)))) : Call(R_278, V.Undef)));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, CallT(W_21, V.Undef, u_338, ((V)(y_337))).Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, CallT(W_21, V.Undef, u_338, ((V)(y_337))).Get(1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.1 * ToNum(Call(K_29, V.Undef, ((V)(y_337))))))))), "\" fill=\"#e86a70\" opacity=\"0.6\"/>")));
return default;
}, 0, "", true)), "join", ref _mc328[12], ((V)("")))));
trim_300 = Call(lineW_23, V.Undef, Arr(Arr(((V)((ua_283 - 0.004))), ((V)(1.06))), Arr(((V)((ua_283 - 0.004))), ((V)((ya_285 - 0.006)))), Arr(((V)((ub_284 + 0.004))), ((V)((ya_285 - 0.006)))), Arr(((V)((ub_284 + 0.004))), ((V)(1.06)))));
s_297.S(string.Concat("<path d=\"", ToStr(trim_300), "\" stroke=\"#55585e\" stroke-width=\"0.95\" fill=\"none\" stroke-linejoin=\"miter\"/><path d=\"", ToStr(trim_300), "\" stroke=\"#d7dbe0\" stroke-width=\"0.6\" fill=\"none\"/><path d=\"", ToStr(trim_300), "\" stroke=\"#ffffff\" stroke-width=\"0.18\" fill=\"none\" transform=\"translate(-0.1 -0.12)\"/>"));
s_297.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.03)))), Arr(((V)(bu_281)), ((V)(by_282)))))), "M", ToStr(Call(pt_30, V.Undef, Call(W_21, V.Undef, ((V)(1D)), ((V)((-0.03)))))), "L", ToStr(Call(pt_30, V.Undef, Call(W_21, V.Undef, ((V)((1D - bu_281))), ((V)(by_282))))), "\" stroke=\"#8a1c24\" stroke-width=\"0.2\"/>"));
s_297.V(Add(Add(Add(Call(heel_37, V.Undef, R_278, ((V)(22D)), ((V)(0.25)), ((V)(0.75))), Call(fblot_20, V.Undef, ((V)("diner")), ((V)(10D)), Arr(((V)("#ffffff")), ((V)("#cfcac0"))), ((V)(0.12)), ((V)(9D)))), Call(refl_35, V.Undef, ((V)(0.36)))), Call(refl_35, V.Undef, ((V)(0.12)), ((V)("#ff9aa0")))));
return Call(FL_19, V.Undef, ((V)(s_297.Str)));
return default;
}, 0, "fDiner", false);
fQuarry_40 = Fn((V _self339, int _argc340, V _a342, V _a343, V _a344, V _a345, V[] _rest341) => {
MC[] _mc369 = _mc;
V R_346 = default;
double NU_347 = 0;
double NV_348 = 0;
double gu_349 = 0;
double gy_350 = 0;
V TC_351 = default;
JsStrBuf s_352 = null;
JsStrBuf tiles_353 = null;
JsStrBuf fx_354 = null;
JsStrBuf hi_355 = null;
JsStrBuf lo_356 = null;
V pits_357 = default;
V paw_358 = default;
if (_self339.IsNullish) _self339 = GlobalV;
R_346 = Call(rng_13, V.Undef, ((V)("quarry27")));
NU_347 = 15D;
NV_348 = 10D;
gu_349 = 0.0055;
gy_350 = 0.0085;
TC_351 = Arr(((V)("#b85a34")), ((V)("#c4663c")), ((V)("#a94f2e")), ((V)("#cf7448")), ((V)("#b9603a")), ((V)("#9e4a2c")), ((V)("#c86d40")), ((V)("#d27c52")));
s_352 = JsStrBuf.Local(string.Concat("<defs><radialGradient id=\"q27f\"><stop offset=\"0\" stop-color=\"#5a2410\" stop-opacity=\"0.38\"/><stop offset=\"1\" stop-color=\"#5a2410\" stop-opacity=\"0\"/></radialGradient><radialGradient id=\"q27l\"><stop offset=\"0\" stop-color=\"#ffc08a\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffc08a\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"80\" height=\"56\" fill=\"#d6bc94\"/>", ""));
s_352.V(InvokeC(Call(rep_18, V.Undef, ((V)(500D)), Fn((V _arrowThis365, int _argc359, V _a361, V _a362, V _a363, V _a364, V[] _rest360) => {
V u_366 = default;
V y_367 = default;
Tup p_368 = default;
u_366 = Call(R_346, V.Undef);
y_367 = Call(R_346, V.Undef);
p_368 = CallT(W_21, V.Undef, u_366, y_367);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, p_368.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_368.Get(1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.1 * ToNum(Call(K_29, V.Undef, y_367))))))), "\" fill=\"", (LtN(Call(R_346, V.Undef), 0.5) ? "#b89a70" : "#efdcbc"), "\"/>")));
return default;
}, 0, "", true)), "join", ref _mc369[13], ((V)(""))));
tiles_353 = JsStrBuf.Local("");
fx_354 = JsStrBuf.Local("");
hi_355 = JsStrBuf.Local("");
lo_356 = JsStrBuf.Local("");
pits_357 = Arr(((V)("")), ((V)("")));
{
double j_370 = 0;
j_370 = 0D;
while (true) {
if (!((j_370 < NV_348))) break;
{
double i_372 = 0;
i_372 = 0D;
while (true) {
if (!((i_372 < NU_347))) break;
double u0_374 = 0;
double u1_375 = 0;
double y0_376 = 0;
double y1_377 = 0;
double ju_378 = 0;
double jy_379 = 0;
V J_380 = default;
V P_381 = default;
V col_382 = default;
double fu_383 = 0;
double fy_384 = 0;
Tup pf_385 = default;
V k_386 = default;
u0_374 = ((i_372 / NU_347) + gu_349);
u1_375 = (((i_372 + 1D) / NU_347) - gu_349);
y0_376 = ((j_370 / NV_348) + gy_350);
y1_377 = (((j_370 + 1D) / NV_348) - gy_350);
ju_378 = (gu_349 * 0.45);
jy_379 = (gy_350 * 0.45);
J_380 = Fn((V _arrowThis393, int _argc387, V _a389, V _a390, V _a391, V _a392, V[] _rest388) => {
return ((V)(((ToNum(Call(R_346, V.Undef)) - 0.5) * 2D)));
}, 0, "", true);
P_381 = Arr(Arr(((V)((u0_374 + (ToNum(Call(J_380, V.Undef)) * ju_378)))), ((V)((y0_376 + (ToNum(Call(J_380, V.Undef)) * jy_379))))), Arr(((V)((((u0_374 + u1_375) / 2D) + (ToNum(Call(J_380, V.Undef)) * ju_378)))), ((V)((y0_376 + ((ToNum(Call(J_380, V.Undef)) * jy_379) * 0.7))))), Arr(((V)((u1_375 + (ToNum(Call(J_380, V.Undef)) * ju_378)))), ((V)((y0_376 + (ToNum(Call(J_380, V.Undef)) * jy_379))))), Arr(((V)((u1_375 + ((ToNum(Call(J_380, V.Undef)) * ju_378) * 0.7)))), ((V)((((y0_376 + y1_377) / 2D) + (ToNum(Call(J_380, V.Undef)) * jy_379))))), Arr(((V)((u1_375 + (ToNum(Call(J_380, V.Undef)) * ju_378)))), ((V)((y1_377 + (ToNum(Call(J_380, V.Undef)) * jy_379))))), Arr(((V)((((u0_374 + u1_375) / 2D) + (ToNum(Call(J_380, V.Undef)) * ju_378)))), ((V)((y1_377 + ((ToNum(Call(J_380, V.Undef)) * jy_379) * 0.7))))), Arr(((V)((u0_374 + (ToNum(Call(J_380, V.Undef)) * ju_378)))), ((V)((y1_377 + (ToNum(Call(J_380, V.Undef)) * jy_379))))), Arr(((V)((u0_374 + ((ToNum(Call(J_380, V.Undef)) * ju_378) * 0.7)))), ((V)((((y0_376 + y1_377) / 2D) + (ToNum(Call(J_380, V.Undef)) * jy_379))))));
col_382 = Call(shade_10, V.Undef, GetIdx(TC_351, ((double)(ToInt32((ToNum(Call(R_346, V.Undef)) * ToNum(GetLen(TC_351)))) | ToInt32(0D)))), ((V)((0.93 + (ToNum(Call(R_346, V.Undef)) * 0.12)))));
tiles_353.S(string.Concat("<path d=\"", ToStr(Call(polyW_22, V.Undef, P_381)), "\" fill=\"", ToStr(col_382), "\"/>"));
hi_355.V(Call(lineW_23, V.Undef, Arr(GetI(P_381, 6), GetI(P_381, 7), GetI(P_381, 0), GetI(P_381, 1), GetI(P_381, 2))));
lo_356.V(Call(lineW_23, V.Undef, Arr(GetI(P_381, 2), GetI(P_381, 3), GetI(P_381, 4), GetI(P_381, 5), GetI(P_381, 6))));
fu_383 = (u0_374 + ((u1_375 - u0_374) * (LtN(Call(R_346, V.Undef), 0.5) ? 0.25 : 0.75)));
fy_384 = (y0_376 + ((y1_377 - y0_376) * (LtN(Call(R_346, V.Undef), 0.5) ? 0.25 : 0.75)));
pf_385 = CallT(W_21, V.Undef, ((V)(fu_383)), ((V)(fy_384)));
k_386 = Call(K_29, V.Undef, ((V)(fy_384)));
fx_354.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, pf_385.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, pf_385.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_386)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_386)))))), "\" fill=\"url(#q27f)\"/>"));
if (LtN(Call(R_346, V.Undef), 0.4)) {
Tup pl_394 = default;
pl_394 = CallT(W_21, V.Undef, ((V)((u0_374 + ((u1_375 - u0_374) * (0.3 + (ToNum(Call(R_346, V.Undef)) * 0.4)))))), ((V)((y0_376 + ((y1_377 - y0_376) * (0.3 + (ToNum(Call(R_346, V.Undef)) * 0.4)))))));
fx_354.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, pl_394.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, pl_394.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.2 * ToNum(k_386)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(k_386)))))), "\" fill=\"url(#q27l)\"/>"));
}
{
double n_395 = 0;
n_395 = 0D;
while (true) {
if (!((n_395 < 4D))) break;
OpSetK(pits_357, ((V)((n_395 % 2D))), 0, Call(dotD_33, V.Undef, ((V)((u0_374 + ((u1_375 - u0_374) * (0.1 + (ToNum(Call(R_346, V.Undef)) * 0.8)))))), ((V)((y0_376 + ((y1_377 - y0_376) * (0.1 + (ToNum(Call(R_346, V.Undef)) * 0.8)))))), ((V)((0.07 + (ToNum(Call(R_346, V.Undef)) * 0.09))))));
n_395++;
}
}
i_372++;
}
}
j_370++;
}
}
s_352.S(tiles_353.Str).S(fx_354.Str).S(string.Concat("<path d=\"", ToStr(GetI(pits_357, 0)), "\" fill=\"#5a2612\" opacity=\"0.6\"/><path d=\"", ToStr(GetI(pits_357, 1)), "\" fill=\"#f6dcc0\" opacity=\"0.5\"/>"));
s_352.S(string.Concat("<path d=\"", hi_355.Str, "\" stroke=\"#f0a070\" stroke-width=\"0.26\" fill=\"none\" opacity=\"0.6\" stroke-linejoin=\"round\"/><path d=\"", lo_356.Str, "\" stroke=\"#6a2a12\" stroke-width=\"0.32\" fill=\"none\" opacity=\"0.55\" stroke-linejoin=\"round\"/>"));
s_352.S("<g filter=\"url(#fb1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis403, int _argc397, V _a399, V _a400, V _a401, V _a402, V[] _rest398) => {
return Call(dot_32, V.Undef, Call(R_346, V.Undef), ((V)((0.1 + (ToNum(Call(R_346, V.Undef)) * 0.9)))), ((V)((0.5 + (ToNum(Call(R_346, V.Undef)) * 0.9)))), ((V)(string.Concat("fill=\"#f4e6d4\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.18 + (ToNum(Call(R_346, V.Undef)) * 0.15)))))), "\""))));
}, 0, "", true)), "join", ref _mc369[14], ((V)("")))).S("</g>");
paw_358 = Fn((V _arrowThis413, int _argc404, V u_410, V y_411, V a_412, V _a409, V[] _rest405) => {
V p_414 = default;
double k_415 = 0;
double sq_416 = 0;
p_414 = Call(W_21, V.Undef, u_410, y_411);
k_415 = (ToNum(Call(K_29, V.Undef, y_411)) * 1.35);
sq_416 = 0.62;
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(pt_30, V.Undef, p_414)), ") scale(", ToStr(Call(n4_17, V.Undef, ((V)(k_415)))), " ", ToStr(Call(n4_17, V.Undef, ((V)((k_415 * sq_416))))), ") rotate(", ToStr(a_412), ")\" fill=\"#6a2810\" opacity=\"0.78\"><ellipse cx=\"0\" cy=\"0.5\" rx=\"0.9\" ry=\"0.75\"/><ellipse cx=\"-1\" cy=\"-0.6\" rx=\"0.32\" ry=\"0.42\"/><ellipse cx=\"-0.36\" cy=\"-1.05\" rx=\"0.32\" ry=\"0.42\"/><ellipse cx=\"0.36\" cy=\"-1.05\" rx=\"0.32\" ry=\"0.42\"/><ellipse cx=\"1\" cy=\"-0.6\" rx=\"0.32\" ry=\"0.42\"/></g>")));
return default;
}, 3, "", true);
s_352.V(Add(Add(Call(paw_358, V.Undef, ((V)(0.62)), ((V)(0.55)), ((V)(20D))), Call(paw_358, V.Undef, ((V)(0.67)), ((V)(0.42)), ((V)(30D)))), Call(paw_358, V.Undef, ((V)(0.71)), ((V)(0.29)), ((V)(22D)))));
s_352.V(Add(Call(fblot_20, V.Undef, ((V)("quarry")), ((V)(18D)), Arr(((V)("#e08a5a")), ((V)("#7a3418"))), ((V)(0.16)), ((V)(8D))), Call(refl_35, V.Undef, ((V)(0.15)), ((V)("#ffe2c8")))));
return Call(FL_19, V.Undef, ((V)(s_352.Str)));
return default;
}, 0, "fQuarry", false);
fOak_41 = Fn((V _self417, int _argc418, V _a420, V _a421, V _a422, V _a423, V[] _rest419) => {
MC[] _mc536 = _mc;
V R_424 = default;
double NP_425 = 0;
V PC_426 = default;
JsStrBuf s_427 = null;
JsStrBuf gr_428 = null;
JsStrBuf br_429 = null;
JsStrBuf cat_430 = null;
JsStrBuf kn_431 = null;
JsStrBuf ends_432 = null;
JsStrBuf pegs_433 = null;
JsStrBuf sc_434 = null;
JsStrBuf dn_435 = null;
JsStrBuf wh_436 = null;
JsStrBuf ck_437 = null;
if (_self417.IsNullish) _self417 = GlobalV;
R_424 = Call(rng_13, V.Undef, ((V)("oak27")));
NP_425 = 10D;
PC_426 = Arr(((V)("#a88664")), ((V)("#9c7a58")), ((V)("#b39270")), ((V)("#8f6e50")), ((V)("#a5835f")), ((V)("#b99a78")), ((V)("#987454")));
s_427 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#2e1e12\"/>");
gr_428 = new JsStrBuf("");
br_429 = new JsStrBuf("");
cat_430 = JsStrBuf.Local("");
kn_431 = JsStrBuf.Local("");
ends_432 = JsStrBuf.Local("");
pegs_433 = new JsStrBuf("");
sc_434 = JsStrBuf.Local("");
dn_435 = new JsStrBuf("");
wh_436 = new JsStrBuf("");
ck_437 = new JsStrBuf("");
{
double i_438 = 0;
i_438 = 0D;
while (true) {
if (!((i_438 < NP_425))) break;
double u0_440 = 0;
double u1_441 = 0;
double cw_442 = 0;
double y_443 = 0;
u0_440 = (i_438 / NP_425);
u1_441 = ((i_438 + 1D) / NP_425);
cw_442 = (u1_441 - u0_440);
y_443 = ((-ToNum(Call(R_424, V.Undef))) * 0.6);
while ((y_443 < 1.03)) {
double L_444 = 0;
double ya_445 = 0;
double yb_446 = 0;
V Q_447 = default;
L_444 = (0.45 + (ToNum(Call(R_424, V.Undef)) * 0.75));
ya_445 = Max(y_443, (-0.02));
yb_446 = Min((y_443 + L_444), 1.04);
Q_447 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("oakp").N(i_438).S("_").V(Call(f1_16, V.Undef, ((V)(y_443)))).End())));
s_427.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)((u0_440 + 0.0025))), ((V)(ya_445)), ((V)((u1_441 - 0.0025))), ((V)(yb_446)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(PC_426, ((double)(ToInt32((ToNum(Call(Q_447, V.Undef)) * ToNum(GetLen(PC_426)))) | ToInt32(0D)))), ((V)((0.94 + (ToNum(Call(Q_447, V.Undef)) * 0.1)))))), "\"/>"));
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis454, int _argc448, V _a450, V _a451, V _a452, V _a453, V[] _rest449) => {
double f_455 = 0;
double a_456 = 0;
double ph_457 = 0;
double w_458 = 0;
f_455 = (0.08 + (ToNum(Call(Q_447, V.Undef)) * 0.84));
a_456 = (0.02 + (ToNum(Call(Q_447, V.Undef)) * 0.05));
ph_457 = (ToNum(Call(Q_447, V.Undef)) * 6D);
w_458 = (1D + (ToNum(Call(Q_447, V.Undef)) * 2D));
gr_428.V(Call(crvW_24, V.Undef, Call(rep_18, V.Undef, ((V)(8D)), FnTup((V _arrowThis466, int _argc459, V j_465, V _a462, V _a463, V _a464, V[] _rest460) => {
double t_467 = 0;
t_467 = (ToNum(j_465) / 7D);
return new Tup(((V)((u0_440 + (cw_442 * Min(0.96, Max(0.04, (f_455 + (a_456 * FdLibm.Sin((((t_467 * w_458) * 3D) + ph_457)))))))))), ((V)((ya_445 + (t_467 * (yb_446 - ya_445))))));
return default;
}, 1, "", true))));
return default;
}, 0, "", true));
Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis474, int _argc468, V _a470, V _a471, V _a472, V _a473, V[] _rest469) => {
double f_475 = 0;
double t0_476 = 0;
double l_477 = 0;
f_475 = (0.05 + (ToNum(Call(Q_447, V.Undef)) * 0.9));
t0_476 = (ToNum(Call(Q_447, V.Undef)) * 0.8);
l_477 = (0.05 + (ToNum(Call(Q_447, V.Undef)) * 0.2));
br_429.V(Call(lineW_23, V.Undef, Arr(Arr(((V)((u0_440 + (cw_442 * f_475)))), ((V)((ya_445 + ((yb_446 - ya_445) * t0_476))))), Arr(((V)((u0_440 + (cw_442 * (f_475 + ((ToNum(Call(Q_447, V.Undef)) - 0.5) * 0.02)))))), ((V)((ya_445 + ((yb_446 - ya_445) * Min(1D, (t0_476 + l_477))))))))));
return default;
}, 0, "", true));
if (LtN(Call(Q_447, V.Undef), 0.45)) {
double uc_478 = 0;
double yc_479 = 0;
uc_478 = (u0_440 + (cw_442 * (0.3 + (ToNum(Call(Q_447, V.Undef)) * 0.4))));
yc_479 = (ya_445 + ((yb_446 - ya_445) * (0.2 + (ToNum(Call(Q_447, V.Undef)) * 0.5))));
{
double n_480 = 0;
n_480 = 1D;
while (true) {
if (!((n_480 <= 4D))) break;
double w_482 = 0;
double h_483 = 0;
w_482 = ((cw_442 * 0.09) * n_480);
h_483 = (0.035 * n_480);
cat_430.V(Call(crvW_24, V.Undef, Arr(Arr(((V)((uc_478 - w_482))), ((V)((yc_479 + h_483)))), Arr(((V)((uc_478 - (w_482 * 0.55)))), ((V)((yc_479 + (h_483 * 0.3))))), Arr(((V)(uc_478)), ((V)(yc_479))), Arr(((V)((uc_478 + (w_482 * 0.55)))), ((V)((yc_479 + (h_483 * 0.3))))), Arr(((V)((uc_478 + w_482))), ((V)((yc_479 + h_483)))))));
n_480++;
}
}
}
if (LtN(Call(Q_447, V.Undef), 0.4)) {
double ku_484 = 0;
double ky_485 = 0;
double r_486 = 0;
ku_484 = (u0_440 + (cw_442 * (0.25 + (ToNum(Call(Q_447, V.Undef)) * 0.5))));
ky_485 = (ya_445 + ((yb_446 - ya_445) * (0.2 + (ToNum(Call(Q_447, V.Undef)) * 0.6))));
r_486 = (0.45 + (ToNum(Call(Q_447, V.Undef)) * 0.35));
kn_431.V(Add(Add(Add(Call(dot_32, V.Undef, ((V)(ku_484)), ((V)(ky_485)), ((V)((r_486 * 1.6))), ((V)("fill=\"#6a4a30\" opacity=\"0.45\""))), Call(dot_32, V.Undef, ((V)(ku_484)), ((V)(ky_485)), ((V)(r_486)), ((V)("fill=\"#3e2616\"")))), Call(dot_32, V.Undef, ((V)(ku_484)), ((V)(ky_485)), ((V)((r_486 * 0.55))), ((V)("fill=\"#26160c\"")))), Call(dot_32, V.Undef, ((V)(ku_484)), ((V)(ky_485)), ((V)((r_486 * 1.25))), ((V)("fill=\"none\" stroke=\"#4a3020\" stroke-width=\"0.18\" opacity=\"0.7\"")))));
Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis493, int _argc487, V _a489, V _a490, V _a491, V _a492, V[] _rest488) => {
ck_437.V(Call(lineW_23, V.Undef, Call(walk_36, V.Undef, Q_447, ((V)(ku_484)), ((V)(ky_485)), ((V)(((ToNum(Call(Q_447, V.Undef)) - 0.5) * 0.004))), ((V)(((LtN(Call(Q_447, V.Undef), 0.5) ? (-1D) : 1D) * 0.014))), ((V)(3D)), ((V)(0.004)))));
return default;
}, 0, "", true));
}
if (LtN(Call(Q_447, V.Undef), 0.35)) {
double cu_494 = 0;
double cy0_495 = 0;
cu_494 = (u0_440 + (cw_442 * (0.2 + (ToNum(Call(Q_447, V.Undef)) * 0.6))));
cy0_495 = (ya_445 + (((yb_446 - ya_445) * ToNum(Call(Q_447, V.Undef))) * 0.5));
ck_437.V(Call(lineW_23, V.Undef, Call(walk_36, V.Undef, Q_447, ((V)(cu_494)), ((V)(cy0_495)), ((V)(((ToNum(Call(Q_447, V.Undef)) - 0.5) * 0.003))), ((V)(0.025)), ((V)(4D)), ((V)(0.003)))));
}
{
double t_496 = 0;
t_496 = 0.12;
while (true) {
if (!((t_496 < 1D))) break;
double yy_498 = 0;
double h_499 = 0;
yy_498 = (ya_445 + ((yb_446 - ya_445) * t_496));
h_499 = (0.02 + (ToNum(Call(Q_447, V.Undef)) * 0.015));
sc_434.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)((u0_440 + 0.003))), ((V)(yy_498)), ((V)((u1_441 - 0.003))), ((V)((yy_498 + h_499))))), "\" fill=\"", (LtN(Call(Q_447, V.Undef), 0.5) ? "#f4dcb8" : "#3a2414"), "\" opacity=\"0.08\"/>"));
t_496 = (t_496 + (0.14 + (ToNum(Call(Q_447, V.Undef)) * 0.08)));
}
}
Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis506, int _argc500, V _a502, V _a503, V _a504, V _a505, V[] _rest501) => {
V p_507 = default;
V k_508 = default;
p_507 = Call(W_21, V.Undef, ((V)((u0_440 + (cw_442 * (0.15 + (ToNum(Call(Q_447, V.Undef)) * 0.7)))))), ((V)((ya_445 + ((yb_446 - ya_445) * ToNum(Call(Q_447, V.Undef)))))));
k_508 = Call(K_29, V.Undef, ((V)((ya_445 + ((yb_446 - ya_445) * 0.5)))));
dn_435.S(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, p_507)), "q", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_508)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_508)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(k_508)))))), " 0\" stroke=\"#3e2818\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.2 * ToNum(k_508)))))), "\" fill=\"none\" opacity=\"0.6\"/>"));
return default;
}, 0, "", true));
if (LtN(Call(Q_447, V.Undef), 0.3)) {
double wu_509 = 0;
double wy_510 = 0;
wu_509 = (u0_440 + (cw_442 * (0.2 + (ToNum(Call(Q_447, V.Undef)) * 0.6))));
wy_510 = (ya_445 + ((yb_446 - ya_445) * ToNum(Call(Q_447, V.Undef))));
Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis517, int _argc511, V _a513, V _a514, V _a515, V _a516, V[] _rest512) => {
return ((V)(wh_436.V(Call(dotD_33, V.Undef, ((V)((wu_509 + ((ToNum(Call(Q_447, V.Undef)) - 0.5) * 0.02)))), ((V)((wy_510 + ((ToNum(Call(Q_447, V.Undef)) - 0.5) * 0.04)))), ((V)(0.09)))).Str));
}, 0, "", true));
}
if ((y_443 > 0D)) {
ends_432.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u0_440)), ((V)(y_443))), Arr(((V)(u1_441)), ((V)(y_443))))));
}
InvokeC(Arr(((V)(y_443)), ((V)((y_443 + L_444)))), "forEach", ref _mc536[16], Fn((V _arrowThis525, int _argc518, V ye_524, V _a521, V _a522, V _a523, V[] _rest519) => {
MC[] _mc535 = _mc;
if ((GtN(ye_524, 0D) && LtN(ye_524, 1.02))) {
InvokeC(Arr(((V)(0.3)), ((V)(0.7))), "forEach", ref _mc535[15], Fn((V _arrowThis533, int _argc526, V f_532, V _a529, V _a530, V _a531, V[] _rest527) => {
V ey_534 = default;
ey_534 = Add(ye_524, ((V)((SEqN(ye_524, y_443) ? 0.018 : (-0.018)))));
pegs_433.V(Call(polyW_22, V.Undef, Arr(Arr(((V)(((u0_440 + (cw_442 * ToNum(f_532))) - 0.004))), ((V)((ToNum(ey_534) - 0.006)))), Arr(((V)(((u0_440 + (cw_442 * ToNum(f_532))) + 0.004))), ((V)((ToNum(ey_534) - 0.006)))), Arr(((V)(((u0_440 + (cw_442 * ToNum(f_532))) + 0.004))), Add(ey_534, ((V)(0.006)))), Arr(((V)(((u0_440 + (cw_442 * ToNum(f_532))) - 0.004))), Add(ey_534, ((V)(0.006)))))));
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
y_443 = (y_443 + L_444);
}
i_438++;
}
}
s_427.S(sc_434.Str).S(string.Concat("<path d=\"", gr_428.Str, "\" stroke=\"#5a3c24\" stroke-width=\"0.17\" fill=\"none\" opacity=\"0.3\"/><path d=\"", br_429.Str, "\" stroke=\"#e2cfae\" stroke-width=\"0.1\" fill=\"none\" opacity=\"0.35\"/><path d=\"", cat_430.Str, "\" stroke=\"#5a3c24\" stroke-width=\"0.2\" fill=\"none\" opacity=\"0.32\"/>"));
s_427.S(kn_431.Str).S(string.Concat("<path d=\"", ck_437.Str, "\" stroke=\"#2a1a0e\" stroke-width=\"0.24\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ck_437.Str, "\" stroke=\"#c9a878\" stroke-width=\"0.1\" fill=\"none\" transform=\"translate(0.15 0.1)\" opacity=\"0.6\"/>")).S(dn_435.Str).S(string.Concat("<path d=\"", wh_436.Str, "\" fill=\"#24140a\"/>"));
s_427.S(string.Concat("<path d=\"", pegs_433.Str, "\" fill=\"#5a3a22\" stroke=\"#2e1c10\" stroke-width=\"0.15\"/>"));
s_427.V(Call(fblot_20, V.Undef, ((V)("oak")), ((V)(20D)), Arr(((V)("#c8b8a0")), ((V)("#6e5440")), ((V)("#b89a74"))), ((V)(0.22)), ((V)(8D))));
s_427.S(string.Concat("<path d=\"", ends_432.Str, "\" stroke=\"#2a1a0e\" stroke-width=\"0.32\" opacity=\"0.9\"/><path d=\"", ends_432.Str, "\" stroke=\"#e8cfa6\" stroke-width=\"0.12\" opacity=\"0.35\" transform=\"translate(0 0.22)\"/>"));
s_427.S(string.Concat("<path d=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)((NP_425 - 1D))), Fn((V _arrowThis544, int _argc537, V i_543, V _a540, V _a541, V _a542, V[] _rest538) => {
return Call(lineW_23, V.Undef, Arr(Arr(((V)((ToNum(Add(i_543, ((V)(1D)))) / NP_425))), ((V)((-0.02)))), Arr(((V)((ToNum(Add(i_543, ((V)(1D)))) / NP_425))), ((V)(1.04)))));
}, 1, "", true)), "join", ref _mc536[17], ((V)("")))), "\" stroke=\"#e8cfa6\" stroke-width=\"0.14\" opacity=\"0.3\" transform=\"translate(0.26 0)\"/>"));
s_427.V(Call(refl_35, V.Undef, ((V)(0.1)), ((V)("#fff0d8"))));
return Call(FL_19, V.Undef, ((V)(s_427.Str)));
return default;
}, 0, "fOak", false);
fCush_42 = Fn((V _self545, int _argc546, V _a548, V _a549, V _a550, V _a551, V[] _rest547) => {
MC[] _mc697 = _mc;
V R_552 = default;
double NU_553 = 0;
double NV_554 = 0;
double y00_555 = 0;
double gu_556 = 0;
double gy_557 = 0;
double ru_558 = 0;
double ry_559 = 0;
V yj_560 = default;
V SC_561 = default;
JsStrBuf s_562 = null;
JsStrBuf gl_563 = null;
JsStrBuf pads_564 = null;
JsStrBuf clip_565 = null;
V vein_566 = default;
JsStrBuf cloud_567 = null;
JsStrBuf grey_568 = null;
JsStrBuf gold_569 = null;
JsStrBuf fine_570 = null;
if (_self545.IsNullish) _self545 = GlobalV;
R_552 = Call(rng_13, V.Undef, ((V)("cush27b")));
NU_553 = 4D;
NV_554 = 3D;
y00_555 = 0.05;
gu_556 = 0.0045;
gy_557 = 0.008;
ru_558 = 0.012;
ry_559 = 0.022;
yj_560 = Fn((V _arrowThis578, int _argc571, V j_577, V _a574, V _a575, V _a576, V[] _rest572) => {
return ((V)((y00_555 + ((ToNum(j_577) * (1D - y00_555)) / NV_554))));
}, 1, "", true);
SC_561 = Arr(((V)("#f4eee4")), ((V)("#f1eadf")), ((V)("#f6f1e8")), ((V)("#efe7da")));
s_562 = new JsStrBuf(string.Concat("<defs><radialGradient id=\"c27h\" cx=\"50%\" cy=\"62%\" r=\"65%\"><stop offset=\"0\" stop-color=\"#ffb062\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#ffb062\" stop-opacity=\"0\"/></radialGradient>", "<linearGradient id=\"c27b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a5f1e\"/><stop offset=\"0.3\" stop-color=\"#f2cf7a\"/><stop offset=\"0.5\" stop-color=\"#fff0b8\"/><stop offset=\"0.7\" stop-color=\"#d9a84a\"/><stop offset=\"1\" stop-color=\"#8a5f1e\"/></linearGradient>", "<linearGradient id=\"c27g\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"30\" y2=\"0\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff4c8\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/>", "<animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-40 0;-40 0;110 0\" keyTimes=\"0;0.45;1\" dur=\"9s\" repeatCount=\"indefinite\"/></linearGradient></defs><rect width=\"80\" height=\"56\" fill=\"#a87a32\"/>"));
gl_563 = JsStrBuf.Local("");
{
double i_579 = 0;
i_579 = 0D;
while (true) {
if (!((i_579 <= NU_553))) break;
gl_563.V(Call(lineW_23, V.Undef, Arr(Arr(((V)((i_579 / NU_553))), ((V)(y00_555))), Arr(((V)((i_579 / NU_553))), ((V)(1.05))))));
i_579++;
}
}
{
double j_581 = 0;
j_581 = 0D;
while (true) {
if (!((j_581 <= NV_554))) break;
gl_563.V(Call(lineW_23, V.Undef, Arr(Arr(((V)((-0.02))), Call(yj_560, V.Undef, ((V)(j_581)))), Arr(((V)(1.02)), Call(yj_560, V.Undef, ((V)(j_581)))))));
j_581++;
}
}
s_562.S(string.Concat("<path d=\"", gl_563.Str, "\" stroke=\"url(#c27b)\" stroke-width=\"0.9\" fill=\"none\"/><path d=\"", gl_563.Str, "\" stroke=\"#ffb45a\" stroke-width=\"2.6\" fill=\"none\" opacity=\"0.18\" filter=\"url(#fb2)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.08;0.3;0.08")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"));
pads_564 = JsStrBuf.Local("");
clip_565 = JsStrBuf.Local("");
{
double j_583 = 0;
j_583 = 0D;
while (true) {
if (!((j_583 < NV_554))) break;
{
double i_585 = 0;
i_585 = 0D;
while (true) {
if (!((i_585 < NU_553))) break;
double u0_587 = 0;
double u1_588 = 0;
V y0_589 = default;
double y1_590 = 0;
double du_591 = 0;
double dy_592 = 0;
V col_593 = default;
u0_587 = ((i_585 / NU_553) + gu_556);
u1_588 = (((i_585 + 1D) / NU_553) - gu_556);
y0_589 = Add(Call(yj_560, V.Undef, ((V)(j_583))), ((V)(gy_557)));
y1_590 = (ToNum(Call(yj_560, V.Undef, ((V)((j_583 + 1D))))) - gy_557);
du_591 = (u1_588 - u0_587);
dy_592 = (y1_590 - ToNum(y0_589));
col_593 = Call(shade_10, V.Undef, GetIdx(SC_561, ((i_585 + (j_583 * 2D)) % 4D)), ((V)((0.99 + (ToNum(Call(R_552, V.Undef)) * 0.02)))));
pads_564.S(string.Concat("<path d=\"", ToStr(Call(rrW_34, V.Undef, ((V)(u0_587)), y0_589, ((V)(u1_588)), ((V)(y1_590)), ((V)(ru_558)), ((V)(ry_559)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_593, ((V)(0.8)))), "\"/><path d=\"", ToStr(Call(rrW_34, V.Undef, ((V)(u0_587)), y0_589, ((V)((u1_588 - (du_591 * 0.012)))), ((V)((y1_590 - (dy_592 * 0.03)))), ((V)(ru_558)), ((V)(ry_559)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_593, ((V)(0.92)))), "\"/>")).S(string.Concat("<path d=\"", ToStr(Call(rrW_34, V.Undef, ((V)((u0_587 + (du_591 * 0.016)))), Add(y0_589, ((V)((dy_592 * 0.025)))), ((V)((u1_588 - (du_591 * 0.02)))), ((V)((y1_590 - (dy_592 * 0.055)))), ((V)(ru_558)), ((V)(ry_559)))), "\" fill=\"", ToStr(col_593), "\"/>"));
clip_565.V(Call(rrW_34, V.Undef, ((V)((u0_587 + (du_591 * 0.016)))), Add(y0_589, ((V)((dy_592 * 0.025)))), ((V)((u1_588 - (du_591 * 0.02)))), ((V)((y1_590 - (dy_592 * 0.055)))), ((V)(ru_558)), ((V)(ry_559))));
i_585++;
}
}
j_583++;
}
}
s_562.S(string.Concat("<defs><clipPath id=\"c27c\"><path d=\"", clip_565.Str, "\"/></clipPath></defs>")).S(pads_564.Str);
vein_566 = Fn((V _arrowThis605, int _argc594, V c_600, V ph_601, V ph2_602, V amp_603, V[] _rest595) => {
V side_604 = default;
side_604 = (_argc594 > 4 ? _rest595[0] : V.Undef);
return Call(rep_18, V.Undef, ((V)(13D)), FnTup((V _arrowThis613, int _argc606, V q_612, V _a609, V _a610, V _a611, V[] _rest607) => {
double y_614 = 0;
V x_615 = default;
y_614 = ((-0.05) + (ToNum(q_612) * 0.095));
x_615 = Add(Add(Add(c_600, ((V)((ToNum(amp_603) * FdLibm.Sin(ToNum(Add(((V)((y_614 * 3.2))), ph_601))))))), ((V)((0.03 * FdLibm.Sin(ToNum(Add(((V)((y_614 * 9D))), ph2_602))))))), ((V)((0.12 * y_614))));
return new Tup((Truthy(side_604) ? ((V)((1D - ToNum(x_615)))) : x_615), ((V)(y_614)));
return default;
}, 1, "", true));
}, 5, "", true);
cloud_567 = new JsStrBuf("");
grey_568 = new JsStrBuf("");
gold_569 = new JsStrBuf("");
fine_570 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis623, int _argc616, V k_622, V _a619, V _a620, V _a621, V[] _rest617) => {
MC[] _mc647 = _mc;
double c_624 = 0;
double ph_625 = 0;
double ph2_626 = 0;
double amp_627 = 0;
c_624 = ((0.06 + (ToNum(k_622) * 0.11)) + (ToNum(Call(R_552, V.Undef)) * 0.04));
ph_625 = (ToNum(Call(R_552, V.Undef)) * 6D);
ph2_626 = (ToNum(Call(R_552, V.Undef)) * 6D);
amp_627 = (0.04 + (ToNum(Call(R_552, V.Undef)) * 0.05));
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _mc647[19], Fn((V _arrowThis635, int _argc628, V sd_634, V _a631, V _a632, V _a633, V[] _rest629) => {
V d_636 = default;
d_636 = Call(crvW_24, V.Undef, Call(vein_566, V.Undef, ((V)(c_624)), ((V)(ph_625)), ((V)(ph2_626)), ((V)(amp_627)), sd_634));
cloud_567.V(d_636);
if (((ToNum(k_622) % 2D) == 0D)) {
gold_569.V(d_636);
} else {
grey_568.V(d_636);
}
Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis643, int _argc637, V _a639, V _a640, V _a641, V _a642, V[] _rest638) => {
MC[] _mc646 = _mc;
V P_644 = default;
double st_645 = 0;
P_644 = Call(vein_566, V.Undef, ((V)((c_624 + ((ToNum(Call(R_552, V.Undef)) - 0.5) * 0.05)))), ((V)((ph_625 + 0.4))), ((V)((ph2_626 + 1D))), ((V)((amp_627 * 0.6))), sd_634);
st_645 = (2D + ((double)(ToInt32((ToNum(Call(R_552, V.Undef)) * 6D)) | ToInt32(0D))));
fine_570.V(Call(crvW_24, V.Undef, InvokeC(P_644, "slice", ref _mc646[18], ((V)(st_645)), ((V)((st_645 + 4D))))));
return default;
}, 0, "", true));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
s_562.S(string.Concat("<g clip-path=\"url(#c27c)\"><g filter=\"url(#fb2)\"><path d=\"", cloud_567.Str, "\" stroke=\"#b9b2a8\" stroke-width=\"2.2\" fill=\"none\" opacity=\"0.35\"/></g><path d=\"", grey_568.Str, "\" stroke=\"#8e877e\" stroke-width=\"0.32\" fill=\"none\" opacity=\"0.75\"/>")).S(string.Concat("<path d=\"", gold_569.Str, "\" stroke=\"#b8893a\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.5\" filter=\"url(#fb1)\"/><path d=\"", gold_569.Str, "\" stroke=\"#c99a44\" stroke-width=\"0.22\" fill=\"none\"/><path d=\"", fine_570.Str, "\" stroke=\"#9a938a\" stroke-width=\"0.13\" fill=\"none\" opacity=\"0.6\"/>")).V(Call(fblot_20, V.Undef, ((V)("cush27")), ((V)(16D)), Arr(((V)("#ffffff")), ((V)("#e8dfd0"))), ((V)(0.35)), ((V)(9D)))).S("</g>");
{
double j_648 = 0;
j_648 = 0D;
while (true) {
if (!((j_648 < NV_554))) break;
{
double i_650 = 0;
i_650 = 0D;
while (true) {
if (!((i_650 < NU_553))) break;
double u0_652 = 0;
double u1_653 = 0;
V y0_654 = default;
double y1_655 = 0;
double du_656 = 0;
double dy_657 = 0;
u0_652 = ((i_650 / NU_553) + gu_556);
u1_653 = (((i_650 + 1D) / NU_553) - gu_556);
y0_654 = Add(Call(yj_560, V.Undef, ((V)(j_648))), ((V)(gy_557)));
y1_655 = (ToNum(Call(yj_560, V.Undef, ((V)((j_648 + 1D))))) - gy_557);
du_656 = (u1_653 - u0_652);
dy_657 = (y1_655 - ToNum(y0_654));
s_562.S(string.Concat("<path d=\"", ToStr(Call(rrW_34, V.Undef, ((V)((u0_652 + (du_656 * 0.1)))), Add(y0_654, ((V)((dy_657 * 0.1)))), ((V)((u1_653 - (du_656 * 0.2)))), ((V)((y1_655 - (dy_657 * 0.32)))), ((V)((ru_558 * 3D))), ((V)((ry_559 * 3D))))), "\" fill=\"#ffffff\" opacity=\"0.22\" filter=\"url(#fb2)\"/>")).S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)((u0_652 + (du_656 * 0.018)))), ((V)((y1_655 - (dy_657 * 0.15))))), Arr(((V)((u0_652 + (du_656 * 0.018)))), Add(y0_654, ((V)((dy_657 * 0.06))))), Arr(((V)((u0_652 + (du_656 * 0.05)))), Add(y0_654, ((V)((dy_657 * 0.028))))), Arr(((V)((u1_653 - (du_656 * 0.06)))), Add(y0_654, ((V)((dy_657 * 0.028)))))))), "\" stroke=\"#ffffff\" stroke-width=\"0.32\" fill=\"none\" opacity=\"0.8\" stroke-linecap=\"round\"/>"));
i_650++;
}
}
j_648++;
}
}
s_562.S(string.Concat("<path d=\"", gl_563.Str, "\" stroke=\"#fff3c8\" stroke-width=\"0.14\" fill=\"none\" opacity=\"0.8\" transform=\"translate(-0.08 -0.1)\"/><path d=\"", gl_563.Str, "\" stroke=\"url(#c27g)\" stroke-width=\"0.6\" fill=\"none\"/>"));
{
double j_658 = 0;
j_658 = 1D;
while (true) {
if (!((j_658 < NV_554))) break;
{
double i_660 = 0;
i_660 = 1D;
while (true) {
if (!((i_660 < NU_553))) break;
double u_662 = 0;
V y_663 = default;
double a_664 = 0;
double b2_665 = 0;
V D_666 = default;
V di_667 = default;
Tup p_668 = default;
V k_669 = default;
u_662 = (i_660 / NU_553);
y_663 = Call(yj_560, V.Undef, ((V)(j_658)));
a_664 = 0.016;
b2_665 = 0.03;
D_666 = Call(polyW_22, V.Undef, Arr(Arr(((V)(u_662)), ((V)((ToNum(y_663) - b2_665)))), Arr(((V)((u_662 + a_664))), y_663), Arr(((V)(u_662)), Add(y_663, ((V)(b2_665)))), Arr(((V)((u_662 - a_664))), y_663)));
di_667 = Call(polyW_22, V.Undef, Arr(Arr(((V)(u_662)), ((V)((ToNum(y_663) - (b2_665 * 0.5))))), Arr(((V)((u_662 + (a_664 * 0.5)))), y_663), Arr(((V)(u_662)), Add(y_663, ((V)((b2_665 * 0.5))))), Arr(((V)((u_662 - (a_664 * 0.5)))), y_663)));
p_668 = CallT(W_21, V.Undef, ((V)(u_662)), y_663);
k_669 = Call(K_29, V.Undef, y_663);
s_562.S(string.Concat("<path d=\"", ToStr(D_666), "\" fill=\"#000000\" opacity=\"0.25\" transform=\"translate(0.25 0.3)\" filter=\"url(#fb1)\"/><path d=\"", ToStr(D_666), "\" fill=\"url(#c27b)\" stroke=\"#7a5418\" stroke-width=\"0.15\"/><path d=\"", ToStr(di_667), "\" fill=\"#f6efe2\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_668.Get(0)) - (1.6 * ToNum(k_669))))))), " ", ToStr(Call(f1_16, V.Undef, p_668.Get(1))), "H", ToStr(Call(f1_16, V.Undef, Add(p_668.Get(0), ((V)((1.6 * ToNum(k_669))))))), "M", ToStr(Call(f1_16, V.Undef, p_668.Get(0))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_668.Get(1)) - (0.9 * ToNum(k_669))))))), "V", ToStr(Call(f1_16, V.Undef, Add(p_668.Get(1), ((V)((0.9 * ToNum(k_669))))))), "\" stroke=\"#ffffff\" stroke-width=\"0.2\" stroke-linecap=\"round\" opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;0.95;0")), ((V)(6D)), ((V)(((-(i_660 + j_658)) * 1.3))), ((V)(" keyTimes=\"0;0.7;0.8;1\"")))), "</path>"));
i_660++;
}
}
j_658++;
}
}
s_562.S(string.Concat("<path d=\"", ToStr(TR_26), "\" fill=\"url(#c27h)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.35;1;0.35")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"));
InvokeC(Arr(Arr(((V)(0.4)), ((V)(0.66)), ((V)(0D))), Arr(((V)(0.72)), ((V)(0.4)), ((V)(3D)))), "forEach", ref _mc697[20], Fn((V _arrowThis683, int _argc670, V _a672, V _a673, V _a674, V _a675, V[] _rest671) => {
Tup p_684 = default;
V k_685 = default;
V KT_686 = default;
V A_687 = default;
V u_678 = default;
V y_680 = default;
V b_682 = default;
{ V _t676 = ListOf(_a672);
{ V _t677 = GetIdx(_t676, 0D);
u_678 = _t677; }
{ V _t679 = GetIdx(_t676, 1D);
y_680 = _t679; }
{ V _t681 = GetIdx(_t676, 2D);
b_682 = _t681; }
}
p_684 = CallT(W_21, V.Undef, u_678, y_680);
k_685 = Call(K_29, V.Undef, y_680);
KT_686 = ((V)(" keyTimes=\"0;0.2;0.55;1\""));
A_687 = Fn((V _arrowThis696, int _argc688, V at_694, V v_695, V _a692, V _a693, V[] _rest689) => {
return ((V)(string.Concat("<animate attributeName=\"", ToStr(at_694), "\" values=\"", ToStr(v_695), "\"", ToStr(KT_686), " dur=\"6s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)((-ToNum(b_682)))))), "s\" repeatCount=\"indefinite\"/>")));
}, 2, "", true);
s_562.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, p_684.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_684.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((2.2 * ToNum(k_685)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_685)))))), "\" fill=\"#8a7a62\" opacity=\"0\" filter=\"url(#fb1)\">", ToStr(Call(A_687, V.Undef, ((V)("opacity")), ((V)("0;0.22;0;0")))), "</ellipse>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, p_684.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_684.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_685)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_685)))))), "\" fill=\"none\" stroke=\"#ffe2a8\" stroke-width=\"0.28\" opacity=\"0\">", ToStr(Call(A_687, V.Undef, ((V)("rx")), ((V)(string.Concat(ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_685)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_685)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((3.8 * ToNum(k_685)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((3.8 * ToNum(k_685))))))))))), ToStr(Call(A_687, V.Undef, ((V)("ry")), ((V)(string.Concat(ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_685)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_685)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((1.8 * ToNum(k_685)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((1.8 * ToNum(k_685))))))))))), ToStr(Call(A_687, V.Undef, ((V)("opacity")), ((V)("0;0.8;0;0")))), "</ellipse>"));
return default;
}, 1, "", true));
s_562.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)((-0.02))), ((V)((-0.03))), ((V)(1.02)), ((V)((y00_555 - 0.006))))), "\" fill=\"#2a1e14\"/><path d=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(90D)), Fn((V _arrowThis705, int _argc698, V i_704, V _a701, V _a702, V _a703, V[] _rest699) => {
return Call(lineW_23, V.Undef, Arr(Arr(((V)(((ToNum(i_704) / 90D) + 0.003))), ((V)(0.006))), Arr(((V)(((ToNum(i_704) / 90D) + 0.003))), ((V)((y00_555 - 0.014))))));
}, 1, "", true)), "join", ref _mc697[21], ((V)("")))), "\" stroke=\"#b8893a\" stroke-width=\"0.14\" opacity=\"0.7\"/>")).S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)((-0.02))), ((V)(0.003))), Arr(((V)(1.02)), ((V)(0.003)))))), "\" stroke=\"#d9a84a\" stroke-width=\"0.3\"/><path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)((-0.02))), ((V)((y00_555 - 0.006)))), Arr(((V)(1.02)), ((V)((y00_555 - 0.006))))))), "\" stroke=\"url(#c27b)\" stroke-width=\"0.6\"/>"));
s_562.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)(0D)), ((V)((y00_555 - 0.002)))), Arr(((V)(1D)), ((V)((y00_555 - 0.002))))))), "\" stroke=\"#ffd99a\" stroke-width=\"1.8\" opacity=\"0.35\" filter=\"url(#fb2)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.2;0.5;0.2")), ((V)(4D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)(0D)), ((V)((y00_555 - 0.002)))), Arr(((V)(1D)), ((V)((y00_555 - 0.002))))))), "\" stroke=\"#fff1cf\" stroke-width=\"0.2\"/>"));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis713, int _argc706, V i_712, V _a709, V _a710, V _a711, V[] _rest707) => {
double u_714 = 0;
V d_715 = default;
double dur_716 = 0;
double b_717 = 0;
u_714 = ((0.08 + (ToNum(i_712) * 0.14)) + ((ToNum(Call(R_552, V.Undef)) - 0.5) * 0.04));
d_715 = Call(crvW_24, V.Undef, Arr(Arr(((V)(u_714)), ((V)(0.95))), Arr(((V)((u_714 + ((0.5 - u_714) * 0.12)))), ((V)(0.6))), Arr(((V)((u_714 + ((0.5 - u_714) * 0.06)))), ((V)(0.3))), Arr(((V)(u_714)), ((V)((y00_555 + 0.008))))));
dur_716 = (5D + (ToNum(Call(R_552, V.Undef)) * 2D));
b_717 = ((-ToNum(Call(R_552, V.Undef))) * dur_716);
Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis725, int _argc718, V q_724, V _a721, V _a722, V _a723, V[] _rest719) => {
double bb_726 = 0;
bb_726 = (b_717 - ((ToNum(q_724) * dur_716) / 2D));
s_562.S(string.Concat("<circle r=\"0.26\" fill=\"#ffe7a8\"><animateMotion path=\"", ToStr(d_715), "\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)(dur_716)))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(bb_726)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"r\" values=\"0.3;0.22;0.08\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)(dur_716)))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(bb_726)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;0.9;0.9;0\" keyTimes=\"0;0.12;0.85;1\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)(dur_716)))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(bb_726)))), "s\" repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
s_562.V(Call(refl_35, V.Undef, ((V)(0.34)), ((V)("#fffaf0"))));
return Call(FL_19, V.Undef, ((V)(s_562.Str)));
return default;
}, 0, "fCush", false);
cAcou_58 = Fn((V _self727, int _argc728, V G_734, V _a731, V _a732, V _a733, V[] _rest729) => {
MC[] _mc781 = _mc;
IC[] _ic761 = _ic;
V R_735 = default;
double NU_736 = 0;
double NT_737 = 0;
double du_738 = 0;
double dt_739 = 0;
V TC_740 = default;
V gk_741 = default;
V MI_742 = default;
V SG_743 = default;
V FN_744 = default;
JsStrBuf s_745 = null;
JsStrBuf fis_746 = null;
JsStrBuf pin_747 = null;
JsStrBuf eD_748 = null;
JsStrBuf eL_749 = null;
JsStrBuf ov_750 = null;
JsStrBuf gu_751 = null;
if (_self727.IsNullish) _self727 = GlobalV;
R_735 = Call(rng_13, V.Undef, ((V)("acou27")));
NU_736 = 14D;
NT_737 = 5D;
du_738 = (1D / NU_736);
dt_739 = (1D / NT_737);
TC_740 = Arr(((V)("#e8e2cf")), ((V)("#e3dcc6")), ((V)("#ece7d7")), ((V)("#ded6bf")));
gk_741 = Fn((V _arrowThis760, int _argc752, V u_758, V t_759, V _a756, V _a757, V[] _rest753) => {
return ((V)(Max(0D, (1D - Hypot(((ToNum(u_758) - 0.18) / 0.26), ((ToNum(t_759) - 0.72) / 0.45))))));
}, 2, "", true);
MI_742 = Arr(((V)(4D)), ((V)(2D)));
SG_743 = Arr(((V)(9D)), ((V)(3D)));
FN_744 = Arr(((V)(2D)), ((V)(3D)));
s_745 = JsStrBuf.Local(string.Concat("<path d=\"", ToStr(GetC(G_734, "tr", ref _ic761[0])), "\" fill=\"#1c1813\"/>"));
fis_746 = new JsStrBuf("");
pin_747 = new JsStrBuf("");
eD_748 = JsStrBuf.Local("");
eL_749 = JsStrBuf.Local("");
ov_750 = JsStrBuf.Local("");
{
V j_762 = default;
j_762 = ((V)(0D));
while (true) {
V j_762_it = j_762;
if (!(LtN(j_762_it, NT_737))) break;
{
V i_764 = default;
i_764 = ((V)(0D));
while (true) {
V i_764_it = i_764;
if (!(LtN(i_764_it, NU_736))) break;
double u0_766 = 0;
double u1_767 = 0;
double t0_768 = 0;
double t1_769 = 0;
V @is_770 = default;
u0_766 = (ToNum(i_764_it) * du_738);
u1_767 = (u0_766 + du_738);
t0_768 = (ToNum(j_762_it) * dt_739);
t1_769 = (t0_768 + dt_739);
@is_770 = Fn((V _arrowThis778, int _argc771, V A_777, V _a774, V _a775, V _a776, V[] _rest772) => {
return ((SEq(GetI(A_777, 0), i_764_it) && SEq(GetI(A_777, 1), j_762_it)) ? V.True : V.False);
}, 1, "", true);
if (Truthy(((Call(@is_770, V.Undef, MI_742) is var _t779 && Truthy(_t779) ? _t779 : Call(@is_770, V.Undef, FN_744)) is var _t780 && Truthy(_t780) ? _t780 : Call(@is_770, V.Undef, SG_743)))) {
goto _cont765;
}
s_745.S(string.Concat("<path d=\"", ToStr(InvokeC(G_734, "quad", ref _mc781[22], ((V)(u0_766)), ((V)(t0_768)), ((V)(u1_767)), ((V)(t1_769)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(TC_740, ((double)(ToInt32((ToNum(Call(R_735, V.Undef)) * 4D)) | ToInt32(0D)))), ((V)(((1D - (0.14 * H782((u0_766 + (du_738 / 2D)), (t0_768 + (dt_739 / 2D))))) - (ToNum(Call(R_735, V.Undef)) * 0.03)))))), "\"/>"));
Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis789, int _argc783, V _a785, V _a786, V _a787, V _a788, V[] _rest784) => {
IC[] _ic793 = _ic;
V P_790 = default;
double l_791 = 0;
double a_792 = 0;
P_790 = Call(cE_49, V.Undef, G_734, ((V)((u0_766 + (du_738 * (0.06 + (ToNum(Call(R_735, V.Undef)) * 0.88)))))), ((V)((t0_768 + (dt_739 * (0.1 + (ToNum(Call(R_735, V.Undef)) * 0.8)))))));
l_791 = ((1.4 + (ToNum(Call(R_735, V.Undef)) * 2.2)) * ToNum(GetC(P_790, "z", ref _ic793[1])));
a_792 = (ToNum(Call(R_735, V.Undef)) * PI_11);
fis_746.S(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(P_790, "x", ref _ic793[2]))), " ", ToStr(Call(f1_16, V.Undef, GetC(P_790, "y", ref _ic793[3]))), "q", ToStr(Call(f1_16, V.Undef, ((V)((((FdLibm.Cos(a_792) * l_791) * 0.5) + ((ToNum(Call(R_735, V.Undef)) - 0.5) * ToNum(GetC(P_790, "z", ref _ic793[4])))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((FdLibm.Sin(a_792) * l_791) * 0.5) * ToNum(GetC(P_790, "q", ref _ic793[5]))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((FdLibm.Cos(a_792) * l_791))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((FdLibm.Sin(a_792) * l_791) * ToNum(GetC(P_790, "q", ref _ic793[6])))))))));
return default;
}, 0, "", true));
Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis800, int _argc794, V _a796, V _a797, V _a798, V _a799, V[] _rest795) => {
IC[] _ic802 = _ic;
V P_801 = default;
P_801 = Call(cE_49, V.Undef, G_734, ((V)((u0_766 + (du_738 * (0.05 + (ToNum(Call(R_735, V.Undef)) * 0.9)))))), ((V)((t0_768 + (dt_739 * (0.08 + (ToNum(Call(R_735, V.Undef)) * 0.84)))))));
pin_747.V(Call(cD_51, V.Undef, GetC(P_801, "x", ref _ic802[7]), GetC(P_801, "y", ref _ic802[8]), ((V)((0.22 * ToNum(GetC(P_801, "z", ref _ic802[9]))))), ((V)(((0.22 * ToNum(GetC(P_801, "z", ref _ic802[10]))) * ToNum(GetC(P_801, "q", ref _ic802[11])))))));
return default;
}, 0, "", true));
eD_748.S("M").V(InvokeC(G_734, "P", ref _mc781[23], ((V)(u0_766)), ((V)((t0_768 + (dt_739 * 0.05)))))).S("L").V(InvokeC(G_734, "P", ref _mc781[24], ((V)(u1_767)), ((V)((t0_768 + (dt_739 * 0.05))))));
eL_749.S("M").V(InvokeC(G_734, "P", ref _mc781[25], ((V)(u0_766)), ((V)((t1_769 - (dt_739 * 0.05)))))).S("L").V(InvokeC(G_734, "P", ref _mc781[26], ((V)(u1_767)), ((V)((t1_769 - (dt_739 * 0.05))))));
_cont765: ;
i_764 = i_764_it;
PostInc(ref i_764, 1D);
}
}
j_762 = j_762_it;
PostInc(ref j_762, 1D);
}
}
s_745.S(string.Concat("<path d=\"", fis_746.Str, "\" stroke=\"#a59a80\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.42 * ToNum(GetC(G_734, "s", ref _ic761[12]))))))), "\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.75\"/><path d=\"", pin_747.Str, "\" fill=\"#9d927a\" opacity=\"0.7\"/>")).S(string.Concat("<path d=\"", eD_748.Str, "\" stroke=\"#a89c80\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(GetC(G_734, "s", ref _ic761[13]))))))), "\" opacity=\"0.5\"/><path d=\"", eL_749.Str, "\" stroke=\"#fbf8ef\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_734, "s", ref _ic761[14]))))))), "\" opacity=\"0.6\"/>"));
s_745.V(Add(Add(Call(cStain_56, V.Undef, G_734, ((V)(0.47)), ((V)(0.58)), ((V)(30D)), ((V)("ks1"))), Call(cStain_56, V.Undef, G_734, ((V)(0.83)), ((V)(0.3)), ((V)(20D)), ((V)("ks2")))), Call(cStain_56, V.Undef, G_734, ((V)(0.58)), ((V)(0.2)), ((V)(12D)), ((V)("ks4")))));
s_745.S("<g filter=\"url(#cb6)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis809, int _argc803, V _a805, V _a806, V _a807, V _a808, V[] _rest804) => {
IC[] _ic811 = _ic;
V P_810 = default;
P_810 = Call(cE_49, V.Undef, G_734, ((V)((0.04 + (ToNum(Call(R_735, V.Undef)) * 0.32)))), ((V)((0.5 + (ToNum(Call(R_735, V.Undef)) * 0.5)))));
return Call(cEl_52, V.Undef, P_810, ((V)(((14D + (ToNum(Call(R_735, V.Undef)) * 20D)) * ToNum(GetC(P_810, "z", ref _ic811[15]))))), ((V)(((3D + (ToNum(Call(R_735, V.Undef)) * 3D)) * ToNum(GetC(P_810, "z", ref _ic811[16]))))), ((V)(string.Concat("fill=\"#a07a34\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 + (ToNum(Call(R_735, V.Undef)) * 0.12)))))), "\""))));
return default;
}, 0, "", true)), "join", ref _mc781[27], ((V)("")))).S("</g>");
s_745.V(InvokeC(Call(rep_18, V.Undef, ((V)(80D)), Fn((V _arrowThis818, int _argc812, V _a814, V _a815, V _a816, V _a817, V[] _rest813) => {
IC[] _ic822 = _ic;
double u_819 = 0;
double t_820 = 0;
V P_821 = default;
u_819 = (0.02 + (ToNum(Call(R_735, V.Undef)) * 0.38));
t_820 = (0.42 + (ToNum(Call(R_735, V.Undef)) * 0.58));
P_821 = Call(cE_49, V.Undef, G_734, ((V)(u_819)), ((V)(t_820)));
return ((H782(u_819, t_820) > (ToNum(Call(R_735, V.Undef)) * 0.8)) ? Call(cEl_52, V.Undef, P_821, ((V)((0.3 * ToNum(GetC(P_821, "z", ref _ic822[17]))))), ((V)(((0.3 * ToNum(GetC(P_821, "z", ref _ic822[18]))) * ToNum(GetC(P_821, "q", ref _ic822[19]))))), ((V)("fill=\"#6e4c1a\" opacity=\"0.6\""))) : ((V)("")));
return default;
}, 0, "", true)), "join", ref _mc781[28], ((V)(""))));
{
double u0_823 = 0;
double t0_824 = 0;
V A_825 = default;
V a_826 = default;
V b_827 = default;
V z_828 = default;
V w_829 = default;
u0_823 = (ToNum(GetI(MI_742, 0)) * du_738);
t0_824 = (ToNum(GetI(MI_742, 1)) * dt_739);
A_825 = Fn((V _arrowThis838, int _argc830, V f_836, V g_837, V _a834, V _a835, V[] _rest831) => {
return Call(cE_49, V.Undef, G_734, ((V)((u0_823 + (du_738 * ToNum(f_836))))), ((V)((t0_824 + (dt_739 * ToNum(g_837))))));
}, 2, "", true);
s_745.S(string.Concat("<path d=\"", ToStr(InvokeC(G_734, "quad", ref _mc781[29], ((V)((u0_823 - 0.01))), ((V)((t0_824 + (dt_739 * 0.2)))), ((V)(((u0_823 + du_738) + 0.01))), ((V)((t0_824 + (dt_739 * 0.46)))))), "\" fill=\"#5c5850\"/><path d=\"M", ToStr(InvokeC(G_734, "P", ref _mc781[30], ((V)(u0_823)), ((V)((t0_824 + (dt_739 * 0.2)))))), "L", ToStr(InvokeC(G_734, "P", ref _mc781[31], ((V)((u0_823 + du_738))), ((V)((t0_824 + (dt_739 * 0.2)))))), "\" stroke=\"#9a958a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_734, "s", ref _ic761[20]))))))), "\"/>")).S("<g filter=\"url(#cb1)\">").V(InvokeC(InvokeC(Arr(Arr(((V)(0.08)), ((V)(0.75))), Arr(((V)(0.9)), ((V)(0.8))), Arr(((V)(0.2)), ((V)(0.95)))), "map", ref _mc781[32], Fn((V _arrowThis850, int _argc839, V _a841, V _a842, V _a843, V _a844, V[] _rest840) => {
IC[] _ic852 = _ic;
V P_851 = default;
V f_847 = default;
V g_849 = default;
{ V _t845 = ListOf(_a841);
{ V _t846 = GetIdx(_t845, 0D);
f_847 = _t846; }
{ V _t848 = GetIdx(_t845, 1D);
g_849 = _t848; }
}
P_851 = Call(A_825, V.Undef, f_847, g_849);
return Call(cEl_52, V.Undef, P_851, ((V)((4D * ToNum(GetC(P_851, "z", ref _ic852[21]))))), ((V)((1.4 * ToNum(GetC(P_851, "z", ref _ic852[22]))))), ((V)("fill=\"#e6a49a\" opacity=\"0.8\"")));
return default;
}, 1, "", true)), "join", ref _mc781[33], ((V)("")))).S("</g>");
a_826 = Call(A_825, V.Undef, ((V)(0.25)), ((V)(0.55)));
b_827 = Call(A_825, V.Undef, ((V)(0.7)), ((V)(0.62)));
z_828 = GetC(a_826, "z", ref _ic761[23]);
w_829 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(a_826, "x", ref _ic761[24]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_826, "y", ref _ic761[25]))), "C", ToStr(Call(f1_16, V.Undef, Add(GetC(a_826, "x", ref _ic761[26]), ((V)((5D * ToNum(z_828))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetC(a_826, "y", ref _ic761[27]), ((V)((13D * ToNum(z_828))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(b_827, "x", ref _ic761[28])) - (4D * ToNum(z_828))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetC(b_827, "y", ref _ic761[29]), ((V)((15D * ToNum(z_828))))))), " ", ToStr(Call(f1_16, V.Undef, GetC(b_827, "x", ref _ic761[30]))), " ", ToStr(Call(f1_16, V.Undef, GetC(b_827, "y", ref _ic761[31]))))));
ov_750.S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)(string.Concat("-4 ", ToStr(Call(f1_16, V.Undef, GetC(a_826, "x", ref _ic761[32]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_826, "y", ref _ic761[33]))), ";5 ", ToStr(Call(f1_16, V.Undef, GetC(a_826, "x", ref _ic761[34]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_826, "y", ref _ic761[35]))), ";-4 ", ToStr(Call(f1_16, V.Undef, GetC(a_826, "x", ref _ic761[36]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_826, "y", ref _ic761[37])))))), ((V)(6.5)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(w_829), "\" stroke=\"#2e2a24\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(z_828)))))), "\" fill=\"none\"/><path d=\"", ToStr(w_829), "\" stroke=\"#d9d2c0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(z_828)))))), "\" fill=\"none\"/></g>"));
}
{
double u0_853 = 0;
double t0_854 = 0;
double ua_855 = 0;
double ub_856 = 0;
double ta_857 = 0;
double tb_858 = 0;
V c_859 = default;
V z_860 = default;
double w_861 = 0;
double h_862 = 0;
double rb_863 = 0;
double sy_864 = 0;
V bl_865 = default;
V blades_866 = default;
JsStrBuf L_867 = null;
V box_868 = default;
V dp_869 = default;
V y0_870 = default;
V KT_871 = default;
u0_853 = (ToNum(GetI(FN_744, 0)) * du_738);
t0_854 = (ToNum(GetI(FN_744, 1)) * dt_739);
ua_855 = (u0_853 + (du_738 * 0.13));
ub_856 = (u0_853 + (du_738 * 0.87));
ta_857 = (t0_854 + (dt_739 * 0.2));
tb_858 = (t0_854 + (dt_739 * 0.8));
c_859 = Call(cE_49, V.Undef, G_734, ((V)((u0_853 + (du_738 / 2D)))), ((V)((t0_854 + (dt_739 / 2D)))));
z_860 = GetC(c_859, "z", ref _ic761[38]);
w_861 = (ToNum(InvokeC(G_734, "x", ref _mc781[34], ((V)(ub_856)), GetC(c_859, "y", ref _ic761[39]))) - ToNum(InvokeC(G_734, "x", ref _mc781[35], ((V)(ua_855)), GetC(c_859, "y", ref _ic761[40]))));
h_862 = (ToNum(InvokeC(G_734, "y", ref _mc781[36], ((V)(tb_858)))) - ToNum(InvokeC(G_734, "y", ref _mc781[37], ((V)(ta_857)))));
rb_863 = (w_861 * 0.42);
sy_864 = (h_862 / w_861);
bl_865 = ((V)(string.Concat("M0 0C", ToStr(Call(f1_16, V.Undef, ((V)(((-0.42) * rb_863))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.25) * rb_863))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.36) * rb_863))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.95) * rb_863))))), " 0 ", ToStr(Call(f1_16, V.Undef, ((V)((-rb_863))))), "C", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * rb_863))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.92) * rb_863))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.22 * rb_863))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * rb_863))))), " 0 0Z")));
blades_866 = InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis879, int _argc872, V k_878, V _a875, V _a876, V _a877, V[] _rest873) => {
return ((V)(string.Concat("<path d=\"", ToStr(bl_865), "\" transform=\"rotate(", NumStr((ToNum(k_878) * 90D)), ")\" fill=\"#7e6c4c\" stroke=\"#4a3c26\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(z_860)))))), "\"/>")));
}, 1, "", true)), "join", ref _mc781[38], ((V)("")));
L_867 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis887, int _argc880, V k_886, V _a883, V _a884, V _a885, V[] _rest881) => {
MC[] _mc889 = _mc;
double t_888 = 0;
t_888 = (ta_857 + (((tb_858 - ta_857) * ToNum(Add(k_886, ((V)(1D))))) / 6D));
L_867.S("M").V(InvokeC(G_734, "P", ref _mc889[39], ((V)(ua_855)), ((V)(t_888)))).S("L").V(InvokeC(G_734, "P", ref _mc889[40], ((V)(ub_856)), ((V)(t_888))));
return default;
}, 1, "", true));
box_868 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(InvokeC(G_734, "quad", ref _mc781[41], ((V)(u0_853)), ((V)(t0_854)), ((V)((u0_853 + du_738))), ((V)((t0_854 + dt_739))))), "\" fill=\"#d2c7a8\" stroke=\"#8c7a52\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_734, "s", ref _ic761[41]))))))), "\"/><path d=\"", ToStr(InvokeC(G_734, "quad", ref _mc781[42], ((V)((u0_853 + (du_738 * 0.05)))), ((V)((t0_854 + (dt_739 * 0.09)))), ((V)((u0_853 + (du_738 * 0.95)))), ((V)((t0_854 + (dt_739 * 0.91)))))), "\" fill=\"none\" stroke=\"#f0e8d0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_734, "s", ref _ic761[42]))))))), "\"/>")).S(string.Concat("<defs><clipPath id=\"k27f\"><path d=\"", ToStr(InvokeC(G_734, "quad", ref _mc781[43], ((V)(ua_855)), ((V)(ta_857)), ((V)(ub_856)), ((V)(tb_858)))), "\"/></clipPath></defs><path d=\"", ToStr(InvokeC(G_734, "quad", ref _mc781[44], ((V)(ua_855)), ((V)(ta_857)), ((V)(ub_856)), ((V)(tb_858)))), "\" fill=\"#1e1810\"/>")).S(string.Concat("<g clip-path=\"url(#k27f)\"><g transform=\"translate(", ToStr(Call(f1_16, V.Undef, GetC(c_859, "x", ref _ic761[43]))), " ", ToStr(Call(f1_16, V.Undef, GetC(c_859, "y", ref _ic761[44]))), ") scale(1 ", ToStr(Call(n4_17, V.Undef, ((V)(sy_864)))), ")\"><circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)(rb_863)))), "\" fill=\"#8a7650\" opacity=\"0.22\"/><g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(0.9)), ((V)(0D)), ((V)("")))), ToStr(blades_866), "</g><circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((rb_863 * 0.17))))), "\" fill=\"#3a3024\" stroke=\"#9a8660\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(z_860)))))), "\"/></g></g>")).S(string.Concat("<path d=\"", L_867.Str, "\" stroke=\"#4a3a20\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(z_860)))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(z_860)))))), ")\"/><path d=\"", L_867.Str, "\" stroke=\"#c9bc98\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(z_860)))))), "\"/><path d=\"", L_867.Str, "\" stroke=\"#efe6cc\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_860)))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_860)))))), ")\"/>")).S("<g filter=\"url(#cb1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis896, int _argc890, V _a892, V _a893, V _a894, V _a895, V[] _rest891) => {
IC[] _ic898 = _ic;
V P_897 = default;
P_897 = Call(cE_49, V.Undef, G_734, ((V)((ua_855 + ((ub_856 - ua_855) * ToNum(Call(R_735, V.Undef)))))), ((V)((ta_857 + ((tb_858 - ta_857) * ToNum(Call(R_735, V.Undef)))))));
return Call(cEl_52, V.Undef, P_897, ((V)(((1.5 + (ToNum(Call(R_735, V.Undef)) * 2D)) * ToNum(GetC(P_897, "z", ref _ic898[45]))))), ((V)((0.6 * ToNum(GetC(P_897, "z", ref _ic898[46]))))), ((V)(string.Concat("fill=\"#6a4e1e\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 + (ToNum(Call(R_735, V.Undef)) * 0.3)))))), "\""))));
return default;
}, 0, "", true)), "join", ref _mc781[45], ((V)("")))).S("</g>").End()));
s_745.S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_860)))))), " 0;", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(z_860)))))), " 0;", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(z_860)))))), " 0;0 0"))), ((V)(3.4)), ((V)(0D)), ((V)(" keyTimes=\"0;0.72;0.78;0.84;0.9;1\"")))), ToStr(box_868), "</g>"));
dp_869 = Call(cE_49, V.Undef, G_734, ((V)((u0_853 + (du_738 * 0.6)))), ((V)((t0_854 + dt_739))));
y0_870 = GetC(dp_869, "y", ref _ic761[47]);
KT_871 = ((V)(" keyTimes=\"0;0.7;0.86;0.87;1\" dur=\"7s\" repeatCount=\"indefinite\""));
ov_750.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetC(dp_869, "x", ref _ic761[48]))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y0_870)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(z_860)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(z_860)))))), "\" fill=\"#8a6420\"><animate attributeName=\"ry\" values=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_860)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(z_860)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(z_860)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_860)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_860)))))), "\"", ToStr(KT_871), "/><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_16, V.Undef, y0_870)), ";", ToStr(Call(f1_16, V.Undef, Add(y0_870, ((V)((0.5 * ToNum(z_860))))))), ";", ToStr(Call(f1_16, V.Undef, Add(y0_870, ((V)((9D * ToNum(z_860))))))), ";", ToStr(Call(f1_16, V.Undef, y0_870)), ";", ToStr(Call(f1_16, V.Undef, y0_870)), "\"", ToStr(KT_871), "/><animate attributeName=\"opacity\" values=\"0.9;0.95;0;0;0.9\"", ToStr(KT_871), "/></ellipse>"));
}
gu_751 = JsStrBuf.Local("");
{
double i_899 = 0;
i_899 = 0D;
while (true) {
if (!((i_899 <= NU_736))) break;
gu_751.S("M").V(InvokeC(G_734, "P", ref _mc781[46], ((V)((i_899 * du_738))), ((V)(0D)))).S("L").V(InvokeC(G_734, "P", ref _mc781[47], ((V)((i_899 * du_738))), ((V)(1D))));
i_899++;
}
}
s_745.S(string.Concat("<path d=\"", gu_751.Str, "\" stroke=\"#7a6e56\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * ToNum(GetC(G_734, "s", ref _ic761[49]))))))), "\" opacity=\"0.45\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(GetC(G_734, "s", ref _ic761[50]))))))), " 0)\"/><path d=\"", gu_751.Str, "\" stroke=\"#e9e2cc\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(GetC(G_734, "s", ref _ic761[51]))))))), "\"/>"));
{
double j_901 = 0;
j_901 = 1D;
while (true) {
if (!((j_901 < NT_737))) break;
V y_903 = default;
V z_904 = default;
V d_905 = default;
y_903 = InvokeC(G_734, "y", ref _mc781[48], ((V)((j_901 * dt_739))));
z_904 = InvokeC(G_734, "z", ref _mc781[49], y_903);
d_905 = InvokeC(G_734, "hl", ref _mc781[50], y_903);
s_745.S(string.Concat("<path d=\"", ToStr(d_905), "\" stroke=\"#7a6e56\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(z_904)))))), "\" opacity=\"0.45\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_904)))))), ")\"/><path d=\"", ToStr(d_905), "\" stroke=\"#ece5d0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(z_904)))))), "\"/><path d=\"", ToStr(d_905), "\" stroke=\"#fffbf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_904)))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_904)))))), ")\"/>"));
j_901++;
}
}
s_745.S("<g filter=\"url(#cb6)\">").V(InvokeC(InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.75)), ((V)(30D))), Arr(((V)(0.3)), ((V)(0.92)), ((V)(22D))), Arr(((V)(0.06)), ((V)(0.55)), ((V)(18D)))), "map", ref _mc781[51], Fn((V _arrowThis919, int _argc906, V _a908, V _a909, V _a910, V _a911, V[] _rest907) => {
IC[] _ic921 = _ic;
V P_920 = default;
V u_914 = default;
V t_916 = default;
V r_918 = default;
{ V _t912 = ListOf(_a908);
{ V _t913 = GetIdx(_t912, 0D);
u_914 = _t913; }
{ V _t915 = GetIdx(_t912, 1D);
t_916 = _t915; }
{ V _t917 = GetIdx(_t912, 2D);
r_918 = _t917; }
}
P_920 = Call(cE_49, V.Undef, G_734, u_914, t_916);
return Call(cEl_52, V.Undef, P_920, ((V)((ToNum(r_918) * ToNum(GetC(P_920, "z", ref _ic921[52]))))), ((V)((5D * ToNum(GetC(P_920, "z", ref _ic921[53]))))), ((V)("fill=\"#8a6424\" opacity=\"0.16\"")));
return default;
}, 1, "", true)), "join", ref _mc781[52], ((V)("")))).S("</g>");
{
double u0_922 = 0;
double u1_923 = 0;
double t0_924 = 0;
double t1_925 = 0;
V A_926 = default;
V B_927 = default;
V C2_928 = default;
V D2_929 = default;
double d_930 = 0;
V m_931 = default;
V poly_932 = default;
V ed_933 = default;
u0_922 = (ToNum(GetI(SG_743, 0)) * du_738);
u1_923 = (u0_922 + du_738);
t0_924 = (ToNum(GetI(SG_743, 1)) * dt_739);
t1_925 = (t0_924 + dt_739);
A_926 = Call(cE_49, V.Undef, G_734, ((V)(u0_922)), ((V)(t0_924)));
B_927 = Call(cE_49, V.Undef, G_734, ((V)(u1_923)), ((V)(t0_924)));
C2_928 = Call(cE_49, V.Undef, G_734, ((V)(u1_923)), ((V)(t1_925)));
D2_929 = Call(cE_49, V.Undef, G_734, ((V)(u0_922)), ((V)(t1_925)));
d_930 = (4.5 * ToNum(GetC(B_927, "z", ref _ic761[54])));
m_931 = Call(cE_49, V.Undef, G_734, ((V)((u0_922 + (du_738 * 0.62)))), ((V)((t0_924 + (dt_739 * 0.45)))));
poly_932 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(A_926, "x", ref _ic761[55]))), " ", ToStr(Call(f1_16, V.Undef, GetC(A_926, "y", ref _ic761[56]))), "L", ToStr(Call(f1_16, V.Undef, GetC(B_927, "x", ref _ic761[57]))), " ", ToStr(Call(f1_16, V.Undef, Add(GetC(B_927, "y", ref _ic761[58]), ((V)(d_930))))), "L", ToStr(Call(f1_16, V.Undef, GetC(C2_928, "x", ref _ic761[59]))), " ", ToStr(Call(f1_16, V.Undef, GetC(C2_928, "y", ref _ic761[60]))), "L", ToStr(Call(f1_16, V.Undef, GetC(D2_929, "x", ref _ic761[61]))), " ", ToStr(Call(f1_16, V.Undef, GetC(D2_929, "y", ref _ic761[62]))), "Z")));
ed_933 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(A_926, "x", ref _ic761[63]))), " ", ToStr(Call(f1_16, V.Undef, GetC(A_926, "y", ref _ic761[64]))), "L", ToStr(Call(f1_16, V.Undef, GetC(B_927, "x", ref _ic761[65]))), " ", ToStr(Call(f1_16, V.Undef, Add(GetC(B_927, "y", ref _ic761[66]), ((V)(d_930))))))));
ov_750.S(string.Concat("<defs><radialGradient id=\"k27w\" gradientUnits=\"userSpaceOnUse\" cx=\"", ToStr(Call(f1_16, V.Undef, GetC(m_931, "x", ref _ic761[67]))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetC(m_931, "y", ref _ic761[68]))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(GetC(B_927, "x", ref _ic761[69])) - ToNum(GetC(A_926, "x", ref _ic761[70]))) * 0.6))))), "\"><stop offset=\"0\" stop-color=\"#b3935a\"/><stop offset=\"0.6\" stop-color=\"#cdb98e\"/><stop offset=\"1\" stop-color=\"#ddd2b6\"/></radialGradient></defs>")).S(string.Concat("<path d=\"", ToStr(poly_932), "\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#cb1)\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(GetC(B_927, "z", ref _ic761[71]))))))), ")\"/><path d=\"", ToStr(poly_932), "\" fill=\"url(#k27w)\"/>")).S(string.Concat("<path d=\"", ToStr(ed_933), "\" stroke=\"#8a7a5c\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(GetC(B_927, "z", ref _ic761[72]))))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(GetC(B_927, "z", ref _ic761[73]))))))), ")\"/><path d=\"", ToStr(ed_933), "\" stroke=\"#f4eedf\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(GetC(B_927, "z", ref _ic761[74]))))))), "\"/>")).V(Call(cStain_56, V.Undef, G_734, ((V)((u0_922 + (du_738 * 0.55)))), ((V)((t0_924 + (dt_739 * 0.55)))), ((V)(10D)), ((V)("ks3")))).S(string.Concat("<path d=\"M", ToStr(InvokeC(G_734, "P", ref _mc781[53], ((V)((u0_922 + (du_738 * 0.3)))), ((V)((t0_924 + (dt_739 * 0.25)))))), "L", ToStr(InvokeC(G_734, "P", ref _mc781[54], ((V)((u0_922 + (du_738 * 0.42)))), ((V)((t0_924 + (dt_739 * 0.5)))))), "L", ToStr(InvokeC(G_734, "P", ref _mc781[55], ((V)((u0_922 + (du_738 * 0.38)))), ((V)((t0_924 + (dt_739 * 0.7)))))), "L", ToStr(InvokeC(G_734, "P", ref _mc781[56], ((V)((u0_922 + (du_738 * 0.5)))), ((V)((t1_925 - (dt_739 * 0.05)))))), "\" stroke=\"#6e5a38\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(GetC(G_734, "s", ref _ic761[75]))))))), "\" fill=\"none\"/>"));
}
ov_750.V(Add(Call(cWeb_57, V.Undef, G_734, ((V)(0.995)), ((V)(1D)), ((V)(1.1)), ((V)(1D)), ((V)("#d8cfb6"))), Call(cWeb_57, V.Undef, G_734, ((V)(0.008)), ((V)(0.99)), ((V)(0.9)), ((V)(0D)), ((V)("#d8cfb6")))));
{
V P_934 = default;
V z_935 = default;
V c_936 = default;
P_934 = Call(cE_49, V.Undef, G_734, ((V)(0.93)), ((V)(0.62)));
z_935 = GetC(P_934, "z", ref _ic761[76]);
c_936 = ((V)(string.Concat(ToStr(Call(f1_16, V.Undef, GetC(P_934, "x", ref _ic761[77]))), " ", ToStr(Call(f1_16, V.Undef, GetC(P_934, "y", ref _ic761[78]))))));
ov_750.S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)(string.Concat("-8 ", ToStr(c_936), ";8 ", ToStr(c_936), ";-8 ", ToStr(c_936)))), ((V)(4.6)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "<path d=\"M", ToStr(c_936), "q", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(z_935)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((4D * ToNum(z_935)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_935)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((8D * ToNum(z_935)))))), "\" stroke=\"#7a6a4a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(z_935)))))), "\" fill=\"none\" opacity=\"0.7\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(P_934, "x", ref _ic761[79])) - (0.3 * ToNum(z_935))))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(GetC(P_934, "y", ref _ic761[80]), ((V)((8D * ToNum(z_935))))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(z_935)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(z_935)))))), "\" fill=\"#6a5a3e\" opacity=\"0.7\"/></g>"));
}
return ((V)(JsStrBuf.Begin().S(s_745.Str).S(ov_750.Str).V(Call(cShade_53, V.Undef, G_734, ((V)(0.32)), ((V)(0.05)))).V(Call(mould_44, V.Undef, G_734, ((V)(2.4)), Arr(((V)("#ddd5bd"))), ((V)("#f8f3e4")))).End()));
return default;
}, 1, "cAcou", false);
cBead_59 = Fn((V _self937, int _argc938, V G_944, V _a941, V _a942, V _a943, V[] _rest939) => {
MC[] _mc965 = _mc;
IC[] _ic958 = _ic;
V R_945 = default;
double NB_946 = 0;
V BC_947 = default;
JsStrBuf s_948 = null;
JsStrBuf gv_949 = null;
JsStrBuf hl_950 = null;
JsStrBuf cg_951 = null;
JsStrBuf ch_952 = null;
JsStrBuf jn_953 = null;
JsStrBuf nl_954 = null;
JsStrBuf bL_955 = null;
JsStrBuf bD_956 = null;
JsStrBuf dr_957 = null;
if (_self937.IsNullish) _self937 = GlobalV;
R_945 = Call(rng_13, V.Undef, ((V)("bead27")));
NB_946 = 46D;
BC_947 = Arr(((V)("#f4ecd6")), ((V)("#f1e8d0")), ((V)("#f6efdc")), ((V)("#efe5cb")));
s_948 = new JsStrBuf(string.Concat("<path d=\"", ToStr(GetC(G_944, "tr", ref _ic958[81])), "\" fill=\"#f2e9d2\"/>"));
gv_949 = JsStrBuf.Local("");
hl_950 = JsStrBuf.Local("");
cg_951 = JsStrBuf.Local("");
ch_952 = JsStrBuf.Local("");
jn_953 = JsStrBuf.Local("");
nl_954 = new JsStrBuf("");
bL_955 = new JsStrBuf("");
bD_956 = new JsStrBuf("");
dr_957 = JsStrBuf.Local("");
{
double i_959 = 0;
i_959 = 0D;
while (true) {
if (!((i_959 < NB_946))) break;
double u0_961 = 0;
double u1_962 = 0;
double cu_963 = 0;
double bw_964 = 0;
u0_961 = (((i_959 / NB_946) * 1.1) - 0.05);
u1_962 = ((((i_959 + 1D) / NB_946) * 1.1) - 0.05);
cu_963 = ((u0_961 + u1_962) / 2D);
bw_964 = (u1_962 - u0_961);
s_948.S(string.Concat("<path d=\"", ToStr(InvokeC(G_944, "quad", ref _mc965[57], ((V)(u0_961)), ((V)(0D)), ((V)(u1_962)), ((V)(1D)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(BC_947, (((i_959 * 3D) + ((double)(ToInt32((ToNum(Call(R_945, V.Undef)) * 3D)) | ToInt32(0D)))) % 4D)), ((V)((0.985 + (ToNum(Call(R_945, V.Undef)) * 0.03)))))), "\"/>"));
gv_949.S("M").V(InvokeC(G_944, "P", ref _mc965[58], ((V)(u0_961)), ((V)(0D)))).S("L").V(InvokeC(G_944, "P", ref _mc965[59], ((V)(u0_961)), ((V)(1D))));
hl_950.S("M").V(InvokeC(G_944, "P", ref _mc965[60], ((V)((u0_961 + (bw_964 * 0.12)))), ((V)(0D)))).S("L").V(InvokeC(G_944, "P", ref _mc965[61], ((V)((u0_961 + (bw_964 * 0.12)))), ((V)(1D))));
cg_951.S("M").V(InvokeC(G_944, "P", ref _mc965[62], ((V)(cu_963)), ((V)(0D)))).S("L").V(InvokeC(G_944, "P", ref _mc965[63], ((V)(cu_963)), ((V)(1D))));
ch_952.S("M").V(InvokeC(G_944, "P", ref _mc965[64], ((V)((cu_963 + (bw_964 * 0.1)))), ((V)(0D)))).S("L").V(InvokeC(G_944, "P", ref _mc965[65], ((V)((cu_963 + (bw_964 * 0.1)))), ((V)(1D))));
if (((i_959 % 3D) == 1D)) {
double t_966 = 0;
t_966 = (0.15 + (ToNum(Call(R_945, V.Undef)) * 0.7));
jn_953.S("M").V(InvokeC(G_944, "P", ref _mc965[66], ((V)(u0_961)), ((V)(t_966)))).S("L").V(InvokeC(G_944, "P", ref _mc965[67], ((V)(u1_962)), ((V)(t_966))));
}
if (((i_959 % 2D) == 0D)) {
InvokeC(Arr(((V)(0.2)), ((V)(0.5)), ((V)(0.82))), "forEach", ref _mc965[68], Fn((V _arrowThis974, int _argc967, V t_973, V _a970, V _a971, V _a972, V[] _rest968) => {
IC[] _ic976 = _ic;
V P_975 = default;
P_975 = Call(cE_49, V.Undef, G_944, ((V)((u0_961 + (bw_964 * 0.3)))), t_973);
nl_954.V(Call(cD_51, V.Undef, GetC(P_975, "x", ref _ic976[82]), GetC(P_975, "y", ref _ic976[83]), ((V)((0.32 * ToNum(GetC(P_975, "z", ref _ic976[84]))))), ((V)(((0.32 * ToNum(GetC(P_975, "z", ref _ic976[85]))) * ToNum(GetC(P_975, "q", ref _ic976[86])))))));
return default;
}, 1, "", true));
}
Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis983, int _argc977, V _a979, V _a980, V _a981, V _a982, V[] _rest978) => {
MC[] _mc987 = _mc;
double u_984 = 0;
double t_985 = 0;
V d_986 = default;
u_984 = (u0_961 + (bw_964 * (0.2 + (ToNum(Call(R_945, V.Undef)) * 0.6))));
t_985 = (ToNum(Call(R_945, V.Undef)) * 0.9);
d_986 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(G_944, "P", ref _mc987[69], ((V)(u_984)), ((V)(t_985)))).S("L").V(InvokeC(G_944, "P", ref _mc987[70], ((V)((u_984 + ((ToNum(Call(R_945, V.Undef)) - 0.5) * 0.002)))), ((V)(((t_985 + 0.04) + (ToNum(Call(R_945, V.Undef)) * 0.12)))))).End()));
if (LtN(Call(R_945, V.Undef), 0.5)) {
bL_955.V(d_986);
} else {
bD_956.V(d_986);
}
return default;
}, 0, "", true));
if (LtN(Call(R_945, V.Undef), 0.14)) {
V P_988 = default;
P_988 = Call(cE_49, V.Undef, G_944, ((V)(u0_961)), ((V)((0.1 + (ToNum(Call(R_945, V.Undef)) * 0.8)))));
dr_957.V(Call(cEl_52, V.Undef, P_988, ((V)((0.6 * ToNum(GetC(P_988, "z", ref _ic958[87]))))), ((V)(((1.1 * ToNum(GetC(P_988, "z", ref _ic958[88]))) * ToNum(GetC(P_988, "q", ref _ic958[89]))))), ((V)(string.Concat("fill=\"#f8f1de\" stroke=\"#d6c8a6\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.2 * ToNum(GetC(P_988, "z", ref _ic958[90]))))))), "\"")))));
}
i_959++;
}
}
s_948.S("<g filter=\"url(#cb1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis995, int _argc989, V _a991, V _a992, V _a993, V _a994, V[] _rest990) => {
IC[] _ic997 = _ic;
V P_996 = default;
P_996 = Call(cE_49, V.Undef, G_944, Call(R_945, V.Undef), ((V)((0.08 + (ToNum(Call(R_945, V.Undef)) * 0.85)))));
return Call(cEl_52, V.Undef, P_996, ((V)((1.6 * ToNum(GetC(P_996, "z", ref _ic997[91]))))), ((V)((0.9 * ToNum(GetC(P_996, "z", ref _ic997[92]))))), ((V)("fill=\"#c9ae78\" opacity=\"0.28\"")));
return default;
}, 0, "", true)), "join", ref _mc965[71], ((V)("")))).S("</g>");
s_948.S(string.Concat("<path d=\"", bL_955.Str, "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_944, "s", ref _ic958[93]))))))), "\" opacity=\"0.4\"/><path d=\"", bD_956.Str, "\" stroke=\"#d9cba8\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_944, "s", ref _ic958[94]))))))), "\" opacity=\"0.4\"/>")).S(string.Concat("<path d=\"", cg_951.Str, "\" stroke=\"#cbb98f\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(GetC(G_944, "s", ref _ic958[95]))))))), "\"/><path d=\"", ch_952.Str, "\" stroke=\"#fffaf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(GetC(G_944, "s", ref _ic958[96]))))))), "\" opacity=\"0.8\"/>")).S(string.Concat("<path d=\"", gv_949.Str, "\" stroke=\"#b4a27a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(GetC(G_944, "s", ref _ic958[97]))))))), "\"/><path d=\"", hl_950.Str, "\" stroke=\"#fffaf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(GetC(G_944, "s", ref _ic958[98]))))))), "\"/><path d=\"", jn_953.Str, "\" stroke=\"#b4a27a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_944, "s", ref _ic958[99]))))))), "\"/>")).S(string.Concat("<path d=\"", nl_954.Str, "\" fill=\"#a8987a\"/>", dr_957.Str));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis1005, int _argc998, V i_1004, V _a1001, V _a1002, V _a1003, V[] _rest999) => {
IC[] _ic1014 = _ic;
double u_1006 = 0;
V a_1007 = default;
V b_1008 = default;
V m_1009 = default;
double dur_1010 = 0;
V bg_1011 = default;
V KT_1012 = default;
V d_1013 = default;
u_1006 = (0.26 + ((ToNum(i_1004) % 3D) * 0.04));
a_1007 = Call(cE_49, V.Undef, G_944, ((V)(u_1006)), ((V)(0.99)));
b_1008 = Call(cE_49, V.Undef, G_944, ((V)((u_1006 + (NumTruthy((ToNum(i_1004) % 2D)) ? 0.05 : (-0.04))))), ((V)((0.48 + ((ToNum(i_1004) % 3D) * 0.06)))));
m_1009 = Call(cE_49, V.Undef, G_944, ((V)(u_1006)), ((V)(0.8)));
dur_1010 = 8D;
bg_1011 = Call(n4_17, V.Undef, ((V)((((-ToNum(i_1004)) * dur_1010) / 7D))));
KT_1012 = ((V)(string.Concat(" keyTimes=\"0;0.25;1\" dur=\"", NumStr(dur_1010), "s\" begin=\"", ToStr(bg_1011), "s\" repeatCount=\"indefinite\"")));
d_1013 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(a_1007, "x", ref _ic1014[100]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_1007, "y", ref _ic1014[101]))), "Q", ToStr(Call(f1_16, V.Undef, Add(GetC(m_1009, "x", ref _ic1014[102]), ((V)(((NumTruthy((ToNum(i_1004) % 2D)) ? 6D : (-6D)) * ToNum(GetC(m_1009, "z", ref _ic1014[103])))))))), " ", ToStr(Call(f1_16, V.Undef, GetC(m_1009, "y", ref _ic1014[104]))), " ", ToStr(Call(f1_16, V.Undef, GetC(b_1008, "x", ref _ic1014[105]))), " ", ToStr(Call(f1_16, V.Undef, GetC(b_1008, "y", ref _ic1014[106]))))));
s_948.S(string.Concat("<ellipse cx=\"0\" cy=\"0\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((5D * ToNum(GetC(a_1007, "z", ref _ic1014[107]))))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * ToNum(GetC(a_1007, "z", ref _ic1014[108]))))))), "\" fill=\"#ffffff\" filter=\"url(#cb3)\" opacity=\"0\"><animateMotion path=\"", ToStr(d_1013), "\" dur=\"", NumStr(dur_1010), "s\" begin=\"", ToStr(bg_1011), "s\" repeatCount=\"indefinite\"/>")).S(string.Concat("<animate attributeName=\"rx\" values=\"", ToStr(Call(f1_16, V.Undef, ((V)((4D * ToNum(GetC(a_1007, "z", ref _ic1014[109]))))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((9D * ToNum(GetC(a_1007, "z", ref _ic1014[110]))))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((18D * ToNum(GetC(b_1008, "z", ref _ic1014[111]))))))), "\"", ToStr(KT_1012), "/><animate attributeName=\"ry\" values=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(GetC(a_1007, "z", ref _ic1014[112]))))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((2.4 * ToNum(GetC(a_1007, "z", ref _ic1014[113]))))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((4.5 * ToNum(GetC(b_1008, "z", ref _ic1014[114]))))))), "\"", ToStr(KT_1012), "/><animate attributeName=\"opacity\" values=\"0;0.7;0\"", ToStr(KT_1012), "/></ellipse>"));
return default;
}, 1, "", true));
{
V P_1015 = default;
V z_1016 = default;
V hx_1017 = default;
V hy_1018 = default;
V ty_1019 = default;
V Rr_1020 = default;
JsStrBuf sp_1021 = null;
P_1015 = Call(cE_49, V.Undef, G_944, ((V)(0.7)), ((V)(0.36)));
z_1016 = GetC(P_1015, "z", ref _ic958[115]);
hx_1017 = GetC(P_1015, "x", ref _ic958[116]);
hy_1018 = GetC(P_1015, "y", ref _ic958[117]);
ty_1019 = Add(hy_1018, ((V)((4.5 * ToNum(z_1016)))));
Rr_1020 = Call(rng_13, V.Undef, ((V)("herb27")));
sp_1021 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis1029, int _argc1022, V k_1028, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
double a_1030 = 0;
double L_1031 = 0;
V ex_1032 = default;
V ey_1033 = default;
V col_1034 = default;
a_1030 = (((ToNum(k_1028) - 5D) * 0.11) + ((ToNum(Call(Rr_1020, V.Undef)) - 0.5) * 0.06));
L_1031 = ((7D + (ToNum(Call(Rr_1020, V.Undef)) * 4D)) * ToNum(z_1016));
ex_1032 = Add(hx_1017, ((V)((FdLibm.Sin(a_1030) * L_1031))));
ey_1033 = Add(ty_1019, ((V)((FdLibm.Cos(a_1030) * L_1031))));
col_1034 = GetIdx(Arr(((V)("#5e7a44")), ((V)("#6d8a4e")), ((V)("#7f9a58")), ((V)("#56703e"))), (ToNum(k_1028) % 4D));
sp_1021.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, hx_1017)), " ", ToStr(Call(f1_16, V.Undef, ty_1019)), "Q", ToStr(Call(f1_16, V.Undef, Add(Add(hx_1017, ((V)(((FdLibm.Sin(a_1030) * L_1031) * 0.5)))), ((V)(((ToNum(Call(Rr_1020, V.Undef)) - 0.5) * ToNum(z_1016))))))), " ", ToStr(Call(f1_16, V.Undef, Add(ty_1019, ((V)((L_1031 * 0.5)))))), " ", ToStr(Call(f1_16, V.Undef, ex_1032)), " ", ToStr(Call(f1_16, V.Undef, ey_1033)), "\" stroke=\"", ToStr(col_1034), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_1016)))))), "\" fill=\"none\" stroke-linecap=\"round\"/>"));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis1042, int _argc1035, V q_1041, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
double f_1043 = 0;
V x_1044 = default;
V y_1045 = default;
f_1043 = (0.3 + (ToNum(q_1041) * 0.17));
x_1044 = Add(hx_1017, ((V)(((ToNum(ex_1032) - ToNum(hx_1017)) * f_1043))));
y_1045 = Add(ty_1019, ((V)(((ToNum(ey_1033) - ToNum(ty_1019)) * f_1043))));
sp_1021.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, x_1044)), " ", ToStr(Call(f1_16, V.Undef, y_1045)), "l", ToStr(Call(f1_16, V.Undef, ((V)((((NumTruthy((ToNum(q_1041) % 2D)) ? 1D : (-1D)) * 1.1) * ToNum(z_1016)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(z_1016)))))), "\" stroke=\"", ToStr(col_1034), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(z_1016)))))), "\" stroke-linecap=\"round\"/>"));
return default;
}, 1, "", true));
if (((ToNum(k_1028) % 3D) == 0D)) {
sp_1021.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ex_1032)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ey_1033)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_1016)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(z_1016)))))), "\" fill=\"#8e7bb0\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)(((-a_1030) * 57D))))), " ", ToStr(Call(f1_16, V.Undef, ex_1032)), " ", ToStr(Call(f1_16, V.Undef, ey_1033)), ")\"/>"));
}
return default;
}, 1, "", true));
s_948.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, hx_1017)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, hy_1018)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(z_1016)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_1016)))))), "\" fill=\"none\" stroke=\"#b08a4a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(z_1016)))))), "\"/><g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)(string.Concat("-3 ", ToStr(Call(f1_16, V.Undef, hx_1017)), " ", ToStr(Call(f1_16, V.Undef, hy_1018)), ";3 ", ToStr(Call(f1_16, V.Undef, hx_1017)), " ", ToStr(Call(f1_16, V.Undef, hy_1018)), ";-3 ", ToStr(Call(f1_16, V.Undef, hx_1017)), " ", ToStr(Call(f1_16, V.Undef, hy_1018))))), ((V)(5.2)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))))).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, hx_1017)), " ", ToStr(Call(f1_16, V.Undef, hy_1018)), "V", ToStr(Call(f1_16, V.Undef, ty_1019)), "\" stroke=\"#b89466\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(z_1016)))))), "\"/>", sp_1021.Str, "<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(hx_1017) - (1.1 * ToNum(z_1016))))))), " ", ToStr(Call(f1_16, V.Undef, Add(ty_1019, ((V)((0.6 * ToNum(z_1016))))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((2.2 * ToNum(z_1016)))))), "\" stroke=\"#c9a46a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(z_1016)))))), "\" stroke-linecap=\"round\"/></g>"));
}
return ((V)(JsStrBuf.Begin().S(s_948.Str).V(Call(cShade_53, V.Undef, G_944, ((V)(0.24)), ((V)(0.05)))).V(Call(mould_44, V.Undef, G_944, ((V)(3.4)), Arr(((V)("#e6dcc0")), ((V)("#f4ecd8")), ((V)("#fffbf1"))), ((V)("#ffffff")))).End()));
return default;
}, 1, "cBead", false);
cPots_60 = Fn((V _self1046, int _argc1047, V G_1053, V _a1050, V _a1051, V _a1052, V[] _rest1048) => {
MC[] _mc1100 = _mc;
IC[] _ic1056 = _ic;
JsStrBuf s_1054 = null;
V can_1055 = default;
if (_self1046.IsNullish) _self1046 = GlobalV;
s_1054 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(G_1053, "tr", ref _ic1056[118])), "\" fill=\"#f4f3ef\"/>")).V(Call(cBlots_55, V.Undef, G_1053, ((V)("pot27b")), ((V)(8D)), Arr(((V)("#ffffff")), ((V)("#e7e5df"))), ((V)(0.5)), ((V)(90D)))).S(string.Concat("<defs><linearGradient id=\"k27v\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0.45\" stop-color=\"#9caf8b\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#9caf8b\" stop-opacity=\"0.2\"/></linearGradient>", "")).S("<radialGradient id=\"k27l\"><stop offset=\"0\" stop-color=\"#fffdf6\"/><stop offset=\"0.55\" stop-color=\"#fff3d2\"/><stop offset=\"1\" stop-color=\"#f2d9a0\"/></radialGradient><radialGradient id=\"k27h\"><stop offset=\"0\" stop-color=\"#fff2d2\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#fff2d2\" stop-opacity=\"0\"/></radialGradient></defs>").S(string.Concat("<path d=\"", ToStr(GetC(G_1053, "tr", ref _ic1056[119])), "\" fill=\"url(#k27v)\"/>")).End());
can_1055 = Fn((V _arrowThis1065, int _argc1057, V u_1063, V t_1064, V _a1061, V _a1062, V[] _rest1058) => {
MC[] _mc1082 = _mc;
IC[] _ic1071 = _ic;
V P_1066 = default;
V z_1067 = default;
double r_1068 = 0;
double ry_1069 = 0;
V L_1070 = default;
P_1066 = Call(cE_49, V.Undef, G_1053, u_1063, t_1064);
z_1067 = GetC(P_1066, "z", ref _ic1071[120]);
r_1068 = (10D * ToNum(z_1067));
ry_1069 = (r_1068 * ToNum(GetC(P_1066, "q", ref _ic1071[121])));
L_1070 = Lit(ref _sh[1], _ln[1], GetC(P_1066, "x", ref _ic1071[122]), Call(cHi_50, V.Undef, G_1053, GetC(P_1066, "y", ref _ic1071[123]), ((V)(1.02))), z_1067, GetC(P_1066, "q", ref _ic1071[124]));
return Add(Add(Add(Add(Add(Add(Add(Call(cEl_52, V.Undef, P_1066, ((V)((r_1068 * 2.6))), ((V)((ry_1069 * 2.6))), ((V)("fill=\"url(#k27h)\""))), Call(cEl_52, V.Undef, P_1066, ((V)((r_1068 * 1.04))), ((V)((ry_1069 * 1.04))), ((V)("fill=\"#000000\" opacity=\"0.12\"")), ((V)((0.5 * ToNum(z_1067)))))), Call(cEl_52, V.Undef, P_1066, ((V)(r_1068)), ((V)(ry_1069)), ((V)(string.Concat("fill=\"#fbfaf7\" stroke=\"#cdc9c0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(GetC(G_1053, "s", ref _ic1071[125]))))))), "\""))))), Call(cEl_52, V.Undef, P_1066, ((V)((r_1068 * 0.8))), ((V)((ry_1069 * 0.8))), ((V)("fill=\"#d6d2c8\"")))), InvokeC(InvokeC(Arr(((V)(0.74)), ((V)(0.66)), ((V)(0.58))), "map", ref _mc1082[72], Fn((V _arrowThis1080, int _argc1072, V k_1078, V i_1079, V _a1076, V _a1077, V[] _rest1073) => {
IC[] _ic1081 = _ic;
return Call(cEl_52, V.Undef, Lit(ref _sh[2], _ln[2], GetC(P_1066, "x", ref _ic1081[126]), Add(GetC(P_1066, "y", ref _ic1081[127]), ((V)((((ToNum(GetC(L_1070, "y", ref _ic1081[128])) - ToNum(GetC(P_1066, "y", ref _ic1081[129]))) * ToNum(Add(i_1079, ((V)(1D))))) / 4D))))), ((V)((r_1068 * ToNum(k_1078)))), ((V)((ry_1069 * ToNum(k_1078)))), ((V)(string.Concat("fill=\"none\" stroke=\"#bcb7ac\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(G_1053, "s", ref _ic1081[130]))))))), "\""))));
}, 2, "", true)), "join", ref _mc1082[73], ((V)("")))), Call(cEl_52, V.Undef, L_1070, ((V)((r_1068 * 0.6))), ((V)((ry_1069 * 0.6))), ((V)("fill=\"#fff6dc\" opacity=\"0.7\" filter=\"url(#cb1)\"")))), Call(cEl_52, V.Undef, L_1070, ((V)((r_1068 * 0.44))), ((V)((ry_1069 * 0.44))), ((V)("fill=\"url(#k27l)\"")))), Call(cEl_52, V.Undef, Lit(ref _sh[3], _ln[3], ((V)((ToNum(GetC(L_1070, "x", ref _ic1071[131])) - (r_1068 * 0.15)))), ((V)((ToNum(GetC(L_1070, "y", ref _ic1071[132])) - (ry_1069 * 0.12))))), ((V)((r_1068 * 0.14))), ((V)((ry_1069 * 0.1))), ((V)("fill=\"#ffffff\""))));
return default;
}, 2, "", true);
InvokeC(Arr(((V)(0.3)), ((V)(0.7))), "forEach", ref _mc1100[75], Fn((V _arrowThis1090, int _argc1083, V t_1089, V _a1086, V _a1087, V _a1088, V[] _rest1084) => {
MC[] _mc1099 = _mc;
return InvokeC(Arr(((V)(0.14)), ((V)(0.38)), ((V)(0.62)), ((V)(0.86))), "forEach", ref _mc1099[74], Fn((V _arrowThis1098, int _argc1091, V u_1097, V _a1094, V _a1095, V _a1096, V[] _rest1092) => {
return ((V)(s_1054.V(Call(can_1055, V.Undef, u_1097, t_1089)).Str));
}, 1, "", true));
}, 1, "", true));
{
V P_1101 = default;
V z_1102 = default;
double r_1103 = 0;
double ry_1104 = 0;
JsStrBuf h_1105 = null;
P_1101 = Call(cE_49, V.Undef, G_1053, ((V)(0.5)), ((V)(0.5)));
z_1102 = GetC(P_1101, "z", ref _ic1056[133]);
r_1103 = (11D * ToNum(z_1102));
ry_1104 = (r_1103 * ToNum(GetC(P_1101, "q", ref _ic1056[134])));
h_1105 = JsStrBuf.Local("");
{
double a_1106 = 0;
a_1106 = (-1D);
while (true) {
if (!((a_1106 <= 1.001))) break;
{
double b_1108 = 0;
b_1108 = (-1D);
while (true) {
if (!((b_1108 <= 1.001))) break;
if ((((a_1106 * a_1106) + (b_1108 * b_1108)) < 0.86)) {
h_1105.V(Call(cD_51, V.Undef, Add(GetC(P_1101, "x", ref _ic1056[135]), ((V)((a_1106 * r_1103)))), Add(GetC(P_1101, "y", ref _ic1056[136]), ((V)((b_1108 * ry_1104)))), ((V)((0.18 * ToNum(z_1102)))), ((V)(((0.18 * ToNum(z_1102)) * ToNum(GetC(P_1101, "q", ref _ic1056[137])))))));
}
b_1108 = (b_1108 + 0.11);
}
}
a_1106 = (a_1106 + 0.085);
}
}
s_1054.V(Add(Call(cEl_52, V.Undef, P_1101, ((V)((r_1103 * 1.06))), ((V)((ry_1104 * 1.06))), ((V)("fill=\"#000000\" opacity=\"0.1\"")), ((V)((0.4 * ToNum(z_1102))))), Call(cEl_52, V.Undef, P_1101, ((V)(r_1103)), ((V)(ry_1104)), ((V)(string.Concat("fill=\"#fbfaf7\" stroke=\"#cfcbc2\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(GetC(G_1053, "s", ref _ic1056[138]))))))), "\"")))))).S(string.Concat("<path d=\"", h_1105.Str, "\" fill=\"#bfbab0\"/>"));
}
s_1054.S(string.Concat("<path d=\"", ToStr(InvokeC(G_1053, "quad", ref _mc1100[76], ((V)(0.28)), ((V)(0.885)), ((V)(0.72)), ((V)(0.915)))), "\" fill=\"#2c2c2c\" stroke=\"#e6e4de\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_1053, "s", ref _ic1056[139]))))))), "\"/><path d=\"M", ToStr(InvokeC(G_1053, "P", ref _mc1100[77], ((V)(0.285)), ((V)(0.895)))), "L", ToStr(InvokeC(G_1053, "P", ref _mc1100[78], ((V)(0.715)), ((V)(0.895)))), "M", ToStr(InvokeC(G_1053, "P", ref _mc1100[79], ((V)(0.285)), ((V)(0.905)))), "L", ToStr(InvokeC(G_1053, "P", ref _mc1100[80], ((V)(0.715)), ((V)(0.905)))), "\" stroke=\"#f4f3ef\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_1053, "s", ref _ic1056[140]))))))), "\"/>"));
return ((V)(JsStrBuf.Begin().S(s_1054.Str).V(Call(cShade_53, V.Undef, G_1053, ((V)(0.22)), ((V)(0.05)))).V(Call(mould_44, V.Undef, G_1053, ((V)(1.4)), Arr(((V)("#4a4946"))), ((V)("#e9e7e1")))).End()));
return default;
}, 1, "cPots", false);
cTray_61 = Fn((V _self1110, int _argc1111, V G_1117, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
MC[] _mc1141 = _mc;
IC[] _ic1170 = _ic;
V R_1118 = default;
double u0_1119 = 0;
double u1_1120 = 0;
double t0_1121 = 0;
double t1_1122 = 0;
double mt_1123 = 0;
V O_1124 = default;
V hp_1125 = default;
V TS_1126 = default;
V US_1127 = default;
JsStrBuf s_1128 = null;
JsStrBuf sw_1129 = null;
JsStrBuf bn_1130 = null;
JsStrBuf v_1131 = null;
double NL_1132 = 0;
double NM_1133 = 0;
V GC_1134 = default;
double su_1135 = 0;
double st_1136 = 0;
JsStrBuf le_1137 = null;
JsStrBuf cr_1138 = null;
V side_1139 = default;
V rim_1140 = default;
if (_self1110.IsNullish) _self1110 = GlobalV;
R_1118 = Call(rng_13, V.Undef, ((V)("tray27")));
u0_1119 = 0.2;
u1_1120 = 0.8;
t0_1121 = 0.24;
t1_1122 = 0.8;
mt_1123 = 1.07;
O_1124 = InvokeC(G_1117, "quad", ref _mc1141[81], ((V)(u0_1119)), ((V)(t0_1121)), ((V)(u1_1120)), ((V)(t1_1122)));
hp_1125 = FnTup((V _arrowThis1151, int _argc1142, V u_1148, V t_1149, V m_1150, V _a1147, V[] _rest1143) => {
MC[] _mc1153 = _mc;
V y_1152 = default;
y_1152 = InvokeC(G_1117, "y", ref _mc1153[82], t_1149);
return new Tup(InvokeC(G_1117, "x", ref _mc1153[83], u_1148, y_1152), Call(cHi_50, V.Undef, G_1117, y_1152, m_1150));
return default;
}, 3, "", true);
TS_1126 = Call(rep_18, V.Undef, ((V)(13D)), Fn((V _arrowThis1161, int _argc1154, V i_1160, V _a1157, V _a1158, V _a1159, V[] _rest1155) => {
return ((V)((t0_1121 + (((t1_1122 - t0_1121) * ToNum(i_1160)) / 12D))));
}, 1, "", true));
US_1127 = Call(rep_18, V.Undef, ((V)(25D)), Fn((V _arrowThis1169, int _argc1162, V i_1168, V _a1165, V _a1166, V _a1167, V[] _rest1163) => {
return ((V)((u0_1119 + (((u1_1120 - u0_1119) * ToNum(i_1168)) / 24D))));
}, 1, "", true));
s_1128 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(G_1117, "tr", ref _ic1170[141])), "\" fill=\"#eee2cc\"/>")).V(Call(cBlots_55, V.Undef, G_1117, ((V)("tray27b")), ((V)(10D)), Arr(((V)("#f8f0e2")), ((V)("#dccbb0")), ((V)("#f3e8d6"))), ((V)(0.55)), ((V)(60D)))).End());
sw_1129 = new JsStrBuf("");
bn_1130 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(80D)), Fn((V _arrowThis1177, int _argc1171, V _a1173, V _a1174, V _a1175, V _a1176, V[] _rest1172) => {
MC[] _mc1194 = _mc;
IC[] _ic1183 = _ic;
V P_1178 = default;
double rx_1179 = 0;
double a0_1180 = 0;
double a1_1181 = 0;
V d_1182 = default;
P_1178 = Call(cE_49, V.Undef, G_1117, ((V)(((ToNum(Call(R_1118, V.Undef)) * 1.1) - 0.05))), ((V)((0.03 + (ToNum(Call(R_1118, V.Undef)) * 0.95)))));
rx_1179 = ((8D + (ToNum(Call(R_1118, V.Undef)) * 18D)) * ToNum(GetC(P_1178, "z", ref _ic1183[142])));
a0_1180 = ((ToNum(Call(R_1118, V.Undef)) * 2D) * PI_11);
a1_1181 = ((a0_1180 + 0.9) + (ToNum(Call(R_1118, V.Undef)) * 1.3));
d_1182 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1191, int _argc1184, V k_1190, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
IC[] _ic1193 = _ic;
double a_1192 = 0;
a_1192 = (a0_1180 + (((a1_1181 - a0_1180) * ToNum(k_1190)) / 8D));
return Call(P2_48, V.Undef, Arr(Add(GetC(P_1178, "x", ref _ic1193[143]), ((V)((FdLibm.Cos(a_1192) * rx_1179)))), Add(GetC(P_1178, "y", ref _ic1193[144]), ((V)(((FdLibm.Sin(a_1192) * rx_1179) * ToNum(GetC(P_1178, "q", ref _ic1193[145]))))))));
return default;
}, 1, "", true)), "join", ref _mc1194[84], ((V)("L")))).End()));
if (LtN(Call(R_1118, V.Undef), 0.75)) {
sw_1129.S(string.Concat("<path d=\"", ToStr(d_1182), "\" stroke=\"", (LtN(Call(R_1118, V.Undef), 0.5) ? "#fbf4e6" : "#d6c4a4"), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((2D + (ToNum(Call(R_1118, V.Undef)) * 3.5)) * ToNum(GetC(P_1178, "z", ref _ic1183[146]))))))), "\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.3\"/>"));
} else {
bn_1130.V(d_1182);
}
return default;
}, 0, "", true));
s_1128.S(string.Concat("<g filter=\"url(#cb3)\">", sw_1129.Str, "</g><path d=\"", bn_1130.Str, "\" stroke=\"#fffaf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_1117, "s", ref _ic1170[147]))))))), "\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\"/>")).S("<g filter=\"url(#cb6)\">").V(InvokeC(InvokeC(Arr(Arr(((V)(0.1)), ((V)(0.3))), Arr(((V)(0.9)), ((V)(0.55))), Arr(((V)(0.5)), ((V)(0.93)))), "map", ref _mc1141[85], Fn((V _arrowThis1206, int _argc1195, V _a1197, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
IC[] _ic1208 = _ic;
V P_1207 = default;
V u_1203 = default;
V t_1205 = default;
{ V _t1201 = ListOf(_a1197);
{ V _t1202 = GetIdx(_t1201, 0D);
u_1203 = _t1202; }
{ V _t1204 = GetIdx(_t1201, 1D);
t_1205 = _t1204; }
}
P_1207 = Call(cE_49, V.Undef, G_1117, u_1203, t_1205);
return Call(cEl_52, V.Undef, P_1207, ((V)((40D * ToNum(GetC(P_1207, "z", ref _ic1208[148]))))), ((V)((6D * ToNum(GetC(P_1207, "z", ref _ic1208[149]))))), ((V)("fill=\"#ffffff\" opacity=\"0.28\"")));
return default;
}, 1, "", true)), "join", ref _mc1141[86], ((V)("")))).S("</g>");
v_1131 = JsStrBuf.Local(string.Concat(string.Concat("<defs><linearGradient id=\"k27g\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(G_1117, "W", ref _ic1170[150])) * 0.12))))), "\" y2=\"0\"><stop offset=\"0\" stop-color=\"#fff6d0\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff6d0\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"#fff6d0\" stop-opacity=\"0\"/>"), string.Concat("<animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(GetC(G_1117, "W", ref _ic1170[151]))) * 0.2))))), " 0;", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(GetC(G_1117, "W", ref _ic1170[152]))) * 0.2))))), " 0;", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(G_1117, "W", ref _ic1170[153])) * 1.1))))), " 0\" keyTimes=\"0;0.5;1\" dur=\"11s\" repeatCount=\"indefinite\"/></linearGradient></defs><rect x=\"0\" y=\"0\" width=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1117, "W", ref _ic1170[154]))), "\" height=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1117, "H", ref _ic1170[155]))), "\" fill=\"#c9a24e\"/>")));
NL_1132 = 18D;
NM_1133 = 6D;
GC_1134 = Arr(((V)("#dcb862")), ((V)("#e2bf68")), ((V)("#d6b15a")), ((V)("#e8c872")), ((V)("#dfbb64")));
su_1135 = (((u1_1120 - u0_1119) + 0.04) / NL_1132);
st_1136 = (((t1_1122 - t0_1121) + 0.02) / NM_1133);
le_1137 = JsStrBuf.Local("");
cr_1138 = JsStrBuf.Local("");
{
double j_1209 = 0;
j_1209 = 0D;
while (true) {
if (!((j_1209 < NM_1133))) break;
{
double i_1211 = 0;
i_1211 = 0D;
while (true) {
if (!((i_1211 < NL_1132))) break;
double a_1213 = 0;
double b_1214 = 0;
double c_1215 = 0;
double d_1216 = 0;
V J_1217 = default;
V Q_1218 = default;
a_1213 = ((u0_1119 - 0.02) + (su_1135 * i_1211));
b_1214 = (a_1213 + su_1135);
c_1215 = (t0_1121 + (st_1136 * j_1209));
d_1216 = (c_1215 + st_1136);
J_1217 = Fn((V _arrowThis1225, int _argc1219, V _a1221, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
return ((V)(((ToNum(Call(R_1118, V.Undef)) - 0.5) * 0.004)));
}, 0, "", true);
Q_1218 = Arr(Call(hp_1125, V.Undef, Add(((V)(a_1213)), Call(J_1217, V.Undef)), Add(((V)(c_1215)), Call(J_1217, V.Undef)), ((V)(mt_1123))), Call(hp_1125, V.Undef, Add(((V)((b_1214 + 0.003))), Call(J_1217, V.Undef)), Add(((V)(c_1215)), Call(J_1217, V.Undef)), ((V)(mt_1123))), Call(hp_1125, V.Undef, Add(((V)((b_1214 + 0.003))), Call(J_1217, V.Undef)), ((V)((d_1216 + 0.008))), ((V)(mt_1123))), Call(hp_1125, V.Undef, Add(((V)(a_1213)), Call(J_1217, V.Undef)), ((V)((d_1216 + 0.008))), ((V)(mt_1123))));
v_1131.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Q_1218, "map", ref _mc1141[87], P2_48), "join", ref _mc1141[88], ((V)("L")))), "Z\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(GC_1134, ((double)(ToInt32((ToNum(Call(R_1118, V.Undef)) * ToNum(GetLen(GC_1134)))) | ToInt32(0D)))), ((V)((0.98 + (ToNum(Call(R_1118, V.Undef)) * 0.04)))))), "\"/>"));
le_1137.S("M").V(Call(P2_48, V.Undef, GetI(Q_1218, 3))).S("L").V(Call(P2_48, V.Undef, GetI(Q_1218, 0))).S("L").V(Call(P2_48, V.Undef, GetI(Q_1218, 1)));
if (LtN(Call(R_1118, V.Undef), 0.55)) {
V p1_1226 = default;
V p2_1227 = default;
V p3_1228 = default;
p1_1226 = Call(hp_1125, V.Undef, ((V)((a_1213 + (su_1135 * ToNum(Call(R_1118, V.Undef)))))), ((V)((c_1215 + (st_1136 * 0.1)))), ((V)(mt_1123)));
p2_1227 = Call(hp_1125, V.Undef, ((V)((a_1213 + (su_1135 * ToNum(Call(R_1118, V.Undef)))))), ((V)((c_1215 + (st_1136 * 0.5)))), ((V)(mt_1123)));
p3_1228 = Call(hp_1125, V.Undef, ((V)((a_1213 + (su_1135 * ToNum(Call(R_1118, V.Undef)))))), ((V)((c_1215 + (st_1136 * 0.9)))), ((V)(mt_1123)));
cr_1138.S(string.Concat("M", ToStr(Call(P2_48, V.Undef, p1_1226)), "L", ToStr(Call(P2_48, V.Undef, p2_1227)), "L", ToStr(Call(P2_48, V.Undef, p3_1228))));
}
i_1211++;
}
}
j_1209++;
}
}
v_1131.S(string.Concat("<path d=\"", le_1137.Str, "\" stroke=\"#fff0b0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(GetC(G_1117, "s", ref _ic1170[156]))))))), "\" fill=\"none\" opacity=\"0.7\"/><path d=\"", cr_1138.Str, "\" stroke=\"#9a7428\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(G_1117, "s", ref _ic1170[157]))))))), "\" fill=\"none\" opacity=\"0.6\"/><rect x=\"0\" y=\"0\" width=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1117, "W", ref _ic1170[158]))), "\" height=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1117, "H", ref _ic1170[159]))), "\" fill=\"url(#k27g)\"/>"));
side_1139 = Fn((V _arrowThis1237, int _argc1229, V u_1235, V col_1236, V _a1233, V _a1234, V[] _rest1230) => {
MC[] _mc1246 = _mc;
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(TS_1126, "map", ref _mc1246[89], Fn((V _arrowThis1245, int _argc1238, V t_1244, V _a1241, V _a1242, V _a1243, V[] _rest1239) => {
return Call(P2_48, V.Undef, Call(hp_1125, V.Undef, u_1235, t_1244, ((V)(1D))));
}, 1, "", true)), "join", ref _mc1246[90], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(TS_1126, "slice", ref _mc1246[91]), "reverse", ref _mc1246[92]), "map", ref _mc1246[93], Fn((V _arrowThis1254, int _argc1247, V t_1253, V _a1250, V _a1251, V _a1252, V[] _rest1248) => {
return Call(P2_48, V.Undef, Call(hp_1125, V.Undef, u_1235, t_1253, ((V)(mt_1123))));
}, 1, "", true)), "join", ref _mc1246[94], ((V)("L")))), "Z\" fill=\"", ToStr(col_1236), "\"/>")));
}, 2, "", true);
v_1131.V(Add(Call(side_1139, V.Undef, ((V)(u0_1119)), ((V)("#f4e9d6"))), Call(side_1139, V.Undef, ((V)(u1_1120)), ((V)("#e0d0b4"))))).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(US_1127, "map", ref _mc1141[95], Fn((V _arrowThis1262, int _argc1255, V u_1261, V _a1258, V _a1259, V _a1260, V[] _rest1256) => {
return Call(P2_48, V.Undef, Call(hp_1125, V.Undef, u_1261, ((V)(t1_1122)), ((V)(1D))));
}, 1, "", true)), "join", ref _mc1141[96], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(US_1127, "slice", ref _mc1141[97]), "reverse", ref _mc1141[98]), "map", ref _mc1141[99], Fn((V _arrowThis1270, int _argc1263, V u_1269, V _a1266, V _a1267, V _a1268, V[] _rest1264) => {
return Call(P2_48, V.Undef, Call(hp_1125, V.Undef, u_1269, ((V)(t1_1122)), ((V)(mt_1123))));
}, 1, "", true)), "join", ref _mc1141[100], ((V)("L")))), "Z\" fill=\"#fbf1de\"/>"));
rim_1140 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(TS_1126, "map", ref _mc1141[101], Fn((V _arrowThis1278, int _argc1271, V t_1277, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
return Call(P2_48, V.Undef, Call(hp_1125, V.Undef, ((V)(u0_1119)), t_1277, ((V)(mt_1123))));
}, 1, "", true)), "join", ref _mc1141[102], ((V)("L")))).S("L").V(InvokeC(InvokeC(US_1127, "map", ref _mc1141[103], Fn((V _arrowThis1286, int _argc1279, V u_1285, V _a1282, V _a1283, V _a1284, V[] _rest1280) => {
return Call(P2_48, V.Undef, Call(hp_1125, V.Undef, u_1285, ((V)(t1_1122)), ((V)(mt_1123))));
}, 1, "", true)), "join", ref _mc1141[104], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(TS_1126, "slice", ref _mc1141[105]), "reverse", ref _mc1141[106]), "map", ref _mc1141[107], Fn((V _arrowThis1294, int _argc1287, V t_1293, V _a1290, V _a1291, V _a1292, V[] _rest1288) => {
return Call(P2_48, V.Undef, Call(hp_1125, V.Undef, ((V)(u1_1120)), t_1293, ((V)(mt_1123))));
}, 1, "", true)), "join", ref _mc1141[108], ((V)("L")))).End()));
v_1131.S(string.Concat("<path d=\"", ToStr(rim_1140), "\" stroke=\"#ffc874\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((7D * ToNum(GetC(G_1117, "s", ref _ic1170[160]))))))), "\" fill=\"none\" filter=\"url(#cb3)\" opacity=\"0.6\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.4")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(rim_1140), "\" stroke=\"#fff2d0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_1117, "s", ref _ic1170[161]))))))), "\" fill=\"none\"/>"));
s_1128.S(string.Concat("<path d=\"", ToStr(O_1124), "\" fill=\"none\" stroke=\"#ffd9a0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((12D * ToNum(GetC(G_1117, "s", ref _ic1170[162]))))))), "\" opacity=\"0.25\" filter=\"url(#cb6)\"/><defs><clipPath id=\"k27t\"><path d=\"", ToStr(O_1124), "\"/></clipPath></defs><g clip-path=\"url(#k27t)\">", v_1131.Str, "</g>"));
s_1128.S(string.Concat("<path d=\"", ToStr(O_1124), "\" fill=\"none\" stroke=\"#fbf6ec\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((4D * ToNum(GetC(G_1117, "s", ref _ic1170[163]))))))), "\"/><path d=\"", ToStr(O_1124), "\" fill=\"none\" stroke=\"#9e7424\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((2.2 * ToNum(GetC(G_1117, "s", ref _ic1170[164]))))))), "\"/><path d=\"", ToStr(O_1124), "\" fill=\"none\" stroke=\"#e2b552\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(GetC(G_1117, "s", ref _ic1170[165]))))))), "\"/><path d=\"", ToStr(O_1124), "\" fill=\"none\" stroke=\"#fff0b8\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(GetC(G_1117, "s", ref _ic1170[166]))))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(GetC(G_1117, "s", ref _ic1170[167]))))))), ")\"/>"));
return ((V)(JsStrBuf.Begin().S(s_1128.Str).V(Call(cShade_53, V.Undef, G_1117, ((V)(0.2)), ((V)(0.05)))).V(Call(mould_44, V.Undef, G_1117, ((V)(6D)), Arr(((V)("#dccdb2")), ((V)("#f6eee0")), ((V)("#d2c1a3")), ((V)("#fbf5ea")), ((V)("#e6d9c2"))), ((V)("#ffffff")), ((V)(string.Concat("<path d=\"", ToStr(GetC(Call(band_43, V.Undef, G_1117, ((V)(6D)), ((V)(0D)), ((V)(1D))), "lip", ref _ic1170[168])), "\" stroke=\"#d4a548\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_1117, "s", ref _ic1170[169]))))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_1117, "s", ref _ic1170[170]))))))), ")\"/>"))))).End()));
return default;
}, 1, "cTray", false);
cOnyx_62 = Fn((V _self1295, int _argc1296, V G_1302, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
MC[] _mc1318 = _mc;
IC[] _ic1313 = _ic;
V R_1303 = default;
double NU_1304 = 0;
double NT_1305 = 0;
double du_1306 = 0;
double dt_1307 = 0;
V SL_1308 = default;
JsStrBuf s_1309 = null;
JsStrBuf bw_1310 = null;
JsStrBuf bands_1311 = null;
JsStrBuf gl_1312 = null;
if (_self1295.IsNullish) _self1295 = GlobalV;
R_1303 = Call(rng_13, V.Undef, ((V)("onyx27")));
NU_1304 = 4D;
NT_1305 = 3D;
du_1306 = (1D / NU_1304);
dt_1307 = (1D / NT_1305);
SL_1308 = Arr(((V)("#f6dfb2")), ((V)("#f3d7a2")), ((V)("#f8e5c0")), ((V)("#f1d29c")));
s_1309 = JsStrBuf.Local(string.Concat("<defs><linearGradient id=\"k27b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8a5f1e\"/><stop offset=\"0.35\" stop-color=\"#f2cf7a\"/><stop offset=\"0.5\" stop-color=\"#fff0b8\"/><stop offset=\"0.7\" stop-color=\"#d9a84a\"/><stop offset=\"1\" stop-color=\"#7a5418\"/></linearGradient>", "<radialGradient id=\"k27o\"><stop offset=\"0\" stop-color=\"#fffaf0\" stop-opacity=\"0.75\"/><stop offset=\"0.5\" stop-color=\"#ffe2a8\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#ffd080\" stop-opacity=\"0\"/></radialGradient>", string.Concat("<radialGradient id=\"k27n\" cx=\"0.4\" cy=\"0.35\" r=\"0.7\"><stop offset=\"0\" stop-color=\"#fff6d8\"/><stop offset=\"0.4\" stop-color=\"#e8bc62\"/><stop offset=\"1\" stop-color=\"#8a5f1e\"/></radialGradient></defs><path d=\"", ToStr(GetC(G_1302, "tr", ref _ic1313[171])), "\" fill=\"#e8c890\"/>")));
{
double j_1314 = 0;
j_1314 = 0D;
while (true) {
if (!((j_1314 < NT_1305))) break;
{
double i_1316 = 0;
i_1316 = 0D;
while (true) {
if (!((i_1316 < NU_1304))) break;
s_1309.S(string.Concat("<path d=\"", ToStr(InvokeC(G_1302, "quad", ref _mc1318[109], ((V)(((i_1316 * du_1306) - (NumTruthy(i_1316) ? 0D : 0.05)))), ((V)((j_1314 * dt_1307))), ((V)((((i_1316 + 1D) * du_1306) + ((i_1316 == (NU_1304 - 1D)) ? 0.05 : 0D)))), ((V)(((j_1314 + 1D) * dt_1307))))), "\" fill=\"", ToStr(GetIdx(SL_1308, ((i_1316 + (j_1314 * 2D)) % 4D))), "\"/>"));
i_1316++;
}
}
j_1314++;
}
}
s_1309.V(Call(cBlots_55, V.Undef, G_1302, ((V)("onx1")), ((V)(12D)), Arr(((V)("#e2a556")), ((V)("#fff4dc")), ((V)("#d99a4c"))), ((V)(0.45)), ((V)(70D))));
bw_1310 = new JsStrBuf("");
bands_1311 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis1326, int _argc1319, V f_1325, V _a1322, V _a1323, V _a1324, V[] _rest1320) => {
double c_1327 = 0;
double A_1328 = 0;
double fr_1329 = 0;
double ph_1330 = 0;
double A2_1331 = 0;
c_1327 = (((-0.05) + (ToNum(f_1325) * 0.22)) + (ToNum(Call(R_1303, V.Undef)) * 0.06));
A_1328 = (0.05 + (ToNum(Call(R_1303, V.Undef)) * 0.08));
fr_1329 = (4D + (ToNum(Call(R_1303, V.Undef)) * 5D));
ph_1330 = (ToNum(Call(R_1303, V.Undef)) * 6D);
A2_1331 = (0.02 + (ToNum(Call(R_1303, V.Undef)) * 0.02));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis1339, int _argc1332, V k_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
MC[] _mc1356 = _mc;
IC[] _ic1344 = _ic;
double off_1340 = 0;
V col_1341 = default;
double w_1342 = 0;
V d_1343 = default;
off_1340 = (ToNum(k_1338) * (0.008 + (ToNum(Call(R_1303, V.Undef)) * 0.012)));
col_1341 = GetK(Arr(((V)("#fff3da")), ((V)("#d49a50")), ((V)("#f8e4bc")), ((V)("#bf8640")), ((V)("#ffffff")), ((V)("#e3b06a")), ((V)("#fff8ea"))), k_1338);
w_1342 = ((0.3 + (ToNum(Call(R_1303, V.Undef)) * 1.6)) * ToNum(GetC(G_1302, "s", ref _ic1344[172])));
d_1343 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(27D)), Fn((V _arrowThis1352, int _argc1345, V q_1351, V _a1348, V _a1349, V _a1350, V[] _rest1346) => {
MC[] _mc1355 = _mc;
double u_1353 = 0;
double x_1354 = 0;
u_1353 = ((-0.05) + (ToNum(q_1351) * 0.0423));
x_1354 = System.Math.Abs((u_1353 - 0.5));
return InvokeC(G_1302, "P", ref _mc1355[110], ((V)(u_1353)), ((V)((((c_1327 + off_1340) + (A_1328 * FdLibm.Sin(((x_1354 * fr_1329) + ph_1330)))) + (A2_1331 * FdLibm.Sin(((x_1354 * 17D) + (ph_1330 * 2D))))))));
return default;
}, 1, "", true)), "join", ref _mc1356[111], ((V)("L")))).End()));
bands_1311.S(string.Concat("<path d=\"", ToStr(d_1343), "\" stroke=\"", ToStr(col_1341), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(w_1342)))), "\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 + (ToNum(Call(R_1303, V.Undef)) * 0.4)))))), "\" stroke-linejoin=\"round\"/>"));
if (SEqN(k_1338, 2D)) {
bw_1310.V(d_1343);
}
return default;
}, 1, "", true));
return default;
}, 1, "", true));
s_1309.S(string.Concat("<g filter=\"url(#cb1)\"><path d=\"", bw_1310.Str, "\" stroke=\"#d08c3c\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((5D * ToNum(GetC(G_1302, "s", ref _ic1313[173]))))))), "\" fill=\"none\" opacity=\"0.35\"/></g>")).S(bands_1311.Str);
s_1309.V(InvokeC(Call(rep_18, V.Undef, ((V)(110D)), Fn((V _arrowThis1363, int _argc1357, V _a1359, V _a1360, V _a1361, V _a1362, V[] _rest1358) => {
IC[] _ic1365 = _ic;
V P_1364 = default;
P_1364 = Call(cE_49, V.Undef, G_1302, Call(R_1303, V.Undef), Call(R_1303, V.Undef));
return Call(cEl_52, V.Undef, P_1364, ((V)((0.3 * ToNum(GetC(P_1364, "z", ref _ic1365[174]))))), ((V)(((0.3 * ToNum(GetC(P_1364, "z", ref _ic1365[175]))) * ToNum(GetC(P_1364, "q", ref _ic1365[176]))))), ((V)(string.Concat("fill=\"", (LtN(Call(R_1303, V.Undef), 0.6) ? "#fffaf0" : "#b77a34"), "\" opacity=\"0.55\""))));
return default;
}, 0, "", true)), "join", ref _mc1318[112], ((V)(""))));
{
double j_1366 = 0;
j_1366 = 0D;
while (true) {
if (!((j_1366 < NT_1305))) break;
{
double i_1368 = 0;
i_1368 = 0D;
while (true) {
if (!((i_1368 < NU_1304))) break;
V P_1370 = default;
double w_1371 = 0;
double h_1372 = 0;
P_1370 = Call(cE_49, V.Undef, G_1302, ((V)(((i_1368 + 0.5) * du_1306))), ((V)(((j_1366 + 0.5) * dt_1307))));
w_1371 = (ToNum(InvokeC(G_1302, "x", ref _mc1318[113], ((V)(((i_1368 + 1D) * du_1306))), GetC(P_1370, "y", ref _ic1313[177]))) - ToNum(InvokeC(G_1302, "x", ref _mc1318[114], ((V)((i_1368 * du_1306))), GetC(P_1370, "y", ref _ic1313[178]))));
h_1372 = (ToNum(InvokeC(G_1302, "y", ref _mc1318[115], ((V)(((j_1366 + 1D) * dt_1307))))) - ToNum(InvokeC(G_1302, "y", ref _mc1318[116], ((V)((j_1366 * dt_1307))))));
s_1309.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetC(P_1370, "x", ref _ic1313[179]))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetC(P_1370, "y", ref _ic1313[180]))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((w_1371 * 0.6))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((h_1372 * 0.7))))), "\" fill=\"url(#k27o)\" opacity=\"0.6\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;0.85;0.45")), ((V)(9D)), ((V)((-((i_1368 * 2D) + (j_1366 * 3D))))), Call(SPL_15, V.Undef, ((V)(2D))))), "</ellipse>"));
i_1368++;
}
}
j_1366++;
}
}
s_1309.S(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(GetC(G_1302, "W", ref _ic1313[181]))) * 0.4))))), "\" y=\"0\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(G_1302, "W", ref _ic1313[182])) * 0.1))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1302, "H", ref _ic1313[183]))), "\" fill=\"#ffffff\" opacity=\"0.14\" transform=\"skewX(-25)\">", ToStr(Call(at_47, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(G_1302, "W", ref _ic1313[184])) * 1.7))))), " 0"))), ((V)(13D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;1\"")))), "</rect>"));
gl_1312 = JsStrBuf.Local("");
{
double i_1373 = 0;
i_1373 = 1D;
while (true) {
if (!((i_1373 < NU_1304))) break;
gl_1312.S("M").V(InvokeC(G_1302, "P", ref _mc1318[117], ((V)((i_1373 * du_1306))), ((V)((-0.02))))).S("L").V(InvokeC(G_1302, "P", ref _mc1318[118], ((V)((i_1373 * du_1306))), ((V)(1.02))));
i_1373++;
}
}
{
double j_1375 = 0;
j_1375 = 1D;
while (true) {
if (!((j_1375 < NT_1305))) break;
gl_1312.V(InvokeC(G_1302, "hl", ref _mc1318[120], InvokeC(G_1302, "y", ref _mc1318[119], ((V)((j_1375 * dt_1307))))));
j_1375++;
}
}
s_1309.S(string.Concat("<path d=\"", gl_1312.Str, "\" stroke=\"#7a5418\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(GetC(G_1302, "s", ref _ic1313[185]))))))), "\" fill=\"none\"/><path d=\"", gl_1312.Str, "\" stroke=\"url(#k27b)\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(GetC(G_1302, "s", ref _ic1313[186]))))))), "\" fill=\"none\"/><path d=\"", gl_1312.Str, "\" stroke=\"#fff3c8\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(G_1302, "s", ref _ic1313[187]))))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.25) * ToNum(GetC(G_1302, "s", ref _ic1313[188]))))))), ")\"/>"));
{
V P_1377 = default;
V z_1378 = default;
V q_1379 = default;
double R0_1380 = 0;
V cx_1381 = default;
V cy_1382 = default;
V D_1383 = default;
JsStrBuf v_1384 = null;
V pp_1385 = default;
V vn_1386 = default;
V c1_1387 = default;
double rr_1388 = 0;
P_1377 = Call(cE_49, V.Undef, G_1302, ((V)(0.5)), ((V)(0.42)));
z_1378 = GetC(P_1377, "z", ref _ic1313[189]);
q_1379 = GetC(P_1377, "q", ref _ic1313[190]);
R0_1380 = (20D * ToNum(z_1378));
cx_1381 = GetC(P_1377, "x", ref _ic1313[191]);
cy_1382 = GetC(P_1377, "y", ref _ic1313[192]);
D_1383 = Fn((V _arrowThis1396, int _argc1389, V m_1395, V _a1392, V _a1393, V _a1394, V[] _rest1390) => {
return Lit(ref _sh[4], _ln[4], cx_1381, Call(cHi_50, V.Undef, G_1302, cy_1382, m_1395));
}, 1, "", true);
v_1384 = new JsStrBuf(JsStrBuf.Begin().V(Add(Add(Add(Add(Call(cEl_52, V.Undef, P_1377, ((V)((R0_1380 * 1.2))), ((V)(((R0_1380 * 1.2) * ToNum(q_1379)))), ((V)("fill=\"#000000\" opacity=\"0.18\" filter=\"url(#cb3)\"")), ((V)((0.8 * ToNum(z_1378))))), Call(cEl_52, V.Undef, P_1377, ((V)((R0_1380 * 1.1))), ((V)(((R0_1380 * 1.1) * ToNum(q_1379)))), ((V)(string.Concat("fill=\"url(#k27b)\" stroke=\"#6a4612\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(z_1378)))))), "\""))))), Call(cEl_52, V.Undef, P_1377, ((V)((R0_1380 * 0.96))), ((V)(((R0_1380 * 0.96) * ToNum(q_1379)))), ((V)("fill=\"#3a2410\"")))), Call(cEl_52, V.Undef, Call(D_1383, V.Undef, ((V)(1.025))), ((V)((R0_1380 * 0.8))), ((V)(((R0_1380 * 0.8) * ToNum(q_1379)))), ((V)("fill=\"#24160a\"")))), Call(cEl_52, V.Undef, Call(D_1383, V.Undef, ((V)(1.05))), ((V)((R0_1380 * 0.55))), ((V)(((R0_1380 * 0.55) * ToNum(q_1379)))), ((V)("fill=\"#160d05\""))))).S(string.Concat("<g>", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.3;0.75;0.3")), ((V)(5D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), ToStr(Call(cEl_52, V.Undef, Call(D_1383, V.Undef, ((V)(1.05))), ((V)((R0_1380 * 0.5))), ((V)(((R0_1380 * 0.5) * ToNum(q_1379)))), ((V)("fill=\"#ffd99a\" filter=\"url(#cb3)\"")))), "</g>")).End());
pp_1385 = Fn((V _arrowThis1405, int _argc1397, V r_1403, V b_1404, V _a1401, V _a1402, V[] _rest1398) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)((FdLibm.Cos(ToNum(b_1404)) * ToNum(r_1403)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(ToNum(b_1404)) * ToNum(r_1403)))))).End()));
}, 2, "", true);
vn_1386 = InvokeC(Call(rep_18, V.Undef, ((V)(20D)), Fn((V _arrowThis1413, int _argc1406, V k_1412, V _a1409, V _a1410, V _a1411, V[] _rest1407) => {
double a_1414 = 0;
a_1414 = (((ToNum(k_1412) / 20D) * 2D) * PI_11);
return ((V)(string.Concat("M", ToStr(Call(pp_1385, V.Undef, ((V)((R0_1380 * 0.28))), ((V)(a_1414)))), "Q", ToStr(Call(pp_1385, V.Undef, ((V)((R0_1380 * 0.62))), ((V)((a_1414 + 0.32))))), " ", ToStr(Call(pp_1385, V.Undef, ((V)((R0_1380 * 0.9))), ((V)((a_1414 + 0.75))))))));
return default;
}, 1, "", true)), "join", ref _mc1318[121], ((V)("")));
c1_1387 = Call(D_1383, V.Undef, ((V)(1.015)));
v_1384.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_16, V.Undef, GetC(c1_1387, "x", ref _ic1313[193]))), " ", ToStr(Call(f1_16, V.Undef, GetC(c1_1387, "y", ref _ic1313[194]))), ") scale(1 ", ToStr(Call(n4_17, V.Undef, q_1379)), ")\"><g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(18D)), ((V)(0D)), ((V)("")))), "<path d=\"", ToStr(vn_1386), "\" stroke=\"#6a4612\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * ToNum(z_1378)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(vn_1386), "\" stroke=\"#d4a548\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.05 * ToNum(z_1378)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(vn_1386), "\" stroke=\"#fff0b8\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_1378)))))), "\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_1378)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_1378)))))), ")\"/></g>")).S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((R0_1380 * 0.22))))), "\" fill=\"url(#k27n)\" stroke=\"#7a5418\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_1378)))))), "\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-R0_1380) * 0.07))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-R0_1380) * 0.08))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((R0_1380 * 0.08))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((R0_1380 * 0.05))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/></g>"));
rr_1388 = (R0_1380 * 1.03);
v_1384.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_1381) - rr_1388))))), " ", ToStr(Call(f1_16, V.Undef, cy_1382)), "A", ToStr(Call(f1_16, V.Undef, ((V)(rr_1388)))), " ", ToStr(Call(f1_16, V.Undef, ((V)((rr_1388 * ToNum(q_1379)))))), " 0 0 1 ", ToStr(Call(f1_16, V.Undef, Add(cx_1381, ((V)((rr_1388 * 0.3)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_1382) - ((rr_1388 * ToNum(q_1379)) * 0.95)))))), "\" stroke=\"#fff6d0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(z_1378)))))), "\" fill=\"none\" stroke-linecap=\"round\"/>"));
Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis1422, int _argc1415, V i_1421, V _a1418, V _a1419, V _a1420, V[] _rest1416) => {
MC[] _mc1438 = _mc;
double a0_1423 = 0;
V d_1424 = default;
double dur_1425 = 0;
V b_1426 = default;
a0_1423 = (((ToNum(i_1421) / 12D) * 2D) * PI_11);
d_1424 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis1434, int _argc1427, V k_1433, V _a1430, V _a1431, V _a1432, V[] _rest1428) => {
double f_1435 = 0;
double r_1436 = 0;
double a_1437 = 0;
f_1435 = (ToNum(k_1433) / 15D);
r_1436 = (R0_1380 * (3.2 - (2.9 * f_1435)));
a_1437 = (a0_1423 + (f_1435 * 2.2));
return Call(P2_48, V.Undef, Arr(Add(cx_1381, ((V)((FdLibm.Cos(a_1437) * r_1436)))), Add(cy_1382, ((V)(((FdLibm.Sin(a_1437) * r_1436) * ToNum(q_1379)))))));
return default;
}, 1, "", true)), "join", ref _mc1438[122], ((V)("L")))).End()));
dur_1425 = (6D + (ToNum(i_1421) % 4D));
b_1426 = Call(n4_17, V.Undef, ((V)(((-ToNum(i_1421)) * 0.7))));
v_1384.S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_1378)))))), "\" fill=\"#ffe7a8\" opacity=\"0\"><animateMotion path=\"", ToStr(d_1424), "\" dur=\"", NumStr(dur_1425), "s\" begin=\"", ToStr(b_1426), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;0.95;0.9;0\" keyTimes=\"0;0.15;0.8;1\" dur=\"", NumStr(dur_1425), "s\" begin=\"", ToStr(b_1426), "s\" repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
s_1309.S(v_1384.Str);
}
s_1309.V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis1446, int _argc1439, V i_1445, V _a1442, V _a1443, V _a1444, V[] _rest1440) => {
IC[] _ic1449 = _ic;
V P_1447 = default;
V z_1448 = default;
P_1447 = Call(cE_49, V.Undef, G_1302, ((V)((0.05 + (ToNum(Call(R_1303, V.Undef)) * 0.9)))), ((V)((0.05 + (ToNum(Call(R_1303, V.Undef)) * 0.9)))));
z_1448 = GetC(P_1447, "z", ref _ic1449[195]);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(P_1447, "x", ref _ic1449[196])) - (1.4 * ToNum(z_1448))))))), " ", ToStr(Call(f1_16, V.Undef, GetC(P_1447, "y", ref _ic1449[197]))), "H", ToStr(Call(f1_16, V.Undef, Add(GetC(P_1447, "x", ref _ic1449[198]), ((V)((1.4 * ToNum(z_1448))))))), "M", ToStr(Call(f1_16, V.Undef, GetC(P_1447, "x", ref _ic1449[199]))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(P_1447, "y", ref _ic1449[200])) - (0.9 * ToNum(z_1448))))))), "V", ToStr(Call(f1_16, V.Undef, Add(GetC(P_1447, "y", ref _ic1449[201]), ((V)((0.9 * ToNum(z_1448))))))), "\" stroke=\"#fff8e0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(z_1448)))))), "\" stroke-linecap=\"round\" opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;0.9;0")), ((V)((5D + (ToNum(i_1445) % 4D)))), ((V)(((-ToNum(i_1445)) * 0.9))), ((V)(" keyTimes=\"0;0.7;0.8;1\"")))), "</path>")));
return default;
}, 1, "", true)), "join", ref _mc1318[123], ((V)(""))));
return ((V)(JsStrBuf.Begin().S(s_1309.Str).V(Call(cShade_53, V.Undef, G_1302, ((V)(0.1)), ((V)(0.04)))).V(Call(mould_44, V.Undef, G_1302, ((V)(2.6)), Arr(((V)("#2a1e14")), ((V)("#7a5a2c")), ((V)("#c99a44"))), ((V)("#fff0c8")), ((V)(string.Concat("<path d=\"", ToStr(GetC(Call(band_43, V.Undef, G_1302, ((V)(2.6)), ((V)(0D)), ((V)(1D))), "lip", ref _ic1313[202])), "\" stroke=\"#ffd99a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((3D * ToNum(GetC(G_1302, "s", ref _ic1313[203]))))))), "\" fill=\"none\" filter=\"url(#cb3)\" opacity=\"0.5\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.3;0.65;0.3")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"))))).End()));
return default;
}, 1, "cOnyx", false);
RD_8 = GetC(GV("window", ref _ic1450[204]), "RenoDraw", ref _ic1450[205]);
X_9 = GetC(GV("window", ref _ic1450[206]), "House3D", ref _ic1450[207]);
if (!(Truthy(((((((((((RD_8 is var _t1451 && !Truthy(_t1451) ? _t1451 : GetC(RD_8, "PLUS26", ref _ic1450[208])) is var _t1452 && !Truthy(_t1452) ? _t1452 : GetC(RD_8, "H20", ref _ic1450[209])) is var _t1453 && !Truthy(_t1453) ? _t1453 : GetC(RD_8, "H21", ref _ic1450[210])) is var _t1454 && !Truthy(_t1454) ? _t1454 : GetC(RD_8, "H14", ref _ic1450[211])) is var _t1455 && !Truthy(_t1455) ? _t1455 : GetC(RD_8, "H11", ref _ic1450[212])) is var _t1456 && !Truthy(_t1456) ? _t1456 : GetC(RD_8, "N", ref _ic1450[213])) is var _t1457 && !Truthy(_t1457) ? _t1457 : GetC(RD_8, "H13", ref _ic1450[214])) is var _t1458 && !Truthy(_t1458) ? _t1458 : GetC(RD_8, "H10", ref _ic1450[215])) is var _t1459 && !Truthy(_t1459) ? _t1459 : X_9) is var _t1460 && !Truthy(_t1460) ? _t1460 : GetC(X_9, "K", ref _ic1450[216]))))) {
Call(GV("setTimeout", ref _ic1450[217]), V.Undef, boot_1461.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS27", ref _ic1450[218]))) {
return default;
}
shade_10 = GetC(GetC(X_9, "K", ref _ic1450[219]), "shade", ref _ic1450[220]);
PI_11 = System.Math.PI;
H_12 = GetC(RD_8, "H10", ref _ic1450[221]);
{ V _t1462 = H_12;
if (_t1462.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1462));
{ V _t1463 = Get(_t1462, "rng");
rng_13 = _t1463; }
{ V _t1464 = Get(_t1462, "an");
an_14 = _t1464; }
{ V _t1465 = Get(_t1462, "SPL");
SPL_15 = _t1465; }
{ V _t1466 = Get(_t1462, "f1");
f1_16 = _t1466; }
{ V _t1467 = Get(_t1462, "n4");
n4_17 = _t1467; }
{ V _t1468 = Get(_t1462, "rep");
rep_18 = _t1468; } }
{ V _t1469 = GetC(RD_8, "H13", ref _ic1450[222]);
if (_t1469.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1469));
{ V _t1470 = Get(_t1469, "FL");
FL_19 = _t1470; }
{ V _t1471 = Get(_t1469, "fblot");
fblot_20 = _t1471; } }
{ V _t1472 = GetC(RD_8, "H20", ref _ic1450[223]);
if (_t1472.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1472));
{ V _t1473 = Get(_t1472, "W");
W_21 = _t1473; }
{ V _t1474 = Get(_t1472, "polyW");
polyW_22 = _t1474; }
{ V _t1475 = Get(_t1472, "lineW");
lineW_23 = _t1475; }
{ V _t1476 = Get(_t1472, "crvW");
crvW_24 = _t1476; }
{ V _t1477 = Get(_t1472, "chip");
chip_25 = _t1477; } }
TR_26 = ((V)("M14 0H66L80 56H0Z"));
wk_27 = Fn((V _arrowThis1485, int _argc1478, V v_1484, V _a1481, V _a1482, V _a1483, V[] _rest1479) => {
return ((V)(((52D + (28D * ToNum(v_1484))) / 80D)));
}, 1, "", true);
gv_28 = Fn((V _arrowThis1493, int _argc1486, V t_1492, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
return ((V)((ToNum(t_1492) * (0.7 + (0.3 * ToNum(t_1492))))));
}, 1, "", true);
K_29 = Fn((V _arrowThis1501, int _argc1494, V y_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
IC[] _ic1504 = _ic;
return ((V)((Truthy(GetC(RD_8, "_FLAT", ref _ic1504[224])) ? 0.82 : H1503(H1502(ToNum(y_1500))))));
}, 1, "", true);
pt_30 = Fn((V _arrowThis1512, int _argc1505, V p_1511, V _a1508, V _a1509, V _a1510, V[] _rest1506) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetI(p_1511, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(p_1511, 1))).End()));
}, 1, "", true);
quadW_31 = Fn((V _arrowThis1523, int _argc1513, V u0_1519, V y0_1520, V u1_1521, V y1_1522, V[] _rest1514) => {
return Call(polyW_22, V.Undef, Arr(Arr(u0_1519, y0_1520), Arr(u1_1521, y0_1520), Arr(u1_1521, y1_1522), Arr(u0_1519, y1_1522)));
}, 4, "", true);
dot_32 = Fn((V _arrowThis1534, int _argc1524, V u_1530, V y_1531, V r_1532, V ex_1533, V[] _rest1525) => {
Tup p_1535 = default;
V k_1536 = default;
p_1535 = CallT(W_21, V.Undef, u_1530, y_1531);
k_1536 = Call(K_29, V.Undef, y_1531);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, p_1535.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_1535.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_1532) * ToNum(k_1536)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(r_1532) * ToNum(k_1536)) * (0.55 + (0.2 * H1502(ToNum(y_1531))))))))), "\" ", ToStr(ex_1533), "/>")));
return default;
}, 4, "", true);
dotD_33 = Fn((V _arrowThis1546, int _argc1537, V u_1543, V y_1544, V r_1545, V _a1542, V[] _rest1538) => {
Tup p_1547 = default;
V k_1548 = default;
double rx_1549 = 0;
double ry_1550 = 0;
p_1547 = CallT(W_21, V.Undef, u_1543, y_1544);
k_1548 = Call(K_29, V.Undef, y_1544);
rx_1549 = (ToNum(r_1545) * ToNum(k_1548));
ry_1550 = (rx_1549 * (0.55 + (0.2 * H1502(ToNum(y_1544)))));
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_1547.Get(0)) - rx_1549))))), " ", ToStr(Call(f1_16, V.Undef, p_1547.Get(1))), "a", ToStr(Call(f1_16, V.Undef, ((V)(rx_1549)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(ry_1550)))), " 0 1 0 ", ToStr(Call(f1_16, V.Undef, ((V)((2D * rx_1549))))), " 0a", ToStr(Call(f1_16, V.Undef, ((V)(rx_1549)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(ry_1550)))), " 0 1 0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-2D) * rx_1549))))), " 0Z")));
return default;
}, 3, "", true);
rrW_34 = Fn((V _arrowThis1563, int _argc1551, V u0_1557, V y0_1558, V u1_1559, V y1_1560, V[] _rest1552) => {
MC[] _mc1583 = _mc;
V P_1564 = default;
V ru_1561 = default;
V ry_1562 = default;
ru_1561 = (_argc1551 > 4 ? _rest1552[0] : V.Undef);
ry_1562 = (_argc1551 > 5 ? _rest1552[1] : V.Undef);
P_1564 = Arr();
InvokeC(Arr(Arr(((V)((ToNum(u1_1559) - ToNum(ru_1561)))), Add(y0_1558, ry_1562), ((V)(((-PI_11) / 2D)))), Arr(((V)((ToNum(u1_1559) - ToNum(ru_1561)))), ((V)((ToNum(y1_1560) - ToNum(ry_1562)))), ((V)(0D))), Arr(Add(u0_1557, ru_1561), ((V)((ToNum(y1_1560) - ToNum(ry_1562)))), ((V)((PI_11 / 2D)))), Arr(Add(u0_1557, ru_1561), Add(y0_1558, ry_1562), ((V)(PI_11)))), "forEach", ref _mc1583[125], Fn((V _arrowThis1578, int _argc1565, V _a1567, V _a1568, V _a1569, V _a1570, V[] _rest1566) => {
MC[] _mc1582 = _mc;
V cu_1573 = default;
V cy_1575 = default;
V a0_1577 = default;
{ V _t1571 = ListOf(_a1567);
{ V _t1572 = GetIdx(_t1571, 0D);
cu_1573 = _t1572; }
{ V _t1574 = GetIdx(_t1571, 1D);
cy_1575 = _t1574; }
{ V _t1576 = GetIdx(_t1571, 2D);
a0_1577 = _t1576; }
}
{
double i_1579 = 0;
i_1579 = 0D;
while (true) {
if (!((i_1579 <= 4D))) break;
V a_1581 = default;
a_1581 = Add(a0_1577, ((V)(((i_1579 / 8D) * PI_11))));
PushC(P_1564, ref _mc1582[124], Arr(Add(cu_1573, ((V)((ToNum(ru_1561) * FdLibm.Cos(ToNum(a_1581)))))), Add(cy_1575, ((V)((ToNum(ry_1562) * FdLibm.Sin(ToNum(a_1581))))))));
i_1579++;
}
}
return default;
}, 1, "", true));
return Call(polyW_22, V.Undef, P_1564);
return default;
}, 6, "", true);
refl_35 = Fn((V _arrowThis1592, int _argc1584, V op_1590, V col_1591, V _a1588, V _a1589, V[] _rest1585) => {
return ((V)(string.Concat("<g filter=\"url(#fb3)\"><path d=\"", ToStr(Call(polyW_22, V.Undef, Arr(Arr(((V)(0.17)), ((V)(0D))), Arr(((V)(0.33)), ((V)(0D))), Arr(((V)(0.37)), ((V)(0.5))), Arr(((V)(0.14)), ((V)(0.5)))))), "\" fill=\"", ToStr((col_1591 is var _t1593 && Truthy(_t1593) ? _t1593 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(op_1590), "\"/><path d=\"", ToStr(Call(polyW_22, V.Undef, Arr(Arr(((V)(0.2)), ((V)(0D))), Arr(((V)(0.3)), ((V)(0D))), Arr(((V)(0.32)), ((V)(0.3))), Arr(((V)(0.18)), ((V)(0.3)))))), "\" fill=\"", ToStr((col_1591 is var _t1594 && Truthy(_t1594) ? _t1594 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(op_1590) * 0.8))))), "\"/>", ToStr(Call(dot_32, V.Undef, ((V)(0.55)), ((V)(0.22)), ((V)(7D)), ((V)(string.Concat("fill=\"", ToStr((col_1591 is var _t1595 && Truthy(_t1595) ? _t1595 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(op_1590) * 0.7))))), "\""))))), "</g>")));
}, 2, "", true);
walk_36 = Fn((V _arrowThis1609, int _argc1596, V R_1602, V u_1603, V y_1604, V du_1605, V[] _rest1597) => {
MC[] _mc1613 = _mc;
V P_1610 = default;
V dy_1606 = default;
V n_1607 = default;
V jit_1608 = default;
dy_1606 = (_argc1596 > 4 ? _rest1597[0] : V.Undef);
n_1607 = (_argc1596 > 5 ? _rest1597[1] : V.Undef);
jit_1608 = (_argc1596 > 6 ? _rest1597[2] : V.Undef);
P_1610 = Arr(Arr(u_1603, y_1604));
{
double i_1611 = 0;
i_1611 = 0D;
while (true) {
if (!(Lt(((V)(i_1611)), n_1607))) break;
u_1603 = Add(u_1603, Add(du_1605, ((V)(((ToNum(Call(R_1602, V.Undef)) - 0.5) * ToNum(jit_1608))))));
y_1604 = Add(y_1604, Add(dy_1606, ((V)((((ToNum(Call(R_1602, V.Undef)) - 0.5) * ToNum(jit_1608)) * 1.4)))));
PushC(P_1610, ref _mc1613[126], Arr(u_1603, y_1604));
i_1611++;
}
}
return P_1610;
return default;
}, 7, "", true);
heel_37 = Fn((V _arrowThis1624, int _argc1614, V R_1620, V n_1621, V u0_1622, V u1_1623, V[] _rest1615) => {
MC[] _mc1638 = _mc;
return InvokeC(Call(rep_18, V.Undef, n_1621, Fn((V _arrowThis1631, int _argc1625, V _a1627, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
double y_1632 = 0;
V u_1633 = default;
V p_1634 = default;
V k_1635 = default;
double l_1636 = 0;
double a_1637 = 0;
y_1632 = (0.15 + (ToNum(Call(R_1620, V.Undef)) * 0.85));
u_1633 = Add(u0_1622, ((V)((ToNum(Call(R_1620, V.Undef)) * (ToNum(u1_1623) - ToNum(u0_1622))))));
p_1634 = Call(W_21, V.Undef, u_1633, ((V)(y_1632)));
k_1635 = Call(K_29, V.Undef, ((V)(y_1632)));
l_1636 = ((1D + (ToNum(Call(R_1620, V.Undef)) * 2.2)) * ToNum(k_1635));
a_1637 = ((ToNum(Call(R_1620, V.Undef)) - 0.5) * 1.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, p_1634)), "q", ToStr(Call(f1_16, V.Undef, ((V)(((l_1636 * 0.5) * FdLibm.Cos(a_1637)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(k_1635)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((l_1636 * FdLibm.Cos(a_1637)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((l_1636 * FdLibm.Sin(a_1637)) * 0.5))))), "\" stroke=\"#2e2a26\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((0.14 + (ToNum(Call(R_1620, V.Undef)) * 0.22)) * ToNum(k_1635)))))), "\" stroke-linecap=\"round\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_1620, V.Undef)) * 0.35)))))), "\"/>")));
return default;
}, 0, "", true)), "join", ref _mc1638[127], ((V)("")));
}, 4, "", true);
{ V _t1639 = GetC(RD_8, "H21", ref _ic1450[225]);
if (_t1639.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1639));
{ V _t1640 = Get(_t1639, "band");
band_43 = _t1640; }
{ V _t1641 = Get(_t1639, "mould");
mould_44 = _t1641; }
{ V _t1642 = Get(_t1639, "mkV");
mkV_45 = _t1642; } }
CFRM_46 = GetC(GetC(RD_8, "H14", ref _ic1450[226]), "FRM", ref _ic1450[227]);
{ V _t1643 = H_12;
if (_t1643.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1643));
{ V _t1644 = Get(_t1643, "at");
at_47 = _t1644; }
{ V _t1645 = Get(_t1643, "P2");
P2_48 = _t1645; } }
cE_49 = Fn((V _arrowThis1655, int _argc1646, V G_1652, V u_1653, V t_1654, V _a1651, V[] _rest1647) => {
MC[] _mc1657 = _mc;
IC[] _ic1658 = _ic;
V y_1656 = default;
y_1656 = InvokeC(G_1652, "y", ref _mc1657[128], t_1654);
return Lit(ref _sh[5], _ln[5], InvokeC(G_1652, "x", ref _mc1657[129], u_1653, y_1656), y_1656, InvokeC(G_1652, "z", ref _mc1657[130], y_1656), ((V)((0.28 + (0.22 * (1D - (ToNum(y_1656) / ToNum(GetC(G_1652, "H", ref _ic1658[228])))))))));
return default;
}, 3, "", true);
cHi_50 = Fn((V _arrowThis1668, int _argc1659, V G_1665, V y_1666, V m_1667, V _a1664, V[] _rest1660) => {
IC[] _ic1669 = _ic;
return ((V)((ToNum(GetC(G_1665, "VY", ref _ic1669[229])) - ((ToNum(GetC(G_1665, "VY", ref _ic1669[230])) - ToNum(y_1666)) * ToNum(m_1667)))));
}, 3, "", true);
cD_51 = Fn((V _arrowThis1680, int _argc1670, V x_1676, V y_1677, V rx_1678, V ry_1679, V[] _rest1671) => {
return ((V)(string.Concat("M", ToStr(Call(n4_17, V.Undef, ((V)((ToNum(x_1676) - ToNum(rx_1678)))))), " ", ToStr(Call(n4_17, V.Undef, y_1677)), "a", ToStr(Call(n4_17, V.Undef, rx_1678)), " ", ToStr(Call(n4_17, V.Undef, ry_1679)), " 0 1 0 ", ToStr(Call(n4_17, V.Undef, ((V)((2D * ToNum(rx_1678)))))), " 0a", ToStr(Call(n4_17, V.Undef, rx_1678)), " ", ToStr(Call(n4_17, V.Undef, ry_1679)), " 0 1 0 ", ToStr(Call(n4_17, V.Undef, ((V)(((-2D) * ToNum(rx_1678)))))), " 0")));
}, 4, "", true);
cEl_52 = Fn((V _arrowThis1692, int _argc1681, V P_1687, V rx_1688, V ry_1689, V ex_1690, V[] _rest1682) => {
IC[] _ic1693 = _ic;
V dy_1691 = default;
dy_1691 = (_argc1681 > 4 ? _rest1682[0] : V.Undef);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetC(P_1687, "x", ref _ic1693[231]))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(GetC(P_1687, "y", ref _ic1693[232]), (dy_1691 is var _t1694 && Truthy(_t1694) ? _t1694 : ((V)(0D)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, rx_1688)), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ry_1689)), "\" ", ToStr(ex_1690), "/>")));
}, 5, "", true);
cShade_53 = Fn((V _arrowThis1704, int _argc1695, V G_1701, V a_1702, V b_1703, V _a1700, V[] _rest1696) => {
IC[] _ic1706 = _ic;
return ((V)(string.Concat("<defs><linearGradient id=\"k27s\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"", ToStr(a_1702), "\"/><stop offset=\"0.7\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"0.92\" stop-color=\"#ffffff\" stop-opacity=\"", ToStr((b_1703 is var _t1705 && Truthy(_t1705) ? _t1705 : ((V)(0.05)))), "\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><path d=\"", ToStr(GetC(G_1701, "tr", ref _ic1706[233])), "\" fill=\"url(#k27s)\"/>")));
}, 3, "", true);
cDoc_54 = Fn((V _arrowThis1715, int _argc1707, V G_1713, V body_1714, V _a1711, V _a1712, V[] _rest1708) => {
MC[] _mc1717 = _mc;
IC[] _ic1716 = _ic;
return ((V)(string.Concat("<defs><clipPath id=\"k27c\"><path d=\"", ToStr(GetC(G_1713, "tr", ref _ic1716[234])), "\"/></clipPath>", ToStr(InvokeC(G_1713, "b", ref _mc1717[131], ((V)(1D)))), ToStr(InvokeC(G_1713, "b", ref _mc1717[132], ((V)(3D)))), ToStr(InvokeC(G_1713, "b", ref _mc1717[133], ((V)(6D)))), "</defs><g clip-path=\"url(#k27c)\">", ToStr(body_1714), "</g>")));
}, 2, "", true);
cBlots_55 = Fn((V _arrowThis1730, int _argc1718, V G_1724, V sd_1725, V n_1726, V cols_1727, V[] _rest1719) => {
MC[] _mc1744 = _mc;
V R_1731 = default;
V op_1728 = default;
V w_1729 = default;
op_1728 = (_argc1718 > 4 ? _rest1719[0] : V.Undef);
w_1729 = (_argc1718 > 5 ? _rest1719[1] : V.Undef);
R_1731 = Call(rng_13, V.Undef, sd_1725);
return ((V)(JsStrBuf.Begin().S(string.Concat("<g filter=\"url(#cb6)\" opacity=\"", ToStr(op_1728), "\">")).V(InvokeC(Call(rep_18, V.Undef, n_1726, Fn((V _arrowThis1739, int _argc1732, V i_1738, V _a1735, V _a1736, V _a1737, V[] _rest1733) => {
MC[] _mc1743 = _mc;
double t_1740 = 0;
V y_1741 = default;
V z_1742 = default;
t_1740 = (0.05 + (ToNum(Call(R_1731, V.Undef)) * 0.92));
y_1741 = InvokeC(G_1724, "y", ref _mc1743[134], ((V)(t_1740)));
z_1742 = InvokeC(G_1724, "z", ref _mc1743[135], y_1741);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, InvokeC(G_1724, "x", ref _mc1743[136], ((V)(((ToNum(Call(R_1731, V.Undef)) * 1.1) - 0.05))), y_1741))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_1741)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Add(w_1729, ((V)((ToNum(Call(R_1731, V.Undef)) * ToNum(w_1729)))))) * ToNum(z_1742)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(((4D + (ToNum(Call(R_1731, V.Undef)) * 5D)) * ToNum(z_1742)))))), "\" fill=\"", ToStr(GetIdx(cols_1727, (ToNum(i_1738) % ToNum(GetLen(cols_1727))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1744[137], ((V)("")))).S("</g>").End()));
return default;
}, 6, "", true);
cStain_56 = Fn((V _arrowThis1756, int _argc1745, V G_1751, V u_1752, V t_1753, V rw_1754, V[] _rest1746) => {
MC[] _mc1773 = _mc;
IC[] _ic1787 = _ic;
V P_1757 = default;
V Rr_1758 = default;
V pts_1759 = default;
V d_1760 = default;
V d2_1761 = default;
V sd_1755 = default;
sd_1755 = (_argc1745 > 4 ? _rest1746[0] : V.Undef);
P_1757 = Call(cE_49, V.Undef, G_1751, u_1752, t_1753);
Rr_1758 = Call(rng_13, V.Undef, sd_1755);
pts_1759 = Call(rep_18, V.Undef, ((V)(22D)), FnTup((V _arrowThis1769, int _argc1762, V i_1768, V _a1765, V _a1766, V _a1767, V[] _rest1763) => {
IC[] _ic1772 = _ic;
double a_1770 = 0;
double k_1771 = 0;
a_1770 = (((ToNum(i_1768) / 22D) * 2D) * PI_11);
k_1771 = ((ToNum(rw_1754) * ToNum(GetC(P_1757, "z", ref _ic1772[235]))) * (0.78 + (ToNum(Call(Rr_1758, V.Undef)) * 0.4)));
return new Tup(Add(GetC(P_1757, "x", ref _ic1772[236]), ((V)((FdLibm.Cos(a_1770) * k_1771)))), Add(GetC(P_1757, "y", ref _ic1772[237]), ((V)(((FdLibm.Sin(a_1770) * k_1771) * ToNum(GetC(P_1757, "q", ref _ic1772[238])))))));
return default;
}, 1, "", true));
d_1760 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_1759, "map", ref _mc1773[138], P2_48), "join", ref _mc1773[139], ((V)("L")))).S("Z").End()));
d2_1761 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(pts_1759, "map", ref _mc1773[140], FnTup((V _arrowThis1785, int _argc1774, V _a1776, V _a1777, V _a1778, V _a1779, V[] _rest1775) => {
IC[] _ic1786 = _ic;
V x_1782 = default;
V y_1784 = default;
{ V _t1780 = ListOf(_a1776);
{ V _t1781 = GetIdx(_t1780, 0D);
x_1782 = _t1781; }
{ V _t1783 = GetIdx(_t1780, 1D);
y_1784 = _t1783; }
}
return new Tup(Add(GetC(P_1757, "x", ref _ic1786[239]), ((V)(((ToNum(x_1782) - ToNum(GetC(P_1757, "x", ref _ic1786[240]))) * 0.6)))), Add(GetC(P_1757, "y", ref _ic1786[241]), ((V)(((ToNum(y_1784) - ToNum(GetC(P_1757, "y", ref _ic1786[242]))) * 0.6)))));
}, 1, "", true)), "map", ref _mc1773[141], P2_48), "join", ref _mc1773[142], ((V)("L")))).S("Z").End()));
return ((V)(string.Concat("<path d=\"", ToStr(d_1760), "\" fill=\"#cdb078\" opacity=\"0.38\"/><path d=\"", ToStr(d_1760), "\" fill=\"none\" stroke=\"#9c7642\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(GetC(P_1757, "z", ref _ic1787[243]))))))), "\" opacity=\"0.55\"/><path d=\"", ToStr(d2_1761), "\" fill=\"#c4a264\" opacity=\"0.2\"/><path d=\"", ToStr(d2_1761), "\" fill=\"none\" stroke=\"#a8844e\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(GetC(P_1757, "z", ref _ic1787[244]))))))), "\" opacity=\"0.42\"/>")));
return default;
}, 5, "", true);
cWeb_57 = Fn((V _arrowThis1800, int _argc1788, V G_1794, V u_1795, V t_1796, V r_1797, V[] _rest1789) => {
MC[] _mc1824 = _mc;
IC[] _ic1806 = _ic;
V P_1801 = default;
double z_1802 = 0;
V A_1803 = default;
double sx_1804 = 0;
V d_1805 = default;
V fl_1798 = default;
V col_1799 = default;
fl_1798 = (_argc1788 > 4 ? _rest1789[0] : V.Undef);
col_1799 = (_argc1788 > 5 ? _rest1789[1] : V.Undef);
P_1801 = Call(cE_49, V.Undef, G_1794, u_1795, t_1796);
z_1802 = (ToNum(GetC(P_1801, "z", ref _ic1806[245])) * ToNum(r_1797));
A_1803 = Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis1814, int _argc1807, V k_1813, V _a1810, V _a1811, V _a1812, V[] _rest1808) => {
return ((V)((((ToNum(k_1813) / 5D) * PI_11) / 2D)));
}, 1, "", true));
sx_1804 = (Truthy(fl_1798) ? (-1D) : 1D);
d_1805 = InvokeC(InvokeC(A_1803, "map", ref _mc1824[143], Fn((V _arrowThis1822, int _argc1815, V a_1821, V _a1818, V _a1819, V _a1820, V[] _rest1816) => {
IC[] _ic1823 = _ic;
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, GetC(P_1801, "x", ref _ic1823[246]))).S(" ").V(Call(f1_16, V.Undef, GetC(P_1801, "y", ref _ic1823[247]))).S("l").V(Call(f1_16, V.Undef, ((V)((((sx_1804 * FdLibm.Cos(ToNum(a_1821))) * 9D) * z_1802))))).S(" ").V(Call(f1_16, V.Undef, ((V)((((-FdLibm.Sin(ToNum(a_1821))) * 5D) * z_1802))))).End()));
}, 1, "", true)), "join", ref _mc1824[144], ((V)("")));
InvokeC(Arr(((V)(0.35)), ((V)(0.65)), ((V)(0.95))), "forEach", ref _mc1824[147], Fn((V _arrowThis1832, int _argc1825, V k_1831, V _a1828, V _a1829, V _a1830, V[] _rest1826) => {
MC[] _mc1842 = _mc;
d_1805 = ((V)(JsStrBuf.Begin().V(d_1805).S("M").V(InvokeC(InvokeC(A_1803, "map", ref _mc1842[145], Fn((V _arrowThis1840, int _argc1833, V a_1839, V _a1836, V _a1837, V _a1838, V[] _rest1834) => {
IC[] _ic1841 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, Add(GetC(P_1801, "x", ref _ic1841[248]), ((V)(((((sx_1804 * FdLibm.Cos(ToNum(a_1839))) * 9D) * z_1802) * ToNum(k_1831))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetC(P_1801, "y", ref _ic1841[249])) - (((FdLibm.Sin(ToNum(a_1839)) * 5D) * z_1802) * ToNum(k_1831))))))).End()));
}, 1, "", true)), "join", ref _mc1842[146], ((V)("L")))).End()));
return default;
}, 1, "", true));
return ((V)(string.Concat("<path d=\"", ToStr(d_1805), "\" stroke=\"", ToStr(col_1799), "\" stroke-opacity=\"0.75\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(GetC(G_1794, "s", ref _ic1806[250]))))))), "\" fill=\"none\"/>")));
return default;
}, 6, "", true);
CEIL27_63 = Lit(ref _sh[6], _ln[6], cAcou_58, cBead_59, cPots_60, cTray_61, cOnyx_62);
CMEMO_64 = NewObj(0).V;
WALL27_65 = Lit(ref _sh[7], _ln[7], ((V)("#ddd0b0")), ((V)("#e9dec4")), ((V)("#a8b79b")), ((V)("#d6c3a3")), ((V)("#ebe5da")));
CB27_66 = Lit(ref _sh[8], _ln[8], Arr(((V)("#e6dfca")), ((V)("#e4dcc6"))), Arr(((V)("#f2e9d2")), ((V)("#f4ecd8"))), Arr(((V)("#f4f3ef")), ((V)("#4a4946"))), Arr(((V)("#eee2cc")), ((V)("#f6eee0"))), Arr(((V)("#f2d7a6")), ((V)("#c99a44"))));
BRASS_67 = ((V)("<stop offset=\"0\" stop-color=\"#8a5f1e\"/><stop offset=\"0.35\" stop-color=\"#f2cf7a\"/><stop offset=\"0.5\" stop-color=\"#fff0b8\"/><stop offset=\"0.7\" stop-color=\"#d9a84a\"/><stop offset=\"1\" stop-color=\"#8a5f1e\"/>"));
HOOD27_68 = Lit(ref _sh[9], _ln[9], ((V)("<path d=\"M16 26H64V31H16Z\" fill=\"#8a6a2a\" opacity=\"0.14\"/>")), ((V)(string.Concat("<rect x=\"27\" y=\"26\" width=\"26\" height=\"9\" fill=\"#f7f3ea\" stroke=\"#c4b99f\" stroke-width=\"0.3\"/><path d=\"M40 26V35M28.2 27.2H38.8V33.8H28.2ZM41.2 27.2H51.8V33.8H41.2Z\" stroke=\"#d2c8b0\" stroke-width=\"0.25\" fill=\"none\"/><circle cx=\"38.2\" cy=\"33\" r=\"0.35\" fill=\"#b08a4a\"/><circle cx=\"41.8\" cy=\"33\" r=\"0.35\" fill=\"#b08a4a\"/>", "<rect x=\"28\" y=\"35\" width=\"24\" height=\"2.6\" fill=\"#e6e6e2\" stroke=\"#9a9a96\" stroke-width=\"0.25\"/><rect x=\"28\" y=\"37\" width=\"24\" height=\"0.7\" fill=\"#55585a\"/><circle cx=\"49.5\" cy=\"36\" r=\"0.35\" fill=\"#7a7e80\"/><circle cx=\"48.3\" cy=\"36\" r=\"0.35\" fill=\"#7a7e80\"/><ellipse cx=\"40\" cy=\"39.4\" rx=\"9\" ry=\"1.4\" fill=\"#fff4d2\" opacity=\"0.6\"/>"))), ((V)(string.Concat("<defs><linearGradient id=\"k27m\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#868c91\"/><stop offset=\"0.35\" stop-color=\"#e9edf0\"/><stop offset=\"0.6\" stop-color=\"#b9bfc4\"/><stop offset=\"1\" stop-color=\"#787e83\"/></linearGradient></defs><rect x=\"36.4\" y=\"26\" width=\"7.2\" height=\"11.5\" fill=\"url(#k27m)\" stroke=\"#6c7276\" stroke-width=\"0.25\"/>", "<path d=\"M29.5 41.5L36.4 37.5H43.6L50.5 41.5Z\" fill=\"url(#k27m)\" stroke=\"#6c7276\" stroke-width=\"0.25\"/><rect x=\"29.5\" y=\"41.5\" width=\"21\" height=\"1.1\" fill=\"#5e6468\"/><path d=\"M38 27V37M42 27V37\" stroke=\"#ffffff\" stroke-width=\"0.15\" opacity=\"0.6\"/><ellipse cx=\"40\" cy=\"44\" rx=\"9.5\" ry=\"1.4\" fill=\"#fff4d2\" opacity=\"0.55\"/>"))), ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"k27p\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#d6c6aa\"/><stop offset=\"0.4\" stop-color=\"#f6eddd\"/><stop offset=\"1\" stop-color=\"#c9b594\"/></linearGradient><linearGradient id=\"k27q\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\">").V(BRASS_67).S("</linearGradient></defs>").S("<path d=\"M34 26H46C46 32 49.5 36.5 53 40H27C30.5 36.5 34 32 34 26Z\" fill=\"url(#k27p)\" stroke=\"#b8a482\" stroke-width=\"0.25\"/><path d=\"M37 26C37 32 34.5 36.5 31.5 40M43 26C43 32 45.5 36.5 48.5 40\" stroke=\"#c99a44\" stroke-width=\"0.9\" fill=\"none\"/><path d=\"M36.8 26C36.8 32 34.3 36.5 31.3 40M42.8 26C42.8 32 45.3 36.5 48.3 40\" stroke=\"#fff0b8\" stroke-width=\"0.2\" fill=\"none\"/>").S("<rect x=\"26.4\" y=\"40\" width=\"27.2\" height=\"2.4\" rx=\"0.4\" fill=\"url(#k27q)\" stroke=\"#7a5418\" stroke-width=\"0.2\"/><path d=\"M27 40.5H53\" stroke=\"#fff3c8\" stroke-width=\"0.2\"/><ellipse cx=\"40\" cy=\"44.6\" rx=\"11\" ry=\"1.5\" fill=\"#fff0c8\" opacity=\"0.6\"/>").End())), ((V)("<defs><linearGradient id=\"k27x\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd99a\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffd99a\" stop-opacity=\"0\"/></linearGradient></defs><rect x=\"16\" y=\"26\" width=\"48\" height=\"10\" fill=\"url(#k27x)\"/>")));
cardOf27_69 = Fn((V _arrowThis1850, int _argc1843, V k_1849, V _a1846, V _a1847, V _a1848, V[] _rest1844) => {
IC[] _ic1853 = _ic;
V G_1851 = default;
V w_1852 = default;
G_1851 = Call(mkV_45, V.Undef, GetC(CFRM_46, "card", ref _ic1853[251]));
w_1852 = GetK(WALL27_65, k_1849);
return ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M16 26H64V56H16Z\" fill=\"", ToStr(w_1852), "\"/><path d=\"M0 0L16 26V56H0Z\" fill=\"", ToStr(Call(shade_10, V.Undef, w_1852, ((V)(0.88)))), "\"/><path d=\"M80 0L64 26V56H80Z\" fill=\"", ToStr(Call(shade_10, V.Undef, w_1852, ((V)(0.8)))), "\"/><path d=\"M16 26V56M64 26V56\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/>")).V(Call(cDoc_54, V.Undef, G_1851, InvokeK(CEIL27_63, k_1849, G_1851))).S(string.Concat("<path d=\"", ToStr(GetC(G_1851, "tr", ref _ic1853[252])), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.25\" stroke-width=\"0.5\"/>")).V(GetK(HOOD27_68, k_1849)).End()));
return default;
}, 1, "", true);
N_70 = GetC(RD_8, "N", ref _ic1450[253]);
{ V _t1854 = H_12;
if (_t1854.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1854));
{ V _t1855 = Get(_t1854, "cam");
cam_71 = _t1855; } }
{ V _t1856 = GetC(RD_8, "H11", ref _ic1450[254]);
if (_t1856.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1856));
{ V _t1857 = Get(_t1856, "DEF11");
DEF11_72 = _t1857; }
{ V _t1858 = Get(_t1856, "zsort");
zsort_73 = _t1858; } }
lbox_74 = Fn((V _arrowThis1867, int _argc1859, V C_1865, V o_1866, V _a1863, V _a1864, V[] _rest1860) => {
MC[] _mc1869 = _mc;
IC[] _ic1868 = _ic;
return InvokeC(H_12, "box3", ref _mc1869[148], C_1865, Object_assign(NewObj(0).V, o_1866, Lit(ref _sh[10], _ln[10], V.Null, V.Null, ((V)((Truthy(GetC(o_1866, "gl", ref _ic1868[256])) ? Min(ToNum(GetC(o_1866, "gl", ref _ic1868[255])), 0.2) : 0D))), ((V)(1D)), ((V)(0.95)), Call(shade_10, V.Undef, GetC(o_1866, "col", ref _ic1868[257]), ((V)(0.32))), ((V)(0.5)))));
}, 2, "", true);
lcyl_75 = Fn((V _arrowThis1882, int _argc1870, V C_1876, V a_1877, V b_1878, V r_1879, V[] _rest1871) => {
IC[] _ic1884 = _ic;
V col_1880 = default;
V o_1881 = default;
col_1880 = (_argc1870 > 4 ? _rest1871[0] : V.Undef);
o_1881 = (_argc1870 > 5 ? _rest1871[1] : V.Undef);
return Invoke(H_12, "cyl3", C_1876, a_1877, b_1878, r_1879, col_1880, Object_assign(Lit(ref _sh[11], _ln[11], ((V)(0.8))), (o_1881 is var _t1883 && Truthy(_t1883) ? _t1883 : NewObj(0).V), Lit(ref _sh[12], _ln[12], ((o_1881 is var _t1885 && !Truthy(_t1885) ? _t1885 : GetC(o_1881, "mat", ref _ic1884[258])) is var _t1886 && Truthy(_t1886) ? _t1886 : ((V)("plastic"))), V.Null, ((V)(0.95)))));
}, 6, "", true);
lsph_76 = Fn((V _arrowThis1898, int _argc1887, V C_1893, V q_1894, V r_1895, V col_1896, V[] _rest1888) => {
MC[] _mc1900 = _mc;
IC[] _ic1901 = _ic;
V c_1899 = default;
V o_1897 = default;
o_1897 = (_argc1887 > 4 ? _rest1888[0] : V.Undef);
c_1899 = InvokeC(C_1893, "P", ref _mc1900[149], q_1894);
return ((V)(JsStrBuf.Begin().V(Invoke(H_12, "sph", C_1893, q_1894, r_1895, col_1896, o_1897)).S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetI(c_1899, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(c_1899, 1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_1895) * ToNum(GetC(C_1893, "k", ref _ic1901[259]))))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_1896, ((V)(0.35)))), "\" stroke-width=\"0.5\"/>")).End()));
return default;
}, 5, "", true);
DEF27_77 = ((V)(JsStrBuf.Begin().V(DEF11_72).S("<filter id=\"l27b1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.8\"/></filter><filter id=\"l27b3\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"3\"/></filter>").S("<radialGradient id=\"l27w\"><stop offset=\"0\" stop-color=\"#fff0c0\" stop-opacity=\"0.85\"/><stop offset=\"0.35\" stop-color=\"#ffd27a\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffc060\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"l27c\"><stop offset=\"0\" stop-color=\"#f2fbff\" stop-opacity=\"0.85\"/><stop offset=\"0.35\" stop-color=\"#d8efff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#c4e4ff\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"l27a\"><stop offset=\"0\" stop-color=\"#fff6e2\" stop-opacity=\"0.9\"/><stop offset=\"0.4\" stop-color=\"#ffdca6\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#ffc880\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"l27g\"><stop offset=\"0\" stop-color=\"#fff4d6\" stop-opacity=\"0.8\"/><stop offset=\"0.4\" stop-color=\"#ffe0a4\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#ffd08a\" stop-opacity=\"0\"/></radialGradient>").End()));
lglow_78 = Fn((V _arrowThis1914, int _argc1902, V C_1908, V q_1909, V r_1910, V op_1911, V[] _rest1903) => {
MC[] _mc1916 = _mc;
IC[] _ic1917 = _ic;
V c_1915 = default;
V A_1912 = default;
V g_1913 = default;
A_1912 = (_argc1902 > 4 ? _rest1903[0] : V.Undef);
g_1913 = (_argc1902 > 5 ? _rest1903[1] : V.Undef);
c_1915 = InvokeC(C_1908, "P", ref _mc1916[150], q_1909);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetI(c_1915, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(c_1915, 1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_1910) * ToNum(GetC(C_1908, "k", ref _ic1917[260]))))))), "\" fill=\"url(#", ToStr((g_1913 is var _t1918 && Truthy(_t1918) ? _t1918 : ((V)("l27w")))), ")\" opacity=\"", ToStr(op_1911), "\">", ToStr((A_1912 is var _t1919 && Truthy(_t1919) ? _t1919 : ((V)("")))), "</circle>")));
return default;
}, 6, "", true);
lring_79 = Fn((V _arrowThis1932, int _argc1920, V C_1926, V y_1927, V r_1928, V a0_1929, V[] _rest1921) => {
V a1_1930 = default;
V n_1931 = default;
a1_1930 = (_argc1920 > 4 ? _rest1921[0] : V.Undef);
n_1931 = (_argc1920 > 5 ? _rest1921[1] : V.Undef);
return Call(rep_18, V.Undef, Add(n_1931, ((V)(1D))), Fn((V _arrowThis1940, int _argc1933, V i_1939, V _a1936, V _a1937, V _a1938, V[] _rest1934) => {
MC[] _mc1942 = _mc;
V a_1941 = default;
a_1941 = Add(a0_1929, ((V)((((ToNum(a1_1930) - ToNum(a0_1929)) * ToNum(i_1939)) / ToNum(n_1931)))));
return InvokeC(C_1926, "p", ref _mc1942[151], ((V)((ToNum(r_1928) * FdLibm.Sin(ToNum(a_1941))))), y_1927, ((V)((ToNum(r_1928) * FdLibm.Cos(ToNum(a_1941))))));
return default;
}, 1, "", true));
}, 6, "", true);
lswing_80 = Fn((V _arrowThis1954, int _argc1943, V C_1949, V q_1950, V deg_1951, V T_1952, V[] _rest1944) => {
MC[] _mc1956 = _mc;
V c_1955 = default;
V b_1953 = default;
b_1953 = (_argc1943 > 4 ? _rest1944[0] : V.Undef);
c_1955 = Call(P2_48, V.Undef, InvokeC(C_1949, "P", ref _mc1956[152], q_1950));
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"", NumStr((-ToNum(deg_1951))), " ", ToStr(c_1955), ";", ToStr(deg_1951), " ", ToStr(c_1955), ";", NumStr((-ToNum(deg_1951))), " ", ToStr(c_1955), "\" dur=\"", ToStr(Call(n4_17, V.Undef, T_1952)), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, (b_1953 is var _t1957 && Truthy(_t1957) ? _t1957 : ((V)(0D))))), "s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_15, V.Undef, ((V)(2D)))), "/>")));
return default;
}, 5, "", true);
lrot_81 = Fn((V _arrowThis1968, int _argc1958, V p_1964, V deg_1965, V T_1966, V b_1967, V[] _rest1959) => {
V c_1969 = default;
c_1969 = Call(P2_48, V.Undef, p_1964);
return Call(at_47, V.Undef, ((V)("rotate")), ((V)(string.Concat(NumStr((-ToNum(deg_1965))), " ", ToStr(c_1969), ";", ToStr(deg_1965), " ", ToStr(c_1969), ";", NumStr((-ToNum(deg_1965))), " ", ToStr(c_1969)))), Call(n4_17, V.Undef, T_1966), Call(n4_17, V.Undef, (b_1967 is var _t1970 && Truthy(_t1970) ? _t1970 : ((V)(0D)))), Call(SPL_15, V.Undef, ((V)(2D))));
return default;
}, 4, "", true);
FLK27_82 = Fn((V _arrowThis1979, int _argc1971, V T_1977, V b_1978, V _a1975, V _a1976, V[] _rest1972) => {
return Call(an_14, V.Undef, ((V)("opacity")), ((V)("1;1;0.3;1;0.55;1;1")), T_1977, b_1978, ((V)(" keyTimes=\"0;0.6;0.62;0.64;0.66;0.69;1\"")));
}, 2, "", true);
tube27_83 = Fn((V _arrowThis1991, int _argc1980, V C_1986, V P_1987, V w_1988, V col_1989, V[] _rest1981) => {
MC[] _mc1994 = _mc;
IC[] _ic1995 = _ic;
V d_1992 = default;
V k_1993 = default;
V hi_1990 = default;
hi_1990 = (_argc1980 > 4 ? _rest1981[0] : V.Undef);
d_1992 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_1987, "map", ref _mc1994[153], P2_48), "join", ref _mc1994[154], ((V)("L")))).End()));
k_1993 = GetC(C_1986, "k", ref _ic1995[261]);
return ((V)(string.Concat("<path d=\"", ToStr(d_1992), "\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_1989, ((V)(0.45)))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(w_1988) * 1.35) * ToNum(k_1993)))))), "\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_1992), "\" stroke=\"", ToStr(col_1989), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_1988) * ToNum(k_1993)))))), "\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_1992), "\" stroke=\"", ToStr((hi_1990 is var _t1996 && Truthy(_t1996) ? _t1996 : ((V)("#fff0b8")))), "\" stroke-opacity=\"0.6\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(w_1988) * 0.3) * ToNum(k_1993)))))), "\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(w_1988)) * 0.28) * ToNum(k_1993)))))), ")\"/>")));
return default;
}, 5, "", true);
front_84 = Fn((V _arrowThis2006, int _argc1997, V C_2003, V x_2004, V z_2005, V _a2002, V[] _rest1998) => {
IC[] _ic2007 = _ic;
return ((((ToNum(x_2004) * ToNum(GetI(GetC(C_2003, "v", ref _ic2007[262]), 0))) + (ToNum(z_2005) * ToNum(GetI(GetC(C_2003, "v", ref _ic2007[263]), 2)))) > 0D) ? V.True : V.False);
}, 3, "", true);
SetC(N_70, "fluor27", Fn((V _arrowThis2015, int _argc2008, V S_2014, V _a2011, V _a2012, V _a2013, V[] _rest2009) => {
IC[] _ic2105 = _ic;
double T_2016 = 0;
double Y_2017 = 0;
double L_2018 = 0;
V D_2019 = default;
T_2016 = 40D;
Y_2017 = 22D;
L_2018 = 28D;
D_2019 = Lit(ref _sh[13], _ln[13], ((V)(64D)), ((V)(14D)), ((V)(1.5)), ((V)("ceil")), Fn((V _arrowThis2026, int _argc2020, V _a2022, V _a2023, V _a2024, V _a2025, V[] _rest2021) => {
return Arr();
}, 0, "build", true));
SetC(D_2019, "fx", Fn((V _arrowThis2034, int _argc2027, V ctx_2033, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
MC[] _mc2052 = _mc;
IC[] _ic2038 = _ic;
V C_2035 = default;
V k_2036 = default;
V s_2037 = default;
C_2035 = Call(cam_71, V.Undef, ctx_2033);
k_2036 = GetC(C_2035, "k", ref _ic2038[264]);
s_2037 = Call(lglow_78, V.Undef, C_2035, Arr(((V)(0D)), ((V)((Y_2017 - 6D))), ((V)(0D))), ((V)(48D)), ((V)(0.5)), Call(FLK27_82, V.Undef, ((V)(7.3)), ((V)(0D))), ((V)("l27c")));
InvokeC(Arr(((V)((-22D))), ((V)(22D))), "forEach", ref _mc2052[157], Fn((V _arrowThis2046, int _argc2039, V x_2045, V _a2042, V _a2043, V _a2044, V[] _rest2040) => {
MC[] _mc2051 = _mc;
V a_2047 = default;
V b_2048 = default;
V d_2049 = default;
V da_2050 = default;
a_2047 = InvokeC(C_2035, "p", ref _mc2051[155], x_2045, ((V)((T_2016 - 0.6))), ((V)(0D)));
b_2048 = InvokeC(C_2035, "p", ref _mc2051[156], x_2045, ((V)((Y_2017 + 3D))), ((V)(0D)));
d_2049 = ((V)(string.Concat("M", ToStr(Call(P2_48, V.Undef, a_2047)), "L", ToStr(Call(P2_48, V.Undef, b_2048)))));
da_2050 = ((V)(string.Concat(ToStr(Call(f1_16, V.Undef, ((V)((1.2 * ToNum(k_2036)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_2036)))))))));
s_2037 = ((V)(JsStrBuf.Begin().V(s_2037).V(Call(lsph_76, V.Undef, C_2035, Arr(x_2045, ((V)((T_2016 - 0.6))), ((V)(0D))), ((V)(0.7)), ((V)("#8a867e")))).S(string.Concat("<path d=\"", ToStr(d_2049), "\" stroke=\"#4e4a44\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_2036)))))), "\" stroke-dasharray=\"", ToStr(da_2050), "\"/><path d=\"", ToStr(d_2049), "\" stroke=\"#c4beb2\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2036)))))), "\" stroke-dasharray=\"", ToStr(da_2050), "\"/>")).End()));
return default;
}, 1, "", true));
{
V a_2053 = default;
V m_2054 = default;
V b_2055 = default;
a_2053 = InvokeC(C_2035, "p", ref _mc2052[158], ((V)((L_2018 - 2D))), ((V)((Y_2017 + 3D))), ((V)((-1.5))));
m_2054 = InvokeC(C_2035, "p", ref _mc2052[159], ((V)((L_2018 + 7D))), ((V)((Y_2017 + 2D))), ((V)((-2D))));
b_2055 = InvokeC(C_2035, "p", ref _mc2052[160], ((V)((L_2018 + 3D))), ((V)(T_2016)), ((V)((-2D))));
s_2037 = ((V)(JsStrBuf.Begin().V(s_2037).S(string.Concat("<path d=\"M", ToStr(Call(P2_48, V.Undef, a_2053)), "Q", ToStr(Call(P2_48, V.Undef, m_2054)), " ", ToStr(Call(P2_48, V.Undef, b_2055)), "\" stroke=\"#8a867c\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.75 * ToNum(k_2036)))))), "\" fill=\"none\"/><path d=\"M", ToStr(Call(P2_48, V.Undef, a_2053)), "Q", ToStr(Call(P2_48, V.Undef, m_2054)), " ", ToStr(Call(P2_48, V.Undef, b_2055)), "\" stroke=\"#d8d3c6\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2036)))))), "\" fill=\"none\"/>")).End()));
}
s_2037 = Add(s_2037, Call(lbox_74, V.Undef, C_2035, Lit(ref _sh[14], _ln[14], Arr(((V)(0D)), ((V)(Y_2017)), ((V)(0D))), ((V)((2D * L_2018))), ((V)(3D)), ((V)(5.4)), ((V)("#e2dfd4")), ((V)(0.6)))));
s_2037 = Add(s_2037, InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis2063, int _argc2056, V i_2062, V _a2059, V _a2060, V _a2061, V[] _rest2057) => {
MC[] _mc2065 = _mc;
V p_2064 = default;
p_2064 = InvokeC(C_2035, "p", ref _mc2065[161], ((V)(((((-L_2018) + 3D) + (ToNum(i_2062) * 4D)) + (ToNum(i_2062) % 3D)))), ((V)((Y_2017 + 3D))), ((V)(((NumTruthy((ToNum(i_2062) % 2D)) ? 1D : (-1D)) * 1.2))));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2064, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2064, 1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_2036)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_2036)))))), "\" fill=\"#8a7a5a\" opacity=\"0.3\"/>")));
return default;
}, 1, "", true)), "join", ref _mc2052[162], ((V)(""))));
InvokeC(Arr(((V)(((-L_2018) + 0.8))), ((V)((L_2018 - 0.8)))), "forEach", ref _mc2052[163], Fn((V _arrowThis2073, int _argc2066, V x_2072, V _a2069, V _a2070, V _a2071, V[] _rest2067) => {
return (s_2037 = Add(s_2037, Call(lbox_74, V.Undef, C_2035, Lit(ref _sh[15], _ln[15], Arr(x_2072, ((V)((Y_2017 - 2.4))), ((V)(0D))), ((V)(1.6)), ((V)(2.4)), ((V)(4.8)), ((V)("#d6d2c4"))))));
}, 1, "", true));
InvokeC(Arr(((V)((-1.25))), ((V)(1.25))), "forEach", ref _mc2052[166], Fn((V _arrowThis2082, int _argc2074, V z_2080, V i_2081, V _a2078, V _a2079, V[] _rest2075) => {
MC[] _mc2087 = _mc;
V a_2083 = default;
V b_2084 = default;
V e_2085 = default;
V ln_2086 = default;
a_2083 = Arr(((V)(((-L_2018) + 1.6))), ((V)((Y_2017 - 1.5))), z_2080);
b_2084 = Arr(((V)((L_2018 - 1.6))), ((V)((Y_2017 - 1.5))), z_2080);
e_2085 = Arr(((V)((L_2018 - 4.6))), ((V)((Y_2017 - 1.5))), z_2080);
s_2037 = Add(s_2037, Add(Add(Call(lcyl_75, V.Undef, C_2035, a_2083, b_2084, ((V)(1.05)), ((V)("#eef4f6")), Lit(ref _sh[16], _ln[16], ((V)(0.3)))), Call(lcyl_75, V.Undef, C_2035, a_2083, Arr(Add(GetI(a_2083, 0), ((V)(1.6))), GetI(a_2083, 1), z_2080), ((V)(1.1)), ((V)("#9aa0a2")), Lit(ref _sh[17], _ln[17], ((V)(0.3))))), Call(lcyl_75, V.Undef, C_2035, Arr(((V)((ToNum(GetI(b_2084, 0)) - 1.6))), GetI(b_2084, 1), z_2080), b_2084, ((V)(1.1)), ((V)("#9aa0a2")), Lit(ref _sh[18], _ln[18], ((V)(0.3))))));
if (Truthy(i_2081)) {
s_2037 = Add(s_2037, Add(Call(lcyl_75, V.Undef, C_2035, e_2085, Arr(((V)((ToNum(GetI(b_2084, 0)) - 1.6))), GetI(b_2084, 1), z_2080), ((V)(1.07)), ((V)("#5c544a")), Lit(ref _sh[19], _ln[19], ((V)(0D)), ((V)(0.7)))), Call(lcyl_75, V.Undef, C_2035, Arr(Add(GetI(a_2083, 0), ((V)(1.6))), GetI(a_2083, 1), z_2080), Arr(Add(GetI(a_2083, 0), ((V)(3D))), GetI(a_2083, 1), z_2080), ((V)(1.07)), ((V)("#8a8274")), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)(0.5))))));
}
ln_2086 = ((V)(string.Concat("M", ToStr(Call(P2_48, V.Undef, InvokeC(C_2035, "P", ref _mc2087[164], Arr(Add(GetI(a_2083, 0), ((V)(2.4))), GetI(a_2083, 1), z_2080)))), "L", ToStr(Call(P2_48, V.Undef, InvokeC(C_2035, "P", ref _mc2087[165], Arr(((V)((ToNum((Truthy(i_2081) ? GetI(e_2085, 0) : GetI(b_2084, 0))) - 0.8))), GetI(b_2084, 1), z_2080)))))));
s_2037 = ((V)(JsStrBuf.Begin().V(s_2037).S(string.Concat("<g>", ToStr((Truthy(i_2081) ? Call(FLK27_82, V.Undef, ((V)(4.1)), ((V)((-1D)))) : ((V)("")))), "<path d=\"", ToStr(ln_2086), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(k_2036)))))), "\" stroke-linecap=\"round\" opacity=\"0.85\" filter=\"url(#l27b1)\"/><path d=\"", ToStr(ln_2086), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_2036)))))), "\" stroke-linecap=\"round\"/></g>")).End()));
return default;
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-9D))), ((V)((-1.25)))), Arr(((V)(14D)), ((V)(1.25)))), "forEach", ref _mc2052[168], Fn((V _arrowThis2099, int _argc2088, V _a2090, V _a2091, V _a2092, V _a2093, V[] _rest2089) => {
MC[] _mc2101 = _mc;
V p_2100 = default;
V x_2096 = default;
V z_2098 = default;
{ V _t2094 = ListOf(_a2090);
{ V _t2095 = GetIdx(_t2094, 0D);
x_2096 = _t2095; }
{ V _t2097 = GetIdx(_t2094, 1D);
z_2098 = _t2097; }
}
p_2100 = InvokeC(C_2035, "p", ref _mc2101[167], x_2096, ((V)((Y_2017 - 2.2))), z_2098);
s_2037 = ((V)(JsStrBuf.Begin().V(s_2037).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2100, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2100, 1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_2036)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2036)))))), "\" fill=\"#3a3026\" opacity=\"0.7\"/>")).End()));
return default;
}, 1, "", true));
{
V q_2102 = default;
V p_2103 = default;
V b_2104 = default;
q_2102 = Arr(((V)(5D)), ((V)((Y_2017 - 0.2))), ((V)(2.7)));
p_2103 = InvokeC(C_2035, "P", ref _mc2052[169], q_2102);
b_2104 = InvokeC(C_2035, "p", ref _mc2052[170], ((V)(5D)), ((V)((Y_2017 - 9D))), ((V)(2.7)));
s_2037 = ((V)(JsStrBuf.Begin().V(s_2037).S(string.Concat("<g>", ToStr(Call(lrot_81, V.Undef, p_2103, ((V)(6D)), ((V)(2.8)), ((V)((-0.4))))), "<path d=\"M", ToStr(Call(P2_48, V.Undef, p_2103)), "L", ToStr(Call(P2_48, V.Undef, b_2104)), "\" stroke=\"#8e8a80\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2036)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2036)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_2036)))))), "\" stroke-linecap=\"round\"/>", ToStr(Call(lsph_76, V.Undef, C_2035, Arr(((V)(5D)), ((V)((Y_2017 - 9.6))), ((V)(2.7))), ((V)(0.6)), ((V)("#b8b2a6")))), "</g>")).End()));
}
return Lit(ref _sh[21], _ln[21], DEF27_77, s_2037, InvokeC(C_2035, "bb", ref _mc2052[171], ((V)(5D))));
return default;
}, 1, "", true), ref _ic2105[265]);
return D_2019;
return default;
}, 1, "", true), ref _ic1450[266]);
SetC(N_70, "barn27", Fn((V _arrowThis2113, int _argc2106, V S_2112, V _a2109, V _a2110, V _a2111, V[] _rest2107) => {
IC[] _ic2238 = _ic;
double T_2114 = 0;
V GR_2115 = default;
V D_2116 = default;
V prof_2117 = default;
V rr_2118 = default;
T_2114 = 56D;
GR_2115 = ((V)("#2f5f4c"));
D_2116 = Lit(ref _sh[22], _ln[22], ((V)(36D)), ((V)(36D)), ((V)(1.6)), ((V)("ceil")), Fn((V _arrowThis2125, int _argc2119, V _a2121, V _a2122, V _a2123, V _a2124, V[] _rest2120) => {
return Arr();
}, 0, "build", true));
prof_2117 = Arr(Arr(((V)((T_2114 - 20D))), ((V)(2.6))), Arr(((V)((T_2114 - 21.6))), ((V)(4.8))), Arr(((V)((T_2114 - 24D))), ((V)(9D))), Arr(((V)((T_2114 - 27.5))), ((V)(13.2))), Arr(((V)((T_2114 - 30D))), ((V)(15.6))), Arr(((V)((T_2114 - 31D))), ((V)(16.2))));
rr_2118 = Fn((V _arrowThis2133, int _argc2126, V y_2132, V _a2129, V _a2130, V _a2131, V[] _rest2127) => {
{
double i_2134 = 0;
i_2134 = 1D;
while (true) {
if (!(Lt(((V)(i_2134)), GetLen(prof_2117)))) break;
V ya_2136 = default;
V ra_2137 = default;
V yb_2138 = default;
V rb_2139 = default;
{ V _t2140 = GetIdx(prof_2117, (i_2134 - 1D));
{ V _t2141 = ListOf(_t2140);
{ V _t2142 = GetIdx(_t2141, 0D);
ya_2136 = _t2142; }
{ V _t2143 = GetIdx(_t2141, 1D);
ra_2137 = _t2143; }
} }
{ V _t2144 = GetIdx(prof_2117, i_2134);
{ V _t2145 = ListOf(_t2144);
{ V _t2146 = GetIdx(_t2145, 0D);
yb_2138 = _t2146; }
{ V _t2147 = GetIdx(_t2145, 1D);
rb_2139 = _t2147; }
} }
if (Ge(y_2132, yb_2138)) {
return Add(ra_2137, ((V)((((ToNum(rb_2139) - ToNum(ra_2137)) * (ToNum(ya_2136) - ToNum(y_2132))) / (ToNum(ya_2136) - ToNum(yb_2138))))));
}
i_2134++;
}
}
return ((V)(16.2));
return default;
}, 1, "", true);
SetC(D_2116, "fx", Fn((V _arrowThis2155, int _argc2148, V ctx_2154, V _a2151, V _a2152, V _a2153, V[] _rest2149) => {
MC[] _mc2165 = _mc;
IC[] _ic2161 = _ic;
V C_2156 = default;
V k_2157 = default;
V R_2158 = default;
V sh_2159 = default;
V rim_2160 = default;
C_2156 = Call(cam_71, V.Undef, ctx_2154);
k_2157 = GetC(C_2156, "k", ref _ic2161[267]);
R_2158 = Call(rng_13, V.Undef, ((V)("barn27")));
sh_2159 = Call(lglow_78, V.Undef, C_2156, Arr(((V)(0D)), ((V)((T_2114 - 36D))), ((V)(0D))), ((V)(30D)), ((V)(0.7)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.6;0.85;0.6")), ((V)(5D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D)))));
{
V a_2162 = default;
V b_2163 = default;
V d_2164 = default;
a_2162 = InvokeC(C_2156, "p", ref _mc2165[172], ((V)(0D)), ((V)((T_2114 - 1.4))), ((V)(0D)));
b_2163 = InvokeC(C_2156, "p", ref _mc2165[173], ((V)(0D)), ((V)((T_2114 - 17D))), ((V)(0D)));
d_2164 = ((V)(string.Concat("M", ToStr(Call(P2_48, V.Undef, a_2162)), "L", ToStr(Call(P2_48, V.Undef, b_2163)))));
sh_2159 = ((V)(JsStrBuf.Begin().V(sh_2159).S(string.Concat("<path d=\"", ToStr(d_2164), "\" stroke=\"#3a2a1e\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_2157)))))), "\"/><path d=\"", ToStr(d_2164), "\" stroke=\"#c9b08a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.75 * ToNum(k_2157)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2157)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2157)))))), "\"/>")).End()));
}
sh_2159 = Add(sh_2159, Add(Call(lcyl_75, V.Undef, C_2156, Arr(((V)(0D)), ((V)((T_2114 - 17D))), ((V)(0D))), Arr(((V)(0D)), ((V)((T_2114 - 20.4))), ((V)(0D))), ((V)(2.2)), ((V)("#9a9c98")), Lit(ref _sh[23], _ln[23], ((V)("metal")), ((V)(0.4)))), Call(lcyl_75, V.Undef, C_2156, Arr(((V)(0D)), ((V)((T_2114 - 19.6))), ((V)(0D))), Arr(((V)(0D)), ((V)((T_2114 - 20.6))), ((V)(0D))), ((V)(3D)), ((V)("#8a8c88")), Lit(ref _sh[24], _ln[24], ((V)("metal")), ((V)(0.4))))));
{
double i_2166 = 0;
i_2166 = 1D;
while (true) {
if (!(Lt(((V)(i_2166)), GetLen(prof_2117)))) break;
sh_2159 = Add(sh_2159, Call(lcyl_75, V.Undef, C_2156, Arr(((V)(0D)), GetI(GetIdx(prof_2117, (i_2166 - 1D)), 0), ((V)(0D))), Arr(((V)(0D)), GetI(GetIdx(prof_2117, i_2166), 0), ((V)(0D))), GetI(GetIdx(prof_2117, (i_2166 - 1D)), 1), GR_2115, Lit(ref _sh[25], _ln[25], GetI(GetIdx(prof_2117, i_2166), 1), ((V)(0D)), ((V)("gloss")))));
i_2166++;
}
}
{
V H2_2168 = default;
H2_2168 = Arr();
InvokeC(prof_2117, "forEach", ref _mc2165[176], Fn((V _arrowThis2180, int _argc2169, V _a2171, V _a2172, V _a2173, V _a2174, V[] _rest2170) => {
MC[] _mc2182 = _mc;
IC[] _ic2181 = _ic;
V y_2177 = default;
V r_2179 = default;
{ V _t2175 = ListOf(_a2171);
{ V _t2176 = GetIdx(_t2175, 0D);
y_2177 = _t2176; }
{ V _t2178 = GetIdx(_t2175, 1D);
r_2179 = _t2178; }
}
PushC(H2_2168, ref _mc2182[175], InvokeC(C_2156, "p", ref _mc2182[174], ((V)((ToNum(r_2179) * FdLibm.Sin((ToNum(GetC(C_2156, "thV", ref _ic2181[268])) - (PI_11 / 2D)))))), y_2177, ((V)((ToNum(r_2179) * FdLibm.Cos((ToNum(GetC(C_2156, "thV", ref _ic2181[269])) - (PI_11 / 2D))))))));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(prof_2117, "slice", ref _mc2165[179]), "reverse", ref _mc2165[180]), "forEach", ref _mc2165[181], Fn((V _arrowThis2194, int _argc2183, V _a2185, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
MC[] _mc2196 = _mc;
IC[] _ic2195 = _ic;
V y_2191 = default;
V r_2193 = default;
{ V _t2189 = ListOf(_a2185);
{ V _t2190 = GetIdx(_t2189, 0D);
y_2191 = _t2190; }
{ V _t2192 = GetIdx(_t2189, 1D);
r_2193 = _t2192; }
}
return PushC(H2_2168, ref _mc2196[178], InvokeC(C_2156, "p", ref _mc2196[177], ((V)((ToNum(r_2193) * FdLibm.Sin(ToNum(Add(GetC(C_2156, "thV", ref _ic2195[270]), ((V)((PI_11 / 2D))))))))), y_2191, ((V)((ToNum(r_2193) * FdLibm.Cos(ToNum(Add(GetC(C_2156, "thV", ref _ic2195[271]), ((V)((PI_11 / 2D)))))))))));
}, 1, "", true));
sh_2159 = ((V)(JsStrBuf.Begin().V(sh_2159).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(H2_2168, "map", ref _mc2165[182], P2_48), "join", ref _mc2165[183], ((V)("L")))), "Z\" fill=\"none\" stroke=\"#16302a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_2157)))))), "\" stroke-linejoin=\"round\"/>")).End()));
}
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis2204, int _argc2197, V i_2203, V _a2200, V _a2201, V _a2202, V[] _rest2198) => {
MC[] _mc2211 = _mc;
IC[] _ic2210 = _ic;
V a_2205 = default;
double y_2206 = 0;
V r0_2207 = default;
V p_2208 = default;
double w_2209 = 0;
a_2205 = Add(GetC(C_2156, "thV", ref _ic2210[272]), ((V)(((ToNum(Call(R_2158, V.Undef)) - 0.5) * 2.4))));
y_2206 = (LtN(i_2203, 5D) ? ((T_2114 - 30.2) + (ToNum(Call(R_2158, V.Undef)) * 1.2)) : ((T_2114 - 22D) - (ToNum(Call(R_2158, V.Undef)) * 5D)));
r0_2207 = Add(Call(rr_2118, V.Undef, ((V)(y_2206))), ((V)(0.08)));
p_2208 = InvokeC(C_2156, "p", ref _mc2211[184], ((V)((ToNum(r0_2207) * FdLibm.Sin(ToNum(a_2205))))), ((V)(y_2206)), ((V)((ToNum(r0_2207) * FdLibm.Cos(ToNum(a_2205))))));
w_2209 = (((0.45 + (ToNum(Call(R_2158, V.Undef)) * 0.6)) * ToNum(k_2157)) * FdLibm.Cos((ToNum(a_2205) - ToNum(GetC(C_2156, "thV", ref _ic2210[273])))));
sh_2159 = ((V)(JsStrBuf.Begin().V(sh_2159).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2208, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2208, 1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((w_2209 + (0.25 * ToNum(k_2157))))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(k_2157)))))), "\" fill=\"#9fb8aa\" opacity=\"0.5\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2208, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2208, 1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(w_2209)))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.38 * ToNum(k_2157)))))), "\" fill=\"#1a1c1a\"/>")).End()));
return default;
}, 1, "", true));
{
V P_2212 = default;
P_2212 = Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2220, int _argc2213, V i_2219, V _a2216, V _a2217, V _a2218, V[] _rest2214) => {
MC[] _mc2223 = _mc;
IC[] _ic2222 = _ic;
double y_2221 = 0;
y_2221 = ((T_2114 - 20.6) - (ToNum(i_2219) * 1.2));
return InvokeC(C_2156, "p", ref _mc2223[185], ((V)((ToNum(Call(rr_2118, V.Undef, ((V)(y_2221)))) * FdLibm.Sin((ToNum(GetC(C_2156, "thV", ref _ic2222[274])) - 0.55))))), ((V)(y_2221)), ((V)((ToNum(Call(rr_2118, V.Undef, ((V)(y_2221)))) * FdLibm.Cos((ToNum(GetC(C_2156, "thV", ref _ic2222[275])) - 0.55))))));
return default;
}, 1, "", true));
sh_2159 = ((V)(JsStrBuf.Begin().V(sh_2159).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_2212, "map", ref _mc2165[186], P2_48), "join", ref _mc2165[187], ((V)("L")))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(k_2157)))))), "\" fill=\"none\" opacity=\"0.5\" stroke-linecap=\"round\"/>")).End()));
}
rim_2160 = Fn((V _arrowThis2234, int _argc2224, V y_2230, V r0_2231, V w_2232, V col_2233, V[] _rest2225) => {
MC[] _mc2237 = _mc;
IC[] _ic2236 = _ic;
V P_2235 = default;
P_2235 = Call(lring_79, V.Undef, C_2156, y_2230, r0_2231, ((V)(((ToNum(GetC(C_2156, "thV", ref _ic2236[276])) - (PI_11 / 2D)) - 0.15))), Add(Add(GetC(C_2156, "thV", ref _ic2236[277]), ((V)((PI_11 / 2D)))), ((V)(0.15))), ((V)(26D)));
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_2235, "map", ref _mc2237[188], P2_48), "join", ref _mc2237[189], ((V)("L")))), "\" stroke=\"", ToStr(col_2233), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_2232) * ToNum(k_2157)))))), "\" fill=\"none\" stroke-linecap=\"round\"/>")));
return default;
}, 4, "", true);
sh_2159 = Add(sh_2159, Add(Add(Call(rim_2160, V.Undef, ((V)((T_2114 - 31.1))), ((V)(16.3)), ((V)(1.9)), ((V)("#cfcabe"))), Call(rim_2160, V.Undef, ((V)((T_2114 - 31D))), ((V)(16.3)), ((V)(1.4)), ((V)("#f1eee6")))), Call(rim_2160, V.Undef, ((V)((T_2114 - 30.7))), ((V)(16.4)), ((V)(0.45)), ((V)("#ffffff")))));
sh_2159 = ((V)(JsStrBuf.Begin().V(sh_2159).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetI(InvokeC(C_2156, "p", ref _mc2165[190], ((V)(0D)), ((V)((T_2114 - 32.2))), ((V)(0D))), 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(InvokeC(C_2156, "p", ref _mc2165[191], ((V)(0D)), ((V)((T_2114 - 32.2))), ((V)(0D))), 1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((11D * ToNum(k_2157)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * ToNum(k_2157)))))), "\" fill=\"#fff2c8\" opacity=\"0.55\" filter=\"url(#l27b1)\"/>")).End()));
return Lit(ref _sh[27], _ln[27], DEF27_77, ((V)(JsStrBuf.Begin().V(Call(lcyl_75, V.Undef, C_2156, Arr(((V)(0D)), ((V)((T_2114 - 1.4))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_2114)), ((V)(0D))), ((V)(3.6)), ((V)("#9a9c98")), Lit(ref _sh[26], _ln[26], ((V)("metal"))))).S(string.Concat("<g>", ToStr(Call(lswing_80, V.Undef, C_2156, Arr(((V)(0D)), ((V)((T_2114 - 1.4))), ((V)(0D))), ((V)(1.8)), ((V)(6D)))), ToStr(sh_2159), "</g>")).End())), InvokeC(C_2156, "bb", ref _mc2165[192], ((V)(5D))));
return default;
}, 1, "", true), ref _ic2238[278]);
return D_2116;
return default;
}, 1, "", true), ref _ic1450[279]);
SetC(N_70, "globe27", Fn((V _arrowThis2246, int _argc2239, V S_2245, V _a2242, V _a2243, V _a2244, V[] _rest2240) => {
IC[] _ic2316 = _ic;
double T_2247 = 0;
V GD_2248 = default;
V XS_2249 = default;
double YC_2250 = 0;
double RG_2251 = 0;
V D_2252 = default;
T_2247 = 50D;
GD_2248 = ((V)("#c9a04a"));
XS_2249 = Arr(((V)((-20D))), ((V)(0D)), ((V)(20D)));
YC_2250 = 22D;
RG_2251 = 7.2;
D_2252 = Lit(ref _sh[28], _ln[28], ((V)(62D)), ((V)(20D)), ((V)(1.5)), ((V)("ceil")), Fn((V _arrowThis2259, int _argc2253, V _a2255, V _a2256, V _a2257, V _a2258, V[] _rest2254) => {
return Arr();
}, 0, "build", true));
SetC(D_2252, "fx", Fn((V _arrowThis2267, int _argc2260, V ctx_2266, V _a2263, V _a2264, V _a2265, V[] _rest2261) => {
MC[] _mc2315 = _mc;
IC[] _ic2273 = _ic;
V C_2268 = default;
V k_2269 = default;
V v_2270 = default;
V s_2271 = default;
V L_2272 = default;
C_2268 = Call(cam_71, V.Undef, ctx_2266);
k_2269 = GetC(C_2268, "k", ref _ic2273[280]);
v_2270 = GetC(C_2268, "v", ref _ic2273[281]);
s_2271 = Call(lbox_74, V.Undef, C_2268, Lit(ref _sh[29], _ln[29], Arr(((V)(0D)), ((V)((T_2247 - 1.6))), ((V)(0D))), ((V)(50D)), ((V)(1.6)), ((V)(5D)), GD_2248, ((V)(1.2)), ((V)(0.2))));
L_2272 = InvokeC(XS_2249, "map", ref _mc2315[199], Fn((V _arrowThis2282, int _argc2274, V x_2280, V i_2281, V _a2278, V _a2279, V[] _rest2275) => {
MC[] _mc2293 = _mc;
V top_2283 = default;
V cap_2284 = default;
V c_2285 = default;
double Rr_2286 = 0;
JsStrBuf g_2287 = null;
JsStrBuf rb_2288 = null;
JsStrBuf rf_2289 = null;
V bq_2290 = default;
V b_2291 = default;
V fl_2292 = default;
top_2283 = Arr(x_2280, ((V)((T_2247 - 1.6))), ((V)(0D)));
cap_2284 = Arr(x_2280, ((V)(((YC_2250 + RG_2251) + 2.2))), ((V)(0D)));
c_2285 = InvokeC(C_2268, "P", ref _mc2293[193], Arr(x_2280, ((V)(YC_2250)), ((V)(0D))));
Rr_2286 = (RG_2251 * ToNum(k_2269));
g_2287 = JsStrBuf.Local(JsStrBuf.Begin().V(Call(lglow_78, V.Undef, C_2268, Arr(x_2280, ((V)((YC_2250 - 2D))), ((V)(0D))), ((V)(20D)), ((V)(0.55)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;0.75;0.45")), Add(((V)(4D)), i_2281), ((V)((-ToNum(i_2281)))), Call(SPL_15, V.Undef, ((V)(2D)))))).S(string.Concat("<path d=\"M", ToStr(Call(P2_48, V.Undef, InvokeC(C_2268, "P", ref _mc2293[194], top_2283))), "L", ToStr(Call(P2_48, V.Undef, InvokeC(C_2268, "P", ref _mc2293[195], cap_2284))), "\" stroke=\"#1e1a16\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2269)))))), "\"/>")).End());
rb_2288 = new JsStrBuf("");
rf_2289 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis2301, int _argc2294, V j_2300, V _a2297, V _a2298, V _a2299, V[] _rest2295) => {
MC[] _mc2314 = _mc;
double a_2302 = 0;
V d_2303 = default;
a_2302 = (((ToNum(j_2300) / 18D) * 2D) * PI_11);
d_2303 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(13D)), Fn((V _arrowThis2311, int _argc2304, V m_2310, V _a2307, V _a2308, V _a2309, V[] _rest2305) => {
MC[] _mc2313 = _mc;
double lat_2312 = 0;
lat_2312 = ((-1.25) + ((2.5 * ToNum(m_2310)) / 12D));
return Call(P2_48, V.Undef, InvokeC(C_2268, "P", ref _mc2313[196], Arr(Add(x_2280, ((V)(((RG_2251 * FdLibm.Cos(lat_2312)) * FdLibm.Sin(a_2302))))), ((V)((YC_2250 + (RG_2251 * FdLibm.Sin(lat_2312))))), ((V)(((RG_2251 * FdLibm.Cos(lat_2312)) * FdLibm.Cos(a_2302)))))));
return default;
}, 1, "", true)), "join", ref _mc2314[197], ((V)("L")))).End()));
if (Truthy(Call(front_84, V.Undef, C_2268, ((V)(FdLibm.Sin(a_2302))), ((V)(FdLibm.Cos(a_2302)))))) {
rf_2289.V(d_2303);
} else {
rb_2288.V(d_2303);
}
return default;
}, 1, "", true));
g_2287.S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetI(c_2285, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(c_2285, 1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(Rr_2286)))), "\" fill=\"#eef6f3\" opacity=\"0.16\"/><path d=\"", rb_2288.Str, "\" stroke=\"#b8c8c2\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_2269)))))), "\" fill=\"none\" opacity=\"0.45\"/>"));
bq_2290 = Arr(x_2280, ((V)((YC_2250 + 0.6))), ((V)(0D)));
b_2291 = InvokeC(C_2268, "P", ref _mc2293[198], bq_2290);
fl_2292 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(b_2291, 0)) - (1.2 * ToNum(k_2269))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetI(b_2291, 1), ((V)((0.5 * ToNum(k_2269))))))), "L", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(b_2291, 0)) - (0.6 * ToNum(k_2269))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(b_2291, 1)) - (0.8 * ToNum(k_2269))))))), "L", ToStr(Call(f1_16, V.Undef, GetI(b_2291, 0))), " ", ToStr(Call(f1_16, V.Undef, Add(GetI(b_2291, 1), ((V)((0.5 * ToNum(k_2269))))))), "L", ToStr(Call(f1_16, V.Undef, Add(GetI(b_2291, 0), ((V)((0.6 * ToNum(k_2269))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(b_2291, 1)) - (0.8 * ToNum(k_2269))))))), "L", ToStr(Call(f1_16, V.Undef, Add(GetI(b_2291, 0), ((V)((1.2 * ToNum(k_2269))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetI(b_2291, 1), ((V)((0.5 * ToNum(k_2269))))))))));
g_2287.V(Add(Call(lcyl_75, V.Undef, C_2268, Arr(x_2280, ((V)((YC_2250 + 5.2))), ((V)(0D))), Arr(x_2280, ((V)((YC_2250 + 3D))), ((V)(0D))), ((V)(0.9)), ((V)("#d9c08a")), Lit(ref _sh[30], _ln[30], ((V)(0.6)), ((V)(0.2)))), Call(lsph_76, V.Undef, C_2268, bq_2290, ((V)(2.6)), ((V)("#f6d590")), Lit(ref _sh[31], _ln[31], ((V)(0.5)))))).S(string.Concat("<g>", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.85;1;0.85")), ((V)((2.2 + (ToNum(i_2281) * 0.4)))), ((V)(((-ToNum(i_2281)) * 0.5))), Call(SPL_15, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(fl_2292), "\" stroke=\"#ff9a2a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_2269)))))), "\" fill=\"none\" opacity=\"0.7\" filter=\"url(#l27b1)\"/><path d=\"", ToStr(fl_2292), "\" stroke=\"#ffe08a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_2269)))))), "\" fill=\"none\" stroke-linejoin=\"round\"/></g>"));
g_2287.S(string.Concat("<path d=\"", rf_2289.Str, "\" stroke=\"#8ea29b\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(k_2269)))))), "\" fill=\"none\" opacity=\"0.35\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((0.2 * ToNum(k_2269)))))), " 0)\"/><path d=\"", rf_2289.Str, "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2269)))))), "\" fill=\"none\" opacity=\"0.6\"/>")).S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetI(c_2285, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(c_2285, 1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(Rr_2286)))), "\" fill=\"none\" stroke=\"#9fb2ac\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2269)))))), "\" opacity=\"0.8\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(c_2285, 0)) - (Rr_2286 * 0.78)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(c_2285, 1)) - (Rr_2286 * 0.2)))))), "A", ToStr(Call(f1_16, V.Undef, ((V)((Rr_2286 * 0.82))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((Rr_2286 * 0.82))))), " 0 0 1 ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(c_2285, 0)) - (Rr_2286 * 0.1)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(c_2285, 1)) - (Rr_2286 * 0.8)))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_2269)))))), "\" fill=\"none\" opacity=\"0.7\" stroke-linecap=\"round\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(GetI(c_2285, 0), ((V)((Rr_2286 * 0.35)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(c_2285, 1)) - (Rr_2286 * 0.5)))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_2269)))))), "\" fill=\"#ffffff\" opacity=\"0.85\"/>"));
g_2287.V(Add(Call(lcyl_75, V.Undef, C_2268, Arr(x_2280, ((V)((YC_2250 + (RG_2251 * 0.93)))), ((V)(0D))), Arr(x_2280, ((V)(((YC_2250 + RG_2251) + 0.2))), ((V)(0D))), ((V)(2.4)), ((V)("#e8f0ec")), Lit(ref _sh[32], _ln[32], ((V)(0.5)), ((V)(0.3)))), Call(lcyl_75, V.Undef, C_2268, Arr(x_2280, ((V)(((YC_2250 + RG_2251) + 2.4))), ((V)(0D))), Arr(x_2280, ((V)(((YC_2250 + RG_2251) - 0.2))), ((V)(0D))), ((V)(1.7)), GD_2248, Lit(ref _sh[33], _ln[33], ((V)("metal")), ((V)(0.4))))));
return Lit(ref _sh[34], _ln[34], Arr(x_2280, ((V)(YC_2250)), ((V)(0D))), ((V)(string.Concat("<g>", ToStr(Call(lswing_80, V.Undef, C_2268, top_2283, ((V)(1.4)), ((V)((5.5 + (ToNum(i_2281) * 0.8)))), ((V)(((-ToNum(i_2281)) * 1.3))))), g_2287.Str, "</g>"))));
return default;
}, 2, "", true));
return Lit(ref _sh[35], _ln[35], DEF27_77, Add(s_2271, Call(zsort_73, V.Undef, C_2268, L_2272)), InvokeC(C_2268, "bb", ref _mc2315[200], ((V)(5D))));
return default;
}, 1, "", true), ref _ic2316[282]);
return D_2252;
return default;
}, 1, "", true), ref _ic1450[283]);
SetC(N_70, "alab27", Fn((V _arrowThis2324, int _argc2317, V S_2323, V _a2320, V _a2321, V _a2322, V[] _rest2318) => {
IC[] _ic2434 = _ic;
double T_2325 = 0;
double YB_2326 = 0;
double L_2327 = 0;
V GD_2328 = default;
V XS_2329 = default;
V D_2330 = default;
T_2325 = 54D;
YB_2326 = 30D;
L_2327 = 30D;
GD_2328 = ((V)("#c9a04a"));
XS_2329 = Arr(((V)((-24D))), ((V)((-12D))), ((V)(0D)), ((V)(12D)), ((V)(24D)));
D_2330 = Lit(ref _sh[36], _ln[36], ((V)(70D)), ((V)(22D)), ((V)(1.5)), ((V)("ceil")), Fn((V _arrowThis2337, int _argc2331, V _a2333, V _a2334, V _a2335, V _a2336, V[] _rest2332) => {
return Arr();
}, 0, "build", true));
SetC(D_2330, "fx", Fn((V _arrowThis2345, int _argc2338, V ctx_2344, V _a2341, V _a2342, V _a2343, V[] _rest2339) => {
MC[] _mc2360 = _mc;
IC[] _ic2351 = _ic;
V C_2346 = default;
V k_2347 = default;
V R_2348 = default;
V s_2349 = default;
V Ls_2350 = default;
C_2346 = Call(cam_71, V.Undef, ctx_2344);
k_2347 = GetC(C_2346, "k", ref _ic2351[284]);
R_2348 = Call(rng_13, V.Undef, ((V)("alab27")));
s_2349 = Call(lglow_78, V.Undef, C_2346, Arr(((V)(0D)), ((V)((YB_2326 - 14D))), ((V)(0D))), ((V)(52D)), ((V)(0.5)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.6;0.4")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D)))), ((V)("l27a")));
InvokeC(Arr(((V)(((-L_2327) + 6D))), ((V)((L_2327 - 6D)))), "forEach", ref _mc2360[201], Fn((V _arrowThis2359, int _argc2352, V x_2358, V _a2355, V _a2356, V _a2357, V[] _rest2353) => {
s_2349 = Add(s_2349, Add(Call(lcyl_75, V.Undef, C_2346, Arr(x_2358, ((V)((T_2325 - 1.4))), ((V)(0D))), Arr(x_2358, ((V)(T_2325)), ((V)(0D))), ((V)(3.4)), GD_2328, Lit(ref _sh[37], _ln[37], ((V)("metal")))), Call(lcyl_75, V.Undef, C_2346, Arr(x_2358, ((V)((YB_2326 + 1.8))), ((V)(0D))), Arr(x_2358, ((V)((T_2325 - 1.4))), ((V)(0D))), ((V)(0.45)), GD_2328, Lit(ref _sh[38], _ln[38], ((V)("metal")), ((V)(0.35))))));
return default;
}, 1, "", true));
s_2349 = Add(s_2349, Call(lbox_74, V.Undef, C_2346, Lit(ref _sh[39], _ln[39], Arr(((V)(0D)), ((V)(YB_2326)), ((V)(0D))), ((V)((2D * L_2327))), ((V)(1.8)), ((V)(1.8)), ((V)("#c39a46")), ((V)(0.2)))));
s_2349 = Add(s_2349, InvokeC(Call(rep_18, V.Undef, ((V)(30D)), Fn((V _arrowThis2368, int _argc2361, V i_2367, V _a2364, V _a2365, V _a2366, V[] _rest2362) => {
MC[] _mc2370 = _mc;
V p_2369 = default;
p_2369 = InvokeC(C_2346, "p", ref _mc2370[202], Add(((V)((((-L_2327) + 1D) + (ToNum(i_2367) * 2D)))), Call(R_2348, V.Undef)), ((V)(((YB_2326 + 0.3) + (ToNum(Call(R_2348, V.Undef)) * 1.2)))), ((V)(0.95)));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2369, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2369, 1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2347)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2347)))))), "\" fill=\"", (NumTruthy((ToNum(i_2367) % 2D)) ? "#8a6420" : "#ffe6a0"), "\" opacity=\"0.55\"/>")));
return default;
}, 1, "", true)), "join", ref _mc2360[203], ((V)(""))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2360[205], Fn((V _arrowThis2378, int _argc2371, V sg_2377, V _a2374, V _a2375, V _a2376, V[] _rest2372) => {
MC[] _mc2380 = _mc;
V c_2379 = default;
c_2379 = InvokeC(C_2346, "P", ref _mc2380[204], Arr(((V)((ToNum(sg_2377) * L_2327))), ((V)((YB_2326 + 0.9))), ((V)(0D))));
s_2349 = ((V)(JsStrBuf.Begin().V(s_2349).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, GetI(c_2379, 0))), " ", ToStr(Call(f1_16, V.Undef, GetI(c_2379, 1))), "c", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2377) * 1.6) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2377) * 2.4) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2377) * 1.6) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((2.4 * ToNum(k_2347)))))), "c", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2377)) * 0.8) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2377)) * 1.8) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.1 * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2377)) * 1.4) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.8) * ToNum(k_2347)))))), "\" stroke=\"#6a4612\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(k_2347)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, GetI(c_2379, 0))), " ", ToStr(Call(f1_16, V.Undef, GetI(c_2379, 1))), "c", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2377) * 1.6) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2377) * 2.4) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2377) * 1.6) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((2.4 * ToNum(k_2347)))))), "c", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2377)) * 0.8) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2377)) * 1.8) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.1 * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2377)) * 1.4) * ToNum(k_2347)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.8) * ToNum(k_2347)))))), "\" stroke=\"", ToStr(GD_2328), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.85 * ToNum(k_2347)))))), "\" fill=\"none\" stroke-linecap=\"round\"/>")).End()));
return default;
}, 1, "", true));
{
V a_2381 = default;
V b_2382 = default;
a_2381 = InvokeC(C_2346, "p", ref _mc2360[206], ((V)(((-L_2327) + 2D))), ((V)((YB_2326 + 1.6))), ((V)(0.9)));
b_2382 = InvokeC(C_2346, "p", ref _mc2360[207], ((V)((L_2327 - 2D))), ((V)((YB_2326 + 1.6))), ((V)(0.9)));
s_2349 = ((V)(JsStrBuf.Begin().V(s_2349).S(string.Concat("<ellipse cx=\"0\" cy=\"0\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((2.2 * ToNum(k_2347)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_2347)))))), "\" fill=\"#fff6d0\" opacity=\"0\"><animateMotion path=\"M", ToStr(Call(P2_48, V.Undef, a_2381)), "L", ToStr(Call(P2_48, V.Undef, b_2382)), "\" dur=\"9s\" repeatCount=\"indefinite\" keyPoints=\"0;0;1\" keyTimes=\"0;0.55;1\" calcMode=\"linear\"/><animate attributeName=\"opacity\" values=\"0;0;0.9;0\" keyTimes=\"0;0.55;0.8;1\" dur=\"9s\" repeatCount=\"indefinite\"/></ellipse>")).End()));
}
Ls_2350 = InvokeC(XS_2329, "map", ref _mc2360[217], Fn((V _arrowThis2391, int _argc2383, V x_2389, V i_2390, V _a2387, V _a2388, V[] _rest2384) => {
MC[] _mc2433 = _mc;
IC[] _ic2397 = _ic;
double y0_2392 = 0;
double y1_2393 = 0;
V a0_2394 = default;
V g_2395 = default;
JsStrBuf vn_2396 = null;
y0_2392 = (YB_2326 - 4D);
y1_2393 = (YB_2326 - 12.5);
a0_2394 = GetC(C_2346, "thV", ref _ic2397[285]);
g_2395 = Call(lglow_78, V.Undef, C_2346, Arr(x_2389, ((V)((y1_2393 - 2D))), ((V)(0D))), ((V)(15D)), ((V)(0.6)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;0.85;0.45")), ((V)(6D)), ((V)(((-ToNum(i_2390)) * 1.1))), Call(SPL_15, V.Undef, ((V)(2D)))), ((V)("l27a")));
g_2395 = Add(g_2395, Add(Call(lcyl_75, V.Undef, C_2346, Arr(x_2389, ((V)(YB_2326)), ((V)(0D))), Arr(x_2389, ((V)((y0_2392 + 0.7))), ((V)(0D))), ((V)(0.4)), GD_2328, Lit(ref _sh[40], _ln[40], ((V)("metal")), ((V)(0.3)))), Call(lcyl_75, V.Undef, C_2346, Arr(x_2389, ((V)((y0_2392 + 0.9))), ((V)(0D))), Arr(x_2389, ((V)(y0_2392)), ((V)(0D))), ((V)(2.6)), GD_2328, Lit(ref _sh[41], _ln[41], ((V)("metal")), ((V)(3.6)), ((V)(0.35))))));
g_2395 = Add(g_2395, Call(lcyl_75, V.Undef, C_2346, Arr(x_2389, ((V)(y0_2392)), ((V)(0D))), Arr(x_2389, ((V)(y1_2393)), ((V)(0D))), ((V)(4.4)), ((V)("#f4e8d4")), Lit(ref _sh[42], _ln[42], ((V)(5.6)), ((V)(0.5)), ((V)("#b89e7a")))));
vn_2396 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis2405, int _argc2398, V m_2404, V _a2401, V _a2402, V _a2403, V[] _rest2399) => {
MC[] _mc2422 = _mc;
IC[] _ic2408 = _ic;
V b0_2406 = default;
V d_2407 = default;
b0_2406 = Add(a0_2394, ((V)(((ToNum(Call(R_2348, V.Undef)) - 0.5) * 2.2))));
d_2407 = InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2416, int _argc2409, V q_2415, V _a2412, V _a2413, V _a2414, V[] _rest2410) => {
MC[] _mc2421 = _mc;
double f_2417 = 0;
double y_2418 = 0;
double r0_2419 = 0;
V a_2420 = default;
f_2417 = (ToNum(q_2415) / 8D);
y_2418 = (y0_2392 - ((y0_2392 - y1_2393) * f_2417));
r0_2419 = (4.45 + (1.2 * f_2417));
a_2420 = Add(b0_2406, ((V)((0.45 * FdLibm.Sin(((f_2417 * 4D) + (ToNum(m_2404) * 1.7)))))));
return ((FdLibm.Cos((ToNum(a_2420) - ToNum(a0_2394))) > 0.15) ? InvokeC(C_2346, "p", ref _mc2421[208], Add(x_2389, ((V)((r0_2419 * FdLibm.Sin(ToNum(a_2420)))))), ((V)(y_2418)), ((V)((r0_2419 * FdLibm.Cos(ToNum(a_2420)))))) : V.Null);
return default;
}, 1, "", true)), "filter", ref _mc2422[209], GV("Boolean", ref _ic2408[286]));
if (GtN(GetLen(d_2407), 2D)) {
vn_2396.S("M").V(InvokeC(InvokeC(d_2407, "map", ref _mc2422[210], P2_48), "join", ref _mc2422[211], ((V)("L"))));
}
return default;
}, 1, "", true));
g_2395 = ((V)(JsStrBuf.Begin().V(g_2395).S(string.Concat("<path d=\"", vn_2396.Str, "\" stroke=\"#c8a676\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2347)))))), "\" fill=\"none\" opacity=\"0.6\" stroke-linejoin=\"round\"/><path d=\"", vn_2396.Str, "\" stroke=\"#fffaf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_2347)))))), "\" fill=\"none\" opacity=\"0.25\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2347)))))), " 0)\"/>")).End()));
g_2395 = ((V)(JsStrBuf.Begin().V(g_2395).S(string.Concat("<g>", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.25;0.55;0.25")), ((V)(6D)), ((V)(((-ToNum(i_2390)) * 1.1))), Call(SPL_15, V.Undef, ((V)(2D))))), ToStr(Call(lcyl_75, V.Undef, C_2346, Arr(x_2389, ((V)(y0_2392)), ((V)(0D))), Arr(x_2389, ((V)(y1_2393)), ((V)(0D))), ((V)(4.42)), ((V)("#ffd9a0")), Lit(ref _sh[43], _ln[43], ((V)(5.62)), ((V)(0D)), ((V)(1D))))), "</g>")).End()));
{
V P_2423 = default;
P_2423 = InvokeC(Call(lring_79, V.Undef, C_2346, ((V)(y1_2393)), ((V)(5.7)), ((V)((ToNum(a0_2394) - (PI_11 / 2D)))), Add(a0_2394, ((V)((PI_11 / 2D)))), ((V)(22D))), "map", ref _mc2433[216], FnTup((V _arrowThis2431, int _argc2424, V q_2430, V _a2427, V _a2428, V _a2429, V[] _rest2425) => {
MC[] _mc2432 = _mc;
return new Tup(((V)((ToNum(Add(GetI(q_2430, 0), GetI(InvokeC(C_2346, "p", ref _mc2432[212], x_2389, ((V)(0D)), ((V)(0D))), 0))) - ToNum(GetI(InvokeC(C_2346, "p", ref _mc2432[213], ((V)(0D)), ((V)(0D)), ((V)(0D))), 0))))), ((V)((ToNum(Add(GetI(q_2430, 1), GetI(InvokeC(C_2346, "p", ref _mc2432[214], x_2389, ((V)(0D)), ((V)(0D))), 1))) - ToNum(GetI(InvokeC(C_2346, "p", ref _mc2432[215], ((V)(0D)), ((V)(0D)), ((V)(0D))), 1))))));
}, 1, "", true));
g_2395 = Add(g_2395, Call(tube27_83, V.Undef, C_2346, P_2423, ((V)(0.55)), GD_2328));
}
return Lit(ref _sh[44], _ln[44], Arr(x_2389, ((V)(y0_2392)), ((V)(0D))), g_2395);
return default;
}, 2, "", true));
return Lit(ref _sh[45], _ln[45], DEF27_77, Add(s_2349, Call(zsort_73, V.Undef, C_2346, Ls_2350)), InvokeC(C_2346, "bb", ref _mc2360[218], ((V)(5D))));
return default;
}, 1, "", true), ref _ic2434[287]);
return D_2330;
return default;
}, 1, "", true), ref _ic1450[288]);
SetC(N_70, "herb27", Fn((V _arrowThis2442, int _argc2435, V S_2441, V _a2438, V _a2439, V _a2440, V[] _rest2436) => {
IC[] _ic2588 = _ic;
double T_2443 = 0;
double YR_2444 = 0;
double RR_2445 = 0;
V GD_2446 = default;
V D_2447 = default;
T_2443 = 56D;
YR_2444 = 24D;
RR_2445 = 24D;
GD_2446 = ((V)("#c9a04a"));
D_2447 = Lit(ref _sh[46], _ln[46], ((V)(60D)), ((V)(60D)), ((V)(1.4)), ((V)("ceil")), Fn((V _arrowThis2454, int _argc2448, V _a2450, V _a2451, V _a2452, V _a2453, V[] _rest2449) => {
return Arr();
}, 0, "build", true));
SetC(D_2447, "fx", Fn((V _arrowThis2462, int _argc2455, V ctx_2461, V _a2458, V _a2459, V _a2460, V[] _rest2456) => {
MC[] _mc2574 = _mc;
IC[] _ic2475 = _ic;
V C_2463 = default;
V k_2464 = default;
V R_2465 = default;
V th_2466 = default;
V LC_2467 = default;
V tufts_2468 = default;
V vines_2469 = default;
V dew_2470 = default;
V s_2471 = default;
V soil_2472 = default;
V ul_2473 = default;
V ud_2474 = default;
C_2463 = Call(cam_71, V.Undef, ctx_2461);
k_2464 = GetC(C_2463, "k", ref _ic2475[289]);
R_2465 = Call(rng_13, V.Undef, ((V)("herb27b")));
th_2466 = GetC(C_2463, "thV", ref _ic2475[290]);
LC_2467 = Arr(Arr(((V)("#5f8f3e")), ((V)("#7fae4e")), ((V)("#4e7a34"))), Arr(((V)("#6a4a6e")), ((V)("#83607e")), ((V)("#55385a"))), Arr(((V)("#4e6e48")), ((V)("#6a8a5a")), ((V)("#3e5a3a"))), Arr(((V)("#6f9a4a")), ((V)("#8fb85e")), ((V)("#5a8a3c"))));
tufts_2468 = Lit(ref _sh[47], _ln[47], ((V)("")), ((V)("")));
vines_2469 = Lit(ref _sh[48], _ln[48], ((V)("")), ((V)("")));
dew_2470 = Arr();
Call(rep_18, V.Undef, ((V)(40D)), Fn((V _arrowThis2483, int _argc2476, V i_2482, V _a2479, V _a2480, V _a2481, V[] _rest2477) => {
MC[] _mc2491 = _mc;
double a_2484 = 0;
double r0_2485 = 0;
V q_2486 = default;
V p_2487 = default;
double kd_2488 = 0;
V cl_2489 = default;
JsStrBuf g_2490 = null;
a_2484 = ((((ToNum(i_2482) / 40D) * 2D) * PI_11) + (ToNum(Call(R_2465, V.Undef)) * 0.08));
r0_2485 = (RR_2445 + ((ToNum(Call(R_2465, V.Undef)) - 0.5) * 2.2));
q_2486 = Arr(((V)((r0_2485 * FdLibm.Sin(a_2484)))), ((V)((YR_2444 + 1.4))), ((V)((r0_2485 * FdLibm.Cos(a_2484)))));
p_2487 = InvokeC(C_2463, "P", ref _mc2491[219], q_2486);
kd_2488 = (((ToNum(i_2482) % 7D) == 3D) ? 1D : (((ToNum(i_2482) % 3D) == 0D) ? 2D : (((ToNum(i_2482) % 5D) == 1D) ? 3D : 0D)));
cl_2489 = GetIdx(LC_2467, kd_2488);
g_2490 = new JsStrBuf("");
if ((kd_2488 == 2D)) {
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis2499, int _argc2492, V j_2498, V _a2495, V _a2496, V _a2497, V[] _rest2493) => {
double an2_2500 = 0;
double l_2501 = 0;
V ex_2502 = default;
double ey_2503 = 0;
an2_2500 = (((ToNum(j_2498) - 2.5) * 0.22) + ((ToNum(Call(R_2465, V.Undef)) - 0.5) * 0.1));
l_2501 = ((3D + (ToNum(Call(R_2465, V.Undef)) * 1.6)) * ToNum(k_2464));
ex_2502 = Add(GetI(p_2487, 0), ((V)((FdLibm.Sin(an2_2500) * l_2501))));
ey_2503 = (ToNum(GetI(p_2487, 1)) - (FdLibm.Cos(an2_2500) * l_2501));
g_2490.S(string.Concat("<path d=\"M", ToStr(Call(P2_48, V.Undef, p_2487)), "L", ToStr(Call(f1_16, V.Undef, ex_2502)), " ", ToStr(Call(f1_16, V.Undef, ((V)(ey_2503)))), "\" stroke=\"", ToStr(GetI(cl_2489, 2)), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2464)))))), "\"/>"));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2511, int _argc2504, V m_2510, V _a2507, V _a2508, V _a2509, V[] _rest2505) => {
double f_2512 = 0;
V x_2513 = default;
V y_2514 = default;
f_2512 = (0.3 + (ToNum(m_2510) * 0.18));
x_2513 = Add(GetI(p_2487, 0), ((V)(((ToNum(ex_2502) - ToNum(GetI(p_2487, 0))) * f_2512))));
y_2514 = Add(GetI(p_2487, 1), ((V)(((ey_2503 - ToNum(GetI(p_2487, 1))) * f_2512))));
g_2490.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2513) - (0.6 * ToNum(k_2464))))))), " ", ToStr(Call(f1_16, V.Undef, Add(y_2514, ((V)((0.3 * ToNum(k_2464))))))), "L", ToStr(Call(f1_16, V.Undef, x_2513)), " ", ToStr(Call(f1_16, V.Undef, y_2514)), "L", ToStr(Call(f1_16, V.Undef, Add(x_2513, ((V)((0.6 * ToNum(k_2464))))))), " ", ToStr(Call(f1_16, V.Undef, Add(y_2514, ((V)((0.3 * ToNum(k_2464))))))), "\" stroke=\"", ToStr(GetIdx(cl_2489, (ToNum(m_2510) % 2D))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_2464)))))), "\" fill=\"none\"/>"));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
} else {
Call(rep_18, V.Undef, ((V)(((kd_2488 == 3D) ? 9D : 6D))), Fn((V _arrowThis2522, int _argc2515, V j_2521, V _a2518, V _a2519, V _a2520, V[] _rest2516) => {
MC[] _mc2529 = _mc;
double an2_2523 = 0;
double l_2524 = 0;
V cx_2525 = default;
double cy_2526 = 0;
double rx_2527 = 0;
double ry_2528 = 0;
an2_2523 = (((ToNum(j_2521) - ((kd_2488 == 3D) ? 4D : 2.5)) * ((kd_2488 == 3D) ? 0.3 : 0.45)) + ((ToNum(Call(R_2465, V.Undef)) - 0.5) * 0.2));
l_2524 = ((((kd_2488 == 3D) ? 1.6 : 2.4) * ToNum(k_2464)) * (0.7 + (ToNum(Call(R_2465, V.Undef)) * 0.6)));
cx_2525 = Add(GetI(p_2487, 0), ((V)((FdLibm.Sin(an2_2523) * l_2524))));
cy_2526 = (ToNum(GetI(p_2487, 1)) - ((FdLibm.Cos(an2_2523) * l_2524) * 0.9));
rx_2527 = (((kd_2488 == 3D) ? 0.45 : 0.85) * ToNum(k_2464));
ry_2528 = (((kd_2488 == 3D) ? 0.7 : 1.4) * ToNum(k_2464));
g_2490.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, cx_2525)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(cy_2526)))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(rx_2527)))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(ry_2528)))), "\" fill=\"", ToStr(GetIdx(cl_2489, (ToNum(j_2521) % 3D))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((an2_2523 * 57D))))), " ", ToStr(Call(f1_16, V.Undef, cx_2525)), " ", ToStr(Call(f1_16, V.Undef, ((V)(cy_2526)))), ")\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, cx_2525)), " ", ToStr(Call(f1_16, V.Undef, ((V)((cy_2526 + (ry_2528 * 0.8)))))), "L", ToStr(Call(f1_16, V.Undef, cx_2525)), " ", ToStr(Call(f1_16, V.Undef, ((V)((cy_2526 - (ry_2528 * 0.7)))))), "\" stroke=\"", ToStr(Call(shade_10, V.Undef, GetIdx(cl_2489, (ToNum(j_2521) % 3D)), ((V)(1.3)))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 * ToNum(k_2464)))))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((an2_2523 * 57D))))), " ", ToStr(Call(f1_16, V.Undef, cx_2525)), " ", ToStr(Call(f1_16, V.Undef, ((V)(cy_2526)))), ")\"/>"));
if ((SEqN(j_2521, 2D) && ((ToNum(i_2482) % 4D) == 0D))) {
PushC(dew_2470, ref _mc2529[220], Arr(cx_2525, ((V)((cy_2526 - (ry_2528 * 0.3))))));
}
return default;
}, 1, "", true));
}
if (((ToNum(i_2482) % 9D) == 4D)) {
g_2490.S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetI(p_2487, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetI(p_2487, 1)) - (3.4 * ToNum(k_2464))))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_2464)))))), "\" fill=\"#f4efff\"/>"));
}
OpSetK(tufts_2468, ((V)((Truthy(Call(front_84, V.Undef, C_2463, ((V)(FdLibm.Sin(a_2484))), ((V)(FdLibm.Cos(a_2484))))) ? "f" : "b"))), 0, ((V)(string.Concat("<g>", ToStr(Call(lrot_81, V.Undef, p_2487, ((V)((4D + (ToNum(Call(R_2465, V.Undef)) * 3D)))), ((V)((3D + (ToNum(Call(R_2465, V.Undef)) * 2.4)))), ((V)(((-ToNum(Call(R_2465, V.Undef))) * 3D))))), g_2490.Str, "</g>"))));
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis2537, int _argc2530, V i_2536, V _a2533, V _a2534, V _a2535, V[] _rest2531) => {
MC[] _mc2544 = _mc;
double a_2538 = 0;
V q_2539 = default;
V p_2540 = default;
double len_2541 = 0;
V P_2542 = default;
JsStrBuf g_2543 = null;
a_2538 = ((((ToNum(i_2536) / 12D) * 2D) * PI_11) + 0.26);
q_2539 = Arr(((V)(((RR_2445 + 1.8) * FdLibm.Sin(a_2538)))), ((V)((YR_2444 + 0.6))), ((V)(((RR_2445 + 1.8) * FdLibm.Cos(a_2538)))));
p_2540 = InvokeC(C_2463, "P", ref _mc2544[221], q_2539);
len_2541 = ((8D + ((ToNum(i_2536) * 7D) % 9D)) * ToNum(k_2464));
P_2542 = Call(rep_18, V.Undef, ((V)(7D)), FnTup((V _arrowThis2552, int _argc2545, V m_2551, V _a2548, V _a2549, V _a2550, V[] _rest2546) => {
return new Tup(Add(GetI(p_2540, 0), ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(m_2551) * 0.9))), i_2536))) * 0.7) * ToNum(k_2464))))), Add(GetI(p_2540, 1), ((V)(((len_2541 * ToNum(m_2551)) / 6D)))));
}, 1, "", true));
g_2543 = new JsStrBuf(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_2542, "map", ref _mc2544[222], P2_48), "join", ref _mc2544[223], ((V)("L")))), "\" stroke=\"#4e6e3a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_2464)))))), "\" fill=\"none\"/>"));
InvokeC(InvokeC(P_2542, "slice", ref _mc2544[224], ((V)(1D))), "forEach", ref _mc2544[225], Fn((V _arrowThis2561, int _argc2553, V pp_2559, V m_2560, V _a2557, V _a2558, V[] _rest2554) => {
g_2543.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, Add(GetI(pp_2559, 0), ((V)(((NumTruthy((ToNum(m_2560) % 2D)) ? 0.5 : (-0.5)) * ToNum(k_2464))))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(pp_2559, 1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.42 * ToNum(k_2464)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2464)))))), "\" fill=\"", (NumTruthy((ToNum(m_2560) % 2D)) ? "#7fa05a" : "#5e8a44"), "\"/>"));
return default;
}, 2, "", true));
OpSetK(vines_2469, ((V)((Truthy(Call(front_84, V.Undef, C_2463, ((V)(FdLibm.Sin(a_2538))), ((V)(FdLibm.Cos(a_2538))))) ? "f" : "b"))), 0, ((V)(string.Concat("<g>", ToStr(Call(lrot_81, V.Undef, p_2540, ((V)(3D)), ((V)((4D + ((ToNum(i_2536) % 4D) * 0.6)))), ((V)(((-ToNum(i_2536)) * 0.5))))), g_2543.Str, "</g>"))));
return default;
}, 1, "", true));
s_2471 = Call(lglow_78, V.Undef, C_2463, Arr(((V)(0D)), ((V)((YR_2444 - 8D))), ((V)(0D))), ((V)(46D)), ((V)(0.55)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.65;0.4")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D)))), ((V)("l27g")));
s_2471 = Add(s_2471, InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2569, int _argc2562, V i_2568, V _a2565, V _a2566, V _a2567, V[] _rest2563) => {
MC[] _mc2573 = _mc;
double a_2570 = 0;
V b_2571 = default;
V t_2572 = default;
a_2570 = (((ToNum(i_2568) * PI_11) / 2D) + (PI_11 / 4D));
b_2571 = InvokeC(C_2463, "p", ref _mc2573[226], ((V)((RR_2445 * FdLibm.Sin(a_2570)))), ((V)((YR_2444 + 1D))), ((V)((RR_2445 * FdLibm.Cos(a_2570)))));
t_2572 = InvokeC(C_2463, "p", ref _mc2573[227], ((V)(0D)), ((V)((T_2443 - 1.4))), ((V)(0D)));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_48, V.Undef, t_2572)), "L", ToStr(Call(P2_48, V.Undef, b_2571)), "\" stroke=\"#b8893a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(k_2464)))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc2574[228], ((V)(""))));
soil_2472 = Call(lring_79, V.Undef, C_2463, ((V)((YR_2444 + 1.2))), ((V)(RR_2445)), ((V)(0D)), ((V)((2D * PI_11))), ((V)(48D)));
s_2471 = ((V)(JsStrBuf.Begin().V(s_2471).V(GetC(vines_2469, "b", ref _ic2475[291])).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(soil_2472, "map", ref _mc2574[229], P2_48), "join", ref _mc2574[230], ((V)("L")))), "Z\" stroke=\"#3a2a1c\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((3.4 * ToNum(k_2464)))))), "\" fill=\"none\"/>")).End()));
s_2471 = Add(s_2471, Add(Add(Call(tube27_83, V.Undef, C_2463, Call(lring_79, V.Undef, C_2463, ((V)((YR_2444 + 1D))), ((V)((RR_2445 + 1.8))), Add(th_2466, ((V)((PI_11 / 2D)))), Add(th_2466, ((V)(((3D * PI_11) / 2D)))), ((V)(30D))), ((V)(1.3)), GD_2446), Call(tube27_83, V.Undef, C_2463, Call(lring_79, V.Undef, C_2463, ((V)((YR_2444 + 1D))), ((V)((RR_2445 - 1.8))), Add(th_2466, ((V)((PI_11 / 2D)))), Add(th_2466, ((V)(((3D * PI_11) / 2D)))), ((V)(30D))), ((V)(1D)), GD_2446)), GetC(tufts_2468, "b", ref _ic2475[292])));
ul_2473 = Call(lring_79, V.Undef, C_2463, ((V)((YR_2444 - 0.4))), ((V)(RR_2445)), ((V)((ToNum(th_2466) - (PI_11 / 2D)))), Add(th_2466, ((V)((PI_11 / 2D)))), ((V)(30D)));
ud_2474 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(ul_2473, "map", ref _mc2574[231], P2_48), "join", ref _mc2574[232], ((V)("L")))).End()));
s_2471 = ((V)(JsStrBuf.Begin().V(s_2471).S(string.Concat("<path d=\"", ToStr(ud_2474), "\" stroke=\"#ffd58a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((3D * ToNum(k_2464)))))), "\" fill=\"none\" filter=\"url(#l27b1)\" opacity=\"0.6\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.75;0.4")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>")).End()));
s_2471 = ((V)(JsStrBuf.Begin().V(s_2471).V(Add(Add(Call(tube27_83, V.Undef, C_2463, Call(lring_79, V.Undef, C_2463, ((V)((YR_2444 + 1D))), ((V)((RR_2445 - 1.8))), ((V)((ToNum(th_2466) - (PI_11 / 2D)))), Add(th_2466, ((V)((PI_11 / 2D)))), ((V)(30D))), ((V)(1D)), GD_2446), GetC(tufts_2468, "f", ref _ic2475[293])), Call(tube27_83, V.Undef, C_2463, Call(lring_79, V.Undef, C_2463, ((V)((YR_2444 + 1D))), ((V)((RR_2445 + 1.8))), ((V)((ToNum(th_2466) - (PI_11 / 2D)))), Add(th_2466, ((V)((PI_11 / 2D)))), ((V)(30D))), ((V)(1.3)), GD_2446))).S(string.Concat("<path d=\"", ToStr(ud_2474), "\" stroke=\"#fff3d4\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2464)))))), "\" fill=\"none\"/>")).V(GetC(vines_2469, "f", ref _ic2475[294])).End()));
s_2471 = Add(s_2471, InvokeC(InvokeC(dew_2470, "map", ref _mc2574[233], Fn((V _arrowThis2587, int _argc2575, V _a2577, V i_2581, V _a2579, V _a2580, V[] _rest2576) => {
V x_2584 = default;
V y_2586 = default;
{ V _t2582 = ListOf(_a2577);
{ V _t2583 = GetIdx(_t2582, 0D);
x_2584 = _t2583; }
{ V _t2585 = GetIdx(_t2582, 1D);
y_2586 = _t2585; }
}
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2584) - (0.8 * ToNum(k_2464))))))), " ", ToStr(Call(f1_16, V.Undef, y_2586)), "H", ToStr(Call(f1_16, V.Undef, Add(x_2584, ((V)((0.8 * ToNum(k_2464))))))), "M", ToStr(Call(f1_16, V.Undef, x_2584)), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_2586) - (0.8 * ToNum(k_2464))))))), "V", ToStr(Call(f1_16, V.Undef, Add(y_2586, ((V)((0.8 * ToNum(k_2464))))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.2 * ToNum(k_2464)))))), "\" stroke-linecap=\"round\" opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;1;0")), ((V)((4D + (ToNum(i_2581) % 3D)))), ((V)(((-ToNum(i_2581)) * 0.8))), ((V)(" keyTimes=\"0;0.7;0.8;1\"")))), "</path>")));
}, 2, "", true)), "join", ref _mc2574[234], ((V)(""))));
return Lit(ref _sh[50], _ln[50], DEF27_77, Add(Call(lcyl_75, V.Undef, C_2463, Arr(((V)(0D)), ((V)((T_2443 - 1.4))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_2443)), ((V)(0D))), ((V)(4.6)), GD_2446, Lit(ref _sh[49], _ln[49], ((V)("metal")))), s_2471), InvokeC(C_2463, "bb", ref _mc2574[235], ((V)(6D))));
return default;
}, 1, "", true), ref _ic2588[295]);
return D_2447;
return default;
}, 1, "", true), ref _ic1450[296]);
FLOOR27_85 = Lit(ref _sh[51], _ln[51], fYlino_38, fDiner_39, fQuarry_40, fOak_41, fCush_42);
MEMO_86 = NewObj(0).V;
draw26_87 = GetC(RD_8, "draw", ref _ic1450[297]);
SetC(RD_8, "draw", Fn((V _arrowThis2597, int _argc2589, V r_2595, V o_2596, V _a2593, V _a2594, V[] _rest2590) => {
MC[] _mc2605 = _mc;
IC[] _ic2599 = _ic;
V res_2598 = default;
res_2598 = Call(draw26_87, V.Undef, r_2595, o_2596);
if (Truthy(((!(Truthy(res_2598)) ? V.True : V.False) is var _t2600 && Truthy(_t2600) ? _t2600 : GetC(res_2598, "_p27", ref _ic2599[298])))) {
return res_2598;
}
try {
V f_2601 = default;
V c_2602 = default;
f_2601 = (GetC(r_2595, "f27", ref _ic2599[299]) is var _t2603 && !Truthy(_t2603) ? _t2603 : GetK(FLOOR27_85, GetC(r_2595, "f27", ref _ic2599[300])));
if (Truthy((f_2601 is var _t2604 && !Truthy(_t2604) ? _t2604 : GetC(res_2598, "surf", ref _ic2599[301])))) {
SetC(res_2598, "_p27", ((V)(1D)), ref _ic2599[302]);
SetC(res_2598, "vb", ((V)("0 0 80 56")), ref _ic2599[303]);
SetC(res_2598, "svg", (GetK(MEMO_86, GetC(r_2595, "f27", ref _ic2599[304])) is var _t2606 && Truthy(_t2606) ? _t2606 : SetK(MEMO_86, GetC(r_2595, "f27", ref _ic2599[305]), InvokeC(RD_8, "svgDoc", ref _mc2605[236], ((V)("0 0 80 56")), Arr(), Call(f_2601, V.Undef)))), ref _ic2599[306]);
SetC(res_2598, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic2599[309]), V.Undef, GetC(res_2598, "svg", ref _ic2599[308]))).End())), ref _ic2599[310]);
}
c_2602 = (GetC(r_2595, "c27", ref _ic2599[311]) is var _t2607 && !Truthy(_t2607) ? _t2607 : GetK(CEIL27_63, GetC(r_2595, "c27", ref _ic2599[312])));
if (Truthy((c_2602 is var _t2608 && !Truthy(_t2608) ? _t2608 : GetC(res_2598, "surf", ref _ic2599[313])))) {
V M_2609 = default;
SetC(res_2598, "_p27", ((V)(1D)), ref _ic2599[314]);
SetC(res_2598, "vb", ((V)("0 0 80 56")), ref _ic2599[315]);
M_2609 = (GetK(CMEMO_64, GetC(r_2595, "c27", ref _ic2599[316])) is var _t2620 && Truthy(_t2620) ? _t2620 : SetK(CMEMO_64, GetC(r_2595, "c27", ref _ic2599[321]), Call(Fn((V _arrowThis2616, int _argc2610, V _a2612, V _a2613, V _a2614, V _a2615, V[] _rest2611) => {
MC[] _mc2619 = _mc;
IC[] _ic2618 = _ic;
V G_2617 = default;
G_2617 = Call(mkV_45, V.Undef, GetC(CFRM_46, "room", ref _ic2618[317]));
return Lit(ref _sh[52], _ln[52], InvokeC(RD_8, "svgDoc", ref _mc2619[237], ((V)("0 0 80 56")), Arr(), Call(cardOf27_69, V.Undef, GetC(r_2595, "c27", ref _ic2618[318]))), InvokeC(RD_8, "svgDoc", ref _mc2619[238], ((V)(JsStrBuf.Begin().S("0 0 ").V(GetC(G_2617, "W", ref _ic2618[319])).S(" ").V(GetC(G_2617, "H", ref _ic2618[320])).End())), Arr(), Call(cDoc_54, V.Undef, G_2617, Call(c_2602, V.Undef, G_2617))));
return default;
}, 0, "", true), V.Undef)));
SetC(res_2598, "svg", GetC(M_2609, "svg", ref _ic2599[322]), ref _ic2599[323]);
SetC(res_2598, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic2599[326]), V.Undef, GetC(M_2609, "svg", ref _ic2599[325]))).End())), ref _ic2599[327]);
SetC(res_2598, "ceilRoom", GetC(M_2609, "room", ref _ic2599[328]), ref _ic2599[329]);
SetC(res_2598, "ceilBase", GetI(GetK(CB27_66, GetC(r_2595, "c27", ref _ic2599[330])), 0), ref _ic2599[331]);
SetC(res_2598, "ceilTrim", GetI(GetK(CB27_66, GetC(r_2595, "c27", ref _ic2599[332])), 1), ref _ic2599[333]);
}
} catch (System.Exception _ex2621) {
V e_2622 = default;
e_2622 = Caught(_ex2621);
InvokeC(GV("console", ref _ic2599[335]), "warn", ref _mc2605[239], ((V)("reno plus27")), GetC(r_2595, "id", ref _ic2599[334]), e_2622);
}
return res_2598;
return default;
}, 2, "", true), ref _ic1450[336]);
WMEMO27_88 = NewObj(0).V;
{
V blot_2623 = default;
V outlet_2624 = default;
V BB_2625 = default;
V SURF12_2626 = default;
double BT_2627 = 0;
double SR_2628 = 0;
V memo_2629 = default;
V capB_2630 = default;
V scf_2631 = default;
V bandC_2632 = default;
V lblot_2633 = default;
V wrapX_2634 = default;
V kDry_2635 = default;
V kVinyl_2636 = default;
V kHerr_2637 = default;
V kCop_2638 = default;
V kQtz_2639 = default;
V draw27w_2640 = default;
{ V _t2641 = GetC(RD_8, "H12", ref _ic1450[337]);
if (_t2641.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2641));
{ V _t2642 = Get(_t2641, "blot");
blot_2623 = _t2642; }
{ V _t2643 = Get(_t2641, "outlet");
outlet_2624 = _t2643; }
{ V _t2644 = Get(_t2641, "BB");
BB_2625 = _t2644; }
{ V _t2645 = Get(_t2641, "SURF12");
SURF12_2626 = _t2645; } }
BT_2627 = 24D;
SR_2628 = 1.4142135623730951D;
memo_2629 = Fn((V _arrowThis2654, int _argc2646, V k_2652, V f_2653, V _a2650, V _a2651, V[] _rest2647) => {
return Fn((V _arrowThis2661, int _argc2655, V _a2657, V _a2658, V _a2659, V _a2660, V[] _rest2656) => {
return (GetK(WMEMO27_88, k_2652) is var _t2662 && Truthy(_t2662) ? _t2662 : SetK(WMEMO27_88, k_2652, Call(f_2653, V.Undef)));
}, 0, "", true);
}, 2, "", true);
capB_2630 = Fn((V _arrowThis2671, int _argc2663, V col_2669, V h_2670, V _a2667, V _a2668, V[] _rest2664) => {
double t_2672 = 0;
t_2672 = (ToNum(BB_2625) - ToNum(h_2670));
return ((V)(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((t_2672 - 0.9))))), "\" width=\"80\" height=\"0.9\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#wb1)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)(t_2672)))), "\" width=\"80\" height=\"", ToStr(Call(f1_16, V.Undef, h_2670)), "\" fill=\"", ToStr(col_2669), "\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)(t_2672)))), "\" width=\"80\" height=\"0.35\" fill=\"", ToStr(Call(shade_10, V.Undef, col_2669, ((V)(1.14)))), "\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((t_2672 + 0.55))))), "\" width=\"80\" height=\"0.2\" fill=\"", ToStr(Call(shade_10, V.Undef, col_2669, ((V)(0.8)))), "\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - 0.25))))), "\" width=\"80\" height=\"0.25\" fill=\"", ToStr(Call(shade_10, V.Undef, col_2669, ((V)(0.86)))), "\"/>")));
return default;
}, 2, "", true);
scf_2631 = Fn((V _arrowThis2683, int _argc2673, V seed_2679, V n_2680, V a_2681, V b_2682, V[] _rest2674) => {
MC[] _mc2692 = _mc;
V R_2684 = default;
R_2684 = Call(rng_13, V.Undef, seed_2679);
return InvokeC(Call(rep_18, V.Undef, n_2680, Fn((V _arrowThis2691, int _argc2685, V _a2687, V _a2688, V _a2689, V _a2690, V[] _rest2686) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2684, V.Undef)) * 78D))))), " ", ToStr(Call(f1_16, V.Undef, Add(Add(BB_2625, ((V)(0.5))), ((V)((ToNum(Call(R_2684, V.Undef)) * 1.6)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(Call(R_2684, V.Undef)) * 1.6)))))), "\" stroke=\"", ToStr((LtN(Call(R_2684, V.Undef), 0.5) ? a_2681 : b_2682)), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 + (ToNum(Call(R_2684, V.Undef)) * 0.16)))))), "\" stroke-linecap=\"round\" opacity=\"0.6\"/>")));
}, 0, "", true)), "join", ref _mc2692[240], ((V)("")));
return default;
}, 4, "", true);
bandC_2632 = Fn((V _arrowThis2700, int _argc2693, V id_2699, V _a2696, V _a2697, V _a2698, V[] _rest2694) => {
return ((V)(string.Concat("<clipPath id=\"", ToStr(id_2699), "\"><rect y=\"", NumStr(BT_2627), "\" width=\"80\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - BT_2627))))), "\"/></clipPath>")));
}, 1, "", true);
lblot_2633 = Fn((V _arrowThis2714, int _argc2701, V seed_2707, V n_2708, V cols_2709, V op_2710, V[] _rest2702) => {
V R_2715 = default;
JsStrBuf o_2716 = null;
V sz_2711 = default;
V y0_2712 = default;
V y1_2713 = default;
sz_2711 = (_argc2701 > 4 ? _rest2702[0] : V.Undef);
y0_2712 = (_argc2701 > 5 ? _rest2702[1] : V.Undef);
y1_2713 = (_argc2701 > 6 ? _rest2702[2] : V.Undef);
R_2715 = Call(rng_13, V.Undef, seed_2707);
o_2716 = new JsStrBuf("<g filter=\"url(#wb2)\">");
Call(rep_18, V.Undef, n_2708, Fn((V _arrowThis2724, int _argc2717, V i_2723, V _a2720, V _a2721, V _a2722, V[] _rest2718) => {
MC[] _mc2738 = _mc;
double x_2725 = 0;
V y_2726 = default;
double rx_2727 = 0;
double ry_2728 = 0;
x_2725 = (ToNum(Call(R_2715, V.Undef)) * 80D);
y_2726 = Add(y0_2712, ((V)((ToNum(Call(R_2715, V.Undef)) * (ToNum(y1_2713) - ToNum(y0_2712))))));
rx_2727 = (ToNum(sz_2711) * (0.6 + (ToNum(Call(R_2715, V.Undef)) * 0.9)));
ry_2728 = (rx_2727 * (0.5 + (ToNum(Call(R_2715, V.Undef)) * 0.3)));
InvokeC(Arr(((V)((-80D))), ((V)(0D)), ((V)(80D))), "forEach", ref _mc2738[241], Fn((V _arrowThis2736, int _argc2729, V dx_2735, V _a2732, V _a2733, V _a2734, V[] _rest2730) => {
V cx_2737 = default;
cx_2737 = Add(((V)(x_2725)), dx_2735);
if ((LtN(Add(cx_2737, ((V)(rx_2727))), (-3D)) || ((ToNum(cx_2737) - rx_2727) > 83D))) {
return default;
}
o_2716.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, cx_2737)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_2726)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(rx_2727)))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(ry_2728)))), "\" fill=\"", ToStr(GetIdx(cols_2709, (ToNum(i_2723) % ToNum(GetLen(cols_2709))))), "\" opacity=\"", ToStr(op_2710), "\"/>"));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
return ((V)(string.Concat(o_2716.Str, "</g>")));
return default;
}, 7, "", true);
wrapX_2634 = Fn((V _arrowThis2748, int _argc2739, V x_2745, V w_2746, V f_2747, V _a2744, V[] _rest2740) => {
MC[] _mc2765 = _mc;
return InvokeC(InvokeC(InvokeC(Arr(((V)((-80D))), ((V)(0D)), ((V)(80D))), "filter", ref _mc2765[242], Fn((V _arrowThis2764, int _argc2757, V dx_2763, V _a2760, V _a2761, V _a2762, V[] _rest2758) => {
return ((GtN(Add(Add(x_2745, dx_2763), w_2746), (-1D)) && ((ToNum(Add(x_2745, dx_2763)) - ToNum(w_2746)) < 81D)) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc2765[243], Fn((V _arrowThis2756, int _argc2749, V dx_2755, V _a2752, V _a2753, V _a2754, V[] _rest2750) => {
return Call(f_2747, V.Undef, Add(x_2745, dx_2755));
}, 1, "", true)), "join", ref _mc2765[244], ((V)("")));
}, 3, "", true);
kDry_2635 = Call(memo_2629, V.Undef, ((V)("k01")), Fn((V _arrowThis2772, int _argc2766, V _a2768, V _a2769, V _a2770, V _a2771, V[] _rest2767) => {
MC[] _mc2787 = _mc;
V R_2773 = default;
JsStrBuf s_2774 = null;
V sup_2775 = default;
V SP_2776 = default;
V run_2777 = default;
V board_2778 = default;
R_2773 = Call(rng_13, V.Undef, ((V)("kd01")));
s_2774 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#dcd2bd\"/>").V(Call(blot_2623, V.Undef, ((V)("kd01")), ((V)(32D)), Arr(((V)("#e3dac7")), ((V)("#d2c7b0")), ((V)("#d8cdb7"))), ((V)(0.4)), ((V)(3D)))).End());
InvokeC(Arr(((V)(0D)), ((V)(40D)), ((V)(80D))), "forEach", ref _mc2787[245], Fn((V _arrowThis2786, int _argc2779, V x_2785, V _a2782, V _a2783, V _a2784, V[] _rest2780) => {
return ((V)(s_2774.S(string.Concat("<rect x=\"", NumStr((ToNum(x_2785) - 2.6)), "\" width=\"5.2\" height=\"56\" fill=\"#e7dfcd\" opacity=\"0.6\" filter=\"url(#wb2)\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2785) - 1.05))))), " 0V56M", ToStr(Call(f1_16, V.Undef, Add(x_2785, ((V)(1.05))))), " 0V56\" stroke=\"#bdb197\" stroke-width=\"0.1\" opacity=\"0.55\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, Add(x_2785, ((V)(0.2))))), " 0V56\" stroke=\"#c9bea6\" stroke-width=\"0.08\" opacity=\"0.5\"/>")).Str));
}, 1, "", true));
s_2774.S("<rect y=\"26.4\" width=\"80\" height=\"4.2\" fill=\"#e7dfcd\" opacity=\"0.5\" filter=\"url(#wb2)\"/><path d=\"M0 27.6H80M0 29.4H80\" stroke=\"#bdb197\" stroke-width=\"0.08\" opacity=\"0.45\"/>");
{
double x_2788 = 0;
x_2788 = 4D;
while (true) {
if (!((x_2788 < 80D))) break;
{
double y_2790 = 0;
y_2790 = 4D;
while (true) {
if (!((y_2790 < 52D))) break;
double px_2792 = 0;
double py_2793 = 0;
if (LtN(Call(R_2773, V.Undef), 0.3)) {
goto _cont2791;
}
px_2792 = (x_2788 + ((ToNum(Call(R_2773, V.Undef)) - 0.5) * 0.6));
py_2793 = (y_2790 + ((ToNum(Call(R_2773, V.Undef)) - 0.5) * 0.6));
s_2774.S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(px_2792)))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(py_2793)))), "\" r=\"0.34\" fill=\"#cbbfa6\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((px_2792 - 0.08))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((py_2793 - 0.1))))), "\" r=\"0.19\" fill=\"#efe8da\"/>")).S((LtN(Call(R_2773, V.Undef), 0.15) ? string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(px_2792)))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(py_2793)))), "\" r=\"0.62\" fill=\"none\" stroke=\"#a99c82\" stroke-width=\"0.08\" opacity=\"0.7\"/>") : ""));
_cont2791: ;
y_2790 = (y_2790 + 6D);
}
}
x_2788 = (x_2788 + 8D);
}
}
s_2774.S("<path d=\"M10.6 17.4Q12.4 15.8 15.6 16.6Q17.6 17.8 16.8 20.4Q15.4 22.4 12.2 21.8Q10 20.6 10.6 17.4Z\" fill=\"#e8e1d2\" opacity=\"0.75\"/><path d=\"M11.6 18.2q1.6 -1 3.4 -0.2M11.4 19.8q2 -0.8 4.6 0.2M12.4 21q1.4 -0.4 3 0\" stroke=\"#d9d0bd\" stroke-width=\"0.14\" fill=\"none\"/><path d=\"M10.6 17.4Q12.4 15.8 15.6 16.6\" stroke=\"#ffffff\" stroke-width=\"0.16\" fill=\"none\" opacity=\"0.8\"/>");
s_2774.S("<path d=\"M70.4 0L71 2.2L70.6 3.6L71.8 5.4L71.4 7.2L72.6 9.4\" stroke=\"#8f826a\" stroke-width=\"0.16\" fill=\"none\" stroke-linejoin=\"bevel\"/><path d=\"M70.6 0.2L71.2 2.3L70.8 3.7L72 5.5\" stroke=\"#ffffff\" stroke-width=\"0.08\" fill=\"none\" opacity=\"0.5\"/>");
InvokeC(Arr(Arr(((V)(24.6)), ((V)(12.2))), Arr(((V)(55.2)), ((V)(9.8))), Arr(((V)(57.1)), ((V)(10.1)))), "forEach", ref _mc2787[246], Fn((V _arrowThis2805, int _argc2794, V _a2796, V _a2797, V _a2798, V _a2799, V[] _rest2795) => {
V x_2802 = default;
V y_2804 = default;
{ V _t2800 = ListOf(_a2796);
{ V _t2801 = GetIdx(_t2800, 0D);
x_2802 = _t2801; }
{ V _t2803 = GetIdx(_t2800, 1D);
y_2804 = _t2803; }
}
return ((V)(s_2774.S(string.Concat("<circle cx=\"", ToStr(x_2802), "\" cy=\"", ToStr(y_2804), "\" r=\"0.2\" fill=\"#5a4c38\"/><circle cx=\"", ToStr(Add(x_2802, ((V)(0.07)))), "\" cy=\"", ToStr(Add(y_2804, ((V)(0.07)))), "\" r=\"0.27\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.06\" opacity=\"0.6\"/>")).Str));
}, 1, "", true));
sup_2775 = ((V)(string.Concat(s_2774.Str, "<rect width=\"80\" height=\"56\" fill=\"url(#kdy)\"/>")));
s_2774.S("<rect width=\"80\" height=\"56\" fill=\"url(#kdy)\"/>");
s_2774.V(Add(Call(lblot_2633, V.Undef, ((V)("kdg")), ((V)(22D)), Arr(((V)("#b89048")), ((V)("#a07a38")), ((V)("#c49d58"))), ((V)(0.16)), ((V)(5D)), ((V)(22D)), ((V)(42D))), Call(lblot_2633, V.Undef, ((V)("kdg2")), ((V)(10D)), Arr(((V)("#94702f")), ((V)("#7a5a26"))), ((V)(0.14)), ((V)(3.4)), ((V)(28D)), ((V)(40D)))));
SP_2776 = Arr(((V)("#9a7434")), ((V)("#a8823e")), ((V)("#7a5a26")), ((V)("#b89250")), ((V)("#6a4c20")));
s_2774.V(InvokeC(Call(rep_18, V.Undef, ((V)(260D)), Fn((V _arrowThis2812, int _argc2806, V _a2808, V _a2809, V _a2810, V _a2811, V[] _rest2807) => {
double x_2813 = 0;
double y_2814 = 0;
double r_2815 = 0;
V op_2816 = default;
x_2813 = (ToNum(Call(R_2773, V.Undef)) * 80D);
y_2814 = (32D + ((ToNum(Add(Add(Call(R_2773, V.Undef), Call(R_2773, V.Undef)), Call(R_2773, V.Undef))) - 1.5) * 9D));
r_2815 = (0.06 + ((ToNum(Call(R_2773, V.Undef)) * ToNum(Call(R_2773, V.Undef))) * 0.5));
op_2816 = Call(f1_16, V.Undef, ((V)((0.25 + (ToNum(Call(R_2773, V.Undef)) * 0.45)))));
return Call(wrapX_2634, V.Undef, ((V)(x_2813)), ((V)(r_2815)), Fn((V _arrowThis2824, int _argc2817, V x_2823, V _a2820, V _a2821, V _a2822, V[] _rest2818) => {
return ((V)(string.Concat(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, x_2823)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_2814)))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(r_2815)))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_2815 * (0.8 + (ToNum(Call(R_2773, V.Undef)) * 0.4))))))), "\" fill=\"", ToStr(GetIdx(SP_2776, System.Math.Floor((ToNum(Call(R_2773, V.Undef)) * 5D)))), "\" opacity=\"", ToStr(op_2816), "\"/>"), ((r_2815 > 0.28) ? string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2823) - (r_2815 * 0.3)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((y_2814 - (r_2815 * 0.35)))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_2815 * 0.32))))), "\" fill=\"#fff6dc\" opacity=\"0.55\"/>") : ""))));
}, 1, "", true));
return default;
}, 0, "", true)), "join", ref _mc2787[247], ((V)(""))));
run_2777 = Fn((V _arrowThis2836, int _argc2825, V x_2831, V y0_2832, V l_2833, V w_2834, V[] _rest2826) => {
V c_2835 = default;
c_2835 = (_argc2825 > 4 ? _rest2826[0] : V.Undef);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2831) - (ToNum(w_2834) / 2D)))))), " ", ToStr(y0_2832), "V", ToStr(Call(f1_16, V.Undef, Add(y0_2832, l_2833))), "a", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_2834) / 2D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_2834) * 0.7))))), " 0 0 0 ", ToStr(Call(f1_16, V.Undef, w_2834)), " 0V", ToStr(y0_2832), "Z\" fill=\"", ToStr(c_2835), "\" opacity=\"0.5\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2831) - (ToNum(w_2834) * 0.18)))))), " ", ToStr(Call(f1_16, V.Undef, Add(y0_2832, ((V)(0.3))))), "V", ToStr(Call(f1_16, V.Undef, Add(y0_2832, l_2833))), "\" stroke=\"#fff2cc\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_2834) * 0.18))))), "\" opacity=\"0.5\"/>")));
}, 5, "", true);
InvokeC(Arr(Arr(((V)(6.4)), ((V)(31D)), ((V)(3.2)), ((V)(0.3))), Arr(((V)(19.2)), ((V)(29.6)), ((V)(5.2)), ((V)(0.4))), Arr(((V)(35.2)), ((V)(31.6)), ((V)(6.8)), ((V)(0.5))), Arr(((V)(38.6)), ((V)(30.4)), ((V)(2.6)), ((V)(0.28))), Arr(((V)(47D)), ((V)(28.6)), ((V)(9.6)), ((V)(0.5))), Arr(((V)(58.6)), ((V)(32.2)), ((V)(3.6)), ((V)(0.32))), Arr(((V)(71.8)), ((V)(30D)), ((V)(4.6)), ((V)(0.38)))), "forEach", ref _mc2787[248], Fn((V _arrowThis2853, int _argc2837, V _a2839, V i_2843, V _a2841, V _a2842, V[] _rest2838) => {
V x_2846 = default;
V y_2848 = default;
V l_2850 = default;
V w_2852 = default;
{ V _t2844 = ListOf(_a2839);
{ V _t2845 = GetIdx(_t2844, 0D);
x_2846 = _t2845; }
{ V _t2847 = GetIdx(_t2844, 1D);
y_2848 = _t2847; }
{ V _t2849 = GetIdx(_t2844, 2D);
l_2850 = _t2849; }
{ V _t2851 = GetIdx(_t2844, 3D);
w_2852 = _t2851; }
}
return ((V)(s_2774.V(Call(run_2777, V.Undef, x_2846, y_2848, l_2850, w_2852, GetIdx(SP_2776, (ToNum(i_2843) % 5D)))).Str));
}, 2, "", true));
s_2774.S(string.Concat("<g opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0.8;0.8;0")), ((V)(11D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.15;0.85;1\"")))), "<ellipse cx=\"47\" cy=\"38.9\" rx=\"0.36\" ry=\"0.48\" fill=\"#8a6428\">", ToStr(Call(an_14, V.Undef, ((V)("cy")), ((V)("38.7;39.3;39.3;45")), ((V)(11D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;0.82;1\" calcMode=\"spline\" keySplines=\"0.4 0 0.6 1;0 0 1 1;0.6 0 1 1\"")))), ToStr(Call(an_14, V.Undef, ((V)("ry")), ((V)("0.3;0.62;0.62;0.42")), ((V)(11D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;0.82;1\"")))), "</ellipse></g>"));
s_2774.S("<g filter=\"url(#wb2)\"><ellipse cx=\"27\" cy=\"40.6\" rx=\"3.6\" ry=\"2.4\" fill=\"#2a2018\" opacity=\"0.32\"/><ellipse cx=\"26.4\" cy=\"38.6\" rx=\"2\" ry=\"3.4\" fill=\"#2a2018\" opacity=\"0.2\"/></g><path d=\"M25 41.4q1.6 -2.4 1.2 -5.2q1.4 2.6 1 5.4\" stroke=\"#3a2c1e\" stroke-width=\"0.14\" fill=\"none\" opacity=\"0.4\"/>");
s_2774.V(Call(outlet_2624, V.Undef, ((V)(61.6)), ((V)(44.4)), ((V)("#e8e0cc")), ((V)("#5a5244")))).S("<rect x=\"61.6\" y=\"44.4\" width=\"1.5\" height=\"2.3\" rx=\"0.22\" fill=\"#9a7434\" opacity=\"0.3\"/><path d=\"M62.2 44.5l0.5 0.8l-0.3 0.5\" stroke=\"#8a806c\" stroke-width=\"0.07\" fill=\"none\"/><circle cx=\"62.35\" cy=\"45.55\" r=\"0.08\" fill=\"#c8c0ac\"/>");
board_2778 = ((V)("#7e6e58"));
return Lit(ref _sh[54], _ln[54], ((V)(s_2774.Str)), sup_2775, Add(sup_2775, Call(outlet_2624, V.Undef, ((V)(61.6)), ((V)(44.4)), ((V)("#e8e0cc")), ((V)("#5a5244")))), board_2778, ((V)("<linearGradient id=\"kdy\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c49d52\" stop-opacity=\"0.26\"/><stop offset=\"0.5\" stop-color=\"#c49d52\" stop-opacity=\"0.06\"/><stop offset=\"1\" stop-color=\"#c49d52\" stop-opacity=\"0\"/></linearGradient>")), Lit(ref _sh[53], _ln[53], ((V)(0.05)), ((V)(0.17)), ((V)(JsStrBuf.Begin().S(string.Concat("<rect y=\"", ToStr(BB_2625), "\" width=\"80\" height=\"0.55\" fill=\"", ToStr(Call(shade_10, V.Undef, board_2778, ((V)(1.25)))), "\"/>")).S("<path d=\"M18.2 53.6Q20.6 52.8 23.4 53.6Z\" fill=\"#9c8a6e\"/><path d=\"M18.2 53.6Q20.6 52.9 23.4 53.6\" stroke=\"#5a4c38\" stroke-width=\"0.1\" fill=\"none\"/><rect x=\"18.4\" y=\"53.6\" width=\"4.8\" height=\"0.4\" fill=\"#2a2018\" opacity=\"0.35\" filter=\"url(#wb1)\"/>").V(Call(scf_2631, V.Undef, ((V)("kdb")), ((V)(22D)), ((V)("#4e4232")), ((V)("#a8977a")))).S(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, Add(BB_2625, ((V)(0.9))))), "\" width=\"80\" height=\"0.3\" fill=\"#9a7434\" opacity=\"0.35\"/>")).End()))));
return default;
}, 0, "", true));
kVinyl_2636 = Call(memo_2629, V.Undef, ((V)("k21")), Fn((V _arrowThis2860, int _argc2854, V _a2856, V _a2857, V _a2858, V _a2859, V[] _rest2855) => {
MC[] _mc2877 = _mc;
V R_2861 = default;
V PT_2862 = default;
JsStrBuf up_2863 = null;
V s_2864 = default;
JsStrBuf b_2865 = null;
V OFF_2866 = default;
V board_2867 = default;
R_2861 = Call(rng_13, V.Undef, ((V)("kv21")));
PT_2862 = ((V)("#f1ede3"));
up_2863 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#d3e6d8\"/>").V(Call(blot_2623, V.Undef, ((V)("kv21")), ((V)(26D)), Arr(((V)("#dcecdf")), ((V)("#c8dccd")), ((V)("#d6e8da"))), ((V)(0.4)), ((V)(3D)))).End());
{
double i_2868 = 0;
i_2868 = 0D;
while (true) {
if (!((i_2868 < 40D))) break;
up_2863.S(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, Add(((V)((i_2868 * 2D))), Call(R_2861, V.Undef)))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D + (ToNum(Call(R_2861, V.Undef)) * 2D)))))), "\" height=\"56\" fill=\"", (LtN(Call(R_2861, V.Undef), 0.5) ? "#ffffff" : "#9ab8a2"), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.03 + (ToNum(Call(R_2861, V.Undef)) * 0.04)))))), "\"/>"));
i_2868++;
}
}
up_2863.V(InvokeC(Call(rep_18, V.Undef, ((V)(70D)), Fn((V _arrowThis2876, int _argc2870, V _a2872, V _a2873, V _a2874, V _a2875, V[] _rest2871) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2861, V.Undef)) * 80D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2861, V.Undef)) * 56D))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.1 + (ToNum(Call(R_2861, V.Undef)) * 0.12)))))), "\" fill=\"#b6cfbd\" opacity=\"0.5\"/>")));
}, 0, "", true)), "join", ref _mc2877[249], ((V)(""))));
s_2864 = ((V)(up_2863.Str));
b_2865 = new JsStrBuf("");
OFF_2866 = Arr(((V)(0D)), ((V)(0.42)), ((V)((-0.26))), ((V)(0.18)));
InvokeC(OFF_2866, "forEach", ref _mc2877[250], Fn((V _arrowThis2886, int _argc2878, V o_2884, V i_2885, V _a2882, V _a2883, V[] _rest2879) => {
return ((V)(b_2865.S(string.Concat("<g transform=\"translate(0 ", ToStr(o_2884), ")\"><rect x=\"", NumStr((ToNum(i_2885) * 20D)), "\" y=\"", NumStr((BT_2627 - 1D)), "\" width=\"20\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(BB_2625) - BT_2627) + 2D))))), "\" fill=\"url(#kvp)\"/></g>")).Str));
}, 2, "", true));
b_2865.S("<rect y=\"").N(BT_2627).S("\" width=\"80\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - BT_2627))))).S("\" fill=\"url(#kvs)\"/>");
InvokeC(Arr(((V)(0D)), ((V)(20D)), ((V)(40D)), ((V)(60D)), ((V)(80D))), "forEach", ref _mc2877[251], Fn((V _arrowThis2895, int _argc2887, V x_2893, V i_2894, V _a2891, V _a2892, V[] _rest2888) => {
return ((V)(b_2865.S(string.Concat("<path d=\"M", ToStr(x_2893), " ", NumStr(BT_2627), "V", ToStr(BB_2625), "\" stroke=\"#8f8a7e\" stroke-width=\"0.16\" opacity=\"0.7\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, Add(x_2893, ((V)(0.14))))), " ", NumStr(BT_2627), "V", ToStr(BB_2625), "\" stroke=\"#ffffff\" stroke-width=\"0.12\" opacity=\"0.8\"/>")).S((SEqN(i_2894, 2D) ? string.Concat("<rect x=\"", NumStr((ToNum(x_2893) - 0.12)), "\" y=\"", NumStr(BT_2627), "\" width=\"0.24\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - BT_2627))))), "\" fill=\"#d3e6d8\"/>") : "")).Str));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(12.6)), ((V)(33.4)), ((V)(1.3))), Arr(((V)(50.2)), ((V)(41.8)), ((V)(0.9))), Arr(((V)(27.4)), ((V)(46.6)), ((V)(1.1))), Arr(((V)(69D)), ((V)(30.2)), ((V)(0.8)))), "forEach", ref _mc2877[252], Fn((V _arrowThis2909, int _argc2896, V _a2898, V _a2899, V _a2900, V _a2901, V[] _rest2897) => {
V x_2904 = default;
V y_2906 = default;
V r_2908 = default;
{ V _t2902 = ListOf(_a2898);
{ V _t2903 = GetIdx(_t2902, 0D);
x_2904 = _t2903; }
{ V _t2905 = GetIdx(_t2902, 1D);
y_2906 = _t2905; }
{ V _t2907 = GetIdx(_t2902, 2D);
r_2908 = _t2907; }
}
return ((V)(b_2865.S(string.Concat("<ellipse cx=\"", ToStr(x_2904), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(y_2906, ((V)((ToNum(r_2908) * 0.25)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2908) * 1.1))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2908) * 0.75))))), "\" fill=\"#000000\" opacity=\"0.08\" filter=\"url(#wb1)\"/><ellipse cx=\"", ToStr(x_2904), "\" cy=\"", ToStr(y_2906), "\" rx=\"", ToStr(r_2908), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2908) * 0.7))))), "\" fill=\"url(#kvb)\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2904) - (ToNum(r_2908) * 0.6)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_2906) - (ToNum(r_2908) * 0.2)))))), "q", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2908) * 0.4))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(r_2908)) * 0.45))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2908) * 0.9))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(r_2908)) * 0.35))))), "\" stroke=\"#ffffff\" stroke-width=\"0.16\" fill=\"none\" opacity=\"0.85\"/>")).Str));
}, 1, "", true));
b_2865.S("<path d=\"M58.6 43.6L61.9 43.4L62.1 47.3L58.5 47.5Z\" fill=\"#d3e6d8\"/><path d=\"M58.6 43.6L60.2 43.5L61.9 43.4L62 45.2L62.1 47.3L60.4 47.4L58.5 47.5L58.6 45.6Z\" fill=\"none\" stroke=\"#8f8a7e\" stroke-width=\"0.1\"/>").V(Call(outlet_2624, V.Undef, ((V)(59.5)), ((V)(44.2)), ((V)("#f4f1e8")), ((V)("#5a5850"))));
b_2865.S("<ellipse cx=\"33\" cy=\"38\" rx=\"0.9\" ry=\"1.2\" fill=\"#c8b48a\" opacity=\"0.18\"/>");
b_2865.S("<path d=\"M40.12 24L45.4 24L40.12 30.2Z\" fill=\"#e8deb4\"/><path d=\"M40.6 24.6l3 0.3M40.6 25.8l2.2 0.6M40.5 27.2l1.4 0.4\" stroke=\"#cdbf8a\" stroke-width=\"0.1\" opacity=\"0.8\"/>").S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("0 40.2 24.4;-4 40.2 24.4;1 40.2 24.4;0 40.2 24.4")), ((V)(6.5)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(3D))))), "<path d=\"M45.4 24Q43.4 27.6 40.12 30.2Q42.6 30.4 44.6 29.2Q46.6 27 45.4 24Z\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#wb1)\"/><path d=\"M45.4 24Q43.4 27.6 40.12 30.2Q42 29.6 43.6 28.4Q45.6 26.6 45.4 24Z\" fill=\"#faf8f2\"/><path d=\"M45.4 24Q43.4 27.6 40.12 30.2\" stroke=\"#b8b2a4\" stroke-width=\"0.12\" fill=\"none\"/><path d=\"M44.6 25.6Q43.4 27.6 41.6 29.2\" stroke=\"#e0dbd0\" stroke-width=\"0.25\" fill=\"none\"/></g>"));
s_2864 = ((V)(JsStrBuf.Begin().V(s_2864).S(string.Concat("<g clip-path=\"url(#kvc)\">", b_2865.Str, "</g>")).End()));
s_2864 = ((V)(JsStrBuf.Begin().V(s_2864).S(string.Concat("<rect y=\"", NumStr(BT_2627), "\" width=\"80\" height=\"0.9\" fill=\"#000000\" opacity=\"0.12\" filter=\"url(#wb1)\"/><rect y=\"", NumStr((BT_2627 - 0.8)), "\" width=\"80\" height=\"0.9\" fill=\"#f6f4ee\"/><rect y=\"", NumStr((BT_2627 - 0.8)), "\" width=\"80\" height=\"0.25\" fill=\"#ffffff\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2627 - 0.05))))), "\" width=\"80\" height=\"0.15\" fill=\"#b9b4a8\"/>")).End()));
board_2867 = ((V)("#b5262c"));
return Lit(ref _sh[56], _ln[56], s_2864, ((V)(up_2863.Str)), ((V)(up_2863.Str)), board_2867, ((V)(JsStrBuf.Begin().V(Call(bandC_2632, V.Undef, ((V)("kvc")))).S("<pattern id=\"kvp\" width=\"4\" height=\"4\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"4\" fill=\"#bdb8ac\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(0.11)), ((V)(0.11)), ((V)(3.78))), Arr(((V)((-1.89))), ((V)(2.11)), ((V)(3.78))), Arr(((V)(2.11)), ((V)(2.11)), ((V)(3.78)))), "map", ref _mc2877[253], Fn((V _arrowThis2923, int _argc2910, V _a2912, V _a2913, V _a2914, V _a2915, V[] _rest2911) => {
V x_2918 = default;
V y_2920 = default;
V w_2922 = default;
{ V _t2916 = ListOf(_a2912);
{ V _t2917 = GetIdx(_t2916, 0D);
x_2918 = _t2917; }
{ V _t2919 = GetIdx(_t2916, 1D);
y_2920 = _t2919; }
{ V _t2921 = GetIdx(_t2916, 2D);
w_2922 = _t2921; }
}
return ((V)(string.Concat("<rect x=\"", ToStr(x_2918), "\" y=\"", ToStr(y_2920), "\" width=\"", ToStr(w_2922), "\" height=\"1.78\" fill=\"", ToStr(PT_2862), "\"/><rect x=\"", ToStr(x_2918), "\" y=\"", ToStr(y_2920), "\" width=\"", ToStr(w_2922), "\" height=\"0.18\" fill=\"#ffffff\" opacity=\"0.8\"/><rect x=\"", ToStr(x_2918), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(y_2920, ((V)(1.56))))), "\" width=\"", ToStr(w_2922), "\" height=\"0.22\" fill=\"#cfcabd\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, Add(x_2918, ((V)(0.6))))), " ", ToStr(Call(f1_16, V.Undef, Add(y_2920, ((V)(1.2))))), "l0.9 -0.8M", ToStr(Call(f1_16, V.Undef, Add(x_2918, ((V)(1.1))))), " ", ToStr(Call(f1_16, V.Undef, Add(y_2920, ((V)(1.3))))), "l0.5 -0.45\" stroke=\"#ffffff\" stroke-width=\"0.16\" opacity=\"0.9\"/>")));
}, 1, "", true)), "join", ref _mc2877[254], ((V)("")))).S("</pattern>").S("<linearGradient id=\"kvs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.4\"><stop offset=\"0.15\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.7\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.8\" stop-color=\"#ffffff\" stop-opacity=\"0.1\"/><stop offset=\"0.9\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"kvb\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.7\"/><stop offset=\"0.6\" stop-color=\"#f1ede3\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#8f8a7e\" stop-opacity=\"0.35\"/></radialGradient>").End())), Lit(ref _sh[55], _ln[55], ((V)(0.06)), ((V)(0.12)), ((V)(JsStrBuf.Begin().S(string.Concat("<rect y=\"", ToStr(BB_2625), "\" width=\"80\" height=\"0.5\" fill=\"#e0545a\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, Add(BB_2625, ((V)(0.7))))), "\" width=\"80\" height=\"0.2\" fill=\"#ffffff\" opacity=\"0.35\"/>")).V(Call(scf_2631, V.Undef, ((V)("kvb")), ((V)(12D)), ((V)("#5a1014")), ((V)("#e87a7e")))).End()))));
return default;
}, 0, "", true));
kHerr_2637 = Call(memo_2629, V.Undef, ((V)("k41")), Fn((V _arrowThis2930, int _argc2924, V _a2926, V _a2927, V _a2928, V _a2929, V[] _rest2925) => {
MC[] _mc2948 = _mc;
V R_2931 = default;
double sc_2932 = 0;
double g_2933 = 0;
V WH_2934 = default;
V up_2935 = default;
V s_2936 = default;
JsStrBuf b_2937 = null;
V rp_2938 = default;
V brick_2939 = default;
V board_2940 = default;
R_2931 = Call(rng_13, V.Undef, ((V)("kh41")));
sc_2932 = (80D / ((18D * 2D) * SR_2628));
g_2933 = 0.11;
WH_2934 = Arr(((V)("#fbfcfa")), ((V)("#f5f7f4")), ((V)("#eff2ef")), ((V)("#f8f9f6")), ((V)("#f2f4f1")));
up_2935 = ((V)(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#a9b698\"/>").V(Call(blot_2623, V.Undef, ((V)("kh41")), ((V)(30D)), Arr(((V)("#b3bfa3")), ((V)("#9fad8f")), ((V)("#aab798"))), ((V)(0.4)), ((V)(3.4)))).V(InvokeC(Call(rep_18, V.Undef, ((V)(60D)), Fn((V _arrowThis2947, int _argc2941, V _a2943, V _a2944, V _a2945, V _a2946, V[] _rest2942) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2931, V.Undef)) * 80D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2931, V.Undef)) * 56D))))), "\" r=\"0.12\" fill=\"#c4cfb6\" opacity=\"0.5\"/>")));
}, 0, "", true)), "join", ref _mc2948[255], ((V)("")))).End()));
s_2936 = up_2935;
b_2937 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect y=\"").N(BT_2627).S("\" width=\"80\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - BT_2627))))).S("\" fill=\"#c9cdc6\"/>").End());
rp_2938 = Fn((V _arrowThis2959, int _argc2949, V x0_2955, V y0_2956, V x1_2957, V y1_2958, V[] _rest2950) => {
MC[] _mc2972 = _mc;
return InvokeC(Arr(Arr(Add(x0_2955, ((V)(g_2933))), Add(y0_2956, ((V)(g_2933)))), Arr(((V)((ToNum(x1_2957) - g_2933))), Add(y0_2956, ((V)(g_2933)))), Arr(((V)((ToNum(x1_2957) - g_2933))), ((V)((ToNum(y1_2958) - g_2933)))), Arr(Add(x0_2955, ((V)(g_2933))), ((V)((ToNum(y1_2958) - g_2933))))), "map", ref _mc2972[256], FnTup((V _arrowThis2971, int _argc2960, V _a2962, V _a2963, V _a2964, V _a2965, V[] _rest2961) => {
V x_2968 = default;
V y_2970 = default;
{ V _t2966 = ListOf(_a2962);
{ V _t2967 = GetIdx(_t2966, 0D);
x_2968 = _t2967; }
{ V _t2969 = GetIdx(_t2966, 1D);
y_2970 = _t2969; }
}
return new Tup(((V)((((ToNum(x_2968) - ToNum(y_2970)) / SR_2628) * sc_2932))), ((V)(((((ToNum(Add(x_2968, y_2970)) / SR_2628) * sc_2932) + BT_2627) - 4D))));
}, 1, "", true));
}, 4, "", true);
brick_2939 = Fn((V _arrowThis2980, int _argc2973, V Q_2979, V _a2976, V _a2977, V _a2978, V[] _rest2974) => {
MC[] _mc2993 = _mc;
IC[] _ic3002 = _ic;
V xs_2981 = default;
V ys_2982 = default;
V d_2983 = default;
V c_2984 = default;
xs_2981 = InvokeC(Q_2979, "map", ref _mc2993[257], Fn((V _arrowThis2992, int _argc2985, V p_2991, V _a2988, V _a2989, V _a2990, V[] _rest2986) => {
return GetI(p_2991, 0);
}, 1, "", true));
ys_2982 = InvokeC(Q_2979, "map", ref _mc2993[258], Fn((V _arrowThis3001, int _argc2994, V p_3000, V _a2997, V _a2998, V _a2999, V[] _rest2995) => {
return GetI(p_3000, 1);
}, 1, "", true));
if ((((LtN(InvokeSpread(GV("Math", ref _ic3002[338]), "max", new ArrBuilder().Spread(xs_2981).V), (-0.5)) || GtN(InvokeSpread(GV("Math", ref _ic3002[339]), "min", new ArrBuilder().Spread(xs_2981).V), 80.5)) || LtN(InvokeSpread(GV("Math", ref _ic3002[340]), "max", new ArrBuilder().Spread(ys_2982).V), (BT_2627 - 0.5))) || Gt(InvokeSpread(GV("Math", ref _ic3002[341]), "min", new ArrBuilder().Spread(ys_2982).V), Add(BB_2625, ((V)(0.5)))))) {
return ((V)(""));
}
d_2983 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_2979, "map", ref _mc2993[259], pt_30), "join", ref _mc2993[260], ((V)("L")))).S("Z").End()));
c_2984 = GetIdx(WH_2934, System.Math.Floor((ToNum(Call(R_2931, V.Undef)) * 5D)));
return ((V)(string.Concat("<path d=\"", ToStr(d_2983), "\" fill=\"", ToStr(c_2984), "\"/><path d=\"", ToStr(d_2983), "\" fill=\"url(#khg)\"/><path d=\"M", ToStr(Call(pt_30, V.Undef, GetI(Q_2979, 3))), "L", ToStr(Call(pt_30, V.Undef, GetI(Q_2979, 0))), "L", ToStr(Call(pt_30, V.Undef, GetI(Q_2979, 1))), "\" stroke=\"#ffffff\" stroke-width=\"0.14\" fill=\"none\"/><path d=\"M", ToStr(Call(pt_30, V.Undef, GetI(Q_2979, 1))), "L", ToStr(Call(pt_30, V.Undef, GetI(Q_2979, 2))), "L", ToStr(Call(pt_30, V.Undef, GetI(Q_2979, 3))), "\" stroke=\"#c2c7c0\" stroke-width=\"0.12\" fill=\"none\"/>")));
return default;
}, 1, "", true);
{
double k_3003 = 0;
k_3003 = (-3D);
while (true) {
if (!((k_3003 < 21D))) break;
{
double n_3005 = 0;
n_3005 = (-6D);
while (true) {
if (!((n_3005 < 26D))) break;
double ox_3007 = 0;
double oy_3008 = 0;
ox_3007 = (n_3005 + (2D * k_3003));
oy_3008 = (n_3005 - (2D * k_3003));
b_2937.V(Add(Call(brick_2939, V.Undef, Call(rp_2938, V.Undef, ((V)(ox_3007)), ((V)(oy_3008)), ((V)((ox_3007 + 2D))), ((V)((oy_3008 + 1D))))), Call(brick_2939, V.Undef, Call(rp_2938, V.Undef, ((V)((ox_3007 + 2D))), ((V)((oy_3008 - 1D))), ((V)((ox_3007 + 3D))), ((V)((oy_3008 + 1D)))))));
n_3005++;
}
}
k_3003++;
}
}
b_2937.S("<g filter=\"url(#wb2)\"><path d=\"M12 26L20 26L14 52L6 52Z\" fill=\"#ffffff\" opacity=\"0.2\"/><path d=\"M52 26L57 26L51 52L46 52Z\" fill=\"#ffffff\" opacity=\"0.14\"/></g>");
b_2937.S(string.Concat("<rect x=\"-30\" y=\"", NumStr(BT_2627), "\" width=\"14\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - BT_2627))))), "\" fill=\"url(#khs)\" transform=\"skewX(-18)\">", ToStr(Call(an_14, V.Undef, ((V)("x")), ((V)("-30;110;110")), ((V)(15D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.45;1\"")))), "</rect>"));
b_2937.V(Call(outlet_2624, V.Undef, ((V)(65.4)), ((V)(44.2)), ((V)("#fbfbf8")), ((V)("#7a7e78"))));
s_2936 = ((V)(JsStrBuf.Begin().V(s_2936).S(string.Concat("<g clip-path=\"url(#khc)\">", b_2937.Str, "</g>")).End()));
s_2936 = ((V)(JsStrBuf.Begin().V(s_2936).S(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2627 + 0.4))))), "\" width=\"80\" height=\"0.8\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#wb1)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2627 - 1D))))), "\" width=\"80\" height=\"1.3\" rx=\"0.6\" fill=\"url(#khb)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2627 - 0.85))))), "\" width=\"80\" height=\"0.22\" fill=\"#ffffff\" opacity=\"0.9\"/>")).End()));
board_2940 = ((V)("#efeee8"));
return Lit(ref _sh[58], _ln[58], s_2936, up_2935, up_2935, board_2940, ((V)(JsStrBuf.Begin().V(Call(bandC_2632, V.Undef, ((V)("khc")))).S("<linearGradient id=\"khg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.75\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.8\" stop-color=\"#9aa39c\" stop-opacity=\"0.08\"/><stop offset=\"1\" stop-color=\"#7d867f\" stop-opacity=\"0.2\"/></linearGradient>").S("<linearGradient id=\"khb\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f1f3ef\"/><stop offset=\"1\" stop-color=\"#c8cdc6\"/></linearGradient>").S("<linearGradient id=\"khs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").End())), Lit(ref _sh[57], _ln[57], ((V)(0.07)), ((V)(0.12)), Add(Call(capB_2630, V.Undef, board_2940, ((V)(1.1))), Call(scf_2631, V.Undef, ((V)("khb")), ((V)(6D)), ((V)("#c9c8c0")), ((V)("#ffffff"))))));
return default;
}, 0, "", true));
kCop_2638 = Call(memo_2629, V.Undef, ((V)("k61")), Fn((V _arrowThis3015, int _argc3009, V _a3011, V _a3012, V _a3013, V _a3014, V[] _rest3010) => {
MC[] _mc3044 = _mc;
V R_3016 = default;
JsStrBuf up_3017 = null;
V s_3018 = default;
JsStrBuf b_3019 = null;
JsStrBuf dk_3020 = null;
JsStrBuf lt_3021 = null;
V board_3022 = default;
R_3016 = Call(rng_13, V.Undef, ((V)("kc61")));
up_3017 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#e7dac2\"/>").V(Call(blot_2623, V.Undef, ((V)("kc61")), ((V)(30D)), Arr(((V)("#efe4d0")), ((V)("#dccdb2")), ((V)("#e9dcc4")), ((V)("#d6c5a6"))), ((V)(0.45)), ((V)(3.6)))).S("<g filter=\"url(#wb1)\">").End());
up_3017.V(InvokeC(Call(rep_18, V.Undef, ((V)(90D)), Fn((V _arrowThis3029, int _argc3023, V _a3025, V _a3026, V _a3027, V _a3028, V[] _rest3024) => {
double x_3030 = 0;
double y_3031 = 0;
double l_3032 = 0;
double h_3033 = 0;
double w_3034 = 0;
V lt_3035 = default;
x_3030 = ((ToNum(Call(R_3016, V.Undef)) * 84D) - 2D);
y_3031 = ((ToNum(Call(R_3016, V.Undef)) * 58D) - 1D);
l_3032 = (3D + (ToNum(Call(R_3016, V.Undef)) * 7D));
h_3033 = ((ToNum(Call(R_3016, V.Undef)) - 0.5) * 3D);
w_3034 = (0.6 + (ToNum(Call(R_3016, V.Undef)) * 1.8));
lt_3035 = (LtN(Call(R_3016, V.Undef), 0.55) ? V.True : V.False);
return Call(wrapX_2634, V.Undef, ((V)(x_3030)), ((V)(l_3032)), Fn((V _arrowThis3043, int _argc3036, V xx_3042, V _a3039, V _a3040, V _a3041, V[] _rest3037) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, xx_3042)), " ", ToStr(Call(f1_16, V.Undef, ((V)(y_3031)))), "q", ToStr(Call(f1_16, V.Undef, ((V)((l_3032 / 2D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(h_3033)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(l_3032)))), " ", ToStr(Call(f1_16, V.Undef, ((V)((h_3033 * 0.3))))), "\" stroke=\"", (Truthy(lt_3035) ? "#f8f1e4" : "#cdbb9a"), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(w_3034)))), "\" stroke-linecap=\"round\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((Truthy(lt_3035) ? 0.35 : 0.22))))), "\"/>")));
}, 1, "", true));
return default;
}, 0, "", true)), "join", ref _mc3044[261], ((V)("")))).S("</g>");
up_3017.V(InvokeC(Call(rep_18, V.Undef, ((V)(40D)), Fn((V _arrowThis3051, int _argc3045, V _a3047, V _a3048, V _a3049, V _a3050, V[] _rest3046) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_3016, V.Undef)) * 80D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_3016, V.Undef)) * 56D))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_3016, V.Undef)) * 0.9)))))), "\" ry=\"0.18\" fill=\"#ffffff\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.2 + (ToNum(Call(R_3016, V.Undef)) * 0.3)))))), "\"/>")));
}, 0, "", true)), "join", ref _mc3044[262], ((V)(""))));
s_3018 = ((V)(up_3017.Str));
b_3019 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<rect y=\"", NumStr(BT_2627), "\" width=\"80\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - BT_2627))))), "\" fill=\"url(#kcb)\"/>")).V(Call(lblot_2633, V.Undef, ((V)("kc61b")), ((V)(26D)), Arr(((V)("#d8996c")), ((V)("#93502e")), ((V)("#e8b07e")), ((V)("#7a3e24")), ((V)("#c07850")), ((V)("#b88a5a"))), ((V)(0.4)), ((V)(3.4)), ((V)(BT_2627)), BB_2625)).End());
dk_3020 = JsStrBuf.Local("");
lt_3021 = JsStrBuf.Local("");
{
double y_3052 = 0;
double j_3053 = 0;
y_3052 = (BT_2627 - 0.4);
j_3053 = 0D;
while (true) {
if (!(Lt(((V)(y_3052)), Add(BB_2625, ((V)(1.2)))))) break;
{
double x_3055 = 0;
x_3055 = ((j_3053 % 2D) * 0.82);
while (true) {
if (!((x_3055 < 80D))) break;
double px_3057 = 0;
double py_3058 = 0;
double r_3059 = 0;
V o1_3060 = default;
V o2_3061 = default;
px_3057 = (x_3055 + ((ToNum(Call(R_3016, V.Undef)) - 0.5) * 0.6));
py_3058 = (y_3052 + ((ToNum(Call(R_3016, V.Undef)) - 0.5) * 0.5));
r_3059 = (0.85 + (ToNum(Call(R_3016, V.Undef)) * 0.35));
o1_3060 = Call(f1_16, V.Undef, ((V)((0.25 + (ToNum(Call(R_3016, V.Undef)) * 0.25)))));
o2_3061 = Call(f1_16, V.Undef, ((V)((0.25 + (ToNum(Call(R_3016, V.Undef)) * 0.3)))));
dk_3020.V(Call(wrapX_2634, V.Undef, ((V)(px_3057)), ((V)(r_3059)), Fn((V _arrowThis3069, int _argc3062, V xx_3068, V _a3065, V _a3066, V _a3067, V[] _rest3063) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(xx_3068) - (r_3059 * 0.28)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((py_3058 - (r_3059 * 0.3)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_3059 * 0.62))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_3059 * 0.5))))), "\" opacity=\"", ToStr(o1_3060), "\"/>")));
}, 1, "", true)));
lt_3021.V(Call(wrapX_2634, V.Undef, ((V)(px_3057)), ((V)(r_3059)), Fn((V _arrowThis3077, int _argc3070, V xx_3076, V _a3073, V _a3074, V _a3075, V[] _rest3071) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, Add(xx_3076, ((V)((r_3059 * 0.3)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((py_3058 + (r_3059 * 0.32)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_3059 * 0.55))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_3059 * 0.42))))), "\" opacity=\"", ToStr(o2_3061), "\"/>")));
}, 1, "", true)));
x_3055 = (x_3055 + 1.64);
}
}
y_3052 = (y_3052 + 1.42);
j_3053++;
}
}
b_3019.S(string.Concat("<g filter=\"url(#kcf)\"><g fill=\"#5a2a12\">", dk_3020.Str, "</g><g fill=\"#ffd2a2\">", lt_3021.Str, "</g></g>"));
InvokeC(Arr(((V)(0D)), ((V)(20D)), ((V)(40D)), ((V)(60D)), ((V)(80D))), "forEach", ref _mc3044[263], Fn((V _arrowThis3085, int _argc3078, V x_3084, V _a3081, V _a3082, V _a3083, V[] _rest3079) => {
b_3019.S(string.Concat("<rect x=\"", NumStr((ToNum(x_3084) - 0.45)), "\" y=\"", NumStr(BT_2627), "\" width=\"0.9\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - BT_2627))))), "\" fill=\"url(#kcs)\"/><rect x=\"", ToStr(Call(f1_16, V.Undef, Add(x_3084, ((V)(0.45))))), "\" y=\"", NumStr(BT_2627), "\" width=\"0.5\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2625) - BT_2627))))), "\" fill=\"#5a2c14\" opacity=\"0.25\" filter=\"url(#wb1)\"/>"));
{
double y_3086 = 0;
y_3086 = (BT_2627 + 1.6);
while (true) {
if (!(Lt(((V)(y_3086)), BB_2625))) break;
b_3019.S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(x_3084, ((V)(0.15))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((y_3086 + 0.15))))), "\" r=\"0.42\" fill=\"#4a2410\" opacity=\"0.35\"/><circle cx=\"", ToStr(x_3084), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_3086)))), "\" r=\"0.36\" fill=\"url(#kcr)\"/>"));
y_3086 = (y_3086 + 3.2);
}
}
return default;
}, 1, "", true));
b_3019.V(Call(outlet_2624, V.Undef, ((V)(67.4)), ((V)(44.2)), ((V)("#c27a48")), ((V)("#3a1c0c")))).S("<rect x=\"67.4\" y=\"44.2\" width=\"1.5\" height=\"2.3\" rx=\"0.22\" fill=\"url(#kcg2)\"/>");
s_3018 = ((V)(JsStrBuf.Begin().V(s_3018).S(string.Concat("<g clip-path=\"url(#kcc)\">", b_3019.Str, "</g>")).End()));
s_3018 = ((V)(JsStrBuf.Begin().V(s_3018).S(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2627 + 0.5))))), "\" width=\"80\" height=\"1\" fill=\"#3a1a08\" opacity=\"0.3\" filter=\"url(#wb1)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2627 - 1.1))))), "\" width=\"80\" height=\"1.6\" rx=\"0.8\" fill=\"url(#kch)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2627 - 0.85))))), "\" width=\"80\" height=\"0.2\" fill=\"#ffe6c4\" opacity=\"0.9\"/>")).End()));
board_3022 = ((V)("#4e3b2a"));
return Lit(ref _sh[60], _ln[60], s_3018, ((V)(up_3017.Str)), ((V)(up_3017.Str)), board_3022, ((V)(JsStrBuf.Begin().V(Call(bandC_2632, V.Undef, ((V)("kcc")))).S("<filter id=\"kcf\" x=\"-5%\" y=\"-5%\" width=\"110%\" height=\"110%\"><feGaussianBlur stdDeviation=\"0.2\"/></filter><linearGradient id=\"kcb\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c07a50\"/><stop offset=\"0.5\" stop-color=\"#a9623c\"/><stop offset=\"1\" stop-color=\"#8a4c2c\"/></linearGradient>").S("<radialGradient id=\"kcd\" cx=\"50%\" cy=\"50%\" r=\"50%\" fx=\"62%\" fy=\"64%\"><stop offset=\"0\" stop-color=\"#c47646\" stop-opacity=\"0\"/><stop offset=\"0.45\" stop-color=\"#e8a878\" stop-opacity=\"0.35\"/><stop offset=\"0.78\" stop-color=\"#ffd2a4\" stop-opacity=\"0.75\"/><stop offset=\"0.86\" stop-color=\"#8a4626\" stop-opacity=\"0.65\"/><stop offset=\"1\" stop-color=\"#5e2e14\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"kcr\" cx=\"35%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffe2bc\"/><stop offset=\"0.5\" stop-color=\"#c87a48\"/><stop offset=\"1\" stop-color=\"#6e3a1e\"/></radialGradient>").S("<linearGradient id=\"kcs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a4a28\"/><stop offset=\"0.4\" stop-color=\"#f2b482\"/><stop offset=\"0.7\" stop-color=\"#c47646\"/><stop offset=\"1\" stop-color=\"#7a3e20\"/></linearGradient>").S("<linearGradient id=\"kch\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd8a8\"/><stop offset=\"0.35\" stop-color=\"#e09460\"/><stop offset=\"0.7\" stop-color=\"#a85c32\"/><stop offset=\"1\" stop-color=\"#6e3a1e\"/></linearGradient>").S("<linearGradient id=\"kcg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffe0b0\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffe0b0\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#ffe0b0\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"kcg2\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd8a8\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#6e3a1e\" stop-opacity=\"0.3\"/></linearGradient>").End())), Lit(ref _sh[59], _ln[59], ((V)(0.06)), ((V)(0.14)), Add(Add(Call(capB_2630, V.Undef, board_3022, ((V)(1.3))), InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis3095, int _argc3088, V i_3094, V _a3091, V _a3092, V _a3093, V[] _rest3089) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(BB_2625) - 1.1) + (ToNum(i_3094) * 0.22)))))), "H80\" stroke=\"#2e2216\" stroke-width=\"0.06\" opacity=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc3044[264], ((V)("")))), Call(scf_2631, V.Undef, ((V)("kcb2")), ((V)(8D)), ((V)("#2e2216")), ((V)("#7a624a"))))));
return default;
}, 0, "", true));
kQtz_2639 = Call(memo_2629, V.Undef, ((V)("k81")), Fn((V _arrowThis3102, int _argc3096, V _a3098, V _a3099, V _a3100, V _a3101, V[] _rest3097) => {
MC[] _mc3136 = _mc;
V R_3103 = default;
JsStrBuf h_3104 = null;
V CL_3105 = default;
V PAL_3106 = default;
V vein_3107 = default;
V sv_3108 = default;
V half_3109 = default;
V stone_3110 = default;
double DX_3111 = 0;
double DY_3112 = 0;
double DW_3113 = 0;
double DH_3114 = 0;
V RCP_3115 = default;
V ic_3116 = default;
JsStrBuf pg_3117 = null;
V disp_3118 = default;
V board_3119 = default;
R_3103 = Call(rng_13, V.Undef, ((V)("kq81")));
h_3104 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"40\" height=\"56\" fill=\"#efe8db\"/>").S(string.Concat("<g clip-path=\"url(#kqh)\">", "")).V(Call(lblot_2633, V.Undef, ((V)("kq81")), ((V)(18D)), Arr(((V)("#f8f4ec")), ((V)("#e6dcc8")), ((V)("#f2ead8"))), ((V)(0.6)), ((V)(4D)), ((V)((-2D))), ((V)(58D)))).End());
CL_3105 = Arr(Arr(((V)(9D)), ((V)(8D)), ((V)(6D)), ((V)("a"))), Arr(((V)(27D)), ((V)(15D)), ((V)(5D)), ((V)("d"))), Arr(((V)(6D)), ((V)(29D)), ((V)(7D)), ((V)("d"))), Arr(((V)(22D)), ((V)(34D)), ((V)(4D)), ((V)("g"))), Arr(((V)(33D)), ((V)(42D)), ((V)(6D)), ((V)("a"))), Arr(((V)(12D)), ((V)(47D)), ((V)(5D)), ((V)("g"))), Arr(((V)(31D)), ((V)(4D)), ((V)(4D)), ((V)("g"))), Arr(((V)(17D)), ((V)(21D)), ((V)(3.4)), ((V)("a"))), Arr(((V)(37D)), ((V)(26D)), ((V)(3D)), ((V)("d"))), Arr(((V)(3D)), ((V)(52D)), ((V)(3.4)), ((V)("a"))));
PAL_3106 = Lit(ref _sh[61], _ln[61], Arr(((V)("#c48a4c")), ((V)("#d9a868")), ((V)("#a86a36")), ((V)("#e8c58e")), ((V)("#b47a40"))), Arr(((V)("#2b2724")), ((V)("#4f4740")), ((V)("#6d655c")), ((V)("#857b70")), ((V)("#3a332e"))), Arr(((V)("#8f877c")), ((V)("#b3aca0")), ((V)("#6e6760")), ((V)("#cfc8bc"))));
h_3104.S("<g filter=\"url(#wb2)\">").V(InvokeC(InvokeC(CL_3105, "map", ref _mc3136[265], Fn((V _arrowThis3135, int _argc3120, V _a3122, V _a3123, V _a3124, V _a3125, V[] _rest3121) => {
V x_3128 = default;
V y_3130 = default;
V r_3132 = default;
V t_3134 = default;
{ V _t3126 = ListOf(_a3122);
{ V _t3127 = GetIdx(_t3126, 0D);
x_3128 = _t3127; }
{ V _t3129 = GetIdx(_t3126, 1D);
y_3130 = _t3129; }
{ V _t3131 = GetIdx(_t3126, 2D);
r_3132 = _t3131; }
{ V _t3133 = GetIdx(_t3126, 3D);
t_3134 = _t3133; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_3128), "\" cy=\"", ToStr(y_3130), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_3132) * 1.5))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_3132) * 1.1))))), "\" fill=\"", (SEqS(t_3134, "a") ? "#e0b070" : (SEqS(t_3134, "d") ? "#a89e94" : "#cdc5b8")), "\" opacity=\"", NumStr((SEqS(t_3134, "a") ? 0.4 : 0.26)), "\"/>")));
}, 1, "", true)), "join", ref _mc3136[266], ((V)("")))).S("</g>");
vein_3107 = Fn((V _arrowThis3147, int _argc3137, V P_3143, V c_3144, V w_3145, V op_3146, V[] _rest3138) => {
MC[] _mc3156 = _mc;
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_3143, "map", ref _mc3156[267], Fn((V _arrowThis3155, int _argc3148, V p_3154, V _a3151, V _a3152, V _a3153, V[] _rest3149) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetI(p_3154, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(p_3154, 1))).End()));
}, 1, "", true)), "join", ref _mc3156[268], ((V)("L")))), "\" stroke=\"", ToStr(c_3144), "\" stroke-width=\"", ToStr(w_3145), "\" fill=\"none\" stroke-linejoin=\"round\" opacity=\"", ToStr(op_3146), "\"/>")));
}, 4, "", true);
sv_3108 = Fn((V _arrowThis3167, int _argc3157, V P_3163, V c_3164, V w_3165, V op_3166, V[] _rest3158) => {
JsStrBuf d_3168 = null;
d_3168 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(pt_30, V.Undef, GetI(P_3163, 0))).End());
{
double j_3169 = 0;
j_3169 = 1D;
while (true) {
if (!((j_3169 < (ToNum(GetLen(P_3163)) - 1D)))) break;
d_3168.S("Q").V(Call(pt_30, V.Undef, GetIdx(P_3163, j_3169))).S(" ").V(Call(pt_30, V.Undef, Arr(((V)((ToNum(Add(GetI(GetIdx(P_3163, j_3169), 0), GetI(GetIdx(P_3163, (j_3169 + 1D)), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetIdx(P_3163, j_3169), 1), GetI(GetIdx(P_3163, (j_3169 + 1D)), 1))) / 2D))))));
j_3169++;
}
}
return ((V)(string.Concat("<path d=\"", d_3168.Str, "L", ToStr(Call(pt_30, V.Undef, GetIdx(P_3163, (ToNum(GetLen(P_3163)) - 1D)))), "\" stroke=\"", ToStr(c_3164), "\" stroke-width=\"", ToStr(w_3165), "\" fill=\"none\" stroke-linecap=\"round\" opacity=\"", ToStr(op_3166), "\"/>")));
return default;
}, 4, "", true);
{
double i_3171 = 0;
i_3171 = 0D;
while (true) {
if (!((i_3171 < (ToNum(GetLen(CL_3105)) - 1D)))) break;
V A_3173 = default;
V B_3174 = default;
V P_3175 = default;
A_3173 = GetIdx(CL_3105, i_3171);
B_3174 = GetIdx(CL_3105, ((i_3171 + 3D) % ToNum(GetLen(CL_3105))));
P_3175 = Arr();
{
double j_3176 = 0;
j_3176 = 0D;
while (true) {
if (!((j_3176 <= 6D))) break;
double t_3178 = 0;
t_3178 = (j_3176 / 6D);
PushC(P_3175, ref _mc3136[269], Arr(Add(Add(GetI(A_3173, 0), ((V)(((ToNum(GetI(B_3174, 0)) - ToNum(GetI(A_3173, 0))) * t_3178)))), ((V)(((ToNum(Call(R_3103, V.Undef)) - 0.5) * 4D)))), Add(Add(GetI(A_3173, 1), ((V)(((ToNum(GetI(B_3174, 1)) - ToNum(GetI(A_3173, 1))) * t_3178)))), ((V)(((ToNum(Call(R_3103, V.Undef)) - 0.5) * 2.4))))));
j_3176++;
}
}
h_3104.S(string.Concat("<g filter=\"url(#wb1)\">", ToStr(Call(sv_3108, V.Undef, P_3175, ((V)("#cfc3ae")), ((V)(1.2)), ((V)(0.35)))), "</g>")).V(Call(sv_3108, V.Undef, P_3175, ((V)("#7a7064")), Call(f1_16, V.Undef, ((V)((0.08 + (ToNum(Call(R_3103, V.Undef)) * 0.14))))), ((V)(0.4)))).V(Call(sv_3108, V.Undef, InvokeC(P_3175, "map", ref _mc3136[270], FnTup((V _arrowThis3186, int _argc3179, V p_3185, V _a3182, V _a3183, V _a3184, V[] _rest3180) => {
return new Tup(Add(GetI(p_3185, 0), ((V)(0.25))), Add(GetI(p_3185, 1), ((V)(0.18))));
}, 1, "", true)), ((V)("#ffffff")), ((V)(0.1)), ((V)(0.55))));
i_3171++;
}
}
InvokeC(CL_3105, "forEach", ref _mc3136[275], Fn((V _arrowThis3202, int _argc3187, V _a3189, V _a3190, V _a3191, V _a3192, V[] _rest3188) => {
MC[] _mc3213 = _mc;
V C_3203 = default;
V cx_3195 = default;
V cy_3197 = default;
V r_3199 = default;
V t_3201 = default;
{ V _t3193 = ListOf(_a3189);
{ V _t3194 = GetIdx(_t3193, 0D);
cx_3195 = _t3194; }
{ V _t3196 = GetIdx(_t3193, 1D);
cy_3197 = _t3196; }
{ V _t3198 = GetIdx(_t3193, 2D);
r_3199 = _t3198; }
{ V _t3200 = GetIdx(_t3193, 3D);
t_3201 = _t3200; }
}
C_3203 = GetK(PAL_3106, t_3201);
h_3104.S("<g filter=\"url(#wb1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis3210, int _argc3204, V _a3206, V _a3207, V _a3208, V _a3209, V[] _rest3205) => {
double a_3211 = 0;
double d_3212 = 0;
a_3211 = ((ToNum(Call(R_3103, V.Undef)) * 2D) * PI_11);
d_3212 = (Pow(ToNum(Call(R_3103, V.Undef)), 0.7) * ToNum(r_3199));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(cx_3195, ((V)(((FdLibm.Cos(a_3211) * d_3212) * 1.3)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(cy_3197, ((V)((FdLibm.Sin(a_3211) * d_3212)))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_3103, V.Undef)) * 1.1)))))), "\" fill=\"", ToStr(GetIdx(C_3203, System.Math.Floor((ToNum(Call(R_3103, V.Undef)) * ToNum(GetLen(C_3203)))))), "\" opacity=\"0.35\"/>")));
return default;
}, 0, "", true)), "join", ref _mc3213[271], ((V)("")))).S("</g>");
h_3104.V(InvokeC(Call(rep_18, V.Undef, ((V)(Round((26D + (ToNum(r_3199) * 5D))))), Fn((V _arrowThis3220, int _argc3214, V _a3216, V _a3217, V _a3218, V _a3219, V[] _rest3215) => {
MC[] _mc3241 = _mc;
double a_3221 = 0;
double d_3222 = 0;
V x_3223 = default;
V y_3224 = default;
double sz_3225 = 0;
double nv_3226 = 0;
double a0_3227 = 0;
V P_3228 = default;
V c_3229 = default;
V d2_3230 = default;
a_3221 = ((ToNum(Call(R_3103, V.Undef)) * 2D) * PI_11);
d_3222 = (Pow(ToNum(Call(R_3103, V.Undef)), 0.65) * ToNum(r_3199));
x_3223 = Add(cx_3195, ((V)(((FdLibm.Cos(a_3221) * d_3222) * 1.3))));
y_3224 = Add(cy_3197, ((V)((FdLibm.Sin(a_3221) * d_3222))));
sz_3225 = (0.18 + (((ToNum(Call(R_3103, V.Undef)) * ToNum(Call(R_3103, V.Undef))) * (0.5 + (ToNum(r_3199) * 0.11))) * (1.2 - ((d_3222 / ToNum(r_3199)) * 0.6))));
nv_3226 = (4D + System.Math.Floor((ToNum(Call(R_3103, V.Undef)) * 3D)));
a0_3227 = (ToNum(Call(R_3103, V.Undef)) * PI_11);
P_3228 = Call(rep_18, V.Undef, ((V)(nv_3226)), FnTup((V _arrowThis3238, int _argc3231, V k_3237, V _a3234, V _a3235, V _a3236, V[] _rest3232) => {
double aa_3239 = 0;
double rr_3240 = 0;
aa_3239 = ((a0_3227 + (((ToNum(k_3237) / nv_3226) * 2D) * PI_11)) + ((ToNum(Call(R_3103, V.Undef)) - 0.5) * 0.6));
rr_3240 = (sz_3225 * (0.55 + (ToNum(Call(R_3103, V.Undef)) * 0.6)));
return new Tup(Add(x_3223, ((V)(((FdLibm.Cos(aa_3239) * rr_3240) * 1.25)))), Add(y_3224, ((V)((FdLibm.Sin(aa_3239) * rr_3240)))));
return default;
}, 1, "", true));
c_3229 = GetIdx(C_3203, System.Math.Floor((ToNum(Call(R_3103, V.Undef)) * ToNum(GetLen(C_3203)))));
d2_3230 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_3228, "map", ref _mc3241[272], pt_30), "join", ref _mc3241[273], ((V)("L")))).S("Z").End()));
return ((V)(string.Concat((LtN(Call(R_3103, V.Undef), 0.22) ? string.Concat("<path d=\"", ToStr(d2_3230), "\" fill=\"#fbf8f0\" opacity=\"0.7\"/>") : string.Concat("<path d=\"", ToStr(d2_3230), "\" fill=\"", ToStr(c_3229), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 + (ToNum(Call(R_3103, V.Undef)) * 0.4)))))), "\"/>")), string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, GetI(P_3228, 0))), "L", ToStr(Call(pt_30, V.Undef, GetI(P_3228, 1))), "\" stroke=\"", ToStr(Call(shade_10, V.Undef, c_3229, ((V)(1.45)))), "\" stroke-width=\"0.08\" opacity=\"0.6\"/>"), (LtN(Call(R_3103, V.Undef), 0.2) ? string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_3223)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_3224)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((sz_3225 * 0.18))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/>") : ""))));
return default;
}, 0, "", true)), "join", ref _mc3213[274], ((V)(""))));
return default;
}, 1, "", true));
h_3104.V(InvokeC(Call(rep_18, V.Undef, ((V)(120D)), Fn((V _arrowThis3248, int _argc3242, V _a3244, V _a3245, V _a3246, V _a3247, V[] _rest3243) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_3103, V.Undef)) * 40D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_3103, V.Undef)) * 56D))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.06 + (ToNum(Call(R_3103, V.Undef)) * 0.14)))))), "\" fill=\"", (LtN(Call(R_3103, V.Undef), 0.6) ? "#3a332e" : "#c48a4c"), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_3103, V.Undef)) * 0.4)))))), "\"/>")));
}, 0, "", true)), "join", ref _mc3136[276], ((V)("")))).S("</g>");
half_3109 = ((V)(string.Concat("<g id=\"kqH\">", h_3104.Str, "</g>")));
stone_3110 = ((V)(JsStrBuf.Begin().V(half_3109).S("<use href=\"#kqH\" transform=\"translate(80 0) scale(-1 1)\"/>").S(string.Concat("<rect width=\"80\" height=\"56\" fill=\"url(#kqg)\" opacity=\"0.5\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.35;0.7;0.35")), ((V)(9D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</rect><rect width=\"80\" height=\"56\" fill=\"url(#kqs)\"/>")).V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(40D)), ((V)(80D))), "map", ref _mc3136[277], Fn((V _arrowThis3256, int _argc3249, V x_3255, V _a3252, V _a3253, V _a3254, V[] _rest3250) => {
return ((V)(string.Concat("<rect x=\"", NumStr((ToNum(x_3255) - 0.22)), "\" width=\"0.44\" height=\"56\" fill=\"url(#kqb)\"/>")));
}, 1, "", true)), "join", ref _mc3136[278], ((V)("")))).End()));
DX_3111 = 29D;
DY_3112 = 19.4;
DW_3113 = 22D;
DH_3114 = 13D;
RCP_3115 = Arr(Arr(((V)("Honey Cake")), ((V)("Step 2 of 5")), ((V)("#f0c46a"))), Arr(((V)("Lemon Pasta")), ((V)("Step 3 of 4")), ((V)("#f3e27a"))), Arr(((V)("Berry Tart")), ((V)("Step 1 of 6")), ((V)("#e88a9a"))));
ic_3116 = Arr(((V)(string.Concat("<ellipse cx=\"0\" cy=\"0.6\" rx=\"2.1\" ry=\"1\" fill=\"none\" stroke=\"#f2d9a0\" stroke-width=\"0.22\"/><path d=\"M-2.1 0.6Q-2 2.6 0 2.8Q2 2.6 2.1 0.6\" fill=\"none\" stroke=\"#f2d9a0\" stroke-width=\"0.22\"/><path d=\"M-0.6 -1.8l0.8 2.2M0.8 -2l-0.4 2.4\" stroke=\"#f0c46a\" stroke-width=\"0.2\"/>", ""))), ((V)(string.Concat("<circle r=\"2.1\" fill=\"none\" stroke=\"#f2d9a0\" stroke-width=\"0.22\"/><path d=\"M-1.2 -0.4q0.6 -0.8 1.2 0t1.2 0M-1.3 0.6q0.6 -0.8 1.2 0t1.2 0\" stroke=\"#f3e27a\" stroke-width=\"0.2\" fill=\"none\"/>", ""))), ((V)(string.Concat("<path d=\"M-2.2 0.4H2.2L1.6 2.2H-1.6Z\" fill=\"none\" stroke=\"#f2d9a0\" stroke-width=\"0.22\"/><circle cx=\"-0.9\" cy=\"-0.2\" r=\"0.5\" fill=\"#e88a9a\"/><circle cx=\"0.3\" cy=\"-0.5\" r=\"0.5\" fill=\"#d0607a\"/><circle cx=\"1.2\" cy=\"-0.1\" r=\"0.45\" fill=\"#e88a9a\"/>", ""))));
pg_3117 = new JsStrBuf("");
InvokeC(RCP_3115, "forEach", ref _mc3136[281], Fn((V _arrowThis3271, int _argc3257, V _a3259, V i_3263, V _a3261, V _a3262, V[] _rest3258) => {
MC[] _mc3273 = _mc;
V ov_3272 = default;
V t_3266 = default;
V st_3268 = default;
V c_3270 = default;
{ V _t3264 = ListOf(_a3259);
{ V _t3265 = GetIdx(_t3264, 0D);
t_3266 = _t3265; }
{ V _t3267 = GetIdx(_t3264, 1D);
st_3268 = _t3267; }
{ V _t3269 = GetIdx(_t3264, 2D);
c_3270 = _t3269; }
}
ov_3272 = GetK(Arr(((V)("1;1;0;0;0;0;1")), ((V)("0;0;1;1;0;0;0")), ((V)("0;0;0;0;1;1;0"))), i_3263);
pg_3117.S(string.Concat("<g opacity=\"", NumStr((Truthy(i_3263) ? 0D : 1D)), "\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ov_3272, ((V)(30D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.3;0.333;0.633;0.667;0.967;1\"")))), "<g transform=\"translate(", NumStr((DX_3111 + 3.6)), " ", NumStr((DY_3112 + 4.6)), ")\">", ToStr(GetK(ic_3116, i_3263)), "</g><text x=\"", NumStr((DX_3111 + 7D)), "\" y=\"", NumStr((DY_3112 + 3.8)), "\" font-family=\"Georgia,'Times New Roman',serif\" font-size=\"2\" fill=\"#f6e4b8\" font-style=\"italic\">", ToStr(t_3266), "</text><text x=\"", NumStr((DX_3111 + 7D)), "\" y=\"", NumStr((DY_3112 + 5.6)), "\" font-family=\"Arial,Helvetica,sans-serif\" font-size=\"0.9\" fill=\"#c9b48a\" letter-spacing=\"0.08\">", ToStr(InvokeC(st_3268, "toUpperCase", ref _mc3273[279])), "</text>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis3281, int _argc3274, V k_3280, V _a3277, V _a3278, V _a3279, V[] _rest3275) => {
return ((V)(string.Concat("<circle cx=\"", NumStr((DX_3111 + 7.3)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(((DY_3112 + 7.2) + (ToNum(k_3280) * 1.15)))))), "\" r=\"0.2\" fill=\"", ToStr(c_3270), "\"/><rect x=\"", NumStr((DX_3111 + 8D)), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(((DY_3112 + 6.95) + (ToNum(k_3280) * 1.15)))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((5D + (((ToNum(k_3280) * 7D) + (ToNum(i_3263) * 3D)) % 6D)))))), "\" height=\"0.45\" rx=\"0.22\" fill=\"#e9d6aa\" opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _mc3273[280], ((V)("")))).S(string.Concat("<rect x=\"", NumStr((DX_3111 + 1.4)), "\" y=\"", NumStr(((DY_3112 + DH_3114) - 1.6)), "\" width=\"", NumStr((DW_3113 - 2.8)), "\" height=\"0.35\" rx=\"0.17\" fill=\"#ffffff\" opacity=\"0.12\"/><rect x=\"", NumStr((DX_3111 + 1.4)), "\" y=\"", NumStr(((DY_3112 + DH_3114) - 1.6)), "\" width=\"1\" height=\"0.35\" rx=\"0.17\" fill=\"", ToStr(c_3270), "\">", ToStr(Call(an_14, V.Undef, ((V)("width")), ((V)(string.Concat("1;", NumStr((DW_3113 - 2.8))))), ((V)(10D)), ((V)((ToNum(i_3263) * 10D))))), "</rect></g>"));
return default;
}, 2, "", true));
disp_3118 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", NumStr((DX_3111 - 0.5)), "\" y=\"", NumStr((DY_3112 - 0.5)), "\" width=\"", NumStr((DW_3113 + 1D)), "\" height=\"", NumStr((DH_3114 + 1D)), "\" rx=\"0.9\" fill=\"#000000\" opacity=\"0.3\" filter=\"url(#wb1)\"/><rect x=\"", NumStr((DX_3111 - 0.25)), "\" y=\"", NumStr((DY_3112 - 0.25)), "\" width=\"", NumStr((DW_3113 + 0.5)), "\" height=\"", NumStr((DH_3114 + 0.5)), "\" rx=\"0.8\" fill=\"url(#kqb)\"/><rect x=\"", NumStr(DX_3111), "\" y=\"", NumStr(DY_3112), "\" width=\"", NumStr(DW_3113), "\" height=\"", NumStr(DH_3114), "\" rx=\"0.6\" fill=\"#17130e\"/><rect x=\"", NumStr(DX_3111), "\" y=\"", NumStr(DY_3112), "\" width=\"", NumStr(DW_3113), "\" height=\"", NumStr(DH_3114), "\" rx=\"0.6\" fill=\"url(#kqd)\"/>")).S(pg_3117.Str).S(string.Concat("<g transform=\"translate(", NumStr(((DX_3111 + DW_3113) - 2.4)), " ", NumStr((DY_3112 + 2.4)), ")\"><circle r=\"1.3\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.2\" opacity=\"0.15\"/><circle r=\"1.3\" fill=\"none\" stroke=\"#f0c46a\" stroke-width=\"0.22\" stroke-dasharray=\"8.17\" stroke-dashoffset=\"0\" transform=\"rotate(-90)\">", ToStr(Call(an_14, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;8.17")), ((V)(10D)))), "</circle><text y=\"0.32\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-size=\"0.85\" fill=\"#f6e4b8\">12</text></g>")).S(string.Concat("<circle cx=\"", NumStr((DX_3111 + 15D)), "\" cy=\"", NumStr((DY_3112 + 9D)), "\" r=\"0.4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.16\" opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("r")), ((V)("0.4;0.4;3")), ((V)(10D)), ((V)(9.4)), ((V)(" keyTimes=\"0;0.9;1\"")))), ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;0.6;0")), ((V)(10D)), ((V)(9.4)), ((V)(" keyTimes=\"0;0.9;0.92;1\"")))), "</circle>")).S(string.Concat("<path d=\"M", NumStr((DX_3111 + 0.6)), " ", NumStr((DY_3112 + 0.6)), "H", NumStr((DX_3111 + 9D)), "L", NumStr((DX_3111 + 4D)), " ", NumStr(((DY_3112 + DH_3114) - 0.6)), "H", NumStr((DX_3111 + 0.6)), "Z\" fill=\"#ffffff\" opacity=\"0.06\"/>")).S(string.Concat("<g filter=\"url(#wb2)\"><rect x=\"", NumStr((DX_3111 - 1.5)), "\" y=\"", NumStr((DY_3112 + DH_3114)), "\" width=\"", NumStr((DW_3113 + 3D)), "\" height=\"2.4\" fill=\"#ffd89a\" opacity=\"0.2\"/></g>")).End()));
board_3119 = ((V)("#7c5c30"));
return Lit(ref _sh[63], _ln[63], stone_3110, disp_3118, stone_3110, stone_3110, board_3119, ((V)(string.Concat("<clipPath id=\"kqh\"><rect width=\"40\" height=\"56\"/></clipPath><radialGradient id=\"kqg\" cx=\"50%\" cy=\"45%\" r=\"65%\"><stop offset=\"0\" stop-color=\"#fff2d0\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe2a8\" stop-opacity=\"0\"/></radialGradient>", "<linearGradient id=\"kqs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.14\"/><stop offset=\"0.4\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#5a4020\" stop-opacity=\"0.08\"/></linearGradient>", "<linearGradient id=\"kqb\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.4\" stop-color=\"#d8ac58\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient>", "<linearGradient id=\"kqd\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2c1a\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0\"/></linearGradient>"))), Lit(ref _sh[62], _ln[62], ((V)(0.04)), ((V)(0.1)), ((V)(JsStrBuf.Begin().S(string.Concat("<rect y=\"", ToStr(BB_2625), "\" width=\"80\" height=\"0.4\" fill=\"#f2d58a\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, Add(BB_2625, ((V)(0.4))))), "\" width=\"80\" height=\"0.3\" fill=\"#fff0c0\" opacity=\"0.7\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis3289, int _argc3282, V i_3288, V _a3285, V _a3286, V _a3287, V[] _rest3283) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(i_3288) * 5D) + 1D))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(BB_2625, ((V)(1D))))), "\" width=\"3\" height=\"0.9\" rx=\"0.2\" fill=\"#5a3e1a\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc3136[282], ((V)("")))).S(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((56D - 0.4))))), "\" width=\"80\" height=\"0.4\" fill=\"#ffe2a0\" opacity=\"0.6\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;0.75;0.45")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</rect>")).End()))));
return default;
}, 0, "", true));
Object_assign(SURF12_2626, Lit(ref _sh[64], _ln[64], kDry_2635, kVinyl_2636, kHerr_2637, kCop_2638, kQtz_2639));
draw27w_2640 = GetC(RD_8, "draw", ref _ic1450[342]);
SetC(RD_8, "draw", Fn((V _arrowThis3298, int _argc3290, V r_3296, V o_3297, V _a3294, V _a3295, V[] _rest3291) => {
MC[] _mc3307 = _mc;
IC[] _ic3300 = _ic;
V res_3299 = default;
res_3299 = Call(draw27w_2640, V.Undef, r_3296, o_3297);
if (Truthy(((((!(Truthy(res_3299)) || !(Truthy(GetC(res_3299, "tile", ref _ic3300[343])))) || !(Truthy(GetC(r_3296, "s12", ref _ic3300[344])))) ? V.True : V.False) is var _t3301 && Truthy(_t3301) ? _t3301 : GetC(res_3299, "_one", ref _ic3300[345])))) {
return res_3299;
}
try {
V f_3302 = default;
V S_3303 = default;
f_3302 = GetK(SURF12_2626, GetC(r_3296, "s12", ref _ic3300[346]));
S_3303 = (f_3302 is var _t3304 && !Truthy(_t3304) ? _t3304 : Call(f_3302, V.Undef));
if (Truthy((S_3303 is var _t3305 && !Truthy(_t3305) ? _t3305 : GetC(S_3303, "one", ref _ic3300[347])))) {
V M_3306 = default;
SetC(res_3299, "_one", ((V)(1D)), ref _ic3300[348]);
M_3306 = (GetK(WMEMO27_88, ((V)(JsStrBuf.Begin().V(GetC(r_3296, "s12", ref _ic3300[349])).S("|one").End()))) is var _t3310 && Truthy(_t3310) ? _t3310 : SetK(WMEMO27_88, ((V)(JsStrBuf.Begin().V(GetC(r_3296, "s12", ref _ic3300[362])).S("|one").End())), Lit(ref _sh[67], _ln[67], ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic3300[356]), V.Undef, InvokeC(RD_8, "svgDoc", ref _mc3307[286], ((V)("0 0 80 56")), Arr(), InvokeC(GetC(RD_8, "H12", ref _ic3300[355]), "tile", ref _mc3307[285], Object_assign(NewObj(0).V, S_3303, Lit(ref _sh[66], _ln[66], Add(GetC(S_3303, "mat", ref _ic3300[353]), GetC(S_3303, "one", ref _ic3300[354])))))))).End())), ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic3300[361]), V.Undef, ((V)(JsStrBuf.Begin().S("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 80 56\" preserveAspectRatio=\"none\"><defs><filter id=\"wb2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.3\"/></filter><filter id=\"wb1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.45\"/></filter>").V((GetC(S_3303, "defs", ref _ic3300[359]) is var _t3309 && Truthy(_t3309) ? _t3309 : ((V)("")))).S("</defs>").V(GetC(S_3303, "one", ref _ic3300[360])).S("</svg>").End())))).End())))));
SetC(res_3299, "src", GetC(M_3306, "card", ref _ic3300[363]), ref _ic3300[364]);
SetC(res_3299, "wallOne", GetC(M_3306, "one", ref _ic3300[365]), ref _ic3300[366]);
}
} catch (System.Exception _ex3311) {
V e_3312 = default;
e_3312 = Caught(_ex3311);
InvokeC(GV("console", ref _ic3300[368]), "warn", ref _mc3307[287], ((V)("reno plus27 wallOne")), GetC(r_3296, "id", ref _ic3300[367]), e_3312);
}
return res_3299;
return default;
}, 2, "", true), ref _ic1450[369]);
}
{
V WIN_3313 = default;
V WDEF_3314 = default;
V bev_3315 = default;
V ring_3316 = default;
V reveal_3317 = default;
V sill_3318 = default;
V cloud_3319 = default;
V drift_3320 = default;
V sway_3321 = default;
V tree_3322 = default;
V glassRef_3323 = default;
V pot_3324 = default;
V HB_3325 = default;
V herb_3326 = default;
V lblotW_3327 = default;
lblotW_3327 = Fn((V _self3328, int _argc3329, V R_3335, V _a3332, V _a3333, V _a3334, V[] _rest3330) => {
MC[] _mc3343 = _mc;
if (_self3328.IsNullish) _self3328 = GlobalV;
return ((V)(JsStrBuf.Begin().S("<g filter=\"url(#b1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis3342, int _argc3336, V _a3338, V _a3339, V _a3340, V _a3341, V[] _rest3337) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)(((-24D) + (ToNum(Call(R_3335, V.Undef)) * 48D)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-27D) + (ToNum(Call(R_3335, V.Undef)) * 18D)))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((1D + (ToNum(Call(R_3335, V.Undef)) * 2.4)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, Add(((V)(0.6)), Call(R_3335, V.Undef)))).S("\" fill=\"#8a4a20\" opacity=\"0.28\"/>").End()));
}, 0, "", true)), "join", ref _mc3343[288], ((V)("")))).S("</g>").S("<path d=\"M-6 -20.4q0.8 -0.6 1.4 0.2t1.2 0.4M10 -12.8q0.6 0.8 1.4 0\" stroke=\"#3a2a1a\" stroke-width=\"0.14\" fill=\"none\"/><ellipse cx=\"-4.8\" cy=\"-20\" rx=\"1.2\" ry=\"0.9\" fill=\"#1e1a14\" opacity=\"0.5\"/>").End()));
return default;
}, 1, "lblotW", false);
WIN_3313 = GetC(GetC(RD_8, "H19", ref _ic1450[370]), "WIN19", ref _ic1450[371]);
WDEF_3314 = ((V)(string.Concat("<filter id=\"b1\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.6\"/></filter><filter id=\"b2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter>", "<linearGradient id=\"gref\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.22\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0.02\"/><stop offset=\"0.6\" stop-color=\"#ffffff\" stop-opacity=\"0.1\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>", "<linearGradient id=\"tc\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8e4426\"/><stop offset=\"0.35\" stop-color=\"#d4804e\"/><stop offset=\"0.6\" stop-color=\"#c06a3e\"/><stop offset=\"1\" stop-color=\"#7e3a20\"/></linearGradient>")));
bev_3315 = Fn((V _arrowThis3356, int _argc3344, V x_3350, V y_3351, V w_3352, V h_3353, V[] _rest3345) => {
V c_3354 = default;
V t_3355 = default;
c_3354 = (_argc3344 > 4 ? _rest3345[0] : V.Undef);
t_3355 = (_argc3344 > 5 ? _rest3345[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_16, V.Undef, x_3350)).S("\" y=\"").V(Call(f1_16, V.Undef, y_3351)).S("\" width=\"").V(Call(f1_16, V.Undef, w_3352)).S("\" height=\"").V(Call(f1_16, V.Undef, h_3353)).S("\" fill=\"").V(c_3354).S("\"/><path d=\"M").V(Call(f1_16, V.Undef, x_3350)).S(" ").V(Call(f1_16, V.Undef, y_3351)).S("h").V(Call(f1_16, V.Undef, w_3352)).S("l").N((-ToNum(t_3355))).S(" ").V(t_3355).S("h").V(Call(f1_16, V.Undef, ((V)((-(ToNum(w_3352) - (2D * ToNum(t_3355)))))))).S("v").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3353) - (2D * ToNum(t_3355))))))).S("l").N((-ToNum(t_3355))).S(" ").V(t_3355).S("Z\" fill=\"#ffffff\" opacity=\"0.38\"/><path d=\"M").V(Call(f1_16, V.Undef, Add(x_3350, w_3352))).S(" ").V(Call(f1_16, V.Undef, Add(y_3351, h_3353))).S("h").V(Call(f1_16, V.Undef, ((V)((-ToNum(w_3352)))))).S("l").V(t_3355).S(" ").N((-ToNum(t_3355))).S("h").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3352) - (2D * ToNum(t_3355))))))).S("v").V(Call(f1_16, V.Undef, ((V)((-(ToNum(h_3353) - (2D * ToNum(t_3355)))))))).S("l").V(t_3355).S(" ").N((-ToNum(t_3355))).S("Z\" fill=\"#000000\" opacity=\"0.2\"/>").End()));
}, 6, "", true);
ring_3316 = Fn((V _arrowThis3370, int _argc3357, V x0_3363, V y0_3364, V x1_3365, V y1_3366, V[] _rest3358) => {
V t_3367 = default;
V c_3368 = default;
V e_3369 = default;
t_3367 = (_argc3357 > 4 ? _rest3358[0] : V.Undef);
c_3368 = (_argc3357 > 5 ? _rest3358[1] : V.Undef);
e_3369 = (_argc3357 > 6 ? _rest3358[2] : V.Undef);
return Add(Add(Add(Call(bev_3315, V.Undef, x0_3363, y0_3364, ((V)((ToNum(x1_3365) - ToNum(x0_3363)))), t_3367, c_3368, e_3369), Call(bev_3315, V.Undef, x0_3363, ((V)((ToNum(y1_3366) - ToNum(t_3367)))), ((V)((ToNum(x1_3365) - ToNum(x0_3363)))), t_3367, c_3368, e_3369)), Call(bev_3315, V.Undef, x0_3363, Add(y0_3364, t_3367), t_3367, ((V)(((ToNum(y1_3366) - ToNum(y0_3364)) - (2D * ToNum(t_3367))))), c_3368, e_3369)), Call(bev_3315, V.Undef, ((V)((ToNum(x1_3365) - ToNum(t_3367)))), Add(y0_3364, t_3367), t_3367, ((V)(((ToNum(y1_3366) - ToNum(y0_3364)) - (2D * ToNum(t_3367))))), c_3368, e_3369));
}, 7, "", true);
reveal_3317 = Fn((V _arrowThis3383, int _argc3371, V x0_3377, V y0_3378, V x1_3379, V y1_3380, V[] _rest3372) => {
V d_3381 = default;
V c_3382 = default;
d_3381 = (_argc3371 > 4 ? _rest3372[0] : V.Undef);
c_3382 = (_argc3371 > 5 ? _rest3372[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(x0_3377).S(" ").V(y0_3378).S("H").V(x1_3379).S("L").N((ToNum(x1_3379) - ToNum(d_3381))).S(" ").V(Add(y0_3378, d_3381)).S("H").V(Add(x0_3377, d_3381)).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3382, ((V)(0.62)))).S("\"/><path d=\"M").V(x0_3377).S(" ").V(y0_3378).S("L").V(Add(x0_3377, d_3381)).S(" ").V(Add(y0_3378, d_3381)).S("V").N((ToNum(y1_3380) - ToNum(d_3381))).S("L").V(x0_3377).S(" ").V(y1_3380).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3382, ((V)(0.78)))).S("\"/><path d=\"M").V(x1_3379).S(" ").V(y0_3378).S("V").V(y1_3380).S("L").N((ToNum(x1_3379) - ToNum(d_3381))).S(" ").N((ToNum(y1_3380) - ToNum(d_3381))).S("V").V(Add(y0_3378, d_3381)).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3382, ((V)(0.95)))).S("\"/><path d=\"M").V(x0_3377).S(" ").V(y1_3380).S("L").V(Add(x0_3377, d_3381)).S(" ").N((ToNum(y1_3380) - ToNum(d_3381))).S("H").N((ToNum(x1_3379) - ToNum(d_3381))).S("L").V(x1_3379).S(" ").V(y1_3380).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3382, ((V)(1.06)))).S("\"/>").End()));
}, 6, "", true);
sill_3318 = Fn((V _arrowThis3395, int _argc3384, V x0_3390, V x1_3391, V y_3392, V c_3393, V[] _rest3385) => {
V d_3394 = default;
d_3394 = (_argc3384 > 4 ? _rest3385[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(x0_3390).S("\" y=\"").V(Add(y_3392, ((V)(2.6)))).S("\" width=\"").N((ToNum(x1_3391) - ToNum(x0_3390))).S("\" height=\"2\" fill=\"#000000\" opacity=\"0.22\" filter=\"url(#b1)\"/><path d=\"M").V(Add(x0_3390, d_3394)).S(" ").N((ToNum(y_3392) - ToNum(d_3394))).S("H").N((ToNum(x1_3391) - ToNum(d_3394))).S("L").V(x1_3391).S(" ").V(y_3392).S("H").V(x0_3390).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3393, ((V)(1.08)))).S("\"/><rect x=\"").V(x0_3390).S("\" y=\"").V(y_3392).S("\" width=\"").N((ToNum(x1_3391) - ToNum(x0_3390))).S("\" height=\"3\" fill=\"").V(c_3393).S("\"/><rect x=\"").V(x0_3390).S("\" y=\"").V(y_3392).S("\" width=\"").N((ToNum(x1_3391) - ToNum(x0_3390))).S("\" height=\"0.4\" fill=\"#ffffff\" opacity=\"0.5\"/><rect x=\"").V(x0_3390).S("\" y=\"").V(Add(y_3392, ((V)(2.6)))).S("\" width=\"").N((ToNum(x1_3391) - ToNum(x0_3390))).S("\" height=\"0.4\" fill=\"#000000\" opacity=\"0.2\"/>").End()));
}, 5, "", true);
cloud_3319 = Fn((V _arrowThis3406, int _argc3396, V x_3402, V y_3403, V k_3404, V c_3405, V[] _rest3397) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_16, V.Undef, x_3402)).S(" ").V(Call(f1_16, V.Undef, y_3403)).S(") scale(").V(Call(n4_17, V.Undef, k_3404)).S(")\"><ellipse cx=\"0.6\" cy=\"1.4\" rx=\"7\" ry=\"2.2\" fill=\"").V(Call(shade_10, V.Undef, c_3405, ((V)(0.86)))).S("\"/><ellipse rx=\"7\" ry=\"2.6\" fill=\"").V(c_3405).S("\"/><circle cx=\"-3\" cy=\"-1.6\" r=\"3\" fill=\"").V(c_3405).S("\"/><circle cx=\"1.4\" cy=\"-2.8\" r=\"3.8\" fill=\"").V(c_3405).S("\"/><circle cx=\"4.8\" cy=\"-0.9\" r=\"2.5\" fill=\"").V(c_3405).S("\"/><circle cx=\"0.4\" cy=\"-3.6\" r=\"1.6\" fill=\"#ffffff\" opacity=\"0.6\"/></g>").End()));
}, 4, "", true);
drift_3320 = Fn((V _arrowThis3416, int _argc3407, V q_3413, V w_3414, V d_3415, V _a3412, V[] _rest3408) => {
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(Call(f1_16, V.Undef, w_3414)).S(" 0").End())), d_3415)).V(q_3413).S("<g transform=\"translate(").V(Call(f1_16, V.Undef, ((V)((-ToNum(w_3414)))))).S(" 0)\">").V(q_3413).S("</g></g>").End()));
}, 3, "", true);
sway_3321 = Fn((V _arrowThis3430, int _argc3417, V x_3423, V y_3424, V k_3425, V a_3426, V[] _rest3418) => {
V d_3427 = default;
V ph_3428 = default;
V inner_3429 = default;
d_3427 = (_argc3417 > 4 ? _rest3418[0] : V.Undef);
ph_3428 = (_argc3417 > 5 ? _rest3418[1] : V.Undef);
inner_3429 = (_argc3417 > 6 ? _rest3418[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_16, V.Undef, x_3423)).S(" ").V(Call(f1_16, V.Undef, y_3424)).S(") scale(").V(Call(n4_17, V.Undef, k_3425)).S(")\"><g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N((-ToNum(a_3426))).S(" 0 0;").V(a_3426).S(" 0 0;").N((-ToNum(a_3426))).S(" 0 0").End())), d_3427, ((V)((-ToNum(ph_3428)))), Call(SPL_15, V.Undef, ((V)(2D))))).V(inner_3429).S("</g></g>").End()));
}, 7, "", true);
tree_3322 = Fn((V _arrowThis3442, int _argc3431, V x_3437, V y_3438, V k_3439, V c_3440, V[] _rest3432) => {
V ph_3441 = default;
ph_3441 = (_argc3431 > 4 ? _rest3432[0] : V.Undef);
return Add(Call(sway_3321, V.Undef, x_3437, y_3438, k_3439, ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)("<path d=\"M-1 0L-0.7 -10H0.7L1 0Z\" fill=\"#6a4a2e\"/>"))), Call(sway_3321, V.Undef, x_3437, ((V)((ToNum(y_3438) - (8D * ToNum(k_3439))))), k_3439, ((V)(2.5)), Add(((V)(5D)), ph_3441), ph_3441, ((V)(JsStrBuf.Begin().S("<circle cx=\"-3.6\" cy=\"-3\" r=\"4.6\" fill=\"").V(Call(shade_10, V.Undef, c_3440, ((V)(0.85)))).S("\"/><circle cx=\"3.4\" cy=\"-3.6\" r=\"4.4\" fill=\"").V(Call(shade_10, V.Undef, c_3440, ((V)(0.9)))).S("\"/><circle cy=\"-7\" r=\"5.4\" fill=\"").V(c_3440).S("\"/><circle cx=\"-1.6\" cy=\"-8.6\" r=\"2.2\" fill=\"").V(Call(shade_10, V.Undef, c_3440, ((V)(1.2)))).S("\"/><circle cx=\"2.6\" cy=\"-5\" r=\"1.8\" fill=\"").V(Call(shade_10, V.Undef, c_3440, ((V)(1.12)))).S("\"/>").End()))));
}, 5, "", true);
glassRef_3323 = Fn((V _arrowThis3453, int _argc3443, V x_3449, V y_3450, V w_3451, V h_3452, V[] _rest3444) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(x_3449).S("\" y=\"").V(y_3450).S("\" width=\"").V(w_3451).S("\" height=\"").V(h_3452).S("\" fill=\"url(#gref)\"/><path d=\"M").V(Call(f1_16, V.Undef, Add(x_3449, ((V)((ToNum(w_3451) * 0.2)))))).S(" ").V(y_3450).S("L").V(Call(f1_16, V.Undef, Add(x_3449, ((V)((ToNum(w_3451) * 0.05)))))).S(" ").V(Add(y_3450, h_3452)).S("H").V(Call(f1_16, V.Undef, Add(x_3449, ((V)((ToNum(w_3451) * 0.12)))))).S("L").V(Call(f1_16, V.Undef, Add(x_3449, ((V)((ToNum(w_3451) * 0.27)))))).S(" ").V(y_3450).S("Z\" fill=\"#ffffff\" opacity=\"0.08\"/>").End()));
}, 4, "", true);
pot_3324 = Fn((V _arrowThis3465, int _argc3454, V x_3460, V y_3461, V w_3462, V h_3463, V[] _rest3455) => {
double t_3466 = 0;
V rim_3464 = default;
rim_3464 = (_argc3454 > 4 ? _rest3455[0] : V.Undef);
t_3466 = (ToNum(w_3462) * 0.8);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, x_3460)).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3461, h_3463))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3462) * 0.55))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3462) * 0.12))))).S("\" fill=\"#000000\" opacity=\"0.28\" filter=\"url(#b1)\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3460) - (ToNum(w_3462) / 2D)))))).S(" ").V(Call(f1_16, V.Undef, y_3461)).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3460) - (t_3466 / 2D)))))).S(" ").V(Call(f1_16, V.Undef, Add(y_3461, h_3463))).S("H").V(Call(f1_16, V.Undef, Add(x_3460, ((V)((t_3466 / 2D)))))).S("L").V(Call(f1_16, V.Undef, Add(x_3460, ((V)((ToNum(w_3462) / 2D)))))).S(" ").V(Call(f1_16, V.Undef, y_3461)).S("Z\" fill=\"url(#tc)\"/>").S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(x_3460) - (ToNum(w_3462) / 2D)) - (ToNum(w_3462) * 0.06)))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3461) - (ToNum(h_3463) * 0.2)))))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3462) * 1.12))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3463) * 0.24))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3462) * 0.04))))).S("\" fill=\"").V((rim_3464 is var _t3467 && Truthy(_t3467) ? _t3467 : ((V)("#c8744a")))).S("\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(x_3460) - (ToNum(w_3462) / 2D)) - (ToNum(w_3462) * 0.06)))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3461) - (ToNum(h_3463) * 0.2)))))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3462) * 1.12))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3463) * 0.06))))).S("\" fill=\"#f0b088\" opacity=\"0.7\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3460) - (ToNum(w_3462) / 2D)))))).S("\" y=\"").V(Call(f1_16, V.Undef, Add(y_3461, ((V)((ToNum(h_3463) * 0.04)))))).S("\" width=\"").V(Call(f1_16, V.Undef, w_3462)).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3463) * 0.08))))).S("\" fill=\"#000000\" opacity=\"0.18\"/>").S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3460) - (ToNum(w_3462) * 0.18)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3461, ((V)((ToNum(h_3463) * 0.55)))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3462) * 0.08))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3463) * 0.25))))).S("\" fill=\"#f4b890\" opacity=\"0.35\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, Add(x_3460, ((V)((ToNum(w_3462) * 0.2)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3461, ((V)((ToNum(h_3463) * 0.7)))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3462) * 0.12))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3463) * 0.12))))).S("\" fill=\"#e8e4d4\" opacity=\"0.25\"/>").End()));
return default;
}, 5, "", true);
HB_3325 = Lit(ref _sh[68], _ln[68], Fn((V _arrowThis3474, int _argc3468, V _a3470, V _a3471, V _a3472, V _a3473, V[] _rest3469) => {
MC[] _mc3491 = _mc;
JsStrBuf o_3475 = null;
o_3475 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-2.4))), ((V)((-3D))), ((V)((-40D)))), Arr(((V)(2.4)), ((V)((-3.4))), ((V)(40D))), Arr(((V)((-1.6))), ((V)((-6D))), ((V)((-25D)))), Arr(((V)(1.8)), ((V)((-6.4))), ((V)(25D))), Arr(((V)(0D)), ((V)((-8.8))), ((V)(0D))), Arr(((V)((-3.2))), ((V)((-1.4))), ((V)((-70D)))), Arr(((V)(3.2)), ((V)((-1.6))), ((V)(70D))), Arr(((V)((-0.6))), ((V)((-4.6))), ((V)((-8D))))), "forEach", ref _mc3491[289], Fn((V _arrowThis3490, int _argc3476, V _a3478, V i_3482, V _a3480, V _a3481, V[] _rest3477) => {
V x_3485 = default;
V y_3487 = default;
V a_3489 = default;
{ V _t3483 = ListOf(_a3478);
{ V _t3484 = GetIdx(_t3483, 0D);
x_3485 = _t3484; }
{ V _t3486 = GetIdx(_t3483, 1D);
y_3487 = _t3486; }
{ V _t3488 = GetIdx(_t3483, 2D);
a_3489 = _t3488; }
}
return ((V)(o_3475.S("<path d=\"M0 0Q").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3485) * 0.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3487) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3485) * 0.8))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3487) * 0.9))))).S("\" stroke=\"#4a7e32\" stroke-width=\"0.3\" fill=\"none\"/><g transform=\"translate(").V(x_3485).S(" ").V(y_3487).S(") rotate(").V(a_3489).S(")\"><ellipse rx=\"1.5\" ry=\"2.3\" fill=\"").S((NumTruthy((ToNum(i_3482) % 3D)) ? "#5fae42" : "#4e9a36")).S("\"/><path d=\"M0 2.1V-2\" stroke=\"#88c86a\" stroke-width=\"0.18\"/><ellipse cx=\"-0.5\" cy=\"-0.6\" rx=\"0.5\" ry=\"1\" fill=\"#9ad47a\" opacity=\"0.5\"/></g>").Str));
}, 2, "", true));
return ((V)(o_3475.Str));
return default;
}, 0, "basil", true), Fn((V _arrowThis3498, int _argc3492, V _a3494, V _a3495, V _a3496, V _a3497, V[] _rest3493) => {
MC[] _mc3516 = _mc;
JsStrBuf o_3499 = null;
o_3499 = new JsStrBuf("");
InvokeC(Arr(((V)((-24D))), ((V)((-11D))), ((V)(0D)), ((V)(12D)), ((V)(25D))), "forEach", ref _mc3516[290], Fn((V _arrowThis3508, int _argc3500, V a_3506, V i_3507, V _a3504, V _a3505, V[] _rest3501) => {
double L_3509 = 0;
double r_3510 = 0;
JsStrBuf d_3511 = null;
L_3509 = (9D + ((ToNum(i_3507) % 2D) * 2D));
r_3510 = ((ToNum(a_3506) * PI_11) / 180D);
d_3511 = JsStrBuf.Local("");
{
double t_3512 = 0;
t_3512 = 1.4;
while (true) {
if (!((t_3512 < L_3509))) break;
double x_3514 = 0;
double y_3515 = 0;
x_3514 = (FdLibm.Sin(r_3510) * t_3512);
y_3515 = ((-FdLibm.Cos(r_3510)) * t_3512);
d_3511.S("M").V(Call(f1_16, V.Undef, ((V)(x_3514)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_3515)))).S("l").V(Call(f1_16, V.Undef, ((V)((((-1.1) * FdLibm.Cos(r_3510)) - (0.5 * FdLibm.Sin(r_3510))))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((((-1.1) * FdLibm.Sin(r_3510)) + (0.5 * FdLibm.Cos(r_3510))) - 0.6))))).S("M").V(Call(f1_16, V.Undef, ((V)(x_3514)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_3515)))).S("l").V(Call(f1_16, V.Undef, ((V)(((1.1 * FdLibm.Cos(r_3510)) - (0.5 * FdLibm.Sin(r_3510))))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((((1.1 * FdLibm.Sin(r_3510)) - (0.5 * FdLibm.Cos(r_3510))) + 0.2) - 0.6))))).S("");
t_3512 = (t_3512 + 0.8);
}
}
o_3499.S("<path d=\"M0 0L").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(r_3510) * L_3509))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-FdLibm.Cos(r_3510)) * L_3509))))).S("\" stroke=\"#6a5a3e\" stroke-width=\"0.35\"/><path d=\"").S(d_3511.Str).S("\" stroke=\"").S((NumTruthy((ToNum(i_3507) % 2D)) ? "#47664c" : "#56785a")).S("\" stroke-width=\"0.34\" stroke-linecap=\"round\"/>");
return default;
}, 2, "", true));
return ((V)(o_3499.Str));
return default;
}, 0, "rose", true), Fn((V _arrowThis3523, int _argc3517, V _a3519, V _a3520, V _a3521, V _a3522, V[] _rest3518) => {
MC[] _mc3541 = _mc;
JsStrBuf o_3524 = null;
o_3524 = new JsStrBuf("");
{
double i_3525 = 0;
i_3525 = 0D;
while (true) {
if (!((i_3525 < 12D))) break;
double a_3527 = 0;
double L_3528 = 0;
a_3527 = ((i_3525 - 5.5) * 0.12);
L_3528 = (8D + ((i_3525 * 7D) % 4D));
o_3524.S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((i_3525 - 5.5) * 0.25))))).S(" 0Q").V(Call(f1_16, V.Undef, ((V)(((FdLibm.Sin(a_3527) * L_3528) * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-L_3528) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(a_3527) * L_3528))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-L_3528))))).S("\" stroke=\"").S((NumTruthy((i_3525 % 3D)) ? "#5c9a3c" : "#4c8a30")).S("\" stroke-width=\"0.42\" fill=\"none\" stroke-linecap=\"round\"/>");
i_3525++;
}
}
InvokeC(Arr(Arr(((V)((-1.6))), ((V)((-10.2)))), Arr(((V)(1.4)), ((V)((-11D))))), "forEach", ref _mc3541[291], Fn((V _arrowThis3540, int _argc3529, V _a3531, V _a3532, V _a3533, V _a3534, V[] _rest3530) => {
V x_3537 = default;
V y_3539 = default;
{ V _t3535 = ListOf(_a3531);
{ V _t3536 = GetIdx(_t3535, 0D);
x_3537 = _t3536; }
{ V _t3538 = GetIdx(_t3535, 1D);
y_3539 = _t3538; }
}
return ((V)(o_3524.S("<circle cx=\"").V(x_3537).S("\" cy=\"").V(y_3539).S("\" r=\"1.3\" fill=\"#b07ac2\"/><circle cx=\"").N((ToNum(x_3537) - 0.4)).S("\" cy=\"").N((ToNum(y_3539) - 0.4)).S("\" r=\"0.6\" fill=\"#d4a8e0\"/>").Str));
}, 1, "", true));
return ((V)(o_3524.Str));
return default;
}, 0, "chive", true), Fn((V _arrowThis3548, int _argc3542, V _a3544, V _a3545, V _a3546, V _a3547, V[] _rest3543) => {
V Q_3549 = default;
JsStrBuf o_3550 = null;
Q_3549 = Call(rng_13, V.Undef, ((V)("thy")));
o_3550 = JsStrBuf.Local("");
{
double i_3551 = 0;
i_3551 = 0D;
while (true) {
if (!((i_3551 < 46D))) break;
double a_3553 = 0;
double d_3554 = 0;
a_3553 = (PI_11 * (0.08 + (0.84 * ToNum(Call(Q_3549, V.Undef)))));
d_3554 = (System.Math.Sqrt(ToNum(Call(Q_3549, V.Undef))) * 4.6);
o_3550.S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)((((-FdLibm.Cos(a_3553)) * d_3554) * 1.2))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-FdLibm.Sin(a_3553)) * d_3554))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.42 + (ToNum(Call(Q_3549, V.Undef)) * 0.3)))))).S("\" fill=\"").S((LtN(Call(Q_3549, V.Undef), 0.5) ? "#6f8f4a" : "#8aa65a")).S("\"/>");
i_3551++;
}
}
{
double i_3555 = 0;
i_3555 = 0D;
while (true) {
if (!((i_3555 < 6D))) break;
o_3550.S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(Call(Q_3549, V.Undef)) - 0.5) * 8D))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-2.5) - (ToNum(Call(Q_3549, V.Undef)) * 2.4)))))).S("\" r=\"0.35\" fill=\"#e2b8d8\"/>");
i_3555++;
}
}
return ((V)(o_3550.Str));
return default;
}, 0, "thyme", true), Fn((V _arrowThis3563, int _argc3557, V _a3559, V _a3560, V _a3561, V _a3562, V[] _rest3558) => {
MC[] _mc3579 = _mc;
JsStrBuf o_3564 = null;
o_3564 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-2.6))), ((V)((-2.6))), ((V)((-45D)))), Arr(((V)(2.6)), ((V)((-2.8))), ((V)(45D))), Arr(((V)((-1.4))), ((V)((-6.2))), ((V)((-20D)))), Arr(((V)(1.6)), ((V)((-6.6))), ((V)(22D))), Arr(((V)(0D)), ((V)((-9.4))), ((V)(0D))), Arr(((V)((-3.4))), ((V)((-5D))), ((V)((-55D))))), "forEach", ref _mc3579[292], Fn((V _arrowThis3578, int _argc3565, V _a3567, V _a3568, V _a3569, V _a3570, V[] _rest3566) => {
V x_3573 = default;
V y_3575 = default;
V a_3577 = default;
{ V _t3571 = ListOf(_a3567);
{ V _t3572 = GetIdx(_t3571, 0D);
x_3573 = _t3572; }
{ V _t3574 = GetIdx(_t3571, 1D);
y_3575 = _t3574; }
{ V _t3576 = GetIdx(_t3571, 2D);
a_3577 = _t3576; }
}
return ((V)(o_3564.S("<path d=\"M0 0L").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3573) * 0.7))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3575) * 0.8))))).S("\" stroke=\"#5a8a3a\" stroke-width=\"0.35\"/><g transform=\"translate(").V(x_3573).S(" ").V(y_3575).S(") rotate(").V(a_3577).S(")\"><ellipse rx=\"1.8\" ry=\"2.4\" fill=\"#72c46a\"/><ellipse rx=\"1.8\" ry=\"2.4\" fill=\"none\" stroke=\"#a8e0a0\" stroke-width=\"0.25\" stroke-dasharray=\"0.5 0.4\"/><path d=\"M0 2.2V-2.2M0 -0.4l-1 -0.8M0 0.6l1 -0.8\" stroke=\"#4a8a40\" stroke-width=\"0.16\"/></g>").Str));
}, 1, "", true));
return ((V)(o_3564.Str));
return default;
}, 0, "mint", true), Fn((V _arrowThis3586, int _argc3580, V _a3582, V _a3583, V _a3584, V _a3585, V[] _rest3581) => {
MC[] _mc3614 = _mc;
JsStrBuf o_3587 = null;
o_3587 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-3D))), ((V)((-6D)))), Arr(((V)((-1.2))), ((V)((-8.6)))), Arr(((V)(1D)), ((V)((-9D)))), Arr(((V)(3D)), ((V)((-6.4)))), Arr(((V)(0D)), ((V)((-5D))))), "forEach", ref _mc3614[294], Fn((V _arrowThis3600, int _argc3588, V _a3590, V i_3594, V _a3592, V _a3593, V[] _rest3589) => {
MC[] _mc3613 = _mc;
V x_3597 = default;
V y_3599 = default;
{ V _t3595 = ListOf(_a3590);
{ V _t3596 = GetIdx(_t3595, 0D);
x_3597 = _t3596; }
{ V _t3598 = GetIdx(_t3595, 1D);
y_3599 = _t3598; }
}
o_3587.S("<path d=\"M0 0Q").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3597) * 0.4))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3599) * 0.5))))).S(" ").V(x_3597).S(" ").V(y_3599).S("\" stroke=\"#4e8a36\" stroke-width=\"0.3\" fill=\"none\"/>");
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(0.5))), Arr(((V)(1D)), ((V)(0.4))), Arr(((V)((-0.5))), ((V)((-0.9)))), Arr(((V)(0.6)), ((V)((-0.8)))), Arr(((V)(0D)), ((V)(1D)))), "forEach", ref _mc3613[293], Fn((V _arrowThis3612, int _argc3601, V _a3603, V _a3604, V _a3605, V _a3606, V[] _rest3602) => {
V dx_3609 = default;
V dy_3611 = default;
{ V _t3607 = ListOf(_a3603);
{ V _t3608 = GetIdx(_t3607, 0D);
dx_3609 = _t3608; }
{ V _t3610 = GetIdx(_t3607, 1D);
dy_3611 = _t3610; }
}
return ((V)(o_3587.S("<circle cx=\"").V(Call(f1_16, V.Undef, Add(x_3597, ((V)((ToNum(dx_3609) * 1.2)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3599, ((V)((ToNum(dy_3611) * 1.1)))))).S("\" r=\"0.85\" fill=\"").S((NumTruthy((ToNum(i_3594) % 2D)) ? "#3f8f3a" : "#4a9c42")).S("\"/>").Str));
}, 1, "", true));
o_3587.S("<circle cx=\"").N((ToNum(x_3597) - 0.4)).S("\" cy=\"").N((ToNum(y_3599) - 0.6)).S("\" r=\"0.4\" fill=\"#8fcf70\" opacity=\"0.6\"/>");
return default;
}, 2, "", true));
return ((V)(o_3587.Str));
return default;
}, 0, "pars", true));
herb_3326 = Fn((V _arrowThis3626, int _argc3615, V k_3621, V x_3622, V y_3623, V sc_3624, V[] _rest3616) => {
V ph_3625 = default;
ph_3625 = (_argc3615 > 4 ? _rest3616[0] : V.Undef);
return Call(sway_3321, V.Undef, x_3622, y_3623, sc_3624, ((V)((2.2 + (ToNum(ph_3625) % 1.3)))), ((V)((4.2 + (ToNum(ph_3625) * 0.7)))), ph_3625, InvokeK(HB_3325, k_3621));
}, 5, "", true);
SetC(WIN_3313, "khop", Fn((V _arrowThis3633, int _argc3627, V _a3629, V _a3630, V _a3631, V _a3632, V[] _rest3628) => {
MC[] _mc3648 = _mc;
V FC_3634 = default;
V R_3635 = default;
double GX_3636 = 0;
double GY0_3637 = 0;
double GY1_3638 = 0;
JsStrBuf s_3639 = null;
JsStrBuf sc_3640 = null;
FC_3634 = ((V)("#7a8270"));
R_3635 = Call(rng_13, V.Undef, ((V)("khop")));
GX_3636 = 25.6;
GY0_3637 = (-27.6);
GY1_3638 = (-8.4);
s_3639 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(WDEF_3314).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c3ccce\"/><stop offset=\"1\" stop-color=\"#e4e6da\"/></linearGradient><linearGradient id=\"gr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8a8468\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#6a6248\" stop-opacity=\"0.4\"/></linearGradient>").S("<pattern id=\"ms\" width=\"0.7\" height=\"0.7\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.35H0.7M0.35 0V0.7\" stroke=\"#5a4030\" stroke-width=\"0.1\" stroke-opacity=\"0.55\"/></pattern><clipPath id=\"gc\"><rect x=\"").N((-GX_3636)).S("\" y=\"").N(GY0_3637).S("\" width=\"").N((2D * GX_3636)).S("\" height=\"").N((GY1_3638 - GY0_3637)).S("\"/></clipPath><clipPath id=\"sc\"><path d=\"M-25.6 -27.6H18L25.6 -21V-8.4H-25.6Z\"/></clipPath></defs>").End());
s_3639.S("<g filter=\"url(#b2)\"><path d=\"M-22 -2Q-21 3 -22.6 7M-8 -2Q-7.4 2 -8.6 5M14 -2Q15 4 13.6 8M26 -2Q26.6 1 25.8 4\" stroke=\"#9a5a2a\" stroke-width=\"1.6\" fill=\"none\" opacity=\"0.45\"/></g><path d=\"M-22 -2Q-21 3 -22.6 7M14 -2Q15 4 13.6 8\" stroke=\"#7a3e18\" stroke-width=\"0.4\" fill=\"none\" opacity=\"0.5\"/>");
s_3639.S("<rect x=\"-34\" y=\"-36\" width=\"68\" height=\"36\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#b2)\"/>").V(Call(ring_3316, V.Undef, ((V)((-33D))), ((V)((-35D))), ((V)(33D)), ((V)((-1.6))), ((V)(3.4)), FC_3634, ((V)(0.8)))).V(Call(reveal_3317, V.Undef, ((V)((-29.6))), ((V)((-31.6))), ((V)(29.6)), ((V)((-5D))), ((V)(3.4)), ((V)("#a19b90"))));
sc_3640 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-27\" y=\"-29\" width=\"54\" height=\"22\" fill=\"url(#k)\"/>").V(Call(drift_3320, V.Undef, Add(Call(cloud_3319, V.Undef, ((V)((-14D))), ((V)((-25D))), ((V)(0.7)), ((V)("#eef0ee"))), Call(cloud_3319, V.Undef, ((V)(12D)), ((V)((-26.4))), ((V)(0.5)), ((V)("#e8ebea")))), ((V)(54D)), ((V)(52D)))).End());
sc_3640.S("<path d=\"M-27 -17Q-14 -18.4 0 -17.2T27 -17.6V-7H-27Z\" fill=\"#5a4632\"/><path d=\"M-27 -14Q-10 -15 4 -14.2T27 -14.6V-7H-27Z\" fill=\"#4a3826\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis3647, int _argc3641, V _a3643, V _a3644, V _a3645, V _a3646, V[] _rest3642) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(((-27D) + (ToNum(Call(R_3635, V.Undef)) * 54D)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-14D) + (ToNum(Call(R_3635, V.Undef)) * 6D)))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_3635, V.Undef)) * 0.5)))))).S("\" fill=\"").S((LtN(Call(R_3635, V.Undef), 0.5) ? "#6e5a44" : "#3a2c1e")).S("\"/>").End()));
}, 0, "", true)), "join", ref _mc3648[295], ((V)(""))));
sc_3640.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("-40 0;-40 0;40 0;40 0")), ((V)(26D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.35;0.85;1\"")))).S("<g transform=\"translate(0 -17.2)\"><path d=\"M0 0l-0.4 1.4M1 0l0.4 1.4\" stroke=\"#d07a7a\" stroke-width=\"0.3\"/><ellipse cy=\"-1.6\" rx=\"2.6\" ry=\"1.7\" fill=\"#8a8e98\"/><path d=\"M-2.4 -1.8L-4.4 -1.2L-2.2 -0.6Z\" fill=\"#5a5e68\"/><path d=\"M-1.2 -2.2Q0 -2.8 1.2 -2\" stroke=\"#6a6e78\" stroke-width=\"0.5\" fill=\"none\"/>").S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("0 0;0.6 0.5;0 0")), ((V)(0.6)))).S("<path d=\"M1.4 -2.4Q2.2 -3.4 2.4 -4\" stroke=\"#5a8a7a\" stroke-width=\"1.1\" fill=\"none\"/><circle cx=\"2.6\" cy=\"-4.4\" r=\"0.95\" fill=\"#7a7e88\"/><circle cx=\"2.9\" cy=\"-4.6\" r=\"0.2\" fill=\"#e88a30\"/><path d=\"M3.4 -4.3l0.7 0.2l-0.7 0.2Z\" fill=\"#3a3a3a\"/></g></g></g>");
sc_3640.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("-20 0;20 0")), ((V)(70D)))).S("<g transform=\"translate(0 -16.6)\"><path d=\"M-1.4 0H1.6Q2.2 -0.6 2 -1\" stroke=\"#a89a7a\" stroke-width=\"0.6\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"-0.2\" cy=\"-0.9\" r=\"1\" fill=\"#9a6a3a\"/><path d=\"M-0.2 -0.9m-0.5 0a0.5 0.5 0 1 1 0.7 0.3\" stroke=\"#6a4420\" stroke-width=\"0.2\" fill=\"none\"/><path d=\"M1.9 -1l0.4 -0.7M2.1 -0.9l0.6 -0.4\" stroke=\"#a89a7a\" stroke-width=\"0.12\"/></g></g>");
{
double i_3649 = 0;
i_3649 = 0D;
while (true) {
if (!((i_3649 < 26D))) break;
V x_3651 = default;
double h_3652 = 0;
double b_3653 = 0;
x_3651 = Add(((V)(((-26D) + (i_3649 * 2.05)))), Call(R_3635, V.Undef));
h_3652 = (2.5 + (ToNum(Call(R_3635, V.Undef)) * 5.5));
b_3653 = ((ToNum(Call(R_3635, V.Undef)) - 0.5) * 2D);
sc_3640.V(Call(sway_3321, V.Undef, x_3651, ((V)(((-16.4) + (ToNum(Call(R_3635, V.Undef)) * 0.8)))), ((V)(1D)), ((V)((4D + (ToNum(Call(R_3635, V.Undef)) * 3D)))), ((V)((2.6 + (ToNum(Call(R_3635, V.Undef)) * 2D)))), ((V)((ToNum(Call(R_3635, V.Undef)) * 3D))), ((V)(JsStrBuf.Begin().S("<path d=\"M-0.35 0Q").V(Call(f1_16, V.Undef, ((V)((b_3653 * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-h_3652) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)(b_3653)))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_3652))))).S("Q").V(Call(f1_16, V.Undef, ((V)(((b_3653 * 0.4) + 0.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-h_3652) * 0.5))))).S(" 0.35 0Z\" fill=\"").S((NumTruthy((i_3649 % 3D)) ? "#6e9a48" : "#5a8a3a")).S("\"/>").End()))));
i_3649++;
}
}
sc_3640.V(Call(sway_3321, V.Undef, ((V)((-9D))), ((V)((-16D))), ((V)(1D)), ((V)(5D)), ((V)(3.4)), ((V)(0.4)), ((V)(JsStrBuf.Begin().S("<path d=\"M0 0Q0.6 -4 0.2 -8\" stroke=\"#7a9a4a\" stroke-width=\"0.3\" fill=\"none\"/><circle cx=\"0.2\" cy=\"-8.6\" r=\"1.9\" fill=\"#ffffff\" opacity=\"0.55\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis3661, int _argc3654, V i_3660, V _a3657, V _a3658, V _a3659, V[] _rest3655) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0.2 -8.6l").V(Call(f1_16, V.Undef, ((V)((1.8 * FdLibm.Cos(((ToNum(i_3660) * PI_11) / 6D))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((1.8 * FdLibm.Sin(((ToNum(i_3660) * PI_11) / 6D))))))).S("\" stroke=\"#ffffff\" stroke-width=\"0.1\" opacity=\"0.8\"/>").End()));
}, 1, "", true)), "join", ref _mc3648[296], ((V)("")))).S("<circle cx=\"0.2\" cy=\"-8.6\" r=\"0.4\" fill=\"#b8a878\"/>").End()))));
sc_3640.V(Call(sway_3321, V.Undef, ((V)(17D)), ((V)((-16.2))), ((V)(1D)), ((V)(3D)), ((V)(4D)), ((V)(1D)), ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-4.6\" stroke=\"#6a8a3a\" stroke-width=\"0.3\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3669, int _argc3662, V i_3668, V _a3665, V _a3666, V _a3667, V[] _rest3663) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((0.9 * FdLibm.Cos(((ToNum(i_3668) * PI_11) / 5D))))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-5.2) + (0.9 * FdLibm.Sin(((ToNum(i_3668) * PI_11) / 5D)))))))).S("\" rx=\"0.55\" ry=\"0.3\" transform=\"rotate(").N((ToNum(i_3668) * 36D)).S(" ").V(Call(f1_16, V.Undef, ((V)((0.9 * FdLibm.Cos(((ToNum(i_3668) * PI_11) / 5D))))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-5.2) + (0.9 * FdLibm.Sin(((ToNum(i_3668) * PI_11) / 5D)))))))).S(")\" fill=\"#f2c83a\"/>").End()));
}, 1, "", true)), "join", ref _mc3648[297], ((V)("")))).S("<circle cy=\"-5.2\" r=\"0.55\" fill=\"#d89a2a\"/>").End()))));
sc_3640.S("<g clip-path=\"url(#sc)\"><rect x=\"-26\" y=\"-28\" width=\"52\" height=\"20\" fill=\"url(#ms)\"/><rect x=\"-26\" y=\"-28\" width=\"52\" height=\"20\" fill=\"#6a4a30\" opacity=\"0.1\"/>").V(Call(lblotW_3327, V.Undef, R_3635)).S("</g><path d=\"M18 -27.6L25.6 -21L21.8 -22.4Q19.6 -25 18 -27.6Z\" fill=\"url(#ms)\" stroke=\"#6a4a30\" stroke-width=\"0.12\"/><path d=\"M18 -27.6L25.6 -21\" stroke=\"#5a4030\" stroke-width=\"0.12\" stroke-dasharray=\"0.3 0.25\"/>");
s_3639.S("<g clip-path=\"url(#gc)\">").S(sc_3640.Str).S("<rect x=\"-27\" y=\"-29\" width=\"54\" height=\"22\" fill=\"url(#gr)\"/><rect x=\"-27\" y=\"-29\" width=\"54\" height=\"22\" fill=\"#a49c7c\" opacity=\"0.14\"/>").V(Call(glassRef_3323, V.Undef, ((V)((-25.6))), ((V)((-27.6))), ((V)(51.2)), ((V)(19.2)))).V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis3676, int _argc3670, V _a3672, V _a3673, V _a3674, V _a3675, V[] _rest3671) => {
double x_3677 = 0;
x_3677 = ((-24D) + (ToNum(Call(R_3635, V.Undef)) * 48D));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(x_3677)))).S(" -27.4Q").V(Call(f1_16, V.Undef, ((V)((x_3677 + 0.3))))).S(" -20 ").V(Call(f1_16, V.Undef, ((V)((x_3677 - 0.2))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-14D) + (ToNum(Call(R_3635, V.Undef)) * 5D)))))).S("\" stroke=\"#8a7e5a\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_3635, V.Undef)) * 0.4)))))).S("\" fill=\"none\" opacity=\"0.18\"/>").End()));
return default;
}, 0, "", true)), "join", ref _mc3648[298], ((V)("")))).S("</g>");
s_3639.S("<rect x=\"-25.6\" y=\"-27.6\" width=\"51.2\" height=\"1.4\" fill=\"#2a2a24\" opacity=\"0.5\"/>").V(Call(ring_3316, V.Undef, ((V)((-26.2))), ((V)((-26.4))), ((V)(26.2)), ((V)((-8D))), ((V)(1.9)), Call(shade_10, V.Undef, FC_3634, ((V)(0.95))), ((V)(0.5)))).V(Call(bev_3315, V.Undef, ((V)((-26.6))), ((V)((-27.4))), ((V)(53.2)), ((V)(2.4)), Call(shade_10, V.Undef, FC_3634, ((V)(1.05))), ((V)(0.5))));
InvokeC(Arr(((V)((-24.4))), ((V)(24.4))), "forEach", ref _mc3648[299], Fn((V _arrowThis3685, int _argc3678, V x_3684, V _a3681, V _a3682, V _a3683, V[] _rest3679) => {
return ((V)(s_3639.S("<path d=\"M").V(x_3684).S(" -26L").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3684) * 1.06))))).S(" -29.2\" stroke=\"#4a4a44\" stroke-width=\"0.55\"/><circle cx=\"").V(x_3684).S("\" cy=\"-26\" r=\"0.4\" fill=\"#3a3a34\"/>").Str));
}, 1, "", true));
s_3639.S("<g transform=\"translate(0 -26.2)\"><rect x=\"-2.4\" y=\"-0.8\" width=\"4.8\" height=\"1.6\" rx=\"0.4\" fill=\"#8a7a5a\"/><path d=\"M-1.6 0.8Q0 2.4 1.6 0.8\" stroke=\"#6a5a3a\" stroke-width=\"0.6\" fill=\"none\"/><circle r=\"0.35\" fill=\"#4a3a20\"/></g>");
s_3639.V(InvokeC(Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis3692, int _argc3686, V _a3688, V _a3689, V _a3690, V _a3691, V[] _rest3687) => {
V side_3693 = default;
double x_3694 = 0;
double y_3695 = 0;
side_3693 = Call(R_3635, V.Undef);
x_3694 = (LtN(side_3693, 0.5) ? ((-33D) + (ToNum(Call(R_3635, V.Undef)) * 66D)) : (LtN(Call(R_3635, V.Undef), 0.5) ? ((-32.4) + (ToNum(Call(R_3635, V.Undef)) * 2.4)) : (30D + (ToNum(Call(R_3635, V.Undef)) * 2.4))));
y_3695 = (LtN(side_3693, 0.5) ? (LtN(Call(R_3635, V.Undef), 0.5) ? ((-34.6) + (ToNum(Call(R_3635, V.Undef)) * 2.6)) : ((-4.6) + (ToNum(Call(R_3635, V.Undef)) * 2.6))) : ((-32D) + (ToNum(Call(R_3635, V.Undef)) * 28D)));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(x_3694)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_3695)))).S("l").V(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_3635, V.Undef)) * 0.8)))))).S(" 0.2l-0.2 ").V(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_3635, V.Undef)) * 0.5)))))).S("l").V(Call(f1_16, V.Undef, ((V)(((-0.6) - (ToNum(Call(R_3635, V.Undef)) * 0.8)))))).S(" -0.2Z\" fill=\"").S((LtN(Call(R_3635, V.Undef), 0.5) ? "#8a5a32" : "#9a948a")).S("\" opacity=\"0.85\"/>").End()));
return default;
}, 0, "", true)), "join", ref _mc3648[300], ((V)(""))));
s_3639.S("<path d=\"M-29.4 -31.4L-22 -31.4M-29.4 -31.4L-29.4 -24.6M-29.4 -31.4L-23.4 -26.2M-27 -31.4Q-27.4 -29 -29.4 -28.6M-24.6 -31.4Q-25.6 -27.6 -29.4 -26.6\" stroke=\"#ffffff\" stroke-width=\"0.1\" fill=\"none\" opacity=\"0.6\"/>");
s_3639.V(Call(sill_3318, V.Undef, ((V)((-35D))), ((V)(35D)), ((V)((-1.6))), ((V)("#aaa49a")), ((V)(1.2)))).S("<g transform=\"translate(8 -2)\"><ellipse rx=\"0.7\" ry=\"0.35\" fill=\"#2a2a26\"/><path d=\"M-0.2 -0.2l-0.8 -0.6M0.2 -0.2l0.8 -0.6\" stroke=\"#b8c4c8\" stroke-width=\"0.35\" opacity=\"0.7\"/></g>");
return Lit(ref _sh[69], _ln[69], Arr(((V)((-36D))), ((V)((-38D))), ((V)(72D)), ((V)(44D))), ((V)(s_3639.Str)));
return default;
}, 0, "", true), ref _ic1450[372]);
SetC(WIN_3313, "kging", Fn((V _arrowThis3702, int _argc3696, V _a3698, V _a3699, V _a3700, V _a3701, V[] _rest3697) => {
MC[] _mc3718 = _mc;
V FC_3703 = default;
V R_3704 = default;
JsStrBuf s_3705 = null;
JsStrBuf sc_3706 = null;
V PEG_3707 = default;
JsStrBuf val_3708 = null;
V cur_3709 = default;
FC_3703 = ((V)("#fbf8f1"));
R_3704 = Call(rng_13, V.Undef, ((V)("kgn")));
s_3705 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(WDEF_3314).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7fbbe8\"/><stop offset=\"1\" stop-color=\"#d6eefa\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff8d0\"/><stop offset=\"0.35\" stop-color=\"#fff0a0\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff0a0\" stop-opacity=\"0\"/></radialGradient>").S("<pattern id=\"gh\" width=\"2.4\" height=\"2.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"2.4\" height=\"2.4\" fill=\"#fbf6f0\"/><rect width=\"1.2\" height=\"2.4\" fill=\"#d83a3a\" opacity=\"0.5\"/><rect width=\"2.4\" height=\"1.2\" fill=\"#d83a3a\" opacity=\"0.5\"/></pattern>").S("<pattern id=\"fo\" width=\"5\" height=\"40\" patternUnits=\"userSpaceOnUse\"><rect width=\"5\" height=\"40\" fill=\"url(#fg)\"/></pattern><linearGradient id=\"fg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.2\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"0.6\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.22\"/></linearGradient>").S("<linearGradient id=\"br\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.5\" stop-color=\"#d8a848\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient><clipPath id=\"gc\"><rect x=\"-36.6\" y=\"-4.6\" width=\"73.2\" height=\"62.6\"/></clipPath></defs>").End());
s_3705.S("<rect x=\"-42\" y=\"-11\" width=\"88\" height=\"80\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#b2)\"/>").V(Call(ring_3316, V.Undef, ((V)((-43D))), ((V)((-11D))), ((V)(43D)), ((V)(63D)), ((V)(5D)), FC_3703, ((V)(1.2)))).V(Call(bev_3315, V.Undef, ((V)((-46D))), ((V)((-15D))), ((V)(92D)), ((V)(4.6)), FC_3703, ((V)(0.8)))).V(Call(reveal_3317, V.Undef, ((V)((-38D))), ((V)((-6D))), ((V)(38D)), ((V)(63D)), ((V)(1.4)), ((V)("#e3ddd0"))));
sc_3706 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"-37\" y=\"-5\" width=\"74\" height=\"64\" fill=\"url(#k)\"/><circle cx=\"-22\" cy=\"2\" r=\"14\" fill=\"url(#sun)\"/><circle cx=\"-22\" cy=\"2\" r=\"3.8\" fill=\"#fff6c8\"/>").V(Call(drift_3320, V.Undef, Add(Call(cloud_3319, V.Undef, ((V)((-6D))), ((V)(8D)), ((V)(0.9)), ((V)("#ffffff"))), Call(cloud_3319, V.Undef, ((V)(24D)), ((V)(3D)), ((V)(0.7)), ((V)("#ffffff")))), ((V)(74D)), ((V)(60D)))).End());
sc_3706.S("<path d=\"M-37 34Q-16 28 2 33T37 30V59H-37Z\" fill=\"#a6d0a0\"/><path d=\"M-37 42Q-8 37 14 42T37 40V59H-37Z\" fill=\"#86b77e\"/>");
sc_3706.V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3717, int _argc3710, V i_3716, V _a3713, V _a3714, V _a3715, V[] _rest3711) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-36D) + (ToNum(i_3716) * 7.6))).S("\" y=\"35\" width=\"2.2\" height=\"11\" fill=\"#f6f2e8\"/><path d=\"M").N(((-36D) + (ToNum(i_3716) * 7.6))).S(" 35l1.1 -1.4l1.1 1.4\" fill=\"#f6f2e8\"/>").End()));
}, 1, "", true)), "join", ref _mc3718[301], ((V)("")))).S("<rect x=\"-37\" y=\"38\" width=\"74\" height=\"1.2\" fill=\"#eeeae0\"/><rect x=\"-37\" y=\"43\" width=\"74\" height=\"1.2\" fill=\"#eeeae0\"/>");
sc_3706.V(Call(tree_3322, V.Undef, ((V)(27D)), ((V)(42D)), ((V)(2D)), ((V)("#5f9a4e")), ((V)(0.6))));
sc_3706.S("<g transform=\"translate(20 14)\"><g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-6 0 0;6 0 0;-6 0 0")), ((V)(3.6)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("<path d=\"M0 0V5\" stroke=\"#6a5a40\" stroke-width=\"0.2\"/><path d=\"M-2.6 6.4L0 4.6L2.6 6.4Z\" fill=\"#b8542e\"/><rect x=\"-1.8\" y=\"6.4\" width=\"3.6\" height=\"3.2\" fill=\"#e8d8a8\" opacity=\"0.9\"/><rect x=\"-1.8\" y=\"8.4\" width=\"3.6\" height=\"1.2\" fill=\"#c8a058\"/><rect x=\"-2.4\" y=\"9.6\" width=\"4.8\" height=\"0.6\" fill=\"#8a5a30\"/>").S("<g opacity=\"0\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;1;1;0;0")), ((V)(14D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.4;0.45;0.75;0.8;1\"")))).S("<g transform=\"translate(-2.6 9.4)\"><ellipse cy=\"-1\" rx=\"1.3\" ry=\"0.9\" fill=\"#3a6ab8\"/><circle cx=\"-0.8\" cy=\"-1.8\" r=\"0.65\" fill=\"#3a6ab8\"/><ellipse cx=\"-0.2\" cy=\"-0.7\" rx=\"0.8\" ry=\"0.5\" fill=\"#f2e8d8\"/><path d=\"M-1.4 -1.8l-0.6 0.2l0.6 0.2Z\" fill=\"#2a2a2a\"/><path d=\"M1 -1l1.4 0.6\" stroke=\"#2a4a88\" stroke-width=\"0.5\"/></g></g></g></g>");
sc_3706.S("<path d=\"M-34 10V34M-34 10H-31\" stroke=\"#8a7a62\" stroke-width=\"0.8\"/><path d=\"M-32 11Q-12 17 10 12\" stroke=\"#ece6da\" stroke-width=\"0.18\" fill=\"none\"/>");
PEG_3707 = Fn((V _arrowThis3727, int _argc3719, V x_3725, V y_3726, V _a3723, V _a3724, V[] _rest3720) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3725) - 0.25))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3726) - 0.6))))).S("\" width=\"0.5\" height=\"1.4\" fill=\"#c49a5a\"/>").End()));
}, 2, "", true);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(12.6)), ((V)("shirt"))), Arr(((V)((-16D))), ((V)(14.2)), ((V)("sock"))), Arr(((V)((-12D))), ((V)(14.6)), ((V)("sock"))), Arr(((V)((-4D))), ((V)(14.4)), ((V)("towel")))), "forEach", ref _mc3718[302], Fn((V _arrowThis3742, int _argc3728, V _a3730, V i_3734, V _a3732, V _a3733, V[] _rest3729) => {
V p_3743 = default;
V x_3737 = default;
V y_3739 = default;
V k_3741 = default;
{ V _t3735 = ListOf(_a3730);
{ V _t3736 = GetIdx(_t3735, 0D);
x_3737 = _t3736; }
{ V _t3738 = GetIdx(_t3735, 1D);
y_3739 = _t3738; }
{ V _t3740 = GetIdx(_t3735, 2D);
k_3741 = _t3740; }
}
p_3743 = V.Undef;
if (SEqS(k_3741, "shirt")) {
p_3743 = ((V)("<path d=\"M-3 0L-5 1.6L-4 3.2L-2.6 2.6V8H2.6V2.6L4 3.2L5 1.6L3 0Q0 1.4 -3 0Z\" fill=\"#f2c14a\"/><path d=\"M-1 0.6Q0 1.6 1 0.6\" stroke=\"#d8a030\" stroke-width=\"0.2\" fill=\"none\"/><path d=\"M-2.6 5H2.6\" stroke=\"#e8b038\" stroke-width=\"0.3\" opacity=\"0.6\"/>"));
} else {
if (SEqS(k_3741, "sock")) {
p_3743 = ((V)(string.Concat("<path d=\"M-0.8 0H0.8V3.8Q0.8 5 2.2 5.2V6.4Q-0.8 6.6 -0.8 4.4Z\" fill=\"", (SEqN(i_3734, 1D) ? "#e86a6a" : "#6aa8e8"), "\"/><rect x=\"-0.8\" width=\"1.6\" height=\"0.8\" fill=\"#ffffff\" opacity=\"0.6\"/>")));
} else {
p_3743 = ((V)("<rect x=\"-3.2\" width=\"6.4\" height=\"8.4\" fill=\"#8cc8c0\"/><rect x=\"-3.2\" y=\"6.6\" width=\"6.4\" height=\"0.8\" fill=\"#ffffff\" opacity=\"0.7\"/><rect x=\"-3.2\" y=\"7.6\" width=\"6.4\" height=\"0.3\" fill=\"#ffffff\" opacity=\"0.7\"/>"));
}
}
sc_3706.S("<g transform=\"translate(").V(x_3737).S(" ").V(y_3739).S(")\"><g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-5 0 0;6 0 0;-5 0 0")), ((V)((3D + (ToNum(i_3734) * 0.4)))), ((V)(((-ToNum(i_3734)) * 0.7))), Call(SPL_15, V.Undef, ((V)(2D))))).V(p_3743).S("</g>").V(Call(PEG_3707, V.Undef, ((V)((-0.6))), ((V)(0D)))).S("</g>");
return default;
}, 2, "", true));
s_3705.S("<g clip-path=\"url(#gc)\">").S(sc_3706.Str).V(Call(glassRef_3323, V.Undef, ((V)((-37D))), ((V)((-5D))), ((V)(74D)), ((V)(64D)))).S("</g>");
s_3705.V(Add(Add(Add(Call(ring_3316, V.Undef, ((V)((-36.6))), ((V)((-4.6))), ((V)(36.6)), ((V)(27.4)), ((V)(2.8)), FC_3703, ((V)(0.7))), Call(bev_3315, V.Undef, ((V)((-1D))), ((V)((-1.8))), ((V)(2D)), ((V)(26.4)), FC_3703, ((V)(0.4)))), Call(ring_3316, V.Undef, ((V)((-36.6))), ((V)(25D)), ((V)(36.6)), ((V)(58D)), ((V)(2.8)), FC_3703, ((V)(0.7)))), Call(bev_3315, V.Undef, ((V)((-36.6))), ((V)(24.6)), ((V)(73.2)), ((V)(3.4)), Call(shade_10, V.Undef, FC_3703, ((V)(0.98))), ((V)(0.6)))));
s_3705.S("<g transform=\"translate(0 26.2)\"><ellipse rx=\"3\" ry=\"1.1\" fill=\"#b8892e\"/><path d=\"M-2.2 -0.4Q0 -2.4 2.6 -1\" stroke=\"#e8c062\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"2.6\" cy=\"-1\" r=\"0.7\" fill=\"#f2d07a\"/></g>");
val_3708 = JsStrBuf.Local("<rect x=\"-40\" y=\"-8\" width=\"80\" height=\"9\" fill=\"url(#gh)\"/><rect x=\"-40\" y=\"-8\" width=\"80\" height=\"9\" fill=\"url(#fo)\"/>");
val_3708.S("<path d=\"M-40 1").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3751, int _argc3744, V i_3750, V _a3747, V _a3748, V _a3749, V[] _rest3745) => {
return ((V)(JsStrBuf.Begin().S("Q").N(((-36D) + (ToNum(i_3750) * 8D))).S(" 4.6 ").N(((-32D) + (ToNum(i_3750) * 8D))).S(" 1").End()));
}, 1, "", true)), "join", ref _mc3718[303], ((V)("")))).S("V-8H-40Z\" fill=\"url(#gh)\"/><path d=\"M-40 1").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3759, int _argc3752, V i_3758, V _a3755, V _a3756, V _a3757, V[] _rest3753) => {
return ((V)(JsStrBuf.Begin().S("Q").N(((-36D) + (ToNum(i_3758) * 8D))).S(" 4.6 ").N(((-32D) + (ToNum(i_3758) * 8D))).S(" 1").End()));
}, 1, "", true)), "join", ref _mc3718[304], ((V)("")))).S("V-8H-40Z\" fill=\"url(#fo)\"/><path d=\"M-40 1").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3767, int _argc3760, V i_3766, V _a3763, V _a3764, V _a3765, V[] _rest3761) => {
return ((V)(JsStrBuf.Begin().S("Q").N(((-36D) + (ToNum(i_3766) * 8D))).S(" 4.6 ").N(((-32D) + (ToNum(i_3766) * 8D))).S(" 1").End()));
}, 1, "", true)), "join", ref _mc3718[305], ((V)("")))).S("\" stroke=\"#ffffff\" stroke-width=\"0.6\" fill=\"none\"/>");
s_3705.S("<rect x=\"-40\" y=\"1\" width=\"80\" height=\"3\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#b1)\"/>").S(val_3708.Str).S("<rect x=\"-41\" y=\"-8.6\" width=\"82\" height=\"1.2\" rx=\"0.6\" fill=\"url(#br)\"/>");
cur_3709 = Fn((V _arrowThis3777, int _argc3768, V x0_3774, V w_3775, V flip_3776, V _a3773, V[] _rest3769) => {
MC[] _mc3787 = _mc;
JsStrBuf o_3778 = null;
o_3778 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"").V(x0_3774).S("\" width=\"").V(w_3775).S("\" height=\"27\" fill=\"url(#gh)\"/><rect x=\"").V(x0_3774).S("\" width=\"").V(w_3775).S("\" height=\"27\" fill=\"url(#fo)\"/>").End());
o_3778.S("<path d=\"M").V(x0_3774).S(" 27").V(InvokeC(Call(rep_18, V.Undef, ((V)(Round((ToNum(w_3775) / 5D)))), Fn((V _arrowThis3786, int _argc3779, V i_3785, V _a3782, V _a3783, V _a3784, V[] _rest3780) => {
return ((V)("q1.25 1 2.5 0t2.5 0"));
}, 1, "", true)), "join", ref _mc3787[306], ((V)("")))).S("V25H").V(x0_3774).S("Z\" fill=\"url(#gh)\"/><rect x=\"").V(x0_3774).S("\" y=\"25.4\" width=\"").V(w_3775).S("\" height=\"0.5\" fill=\"#ffffff\" opacity=\"0.7\"/>");
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(0 30)\"><g>").V(Call(at_47, V.Undef, ((V)("skewX")), ((V)(JsStrBuf.Begin().S("0;").N((Truthy(flip_3776) ? (-1.4) : 1.4)).S(";0;").N((Truthy(flip_3776) ? 0.8 : (-0.8))).S(";0").End())), ((V)((7D + (Truthy(flip_3776) ? 1.3 : 0D)))), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(4D))))).S(o_3778.Str).S("</g></g>").End()));
return default;
}, 3, "", true);
s_3705.S("<rect x=\"-38\" y=\"31\" width=\"76\" height=\"27\" fill=\"#000000\" opacity=\"0.1\" filter=\"url(#b1)\"/>").V(Call(cur_3709, V.Undef, ((V)((-37.5))), ((V)(36D)), ((V)(0D)))).V(Call(cur_3709, V.Undef, ((V)(1.5)), ((V)(36D)), ((V)(1D)))).S("<rect x=\"-39\" y=\"29.4\" width=\"78\" height=\"1.2\" rx=\"0.6\" fill=\"url(#br)\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis3795, int _argc3788, V i_3794, V _a3791, V _a3792, V _a3793, V[] _rest3789) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(((-36D) + (ToNum(i_3794) * 5.5)))))).S("\" cy=\"30\" r=\"0.8\" fill=\"none\" stroke=\"#c8983a\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _mc3718[307], ((V)(""))));
s_3705.S("<path d=\"M-14 -0.4V7\" stroke=\"#e8e2d4\" stroke-width=\"0.12\"/><g transform=\"translate(-14 8.6)\"><g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-10 0 -1.6;10 0 -1.6;-10 0 -1.6")), ((V)(4.4)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("<path d=\"M0 -1.6L1.6 0L0 1.6L-1.6 0Z\" fill=\"#e8f4ff\" opacity=\"0.7\" stroke=\"#ffffff\" stroke-width=\"0.12\"/><path d=\"M0 -1.6L0.6 0L0 1.6\" fill=\"#b8d8ff\" opacity=\"0.5\"/></g></g>");
InvokeC(Arr(Arr(((V)("#ff8a8a")), ((V)((-30D))), ((V)(61D))), Arr(((V)("#ffd27a")), ((V)((-27.6))), ((V)(61.6))), Arr(((V)("#9ae0a8")), ((V)((-25D))), ((V)(61.2))), Arr(((V)("#9ab8ff")), ((V)(30D)), ((V)(3D)))), "forEach", ref _mc3718[308], Fn((V _arrowThis3810, int _argc3796, V _a3798, V i_3802, V _a3800, V _a3801, V[] _rest3797) => {
V c_3805 = default;
V x_3807 = default;
V y_3809 = default;
{ V _t3803 = ListOf(_a3798);
{ V _t3804 = GetIdx(_t3803, 0D);
c_3805 = _t3804; }
{ V _t3806 = GetIdx(_t3803, 1D);
x_3807 = _t3806; }
{ V _t3808 = GetIdx(_t3803, 2D);
y_3809 = _t3808; }
}
return ((V)(s_3705.S("<ellipse cx=\"").V(x_3807).S("\" cy=\"").V(y_3809).S("\" rx=\"1\" ry=\"0.5\" fill=\"").V(c_3805).S("\" opacity=\"0.4\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.1;0.6;0.1")), ((V)(4.4)), ((V)((ToNum(i_3802) * 0.6))), Call(SPL_15, V.Undef, ((V)(2D))))).S("</ellipse>").Str));
}, 2, "", true));
s_3705.V(Add(Call(sill_3318, V.Undef, ((V)((-47D))), ((V)(47D)), ((V)(63D)), ((V)("#f1ece0")), ((V)(2D))), Call(bev_3315, V.Undef, ((V)((-39D))), ((V)(66D)), ((V)(78D)), ((V)(4D)), FC_3703, ((V)(0.7)))));
s_3705.V(Add(Call(pot_3324, V.Undef, ((V)(28D)), ((V)(58D)), ((V)(7D)), ((V)(5D)), ((V)("#c8744a"))), Call(sway_3321, V.Undef, ((V)(28D)), ((V)(57.4)), ((V)(1D)), ((V)(2D)), ((V)(5D)), ((V)(0.3)), ((V)(JsStrBuf.Begin().S("<path d=\"M0 0Q-2 -3 -3 -6M0 0Q1 -4 2.6 -7M0 0Q0 -3 -0.4 -4\" stroke=\"#5a7a3a\" stroke-width=\"0.35\" fill=\"none\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-3.6))), ((V)((-1.6)))), Arr(((V)(3.2)), ((V)((-2D)))), Arr(((V)((-1D))), ((V)((-3D)))), Arr(((V)(1.8)), ((V)((-0.8))))), "map", ref _mc3718[309], Fn((V _arrowThis3822, int _argc3811, V _a3813, V _a3814, V _a3815, V _a3816, V[] _rest3812) => {
V x_3819 = default;
V y_3821 = default;
{ V _t3817 = ListOf(_a3813);
{ V _t3818 = GetIdx(_t3817, 0D);
x_3819 = _t3818; }
{ V _t3820 = GetIdx(_t3817, 1D);
y_3821 = _t3820; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3819).S("\" cy=\"").V(y_3821).S("\" r=\"1.8\" fill=\"#5f9a46\"/><circle cx=\"").V(x_3819).S("\" cy=\"").V(y_3821).S("\" r=\"1\" fill=\"none\" stroke=\"#8a6a3a\" stroke-width=\"0.25\" opacity=\"0.5\"/>").End()));
}, 1, "", true)), "join", ref _mc3718[310], ((V)("")))).V(InvokeC(InvokeC(Arr(Arr(((V)((-3D))), ((V)((-6.4)))), Arr(((V)(2.6)), ((V)((-7.4))))), "map", ref _mc3718[312], Fn((V _arrowThis3834, int _argc3823, V _a3825, V _a3826, V _a3827, V _a3828, V[] _rest3824) => {
MC[] _mc3843 = _mc;
V x_3831 = default;
V y_3833 = default;
{ V _t3829 = ListOf(_a3825);
{ V _t3830 = GetIdx(_t3829, 0D);
x_3831 = _t3830; }
{ V _t3832 = GetIdx(_t3829, 1D);
y_3833 = _t3832; }
}
return ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis3842, int _argc3835, V i_3841, V _a3838, V _a3839, V _a3840, V[] _rest3836) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, Add(x_3831, ((V)((1.2 * FdLibm.Cos((ToNum(i_3841) * 0.9)))))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3833, ((V)((1D * FdLibm.Sin((ToNum(i_3841) * 0.9)))))))).S("\" r=\"0.75\" fill=\"").S((NumTruthy((ToNum(i_3841) % 2D)) ? "#e8384a" : "#f0505e")).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc3843[311], ((V)("")))).S("<circle cx=\"").N((ToNum(x_3831) - 0.3)).S("\" cy=\"").N((ToNum(y_3833) - 0.4)).S("\" r=\"0.4\" fill=\"#ff8a90\"/>").End()));
}, 1, "", true)), "join", ref _mc3718[313], ((V)("")))).End())))));
return Lit(ref _sh[70], _ln[70], Arr(((V)((-48D))), ((V)((-16D))), ((V)(96D)), ((V)(88D))), ((V)(s_3705.Str)));
return default;
}, 0, "", true), ref _ic1450[373]);
SetC(WIN_3313, "kgreen", Fn((V _arrowThis3850, int _argc3844, V _a3846, V _a3847, V _a3848, V _a3849, V[] _rest3845) => {
MC[] _mc3906 = _mc;
V R_3851 = default;
V O_3852 = default;
V F_3853 = default;
V FC_3854 = default;
V P_3855 = default;
V Q_3856 = default;
V shelf_3857 = default;
JsStrBuf s_3858 = null;
JsStrBuf sc_3859 = null;
V bar_3860 = default;
V potAt_3861 = default;
double v2_3862 = 0;
R_3851 = Call(rng_13, V.Undef, ((V)("kgr")));
O_3852 = Arr(((V)((-46D))), ((V)(46D)), ((V)((-22D))), ((V)(58D)));
F_3853 = Arr(((V)((-34D))), ((V)(34D)), ((V)((-16D))), ((V)(40D)));
FC_3854 = ((V)("#f4f2ea"));
P_3855 = FnTup((V _arrowThis3872, int _argc3863, V sx_3869, V u_3870, V v_3871, V _a3868, V[] _rest3864) => {
V ox_3873 = default;
V fx_3874 = default;
V oy_3875 = default;
V fy_3876 = default;
ox_3873 = Add(GetI(O_3852, 0), ((V)(((ToNum(GetI(O_3852, 1)) - ToNum(GetI(O_3852, 0))) * ToNum(sx_3869)))));
fx_3874 = Add(GetI(F_3853, 0), ((V)(((ToNum(GetI(F_3853, 1)) - ToNum(GetI(F_3853, 0))) * ToNum(sx_3869)))));
oy_3875 = Add(GetI(O_3852, 2), ((V)(((ToNum(GetI(O_3852, 3)) - ToNum(GetI(O_3852, 2))) * ToNum(v_3871)))));
fy_3876 = Add(GetI(F_3853, 2), ((V)(((ToNum(GetI(F_3853, 3)) - ToNum(GetI(F_3853, 2))) * ToNum(v_3871)))));
return new Tup(Add(ox_3873, ((V)(((ToNum(fx_3874) - ToNum(ox_3873)) * ToNum(u_3870))))), Add(oy_3875, ((V)(((ToNum(fy_3876) - ToNum(oy_3875)) * ToNum(u_3870))))));
return default;
}, 3, "", true);
Q_3856 = Fn((V _arrowThis3887, int _argc3877, V a_3883, V b_3884, V c_3885, V d_3886, V[] _rest3878) => {
MC[] _mc3888 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_3883, b_3884, c_3885, d_3886), "map", ref _mc3888[314], pt_30), "join", ref _mc3888[315], ((V)("L")))).S("Z").End()));
}, 4, "", true);
shelf_3857 = Fn((V _arrowThis3896, int _argc3889, V v_3895, V _a3892, V _a3893, V _a3894, V[] _rest3890) => {
return Call(Q_3856, V.Undef, Call(P_3855, V.Undef, ((V)(0D)), ((V)(0D)), v_3895), Call(P_3855, V.Undef, ((V)(1D)), ((V)(0D)), v_3895), Call(P_3855, V.Undef, ((V)(1D)), ((V)(1D)), v_3895), Call(P_3855, V.Undef, ((V)(0D)), ((V)(1D)), v_3895));
}, 1, "", true);
s_3858 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(WDEF_3314).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8cc4ea\"/><stop offset=\"1\" stop-color=\"#e2f2f6\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.4\" stop-color=\"#fff2b0\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#fff2b0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"zn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9aa4a6\"/><stop offset=\"1\" stop-color=\"#c8cfd0\"/></linearGradient><linearGradient id=\"bm\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff6c8\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#fff6c8\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"br\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.5\" stop-color=\"#d8a848\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient><clipPath id=\"oc\"><rect x=\"-46\" y=\"-22\" width=\"92\" height=\"80\"/></clipPath></defs>").End());
s_3858.S("<rect x=\"-52\" y=\"-28\" width=\"104\" height=\"94\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#b2)\"/>");
sc_3859 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-46\" y=\"-22\" width=\"92\" height=\"80\" fill=\"url(#k)\"/><circle cx=\"26\" cy=\"-10\" r=\"22\" fill=\"url(#sun)\"/>").V(Call(drift_3320, V.Undef, Add(Call(cloud_3319, V.Undef, ((V)((-20D))), ((V)((-12D))), ((V)(0.9)), ((V)("#ffffff"))), Call(cloud_3319, V.Undef, ((V)(14D)), ((V)((-4D))), ((V)(0.6)), ((V)("#ffffff")))), ((V)(92D)), ((V)(70D)))).End());
sc_3859.S("<path d=\"M-46 22Q-24 14 0 20T46 16V58H-46Z\" fill=\"#a8d29a\"/><path d=\"M-46 30Q-20 24 6 30T46 27V58H-46Z\" fill=\"#88bd78\"/>").V(Call(tree_3322, V.Undef, ((V)((-30D))), ((V)(26D)), ((V)(1.8)), ((V)("#5f9a4e")), ((V)(0.2)))).V(Call(tree_3322, V.Undef, ((V)(36D)), ((V)(22D)), ((V)(1.4)), ((V)("#6fa85a")), ((V)(1.1))));
sc_3859.V(InvokeC(Call(rep_18, V.Undef, ((V)(30D)), Fn((V _arrowThis3903, int _argc3897, V _a3899, V _a3900, V _a3901, V _a3902, V[] _rest3898) => {
double x_3904 = 0;
double y_3905 = 0;
x_3904 = ((-44D) + (ToNum(Call(R_3851, V.Undef)) * 88D));
y_3905 = (30D + (ToNum(Call(R_3851, V.Undef)) * 10D));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_3904)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(y_3905)))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_3851, V.Undef)) * 0.5)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#f2a0c0")), ((V)("#ffffff")), ((V)("#f2d24a")), ((V)("#b8a0f0"))), System.Math.Floor((ToNum(Call(R_3851, V.Undef)) * 4D)))).S("\"/>").End()));
return default;
}, 0, "", true)), "join", ref _mc3906[316], ((V)(""))));
sc_3859.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("-30 6;-10 -2;8 4;24 -4;8 2;-14 -4;-30 6")), ((V)(18D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(6D))))).S("<g>").V(Call(at_47, V.Undef, ((V)("scale")), ((V)("1 1;0.2 1;1 1")), ((V)(0.3)))).S("<path d=\"M0 0Q-2.4 -2.6 -2.6 -0.4Q-2 1.4 0 0Q2 1.4 2.6 -0.4Q2.4 -2.6 0 0Z\" fill=\"#f2a63a\"/><path d=\"M0 0Q-1.4 -1.4 -1.6 -0.4M0 0Q1.4 -1.4 1.6 -0.4\" stroke=\"#3a2a1a\" stroke-width=\"0.15\" fill=\"none\"/></g><path d=\"M0 -0.8V0.8\" stroke=\"#3a2a1a\" stroke-width=\"0.35\"/></g>");
s_3858.S("<g clip-path=\"url(#oc)\">").S(sc_3859.Str).S("</g>");
s_3858.S("<path d=\"").V(Call(Q_3856, V.Undef, Arr(GetI(O_3852, 0), GetI(O_3852, 2)), Arr(GetI(F_3853, 0), GetI(F_3853, 2)), Arr(GetI(F_3853, 0), GetI(F_3853, 3)), Arr(GetI(O_3852, 0), GetI(O_3852, 3)))).S("\" fill=\"#e6f2ea\" opacity=\"0.22\"/><path d=\"").V(Call(Q_3856, V.Undef, Arr(GetI(O_3852, 1), GetI(O_3852, 2)), Arr(GetI(F_3853, 1), GetI(F_3853, 2)), Arr(GetI(F_3853, 1), GetI(F_3853, 3)), Arr(GetI(O_3852, 1), GetI(O_3852, 3)))).S("\" fill=\"#ffffff\" opacity=\"0.14\"/><path d=\"").V(Call(Q_3856, V.Undef, Arr(GetI(O_3852, 0), GetI(O_3852, 2)), Arr(GetI(O_3852, 1), GetI(O_3852, 2)), Arr(GetI(F_3853, 1), GetI(F_3853, 2)), Arr(GetI(F_3853, 0), GetI(F_3853, 2)))).S("\" fill=\"#f6fbf8\" opacity=\"0.4\"/>").V(Call(glassRef_3323, V.Undef, GetI(F_3853, 0), GetI(F_3853, 2), ((V)((ToNum(GetI(F_3853, 1)) - ToNum(GetI(F_3853, 0))))), ((V)((ToNum(GetI(F_3853, 3)) - ToNum(GetI(F_3853, 2)))))));
bar_3860 = Fn((V _arrowThis3916, int _argc3907, V a_3913, V b_3914, V w_3915, V _a3912, V[] _rest3908) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(pt_30, V.Undef, a_3913)).S("L").V(Call(pt_30, V.Undef, b_3914)).S("\" stroke=\"").V(Call(shade_10, V.Undef, FC_3854, ((V)(0.8)))).S("\" stroke-width=\"").V(w_3915).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(pt_30, V.Undef, a_3913)).S("L").V(Call(pt_30, V.Undef, b_3914)).S("\" stroke=\"").V(FC_3854).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3915) * 0.6))))).S("\" stroke-linecap=\"round\"/>").End()));
}, 3, "", true);
s_3858.V(Add(Add(Add(Add(Call(bar_3860, V.Undef, Arr(GetI(F_3853, 0), GetI(F_3853, 2)), Arr(GetI(F_3853, 1), GetI(F_3853, 2)), ((V)(1.6))), Call(bar_3860, V.Undef, Arr(GetI(F_3853, 0), GetI(F_3853, 3)), Arr(GetI(F_3853, 1), GetI(F_3853, 3)), ((V)(1.6)))), Call(bar_3860, V.Undef, Arr(GetI(F_3853, 0), GetI(F_3853, 2)), Arr(GetI(F_3853, 0), GetI(F_3853, 3)), ((V)(1.6)))), Call(bar_3860, V.Undef, Arr(GetI(F_3853, 1), GetI(F_3853, 2)), Arr(GetI(F_3853, 1), GetI(F_3853, 3)), ((V)(1.6)))), Call(bar_3860, V.Undef, Arr(((V)(0D)), GetI(F_3853, 2)), Arr(((V)(0D)), GetI(F_3853, 3)), ((V)(1.2)))));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)))), "forEach", ref _mc3906[317], Fn((V _arrowThis3926, int _argc3917, V _a3919, V _a3920, V _a3921, V _a3922, V[] _rest3918) => {
V sx_3925 = default;
{ V _t3923 = ListOf(_a3919);
{ V _t3924 = GetIdx(_t3923, 0D);
sx_3925 = _t3924; }
}
s_3858.V(Add(Add(Call(bar_3860, V.Undef, Call(P_3855, V.Undef, sx_3925, ((V)(0D)), ((V)(0D))), Call(P_3855, V.Undef, sx_3925, ((V)(1D)), ((V)(0D))), ((V)(1.6))), Call(bar_3860, V.Undef, Call(P_3855, V.Undef, sx_3925, ((V)(0D)), ((V)(1D))), Call(P_3855, V.Undef, sx_3925, ((V)(1D)), ((V)(1D))), ((V)(1.6)))), Call(bar_3860, V.Undef, Call(P_3855, V.Undef, sx_3925, ((V)(0.5)), ((V)(0D))), Call(P_3855, V.Undef, sx_3925, ((V)(0.5)), ((V)(1D))), ((V)(1D)))));
return default;
}, 1, "", true));
s_3858.S("<path d=\"").V(Call(shelf_3857, V.Undef, ((V)(1D)))).S("\" fill=\"url(#zn)\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(70D)), Fn((V _arrowThis3933, int _argc3927, V _a3929, V _a3930, V _a3931, V _a3932, V[] _rest3928) => {
V sx_3934 = default;
V u_3935 = default;
Tup p_3936 = default;
double k_3937 = 0;
sx_3934 = Call(R_3851, V.Undef);
u_3935 = Call(R_3851, V.Undef);
p_3936 = CallT(P_3855, V.Undef, sx_3934, u_3935, ((V)(1D)));
k_3937 = (1D - (0.27 * ToNum(u_3935)));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, p_3936.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(p_3936.Get(1)) - 0.3))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)(((0.5 + (ToNum(Call(R_3851, V.Undef)) * 0.5)) * k_3937))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(((0.3 + (ToNum(Call(R_3851, V.Undef)) * 0.25)) * k_3937))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#d8d0c0")), ((V)("#b8b0a2")), ((V)("#e8e2d6")), ((V)("#a09888"))), System.Math.Floor((ToNum(Call(R_3851, V.Undef)) * 4D)))).S("\"/>").End()));
return default;
}, 0, "", true)), "join", ref _mc3906[318], ((V)(""))));
potAt_3861 = Fn((V _arrowThis3949, int _argc3938, V sx_3944, V u_3945, V v_3946, V h_3947, V[] _rest3939) => {
Tup p_3950 = default;
double k_3951 = 0;
V ph_3948 = default;
ph_3948 = (_argc3938 > 4 ? _rest3939[0] : V.Undef);
p_3950 = CallT(P_3855, V.Undef, sx_3944, u_3945, v_3946);
k_3951 = (1D - (0.27 * ToNum(u_3945)));
return Add(Call(pot_3324, V.Undef, p_3950.Get(0), ((V)((ToNum(p_3950.Get(1)) - (4.6 * k_3951)))), ((V)((6.4 * k_3951))), ((V)((4.6 * k_3951)))), Call(herb_3326, V.Undef, h_3947, p_3950.Get(0), ((V)((ToNum(p_3950.Get(1)) - (5.6 * k_3951)))), ((V)((0.95 * k_3951))), ph_3948));
return default;
}, 5, "", true);
s_3858.V(Add(Add(Call(potAt_3861, V.Undef, ((V)(0.22)), ((V)(0.85)), ((V)(1D)), ((V)("chive")), ((V)(0.4))), Call(potAt_3861, V.Undef, ((V)(0.5)), ((V)(0.85)), ((V)(1D)), ((V)("rose")), ((V)(1.1)))), Call(potAt_3861, V.Undef, ((V)(0.78)), ((V)(0.85)), ((V)(1D)), ((V)("mint")), ((V)(2D)))));
v2_3862 = 0.52;
s_3858.S("<path d=\"").V(Call(shelf_3857, V.Undef, ((V)(v2_3862)))).S("\" fill=\"#e8f6f4\" opacity=\"0.4\"/><path d=\"M").V(Call(pt_30, V.Undef, Call(P_3855, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(v2_3862))))).S("L").V(Call(pt_30, V.Undef, Call(P_3855, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(v2_3862))))).S("\" stroke=\"#bfe0dc\" stroke-width=\"0.9\"/><path d=\"M").V(Call(pt_30, V.Undef, Call(P_3855, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(v2_3862))))).S("L").V(Call(pt_30, V.Undef, Call(P_3855, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(v2_3862))))).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\" transform=\"translate(0 -0.3)\"/>").V(InvokeC(InvokeC(Arr(((V)(0.02)), ((V)(0.98))), "map", ref _mc3906[319], Fn((V _arrowThis3959, int _argc3952, V sx_3958, V _a3955, V _a3956, V _a3957, V[] _rest3953) => {
Tup p_3960 = default;
p_3960 = CallT(P_3855, V.Undef, sx_3958, ((V)(0.2)), ((V)(v2_3862)));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, p_3960.Get(0))).S(" ").V(Call(f1_16, V.Undef, Add(p_3960.Get(1), ((V)(0.4))))).S("l").N((LtN(sx_3958, 0.5) ? 1.6 : (-1.6))).S(" 2.4\" stroke=\"url(#br)\" stroke-width=\"0.7\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc3906[320], ((V)(""))));
s_3858.V(Add(Add(Call(potAt_3861, V.Undef, ((V)(0.25)), ((V)(0.5)), ((V)(v2_3862)), ((V)("thyme")), ((V)(0.8))), Call(potAt_3861, V.Undef, ((V)(0.5)), ((V)(0.5)), ((V)(v2_3862)), ((V)("pars")), ((V)(1.7)))), Call(potAt_3861, V.Undef, ((V)(0.75)), ((V)(0.5)), ((V)(v2_3862)), ((V)("basil")), ((V)(2.6)))));
s_3858.V(Add(Add(Call(potAt_3861, V.Undef, ((V)(0.18)), ((V)(0.22)), ((V)(1D)), ((V)("basil")), ((V)(0.2))), Call(potAt_3861, V.Undef, ((V)(0.5)), ((V)(0.22)), ((V)(1D)), ((V)("thyme")), ((V)(1.4)))), Call(potAt_3861, V.Undef, ((V)(0.82)), ((V)(0.22)), ((V)(1D)), ((V)("pars")), ((V)(2.2)))));
InvokeC(Arr(Arr(((V)(0.18)), ((V)("BASIL"))), Arr(((V)(0.82)), ((V)("PARSLEY")))), "forEach", ref _mc3906[321], Fn((V _arrowThis3972, int _argc3961, V _a3963, V _a3964, V _a3965, V _a3966, V[] _rest3962) => {
Tup p_3973 = default;
V sx_3969 = default;
V t_3971 = default;
{ V _t3967 = ListOf(_a3963);
{ V _t3968 = GetIdx(_t3967, 0D);
sx_3969 = _t3968; }
{ V _t3970 = GetIdx(_t3967, 1D);
t_3971 = _t3970; }
}
p_3973 = CallT(P_3855, V.Undef, sx_3969, ((V)(0.22)), ((V)(1D)));
s_3858.S("<g transform=\"translate(").V(Call(f1_16, V.Undef, Add(p_3973.Get(0), ((V)(2.4))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(p_3973.Get(1)) - 8.6))))).S(")\"><path d=\"M0 0V3.4\" stroke=\"#c8b088\" stroke-width=\"0.3\"/><rect x=\"-2.2\" y=\"-1.4\" width=\"4.4\" height=\"1.6\" rx=\"0.2\" fill=\"#f4ecd8\"/><text y=\"-0.2\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"0.9\" fill=\"#6a5a3a\">").V(t_3971).S("</text></g>");
return default;
}, 1, "", true));
s_3858.S("<g opacity=\"0.7\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.5;0.85;0.5")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("<path d=\"M34 -16L46 -22L10 58L-4 58Z\" fill=\"url(#bm)\"/><path d=\"M18 -16L26 -16L-14 58L-22 58Z\" fill=\"url(#bm)\" opacity=\"0.6\"/></g>");
s_3858.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("0 0;0 0;0 18")), ((V)(16D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.5;1\" calcMode=\"spline\" keySplines=\"0 0 1 1;0.5 0 1 1\"")))).S("<ellipse cx=\"-20\" cy=\"-8\" rx=\"0.5\" ry=\"0.7\" fill=\"#ffffff\" opacity=\"0.7\"/><path d=\"M-20 -8.4V-14\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"0.3\"/></g>").V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis3980, int _argc3974, V _a3976, V _a3977, V _a3978, V _a3979, V[] _rest3975) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, Add(GetI(F_3853, 0), ((V)((ToNum(Call(R_3851, V.Undef)) * 68D)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(GetI(F_3853, 2), ((V)((ToNum(Call(R_3851, V.Undef)) * 18D)))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.15 + (ToNum(Call(R_3851, V.Undef)) * 0.2)))))).S("\" fill=\"#ffffff\" opacity=\"0.5\"/>").End()));
}, 0, "", true)), "join", ref _mc3906[322], ((V)(""))));
s_3858.V(Add(Add(Call(ring_3316, V.Undef, ((V)((-50D))), ((V)((-26D))), ((V)(50D)), ((V)(61D)), ((V)(4D)), FC_3854, ((V)(1D))), Call(sill_3318, V.Undef, ((V)((-54D))), ((V)(54D)), ((V)(60D)), ((V)("#e8e2d4")), ((V)(2D)))), Call(bev_3315, V.Undef, ((V)((-46D))), ((V)(63D)), ((V)(92D)), ((V)(3.6)), FC_3854, ((V)(0.6)))));
s_3858.S("<g transform=\"translate(-40 55.8)\"><ellipse cx=\"2\" cy=\"4.4\" rx=\"4\" ry=\"0.8\" fill=\"#000000\" opacity=\"0.22\" filter=\"url(#b1)\"/><path d=\"M0 0H4.4L4.8 4.2H-0.4Z\" fill=\"url(#br)\"/><path d=\"M4.4 1.2L8.4 -2.6\" stroke=\"url(#br)\" stroke-width=\"0.9\" stroke-linecap=\"round\"/><ellipse cx=\"8.6\" cy=\"-2.8\" rx=\"0.7\" ry=\"1\" fill=\"#c8983a\" transform=\"rotate(40 8.6 -2.8)\"/><path d=\"M0 0Q2.2 -3.4 4.4 0\" stroke=\"#b8892e\" stroke-width=\"0.5\" fill=\"none\"/><rect x=\"0.6\" y=\"0.6\" width=\"0.6\" height=\"3\" fill=\"#fff4c8\" opacity=\"0.6\"/></g>");
return Lit(ref _sh[71], _ln[71], Arr(((V)((-56D))), ((V)((-30D))), ((V)(112D)), ((V)(98D))), ((V)(s_3858.Str)));
return default;
}, 0, "", true), ref _ic1450[374]);
SetC(WIN_3313, "kaccord", Fn((V _arrowThis3987, int _argc3981, V _a3983, V _a3984, V _a3985, V _a3986, V[] _rest3982) => {
MC[] _mc4015 = _mc;
V R_3988 = default;
double N_3989 = 0;
double X0_3990 = 0;
double X1_3991 = 0;
double WP_3992 = 0;
double YT_3993 = 0;
double YB_3994 = 0;
double YC_3995 = 0;
double YM_3996 = 0;
V ST_3997 = default;
JsStrBuf s_3998 = null;
JsStrBuf sc_3999 = null;
JsStrBuf li_4000 = null;
V sm_4001 = default;
V KF_4002 = default;
V KT_4003 = default;
V E_4004 = default;
V vals_4005 = default;
V coupe_4006 = default;
R_3988 = Call(rng_13, V.Undef, ((V)("kac")));
N_3989 = 6D;
X0_3990 = (-62D);
X1_3991 = 62D;
WP_3992 = ((X1_3991 - X0_3990) / N_3989);
YT_3993 = (-22D);
YB_3994 = 40D;
YC_3995 = 9D;
YM_3996 = (YT_3993 + ((YB_3994 - YT_3993) * 0.36));
ST_3997 = ((V)("#1d1e20"));
s_3998 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs>").V(WDEF_3314).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9cc0da\"/><stop offset=\"0.55\" stop-color=\"#f4d6a8\"/><stop offset=\"1\" stop-color=\"#f8c88a\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff4d0\"/><stop offset=\"0.3\" stop-color=\"#ffd48a\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffc06a\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"wn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8a5a36\"/><stop offset=\"1\" stop-color=\"#5a3620\"/></linearGradient><linearGradient id=\"wf\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7a4a2a\"/><stop offset=\"0.2\" stop-color=\"#5e3a22\"/><stop offset=\"1\" stop-color=\"#3e2414\"/></linearGradient>").S("<linearGradient id=\"gl\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"0.4\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#2a3a4a\" stop-opacity=\"0.12\"/></linearGradient>").S("<linearGradient id=\"br\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.5\" stop-color=\"#d8a848\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient><radialGradient id=\"bl\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff2c0\"/><stop offset=\"1\" stop-color=\"#ffd27a\" stop-opacity=\"0\"/></radialGradient><clipPath id=\"oc\"><rect x=\"-62\" y=\"-22\" width=\"124\" height=\"62\"/></clipPath></defs>").End());
s_3998.S("<rect x=\"-68\" y=\"-28\" width=\"138\" height=\"84\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#b2)\"/>");
sc_3999 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-62\" y=\"-22\" width=\"124\" height=\"62\" fill=\"url(#k)\"/><circle cx=\"34\" cy=\"12\" r=\"22\" fill=\"url(#sun)\"/><circle cx=\"34\" cy=\"12\" r=\"4.2\" fill=\"#fff2c8\"/>").V(Call(drift_3320, V.Undef, Add(Call(cloud_3319, V.Undef, ((V)((-30D))), ((V)((-14D))), ((V)(0.8)), ((V)("#fbe8d0"))), Call(cloud_3319, V.Undef, ((V)(10D)), ((V)((-17D))), ((V)(0.6)), ((V)("#fbe8d0")))), ((V)(124D)), ((V)(90D)))).End());
sc_3999.S("<path d=\"M-62 14Q-40 6 -20 12T20 9T62 12V40H-62Z\" fill=\"#c8a68a\"/><path d=\"M-62 18Q-34 13 -6 18T62 16V40H-62Z\" fill=\"#a88e76\"/>");
sc_3999.S("<path d=\"M-62 26H62V40H-62Z\" fill=\"#e8d6b8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis4014, int _argc4007, V i_4013, V _a4010, V _a4011, V _a4012, V[] _rest4008) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((-62D) + (ToNum(i_4013) * 16D))).S(" 26L").V(Call(f1_16, V.Undef, ((V)((((-62D) + (ToNum(i_4013) * 16D)) + (((ToNum(i_4013) * 16D) - 62D) * 0.3)))))).S(" 40\" stroke=\"#cdb894\" stroke-width=\"0.2\"/>").End()));
}, 1, "", true)), "join", ref _mc4015[323], ((V)("")))).S("<path d=\"M-62 31H62M-62 36H62\" stroke=\"#cdb894\" stroke-width=\"0.2\"/>");
sc_3999.V(Call(sway_3321, V.Undef, ((V)((-46D))), ((V)(30D)), ((V)(1D)), ((V)(1.5)), ((V)(6D)), ((V)(0.4)), ((V)(JsStrBuf.Begin().S("<path d=\"M-1 0L-0.6 -14H0.6L1 0Z\" fill=\"#6a5a46\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis4023, int _argc4016, V i_4022, V _a4019, V _a4020, V _a4021, V[] _rest4017) => {
double a_4024 = 0;
double d_4025 = 0;
a_4024 = (((-PI_11) / 2D) + ((ToNum(i_4022) - 6.5) * 0.22));
d_4025 = (7D + ((ToNum(i_4022) % 3D) * 2D));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)(((FdLibm.Cos(a_4024) * d_4025) * 0.8))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((((-14D) + ((FdLibm.Sin(a_4024) * d_4025) * 0.5)) + 4D))))).S("\" rx=\"3.6\" ry=\"1.8\" fill=\"").S((NumTruthy((ToNum(i_4022) % 2D)) ? "#8a9a6e" : "#7a8a5e")).S("\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc4015[324], ((V)("")))).End())))).S("<path d=\"M-51 30H-41L-42 37H-50Z\" fill=\"#c8b8a0\"/><rect x=\"-51.6\" y=\"29\" width=\"11.2\" height=\"1.6\" fill=\"#ddd0b8\"/>");
li_4000 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-62D))), ((V)((-16D))), ((V)(0D)), ((V)((-10D))), ((V)("a"))), Arr(((V)(0D)), ((V)((-10D))), ((V)(62D)), ((V)((-18D))), ((V)("b")))), "forEach", ref _mc4015[325], Fn((V _arrowThis4044, int _argc4026, V _a4028, V j_4032, V _a4030, V _a4031, V[] _rest4027) => {
double my_4045 = 0;
V x0_4035 = default;
V y0_4037 = default;
V x1_4039 = default;
V y1_4041 = default;
V k_4043 = default;
{ V _t4033 = ListOf(_a4028);
{ V _t4034 = GetIdx(_t4033, 0D);
x0_4035 = _t4034; }
{ V _t4036 = GetIdx(_t4033, 1D);
y0_4037 = _t4036; }
{ V _t4038 = GetIdx(_t4033, 2D);
x1_4039 = _t4038; }
{ V _t4040 = GetIdx(_t4033, 3D);
y1_4041 = _t4040; }
{ V _t4042 = GetIdx(_t4033, 4D);
k_4043 = _t4042; }
}
my_4045 = (Max(ToNum(y0_4037), ToNum(y1_4041)) + 5D);
li_4000.S("<path d=\"M").V(x0_4035).S(" ").V(y0_4037).S("Q").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(x0_4035, x1_4039)) / 2D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((my_4045 + 3D))))).S(" ").V(x1_4039).S(" ").V(y1_4041).S("\" stroke=\"#3a3028\" stroke-width=\"0.25\" fill=\"none\"/>");
{
double i_4046 = 0;
i_4046 = 1D;
while (true) {
if (!((i_4046 < 9D))) break;
double t_4048 = 0;
double x_4049 = 0;
double y_4050 = 0;
t_4048 = (i_4046 / 9D);
x_4049 = (((((1D - t_4048) * (1D - t_4048)) * ToNum(x0_4035)) + ((((2D * t_4048) * (1D - t_4048)) * ToNum(Add(x0_4035, x1_4039))) / 2D)) + ((t_4048 * t_4048) * ToNum(x1_4039)));
y_4050 = (((((1D - t_4048) * (1D - t_4048)) * ToNum(y0_4037)) + (((2D * t_4048) * (1D - t_4048)) * (my_4045 + 3D))) + ((t_4048 * t_4048) * ToNum(y1_4041)));
li_4000.S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_4049)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((y_4050 + 1.6))))).S("\" r=\"2.4\" fill=\"url(#bl)\" opacity=\"0.6\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.75;0.4")), ((V)((3D + (i_4046 % 3D)))), Add(((V)((i_4046 * 0.4))), j_4032), Call(SPL_15, V.Undef, ((V)(2D))))).S("</circle><path d=\"M").V(Call(f1_16, V.Undef, ((V)(x_4049)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_4050)))).S("v0.6\" stroke=\"#3a3028\" stroke-width=\"0.4\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)(x_4049)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((y_4050 + 1.4))))).S("\" rx=\"0.55\" ry=\"0.8\" fill=\"#fff0c0\"/>");
i_4046++;
}
}
return default;
}, 2, "", true));
sc_3999.S("<g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-0.6 0 -20;0.6 0 -20;-0.6 0 -20")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S(li_4000.Str).S("</g>");
sc_3999.V(InvokeC(InvokeC(Arr(((V)((-14D))), ((V)(14D))), "map", ref _mc4015[326], Fn((V _arrowThis4058, int _argc4051, V x_4057, V _a4054, V _a4055, V _a4056, V[] _rest4052) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_4057).S(" 34)\"><path d=\"M-3 0L-3.6 6M3 0L3.6 6M-2.6 3.4H2.6\" stroke=\"#3a3028\" stroke-width=\"0.4\"/><ellipse rx=\"3.6\" ry=\"1.1\" fill=\"#c8a878\"/><ellipse cy=\"-0.2\" rx=\"3.2\" ry=\"0.8\" fill=\"#dcc090\"/><path d=\"M-3 -0.2H3M-2.4 0.3H2.4\" stroke=\"#a8885a\" stroke-width=\"0.12\"/></g>").End()));
}, 1, "", true)), "join", ref _mc4015[327], ((V)(""))));
s_3998.S("<g clip-path=\"url(#oc)\">").S(sc_3999.Str).S("</g>");
s_3998.S("<path d=\"M-64 35H64L64 40H-64Z\" fill=\"url(#wn)\"/><path d=\"M-64 35H64\" stroke=\"#b07a4a\" stroke-width=\"0.3\"/>");
s_3998.V(Call(ring_3316, V.Undef, ((V)((-66D))), ((V)((-26D))), ((V)(66D)), ((V)(41D)), ((V)(4D)), ST_3997, ((V)(0.6)))).S("<rect x=\"-62\" y=\"-22.2\" width=\"124\" height=\"1\" fill=\"#3a3c40\"/><rect x=\"-62\" y=\"39.6\" width=\"124\" height=\"0.6\" fill=\"#3a3c40\"/>");
sm_4001 = Fn((V _arrowThis4066, int _argc4059, V x_4065, V _a4062, V _a4063, V _a4064, V[] _rest4060) => {
return ((V)(((ToNum(x_4065) * ToNum(x_4065)) * (3D - (2D * ToNum(x_4065))))));
}, 1, "", true);
KF_4002 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0.14)), ((V)(0D))));
{
double i_4067 = 0;
i_4067 = 1D;
while (true) {
if (!((i_4067 <= 8D))) break;
PushC(KF_4002, ref _mc4015[328], Arr(((V)((0.14 + ((0.2 * i_4067) / 8D)))), ((V)(H4069((i_4067 / 8D))))));
i_4067++;
}
}
PushC(KF_4002, ref _mc4015[329], Arr(((V)(0.62)), ((V)(1D))));
{
double i_4070 = 0;
i_4070 = 1D;
while (true) {
if (!((i_4070 <= 8D))) break;
PushC(KF_4002, ref _mc4015[330], Arr(((V)((0.62 + ((0.2 * i_4070) / 8D)))), ((V)((1D - H4069((i_4070 / 8D)))))));
i_4070++;
}
}
PushC(KF_4002, ref _mc4015[331], Arr(((V)(1D)), ((V)(0D))));
KT_4003 = ((V)(JsStrBuf.Begin().S(" keyTimes=\"").V(InvokeC(InvokeC(KF_4002, "map", ref _mc4015[332], Fn((V _arrowThis4079, int _argc4072, V k_4078, V _a4075, V _a4076, V _a4077, V[] _rest4073) => {
return Call(n4_17, V.Undef, GetI(k_4078, 0));
}, 1, "", true)), "join", ref _mc4015[333], ((V)(";")))).S("\"").End()));
E_4004 = Fn((V _arrowThis4088, int _argc4080, V j_4086, V f_4087, V _a4084, V _a4085, V[] _rest4081) => {
double th_4089 = 0;
double x_4090 = 0;
double d_4091 = 0;
double k_4092 = 0;
th_4089 = (ToNum(f_4087) * 1.38);
x_4090 = (X0_3990 + ((ToNum(j_4086) * WP_3992) * FdLibm.Cos(th_4089)));
d_4091 = (((ToNum(j_4086) % 2D) * WP_3992) * FdLibm.Sin(th_4089));
k_4092 = (1D + (d_4091 * 0.0045));
return Arr(((V)(x_4090)), ((V)((YC_3995 + ((YT_3993 - YC_3995) * k_4092)))), ((V)((YC_3995 + ((YB_3994 - YC_3995) * k_4092)))), ((V)((YC_3995 + ((YM_3996 - YC_3995) * k_4092)))));
return default;
}, 2, "", true);
vals_4005 = Fn((V _arrowThis4100, int _argc4093, V fn_4099, V _a4096, V _a4097, V _a4098, V[] _rest4094) => {
MC[] _mc4111 = _mc;
return InvokeC(InvokeC(KF_4002, "map", ref _mc4111[334], Fn((V _arrowThis4110, int _argc4101, V _a4103, V _a4104, V _a4105, V _a4106, V[] _rest4102) => {
V f_4109 = default;
{ V _t4107 = ListOf(_a4103);
{ V _t4108 = GetIdx(_t4107, 1D);
f_4109 = _t4108; }
}
return Call(fn_4099, V.Undef, f_4109);
}, 1, "", true)), "join", ref _mc4111[335], ((V)(";")));
}, 1, "", true);
{
V i_4112 = default;
i_4112 = ((V)(0D));
while (true) {
V i_4112_it = i_4112;
if (!(LtN(i_4112_it, N_3989))) break;
V dP_4114 = default;
V dM_4115 = default;
V d0_4116 = default;
V A_4117 = default;
dP_4114 = Fn((V _arrowThis4125, int _argc4118, V f_4124, V _a4121, V _a4122, V _a4123, V[] _rest4119) => {
Tup a_4126 = default;
Tup b_4127 = default;
a_4126 = CallT(E_4004, V.Undef, i_4112_it, f_4124);
b_4127 = CallT(E_4004, V.Undef, Add(i_4112_it, ((V)(1D))), f_4124);
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, a_4126.Get(0))).S(" ").V(Call(f1_16, V.Undef, a_4126.Get(1))).S("L").V(Call(f1_16, V.Undef, b_4127.Get(0))).S(" ").V(Call(f1_16, V.Undef, b_4127.Get(1))).S("L").V(Call(f1_16, V.Undef, b_4127.Get(0))).S(" ").V(Call(f1_16, V.Undef, b_4127.Get(2))).S("L").V(Call(f1_16, V.Undef, a_4126.Get(0))).S(" ").V(Call(f1_16, V.Undef, a_4126.Get(2))).S("Z").End()));
return default;
}, 1, "", true);
dM_4115 = Fn((V _arrowThis4135, int _argc4128, V f_4134, V _a4131, V _a4132, V _a4133, V[] _rest4129) => {
Tup a_4136 = default;
Tup b_4137 = default;
a_4136 = CallT(E_4004, V.Undef, i_4112_it, f_4134);
b_4137 = CallT(E_4004, V.Undef, Add(i_4112_it, ((V)(1D))), f_4134);
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, a_4136.Get(0))).S(" ").V(Call(f1_16, V.Undef, a_4136.Get(3))).S("L").V(Call(f1_16, V.Undef, b_4137.Get(0))).S(" ").V(Call(f1_16, V.Undef, b_4137.Get(3))).End()));
return default;
}, 1, "", true);
d0_4116 = Call(dP_4114, V.Undef, ((V)(0D)));
A_4117 = Fn((V _arrowThis4146, int _argc4138, V nm_4144, V fn_4145, V _a4142, V _a4143, V[] _rest4139) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(nm_4144).S("\" values=\"").V(Call(vals_4005, V.Undef, fn_4145)).S("\" dur=\"36s\"").V(KT_4003).S(" repeatCount=\"indefinite\"/>").End()));
}, 2, "", true);
s_3998.S("<path d=\"").V(d0_4116).S("\" fill=\"#b8d0dc\" opacity=\"0.12\">").V(Call(A_4117, V.Undef, ((V)("d")), dP_4114)).S("</path><path d=\"").V(d0_4116).S("\" fill=\"url(#gl)\">").V(Call(A_4117, V.Undef, ((V)("d")), dP_4114)).S("</path><path d=\"").V(d0_4116).S("\" fill=\"#ffffff\" opacity=\"0.04\">").V(Call(A_4117, V.Undef, ((V)("d")), dP_4114)).V(Call(A_4117, V.Undef, ((V)("opacity")), Fn((V _arrowThis4154, int _argc4147, V f_4153, V _a4150, V _a4151, V _a4152, V[] _rest4148) => {
return Call(n4_17, V.Undef, ((V)((0.04 + ((NumTruthy((ToNum(i_4112_it) % 2D)) ? 0.05 : 0.3) * FdLibm.Sin((ToNum(f_4153) * 1.38)))))));
}, 1, "", true))).S("</path>").S("<path d=\"").V(d0_4116).S("\" fill=\"none\" stroke=\"").V(ST_3997).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\">").V(Call(A_4117, V.Undef, ((V)("d")), dP_4114)).S("</path><path d=\"").V(Call(dM_4115, V.Undef, ((V)(0D)))).S("\" stroke=\"").V(ST_3997).S("\" stroke-width=\"0.9\">").V(Call(A_4117, V.Undef, ((V)("d")), dM_4115)).S("</path><path d=\"").V(d0_4116).S("\" fill=\"none\" stroke=\"#5a5e66\" stroke-width=\"0.2\" transform=\"translate(-0.35 -0.35)\">").V(Call(A_4117, V.Undef, ((V)("d")), dP_4114)).S("</path>");
i_4112 = i_4112_it;
PostInc(ref i_4112, 1D);
}
}
{
V hP_4155 = default;
hP_4155 = Fn((V _arrowThis4163, int _argc4156, V f_4162, V _a4159, V _a4160, V _a4161, V[] _rest4157) => {
Tup e_4164 = default;
double k_4165 = 0;
e_4164 = CallT(E_4004, V.Undef, ((V)(N_3989)), f_4162);
k_4165 = ((ToNum(e_4164.Get(2)) - ToNum(e_4164.Get(1))) / (YB_3994 - YT_3993));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, ((V)((ToNum(e_4164.Get(0)) - 1.4))))).S(" ").V(Call(f1_16, V.Undef, ((V)((YC_3995 - (5D * k_4165)))))).S("V").V(Call(f1_16, V.Undef, ((V)((YC_3995 + (5D * k_4165)))))).End()));
return default;
}, 1, "", true);
s_3998.S("<path d=\"").V(Call(hP_4155, V.Undef, ((V)(0D)))).S("\" stroke=\"url(#br)\" stroke-width=\"0.9\" stroke-linecap=\"round\"><animate attributeName=\"d\" values=\"").V(Call(vals_4005, V.Undef, hP_4155)).S("\" dur=\"36s\"").V(KT_4003).S(" repeatCount=\"indefinite\"/></path>");
}
s_3998.S("<path d=\"M-66 40H66L68 44H-68Z\" fill=\"url(#wn)\"/><path d=\"M-66 40.2H66\" stroke=\"#c08a58\" stroke-width=\"0.25\" opacity=\"0.8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis4172, int _argc4166, V _a4168, V _a4169, V _a4170, V _a4171, V[] _rest4167) => {
double y_4173 = 0;
y_4173 = (40.6 + (ToNum(Call(R_3988, V.Undef)) * 3D));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-66D) + (ToNum(Call(R_3988, V.Undef)) * 40D)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_4173)))).S("h").V(Call(f1_16, V.Undef, ((V)((20D + (ToNum(Call(R_3988, V.Undef)) * 60D)))))).S("\" stroke=\"#4a2a16\" stroke-width=\"0.12\" opacity=\"0.4\"/>").End()));
return default;
}, 0, "", true)), "join", ref _mc4015[336], ((V)("")))).S("<rect x=\"-68\" y=\"44\" width=\"136\" height=\"4.6\" fill=\"url(#wf)\"/><rect x=\"-68\" y=\"44\" width=\"136\" height=\"0.4\" fill=\"#d8a070\" opacity=\"0.7\"/><rect x=\"-68\" y=\"48.6\" width=\"136\" height=\"2\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#b1)\"/>");
s_3998.S("<g filter=\"url(#b2)\"><ellipse cx=\"0\" cy=\"42.4\" rx=\"40\" ry=\"1.8\" fill=\"#ffd89a\" opacity=\"0.25\"/></g>");
coupe_4006 = Fn((V _arrowThis4182, int _argc4174, V x_4180, V c_4181, V _a4178, V _a4179, V[] _rest4175) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_4180).S(" 42.6)\"><ellipse rx=\"2\" ry=\"0.4\" fill=\"#000000\" opacity=\"0.25\"/><path d=\"M-1.4 0H1.4L0.2 -0.4V-4L2.8 -5.6Q0 -7.2 -2.8 -5.6L-0.2 -4V-0.4Z\" fill=\"#ffffff\" opacity=\"0.35\" stroke=\"#ffffff\" stroke-width=\"0.15\" stroke-opacity=\"0.8\"/><path d=\"M-2.6 -5.6Q0 -4.4 2.6 -5.6Q0 -6.4 -2.6 -5.6Z\" fill=\"").V(c_4181).S("\" opacity=\"0.85\"/><circle cx=\"2.2\" cy=\"-6\" r=\"0.7\" fill=\"#f0a030\"/><path d=\"M-2 -5.8L-1 -6.6\" stroke=\"#ffffff\" stroke-width=\"0.2\" opacity=\"0.8\"/></g>").End()));
}, 2, "", true);
s_3998.V(Add(Call(coupe_4006, V.Undef, ((V)((-12D))), ((V)("#f08a4a"))), Call(coupe_4006, V.Undef, ((V)((-6D))), ((V)("#e8603a"))))).S("<g transform=\"translate(16 42.6)\"><ellipse rx=\"4.4\" ry=\"0.6\" fill=\"#000000\" opacity=\"0.25\"/><path d=\"M-4 -2.4Q0 0.8 4 -2.4Z\" fill=\"url(#br)\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-2D))), ((V)((-2.6)))), Arr(((V)(0.4)), ((V)((-3D)))), Arr(((V)(2.4)), ((V)((-2.5)))), Arr(((V)((-0.8))), ((V)((-3.9)))), Arr(((V)(1.4)), ((V)((-4D))))), "map", ref _mc4015[337], Fn((V _arrowThis4194, int _argc4183, V _a4185, V _a4186, V _a4187, V _a4188, V[] _rest4184) => {
V x_4191 = default;
V y_4193 = default;
{ V _t4189 = ListOf(_a4185);
{ V _t4190 = GetIdx(_t4189, 0D);
x_4191 = _t4190; }
{ V _t4192 = GetIdx(_t4189, 1D);
y_4193 = _t4192; }
}
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_4191).S("\" cy=\"").V(y_4193).S("\" rx=\"1.4\" ry=\"1.1\" fill=\"#f2d43a\"/><ellipse cx=\"").N((ToNum(x_4191) - 0.4)).S("\" cy=\"").N((ToNum(y_4193) - 0.4)).S("\" rx=\"0.5\" ry=\"0.35\" fill=\"#fff4a0\"/>").End()));
}, 1, "", true)), "join", ref _mc4015[338], ((V)("")))).S("<path d=\"M-1 -4.8q1 -1.2 2 -0.6\" stroke=\"#4a7a2a\" stroke-width=\"0.4\" fill=\"none\"/></g>");
return Lit(ref _sh[72], _ln[72], Arr(((V)((-72D))), ((V)((-30D))), ((V)(144D)), ((V)(84D))), ((V)(s_3998.Str)));
return default;
}, 0, "", true), ref _ic1450[375]);
SetC(WIN_3313, "khydro", Fn((V _arrowThis4201, int _argc4195, V _a4197, V _a4198, V _a4199, V _a4200, V[] _rest4196) => {
MC[] _mc4221 = _mc;
V R_4202 = default;
double GX_4203 = 0;
double GT_4204 = 0;
double GB_4205 = 0;
V ROWS_4206 = default;
JsStrBuf s_4207 = null;
JsStrBuf sc_4208 = null;
V lettuce_4209 = default;
V kale_4210 = default;
V straw_4211 = default;
V ROWP_4212 = default;
R_4202 = Call(rng_13, V.Undef, ((V)("khy")));
GX_4203 = 76D;
GT_4204 = (-40D);
GB_4205 = 90D;
ROWS_4206 = Arr(((V)((-16D))), ((V)(12D)), ((V)(40D)), ((V)(68D)));
s_4207 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(WDEF_3314).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a8c8e0\"/><stop offset=\"0.5\" stop-color=\"#f6dcb0\"/><stop offset=\"0.75\" stop-color=\"#f8c890\"/><stop offset=\"1\" stop-color=\"#e8b47a\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6d8\"/><stop offset=\"0.3\" stop-color=\"#ffdc98\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffc878\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"bg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff2c0\"/><stop offset=\"0.35\" stop-color=\"#e8bc62\"/><stop offset=\"0.7\" stop-color=\"#b08032\"/><stop offset=\"1\" stop-color=\"#7a5418\"/></linearGradient><linearGradient id=\"bv\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a6420\"/><stop offset=\"0.45\" stop-color=\"#f6dc96\"/><stop offset=\"1\" stop-color=\"#9a7228\"/></linearGradient>").S("<linearGradient id=\"gw\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffe2a0\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#ffe2a0\" stop-opacity=\"0\"/></linearGradient><linearGradient id=\"bz\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7a5a34\"/><stop offset=\"1\" stop-color=\"#3a2a18\"/></linearGradient>").S("<radialGradient id=\"lt\" cx=\"50%\" cy=\"70%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#d8f0a0\"/><stop offset=\"0.6\" stop-color=\"#9ccc5a\"/><stop offset=\"1\" stop-color=\"#6a9a3a\"/></radialGradient><clipPath id=\"gc\"><rect x=\"-76\" y=\"-40\" width=\"152\" height=\"130\"/></clipPath></defs>").End());
s_4207.S("<rect x=\"-80\" y=\"-44\" width=\"160\" height=\"142\" fill=\"#000000\" opacity=\"0.16\" filter=\"url(#b2)\"/>");
sc_4208 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-76\" y=\"-40\" width=\"152\" height=\"130\" fill=\"url(#k)\"/><circle cx=\"-34\" cy=\"34\" r=\"34\" fill=\"url(#sun)\"/><circle cx=\"-34\" cy=\"34\" r=\"5\" fill=\"#fff4d0\"/>").V(Call(drift_3320, V.Undef, Add(Add(Call(cloud_3319, V.Undef, ((V)((-50D))), ((V)((-28D))), ((V)(1.1)), ((V)("#fbeedc"))), Call(cloud_3319, V.Undef, ((V)(10D)), ((V)((-32D))), ((V)(0.8)), ((V)("#fbeedc")))), Call(cloud_3319, V.Undef, ((V)(46D)), ((V)((-20D))), ((V)(0.7)), ((V)("#f8e6d0")))), ((V)(152D)), ((V)(120D)))).End());
sc_4208.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("-90 0;90 -10")), ((V)(40D)))).V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis4220, int _argc4213, V i_4219, V _a4216, V _a4217, V _a4218, V[] _rest4214) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(i_4219) * 5D)).S(" ").N(((ToNum(i_4219) * 2D) - 22D)).S("q1 -1 2 0q1 -1 2 0\" stroke=\"#5a4a3a\" stroke-width=\"0.3\" fill=\"none\"/>").End()));
}, 1, "", true)), "join", ref _mc4221[339], ((V)("")))).S("</g>");
sc_4208.S("<path d=\"M-76 30Q-50 20 -26 28T22 22T76 26V90H-76Z\" fill=\"#b8a8a8\" opacity=\"0.7\"/><path d=\"M-76 38Q-40 32 0 37T76 35V90H-76Z\" fill=\"#9ab0b8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis4229, int _argc4222, V i_4228, V _a4225, V _a4226, V _a4227, V[] _rest4223) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((-60D) + (ToNum(i_4228) * 22D))).S(" ").N((40D + (ToNum(i_4228) % 2D))).S("h").N((8D + ((ToNum(i_4228) % 3D) * 3D))).S("\" stroke=\"#fff2d0\" stroke-width=\"0.4\" opacity=\"0.5\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.2;0.6;0.2")), Add(((V)(5D)), i_4228), i_4228, Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>").End()));
}, 1, "", true)), "join", ref _mc4221[340], ((V)(""))));
sc_4208.S("<path d=\"M-76 50Q-30 42 10 48T76 46V90H-76Z\" fill=\"#a8b06a\"/><path d=\"M-76 62Q-20 54 30 60T76 58V90H-76Z\" fill=\"#8a9a52\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis4237, int _argc4230, V i_4236, V _a4233, V _a4234, V _a4235, V[] _rest4231) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M-76 ").N((52D + (ToNum(i_4236) * 2.8))).S("Q0 ").N((44D + (ToNum(i_4236) * 3D))).S(" 76 ").N((50D + (ToNum(i_4236) * 2.8))).S("\" stroke=\"#6a7a3a\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.45\"/>").End()));
}, 1, "", true)), "join", ref _mc4221[341], ((V)(""))));
sc_4208.V(InvokeC(InvokeC(Arr(Arr(((V)((-62D))), ((V)(50D))), Arr(((V)((-56D))), ((V)(52D))), Arr(((V)(48D)), ((V)(48D))), Arr(((V)(56D)), ((V)(50D))), Arr(((V)(62D)), ((V)(49D)))), "map", ref _mc4221[342], Fn((V _arrowThis4250, int _argc4238, V _a4240, V i_4244, V _a4242, V _a4243, V[] _rest4239) => {
V x_4247 = default;
V y_4249 = default;
{ V _t4245 = ListOf(_a4240);
{ V _t4246 = GetIdx(_t4245, 0D);
x_4247 = _t4246; }
{ V _t4248 = GetIdx(_t4245, 1D);
y_4249 = _t4248; }
}
return Call(sway_3321, V.Undef, x_4247, y_4249, ((V)(1D)), ((V)(1.2)), Add(((V)(5D)), i_4244), i_4244, ((V)("<path d=\"M0 0Q-1.6 -6 0 -12Q1.6 -6 0 0Z\" fill=\"#4a6a3a\"/><path d=\"M0 0Q-0.6 -6 0 -11\" stroke=\"#6a8a4a\" stroke-width=\"0.3\" fill=\"none\"/>")));
}, 2, "", true)), "join", ref _mc4221[343], ((V)(""))));
s_4207.S("<g clip-path=\"url(#gc)\">").S(sc_4208.Str).S("<rect x=\"-76\" y=\"-40\" width=\"152\" height=\"130\" fill=\"url(#gref)\" opacity=\"0.6\"/></g>");
InvokeC(Arr(((V)((-56D))), ((V)((-19D))), ((V)(19D)), ((V)(56D))), "forEach", ref _mc4221[344], Fn((V _arrowThis4258, int _argc4251, V x_4257, V _a4254, V _a4255, V _a4256, V[] _rest4252) => {
return ((V)(s_4207.S("<rect x=\"").N((ToNum(x_4257) - 0.5)).S("\" y=\"-40\" width=\"1\" height=\"130\" fill=\"url(#bv)\"/>").Str));
}, 1, "", true));
lettuce_4209 = Fn((V _arrowThis4265, int _argc4259, V _a4261, V _a4262, V _a4263, V _a4264, V[] _rest4260) => {
JsStrBuf o_4266 = null;
o_4266 = JsStrBuf.Local("");
{
double i_4267 = 0;
i_4267 = 0D;
while (true) {
if (!((i_4267 < 9D))) break;
double a_4269 = 0;
double d_4270 = 0;
a_4269 = (((-PI_11) / 2D) + ((i_4267 - 4D) * 0.36));
d_4270 = (NumTruthy((i_4267 % 2D)) ? 2.4 : 3.2);
o_4266.S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((FdLibm.Cos(a_4269) * d_4270))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((((FdLibm.Sin(a_4269) * d_4270) * 0.8) - 1D))))).S("\" rx=\"2.2\" ry=\"1.7\" transform=\"rotate(").V(Call(f1_16, V.Undef, ((V)((((a_4269 * 180D) / PI_11) + 90D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((FdLibm.Cos(a_4269) * d_4270))))).S(" ").V(Call(f1_16, V.Undef, ((V)((((FdLibm.Sin(a_4269) * d_4270) * 0.8) - 1D))))).S(")\" fill=\"url(#lt)\" stroke=\"#c8e890\" stroke-width=\"0.2\"/>");
i_4267++;
}
}
return ((V)(string.Concat(o_4266.Str, "<ellipse cy=\"-2.2\" rx=\"1.6\" ry=\"1.2\" fill=\"#e0f4b0\"/>")));
return default;
}, 0, "", true);
kale_4210 = Fn((V _arrowThis4277, int _argc4271, V _a4273, V _a4274, V _a4275, V _a4276, V[] _rest4272) => {
MC[] _mc4287 = _mc;
return InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis4285, int _argc4278, V i_4284, V _a4281, V _a4282, V _a4283, V[] _rest4279) => {
double a_4286 = 0;
a_4286 = ((ToNum(i_4284) - 2.5) * 0.3);
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0Q").V(Call(f1_16, V.Undef, ((V)(((FdLibm.Sin(a_4286) * 4D) - 1D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-4D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(a_4286) * 6D))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-7D) - (ToNum(i_4284) % 2D)))))).S("Q").V(Call(f1_16, V.Undef, ((V)(((FdLibm.Sin(a_4286) * 4D) + 1.4))))).S(" -3 0 0Z\" fill=\"").S((NumTruthy((ToNum(i_4284) % 2D)) ? "#3a6a5a" : "#4a7a64")).S("\" stroke=\"#6a9a84\" stroke-width=\"0.25\" stroke-dasharray=\"0.5 0.3\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc4287[345], ((V)("")));
}, 0, "", true);
straw_4211 = Fn((V _arrowThis4295, int _argc4288, V j_4294, V _a4291, V _a4292, V _a4293, V[] _rest4289) => {
MC[] _mc4307 = _mc;
V o_4296 = default;
V berry_4297 = default;
o_4296 = InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis4305, int _argc4298, V i_4304, V _a4301, V _a4302, V _a4303, V[] _rest4299) => {
double a_4306 = 0;
a_4306 = ((ToNum(i_4304) - 1D) * 0.7);
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(a_4306) * 3D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-3.4))))).S("\" stroke=\"#4a7a2a\" stroke-width=\"0.3\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(a_4306) * 3D))))).S("\" cy=\"-3.8\" rx=\"1.5\" ry=\"1.1\" fill=\"#4e8a34\" stroke=\"#3a6a24\" stroke-width=\"0.15\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc4307[346], ((V)("")));
o_4296 = ((V)(JsStrBuf.Begin().V(o_4296).S("<path d=\"M0.6 0.4Q2.6 3 2.2 6.4M-0.4 0.4Q-1.6 2.4 -1.2 4.6\" stroke=\"#6a8a3a\" stroke-width=\"0.25\" fill=\"none\"/>").End()));
berry_4297 = Fn((V _arrowThis4318, int _argc4308, V x_4314, V y_4315, V c_4316, V ani_4317, V[] _rest4309) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(x_4314).S(" ").N((ToNum(y_4315) - 0.6)).S("q1.2 0 1 1.2q-0.3 1.4 -1 1.8q-0.7 -0.4 -1 -1.8q-0.2 -1.2 1 -1.2Z\" fill=\"").V(c_4316).S("\">").V((Truthy(ani_4317) ? Call(an_14, V.Undef, ((V)("fill")), ((V)("#b8d86a;#e8463c;#d8303a;#b8d86a")), ((V)(24D)), ((V)((ToNum(j_4294) * 3D))), ((V)(" keyTimes=\"0;0.4;0.85;1\""))) : ((V)("")))).S("</path><circle cx=\"").N((ToNum(x_4314) - 0.3)).S("\" cy=\"").V(Add(y_4315, ((V)(0.2)))).S("\" r=\"0.12\" fill=\"#fff4b0\"/><circle cx=\"").V(Add(x_4314, ((V)(0.3)))).S("\" cy=\"").V(Add(y_4315, ((V)(0.6)))).S("\" r=\"0.12\" fill=\"#fff4b0\"/><path d=\"M").N((ToNum(x_4314) - 0.6)).S(" ").N((ToNum(y_4315) - 0.6)).S("l0.6 0.3l0.6 -0.3\" stroke=\"#4a8a2a\" stroke-width=\"0.3\" fill=\"none\"/>").End()));
}, 4, "", true);
o_4296 = ((V)(JsStrBuf.Begin().V(o_4296).V(Add(Call(berry_4297, V.Undef, ((V)(2.2)), ((V)(6.6)), ((V)("#e8463c")), ((V)((ToNum(j_4294) % 2D)))), Call(berry_4297, V.Undef, ((V)((-1.2))), ((V)(4.8)), ((V)("#d8303a")), ((V)(0D))))).S("<circle cx=\"-2\" cy=\"-1\" r=\"0.7\" fill=\"#ffffff\"/><circle cx=\"-2\" cy=\"-1\" r=\"0.25\" fill=\"#f2c83a\"/>").End()));
return o_4296;
return default;
}, 1, "", true);
ROWP_4212 = Arr(Arr(((V)("L")), ((V)("basil"))), Arr(((V)("S"))), Arr(((V)("K")), ((V)("pars"))), Arr(((V)("basil")), ((V)("thyme")), ((V)("mint")), ((V)("L"))));
InvokeC(ROWS_4206, "forEach", ref _mc4221[348], Fn((V _arrowThis4327, int _argc4319, V y_4325, V ri_4326, V _a4323, V _a4324, V[] _rest4320) => {
MC[] _mc4344 = _mc;
V kinds_4328 = default;
kinds_4328 = GetK(ROWP_4212, ri_4326);
s_4207.S("<g filter=\"url(#b2)\"><path d=\"M-74 ").V(Add(y_4325, ((V)(3.6)))).S("H74L80 ").V(Add(y_4325, ((V)(26D)))).S("H-80Z\" fill=\"url(#gw)\" opacity=\"0.9\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(7D)), ((V)((ToNum(ri_4326) * 1.4))), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path></g>");
{
double i_4329 = 0;
i_4329 = 0D;
while (true) {
if (!((i_4329 < 10D))) break;
double x_4331 = 0;
V k_4332 = default;
double ph_4333 = 0;
x_4331 = ((-67.5) + (i_4329 * 15D));
k_4332 = GetIdx(kinds_4328, (i_4329 % ToNum(GetLen(kinds_4328))));
ph_4333 = (((i_4329 * 0.37) + (ToNum(ri_4326) * 0.6)) % 3D);
s_4207.S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)(x_4331)))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_4325, ((V)(0.2))))).S("\" rx=\"2.6\" ry=\"0.6\" fill=\"#2a2014\"/>");
s_4207.V((SEqS(k_4332, "L") ? Call(sway_3321, V.Undef, ((V)(x_4331)), y_4325, ((V)(1.75)), ((V)(1.2)), ((V)((5D + ph_4333))), ((V)(ph_4333)), Call(lettuce_4209, V.Undef)) : (SEqS(k_4332, "K") ? Call(sway_3321, V.Undef, ((V)(x_4331)), y_4325, ((V)(1.6)), ((V)(1.8)), ((V)((4.6 + ph_4333))), ((V)(ph_4333)), Call(kale_4210, V.Undef)) : (SEqS(k_4332, "S") ? Call(sway_3321, V.Undef, ((V)(x_4331)), y_4325, ((V)(1.7)), ((V)(2.4)), ((V)((5D + ph_4333))), ((V)(ph_4333)), Call(straw_4211, V.Undef, ((V)(i_4329)))) : Call(herb_3326, V.Undef, k_4332, ((V)(x_4331)), y_4325, ((V)(1.15)), ((V)(ph_4333)))))));
i_4329++;
}
}
s_4207.S("<rect x=\"-76\" y=\"").V(y_4325).S("\" width=\"152\" height=\"3.4\" rx=\"1.2\" fill=\"url(#bg)\"/><rect x=\"-76\" y=\"").V(Add(y_4325, ((V)(0.4)))).S("\" width=\"152\" height=\"0.4\" fill=\"#fff6d0\" opacity=\"0.8\"/><rect x=\"-76\" y=\"").V(Add(y_4325, ((V)(3.4)))).S("\" width=\"152\" height=\"0.9\" fill=\"#3a2a14\" opacity=\"0.5\"/>");
s_4207.S("<rect x=\"-72\" y=\"").V(Add(y_4325, ((V)(4.4)))).S("\" width=\"144\" height=\"0.9\" rx=\"0.45\" fill=\"#8a6420\"/><rect x=\"-71\" y=\"").V(Add(y_4325, ((V)(5D)))).S("\" width=\"142\" height=\"0.35\" rx=\"0.18\" fill=\"#fff2c8\"/>");
if (LtN(ri_4326, 3D)) {
double x_4334 = 0;
x_4334 = (NumTruthy((ToNum(ri_4326) % 2D)) ? (-73D) : 73D);
s_4207.S("<path d=\"M").N(x_4334).S(" ").V(Add(y_4325, ((V)(3.4)))).S("V").V(GetK(ROWS_4206, Add(ri_4326, ((V)(1D))))).S("\" stroke=\"#e8f2f4\" stroke-width=\"0.5\" stroke-dasharray=\"1.2 0.9\" opacity=\"0.6\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-4.2\" dur=\"0.9s\" repeatCount=\"indefinite\"/></path>");
}
InvokeC(Arr(((V)((-38D))), ((V)(0D)), ((V)(38D))), "forEach", ref _mc4344[347], Fn((V _arrowThis4343, int _argc4335, V x_4341, V j_4342, V _a4339, V _a4340, V[] _rest4336) => {
return ((V)(s_4207.S("<ellipse cx=\"").V(Add(x_4341, ((V)((ToNum(ri_4326) * 4D))))).S("\" cy=\"").N((ToNum(y_4325) - 4D)).S("\" rx=\"1\" ry=\"0.6\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;0.45;0")), ((V)(9D)), ((V)(((ToNum(ri_4326) * 1.7) + (ToNum(j_4342) * 2.9)))), ((V)(" keyTimes=\"0;0.8;0.86;1\"")))).V(Call(an_14, V.Undef, ((V)("rx")), ((V)("1;1;1;7")), ((V)(9D)), ((V)(((ToNum(ri_4326) * 1.7) + (ToNum(j_4342) * 2.9)))), ((V)(" keyTimes=\"0;0.8;0.86;1\"")))).V(Call(an_14, V.Undef, ((V)("ry")), ((V)("0.6;0.6;0.6;3")), ((V)(9D)), ((V)(((ToNum(ri_4326) * 1.7) + (ToNum(j_4342) * 2.9)))), ((V)(" keyTimes=\"0;0.8;0.86;1\"")))).S("</ellipse>").Str));
}, 2, "", true));
return default;
}, 2, "", true));
s_4207.S("<rect x=\"-78\" y=\"84\" width=\"156\" height=\"12\" fill=\"url(#bz)\"/><rect x=\"-78\" y=\"84\" width=\"156\" height=\"0.6\" fill=\"#d8b070\"/><rect x=\"-78\" y=\"95.4\" width=\"156\" height=\"0.6\" fill=\"#ffe2a0\" opacity=\"0.7\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.5;0.8;0.5")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("</rect>");
s_4207.V(InvokeC(Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis4352, int _argc4345, V i_4351, V _a4348, V _a4349, V _a4350, V[] _rest4346) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-75D) + (ToNum(i_4351) * 5.8))).S("\" y=\"86.2\" width=\"0.5\" height=\"7\" fill=\"#2a1e10\" opacity=\"0.5\"/>").End()));
}, 1, "", true)), "join", ref _mc4221[349], ((V)("")))).S("<rect x=\"46\" y=\"87\" width=\"24\" height=\"5.6\" rx=\"0.6\" fill=\"url(#bv)\"/><text x=\"58\" y=\"90.8\" text-anchor=\"middle\" font-family=\"Georgia,'Times New Roman',serif\" font-size=\"2\" fill=\"#4a3210\" letter-spacing=\"0.1\">pH 6.1 \u00b7 22\u00b0C</text>");
s_4207.S("<rect x=\"-77\" y=\"-41\" width=\"154\" height=\"132\" fill=\"none\" stroke=\"url(#bv)\" stroke-width=\"1.2\"/><rect x=\"-78.4\" y=\"-42.4\" width=\"156.8\" height=\"134.8\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/>");
return Lit(ref _sh[73], _ln[73], Arr(((V)((-82D))), ((V)((-46D))), ((V)(164D)), ((V)(144D))), ((V)(s_4207.Str)));
return default;
}, 0, "", true), ref _ic1450[376]);
}
{
V camW_4353 = default;
V tanF_4354 = default;
V FR_4355 = default;
V box3_4356 = default;
V cyl3_4357 = default;
V WD_4358 = default;
V ext_4359 = default;
V DEF19_4360 = default;
V PP_4361 = default;
V poly3_4362 = default;
V line3_4363 = default;
V swayAt_4364 = default;
V ryOf_4365 = default;
V ell3_4366 = default;
V jar_4367 = default;
V mugH_4368 = default;
V mugC_4369 = default;
{ V _t4370 = H_12;
if (_t4370.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4370));
{ V _t4371 = Get(_t4370, "cam");
camW_4353 = _t4371; }
{ V _t4372 = Get(_t4370, "tanF");
tanF_4354 = _t4372; }
{ V _t4373 = Get(_t4370, "FR");
FR_4355 = _t4373; } }
{ V _t4374 = GetC(RD_8, "H15", ref _ic1450[377]);
if (_t4374.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4374));
{ V _t4375 = Get(_t4374, "box3");
box3_4356 = _t4375; }
{ V _t4376 = Get(_t4374, "cyl3");
cyl3_4357 = _t4376; } }
{ V _t4377 = GetC(RD_8, "H12", ref _ic1450[378]);
if (_t4377.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4377));
{ V _t4378 = Get(_t4377, "WD");
WD_4358 = _t4378; } }
{ V _t4379 = GetC(RD_8, "H11", ref _ic1450[379]);
if (_t4379.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4379));
{ V _t4380 = Get(_t4379, "ext");
ext_4359 = _t4380; } }
DEF19_4360 = GetC(GetC(RD_8, "H19", ref _ic1450[380]), "DEF19", ref _ic1450[381]);
PP_4361 = Fn((V _arrowThis4389, int _argc4381, V C_4387, V p_4388, V _a4385, V _a4386, V[] _rest4382) => {
MC[] _mc4391 = _mc;
V q_4390 = default;
q_4390 = InvokeC(C_4387, "P", ref _mc4391[350], p_4388);
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetI(q_4390, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(q_4390, 1))).End()));
return default;
}, 2, "", true);
poly3_4362 = Fn((V _arrowThis4402, int _argc4392, V C_4398, V P_4399, V fill_4400, V ex_4401, V[] _rest4393) => {
MC[] _mc4411 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(P_4399, "map", ref _mc4411[351], Fn((V _arrowThis4410, int _argc4403, V p_4409, V _a4406, V _a4407, V _a4408, V[] _rest4404) => {
return Call(PP_4361, V.Undef, C_4398, p_4409);
}, 1, "", true)), "join", ref _mc4411[352], ((V)("L")))).S("Z\" fill=\"").V(fill_4400).S("\"").S((Truthy(ex_4401) ? JsStrBuf.Begin().S(" ").V(ex_4401).End() : "")).S("/>").End()));
}, 4, "", true);
line3_4363 = Fn((V _arrowThis4423, int _argc4412, V C_4418, V P_4419, V w_4420, V col_4421, V[] _rest4413) => {
MC[] _mc4432 = _mc;
IC[] _ic4433 = _ic;
V ex_4422 = default;
ex_4422 = (_argc4412 > 4 ? _rest4413[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(P_4419, "map", ref _mc4432[353], Fn((V _arrowThis4431, int _argc4424, V p_4430, V _a4427, V _a4428, V _a4429, V[] _rest4425) => {
return Call(PP_4361, V.Undef, C_4418, p_4430);
}, 1, "", true)), "join", ref _mc4432[354], ((V)("L")))).S("\" stroke=\"").V(col_4421).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4420) * ToNum(GetC(C_4418, "k", ref _ic4433[382]))))))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"").S((Truthy(ex_4422) ? JsStrBuf.Begin().S(" ").V(ex_4422).End() : "")).S("/>").End()));
}, 5, "", true);
swayAt_4364 = Fn((V _arrowThis4446, int _argc4434, V C_4440, V p_4441, V a_4442, V d_4443, V[] _rest4435) => {
MC[] _mc4449 = _mc;
V q_4447 = default;
V o_4448 = default;
V ph_4444 = default;
V inner_4445 = default;
ph_4444 = (_argc4434 > 4 ? _rest4435[0] : V.Undef);
inner_4445 = (_argc4434 > 5 ? _rest4435[1] : V.Undef);
q_4447 = InvokeC(C_4440, "P", ref _mc4449[355], p_4441);
o_4448 = ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetI(q_4447, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(q_4447, 1))).End()));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N((-ToNum(a_4442))).S(" ").V(o_4448).S(";").V(a_4442).S(" ").V(o_4448).S(";").N((-ToNum(a_4442))).S(" ").V(o_4448).End())), d_4443, ((V)((-ToNum(ph_4444)))), Call(SPL_15, V.Undef, ((V)(2D))))).V(inner_4445).S("</g>").End()));
return default;
}, 6, "", true);
ryOf_4365 = Fn((V _arrowThis4461, int _argc4450, V C_4456, V x_4457, V y_4458, V z_4459, V[] _rest4451) => {
MC[] _mc4464 = _mc;
V a_4462 = default;
V b_4463 = default;
V r_4460 = default;
r_4460 = (_argc4450 > 4 ? _rest4451[0] : V.Undef);
a_4462 = InvokeC(C_4456, "P", ref _mc4464[356], Arr(x_4457, y_4458, z_4459));
b_4463 = InvokeC(C_4456, "P", ref _mc4464[357], Arr(x_4457, y_4458, Add(z_4459, r_4460)));
return ((V)(System.Math.Abs((ToNum(GetI(b_4463, 1)) - ToNum(GetI(a_4462, 1))))));
return default;
}, 5, "", true);
ell3_4366 = Fn((V _arrowThis4478, int _argc4465, V C_4471, V x_4472, V y_4473, V z_4474, V[] _rest4466) => {
MC[] _mc4480 = _mc;
IC[] _ic4481 = _ic;
V q_4479 = default;
V r_4475 = default;
V fill_4476 = default;
V ex_4477 = default;
r_4475 = (_argc4465 > 4 ? _rest4466[0] : V.Undef);
fill_4476 = (_argc4465 > 5 ? _rest4466[1] : V.Undef);
ex_4477 = (_argc4465 > 6 ? _rest4466[2] : V.Undef);
q_4479 = InvokeC(C_4471, "P", ref _mc4480[358], Arr(x_4472, y_4473, z_4474));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, GetI(q_4479, 0))).S("\" cy=\"").V(Call(f1_16, V.Undef, GetI(q_4479, 1))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4475) * ToNum(GetC(C_4471, "k", ref _ic4481[383]))))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(Max(0.2, ToNum(Call(ryOf_4365, V.Undef, C_4471, x_4472, y_4473, z_4474, r_4475))))))).S("\" fill=\"").V(fill_4476).S("\"").S((Truthy(ex_4477) ? JsStrBuf.Begin().S(" ").V(ex_4477).End() : "")).S("/>").End()));
return default;
}, 7, "", true);
jar_4367 = Fn((V _arrowThis4496, int _argc4482, V C_4488, V x_4489, V y_4490, V z_4491, V[] _rest4483) => {
MC[] _mc4503 = _mc;
IC[] _ic4504 = _ic;
V b_4497 = default;
V t_4498 = default;
double rx_4499 = 0;
double ry_4500 = 0;
V g_4501 = default;
V body_4502 = default;
V r_4492 = default;
V h_4493 = default;
V inner_4494 = default;
V tint_4495 = default;
r_4492 = (_argc4482 > 4 ? _rest4483[0] : V.Undef);
h_4493 = (_argc4482 > 5 ? _rest4483[1] : V.Undef);
inner_4494 = (_argc4482 > 6 ? _rest4483[2] : V.Undef);
tint_4495 = (_argc4482 > 7 ? _rest4483[3] : V.Undef);
b_4497 = InvokeC(C_4488, "P", ref _mc4503[359], Arr(x_4489, y_4490, z_4491));
t_4498 = InvokeC(C_4488, "P", ref _mc4503[360], Arr(x_4489, Add(y_4490, h_4493), z_4491));
rx_4499 = (ToNum(r_4492) * ToNum(GetC(C_4488, "k", ref _ic4504[384])));
ry_4500 = Max(0.3, ToNum(Call(ryOf_4365, V.Undef, C_4488, x_4489, y_4490, z_4491, r_4492)));
g_4501 = (tint_4495 is var _t4505 && Truthy(_t4505) ? _t4505 : ((V)("#dcefee")));
body_4502 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(t_4498, 0)) - rx_4499))))).S(" ").V(Call(f1_16, V.Undef, GetI(t_4498, 1))).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(b_4497, 0)) - rx_4499))))).S(" ").V(Call(f1_16, V.Undef, GetI(b_4497, 1))).S("A").V(Call(f1_16, V.Undef, ((V)(rx_4499)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry_4500)))).S(" 0 0 0 ").V(Call(f1_16, V.Undef, Add(GetI(b_4497, 0), ((V)(rx_4499))))).S(" ").V(Call(f1_16, V.Undef, GetI(b_4497, 1))).S("L").V(Call(f1_16, V.Undef, Add(GetI(t_4498, 0), ((V)(rx_4499))))).S(" ").V(Call(f1_16, V.Undef, GetI(t_4498, 1))).S("A").V(Call(f1_16, V.Undef, ((V)(rx_4499)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry_4500)))).S(" 0 0 1 ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(t_4498, 0)) - rx_4499))))).S(" ").V(Call(f1_16, V.Undef, GetI(t_4498, 1))).S("Z").End()));
return ((V)(JsStrBuf.Begin().V((inner_4494 is var _t4506 && Truthy(_t4506) ? _t4506 : ((V)("")))).S("<path d=\"").V(body_4502).S("\" fill=\"").V(g_4501).S("\" opacity=\"0.32\"/><path d=\"").V(body_4502).S("\" fill=\"none\" stroke=\"#9fbcbc\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(C_4488, "k", ref _ic4504[385]))))))).S("\" opacity=\"0.8\"/>").S("<ellipse cx=\"").V(Call(f1_16, V.Undef, GetI(t_4498, 0))).S("\" cy=\"").V(Call(f1_16, V.Undef, GetI(t_4498, 1))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)(rx_4499)))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(ry_4500)))).S("\" fill=\"none\" stroke=\"#f4fbfb\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(GetC(C_4488, "k", ref _ic4504[386]))))))).S("\" opacity=\"0.9\"/>").S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(b_4497, 0)) - (rx_4499 * 0.62)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(b_4497, 1)) - (0.6 * ToNum(GetC(C_4488, "k", ref _ic4504[387])))))))).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(t_4498, 0)) - (rx_4499 * 0.62)))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(t_4498, 1), ((V)((0.8 * ToNum(GetC(C_4488, "k", ref _ic4504[388])))))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(GetC(C_4488, "k", ref _ic4504[389]))))))).S("\" opacity=\"0.75\"/><path d=\"M").V(Call(f1_16, V.Undef, Add(GetI(b_4497, 0), ((V)((rx_4499 * 0.5)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(b_4497, 1)) - (1D * ToNum(GetC(C_4488, "k", ref _ic4504[390])))))))).S("L").V(Call(f1_16, V.Undef, Add(GetI(t_4498, 0), ((V)((rx_4499 * 0.5)))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(t_4498, 1), ((V)((2D * ToNum(GetC(C_4488, "k", ref _ic4504[391])))))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(C_4488, "k", ref _ic4504[392]))))))).S("\" opacity=\"0.5\"/>").End()));
return default;
}, 8, "", true);
mugH_4368 = Fn((V _arrowThis4521, int _argc4507, V C_4513, V x_4514, V y_4515, V z_4516, V[] _rest4508) => {
V P_4522 = default;
V r_4517 = default;
V h_4518 = default;
V col_4519 = default;
V side_4520 = default;
r_4517 = (_argc4507 > 4 ? _rest4508[0] : V.Undef);
h_4518 = (_argc4507 > 5 ? _rest4508[1] : V.Undef);
col_4519 = (_argc4507 > 6 ? _rest4508[2] : V.Undef);
side_4520 = (_argc4507 > 7 ? _rest4508[3] : V.Undef);
P_4522 = Call(rep_18, V.Undef, ((V)(9D)), FnTup((V _arrowThis4530, int _argc4523, V i_4529, V _a4526, V _a4527, V _a4528, V[] _rest4524) => {
double a_4531 = 0;
a_4531 = (((-PI_11) / 2D) + ((ToNum(i_4529) / 8D) * PI_11));
return new Tup(Add(x_4514, ((V)((ToNum(side_4520) * ToNum(Add(r_4517, ((V)(((FdLibm.Cos(a_4531) * ToNum(h_4518)) * 0.28))))))))), Add(Add(y_4515, ((V)((ToNum(h_4518) * 0.5)))), ((V)(((FdLibm.Sin(a_4531) * ToNum(h_4518)) * 0.3)))), z_4516);
return default;
}, 1, "", true));
return Add(Call(line3_4363, V.Undef, C_4513, P_4522, ((V)(0.9)), Call(shade_10, V.Undef, col_4519, ((V)(0.6)))), Call(line3_4363, V.Undef, C_4513, P_4522, ((V)(0.55)), col_4519));
return default;
}, 8, "", true);
mugC_4369 = Fn((V _arrowThis4546, int _argc4532, V C_4538, V x_4539, V y_4540, V z_4541, V[] _rest4533) => {
V r_4542 = default;
V h_4543 = default;
V col_4544 = default;
V inner_4545 = default;
r_4542 = (_argc4532 > 4 ? _rest4533[0] : V.Undef);
h_4543 = (_argc4532 > 5 ? _rest4533[1] : V.Undef);
col_4544 = (_argc4532 > 6 ? _rest4533[2] : V.Undef);
inner_4545 = (_argc4532 > 7 ? _rest4533[3] : V.Undef);
return Call(cyl3_4357, V.Undef, C_4538, Arr(x_4539, y_4540, z_4541), Arr(x_4539, Add(y_4540, h_4543), z_4541), r_4542, col_4544, Lit(ref _sh[74], _ln[74], ((V)(20D)), ((V)("gloss")), col_4544, Fn((V _arrowThis4554, int _argc4547, V cr_4553, V _a4550, V _a4551, V _a4552, V[] _rest4548) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").V(Call(f1_16, V.Undef, cr_4553)).S("\" fill=\"").V(Call(shade_10, V.Undef, col_4544, ((V)(1.08)))).S("\"/><circle r=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(cr_4553) * 0.84))))).S("\" fill=\"").V((inner_4545 is var _t4555 && Truthy(_t4555) ? _t4555 : Call(shade_10, V.Undef, col_4544, ((V)(0.72))))).S("\"/>").End()));
}, 1, "cap", true)));
}, 8, "", true);
SetC(N_70, "pine27", Fn((V _arrowThis4563, int _argc4556, V S_4562, V _a4559, V _a4560, V _a4561, V[] _rest4557) => {
IC[] _ic4777 = _ic;
V D_4564 = default;
D_4564 = Lit(ref _sh[75], _ln[75], ((V)(98D)), ((V)(26D)), ((V)("wall")), ((V)(46D)), Fn((V _arrowThis4571, int _argc4565, V _a4567, V _a4568, V _a4569, V _a4570, V[] _rest4566) => {
return Arr();
}, 0, "build", true));
SetC(D_4564, "fx", Fn((V _arrowThis4579, int _argc4572, V ctx_4578, V _a4575, V _a4576, V _a4577, V[] _rest4573) => {
MC[] _mc4614 = _mc;
IC[] _ic4696 = _ic;
V C_4580 = default;
V R_4581 = default;
double PY_4582 = 0;
double PT_4583 = 0;
double PZ_4584 = 0;
V PN_4585 = default;
V RU_4586 = default;
V s_4587 = default;
V rust_4588 = default;
V gr_4589 = default;
V knot_4590 = default;
V top_4591 = default;
V front_4592 = default;
V hk_4593 = default;
V hq_4594 = default;
V k_4595 = default;
V tw_4596 = default;
V sp_4597 = default;
double Y_4598 = 0;
V sp1_4599 = default;
double A_4600 = 0;
V ax_4601 = default;
double PX_4602 = 0;
double PZp_4603 = 0;
V leaf_4604 = default;
JsStrBuf pl_4605 = null;
C_4580 = Call(camW_4353, V.Undef, ctx_4578);
R_4581 = Call(rng_13, V.Undef, ((V)("pine27")));
PY_4582 = 14D;
PT_4583 = (PY_4582 + 2.6);
PZ_4584 = 17.4;
PN_4585 = ((V)("#dab27a"));
RU_4586 = ((V)("#6e3f26"));
Call(ext_4359, V.Undef, C_4580, Arr(Arr(((V)((-50D))), ((V)((PT_4583 + 22D))), ((V)(0D))), Arr(((V)(50D)), ((V)((-16D))), ((V)(0D)))));
s_4587 = Call(WD_4358, V.Undef, C_4580, ((V)((-47D))), ((V)((PY_4582 - 0.6))), ((V)(0.05)), ((V)("<rect width=\"94\" height=\"5\" rx=\"2\" fill=\"#000000\" opacity=\"0.32\" filter=\"url(#m10b3)\"/>")));
InvokeC(Arr(((V)((-32D))), ((V)(32D))), "forEach", ref _mc4614[361], Fn((V _arrowThis4613, int _argc4606, V x_4612, V _a4609, V _a4610, V _a4611, V[] _rest4607) => {
s_4587 = Add(s_4587, Call(WD_4358, V.Undef, C_4580, ((V)((ToNum(x_4612) - 1.6))), ((V)((-8D))), ((V)(0.05)), ((V)("<path d=\"M0.4 0Q0.2 6 1.2 10Q0.6 16 1.6 22\" stroke=\"#8a4a22\" stroke-width=\"1.4\" fill=\"none\" opacity=\"0.32\" filter=\"url(#m12b1)\"/><path d=\"M2 0Q2.6 5 2.2 9\" stroke=\"#a85a28\" stroke-width=\"0.6\" fill=\"none\" opacity=\"0.3\"/>"))));
return default;
}, 1, "", true));
s_4587 = Add(s_4587, Call(WD_4358, V.Undef, C_4580, ((V)((-44D))), ((V)(6D)), ((V)(0.05)), ((V)("<path d=\"M0 0H18\" stroke=\"#5a5a5a\" stroke-width=\"0.25\" opacity=\"0.4\"/><circle cx=\"62\" cy=\"-3\" r=\"0.35\" fill=\"#4a4036\" opacity=\"0.7\"/><circle cx=\"66\" cy=\"-2.6\" r=\"0.35\" fill=\"#4a4036\" opacity=\"0.7\"/>"))));
rust_4588 = Fn((V _arrowThis4623, int _argc4615, V w_4621, V h_4622, V _a4619, V _a4620, V[] _rest4616) => {
MC[] _mc4631 = _mc;
return InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis4630, int _argc4624, V _a4626, V _a4627, V _a4628, V _a4629, V[] _rest4625) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4581, V.Undef)) * ToNum(w_4621)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4581, V.Undef)) * ToNum(h_4622)))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_4581, V.Undef)) * 0.5)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_4581, V.Undef)) * 0.7)))))).S("\" fill=\"").S((LtN(Call(R_4581, V.Undef), 0.5) ? "#b8622e" : "#3a2416")).S("\" opacity=\"0.7\"/>").End()));
}, 0, "", true)), "join", ref _mc4631[362], ((V)("")));
}, 2, "", true);
InvokeC(Arr(((V)((-32D))), ((V)(32D))), "forEach", ref _mc4614[364], Fn((V _arrowThis4639, int _argc4632, V x_4638, V _a4635, V _a4636, V _a4637, V[] _rest4633) => {
MC[] _mc4653 = _mc;
Tup a_4640 = default;
Tup b_4641 = default;
Tup dv_4642 = default;
double L_4643 = 0;
V u_4644 = default;
s_4587 = Add(s_4587, Call(box3_4356, V.Undef, C_4580, Lit(ref _sh[77], _ln[77], Arr(x_4638, ((V)((-9D))), ((V)(1.2))), ((V)(1.9)), ((V)((PY_4582 + 8.8))), ((V)(1.2)), RU_4586, ((V)(0.2)), Lit(ref _sh[76], _ln[76], Call(rust_4588, V.Undef, ((V)(1.9)), ((V)((PY_4582 + 9D))))))));
InvokeC(Arr(((V)((-6D))), ((V)(2D)), ((V)(9D))), "forEach", ref _mc4653[363], Fn((V _arrowThis4652, int _argc4645, V y_4651, V _a4648, V _a4649, V _a4650, V[] _rest4646) => {
return (s_4587 = Add(s_4587, Call(cyl3_4357, V.Undef, C_4580, Arr(x_4638, y_4651, ((V)(1.8))), Arr(x_4638, y_4651, ((V)(2.3))), ((V)(0.55)), ((V)("#5a5048")), Lit(ref _sh[78], _ln[78], ((V)(10D))))));
}, 1, "", true));
a_4640 = new Tup(((V)(0D)), ((V)((-7D))), ((V)(1.8)));
b_4641 = new Tup(((V)(0D)), ((V)((PY_4582 - 1.6))), ((V)(14.4)));
dv_4642 = new Tup(((V)(0D)), ((V)((ToNum(b_4641.Get(1)) - ToNum(a_4640.Get(1))))), ((V)((ToNum(b_4641.Get(2)) - ToNum(a_4640.Get(2))))));
L_4643 = Hypot(ToNum(dv_4642.Get(1)), ToNum(dv_4642.Get(2)));
u_4644 = Arr(((V)(0D)), ((V)((ToNum(dv_4642.Get(1)) / L_4643))), ((V)((ToNum(dv_4642.Get(2)) / L_4643))));
s_4587 = Add(s_4587, Call(box3_4356, V.Undef, C_4580, Lit(ref _sh[80], _ln[80], Arr(x_4638, a_4640.Get(1), a_4640.Get(2)), Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), u_4644, Arr(((V)(0D)), ((V)((-ToNum(GetI(u_4644, 2))))), GetI(u_4644, 1))), ((V)(1.4)), ((V)(L_4643)), ((V)(0.9)), Call(shade_10, V.Undef, RU_4586, ((V)(0.9))), ((V)(0.1)), Lit(ref _sh[79], _ln[79], Call(rust_4588, V.Undef, ((V)(1.4)), ((V)(L_4643)))))));
s_4587 = Add(s_4587, Call(box3_4356, V.Undef, C_4580, Lit(ref _sh[82], _ln[82], Arr(x_4638, ((V)((PY_4582 - 1.6))), ((V)(8.6))), ((V)(1.9)), ((V)(1.6)), ((V)(14D)), RU_4586, ((V)(0.2)), Lit(ref _sh[81], _ln[81], Call(rust_4588, V.Undef, ((V)(14D)), ((V)(1.6))), Call(rust_4588, V.Undef, ((V)(1.9)), ((V)(14D)))))));
return default;
}, 1, "", true));
gr_4589 = Fn((V _arrowThis4664, int _argc4654, V w_4660, V h_4661, V n_4662, V sd_4663, V[] _rest4655) => {
V Q_4665 = default;
JsStrBuf o_4666 = null;
Q_4665 = Call(rng_13, V.Undef, sd_4663);
o_4666 = JsStrBuf.Local("");
{
double i_4667 = 0;
i_4667 = 0D;
while (true) {
if (!(Lt(((V)(i_4667)), n_4662))) break;
double y_4669 = 0;
double a_4670 = 0;
y_4669 = (ToNum(Call(Q_4665, V.Undef)) * ToNum(h_4661));
a_4670 = ((ToNum(Call(Q_4665, V.Undef)) - 0.5) * 0.6);
o_4666.S("<path d=\"M0 ").V(Call(f1_16, V.Undef, ((V)(y_4669)))).S("Q").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4660) * 0.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)((y_4669 + a_4670))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4660) * 0.55))))).S(" ").V(Call(f1_16, V.Undef, ((V)((y_4669 - (a_4670 * 0.6)))))).S("T").V(Call(f1_16, V.Undef, w_4660)).S(" ").V(Call(f1_16, V.Undef, ((V)((y_4669 + (a_4670 * 0.3)))))).S("\" stroke=\"").S((LtN(Call(Q_4665, V.Undef), 0.5) ? "#a8783e" : "#c2914e")).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.06 + (ToNum(Call(Q_4665, V.Undef)) * 0.12)))))).S("\" fill=\"none\" opacity=\"0.7\"/>");
i_4667++;
}
}
return ((V)(o_4666.Str));
return default;
}, 4, "", true);
knot_4590 = Fn((V _arrowThis4680, int _argc4671, V x_4677, V y_4678, V r_4679, V _a4676, V[] _rest4672) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_4677).S("\" cy=\"").V(y_4678).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4679) * 1.7))))).S("\" ry=\"").V(r_4679).S("\" fill=\"#a8743a\" opacity=\"0.6\"/><ellipse cx=\"").V(x_4677).S("\" cy=\"").V(y_4678).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4679) * 0.9))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4679) * 0.55))))).S("\" fill=\"#6a4220\"/><ellipse cx=\"").N((ToNum(x_4677) - 0.2)).S("\" cy=\"").N((ToNum(y_4678) - 0.1)).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4679) * 0.4))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4679) * 0.25))))).S("\" fill=\"#3a2410\"/>").End()));
}, 3, "", true);
top_4591 = ((V)(JsStrBuf.Begin().V(Add(Add(Call(gr_4589, V.Undef, ((V)(94D)), ((V)(16.4)), ((V)(26D)), ((V)("pt"))), Call(knot_4590, V.Undef, ((V)(18D)), ((V)(6D)), ((V)(1.2)))), Call(knot_4590, V.Undef, ((V)(70D)), ((V)(11D)), ((V)(0.9))))).S("<circle cx=\"54\" cy=\"9\" r=\"3.6\" fill=\"none\" stroke=\"#6a4220\" stroke-width=\"0.7\" opacity=\"0.4\"/><circle cx=\"54\" cy=\"9\" r=\"3.2\" fill=\"#4a2a10\" opacity=\"0.12\"/>").S("<circle cx=\"31\" cy=\"12\" r=\"2.2\" fill=\"none\" stroke=\"#7a4a22\" stroke-width=\"0.25\" opacity=\"0.5\"/><path d=\"M8 14l6 -0.4M80 3l7 0.3\" stroke=\"#8a6438\" stroke-width=\"0.15\" opacity=\"0.6\"/>").End()));
front_4592 = ((V)(JsStrBuf.Begin().V(Call(gr_4589, V.Undef, ((V)(94D)), ((V)(2.6)), ((V)(4D)), ((V)("pf")))).S("<path d=\"M0 0.2H94\" stroke=\"#f2d4a0\" stroke-width=\"0.25\" opacity=\"0.8\"/>").V(Call(knot_4590, V.Undef, ((V)(40D)), ((V)(1.3)), ((V)(0.6)))).V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis4687, int _argc4681, V _a4683, V _a4684, V _a4685, V _a4686, V[] _rest4682) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4581, V.Undef)) * 92D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(Call(R_4581, V.Undef)) * 1.4)))))).S("l").V(Call(f1_16, V.Undef, ((V)((1D + (ToNum(Call(R_4581, V.Undef)) * 2D)))))).S(" 0.2\" stroke=\"#8a5a2a\" stroke-width=\"0.12\"/>").End()));
}, 0, "", true)), "join", ref _mc4614[365], ((V)("")))).End()));
s_4587 = Add(s_4587, Call(box3_4356, V.Undef, C_4580, Lit(ref _sh[84], _ln[84], Arr(((V)(0D)), ((V)(PY_4582)), ((V)((0.6 + 8.4)))), ((V)(94D)), ((V)(2.6)), ((V)(16.8)), PN_4585, ((V)(0.3)), Lit(ref _sh[83], _ln[83], front_4592, top_4591))));
InvokeC(Arr(((V)((-44.2))), ((V)(44.2))), "forEach", ref _mc4614[366], Fn((V _arrowThis4695, int _argc4688, V x_4694, V _a4691, V _a4692, V _a4693, V[] _rest4689) => {
return (s_4587 = Add(s_4587, Call(box3_4356, V.Undef, C_4580, Lit(ref _sh[85], _ln[85], Arr(x_4694, ((V)(PY_4582)), ((V)((0.6 + 8.4)))), ((V)(0.1)), ((V)(2.6)), ((V)(16.8)), ((V)("#c8986a")), ((V)(0D))))));
}, 1, "", true));
hk_4593 = Arr(((V)(41D)), ((V)(PY_4582)), ((V)((PZ_4584 - 1.6))));
hq_4594 = InvokeC(C_4580, "P", ref _mc4614[367], hk_4593);
k_4595 = GetC(C_4580, "k", ref _ic4696[393]);
tw_4596 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(hq_4594, 0)) - (4.6 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((1D * ToNum(k_4595))))))).S("L").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 0), ((V)((4.6 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((1D * ToNum(k_4595))))))).S("L").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 0), ((V)((4.2 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((13D * ToNum(k_4595))))))).S("Q").V(Call(f1_16, V.Undef, GetI(hq_4594, 0))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((13.8 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(hq_4594, 0)) - (4.2 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((13D * ToNum(k_4595))))))).S("Z\" fill=\"url(#pnTw)\"/>").S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(hq_4594, 0)) - (4.6 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((1D * ToNum(k_4595))))))).S("Q").V(Call(f1_16, V.Undef, GetI(hq_4594, 0))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(hq_4594, 1)) - (0.4 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 0), ((V)((4.6 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((1D * ToNum(k_4595))))))).S("Q").V(Call(f1_16, V.Undef, GetI(hq_4594, 0))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((2.6 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(hq_4594, 0)) - (4.6 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((1D * ToNum(k_4595))))))).S("Z\" fill=\"#b82a2a\"/>").S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(hq_4594, 0)) - (4.2 * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((11.6 * ToNum(k_4595))))))).S("H").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 0), ((V)((4.2 * ToNum(k_4595))))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_4595)))))).S("\" opacity=\"0.8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis4704, int _argc4697, V i_4703, V _a4700, V _a4701, V _a4702, V[] _rest4698) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((ToNum(GetI(hq_4594, 0)) - (4D * ToNum(k_4595))) + ((ToNum(i_4703) * 1.33) * ToNum(k_4595))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(hq_4594, 1), ((V)((13D * ToNum(k_4595))))))).S("v").V(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_4595)))))).S("\" stroke=\"#e8d8c8\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.18 * ToNum(k_4595)))))).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc4614[368], ((V)("")))).End()));
s_4587 = Add(s_4587, Add(Call(swayAt_4364, V.Undef, C_4580, hk_4593, ((V)(3D)), ((V)(4.6)), ((V)(0.3)), tw_4596), Call(line3_4363, V.Undef, C_4580, Arr(Arr(((V)(41D)), ((V)(PY_4582)), ((V)((PZ_4584 - 1.6)))), Arr(((V)(41D)), ((V)((PY_4582 - 0.8))), ((V)((PZ_4584 - 1.6)))), Arr(((V)(41.6)), ((V)((PY_4582 - 1.4))), ((V)((PZ_4584 - 1.2))))), ((V)(0.3)), ((V)("#c8a048")))));
sp_4597 = InvokeC(C_4580, "P", ref _mc4614[369], Arr(((V)((-10D))), ((V)(PY_4582)), ((V)(10D))));
s_4587 = ((V)(JsStrBuf.Begin().V(s_4587).S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_16, V.Undef, ((V)((4D * ToNum(k_4595)))))).S(";0 ").V(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_4595)))))).S(";0 0").End())), ((V)(9D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(3D))))).S("<path d=\"M").V(Call(f1_16, V.Undef, GetI(sp_4597, 0))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(sp_4597, 1)) - (9D * ToNum(k_4595))))))).S("V").V(Call(f1_16, V.Undef, Add(GetI(sp_4597, 1), ((V)((6D * ToNum(k_4595))))))).S("\" stroke=\"#ffffff\" stroke-width=\"0.12\" opacity=\"0.7\"/><g transform=\"translate(").V(Call(f1_16, V.Undef, GetI(sp_4597, 0))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(sp_4597, 1), ((V)((6.6 * ToNum(k_4595))))))).S(") scale(").V(Call(f1_16, V.Undef, k_4595)).S(")\"><path d=\"M-1.4 -0.6l-0.8 -0.6M-1.4 0l-1 0M-1.4 0.6l-0.8 0.6M1.4 -0.6l0.8 -0.6M1.4 0l1 0M1.4 0.6l0.8 0.6\" stroke=\"#2a2420\" stroke-width=\"0.18\"/><ellipse rx=\"1\" ry=\"0.8\" fill=\"#2a2420\"/><circle cy=\"-0.8\" r=\"0.5\" fill=\"#3a3430\"/></g></g>").End()));
Y_4598 = PT_4583;
sp1_4599 = Add(Add(Add(Add(Call(line3_4363, V.Undef, C_4580, Arr(Arr(((V)((-40D))), ((V)((Y_4598 + 1D))), ((V)(6D))), Arr(((V)((-41.6))), ((V)((Y_4598 + 16D))), ((V)(5.4)))), ((V)(0.7)), ((V)("#c8945a"))), Call(ell3_4366, V.Undef, C_4580, ((V)((-41.7))), ((V)((Y_4598 + 16.6))), ((V)(5.4)), ((V)(1.4)), ((V)("#c8945a")))), Call(line3_4363, V.Undef, C_4580, Arr(Arr(((V)((-38.4))), ((V)((Y_4598 + 1D))), ((V)(6.6))), Arr(((V)((-37.4))), ((V)((Y_4598 + 14.4))), ((V)(7D)))), ((V)(0.6)), ((V)("#a87444")))), Call(poly3_4362, V.Undef, C_4580, Arr(Arr(((V)((-38.6))), ((V)((Y_4598 + 13.4))), ((V)(7D))), Arr(((V)((-35.6))), ((V)((Y_4598 + 13.8))), ((V)(7D))), Arr(((V)((-36D))), ((V)((Y_4598 + 18D))), ((V)(7D))), Arr(((V)((-38.4))), ((V)((Y_4598 + 17.4))), ((V)(7D)))), ((V)("#3a3a3a")))), Call(line3_4363, V.Undef, C_4580, Arr(Arr(((V)((-39D))), ((V)((Y_4598 + 1D))), ((V)(7.4))), Arr(((V)((-39.6))), ((V)((Y_4598 + 13D))), ((V)(7.8)))), ((V)(0.5)), ((V)("#d8a86a"))));
s_4587 = Add(s_4587, Add(Call(jar_4367, V.Undef, C_4580, ((V)((-39D))), ((V)(Y_4598)), ((V)(7D)), ((V)(3.6)), ((V)(9.4)), sp1_4599), Call(cyl3_4357, V.Undef, C_4580, Arr(((V)((-39D))), ((V)((Y_4598 + 9.4))), ((V)(7D))), Arr(((V)((-39D))), ((V)((Y_4598 + 10.4))), ((V)(7D))), ((V)(3.7)), ((V)("#b8b4a8")), Lit(ref _sh[86], _ln[86], ((V)(18D))))));
s_4587 = Add(s_4587, Call(WD_4358, V.Undef, C_4580, ((V)((-41.6))), ((V)((Y_4598 + 6.6))), ((V)(10.75)), ((V)(string.Concat("<rect width=\"5\" height=\"3.4\" rx=\"0.3\" fill=\"#f4ecd4\" opacity=\"0.9\"/><text x=\"2.5\" y=\"2.2\" text-anchor=\"middle\" font-family=\"", "'Segoe Print','Comic Sans MS',cursive", "\" font-size=\"1.3\" fill=\"#5a3a22\">spoons</text>")))));
s_4587 = Add(s_4587, Add(Add(Add(Call(mugH_4368, V.Undef, C_4580, ((V)((-27.6))), ((V)(Y_4598)), ((V)(7.6)), ((V)(3.2)), ((V)(7D)), ((V)("#f6f2ea")), ((V)((-1D)))), Call(mugC_4369, V.Undef, C_4580, ((V)((-27.6))), ((V)(Y_4598)), ((V)(7.6)), ((V)(3.2)), ((V)(7D)), ((V)("#f6f2ea")), ((V)("#6a4020")))), Call(WD_4358, V.Undef, C_4580, ((V)((-30.2))), ((V)((Y_4598 + 5.4))), ((V)(10.85)), ((V)("<text x=\"2.6\" y=\"1.4\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1.6\" fill=\"#c83a2a\">#1 COOK</text>")))), Call(poly3_4362, V.Undef, C_4580, Arr(Arr(((V)((-25.4))), ((V)((Y_4598 + 7D))), ((V)(10.1))), Arr(((V)((-24.6))), ((V)((Y_4598 + 6.2))), ((V)(10.2))), Arr(((V)((-24.8))), ((V)((Y_4598 + 7D))), ((V)(10D)))), ((V)("#c8b8a0")))));
s_4587 = Add(s_4587, Add(Call(mugC_4369, V.Undef, C_4580, ((V)((-20D))), ((V)(Y_4598)), ((V)(5D)), ((V)(2.9)), ((V)(6.2)), ((V)("#e0a030"))), Call(mugH_4368, V.Undef, C_4580, ((V)((-20D))), ((V)(Y_4598)), ((V)(5D)), ((V)(2.9)), ((V)(6.2)), ((V)("#e0a030")), ((V)(1D)))));
s_4587 = Add(s_4587, Add(Add(Call(cyl3_4357, V.Undef, C_4580, Arr(((V)((-11.4))), ((V)(Y_4598)), ((V)(6.4))), Arr(((V)((-11.4))), ((V)((Y_4598 + 7D))), ((V)(6.4))), ((V)(2.8)), ((V)("#c4c8cc")), Lit(ref _sh[87], _ln[87], ((V)(18D)), ((V)("gloss")))), Call(cyl3_4357, V.Undef, C_4580, Arr(((V)((-11.4))), ((V)((Y_4598 + 1.2))), ((V)(6.4))), Arr(((V)((-11.4))), ((V)((Y_4598 + 5.8))), ((V)(6.4))), ((V)(2.86)), ((V)("#c8402e")), Lit(ref _sh[88], _ln[88], ((V)(18D))))), Call(WD_4358, V.Undef, C_4580, ((V)((-13.6))), ((V)((Y_4598 + 4.6))), ((V)(9.3)), ((V)("<text x=\"2.2\" y=\"0.6\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-weight=\"700\" font-size=\"1.5\" fill=\"#f6e8c0\">BEANS</text><ellipse cx=\"3.6\" cy=\"-0.6\" rx=\"0.9\" ry=\"1.6\" fill=\"#000000\" opacity=\"0.18\"/>")))));
A_4600 = 0.2;
ax_4601 = Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(FdLibm.Cos(A_4600))), ((V)((-FdLibm.Sin(A_4600))))), Arr(((V)(0D)), ((V)(FdLibm.Sin(A_4600))), ((V)(FdLibm.Cos(A_4600)))));
s_4587 = Add(s_4587, Call(box3_4356, V.Undef, C_4580, Lit(ref _sh[90], _ln[90], Arr(((V)(1D)), ((V)(Y_4598)), ((V)(3.4))), ax_4601, ((V)(12D)), ((V)(15.6)), ((V)(1.8)), ((V)("#7a2a2a")), ((V)(0.3)), Lit(ref _sh[89], _ln[89], ((V)("<rect x=\"1\" y=\"1\" width=\"10\" height=\"13.6\" rx=\"0.4\" fill=\"none\" stroke=\"#e8c87a\" stroke-width=\"0.25\"/><text x=\"6\" y=\"5\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-style=\"italic\" font-size=\"1.7\" fill=\"#f2dca0\">Grandma's</text><text x=\"6\" y=\"7.2\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-size=\"1.5\" fill=\"#f2dca0\">Recipes</text><ellipse cx=\"4\" cy=\"11.6\" rx=\"1.6\" ry=\"1\" fill=\"#3a1414\" opacity=\"0.4\"/><rect y=\"9.4\" width=\"1.4\" height=\"1\" fill=\"#f6e8c0\"/>")), ((V)("<rect width=\"12\" height=\"1.8\" fill=\"#f2ead4\"/>"))))));
s_4587 = Add(s_4587, Add(Call(cyl3_4357, V.Undef, C_4580, Arr(((V)(10.4)), ((V)(Y_4598)), ((V)(8D))), Arr(((V)(10.4)), ((V)((Y_4598 + 7D))), ((V)(8D))), ((V)(2.6)), ((V)("#2f5ba8")), Lit(ref _sh[91], _ln[91], ((V)(18D)), ((V)("gloss")), ((V)("#f4f4f0")))), Call(WD_4358, V.Undef, C_4580, ((V)(8.3)), ((V)((Y_4598 + 4.8))), ((V)(10.65)), ((V)("<text x=\"2.1\" y=\"0.6\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1.4\" fill=\"#ffffff\">SALT</text><path d=\"M0.6 1.6h3\" stroke=\"#f2d04a\" stroke-width=\"0.4\"/>")))));
PX_4602 = 24D;
PZp_4603 = 9D;
s_4587 = Add(s_4587, Add(Call(cyl3_4357, V.Undef, C_4580, Arr(((V)(PX_4602)), ((V)(Y_4598)), ((V)(PZp_4603))), Arr(((V)(PX_4602)), ((V)((Y_4598 + 4.8))), ((V)(PZp_4603))), ((V)(3.4)), ((V)("#c06a3c")), Lit(ref _sh[92], _ln[92], ((V)(18D)), ((V)("#4a3020")))), Call(cyl3_4357, V.Undef, C_4580, Arr(((V)(PX_4602)), ((V)((Y_4598 + 4.2))), ((V)(PZp_4603))), Arr(((V)(PX_4602)), ((V)((Y_4598 + 5.4))), ((V)(PZp_4603))), ((V)(3.8)), ((V)("#c8744a")), Lit(ref _sh[93], _ln[93], ((V)(18D)), ((V)("#3a2618"))))));
leaf_4604 = Fn((V _arrowThis4717, int _argc4705, V x_4711, V y_4712, V z_4713, V sc_4714, V[] _rest4706) => {
MC[] _mc4719 = _mc;
IC[] _ic4720 = _ic;
V q_4718 = default;
V rot_4715 = default;
V c_4716 = default;
rot_4715 = (_argc4705 > 4 ? _rest4706[0] : V.Undef);
c_4716 = (_argc4705 > 5 ? _rest4706[1] : V.Undef);
q_4718 = InvokeC(C_4580, "P", ref _mc4719[370], Arr(x_4711, y_4712, z_4713));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_16, V.Undef, GetI(q_4718, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(q_4718, 1))).S(") rotate(").V(rot_4715).S(") scale(").V(Call(f1_16, V.Undef, ((V)((ToNum(GetC(C_4580, "k", ref _ic4720[394])) * ToNum(sc_4714)))))).S(")\"><path d=\"M0 0C-1.6 -0.6 -1.8 -2.6 0 -3.4C1.8 -2.6 1.6 -0.6 0 0Z\" fill=\"").V(c_4716).S("\"/><path d=\"M0 -0.2V-3\" stroke=\"#d8e8a0\" stroke-width=\"0.12\" opacity=\"0.7\"/><path d=\"M-0.6 -2.2Q0 -2 0.4 -1.2\" stroke=\"#e8f0b0\" stroke-width=\"0.2\" opacity=\"0.5\"/></g>").End()));
return default;
}, 6, "", true);
pl_4605 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-1.6))), ((V)(8D)), ((V)(0.4)), ((V)((-30D)))), Arr(((V)(1.8)), ((V)(8.6)), ((V)(0.2)), ((V)(25D))), Arr(((V)(0D)), ((V)(10D)), ((V)((-0.6))), ((V)(0D))), Arr(((V)((-2.8))), ((V)(6.4)), ((V)(1D)), ((V)((-60D)))), Arr(((V)(2.8)), ((V)(6.8)), ((V)(0.8)), ((V)(55D))), Arr(((V)((-0.6))), ((V)(7D)), ((V)(1.6)), ((V)((-10D)))), Arr(((V)(1D)), ((V)(9.2)), ((V)(1D)), ((V)(15D)))), "forEach", ref _mc4614[371], Fn((V _arrowThis4737, int _argc4721, V _a4723, V i_4727, V _a4725, V _a4726, V[] _rest4722) => {
V dx_4730 = default;
V dy_4732 = default;
V dz_4734 = default;
V r_4736 = default;
{ V _t4728 = ListOf(_a4723);
{ V _t4729 = GetIdx(_t4728, 0D);
dx_4730 = _t4729; }
{ V _t4731 = GetIdx(_t4728, 1D);
dy_4732 = _t4731; }
{ V _t4733 = GetIdx(_t4728, 2D);
dz_4734 = _t4733; }
{ V _t4735 = GetIdx(_t4728, 3D);
r_4736 = _t4735; }
}
return ((V)(pl_4605.V(Call(leaf_4604, V.Undef, Add(((V)(PX_4602)), dx_4730), Add(((V)(Y_4598)), dy_4732), Add(((V)(PZp_4603)), dz_4734), ((V)(1.1)), r_4736, ((V)((NumTruthy((ToNum(i_4727) % 3D)) ? "#5aa04a" : "#7ab85a"))))).Str));
}, 2, "", true));
s_4587 = ((V)(JsStrBuf.Begin().V(s_4587).S(pl_4605.Str).End()));
InvokeC(Arr(Arr(((V)((PX_4602 + 1.6))), ((V)(6D)), ((V)(0.4)), ((V)(0D))), Arr(((V)((PX_4602 + 3.4))), ((V)(4D)), ((V)(1.2)), ((V)(1.6)))), "forEach", ref _mc4614[374], Fn((V _arrowThis4753, int _argc4738, V _a4740, V _a4741, V _a4742, V _a4743, V[] _rest4739) => {
MC[] _mc4776 = _mc;
V root_4754 = default;
Tup tip_4755 = default;
V P_4756 = default;
V v_4757 = default;
V vx_4746 = default;
V n_4748 = default;
V dz_4750 = default;
V ph_4752 = default;
{ V _t4744 = ListOf(_a4740);
{ V _t4745 = GetIdx(_t4744, 0D);
vx_4746 = _t4745; }
{ V _t4747 = GetIdx(_t4744, 1D);
n_4748 = _t4747; }
{ V _t4749 = GetIdx(_t4744, 2D);
dz_4750 = _t4749; }
{ V _t4751 = GetIdx(_t4744, 3D);
ph_4752 = _t4751; }
}
root_4754 = Arr(vx_4746, ((V)((Y_4598 + 4D))), ((V)((PZp_4603 + 3D))));
tip_4755 = new Tup(Add(vx_4746, ((V)(1.4))), Add(((V)((PY_4582 - 14D))), n_4748), Add(((V)((PZ_4584 + 0.6))), dz_4750));
P_4756 = Call(rep_18, V.Undef, ((V)(7D)), FnTup((V _arrowThis4765, int _argc4758, V i_4764, V _a4761, V _a4762, V _a4763, V[] _rest4759) => {
double t_4766 = 0;
t_4766 = (ToNum(i_4764) / 6D);
return new Tup(Add(Add(GetI(root_4754, 0), ((V)(((ToNum(tip_4755.Get(0)) - ToNum(GetI(root_4754, 0))) * t_4766)))), ((V)((FdLibm.Sin((t_4766 * 4D)) * 0.6)))), Add(Add(GetI(root_4754, 1), ((V)(((((ToNum(tip_4755.Get(1)) - ToNum(GetI(root_4754, 1))) * t_4766) * t_4766) * 0.9)))), ((V)(((t_4766 > 0.3) ? 0D : (1.6 * t_4766))))), Add(GetI(root_4754, 2), ((V)(((ToNum(tip_4755.Get(2)) - ToNum(GetI(root_4754, 2))) * Min(1D, (t_4766 * 2.4)))))));
return default;
}, 1, "", true));
v_4757 = Call(line3_4363, V.Undef, C_4580, P_4756, ((V)(0.32)), ((V)("#4a7a32")));
InvokeC(InvokeC(P_4756, "slice", ref _mc4776[372], ((V)(1D))), "forEach", ref _mc4776[373], Fn((V _arrowThis4775, int _argc4767, V p_4773, V i_4774, V _a4771, V _a4772, V[] _rest4768) => {
return (v_4757 = Add(v_4757, Call(leaf_4604, V.Undef, Add(GetI(p_4773, 0), ((V)((NumTruthy((ToNum(i_4774) % 2D)) ? 0.6 : (-0.6))))), GetI(p_4773, 1), GetI(p_4773, 2), ((V)(0.85)), ((V)((NumTruthy((ToNum(i_4774) % 2D)) ? 50D : ((-40D) + ((180D * (((ToNum(i_4774) % 3D) == 2D) ? 1D : 0D)) * 0D))))), ((V)((NumTruthy((ToNum(i_4774) % 2D)) ? "#62a84e" : "#4e9440"))))));
}, 2, "", true));
s_4587 = Add(s_4587, Call(swayAt_4364, V.Undef, C_4580, root_4754, ((V)(2.4)), Add(((V)(5.4)), ph_4752), ph_4752, v_4757));
return default;
}, 1, "", true));
s_4587 = Add(s_4587, Add(Add(Call(cyl3_4357, V.Undef, C_4580, Arr(((V)(36D)), ((V)(Y_4598)), ((V)(8D))), Arr(((V)(36D)), ((V)((Y_4598 + 2.6))), ((V)(8D))), ((V)(4.2)), ((V)("#e8e2d0")), Lit(ref _sh[94], _ln[94], ((V)(20D)), ((V)("gloss")), ((V)("#e0d8c4")))), Call(cyl3_4357, V.Undef, C_4580, Arr(((V)(36D)), ((V)((Y_4598 + 2.6))), ((V)(8D))), Arr(((V)(36D)), ((V)((Y_4598 + 4.6))), ((V)(8D))), ((V)(3.8)), ((V)("#9ab8a8")), Lit(ref _sh[95], _ln[95], ((V)(20D)), ((V)("gloss")), ((V)("#8aa898"))))), Call(ell3_4366, V.Undef, C_4580, ((V)(36D)), ((V)((Y_4598 + 4.6))), ((V)(8D)), ((V)(1.4)), ((V)("#7a9888")))));
return Lit(ref _sh[96], _ln[96], ((V)(JsStrBuf.Begin().V(DEF19_4360).S("<defs><pattern id=\"pnTw\" width=\"2.4\" height=\"2.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"2.4\" height=\"2.4\" fill=\"#f4ece0\"/><rect width=\"1.2\" height=\"2.4\" fill=\"#c83030\" opacity=\"0.6\"/><rect width=\"2.4\" height=\"1.2\" fill=\"#c83030\" opacity=\"0.6\"/></pattern></defs>").End())), s_4587, InvokeC(C_4580, "bb", ref _mc4614[375], ((V)(3D))));
return default;
}, 1, "", true), ref _ic4777[395]);
return D_4564;
return default;
}, 1, "", true), ref _ic1450[396]);
SetC(N_70, "lam27", Fn((V _arrowThis4785, int _argc4778, V S_4784, V _a4781, V _a4782, V _a4783, V[] _rest4779) => {
IC[] _ic4983 = _ic;
V D_4786 = default;
D_4786 = Lit(ref _sh[97], _ln[97], ((V)(98D)), ((V)(26D)), ((V)("wall")), ((V)(46D)), Fn((V _arrowThis4793, int _argc4787, V _a4789, V _a4790, V _a4791, V _a4792, V[] _rest4788) => {
return Arr();
}, 0, "build", true));
SetC(D_4786, "fx", Fn((V _arrowThis4801, int _argc4794, V ctx_4800, V _a4797, V _a4798, V _a4799, V[] _rest4795) => {
MC[] _mc4906 = _mc;
IC[] _ic4846 = _ic;
V C_4802 = default;
V R_4803 = default;
V WH_4804 = default;
V EB_4805 = default;
double Y0_4806 = 0;
double HH_4807 = 0;
double DZ_4808 = 0;
V k_4809 = default;
V s_4810 = default;
V spk_4811 = default;
V fp_4812 = default;
double L0_4813 = 0;
double L1_4814 = 0;
double LW_4815 = 0;
double LC_4816 = 0;
V topDust_4817 = default;
V door_4818 = default;
V pc_4819 = default;
double R0x_4820 = 0;
double R1x_4821 = 0;
double RW_4822 = 0;
double RC_4823 = 0;
V IN_4824 = default;
V CARC_4825 = default;
double iz0_4826 = 0;
double iz1_4827 = 0;
double ix0_4828 = 0;
double ix1_4829 = 0;
double iy0_4830 = 0;
double iy1_4831 = 0;
double mid_4832 = 0;
V can_4833 = default;
double th_4834 = 0;
double hx_4835 = 0;
double hz_4836 = 0;
double dw_4837 = 0;
V ux_4838 = default;
V nz_4839 = default;
double cx_4840 = 0;
double cz_4841 = 0;
V AX_4842 = default;
V dFace_4843 = default;
V dBack_4844 = default;
double TY_4845 = 0;
C_4802 = Call(camW_4353, V.Undef, ctx_4800);
R_4803 = Call(rng_13, V.Undef, ((V)("lam27")));
WH_4804 = ((V)("#f2f1ea"));
EB_4805 = ((V)("#e8e2c8"));
Y0_4806 = 4D;
HH_4807 = 32D;
DZ_4808 = 14D;
k_4809 = GetC(C_4802, "k", ref _ic4846[397]);
Call(ext_4359, V.Undef, C_4802, Arr(Arr(((V)((-50D))), ((V)(((Y0_4806 + HH_4807) + 12D))), ((V)(0D))), Arr(((V)(50D)), ((V)((Y0_4806 - 14D))), ((V)(0D)))));
s_4810 = Call(WD_4358, V.Undef, C_4802, ((V)((-48D))), ((V)(((Y0_4806 + HH_4807) + 1D))), ((V)(0.05)), ((V)(JsStrBuf.Begin().S("<rect width=\"96\" height=\"").N((HH_4807 + 3D)).S("\" rx=\"2\" fill=\"#000000\" opacity=\"0.3\" filter=\"url(#m10b3)\"/>").End())));
s_4810 = Add(s_4810, Call(WD_4358, V.Undef, C_4802, ((V)((-44D))), ((V)((Y0_4806 - 0.6))), ((V)(0.06)), ((V)(JsStrBuf.Begin().S("<rect width=\"54\" height=\"14\" fill=\"url(#lmGl)\" opacity=\"0.9\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.9;0.9;0.3;0.9;0.5;0.9;0.9")), ((V)(13D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.7;0.71;0.73;0.74;0.76;1\"")))).S("</rect>").End()))));
spk_4811 = Fn((V _arrowThis4856, int _argc4847, V w_4853, V h_4854, V n_4855, V _a4852, V[] _rest4848) => {
MC[] _mc4864 = _mc;
return InvokeC(Call(rep_18, V.Undef, n_4855, Fn((V _arrowThis4863, int _argc4857, V _a4859, V _a4860, V _a4861, V _a4862, V[] _rest4858) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4803, V.Undef)) * ToNum(w_4853)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4803, V.Undef)) * ToNum(h_4854)))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.07 + (ToNum(Call(R_4803, V.Undef)) * 0.08)))))).S("\" fill=\"#b8b4a4\" opacity=\"0.5\"/>").End()));
}, 0, "", true)), "join", ref _mc4864[376], ((V)("")));
}, 3, "", true);
fp_4812 = Fn((V _arrowThis4873, int _argc4865, V x_4871, V y_4872, V _a4869, V _a4870, V[] _rest4866) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_4871).S("\" cy=\"").V(y_4872).S("\" rx=\"0.7\" ry=\"0.95\" fill=\"#c8b890\" opacity=\"0.14\"/><ellipse cx=\"").V(Add(x_4871, ((V)(1.1)))).S("\" cy=\"").N((ToNum(y_4872) - 0.4)).S("\" rx=\"0.6\" ry=\"0.85\" fill=\"#c8b890\" opacity=\"0.12\"/>").End()));
}, 2, "", true);
L0_4813 = (-46D);
L1_4814 = 14D;
LW_4815 = (L1_4814 - L0_4813);
LC_4816 = ((L0_4813 + L1_4814) / 2D);
topDust_4817 = Fn((V _arrowThis4881, int _argc4874, V w_4880, V _a4877, V _a4878, V _a4879, V[] _rest4875) => {
return ((V)(JsStrBuf.Begin().S("<rect width=\"").V(w_4880).S("\" height=\"").N(DZ_4808).S("\" fill=\"#d8d2bc\" opacity=\"0.35\"/>").V(Call(spk_4811, V.Undef, w_4880, ((V)(DZ_4808)), ((V)(40D)))).S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4880) * 0.3))))).S("\" y=\"2\" width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4880) * 0.3))))).S("\" height=\"").N((DZ_4808 - 4D)).S("\" fill=\"#ffffff\" opacity=\"0.18\"/>").End()));
}, 1, "", true);
s_4810 = Add(s_4810, Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[99], _ln[99], Arr(((V)(LC_4816)), ((V)(Y0_4806)), ((V)((DZ_4808 / 2D)))), ((V)(LW_4815)), ((V)(HH_4807)), ((V)(DZ_4808)), WH_4804, ((V)(0.2)), Lit(ref _sh[98], _ln[98], ((V)(JsStrBuf.Begin().S("<rect width=\"").N(LW_4815).S("\" height=\"").N(HH_4807).S("\" fill=\"none\" stroke=\"").V(EB_4805).S("\" stroke-width=\"0.8\"/>").End())), Call(topDust_4817, V.Undef, ((V)(LW_4815))), ((V)(JsStrBuf.Begin().S("<rect width=\"").N(DZ_4808).S("\" height=\"").N(HH_4807).S("\" fill=\"").V(EB_4805).S("\" opacity=\"0.4\"/>").V(Call(spk_4811, V.Undef, ((V)(DZ_4808)), ((V)(HH_4807)), ((V)(20D)))).End()))))));
door_4818 = Fn((V _arrowThis4893, int _argc4882, V x0_4888, V w_4889, V sag_4890, V pull_4891, V[] _rest4883) => {
MC[] _mc4905 = _mc;
V cx_4894 = default;
V ax_4895 = default;
V ex_4892 = default;
ex_4892 = (_argc4882 > 4 ? _rest4883[0] : V.Undef);
cx_4894 = Add(x0_4888, ((V)((ToNum(w_4889) / 2D))));
ax_4895 = Arr(Arr(((V)(FdLibm.Cos(ToNum(sag_4890)))), ((V)(FdLibm.Sin(ToNum(sag_4890)))), ((V)(0D))), Arr(((V)((-FdLibm.Sin(ToNum(sag_4890))))), ((V)(FdLibm.Cos(ToNum(sag_4890)))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return Add(Add(Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[101], _ln[101], Arr(cx_4894, ((V)((Y0_4806 + 0.4))), ((V)((DZ_4808 + 0.45)))), ax_4895, ((V)((ToNum(w_4889) - 0.6))), ((V)((HH_4807 - 0.8))), ((V)(0.9)), WH_4804, ((V)(0.1)), ((V)(0.5)), Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4889) - 0.6))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4807 - 0.8))))).S("\" fill=\"url(#lmS)\"/>").V(Call(spk_4811, V.Undef, w_4889, ((V)(HH_4807)), ((V)(30D)))).S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4889) - 0.6))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4807 - 0.8))))).S("\" fill=\"none\" stroke=\"").V(EB_4805).S("\" stroke-width=\"0.35\"/>").V((ex_4892 is var _t4896 && Truthy(_t4896) ? _t4896 : ((V)("")))).End()))))), Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[102], _ln[102], Arr(Add(cx_4894, pull_4891), ((V)((Y0_4806 + 3D))), ((V)((DZ_4808 + 1.6)))), ax_4895, ((V)(0.7)), ((V)(8D)), ((V)(0.6)), ((V)("#c8ccd0")), ((V)(0.2))))), InvokeC(InvokeC(Arr(((V)((Y0_4806 + 3.6))), ((V)((Y0_4806 + 10.4)))), "map", ref _mc4905[377], Fn((V _arrowThis4904, int _argc4897, V y_4903, V _a4900, V _a4901, V _a4902, V[] _rest4898) => {
return Call(cyl3_4357, V.Undef, C_4802, Arr(Add(cx_4894, pull_4891), y_4903, ((V)((DZ_4808 + 0.9)))), Arr(Add(cx_4894, pull_4891), y_4903, ((V)((DZ_4808 + 1.4)))), ((V)(0.35)), ((V)("#a8acb0")), Lit(ref _sh[103], _ln[103], ((V)(8D))));
}, 1, "", true)), "join", ref _mc4905[378], ((V)(""))));
return default;
}, 5, "", true);
s_4810 = Add(s_4810, Add(Call(door_4818, V.Undef, ((V)(L0_4813)), ((V)((LW_4815 / 2D))), ((V)(0.012)), ((V)(((LW_4815 / 4D) - 2.2))), ((V)(JsStrBuf.Begin().V(Call(fp_4812, V.Undef, ((V)(25D)), ((V)(22D)))).S("<ellipse cx=\"8\" cy=\"9\" rx=\"3\" ry=\"1.6\" fill=\"#d0b070\" opacity=\"0.12\"/>").End()))), Call(door_4818, V.Undef, ((V)(LC_4816)), ((V)((LW_4815 / 2D))), ((V)(0D)), ((V)((-((LW_4815 / 4D) - 2.2)))), ((V)(JsStrBuf.Begin().V(Call(fp_4812, V.Undef, ((V)(4D)), ((V)(24D)))).S("<g transform=\"translate(16 9) rotate(-8)\"><path d=\"M-3 1.6Q-3.4 -1 -1 -1.6Q0 -3.4 1.6 -2.4Q2.4 -1 3.2 -0.8Q3.8 0.6 2.6 1.6Z\" fill=\"#7ac860\"/><circle cx=\"1.6\" cy=\"-2\" r=\"0.25\" fill=\"#2a2a2a\"/><path d=\"M-2.4 1.6v1M1.6 1.6v1\" stroke=\"#5aa840\" stroke-width=\"0.6\"/><path d=\"M-1 -1.2l0.6 -0.8l0.6 0.8\" fill=\"#f2d04a\"/></g>").End())))));
pc_4819 = InvokeC(C_4802, "P", ref _mc4906[379], Arr(((V)((L0_4813 + 0.4))), ((V)((Y0_4806 + 0.4))), ((V)((DZ_4808 + 0.95)))));
s_4810 = ((V)(JsStrBuf.Begin().V(s_4810).S("<g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(f1_16, V.Undef, GetI(pc_4819, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(pc_4819, 1))).S(";-3 ").V(Call(f1_16, V.Undef, GetI(pc_4819, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(pc_4819, 1))).S(";0 ").V(Call(f1_16, V.Undef, GetI(pc_4819, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(pc_4819, 1))).End())), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("<path d=\"M").V(Call(f1_16, V.Undef, Add(GetI(pc_4819, 0), ((V)((0.2 * ToNum(k_4809))))))).S(" ").V(Call(f1_16, V.Undef, GetI(pc_4819, 1))).S("Q").V(Call(f1_16, V.Undef, Add(GetI(pc_4819, 0), ((V)((3D * ToNum(k_4809))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(pc_4819, 1), ((V)((1.6 * ToNum(k_4809))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(pc_4819, 0), ((V)((6D * ToNum(k_4809))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(pc_4819, 1), ((V)((0.8 * ToNum(k_4809))))))).S("q0.6 -0.8 -0.2 -1\" stroke=\"").V(EB_4805).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_4809)))))).S("\" fill=\"none\" stroke-linecap=\"round\"/></g>").S("<path d=\"M").V(Call(f1_16, V.Undef, Add(GetI(pc_4819, 0), ((V)((0.3 * ToNum(k_4809))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(pc_4819, 1)) - (0.2 * ToNum(k_4809))))))).S("h").V(Call(f1_16, V.Undef, ((V)((5.6 * ToNum(k_4809)))))).S("\" stroke=\"#b8a888\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_4809)))))).S("\" opacity=\"0.8\"/>").End()));
R0x_4820 = 16D;
R1x_4821 = 46D;
RW_4822 = (R1x_4821 - R0x_4820);
RC_4823 = ((R0x_4820 + R1x_4821) / 2D);
IN_4824 = ((V)("#e6e4da"));
CARC_4825 = Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[106], _ln[106], Arr(((V)(RC_4823)), ((V)(Y0_4806)), ((V)((DZ_4808 / 2D)))), ((V)(RW_4822)), ((V)(HH_4807)), ((V)(DZ_4808)), WH_4804, ((V)(0.2)), Lit(ref _sh[104], _ln[104], Arr(((V)(1.4)), ((V)(1.4)), ((V)(1.4)), ((V)(1.4)))), Lit(ref _sh[105], _ln[105], Call(topDust_4817, V.Undef, ((V)(RW_4822))), ((V)(JsStrBuf.Begin().S("<rect width=\"").N(DZ_4808).S("\" height=\"").N(HH_4807).S("\" fill=\"").V(EB_4805).S("\" opacity=\"0.4\"/>").End())))));
iz0_4826 = 0.8;
iz1_4827 = DZ_4808;
ix0_4828 = (R0x_4820 + 1.4);
ix1_4829 = (R1x_4821 - 1.4);
iy0_4830 = (Y0_4806 + 1.4);
iy1_4831 = ((Y0_4806 + HH_4807) - 1.4);
mid_4832 = (Y0_4806 + (HH_4807 / 2D));
s_4810 = Add(s_4810, Add(Call(poly3_4362, V.Undef, C_4802, Arr(Arr(((V)(ix0_4828)), ((V)(iy0_4830)), ((V)(iz0_4826))), Arr(((V)(ix1_4829)), ((V)(iy0_4830)), ((V)(iz0_4826))), Arr(((V)(ix1_4829)), ((V)(iy1_4831)), ((V)(iz0_4826))), Arr(((V)(ix0_4828)), ((V)(iy1_4831)), ((V)(iz0_4826)))), Call(shade_10, V.Undef, IN_4824, ((V)(0.86)))), Invoke(GetC(RD_8, "H12", ref _ic4846[398]), "innerW", C_4802, ((V)(ix0_4828)), ((V)(ix1_4829)), ((V)(iy0_4830)), ((V)(iy1_4831)), ((V)(iz0_4826)), ((V)(iz1_4827)), IN_4824, ((V)(0.9)))));
s_4810 = Add(s_4810, Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[107], _ln[107], Arr(((V)(RC_4823)), ((V)((mid_4832 - 0.6))), ((V)(((iz0_4826 + iz1_4827) / 2D)))), ((V)((ix1_4829 - ix0_4828))), ((V)(1.2)), ((V)(((iz1_4827 - iz0_4826) - 0.6))), WH_4804, ((V)(0D)))));
can_4833 = Fn((V _arrowThis4920, int _argc4907, V x_4913, V y_4914, V z_4915, V r_4916, V[] _rest4908) => {
V h_4917 = default;
V c_4918 = default;
V lbl_4919 = default;
h_4917 = (_argc4907 > 4 ? _rest4908[0] : V.Undef);
c_4918 = (_argc4907 > 5 ? _rest4908[1] : V.Undef);
lbl_4919 = (_argc4907 > 6 ? _rest4908[2] : V.Undef);
return Add(Add(Call(cyl3_4357, V.Undef, C_4802, Arr(x_4913, y_4914, z_4915), Arr(x_4913, Add(y_4914, h_4917), z_4915), r_4916, ((V)("#c4c8cc")), Lit(ref _sh[108], _ln[108], ((V)(16D)), ((V)("gloss")))), Call(cyl3_4357, V.Undef, C_4802, Arr(x_4913, Add(y_4914, ((V)((ToNum(h_4917) * 0.2)))), z_4915), Arr(x_4913, Add(y_4914, ((V)((ToNum(h_4917) * 0.82)))), z_4915), Add(r_4916, ((V)(0.05))), c_4918, Lit(ref _sh[109], _ln[109], ((V)(16D))))), (Truthy(lbl_4919) ? Call(WD_4358, V.Undef, C_4802, ((V)((ToNum(x_4913) - ToNum(r_4916)))), Add(y_4914, ((V)((ToNum(h_4917) * 0.62)))), Add(Add(z_4915, r_4916), ((V)(0.05))), ((V)(JsStrBuf.Begin().S("<text x=\"").V(r_4916).S("\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1\" fill=\"#ffffff\">").V(lbl_4919).S("</text>").End()))) : ((V)(""))));
}, 7, "", true);
s_4810 = Add(s_4810, Add(Add(Add(Call(can_4833, V.Undef, ((V)(20.6)), ((V)(iy0_4830)), ((V)(5D)), ((V)(2.2)), ((V)(5.4)), ((V)("#2f7a3a")), ((V)("PEAS"))), Call(can_4833, V.Undef, ((V)(25.8)), ((V)(iy0_4830)), ((V)(6.4)), ((V)(2.2)), ((V)(5.4)), ((V)("#c8402e")), ((V)("SOUP")))), Call(cyl3_4357, V.Undef, C_4802, Arr(((V)(31.6)), ((V)(iy0_4830)), ((V)(6D))), Arr(((V)(31.6)), ((V)((iy0_4830 + 5.6))), ((V)(6D))), ((V)(2.6)), ((V)("#e8b86a")), Lit(ref _sh[110], _ln[110], ((V)(16D)), ((V)("#c83a2a"))))), Call(cyl3_4357, V.Undef, C_4802, Arr(((V)(31.6)), ((V)((iy0_4830 + 5.6))), ((V)(6D))), Arr(((V)(31.6)), ((V)((iy0_4830 + 6.8))), ((V)(6D))), ((V)(2.7)), ((V)("#c83a2a")), Lit(ref _sh[111], _ln[111], ((V)(16D))))));
s_4810 = Add(s_4810, Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[113], _ln[113], Arr(((V)(24D)), ((V)(mid_4832)), ((V)(6D))), ((V)(7D)), ((V)(12D)), ((V)(3D)), ((V)("#f2c040")), ((V)(0.2)), Lit(ref _sh[112], _ln[112], ((V)("<rect width=\"7\" height=\"12\" fill=\"#f2c040\"/><circle cx=\"3.5\" cy=\"7\" r=\"2.4\" fill=\"#ffffff\"/><circle cx=\"3.5\" cy=\"7\" r=\"1.8\" fill=\"#d8903a\"/><text x=\"3.5\" y=\"3\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1.4\" fill=\"#c83a2a\">O's</text>"))))));
InvokeC(Arr(Arr(((V)(30D)), ((V)("#c83a2a"))), Arr(((V)(33D)), ((V)("#6a8a3a"))), Arr(((V)(36D)), ((V)("#e0a030")))), "forEach", ref _mc4906[380], Fn((V _arrowThis4932, int _argc4921, V _a4923, V _a4924, V _a4925, V _a4926, V[] _rest4922) => {
V x_4929 = default;
V c_4931 = default;
{ V _t4927 = ListOf(_a4923);
{ V _t4928 = GetIdx(_t4927, 0D);
x_4929 = _t4928; }
{ V _t4930 = GetIdx(_t4927, 1D);
c_4931 = _t4930; }
}
return (s_4810 = Add(s_4810, Add(Call(cyl3_4357, V.Undef, C_4802, Arr(x_4929, ((V)(mid_4832)), ((V)(8.4))), Arr(x_4929, ((V)((mid_4832 + 4D))), ((V)(8.4))), ((V)(1.2)), ((V)("#f2f0e8")), Lit(ref _sh[114], _ln[114], ((V)(12D)))), Call(cyl3_4357, V.Undef, C_4802, Arr(x_4929, ((V)((mid_4832 + 4D))), ((V)(8.4))), Arr(x_4929, ((V)((mid_4832 + 5D))), ((V)(8.4))), ((V)(1.25)), c_4931, Lit(ref _sh[115], _ln[115], ((V)(12D)))))));
}, 1, "", true));
s_4810 = Add(s_4810, CARC_4825);
s_4810 = Add(s_4810, Add(Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[116], _ln[116], Arr(((V)((-16D))), ((V)((Y0_4806 - 1.2))), ((V)(11D))), ((V)(50D)), ((V)(1.2)), ((V)(2D)), ((V)("#e8e8e2")), ((V)(0.3)))), Call(poly3_4362, V.Undef, C_4802, Arr(Arr(((V)((-40.6))), ((V)((Y0_4806 - 1.25))), ((V)(10.4))), Arr(((V)(8.6)), ((V)((Y0_4806 - 1.25))), ((V)(10.4))), Arr(((V)(8.6)), ((V)((Y0_4806 - 1.25))), ((V)(11.6))), Arr(((V)((-40.6))), ((V)((Y0_4806 - 1.25))), ((V)(11.6)))), ((V)("#fffbe6")), ((V)("opacity=\"0.9\"")))));
InvokeC(Arr(Arr(((V)((-38D))), ((V)("#e86a5a")), ((V)(0D))), Arr(((V)((-30D))), ((V)("#5a9ad8")), ((V)(1.1))), Arr(((V)((-22D))), ((V)("#f2f2ea")), ((V)(2D)))), "forEach", ref _mc4906[381], Fn((V _arrowThis4946, int _argc4933, V _a4935, V _a4936, V _a4937, V _a4938, V[] _rest4934) => {
V hk_4947 = default;
V m_4948 = default;
V x_4941 = default;
V c_4943 = default;
V ph_4945 = default;
{ V _t4939 = ListOf(_a4935);
{ V _t4940 = GetIdx(_t4939, 0D);
x_4941 = _t4940; }
{ V _t4942 = GetIdx(_t4939, 1D);
c_4943 = _t4942; }
{ V _t4944 = GetIdx(_t4939, 2D);
ph_4945 = _t4944; }
}
hk_4947 = Arr(x_4941, ((V)(Y0_4806)), ((V)((DZ_4808 - 2.6))));
m_4948 = Add(Call(mugC_4369, V.Undef, C_4802, x_4941, ((V)((Y0_4806 - 7.8))), ((V)((DZ_4808 - 2.6))), ((V)(2.4)), ((V)(5.4)), c_4943), Call(mugH_4368, V.Undef, C_4802, x_4941, ((V)((Y0_4806 - 7.8))), ((V)((DZ_4808 - 2.6))), ((V)(2.4)), ((V)(5.4)), c_4943, ((V)(1D))));
s_4810 = Add(s_4810, Add(Call(line3_4363, V.Undef, C_4802, Arr(Arr(x_4941, ((V)(Y0_4806)), ((V)((DZ_4808 - 2.6)))), Arr(x_4941, ((V)((Y0_4806 - 1D))), ((V)((DZ_4808 - 2.6)))), Arr(Add(x_4941, ((V)(0.8))), ((V)((Y0_4806 - 1.6))), ((V)((DZ_4808 - 2.4))))), ((V)(0.28)), ((V)("#b8bcc0"))), Call(swayAt_4364, V.Undef, C_4802, Arr(Add(x_4941, ((V)(2.8))), ((V)((Y0_4806 - 1.4))), ((V)((DZ_4808 - 2.6)))), ((V)(3.2)), ((V)((3.8 + (ToNum(ph_4945) * 0.5)))), ph_4945, m_4948)));
return default;
}, 1, "", true));
th_4834 = 1.95;
hx_4835 = (R0x_4820 + 0.2);
hz_4836 = (DZ_4808 + 0.45);
dw_4837 = (RW_4822 - 0.6);
ux_4838 = Arr(((V)(FdLibm.Cos(th_4834))), ((V)(0D)), ((V)(FdLibm.Sin(th_4834))));
nz_4839 = Arr(((V)((-FdLibm.Sin(th_4834)))), ((V)(0D)), ((V)(FdLibm.Cos(th_4834))));
cx_4840 = (hx_4835 + ((ToNum(GetI(ux_4838, 0)) * dw_4837) / 2D));
cz_4841 = (hz_4836 + ((ToNum(GetI(ux_4838, 2)) * dw_4837) / 2D));
AX_4842 = Arr(ux_4838, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), nz_4839);
dFace_4843 = ((V)(JsStrBuf.Begin().S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)(dw_4837)))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4807 - 0.8))))).S("\" fill=\"url(#lmS)\"/>").V(Call(spk_4811, V.Undef, ((V)(dw_4837)), ((V)(HH_4807)), ((V)(26D)))).S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)(dw_4837)))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4807 - 0.8))))).S("\" fill=\"none\" stroke=\"").V(EB_4805).S("\" stroke-width=\"0.35\"/>").V(Call(fp_4812, V.Undef, ((V)((dw_4837 - 4D))), ((V)(20D)))).End()));
dBack_4844 = ((V)(JsStrBuf.Begin().S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)(dw_4837)))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4807 - 0.8))))).S("\" fill=\"#e2e0d6\"/><circle cx=\"").V(Call(f1_16, V.Undef, ((V)((dw_4837 - 2D))))).S("\" cy=\"4\" r=\"0.8\" fill=\"#b8bcc0\"/><circle cx=\"").V(Call(f1_16, V.Undef, ((V)((dw_4837 - 2D))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((HH_4807 - 5D))))).S("\" r=\"0.8\" fill=\"#b8bcc0\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)((dw_4837 - 3.4))))).S("\" y=\"3\" width=\"2.8\" height=\"2\" fill=\"#c8ccd0\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)((dw_4837 - 3.4))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)((HH_4807 - 6D))))).S("\" width=\"2.8\" height=\"2\" fill=\"#c8ccd0\"/>").End()));
s_4810 = Add(s_4810, Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[118], _ln[118], Arr(((V)(cx_4840)), ((V)((Y0_4806 + 0.4))), ((V)(cz_4841))), AX_4842, ((V)(dw_4837)), ((V)((HH_4807 - 0.8))), ((V)(0.9)), WH_4804, ((V)(0.1)), Lit(ref _sh[117], _ln[117], dFace_4843, dBack_4844))));
{
double px_4949 = 0;
double pz_4950 = 0;
px_4949 = ((cx_4840 + (ToNum(GetI(ux_4838, 0)) * ((dw_4837 / 2D) - 2.4))) + (ToNum(GetI(nz_4839, 0)) * 1.2));
pz_4950 = ((cz_4841 + (ToNum(GetI(ux_4838, 2)) * ((dw_4837 / 2D) - 2.4))) + (ToNum(GetI(nz_4839, 2)) * 1.2));
s_4810 = Add(s_4810, Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[119], _ln[119], Arr(((V)(px_4949)), ((V)((Y0_4806 + 3D))), ((V)(pz_4950))), AX_4842, ((V)(0.7)), ((V)(8D)), ((V)(0.6)), ((V)("#c8ccd0")), ((V)(0.2)))));
}
InvokeC(Arr(((V)((Y0_4806 + 3D))), ((V)(((Y0_4806 + HH_4807) - 5D)))), "forEach", ref _mc4906[382], Fn((V _arrowThis4958, int _argc4951, V y_4957, V _a4954, V _a4955, V _a4956, V[] _rest4952) => {
return (s_4810 = Add(s_4810, Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[120], _ln[120], Arr(((V)((R0x_4820 + 0.9))), y_4957, ((V)((DZ_4808 + 0.2)))), ((V)(1.4)), ((V)(2.2)), ((V)(1D)), ((V)("#b8bcc0")), ((V)(0.2))))));
}, 1, "", true));
TY_4845 = (Y0_4806 + HH_4807);
s_4810 = Add(s_4810, Call(box3_4356, V.Undef, C_4802, Lit(ref _sh[122], _ln[122], Arr(((V)((-30D))), ((V)(TY_4845)), ((V)(7D))), ((V)(14D)), ((V)(6D)), ((V)(9D)), ((V)("#c8a060")), ((V)(0.8)), Lit(ref _sh[121], _ln[121], Add(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis4966, int _argc4959, V i_4965, V _a4962, V _a4963, V _a4964, V[] _rest4960) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 ").V(Add(i_4965, ((V)(0.5)))).S("H14\" stroke=\"#8a6430\" stroke-width=\"0.3\"/>").End()));
}, 1, "", true)), "join", ref _mc4906[383], ((V)(""))), InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis4974, int _argc4967, V i_4973, V _a4970, V _a4971, V _a4972, V[] _rest4968) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((ToNum(i_4973) * 1.4) + 0.7)).S(" 0V6\" stroke=\"#a87e44\" stroke-width=\"0.2\"/>").End()));
}, 1, "", true)), "join", ref _mc4906[384], ((V)("")))), ((V)("<rect x=\"1\" y=\"1\" width=\"12\" height=\"7\" fill=\"#5a3e20\" opacity=\"0.5\"/>"))))));
s_4810 = Add(s_4810, Add(Call(cyl3_4357, V.Undef, C_4802, Arr(((V)((-12D))), ((V)(TY_4845)), ((V)(7D))), Arr(((V)((-12D))), ((V)((TY_4845 + 4D))), ((V)(7D))), ((V)(4.6)), ((V)("#2e5a8a")), Lit(ref _sh[123], _ln[123], ((V)(22D)), ((V)("gloss")), ((V)("#2e5a8a")), Fn((V _arrowThis4982, int _argc4975, V cr_4981, V _a4978, V _a4979, V _a4980, V[] _rest4976) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").V(Call(f1_16, V.Undef, cr_4981)).S("\" fill=\"#3a6a9a\"/><circle r=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(cr_4981) * 0.7))))).S("\" fill=\"none\" stroke=\"#e8c870\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(cr_4981) * 0.05))))).S("\"/><circle r=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(cr_4981) * 0.3))))).S("\" fill=\"#e8c870\" opacity=\"0.6\"/>").End()));
}, 1, "cap", true))), Call(WD_4358, V.Undef, C_4802, ((V)((-15.4))), ((V)((TY_4845 + 2.6))), ((V)(11.65)), ((V)("<text x=\"3.4\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-weight=\"700\" font-size=\"1.2\" fill=\"#f2dc98\">BUTTER</text>")))));
return Lit(ref _sh[124], _ln[124], ((V)(JsStrBuf.Begin().V(DEF19_4360).S("<defs><linearGradient id=\"lmS\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.5\"/><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.75\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#c8c4b0\" stop-opacity=\"0.25\"/></linearGradient><linearGradient id=\"lmGl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff6d4\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#fff6d4\" stop-opacity=\"0\"/></linearGradient></defs>").End())), s_4810, InvokeC(C_4802, "bb", ref _mc4906[385], ((V)(3D))));
return default;
}, 1, "", true), ref _ic4983[399]);
return D_4786;
return default;
}, 1, "", true), ref _ic1450[400]);
{
V K2_4984 = default;
V box_4985 = default;
V cyl_4986 = default;
V ball_4987 = default;
V slab_4988 = default;
V slabX_4989 = default;
V disc_4990 = default;
V W__4991 = default;
V M__4992 = default;
V PL_4993 = default;
V em_4994 = default;
V rod_4995 = default;
V glue_4996 = default;
V face_4997 = default;
V qd_4998 = default;
K2_4984 = GetC(X_9, "K", ref _ic1450[401]);
{ V _t4999 = K2_4984;
if (_t4999.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4999));
{ V _t5000 = Get(_t4999, "box");
box_4985 = _t5000; }
{ V _t5001 = Get(_t4999, "cyl");
cyl_4986 = _t5001; }
{ V _t5002 = Get(_t4999, "ball");
ball_4987 = _t5002; }
{ V _t5003 = Get(_t4999, "slab");
slab_4988 = _t5003; }
{ V _t5004 = Get(_t4999, "slabX");
slabX_4989 = _t5004; }
{ V _t5005 = Get(_t4999, "disc");
disc_4990 = _t5005; } }
{ V _t5006 = GetC(RD_8, "H16", ref _ic1450[402]);
if (_t5006.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5006));
{ V _t5007 = Get(_t5006, "W_");
W__4991 = _t5007; }
{ V _t5008 = Get(_t5006, "M_");
M__4992 = _t5008; }
{ V _t5009 = Get(_t5006, "PL");
PL_4993 = _t5009; }
{ V _t5010 = Get(_t5006, "em");
em_4994 = _t5010; }
{ V _t5011 = Get(_t5006, "rod");
rod_4995 = _t5011; } }
{ V _t5012 = GetC(RD_8, "H22", ref _ic1450[403]);
if (_t5012.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5012));
{ V _t5013 = Get(_t5012, "glue");
glue_4996 = _t5013; } }
{ V _t5014 = GetC(RD_8, "H23", ref _ic1450[404]);
if (_t5014.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5014));
{ V _t5015 = Get(_t5014, "face");
face_4997 = _t5015; }
{ V _t5016 = Get(_t5014, "qd");
qd_4998 = _t5016; } }
SetC(N_70, "china27", Fn((V _arrowThis5024, int _argc5017, V S_5023, V _a5020, V _a5021, V _a5022, V[] _rest5018) => {
MC[] _mc5059 = _mc;
V PA_5025 = default;
V PD_5026 = default;
V MB_5027 = default;
V BR2_5028 = default;
double W_5029 = 0;
double Dp_5030 = 0;
double WU_5031 = 0;
double DU_5032 = 0;
double ZU_5033 = 0;
double Y1_5034 = 0;
double HU_5035 = 0;
double ZF_5036 = 0;
double BW_5037 = 0;
V SH_5038 = default;
V BAYS_5039 = default;
PA_5025 = ((V)("#ece6d6"));
PD_5026 = Call(shade_10, V.Undef, PA_5025, ((V)(0.9)));
MB_5027 = ((V)("#e9e6e0"));
BR2_5028 = ((V)("#c99a3e"));
W_5029 = 100D;
Dp_5030 = 40D;
WU_5031 = 96D;
DU_5032 = 20D;
ZU_5033 = ((((-Dp_5030) / 2D) + (DU_5032 / 2D)) + 1D);
Y1_5034 = 46D;
HU_5035 = 84D;
ZF_5036 = (ZU_5033 + (DU_5032 / 2D));
BW_5037 = ((WU_5031 - 8D) / 2D);
SH_5038 = Arr(((V)(76D)), ((V)(104D)));
BAYS_5039 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5059[388], Fn((V _arrowThis5047, int _argc5040, V sg_5046, V _a5043, V _a5044, V _a5045, V[] _rest5041) => {
MC[] _mc5058 = _mc;
return InvokeC(Arr(((V)((Y1_5034 + 2D))), Add(GetI(SH_5038, 0), ((V)(1.6))), Add(GetI(SH_5038, 1), ((V)(1.6)))), "forEach", ref _mc5058[387], Fn((V _arrowThis5056, int _argc5048, V b_5054, V j_5055, V _a5052, V _a5053, V[] _rest5049) => {
MC[] _mc5057 = _mc;
return PushC(BAYS_5039, ref _mc5057[386], Lit(ref _sh[125], _ln[125], ((V)((ToNum(sg_5046) * ((BW_5037 / 2D) + 0.75)))), b_5054, (LtN(j_5055, 2D) ? GetK(SH_5038, j_5055) : ((V)(((Y1_5034 + 2D) + HU_5035)))), j_5055));
}, 2, "", true));
}, 1, "", true));
return Lit(ref _sh[186], _ln[186], ((V)(104D)), ((V)(46D)), Fn((V _arrowThis5066, int _argc5060, V _a5062, V _a5063, V _a5064, V _a5065, V[] _rest5061) => {
MC[] _mc5078 = _mc;
V o_5067 = default;
V on_5068 = default;
V LC_5069 = default;
V CT_5070 = default;
V BS_5071 = default;
V TB_5072 = default;
V SB_5073 = default;
V BOT_5074 = default;
V plate_5075 = default;
V ST_5076 = default;
V fr_5077 = default;
o_5067 = Arr();
on_5068 = Call(glue_4996, V.Undef, o_5067);
PushC(o_5067, ref _mc5078[389], Call(box_4985, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_5029 - 8D))), ((V)(5D)), ((V)((Dp_5030 - 8D))), ((V)("#3a3630")), Call(W__4991, V.Undef, Lit(ref _sh[126], _ln[126], ((V)(0.4))))));
LC_5069 = Call(box_4985, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(W_5029)), ((V)(38D)), ((V)(Dp_5030)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[127], _ln[127], ((V)(0.6)))));
PushC(o_5067, ref _mc5078[390], LC_5069);
InvokeC(Arr(((V)((-34.5))), ((V)(34.5))), "forEach", ref _mc5078[391], Fn((V _arrowThis5086, int _argc5079, V x_5085, V _a5082, V _a5083, V _a5084, V[] _rest5080) => {
V DR_5087 = default;
DR_5087 = CallT(on_5068, V.Undef, LC_5069, Arr(Call(box_4985, V.Undef, x_5085, ((V)(7D)), ((V)(((Dp_5030 / 2D) + 0.45))), ((V)(28D)), ((V)(34D)), ((V)(0.8)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[128], _ln[128], ((V)(0.5)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5068, V.Undef, DR_5087, Arr(Call(box_4985, V.Undef, x_5085, ((V)(7D)), ((V)(((Dp_5030 / 2D) + 1.15))), ((V)(28D)), ((V)(3D)), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[129], _ln[129], ((V)(0.3))))), Call(box_4985, V.Undef, x_5085, ((V)(38D)), ((V)(((Dp_5030 / 2D) + 1.15))), ((V)(28D)), ((V)(3D)), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(0.3))))), Call(box_4985, V.Undef, ((V)((ToNum(x_5085) - 12.5))), ((V)(10D)), ((V)(((Dp_5030 / 2D) + 1.15))), ((V)(3D)), ((V)(28D)), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(0.3))))), Call(box_4985, V.Undef, Add(x_5085, ((V)(12.5))), ((V)(10D)), ((V)(((Dp_5030 / 2D) + 1.15))), ((V)(3D)), ((V)(28D)), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[132], _ln[132], ((V)(0.3))))), Call(box_4985, V.Undef, x_5085, ((V)(10D)), ((V)(((Dp_5030 / 2D) + 0.95))), ((V)(22D)), ((V)(28D)), ((V)(0.1)), PD_5026, Lit(ref _sh[133], _ln[133], ((V)(0D)), ((V)(1D)))), Call(ball_4987, V.Undef, Add(x_5085, ((V)((LtN(x_5085, 0D) ? 10.6 : (-10.6))))), ((V)(23D)), ((V)(((Dp_5030 / 2D) + 1.9))), ((V)(1.1)), BR2_5028, Call(M__4992, V.Undef, Lit(ref _sh[134], _ln[134], ((V)(3D)), ((V)(8D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(9D)), ((V)(20.4)), ((V)(31.8))), "forEach", ref _mc5078[392], Fn((V _arrowThis5095, int _argc5088, V y_5094, V _a5091, V _a5092, V _a5093, V[] _rest5089) => {
V DW_5096 = default;
DW_5096 = CallT(on_5068, V.Undef, LC_5069, Arr(Call(box_4985, V.Undef, ((V)(0D)), y_5094, ((V)(((Dp_5030 / 2D) + 0.45))), ((V)(36D)), ((V)(10.4)), ((V)(0.8)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(0.5)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5068, V.Undef, DW_5096, Arr(Call(box_4985, V.Undef, ((V)(0D)), Add(y_5094, ((V)(1.6))), ((V)(((Dp_5030 / 2D) + 0.95))), ((V)(30D)), ((V)(7.2)), ((V)(0.1)), PD_5026, Lit(ref _sh[136], _ln[136], ((V)(0D)), ((V)(1D)))), Call(slabX_4989, V.Undef, ((V)(0D)), Add(y_5094, ((V)(5.2))), ((V)(((Dp_5030 / 2D) + 1.5))), ((V)(7D)), ((V)(1.4)), ((V)(1D)), BR2_5028, Call(M__4992, V.Undef, Lit(ref _sh[137], _ln[137], ((V)(0.5)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
CT_5070 = Call(box_4985, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)((W_5029 + 4D))), ((V)(3D)), ((V)((Dp_5030 + 2D))), MB_5027, Lit(ref _sh[138], _ln[138], ((V)(0.8)), ((V)("cer")), ((V)(1D))));
PushC(o_5067, ref _mc5078[393], CT_5070);
Call(on_5068, V.Undef, CT_5070, Arr(Call(slabX_4989, V.Undef, ((V)(0D)), ((V)(44.2)), ((V)(((Dp_5030 / 2D) + 1.05))), ((V)((W_5029 + 2D))), ((V)(0.2)), ((V)(0.05)), ((V)("#c8c2b8")), Lit(ref _sh[139], _ln[139], ((V)(0D)), ((V)(1D)))), Call(cyl_4986, V.Undef, ((V)(28D)), ((V)(46D)), ((V)(13D)), ((V)(2D)), ((V)(6D)), ((V)("#f6f4ee")), Lit(ref _sh[140], _ln[140], ((V)(14D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.6))), Arr(((V)(1D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.7)))))), Call(cyl_4986, V.Undef, ((V)(28D)), ((V)(52D)), ((V)(13D)), ((V)(7.4)), ((V)(0.8)), ((V)("#f6f4ee")), Lit(ref _sh[141], _ln[141], ((V)(20D)), ((V)("cer")))), Call(cyl_4986, V.Undef, ((V)(28D)), ((V)(52.8)), ((V)(13D)), ((V)(5.6)), ((V)(4.6)), ((V)("#f2dc8a")), Lit(ref _sh[142], _ln[142], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(4.6)), ((V)(0D)), ((V)(0.92)))))), Call(cyl_4986, V.Undef, ((V)(28D)), ((V)(57.4)), ((V)(13D)), ((V)(5.2)), ((V)(0.6)), ((V)("#fbf6e6")), Lit(ref _sh[143], _ln[143], ((V)(18D)))), Call(ball_4987, V.Undef, ((V)(26D)), ((V)(58D)), ((V)(11.4)), ((V)(0.9)), ((V)("#f2d43a")), Lit(ref _sh[144], _ln[144], ((V)(3D)), ((V)(8D)))), Call(ball_4987, V.Undef, ((V)(30D)), ((V)(58D)), ((V)(14D)), ((V)(0.9)), ((V)("#f2d43a")), Lit(ref _sh[145], _ln[145], ((V)(3D)), ((V)(8D)))), Call(cyl_4986, V.Undef, ((V)((-30D))), ((V)(46D)), ((V)(12D)), ((V)(5.6)), ((V)(1.2)), ((V)("#2f5ba8")), Lit(ref _sh[146], _ln[146], ((V)(18D)), ((V)("cer")))), Call(cyl_4986, V.Undef, ((V)((-30D))), ((V)(47.2)), ((V)(12D)), ((V)(3.6)), ((V)(5.4)), ((V)("#f6f4ee")), Lit(ref _sh[147], _ln[147], ((V)(18D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(2.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(5.4)), ((V)(0D)), ((V)(0.66)))))), Call(ball_4987, V.Undef, ((V)((-30D))), ((V)(52.4)), ((V)(12D)), ((V)(1D)), ((V)("#2f5ba8")), Lit(ref _sh[148], _ln[148], ((V)(3D)), ((V)(8D))))));
PushC(o_5067, ref _mc5078[394], Call(box_4985, V.Undef, ((V)(0D)), ((V)(Y1_5034)), ((V)(ZU_5033)), ((V)(WU_5031)), ((V)(2D)), ((V)(DU_5032)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[149], _ln[149], ((V)(0.3))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5078[396], Fn((V _arrowThis5104, int _argc5097, V sg_5103, V _a5100, V _a5101, V _a5102, V[] _rest5098) => {
MC[] _mc5105 = _mc;
return PushC(o_5067, ref _mc5105[395], Call(box_4985, V.Undef, ((V)((ToNum(sg_5103) * ((WU_5031 / 2D) - 2D)))), ((V)((Y1_5034 + 2D))), ((V)(ZU_5033)), ((V)(4D)), ((V)(HU_5035)), ((V)(DU_5032)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[150], _ln[150], ((V)(0.4))))));
}, 1, "", true));
BS_5071 = Call(slab_4988, V.Undef, ((V)(0D)), ((V)((Y1_5034 + 2D))), ((V)(((ZU_5033 - (DU_5032 / 2D)) + 1D))), ((V)((WU_5031 - 8D))), ((V)(HU_5035)), ((V)(2D)), ((V)("#f4ead2")), Call(W__4991, V.Undef, Lit(ref _sh[151], _ln[151], ((V)(0D)))));
PushC(o_5067, ref _mc5078[397], BS_5071);
TB_5072 = Call(box_4985, V.Undef, ((V)(0D)), ((V)(((Y1_5034 + 2D) + HU_5035))), ((V)(ZU_5033)), ((V)(WU_5031)), ((V)(4D)), ((V)(DU_5032)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[152], _ln[152], ((V)(0.3)))));
PushC(o_5067, ref _mc5078[398], TB_5072);
InvokeC(o_5067, "push", ref _mc5078[399], Call(box_4985, V.Undef, ((V)(0D)), ((V)(((Y1_5034 + 6D) + HU_5035))), ((V)((ZU_5033 + 0.8))), ((V)((WU_5031 + 6D))), ((V)(2.6)), ((V)((DU_5032 + 3.6))), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(0.6))))), Call(box_4985, V.Undef, ((V)(0D)), ((V)(((Y1_5034 + 8.6) + HU_5035))), ((V)((ZU_5033 + 1.2))), ((V)((WU_5031 + 10D))), ((V)(3D)), ((V)((DU_5032 + 6D))), Call(shade_10, V.Undef, PA_5025, ((V)(1.03))), Call(PL_4993, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(0.8))))));
InvokeC(BAYS_5039, "forEach", ref _mc5078[400], Fn((V _arrowThis5113, int _argc5106, V B_5112, V _a5109, V _a5110, V _a5111, V[] _rest5107) => {
IC[] _ic5114 = _ic;
return Call(on_5068, V.Undef, BS_5071, Arr(Call(box_4985, V.Undef, GetC(B_5112, "cx", ref _ic5114[405]), Add(GetC(B_5112, "b", ref _ic5114[406]), ((V)(1D))), ((V)(((ZU_5033 - (DU_5032 / 2D)) + 2.05))), ((V)((BW_5037 - 3D))), ((V)(((ToNum(GetC(B_5112, "t", ref _ic5114[407])) - ToNum(GetC(B_5112, "b", ref _ic5114[408]))) - 2.4))), ((V)(0.1)), ((V)("#fff1cc")), Call(em_4994, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(0.55)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 1, "", true));
SB_5073 = InvokeC(SH_5038, "map", ref _mc5078[402], Fn((V _arrowThis5122, int _argc5115, V y_5121, V _a5118, V _a5119, V _a5120, V[] _rest5116) => {
MC[] _mc5124 = _mc;
V Q_5123 = default;
Q_5123 = Call(box_4985, V.Undef, ((V)(0D)), y_5121, ((V)((ZU_5033 + 1D))), ((V)((WU_5031 - 8D))), ((V)(1.6)), ((V)((DU_5032 - 2D))), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(0.2)))));
PushC(o_5067, ref _mc5124[401], Q_5123);
return Q_5123;
return default;
}, 1, "", true));
BOT_5074 = GetIdx(o_5067, (ToNum(InvokeC(o_5067, "indexOf", ref _mc5078[403], BS_5071)) - 3D));
plate_5075 = Fn((V _arrowThis5136, int _argc5125, V x_5131, V y_5132, V z_5133, V r_5134, V[] _rest5126) => {
V P_5137 = default;
V par_5135 = default;
par_5135 = (_argc5125 > 4 ? _rest5126[0] : V.Undef);
P_5137 = Call(disc_4990, V.Undef, x_5131, Add(y_5132, r_5134), z_5133, r_5134, ((V)(0.7)), ((V)("#2f5ba8")), Lit(ref _sh[157], _ln[157], ((V)(20D)), ((V)("cer")), ((V)(1D))));
Call(on_5068, V.Undef, par_5135, Arr(P_5137));
Call(on_5068, V.Undef, P_5137, Arr(Call(disc_4990, V.Undef, x_5131, Add(y_5132, r_5134), Add(z_5133, ((V)(0.7))), ((V)((ToNum(r_5134) * 0.9))), ((V)(0.05)), ((V)("#f8f6f0")), Lit(ref _sh[158], _ln[158], ((V)(20D)), ((V)(1D)))), Call(disc_4990, V.Undef, x_5131, Add(y_5132, r_5134), Add(z_5133, ((V)(0.75))), ((V)((ToNum(r_5134) * 0.62))), ((V)(0.05)), ((V)("#7a9ad0")), Lit(ref _sh[159], _ln[159], ((V)(18D)), ((V)(1D)))), Call(disc_4990, V.Undef, x_5131, Add(y_5132, r_5134), Add(z_5133, ((V)(0.8))), ((V)((ToNum(r_5134) * 0.5))), ((V)(0.05)), ((V)("#f8f6f0")), Lit(ref _sh[160], _ln[160], ((V)(18D)), ((V)(1D)))), Call(disc_4990, V.Undef, x_5131, Add(y_5132, r_5134), Add(z_5133, ((V)(0.85))), ((V)((ToNum(r_5134) * 0.26))), ((V)(0.05)), ((V)("#2f5ba8")), Lit(ref _sh[161], _ln[161], ((V)(12D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 5, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5078[406], Fn((V _arrowThis5145, int _argc5138, V sg_5144, V _a5141, V _a5142, V _a5143, V[] _rest5139) => {
MC[] _mc5156 = _mc;
double bx_5146 = 0;
double yb_5147 = 0;
bx_5146 = (ToNum(sg_5144) * ((BW_5037 / 2D) + 0.75));
InvokeC(Arr(((V)((-14D))), ((V)(0D)), ((V)(14D))), "forEach", ref _mc5156[404], Fn((V _arrowThis5155, int _argc5148, V dx_5154, V _a5151, V _a5152, V _a5153, V[] _rest5149) => {
return Call(plate_5075, V.Undef, Add(((V)(bx_5146)), dx_5154), Add(GetI(SH_5038, 1), ((V)(1.6))), ((V)(((ZU_5033 - (DU_5032 / 2D)) + 2.4))), ((V)(6.4)), GetI(SB_5073, 1));
}, 1, "", true));
Call(on_5068, V.Undef, GetI(SB_5073, 1), Arr(Call(rod_4995, V.Undef, Arr(((V)(((bx_5146 - (BW_5037 / 2D)) + 0.4))), Add(GetI(SH_5038, 1), ((V)(4.4))), ((V)(((ZU_5033 - (DU_5032 / 2D)) + 4.6)))), Arr(((V)(((bx_5146 + (BW_5037 / 2D)) - 0.4))), Add(GetI(SH_5038, 1), ((V)(4.4))), ((V)(((ZU_5033 - (DU_5032 / 2D)) + 4.6)))), ((V)(0.35)), BR2_5028, Call(M__4992, V.Undef, Lit(ref _sh[162], _ln[162], ((V)(8D)), ((V)(1D)))))));
InvokeC(Arr(((V)((-13D))), ((V)(0D)), ((V)(13D))), "forEach", ref _mc5156[405], Fn((V _arrowThis5165, int _argc5157, V dx_5163, V i_5164, V _a5161, V _a5162, V[] _rest5158) => {
V x_5166 = default;
V yb_5167 = default;
x_5166 = Add(((V)(bx_5146)), dx_5163);
yb_5167 = Add(GetI(SH_5038, 0), ((V)(1.6)));
Call(on_5068, V.Undef, GetI(SB_5073, 0), Arr(Call(cyl_4986, V.Undef, x_5166, yb_5167, ((V)((ZU_5033 - 4D))), ((V)(5.2)), ((V)(1.3)), ((V)("#f6f4ee")), Lit(ref _sh[163], _ln[163], ((V)(18D)), ((V)("cer")))), Call(cyl_4986, V.Undef, x_5166, Add(yb_5167, ((V)(1.3))), ((V)((ZU_5033 - 4D))), ((V)(4.6)), ((V)(1.3)), ((V)("#f6f4ee")), Lit(ref _sh[164], _ln[164], ((V)(18D)), ((V)("cer")))), Call(cyl_4986, V.Undef, x_5166, Add(yb_5167, ((V)(2.6))), ((V)((ZU_5033 - 4D))), ((V)(4D)), ((V)(1.3)), ((V)("#f6f4ee")), Lit(ref _sh[165], _ln[165], ((V)(18D)), ((V)("cer"))))));
Call(on_5068, V.Undef, GetI(SB_5073, 0), Arr(Call(cyl_4986, V.Undef, x_5166, yb_5167, ((V)((ZU_5033 + 5D))), ((V)(4D)), ((V)(0.6)), ((V)("#f6f4ee")), Lit(ref _sh[166], _ln[166], ((V)(18D)), ((V)("cer")))), Call(cyl_4986, V.Undef, x_5166, Add(yb_5167, ((V)(0.6))), ((V)((ZU_5033 + 5D))), ((V)(2.6)), ((V)(4D)), ((V)((SEqN(i_5164, 1D) ? "#2f5ba8" : "#f6f4ee"))), Lit(ref _sh[167], _ln[167], ((V)(16D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(1.2)), ((V)(0D)), ((V)(0.9))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_4986, V.Undef, x_5166, Add(yb_5167, ((V)(4.4))), ((V)((ZU_5033 + 5D))), ((V)(2.4)), ((V)(0.2)), ((V)("#7a5030")), Lit(ref _sh[168], _ln[168], ((V)(14D)), ((V)(1D))))));
return default;
}, 2, "", true));
yb_5147 = (Y1_5034 + 2D);
Call(on_5068, V.Undef, BOT_5074, Arr(Call(cyl_4986, V.Undef, ((V)((bx_5146 - 12D))), ((V)(yb_5147)), ((V)((ZU_5033 - 3D))), ((V)(6.6)), ((V)(1D)), ((V)("#f6f4ee")), Lit(ref _sh[169], _ln[169], ((V)(20D)), ((V)("cer")))), Call(cyl_4986, V.Undef, ((V)((bx_5146 - 12D))), ((V)((yb_5147 + 1D))), ((V)((ZU_5033 - 3D))), ((V)(6.6)), ((V)(1D)), ((V)("#2f5ba8")), Lit(ref _sh[170], _ln[170], ((V)(20D)), ((V)("cer")))), Call(cyl_4986, V.Undef, ((V)((bx_5146 - 12D))), ((V)((yb_5147 + 2D))), ((V)((ZU_5033 - 3D))), ((V)(6.6)), ((V)(1D)), ((V)("#f6f4ee")), Lit(ref _sh[171], _ln[171], ((V)(20D)), ((V)("cer")))), Call(cyl_4986, V.Undef, ((V)((bx_5146 - 12D))), ((V)((yb_5147 + 3D))), ((V)((ZU_5033 - 3D))), ((V)(6.6)), ((V)(1D)), ((V)("#f6f4ee")), Lit(ref _sh[172], _ln[172], ((V)(20D)), ((V)("cer"))))));
if (LtN(sg_5144, 0D)) {
Call(on_5068, V.Undef, BOT_5074, Arr(Call(cyl_4986, V.Undef, ((V)((bx_5146 + 8D))), ((V)(yb_5147)), ((V)((ZU_5033 - 1D))), ((V)(6D)), ((V)(9D)), ((V)("#f6f4ee")), Lit(ref _sh[173], _ln[173], ((V)(20D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(1D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.5)))))), Call(ball_4987, V.Undef, ((V)((bx_5146 + 8D))), ((V)((yb_5147 + 9D))), ((V)((ZU_5033 - 1D))), ((V)(1.2)), ((V)("#2f5ba8")), Lit(ref _sh[174], _ln[174], ((V)(3D)), ((V)(8D))))));
} else {
Call(on_5068, V.Undef, BOT_5074, Arr(Call(cyl_4986, V.Undef, ((V)((bx_5146 + 8D))), ((V)(yb_5147)), ((V)((ZU_5033 - 1D))), ((V)(4.2)), ((V)(14D)), ((V)("#f6f4ee")), Lit(ref _sh[175], _ln[175], ((V)(18D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.8)))))), Call(cyl_4986, V.Undef, ((V)((bx_5146 + 8D))), ((V)((yb_5147 + 5D))), ((V)((ZU_5033 - 1D))), ((V)(4.25)), ((V)(2D)), ((V)("#2f5ba8")), Lit(ref _sh[176], _ln[176], ((V)(18D)), ((V)(1D))))));
}
return default;
}, 1, "", true));
ST_5076 = Call(box_4985, V.Undef, ((V)(0D)), ((V)((Y1_5034 + 2D))), ((V)((ZF_5036 - 0.4))), ((V)(3.4)), ((V)(HU_5035)), ((V)(1.2)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(0.2)))));
PushC(o_5067, ref _mc5078[407], ST_5076);
fr_5077 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5078[414], Fn((V _arrowThis5175, int _argc5168, V sg_5174, V _a5171, V _a5172, V _a5173, V[] _rest5169) => {
MC[] _mc5181 = _mc;
double x0_5176 = 0;
double x1_5177 = 0;
double cx_5178 = 0;
double w_5179 = 0;
double zf_5180 = 0;
x0_5176 = (GtN(sg_5174, 0D) ? 1.7 : (-((WU_5031 / 2D) - 4D)));
x1_5177 = (GtN(sg_5174, 0D) ? ((WU_5031 / 2D) - 4D) : (-1.7));
cx_5178 = ((x0_5176 + x1_5177) / 2D);
w_5179 = (x1_5177 - x0_5176);
zf_5180 = (ZF_5036 + 0.25);
InvokeC(fr_5077, "push", ref _mc5181[408], Call(box_4985, V.Undef, ((V)(cx_5178)), ((V)((Y1_5034 + 2D))), ((V)(zf_5180)), ((V)(w_5179)), ((V)(2.6)), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[178], _ln[178], ((V)(0.2))))), Call(box_4985, V.Undef, ((V)(cx_5178)), ((V)(((Y1_5034 + HU_5035) - 0.6))), ((V)(zf_5180)), ((V)(w_5179)), ((V)(2.6)), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[179], _ln[179], ((V)(0.2))))), Call(box_4985, V.Undef, ((V)((x0_5176 + 1.2))), ((V)((Y1_5034 + 4.6))), ((V)(zf_5180)), ((V)(2.4)), ((V)((HU_5035 - 5.2))), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[180], _ln[180], ((V)(0.2))))), Call(box_4985, V.Undef, ((V)((x1_5177 - 1.2))), ((V)((Y1_5034 + 4.6))), ((V)(zf_5180)), ((V)(2.4)), ((V)((HU_5035 - 5.2))), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[181], _ln[181], ((V)(0.2))))));
InvokeC(SH_5038, "forEach", ref _mc5181[410], Fn((V _arrowThis5189, int _argc5182, V y_5188, V _a5185, V _a5186, V _a5187, V[] _rest5183) => {
MC[] _mc5190 = _mc;
return PushC(fr_5077, ref _mc5190[409], Call(box_4985, V.Undef, ((V)(cx_5178)), ((V)((ToNum(y_5188) - 0.4))), ((V)(zf_5180)), ((V)((w_5179 - 4.8))), ((V)(2.4)), ((V)(0.6)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[182], _ln[182], ((V)(0.2))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((Y1_5034 + 4.6))), ((V)((ToNum(GetI(SH_5038, 0)) - 0.4)))), Arr(Add(GetI(SH_5038, 0), ((V)(2D))), ((V)((ToNum(GetI(SH_5038, 1)) - 0.4)))), Arr(Add(GetI(SH_5038, 1), ((V)(2D))), ((V)(((Y1_5034 + HU_5035) - 0.6))))), "forEach", ref _mc5181[412], Fn((V _arrowThis5202, int _argc5191, V _a5193, V _a5194, V _a5195, V _a5196, V[] _rest5192) => {
MC[] _mc5203 = _mc;
V a_5199 = default;
V b_5201 = default;
{ V _t5197 = ListOf(_a5193);
{ V _t5198 = GetIdx(_t5197, 0D);
a_5199 = _t5198; }
{ V _t5200 = GetIdx(_t5197, 1D);
b_5201 = _t5200; }
}
return PushC(fr_5077, ref _mc5203[411], Call(box_4985, V.Undef, ((V)(cx_5178)), a_5199, ((V)((zf_5180 + 0.1))), ((V)(1.4)), ((V)((ToNum(b_5201) - ToNum(a_5199)))), ((V)(0.4)), PA_5025, Call(PL_4993, V.Undef, Lit(ref _sh[183], _ln[183], ((V)(0.1))))));
}, 1, "", true));
PushC(fr_5077, ref _mc5181[413], Call(ball_4987, V.Undef, ((V)((GtN(sg_5174, 0D) ? (x0_5176 + 2.6) : (x1_5177 - 2.6)))), ((V)((Y1_5034 + (HU_5035 / 2D)))), ((V)((zf_5180 + 1.2))), ((V)(0.9)), BR2_5028, Call(M__4992, V.Undef, Lit(ref _sh[184], _ln[184], ((V)(3D)), ((V)(8D)), ((V)(1D))))));
return default;
}, 1, "", true));
Call(on_5068, V.Undef, ST_5076, fr_5077, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_5067;
return default;
}, 0, "build", true), Fn((V _arrowThis5211, int _argc5204, V c_5210, V _a5207, V _a5208, V _a5209, V[] _rest5205) => {
MC[] _mc5227 = _mc;
V f0_5212 = default;
JsStrBuf f_5213 = null;
f0_5212 = Call(face_4997, V.Undef, c_5210, ((V)(0D)), ((V)(1D)));
if (LtN(f0_5212, 0.08)) {
return NewObj(0).V;
}
f_5213 = new JsStrBuf("");
InvokeC(BAYS_5039, "forEach", ref _mc5227[415], Fn((V _arrowThis5222, int _argc5214, V B_5220, V i_5221, V _a5218, V _a5219, V[] _rest5215) => {
IC[] _ic5226 = _ic;
double x0_5223 = 0;
double x1_5224 = 0;
double z_5225 = 0;
x0_5223 = ((ToNum(GetC(B_5220, "cx", ref _ic5226[409])) - (BW_5037 / 2D)) + 0.6);
x1_5224 = (ToNum(Add(GetC(B_5220, "cx", ref _ic5226[410]), ((V)((BW_5037 / 2D))))) - 0.6);
z_5225 = ((ZU_5033 - (DU_5032 / 2D)) + 2.2);
f_5213.S("<path d=\"").V(Call(qd_4998, V.Undef, c_5210, Arr(Arr(((V)((x0_5223 + 4D))), ((V)((ToNum(GetC(B_5220, "t", ref _ic5226[411])) - 0.3))), ((V)((z_5225 + 1D)))), Arr(((V)((x1_5224 - 4D))), ((V)((ToNum(GetC(B_5220, "t", ref _ic5226[412])) - 0.3))), ((V)((z_5225 + 1D)))), Arr(((V)(x1_5224)), Add(GetC(B_5220, "b", ref _ic5226[413]), ((V)(0.4))), ((V)((ZF_5036 - 1D)))), Arr(((V)(x0_5223)), Add(GetC(B_5220, "b", ref _ic5226[414]), ((V)(0.4))), ((V)((ZF_5036 - 1D))))))).S("\" fill=\"url(#c54L)\" opacity=\"0.6\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.5;0.72;0.5")), ((V)(8D)), Call(n4_17, V.Undef, ((V)(((-ToNum(i_5221)) * 1.3)))), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>");
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5227[416], Fn((V _arrowThis5235, int _argc5228, V sg_5234, V _a5231, V _a5232, V _a5233, V[] _rest5229) => {
double x0_5236 = 0;
double x1_5237 = 0;
double z_5238 = 0;
double y0_5239 = 0;
double y1_5240 = 0;
double w_5241 = 0;
x0_5236 = (GtN(sg_5234, 0D) ? 1.7 : (-((WU_5031 / 2D) - 4D)));
x1_5237 = (GtN(sg_5234, 0D) ? ((WU_5031 / 2D) - 4D) : (-1.7));
z_5238 = (ZF_5036 + 0.3);
y0_5239 = (Y1_5034 + 2D);
y1_5240 = ((Y1_5034 + 2D) + HU_5035);
f_5213.S("<path d=\"").V(Call(qd_4998, V.Undef, c_5210, Arr(Arr(((V)(x0_5236)), ((V)(y1_5240)), ((V)(z_5238))), Arr(((V)(x1_5237)), ((V)(y1_5240)), ((V)(z_5238))), Arr(((V)(x1_5237)), ((V)(y0_5239)), ((V)(z_5238))), Arr(((V)(x0_5236)), ((V)(y0_5239)), ((V)(z_5238)))))).S("\" fill=\"#e6f4f6\" opacity=\"").V(Call(n4_17, V.Undef, ((V)((0.08 * ToNum(f0_5212)))))).S("\"/>");
w_5241 = (x1_5237 - x0_5236);
f_5213.S("<path d=\"").V(Call(qd_4998, V.Undef, c_5210, Arr(Arr(((V)((x0_5236 + (w_5241 * 0.12)))), ((V)(y1_5240)), ((V)(z_5238))), Arr(((V)((x0_5236 + (w_5241 * 0.3)))), ((V)(y1_5240)), ((V)(z_5238))), Arr(((V)((x0_5236 + (w_5241 * 0.08)))), ((V)(y0_5239)), ((V)(z_5238))), Arr(((V)(((x0_5236 - (w_5241 * 0.02)) + 0.2))), ((V)(y0_5239)), ((V)(z_5238)))))).S("\" fill=\"#ffffff\" opacity=\"").V(Call(n4_17, V.Undef, ((V)((0.12 * ToNum(f0_5212)))))).S("\"/><path d=\"").V(Call(qd_4998, V.Undef, c_5210, Arr(Arr(((V)((x0_5236 + (w_5241 * 0.42)))), ((V)(y1_5240)), ((V)(z_5238))), Arr(((V)((x0_5236 + (w_5241 * 0.47)))), ((V)(y1_5240)), ((V)(z_5238))), Arr(((V)((x0_5236 + (w_5241 * 0.3)))), ((V)(y0_5239)), ((V)(z_5238))), Arr(((V)((x0_5236 + (w_5241 * 0.25)))), ((V)(y0_5239)), ((V)(z_5238)))))).S("\" fill=\"#ffffff\" opacity=\"").V(Call(n4_17, V.Undef, ((V)((0.08 * ToNum(f0_5212)))))).S("\"/>");
return default;
}, 1, "", true));
return Lit(ref _sh[185], _ln[185], ((V)("<linearGradient id=\"c54L\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff2c8\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff2c8\" stop-opacity=\"0\"/></linearGradient>")), ((V)(f_5213.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic1450[415]);
}
{
V K2_5242 = default;
V box_5243 = default;
V cyl_5244 = default;
V ball_5245 = default;
V slab_5246 = default;
V slabX_5247 = default;
V disc_5248 = default;
V W__5249 = default;
V M__5250 = default;
V PL_5251 = default;
V em_5252 = default;
V rod_5253 = default;
V frame_5254 = default;
V glue_5255 = default;
V R0w_5256 = default;
V face_5257 = default;
V qd_5258 = default;
V FP_5259 = default;
V vY_5260 = default;
V KT_5261 = default;
V carousel_5262 = default;
V DEF74_5263 = default;
K2_5242 = GetC(X_9, "K", ref _ic1450[416]);
{ V _t5264 = K2_5242;
if (_t5264.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5264));
{ V _t5265 = Get(_t5264, "box");
box_5243 = _t5265; }
{ V _t5266 = Get(_t5264, "cyl");
cyl_5244 = _t5266; }
{ V _t5267 = Get(_t5264, "ball");
ball_5245 = _t5267; }
{ V _t5268 = Get(_t5264, "slab");
slab_5246 = _t5268; }
{ V _t5269 = Get(_t5264, "slabX");
slabX_5247 = _t5269; }
{ V _t5270 = Get(_t5264, "disc");
disc_5248 = _t5270; } }
{ V _t5271 = GetC(RD_8, "H16", ref _ic1450[417]);
if (_t5271.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5271));
{ V _t5272 = Get(_t5271, "W_");
W__5249 = _t5272; }
{ V _t5273 = Get(_t5271, "M_");
M__5250 = _t5273; }
{ V _t5274 = Get(_t5271, "PL");
PL_5251 = _t5274; }
{ V _t5275 = Get(_t5271, "em");
em_5252 = _t5275; }
{ V _t5276 = Get(_t5271, "rod");
rod_5253 = _t5276; }
{ V _t5277 = Get(_t5271, "frame");
frame_5254 = _t5277; } }
{ V _t5278 = GetC(RD_8, "H22", ref _ic1450[418]);
if (_t5278.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5278));
{ V _t5279 = Get(_t5278, "glue");
glue_5255 = _t5279; }
{ V _t5280 = Get(_t5278, "R0");
R0w_5256 = _t5280; } }
{ V _t5281 = GetC(RD_8, "H23", ref _ic1450[419]);
if (_t5281.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5281));
{ V _t5282 = Get(_t5281, "face");
face_5257 = _t5282; }
{ V _t5283 = Get(_t5281, "qd");
qd_5258 = _t5283; } }
FP_5259 = FnTup((V _arrowThis5292, int _argc5284, V c_5290, V P_5291, V _a5288, V _a5289, V[] _rest5285) => {
MC[] _mc5294 = _mc;
V q_5293 = default;
q_5293 = InvokeC(c_5290, "p", ref _mc5294[417], GetI(P_5291, 0), GetI(P_5291, 1), GetI(P_5291, 2));
return new Tup(GetI(q_5293, 0), GetI(q_5293, 1));
return default;
}, 2, "", true);
vY_5260 = FnTup((V _arrowThis5302, int _argc5295, V c_5301, V _a5298, V _a5299, V _a5300, V[] _rest5296) => {
MC[] _mc5305 = _mc;
V a_5303 = default;
V b_5304 = default;
a_5303 = InvokeC(c_5301, "p", ref _mc5305[418], ((V)(0D)), ((V)(0D)), ((V)(0D)));
b_5304 = InvokeC(c_5301, "p", ref _mc5305[419], ((V)(0D)), ((V)(1D)), ((V)(0D)));
return new Tup(((V)((ToNum(GetI(b_5304, 0)) - ToNum(GetI(a_5303, 0))))), ((V)((ToNum(GetI(b_5304, 1)) - ToNum(GetI(a_5303, 1))))));
return default;
}, 1, "", true);
KT_5261 = Fn((V _arrowThis5313, int _argc5306, V n_5312, V _a5309, V _a5310, V _a5311, V[] _rest5307) => {
MC[] _mc5322 = _mc;
return ((V)(JsStrBuf.Begin().S(" keyTimes=\"").V(InvokeC(Call(rep_18, V.Undef, Add(n_5312, ((V)(1D))), Fn((V _arrowThis5321, int _argc5314, V i_5320, V _a5317, V _a5318, V _a5319, V[] _rest5315) => {
return Call(n4_17, V.Undef, ((V)((ToNum(i_5320) / ToNum(n_5312)))));
}, 1, "", true)), "join", ref _mc5322[420], ((V)(";")))).S("\"").End()));
}, 1, "", true);
carousel_5262 = Fn((V _arrowThis5336, int _argc5323, V c_5329, V cx_5330, V y0_5331, V cz_5332, V[] _rest5324) => {
MC[] _mc5405 = _mc;
IC[] _ic5354 = _ic;
double NK_5337 = 0;
V k_5338 = default;
Tup vy_5339 = default;
Tup C0_5340 = default;
V back_5341 = default;
V front_5342 = default;
JsStrBuf @base_5343 = null;
V tier_5344 = default;
V t1_5345 = default;
V t2_5346 = default;
Tup pa_5347 = default;
Tup pb_5348 = default;
V post_5349 = default;
V b1_5350 = default;
V bs_5351 = default;
V base1_5352 = default;
V base2_5353 = default;
V T_5333 = default;
V ph_5334 = default;
V cols_5335 = default;
T_5333 = (_argc5323 > 4 ? _rest5324[0] : V.Undef);
ph_5334 = (_argc5323 > 5 ? _rest5324[1] : V.Undef);
cols_5335 = (_argc5323 > 6 ? _rest5324[2] : V.Undef);
NK_5337 = 24D;
k_5338 = GetC(c_5329, "k", ref _ic5354[420]);
vy_5339 = CallT(vY_5260, V.Undef, c_5329);
C0_5340 = CallT(FP_5259, V.Undef, c_5329, Arr(cx_5330, y0_5331, cz_5332));
back_5341 = ((V)(""));
front_5342 = ((V)(""));
@base_5343 = new JsStrBuf("");
tier_5344 = FnTup((V _arrowThis5367, int _argc5355, V y_5361, V r_5362, V n_5363, V jr_5364, V[] _rest5356) => {
MC[] _mc5387 = _mc;
JsStrBuf b_5368 = null;
JsStrBuf f_5369 = null;
Tup ctr_5370 = default;
double ry_5371 = 0;
V jh_5365 = default;
V ti_5366 = default;
jh_5365 = (_argc5355 > 4 ? _rest5356[0] : V.Undef);
ti_5366 = (_argc5355 > 5 ? _rest5356[1] : V.Undef);
b_5368 = JsStrBuf.Local("");
f_5369 = JsStrBuf.Local("");
ctr_5370 = CallT(FP_5259, V.Undef, c_5329, Arr(cx_5330, y_5361, cz_5332));
ry_5371 = System.Math.Abs((ToNum(CallT(FP_5259, V.Undef, c_5329, Arr(cx_5330, y_5361, Add(cz_5332, r_5362))).Get(1)) - ToNum(ctr_5370.Get(1))));
@base_5343.S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ctr_5370.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(ctr_5370.Get(1), ((V)((0.5 * ToNum(k_5338))))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(r_5362, ((V)(1.6)))) * ToNum(k_5338)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((((ry_5371 * ToNum(Add(r_5362, ((V)(1.6))))) / ToNum(r_5362)) + (0.5 * ToNum(k_5338))))))).S("\" fill=\"#6a4a14\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, ctr_5370.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, ctr_5370.Get(1))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(r_5362, ((V)(1.6)))) * ToNum(k_5338)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(((ry_5371 * ToNum(Add(r_5362, ((V)(1.6))))) / ToNum(r_5362)))))).S("\" fill=\"url(#k74b)\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, ctr_5370.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, ctr_5370.Get(1))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(r_5362, ((V)(1.2)))) * ToNum(k_5338)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(((ry_5371 * ToNum(Add(r_5362, ((V)(1.2))))) / ToNum(r_5362)))))).S("\" fill=\"none\" stroke=\"#fff2c0\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_5338)))))).S("\" opacity=\"0.7\"/>");
{
double i_5372 = 0;
i_5372 = 0D;
while (true) {
if (!(Lt(((V)(i_5372)), n_5363))) break;
V pos_5374 = default;
V fr_5375 = default;
V col_5376 = default;
double hh_5377 = 0;
double rx_5378 = 0;
double ry2_5379 = 0;
V J_5380 = default;
V mv_5381 = default;
V op_5382 = default;
pos_5374 = Arr();
fr_5375 = Arr();
{
double j_5383 = 0;
j_5383 = 0D;
while (true) {
if (!((j_5383 <= NK_5337))) break;
V a_5385 = default;
Tup q_5386 = default;
a_5385 = Add(ph_5334, ((V)(((2D * PI_11) * ((i_5372 / ToNum(n_5363)) + (j_5383 / NK_5337))))));
q_5386 = CallT(FP_5259, V.Undef, c_5329, Arr(Add(cx_5330, ((V)((FdLibm.Sin(ToNum(a_5385)) * ToNum(r_5362))))), y_5361, Add(cz_5332, ((V)((FdLibm.Cos(ToNum(a_5385)) * ToNum(r_5362)))))));
PushC(pos_5374, ref _mc5387[421], ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, q_5386.Get(0))).S(" ").V(Call(f1_16, V.Undef, q_5386.Get(1))).End())));
PushC(fr_5375, ref _mc5387[422], ((V)((Gt(q_5386.Get(1), ctr_5370.Get(1)) ? 1D : 0D))));
j_5383++;
}
}
col_5376 = GetIdx(cols_5335, ((i_5372 + (ToNum(ti_5366) * 3D)) % ToNum(GetLen(cols_5335))));
hh_5377 = (ToNum(jh_5365) * Hypot(ToNum(vy_5339.Get(0)), ToNum(vy_5339.Get(1))));
rx_5378 = (ToNum(jr_5364) * ToNum(k_5338));
ry2_5379 = Max(0.3, ((ry_5371 * ToNum(jr_5364)) / ToNum(r_5362)));
J_5380 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((-rx_5378))))).S(" 0V").V(Call(f1_16, V.Undef, ((V)((-hh_5377))))).S("H").V(Call(f1_16, V.Undef, ((V)(rx_5378)))).S("V0A").V(Call(f1_16, V.Undef, ((V)(rx_5378)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry2_5379)))).S(" 0 0 1 ").V(Call(f1_16, V.Undef, ((V)((-rx_5378))))).S(" 0Z\" fill=\"").V(col_5376).S("\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((-rx_5378))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-hh_5377) * 0.82))))).S("V").V(Call(f1_16, V.Undef, ((V)((-hh_5377))))).S("H").V(Call(f1_16, V.Undef, ((V)(rx_5378)))).S("V").V(Call(f1_16, V.Undef, ((V)(((-hh_5377) * 0.82))))).S("Z\" fill=\"#f4f4ee\" opacity=\"0.5\"/>").S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)((-rx_5378))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)(((-hh_5377) * 0.6))))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((2D * rx_5378))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((hh_5377 * 0.28))))).S("\" fill=\"#f6efdc\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-rx_5378) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-hh_5377) * 0.47))))).S("h").V(Call(f1_16, V.Undef, ((V)((rx_5378 * 1.2))))).S("\" stroke=\"#5a4020\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.18 * ToNum(k_5338)))))).S("\"/>").S("<ellipse cy=\"").V(Call(f1_16, V.Undef, ((V)((-hh_5377))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((rx_5378 * 1.05))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ry2_5379 * 1.05))))).S("\" fill=\"url(#k74b)\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)(((-rx_5378) * 1.05))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)(((-hh_5377) - (0.9 * ToNum(k_5338))))))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((rx_5378 * 2.1))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_5338)))))).S("\" fill=\"url(#k74v)\"/><ellipse cy=\"").V(Call(f1_16, V.Undef, ((V)(((-hh_5377) - (0.9 * ToNum(k_5338))))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((rx_5378 * 1.05))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ry2_5379 * 1.05))))).S("\" fill=\"#e8c46a\"/>").S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-rx_5378) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-hh_5377) * 0.1))))).S("V").V(Call(f1_16, V.Undef, ((V)(((-hh_5377) * 0.78))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_5338)))))).S("\" opacity=\"0.55\"/>").End()));
mv_5381 = ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"").V(InvokeC(pos_5374, "join", ref _mc5387[423], ((V)(";")))).S("\" dur=\"").V(T_5333).S("s\"").V(Call(KT_5261, V.Undef, ((V)(NK_5337)))).S(" repeatCount=\"indefinite\"/>").End()));
op_5382 = Fn((V _arrowThis5395, int _argc5388, V v_5394, V _a5391, V _a5392, V _a5393, V[] _rest5389) => {
MC[] _mc5404 = _mc;
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"opacity\" values=\"").V(InvokeC(InvokeC(fr_5375, "map", ref _mc5404[424], Fn((V _arrowThis5403, int _argc5396, V x_5402, V _a5399, V _a5400, V _a5401, V[] _rest5397) => {
return ((V)((SEq(x_5402, v_5394) ? 1D : 0D)));
}, 1, "", true)), "join", ref _mc5404[425], ((V)(";")))).S("\" dur=\"").V(T_5333).S("s\"").V(Call(KT_5261, V.Undef, ((V)(NK_5337)))).S(" calcMode=\"discrete\" repeatCount=\"indefinite\"/>").End()));
}, 1, "", true);
b_5368.S("<g opacity=\"").N((Truthy(GetI(fr_5375, 0)) ? 0D : 1D)).S("\">").V(Call(op_5382, V.Undef, ((V)(0D)))).S("<g>").V(mv_5381).V(J_5380).S("</g></g>");
f_5369.S("<g opacity=\"").V(GetI(fr_5375, 0)).S("\">").V(Call(op_5382, V.Undef, ((V)(1D)))).S("<g>").V(mv_5381).V(J_5380).S("</g></g>");
i_5372++;
}
}
return new Tup(((V)(b_5368.Str)), ((V)(f_5369.Str)));
return default;
}, 6, "", true);
t1_5345 = Call(tier_5344, V.Undef, Add(y0_5331, ((V)(0.6))), ((V)(7.4)), ((V)(8D)), ((V)(1.5)), ((V)(4.4)), ((V)(0D)));
t2_5346 = Call(tier_5344, V.Undef, Add(y0_5331, ((V)(8.6))), ((V)(5.4)), ((V)(6D)), ((V)(1.3)), ((V)(3.8)), ((V)(1D)));
pa_5347 = CallT(FP_5259, V.Undef, c_5329, Arr(cx_5330, y0_5331, cz_5332));
pb_5348 = CallT(FP_5259, V.Undef, c_5329, Arr(cx_5330, Add(y0_5331, ((V)(15D))), cz_5332));
post_5349 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, pa_5347.Get(0))).S(" ").V(Call(f1_16, V.Undef, pa_5347.Get(1))).S("L").V(Call(f1_16, V.Undef, pb_5348.Get(0))).S(" ").V(Call(f1_16, V.Undef, pb_5348.Get(1))).S("\" stroke=\"#8a6420\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(k_5338)))))).S("\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(pa_5347.Get(0)) - (0.3 * ToNum(k_5338))))))).S(" ").V(Call(f1_16, V.Undef, pa_5347.Get(1))).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(pb_5348.Get(0)) - (0.3 * ToNum(k_5338))))))).S(" ").V(Call(f1_16, V.Undef, pb_5348.Get(1))).S("\" stroke=\"#fff0b8\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_5338)))))).S("\"/><circle cx=\"").V(Call(f1_16, V.Undef, pb_5348.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, pb_5348.Get(1))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(k_5338)))))).S("\" fill=\"url(#k74b)\"/>").End()));
b1_5350 = GetLen(InvokeC(((V)(@base_5343.Str)), "split", ref _mc5405[426], ((V)("<ellipse"))));
_ = b1_5350;
bs_5351 = (InvokeC(((V)(@base_5343.Str)), "match", ref _mc5405[427], NewRegExp(RX0, "<ellipse[^>]*\\/>", "g")) is var _t5406 && Truthy(_t5406) ? _t5406 : Arr());
base1_5352 = InvokeC(InvokeC(bs_5351, "slice", ref _mc5405[428], ((V)(0D)), ((V)(3D))), "join", ref _mc5405[429], ((V)("")));
base2_5353 = InvokeC(InvokeC(bs_5351, "slice", ref _mc5405[430], ((V)(3D))), "join", ref _mc5405[431], ((V)("")));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, C0_5340.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(C0_5340.Get(1), ((V)((1D * ToNum(k_5338))))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((10D * ToNum(k_5338)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((3D * ToNum(k_5338)))))).S("\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#k74f)\"/>").V(base1_5352).V(GetI(t1_5345, 0)).V(InvokeC(post_5349, "replace", ref _mc5405[432], NewRegExp(RX1, "<circle[^>]*\\/>", ""), ((V)("")))).V(GetI(t1_5345, 1)).V(base2_5353).V(GetI(t2_5346, 0)).V(GetI(InvokeC(post_5349, "match", ref _mc5405[433], NewRegExp(RX1, "<circle[^>]*\\/>", "")), 0)).V(GetI(t2_5346, 1)).End()));
return default;
}, 7, "", true);
DEF74_5263 = ((V)("<linearGradient id=\"k74b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.45\" stop-color=\"#d8a848\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient><linearGradient id=\"k74v\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a6420\"/><stop offset=\"0.4\" stop-color=\"#f6dc96\"/><stop offset=\"1\" stop-color=\"#9a7228\"/></linearGradient><filter id=\"k74f\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1\"/></filter>"));
SetC(N_70, "butler27", Fn((V _arrowThis5414, int _argc5407, V S_5413, V _a5410, V _a5411, V _a5412, V[] _rest5408) => {
V GR_5415 = default;
V GL_5416 = default;
V BR2_5417 = default;
V WAL_5418 = default;
V MB_5419 = default;
double W_5420 = 0;
double Dp_5421 = 0;
double WU_5422 = 0;
double DU_5423 = 0;
double ZU_5424 = 0;
double Y1_5425 = 0;
double HU_5426 = 0;
double ZF_5427 = 0;
V SH_5428 = default;
GR_5415 = ((V)("#2f4a3c"));
GL_5416 = Call(shade_10, V.Undef, GR_5415, ((V)(1.12)));
BR2_5417 = ((V)("#c99a3e"));
WAL_5418 = ((V)("#5a3820"));
MB_5419 = ((V)("#f2efe9"));
W_5420 = 100D;
Dp_5421 = 40D;
WU_5422 = 98D;
DU_5423 = 22D;
ZU_5424 = ((((-Dp_5421) / 2D) + (DU_5423 / 2D)) + 1D);
Y1_5425 = 46D;
HU_5426 = 84D;
ZF_5427 = (ZU_5424 + (DU_5423 / 2D));
SH_5428 = Arr(((V)(70D)), ((V)(94D)));
return Lit(ref _sh[237], _ln[237], ((V)(104D)), ((V)(46D)), Fn((V _arrowThis5435, int _argc5429, V _a5431, V _a5432, V _a5433, V _a5434, V[] _rest5430) => {
MC[] _mc5449 = _mc;
V o_5436 = default;
V on_5437 = default;
V R_5438 = default;
V LC_5439 = default;
V CT_5440 = default;
V vein_5441 = default;
V BS_5442 = default;
V TB_5443 = default;
V SB_5444 = default;
V BOT_5445 = default;
V can_5446 = default;
double yb_5447 = 0;
V RL_5448 = default;
o_5436 = Arr();
on_5437 = Call(glue_5255, V.Undef, o_5436);
R_5438 = Call(R0w_5256, V.Undef, ((V)("but27")));
PushC(o_5436, ref _mc5449[434], Call(box_5243, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_5420 - 6D))), ((V)(4D)), ((V)((Dp_5421 - 6D))), ((V)("#1e2a22")), Call(PL_5251, V.Undef, Lit(ref _sh[187], _ln[187], ((V)(0.4))))));
LC_5439 = Call(box_5243, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(W_5420)), ((V)(39D)), ((V)(Dp_5421)), GR_5415, Call(PL_5251, V.Undef, Lit(ref _sh[188], _ln[188], ((V)(0.6)), ((V)(1D)))));
PushC(o_5436, ref _mc5449[435], LC_5439);
Call(on_5437, V.Undef, LC_5439, Arr(Call(slabX_5247, V.Undef, ((V)(0D)), ((V)(4.6)), ((V)(((Dp_5421 / 2D) + 0.05))), ((V)((W_5420 - 2D))), ((V)(0.6)), ((V)(0.1)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[189], _ln[189], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(Arr(((V)((-33D))), ((V)(33D))), "forEach", ref _mc5449[436], Fn((V _arrowThis5457, int _argc5450, V x_5456, V _a5453, V _a5454, V _a5455, V[] _rest5451) => {
V DR_5458 = default;
DR_5458 = CallT(on_5437, V.Undef, LC_5439, Arr(Call(box_5243, V.Undef, x_5456, ((V)(7D)), ((V)(((Dp_5421 / 2D) + 0.45))), ((V)(32D)), ((V)(34D)), ((V)(0.8)), GR_5415, Call(PL_5251, V.Undef, Lit(ref _sh[190], _ln[190], ((V)(0.5)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5437, V.Undef, DR_5458, Arr(Call(box_5243, V.Undef, x_5456, ((V)(7D)), ((V)(((Dp_5421 / 2D) + 1.15))), ((V)(32D)), ((V)(3D)), ((V)(0.6)), GL_5416, Call(PL_5251, V.Undef, Lit(ref _sh[191], _ln[191], ((V)(0.3))))), Call(box_5243, V.Undef, x_5456, ((V)(38D)), ((V)(((Dp_5421 / 2D) + 1.15))), ((V)(32D)), ((V)(3D)), ((V)(0.6)), GL_5416, Call(PL_5251, V.Undef, Lit(ref _sh[192], _ln[192], ((V)(0.3))))), Call(box_5243, V.Undef, ((V)((ToNum(x_5456) - 14.5))), ((V)(10D)), ((V)(((Dp_5421 / 2D) + 1.15))), ((V)(3D)), ((V)(28D)), ((V)(0.6)), GL_5416, Call(PL_5251, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(0.3))))), Call(box_5243, V.Undef, Add(x_5456, ((V)(14.5))), ((V)(10D)), ((V)(((Dp_5421 / 2D) + 1.15))), ((V)(3D)), ((V)(28D)), ((V)(0.6)), GL_5416, Call(PL_5251, V.Undef, Lit(ref _sh[194], _ln[194], ((V)(0.3))))), Call(box_5243, V.Undef, x_5456, ((V)(10D)), ((V)(((Dp_5421 / 2D) + 0.95))), ((V)(26D)), ((V)(28D)), ((V)(0.1)), Call(shade_10, V.Undef, GR_5415, ((V)(0.9))), Lit(ref _sh[195], _ln[195], ((V)(0D)), ((V)(1D)))), Call(box_5243, V.Undef, Add(x_5456, ((V)((LtN(x_5456, 0D) ? 11D : (-11D))))), ((V)(30D)), ((V)(((Dp_5421 / 2D) + 1.75))), ((V)(1D)), ((V)(6D)), ((V)(0.8)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[196], _ln[196], ((V)(0.3)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(8D)), ((V)(19.6)), ((V)(31.2))), "forEach", ref _mc5449[438], Fn((V _arrowThis5467, int _argc5459, V y_5465, V j_5466, V _a5463, V _a5464, V[] _rest5460) => {
MC[] _mc5477 = _mc;
return InvokeC(Arr(((V)((-8.4))), ((V)(8.4))), "forEach", ref _mc5477[437], Fn((V _arrowThis5475, int _argc5468, V x_5474, V _a5471, V _a5472, V _a5473, V[] _rest5469) => {
V DW_5476 = default;
DW_5476 = CallT(on_5437, V.Undef, LC_5439, Arr(Call(box_5243, V.Undef, x_5474, y_5465, ((V)(((Dp_5421 / 2D) + 0.45))), ((V)(16D)), ((V)(10.6)), ((V)(0.8)), GR_5415, Call(PL_5251, V.Undef, Lit(ref _sh[197], _ln[197], ((V)(0.5)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5437, V.Undef, DW_5476, Arr(Call(box_5243, V.Undef, x_5474, Add(y_5465, ((V)(6.4))), ((V)(((Dp_5421 / 2D) + 0.95))), ((V)(6D)), ((V)(2.6)), ((V)(0.2)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[198], _ln[198], ((V)(0.2)), ((V)(1D))))), Call(box_5243, V.Undef, x_5474, Add(y_5465, ((V)(6.8))), ((V)(((Dp_5421 / 2D) + 1.2))), ((V)(4.6)), ((V)(1.8)), ((V)(0.05)), ((V)("#f6efdc")), Lit(ref _sh[199], _ln[199], ((V)(0D)), ((V)(1D)))), Call(slabX_5247, V.Undef, x_5474, Add(y_5465, ((V)(2.6))), ((V)(((Dp_5421 / 2D) + 1.4))), ((V)(6D)), ((V)(1.4)), ((V)(1D)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[200], _ln[200], ((V)(0.5)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
}, 2, "", true));
CT_5440 = Call(box_5243, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)((W_5420 + 4D))), ((V)(3D)), ((V)((Dp_5421 + 2D))), MB_5419, Lit(ref _sh[201], _ln[201], ((V)(0.8)), ((V)("cer")), ((V)(1D))));
PushC(o_5436, ref _mc5449[439], CT_5440);
vein_5441 = Arr();
InvokeC(Arr(Arr(((V)((-40D))), ((V)(3D)), ((V)(0.5)), ((V)(22D))), Arr(((V)((-6D))), ((V)((-8D))), ((V)((-0.3))), ((V)(30D))), Arr(((V)(20D)), ((V)(8D)), ((V)(0.7)), ((V)(18D))), Arr(((V)(36D)), ((V)((-4D))), ((V)((-0.6))), ((V)(20D)))), "forEach", ref _mc5449[441], Fn((V _arrowThis5493, int _argc5478, V _a5480, V _a5481, V _a5482, V _a5483, V[] _rest5479) => {
MC[] _mc5494 = _mc;
V x_5486 = default;
V z_5488 = default;
V yaw_5490 = default;
V L_5492 = default;
{ V _t5484 = ListOf(_a5480);
{ V _t5485 = GetIdx(_t5484, 0D);
x_5486 = _t5485; }
{ V _t5487 = GetIdx(_t5484, 1D);
z_5488 = _t5487; }
{ V _t5489 = GetIdx(_t5484, 2D);
yaw_5490 = _t5489; }
{ V _t5491 = GetIdx(_t5484, 3D);
L_5492 = _t5491; }
}
return InvokeC(vein_5441, "push", ref _mc5494[440], Call(box_5243, V.Undef, x_5486, ((V)(46.02)), z_5488, L_5492, ((V)(0.04)), ((V)(0.35)), ((V)("#b8b0a4")), Lit(ref _sh[202], _ln[202], ((V)(0D)), yaw_5490, ((V)(1D)))), Call(box_5243, V.Undef, Add(x_5486, ((V)(4D))), ((V)(46.03)), Add(z_5488, ((V)(1.2))), ((V)((ToNum(L_5492) * 0.5))), ((V)(0.04)), ((V)(0.2)), ((V)("#c8a868")), Lit(ref _sh[203], _ln[203], ((V)(0D)), Add(yaw_5490, ((V)(0.3))), ((V)(1D)))));
}, 1, "", true));
Call(on_5437, V.Undef, CT_5440, InvokeC(vein_5441, "concat", ref _mc5449[442], Arr(Call(slabX_5247, V.Undef, ((V)(0D)), ((V)(44.2)), ((V)(((Dp_5421 / 2D) + 1.05))), ((V)((W_5420 + 2D))), ((V)(0.2)), ((V)(0.05)), ((V)("#c8c2b8")), Lit(ref _sh[204], _ln[204], ((V)(0D)), ((V)(1D)))))));
PushC(o_5436, ref _mc5449[443], Call(box_5243, V.Undef, ((V)(0D)), ((V)(Y1_5425)), ((V)(ZU_5424)), ((V)(WU_5422)), ((V)(2D)), ((V)(DU_5423)), GR_5415, Call(PL_5251, V.Undef, Lit(ref _sh[205], _ln[205], ((V)(0.3))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5449[445], Fn((V _arrowThis5502, int _argc5495, V sg_5501, V _a5498, V _a5499, V _a5500, V[] _rest5496) => {
MC[] _mc5503 = _mc;
return PushC(o_5436, ref _mc5503[444], Call(box_5243, V.Undef, ((V)((ToNum(sg_5501) * ((WU_5422 / 2D) - 2D)))), ((V)((Y1_5425 + 2D))), ((V)(ZU_5424)), ((V)(4D)), ((V)(HU_5426)), ((V)(DU_5423)), GR_5415, Call(PL_5251, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(0.4)), ((V)(1D))))));
}, 1, "", true));
BS_5442 = Call(slab_5246, V.Undef, ((V)(0D)), ((V)((Y1_5425 + 2D))), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 1D))), ((V)((WU_5422 - 8D))), ((V)(HU_5426)), ((V)(2D)), ((V)("#24382e")), Call(PL_5251, V.Undef, Lit(ref _sh[207], _ln[207], ((V)(0D)))));
PushC(o_5436, ref _mc5449[446], BS_5442);
Call(on_5437, V.Undef, BS_5442, Arr(Call(slabX_5247, V.Undef, ((V)(0D)), ((V)((Y1_5425 + 9D))), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 2.05))), ((V)((WU_5422 - 10D))), ((V)(0.5)), ((V)(0.1)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[208], _ln[208], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
TB_5443 = Call(box_5243, V.Undef, ((V)(0D)), ((V)(((Y1_5425 + 2D) + HU_5426))), ((V)(ZU_5424)), ((V)(WU_5422)), ((V)(4D)), ((V)(DU_5423)), GR_5415, Call(PL_5251, V.Undef, Lit(ref _sh[209], _ln[209], ((V)(0.3)))));
PushC(o_5436, ref _mc5449[447], TB_5443);
InvokeC(o_5436, "push", ref _mc5449[448], Call(box_5243, V.Undef, ((V)(0D)), ((V)(((Y1_5425 + 6D) + HU_5426))), ((V)((ZU_5424 + 0.8))), ((V)((WU_5422 + 6D))), ((V)(2.6)), ((V)((DU_5423 + 3.6))), GR_5415, Call(PL_5251, V.Undef, Lit(ref _sh[210], _ln[210], ((V)(0.6)), ((V)(1D))))), Call(box_5243, V.Undef, ((V)(0D)), ((V)(((Y1_5425 + 8.6) + HU_5426))), ((V)((ZU_5424 + 1.2))), ((V)((WU_5422 + 10D))), ((V)(3D)), ((V)((DU_5423 + 6D))), GL_5416, Call(PL_5251, V.Undef, Lit(ref _sh[211], _ln[211], ((V)(0.8)), ((V)(1D))))));
Call(on_5437, V.Undef, TB_5443, Arr(Call(slabX_5247, V.Undef, ((V)(0D)), ((V)(((Y1_5425 + 5.4) + HU_5426))), ((V)(((ZU_5424 + (DU_5423 / 2D)) + 0.05))), ((V)(WU_5422)), ((V)(0.5)), ((V)(0.1)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[212], _ln[212], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
SB_5444 = InvokeC(SH_5428, "map", ref _mc5449[450], Fn((V _arrowThis5511, int _argc5504, V y_5510, V _a5507, V _a5508, V _a5509, V[] _rest5505) => {
MC[] _mc5513 = _mc;
V Q_5512 = default;
Q_5512 = Call(box_5243, V.Undef, ((V)(0D)), y_5510, ((V)((ZU_5424 + 1D))), ((V)((WU_5422 - 8D))), ((V)(2.2)), ((V)((DU_5423 - 2D))), WAL_5418, Call(W__5249, V.Undef, Lit(ref _sh[213], _ln[213], ((V)(0.3)))));
PushC(o_5436, ref _mc5513[449], Q_5512);
Call(on_5437, V.Undef, Q_5512, Arr(Call(slabX_5247, V.Undef, ((V)(0D)), ((V)((ToNum(y_5510) - 0.05))), ((V)(((ZU_5424 + (DU_5423 / 2D)) - 2.6))), ((V)((WU_5422 - 10D))), ((V)(0.3)), ((V)(0.8)), ((V)("#fff1c4")), Call(em_5252, V.Undef, Lit(ref _sh[214], _ln[214], ((V)(0D))))), Call(slabX_5247, V.Undef, ((V)(0D)), Add(y_5510, ((V)(0.4))), ((V)(((ZU_5424 + (DU_5423 / 2D)) + 0.05))), ((V)((WU_5422 - 8D))), ((V)(1.4)), ((V)(0.1)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[215], _ln[215], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return Q_5512;
return default;
}, 1, "", true));
BOT_5445 = InvokeC(o_5436, "find", ref _mc5449[452], Fn((V _arrowThis5521, int _argc5514, V q_5520, V _a5517, V _a5518, V _a5519, V[] _rest5515) => {
MC[] _mc5531 = _mc;
IC[] _ic5522 = _ic;
return (((SEq(GetC(q_5520, "col", ref _ic5522[421]), GR_5415) && (System.Math.Abs((ToNum(GetI(GetI(GetC(q_5520, "pts", ref _ic5522[422]), 0), 1)) - Y1_5425)) < 0.01)) ? V.True : V.False) is var _t5532 && !Truthy(_t5532) ? _t5532 : InvokeC(GetC(q_5520, "pts", ref _ic5522[423]), "some", ref _mc5531[451], Fn((V _arrowThis5530, int _argc5523, V p_5529, V _a5526, V _a5527, V _a5528, V[] _rest5524) => {
return ((System.Math.Abs((ToNum(GetI(p_5529, 1)) - (Y1_5425 + 2D))) < 0.01) ? V.True : V.False);
}, 1, "", true)));
}, 1, "", true));
can_5446 = Fn((V _arrowThis5546, int _argc5533, V par_5539, V x_5540, V y_5541, V z_5542, V[] _rest5534) => {
V G_5547 = default;
V r_5543 = default;
V h_5544 = default;
V fill_5545 = default;
r_5543 = (_argc5533 > 4 ? _rest5534[0] : V.Undef);
h_5544 = (_argc5533 > 5 ? _rest5534[1] : V.Undef);
fill_5545 = (_argc5533 > 6 ? _rest5534[2] : V.Undef);
G_5547 = Call(cyl_5244, V.Undef, x_5540, y_5541, z_5542, r_5543, h_5544, fill_5545, Lit(ref _sh[216], _ln[216], ((V)(16D)), ((V)("cer")), ((V)(1D))));
Call(on_5437, V.Undef, par_5539, Arr(G_5547));
Call(on_5437, V.Undef, G_5547, Arr(Call(cyl_5244, V.Undef, x_5540, Add(y_5541, h_5544), z_5542, ((V)((ToNum(r_5543) * 1.04))), ((V)(1.4)), WAL_5418, Call(W__5249, V.Undef, Lit(ref _sh[217], _ln[217], ((V)(16D))))), Call(ball_5245, V.Undef, x_5540, Add(Add(y_5541, h_5544), ((V)(1.4))), z_5542, ((V)(0.7)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[218], _ln[218], ((V)(3D)), ((V)(8D)), ((V)(1D))))), Call(box_5243, V.Undef, x_5540, Add(y_5541, ((V)((ToNum(h_5544) * 0.42)))), Add(Add(z_5542, r_5543), ((V)(0.05))), ((V)((ToNum(r_5543) * 1.1))), ((V)((ToNum(h_5544) * 0.28))), ((V)(0.05)), ((V)("#f6efdc")), Lit(ref _sh[219], _ln[219], ((V)(0D)), ((V)(1D))))));
return default;
}, 7, "", true);
InvokeC(Arr(Arr(((V)((-38D))), ((V)("#f2d48a")), ((V)(11D))), Arr(((V)((-29D))), ((V)("#f6f2e6")), ((V)(9D))), Arr(((V)((-20.4))), ((V)("#8a4a2a")), ((V)(10D))), Arr(((V)((-12D))), ((V)("#e0c890")), ((V)(8.6))), Arr(((V)(12D)), ((V)("#f2d48a")), ((V)(9.6))), Arr(((V)(20.4)), ((V)("#c86a3a")), ((V)(8D))), Arr(((V)(29D)), ((V)("#6a8a3a")), ((V)(10.4))), Arr(((V)(38D)), ((V)("#e8d8b0")), ((V)(9D)))), "forEach", ref _mc5449[453], Fn((V _arrowThis5562, int _argc5548, V _a5550, V i_5554, V _a5552, V _a5553, V[] _rest5549) => {
V x_5557 = default;
V col_5559 = default;
V h_5561 = default;
{ V _t5555 = ListOf(_a5550);
{ V _t5556 = GetIdx(_t5555, 0D);
x_5557 = _t5556; }
{ V _t5558 = GetIdx(_t5555, 1D);
col_5559 = _t5558; }
{ V _t5560 = GetIdx(_t5555, 2D);
h_5561 = _t5560; }
}
return Call(can_5446, V.Undef, GetI(SB_5444, 0), x_5557, Add(GetI(SH_5428, 0), ((V)(2.2))), ((V)(((ZU_5424 - 2D) + ((ToNum(i_5554) % 2D) * 3D)))), ((V)(3.2)), h_5561, col_5559);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-30D))), ((V)("#c87a4a")), ((V)(6.4)), ((V)(9D))), Arr(((V)((-14D))), ((V)("#b86a3a")), ((V)(5D)), ((V)(7D))), Arr(((V)(30D)), ((V)("#c87a4a")), ((V)(5.6)), ((V)(8D)))), "forEach", ref _mc5449[454], Fn((V _arrowThis5578, int _argc5563, V _a5565, V _a5566, V _a5567, V _a5568, V[] _rest5564) => {
V P_5579 = default;
V x_5571 = default;
V col_5573 = default;
V r_5575 = default;
V h_5577 = default;
{ V _t5569 = ListOf(_a5565);
{ V _t5570 = GetIdx(_t5569, 0D);
x_5571 = _t5570; }
{ V _t5572 = GetIdx(_t5569, 1D);
col_5573 = _t5572; }
{ V _t5574 = GetIdx(_t5569, 2D);
r_5575 = _t5574; }
{ V _t5576 = GetIdx(_t5569, 3D);
h_5577 = _t5576; }
}
P_5579 = Call(cyl_5244, V.Undef, x_5571, Add(GetI(SH_5428, 1), ((V)(2.2))), ((V)(ZU_5424)), r_5575, h_5577, col_5573, Call(M__5250, V.Undef, Lit(ref _sh[220], _ln[220], ((V)(20D)), ((V)(1D)))));
Call(on_5437, V.Undef, GetI(SB_5444, 1), Arr(P_5579));
Call(on_5437, V.Undef, P_5579, Arr(Call(cyl_5244, V.Undef, x_5571, ((V)((ToNum(Add(Add(GetI(SH_5428, 1), ((V)(2.2))), h_5577)) - 0.8))), ((V)(ZU_5424)), Add(r_5575, ((V)(0.3))), ((V)(0.8)), ((V)("#e8a070")), Call(M__5250, V.Undef, Lit(ref _sh[221], _ln[221], ((V)(20D))))), Call(rod_5253, V.Undef, Arr(((V)(((ToNum(x_5571) - ToNum(r_5575)) - 2.6))), ((V)((ToNum(Add(Add(GetI(SH_5428, 1), ((V)(2.2))), h_5577)) - 2D))), ((V)(ZU_5424))), Arr(((V)((ToNum(x_5571) - ToNum(r_5575)))), ((V)((ToNum(Add(Add(GetI(SH_5428, 1), ((V)(2.2))), h_5577)) - 2D))), ((V)(ZU_5424))), ((V)(0.5)), ((V)("#3a3a3a")), Call(M__5250, V.Undef, Lit(ref _sh[222], _ln[222], ((V)(6D))))), Call(rod_5253, V.Undef, Arr(Add(x_5571, r_5575), ((V)((ToNum(Add(Add(GetI(SH_5428, 1), ((V)(2.2))), h_5577)) - 2D))), ((V)(ZU_5424))), Arr(Add(Add(x_5571, r_5575), ((V)(2.6))), ((V)((ToNum(Add(Add(GetI(SH_5428, 1), ((V)(2.2))), h_5577)) - 2D))), ((V)(ZU_5424))), ((V)(0.5)), ((V)("#3a3a3a")), Call(M__5250, V.Undef, Lit(ref _sh[223], _ln[223], ((V)(6D)))))));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0D)), ((V)("#7a2a2a")), ((V)(13D))), Arr(((V)(2.6)), ((V)("#2f4a6a")), ((V)(12D))), Arr(((V)(5D)), ((V)("#e8dcc0")), ((V)(13.4))), Arr(((V)(7.4)), ((V)("#3a5a3a")), ((V)(11.6))), Arr(((V)(9.8)), ((V)("#c89a3a")), ((V)(12.6)))), "forEach", ref _mc5449[455], Fn((V _arrowThis5593, int _argc5580, V _a5582, V _a5583, V _a5584, V _a5585, V[] _rest5581) => {
V B_5594 = default;
V dx_5588 = default;
V col_5590 = default;
V h_5592 = default;
{ V _t5586 = ListOf(_a5582);
{ V _t5587 = GetIdx(_t5586, 0D);
dx_5588 = _t5587; }
{ V _t5589 = GetIdx(_t5586, 1D);
col_5590 = _t5589; }
{ V _t5591 = GetIdx(_t5586, 2D);
h_5592 = _t5591; }
}
B_5594 = Call(box_5243, V.Undef, Add(((V)(4D)), dx_5588), Add(GetI(SH_5428, 1), ((V)(2.2))), ((V)((ZU_5424 - 2D))), ((V)(2.2)), h_5592, ((V)(9D)), col_5590, Call(PL_5251, V.Undef, Lit(ref _sh[224], _ln[224], ((V)(0.3)))));
Call(on_5437, V.Undef, GetI(SB_5444, 1), Arr(B_5594));
Call(on_5437, V.Undef, B_5594, Arr(Call(box_5243, V.Undef, Add(((V)(4D)), dx_5588), Add(Add(GetI(SH_5428, 1), ((V)(2.2))), ((V)((ToNum(h_5592) * 0.7)))), ((V)((ZU_5424 + 2.55))), ((V)(1.4)), ((V)(1D)), ((V)(0.05)), ((V)("#e8c870")), Lit(ref _sh[225], _ln[225], ((V)(0D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
yb_5447 = (Y1_5425 + 2D);
InvokeC(Arr(Arr(((V)((-36D))), ((V)("#3a5a2a")), ((V)(16D))), Arr(((V)((-31D))), ((V)("#4a2a3a")), ((V)(15D))), Arr(((V)((-26D))), ((V)("#3a5a2a")), ((V)(16.4)))), "forEach", ref _mc5449[456], Fn((V _arrowThis5608, int _argc5595, V _a5597, V _a5598, V _a5599, V _a5600, V[] _rest5596) => {
V B_5609 = default;
V x_5603 = default;
V col_5605 = default;
V h_5607 = default;
{ V _t5601 = ListOf(_a5597);
{ V _t5602 = GetIdx(_t5601, 0D);
x_5603 = _t5602; }
{ V _t5604 = GetIdx(_t5601, 1D);
col_5605 = _t5604; }
{ V _t5606 = GetIdx(_t5601, 2D);
h_5607 = _t5606; }
}
B_5609 = Call(cyl_5244, V.Undef, x_5603, ((V)(yb_5447)), ((V)((ZU_5424 - 1D))), ((V)(2D)), ((V)((ToNum(h_5607) * 0.65))), col_5605, Lit(ref _sh[226], _ln[226], ((V)(14D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(h_5607) * 0.65))), ((V)(0D)), ((V)(1D))))));
Call(on_5437, V.Undef, BOT_5445, Arr(B_5609));
Call(on_5437, V.Undef, B_5609, Arr(Call(cyl_5244, V.Undef, x_5603, ((V)((yb_5447 + (ToNum(h_5607) * 0.65)))), ((V)((ZU_5424 - 1D))), ((V)(2D)), ((V)((ToNum(h_5607) * 0.35))), col_5605, Lit(ref _sh[227], _ln[227], ((V)(14D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(h_5607) * 0.12))), ((V)(0D)), ((V)(0.45))), Arr(((V)((ToNum(h_5607) * 0.35))), ((V)(0D)), ((V)(0.4)))))), Call(box_5243, V.Undef, x_5603, ((V)((yb_5447 + (ToNum(h_5607) * 0.3)))), ((V)((ZU_5424 + 1.05))), ((V)(2.6)), ((V)(3.6)), ((V)(0.05)), ((V)("#f2e8d0")), Lit(ref _sh[228], _ln[228], ((V)(0D)), ((V)(1D))))));
return default;
}, 1, "", true));
Call(on_5437, V.Undef, BOT_5445, Arr(Call(cyl_5244, V.Undef, ((V)(30D)), ((V)(yb_5447)), ((V)((ZU_5424 - 1D))), ((V)(6D)), ((V)(11D)), ((V)("#e8e0cc")), Lit(ref _sh[229], _ln[229], ((V)(18D)), ((V)("cer")), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.7))))))));
{
V L_5610 = default;
L_5610 = GetIdx(o_5436, (ToNum(GetLen(o_5436)) - 1D));
Call(on_5437, V.Undef, L_5610, Arr(Call(cyl_5244, V.Undef, ((V)(30D)), ((V)((yb_5447 + 11D))), ((V)((ZU_5424 - 1D))), ((V)(4.4)), ((V)(1.2)), WAL_5418, Call(W__5249, V.Undef, Lit(ref _sh[230], _ln[230], ((V)(16D))))), Call(box_5243, V.Undef, ((V)(30D)), ((V)((yb_5447 + 5D))), ((V)((ZU_5424 + 5.05))), ((V)(6D)), ((V)(2.6)), ((V)(0.05)), ((V)("#2f4a3c")), Lit(ref _sh[231], _ln[231], ((V)(0D)), ((V)(1D))))));
}
RL_5448 = Call(rod_5253, V.Undef, Arr(((V)((-44D))), ((V)(60D)), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 3.6)))), Arr(((V)(44D)), ((V)(60D)), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 3.6)))), ((V)(0.6)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[232], _ln[232], ((V)(10D)), ((V)(1D)))));
Call(on_5437, V.Undef, BS_5442, Arr(RL_5448));
Call(on_5437, V.Undef, BS_5442, InvokeC(Arr(((V)((-40D))), ((V)(40D))), "map", ref _mc5449[457], Fn((V _arrowThis5618, int _argc5611, V x_5617, V _a5614, V _a5615, V _a5616, V[] _rest5612) => {
return Call(rod_5253, V.Undef, Arr(x_5617, ((V)(60D)), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 2D)))), Arr(x_5617, ((V)(60D)), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 3.6)))), ((V)(0.5)), BR2_5417, Call(M__5250, V.Undef, Lit(ref _sh[233], _ln[233], ((V)(6D)))));
}, 1, "", true)));
InvokeC(Arr(((V)((-18D))), ((V)((-12D))), ((V)((-6D)))), "forEach", ref _mc5449[458], Fn((V _arrowThis5627, int _argc5619, V x_5625, V i_5626, V _a5623, V _a5624, V[] _rest5620) => {
return Call(on_5437, V.Undef, RL_5448, Arr(Call(rod_5253, V.Undef, Arr(x_5625, ((V)(59.4)), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 3.6)))), Arr(x_5625, Add(((V)(49D)), i_5626), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 3.6)))), ((V)(0.4)), ((V)("#c87a4a")), Call(M__5250, V.Undef, Lit(ref _sh[234], _ln[234], ((V)(6D)), ((V)(1D))))), Call(ball_5245, V.Undef, x_5625, Add(((V)(47.6)), i_5626), ((V)(((ZU_5424 - (DU_5423 / 2D)) + 3.6))), ((V)(1.6)), ((V)("#c87a4a")), Call(M__5250, V.Undef, Lit(ref _sh[235], _ln[235], ((V)(4D)), ((V)(10D)), ((V)(1D)), ((V)(0.6)))))));
}, 2, "", true));
return o_5436;
return default;
}, 0, "build", true), Fn((V _arrowThis5635, int _argc5628, V c_5634, V _a5631, V _a5632, V _a5633, V[] _rest5629) => {
MC[] _mc5647 = _mc;
V f_5636 = default;
JsStrBuf g_5637 = null;
if (LtN(Call(face_5257, V.Undef, c_5634, ((V)(0D)), ((V)(1D))), 0.1)) {
return NewObj(0).V;
}
f_5636 = Add(Call(carousel_5262, V.Undef, c_5634, ((V)((-28D))), ((V)(46D)), ((V)(8D)), ((V)(30D)), ((V)(0D)), Arr(((V)("#c84a2a")), ((V)("#e8a030")), ((V)("#6a8a3a")), ((V)("#8a4a2a")), ((V)("#d8c070")), ((V)("#a83a2a")), ((V)("#4a6a2a")), ((V)("#e8c890")))), Call(carousel_5262, V.Undef, c_5634, ((V)(28D)), ((V)(46D)), ((V)(8D)), ((V)(36D)), ((V)(1.3)), Arr(((V)("#e8a030")), ((V)("#8a4a2a")), ((V)("#c84a2a")), ((V)("#4a6a2a")), ((V)("#d8c070")), ((V)("#6a3a2a")))));
g_5637 = new JsStrBuf("");
InvokeC(Arr(((V)((-24D))), ((V)(0D)), ((V)(24D))), "forEach", ref _mc5647[459], Fn((V _arrowThis5646, int _argc5638, V x_5644, V i_5645, V _a5642, V _a5643, V[] _rest5639) => {
return ((V)(g_5637.S("<path d=\"").V(Call(qd_5258, V.Undef, c_5634, Arr(Arr(((V)((ToNum(x_5644) - 12D))), ((V)((ToNum(GetI(SH_5428, 0)) - 0.2))), ((V)((ZU_5424 + 6D)))), Arr(Add(x_5644, ((V)(12D))), ((V)((ToNum(GetI(SH_5428, 0)) - 0.2))), ((V)((ZU_5424 + 6D)))), Arr(Add(x_5644, ((V)(18D))), ((V)((ToNum(GetI(SH_5428, 0)) - 12D))), ((V)(ZF_5427))), Arr(((V)((ToNum(x_5644) - 18D))), ((V)((ToNum(GetI(SH_5428, 0)) - 12D))), ((V)(ZF_5427)))))).S("\" fill=\"url(#k74L)\" opacity=\"0.2\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.14;0.26;0.14")), ((V)(9D)), Call(n4_17, V.Undef, ((V)(((-ToNum(i_5645)) * 2D)))), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>").Str));
}, 2, "", true));
return Lit(ref _sh[236], _ln[236], ((V)(JsStrBuf.Begin().V(DEF74_5263).S("<linearGradient id=\"k74L\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff2c8\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff2c8\" stop-opacity=\"0\"/></linearGradient>").End())), ((V)(JsStrBuf.Begin().S(g_5637.Str).V(f_5636).End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic1450[424]);
SetC(N_70, "patis27", Fn((V _arrowThis5655, int _argc5648, V S_5654, V _a5651, V _a5652, V _a5653, V[] _rest5649) => {
V CR_5656 = default;
V BR2_5657 = default;
V BZ_5658 = default;
V PK_5659 = default;
double W_5660 = 0;
double Dp_5661 = 0;
double YB_5662 = 0;
double SW_5663 = 0;
double HS_5664 = 0;
double HC_5665 = 0;
double ZS_5666 = 0;
double ZC_5667 = 0;
double XS_5668 = 0;
V VO_5669 = default;
V SO_5670 = default;
V sx_5671 = default;
V sOp_5672 = default;
CR_5656 = ((V)("#f4ead9"));
BR2_5657 = ((V)("#c99a3e"));
BZ_5658 = ((V)("#4e3a22"));
PK_5659 = ((V)("#f4b6c4"));
W_5660 = 104D;
Dp_5661 = 42D;
YB_5662 = 6D;
SW_5663 = 26D;
HS_5664 = 104D;
HC_5665 = 120D;
ZS_5666 = (Dp_5661 / 2D);
ZC_5667 = ((Dp_5661 / 2D) + 1.5);
XS_5668 = ((W_5660 / 2D) - (SW_5663 / 2D));
VO_5669 = Lit(ref _sh[238], _ln[238], ((V)((-20D))), ((V)(20D)), ((V)((YB_5662 + 28D))), ((V)((YB_5662 + 84D))), ((V)(20D)));
SO_5670 = Lit(ref _sh[239], _ln[239], ((V)((YB_5662 + 40D))), ((V)(((YB_5662 + HS_5664) - 7D))), ((V)(3.2)));
sx_5671 = Fn((V _arrowThis5680, int _argc5673, V sg_5679, V _a5676, V _a5677, V _a5678, V[] _rest5674) => {
return ((V)((ToNum(sg_5679) * XS_5668)));
}, 1, "", true);
sOp_5672 = FnTup((V _arrowThis5688, int _argc5681, V sg_5687, V _a5684, V _a5685, V _a5686, V[] _rest5682) => {
IC[] _ic5689 = _ic;
return new Tup(Add(((V)((ToNum(Call(sx_5671, V.Undef, sg_5687)) - (SW_5663 / 2D)))), GetC(SO_5670, "i", ref _ic5689[425])), ((V)((ToNum(Add(Call(sx_5671, V.Undef, sg_5687), ((V)((SW_5663 / 2D))))) - ToNum(GetC(SO_5670, "i", ref _ic5689[426]))))));
}, 1, "", true);
return Lit(ref _sh[269], _ln[269], ((V)(108D)), ((V)(46D)), Fn((V _arrowThis5696, int _argc5690, V _a5692, V _a5693, V _a5694, V _a5695, V[] _rest5691) => {
MC[] _mc5703 = _mc;
V o_5697 = default;
V on_5698 = default;
V PLN_5699 = default;
V C_5700 = default;
V SU_5701 = default;
V CAP_5702 = default;
o_5697 = Arr();
on_5698 = Call(glue_5255, V.Undef, o_5697);
PLN_5699 = Call(box_5243, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_5660 - 2D))), ((V)(YB_5662)), ((V)((Dp_5661 - 2D))), BZ_5658, Call(M__5250, V.Undef, Lit(ref _sh[240], _ln[240], ((V)(0.6)), ((V)(1D)))));
PushC(o_5697, ref _mc5703[460], PLN_5699);
Call(on_5698, V.Undef, PLN_5699, Arr(Call(slabX_5247, V.Undef, ((V)(0D)), ((V)(0.6)), ((V)(((Dp_5661 / 2D) - 0.95))), ((V)((W_5660 - 4D))), ((V)(0.5)), ((V)(0.1)), ((V)("#ffe2a0")), Call(em_5252, V.Undef, Lit(ref _sh[241], _ln[241], ((V)(0D))))), Call(slabX_5247, V.Undef, ((V)(0D)), ((V)((YB_5662 - 0.8))), ((V)(((Dp_5661 / 2D) - 0.95))), ((V)((W_5660 - 4D))), ((V)(0.4)), ((V)(0.1)), ((V)("#f2d58a")), Call(M__5250, V.Undef, Lit(ref _sh[242], _ln[242], ((V)(0D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
C_5700 = Call(box_5243, V.Undef, ((V)(0D)), ((V)(YB_5662)), ((V)(0D)), ((V)(52D)), ((V)(HC_5665)), ((V)((Dp_5661 + 3D))), CR_5656, Call(PL_5251, V.Undef, Lit(ref _sh[243], _ln[243], ((V)(0.6)), ((V)(1D)))));
PushC(o_5697, ref _mc5703[461], C_5700);
SU_5701 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc5703[463], Fn((V _arrowThis5711, int _argc5704, V sg_5710, V _a5707, V _a5708, V _a5709, V[] _rest5705) => {
MC[] _mc5713 = _mc;
V B_5712 = default;
B_5712 = Call(box_5243, V.Undef, Call(sx_5671, V.Undef, sg_5710), ((V)(YB_5662)), ((V)(0D)), ((V)(SW_5663)), ((V)(HS_5664)), ((V)(Dp_5661)), CR_5656, Call(PL_5251, V.Undef, Lit(ref _sh[244], _ln[244], ((V)(0.6)), ((V)(1D)))));
PushC(o_5697, ref _mc5713[462], B_5712);
return B_5712;
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5703[465], Fn((V _arrowThis5721, int _argc5714, V sg_5720, V _a5717, V _a5718, V _a5719, V[] _rest5715) => {
MC[] _mc5723 = _mc;
double x_5722 = 0;
x_5722 = (ToNum(sg_5720) * 39.5);
InvokeC(o_5697, "push", ref _mc5723[464], Call(box_5243, V.Undef, ((V)(x_5722)), ((V)((YB_5662 + HS_5664))), ((V)(0.5)), ((V)(27D)), ((V)(3D)), ((V)((Dp_5661 + 1D))), CR_5656, Call(PL_5251, V.Undef, Lit(ref _sh[245], _ln[245], ((V)(0.4))))), Call(box_5243, V.Undef, ((V)(x_5722)), ((V)(((YB_5662 + HS_5664) + 3D))), ((V)(0.5)), ((V)(27D)), ((V)(1.6)), ((V)((Dp_5661 + 2D))), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[246], _ln[246], ((V)(0.4)), ((V)(1D))))), Call(box_5243, V.Undef, ((V)(x_5722)), ((V)(((YB_5662 + HS_5664) + 4.6))), ((V)(0.5)), ((V)(27D)), ((V)(2.2)), ((V)((Dp_5661 + 3D))), CR_5656, Call(PL_5251, V.Undef, Lit(ref _sh[247], _ln[247], ((V)(0.6)), ((V)(1D))))));
return default;
}, 1, "", true));
InvokeC(o_5697, "push", ref _mc5703[466], Call(box_5243, V.Undef, ((V)(0D)), ((V)((YB_5662 + HC_5665))), ((V)(0D)), ((V)(56D)), ((V)(3D)), ((V)((Dp_5661 + 5D))), CR_5656, Call(PL_5251, V.Undef, Lit(ref _sh[248], _ln[248], ((V)(0.4))))), Call(box_5243, V.Undef, ((V)(0D)), ((V)(((YB_5662 + HC_5665) + 3D))), ((V)(0D)), ((V)(58D)), ((V)(1.8)), ((V)((Dp_5661 + 6D))), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[249], _ln[249], ((V)(0.4)), ((V)(1D))))));
CAP_5702 = Call(box_5243, V.Undef, ((V)(0D)), ((V)(((YB_5662 + HC_5665) + 4.8))), ((V)(0D)), ((V)(60D)), ((V)(2.6)), ((V)((Dp_5661 + 7D))), CR_5656, Call(PL_5251, V.Undef, Lit(ref _sh[250], _ln[250], ((V)(0.8)), ((V)(1D)))));
PushC(o_5697, ref _mc5703[467], CAP_5702);
Call(on_5698, V.Undef, CAP_5702, Arr(Call(cyl_5244, V.Undef, ((V)(0D)), ((V)(((YB_5662 + HC_5665) + 7.4))), ((V)(0D)), ((V)(3.2)), ((V)(1.2)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[251], _ln[251], ((V)(16D)), ((V)(1D))))), Call(ball_5245, V.Undef, ((V)(0D)), ((V)(((YB_5662 + HC_5665) + 10.4))), ((V)(0D)), ((V)(2.4)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[252], _ln[252], ((V)(3D)), ((V)(12D)), ((V)(1D))))), Call(ball_5245, V.Undef, ((V)(0D)), ((V)(((YB_5662 + HC_5665) + 13.4))), ((V)(0D)), ((V)(1.1)), ((V)("#d8283a")), Call(M__5250, V.Undef, Lit(ref _sh[253], _ln[253], ((V)(3D)), ((V)(10D)), ((V)(1D)))))));
Call(on_5698, V.Undef, C_5700, InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc5703[468], Fn((V _arrowThis5731, int _argc5724, V sg_5730, V _a5727, V _a5728, V _a5729, V[] _rest5725) => {
return Call(box_5243, V.Undef, ((V)((ToNum(sg_5730) * 24.4))), ((V)((YB_5662 + 2D))), ((V)((ZC_5667 + 0.4))), ((V)(1.6)), ((V)((HC_5665 - 4D))), ((V)(0.8)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[254], _ln[254], ((V)(0.2)), ((V)(1D)))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5703[469], Fn((V _arrowThis5739, int _argc5732, V sg_5738, V _a5735, V _a5736, V _a5737, V[] _rest5733) => {
double x_5740 = 0;
V DW_5741 = default;
x_5740 = (ToNum(sg_5738) * 11.6);
DW_5741 = CallT(on_5698, V.Undef, C_5700, Arr(Call(box_5243, V.Undef, ((V)(x_5740)), ((V)((YB_5662 + 4D))), ((V)((ZC_5667 + 0.45))), ((V)(21D)), ((V)(19D)), ((V)(0.9)), CR_5656, Call(PL_5251, V.Undef, Lit(ref _sh[255], _ln[255], ((V)(0.5)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5698, V.Undef, DW_5741, Arr(Call(box_5243, V.Undef, ((V)(x_5740)), ((V)((YB_5662 + 16.4))), ((V)((ZC_5667 + 1.05))), ((V)(8D)), ((V)(2.8)), ((V)(0.3)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[256], _ln[256], ((V)(0.2)), ((V)(1D))))), Call(box_5243, V.Undef, ((V)(x_5740)), ((V)((YB_5662 + 16.75))), ((V)((ZC_5667 + 1.25))), ((V)(6.6)), ((V)(2.1)), ((V)(0.05)), ((V)("#fff6ea")), Lit(ref _sh[257], _ln[257], ((V)(0D)), ((V)(1D)))), Call(slabX_5247, V.Undef, ((V)(x_5740)), ((V)((YB_5662 + 8.6))), ((V)((ZC_5667 + 1.6))), ((V)(7.4)), ((V)(1.5)), ((V)(1.1)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[258], _ln[258], ((V)(0.5)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(SU_5701, "forEach", ref _mc5703[471], Fn((V _arrowThis5750, int _argc5742, V B_5748, V j_5749, V _a5746, V _a5747, V[] _rest5743) => {
MC[] _mc5770 = _mc;
IC[] _ic5760 = _ic;
double sg_5751 = 0;
V x_5752 = default;
V x0_5753 = default;
V x1_5754 = default;
V y0_5755 = default;
V y1_5756 = default;
double z_5757 = 0;
double b_5758 = 0;
sg_5751 = (Truthy(j_5749) ? 1D : (-1D));
x_5752 = Call(sx_5671, V.Undef, ((V)(sg_5751)));
{ Tup _t5759 = CallT(sOp_5672, V.Undef, ((V)(sg_5751))).Listed();
x0_5753 = _t5759.Get(0);
x1_5754 = _t5759.Get(1);
}
y0_5755 = GetC(SO_5670, "y0", ref _ic5760[427]);
y1_5756 = GetC(SO_5670, "y1", ref _ic5760[428]);
z_5757 = (ZS_5666 + 0.05);
b_5758 = 0.8;
Call(on_5698, V.Undef, B_5748, Arr(Call(slabX_5247, V.Undef, x_5752, y1_5756, ((V)(z_5757)), ((V)(((ToNum(x1_5754) - ToNum(x0_5753)) + (2D * b_5758)))), ((V)(b_5758)), ((V)(0.3)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[259], _ln[259], ((V)(0D)), ((V)(1D))))), Call(slabX_5247, V.Undef, x_5752, ((V)((ToNum(y0_5755) - b_5758))), ((V)(z_5757)), ((V)(((ToNum(x1_5754) - ToNum(x0_5753)) + (2D * b_5758)))), ((V)(b_5758)), ((V)(0.3)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[260], _ln[260], ((V)(0D)), ((V)(1D))))), Call(box_5243, V.Undef, ((V)((ToNum(x0_5753) - (b_5758 / 2D)))), y0_5755, ((V)((z_5757 + 0.15))), ((V)(b_5758)), ((V)((ToNum(y1_5756) - ToNum(y0_5755)))), ((V)(0.3)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[261], _ln[261], ((V)(0D)), ((V)(1D))))), Call(box_5243, V.Undef, Add(x1_5754, ((V)((b_5758 / 2D)))), y0_5755, ((V)((z_5757 + 0.15))), ((V)(b_5758)), ((V)((ToNum(y1_5756) - ToNum(y0_5755)))), ((V)(0.3)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[262], _ln[262], ((V)(0D)), ((V)(1D))))), Call(ball_5245, V.Undef, ((sg_5751 < 0D) ? Add(x1_5754, ((V)(1.7))) : ((V)((ToNum(x0_5753) - 1.7)))), ((V)((ToNum(Add(y0_5755, y1_5756)) / 2D))), ((V)((ZS_5666 + 0.8))), ((V)(0.85)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[263], _ln[263], ((V)(3D)), ((V)(10D)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(Arr(((V)((YB_5662 + 3D))), ((V)((YB_5662 + 14.6))), ((V)((YB_5662 + 26.2)))), "forEach", ref _mc5770[470], Fn((V _arrowThis5768, int _argc5761, V y_5767, V _a5764, V _a5765, V _a5766, V[] _rest5762) => {
V DW_5769 = default;
DW_5769 = CallT(on_5698, V.Undef, B_5748, Arr(Call(box_5243, V.Undef, x_5752, y_5767, ((V)((ZS_5666 + 0.45))), ((V)(21D)), ((V)(10.6)), ((V)(0.9)), CR_5656, Call(PL_5251, V.Undef, Lit(ref _sh[264], _ln[264], ((V)(0.5)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5698, V.Undef, DW_5769, Arr(Call(box_5243, V.Undef, x_5752, Add(y_5767, ((V)(6.6))), ((V)((ZS_5666 + 1.05))), ((V)(8D)), ((V)(2.6)), ((V)(0.3)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[265], _ln[265], ((V)(0.2)), ((V)(1D))))), Call(box_5243, V.Undef, x_5752, Add(y_5767, ((V)(6.9))), ((V)((ZS_5666 + 1.25))), ((V)(6.6)), ((V)(2D)), ((V)(0.05)), ((V)("#fff6ea")), Lit(ref _sh[266], _ln[266], ((V)(0D)), ((V)(1D)))), Call(slabX_5247, V.Undef, x_5752, Add(y_5767, ((V)(2.4))), ((V)((ZS_5666 + 1.6))), ((V)(6.6)), ((V)(1.4)), ((V)(1.1)), BR2_5657, Call(M__5250, V.Undef, Lit(ref _sh[267], _ln[267], ((V)(0.5)), ((V)(1D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
return o_5697;
return default;
}, 0, "build", true), Fn((V _arrowThis5778, int _argc5771, V c_5777, V _a5774, V _a5775, V _a5776, V[] _rest5772) => {
MC[] _mc5812 = _mc;
IC[] _ic5811 = _ic;
V f0_5779 = default;
V id_5780 = default;
V k_5781 = default;
Tup vy_5782 = default;
double hv_5783 = 0;
double eyS_5784 = 0;
V R_5785 = default;
JsStrBuf defs_5786 = null;
V P2_5787 = default;
V poly_5788 = default;
V RG_5789 = default;
V CY_5790 = default;
V el_5791 = default;
V el2_5792 = default;
V rc_5793 = default;
V shd_5794 = default;
V tw_5795 = default;
V walls_5796 = default;
V FR_5797 = default;
V WR_5798 = default;
V SPR_5799 = default;
V cup_5800 = default;
V MC_5801 = default;
V mac_5802 = default;
V CK_5803 = default;
V cake_5804 = default;
V GB_5805 = default;
V MS_5806 = default;
V jar_5807 = default;
V stand_5808 = default;
JsStrBuf @out_5809 = null;
V txt_5810 = default;
f0_5779 = Call(face_5257, V.Undef, c_5777, ((V)(0D)), ((V)(1D)));
if (LtN(f0_5779, 0.12)) {
return NewObj(0).V;
}
id_5780 = ((V)(JsStrBuf.Begin().S("k94").N(Round((ToNum(InvokeC(GV("Math", ref _ic5811[429]), "random", ref _mc5812[472])) * 1000000D))).End()));
k_5781 = GetC(c_5777, "k", ref _ic5811[430]);
vy_5782 = CallT(vY_5260, V.Undef, c_5777);
hv_5783 = Hypot(ToNum(vy_5782.Get(0)), ToNum(vy_5782.Get(1)));
eyS_5784 = System.Math.Abs((ToNum(CallT(FP_5259, V.Undef, c_5777, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(1)) - ToNum(CallT(FP_5259, V.Undef, c_5777, Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))).Get(1))));
R_5785 = Call(rng_13, V.Undef, ((V)("patis27")));
defs_5786 = new JsStrBuf(JsStrBuf.Begin().V(DEF74_5263).S("<linearGradient id=\"").V(id_5780).S("y\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.4\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.7\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#3a1a10\" stop-opacity=\"0.3\"/></linearGradient>").S("<radialGradient id=\"").V(id_5780).S("r\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.55\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#3a1a10\" stop-opacity=\"0.3\"/></radialGradient>").S("<linearGradient id=\"").V(id_5780).S("w\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fbe4e6\"/><stop offset=\"1\" stop-color=\"#f0c0ca\"/></linearGradient>").S("<radialGradient id=\"").V(id_5780).S("g\" cx=\"50%\" cy=\"10%\" r=\"85%\"><stop offset=\"0\" stop-color=\"#fff6dc\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#ffd8c8\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"").V(id_5780).S("a\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.28\"/><stop offset=\"1\" stop-color=\"#5a2030\" stop-opacity=\"0.2\"/></linearGradient>").S("<filter id=\"").V(id_5780).S("f\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End());
P2_5787 = Fn((V _arrowThis5820, int _argc5813, V P_5819, V _a5816, V _a5817, V _a5818, V[] _rest5814) => {
Tup q_5821 = default;
q_5821 = CallT(FP_5259, V.Undef, c_5777, P_5819);
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, q_5821.Get(0))).S(" ").V(Call(f1_16, V.Undef, q_5821.Get(1))).End()));
return default;
}, 1, "", true);
poly_5788 = Fn((V _arrowThis5829, int _argc5822, V Ps_5828, V _a5825, V _a5826, V _a5827, V[] _rest5823) => {
MC[] _mc5830 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Ps_5828, "map", ref _mc5830[473], P2_5787), "join", ref _mc5830[474], ((V)("L")))).S("Z").End()));
}, 1, "", true);
RG_5789 = ((V)(JsStrBuf.Begin().S("url(#").V(id_5780).S("r)").End()));
CY_5790 = ((V)(JsStrBuf.Begin().S("url(#").V(id_5780).S("y)").End()));
el_5791 = Fn((V _arrowThis5843, int _argc5831, V cx_5837, V cy_5838, V rx_5839, V ry_5840, V[] _rest5832) => {
V fill_5841 = default;
V ex_5842 = default;
fill_5841 = (_argc5831 > 4 ? _rest5832[0] : V.Undef);
ex_5842 = (_argc5831 > 5 ? _rest5832[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, cx_5837)).S("\" cy=\"").V(Call(f1_16, V.Undef, cy_5838)).S("\" rx=\"").V(Call(f1_16, V.Undef, rx_5839)).S("\" ry=\"").V(Call(f1_16, V.Undef, ry_5840)).S("\" fill=\"").V(fill_5841).S("\"").V((ex_5842 is var _t5844 && Truthy(_t5844) ? _t5844 : ((V)("")))).S("/>").End()));
}, 6, "", true);
el2_5792 = Fn((V _arrowThis5856, int _argc5845, V cx_5851, V cy_5852, V rx_5853, V ry_5854, V[] _rest5846) => {
V fill_5855 = default;
fill_5855 = (_argc5845 > 4 ? _rest5846[0] : V.Undef);
return Add(Call(el_5791, V.Undef, cx_5851, cy_5852, rx_5853, ry_5854, fill_5855), Call(el_5791, V.Undef, cx_5851, cy_5852, rx_5853, ry_5854, RG_5789));
}, 5, "", true);
rc_5793 = Fn((V _arrowThis5870, int _argc5857, V x_5863, V y_5864, V w_5865, V h_5866, V[] _rest5858) => {
V rr_5867 = default;
V fill_5868 = default;
V ex_5869 = default;
rr_5867 = (_argc5857 > 4 ? _rest5858[0] : V.Undef);
fill_5868 = (_argc5857 > 5 ? _rest5858[1] : V.Undef);
ex_5869 = (_argc5857 > 6 ? _rest5858[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_16, V.Undef, x_5863)).S("\" y=\"").V(Call(f1_16, V.Undef, y_5864)).S("\" width=\"").V(Call(f1_16, V.Undef, w_5865)).S("\" height=\"").V(Call(f1_16, V.Undef, h_5866)).S("\" rx=\"").V(Call(f1_16, V.Undef, rr_5867)).S("\" fill=\"").V(fill_5868).S("\"").V((ex_5869 is var _t5871 && Truthy(_t5871) ? _t5871 : ((V)("")))).S("/>").End()));
}, 7, "", true);
shd_5794 = Fn((V _arrowThis5879, int _argc5872, V r_5878, V _a5875, V _a5876, V _a5877, V[] _rest5873) => {
return Call(el_5791, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((ToNum(r_5878) * ToNum(k_5781)))), ((V)((ToNum(r_5878) * eyS_5784))), ((V)("#5a2a1a")), ((V)(" opacity=\"0.18\"")));
}, 1, "", true);
tw_5795 = Fn((V _arrowThis5890, int _argc5880, V q_5886, V sz_5887, V dur_5888, V beg_5889, V[] _rest5881) => {
double z_5891 = 0;
double h_5892 = 0;
z_5891 = (ToNum(sz_5887) * ToNum(k_5781));
h_5892 = (z_5891 * 0.25);
return ((V)(JsStrBuf.Begin().S("<path transform=\"translate(").V(Call(f1_16, V.Undef, GetI(q_5886, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(q_5886, 1))).S(")\" d=\"M0 ").V(Call(f1_16, V.Undef, ((V)((-z_5891))))).S("L").V(Call(f1_16, V.Undef, ((V)(h_5892)))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5892))))).S("L").V(Call(f1_16, V.Undef, ((V)(z_5891)))).S(" 0L").V(Call(f1_16, V.Undef, ((V)(h_5892)))).S(" ").V(Call(f1_16, V.Undef, ((V)(h_5892)))).S("L0 ").V(Call(f1_16, V.Undef, ((V)(z_5891)))).S("L").V(Call(f1_16, V.Undef, ((V)((-h_5892))))).S(" ").V(Call(f1_16, V.Undef, ((V)(h_5892)))).S("L").V(Call(f1_16, V.Undef, ((V)((-z_5891))))).S(" 0L").V(Call(f1_16, V.Undef, ((V)((-h_5892))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5892))))).S("Z\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0.95;0")), dur_5888, Call(n4_17, V.Undef, beg_5889), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>").End()));
return default;
}, 4, "", true);
walls_5796 = Fn((V _arrowThis5906, int _argc5893, V x0_5899, V x1_5900, V y0_5901, V y1_5902, V[] _rest5894) => {
JsStrBuf w_5907 = null;
V za_5903 = default;
V zb2_5904 = default;
V col_5905 = default;
za_5903 = (_argc5893 > 4 ? _rest5894[0] : V.Undef);
zb2_5904 = (_argc5893 > 5 ? _rest5894[1] : V.Undef);
col_5905 = (_argc5893 > 6 ? _rest5894[2] : V.Undef);
w_5907 = JsStrBuf.Local("");
if (GtN(Call(face_5257, V.Undef, c_5777, ((V)(1D)), ((V)(0D))), 0D)) {
w_5907.S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x0_5899, y1_5902, za_5903), Arr(x0_5899, y1_5902, zb2_5904), Arr(x0_5899, y0_5901, zb2_5904), Arr(x0_5899, y0_5901, za_5903)))).S("\" fill=\"").V(Call(shade_10, V.Undef, col_5905, ((V)(0.8)))).S("\"/>");
}
if (GtN(Call(face_5257, V.Undef, c_5777, ((V)((-1D))), ((V)(0D))), 0D)) {
w_5907.S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x1_5900, y1_5902, za_5903), Arr(x1_5900, y1_5902, zb2_5904), Arr(x1_5900, y0_5901, zb2_5904), Arr(x1_5900, y0_5901, za_5903)))).S("\" fill=\"").V(Call(shade_10, V.Undef, col_5905, ((V)(0.92)))).S("\"/>");
}
return ((V)(JsStrBuf.Begin().S(w_5907.Str).S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x0_5899, y0_5901, za_5903), Arr(x1_5900, y0_5901, za_5903), Arr(x1_5900, y0_5901, zb2_5904), Arr(x0_5899, y0_5901, zb2_5904)))).S("\" fill=\"").V(Call(shade_10, V.Undef, col_5905, ((V)(1.04)))).S("\"/>").End()));
return default;
}, 7, "", true);
FR_5797 = Arr(((V)("#f8bccb")), ((V)("#c4ead6")), ((V)("#dccaf2")), ((V)("#fff2d4")), ((V)("#9a5e3e")), ((V)("#ffd2ac")));
WR_5798 = Arr(((V)("#f08aa0")), ((V)("#7cc8a8")), ((V)("#b49ae0")), ((V)("#e8c070")));
SPR_5799 = Arr(((V)("#f04a5a")), ((V)("#4ab0f0")), ((V)("#f6c040")), ((V)("#7cd07a")), ((V)("#ffffff")));
cup_5800 = Fn((V _arrowThis5915, int _argc5908, V i_5914, V _a5911, V _a5912, V _a5913, V[] _rest5909) => {
MC[] _mc5931 = _mc;
double h_5916 = 0;
double b_5917 = 0;
double t_5918 = 0;
V w_5919 = default;
V f_5920 = default;
V wp_5921 = default;
JsStrBuf s_5922 = null;
h_5916 = (3.4 * hv_5783);
b_5917 = (1.9 * ToNum(k_5781));
t_5918 = (2.5 * ToNum(k_5781));
w_5919 = GetIdx(WR_5798, (ToNum(i_5914) % 4D));
f_5920 = GetIdx(FR_5797, (ToNum(i_5914) % 6D));
wp_5921 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, ((V)((-b_5917))))).S(" 0L").V(Call(f1_16, V.Undef, ((V)((-t_5918))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5916))))).S("H").V(Call(f1_16, V.Undef, ((V)(t_5918)))).S("L").V(Call(f1_16, V.Undef, ((V)(b_5917)))).S(" 0Z").End()));
s_5922 = JsStrBuf.Local(JsStrBuf.Begin().V(Call(shd_5794, V.Undef, ((V)(2.4)))).S("<path d=\"").V(wp_5921).S("\" fill=\"").V(w_5919).S("\"/>").V(InvokeC(InvokeC(Arr(((V)((-0.6))), ((V)((-0.2))), ((V)(0.2)), ((V)(0.6))), "map", ref _mc5931[475], Fn((V _arrowThis5930, int _argc5923, V u_5929, V _a5926, V _a5927, V _a5928, V[] _rest5924) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(u_5929) * b_5917))))).S(" 0L").V(Call(f1_16, V.Undef, ((V)((ToNum(u_5929) * t_5918))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5916))))).S("\" stroke=\"").V(Call(shade_10, V.Undef, w_5919, ((V)(0.78)))).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(k_5781)))))).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5931[476], ((V)("")))).S("<path d=\"").V(wp_5921).S("\" fill=\"").V(CY_5790).S("\"/>").End());
s_5922.V(Add(Add(Call(el2_5792, V.Undef, ((V)(0D)), ((V)(((-h_5916) - (0.8 * hv_5783)))), ((V)((2.9 * ToNum(k_5781)))), ((V)((1.3 * hv_5783))), f_5920), Call(el2_5792, V.Undef, ((V)(0D)), ((V)(((-h_5916) - (2.1 * hv_5783)))), ((V)((2.2 * ToNum(k_5781)))), ((V)((1.15 * hv_5783))), f_5920)), Call(el2_5792, V.Undef, ((V)(0D)), ((V)(((-h_5916) - (3.2 * hv_5783)))), ((V)((1.35 * ToNum(k_5781)))), ((V)((0.95 * hv_5783))), f_5920)));
if (((ToNum(i_5914) % 2D) == 0D)) {
s_5922.S("<path d=\"M0 ").V(Call(f1_16, V.Undef, ((V)(((-h_5916) - (4.6 * hv_5783)))))).S("q").V(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_5781)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-1D) * hv_5783))))).S(" ").V(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(k_5781)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-1.4) * hv_5783))))).S("\" stroke=\"#5a7a2a\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(k_5781)))))).S("\" fill=\"none\"/>").V(Call(el2_5792, V.Undef, ((V)(0D)), ((V)(((-h_5916) - (4.3 * hv_5783)))), ((V)((0.95 * ToNum(k_5781)))), ((V)((0.95 * ToNum(k_5781)))), ((V)("#d8283a"))));
} else {
s_5922.V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis5939, int _argc5932, V j_5938, V _a5935, V _a5936, V _a5937, V[] _rest5933) => {
V a_5940 = default;
double r2_5941 = 0;
double x_5942 = 0;
double y_5943 = 0;
a_5940 = Add(((V)((ToNum(j_5938) * 1.05))), i_5914);
r2_5941 = (0.9 + ((ToNum(j_5938) % 3D) * 0.5));
x_5942 = ((FdLibm.Cos(ToNum(a_5940)) * r2_5941) * ToNum(k_5781));
y_5943 = ((-h_5916) - ((1.3 + ((ToNum(j_5938) % 3D) * 0.9)) * hv_5783));
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)((x_5942 - (0.3 * ToNum(k_5781))))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)(y_5943)))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_5781)))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(k_5781)))))).S("\" fill=\"").V(GetIdx(SPR_5799, (ToNum(j_5938) % 5D))).S("\" transform=\"rotate(").N(((ToNum(j_5938) * 47D) % 180D)).S(" ").V(Call(f1_16, V.Undef, ((V)(x_5942)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_5943)))).S(")\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc5931[477], ((V)(""))));
}
return ((V)(s_5922.Str));
return default;
}, 1, "", true);
MC_5801 = Arr(((V)("#f8bccb")), ((V)("#c4ead6")), ((V)("#dccaf2")), ((V)("#fff0a8")), ((V)("#ffc8a0")), ((V)("#b4dcf4")), ((V)("#c89a70")));
mac_5802 = Fn((V _arrowThis5951, int _argc5944, V i_5950, V _a5947, V _a5948, V _a5949, V[] _rest5945) => {
double rx_5952 = 0;
double sh_5953 = 0;
double fl_5954 = 0;
double st_5955 = 0;
V s_5956 = default;
double top_5957 = 0;
rx_5952 = (2.3 * ToNum(k_5781));
sh_5953 = (1.05 * hv_5783);
fl_5954 = (0.5 * hv_5783);
st_5955 = (((2D * sh_5953) + fl_5954) + (0.2 * hv_5783));
s_5956 = Call(shd_5794, V.Undef, ((V)(2.4)));
top_5957 = 0D;
{
double j_5958 = 0;
j_5958 = 0D;
while (true) {
if (!((j_5958 < 3D))) break;
V col_5960 = default;
double yb_5961 = 0;
V d2_5962 = default;
V da_5963 = default;
col_5960 = GetIdx(MC_5801, (ToNum(Add(i_5950, ((V)((j_5958 * 3D))))) % ToNum(GetLen(MC_5801))));
yb_5961 = ((-j_5958) * st_5955);
d2_5962 = Call(shade_10, V.Undef, col_5960, ((V)(0.82)));
da_5963 = ((V)(JsStrBuf.Begin().S(" stroke=\"").V(d2_5962).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_5781)))))).S("\" stroke-dasharray=\"").V(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_5781)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_5781)))))).S("\" fill=\"none\"/>").End()));
s_5956 = ((V)(JsStrBuf.Begin().V(s_5956).V(Add(Add(Add(Add(Call(rc_5793, V.Undef, ((V)((-rx_5952))), ((V)((yb_5961 - sh_5953))), ((V)((2D * rx_5952))), ((V)(sh_5953)), ((V)((sh_5953 / 2D))), col_5960), Call(rc_5793, V.Undef, ((V)((-rx_5952))), ((V)((yb_5961 - sh_5953))), ((V)((2D * rx_5952))), ((V)(sh_5953)), ((V)((sh_5953 / 2D))), CY_5790)), Call(rc_5793, V.Undef, ((V)(((-rx_5952) * 0.92))), ((V)(((yb_5961 - sh_5953) - fl_5954))), ((V)((rx_5952 * 1.84))), ((V)(fl_5954)), ((V)((fl_5954 / 2D))), ((V)("#fff8ee")))), Call(rc_5793, V.Undef, ((V)((-rx_5952))), ((V)(((yb_5961 - (2D * sh_5953)) - fl_5954))), ((V)((2D * rx_5952))), ((V)(sh_5953)), ((V)((sh_5953 / 2D))), col_5960)), Call(rc_5793, V.Undef, ((V)((-rx_5952))), ((V)(((yb_5961 - (2D * sh_5953)) - fl_5954))), ((V)((2D * rx_5952))), ((V)(sh_5953)), ((V)((sh_5953 / 2D))), CY_5790))).S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-rx_5952) * 0.85))))).S(" ").V(Call(f1_16, V.Undef, ((V)((yb_5961 - (sh_5953 * 1.02)))))).S("H").V(Call(f1_16, V.Undef, ((V)((rx_5952 * 0.85))))).S("\"").V(da_5963).S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-rx_5952) * 0.85))))).S(" ").V(Call(f1_16, V.Undef, ((V)((((yb_5961 - sh_5953) - fl_5954) + (0.1 * hv_5783)))))).S("H").V(Call(f1_16, V.Undef, ((V)((rx_5952 * 0.85))))).S("\"").V(da_5963).End()));
top_5957 = ((yb_5961 - (2D * sh_5953)) - fl_5954);
j_5958++;
}
}
return Add(s_5956, Call(el_5791, V.Undef, ((V)(((-0.4) * ToNum(k_5781)))), ((V)((top_5957 + (sh_5953 * 0.3)))), ((V)((rx_5952 * 0.6))), ((V)((sh_5953 * 0.2))), ((V)("#ffffff")), ((V)(" opacity=\"0.55\""))));
return default;
}, 1, "", true);
CK_5803 = Arr(Arr(((V)("#fff2f6")), ((V)("#f4a0b4"))), Arr(((V)("#fff6dc")), ((V)("#9a5e3e"))), Arr(((V)("#ecf8f0")), ((V)("#8ad0b0"))), Arr(((V)("#f6eeff")), ((V)("#c0a8e8"))), Arr(((V)("#fff2e2")), ((V)("#f2a868"))));
cake_5804 = Fn((V _arrowThis5972, int _argc5964, V i_5970, V sc_5971, V _a5968, V _a5969, V[] _rest5965) => {
MC[] _mc6008 = _mc;
V ic_5973 = default;
V sp_5974 = default;
double rx_5975 = 0;
double ry_5976 = 0;
double h_5977 = 0;
double d_5978 = 0;
V arc_5979 = default;
JsStrBuf s_5980 = null;
double by_5981 = 0;
double bw_5982 = 0;
double bh_5983 = 0;
V bp_5984 = default;
{ V _t5985 = GetIdx(CK_5803, (ToNum(i_5970) % 5D));
{ V _t5986 = ListOf(_t5985);
{ V _t5987 = GetIdx(_t5986, 0D);
ic_5973 = _t5987; }
{ V _t5988 = GetIdx(_t5986, 1D);
sp_5974 = _t5988; }
} }
rx_5975 = ((2.5 * ToNum(k_5781)) * ToNum(sc_5971));
ry_5976 = ((2.5 * eyS_5784) * ToNum(sc_5971));
h_5977 = ((3.2 * hv_5783) * ToNum(sc_5971));
d_5978 = ((1.1 * hv_5783) * ToNum(sc_5971));
arc_5979 = Fn((V _arrowThis5996, int _argc5989, V y_5995, V _a5992, V _a5993, V _a5994, V[] _rest5990) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, ((V)((-rx_5975))))).S(" ").V(Call(f1_16, V.Undef, y_5995)).S("A").V(Call(f1_16, V.Undef, ((V)(rx_5975)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry_5976)))).S(" 0 0 0 ").V(Call(f1_16, V.Undef, ((V)(rx_5975)))).S(" ").V(Call(f1_16, V.Undef, y_5995)).End()));
}, 1, "", true);
s_5980 = JsStrBuf.Local(JsStrBuf.Begin().V(Add(Add(Call(shd_5794, V.Undef, ((V)((2.8 * ToNum(sc_5971))))), Call(el_5791, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(rx_5975)), ((V)(ry_5976)), sp_5974)), Call(rc_5793, V.Undef, ((V)((-rx_5975))), ((V)((-h_5977))), ((V)((2D * rx_5975))), ((V)(h_5977)), ((V)(0D)), sp_5974))).S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((-rx_5975))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5977))))).S("V0A").V(Call(f1_16, V.Undef, ((V)(rx_5975)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry_5976)))).S(" 0 0 0 ").V(Call(f1_16, V.Undef, ((V)(rx_5975)))).S(" 0V").V(Call(f1_16, V.Undef, ((V)((-h_5977))))).S("Z\" fill=\"").V(CY_5790).S("\"/>").S("<path d=\"").V(Call(arc_5979, V.Undef, ((V)(((-h_5977) * 0.45))))).S("\" stroke=\"").V(ic_5973).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)(((0.45 * hv_5783) * ToNum(sc_5971)))))).S("\" fill=\"none\"/>").V(Call(el_5791, V.Undef, ((V)(0D)), ((V)((-h_5977))), ((V)(rx_5975)), ((V)(ry_5976)), ic_5973)).S("<path d=\"").V(Call(arc_5979, V.Undef, ((V)((-h_5977))))).S("\" stroke=\"").V(ic_5973).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((d_5978 * 0.7))))).S("\" fill=\"none\"/>").End());
{
double j_5997 = 0;
j_5997 = 0D;
while (true) {
if (!((j_5997 < 5D))) break;
double t_5999 = 0;
t_5999 = (PI_11 * (0.1 + (0.2 * j_5997)));
s_5980.V(Call(el_5791, V.Undef, ((V)(((-rx_5975) * FdLibm.Cos(t_5999)))), ((V)((((-h_5977) + (ry_5976 * FdLibm.Sin(t_5999))) + (d_5978 * (0.35 + (0.35 * (j_5997 % 2D))))))), ((V)(((0.42 * ToNum(k_5781)) * ToNum(sc_5971)))), ((V)((d_5978 * 0.55))), ic_5973));
j_5997++;
}
}
s_5980.V(Call(el_5791, V.Undef, ((V)(0D)), ((V)((-h_5977))), ((V)(rx_5975)), ((V)(ry_5976)), RG_5789));
by_5981 = ((-h_5977) - ((0.1 * hv_5783) * ToNum(sc_5971)));
bw_5982 = ((1.2 * ToNum(k_5781)) * ToNum(sc_5971));
bh_5983 = ((2.2 * hv_5783) * ToNum(sc_5971));
bp_5984 = ((V)(JsStrBuf.Begin().S("M0 ").V(Call(f1_16, V.Undef, ((V)(by_5981)))).S("C").V(Call(f1_16, V.Undef, ((V)(((-bw_5982) * 1.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)((by_5981 - (bh_5983 * 0.15)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-bw_5982))))).S(" ").V(Call(f1_16, V.Undef, ((V)((by_5981 - bh_5983))))).S(" 0 ").V(Call(f1_16, V.Undef, ((V)((by_5981 - bh_5983))))).S("C").V(Call(f1_16, V.Undef, ((V)(bw_5982)))).S(" ").V(Call(f1_16, V.Undef, ((V)((by_5981 - bh_5983))))).S(" ").V(Call(f1_16, V.Undef, ((V)((bw_5982 * 1.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)((by_5981 - (bh_5983 * 0.15)))))).S(" 0 ").V(Call(f1_16, V.Undef, ((V)(by_5981)))).S("Z").End()));
s_5980.S("<path d=\"").V(bp_5984).S("\" fill=\"#e0303e\"/><path d=\"").V(bp_5984).S("\" fill=\"").V(RG_5789).S("\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6007, int _argc6000, V j_6006, V _a6003, V _a6004, V _a6005, V[] _rest6001) => {
return Call(el_5791, V.Undef, ((V)(((((ToNum(j_6006) % 2D) - 0.5) * bw_5982) * 0.8))), ((V)((by_5981 - (bh_5983 * (0.3 + (ToNum(j_6006) * 0.15)))))), ((V)(((0.12 * ToNum(k_5781)) * ToNum(sc_5971)))), ((V)(((0.16 * ToNum(k_5781)) * ToNum(sc_5971)))), ((V)("#fff0a0")));
}, 1, "", true)), "join", ref _mc6008[478], ((V)("")))).V(Call(el_5791, V.Undef, ((V)(((-0.4) * bw_5982))), ((V)((by_5981 - (bh_5983 * 1.02)))), ((V)((bw_5982 * 0.55))), ((V)(((0.3 * ToNum(k_5781)) * ToNum(sc_5971)))), ((V)("#5aa040")))).V(Call(el_5791, V.Undef, ((V)((0.4 * bw_5982))), ((V)((by_5981 - (bh_5983 * 1.02)))), ((V)((bw_5982 * 0.55))), ((V)(((0.3 * ToNum(k_5781)) * ToNum(sc_5971)))), ((V)("#4a9038"))));
return ((V)(s_5980.Str));
return default;
}, 2, "", true);
GB_5805 = Arr(((V)("#f04a5a")), ((V)("#f6c040")), ((V)("#4ab0f0")), ((V)("#7cd07a")), ((V)("#f08ad0")), ((V)("#ffffff")), ((V)("#ff9a4a")));
MS_5806 = Arr(((V)("#fff6f8")), ((V)("#f8d0dc")), ((V)("#d8f0e4")), ((V)("#fff0c8")));
jar_5807 = Fn((V _arrowThis6016, int _argc6009, V kind_6015, V _a6012, V _a6013, V _a6014, V[] _rest6010) => {
MC[] _mc6046 = _mc;
double rx_6017 = 0;
double h_6018 = 0;
double ery_6019 = 0;
double lvl_6020 = 0;
V lol_6021 = default;
V s_6022 = default;
JsStrBuf cn_6023 = null;
rx_6017 = (3.3 * ToNum(k_5781));
h_6018 = (9D * hv_5783);
ery_6019 = (3.3 * eyS_5784);
lvl_6020 = (h_6018 * 0.78);
lol_6021 = (SEqS(kind_6015, "lolly") ? V.True : V.False);
s_6022 = Add(Call(shd_5794, V.Undef, ((V)(3.4))), Call(rc_5793, V.Undef, ((V)((-rx_6017))), ((V)((-h_6018))), ((V)((2D * rx_6017))), ((V)(h_6018)), ((V)((0.9 * ToNum(k_5781)))), ((V)("#e8f4f2")), ((V)(" opacity=\"0.45\""))));
cn_6023 = JsStrBuf.Local("");
if (SEqS(kind_6015, "gum")) {
{
double r_6024 = 0;
r_6024 = 0D;
while (true) {
if (!((r_6024 < 5D))) break;
{
double q_6026 = 0;
q_6026 = (-2D);
while (true) {
if (!((q_6026 <= 2D))) break;
double x_6028 = 0;
x_6028 = ((((q_6026 + ((r_6024 % 2D) * 0.5)) - 0.25) * 1.25) * ToNum(k_5781));
if ((System.Math.Abs(x_6028) > (rx_6017 - (0.7 * ToNum(k_5781))))) {
goto _cont6027;
}
cn_6023.V(Call(el2_5792, V.Undef, ((V)(x_6028)), ((V)(((-(0.8 + (r_6024 * 1.35))) * hv_5783))), ((V)((0.68 * ToNum(k_5781)))), ((V)((0.68 * ToNum(k_5781)))), GetIdx(GB_5805, ((((r_6024 * 3D) + q_6026) + 7D) % 7D))));
_cont6027: ;
q_6026++;
}
}
r_6024++;
}
}
}
if (SEqS(kind_6015, "bean")) {
V B_6029 = default;
B_6029 = InvokeC(Call(rep_18, V.Undef, ((V)(22D)), Fn((V _arrowThis6045, int _argc6039, V _a6041, V _a6042, V _a6043, V _a6044, V[] _rest6040) => {
return Arr(((V)((((ToNum(Call(R_5785, V.Undef)) - 0.5) * 2D) * (rx_6017 - (0.8 * ToNum(k_5781)))))), ((V)(((-(0.6 + (ToNum(Call(R_5785, V.Undef)) * ((lvl_6020 / hv_5783) - 1.2)))) * hv_5783))), ((V)((ToNum(Call(R_5785, V.Undef)) * 180D))), GetIdx(GB_5805, ((double)(ToInt32((ToNum(Call(R_5785, V.Undef)) * 7D)) | ToInt32(0D)))));
}, 0, "", true)), "sort", ref _mc6046[479], Fn((V _arrowThis6038, int _argc6030, V p_6036, V q_6037, V _a6034, V _a6035, V[] _rest6031) => {
return ((V)((ToNum(GetI(q_6037, 1)) - ToNum(GetI(p_6036, 1)))));
}, 2, "", true));
cn_6023.V(InvokeC(InvokeC(B_6029, "map", ref _mc6046[480], Fn((V _arrowThis6062, int _argc6047, V _a6049, V _a6050, V _a6051, V _a6052, V[] _rest6048) => {
V x_6055 = default;
V y_6057 = default;
V a_6059 = default;
V col_6061 = default;
{ V _t6053 = ListOf(_a6049);
{ V _t6054 = GetIdx(_t6053, 0D);
x_6055 = _t6054; }
{ V _t6056 = GetIdx(_t6053, 1D);
y_6057 = _t6056; }
{ V _t6058 = GetIdx(_t6053, 2D);
a_6059 = _t6058; }
{ V _t6060 = GetIdx(_t6053, 3D);
col_6061 = _t6060; }
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_16, V.Undef, x_6055)).S(" ").V(Call(f1_16, V.Undef, y_6057)).S(") rotate(").V(Call(f1_16, V.Undef, a_6059)).S(")\">").V(Call(el_5791, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((0.78 * ToNum(k_5781)))), ((V)((0.46 * ToNum(k_5781)))), col_6061)).V(Call(el_5791, V.Undef, ((V)(((-0.2) * ToNum(k_5781)))), ((V)(((-0.15) * ToNum(k_5781)))), ((V)((0.35 * ToNum(k_5781)))), ((V)((0.12 * ToNum(k_5781)))), ((V)("#ffffff")), ((V)(" opacity=\"0.6\"")))).S("</g>").End()));
}, 1, "", true)), "join", ref _mc6046[481], ((V)(""))));
}
if (SEqS(kind_6015, "mint")) {
{
double r_6063 = 0;
r_6063 = 0D;
while (true) {
if (!((r_6063 < 4D))) break;
{
double q_6065 = 0;
q_6065 = (-1D);
while (true) {
if (!((q_6065 <= 1D))) break;
double x_6067 = 0;
double y_6068 = 0;
x_6067 = ((((q_6065 + ((r_6063 % 2D) * 0.4)) - 0.2) * 1.9) * ToNum(k_5781));
y_6068 = ((-(1D + (r_6063 * 1.65))) * hv_5783);
cn_6023.V(Call(el_5791, V.Undef, ((V)(x_6067)), ((V)(y_6068)), ((V)((0.9 * ToNum(k_5781)))), ((V)((0.9 * ToNum(k_5781)))), ((V)("#ffffff")))).S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_6067)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(y_6068)))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_5781)))))).S("\" fill=\"none\" stroke=\"#e83a4a\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_5781)))))).S("\" stroke-dasharray=\"").V(Call(f1_16, V.Undef, ((V)((0.52 * ToNum(k_5781)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.52 * ToNum(k_5781)))))).S("\"/>").V(Call(el_5791, V.Undef, ((V)(x_6067)), ((V)(y_6068)), ((V)((0.9 * ToNum(k_5781)))), ((V)((0.9 * ToNum(k_5781)))), RG_5789));
q_6065++;
}
}
r_6063++;
}
}
}
if (SEqS(kind_6015, "cookie")) {
{
double j_6069 = 0;
j_6069 = 0D;
while (true) {
if (!((j_6069 < 6D))) break;
double y_6071 = 0;
y_6071 = ((-(0.7 + (j_6069 * 1.05))) * hv_5783);
cn_6023.V(Add(Add(Call(el_5791, V.Undef, ((V)(0D)), ((V)(y_6071)), ((V)((2.7 * ToNum(k_5781)))), ((V)(Max((0.3 * ToNum(k_5781)), (2.7 * eyS_5784)))), ((V)("#b87a3e"))), Call(el_5791, V.Undef, ((V)(0D)), ((V)((y_6071 - (0.3 * hv_5783)))), ((V)((2.6 * ToNum(k_5781)))), ((V)(Max((0.28 * ToNum(k_5781)), (2.6 * eyS_5784)))), ((V)("#dca868")))), InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis6079, int _argc6072, V q_6078, V _a6075, V _a6076, V _a6077, V[] _rest6073) => {
return Call(el_5791, V.Undef, ((V)((((ToNum(q_6078) - 1D) * 1.1) * ToNum(k_5781)))), ((V)(((y_6071 - (0.3 * hv_5783)) + ((((ToNum(q_6078) % 2D) - 0.5) * 0.4) * eyS_5784)))), ((V)((0.28 * ToNum(k_5781)))), ((V)((0.2 * ToNum(k_5781)))), ((V)("#4a2a18")));
}, 1, "", true)), "join", ref _mc6046[482], ((V)("")))));
j_6069++;
}
}
}
if (SEqS(kind_6015, "marsh")) {
{
double r_6080 = 0;
r_6080 = 0D;
while (true) {
if (!((r_6080 < 4D))) break;
{
double q_6082 = 0;
q_6082 = (-1D);
while (true) {
if (!((q_6082 <= 1D))) break;
double x_6084 = 0;
double y_6085 = 0;
x_6084 = ((((q_6082 + ((r_6080 % 2D) * 0.3)) - 0.15) * 1.85) * ToNum(k_5781));
y_6085 = ((-(0.4 + (r_6080 * 1.6))) * hv_5783);
cn_6023.V(Add(Call(rc_5793, V.Undef, ((V)((x_6084 - (0.8 * ToNum(k_5781))))), ((V)((y_6085 - (1.3 * hv_5783)))), ((V)((1.6 * ToNum(k_5781)))), ((V)((1.3 * hv_5783))), ((V)((0.45 * ToNum(k_5781)))), GetIdx(MS_5806, (((r_6080 + q_6082) + 4D) % 4D))), Call(rc_5793, V.Undef, ((V)((x_6084 - (0.8 * ToNum(k_5781))))), ((V)((y_6085 - (1.3 * hv_5783)))), ((V)((1.6 * ToNum(k_5781)))), ((V)((1.3 * hv_5783))), ((V)((0.45 * ToNum(k_5781)))), RG_5789)));
q_6082++;
}
}
r_6080++;
}
}
}
if (Truthy(lol_6021)) {
cn_6023.V(Add(Call(rc_5793, V.Undef, ((V)(((-rx_6017) + (0.3 * ToNum(k_5781))))), ((V)(((-lvl_6020) * 0.45))), ((V)(((2D * rx_6017) - (0.6 * ToNum(k_5781))))), ((V)((lvl_6020 * 0.45))), ((V)((0.6 * ToNum(k_5781)))), ((V)("#f8d0dc"))), InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis6093, int _argc6086, V j_6092, V _a6089, V _a6090, V _a6091, V[] _rest6087) => {
return Call(el_5791, V.Undef, ((V)((((ToNum(Call(R_5785, V.Undef)) - 0.5) * 2D) * (rx_6017 - (0.8 * ToNum(k_5781)))))), ((V)(((-(0.3 + (ToNum(Call(R_5785, V.Undef)) * 0.35))) * lvl_6020))), ((V)((0.35 * ToNum(k_5781)))), ((V)((0.35 * ToNum(k_5781)))), GetIdx(GB_5805, (ToNum(j_6092) % 7D)));
}, 1, "", true)), "join", ref _mc6046[483], ((V)("")))));
}
s_6022 = ((V)(JsStrBuf.Begin().V(s_6022).S(cn_6023.Str).V(Call(rc_5793, V.Undef, ((V)((-rx_6017))), ((V)((-h_6018))), ((V)((2D * rx_6017))), ((V)(h_6018)), ((V)((0.9 * ToNum(k_5781)))), CY_5790, ((V)(" opacity=\"0.7\"")))).V(Call(rc_5793, V.Undef, ((V)(((-rx_6017) * 0.68))), ((V)(((-h_6018) * 0.92))), ((V)((0.5 * ToNum(k_5781)))), ((V)((h_6018 * 0.8))), ((V)((0.25 * ToNum(k_5781)))), ((V)("#ffffff")), ((V)(" opacity=\"0.5\"")))).V(Call(el_5791, V.Undef, ((V)(0D)), ((V)((-h_6018))), ((V)(rx_6017)), ((V)(ery_6019)), ((V)("none")), ((V)(JsStrBuf.Begin().S(" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_5781)))))).S("\" opacity=\"0.7\"").End())))).End()));
if (Truthy(lol_6021)) {
s_6022 = Add(s_6022, InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis6101, int _argc6094, V j_6100, V _a6097, V _a6098, V _a6099, V[] _rest6095) => {
double x_6102 = 0;
double ty_6103 = 0;
V col_6104 = default;
x_6102 = (((ToNum(j_6100) - 1D) * 1.6) * ToNum(k_5781));
ty_6103 = ((-h_6018) - ((2.4 + ((ToNum(j_6100) % 2D) * 1.5)) * hv_5783));
col_6104 = GetK(Arr(((V)("#f04a5a")), ((V)("#f6c040")), ((V)("#7cc8f0"))), j_6100);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((x_6102 * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-lvl_6020) * 0.5))))).S("L").V(Call(f1_16, V.Undef, ((V)(x_6102)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ty_6103)))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.36 * ToNum(k_5781)))))).S("\"/>").V(Call(el_5791, V.Undef, ((V)(x_6102)), ((V)(ty_6103)), ((V)((1.6 * ToNum(k_5781)))), ((V)((1.6 * ToNum(k_5781)))), col_6104)).S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_6102)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(ty_6103)))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.95 * ToNum(k_5781)))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.36 * ToNum(k_5781)))))).S("\" stroke-dasharray=\"").V(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_5781)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_5781)))))).S("\"/>").V(Call(el_5791, V.Undef, ((V)(x_6102)), ((V)(ty_6103)), ((V)((1.6 * ToNum(k_5781)))), ((V)((1.6 * ToNum(k_5781)))), RG_5789)).End()));
return default;
}, 1, "", true)), "join", ref _mc6046[484], ((V)(""))));
} else {
s_6022 = Add(s_6022, Add(Add(Add(Add(Call(rc_5793, V.Undef, ((V)((-rx_6017))), ((V)(((-h_6018) + (0.2 * hv_5783)))), ((V)((2D * rx_6017))), ((V)((0.8 * hv_5783))), ((V)(0D)), ((V)("#f4a0b4"))), Call(el2_5792, V.Undef, ((V)((rx_6017 * 0.55))), ((V)(((-h_6018) + (0.6 * hv_5783)))), ((V)((0.6 * ToNum(k_5781)))), ((V)((0.45 * ToNum(k_5781)))), ((V)("#f08aa0")))), Call(rc_5793, V.Undef, ((V)(((-rx_6017) * 1.04))), ((V)(((-h_6018) - (1.2 * hv_5783)))), ((V)((2.08 * rx_6017))), ((V)((1.2 * hv_5783))), ((V)((0.3 * ToNum(k_5781)))), ((V)("url(#k74v)")))), Call(el_5791, V.Undef, ((V)(0D)), ((V)(((-h_6018) - (1.2 * hv_5783)))), ((V)((rx_6017 * 1.04))), ((V)((ery_6019 * 1.04))), ((V)("#e8c46a")))), Call(el2_5792, V.Undef, ((V)(0D)), ((V)((((-h_6018) - (1.2 * hv_5783)) - (0.7 * ToNum(k_5781))))), ((V)((0.9 * ToNum(k_5781)))), ((V)((0.9 * ToNum(k_5781)))), ((V)("#d8aa4e")))));
}
return s_6022;
return default;
}, 1, "", true);
stand_5808 = Fn((V _arrowThis6115, int _argc6105, V cx_6111, V y0_6112, V cz_6113, V T_6114, V[] _rest6106) => {
MC[] _mc6208 = _mc;
double NK_6116 = 0;
V post_6117 = default;
V pl_6118 = default;
V TI_6119 = default;
V YT_6120 = default;
Tup q0_6121 = default;
V s_6122 = default;
Tup qt_6123 = default;
NK_6116 = 24D;
post_6117 = Fn((V _arrowThis6132, int _argc6124, V ya_6130, V yb_6131, V _a6128, V _a6129, V[] _rest6125) => {
Tup a_6133 = default;
Tup b_6134 = default;
a_6133 = CallT(FP_5259, V.Undef, c_5777, Arr(cx_6111, ya_6130, cz_6113));
b_6134 = CallT(FP_5259, V.Undef, c_5777, Arr(cx_6111, yb_6131, cz_6113));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, a_6133.Get(0))).S(" ").V(Call(f1_16, V.Undef, a_6133.Get(1))).S("L").V(Call(f1_16, V.Undef, b_6134.Get(0))).S(" ").V(Call(f1_16, V.Undef, b_6134.Get(1))).S("\" stroke=\"#a87a2a\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((1.2 * ToNum(k_5781)))))).S("\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(a_6133.Get(0)) - (0.3 * ToNum(k_5781))))))).S(" ").V(Call(f1_16, V.Undef, a_6133.Get(1))).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(b_6134.Get(0)) - (0.3 * ToNum(k_5781))))))).S(" ").V(Call(f1_16, V.Undef, b_6134.Get(1))).S("\" stroke=\"#fff0b8\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_5781)))))).S("\"/>").End()));
return default;
}, 2, "", true);
pl_6118 = Fn((V _arrowThis6143, int _argc6135, V y_6141, V r_6142, V _a6139, V _a6140, V[] _rest6136) => {
Tup q_6144 = default;
V rr_6145 = default;
q_6144 = CallT(FP_5259, V.Undef, c_5777, Arr(cx_6111, y_6141, cz_6113));
rr_6145 = Add(r_6142, ((V)(1.2)));
return Add(Add(Add(Call(el_5791, V.Undef, q_6144.Get(0), Add(q_6144.Get(1), ((V)((0.9 * ToNum(k_5781))))), ((V)((ToNum(rr_6145) * ToNum(k_5781)))), ((V)((ToNum(rr_6145) * eyS_5784))), ((V)("#7a5418"))), Call(el_5791, V.Undef, q_6144.Get(0), q_6144.Get(1), ((V)((ToNum(rr_6145) * ToNum(k_5781)))), ((V)((ToNum(rr_6145) * eyS_5784))), ((V)("url(#k74b)")))), Call(el_5791, V.Undef, q_6144.Get(0), q_6144.Get(1), ((V)((ToNum(r_6142) * ToNum(k_5781)))), ((V)((ToNum(r_6142) * eyS_5784))), ((V)("#fff8f0")))), Call(el_5791, V.Undef, q_6144.Get(0), q_6144.Get(1), ((V)(((ToNum(r_6142) - 0.8) * ToNum(k_5781)))), ((V)(((ToNum(r_6142) - 0.8) * eyS_5784))), ((V)("none")), ((V)(JsStrBuf.Begin().S(" stroke=\"#f2c4cc\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_5781)))))).S("\" stroke-dasharray=\"").V(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_5781)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_5781)))))).S("\"").End()))));
return default;
}, 2, "", true);
TI_6119 = Arr(Arr(Add(y0_6112, ((V)(3D))), ((V)(14D)), ((V)(8D)), cup_5800, ((V)(1D)), ((V)(0.78))), Arr(Add(y0_6112, ((V)(21D))), ((V)(11D)), ((V)(7D)), mac_5802, ((V)((-1D))), ((V)(0.78))), Arr(Add(y0_6112, ((V)(37D))), ((V)(8.5)), ((V)(5D)), Fn((V _arrowThis6153, int _argc6146, V i_6152, V _a6149, V _a6150, V _a6151, V[] _rest6147) => {
return Call(cake_5804, V.Undef, i_6152, ((V)(1D)));
}, 1, "", true), ((V)(1D)), ((V)(0.68))));
YT_6120 = Add(y0_6112, ((V)(51D)));
q0_6121 = CallT(FP_5259, V.Undef, c_5777, Arr(cx_6111, y0_6112, cz_6113));
s_6122 = Add(Add(Call(el_5791, V.Undef, q0_6121.Get(0), Add(q0_6121.Get(1), ((V)((0.6 * ToNum(k_5781))))), ((V)((8D * ToNum(k_5781)))), ((V)((8D * eyS_5784))), ((V)("#5a2a1a")), ((V)(JsStrBuf.Begin().S(" opacity=\"0.22\" filter=\"url(#").V(id_5780).S("f)\"").End()))), Call(el_5791, V.Undef, q0_6121.Get(0), q0_6121.Get(1), ((V)((5D * ToNum(k_5781)))), ((V)((5D * eyS_5784))), ((V)("url(#k74b)")))), Call(post_6117, V.Undef, y0_6112, GetI(GetI(TI_6119, 0), 0)));
InvokeC(TI_6119, "forEach", ref _mc6208[490], Fn((V _arrowThis6174, int _argc6154, V _a6156, V ti_6160, V _a6158, V _a6159, V[] _rest6155) => {
MC[] _mc6190 = _mc;
Tup ctr_6175 = default;
V yN_6176 = default;
JsStrBuf b_6177 = null;
JsStrBuf f_6178 = null;
V y_6163 = default;
V r_6165 = default;
V n_6167 = default;
V it_6169 = default;
V dir_6171 = default;
V ins_6173 = default;
{ V _t6161 = ListOf(_a6156);
{ V _t6162 = GetIdx(_t6161, 0D);
y_6163 = _t6162; }
{ V _t6164 = GetIdx(_t6161, 1D);
r_6165 = _t6164; }
{ V _t6166 = GetIdx(_t6161, 2D);
n_6167 = _t6166; }
{ V _t6168 = GetIdx(_t6161, 3D);
it_6169 = _t6168; }
{ V _t6170 = GetIdx(_t6161, 4D);
dir_6171 = _t6170; }
{ V _t6172 = GetIdx(_t6161, 5D);
ins_6173 = _t6172; }
}
ctr_6175 = CallT(FP_5259, V.Undef, c_5777, Arr(cx_6111, y_6163, cz_6113));
yN_6176 = (LtN(ti_6160, 2D) ? GetI(GetK(TI_6119, Add(ti_6160, ((V)(1D)))), 0) : YT_6120);
b_6177 = JsStrBuf.Local("");
f_6178 = JsStrBuf.Local("");
{
double i_6179 = 0;
i_6179 = 0D;
while (true) {
if (!(Lt(((V)(i_6179)), n_6167))) break;
V pos_6181 = default;
V fr_6182 = default;
V spr_6183 = default;
V mv_6184 = default;
V op_6185 = default;
pos_6181 = Arr();
fr_6182 = Arr();
spr_6183 = Call(it_6169, V.Undef, ((V)(i_6179)));
{
double j_6186 = 0;
j_6186 = 0D;
while (true) {
if (!((j_6186 <= NK_6116))) break;
V a_6188 = default;
Tup q_6189 = default;
a_6188 = Add(((V)((((ToNum(dir_6171) * 2D) * PI_11) * ((i_6179 / ToNum(n_6167)) + (j_6186 / NK_6116))))), ti_6160);
q_6189 = CallT(FP_5259, V.Undef, c_5777, Arr(Add(cx_6111, ((V)(((FdLibm.Sin(ToNum(a_6188)) * ToNum(r_6165)) * ToNum(ins_6173))))), y_6163, Add(cz_6113, ((V)(((FdLibm.Cos(ToNum(a_6188)) * ToNum(r_6165)) * ToNum(ins_6173)))))));
PushC(pos_6181, ref _mc6190[485], ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, q_6189.Get(0))).S(" ").V(Call(f1_16, V.Undef, q_6189.Get(1))).End())));
PushC(fr_6182, ref _mc6190[486], ((V)((Gt(q_6189.Get(1), ctr_6175.Get(1)) ? 1D : 0D))));
j_6186++;
}
}
mv_6184 = ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"").V(InvokeC(pos_6181, "join", ref _mc6190[487], ((V)(";")))).S("\" dur=\"").V(T_6114).S("s\"").V(Call(KT_5261, V.Undef, ((V)(NK_6116)))).S(" repeatCount=\"indefinite\"/>").End()));
op_6185 = Fn((V _arrowThis6198, int _argc6191, V v_6197, V _a6194, V _a6195, V _a6196, V[] _rest6192) => {
MC[] _mc6207 = _mc;
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"opacity\" values=\"").V(InvokeC(InvokeC(fr_6182, "map", ref _mc6207[488], Fn((V _arrowThis6206, int _argc6199, V x_6205, V _a6202, V _a6203, V _a6204, V[] _rest6200) => {
return ((V)((SEq(x_6205, v_6197) ? 1D : 0D)));
}, 1, "", true)), "join", ref _mc6207[489], ((V)(";")))).S("\" dur=\"").V(T_6114).S("s\"").V(Call(KT_5261, V.Undef, ((V)(NK_6116)))).S(" calcMode=\"discrete\" repeatCount=\"indefinite\"/>").End()));
}, 1, "", true);
b_6177.S("<g opacity=\"").N((Truthy(GetI(fr_6182, 0)) ? 0D : 1D)).S("\">").V(Call(op_6185, V.Undef, ((V)(0D)))).S("<g>").V(mv_6184).V(spr_6183).S("</g></g>");
f_6178.S("<g opacity=\"").V(GetI(fr_6182, 0)).S("\">").V(Call(op_6185, V.Undef, ((V)(1D)))).S("<g>").V(mv_6184).V(spr_6183).S("</g></g>");
i_6179++;
}
}
s_6122 = ((V)(JsStrBuf.Begin().V(s_6122).V(Call(pl_6118, V.Undef, y_6163, r_6165)).S(b_6177.Str).V(Call(post_6117, V.Undef, y_6163, yN_6176)).S(f_6178.Str).End()));
return default;
}, 2, "", true));
qt_6123 = CallT(FP_5259, V.Undef, c_5777, Arr(cx_6111, YT_6120, cz_6113));
return ((V)(JsStrBuf.Begin().V(Add(s_6122, Call(pl_6118, V.Undef, YT_6120, ((V)(5.6))))).S("<g transform=\"translate(").V(Call(f1_16, V.Undef, qt_6123.Get(0))).S(" ").V(Call(f1_16, V.Undef, qt_6123.Get(1))).S(")\">").V(Call(cake_5804, V.Undef, ((V)(0D)), ((V)(1.7)))).S("</g>").End()));
return default;
}, 4, "", true);
@out_5809 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5812[494], Fn((V _arrowThis6216, int _argc6209, V sg_6215, V _a6212, V _a6213, V _a6214, V[] _rest6210) => {
MC[] _mc6250 = _mc;
IC[] _ic6227 = _ic;
V x0_6217 = default;
V x1_6218 = default;
V y0_6219 = default;
V y1_6220 = default;
double z0_6221 = 0;
double zb_6222 = 0;
V cp_6223 = default;
JsStrBuf s_6224 = null;
V KS_6225 = default;
{ Tup _t6226 = CallT(sOp_5672, V.Undef, sg_6215).Listed();
x0_6217 = _t6226.Get(0);
x1_6218 = _t6226.Get(1);
}
y0_6219 = GetC(SO_5670, "y0", ref _ic6227[431]);
y1_6220 = GetC(SO_5670, "y1", ref _ic6227[432]);
z0_6221 = (ZS_5666 + 0.02);
zb_6222 = (ZS_5666 - 20D);
cp_6223 = ((V)(JsStrBuf.Begin().V(id_5780).S("c").N((GtN(sg_6215, 0D) ? 1D : 0D)).End()));
defs_5786.S("<clipPath id=\"").V(cp_6223).S("\"><path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x0_6217, y1_6220, ((V)(z0_6221))), Arr(x1_6218, y1_6220, ((V)(z0_6221))), Arr(x1_6218, y0_6219, ((V)(z0_6221))), Arr(x0_6217, y0_6219, ((V)(z0_6221)))))).S("\"/></clipPath>");
s_6224 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(((V)((ToNum(x0_6217) - 8D))), Add(y1_6220, ((V)(8D))), ((V)(zb_6222))), Arr(Add(x1_6218, ((V)(8D))), Add(y1_6220, ((V)(8D))), ((V)(zb_6222))), Arr(Add(x1_6218, ((V)(8D))), ((V)((ToNum(y0_6219) - 8D))), ((V)(zb_6222))), Arr(((V)((ToNum(x0_6217) - 8D))), ((V)((ToNum(y0_6219) - 8D))), ((V)(zb_6222)))))).S("\" fill=\"url(#").V(id_5780).S("w)\"/>").End());
{
double x_6228 = 0;
x_6228 = (ToNum(x0_6217) - 8D);
while (true) {
if (!(Lt(((V)(x_6228)), Add(x1_6218, ((V)(8D)))))) break;
s_6224.S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(((V)(x_6228)), Add(y1_6220, ((V)(8D))), ((V)((zb_6222 + 0.02)))), Arr(((V)((x_6228 + 1D))), Add(y1_6220, ((V)(8D))), ((V)((zb_6222 + 0.02)))), Arr(((V)((x_6228 + 1D))), ((V)((ToNum(y0_6219) - 8D))), ((V)((zb_6222 + 0.02)))), Arr(((V)(x_6228)), ((V)((ToNum(y0_6219) - 8D))), ((V)((zb_6222 + 0.02))))))).S("\" fill=\"#fff4f4\" opacity=\"0.5\"/>");
x_6228 = (x_6228 + 2.6);
}
}
s_6224.V(Call(walls_5796, V.Undef, x0_6217, x1_6218, y0_6219, y1_6220, ((V)(zb_6222)), ((V)(z0_6221)), ((V)("#f2c8d0")))).S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x0_6217, y1_6220, ((V)(zb_6222))), Arr(x1_6218, y1_6220, ((V)(zb_6222))), Arr(x1_6218, y0_6219, ((V)(zb_6222))), Arr(x0_6217, y0_6219, ((V)(zb_6222)))))).S("\" fill=\"url(#").V(id_5780).S("g)\"/>");
KS_6225 = (LtN(sg_6215, 0D) ? Arr(Arr(((V)("gum")), ((V)("lolly"))), Arr(((V)("mint")), ((V)("cookie"))), Arr(((V)("bean")), ((V)("marsh")))) : Arr(Arr(((V)("marsh")), ((V)("gum"))), Arr(((V)("cookie")), ((V)("bean"))), Arr(((V)("lolly")), ((V)("mint")))));
InvokeC(Arr(y0_6219, Add(y0_6219, ((V)(19D))), Add(y0_6219, ((V)(38D)))), "forEach", ref _mc6250[492], Fn((V _arrowThis6238, int _argc6230, V y_6236, V si_6237, V _a6234, V _a6235, V[] _rest6231) => {
MC[] _mc6249 = _mc;
if (Truthy(si_6237)) {
s_6224.S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x0_6217, y_6236, ((V)(zb_6222))), Arr(x1_6218, y_6236, ((V)(zb_6222))), Arr(x1_6218, y_6236, ((V)((z0_6221 - 1D)))), Arr(x0_6217, y_6236, ((V)((z0_6221 - 1D))))))).S("\" fill=\"#eaf6f4\" opacity=\"0.45\"/><path d=\"M").V(Call(P2_5787, V.Undef, Arr(x0_6217, y_6236, ((V)((z0_6221 - 1D)))))).S("L").V(Call(P2_5787, V.Undef, Arr(x1_6218, y_6236, ((V)((z0_6221 - 1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_5781)))))).S("\" opacity=\"0.85\"/>");
}
InvokeC(GetIdx(KS_6225, (2D - ToNum(si_6237))), "forEach", ref _mc6249[491], Fn((V _arrowThis6247, int _argc6239, V kd_6245, V ji_6246, V _a6243, V _a6244, V[] _rest6240) => {
Tup q_6248 = default;
q_6248 = CallT(FP_5259, V.Undef, c_5777, Arr(Add(x0_6217, ((V)(((ToNum(x1_6218) - ToNum(x0_6217)) * (Truthy(ji_6246) ? 0.73 : 0.27))))), y_6236, ((V)((zb_6222 + 9D)))));
s_6224.S("<g transform=\"translate(").V(Call(f1_16, V.Undef, q_6248.Get(0))).S(" ").V(Call(f1_16, V.Undef, q_6248.Get(1))).S(")\">").V(Call(jar_5807, V.Undef, kd_6245)).S("</g>");
return default;
}, 2, "", true));
return default;
}, 2, "", true));
s_6224.V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis6258, int _argc6251, V i_6257, V _a6254, V _a6255, V _a6256, V[] _rest6252) => {
return Call(tw_5795, V.Undef, Call(FP_5259, V.Undef, c_5777, Arr(Add(Add(x0_6217, ((V)(3D))), ((V)((ToNum(Call(R_5785, V.Undef)) * ((ToNum(x1_6218) - ToNum(x0_6217)) - 6D))))), Add(Add(y0_6219, ((V)(6D))), ((V)((ToNum(Call(R_5785, V.Undef)) * ((ToNum(y1_6220) - ToNum(y0_6219)) - 12D))))), ((V)(z0_6221)))), ((V)(1.1)), ((V)((3.4 + (ToNum(i_6257) * 0.7)))), ((V)((-((ToNum(i_6257) * 1.7) + (GtN(sg_6215, 0D) ? 0.9 : 0D))))));
}, 1, "", true)), "join", ref _mc6250[493], ((V)(""))));
s_6224.S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x0_6217, y1_6220, ((V)(z0_6221))), Arr(x1_6218, y1_6220, ((V)(z0_6221))), Arr(x1_6218, y0_6219, ((V)(z0_6221))), Arr(x0_6217, y0_6219, ((V)(z0_6221)))))).S("\" fill=\"#fff6f0\" opacity=\"0.08\"/><path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(Add(x0_6217, ((V)(3D))), y1_6220, ((V)(z0_6221))), Arr(Add(x0_6217, ((V)(7D))), y1_6220, ((V)(z0_6221))), Arr(Add(x0_6217, ((V)(1D))), y0_6219, ((V)(z0_6221))), Arr(((V)((ToNum(x0_6217) - 3D))), y0_6219, ((V)(z0_6221)))))).S("\" fill=\"#ffffff\" opacity=\"0.1\"/><path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(Add(x0_6217, ((V)(9D))), y1_6220, ((V)(z0_6221))), Arr(Add(x0_6217, ((V)(10.4))), y1_6220, ((V)(z0_6221))), Arr(Add(x0_6217, ((V)(4.4))), y0_6219, ((V)(z0_6221))), Arr(Add(x0_6217, ((V)(3D))), y0_6219, ((V)(z0_6221)))))).S("\" fill=\"#ffffff\" opacity=\"0.07\"/>");
@out_5809.S("<g clip-path=\"url(#").V(cp_6223).S(")\">").S(s_6224.Str).S("</g>");
return default;
}, 1, "", true));
{
V x0_6259 = default;
V x1_6260 = default;
V y0_6261 = default;
V yA_6262 = default;
V r_6263 = default;
double z0_6264 = 0;
double zb_6265 = 0;
V cp_6266 = default;
V AR_6267 = default;
JsStrBuf s_6268 = null;
V bz_6269 = default;
Tup kq_6270 = default;
{ V _t6271 = VO_5669;
if (_t6271.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t6271));
{ V _t6272 = Get(_t6271, "x0");
x0_6259 = _t6272; }
{ V _t6273 = Get(_t6271, "x1");
x1_6260 = _t6273; }
{ V _t6274 = Get(_t6271, "y0");
y0_6261 = _t6274; }
{ V _t6275 = Get(_t6271, "yA");
yA_6262 = _t6275; }
{ V _t6276 = Get(_t6271, "r");
r_6263 = _t6276; } }
z0_6264 = (ZC_5667 + 0.02);
zb_6265 = (ZC_5667 - 34D);
cp_6266 = ((V)(JsStrBuf.Begin().V(id_5780).S("cv").End()));
AR_6267 = InvokeC(InvokeC(Arr(Arr(x0_6259, y0_6261, ((V)(z0_6264))), Arr(x1_6260, y0_6261, ((V)(z0_6264))), Arr(x1_6260, yA_6262, ((V)(z0_6264)))), "concat", ref _mc5812[495], Call(rep_18, V.Undef, ((V)(17D)), FnTup((V _arrowThis6284, int _argc6277, V i_6283, V _a6280, V _a6281, V _a6282, V[] _rest6278) => {
double a_6285 = 0;
a_6285 = ((ToNum(i_6283) / 16D) * PI_11);
return new Tup(((V)((ToNum(r_6263) * FdLibm.Cos(a_6285)))), Add(yA_6262, ((V)((ToNum(r_6263) * FdLibm.Sin(a_6285))))), ((V)(z0_6264)));
return default;
}, 1, "", true))), "concat", ref _mc5812[496], Arr(Arr(x0_6259, yA_6262, ((V)(z0_6264)))));
defs_5786.S("<clipPath id=\"").V(cp_6266).S("\"><path d=\"").V(Call(poly_5788, V.Undef, AR_6267)).S("\"/></clipPath>");
s_6268 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(((V)((ToNum(x0_6259) - 12D))), Add(Add(yA_6262, r_6263), ((V)(12D))), ((V)(zb_6265))), Arr(Add(x1_6260, ((V)(12D))), Add(Add(yA_6262, r_6263), ((V)(12D))), ((V)(zb_6265))), Arr(Add(x1_6260, ((V)(12D))), ((V)((ToNum(y0_6261) - 12D))), ((V)(zb_6265))), Arr(((V)((ToNum(x0_6259) - 12D))), ((V)((ToNum(y0_6261) - 12D))), ((V)(zb_6265)))))).S("\" fill=\"url(#").V(id_5780).S("w)\"/>").End());
{
double x_6286 = 0;
x_6286 = (ToNum(x0_6259) - 12D);
while (true) {
if (!(Lt(((V)(x_6286)), Add(x1_6260, ((V)(12D)))))) break;
s_6268.S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(((V)(x_6286)), Add(Add(yA_6262, r_6263), ((V)(12D))), ((V)((zb_6265 + 0.02)))), Arr(((V)((x_6286 + 1.2))), Add(Add(yA_6262, r_6263), ((V)(12D))), ((V)((zb_6265 + 0.02)))), Arr(((V)((x_6286 + 1.2))), ((V)((ToNum(y0_6261) - 12D))), ((V)((zb_6265 + 0.02)))), Arr(((V)(x_6286)), ((V)((ToNum(y0_6261) - 12D))), ((V)((zb_6265 + 0.02))))))).S("\" fill=\"#fff4f4\" opacity=\"0.45\"/>");
x_6286 = (x_6286 + 3D);
}
}
s_6268.V(Call(walls_5796, V.Undef, x0_6259, x1_6260, y0_6261, Add(yA_6262, r_6263), ((V)(zb_6265)), ((V)(z0_6264)), ((V)("#f2c8d0")))).S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x0_6259, Add(yA_6262, r_6263), ((V)(zb_6265))), Arr(x1_6260, Add(yA_6262, r_6263), ((V)(zb_6265))), Arr(x1_6260, y0_6261, ((V)(zb_6265))), Arr(x0_6259, y0_6261, ((V)(zb_6265)))))).S("\" fill=\"url(#").V(id_5780).S("g)\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.75")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>");
s_6268.V(Add(Call(stand_5808, V.Undef, ((V)(0D)), y0_6261, ((V)((ZC_5667 - 17D))), ((V)(48D))), InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6295, int _argc6288, V i_6294, V _a6291, V _a6292, V _a6293, V[] _rest6289) => {
return Call(tw_5795, V.Undef, Call(FP_5259, V.Undef, c_5777, Arr(Add(Add(x0_6259, ((V)(4D))), ((V)((ToNum(Call(R_5785, V.Undef)) * 32D)))), Add(Add(y0_6261, ((V)(10D))), ((V)((ToNum(Call(R_5785, V.Undef)) * 60D)))), ((V)(z0_6264)))), ((V)(1.3)), ((V)((3D + (ToNum(i_6294) * 0.6)))), ((V)(((-ToNum(i_6294)) * 1.3))));
}, 1, "", true)), "join", ref _mc5812[497], ((V)("")))));
s_6268.S("<path d=\"").V(Call(poly_5788, V.Undef, AR_6267)).S("\" fill=\"#fff6f0\" opacity=\"0.07\"/><path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(Add(x0_6259, ((V)(5D))), Add(yA_6262, ((V)(18D))), ((V)(z0_6264))), Arr(Add(x0_6259, ((V)(11D))), Add(yA_6262, ((V)(18D))), ((V)(z0_6264))), Arr(Add(x0_6259, ((V)(3D))), y0_6261, ((V)(z0_6264))), Arr(((V)((ToNum(x0_6259) - 3D))), y0_6261, ((V)(z0_6264)))))).S("\" fill=\"#ffffff\" opacity=\"0.09\"/><path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(Add(x0_6259, ((V)(15D))), Add(yA_6262, ((V)(18D))), ((V)(z0_6264))), Arr(Add(x0_6259, ((V)(17D))), Add(yA_6262, ((V)(18D))), ((V)(z0_6264))), Arr(Add(x0_6259, ((V)(9D))), y0_6261, ((V)(z0_6264))), Arr(Add(x0_6259, ((V)(7D))), y0_6261, ((V)(z0_6264)))))).S("\" fill=\"#ffffff\" opacity=\"0.06\"/>");
@out_5809.S("<g clip-path=\"url(#").V(cp_6266).S(")\">").S(s_6268.Str).S("</g>");
bz_6269 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(AR_6267, "map", ref _mc5812[498], P2_5787), "join", ref _mc5812[499], ((V)("L")))).S("Z").End()));
@out_5809.S("<path d=\"").V(bz_6269).S("\" fill=\"none\" stroke=\"#b8882e\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(k_5781)))))).S("\" stroke-linejoin=\"round\"/><path d=\"").V(bz_6269).S("\" fill=\"none\" stroke=\"#f6dc96\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_5781)))))).S("\" stroke-linejoin=\"round\"/>");
kq_6270 = CallT(FP_5259, V.Undef, c_5777, Arr(((V)(0D)), Add(Add(yA_6262, r_6263), ((V)(0.4))), ((V)((z0_6264 + 0.4)))));
@out_5809.V(Call(el_5791, V.Undef, kq_6270.Get(0), kq_6270.Get(1), ((V)((1.3 * ToNum(k_5781)))), ((V)((1.3 * ToNum(k_5781)))), ((V)("url(#k74b)"))));
}
txt_5810 = Fn((V _arrowThis6307, int _argc6296, V x_6302, V y_6303, V z_6304, V t_6305, V[] _rest6297) => {
IC[] _ic6308 = _ic;
V sz_6306 = default;
sz_6306 = (_argc6296 > 4 ? _rest6297[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_5254, V.Undef, GetC(c_5777, "p", ref _ic6308[433]), Arr(x_6302, y_6303, z_6304), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\"><text text-anchor=\"middle\" font-family=\"Georgia,'Times New Roman',serif\" font-size=\"").V(sz_6306).S("\" fill=\"#8a5a3a\" letter-spacing=\"0.1\">").V(t_6305).S("</text></g>").End()));
}, 5, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc5812[501], Fn((V _arrowThis6316, int _argc6309, V sg_6315, V _a6312, V _a6313, V _a6314, V[] _rest6310) => {
MC[] _mc6326 = _mc;
return InvokeC((LtN(sg_6315, 0D) ? Arr(((V)("COCOA")), ((V)("SPRINKLES")), ((V)("COOKIES"))) : Arr(((V)("FUDGE")), ((V)("MINTS")), ((V)("TOFFEE")))), "forEach", ref _mc6326[500], Fn((V _arrowThis6325, int _argc6317, V t_6323, V i_6324, V _a6321, V _a6322, V[] _rest6318) => {
return ((V)(@out_5809.V(Call(txt_5810, V.Undef, Call(sx_5671, V.Undef, sg_6315), ((V)((((YB_5662 + 3D) + (ToNum(i_6324) * 11.6)) + 7.35))), ((V)((ZS_5666 + 1.3))), t_6323, ((V)(1.25)))).Str));
}, 2, "", true));
}, 1, "", true));
@out_5809.V(Add(Call(txt_5810, V.Undef, ((V)((-11.6))), ((V)((YB_5662 + 17.35))), ((V)((ZC_5667 + 1.3))), ((V)("CAKES")), ((V)(1.4))), Call(txt_5810, V.Undef, ((V)(11.6)), ((V)((YB_5662 + 17.35))), ((V)((ZC_5667 + 1.3))), ((V)("TARTS")), ((V)(1.4)))));
{
double xa_6327 = 0;
double xb_6328 = 0;
double N_6329 = 0;
double yT_6330 = 0;
double yBt_6331 = 0;
double zT_6332 = 0;
double zB_6333 = 0;
double sc_6334 = 0;
JsStrBuf a_6335 = null;
Tup ra_6336 = default;
Tup rb_6337 = default;
xa_6327 = (-28D);
xb_6328 = 28D;
N_6329 = 8D;
yT_6330 = ((YB_5662 + HC_5665) - 1D);
yBt_6331 = ((YB_5662 + HC_5665) - 10D);
zT_6332 = (ZC_5667 + 0.2);
zB_6333 = (ZC_5667 + 8D);
sc_6334 = 2.4;
a_6335 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(((V)((xa_6327 + 2D))), ((V)((yBt_6331 - 0.5))), ((V)((ZC_5667 + 0.05)))), Arr(((V)((xb_6328 - 2D))), ((V)((yBt_6331 - 0.5))), ((V)((ZC_5667 + 0.05)))), Arr(((V)((xb_6328 - 2D))), ((V)((yBt_6331 - 7D))), ((V)((ZC_5667 + 0.05)))), Arr(((V)((xa_6327 + 2D))), ((V)((yBt_6331 - 7D))), ((V)((ZC_5667 + 0.05))))))).S("\" fill=\"#5a2030\" opacity=\"0.16\" filter=\"url(#").V(id_5780).S("f)\"/>").End());
InvokeC(Arr(Arr(((V)(xa_6327)), Call(face_5257, V.Undef, c_5777, ((V)((-1D))), ((V)(0D)))), Arr(((V)(xb_6328)), Call(face_5257, V.Undef, c_5777, ((V)(1D)), ((V)(0D))))), "forEach", ref _mc5812[502], Fn((V _arrowThis6349, int _argc6338, V _a6340, V _a6341, V _a6342, V _a6343, V[] _rest6339) => {
V x_6346 = default;
V fv_6348 = default;
{ V _t6344 = ListOf(_a6340);
{ V _t6345 = GetIdx(_t6344, 0D);
x_6346 = _t6345; }
{ V _t6347 = GetIdx(_t6344, 1D);
fv_6348 = _t6347; }
}
if (GtN(fv_6348, 0D)) {
a_6335.S("<path d=\"").V(Call(poly_5788, V.Undef, Arr(Arr(x_6346, ((V)(yT_6330)), ((V)(zT_6332))), Arr(x_6346, ((V)(yBt_6331)), ((V)(zB_6333))), Arr(x_6346, ((V)(yBt_6331)), ((V)(zT_6332)))))).S("\" fill=\"").V(Call(shade_10, V.Undef, PK_5659, ((V)(0.8)))).S("\"/>");
}
return default;
}, 1, "", true));
{
double i_6350 = 0;
i_6350 = 0D;
while (true) {
if (!((i_6350 < N_6329))) break;
double u0_6352 = 0;
double u1_6353 = 0;
V col_6354 = default;
V d_6355 = default;
u0_6352 = (xa_6327 + (((xb_6328 - xa_6327) * i_6350) / N_6329));
u1_6353 = (xa_6327 + (((xb_6328 - xa_6327) * (i_6350 + 1D)) / N_6329));
col_6354 = (NumTruthy((i_6350 % 2D)) ? ((V)("#fff7ec")) : PK_5659);
d_6355 = Call(poly_5788, V.Undef, InvokeC(Arr(Arr(((V)(u0_6352)), ((V)(yT_6330)), ((V)(zT_6332))), Arr(((V)(u1_6353)), ((V)(yT_6330)), ((V)(zT_6332)))), "concat", ref _mc5812[503], Call(rep_18, V.Undef, ((V)(9D)), FnTup((V _arrowThis6363, int _argc6356, V j_6362, V _a6359, V _a6360, V _a6361, V[] _rest6357) => {
double t_6364 = 0;
t_6364 = ((ToNum(j_6362) / 8D) * PI_11);
return new Tup(((V)((u1_6353 - ((u1_6353 - u0_6352) * (0.5 - (0.5 * FdLibm.Cos(t_6364))))))), ((V)((yBt_6331 - (FdLibm.Sin(t_6364) * sc_6334)))), ((V)(zB_6333)));
return default;
}, 1, "", true))));
a_6335.S("<path d=\"").V(d_6355).S("\" fill=\"").V(col_6354).S("\"/><path d=\"").V(d_6355).S("\" fill=\"url(#").V(id_5780).S("a)\"/>");
i_6350++;
}
}
a_6335.S("<path d=\"M").V(Call(P2_5787, V.Undef, Arr(((V)(xa_6327)), ((V)(yBt_6331)), ((V)(zB_6333))))).S("L").V(Call(P2_5787, V.Undef, Arr(((V)(xb_6328)), ((V)(yBt_6331)), ((V)(zB_6333))))).S("\" stroke=\"#e890a4\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_5781)))))).S("\" opacity=\"0.7\"/>");
ra_6336 = CallT(FP_5259, V.Undef, c_5777, Arr(((V)((xa_6327 - 1.2))), ((V)(yT_6330)), ((V)((zT_6332 + 0.3)))));
rb_6337 = CallT(FP_5259, V.Undef, c_5777, Arr(((V)((xb_6328 + 1.2))), ((V)(yT_6330)), ((V)((zT_6332 + 0.3)))));
a_6335.S("<path d=\"M").V(Call(f1_16, V.Undef, ra_6336.Get(0))).S(" ").V(Call(f1_16, V.Undef, ra_6336.Get(1))).S("L").V(Call(f1_16, V.Undef, rb_6337.Get(0))).S(" ").V(Call(f1_16, V.Undef, rb_6337.Get(1))).S("\" stroke=\"#b8882e\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(k_5781)))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(f1_16, V.Undef, ra_6336.Get(0))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(ra_6336.Get(1)) - (0.3 * ToNum(k_5781))))))).S("L").V(Call(f1_16, V.Undef, rb_6337.Get(0))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(rb_6337.Get(1)) - (0.3 * ToNum(k_5781))))))).S("\" stroke=\"#fff0b8\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_5781)))))).S("\" opacity=\"0.8\"/>").V(Call(el_5791, V.Undef, ra_6336.Get(0), ra_6336.Get(1), ((V)((1D * ToNum(k_5781)))), ((V)((1D * ToNum(k_5781)))), ((V)("url(#k74b)")))).V(Call(el_5791, V.Undef, rb_6337.Get(0), rb_6337.Get(1), ((V)((1D * ToNum(k_5781)))), ((V)((1D * ToNum(k_5781)))), ((V)("url(#k74b)"))));
@out_5809.S(a_6335.Str);
}
return Lit(ref _sh[268], _ln[268], ((V)(defs_5786.Str)), ((V)(@out_5809.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic1450[434]);
}
{
V sp3_6365 = default;
V xe_6366 = default;
V SERIF_6367 = default;
V HAND_6368 = default;
V SANS_6369 = default;
V shW_6370 = default;
V sHook_6371 = default;
sp3_6365 = Fn((V _arrowThis6382, int _argc6372, V C_6378, V q_6379, V r_6380, V col_6381, V[] _rest6373) => {
MC[] _mc6384 = _mc;
IC[] _ic6385 = _ic;
V c_6383 = default;
c_6383 = InvokeC(C_6378, "P", ref _mc6384[504], q_6379);
return ((V)(JsStrBuf.Begin().V(InvokeC(H_12, "sph", ref _mc6384[505], C_6378, q_6379, r_6380, col_6381)).S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetI(c_6383, 0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetI(c_6383, 1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_6380) * ToNum(GetC(C_6378, "k", ref _ic6385[435]))))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_6381, ((V)(0.4)))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(GetC(C_6378, "k", ref _ic6385[436]))))))), "\" opacity=\"0.7\"/>")).End()));
return default;
}, 4, "", true);
xe_6366 = Fn((V _arrowThis6393, int _argc6386, V s_6392, V _a6389, V _a6390, V _a6391, V[] _rest6387) => {
MC[] _mc6394 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(((V)(ToStrS(s_6392))), "replace", ref _mc6394[506], NewRegExp(RX5, "&", "g"), ((V)("&amp;"))), "replace", ref _mc6394[507], NewRegExp(RX4, "<", "g"), ((V)("&lt;"))), "replace", ref _mc6394[508], NewRegExp(RX3, ">", "g"), ((V)("&gt;"))), "replace", ref _mc6394[509], NewRegExp(RX2, "\"", "g"), ((V)("&quot;")));
}, 1, "", true);
SERIF_6367 = ((V)("Georgia,'Times New Roman',serif"));
HAND_6368 = ((V)("'Segoe Print','Comic Sans MS','Marker Felt',cursive"));
SANS_6369 = ((V)("Arial,Helvetica,sans-serif"));
shW_6370 = Fn((V _arrowThis6408, int _argc6395, V C_6401, V x_6402, V y_6403, V w_6404, V[] _rest6396) => {
V h_6405 = default;
V rx_6406 = default;
V op_6407 = default;
h_6405 = (_argc6395 > 4 ? _rest6396[0] : V.Undef);
rx_6406 = (_argc6395 > 5 ? _rest6396[1] : V.Undef);
op_6407 = (_argc6395 > 6 ? _rest6396[2] : V.Undef);
return Call(WD_4358, V.Undef, C_6401, Add(x_6402, ((V)(1.4))), ((V)((ToNum(y_6403) - 2.2))), ((V)(0.05)), ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_16, V.Undef, w_6404)), "\" height=\"", ToStr(Call(f1_16, V.Undef, h_6405)), "\" rx=\"", ToStr((rx_6406 is var _t6409 && Truthy(_t6409) ? _t6409 : ((V)(1D)))), "\" fill=\"#000000\" opacity=\"", ToStr((op_6407 is var _t6410 && Truthy(_t6410) ? _t6410 : ((V)(0.3)))), "\" filter=\"url(#m10b3)\"/>"))));
}, 7, "", true);
sHook_6371 = Fn((V _arrowThis6423, int _argc6411, V C_6417, V x_6418, V yT_6419, V z_6420, V[] _rest6412) => {
V sc_6421 = default;
V col_6422 = default;
sc_6421 = (_argc6411 > 4 ? _rest6412[0] : V.Undef);
col_6422 = (_argc6411 > 5 ? _rest6412[1] : V.Undef);
return Call(WD_4358, V.Undef, C_6417, x_6418, yT_6419, z_6420, ((V)(string.Concat("<g transform=\"scale(", ToStr(sc_6421), ")\"><path d=\"M-1.2 1.4C-1.2 -0.4 1.2 -0.4 1.2 1.2V3.6C1.2 5.8 -1.2 5.8 -1.2 4.2\" stroke=\"", ToStr(col_6422), "\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-0.9 1.2C-0.9 0 0.9 0 0.9 1\" stroke=\"#ffffff\" stroke-width=\"0.15\" fill=\"none\" opacity=\"0.4\"/></g>"))));
}, 6, "", true);
SetC(N_70, "menus27", Fn((V _arrowThis6431, int _argc6424, V S_6430, V _a6427, V _a6428, V _a6429, V[] _rest6425) => {
IC[] _ic6632 = _ic;
V D_6432 = default;
D_6432 = Lit(ref _sh[270], _ln[270], ((V)(86D)), ((V)(12D)), ((V)("wall")), ((V)(44D)), Fn((V _arrowThis6439, int _argc6433, V _a6435, V _a6436, V _a6437, V _a6438, V[] _rest6434) => {
return Arr();
}, 0, "build", true));
SetC(D_6432, "fx", Fn((V _arrowThis6447, int _argc6440, V ctx_6446, V _a6443, V _a6444, V _a6445, V[] _rest6441) => {
MC[] _mc6545 = _mc;
IC[] _ic6469 = _ic;
V C_6448 = default;
V R_6449 = default;
V k_6450 = default;
double RY_6451 = 0;
double RZ_6452 = 0;
double RR_6453 = 0;
V ln_6454 = default;
V pr_6455 = default;
V paper_6456 = default;
V pin_6457 = default;
V s_6458 = default;
V A_6459 = default;
V B_6460 = default;
V Cf_6461 = default;
V Dc_6462 = default;
V rollCap_6463 = default;
V flw_6464 = default;
double SW_6465 = 0;
double SHh_6466 = 0;
V tear_6467 = default;
V sh_6468 = default;
C_6448 = Call(camW_4353, V.Undef, ctx_6446);
R_6449 = Call(rng_13, V.Undef, ((V)("menus27")));
k_6450 = GetC(C_6448, "k", ref _ic6469[437]);
RY_6451 = 6D;
RZ_6452 = 6.4;
RR_6453 = 5.2;
Call(ext_4359, V.Undef, C_6448, Arr(Arr(((V)((-44D))), ((V)(50D)), ((V)(0D))), Arr(((V)(44D)), ((V)((-17D))), ((V)(0D))), Arr(((V)(44D)), ((V)((-17D))), ((V)(12D)))));
ln_6454 = Fn((V _arrowThis6482, int _argc6470, V x_6476, V y_6477, V w_6478, V n_6479, V[] _rest6471) => {
MC[] _mc6492 = _mc;
V dy_6480 = default;
V col_6481 = default;
dy_6480 = (_argc6470 > 4 ? _rest6471[0] : V.Undef);
col_6481 = (_argc6470 > 5 ? _rest6471[1] : V.Undef);
return InvokeC(Call(rep_18, V.Undef, n_6479, Fn((V _arrowThis6490, int _argc6483, V i_6489, V _a6486, V _a6487, V _a6488, V[] _rest6484) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, x_6476)), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(y_6477, ((V)((ToNum(i_6489) * ToNum(dy_6480))))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_6478) * (0.5 + (ToNum(Call(R_6449, V.Undef)) * 0.5))))))), "\" height=\"0.42\" fill=\"", ToStr((col_6481 is var _t6491 && Truthy(_t6491) ? _t6491 : ((V)("#3a3430")))), "\" opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _mc6492[510], ((V)("")));
}, 6, "", true);
pr_6455 = Fn((V _arrowThis6503, int _argc6493, V x_6499, V y_6500, V n_6501, V dy_6502, V[] _rest6494) => {
MC[] _mc6512 = _mc;
return InvokeC(Call(rep_18, V.Undef, n_6501, Fn((V _arrowThis6511, int _argc6504, V i_6510, V _a6507, V _a6508, V _a6509, V[] _rest6505) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, x_6499)), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(y_6500, ((V)((ToNum(i_6510) * ToNum(dy_6502))))))), "\" width=\"1.8\" height=\"0.42\" fill=\"#3a3430\" opacity=\"0.65\"/>")));
}, 1, "", true)), "join", ref _mc6512[511], ((V)("")));
}, 4, "", true);
paper_6456 = Fn((V _arrowThis6526, int _argc6513, V x_6519, V y_6520, V z_6521, V w_6522, V[] _rest6514) => {
V h_6523 = default;
V rot_6524 = default;
V body_6525 = default;
h_6523 = (_argc6513 > 4 ? _rest6514[0] : V.Undef);
rot_6524 = (_argc6513 > 5 ? _rest6514[1] : V.Undef);
body_6525 = (_argc6513 > 6 ? _rest6514[2] : V.Undef);
return Call(WD_4358, V.Undef, C_6448, x_6519, y_6520, z_6521, ((V)(string.Concat("<g transform=\"rotate(", ToStr(rot_6524), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_6522) / 2D))))), " 0)\"><rect x=\"0.5\" y=\"0.9\" width=\"", ToStr(w_6522), "\" height=\"", ToStr(h_6523), "\" fill=\"#000000\" opacity=\"0.22\" filter=\"url(#m12b1)\"/>", ToStr(body_6525), "</g>"))));
}, 7, "", true);
pin_6457 = Fn((V _arrowThis6536, int _argc6527, V x_6533, V y_6534, V col_6535, V _a6532, V[] _rest6528) => {
return Add(Add(Call(cyl3_4357, V.Undef, C_6448, Arr(x_6533, y_6534, ((V)(0.2))), Arr(x_6533, y_6534, ((V)(0.9))), ((V)(0.22)), ((V)("#c8ccd0")), Lit(ref _sh[271], _ln[271], ((V)(8D)))), Call(cyl3_4357, V.Undef, C_6448, Arr(x_6533, y_6534, ((V)(0.9))), Arr(x_6533, y_6534, ((V)(2D))), ((V)(0.95)), col_6535, Lit(ref _sh[272], _ln[272], ((V)(14D)), ((V)("gloss")), ((V)(0.7))))), Call(sp3_6365, V.Undef, C_6448, Arr(x_6533, y_6534, ((V)(2.3))), ((V)(0.85)), col_6535));
}, 3, "", true);
s_6458 = Call(WD_4358, V.Undef, C_6448, ((V)((-34D))), ((V)(33D)), ((V)(0.04)), ((V)("<circle r=\"0.35\" fill=\"#3a3028\" opacity=\"0.6\"/><circle cx=\"0.7\" cy=\"0.5\" r=\"0.6\" fill=\"#000000\" opacity=\"0.06\"/>")));
A_6459 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"22\" height=\"30\" fill=\"#f8f4ea\"/><rect width=\"22\" height=\"7\" fill=\"#c8302a\"/><text x=\"11\" y=\"4.2\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6367), "\" font-weight=\"700\" font-size=\"3\" fill=\"#fff6e0\">TONY'S</text><text x=\"11\" y=\"6.3\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-weight=\"700\" font-size=\"1.5\" fill=\"#ffe08a\" letter-spacing=\"0.3\">PIZZA \u00b7 SUBS</text>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis6544, int _argc6537, V i_6543, V _a6540, V _a6541, V _a6542, V[] _rest6538) => {
return ((V)(string.Concat("<rect x=\"", NumStr((ToNum(i_6543) * 2D)), "\" y=\"7\" width=\"1\" height=\"1\" fill=\"#2f7a3a\"/><rect x=\"", NumStr(((ToNum(i_6543) * 2D) + 1D)), "\" y=\"7\" width=\"1\" height=\"1\" fill=\"#ffffff\"/>")));
}, 1, "", true)), "join", ref _mc6545[512], ((V)("")))).S("<circle cx=\"6.5\" cy=\"13\" r=\"3.6\" fill=\"#e0a040\"/><circle cx=\"6.5\" cy=\"13\" r=\"3\" fill=\"#d84a2a\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis6553, int _argc6546, V i_6552, V _a6549, V _a6550, V _a6551, V[] _rest6547) => {
double a_6554 = 0;
a_6554 = (((ToNum(i_6552) / 6D) * PI_11) * 2D);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((6.5 + (FdLibm.Cos(a_6554) * 1.7)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((13D + (FdLibm.Sin(a_6554) * 1.7)))))), "\" r=\"0.55\" fill=\"#9a2018\"/>")));
return default;
}, 1, "", true)), "join", ref _mc6545[513], ((V)("")))).S("<circle cx=\"6.5\" cy=\"13\" r=\"0.7\" fill=\"#f6e0a0\"/>").V(Call(ln_6454, V.Undef, ((V)(11.5)), ((V)(10.5)), ((V)(8D)), ((V)(5D)), ((V)(1.4)))).V(Call(ln_6454, V.Undef, ((V)(2D)), ((V)(18.5)), ((V)(14D)), ((V)(8D)), ((V)(1.3)))).V(Call(pr_6455, V.Undef, ((V)(18.2)), ((V)(18.5)), ((V)(8D)), ((V)(1.3)))).S("<rect x=\"7.33\" width=\"7.34\" height=\"30\" fill=\"#000000\" opacity=\"0.05\"/><path d=\"M7.33 0V30M14.67 0V30\" stroke=\"#c8bca4\" stroke-width=\"0.25\"/>").S("<ellipse cx=\"16\" cy=\"24\" rx=\"3.4\" ry=\"2.4\" fill=\"#d89a3a\" opacity=\"0.3\"/><ellipse cx=\"16.6\" cy=\"24.4\" rx=\"2\" ry=\"1.4\" fill=\"#c88a2a\" opacity=\"0.25\"/>").S(string.Concat("<text x=\"11\" y=\"28.6\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-weight=\"700\" font-size=\"1.5\" fill=\"#c8302a\">555-0142</text>")).End()));
s_6458 = Add(s_6458, Call(paper_6456, V.Undef, ((V)((-41D))), ((V)(46D)), ((V)(0.1)), ((V)(22D)), ((V)(30D)), ((V)((-3D))), A_6459));
B_6460 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"20\" height=\"27\" fill=\"#c42a24\"/><rect x=\"1\" y=\"1\" width=\"18\" height=\"25\" fill=\"none\" stroke=\"#e8c050\" stroke-width=\"0.4\"/><rect x=\"2\" y=\"7.4\" width=\"16\" height=\"17.4\" fill=\"#fbf2dc\"/>", "")).S(string.Concat("<text x=\"10\" y=\"4.4\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6367), "\" font-weight=\"700\" font-size=\"2.8\" fill=\"#f4d060\">GOLDEN WOK</text><text x=\"10\" y=\"6.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"1.2\" fill=\"#f8e0a0\" letter-spacing=\"0.2\">FREE DELIVERY</text>")).S("<path d=\"M13.2 9.4h4.2l-0.6 4.2h-3z\" fill=\"#ffffff\" stroke=\"#8a2a20\" stroke-width=\"0.2\"/><path d=\"M14.4 9.4q0.9 -1.6 1.8 0\" stroke=\"#8a2a20\" stroke-width=\"0.2\" fill=\"none\"/>").V(Call(ln_6454, V.Undef, ((V)(3D)), ((V)(9.4)), ((V)(9D)), ((V)(4D)), ((V)(1.2)))).V(Call(ln_6454, V.Undef, ((V)(3D)), ((V)(15D)), ((V)(11D)), ((V)(7D)), ((V)(1.3)))).V(Call(pr_6455, V.Undef, ((V)(15.4)), ((V)(15D)), ((V)(7D)), ((V)(1.3)))).S(string.Concat("<text x=\"10\" y=\"25.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-weight=\"700\" font-size=\"1.3\" fill=\"#f4d060\">LUNCH SPECIAL #7</text>")).End()));
s_6458 = Add(s_6458, Call(paper_6456, V.Undef, ((V)((-19D))), ((V)(47D)), ((V)(0.15)), ((V)(20D)), ((V)(27D)), ((V)(4D)), B_6460));
Cf_6461 = ((V)(JsStrBuf.Begin().S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-0.6 9 0;0.8 9 0;-0.6 9 0")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "<rect width=\"18\" height=\"16.4\" fill=\"#f6d84a\"/><text x=\"9\" y=\"4.6\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6368), "\" font-weight=\"700\" font-size=\"3.3\" fill=\"#2f7a3a\">Taco Loco</text>")).S("<path d=\"M4 12a5 5 0 0 1 10 0z\" fill=\"#e8b040\" stroke=\"#b07a20\" stroke-width=\"0.3\"/><path d=\"M5 11.6q1 -2.4 2 -1.2q1 -2 2 -0.4q1 -1.8 2.2 0q0.8 -1 1.8 1.6\" fill=\"#6ab04a\"/><circle cx=\"7.2\" cy=\"10.4\" r=\"0.6\" fill=\"#d84a2a\"/><circle cx=\"10.6\" cy=\"10.2\" r=\"0.6\" fill=\"#d84a2a\"/>").V(Call(ln_6454, V.Undef, ((V)(2.4)), ((V)(13.4)), ((V)(13D)), ((V)(2D)), ((V)(1.2)), ((V)("#2a3a20")))).S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("0 0 16.4;4 0 16.4;-1 0 16.4;0 0 16.4")), ((V)(5.2)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(3D))))), "<path d=\"M0 16.4H18V21.4L16.6 22L15 21.3L13 22H0Z\" fill=\"#f8e070\"/><path d=\"M0 16.5H18\" stroke=\"#3a3020\" stroke-width=\"0.2\" stroke-dasharray=\"0.6 0.4\"/><text x=\"9\" y=\"19.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-weight=\"700\" font-size=\"1.9\" fill=\"#c83a2a\">$2 OFF</text><text x=\"9\" y=\"21\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"0.9\" fill=\"#3a3020\">any 3 tacos \u00b7 Tue only</text></g>")).S("<rect x=\"5\" y=\"-1.4\" width=\"8\" height=\"3\" fill=\"#f2eedc\" opacity=\"0.6\" transform=\"rotate(-4 9 0)\"/><path d=\"M5.2 -1.2v2.8M12.8 -1.6v2.8\" stroke=\"#ffffff\" stroke-width=\"0.15\" opacity=\"0.7\"/></g>").End()));
s_6458 = Add(s_6458, Call(paper_6456, V.Undef, ((V)((-1D))), ((V)(42D)), ((V)(0.2)), ((V)(18D)), ((V)(16.4)), ((V)((-5D))), Cf_6461));
Dc_6462 = ((V)(string.Concat("<rect width=\"14\" height=\"9\" fill=\"#fff8ee\"/><rect x=\"0.4\" y=\"0.4\" width=\"13.2\" height=\"8.2\" fill=\"none\" stroke=\"#c83a2a\" stroke-width=\"0.3\" stroke-dasharray=\"0.8 0.5\"/><text x=\"7\" y=\"3.4\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6367), "\" font-weight=\"700\" font-size=\"1.8\" fill=\"#6a3a1a\">BURGER BARN</text><text x=\"7\" y=\"6.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-weight=\"700\" font-size=\"2.2\" fill=\"#c83a2a\">2 for $5</text><path d=\"M10 7.6l2.6 -1\" stroke=\"#8a6a4a\" stroke-width=\"0.2\" opacity=\"0.5\"/>")));
s_6458 = Add(s_6458, Call(paper_6456, V.Undef, ((V)(19D)), ((V)(45D)), ((V)(0.25)), ((V)(14D)), ((V)(9D)), ((V)(7D)), Dc_6462));
s_6458 = Add(s_6458, Call(paper_6456, V.Undef, ((V)(25D)), ((V)(33D)), ((V)(0.3)), ((V)(9D)), ((V)(9D)), ((V)((-4D))), ((V)(string.Concat("<rect width=\"9\" height=\"9\" fill=\"#f6a8c4\"/><rect width=\"9\" height=\"1.6\" fill=\"#e890b0\"/><text x=\"4.5\" y=\"4.6\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6368), "\" font-size=\"1.7\" fill=\"#3a2a6a\">pizza</text><text x=\"4.5\" y=\"7\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6368), "\" font-weight=\"700\" font-size=\"2\" fill=\"#3a2a6a\">Fri!</text>")))));
s_6458 = Add(s_6458, Add(Add(Call(pin_6457, V.Undef, ((V)((-30D))), ((V)(44.4)), ((V)("#d83a2a"))), Call(pin_6457, V.Undef, ((V)((-8.6))), ((V)(45.4)), ((V)("#2f6ad0")))), Call(pin_6457, V.Undef, ((V)(26D)), ((V)(43.4)), ((V)("#3aa050")))));
s_6458 = Add(s_6458, Call(shW_6370, V.Undef, C_6448, ((V)((-19D))), ((V)((RY_6451 + 4D))), ((V)(38D)), ((V)(10D)), ((V)(4D)), ((V)(0.2))));
InvokeC(Arr(((V)((-21D))), ((V)(21D))), "forEach", ref _mc6545[514], Fn((V _arrowThis6562, int _argc6555, V x_6561, V _a6558, V _a6559, V _a6560, V[] _rest6556) => {
s_6458 = Add(s_6458, Add(Add(Call(box3_4356, V.Undef, C_6448, Lit(ref _sh[274], _ln[274], Arr(x_6561, ((V)((RY_6451 - 5D))), ((V)(0.6))), ((V)(3.6)), ((V)(9D)), ((V)(1.2)), ((V)("#eceae0")), ((V)(0.6)), (GtN(x_6561, 0D) ? Lit(ref _sh[273], _ln[273], ((V)("<path d=\"M0.6 2.6L1.6 4.2L1.2 5.4L2.4 7\" stroke=\"#7a766e\" stroke-width=\"0.2\" fill=\"none\"/>"))) : V.Null))), Call(cyl3_4357, V.Undef, C_6448, Arr(x_6561, ((V)((RY_6451 - 7.4))), ((V)(1.2))), Arr(x_6561, ((V)((RY_6451 - 7.4))), ((V)(1.5))), ((V)(0.5)), ((V)("#b8bcc0")), Lit(ref _sh[275], _ln[275], ((V)(10D))))), Call(box3_4356, V.Undef, C_6448, Lit(ref _sh[276], _ln[276], Arr(x_6561, ((V)((RY_6451 - 1.3))), ((V)(3.8))), ((V)(2.2)), ((V)(2.6)), ((V)(5.2)), ((V)("#eceae0")), ((V)(0.4))))));
return default;
}, 1, "", true));
s_6458 = Add(s_6458, Call(box3_4356, V.Undef, C_6448, Lit(ref _sh[278], _ln[278], Arr(((V)(21D)), ((V)((RY_6451 - 1.6))), ((V)(3.6))), ((V)(2.7)), ((V)(3.2)), ((V)(4.2)), ((V)("#9ea1a6")), ((V)(0.3)), Lit(ref _sh[277], _ln[277], ((V)("<path d=\"M0.2 0.8L2.4 1.2M0.3 2.2L2.5 1.9\" stroke=\"#ffffff\" stroke-width=\"0.15\" opacity=\"0.5\"/>")), ((V)("<path d=\"M0.4 0.6L2.2 1.4M0.3 2.8L2.4 2.4\" stroke=\"#6a6c70\" stroke-width=\"0.15\"/>"))))));
s_6458 = Add(s_6458, Call(cyl3_4357, V.Undef, C_6448, Arr(((V)((-21D))), ((V)(RY_6451)), ((V)(RZ_6452))), Arr(((V)(21D)), ((V)(RY_6451)), ((V)(RZ_6452))), ((V)(0.55)), ((V)("#d8d6cc")), Lit(ref _sh[279], _ln[279], ((V)(10D)))));
rollCap_6463 = Fn((V _arrowThis6570, int _argc6563, V cr_6569, V _a6566, V _a6567, V _a6568, V[] _rest6564) => {
MC[] _mc6579 = _mc;
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, cr_6569)), "\" fill=\"#f2efe6\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis6578, int _argc6571, V i_6577, V _a6574, V _a6575, V _a6576, V[] _rest6572) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6569) * (0.36 + (ToNum(i_6577) * 0.12))))))), "\" fill=\"none\" stroke=\"#d6d0c2\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6569) * 0.015))))), "\"/>")));
}, 1, "", true)), "join", ref _mc6579[515], ((V)("")))).S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6569) * 0.3))))), "\" fill=\"#b88a58\"/><circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6569) * 0.23))))), "\" fill=\"#4a3628\"/>")).End()));
}, 1, "", true);
s_6458 = Add(s_6458, Call(cyl3_4357, V.Undef, C_6448, Arr(((V)((-18.4))), ((V)(RY_6451)), ((V)(RZ_6452))), Arr(((V)(18.4)), ((V)(RY_6451)), ((V)(RZ_6452))), ((V)(RR_6453)), ((V)("#f8f6f0")), Lit(ref _sh[280], _ln[280], ((V)(30D)), ((V)("#f0ede4")), rollCap_6463)));
flw_6464 = Fn((V _arrowThis6589, int _argc6580, V x_6586, V y_6587, V sc_6588, V _a6585, V[] _rest6581) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_16, V.Undef, x_6586)), " ", ToStr(Call(f1_16, V.Undef, y_6587)), ") scale(", ToStr(Call(f1_16, V.Undef, sc_6588)), ")\"><circle cx=\"-0.35\" r=\"0.3\" fill=\"#8aa6d8\"/><circle cx=\"0.35\" r=\"0.3\" fill=\"#8aa6d8\"/><circle cy=\"-0.35\" r=\"0.3\" fill=\"#8aa6d8\"/><circle cy=\"0.35\" r=\"0.3\" fill=\"#8aa6d8\"/><circle r=\"0.22\" fill=\"#f2d04a\"/></g>")));
}, 3, "", true);
s_6458 = Add(s_6458, InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis6596, int _argc6590, V _a6592, V _a6593, V _a6594, V _a6595, V[] _rest6591) => {
MC[] _mc6600 = _mc;
double x_6597 = 0;
double a_6598 = 0;
V p_6599 = default;
x_6597 = ((-17D) + (ToNum(Call(R_6449, V.Undef)) * 34D));
a_6598 = ((ToNum(Call(R_6449, V.Undef)) - 0.3) * 1.8);
p_6599 = InvokeC(C_6448, "P", ref _mc6600[516], Arr(((V)(x_6597)), ((V)((RY_6451 + (RR_6453 * FdLibm.Sin(a_6598))))), ((V)((RZ_6452 + (RR_6453 * FdLibm.Cos(a_6598)))))));
return Call(flw_6464, V.Undef, GetI(p_6599, 0), GetI(p_6599, 1), ((V)((ToNum(k_6450) * (0.5 + (0.5 * FdLibm.Cos(a_6598)))))));
return default;
}, 0, "", true)), "join", ref _mc6545[517], ((V)(""))));
s_6458 = Add(s_6458, Call(line3_4363, V.Undef, C_6448, Arr(Arr(((V)((-18.4))), ((V)((RY_6451 + (RR_6453 * FdLibm.Sin(1D))))), ((V)((RZ_6452 + (RR_6453 * FdLibm.Cos(1D)))))), Arr(((V)(18.4)), ((V)((RY_6451 + (RR_6453 * FdLibm.Sin(1D))))), ((V)((RZ_6452 + (RR_6453 * FdLibm.Cos(1D))))))), ((V)(0.14)), ((V)("#c8c2b4")), ((V)(string.Concat("stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_6450)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_6450)))))), "\"")))));
SW_6465 = 36.8;
SHh_6466 = 19D;
tear_6467 = Call(rep_18, V.Undef, ((V)(13D)), FnTup((V _arrowThis6608, int _argc6601, V i_6607, V _a6604, V _a6605, V _a6606, V[] _rest6602) => {
return new Tup(((V)((SW_6465 - ((ToNum(i_6607) * SW_6465) / 12D)))), ((V)(((SHh_6466 + (NumTruthy((ToNum(i_6607) % 2D)) ? 0.9 : 0D)) + (ToNum(Call(R_6449, V.Undef)) * 0.7)))));
}, 1, "", true));
sh_6468 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M0 0H", NumStr(SW_6465), ToStr(InvokeC(InvokeC(tear_6467, "map", ref _mc6545[518], Fn((V _arrowThis6616, int _argc6609, V p_6615, V _a6612, V _a6613, V _a6614, V[] _rest6610) => {
return ((V)(JsStrBuf.Begin().S("L").V(Call(f1_16, V.Undef, GetI(p_6615, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(p_6615, 1))).End()));
}, 1, "", true)), "join", ref _mc6545[519], ((V)("")))), "Z\" fill=\"#faf8f2\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(60D)), Fn((V _arrowThis6624, int _argc6617, V i_6623, V _a6620, V _a6621, V _a6622, V[] _rest6618) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 + ((ToNum(i_6623) % 12D) * 3.05)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 + (System.Math.Floor((ToNum(i_6623) / 12D)) * 3.4)))))), "\" r=\"0.2\" fill=\"#e4e0d4\"/>")));
}, 1, "", true)), "join", ref _mc6545[520], ((V)("")))).V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis6631, int _argc6625, V _a6627, V _a6628, V _a6629, V _a6630, V[] _rest6626) => {
return Call(flw_6464, V.Undef, ((V)((1.5 + (ToNum(Call(R_6449, V.Undef)) * 33.8)))), ((V)((2D + (ToNum(Call(R_6449, V.Undef)) * 15.6)))), ((V)(0.9)));
}, 0, "", true)), "join", ref _mc6545[521], ((V)("")))).S(string.Concat("<path d=\"M0 9.6H", NumStr(SW_6465), "\" stroke=\"#c8c2b4\" stroke-width=\"0.16\" stroke-dasharray=\"0.6 0.4\"/>")).S(string.Concat("<rect width=\"", NumStr(SW_6465), "\" height=\"2.6\" fill=\"url(#k04s)\"/><ellipse cx=\"27\" cy=\"13.6\" rx=\"1.3\" ry=\"1.7\" fill=\"#d8b060\" opacity=\"0.22\"/><path d=\"M", NumStr((SW_6465 - 0.2)), " 0V", NumStr(SHh_6466), "\" stroke=\"#d8d4c8\" stroke-width=\"0.3\"/>")).End()));
s_6458 = Add(s_6458, Call(swayAt_4364, V.Undef, C_6448, Arr(((V)(0D)), ((V)(RY_6451)), ((V)((RZ_6452 + RR_6453)))), ((V)(1.4)), ((V)(5.2)), ((V)(0.4)), Call(WD_4358, V.Undef, C_6448, ((V)(((-SW_6465) / 2D))), ((V)(RY_6451)), ((V)(((RZ_6452 + RR_6453) + 0.05))), sh_6468)));
return Lit(ref _sh[281], _ln[281], ((V)(JsStrBuf.Begin().V(DEF19_4360).S("<defs><linearGradient id=\"k04s\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0\"/></linearGradient></defs>").End())), s_6458, InvokeC(C_6448, "bb", ref _mc6545[522], ((V)(3D))));
return default;
}, 1, "", true), ref _ic6632[438]);
return D_6432;
return default;
}, 1, "", true), ref _ic1450[439]);
SetC(N_70, "knife27", Fn((V _arrowThis6640, int _argc6633, V S_6639, V _a6636, V _a6637, V _a6638, V[] _rest6634) => {
IC[] _ic6792 = _ic;
V D_6641 = default;
D_6641 = Lit(ref _sh[282], _ln[282], ((V)(100D)), ((V)(10D)), ((V)("wall")), ((V)(44D)), Fn((V _arrowThis6648, int _argc6642, V _a6644, V _a6645, V _a6646, V _a6647, V[] _rest6643) => {
return Arr();
}, 0, "build", true));
SetC(D_6641, "fx", Fn((V _arrowThis6656, int _argc6649, V ctx_6655, V _a6652, V _a6653, V _a6654, V[] _rest6650) => {
MC[] _mc6675 = _mc;
IC[] _ic6742 = _ic;
V C_6657 = default;
V R_6658 = default;
V id_6659 = default;
double Y0_6660 = 0;
V PN_6661 = default;
V NL_6662 = default;
V CH_6663 = default;
V items_6664 = default;
JsStrBuf chalk_6665 = null;
V ghost_6666 = default;
V msk_6667 = default;
V grain_6668 = default;
V face_6669 = default;
V bd_6670 = default;
V tw_6671 = default;
V s_6672 = default;
V bg_6673 = default;
V KN_6674 = default;
C_6657 = Call(camW_4353, V.Undef, ctx_6655);
R_6658 = Call(rng_13, V.Undef, ((V)("knife27")));
id_6659 = InvokeC(C_6657, "u", ref _mc6675[523], ((V)("k24")));
Y0_6660 = 10D;
PN_6661 = ((V)("#c8965a"));
NL_6662 = Arr(((V)((-25D))), ((V)(54D)), ((V)(1.4)));
Call(ext_4359, V.Undef, C_6657, Arr(Arr(((V)((-48D))), ((V)(56D)), ((V)(0D))), Arr(((V)(48D)), ((V)(8D)), ((V)(0D))), Arr(((V)(48D)), ((V)(8D)), ((V)(8D)))));
CH_6663 = ((V)("#f2f0e8"));
items_6664 = Arr(Arr(((V)("Pancakes")), ((V)("#f6b8c8")), ((V)("$2"))), Arr(((V)("Tomato Soup")), ((V)("#f6e08a")), ((V)("$3"))), Arr(((V)("Mac & Cheese")), ((V)("#a8e0c0")), ((V)("$3"))), Arr(((V)("Apple Pie")), ((V)("#a8c8f0")), ((V)("$2"))));
chalk_6665 = new JsStrBuf(string.Concat("<text x=\"20\" y=\"8.4\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6368), "\" font-weight=\"700\" font-size=\"3.3\" fill=\"", ToStr(CH_6663), "\">Today's Menu</text><path d=\"M9 9.9q11 1.6 22 -0.4\" stroke=\"", ToStr(CH_6663), "\" stroke-width=\"0.35\" fill=\"none\" stroke-linecap=\"round\"/>"));
InvokeC(items_6664, "forEach", ref _mc6675[524], Fn((V _arrowThis6690, int _argc6676, V _a6678, V i_6682, V _a6680, V _a6681, V[] _rest6677) => {
double y_6691 = 0;
V t_6685 = default;
V c_6687 = default;
V p_6689 = default;
{ V _t6683 = ListOf(_a6678);
{ V _t6684 = GetIdx(_t6683, 0D);
t_6685 = _t6684; }
{ V _t6686 = GetIdx(_t6683, 1D);
c_6687 = _t6686; }
{ V _t6688 = GetIdx(_t6683, 2D);
p_6689 = _t6688; }
}
y_6691 = (13.6 + (ToNum(i_6682) * 3.6));
chalk_6665.S(string.Concat("<path d=\"M0 0.6C-1 -0.2 -0.6 -1 0 -0.5C0.6 -1 1 -0.2 0 0.6Z\" transform=\"translate(5.6 ", ToStr(Call(f1_16, V.Undef, ((V)((y_6691 - 0.7))))), ")\" fill=\"none\" stroke=\"", ToStr(c_6687), "\" stroke-width=\"0.3\"/><text x=\"7.2\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_6691)))), "\" font-family=\"", ToStr(HAND_6368), "\" font-size=\"2.1\" fill=\"", ToStr(CH_6663), "\">", ToStr(Call(xe_6366, V.Undef, t_6685)), "</text><text x=\"26.4\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_6691)))), "\" text-anchor=\"end\" font-family=\"", ToStr(HAND_6368), "\" font-size=\"2\" fill=\"", ToStr(c_6687), "\">", ToStr(p_6689), "</text>"));
return default;
}, 2, "", true));
chalk_6665.S("<path d=\"M30.6 21.8h4l-0.7 3.6h-2.6z\" fill=\"none\" stroke=\"#f6b8c8\" stroke-width=\"0.3\"/><path d=\"M31.4 22.4l0.2 2.6M32.6 22.4v2.8M33.8 22.4l-0.2 2.6\" stroke=\"#f6b8c8\" stroke-width=\"0.15\"/><path d=\"M30.2 21.8q-0.2 -1.6 1.4 -1.6q0.4 -1.4 2 -0.8q1.6 -0.2 1.4 1.4q0.4 0.6 -0.4 1z\" fill=\"none\" stroke=\"").V(CH_6663).S("\" stroke-width=\"0.3\"/><circle cx=\"32.8\" cy=\"18.8\" r=\"0.6\" fill=\"none\" stroke=\"#f08080\" stroke-width=\"0.3\"/>").S("<path d=\"M31 13.6h3.2v2.6q0 1 -1 1h-1.2q-1 0 -1 -1z\" fill=\"none\" stroke=\"#a8c8f0\" stroke-width=\"0.3\"/><path d=\"M34.2 14.2q1.2 0 1.2 0.9q0 0.9 -1.2 0.9\" fill=\"none\" stroke=\"#a8c8f0\" stroke-width=\"0.3\"/><path d=\"M31.8 12.8q-0.6 -0.8 0 -1.6q0.6 -0.8 0 -1.6M33.4 12.8q-0.6 -0.8 0 -1.6q0.6 -0.8 0 -1.6\" fill=\"none\" stroke=\"").V(CH_6663).S("\" stroke-width=\"0.22\" opacity=\"0.8\"/>");
ghost_6666 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6698, int _argc6692, V _a6694, V _a6695, V _a6696, V _a6697, V[] _rest6693) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((6D + (ToNum(Call(R_6658, V.Undef)) * 28D)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((5D + (ToNum(Call(R_6658, V.Undef)) * 22D)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((4D + (ToNum(Call(R_6658, V.Undef)) * 5D)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.2 + (ToNum(Call(R_6658, V.Undef)) * 1.6)))))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_6658, V.Undef)) - 0.5) * 30D))))), " 20 16)\" fill=\"#ffffff\" opacity=\"0.06\"/>")));
}, 0, "", true)), "join", ref _mc6675[525], ((V)("")))).S(string.Concat("<text x=\"20\" y=\"28\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6368), "\" font-size=\"1.8\" fill=\"#ffffff\" opacity=\"0.1\">Tues: tacos!</text>")).End()));
msk_6667 = ((V)(string.Concat("<defs><mask id=\"", ToStr(id_6659), "m\"><rect x=\"-2\" y=\"-2\" width=\"44\" height=\"36\" fill=\"#ffffff\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(110D)), Fn((V _arrowThis6705, int _argc6699, V _a6701, V _a6702, V _a6703, V _a6704, V[] _rest6700) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 40D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 32D))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.1 + (ToNum(Call(R_6658, V.Undef)) * 0.28)))))), "\" fill=\"#000000\"/>")));
}, 0, "", true)), "join", ref _mc6675[526], ((V)("")))), "</mask></defs>")));
grain_6668 = InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis6712, int _argc6706, V _a6708, V _a6709, V _a6710, V _a6711, V[] _rest6707) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 33D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 32D))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((2D + (ToNum(Call(R_6658, V.Undef)) * 5D)))))), "\" stroke=\"#9a6a3a\" stroke-width=\"0.15\" opacity=\"0.6\"/>")));
}, 0, "", true)), "join", ref _mc6675[527], ((V)("")));
face_6669 = ((V)(JsStrBuf.Begin().V(grain_6668).S("<path d=\"M0 0L2.4 2.4M40 0L37.6 2.4M0 32L2.4 29.6M40 32L37.6 29.6\" stroke=\"#8a6034\" stroke-width=\"0.2\"/><rect x=\"2.4\" y=\"2.4\" width=\"35.2\" height=\"27.2\" fill=\"#2c302e\"/>").V(ghost_6666).V(msk_6667).S(string.Concat("<g mask=\"url(#", ToStr(id_6659), "m)\" opacity=\"0.92\">", chalk_6665.Str, "</g>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(30D)), Fn((V _arrowThis6719, int _argc6713, V _a6715, V _a6716, V _a6717, V _a6718, V[] _rest6714) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_6658, V.Undef)) * 34D)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((28.4 + (ToNum(Call(R_6658, V.Undef)) * 1D)))))), "\" r=\"0.12\" fill=\"#ffffff\" opacity=\"0.3\"/>")));
}, 0, "", true)), "join", ref _mc6675[528], ((V)("")))).S("<rect x=\"2.4\" y=\"2.4\" width=\"35.2\" height=\"27.2\" fill=\"none\" stroke=\"#000000\" stroke-width=\"0.5\" opacity=\"0.4\"/>").End()));
bd_6670 = Call(shW_6370, V.Undef, C_6657, ((V)((-45D))), ((V)((Y0_6660 + 32D))), ((V)(40D)), ((V)(34D)), ((V)(1D)), ((V)(0.34)));
bd_6670 = Add(bd_6670, Call(box3_4356, V.Undef, C_6657, Lit(ref _sh[284], _ln[284], Arr(((V)((-25D))), ((V)(Y0_6660)), ((V)(1.2))), ((V)(40D)), ((V)(32D)), ((V)(2.4)), PN_6661, ((V)(0.4)), Lit(ref _sh[283], _ln[283], face_6669, InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6726, int _argc6720, V _a6722, V _a6723, V _a6724, V _a6725, V[] _rest6721) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 30D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_6658, V.Undef)) * 1.6)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_6658, V.Undef)) * 5D)))))), "\" stroke=\"#9a6a3a\" stroke-width=\"0.15\" opacity=\"0.6\"/>")));
}, 0, "", true)), "join", ref _mc6675[529], ((V)("")))))));
bd_6670 = Add(bd_6670, Call(box3_4356, V.Undef, C_6657, Lit(ref _sh[286], _ln[286], Arr(((V)((-25D))), ((V)((Y0_6660 - 2D))), ((V)(2D))), ((V)(38D)), ((V)(2D)), ((V)(4D)), Call(shade_10, V.Undef, PN_6661, ((V)(0.95))), ((V)(0.3)), Lit(ref _sh[285], _ln[285], InvokeC(Call(rep_18, V.Undef, ((V)(24D)), Fn((V _arrowThis6733, int _argc6727, V _a6729, V _a6730, V _a6731, V _a6732, V[] _rest6728) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 38D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 4D))))), "\" r=\"0.14\" fill=\"#ffffff\" opacity=\"0.35\"/>")));
}, 0, "", true)), "join", ref _mc6675[530], ((V)("")))))));
bd_6670 = Add(bd_6670, Add(Call(cyl3_4357, V.Undef, C_6657, Arr(((V)((-38D))), ((V)((Y0_6660 + 0.55))), ((V)(3D))), Arr(((V)((-33D))), ((V)((Y0_6660 + 0.55))), ((V)(3D))), ((V)(0.55)), ((V)("#f6f4ee")), Lit(ref _sh[287], _ln[287], ((V)(12D)))), Call(cyl3_4357, V.Undef, C_6657, Arr(((V)((-31D))), ((V)((Y0_6660 + 0.5))), ((V)(2.6))), Arr(((V)((-27.6))), ((V)((Y0_6660 + 0.5))), ((V)(2.6))), ((V)(0.5)), ((V)("#f2a8c0")), Lit(ref _sh[288], _ln[288], ((V)(12D))))));
bd_6670 = Add(bd_6670, Add(Call(box3_4356, V.Undef, C_6657, Lit(ref _sh[289], _ln[289], Arr(((V)((-16D))), ((V)(Y0_6660)), ((V)(2.4))), ((V)(6.4)), ((V)(1.1)), ((V)(2.6)), ((V)("#4a4f5a")), ((V)(0.2)))), Call(box3_4356, V.Undef, C_6657, Lit(ref _sh[291], _ln[291], Arr(((V)((-16D))), ((V)((Y0_6660 + 1.1))), ((V)(2.4))), ((V)(6.4)), ((V)(1.5)), ((V)(2.6)), ((V)("#d8b078")), ((V)(0.3)), Lit(ref _sh[290], _ln[290], ((V)(string.Concat("<text x=\"3.2\" y=\"1.1\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-weight=\"700\" font-size=\"0.9\" fill=\"#7a4a22\">ERASER</text>"))))))));
InvokeC(Arr(((V)((-41D))), ((V)((-9D)))), "forEach", ref _mc6675[531], Fn((V _arrowThis6741, int _argc6734, V x_6740, V _a6737, V _a6738, V _a6739, V[] _rest6735) => {
return (bd_6670 = Add(bd_6670, Call(WD_4358, V.Undef, C_6657, x_6740, ((V)((Y0_6660 + 32.8))), ((V)(1.5)), ((V)("<circle r=\"0.6\" fill=\"none\" stroke=\"#b8a070\" stroke-width=\"0.3\"/>")))));
}, 1, "", true));
tw_6671 = Arr(Arr(((V)((-41D))), ((V)((Y0_6660 + 32.6))), ((V)(1.6))), NL_6662, Arr(((V)((-9D))), ((V)((Y0_6660 + 32.6))), ((V)(1.6))));
bd_6670 = Add(bd_6670, Add(Call(line3_4363, V.Undef, C_6657, tw_6671, ((V)(0.6)), ((V)("#a8844e"))), Call(line3_4363, V.Undef, C_6657, tw_6671, ((V)(0.3)), ((V)("#d8b884")), ((V)(string.Concat("stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(GetC(C_6657, "k", ref _ic6742[440]))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(GetC(C_6657, "k", ref _ic6742[441]))))))), "\""))))));
s_6672 = Add(Add(Call(swayAt_4364, V.Undef, C_6657, NL_6662, ((V)(0.8)), ((V)(6.4)), ((V)(0D)), bd_6670), Call(cyl3_4357, V.Undef, C_6657, Arr(GetI(NL_6662, 0), GetI(NL_6662, 1), ((V)(0D))), Arr(GetI(NL_6662, 0), GetI(NL_6662, 1), ((V)(2.3))), ((V)(0.32)), ((V)("#8a8f96")), Lit(ref _sh[292], _ln[292], ((V)(8D))))), Call(sp3_6365, V.Undef, C_6657, Arr(GetI(NL_6662, 0), GetI(NL_6662, 1), ((V)(2.4))), ((V)(0.7)), ((V)("#9aa0a8"))));
bg_6673 = InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis6749, int _argc6743, V _a6745, V _a6746, V _a6747, V _a6748, V[] _rest6744) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 30D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_6658, V.Undef)) * 4.2)))))), "q", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_6658, V.Undef)) * 4D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_6658, V.Undef)) - 0.5) * 0.6))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((8D + (ToNum(Call(R_6658, V.Undef)) * 6D)))))), " 0\" stroke=\"#6a3a1c\" stroke-width=\"0.15\" fill=\"none\" opacity=\"0.55\"/>")));
}, 0, "", true)), "join", ref _mc6675[532], ((V)("")));
s_6672 = Add(s_6672, Add(Call(shW_6370, V.Undef, C_6657, ((V)(2D)), ((V)(35D)), ((V)(44D)), ((V)(5D)), ((V)(1D)), ((V)(0.3))), Call(box3_4356, V.Undef, C_6657, Lit(ref _sh[294], _ln[294], Arr(((V)(24D)), ((V)(30D)), ((V)(1.4))), ((V)(44D)), ((V)(5D)), ((V)(2.8)), ((V)("#9a5f34")), ((V)(0.5)), Lit(ref _sh[293], _ln[293], ((V)(JsStrBuf.Begin().V(bg_6673).S("<circle cx=\"2.4\" cy=\"2.5\" r=\"0.7\" fill=\"#c9a24a\"/><path d=\"M1.9 2.5h1\" stroke=\"#7a5a1a\" stroke-width=\"0.2\"/><circle cx=\"41.6\" cy=\"2.5\" r=\"0.7\" fill=\"#c9a24a\"/><path d=\"M41.1 2.5h1\" stroke=\"#7a5a1a\" stroke-width=\"0.2\"/>").End())), InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6756, int _argc6750, V _a6752, V _a6753, V _a6754, V _a6755, V[] _rest6751) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6658, V.Undef)) * 32D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_6658, V.Undef)) * 2D)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((4D + (ToNum(Call(R_6658, V.Undef)) * 6D)))))), "\" stroke=\"#6a3a1c\" stroke-width=\"0.15\" opacity=\"0.55\"/>")));
}, 0, "", true)), "join", ref _mc6675[533], ((V)(""))))))));
KN_6674 = Arr(Arr(((V)(5.6)), ((V)(27D)), ((V)("M0 0V-17.6Q0 -20.6 1 -23Q3.4 -19.4 4.4 -13Q4.8 -5 4.6 0Z")), ((V)("M0.3 1.3H4.3L4.1 12.2Q2.3 13.4 0.5 12.2Z")), ((V)("#2a2624")), ((V)("<rect width=\"4.6\" height=\"1.3\" fill=\"#aab2b8\"/><circle cx=\"2.3\" cy=\"4\" r=\"0.42\" fill=\"#dfe3e6\"/><circle cx=\"2.3\" cy=\"7.4\" r=\"0.42\" fill=\"#dfe3e6\"/><circle cx=\"2.3\" cy=\"10.6\" r=\"0.42\" fill=\"#dfe3e6\"/><path d=\"M3.4 -0.4Q3.8 -6 3.5 -12.4Q2.8 -18 1.3 -21.6\" stroke=\"#ffffff\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.55\"/>"))), Arr(((V)(12.4)), ((V)(27.6)), ((V)("M0 0V-19.6Q0.2 -21.4 1.6 -21.6H3.1V0Z")), ((V)("M0 0.6H3.1V11Q1.55 12 0 11Z")), ((V)("#8a5a30")), ((V)(JsStrBuf.Begin().S("<rect width=\"3.1\" height=\"0.6\" fill=\"#c8ccd0\"/><path d=\"M3.1 -21").V(InvokeC(Call(rep_18, V.Undef, ((V)(23D)), Fn((V _arrowThis6763, int _argc6757, V _a6759, V _a6760, V _a6761, V _a6762, V[] _rest6758) => {
return ((V)("q-0.5 0.45 0 0.9"));
}, 0, "", true)), "join", ref _mc6675[534], ((V)("")))).S("\" stroke=\"#88929a\" stroke-width=\"0.18\" fill=\"none\"/><path d=\"M0.8 2v8M2 3v7\" stroke=\"#6a4020\" stroke-width=\"0.15\"/>").End()))), Arr(((V)(18.8)), ((V)(27D)), ((V)("M0 0V-13Q0 -15.4 2.4 -15.4Q4 -15.2 4.4 -13V0Z")), ((V)("M0.3 1.2H4.1V11.4Q2.2 12.4 0.3 11.4Z")), ((V)("#d8b07a")), ((V)(JsStrBuf.Begin().S("<rect width=\"4.4\" height=\"1.2\" fill=\"#2a2624\"/>").V(InvokeC(InvokeC(Arr(((V)((-2.5))), ((V)((-5.5))), ((V)((-8.5))), ((V)((-11.5)))), "map", ref _mc6675[535], Fn((V _arrowThis6771, int _argc6764, V y_6770, V _a6767, V _a6768, V _a6769, V[] _rest6765) => {
return ((V)(string.Concat("<ellipse cx=\"3.2\" cy=\"", ToStr(y_6770), "\" rx=\"0.45\" ry=\"0.9\" fill=\"#9aa4ac\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc6675[536], ((V)("")))).S("<path d=\"M1.2 3v7M2.8 3v7\" stroke=\"#b08a50\" stroke-width=\"0.15\"/>").End()))), Arr(((V)(25.6)), ((V)(28.6)), ((V)("M0 0V-7.6Q0.2 -9.4 2.8 -9.8Q2.9 -5 2.8 0Z")), ((V)("M0 0.2H2.8V7Q1.4 7.8 0 7Z")), ((V)("#c83a2a")), ((V)("<path d=\"M0.5 1v5.4\" stroke=\"#f08070\" stroke-width=\"0.3\" opacity=\"0.6\"/>"))), Arr(((V)(31.2)), ((V)(28.4)), ((V)("M0.2 0L0.9 -10.8Q1.3 -11.4 1.6 -10.8L2 0ZM1.6 0L2.4 -10.2Q2.8 -10.6 3 -10L3.4 0Z")), ((V)("")), ((V)("")), ((V)("<circle cx=\"1.8\" cy=\"0.4\" r=\"0.55\" fill=\"#6a7278\"/><ellipse cx=\"0.6\" cy=\"3.6\" rx=\"1.4\" ry=\"2.4\" fill=\"none\" stroke=\"#e8772a\" stroke-width=\"0.9\"/><ellipse cx=\"3\" cy=\"3.4\" rx=\"1.3\" ry=\"2.2\" fill=\"none\" stroke=\"#e8772a\" stroke-width=\"0.9\"/>"))));
InvokeC(KN_6674, "forEach", ref _mc6675[537], Fn((V _arrowThis6791, int _argc6772, V _a6774, V _a6775, V _a6776, V _a6777, V[] _rest6773) => {
V x_6780 = default;
V y_6782 = default;
V bl_6784 = default;
V hd_6786 = default;
V hc_6788 = default;
V ex_6790 = default;
{ V _t6778 = ListOf(_a6774);
{ V _t6779 = GetIdx(_t6778, 0D);
x_6780 = _t6779; }
{ V _t6781 = GetIdx(_t6778, 1D);
y_6782 = _t6781; }
{ V _t6783 = GetIdx(_t6778, 2D);
bl_6784 = _t6783; }
{ V _t6785 = GetIdx(_t6778, 3D);
hd_6786 = _t6785; }
{ V _t6787 = GetIdx(_t6778, 4D);
hc_6788 = _t6787; }
{ V _t6789 = GetIdx(_t6778, 5D);
ex_6790 = _t6789; }
}
return (s_6672 = Add(s_6672, Call(WD_4358, V.Undef, C_6657, x_6780, y_6782, ((V)(2.85)), ((V)(string.Concat("<g transform=\"translate(0.45 0.7)\" opacity=\"0.28\" filter=\"url(#m12b1)\"><path d=\"", ToStr(bl_6784), "\" fill=\"#000000\"/>", (Truthy(hd_6786) ? string.Concat("<path d=\"", ToStr(hd_6786), "\" fill=\"#000000\"/>") : ""), "</g><path d=\"", ToStr(bl_6784), "\" fill=\"url(#k24st)\" stroke=\"#6a747c\" stroke-width=\"0.15\"/>", (Truthy(hd_6786) ? string.Concat("<path d=\"", ToStr(hd_6786), "\" fill=\"", ToStr(hc_6788), "\" stroke=\"", ToStr(Call(shade_10, V.Undef, hc_6788, ((V)(0.6)))), "\" stroke-width=\"0.15\"/>") : ""), ToStr(ex_6790)))))));
}, 1, "", true));
s_6672 = Add(s_6672, Add(Add(Call(cyl3_4357, V.Undef, C_6657, Arr(((V)(40.6)), ((V)(12D)), ((V)(3.4))), Arr(((V)(40.6)), ((V)(20D)), ((V)(3.4))), ((V)(0.9)), ((V)("#2a2624")), Lit(ref _sh[295], _ln[295], ((V)(12D)))), Call(cyl3_4357, V.Undef, C_6657, Arr(((V)(40.6)), ((V)(19.8)), ((V)(3.4))), Arr(((V)(40.6)), ((V)(20.4)), ((V)(3.4))), ((V)(1.4)), ((V)("#b8c0c6")), Lit(ref _sh[296], _ln[296], ((V)(14D)), ((V)("gloss"))))), Call(cyl3_4357, V.Undef, C_6657, Arr(((V)(40.6)), ((V)(20.4)), ((V)(3.4))), Arr(((V)(40.6)), ((V)(44D)), ((V)(3.4))), ((V)(0.55)), ((V)("#8a9098")), Lit(ref _sh[297], _ln[297], ((V)(12D)), ((V)("gloss"))))));
return Lit(ref _sh[298], _ln[298], ((V)(JsStrBuf.Begin().V(DEF19_4360).S("<defs><linearGradient id=\"k24st\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8e98a0\"/><stop offset=\"0.45\" stop-color=\"#e8edf0\"/><stop offset=\"0.7\" stop-color=\"#c4ccd2\"/><stop offset=\"1\" stop-color=\"#f6f8fa\"/></linearGradient></defs>").End())), s_6672, InvokeC(C_6657, "bb", ref _mc6675[538], ((V)(3D))));
return default;
}, 1, "", true), ref _ic6792[442]);
return D_6641;
return default;
}, 1, "", true), ref _ic1450[443]);
SetC(N_70, "copper27", Fn((V _arrowThis6800, int _argc6793, V S_6799, V _a6796, V _a6797, V _a6798, V[] _rest6794) => {
IC[] _ic6980 = _ic;
V D_6801 = default;
D_6801 = Lit(ref _sh[299], _ln[299], ((V)(110D)), ((V)(22D)), ((V)("wall")), ((V)(50D)), Fn((V _arrowThis6808, int _argc6802, V _a6804, V _a6805, V _a6806, V _a6807, V[] _rest6803) => {
return Arr();
}, 0, "build", true));
SetC(D_6801, "fx", Fn((V _arrowThis6816, int _argc6809, V ctx_6815, V _a6812, V _a6813, V _a6814, V[] _rest6810) => {
MC[] _mc6901 = _mc;
V C_6817 = default;
V R_6818 = default;
double RY_6819 = 0;
double RZ_6820 = 0;
V IR_6821 = default;
V CU_6822 = default;
V BR_6823 = default;
double HY_6824 = 0;
V mkD_6825 = default;
V capCu_6826 = default;
V PANS_6827 = default;
V s_6828 = default;
C_6817 = Call(camW_4353, V.Undef, ctx_6815);
R_6818 = Call(rng_13, V.Undef, ((V)("copper27")));
RY_6819 = 32D;
RZ_6820 = 7.2;
IR_6821 = ((V)("#2b2724"));
CU_6822 = ((V)("#b8683a"));
BR_6823 = ((V)("#c99a3e"));
HY_6824 = (RY_6819 - 4.3);
Call(ext_4359, V.Undef, C_6817, Arr(Arr(((V)((-55D))), ((V)((RY_6819 + 4D))), ((V)(0D))), Arr(((V)(55D)), ((V)((-5D))), ((V)(0D))), Arr(((V)(55D)), ((V)((-5D))), ((V)(14D)))));
mkD_6825 = Fn((V _arrowThis6835, int _argc6829, V _a6831, V _a6832, V _a6833, V _a6834, V[] _rest6830) => {
return Call(rep_18, V.Undef, ((V)(22D)), FnTup((V _arrowThis6842, int _argc6836, V _a6838, V _a6839, V _a6840, V _a6841, V[] _rest6837) => {
double a_6843 = 0;
double d_6844 = 0;
a_6843 = ((ToNum(Call(R_6818, V.Undef)) * 2D) * PI_11);
d_6844 = (System.Math.Sqrt(ToNum(Call(R_6818, V.Undef))) * 0.82);
return new Tup(((V)((FdLibm.Cos(a_6843) * d_6844))), ((V)((FdLibm.Sin(a_6843) * d_6844))), ((V)((0.04 + (ToNum(Call(R_6818, V.Undef)) * 0.05)))));
return default;
}, 0, "", true));
}, 0, "", true);
capCu_6826 = Fn((V _arrowThis6852, int _argc6845, V dn_6851, V _a6848, V _a6849, V _a6850, V[] _rest6846) => {
return Fn((V _arrowThis6860, int _argc6853, V cr_6859, V _a6856, V _a6857, V _a6858, V[] _rest6854) => {
MC[] _mc6869 = _mc;
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, cr_6859)), "\" fill=\"url(#k44cu)\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6868, int _argc6861, V i_6867, V _a6864, V _a6865, V _a6866, V[] _rest6862) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * (0.24 + (ToNum(i_6867) * 0.19))))))), "\" fill=\"none\" stroke=\"", (NumTruthy((ToNum(i_6867) % 2D)) ? "#f6b882" : "#8a4424"), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.014))))), "\" opacity=\"0.45\"/>")));
}, 1, "", true)), "join", ref _mc6869[539], ((V)("")))).V(InvokeC(InvokeC(dn_6851, "map", ref _mc6869[540], Fn((V _arrowThis6883, int _argc6870, V _a6872, V _a6873, V _a6874, V _a6875, V[] _rest6871) => {
V x_6878 = default;
V y_6880 = default;
V r_6882 = default;
{ V _t6876 = ListOf(_a6872);
{ V _t6877 = GetIdx(_t6876, 0D);
x_6878 = _t6877; }
{ V _t6879 = GetIdx(_t6876, 1D);
y_6880 = _t6879; }
{ V _t6881 = GetIdx(_t6876, 2D);
r_6882 = _t6881; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_6878) * ToNum(cr_6859)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_6880) * ToNum(cr_6859)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_6882) * ToNum(cr_6859)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(r_6882) * ToNum(cr_6859)) * 0.8))))), "\" fill=\"#7a3a1c\" opacity=\"0.25\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(x_6878) - (ToNum(r_6882) * 0.5)) * ToNum(cr_6859)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(y_6880) - (ToNum(r_6882) * 0.5)) * ToNum(cr_6859)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(r_6882) * ToNum(cr_6859)) * 0.6))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(r_6882) * ToNum(cr_6859)) * 0.45))))), "\" fill=\"#ffd0a0\" opacity=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc6869[541], ((V)("")))).S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.2))))), "\" fill=\"none\" stroke=\"#7a3a1e\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.016))))), "\" opacity=\"0.6\"/><text y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.035))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6367), "\" font-size=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.085))))), "\" fill=\"#6a3018\" opacity=\"0.7\">CUIVRE</text>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(cr_6859)) * 0.36))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(cr_6859)) * 0.4))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.34))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.15))))), "\" transform=\"rotate(-38 ", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(cr_6859)) * 0.36))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(cr_6859)) * 0.4))))), ")\" fill=\"#ffe4c4\" opacity=\"0.4\"/><circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.97))))), "\" fill=\"none\" stroke=\"#6a2e16\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6859) * 0.03))))), "\" opacity=\"0.5\"/>")).End()));
}, 1, "", true);
}, 1, "", true);
PANS_6827 = Arr(Arr(((V)((-40D))), ((V)(9D)), ((V)(3.6)), ((V)(11D)), ((V)(0.8)), ((V)(6.2)), ((V)(0D))), Arr(((V)((-20.5))), ((V)(7D)), ((V)(6D)), ((V)(8D)), ((V)(1D)), ((V)(5.4)), ((V)(1.2))), Arr(((V)((-3.5))), ((V)(6D)), ((V)(5.4)), ((V)(7D)), ((V)(1D)), ((V)(5D)), ((V)(2.1))), Arr(((V)(11D)), ((V)(5D)), ((V)(4.6)), ((V)(6D)), ((V)(1.2)), ((V)(4.6)), ((V)(0.6))), Arr(((V)(23.5)), ((V)(3.4)), ((V)(3.6)), ((V)(7D)), ((V)(1.4)), ((V)(4.2)), ((V)(1.7))));
s_6828 = Call(shW_6370, V.Undef, C_6817, ((V)((-50D))), ((V)((RY_6819 + 1D))), ((V)(100D)), ((V)(2D)), ((V)(1D)), ((V)(0.25)));
InvokeC(PANS_6827, "forEach", ref _mc6901[542], Fn((V _arrowThis6899, int _argc6884, V _a6886, V _a6887, V _a6888, V _a6889, V[] _rest6885) => {
double cy_6900 = 0;
V x_6892 = default;
V r_6894 = default;
V d_6896 = default;
V Lh_6898 = default;
{ V _t6890 = ListOf(_a6886);
{ V _t6891 = GetIdx(_t6890, 0D);
x_6892 = _t6891; }
{ V _t6893 = GetIdx(_t6890, 1D);
r_6894 = _t6893; }
{ V _t6895 = GetIdx(_t6890, 2D);
d_6896 = _t6895; }
{ V _t6897 = GetIdx(_t6890, 3D);
Lh_6898 = _t6897; }
}
cy_6900 = ((HY_6824 - ToNum(Lh_6898)) - ToNum(r_6894));
s_6828 = Add(s_6828, Call(WD_4358, V.Undef, C_6817, ((V)(((ToNum(x_6892) - ToNum(r_6894)) + 1.4))), ((V)((ToNum(Add(((V)(cy_6900)), r_6894)) - 2.6))), ((V)(0.05)), ((V)(string.Concat("<circle cx=\"", ToStr(r_6894), "\" cy=\"", ToStr(r_6894), "\" r=\"", ToStr(r_6894), "\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#m10b3)\"/>")))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-46D))), ((V)(46D))), "forEach", ref _mc6901[543], Fn((V _arrowThis6909, int _argc6902, V x_6908, V _a6905, V _a6906, V _a6907, V[] _rest6903) => {
s_6828 = Add(s_6828, Add(Add(Add(Call(cyl3_4357, V.Undef, C_6817, Arr(x_6908, ((V)(RY_6819)), ((V)(0D))), Arr(x_6908, ((V)(RY_6819)), ((V)(0.8))), ((V)(2.2)), IR_6821, Lit(ref _sh[300], _ln[300], ((V)(18D)), Call(shade_10, V.Undef, IR_6821, ((V)(1.3))), Fn((V _arrowThis6917, int _argc6910, V cr_6916, V _a6913, V _a6914, V _a6915, V[] _rest6911) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6916) * 0.6))))), "\" fill=\"none\" stroke=\"#4a4440\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6916) * 0.1))))), "\"/>")));
}, 1, "cap", true))), Call(cyl3_4357, V.Undef, C_6817, Arr(x_6908, ((V)((RY_6819 - 5.4))), ((V)(0D))), Arr(x_6908, ((V)((RY_6819 - 5.4))), ((V)(0.6))), ((V)(1.1)), IR_6821, Lit(ref _sh[301], _ln[301], ((V)(14D))))), Call(line3_4363, V.Undef, C_6817, Arr(Arr(x_6908, ((V)((RY_6819 - 5.4))), ((V)(0.5))), Arr(x_6908, ((V)((RY_6819 - 4.2))), ((V)(2.6))), Arr(x_6908, ((V)((RY_6819 - 2.4))), ((V)(4.6))), Arr(x_6908, ((V)((RY_6819 - 0.8))), ((V)((RZ_6820 - 0.4))))), ((V)(0.45)), IR_6821)), Call(cyl3_4357, V.Undef, C_6817, Arr(x_6908, ((V)(RY_6819)), ((V)(0.8))), Arr(x_6908, ((V)(RY_6819)), ((V)(RZ_6820))), ((V)(0.55)), IR_6821, Lit(ref _sh[302], _ln[302], ((V)(10D))))));
return default;
}, 1, "", true));
s_6828 = Add(s_6828, Call(cyl3_4357, V.Undef, C_6817, Arr(((V)((-50D))), ((V)(RY_6819)), ((V)(RZ_6820))), Arr(((V)(50D)), ((V)(RY_6819)), ((V)(RZ_6820))), ((V)(0.85)), IR_6821, Lit(ref _sh[303], _ln[303], ((V)(14D)), ((V)("gloss")))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc6901[544], Fn((V _arrowThis6925, int _argc6918, V sg_6924, V _a6921, V _a6922, V _a6923, V[] _rest6919) => {
return (s_6828 = Add(s_6828, Add(Call(cyl3_4357, V.Undef, C_6817, Arr(((V)((ToNum(sg_6924) * 50D))), ((V)(RY_6819)), ((V)(RZ_6820))), Arr(((V)((ToNum(sg_6924) * 51D))), ((V)(RY_6819)), ((V)(RZ_6820))), ((V)(1.1)), BR_6823, Lit(ref _sh[304], _ln[304], ((V)(14D)), ((V)("gloss")))), Call(sp3_6365, V.Undef, C_6817, Arr(((V)((ToNum(sg_6924) * 52.3))), ((V)(RY_6819)), ((V)(RZ_6820))), ((V)(1.4)), BR_6823))));
}, 1, "", true));
InvokeC(PANS_6827, "forEach", ref _mc6901[547], Fn((V _arrowThis6947, int _argc6926, V _a6928, V _a6929, V _a6930, V _a6931, V[] _rest6927) => {
MC[] _mc6960 = _mc;
double cy_6948 = 0;
double z0_6949 = 0;
double z1_6950 = 0;
V g_6951 = default;
V x_6934 = default;
V r_6936 = default;
V d_6938 = default;
V Lh_6940 = default;
V a_6942 = default;
V du_6944 = default;
V ph_6946 = default;
{ V _t6932 = ListOf(_a6928);
{ V _t6933 = GetIdx(_t6932, 0D);
x_6934 = _t6933; }
{ V _t6935 = GetIdx(_t6932, 1D);
r_6936 = _t6935; }
{ V _t6937 = GetIdx(_t6932, 2D);
d_6938 = _t6937; }
{ V _t6939 = GetIdx(_t6932, 3D);
Lh_6940 = _t6939; }
{ V _t6941 = GetIdx(_t6932, 4D);
a_6942 = _t6941; }
{ V _t6943 = GetIdx(_t6932, 5D);
du_6944 = _t6943; }
{ V _t6945 = GetIdx(_t6932, 6D);
ph_6946 = _t6945; }
}
cy_6948 = ((HY_6824 - ToNum(Lh_6940)) - ToNum(r_6936));
z0_6949 = (RZ_6820 - (ToNum(d_6938) / 2D));
z1_6950 = (RZ_6820 + (ToNum(d_6938) / 2D));
g_6951 = Add(Add(Add(Add(Add(Call(cyl3_4357, V.Undef, C_6817, Arr(x_6934, ((V)(cy_6948)), ((V)(z0_6949))), Arr(x_6934, ((V)(cy_6948)), ((V)((z0_6949 + 0.7)))), Add(r_6936, ((V)(0.45))), Call(shade_10, V.Undef, CU_6822, ((V)(0.9))), Lit(ref _sh[305], _ln[305], ((V)(30D)), ((V)("gloss")))), Call(cyl3_4357, V.Undef, C_6817, Arr(x_6934, ((V)(cy_6948)), ((V)((z0_6949 + 0.7)))), Arr(x_6934, ((V)(cy_6948)), ((V)(z1_6950))), r_6936, CU_6822, Lit(ref _sh[306], _ln[306], ((V)(30D)), ((V)("gloss")), Call(capCu_6826, V.Undef, Call(mkD_6825, V.Undef))))), InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc6960[545], Fn((V _arrowThis6959, int _argc6952, V sg_6958, V _a6955, V _a6956, V _a6957, V[] _rest6953) => {
return Call(sp3_6365, V.Undef, C_6817, Arr(Add(x_6934, ((V)((ToNum(sg_6958) * 1.1)))), Add(Add(((V)(cy_6948)), r_6936), ((V)(0.1))), ((V)((z0_6949 + 1.5)))), ((V)(0.38)), Call(shade_10, V.Undef, CU_6822, ((V)(1.1))));
}, 1, "", true)), "join", ref _mc6960[546], ((V)("")))), Call(line3_4363, V.Undef, C_6817, Arr(Arr(x_6934, ((V)(HY_6824)), ((V)(RZ_6820))), Arr(x_6934, Add(Add(((V)(cy_6948)), r_6936), ((V)(0.4))), ((V)((z0_6949 + 1.5))))), ((V)(1.9)), IR_6821)), Call(line3_4363, V.Undef, C_6817, Arr(Arr(((V)((ToNum(x_6934) - 0.4))), ((V)((HY_6824 - 1.4))), ((V)((RZ_6820 + 0.1)))), Arr(((V)((ToNum(x_6934) - 0.4))), Add(Add(((V)(cy_6948)), r_6936), ((V)(0.9))), ((V)((z0_6949 + 1.6))))), ((V)(0.35)), ((V)("#6a625c")))), Call(WD_4358, V.Undef, C_6817, x_6934, ((V)(HY_6824)), ((V)((RZ_6820 + 0.3))), ((V)("<circle r=\"0.7\" fill=\"#14110f\"/>"))));
s_6828 = Add(s_6828, Call(swayAt_4364, V.Undef, C_6817, Arr(x_6934, ((V)((HY_6824 + 0.4))), ((V)(RZ_6820))), a_6942, du_6944, ph_6946, g_6951));
return default;
}, 1, "", true));
s_6828 = Add(s_6828, Call(swayAt_4364, V.Undef, C_6817, Arr(((V)(33.5)), ((V)((HY_6824 + 0.4))), ((V)(RZ_6820))), ((V)(1.3)), ((V)(4.4)), ((V)(0.9)), Add(Add(Add(Call(line3_4363, V.Undef, C_6817, Arr(Arr(((V)(33.5)), ((V)(HY_6824)), ((V)(RZ_6820))), Arr(((V)(33.5)), ((V)((HY_6824 - 13D))), ((V)((RZ_6820 + 0.8))))), ((V)(1.1)), IR_6821), Call(WD_4358, V.Undef, C_6817, ((V)(33.5)), ((V)(HY_6824)), ((V)((RZ_6820 + 0.2))), ((V)("<circle r=\"0.45\" fill=\"#14110f\"/>")))), Call(sp3_6365, V.Undef, C_6817, Arr(((V)(33.5)), ((V)((HY_6824 - 15.6))), ((V)((RZ_6820 + 1.2)))), ((V)(2.9)), CU_6822)), Call(line3_4363, V.Undef, C_6817, Arr(Arr(((V)(31D)), ((V)((HY_6824 - 14.9))), ((V)((RZ_6820 + 1.4)))), Arr(((V)(36D)), ((V)((HY_6824 - 14.9))), ((V)((RZ_6820 + 1.4))))), ((V)(0.3)), Call(shade_10, V.Undef, CU_6822, ((V)(1.3)))))));
{
double x_6961 = 0;
V g_6962 = default;
x_6961 = 43.5;
g_6962 = Add(Call(WD_4358, V.Undef, C_6817, ((V)(x_6961)), ((V)((HY_6824 - 0.2))), ((V)((RZ_6820 + 0.1))), ((V)(string.Concat("<circle r=\"0.8\" fill=\"none\" stroke=\"", ToStr(BR_6823), "\" stroke-width=\"0.35\"/>")))), Call(cyl3_4357, V.Undef, C_6817, Arr(((V)(x_6961)), ((V)((HY_6824 - 1D))), ((V)(RZ_6820))), Arr(((V)(x_6961)), ((V)((HY_6824 - 8D))), ((V)(RZ_6820))), ((V)(0.62)), BR_6823, Lit(ref _sh[307], _ln[307], ((V)(12D)), ((V)("gloss")))));
g_6962 = Add(g_6962, Call(WD_4358, V.Undef, C_6817, ((V)(x_6961)), ((V)((HY_6824 - 8D))), ((V)((RZ_6820 + 0.3))), InvokeC(InvokeC(Arr(((V)(3.2)), ((V)(2.2)), ((V)(1.1)), ((V)(0.25))), "map", ref _mc6901[548], Fn((V _arrowThis6971, int _argc6963, V w_6969, V i_6970, V _a6967, V _a6968, V[] _rest6964) => {
return ((V)(string.Concat("<path d=\"M0 0C", NumStr((-ToNum(w_6969))), " 3.6 ", NumStr((-ToNum(w_6969))), " 9 0 10.4C", ToStr(w_6969), " 9 ", ToStr(w_6969), " 3.6 0 0Z\" fill=\"none\" stroke=\"", (NumTruthy((ToNum(i_6970) % 2D)) ? "#b8bec4" : "#e4e8ec"), "\" stroke-width=\"0.24\"/>")));
}, 2, "", true)), "join", ref _mc6901[549], ((V)("")))));
s_6828 = Add(s_6828, Call(swayAt_4364, V.Undef, C_6817, Arr(((V)(x_6961)), ((V)((HY_6824 + 0.4))), ((V)(RZ_6820))), ((V)(1.5)), ((V)(3.9)), ((V)(2.4)), g_6962));
}
InvokeC(Arr(((V)((-40D))), ((V)((-20.5))), ((V)((-3.5))), ((V)(11D)), ((V)(23.5)), ((V)(33.5)), ((V)(43.5))), "forEach", ref _mc6901[550], Fn((V _arrowThis6979, int _argc6972, V x_6978, V _a6975, V _a6976, V _a6977, V[] _rest6973) => {
return (s_6828 = Add(s_6828, Call(sHook_6371, V.Undef, C_6817, x_6978, ((V)((RY_6819 + 1D))), ((V)((RZ_6820 + 0.95))), ((V)(1D)), ((V)("#3a3532")))));
}, 1, "", true));
return Lit(ref _sh[308], _ln[308], ((V)(JsStrBuf.Begin().V(DEF19_4360).S("<defs><radialGradient id=\"k44cu\" cx=\"38%\" cy=\"32%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#f6b886\"/><stop offset=\"0.35\" stop-color=\"#d07a48\"/><stop offset=\"0.75\" stop-color=\"#a85630\"/><stop offset=\"1\" stop-color=\"#7a3a20\"/></radialGradient></defs>").End())), s_6828, InvokeC(C_6817, "bb", ref _mc6901[551], ((V)(3D))));
return default;
}, 1, "", true), ref _ic6980[444]);
return D_6801;
return default;
}, 1, "", true), ref _ic1450[445]);
SetC(N_70, "winemap27", Fn((V _arrowThis6988, int _argc6981, V S_6987, V _a6984, V _a6985, V _a6986, V[] _rest6982) => {
IC[] _ic7251 = _ic;
V D_6989 = default;
D_6989 = Lit(ref _sh[309], _ln[309], ((V)(112D)), ((V)(14D)), ((V)("wall")), ((V)(50D)), Fn((V _arrowThis6996, int _argc6990, V _a6992, V _a6993, V _a6994, V _a6995, V[] _rest6991) => {
return Arr();
}, 0, "build", true));
SetC(D_6989, "fx", Fn((V _arrowThis7004, int _argc6997, V ctx_7003, V _a7000, V _a7001, V _a7002, V[] _rest6998) => {
MC[] _mc7165 = _mc;
V C_7005 = default;
V R_7006 = default;
V BR_7007 = default;
double FW_7008 = 0;
double FH_7009 = 0;
double Y0_7010 = 0;
double RY_7011 = 0;
double RZ_7012 = 0;
double HY_7013 = 0;
V mapArt_7014 = default;
JsStrBuf s_7015 = null;
C_7005 = Call(camW_4353, V.Undef, ctx_7003);
R_7006 = Call(rng_13, V.Undef, ((V)("winemap27")));
BR_7007 = ((V)("#c99a3e"));
FW_7008 = 42D;
FH_7009 = 30D;
Y0_7010 = 16D;
RY_7011 = 9D;
RZ_7012 = 4.2;
HY_7013 = (RY_7011 - 2.5);
Call(ext_4359, V.Undef, C_7005, Arr(Arr(((V)((-54D))), ((V)(((Y0_7010 + FH_7009) + 7D))), ((V)(0D))), Arr(((V)(54D)), ((V)((-14D))), ((V)(0D))), Arr(((V)(54D)), ((V)((-14D))), ((V)(8D)))));
mapArt_7014 = Fn((V _arrowThis7023, int _argc7016, V kd_7022, V _a7019, V _a7020, V _a7021, V[] _rest7017) => {
MC[] _mc7039 = _mc;
double W2_7024 = 0;
double H2_7025 = 0;
JsStrBuf m_7026 = null;
V vil_7027 = default;
V parc_7028 = default;
V PC_7029 = default;
V cart_7030 = default;
V rose_7031 = default;
W2_7024 = 28.4;
H2_7025 = 18D;
m_7026 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<rect width=\"", NumStr(W2_7024), "\" height=\"", NumStr(H2_7025), "\" fill=\"#ead8ae\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis7038, int _argc7032, V _a7034, V _a7035, V _a7036, V _a7037, V[] _rest7033) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7006, V.Undef)) * W2_7024))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7006, V.Undef)) * H2_7025))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.15 + (ToNum(Call(R_7006, V.Undef)) * 0.45)))))), "\" fill=\"#c09a5e\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.15 + (ToNum(Call(R_7006, V.Undef)) * 0.25)))))), "\"/>")));
}, 0, "", true)), "join", ref _mc7039[552], ((V)("")))).End());
vil_7027 = Fn((V _arrowThis7050, int _argc7040, V x_7046, V y_7047, V n_7048, V e_7049, V[] _rest7041) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(x_7046), "\" cy=\"", ToStr(y_7047), "\" r=\"0.32\" fill=\"#5a3a22\"/><text x=\"", ToStr(Call(f1_16, V.Undef, Add(x_7046, ((V)((Truthy(e_7049) ? (-0.6) : 0.6)))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(y_7047, ((V)(0.3))))), "\" text-anchor=\"", (Truthy(e_7049) ? "end" : "start"), "\" font-family=\"", ToStr(SERIF_6367), "\" font-style=\"italic\" font-size=\"0.85\" fill=\"#4a3020\">", ToStr(n_7048), "</text>")));
}, 4, "", true);
parc_7028 = Fn((V _arrowThis7063, int _argc7051, V x_7057, V y_7058, V w_7059, V h_7060, V[] _rest7052) => {
V r_7061 = default;
V c_7062 = default;
r_7061 = (_argc7051 > 4 ? _rest7052[0] : V.Undef);
c_7062 = (_argc7051 > 5 ? _rest7052[1] : V.Undef);
return ((V)(string.Concat("<g transform=\"rotate(", ToStr(r_7061), " ", ToStr(x_7057), " ", ToStr(y_7058), ")\"><rect x=\"", ToStr(x_7057), "\" y=\"", ToStr(y_7058), "\" width=\"", ToStr(w_7059), "\" height=\"", ToStr(h_7060), "\" fill=\"", ToStr(c_7062), "\" opacity=\"0.75\"/><rect x=\"", ToStr(x_7057), "\" y=\"", ToStr(y_7058), "\" width=\"", ToStr(w_7059), "\" height=\"", ToStr(h_7060), "\" fill=\"url(#k64h)\"/><rect x=\"", ToStr(x_7057), "\" y=\"", ToStr(y_7058), "\" width=\"", ToStr(w_7059), "\" height=\"", ToStr(h_7060), "\" fill=\"none\" stroke=\"#6a5030\" stroke-width=\"0.08\"/></g>")));
}, 6, "", true);
PC_7029 = Arr(((V)("#b4a06a")), ((V)("#a6ae78")), ((V)("#c49a7a")), ((V)("#b8946a")));
cart_7030 = Fn((V _arrowThis7073, int _argc7064, V x_7070, V t_7071, V sub_7072, V _a7069, V[] _rest7065) => {
return ((V)(string.Concat("<rect x=\"", ToStr(x_7070), "\" y=\"1\" width=\"11.4\" height=\"5\" fill=\"#f2e4c0\" stroke=\"#6a4a2a\" stroke-width=\"0.2\"/><rect x=\"", ToStr(Call(f1_16, V.Undef, Add(x_7070, ((V)(0.4))))), "\" y=\"1.4\" width=\"10.6\" height=\"4.2\" fill=\"none\" stroke=\"#6a4a2a\" stroke-width=\"0.1\"/><text x=\"", ToStr(Call(f1_16, V.Undef, Add(x_7070, ((V)(5.7))))), "\" y=\"3.5\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6367), "\" font-style=\"italic\" font-weight=\"700\" font-size=\"1.6\" fill=\"#5a2a1e\">", ToStr(t_7071), "</text><text x=\"", ToStr(Call(f1_16, V.Undef, Add(x_7070, ((V)(5.7))))), "\" y=\"4.9\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6367), "\" font-size=\"0.7\" fill=\"#5a3a22\" letter-spacing=\"0.08\">", ToStr(sub_7072), "</text>")));
}, 3, "", true);
rose_7031 = Fn((V _arrowThis7082, int _argc7074, V x_7080, V y_7081, V _a7078, V _a7079, V[] _rest7075) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_7080), " ", ToStr(y_7081), ")\"><circle r=\"1.3\" fill=\"none\" stroke=\"#5a3a22\" stroke-width=\"0.1\"/><path d=\"M0 -2L0.4 -0.4L2 0L0.4 0.4L0 2L-0.4 0.4L-2 0L-0.4 -0.4Z\" fill=\"#5a3a22\"/><path d=\"M0 -2L0.4 -0.4L0 0ZM2 0L0.4 0.4L0 0ZM0 2L-0.4 0.4L0 0ZM-2 0L-0.4 -0.4L0 0Z\" fill=\"#f2e4c0\"/><text y=\"-2.3\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6367), "\" font-size=\"0.7\" fill=\"#5a3a22\">N</text></g>")));
}, 2, "", true);
if (SEqS(kd_7022, "bdx")) {
m_7026.V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis7090, int _argc7083, V i_7089, V _a7086, V _a7087, V _a7088, V[] _rest7084) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_16, V.Undef, ((V)((1D + (ToNum(i_7089) * 1.8)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((1.4 + (ToNum(Call(R_7006, V.Undef)) * 1.6)))))), "\" stroke=\"#7a9aa0\" stroke-width=\"0.18\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc7039[553], ((V)(""))));
InvokeC(Arr(Arr(((V)(5.4)), ((V)(4.6)), ((V)(2D)), ((V)(1.1)), ((V)(30D))), Arr(((V)(7.6)), ((V)(6D)), ((V)(2.2)), ((V)(1D)), ((V)(36D))), Arr(((V)(9.4)), ((V)(8D)), ((V)(1.8)), ((V)(1.2)), ((V)(42D))), Arr(((V)(12.4)), ((V)(8.4)), ((V)(2D)), ((V)(1D)), ((V)(38D))), Arr(((V)(13.8)), ((V)(10.6)), ((V)(2.2)), ((V)(1.1)), ((V)(30D))), Arr(((V)(16.4)), ((V)(11.8)), ((V)(1.8)), ((V)(1D)), ((V)(28D))), Arr(((V)(10D)), ((V)(11.2)), ((V)(2D)), ((V)(1D)), ((V)(40D))), Arr(((V)(17.6)), ((V)(15.6)), ((V)(2.2)), ((V)(1.2)), ((V)(10D))), Arr(((V)(22.4)), ((V)(12.4)), ((V)(2D)), ((V)(1.1)), ((V)((-10D)))), Arr(((V)(25D)), ((V)(13.2)), ((V)(2.2)), ((V)(1D)), ((V)((-6D)))), Arr(((V)(23D)), ((V)(16.6)), ((V)(2D)), ((V)(1D)), ((V)(4D))), Arr(((V)(19.6)), ((V)(9.6)), ((V)(1.8)), ((V)(1D)), ((V)(32D)))), "forEach", ref _mc7039[554], Fn((V _arrowThis7109, int _argc7091, V _a7093, V i_7097, V _a7095, V _a7096, V[] _rest7092) => {
V x_7100 = default;
V y_7102 = default;
V w_7104 = default;
V h_7106 = default;
V r_7108 = default;
{ V _t7098 = ListOf(_a7093);
{ V _t7099 = GetIdx(_t7098, 0D);
x_7100 = _t7099; }
{ V _t7101 = GetIdx(_t7098, 1D);
y_7102 = _t7101; }
{ V _t7103 = GetIdx(_t7098, 2D);
w_7104 = _t7103; }
{ V _t7105 = GetIdx(_t7098, 3D);
h_7106 = _t7105; }
{ V _t7107 = GetIdx(_t7098, 4D);
r_7108 = _t7107; }
}
return ((V)(m_7026.V(Call(parc_7028, V.Undef, x_7100, y_7102, w_7104, h_7106, r_7108, GetIdx(PC_7029, (ToNum(i_7097) % 4D)))).Str));
}, 2, "", true));
m_7026.S("<path d=\"M0 2.4C4 3.6 8 5.4 11 8.6C13.4 11 16.4 12.6 19.6 14.4\" stroke=\"#9ab2b2\" stroke-width=\"1.8\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M19.6 14.4C22 15.4 25 15.8 28.4 16.4M19.6 14.4C20.6 15.8 21.2 16.8 21.6 18\" stroke=\"#9ab2b2\" stroke-width=\"0.8\" fill=\"none\"/><path d=\"M0 2.4C4 3.6 8 5.4 11 8.6C13.4 11 16.4 12.6 19.6 14.4\" stroke=\"#6a8a90\" stroke-width=\"0.12\" fill=\"none\" opacity=\"0.6\"/>");
m_7026.V(Add(Add(Add(Add(Add(Add(Call(vil_7027, V.Undef, ((V)(6.4)), ((V)(4D)), ((V)("St-Est\u00e8phe"))), Call(vil_7027, V.Undef, ((V)(8.8)), ((V)(7.2)), ((V)("Pauillac")))), Call(vil_7027, V.Undef, ((V)(13.4)), ((V)(12.6)), ((V)("Margaux")), ((V)(1D)))), Call(vil_7027, V.Undef, ((V)(17.4)), ((V)(17.2)), ((V)("Pessac")), ((V)(1D)))), Call(vil_7027, V.Undef, ((V)(23.4)), ((V)(12D)), ((V)("St-\u00c9milion")))), Call(cart_7030, V.Undef, ((V)(16.2)), ((V)("Bordeaux")), ((V)("CARTE DES VIGNOBLES")))), Call(rose_7031, V.Undef, ((V)(3.6)), ((V)(15D)))));
} else {
m_7026.V(InvokeC(Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis7116, int _argc7110, V _a7112, V _a7113, V _a7114, V _a7115, V[] _rest7111) => {
double x_7117 = 0;
double y_7118 = 0;
x_7117 = (1D + (ToNum(Call(R_7006, V.Undef)) * 9D));
y_7118 = (7D + (ToNum(Call(R_7006, V.Undef)) * 10D));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)(x_7117)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(y_7118)))), "l", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_7006, V.Undef)) * 0.4)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.8) - (ToNum(Call(R_7006, V.Undef)) * 0.4)))))), "\" stroke=\"#8a6a44\" stroke-width=\"0.12\" opacity=\"0.55\"/>")));
return default;
}, 0, "", true)), "join", ref _mc7039[555], ((V)(""))));
m_7026.S("<path d=\"M28.4 4C26 7 27.6 10 25.6 13C24 15.6 25.4 17 24.6 18\" stroke=\"#9ab2b2\" stroke-width=\"0.9\" fill=\"none\"/><path d=\"M24 1C21 5 17 8.4 13.6 11.4C11 13.6 8 15.6 5 17.6\" stroke=\"#8a5a3a\" stroke-width=\"0.3\" stroke-dasharray=\"0.8 0.4\" fill=\"none\"/>");
Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis7126, int _argc7119, V i_7125, V _a7122, V _a7123, V _a7124, V[] _rest7120) => {
double t_7127 = 0;
double x_7128 = 0;
double y_7129 = 0;
t_7127 = (ToNum(i_7125) / 11D);
x_7128 = ((24D - (19D * t_7127)) + 1.2);
y_7129 = (1.4 + (16D * t_7127));
m_7026.V(Call(parc_7028, V.Undef, Call(f1_16, V.Undef, ((V)(x_7128))), Call(f1_16, V.Undef, ((V)(y_7129))), ((V)(2.4)), ((V)(1.1)), ((V)((-38D))), GetIdx(PC_7029, (ToNum(i_7125) % 4D))));
return default;
}, 1, "", true));
m_7026.V(Add(Add(Add(Add(Add(Call(vil_7027, V.Undef, ((V)(21.4)), ((V)(3.8)), ((V)("Gevrey")), ((V)(1D))), Call(vil_7027, V.Undef, ((V)(17.2)), ((V)(7.6)), ((V)("Nuits")), ((V)(1D)))), Call(vil_7027, V.Undef, ((V)(12.4)), ((V)(11.8)), ((V)("Beaune")), ((V)(1D)))), Call(vil_7027, V.Undef, ((V)(8.8)), ((V)(15D)), ((V)("Meursault")), ((V)(1D)))), Call(cart_7030, V.Undef, ((V)(1D)), ((V)("Bourgogne")), ((V)("C\u00d4TE D'OR")))), Call(rose_7031, V.Undef, ((V)(26.2)), ((V)(2.8)))));
}
return ((V)(string.Concat(m_7026.Str, string.Concat("<rect width=\"", NumStr(W2_7024), "\" height=\"", NumStr(H2_7025), "\" fill=\"url(#k64v)\"/><rect width=\"", NumStr(W2_7024), "\" height=\"", NumStr(H2_7025), "\" fill=\"none\" stroke=\"#6a4a2a\" stroke-width=\"0.25\"/>"))));
return default;
}, 1, "", true);
s_7015 = new JsStrBuf("");
InvokeC(Arr(((V)((-25D))), ((V)(25D))), "forEach", ref _mc7165[559], Fn((V _arrowThis7138, int _argc7130, V cx_7136, V j_7137, V _a7134, V _a7135, V[] _rest7131) => {
MC[] _mc7149 = _mc;
double LY_7139 = 0;
V grain_7140 = default;
V face_7141 = default;
LY_7139 = ((Y0_7010 + FH_7009) + 3.6);
s_7015.V(Call(WD_4358, V.Undef, C_7005, ((V)(((ToNum(cx_7136) - (FW_7008 / 2D)) - 8D))), ((V)(((Y0_7010 + FH_7009) + 6D))), ((V)(0.04)), ((V)(string.Concat("<ellipse cx=\"", NumStr(((FW_7008 / 2D) + 8D)), "\" cy=\"14\" rx=\"", NumStr(((FW_7008 / 2D) + 5D)), "\" ry=\"16\" fill=\"#ffd890\" opacity=\"0.18\" filter=\"url(#m11b8)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.14;0.24;0.14")), ((V)(9D)), ((V)((ToNum(j_7137) * 2D))), Call(SPL_15, V.Undef, ((V)(2D))))), "</ellipse>")))));
s_7015.V(Call(shW_6370, V.Undef, C_7005, ((V)((ToNum(cx_7136) - (FW_7008 / 2D)))), ((V)((Y0_7010 + FH_7009))), ((V)(FW_7008)), ((V)(FH_7009)), ((V)(0.6)), ((V)(0.38))));
grain_7140 = InvokeC(Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis7148, int _argc7142, V _a7144, V _a7145, V _a7146, V _a7147, V[] _rest7143) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7006, V.Undef)) * (FW_7008 - 8D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7006, V.Undef)) * FH_7009))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((2D + (ToNum(Call(R_7006, V.Undef)) * 6D)))))), "\" stroke=\"#2e1a0e\" stroke-width=\"0.18\" opacity=\"0.5\"/>")));
}, 0, "", true)), "join", ref _mc7149[556], ((V)("")));
face_7141 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"", NumStr(FW_7008), "\" height=\"", NumStr(FH_7009), "\" fill=\"url(#k64w)\"/>", ToStr(grain_7140), "<path d=\"M0 0L2.2 2.2M", NumStr(FW_7008), " 0L", NumStr((FW_7008 - 2.2)), " 2.2M0 ", NumStr(FH_7009), "L2.2 ", NumStr((FH_7009 - 2.2)), "M", NumStr(FW_7008), " ", NumStr(FH_7009), "L", NumStr((FW_7008 - 2.2)), " ", NumStr((FH_7009 - 2.2)), "\" stroke=\"#1e1008\" stroke-width=\"0.2\"/><rect x=\"0.25\" y=\"0.25\" width=\"", NumStr((FW_7008 - 0.5)), "\" height=\"", NumStr((FH_7009 - 0.5)), "\" fill=\"none\" stroke=\"#7a5236\" stroke-width=\"0.3\"/>")).S(string.Concat("<rect x=\"2.2\" y=\"2.2\" width=\"", NumStr((FW_7008 - 4.4)), "\" height=\"", NumStr((FH_7009 - 4.4)), "\" fill=\"none\" stroke=\"url(#k64g)\" stroke-width=\"0.9\"/><rect x=\"2.65\" y=\"2.65\" width=\"", NumStr((FW_7008 - 5.3)), "\" height=\"", NumStr((FH_7009 - 5.3)), "\" fill=\"#efe6d2\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis7157, int _argc7150, V i_7156, V _a7153, V _a7154, V _a7155, V[] _rest7151) => {
return ((V)(string.Concat("<path d=\"M2.7 ", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(i_7156) * 1.55)))))), "H", NumStr((FW_7008 - 2.7)), "\" stroke=\"#d8ccb2\" stroke-width=\"0.08\" opacity=\"0.45\"/>")));
}, 1, "", true)), "join", ref _mc7149[557], ((V)("")))).S(string.Concat("<rect x=\"6.3\" y=\"5.7\" width=\"29.4\" height=\"18.6\" fill=\"#fbf6ea\"/><g transform=\"translate(6.8 6.2)\">", ToStr(Call(mapArt_7014, V.Undef, ((V)((Truthy(j_7137) ? "bgn" : "bdx"))))), "</g><path d=\"M2.65 2.65H14L6 27.35H2.65Z\" fill=\"#ffffff\" opacity=\"0.07\"/><path d=\"M17 2.65H20L12 27.35H9Z\" fill=\"#ffffff\" opacity=\"0.05\"/>")).End()));
s_7015.V(Call(box3_4356, V.Undef, C_7005, Lit(ref _sh[311], _ln[311], Arr(cx_7136, ((V)(Y0_7010)), ((V)(1.3))), ((V)(FW_7008)), ((V)(FH_7009)), ((V)(2.6)), ((V)("#4a2a18")), ((V)(0.3)), Lit(ref _sh[310], _ln[310], face_7141, InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis7164, int _argc7158, V _a7160, V _a7161, V _a7162, V _a7163, V[] _rest7159) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7006, V.Undef)) * 32D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_7006, V.Undef)) * 1.8)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_7006, V.Undef)) * 5D)))))), "\" stroke=\"#2e1a0e\" stroke-width=\"0.18\" opacity=\"0.5\"/>")));
}, 0, "", true)), "join", ref _mc7149[558], ((V)("")))))));
s_7015.V(Call(WD_4358, V.Undef, C_7005, ((V)((ToNum(cx_7136) - (FW_7008 / 2D)))), ((V)(((Y0_7010 + FH_7009) + 0.2))), ((V)(2.65)), ((V)(string.Concat("<path d=\"M9 0H", NumStr((FW_7008 - 9D)), "L", NumStr(FW_7008), " ", NumStr(FH_7009), "H0Z\" fill=\"url(#k64l)\" opacity=\"0.5\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.42;0.58;0.42")), ((V)(9D)), ((V)((ToNum(j_7137) * 2D))), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>")))));
s_7015.V(Add(Add(Add(Call(cyl3_4357, V.Undef, C_7005, Arr(cx_7136, ((V)((LY_7139 + 1D))), ((V)(0D))), Arr(cx_7136, ((V)((LY_7139 + 1D))), ((V)(0.6))), ((V)(1.5)), BR_7007, Lit(ref _sh[312], _ln[312], ((V)(16D)), ((V)("gloss")))), Call(line3_4363, V.Undef, C_7005, Arr(Arr(cx_7136, ((V)((LY_7139 + 1D))), ((V)(0.6))), Arr(cx_7136, ((V)((LY_7139 + 2.4))), ((V)(2.2))), Arr(cx_7136, ((V)((LY_7139 + 1.4))), ((V)(4.2)))), ((V)(0.55)), Call(shade_10, V.Undef, BR_7007, ((V)(0.85))))), Call(cyl3_4357, V.Undef, C_7005, Arr(((V)((ToNum(cx_7136) - 10D))), ((V)(LY_7139)), ((V)(4.6))), Arr(Add(cx_7136, ((V)(10D))), ((V)(LY_7139)), ((V)(4.6))), ((V)(1.25)), BR_7007, Lit(ref _sh[313], _ln[313], ((V)(16D)), ((V)("gloss")), Call(shade_10, V.Undef, BR_7007, ((V)(1.1)))))), Call(line3_4363, V.Undef, C_7005, Arr(Arr(((V)((ToNum(cx_7136) - 9.4))), ((V)((LY_7139 - 1D))), ((V)(5.35))), Arr(Add(cx_7136, ((V)(9.4))), ((V)((LY_7139 - 1D))), ((V)(5.35)))), ((V)(0.4)), ((V)("#fff2c4")), ((V)("opacity=\"0.9\"")))));
return default;
}, 2, "", true));
s_7015.V(Call(shW_6370, V.Undef, C_7005, ((V)((-48D))), ((V)((RY_7011 + 1D))), ((V)(96D)), ((V)(2D)), ((V)(1D)), ((V)(0.25))));
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _mc7165[560], Fn((V _arrowThis7173, int _argc7166, V x_7172, V _a7169, V _a7170, V _a7171, V[] _rest7167) => {
return ((V)(s_7015.V(Add(Call(cyl3_4357, V.Undef, C_7005, Arr(x_7172, ((V)(RY_7011)), ((V)(0D))), Arr(x_7172, ((V)(RY_7011)), ((V)(0.6))), ((V)(1.4)), BR_7007, Lit(ref _sh[314], _ln[314], ((V)(16D)), ((V)("gloss")))), Call(cyl3_4357, V.Undef, C_7005, Arr(x_7172, ((V)(RY_7011)), ((V)(0.6))), Arr(x_7172, ((V)(RY_7011)), ((V)(RZ_7012))), ((V)(0.4)), BR_7007, Lit(ref _sh[315], _ln[315], ((V)(10D)))))).Str));
}, 1, "", true));
s_7015.V(Call(cyl3_4357, V.Undef, C_7005, Arr(((V)((-48D))), ((V)(RY_7011)), ((V)(RZ_7012))), Arr(((V)(48D)), ((V)(RY_7011)), ((V)(RZ_7012))), ((V)(0.7)), BR_7007, Lit(ref _sh[316], _ln[316], ((V)(14D)), ((V)("gloss")))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc7165[561], Fn((V _arrowThis7181, int _argc7174, V sg_7180, V _a7177, V _a7178, V _a7179, V[] _rest7175) => {
return ((V)(s_7015.V(Add(Call(cyl3_4357, V.Undef, C_7005, Arr(((V)((ToNum(sg_7180) * 48D))), ((V)(RY_7011)), ((V)(RZ_7012))), Arr(((V)((ToNum(sg_7180) * 48.8))), ((V)(RY_7011)), ((V)(RZ_7012))), ((V)(1D)), BR_7007, Lit(ref _sh[317], _ln[317], ((V)(14D)), ((V)("gloss")))), Call(sp3_6365, V.Undef, C_7005, Arr(((V)((ToNum(sg_7180) * 49.9))), ((V)(RY_7011)), ((V)(RZ_7012))), ((V)(1.1)), BR_7007))).Str));
}, 1, "", true));
InvokeC(Arr(((V)("ladle")), ((V)("skim")), ((V)("slot")), ((V)("whisk")), ((V)("fish")), ((V)("fork")), ((V)("brush"))), "forEach", ref _mc7165[569], Fn((V _arrowThis7190, int _argc7182, V u_7188, V i_7189, V _a7186, V _a7187, V[] _rest7183) => {
MC[] _mc7217 = _mc;
double x_7191 = 0;
double y1_7192 = 0;
double zH_7193 = 0;
V g_7194 = default;
V nk_7195 = default;
x_7191 = ((-39D) + (ToNum(i_7189) * 13D));
y1_7192 = (HY_7013 - 8.8);
zH_7193 = (RZ_7012 + 0.6);
g_7194 = Add(Add(Add(Call(WD_4358, V.Undef, C_7005, ((V)(x_7191)), ((V)(HY_7013)), ((V)((RZ_7012 + 0.2))), ((V)(string.Concat("<circle r=\"0.75\" fill=\"none\" stroke=\"", ToStr(BR_7007), "\" stroke-width=\"0.32\"/>")))), Call(line3_4363, V.Undef, C_7005, Arr(Arr(((V)(x_7191)), ((V)((HY_7013 - 0.6))), ((V)(RZ_7012))), Arr(((V)(x_7191)), ((V)((HY_7013 - 7.6))), ((V)((RZ_7012 + 0.25))))), ((V)(1.35)), ((V)("#8a6438")))), Call(line3_4363, V.Undef, C_7005, Arr(Arr(((V)((x_7191 - 0.32))), ((V)((HY_7013 - 1D))), ((V)((RZ_7012 + 0.1)))), Arr(((V)((x_7191 - 0.32))), ((V)((HY_7013 - 7.2))), ((V)((RZ_7012 + 0.35))))), ((V)(0.35)), ((V)("#c8a070")), ((V)("opacity=\"0.8\"")))), Call(cyl3_4357, V.Undef, C_7005, Arr(((V)(x_7191)), ((V)((HY_7013 - 7.6))), ((V)((RZ_7012 + 0.25)))), Arr(((V)(x_7191)), ((V)(y1_7192)), ((V)((RZ_7012 + 0.3)))), ((V)((SEqS(u_7188, "brush") ? 1.05 : 0.78))), BR_7007, Lit(ref _sh[318], _ln[318], ((V)(12D)), ((V)("gloss")))));
nk_7195 = Fn((V _arrowThis7203, int _argc7196, V L_7202, V _a7199, V _a7200, V _a7201, V[] _rest7197) => {
return Add(Call(line3_4363, V.Undef, C_7005, Arr(Arr(((V)(x_7191)), ((V)(y1_7192)), ((V)((RZ_7012 + 0.3)))), Arr(((V)(x_7191)), ((V)((y1_7192 - ToNum(L_7202)))), ((V)(zH_7193)))), ((V)(0.55)), Call(shade_10, V.Undef, BR_7007, ((V)(0.9)))), Call(line3_4363, V.Undef, C_7005, Arr(Arr(((V)((x_7191 - 0.12))), ((V)(y1_7192)), ((V)((RZ_7012 + 0.35)))), Arr(((V)((x_7191 - 0.12))), ((V)((y1_7192 - ToNum(L_7202)))), ((V)(zH_7193)))), ((V)(0.15)), ((V)("#fff0c0")), ((V)("opacity=\"0.7\""))));
}, 1, "", true);
if (SEqS(u_7188, "ladle")) {
g_7194 = Add(g_7194, Add(Add(Call(nk_7195, V.Undef, ((V)(4.4))), Call(sp3_6365, V.Undef, C_7005, Arr(((V)(x_7191)), ((V)((y1_7192 - 6.8))), ((V)((RZ_7012 + 1.2)))), ((V)(2.5)), BR_7007)), Call(line3_4363, V.Undef, C_7005, Arr(Arr(((V)((x_7191 - 2.2))), ((V)((y1_7192 - 6.2))), ((V)((RZ_7012 + 1.4)))), Arr(((V)((x_7191 + 2.2))), ((V)((y1_7192 - 6.2))), ((V)((RZ_7012 + 1.4))))), ((V)(0.25)), ((V)("#fff0c0")))));
} else {
if (SEqS(u_7188, "skim")) {
double r_7204 = 0;
JsStrBuf m_7205 = null;
g_7194 = Add(g_7194, Call(nk_7195, V.Undef, ((V)(4D))));
r_7204 = 3.1;
m_7205 = JsStrBuf.Local("");
{
double q_7206 = 0;
q_7206 = (-2.4);
while (true) {
if (!((q_7206 <= 2.41))) break;
double h_7208 = 0;
h_7208 = System.Math.Sqrt(((r_7204 * r_7204) - (q_7206 * q_7206)));
m_7205.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)(q_7206)))), " ", ToStr(Call(f1_16, V.Undef, ((V)((-h_7208))))), "V", ToStr(Call(f1_16, V.Undef, ((V)(h_7208)))), "M", ToStr(Call(f1_16, V.Undef, ((V)((-h_7208))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(q_7206)))), "H", ToStr(Call(f1_16, V.Undef, ((V)(h_7208)))), "\" stroke=\"", ToStr(BR_7007), "\" stroke-width=\"0.14\"/>"));
q_7206 = (q_7206 + 0.8);
}
}
g_7194 = Add(g_7194, Call(WD_4358, V.Undef, C_7005, ((V)(x_7191)), ((V)(((y1_7192 - 4D) - r_7204))), ((V)(zH_7193)), ((V)(string.Concat("<circle r=\"", NumStr(r_7204), "\" fill=\"#2a1a0c\" opacity=\"0.15\"/>", m_7205.Str, "<circle r=\"", NumStr(r_7204), "\" fill=\"none\" stroke=\"url(#k64b)\" stroke-width=\"0.55\"/>")))));
} else {
if (SEqS(u_7188, "slot")) {
g_7194 = Add(g_7194, Add(Call(nk_7195, V.Undef, ((V)(3.4))), Call(WD_4358, V.Undef, C_7005, ((V)(x_7191)), ((V)((y1_7192 - 6.6))), ((V)(zH_7193)), ((V)(string.Concat("<ellipse rx=\"2.3\" ry=\"3.3\" fill=\"url(#k64b)\" stroke=\"#8a6420\" stroke-width=\"0.2\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-1.1))), ((V)(0D)), ((V)(1.1))), "map", ref _mc7217[562], Fn((V _arrowThis7216, int _argc7209, V sx_7215, V _a7212, V _a7213, V _a7214, V[] _rest7210) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(sx_7215) - 0.25))))), "\" y=\"-1.8\" width=\"0.5\" height=\"3.2\" rx=\"0.25\" fill=\"#3a2810\"/>")));
}, 1, "", true)), "join", ref _mc7217[563], ((V)("")))), "<ellipse cx=\"-0.9\" cy=\"-1.8\" rx=\"0.6\" ry=\"1\" fill=\"#ffffff\" opacity=\"0.35\"/>"))))));
} else {
if (SEqS(u_7188, "whisk")) {
g_7194 = Add(g_7194, Call(WD_4358, V.Undef, C_7005, ((V)(x_7191)), ((V)(y1_7192)), ((V)(zH_7193)), InvokeC(InvokeC(Arr(((V)(2.6)), ((V)(1.8)), ((V)(0.9)), ((V)(0.2))), "map", ref _mc7217[564], Fn((V _arrowThis7226, int _argc7218, V w_7224, V j_7225, V _a7222, V _a7223, V[] _rest7219) => {
return ((V)(string.Concat("<path d=\"M0 0C", NumStr((-ToNum(w_7224))), " 3 ", NumStr((-ToNum(w_7224))), " 7.6 0 8.8C", ToStr(w_7224), " 7.6 ", ToStr(w_7224), " 3 0 0Z\" fill=\"none\" stroke=\"", (NumTruthy((ToNum(j_7225) % 2D)) ? "#b8bec4" : "#e4e8ec"), "\" stroke-width=\"0.22\"/>")));
}, 2, "", true)), "join", ref _mc7217[565], ((V)("")))));
} else {
if (SEqS(u_7188, "fish")) {
g_7194 = Add(g_7194, Add(Call(nk_7195, V.Undef, ((V)(3D))), Call(WD_4358, V.Undef, C_7005, ((V)(x_7191)), ((V)((y1_7192 - 3D))), ((V)(zH_7193)), ((V)(string.Concat("<path d=\"M-1.4 0H1.4L2.8 8.2Q0 9.2 -2.8 8.2Z\" fill=\"url(#k64b)\" stroke=\"#8a6420\" stroke-width=\"0.2\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-1.2))), ((V)((-0.4))), ((V)(0.4)), ((V)(1.2))), "map", ref _mc7217[566], Fn((V _arrowThis7234, int _argc7227, V sx_7233, V _a7230, V _a7231, V _a7232, V[] _rest7228) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(sx_7233) * 0.8))))), " 1.6L", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(sx_7233) * 1.3))))), " 7\" stroke=\"#3a2810\" stroke-width=\"0.4\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _mc7217[567], ((V)(""))))))))));
} else {
if (SEqS(u_7188, "fork")) {
g_7194 = Add(g_7194, Add(Call(nk_7195, V.Undef, ((V)(1.2))), Call(WD_4358, V.Undef, C_7005, ((V)(x_7191)), ((V)((y1_7192 - 1.2))), ((V)(zH_7193)), ((V)("<path d=\"M-1.3 0H1.3V1.2H-1.3Z\" fill=\"url(#k64b)\"/><path d=\"M-1.1 1.2V8.4L-0.75 9.4L-0.4 8.4V1.2ZM0.4 1.2V8.4L0.75 9.4L1.1 8.4V1.2Z\" fill=\"url(#k64b)\" stroke=\"#8a6420\" stroke-width=\"0.12\"/>")))));
} else {
g_7194 = Add(g_7194, Call(WD_4358, V.Undef, C_7005, ((V)(x_7191)), ((V)(y1_7192)), ((V)(zH_7193)), ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis7242, int _argc7235, V j_7241, V _a7238, V _a7239, V _a7240, V[] _rest7236) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)(((-0.9) + (ToNum(j_7241) * 0.22)))))), " 0L", ToStr(Call(f1_16, V.Undef, ((V)(((-1.3) + (ToNum(j_7241) * 0.32)))))), " 5.6\" stroke=\"", (NumTruthy((ToNum(j_7241) % 2D)) ? "#e8d8b0" : "#d8c494"), "\" stroke-width=\"0.3\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _mc7217[568], ((V)("")))).S("<path d=\"M-1.3 5.2H1.3\" stroke=\"#c8a868\" stroke-width=\"0.4\" opacity=\"0.6\"/>").End()))));
}
}
}
}
}
}
s_7015.V(Call(swayAt_4364, V.Undef, C_7005, Arr(((V)(x_7191)), ((V)((HY_7013 + 0.4))), ((V)(RZ_7012))), ((V)(1.1)), ((V)((4.8 + (ToNum(i_7189) * 0.37)))), ((V)((ToNum(i_7189) * 0.7))), g_7194));
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-39D))), ((V)((-26D))), ((V)((-13D))), ((V)(0D)), ((V)(13D)), ((V)(26D)), ((V)(39D))), "forEach", ref _mc7165[570], Fn((V _arrowThis7250, int _argc7243, V x_7249, V _a7246, V _a7247, V _a7248, V[] _rest7244) => {
return ((V)(s_7015.V(Call(sHook_6371, V.Undef, C_7005, x_7249, ((V)((RY_7011 + 0.85))), ((V)((RZ_7012 + 0.75))), ((V)(0.75)), ((V)("#b88a32")))).Str));
}, 1, "", true));
return Lit(ref _sh[319], _ln[319], ((V)(JsStrBuf.Begin().V(DEF19_4360).S("<defs><linearGradient id=\"k64w\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6a3e22\"/><stop offset=\"0.5\" stop-color=\"#4a2a18\"/><stop offset=\"1\" stop-color=\"#341c0e\"/></linearGradient>").S("<linearGradient id=\"k64g\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b0\"/><stop offset=\"0.35\" stop-color=\"#e2b456\"/><stop offset=\"0.7\" stop-color=\"#b38432\"/><stop offset=\"1\" stop-color=\"#f2d488\"/></linearGradient>").S("<linearGradient id=\"k64b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.4\"><stop offset=\"0\" stop-color=\"#a87a2a\"/><stop offset=\"0.4\" stop-color=\"#f6dc8a\"/><stop offset=\"0.7\" stop-color=\"#c99a3e\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient>").S("<linearGradient id=\"k64l\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffe6a8\" stop-opacity=\"0.65\"/><stop offset=\"0.55\" stop-color=\"#ffe0a0\" stop-opacity=\"0.18\"/><stop offset=\"1\" stop-color=\"#ffe0a0\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"k64v\" cx=\"50%\" cy=\"50%\" r=\"70%\"><stop offset=\"0.55\" stop-color=\"#8a5a2a\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#8a5a2a\" stop-opacity=\"0.45\"/></radialGradient>").S("<pattern id=\"k64h\" width=\"0.5\" height=\"0.5\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.5L0.5 0\" stroke=\"#5a4020\" stroke-width=\"0.06\" opacity=\"0.6\"/></pattern></defs>").End())), ((V)(s_7015.Str)), InvokeC(C_7005, "bb", ref _mc7165[571], ((V)(3D))));
return default;
}, 1, "", true), ref _ic7251[446]);
return D_6989;
return default;
}, 1, "", true), ref _ic1450[447]);
SetC(N_70, "smart27", Fn((V _arrowThis7259, int _argc7252, V S_7258, V _a7255, V _a7256, V _a7257, V[] _rest7253) => {
IC[] _ic7519 = _ic;
V D_7260 = default;
D_7260 = Lit(ref _sh[320], _ln[320], ((V)(122D)), ((V)(14D)), ((V)("wall")), ((V)(40D)), Fn((V _arrowThis7267, int _argc7261, V _a7263, V _a7264, V _a7265, V _a7266, V[] _rest7262) => {
return Arr();
}, 0, "build", true));
SetC(D_7260, "fx", Fn((V _arrowThis7275, int _argc7268, V ctx_7274, V _a7271, V _a7272, V _a7273, V[] _rest7269) => {
MC[] _mc7413 = _mc;
IC[] _ic7290 = _ic;
V C_7276 = default;
V k_7277 = default;
double PX_7278 = 0;
double PW_7279 = 0;
double PY0_7280 = 0;
double PH_7281 = 0;
V CH_7282 = default;
V s_7283 = default;
V RC_7284 = default;
V dish_7285 = default;
V KT_7286 = default;
JsStrBuf ui_7287 = null;
V orb_7288 = default;
V SP_7289 = default;
C_7276 = Call(camW_4353, V.Undef, ctx_7274);
k_7277 = GetC(C_7276, "k", ref _ic7290[448]);
PX_7278 = (-58D);
PW_7279 = 64D;
PY0_7280 = 12D;
PH_7281 = 42D;
CH_7282 = ((V)("#d8b878"));
Call(ext_4359, V.Undef, C_7276, Arr(Arr(((V)((-62D))), ((V)(((PY0_7280 + PH_7281) + 6D))), ((V)(0D))), Arr(((V)(60D)), ((V)(8D)), ((V)(0D))), Arr(((V)(60D)), ((V)(8D)), ((V)(12D)))));
s_7283 = Add(Call(WD_4358, V.Undef, C_7276, ((V)((PX_7278 - 5D))), ((V)(((PY0_7280 + PH_7281) + 5D))), ((V)(0.04)), ((V)(string.Concat("<rect width=\"", NumStr((PW_7279 + 10D)), "\" height=\"", NumStr((PH_7281 + 10D)), "\" rx=\"6\" fill=\"#ffcf7a\" opacity=\"0.2\" filter=\"url(#m11b8)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.16;0.26;0.16")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</rect>")))), Call(shW_6370, V.Undef, C_7276, ((V)(PX_7278)), ((V)((PY0_7280 + PH_7281))), ((V)(PW_7279)), ((V)(PH_7281)), ((V)(0.8)), ((V)(0.35))));
RC_7284 = Arr(Lit(ref _sh[321], _ln[321], ((V)("Saffron Risotto")), ((V)("4 servings \u00b7 35 min")), Arr(((V)("Toast the rice in butter")), ((V)("Ladle in warm stock")), ((V)("Fold in saffron + parmesan"))), ((V)("18:00")), Arr(((V)("Arborio")), ((V)("Saffron")), ((V)("Parmesan")), ((V)("Shallot")))), Lit(ref _sh[322], _ln[322], ((V)("Lemon Meringue Tart")), ((V)("8 slices \u00b7 1 h 10")), Arr(((V)("Blind-bake the pastry")), ((V)("Whisk the lemon curd")), ((V)("Torch the meringue"))), ((V)("25:00")), Arr(((V)("Lemons")), ((V)("Eggs")), ((V)("Butter")), ((V)("Sugar")))), Lit(ref _sh[323], _ln[323], ((V)("Coq au Vin")), ((V)("6 servings \u00b7 2 h")), Arr(((V)("Brown the chicken")), ((V)("Deglaze with Burgundy")), ((V)("Simmer with mushrooms"))), ((V)("90:00")), Arr(((V)("Chicken")), ((V)("Burgundy")), ((V)("Mushrooms")), ((V)("Onions")))));
dish_7285 = Fn((V _arrowThis7298, int _argc7291, V i_7297, V _a7294, V _a7295, V _a7296, V[] _rest7292) => {
MC[] _mc7323 = _mc;
V Q_7299 = default;
V pt_7300 = default;
JsStrBuf o_7301 = null;
Q_7299 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("dish27").V(i_7297).End())));
pt_7300 = FnTup((V _arrowThis7310, int _argc7302, V rx_7308, V ry_7309, V _a7306, V _a7307, V[] _rest7303) => {
double a_7311 = 0;
double d_7312 = 0;
a_7311 = ((ToNum(Call(Q_7299, V.Undef)) * 2D) * PI_11);
d_7312 = (System.Math.Sqrt(ToNum(Call(Q_7299, V.Undef))) * 0.88);
return new Tup(((V)((13D + ((FdLibm.Cos(a_7311) * ToNum(rx_7308)) * d_7312)))), ((V)((22D + ((FdLibm.Sin(a_7311) * ToNum(ry_7309)) * d_7312)))));
return default;
}, 2, "", true);
o_7301 = JsStrBuf.Local(string.Concat("<circle cx=\"13.4\" cy=\"22.6\" r=\"8.2\" fill=\"#000000\" opacity=\"0.35\" filter=\"url(#m12b1)\"/><circle cx=\"13\" cy=\"22\" r=\"8\" fill=\"#efe4cc\"/><circle cx=\"13\" cy=\"22\" r=\"7.7\" fill=\"none\" stroke=\"", ToStr(CH_7282), "\" stroke-width=\"0.25\"/><circle cx=\"13\" cy=\"22\" r=\"5.6\" fill=\"#f8f0de\"/>"));
if (SEqN(i_7297, 0D)) {
o_7301.S("<ellipse cx=\"13\" cy=\"22.2\" rx=\"4.6\" ry=\"3.8\" fill=\"#e6b648\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(40D)), Fn((V _arrowThis7319, int _argc7313, V _a7315, V _a7316, V _a7317, V _a7318, V[] _rest7314) => {
V x_7320 = default;
V y_7321 = default;
{ Tup _t7322 = CallT(pt_7300, V.Undef, ((V)(4.4)), ((V)(3.6))).Listed();
x_7320 = _t7322.Get(0);
y_7321 = _t7322.Get(1);
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, x_7320)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7321)), "\" rx=\"0.42\" ry=\"0.22\" fill=\"#f6dc8a\"/>")));
return default;
}, 0, "", true)), "join", ref _mc7323[572], ((V)("")))).V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis7330, int _argc7324, V _a7326, V _a7327, V _a7328, V _a7329, V[] _rest7325) => {
V x_7331 = default;
V y_7332 = default;
{ Tup _t7333 = CallT(pt_7300, V.Undef, ((V)(3.6)), ((V)(3D))).Listed();
x_7331 = _t7333.Get(0);
y_7332 = _t7333.Get(1);
}
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, x_7331)), " ", ToStr(Call(f1_16, V.Undef, y_7332)), "l", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(Q_7299, V.Undef)) - 0.5) * 1.4))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(Q_7299, V.Undef)) - 0.5) * 1D))))), "\" stroke=\"#c83a1e\" stroke-width=\"0.18\"/>")));
return default;
}, 0, "", true)), "join", ref _mc7323[573], ((V)("")))).S("<path d=\"M11 20.6l1.6 -0.4l0.4 1.2l-1.4 0.3z M14.6 23l1.4 0.2l-0.2 1.1l-1.3 -0.3z\" fill=\"#fbf6ea\" opacity=\"0.9\"/><ellipse cx=\"14.4\" cy=\"20.6\" rx=\"0.9\" ry=\"0.45\" transform=\"rotate(-30 14.4 20.6)\" fill=\"#5a8a3a\"/><ellipse cx=\"15.2\" cy=\"21\" rx=\"0.8\" ry=\"0.4\" transform=\"rotate(20 15.2 21)\" fill=\"#6a9a4a\"/>");
} else {
if (SEqN(i_7297, 1D)) {
o_7301.S("<circle cx=\"13\" cy=\"22\" r=\"4.9\" fill=\"#cf9a58\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(22D)), Fn((V _arrowThis7341, int _argc7334, V j_7340, V _a7337, V _a7338, V _a7339, V[] _rest7335) => {
double a_7342 = 0;
a_7342 = (((ToNum(j_7340) / 22D) * 2D) * PI_11);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((13D + (FdLibm.Cos(a_7342) * 4.9)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((22D + (FdLibm.Sin(a_7342) * 4.9)))))), "\" r=\"0.55\" fill=\"#b88040\"/>")));
return default;
}, 1, "", true)), "join", ref _mc7323[574], ((V)("")))).S("<circle cx=\"13\" cy=\"22\" r=\"4.1\" fill=\"#f0cc3a\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2D)), ((V)((-1.2)))), Arr(((V)((-2D))), ((V)((-1.2)))), Arr(((V)(2D)), ((V)(1.4))), Arr(((V)((-2D))), ((V)(1.4))), Arr(((V)(0D)), ((V)(2.6))), Arr(((V)(0D)), ((V)((-2.6))))), "map", ref _mc7323[575], Fn((V _arrowThis7354, int _argc7343, V _a7345, V _a7346, V _a7347, V _a7348, V[] _rest7344) => {
V dx_7351 = default;
V dy_7353 = default;
{ V _t7349 = ListOf(_a7345);
{ V _t7350 = GetIdx(_t7349, 0D);
dx_7351 = _t7350; }
{ V _t7352 = GetIdx(_t7349, 1D);
dy_7353 = _t7352; }
}
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(13D)), dx_7351))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(22D)), dy_7353))), "\" r=\"1\" fill=\"#fbf6ea\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(12.7)), dx_7351))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(21.6)), dy_7353))), "\" r=\"0.38\" fill=\"#d8a060\"/>")));
}, 1, "", true)), "join", ref _mc7323[576], ((V)(""))));
} else {
o_7301.S("<ellipse cx=\"13\" cy=\"22\" rx=\"4.8\" ry=\"4\" fill=\"#5e1a1e\"/><ellipse cx=\"11.8\" cy=\"20.6\" rx=\"2.2\" ry=\"0.9\" fill=\"#8a3036\" opacity=\"0.6\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(11.4)), ((V)(22.4)), ((V)(1.8)), ((V)(1.1))), Arr(((V)(14.6)), ((V)(21.2)), ((V)(1.6)), ((V)(1D))), Arr(((V)(13.6)), ((V)(24D)), ((V)(1.5)), ((V)(0.9)))), "map", ref _mc7323[577], Fn((V _arrowThis7370, int _argc7355, V _a7357, V _a7358, V _a7359, V _a7360, V[] _rest7356) => {
V x_7363 = default;
V y_7365 = default;
V a_7367 = default;
V b_7369 = default;
{ V _t7361 = ListOf(_a7357);
{ V _t7362 = GetIdx(_t7361, 0D);
x_7363 = _t7362; }
{ V _t7364 = GetIdx(_t7361, 1D);
y_7365 = _t7364; }
{ V _t7366 = GetIdx(_t7361, 2D);
a_7367 = _t7366; }
{ V _t7368 = GetIdx(_t7361, 3D);
b_7369 = _t7368; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_7363), "\" cy=\"", ToStr(y_7365), "\" rx=\"", ToStr(a_7367), "\" ry=\"", ToStr(b_7369), "\" fill=\"#b87448\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_7363) - 0.3))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_7365) - 0.3))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(a_7367) * 0.5))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(b_7369) * 0.4))))), "\" fill=\"#d89a6a\"/>")));
}, 1, "", true)), "join", ref _mc7323[578], ((V)("")))).S("<path d=\"M15.6 23.4a0.9 0.9 0 0 1 1.8 0z M10 20.4a0.8 0.8 0 0 1 1.6 0z\" fill=\"#e0d0b0\"/><circle cx=\"10.4\" cy=\"23.8\" r=\"0.5\" fill=\"#e07a30\"/><circle cx=\"16.4\" cy=\"21.4\" r=\"0.45\" fill=\"#e07a30\"/><circle cx=\"12.4\" cy=\"19.4\" r=\"0.55\" fill=\"#f2ead8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis7377, int _argc7371, V _a7373, V _a7374, V _a7375, V _a7376, V[] _rest7372) => {
V x_7378 = default;
V y_7379 = default;
{ Tup _t7380 = CallT(pt_7300, V.Undef, ((V)(4.2)), ((V)(3.4))).Listed();
x_7378 = _t7380.Get(0);
y_7379 = _t7380.Get(1);
}
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_7378)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7379)), "\" r=\"0.2\" fill=\"#6a9a4a\"/>")));
return default;
}, 0, "", true)), "join", ref _mc7323[579], ((V)(""))));
}
}
return ((V)(o_7301.Str));
return default;
}, 1, "", true);
KT_7286 = Arr(Arr(((V)("1;1;0;0;1")), ((V)("0;0.31;0.333;0.977;1"))), Arr(((V)("0;0;1;1;0;0")), ((V)("0;0.333;0.356;0.643;0.666;1"))), Arr(((V)("0;0;1;1;0")), ((V)("0;0.666;0.689;0.977;1"))));
ui_7287 = new JsStrBuf(string.Concat(string.Concat("<rect width=\"", NumStr(PW_7279), "\" height=\"", NumStr(PH_7281), "\" fill=\"url(#k84g)\"/><text x=\"3\" y=\"4\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"1.3\" fill=\"#c8a868\" letter-spacing=\"0.35\">CHEF'S TABLE</text><text x=\"61\" y=\"4\" text-anchor=\"end\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"1.3\" fill=\"#c8a868\">18:42</text><path d=\"M3 5.6H61\" stroke=\"#5a4a32\" stroke-width=\"0.12\"/>"), string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("translate")), ((V)("0 0;0 0;0 4.4;0 4.4;0 8.8;0 8.8;0 0")), ((V)(10D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.3;0.34;0.63;0.67;0.97;1\"")))), "<rect x=\"24.2\" y=\"17.3\" width=\"25.4\" height=\"3.2\" rx=\"0.6\" fill=\"#f2c66a\" opacity=\"0.13\"/></g>"), string.Concat("<circle cx=\"55\" cy=\"22\" r=\"4.4\" fill=\"none\" stroke=\"#3a3024\" stroke-width=\"0.7\"/><circle cx=\"55\" cy=\"22\" r=\"4.4\" fill=\"none\" stroke=\"#f2c66a\" stroke-width=\"0.7\" stroke-linecap=\"round\" stroke-dasharray=\"27.65\" transform=\"rotate(-90 55 22)\">", ToStr(Call(an_14, V.Undef, ((V)("stroke-dashoffset")), ((V)("27.65;0")), ((V)(10D)), ((V)(0D)))), "</circle>"), string.Concat("<rect x=\"3\" y=\"33.4\" width=\"58\" height=\"0.5\" rx=\"0.25\" fill=\"#3a3024\"/><rect x=\"3\" y=\"33.4\" width=\"20\" height=\"0.5\" rx=\"0.25\" fill=\"#f2c66a\">", ToStr(Call(an_14, V.Undef, ((V)("width")), ((V)("0;58")), ((V)(10D)), ((V)(0D)))), "</rect>")));
InvokeC(RC_7284, "forEach", ref _mc7413[582], Fn((V _arrowThis7389, int _argc7381, V r_7387, V i_7388, V _a7385, V _a7386, V[] _rest7382) => {
MC[] _mc7402 = _mc;
IC[] _ic7391 = _ic;
JsStrBuf g_7390 = null;
g_7390 = new JsStrBuf(JsStrBuf.Begin().V(Call(dish_7285, V.Undef, i_7388)).S(string.Concat("<text x=\"25\" y=\"11.6\" font-family=\"", ToStr(SERIF_6367), "\" font-style=\"italic\" font-size=\"3.2\" fill=\"#f6e2a8\">", ToStr(Call(xe_6366, V.Undef, GetC(r_7387, "t", ref _ic7391[449]))), "</text><text x=\"25\" y=\"14.4\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"1.3\" fill=\"#b89a60\" letter-spacing=\"0.1\">", ToStr(Call(xe_6366, V.Undef, GetC(r_7387, "m", ref _ic7391[450]))), "</text>")).End());
InvokeC(GetC(r_7387, "st", ref _ic7391[451]), "forEach", ref _mc7402[580], Fn((V _arrowThis7400, int _argc7392, V t_7398, V j_7399, V _a7396, V _a7397, V[] _rest7393) => {
double y_7401 = 0;
y_7401 = (19.4 + (ToNum(j_7399) * 4.4));
g_7390.S(string.Concat("<circle cx=\"26\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((y_7401 - 0.5))))), "\" r=\"1.1\" fill=\"none\" stroke=\"", ToStr(CH_7282), "\" stroke-width=\"0.2\"/><text x=\"26\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_7401)))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"1.2\" fill=\"", ToStr(CH_7282), "\">", ToStr(Add(j_7399, ((V)(1D)))), "</text><text x=\"28\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_7401)))), "\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"1.45\" fill=\"#ecd8a6\">", ToStr(Call(xe_6366, V.Undef, t_7398)), "</text>"));
return default;
}, 2, "", true));
g_7390.S(string.Concat("<text x=\"55\" y=\"22.6\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"1.9\" fill=\"#f6e2a8\">", ToStr(GetC(r_7387, "tm", ref _ic7391[452])), "</text><text x=\"55\" y=\"24.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"0.8\" fill=\"#b89a60\" letter-spacing=\"0.2\">MIN</text>"));
InvokeC(GetC(r_7387, "ing", ref _ic7391[453]), "forEach", ref _mc7402[581], Fn((V _arrowThis7411, int _argc7403, V t_7409, V j_7410, V _a7407, V _a7408, V[] _rest7404) => {
double x_7412 = 0;
x_7412 = (3D + (ToNum(j_7410) * 14.6));
g_7390.S(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)(x_7412)))), "\" y=\"36.4\" width=\"13.4\" height=\"3\" rx=\"1.5\" fill=\"#241d16\" stroke=\"#6a5638\" stroke-width=\"0.18\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((x_7412 + 1.6))))), "\" cy=\"37.9\" r=\"0.62\" fill=\"", (LtN(j_7410, 2D) ? "#f2c66a" : "none"), "\" stroke=\"#f2c66a\" stroke-width=\"0.18\"/>", (LtN(j_7410, 2D) ? string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((x_7412 + 1.25))))), " 37.9l0.3 0.3l0.55 -0.6\" stroke=\"#1c1712\" stroke-width=\"0.2\" fill=\"none\"/>") : ""), "<text x=\"", ToStr(Call(f1_16, V.Undef, ((V)((x_7412 + 2.8))))), "\" y=\"38.4\" font-family=\"", ToStr(SANS_6369), "\" font-size=\"1.2\" fill=\"#d8c090\">", ToStr(Call(xe_6366, V.Undef, t_7409)), "</text>"));
return default;
}, 2, "", true));
ui_7287.S(string.Concat("<g opacity=\"", NumStr((Truthy(i_7388) ? 0D : 1D)), "\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), GetI(GetK(KT_7286, i_7388), 0), ((V)(30D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S(" keyTimes=\"").V(GetI(GetK(KT_7286, i_7388), 1)).S("\"").End())))), g_7390.Str, "</g>"));
return default;
}, 2, "", true));
ui_7287.S(string.Concat("<path d=\"M12 0H20L6 ", NumStr(PH_7281), "H0Z\" fill=\"#ffffff\" opacity=\"0.04\"/><rect x=\"0.3\" y=\"0.3\" width=\"", NumStr((PW_7279 - 0.6)), "\" height=\"", NumStr((PH_7281 - 0.6)), "\" rx=\"0.6\" fill=\"none\" stroke=\"url(#k84b)\" stroke-width=\"0.6\"/>"));
s_7283 = Add(s_7283, Call(box3_4356, V.Undef, C_7276, Lit(ref _sh[325], _ln[325], Arr(((V)((PX_7278 + (PW_7279 / 2D)))), ((V)(PY0_7280)), ((V)(0.7))), ((V)(PW_7279)), ((V)(PH_7281)), ((V)(1.4)), ((V)("#1c1712")), ((V)(0.3)), Lit(ref _sh[324], _ln[324], ((V)(ui_7287.Str))))));
InvokeC(Arr(Arr(((V)((PX_7278 + 2.4))), ((V)((PY0_7280 + 2.4)))), Arr(((V)(((PX_7278 + PW_7279) - 2.4))), ((V)((PY0_7280 + 2.4)))), Arr(((V)((PX_7278 + 2.4))), ((V)(((PY0_7280 + PH_7281) - 2.4)))), Arr(((V)(((PX_7278 + PW_7279) - 2.4))), ((V)(((PY0_7280 + PH_7281) - 2.4))))), "forEach", ref _mc7413[583], Fn((V _arrowThis7425, int _argc7414, V _a7416, V _a7417, V _a7418, V _a7419, V[] _rest7415) => {
V x_7422 = default;
V y_7424 = default;
{ V _t7420 = ListOf(_a7416);
{ V _t7421 = GetIdx(_t7420, 0D);
x_7422 = _t7421; }
{ V _t7423 = GetIdx(_t7420, 1D);
y_7424 = _t7423; }
}
return (s_7283 = Add(s_7283, Call(cyl3_4357, V.Undef, C_7276, Arr(x_7422, y_7424, ((V)(1.4))), Arr(x_7422, y_7424, ((V)(1.9))), ((V)(0.85)), CH_7282, Lit(ref _sh[326], _ln[326], ((V)(14D)), ((V)("gloss"))))));
}, 1, "", true));
orb_7288 = Fn((V _arrowThis7437, int _argc7426, V q_7432, V r_7433, V sp_7434, V ph_7435, V[] _rest7427) => {
MC[] _mc7452 = _mc;
V col_7438 = default;
V ty_7439 = default;
V c_7440 = default;
V cx_7441 = default;
V cy_7442 = default;
double Rr_7443 = 0;
V id_7444 = default;
V Q_7445 = default;
JsStrBuf fl_7446 = null;
V body_7447 = default;
V du_7436 = default;
du_7436 = (_argc7426 > 4 ? _rest7427[0] : V.Undef);
{ V _t7448 = sp_7434;
{ V _t7449 = ListOf(_t7448);
{ V _t7450 = GetIdx(_t7449, 0D);
col_7438 = _t7450; }
{ V _t7451 = GetIdx(_t7449, 1D);
ty_7439 = _t7451; }
} }
c_7440 = InvokeC(C_7276, "P", ref _mc7452[584], q_7432);
cx_7441 = GetI(c_7440, 0);
cy_7442 = GetI(c_7440, 1);
Rr_7443 = (ToNum(r_7433) * ToNum(k_7277));
id_7444 = InvokeC(C_7276, "u", ref _mc7452[585], ((V)("ob")));
Q_7445 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("orb").V(col_7438).End())));
fl_7446 = JsStrBuf.Local(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7441) - Rr_7443))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7442) - (Rr_7443 * 0.08)))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((2D * Rr_7443))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 1.1))))), "\" fill=\"", ToStr(col_7438), "\"/>"));
fl_7446.V(InvokeC(Call(rep_18, V.Undef, ((V)((SEqS(ty_7439, "bd") ? 18D : 36D))), Fn((V _arrowThis7459, int _argc7453, V _a7455, V _a7456, V _a7457, V _a7458, V[] _rest7454) => {
V x_7460 = default;
V y_7461 = default;
V sc_7462 = default;
x_7460 = Add(cx_7441, ((V)((((ToNum(Call(Q_7445, V.Undef)) - 0.5) * 1.8) * Rr_7443))));
y_7461 = Add(cy_7442, ((V)(((ToNum(Call(Q_7445, V.Undef)) * Rr_7443) * 0.95))));
sc_7462 = Call(shade_10, V.Undef, col_7438, ((V)((0.75 + (ToNum(Call(Q_7445, V.Undef)) * 0.5)))));
if (SEqS(ty_7439, "th")) {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, x_7460)), " ", ToStr(Call(f1_16, V.Undef, y_7461)), "l", ToStr(Call(f1_16, V.Undef, ((V)((((ToNum(Call(Q_7445, V.Undef)) - 0.5) * 1.4) * ToNum(k_7277)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((ToNum(Call(Q_7445, V.Undef)) - 0.5) * 0.9) * ToNum(k_7277)))))), "\" stroke=\"", (LtN(Call(Q_7445, V.Undef), 0.5) ? "#e85a2a" : "#8a1e10"), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.14 * ToNum(k_7277)))))), "\"/>")));
}
if (SEqS(ty_7439, "bd")) {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_7460)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7461)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.42 * ToNum(k_7277)))))), "\" fill=\"", ToStr(sc_7462), "\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_7460) - (0.12 * ToNum(k_7277))))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_7461) - (0.12 * ToNum(k_7277))))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 * ToNum(k_7277)))))), "\" fill=\"#ffffff\" opacity=\"0.4\"/>")));
}
if (SEqS(ty_7439, "pd")) {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, x_7460)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7461)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_7277)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.32 * ToNum(k_7277)))))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(Q_7445, V.Undef)) * 180D))))), " ", ToStr(Call(f1_16, V.Undef, x_7460)), " ", ToStr(Call(f1_16, V.Undef, y_7461)), ")\" fill=\"", ToStr(sc_7462), "\"/>")));
}
if (SEqS(ty_7439, "cr")) {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, x_7460)), "\" y=\"", ToStr(Call(f1_16, V.Undef, y_7461)), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_7277)))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_7277)))))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(Q_7445, V.Undef)) * 90D))))), " ", ToStr(Call(f1_16, V.Undef, x_7460)), " ", ToStr(Call(f1_16, V.Undef, y_7461)), ")\" fill=\"#ffffff\" stroke=\"#c8c4bc\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.04 * ToNum(k_7277)))))), "\"/>")));
}
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_7460)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7461)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 * ToNum(k_7277)))))), "\" fill=\"", ToStr(sc_7462), "\"/>")));
return default;
}, 0, "", true)), "join", ref _mc7452[586], ((V)(""))));
fl_7446.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, cx_7441)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7442) - (Rr_7443 * 0.08)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 0.92))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 0.2))))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_7438, ((V)(1.18)))), "\"/>"));
body_7447 = ((V)(JsStrBuf.Begin().S(string.Concat("<defs><clipPath id=\"", ToStr(id_7444), "\"><circle cx=\"", ToStr(Call(f1_16, V.Undef, cx_7441)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, cy_7442)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 0.93))))), "\"/></clipPath></defs><circle cx=\"", ToStr(Call(f1_16, V.Undef, cx_7441)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, cy_7442)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(Rr_7443)))), "\" fill=\"#fff4dc\" opacity=\"0.12\"/>")).S(string.Concat("<g clip-path=\"url(#", ToStr(id_7444), ")\">", fl_7446.Str, "<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7441) - Rr_7443))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7442) - Rr_7443))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((2D * Rr_7443))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((2D * Rr_7443))))), "\" fill=\"url(#k84s)\"/></g>")).S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, cx_7441)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, cy_7442)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(Rr_7443)))), "\" fill=\"none\" stroke=\"#f6ead0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_7277)))))), "\" opacity=\"0.75\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7441) - (Rr_7443 * 0.72)))))), " ", ToStr(Call(f1_16, V.Undef, Add(cy_7442, ((V)((Rr_7443 * 0.6)))))), "Q", ToStr(Call(f1_16, V.Undef, cx_7441)), " ", ToStr(Call(f1_16, V.Undef, Add(cy_7442, ((V)((Rr_7443 * 1.06)))))), " ", ToStr(Call(f1_16, V.Undef, Add(cx_7441, ((V)((Rr_7443 * 0.72)))))), " ", ToStr(Call(f1_16, V.Undef, Add(cy_7442, ((V)((Rr_7443 * 0.6)))))), "\" stroke=\"#ffd890\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_7277)))))), "\" fill=\"none\" opacity=\"0.7\"/>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7441) - (Rr_7443 * 0.38)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7442) - (Rr_7443 * 0.44)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 0.3))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 0.15))))), "\" transform=\"rotate(-38 ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7441) - (Rr_7443 * 0.38)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7442) - (Rr_7443 * 0.44)))))), ")\" fill=\"#ffffff\" opacity=\"0.7\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(cx_7441, ((V)((Rr_7443 * 0.42)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7442) - (Rr_7443 * 0.2)))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 0.06))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7441) - (Rr_7443 * 0.26)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7442) - (Rr_7443 * 0.9)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 0.52))))), "v", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7443) * 0.24))))), "q0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7443) * 0.12))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7443) * 0.1))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7443) * 0.12))))), "h", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7443) * 0.32))))), "q", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7443) * 0.1))))), " 0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7443) * 0.1))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7443 * 0.12))))), "Z\" fill=\"url(#k84b)\"/>")).End()));
return ((V)(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_16, V.Undef, ((V)(((-1.5) * ToNum(k_7277)))))).S(";0 0").End())), du_7436, ((V)((-ToNum(ph_7435)))), Call(SPL_15, V.Undef, ((V)(2D))))), ToStr(body_7447), "</g>")));
return default;
}, 5, "", true);
SP_7289 = Arr(Arr(((V)("#c8401e")), ((V)("th"))), Arr(((V)("#b8321e")), ((V)("pw"))), Arr(((V)("#e0a020")), ((V)("pw"))), Arr(((V)("#d86a7a")), ((V)("bd"))), Arr(((V)("#8aa060")), ((V)("pd"))), Arr(((V)("#2e2826")), ((V)("bd"))), Arr(((V)("#f2efe8")), ((V)("cr"))), Arr(((V)("#7a2a30")), ((V)("pw"))));
InvokeC(Arr(((V)(14D)), ((V)(34D))), "forEach", ref _mc7413[592], Fn((V _arrowThis7471, int _argc7463, V SY_7469, V row_7470, V _a7467, V _a7468, V[] _rest7464) => {
MC[] _mc7483 = _mc;
V XS_7472 = default;
V PH2_7473 = default;
JsStrBuf top_7474 = null;
XS_7472 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc7483[587], Fn((V _arrowThis7482, int _argc7475, V i_7481, V _a7478, V _a7479, V _a7480, V[] _rest7476) => {
return ((V)((17.5 + (ToNum(i_7481) * 11D))));
}, 1, "", true));
PH2_7473 = InvokeC(XS_7472, "map", ref _mc7483[588], FnTup((V _arrowThis7492, int _argc7484, V x_7490, V i_7491, V _a7488, V _a7489, V[] _rest7485) => {
return new Tup(((V)((ToNum(Add(((V)((ToNum(row_7470) * 4D))), i_7491)) * 0.9))), ((V)((5.2 + ((ToNum(Add(((V)((ToNum(row_7470) * 4D))), i_7491)) % 3D) * 0.6)))));
}, 2, "", true));
top_7474 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"44\" height=\"9\" fill=\"url(#k84w)\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis7500, int _argc7493, V j_7499, V _a7496, V _a7497, V _a7498, V[] _rest7494) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(j_7499) * 1.1)))))), "q14 0.3 22 -0.1t22 0.2\" stroke=\"#2a160c\" stroke-width=\"0.12\" fill=\"none\" opacity=\"0.5\"/>")));
}, 1, "", true)), "join", ref _mc7483[589], ((V)("")))).End());
InvokeC(XS_7472, "forEach", ref _mc7483[590], Fn((V _arrowThis7509, int _argc7501, V x_7507, V i_7508, V _a7505, V _a7506, V[] _rest7502) => {
return ((V)(top_7474.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_7507) - 12D))))), "\" cy=\"4.5\" rx=\"3.2\" ry=\"2.4\" fill=\"url(#k84o)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.95;0.55;0.95")), GetI(GetK(PH2_7473, i_7508), 1), ((V)((-ToNum(GetI(GetK(PH2_7473, i_7508), 0))))), Call(SPL_15, V.Undef, ((V)(2D))))), "</ellipse>")).Str));
}, 2, "", true));
s_7283 = Add(s_7283, Add(Call(shW_6370, V.Undef, C_7276, ((V)(12D)), Add(SY_7469, ((V)(1.8))), ((V)(44D)), ((V)(2.6)), ((V)(0.6)), ((V)(0.3))), Call(box3_4356, V.Undef, C_7276, Lit(ref _sh[328], _ln[328], Arr(((V)(34D)), SY_7469, ((V)(4.5))), ((V)(44D)), ((V)(1.8)), ((V)(9D)), ((V)("#4a2c1a")), ((V)(0.3)), Lit(ref _sh[327], _ln[327], ((V)(string.Concat("<rect width=\"44\" height=\"1.8\" fill=\"url(#k84w)\"/><rect width=\"44\" height=\"0.4\" fill=\"", ToStr(CH_7282), "\"/><rect y=\"1.5\" width=\"44\" height=\"0.3\" fill=\"#2a160c\" opacity=\"0.6\"/>"))), ((V)(top_7474.Str)))))));
InvokeC(XS_7472, "forEach", ref _mc7483[591], Fn((V _arrowThis7518, int _argc7510, V x_7516, V i_7517, V _a7514, V _a7515, V[] _rest7511) => {
return (s_7283 = Add(s_7283, Call(orb_7288, V.Undef, Arr(x_7516, Add(SY_7469, ((V)(7.9))), ((V)(4.5))), ((V)(3.6)), GetK(SP_7289, Add(((V)((ToNum(row_7470) * 4D))), i_7517)), GetI(GetK(PH2_7473, i_7517), 0), GetI(GetK(PH2_7473, i_7517), 1))));
}, 2, "", true));
return default;
}, 2, "", true));
return Lit(ref _sh[329], _ln[329], ((V)(JsStrBuf.Begin().V(DEF19_4360).S(string.Concat("<defs><linearGradient id=\"k84g\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2e251b\"/><stop offset=\"1\" stop-color=\"#120e0a\"/></linearGradient><linearGradient id=\"k84b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0c8\"/><stop offset=\"0.5\" stop-color=\"#d8b878\"/><stop offset=\"1\" stop-color=\"#9a7a40\"/></linearGradient><linearGradient id=\"k84w\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#5a3420\"/><stop offset=\"1\" stop-color=\"#3e2214\"/></linearGradient><radialGradient id=\"k84o\"><stop offset=\"0\" stop-color=\"#ffd88a\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"#ffd88a\" stop-opacity=\"0\"/></radialGradient><radialGradient id=\"k84s\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0.3\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#2a1a0a\" stop-opacity=\"0.5\"/></radialGradient></defs>", "")).End())), s_7283, InvokeC(C_7276, "bb", ref _mc7413[593], ((V)(3D))));
return default;
}, 1, "", true), ref _ic7519[454]);
return D_7260;
return default;
}, 1, "", true), ref _ic1450[455]);
SetC(N_70, "ksign27", Fn((V _arrowThis7527, int _argc7520, V S_7526, V _a7523, V _a7524, V _a7525, V[] _rest7521) => {
MC[] _mc7541 = _mc;
IC[] _ic7537 = _ic;
V t_7528 = default;
double W_7529 = 0;
double Hh_7530 = 0;
double Y0_7531 = 0;
double YT_7532 = 0;
double NY_7533 = 0;
double DP_7534 = 0;
double ex_7535 = 0;
V D_7536 = default;
t_7528 = InvokeC(((GetC(S_7526, "txt", ref _ic7537[456]) is var _t7539 && Truthy(_t7539) ? _t7539 : (GetC(S_7526, "row", ref _ic7537[457]) is var _t7538 && !Truthy(_t7538) ? _t7538 : GetC(GetC(S_7526, "row", ref _ic7537[458]), "txt0", ref _ic7537[459]))) is var _t7540 && Truthy(_t7540) ? _t7540 : ((V)("Kitchen"))), "slice", ref _mc7541[594], ((V)(0D)), ((V)(26D)));
W_7529 = Max(54D, Min(150D, (30D + (ToNum(GetLen(t_7528)) * 6.2))));
Hh_7530 = 18D;
Y0_7531 = 20D;
YT_7532 = (Y0_7531 + Hh_7530);
NY_7533 = (YT_7532 + 10D);
DP_7534 = 3D;
ex_7535 = ((W_7529 / 2D) - 7D);
D_7536 = Lit(ref _sh[330], _ln[330], ((V)((W_7529 + 10D))), ((V)(6D)), ((V)("wall")), ((V)(48D)), Fn((V _arrowThis7548, int _argc7542, V _a7544, V _a7545, V _a7546, V _a7547, V[] _rest7543) => {
return Arr();
}, 0, "build", true));
SetC(D_7536, "fx", Fn((V _arrowThis7556, int _argc7549, V ctx_7555, V _a7552, V _a7553, V _a7554, V[] _rest7550) => {
MC[] _mc7565 = _mc;
IC[] _ic7566 = _ic;
V C_7557 = default;
V R_7558 = default;
V id_7559 = default;
V k_7560 = default;
JsStrBuf f_7561 = null;
V g_7562 = default;
V rb_7563 = default;
V s_7564 = default;
C_7557 = Call(camW_4353, V.Undef, ctx_7555);
R_7558 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("ks").V(t_7528).End())));
id_7559 = InvokeC(C_7557, "u", ref _mc7565[595], ((V)("ks")));
k_7560 = GetC(C_7557, "k", ref _ic7566[460]);
Call(ext_4359, V.Undef, C_7557, Arr(Arr(((V)((((-W_7529) / 2D) - 2D))), ((V)((NY_7533 + 3D))), ((V)(0D))), Arr(((V)(((W_7529 / 2D) + 2D))), ((V)((Y0_7531 - 3D))), ((V)(0D))), Arr(((V)((W_7529 / 2D))), ((V)(Y0_7531)), ((V)(6D)))));
f_7561 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<rect width=\"", ToStr(Call(f1_16, V.Undef, ((V)(W_7529)))), "\" height=\"", NumStr(Hh_7530), "\" fill=\"url(#k101p)\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis7573, int _argc7567, V _a7569, V _a7570, V _a7571, V _a7572, V[] _rest7568) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7558, V.Undef)) * (W_7529 - 16D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(Call(R_7558, V.Undef)) * (Hh_7530 - 1.2))))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((4D + (ToNum(Call(R_7558, V.Undef)) * 12D)))))), "\" stroke=\"", (LtN(Call(R_7558, V.Undef), 0.5) ? "#ffffff" : "#d4c8aa"), "\" stroke-width=\"0.3\" opacity=\"0.35\"/>")));
}, 0, "", true)), "join", ref _mc7565[596], ((V)("")))).End());
f_7561.V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis7580, int _argc7574, V _a7576, V _a7577, V _a7578, V _a7579, V[] _rest7575) => {
MC[] _mc7596 = _mc;
V e_7581 = default;
double x_7582 = 0;
double y_7583 = 0;
double rr_7584 = 0;
V P_7585 = default;
e_7581 = Call(R_7558, V.Undef);
x_7582 = (LtN(e_7581, 0.5) ? (1D + (ToNum(Call(R_7558, V.Undef)) * (W_7529 - 2D))) : (LtN(e_7581, 0.75) ? 0.8 : (W_7529 - 0.8)));
y_7583 = (LtN(e_7581, 0.25) ? 0.8 : (LtN(e_7581, 0.5) ? (Hh_7530 - 0.8) : (2D + (ToNum(Call(R_7558, V.Undef)) * (Hh_7530 - 4D)))));
rr_7584 = (0.6 + (ToNum(Call(R_7558, V.Undef)) * 1.1));
P_7585 = Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis7593, int _argc7586, V j_7592, V _a7589, V _a7590, V _a7591, V[] _rest7587) => {
double a_7594 = 0;
double q_7595 = 0;
a_7594 = (((ToNum(j_7592) / 6D) * 2D) * PI_11);
q_7595 = (rr_7584 * (0.6 + (ToNum(Call(R_7558, V.Undef)) * 0.6)));
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)((x_7582 + ((FdLibm.Cos(a_7594) * q_7595) * 1.4)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((y_7583 + (FdLibm.Sin(a_7594) * q_7595)))))).End()));
return default;
}, 1, "", true));
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(P_7585, "join", ref _mc7596[597], ((V)("L")))), "Z\" fill=\"#c8965a\" stroke=\"#9a6a3a\" stroke-width=\"0.15\"/>")));
return default;
}, 0, "", true)), "join", ref _mc7565[598], ((V)(""))));
f_7561.S(string.Concat("<rect x=\"1.8\" y=\"1.8\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_7529 - 3.6))))), "\" height=\"", NumStr((Hh_7530 - 3.6)), "\" rx=\"1\" fill=\"none\" stroke=\"#8aa08a\" stroke-width=\"0.55\"/>"));
f_7561.S(string.Concat("<defs><mask id=\"", ToStr(id_7559), "m\"><rect width=\"", ToStr(Call(f1_16, V.Undef, ((V)(W_7529)))), "\" height=\"", NumStr(Hh_7530), "\" fill=\"#ffffff\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(70D)), Fn((V _arrowThis7603, int _argc7597, V _a7599, V _a7600, V _a7601, V _a7602, V[] _rest7598) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7558, V.Undef)) * W_7529))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7558, V.Undef)) * Hh_7530))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(Call(R_7558, V.Undef)) * 1.4)))))), "\" height=\"0.22\" fill=\"#000000\" opacity=\"0.8\"/>")));
}, 0, "", true)), "join", ref _mc7565[599], ((V)("")))), "</mask></defs>")).S(string.Concat("<g mask=\"url(#", ToStr(id_7559), "m)\"><text x=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_7529 / 2D))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(((Hh_7530 / 2D) + 3.2))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6367), "\" font-weight=\"700\" font-size=\"9\" letter-spacing=\"0.4\" textLength=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_7529 - 26D))))), "\" lengthAdjust=\"spacingAndGlyphs\" fill=\"#9a3324\">", ToStr(Call(xe_6366, V.Undef, t_7528)), "</text></g>"));
f_7561.S(string.Concat("<g transform=\"translate(6.6 ", NumStr((Hh_7530 / 2D)), ")\" fill=\"#7a5a3a\"><g transform=\"rotate(30)\"><ellipse cy=\"-3.6\" rx=\"1.2\" ry=\"1.8\"/><rect x=\"-0.3\" y=\"-2\" width=\"0.6\" height=\"6\" rx=\"0.3\"/></g><g transform=\"rotate(-30)\"><path d=\"M-1.1 -5.4V-3.4Q-1.1 -2.4 -0.3 -2.2V3.8H0.3V-2.2Q1.1 -2.4 1.1 -3.4V-5.4H0.7V-3.6H0.2V-5.4H-0.2V-3.6H-0.7V-5.4Z\"/></g></g>")).S(string.Concat("<path d=\"M0 1C-1.6 -0.4 -1 -1.8 0 -1C1 -1.8 1.6 -0.4 0 1Z\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((W_7529 - 6.6))))), " ", NumStr((Hh_7530 / 2D)), ") scale(1.4)\" fill=\"#b84a3a\"/>"));
g_7562 = Call(shW_6370, V.Undef, C_7557, ((V)(((-W_7529) / 2D))), ((V)(YT_7532)), ((V)(W_7529)), ((V)(Hh_7530)), ((V)(2D)), ((V)(0.36)));
g_7562 = Add(g_7562, Call(box3_4356, V.Undef, C_7557, Lit(ref _sh[332], _ln[332], Arr(((V)(0D)), ((V)(Y0_7531)), ((V)((DP_7534 / 2D)))), ((V)(W_7529)), ((V)(Hh_7530)), ((V)(DP_7534)), ((V)("#efe5cc")), ((V)(1D)), Lit(ref _sh[331], _ln[331], ((V)(f_7561.Str)), InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis7610, int _argc7604, V _a7606, V _a7607, V _a7608, V _a7609, V[] _rest7605) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7558, V.Undef)) * (W_7529 - 6D)))))), "\" y=\"0.4\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 + (ToNum(Call(R_7558, V.Undef)) * 4D)))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((DP_7534 - 0.8))))), "\" rx=\"0.4\" fill=\"#c8965a\"/>")));
}, 0, "", true)), "join", ref _mc7565[600], ((V)("")))))));
InvokeC(Arr(((V)((-ex_7535))), ((V)(ex_7535))), "forEach", ref _mc7565[601], Fn((V _arrowThis7618, int _argc7611, V x_7617, V _a7614, V _a7615, V _a7616, V[] _rest7612) => {
return (g_7562 = Add(g_7562, Call(WD_4358, V.Undef, C_7557, x_7617, ((V)((YT_7532 + 0.9))), ((V)(1.5)), ((V)("<circle r=\"0.7\" fill=\"none\" stroke=\"#c99a3e\" stroke-width=\"0.32\"/>")))));
}, 1, "", true));
rb_7563 = Arr(Arr(((V)((-ex_7535))), ((V)((YT_7532 + 0.9))), ((V)(2.2))), Arr(((V)(0D)), ((V)((NY_7533 - 0.6))), ((V)(2.2))), Arr(((V)(ex_7535)), ((V)((YT_7532 + 0.9))), ((V)(2.2))));
g_7562 = Add(g_7562, Add(Call(line3_4363, V.Undef, C_7557, rb_7563, ((V)(1.3)), ((V)("#c8302a"))), Call(line3_4363, V.Undef, C_7557, rb_7563, ((V)(0.55)), ((V)("#ffffff")), ((V)(string.Concat("stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(k_7560)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(k_7560)))))), "\" opacity=\"0.85\""))))));
g_7562 = Add(g_7562, Call(WD_4358, V.Undef, C_7557, ((V)(0D)), ((V)((NY_7533 + 0.6))), ((V)(2.6)), ((V)("<path d=\"M0 1.6C-3 -0.6 -4.4 2.4 -3.6 3.4C-2.6 4.4 -1 3 0 1.8ZM0 1.6C3 -0.6 4.4 2.4 3.6 3.4C2.6 4.4 1 3 0 1.8Z\" fill=\"#c8302a\" stroke=\"#8a1e1a\" stroke-width=\"0.15\"/><path d=\"M-2.4 1.6L-2 3.2M-1.2 1.2L-1 2.8M2.4 1.6L2 3.2M1.2 1.2L1 2.8\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.8\"/><path d=\"M-0.4 2.2L-2.2 6.4L-1.2 6M0.4 2.2L1.8 6.6L2.6 5.8\" stroke=\"#c8302a\" stroke-width=\"1\" fill=\"none\" stroke-linejoin=\"round\"/><circle cy=\"1.8\" r=\"0.9\" fill=\"#a8241e\"/>"))));
s_7564 = Add(Add(Call(swayAt_4364, V.Undef, C_7557, Arr(((V)(0D)), ((V)(NY_7533)), ((V)(1.6))), ((V)(0.9)), ((V)(5.6)), ((V)(0D)), g_7562), Call(cyl3_4357, V.Undef, C_7557, Arr(((V)(0D)), ((V)(NY_7533)), ((V)(0D))), Arr(((V)(0D)), ((V)(NY_7533)), ((V)(3D))), ((V)(0.4)), ((V)("#7d838b")), Lit(ref _sh[333], _ln[333], ((V)(8D))))), Call(sp3_6365, V.Undef, C_7557, Arr(((V)(0D)), ((V)(NY_7533)), ((V)(3.1))), ((V)(0.9)), ((V)("#8a8f96"))));
return Lit(ref _sh[334], _ln[334], ((V)(JsStrBuf.Begin().V(DEF19_4360).S("<defs><linearGradient id=\"k101p\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f8f0da\"/><stop offset=\"1\" stop-color=\"#e4d8ba\"/></linearGradient></defs>").End())), s_7564, InvokeC(C_7557, "bb", ref _mc7565[602], ((V)(4D))));
return default;
}, 1, "", true), ref _ic7537[461]);
return D_7536;
return default;
}, 1, "", true), ref _ic1450[462]);
}
}
SetC(RD_8, "SET27", NewObj(36).Put("KIT-004", Lit(ref _sh[335], _ln[335], ((V)("menus27")), ((V)("Fluttering coupon")), ((V)("Takeout menus tacked straight onto the wall with plastic push pins: Tony's Pizza (with a grease spot), the Golden Wok, a taped-up Taco Loco flyer whose half-torn coupon flutters, a Burger Barn coupon and a \"pizza Fri!\" sticky note. Below, a cheap white plastic paper-towel holder, one arm cracked and patched with duct tape; the hanging sheet sways.")))).Put("KIT-024", Lit(ref _sh[336], _ln[336], ((V)("knife27")), ((V)("Swaying board")), ((V)("A pine-framed chalkboard hung on jute twine from a nail, swaying a little: \"Today's Menu\" in chalk with pastel hearts, a cupcake and a steaming mug, old eraser smudges, chalk and a felt eraser on its ledge. Beside it an acacia magnetic strip holds a chef's knife, bread knife, santoku, a red paring knife, kitchen shears and a honing steel.")))).Put("KIT-044", Lit(ref _sh[337], _ln[337], ((V)("copper27")), ((V)("Swaying pans")), ((V)("A black wrought-iron rail on scrolled brackets with polished brass finials. Hammered French copper hangs from S-hooks on long iron handles: a wide skillet, three graded saucepans and a little butter warmer, plus a copper ladle and a brass whisk. Each piece sways gently, its hammered bottom catching the light.")))).Put("KIT-064", Lit(ref _sh[338], _ln[338], ((V)("winemap27")), ((V)("Picture lights")), ((V)("Two antique wine maps of Bordeaux and Burgundy on aged parchment, in walnut frames with a gilt fillet and linen mats, each lit by a polished brass picture light whose warm glow softly breathes. Below, a brass gallery rail holds olive-wood and brass utensils: ladle, skimmer, slotted spoon, whisk, fish slice, carving fork and pastry brush.")))).Put("KIT-084", Lit(ref _sh[339], _ln[339], ((V)("smart27")), ((V)("Floating orbs")), ((V)("A frameless smoked-glass recipe wall in a champagne-brass bezel, glowing warm. It pages through Saffron Risotto, Lemon Meringue Tart and Coq au Vin with the current step lit, a timer ring and the ingredients. Beside it, two floating walnut shelves of glass spice orbs (saffron, paprika, turmeric, pink pepper, cardamom, black pepper, fleur de sel, sumac) bob over soft pools of light.")))).Put("KIT-101", Lit(ref _sh[340], _ln[340], ((V)("ksign27")), ((V)("Swaying sign")), ((V)("A hand-painted pine board in soft cream, chipped to bare wood at the edges, with your word painted in barn red inside a sage border, a crossed spoon and fork and a little heart. It hangs on a red gingham ribbon tied in a bow on a nail and sways a little. Tap to change the writing.")))).Put("KIT-001", Lit(ref _sh[341], _ln[341], ((V)("k01dry")), ((V)("Dripping grease")), ((V)("Builder-beige drywall behind the stove: taped and mudded joints, screw pops, an unpainted spackle patch, a yellow haze from years of frying and amber grease splatter with runs (one drip slowly forms and falls), a scorch mark and a greasy outlet. The vinyl base is peeling.")))).Put("KIT-021", Lit(ref _sh[342], _ln[342], ((V)("k21vin")), ((V)("Peeling corner")), ((V)("Peel-and-stick vinyl \"subway tile\" sheets over mint paint. The grout lines are printed flat and every tile has the same printed shine. The sheet seams do not quite line up, there are air bubbles, a rough cut round the outlet and one corner peeling off its sticky back. Cherry-red vinyl base.")))).Put("KIT-041", Lit(ref _sh[343], _ln[343], ((V)("k41herr")), ((V)("Glinting glaze")), ((V)("Glossy white subway tile laid in a true 45 degree herringbone, every tile a slightly different white with a glazed bevel, under eggshell sage walls, finished with a bullnose cap. A soft glint slides over the glaze.")))).Put("KIT-061", Lit(ref _sh[344], _ln[344], ((V)("k61cop")), ((V)("Hand-hammered copper sheets with hundreds of little dents catching the light in rose, gold and brown, joined by standing seams with domed copper rivets and a polished half-round cap, under soft troweled Venetian lime plaster.")))).Put("KIT-081", Lit(ref _sh[345], _ln[345], ((V)("k81qtz")), ((V)("Recipe display")), ((V)("Floor-to-ceiling book-matched Patagonia quartzite lit from behind: milky quartz with clusters of black, smoky and caramel crystals, mirrored at a brass seam. A frameless smoked-glass display set into the stone pages through recipes with a timer ring. Bronze plinth with a champagne light line.")))).Put("KIT-012", Lit(ref _sh[346], _ln[346], ((V)("khop")), ((V)("Passing pigeon")), ((V)("A tiny hopper window high up in a deep concrete well, the steel frame chipped and rusting down the wall. The sash tilts in on two arms, the insect screen is rusty and torn at a corner, and through the grimy glass you see the grass at ground level: a dandelion clock sways, a pigeon struts past, a snail creeps along.")))).Put("KIT-032", Lit(ref _sh[347], _ln[347], ((V)("kging")), ((V)("Swaying curtains")), ((V)("A white double-hung window with red gingham cafe curtains on a brass tension rod and a gathered valance. Outside, laundry sways on the line and a little bird visits the swinging feeder. A geranium sits on the sill and a glass suncatcher throws rainbow spots.")))).Put("KIT-052", Lit(ref _sh[348], _ln[348], ((V)("kgreen")), ((V)("Swaying herbs")), ((V)("A glass greenhouse box pushed out past the wall, with a glass shelf and a zinc pebble tray full of terracotta pots: basil, rosemary, chives, thyme, mint and parsley all swaying in the sun. Sunbeams fall through the panes, a butterfly flits in the garden and a brass watering can waits on the stone sill.")))).Put("KIT-072", Lit(ref _sh[349], _ln[349], ((V)("kaccord")), ((V)("Folding panels")), ((V)("Six thin black-steel glass panels that fold open like an accordion and close again, turning the window into a pass-through bar. The walnut bar top runs out onto the patio ledge, with cocktail coupes and a brass bowl of lemons; outside, string lights twinkle over a golden-hour terrace.")))).Put("KIT-092", Lit(ref _sh[350], _ln[350], ((V)("khydro")), ((V)("Living farm")), ((V)("Frameless floor-to-ceiling glass on a golden-hour valley, lined with polished brass gutters on fine hangers: butterhead lettuce, basil, kale, herbs and strawberries that slowly ripen. Warm grow-light bars glow down, water trickles gutter to gutter, mist puffs now and then, over a bronze planter base with a champagne light line.")))).Put("KIT-014", Lit(ref _sh[351], _ln[351], ((V)("pine27")), ((V)("Swaying towel")), ((V)("A knotty pine plank on bent, rusty iron brackets that have left drip stains on the wall. On it: a mason jar of wooden spoons, a chipped \"#1 COOK\" mug, a dented can of beans, a blue salt tub, Grandma's recipe book and a pothos trailing down. A plaid tea towel sways on a cup hook and a tiny spider bobs on its thread.")))).Put("KIT-034", Lit(ref _sh[352], _ln[352], ((V)("lam27")), ((V)("Swaying mugs")), ((V)("Cheap white laminate wall cabinets with yellowed edge banding (one strip peeling), chrome bar pulls and a left door that sags a little. The right door is left ajar on cans, peanut butter and cereal. A dusty basket and cookie tin sit on top, a strip light flickers underneath and three mugs sway on hooks.")))).Put("KIT-054", Lit(ref _sh[353], _ln[353], ((V)("china27")), ((V)("Glowing cabinet")), ((V)("A creamy painted shaker hutch with brass knobs and cup pulls under a honed marble counter with a lemon cake on a stand. Above, two glass doors with mullions show a warm-lit interior: blue-and-white plates on a brass plate rail, teacups on saucers, bowl stacks, a tureen and a pitcher.")))).Put("KIT-074", Lit(ref _sh[354], _ln[354], ((V)("butler27")), ((V)("Turning carousels")), ((V)("A butler's pantry in deep green lacquer with brass bin pulls and little labelled spice drawers under a Calacatta marble counter. Open walnut shelves lit by warm strips hold glass canisters, copper pots and cookbooks, copper ladles hang from a brass rail, and two brass spice carousels slowly turn on the counter.")))).Put("KIT-094", Lit(ref _sh[355], _ln[355], ((V)("Patisserie Pantry")), ((V)("patis27")), ((V)("Turning cake stand")), ((V)("A cream lacquer and polished brass patisserie cabinet on a bronze plinth with a champagne light line, under a blush-and-cream scalloped awning. In the middle an arched glass vitrine glows pink, and a three-tier brass cake stand slowly turns: cupcakes, macaron towers and little cakes, with a strawberry cake on top. On each side a glass candy cabinet of apothecary jars (gumballs, lollipops, jelly beans, peppermints, cookies, marshmallows) twinkles over labelled drawers.")))).Put("KIT-005", Lit(ref _sh[356], _ln[356], ((V)("ylino")), ((V)("Old mustard-yellow vinyl squares with a marbled swirl, laid quarter-turned. Grime in the seams, cracked tiles, four corners curling up off the black glue, one tile missing (combed tar and stuck bits), grease spots in front of the stove and a scorched pot ring.")))).Put("KIT-025", Lit(ref _sh[357], _ln[357], ((V)("diner")), ((V)("Glossy black and white vinyl checkerboard like a 50s diner, each tile flecked with little chips, framed by a cherry-red border and a polished chrome strip. Waxed to a shine, with a few heel scuffs.")))).Put("KIT-045", Lit(ref _sh[358], _ln[358], ((V)("quarry")), ((V)("Hand-made terracotta quarry tiles in fired orange to brick-brown, with wavy edges, darker kiln flashing, pits and chalky bloom, set in warm sandy grout. A cat walked over three of them before they were fired.")))).Put("KIT-065", Lit(ref _sh[359], _ln[359], ((V)("oak")), ((V)("Wide smoky French oak planks of random lengths: wire-brushed grain, cracked knots, hand-scraped ripples, old dents and wormholes, square oak pegs at the board ends and dark open joints, finished with a low oiled sheen.")))).Put("KIT-085", Lit(ref _sh[360], _ln[360], ((V)("cush")), ((V)("Self-sweeping")), ((V)("Large book-matched cream Calacatta slabs with soft pillowed edges that spring back underfoot, their grey and gold veins flowing from slab to slab. Polished brass seams glow warm from the heating, brass keystones glint at the corners, and gold dust drifts into a bronze-and-brass vacuum plinth under a champagne light.")))).Put("KIT-009", Lit(ref _sh[361], _ln[361], ((V)("acou")), ((V)("Rattling fan")), ((V)("An old drop ceiling of fissured acoustic tiles in a yellowed metal grid. Brown leak rings, one soggy tile sagging out of the grid, one tile missing with a wire loop hanging out, and over the stove a grease-caked exhaust fan that spins, rattles and drips.")))).Put("KIT-029", Lit(ref _sh[362], _ln[362], ((V)("bead")), ((V)("Steam curls")), ((V)("A cosy painted beadboard ceiling in soft buttercream: tongue-and-groove boards with rounded beads, nail heads and brush marks, a bundle of drying herbs on a brass hook, and steam from the under-cabinet hood curling along the boards.")))).Put("KIT-049", Lit(ref _sh[363], _ln[363], ((V)("pots")), ((V)("A smooth matte white ceiling with eight recessed pot lights glowing warm in their grooved trims, a flush speaker grille, a slim slot vent by the stainless chimney hood and a crisp shadow-gap edge.")))).Put("KIT-069", Lit(ref _sh[364], _ln[364], ((V)("tray")), ((V)("Glowing cove")), ((V)("Hand-troweled Venetian lime plaster with soft burnished sweeps. Above the island a recessed tray lined with hand-laid gold leaf glows from a hidden warm cove, edged in polished brass, under a deep plaster crown that goes with the brass canopy hood.")))).Put("KIT-017", Lit(ref _sh[365], _ln[365], ((V)("fluor27")), V.Null, ((V)("Flickering tube")), ((V)("A bare fluorescent strip hung on two chains: a grubby enamel channel with two tubes, one burnt black at the end with a couple of dead bugs inside. The old tube stutters now and then and the pull-chain sways.")))).Put("KIT-037", Lit(ref _sh[366], _ln[366], ((V)("barn27")), V.Null, ((V)("Swaying shade")), ((V)("A farmhouse barn pendant in glossy green porcelain enamel with a wide rolled white rim, chipped to black steel in a few spots, on a braided cloth cord. It sways gently with the bulb peeking under the rim.")))).Put("KIT-057", Lit(ref _sh[367], _ln[367], ((V)("globe27")), V.Null, ((V)("Glowing filaments")), ((V)("Three ribbed clear glass globes on a slim brass canopy bar. Through the fine ribs you see an amber Edison bulb in each, its looped filament glowing, and every globe sways on its own cord.")))).Put("KIT-077", Lit(ref _sh[368], _ln[368], ((V)("alab27")), V.Null, ((V)("Glowing alabaster")), ((V)("A long hand-forged brass bar with scrolled ends, hammer marks catching the light, holding five veined alabaster drums in brass cups. Each stone glows warm from inside and a glint slides along the brass.")))).Put("KIT-097", Lit(ref _sh[369], _ln[369], ((V)("herb27")), V.Null, ((V)("Living herbs")), ((V)("A polished brass halo on four fine cables, planted all round with living basil, purple basil, rosemary and thyme. Trailing thyme hangs over the edge, a warm grow-light glows under the ring and dew twinkles on the leaves.")))).Put("KIT-089", Lit(ref _sh[370], _ln[370], ((V)("onyx")), ((V)("Whisper vortex")), ((V)("Book-matched slabs of honey onyx lit from behind so the whole ceiling glows warm, joined by polished brass seams. In the middle a brass-rimmed vortex slowly turns its brass vanes, drawing in drifting gold motes without a sound.")))).V, ref _ic1450[463]);
edit26_89 = GetC(RD_8, "edit", ref _ic1450[464]);
SetC(RD_8, "edit", Fn((V _arrowThis7626, int _argc7619, V rows_7625, V _a7622, V _a7623, V _a7624, V[] _rest7620) => {
MC[] _mc7636 = _mc;
return InvokeC(Call(edit26_89, V.Undef, rows_7625), "map", ref _mc7636[603], Fn((V _arrowThis7634, int _argc7627, V r_7633, V _a7630, V _a7631, V _a7632, V[] _rest7628) => {
IC[] _ic7635 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET27", ref _ic7635[467]), GetC(r_7633, "id", ref _ic7635[468]))) ? Object_assign(NewObj(0).V, r_7633, GetK(GetC(RD_8, "SET27", ref _ic7635[465]), GetC(r_7633, "id", ref _ic7635[466]))) : r_7633);
}, 1, "", true));
}, 1, "", true), ref _ic1450[469]);
SetC(RD_8, "H27", Lit(ref _sh[371], _ln[371], FLOOR27_85, CEIL27_63, rrW_34, quadW_31, dot_32, dotD_33, walk_36, cE_49, cHi_50, cDoc_54, cShade_53), ref _ic1450[470]);
SetC(RD_8, "PLUS27", ((V)(1D)), ref _ic1450[471]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
