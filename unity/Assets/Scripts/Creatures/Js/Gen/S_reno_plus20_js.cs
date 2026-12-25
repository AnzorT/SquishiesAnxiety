// reno-plus20.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus20_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // gv (reno-plus20.js:12), called directly
        static double H98(double t_99) { return (t_99 * (0.7 + (0.3 * t_99))); }
        // wk (reno-plus20.js:12), called directly
        static double H100(double v_101) { return ((52D + (28D * v_101)) / 80D); }
        // rO (reno-plus20.js:256), called directly
        static double H1386(double t_1374) { return (((1D + (0.05 * FdLibm.Sin(((2D * t_1374) + 0.7)))) + (0.035 * FdLibm.Sin(((3D * t_1374) + 2.1)))) + (0.02 * FdLibm.Sin(((5D * t_1374) + 4.4)))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("GOLDX", "g");
_ic = NewIC(68);
_mc = NewMC(95);
_sh = new Shape[25];
_ln = new string[][] {
new string[] { "f", "a", "ph", "w" },
new string[] { "f", "y" },
new string[] { "f", "y" },
new string[] { "tone", "lines", "cat", "knot" },
new string[] { "lino", "lam", "chev", "terr", "onyx" },
new string[] { "w", "d", "flat", "noBlock", "build" },
new string[] { "defs", "front", "bb" },
new string[] { "round" },
new string[] { "defs", "front", "bb" },
new string[] { "defs", "front", "bb" },
new string[] { "round" },
new string[] { "defs", "front", "bb" },
new string[] { "round" },
new string[] { "defs", "front", "bb" },
new string[] { "f20", "note" },
new string[] { "f20", "note" },
new string[] { "f20", "note" },
new string[] { "f20", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "f20", "live", "note" },
new string[] { "LIV-005", "LIV-025", "LIV-045", "LIV-065", "LIV-037", "LIV-057", "LIV-077", "LIV-097", "LIV-085" },
new string[] { "FLOOR20", "W", "polyW", "lineW", "crvW", "chip" }
};
Call(Named(boot_530 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic524 = _ic;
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
V px_19 = default;
V crv_20 = default;
V fblot_21 = default;
V FL_22 = default;
V TR_23 = default;
V wk_24 = default;
V gv_25 = default;
V W_26 = default;
V WP_27 = default;
V polyW_28 = default;
V lineW_29 = default;
V crvW_30 = default;
V chip_31 = default;
V ell_32 = default;
V refl_33 = default;
V fLino_34 = default;
V fLam_35 = default;
V fChev_36 = default;
V fTerr_37 = default;
V fOnyx_38 = default;
V FLOOR20_39 = default;
V MEMO_40 = default;
V draw19_41 = default;
V N_42 = default;
V cam_43 = default;
V slab_44 = default;
V top_45 = default;
V face_46 = default;
V rrP_47 = default;
V dP_48 = default;
V ellP_49 = default;
V DEF20_50 = default;
V RUG_51 = default;
V smooth_52 = default;
V blob_53 = default;
V fringe_54 = default;
V edit19_55 = default;
if (_self1.IsNullish) _self1 = GlobalV;
fLino_34 = Fn((V _self56, int _argc57, V _a59, V _a60, V _a61, V _a62, V[] _rest58) => {
MC[] _mc102 = _mc;
V R_63 = default;
double NU_64 = 0;
double NV_65 = 0;
V T_66 = default;
JsStrBuf s_67 = null;
JsStrBuf hi_68 = null;
JsStrBuf lo_69 = null;
JsStrBuf dia_70 = null;
V path_71 = default;
if (_self56.IsNullish) _self56 = GlobalV;
R_63 = Call(rng_13, V.Undef, ((V)("lino20")));
NU_64 = 14D;
NV_65 = 9D;
T_66 = Arr(((V)("#dacfae")), ((V)("#d2c5a1")), ((V)("#ded4b6")), ((V)("#cdbf99")));
s_67 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#b6a77f\"/>");
hi_68 = JsStrBuf.Local("");
lo_69 = JsStrBuf.Local("");
dia_70 = JsStrBuf.Local("");
{
double j_72 = 0;
j_72 = 0D;
while (true) {
if (!((j_72 < NV_65))) break;
{
double i_74 = 0;
i_74 = 0D;
while (true) {
if (!((i_74 < NU_64))) break;
double u0_76 = 0;
double u1_77 = 0;
double y0_78 = 0;
double y1_79 = 0;
u0_76 = ((i_74 / NU_64) + 0.005);
u1_77 = (((i_74 + 1D) / NU_64) - 0.005);
y0_78 = ((j_72 / NV_65) + 0.008);
y1_79 = (((j_72 + 1D) / NV_65) - 0.008);
s_67.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(u0_76)), ((V)(y0_78))), Arr(((V)(u1_77)), ((V)(y0_78))), Arr(((V)(u1_77)), ((V)(y1_79))), Arr(((V)(u0_76)), ((V)(y1_79)))))), "\" fill=\"", ToStr(GetIdx(T_66, ((((i_74 * 7D) + (j_72 * 3D)) + ((double)(ToInt32((ToNum(Call(R_63, V.Undef)) * 3D)) | ToInt32(0D)))) % 4D))), "\"/>"));
hi_68.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u0_76)), ((V)(y1_79))), Arr(((V)(u0_76)), ((V)(y0_78))), Arr(((V)(u1_77)), ((V)(y0_78))))));
lo_69.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u1_77)), ((V)(y0_78))), Arr(((V)(u1_77)), ((V)(y1_79))), Arr(((V)(u0_76)), ((V)(y1_79))))));
i_74++;
}
}
j_72++;
}
}
s_67.V(Call(fblot_21, V.Undef, ((V)("lino")), ((V)(30D)), Arr(((V)("#e6dcc0")), ((V)("#bfb08a")), ((V)("#d8cba6"))), ((V)(0.42)), ((V)(6D))));
s_67.S(string.Concat("<path d=\"", hi_68.Str, "\" stroke=\"#f4ecd6\" stroke-width=\"0.28\" fill=\"none\" opacity=\"0.8\"/><path d=\"", lo_69.Str, "\" stroke=\"#a6976f\" stroke-width=\"0.28\" fill=\"none\" opacity=\"0.7\"/>"));
{
double j_80 = 0;
j_80 = 1D;
while (true) {
if (!((j_80 < NV_65))) break;
{
double i_82 = 0;
i_82 = 1D;
while (true) {
if (!((i_82 < NU_64))) break;
double u_84 = 0;
double y_85 = 0;
double a_86 = 0;
double b_87 = 0;
u_84 = (i_82 / NU_64);
y_85 = (j_80 / NV_65);
a_86 = 0.011;
b_87 = 0.017;
dia_70.V(Call(polyW_28, V.Undef, Arr(Arr(((V)(u_84)), ((V)((y_85 - b_87)))), Arr(((V)((u_84 + a_86))), ((V)(y_85))), Arr(((V)(u_84)), ((V)((y_85 + b_87)))), Arr(((V)((u_84 - a_86))), ((V)(y_85))))));
i_82++;
}
}
j_80++;
}
}
s_67.S(string.Concat("<path d=\"", dia_70.Str, "\" fill=\"#8c7a54\"/><path d=\"", dia_70.Str, "\" fill=\"none\" stroke=\"#c9b88e\" stroke-width=\"0.12\"/>"));
s_67.V(InvokeC(Call(rep_18, V.Undef, ((V)(320D)), Fn((V _arrowThis94, int _argc88, V _a90, V _a91, V _a92, V _a93, V[] _rest89) => {
V u_95 = default;
V y_96 = default;
Tup p_97 = default;
u_95 = Call(R_63, V.Undef);
y_96 = Call(R_63, V.Undef);
p_97 = CallT(W_26, V.Undef, u_95, y_96);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, p_97.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_97.Get(1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(((0.1 + (ToNum(Call(R_63, V.Undef)) * 0.16)) * H100(H98(ToNum(y_96)))))))), "\" fill=\"", (LtN(Call(R_63, V.Undef), 0.55) ? "#9a8b66" : "#efe7cf"), "\" opacity=\"0.7\"/>")));
return default;
}, 0, "", true)), "join", ref _mc102[0], ((V)(""))));
s_67.S(string.Concat("<path d=\"", ToStr(TR_23), "\" fill=\"none\" stroke=\"#b8974e\" stroke-width=\"7\" opacity=\"0.22\" filter=\"url(#fb3)\"/>")).S("<g filter=\"url(#fb3)\">").V(Call(ell_32, V.Undef, ((V)(0.02)), ((V)(0.05)), ((V)(6D)), ((V)(3D)), ((V)("fill=\"#6e5c3a\" opacity=\"0.3\"")))).V(Call(ell_32, V.Undef, ((V)(0.98)), ((V)(0.05)), ((V)(6D)), ((V)(3D)), ((V)("fill=\"#6e5c3a\" opacity=\"0.3\"")))).S("</g>");
path_71 = Call(crvW_30, V.Undef, Arr(Arr(((V)(0.4)), ((V)(1.08))), Arr(((V)(0.44)), ((V)(0.78))), Arr(((V)(0.54)), ((V)(0.48))), Arr(((V)(0.62)), ((V)(0.18))), Arr(((V)(0.64)), ((V)((-0.05))))));
s_67.S(string.Concat("<g filter=\"url(#fb3)\"><path d=\"", ToStr(path_71), "\" stroke=\"#8f805e\" stroke-width=\"15\" fill=\"none\" opacity=\"0.13\"/><path d=\"", ToStr(path_71), "\" stroke=\"#f4eed9\" stroke-width=\"9\" fill=\"none\" opacity=\"0.45\"/></g>"));
s_67.V(InvokeC(Call(rep_18, V.Undef, ((V)(20D)), Fn((V _arrowThis109, int _argc103, V _a105, V _a106, V _a107, V _a108, V[] _rest104) => {
V y_110 = default;
double u_111 = 0;
Tup p_112 = default;
double k_113 = 0;
double l_114 = 0;
double a_115 = 0;
y_110 = Call(R_63, V.Undef);
u_111 = ((0.36 + (0.26 * (1D - ToNum(y_110)))) + ((ToNum(Call(R_63, V.Undef)) - 0.5) * 0.2));
p_112 = CallT(W_26, V.Undef, ((V)(u_111)), y_110);
k_113 = H100(H98(ToNum(y_110)));
l_114 = ((1D + (ToNum(Call(R_63, V.Undef)) * 2.4)) * k_113);
a_115 = ((ToNum(Call(R_63, V.Undef)) - 0.5) * 1.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, p_112.Get(0))), " ", ToStr(Call(f1_16, V.Undef, p_112.Get(1))), "q", ToStr(Call(f1_16, V.Undef, ((V)(((l_114 * 0.5) * FdLibm.Cos(a_115)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * k_113))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((l_114 * FdLibm.Cos(a_115)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((l_114 * FdLibm.Sin(a_115)) * 0.5))))), "\" stroke=\"#36302a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((0.16 + (ToNum(Call(R_63, V.Undef)) * 0.26)) * k_113))))), "\" stroke-linecap=\"round\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 + (ToNum(Call(R_63, V.Undef)) * 0.35)))))), "\"/>")));
return default;
}, 0, "", true)), "join", ref _mc102[1], ((V)(""))));
s_67.S(string.Concat("<path d=\"", ToStr(Call(lineW_29, V.Undef, Arr(Arr(((V)(0.71)), ((V)(0D))), Arr(((V)(0.71)), ((V)(1D)))))), "\" stroke=\"#f2ead2\" stroke-width=\"0.2\" opacity=\"0.8\" transform=\"translate(0.18 0)\"/><path d=\"", ToStr(Call(lineW_29, V.Undef, Arr(Arr(((V)(0.71)), ((V)(0D))), Arr(((V)(0.71)), ((V)(1D)))))), "\" stroke=\"#8a7b58\" stroke-width=\"0.18\" opacity=\"0.8\"/>"));
s_67.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.703)), ((V)(0.9))), Arr(((V)(0.71)), ((V)(0.9))), Arr(((V)(0.71)), ((V)(1.02))), Arr(((V)(0.698)), ((V)(1.02)))))), "\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#fb1)\"/><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.71)), ((V)(0.88))), Arr(((V)(0.713)), ((V)(0.92))), Arr(((V)(0.716)), ((V)(1.02))), Arr(((V)(0.71)), ((V)(1.02)))))), "\" fill=\"#3e3326\"/>"));
s_67.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.711)), ((V)(0.88))), Arr(((V)(0.715)), ((V)(0.92))), Arr(((V)(0.719)), ((V)(1.02))), Arr(((V)(0.714)), ((V)(1.02))), Arr(((V)(0.711)), ((V)(0.92)))))), "\" fill=\"#e4d9bb\" transform=\"translate(0 -0.45)\"/><path d=\"", ToStr(Call(lineW_29, V.Undef, Arr(Arr(((V)(0.711)), ((V)(0.88))), Arr(((V)(0.715)), ((V)(0.93))), Arr(((V)(0.718)), ((V)(1.02)))))), "\" stroke=\"#fbf6e8\" stroke-width=\"0.28\" fill=\"none\" transform=\"translate(0 -0.5)\"/>"));
s_67.V(Add(Add(Call(ell_32, V.Undef, ((V)(0.27)), ((V)(0.42)), ((V)(1.9)), ((V)(0.85)), ((V)("fill=\"#8a5a32\" opacity=\"0.4\" filter=\"url(#fb1)\""))), Call(ell_32, V.Undef, ((V)(0.27)), ((V)(0.42)), ((V)(0.9)), ((V)(0.42)), ((V)("fill=\"#3a2416\" opacity=\"0.7\"")))), Call(ell_32, V.Undef, ((V)(0.27)), ((V)(0.42)), ((V)(1.25)), ((V)(0.58)), ((V)("fill=\"none\" stroke=\"#5a3a20\" stroke-width=\"0.2\" opacity=\"0.6\"")))));
{
Tup p_116 = default;
double k_117 = 0;
V Q_118 = default;
V pts_119 = default;
V d_120 = default;
p_116 = CallT(W_26, V.Undef, ((V)(0.17)), ((V)(0.87)));
k_117 = H100(H98(0.87));
Q_118 = Call(rng_13, V.Undef, ((V)("tear20")));
pts_119 = Call(rep_18, V.Undef, ((V)(11D)), FnTup((V _arrowThis128, int _argc121, V i_127, V _a124, V _a125, V _a126, V[] _rest122) => {
double a_129 = 0;
double r_130 = 0;
a_129 = (((ToNum(i_127) / 11D) * 2D) * PI_11);
r_130 = (0.75 + (ToNum(Call(Q_118, V.Undef)) * 0.45));
return new Tup(Add(p_116.Get(0), ((V)((((2.6 * k_117) * r_130) * FdLibm.Cos(a_129))))), Add(p_116.Get(1), ((V)((((1.25 * k_117) * r_130) * FdLibm.Sin(a_129))))));
return default;
}, 1, "", true));
d_120 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_119, "map", ref _mc102[2], Fn((V _arrowThis138, int _argc131, V q_137, V _a134, V _a135, V _a136, V[] _rest132) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetI(q_137, 0))).S(" ").V(Call(f1_16, V.Undef, GetI(q_137, 1))).End()));
}, 1, "", true)), "join", ref _mc102[3], ((V)("L")))).S("Z").End()));
s_67.S(string.Concat("<path d=\"", ToStr(d_120), "\" fill=\"#b08a58\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_116.Get(0)) - (2D * k_117)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_116.Get(1)) - (0.3 * k_117)))))), "q", ToStr(Call(f1_16, V.Undef, ((V)((2D * k_117))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * k_117))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((4D * k_117))))), " 0M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_116.Get(0)) - (1.6 * k_117)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_116.Get(1), ((V)((0.5 * k_117)))))), "q", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * k_117))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * k_117))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((3.4 * k_117))))), " 0\" stroke=\"#7d5c38\" stroke-width=\"0.18\" fill=\"none\"/>")).S(string.Concat("<path d=\"", ToStr(d_120), "\" fill=\"none\" stroke=\"#f1ead4\" stroke-width=\"0.35\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, GetI(GetI(pts_119, 2), 0))), " ", ToStr(Call(f1_16, V.Undef, GetI(GetI(pts_119, 2), 1))), "L", ToStr(Call(f1_16, V.Undef, Add(p_116.Get(0), ((V)((3.6 * k_117)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_116.Get(1), ((V)((2.2 * k_117)))))), "L", ToStr(Call(f1_16, V.Undef, GetI(GetI(pts_119, 0), 0))), " ", ToStr(Call(f1_16, V.Undef, GetI(GetI(pts_119, 0), 1))), "Z\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#fb1)\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, GetI(GetI(pts_119, 2), 0))), " ", ToStr(Call(f1_16, V.Undef, GetI(GetI(pts_119, 2), 1))), "Q", ToStr(Call(f1_16, V.Undef, Add(p_116.Get(0), ((V)((3.4 * k_117)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_116.Get(1), ((V)((0.4 * k_117)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_116.Get(0), ((V)((3.2 * k_117)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_116.Get(1), ((V)((1.8 * k_117)))))), "L", ToStr(Call(f1_16, V.Undef, GetI(GetI(pts_119, 0), 0))), " ", ToStr(Call(f1_16, V.Undef, GetI(GetI(pts_119, 0), 1))), "Z\" fill=\"#8f897d\" stroke=\"#efe6cc\" stroke-width=\"0.2\"/>"));
}
return Call(FL_22, V.Undef, ((V)(s_67.Str)));
return default;
}, 0, "fLino", false);
fLam_35 = Fn((V _self139, int _argc140, V _a142, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc202 = _mc;
IC[] _ic183 = _ic;
double NP_146 = 0;
V R_147 = default;
V PC_148 = default;
double L_149 = 0;
JsStrBuf s_150 = null;
JsStrBuf gr_151 = null;
JsStrBuf cat_152 = null;
JsStrBuf ends_153 = null;
JsStrBuf kn_154 = null;
JsStrBuf jn_155 = null;
V PR_156 = default;
double pi_157 = 0;
if (_self139.IsNullish) _self139 = GlobalV;
NP_146 = 22D;
R_147 = Call(rng_13, V.Undef, ((V)("lam20")));
PC_148 = Arr(((V)("#c99560")), ((V)("#d4a36c")), ((V)("#bf8b56")), ((V)("#dbad78")), ((V)("#c6915b")), ((V)("#cf9c64")));
L_149 = 0.46;
s_150 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#5a3a1e\"/>");
gr_151 = new JsStrBuf("");
cat_152 = JsStrBuf.Local("");
ends_153 = JsStrBuf.Local("");
kn_154 = JsStrBuf.Local("");
jn_155 = JsStrBuf.Local("");
PR_156 = Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis165, int _argc158, V k_164, V _a161, V _a162, V _a163, V[] _rest159) => {
V Q_166 = default;
Q_166 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("lp20").V(k_164).End())));
return Lit(ref _sh[3], _ln[3], k_164, Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis173, int _argc167, V _a169, V _a170, V _a171, V _a172, V[] _rest168) => {
return Lit(ref _sh[0], _ln[0], ((V)((0.1 + (ToNum(Call(Q_166, V.Undef)) * 0.8)))), ((V)((0.05 + (ToNum(Call(Q_166, V.Undef)) * 0.1)))), ((V)((ToNum(Call(Q_166, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Q_166, V.Undef)) * 2D)))));
}, 0, "", true)), (NumTruthy((ToNum(k_164) % 2D)) ? V.Null : Lit(ref _sh[1], _ln[1], ((V)((0.35 + (ToNum(Call(Q_166, V.Undef)) * 0.3)))), ((V)((0.2 + (ToNum(Call(Q_166, V.Undef)) * 0.4)))))), (SEqN(k_164, 3D) ? Lit(ref _sh[2], _ln[2], ((V)((0.3 + (ToNum(Call(Q_166, V.Undef)) * 0.4)))), ((V)((0.3 + (ToNum(Call(Q_166, V.Undef)) * 0.4))))) : V.Null));
return default;
}, 1, "", true));
pi_157 = 0D;
{
double i_174 = 0;
i_174 = 0D;
while (true) {
if (!((i_174 < NP_146))) break;
double u0_176 = 0;
double u1_177 = 0;
double cw_178 = 0;
double y_179 = 0;
u0_176 = (i_174 / NP_146);
u1_177 = ((i_174 + 1D) / NP_146);
cw_178 = (u1_177 - u0_176);
y_179 = (-(((i_174 * 0.37) + (ToNum(Call(R_147, V.Undef)) * 0.08)) % L_149));
jn_155.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u0_176)), ((V)(0D))), Arr(((V)(u0_176)), ((V)(1D))))));
while ((y_179 < 1D)) {
V P_180 = default;
double ya_181 = 0;
double yb_182 = 0;
P_180 = GetIdx(PR_156, (pi_157 % 4D));
ya_181 = Max(y_179, (-0.02));
yb_182 = Min((y_179 + L_149), 1.02);
pi_157++;
s_150.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(u0_176)), ((V)(ya_181))), Arr(((V)(u1_177)), ((V)(ya_181))), Arr(((V)(u1_177)), ((V)(yb_182))), Arr(((V)(u0_176)), ((V)(yb_182)))))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(PC_148, (((ToNum(GetC(P_180, "tone", ref _ic183[0])) * 2D) + i_174) % 6D)), ((V)((0.96 + (ToNum(Call(R_147, V.Undef)) * 0.08)))))), "\"/>"));
InvokeC(GetC(P_180, "lines", ref _ic183[5]), "forEach", ref _mc202[4], Fn((V _arrowThis191, int _argc184, V g_190, V _a187, V _a188, V _a189, V[] _rest185) => {
gr_151.V(Call(crvW_30, V.Undef, Call(rep_18, V.Undef, ((V)(7D)), FnTup((V _arrowThis199, int _argc192, V j_198, V _a195, V _a196, V _a197, V[] _rest193) => {
IC[] _ic201 = _ic;
double t_200 = 0;
t_200 = (ToNum(j_198) / 6D);
return new Tup(((V)((u0_176 + (cw_178 * Min(0.95, Max(0.05, ToNum(Add(GetC(g_190, "f", ref _ic201[1]), ((V)((ToNum(GetC(g_190, "a", ref _ic201[2])) * FdLibm.Sin(ToNum(Add(((V)(((t_200 * ToNum(GetC(g_190, "w", ref _ic201[3]))) * 3D))), GetC(g_190, "ph", ref _ic201[4]))))))))))))))), ((V)((y_179 + (t_200 * L_149)))));
return default;
}, 1, "", true))));
return default;
}, 1, "", true));
if (Truthy(GetC(P_180, "cat", ref _ic183[6]))) {
double uc_203 = 0;
double yc_204 = 0;
uc_203 = (u0_176 + (cw_178 * ToNum(GetC(GetC(P_180, "cat", ref _ic183[7]), "f", ref _ic183[8]))));
yc_204 = (y_179 + (L_149 * ToNum(GetC(GetC(P_180, "cat", ref _ic183[9]), "y", ref _ic183[10]))));
{
double n_205 = 0;
n_205 = 1D;
while (true) {
if (!((n_205 <= 3D))) break;
double w_207 = 0;
double h_208 = 0;
w_207 = ((cw_178 * 0.1) * n_205);
h_208 = ((L_149 * 0.13) * n_205);
cat_152.V(Call(crvW_30, V.Undef, Arr(Arr(((V)((uc_203 - w_207))), ((V)((yc_204 + h_208)))), Arr(((V)((uc_203 - (w_207 * 0.6)))), ((V)((yc_204 + (h_208 * 0.35))))), Arr(((V)(uc_203)), ((V)(yc_204))), Arr(((V)((uc_203 + (w_207 * 0.6)))), ((V)((yc_204 + (h_208 * 0.35))))), Arr(((V)((uc_203 + w_207))), ((V)((yc_204 + h_208)))))));
n_205++;
}
}
}
if (Truthy(GetC(P_180, "knot", ref _ic183[11]))) {
kn_154.V(Call(ell_32, V.Undef, ((V)((u0_176 + (cw_178 * ToNum(GetC(GetC(P_180, "knot", ref _ic183[12]), "f", ref _ic183[13])))))), ((V)((y_179 + (L_149 * ToNum(GetC(GetC(P_180, "knot", ref _ic183[14]), "y", ref _ic183[15])))))), ((V)(0.42)), ((V)(0.2)), ((V)("fill=\"#6a4222\" opacity=\"0.7\""))));
}
if ((y_179 > 0D)) {
ends_153.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u0_176)), ((V)(y_179))), Arr(((V)(u1_177)), ((V)(y_179))))));
}
y_179 = (y_179 + L_149);
}
i_174++;
}
}
s_150.S(string.Concat("<path d=\"", gr_151.Str, "\" stroke=\"#7a4c26\" stroke-width=\"0.17\" fill=\"none\" opacity=\"0.22\"/><path d=\"", cat_152.Str, "\" stroke=\"#7a4c26\" stroke-width=\"0.2\" fill=\"none\" opacity=\"0.32\"/>", kn_154.Str));
s_150.V(Call(fblot_21, V.Undef, ((V)("lam")), ((V)(16D)), Arr(((V)("#e6b884")), ((V)("#9c6a3a"))), ((V)(0.22)), ((V)(8D))));
s_150.S(string.Concat("<path d=\"", jn_155.Str, "\" stroke=\"#f3cf98\" stroke-width=\"0.14\" opacity=\"0.4\" transform=\"translate(0.24 0)\"/><path d=\"", jn_155.Str, "\" stroke=\"#5e3a1c\" stroke-width=\"0.2\" opacity=\"0.85\"/><path d=\"", ends_153.Str, "\" stroke=\"#f3cf98\" stroke-width=\"0.12\" opacity=\"0.35\" transform=\"translate(0 0.18)\"/><path d=\"", ends_153.Str, "\" stroke=\"#5e3a1c\" stroke-width=\"0.2\" opacity=\"0.85\"/>"));
s_150.V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis215, int _argc209, V _a211, V _a212, V _a213, V _a214, V[] _rest210) => {
V u_216 = default;
double y_217 = 0;
Tup p_218 = default;
double k_219 = 0;
double l_220 = 0;
double a_221 = 0;
u_216 = Call(R_147, V.Undef);
y_217 = (0.2 + (ToNum(Call(R_147, V.Undef)) * 0.8));
p_218 = CallT(W_26, V.Undef, u_216, ((V)(y_217)));
k_219 = H100(H98(y_217));
l_220 = ((1.5 + (ToNum(Call(R_147, V.Undef)) * 3D)) * k_219);
a_221 = ((ToNum(Call(R_147, V.Undef)) - 0.5) * 2.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, p_218.Get(0))), " ", ToStr(Call(f1_16, V.Undef, p_218.Get(1))), "l", ToStr(Call(f1_16, V.Undef, ((V)((l_220 * FdLibm.Cos(a_221)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((l_220 * FdLibm.Sin(a_221)) * 0.5))))), "\" stroke=\"#f7e2c0\" stroke-width=\"0.1\" opacity=\"0.45\"/>")));
return default;
}, 0, "", true)), "join", ref _mc202[5], ((V)(""))));
s_150.V(Call(refl_33, V.Undef, ((V)(0.16)), ((V)("#fff3dc"))));
return Call(FL_22, V.Undef, ((V)(s_150.Str)));
return default;
}, 0, "fLam", false);
fChev_36 = Fn((V _self222, int _argc223, V _a225, V _a226, V _a227, V _a228, V[] _rest224) => {
MC[] _mc258 = _mc;
V R_229 = default;
V PC_230 = default;
double bu_231 = 0;
double by_232 = 0;
double ua_233 = 0;
double ub_234 = 0;
double ya_235 = 0;
double NC_236 = 0;
double cw_237 = 0;
double d_238 = 0;
double p_239 = 0;
V tone_240 = default;
JsStrBuf grain_241 = null;
JsStrBuf fleck_242 = null;
JsStrBuf joints_243 = null;
JsStrBuf s_244 = null;
JsStrBuf bb_245 = null;
JsStrBuf bj_246 = null;
JsStrBuf bg_247 = null;
JsStrBuf sb_248 = null;
JsStrBuf sj_249 = null;
JsStrBuf sg_250 = null;
if (_self222.IsNullish) _self222 = GlobalV;
R_229 = Call(rng_13, V.Undef, ((V)("chev20")));
PC_230 = Arr(((V)("#dcc6a2")), ((V)("#d0b58d")), ((V)("#e4d1b0")), ((V)("#c9ad84")), ((V)("#d7be97")), ((V)("#c2a47b")));
bu_231 = 0.024;
by_232 = 0.04;
ua_233 = (bu_231 + 0.006);
ub_234 = ((1D - bu_231) - 0.006);
ya_235 = (by_232 + 0.009);
NC_236 = 12D;
cw_237 = ((ub_234 - ua_233) / NC_236);
d_238 = (cw_237 * 1.7);
p_239 = 0.044;
tone_240 = InvokeC(PC_230, "map", ref _mc258[6], Fn((V _arrowThis257, int _argc251, V _a253, V _a254, V _a255, V _a256, V[] _rest252) => {
return ((V)(""));
}, 0, "", true));
grain_241 = new JsStrBuf("");
fleck_242 = JsStrBuf.Local("");
joints_243 = JsStrBuf.Local("");
{
double c_259 = 0;
c_259 = 0D;
while (true) {
if (!((c_259 < NC_236))) break;
double u0_261 = 0;
double u1_262 = 0;
double dl_263 = 0;
double dr_264 = 0;
u0_261 = (ua_233 + (c_259 * cw_237));
u1_262 = (u0_261 + cw_237);
dl_263 = (NumTruthy((c_259 % 2D)) ? 0D : d_238);
dr_264 = (NumTruthy((c_259 % 2D)) ? d_238 : 0D);
{
double k_265 = 0;
k_265 = ((-System.Math.Ceiling((d_238 / p_239))) - 1D);
while (true) {
if (!(((ya_235 + (k_265 * p_239)) < 1.05))) break;
double y_267 = 0;
V P_268 = default;
V d0_269 = default;
y_267 = (ya_235 + (k_265 * p_239));
if ((((y_267 + d_238) + p_239) < (ya_235 - 0.01))) {
goto _cont266;
}
P_268 = Arr(Arr(((V)(u0_261)), ((V)((y_267 + dl_263)))), Arr(((V)(u1_262)), ((V)((y_267 + dr_264)))), Arr(((V)(u1_262)), ((V)(((y_267 + dr_264) + p_239)))), Arr(((V)(u0_261)), ((V)(((y_267 + dl_263) + p_239)))));
d0_269 = Call(polyW_28, V.Undef, P_268);
OpSetK(tone_240, ((V)(((double)(ToInt32((ToNum(Call(R_229, V.Undef)) * 6D)) | ToInt32(0D))))), 0, d0_269);
joints_243.V(d0_269);
InvokeC(Arr(((V)((0.28 + (ToNum(Call(R_229, V.Undef)) * 0.14)))), ((V)((0.62 + (ToNum(Call(R_229, V.Undef)) * 0.16))))), "forEach", ref _mc258[7], Fn((V _arrowThis277, int _argc270, V f_276, V _a273, V _a274, V _a275, V[] _rest271) => {
double m_278 = 0;
m_278 = (((ToNum(Call(R_229, V.Undef)) - 0.5) * p_239) * 0.18);
grain_241.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u0_261)), ((V)(((y_267 + dl_263) + (p_239 * ToNum(f_276)))))), Arr(((V)((u0_261 + (cw_237 / 2D)))), ((V)((((y_267 + ((dl_263 + dr_264) / 2D)) + (p_239 * ToNum(f_276))) + m_278)))), Arr(((V)(u1_262)), ((V)(((y_267 + dr_264) + (p_239 * ToNum(f_276)))))))));
return default;
}, 1, "", true));
if (LtN(Call(R_229, V.Undef), 0.3)) {
double t0_279 = 0;
double f_280 = 0;
V at_281 = default;
t0_279 = (ToNum(Call(R_229, V.Undef)) * 0.7);
f_280 = (0.35 + (ToNum(Call(R_229, V.Undef)) * 0.3));
at_281 = FnTup((V _arrowThis289, int _argc282, V t_288, V _a285, V _a286, V _a287, V[] _rest283) => {
return new Tup(((V)((u0_261 + (cw_237 * ToNum(t_288))))), ((V)((((y_267 + dl_263) + ((dr_264 - dl_263) * ToNum(t_288))) + (p_239 * f_280)))));
}, 1, "", true);
fleck_242.V(Call(lineW_29, V.Undef, Arr(Call(at_281, V.Undef, ((V)(t0_279))), Call(at_281, V.Undef, ((V)(((t0_279 + 0.12) + (ToNum(Call(R_229, V.Undef)) * 0.1))))))));
}
_cont266: ;
k_265++;
}
}
c_259++;
}
}
s_244 = new JsStrBuf(string.Concat(string.Concat("<defs><clipPath id=\"cvf\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(ua_233)), ((V)(ya_235))), Arr(((V)(ub_234)), ((V)(ya_235))), Arr(((V)(ub_234)), ((V)(1.05))), Arr(((V)(ua_233)), ((V)(1.05)))))), "\"/></clipPath><clipPath id=\"cvb\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.02)))), Arr(((V)(1D)), ((V)((-0.02)))), Arr(((V)((1D - bu_231))), ((V)(by_232))), Arr(((V)(bu_231)), ((V)(by_232)))))), "\"/></clipPath>"), string.Concat("<clipPath id=\"cvl\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.02)))), Arr(((V)(bu_231)), ((V)(by_232))), Arr(((V)(bu_231)), ((V)(1.05))), Arr(((V)(0D)), ((V)(1.05)))))), "\"/></clipPath><clipPath id=\"cvr\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(1D)), ((V)((-0.02)))), Arr(((V)(1D)), ((V)(1.05))), Arr(((V)((1D - bu_231))), ((V)(1.05))), Arr(((V)((1D - bu_231))), ((V)(by_232)))))), "\"/></clipPath></defs><rect width=\"80\" height=\"56\" fill=\"#5e3f24\"/>")));
s_244.S(string.Concat("<g clip-path=\"url(#cvf)\">", ToStr(InvokeC(InvokeC(tone_240, "map", ref _mc258[8], Fn((V _arrowThis298, int _argc290, V t_296, V i_297, V _a294, V _a295, V[] _rest291) => {
return ((V)(string.Concat("<path d=\"", ToStr(t_296), "\" fill=\"", ToStr(GetK(PC_230, i_297)), "\"/>")));
}, 2, "", true)), "join", ref _mc258[9], ((V)("")))), "<path d=\"", grain_241.Str, "\" stroke=\"#9a7a52\" stroke-width=\"0.14\" fill=\"none\" opacity=\"0.4\"/><path d=\"", fleck_242.Str, "\" stroke=\"#8a6a44\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.45\"/>")).S(string.Concat("<path d=\"", joints_243.Str, "\" fill=\"none\" stroke=\"#8c6c48\" stroke-width=\"0.18\" opacity=\"0.85\"/></g>"));
bb_245 = JsStrBuf.Local("");
bj_246 = JsStrBuf.Local("");
bg_247 = JsStrBuf.Local("");
{
double u_299 = 0;
double n_300 = 0;
u_299 = (-0.05);
n_300 = 0D;
while (true) {
if (!((u_299 < 1D))) break;
bb_245.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(u_299)), ((V)((-0.02)))), Arr(((V)((u_299 + 0.11))), ((V)((-0.02)))), Arr(((V)((u_299 + 0.11))), ((V)(by_232))), Arr(((V)(u_299)), ((V)(by_232)))))), "\" fill=\"", ToStr(GetIdx(PC_230, (((n_300 * 2D) + 1D) % 6D))), "\"/>"));
bj_246.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u_299)), ((V)((-0.02)))), Arr(((V)(u_299)), ((V)(by_232))))));
u_299 = (u_299 + 0.11);
n_300++;
}
}
bg_247.V(Add(Call(lineW_29, V.Undef, Arr(Arr(((V)(0D)), ((V)((by_232 * 0.35)))), Arr(((V)(1D)), ((V)((by_232 * 0.35)))))), Call(lineW_29, V.Undef, Arr(Arr(((V)(0D)), ((V)((by_232 * 0.7)))), Arr(((V)(1D)), ((V)((by_232 * 0.7))))))));
sb_248 = new JsStrBuf("");
sj_249 = new JsStrBuf("");
sg_250 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(0D)), ((V)(bu_231))), Arr(((V)((1D - bu_231))), ((V)(1D)))), "forEach", ref _mc258[10], Fn((V _arrowThis314, int _argc302, V _a304, V side_308, V _a306, V _a307, V[] _rest303) => {
V a_311 = default;
V b_313 = default;
{ V _t309 = ListOf(_a304);
{ V _t310 = GetIdx(_t309, 0D);
a_311 = _t310; }
{ V _t312 = GetIdx(_t309, 1D);
b_313 = _t312; }
}
{
double y_315 = 0;
double n_316 = 0;
y_315 = ((-0.1) + (ToNum(side_308) * 0.07));
n_316 = 0D;
while (true) {
if (!((y_315 < 1.05))) break;
sb_248.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(a_311, ((V)(y_315))), Arr(b_313, ((V)(y_315))), Arr(b_313, ((V)((y_315 + 0.2)))), Arr(a_311, ((V)((y_315 + 0.2))))))), "\" fill=\"", ToStr(GetIdx(PC_230, (ToNum(Add(((V)((n_316 * 3D))), side_308)) % 6D))), "\"/>"));
sj_249.V(Call(lineW_29, V.Undef, Arr(Arr(a_311, ((V)(y_315))), Arr(b_313, ((V)(y_315))))));
y_315 = (y_315 + 0.2);
n_316++;
}
}
sg_250.V(Call(lineW_29, V.Undef, Arr(Arr(Add(a_311, ((V)(((ToNum(b_313) - ToNum(a_311)) * 0.4)))), ((V)(0D))), Arr(Add(a_311, ((V)(((ToNum(b_313) - ToNum(a_311)) * 0.4)))), ((V)(1.05))))));
return default;
}, 2, "", true));
s_244.S(string.Concat("<g clip-path=\"url(#cvb)\">", bb_245.Str, "<path d=\"", bg_247.Str, "\" stroke=\"#9a7a52\" stroke-width=\"0.14\" opacity=\"0.4\" fill=\"none\"/><path d=\"", bj_246.Str, "\" stroke=\"#8c6c48\" stroke-width=\"0.18\"/></g>"));
InvokeC(Arr(((V)("cvl")), ((V)("cvr"))), "forEach", ref _mc258[11], Fn((V _arrowThis325, int _argc318, V c_324, V _a321, V _a322, V _a323, V[] _rest319) => {
return ((V)(s_244.S(string.Concat("<g clip-path=\"url(#", ToStr(c_324), ")\">", sb_248.Str, "<path d=\"", sg_250.Str, "\" stroke=\"#9a7a52\" stroke-width=\"0.14\" opacity=\"0.4\" fill=\"none\"/><path d=\"", sj_249.Str, "\" stroke=\"#8c6c48\" stroke-width=\"0.18\"/></g>")).Str));
}, 1, "", true));
s_244.S(string.Concat("<path d=\"", ToStr(Call(lineW_29, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.02)))), Arr(((V)(bu_231)), ((V)(by_232))), Arr(((V)(bu_231)), ((V)(1.05)))))), "M", ToStr(Call(WP_27, V.Undef, ((V)(1D)), ((V)((-0.02))))), "L", ToStr(Call(WP_27, V.Undef, ((V)((1D - bu_231))), ((V)(by_232)))), "L", ToStr(Call(WP_27, V.Undef, ((V)((1D - bu_231))), ((V)(1.05)))), "\" stroke=\"#8c6c48\" stroke-width=\"0.18\" fill=\"none\"/>"));
s_244.V(Add(Call(fblot_21, V.Undef, ((V)("chev")), ((V)(18D)), Arr(((V)("#f2e4c8")), ((V)("#b8986c"))), ((V)(0.2)), ((V)(8D))), Call(refl_33, V.Undef, ((V)(0.12)), ((V)("#fff8e8")))));
return Call(FL_22, V.Undef, ((V)(s_244.Str)));
return default;
}, 0, "fChev", false);
fTerr_37 = Fn((V _self326, int _argc327, V _a329, V _a330, V _a331, V _a332, V[] _rest328) => {
MC[] _mc354 = _mc;
V R_333 = default;
V CH_334 = default;
V tot_335 = default;
V dd_336 = default;
JsStrBuf s_337 = null;
double TW_338 = 0;
double TH_339 = 0;
V fine_340 = default;
JsStrBuf pat_341 = null;
JsStrBuf bandS_342 = null;
V loop_343 = default;
JsStrBuf br_344 = null;
if (_self326.IsNullish) _self326 = GlobalV;
R_333 = Call(rng_13, V.Undef, ((V)("terr20")));
CH_334 = Arr(Arr(((V)("#9b9a95")), ((V)(25D))), Arr(((V)("#fbf8f2")), ((V)(18D))), Arr(((V)("#c76f4c")), ((V)(14D))), Arr(((V)("#93a88c")), ((V)(12D))), Arr(((V)("#e2b39f")), ((V)(12D))), Arr(((V)("#3f3e42")), ((V)(10D))), Arr(((V)("#d6a647")), ((V)(3D))), Arr(((V)("#b9c3c9")), ((V)(6D))));
tot_335 = InvokeC(CH_334, "reduce", ref _mc354[12], Fn((V _arrowThis353, int _argc345, V a_351, V c_352, V _a349, V _a350, V[] _rest346) => {
return Add(a_351, GetI(c_352, 1));
}, 2, "", true), ((V)(0D)));
dd_336 = InvokeC(CH_334, "map", ref _mc354[13], Fn((V _arrowThis361, int _argc355, V _a357, V _a358, V _a359, V _a360, V[] _rest356) => {
return ((V)(""));
}, 0, "", true));
s_337 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs><radialGradient id=\"t20h\" cx=\"50%\" cy=\"62%\" r=\"65%\"><stop offset=\"0\" stop-color=\"#ff9a4a\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#ff9a4a\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"80\" height=\"56\" fill=\"#ece6da\"/>").V(Call(fblot_21, V.Undef, ((V)("terr")), ((V)(26D)), Arr(((V)("#f4efe5")), ((V)("#ddd4c4")), ((V)("#ebe3d2"))), ((V)(0.5)), ((V)(8D)))).End());
TW_338 = 20D;
TH_339 = 14D;
fine_340 = Arr(((V)("")), ((V)("")));
{
double i_362 = 0;
i_362 = 0D;
while (true) {
if (!((i_362 < 520D))) break;
double x_364 = 0;
double y_365 = 0;
double z_366 = 0;
x_364 = (ToNum(Call(R_333, V.Undef)) * TW_338);
y_365 = (ToNum(Call(R_333, V.Undef)) * TH_339);
z_366 = (0.12 + (ToNum(Call(R_333, V.Undef)) * 0.1));
OpSetK(fine_340, ((V)((i_362 % 2D))), 0, ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)(x_364)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(y_365)))), "h", ToStr(Call(f1_16, V.Undef, ((V)(z_366)))), "v", ToStr(Call(f1_16, V.Undef, ((V)((z_366 * 0.8))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((-z_366))))), "Z"))));
i_362++;
}
}
{
double i_367 = 0;
i_367 = 0D;
while (true) {
if (!((i_367 < 300D))) break;
double q_369 = 0;
double c_370 = 0;
V z_371 = default;
double r_372 = 0;
double x_373 = 0;
double y_374 = 0;
double n_375 = 0;
double a0_376 = 0;
q_369 = (ToNum(Call(R_333, V.Undef)) * ToNum(tot_335));
c_370 = 0D;
while (Gt(((V)(q_369)), GetI(GetIdx(CH_334, c_370), 1))) {
q_369 = (q_369 - ToNum(GetI(GetIdx(CH_334, c_370), 1)));
c_370++;
}
z_371 = Call(R_333, V.Undef);
r_372 = (LtN(z_371, 0.14) ? (0.5 + (ToNum(Call(R_333, V.Undef)) * 0.3)) : (LtN(z_371, 0.5) ? (0.3 + (ToNum(Call(R_333, V.Undef)) * 0.2)) : (0.15 + (ToNum(Call(R_333, V.Undef)) * 0.15))));
x_373 = (r_372 + (ToNum(Call(R_333, V.Undef)) * (TW_338 - (2D * r_372))));
y_374 = (r_372 + (ToNum(Call(R_333, V.Undef)) * (TH_339 - (2D * r_372))));
n_375 = (5D + ((double)(ToInt32((ToNum(Call(R_333, V.Undef)) * 2D)) | ToInt32(0D))));
a0_376 = (ToNum(Call(R_333, V.Undef)) * 6.3);
OpSetK(dd_336, ((V)(c_370)), 0, ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(n_375)), Fn((V _arrowThis384, int _argc377, V j_383, V _a380, V _a381, V _a382, V[] _rest378) => {
double a_385 = 0;
double rr_386 = 0;
a_385 = ((a0_376 + (((ToNum(j_383) * 2D) * PI_11) / n_375)) + ((ToNum(Call(R_333, V.Undef)) - 0.5) * 0.8));
rr_386 = (r_372 * (0.6 + (ToNum(Call(R_333, V.Undef)) * 0.5)));
return ((V)(JsStrBuf.Begin().S((Truthy(j_383) ? "L" : "M")).V(Call(f1_16, V.Undef, ((V)((x_373 + (rr_386 * FdLibm.Cos(a_385))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((y_374 + (rr_386 * FdLibm.Sin(a_385))))))).End()));
return default;
}, 1, "", true)), "join", ref _mc354[14], ((V)("")))).S("Z").End())));
i_367++;
}
}
pat_341 = JsStrBuf.Local(string.Concat("<g id=\"tzc\"><path d=\"", ToStr(GetI(fine_340, 0)), "\" fill=\"#a9a59c\" opacity=\"0.6\"/><path d=\"", ToStr(GetI(fine_340, 1)), "\" fill=\"#d9a88e\" opacity=\"0.5\"/>", ToStr(InvokeC(InvokeC(dd_336, "map", ref _mc354[15], Fn((V _arrowThis395, int _argc387, V d_393, V i_394, V _a391, V _a392, V[] _rest388) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_393), "\" fill=\"", ToStr(GetI(GetK(CH_334, i_394), 0)), "\"/>")));
}, 2, "", true)), "join", ref _mc354[16], ((V)("")))), "</g>"));
bandS_342 = JsStrBuf.Local("");
{
double b_396 = 0;
b_396 = 0D;
while (true) {
if (!((b_396 < 10D))) break;
double y0_398 = 0;
double y1_399 = 0;
double vm_400 = 0;
double k_401 = 0;
double sq_402 = 0;
y0_398 = (b_396 / 10D);
y1_399 = ((b_396 + 1D) / 10D);
vm_400 = H98(((y0_398 + y1_399) / 2D));
k_401 = (H100(vm_400) * 0.95);
sq_402 = (0.55 + (0.2 * vm_400));
pat_341.S(string.Concat("<pattern id=\"tz", NumStr(b_396), "\" width=\"", NumStr(TW_338), "\" height=\"", NumStr(TH_339), "\" patternUnits=\"userSpaceOnUse\" patternTransform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((b_396 * 7.3))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((b_396 * 3.1))))), ") scale(", ToStr(Call(n4_17, V.Undef, ((V)(k_401)))), " ", ToStr(Call(n4_17, V.Undef, ((V)((k_401 * sq_402))))), ")\"><use href=\"#tzc\"/></pattern>"));
bandS_342.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)((-0.03))), ((V)((y0_398 - 0.002)))), Arr(((V)(1.03)), ((V)((y0_398 - 0.002)))), Arr(((V)(1.03)), ((V)(((b_396 == 9D) ? 1.05 : y1_399)))), Arr(((V)((-0.03))), ((V)(((b_396 == 9D) ? 1.05 : y1_399))))))), "\" fill=\"url(#tz", NumStr(b_396), ")\"/>"));
b_396++;
}
}
s_337.S(string.Concat("<defs>", pat_341.Str, "</defs>", bandS_342.Str));
loop_343 = Arr();
{
double j_403 = 0;
double y_404 = 0;
j_403 = 0D;
y_404 = 0.08;
while (true) {
if (!((y_404 < 1.02))) break;
double a_406 = 0;
double b_407 = 0;
a_406 = (NumTruthy((j_403 % 2D)) ? 0.94 : 0.06);
b_407 = (NumTruthy((j_403 % 2D)) ? 0.06 : 0.94);
InvokeC(loop_343, "push", ref _mc354[17], Arr(((V)(a_406)), ((V)(y_404))), Arr(((V)(b_407)), ((V)(y_404))), Arr(((V)(b_407)), ((V)((y_404 + 0.065)))));
j_403++;
y_404 = (y_404 + 0.13);
}
}
s_337.S(string.Concat("<path d=\"", ToStr(TR_23), "\" fill=\"url(#t20h)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.35;1;0.35")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(Call(crvW_30, V.Undef, loop_343)), "\" stroke=\"#ff8a3a\" stroke-width=\"2.6\" fill=\"none\" opacity=\"0.04\" filter=\"url(#fb3)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.03;0.13;0.03")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"));
br_344 = new JsStrBuf("");
InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "forEach", ref _mc354[18], Fn((V _arrowThis415, int _argc408, V u_414, V _a411, V _a412, V _a413, V[] _rest409) => {
return ((V)(br_344.V(Call(lineW_29, V.Undef, Arr(Arr(u_414, ((V)(0D))), Arr(u_414, ((V)(1.02)))))).Str));
}, 1, "", true));
InvokeC(Arr(((V)((1D / 3D))), ((V)((2D / 3D)))), "forEach", ref _mc354[19], Fn((V _arrowThis423, int _argc416, V y_422, V _a419, V _a420, V _a421, V[] _rest417) => {
return ((V)(br_344.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(0D)), y_422), Arr(((V)(1D)), y_422)))).Str));
}, 1, "", true));
s_337.S(string.Concat("<path d=\"", br_344.Str, "\" stroke=\"#9a7024\" stroke-width=\"0.48\" fill=\"none\"/><path d=\"", br_344.Str, "\" stroke=\"#e8c472\" stroke-width=\"0.22\" fill=\"none\"/><path d=\"", br_344.Str, "\" stroke=\"#fff0b8\" stroke-width=\"0.1\" fill=\"none\" transform=\"translate(-0.08 -0.1)\"/>"));
s_337.V(Call(refl_33, V.Undef, ((V)(0.3))));
return Call(FL_22, V.Undef, ((V)(s_337.Str)));
return default;
}, 0, "fTerr", false);
fOnyx_38 = Fn((V _self424, int _argc425, V _a427, V _a428, V _a429, V _a430, V[] _rest426) => {
MC[] _mc474 = _mc;
V R_431 = default;
V BC_432 = default;
JsStrBuf s_433 = null;
JsStrBuf bands_434 = null;
JsStrBuf lines_435 = null;
V band_436 = default;
V vein_437 = default;
V walk_438 = default;
if (_self424.IsNullish) _self424 = GlobalV;
R_431 = Call(rng_13, V.Undef, ((V)("onyx20")));
BC_432 = Arr(((V)("#f6e2b4")), ((V)("#d9a85e")), ((V)("#f2d49a")), ((V)("#c98f48")), ((V)("#fbefd2")), ((V)("#e3b56c")), ((V)("#b8783a")));
s_433 = new JsStrBuf("<defs><radialGradient id=\"ox20\" cx=\"50%\" cy=\"62%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#ffe0a0\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe0a0\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"80\" height=\"56\" fill=\"#e3bb78\"/>");
bands_434 = JsStrBuf.Local("<g filter=\"url(#fb2)\">");
lines_435 = JsStrBuf.Local("");
band_436 = Fn((V _arrowThis449, int _argc439, V c_445, V ph_446, V ph2_447, V o_448, V[] _rest440) => {
return Call(rep_18, V.Undef, ((V)(13D)), FnTup((V _arrowThis457, int _argc450, V j_456, V _a453, V _a454, V _a455, V[] _rest451) => {
double x_458 = 0;
x_458 = ((-0.05) + (ToNum(j_456) * 0.1));
return new Tup(((V)(x_458)), Add(((V)((((ToNum(Add(c_445, ((V)((0.42 * x_458))))) - ((0.18 * x_458) * x_458)) + (0.035 * FdLibm.Sin(ToNum(Add(((V)((((2D * PI_11) * 1.2) * x_458))), ph_446))))) + (0.015 * FdLibm.Sin(ToNum(Add(((V)((((2D * PI_11) * 3.3) * x_458))), ph2_447))))))), (o_448 is var _t459 && Truthy(_t459) ? _t459 : ((V)(0D)))));
return default;
}, 1, "", true));
}, 4, "", true);
{
double c_460 = 0;
c_460 = (-0.6);
while (true) {
if (!((c_460 < 1.25))) break;
double ph_462 = 0;
double ph2_463 = 0;
V d_464 = default;
ph_462 = (ToNum(Call(R_431, V.Undef)) * 6D);
ph2_463 = (ToNum(Call(R_431, V.Undef)) * 6D);
d_464 = Call(crvW_30, V.Undef, Call(band_436, V.Undef, ((V)(c_460)), ((V)(ph_462)), ((V)(ph2_463))));
bands_434.S(string.Concat("<path d=\"", ToStr(d_464), "\" stroke=\"", ToStr(GetIdx(BC_432, ((double)(ToInt32((ToNum(Call(R_431, V.Undef)) * ToNum(GetLen(BC_432)))) | ToInt32(0D))))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D + (ToNum(Call(R_431, V.Undef)) * 3.4)))))), "\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_431, V.Undef)) * 0.4)))))), "\"/>"));
if (LtN(Call(R_431, V.Undef), 0.6)) {
V o_465 = default;
V w_466 = default;
o_465 = (LtN(Call(R_431, V.Undef), 0.5) ? V.True : V.False);
w_466 = Call(f1_16, V.Undef, ((V)((0.08 + (ToNum(Call(R_431, V.Undef)) * 0.12)))));
lines_435.S(string.Concat("<path d=\"", ToStr(d_464), "\" stroke=\"", (Truthy(o_465) ? "#9a5e26" : "#fff6e2"), "\" stroke-width=\"", ToStr(w_466), "\" fill=\"none\" opacity=\"0.5\"/>"));
if (LtN(Call(R_431, V.Undef), 0.5)) {
lines_435.S(string.Concat("<path d=\"", ToStr(Call(crvW_30, V.Undef, Call(band_436, V.Undef, ((V)(c_460)), ((V)(ph_462)), ((V)(ph2_463)), ((V)(0.006))))), "\" stroke=\"", (Truthy(o_465) ? "#9a5e26" : "#fff6e2"), "\" stroke-width=\"", ToStr(w_466), "\" fill=\"none\" opacity=\"0.35\"/>"));
}
}
c_460 = (c_460 + (0.04 + (ToNum(Call(R_431, V.Undef)) * 0.05)));
}
}
s_433.S(bands_434.Str).S("</g>").S(string.Concat("<g filter=\"url(#fb3)\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis473, int _argc467, V _a469, V _a470, V _a471, V _a472, V[] _rest468) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(crvW_30, V.Undef, Call(band_436, V.Undef, ((V)(((ToNum(Call(R_431, V.Undef)) * 1.1) - 0.2))), ((V)((ToNum(Call(R_431, V.Undef)) * 6D))), ((V)((ToNum(Call(R_431, V.Undef)) * 6D)))))), "\" stroke=\"#a4602a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((4D + (ToNum(Call(R_431, V.Undef)) * 4D)))))), "\" fill=\"none\" opacity=\"0.28\"/>")));
}, 0, "", true)), "join", ref _mc474[20], ((V)("")))), "</g>")).S(lines_435.Str).V(Call(fblot_21, V.Undef, ((V)("onyx")), ((V)(20D)), Arr(((V)("#fff6e2")), ((V)("#f9e0a8")), ((V)("#c98a44"))), ((V)(0.36)), ((V)(7D))));
s_433.S(string.Concat("<path d=\"", ToStr(TR_23), "\" fill=\"url(#ox20)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;1;0.45")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"));
vein_437 = Fn((V _arrowThis484, int _argc475, V pts_481, V i_482, V w_483, V _a480, V[] _rest476) => {
V d_485 = default;
d_485 = Call(lineW_29, V.Undef, pts_481);
return ((V)(string.Concat(string.Concat("<path d=\"", ToStr(d_485), "\" stroke=\"#ffc94a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(w_483)))))), "\" fill=\"none\" opacity=\"0.3\" stroke-linejoin=\"round\" filter=\"url(#fb2)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.15;0.55;0.15")), ((V)(4D)), ((V)(((-ToNum(i_482)) * 0.9))), Call(SPL_15, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(d_485), "\" stroke=\"#a8761f\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.32 * ToNum(w_483)))))), "\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_485), "\" stroke=\"#ffe08a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.15 * ToNum(w_483)))))), "\" fill=\"none\" stroke-linejoin=\"round\"/>"), string.Concat("<path d=\"", ToStr(d_485), "\" pathLength=\"100\" stroke=\"#fff3c0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(w_483)))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"2.5 97.5\" fill=\"none\" filter=\"url(#fb1)\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-100\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)((6D + (ToNum(i_482) * 0.8)))))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(i_482)) * 1.7))))), "s\" repeatCount=\"indefinite\"/></path>"))));
return default;
}, 3, "", true);
walk_438 = Fn((V _arrowThis498, int _argc486, V u_492, V y_493, V y1_494, V du_495, V[] _rest487) => {
MC[] _mc500 = _mc;
V pts_499 = default;
V jit_496 = default;
V st_497 = default;
jit_496 = (_argc486 > 4 ? _rest487[0] : V.Undef);
st_497 = (_argc486 > 5 ? _rest487[1] : V.Undef);
pts_499 = Arr(Arr(u_492, y_493));
while (Lt(y_493, y1_494)) {
y_493 = Add(y_493, ((V)((ToNum(st_497) * ToNum(Add(((V)(0.5)), Call(R_431, V.Undef)))))));
u_492 = Add(u_492, Add(((V)(((ToNum(Call(R_431, V.Undef)) - 0.5) * ToNum(jit_496)))), du_495));
PushC(pts_499, ref _mc500[21], Arr(u_492, y_493));
}
return pts_499;
return default;
}, 6, "", true);
InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.02))), Arr(((V)(0.52)), ((V)((-0.03)))), Arr(((V)(0.83)), ((V)(0.01)))), "forEach", ref _mc474[22], Fn((V _arrowThis513, int _argc501, V _a503, V k_507, V _a505, V _a506, V[] _rest502) => {
V pts_514 = default;
V u0_510 = default;
V du_512 = default;
{ V _t508 = ListOf(_a503);
{ V _t509 = GetIdx(_t508, 0D);
u0_510 = _t509; }
{ V _t511 = GetIdx(_t508, 1D);
du_512 = _t511; }
}
pts_514 = Call(walk_438, V.Undef, u0_510, ((V)((-0.06))), ((V)(1.05)), ((V)((ToNum(du_512) * 0.3))), ((V)(0.035)), ((V)(0.035)));
s_433.V(Call(vein_437, V.Undef, pts_514, k_507, ((V)(1D))));
Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis522, int _argc515, V j_521, V _a518, V _a519, V _a520, V[] _rest516) => {
V q_523 = default;
q_523 = GetIdx(pts_514, (3D + ((double)(ToInt32((ToNum(Call(R_431, V.Undef)) * (ToNum(GetLen(pts_514)) - 6D))) | ToInt32(0D)))));
s_433.V(Call(vein_437, V.Undef, Call(walk_438, V.Undef, GetI(q_523, 0), GetI(q_523, 1), Add(Add(GetI(q_523, 1), ((V)(0.1))), ((V)((ToNum(Call(R_431, V.Undef)) * 0.12)))), ((V)(((LtN(Call(R_431, V.Undef), 0.5) ? (-1D) : 1D) * 0.012))), ((V)(0.025)), ((V)(0.025))), Add(Add(((V)((ToNum(k_507) * 3D))), j_521), ((V)(3D))), ((V)(0.6))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
s_433.V(Call(refl_33, V.Undef, ((V)(0.24)), ((V)("#fff8e4"))));
return Call(FL_22, V.Undef, ((V)(s_433.Str)));
return default;
}, 0, "fOnyx", false);
RD_8 = GetC(GV("window", ref _ic524[16]), "RenoDraw", ref _ic524[17]);
X_9 = GetC(GV("window", ref _ic524[18]), "House3D", ref _ic524[19]);
if (!(Truthy((((((RD_8 is var _t525 && !Truthy(_t525) ? _t525 : GetC(RD_8, "PLUS19", ref _ic524[20])) is var _t526 && !Truthy(_t526) ? _t526 : GetC(RD_8, "H13", ref _ic524[21])) is var _t527 && !Truthy(_t527) ? _t527 : GetC(RD_8, "H10", ref _ic524[22])) is var _t528 && !Truthy(_t528) ? _t528 : X_9) is var _t529 && !Truthy(_t529) ? _t529 : GetC(X_9, "K", ref _ic524[23]))))) {
Call(GV("setTimeout", ref _ic524[24]), V.Undef, boot_530.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS20", ref _ic524[25]))) {
return default;
}
shade_10 = GetC(GetC(X_9, "K", ref _ic524[26]), "shade", ref _ic524[27]);
PI_11 = System.Math.PI;
H_12 = GetC(RD_8, "H10", ref _ic524[28]);
{ V _t531 = H_12;
if (_t531.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t531));
{ V _t532 = Get(_t531, "rng");
rng_13 = _t532; }
{ V _t533 = Get(_t531, "an");
an_14 = _t533; }
{ V _t534 = Get(_t531, "SPL");
SPL_15 = _t534; }
{ V _t535 = Get(_t531, "f1");
f1_16 = _t535; }
{ V _t536 = Get(_t531, "n4");
n4_17 = _t536; }
{ V _t537 = Get(_t531, "rep");
rep_18 = _t537; } }
{ V _t538 = GetC(RD_8, "H13", ref _ic524[29]);
if (_t538.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t538));
{ V _t539 = Get(_t538, "px");
px_19 = _t539; }
{ V _t540 = Get(_t538, "crv");
crv_20 = _t540; }
{ V _t541 = Get(_t538, "fblot");
fblot_21 = _t541; }
{ V _t542 = Get(_t538, "FL");
FL_22 = _t542; } }
TR_23 = ((V)("M14 0H66L80 56H0Z"));
wk_24 = Fn((V _arrowThis549, int _argc543, V v_101, V _a546, V _a547, V _a548, V[] _rest544) => {
return ((V)(((52D + (28D * ToNum(v_101))) / 80D)));
}, 1, "", true);
gv_25 = Fn((V _arrowThis556, int _argc550, V t_99, V _a553, V _a554, V _a555, V[] _rest551) => {
return ((V)((ToNum(t_99) * (0.7 + (0.3 * ToNum(t_99))))));
}, 1, "", true);
W_26 = Fn((V _arrowThis565, int _argc557, V u_563, V y_564, V _a561, V _a562, V[] _rest558) => {
return Call(px_19, V.Undef, u_563, ((V)(H98(ToNum(y_564)))));
}, 2, "", true);
WP_27 = Fn((V _arrowThis574, int _argc566, V u_572, V y_573, V _a570, V _a571, V[] _rest567) => {
Tup p_575 = default;
p_575 = CallT(W_26, V.Undef, u_572, y_573);
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, p_575.Get(0))).S(" ").V(Call(f1_16, V.Undef, p_575.Get(1))).End()));
return default;
}, 2, "", true);
polyW_28 = Fn((V _arrowThis583, int _argc576, V pts_582, V _a579, V _a580, V _a581, V[] _rest577) => {
MC[] _mc596 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_582, "map", ref _mc596[23], Fn((V _arrowThis595, int _argc584, V _a586, V _a587, V _a588, V _a589, V[] _rest585) => {
V u_592 = default;
V y_594 = default;
{ V _t590 = ListOf(_a586);
{ V _t591 = GetIdx(_t590, 0D);
u_592 = _t591; }
{ V _t593 = GetIdx(_t590, 1D);
y_594 = _t593; }
}
return Call(WP_27, V.Undef, u_592, y_594);
}, 1, "", true)), "join", ref _mc596[24], ((V)("L")))).S("Z").End()));
}, 1, "", true);
lineW_29 = Fn((V _arrowThis604, int _argc597, V pts_603, V _a600, V _a601, V _a602, V[] _rest598) => {
MC[] _mc617 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_603, "map", ref _mc617[25], Fn((V _arrowThis616, int _argc605, V _a607, V _a608, V _a609, V _a610, V[] _rest606) => {
V u_613 = default;
V y_615 = default;
{ V _t611 = ListOf(_a607);
{ V _t612 = GetIdx(_t611, 0D);
u_613 = _t612; }
{ V _t614 = GetIdx(_t611, 1D);
y_615 = _t614; }
}
return Call(WP_27, V.Undef, u_613, y_615);
}, 1, "", true)), "join", ref _mc617[26], ((V)("L")))).End()));
}, 1, "", true);
crvW_30 = Fn((V _arrowThis625, int _argc618, V pts_624, V _a621, V _a622, V _a623, V[] _rest619) => {
MC[] _mc638 = _mc;
return Call(crv_20, V.Undef, InvokeC(pts_624, "map", ref _mc638[27], FnTup((V _arrowThis637, int _argc626, V _a628, V _a629, V _a630, V _a631, V[] _rest627) => {
V u_634 = default;
V y_636 = default;
{ V _t632 = ListOf(_a628);
{ V _t633 = GetIdx(_t632, 0D);
u_634 = _t633; }
{ V _t635 = GetIdx(_t632, 1D);
y_636 = _t635; }
}
return new Tup(u_634, ((V)(H98(ToNum(y_636)))));
}, 1, "", true)));
}, 1, "", true);
chip_31 = Fn((V _arrowThis650, int _argc639, V R_645, V u_646, V y_647, V r_648, V[] _rest640) => {
Tup p_651 = default;
double v_652 = 0;
double k_653 = 0;
double sq_654 = 0;
double a0_655 = 0;
JsStrBuf d_656 = null;
V n_649 = default;
n_649 = (_argc639 > 4 ? _rest640[0] : V.Undef);
p_651 = CallT(W_26, V.Undef, u_646, y_647);
v_652 = H98(ToNum(y_647));
k_653 = (ToNum(r_648) * H100(v_652));
sq_654 = (0.5 + (0.2 * v_652));
a0_655 = (ToNum(Call(R_645, V.Undef)) * 6.3);
d_656 = JsStrBuf.Local("");
{
double i_657 = 0;
i_657 = 0D;
while (true) {
if (!(Lt(((V)(i_657)), n_649))) break;
double a_659 = 0;
double rr_660 = 0;
a_659 = ((a0_655 + (((i_657 * 2D) * PI_11) / ToNum(n_649))) + ((ToNum(Call(R_645, V.Undef)) - 0.5) * 0.8));
rr_660 = (k_653 * (0.6 + (ToNum(Call(R_645, V.Undef)) * 0.55)));
d_656.S((NumTruthy(i_657) ? "L" : "M")).V(Call(f1_16, V.Undef, Add(p_651.Get(0), ((V)((rr_660 * FdLibm.Cos(a_659))))))).S(" ").V(Call(f1_16, V.Undef, Add(p_651.Get(1), ((V)(((rr_660 * FdLibm.Sin(a_659)) * sq_654))))));
i_657++;
}
}
return ((V)(string.Concat(d_656.Str, "Z")));
return default;
}, 5, "", true);
ell_32 = Fn((V _arrowThis672, int _argc661, V u_667, V y_668, V rx_669, V ry_670, V[] _rest662) => {
Tup p_673 = default;
double k_674 = 0;
V ex_671 = default;
ex_671 = (_argc661 > 4 ? _rest662[0] : V.Undef);
p_673 = CallT(W_26, V.Undef, u_667, y_668);
k_674 = H100(H98(ToNum(y_668)));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, p_673.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_673.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(rx_669) * k_674))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(ry_670) * k_674))))), "\" ", ToStr(ex_671), "/>")));
return default;
}, 5, "", true);
refl_33 = Fn((V _arrowThis683, int _argc675, V op_681, V col_682, V _a679, V _a680, V[] _rest676) => {
return ((V)(string.Concat("<g filter=\"url(#fb3)\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.17)), ((V)(0D))), Arr(((V)(0.33)), ((V)(0D))), Arr(((V)(0.37)), ((V)(0.5))), Arr(((V)(0.14)), ((V)(0.5)))))), "\" fill=\"", ToStr((col_682 is var _t684 && Truthy(_t684) ? _t684 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(op_681), "\"/><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.2)), ((V)(0D))), Arr(((V)(0.3)), ((V)(0D))), Arr(((V)(0.32)), ((V)(0.3))), Arr(((V)(0.18)), ((V)(0.3)))))), "\" fill=\"", ToStr((col_682 is var _t685 && Truthy(_t685) ? _t685 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(op_681) * 0.8))))), "\"/>", ToStr(Call(ell_32, V.Undef, ((V)(0.55)), ((V)(0.22)), ((V)(7D)), ((V)(2D)), ((V)(string.Concat("fill=\"", ToStr((col_682 is var _t686 && Truthy(_t686) ? _t686 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(op_681) * 0.7))))), "\""))))), "</g>")));
}, 2, "", true);
FLOOR20_39 = Lit(ref _sh[4], _ln[4], fLino_34, fLam_35, fChev_36, fTerr_37, fOnyx_38);
MEMO_40 = NewObj(0).V;
draw19_41 = GetC(RD_8, "draw", ref _ic524[30]);
SetC(RD_8, "draw", Fn((V _arrowThis695, int _argc687, V r_693, V o_694, V _a691, V _a692, V[] _rest688) => {
MC[] _mc702 = _mc;
IC[] _ic697 = _ic;
V res_696 = default;
res_696 = Call(draw19_41, V.Undef, r_693, o_694);
if (Truthy(((!(Truthy(res_696)) ? V.True : V.False) is var _t698 && Truthy(_t698) ? _t698 : GetC(res_696, "_p20", ref _ic697[31])))) {
return res_696;
}
try {
V f_699 = default;
f_699 = (GetC(r_693, "f20", ref _ic697[32]) is var _t700 && !Truthy(_t700) ? _t700 : GetK(FLOOR20_39, GetC(r_693, "f20", ref _ic697[33])));
if (Truthy((f_699 is var _t701 && !Truthy(_t701) ? _t701 : GetC(res_696, "surf", ref _ic697[34])))) {
SetC(res_696, "_p20", ((V)(1D)), ref _ic697[35]);
SetC(res_696, "vb", ((V)("0 0 80 56")), ref _ic697[36]);
SetC(res_696, "svg", (GetK(MEMO_40, GetC(r_693, "f20", ref _ic697[37])) is var _t703 && Truthy(_t703) ? _t703 : SetK(MEMO_40, GetC(r_693, "f20", ref _ic697[38]), InvokeC(RD_8, "svgDoc", ref _mc702[28], ((V)("0 0 80 56")), Arr(), Call(f_699, V.Undef)))), ref _ic697[39]);
SetC(res_696, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic697[42]), V.Undef, GetC(res_696, "svg", ref _ic697[41]))).End())), ref _ic697[43]);
}
} catch (System.Exception _ex704) {
V e_705 = default;
e_705 = Caught(_ex704);
InvokeC(GV("console", ref _ic697[45]), "warn", ref _mc702[29], ((V)("reno plus20")), GetC(r_693, "id", ref _ic697[44]), e_705);
}
return res_696;
return default;
}, 2, "", true), ref _ic524[46]);
N_42 = GetC(RD_8, "N", ref _ic524[47]);
{ V _t706 = H_12;
if (_t706.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t706));
{ V _t707 = Get(_t706, "cam");
cam_43 = _t707; } }
{ V _t708 = GetC(RD_8, "H13", ref _ic524[48]);
if (_t708.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t708));
{ V _t709 = Get(_t708, "slab");
slab_44 = _t709; }
{ V _t710 = Get(_t708, "top");
top_45 = _t710; }
{ V _t711 = Get(_t708, "face");
face_46 = _t711; }
{ V _t712 = Get(_t708, "rrP");
rrP_47 = _t712; }
{ V _t713 = Get(_t708, "dP");
dP_48 = _t713; }
{ V _t714 = Get(_t708, "ellP");
ellP_49 = _t714; } }
DEF20_50 = ((V)("<filter id=\"r13b\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter><filter id=\"r13s\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.5\"/></filter><filter id=\"r20g\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.1\"/></filter>"));
RUG_51 = Fn((V _arrowThis724, int _argc715, V w_721, V d_722, V o_723, V _a720, V[] _rest716) => {
return Object_assign(Lit(ref _sh[5], _ln[5], w_721, d_722, ((V)(1D)), ((V)(1D)), Fn((V _arrowThis731, int _argc725, V _a727, V _a728, V _a729, V _a730, V[] _rest726) => {
return Arr();
}, 0, "build", true)), (o_723 is var _t732 && Truthy(_t732) ? _t732 : NewObj(0).V));
}, 3, "", true);
smooth_52 = Fn((V _arrowThis740, int _argc733, V P_739, V _a736, V _a737, V _a738, V[] _rest734) => {
V m_741 = default;
V n_742 = default;
JsStrBuf d_743 = null;
m_741 = Fn((V _arrowThis752, int _argc744, V a_750, V b_751, V _a748, V _a749, V[] _rest745) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)((ToNum(Add(GetI(a_750, 0), GetI(b_751, 0))) / 2D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(GetI(a_750, 1), GetI(b_751, 1))) / 2D))))).End()));
}, 2, "", true);
n_742 = GetLen(P_739);
d_743 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(m_741, V.Undef, GetIdx(P_739, (ToNum(n_742) - 1D)), GetI(P_739, 0))).End());
{
double i_753 = 0;
i_753 = 0D;
while (true) {
if (!(Lt(((V)(i_753)), n_742))) break;
d_743.S("Q").V(Call(f1_16, V.Undef, GetI(GetIdx(P_739, i_753), 0))).S(" ").V(Call(f1_16, V.Undef, GetI(GetIdx(P_739, i_753), 1))).S(" ").V(Call(m_741, V.Undef, GetIdx(P_739, i_753), GetIdx(P_739, ((i_753 + 1D) % ToNum(n_742)))));
i_753++;
}
}
return ((V)(string.Concat(d_743.Str, "Z")));
return default;
}, 1, "", true);
blob_53 = Fn((V _arrowThis767, int _argc755, V R_761, V cx_762, V cz_763, V rx_764, V[] _rest756) => {
double p1_768 = 0;
double p2_769 = 0;
V a_770 = default;
V rz_765 = default;
V k_766 = default;
rz_765 = (_argc755 > 4 ? _rest756[0] : V.Undef);
k_766 = (_argc755 > 5 ? _rest756[1] : V.Undef);
p1_768 = (ToNum(Call(R_761, V.Undef)) * 6D);
p2_769 = (ToNum(Call(R_761, V.Undef)) * 6D);
a_770 = (k_766 is var _t771 && Truthy(_t771) ? _t771 : ((V)(0.2)));
return Call(smooth_52, V.Undef, Call(rep_18, V.Undef, ((V)(22D)), FnTup((V _arrowThis779, int _argc772, V i_778, V _a775, V _a776, V _a777, V[] _rest773) => {
double t_780 = 0;
double r_781 = 0;
t_780 = (((ToNum(i_778) / 22D) * 2D) * PI_11);
r_781 = ((1D + (ToNum(a_770) * FdLibm.Sin(((2D * t_780) + p1_768)))) + ((ToNum(a_770) * 0.5) * FdLibm.Sin(((3D * t_780) + p2_769))));
return new Tup(Add(cx_762, ((V)(((ToNum(rx_764) * r_781) * FdLibm.Cos(t_780))))), Add(cz_763, ((V)(((ToNum(rz_765) * r_781) * FdLibm.Sin(t_780))))));
return default;
}, 1, "", true)));
return default;
}, 6, "", true);
fringe_54 = Fn((V _arrowThis794, int _argc782, V R_788, V W_789, V Dd_790, V col_791, V[] _rest783) => {
MC[] _mc809 = _mc;
JsStrBuf s_795 = null;
V n_792 = default;
V L_793 = default;
n_792 = (_argc782 > 4 ? _rest783[0] : V.Undef);
L_793 = (_argc782 > 5 ? _rest783[1] : V.Undef);
s_795 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc809[30], Fn((V _arrowThis803, int _argc796, V sx_802, V _a799, V _a800, V _a801, V[] _rest797) => {
{
V z_804 = default;
z_804 = ((V)((((-ToNum(Dd_790)) / 2D) + 2D)));
while (true) {
if (!(LeN(z_804, ((ToNum(Dd_790) / 2D) - 2D)))) break;
double l_806 = 0;
double x0_807 = 0;
double w_808 = 0;
l_806 = (ToNum(L_793) * (0.8 + (ToNum(Call(R_788, V.Undef)) * 0.4)));
x0_807 = ((ToNum(sx_802) * ToNum(W_789)) / 2D);
w_808 = ((ToNum(Call(R_788, V.Undef)) - 0.5) * 1.6);
s_795.S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(x0_807)))).S(" ").V(Call(f1_16, V.Undef, z_804)).S("q").V(Call(f1_16, V.Undef, ((V)(((ToNum(sx_802) * l_806) * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(w_808)))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(sx_802) * l_806))))).S(" ").V(Call(f1_16, V.Undef, ((V)((w_808 * 0.4))))).S("\" stroke=\"").V(Call(shade_10, V.Undef, col_791, ((V)(0.72)))).S("\" stroke-width=\"0.75\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)(x0_807)))).S(" ").V(Call(f1_16, V.Undef, z_804)).S("q").V(Call(f1_16, V.Undef, ((V)(((ToNum(sx_802) * l_806) * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(w_808)))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(sx_802) * l_806))))).S(" ").V(Call(f1_16, V.Undef, ((V)((w_808 * 0.4))))).S("\" stroke=\"").V(col_791).S("\" stroke-width=\"0.45\" fill=\"none\" stroke-linecap=\"round\"/>");
z_804 = Add(z_804, n_792);
}
}
return default;
}, 1, "", true));
return ((V)(s_795.Str));
return default;
}, 6, "", true);
SetC(N_42, "mat20", Fn((V _arrowThis817, int _argc810, V S_816, V _a813, V _a814, V _a815, V[] _rest811) => {
IC[] _ic906 = _ic;
double W_818 = 0;
double Dd_819 = 0;
double T_820 = 0;
double c_821 = 0;
V P_822 = default;
V D_823 = default;
W_818 = 118D;
Dd_819 = 70D;
T_820 = 0.8;
c_821 = 13D;
P_822 = Arr(Arr(((V)(((-W_818) / 2D))), ((V)(((-Dd_819) / 2D)))), Arr(((V)((W_818 / 2D))), ((V)(((-Dd_819) / 2D)))), Arr(((V)((W_818 / 2D))), ((V)(((Dd_819 / 2D) - c_821)))), Arr(((V)(((W_818 / 2D) - c_821))), ((V)((Dd_819 / 2D)))), Arr(((V)(((-W_818) / 2D))), ((V)((Dd_819 / 2D)))));
D_823 = Call(RUG_51, V.Undef, ((V)(124D)), ((V)(76D)));
SetC(D_823, "fx", Fn((V _arrowThis831, int _argc824, V ctx_830, V _a827, V _a828, V _a829, V[] _rest825) => {
MC[] _mc845 = _mc;
V C_832 = default;
V R_833 = default;
V id_834 = default;
JsStrBuf art_835 = null;
JsStrBuf rb_836 = null;
JsStrBuf rd_837 = null;
V tx_838 = default;
V a_839 = default;
V b_840 = default;
V f_841 = default;
V fl_842 = default;
JsStrBuf flap_843 = null;
V s_844 = default;
C_832 = Call(cam_43, V.Undef, ctx_830);
R_833 = Call(rng_13, V.Undef, ((V)("mat20")));
id_834 = InvokeC(C_832, "u", ref _mc845[31], ((V)("wm")));
art_835 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"").N(((-W_818) / 2D)).S("\" y=\"").N(((-Dd_819) / 2D)).S("\" width=\"").N(W_818).S("\" height=\"").N(Dd_819).S("\" fill=\"#2d2b29\"/><rect x=\"").N((((-W_818) / 2D) + 3.4)).S("\" y=\"").N((((-Dd_819) / 2D) + 3.4)).S("\" width=\"").N((W_818 - 6.8)).S("\" height=\"").N((Dd_819 - 6.8)).S("\" rx=\"1.4\" fill=\"#b98b55\"/>").End());
rb_836 = JsStrBuf.Local("");
rd_837 = JsStrBuf.Local("");
{
double z_846 = 0;
z_846 = (((-Dd_819) / 2D) + 4D);
while (true) {
if (!((z_846 < ((Dd_819 / 2D) - 3.4)))) break;
rb_836.S("M").N((((-W_818) / 2D) + 3.4)).S(" ").V(Call(f1_16, V.Undef, ((V)(z_846)))).S("H").N(((W_818 / 2D) - 3.4));
rd_837.S("M").N((((-W_818) / 2D) + 3.4)).S(" ").V(Call(f1_16, V.Undef, ((V)((z_846 + 0.55))))).S("H").N(((W_818 / 2D) - 3.4));
z_846 = (z_846 + 1.25);
}
}
art_835.S("<path d=\"").S(rb_836.Str).S("\" stroke=\"#8e6538\" stroke-width=\"0.42\"/><path d=\"").S(rd_837.Str).S("\" stroke=\"#d8ad74\" stroke-width=\"0.28\" opacity=\"0.7\"/>");
art_835.S("<g filter=\"url(#r13b)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis855, int _argc848, V i_854, V _a851, V _a852, V _a853, V[] _rest849) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((((ToNum(Call(R_833, V.Undef)) - 0.5) * W_818) * 0.8))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((((ToNum(Call(R_833, V.Undef)) - 0.5) * Dd_819) * 0.7))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((6D + (ToNum(Call(R_833, V.Undef)) * 8D)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_833, V.Undef)) * 5D)))))).S("\" fill=\"").S((NumTruthy((ToNum(i_854) % 2D)) ? "#d2a46a" : "#8a5f34")).S("\" opacity=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _mc845[32], ((V)("")))).S("</g>");
tx_838 = Fn((V _arrowThis863, int _argc856, V st_862, V _a859, V _a860, V _a861, V[] _rest857) => {
return ((V)(JsStrBuf.Begin().S("<text x=\"0\" y=\"6\" text-anchor=\"middle\" font-family=\"'Arial Black',Arial,sans-serif\" font-weight=\"900\" font-size=\"15\" letter-spacing=\"1.2\" textLength=\"84\" lengthAdjust=\"spacingAndGlyphs\" ").V(st_862).S(">WELCOME</text>").End()));
}, 1, "", true);
art_835.S("<defs><mask id=\"").V(id_834).S("m\"><rect x=\"-60\" y=\"-40\" width=\"120\" height=\"80\" fill=\"#ffffff\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(140D)), Fn((V _arrowThis870, int _argc864, V _a866, V _a867, V _a868, V _a869, V[] _rest865) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_833, V.Undef)) - 0.5) * 90D))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_833, V.Undef)) - 0.5) * 22D))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.25 + (ToNum(Call(R_833, V.Undef)) * 0.7)))))).S("\" fill=\"#000000\"/>").End()));
}, 0, "", true)), "join", ref _mc845[33], ((V)("")))).S("<ellipse cx=\"-12\" cy=\"2\" rx=\"13\" ry=\"7\" fill=\"#000000\" opacity=\"0.7\" filter=\"url(#r13b)\"/></mask></defs>");
art_835.S("<g mask=\"url(#").V(id_834).S("m)\">").V(Call(tx_838, V.Undef, ((V)("fill=\"#3d2410\" opacity=\"0.88\"")))).S("</g>");
InvokeC(Arr(Arr(((V)((-46D))), ((V)((-20D)))), Arr(((V)(46D)), ((V)(20D)))), "forEach", ref _mc845[34], Fn((V _arrowThis883, int _argc871, V _a873, V i_877, V _a875, V _a876, V[] _rest872) => {
V x_880 = default;
V z_882 = default;
{ V _t878 = ListOf(_a873);
{ V _t879 = GetIdx(_t878, 0D);
x_880 = _t879; }
{ V _t881 = GetIdx(_t878, 1D);
z_882 = _t881; }
}
return ((V)(art_835.S("<g transform=\"translate(").V(x_880).S(" ").V(z_882).S(") rotate(").N((Truthy(i_877) ? 160D : (-20D))).S(")\" fill=\"#3d2410\" opacity=\"0.55\"><ellipse cx=\"0\" cy=\"2\" rx=\"3\" ry=\"2.4\"/><circle cx=\"-3\" cy=\"-1.6\" r=\"1\"/><circle cx=\"-1\" cy=\"-3\" r=\"1\"/><circle cx=\"1.4\" cy=\"-3\" r=\"1\"/><circle cx=\"3.2\" cy=\"-1.4\" r=\"1\"/></g>").Str));
}, 2, "", true));
art_835.S("<ellipse cx=\"-14\" cy=\"3\" rx=\"15\" ry=\"9\" fill=\"#d8b27e\" opacity=\"0.5\" filter=\"url(#r13b)\"/>");
art_835.V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis890, int _argc884, V _a886, V _a887, V _a888, V _a889, V[] _rest885) => {
double x_891 = 0;
double z_892 = 0;
x_891 = ((ToNum(Call(R_833, V.Undef)) - 0.5) * (W_818 - 12D));
z_892 = ((ToNum(Call(R_833, V.Undef)) - 0.5) * (Dd_819 - 12D));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_891)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(z_892)))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_833, V.Undef)) * 0.45)))))).S("\" fill=\"").S((LtN(Call(R_833, V.Undef), 0.5) ? "#e8c890" : "#5a3a1e")).S("\"/>").End()));
return default;
}, 0, "", true)), "join", ref _mc845[35], ((V)(""))));
art_835.V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis899, int _argc893, V _a895, V _a896, V _a897, V _a898, V[] _rest894) => {
double x_900 = 0;
double z_901 = 0;
x_900 = ((ToNum(Call(R_833, V.Undef)) - 0.5) * (W_818 - 16D));
z_901 = ((ToNum(Call(R_833, V.Undef)) - 0.5) * (Dd_819 - 16D));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(x_900)))).S(" ").V(Call(f1_16, V.Undef, ((V)(z_901)))).S("q3 -2 6 0.4\" stroke=\"#f4efe6\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.8\"/>").End()));
return default;
}, 0, "", true)), "join", ref _mc845[36], ((V)(""))));
a_839 = Arr(((V)((W_818 / 2D))), ((V)(((Dd_819 / 2D) - c_821))));
b_840 = Arr(((V)(((W_818 / 2D) - c_821))), ((V)((Dd_819 / 2D))));
f_841 = Arr(((V)(((W_818 / 2D) - c_821))), ((V)(((Dd_819 / 2D) - c_821))));
fl_842 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(a_839, "join", ref _mc845[37], ((V)(" ")))).S("L").V(InvokeC(f_841, "join", ref _mc845[38], ((V)(" ")))).S("L").V(InvokeC(b_840, "join", ref _mc845[39], ((V)(" ")))).S("Z").End()));
flap_843 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(fl_842).S("\" fill=\"#000000\" opacity=\"0.35\" transform=\"translate(-1.2 -0.6)\" filter=\"url(#r13s)\"/><path d=\"").V(fl_842).S("\" fill=\"#2a2827\"/>").End());
{
double i_902 = 0;
i_902 = 1D;
while (true) {
if (!((i_902 < 6D))) break;
{
double k_904 = 0;
k_904 = 1D;
while (true) {
if (!((k_904 < (6D - i_902)))) break;
flap_843.S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)((((W_818 / 2D) - c_821) + ((k_904 * c_821) / 6D)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((((Dd_819 / 2D) - c_821) + ((i_902 * c_821) / 6D)))))).S("\" r=\"0.45\" fill=\"#474442\"/>");
k_904++;
}
}
i_902++;
}
}
flap_843.S("<path d=\"M").V(InvokeC(a_839, "join", ref _mc845[40], ((V)(" ")))).S("L").V(InvokeC(b_840, "join", ref _mc845[41], ((V)(" ")))).S("\" stroke=\"#5a5552\" stroke-width=\"0.7\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(a_839, 0)) - 1.2))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(a_839, 1)) - 0.4))))).S("L").V(Call(f1_16, V.Undef, Add(GetI(f_841, 0), ((V)(0.6))))).S(" ").V(Call(f1_16, V.Undef, Add(GetI(f_841, 1), ((V)(0.6))))).S("\" stroke=\"#5a5552\" stroke-width=\"0.4\"/>");
s_844 = Add(Call(slab_44, V.Undef, C_832, P_822, ((V)(T_820)), ((V)("#2a2827"))), Call(top_45, V.Undef, C_832, ((V)(T_820)), ((V)(JsStrBuf.Begin().V(Call(face_46, V.Undef, id_834, P_822, ((V)(art_835.Str)), ((V)(0.25)))).S(flap_843.Str).End()))));
return Lit(ref _sh[6], _ln[6], DEF20_50, s_844, InvokeC(C_832, "bb", ref _mc845[42], ((V)(4D))));
return default;
}, 1, "", true), ref _ic906[49]);
return D_823;
return default;
}, 1, "", true), ref _ic524[50]);
SetC(N_42, "jute20", Fn((V _arrowThis914, int _argc907, V S_913, V _a910, V _a911, V _a912, V[] _rest908) => {
IC[] _ic1061 = _ic;
double A_915 = 0;
double B_916 = 0;
double T_917 = 0;
V P_918 = default;
V D_919 = default;
A_915 = 94D;
B_916 = 64D;
T_917 = 2.4;
P_918 = Call(ellP_49, V.Undef, ((V)(A_915)), ((V)(B_916)), ((V)(72D)));
D_919 = Call(RUG_51, V.Undef, ((V)(204D)), ((V)(140D)), Lit(ref _sh[7], _ln[7], ((V)(1D))));
SetC(D_919, "fx", Fn((V _arrowThis927, int _argc920, V ctx_926, V _a923, V _a924, V _a925, V[] _rest921) => {
MC[] _mc943 = _mc;
V C_928 = default;
V id_929 = default;
V JT_930 = default;
V BK_931 = default;
V CR_932 = default;
double RW_933 = 0;
V PAT_934 = default;
V rr_935 = default;
JsStrBuf art_936 = null;
double k_937 = 0;
V star_938 = default;
V pom_939 = default;
V c0_940 = default;
V pm_941 = default;
V s_942 = default;
C_928 = Call(cam_43, V.Undef, ctx_926);
id_929 = InvokeC(C_928, "u", ref _mc943[43], ((V)("jt")));
JT_930 = ((V)("#c9a46a"));
BK_931 = ((V)("#2f2720"));
CR_932 = ((V)("#f1e6cc"));
RW_933 = 4.2;
PAT_934 = Arr(JT_930, JT_930, BK_931, BK_931, BK_931, JT_930, CR_932, JT_930, JT_930, BK_931, JT_930, JT_930, CR_932, CR_932, JT_930, BK_931, JT_930, JT_930, CR_932, JT_930);
rr_935 = FnTup((V _arrowThis951, int _argc944, V k_950, V _a947, V _a948, V _a949, V[] _rest945) => {
return new Tup(((V)((((A_915 - (RW_933 / 2D)) - 0.4) - (ToNum(k_950) * RW_933)))), ((V)((((B_916 - (RW_933 / 2D)) - 0.4) - (ToNum(k_950) * RW_933)))));
}, 1, "", true);
art_936 = JsStrBuf.Local(string.Concat("<ellipse rx=\"", NumStr(A_915), "\" ry=\"", NumStr(B_916), "\" fill=\"#5a4428\"/>"));
k_937 = 0D;
{
while (true) {
V rx_953 = default;
V ry_954 = default;
V c_955 = default;
V E_956 = default;
{ Tup _t957 = CallT(rr_935, V.Undef, ((V)(k_937))).Listed();
rx_953 = _t957.Get(0);
ry_954 = _t957.Get(1);
}
if (LtN(ry_954, 12D)) {
break;
}
c_955 = GetIdx(PAT_934, (k_937 % ToNum(GetLen(PAT_934))));
E_956 = Fn((V _arrowThis967, int _argc958, V dx_964, V w_965, V ex_966, V _a963, V[] _rest959) => {
return ((V)(string.Concat("<ellipse rx=\"", ToStr(Call(f1_16, V.Undef, Add(rx_953, dx_964))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, Add(ry_954, dx_964))), "\" fill=\"none\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, w_965)), "\" ", ToStr(ex_966), "/>")));
}, 3, "", true);
art_936.V(Add(Add(Add(Add(Call(E_956, V.Undef, ((V)(0.5)), ((V)(RW_933)), ((V)("stroke=\"#000000\" stroke-opacity=\"0.35\""))), Call(E_956, V.Undef, ((V)(0D)), ((V)((RW_933 - 0.5))), ((V)(string.Concat("stroke=\"", ToStr(c_955), "\""))))), Call(E_956, V.Undef, ((V)((RW_933 * 0.22))), ((V)((RW_933 * 0.42))), ((V)(string.Concat("stroke=\"", ToStr(Call(shade_10, V.Undef, c_955, ((V)(0.66)))), "\" stroke-dasharray=\"1.1 1.3\" stroke-dashoffset=\"", ToStr(Call(f1_16, V.Undef, ((V)((k_937 * 0.7))))), "\" opacity=\"0.75\""))))), Call(E_956, V.Undef, ((V)(((-RW_933) * 0.22))), ((V)((RW_933 * 0.42))), ((V)(string.Concat("stroke=\"", ToStr(Call(shade_10, V.Undef, c_955, ((V)(0.66)))), "\" stroke-dasharray=\"1.1 1.3\" stroke-dashoffset=\"", ToStr(Call(f1_16, V.Undef, ((V)(((k_937 * 0.7) + 1.2))))), "\" opacity=\"0.75\""))))), Call(E_956, V.Undef, ((V)(((-RW_933) * 0.3))), ((V)(0.5)), ((V)(string.Concat("stroke=\"", ToStr((SEq(c_955, BK_931) ? ((V)("#6a5a4a")) : Call(shade_10, V.Undef, c_955, ((V)(1.3))))), "\" stroke-dasharray=\"1.4 1\" opacity=\"0.85\""))))));
k_937++;
}
}
{
V rx_968 = default;
V ry_969 = default;
{ Tup _t970 = CallT(rr_935, V.Undef, ((V)(k_937))).Listed();
rx_968 = _t970.Get(0);
ry_969 = _t970.Get(1);
}
art_936.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_16, V.Undef, Add(rx_968, ((V)((RW_933 / 2D)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, Add(ry_969, ((V)((RW_933 / 2D)))))), "\" fill=\"", ToStr(JT_930), "\"/><ellipse rx=\"", ToStr(Call(f1_16, V.Undef, Add(rx_968, ((V)((RW_933 / 2D)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, Add(ry_969, ((V)((RW_933 / 2D)))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, JT_930, ((V)(0.66)))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(ry_969) * 2D))))), "\" stroke-dasharray=\"1.1 1.3\" opacity=\"0.35\"/>"));
}
star_938 = Fn((V _arrowThis979, int _argc971, V r_977, V col_978, V _a975, V _a976, V[] _rest972) => {
MC[] _mc990 = _mc;
return ((V)(string.Concat("<path d=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis987, int _argc980, V i_986, V _a983, V _a984, V _a985, V[] _rest981) => {
double a_988 = 0;
V q_989 = default;
a_988 = ((ToNum(i_986) * PI_11) / 8D);
q_989 = (NumTruthy((ToNum(i_986) % 2D)) ? ((V)((ToNum(r_977) * 0.45))) : r_977);
return ((V)(JsStrBuf.Begin().S((Truthy(i_986) ? "L" : "M")).V(Call(f1_16, V.Undef, ((V)((ToNum(q_989) * FdLibm.Cos(a_988)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((ToNum(q_989) * FdLibm.Sin(a_988)) * 0.72))))).End()));
return default;
}, 1, "", true)), "join", ref _mc990[44], ((V)("")))), "Z\" fill=\"", ToStr(col_978), "\"/>")));
}, 2, "", true);
art_936.V(Add(Add(Call(star_938, V.Undef, ((V)(15D)), BK_931), Call(star_938, V.Undef, ((V)(10.5)), CR_932)), Call(star_938, V.Undef, ((V)(5D)), ((V)("#b5482f"))))).S(string.Concat("<circle r=\"1.4\" fill=\"", ToStr(BK_931), "\"/>"));
{
Tup o_991 = default;
Tup i_992 = default;
V ro_993 = default;
V ri_994 = default;
double n_995 = 0;
V d_996 = default;
o_991 = CallT(rr_935, V.Undef, ((V)(2D)));
i_992 = CallT(rr_935, V.Undef, ((V)(4D)));
ro_993 = Arr(((V)((ToNum(Add(o_991.Get(0), ((V)((RW_933 / 2D))))) - 0.8))), ((V)((ToNum(Add(o_991.Get(1), ((V)((RW_933 / 2D))))) - 0.8))));
ri_994 = Arr(((V)(((ToNum(i_992.Get(0)) - (RW_933 / 2D)) + 0.8))), ((V)(((ToNum(i_992.Get(1)) - (RW_933 / 2D)) + 0.8))));
n_995 = 64D;
d_996 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)((n_995 + 1D))), Fn((V _arrowThis1004, int _argc997, V q_1003, V _a1000, V _a1001, V _a1002, V[] _rest998) => {
double t_1005 = 0;
V z_1006 = default;
t_1005 = (((ToNum(q_1003) / n_995) * 2D) * PI_11);
z_1006 = (NumTruthy((ToNum(q_1003) % 2D)) ? ri_994 : ro_993);
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(z_1006, 0)) * FdLibm.Cos(t_1005)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetI(z_1006, 1)) * FdLibm.Sin(t_1005)))))).End()));
return default;
}, 1, "", true)), "join", ref _mc943[45], ((V)("L")))).End()));
art_936.S(string.Concat("<path d=\"", ToStr(d_996), "\" fill=\"none\" stroke=\"", ToStr(CR_932), "\" stroke-width=\"1.5\"/><path d=\"", ToStr(d_996), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0.5\" transform=\"translate(-0.2 -0.3)\"/>"));
}
{
Tup q_1007 = default;
q_1007 = CallT(rr_935, V.Undef, ((V)(12.5)));
art_936.V(InvokeC(Call(rep_18, V.Undef, ((V)(52D)), Fn((V _arrowThis1015, int _argc1008, V i_1014, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
double t_1016 = 0;
t_1016 = (((ToNum(i_1014) / 52D) * 2D) * PI_11);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(q_1007.Get(0)) * FdLibm.Cos(t_1016)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(q_1007.Get(1)) * FdLibm.Sin(t_1016)))))), "\" r=\"0.75\" fill=\"", ToStr(BK_931), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc943[46], ((V)(""))));
}
pom_939 = Arr();
{
double i_1017 = 0;
i_1017 = 0D;
while (true) {
if (!((i_1017 < 28D))) break;
double t_1019 = 0;
V q_1020 = default;
t_1019 = (((i_1017 / 28D) * 2D) * PI_11);
q_1020 = Arr(((V)(((A_915 * 1.035) * FdLibm.Cos(t_1019)))), ((V)(2.2)), ((V)(((B_916 * 1.05) * FdLibm.Sin(t_1019)))));
PushC(pom_939, ref _mc943[48], Arr(GetI(InvokeC(C_928, "P", ref _mc943[47], q_1020), 1), (NumTruthy((i_1017 % 2D)) ? CR_932 : BK_931), q_1020, ((V)(i_1017))));
i_1017++;
}
}
InvokeC(pom_939, "sort", ref _mc943[49], Fn((V _arrowThis1029, int _argc1021, V p_1027, V q_1028, V _a1025, V _a1026, V[] _rest1022) => {
return ((V)((ToNum(GetI(p_1027, 0)) - ToNum(GetI(q_1028, 0)))));
}, 2, "", true));
c0_940 = GetI(InvokeC(C_928, "P", ref _mc943[50], Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))), 1);
pm_941 = Fn((V _arrowThis1043, int _argc1030, V _a1032, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
MC[] _mc1044 = _mc;
V col_1038 = default;
V q_1040 = default;
V i_1042 = default;
{ V _t1036 = ListOf(_a1032);
{ V _t1037 = GetIdx(_t1036, 1D);
col_1038 = _t1037; }
{ V _t1039 = GetIdx(_t1036, 2D);
q_1040 = _t1039; }
{ V _t1041 = GetIdx(_t1036, 3D);
i_1042 = _t1041; }
}
return ((V)(string.Concat("<g>", ToStr(Invoke(H_12, "at", ((V)("translate")), ((V)("0 0;0 -0.7;0 0")), ((V)((1.5 + ((ToNum(i_1042) % 3D) * 0.3)))), ((V)(((-ToNum(i_1042)) * 0.23))), Call(SPL_15, V.Undef, ((V)(2D))))), ToStr(InvokeC(H_12, "sph", ref _mc1044[51], C_928, q_1040, ((V)(2.5)), col_1038)), "</g>")));
}, 1, "", true);
s_942 = Add(Add(Add(InvokeC(InvokeC(InvokeC(pom_939, "filter", ref _mc943[52], Fn((V _arrowThis1052, int _argc1045, V p_1051, V _a1048, V _a1049, V _a1050, V[] _rest1046) => {
return (Lt(GetI(p_1051, 0), c0_940) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc943[53], pm_941), "join", ref _mc943[54], ((V)(""))), Call(slab_44, V.Undef, C_928, P_918, ((V)(T_917)), ((V)("#6e5432")))), Call(top_45, V.Undef, C_928, ((V)(T_917)), Call(face_46, V.Undef, id_929, P_918, ((V)(art_936.Str)), ((V)(0.2))))), InvokeC(InvokeC(InvokeC(pom_939, "filter", ref _mc943[55], Fn((V _arrowThis1060, int _argc1053, V p_1059, V _a1056, V _a1057, V _a1058, V[] _rest1054) => {
return (Ge(GetI(p_1059, 0), c0_940) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc943[56], pm_941), "join", ref _mc943[57], ((V)(""))));
return Lit(ref _sh[8], _ln[8], DEF20_50, s_942, InvokeC(C_928, "bb", ref _mc943[58], ((V)(6D))));
return default;
}, 1, "", true), ref _ic1061[51]);
return D_919;
return default;
}, 1, "", true), ref _ic524[52]);
SetC(N_42, "pers20", Fn((V _arrowThis1069, int _argc1062, V S_1068, V _a1065, V _a1066, V _a1067, V[] _rest1063) => {
IC[] _ic1353 = _ic;
double W_1070 = 0;
double Dd_1071 = 0;
double T_1072 = 0;
V P_1073 = default;
V D_1074 = default;
W_1070 = 196D;
Dd_1071 = 128D;
T_1072 = 1.4;
P_1073 = Call(rrP_47, V.Undef, ((V)(W_1070)), ((V)(Dd_1071)), ((V)(1D)));
D_1074 = Call(RUG_51, V.Undef, ((V)(212D)), ((V)(132D)));
SetC(D_1074, "fx", Fn((V _arrowThis1082, int _argc1075, V ctx_1081, V _a1078, V _a1079, V _a1080, V[] _rest1076) => {
MC[] _mc1105 = _mc;
V C_1083 = default;
V R_1084 = default;
V id_1085 = default;
V FLD_1086 = default;
V NV_1087 = default;
V IV_1088 = default;
V GD_1089 = default;
V TL_1090 = default;
V RS_1091 = default;
double FI_1092 = 0;
V rect_1093 = default;
V along_1094 = default;
V defs_1095 = default;
V art_1096 = default;
JsStrBuf gold_1097 = null;
JsStrBuf lat_1098 = null;
JsStrBuf fl_1099 = null;
V lobe_1100 = default;
V med_1101 = default;
V shine_1102 = default;
JsStrBuf tas_1103 = null;
V s_1104 = default;
C_1083 = Call(cam_43, V.Undef, ctx_1081);
R_1084 = Call(rng_13, V.Undef, ((V)("pers20")));
id_1085 = InvokeC(C_1083, "u", ref _mc1105[59], ((V)("ps")));
FLD_1086 = ((V)("#a01f36"));
NV_1087 = ((V)("#1d2848"));
IV_1088 = ((V)("#f1e0bd"));
GD_1089 = ((V)("GOLDX"));
TL_1090 = ((V)("#2d7a76"));
RS_1091 = ((V)("#e47b8f"));
FI_1092 = 18.4;
rect_1093 = Fn((V _arrowThis1114, int _argc1106, V i_1112, V col_1113, V _a1110, V _a1111, V[] _rest1107) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(((-W_1070) / 2D))), i_1112))), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(((-Dd_1071) / 2D))), i_1112))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_1070 - (2D * ToNum(i_1112))))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((Dd_1071 - (2D * ToNum(i_1112))))))), "\" fill=\"", ToStr(col_1113), "\"/>")));
}, 2, "", true);
along_1094 = Fn((V _arrowThis1124, int _argc1115, V inset_1121, V step_1122, V fn_1123, V _a1120, V[] _rest1116) => {
MC[] _mc1144 = _mc;
V L_1125 = default;
JsStrBuf o_1126 = null;
L_1125 = Arr(Arr(Add(((V)(((-W_1070) / 2D))), inset_1121), Add(((V)(((-Dd_1071) / 2D))), inset_1121)), Arr(((V)(((W_1070 / 2D) - ToNum(inset_1121)))), Add(((V)(((-Dd_1071) / 2D))), inset_1121)), Arr(((V)(((W_1070 / 2D) - ToNum(inset_1121)))), ((V)(((Dd_1071 / 2D) - ToNum(inset_1121))))), Arr(Add(((V)(((-W_1070) / 2D))), inset_1121), ((V)(((Dd_1071 / 2D) - ToNum(inset_1121))))));
o_1126 = new JsStrBuf("");
InvokeC(L_1125, "forEach", ref _mc1144[60], Fn((V _arrowThis1135, int _argc1127, V a_1133, V i_1134, V _a1131, V _a1132, V[] _rest1128) => {
V b_1136 = default;
double len_1137 = 0;
double n_1138 = 0;
double ux_1139 = 0;
double uz_1140 = 0;
double sl_1141 = 0;
b_1136 = GetIdx(L_1125, (ToNum(Add(i_1134, ((V)(1D)))) % 4D));
len_1137 = Hypot((ToNum(GetI(b_1136, 0)) - ToNum(GetI(a_1133, 0))), (ToNum(GetI(b_1136, 1)) - ToNum(GetI(a_1133, 1))));
n_1138 = Round((len_1137 / ToNum(step_1122)));
ux_1139 = ((ToNum(GetI(b_1136, 0)) - ToNum(GetI(a_1133, 0))) / len_1137);
uz_1140 = ((ToNum(GetI(b_1136, 1)) - ToNum(GetI(a_1133, 1))) / len_1137);
sl_1141 = (len_1137 / n_1138);
{
double k_1142 = 0;
k_1142 = 0D;
while (true) {
if (!((k_1142 < n_1138))) break;
o_1126.V(Call(fn_1123, V.Undef, Add(GetI(a_1133, 0), ((V)(((ux_1139 * (k_1142 + 0.5)) * sl_1141)))), Add(GetI(a_1133, 1), ((V)(((uz_1140 * (k_1142 + 0.5)) * sl_1141)))), ((V)(ux_1139)), ((V)(uz_1140)), ((V)(k_1142)), ((V)(sl_1141))));
k_1142++;
}
}
return default;
}, 2, "", true));
return ((V)(o_1126.Str));
return default;
}, 3, "", true);
defs_1095 = ((V)(string.Concat(string.Concat("<defs><linearGradient id=\"", ToStr(id_1085), "s\" gradientUnits=\"userSpaceOnUse\" x1=\"-50\" y1=\"-40\" x2=\"-10\" y2=\"40\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff4c8\" stop-opacity=\"1\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-140 0;-140 0;260 0\" keyTimes=\"0;0.3;1\" dur=\"6s\" repeatCount=\"indefinite\"/></linearGradient>"), string.Concat("<linearGradient id=\"", ToStr(id_1085), "v\" gradientUnits=\"userSpaceOnUse\" x1=\"-100\" y1=\"0\" x2=\"100\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffd8e0\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-160 0;160 0;-160 0\" dur=\"14s\" repeatCount=\"indefinite\"/></linearGradient>"), string.Concat("<clipPath id=\"", ToStr(id_1085), "f\"><rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((((-W_1070) / 2D) + FI_1092))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)((((-Dd_1071) / 2D) + FI_1092))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_1070 - (2D * FI_1092)))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((Dd_1071 - (2D * FI_1092)))))), "\"/></clipPath><pattern id=\"", ToStr(id_1085), "k\" width=\"1.2\" height=\"1.2\" patternUnits=\"userSpaceOnUse\"><rect width=\"0.6\" height=\"1\" fill=\"#000000\" opacity=\"0.07\"/></pattern></defs>"))));
art_1096 = Add(Add(Add(Add(Add(Call(rect_1093, V.Undef, ((V)(0D)), NV_1087), Call(rect_1093, V.Undef, ((V)(2D)), IV_1088)), Call(rect_1093, V.Undef, ((V)(5.2)), NV_1087)), Call(rect_1093, V.Undef, ((V)(15.6)), IV_1088)), Call(rect_1093, V.Undef, ((V)(17.4)), NV_1087)), Call(rect_1093, V.Undef, ((V)(FI_1092)), FLD_1086));
gold_1097 = new JsStrBuf("");
art_1096 = ((V)(JsStrBuf.Begin().V(art_1096).S(string.Concat("<path d=\"", ToStr(Call(along_1094, V.Undef, ((V)(2D)), ((V)(4D)), Fn((V _arrowThis1157, int _argc1145, V x_1151, V z_1152, V ux_1153, V uz_1154, V[] _rest1146) => {
V k_1155 = default;
V s_1156 = default;
k_1155 = (_argc1145 > 4 ? _rest1146[0] : V.Undef);
s_1156 = (_argc1145 > 5 ? _rest1146[1] : V.Undef);
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1151) - ((ToNum(ux_1153) * ToNum(s_1156)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(z_1152) - ((ToNum(uz_1154) * ToNum(s_1156)) / 2D)))))), "L", ToStr(Call(f1_16, V.Undef, Add(x_1151, ((V)(((ToNum(ux_1153) * ToNum(s_1156)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, Add(z_1152, ((V)(((ToNum(uz_1154) * ToNum(s_1156)) / 2D)))))), "L", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1151) - (ToNum(uz_1154) * 3.2)))))), " ", ToStr(Call(f1_16, V.Undef, Add(z_1152, ((V)((ToNum(ux_1153) * 3.2)))))), "Z")));
}, 6, "", true))), "\" fill=\"", ToStr(FLD_1086), "\"/>")).End()));
art_1096 = ((V)(JsStrBuf.Begin().V(art_1096).S(string.Concat("<path d=\"", ToStr(Call(along_1094, V.Undef, ((V)(10.4)), ((V)(5.5)), Fn((V _arrowThis1170, int _argc1158, V x_1164, V z_1165, V ux_1166, V uz_1167, V[] _rest1159) => {
double sg_1171 = 0;
V k_1168 = default;
V s_1169 = default;
k_1168 = (_argc1158 > 4 ? _rest1159[0] : V.Undef);
s_1169 = (_argc1158 > 5 ? _rest1159[1] : V.Undef);
sg_1171 = (NumTruthy((ToNum(k_1168) % 2D)) ? 1D : (-1D));
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1164) - ((ToNum(ux_1166) * ToNum(s_1169)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(z_1165) - ((ToNum(uz_1167) * ToNum(s_1169)) / 2D)))))), "Q", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1164) - ((ToNum(uz_1167) * 3D) * sg_1171)))))), " ", ToStr(Call(f1_16, V.Undef, Add(z_1165, ((V)(((ToNum(ux_1166) * 3D) * sg_1171)))))), " ", ToStr(Call(f1_16, V.Undef, Add(x_1164, ((V)(((ToNum(ux_1166) * ToNum(s_1169)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, Add(z_1165, ((V)(((ToNum(uz_1167) * ToNum(s_1169)) / 2D)))))))));
return default;
}, 6, "", true))), "\" stroke=\"", ToStr(TL_1090), "\" stroke-width=\"0.9\" fill=\"none\"/>")).End()));
art_1096 = Add(art_1096, Call(along_1094, V.Undef, ((V)(10.4)), ((V)(11D)), Fn((V _arrowThis1180, int _argc1172, V x_1178, V z_1179, V _a1176, V _a1177, V[] _rest1173) => {
MC[] _mc1189 = _mc;
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_16, V.Undef, x_1178)), " ", ToStr(Call(f1_16, V.Undef, z_1179)), ")\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis1188, int _argc1181, V q_1187, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
return ((V)(string.Concat("<ellipse cy=\"-2.2\" rx=\"1.1\" ry=\"2.2\" fill=\"", ToStr((NumTruthy((ToNum(q_1187) % 2D)) ? RS_1091 : ((V)("#c9465e")))), "\" transform=\"rotate(", NumStr((ToNum(q_1187) * 45D)), ")\"/>")));
}, 1, "", true)), "join", ref _mc1189[61], ((V)("")))), "<circle r=\"1.4\" fill=\"", ToStr(IV_1088), "\"/></g>")));
}, 2, "", true)));
gold_1097.V(Add(Call(along_1094, V.Undef, ((V)(10.4)), ((V)(11D)), Fn((V _arrowThis1198, int _argc1190, V x_1196, V z_1197, V _a1194, V _a1195, V[] _rest1191) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_1196)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, z_1197)), "\" r=\"0.8\" fill=\"", ToStr(GD_1089), "\"/>")));
}, 2, "", true)), Call(along_1094, V.Undef, ((V)(10.4)), ((V)(11D)), Fn((V _arrowThis1211, int _argc1199, V x_1205, V z_1206, V ux_1207, V uz_1208, V[] _rest1200) => {
V k_1209 = default;
V s_1210 = default;
k_1209 = (_argc1199 > 4 ? _rest1200[0] : V.Undef);
s_1210 = (_argc1199 > 5 ? _rest1200[1] : V.Undef);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, Add(x_1205, ((V)(((ToNum(ux_1207) * ToNum(s_1210)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Add(z_1206, ((V)(((ToNum(uz_1208) * ToNum(s_1210)) / 2D))))) - 1.6))))), "l1.3 1.6l-1.3 1.6l-1.3 -1.6Z\" fill=\"", ToStr(GD_1089), "\"/>")));
}, 6, "", true))));
art_1096 = ((V)(JsStrBuf.Begin().V(art_1096).S(string.Concat("<path d=\"", ToStr(Call(along_1094, V.Undef, ((V)(16.5)), ((V)(2.6)), Fn((V _arrowThis1220, int _argc1212, V x_1218, V z_1219, V _a1216, V _a1217, V[] _rest1213) => {
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1218) - 0.5))))), " ", ToStr(Call(f1_16, V.Undef, z_1219)), "a0.5 0.5 0 1 0 1 0a0.5 0.5 0 1 0 -1 0Z")));
}, 2, "", true))), "\" fill=\"", ToStr(NV_1087), "\"/>")).End()));
lat_1098 = JsStrBuf.Local("");
fl_1099 = JsStrBuf.Local("");
{
double c_1221 = 0;
c_1221 = (-18D);
while (true) {
if (!((c_1221 <= 18D))) break;
lat_1098.S(string.Concat("M", NumStr((c_1221 * 12D)), " ", NumStr(((-Dd_1071) / 2D)), "l", ToStr(Call(f1_16, V.Undef, ((V)((Dd_1071 * 1.2))))), " ", NumStr(Dd_1071), "M", NumStr((c_1221 * 12D)), " ", NumStr(((-Dd_1071) / 2D)), "l", ToStr(Call(f1_16, V.Undef, ((V)(((-Dd_1071) * 1.2))))), " ", NumStr(Dd_1071)));
c_1221++;
}
}
{
double i_1223 = 0;
i_1223 = (-16D);
while (true) {
if (!((i_1223 <= 16D))) break;
{
double j_1225 = 0;
j_1225 = (-7D);
while (true) {
if (!((j_1225 <= 7D))) break;
double x_1227 = 0;
double z_1228 = 0;
if (NumTruthy(((i_1223 + j_1225) % 2D))) {
goto _cont1226;
}
x_1227 = (6D * i_1223);
z_1228 = (((5D * j_1225) + (Dd_1071 / 2D)) - (System.Math.Floor((Dd_1071 / 10D)) * 5D));
if ((((System.Math.Abs(x_1227) > ((W_1070 / 2D) - FI_1092)) || (System.Math.Abs(z_1228) > ((Dd_1071 / 2D) - FI_1092))) || ((Pow((x_1227 / 70D), 2D) + Pow((z_1228 / 40D), 2D)) < 1D))) {
goto _cont1226;
}
fl_1099.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)(x_1227)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(z_1228)))), ")\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis1236, int _argc1229, V q_1235, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
return ((V)(string.Concat("<ellipse cy=\"-1.3\" rx=\"0.7\" ry=\"1.3\" fill=\"", ToStr(IV_1088), "\" transform=\"rotate(", NumStr(((ToNum(q_1235) * 90D) + 45D)), ")\"/>")));
}, 1, "", true)), "join", ref _mc1105[62], ((V)("")))), "<circle r=\"0.6\" fill=\"", ToStr(TL_1090), "\"/></g>"));
_cont1226: ;
j_1225++;
}
}
i_1223++;
}
}
gold_1097.S(string.Concat("<g clip-path=\"url(#", ToStr(id_1085), "f)\"><path d=\"", lat_1098.Str, "\" stroke=\"", ToStr(GD_1089), "\" stroke-width=\"0.45\" fill=\"none\" opacity=\"0.8\"/></g>"));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1105[64], Fn((V _arrowThis1248, int _argc1237, V _a1239, V _a1240, V _a1241, V _a1242, V[] _rest1238) => {
double cx_1249 = 0;
double cz_1250 = 0;
V lob_1251 = default;
V sx_1245 = default;
V sz_1247 = default;
{ V _t1243 = ListOf(_a1239);
{ V _t1244 = GetIdx(_t1243, 0D);
sx_1245 = _t1244; }
{ V _t1246 = GetIdx(_t1243, 1D);
sz_1247 = _t1246; }
}
cx_1249 = (ToNum(sx_1245) * ((W_1070 / 2D) - FI_1092));
cz_1250 = (ToNum(sz_1247) * ((Dd_1071 / 2D) - FI_1092));
lob_1251 = Fn((V _arrowThis1259, int _argc1252, V k_1258, V _a1255, V _a1256, V _a1257, V[] _rest1253) => {
MC[] _mc1270 = _mc;
return Call(smooth_52, V.Undef, InvokeC(Call(rep_18, V.Undef, ((V)(11D)), FnTup((V _arrowThis1267, int _argc1260, V i_1266, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
double t_1268 = 0;
double r_1269 = 0;
t_1268 = (((ToNum(i_1266) / 10D) * PI_11) / 2D);
r_1269 = (ToNum(k_1258) * (1D + (0.1 * FdLibm.Cos((8D * t_1268)))));
return new Tup(((V)((cx_1249 - (((ToNum(sx_1245) * r_1269) * 32D) * FdLibm.Cos(t_1268))))), ((V)((cz_1250 - (((ToNum(sz_1247) * r_1269) * 22D) * FdLibm.Sin(t_1268))))));
return default;
}, 1, "", true)), "concat", ref _mc1270[63], Arr(Arr(((V)(cx_1249)), ((V)(cz_1250))))));
}, 1, "", true);
art_1096 = ((V)(JsStrBuf.Begin().V(art_1096).S(string.Concat("<path d=\"", ToStr(Call(lob_1251, V.Undef, ((V)(1D)))), "\" fill=\"", ToStr(NV_1087), "\"/><path d=\"", ToStr(Call(lob_1251, V.Undef, ((V)(0.78)))), "\" fill=\"", ToStr(IV_1088), "\"/><path d=\"", ToStr(Call(lob_1251, V.Undef, ((V)(0.62)))), "\" fill=\"", ToStr(TL_1090), "\"/>")).End()));
gold_1097.S(string.Concat("<path d=\"", ToStr(Call(lob_1251, V.Undef, ((V)(0.4)))), "\" fill=\"", ToStr(GD_1089), "\"/>"));
return default;
}, 1, "", true));
art_1096 = ((V)(JsStrBuf.Begin().V(art_1096).V(InvokeC(((V)(gold_1097.Str)), "replace", ref _mc1105[65], NewRegExp(RX0, "GOLDX", "g"), ((V)("#e3b24c")))).S(fl_1099.Str).End()));
gold_1097.Set("");
lobe_1100 = Fn((V _arrowThis1281, int _argc1271, V k_1277, V n_1278, V a_1279, V col_1280, V[] _rest1272) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(smooth_52, V.Undef, Call(rep_18, V.Undef, ((V)((ToNum(n_1278) * 4D))), FnTup((V _arrowThis1289, int _argc1282, V i_1288, V _a1285, V _a1286, V _a1287, V[] _rest1283) => {
double t_1290 = 0;
double r_1291 = 0;
t_1290 = (((ToNum(i_1288) / (ToNum(n_1278) * 4D)) * 2D) * PI_11);
r_1291 = (ToNum(k_1277) * ((1D - ToNum(a_1279)) + (ToNum(a_1279) * System.Math.Abs(FdLibm.Cos(((ToNum(n_1278) * t_1290) / 2D))))));
return new Tup(((V)(((54D * r_1291) * FdLibm.Cos(t_1290)))), ((V)(((35D * r_1291) * FdLibm.Sin(t_1290)))));
return default;
}, 1, "", true)))), "\" fill=\"", ToStr(col_1280), "\"/>")));
}, 4, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1105[66], Fn((V _arrowThis1299, int _argc1292, V sx_1298, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
art_1096 = ((V)(JsStrBuf.Begin().V(art_1096).S(string.Concat("<path d=\"M", NumStr((ToNum(sx_1298) * 46D)), " -8L", NumStr((ToNum(sx_1298) * 60D)), " -4.5L", NumStr((ToNum(sx_1298) * 67D)), " 0L", NumStr((ToNum(sx_1298) * 60D)), " 4.5L", NumStr((ToNum(sx_1298) * 46D)), " 8Z\" fill=\"", ToStr(NV_1087), "\"/><path d=\"M", NumStr((ToNum(sx_1298) * 50D)), " -4L", NumStr((ToNum(sx_1298) * 59D)), " -2.2L", NumStr((ToNum(sx_1298) * 63D)), " 0L", NumStr((ToNum(sx_1298) * 59D)), " 2.2L", NumStr((ToNum(sx_1298) * 50D)), " 4Z\" fill=\"", ToStr(IV_1088), "\"/>")).End()));
gold_1097.S(string.Concat("<circle cx=\"", NumStr((ToNum(sx_1298) * 70D)), "\" cy=\"0\" r=\"2.2\" fill=\"", ToStr(GD_1089), "\"/><path d=\"M", NumStr((ToNum(sx_1298) * 52D)), " 0H", NumStr((ToNum(sx_1298) * 61D)), "\" stroke=\"", ToStr(GD_1089), "\" stroke-width=\"0.9\"/>"));
return default;
}, 1, "", true));
art_1096 = Add(art_1096, Add(Add(Call(lobe_1100, V.Undef, ((V)(1D)), ((V)(16D)), ((V)(0.12)), NV_1087), Call(lobe_1100, V.Undef, ((V)(0.9)), ((V)(16D)), ((V)(0.12)), IV_1088)), Call(lobe_1100, V.Undef, ((V)(0.8)), ((V)(16D)), ((V)(0.1)), FLD_1086)));
art_1096 = Add(art_1096, InvokeC(Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis1307, int _argc1300, V i_1306, V _a1303, V _a1304, V _a1305, V[] _rest1301) => {
double a_1308 = 0;
double x_1309 = 0;
double z_1310 = 0;
a_1308 = ((ToNum(i_1306) * PI_11) / 6D);
x_1309 = ((54D * 0.68) * FdLibm.Cos(a_1308));
z_1310 = ((35D * 0.68) * FdLibm.Sin(a_1308));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)(x_1309)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(z_1310)))), "q1.6 -2.2 3.2 -0.4q0.8 1.4 -0.6 1.8\" stroke=\"", ToStr(IV_1088), "\" stroke-width=\"0.6\" fill=\"none\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)(((a_1308 * 180D) / PI_11))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(x_1309)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(z_1310)))), ")\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1105[67], ((V)(""))));
gold_1097.S(string.Concat("<path d=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis1318, int _argc1311, V i_1317, V _a1314, V _a1315, V _a1316, V[] _rest1312) => {
double a_1319 = 0;
double q_1320 = 0;
a_1319 = ((ToNum(i_1317) * PI_11) / 8D);
q_1320 = (NumTruthy((ToNum(i_1317) % 2D)) ? 0.34 : 0.58);
return ((V)(JsStrBuf.Begin().S((Truthy(i_1317) ? "L" : "M")).V(Call(f1_16, V.Undef, ((V)(((54D * q_1320) * FdLibm.Cos(a_1319)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((35D * q_1320) * FdLibm.Sin(a_1319)))))).End()));
return default;
}, 1, "", true)), "join", ref _mc1105[68], ((V)("")))), "Z\" fill=\"", ToStr(GD_1089), "\"/>"));
med_1101 = Add(Add(Call(lobe_1100, V.Undef, ((V)(0.36)), ((V)(8D)), ((V)(0.2)), NV_1087), Call(lobe_1100, V.Undef, ((V)(0.24)), ((V)(8D)), ((V)(0.2)), TL_1090)), Call(lobe_1100, V.Undef, ((V)(0.12)), ((V)(8D)), ((V)(0.2)), RS_1091));
art_1096 = Add(art_1096, Add(InvokeC(((V)(gold_1097.Str)), "replace", ref _mc1105[69], NewRegExp(RX0, "GOLDX", "g"), ((V)("#e3b24c"))), med_1101));
shine_1102 = InvokeC(((V)(gold_1097.Str)), "replace", ref _mc1105[70], NewRegExp(RX0, "GOLDX", "g"), ((V)(string.Concat("url(#", ToStr(id_1085), "s)"))));
art_1096 = ((V)(JsStrBuf.Begin().V(art_1096).V(shine_1102).S(string.Concat("<circle r=\"1.6\" fill=\"#e3b24c\"/>", "")).End()));
art_1096 = ((V)(JsStrBuf.Begin().V(art_1096).S(string.Concat("<rect x=\"", NumStr(((-W_1070) / 2D)), "\" y=\"", NumStr(((-Dd_1071) / 2D)), "\" width=\"", NumStr(W_1070), "\" height=\"", NumStr(Dd_1071), "\" fill=\"url(#", ToStr(id_1085), "k)\"/><rect x=\"", NumStr(((-W_1070) / 2D)), "\" y=\"", NumStr(((-Dd_1071) / 2D)), "\" width=\"", NumStr(W_1070), "\" height=\"", NumStr(Dd_1071), "\" fill=\"url(#", ToStr(id_1085), "v)\"/>")).End()));
art_1096 = Add(art_1096, InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1327, int _argc1321, V _a1323, V _a1324, V _a1325, V _a1326, V[] _rest1322) => {
double x_1328 = 0;
double w_1329 = 0;
x_1328 = ((ToNum(Call(R_1084, V.Undef)) - 0.5) * W_1070);
w_1329 = (4D + (ToNum(Call(R_1084, V.Undef)) * 10D));
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)(x_1328)))), "\" y=\"", NumStr(((-Dd_1071) / 2D)), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)(w_1329)))), "\" height=\"", NumStr(Dd_1071), "\" fill=\"", (LtN(Call(R_1084, V.Undef), 0.5) ? "#ffffff" : "#3a0a1c"), "\" opacity=\"0.05\"/>")));
return default;
}, 0, "", true)), "join", ref _mc1105[71], ((V)(""))));
tas_1103 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1105[72], Fn((V _arrowThis1337, int _argc1330, V sx_1336, V _a1333, V _a1334, V _a1335, V[] _rest1331) => {
{
V z_1338 = default;
z_1338 = ((V)((((-Dd_1071) / 2D) + 2.6)));
while (true) {
V z_1338_it = z_1338;
if (!(LeN(z_1338_it, ((Dd_1071 / 2D) - 2.6)))) break;
double x0_1340 = 0;
double L_1341 = 0;
double w_1342 = 0;
x0_1340 = ((ToNum(sx_1336) * W_1070) / 2D);
L_1341 = (5.4 + (ToNum(Call(R_1084, V.Undef)) * 1.8));
w_1342 = ((ToNum(Call(R_1084, V.Undef)) - 0.5) * 1.2);
Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1350, int _argc1343, V q_1349, V _a1346, V _a1347, V _a1348, V[] _rest1344) => {
double dz_1351 = 0;
V d_1352 = default;
dz_1351 = ((ToNum(q_1349) - 1D) * 0.55);
d_1352 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((x0_1340 + (ToNum(sx_1336) * 1.4)))))), " ", ToStr(Call(f1_16, V.Undef, z_1338_it)), "q", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sx_1336) * L_1341) * 0.5))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((dz_1351 + w_1342))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(sx_1336) * L_1341))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((dz_1351 * 1.8) + (w_1342 * 0.5)))))))));
tas_1103.S(string.Concat("<path d=\"", ToStr(d_1352), "\" stroke=\"#c9b48e\" stroke-width=\"0.7\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(d_1352), "\" stroke=\"", ToStr(IV_1088), "\" stroke-width=\"0.38\" fill=\"none\" stroke-linecap=\"round\"/>"));
return default;
}, 1, "", true));
tas_1103.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((x0_1340 + (ToNum(sx_1336) * 1.3)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, z_1338_it)), "\" rx=\"1.1\" ry=\"0.95\" fill=\"#e6d3ab\" stroke=\"#b39d74\" stroke-width=\"0.2\"/>"));
z_1338 = z_1338_it;
z_1338 = Add(z_1338, ((V)(3.6)));
}
}
return default;
}, 1, "", true));
s_1104 = Add(Add(Call(slab_44, V.Undef, C_1083, P_1073, ((V)(T_1072)), ((V)("#1a2140"))), Call(top_45, V.Undef, C_1083, ((V)((T_1072 * 0.5))), ((V)(tas_1103.Str)))), Call(top_45, V.Undef, C_1083, ((V)(T_1072)), Add(defs_1095, Call(face_46, V.Undef, id_1085, P_1073, art_1096, ((V)(0.24))))));
return Lit(ref _sh[9], _ln[9], DEF20_50, s_1104, InvokeC(C_1083, "bb", ref _mc1105[73], ((V)(6D))));
return default;
}, 1, "", true), ref _ic1353[53]);
return D_1074;
return default;
}, 1, "", true), ref _ic524[54]);
SetC(N_42, "silk20", Fn((V _arrowThis1361, int _argc1354, V S_1360, V _a1357, V _a1358, V _a1359, V[] _rest1355) => {
IC[] _ic1505 = _ic;
double A_1362 = 0;
double B_1363 = 0;
double T_1364 = 0;
V rO_1365 = default;
V P_1366 = default;
V D_1367 = default;
A_1362 = 104D;
B_1363 = 68D;
T_1364 = 2.6;
rO_1365 = Fn((V _arrowThis1375, int _argc1368, V t_1374, V _a1371, V _a1372, V _a1373, V[] _rest1369) => {
return ((V)((((1D + (0.05 * FdLibm.Sin(((2D * ToNum(t_1374)) + 0.7)))) + (0.035 * FdLibm.Sin(((3D * ToNum(t_1374)) + 2.1)))) + (0.02 * FdLibm.Sin(((5D * ToNum(t_1374)) + 4.4))))));
}, 1, "", true);
P_1366 = Call(rep_18, V.Undef, ((V)(72D)), FnTup((V _arrowThis1383, int _argc1376, V i_1382, V _a1379, V _a1380, V _a1381, V[] _rest1377) => {
double t_1384 = 0;
double r_1385 = 0;
t_1384 = (((ToNum(i_1382) / 72D) * 2D) * PI_11);
r_1385 = H1386(t_1384);
return new Tup(((V)(((A_1362 * r_1385) * FdLibm.Cos(t_1384)))), ((V)(((B_1363 * r_1385) * FdLibm.Sin(t_1384)))));
return default;
}, 1, "", true));
D_1367 = Call(RUG_51, V.Undef, ((V)(226D)), ((V)(152D)), Lit(ref _sh[10], _ln[10], ((V)(1D))));
SetC(D_1367, "fx", Fn((V _arrowThis1394, int _argc1387, V ctx_1393, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
MC[] _mc1401 = _mc;
V C_1395 = default;
V R_1396 = default;
V id_1397 = default;
JsStrBuf art_1398 = null;
V isl_1399 = default;
V s_1400 = default;
C_1395 = Call(cam_43, V.Undef, ctx_1393);
R_1396 = Call(rng_13, V.Undef, ((V)("silk20")));
id_1397 = InvokeC(C_1395, "u", ref _mc1401[74], ((V)("sk")));
art_1398 = new JsStrBuf(string.Concat(string.Concat("<defs><linearGradient id=\"", ToStr(id_1397), "i\" gradientUnits=\"userSpaceOnUse\" x1=\"-100\" y1=\"0\" x2=\"100\" y2=\"0\" spreadMethod=\"repeat\"><stop offset=\"0\" stop-color=\"#ffd27a\"/><stop offset=\"0.33\" stop-color=\"#ff9ec4\"/><stop offset=\"0.66\" stop-color=\"#8fe4ff\"/><stop offset=\"1\" stop-color=\"#ffd27a\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"0 0;200 0\" dur=\"7s\" repeatCount=\"indefinite\"/></linearGradient>"), string.Concat("<pattern id=\"", ToStr(id_1397), "p\" width=\"1.3\" height=\"1.3\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.4\" cy=\"0.4\" r=\"0.32\" fill=\"#000000\" opacity=\"0.07\"/><circle cx=\"1\" cy=\"1\" r=\"0.28\" fill=\"#ffffff\" opacity=\"0.1\"/></pattern></defs>")));
art_1398.S(string.Concat("<path d=\"", ToStr(Call(dP_48, V.Undef, P_1366)), "\" fill=\"#efe7d8\"/>")).S("<g filter=\"url(#r13b)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis1409, int _argc1402, V i_1408, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((((ToNum(Call(R_1396, V.Undef)) - 0.5) * A_1362) * 1.6))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((((ToNum(Call(R_1396, V.Undef)) - 0.5) * B_1363) * 1.6))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((12D + (ToNum(Call(R_1396, V.Undef)) * 14D)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((8D + (ToNum(Call(R_1396, V.Undef)) * 9D)))))), "\" fill=\"", (NumTruthy((ToNum(i_1408) % 2D)) ? "#f6f0e4" : "#ddd2bf"), "\" opacity=\"0.5\"/>")));
}, 1, "", true)), "join", ref _mc1401[75], ((V)("")))).S("</g>");
isl_1399 = Fn((V _arrowThis1421, int _argc1410, V cx_1416, V cz_1417, V rx_1418, V rz_1419, V[] _rest1411) => {
V Q_1422 = default;
double p1_1423 = 0;
double p2_1424 = 0;
V sd_1420 = default;
sd_1420 = (_argc1410 > 4 ? _rest1411[0] : V.Undef);
Q_1422 = Call(rng_13, V.Undef, sd_1420);
p1_1423 = (ToNum(Call(Q_1422, V.Undef)) * 6D);
p2_1424 = (ToNum(Call(Q_1422, V.Undef)) * 6D);
return Fn((V _arrowThis1432, int _argc1425, V k_1431, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
return Call(smooth_52, V.Undef, Call(rep_18, V.Undef, ((V)(24D)), FnTup((V _arrowThis1440, int _argc1433, V i_1439, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
double t_1441 = 0;
double r_1442 = 0;
t_1441 = (((ToNum(i_1439) / 24D) * 2D) * PI_11);
r_1442 = (ToNum(k_1431) * ((1D + (0.18 * FdLibm.Sin(((2D * t_1441) + p1_1423)))) + (0.09 * FdLibm.Sin(((3D * t_1441) + p2_1424)))));
return new Tup(Add(cx_1416, ((V)(((ToNum(rx_1418) * r_1442) * FdLibm.Cos(t_1441))))), Add(cz_1417, ((V)(((ToNum(rz_1419) * r_1442) * FdLibm.Sin(t_1441))))));
return default;
}, 1, "", true)));
}, 1, "", true);
return default;
}, 5, "", true);
InvokeC(Arr(Arr(((V)((-50D))), ((V)((-6D))), ((V)(40D)), ((V)(30D)), ((V)("#1f6066"))), Arr(((V)(42D)), ((V)(18D)), ((V)(42D)), ((V)(26D)), ((V)("#c3592f"))), Arr(((V)(64D)), ((V)((-32D))), ((V)(22D)), ((V)(15D)), ((V)("#e3a83a"))), Arr(((V)((-58D))), ((V)(40D)), ((V)(22D)), ((V)(12D)), ((V)("#e8b4a4"))), Arr(((V)((-4D))), ((V)((-36D))), ((V)(18D)), ((V)(11D)), ((V)("#3b3a3c"))), Arr(((V)(4D)), ((V)(34D)), ((V)(12D)), ((V)(8D)), ((V)("#e3a83a")))), "forEach", ref _mc1401[78], Fn((V _arrowThis1461, int _argc1443, V _a1445, V i_1449, V _a1447, V _a1448, V[] _rest1444) => {
MC[] _mc1472 = _mc;
V f_1462 = default;
V d_1463 = default;
V x_1452 = default;
V z_1454 = default;
V rx_1456 = default;
V rz_1458 = default;
V col_1460 = default;
{ V _t1450 = ListOf(_a1445);
{ V _t1451 = GetIdx(_t1450, 0D);
x_1452 = _t1451; }
{ V _t1453 = GetIdx(_t1450, 1D);
z_1454 = _t1453; }
{ V _t1455 = GetIdx(_t1450, 2D);
rx_1456 = _t1455; }
{ V _t1457 = GetIdx(_t1450, 3D);
rz_1458 = _t1457; }
{ V _t1459 = GetIdx(_t1450, 4D);
col_1460 = _t1459; }
}
f_1462 = Call(isl_1399, V.Undef, x_1452, z_1454, rx_1456, rz_1458, ((V)(JsStrBuf.Begin().S("sk").V(i_1449).End())));
d_1463 = Call(f_1462, V.Undef, ((V)(1D)));
art_1398.S(string.Concat("<path d=\"", ToStr(d_1463), "\" fill=\"#000000\" opacity=\"0.34\" transform=\"translate(0.7 1.1)\" filter=\"url(#r13s)\"/><path d=\"", ToStr(d_1463), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_1460, ((V)(0.78)))), "\"/><path d=\"", ToStr(Call(f_1462, V.Undef, ((V)(0.97)))), "\" fill=\"", ToStr(col_1460), "\" transform=\"translate(-0.2 -0.3)\"/>")).V(InvokeC(InvokeC(Arr(((V)(0.74)), ((V)(0.5)), ((V)(0.27))), "map", ref _mc1472[76], Fn((V _arrowThis1471, int _argc1464, V k_1470, V _a1467, V _a1468, V _a1469, V[] _rest1465) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(f_1462, V.Undef, k_1470)), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_1460, ((V)(0.7)))), "\" stroke-width=\"0.6\"/><path d=\"", ToStr(Call(f_1462, V.Undef, k_1470)), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_1460, ((V)(1.3)))), "\" stroke-width=\"0.35\" transform=\"translate(-0.3 -0.4)\" opacity=\"0.8\"/>")));
}, 1, "", true)), "join", ref _mc1472[77], ((V)("")))).S(string.Concat("<path d=\"", ToStr(Call(f_1462, V.Undef, ((V)(0.97)))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"0.4\" transform=\"translate(-0.5 -0.6)\"/>"));
return default;
}, 2, "", true));
art_1398.S(string.Concat("<path d=\"", ToStr(Call(dP_48, V.Undef, P_1366)), "\" fill=\"url(#", ToStr(id_1397), "p)\"/>"));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis1480, int _argc1473, V k_1479, V _a1476, V _a1477, V _a1478, V[] _rest1474) => {
MC[] _mc1496 = _mc;
double z0_1481 = 0;
double a_1482 = 0;
double ph_1483 = 0;
double fq_1484 = 0;
V d_1485 = default;
double w_1486 = 0;
z0_1481 = ((((-B_1363) * 0.7) + ((ToNum(k_1479) * B_1363) * 0.46)) + ((ToNum(Call(R_1396, V.Undef)) - 0.5) * 6D));
a_1482 = (5D + (ToNum(Call(R_1396, V.Undef)) * 6D));
ph_1483 = (ToNum(Call(R_1396, V.Undef)) * 6D);
fq_1484 = (1.2 + (ToNum(Call(R_1396, V.Undef)) * 0.8));
d_1485 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(23D)), Fn((V _arrowThis1494, int _argc1487, V i_1493, V _a1490, V _a1491, V _a1492, V[] _rest1488) => {
double x_1495 = 0;
x_1495 = (((-A_1362) * 1.1) + (((ToNum(i_1493) * A_1362) * 2.2) / 22D));
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)(x_1495)))).S(" ").V(Call(f1_16, V.Undef, ((V)((z0_1481 + (a_1482 * FdLibm.Sin(((((x_1495 / A_1362) * PI_11) * fq_1484) + ph_1483)))))))).End()));
return default;
}, 1, "", true)), "join", ref _mc1496[79], ((V)("L")))).End()));
w_1486 = (NumTruthy((ToNum(k_1479) % 2D)) ? 1.3 : 2D);
art_1398.S(string.Concat("<path d=\"", ToStr(d_1485), "\" stroke=\"#000000\" stroke-width=\"", NumStr((w_1486 + 0.6)), "\" fill=\"none\" opacity=\"0.2\" stroke-linejoin=\"round\" transform=\"translate(0.4 0.6)\"/><path d=\"", ToStr(d_1485), "\" stroke=\"#fbf6ec\" stroke-width=\"", NumStr(w_1486), "\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_1485), "\" stroke=\"url(#", ToStr(id_1397), "i)\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((w_1486 * 0.75))))), "\" fill=\"none\" stroke-linejoin=\"round\" opacity=\"0.85\"/>")).S(string.Concat("<path d=\"", ToStr(d_1485), "\" pathLength=\"100\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((w_1486 * 1.1))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"3 97\" fill=\"none\" filter=\"url(#r13s)\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-100\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)((5D + (ToNum(k_1479) * 1.3)))))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(k_1479)) * 1.9))))), "s\" repeatCount=\"indefinite\"/></path>"));
return default;
}, 1, "", true));
art_1398.S(string.Concat("<path d=\"", ToStr(Call(dP_48, V.Undef, InvokeC(P_1366, "map", ref _mc1401[80], FnTup((V _arrowThis1504, int _argc1497, V q_1503, V _a1500, V _a1501, V _a1502, V[] _rest1498) => {
return new Tup(((V)((ToNum(GetI(q_1503, 0)) * 0.965))), ((V)((ToNum(GetI(q_1503, 1)) * 0.95))));
}, 1, "", true)))), "\" fill=\"none\" stroke=\"#a89a84\" stroke-width=\"0.6\" opacity=\"0.8\"/><path d=\"", ToStr(Call(dP_48, V.Undef, P_1366)), "\" fill=\"none\" stroke=\"#b9ad9b\" stroke-width=\"2.2\"/>"));
s_1400 = Add(Call(slab_44, V.Undef, C_1395, P_1366, ((V)(T_1364)), ((V)("#cbbfad"))), Call(top_45, V.Undef, C_1395, ((V)(T_1364)), Call(face_46, V.Undef, id_1397, P_1366, ((V)(art_1398.Str)), ((V)(0.2)))));
return Lit(ref _sh[11], _ln[11], DEF20_50, s_1400, InvokeC(C_1395, "bb", ref _mc1401[81], ((V)(5D))));
return default;
}, 1, "", true), ref _ic1505[55]);
return D_1367;
return default;
}, 1, "", true), ref _ic524[56]);
SetC(N_42, "fiber20", Fn((V _arrowThis1513, int _argc1506, V S_1512, V _a1509, V _a1510, V _a1511, V[] _rest1507) => {
IC[] _ic1624 = _ic;
double A_1514 = 0;
double B_1515 = 0;
double T_1516 = 0;
V P_1517 = default;
V D_1518 = default;
A_1514 = 100D;
B_1515 = 68D;
T_1516 = 2.2;
P_1517 = Call(ellP_49, V.Undef, ((V)(A_1514)), ((V)(B_1515)), ((V)(80D)));
D_1518 = Call(RUG_51, V.Undef, ((V)(214D)), ((V)(146D)), Lit(ref _sh[12], _ln[12], ((V)(1D))));
SetC(D_1518, "fx", Fn((V _arrowThis1526, int _argc1519, V ctx_1525, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
MC[] _mc1541 = _mc;
V C_1527 = default;
V R_1528 = default;
V id_1529 = default;
V MOOD_1530 = default;
double NG_1531 = 0;
V gp_1532 = default;
V wt_1533 = default;
V dot_1534 = default;
V fa_1535 = default;
JsStrBuf art_1536 = null;
JsStrBuf gal_1537 = null;
V rip_1538 = default;
V glow_1539 = default;
V s_1540 = default;
C_1527 = Call(cam_43, V.Undef, ctx_1525);
R_1528 = Call(rng_13, V.Undef, ((V)("fib20")));
id_1529 = InvokeC(C_1527, "u", ref _mc1541[82], ((V)("fo")));
MOOD_1530 = ((V)("#ff4fa0;#a66bff;#4fd8ff;#5affb0;#ffd36a;#ff7a4f;#ff4fa0"));
NG_1531 = 8D;
gp_1532 = Call(rep_18, V.Undef, ((V)(NG_1531)), Fn((V _arrowThis1548, int _argc1542, V _a1544, V _a1545, V _a1546, V _a1547, V[] _rest1543) => {
return ((V)(""));
}, 0, "", true));
wt_1533 = Arr(((V)("")), ((V)("")));
dot_1534 = Fn((V _arrowThis1558, int _argc1549, V x_1555, V z_1556, V r_1557, V _a1554, V[] _rest1550) => {
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1555) - ToNum(r_1557)))))), " ", ToStr(Call(f1_16, V.Undef, z_1556)), "a", ToStr(Call(f1_16, V.Undef, r_1557)), " ", ToStr(Call(f1_16, V.Undef, r_1557)), " 0 1 0 ", ToStr(Call(f1_16, V.Undef, ((V)((2D * ToNum(r_1557)))))), " 0a", ToStr(Call(f1_16, V.Undef, r_1557)), " ", ToStr(Call(f1_16, V.Undef, r_1557)), " 0 1 0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-2D) * ToNum(r_1557)))))), " 0Z")));
}, 3, "", true);
fa_1535 = Fn((V _arrowThis1567, int _argc1559, V g_1565, V d_1566, V _a1563, V _a1564, V[] _rest1560) => {
return ((V)(string.Concat("<animate attributeName=\"", ToStr((d_1566 is var _t1568 && Truthy(_t1568) ? _t1568 : ((V)("fill")))), "\" values=\"", ToStr(MOOD_1530), "\" dur=\"12s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(g_1565)) * 1.5))))), "s\" repeatCount=\"indefinite\"/>")));
}, 2, "", true);
{
double arm_1569 = 0;
arm_1569 = 0D;
while (true) {
if (!((arm_1569 < 3D))) break;
{
double i_1571 = 0;
i_1571 = 0D;
while (true) {
if (!((i_1571 < 300D))) break;
double t_1573 = 0;
double th_1574 = 0;
double r_1575 = 0;
t_1573 = (i_1571 / 300D);
th_1574 = (((((arm_1569 * 2D) * PI_11) / 3D) + ((t_1573 * 2.6) * PI_11)) + ((ToNum(Call(R_1528, V.Undef)) - 0.5) * (0.5 + (t_1573 * 0.4))));
r_1575 = ((5D + (Pow(t_1573, 0.8) * 92D)) + (((ToNum(Call(R_1528, V.Undef)) - 0.5) * 7D) * (0.4 + t_1573)));
OpSetK(gp_1532, ((V)((((arm_1569 * 3D) + ((double)(ToInt32((t_1573 * 4D)) | ToInt32(0D)))) % NG_1531))), 0, Call(dot_1534, V.Undef, ((V)((r_1575 * FdLibm.Cos(th_1574)))), ((V)((r_1575 * FdLibm.Sin(th_1574)))), ((V)(((0.55 + ((1D - t_1573) * 0.6)) + (ToNum(Call(R_1528, V.Undef)) * 0.3))))));
if (LtN(Call(R_1528, V.Undef), 0.08)) {
OpSetK(wt_1533, ((V)((i_1571 % 2D))), 0, Call(dot_1534, V.Undef, ((V)((r_1575 * FdLibm.Cos(th_1574)))), ((V)((r_1575 * FdLibm.Sin(th_1574)))), ((V)(0.4))));
}
i_1571++;
}
}
arm_1569++;
}
}
{
double i_1576 = 0;
i_1576 = 0D;
while (true) {
if (!((i_1576 < 240D))) break;
double r_1578 = 0;
double th_1579 = 0;
r_1578 = (8D + (System.Math.Sqrt(ToNum(Call(R_1528, V.Undef))) * 92D));
th_1579 = ((ToNum(Call(R_1528, V.Undef)) * 2D) * PI_11);
OpSetK(gp_1532, ((V)((i_1576 % NG_1531))), 0, Call(dot_1534, V.Undef, ((V)((r_1578 * FdLibm.Cos(th_1579)))), ((V)((r_1578 * FdLibm.Sin(th_1579)))), ((V)((0.28 + (ToNum(Call(R_1528, V.Undef)) * 0.22))))));
i_1576++;
}
}
art_1536 = JsStrBuf.Local(string.Concat("<defs><pattern id=\"", ToStr(id_1529), "w\" width=\"2\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><rect width=\"2\" height=\"1.6\" fill=\"#141224\"/><rect width=\"0.9\" height=\"0.7\" fill=\"#1d1a30\"/><rect x=\"1\" y=\"0.8\" width=\"0.9\" height=\"0.7\" fill=\"#1d1a30\"/></pattern><radialGradient id=\"", ToStr(id_1529), "c\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"1\"/><stop offset=\"0.25\" stop-color=\"#ffd6f2\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#a66bff\" stop-opacity=\"0\"/></radialGradient></defs>"));
art_1536.S(string.Concat("<ellipse rx=\"", NumStr(A_1514), "\" ry=\"", NumStr(B_1515), "\" fill=\"url(#", ToStr(id_1529), "w)\"/>"));
gal_1537 = JsStrBuf.Local(JsStrBuf.Begin().S("<g filter=\"url(#r13b)\" opacity=\"0.28\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1587, int _argc1580, V a_1586, V _a1583, V _a1584, V _a1585, V[] _rest1581) => {
double th_1588 = 0;
th_1588 = ((((ToNum(a_1586) * 2D) * PI_11) / 3D) + 2.2);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((40D * FdLibm.Cos(th_1588)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((40D * FdLibm.Sin(th_1588)))))), "\" rx=\"38\" ry=\"10\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((((th_1588 * 180D) / PI_11) + 70D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((40D * FdLibm.Cos(th_1588)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((40D * FdLibm.Sin(th_1588)))))), ")\" fill=\"#a66bff\">", ToStr(Call(fa_1535, V.Undef, ((V)((ToNum(a_1586) * 2D))))), "</ellipse>")));
return default;
}, 1, "", true)), "join", ref _mc1541[83], ((V)("")))).S("</g>").End());
gal_1537.S(string.Concat("<g filter=\"url(#r20g)\" opacity=\"0.8\">", ToStr(InvokeC(InvokeC(gp_1532, "map", ref _mc1541[84], Fn((V _arrowThis1597, int _argc1589, V d_1595, V g_1596, V _a1593, V _a1594, V[] _rest1590) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_1595), "\" fill=\"#ff4fa0\">", ToStr(Call(fa_1535, V.Undef, g_1596)), "</path>")));
}, 2, "", true)), "join", ref _mc1541[85], ((V)("")))), "</g>")).V(InvokeC(InvokeC(gp_1532, "map", ref _mc1541[86], Fn((V _arrowThis1606, int _argc1598, V d_1604, V g_1605, V _a1602, V _a1603, V[] _rest1599) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_1604), "\" fill=\"#ff4fa0\">", ToStr(Call(fa_1535, V.Undef, g_1605)), ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(2.4)), ((V)(((-ToNum(g_1605)) * 0.3))))), "</path>")));
}, 2, "", true)), "join", ref _mc1541[87], ((V)(""))));
gal_1537.V(InvokeC(InvokeC(wt_1533, "map", ref _mc1541[88], Fn((V _arrowThis1615, int _argc1607, V d_1613, V i_1614, V _a1611, V _a1612, V[] _rest1608) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_1613), "\" fill=\"#ffffff\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)((1.6 + (ToNum(i_1614) * 0.7)))), ((V)(((-ToNum(i_1614)) * 0.5))))), "</path>")));
}, 2, "", true)), "join", ref _mc1541[89], ((V)(""))));
rip_1538 = InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1623, int _argc1616, V i_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
return ((V)(string.Concat("<circle r=\"4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\" opacity=\"0\"><animate attributeName=\"r\" values=\"4;98\" dur=\"4.5s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(i_1622)) * 1.5))))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"4.5s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(i_1622)) * 1.5))))), "s\" repeatCount=\"indefinite\"/>", ToStr(Call(fa_1535, V.Undef, ((V)((ToNum(i_1622) * 2D))), ((V)("stroke")))), "</circle>")));
}, 1, "", true)), "join", ref _mc1541[90], ((V)("")));
art_1536.S(string.Concat("<g transform=\"scale(1 ", ToStr(Call(n4_17, V.Undef, ((V)((B_1515 / A_1514))))), ")\"><g>", ToStr(InvokeC(H_12, "at", ref _mc1541[91], ((V)("rotate")), ((V)("0;360")), ((V)(60D)))), gal_1537.Str, "</g>", ToStr(rip_1538), "<circle r=\"16\" fill=\"url(#", ToStr(id_1529), "c)\">", ToStr(Call(an_14, V.Undef, ((V)("r")), ((V)("12;18;12")), ((V)(3D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</circle></g>"));
art_1536.S(string.Concat("<ellipse rx=\"", NumStr((A_1514 - 2.4)), "\" ry=\"", NumStr((B_1515 - 2.4)), "\" fill=\"none\" stroke=\"#ff4fa0\" stroke-width=\"1.6\">", ToStr(Call(fa_1535, V.Undef, ((V)(0D)), ((V)("stroke")))), "</ellipse><ellipse rx=\"", NumStr((A_1514 - 2.4)), "\" ry=\"", NumStr((B_1515 - 2.4)), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-dasharray=\"2.5 9.5\" stroke-linecap=\"round\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-48\" dur=\"1.4s\" repeatCount=\"indefinite\"/></ellipse>"));
glow_1539 = ((V)(string.Concat("<g transform=\"", ToStr(InvokeC(H_12, "FR", ref _mc1541[92], C_1527, Arr(((V)(0D)), ((V)(0.05)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><ellipse rx=\"", NumStr((A_1514 * 1.05)), "\" ry=\"", NumStr((B_1515 * 1.07)), "\" fill=\"none\" stroke=\"#ff4fa0\" stroke-width=\"8\" opacity=\"0.35\" filter=\"url(#r13b)\">", ToStr(Call(fa_1535, V.Undef, ((V)(0D)), ((V)("stroke")))), "</ellipse></g>")));
s_1540 = Add(Add(glow_1539, Call(slab_44, V.Undef, C_1527, P_1517, ((V)(T_1516)), ((V)("#141220")))), Call(top_45, V.Undef, C_1527, ((V)(T_1516)), Call(face_46, V.Undef, id_1529, P_1517, ((V)(art_1536.Str)), ((V)(0.3)))));
return Lit(ref _sh[13], _ln[13], DEF20_50, s_1540, InvokeC(C_1527, "bb", ref _mc1541[93], ((V)(8D))));
return default;
}, 1, "", true), ref _ic1624[57]);
return D_1518;
return default;
}, 1, "", true), ref _ic524[58]);
SetC(RD_8, "SET20", Lit(ref _sh[23], _ln[23], Lit(ref _sh[14], _ln[14], ((V)("lino")), ((V)("Old beige sheet linoleum printed to look like stone squares with little brown diamonds. A worn path runs across it, with black heel scuffs, a seam that curls up at the edge, an iron burn and a torn spot showing the plywood underneath."))), Lit(ref _sh[15], _ln[15], ((V)("lam")), ((V)("Honey oak laminate planks with bevelled edges and staggered joints. The wood print repeats every few planks like real laminate, with a soft satin sheen and a few light scratches."))), Lit(ref _sh[16], _ln[16], ((V)("chev")), ((V)("Pale white oak boards laid in a chevron zigzag, with straight oak border boards and a thin walnut inlay line round the edge. Oiled to a soft matte sheen."))), Lit(ref _sh[17], _ln[17], ((V)("terr")), ((V)("Warm glow")), ((V)("Polished cream terrazzo full of marble chips in grey, terracotta, sage, blush and black, split into big panels by brass strips. Heating pipes under the floor make it glow softly warm."))), Lit(ref _sh[18], _ln[18], ((V)("jute20")), ((V)("Bobbing pompoms")), ((V)("An oval rug braided from chunky jute rope, with a wide black band and a cream zigzag, cream and black rings, a woven star in the middle and a trim of cream and black pompoms that bob."))), Lit(ref _sh[19], _ln[19], ((V)("pers20")), ((V)("Gold threads shimmer")), ((V)("A vintage Persian wool carpet overdyed deep crimson: a big lobed navy and ivory medallion with a gold star, a gold-thread lattice full of little flowers, teal corner pieces and a rosette border. The gold threads shimmer and the velvet pile catches the light."))), Lit(ref _sh[20], _ln[20], ((V)("silk20")), ((V)("Flowing silk")), ((V)("A free-form pebble-shaped designer rug: deep teal, rust, mustard, blush and charcoal islands in raised wool with carved grooves and contour lines, crossed by iridescent silk rivers whose colours flow and glint."))), Lit(ref _sh[21], _ln[21], ((V)("fiber20")), ((V)("Turning galaxy")), ((V)("An oval fibre-optic rug with a spiral galaxy of light points that slowly turns. Its colours drift through moods, rings of colour pulse out from the glowing core and a chasing light runs round the rim."))), Lit(ref _sh[22], _ln[22], ((V)("onyx")), ((V)("Glowing gold veins")), ((V)("One seamless slab of honey onyx with soft cloudy bands, lit from below. Thin gold veins glow and little pulses of light run along them.")))), ref _ic524[59]);
edit19_55 = GetC(RD_8, "edit", ref _ic524[60]);
SetC(RD_8, "edit", Fn((V _arrowThis1632, int _argc1625, V rows_1631, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
MC[] _mc1642 = _mc;
return InvokeC(Call(edit19_55, V.Undef, rows_1631), "map", ref _mc1642[94], Fn((V _arrowThis1640, int _argc1633, V r_1639, V _a1636, V _a1637, V _a1638, V[] _rest1634) => {
IC[] _ic1641 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET20", ref _ic1641[63]), GetC(r_1639, "id", ref _ic1641[64]))) ? Object_assign(NewObj(0).V, r_1639, GetK(GetC(RD_8, "SET20", ref _ic1641[61]), GetC(r_1639, "id", ref _ic1641[62]))) : r_1639);
}, 1, "", true));
}, 1, "", true), ref _ic524[65]);
SetC(RD_8, "H20", Lit(ref _sh[24], _ln[24], FLOOR20_39, W_26, polyW_28, lineW_29, crvW_30, chip_31), ref _ic524[66]);
SetC(RD_8, "PLUS20", ((V)(1D)), ref _ic524[67]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
