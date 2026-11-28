// reno-plus20.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus20_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("GOLDX", "g");
        // gv (reno-plus20.js:12), called directly
        static double H98(double t_99) { return (t_99 * (0.7 + (0.3 * t_99))); }
        // wk (reno-plus20.js:12), called directly
        static double H100(double v_101) { return ((52D + (28D * v_101)) / 80D); }
        // rO (reno-plus20.js:256), called directly
        static double H1360(double t_1348) { return (((1D + (0.05 * FdLibm.Sin(((2D * t_1348) + 0.7)))) + (0.035 * FdLibm.Sin(((3D * t_1348) + 2.1)))) + (0.02 * FdLibm.Sin(((5D * t_1348) + 4.4)))); }
        static readonly IC[] _ic = new IC[143];
        public static void Run()
        {
Call(Named(boot_521 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
}, 0, "", true)), "join", ref _ic[0], ((V)(""))));
s_67.S(string.Concat("<path d=\"", ToStr(TR_23), "\" fill=\"none\" stroke=\"#b8974e\" stroke-width=\"7\" opacity=\"0.22\" filter=\"url(#fb3)\"/>")).S("<g filter=\"url(#fb3)\">").V(Call(ell_32, V.Undef, ((V)(0.02)), ((V)(0.05)), ((V)(6D)), ((V)(3D)), ((V)("fill=\"#6e5c3a\" opacity=\"0.3\"")))).V(Call(ell_32, V.Undef, ((V)(0.98)), ((V)(0.05)), ((V)(6D)), ((V)(3D)), ((V)("fill=\"#6e5c3a\" opacity=\"0.3\"")))).S("</g>");
path_71 = Call(crvW_30, V.Undef, Arr(Arr(((V)(0.4)), ((V)(1.08))), Arr(((V)(0.44)), ((V)(0.78))), Arr(((V)(0.54)), ((V)(0.48))), Arr(((V)(0.62)), ((V)(0.18))), Arr(((V)(0.64)), ((V)((-0.05))))));
s_67.S(string.Concat("<g filter=\"url(#fb3)\"><path d=\"", ToStr(path_71), "\" stroke=\"#8f805e\" stroke-width=\"15\" fill=\"none\" opacity=\"0.13\"/><path d=\"", ToStr(path_71), "\" stroke=\"#f4eed9\" stroke-width=\"9\" fill=\"none\" opacity=\"0.45\"/></g>"));
s_67.V(InvokeC(Call(rep_18, V.Undef, ((V)(20D)), Fn((V _arrowThis108, int _argc102, V _a104, V _a105, V _a106, V _a107, V[] _rest103) => {
V y_109 = default;
double u_110 = 0;
Tup p_111 = default;
double k_112 = 0;
double l_113 = 0;
double a_114 = 0;
y_109 = Call(R_63, V.Undef);
u_110 = ((0.36 + (0.26 * (1D - ToNum(y_109)))) + ((ToNum(Call(R_63, V.Undef)) - 0.5) * 0.2));
p_111 = CallT(W_26, V.Undef, ((V)(u_110)), y_109);
k_112 = H100(H98(ToNum(y_109)));
l_113 = ((1D + (ToNum(Call(R_63, V.Undef)) * 2.4)) * k_112);
a_114 = ((ToNum(Call(R_63, V.Undef)) - 0.5) * 1.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, p_111.Get(0))), " ", ToStr(Call(f1_16, V.Undef, p_111.Get(1))), "q", ToStr(Call(f1_16, V.Undef, ((V)(((l_113 * 0.5) * FdLibm.Cos(a_114)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * k_112))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((l_113 * FdLibm.Cos(a_114)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((l_113 * FdLibm.Sin(a_114)) * 0.5))))), "\" stroke=\"#36302a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((0.16 + (ToNum(Call(R_63, V.Undef)) * 0.26)) * k_112))))), "\" stroke-linecap=\"round\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 + (ToNum(Call(R_63, V.Undef)) * 0.35)))))), "\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[1], ((V)(""))));
s_67.S(string.Concat("<path d=\"", ToStr(Call(lineW_29, V.Undef, Arr(Arr(((V)(0.71)), ((V)(0D))), Arr(((V)(0.71)), ((V)(1D)))))), "\" stroke=\"#f2ead2\" stroke-width=\"0.2\" opacity=\"0.8\" transform=\"translate(0.18 0)\"/><path d=\"", ToStr(Call(lineW_29, V.Undef, Arr(Arr(((V)(0.71)), ((V)(0D))), Arr(((V)(0.71)), ((V)(1D)))))), "\" stroke=\"#8a7b58\" stroke-width=\"0.18\" opacity=\"0.8\"/>"));
s_67.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.703)), ((V)(0.9))), Arr(((V)(0.71)), ((V)(0.9))), Arr(((V)(0.71)), ((V)(1.02))), Arr(((V)(0.698)), ((V)(1.02)))))), "\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#fb1)\"/><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.71)), ((V)(0.88))), Arr(((V)(0.713)), ((V)(0.92))), Arr(((V)(0.716)), ((V)(1.02))), Arr(((V)(0.71)), ((V)(1.02)))))), "\" fill=\"#3e3326\"/>"));
s_67.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.711)), ((V)(0.88))), Arr(((V)(0.715)), ((V)(0.92))), Arr(((V)(0.719)), ((V)(1.02))), Arr(((V)(0.714)), ((V)(1.02))), Arr(((V)(0.711)), ((V)(0.92)))))), "\" fill=\"#e4d9bb\" transform=\"translate(0 -0.45)\"/><path d=\"", ToStr(Call(lineW_29, V.Undef, Arr(Arr(((V)(0.711)), ((V)(0.88))), Arr(((V)(0.715)), ((V)(0.93))), Arr(((V)(0.718)), ((V)(1.02)))))), "\" stroke=\"#fbf6e8\" stroke-width=\"0.28\" fill=\"none\" transform=\"translate(0 -0.5)\"/>"));
s_67.V(Add(Add(Call(ell_32, V.Undef, ((V)(0.27)), ((V)(0.42)), ((V)(1.9)), ((V)(0.85)), ((V)("fill=\"#8a5a32\" opacity=\"0.4\" filter=\"url(#fb1)\""))), Call(ell_32, V.Undef, ((V)(0.27)), ((V)(0.42)), ((V)(0.9)), ((V)(0.42)), ((V)("fill=\"#3a2416\" opacity=\"0.7\"")))), Call(ell_32, V.Undef, ((V)(0.27)), ((V)(0.42)), ((V)(1.25)), ((V)(0.58)), ((V)("fill=\"none\" stroke=\"#5a3a20\" stroke-width=\"0.2\" opacity=\"0.6\"")))));
{
Tup p_115 = default;
double k_116 = 0;
V Q_117 = default;
V pts_118 = default;
V d_119 = default;
p_115 = CallT(W_26, V.Undef, ((V)(0.17)), ((V)(0.87)));
k_116 = H100(H98(0.87));
Q_117 = Call(rng_13, V.Undef, ((V)("tear20")));
pts_118 = Call(rep_18, V.Undef, ((V)(11D)), FnTup((V _arrowThis127, int _argc120, V i_126, V _a123, V _a124, V _a125, V[] _rest121) => {
double a_128 = 0;
double r_129 = 0;
a_128 = (((ToNum(i_126) / 11D) * 2D) * PI_11);
r_129 = (0.75 + (ToNum(Call(Q_117, V.Undef)) * 0.45));
return new Tup(Add(p_115.Get(0), ((V)((((2.6 * k_116) * r_129) * FdLibm.Cos(a_128))))), Add(p_115.Get(1), ((V)((((1.25 * k_116) * r_129) * FdLibm.Sin(a_128))))));
return default;
}, 1, "", true));
d_119 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_118, "map", ref _ic[2], Fn((V _arrowThis137, int _argc130, V q_136, V _a133, V _a134, V _a135, V[] _rest131) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetIdx(q_136, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(q_136, 1D))).End()));
}, 1, "", true)), "join", ref _ic[3], ((V)("L")))).S("Z").End()));
s_67.S(string.Concat("<path d=\"", ToStr(d_119), "\" fill=\"#b08a58\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_115.Get(0)) - (2D * k_116)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_115.Get(1)) - (0.3 * k_116)))))), "q", ToStr(Call(f1_16, V.Undef, ((V)((2D * k_116))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * k_116))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((4D * k_116))))), " 0M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_115.Get(0)) - (1.6 * k_116)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_115.Get(1), ((V)((0.5 * k_116)))))), "q", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * k_116))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * k_116))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((3.4 * k_116))))), " 0\" stroke=\"#7d5c38\" stroke-width=\"0.18\" fill=\"none\"/>")).S(string.Concat("<path d=\"", ToStr(d_119), "\" fill=\"none\" stroke=\"#f1ead4\" stroke-width=\"0.35\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, GetIdx(GetIdx(pts_118, 2D), 0D))), " ", ToStr(Call(f1_16, V.Undef, GetIdx(GetIdx(pts_118, 2D), 1D))), "L", ToStr(Call(f1_16, V.Undef, Add(p_115.Get(0), ((V)((3.6 * k_116)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_115.Get(1), ((V)((2.2 * k_116)))))), "L", ToStr(Call(f1_16, V.Undef, GetIdx(GetIdx(pts_118, 0D), 0D))), " ", ToStr(Call(f1_16, V.Undef, GetIdx(GetIdx(pts_118, 0D), 1D))), "Z\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#fb1)\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, GetIdx(GetIdx(pts_118, 2D), 0D))), " ", ToStr(Call(f1_16, V.Undef, GetIdx(GetIdx(pts_118, 2D), 1D))), "Q", ToStr(Call(f1_16, V.Undef, Add(p_115.Get(0), ((V)((3.4 * k_116)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_115.Get(1), ((V)((0.4 * k_116)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_115.Get(0), ((V)((3.2 * k_116)))))), " ", ToStr(Call(f1_16, V.Undef, Add(p_115.Get(1), ((V)((1.8 * k_116)))))), "L", ToStr(Call(f1_16, V.Undef, GetIdx(GetIdx(pts_118, 0D), 0D))), " ", ToStr(Call(f1_16, V.Undef, GetIdx(GetIdx(pts_118, 0D), 1D))), "Z\" fill=\"#8f897d\" stroke=\"#efe6cc\" stroke-width=\"0.2\"/>"));
}
return Call(FL_22, V.Undef, ((V)(s_67.Str)));
return default;
}, 0, "fLino", false);
fLam_35 = Fn((V _self138, int _argc139, V _a141, V _a142, V _a143, V _a144, V[] _rest140) => {
double NP_145 = 0;
V R_146 = default;
V PC_147 = default;
double L_148 = 0;
JsStrBuf s_149 = null;
JsStrBuf gr_150 = null;
JsStrBuf cat_151 = null;
JsStrBuf ends_152 = null;
JsStrBuf kn_153 = null;
JsStrBuf jn_154 = null;
V PR_155 = default;
double pi_156 = 0;
if (_self138.IsNullish) _self138 = GlobalV;
NP_145 = 22D;
R_146 = Call(rng_13, V.Undef, ((V)("lam20")));
PC_147 = Arr(((V)("#c99560")), ((V)("#d4a36c")), ((V)("#bf8b56")), ((V)("#dbad78")), ((V)("#c6915b")), ((V)("#cf9c64")));
L_148 = 0.46;
s_149 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#5a3a1e\"/>");
gr_150 = new JsStrBuf("");
cat_151 = JsStrBuf.Local("");
ends_152 = JsStrBuf.Local("");
kn_153 = JsStrBuf.Local("");
jn_154 = JsStrBuf.Local("");
PR_155 = Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis164, int _argc157, V k_163, V _a160, V _a161, V _a162, V[] _rest158) => {
V Q_165 = default;
Q_165 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("lp20").V(k_163).End())));
return NewObj(4).Put("tone", k_163).Put("lines", Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis172, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
return NewObj(4).Put("f", ((V)((0.1 + (ToNum(Call(Q_165, V.Undef)) * 0.8))))).Put("a", ((V)((0.05 + (ToNum(Call(Q_165, V.Undef)) * 0.1))))).Put("ph", ((V)((ToNum(Call(Q_165, V.Undef)) * 6D)))).Put("w", ((V)((1D + (ToNum(Call(Q_165, V.Undef)) * 2D))))).V;
}, 0, "", true))).Put("cat", (NumTruthy((ToNum(k_163) % 2D)) ? V.Null : NewObj(2).Put("f", ((V)((0.35 + (ToNum(Call(Q_165, V.Undef)) * 0.3))))).Put("y", ((V)((0.2 + (ToNum(Call(Q_165, V.Undef)) * 0.4))))).V)).Put("knot", (SEqN(k_163, 3D) ? NewObj(2).Put("f", ((V)((0.3 + (ToNum(Call(Q_165, V.Undef)) * 0.4))))).Put("y", ((V)((0.3 + (ToNum(Call(Q_165, V.Undef)) * 0.4))))).V : V.Null)).V;
return default;
}, 1, "", true));
pi_156 = 0D;
{
double i_173 = 0;
i_173 = 0D;
while (true) {
if (!((i_173 < NP_145))) break;
double u0_175 = 0;
double u1_176 = 0;
double cw_177 = 0;
double y_178 = 0;
u0_175 = (i_173 / NP_145);
u1_176 = ((i_173 + 1D) / NP_145);
cw_177 = (u1_176 - u0_175);
y_178 = (-(((i_173 * 0.37) + (ToNum(Call(R_146, V.Undef)) * 0.08)) % L_148));
jn_154.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u0_175)), ((V)(0D))), Arr(((V)(u0_175)), ((V)(1D))))));
while ((y_178 < 1D)) {
V P_179 = default;
double ya_180 = 0;
double yb_181 = 0;
P_179 = GetIdx(PR_155, (pi_156 % 4D));
ya_180 = Max(y_178, (-0.02));
yb_181 = Min((y_178 + L_148), 1.02);
pi_156++;
s_149.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(u0_175)), ((V)(ya_180))), Arr(((V)(u1_176)), ((V)(ya_180))), Arr(((V)(u1_176)), ((V)(yb_181))), Arr(((V)(u0_175)), ((V)(yb_181)))))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(PC_147, (((ToNum(GetC(P_179, "tone", ref _ic[4])) * 2D) + i_173) % 6D)), ((V)((0.96 + (ToNum(Call(R_146, V.Undef)) * 0.08)))))), "\"/>"));
InvokeC(GetC(P_179, "lines", ref _ic[9]), "forEach", ref _ic[10], Fn((V _arrowThis189, int _argc182, V g_188, V _a185, V _a186, V _a187, V[] _rest183) => {
gr_150.V(Call(crvW_30, V.Undef, Call(rep_18, V.Undef, ((V)(7D)), FnTup((V _arrowThis197, int _argc190, V j_196, V _a193, V _a194, V _a195, V[] _rest191) => {
double t_198 = 0;
t_198 = (ToNum(j_196) / 6D);
return new Tup(((V)((u0_175 + (cw_177 * Min(0.95, Max(0.05, ToNum(Add(GetC(g_188, "f", ref _ic[5]), ((V)((ToNum(GetC(g_188, "a", ref _ic[6])) * FdLibm.Sin(ToNum(Add(((V)(((t_198 * ToNum(GetC(g_188, "w", ref _ic[7]))) * 3D))), GetC(g_188, "ph", ref _ic[8]))))))))))))))), ((V)((y_178 + (t_198 * L_148)))));
return default;
}, 1, "", true))));
return default;
}, 1, "", true));
if (Truthy(GetC(P_179, "cat", ref _ic[11]))) {
double uc_199 = 0;
double yc_200 = 0;
uc_199 = (u0_175 + (cw_177 * ToNum(GetC(GetC(P_179, "cat", ref _ic[12]), "f", ref _ic[13]))));
yc_200 = (y_178 + (L_148 * ToNum(GetC(GetC(P_179, "cat", ref _ic[14]), "y", ref _ic[15]))));
{
double n_201 = 0;
n_201 = 1D;
while (true) {
if (!((n_201 <= 3D))) break;
double w_203 = 0;
double h_204 = 0;
w_203 = ((cw_177 * 0.1) * n_201);
h_204 = ((L_148 * 0.13) * n_201);
cat_151.V(Call(crvW_30, V.Undef, Arr(Arr(((V)((uc_199 - w_203))), ((V)((yc_200 + h_204)))), Arr(((V)((uc_199 - (w_203 * 0.6)))), ((V)((yc_200 + (h_204 * 0.35))))), Arr(((V)(uc_199)), ((V)(yc_200))), Arr(((V)((uc_199 + (w_203 * 0.6)))), ((V)((yc_200 + (h_204 * 0.35))))), Arr(((V)((uc_199 + w_203))), ((V)((yc_200 + h_204)))))));
n_201++;
}
}
}
if (Truthy(GetC(P_179, "knot", ref _ic[16]))) {
kn_153.V(Call(ell_32, V.Undef, ((V)((u0_175 + (cw_177 * ToNum(GetC(GetC(P_179, "knot", ref _ic[17]), "f", ref _ic[18])))))), ((V)((y_178 + (L_148 * ToNum(GetC(GetC(P_179, "knot", ref _ic[19]), "y", ref _ic[20])))))), ((V)(0.42)), ((V)(0.2)), ((V)("fill=\"#6a4222\" opacity=\"0.7\""))));
}
if ((y_178 > 0D)) {
ends_152.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u0_175)), ((V)(y_178))), Arr(((V)(u1_176)), ((V)(y_178))))));
}
y_178 = (y_178 + L_148);
}
i_173++;
}
}
s_149.S(string.Concat("<path d=\"", gr_150.Str, "\" stroke=\"#7a4c26\" stroke-width=\"0.17\" fill=\"none\" opacity=\"0.22\"/><path d=\"", cat_151.Str, "\" stroke=\"#7a4c26\" stroke-width=\"0.2\" fill=\"none\" opacity=\"0.32\"/>", kn_153.Str));
s_149.V(Call(fblot_21, V.Undef, ((V)("lam")), ((V)(16D)), Arr(((V)("#e6b884")), ((V)("#9c6a3a"))), ((V)(0.22)), ((V)(8D))));
s_149.S(string.Concat("<path d=\"", jn_154.Str, "\" stroke=\"#f3cf98\" stroke-width=\"0.14\" opacity=\"0.4\" transform=\"translate(0.24 0)\"/><path d=\"", jn_154.Str, "\" stroke=\"#5e3a1c\" stroke-width=\"0.2\" opacity=\"0.85\"/><path d=\"", ends_152.Str, "\" stroke=\"#f3cf98\" stroke-width=\"0.12\" opacity=\"0.35\" transform=\"translate(0 0.18)\"/><path d=\"", ends_152.Str, "\" stroke=\"#5e3a1c\" stroke-width=\"0.2\" opacity=\"0.85\"/>"));
s_149.V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis211, int _argc205, V _a207, V _a208, V _a209, V _a210, V[] _rest206) => {
V u_212 = default;
double y_213 = 0;
Tup p_214 = default;
double k_215 = 0;
double l_216 = 0;
double a_217 = 0;
u_212 = Call(R_146, V.Undef);
y_213 = (0.2 + (ToNum(Call(R_146, V.Undef)) * 0.8));
p_214 = CallT(W_26, V.Undef, u_212, ((V)(y_213)));
k_215 = H100(H98(y_213));
l_216 = ((1.5 + (ToNum(Call(R_146, V.Undef)) * 3D)) * k_215);
a_217 = ((ToNum(Call(R_146, V.Undef)) - 0.5) * 2.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, p_214.Get(0))), " ", ToStr(Call(f1_16, V.Undef, p_214.Get(1))), "l", ToStr(Call(f1_16, V.Undef, ((V)((l_216 * FdLibm.Cos(a_217)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((l_216 * FdLibm.Sin(a_217)) * 0.5))))), "\" stroke=\"#f7e2c0\" stroke-width=\"0.1\" opacity=\"0.45\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[21], ((V)(""))));
s_149.V(Call(refl_33, V.Undef, ((V)(0.16)), ((V)("#fff3dc"))));
return Call(FL_22, V.Undef, ((V)(s_149.Str)));
return default;
}, 0, "fLam", false);
fChev_36 = Fn((V _self218, int _argc219, V _a221, V _a222, V _a223, V _a224, V[] _rest220) => {
V R_225 = default;
V PC_226 = default;
double bu_227 = 0;
double by_228 = 0;
double ua_229 = 0;
double ub_230 = 0;
double ya_231 = 0;
double NC_232 = 0;
double cw_233 = 0;
double d_234 = 0;
double p_235 = 0;
V tone_236 = default;
JsStrBuf grain_237 = null;
JsStrBuf fleck_238 = null;
JsStrBuf joints_239 = null;
JsStrBuf s_240 = null;
JsStrBuf bb_241 = null;
JsStrBuf bj_242 = null;
JsStrBuf bg_243 = null;
JsStrBuf sb_244 = null;
JsStrBuf sj_245 = null;
JsStrBuf sg_246 = null;
if (_self218.IsNullish) _self218 = GlobalV;
R_225 = Call(rng_13, V.Undef, ((V)("chev20")));
PC_226 = Arr(((V)("#dcc6a2")), ((V)("#d0b58d")), ((V)("#e4d1b0")), ((V)("#c9ad84")), ((V)("#d7be97")), ((V)("#c2a47b")));
bu_227 = 0.024;
by_228 = 0.04;
ua_229 = (bu_227 + 0.006);
ub_230 = ((1D - bu_227) - 0.006);
ya_231 = (by_228 + 0.009);
NC_232 = 12D;
cw_233 = ((ub_230 - ua_229) / NC_232);
d_234 = (cw_233 * 1.7);
p_235 = 0.044;
tone_236 = InvokeC(PC_226, "map", ref _ic[22], Fn((V _arrowThis253, int _argc247, V _a249, V _a250, V _a251, V _a252, V[] _rest248) => {
return ((V)(""));
}, 0, "", true));
grain_237 = new JsStrBuf("");
fleck_238 = JsStrBuf.Local("");
joints_239 = JsStrBuf.Local("");
{
double c_254 = 0;
c_254 = 0D;
while (true) {
if (!((c_254 < NC_232))) break;
double u0_256 = 0;
double u1_257 = 0;
double dl_258 = 0;
double dr_259 = 0;
u0_256 = (ua_229 + (c_254 * cw_233));
u1_257 = (u0_256 + cw_233);
dl_258 = (NumTruthy((c_254 % 2D)) ? 0D : d_234);
dr_259 = (NumTruthy((c_254 % 2D)) ? d_234 : 0D);
{
double k_260 = 0;
k_260 = ((-System.Math.Ceiling((d_234 / p_235))) - 1D);
while (true) {
if (!(((ya_231 + (k_260 * p_235)) < 1.05))) break;
double y_262 = 0;
V P_263 = default;
V d0_264 = default;
y_262 = (ya_231 + (k_260 * p_235));
if ((((y_262 + d_234) + p_235) < (ya_231 - 0.01))) {
goto _cont261;
}
P_263 = Arr(Arr(((V)(u0_256)), ((V)((y_262 + dl_258)))), Arr(((V)(u1_257)), ((V)((y_262 + dr_259)))), Arr(((V)(u1_257)), ((V)(((y_262 + dr_259) + p_235)))), Arr(((V)(u0_256)), ((V)(((y_262 + dl_258) + p_235)))));
d0_264 = Call(polyW_28, V.Undef, P_263);
OpSetK(tone_236, ((V)(((double)(ToInt32((ToNum(Call(R_225, V.Undef)) * 6D)) | ToInt32(0D))))), 0, d0_264);
joints_239.V(d0_264);
InvokeC(Arr(((V)((0.28 + (ToNum(Call(R_225, V.Undef)) * 0.14)))), ((V)((0.62 + (ToNum(Call(R_225, V.Undef)) * 0.16))))), "forEach", ref _ic[23], Fn((V _arrowThis272, int _argc265, V f_271, V _a268, V _a269, V _a270, V[] _rest266) => {
double m_273 = 0;
m_273 = (((ToNum(Call(R_225, V.Undef)) - 0.5) * p_235) * 0.18);
grain_237.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u0_256)), ((V)(((y_262 + dl_258) + (p_235 * ToNum(f_271)))))), Arr(((V)((u0_256 + (cw_233 / 2D)))), ((V)((((y_262 + ((dl_258 + dr_259) / 2D)) + (p_235 * ToNum(f_271))) + m_273)))), Arr(((V)(u1_257)), ((V)(((y_262 + dr_259) + (p_235 * ToNum(f_271)))))))));
return default;
}, 1, "", true));
if (LtN(Call(R_225, V.Undef), 0.3)) {
double t0_274 = 0;
double f_275 = 0;
V at_276 = default;
t0_274 = (ToNum(Call(R_225, V.Undef)) * 0.7);
f_275 = (0.35 + (ToNum(Call(R_225, V.Undef)) * 0.3));
at_276 = FnTup((V _arrowThis284, int _argc277, V t_283, V _a280, V _a281, V _a282, V[] _rest278) => {
return new Tup(((V)((u0_256 + (cw_233 * ToNum(t_283))))), ((V)((((y_262 + dl_258) + ((dr_259 - dl_258) * ToNum(t_283))) + (p_235 * f_275)))));
}, 1, "", true);
fleck_238.V(Call(lineW_29, V.Undef, Arr(Call(at_276, V.Undef, ((V)(t0_274))), Call(at_276, V.Undef, ((V)(((t0_274 + 0.12) + (ToNum(Call(R_225, V.Undef)) * 0.1))))))));
}
_cont261: ;
k_260++;
}
}
c_254++;
}
}
s_240 = new JsStrBuf(string.Concat(string.Concat("<defs><clipPath id=\"cvf\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(ua_229)), ((V)(ya_231))), Arr(((V)(ub_230)), ((V)(ya_231))), Arr(((V)(ub_230)), ((V)(1.05))), Arr(((V)(ua_229)), ((V)(1.05)))))), "\"/></clipPath><clipPath id=\"cvb\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.02)))), Arr(((V)(1D)), ((V)((-0.02)))), Arr(((V)((1D - bu_227))), ((V)(by_228))), Arr(((V)(bu_227)), ((V)(by_228)))))), "\"/></clipPath>"), string.Concat("<clipPath id=\"cvl\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.02)))), Arr(((V)(bu_227)), ((V)(by_228))), Arr(((V)(bu_227)), ((V)(1.05))), Arr(((V)(0D)), ((V)(1.05)))))), "\"/></clipPath><clipPath id=\"cvr\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(1D)), ((V)((-0.02)))), Arr(((V)(1D)), ((V)(1.05))), Arr(((V)((1D - bu_227))), ((V)(1.05))), Arr(((V)((1D - bu_227))), ((V)(by_228)))))), "\"/></clipPath></defs><rect width=\"80\" height=\"56\" fill=\"#5e3f24\"/>")));
s_240.S(string.Concat("<g clip-path=\"url(#cvf)\">", ToStr(InvokeC(InvokeC(tone_236, "map", ref _ic[24], Fn((V _arrowThis293, int _argc285, V t_291, V i_292, V _a289, V _a290, V[] _rest286) => {
return ((V)(string.Concat("<path d=\"", ToStr(t_291), "\" fill=\"", ToStr(GetK(PC_226, i_292)), "\"/>")));
}, 2, "", true)), "join", ref _ic[25], ((V)("")))), "<path d=\"", grain_237.Str, "\" stroke=\"#9a7a52\" stroke-width=\"0.14\" fill=\"none\" opacity=\"0.4\"/><path d=\"", fleck_238.Str, "\" stroke=\"#8a6a44\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.45\"/>")).S(string.Concat("<path d=\"", joints_239.Str, "\" fill=\"none\" stroke=\"#8c6c48\" stroke-width=\"0.18\" opacity=\"0.85\"/></g>"));
bb_241 = JsStrBuf.Local("");
bj_242 = JsStrBuf.Local("");
bg_243 = JsStrBuf.Local("");
{
double u_294 = 0;
double n_295 = 0;
u_294 = (-0.05);
n_295 = 0D;
while (true) {
if (!((u_294 < 1D))) break;
bb_241.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(u_294)), ((V)((-0.02)))), Arr(((V)((u_294 + 0.11))), ((V)((-0.02)))), Arr(((V)((u_294 + 0.11))), ((V)(by_228))), Arr(((V)(u_294)), ((V)(by_228)))))), "\" fill=\"", ToStr(GetIdx(PC_226, (((n_295 * 2D) + 1D) % 6D))), "\"/>"));
bj_242.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(u_294)), ((V)((-0.02)))), Arr(((V)(u_294)), ((V)(by_228))))));
u_294 = (u_294 + 0.11);
n_295++;
}
}
bg_243.V(Add(Call(lineW_29, V.Undef, Arr(Arr(((V)(0D)), ((V)((by_228 * 0.35)))), Arr(((V)(1D)), ((V)((by_228 * 0.35)))))), Call(lineW_29, V.Undef, Arr(Arr(((V)(0D)), ((V)((by_228 * 0.7)))), Arr(((V)(1D)), ((V)((by_228 * 0.7))))))));
sb_244 = new JsStrBuf("");
sj_245 = new JsStrBuf("");
sg_246 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(0D)), ((V)(bu_227))), Arr(((V)((1D - bu_227))), ((V)(1D)))), "forEach", ref _ic[26], Fn((V _arrowThis309, int _argc297, V _a299, V side_303, V _a301, V _a302, V[] _rest298) => {
V a_306 = default;
V b_308 = default;
{ V _t304 = ListOf(_a299);
{ V _t305 = GetIdx(_t304, 0D);
a_306 = _t305; }
{ V _t307 = GetIdx(_t304, 1D);
b_308 = _t307; }
}
{
double y_310 = 0;
double n_311 = 0;
y_310 = ((-0.1) + (ToNum(side_303) * 0.07));
n_311 = 0D;
while (true) {
if (!((y_310 < 1.05))) break;
sb_244.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(a_306, ((V)(y_310))), Arr(b_308, ((V)(y_310))), Arr(b_308, ((V)((y_310 + 0.2)))), Arr(a_306, ((V)((y_310 + 0.2))))))), "\" fill=\"", ToStr(GetIdx(PC_226, (ToNum(Add(((V)((n_311 * 3D))), side_303)) % 6D))), "\"/>"));
sj_245.V(Call(lineW_29, V.Undef, Arr(Arr(a_306, ((V)(y_310))), Arr(b_308, ((V)(y_310))))));
y_310 = (y_310 + 0.2);
n_311++;
}
}
sg_246.V(Call(lineW_29, V.Undef, Arr(Arr(Add(a_306, ((V)(((ToNum(b_308) - ToNum(a_306)) * 0.4)))), ((V)(0D))), Arr(Add(a_306, ((V)(((ToNum(b_308) - ToNum(a_306)) * 0.4)))), ((V)(1.05))))));
return default;
}, 2, "", true));
s_240.S(string.Concat("<g clip-path=\"url(#cvb)\">", bb_241.Str, "<path d=\"", bg_243.Str, "\" stroke=\"#9a7a52\" stroke-width=\"0.14\" opacity=\"0.4\" fill=\"none\"/><path d=\"", bj_242.Str, "\" stroke=\"#8c6c48\" stroke-width=\"0.18\"/></g>"));
InvokeC(Arr(((V)("cvl")), ((V)("cvr"))), "forEach", ref _ic[27], Fn((V _arrowThis320, int _argc313, V c_319, V _a316, V _a317, V _a318, V[] _rest314) => {
return ((V)(s_240.S(string.Concat("<g clip-path=\"url(#", ToStr(c_319), ")\">", sb_244.Str, "<path d=\"", sg_246.Str, "\" stroke=\"#9a7a52\" stroke-width=\"0.14\" opacity=\"0.4\" fill=\"none\"/><path d=\"", sj_245.Str, "\" stroke=\"#8c6c48\" stroke-width=\"0.18\"/></g>")).Str));
}, 1, "", true));
s_240.S(string.Concat("<path d=\"", ToStr(Call(lineW_29, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.02)))), Arr(((V)(bu_227)), ((V)(by_228))), Arr(((V)(bu_227)), ((V)(1.05)))))), "M", ToStr(Call(WP_27, V.Undef, ((V)(1D)), ((V)((-0.02))))), "L", ToStr(Call(WP_27, V.Undef, ((V)((1D - bu_227))), ((V)(by_228)))), "L", ToStr(Call(WP_27, V.Undef, ((V)((1D - bu_227))), ((V)(1.05)))), "\" stroke=\"#8c6c48\" stroke-width=\"0.18\" fill=\"none\"/>"));
s_240.V(Add(Call(fblot_21, V.Undef, ((V)("chev")), ((V)(18D)), Arr(((V)("#f2e4c8")), ((V)("#b8986c"))), ((V)(0.2)), ((V)(8D))), Call(refl_33, V.Undef, ((V)(0.12)), ((V)("#fff8e8")))));
return Call(FL_22, V.Undef, ((V)(s_240.Str)));
return default;
}, 0, "fChev", false);
fTerr_37 = Fn((V _self321, int _argc322, V _a324, V _a325, V _a326, V _a327, V[] _rest323) => {
V R_328 = default;
V CH_329 = default;
V tot_330 = default;
V dd_331 = default;
JsStrBuf s_332 = null;
double TW_333 = 0;
double TH_334 = 0;
V fine_335 = default;
JsStrBuf pat_336 = null;
JsStrBuf bandS_337 = null;
V loop_338 = default;
JsStrBuf br_339 = null;
if (_self321.IsNullish) _self321 = GlobalV;
R_328 = Call(rng_13, V.Undef, ((V)("terr20")));
CH_329 = Arr(Arr(((V)("#9b9a95")), ((V)(25D))), Arr(((V)("#fbf8f2")), ((V)(18D))), Arr(((V)("#c76f4c")), ((V)(14D))), Arr(((V)("#93a88c")), ((V)(12D))), Arr(((V)("#e2b39f")), ((V)(12D))), Arr(((V)("#3f3e42")), ((V)(10D))), Arr(((V)("#d6a647")), ((V)(3D))), Arr(((V)("#b9c3c9")), ((V)(6D))));
tot_330 = InvokeC(CH_329, "reduce", ref _ic[28], Fn((V _arrowThis348, int _argc340, V a_346, V c_347, V _a344, V _a345, V[] _rest341) => {
return Add(a_346, GetIdx(c_347, 1D));
}, 2, "", true), ((V)(0D)));
dd_331 = InvokeC(CH_329, "map", ref _ic[29], Fn((V _arrowThis355, int _argc349, V _a351, V _a352, V _a353, V _a354, V[] _rest350) => {
return ((V)(""));
}, 0, "", true));
s_332 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs><radialGradient id=\"t20h\" cx=\"50%\" cy=\"62%\" r=\"65%\"><stop offset=\"0\" stop-color=\"#ff9a4a\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#ff9a4a\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"80\" height=\"56\" fill=\"#ece6da\"/>").V(Call(fblot_21, V.Undef, ((V)("terr")), ((V)(26D)), Arr(((V)("#f4efe5")), ((V)("#ddd4c4")), ((V)("#ebe3d2"))), ((V)(0.5)), ((V)(8D)))).End());
TW_333 = 20D;
TH_334 = 14D;
fine_335 = Arr(((V)("")), ((V)("")));
{
double i_356 = 0;
i_356 = 0D;
while (true) {
if (!((i_356 < 520D))) break;
double x_358 = 0;
double y_359 = 0;
double z_360 = 0;
x_358 = (ToNum(Call(R_328, V.Undef)) * TW_333);
y_359 = (ToNum(Call(R_328, V.Undef)) * TH_334);
z_360 = (0.12 + (ToNum(Call(R_328, V.Undef)) * 0.1));
OpSetK(fine_335, ((V)((i_356 % 2D))), 0, ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)(x_358)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(y_359)))), "h", ToStr(Call(f1_16, V.Undef, ((V)(z_360)))), "v", ToStr(Call(f1_16, V.Undef, ((V)((z_360 * 0.8))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((-z_360))))), "Z"))));
i_356++;
}
}
{
double i_361 = 0;
i_361 = 0D;
while (true) {
if (!((i_361 < 300D))) break;
double q_363 = 0;
double c_364 = 0;
V z_365 = default;
double r_366 = 0;
double x_367 = 0;
double y_368 = 0;
double n_369 = 0;
double a0_370 = 0;
q_363 = (ToNum(Call(R_328, V.Undef)) * ToNum(tot_330));
c_364 = 0D;
while (Gt(((V)(q_363)), GetIdx(GetIdx(CH_329, c_364), 1D))) {
q_363 = (q_363 - ToNum(GetIdx(GetIdx(CH_329, c_364), 1D)));
c_364++;
}
z_365 = Call(R_328, V.Undef);
r_366 = (LtN(z_365, 0.14) ? (0.5 + (ToNum(Call(R_328, V.Undef)) * 0.3)) : (LtN(z_365, 0.5) ? (0.3 + (ToNum(Call(R_328, V.Undef)) * 0.2)) : (0.15 + (ToNum(Call(R_328, V.Undef)) * 0.15))));
x_367 = (r_366 + (ToNum(Call(R_328, V.Undef)) * (TW_333 - (2D * r_366))));
y_368 = (r_366 + (ToNum(Call(R_328, V.Undef)) * (TH_334 - (2D * r_366))));
n_369 = (5D + ((double)(ToInt32((ToNum(Call(R_328, V.Undef)) * 2D)) | ToInt32(0D))));
a0_370 = (ToNum(Call(R_328, V.Undef)) * 6.3);
OpSetK(dd_331, ((V)(c_364)), 0, ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(n_369)), Fn((V _arrowThis378, int _argc371, V j_377, V _a374, V _a375, V _a376, V[] _rest372) => {
double a_379 = 0;
double rr_380 = 0;
a_379 = ((a0_370 + (((ToNum(j_377) * 2D) * PI_11) / n_369)) + ((ToNum(Call(R_328, V.Undef)) - 0.5) * 0.8));
rr_380 = (r_366 * (0.6 + (ToNum(Call(R_328, V.Undef)) * 0.5)));
return ((V)(JsStrBuf.Begin().S((Truthy(j_377) ? "L" : "M")).V(Call(f1_16, V.Undef, ((V)((x_367 + (rr_380 * FdLibm.Cos(a_379))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((y_368 + (rr_380 * FdLibm.Sin(a_379))))))).End()));
return default;
}, 1, "", true)), "join", ref _ic[30], ((V)("")))).S("Z").End())));
i_361++;
}
}
pat_336 = JsStrBuf.Local(string.Concat("<g id=\"tzc\"><path d=\"", ToStr(GetIdx(fine_335, 0D)), "\" fill=\"#a9a59c\" opacity=\"0.6\"/><path d=\"", ToStr(GetIdx(fine_335, 1D)), "\" fill=\"#d9a88e\" opacity=\"0.5\"/>", ToStr(InvokeC(InvokeC(dd_331, "map", ref _ic[31], Fn((V _arrowThis389, int _argc381, V d_387, V i_388, V _a385, V _a386, V[] _rest382) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_387), "\" fill=\"", ToStr(GetIdx(GetK(CH_329, i_388), 0D)), "\"/>")));
}, 2, "", true)), "join", ref _ic[32], ((V)("")))), "</g>"));
bandS_337 = JsStrBuf.Local("");
{
double b_390 = 0;
b_390 = 0D;
while (true) {
if (!((b_390 < 10D))) break;
double y0_392 = 0;
double y1_393 = 0;
double vm_394 = 0;
double k_395 = 0;
double sq_396 = 0;
y0_392 = (b_390 / 10D);
y1_393 = ((b_390 + 1D) / 10D);
vm_394 = H98(((y0_392 + y1_393) / 2D));
k_395 = (H100(vm_394) * 0.95);
sq_396 = (0.55 + (0.2 * vm_394));
pat_336.S(string.Concat("<pattern id=\"tz", NumStr(b_390), "\" width=\"", NumStr(TW_333), "\" height=\"", NumStr(TH_334), "\" patternUnits=\"userSpaceOnUse\" patternTransform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((b_390 * 7.3))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((b_390 * 3.1))))), ") scale(", ToStr(Call(n4_17, V.Undef, ((V)(k_395)))), " ", ToStr(Call(n4_17, V.Undef, ((V)((k_395 * sq_396))))), ")\"><use href=\"#tzc\"/></pattern>"));
bandS_337.S(string.Concat("<path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)((-0.03))), ((V)((y0_392 - 0.002)))), Arr(((V)(1.03)), ((V)((y0_392 - 0.002)))), Arr(((V)(1.03)), ((V)(((b_390 == 9D) ? 1.05 : y1_393)))), Arr(((V)((-0.03))), ((V)(((b_390 == 9D) ? 1.05 : y1_393))))))), "\" fill=\"url(#tz", NumStr(b_390), ")\"/>"));
b_390++;
}
}
s_332.S(string.Concat("<defs>", pat_336.Str, "</defs>", bandS_337.Str));
loop_338 = Arr();
{
double j_397 = 0;
double y_398 = 0;
j_397 = 0D;
y_398 = 0.08;
while (true) {
if (!((y_398 < 1.02))) break;
double a_400 = 0;
double b_401 = 0;
a_400 = (NumTruthy((j_397 % 2D)) ? 0.94 : 0.06);
b_401 = (NumTruthy((j_397 % 2D)) ? 0.06 : 0.94);
InvokeC(loop_338, "push", ref _ic[33], Arr(((V)(a_400)), ((V)(y_398))), Arr(((V)(b_401)), ((V)(y_398))), Arr(((V)(b_401)), ((V)((y_398 + 0.065)))));
j_397++;
y_398 = (y_398 + 0.13);
}
}
s_332.S(string.Concat("<path d=\"", ToStr(TR_23), "\" fill=\"url(#t20h)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.35;1;0.35")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(Call(crvW_30, V.Undef, loop_338)), "\" stroke=\"#ff8a3a\" stroke-width=\"2.6\" fill=\"none\" opacity=\"0.04\" filter=\"url(#fb3)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.03;0.13;0.03")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"));
br_339 = new JsStrBuf("");
InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "forEach", ref _ic[34], Fn((V _arrowThis409, int _argc402, V u_408, V _a405, V _a406, V _a407, V[] _rest403) => {
return ((V)(br_339.V(Call(lineW_29, V.Undef, Arr(Arr(u_408, ((V)(0D))), Arr(u_408, ((V)(1.02)))))).Str));
}, 1, "", true));
InvokeC(Arr(((V)((1D / 3D))), ((V)((2D / 3D)))), "forEach", ref _ic[35], Fn((V _arrowThis417, int _argc410, V y_416, V _a413, V _a414, V _a415, V[] _rest411) => {
return ((V)(br_339.V(Call(lineW_29, V.Undef, Arr(Arr(((V)(0D)), y_416), Arr(((V)(1D)), y_416)))).Str));
}, 1, "", true));
s_332.S(string.Concat("<path d=\"", br_339.Str, "\" stroke=\"#9a7024\" stroke-width=\"0.48\" fill=\"none\"/><path d=\"", br_339.Str, "\" stroke=\"#e8c472\" stroke-width=\"0.22\" fill=\"none\"/><path d=\"", br_339.Str, "\" stroke=\"#fff0b8\" stroke-width=\"0.1\" fill=\"none\" transform=\"translate(-0.08 -0.1)\"/>"));
s_332.V(Call(refl_33, V.Undef, ((V)(0.3))));
return Call(FL_22, V.Undef, ((V)(s_332.Str)));
return default;
}, 0, "fTerr", false);
fOnyx_38 = Fn((V _self418, int _argc419, V _a421, V _a422, V _a423, V _a424, V[] _rest420) => {
V R_425 = default;
V BC_426 = default;
JsStrBuf s_427 = null;
JsStrBuf bands_428 = null;
JsStrBuf lines_429 = null;
V band_430 = default;
V vein_431 = default;
V walk_432 = default;
if (_self418.IsNullish) _self418 = GlobalV;
R_425 = Call(rng_13, V.Undef, ((V)("onyx20")));
BC_426 = Arr(((V)("#f6e2b4")), ((V)("#d9a85e")), ((V)("#f2d49a")), ((V)("#c98f48")), ((V)("#fbefd2")), ((V)("#e3b56c")), ((V)("#b8783a")));
s_427 = new JsStrBuf("<defs><radialGradient id=\"ox20\" cx=\"50%\" cy=\"62%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#ffe0a0\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe0a0\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"80\" height=\"56\" fill=\"#e3bb78\"/>");
bands_428 = JsStrBuf.Local("<g filter=\"url(#fb2)\">");
lines_429 = JsStrBuf.Local("");
band_430 = Fn((V _arrowThis443, int _argc433, V c_439, V ph_440, V ph2_441, V o_442, V[] _rest434) => {
return Call(rep_18, V.Undef, ((V)(13D)), FnTup((V _arrowThis451, int _argc444, V j_450, V _a447, V _a448, V _a449, V[] _rest445) => {
double x_452 = 0;
x_452 = ((-0.05) + (ToNum(j_450) * 0.1));
return new Tup(((V)(x_452)), Add(((V)((((ToNum(Add(c_439, ((V)((0.42 * x_452))))) - ((0.18 * x_452) * x_452)) + (0.035 * FdLibm.Sin(ToNum(Add(((V)((((2D * PI_11) * 1.2) * x_452))), ph_440))))) + (0.015 * FdLibm.Sin(ToNum(Add(((V)((((2D * PI_11) * 3.3) * x_452))), ph2_441))))))), (o_442 is var _t453 && Truthy(_t453) ? _t453 : ((V)(0D)))));
return default;
}, 1, "", true));
}, 4, "", true);
{
double c_454 = 0;
c_454 = (-0.6);
while (true) {
if (!((c_454 < 1.25))) break;
double ph_456 = 0;
double ph2_457 = 0;
V d_458 = default;
ph_456 = (ToNum(Call(R_425, V.Undef)) * 6D);
ph2_457 = (ToNum(Call(R_425, V.Undef)) * 6D);
d_458 = Call(crvW_30, V.Undef, Call(band_430, V.Undef, ((V)(c_454)), ((V)(ph_456)), ((V)(ph2_457))));
bands_428.S(string.Concat("<path d=\"", ToStr(d_458), "\" stroke=\"", ToStr(GetIdx(BC_426, ((double)(ToInt32((ToNum(Call(R_425, V.Undef)) * ToNum(GetC(BC_426, "length", ref _ic[36])))) | ToInt32(0D))))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D + (ToNum(Call(R_425, V.Undef)) * 3.4)))))), "\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_425, V.Undef)) * 0.4)))))), "\"/>"));
if (LtN(Call(R_425, V.Undef), 0.6)) {
V o_459 = default;
V w_460 = default;
o_459 = (LtN(Call(R_425, V.Undef), 0.5) ? V.True : V.False);
w_460 = Call(f1_16, V.Undef, ((V)((0.08 + (ToNum(Call(R_425, V.Undef)) * 0.12)))));
lines_429.S(string.Concat("<path d=\"", ToStr(d_458), "\" stroke=\"", (Truthy(o_459) ? "#9a5e26" : "#fff6e2"), "\" stroke-width=\"", ToStr(w_460), "\" fill=\"none\" opacity=\"0.5\"/>"));
if (LtN(Call(R_425, V.Undef), 0.5)) {
lines_429.S(string.Concat("<path d=\"", ToStr(Call(crvW_30, V.Undef, Call(band_430, V.Undef, ((V)(c_454)), ((V)(ph_456)), ((V)(ph2_457)), ((V)(0.006))))), "\" stroke=\"", (Truthy(o_459) ? "#9a5e26" : "#fff6e2"), "\" stroke-width=\"", ToStr(w_460), "\" fill=\"none\" opacity=\"0.35\"/>"));
}
}
c_454 = (c_454 + (0.04 + (ToNum(Call(R_425, V.Undef)) * 0.05)));
}
}
s_427.S(bands_428.Str).S("</g>").S(string.Concat("<g filter=\"url(#fb3)\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis467, int _argc461, V _a463, V _a464, V _a465, V _a466, V[] _rest462) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(crvW_30, V.Undef, Call(band_430, V.Undef, ((V)(((ToNum(Call(R_425, V.Undef)) * 1.1) - 0.2))), ((V)((ToNum(Call(R_425, V.Undef)) * 6D))), ((V)((ToNum(Call(R_425, V.Undef)) * 6D)))))), "\" stroke=\"#a4602a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((4D + (ToNum(Call(R_425, V.Undef)) * 4D)))))), "\" fill=\"none\" opacity=\"0.28\"/>")));
}, 0, "", true)), "join", ref _ic[37], ((V)("")))), "</g>")).S(lines_429.Str).V(Call(fblot_21, V.Undef, ((V)("onyx")), ((V)(20D)), Arr(((V)("#fff6e2")), ((V)("#f9e0a8")), ((V)("#c98a44"))), ((V)(0.36)), ((V)(7D))));
s_427.S(string.Concat("<path d=\"", ToStr(TR_23), "\" fill=\"url(#ox20)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;1;0.45")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"));
vein_431 = Fn((V _arrowThis477, int _argc468, V pts_474, V i_475, V w_476, V _a473, V[] _rest469) => {
V d_478 = default;
d_478 = Call(lineW_29, V.Undef, pts_474);
return ((V)(string.Concat(string.Concat("<path d=\"", ToStr(d_478), "\" stroke=\"#ffc94a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(w_476)))))), "\" fill=\"none\" opacity=\"0.3\" stroke-linejoin=\"round\" filter=\"url(#fb2)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.15;0.55;0.15")), ((V)(4D)), ((V)(((-ToNum(i_475)) * 0.9))), Call(SPL_15, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(d_478), "\" stroke=\"#a8761f\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.32 * ToNum(w_476)))))), "\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_478), "\" stroke=\"#ffe08a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.15 * ToNum(w_476)))))), "\" fill=\"none\" stroke-linejoin=\"round\"/>"), string.Concat("<path d=\"", ToStr(d_478), "\" pathLength=\"100\" stroke=\"#fff3c0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(w_476)))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"2.5 97.5\" fill=\"none\" filter=\"url(#fb1)\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-100\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)((6D + (ToNum(i_475) * 0.8)))))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(i_475)) * 1.7))))), "s\" repeatCount=\"indefinite\"/></path>"))));
return default;
}, 3, "", true);
walk_432 = Fn((V _arrowThis491, int _argc479, V u_485, V y_486, V y1_487, V du_488, V[] _rest480) => {
V pts_492 = default;
V jit_489 = default;
V st_490 = default;
jit_489 = (_argc479 > 4 ? _rest480[0] : V.Undef);
st_490 = (_argc479 > 5 ? _rest480[1] : V.Undef);
pts_492 = Arr(Arr(u_485, y_486));
while (Lt(y_486, y1_487)) {
y_486 = Add(y_486, ((V)((ToNum(st_490) * ToNum(Add(((V)(0.5)), Call(R_425, V.Undef)))))));
u_485 = Add(u_485, Add(((V)(((ToNum(Call(R_425, V.Undef)) - 0.5) * ToNum(jit_489)))), du_488));
InvokeC(pts_492, "push", ref _ic[38], Arr(u_485, y_486));
}
return pts_492;
return default;
}, 6, "", true);
InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.02))), Arr(((V)(0.52)), ((V)((-0.03)))), Arr(((V)(0.83)), ((V)(0.01)))), "forEach", ref _ic[40], Fn((V _arrowThis505, int _argc493, V _a495, V k_499, V _a497, V _a498, V[] _rest494) => {
V pts_506 = default;
V u0_502 = default;
V du_504 = default;
{ V _t500 = ListOf(_a495);
{ V _t501 = GetIdx(_t500, 0D);
u0_502 = _t501; }
{ V _t503 = GetIdx(_t500, 1D);
du_504 = _t503; }
}
pts_506 = Call(walk_432, V.Undef, u0_502, ((V)((-0.06))), ((V)(1.05)), ((V)((ToNum(du_504) * 0.3))), ((V)(0.035)), ((V)(0.035)));
s_427.V(Call(vein_431, V.Undef, pts_506, k_499, ((V)(1D))));
Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis514, int _argc507, V j_513, V _a510, V _a511, V _a512, V[] _rest508) => {
V q_515 = default;
q_515 = GetIdx(pts_506, (3D + ((double)(ToInt32((ToNum(Call(R_425, V.Undef)) * (ToNum(GetC(pts_506, "length", ref _ic[39])) - 6D))) | ToInt32(0D)))));
s_427.V(Call(vein_431, V.Undef, Call(walk_432, V.Undef, GetIdx(q_515, 0D), GetIdx(q_515, 1D), Add(Add(GetIdx(q_515, 1D), ((V)(0.1))), ((V)((ToNum(Call(R_425, V.Undef)) * 0.12)))), ((V)(((LtN(Call(R_425, V.Undef), 0.5) ? (-1D) : 1D) * 0.012))), ((V)(0.025)), ((V)(0.025))), Add(Add(((V)((ToNum(k_499) * 3D))), j_513), ((V)(3D))), ((V)(0.6))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
s_427.V(Call(refl_33, V.Undef, ((V)(0.24)), ((V)("#fff8e4"))));
return Call(FL_22, V.Undef, ((V)(s_427.Str)));
return default;
}, 0, "fOnyx", false);
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[41]);
X_9 = GetC(G("window"), "House3D", ref _ic[42]);
if (!(Truthy((((((RD_8 is var _t516 && !Truthy(_t516) ? _t516 : GetC(RD_8, "PLUS19", ref _ic[43])) is var _t517 && !Truthy(_t517) ? _t517 : GetC(RD_8, "H13", ref _ic[44])) is var _t518 && !Truthy(_t518) ? _t518 : GetC(RD_8, "H10", ref _ic[45])) is var _t519 && !Truthy(_t519) ? _t519 : X_9) is var _t520 && !Truthy(_t520) ? _t520 : GetC(X_9, "K", ref _ic[46]))))) {
Call(G("setTimeout"), V.Undef, boot_521.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS20", ref _ic[47]))) {
return default;
}
shade_10 = GetC(GetC(X_9, "K", ref _ic[48]), "shade", ref _ic[49]);
PI_11 = System.Math.PI;
H_12 = GetC(RD_8, "H10", ref _ic[50]);
{ V _t522 = H_12;
if (_t522.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t522));
{ V _t523 = Get(_t522, "rng");
rng_13 = _t523; }
{ V _t524 = Get(_t522, "an");
an_14 = _t524; }
{ V _t525 = Get(_t522, "SPL");
SPL_15 = _t525; }
{ V _t526 = Get(_t522, "f1");
f1_16 = _t526; }
{ V _t527 = Get(_t522, "n4");
n4_17 = _t527; }
{ V _t528 = Get(_t522, "rep");
rep_18 = _t528; } }
{ V _t529 = GetC(RD_8, "H13", ref _ic[51]);
if (_t529.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t529));
{ V _t530 = Get(_t529, "px");
px_19 = _t530; }
{ V _t531 = Get(_t529, "crv");
crv_20 = _t531; }
{ V _t532 = Get(_t529, "fblot");
fblot_21 = _t532; }
{ V _t533 = Get(_t529, "FL");
FL_22 = _t533; } }
TR_23 = ((V)("M14 0H66L80 56H0Z"));
wk_24 = Fn((V _arrowThis540, int _argc534, V v_101, V _a537, V _a538, V _a539, V[] _rest535) => {
return ((V)(((52D + (28D * ToNum(v_101))) / 80D)));
}, 1, "", true);
gv_25 = Fn((V _arrowThis547, int _argc541, V t_99, V _a544, V _a545, V _a546, V[] _rest542) => {
return ((V)((ToNum(t_99) * (0.7 + (0.3 * ToNum(t_99))))));
}, 1, "", true);
W_26 = Fn((V _arrowThis556, int _argc548, V u_554, V y_555, V _a552, V _a553, V[] _rest549) => {
return Call(px_19, V.Undef, u_554, ((V)(H98(ToNum(y_555)))));
}, 2, "", true);
WP_27 = Fn((V _arrowThis565, int _argc557, V u_563, V y_564, V _a561, V _a562, V[] _rest558) => {
Tup p_566 = default;
p_566 = CallT(W_26, V.Undef, u_563, y_564);
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, p_566.Get(0))).S(" ").V(Call(f1_16, V.Undef, p_566.Get(1))).End()));
return default;
}, 2, "", true);
polyW_28 = Fn((V _arrowThis574, int _argc567, V pts_573, V _a570, V _a571, V _a572, V[] _rest568) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_573, "map", ref _ic[52], Fn((V _arrowThis586, int _argc575, V _a577, V _a578, V _a579, V _a580, V[] _rest576) => {
V u_583 = default;
V y_585 = default;
{ V _t581 = ListOf(_a577);
{ V _t582 = GetIdx(_t581, 0D);
u_583 = _t582; }
{ V _t584 = GetIdx(_t581, 1D);
y_585 = _t584; }
}
return Call(WP_27, V.Undef, u_583, y_585);
}, 1, "", true)), "join", ref _ic[53], ((V)("L")))).S("Z").End()));
}, 1, "", true);
lineW_29 = Fn((V _arrowThis594, int _argc587, V pts_593, V _a590, V _a591, V _a592, V[] _rest588) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_593, "map", ref _ic[54], Fn((V _arrowThis606, int _argc595, V _a597, V _a598, V _a599, V _a600, V[] _rest596) => {
V u_603 = default;
V y_605 = default;
{ V _t601 = ListOf(_a597);
{ V _t602 = GetIdx(_t601, 0D);
u_603 = _t602; }
{ V _t604 = GetIdx(_t601, 1D);
y_605 = _t604; }
}
return Call(WP_27, V.Undef, u_603, y_605);
}, 1, "", true)), "join", ref _ic[55], ((V)("L")))).End()));
}, 1, "", true);
crvW_30 = Fn((V _arrowThis614, int _argc607, V pts_613, V _a610, V _a611, V _a612, V[] _rest608) => {
return Call(crv_20, V.Undef, InvokeC(pts_613, "map", ref _ic[56], FnTup((V _arrowThis626, int _argc615, V _a617, V _a618, V _a619, V _a620, V[] _rest616) => {
V u_623 = default;
V y_625 = default;
{ V _t621 = ListOf(_a617);
{ V _t622 = GetIdx(_t621, 0D);
u_623 = _t622; }
{ V _t624 = GetIdx(_t621, 1D);
y_625 = _t624; }
}
return new Tup(u_623, ((V)(H98(ToNum(y_625)))));
}, 1, "", true)));
}, 1, "", true);
chip_31 = Fn((V _arrowThis638, int _argc627, V R_633, V u_634, V y_635, V r_636, V[] _rest628) => {
Tup p_639 = default;
double v_640 = 0;
double k_641 = 0;
double sq_642 = 0;
double a0_643 = 0;
JsStrBuf d_644 = null;
V n_637 = default;
n_637 = (_argc627 > 4 ? _rest628[0] : V.Undef);
p_639 = CallT(W_26, V.Undef, u_634, y_635);
v_640 = H98(ToNum(y_635));
k_641 = (ToNum(r_636) * H100(v_640));
sq_642 = (0.5 + (0.2 * v_640));
a0_643 = (ToNum(Call(R_633, V.Undef)) * 6.3);
d_644 = JsStrBuf.Local("");
{
double i_645 = 0;
i_645 = 0D;
while (true) {
if (!(Lt(((V)(i_645)), n_637))) break;
double a_647 = 0;
double rr_648 = 0;
a_647 = ((a0_643 + (((i_645 * 2D) * PI_11) / ToNum(n_637))) + ((ToNum(Call(R_633, V.Undef)) - 0.5) * 0.8));
rr_648 = (k_641 * (0.6 + (ToNum(Call(R_633, V.Undef)) * 0.55)));
d_644.S((NumTruthy(i_645) ? "L" : "M")).V(Call(f1_16, V.Undef, Add(p_639.Get(0), ((V)((rr_648 * FdLibm.Cos(a_647))))))).S(" ").V(Call(f1_16, V.Undef, Add(p_639.Get(1), ((V)(((rr_648 * FdLibm.Sin(a_647)) * sq_642))))));
i_645++;
}
}
return ((V)(string.Concat(d_644.Str, "Z")));
return default;
}, 5, "", true);
ell_32 = Fn((V _arrowThis660, int _argc649, V u_655, V y_656, V rx_657, V ry_658, V[] _rest650) => {
Tup p_661 = default;
double k_662 = 0;
V ex_659 = default;
ex_659 = (_argc649 > 4 ? _rest650[0] : V.Undef);
p_661 = CallT(W_26, V.Undef, u_655, y_656);
k_662 = H100(H98(ToNum(y_656)));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, p_661.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_661.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(rx_657) * k_662))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(ry_658) * k_662))))), "\" ", ToStr(ex_659), "/>")));
return default;
}, 5, "", true);
refl_33 = Fn((V _arrowThis671, int _argc663, V op_669, V col_670, V _a667, V _a668, V[] _rest664) => {
return ((V)(string.Concat("<g filter=\"url(#fb3)\"><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.17)), ((V)(0D))), Arr(((V)(0.33)), ((V)(0D))), Arr(((V)(0.37)), ((V)(0.5))), Arr(((V)(0.14)), ((V)(0.5)))))), "\" fill=\"", ToStr((col_670 is var _t672 && Truthy(_t672) ? _t672 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(op_669), "\"/><path d=\"", ToStr(Call(polyW_28, V.Undef, Arr(Arr(((V)(0.2)), ((V)(0D))), Arr(((V)(0.3)), ((V)(0D))), Arr(((V)(0.32)), ((V)(0.3))), Arr(((V)(0.18)), ((V)(0.3)))))), "\" fill=\"", ToStr((col_670 is var _t673 && Truthy(_t673) ? _t673 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(op_669) * 0.8))))), "\"/>", ToStr(Call(ell_32, V.Undef, ((V)(0.55)), ((V)(0.22)), ((V)(7D)), ((V)(2D)), ((V)(string.Concat("fill=\"", ToStr((col_670 is var _t674 && Truthy(_t674) ? _t674 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(op_669) * 0.7))))), "\""))))), "</g>")));
}, 2, "", true);
FLOOR20_39 = NewObj(5).Put("lino", fLino_34).Put("lam", fLam_35).Put("chev", fChev_36).Put("terr", fTerr_37).Put("onyx", fOnyx_38).V;
MEMO_40 = NewObj(0).V;
draw19_41 = GetC(RD_8, "draw", ref _ic[57]);
Set(RD_8, "draw", Fn((V _arrowThis683, int _argc675, V r_681, V o_682, V _a679, V _a680, V[] _rest676) => {
V res_684 = default;
res_684 = Call(draw19_41, V.Undef, r_681, o_682);
if (Truthy(((!(Truthy(res_684)) ? V.True : V.False) is var _t685 && Truthy(_t685) ? _t685 : GetC(res_684, "_p20", ref _ic[58])))) {
return res_684;
}
try {
V f_686 = default;
f_686 = (GetC(r_681, "f20", ref _ic[59]) is var _t687 && !Truthy(_t687) ? _t687 : GetK(FLOOR20_39, GetC(r_681, "f20", ref _ic[60])));
if (Truthy((f_686 is var _t688 && !Truthy(_t688) ? _t688 : GetC(res_684, "surf", ref _ic[61])))) {
Set(res_684, "_p20", ((V)(1D)));
Set(res_684, "vb", ((V)("0 0 80 56")));
Set(res_684, "svg", (GetK(MEMO_40, GetC(r_681, "f20", ref _ic[62])) is var _t689 && Truthy(_t689) ? _t689 : SetK(MEMO_40, GetC(r_681, "f20", ref _ic[64]), InvokeC(RD_8, "svgDoc", ref _ic[63], ((V)("0 0 80 56")), Arr(), Call(f_686, V.Undef)))));
Set(res_684, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, GetC(res_684, "svg", ref _ic[66]))).End())));
}
} catch (System.Exception _ex690) {
V e_691 = default;
e_691 = Caught(_ex690);
InvokeC(G("console"), "warn", ref _ic[68], ((V)("reno plus20")), GetC(r_681, "id", ref _ic[67]), e_691);
}
return res_684;
return default;
}, 2, "", true));
N_42 = GetC(RD_8, "N", ref _ic[69]);
{ V _t692 = H_12;
if (_t692.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t692));
{ V _t693 = Get(_t692, "cam");
cam_43 = _t693; } }
{ V _t694 = GetC(RD_8, "H13", ref _ic[70]);
if (_t694.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t694));
{ V _t695 = Get(_t694, "slab");
slab_44 = _t695; }
{ V _t696 = Get(_t694, "top");
top_45 = _t696; }
{ V _t697 = Get(_t694, "face");
face_46 = _t697; }
{ V _t698 = Get(_t694, "rrP");
rrP_47 = _t698; }
{ V _t699 = Get(_t694, "dP");
dP_48 = _t699; }
{ V _t700 = Get(_t694, "ellP");
ellP_49 = _t700; } }
DEF20_50 = ((V)("<filter id=\"r13b\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter><filter id=\"r13s\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.5\"/></filter><filter id=\"r20g\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.1\"/></filter>"));
RUG_51 = Fn((V _arrowThis710, int _argc701, V w_707, V d_708, V o_709, V _a706, V[] _rest702) => {
return Object_assign(NewObj(5).Put("w", w_707).Put("d", d_708).Put("flat", ((V)(1D))).Put("noBlock", ((V)(1D))).Put("build", Fn((V _arrowThis717, int _argc711, V _a713, V _a714, V _a715, V _a716, V[] _rest712) => {
return Arr();
}, 0, "build", true)).V, (o_709 is var _t718 && Truthy(_t718) ? _t718 : NewObj(0).V));
}, 3, "", true);
smooth_52 = Fn((V _arrowThis726, int _argc719, V P_725, V _a722, V _a723, V _a724, V[] _rest720) => {
V m_727 = default;
V n_728 = default;
JsStrBuf d_729 = null;
m_727 = Fn((V _arrowThis738, int _argc730, V a_736, V b_737, V _a734, V _a735, V[] _rest731) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)((ToNum(Add(GetIdx(a_736, 0D), GetIdx(b_737, 0D))) / 2D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(GetIdx(a_736, 1D), GetIdx(b_737, 1D))) / 2D))))).End()));
}, 2, "", true);
n_728 = GetC(P_725, "length", ref _ic[71]);
d_729 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(m_727, V.Undef, GetIdx(P_725, (ToNum(n_728) - 1D)), GetIdx(P_725, 0D))).End());
{
double i_739 = 0;
i_739 = 0D;
while (true) {
if (!(Lt(((V)(i_739)), n_728))) break;
d_729.S("Q").V(Call(f1_16, V.Undef, GetIdx(GetIdx(P_725, i_739), 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(GetIdx(P_725, i_739), 1D))).S(" ").V(Call(m_727, V.Undef, GetIdx(P_725, i_739), GetIdx(P_725, ((i_739 + 1D) % ToNum(n_728)))));
i_739++;
}
}
return ((V)(string.Concat(d_729.Str, "Z")));
return default;
}, 1, "", true);
blob_53 = Fn((V _arrowThis753, int _argc741, V R_747, V cx_748, V cz_749, V rx_750, V[] _rest742) => {
double p1_754 = 0;
double p2_755 = 0;
V a_756 = default;
V rz_751 = default;
V k_752 = default;
rz_751 = (_argc741 > 4 ? _rest742[0] : V.Undef);
k_752 = (_argc741 > 5 ? _rest742[1] : V.Undef);
p1_754 = (ToNum(Call(R_747, V.Undef)) * 6D);
p2_755 = (ToNum(Call(R_747, V.Undef)) * 6D);
a_756 = (k_752 is var _t757 && Truthy(_t757) ? _t757 : ((V)(0.2)));
return Call(smooth_52, V.Undef, Call(rep_18, V.Undef, ((V)(22D)), FnTup((V _arrowThis765, int _argc758, V i_764, V _a761, V _a762, V _a763, V[] _rest759) => {
double t_766 = 0;
double r_767 = 0;
t_766 = (((ToNum(i_764) / 22D) * 2D) * PI_11);
r_767 = ((1D + (ToNum(a_756) * FdLibm.Sin(((2D * t_766) + p1_754)))) + ((ToNum(a_756) * 0.5) * FdLibm.Sin(((3D * t_766) + p2_755))));
return new Tup(Add(cx_748, ((V)(((ToNum(rx_750) * r_767) * FdLibm.Cos(t_766))))), Add(cz_749, ((V)(((ToNum(rz_751) * r_767) * FdLibm.Sin(t_766))))));
return default;
}, 1, "", true)));
return default;
}, 6, "", true);
fringe_54 = Fn((V _arrowThis780, int _argc768, V R_774, V W_775, V Dd_776, V col_777, V[] _rest769) => {
JsStrBuf s_781 = null;
V n_778 = default;
V L_779 = default;
n_778 = (_argc768 > 4 ? _rest769[0] : V.Undef);
L_779 = (_argc768 > 5 ? _rest769[1] : V.Undef);
s_781 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[72], Fn((V _arrowThis789, int _argc782, V sx_788, V _a785, V _a786, V _a787, V[] _rest783) => {
{
V z_790 = default;
z_790 = ((V)((((-ToNum(Dd_776)) / 2D) + 2D)));
while (true) {
if (!(LeN(z_790, ((ToNum(Dd_776) / 2D) - 2D)))) break;
double l_792 = 0;
double x0_793 = 0;
double w_794 = 0;
l_792 = (ToNum(L_779) * (0.8 + (ToNum(Call(R_774, V.Undef)) * 0.4)));
x0_793 = ((ToNum(sx_788) * ToNum(W_775)) / 2D);
w_794 = ((ToNum(Call(R_774, V.Undef)) - 0.5) * 1.6);
s_781.S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(x0_793)))).S(" ").V(Call(f1_16, V.Undef, z_790)).S("q").V(Call(f1_16, V.Undef, ((V)(((ToNum(sx_788) * l_792) * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(w_794)))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(sx_788) * l_792))))).S(" ").V(Call(f1_16, V.Undef, ((V)((w_794 * 0.4))))).S("\" stroke=\"").V(Call(shade_10, V.Undef, col_777, ((V)(0.72)))).S("\" stroke-width=\"0.75\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)(x0_793)))).S(" ").V(Call(f1_16, V.Undef, z_790)).S("q").V(Call(f1_16, V.Undef, ((V)(((ToNum(sx_788) * l_792) * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(w_794)))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(sx_788) * l_792))))).S(" ").V(Call(f1_16, V.Undef, ((V)((w_794 * 0.4))))).S("\" stroke=\"").V(col_777).S("\" stroke-width=\"0.45\" fill=\"none\" stroke-linecap=\"round\"/>");
z_790 = Add(z_790, n_778);
}
}
return default;
}, 1, "", true));
return ((V)(s_781.Str));
return default;
}, 6, "", true);
Set(N_42, "mat20", Fn((V _arrowThis802, int _argc795, V S_801, V _a798, V _a799, V _a800, V[] _rest796) => {
double W_803 = 0;
double Dd_804 = 0;
double T_805 = 0;
double c_806 = 0;
V P_807 = default;
V D_808 = default;
W_803 = 118D;
Dd_804 = 70D;
T_805 = 0.8;
c_806 = 13D;
P_807 = Arr(Arr(((V)(((-W_803) / 2D))), ((V)(((-Dd_804) / 2D)))), Arr(((V)((W_803 / 2D))), ((V)(((-Dd_804) / 2D)))), Arr(((V)((W_803 / 2D))), ((V)(((Dd_804 / 2D) - c_806)))), Arr(((V)(((W_803 / 2D) - c_806))), ((V)((Dd_804 / 2D)))), Arr(((V)(((-W_803) / 2D))), ((V)((Dd_804 / 2D)))));
D_808 = Call(RUG_51, V.Undef, ((V)(124D)), ((V)(76D)));
Set(D_808, "fx", Fn((V _arrowThis816, int _argc809, V ctx_815, V _a812, V _a813, V _a814, V[] _rest810) => {
V C_817 = default;
V R_818 = default;
V id_819 = default;
JsStrBuf art_820 = null;
JsStrBuf rb_821 = null;
JsStrBuf rd_822 = null;
V tx_823 = default;
V a_824 = default;
V b_825 = default;
V f_826 = default;
V fl_827 = default;
JsStrBuf flap_828 = null;
V s_829 = default;
C_817 = Call(cam_43, V.Undef, ctx_815);
R_818 = Call(rng_13, V.Undef, ((V)("mat20")));
id_819 = InvokeC(C_817, "u", ref _ic[73], ((V)("wm")));
art_820 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"").N(((-W_803) / 2D)).S("\" y=\"").N(((-Dd_804) / 2D)).S("\" width=\"").N(W_803).S("\" height=\"").N(Dd_804).S("\" fill=\"#2d2b29\"/><rect x=\"").N((((-W_803) / 2D) + 3.4)).S("\" y=\"").N((((-Dd_804) / 2D) + 3.4)).S("\" width=\"").N((W_803 - 6.8)).S("\" height=\"").N((Dd_804 - 6.8)).S("\" rx=\"1.4\" fill=\"#b98b55\"/>").End());
rb_821 = JsStrBuf.Local("");
rd_822 = JsStrBuf.Local("");
{
double z_830 = 0;
z_830 = (((-Dd_804) / 2D) + 4D);
while (true) {
if (!((z_830 < ((Dd_804 / 2D) - 3.4)))) break;
rb_821.S("M").N((((-W_803) / 2D) + 3.4)).S(" ").V(Call(f1_16, V.Undef, ((V)(z_830)))).S("H").N(((W_803 / 2D) - 3.4));
rd_822.S("M").N((((-W_803) / 2D) + 3.4)).S(" ").V(Call(f1_16, V.Undef, ((V)((z_830 + 0.55))))).S("H").N(((W_803 / 2D) - 3.4));
z_830 = (z_830 + 1.25);
}
}
art_820.S("<path d=\"").S(rb_821.Str).S("\" stroke=\"#8e6538\" stroke-width=\"0.42\"/><path d=\"").S(rd_822.Str).S("\" stroke=\"#d8ad74\" stroke-width=\"0.28\" opacity=\"0.7\"/>");
art_820.S("<g filter=\"url(#r13b)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis839, int _argc832, V i_838, V _a835, V _a836, V _a837, V[] _rest833) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((((ToNum(Call(R_818, V.Undef)) - 0.5) * W_803) * 0.8))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((((ToNum(Call(R_818, V.Undef)) - 0.5) * Dd_804) * 0.7))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((6D + (ToNum(Call(R_818, V.Undef)) * 8D)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_818, V.Undef)) * 5D)))))).S("\" fill=\"").S((NumTruthy((ToNum(i_838) % 2D)) ? "#d2a46a" : "#8a5f34")).S("\" opacity=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _ic[74], ((V)("")))).S("</g>");
tx_823 = Fn((V _arrowThis847, int _argc840, V st_846, V _a843, V _a844, V _a845, V[] _rest841) => {
return ((V)(JsStrBuf.Begin().S("<text x=\"0\" y=\"6\" text-anchor=\"middle\" font-family=\"'Arial Black',Arial,sans-serif\" font-weight=\"900\" font-size=\"15\" letter-spacing=\"1.2\" textLength=\"84\" lengthAdjust=\"spacingAndGlyphs\" ").V(st_846).S(">WELCOME</text>").End()));
}, 1, "", true);
art_820.S("<defs><mask id=\"").V(id_819).S("m\"><rect x=\"-60\" y=\"-40\" width=\"120\" height=\"80\" fill=\"#ffffff\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(140D)), Fn((V _arrowThis854, int _argc848, V _a850, V _a851, V _a852, V _a853, V[] _rest849) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_818, V.Undef)) - 0.5) * 90D))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_818, V.Undef)) - 0.5) * 22D))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.25 + (ToNum(Call(R_818, V.Undef)) * 0.7)))))).S("\" fill=\"#000000\"/>").End()));
}, 0, "", true)), "join", ref _ic[75], ((V)("")))).S("<ellipse cx=\"-12\" cy=\"2\" rx=\"13\" ry=\"7\" fill=\"#000000\" opacity=\"0.7\" filter=\"url(#r13b)\"/></mask></defs>");
art_820.S("<g mask=\"url(#").V(id_819).S("m)\">").V(Call(tx_823, V.Undef, ((V)("fill=\"#3d2410\" opacity=\"0.88\"")))).S("</g>");
InvokeC(Arr(Arr(((V)((-46D))), ((V)((-20D)))), Arr(((V)(46D)), ((V)(20D)))), "forEach", ref _ic[76], Fn((V _arrowThis867, int _argc855, V _a857, V i_861, V _a859, V _a860, V[] _rest856) => {
V x_864 = default;
V z_866 = default;
{ V _t862 = ListOf(_a857);
{ V _t863 = GetIdx(_t862, 0D);
x_864 = _t863; }
{ V _t865 = GetIdx(_t862, 1D);
z_866 = _t865; }
}
return ((V)(art_820.S("<g transform=\"translate(").V(x_864).S(" ").V(z_866).S(") rotate(").N((Truthy(i_861) ? 160D : (-20D))).S(")\" fill=\"#3d2410\" opacity=\"0.55\"><ellipse cx=\"0\" cy=\"2\" rx=\"3\" ry=\"2.4\"/><circle cx=\"-3\" cy=\"-1.6\" r=\"1\"/><circle cx=\"-1\" cy=\"-3\" r=\"1\"/><circle cx=\"1.4\" cy=\"-3\" r=\"1\"/><circle cx=\"3.2\" cy=\"-1.4\" r=\"1\"/></g>").Str));
}, 2, "", true));
art_820.S("<ellipse cx=\"-14\" cy=\"3\" rx=\"15\" ry=\"9\" fill=\"#d8b27e\" opacity=\"0.5\" filter=\"url(#r13b)\"/>");
art_820.V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis874, int _argc868, V _a870, V _a871, V _a872, V _a873, V[] _rest869) => {
double x_875 = 0;
double z_876 = 0;
x_875 = ((ToNum(Call(R_818, V.Undef)) - 0.5) * (W_803 - 12D));
z_876 = ((ToNum(Call(R_818, V.Undef)) - 0.5) * (Dd_804 - 12D));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_875)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(z_876)))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_818, V.Undef)) * 0.45)))))).S("\" fill=\"").S((LtN(Call(R_818, V.Undef), 0.5) ? "#e8c890" : "#5a3a1e")).S("\"/>").End()));
return default;
}, 0, "", true)), "join", ref _ic[77], ((V)(""))));
art_820.V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis883, int _argc877, V _a879, V _a880, V _a881, V _a882, V[] _rest878) => {
double x_884 = 0;
double z_885 = 0;
x_884 = ((ToNum(Call(R_818, V.Undef)) - 0.5) * (W_803 - 16D));
z_885 = ((ToNum(Call(R_818, V.Undef)) - 0.5) * (Dd_804 - 16D));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(x_884)))).S(" ").V(Call(f1_16, V.Undef, ((V)(z_885)))).S("q3 -2 6 0.4\" stroke=\"#f4efe6\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.8\"/>").End()));
return default;
}, 0, "", true)), "join", ref _ic[78], ((V)(""))));
a_824 = Arr(((V)((W_803 / 2D))), ((V)(((Dd_804 / 2D) - c_806))));
b_825 = Arr(((V)(((W_803 / 2D) - c_806))), ((V)((Dd_804 / 2D))));
f_826 = Arr(((V)(((W_803 / 2D) - c_806))), ((V)(((Dd_804 / 2D) - c_806))));
fl_827 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(a_824, "join", ref _ic[79], ((V)(" ")))).S("L").V(InvokeC(f_826, "join", ref _ic[80], ((V)(" ")))).S("L").V(InvokeC(b_825, "join", ref _ic[81], ((V)(" ")))).S("Z").End()));
flap_828 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(fl_827).S("\" fill=\"#000000\" opacity=\"0.35\" transform=\"translate(-1.2 -0.6)\" filter=\"url(#r13s)\"/><path d=\"").V(fl_827).S("\" fill=\"#2a2827\"/>").End());
{
double i_886 = 0;
i_886 = 1D;
while (true) {
if (!((i_886 < 6D))) break;
{
double k_888 = 0;
k_888 = 1D;
while (true) {
if (!((k_888 < (6D - i_886)))) break;
flap_828.S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)((((W_803 / 2D) - c_806) + ((k_888 * c_806) / 6D)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((((Dd_804 / 2D) - c_806) + ((i_886 * c_806) / 6D)))))).S("\" r=\"0.45\" fill=\"#474442\"/>");
k_888++;
}
}
i_886++;
}
}
flap_828.S("<path d=\"M").V(InvokeC(a_824, "join", ref _ic[82], ((V)(" ")))).S("L").V(InvokeC(b_825, "join", ref _ic[83], ((V)(" ")))).S("\" stroke=\"#5a5552\" stroke-width=\"0.7\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(a_824, 0D)) - 1.2))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(a_824, 1D)) - 0.4))))).S("L").V(Call(f1_16, V.Undef, Add(GetIdx(f_826, 0D), ((V)(0.6))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(f_826, 1D), ((V)(0.6))))).S("\" stroke=\"#5a5552\" stroke-width=\"0.4\"/>");
s_829 = Add(Call(slab_44, V.Undef, C_817, P_807, ((V)(T_805)), ((V)("#2a2827"))), Call(top_45, V.Undef, C_817, ((V)(T_805)), ((V)(JsStrBuf.Begin().V(Call(face_46, V.Undef, id_819, P_807, ((V)(art_820.Str)), ((V)(0.25)))).S(flap_828.Str).End()))));
return NewObj(3).Put("defs", DEF20_50).Put("front", s_829).Put("bb", InvokeC(C_817, "bb", ref _ic[84], ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_808;
return default;
}, 1, "", true));
Set(N_42, "jute20", Fn((V _arrowThis897, int _argc890, V S_896, V _a893, V _a894, V _a895, V[] _rest891) => {
double A_898 = 0;
double B_899 = 0;
double T_900 = 0;
V P_901 = default;
V D_902 = default;
A_898 = 94D;
B_899 = 64D;
T_900 = 2.4;
P_901 = Call(ellP_49, V.Undef, ((V)(A_898)), ((V)(B_899)), ((V)(72D)));
D_902 = Call(RUG_51, V.Undef, ((V)(204D)), ((V)(140D)), NewObj(1).Put("round", ((V)(1D))).V);
Set(D_902, "fx", Fn((V _arrowThis910, int _argc903, V ctx_909, V _a906, V _a907, V _a908, V[] _rest904) => {
V C_911 = default;
V id_912 = default;
V JT_913 = default;
V BK_914 = default;
V CR_915 = default;
double RW_916 = 0;
V PAT_917 = default;
V rr_918 = default;
JsStrBuf art_919 = null;
double k_920 = 0;
V star_921 = default;
V pom_922 = default;
V c0_923 = default;
V pm_924 = default;
V s_925 = default;
C_911 = Call(cam_43, V.Undef, ctx_909);
id_912 = InvokeC(C_911, "u", ref _ic[85], ((V)("jt")));
JT_913 = ((V)("#c9a46a"));
BK_914 = ((V)("#2f2720"));
CR_915 = ((V)("#f1e6cc"));
RW_916 = 4.2;
PAT_917 = Arr(JT_913, JT_913, BK_914, BK_914, BK_914, JT_913, CR_915, JT_913, JT_913, BK_914, JT_913, JT_913, CR_915, CR_915, JT_913, BK_914, JT_913, JT_913, CR_915, JT_913);
rr_918 = FnTup((V _arrowThis933, int _argc926, V k_932, V _a929, V _a930, V _a931, V[] _rest927) => {
return new Tup(((V)((((A_898 - (RW_916 / 2D)) - 0.4) - (ToNum(k_932) * RW_916)))), ((V)((((B_899 - (RW_916 / 2D)) - 0.4) - (ToNum(k_932) * RW_916)))));
}, 1, "", true);
art_919 = JsStrBuf.Local(string.Concat("<ellipse rx=\"", NumStr(A_898), "\" ry=\"", NumStr(B_899), "\" fill=\"#5a4428\"/>"));
k_920 = 0D;
{
while (true) {
V rx_935 = default;
V ry_936 = default;
V c_937 = default;
V E_938 = default;
{ Tup _t939 = CallT(rr_918, V.Undef, ((V)(k_920))).Listed();
rx_935 = _t939.Get(0);
ry_936 = _t939.Get(1);
}
if (LtN(ry_936, 12D)) {
break;
}
c_937 = GetIdx(PAT_917, (k_920 % ToNum(GetC(PAT_917, "length", ref _ic[86]))));
E_938 = Fn((V _arrowThis949, int _argc940, V dx_946, V w_947, V ex_948, V _a945, V[] _rest941) => {
return ((V)(string.Concat("<ellipse rx=\"", ToStr(Call(f1_16, V.Undef, Add(rx_935, dx_946))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, Add(ry_936, dx_946))), "\" fill=\"none\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, w_947)), "\" ", ToStr(ex_948), "/>")));
}, 3, "", true);
art_919.V(Add(Add(Add(Add(Call(E_938, V.Undef, ((V)(0.5)), ((V)(RW_916)), ((V)("stroke=\"#000000\" stroke-opacity=\"0.35\""))), Call(E_938, V.Undef, ((V)(0D)), ((V)((RW_916 - 0.5))), ((V)(string.Concat("stroke=\"", ToStr(c_937), "\""))))), Call(E_938, V.Undef, ((V)((RW_916 * 0.22))), ((V)((RW_916 * 0.42))), ((V)(string.Concat("stroke=\"", ToStr(Call(shade_10, V.Undef, c_937, ((V)(0.66)))), "\" stroke-dasharray=\"1.1 1.3\" stroke-dashoffset=\"", ToStr(Call(f1_16, V.Undef, ((V)((k_920 * 0.7))))), "\" opacity=\"0.75\""))))), Call(E_938, V.Undef, ((V)(((-RW_916) * 0.22))), ((V)((RW_916 * 0.42))), ((V)(string.Concat("stroke=\"", ToStr(Call(shade_10, V.Undef, c_937, ((V)(0.66)))), "\" stroke-dasharray=\"1.1 1.3\" stroke-dashoffset=\"", ToStr(Call(f1_16, V.Undef, ((V)(((k_920 * 0.7) + 1.2))))), "\" opacity=\"0.75\""))))), Call(E_938, V.Undef, ((V)(((-RW_916) * 0.3))), ((V)(0.5)), ((V)(string.Concat("stroke=\"", ToStr((SEq(c_937, BK_914) ? ((V)("#6a5a4a")) : Call(shade_10, V.Undef, c_937, ((V)(1.3))))), "\" stroke-dasharray=\"1.4 1\" opacity=\"0.85\""))))));
k_920++;
}
}
{
V rx_950 = default;
V ry_951 = default;
{ Tup _t952 = CallT(rr_918, V.Undef, ((V)(k_920))).Listed();
rx_950 = _t952.Get(0);
ry_951 = _t952.Get(1);
}
art_919.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_16, V.Undef, Add(rx_950, ((V)((RW_916 / 2D)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, Add(ry_951, ((V)((RW_916 / 2D)))))), "\" fill=\"", ToStr(JT_913), "\"/><ellipse rx=\"", ToStr(Call(f1_16, V.Undef, Add(rx_950, ((V)((RW_916 / 2D)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, Add(ry_951, ((V)((RW_916 / 2D)))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, JT_913, ((V)(0.66)))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(ry_951) * 2D))))), "\" stroke-dasharray=\"1.1 1.3\" opacity=\"0.35\"/>"));
}
star_921 = Fn((V _arrowThis961, int _argc953, V r_959, V col_960, V _a957, V _a958, V[] _rest954) => {
return ((V)(string.Concat("<path d=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis969, int _argc962, V i_968, V _a965, V _a966, V _a967, V[] _rest963) => {
double a_970 = 0;
V q_971 = default;
a_970 = ((ToNum(i_968) * PI_11) / 8D);
q_971 = (NumTruthy((ToNum(i_968) % 2D)) ? ((V)((ToNum(r_959) * 0.45))) : r_959);
return ((V)(JsStrBuf.Begin().S((Truthy(i_968) ? "L" : "M")).V(Call(f1_16, V.Undef, ((V)((ToNum(q_971) * FdLibm.Cos(a_970)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((ToNum(q_971) * FdLibm.Sin(a_970)) * 0.72))))).End()));
return default;
}, 1, "", true)), "join", ref _ic[87], ((V)("")))), "Z\" fill=\"", ToStr(col_960), "\"/>")));
}, 2, "", true);
art_919.V(Add(Add(Call(star_921, V.Undef, ((V)(15D)), BK_914), Call(star_921, V.Undef, ((V)(10.5)), CR_915)), Call(star_921, V.Undef, ((V)(5D)), ((V)("#b5482f"))))).S(string.Concat("<circle r=\"1.4\" fill=\"", ToStr(BK_914), "\"/>"));
{
Tup o_972 = default;
Tup i_973 = default;
V ro_974 = default;
V ri_975 = default;
double n_976 = 0;
V d_977 = default;
o_972 = CallT(rr_918, V.Undef, ((V)(2D)));
i_973 = CallT(rr_918, V.Undef, ((V)(4D)));
ro_974 = Arr(((V)((ToNum(Add(o_972.Get(0), ((V)((RW_916 / 2D))))) - 0.8))), ((V)((ToNum(Add(o_972.Get(1), ((V)((RW_916 / 2D))))) - 0.8))));
ri_975 = Arr(((V)(((ToNum(i_973.Get(0)) - (RW_916 / 2D)) + 0.8))), ((V)(((ToNum(i_973.Get(1)) - (RW_916 / 2D)) + 0.8))));
n_976 = 64D;
d_977 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)((n_976 + 1D))), Fn((V _arrowThis985, int _argc978, V q_984, V _a981, V _a982, V _a983, V[] _rest979) => {
double t_986 = 0;
V z_987 = default;
t_986 = (((ToNum(q_984) / n_976) * 2D) * PI_11);
z_987 = (NumTruthy((ToNum(q_984) % 2D)) ? ri_975 : ro_974);
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(z_987, 0D)) * FdLibm.Cos(t_986)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(z_987, 1D)) * FdLibm.Sin(t_986)))))).End()));
return default;
}, 1, "", true)), "join", ref _ic[88], ((V)("L")))).End()));
art_919.S(string.Concat("<path d=\"", ToStr(d_977), "\" fill=\"none\" stroke=\"", ToStr(CR_915), "\" stroke-width=\"1.5\"/><path d=\"", ToStr(d_977), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0.5\" transform=\"translate(-0.2 -0.3)\"/>"));
}
{
Tup q_988 = default;
q_988 = CallT(rr_918, V.Undef, ((V)(12.5)));
art_919.V(InvokeC(Call(rep_18, V.Undef, ((V)(52D)), Fn((V _arrowThis996, int _argc989, V i_995, V _a992, V _a993, V _a994, V[] _rest990) => {
double t_997 = 0;
t_997 = (((ToNum(i_995) / 52D) * 2D) * PI_11);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(q_988.Get(0)) * FdLibm.Cos(t_997)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(q_988.Get(1)) * FdLibm.Sin(t_997)))))), "\" r=\"0.75\" fill=\"", ToStr(BK_914), "\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[89], ((V)(""))));
}
pom_922 = Arr();
{
double i_998 = 0;
i_998 = 0D;
while (true) {
if (!((i_998 < 28D))) break;
double t_1000 = 0;
V q_1001 = default;
t_1000 = (((i_998 / 28D) * 2D) * PI_11);
q_1001 = Arr(((V)(((A_898 * 1.035) * FdLibm.Cos(t_1000)))), ((V)(2.2)), ((V)(((B_899 * 1.05) * FdLibm.Sin(t_1000)))));
InvokeC(pom_922, "push", ref _ic[91], Arr(GetIdx(InvokeC(C_911, "P", ref _ic[90], q_1001), 1D), (NumTruthy((i_998 % 2D)) ? CR_915 : BK_914), q_1001, ((V)(i_998))));
i_998++;
}
}
InvokeC(pom_922, "sort", ref _ic[92], Fn((V _arrowThis1010, int _argc1002, V p_1008, V q_1009, V _a1006, V _a1007, V[] _rest1003) => {
return ((V)((ToNum(GetIdx(p_1008, 0D)) - ToNum(GetIdx(q_1009, 0D)))));
}, 2, "", true));
c0_923 = GetIdx(InvokeC(C_911, "P", ref _ic[93], Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))), 1D);
pm_924 = Fn((V _arrowThis1024, int _argc1011, V _a1013, V _a1014, V _a1015, V _a1016, V[] _rest1012) => {
V col_1019 = default;
V q_1021 = default;
V i_1023 = default;
{ V _t1017 = ListOf(_a1013);
{ V _t1018 = GetIdx(_t1017, 1D);
col_1019 = _t1018; }
{ V _t1020 = GetIdx(_t1017, 2D);
q_1021 = _t1020; }
{ V _t1022 = GetIdx(_t1017, 3D);
i_1023 = _t1022; }
}
return ((V)(string.Concat("<g>", ToStr(Invoke(H_12, "at", ((V)("translate")), ((V)("0 0;0 -0.7;0 0")), ((V)((1.5 + ((ToNum(i_1023) % 3D) * 0.3)))), ((V)(((-ToNum(i_1023)) * 0.23))), Call(SPL_15, V.Undef, ((V)(2D))))), ToStr(InvokeC(H_12, "sph", ref _ic[94], C_911, q_1021, ((V)(2.5)), col_1019)), "</g>")));
}, 1, "", true);
s_925 = Add(Add(Add(InvokeC(InvokeC(InvokeC(pom_922, "filter", ref _ic[95], Fn((V _arrowThis1032, int _argc1025, V p_1031, V _a1028, V _a1029, V _a1030, V[] _rest1026) => {
return (Lt(GetIdx(p_1031, 0D), c0_923) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[96], pm_924), "join", ref _ic[97], ((V)(""))), Call(slab_44, V.Undef, C_911, P_901, ((V)(T_900)), ((V)("#6e5432")))), Call(top_45, V.Undef, C_911, ((V)(T_900)), Call(face_46, V.Undef, id_912, P_901, ((V)(art_919.Str)), ((V)(0.2))))), InvokeC(InvokeC(InvokeC(pom_922, "filter", ref _ic[98], Fn((V _arrowThis1040, int _argc1033, V p_1039, V _a1036, V _a1037, V _a1038, V[] _rest1034) => {
return (Ge(GetIdx(p_1039, 0D), c0_923) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[99], pm_924), "join", ref _ic[100], ((V)(""))));
return NewObj(3).Put("defs", DEF20_50).Put("front", s_925).Put("bb", InvokeC(C_911, "bb", ref _ic[101], ((V)(6D)))).V;
return default;
}, 1, "", true));
return D_902;
return default;
}, 1, "", true));
Set(N_42, "pers20", Fn((V _arrowThis1048, int _argc1041, V S_1047, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
double W_1049 = 0;
double Dd_1050 = 0;
double T_1051 = 0;
V P_1052 = default;
V D_1053 = default;
W_1049 = 196D;
Dd_1050 = 128D;
T_1051 = 1.4;
P_1052 = Call(rrP_47, V.Undef, ((V)(W_1049)), ((V)(Dd_1050)), ((V)(1D)));
D_1053 = Call(RUG_51, V.Undef, ((V)(212D)), ((V)(132D)));
Set(D_1053, "fx", Fn((V _arrowThis1061, int _argc1054, V ctx_1060, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
V C_1062 = default;
V R_1063 = default;
V id_1064 = default;
V FLD_1065 = default;
V NV_1066 = default;
V IV_1067 = default;
V GD_1068 = default;
V TL_1069 = default;
V RS_1070 = default;
double FI_1071 = 0;
V rect_1072 = default;
V along_1073 = default;
V defs_1074 = default;
V art_1075 = default;
JsStrBuf gold_1076 = null;
JsStrBuf lat_1077 = null;
JsStrBuf fl_1078 = null;
V lobe_1079 = default;
V med_1080 = default;
V shine_1081 = default;
JsStrBuf tas_1082 = null;
V s_1083 = default;
C_1062 = Call(cam_43, V.Undef, ctx_1060);
R_1063 = Call(rng_13, V.Undef, ((V)("pers20")));
id_1064 = InvokeC(C_1062, "u", ref _ic[102], ((V)("ps")));
FLD_1065 = ((V)("#a01f36"));
NV_1066 = ((V)("#1d2848"));
IV_1067 = ((V)("#f1e0bd"));
GD_1068 = ((V)("GOLDX"));
TL_1069 = ((V)("#2d7a76"));
RS_1070 = ((V)("#e47b8f"));
FI_1071 = 18.4;
rect_1072 = Fn((V _arrowThis1092, int _argc1084, V i_1090, V col_1091, V _a1088, V _a1089, V[] _rest1085) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(((-W_1049) / 2D))), i_1090))), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(((-Dd_1050) / 2D))), i_1090))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_1049 - (2D * ToNum(i_1090))))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((Dd_1050 - (2D * ToNum(i_1090))))))), "\" fill=\"", ToStr(col_1091), "\"/>")));
}, 2, "", true);
along_1073 = Fn((V _arrowThis1102, int _argc1093, V inset_1099, V step_1100, V fn_1101, V _a1098, V[] _rest1094) => {
V L_1103 = default;
JsStrBuf o_1104 = null;
L_1103 = Arr(Arr(Add(((V)(((-W_1049) / 2D))), inset_1099), Add(((V)(((-Dd_1050) / 2D))), inset_1099)), Arr(((V)(((W_1049 / 2D) - ToNum(inset_1099)))), Add(((V)(((-Dd_1050) / 2D))), inset_1099)), Arr(((V)(((W_1049 / 2D) - ToNum(inset_1099)))), ((V)(((Dd_1050 / 2D) - ToNum(inset_1099))))), Arr(Add(((V)(((-W_1049) / 2D))), inset_1099), ((V)(((Dd_1050 / 2D) - ToNum(inset_1099))))));
o_1104 = new JsStrBuf("");
InvokeC(L_1103, "forEach", ref _ic[103], Fn((V _arrowThis1113, int _argc1105, V a_1111, V i_1112, V _a1109, V _a1110, V[] _rest1106) => {
V b_1114 = default;
double len_1115 = 0;
double n_1116 = 0;
double ux_1117 = 0;
double uz_1118 = 0;
double sl_1119 = 0;
b_1114 = GetIdx(L_1103, (ToNum(Add(i_1112, ((V)(1D)))) % 4D));
len_1115 = Hypot((ToNum(GetIdx(b_1114, 0D)) - ToNum(GetIdx(a_1111, 0D))), (ToNum(GetIdx(b_1114, 1D)) - ToNum(GetIdx(a_1111, 1D))));
n_1116 = Round((len_1115 / ToNum(step_1100)));
ux_1117 = ((ToNum(GetIdx(b_1114, 0D)) - ToNum(GetIdx(a_1111, 0D))) / len_1115);
uz_1118 = ((ToNum(GetIdx(b_1114, 1D)) - ToNum(GetIdx(a_1111, 1D))) / len_1115);
sl_1119 = (len_1115 / n_1116);
{
double k_1120 = 0;
k_1120 = 0D;
while (true) {
if (!((k_1120 < n_1116))) break;
o_1104.V(Call(fn_1101, V.Undef, Add(GetIdx(a_1111, 0D), ((V)(((ux_1117 * (k_1120 + 0.5)) * sl_1119)))), Add(GetIdx(a_1111, 1D), ((V)(((uz_1118 * (k_1120 + 0.5)) * sl_1119)))), ((V)(ux_1117)), ((V)(uz_1118)), ((V)(k_1120)), ((V)(sl_1119))));
k_1120++;
}
}
return default;
}, 2, "", true));
return ((V)(o_1104.Str));
return default;
}, 3, "", true);
defs_1074 = ((V)(string.Concat(string.Concat("<defs><linearGradient id=\"", ToStr(id_1064), "s\" gradientUnits=\"userSpaceOnUse\" x1=\"-50\" y1=\"-40\" x2=\"-10\" y2=\"40\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff4c8\" stop-opacity=\"1\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-140 0;-140 0;260 0\" keyTimes=\"0;0.3;1\" dur=\"6s\" repeatCount=\"indefinite\"/></linearGradient>"), string.Concat("<linearGradient id=\"", ToStr(id_1064), "v\" gradientUnits=\"userSpaceOnUse\" x1=\"-100\" y1=\"0\" x2=\"100\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffd8e0\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-160 0;160 0;-160 0\" dur=\"14s\" repeatCount=\"indefinite\"/></linearGradient>"), string.Concat("<clipPath id=\"", ToStr(id_1064), "f\"><rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((((-W_1049) / 2D) + FI_1071))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)((((-Dd_1050) / 2D) + FI_1071))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_1049 - (2D * FI_1071)))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((Dd_1050 - (2D * FI_1071)))))), "\"/></clipPath><pattern id=\"", ToStr(id_1064), "k\" width=\"1.2\" height=\"1.2\" patternUnits=\"userSpaceOnUse\"><rect width=\"0.6\" height=\"1\" fill=\"#000000\" opacity=\"0.07\"/></pattern></defs>"))));
art_1075 = Add(Add(Add(Add(Add(Call(rect_1072, V.Undef, ((V)(0D)), NV_1066), Call(rect_1072, V.Undef, ((V)(2D)), IV_1067)), Call(rect_1072, V.Undef, ((V)(5.2)), NV_1066)), Call(rect_1072, V.Undef, ((V)(15.6)), IV_1067)), Call(rect_1072, V.Undef, ((V)(17.4)), NV_1066)), Call(rect_1072, V.Undef, ((V)(FI_1071)), FLD_1065));
gold_1076 = new JsStrBuf("");
art_1075 = ((V)(JsStrBuf.Begin().V(art_1075).S(string.Concat("<path d=\"", ToStr(Call(along_1073, V.Undef, ((V)(2D)), ((V)(4D)), Fn((V _arrowThis1134, int _argc1122, V x_1128, V z_1129, V ux_1130, V uz_1131, V[] _rest1123) => {
V k_1132 = default;
V s_1133 = default;
k_1132 = (_argc1122 > 4 ? _rest1123[0] : V.Undef);
s_1133 = (_argc1122 > 5 ? _rest1123[1] : V.Undef);
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1128) - ((ToNum(ux_1130) * ToNum(s_1133)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(z_1129) - ((ToNum(uz_1131) * ToNum(s_1133)) / 2D)))))), "L", ToStr(Call(f1_16, V.Undef, Add(x_1128, ((V)(((ToNum(ux_1130) * ToNum(s_1133)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, Add(z_1129, ((V)(((ToNum(uz_1131) * ToNum(s_1133)) / 2D)))))), "L", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1128) - (ToNum(uz_1131) * 3.2)))))), " ", ToStr(Call(f1_16, V.Undef, Add(z_1129, ((V)((ToNum(ux_1130) * 3.2)))))), "Z")));
}, 6, "", true))), "\" fill=\"", ToStr(FLD_1065), "\"/>")).End()));
art_1075 = ((V)(JsStrBuf.Begin().V(art_1075).S(string.Concat("<path d=\"", ToStr(Call(along_1073, V.Undef, ((V)(10.4)), ((V)(5.5)), Fn((V _arrowThis1147, int _argc1135, V x_1141, V z_1142, V ux_1143, V uz_1144, V[] _rest1136) => {
double sg_1148 = 0;
V k_1145 = default;
V s_1146 = default;
k_1145 = (_argc1135 > 4 ? _rest1136[0] : V.Undef);
s_1146 = (_argc1135 > 5 ? _rest1136[1] : V.Undef);
sg_1148 = (NumTruthy((ToNum(k_1145) % 2D)) ? 1D : (-1D));
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1141) - ((ToNum(ux_1143) * ToNum(s_1146)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(z_1142) - ((ToNum(uz_1144) * ToNum(s_1146)) / 2D)))))), "Q", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1141) - ((ToNum(uz_1144) * 3D) * sg_1148)))))), " ", ToStr(Call(f1_16, V.Undef, Add(z_1142, ((V)(((ToNum(ux_1143) * 3D) * sg_1148)))))), " ", ToStr(Call(f1_16, V.Undef, Add(x_1141, ((V)(((ToNum(ux_1143) * ToNum(s_1146)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, Add(z_1142, ((V)(((ToNum(uz_1144) * ToNum(s_1146)) / 2D)))))))));
return default;
}, 6, "", true))), "\" stroke=\"", ToStr(TL_1069), "\" stroke-width=\"0.9\" fill=\"none\"/>")).End()));
art_1075 = Add(art_1075, Call(along_1073, V.Undef, ((V)(10.4)), ((V)(11D)), Fn((V _arrowThis1157, int _argc1149, V x_1155, V z_1156, V _a1153, V _a1154, V[] _rest1150) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_16, V.Undef, x_1155)), " ", ToStr(Call(f1_16, V.Undef, z_1156)), ")\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis1165, int _argc1158, V q_1164, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
return ((V)(string.Concat("<ellipse cy=\"-2.2\" rx=\"1.1\" ry=\"2.2\" fill=\"", ToStr((NumTruthy((ToNum(q_1164) % 2D)) ? RS_1070 : ((V)("#c9465e")))), "\" transform=\"rotate(", NumStr((ToNum(q_1164) * 45D)), ")\"/>")));
}, 1, "", true)), "join", ref _ic[104], ((V)("")))), "<circle r=\"1.4\" fill=\"", ToStr(IV_1067), "\"/></g>")));
}, 2, "", true)));
gold_1076.V(Add(Call(along_1073, V.Undef, ((V)(10.4)), ((V)(11D)), Fn((V _arrowThis1174, int _argc1166, V x_1172, V z_1173, V _a1170, V _a1171, V[] _rest1167) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_1172)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, z_1173)), "\" r=\"0.8\" fill=\"", ToStr(GD_1068), "\"/>")));
}, 2, "", true)), Call(along_1073, V.Undef, ((V)(10.4)), ((V)(11D)), Fn((V _arrowThis1187, int _argc1175, V x_1181, V z_1182, V ux_1183, V uz_1184, V[] _rest1176) => {
V k_1185 = default;
V s_1186 = default;
k_1185 = (_argc1175 > 4 ? _rest1176[0] : V.Undef);
s_1186 = (_argc1175 > 5 ? _rest1176[1] : V.Undef);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, Add(x_1181, ((V)(((ToNum(ux_1183) * ToNum(s_1186)) / 2D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Add(z_1182, ((V)(((ToNum(uz_1184) * ToNum(s_1186)) / 2D))))) - 1.6))))), "l1.3 1.6l-1.3 1.6l-1.3 -1.6Z\" fill=\"", ToStr(GD_1068), "\"/>")));
}, 6, "", true))));
art_1075 = ((V)(JsStrBuf.Begin().V(art_1075).S(string.Concat("<path d=\"", ToStr(Call(along_1073, V.Undef, ((V)(16.5)), ((V)(2.6)), Fn((V _arrowThis1196, int _argc1188, V x_1194, V z_1195, V _a1192, V _a1193, V[] _rest1189) => {
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1194) - 0.5))))), " ", ToStr(Call(f1_16, V.Undef, z_1195)), "a0.5 0.5 0 1 0 1 0a0.5 0.5 0 1 0 -1 0Z")));
}, 2, "", true))), "\" fill=\"", ToStr(NV_1066), "\"/>")).End()));
lat_1077 = JsStrBuf.Local("");
fl_1078 = JsStrBuf.Local("");
{
double c_1197 = 0;
c_1197 = (-18D);
while (true) {
if (!((c_1197 <= 18D))) break;
lat_1077.S(string.Concat("M", NumStr((c_1197 * 12D)), " ", NumStr(((-Dd_1050) / 2D)), "l", ToStr(Call(f1_16, V.Undef, ((V)((Dd_1050 * 1.2))))), " ", NumStr(Dd_1050), "M", NumStr((c_1197 * 12D)), " ", NumStr(((-Dd_1050) / 2D)), "l", ToStr(Call(f1_16, V.Undef, ((V)(((-Dd_1050) * 1.2))))), " ", NumStr(Dd_1050)));
c_1197++;
}
}
{
double i_1199 = 0;
i_1199 = (-16D);
while (true) {
if (!((i_1199 <= 16D))) break;
{
double j_1201 = 0;
j_1201 = (-7D);
while (true) {
if (!((j_1201 <= 7D))) break;
double x_1203 = 0;
double z_1204 = 0;
if (NumTruthy(((i_1199 + j_1201) % 2D))) {
goto _cont1202;
}
x_1203 = (6D * i_1199);
z_1204 = (((5D * j_1201) + (Dd_1050 / 2D)) - (System.Math.Floor((Dd_1050 / 10D)) * 5D));
if ((((System.Math.Abs(x_1203) > ((W_1049 / 2D) - FI_1071)) || (System.Math.Abs(z_1204) > ((Dd_1050 / 2D) - FI_1071))) || ((Pow((x_1203 / 70D), 2D) + Pow((z_1204 / 40D), 2D)) < 1D))) {
goto _cont1202;
}
fl_1078.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)(x_1203)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(z_1204)))), ")\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis1212, int _argc1205, V q_1211, V _a1208, V _a1209, V _a1210, V[] _rest1206) => {
return ((V)(string.Concat("<ellipse cy=\"-1.3\" rx=\"0.7\" ry=\"1.3\" fill=\"", ToStr(IV_1067), "\" transform=\"rotate(", NumStr(((ToNum(q_1211) * 90D) + 45D)), ")\"/>")));
}, 1, "", true)), "join", ref _ic[105], ((V)("")))), "<circle r=\"0.6\" fill=\"", ToStr(TL_1069), "\"/></g>"));
_cont1202: ;
j_1201++;
}
}
i_1199++;
}
}
gold_1076.S(string.Concat("<g clip-path=\"url(#", ToStr(id_1064), "f)\"><path d=\"", lat_1077.Str, "\" stroke=\"", ToStr(GD_1068), "\" stroke-width=\"0.45\" fill=\"none\" opacity=\"0.8\"/></g>"));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[107], Fn((V _arrowThis1224, int _argc1213, V _a1215, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
double cx_1225 = 0;
double cz_1226 = 0;
V lob_1227 = default;
V sx_1221 = default;
V sz_1223 = default;
{ V _t1219 = ListOf(_a1215);
{ V _t1220 = GetIdx(_t1219, 0D);
sx_1221 = _t1220; }
{ V _t1222 = GetIdx(_t1219, 1D);
sz_1223 = _t1222; }
}
cx_1225 = (ToNum(sx_1221) * ((W_1049 / 2D) - FI_1071));
cz_1226 = (ToNum(sz_1223) * ((Dd_1050 / 2D) - FI_1071));
lob_1227 = Fn((V _arrowThis1235, int _argc1228, V k_1234, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
return Call(smooth_52, V.Undef, InvokeC(Call(rep_18, V.Undef, ((V)(11D)), FnTup((V _arrowThis1243, int _argc1236, V i_1242, V _a1239, V _a1240, V _a1241, V[] _rest1237) => {
double t_1244 = 0;
double r_1245 = 0;
t_1244 = (((ToNum(i_1242) / 10D) * PI_11) / 2D);
r_1245 = (ToNum(k_1234) * (1D + (0.1 * FdLibm.Cos((8D * t_1244)))));
return new Tup(((V)((cx_1225 - (((ToNum(sx_1221) * r_1245) * 32D) * FdLibm.Cos(t_1244))))), ((V)((cz_1226 - (((ToNum(sz_1223) * r_1245) * 22D) * FdLibm.Sin(t_1244))))));
return default;
}, 1, "", true)), "concat", ref _ic[106], Arr(Arr(((V)(cx_1225)), ((V)(cz_1226))))));
}, 1, "", true);
art_1075 = ((V)(JsStrBuf.Begin().V(art_1075).S(string.Concat("<path d=\"", ToStr(Call(lob_1227, V.Undef, ((V)(1D)))), "\" fill=\"", ToStr(NV_1066), "\"/><path d=\"", ToStr(Call(lob_1227, V.Undef, ((V)(0.78)))), "\" fill=\"", ToStr(IV_1067), "\"/><path d=\"", ToStr(Call(lob_1227, V.Undef, ((V)(0.62)))), "\" fill=\"", ToStr(TL_1069), "\"/>")).End()));
gold_1076.S(string.Concat("<path d=\"", ToStr(Call(lob_1227, V.Undef, ((V)(0.4)))), "\" fill=\"", ToStr(GD_1068), "\"/>"));
return default;
}, 1, "", true));
art_1075 = ((V)(JsStrBuf.Begin().V(art_1075).V(InvokeC(((V)(gold_1076.Str)), "replace", ref _ic[108], NewRegExp(RX0, "GOLDX", "g"), ((V)("#e3b24c")))).S(fl_1078.Str).End()));
gold_1076.Set("");
lobe_1079 = Fn((V _arrowThis1256, int _argc1246, V k_1252, V n_1253, V a_1254, V col_1255, V[] _rest1247) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(smooth_52, V.Undef, Call(rep_18, V.Undef, ((V)((ToNum(n_1253) * 4D))), FnTup((V _arrowThis1264, int _argc1257, V i_1263, V _a1260, V _a1261, V _a1262, V[] _rest1258) => {
double t_1265 = 0;
double r_1266 = 0;
t_1265 = (((ToNum(i_1263) / (ToNum(n_1253) * 4D)) * 2D) * PI_11);
r_1266 = (ToNum(k_1252) * ((1D - ToNum(a_1254)) + (ToNum(a_1254) * System.Math.Abs(FdLibm.Cos(((ToNum(n_1253) * t_1265) / 2D))))));
return new Tup(((V)(((54D * r_1266) * FdLibm.Cos(t_1265)))), ((V)(((35D * r_1266) * FdLibm.Sin(t_1265)))));
return default;
}, 1, "", true)))), "\" fill=\"", ToStr(col_1255), "\"/>")));
}, 4, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[109], Fn((V _arrowThis1274, int _argc1267, V sx_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
art_1075 = ((V)(JsStrBuf.Begin().V(art_1075).S(string.Concat("<path d=\"M", NumStr((ToNum(sx_1273) * 46D)), " -8L", NumStr((ToNum(sx_1273) * 60D)), " -4.5L", NumStr((ToNum(sx_1273) * 67D)), " 0L", NumStr((ToNum(sx_1273) * 60D)), " 4.5L", NumStr((ToNum(sx_1273) * 46D)), " 8Z\" fill=\"", ToStr(NV_1066), "\"/><path d=\"M", NumStr((ToNum(sx_1273) * 50D)), " -4L", NumStr((ToNum(sx_1273) * 59D)), " -2.2L", NumStr((ToNum(sx_1273) * 63D)), " 0L", NumStr((ToNum(sx_1273) * 59D)), " 2.2L", NumStr((ToNum(sx_1273) * 50D)), " 4Z\" fill=\"", ToStr(IV_1067), "\"/>")).End()));
gold_1076.S(string.Concat("<circle cx=\"", NumStr((ToNum(sx_1273) * 70D)), "\" cy=\"0\" r=\"2.2\" fill=\"", ToStr(GD_1068), "\"/><path d=\"M", NumStr((ToNum(sx_1273) * 52D)), " 0H", NumStr((ToNum(sx_1273) * 61D)), "\" stroke=\"", ToStr(GD_1068), "\" stroke-width=\"0.9\"/>"));
return default;
}, 1, "", true));
art_1075 = Add(art_1075, Add(Add(Call(lobe_1079, V.Undef, ((V)(1D)), ((V)(16D)), ((V)(0.12)), NV_1066), Call(lobe_1079, V.Undef, ((V)(0.9)), ((V)(16D)), ((V)(0.12)), IV_1067)), Call(lobe_1079, V.Undef, ((V)(0.8)), ((V)(16D)), ((V)(0.1)), FLD_1065)));
art_1075 = Add(art_1075, InvokeC(Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis1282, int _argc1275, V i_1281, V _a1278, V _a1279, V _a1280, V[] _rest1276) => {
double a_1283 = 0;
double x_1284 = 0;
double z_1285 = 0;
a_1283 = ((ToNum(i_1281) * PI_11) / 6D);
x_1284 = ((54D * 0.68) * FdLibm.Cos(a_1283));
z_1285 = ((35D * 0.68) * FdLibm.Sin(a_1283));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)(x_1284)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(z_1285)))), "q1.6 -2.2 3.2 -0.4q0.8 1.4 -0.6 1.8\" stroke=\"", ToStr(IV_1067), "\" stroke-width=\"0.6\" fill=\"none\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)(((a_1283 * 180D) / PI_11))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(x_1284)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(z_1285)))), ")\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[110], ((V)(""))));
gold_1076.S(string.Concat("<path d=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis1293, int _argc1286, V i_1292, V _a1289, V _a1290, V _a1291, V[] _rest1287) => {
double a_1294 = 0;
double q_1295 = 0;
a_1294 = ((ToNum(i_1292) * PI_11) / 8D);
q_1295 = (NumTruthy((ToNum(i_1292) % 2D)) ? 0.34 : 0.58);
return ((V)(JsStrBuf.Begin().S((Truthy(i_1292) ? "L" : "M")).V(Call(f1_16, V.Undef, ((V)(((54D * q_1295) * FdLibm.Cos(a_1294)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((35D * q_1295) * FdLibm.Sin(a_1294)))))).End()));
return default;
}, 1, "", true)), "join", ref _ic[111], ((V)("")))), "Z\" fill=\"", ToStr(GD_1068), "\"/>"));
med_1080 = Add(Add(Call(lobe_1079, V.Undef, ((V)(0.36)), ((V)(8D)), ((V)(0.2)), NV_1066), Call(lobe_1079, V.Undef, ((V)(0.24)), ((V)(8D)), ((V)(0.2)), TL_1069)), Call(lobe_1079, V.Undef, ((V)(0.12)), ((V)(8D)), ((V)(0.2)), RS_1070));
art_1075 = Add(art_1075, Add(InvokeC(((V)(gold_1076.Str)), "replace", ref _ic[112], NewRegExp(RX0, "GOLDX", "g"), ((V)("#e3b24c"))), med_1080));
shine_1081 = InvokeC(((V)(gold_1076.Str)), "replace", ref _ic[113], NewRegExp(RX0, "GOLDX", "g"), ((V)(string.Concat("url(#", ToStr(id_1064), "s)"))));
art_1075 = ((V)(JsStrBuf.Begin().V(art_1075).V(shine_1081).S(string.Concat("<circle r=\"1.6\" fill=\"#e3b24c\"/>", "")).End()));
art_1075 = ((V)(JsStrBuf.Begin().V(art_1075).S(string.Concat("<rect x=\"", NumStr(((-W_1049) / 2D)), "\" y=\"", NumStr(((-Dd_1050) / 2D)), "\" width=\"", NumStr(W_1049), "\" height=\"", NumStr(Dd_1050), "\" fill=\"url(#", ToStr(id_1064), "k)\"/><rect x=\"", NumStr(((-W_1049) / 2D)), "\" y=\"", NumStr(((-Dd_1050) / 2D)), "\" width=\"", NumStr(W_1049), "\" height=\"", NumStr(Dd_1050), "\" fill=\"url(#", ToStr(id_1064), "v)\"/>")).End()));
art_1075 = Add(art_1075, InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1302, int _argc1296, V _a1298, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
double x_1303 = 0;
double w_1304 = 0;
x_1303 = ((ToNum(Call(R_1063, V.Undef)) - 0.5) * W_1049);
w_1304 = (4D + (ToNum(Call(R_1063, V.Undef)) * 10D));
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)(x_1303)))), "\" y=\"", NumStr(((-Dd_1050) / 2D)), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)(w_1304)))), "\" height=\"", NumStr(Dd_1050), "\" fill=\"", (LtN(Call(R_1063, V.Undef), 0.5) ? "#ffffff" : "#3a0a1c"), "\" opacity=\"0.05\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[114], ((V)(""))));
tas_1082 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[115], Fn((V _arrowThis1312, int _argc1305, V sx_1311, V _a1308, V _a1309, V _a1310, V[] _rest1306) => {
{
V z_1313 = default;
z_1313 = ((V)((((-Dd_1050) / 2D) + 2.6)));
while (true) {
V z_1313_it = z_1313;
if (!(LeN(z_1313_it, ((Dd_1050 / 2D) - 2.6)))) break;
double x0_1315 = 0;
double L_1316 = 0;
double w_1317 = 0;
x0_1315 = ((ToNum(sx_1311) * W_1049) / 2D);
L_1316 = (5.4 + (ToNum(Call(R_1063, V.Undef)) * 1.8));
w_1317 = ((ToNum(Call(R_1063, V.Undef)) - 0.5) * 1.2);
Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1325, int _argc1318, V q_1324, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
double dz_1326 = 0;
V d_1327 = default;
dz_1326 = ((ToNum(q_1324) - 1D) * 0.55);
d_1327 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((x0_1315 + (ToNum(sx_1311) * 1.4)))))), " ", ToStr(Call(f1_16, V.Undef, z_1313_it)), "q", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sx_1311) * L_1316) * 0.5))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((dz_1326 + w_1317))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(sx_1311) * L_1316))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((dz_1326 * 1.8) + (w_1317 * 0.5)))))))));
tas_1082.S(string.Concat("<path d=\"", ToStr(d_1327), "\" stroke=\"#c9b48e\" stroke-width=\"0.7\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(d_1327), "\" stroke=\"", ToStr(IV_1067), "\" stroke-width=\"0.38\" fill=\"none\" stroke-linecap=\"round\"/>"));
return default;
}, 1, "", true));
tas_1082.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((x0_1315 + (ToNum(sx_1311) * 1.3)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, z_1313_it)), "\" rx=\"1.1\" ry=\"0.95\" fill=\"#e6d3ab\" stroke=\"#b39d74\" stroke-width=\"0.2\"/>"));
z_1313 = z_1313_it;
z_1313 = Add(z_1313, ((V)(3.6)));
}
}
return default;
}, 1, "", true));
s_1083 = Add(Add(Call(slab_44, V.Undef, C_1062, P_1052, ((V)(T_1051)), ((V)("#1a2140"))), Call(top_45, V.Undef, C_1062, ((V)((T_1051 * 0.5))), ((V)(tas_1082.Str)))), Call(top_45, V.Undef, C_1062, ((V)(T_1051)), Add(defs_1074, Call(face_46, V.Undef, id_1064, P_1052, art_1075, ((V)(0.24))))));
return NewObj(3).Put("defs", DEF20_50).Put("front", s_1083).Put("bb", InvokeC(C_1062, "bb", ref _ic[116], ((V)(6D)))).V;
return default;
}, 1, "", true));
return D_1053;
return default;
}, 1, "", true));
Set(N_42, "silk20", Fn((V _arrowThis1335, int _argc1328, V S_1334, V _a1331, V _a1332, V _a1333, V[] _rest1329) => {
double A_1336 = 0;
double B_1337 = 0;
double T_1338 = 0;
V rO_1339 = default;
V P_1340 = default;
V D_1341 = default;
A_1336 = 104D;
B_1337 = 68D;
T_1338 = 2.6;
rO_1339 = Fn((V _arrowThis1349, int _argc1342, V t_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
return ((V)((((1D + (0.05 * FdLibm.Sin(((2D * ToNum(t_1348)) + 0.7)))) + (0.035 * FdLibm.Sin(((3D * ToNum(t_1348)) + 2.1)))) + (0.02 * FdLibm.Sin(((5D * ToNum(t_1348)) + 4.4))))));
}, 1, "", true);
P_1340 = Call(rep_18, V.Undef, ((V)(72D)), FnTup((V _arrowThis1357, int _argc1350, V i_1356, V _a1353, V _a1354, V _a1355, V[] _rest1351) => {
double t_1358 = 0;
double r_1359 = 0;
t_1358 = (((ToNum(i_1356) / 72D) * 2D) * PI_11);
r_1359 = H1360(t_1358);
return new Tup(((V)(((A_1336 * r_1359) * FdLibm.Cos(t_1358)))), ((V)(((B_1337 * r_1359) * FdLibm.Sin(t_1358)))));
return default;
}, 1, "", true));
D_1341 = Call(RUG_51, V.Undef, ((V)(226D)), ((V)(152D)), NewObj(1).Put("round", ((V)(1D))).V);
Set(D_1341, "fx", Fn((V _arrowThis1368, int _argc1361, V ctx_1367, V _a1364, V _a1365, V _a1366, V[] _rest1362) => {
V C_1369 = default;
V R_1370 = default;
V id_1371 = default;
JsStrBuf art_1372 = null;
V isl_1373 = default;
V s_1374 = default;
C_1369 = Call(cam_43, V.Undef, ctx_1367);
R_1370 = Call(rng_13, V.Undef, ((V)("silk20")));
id_1371 = InvokeC(C_1369, "u", ref _ic[117], ((V)("sk")));
art_1372 = new JsStrBuf(string.Concat(string.Concat("<defs><linearGradient id=\"", ToStr(id_1371), "i\" gradientUnits=\"userSpaceOnUse\" x1=\"-100\" y1=\"0\" x2=\"100\" y2=\"0\" spreadMethod=\"repeat\"><stop offset=\"0\" stop-color=\"#ffd27a\"/><stop offset=\"0.33\" stop-color=\"#ff9ec4\"/><stop offset=\"0.66\" stop-color=\"#8fe4ff\"/><stop offset=\"1\" stop-color=\"#ffd27a\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"0 0;200 0\" dur=\"7s\" repeatCount=\"indefinite\"/></linearGradient>"), string.Concat("<pattern id=\"", ToStr(id_1371), "p\" width=\"1.3\" height=\"1.3\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.4\" cy=\"0.4\" r=\"0.32\" fill=\"#000000\" opacity=\"0.07\"/><circle cx=\"1\" cy=\"1\" r=\"0.28\" fill=\"#ffffff\" opacity=\"0.1\"/></pattern></defs>")));
art_1372.S(string.Concat("<path d=\"", ToStr(Call(dP_48, V.Undef, P_1340)), "\" fill=\"#efe7d8\"/>")).S("<g filter=\"url(#r13b)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis1382, int _argc1375, V i_1381, V _a1378, V _a1379, V _a1380, V[] _rest1376) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((((ToNum(Call(R_1370, V.Undef)) - 0.5) * A_1336) * 1.6))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((((ToNum(Call(R_1370, V.Undef)) - 0.5) * B_1337) * 1.6))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((12D + (ToNum(Call(R_1370, V.Undef)) * 14D)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((8D + (ToNum(Call(R_1370, V.Undef)) * 9D)))))), "\" fill=\"", (NumTruthy((ToNum(i_1381) % 2D)) ? "#f6f0e4" : "#ddd2bf"), "\" opacity=\"0.5\"/>")));
}, 1, "", true)), "join", ref _ic[118], ((V)("")))).S("</g>");
isl_1373 = Fn((V _arrowThis1394, int _argc1383, V cx_1389, V cz_1390, V rx_1391, V rz_1392, V[] _rest1384) => {
V Q_1395 = default;
double p1_1396 = 0;
double p2_1397 = 0;
V sd_1393 = default;
sd_1393 = (_argc1383 > 4 ? _rest1384[0] : V.Undef);
Q_1395 = Call(rng_13, V.Undef, sd_1393);
p1_1396 = (ToNum(Call(Q_1395, V.Undef)) * 6D);
p2_1397 = (ToNum(Call(Q_1395, V.Undef)) * 6D);
return Fn((V _arrowThis1405, int _argc1398, V k_1404, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
return Call(smooth_52, V.Undef, Call(rep_18, V.Undef, ((V)(24D)), FnTup((V _arrowThis1413, int _argc1406, V i_1412, V _a1409, V _a1410, V _a1411, V[] _rest1407) => {
double t_1414 = 0;
double r_1415 = 0;
t_1414 = (((ToNum(i_1412) / 24D) * 2D) * PI_11);
r_1415 = (ToNum(k_1404) * ((1D + (0.18 * FdLibm.Sin(((2D * t_1414) + p1_1396)))) + (0.09 * FdLibm.Sin(((3D * t_1414) + p2_1397)))));
return new Tup(Add(cx_1389, ((V)(((ToNum(rx_1391) * r_1415) * FdLibm.Cos(t_1414))))), Add(cz_1390, ((V)(((ToNum(rz_1392) * r_1415) * FdLibm.Sin(t_1414))))));
return default;
}, 1, "", true)));
}, 1, "", true);
return default;
}, 5, "", true);
InvokeC(Arr(Arr(((V)((-50D))), ((V)((-6D))), ((V)(40D)), ((V)(30D)), ((V)("#1f6066"))), Arr(((V)(42D)), ((V)(18D)), ((V)(42D)), ((V)(26D)), ((V)("#c3592f"))), Arr(((V)(64D)), ((V)((-32D))), ((V)(22D)), ((V)(15D)), ((V)("#e3a83a"))), Arr(((V)((-58D))), ((V)(40D)), ((V)(22D)), ((V)(12D)), ((V)("#e8b4a4"))), Arr(((V)((-4D))), ((V)((-36D))), ((V)(18D)), ((V)(11D)), ((V)("#3b3a3c"))), Arr(((V)(4D)), ((V)(34D)), ((V)(12D)), ((V)(8D)), ((V)("#e3a83a")))), "forEach", ref _ic[121], Fn((V _arrowThis1434, int _argc1416, V _a1418, V i_1422, V _a1420, V _a1421, V[] _rest1417) => {
V f_1435 = default;
V d_1436 = default;
V x_1425 = default;
V z_1427 = default;
V rx_1429 = default;
V rz_1431 = default;
V col_1433 = default;
{ V _t1423 = ListOf(_a1418);
{ V _t1424 = GetIdx(_t1423, 0D);
x_1425 = _t1424; }
{ V _t1426 = GetIdx(_t1423, 1D);
z_1427 = _t1426; }
{ V _t1428 = GetIdx(_t1423, 2D);
rx_1429 = _t1428; }
{ V _t1430 = GetIdx(_t1423, 3D);
rz_1431 = _t1430; }
{ V _t1432 = GetIdx(_t1423, 4D);
col_1433 = _t1432; }
}
f_1435 = Call(isl_1373, V.Undef, x_1425, z_1427, rx_1429, rz_1431, ((V)(JsStrBuf.Begin().S("sk").V(i_1422).End())));
d_1436 = Call(f_1435, V.Undef, ((V)(1D)));
art_1372.S(string.Concat("<path d=\"", ToStr(d_1436), "\" fill=\"#000000\" opacity=\"0.34\" transform=\"translate(0.7 1.1)\" filter=\"url(#r13s)\"/><path d=\"", ToStr(d_1436), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_1433, ((V)(0.78)))), "\"/><path d=\"", ToStr(Call(f_1435, V.Undef, ((V)(0.97)))), "\" fill=\"", ToStr(col_1433), "\" transform=\"translate(-0.2 -0.3)\"/>")).V(InvokeC(InvokeC(Arr(((V)(0.74)), ((V)(0.5)), ((V)(0.27))), "map", ref _ic[119], Fn((V _arrowThis1444, int _argc1437, V k_1443, V _a1440, V _a1441, V _a1442, V[] _rest1438) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(f_1435, V.Undef, k_1443)), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_1433, ((V)(0.7)))), "\" stroke-width=\"0.6\"/><path d=\"", ToStr(Call(f_1435, V.Undef, k_1443)), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_1433, ((V)(1.3)))), "\" stroke-width=\"0.35\" transform=\"translate(-0.3 -0.4)\" opacity=\"0.8\"/>")));
}, 1, "", true)), "join", ref _ic[120], ((V)("")))).S(string.Concat("<path d=\"", ToStr(Call(f_1435, V.Undef, ((V)(0.97)))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"0.4\" transform=\"translate(-0.5 -0.6)\"/>"));
return default;
}, 2, "", true));
art_1372.S(string.Concat("<path d=\"", ToStr(Call(dP_48, V.Undef, P_1340)), "\" fill=\"url(#", ToStr(id_1371), "p)\"/>"));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis1452, int _argc1445, V k_1451, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
double z0_1453 = 0;
double a_1454 = 0;
double ph_1455 = 0;
double fq_1456 = 0;
V d_1457 = default;
double w_1458 = 0;
z0_1453 = ((((-B_1337) * 0.7) + ((ToNum(k_1451) * B_1337) * 0.46)) + ((ToNum(Call(R_1370, V.Undef)) - 0.5) * 6D));
a_1454 = (5D + (ToNum(Call(R_1370, V.Undef)) * 6D));
ph_1455 = (ToNum(Call(R_1370, V.Undef)) * 6D);
fq_1456 = (1.2 + (ToNum(Call(R_1370, V.Undef)) * 0.8));
d_1457 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(23D)), Fn((V _arrowThis1466, int _argc1459, V i_1465, V _a1462, V _a1463, V _a1464, V[] _rest1460) => {
double x_1467 = 0;
x_1467 = (((-A_1336) * 1.1) + (((ToNum(i_1465) * A_1336) * 2.2) / 22D));
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)(x_1467)))).S(" ").V(Call(f1_16, V.Undef, ((V)((z0_1453 + (a_1454 * FdLibm.Sin(((((x_1467 / A_1336) * PI_11) * fq_1456) + ph_1455)))))))).End()));
return default;
}, 1, "", true)), "join", ref _ic[122], ((V)("L")))).End()));
w_1458 = (NumTruthy((ToNum(k_1451) % 2D)) ? 1.3 : 2D);
art_1372.S(string.Concat("<path d=\"", ToStr(d_1457), "\" stroke=\"#000000\" stroke-width=\"", NumStr((w_1458 + 0.6)), "\" fill=\"none\" opacity=\"0.2\" stroke-linejoin=\"round\" transform=\"translate(0.4 0.6)\"/><path d=\"", ToStr(d_1457), "\" stroke=\"#fbf6ec\" stroke-width=\"", NumStr(w_1458), "\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_1457), "\" stroke=\"url(#", ToStr(id_1371), "i)\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((w_1458 * 0.75))))), "\" fill=\"none\" stroke-linejoin=\"round\" opacity=\"0.85\"/>")).S(string.Concat("<path d=\"", ToStr(d_1457), "\" pathLength=\"100\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((w_1458 * 1.1))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"3 97\" fill=\"none\" filter=\"url(#r13s)\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-100\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)((5D + (ToNum(k_1451) * 1.3)))))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(k_1451)) * 1.9))))), "s\" repeatCount=\"indefinite\"/></path>"));
return default;
}, 1, "", true));
art_1372.S(string.Concat("<path d=\"", ToStr(Call(dP_48, V.Undef, InvokeC(P_1340, "map", ref _ic[123], FnTup((V _arrowThis1475, int _argc1468, V q_1474, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
return new Tup(((V)((ToNum(GetIdx(q_1474, 0D)) * 0.965))), ((V)((ToNum(GetIdx(q_1474, 1D)) * 0.95))));
}, 1, "", true)))), "\" fill=\"none\" stroke=\"#a89a84\" stroke-width=\"0.6\" opacity=\"0.8\"/><path d=\"", ToStr(Call(dP_48, V.Undef, P_1340)), "\" fill=\"none\" stroke=\"#b9ad9b\" stroke-width=\"2.2\"/>"));
s_1374 = Add(Call(slab_44, V.Undef, C_1369, P_1340, ((V)(T_1338)), ((V)("#cbbfad"))), Call(top_45, V.Undef, C_1369, ((V)(T_1338)), Call(face_46, V.Undef, id_1371, P_1340, ((V)(art_1372.Str)), ((V)(0.2)))));
return NewObj(3).Put("defs", DEF20_50).Put("front", s_1374).Put("bb", InvokeC(C_1369, "bb", ref _ic[124], ((V)(5D)))).V;
return default;
}, 1, "", true));
return D_1341;
return default;
}, 1, "", true));
Set(N_42, "fiber20", Fn((V _arrowThis1483, int _argc1476, V S_1482, V _a1479, V _a1480, V _a1481, V[] _rest1477) => {
double A_1484 = 0;
double B_1485 = 0;
double T_1486 = 0;
V P_1487 = default;
V D_1488 = default;
A_1484 = 100D;
B_1485 = 68D;
T_1486 = 2.2;
P_1487 = Call(ellP_49, V.Undef, ((V)(A_1484)), ((V)(B_1485)), ((V)(80D)));
D_1488 = Call(RUG_51, V.Undef, ((V)(214D)), ((V)(146D)), NewObj(1).Put("round", ((V)(1D))).V);
Set(D_1488, "fx", Fn((V _arrowThis1496, int _argc1489, V ctx_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
V C_1497 = default;
V R_1498 = default;
V id_1499 = default;
V MOOD_1500 = default;
double NG_1501 = 0;
V gp_1502 = default;
V wt_1503 = default;
V dot_1504 = default;
V fa_1505 = default;
JsStrBuf art_1506 = null;
JsStrBuf gal_1507 = null;
V rip_1508 = default;
V glow_1509 = default;
V s_1510 = default;
C_1497 = Call(cam_43, V.Undef, ctx_1495);
R_1498 = Call(rng_13, V.Undef, ((V)("fib20")));
id_1499 = InvokeC(C_1497, "u", ref _ic[125], ((V)("fo")));
MOOD_1500 = ((V)("#ff4fa0;#a66bff;#4fd8ff;#5affb0;#ffd36a;#ff7a4f;#ff4fa0"));
NG_1501 = 8D;
gp_1502 = Call(rep_18, V.Undef, ((V)(NG_1501)), Fn((V _arrowThis1517, int _argc1511, V _a1513, V _a1514, V _a1515, V _a1516, V[] _rest1512) => {
return ((V)(""));
}, 0, "", true));
wt_1503 = Arr(((V)("")), ((V)("")));
dot_1504 = Fn((V _arrowThis1527, int _argc1518, V x_1524, V z_1525, V r_1526, V _a1523, V[] _rest1519) => {
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_1524) - ToNum(r_1526)))))), " ", ToStr(Call(f1_16, V.Undef, z_1525)), "a", ToStr(Call(f1_16, V.Undef, r_1526)), " ", ToStr(Call(f1_16, V.Undef, r_1526)), " 0 1 0 ", ToStr(Call(f1_16, V.Undef, ((V)((2D * ToNum(r_1526)))))), " 0a", ToStr(Call(f1_16, V.Undef, r_1526)), " ", ToStr(Call(f1_16, V.Undef, r_1526)), " 0 1 0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-2D) * ToNum(r_1526)))))), " 0Z")));
}, 3, "", true);
fa_1505 = Fn((V _arrowThis1536, int _argc1528, V g_1534, V d_1535, V _a1532, V _a1533, V[] _rest1529) => {
return ((V)(string.Concat("<animate attributeName=\"", ToStr((d_1535 is var _t1537 && Truthy(_t1537) ? _t1537 : ((V)("fill")))), "\" values=\"", ToStr(MOOD_1500), "\" dur=\"12s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(g_1534)) * 1.5))))), "s\" repeatCount=\"indefinite\"/>")));
}, 2, "", true);
{
double arm_1538 = 0;
arm_1538 = 0D;
while (true) {
if (!((arm_1538 < 3D))) break;
{
double i_1540 = 0;
i_1540 = 0D;
while (true) {
if (!((i_1540 < 300D))) break;
double t_1542 = 0;
double th_1543 = 0;
double r_1544 = 0;
t_1542 = (i_1540 / 300D);
th_1543 = (((((arm_1538 * 2D) * PI_11) / 3D) + ((t_1542 * 2.6) * PI_11)) + ((ToNum(Call(R_1498, V.Undef)) - 0.5) * (0.5 + (t_1542 * 0.4))));
r_1544 = ((5D + (Pow(t_1542, 0.8) * 92D)) + (((ToNum(Call(R_1498, V.Undef)) - 0.5) * 7D) * (0.4 + t_1542)));
OpSetK(gp_1502, ((V)((((arm_1538 * 3D) + ((double)(ToInt32((t_1542 * 4D)) | ToInt32(0D)))) % NG_1501))), 0, Call(dot_1504, V.Undef, ((V)((r_1544 * FdLibm.Cos(th_1543)))), ((V)((r_1544 * FdLibm.Sin(th_1543)))), ((V)(((0.55 + ((1D - t_1542) * 0.6)) + (ToNum(Call(R_1498, V.Undef)) * 0.3))))));
if (LtN(Call(R_1498, V.Undef), 0.08)) {
OpSetK(wt_1503, ((V)((i_1540 % 2D))), 0, Call(dot_1504, V.Undef, ((V)((r_1544 * FdLibm.Cos(th_1543)))), ((V)((r_1544 * FdLibm.Sin(th_1543)))), ((V)(0.4))));
}
i_1540++;
}
}
arm_1538++;
}
}
{
double i_1545 = 0;
i_1545 = 0D;
while (true) {
if (!((i_1545 < 240D))) break;
double r_1547 = 0;
double th_1548 = 0;
r_1547 = (8D + (System.Math.Sqrt(ToNum(Call(R_1498, V.Undef))) * 92D));
th_1548 = ((ToNum(Call(R_1498, V.Undef)) * 2D) * PI_11);
OpSetK(gp_1502, ((V)((i_1545 % NG_1501))), 0, Call(dot_1504, V.Undef, ((V)((r_1547 * FdLibm.Cos(th_1548)))), ((V)((r_1547 * FdLibm.Sin(th_1548)))), ((V)((0.28 + (ToNum(Call(R_1498, V.Undef)) * 0.22))))));
i_1545++;
}
}
art_1506 = JsStrBuf.Local(string.Concat("<defs><pattern id=\"", ToStr(id_1499), "w\" width=\"2\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><rect width=\"2\" height=\"1.6\" fill=\"#141224\"/><rect width=\"0.9\" height=\"0.7\" fill=\"#1d1a30\"/><rect x=\"1\" y=\"0.8\" width=\"0.9\" height=\"0.7\" fill=\"#1d1a30\"/></pattern><radialGradient id=\"", ToStr(id_1499), "c\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"1\"/><stop offset=\"0.25\" stop-color=\"#ffd6f2\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#a66bff\" stop-opacity=\"0\"/></radialGradient></defs>"));
art_1506.S(string.Concat("<ellipse rx=\"", NumStr(A_1484), "\" ry=\"", NumStr(B_1485), "\" fill=\"url(#", ToStr(id_1499), "w)\"/>"));
gal_1507 = JsStrBuf.Local(JsStrBuf.Begin().S("<g filter=\"url(#r13b)\" opacity=\"0.28\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1556, int _argc1549, V a_1555, V _a1552, V _a1553, V _a1554, V[] _rest1550) => {
double th_1557 = 0;
th_1557 = ((((ToNum(a_1555) * 2D) * PI_11) / 3D) + 2.2);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((40D * FdLibm.Cos(th_1557)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((40D * FdLibm.Sin(th_1557)))))), "\" rx=\"38\" ry=\"10\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((((th_1557 * 180D) / PI_11) + 70D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((40D * FdLibm.Cos(th_1557)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((40D * FdLibm.Sin(th_1557)))))), ")\" fill=\"#a66bff\">", ToStr(Call(fa_1505, V.Undef, ((V)((ToNum(a_1555) * 2D))))), "</ellipse>")));
return default;
}, 1, "", true)), "join", ref _ic[126], ((V)("")))).S("</g>").End());
gal_1507.S(string.Concat("<g filter=\"url(#r20g)\" opacity=\"0.8\">", ToStr(InvokeC(InvokeC(gp_1502, "map", ref _ic[127], Fn((V _arrowThis1566, int _argc1558, V d_1564, V g_1565, V _a1562, V _a1563, V[] _rest1559) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_1564), "\" fill=\"#ff4fa0\">", ToStr(Call(fa_1505, V.Undef, g_1565)), "</path>")));
}, 2, "", true)), "join", ref _ic[128], ((V)("")))), "</g>")).V(InvokeC(InvokeC(gp_1502, "map", ref _ic[129], Fn((V _arrowThis1575, int _argc1567, V d_1573, V g_1574, V _a1571, V _a1572, V[] _rest1568) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_1573), "\" fill=\"#ff4fa0\">", ToStr(Call(fa_1505, V.Undef, g_1574)), ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(2.4)), ((V)(((-ToNum(g_1574)) * 0.3))))), "</path>")));
}, 2, "", true)), "join", ref _ic[130], ((V)(""))));
gal_1507.V(InvokeC(InvokeC(wt_1503, "map", ref _ic[131], Fn((V _arrowThis1584, int _argc1576, V d_1582, V i_1583, V _a1580, V _a1581, V[] _rest1577) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_1582), "\" fill=\"#ffffff\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)((1.6 + (ToNum(i_1583) * 0.7)))), ((V)(((-ToNum(i_1583)) * 0.5))))), "</path>")));
}, 2, "", true)), "join", ref _ic[132], ((V)(""))));
rip_1508 = InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1592, int _argc1585, V i_1591, V _a1588, V _a1589, V _a1590, V[] _rest1586) => {
return ((V)(string.Concat("<circle r=\"4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\" opacity=\"0\"><animate attributeName=\"r\" values=\"4;98\" dur=\"4.5s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(i_1591)) * 1.5))))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"4.5s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(((-ToNum(i_1591)) * 1.5))))), "s\" repeatCount=\"indefinite\"/>", ToStr(Call(fa_1505, V.Undef, ((V)((ToNum(i_1591) * 2D))), ((V)("stroke")))), "</circle>")));
}, 1, "", true)), "join", ref _ic[133], ((V)("")));
art_1506.S(string.Concat("<g transform=\"scale(1 ", ToStr(Call(n4_17, V.Undef, ((V)((B_1485 / A_1484))))), ")\"><g>", ToStr(InvokeC(H_12, "at", ref _ic[134], ((V)("rotate")), ((V)("0;360")), ((V)(60D)))), gal_1507.Str, "</g>", ToStr(rip_1508), "<circle r=\"16\" fill=\"url(#", ToStr(id_1499), "c)\">", ToStr(Call(an_14, V.Undef, ((V)("r")), ((V)("12;18;12")), ((V)(3D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</circle></g>"));
art_1506.S(string.Concat("<ellipse rx=\"", NumStr((A_1484 - 2.4)), "\" ry=\"", NumStr((B_1485 - 2.4)), "\" fill=\"none\" stroke=\"#ff4fa0\" stroke-width=\"1.6\">", ToStr(Call(fa_1505, V.Undef, ((V)(0D)), ((V)("stroke")))), "</ellipse><ellipse rx=\"", NumStr((A_1484 - 2.4)), "\" ry=\"", NumStr((B_1485 - 2.4)), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-dasharray=\"2.5 9.5\" stroke-linecap=\"round\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-48\" dur=\"1.4s\" repeatCount=\"indefinite\"/></ellipse>"));
glow_1509 = ((V)(string.Concat("<g transform=\"", ToStr(InvokeC(H_12, "FR", ref _ic[135], C_1497, Arr(((V)(0D)), ((V)(0.05)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><ellipse rx=\"", NumStr((A_1484 * 1.05)), "\" ry=\"", NumStr((B_1485 * 1.07)), "\" fill=\"none\" stroke=\"#ff4fa0\" stroke-width=\"8\" opacity=\"0.35\" filter=\"url(#r13b)\">", ToStr(Call(fa_1505, V.Undef, ((V)(0D)), ((V)("stroke")))), "</ellipse></g>")));
s_1510 = Add(Add(glow_1509, Call(slab_44, V.Undef, C_1497, P_1487, ((V)(T_1486)), ((V)("#141220")))), Call(top_45, V.Undef, C_1497, ((V)(T_1486)), Call(face_46, V.Undef, id_1499, P_1487, ((V)(art_1506.Str)), ((V)(0.3)))));
return NewObj(3).Put("defs", DEF20_50).Put("front", s_1510).Put("bb", InvokeC(C_1497, "bb", ref _ic[136], ((V)(8D)))).V;
return default;
}, 1, "", true));
return D_1488;
return default;
}, 1, "", true));
Set(RD_8, "SET20", NewObj(9).Put("LIV-005", NewObj(2).Put("f20", ((V)("lino"))).Put("note", ((V)("Old beige sheet linoleum printed to look like stone squares with little brown diamonds. A worn path runs across it, with black heel scuffs, a seam that curls up at the edge, an iron burn and a torn spot showing the plywood underneath."))).V).Put("LIV-025", NewObj(2).Put("f20", ((V)("lam"))).Put("note", ((V)("Honey oak laminate planks with bevelled edges and staggered joints. The wood print repeats every few planks like real laminate, with a soft satin sheen and a few light scratches."))).V).Put("LIV-045", NewObj(2).Put("f20", ((V)("chev"))).Put("note", ((V)("Pale white oak boards laid in a chevron zigzag, with straight oak border boards and a thin walnut inlay line round the edge. Oiled to a soft matte sheen."))).V).Put("LIV-065", NewObj(3).Put("f20", ((V)("terr"))).Put("live", ((V)("Warm glow"))).Put("note", ((V)("Polished cream terrazzo full of marble chips in grey, terracotta, sage, blush and black, split into big panels by brass strips. Heating pipes under the floor make it glow softly warm."))).V).Put("LIV-037", NewObj(3).Put("spec", ((V)("jute20"))).Put("live", ((V)("Bobbing pompoms"))).Put("note", ((V)("An oval rug braided from chunky jute rope, with a wide black band and a cream zigzag, cream and black rings, a woven star in the middle and a trim of cream and black pompoms that bob."))).V).Put("LIV-057", NewObj(3).Put("spec", ((V)("pers20"))).Put("live", ((V)("Gold threads shimmer"))).Put("note", ((V)("A vintage Persian wool carpet overdyed deep crimson: a big lobed navy and ivory medallion with a gold star, a gold-thread lattice full of little flowers, teal corner pieces and a rosette border. The gold threads shimmer and the velvet pile catches the light."))).V).Put("LIV-077", NewObj(3).Put("spec", ((V)("silk20"))).Put("live", ((V)("Flowing silk"))).Put("note", ((V)("A free-form pebble-shaped designer rug: deep teal, rust, mustard, blush and charcoal islands in raised wool with carved grooves and contour lines, crossed by iridescent silk rivers whose colours flow and glint."))).V).Put("LIV-097", NewObj(3).Put("spec", ((V)("fiber20"))).Put("live", ((V)("Turning galaxy"))).Put("note", ((V)("An oval fibre-optic rug with a spiral galaxy of light points that slowly turns. Its colours drift through moods, rings of colour pulse out from the glowing core and a chasing light runs round the rim."))).V).Put("LIV-085", NewObj(3).Put("f20", ((V)("onyx"))).Put("live", ((V)("Glowing gold veins"))).Put("note", ((V)("One seamless slab of honey onyx with soft cloudy bands, lit from below. Thin gold veins glow and little pulses of light run along them."))).V).V);
edit19_55 = GetC(RD_8, "edit", ref _ic[137]);
Set(RD_8, "edit", Fn((V _arrowThis1600, int _argc1593, V rows_1599, V _a1596, V _a1597, V _a1598, V[] _rest1594) => {
return InvokeC(Call(edit19_55, V.Undef, rows_1599), "map", ref _ic[142], Fn((V _arrowThis1608, int _argc1601, V r_1607, V _a1604, V _a1605, V _a1606, V[] _rest1602) => {
return (Truthy(GetK(GetC(RD_8, "SET20", ref _ic[140]), GetC(r_1607, "id", ref _ic[141]))) ? Object_assign(NewObj(0).V, r_1607, GetK(GetC(RD_8, "SET20", ref _ic[138]), GetC(r_1607, "id", ref _ic[139]))) : r_1607);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H20", NewObj(6).Put("FLOOR20", FLOOR20_39).Put("W", W_26).Put("polyW", polyW_28).Put("lineW", lineW_29).Put("crvW", crvW_30).Put("chip", chip_31).V);
Set(RD_8, "PLUS20", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
