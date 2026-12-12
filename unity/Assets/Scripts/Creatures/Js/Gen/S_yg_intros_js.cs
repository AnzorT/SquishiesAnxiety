// yg-intros.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_intros_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // f (yg-intros.js:27), called directly
        static double H76(double v_77) { return (Round((v_77 * 10D)) / 10D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("[&<>\"]", "g");
_ic = NewIC(118);
_mc = NewMC(74);
_sh = new Shape[23];
_ln = new string[][] {
new string[] { "defs", "body" },
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armL", "armR", "lift", "footL", "footR", "sq", "ly", "lx", "open", "smile", "noArm" },
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armL", "armR", "hLx", "hLy", "teary", "open", "footR", "lx", "ly", "sq" },
new string[] { "footR", "lean", "armL", "armR", "smile", "open", "hap", "tilt", "sq" },
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot", "ls" },
new string[] { "sq", "lift", "footL", "armL", "armR", "tilt", "smile", "open" },
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armL", "armR", "hap", "open", "sq", "footL", "footR" },
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "sit", "armL", "armR", "hap", "open", "smile", "lean" },
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "hRx", "hRy", "armR", "lean", "footL", "sq", "open", "lx", "ly" },
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armR", "hRy", "lift", "sq", "open", "lx", "ly" },
new string[] { "at", "svg" },
new string[] { "armR", "hRy", "lift", "sq", "tilt" },
new string[] { "at", "svg" },
new string[] { "&", "<", ">", "\"" },
new string[] { "fidgets", "look" },
new string[] { "hoop", "soccer", "hop", "tramp", "slide", "corn", "pong" },
new string[] { "TAU", "f", "esc", "lg", "rg", "rays", "spark", "cloud", "speed", "logo", "stk", "wrapL", "badge", "backdrop" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
IC[] _ic739 = _ic;
V YG_16 = default;
double TAU_17 = 0;
V f_18 = default;
V esc_19 = default;
V lg_20 = default;
V rg_21 = default;
V rays_22 = default;
V spark_23 = default;
V cloud_24 = default;
V speed_25 = default;
V logo_26 = default;
V stk_27 = default;
V POOL_28 = default;
V STK_29 = default;
V badge_30 = default;
V wrap_31 = default;
V wrapL_32 = default;
V backdrop_33 = default;
V hoop_34 = default;
V soccer_35 = default;
V hop_36 = default;
V tramp_37 = default;
V slide_38 = default;
V corn_39 = default;
V pong_40 = default;
logo_26 = Fn((V _self41, int _argc42, V u_48, V lines_49, V x_50, V y_51, V[] _rest43) => {
MC[] _mc78 = _mc;
IC[] _ic56 = _ic;
V id_53 = default;
V lh_54 = default;
JsStrBuf s_55 = null;
V o_52 = default;
if (_self41.IsNullish) _self41 = GlobalV;
o_52 = (_argc42 > 4 ? _rest43[0] : V.Undef);
id_53 = ((V)(JsStrBuf.Begin().V(u_48).S("lg").End()));
lh_54 = (GetC(o_52, "lh", ref _ic56[0]) is var _t57 && Truthy(_t57) ? _t57 : ((V)(54D)));
s_55 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_50).S(" ").V(y_51).S(") rotate(").V((GetC(o_52, "rot", ref _ic56[1]) is var _t58 && Truthy(_t58) ? _t58 : ((V)(0D)))).S(")\" font-family=\"Fredoka, Nunito, system-ui, sans-serif\" font-weight=\"700\" text-anchor=\"middle\" stroke-linejoin=\"round\" letter-spacing=\"").V((GetC(o_52, "ls", ref _ic56[2]) is var _t59 && Truthy(_t59) ? _t59 : ((V)(0.5)))).S("\">").End());
InvokeC(lines_49, "forEach", ref _mc78[0], Fn((V _arrowThis68, int _argc60, V t_66, V i_67, V _a64, V _a65, V[] _rest61) => {
IC[] _ic71 = _ic;
V z_69 = default;
V yy_70 = default;
z_69 = ((GetK((GetC(o_52, "sizes", ref _ic71[3]) is var _t72 && Truthy(_t72) ? _t72 : Arr()), i_67) is var _t73 && Truthy(_t73) ? _t73 : GetC(o_52, "size", ref _ic71[4])) is var _t74 && Truthy(_t74) ? _t74 : ((V)(50D)));
yy_70 = (!GetK((GetC(o_52, "ys", ref _ic71[6]) is var _t75 && Truthy(_t75) ? _t75 : Arr()), i_67).IsNullish ? GetK(GetC(o_52, "ys", ref _ic71[5]), i_67) : ((V)((ToNum(i_67) * ToNum(lh_54)))));
s_55.S("<text y=\"").N(H76(ToNum(Add(yy_70, ((V)((ToNum(z_69) * 0.1))))))).S("\" font-size=\"").V(z_69).S("\" fill=\"").V(GetC(o_52, "shade", ref _ic71[7])).S("\" stroke=\"").V(GetC(o_52, "shade", ref _ic71[8])).S("\" stroke-width=\"").N(H76((ToNum(z_69) * 0.32))).S("\">").V(Call(esc_19, V.Undef, t_66)).S("</text>").S("<text y=\"").N(H76(ToNum(yy_70))).S("\" font-size=\"").V(z_69).S("\" fill=\"").V(GetC(o_52, "ink", ref _ic71[9])).S("\" stroke=\"").V(GetC(o_52, "ink", ref _ic71[10])).S("\" stroke-width=\"").N(H76((ToNum(z_69) * 0.2))).S("\">").V(Call(esc_19, V.Undef, t_66)).S("</text>").S("<text y=\"").N(H76(ToNum(yy_70))).S("\" font-size=\"").V(z_69).S("\" fill=\"url(#").V(id_53).S(")\">").V(Call(esc_19, V.Undef, t_66)).S("</text>");
return default;
}, 2, "", true));
return Lit(ref _sh[0], _ln[0], Call(lg_20, V.Undef, id_53, ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), (GetC(o_52, "hi", ref _ic56[11]) is var _t79 && Truthy(_t79) ? _t79 : ((V)("#ffffff")))), Arr(((V)(0.42)), GetC(o_52, "top", ref _ic56[12])), Arr(((V)(1D)), GetC(o_52, "bot", ref _ic56[13])))), ((V)(string.Concat(s_55.Str, "</g>"))));
return default;
}, 5, "logo", false);
badge_30 = Fn((V _self80, int _argc81, V x_87, V y_88, V r_89, V word_90, V[] _rest82) => {
JsStrBuf d_95 = null;
V rot_91 = default;
V fill_92 = default;
V ink_93 = default;
V size_94 = default;
if (_self80.IsNullish) _self80 = GlobalV;
rot_91 = (_argc81 > 4 ? _rest82[0] : V.Undef);
fill_92 = (_argc81 > 5 ? _rest82[1] : V.Undef);
ink_93 = (_argc81 > 6 ? _rest82[2] : V.Undef);
size_94 = (_argc81 > 7 ? _rest82[3] : V.Undef);
d_95 = JsStrBuf.Local("");
{
double i_96 = 0;
i_96 = 0D;
while (true) {
if (!((i_96 < 24D))) break;
double a_98 = 0;
V rr_99 = default;
a_98 = ((i_96 / 24D) * TAU_17);
rr_99 = (NumTruthy((i_96 % 2D)) ? ((V)((ToNum(r_89) * 0.8))) : r_89);
d_95.S((NumTruthy(i_96) ? "L" : "M")).N(H76(ToNum(Add(x_87, ((V)(((FdLibm.Cos(a_98) * ToNum(rr_99)) * 1.25))))))).S(" ").N(H76(ToNum(Add(y_88, ((V)(((FdLibm.Sin(a_98) * ToNum(rr_99)) * 0.82)))))));
i_96++;
}
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"rotate(").V(rot_91).S(" ").V(x_87).S(" ").V(y_88).S(")\"><path d=\"").S(d_95.Str).S("Z\" fill=\"").V(ink_93).S("\" transform=\"translate(0 4)\"/><path d=\"").S(d_95.Str).S("Z\" fill=\"").V(fill_92).S("\" stroke=\"").V(ink_93).S("\" stroke-width=\"3.5\" stroke-linejoin=\"round\"/>").S("<text x=\"").V(x_87).S("\" y=\"").N(H76(ToNum(Add(y_88, ((V)((ToNum(size_94) * 0.36))))))).S("\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"").V(size_94).S("\" text-anchor=\"middle\" fill=\"#ffffff\" stroke=\"").V(ink_93).S("\" stroke-width=\"").N(H76((ToNum(size_94) * 0.2))).S("\" stroke-linejoin=\"round\" paint-order=\"stroke fill\">").V(word_90).S("</text></g>").End()));
return default;
}, 8, "badge", false);
backdrop_33 = Fn((V _self100, int _argc101, V y_107, V tint_108, V op_109, V _a106, V[] _rest102) => {
MC[] _mc124 = _mc;
JsStrBuf s_110 = null;
if (_self100.IsNullish) _self100 = GlobalV;
s_110 = new JsStrBuf(JsStrBuf.Begin().S("<g opacity=\"").V((op_109 is var _t111 && Truthy(_t111) ? _t111 : ((V)(1D)))).S("\">").End());
InvokeC(Arr(Arr(((V)((-130D))), ((V)(0.85))), Arr(((V)((-60D))), ((V)(1D))), Arr(((V)(24D)), ((V)(1.1))), Arr(((V)(92D)), ((V)(0.8))), Arr(((V)(276D)), ((V)(0.9))), Arr(((V)(340D)), ((V)(1.2))), Arr(((V)(430D)), ((V)(1D))), Arr(((V)(500D)), ((V)(0.8))), Arr(((V)(600D)), ((V)(1.1))), Arr(((V)(690D)), ((V)(0.9)))), "forEach", ref _mc124[1], Fn((V _arrowThis123, int _argc112, V _a114, V _a115, V _a116, V _a117, V[] _rest113) => {
V x_120 = default;
V k_122 = default;
{ V _t118 = ListOf(_a114);
{ V _t119 = GetIdx(_t118, 0D);
x_120 = _t119; }
{ V _t121 = GetIdx(_t118, 1D);
k_122 = _t121; }
}
s_110.S("<g transform=\"translate(").V(x_120).S(" ").V(y_107).S(") scale(").V(k_122).S(")\"><rect x=\"-4\" y=\"-30\" width=\"8\" height=\"32\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-14\" cy=\"-40\" r=\"18\" fill=\"").V(GetI(tint_108, 0)).S("\"/><circle cx=\"13\" cy=\"-42\" r=\"20\" fill=\"").V(GetI(tint_108, 0)).S("\"/><circle cx=\"0\" cy=\"-58\" r=\"22\" fill=\"").V(GetI(tint_108, 1)).S("\"/></g>");
return default;
}, 1, "", true));
s_110.S("<rect x=\"-420\" y=\"").N((ToNum(y_107) - 22D)).S("\" width=\"1400\" height=\"5\" fill=\"#fff8ee\"/><rect x=\"-420\" y=\"").N((ToNum(y_107) - 10D)).S("\" width=\"1400\" height=\"5\" fill=\"#fff8ee\"/>");
{
double x_125 = 0;
x_125 = (-414D);
while (true) {
if (!((x_125 < 980D))) break;
s_110.S("<path d=\"M").N(x_125).S(" ").V(Add(y_107, ((V)(2D)))).S("V").N((ToNum(y_107) - 26D)).S("L").N((x_125 + 5D)).S(" ").N((ToNum(y_107) - 31D)).S("L").N((x_125 + 10D)).S(" ").N((ToNum(y_107) - 26D)).S("V").V(Add(y_107, ((V)(2D)))).S("Z\" fill=\"#fffaf2\" stroke=\"#e8d8c2\" stroke-width=\"1\"/>");
x_125 = (x_125 + 16D);
}
}
return ((V)(string.Concat(s_110.Str, "</g>")));
return default;
}, 3, "backdrop", false);
hoop_34 = Fn((V _self127, int _argc128, V u_134, V c_135, V _a132, V _a133, V[] _rest129) => {
IC[] _ic140 = _ic;
V L_136 = default;
V defs_137 = default;
JsStrBuf b_138 = null;
JsStrBuf net_139 = null;
if (_self127.IsNullish) _self127 = GlobalV;
L_136 = Call(logo_26, V.Undef, u_134, Arr(((V)("HOOP SHOT"))), ((V)(180D)), ((V)(84D)), Lit(ref _sh[1], _ln[1], ((V)(52D)), ((V)("#ffd25a")), ((V)("#ff7a2a")), ((V)("#fff6c8")), ((V)("#5a1e3c")), ((V)("#34102a")), ((V)((-4D)))));
defs_137 = Add(Add(Add(Add(Add(Add(GetC(L_136, "defs", ref _ic140[14]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_134).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#ff7a6a"))), Arr(((V)(0.45)), ((V)("#ffad6a"))), Arr(((V)(1D)), ((V)("#ffe2a2")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_134).S("gd").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#efe6d8"))), Arr(((V)(1D)), ((V)("#c9bfae")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_134).S("bl").End())), ((V)("35%")), ((V)("30%")), ((V)("75%")), Arr(Arr(((V)(0D)), ((V)("#ffbb80"))), Arr(((V)(0.55)), ((V)("#f27a2c"))), Arr(((V)(1D)), ((V)("#a8400f")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_134).S("sun").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#fff6d0")), ((V)(0.95))), Arr(((V)(0.5)), ((V)("#ffe08a")), ((V)(0.45))), Arr(((V)(1D)), ((V)("#ffd070")), ((V)(0D)))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_134).S("bd").End())), ((V)(1D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(1D)), ((V)("#e6eefc")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_134).S("pl").End())), ((V)(1D)), ((V)(0D)), Arr(Arr(((V)(0D)), ((V)("#2c2c36"))), Arr(((V)(0.45)), ((V)("#5a5a6a"))), Arr(((V)(1D)), ((V)("#2c2c36"))))));
b_138 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_134).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(262D)), ((V)(222D)), ((V)(20D)), ((V)("#fff4cf")), ((V)(0.2)), ((V)(0.1)))).S("<circle cx=\"262\" cy=\"222\" r=\"150\" fill=\"url(#").V(u_134).S("sun)\"/>").End());
b_138.V(Add(Call(cloud_24, V.Undef, ((V)(52D)), ((V)(150D)), ((V)(0.7)), ((V)(0.55))), Call(cloud_24, V.Undef, ((V)(320D)), ((V)(120D)), ((V)(0.5)), ((V)(0.45)))));
b_138.S("<path d=\"M-10 330V292L30 270L70 292V300L120 300V280L150 262L180 280V330Z\" fill=\"#d97a6a\" opacity=\"0.45\"/>").V(Call(backdrop_33, V.Undef, ((V)(338D)), Arr(((V)("#c9845e")), ((V)("#d99468"))), ((V)(0.55))));
b_138.S("<path d=\"M-420 336H980V640H-420Z\" fill=\"url(#").V(u_134).S("gd)\"/><path d=\"M-420 336H980\" stroke=\"#d8cdbc\" stroke-width=\"3\"/>");
b_138.S("<path d=\"M188 336L246 336L330 640L104 640Z\" fill=\"#ffffff\" opacity=\"0.18\"/><path d=\"M188 336L104 640M246 336L330 640\" stroke=\"#ffffff\" stroke-width=\"5\" opacity=\"0.85\"/><path d=\"M150 470Q217 436 284 470\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" opacity=\"0.85\"/>");
b_138.S("<ellipse cx=\"322\" cy=\"346\" rx=\"34\" ry=\"7\" fill=\"#3a2a55\" opacity=\"0.25\"/><rect x=\"314\" y=\"150\" width=\"17\" height=\"198\" rx=\"5\" fill=\"url(#").V(u_134).S("pl)\"/><path d=\"M322 176L304 190\" stroke=\"#3a3a46\" stroke-width=\"9\" stroke-linecap=\"round\"/>");
b_138.S("<g transform=\"rotate(-3 258 160)\"><rect x=\"186\" y=\"104\" width=\"148\" height=\"104\" rx=\"9\" fill=\"#2a2a36\" transform=\"translate(4 5)\" opacity=\"0.35\"/><rect x=\"186\" y=\"104\" width=\"148\" height=\"104\" rx=\"9\" fill=\"url(#").V(u_134).S("bd)\" stroke=\"#e8483c\" stroke-width=\"6\"/>").S("<path d=\"M196 116L240 116L210 196L196 196Z\" fill=\"#ffffff\" opacity=\"0.8\"/><rect x=\"232\" y=\"146\" width=\"54\" height=\"42\" fill=\"none\" stroke=\"#e8483c\" stroke-width=\"5\"/></g>");
b_138.S("<rect x=\"250\" y=\"203\" width=\"16\" height=\"9\" rx=\"2.5\" fill=\"#b8481a\"/><path d=\"M216 214A44 12 0 0 1 304 214\" fill=\"none\" stroke=\"#b8481a\" stroke-width=\"7\" stroke-linecap=\"round\"/>");
b_138.S("<path d=\"M132 226Q188 40 248 178\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.95\"/>");
b_138.V(Add(Add(Call(spark_23, V.Undef, ((V)(178D)), ((V)(118D)), ((V)(9D))), Call(spark_23, V.Undef, ((V)(212D)), ((V)(138D)), ((V)(5D)))), Call(spark_23, V.Undef, ((V)(146D)), ((V)(160D)), ((V)(6D)))));
b_138.S("<g transform=\"translate(260 202)\"><circle r=\"26\" fill=\"url(#").V(u_134).S("bl)\"/><path d=\"M-26 0H26M0 -26V26M-18 -18Q0 0 -18 18M18 -18Q0 0 18 18\" stroke=\"#6e2c0c\" stroke-width=\"2.4\" fill=\"none\" opacity=\"0.9\"/><ellipse cx=\"-9\" cy=\"-11\" rx=\"9\" ry=\"5.5\" fill=\"#ffffff\" opacity=\"0.35\" transform=\"rotate(-30 -9 -11)\"/></g>");
net_139 = JsStrBuf.Local("");
{
double i_141 = 0;
i_141 = 0D;
while (true) {
if (!((i_141 <= 10D))) break;
double a_143 = 0;
double x0_144 = 0;
double y0_145 = 0;
double x1_146 = 0;
double y1_147 = 0;
a_143 = ((System.Math.PI * i_141) / 10D);
x0_144 = (260D - (FdLibm.Cos(a_143) * 44D));
y0_145 = (214D + (FdLibm.Sin(a_143) * 12D));
x1_146 = (260D - (FdLibm.Cos(a_143) * 26D));
y1_147 = (262D + (FdLibm.Sin(a_143) * 6D));
net_139.S("M").N(H76(x0_144)).S(" ").N(H76(y0_145)).S("L").N(H76(x1_146)).S(" ").N(H76(y1_147));
i_141++;
}
}
{
double k_148 = 0;
k_148 = 1D;
while (true) {
if (!((k_148 <= 3D))) break;
double rr_150 = 0;
double yy_151 = 0;
rr_150 = (44D - (k_148 * 6D));
yy_151 = (214D + (k_148 * 16D));
net_139.S("M").N(H76((260D - rr_150))).S(" ").N(yy_151).S("Q260 ").N(H76((yy_151 + 13D))).S(" ").N(H76((260D + rr_150))).S(" ").N(yy_151);
k_148++;
}
}
b_138.S("<path d=\"").S(net_139.Str).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.95\"/>");
b_138.S("<path d=\"M216 214A44 12 0 0 0 304 214\" fill=\"none\" stroke=\"#f27a2c\" stroke-width=\"8\" stroke-linecap=\"round\"/><path d=\"M222 217A40 9 0 0 0 298 217\" fill=\"none\" stroke=\"#ffc28a\" stroke-width=\"2\" opacity=\"0.8\"/>");
b_138.V(Call(badge_30, V.Undef, ((V)(66D)), ((V)(168D)), ((V)(32D)), ((V)("SWISH!")), ((V)((-10D))), ((V)("#46c0ff")), ((V)("#1e3a7a")), ((V)(19D))));
b_138.S("<ellipse cx=\"94\" cy=\"334\" rx=\"64\" ry=\"12\" fill=\"#3a2a55\" opacity=\"0.22\"/>").V(Call(stk_27, V.Undef, u_134, GetC(c_135, "src", ref _ic140[15]), ((V)(94D)), ((V)(338D)), ((V)(160D)), ((V)((-4D))), (false ? V.True : V.False), Lit(ref _sh[2], _ln[2], ((V)(125D)), ((V)(150D)), ((V)(8D)), ((V)(1.4)), ((V)(1.4)), ((V)((-0.08))), ((V)((-0.7))), ((V)(0.5)), ((V)(0.5)), ((V)(0.3)), ((V)(1D)))));
b_138.V(Add(Add(Call(spark_23, V.Undef, ((V)(308D)), ((V)(240D)), ((V)(8D)), ((V)("#fff6c8"))), Call(spark_23, V.Undef, ((V)(326D)), ((V)(212D)), ((V)(5D)), ((V)("#ffffff")))), Call(spark_23, V.Undef, ((V)(204D)), ((V)(252D)), ((V)(6D)), ((V)("#fff6c8")))));
return Call(wrap_31, V.Undef, u_134, defs_137, ((V)(JsStrBuf.Begin().S(b_138.Str).V(GetC(L_136, "body", ref _ic140[16])).End())));
return default;
}, 2, "hoop", false);
soccer_35 = Fn((V _self152, int _argc153, V u_159, V c_160, V _a157, V _a158, V[] _rest154) => {
MC[] _mc206 = _mc;
IC[] _ic179 = _ic;
V L_161 = default;
V defs_162 = default;
double GX0_163 = 0;
double GX1_164 = 0;
double GY0_165 = 0;
double GY1_166 = 0;
double BX_167 = 0;
double BY_168 = 0;
JsStrBuf b_169 = null;
double KX_170 = 0;
double KY_171 = 0;
double KW_172 = 0;
double KR_173 = 0;
double hx_174 = 0;
double hy_175 = 0;
V pent_176 = default;
double MX_177 = 0;
double MY_178 = 0;
if (_self152.IsNullish) _self152 = GlobalV;
L_161 = Call(logo_26, V.Undef, u_159, Arr(((V)("PENALTY KICK"))), ((V)(214D)), ((V)(54D)), Lit(ref _sh[3], _ln[3], ((V)(44D)), ((V)("#ffffff")), ((V)("#9fe0ff")), ((V)("#ffffff")), ((V)("#123a7a")), ((V)("#0a2050")), ((V)((-3D)))));
defs_162 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(GetC(L_161, "defs", ref _ic179[17]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_159).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#3aaaf6"))), Arr(((V)(0.6)), ((V)("#9fdcff"))), Arr(((V)(1D)), ((V)("#e6f8ff")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_159).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#8fd86a"))), Arr(((V)(1D)), ((V)("#4e9e3c")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_159).S("bl").End())), ((V)("36%")), ((V)("30%")), ((V)("72%")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.65)), ((V)("#eef0f6"))), Arr(((V)(1D)), ((V)("#a9aec0")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_159).S("im").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.45)), ((V)("#fff3a0"))), Arr(((V)(1D)), ((V)("#ffd84a")), ((V)(0D))))))).S("<clipPath id=\"").V(u_159).S("bc\"><circle r=\"20\"/></clipPath>").End()));
GX0_163 = 174D;
GX1_164 = 424D;
GY0_165 = 104D;
GY1_166 = 276D;
BX_167 = 202D;
BY_168 = 134D;
b_169 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_159).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(BX_167)), ((V)(BY_168)), ((V)(26D)), ((V)("#ffffff")), ((V)(0.15)))).V(Call(cloud_24, V.Undef, ((V)(86D)), ((V)(120D)), ((V)(0.55)), ((V)(0.7)))).V(Call(cloud_24, V.Undef, ((V)(520D)), ((V)(66D)), ((V)(0.5)), ((V)(0.65)))).V(Call(cloud_24, V.Undef, ((V)(660D)), ((V)(120D)), ((V)(0.4)), ((V)(0.6)))).End());
b_169.V(Call(backdrop_33, V.Undef, ((V)(196D)), Arr(((V)("#4f9a3e")), ((V)("#62ad4c"))), ((V)(0.9))));
b_169.S("<path d=\"M-20 190H800V380H-20Z\" fill=\"url(#").V(u_159).S("gr)\"/>");
{
double i_180 = 0;
i_180 = (-6D);
while (true) {
if (!((i_180 < 12D))) break;
double x0_182 = 0;
x0_182 = (310D + (i_180 * 60D));
b_169.S("<path d=\"M").N(H76((310D + ((x0_182 - 310D) * 0.4)))).S(" 190L").N(H76((310D + (((x0_182 + 30D) - 310D) * 0.4)))).S(" 190L").N(H76((310D + (((x0_182 + 30D) - 310D) * 2.4)))).S(" 380L").N(H76((310D + ((x0_182 - 310D) * 2.4)))).S(" 380Z\" fill=\"#ffffff\" opacity=\"0.07\"/>");
i_180++;
}
}
b_169.S("<g fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3.2\" opacity=\"0.8\" stroke-linejoin=\"round\"><path d=\"M60 ").N(GY1_166).S("H560\"/><path d=\"M150 ").N(GY1_166).S("L118 300H500L470 ").N(GY1_166).S("\"/><path d=\"M40 ").N(GY1_166).S("L-20 340\"/></g><ellipse cx=\"300\" cy=\"328\" rx=\"7\" ry=\"2.6\" fill=\"#ffffff\" opacity=\"0.9\"/>");
b_169.S("<path d=\"M").N(GX0_163).S(" ").N(GY1_166).S("L").N((GX0_163 + 22D)).S(" ").N((GY1_166 - 16D)).S("H").N((GX1_164 + 22D)).S("L").N(GX1_164).S(" ").N(GY1_166).S("Z\" fill=\"#2a4a20\" opacity=\"0.18\"/>");
b_169.S("<path d=\"M").N((GX0_163 + 22D)).S(" ").N((GY0_165 - 14D)).S("H").N((GX1_164 + 22D)).S("V").N((GY1_166 - 16D)).S("H").N((GX0_163 + 22D)).S("Z\" fill=\"#ffffff\" opacity=\"0.18\"/><g stroke=\"#ffffff\" stroke-width=\"1.3\" opacity=\"0.7\" fill=\"none\">");
{
double x_183 = 0;
x_183 = (GX0_163 + 22D);
while (true) {
if (!((x_183 <= (GX1_164 + 22D)))) break;
b_169.S("<path d=\"M").N(x_183).S(" ").N((GY0_165 - 14D)).S("V").N((GY1_166 - 16D)).S("\"/>");
x_183 = (x_183 + 13D);
}
}
{
double y_185 = 0;
y_185 = (GY0_165 - 14D);
while (true) {
if (!((y_185 <= (GY1_166 - 16D)))) break;
b_169.S("<path d=\"M").N((GX0_163 + 22D)).S(" ").N(y_185).S("H").N((GX1_164 + 22D)).S("\"/>");
y_185 = (y_185 + 13D);
}
}
{
double k_187 = 0;
k_187 = 0D;
while (true) {
if (!((k_187 <= 6D))) break;
double y_189 = 0;
y_189 = (GY0_165 + (((GY1_166 - GY0_165) * k_187) / 6D));
b_169.S("<path d=\"M").N(GX1_164).S(" ").N(H76(y_189)).S("L").N((GX1_164 + 22D)).S(" ").N(H76((y_189 - 15D))).S("\"/>");
k_187++;
}
}
b_169.S("<path d=\"M").N(GX0_163).S(" ").N(GY0_165).S("L").N((GX0_163 + 22D)).S(" ").N((GY0_165 - 14D)).S("M").N(GX1_164).S(" ").N(GY0_165).S("L").N((GX1_164 + 22D)).S(" ").N((GY0_165 - 14D)).S("\"/></g>");
b_169.S("<path d=\"M").N(GX0_163).S(" ").N((GY1_166 + 2D)).S("V").N(GY0_165).S("H").N(GX1_164).S("V").N((GY1_166 + 2D)).S("\" fill=\"none\" stroke=\"#3a4a6a\" stroke-width=\"11\" stroke-linejoin=\"round\" opacity=\"0.3\" transform=\"translate(3 4)\"/><path d=\"M").N(GX0_163).S(" ").N((GY1_166 + 2D)).S("V").N(GY0_165).S("H").N(GX1_164).S("V").N((GY1_166 + 2D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"10\" stroke-linejoin=\"round\"/><path d=\"M").N((GX0_163 + 3D)).S(" ").N((GY1_166 + 1D)).S("V").N((GY0_165 + 3D)).S("H").N((GX1_164 - 3D)).S("V").N((GY1_166 + 1D)).S("\" fill=\"none\" stroke=\"#dfe6f2\" stroke-width=\"2.4\"/>");
KX_170 = 328D;
KY_171 = 226D;
KW_172 = 150D;
KR_173 = (-12D);
hx_174 = (KX_170 - ((0.55 * KW_172) * FdLibm.Sin((((-KR_173) * System.Math.PI) / 180D))));
hy_175 = (KY_171 - ((0.55 * KW_172) * FdLibm.Cos(((KR_173 * System.Math.PI) / 180D))));
b_169.S("<ellipse cx=\"").N((KX_170 - 14D)).S("\" cy=\"").N((GY1_166 - 2D)).S("\" rx=\"46\" ry=\"8\" fill=\"#2a4a20\" opacity=\"0.22\"/>").V(Call(speed_25, V.Undef, ((V)((KX_170 + 30D))), ((V)((KY_171 - 70D))), ((V)((System.Math.PI + 0.25))), ((V)(3D)), ((V)(44D)), ((V)("#ffffff")), ((V)(0.8))));
b_169.V(Call(stk_27, V.Undef, u_159, ((V)("")), ((V)(KX_170)), ((V)(KY_171)), ((V)(KW_172)), ((V)(KR_173)), (false ? V.True : V.False), Lit(ref _sh[4], _ln[4], ((V)(130D)), ((V)(150D)), ((V)((-14D))), ((V)((-28D))), ((V)(1D)), ((V)(1D)), ((V)(5D)), ((V)((-1D))), ((V)((-1D))), ((V)((-0.04)))), V.Null, ((V)("opp"))));
InvokeC(Arr(Arr(((V)((hx_174 + 56D))), ((V)((hy_175 - 30D))), ((V)(7D)), ((V)(20D))), Arr(((V)((hx_174 + 66D))), ((V)((hy_175 - 6D))), ((V)(5.5)), ((V)(34D))), Arr(((V)((hx_174 + 42D))), ((V)((hy_175 - 50D))), ((V)(4.5)), ((V)(8D)))), "forEach", ref _mc206[2], Fn((V _arrowThis205, int _argc190, V _a192, V _a193, V _a194, V _a195, V[] _rest191) => {
V x_198 = default;
V y_200 = default;
V r_202 = default;
V a_204 = default;
{ V _t196 = ListOf(_a192);
{ V _t197 = GetIdx(_t196, 0D);
x_198 = _t197; }
{ V _t199 = GetIdx(_t196, 1D);
y_200 = _t199; }
{ V _t201 = GetIdx(_t196, 2D);
r_202 = _t201; }
{ V _t203 = GetIdx(_t196, 3D);
a_204 = _t203; }
}
b_169.S("<path transform=\"translate(").N(H76(ToNum(x_198))).S(" ").N(H76(ToNum(y_200))).S(") rotate(").V(a_204).S(") scale(").N(H76((ToNum(r_202) / 6D))).S(")\" d=\"M0 -9Q6 -1 6 3A6 6 0 0 1 -6 3Q-6 -1 0 -9Z\" fill=\"#bfe8ff\" stroke=\"#3f8fd0\" stroke-width=\"1.6\"/>");
return default;
}, 1, "", true));
b_169.S("<g stroke=\"#1d3a6a\" stroke-width=\"3\" stroke-linecap=\"round\">").V(InvokeC(InvokeC(Arr(((V)((-118D))), ((V)((-92D))), ((V)((-66D)))), "map", ref _mc206[3], Fn((V _arrowThis214, int _argc207, V d_213, V _a210, V _a211, V _a212, V[] _rest208) => {
double t_215 = 0;
t_215 = ((ToNum(d_213) * System.Math.PI) / 180D);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(H76((hx_174 + (FdLibm.Cos(t_215) * 64D)))).S(" ").N(H76((hy_175 + (FdLibm.Sin(t_215) * 64D)))).S("L").N(H76((hx_174 + (FdLibm.Cos(t_215) * 80D)))).S(" ").N(H76((hy_175 + (FdLibm.Sin(t_215) * 80D)))).S("\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc206[4], ((V)("")))).S("</g>");
b_169.V(Call(badge_30, V.Undef, ((V)((hx_174 + 76D))), ((V)((hy_175 - 62D))), ((V)(19D)), ((V)("!!")), ((V)(10D)), ((V)("#ff6f7a")), ((V)("#7a1428")), ((V)(20D))));
b_169.S("<path d=\"M150 296Q164 196 ").N((BX_167 - 12D)).S(" ").N((BY_168 + 14D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"7\" stroke-linecap=\"round\" stroke-dasharray=\"2 13\" opacity=\"0.9\"/>").V(Call(speed_25, V.Undef, ((V)(BX_167)), ((V)(BY_168)), ((V)((-1.32))), ((V)(5D)), ((V)(70D)), ((V)("#ffffff")), ((V)(0.85))));
b_169.S("<g transform=\"translate(").N(BX_167).S(" ").N(BY_168).S(") rotate(24)\"><circle r=\"20\" fill=\"url(#").V(u_159).S("bl)\" stroke=\"#5a6078\" stroke-width=\"1.4\"/><g clip-path=\"url(#").V(u_159).S("bc)\" fill=\"#2a2a3a\">");
pent_176 = Fn((V _arrowThis226, int _argc216, V cx_222, V cy_223, V r_224, V a_225, V[] _rest217) => {
JsStrBuf d_227 = null;
d_227 = JsStrBuf.Local("");
{
double i_228 = 0;
i_228 = 0D;
while (true) {
if (!((i_228 < 5D))) break;
V t_230 = default;
t_230 = Add(a_225, ((V)(((i_228 / 5D) * TAU_17))));
d_227.S((NumTruthy(i_228) ? "L" : "M")).N(H76(ToNum(Add(cx_222, ((V)((FdLibm.Cos(ToNum(t_230)) * ToNum(r_224)))))))).S(" ").N(H76(ToNum(Add(cy_223, ((V)((FdLibm.Sin(ToNum(t_230)) * ToNum(r_224))))))));
i_228++;
}
}
return ((V)(string.Concat("<path d=\"", d_227.Str, "Z\"/>")));
return default;
}, 4, "", true);
b_169.V(Call(pent_176, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(6.8)), ((V)(((-System.Math.PI) / 2D)))));
{
double i_231 = 0;
i_231 = 0D;
while (true) {
if (!((i_231 < 5D))) break;
double t_233 = 0;
t_233 = (((-System.Math.PI) / 2D) + (((i_231 + 0.5) / 5D) * TAU_17));
b_169.V(Call(pent_176, V.Undef, ((V)((FdLibm.Cos(t_233) * 19.5))), ((V)((FdLibm.Sin(t_233) * 19.5))), ((V)(6.8)), ((V)((t_233 + System.Math.PI)))));
i_231++;
}
}
b_169.S("</g><g stroke=\"#2a2a3a\" stroke-width=\"1.3\">");
{
double i_234 = 0;
i_234 = 0D;
while (true) {
if (!((i_234 < 5D))) break;
double t_236 = 0;
t_236 = (((-System.Math.PI) / 2D) + ((i_234 / 5D) * TAU_17));
b_169.S("<path d=\"M").N(H76((FdLibm.Cos(t_236) * 6.8))).S(" ").N(H76((FdLibm.Sin(t_236) * 6.8))).S("L").N(H76((FdLibm.Cos(t_236) * 13.5))).S(" ").N(H76((FdLibm.Sin(t_236) * 13.5))).S("\"/>");
i_234++;
}
}
b_169.S("</g><ellipse cx=\"-7\" cy=\"-9\" rx=\"7\" ry=\"4\" fill=\"#ffffff\" opacity=\"0.6\" transform=\"rotate(-30 -7 -9)\"/></g>");
b_169.V(Add(Add(Call(spark_23, V.Undef, ((V)((BX_167 - 30D))), ((V)((BY_168 - 28D))), ((V)(7D))), Call(spark_23, V.Undef, ((V)((BX_167 + 34D))), ((V)((BY_168 - 18D))), ((V)(5D)))), Call(spark_23, V.Undef, ((V)(440D)), ((V)(60D)), ((V)(6D)), ((V)("#fff6c8")))));
MX_177 = 96D;
MY_178 = 344D;
b_169.S("<ellipse cx=\"").N((MX_177 + 6D)).S("\" cy=\"").N((MY_178 - 2D)).S("\" rx=\"62\" ry=\"11\" fill=\"#2a4a20\" opacity=\"0.24\"/>");
b_169.S("<circle cx=\"152\" cy=\"300\" r=\"34\" fill=\"url(#").V(u_159).S("im)\"/><path d=\"M152 266L158 288L178 278L164 296L186 304L162 308L170 330L152 314L136 330L142 308L118 306L140 296L126 280L146 288Z\" fill=\"#fff6c8\" stroke=\"#ffb020\" stroke-width=\"2\" stroke-linejoin=\"round\" opacity=\"0.95\"/>");
b_169.S("<path d=\"M88 338Q118 346 140 324Q154 308 152 286\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"9\" stroke-linecap=\"round\" opacity=\"0.75\"/><path d=\"M96 330Q120 334 136 318\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
b_169.V(Call(stk_27, V.Undef, u_159, GetC(c_160, "src", ref _ic179[18]), ((V)(MX_177)), ((V)(MY_178)), ((V)(176D)), ((V)((-8D))), (false ? V.True : V.False), Lit(ref _sh[5], _ln[5], ((V)(10D)), ((V)(2D)), ((V)(40D)), ((V)(152D)), ((V)(1D)), ((V)(0.6)), ((V)(0.7)), ((V)((-6D))), ((V)((-0.04)))), V.Null, V.Null, ((V)(50D))));
return Call(wrapL_32, V.Undef, u_159, defs_162, ((V)(JsStrBuf.Begin().S(b_169.Str).V(GetC(L_161, "body", ref _ic179[19])).End())));
return default;
}, 2, "soccer", false);
hop_36 = Fn((V _self237, int _argc238, V u_244, V c_245, V _a242, V _a243, V[] _rest239) => {
MC[] _mc318 = _mc;
IC[] _ic271 = _ic;
V P_246 = default;
V L_247 = default;
V defs_248 = default;
JsStrBuf b_249 = null;
V q_250 = default;
V cells_251 = default;
V tint_252 = default;
JsStrBuf ch_253 = null;
Tup d1_254 = default;
Tup d2_255 = default;
Tup d3_256 = default;
Tup d4_257 = default;
Tup pb_258 = default;
Tup ck_259 = default;
Tup sh_260 = default;
if (_self237.IsNullish) _self237 = GlobalV;
P_246 = FnTup((V _arrowThis269, int _argc261, V x_267, V z_268, V _a265, V _a266, V[] _rest262) => {
double s_270 = 0;
s_270 = (1D / (1D + (ToNum(z_268) * 0.2)));
return new Tup(((V)(H76((150D + ((ToNum(x_267) * 118D) * s_270))))), ((V)(H76((122D + (268D * s_270))))), ((V)(s_270)));
return default;
}, 2, "", true);
L_247 = Call(logo_26, V.Undef, u_244, Arr(((V)("HOPSCOTCH"))), ((V)(180D)), ((V)(76D)), Lit(ref _sh[6], _ln[6], ((V)(46D)), ((V)("#ffe0f2")), ((V)("#ff6fb8")), ((V)("#ffffff")), ((V)("#6a1a52")), ((V)("#3e0c30")), ((V)((-3D))), ((V)(1D))));
defs_248 = ((V)(JsStrBuf.Begin().V(Add(Add(GetC(L_247, "defs", ref _ic271[20]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_244).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#ffb0d8"))), Arr(((V)(1D)), ((V)("#ffe6c8")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_244).S("pv").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#cfc6cc"))), Arr(((V)(1D)), ((V)("#a99ea6"))))))).S("<filter id=\"").V(u_244).S("ch\" x=\"-5%\" y=\"-5%\" width=\"110%\" height=\"110%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.9\" numOctaves=\"2\" seed=\"3\" result=\"n\"/><feDisplacementMap in=\"SourceGraphic\" in2=\"n\" scale=\"2.6\" xChannelSelector=\"R\" yChannelSelector=\"G\" result=\"dd\"/><feComposite in=\"dd\" in2=\"n\" operator=\"in\"/></filter>").End()));
b_249 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_244).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(180D)), ((V)(118D)), ((V)(26D)), ((V)("#ffffff")), ((V)(0.18)))).End());
b_249.V(Call(backdrop_33, V.Undef, ((V)(122D)), Arr(((V)("#7cc06a")), ((V)("#93d07c"))), ((V)(0.75))));
q_250 = Fn((V _arrowThis280, int _argc272, V pts_278, V a_279, V _a276, V _a277, V[] _rest273) => {
MC[] _mc289 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_278, "map", ref _mc289[5], Fn((V _arrowThis288, int _argc281, V p_287, V _a284, V _a285, V _a286, V[] _rest282) => {
return ((V)(JsStrBuf.Begin().V(GetI(p_287, 0)).S(" ").V(GetI(p_287, 1)).End()));
}, 1, "", true)), "join", ref _mc289[6], ((V)("L")))).S("Z\" ").V(a_279).S("/>").End()));
}, 2, "", true);
b_249.S("<path d=\"M-420 118H980V640H-420Z\" fill=\"#7cc46a\"/>").V(Call(q_250, V.Undef, Arr(Call(P_246, V.Undef, ((V)((-1.55))), ((V)(40D))), Call(P_246, V.Undef, ((V)(1.55)), ((V)(40D))), Call(P_246, V.Undef, ((V)(1.55)), ((V)((-1.2)))), Call(P_246, V.Undef, ((V)((-1.55))), ((V)((-1.2))))), ((V)(JsStrBuf.Begin().S("fill=\"url(#").V(u_244).S("pv)\"").End()))));
{
double z_290 = 0;
z_290 = 0D;
while (true) {
if (!((z_290 < 30D))) break;
Tup a_292 = default;
Tup b2_293 = default;
a_292 = CallT(P_246, V.Undef, ((V)((-1.55))), ((V)(z_290)));
b2_293 = CallT(P_246, V.Undef, ((V)(1.55)), ((V)(z_290)));
b_249.S("<path d=\"M").V(a_292.Get(0)).S(" ").V(a_292.Get(1)).S("L").V(b2_293.Get(0)).S(" ").V(b2_293.Get(1)).S("\" stroke=\"#958a92\" stroke-width=\"").N(H76((1.6 * ToNum(a_292.Get(2))))).S("\" opacity=\"0.7\"/>");
z_290 = (z_290 + 1.6);
}
}
b_249.V(Add(Call(q_250, V.Undef, Arr(Call(P_246, V.Undef, ((V)((-1.55))), ((V)(40D))), Call(P_246, V.Undef, ((V)((-1.45))), ((V)(40D))), Call(P_246, V.Undef, ((V)((-1.45))), ((V)((-1.2)))), Call(P_246, V.Undef, ((V)((-1.55))), ((V)((-1.2))))), ((V)("fill=\"#e6dde2\""))), Call(q_250, V.Undef, Arr(Call(P_246, V.Undef, ((V)(1.45)), ((V)(40D))), Call(P_246, V.Undef, ((V)(1.55)), ((V)(40D))), Call(P_246, V.Undef, ((V)(1.55)), ((V)((-1.2)))), Call(P_246, V.Undef, ((V)(1.45)), ((V)((-1.2))))), ((V)("fill=\"#e6dde2\"")))));
cells_251 = Arr(Arr(((V)((-0.5))), ((V)(0.5)), ((V)(0D)), ((V)(1D)), ((V)("1"))), Arr(((V)((-1D))), ((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)("2"))), Arr(((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(2D)), ((V)("3"))), Arr(((V)((-0.5))), ((V)(0.5)), ((V)(2D)), ((V)(3D)), ((V)("4"))), Arr(((V)((-1D))), ((V)(0D)), ((V)(3D)), ((V)(4D)), ((V)("5"))), Arr(((V)(0D)), ((V)(1D)), ((V)(3D)), ((V)(4D)), ((V)("6"))), Arr(((V)((-0.5))), ((V)(0.5)), ((V)(4D)), ((V)(5D)), ((V)("7"))), Arr(((V)((-1D))), ((V)(0D)), ((V)(5D)), ((V)(6D)), ((V)("8"))), Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(6D)), ((V)("9"))), Arr(((V)((-0.5))), ((V)(0.5)), ((V)(6D)), ((V)(7D)), ((V)("10"))));
tint_252 = Arr(((V)("#ff9fd0")), ((V)("#9fd8ff")), ((V)("#fff09a")), ((V)("#b6f0a0")));
ch_253 = new JsStrBuf("");
InvokeC(cells_251, "forEach", ref _mc318[7], Fn((V _arrowThis312, int _argc294, V _a296, V i_300, V _a298, V _a299, V[] _rest295) => {
V a_313 = default;
V b2_314 = default;
V cc_315 = default;
V d_316 = default;
Tup m_317 = default;
V x0_303 = default;
V x1_305 = default;
V z0_307 = default;
V z1_309 = default;
V n_311 = default;
{ V _t301 = ListOf(_a296);
{ V _t302 = GetIdx(_t301, 0D);
x0_303 = _t302; }
{ V _t304 = GetIdx(_t301, 1D);
x1_305 = _t304; }
{ V _t306 = GetIdx(_t301, 2D);
z0_307 = _t306; }
{ V _t308 = GetIdx(_t301, 3D);
z1_309 = _t308; }
{ V _t310 = GetIdx(_t301, 4D);
n_311 = _t310; }
}
a_313 = Call(P_246, V.Undef, x0_303, z0_307);
b2_314 = Call(P_246, V.Undef, x1_305, z0_307);
cc_315 = Call(P_246, V.Undef, x1_305, z1_309);
d_316 = Call(P_246, V.Undef, x0_303, z1_309);
m_317 = CallT(P_246, V.Undef, ((V)((ToNum(Add(x0_303, x1_305)) / 2D))), ((V)((ToNum(Add(z0_307, z1_309)) / 2D))));
ch_253.V(Call(q_250, V.Undef, Arr(a_313, b2_314, cc_315, d_316), ((V)(JsStrBuf.Begin().S("fill=\"").V(GetIdx(tint_252, (ToNum(i_300) % 4D))).S("\" fill-opacity=\"0.32\" stroke=\"#ffffff\" stroke-width=\"").N(H76((4.2 * ToNum(GetI(a_313, 2))))).S("\" stroke-linejoin=\"round\"").End()))));
ch_253.S("<text x=\"").V(m_317.Get(0)).S("\" y=\"").N(H76(ToNum(Add(m_317.Get(1), ((V)((9D * ToNum(m_317.Get(2))))))))).S("\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"").N(H76((27D * ToNum(m_317.Get(2))))).S("\" text-anchor=\"middle\" fill=\"").V(GetIdx(Arr(((V)("#ff5fae")), ((V)("#3aa8f0")), ((V)("#f0b400")), ((V)("#4cbf3a"))), (ToNum(i_300) % 4D))).S("\" stroke=\"#ffffff\" stroke-width=\"").N(H76((1.6 * ToNum(m_317.Get(2))))).S("\" paint-order=\"stroke fill\">").V(n_311).S("</text>");
return default;
}, 2, "", true));
{
JsStrBuf d_319 = null;
Tup hm_320 = default;
d_319 = JsStrBuf.Local("");
{
double i_321 = 0;
i_321 = 0D;
while (true) {
if (!((i_321 <= 16D))) break;
double t_323 = 0;
Tup p_324 = default;
t_323 = ((System.Math.PI * i_321) / 16D);
p_324 = CallT(P_246, V.Undef, ((V)(((-FdLibm.Cos(t_323)) * 0.75))), ((V)((7D + (FdLibm.Sin(t_323) * 0.9)))));
d_319.S((NumTruthy(i_321) ? "L" : "M")).V(p_324.Get(0)).S(" ").V(p_324.Get(1));
i_321++;
}
}
hm_320 = CallT(P_246, V.Undef, ((V)(0D)), ((V)(7.4)));
ch_253.S("<path d=\"").S(d_319.Str).S("Z\" fill=\"#d9b8ff\" fill-opacity=\"0.35\" stroke=\"#ffffff\" stroke-width=\"2.4\"/><text x=\"").V(hm_320.Get(0)).S("\" y=\"").N(H76(ToNum(Add(hm_320.Get(1), ((V)(4D)))))).S("\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"11\" text-anchor=\"middle\" fill=\"#9a5ae0\" stroke=\"#ffffff\" stroke-width=\"1\" paint-order=\"stroke fill\">HOME</text>");
}
d1_254 = CallT(P_246, V.Undef, ((V)((-1.2))), ((V)(0.9)));
d2_255 = CallT(P_246, V.Undef, ((V)(1.2)), ((V)(5.6)));
d3_256 = CallT(P_246, V.Undef, ((V)((-1.25))), ((V)(4.4)));
d4_257 = CallT(P_246, V.Undef, ((V)((-1.25))), ((V)(2.5)));
ch_253.S("<path transform=\"translate(").V(d1_254.Get(0)).S(" ").V(d1_254.Get(1)).S(") scale(").N(H76((ToNum(d1_254.Get(2)) * 1.3))).S(")\" d=\"M0 -13L3.8 -4.6L13 -4.2L5.8 1.6L8.2 10.6L0 5.4L-8.2 10.6L-5.8 1.6L-13 -4.2L-3.8 -4.6Z\" fill=\"none\" stroke=\"#fff09a\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/>");
ch_253.S("<path transform=\"translate(").V(d2_255.Get(0)).S(" ").V(d2_255.Get(1)).S(") scale(").N(H76((ToNum(d2_255.Get(2)) * 1.3))).S(")\" d=\"M0 9C-14 0 -12 -12 -5 -11C-2 -10.5 0 -8 0 -6C0 -8 2 -10.5 5 -11C12 -12 14 0 0 9Z\" fill=\"none\" stroke=\"#ff9fd0\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/>");
ch_253.S("<g transform=\"translate(").V(d3_256.Get(0)).S(" ").V(d3_256.Get(1)).S(") scale(").N(H76((ToNum(d3_256.Get(2)) * 1.2))).S(")\" fill=\"none\" stroke=\"#9fd8ff\" stroke-width=\"2.4\" stroke-linecap=\"round\"><circle r=\"6\"/><path d=\"M0 -10V-14M0 10V14M-10 0H-14M10 0H14M7 -7L10 -10M-7 7L-10 10M7 7L10 10M-7 -7L-10 -10\"/></g>");
ch_253.S("<g transform=\"translate(").V(d4_257.Get(0)).S(" ").V(d4_257.Get(1)).S(") scale(").N(H76((ToNum(d4_257.Get(2)) * 1.2))).S(")\" fill=\"none\" stroke=\"#b6f0a0\" stroke-width=\"2.4\" stroke-linecap=\"round\"><path d=\"M-10 6Q0 -12 10 6\"/><path d=\"M-6 6Q0 -4 6 6\"/></g>");
b_249.S("<g filter=\"url(#").V(u_244).S("ch)\">").S(ch_253.Str).S("</g>");
pb_258 = CallT(P_246, V.Undef, ((V)(0.1)), ((V)(4.55)));
b_249.S("<ellipse cx=\"").V(pb_258.Get(0)).S("\" cy=\"").N(H76(ToNum(Add(pb_258.Get(1), ((V)(2D)))))).S("\" rx=\"").N(H76((10D * ToNum(pb_258.Get(2))))).S("\" ry=\"").N(H76((4D * ToNum(pb_258.Get(2))))).S("\" fill=\"#4a3a48\" opacity=\"0.3\"/><ellipse cx=\"").V(pb_258.Get(0)).S("\" cy=\"").V(pb_258.Get(1)).S("\" rx=\"").N(H76((9D * ToNum(pb_258.Get(2))))).S("\" ry=\"").N(H76((6D * ToNum(pb_258.Get(2))))).S("\" fill=\"#8a7f92\" stroke=\"#5a5064\" stroke-width=\"1\"/><ellipse cx=\"").N(H76((ToNum(pb_258.Get(0)) - 2D))).S("\" cy=\"").N(H76((ToNum(pb_258.Get(1)) - 2D))).S("\" rx=\"").N(H76((3D * ToNum(pb_258.Get(2))))).S("\" ry=\"").N(H76((1.6 * ToNum(pb_258.Get(2))))).S("\" fill=\"#ffffff\" opacity=\"0.5\"/>");
ck_259 = CallT(P_246, V.Undef, ((V)((-1.25))), ((V)(0.2)));
b_249.S("<g transform=\"translate(").V(ck_259.Get(0)).S(" ").V(ck_259.Get(1)).S(") rotate(-24)\"><rect x=\"-14\" y=\"-4.5\" width=\"28\" height=\"9\" rx=\"4.5\" fill=\"#ff9fd0\"/><rect x=\"-14\" y=\"-4.5\" width=\"9\" height=\"9\" rx=\"4.5\" fill=\"#ffffff\" opacity=\"0.6\"/></g>");
sh_260 = CallT(P_246, V.Undef, ((V)(1.22)), ((V)(1.2)));
b_249.S("<ellipse cx=\"").V(sh_260.Get(0)).S("\" cy=\"").V(sh_260.Get(1)).S("\" rx=\"").N(H76((52D * ToNum(sh_260.Get(2))))).S("\" ry=\"").N(H76((12D * ToNum(sh_260.Get(2))))).S("\" fill=\"#3a2040\" opacity=\"0.25\"/>");
b_249.S("<g fill=\"#ffffff\" opacity=\"0.7\"><circle cx=\"").N(H76((ToNum(sh_260.Get(0)) - 40D))).S("\" cy=\"").N(H76(ToNum(Add(sh_260.Get(1), ((V)(2D)))))).S("\" r=\"6\"/><circle cx=\"").N(H76((ToNum(sh_260.Get(0)) - 50D))).S("\" cy=\"").N(H76((ToNum(sh_260.Get(1)) - 6D))).S("\" r=\"4\"/><circle cx=\"").N(H76(ToNum(Add(sh_260.Get(0), ((V)(44D)))))).S("\" cy=\"").N(H76((ToNum(sh_260.Get(1)) - 2D))).S("\" r=\"5\"/></g>");
b_249.V(Call(stk_27, V.Undef, u_244, GetC(c_245, "src", ref _ic271[21]), sh_260.Get(0), ((V)(H76((ToNum(sh_260.Get(1)) - 40D)))), ((V)(128D)), ((V)((-8D))), (false ? V.True : V.False), Lit(ref _sh[7], _ln[7], ((V)((-0.06))), ((V)(6D)), ((V)(3D)), ((V)(70D)), ((V)(70D)), ((V)(2D)), ((V)(0.5)), ((V)(0.3)))));
b_249.S("<path d=\"M").N(H76((ToNum(sh_260.Get(0)) - 52D))).S(" ").N(H76((ToNum(sh_260.Get(1)) - 66D))).S("q-10 14 -2 30M").N(H76(ToNum(Add(sh_260.Get(0), ((V)(54D)))))).S(" ").N(H76((ToNum(sh_260.Get(1)) - 70D))).S("q10 14 2 30\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3.5\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
b_249.V(Add(Add(Call(spark_23, V.Undef, ((V)(60D)), ((V)(170D)), ((V)(7D))), Call(spark_23, V.Undef, ((V)(318D)), ((V)(168D)), ((V)(6D)))), Call(spark_23, V.Undef, ((V)(226D)), ((V)(150D)), ((V)(4D)))));
return Call(wrap_31, V.Undef, u_244, defs_248, ((V)(JsStrBuf.Begin().S(b_249.Str).V(GetC(L_247, "body", ref _ic271[22])).End())));
return default;
}, 2, "hop", false);
tramp_37 = Fn((V _self325, int _argc326, V u_332, V c_333, V _a330, V _a331, V[] _rest327) => {
MC[] _mc352 = _mc;
IC[] _ic337 = _ic;
V L_334 = default;
V defs_335 = default;
JsStrBuf b_336 = null;
if (_self325.IsNullish) _self325 = GlobalV;
L_334 = Call(logo_26, V.Undef, u_332, Arr(((V)("BOUNCE UP!"))), ((V)(180D)), ((V)(80D)), Lit(ref _sh[8], _ln[8], ((V)(52D)), ((V)("#ffffff")), ((V)("#b9c2ff")), ((V)("#ffffff")), ((V)("#2a1f7a")), ((V)("#160f48")), ((V)((-4D)))));
defs_335 = Add(Add(Add(GetC(L_334, "defs", ref _ic337[23]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_332).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#2e2f9a"))), Arr(((V)(0.38)), ((V)("#6f78f0"))), Arr(((V)(0.75)), ((V)("#a9cbff"))), Arr(((V)(1D)), ((V)("#dff0ff")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_332).S("gl").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.7))), Arr(((V)(1D)), ((V)("#ffffff")), ((V)(0D)))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_332).S("mt").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#3a3a4e"))), Arr(((V)(1D)), ((V)("#1e1e2a"))))));
b_336 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_332).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(180D)), ((V)(214D)), ((V)(24D)), ((V)("#ffffff")), ((V)(0.1)))).End());
InvokeC(Arr(Arr(((V)(30D)), ((V)(40D)), ((V)(5D))), Arr(((V)(76D)), ((V)(120D)), ((V)(3D))), Arr(((V)(320D)), ((V)(46D)), ((V)(4D))), Arr(((V)(286D)), ((V)(132D)), ((V)(3D))), Arr(((V)(340D)), ((V)(186D)), ((V)(3D))), Arr(((V)(24D)), ((V)(196D)), ((V)(3D))), Arr(((V)(130D)), ((V)(26D)), ((V)(3D))), Arr(((V)(232D)), ((V)(22D)), ((V)(4D)))), "forEach", ref _mc352[8], Fn((V _arrowThis351, int _argc338, V _a340, V _a341, V _a342, V _a343, V[] _rest339) => {
V x_346 = default;
V y_348 = default;
V r_350 = default;
{ V _t344 = ListOf(_a340);
{ V _t345 = GetIdx(_t344, 0D);
x_346 = _t345; }
{ V _t347 = GetIdx(_t344, 1D);
y_348 = _t347; }
{ V _t349 = GetIdx(_t344, 2D);
r_350 = _t349; }
}
b_336.V(Call(spark_23, V.Undef, x_346, y_348, r_350, ((V)("#fff8d0")), ((V)(0.95))));
return default;
}, 1, "", true));
b_336.S("<g><rect x=\"12\" y=\"150\" width=\"20\" height=\"230\" rx=\"10\" fill=\"#ffffff\" opacity=\"0.25\"/>");
{
double i_353 = 0;
i_353 = 0D;
while (true) {
if (!((i_353 <= 10D))) break;
double y_355 = 0;
y_355 = (372D - (i_353 * 21.5));
b_336.S("<path d=\"M14 ").N(y_355).S("H").N((NumTruthy((i_353 % 5D)) ? 22D : 30D)).S("\" stroke=\"#ffffff\" stroke-width=\"").N((NumTruthy((i_353 % 5D)) ? 2D : 3D)).S("\" opacity=\"0.85\"/>");
i_353++;
}
}
b_336.S("<text x=\"36\" y=\"160\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"13\" fill=\"#ffffff\">10 m</text><text x=\"36\" y=\"268\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"13\" fill=\"#ffffff\" opacity=\"0.8\">5 m</text></g>");
b_336.V(Add(Add(Add(Call(cloud_24, V.Undef, ((V)(296D)), ((V)(300D)), ((V)(0.95)), ((V)(0.95))), Call(cloud_24, V.Undef, ((V)(70D)), ((V)(330D)), ((V)(0.8)), ((V)(0.9)))), Call(cloud_24, V.Undef, ((V)(188D)), ((V)(352D)), ((V)(1.1)), ((V)(0.95)))), Call(cloud_24, V.Undef, ((V)(318D)), ((V)(214D)), ((V)(0.45)), ((V)(0.7)))));
b_336.S("<g transform=\"translate(180 384)\"><path d=\"M-92 4L-80 46M92 4L80 46M-30 16L-26 54M30 16L26 54\" stroke=\"#2a2a3a\" stroke-width=\"5\" stroke-linecap=\"round\"/><ellipse rx=\"104\" ry=\"24\" fill=\"#4f8fff\"/><ellipse rx=\"104\" ry=\"24\" fill=\"none\" stroke=\"#2f5fd0\" stroke-width=\"3\"/><ellipse rx=\"86\" ry=\"18\" fill=\"url(#").V(u_332).S("mt)\"/>").S("<path d=\"M-78 -2Q0 14 78 -2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2\" opacity=\"0.18\"/></g>");
b_336.S("<path d=\"M178 370Q160 300 176 250\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
b_336.S("<circle cx=\"180\" cy=\"190\" r=\"104\" fill=\"url(#").V(u_332).S("gl)\"/>");
b_336.S("<g fill=\"none\" stroke=\"#ffffff\" stroke-linecap=\"round\" opacity=\"0.9\"><path d=\"M98 196A86 26 -14 0 0 268 158\" stroke-width=\"5\"/><path d=\"M106 226A80 22 -14 0 0 256 196\" stroke-width=\"3.5\" opacity=\"0.7\"/></g>");
b_336.V(Call(stk_27, V.Undef, u_332, GetC(c_333, "src", ref _ic337[24]), ((V)(182D)), ((V)(262D)), ((V)(156D)), ((V)(14D)), (false ? V.True : V.False), Lit(ref _sh[9], _ln[9], ((V)(150D)), ((V)(150D)), ((V)(1D)), ((V)(0.7)), ((V)((-0.1))), ((V)(2D)), ((V)(2D)))));
b_336.S("<path d=\"M268 158A86 26 -14 0 0 98 196\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-dasharray=\"0 120 140 400\" opacity=\"0.9\"/>");
b_336.V(Add(Add(Call(spark_23, V.Undef, ((V)(270D)), ((V)(112D)), ((V)(9D)), ((V)("#fff6c8"))), Call(spark_23, V.Undef, ((V)(96D)), ((V)(140D)), ((V)(7D)), ((V)("#ffffff")))), Call(spark_23, V.Undef, ((V)(290D)), ((V)(250D)), ((V)(6D)), ((V)("#ffffff")))));
return Call(wrap_31, V.Undef, u_332, defs_335, ((V)(JsStrBuf.Begin().S(b_336.Str).V(GetC(L_334, "body", ref _ic337[25])).End())));
return default;
}, 2, "tramp", false);
slide_38 = Fn((V _self356, int _argc357, V u_363, V c_364, V _a361, V _a362, V[] _rest358) => {
MC[] _mc442 = _mc;
IC[] _ic443 = _ic;
V L_365 = default;
double A_366 = 0;
double B_367 = 0;
double FX_368 = 0;
double FY_369 = 0;
double LX_370 = 0;
double LY_371 = 0;
double HW_372 = 0;
double OX_373 = 0;
double OY_374 = 0;
V P_375 = default;
V pt_376 = default;
V pl_377 = default;
double S0_378 = 0;
double RS_379 = 0;
double LE_380 = 0;
double RH_381 = 0;
double CH_382 = 0;
V hr_383 = default;
double WH_384 = 0;
V bands_385 = default;
V ss_386 = default;
V defs_387 = default;
JsStrBuf b_388 = null;
double T0_389 = 0;
double tH_390 = 0;
V post_391 = default;
V fp_392 = default;
Tup pc_393 = default;
V kp_394 = default;
V edge_395 = default;
V rev_396 = default;
V gp_397 = default;
V q_398 = default;
V sp_399 = default;
V gn_400 = default;
V rk_401 = default;
V spl_402 = default;
Tup me_403 = default;
if (_self356.IsNullish) _self356 = GlobalV;
L_365 = Call(logo_26, V.Undef, u_363, Arr(((V)("SLIDE & SPLASH!"))), ((V)(250D)), ((V)(54D)), Lit(ref _sh[10], _ln[10], ((V)(44D)), ((V)("#ffffff")), ((V)("#7ff0e0")), ((V)("#ffffff")), ((V)("#0e4a6a")), ((V)("#072c44")), ((V)((-3D)))));
A_366 = ((32D * System.Math.PI) / 180D);
B_367 = (((-24D) * System.Math.PI) / 180D);
FX_368 = FdLibm.Cos(A_366);
FY_369 = FdLibm.Sin(A_366);
LX_370 = FdLibm.Cos(B_367);
LY_371 = FdLibm.Sin(B_367);
HW_372 = 44D;
OX_373 = 196D;
OY_374 = 208D;
P_375 = FnTup((V _arrowThis413, int _argc404, V s_410, V l_411, V h_412, V _a409, V[] _rest405) => {
return new Tup(((V)(((OX_373 + (ToNum(s_410) * FX_368)) + ((ToNum(l_411) * HW_372) * LX_370)))), ((V)((((OY_374 + (ToNum(s_410) * FY_369)) + ((ToNum(l_411) * HW_372) * LY_371)) - ToNum((h_412 is var _t414 && Truthy(_t414) ? _t414 : ((V)(0D))))))));
}, 3, "", true);
pt_376 = Fn((V _arrowThis422, int _argc415, V q_421, V _a418, V _a419, V _a420, V[] _rest416) => {
return ((V)(JsStrBuf.Begin().N(H76(ToNum(GetI(q_421, 0)))).S(" ").N(H76(ToNum(GetI(q_421, 1)))).End()));
}, 1, "", true);
pl_377 = Fn((V _arrowThis430, int _argc423, V a_429, V _a426, V _a427, V _a428, V[] _rest424) => {
MC[] _mc431 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(a_429, "map", ref _mc431[9], pt_376), "join", ref _mc431[10], ((V)("L")))).S("Z").End()));
}, 1, "", true);
S0_378 = (-150D);
RS_379 = 92D;
LE_380 = 162D;
RH_381 = 30D;
CH_382 = 30D;
hr_383 = Fn((V _arrowThis439, int _argc432, V s_438, V _a435, V _a436, V _a437, V[] _rest433) => {
return ((V)((CH_382 + (LeN(s_438, RS_379) ? 0D : (RH_381 * Pow(((ToNum(s_438) - RS_379) / (LE_380 - RS_379)), 2D))))));
}, 1, "", true);
WH_384 = 10D;
bands_385 = Arr(((V)("#ff7a8a")), ((V)("#ffa95a")), ((V)("#ffdc5a")), ((V)("#7fd870")), ((V)("#5cb8ff")), ((V)("#a98bff")));
ss_386 = Arr();
{
double s_440 = 0;
s_440 = S0_378;
while (true) {
if (!((s_440 <= (LE_380 + 0.1)))) break;
PushC(ss_386, ref _mc442[11], ((V)(s_440)));
s_440 = (s_440 + ((s_440 < RS_379) ? (RS_379 - S0_378) : ((LE_380 - RS_379) / 10D)));
}
}
defs_387 = Add(Add(Add(GetC(L_365, "defs", ref _ic443[26]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_363).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#a6e07e"))), Arr(((V)(1D)), ((V)("#5fae4a")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_363).S("wt").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#8fe0ff"))), Arr(((V)(1D)), ((V)("#3fa6e6")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_363).S("gd").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#fff6b0"))), Arr(((V)(1D)), ((V)("#ffd84a"))))));
b_388 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_363).S("gr)\"/>").V(Call(rays_22, V.Undef, ((V)(400D)), ((V)(300D)), ((V)(26D)), ((V)("#ffffff")), ((V)(0.12)))).End());
InvokeC(Arr(Arr(((V)(40D)), ((V)(300D))), Arr(((V)(120D)), ((V)(330D))), Arr(((V)(24D)), ((V)(236D))), Arr(((V)(300D)), ((V)(120D))), Arr(((V)(420D)), ((V)(160D))), Arr(((V)(470D)), ((V)(118D))), Arr(((V)(250D)), ((V)(336D))), Arr(((V)(380D)), ((V)(210D))), Arr(((V)(150D)), ((V)(270D)))), "forEach", ref _mc442[12], Fn((V _arrowThis456, int _argc444, V _a446, V i_450, V _a448, V _a449, V[] _rest445) => {
V x_453 = default;
V y_455 = default;
{ V _t451 = ListOf(_a446);
{ V _t452 = GetIdx(_t451, 0D);
x_453 = _t452; }
{ V _t454 = GetIdx(_t451, 1D);
y_455 = _t454; }
}
b_388.S("<path d=\"M").N((ToNum(x_453) - 5D)).S(" ").V(y_455).S("l2 -8l3 6l3 -10l3 10l3 -7l2 9Z\" fill=\"#4f9a3e\" opacity=\"0.7\"/>");
if (NumTruthy((ToNum(i_450) % 2D))) {
{
double j_457 = 0;
j_457 = 0D;
while (true) {
if (!((j_457 < 5D))) break;
b_388.S("<circle cx=\"").N(H76(ToNum(Add(Add(x_453, ((V)(12D))), ((V)((FdLibm.Cos((j_457 * 1.2566)) * 2.6))))))).S("\" cy=\"").N(H76(((ToNum(y_455) - 4D) + (FdLibm.Sin((j_457 * 1.2566)) * 2.6)))).S("\" r=\"2\" fill=\"").V(GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (ToNum(i_450) % 4D))).S("\"/>");
j_457++;
}
}
}
return default;
}, 2, "", true));
InvokeC(Arr(Arr(((V)(352D)), ((V)(176D)), ((V)(0.75))), Arr(((V)(430D)), ((V)(150D)), ((V)(0.95))), Arr(((V)(520D)), ((V)(120D)), ((V)(1.1)))), "forEach", ref _mc442[13], Fn((V _arrowThis472, int _argc459, V _a461, V _a462, V _a463, V _a464, V[] _rest460) => {
V x_467 = default;
V y_469 = default;
V k_471 = default;
{ V _t465 = ListOf(_a461);
{ V _t466 = GetIdx(_t465, 0D);
x_467 = _t466; }
{ V _t468 = GetIdx(_t465, 1D);
y_469 = _t468; }
{ V _t470 = GetIdx(_t465, 2D);
k_471 = _t470; }
}
b_388.S("<ellipse cx=\"").V(x_467).S("\" cy=\"").V(Add(y_469, ((V)(2D)))).S("\" rx=\"").N(H76((34D * ToNum(k_471)))).S("\" ry=\"").N(H76((12D * ToNum(k_471)))).S("\" fill=\"#2d4a22\" opacity=\"0.2\"/><g transform=\"translate(").V(x_467).S(" ").V(y_469).S(") scale(").V(k_471).S(")\"><rect x=\"-5\" y=\"-38\" width=\"10\" height=\"40\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-17\" cy=\"-48\" r=\"21\" fill=\"#57a854\"/><circle cx=\"15\" cy=\"-50\" r=\"23\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-70\" r=\"25\" fill=\"#6cbb5c\"/><circle cx=\"-7\" cy=\"-76\" r=\"10\" fill=\"#8fd47a\" opacity=\"0.8\"/></g>");
return default;
}, 1, "", true));
T0_389 = (S0_378 - 64D);
tH_390 = CH_382;
post_391 = Fn((V _arrowThis483, int _argc473, V s_479, V l_480, V h0_481, V h1_482, V[] _rest474) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_479, l_480, h0_481))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_479, l_480, h1_482))).S("\" stroke=\"#a89ad0\" stroke-width=\"8.5\" stroke-linecap=\"round\"/><path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_479, l_480, h0_481))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_479, l_480, h1_482))).S("\" stroke=\"#ffffff\" stroke-width=\"6\" stroke-linecap=\"round\"/>").End()));
}, 4, "", true);
b_388.S("<path d=\"").V(Call(pl_377, V.Undef, Arr(Call(P_375, V.Undef, ((V)((T0_389 - 8D))), ((V)((-1.25))), ((V)(0D))), Call(P_375, V.Undef, ((V)((S0_378 + 14D))), ((V)((-1.25))), ((V)(0D))), Call(P_375, V.Undef, ((V)((S0_378 + 14D))), ((V)(1.25)), ((V)(0D))), Call(P_375, V.Undef, ((V)((T0_389 - 8D))), ((V)(1.25)), ((V)(0D)))))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").V(Call(post_391, V.Undef, ((V)(T0_389)), ((V)(1.15)), ((V)(0D)), ((V)((tH_390 + 44D))))).V(Call(post_391, V.Undef, ((V)(S0_378)), ((V)(1.15)), ((V)(0D)), ((V)((tH_390 + 44D))))).V(Call(post_391, V.Undef, ((V)(T0_389)), ((V)((-1.15))), ((V)(0D)), ((V)((tH_390 + 44D)))));
b_388.S("<path d=\"").V(Call(pl_377, V.Undef, Arr(Call(P_375, V.Undef, ((V)(T0_389)), ((V)((-1.15))), ((V)(tH_390))), Call(P_375, V.Undef, ((V)(S0_378)), ((V)((-1.15))), ((V)(tH_390))), Call(P_375, V.Undef, ((V)(S0_378)), ((V)(1.15)), ((V)(tH_390))), Call(P_375, V.Undef, ((V)(T0_389)), ((V)(1.15)), ((V)(tH_390)))))).S("\" fill=\"#c9b8f2\" stroke=\"#a89ad0\" stroke-width=\"1.5\"/><path d=\"").V(Call(pl_377, V.Undef, Arr(Call(P_375, V.Undef, ((V)(T0_389)), ((V)((-1.15))), ((V)((tH_390 - 8D)))), Call(P_375, V.Undef, ((V)(S0_378)), ((V)((-1.15))), ((V)((tH_390 - 8D)))), Call(P_375, V.Undef, ((V)(S0_378)), ((V)((-1.15))), ((V)(tH_390))), Call(P_375, V.Undef, ((V)(T0_389)), ((V)((-1.15))), ((V)(tH_390)))))).S("\" fill=\"#cfc6ec\"/>");
InvokeC(Arr(((V)(22D)), ((V)(42D))), "forEach", ref _mc442[14], Fn((V _arrowThis491, int _argc484, V h_490, V _a487, V _a488, V _a489, V[] _rest485) => {
b_388.S("<path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(T0_389)), ((V)((-1.15))), Add(((V)(tH_390)), h_490)))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(T0_389)), ((V)(1.15)), Add(((V)(tH_390)), h_490)))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(S0_378)), ((V)(1.15)), Add(((V)(tH_390)), h_490)))).S("\" stroke=\"#a89ad0\" stroke-width=\"6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(T0_389)), ((V)((-1.15))), Add(((V)(tH_390)), h_490)))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(T0_389)), ((V)(1.15)), Add(((V)(tH_390)), h_490)))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(S0_378)), ((V)(1.15)), Add(((V)(tH_390)), h_490)))).S("\" stroke=\"#ffffff\" stroke-width=\"3.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
return default;
}, 1, "", true));
fp_392 = Call(P_375, V.Undef, ((V)(T0_389)), ((V)((-1.15))), ((V)((tH_390 + 44D))));
b_388.S("<path d=\"M").V(Call(pt_376, V.Undef, fp_392)).S("V").N(H76((ToNum(GetI(fp_392, 1)) - 26D))).S("\" stroke=\"#a89ad0\" stroke-width=\"2.2\"/><path d=\"M").N(H76(ToNum(GetI(fp_392, 0)))).S(" ").N(H76((ToNum(GetI(fp_392, 1)) - 26D))).S("l18 5l-18 6Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.2\"/>");
pc_393 = CallT(P_375, V.Undef, ((V)(206D)), ((V)(0.15)), ((V)(0D)));
kp_394 = Call(Fn((V _arrowThis498, int _argc492, V _a494, V _a495, V _a496, V _a497, V[] _rest493) => {
MC[] _mc527 = _mc;
V cx_499 = default;
double cy_500 = 0;
double RXp_501 = 0;
double RYp_502 = 0;
double T_503 = 0;
V arcF_504 = default;
JsStrBuf k_505 = null;
cx_499 = pc_393.Get(0);
cy_500 = (ToNum(pc_393.Get(1)) - 4D);
RXp_501 = 86D;
RYp_502 = 25D;
T_503 = 9D;
arcF_504 = Fn((V _arrowThis515, int _argc506, V y_512, V rx_513, V ry_514, V _a511, V[] _rest507) => {
return ((V)(JsStrBuf.Begin().S("M").N(H76((ToNum(cx_499) - ToNum(rx_513)))).S(" ").N(H76(ToNum(y_512))).S("A").V(rx_513).S(" ").V(ry_514).S(" 0 0 0 ").N(H76(ToNum(Add(cx_499, rx_513)))).S(" ").N(H76(ToNum(y_512))).End()));
}, 3, "", true);
k_505 = new JsStrBuf(JsStrBuf.Begin().S("<ellipse cx=\"").N(H76(ToNum(Add(cx_499, ((V)(4D)))))).S("\" cy=\"").N(H76(((cy_500 + (3D * T_503)) + 8D))).S("\" rx=\"").N((RXp_501 + 12D)).S("\" ry=\"").N(H76((RYp_502 * 0.7))).S("\" fill=\"#2a4a20\" opacity=\"0.2\"/><ellipse cx=\"").N(H76(ToNum(cx_499))).S("\" cy=\"").N(H76(cy_500)).S("\" rx=\"").N(RXp_501).S("\" ry=\"").N(RYp_502).S("\" fill=\"#3f9af0\"/><ellipse cx=\"").N(H76(ToNum(cx_499))).S("\" cy=\"").N(H76((cy_500 + 1D))).S("\" rx=\"").N((RXp_501 - 12D)).S("\" ry=\"").N((RYp_502 - 5D)).S("\" fill=\"#1b5fae\"/><ellipse cx=\"").N(H76(ToNum(cx_499))).S("\" cy=\"").N(H76((cy_500 + 5D))).S("\" rx=\"").N((RXp_501 - 15D)).S("\" ry=\"").N((RYp_502 - 9D)).S("\" fill=\"url(#").V(u_363).S("wt)\"/>").End());
k_505.S("<path d=\"").V(Call(arcF_504, V.Undef, ((V)(cy_500)), ((V)(RXp_501)), ((V)(RYp_502)))).S("L").N(H76((ToNum(Add(cx_499, ((V)(RXp_501)))) - 12D))).S(" ").N(H76((cy_500 + 1D))).S("A").N((RXp_501 - 12D)).S(" ").N((RYp_502 - 5D)).S(" 0 0 1 ").N(H76(((ToNum(cx_499) - RXp_501) + 12D))).S(" ").N(H76((cy_500 + 1D))).S("Z\" fill=\"#3f9af0\"/>");
InvokeC(Arr(((V)("#2a86e6")), ((V)("#f6f9fc")), ((V)("#2a86e6"))), "forEach", ref _mc527[15], Fn((V _arrowThis524, int _argc516, V c_522, V j_523, V _a520, V _a521, V[] _rest517) => {
double yt_525 = 0;
double yb_526 = 0;
yt_525 = ((cy_500 + 2D) + (ToNum(j_523) * T_503));
yb_526 = (yt_525 + T_503);
k_505.S("<path d=\"").V(Call(arcF_504, V.Undef, ((V)(yt_525)), ((V)(RXp_501)), ((V)(RYp_502)))).S("L").N(H76(ToNum(Add(cx_499, ((V)(RXp_501)))))).S(" ").N(H76(yb_526)).S("A").N(RXp_501).S(" ").N(RYp_502).S(" 0 0 1 ").N(H76((ToNum(cx_499) - RXp_501))).S(" ").N(H76(yb_526)).S("Z\" fill=\"").V(c_522).S("\" stroke=\"").S((SEqN(j_523, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/><path d=\"").V(Call(arcF_504, V.Undef, ((V)((yt_525 + 3D))), ((V)((RXp_501 - 8D))), ((V)(RYp_502)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.8\" opacity=\"").N((SEqN(j_523, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-0.6))), ((V)((-0.15))), ((V)(0.35)), ((V)(0.75))), "forEach", ref _mc527[16], Fn((V _arrowThis536, int _argc528, V v_534, V i_535, V _a532, V _a533, V[] _rest529) => {
k_505.S("<g transform=\"translate(").N(H76(ToNum(Add(cx_499, ((V)(((ToNum(v_534) * RXp_501) * 0.92))))))).S(" ").N(H76((((cy_500 + 2D) + (T_503 * 1.5)) + (RYp_502 * System.Math.Sqrt((1D - ((ToNum(v_534) * ToNum(v_534)) * 0.85))))))).S(") scale(0.9)\">").S((NumTruthy((ToNum(i_535) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
return ((V)(JsStrBuf.Begin().S(k_505.Str).S("<g transform=\"translate(").N(H76((ToNum(cx_499) - 46D))).S(" ").N(H76((cy_500 + 4D))).S(") scale(0.75)\"><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/></g>").End()));
return default;
}, 0, "", true), V.Undef);
b_388.V(kp_394);
{
double s_537 = 0;
s_537 = (S0_378 + 25D);
while (true) {
if (!((s_537 < LE_380))) break;
b_388.V(Call(post_391, V.Undef, ((V)(s_537)), ((V)(1.05)), ((V)(0D)), ((V)((ToNum(Call(hr_383, V.Undef, ((V)(s_537)))) - 4D)))));
s_537 = (s_537 + 45D);
}
}
{
double j_539 = 0;
j_539 = 0D;
while (true) {
if (!((j_539 < (ToNum(GetLen(ss_386)) - 1D)))) break;
V a_541 = default;
V z_542 = default;
a_541 = GetIdx(ss_386, j_539);
z_542 = GetIdx(ss_386, (j_539 + 1D));
InvokeC(bands_385, "forEach", ref _mc442[17], Fn((V _arrowThis551, int _argc543, V col_549, V i_550, V _a547, V _a548, V[] _rest544) => {
double l0_552 = 0;
double l1_553 = 0;
l0_552 = ((-1D) + (ToNum(i_550) / 3D));
l1_553 = ((-1D) + (ToNum(Add(i_550, ((V)(1D)))) / 3D));
b_388.S("<path d=\"").V(Call(pl_377, V.Undef, Arr(Call(P_375, V.Undef, a_541, ((V)(l0_552)), Call(hr_383, V.Undef, a_541)), Call(P_375, V.Undef, z_542, ((V)(l0_552)), Call(hr_383, V.Undef, z_542)), Call(P_375, V.Undef, z_542, ((V)(l1_553)), Call(hr_383, V.Undef, z_542)), Call(P_375, V.Undef, a_541, ((V)(l1_553)), Call(hr_383, V.Undef, a_541))))).S("\" fill=\"").V(col_549).S("\" stroke=\"").V(col_549).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
j_539++;
}
}
{
double s_554 = 0;
s_554 = (S0_378 + 30D);
while (true) {
if (!((s_554 < RS_379))) break;
b_388.S("<path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(s_554)), ((V)((-1D))), ((V)(CH_382))))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(s_554)), ((V)(1D)), ((V)(CH_382))))).S("\" stroke=\"#ffffff\" stroke-width=\"2\" opacity=\"0.5\"/>");
s_554 = (s_554 + 50D);
}
}
InvokeC(Arr(Arr(((V)((-60D))), ((V)(0.5))), Arr(((V)(20D)), ((V)((-0.5))))), "forEach", ref _mc442[18], Fn((V _arrowThis567, int _argc556, V _a558, V _a559, V _a560, V _a561, V[] _rest557) => {
V s_564 = default;
V l_566 = default;
{ V _t562 = ListOf(_a558);
{ V _t563 = GetIdx(_t562, 0D);
s_564 = _t563; }
{ V _t565 = GetIdx(_t562, 1D);
l_566 = _t565; }
}
b_388.S("<path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_564, l_566, ((V)(CH_382))))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, Add(s_564, ((V)(60D))), l_566, ((V)(CH_382))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.55\"/>");
return default;
}, 1, "", true));
edge_395 = Fn((V _arrowThis577, int _argc568, V l_574, V h0_575, V h1_576, V _a573, V[] _rest569) => {
MC[] _mc586 = _mc;
return InvokeC(ss_386, "map", ref _mc586[19], FnTup((V _arrowThis585, int _argc578, V s_584, V _a581, V _a582, V _a583, V[] _rest579) => {
return CallT(P_375, V.Undef, s_584, l_574, Add(((V)((ToNum(Call(hr_383, V.Undef, s_584)) * ToNum(h0_575)))), h1_576));
}, 1, "", true));
}, 3, "", true);
rev_396 = Fn((V _arrowThis594, int _argc587, V a_593, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc595 = _mc;
return InvokeC(InvokeC(a_593, "slice", ref _mc595[20]), "reverse", ref _mc595[21]);
}, 1, "", true);
b_388.S("<path d=\"").V(Call(pl_377, V.Undef, InvokeC(Call(edge_395, V.Undef, ((V)(1D)), ((V)(1D)), ((V)(0D))), "concat", ref _mc442[22], Call(rev_396, V.Undef, Call(edge_395, V.Undef, ((V)(1D)), ((V)(1D)), ((V)(WH_384))))))).S("\" fill=\"#e6e0f6\"/><path d=\"").V(Call(pl_377, V.Undef, InvokeC(Call(edge_395, V.Undef, ((V)(1D)), ((V)(1D)), ((V)(WH_384))), "concat", ref _mc442[23], Call(rev_396, V.Undef, Call(edge_395, V.Undef, ((V)(1.1)), ((V)(1D)), ((V)(WH_384))))))).S("\" fill=\"#ffffff\" stroke=\"#cfc6ec\" stroke-width=\"1.2\"/>");
gp_397 = Call(P_375, V.Undef, ((V)(52D)), ((V)(0.02)), ((V)(CH_382)));
q_398 = FnTup((V _arrowThis604, int _argc596, V a_602, V w_603, V _a600, V _a601, V[] _rest597) => {
return new Tup(((V)(((ToNum(a_602) * FX_368) + (ToNum(w_603) * LX_370)))), ((V)(((ToNum(a_602) * FY_369) + (ToNum(w_603) * LY_371)))));
}, 2, "", true);
b_388.S("<g transform=\"translate(").V(Call(pt_376, V.Undef, gp_397)).S(")\"><path d=\"").V(Call(pl_377, V.Undef, Arr(Call(q_398, V.Undef, ((V)((-26D))), ((V)((-19D)))), Call(q_398, V.Undef, ((V)(26D)), ((V)((-19D)))), Call(q_398, V.Undef, ((V)(26D)), ((V)(19D))), Call(q_398, V.Undef, ((V)((-26D))), ((V)(19D)))))).S("\" fill=\"url(#").V(u_363).S("gd)\" stroke=\"#d79a22\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>");
InvokeC(Arr(((V)((-13D))), ((V)(2D)), ((V)(17D))), "forEach", ref _mc442[24], Fn((V _arrowThis612, int _argc605, V d_611, V _a608, V _a609, V _a610, V[] _rest606) => {
b_388.S("<path d=\"").V(Call(pl_377, V.Undef, Arr(Call(q_398, V.Undef, ((V)((ToNum(d_611) - 7D))), ((V)((-11D)))), Call(q_398, V.Undef, Add(d_611, ((V)(4D))), ((V)(0D))), Call(q_398, V.Undef, ((V)((ToNum(d_611) - 7D))), ((V)(11D))), Call(q_398, V.Undef, ((V)((ToNum(d_611) - 2D))), ((V)(11D))), Call(q_398, V.Undef, Add(d_611, ((V)(9D))), ((V)(0D))), Call(q_398, V.Undef, ((V)((ToNum(d_611) - 2D))), ((V)((-11D))))))).S("\" fill=\"#ff8a3d\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>");
return default;
}, 1, "", true));
b_388.S("</g>");
sp_399 = Call(P_375, V.Undef, ((V)((-40D))), ((V)((-0.5))), ((V)(CH_382)));
b_388.S("<ellipse cx=\"").N(H76(ToNum(GetI(sp_399, 0)))).S("\" cy=\"").N(H76(ToNum(GetI(sp_399, 1)))).S("\" rx=\"30\" ry=\"12\" transform=\"rotate(8 ").V(Call(pt_376, V.Undef, sp_399)).S(")\" fill=\"#9fe2ff\" stroke=\"#ffffff\" stroke-width=\"2.2\"/><path d=\"M").N(H76((ToNum(GetI(sp_399, 0)) - 16D))).S(" ").N(H76((ToNum(GetI(sp_399, 1)) - 2D))).S("l20 2\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
gn_400 = Call(P_375, V.Undef, ((V)((-58D))), ((V)(0.6)), ((V)(CH_382)));
b_388.S("<g transform=\"translate(").V(Call(pt_376, V.Undef, gn_400)).S(") rotate(-8) scale(0.85)\"><ellipse cy=\"2\" rx=\"15\" ry=\"5\" fill=\"#2d4a22\" opacity=\"0.22\"/><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/></g>");
rk_401 = Call(P_375, V.Undef, ((V)(70D)), ((V)((-0.55))), ((V)(CH_382)));
b_388.S("<g transform=\"translate(").V(Call(pt_376, V.Undef, rk_401)).S(") scale(0.7)\"><ellipse cy=\"3\" rx=\"26\" ry=\"8\" fill=\"#2d4a22\" opacity=\"0.22\"/><path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/></g>");
{
double s_613 = 0;
s_613 = (S0_378 + 25D);
while (true) {
if (!((s_613 < LE_380))) break;
b_388.V(Call(post_391, V.Undef, ((V)(s_613)), ((V)((-1.05))), ((V)(0D)), ((V)((ToNum(Call(hr_383, V.Undef, ((V)(s_613)))) - 4D)))));
s_613 = (s_613 + 45D);
}
}
b_388.S("<path d=\"").V(Call(pl_377, V.Undef, InvokeC(Call(edge_395, V.Undef, ((V)((-1.1))), ((V)(1D)), ((V)((-6D)))), "concat", ref _mc442[25], Call(rev_396, V.Undef, Call(edge_395, V.Undef, ((V)((-1.1))), ((V)(1D)), ((V)(WH_384))))))).S("\" fill=\"#cfc6ec\"/><path d=\"").V(Call(pl_377, V.Undef, InvokeC(Call(edge_395, V.Undef, ((V)((-1.1))), ((V)(1D)), ((V)(WH_384))), "concat", ref _mc442[26], Call(rev_396, V.Undef, Call(edge_395, V.Undef, ((V)((-1D))), ((V)(1D)), ((V)(WH_384))))))).S("\" fill=\"#ffffff\" stroke=\"#cfc6ec\" stroke-width=\"1.2\"/>");
b_388.V(Add(Call(post_391, V.Undef, ((V)(T0_389)), ((V)((-1.15))), ((V)(0D)), ((V)((tH_390 + 44D)))), Call(post_391, V.Undef, ((V)(S0_378)), ((V)((-1.15))), ((V)(0D)), ((V)((tH_390 + 44D))))));
InvokeC(Arr(((V)((T0_389 + 14D))), ((V)((T0_389 + 50D)))), "forEach", ref _mc442[27], Fn((V _arrowThis622, int _argc615, V s_621, V _a618, V _a619, V _a620, V[] _rest616) => {
b_388.S("<path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_621, ((V)((-1.8))), ((V)(0D))))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_621, ((V)((-1.15))), ((V)((tH_390 + 16D)))))).S("\" stroke=\"#a89ad0\" stroke-width=\"6.5\" stroke-linecap=\"round\"/><path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_621, ((V)((-1.8))), ((V)(0D))))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, s_621, ((V)((-1.15))), ((V)((tH_390 + 16D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
return default;
}, 1, "", true));
{
double k_623 = 0;
k_623 = 1D;
while (true) {
if (!((k_623 <= 4D))) break;
double h_625 = 0;
double l_626 = 0;
h_625 = ((k_623 * tH_390) / 5D);
l_626 = ((-1.8) + ((0.65 * h_625) / (tH_390 + 16D)));
b_388.S("<path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)((T0_389 + 14D))), ((V)(l_626)), ((V)(h_625))))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)((T0_389 + 50D))), ((V)(l_626)), ((V)(h_625))))).S("\" stroke=\"#ffffff\" stroke-width=\"3.4\" stroke-linecap=\"round\"/>");
k_623++;
}
}
b_388.S("<path d=\"").V(Call(pl_377, V.Undef, Arr(Call(P_375, V.Undef, ((V)(LE_380)), ((V)((-1.1))), ((V)((ToNum(Call(hr_383, V.Undef, ((V)(LE_380)))) - 6D)))), Call(P_375, V.Undef, ((V)(LE_380)), ((V)(1.1)), ((V)((ToNum(Call(hr_383, V.Undef, ((V)(LE_380)))) - 6D)))), Call(P_375, V.Undef, ((V)(LE_380)), ((V)(1.1)), Add(Call(hr_383, V.Undef, ((V)(LE_380))), ((V)(WH_384)))), Call(P_375, V.Undef, ((V)(LE_380)), ((V)((-1.1))), Add(Call(hr_383, V.Undef, ((V)(LE_380))), ((V)(WH_384))))))).S("\" fill=\"#cfc6ec\" stroke=\"#b6aadc\" stroke-width=\"1.5\"/><path d=\"M").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(LE_380)), ((V)((-1D))), Add(Call(hr_383, V.Undef, ((V)(LE_380))), ((V)(1D)))))).S("L").V(Call(pt_376, V.Undef, Call(P_375, V.Undef, ((V)(LE_380)), ((V)(1D)), Add(Call(hr_383, V.Undef, ((V)(LE_380))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
spl_402 = Arr(pc_393.Get(0), Add(pc_393.Get(1), ((V)(2D))));
b_388.S("<g transform=\"translate(").V(Call(pt_376, V.Undef, spl_402)).S(")\"><ellipse rx=\"50\" ry=\"15\" fill=\"#ffffff\" opacity=\"0.75\"/><ellipse rx=\"70\" ry=\"22\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3\" opacity=\"0.7\"/><path d=\"M-16 0C-20 -70 -8 -150 2 -164C12 -150 22 -70 16 0Z\" fill=\"#ffffff\" opacity=\"0.96\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-40D))), ((V)((-86D)))), Arr(((V)((-26D))), ((V)((-118D)))), Arr(((V)(28D)), ((V)((-108D)))), Arr(((V)(42D)), ((V)((-76D)))), Arr(((V)((-52D))), ((V)((-54D)))), Arr(((V)(54D)), ((V)((-48D))))), "map", ref _mc442[28], Fn((V _arrowThis638, int _argc627, V _a629, V _a630, V _a631, V _a632, V[] _rest628) => {
V x_635 = default;
V h_637 = default;
{ V _t633 = ListOf(_a629);
{ V _t634 = GetIdx(_t633, 0D);
x_635 = _t634; }
{ V _t636 = GetIdx(_t633, 1D);
h_637 = _t636; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(H76(((ToNum(x_635) * 0.4) - 5D))).S(" 0C").N(H76(((ToNum(x_635) * 0.4) - 6D))).S(" ").N(H76((ToNum(h_637) * 0.55))).S(" ").N(H76((ToNum(x_635) - 3D))).S(" ").N(H76((ToNum(h_637) * 0.95))).S(" ").N(H76(ToNum(x_635))).S(" ").N(H76(ToNum(h_637))).S("C").N(H76(ToNum(Add(x_635, ((V)(3D)))))).S(" ").N(H76((ToNum(h_637) * 0.95))).S(" ").N(H76(((ToNum(x_635) * 0.4) + 6D))).S(" ").N(H76((ToNum(h_637) * 0.55))).S(" ").N(H76(((ToNum(x_635) * 0.4) + 5D))).S(" 0Z\" fill=\"#e6f8ff\" stroke=\"#a8e0ff\" stroke-width=\"1.2\"/>").End()));
}, 1, "", true)), "join", ref _mc442[29], ((V)("")))).S("<path d=\"M-42 -2Q-52 -28 -62 -32Q-48 -24 -34 -4ZM42 -2Q54 -26 64 -30Q50 -22 34 -4Z\" fill=\"#e6f8ff\" stroke=\"#a8e0ff\" stroke-width=\"1.2\"/></g>");
InvokeC(Arr(Arr(((V)((ToNum(GetI(spl_402, 0)) - 48D))), ((V)((ToNum(GetI(spl_402, 1)) - 136D))), ((V)(5D))), Arr(Add(GetI(spl_402, 0), ((V)(38D))), ((V)((ToNum(GetI(spl_402, 1)) - 160D))), ((V)(6D))), Arr(Add(GetI(spl_402, 0), ((V)(58D))), ((V)((ToNum(GetI(spl_402, 1)) - 100D))), ((V)(4.5))), Arr(((V)((ToNum(GetI(spl_402, 0)) - 64D))), ((V)((ToNum(GetI(spl_402, 1)) - 90D))), ((V)(4D))), Arr(Add(GetI(spl_402, 0), ((V)(10D))), ((V)((ToNum(GetI(spl_402, 1)) - 196D))), ((V)(4D))), Arr(((V)((ToNum(GetI(spl_402, 0)) - 28D))), ((V)((ToNum(GetI(spl_402, 1)) - 182D))), ((V)(3.5)))), "forEach", ref _mc442[30], Fn((V _arrowThis652, int _argc639, V _a641, V _a642, V _a643, V _a644, V[] _rest640) => {
V x_647 = default;
V y_649 = default;
V r_651 = default;
{ V _t645 = ListOf(_a641);
{ V _t646 = GetIdx(_t645, 0D);
x_647 = _t646; }
{ V _t648 = GetIdx(_t645, 1D);
y_649 = _t648; }
{ V _t650 = GetIdx(_t645, 2D);
r_651 = _t650; }
}
b_388.S("<path transform=\"translate(").N(H76(ToNum(x_647))).S(" ").N(H76(ToNum(y_649))).S(") scale(").N((ToNum(r_651) / 6D)).S(")\" d=\"M0 -9Q6 -1 6 3A6 6 0 0 1 -6 3Q-6 -1 0 -9Z\" fill=\"#cdf4ff\" stroke=\"#4fb8e8\" stroke-width=\"1.4\"/>");
return default;
}, 1, "", true));
me_403 = CallT(P_375, V.Undef, ((V)((-6D))), ((V)((-0.02))), ((V)(CH_382)));
b_388.S("<ellipse cx=\"").N(H76(ToNum(Add(me_403.Get(0), ((V)(2D)))))).S("\" cy=\"").N(H76(ToNum(Add(me_403.Get(1), ((V)(2D)))))).S("\" rx=\"40\" ry=\"13\" fill=\"#2a3a20\" opacity=\"0.2\"/>").V(Call(speed_25, V.Undef, ((V)((ToNum(me_403.Get(0)) - 22D))), ((V)((ToNum(me_403.Get(1)) - 56D))), ((V)(A_366)), ((V)(4D)), ((V)(56D)), ((V)("#ffffff")), ((V)(0.9))));
InvokeC(Arr(Arr(((V)((-52D))), ((V)((-8D)))), Arr(((V)((-64D))), ((V)((-1D)))), Arr(((V)((-45D))), ((V)(4D))), Arr(((V)((-74D))), ((V)((-12D))))), "forEach", ref _mc442[31], Fn((V _arrowThis665, int _argc653, V _a655, V i_659, V _a657, V _a658, V[] _rest654) => {
V dx_662 = default;
V dy_664 = default;
{ V _t660 = ListOf(_a655);
{ V _t661 = GetIdx(_t660, 0D);
dx_662 = _t661; }
{ V _t663 = GetIdx(_t660, 1D);
dy_664 = _t663; }
}
b_388.S("<circle cx=\"").N(H76(ToNum(Add(me_403.Get(0), dx_662)))).S("\" cy=\"").N(H76(ToNum(Add(me_403.Get(1), dy_664)))).S("\" r=\"").N((3.6 - (ToNum(i_659) * 0.5))).S("\" fill=\"#dff4ff\" stroke=\"#8fd6ff\" stroke-width=\"1\"/>");
return default;
}, 2, "", true));
b_388.V(Call(stk_27, V.Undef, u_363, GetC(c_364, "src", ref _ic443[27]), me_403.Get(0), Add(me_403.Get(1), ((V)(5D))), ((V)(118D)), ((V)(0D)), (false ? V.True : V.False), Lit(ref _sh[11], _ln[11], ((V)(1D)), ((V)(155D)), ((V)(150D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)((-0.55)))), V.Null, V.Null, ((V)(58D))));
b_388.V(Call(badge_30, V.Undef, ((V)(76D)), ((V)(300D)), ((V)(23D)), ((V)("WHEE!")), ((V)((-10D))), ((V)("#ffd84a")), ((V)("#7a3a10")), ((V)(17D))));
b_388.V(Add(Add(Call(spark_23, V.Undef, ((V)(110D)), ((V)(120D)), ((V)(6D))), Call(spark_23, V.Undef, ((V)(390D)), ((V)(92D)), ((V)(6D)), ((V)("#fff6c8")))), Call(spark_23, V.Undef, ((V)(300D)), ((V)(300D)), ((V)(5D)))));
return Call(wrapL_32, V.Undef, u_363, defs_387, ((V)(JsStrBuf.Begin().S(b_388.Str).V(GetC(L_365, "body", ref _ic443[28])).End())));
return default;
}, 2, "slide", false);
corn_39 = Fn((V _self666, int _argc667, V u_673, V c_674, V _a671, V _a672, V[] _rest668) => {
MC[] _mc690 = _mc;
IC[] _ic680 = _ic;
V L_675 = default;
V defs_676 = default;
JsStrBuf b_677 = null;
V top_678 = default;
V bag_679 = default;
if (_self666.IsNullish) _self666 = GlobalV;
L_675 = Call(logo_26, V.Undef, u_673, Arr(((V)("CORNHOLE"))), ((V)(180D)), ((V)(78D)), Lit(ref _sh[12], _ln[12], ((V)(52D)), ((V)("#ffffff")), ((V)("#ffd36a")), ((V)("#ffffff")), ((V)("#1e3a8a")), ((V)("#0f2258")), ((V)((-4D)))));
defs_676 = Add(Add(Add(Add(GetC(L_675, "defs", ref _ic680[29]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_673).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#5aa8ff"))), Arr(((V)(0.65)), ((V)("#b6dcff"))), Arr(((V)(1D)), ((V)("#eef8ff")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_673).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#9fdc6e"))), Arr(((V)(1D)), ((V)("#5fb04a")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_673).S("bd").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#6aa4ff"))), Arr(((V)(1D)), ((V)("#3a72e0")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_673).S("bg").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#ff7a6a"))), Arr(((V)(1D)), ((V)("#d63a3a"))))));
b_677 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_673).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(206D)), ((V)(242D)), ((V)(22D)), ((V)("#ffffff")), ((V)(0.17)))).V(Call(cloud_24, V.Undef, ((V)(70D)), ((V)(150D)), ((V)(0.6)), ((V)(0.8)))).V(Call(cloud_24, V.Undef, ((V)(300D)), ((V)(176D)), ((V)(0.5)), ((V)(0.7)))).End());
b_677.V(Call(backdrop_33, V.Undef, ((V)(290D)), Arr(((V)("#4f9a3e")), ((V)("#62ad4c"))), ((V)(0.9)))).S("<path d=\"M-420 286H980V640H-420Z\" fill=\"url(#").V(u_673).S("gr)\"/>");
b_677.S("<path d=\"M326 140V300\" stroke=\"#e8e0d4\" stroke-width=\"5\" stroke-linecap=\"round\"/><circle cx=\"326\" cy=\"138\" r=\"5\" fill=\"#ffd84a\"/><path d=\"M326 146C304 140 292 154 272 150C286 160 290 170 276 182C296 180 308 168 326 176Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linejoin=\"round\"/>");
b_677.S("<path d=\"M262 160h-18M258 170h-12\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.8\"/>");
top_678 = Arr(Arr(((V)(118D)), ((V)(362D))), Arr(((V)(298D)), ((V)(362D))), Arr(((V)(262D)), ((V)(214D))), Arr(((V)(154D)), ((V)(214D))));
b_677.S("<ellipse cx=\"208\" cy=\"368\" rx=\"104\" ry=\"12\" fill=\"#2a4a20\" opacity=\"0.25\"/><path d=\"M160 214L156 252M256 214L260 252\" stroke=\"#a87444\" stroke-width=\"7\" stroke-linecap=\"round\"/>");
b_677.S("<path d=\"M118 362L298 362L298 372L118 372Z\" fill=\"#c98d54\"/><path d=\"M").V(InvokeC(InvokeC(top_678, "map", ref _mc690[33], Fn((V _arrowThis688, int _argc681, V p_687, V _a684, V _a685, V _a686, V[] _rest682) => {
MC[] _mc689 = _mc;
return InvokeC(p_687, "join", ref _mc689[32], ((V)(" ")));
}, 1, "", true)), "join", ref _mc690[34], ((V)("L")))).S("Z\" fill=\"url(#").V(u_673).S("bd)\" stroke=\"#2a56b8\" stroke-width=\"3\" stroke-linejoin=\"round\"/>");
b_677.S("<path d=\"M133 300L284 300L276 268L141 268Z\" fill=\"#ffffff\" opacity=\"0.9\"/><path d=\"M137 286L281 286\" stroke=\"#ff5e6c\" stroke-width=\"6\"/>");
b_677.S("<ellipse cx=\"208\" cy=\"238\" rx=\"22\" ry=\"8\" fill=\"#14224a\"/><ellipse cx=\"208\" cy=\"236\" rx=\"22\" ry=\"8\" fill=\"none\" stroke=\"#9fc4ff\" stroke-width=\"2\"/>");
bag_679 = Fn((V _arrowThis701, int _argc691, V x_697, V y_698, V k_699, V r_700, V[] _rest692) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_697).S(" ").V(y_698).S(") rotate(").V(r_700).S(") scale(").V(k_699).S(")\"><path d=\"M-17 -13Q0 -17 17 -13Q21 0 17 13Q0 17 -17 13Q-21 0 -17 -13Z\" fill=\"url(#").V(u_673).S("bg)\" stroke=\"#8a1c24\" stroke-width=\"2\"/><path d=\"M-13 -9Q0 -12 13 -9\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.6\" stroke-dasharray=\"2 3\" opacity=\"0.8\"/><ellipse cx=\"-5\" cy=\"-5\" rx=\"6\" ry=\"3\" fill=\"#ffffff\" opacity=\"0.35\"/></g>").End()));
}, 4, "", true);
b_677.V(Call(bag_679, V.Undef, ((V)(246D)), ((V)(252D)), ((V)(0.8)), ((V)(18D))));
b_677.S("<path d=\"M112 232Q142 70 200 220\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.95\"/>").V(Call(speed_25, V.Undef, ((V)(176D)), ((V)(150D)), ((V)(0.95)), ((V)(3D)), ((V)(46D)), ((V)("#ffffff")), ((V)(0.8)))).V(Call(bag_679, V.Undef, ((V)(184D)), ((V)(168D)), ((V)(1.15)), ((V)(34D))));
b_677.V(Call(badge_30, V.Undef, ((V)(276D)), ((V)(112D)), ((V)(30D)), ((V)("+3")), ((V)(10D)), ((V)("#ffd84a")), ((V)("#7a3a10")), ((V)(26D))));
b_677.V(Add(Add(Call(spark_23, V.Undef, ((V)(226D)), ((V)(214D)), ((V)(7D))), Call(spark_23, V.Undef, ((V)(140D)), ((V)(120D)), ((V)(6D)))), Call(spark_23, V.Undef, ((V)(196D)), ((V)(270D)), ((V)(5D)), ((V)("#ffffff")), ((V)(0.9)))));
b_677.S("<ellipse cx=\"76\" cy=\"346\" rx=\"58\" ry=\"11\" fill=\"#2a4a20\" opacity=\"0.25\"/>").V(Call(stk_27, V.Undef, u_673, GetC(c_674, "src", ref _ic680[30]), ((V)(76D)), ((V)(350D)), ((V)(150D)), ((V)((-6D))), (false ? V.True : V.False), Lit(ref _sh[13], _ln[13], ((V)((-2D))), ((V)((-6D))), ((V)(100D)), ((V)(0.8)), ((V)(2D)), ((V)((-0.03))), ((V)(0.3)), ((V)(0.8)), ((V)((-0.2))))));
return Call(wrap_31, V.Undef, u_673, defs_676, ((V)(JsStrBuf.Begin().S(b_677.Str).V(GetC(L_675, "body", ref _ic680[31])).End())));
return default;
}, 2, "corn", false);
pong_40 = Fn((V _self702, int _argc703, V u_709, V c_710, V _a707, V _a708, V[] _rest704) => {
MC[] _mc736 = _mc;
IC[] _ic715 = _ic;
V L_711 = default;
V defs_712 = default;
V paddle_713 = default;
JsStrBuf b_714 = null;
if (_self702.IsNullish) _self702 = GlobalV;
L_711 = Call(logo_26, V.Undef, u_709, Arr(((V)("PING-PONG"))), ((V)(180D)), ((V)(74D)), Lit(ref _sh[14], _ln[14], ((V)(50D)), ((V)("#ffffff")), ((V)("#9ff0c8")), ((V)("#ffffff")), ((V)("#0e4a3a")), ((V)("#062a20")), ((V)((-4D)))));
defs_712 = Add(Add(Add(Add(Add(GetC(L_711, "defs", ref _ic715[32]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_709).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#1f8a62"))), Arr(((V)(0.55)), ((V)("#5fcf9a"))), Arr(((V)(1D)), ((V)("#d6f6e6")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_709).S("tb").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#3a74e0"))), Arr(((V)(1D)), ((V)("#2a5ccc")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_709).S("pd").End())), ((V)("40%")), ((V)("35%")), ((V)("70%")), Arr(Arr(((V)(0D)), ((V)("#ff8a7a"))), Arr(((V)(1D)), ((V)("#d0303a")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_709).S("pb").End())), ((V)("40%")), ((V)("35%")), ((V)("70%")), Arr(Arr(((V)(0D)), ((V)("#7fb0ff"))), Arr(((V)(1D)), ((V)("#2a5ccc")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_709).S("ball").End())), ((V)("35%")), ((V)("30%")), ((V)("70%")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(1D)), ((V)("#e8dcc8"))))));
paddle_713 = Fn((V _arrowThis725, int _argc716, V fill_722, V rot_723, V k_724, V _a721, V[] _rest717) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"rotate(").V(rot_723).S(") scale(").V(k_724).S(")\"><rect x=\"-7\" y=\"-6\" width=\"14\" height=\"40\" rx=\"6\" fill=\"#c98d54\" stroke=\"#4a3a2e\" stroke-width=\"3\"/><rect x=\"-7\" y=\"6\" width=\"14\" height=\"5\" fill=\"#8a5a34\" opacity=\"0.5\"/><ellipse cy=\"-38\" rx=\"30\" ry=\"33\" fill=\"url(#").V(u_709).V(fill_722).S(")\" stroke=\"#4a3a2e\" stroke-width=\"3.5\"/><ellipse cx=\"-9\" cy=\"-50\" rx=\"10\" ry=\"6\" fill=\"#ffffff\" opacity=\"0.3\" transform=\"rotate(-20 -9 -50)\"/></g>").End()));
}, 3, "", true);
b_714 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_709).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(180D)), ((V)(212D)), ((V)(24D)), ((V)("#ffffff")), ((V)(0.12)))).End());
b_714.V(Call(backdrop_33, V.Undef, ((V)(226D)), Arr(((V)("#2f8a5a")), ((V)("#3fa06a"))), ((V)(0.7)))).S("<path d=\"M-420 222H980V640H-420Z\" fill=\"#e8dcc8\"/>");
{
double i_726 = 0;
i_726 = (-7D);
while (true) {
if (!((i_726 <= 7D))) break;
b_714.S("<path d=\"M").N((180D + (i_726 * 20D))).S(" 222L").N((180D + (i_726 * 90D))).S(" 640\" stroke=\"#d4c6ae\" stroke-width=\"2\"/>");
i_726++;
}
}
InvokeC(Arr(((V)(236D)), ((V)(258D)), ((V)(290D)), ((V)(336D)), ((V)(404D))), "forEach", ref _mc736[35], Fn((V _arrowThis735, int _argc728, V y_734, V _a731, V _a732, V _a733, V[] _rest729) => {
b_714.S("<path d=\"M-10 ").V(y_734).S("H370\" stroke=\"#d4c6ae\" stroke-width=\"2\"/>");
return default;
}, 1, "", true));
b_714.S("<ellipse cx=\"196\" cy=\"236\" rx=\"34\" ry=\"7\" fill=\"#3a2a2a\" opacity=\"0.2\"/>").V(Call(stk_27, V.Undef, u_709, ((V)("")), ((V)(196D)), ((V)(240D)), ((V)(104D)), ((V)((-3D))), (false ? V.True : V.False), Lit(ref _sh[15], _ln[15], ((V)(70D)), ((V)((-4D))), ((V)(1D)), ((V)(0.04)), ((V)(0.3)), ((V)(0.3)), ((V)(0.4))), Lit(ref _sh[16], _ln[16], ((V)("pawR")), Call(paddle_713, V.Undef, ((V)("pb")), ((V)(30D)), ((V)(0.36)))), ((V)("opp"))));
b_714.S("<path d=\"M60 360L64 410M300 360L296 410M104 232L106 262M256 232L254 262\" stroke=\"#3a3a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/>");
b_714.S("<path d=\"M24 352L336 352L336 364L24 364Z\" fill=\"#1e3e8a\"/><path d=\"M24 352L336 352L268 226L92 226Z\" fill=\"url(#").V(u_709).S("tb)\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/><path d=\"M180 352L180 226\" stroke=\"#ffffff\" stroke-width=\"2.5\"/>");
b_714.S("<path d=\"M62 280H298\" stroke=\"#1a2a5a\" stroke-width=\"3\" opacity=\"0.35\"/><path d=\"M58 258L302 258L302 282L58 282Z\" fill=\"#ffffff\" opacity=\"0.3\"/><g stroke=\"#ffffff\" stroke-width=\"1\" opacity=\"0.7\">");
{
double x_737 = 0;
x_737 = 64D;
while (true) {
if (!((x_737 < 302D))) break;
b_714.S("<path d=\"M").N(x_737).S(" 258V282\"/>");
x_737 = (x_737 + 8D);
}
}
b_714.S("</g><path d=\"M54 258H306\" stroke=\"#ffffff\" stroke-width=\"4\"/><path d=\"M56 256V286M304 256V286\" stroke=\"#2a2a3a\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
b_714.S("<path d=\"M206 214Q194 250 176 318L168 300Q156 262 150 236\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-dasharray=\"1 10\" stroke-linecap=\"round\" opacity=\"0.95\"/><ellipse cx=\"174\" cy=\"318\" rx=\"11\" ry=\"3.5\" fill=\"#ffffff\" opacity=\"0.6\"/>");
b_714.V(Call(speed_25, V.Undef, ((V)(150D)), ((V)(232D)), ((V)(1.85)), ((V)(3D)), ((V)(30D)), ((V)("#ffffff")), ((V)(0.8)))).S("<circle cx=\"150\" cy=\"228\" r=\"10\" fill=\"url(#").V(u_709).S("ball)\" stroke=\"#c8b898\" stroke-width=\"1\"/>");
b_714.S("<ellipse cx=\"236\" cy=\"452\" rx=\"74\" ry=\"14\" fill=\"#3a2a2a\" opacity=\"0.2\"/>").V(Call(stk_27, V.Undef, u_709, GetC(c_710, "src", ref _ic715[33]), ((V)(236D)), ((V)(456D)), ((V)(200D)), ((V)(3D)), (false ? V.True : V.False), Lit(ref _sh[17], _ln[17], ((V)(120D)), ((V)((-8D))), ((V)(2D)), ((V)((-0.04))), ((V)((-3D)))), Lit(ref _sh[18], _ln[18], ((V)("pawR")), Call(paddle_713, V.Undef, ((V)("pd")), ((V)((-26D))), ((V)(0.8)))), V.Null, ((V)(180D))));
b_714.V(Call(badge_30, V.Undef, ((V)(70D)), ((V)(168D)), ((V)(28D)), ((V)("RALLY!")), ((V)((-8D))), ((V)("#ffd84a")), ((V)("#7a3a10")), ((V)(17D))));
b_714.V(Add(Add(Call(spark_23, V.Undef, ((V)(300D)), ((V)(182D)), ((V)(7D))), Call(spark_23, V.Undef, ((V)(46D)), ((V)(236D)), ((V)(5D)))), Call(spark_23, V.Undef, ((V)(118D)), ((V)(200D)), ((V)(5D)))));
return Call(wrap_31, V.Undef, u_709, defs_712, ((V)(JsStrBuf.Begin().S(b_714.Str).V(GetC(L_711, "body", ref _ic715[34])).End())));
return default;
}, 2, "pong", false);
YG_16 = GetC(GV("window", ref _ic739[35]), "YardGames", ref _ic739[36]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic739[37]))))) {
return Call(GV("setTimeout", ref _ic739[38]), V.Undef, go_8, ((V)(30D)));
}
TAU_17 = (System.Math.PI * 2D);
f_18 = Fn((V _arrowThis746, int _argc740, V v_77, V _a743, V _a744, V _a745, V[] _rest741) => {
return ((V)((Round((ToNum(v_77) * 10D)) / 10D)));
}, 1, "", true);
esc_19 = Fn((V _arrowThis754, int _argc747, V s_753, V _a750, V _a751, V _a752, V[] _rest748) => {
MC[] _mc763 = _mc;
return InvokeC(((V)(ToStrS((s_753.IsNullish ? ((V)("")) : s_753)))), "replace", ref _mc763[36], NewRegExp(RX0, "[&<>\"]", "g"), Fn((V _arrowThis762, int _argc755, V c_761, V _a758, V _a759, V _a760, V[] _rest756) => {
return GetK(Lit(ref _sh[19], _ln[19], ((V)("&amp;")), ((V)("&lt;")), ((V)("&gt;")), ((V)("&quot;"))), c_761);
}, 1, "", true));
}, 1, "", true);
lg_20 = Fn((V _arrowThis774, int _argc764, V id_770, V x2_771, V y2_772, V stops_773, V[] _rest765) => {
MC[] _mc789 = _mc;
return ((V)(JsStrBuf.Begin().S("<linearGradient id=\"").V(id_770).S("\" x1=\"0\" y1=\"0\" x2=\"").V(x2_771).S("\" y2=\"").V(y2_772).S("\">").V(InvokeC(InvokeC(stops_773, "map", ref _mc789[37], Fn((V _arrowThis788, int _argc775, V _a777, V _a778, V _a779, V _a780, V[] _rest776) => {
V o_783 = default;
V c_785 = default;
V a_787 = default;
{ V _t781 = ListOf(_a777);
{ V _t782 = GetIdx(_t781, 0D);
o_783 = _t782; }
{ V _t784 = GetIdx(_t781, 1D);
c_785 = _t784; }
{ V _t786 = GetIdx(_t781, 2D);
a_787 = _t786; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_783).S("\" stop-color=\"").V(c_785).S("\"").S((!a_787.IsNullish ? JsStrBuf.Begin().S(" stop-opacity=\"").V(a_787).S("\"").End() : "")).S("/>").End()));
}, 1, "", true)), "join", ref _mc789[38], ((V)("")))).S("</linearGradient>").End()));
}, 4, "", true);
rg_21 = Fn((V _arrowThis801, int _argc790, V id_796, V cx_797, V cy_798, V r_799, V[] _rest791) => {
MC[] _mc816 = _mc;
V stops_800 = default;
stops_800 = (_argc790 > 4 ? _rest791[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_796).S("\" cx=\"").V(cx_797).S("\" cy=\"").V(cy_798).S("\" r=\"").V(r_799).S("\">").V(InvokeC(InvokeC(stops_800, "map", ref _mc816[39], Fn((V _arrowThis815, int _argc802, V _a804, V _a805, V _a806, V _a807, V[] _rest803) => {
V o_810 = default;
V c_812 = default;
V a_814 = default;
{ V _t808 = ListOf(_a804);
{ V _t809 = GetIdx(_t808, 0D);
o_810 = _t809; }
{ V _t811 = GetIdx(_t808, 1D);
c_812 = _t811; }
{ V _t813 = GetIdx(_t808, 2D);
a_814 = _t813; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_810).S("\" stop-color=\"").V(c_812).S("\"").S((!a_814.IsNullish ? JsStrBuf.Begin().S(" stop-opacity=\"").V(a_814).S("\"").End() : "")).S("/>").End()));
}, 1, "", true)), "join", ref _mc816[40], ((V)("")))).S("</radialGradient>").End()));
}, 5, "", true);
rays_22 = Fn((V _arrowThis829, int _argc817, V cx_823, V cy_824, V n_825, V col_826, V[] _rest818) => {
JsStrBuf d_830 = null;
V op_827 = default;
V a0_828 = default;
op_827 = (_argc817 > 4 ? _rest818[0] : V.Undef);
a0_828 = (_argc817 > 5 ? _rest818[1] : V.Undef);
d_830 = JsStrBuf.Local("");
{
double i_831 = 0;
i_831 = 0D;
while (true) {
if (!(Lt(((V)(i_831)), n_825))) break;
V a_833 = default;
V b_834 = default;
a_833 = Add((a0_828 is var _t835 && Truthy(_t835) ? _t835 : ((V)(0D))), ((V)(((i_831 / ToNum(n_825)) * TAU_17))));
b_834 = Add(a_833, ((V)(((TAU_17 / ToNum(n_825)) / 2D))));
d_830.S("M").V(cx_823).S(" ").V(cy_824).S("L").N(H76(ToNum(Add(cx_823, ((V)((FdLibm.Cos(ToNum(a_833)) * 1100D))))))).S(" ").N(H76(ToNum(Add(cy_824, ((V)((FdLibm.Sin(ToNum(a_833)) * 1100D))))))).S("L").N(H76(ToNum(Add(cx_823, ((V)((FdLibm.Cos(ToNum(b_834)) * 1100D))))))).S(" ").N(H76(ToNum(Add(cy_824, ((V)((FdLibm.Sin(ToNum(b_834)) * 1100D))))))).S("Z");
i_831++;
}
}
return ((V)(JsStrBuf.Begin().S("<path d=\"").S(d_830.Str).S("\" fill=\"").V(col_826).S("\" opacity=\"").V(op_827).S("\"/>").End()));
return default;
}, 6, "", true);
spark_23 = Fn((V _arrowThis847, int _argc836, V x_842, V y_843, V r_844, V col_845, V[] _rest837) => {
V op_846 = default;
op_846 = (_argc836 > 4 ? _rest837[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path transform=\"translate(").N(H76(ToNum(x_842))).S(" ").N(H76(ToNum(y_843))).S(") scale(").V(r_844).S(")\" d=\"M0 -1C0.13 -0.3 0.3 -0.13 1 0C0.3 0.13 0.13 0.3 0 1C-0.13 0.3 -0.3 0.13 -1 0C-0.3 -0.13 -0.13 -0.3 0 -1Z\" fill=\"").V((col_845 is var _t848 && Truthy(_t848) ? _t848 : ((V)("#ffffff")))).S("\"").S((!op_846.IsNullish ? JsStrBuf.Begin().S(" opacity=\"").V(op_846).S("\"").End() : "")).S("/>").End()));
}, 5, "", true);
cloud_24 = Fn((V _arrowThis859, int _argc849, V x_855, V y_856, V k_857, V op_858, V[] _rest850) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_855).S(" ").V(y_856).S(") scale(").V(k_857).S(")\" fill=\"#ffffff\" opacity=\"").V((op_858 is var _t860 && Truthy(_t860) ? _t860 : ((V)(0.95)))).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 4, "", true);
speed_25 = Fn((V _arrowThis874, int _argc861, V x_867, V y_868, V ang_869, V n_870, V[] _rest862) => {
JsStrBuf s_875 = null;
double ca_876 = 0;
double sa_877 = 0;
V len_871 = default;
V col_872 = default;
V op_873 = default;
len_871 = (_argc861 > 4 ? _rest862[0] : V.Undef);
col_872 = (_argc861 > 5 ? _rest862[1] : V.Undef);
op_873 = (_argc861 > 6 ? _rest862[2] : V.Undef);
s_875 = JsStrBuf.Local("");
ca_876 = FdLibm.Cos(ToNum(ang_869));
sa_877 = FdLibm.Sin(ToNum(ang_869));
{
double i_878 = 0;
i_878 = 0D;
while (true) {
if (!(Lt(((V)(i_878)), n_870))) break;
double o_880 = 0;
double l_881 = 0;
double bx_882 = 0;
double by_883 = 0;
o_880 = ((i_878 - ((ToNum(n_870) - 1D) / 2D)) * 11D);
l_881 = (ToNum(len_871) * (0.6 + ((0.4 * ((i_878 * 37D) % 10D)) / 10D)));
bx_882 = ((ToNum(x_867) - (sa_877 * o_880)) - (ca_876 * (14D + ((i_878 % 2D) * 8D))));
by_883 = (ToNum(Add(y_868, ((V)((ca_876 * o_880))))) - (sa_877 * (14D + ((i_878 % 2D) * 8D))));
s_875.S("<path d=\"M").N(H76(bx_882)).S(" ").N(H76(by_883)).S("L").N(H76((bx_882 - (ca_876 * l_881)))).S(" ").N(H76((by_883 - (sa_877 * l_881)))).S("\" stroke=\"").V((col_872 is var _t884 && Truthy(_t884) ? _t884 : ((V)("#ffffff")))).S("\" stroke-width=\"").N((NumTruthy((i_878 % 2D)) ? 3D : 4.5)).S("\" stroke-linecap=\"round\" opacity=\"").V((op_873 is var _t885 && Truthy(_t885) ? _t885 : ((V)(0.8)))).S("\"/>");
i_878++;
}
}
return ((V)(s_875.Str));
return default;
}, 7, "", true);
stk_27 = Fn((V _arrowThis903, int _argc886, V u_892, V src_893, V x_894, V y_895, V[] _rest887) => {
MC[] _mc906 = _mc;
IC[] _ic905 = _ic;
V w_896 = default;
V rot_897 = default;
V flip_898 = default;
V pose_899 = default;
V prop_900 = default;
V who_901 = default;
V yaw_902 = default;
w_896 = (_argc886 > 4 ? _rest887[0] : V.Undef);
rot_897 = (_argc886 > 5 ? _rest887[1] : V.Undef);
flip_898 = (_argc886 > 6 ? _rest887[2] : V.Undef);
pose_899 = (_argc886 > 7 ? _rest887[3] : V.Undef);
prop_900 = (_argc886 > 8 ? _rest887[4] : V.Undef);
who_901 = (_argc886 > 9 ? _rest887[5] : V.Undef);
yaw_902 = (_argc886 > 10 ? _rest887[6] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H76(ToNum(x_894))).S(" ").N(H76(ToNum(y_895))).S(") rotate(").V((rot_897 is var _t904 && Truthy(_t904) ? _t904 : ((V)(0D)))).S(")").S((Truthy(flip_898) ? " scale(-1 1)" : "")).S("\"><g class=\"ygp-cr\" style=\"opacity:0;transition:opacity .25s ease\" data-w=\"").V(w_896).S("\" data-src=\"").V(Call(esc_19, V.Undef, src_893)).S("\"").S((Truthy(pose_899) ? JsStrBuf.Begin().S(" data-pose=\"").V(Call(esc_19, V.Undef, InvokeC(GV("JSON", ref _ic905[39]), "stringify", ref _mc906[41], pose_899))).S("\"").End() : "")).S((Truthy(who_901) ? JsStrBuf.Begin().S(" data-who=\"").V(who_901).S("\"").End() : "")).S((Truthy(yaw_902) ? JsStrBuf.Begin().S(" data-yaw=\"").V(yaw_902).S("\"").End() : "")).S("></g>").S((Truthy(prop_900) ? JsStrBuf.Begin().S("<g class=\"ygp-prop\" data-at=\"").V(GetC(prop_900, "at", ref _ic905[40])).S("\" style=\"opacity:0;transition:opacity .25s ease\">").V(GetC(prop_900, "svg", ref _ic905[41])).S("</g>").End() : "")).S("</g>").End()));
}, 11, "", true);
POOL_28 = Arr(((V)("biscuit")), ((V)("pip")), ((V)("mallow")), ((V)("nimbo")), ((V)("ribbit")), ((V)("bao")), ((V)("mittens")), ((V)("sealy")), ((V)("frybo")), ((V)("poppy")));
SetC(YG_16, "posterRig", Fn((V _self907, int _argc908, V el_914, V key0_915, V o_916, V _a913, V[] _rest909) => {
MC[] _mc944 = _mc;
IC[] _ic921 = _ic;
V R_917 = default;
V SQ_918 = default;
V pool_919 = default;
V opp_920 = default;
if (_self907.IsNullish) _self907 = GlobalV;
R_917 = GetC(GV("window", ref _ic921[42]), "RiveRig", ref _ic921[43]);
o_916 = (o_916 is var _t922 && Truthy(_t922) ? _t922 : NewObj(0).V);
SQ_918 = GetC(GV("window", ref _ic921[44]), "SquishSquad", ref _ic921[45]);
pool_919 = (Truthy((SQ_918 is var _t945 && !Truthy(_t945) ? _t945 : GetC(SQ_918, "ROSTER", ref _ic921[50]))) ? InvokeC(InvokeC(GetC(SQ_918, "ROSTER", ref _ic921[49]), "filter", ref _mc944[43], Fn((V _arrowThis939, int _argc932, V c_938, V _a935, V _a936, V _a937, V[] _rest933) => {
MC[] _mc942 = _mc;
IC[] _ic940 = _ic;
return (c_938 is var _t943 && !Truthy(_t943) ? _t943 : InvokeC((GetC(YG_16, "SETS", ref _ic940[48]) is var _t941 && Truthy(_t941) ? _t941 : Arr(((V)("snack")), ((V)("fruit")), ((V)("pet")))), "includes", ref _mc942[42], GetC(c_938, "set", ref _ic940[47])));
}, 1, "", true)), "map", ref _mc944[44], Fn((V _arrowThis930, int _argc923, V c_929, V _a926, V _a927, V _a928, V[] _rest924) => {
IC[] _ic931 = _ic;
return GetC(c_929, "key", ref _ic931[46]);
}, 1, "", true)) : POOL_28);
opp_920 = (GetC(o_916, "opp", ref _ic921[51]) is var _t964 && Truthy(_t964) ? _t964 : Call(Fn((V _arrowThis961, int _argc954, V L_960, V _a957, V _a958, V _a959, V[] _rest955) => {
MC[] _mc963 = _mc;
IC[] _ic962 = _ic;
return GetIdx(L_960, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic962[52]), "random", ref _mc963[46])) * ToNum(GetLen(L_960)))));
}, 1, "", true), V.Undef, InvokeC(pool_919, "filter", ref _mc944[45], Fn((V _arrowThis953, int _argc946, V k_952, V _a949, V _a950, V _a951, V[] _rest947) => {
return (!SEq(k_952, key0_915) ? V.True : V.False);
}, 1, "", true))));
InvokeC(InvokeC(el_914, "querySelectorAll", ref _mc944[72], ((V)(".ygp-cr"))), "forEach", ref _mc944[73], Fn((V _arrowThis972, int _argc965, V g_971, V _a968, V _a969, V _a970, V[] _rest966) => {
MC[] _mc996 = _mc;
IC[] _ic986 = _ic;
double w_973 = 0;
V key_974 = default;
V flatSrc_975 = default;
V flat_976 = default;
V host_977 = default;
V C_978 = default;
V I_979 = default;
V svg_980 = default;
V prop_981 = default;
V hold_982 = default;
V t0_983 = default;
V end_984 = default;
V wait_985 = default;
w_973 = ToNum(GetC(GetC(g_971, "dataset", ref _ic986[53]), "w", ref _ic986[54]));
key_974 = (SEqS(GetC(GetC(g_971, "dataset", ref _ic986[55]), "who", ref _ic986[56]), "opp") ? opp_920 : key0_915);
flatSrc_975 = (SEqS(GetC(GetC(g_971, "dataset", ref _ic986[59]), "who", ref _ic986[60]), "opp") ? ((V)("")) : GetC(GetC(g_971, "dataset", ref _ic986[57]), "src", ref _ic986[58]));
flat_976 = Fn((V _arrowThis993, int _argc987, V _a989, V _a990, V _a991, V _a992, V[] _rest988) => {
MC[] _mc994 = _mc;
IC[] _ic995 = _ic;
if (!(Truthy(flatSrc_975))) {
return default;
}
if (!(Truthy(InvokeC(g_971, "querySelector", ref _mc994[47], ((V)("image")))))) {
InvokeC(g_971, "insertAdjacentHTML", ref _mc994[48], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<image href=\"").V(Call(esc_19, V.Undef, flatSrc_975)).S("\" x=\"").N(H76(((-w_973) / 2D))).S("\" y=\"").N(H76(((-w_973) * 0.95))).S("\" width=\"").N(w_973).S("\" height=\"").N(w_973).S("\" preserveAspectRatio=\"xMidYMax meet\"/>").End())));
}
SetC(GetC(g_971, "style", ref _ic995[61]), "opacity", ((V)(1D)), ref _ic995[62]);
return default;
}, 0, "", true);
if (((!(Truthy(R_917)) || !(Truthy(GetC(R_917, "mount", ref _ic986[63])))) || !(Truthy(key_974)))) {
return Call(flat_976, V.Undef);
}
host_977 = InvokeC(GV("document", ref _ic986[64]), "createElement", ref _mc996[49], ((V)("div")));
SetC(GetC(host_977, "style", ref _ic986[65]), "cssText", ((V)(JsStrBuf.Begin().S("position:fixed;left:-5000px;top:0;width:").N(w_973).S("px;height:").N(w_973).S("px;pointer-events:none;").End())), ref _ic986[66]);
InvokeC(GetC(GV("document", ref _ic986[67]), "body", ref _ic986[68]), "appendChild", ref _mc996[50], host_977);
C_978 = V.Null;
try {
C_978 = InvokeC(R_917, "mount", ref _mc996[51], host_977, key_974, Lit(ref _sh[20], _ln[20], (false ? V.True : V.False), ((V)(3D))));
} catch (System.Exception _ex997) {
V e_998 = default;
e_998 = Caught(_ex997);
InvokeC(host_977, "remove", ref _mc996[52]);
return Call(flat_976, V.Undef);
}
I_979 = (C_978 is var _t999 && !Truthy(_t999) ? _t999 : GetC(C_978, "_I", ref _ic986[69]));
svg_980 = InvokeC(host_977, "querySelector", ref _mc996[53], ((V)("svg")));
if ((!(Truthy(I_979)) || !(Truthy(svg_980)))) {
try {
if (Truthy(C_978)) {
InvokeC(C_978, "destroy", ref _mc996[54]);
}
} catch (System.Exception _ex1000) {
V e_1001 = default;
e_1001 = Caught(_ex1000);

}
InvokeC(host_977, "remove", ref _mc996[55]);
return Call(flat_976, V.Undef);
}
SetC(I_979, "fidgets", (false ? V.True : V.False), ref _ic986[70]);
SetC(I_979, "ptr", V.Null, ref _ic986[71]);
SetC(I_979, "blinkAt", ((V)(1000000000000000D)), ref _ic986[72]);
SetC(I_979, "glAt", ((V)(1000000000000000D)), ref _ic986[73]);
SetC(I_979, "blinkT", ((V)((-1000000000D))), ref _ic986[74]);
if (Truthy(GetC(GetC(g_971, "dataset", ref _ic986[75]), "pose", ref _ic986[76]))) {
try {
SetC(I_979, "ext", InvokeC(GV("JSON", ref _ic986[79]), "parse", ref _mc996[56], GetC(GetC(g_971, "dataset", ref _ic986[77]), "pose", ref _ic986[78])), ref _ic986[80]);
} catch (System.Exception _ex1002) {
V e_1003 = default;
e_1003 = Caught(_ex1002);

}
}
if (Truthy(GetC(GetC(g_971, "dataset", ref _ic986[81]), "yaw", ref _ic986[82]))) {
SetC(I_979, "spinOff", ((V)(ToNum(GetC(GetC(g_971, "dataset", ref _ic986[83]), "yaw", ref _ic986[84])))), ref _ic986[85]);
}
if (Truthy(GetC(I_979, "shadow", ref _ic986[86]))) {
SetC(GetC(GetC(I_979, "shadow", ref _ic986[87]), "style", ref _ic986[88]), "display", ((V)("none")), ref _ic986[89]);
}
InvokeC(svg_980, "setAttribute", ref _mc996[57], ((V)("style")), ((V)("overflow:visible")));
InvokeC(svg_980, "setAttribute", ref _mc996[58], ((V)("x")), ((V)(H76(((-w_973) / 2D)))));
InvokeC(svg_980, "setAttribute", ref _mc996[59], ((V)("y")), ((V)(H76(((-w_973) * 0.93)))));
InvokeC(svg_980, "setAttribute", ref _mc996[60], ((V)("width")), ((V)(w_973)));
InvokeC(svg_980, "setAttribute", ref _mc996[61], ((V)("height")), ((V)(w_973)));
InvokeC(g_971, "appendChild", ref _mc996[62], svg_980);
prop_981 = (GetC(g_971, "parentNode", ref _ic986[90]) is var _t1015 && !Truthy(_t1015) ? _t1015 : InvokeC(new ArrBuilder().Spread(GetC(GetC(g_971, "parentNode", ref _ic986[93]), "children", ref _ic986[94])).V, "find", ref _mc996[64], Fn((V _arrowThis1011, int _argc1004, V e_1010, V _a1007, V _a1008, V _a1009, V[] _rest1005) => {
MC[] _mc1013 = _mc;
IC[] _ic1012 = _ic;
return (GetC(e_1010, "classList", ref _ic1012[91]) is var _t1014 && !Truthy(_t1014) ? _t1014 : InvokeC(GetC(e_1010, "classList", ref _ic1012[92]), "contains", ref _mc1013[63], ((V)("ygp-prop"))));
}, 1, "", true)));
hold_982 = Fn((V _arrowThis1022, int _argc1016, V _a1018, V _a1019, V _a1020, V _a1021, V[] _rest1017) => {
MC[] _mc1026 = _mc;
IC[] _ic1024 = _ic;
V p_1023 = default;
if (!(Truthy(prop_981))) {
return default;
}
p_1023 = (GetC(I_979, "W", ref _ic1024[95]) is var _t1025 && !Truthy(_t1025) ? _t1025 : GetK(GetC(I_979, "W", ref _ic1024[96]), GetC(GetC(prop_981, "dataset", ref _ic1024[97]), "at", ref _ic1024[98])));
if (Truthy(p_1023)) {
InvokeC(prop_981, "setAttribute", ref _mc1026[65], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H76((((-w_973) / 2D) + ((ToNum(GetI(p_1023, 0)) * w_973) / 100D)))).S(" ").N(H76((((-w_973) * 0.93) + ((ToNum(GetI(p_1023, 1)) * w_973) / 100D)))).S(")").End())));
}
SetC(GetC(prop_981, "style", ref _ic1024[99]), "opacity", ((V)(1D)), ref _ic1024[100]);
return default;
}, 0, "", true);
t0_983 = InvokeC(GV("performance", ref _ic986[101]), "now", ref _mc996[66]);
end_984 = Fn((V _arrowThis1034, int _argc1027, V still_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
MC[] _mc1035 = _mc;
if (Truthy(still_1033)) {
Call(hold_982, V.Undef);
} else {
if (Truthy(prop_981)) {
InvokeC(prop_981, "remove", ref _mc1035[67]);
}
}
try {
InvokeC(C_978, "destroy", ref _mc1035[68]);
} catch (System.Exception _ex1036) {
V e_1037 = default;
e_1037 = Caught(_ex1036);

}
InvokeC(host_977, "remove", ref _mc1035[69]);
if (!(Truthy(still_1033))) {
InvokeC(svg_980, "remove", ref _mc1035[70]);
Call(flat_976, V.Undef);
}
return default;
}, 1, "", true);
wait_985 = Fn((V _arrowThis1044, int _argc1038, V _a1040, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
MC[] _mc1047 = _mc;
IC[] _ic1046 = _ic;
double t_1045 = 0;
t_1045 = (ToNum(InvokeC(GV("performance", ref _ic1046[102]), "now", ref _mc1047[71])) - ToNum(t0_983));
if (!(Truthy(GetC(g_971, "isConnected", ref _ic1046[103])))) {
return Call(end_984, V.Undef, (true ? V.True : V.False));
}
if (Truthy((GetC(I_979, "generic", ref _ic1046[104]) is var _t1048 && !Truthy(_t1048) ? _t1048 : (!(Truthy(GetC(I_979, "ready", ref _ic1046[105]))) ? V.True : V.False)))) {
if ((t_1045 > 8000D)) {
return Call(end_984, V.Undef, (false ? V.True : V.False));
}
return Call(GV("requestAnimationFrame", ref _ic1046[106]), V.Undef, wait_985);
}
if (Truthy(GetC(I_979, "err", ref _ic1046[107]))) {
return Call(end_984, V.Undef, (false ? V.True : V.False));
}
SetC(I_979, "blinkAt", ((V)(1000000000000000D)), ref _ic1046[108]);
SetC(I_979, "blinkT", ((V)((-1000000000D))), ref _ic1046[109]);
if ((t_1045 > 250D)) {
SetC(GetC(g_971, "style", ref _ic1046[110]), "opacity", ((V)(1D)), ref _ic1046[111]);
Call(hold_982, V.Undef);
}
if ((t_1045 < 900D)) {
return Call(GV("requestAnimationFrame", ref _ic1046[112]), V.Undef, wait_985);
}
Call(end_984, V.Undef, (true ? V.True : V.False));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic986[113]), V.Undef, wait_985);
return default;
}, 1, "", true));
return default;
}, 3, "", false), ref _ic739[114]);
STK_29 = Fn((V _arrowThis1056, int _argc1049, V u_1055, V _a1052, V _a1053, V _a1054, V[] _rest1050) => {
return ((V)(JsStrBuf.Begin().S("<filter id=\"").V(u_1055).S("stk\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"145%\" color-interpolation-filters=\"sRGB\"><feMorphology in=\"SourceAlpha\" operator=\"dilate\" radius=\"3.4\" result=\"d\"/><feFlood flood-color=\"#ffffff\"/><feComposite in2=\"d\" operator=\"in\" result=\"w\"/>").S("<feGaussianBlur in=\"d\" stdDeviation=\"4\"/><feOffset dy=\"6\" result=\"b\"/><feFlood flood-color=\"#2a1048\" flood-opacity=\"0.32\"/><feComposite in2=\"b\" operator=\"in\" result=\"sh\"/><feMerge><feMergeNode in=\"sh\"/><feMergeNode in=\"w\"/><feMergeNode in=\"SourceGraphic\"/></feMerge></filter>").S("<filter id=\"").V(u_1055).S("soft\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"5\"/></filter>").End()));
}, 1, "", true);
wrap_31 = Fn((V _arrowThis1066, int _argc1057, V u_1063, V defs_1064, V body_1065, V _a1062, V[] _rest1058) => {
return ((V)(JsStrBuf.Begin().S("<svg viewBox=\"-40 16 780 360\" preserveAspectRatio=\"xMidYMid slice\" aria-hidden=\"true\"><defs>").V(Call(STK_29, V.Undef, u_1063)).V(Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_1063).S("vig").End())), ((V)("40%")), ((V)("45%")), ((V)("80%")), Arr(Arr(((V)(0.6)), ((V)("#000000")), ((V)(0D))), Arr(((V)(1D)), ((V)("#1a0830")), ((V)(0.26)))))).V(defs_1064).S("</defs>").V(body_1065).S("<rect x=\"-40\" y=\"16\" width=\"780\" height=\"360\" fill=\"url(#").V(u_1063).S("vig)\" pointer-events=\"none\"/></svg>").End()));
}, 3, "", true);
wrapL_32 = Fn((V _arrowThis1076, int _argc1067, V u_1073, V defs_1074, V body_1075, V _a1072, V[] _rest1068) => {
return ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 780 360\" preserveAspectRatio=\"xMidYMid slice\" aria-hidden=\"true\"><defs>").V(Call(STK_29, V.Undef, u_1073)).V(Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_1073).S("vig").End())), ((V)("40%")), ((V)("45%")), ((V)("80%")), Arr(Arr(((V)(0.6)), ((V)("#000000")), ((V)(0D))), Arr(((V)(1D)), ((V)("#1a0830")), ((V)(0.26)))))).V(defs_1074).S("</defs>").V(body_1075).S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_1073).S("vig)\" pointer-events=\"none\"/></svg>").End()));
}, 3, "", true);
SetC(YG_16, "POSTER", Object_assign((GetC(YG_16, "POSTER", ref _ic739[115]) is var _t1077 && Truthy(_t1077) ? _t1077 : NewObj(0).V), Lit(ref _sh[21], _ln[21], hoop_34, soccer_35, hop_36, tramp_37, slide_38, corn_39, pong_40)), ref _ic739[116]);
SetC(YG_16, "POSTER_KIT", Lit(ref _sh[22], _ln[22], ((V)(TAU_17)), f_18, esc_19, lg_20, rg_21, rays_22, spark_23, cloud_24, speed_25, logo_26, stk_27, wrapL_32, badge_30, backdrop_33), ref _ic739[117]);
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
