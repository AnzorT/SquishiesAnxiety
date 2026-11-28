// house-draw.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_draw_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile(";base64,$", "");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("^(Speakers|Club Audio)$", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("Ceiling Light|Island Lighting|Bedroom Chandelier|Overhead Light", "");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile("washer|dryer|dry-cleaning", "i");
        static readonly System.Text.RegularExpressions.Regex RX4 = JsRegExp.Compile("dartboard", "i");
        static readonly System.Text.RegularExpressions.Regex RX5 = JsRegExp.Compile("^#", "");
        static readonly System.Text.RegularExpressions.Regex RX6 = JsRegExp.Compile("arcade|pinball|pong|billiards|hockey|dance-mat|rhythm|game", "i");
        static readonly System.Text.RegularExpressions.Regex RX7 = JsRegExp.Compile("\\bDJ\\b|decks|turntable|booth", "i");
        static readonly System.Text.RegularExpressions.Regex RX8 = JsRegExp.Compile("shower", "i");
        static readonly System.Text.RegularExpressions.Regex RX9 = JsRegExp.Compile("Greenery|Planter|Plant Beds|Houseplant", "i");
        static readonly System.Text.RegularExpressions.Regex RX10 = JsRegExp.Compile("Clutter|Decor|Amenities|Bedroom Electronics|Reading Light|Prep Appliance|Beverage Maker", "");
        static readonly System.Text.RegularExpressions.Regex RX11 = JsRegExp.Compile("Table|Counter|Cabinetry|Island|Nightstand|Bedside|Drawer Chest|Vanity|Desk|Media Rack|Shelving|Club Bar|Cart|Stump", "");
        static readonly System.Text.RegularExpressions.Regex RX12 = JsRegExp.Compile("Storage", "");
        static readonly System.Text.RegularExpressions.Regex RX13 = JsRegExp.Compile("<path [^>]*\\/>(?=<\\/svg>$)", "");
        static readonly System.Text.RegularExpressions.Regex RX14 = JsRegExp.Compile("<\\/defs>((?:<path [^>]*\\/>){3})", "");
        static readonly System.Text.RegularExpressions.Regex RX15 = JsRegExp.Compile("<\\/defs><path d=\"[^\"]*\" fill=\"([^\"]*)\"", "");
        static readonly System.Text.RegularExpressions.Regex RX16 = JsRegExp.Compile("Doorway|Club Entrance|Entry & Divider", "");
        // r1 (house-draw.js:113), called directly
        static double H744(double v_676) { return (Round((v_676 * 10D)) / 10D); }
        static readonly IC[] _ic = new IC[586];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
V RCSV_9 = default;
V RMAP_10 = default;
V SLOTCAT_11 = default;
V roleOf_12 = default;
V CEILS_13 = default;
V catOf_14 = default;
V BIGR_15 = default;
V edgeR_16 = default;
V X_17 = default;
V RD_18 = default;
V sh_19 = default;
V uri_20 = default;
V b64_21 = default;
V geo0_22 = default;
V reg_23 = default;
V r1_24 = default;
V IC_25 = default;
V NEED_26 = default;
V FIX_27 = default;
V RLAB_28 = default;
V RDOT_29 = default;
V FISHB_30 = default;
V BOARDH_31 = default;
V RODH_32 = default;
V MAPB_33 = default;
V SEASON_34 = default;
V MAPGRASS_35 = default;
V MAPROAD_36 = default;
V MAPDEAD_37 = default;
V MTB_38 = default;
V MTF_39 = default;
V MBU_40 = default;
V natSS_41 = default;
V n1_42 = default;
V natSkel_43 = default;
V natE_44 = default;
V natTree_45 = default;
V natBush_46 = default;
V natMap_47 = default;
V WIC_48 = default;
V rnd_49 = default;
V RAIN_50 = default;
V SNOW_51 = default;
V SPK_52 = default;
V mp_53 = default;
V plain_54 = default;
uri_20 = Fn((V _self55, int _argc56, V u_62, V _a59, V _a60, V _a61, V[] _rest57) => {
V i_63 = default;
V head_64 = default;
V body_65 = default;
if ((!(Truthy(u_62)) || !string.Equals(Typeof(u_62), "string"))) {
return ((V)(""));
}
if (SEqS(u_62, "data:image/gif;base64,R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==")) {
return ((V)(""));
}
if (!SEqN(InvokeC(u_62, "indexOf", ref _ic[0], ((V)("data:image/svg+xml"))), 0D)) {
return u_62;
}
i_63 = InvokeC(u_62, "indexOf", ref _ic[1], ((V)(",")));
head_64 = InvokeC(u_62, "slice", ref _ic[2], ((V)(0D)), Add(i_63, ((V)(1D))));
body_65 = InvokeC(u_62, "slice", ref _ic[3], Add(i_63, ((V)(1D))));
return (Truthy(InvokeC(NewRegExp(RX0, ";base64,$", ""), "test", ref _ic[4], head_64)) ? Call(b64_21, V.Undef, body_65) : Call(G("decodeURIComponent"), V.Undef, body_65));
return default;
}, 1, "uri", false);
b64_21 = Fn((V _self66, int _argc67, V s_73, V _a70, V _a71, V _a72, V[] _rest68) => {
V A_74 = default;
V bytes_75 = default;
V buf_76 = default;
V bits_77 = default;
V i_78 = default;
V v_79 = default;
V @out_80 = default;
V j_81 = default;
V b_82 = default;
V cp_83 = default;
A_74 = ((V)("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/"));
bytes_75 = Arr();
buf_76 = ((V)(0D));
bits_77 = ((V)(0D));
{
i_78 = ((V)(0D));
while (true) {
if (!(Lt(i_78, GetC(s_73, "length", ref _ic[5])))) break;
v_79 = InvokeC(A_74, "indexOf", ref _ic[6], GetK(s_73, i_78));
if (LtN(v_79, 0D)) {
goto _cont84;
}
buf_76 = ((V)(((double)(ToInt32(((double)(ToInt32(ToNum(buf_76)) << (int)(ToUint32(6D) & 31)))) | ToInt32(ToNum(v_79))))));
bits_77 = Add(bits_77, ((V)(6D)));
if (GeN(bits_77, 8D)) {
bits_77 = ((V)((ToNum(bits_77) - 8D)));
InvokeC(bytes_75, "push", ref _ic[7], ((V)(((double)(ToInt32(((double)(ToInt32(ToNum(buf_76)) >> (int)(ToUint32(ToNum(bits_77)) & 31)))) & ToInt32(255D))))));
}
_cont84: ;
PostInc(ref i_78, 1D);
}
}
@out_80 = ((V)(""));
j_81 = ((V)(0D));
while (Lt(j_81, GetC(bytes_75, "length", ref _ic[8]))) {
b_82 = GetIdx(bytes_75, PostInc(ref j_81, 1D));
if (LtN(b_82, 128D)) {
cp_83 = b_82;
} else {
if (LtN(b_82, 224D)) {
cp_83 = ((V)(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(b_82)) & ToInt32(31D)))) << (int)(ToUint32(6D) & 31)))) | ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_75, PostInc(ref j_81, 1D)))) & ToInt32(63D))))))));
} else {
if (LtN(b_82, 240D)) {
cp_83 = ((V)(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(b_82)) & ToInt32(15D)))) << (int)(ToUint32(12D) & 31)))) | ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_75, PostInc(ref j_81, 1D)))) & ToInt32(63D)))) << (int)(ToUint32(6D) & 31))))))) | ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_75, PostInc(ref j_81, 1D)))) & ToInt32(63D))))))));
} else {
cp_83 = ((V)(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(b_82)) & ToInt32(7D)))) << (int)(ToUint32(18D) & 31)))) | ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_75, PostInc(ref j_81, 1D)))) & ToInt32(63D)))) << (int)(ToUint32(12D) & 31))))))) | ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_75, PostInc(ref j_81, 1D)))) & ToInt32(63D)))) << (int)(ToUint32(6D) & 31))))))) | ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_75, PostInc(ref j_81, 1D)))) & ToInt32(63D))))))));
}
}
}
@out_80 = Add(@out_80, InvokeC(G("String"), "fromCodePoint", ref _ic[9], cp_83));
}
return @out_80;
return default;
}, 1, "b64", false);
reg_23 = Fn((V _self85, int _argc86, V id_92, V _a89, V _a90, V _a91, V[] _rest87) => {
V s_93 = default;
V e_94 = default;
V b_95 = default;
if (Truthy(GetK(GetC(X_17, "CAT", ref _ic[10]), ((V)(JsStrBuf.Begin().S("R:").V(id_92).End()))))) {
return GetK(GetC(X_17, "CAT", ref _ic[11]), ((V)(JsStrBuf.Begin().S("R:").V(id_92).End())));
}
s_93 = GetC(GetC(X_17, "RM", ref _ic[12]), "s", ref _ic[13]);
e_94 = GetC(GetC(X_17, "RM", ref _ic[14]), "e", ref _ic[15]);
b_95 = GetC(X_17, "BIG", ref _ic[16]);
if (Truthy(geo0_22)) {
Set(GetC(X_17, "RM", ref _ic[18]), "s", GetC(geo0_22, "s", ref _ic[17]));
Set(GetC(X_17, "RM", ref _ic[20]), "e", GetC(geo0_22, "e", ref _ic[19]));
Set(X_17, "BIG", GetC(geo0_22, "b", ref _ic[21]));
}
try {
return InvokeC(sh_19, "rnReg", ref _ic[22], id_92);
} finally {
Set(GetC(X_17, "RM", ref _ic[23]), "s", s_93);
Set(GetC(X_17, "RM", ref _ic[24]), "e", e_94);
Set(X_17, "BIG", b_95);
}
return default;
}, 1, "reg", false);
natSkel_43 = Fn((V _self96, int _argc97, V i_103, V _a100, V _a101, V _a102, V[] _rest98) => {
V L_104 = default;
V grow_105 = default;
L_104 = Arr();
grow_105 = Fn((V _arrowThis119, int _argc106, V x_112, V y_113, V a_114, V len_115, V[] _rest107) => {
V ex_120 = default;
double ey_121 = 0;
double n_122 = 0;
V w_116 = default;
V d_117 = default;
V k_118 = default;
w_116 = (_argc106 > 4 ? _rest107[0] : V.Undef);
d_117 = (_argc106 > 5 ? _rest107[1] : V.Undef);
k_118 = (_argc106 > 6 ? _rest107[2] : V.Undef);
ex_120 = Add(x_112, ((V)((FdLibm.Sin(ToNum(a_114)) * ToNum(len_115)))));
ey_121 = (ToNum(y_113) - (FdLibm.Cos(ToNum(a_114)) * ToNum(len_115)));
InvokeC(L_104, "push", ref _ic[25], Arr(x_112, y_113, ex_120, ((V)(ey_121)), w_116, d_117));
if (GeN(d_117, 3D)) {
return default;
}
n_122 = (SEqN(d_117, 0D) ? 3D : (2D + (LtN(Call(rnd_49, V.Undef, Add(((V)((ToNum(i_103) * 50D))), k_118), ((V)(81D))), 0.5) ? 1D : 0D)));
{
double j_123 = 0;
j_123 = 0D;
while (true) {
if (!((j_123 < n_122))) break;
double sp_125 = 0;
sp_125 = (((j_123 - ((n_122 - 1D) / 2D)) * (SEqN(d_117, 0D) ? 0.62 : 0.55)) + ((ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_103) * 50D) + (ToNum(k_118) * 7D)) + j_123))), ((V)(82D)))) - 0.5) * 0.35));
Call(grow_105, V.Undef, ex_120, ((V)(ey_121)), Add(a_114, ((V)(sp_125))), ((V)((ToNum(len_115) * (0.72 + (ToNum(Call(rnd_49, V.Undef, Add(Add(((V)((ToNum(i_103) * 50D))), k_118), ((V)(j_123))), ((V)(83D)))) * 0.12))))), ((V)((ToNum(w_116) * 0.62))), Add(d_117, ((V)(1D))), ((V)((((ToNum(k_118) * 4D) + j_123) + 1D))));
j_123++;
}
}
return default;
}, 7, "", true);
Call(grow_105, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(((ToNum(Call(rnd_49, V.Undef, i_103, ((V)(84D)))) - 0.5) * 0.12))), ((V)(16D)), ((V)(4.6)), ((V)(0D)), ((V)(1D)));
return L_104;
return default;
}, 1, "natSkel", false);
natTree_45 = Fn((V _self126, int _argc127, V i_133, V x_134, V y_135, V s_136, V[] _rest128) => {
V L_140 = default;
V leaf_141 = default;
V bark_142 = default;
V barkHi_143 = default;
JsStrBuf o_144 = null;
JsStrBuf lb_145 = null;
JsStrBuf lh_146 = null;
V ends_147 = default;
double cx_148 = 0;
double cy_149 = 0;
V CL_150 = default;
V show_151 = default;
V v_137 = default;
V mx_138 = default;
V mix_139 = default;
v_137 = (_argc127 > 4 ? _rest128[0] : V.Undef);
mx_138 = (_argc127 > 5 ? _rest128[1] : V.Undef);
mix_139 = (_argc127 > 6 ? _rest128[2] : V.Undef);
L_140 = Call(natSkel_43, V.Undef, i_133);
leaf_141 = Call(natSS_41, V.Undef, ((V)(0.06)), ((V)(0.85)), v_137);
bark_142 = Call(mix_139, V.Undef, ((V)("#5d5650")), ((V)("#6b4a2e")), v_137);
barkHi_143 = Call(mix_139, V.Undef, ((V)("#8a8278")), ((V)("#a07a52")), v_137);
o_144 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_134).S(" ").V(y_135).S(") scale(").V(s_136).S(")\"><ellipse cx=\"7\" cy=\"23\" rx=\"").V(Call(n1_42, V.Undef, ((V)((10D + (12D * ToNum(leaf_141))))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((3D + (2.4 * ToNum(leaf_141))))))).S("\" fill=\"#16200c\" opacity=\"").V(InvokeC(((V)((0.22 + (0.2 * ToNum(leaf_141))))), "toFixed", ref _ic[26], ((V)(2D)))).S("\" filter=\"url(#mpNatBlur)\"/>").End());
lb_145 = new JsStrBuf("");
lh_146 = new JsStrBuf("");
InvokeC(L_140, "forEach", ref _ic[27], Fn((V _arrowThis169, int _argc152, V _a154, V _a155, V _a156, V _a157, V[] _rest153) => {
V x0_160 = default;
V y0_162 = default;
V x1_164 = default;
V y1_166 = default;
V w_168 = default;
{ V _t158 = ListOf(_a154);
{ V _t159 = GetIdx(_t158, 0D);
x0_160 = _t159; }
{ V _t161 = GetIdx(_t158, 1D);
y0_162 = _t161; }
{ V _t163 = GetIdx(_t158, 2D);
x1_164 = _t163; }
{ V _t165 = GetIdx(_t158, 3D);
y1_166 = _t165; }
{ V _t167 = GetIdx(_t158, 4D);
w_168 = _t167; }
}
lb_145.S("<path d=\"M").V(Call(n1_42, V.Undef, x0_160)).S(" ").V(Call(n1_42, V.Undef, y0_162)).S("L").V(Call(n1_42, V.Undef, x1_164)).S(" ").V(Call(n1_42, V.Undef, y1_166)).S("\" stroke-width=\"").V(Call(n1_42, V.Undef, w_168)).S("\"/>");
lh_146.S("M").V(Call(n1_42, V.Undef, ((V)((ToNum(x0_160) - (ToNum(w_168) * 0.25)))))).S(" ").V(Call(n1_42, V.Undef, y0_162)).S("L").V(Call(n1_42, V.Undef, ((V)((ToNum(x1_164) - (ToNum(w_168) * 0.2)))))).S(" ").V(Call(n1_42, V.Undef, y1_166));
return default;
}, 1, "", true));
o_144.S("<g stroke=\"").V(Call(mix_139, V.Undef, bark_142, ((V)("#000000")), ((V)(0.35)))).S("\" stroke-linecap=\"round\" fill=\"none\" transform=\"translate(0.5 0.3)\">").S(lb_145.Str).S("</g><g stroke=\"").V(bark_142).S("\" stroke-linecap=\"round\" fill=\"none\">").S(lb_145.Str).S("</g><path d=\"").S(lh_146.Str).S("\" stroke=\"").V(barkHi_143).S("\" stroke-width=\"0.6\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.8\"/>").S("<path d=\"M-2.6 22q-3 0.2 -5.4 -0.8M2.6 22q3 0.3 5.6 -0.6M0 22q0.6 0.8 1.6 1.4\" stroke=\"").V(bark_142).S("\" stroke-width=\"1.5\" stroke-linecap=\"round\" fill=\"none\"/>");
ends_147 = InvokeC(L_140, "filter", ref _ic[28], Fn((V _arrowThis177, int _argc170, V q_176, V _a173, V _a174, V _a175, V[] _rest171) => {
return (GeN(GetIdx(q_176, 5D), 2D) ? V.True : V.False);
}, 1, "", true));
cx_148 = (ToNum(InvokeC(ends_147, "reduce", ref _ic[29], Fn((V _arrowThis186, int _argc178, V a_184, V q_185, V _a182, V _a183, V[] _rest179) => {
return Add(a_184, GetIdx(q_185, 2D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(ends_147, "length", ref _ic[30])));
cy_149 = (ToNum(InvokeC(ends_147, "reduce", ref _ic[31], Fn((V _arrowThis195, int _argc187, V a_193, V q_194, V _a191, V _a192, V[] _rest188) => {
return Add(a_193, GetIdx(q_194, 3D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(ends_147, "length", ref _ic[32])));
CL_150 = Arr();
InvokeC(ends_147, "forEach", ref _ic[34], Fn((V _arrowThis204, int _argc196, V q_202, V j_203, V _a200, V _a201, V[] _rest197) => {
double nn_205 = 0;
nn_205 = (SEqN(GetIdx(q_202, 5D), 3D) ? 19D : 9D);
{
double k_206 = 0;
k_206 = 0D;
while (true) {
if (!((k_206 < nn_205))) break;
V r_208 = default;
double a_209 = 0;
double d_210 = 0;
V px_211 = default;
V py_212 = default;
double lit_213 = 0;
r_208 = Call(rnd_49, V.Undef, ((V)((((ToNum(i_133) * 900D) + (ToNum(j_203) * 40D)) + k_206))), ((V)(91D)));
a_209 = (ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_133) * 900D) + (ToNum(j_203) * 40D)) + k_206))), ((V)(92D)))) * 6.283);
d_210 = ((SEqN(GetIdx(q_202, 5D), 3D) ? 5.8 : 4.4) * System.Math.Sqrt(ToNum(r_208)));
px_211 = Add(GetIdx(q_202, 2D), ((V)(((FdLibm.Cos(a_209) * d_210) * 1.2))));
py_212 = Add(GetIdx(q_202, 3D), ((V)(((FdLibm.Sin(a_209) * d_210) * 0.9))));
lit_213 = Max(0D, Min(1D, (((0.52 - ((ToNum(px_211) - cx_148) * 0.014)) - ((ToNum(py_212) - cy_149) * 0.024)) + ((ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_133) * 900D) + (ToNum(j_203) * 40D)) + k_206))), ((V)(93D)))) - 0.5) * 0.4))));
InvokeC(CL_150, "push", ref _ic[33], Arr(px_211, py_212, ((V)((1.9 + (ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_133) * 900D) + (ToNum(j_203) * 40D)) + k_206))), ((V)(94D)))) * 1.5)))), ((V)((ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_133) * 900D) + (ToNum(j_203) * 40D)) + k_206))), ((V)(95D)))) * 3.14))), ((V)(lit_213)), Call(rnd_49, V.Undef, ((V)((((ToNum(i_133) * 900D) + (ToNum(j_203) * 40D)) + k_206))), ((V)(96D)))));
k_206++;
}
}
return default;
}, 2, "", true));
show_151 = InvokeC(InvokeC(CL_150, "filter", ref _ic[35], Fn((V _arrowThis230, int _argc223, V c_229, V _a226, V _a227, V _a228, V[] _rest224) => {
return (LtN(GetIdx(c_229, 5D), ((ToNum(leaf_141) * 1.02) + 0.02)) ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[36], Fn((V _arrowThis222, int _argc214, V p2_220, V q2_221, V _a218, V _a219, V[] _rest215) => {
return ((V)((ToNum(GetIdx(p2_220, 4D)) - ToNum(GetIdx(q2_221, 4D)))));
}, 2, "", true));
if (Truthy(GetC(show_151, "length", ref _ic[37]))) {
V T_231 = default;
V P_232 = default;
JsStrBuf ms_233 = null;
JsStrBuf hi_234 = null;
V fa_235 = default;
T_231 = Arr(Call(mix_139, V.Undef, GetC(mx_138, "tr1", ref _ic[38]), ((V)("#0e1a08")), ((V)(0.38))), Call(mix_139, V.Undef, GetC(mx_138, "tr1", ref _ic[39]), ((V)("#0e1a08")), ((V)(0.12))), Call(mix_139, V.Undef, GetC(mx_138, "tr1", ref _ic[40]), GetC(mx_138, "tr0", ref _ic[41]), ((V)(0.38))), Call(mix_139, V.Undef, GetC(mx_138, "tr0", ref _ic[42]), GetC(mx_138, "tr1", ref _ic[43]), ((V)(0.3))), Call(mix_139, V.Undef, GetC(mx_138, "tr0", ref _ic[44]), ((V)("#fff4c0")), ((V)(0.12))));
P_232 = Arr(((V)("")), ((V)("")), ((V)("")), ((V)("")), ((V)("")));
ms_233 = new JsStrBuf("");
InvokeC(ends_147, "forEach", ref _ic[45], Fn((V _arrowThis243, int _argc236, V q_242, V _a239, V _a240, V _a241, V[] _rest237) => {
ms_233.V(Call(natE_44, V.Undef, Add(GetIdx(q_242, 2D), ((V)(0.6))), Add(GetIdx(q_242, 3D), ((V)(0.8))), ((V)(((SEqN(GetIdx(q_242, 5D), 3D) ? 5.6 : 4.4) * ToNum(leaf_141)))), ((V)(((SEqN(GetIdx(q_242, 5D), 3D) ? 4.6 : 3.6) * ToNum(leaf_141)))), ((V)(0D))));
return default;
}, 1, "", true));
InvokeC(show_151, "forEach", ref _ic[46], Fn((V _arrowThis251, int _argc244, V c_250, V _a247, V _a248, V _a249, V[] _rest245) => {
double k_252 = 0;
k_252 = Min(4D, System.Math.Floor((ToNum(GetIdx(c_250, 4D)) * 5D)));
OpSetK(P_232, ((V)(k_252)), 0, Call(natE_44, V.Undef, GetIdx(c_250, 0D), GetIdx(c_250, 1D), GetIdx(c_250, 2D), ((V)((ToNum(GetIdx(c_250, 2D)) * 0.72))), GetIdx(c_250, 3D)));
return default;
}, 1, "", true));
hi_234 = new JsStrBuf("");
InvokeC(InvokeC(show_151, "filter", ref _ic[47], Fn((V _arrowThis268, int _argc261, V c_267, V _a264, V _a265, V _a266, V[] _rest262) => {
return (GtN(GetIdx(c_267, 4D), 0.72) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[48], Fn((V _arrowThis260, int _argc253, V c_259, V _a256, V _a257, V _a258, V[] _rest254) => {
hi_234.V(Call(natE_44, V.Undef, ((V)((ToNum(GetIdx(c_259, 0D)) - 0.4))), ((V)((ToNum(GetIdx(c_259, 1D)) - 0.4))), ((V)((ToNum(GetIdx(c_259, 2D)) * 0.4))), ((V)((ToNum(GetIdx(c_259, 2D)) * 0.26))), GetIdx(c_259, 3D)));
return default;
}, 1, "", true));
o_144.S("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"-1.2 0 20;1.2 0 20;-1.2 0 20\" dur=\"").V(InvokeC(((V)((4.8 + (ToNum(i_133) * 0.7)))), "toFixed", ref _ic[49], ((V)(1D)))).S("s\" repeatCount=\"indefinite\" calcMode=\"spline\" keySplines=\"0.45 0 0.55 1;0.45 0 0.55 1\"/>").S("<ellipse cx=\"").V(Call(n1_42, V.Undef, ((V)((cx_148 + 2D))))).S("\" cy=\"").V(Call(n1_42, V.Undef, ((V)((cy_149 + 6D))))).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)((12D * ToNum(leaf_141)))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((6D * ToNum(leaf_141)))))).S("\" fill=\"#0e1a08\" opacity=\"").V(InvokeC(((V)((0.3 * ToNum(leaf_141)))), "toFixed", ref _ic[50], ((V)(2D)))).S("\" filter=\"url(#mpNatBlur)\"/>").S("<path d=\"").S(ms_233.Str).S("\" fill=\"").V(Call(mix_139, V.Undef, GetC(mx_138, "tr1", ref _ic[51]), ((V)("#0e1a08")), ((V)(0.45)))).S("\" opacity=\"").V(InvokeC(((V)((0.9 * ToNum(leaf_141)))), "toFixed", ref _ic[52], ((V)(2D)))).S("\"/>").V(InvokeC(InvokeC(P_232, "map", ref _ic[53], Fn((V _arrowThis277, int _argc269, V d_275, V k_276, V _a273, V _a274, V[] _rest270) => {
return ((V)((Truthy(d_275) ? JsStrBuf.Begin().S("<path d=\"").V(d_275).S("\" fill=\"").V(GetK(T_231, k_276)).S("\"/>").End() : "")));
}, 2, "", true)), "join", ref _ic[54], ((V)("")))).S((((hi_234.Str).Length != 0) ? string.Concat("<path d=\"", hi_234.Str, "\" fill=\"#fffbe0\" opacity=\"0.28\"/>") : ""));
fa_235 = Call(natSS_41, V.Undef, ((V)(0.75)), ((V)(1D)), v_137);
if (GtN(fa_235, 0.01)) {
JsStrBuf fr_278 = null;
fr_278 = JsStrBuf.Local("");
{
double k_279 = 0;
k_279 = 0D;
while (true) {
if (!((k_279 < 7D))) break;
V c_281 = default;
c_281 = GetIdx(show_151, System.Math.Floor((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_133) * 31D) + k_279))), ((V)(97D)))) * ToNum(GetC(show_151, "length", ref _ic[55])))));
if (Truthy((c_281 is var _t282 && !Truthy(_t282) ? _t282 : (GtN(GetIdx(c_281, 4D), 0.35) ? V.True : V.False)))) {
fr_278.V(Call(natE_44, V.Undef, GetIdx(c_281, 0D), ((V)((ToNum(GetIdx(c_281, 1D)) - 0.4))), ((V)(0.9)), ((V)(0.9)), ((V)(0D))));
}
k_279++;
}
}
o_144.S("<path d=\"").S(fr_278.Str).S("\" fill=\"").S((NumTruthy((ToNum(i_133) % 2D)) ? "#f4b4c8" : "#c8282e")).S("\" opacity=\"").V(InvokeC(((V)((0.9 * ToNum(fa_235)))), "toFixed", ref _ic[56], ((V)(2D)))).S("\"/>");
}
o_144.S("</g>");
}
if (LtN(leaf_141, 0.5)) {
o_144.S("<g opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.9;0.9;0\" dur=\"").V(Add(((V)(6D)), i_133)).S("s\" repeatCount=\"indefinite\"/><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;6 30\" dur=\"").V(Add(((V)(6D)), i_133)).S("s\" repeatCount=\"indefinite\"/><path d=\"").V(Call(natE_44, V.Undef, ((V)((-8D))), ((V)((-4D))), ((V)(1.4)), ((V)(0.8)), ((V)(0.6)))).S("\" fill=\"#8a6a3a\"/></g>");
}
return ((V)(string.Concat(o_144.Str, "</g>")));
return default;
}, 7, "natTree", false);
natBush_46 = Fn((V _self283, int _argc284, V i_290, V x_291, V y_292, V rx_293, V[] _rest285) => {
V leaf_298 = default;
V tw_299 = default;
JsStrBuf o_300 = null;
JsStrBuf tws_301 = null;
V T_302 = default;
V P_303 = default;
V ry_294 = default;
V v_295 = default;
V mx_296 = default;
V mix_297 = default;
ry_294 = (_argc284 > 4 ? _rest285[0] : V.Undef);
v_295 = (_argc284 > 5 ? _rest285[1] : V.Undef);
mx_296 = (_argc284 > 6 ? _rest285[2] : V.Undef);
mix_297 = (_argc284 > 7 ? _rest285[3] : V.Undef);
leaf_298 = Call(natSS_41, V.Undef, ((V)(0.08)), ((V)(0.8)), v_295);
tw_299 = Call(mix_297, V.Undef, ((V)("#5d5650")), ((V)("#5a4128")), v_295);
o_300 = JsStrBuf.Local(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(n1_42, V.Undef, Add(x_291, ((V)(3D))))).S("\" cy=\"").V(Call(n1_42, V.Undef, Add(y_292, ((V)((ToNum(ry_294) * 0.8)))))).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)((ToNum(rx_293) * 1.1))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((ToNum(ry_294) * 0.45))))).S("\" fill=\"#16200c\" opacity=\"0.3\" filter=\"url(#mpNatBlur)\"/>").End());
tws_301 = JsStrBuf.Local("");
{
double k_304 = 0;
k_304 = 0D;
while (true) {
if (!((k_304 < 9D))) break;
double a_306 = 0;
double l_307 = 0;
a_306 = (((-1.2) + (k_304 * 0.3)) + ((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 20D) + k_304))), ((V)(101D)))) - 0.5) * 0.2));
l_307 = (ToNum(ry_294) * (1D + (ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 20D) + k_304))), ((V)(102D)))) * 0.5)));
tws_301.S("M").V(Call(n1_42, V.Undef, Add(x_291, ((V)((((k_304 - 4D) * ToNum(rx_293)) * 0.08)))))).S(" ").V(Call(n1_42, V.Undef, Add(y_292, ((V)((ToNum(ry_294) * 0.6)))))).S("l").V(Call(n1_42, V.Undef, ((V)(((FdLibm.Sin(a_306) * l_307) * 1.3))))).S(" ").V(Call(n1_42, V.Undef, ((V)(((-FdLibm.Cos(a_306)) * l_307)))));
k_304++;
}
}
o_300.S("<path d=\"").S(tws_301.Str).S("\" stroke=\"").V(tw_299).S("\" stroke-width=\"0.9\" stroke-linecap=\"round\" fill=\"none\"/>");
T_302 = Arr(Call(mix_297, V.Undef, GetC(mx_296, "tr1", ref _ic[57]), ((V)("#0e1a08")), ((V)(0.38))), Call(mix_297, V.Undef, GetC(mx_296, "tr1", ref _ic[58]), ((V)("#0e1a08")), ((V)(0.12))), Call(mix_297, V.Undef, GetC(mx_296, "tr1", ref _ic[59]), GetC(mx_296, "tr0", ref _ic[60]), ((V)(0.38))), Call(mix_297, V.Undef, GetC(mx_296, "tr0", ref _ic[61]), GetC(mx_296, "tr1", ref _ic[62]), ((V)(0.3))), Call(mix_297, V.Undef, GetC(mx_296, "tr0", ref _ic[63]), ((V)("#fff4c0")), ((V)(0.12))));
P_303 = Arr(((V)("")), ((V)("")), ((V)("")), ((V)("")), ((V)("")));
if (GtN(leaf_298, 0.05)) {
o_300.S("<ellipse cx=\"").V(Call(n1_42, V.Undef, Add(x_291, ((V)(0.5))))).S("\" cy=\"").V(Call(n1_42, V.Undef, y_292)).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)(((ToNum(rx_293) * 0.9) * ToNum(leaf_298)))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)(((ToNum(ry_294) * 0.9) * ToNum(leaf_298)))))).S("\" fill=\"").V(Call(mix_297, V.Undef, GetC(mx_296, "tr1", ref _ic[64]), ((V)("#0e1a08")), ((V)(0.45)))).S("\" opacity=\"").V(InvokeC(((V)((0.9 * ToNum(leaf_298)))), "toFixed", ref _ic[65], ((V)(2D)))).S("\"/>");
}
{
double k_308 = 0;
k_308 = 0D;
while (true) {
if (!((k_308 < 110D))) break;
double a_310 = 0;
double r_311 = 0;
V px_312 = default;
double py_313 = 0;
double lit_314 = 0;
if (GtN(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 300D) + k_308))), ((V)(103D))), ((ToNum(leaf_298) * 1.02) + 0.02))) {
goto _cont309;
}
a_310 = (ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 300D) + k_308))), ((V)(104D)))) * 3.14);
r_311 = System.Math.Sqrt(ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 300D) + k_308))), ((V)(105D)))));
px_312 = Add(x_291, ((V)(((((FdLibm.Cos(a_310) * r_311) * ToNum(rx_293)) * 1.05) * (LtN(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 300D) + k_308))), ((V)(106D))), 0.5) ? (-1D) : 1D)))));
py_313 = (ToNum(Add(y_292, ((V)((ToNum(ry_294) * 0.4))))) - (((FdLibm.Sin(a_310) * r_311) * ToNum(ry_294)) * 1.5));
lit_314 = Max(0D, Min(1D, (((0.55 - (((ToNum(px_312) - ToNum(x_291)) / ToNum(rx_293)) * 0.25)) - (((py_313 - ToNum(y_292)) / ToNum(ry_294)) * 0.3)) + ((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 300D) + k_308))), ((V)(107D)))) - 0.5) * 0.35))));
OpSetK(P_303, ((V)(Min(4D, System.Math.Floor((lit_314 * 5D))))), 0, Call(natE_44, V.Undef, px_312, ((V)(py_313)), Add(((V)(1.3)), Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 300D) + k_308))), ((V)(108D)))), ((V)(1D)), ((V)((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 300D) + k_308))), ((V)(109D)))) * 3D)))));
_cont309: ;
k_308++;
}
}
o_300.V(InvokeC(InvokeC(P_303, "map", ref _ic[66], Fn((V _arrowThis323, int _argc315, V d_321, V k_322, V _a319, V _a320, V[] _rest316) => {
return ((V)((Truthy(d_321) ? JsStrBuf.Begin().S("<path d=\"").V(d_321).S("\" fill=\"").V(GetK(T_302, k_322)).S("\"/>").End() : "")));
}, 2, "", true)), "join", ref _ic[67], ((V)(""))));
if (GtN(v_295, 0.72)) {
JsStrBuf fl_324 = null;
fl_324 = JsStrBuf.Local("");
{
double k_325 = 0;
k_325 = 0D;
while (true) {
if (!((k_325 < 5D))) break;
fl_324.V(Call(natE_44, V.Undef, Add(x_291, ((V)((((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 9D) + k_325))), ((V)(110D)))) - 0.5) * ToNum(rx_293)) * 1.4)))), ((V)((ToNum(y_292) - ((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_290) * 9D) + k_325))), ((V)(111D)))) * ToNum(ry_294)) * 0.9)))), ((V)(0.6)), ((V)(0.6)), ((V)(0D))));
k_325++;
}
}
o_300.S("<path d=\"").S(fl_324.Str).S("\" fill=\"").S((NumTruthy((ToNum(i_290) % 2D)) ? "#fff2a0" : "#f6b8d0")).S("\" opacity=\"").V(InvokeC(Call(natSS_41, V.Undef, ((V)(0.72)), ((V)(1D)), v_295), "toFixed", ref _ic[68], ((V)(2D)))).S("\"/>");
}
return ((V)(o_300.Str));
return default;
}, 8, "natBush", false);
natMap_47 = Fn((V _self327, int _argc328, V v_334, V mx_335, V mix_336, V _a333, V[] _rest329) => {
double dead_337 = 0;
JsStrBuf B_338 = null;
V F_339 = default;
dead_337 = (1D - ToNum(v_334));
B_338 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs><clipPath id=\"mpNatClip\"><path clip-rule=\"evenodd\" d=\"").V(MAPGRASS_35).S(" ").V(MAPROAD_36).S("\"/></clipPath><filter id=\"mpNatBlur\" x=\"-40%\" y=\"-80%\" width=\"180%\" height=\"260%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter><filter id=\"mpNatBlur2\" x=\"-30%\" y=\"-60%\" width=\"160%\" height=\"220%\"><feGaussianBlur stdDeviation=\"7\"/></filter></defs><g clip-path=\"url(#mpNatClip)\">").End());
{
JsStrBuf lt_340 = null;
JsStrBuf dk_341 = null;
lt_340 = JsStrBuf.Local("");
dk_341 = JsStrBuf.Local("");
{
double k_342 = 0;
k_342 = 0D;
while (true) {
if (!((k_342 < 40D))) break;
double x_344 = 0;
double y_345 = 0;
V e_346 = default;
x_344 = (100D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_342)), ((V)(121D)))) * 690D));
y_345 = (72D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_342)), ((V)(122D)))) * 292D));
e_346 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(n1_42, V.Undef, ((V)(x_344)))).S("\" cy=\"").V(Call(n1_42, V.Undef, ((V)(y_345)))).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)((26D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_342)), ((V)(123D)))) * 40D)))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((10D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_342)), ((V)(124D)))) * 14D)))))).S("\"/>").End()));
if (NumTruthy((k_342 % 2D))) {
lt_340.V(e_346);
} else {
dk_341.V(e_346);
}
k_342++;
}
}
B_338.S("<g filter=\"url(#mpNatBlur2)\"><g fill=\"").V(Call(mix_336, V.Undef, Call(mix_336, V.Undef, ((V)("#c8b07a")), ((V)("#d8f0a0")), v_334), GetC(mx_335, "grass", ref _ic[69]), ((V)(0.4)))).S("\" opacity=\"0.32\">").S(lt_340.Str).S("</g><g fill=\"").V(Call(mix_336, V.Undef, Call(mix_336, V.Undef, ((V)("#4a3e26")), ((V)("#1e3a10")), v_334), GetC(mx_335, "grass", ref _ic[70]), ((V)(0.35)))).S("\" opacity=\"0.3\">").S(dk_341.Str).S("</g></g>");
}
if ((dead_337 > 0.02)) {
JsStrBuf pt_347 = null;
JsStrBuf ck_348 = null;
pt_347 = JsStrBuf.Local("");
ck_348 = JsStrBuf.Local("");
{
double k_349 = 0;
k_349 = 0D;
while (true) {
if (!((k_349 < 14D))) break;
pt_347.S("<ellipse cx=\"").V(Call(n1_42, V.Undef, ((V)((110D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_349)), ((V)(41D)))) * 660D)))))).S("\" cy=\"").V(Call(n1_42, V.Undef, ((V)((80D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_349)), ((V)(42D)))) * 270D)))))).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)((14D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_349)), ((V)(43D)))) * 22D)))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((5D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_349)), ((V)(44D)))) * 6D)))))).S("\"/>");
k_349++;
}
}
{
double k_351 = 0;
k_351 = 0D;
while (true) {
if (!((k_351 < 26D))) break;
double x_353 = 0;
double y_354 = 0;
x_353 = (110D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_351)), ((V)(51D)))) * 660D));
y_354 = (80D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_351)), ((V)(52D)))) * 270D));
ck_348.S("M").V(Call(n1_42, V.Undef, ((V)(x_353)))).S(" ").V(Call(n1_42, V.Undef, ((V)(y_354))));
{
double j_355 = 0;
j_355 = 0D;
while (true) {
if (!((j_355 < 5D))) break;
x_353 = (x_353 + ((ToNum(Call(rnd_49, V.Undef, ((V)(((k_351 * 6D) + j_355))), ((V)(53D)))) - 0.5) * 12D));
y_354 = (y_354 + ((ToNum(Call(rnd_49, V.Undef, ((V)(((k_351 * 6D) + j_355))), ((V)(54D)))) - 0.5) * 6D));
ck_348.S("L").V(Call(n1_42, V.Undef, ((V)(x_353)))).S(" ").V(Call(n1_42, V.Undef, ((V)(y_354))));
if ((j_355 == 2D)) {
ck_348.S("m0 0l").V(Call(n1_42, V.Undef, ((V)(((ToNum(Call(rnd_49, V.Undef, ((V)(k_351)), ((V)(55D)))) - 0.5) * 8D))))).S(" ").V(Call(n1_42, V.Undef, ((V)(((ToNum(Call(rnd_49, V.Undef, ((V)(k_351)), ((V)(56D)))) - 0.5) * 5D))))).S("M").V(Call(n1_42, V.Undef, ((V)(x_353)))).S(" ").V(Call(n1_42, V.Undef, ((V)(y_354))));
}
j_355++;
}
}
k_351++;
}
}
B_338.S("<g fill=\"#8a7a50\" opacity=\"").V(InvokeC(((V)((0.45 * dead_337))), "toFixed", ref _ic[71], ((V)(2D)))).S("\" filter=\"url(#mpNatBlur)\">").S(pt_347.Str).S("</g><path d=\"").S(ck_348.Str).S("\" fill=\"none\" stroke=\"#3a2e1e\" stroke-width=\"0.7\" stroke-linecap=\"round\" opacity=\"").V(InvokeC(((V)((0.55 * Pow(dead_337, 1.1)))), "toFixed", ref _ic[72], ((V)(2D)))).S("\"/>");
}
{
V BL_357 = default;
V g0_358 = default;
V g1_359 = default;
V g2_360 = default;
BL_357 = Arr(((V)("")), ((V)("")), ((V)("")));
{
double k_361 = 0;
k_361 = 0D;
while (true) {
if (!((k_361 < 640D))) break;
double x_363 = 0;
double y_364 = 0;
double h_365 = 0;
double lean_366 = 0;
x_363 = (96D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_361)), ((V)(131D)))) * 694D));
y_364 = (70D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_361)), ((V)(132D)))) * 296D));
h_365 = (1.6 + (ToNum(Call(rnd_49, V.Undef, ((V)(k_361)), ((V)(133D)))) * 2.2));
lean_366 = (((ToNum(Call(rnd_49, V.Undef, ((V)(k_361)), ((V)(134D)))) - 0.5) * 1.6) + (dead_337 * 0.9));
OpSetK(BL_357, ((V)((k_361 % 3D))), 0, ((V)(JsStrBuf.Begin().S("M").V(Call(n1_42, V.Undef, ((V)(x_363)))).S(" ").V(Call(n1_42, V.Undef, ((V)(y_364)))).S("l").V(Call(n1_42, V.Undef, ((V)(lean_366)))).S(" ").V(Call(n1_42, V.Undef, ((V)((-h_365))))).End())));
k_361++;
}
}
g0_358 = Call(mix_336, V.Undef, ((V)("#9a8450")), Call(mix_336, V.Undef, GetC(mx_335, "grassD", ref _ic[73]), ((V)("#14300c")), ((V)(0.25))), v_334);
g1_359 = Call(mix_336, V.Undef, ((V)("#b9a066")), GetC(mx_335, "grassD", ref _ic[74]), v_334);
g2_360 = Call(mix_336, V.Undef, ((V)("#d4c088")), Call(mix_336, V.Undef, GetC(mx_335, "grass", ref _ic[75]), ((V)("#e8f8b0")), ((V)(0.35))), v_334);
B_338.S("<path d=\"").V(GetIdx(BL_357, 0D)).S("\" stroke=\"").V(g0_358).S("\" stroke-width=\"0.55\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.7\"/><path d=\"").V(GetIdx(BL_357, 1D)).S("\" stroke=\"").V(g1_359).S("\" stroke-width=\"0.5\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.6\"/><path d=\"").V(GetIdx(BL_357, 2D)).S("\" stroke=\"").V(g2_360).S("\" stroke-width=\"0.45\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.55\"/>");
}
if (GtN(v_334, 0.5)) {
V C_367 = default;
V P_368 = default;
C_367 = Arr(((V)("#ffffff")), ((V)("#ffe25a")), ((V)("#f4a8c8")), ((V)("#b9a0f0")));
P_368 = Arr(((V)("")), ((V)("")), ((V)("")), ((V)("")));
{
double k_369 = 0;
k_369 = 0D;
while (true) {
if (!((k_369 < 90D))) break;
double cx_371 = 0;
double cy_372 = 0;
cx_371 = (110D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_369)), ((V)(141D)))) * 660D));
cy_372 = (80D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_369)), ((V)(142D)))) * 270D));
{
double j_373 = 0;
j_373 = 0D;
while (true) {
if (!((j_373 < 3D))) break;
OpSetK(P_368, ((V)((k_369 % 4D))), 0, Call(natE_44, V.Undef, ((V)((cx_371 + ((ToNum(Call(rnd_49, V.Undef, ((V)(((k_369 * 3D) + j_373))), ((V)(143D)))) - 0.5) * 5D)))), ((V)((cy_372 + ((ToNum(Call(rnd_49, V.Undef, ((V)(((k_369 * 3D) + j_373))), ((V)(144D)))) - 0.5) * 3D)))), ((V)(0.55)), ((V)(0.45)), ((V)(0D))));
j_373++;
}
}
k_369++;
}
}
B_338.S("<g opacity=\"").V(InvokeC(Call(natSS_41, V.Undef, ((V)(0.5)), ((V)(1D)), v_334), "toFixed", ref _ic[76], ((V)(2D)))).S("\">").V(InvokeC(InvokeC(P_368, "map", ref _ic[77], Fn((V _arrowThis383, int _argc375, V d_381, V k_382, V _a379, V _a380, V[] _rest376) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_381).S("\" fill=\"").V(GetK(C_367, k_382)).S("\"/>").End()));
}, 2, "", true)), "join", ref _ic[78], ((V)("")))).S("</g>");
}
if ((dead_337 > 0.02)) {
B_338.S("<path d=\"").V(MAPGRASS_35).S("\" fill=\"#1e1a12\" opacity=\"").V(InvokeC(((V)((0.3 * dead_337))), "toFixed", ref _ic[79], ((V)(2D)))).S("\"/>");
}
B_338.S("</g>").V(InvokeC(InvokeC(MTB_38, "map", ref _ic[80], Fn((V _arrowThis398, int _argc384, V _a386, V i_390, V _a388, V _a389, V[] _rest385) => {
V x_393 = default;
V y_395 = default;
V s_397 = default;
{ V _t391 = ListOf(_a386);
{ V _t392 = GetIdx(_t391, 0D);
x_393 = _t392; }
{ V _t394 = GetIdx(_t391, 1D);
y_395 = _t394; }
{ V _t396 = GetIdx(_t391, 2D);
s_397 = _t396; }
}
return Call(natTree_45, V.Undef, i_390, x_393, y_395, s_397, v_334, mx_335, mix_336);
}, 2, "", true)), "join", ref _ic[81], ((V)(""))));
F_339 = Add(InvokeC(InvokeC(MBU_40, "map", ref _ic[82], Fn((V _arrowThis415, int _argc399, V _a401, V i_405, V _a403, V _a404, V[] _rest400) => {
V x_408 = default;
V y_410 = default;
V rx_412 = default;
V ry_414 = default;
{ V _t406 = ListOf(_a401);
{ V _t407 = GetIdx(_t406, 0D);
x_408 = _t407; }
{ V _t409 = GetIdx(_t406, 1D);
y_410 = _t409; }
{ V _t411 = GetIdx(_t406, 2D);
rx_412 = _t411; }
{ V _t413 = GetIdx(_t406, 3D);
ry_414 = _t413; }
}
return Call(natBush_46, V.Undef, i_405, x_408, y_410, rx_412, ry_414, v_334, mx_335, mix_336);
}, 2, "", true)), "join", ref _ic[83], ((V)(""))), InvokeC(InvokeC(MTF_39, "map", ref _ic[84], Fn((V _arrowThis430, int _argc416, V _a418, V i_422, V _a420, V _a421, V[] _rest417) => {
V x_425 = default;
V y_427 = default;
V s_429 = default;
{ V _t423 = ListOf(_a418);
{ V _t424 = GetIdx(_t423, 0D);
x_425 = _t424; }
{ V _t426 = GetIdx(_t423, 1D);
y_427 = _t426; }
{ V _t428 = GetIdx(_t423, 2D);
s_429 = _t428; }
}
return Call(natTree_45, V.Undef, Add(i_422, ((V)(2D))), x_425, y_427, s_429, v_334, mx_335, mix_336);
}, 2, "", true)), "join", ref _ic[85], ((V)(""))));
return NewObj(2).Put("B", ((V)(B_338.Str))).Put("F", F_339).V;
return default;
}, 3, "natMap", false);
plain_54 = Fn((V _self431, int _argc432, V o_438, V _a435, V _a436, V _a437, V[] _rest433) => {
return InvokeC(G("JSON"), "parse", ref _ic[87], InvokeC(G("JSON"), "stringify", ref _ic[86], o_438, Fn((V _self439, int _argc440, V k_446, V v_447, V _a444, V _a445, V[] _rest441) => {
return (string.Equals(Typeof(v_447), "function") ? V.Undef : v_447);
return default;
}, 2, "", false)));
return default;
}, 1, "plain", false);
RCSV_9 = Arr(((V)("uploads/tamagotchi_house_renovation_catalog-17d94edd.csv")), ((V)("uploads/tamagotchi_house_renovation_catalog.csv")));
RMAP_10 = NewObj(8).Put("MOV", ((V)("movie"))).Put("LIV", ((V)("living"))).Put("KIT", ((V)("kitchen"))).Put("BTH", ((V)("bathroom"))).Put("BED", ((V)("bedroom"))).Put("YRD", ((V)("backyard"))).Put("CLB", ((V)("dance"))).Put("BCH", ((V)("beach"))).V;
SLOTCAT_11 = NewObj(56).Put("Wall Surface", ((V)("Walls"))).Put("Wall & Backsplash", ((V)("Walls"))).Put("Walls / Fence", ((V)("Walls"))).Put("Doorway", ((V)("Walls"))).Put("Window Treatment", ((V)("Walls"))).Put("Entry & Divider", ((V)("Walls"))).Put("Kitchen Window", ((V)("Walls"))).Put("Window / Balcony", ((V)("Walls"))).Put("Club Entrance", ((V)("Walls"))).Put("Wall Sconces", ((V)("Walls"))).Put("Wall Hangings", ((V)("Walls"))).Put("Wall Art", ((V)("Walls"))).Put("Mirror", ((V)("Walls"))).Put("Lighting", ((V)("Walls"))).Put("Wall Accent", ((V)("Walls"))).Put("Wall Storage", ((V)("Walls"))).Put("Wall Accents", ((V)("Walls"))).Put("Club Wall Art", ((V)("Walls"))).Put("Wall Quote", ((V)("Walls"))).Put("Wall Sign", ((V)("Walls"))).Put("Floor Surface", ((V)("Floor"))).Put("Ground Cover", ((V)("Floor"))).Put("Area Rug", ((V)("Floor"))).Put("Center Rug", ((V)("Floor"))).Put("Floor Mat", ((V)("Floor"))).Put("Patio Textile", ((V)("Floor"))).Put("Bedroom Rug", ((V)("Floor"))).Put("Floor Runners", ((V)("Floor"))).Put("Ceiling & Trim", ((V)("Ceiling"))).Put("Ceiling & Exhaust", ((V)("Ceiling"))).Put("Ceiling & Ventilation", ((V)("Ceiling"))).Put("Ceiling & Truss", ((V)("Ceiling"))).Put("Overhead Light", ((V)("Ceiling"))).Put("Ceiling Light", ((V)("Ceiling"))).Put("Island Lighting", ((V)("Ceiling"))).Put("Bedroom Chandelier", ((V)("Ceiling"))).Put("Main Club Light", ((V)("Ceiling"))).Put("Pergola / Canopy", ((V)("Ceiling"))).Put("LED Light Design", ((V)("Ceiling"))).Put("Main Screen", ((V)("Electronics"))).Put("Projector / Player", ((V)("Electronics"))).Put("Speakers", ((V)("Electronics"))).Put("Snack Station", ((V)("Electronics"))).Put("Beverage Cooler", ((V)("Electronics"))).Put("Media Center", ((V)("Electronics"))).Put("Fridge Progression", ((V)("Electronics"))).Put("Cooking Range", ((V)("Electronics"))).Put("Dishwashing", ((V)("Electronics"))).Put("Beverage Maker", ((V)("Electronics"))).Put("Prep Appliance", ((V)("Electronics"))).Put("Bedroom Electronics", ((V)("Electronics"))).Put("DJ Console", ((V)("Electronics"))).Put("Turntables / Mixers", ((V)("Electronics"))).Put("Club Audio", ((V)("Electronics"))).Put("Atmospheric FX", ((V)("Electronics"))).Put("Club Entertainment", ((V)("Electronics"))).V;
roleOf_12 = Fn((V _arrowThis455, int _argc448, V r_454, V _a451, V _a452, V _a453, V[] _rest449) => {
return (GetC(r_454, "role", ref _ic[88]) is var _t456 && Truthy(_t456) ? _t456 : ((V)((SEqS(GetC(r_454, "slotName", ref _ic[92]), "Main Screen") ? "screen" : (SEqS(GetC(r_454, "slotName", ref _ic[91]), "Projector / Player") ? "player" : (Truthy(InvokeC(NewRegExp(RX1, "^(Speakers|Club Audio)$", ""), "test", ref _ic[90], GetC(r_454, "slotName", ref _ic[89]))) ? "spk" : ""))))));
}, 1, "", true);
CEILS_13 = NewRegExp(RX2, "Ceiling Light|Island Lighting|Bedroom Chandelier|Overhead Light", "");
catOf_14 = Fn((V _arrowThis464, int _argc457, V r_463, V _a460, V _a461, V _a462, V[] _rest458) => {
return (GetC(r_463, "catO", ref _ic[93]) is var _t466 && Truthy(_t466) ? _t466 : (Truthy(InvokeC(NewRegExp(RX4, "dartboard", "i"), "test", ref _ic[98], GetC(r_463, "name", ref _ic[97]))) ? ((V)("Walls")) : (Truthy(InvokeC(NewRegExp(RX3, "washer|dryer|dry-cleaning", "i"), "test", ref _ic[96], GetC(r_463, "name", ref _ic[95]))) ? ((V)("Electronics")) : (GetK(SLOTCAT_11, GetC(r_463, "slotName", ref _ic[94])) is var _t465 && Truthy(_t465) ? _t465 : ((V)("Furniture"))))));
}, 1, "", true);
BIGR_15 = NewObj(8).Put("living", ((V)(0.8))).Put("kitchen", ((V)(0.8))).Put("bathroom", ((V)(0.8))).Put("bedroom", ((V)(0.8))).Put("backyard", ((V)(0.72))).Put("dance", ((V)(0.8))).Put("movie", ((V)(0.8))).Put("beach", ((V)(0.72))).V;
edgeR_16 = Fn((V _arrowThis474, int _argc467, V y_473, V _a470, V _a471, V _a472, V[] _rest468) => {
double v_475 = 0;
if (LtN(y_473, 112D)) {
return ((V)(120D));
}
v_475 = ((400D - ToNum(y_473)) / 300D);
return ((V)(Max(0D, (426D - (600D * System.Math.Sqrt(Max(0D, (1D - (v_475 * v_475)))))))));
return default;
}, 1, "", true);
X_17 = GetC(G_8, "House3D", ref _ic[99]);
RD_18 = GetC(G_8, "RenoDraw", ref _ic[100]);
sh_19 = NewObj(11).Put("X", X_17).Put("SZ", NewObj(1).Put("a", NewObj(0).V).V).Put("rows", Arr()).Put("byId", New(G("Map"))).Put("texC", NewObj(0).V).Put("rnReg", Fn((V _self476, int _argc477, V id_483, V _a480, V _a481, V _a482, V[] _rest478) => {
V X_484 = default;
V key_485 = default;
V r_486 = default;
V Dr_487 = default;
V src_488 = default;
V A_489 = default;
V L_490 = default;
V fit_491 = default;
V k_492 = default;
X_484 = GetC(_self476, "X", ref _ic[101]);
key_485 = ((V)(JsStrBuf.Begin().S("R:").V(id_483).End()));
if (Truthy(GetK(GetC(X_484, "CAT", ref _ic[102]), key_485))) {
return GetK(GetC(X_484, "CAT", ref _ic[103]), key_485);
}
r_486 = (GetC(_self476, "byId", ref _ic[104]) is var _t493 && !Truthy(_t493) ? _t493 : InvokeC(GetC(_self476, "byId", ref _ic[105]), "get", ref _ic[106], id_483));
if (!(Truthy(r_486))) {
return V.Null;
}
Dr_487 = InvokeC(_self476, "rnDraw", ref _ic[107], r_486, ((V)(0D)));
if (Truthy((((!(Truthy(Dr_487)) || !(Truthy(GetC(Dr_487, "src", ref _ic[108])))) ? V.True : V.False) is var _t494 && Truthy(_t494) ? _t494 : GetC(Dr_487, "surf", ref _ic[109])))) {
return V.Null;
}
src_488 = GetK(GetC(X_484, "CAT", ref _ic[110]), ((V)(JsStrBuf.Begin().S("rv_").V(GetC(r_486, "id", ref _ic[111])).S("_").V(GetC(r_486, "tier", ref _ic[112])).S("_0_").V(GetC(InvokeC(_self476, "rnOpt", ref _ic[113], r_486), "st", ref _ic[114])).End())));
if (!(Truthy(src_488))) {
return V.Null;
}
A_489 = Object_assign(NewObj(0).V, src_488);
L_490 = InvokeC(_self476, "rnLayer", ref _ic[115], r_486, Dr_487);
InvokeC(Arr(((V)("fx")), ((V)("layers")), ((V)("wrap")), ((V)("glow")), ((V)("small")), ((V)("face")), ((V)("sign")), ((V)("txt"))), "forEach", ref _ic[116], Fn((V _arrowThis502, int _argc495, V k_501, V _a498, V _a499, V _a500, V[] _rest496) => {
return (DeleteK(A_489, k_501) ? V.True : V.False);
}, 1, "", true));
if (!SEqS(GetC(A_489, "anim", ref _ic[117]), "tv")) {
Delete(A_489, "anim");
}
Object_assign(A_489, NewObj(10).Put("id", key_485).Put("reno", id_483).Put("rL", L_490).Put("n", GetC(r_486, "name", ref _ic[118])).Put("room", GetK(RMAP_10, GetC(r_486, "room", ref _ic[119]))).Put("lv", GetC(r_486, "lv", ref _ic[120])).Put("price", GetC(r_486, "cost", ref _ic[121])).Put("arch", (GetC(src_488, "arch", ref _ic[122]) is var _t504 && Truthy(_t504) ? _t504 : InvokeC(GetIdx(InvokeC(((V)(ToStrS((GetC(Dr_487, "arch", ref _ic[123]) is var _t503 && Truthy(_t503) ? _t503 : ((V)("")))))), "split", ref _ic[124], ((V)("."))), 0D), "replace", ref _ic[125], NewRegExp(RX5, "^#", ""), ((V)(""))))).Put("cols", Array_from(NewObj(1).Put("length", ((V)(Max(1D, ToNum(GetC((GetC(r_486, "colors", ref _ic[126]) is var _t505 && Truthy(_t505) ? _t505 : Arr()), "length", ref _ic[127])))))).V, Fn((V _arrowThis512, int _argc506, V _a508, V _a509, V _a510, V _a511, V[] _rest507) => {
return GetIdx((GetC(src_488, "cols", ref _ic[128]) is var _t513 && Truthy(_t513) ? _t513 : Arr(NewObj(0).V)), 0D);
}, 0, "", true))).Put("_z0", (GetC(src_488, "zs", ref _ic[129]) is var _t514 && Truthy(_t514) ? _t514 : ((V)(1D)))).V);
if (!(Truthy(GetC(A_489, "act", ref _ic[130])))) {
V nm_515 = default;
nm_515 = ((V)(ToStrS((GetC(A_489, "n", ref _ic[131]) is var _t516 && Truthy(_t516) ? _t516 : ((V)(""))))));
if (Truthy(InvokeC(NewRegExp(RX6, "arcade|pinball|pong|billiards|hockey|dance-mat|rhythm|game", "i"), "test", ref _ic[132], nm_515))) {
Set(A_489, "act", ((V)("play")));
Set(A_489, "use", NewObj(2).Put("x", ((V)((-28D)))).Put("z", ((V)(50D))).V);
Set(A_489, "anim", ((V)("pulse")));
} else {
if (Truthy(InvokeC(NewRegExp(RX7, "\\bDJ\\b|decks|turntable|booth", "i"), "test", ref _ic[133], nm_515))) {
Set(A_489, "act", ((V)("party")));
}
}
}
if (Truthy(((SEqS(GetC(A_489, "arch", ref _ic[134]), "shower") ? V.True : V.False) is var _t519 && Truthy(_t519) ? _t519 : ((SEqS(GetC(A_489, "act", ref _ic[135]), "wash") ? V.True : V.False) is var _t518 && !Truthy(_t518) ? _t518 : InvokeC(NewRegExp(RX8, "shower", "i"), "test", ref _ic[137], ((V)(ToStrS((GetC(A_489, "n", ref _ic[136]) is var _t517 && Truthy(_t517) ? _t517 : ((V)(""))))))))))) {
Set(A_489, "act", ((V)("shower")));
}
if (Truthy(((!(Truthy(GetC(A_489, "act", ref _ic[138]))) ? V.True : V.False) is var _t521 && !Truthy(_t521) ? _t521 : InvokeC(NewRegExp(RX9, "Greenery|Planter|Plant Beds|Houseplant", "i"), "test", ref _ic[140], ((V)(ToStrS((GetC(r_486, "slotName", ref _ic[139]) is var _t520 && Truthy(_t520) ? _t520 : ((V)("")))))))))) {
Set(A_489, "act", ((V)("water")));
if (!(Truthy(GetC(A_489, "use", ref _ic[141])))) {
Set(A_489, "use", NewObj(2).Put("x", ((V)((-((ToNum((GetC(A_489, "w", ref _ic[142]) is var _t522 && Truthy(_t522) ? _t522 : ((V)(40D)))) / 2D) + 14D))))).Put("z", ((V)(12D))).V);
}
}
if (SEqS(L_490, "floor")) {
Delete(A_489, "mount");
} else {
Set(A_489, "mount", ((V)("wall")));
if (GetC(A_489, "elev", ref _ic[143]).IsNullish) {
Set(A_489, "elev", ((V)(60D)));
}
}
if (SEqS(L_490, "floor")) {
V sn_523 = default;
sn_523 = ((V)(ToStrS((GetC(r_486, "slotName", ref _ic[144]) is var _t524 && Truthy(_t524) ? _t524 : ((V)(""))))));
if (Truthy((GetC(src_488, "small", ref _ic[145]) is var _t525 && Truthy(_t525) ? _t525 : InvokeC(NewRegExp(RX10, "Clutter|Decor|Amenities|Bedroom Electronics|Reading Light|Prep Appliance|Beverage Maker", ""), "test", ref _ic[146], sn_523)))) {
Set(A_489, "small", ((V)(1D)));
Set(A_489, "noBlock", ((V)(1D)));
} else {
if (Truthy((GetC(Dr_487, "top", ref _ic[147]) is var _t526 && Truthy(_t526) ? _t526 : InvokeC(NewRegExp(RX11, "Table|Counter|Cabinetry|Island|Nightstand|Bedside|Drawer Chest|Vanity|Desk|Media Rack|Shelving|Club Bar|Cart|Stump", ""), "test", ref _ic[148], sn_523)))) {
V th_527 = default;
th_527 = (GetC(src_488, "topH", ref _ic[149]) is var _t528 && Truthy(_t528) ? _t528 : ((V)(0D)));
if (!(Truthy(th_527))) {
try {
InvokeC(InvokeC(src_488, "build", ref _ic[154], InvokeC(X_484, "pal", ref _ic[153], src_488, ((V)(0D))), ((V)(""))), "forEach", ref _ic[155], Fn((V _arrowThis536, int _argc529, V s0_535, V _a532, V _a533, V _a534, V[] _rest530) => {
return InvokeC(GetC(s0_535, "pts", ref _ic[151]), "forEach", ref _ic[152], Fn((V _arrowThis544, int _argc537, V q_543, V _a540, V _a541, V _a542, V[] _rest538) => {
if ((Gt(GetIdx(q_543, 1D), th_527) && (System.Math.Abs(ToNum(GetIdx(q_543, 0D))) < (ToNum(GetC(src_488, "w", ref _ic[150])) * 0.45)))) {
th_527 = GetIdx(q_543, 1D);
}
return default;
}, 1, "", true));
}, 1, "", true));
} catch (System.Exception _ex545) {
V e_546 = default;
e_546 = Caught(_ex545);

}
}
if (GtN(th_527, 8D)) {
Set(A_489, "rTop", th_527);
}
}
}
}
if (!(Truthy(GetC(X_484, "_rTopW", ref _ic[156])))) {
V tb_547 = default;
tb_547 = GetC(X_484, "topOf", ref _ic[157]);
Set(X_484, "topOf", Fn((V _arrowThis555, int _argc548, V t_554, V _a551, V _a552, V _a553, V[] _rest549) => {
V D0_556 = default;
D0_556 = GetK(GetC(X_484, "CAT", ref _ic[158]), t_554);
return (Truthy((D0_556 is var _t559 && !Truthy(_t559) ? _t559 : GetC(D0_556, "reno", ref _ic[161]))) ? ((V)((ToNum((GetC(D0_556, "rTop", ref _ic[159]) is var _t557 && Truthy(_t557) ? _t557 : ((V)(0D)))) * ToNum((GetC(D0_556, "zs", ref _ic[160]) is var _t558 && Truthy(_t558) ? _t558 : ((V)(1D))))))) : Call(tb_547, V.Undef, t_554));
return default;
}, 1, "", true));
Set(X_484, "_rTopW", ((V)(1D)));
}
fit_491 = GetK((GetC(G("window"), "RenoFit", ref _ic[162]) is var _t560 && Truthy(_t560) ? _t560 : NewObj(0).V), id_483);
if (Truthy((fit_491 is var _t561 && !Truthy(_t561) ? _t561 : ((System.Math.Abs((ToNum(fit_491) - 1D)) > 0.001) ? V.True : V.False)))) {
Set(A_489, "zs", ((V)((ToNum((GetC(A_489, "zs", ref _ic[163]) is var _t562 && Truthy(_t562) ? _t562 : ((V)(1D)))) * ToNum(fit_491)))));
OpSet(A_489, "w", 2, fit_491);
OpSet(A_489, "d", 2, fit_491);
if (Truthy(GetC(A_489, "use", ref _ic[164]))) {
Set(A_489, "use", Object_assign(NewObj(0).V, GetC(A_489, "use", ref _ic[165]), NewObj(2).Put("x", ((V)((ToNum(GetC(GetC(A_489, "use", ref _ic[166]), "x", ref _ic[167])) * ToNum(fit_491))))).Put("z", ((V)((ToNum(GetC(GetC(A_489, "use", ref _ic[168]), "z", ref _ic[169])) * ToNum(fit_491))))).V));
}
if (Truthy(GetC(A_489, "seats", ref _ic[170]))) {
Set(A_489, "seats", InvokeC(GetC(A_489, "seats", ref _ic[174]), "map", ref _ic[175], Fn((V _arrowThis570, int _argc563, V q_569, V _a566, V _a567, V _a568, V[] _rest564) => {
return Object_assign(NewObj(0).V, q_569, NewObj(3).Put("x", ((V)((ToNum(GetC(q_569, "x", ref _ic[171])) * ToNum(fit_491))))).Put("z", ((V)((ToNum(GetC(q_569, "z", ref _ic[172])) * ToNum(fit_491))))).Put("h", ((V)((ToNum(GetC(q_569, "h", ref _ic[173])) * ToNum(fit_491))))).V);
}, 1, "", true)));
}
}
k_492 = GetK(((GetC(_self476, "SZ", ref _ic[176]) is var _t571 && !Truthy(_t571) ? _t571 : GetC(GetC(_self476, "SZ", ref _ic[177]), "a", ref _ic[178])) is var _t572 && Truthy(_t572) ? _t572 : NewObj(0).V), GetC(A_489, "arch", ref _ic[179]));
if (Truthy((k_492 is var _t573 && !Truthy(_t573) ? _t573 : ((System.Math.Abs((ToNum(k_492) - 1D)) > 0.001) ? V.True : V.False)))) {
Set(A_489, "zs", ((V)((ToNum((GetC(A_489, "zs", ref _ic[180]) is var _t574 && Truthy(_t574) ? _t574 : ((V)(1D)))) * ToNum(k_492)))));
OpSet(A_489, "w", 2, k_492);
OpSet(A_489, "d", 2, k_492);
if (Truthy(GetC(A_489, "use", ref _ic[181]))) {
Set(A_489, "use", Object_assign(NewObj(0).V, GetC(A_489, "use", ref _ic[182]), NewObj(2).Put("x", ((V)((ToNum(GetC(GetC(A_489, "use", ref _ic[183]), "x", ref _ic[184])) * ToNum(k_492))))).Put("z", ((V)((ToNum(GetC(GetC(A_489, "use", ref _ic[185]), "z", ref _ic[186])) * ToNum(k_492))))).V));
}
if (Truthy(GetC(A_489, "seats", ref _ic[187]))) {
Set(A_489, "seats", InvokeC(GetC(A_489, "seats", ref _ic[191]), "map", ref _ic[192], Fn((V _arrowThis582, int _argc575, V q_581, V _a578, V _a579, V _a580, V[] _rest576) => {
return Object_assign(NewObj(0).V, q_581, NewObj(3).Put("x", ((V)((ToNum(GetC(q_581, "x", ref _ic[188])) * ToNum(k_492))))).Put("z", ((V)((ToNum(GetC(q_581, "z", ref _ic[189])) * ToNum(k_492))))).Put("h", ((V)((ToNum(GetC(q_581, "h", ref _ic[190])) * ToNum(k_492))))).V);
}, 1, "", true)));
}
Set(A_489, "_uk", k_492);
}
SetK(GetC(X_484, "CAT", ref _ic[193]), key_485, A_489);
return A_489;
return default;
}, 1, "rnReg", false)).Put("rnDraw", Fn((V _self583, int _argc584, V r_590, V ci_591, V rot_592, V st_593, V[] _rest585) => {
V D_595 = default;
V txt_594 = default;
txt_594 = (_argc584 > 4 ? _rest585[0] : V.Undef);
if (!(Truthy(r_590))) {
return V.Null;
}
Set(_self583, "rnDone", (GetC(_self583, "rnDone", ref _ic[194]) is var _t596 && Truthy(_t596) ? _t596 : NewObj(0).V));
D_595 = V.Null;
try {
D_595 = InvokeC(GetC(G("window"), "RenoDraw", ref _ic[195]), "draw", ref _ic[196], r_590, Invoke(_self583, "rnOpt", r_590, ci_591, rot_592, st_593, txt_594));
} catch (System.Exception _ex597) {
V e_598 = default;
e_598 = Caught(_ex597);
InvokeC(G("console"), "warn", ref _ic[198], ((V)("reno")), GetC(r_590, "id", ref _ic[197]), e_598);
}
SetK(GetC(_self583, "rnDone", ref _ic[199]), GetC(r_590, "id", ref _ic[200]), ((V)(1D)));
return D_595;
return default;
}, 5, "rnDraw", false)).Put("rnOpt", Fn((V _self599, int _argc600, V r_606, V ci_607, V rot_608, V st_609, V[] _rest601) => {
V txt_610 = default;
txt_610 = (_argc600 > 4 ? _rest601[0] : V.Undef);
return NewObj(5).Put("ci", ((V)(0D))).Put("st", (!st_609.IsNullish ? st_609 : (Truthy(GetC(r_606, "modes", ref _ic[202])) ? GetIdx(GetC(r_606, "modes", ref _ic[201]), 0D) : ((V)(""))))).Put("txt", (txt_610 is var _t611 && Truthy(_t611) ? _t611 : ((V)("")))).Put("ex", ((V)(""))).Put("rot", (rot_608.IsNullish ? V.Null : rot_608)).V;
return default;
}, 5, "rnOpt", false)).Put("rnLayer", Fn((V _self612, int _argc613, V r_619, V D_620, V _a617, V _a618, V[] _rest614) => {
if (Truthy((InvokeC(CEILS_13, "test", ref _ic[204], GetC(r_619, "slotName", ref _ic[203])) is var _t621 && Truthy(_t621) ? _t621 : (SEqS(GetC(D_620, "mount", ref _ic[205]), "ceil") ? V.True : V.False)))) {
return ((V)("ceil"));
}
if ((SEqS(GetC(D_620, "mount", ref _ic[206]), "wall") || (SEqS(Call(catOf_14, V.Undef, r_619), "Walls") && !(Truthy(InvokeC(NewRegExp(RX12, "Storage", ""), "test", ref _ic[208], GetC(r_619, "slotName", ref _ic[207]))))))) {
return ((V)("wall"));
}
return ((V)("floor"));
return default;
}, 2, "rnLayer", false)).Put("tightBB", Fn((V _self622, int _argc623, V Dr_629, V f_630, V _a627, V _a628, V[] _rest624) => {
V C_631 = default;
V g_632 = default;
if ((!(Truthy(Dr_629)) || !(Truthy(GetC(Dr_629, "svg", ref _ic[209]))))) {
return V.Null;
}
C_631 = (GetC(_self622, "_tbb", ref _ic[210]) is var _t633 && Truthy(_t633) ? _t633 : Set(_self622, "_tbb", New(G("Map"))));
g_632 = InvokeC(C_631, "get", ref _ic[212], GetC(Dr_629, "svg", ref _ic[211]));
if (SEq(g_632, V.Undef)) {
g_632 = V.Null;
try {
V d_634 = default;
V s_635 = default;
V b_636 = default;
d_634 = InvokeC(G("document"), "createElement", ref _ic[213], ((V)("div")));
Set(GetC(d_634, "style", ref _ic[214]), "cssText", ((V)("position:fixed;left:-9999px;top:0;visibility:hidden")));
Set(d_634, "innerHTML", GetC(Dr_629, "svg", ref _ic[215]));
InvokeC(GetC(G("document"), "body", ref _ic[216]), "appendChild", ref _ic[217], d_634);
s_635 = InvokeC(d_634, "querySelector", ref _ic[218], ((V)("svg")));
b_636 = (s_635 is var _t637 && !Truthy(_t637) ? _t637 : InvokeC(s_635, "getBBox", ref _ic[219]));
InvokeC(d_634, "remove", ref _ic[220]);
if (Truthy(((b_636 is var _t638 && !Truthy(_t638) ? _t638 : (GtN(GetC(b_636, "width", ref _ic[221]), 1D) ? V.True : V.False)) is var _t639 && !Truthy(_t639) ? _t639 : (GtN(GetC(b_636, "height", ref _ic[222]), 1D) ? V.True : V.False)))) {
g_632 = Arr(GetC(b_636, "x", ref _ic[223]), GetC(b_636, "y", ref _ic[224]), GetC(b_636, "width", ref _ic[225]), GetC(b_636, "height", ref _ic[226]));
}
} catch (System.Exception _ex640) {
V e_641 = default;
e_641 = Caught(_ex640);

}
if (GtN(GetC(C_631, "size", ref _ic[227]), 300D)) {
InvokeC(C_631, "clear", ref _ic[228]);
}
InvokeC(C_631, "set", ref _ic[230], GetC(Dr_629, "svg", ref _ic[229]), g_632);
}
return (g_632 is var _t642 && !Truthy(_t642) ? _t642 : Arr(((V)((ToNum(GetIdx(g_632, 0D)) * ToNum(f_630)))), ((V)((ToNum(GetIdx(g_632, 1D)) * ToNum(f_630)))), ((V)((ToNum(GetIdx(g_632, 2D)) * ToNum(f_630)))), ((V)((ToNum(GetIdx(g_632, 3D)) * ToNum(f_630))))));
return default;
}, 2, "tightBB", false)).Put("rnTex", Fn((V _self643, int _argc644, V id_650, V slot_651, V _a648, V _a649, V[] _rest645) => {
V r_652 = default;
V key_653 = default;
V D_654 = default;
V s_655 = default;
V lastP_656 = default;
r_652 = InvokeC(GetC(_self643, "byId", ref _ic[231]), "get", ref _ic[232], id_650);
if (!(Truthy(r_652))) {
return ((V)(""));
}
key_653 = ((V)(JsStrBuf.Begin().V(id_650).S("|").V(slot_651).End()));
Set(_self643, "texC", (GetC(_self643, "texC", ref _ic[233]) is var _t657 && Truthy(_t657) ? _t657 : NewObj(0).V));
if ((SEqS(slot_651, "wallS") || SEqS(slot_651, "board"))) {
V D0_658 = default;
if (HasProperty(GetC(_self643, "texC", ref _ic[234]), key_653)) {
return GetK(GetC(_self643, "texC", ref _ic[235]), key_653);
}
D0_658 = InvokeC(_self643, "rnDraw", ref _ic[236], r_652, ((V)(0D)));
return SetK(GetC(_self643, "texC", ref _ic[243]), key_653, (!(Truthy(D0_658)) ? ((V)("")) : (SEqS(slot_651, "board") ? (GetC(D0_658, "board", ref _ic[237]) is var _t659 && Truthy(_t659) ? _t659 : ((V)(""))) : ((V)((Truthy(GetC(D0_658, "side", ref _ic[242])) ? JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, InvokeC(GetC(D0_658, "side", ref _ic[240]), "replace", ref _ic[241], ((V)("<svg ")), ((V)("<svg preserveAspectRatio=\"none\" "))))).End() : ""))))));
}
if (Truthy(GetK(GetC(_self643, "texC", ref _ic[244]), key_653))) {
return GetK(GetC(_self643, "texC", ref _ic[245]), key_653);
}
D_654 = InvokeC(_self643, "rnDraw", ref _ic[246], r_652, ((V)(0D)));
if ((!(Truthy(D_654)) || !(Truthy(GetC(D_654, "svg", ref _ic[247]))))) {
return ((V)(""));
}
if ((SEqS(slot_651, "fenceR") && !(Truthy(GetC(D_654, "svgR", ref _ic[248]))))) {
return ((V)(""));
}
s_655 = InvokeC((SEqS(slot_651, "fenceR") ? GetC(D_654, "svgR", ref _ic[249]) : GetC(D_654, "svg", ref _ic[250])), "replace", ref _ic[251], ((V)("<svg ")), ((V)("<svg preserveAspectRatio=\"none\" ")));
lastP_656 = Fn((V _arrowThis667, int _argc660, V q_666, V _a663, V _a664, V _a665, V[] _rest661) => {
return InvokeC(q_666, "replace", ref _ic[252], NewRegExp(RX13, "<path [^>]*\\/>(?=<\\/svg>$)", ""), ((V)("")));
}, 1, "", true);
if (Truthy(((SEqS(slot_651, "ceil") ? V.True : V.False) is var _t668 && !Truthy(_t668) ? _t668 : GetC(D_654, "ceilRoom", ref _ic[253])))) {
return SetK(GetC(_self643, "texC", ref _ic[258]), key_653, ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, InvokeC(GetC(D_654, "ceilRoom", ref _ic[256]), "replace", ref _ic[257], ((V)("<svg ")), ((V)("<svg preserveAspectRatio=\"none\" "))))).End())));
}
if (SEqS(slot_651, "ceil")) {
s_655 = InvokeC(InvokeC(s_655, "replace", ref _ic[259], ((V)("viewBox=\"0 0 80 56\"")), ((V)("viewBox=\"0 0 80 26\""))), "replace", ref _ic[260], NewRegExp(RX14, "<\\/defs>((?:<path [^>]*\\/>){3})", ""), ((V)("</defs>")));
s_655 = Call(lastP_656, V.Undef, Call(lastP_656, V.Undef, s_655));
} else {
s_655 = Call(lastP_656, V.Undef, s_655);
if (SEqS(slot_651, "wall")) {
V m_669 = default;
m_669 = InvokeC(s_655, "match", ref _ic[261], NewRegExp(RX15, "<\\/defs><path d=\"[^\"]*\" fill=\"([^\"]*)\"", ""));
if (Truthy(m_669)) {
s_655 = InvokeC(s_655, "replace", ref _ic[262], ((V)("</defs>")), ((V)(JsStrBuf.Begin().S("</defs><rect x=\"-1\" y=\"-1\" width=\"82\" height=\"58\" fill=\"").V(GetIdx(m_669, 1D)).S("\"/>").End())));
}
}
}
return SetK(GetC(_self643, "texC", ref _ic[263]), key_653, ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, s_655)).End())));
return default;
}, 2, "rnTex", false)).V;
geo0_22 = V.Null;
r1_24 = Fn((V _arrowThis677, int _argc670, V v_676, V _a673, V _a674, V _a675, V[] _rest671) => {
return ((V)((Round((ToNum(v_676) * 10D)) / 10D)));
}, 1, "", true);
IC_25 = NewObj(30).Put("sauna", ((V)("M4 20h16 M6 20v-6h12v6 M8 11c0-1.5 1-1.5 1-3s-1-1.5-1-3 M12 11c0-1.5 1-1.5 1-3s-1-1.5-1-3 M16 11c0-1.5 1-1.5 1-3s-1-1.5-1-3"))).Put("shower", ((V)("M4 21V7a4 4 0 0 1 4-4h2a4 4 0 0 1 4 4 M10 7h8l-1 3h-6z M12 13v2 M15 13.5v2 M18 13v2 M13.5 17.5v2 M16.5 17.5v2"))).Put("watch", ((V)("M3 6h18v11H3z M8 21h8 M12 17v4"))).Put("snuggle", ((V)("M12 20s-7.5-4.6-7.5-10.2A4.2 4.2 0 0 1 12 7.2a4.2 4.2 0 0 1 7.5 2.6C19.5 15.4 12 20 12 20z"))).Put("feed", ((V)("M4 12h16a8 8 0 0 1-16 0z M9 8c0-1.5 1-1.5 1-3 M14 8c0-1.5 1-1.5 1-3"))).Put("nap", ((V)("M20 14.5A8 8 0 1 1 9.5 4a6.5 6.5 0 0 0 10.5 10.5z"))).Put("sit", ((V)("M5 11V9a3 3 0 0 1 3-3h8a3 3 0 0 1 3 3v2 M3 11h18v6H3z M5 17v2 M19 17v2"))).Put("dance", ((V)("M9 18V6l10-2v12 M9 18a2.5 2.5 0 1 1-5 0a2.5 2.5 0 0 1 5 0z M19 16a2.5 2.5 0 1 1-5 0a2.5 2.5 0 0 1 5 0z"))).Put("snack", ((V)("M12 3a9 9 0 1 0 9 9 3 3 0 0 1-3-3 3 3 0 0 1-3-3 3 3 0 0 1-3-3z M8.5 11h.01 M12 15.5h.01 M15.5 13h.01"))).Put("cook", ((V)("M4 10h16v4a6 6 0 0 1-6 6h-4a6 6 0 0 1-6-6z M2 10h20 M9 6.5c0-1 1-1 1-2.5 M14 6.5c0-1 1-1 1-2.5"))).Put("bath", ((V)("M3 12h18v2a6 6 0 0 1-6 6H9a6 6 0 0 1-6-6z M6 12V6.5a2.5 2.5 0 0 1 5 0 M7 20l-1 2 M17 20l1 2"))).Put("wash", ((V)("M12 3s6 7 6 11a6 6 0 0 1-12 0c0-4 6-11 6-11z"))).Put("lights", ((V)("M9 18h6 M10 21h4 M12 3a6 6 0 0 0-4 10.5c.7.7 1 1.5 1 2.5h6c0-1 .3-1.8 1-2.5A6 6 0 0 0 12 3z"))).Put("ride", ((V)("M3 19c5 3 13 3 18 0 M8 16v-5l3-5 2 2h3l2 3-2 1.5V16"))).Put("play", ((V)("M4 13h7v7H4z M13 13h7v7h-7z M8.5 4h7v7h-7z"))).Put("perform", ((V)("M12 3a3 3 0 0 1 3 3v5a3 3 0 0 1-6 0V6a3 3 0 0 1 3-3z M6 11a6 6 0 0 0 12 0 M12 17v4"))).Put("party", ((V)("M12 3l2.2 5.6L20 9.5l-4.6 3.8L17 19.5 12 16.2 7 19.5l1.6-6.2L4 9.5l5.8-.9z"))).Put("swing", ((V)("M4 3h16 M6 3v15 M18 3v15 M9.5 3v11 M14.5 3v11 M8.5 14h7"))).Put("splash", ((V)("M3 15c2-2 4-2 6 0s4 2 6 0 4-2 6 0 M3 20c2-2 4-2 6 0s4 2 6 0 4-2 6 0 M12 3v7 M9 7.5l3 3 3-3"))).Put("dig", ((V)("M15 3l6 6 M18 6l-7 7 M11 13l-2-2-5 5a2.8 2.8 0 0 0 4 4l5-5z"))).Put("bounce", ((V)("M4 18h16 M6 18l2-4 M18 18l-2-4 M12 12a3 3 0 1 0 0-6 3 3 0 0 0 0 6z M12 3v1"))).Put("slide", ((V)("M4 20V6 M4 8h4 M8 8l12 12 M4 13h3"))).Put("swim", ((V)("M2 18c2-1.5 4-1.5 6 0s4 1.5 6 0 4-1.5 6 0 M2 13.5c2-1.5 4-1.5 6 0s4 1.5 6 0 4-1.5 6 0 M14 6a2.5 2.5 0 1 0 .01 0z"))).Put("fish", ((V)("M3 12c3-4.5 9-5.5 13-1-4 4.5-10 3.5-13 1z M16 11l5-3.5v9L16 13 M7.5 11h.01"))).Put("shell", ((V)("M12 20c-5 0-8-3-8-7 0-5 4-9 8-9s8 4 8 9c0 4-3 7-8 7z M12 20V7 M8 19l1-11 M16 19l-1-11"))).Put("sun", ((V)("M12 8a4 4 0 1 0 .01 0z M12 2v2 M12 20v2 M2 12h2 M20 12h2 M5 5l1.4 1.4 M17.6 17.6L19 19 M5 19l1.4-1.4 M17.6 6.4L19 5"))).Put("roast", ((V)("M4 20l9-9 M13.5 5.5a3 3 0 1 1 4.2 4.2 3 3 0 0 1-4.2-4.2z M6 22c-2-2-1-5 1-6 0 2 2 2 2 4"))).Put("build", ((V)("M3 20h18 M5 20v-8h5v8 M14 20v-6h5v6 M5 12l2.5-3 2.5 3 M7.5 9V4l3 1.2-3 1.2"))).Put("surf", ((V)("M4 20C9 6 15 3 20 4c1 5-1 11-16 16z M8 16l8-8"))).Put("treat", ((V)("M8 11a4 4 0 1 1 8 0 M7 11h10l-5 10z M12 7V4"))).V;
NEED_26 = NewObj(4).Put("h", NewObj(3).Put("ic", GetC(IC_25, "feed", ref _ic[264])).Put("col", ((V)("#f28a1e"))).Put("low", ((V)("Hungry..."))).V).Put("c", NewObj(3).Put("ic", GetC(IC_25, "wash", ref _ic[265])).Put("col", ((V)("#2ea3dc"))).Put("low", ((V)("Itchy..."))).V).Put("e", NewObj(3).Put("ic", GetC(IC_25, "nap", ref _ic[266])).Put("col", ((V)("#5470e6"))).Put("low", ((V)("Sleepy..."))).V).Put("f", NewObj(3).Put("ic", GetC(IC_25, "party", ref _ic[267])).Put("col", ((V)("#a24ef0"))).Put("low", ((V)("Bored..."))).V).V;
FIX_27 = NewObj(7).Put("kitchen", ((V)("h"))).Put("bathroom", ((V)("c"))).Put("bedroom", ((V)("e"))).Put("dance", ((V)("f"))).Put("backyard", ((V)("f"))).Put("movie", ((V)("f"))).Put("beach", ((V)("f"))).V;
RLAB_28 = NewObj(9).Put("living", ((V)("Living Room"))).Put("kitchen", ((V)("Kitchen"))).Put("bathroom", ((V)("Bathroom"))).Put("bedroom", ((V)("Bedroom"))).Put("backyard", ((V)("Backyard"))).Put("dance", ((V)("Dance Room"))).Put("movie", ((V)("Movie Room"))).Put("beach", ((V)("Beach"))).Put("style", ((V)("Walls & Floors"))).V;
RDOT_29 = NewObj(9).Put("living", ((V)("#e3946a"))).Put("kitchen", ((V)("#f2c255"))).Put("bathroom", ((V)("#5cc8f0"))).Put("bedroom", ((V)("#8fa7c9"))).Put("backyard", ((V)("#7fbd5e"))).Put("dance", ((V)("#8f7bff"))).Put("movie", ((V)("#c46a3e"))).Put("beach", ((V)("#e8b860"))).Put("style", ((V)("#c9a85a"))).V;
FISHB_30 = ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, ((V)("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-14 -14 28 28\"><g><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -2;0 0\" dur=\"1.6s\" repeatCount=\"indefinite\"/><circle r=\"11.5\" fill=\"#ffffff\" stroke=\"#45189a\" stroke-width=\"2\"/><path d=\"M-7 0c2.4-3.6 7-4.4 10-0.8-3 3.6-7.6 2.8-10 0.8z M3 -0.8l4-2.8v6.4l-4-2.6\" fill=\"#3fb0e0\" stroke=\"#1d4a9a\" stroke-width=\"1\" stroke-linejoin=\"round\"/><circle cx=\"-3.6\" cy=\"-1\" r=\"0.9\" fill=\"#1d4a9a\"/></g></svg>")))).End()));
BOARDH_31 = ((V)("<svg width=\"120\" height=\"120\" viewBox=\"0 0 120 120\" style=\"overflow:visible\"><ellipse cx=\"60\" cy=\"112\" rx=\"50\" ry=\"8\" fill=\"#0e4a6a\" opacity=\"0.25\"/><path d=\"M10 106Q58 90 112 103Q64 118 10 106Z\" fill=\"#ffe066\" stroke=\"#8a5d00\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/><path d=\"M22 105Q60 97 100 103\" stroke=\"#e2554a\" stroke-width=\"2.6\" fill=\"none\"/><path d=\"M4 108q-6-4-2-9M8 112q-8 0-10-5\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>"));
RODH_32 = ((V)("<svg width=\"120\" height=\"120\" viewBox=\"0 0 120 120\" style=\"overflow:visible\"><path d=\"M66 78L118 18\" stroke=\"#6a4a2a\" stroke-width=\"3\" stroke-linecap=\"round\"/><path d=\"M118 18Q128 60 126 98\" stroke=\"#ffffff\" stroke-width=\"1\" fill=\"none\"/><g><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 2.5;0 0\" dur=\"1.4s\" repeatCount=\"indefinite\"/><circle cx=\"126\" cy=\"99\" r=\"3.4\" fill=\"#e2554a\" stroke=\"#ffffff\" stroke-width=\"1.2\"/></g><ellipse cx=\"126\" cy=\"103\" rx=\"7\" ry=\"2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.2\" opacity=\"0.8\"/></svg>"));
MAPB_33 = NewObj(8).Put("bedroom", NewObj(4).Put("sil", ((V)("M182 152 L204 102 H304 L326 152 H318 V206 H190 V152 Z"))).Put("lk", Arr(((V)(190D)), ((V)(150D)), ((V)(128D)), ((V)(56D)))).Put("lab", Arr(((V)(254D)), ((V)(128D)))).Put("c", Arr(((V)(254D)), ((V)(170D)))).V).Put("kitchen", NewObj(4).Put("sil", ((V)("M188 206 H320 V275 H188 Z"))).Put("lk", Arr(((V)(190D)), ((V)(208D)), ((V)(128D)), ((V)(66D)))).Put("lab", Arr(((V)(240D)), ((V)(292D)))).Put("c", Arr(((V)(254D)), ((V)(240D)))).V).Put("living", NewObj(4).Put("sil", ((V)("M310 190 L334 150 H454 L478 190 H470 V275 H318 V190 Z"))).Put("lk", Arr(((V)(318D)), ((V)(190D)), ((V)(152D)), ((V)(84D)))).Put("lab", Arr(((V)(394D)), ((V)(302D)))).Put("c", Arr(((V)(394D)), ((V)(230D)))).V).Put("dance", NewObj(4).Put("sil", ((V)("M340 152 V126 A54 44 0 0 1 448 126 V152 Z"))).Put("lk", Arr(((V)(342D)), ((V)(92D)), ((V)(104D)), ((V)(58D)))).Put("lab", Arr(((V)(394D)), ((V)(64D)))).Put("c", Arr(((V)(394D)), ((V)(118D)))).V).Put("bathroom", NewObj(4).Put("sil", ((V)("M462 159 L482 129 H566 L586 159 H578 V216 H470 V159 Z"))).Put("lk", Arr(((V)(470D)), ((V)(159D)), ((V)(108D)), ((V)(56D)))).Put("lab", Arr(((V)(524D)), ((V)(144D)))).Put("c", Arr(((V)(524D)), ((V)(177D)))).V).Put("backyard", NewObj(4).Put("sil", ((V)("M600 198 H732 V301 H600 Z"))).Put("lk", Arr(((V)(606D)), ((V)(206D)), ((V)(120D)), ((V)(90D)))).Put("lab", Arr(((V)(666D)), ((V)(328D)))).Put("c", Arr(((V)(666D)), ((V)(250D)))).V).Put("movie", NewObj(4).Put("sil", ((V)("M470 275 V215 H578 V275 Z"))).Put("lk", Arr(((V)(472D)), ((V)(223D)), ((V)(104D)), ((V)(48D)))).Put("lab", Arr(((V)(524D)), ((V)(282D)))).Put("c", Arr(((V)(524D)), ((V)(250D)))).V).Put("beach", NewObj(4).Put("sil", ((V)("M590 66 C618 72 616 140 650 170 C684 200 784 190 782 228 L796 226 C806 150 756 82 640 64 C622 62 604 62 590 66 Z"))).Put("lk", Arr(((V)(654D)), ((V)(108D)), ((V)(100D)), ((V)(70D)))).Put("lab", Arr(((V)(716D)), ((V)(52D)))).Put("c", Arr(((V)(714D)), ((V)(140D)))).V).V;
SEASON_34 = NewObj(3).Put("sunny", NewObj(6).Put("grass", Arr(((V)("#a2a68c")), ((V)("#7fd35a")))).Put("sand", Arr(((V)("#d6cfb6")), ((V)("#ffe39e")))).Put("sea0", Arr(((V)("#b7c9cf")), ((V)("#a2f0ff")))).Put("sea1", Arr(((V)("#7e9aa8")), ((V)("#2fb4e8")))).Put("tr0", Arr(((V)("#b2bb98")), ((V)("#b4f27c")))).Put("tr1", Arr(((V)("#6f8262")), ((V)("#3f9c32")))).V).Put("rainy", NewObj(6).Put("grass", Arr(((V)("#8d977e")), ((V)("#62b04f")))).Put("sand", Arr(((V)("#bdb6a0")), ((V)("#ddcb94")))).Put("sea0", Arr(((V)("#8fa3ab")), ((V)("#86c8da")))).Put("sea1", Arr(((V)("#5d7684")), ((V)("#2f82a8")))).Put("tr0", Arr(((V)("#97a283")), ((V)("#8cc96e")))).Put("tr1", Arr(((V)("#56684c")), ((V)("#2f7a32")))).V).Put("snowy", NewObj(6).Put("grass", Arr(((V)("#d6dade")), ((V)("#f4f9fd")))).Put("sand", Arr(((V)("#d2d0c8")), ((V)("#eef0ee")))).Put("sea0", Arr(((V)("#b4c4cc")), ((V)("#c4ecf8")))).Put("sea1", Arr(((V)("#7d94a2")), ((V)("#4fa6d0")))).Put("tr0", Arr(((V)("#dfe4e6")), ((V)("#ffffff")))).Put("tr1", Arr(((V)("#7f9488")), ((V)("#4f8a6a")))).V).V;
MAPGRASS_35 = ((V)("M88 248 C82 176 146 84 266 68 C384 54 518 58 590 68 C618 72 616 140 650 170 C684 200 784 190 782 228 C772 298 708 356 558 364 C420 372 266 370 170 346 C114 332 92 294 88 248 Z"));
MAPROAD_36 = ((V)("M378 280 C374 310 358 336 345 366 L343 384 L407 384 L405 366 C401 340 415 312 413 280 Z M574 262 C590 260 596 264 604 266 L602 292 C590 288 584 286 574 284 Z"));
MAPDEAD_37 = NewObj(6).Put("grass", ((V)("#6c6746"))).Put("sand", ((V)("#c4b896"))).Put("sea0", ((V)("#9fb0b2"))).Put("sea1", ((V)("#5f7682"))).Put("tr0", ((V)("#8f7f58"))).Put("tr1", ((V)("#4f4230"))).V;
MTB_38 = Arr(Arr(((V)(124D)), ((V)(182D)), ((V)(1.1))), Arr(((V)(566D)), ((V)(128D)), ((V)(1D))));
MTF_39 = Arr(Arr(((V)(118D)), ((V)(252D)), ((V)(0.65))), Arr(((V)(160D)), ((V)(300D)), ((V)(0.9))), Arr(((V)(232D)), ((V)(336D)), ((V)(0.75))), Arr(((V)(500D)), ((V)(338D)), ((V)(0.75))));
MBU_40 = Arr(Arr(((V)(196D)), ((V)(276D)), ((V)(12D)), ((V)(7D))), Arr(((V)(314D)), ((V)(278D)), ((V)(10D)), ((V)(6D))), Arr(((V)(474D)), ((V)(278D)), ((V)(10D)), ((V)(6D))), Arr(((V)(574D)), ((V)(276D)), ((V)(11D)), ((V)(7D))));
natSS_41 = Fn((V _arrowThis687, int _argc678, V a_684, V b_685, V x_686, V _a683, V[] _rest679) => {
double t_688 = 0;
t_688 = Max(0D, Min(1D, ((ToNum(x_686) - ToNum(a_684)) / (ToNum(b_685) - ToNum(a_684)))));
return ((V)(((t_688 * t_688) * (3D - (2D * t_688)))));
return default;
}, 3, "", true);
n1_42 = Fn((V _arrowThis696, int _argc689, V x_695, V _a692, V _a693, V _a694, V[] _rest690) => {
return InvokeC(((V)((Round((ToNum(x_695) * 10D)) / 10D))), "toString", ref _ic[268]);
}, 1, "", true);
natE_44 = Fn((V _arrowThis708, int _argc697, V x_703, V y_704, V rx_705, V ry_706, V[] _rest698) => {
double c_709 = 0;
double s2_710 = 0;
V a_707 = default;
a_707 = (_argc697 > 4 ? _rest698[0] : V.Undef);
c_709 = FdLibm.Cos(ToNum(a_707));
s2_710 = FdLibm.Sin(ToNum(a_707));
return ((V)(JsStrBuf.Begin().S("M").V(Call(n1_42, V.Undef, ((V)((ToNum(x_703) - (ToNum(rx_705) * c_709)))))).S(" ").V(Call(n1_42, V.Undef, ((V)((ToNum(y_704) - (ToNum(rx_705) * s2_710)))))).S("a").V(Call(n1_42, V.Undef, rx_705)).S(" ").V(Call(n1_42, V.Undef, ry_706)).S(" ").N(Round((ToNum(a_707) * 57.3))).S(" 1 0 ").V(Call(n1_42, V.Undef, ((V)(((2D * ToNum(rx_705)) * c_709))))).S(" ").V(Call(n1_42, V.Undef, ((V)(((2D * ToNum(rx_705)) * s2_710))))).S("a").V(Call(n1_42, V.Undef, rx_705)).S(" ").V(Call(n1_42, V.Undef, ry_706)).S(" ").N(Round((ToNum(a_707) * 57.3))).S(" 1 0 ").V(Call(n1_42, V.Undef, ((V)((((-2D) * ToNum(rx_705)) * c_709))))).S(" ").V(Call(n1_42, V.Undef, ((V)((((-2D) * ToNum(rx_705)) * s2_710))))).S("Z").End()));
return default;
}, 5, "", true);
WIC_48 = NewObj(3).Put("sunny", Arr(((V)("Sunny")), ((V)("#e8a21c")), ((V)("M12 8a4 4 0 1 0 0.01 0Z M12 2.5v2 M12 19.5v2 M2.5 12h2 M19.5 12h2 M5.3 5.3l1.4 1.4 M17.3 17.3l1.4 1.4 M5.3 18.7l1.4-1.4 M17.3 6.7l1.4-1.4")))).Put("rainy", Arr(((V)("Rainy")), ((V)("#3f7fc8")), ((V)("M7 15a4 4 0 0 1 .6-8A5 5 0 0 1 17 8a3.5 3.5 0 0 1 0 7Z M8.5 18l-1 3 M12.5 18l-1 3 M16.5 18l-1 3")))).Put("snowy", Arr(((V)("Snowy")), ((V)("#4fa6d0")), ((V)("M12 3v18 M4.2 7.5l15.6 9 M4.2 16.5l15.6-9 M9.5 4.5 12 7l2.5-2.5 M9.5 19.5 12 17l2.5 2.5")))).V;
rnd_49 = Fn((V _arrowThis719, int _argc711, V i_717, V k_718, V _a715, V _a716, V[] _rest712) => {
double x_720 = 0;
x_720 = (FdLibm.Sin(((ToNum(i_717) * 127.1) + (ToNum(k_718) * 311.7))) * 43758.5453);
return ((V)((x_720 - System.Math.Floor(x_720))));
return default;
}, 2, "", true);
RAIN_50 = Array_from(NewObj(1).Put("length", ((V)(70D))).V, Fn((V _arrowThis729, int _argc721, V __727, V i_728, V _a725, V _a726, V[] _rest722) => {
double x_730 = 0;
double d_731 = 0;
x_730 = Round((ToNum(Call(rnd_49, V.Undef, i_728, ((V)(1D)))) * 900D));
d_731 = (0.55 + (ToNum(Call(rnd_49, V.Undef, i_728, ((V)(2D)))) * 0.35));
return NewObj(4).Put("id", ((V)(JsStrBuf.Begin().S("r").V(i_728).End()))).Put("v", ((V)(JsStrBuf.Begin().N(x_730).S(" -20;").N((x_730 - 28D)).S(" 405").End()))).Put("d", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(d_731)), "toFixed", ref _ic[269], ((V)(2D)))).S("s").End()))).Put("b", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((-ToNum(Call(rnd_49, V.Undef, i_728, ((V)(3D))))) * d_731))), "toFixed", ref _ic[270], ((V)(2D)))).S("s").End()))).V;
return default;
}, 2, "", true));
SNOW_51 = Array_from(NewObj(1).Put("length", ((V)(60D))).V, Fn((V _arrowThis740, int _argc732, V __738, V i_739, V _a736, V _a737, V[] _rest733) => {
double x_741 = 0;
double w_742 = 0;
double d_743 = 0;
x_741 = Round(((ToNum(Call(rnd_49, V.Undef, i_739, ((V)(4D)))) * 870D) - 10D));
w_742 = (8D + (ToNum(Call(rnd_49, V.Undef, i_739, ((V)(5D)))) * 14D));
d_743 = (6D + (ToNum(Call(rnd_49, V.Undef, i_739, ((V)(6D)))) * 6D));
return NewObj(5).Put("id", ((V)(JsStrBuf.Begin().S("s").V(i_739).End()))).Put("r", InvokeC(((V)((1.2 + (ToNum(Call(rnd_49, V.Undef, i_739, ((V)(7D)))) * 1.9)))), "toFixed", ref _ic[271], ((V)(1D)))).Put("v", ((V)(JsStrBuf.Begin().N(x_741).S(" -10;").N(H744((x_741 + w_742))).S(" 130;").N(H744((x_741 - w_742))).S(" 270;").N(H744((x_741 + (w_742 * 0.5)))).S(" 405").End()))).Put("d", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(d_743)), "toFixed", ref _ic[272], ((V)(1D)))).S("s").End()))).Put("b", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((-ToNum(Call(rnd_49, V.Undef, i_739, ((V)(8D))))) * d_743))), "toFixed", ref _ic[273], ((V)(1D)))).S("s").End()))).V;
return default;
}, 2, "", true));
SPK_52 = Arr(Arr(((V)(44D)), ((V)(110D))), Arr(((V)(150D)), ((V)(150D))), Arr(((V)(560D)), ((V)(92D))), Arr(((V)(812D)), ((V)(238D))), Arr(((V)(290D)), ((V)(330D))), Arr(((V)(120D)), ((V)(340D))), Arr(((V)(740D)), ((V)(92D))), Arr(((V)(480D)), ((V)(30D))), Arr(((V)(620D)), ((V)(330D))), Arr(((V)(30D)), ((V)(330D))), Arr(((V)(130D)), ((V)(230D))), Arr(((V)(790D)), ((V)(330D))), Arr(((V)(250D)), ((V)(34D))), Arr(((V)(574D)), ((V)(300D))), Arr(((V)(660D)), ((V)(372D))), Arr(((V)(96D)), ((V)(60D))));
mp_53 = NewObj(3).Put("mapVals", Fn((V _self745, int _argc746, V GS_752, V _a749, V _a750, V _a751, V[] _rest747) => {
V X_753 = default;
V L_754 = default;
V cur_755 = default;
double tier_756 = 0;
V mx_757 = default;
V nAll_758 = default;
V nOpen_759 = default;
double f0_760 = 0;
double vit_761 = 0;
double f_762 = 0;
V sea_763 = default;
V SP_764 = default;
V dk_765 = default;
V mm_766 = default;
V W_767 = default;
V S_768 = default;
V going_769 = default;
V ml_770 = default;
V tiles_771 = default;
V gB_772 = default;
X_753 = GetC(_self745, "X", ref _ic[274]);
L_754 = InvokeC(_self745, "lvl", ref _ic[275]);
cur_755 = GetC(GetC(_self745, "state", ref _ic[276]), "cur", ref _ic[277]);
tier_756 = (LtN(L_754, 5D) ? 0D : (LtN(L_754, 15D) ? 1D : (LtN(L_754, 25D) ? 2D : 3D)));
mx_757 = NewObj(17).Put("shabby", ((tier_756 == 0D) ? V.True : V.False)).Put("smoke", ((tier_756 >= 1D) ? V.True : V.False)).Put("fancy", ((tier_756 >= 3D) ? V.True : V.False)).Put("chimT", ((V)(((tier_756 == 0D) ? "rotate(-7 493 66)" : "rotate(0)")))).Put("sky0", ((V)(((tier_756 == 0D) ? "#b9cfdc" : "#9fd6f4")))).Put("sky1", ((V)(((tier_756 == 0D) ? "#e4ecef" : "#e8f6fc")))).Put("sunOp", ((V)(((tier_756 == 0D) ? 0.4 : 1D)))).Put("cloud", ((V)(((tier_756 == 0D) ? "#e6eaec" : "#ffffff")))).Put("hill", ((V)(((tier_756 == 0D) ? "#bcc79a" : "#b6d99a")))).Put("grass", ((V)(((tier_756 == 0D) ? "#a9b67e" : "#9fcf7a")))).Put("roof0", ((V)(((tier_756 == 0D) ? "#b88a6e" : ((tier_756 >= 3D) ? "#9a2a3a" : "#e3946a"))))).Put("roof1", ((V)(((tier_756 == 0D) ? "#8a6248" : ((tier_756 >= 3D) ? "#6a1a28" : "#c4651f"))))).Put("wall0", ((V)(((tier_756 == 0D) ? "#e0d4bc" : "#fbf1e2")))).Put("wall1", ((V)(((tier_756 == 0D) ? "#c4b496" : "#e8d4b4")))).Put("shingle", ((V)(((tier_756 == 0D) ? "#6a4a36" : ((tier_756 >= 3D) ? "#3f5bb8" : "#b25a38"))))).Put("eave", ((V)(((tier_756 == 0D) ? "#d9cdb5" : ((tier_756 >= 3D) ? "#ffd66b" : "#fffaf1"))))).Put("label", GetIdx(Arr(((V)("Run-down house")), ((V)("Cozy home")), ((V)("Lovely home")), ((V)("Royal palace"))), tier_756)).V;
nAll_758 = GetC(GetC(X_753, "RKEYS", ref _ic[278]), "length", ref _ic[279]);
nOpen_759 = GetC(InvokeC(GetC(X_753, "RKEYS", ref _ic[281]), "filter", ref _ic[282], Fn((V _arrowThis780, int _argc773, V rk_779, V _a776, V _a777, V _a778, V[] _rest774) => {
return InvokeC(_self745, "isOpen", ref _ic[280], rk_779);
}, 1, "", true)), "length", ref _ic[283]);
f0_760 = Max(0D, Min(1D, ((ToNum(nOpen_759) - 1D) / Max(1D, (ToNum(nAll_758) - 1D)))));
vit_761 = Max(0D, Min(1D, ((ToNum(L_754) - 1D) / 29D)));
f_762 = Min(f0_760, vit_761);
sea_763 = InvokeC(_self745, "seasonNow", ref _ic[284]);
SP_764 = GetK(SEASON_34, sea_763);
dk_765 = Fn((V _arrowThis788, int _argc781, V k_787, V _a784, V _a785, V _a786, V[] _rest782) => {
return (SEqS(sea_763, "snowy") ? GetIdx(GetK(SP_764, k_787), 0D) : (SEqS(sea_763, "rainy") ? InvokeC(GetC(X_753, "K", ref _ic[285]), "mix", ref _ic[286], GetK(MAPDEAD_37, k_787), ((V)("#3a3c40")), ((V)(0.12))) : GetK(MAPDEAD_37, k_787)));
}, 1, "", true);
mm_766 = Fn((V _arrowThis796, int _argc789, V k_795, V _a792, V _a793, V _a794, V[] _rest790) => {
return InvokeC(GetC(X_753, "K", ref _ic[287]), "mix", ref _ic[288], (Truthy(GetK(MAPDEAD_37, k_795)) ? Call(dk_765, V.Undef, k_795) : GetIdx(GetK(SP_764, k_795), 0D)), GetIdx(GetK(SP_764, k_795), 1D), ((V)(vit_761)));
}, 1, "", true);
W_767 = GetK(WIC_48, sea_763);
Object_assign(mx_757, NewObj(19).Put("grass", Call(mm_766, V.Undef, ((V)("grass")))).Put("sand", Call(mm_766, V.Undef, ((V)("sand")))).Put("sea0", Call(mm_766, V.Undef, ((V)("sea0")))).Put("sea1", Call(mm_766, V.Undef, ((V)("sea1")))).Put("tr0", Call(mm_766, V.Undef, ((V)("tr0")))).Put("tr1", Call(mm_766, V.Undef, ((V)("tr1")))).Put("sunny", (SEqS(sea_763, "sunny") ? V.True : V.False)).Put("rainy", (SEqS(sea_763, "rainy") ? V.True : V.False)).Put("snowy", (SEqS(sea_763, "snowy") ? V.True : V.False)).Put("sunOp", ((V)(H744((0.55 + (0.45 * f_762)))))).Put("waveOp", ((V)(H744((0.25 + (0.5 * f_762)))))).Put("glint", ((V)(H744(((SEqS(sea_763, "sunny") ? 0.5 : (SEqS(sea_763, "snowy") ? 0.3 : 0.08)) * f_762))))).Put("cloud", (SEqS(sea_763, "rainy") ? ((V)("#c3cad1")) : GetC(mx_757, "cloud", ref _ic[289]))).Put("rain", RAIN_50).Put("snow", SNOW_51).Put("wTxt", GetIdx(W_767, 0D)).Put("wCol", GetIdx(W_767, 1D)).Put("wIc", GetIdx(W_767, 2D)).Put("spk", InvokeC(InvokeC(SPK_52, "slice", ref _ic[294], ((V)(0D)), ((V)((SEqS(sea_763, "rainy") ? 0D : Round(((ToNum(GetC(SPK_52, "length", ref _ic[293])) * f_762) * (SEqS(sea_763, "sunny") ? 1D : 0.7))))))), "map", ref _ic[295], Fn((V _arrowThis809, int _argc797, V _a799, V i_803, V _a801, V _a802, V[] _rest798) => {
V x_806 = default;
V y_808 = default;
{ V _t804 = ListOf(_a799);
{ V _t805 = GetIdx(_t804, 0D);
x_806 = _t805; }
{ V _t807 = GetIdx(_t804, 1D);
y_808 = _t807; }
}
return NewObj(4).Put("id", ((V)(JsStrBuf.Begin().S("k").V(i_803).End()))).Put("t", ((V)(JsStrBuf.Begin().S("translate(").V(x_806).S(" ").V(y_808).S(") scale(").V(InvokeC(((V)((0.7 + (ToNum(Call(rnd_49, V.Undef, i_803, ((V)(9D)))) * 0.6)))), "toFixed", ref _ic[290], ((V)(2D)))).S(")").End()))).Put("d", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((2.2 + (ToNum(Call(rnd_49, V.Undef, i_803, ((V)(10D)))) * 1.6)))), "toFixed", ref _ic[291], ((V)(1D)))).S("s").End()))).Put("b", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((-ToNum(Call(rnd_49, V.Undef, i_803, ((V)(11D))))) * 3D))), "toFixed", ref _ic[292], ((V)(1D)))).S("s").End()))).V;
}, 2, "", true))).V);
Set(mx_757, "seaBg", InvokeC(GetC(X_753, "K", ref _ic[298]), "mix", ref _ic[299], GetC(mx_757, "sea0", ref _ic[296]), GetC(mx_757, "sea1", ref _ic[297]), ((V)(0.6))));
Set(mx_757, "sandD", InvokeC(GetC(X_753, "K", ref _ic[301]), "mix", ref _ic[302], GetC(mx_757, "sand", ref _ic[300]), ((V)("#8a6a3a")), ((V)(0.16))));
Object_assign(mx_757, NewObj(6).Put("grassHi", InvokeC(GetC(X_753, "K", ref _ic[304]), "mix", ref _ic[305], GetC(mx_757, "grass", ref _ic[303]), ((V)("#ffffff")), ((V)((0.12 + (0.25 * f_762)))))).Put("grassD", InvokeC(GetC(X_753, "K", ref _ic[307]), "mix", ref _ic[308], GetC(mx_757, "grass", ref _ic[306]), ((V)((SEqS(sea_763, "snowy") ? "#4a6070" : "#2f4a1a"))), ((V)(0.45)))).Put("yard", InvokeC(GetC(X_753, "K", ref _ic[310]), "mix", ref _ic[311], GetC(mx_757, "grass", ref _ic[309]), ((V)("#ffffff")), ((V)(0.18)))).Put("chim", ((V)(((tier_756 == 0D) ? "rotate(-7 290 114)" : "rotate(0)")))).Put("flowerOp", ((V)(0D))).Put("vit", ((V)(vit_761))).V);
{
V nk_810 = default;
nk_810 = ((V)(JsStrBuf.Begin().S("r4|").V(sea_763).S("|").V(InvokeC(((V)(vit_761)), "toFixed", ref _ic[312], ((V)(3D)))).S("|").V(GetC(mx_757, "grass", ref _ic[313])).V(GetC(mx_757, "tr0", ref _ic[314])).V(GetC(mx_757, "tr1", ref _ic[315])).End()));
if ((!(Truthy(GetC(_self745, "_nat", ref _ic[316]))) || !SEq(GetC(GetC(_self745, "_nat", ref _ic[317]), "k", ref _ic[318]), nk_810))) {
Set(_self745, "_nat", Object_assign(NewObj(1).Put("k", nk_810).V, Call(natMap_47, V.Undef, ((V)(vit_761)), mx_757, GetC(GetC(X_753, "K", ref _ic[319]), "mix", ref _ic[320]))));
}
}
S_768 = GetC(_self745, "state", ref _ic[321]);
going_769 = GetC(S_768, "mapGo", ref _ic[322]);
ml_770 = NewObj(0).V;
InvokeC(GetC(X_753, "RKEYS", ref _ic[333]), "forEach", ref _ic[334], Fn((V _arrowThis818, int _argc811, V rk_817, V _a814, V _a815, V _a816, V[] _rest812) => {
V open_819 = default;
V sh_820 = default;
V P_821 = default;
V fac_822 = default;
open_819 = InvokeC(_self745, "isOpen", ref _ic[323], rk_817);
sh_820 = (Truthy(open_819) ? InvokeC(_self745, "shellOf", ref _ic[324], rk_817) : V.Null);
P_821 = (sh_820 is var _t823 && !Truthy(_t823) ? _t823 : GetC(sh_820, "P", ref _ic[325]));
fac_822 = InvokeC(GetC(X_753, "K", ref _ic[326]), "mix", ref _ic[327], (GetK(RDOT_29, rk_817) is var _t824 && Truthy(_t824) ? _t824 : ((V)("#e3946a"))), ((V)("#fbf1e2")), ((V)(0.58)));
if ((tier_756 == 0D)) {
fac_822 = InvokeC(GetC(X_753, "K", ref _ic[328]), "mix", ref _ic[329], fac_822, ((V)("#c9bca4")), ((V)(0.45)));
}
SetK(ml_770, rk_817, NewObj(4).Put("fac", (Truthy(open_819) ? fac_822 : ((V)("#b9ad98")))).Put("win", (Truthy(open_819) ? InvokeC(GetC(X_753, "K", ref _ic[331]), "mix", ref _ic[332], (((P_821 is var _t825 && !Truthy(_t825) ? _t825 : GetC(P_821, "b0", ref _ic[330])) is var _t826 && Truthy(_t826) ? _t826 : GetK(RDOT_29, rk_817)) is var _t827 && Truthy(_t827) ? _t827 : ((V)("#e3946a"))), ((V)("#fff1c0")), ((V)(0.4))) : ((V)("#4a3f36")))).Put("lit", ((V)((Truthy(open_819) ? 1D : 0.25)))).Put("on", open_819).V);
return default;
}, 1, "", true));
tiles_771 = InvokeC(InvokeC(GetC(X_753, "RKEYS", ref _ic[376]), "filter", ref _ic[377], Fn((V _arrowThis914, int _argc907, V rk_913, V _a910, V _a911, V _a912, V[] _rest908) => {
return GetK(MAPB_33, rk_913);
}, 1, "", true)), "map", ref _ic[378], Fn((V _arrowThis835, int _argc828, V rk_834, V _a831, V _a832, V _a833, V[] _rest829) => {
V B_836 = default;
V open_837 = default;
V lk_838 = default;
V here_839 = default;
V nk_840 = default;
V n_841 = default;
V hv_842 = default;
V x_843 = default;
V y_844 = default;
V w_845 = default;
V h_846 = default;
V LS_847 = default;
B_836 = GetK(MAPB_33, rk_834);
open_837 = InvokeC(_self745, "isOpen", ref _ic[335], rk_834);
lk_838 = GetC(GetK(GetC(X_753, "ROOMS", ref _ic[336]), rk_834), "unlock", ref _ic[337]);
here_839 = InvokeC(GetC(_self745, "cs", ref _ic[339]), "filter", ref _ic[340], Fn((V _arrowThis855, int _argc848, V o_854, V _a851, V _a852, V _a853, V[] _rest849) => {
return (SEq(GetC(o_854, "room", ref _ic[338]), rk_834) ? V.True : V.False);
}, 1, "", true));
nk_840 = GetK(FIX_27, rk_834);
n_841 = (Truthy(nk_840) ? GetC(InvokeC(GetC(_self745, "cs", ref _ic[342]), "filter", ref _ic[343], Fn((V _arrowThis863, int _argc856, V o_862, V _a859, V _a860, V _a861, V[] _rest857) => {
return (LtN(GetK(GetC(o_862, "N", ref _ic[341]), nk_840), 40D) ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[344]) : ((V)(0D)));
hv_842 = ((SEq(GetC(S_768, "mapHov", ref _ic[345]), rk_834) || SEq(going_769, rk_834)) ? V.True : V.False);
{ V _t864 = GetC(B_836, "lk", ref _ic[346]);
{ V _t865 = ListOf(_t864);
{ V _t866 = GetIdx(_t865, 0D);
x_843 = _t866; }
{ V _t867 = GetIdx(_t865, 1D);
y_844 = _t867; }
{ V _t868 = GetIdx(_t865, 2D);
w_845 = _t868; }
{ V _t869 = GetIdx(_t865, 3D);
h_846 = _t869; }
} }
LS_847 = (Truthy(InvokeC(Arr(((V)("clouds")), ((V)("blueprint")), ((V)("construction")), ((V)("faded")), ((V)("ruined"))), "includes", ref _ic[351], GetC(GetC(_self745, "props", ref _ic[349]), "lockStyle", ref _ic[350]))) ? GetC(GetC(_self745, "props", ref _ic[347]), "lockStyle", ref _ic[348]) : ((V)("planks")));
return Object_assign(Invoke(_self745, "lockVals", rk_834, LS_847, B_836, lk_838, open_837), NewObj(24).Put("id", rk_834).Put("sil", GetC(B_836, "sil", ref _ic[352])).Put("lx", GetIdx(GetC(B_836, "lab", ref _ic[353]), 0D)).Put("ly", GetIdx(GetC(B_836, "lab", ref _ic[354]), 1D)).Put("glow", ((V)((Truthy((hv_842 is var _t870 && !Truthy(_t870) ? _t870 : open_837)) ? 1D : 0D)))).Put("lkOp", ((V)((Truthy(open_837) ? 0D : 1D)))).Put("sc", ((V)((Truthy(hv_842) ? 1.12 : 1D)))).Put("sbg", ((V)((Truthy(hv_842) ? (Truthy(open_837) ? "#ffe9a0" : (SEqS(LS_847, "planks") ? "#f3d9cf" : "#fff1c9")) : "#fff6e2")))).Put("planks", ((V)(JsStrBuf.Begin().S("M").V(Add(x_843, ((V)(6D)))).S(" ").N(H744(ToNum(Add(y_844, ((V)((ToNum(h_846) * 0.3))))))).S(" L").N((ToNum(Add(x_843, w_845)) - 6D)).S(" ").N(H744(ToNum(Add(y_844, ((V)((ToNum(h_846) * 0.58))))))).S(" M").V(Add(x_843, ((V)(8D)))).S(" ").N(H744(ToNum(Add(y_844, ((V)((ToNum(h_846) * 0.78))))))).S(" L").N((ToNum(Add(x_843, w_845)) - 8D)).S(" ").N(H744(ToNum(Add(y_844, ((V)((ToNum(h_846) * 0.42))))))).End()))).Put("locked", (!(Truthy(open_837)) ? V.True : V.False)).Put("lockTxt", ((V)(JsStrBuf.Begin().S("Lv ").V(lk_838).End()))).Put("name", GetK(RLAB_28, rk_834)).Put("here", (SEq(rk_834, cur_755) ? V.True : V.False)).Put("cur", ((V)((Truthy((open_837 is var _t871 && Truthy(_t871) ? _t871 : (!SEqS(LS_847, "planks") ? V.True : V.False))) ? "pointer" : "not-allowed")))).Put("go", Fn((V _arrowThis878, int _argc872, V _a874, V _a875, V _a876, V _a877, V[] _rest873) => {
return InvokeC(_self745, "mapPick", ref _ic[355], rk_834);
}, 0, "go", true)).Put("hov", Fn((V _arrowThis885, int _argc879, V _a881, V _a882, V _a883, V _a884, V[] _rest880) => {
if (!SEq(GetC(GetC(_self745, "state", ref _ic[356]), "mapHov", ref _ic[357]), rk_834)) {
InvokeC(_self745, "setState", ref _ic[358], NewObj(1).Put("mapHov", rk_834).V);
}
return default;
}, 0, "hov", true)).Put("unhov", Fn((V _arrowThis892, int _argc886, V _a888, V _a889, V _a890, V _a891, V[] _rest887) => {
if (SEq(GetC(GetC(_self745, "state", ref _ic[359]), "mapHov", ref _ic[360]), rk_834)) {
InvokeC(_self745, "setState", ref _ic[361], NewObj(1).Put("mapHov", V.Null).V);
}
return default;
}, 0, "unhov", true)).Put("n", ((V)(ToStrS(n_841)))).Put("badge", (open_837 is var _t893 && !Truthy(_t893) ? _t893 : (GtN(n_841, 0D) ? V.True : V.False))).Put("nc", (Truthy(nk_840) ? GetC(GetK(NEED_26, nk_840), "col", ref _ic[362]) : ((V)("#000")))).Put("ni", (Truthy(nk_840) ? GetC(GetK(NEED_26, nk_840), "ic", ref _ic[363]) : ((V)("")))).Put("faces", InvokeC(InvokeC(here_839, "slice", ref _ic[372], ((V)(0D)), ((V)(3D))), "map", ref _ic[373], Fn((V _arrowThis901, int _argc894, V o_900, V _a897, V _a898, V _a899, V[] _rest895) => {
V lw_902 = default;
V src_903 = default;
lw_902 = InvokeC(_self745, "lowest", ref _ic[364], o_900);
src_903 = ((V)(""));
try {
src_903 = (InvokeC(GetC(G("window"), "SquishSquad", ref _ic[366]), "src", ref _ic[367], GetC(o_900, "id", ref _ic[365])) is var _t904 && Truthy(_t904) ? _t904 : ((V)("")));
} catch (System.Exception _ex905) {
V e_906 = default;
e_906 = Caught(_ex905);

}
return NewObj(5).Put("id", GetC(o_900, "key", ref _ic[368])).Put("bg", ((V)((Truthy(src_903) ? JsStrBuf.Begin().S("url(\"").V(src_903).S("\")").End() : "none")))).Put("low", (LtN(GetK(GetC(o_900, "N", ref _ic[369]), lw_902), 35D) ? V.True : V.False)).Put("lc", GetC(GetK(NEED_26, lw_902), "col", ref _ic[370])).Put("name", GetC(o_900, "name", ref _ic[371])).V;
return default;
}, 1, "", true))).Put("more", (GtN(GetC(here_839, "length", ref _ic[374]), 3D) ? V.True : V.False)).Put("moreN", ((V)(JsStrBuf.Begin().S("+").N((ToNum(GetC(here_839, "length", ref _ic[375])) - 3D)).End()))).V);
return default;
}, 1, "", true));
gB_772 = (going_769 is var _t915 && !Truthy(_t915) ? _t915 : GetK(MAPB_33, going_769));
return NewObj(7).Put("mx", mx_757).Put("ml", ml_770).Put("mapTiles", tiles_771).Put("mapO", ((V)((Truthy(gB_772) ? JsStrBuf.Begin().V(GetIdx(GetC(gB_772, "c", ref _ic[379]), 0D)).S("px ").V(GetIdx(GetC(gB_772, "c", ref _ic[380]), 1D)).S("px").End() : "50% 50%")))).Put("mapT", ((V)((Truthy(gB_772) ? "scale(2.6)" : (Truthy(GetC(S_768, "mapIn", ref _ic[381])) ? "scale(1)" : "scale(0.92)"))))).Put("mapOp", ((V)((Truthy((GetC(S_768, "mapIn", ref _ic[382]) is var _t916 && Truthy(_t916) ? _t916 : gB_772)) ? 1D : 0D)))).Put("mapFade", ((V)((Truthy(gB_772) ? 1D : 0D)))).V;
return default;
}, 1, "mapVals", false)).Put("lockVals", Fn((V _self917, int _argc918, V rk_924, V LS_925, V B_926, V lk_927, V[] _rest919) => {
V x_929 = default;
V y_930 = default;
V w_931 = default;
V h_932 = default;
V cx_933 = default;
V cy_934 = default;
double s_935 = 0;
V sc_936 = default;
V puffs_937 = default;
V wisps_938 = default;
V P_939 = default;
V X0_940 = default;
V Y0_941 = default;
V chip_942 = default;
V open_928 = default;
open_928 = (_argc918 > 4 ? _rest919[0] : V.Undef);
{ V _t943 = GetC(B_926, "lk", ref _ic[383]);
{ V _t944 = ListOf(_t943);
{ V _t945 = GetIdx(_t944, 0D);
x_929 = _t945; }
{ V _t946 = GetIdx(_t944, 1D);
y_930 = _t946; }
{ V _t947 = GetIdx(_t944, 2D);
w_931 = _t947; }
{ V _t948 = GetIdx(_t944, 3D);
h_932 = _t948; }
} }
cx_933 = Add(x_929, ((V)((ToNum(w_931) / 2D))));
cy_934 = Add(y_930, ((V)((ToNum(h_932) / 2D))));
s_935 = Max(0.72, Min(1.1, (ToNum(h_932) / 64D)));
sc_936 = InvokeC(((V)(s_935)), "toFixed", ref _ic[384], ((V)(2D)));
puffs_937 = Arr();
wisps_938 = Arr();
if (SEqS(LS_925, "clouds")) {
V sd_949 = default;
V hs_950 = default;
V bb_951 = default;
double bx_952 = 0;
double by_953 = 0;
double bw_954 = 0;
double bh_955 = 0;
double rr_956 = 0;
double nx_957 = 0;
double ny_958 = 0;
V add_959 = default;
double k_960 = 0;
double nt_961 = 0;
double ns_962 = 0;
sd_949 = InvokeC(new ArrBuilder().Spread(rk_924).V, "reduce", ref _ic[386], Fn((V _arrowThis971, int _argc963, V a_969, V ch_970, V _a967, V _a968, V[] _rest964) => {
return Add(a_969, ((V)((ToNum(InvokeC(ch_970, "charCodeAt", ref _ic[385], ((V)(0D)))) * 7.3))));
}, 2, "", true), ((V)(0D)));
hs_950 = Fn((V _arrowThis980, int _argc972, V a_978, V b_979, V _a976, V _a977, V[] _rest973) => {
double v_981 = 0;
v_981 = (FdLibm.Sin(ToNum(Add(((V)(((ToNum(a_978) * 127.1) + (ToNum(b_979) * 311.7)))), sd_949))) * 43758.5453);
return ((V)((v_981 - System.Math.Floor(v_981))));
return default;
}, 2, "", true);
bb_951 = InvokeC(_self917, "silBox", ref _ic[388], GetC(B_926, "sil", ref _ic[387]));
bx_952 = (ToNum(GetIdx(bb_951, 0D)) - 4D);
by_953 = (ToNum(GetIdx(bb_951, 1D)) - 4D);
bw_954 = ((ToNum(GetIdx(bb_951, 2D)) - ToNum(GetIdx(bb_951, 0D))) + 8D);
bh_955 = ((ToNum(GetIdx(bb_951, 3D)) - ToNum(GetIdx(bb_951, 1D))) + 8D);
rr_956 = Max(10D, Min(22D, (Min(bw_954, bh_955) * 0.32)));
nx_957 = Max(2D, System.Math.Ceiling((bw_954 / (rr_956 * 1.05))));
ny_958 = Max(1D, System.Math.Ceiling((bh_955 / (rr_956 * 1.05))));
add_959 = Fn((V _arrowThis992, int _argc982, V px_988, V py_989, V r_990, V k_991, V[] _rest983) => {
return InvokeC(puffs_937, "push", ref _ic[389], NewObj(7).Put("id", ((V)(JsStrBuf.Begin().V(rk_924).S("p").V(k_991).End()))).Put("x", ((V)(H744(ToNum(px_988))))).Put("y", ((V)(H744(ToNum(py_989))))).Put("ro", ((V)(H744(ToNum(Add(r_990, ((V)(2.2)))))))).Put("r", ((V)(H744(ToNum(r_990))))).Put("yh", ((V)(H744((ToNum(py_989) - (ToNum(r_990) * 0.18)))))).Put("rh", ((V)(H744((ToNum(r_990) * 0.78))))).V);
}, 4, "", true);
k_960 = 0D;
{
double j_993 = 0;
j_993 = 0D;
while (true) {
if (!((j_993 < ny_958))) break;
{
double i_995 = 0;
i_995 = 0D;
while (true) {
if (!((i_995 < nx_957))) break;
Call(add_959, V.Undef, ((V)(((bx_952 + (((i_995 + 0.5) * bw_954) / nx_957)) + (((ToNum(Call(hs_950, V.Undef, ((V)(i_995)), ((V)(j_993)))) - 0.5) * rr_956) * 0.7)))), ((V)(((by_953 + (((j_993 + 0.5) * bh_955) / ny_958)) + (((ToNum(Call(hs_950, V.Undef, ((V)(j_993)), ((V)((i_995 + 9D))))) - 0.5) * rr_956) * 0.6)))), ((V)((rr_956 * (0.8 + (ToNum(Call(hs_950, V.Undef, ((V)((i_995 + 3D))), ((V)((j_993 + 5D))))) * 0.55))))), ((V)(k_960++)));
i_995++;
}
}
j_993++;
}
}
nt_961 = Max(3D, Round((bw_954 / (rr_956 * 0.95))));
{
double i_997 = 0;
i_997 = 0D;
while (true) {
if (!((i_997 <= nt_961))) break;
Call(add_959, V.Undef, ((V)(((bx_952 + ((i_997 * bw_954) / nt_961)) + (((ToNum(Call(hs_950, V.Undef, ((V)(i_997)), ((V)(41D)))) - 0.5) * rr_956) * 0.5)))), ((V)(((by_953 + (rr_956 * 0.15)) - ((ToNum(Call(hs_950, V.Undef, ((V)(i_997)), ((V)(77D)))) * rr_956) * 0.55)))), ((V)((rr_956 * (0.55 + (ToNum(Call(hs_950, V.Undef, ((V)(i_997)), ((V)(31D)))) * 0.75))))), ((V)(k_960++)));
i_997++;
}
}
{
double i_999 = 0;
i_999 = 0D;
while (true) {
if (!((i_999 <= nt_961))) break;
Call(add_959, V.Undef, ((V)((bx_952 + ((i_999 * bw_954) / nt_961)))), ((V)(((by_953 + bh_955) - (rr_956 * 0.3)))), ((V)((rr_956 * (0.55 + (ToNum(Call(hs_950, V.Undef, ((V)(i_999)), ((V)(53D)))) * 0.3))))), ((V)(k_960++)));
i_999++;
}
}
ns_962 = Max(1D, Round((bh_955 / (rr_956 * 1.2))));
{
double j_1001 = 0;
j_1001 = 0D;
while (true) {
if (!((j_1001 <= ns_962))) break;
Call(add_959, V.Undef, ((V)(((bx_952 + (rr_956 * 0.1)) - ((ToNum(Call(hs_950, V.Undef, ((V)(j_1001)), ((V)(61D)))) * rr_956) * 0.3)))), ((V)((by_953 + ((j_1001 * bh_955) / ns_962)))), ((V)((rr_956 * (0.55 + (ToNum(Call(hs_950, V.Undef, ((V)(j_1001)), ((V)(67D)))) * 0.45))))), ((V)(k_960++)));
Call(add_959, V.Undef, ((V)((((bx_952 + bw_954) - (rr_956 * 0.1)) + ((ToNum(Call(hs_950, V.Undef, ((V)(j_1001)), ((V)(71D)))) * rr_956) * 0.3)))), ((V)((by_953 + ((j_1001 * bh_955) / ns_962)))), ((V)((rr_956 * (0.55 + (ToNum(Call(hs_950, V.Undef, ((V)(j_1001)), ((V)(73D)))) * 0.45))))), ((V)(k_960++)));
j_1001++;
}
}
InvokeC(Arr(Arr(((V)(0.85)), ((V)((-0.25))), ((V)(0.42))), Arr(((V)(0.08)), ((V)(0.15)), ((V)(0.32)))), "forEach", ref _ic[392], Fn((V _arrowThis1017, int _argc1003, V _a1005, V i_1009, V _a1007, V _a1008, V[] _rest1004) => {
double r_1018 = 0;
double px_1019 = 0;
double py_1020 = 0;
V a_1012 = default;
V b_1014 = default;
V f_1016 = default;
{ V _t1010 = ListOf(_a1005);
{ V _t1011 = GetIdx(_t1010, 0D);
a_1012 = _t1011; }
{ V _t1013 = GetIdx(_t1010, 1D);
b_1014 = _t1013; }
{ V _t1015 = GetIdx(_t1010, 2D);
f_1016 = _t1015; }
}
r_1018 = (rr_956 * ToNum(f_1016));
px_1019 = ((bx_952 + (bw_954 * ToNum(a_1012))) + (Truthy(i_1009) ? (-rr_956) : rr_956));
py_1020 = (by_953 + (bh_955 * ToNum(b_1014)));
InvokeC(wisps_938, "push", ref _ic[391], NewObj(10).Put("id", ((V)(JsStrBuf.Begin().V(rk_924).S("w").V(i_1009).End()))).Put("x", ((V)(H744(px_1019)))).Put("y", ((V)(H744(py_1020)))).Put("ro", ((V)(H744((r_1018 + 2D))))).Put("r", ((V)(H744(r_1018)))).Put("x2", ((V)(H744((px_1019 + (r_1018 * 1.1)))))).Put("r2", ((V)(H744((r_1018 * 0.75))))).Put("ro2", ((V)(H744(((r_1018 * 0.75) + 2D))))).Put("v", ((V)((Truthy(i_1009) ? "0 0;-7 0;0 0" : "0 0;8 0;0 0")))).Put("d", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((6D + (ToNum(Call(hs_950, V.Undef, i_1009, ((V)(91D)))) * 3D)))), "toFixed", ref _ic[390], ((V)(1D)))).S("s").End()))).V);
return default;
}, 2, "", true));
}
P_939 = Fn((V _arrowThis1029, int _argc1021, V a_1027, V b_1028, V _a1025, V _a1026, V[] _rest1022) => {
return ((V)(JsStrBuf.Begin().N(H744(ToNum(Add(x_929, ((V)((ToNum(w_931) * ToNum(a_1027)))))))).S(" ").N(H744(ToNum(Add(y_930, ((V)((ToNum(h_932) * ToNum(b_1028)))))))).End()));
}, 2, "", true);
X0_940 = Fn((V _arrowThis1037, int _argc1030, V a_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
return ((V)(H744(ToNum(Add(x_929, ((V)((ToNum(w_931) * ToNum(a_1036)))))))));
}, 1, "", true);
Y0_941 = Fn((V _arrowThis1045, int _argc1038, V b_1044, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
return ((V)(H744(ToNum(Add(y_930, ((V)((ToNum(h_932) * ToNum(b_1044)))))))));
}, 1, "", true);
chip_942 = (Truthy(open_928) ? NewObj(4).Put("chip", (false ? V.True : V.False)).Put("chipTxt", ((V)(""))).Put("chipBg", ((V)("transparent"))).Put("chipCol", ((V)("#000"))).V : (SEqS(LS_925, "blueprint") ? NewObj(4).Put("chip", (true ? V.True : V.False)).Put("chipTxt", ((V)(JsStrBuf.Begin().S("Coming \u00b7 Lv ").V(lk_927).End()))).Put("chipBg", ((V)("#3d7fc4"))).Put("chipCol", ((V)("#ffffff"))).V : (SEqS(LS_925, "faded") ? NewObj(4).Put("chip", (true ? V.True : V.False)).Put("chipTxt", ((V)(JsStrBuf.Begin().S("Lv ").V(lk_927).End()))).Put("chipBg", ((V)("#e9e2d6"))).Put("chipCol", ((V)("#8a7f70"))).V : (SEqS(LS_925, "ruined") ? NewObj(4).Put("chip", (true ? V.True : V.False)).Put("chipTxt", ((V)(JsStrBuf.Begin().S("Lv ").V(lk_927).End()))).Put("chipBg", ((V)("#2a1d14"))).Put("chipCol", ((V)("#e0b07a"))).V : NewObj(4).Put("chip", (false ? V.True : V.False)).Put("chipTxt", ((V)(""))).Put("chipBg", ((V)("transparent"))).Put("chipCol", ((V)("#000"))).V))));
return Object_assign(NewObj(28).Put("ls", NewObj(6).Put("planks", (SEqS(LS_925, "planks") ? V.True : V.False)).Put("clouds", (SEqS(LS_925, "clouds") ? V.True : V.False)).Put("blueprint", (SEqS(LS_925, "blueprint") ? V.True : V.False)).Put("construction", (SEqS(LS_925, "construction") ? V.True : V.False)).Put("faded", (SEqS(LS_925, "faded") ? V.True : V.False)).Put("ruined", (SEqS(LS_925, "ruined") ? V.True : V.False)).V).Put("lockIc", ((!(Truthy(open_928)) && SEqS(LS_925, "planks")) ? V.True : V.False)).Put("nameCol", ((V)(((!(Truthy(open_928)) && SEqS(LS_925, "faded")) ? "#9a8f80" : ((!(Truthy(open_928)) && SEqS(LS_925, "ruined")) ? "#6b5a48" : "#5b3418"))))).Put("lvTxt", ((V)(JsStrBuf.Begin().S("LV ").V(lk_927).End()))).Put("puffs", puffs_937).Put("wisps", wisps_938).Put("crk", ((V)(JsStrBuf.Begin().S("M").V(Call(P_939, V.Undef, ((V)(0.62)), ((V)(0.06)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.57)), ((V)(0.24)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.66)), ((V)(0.38)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.6)), ((V)(0.56)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.69)), ((V)(0.72)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.64)), ((V)(0.9)))).S(" M").V(Call(P_939, V.Undef, ((V)(0.66)), ((V)(0.38)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.78)), ((V)(0.48)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.86)), ((V)(0.44)))).S(" M").V(Call(P_939, V.Undef, ((V)(0.6)), ((V)(0.56)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.5)), ((V)(0.64)))).S(" M").V(Call(P_939, V.Undef, ((V)(0.1)), ((V)(0.94)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.19)), ((V)(0.76)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.15)), ((V)(0.62)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.26)), ((V)(0.52)))).End()))).Put("web", Call(Fn((V _arrowThis1052, int _argc1046, V _a1048, V _a1049, V _a1050, V _a1051, V[] _rest1047) => {
double L_1053 = 0;
V ox_1054 = default;
V oy_1055 = default;
V A_1056 = default;
V pt_1057 = default;
V d_1058 = default;
L_1053 = (Min(ToNum(w_931), ToNum(h_932)) * 0.34);
ox_1054 = Add(x_929, ((V)(2D)));
oy_1055 = Add(y_930, ((V)(2D)));
A_1056 = InvokeC(Arr(((V)(0D)), ((V)(22D)), ((V)(45D)), ((V)(68D)), ((V)(90D))), "map", ref _ic[393], Fn((V _arrowThis1066, int _argc1059, V d_1065, V _a1062, V _a1063, V _a1064, V[] _rest1060) => {
return ((V)(((ToNum(d_1065) * System.Math.PI) / 180D)));
}, 1, "", true));
pt_1057 = FnTup((V _arrowThis1075, int _argc1067, V r_1073, V a_1074, V _a1071, V _a1072, V[] _rest1068) => {
return new Tup(((V)(H744(ToNum(Add(ox_1054, ((V)((FdLibm.Cos(ToNum(a_1074)) * ToNum(r_1073))))))))), ((V)(H744(ToNum(Add(oy_1055, ((V)((FdLibm.Sin(ToNum(a_1074)) * ToNum(r_1073))))))))));
}, 2, "", true);
d_1058 = InvokeC(InvokeC(A_1056, "map", ref _ic[395], Fn((V _arrowThis1083, int _argc1076, V a_1082, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
return ((V)(JsStrBuf.Begin().S("M").V(ox_1054).S(" ").V(oy_1055).S(" L").V(InvokeC(Call(pt_1057, V.Undef, ((V)(L_1053)), a_1082), "join", ref _ic[394], ((V)(" ")))).End()));
}, 1, "", true)), "join", ref _ic[396], ((V)(" ")));
InvokeC(Arr(((V)(0.35)), ((V)(0.65)), ((V)(0.95))), "forEach", ref _ic[401], Fn((V _arrowThis1091, int _argc1084, V f_1090, V _a1087, V _a1088, V _a1089, V[] _rest1085) => {
double r_1092 = 0;
r_1092 = (L_1053 * ToNum(f_1090));
{
double k_1093 = 0;
k_1093 = 0D;
while (true) {
if (!((k_1093 < (ToNum(GetC(A_1056, "length", ref _ic[397])) - 1D)))) break;
V p_1095 = default;
V q_1096 = default;
V m_1097 = default;
p_1095 = Call(pt_1057, V.Undef, ((V)(r_1092)), GetIdx(A_1056, k_1093));
q_1096 = Call(pt_1057, V.Undef, ((V)(r_1092)), GetIdx(A_1056, (k_1093 + 1D)));
m_1097 = Call(pt_1057, V.Undef, ((V)((r_1092 * 0.82))), ((V)((ToNum(Add(GetIdx(A_1056, k_1093), GetIdx(A_1056, (k_1093 + 1D)))) / 2D))));
d_1058 = ((V)(JsStrBuf.Begin().V(d_1058).S(" M").V(InvokeC(p_1095, "join", ref _ic[398], ((V)(" ")))).S(" Q").V(InvokeC(m_1097, "join", ref _ic[399], ((V)(" ")))).S(" ").V(InvokeC(q_1096, "join", ref _ic[400], ((V)(" ")))).End()));
k_1093++;
}
}
return default;
}, 1, "", true));
return d_1058;
return default;
}, 0, "", true), V.Undef)).Put("brdT", ((V)(JsStrBuf.Begin().S("translate(").V(Call(X0_940, V.Undef, ((V)(0.3)))).S(" ").V(Call(Y0_941, V.Undef, ((V)(0.14)))).S(") rotate(-28)").End()))).Put("brdL", ((V)(H744((ToNum(h_932) * 0.72))))).Put("brdP", Call(Fn((V _arrowThis1104, int _argc1098, V _a1100, V _a1101, V _a1102, V _a1103, V[] _rest1099) => {
double l_1105 = 0;
l_1105 = H744((ToNum(h_932) * 0.72));
return ((V)(JsStrBuf.Begin().S("M-4 0 H4 V").N(H744((l_1105 - 5D))).S(" L2 ").N(l_1105).S(" L0 ").N(H744((l_1105 - 6D))).S(" L-2 ").N(H744((l_1105 - 1D))).S(" L-4 ").N(H744((l_1105 - 4D))).S(" Z").End()));
return default;
}, 0, "", true), V.Undef)).Put("brd2T", ((V)(JsStrBuf.Begin().S("translate(").V(Call(X0_940, V.Undef, ((V)(0.18)))).S(" ").N(H744((ToNum(Add(y_930, h_932)) - 6D))).S(") rotate(-8)").End()))).Put("brd2W", ((V)(H744((ToNum(w_931) * 0.34))))).Put("rub", InvokeC(Arr(Arr(((V)(0.74)), ((V)(0D))), Arr(((V)(0.8)), ((V)(1D))), Arr(((V)(0.85)), ((V)(0D))), Arr(((V)(0.9)), ((V)(1D)))), "map", ref _ic[403], Fn((V _arrowThis1118, int _argc1106, V _a1108, V i_1112, V _a1110, V _a1111, V[] _rest1107) => {
V a_1115 = default;
V k_1117 = default;
{ V _t1113 = ListOf(_a1108);
{ V _t1114 = GetIdx(_t1113, 0D);
a_1115 = _t1114; }
{ V _t1116 = GetIdx(_t1113, 1D);
k_1117 = _t1116; }
}
return NewObj(3).Put("id", ((V)(JsStrBuf.Begin().V(rk_924).S("r").V(i_1112).End()))).Put("t", ((V)(JsStrBuf.Begin().S("translate(").V(Call(X0_940, V.Undef, a_1115)).S(" ").N(H744(((ToNum(Add(y_930, h_932)) - 2D) - (ToNum(k_1117) * 2D)))).S(") rotate(").N(((ToNum(i_1112) * 37D) % 60D)).S(")").End()))).Put("s", InvokeC(((V)((2.4 + ((ToNum(i_1112) % 2D) * 1.4)))), "toFixed", ref _ic[402], ((V)(1D)))).V;
}, 2, "", true))).Put("dust", InvokeC(Arr(((V)(0.22)), ((V)(0.44)), ((V)(0.7)), ((V)(0.86))), "map", ref _ic[406], Fn((V _arrowThis1127, int _argc1119, V a_1125, V i_1126, V _a1123, V _a1124, V[] _rest1120) => {
return NewObj(5).Put("id", ((V)(JsStrBuf.Begin().V(rk_924).S("d").V(i_1126).End()))).Put("x", Call(X0_940, V.Undef, a_1125)).Put("v", ((V)(JsStrBuf.Begin().N(H744(ToNum(Add(y_930, ((V)(4D)))))).S(";").N(H744((ToNum(Add(y_930, h_932)) - 4D))).End()))).Put("d", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((3.2 + (ToNum(i_1126) * 0.7)))), "toFixed", ref _ic[404], ((V)(1D)))).S("s").End()))).Put("b", ((V)(JsStrBuf.Begin().S("-").V(InvokeC(((V)((ToNum(i_1126) * 1.1))), "toFixed", ref _ic[405], ((V)(1D)))).S("s").End()))).V;
}, 2, "", true))).Put("lkT", ((V)(JsStrBuf.Begin().S("translate(").N(H744(ToNum(cx_933))).S(" ").N(H744(ToNum(cy_934))).S(") scale(").V(sc_936).S(")").End()))).Put("signT", ((V)(JsStrBuf.Begin().S("translate(").N(H744(ToNum(cx_933))).S(" ").N(H744(ToNum(Add(cy_934, ((V)(4D)))))).S(") scale(").V(sc_936).S(")").End()))).Put("coneT", ((V)(JsStrBuf.Begin().S("translate(").N(H744((ToNum(Add(x_929, w_931)) - 14D))).S(" ").N(H744((ToNum(Add(y_930, h_932)) - 3D))).S(") scale(").V(sc_936).S(")").End()))).Put("clipId", ((V)(JsStrBuf.Begin().S("mp-cl-").V(rk_924).End()))).Put("clipUrl", ((V)(JsStrBuf.Begin().S("url(#mp-cl-").V(rk_924).S(")").End()))).Put("tx", ((V)(H744((ToNum(x_929) - 30D))))).Put("tw", ((V)(H744(ToNum(Add(w_931, ((V)(60D)))))))).Put("ty1", Call(Y0_941, V.Undef, ((V)(0.22)))).Put("ty2", Call(Y0_941, V.Undef, ((V)(0.66)))).Put("tr1", ((V)(JsStrBuf.Begin().S("rotate(-9 ").N(H744(ToNum(cx_933))).S(" ").N(H744(ToNum(cy_934))).S(")").End()))).Put("tr2", ((V)(JsStrBuf.Begin().S("rotate(7 ").N(H744(ToNum(cx_933))).S(" ").N(H744(ToNum(cy_934))).S(")").End()))).Put("bpSk", ((V)(JsStrBuf.Begin().S("M").V(Call(P_939, V.Undef, ((V)(0.32)), ((V)(0.82)))).S(" V").V(Call(Y0_941, V.Undef, ((V)(0.56)))).S(" H").V(Call(X0_940, V.Undef, ((V)(0.68)))).S(" V").V(Call(Y0_941, V.Undef, ((V)(0.82)))).S(" M").V(Call(P_939, V.Undef, ((V)(0.28)), ((V)(0.82)))).S(" H").V(Call(X0_940, V.Undef, ((V)(0.72)))).S(" M").V(Call(P_939, V.Undef, ((V)(0.32)), ((V)(0.66)))).S(" H").V(Call(X0_940, V.Undef, ((V)(0.68)))).S(" M").V(Call(P_939, V.Undef, ((V)(0.14)), ((V)(0.82)))).S(" V").V(Call(Y0_941, V.Undef, ((V)(0.48)))).S(" M").V(Call(P_939, V.Undef, ((V)(0.09)), ((V)(0.48)))).S(" H").V(Call(X0_940, V.Undef, ((V)(0.19)))).S(" L").V(Call(P_939, V.Undef, ((V)(0.165)), ((V)(0.34)))).S(" H").V(Call(X0_940, V.Undef, ((V)(0.115)))).S(" Z M").V(Call(P_939, V.Undef, ((V)(0.8)), ((V)(0.28)))).S(" H").V(Call(X0_940, V.Undef, ((V)(0.9)))).S(" V").V(Call(Y0_941, V.Undef, ((V)(0.46)))).S(" H").V(Call(X0_940, V.Undef, ((V)(0.8)))).S(" Z").End()))).Put("bpDim", ((V)(JsStrBuf.Begin().S("M").N(H744(ToNum(Add(x_929, ((V)(6D)))))).S(" ").N(H744((ToNum(Add(y_930, h_932)) - 5D))).S(" H").N(H744((ToNum(Add(x_929, w_931)) - 6D))).S(" M").N(H744(ToNum(Add(x_929, ((V)(6D)))))).S(" ").N(H744((ToNum(Add(y_930, h_932)) - 8D))).S(" V").N(H744((ToNum(Add(y_930, h_932)) - 2D))).S(" M").N(H744((ToNum(Add(x_929, w_931)) - 6D))).S(" ").N(H744((ToNum(Add(y_930, h_932)) - 8D))).S(" V").N(H744((ToNum(Add(y_930, h_932)) - 2D))).End()))).V, chip_942);
return default;
}, 5, "lockVals", false)).Put("lowest", Fn((V _self1128, int _argc1129, V c_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
return InvokeC(Object_keys(GetC(c_1135, "N", ref _ic[409])), "reduce", ref _ic[410], Fn((V _arrowThis1144, int _argc1136, V a_1142, V k_1143, V _a1140, V _a1141, V[] _rest1137) => {
return (Lt(GetK(GetC(c_1135, "N", ref _ic[407]), k_1143), GetK(GetC(c_1135, "N", ref _ic[408]), a_1142)) ? k_1143 : a_1142);
}, 2, "", true), ((V)("h")));
return default;
}, 1, "lowest", false)).V;
Set(G_8, "__house", NewObj(10).Put("init", Fn((V _self1145, int _argc1146, V _a1148, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
V i_1152 = default;
V t_1153 = default;
V rows_1154 = default;
X_17 = GetC(G_8, "House3D", ref _ic[411]);
RD_18 = GetC(G_8, "RenoDraw", ref _ic[412]);
Set(sh_19, "X", X_17);
geo0_22 = (Truthy(GetC(X_17, "RM", ref _ic[418])) ? NewObj(3).Put("s", GetC(GetC(X_17, "RM", ref _ic[413]), "s", ref _ic[414])).Put("e", GetC(GetC(X_17, "RM", ref _ic[415]), "e", ref _ic[416])).Put("b", GetC(X_17, "BIG", ref _ic[417])).V : V.Null);
InvokeC(Object_keys((GetC(X_17, "SZDEF", ref _ic[421]) is var _t1163 && Truthy(_t1163) ? _t1163 : NewObj(0).V)), "forEach", ref _ic[422], Fn((V _self1155, int _argc1156, V a_1162, V _a1159, V _a1160, V _a1161, V[] _rest1157) => {
InvokeC(X_17, "setSize", ref _ic[420], a_1162, GetK(GetC(X_17, "SZDEF", ref _ic[419]), a_1162));
return default;
}, 1, "", false));
Set(GetC(sh_19, "SZ", ref _ic[424]), "a", Object_assign(NewObj(0).V, (GetC(X_17, "SZDEF", ref _ic[423]) is var _t1164 && Truthy(_t1164) ? _t1164 : NewObj(0).V)));
InvokeC((GetC(X_17, "RKEYS", ref _ic[432]) is var _t1185 && Truthy(_t1185) ? _t1185 : Arr()), "forEach", ref _ic[433], Fn((V _self1165, int _argc1166, V rk_1172, V _a1169, V _a1170, V _a1171, V[] _rest1167) => {
V R_1173 = default;
R_1173 = GetK(GetC(X_17, "ROOMS", ref _ic[425]), rk_1172);
if (Truthy((((!(Truthy(R_1173)) ? V.True : V.False) is var _t1174 && Truthy(_t1174) ? _t1174 : GetC(R_1173, "out", ref _ic[426])) is var _t1175 && Truthy(_t1175) ? _t1175 : GetC(R_1173, "_w31", ref _ic[427])))) {
return default;
}
Set(R_1173, "_w31", ((V)(1D)));
Set(R_1173, "winX0", GetC(R_1173, "winX", ref _ic[428]));
Set(R_1173, "winX", V.Null);
Set(R_1173, "artX0", GetC(R_1173, "artX", ref _ic[429]));
Set(R_1173, "artX", V.Null);
Set(R_1173, "fixed", InvokeC((GetC(R_1173, "fixed", ref _ic[430]) is var _t1184 && Truthy(_t1184) ? _t1184 : Arr()), "filter", ref _ic[431], Fn((V _self1176, int _argc1177, V a_1183, V _a1180, V _a1181, V _a1182, V[] _rest1178) => {
return (SEqS(GetIdx(a_1183, 0D), "hwin") ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
{
i_1152 = ((V)(0D));
while (true) {
if (!(Lt(i_1152, GetC(RCSV_9, "length", ref _ic[434])))) break;
t_1153 = (Truthy(GetC(G_8, "__readFile", ref _ic[436])) ? InvokeC(G_8, "__readFile", ref _ic[435], GetK(RCSV_9, i_1152)) : V.Null);
if (!(Truthy(t_1153))) {
goto _cont1186;
}
rows_1154 = InvokeC(InvokeC(RD_18, "edit", ref _ic[441], InvokeC(RD_18, "parseCSV", ref _ic[440], t_1153)), "filter", ref _ic[442], Fn((V _self1187, int _argc1188, V x_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
return (GetK(RMAP_10, GetC(x_1194, "room", ref _ic[437])) is var _t1195 && !Truthy(_t1195) ? _t1195 : (!(Truthy(InvokeC(NewRegExp(RX16, "Doorway|Club Entrance|Entry & Divider", ""), "test", ref _ic[439], GetC(x_1194, "slotName", ref _ic[438])))) ? V.True : V.False));
return default;
}, 1, "", false));
if (Truthy(GetC(rows_1154, "length", ref _ic[443]))) {
Set(sh_19, "rows", rows_1154);
Set(sh_19, "byId", New(G("Map"), InvokeC(rows_1154, "map", ref _ic[445], FnTup((V _self1196, int _argc1197, V x_1203, V _a1200, V _a1201, V _a1202, V[] _rest1198) => {
return new Tup(GetC(x_1203, "id", ref _ic[444]), x_1203);
return default;
}, 1, "", false))));
break;
}
_cont1186: ;
PostInc(ref i_1152, 1D);
}
}
return GetC(GetC(sh_19, "rows", ref _ic[446]), "length", ref _ic[447]);
return default;
}, 0, "init", false)).Put("geo", Fn((V _self1204, int _argc1205, V rk_1211, V _a1208, V _a1209, V _a1210, V[] _rest1206) => {
if ((!(Truthy(X_17)) || !(Truthy(GetC(X_17, "RM", ref _ic[448]))))) {
return default;
}
Set(X_17, "BIG", BIGR_15);
Set(GetC(X_17, "RM", ref _ic[449]), "s", (GetK(BIGR_15, rk_1211) is var _t1212 && Truthy(_t1212) ? _t1212 : ((V)(1D))));
Set(GetC(X_17, "RM", ref _ic[450]), "e", (SEqS(rk_1211, "dance") ? edgeR_16 : V.Null));
return default;
}, 1, "geo", false)).Put("variant", Fn((V _self1213, int _argc1214, V id_1220, V st_1221, V txt_1222, V rot_1223, V[] _rest1215) => {
V r_1224 = default;
V Dr_1225 = default;
V sF_1226 = default;
V A_1227 = default;
r_1224 = InvokeC(GetC(sh_19, "byId", ref _ic[451]), "get", ref _ic[452], id_1220);
if (!(Truthy(r_1224))) {
return ((V)("null"));
}
Dr_1225 = Invoke(sh_19, "rnDraw", r_1224, ((V)(0D)), (rot_1223.IsNullish ? V.Null : rot_1223), st_1221, txt_1222);
if (!(Truthy(Dr_1225))) {
return ((V)("null"));
}
sF_1226 = ((V)((Truthy((GetC(Dr_1225, "srcF", ref _ic[453]) is var _t1228 && !Truthy(_t1228) ? _t1228 : GetC(Dr_1225, "srcB", ref _ic[454]))) ? 1D : 0D)));
A_1227 = Call(reg_23, V.Undef, id_1220);
return InvokeC(G("JSON"), "stringify", ref _ic[474], NewObj(10).Put("src", Call(uri_20, V.Undef, (Truthy(sF_1226) ? GetC(Dr_1225, "srcB", ref _ic[455]) : (GetC(Dr_1225, "src", ref _ic[456]) is var _t1229 && Truthy(_t1229) ? _t1229 : ((V)("")))))).Put("srcF", (Truthy(sF_1226) ? Call(uri_20, V.Undef, GetC(Dr_1225, "srcF", ref _ic[457])) : ((V)("")))).Put("whole", Call(uri_20, V.Undef, (GetC(Dr_1225, "src", ref _ic[458]) is var _t1230 && Truthy(_t1230) ? _t1230 : ((V)(""))))).Put("bb", (GetC(Dr_1225, "bb", ref _ic[459]) is var _t1231 && Truthy(_t1231) ? _t1231 : V.Null)).Put("tb", (Truthy((A_1227 is var _t1232 && !Truthy(_t1232) ? _t1232 : GetC(A_1227, "mount", ref _ic[461]))) ? InvokeC(sh_19, "tightBB", ref _ic[460], Dr_1225, ((V)(1D))) : V.Null)).Put("top", (GetC(Dr_1225, "top", ref _ic[462]) is var _t1233 && Truthy(_t1233) ? _t1233 : V.Null)).Put("players", (Truthy(GetC(Dr_1225, "players", ref _ic[464])) ? Call(plain_54, V.Undef, GetC(Dr_1225, "players", ref _ic[463])) : V.Null)).Put("fog", (Truthy(GetC(Dr_1225, "fog", ref _ic[466])) ? Call(plain_54, V.Undef, GetC(Dr_1225, "fog", ref _ic[465])) : V.Null)).Put("vac", (Truthy(GetC(Dr_1225, "vac", ref _ic[471])) ? NewObj(2).Put("home", Call(plain_54, V.Undef, GetC(GetC(Dr_1225, "vac", ref _ic[467]), "home", ref _ic[468]))).Put("bb", GetC(GetC(Dr_1225, "vac", ref _ic[469]), "bb", ref _ic[470])).V : V.Null)).Put("screen", (Truthy(GetC(Dr_1225, "screen", ref _ic[473])) ? Call(plain_54, V.Undef, GetC(Dr_1225, "screen", ref _ic[472])) : V.Null)).V);
return default;
}, 4, "variant", false)).Put("vac", Fn((V _self1234, int _argc1235, V id_1241, V rot_1242, V _a1239, V _a1240, V[] _rest1236) => {
V r_1243 = default;
V Dr_1244 = default;
r_1243 = InvokeC(GetC(sh_19, "byId", ref _ic[475]), "get", ref _ic[476], id_1241);
if (!(Truthy(r_1243))) {
return ((V)("null"));
}
Dr_1244 = Invoke(sh_19, "rnDraw", r_1243, ((V)(0D)), (rot_1242.IsNullish ? V.Null : rot_1242), ((V)("")), ((V)("")));
if ((!(Truthy(Dr_1244)) || !(Truthy(GetC(Dr_1244, "vac", ref _ic[477]))))) {
return ((V)("null"));
}
return InvokeC(G("JSON"), "stringify", ref _ic[484], NewObj(3).Put("src", Call(uri_20, V.Undef, GetC(GetC(Dr_1244, "vac", ref _ic[478]), "src", ref _ic[479]))).Put("bb", GetC(GetC(Dr_1244, "vac", ref _ic[480]), "bb", ref _ic[481])).Put("home", Call(plain_54, V.Undef, GetC(GetC(Dr_1244, "vac", ref _ic[482]), "home", ref _ic[483]))).V);
return default;
}, 2, "vac", false)).Put("render", Fn((V _self1245, int _argc1246, V t_1252, V r_1253, V c_1254, V v_1255, V[] _rest1247) => {
V R_1256 = default;
V grads_1257 = default;
V D_1258 = default;
if (SEqN(InvokeC(((V)(ToStrS(t_1252))), "indexOf", ref _ic[485], ((V)("R:"))), 0D)) {
Call(reg_23, V.Undef, InvokeC(t_1252, "slice", ref _ic[486], ((V)(2D))));
}
R_1256 = InvokeC(X_17, "render", ref _ic[487], t_1252, r_1253, c_1254, (v_1255 is var _t1259 && Truthy(_t1259) ? _t1259 : ((V)(""))));
if (!(Truthy(R_1256))) {
return ((V)("null"));
}
grads_1257 = NewObj(0).V;
InvokeC((GetC(R_1256, "gids", ref _ic[491]) is var _t1270 && Truthy(_t1270) ? _t1270 : Arr()), "forEach", ref _ic[492], Fn((V _self1260, int _argc1261, V g_1267, V _a1264, V _a1265, V _a1266, V[] _rest1262) => {
V q_1268 = default;
q_1268 = (GetC(X_17, "_GR", ref _ic[488]) is var _t1269 && !Truthy(_t1269) ? _t1269 : InvokeC(GetC(X_17, "_GR", ref _ic[489]), "get", ref _ic[490], g_1267));
if (Truthy(q_1268)) {
SetK(grads_1257, g_1267, Call(plain_54, V.Undef, q_1268));
}
return default;
}, 1, "", false));
D_1258 = (GetK(GetC(X_17, "CAT", ref _ic[493]), t_1252) is var _t1271 && Truthy(_t1271) ? _t1271 : NewObj(0).V);
return InvokeC(G("JSON"), "stringify", ref _ic[508], NewObj(12).Put("bb", GetC(R_1256, "bb", ref _ic[494])).Put("vb", GetC(R_1256, "vb", ref _ic[495])).Put("gids", GetC(R_1256, "gids", ref _ic[496])).Put("back", (Truthy(GetC(D_1258, "reno", ref _ic[498])) ? Arr() : Call(plain_54, V.Undef, GetC(R_1256, "back", ref _ic[497])))).Put("part", (Truthy(GetC(D_1258, "reno", ref _ic[500])) ? Arr() : Call(plain_54, V.Undef, GetC(R_1256, "part", ref _ic[499])))).Put("front", (Truthy(GetC(D_1258, "reno", ref _ic[502])) ? Arr() : Call(plain_54, V.Undef, GetC(R_1256, "front", ref _ic[501])))).Put("glow", (GetC(R_1256, "glow", ref _ic[503]) is var _t1272 && Truthy(_t1272) ? _t1272 : V.Null)).Put("face", GetC(R_1256, "face", ref _ic[504])).Put("shadow", GetC(R_1256, "shadow", ref _ic[505])).Put("contact", GetC(R_1256, "contact", ref _ic[506])).Put("foot", GetC(R_1256, "foot", ref _ic[507])).Put("grads", grads_1257).V);
return default;
}, 4, "render", false)).Put("shell", Fn((V _self1273, int _argc1274, V rk_1280, V sf_1281, V locks_1282, V _a1279, V[] _rest1275) => {
V L_1283 = default;
V Sh_1284 = default;
L_1283 = InvokeC(G("JSON"), "parse", ref _ic[509], (locks_1282 is var _t1285 && Truthy(_t1285) ? _t1285 : ((V)("{}"))));
Sh_1284 = InvokeC(X_17, "shell", ref _ic[511], rk_1280, InvokeC(G("JSON"), "parse", ref _ic[510], (sf_1281 is var _t1286 && Truthy(_t1286) ? _t1286 : ((V)("{}")))), Fn((V _self1287, int _argc1288, V to_1294, V _a1291, V _a1292, V _a1293, V[] _rest1289) => {
return (GetK(L_1283, to_1294) is var _t1295 && Truthy(_t1295) ? _t1295 : ((V)(0D)));
return default;
}, 1, "", false));
return (Truthy(Sh_1284) ? InvokeC(G("JSON"), "stringify", ref _ic[512], Call(plain_54, V.Undef, Sh_1284)) : ((V)("null")));
return default;
}, 3, "shell", false)).Put("tex", Fn((V _self1296, int _argc1297, V id_1303, V _a1300, V _a1301, V _a1302, V[] _rest1298) => {
V r_1304 = default;
V D0_1305 = default;
V T_1306 = default;
r_1304 = InvokeC(GetC(sh_19, "byId", ref _ic[513]), "get", ref _ic[514], id_1303);
if (!(Truthy(r_1304))) {
return ((V)("null"));
}
D0_1305 = (InvokeC(sh_19, "rnDraw", ref _ic[515], r_1304, ((V)(0D))) is var _t1307 && Truthy(_t1307) ? _t1307 : NewObj(0).V);
T_1306 = Fn((V _self1308, int _argc1309, V k_1315, V _a1312, V _a1313, V _a1314, V[] _rest1310) => {
return Call(uri_20, V.Undef, InvokeC(sh_19, "rnTex", ref _ic[516], id_1303, k_1315));
return default;
}, 1, "", false);
return InvokeC(G("JSON"), "stringify", ref _ic[540], NewObj(24).Put("wall", Call(T_1306, V.Undef, ((V)("wall")))).Put("wallS", Call(T_1306, V.Undef, ((V)("wallS")))).Put("board", Call(T_1306, V.Undef, ((V)("board")))).Put("floor", Call(T_1306, V.Undef, ((V)("floor")))).Put("ceil", Call(T_1306, V.Undef, ((V)("ceil")))).Put("fence", Call(T_1306, V.Undef, ((V)("fence")))).Put("fenceR", Call(T_1306, V.Undef, ((V)("fenceR")))).Put("fW", (GetC(D0_1305, "fW", ref _ic[517]) is var _t1316 && Truthy(_t1316) ? _t1316 : ((V)(0D)))).Put("fWR", (GetC(D0_1305, "fWR", ref _ic[518]) is var _t1317 && Truthy(_t1317) ? _t1317 : ((V)(0D)))).Put("ceilRoom", (!(!(Truthy(GetC(D0_1305, "ceilRoom", ref _ic[519])))) ? V.True : V.False)).Put("ceilBase", (GetC(D0_1305, "ceilBase", ref _ic[520]) is var _t1318 && Truthy(_t1318) ? _t1318 : ((V)("")))).Put("ceilTrim", (GetC(D0_1305, "ceilTrim", ref _ic[521]) is var _t1319 && Truthy(_t1319) ? _t1319 : ((V)("")))).Put("wallOne", Call(uri_20, V.Undef, (GetC(D0_1305, "wallOne", ref _ic[522]) is var _t1320 && Truthy(_t1320) ? _t1320 : ((V)(""))))).Put("wallOneR", Call(uri_20, V.Undef, (GetC(D0_1305, "wallOneR", ref _ic[523]) is var _t1321 && Truthy(_t1321) ? _t1321 : ((V)(""))))).Put("wallOneFull", (!(!(Truthy(GetC(D0_1305, "wallOneFull", ref _ic[524])))) ? V.True : V.False)).Put("wallRnd", Call(uri_20, V.Undef, (GetC(D0_1305, "wallRnd", ref _ic[525]) is var _t1322 && Truthy(_t1322) ? _t1322 : ((V)(""))))).Put("floorRoom", (Truthy(GetC(D0_1305, "floorRoom", ref _ic[532])) ? NewObj(2).Put("bg", GetC(GetC(D0_1305, "floorRoom", ref _ic[526]), "bg", ref _ic[527])).Put("layers", InvokeC(GetC(GetC(D0_1305, "floorRoom", ref _ic[529]), "layers", ref _ic[530]), "map", ref _ic[531], Fn((V _self1323, int _argc1324, V l_1330, V _a1327, V _a1328, V _a1329, V[] _rest1325) => {
return Object_assign(NewObj(0).V, l_1330, NewObj(1).Put("url", Call(uri_20, V.Undef, GetC(l_1330, "url", ref _ic[528]))).V);
return default;
}, 1, "", false))).V : V.Null)).Put("ylRoom", Call(uri_20, V.Undef, (GetC(D0_1305, "ylRoom", ref _ic[533]) is var _t1331 && Truthy(_t1331) ? _t1331 : ((V)(""))))).Put("win19", (!(!(Truthy(GetC(D0_1305, "win19", ref _ic[534])))) ? V.True : V.False)).Put("src", Call(uri_20, V.Undef, (GetC(D0_1305, "src", ref _ic[535]) is var _t1332 && Truthy(_t1332) ? _t1332 : ((V)(""))))).Put("wallL", (GetC(D0_1305, "wallL", ref _ic[536]) is var _t1333 && Truthy(_t1333) ? _t1333 : ((V)("")))).Put("wallR", (GetC(D0_1305, "wallR", ref _ic[537]) is var _t1334 && Truthy(_t1334) ? _t1334 : ((V)("")))).Put("wallRoom", (GetC(D0_1305, "wallRoom", ref _ic[538]) is var _t1335 && Truthy(_t1335) ? _t1335 : ((V)("")))).Put("fH", (GetC(D0_1305, "fH", ref _ic[539]) is var _t1336 && Truthy(_t1336) ? _t1336 : ((V)(0D)))).V);
return default;
}, 1, "tex", false)).Put("beach", Fn((V _self1337, int _argc1338, V oJson_1344, V _a1341, V _a1342, V _a1343, V[] _rest1339) => {
V BE_1345 = default;
V o_1346 = default;
V dec_1347 = default;
V sc_1348 = default;
V props_1349 = default;
BE_1345 = GetC(G_8, "Beach", ref _ic[541]);
if (!(Truthy(BE_1345))) {
return ((V)("null"));
}
o_1346 = InvokeC(G("JSON"), "parse", ref _ic[542], (oJson_1344 is var _t1350 && Truthy(_t1350) ? _t1350 : ((V)("{}"))));
InvokeC(BE_1345, "setSeason", ref _ic[544], GetC(o_1346, "season", ref _ic[543]));
dec_1347 = Fn((V _self1351, int _argc1352, V u_1358, V _a1355, V _a1356, V _a1357, V[] _rest1353) => {
u_1358 = ((V)(ToStrS((u_1358 is var _t1359 && Truthy(_t1359) ? _t1359 : ((V)(""))))));
return (SEqN(InvokeC(u_1358, "indexOf", ref _ic[547], ((V)("data:image/svg+xml,"))), 0D) ? Call(G("decodeURIComponent"), V.Undef, InvokeC(u_1358, "slice", ref _ic[546], ((V)(19D)))) : u_1358);
return default;
}, 1, "", false);
sc_1348 = InvokeC(BE_1345, "scene", ref _ic[548], o_1346);
props_1349 = InvokeC(InvokeC(BE_1345, "props", ref _ic[558], NewObj(1).Put("season", GetC(o_1346, "season", ref _ic[557])).V), "map", ref _ic[559], Fn((V _self1360, int _argc1361, V q_1367, V _a1364, V _a1365, V _a1366, V[] _rest1362) => {
return NewObj(8).Put("id", GetC(q_1367, "id", ref _ic[549])).Put("x", GetC(q_1367, "x", ref _ic[550])).Put("y", GetC(q_1367, "y", ref _ic[551])).Put("w", GetC(q_1367, "w", ref _ic[552])).Put("h", GetC(q_1367, "h", ref _ic[553])).Put("ax", GetC(q_1367, "ax", ref _ic[554])).Put("ay", GetC(q_1367, "ay", ref _ic[555])).Put("src", Call(dec_1347, V.Undef, GetC(q_1367, "src", ref _ic[556]))).V;
return default;
}, 1, "", false));
return InvokeC(G("JSON"), "stringify", ref _ic[564], NewObj(7).Put("defs", GetC(sc_1348, "defs", ref _ic[560])).Put("body", GetC(sc_1348, "body", ref _ic[561])).Put("props", props_1349).Put("shells", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _ic[563], Fn((V _self1368, int _argc1369, V k_1375, V _a1372, V _a1373, V _a1374, V[] _rest1370) => {
return Call(dec_1347, V.Undef, InvokeC(BE_1345, "shellSvg", ref _ic[562], k_1375));
return default;
}, 1, "", false))).Put("fish", Call(dec_1347, V.Undef, FISHB_30)).Put("board", BOARDH_31).Put("rod", RODH_32).V);
return default;
}, 1, "beach", false)).Put("map", Fn((V _self1376, int _argc1377, V stJson_1383, V _a1380, V _a1381, V _a1382, V[] _rest1378) => {
V st_1384 = default;
V open_1385 = default;
V me_1386 = default;
V v_1387 = default;
st_1384 = InvokeC(G("JSON"), "parse", ref _ic[565], stJson_1383);
open_1385 = NewObj(0).V;
InvokeC((GetC(st_1384, "open", ref _ic[566]) is var _t1396 && Truthy(_t1396) ? _t1396 : Arr()), "forEach", ref _ic[567], Fn((V _self1388, int _argc1389, V r_1395, V _a1392, V _a1393, V _a1394, V[] _rest1390) => {
SetK(open_1385, r_1395, ((V)(1D)));
return default;
}, 1, "", false));
me_1386 = NewObj(11).Put("X", X_17).Put("props", NewObj(0).V).Put("state", NewObj(4).Put("cur", GetC(st_1384, "cur", ref _ic[568])).Put("mapHov", (GetC(st_1384, "mapHov", ref _ic[569]) is var _t1397 && Truthy(_t1397) ? _t1397 : V.Null)).Put("mapGo", (GetC(st_1384, "mapGo", ref _ic[570]) is var _t1398 && Truthy(_t1398) ? _t1398 : V.Null)).Put("mapIn", (!(!(Truthy(GetC(st_1384, "mapIn", ref _ic[571])))) ? V.True : V.False)).V).Put("cs", (GetC(st_1384, "cs", ref _ic[572]) is var _t1399 && Truthy(_t1399) ? _t1399 : Arr())).Put("_nat", GetC(mp_53, "_nat", ref _ic[573])).Put("lvl", Fn((V _self1400, int _argc1401, V _a1403, V _a1404, V _a1405, V _a1406, V[] _rest1402) => {
return GetC(st_1384, "lvl", ref _ic[574]);
return default;
}, 0, "lvl", false)).Put("isOpen", Fn((V _self1407, int _argc1408, V r_1414, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
return (!(!(Truthy(GetK(open_1385, r_1414)))) ? V.True : V.False);
return default;
}, 1, "isOpen", false)).Put("seasonNow", Fn((V _self1415, int _argc1416, V _a1418, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
return GetC(st_1384, "season", ref _ic[575]);
return default;
}, 0, "seasonNow", false)).Put("shellOf", Fn((V _self1422, int _argc1423, V r_1429, V _a1426, V _a1427, V _a1428, V[] _rest1424) => {
return NewObj(1).Put("P", NewObj(1).Put("b0", GetK((GetC(st_1384, "b0", ref _ic[576]) is var _t1430 && Truthy(_t1430) ? _t1430 : NewObj(0).V), r_1429)).V).V;
return default;
}, 1, "shellOf", false)).Put("lowest", GetC(mp_53, "lowest", ref _ic[577])).Put("lockVals", GetC(mp_53, "lockVals", ref _ic[578])).V;
v_1387 = InvokeC(GetC(mp_53, "mapVals", ref _ic[579]), "call", ref _ic[580], me_1386, NewObj(0).V);
Set(mp_53, "_nat", GetC(me_1386, "_nat", ref _ic[581]));
Set(GetC(v_1387, "mx", ref _ic[583]), "nat", GetC(me_1386, "_nat", ref _ic[582]));
return InvokeC(G("JSON"), "stringify", ref _ic[584], Call(plain_54, V.Undef, v_1387));
return default;
}, 1, "map", false)).Put("piece", Fn((V _self1431, int _argc1432, V id_1438, V _a1435, V _a1436, V _a1437, V[] _rest1433) => {
V A_1439 = default;
A_1439 = Call(reg_23, V.Undef, id_1438);
return (Truthy(A_1439) ? InvokeC(G("JSON"), "stringify", ref _ic[585], Call(plain_54, V.Undef, A_1439)) : ((V)("null")));
return default;
}, 1, "piece", false)).V);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
