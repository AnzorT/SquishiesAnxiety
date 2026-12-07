// yg-intros.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_intros_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("[&<>\"]", "g");
        // f (yg-intros.js:27), called directly
        static double H74(double v_75) { return (Round((v_75 * 10D)) / 10D); }
        static readonly IC[] _ic = new IC[163];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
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
V id_53 = default;
V lh_54 = default;
JsStrBuf s_55 = null;
V o_52 = default;
if (_self41.IsNullish) _self41 = GlobalV;
o_52 = (_argc42 > 4 ? _rest43[0] : V.Undef);
id_53 = ((V)(JsStrBuf.Begin().V(u_48).S("lg").End()));
lh_54 = (GetC(o_52, "lh", ref _ic[0]) is var _t56 && Truthy(_t56) ? _t56 : ((V)(54D)));
s_55 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_50).S(" ").V(y_51).S(") rotate(").V((GetC(o_52, "rot", ref _ic[1]) is var _t57 && Truthy(_t57) ? _t57 : ((V)(0D)))).S(")\" font-family=\"Fredoka, Nunito, system-ui, sans-serif\" font-weight=\"700\" text-anchor=\"middle\" stroke-linejoin=\"round\" letter-spacing=\"").V((GetC(o_52, "ls", ref _ic[2]) is var _t58 && Truthy(_t58) ? _t58 : ((V)(0.5)))).S("\">").End());
InvokeC(lines_49, "forEach", ref _ic[11], Fn((V _arrowThis67, int _argc59, V t_65, V i_66, V _a63, V _a64, V[] _rest60) => {
V z_68 = default;
V yy_69 = default;
z_68 = ((GetK((GetC(o_52, "sizes", ref _ic[3]) is var _t70 && Truthy(_t70) ? _t70 : Arr()), i_66) is var _t71 && Truthy(_t71) ? _t71 : GetC(o_52, "size", ref _ic[4])) is var _t72 && Truthy(_t72) ? _t72 : ((V)(50D)));
yy_69 = (!GetK((GetC(o_52, "ys", ref _ic[6]) is var _t73 && Truthy(_t73) ? _t73 : Arr()), i_66).IsNullish ? GetK(GetC(o_52, "ys", ref _ic[5]), i_66) : ((V)((ToNum(i_66) * ToNum(lh_54)))));
s_55.S("<text y=\"").N(H74(ToNum(Add(yy_69, ((V)((ToNum(z_68) * 0.1))))))).S("\" font-size=\"").V(z_68).S("\" fill=\"").V(GetC(o_52, "shade", ref _ic[7])).S("\" stroke=\"").V(GetC(o_52, "shade", ref _ic[8])).S("\" stroke-width=\"").N(H74((ToNum(z_68) * 0.32))).S("\">").V(Call(esc_19, V.Undef, t_65)).S("</text>").S("<text y=\"").N(H74(ToNum(yy_69))).S("\" font-size=\"").V(z_68).S("\" fill=\"").V(GetC(o_52, "ink", ref _ic[9])).S("\" stroke=\"").V(GetC(o_52, "ink", ref _ic[10])).S("\" stroke-width=\"").N(H74((ToNum(z_68) * 0.2))).S("\">").V(Call(esc_19, V.Undef, t_65)).S("</text>").S("<text y=\"").N(H74(ToNum(yy_69))).S("\" font-size=\"").V(z_68).S("\" fill=\"url(#").V(id_53).S(")\">").V(Call(esc_19, V.Undef, t_65)).S("</text>");
return default;
}, 2, "", true));
return NewObj(2).Put("defs", Call(lg_20, V.Undef, id_53, ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), (GetC(o_52, "hi", ref _ic[12]) is var _t76 && Truthy(_t76) ? _t76 : ((V)("#ffffff")))), Arr(((V)(0.42)), GetC(o_52, "top", ref _ic[13])), Arr(((V)(1D)), GetC(o_52, "bot", ref _ic[14]))))).Put("body", ((V)(string.Concat(s_55.Str, "</g>")))).V;
return default;
}, 5, "logo", false);
badge_30 = Fn((V _self77, int _argc78, V x_84, V y_85, V r_86, V word_87, V[] _rest79) => {
JsStrBuf d_92 = null;
V rot_88 = default;
V fill_89 = default;
V ink_90 = default;
V size_91 = default;
if (_self77.IsNullish) _self77 = GlobalV;
rot_88 = (_argc78 > 4 ? _rest79[0] : V.Undef);
fill_89 = (_argc78 > 5 ? _rest79[1] : V.Undef);
ink_90 = (_argc78 > 6 ? _rest79[2] : V.Undef);
size_91 = (_argc78 > 7 ? _rest79[3] : V.Undef);
d_92 = JsStrBuf.Local("");
{
double i_93 = 0;
i_93 = 0D;
while (true) {
if (!((i_93 < 24D))) break;
double a_95 = 0;
V rr_96 = default;
a_95 = ((i_93 / 24D) * TAU_17);
rr_96 = (NumTruthy((i_93 % 2D)) ? ((V)((ToNum(r_86) * 0.8))) : r_86);
d_92.S((NumTruthy(i_93) ? "L" : "M")).N(H74(ToNum(Add(x_84, ((V)(((FdLibm.Cos(a_95) * ToNum(rr_96)) * 1.25))))))).S(" ").N(H74(ToNum(Add(y_85, ((V)(((FdLibm.Sin(a_95) * ToNum(rr_96)) * 0.82)))))));
i_93++;
}
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"rotate(").V(rot_88).S(" ").V(x_84).S(" ").V(y_85).S(")\"><path d=\"").S(d_92.Str).S("Z\" fill=\"").V(ink_90).S("\" transform=\"translate(0 4)\"/><path d=\"").S(d_92.Str).S("Z\" fill=\"").V(fill_89).S("\" stroke=\"").V(ink_90).S("\" stroke-width=\"3.5\" stroke-linejoin=\"round\"/>").S("<text x=\"").V(x_84).S("\" y=\"").N(H74(ToNum(Add(y_85, ((V)((ToNum(size_91) * 0.36))))))).S("\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"").V(size_91).S("\" text-anchor=\"middle\" fill=\"#ffffff\" stroke=\"").V(ink_90).S("\" stroke-width=\"").N(H74((ToNum(size_91) * 0.2))).S("\" stroke-linejoin=\"round\" paint-order=\"stroke fill\">").V(word_87).S("</text></g>").End()));
return default;
}, 8, "badge", false);
backdrop_33 = Fn((V _self97, int _argc98, V y_104, V tint_105, V op_106, V _a103, V[] _rest99) => {
JsStrBuf s_107 = null;
if (_self97.IsNullish) _self97 = GlobalV;
s_107 = new JsStrBuf(JsStrBuf.Begin().S("<g opacity=\"").V((op_106 is var _t108 && Truthy(_t108) ? _t108 : ((V)(1D)))).S("\">").End());
InvokeC(Arr(Arr(((V)((-130D))), ((V)(0.85))), Arr(((V)((-60D))), ((V)(1D))), Arr(((V)(24D)), ((V)(1.1))), Arr(((V)(92D)), ((V)(0.8))), Arr(((V)(276D)), ((V)(0.9))), Arr(((V)(340D)), ((V)(1.2))), Arr(((V)(430D)), ((V)(1D))), Arr(((V)(500D)), ((V)(0.8))), Arr(((V)(600D)), ((V)(1.1))), Arr(((V)(690D)), ((V)(0.9)))), "forEach", ref _ic[15], Fn((V _arrowThis120, int _argc109, V _a111, V _a112, V _a113, V _a114, V[] _rest110) => {
V x_117 = default;
V k_119 = default;
{ V _t115 = ListOf(_a111);
{ V _t116 = GetIdx(_t115, 0D);
x_117 = _t116; }
{ V _t118 = GetIdx(_t115, 1D);
k_119 = _t118; }
}
s_107.S("<g transform=\"translate(").V(x_117).S(" ").V(y_104).S(") scale(").V(k_119).S(")\"><rect x=\"-4\" y=\"-30\" width=\"8\" height=\"32\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-14\" cy=\"-40\" r=\"18\" fill=\"").V(GetIdx(tint_105, 0D)).S("\"/><circle cx=\"13\" cy=\"-42\" r=\"20\" fill=\"").V(GetIdx(tint_105, 0D)).S("\"/><circle cx=\"0\" cy=\"-58\" r=\"22\" fill=\"").V(GetIdx(tint_105, 1D)).S("\"/></g>");
return default;
}, 1, "", true));
s_107.S("<rect x=\"-420\" y=\"").N((ToNum(y_104) - 22D)).S("\" width=\"1400\" height=\"5\" fill=\"#fff8ee\"/><rect x=\"-420\" y=\"").N((ToNum(y_104) - 10D)).S("\" width=\"1400\" height=\"5\" fill=\"#fff8ee\"/>");
{
double x_121 = 0;
x_121 = (-414D);
while (true) {
if (!((x_121 < 980D))) break;
s_107.S("<path d=\"M").N(x_121).S(" ").V(Add(y_104, ((V)(2D)))).S("V").N((ToNum(y_104) - 26D)).S("L").N((x_121 + 5D)).S(" ").N((ToNum(y_104) - 31D)).S("L").N((x_121 + 10D)).S(" ").N((ToNum(y_104) - 26D)).S("V").V(Add(y_104, ((V)(2D)))).S("Z\" fill=\"#fffaf2\" stroke=\"#e8d8c2\" stroke-width=\"1\"/>");
x_121 = (x_121 + 16D);
}
}
return ((V)(string.Concat(s_107.Str, "</g>")));
return default;
}, 3, "backdrop", false);
hoop_34 = Fn((V _self123, int _argc124, V u_130, V c_131, V _a128, V _a129, V[] _rest125) => {
V L_132 = default;
V defs_133 = default;
JsStrBuf b_134 = null;
JsStrBuf net_135 = null;
if (_self123.IsNullish) _self123 = GlobalV;
L_132 = Call(logo_26, V.Undef, u_130, Arr(((V)("HOOP SHOT"))), ((V)(180D)), ((V)(84D)), NewObj(7).Put("size", ((V)(52D))).Put("top", ((V)("#ffd25a"))).Put("bot", ((V)("#ff7a2a"))).Put("hi", ((V)("#fff6c8"))).Put("ink", ((V)("#5a1e3c"))).Put("shade", ((V)("#34102a"))).Put("rot", ((V)((-4D)))).V);
defs_133 = Add(Add(Add(Add(Add(Add(GetC(L_132, "defs", ref _ic[16]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_130).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#ff7a6a"))), Arr(((V)(0.45)), ((V)("#ffad6a"))), Arr(((V)(1D)), ((V)("#ffe2a2")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_130).S("gd").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#efe6d8"))), Arr(((V)(1D)), ((V)("#c9bfae")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_130).S("bl").End())), ((V)("35%")), ((V)("30%")), ((V)("75%")), Arr(Arr(((V)(0D)), ((V)("#ffbb80"))), Arr(((V)(0.55)), ((V)("#f27a2c"))), Arr(((V)(1D)), ((V)("#a8400f")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_130).S("sun").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#fff6d0")), ((V)(0.95))), Arr(((V)(0.5)), ((V)("#ffe08a")), ((V)(0.45))), Arr(((V)(1D)), ((V)("#ffd070")), ((V)(0D)))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_130).S("bd").End())), ((V)(1D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(1D)), ((V)("#e6eefc")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_130).S("pl").End())), ((V)(1D)), ((V)(0D)), Arr(Arr(((V)(0D)), ((V)("#2c2c36"))), Arr(((V)(0.45)), ((V)("#5a5a6a"))), Arr(((V)(1D)), ((V)("#2c2c36"))))));
b_134 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_130).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(262D)), ((V)(222D)), ((V)(20D)), ((V)("#fff4cf")), ((V)(0.2)), ((V)(0.1)))).S("<circle cx=\"262\" cy=\"222\" r=\"150\" fill=\"url(#").V(u_130).S("sun)\"/>").End());
b_134.V(Add(Call(cloud_24, V.Undef, ((V)(52D)), ((V)(150D)), ((V)(0.7)), ((V)(0.55))), Call(cloud_24, V.Undef, ((V)(320D)), ((V)(120D)), ((V)(0.5)), ((V)(0.45)))));
b_134.S("<path d=\"M-10 330V292L30 270L70 292V300L120 300V280L150 262L180 280V330Z\" fill=\"#d97a6a\" opacity=\"0.45\"/>").V(Call(backdrop_33, V.Undef, ((V)(338D)), Arr(((V)("#c9845e")), ((V)("#d99468"))), ((V)(0.55))));
b_134.S("<path d=\"M-420 336H980V640H-420Z\" fill=\"url(#").V(u_130).S("gd)\"/><path d=\"M-420 336H980\" stroke=\"#d8cdbc\" stroke-width=\"3\"/>");
b_134.S("<path d=\"M188 336L246 336L330 640L104 640Z\" fill=\"#ffffff\" opacity=\"0.18\"/><path d=\"M188 336L104 640M246 336L330 640\" stroke=\"#ffffff\" stroke-width=\"5\" opacity=\"0.85\"/><path d=\"M150 470Q217 436 284 470\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" opacity=\"0.85\"/>");
b_134.S("<ellipse cx=\"322\" cy=\"346\" rx=\"34\" ry=\"7\" fill=\"#3a2a55\" opacity=\"0.25\"/><rect x=\"314\" y=\"150\" width=\"17\" height=\"198\" rx=\"5\" fill=\"url(#").V(u_130).S("pl)\"/><path d=\"M322 176L304 190\" stroke=\"#3a3a46\" stroke-width=\"9\" stroke-linecap=\"round\"/>");
b_134.S("<g transform=\"rotate(-3 258 160)\"><rect x=\"186\" y=\"104\" width=\"148\" height=\"104\" rx=\"9\" fill=\"#2a2a36\" transform=\"translate(4 5)\" opacity=\"0.35\"/><rect x=\"186\" y=\"104\" width=\"148\" height=\"104\" rx=\"9\" fill=\"url(#").V(u_130).S("bd)\" stroke=\"#e8483c\" stroke-width=\"6\"/>").S("<path d=\"M196 116L240 116L210 196L196 196Z\" fill=\"#ffffff\" opacity=\"0.8\"/><rect x=\"232\" y=\"146\" width=\"54\" height=\"42\" fill=\"none\" stroke=\"#e8483c\" stroke-width=\"5\"/></g>");
b_134.S("<rect x=\"250\" y=\"203\" width=\"16\" height=\"9\" rx=\"2.5\" fill=\"#b8481a\"/><path d=\"M216 214A44 12 0 0 1 304 214\" fill=\"none\" stroke=\"#b8481a\" stroke-width=\"7\" stroke-linecap=\"round\"/>");
b_134.S("<path d=\"M132 226Q188 40 248 178\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.95\"/>");
b_134.V(Add(Add(Call(spark_23, V.Undef, ((V)(178D)), ((V)(118D)), ((V)(9D))), Call(spark_23, V.Undef, ((V)(212D)), ((V)(138D)), ((V)(5D)))), Call(spark_23, V.Undef, ((V)(146D)), ((V)(160D)), ((V)(6D)))));
b_134.S("<g transform=\"translate(260 202)\"><circle r=\"26\" fill=\"url(#").V(u_130).S("bl)\"/><path d=\"M-26 0H26M0 -26V26M-18 -18Q0 0 -18 18M18 -18Q0 0 18 18\" stroke=\"#6e2c0c\" stroke-width=\"2.4\" fill=\"none\" opacity=\"0.9\"/><ellipse cx=\"-9\" cy=\"-11\" rx=\"9\" ry=\"5.5\" fill=\"#ffffff\" opacity=\"0.35\" transform=\"rotate(-30 -9 -11)\"/></g>");
net_135 = JsStrBuf.Local("");
{
double i_136 = 0;
i_136 = 0D;
while (true) {
if (!((i_136 <= 10D))) break;
double a_138 = 0;
double x0_139 = 0;
double y0_140 = 0;
double x1_141 = 0;
double y1_142 = 0;
a_138 = ((System.Math.PI * i_136) / 10D);
x0_139 = (260D - (FdLibm.Cos(a_138) * 44D));
y0_140 = (214D + (FdLibm.Sin(a_138) * 12D));
x1_141 = (260D - (FdLibm.Cos(a_138) * 26D));
y1_142 = (262D + (FdLibm.Sin(a_138) * 6D));
net_135.S("M").N(H74(x0_139)).S(" ").N(H74(y0_140)).S("L").N(H74(x1_141)).S(" ").N(H74(y1_142));
i_136++;
}
}
{
double k_143 = 0;
k_143 = 1D;
while (true) {
if (!((k_143 <= 3D))) break;
double rr_145 = 0;
double yy_146 = 0;
rr_145 = (44D - (k_143 * 6D));
yy_146 = (214D + (k_143 * 16D));
net_135.S("M").N(H74((260D - rr_145))).S(" ").N(yy_146).S("Q260 ").N(H74((yy_146 + 13D))).S(" ").N(H74((260D + rr_145))).S(" ").N(yy_146);
k_143++;
}
}
b_134.S("<path d=\"").S(net_135.Str).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.95\"/>");
b_134.S("<path d=\"M216 214A44 12 0 0 0 304 214\" fill=\"none\" stroke=\"#f27a2c\" stroke-width=\"8\" stroke-linecap=\"round\"/><path d=\"M222 217A40 9 0 0 0 298 217\" fill=\"none\" stroke=\"#ffc28a\" stroke-width=\"2\" opacity=\"0.8\"/>");
b_134.V(Call(badge_30, V.Undef, ((V)(66D)), ((V)(168D)), ((V)(32D)), ((V)("SWISH!")), ((V)((-10D))), ((V)("#46c0ff")), ((V)("#1e3a7a")), ((V)(19D))));
b_134.S("<ellipse cx=\"94\" cy=\"334\" rx=\"64\" ry=\"12\" fill=\"#3a2a55\" opacity=\"0.22\"/>").V(Call(stk_27, V.Undef, u_130, GetC(c_131, "src", ref _ic[17]), ((V)(94D)), ((V)(338D)), ((V)(160D)), ((V)((-4D))), (false ? V.True : V.False), NewObj(10).Put("armL", ((V)(125D))).Put("armR", ((V)(150D))).Put("lift", ((V)(8D))).Put("footL", ((V)(1.4))).Put("footR", ((V)(1.4))).Put("sq", ((V)((-0.08)))).Put("ly", ((V)((-0.7)))).Put("lx", ((V)(0.5))).Put("open", ((V)(0.5))).Put("smile", ((V)(0.3))).V));
b_134.V(Add(Add(Call(spark_23, V.Undef, ((V)(308D)), ((V)(240D)), ((V)(8D)), ((V)("#fff6c8"))), Call(spark_23, V.Undef, ((V)(326D)), ((V)(212D)), ((V)(5D)), ((V)("#ffffff")))), Call(spark_23, V.Undef, ((V)(204D)), ((V)(252D)), ((V)(6D)), ((V)("#fff6c8")))));
return Call(wrap_31, V.Undef, u_130, defs_133, ((V)(JsStrBuf.Begin().S(b_134.Str).V(GetC(L_132, "body", ref _ic[18])).End())));
return default;
}, 2, "hoop", false);
soccer_35 = Fn((V _self147, int _argc148, V u_154, V c_155, V _a152, V _a153, V[] _rest149) => {
V L_156 = default;
V defs_157 = default;
double GX0_158 = 0;
double GX1_159 = 0;
double GY0_160 = 0;
double GY1_161 = 0;
double BX_162 = 0;
double BY_163 = 0;
JsStrBuf b_164 = null;
double KX_165 = 0;
double KY_166 = 0;
double KW_167 = 0;
double KR_168 = 0;
double hx_169 = 0;
double hy_170 = 0;
V pent_171 = default;
double MX_172 = 0;
double MY_173 = 0;
if (_self147.IsNullish) _self147 = GlobalV;
L_156 = Call(logo_26, V.Undef, u_154, Arr(((V)("PENALTY KICK"))), ((V)(214D)), ((V)(54D)), NewObj(7).Put("size", ((V)(44D))).Put("top", ((V)("#ffffff"))).Put("bot", ((V)("#9fe0ff"))).Put("hi", ((V)("#ffffff"))).Put("ink", ((V)("#123a7a"))).Put("shade", ((V)("#0a2050"))).Put("rot", ((V)((-3D)))).V);
defs_157 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(GetC(L_156, "defs", ref _ic[19]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_154).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#3aaaf6"))), Arr(((V)(0.6)), ((V)("#9fdcff"))), Arr(((V)(1D)), ((V)("#e6f8ff")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_154).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#8fd86a"))), Arr(((V)(1D)), ((V)("#4e9e3c")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_154).S("bl").End())), ((V)("36%")), ((V)("30%")), ((V)("72%")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.65)), ((V)("#eef0f6"))), Arr(((V)(1D)), ((V)("#a9aec0")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_154).S("im").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.45)), ((V)("#fff3a0"))), Arr(((V)(1D)), ((V)("#ffd84a")), ((V)(0D))))))).S("<clipPath id=\"").V(u_154).S("bc\"><circle r=\"20\"/></clipPath>").End()));
GX0_158 = 174D;
GX1_159 = 424D;
GY0_160 = 104D;
GY1_161 = 276D;
BX_162 = 202D;
BY_163 = 134D;
b_164 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_154).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(BX_162)), ((V)(BY_163)), ((V)(26D)), ((V)("#ffffff")), ((V)(0.15)))).V(Call(cloud_24, V.Undef, ((V)(86D)), ((V)(120D)), ((V)(0.55)), ((V)(0.7)))).V(Call(cloud_24, V.Undef, ((V)(520D)), ((V)(66D)), ((V)(0.5)), ((V)(0.65)))).V(Call(cloud_24, V.Undef, ((V)(660D)), ((V)(120D)), ((V)(0.4)), ((V)(0.6)))).End());
b_164.V(Call(backdrop_33, V.Undef, ((V)(196D)), Arr(((V)("#4f9a3e")), ((V)("#62ad4c"))), ((V)(0.9))));
b_164.S("<path d=\"M-20 190H800V380H-20Z\" fill=\"url(#").V(u_154).S("gr)\"/>");
{
double i_174 = 0;
i_174 = (-6D);
while (true) {
if (!((i_174 < 12D))) break;
double x0_176 = 0;
x0_176 = (310D + (i_174 * 60D));
b_164.S("<path d=\"M").N(H74((310D + ((x0_176 - 310D) * 0.4)))).S(" 190L").N(H74((310D + (((x0_176 + 30D) - 310D) * 0.4)))).S(" 190L").N(H74((310D + (((x0_176 + 30D) - 310D) * 2.4)))).S(" 380L").N(H74((310D + ((x0_176 - 310D) * 2.4)))).S(" 380Z\" fill=\"#ffffff\" opacity=\"0.07\"/>");
i_174++;
}
}
b_164.S("<g fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3.2\" opacity=\"0.8\" stroke-linejoin=\"round\"><path d=\"M60 ").N(GY1_161).S("H560\"/><path d=\"M150 ").N(GY1_161).S("L118 300H500L470 ").N(GY1_161).S("\"/><path d=\"M40 ").N(GY1_161).S("L-20 340\"/></g><ellipse cx=\"300\" cy=\"328\" rx=\"7\" ry=\"2.6\" fill=\"#ffffff\" opacity=\"0.9\"/>");
b_164.S("<path d=\"M").N(GX0_158).S(" ").N(GY1_161).S("L").N((GX0_158 + 22D)).S(" ").N((GY1_161 - 16D)).S("H").N((GX1_159 + 22D)).S("L").N(GX1_159).S(" ").N(GY1_161).S("Z\" fill=\"#2a4a20\" opacity=\"0.18\"/>");
b_164.S("<path d=\"M").N((GX0_158 + 22D)).S(" ").N((GY0_160 - 14D)).S("H").N((GX1_159 + 22D)).S("V").N((GY1_161 - 16D)).S("H").N((GX0_158 + 22D)).S("Z\" fill=\"#ffffff\" opacity=\"0.18\"/><g stroke=\"#ffffff\" stroke-width=\"1.3\" opacity=\"0.7\" fill=\"none\">");
{
double x_177 = 0;
x_177 = (GX0_158 + 22D);
while (true) {
if (!((x_177 <= (GX1_159 + 22D)))) break;
b_164.S("<path d=\"M").N(x_177).S(" ").N((GY0_160 - 14D)).S("V").N((GY1_161 - 16D)).S("\"/>");
x_177 = (x_177 + 13D);
}
}
{
double y_179 = 0;
y_179 = (GY0_160 - 14D);
while (true) {
if (!((y_179 <= (GY1_161 - 16D)))) break;
b_164.S("<path d=\"M").N((GX0_158 + 22D)).S(" ").N(y_179).S("H").N((GX1_159 + 22D)).S("\"/>");
y_179 = (y_179 + 13D);
}
}
{
double k_181 = 0;
k_181 = 0D;
while (true) {
if (!((k_181 <= 6D))) break;
double y_183 = 0;
y_183 = (GY0_160 + (((GY1_161 - GY0_160) * k_181) / 6D));
b_164.S("<path d=\"M").N(GX1_159).S(" ").N(H74(y_183)).S("L").N((GX1_159 + 22D)).S(" ").N(H74((y_183 - 15D))).S("\"/>");
k_181++;
}
}
b_164.S("<path d=\"M").N(GX0_158).S(" ").N(GY0_160).S("L").N((GX0_158 + 22D)).S(" ").N((GY0_160 - 14D)).S("M").N(GX1_159).S(" ").N(GY0_160).S("L").N((GX1_159 + 22D)).S(" ").N((GY0_160 - 14D)).S("\"/></g>");
b_164.S("<path d=\"M").N(GX0_158).S(" ").N((GY1_161 + 2D)).S("V").N(GY0_160).S("H").N(GX1_159).S("V").N((GY1_161 + 2D)).S("\" fill=\"none\" stroke=\"#3a4a6a\" stroke-width=\"11\" stroke-linejoin=\"round\" opacity=\"0.3\" transform=\"translate(3 4)\"/><path d=\"M").N(GX0_158).S(" ").N((GY1_161 + 2D)).S("V").N(GY0_160).S("H").N(GX1_159).S("V").N((GY1_161 + 2D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"10\" stroke-linejoin=\"round\"/><path d=\"M").N((GX0_158 + 3D)).S(" ").N((GY1_161 + 1D)).S("V").N((GY0_160 + 3D)).S("H").N((GX1_159 - 3D)).S("V").N((GY1_161 + 1D)).S("\" fill=\"none\" stroke=\"#dfe6f2\" stroke-width=\"2.4\"/>");
KX_165 = 328D;
KY_166 = 226D;
KW_167 = 150D;
KR_168 = (-12D);
hx_169 = (KX_165 - ((0.55 * KW_167) * FdLibm.Sin((((-KR_168) * System.Math.PI) / 180D))));
hy_170 = (KY_166 - ((0.55 * KW_167) * FdLibm.Cos(((KR_168 * System.Math.PI) / 180D))));
b_164.S("<ellipse cx=\"").N((KX_165 - 14D)).S("\" cy=\"").N((GY1_161 - 2D)).S("\" rx=\"46\" ry=\"8\" fill=\"#2a4a20\" opacity=\"0.22\"/>").V(Call(speed_25, V.Undef, ((V)((KX_165 + 30D))), ((V)((KY_166 - 70D))), ((V)((System.Math.PI + 0.25))), ((V)(3D)), ((V)(44D)), ((V)("#ffffff")), ((V)(0.8))));
b_164.V(Call(stk_27, V.Undef, u_154, ((V)("")), ((V)(KX_165)), ((V)(KY_166)), ((V)(KW_167)), ((V)(KR_168)), (false ? V.True : V.False), NewObj(10).Put("armL", ((V)(130D))).Put("armR", ((V)(150D))).Put("hLx", ((V)((-14D)))).Put("hLy", ((V)((-28D)))).Put("teary", ((V)(1D))).Put("open", ((V)(1D))).Put("footR", ((V)(5D))).Put("lx", ((V)((-1D)))).Put("ly", ((V)((-1D)))).Put("sq", ((V)((-0.04)))).V, V.Null, ((V)("opp"))));
InvokeC(Arr(Arr(((V)((hx_169 + 56D))), ((V)((hy_170 - 30D))), ((V)(7D)), ((V)(20D))), Arr(((V)((hx_169 + 66D))), ((V)((hy_170 - 6D))), ((V)(5.5)), ((V)(34D))), Arr(((V)((hx_169 + 42D))), ((V)((hy_170 - 50D))), ((V)(4.5)), ((V)(8D)))), "forEach", ref _ic[20], Fn((V _arrowThis199, int _argc184, V _a186, V _a187, V _a188, V _a189, V[] _rest185) => {
V x_192 = default;
V y_194 = default;
V r_196 = default;
V a_198 = default;
{ V _t190 = ListOf(_a186);
{ V _t191 = GetIdx(_t190, 0D);
x_192 = _t191; }
{ V _t193 = GetIdx(_t190, 1D);
y_194 = _t193; }
{ V _t195 = GetIdx(_t190, 2D);
r_196 = _t195; }
{ V _t197 = GetIdx(_t190, 3D);
a_198 = _t197; }
}
b_164.S("<path transform=\"translate(").N(H74(ToNum(x_192))).S(" ").N(H74(ToNum(y_194))).S(") rotate(").V(a_198).S(") scale(").N(H74((ToNum(r_196) / 6D))).S(")\" d=\"M0 -9Q6 -1 6 3A6 6 0 0 1 -6 3Q-6 -1 0 -9Z\" fill=\"#bfe8ff\" stroke=\"#3f8fd0\" stroke-width=\"1.6\"/>");
return default;
}, 1, "", true));
b_164.S("<g stroke=\"#1d3a6a\" stroke-width=\"3\" stroke-linecap=\"round\">").V(InvokeC(InvokeC(Arr(((V)((-118D))), ((V)((-92D))), ((V)((-66D)))), "map", ref _ic[21], Fn((V _arrowThis207, int _argc200, V d_206, V _a203, V _a204, V _a205, V[] _rest201) => {
double t_208 = 0;
t_208 = ((ToNum(d_206) * System.Math.PI) / 180D);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(H74((hx_169 + (FdLibm.Cos(t_208) * 64D)))).S(" ").N(H74((hy_170 + (FdLibm.Sin(t_208) * 64D)))).S("L").N(H74((hx_169 + (FdLibm.Cos(t_208) * 80D)))).S(" ").N(H74((hy_170 + (FdLibm.Sin(t_208) * 80D)))).S("\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[22], ((V)("")))).S("</g>");
b_164.V(Call(badge_30, V.Undef, ((V)((hx_169 + 76D))), ((V)((hy_170 - 62D))), ((V)(19D)), ((V)("!!")), ((V)(10D)), ((V)("#ff6f7a")), ((V)("#7a1428")), ((V)(20D))));
b_164.S("<path d=\"M150 296Q164 196 ").N((BX_162 - 12D)).S(" ").N((BY_163 + 14D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"7\" stroke-linecap=\"round\" stroke-dasharray=\"2 13\" opacity=\"0.9\"/>").V(Call(speed_25, V.Undef, ((V)(BX_162)), ((V)(BY_163)), ((V)((-1.32))), ((V)(5D)), ((V)(70D)), ((V)("#ffffff")), ((V)(0.85))));
b_164.S("<g transform=\"translate(").N(BX_162).S(" ").N(BY_163).S(") rotate(24)\"><circle r=\"20\" fill=\"url(#").V(u_154).S("bl)\" stroke=\"#5a6078\" stroke-width=\"1.4\"/><g clip-path=\"url(#").V(u_154).S("bc)\" fill=\"#2a2a3a\">");
pent_171 = Fn((V _arrowThis219, int _argc209, V cx_215, V cy_216, V r_217, V a_218, V[] _rest210) => {
JsStrBuf d_220 = null;
d_220 = JsStrBuf.Local("");
{
double i_221 = 0;
i_221 = 0D;
while (true) {
if (!((i_221 < 5D))) break;
V t_223 = default;
t_223 = Add(a_218, ((V)(((i_221 / 5D) * TAU_17))));
d_220.S((NumTruthy(i_221) ? "L" : "M")).N(H74(ToNum(Add(cx_215, ((V)((FdLibm.Cos(ToNum(t_223)) * ToNum(r_217)))))))).S(" ").N(H74(ToNum(Add(cy_216, ((V)((FdLibm.Sin(ToNum(t_223)) * ToNum(r_217))))))));
i_221++;
}
}
return ((V)(string.Concat("<path d=\"", d_220.Str, "Z\"/>")));
return default;
}, 4, "", true);
b_164.V(Call(pent_171, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(6.8)), ((V)(((-System.Math.PI) / 2D)))));
{
double i_224 = 0;
i_224 = 0D;
while (true) {
if (!((i_224 < 5D))) break;
double t_226 = 0;
t_226 = (((-System.Math.PI) / 2D) + (((i_224 + 0.5) / 5D) * TAU_17));
b_164.V(Call(pent_171, V.Undef, ((V)((FdLibm.Cos(t_226) * 19.5))), ((V)((FdLibm.Sin(t_226) * 19.5))), ((V)(6.8)), ((V)((t_226 + System.Math.PI)))));
i_224++;
}
}
b_164.S("</g><g stroke=\"#2a2a3a\" stroke-width=\"1.3\">");
{
double i_227 = 0;
i_227 = 0D;
while (true) {
if (!((i_227 < 5D))) break;
double t_229 = 0;
t_229 = (((-System.Math.PI) / 2D) + ((i_227 / 5D) * TAU_17));
b_164.S("<path d=\"M").N(H74((FdLibm.Cos(t_229) * 6.8))).S(" ").N(H74((FdLibm.Sin(t_229) * 6.8))).S("L").N(H74((FdLibm.Cos(t_229) * 13.5))).S(" ").N(H74((FdLibm.Sin(t_229) * 13.5))).S("\"/>");
i_227++;
}
}
b_164.S("</g><ellipse cx=\"-7\" cy=\"-9\" rx=\"7\" ry=\"4\" fill=\"#ffffff\" opacity=\"0.6\" transform=\"rotate(-30 -7 -9)\"/></g>");
b_164.V(Add(Add(Call(spark_23, V.Undef, ((V)((BX_162 - 30D))), ((V)((BY_163 - 28D))), ((V)(7D))), Call(spark_23, V.Undef, ((V)((BX_162 + 34D))), ((V)((BY_163 - 18D))), ((V)(5D)))), Call(spark_23, V.Undef, ((V)(440D)), ((V)(60D)), ((V)(6D)), ((V)("#fff6c8")))));
MX_172 = 96D;
MY_173 = 344D;
b_164.S("<ellipse cx=\"").N((MX_172 + 6D)).S("\" cy=\"").N((MY_173 - 2D)).S("\" rx=\"62\" ry=\"11\" fill=\"#2a4a20\" opacity=\"0.24\"/>");
b_164.S("<circle cx=\"152\" cy=\"300\" r=\"34\" fill=\"url(#").V(u_154).S("im)\"/><path d=\"M152 266L158 288L178 278L164 296L186 304L162 308L170 330L152 314L136 330L142 308L118 306L140 296L126 280L146 288Z\" fill=\"#fff6c8\" stroke=\"#ffb020\" stroke-width=\"2\" stroke-linejoin=\"round\" opacity=\"0.95\"/>");
b_164.S("<path d=\"M88 338Q118 346 140 324Q154 308 152 286\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"9\" stroke-linecap=\"round\" opacity=\"0.75\"/><path d=\"M96 330Q120 334 136 318\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
b_164.V(Call(stk_27, V.Undef, u_154, GetC(c_155, "src", ref _ic[23]), ((V)(MX_172)), ((V)(MY_173)), ((V)(176D)), ((V)((-8D))), (false ? V.True : V.False), NewObj(9).Put("footR", ((V)(10D))).Put("lean", ((V)(2D))).Put("armL", ((V)(40D))).Put("armR", ((V)(152D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.6))).Put("hap", ((V)(0.7))).Put("tilt", ((V)((-6D)))).Put("sq", ((V)((-0.04)))).V, V.Null, V.Null, ((V)(50D))));
return Call(wrapL_32, V.Undef, u_154, defs_157, ((V)(JsStrBuf.Begin().S(b_164.Str).V(GetC(L_156, "body", ref _ic[24])).End())));
return default;
}, 2, "soccer", false);
hop_36 = Fn((V _self230, int _argc231, V u_237, V c_238, V _a235, V _a236, V[] _rest232) => {
V P_239 = default;
V L_240 = default;
V defs_241 = default;
JsStrBuf b_242 = null;
V q_243 = default;
V cells_244 = default;
V tint_245 = default;
JsStrBuf ch_246 = null;
Tup d1_247 = default;
Tup d2_248 = default;
Tup d3_249 = default;
Tup d4_250 = default;
Tup pb_251 = default;
Tup ck_252 = default;
Tup sh_253 = default;
if (_self230.IsNullish) _self230 = GlobalV;
P_239 = FnTup((V _arrowThis262, int _argc254, V x_260, V z_261, V _a258, V _a259, V[] _rest255) => {
double s_263 = 0;
s_263 = (1D / (1D + (ToNum(z_261) * 0.2)));
return new Tup(((V)(H74((150D + ((ToNum(x_260) * 118D) * s_263))))), ((V)(H74((122D + (268D * s_263))))), ((V)(s_263)));
return default;
}, 2, "", true);
L_240 = Call(logo_26, V.Undef, u_237, Arr(((V)("HOPSCOTCH"))), ((V)(180D)), ((V)(76D)), NewObj(8).Put("size", ((V)(46D))).Put("top", ((V)("#ffe0f2"))).Put("bot", ((V)("#ff6fb8"))).Put("hi", ((V)("#ffffff"))).Put("ink", ((V)("#6a1a52"))).Put("shade", ((V)("#3e0c30"))).Put("rot", ((V)((-3D)))).Put("ls", ((V)(1D))).V);
defs_241 = ((V)(JsStrBuf.Begin().V(Add(Add(GetC(L_240, "defs", ref _ic[25]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_237).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#ffb0d8"))), Arr(((V)(1D)), ((V)("#ffe6c8")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_237).S("pv").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#cfc6cc"))), Arr(((V)(1D)), ((V)("#a99ea6"))))))).S("<filter id=\"").V(u_237).S("ch\" x=\"-5%\" y=\"-5%\" width=\"110%\" height=\"110%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.9\" numOctaves=\"2\" seed=\"3\" result=\"n\"/><feDisplacementMap in=\"SourceGraphic\" in2=\"n\" scale=\"2.6\" xChannelSelector=\"R\" yChannelSelector=\"G\" result=\"dd\"/><feComposite in=\"dd\" in2=\"n\" operator=\"in\"/></filter>").End()));
b_242 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_237).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(180D)), ((V)(118D)), ((V)(26D)), ((V)("#ffffff")), ((V)(0.18)))).End());
b_242.V(Call(backdrop_33, V.Undef, ((V)(122D)), Arr(((V)("#7cc06a")), ((V)("#93d07c"))), ((V)(0.75))));
q_243 = Fn((V _arrowThis272, int _argc264, V pts_270, V a_271, V _a268, V _a269, V[] _rest265) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_270, "map", ref _ic[26], Fn((V _arrowThis280, int _argc273, V p_279, V _a276, V _a277, V _a278, V[] _rest274) => {
return ((V)(JsStrBuf.Begin().V(GetIdx(p_279, 0D)).S(" ").V(GetIdx(p_279, 1D)).End()));
}, 1, "", true)), "join", ref _ic[27], ((V)("L")))).S("Z\" ").V(a_271).S("/>").End()));
}, 2, "", true);
b_242.S("<path d=\"M-420 118H980V640H-420Z\" fill=\"#7cc46a\"/>").V(Call(q_243, V.Undef, Arr(Call(P_239, V.Undef, ((V)((-1.55))), ((V)(40D))), Call(P_239, V.Undef, ((V)(1.55)), ((V)(40D))), Call(P_239, V.Undef, ((V)(1.55)), ((V)((-1.2)))), Call(P_239, V.Undef, ((V)((-1.55))), ((V)((-1.2))))), ((V)(JsStrBuf.Begin().S("fill=\"url(#").V(u_237).S("pv)\"").End()))));
{
double z_281 = 0;
z_281 = 0D;
while (true) {
if (!((z_281 < 30D))) break;
Tup a_283 = default;
Tup b2_284 = default;
a_283 = CallT(P_239, V.Undef, ((V)((-1.55))), ((V)(z_281)));
b2_284 = CallT(P_239, V.Undef, ((V)(1.55)), ((V)(z_281)));
b_242.S("<path d=\"M").V(a_283.Get(0)).S(" ").V(a_283.Get(1)).S("L").V(b2_284.Get(0)).S(" ").V(b2_284.Get(1)).S("\" stroke=\"#958a92\" stroke-width=\"").N(H74((1.6 * ToNum(a_283.Get(2))))).S("\" opacity=\"0.7\"/>");
z_281 = (z_281 + 1.6);
}
}
b_242.V(Add(Call(q_243, V.Undef, Arr(Call(P_239, V.Undef, ((V)((-1.55))), ((V)(40D))), Call(P_239, V.Undef, ((V)((-1.45))), ((V)(40D))), Call(P_239, V.Undef, ((V)((-1.45))), ((V)((-1.2)))), Call(P_239, V.Undef, ((V)((-1.55))), ((V)((-1.2))))), ((V)("fill=\"#e6dde2\""))), Call(q_243, V.Undef, Arr(Call(P_239, V.Undef, ((V)(1.45)), ((V)(40D))), Call(P_239, V.Undef, ((V)(1.55)), ((V)(40D))), Call(P_239, V.Undef, ((V)(1.55)), ((V)((-1.2)))), Call(P_239, V.Undef, ((V)(1.45)), ((V)((-1.2))))), ((V)("fill=\"#e6dde2\"")))));
cells_244 = Arr(Arr(((V)((-0.5))), ((V)(0.5)), ((V)(0D)), ((V)(1D)), ((V)("1"))), Arr(((V)((-1D))), ((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)("2"))), Arr(((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(2D)), ((V)("3"))), Arr(((V)((-0.5))), ((V)(0.5)), ((V)(2D)), ((V)(3D)), ((V)("4"))), Arr(((V)((-1D))), ((V)(0D)), ((V)(3D)), ((V)(4D)), ((V)("5"))), Arr(((V)(0D)), ((V)(1D)), ((V)(3D)), ((V)(4D)), ((V)("6"))), Arr(((V)((-0.5))), ((V)(0.5)), ((V)(4D)), ((V)(5D)), ((V)("7"))), Arr(((V)((-1D))), ((V)(0D)), ((V)(5D)), ((V)(6D)), ((V)("8"))), Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(6D)), ((V)("9"))), Arr(((V)((-0.5))), ((V)(0.5)), ((V)(6D)), ((V)(7D)), ((V)("10"))));
tint_245 = Arr(((V)("#ff9fd0")), ((V)("#9fd8ff")), ((V)("#fff09a")), ((V)("#b6f0a0")));
ch_246 = new JsStrBuf("");
InvokeC(cells_244, "forEach", ref _ic[28], Fn((V _arrowThis303, int _argc285, V _a287, V i_291, V _a289, V _a290, V[] _rest286) => {
V a_304 = default;
V b2_305 = default;
V cc_306 = default;
V d_307 = default;
Tup m_308 = default;
V x0_294 = default;
V x1_296 = default;
V z0_298 = default;
V z1_300 = default;
V n_302 = default;
{ V _t292 = ListOf(_a287);
{ V _t293 = GetIdx(_t292, 0D);
x0_294 = _t293; }
{ V _t295 = GetIdx(_t292, 1D);
x1_296 = _t295; }
{ V _t297 = GetIdx(_t292, 2D);
z0_298 = _t297; }
{ V _t299 = GetIdx(_t292, 3D);
z1_300 = _t299; }
{ V _t301 = GetIdx(_t292, 4D);
n_302 = _t301; }
}
a_304 = Call(P_239, V.Undef, x0_294, z0_298);
b2_305 = Call(P_239, V.Undef, x1_296, z0_298);
cc_306 = Call(P_239, V.Undef, x1_296, z1_300);
d_307 = Call(P_239, V.Undef, x0_294, z1_300);
m_308 = CallT(P_239, V.Undef, ((V)((ToNum(Add(x0_294, x1_296)) / 2D))), ((V)((ToNum(Add(z0_298, z1_300)) / 2D))));
ch_246.V(Call(q_243, V.Undef, Arr(a_304, b2_305, cc_306, d_307), ((V)(JsStrBuf.Begin().S("fill=\"").V(GetIdx(tint_245, (ToNum(i_291) % 4D))).S("\" fill-opacity=\"0.32\" stroke=\"#ffffff\" stroke-width=\"").N(H74((4.2 * ToNum(GetIdx(a_304, 2D))))).S("\" stroke-linejoin=\"round\"").End()))));
ch_246.S("<text x=\"").V(m_308.Get(0)).S("\" y=\"").N(H74(ToNum(Add(m_308.Get(1), ((V)((9D * ToNum(m_308.Get(2))))))))).S("\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"").N(H74((27D * ToNum(m_308.Get(2))))).S("\" text-anchor=\"middle\" fill=\"").V(GetIdx(Arr(((V)("#ff5fae")), ((V)("#3aa8f0")), ((V)("#f0b400")), ((V)("#4cbf3a"))), (ToNum(i_291) % 4D))).S("\" stroke=\"#ffffff\" stroke-width=\"").N(H74((1.6 * ToNum(m_308.Get(2))))).S("\" paint-order=\"stroke fill\">").V(n_302).S("</text>");
return default;
}, 2, "", true));
{
JsStrBuf d_309 = null;
Tup hm_310 = default;
d_309 = JsStrBuf.Local("");
{
double i_311 = 0;
i_311 = 0D;
while (true) {
if (!((i_311 <= 16D))) break;
double t_313 = 0;
Tup p_314 = default;
t_313 = ((System.Math.PI * i_311) / 16D);
p_314 = CallT(P_239, V.Undef, ((V)(((-FdLibm.Cos(t_313)) * 0.75))), ((V)((7D + (FdLibm.Sin(t_313) * 0.9)))));
d_309.S((NumTruthy(i_311) ? "L" : "M")).V(p_314.Get(0)).S(" ").V(p_314.Get(1));
i_311++;
}
}
hm_310 = CallT(P_239, V.Undef, ((V)(0D)), ((V)(7.4)));
ch_246.S("<path d=\"").S(d_309.Str).S("Z\" fill=\"#d9b8ff\" fill-opacity=\"0.35\" stroke=\"#ffffff\" stroke-width=\"2.4\"/><text x=\"").V(hm_310.Get(0)).S("\" y=\"").N(H74(ToNum(Add(hm_310.Get(1), ((V)(4D)))))).S("\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"11\" text-anchor=\"middle\" fill=\"#9a5ae0\" stroke=\"#ffffff\" stroke-width=\"1\" paint-order=\"stroke fill\">HOME</text>");
}
d1_247 = CallT(P_239, V.Undef, ((V)((-1.2))), ((V)(0.9)));
d2_248 = CallT(P_239, V.Undef, ((V)(1.2)), ((V)(5.6)));
d3_249 = CallT(P_239, V.Undef, ((V)((-1.25))), ((V)(4.4)));
d4_250 = CallT(P_239, V.Undef, ((V)((-1.25))), ((V)(2.5)));
ch_246.S("<path transform=\"translate(").V(d1_247.Get(0)).S(" ").V(d1_247.Get(1)).S(") scale(").N(H74((ToNum(d1_247.Get(2)) * 1.3))).S(")\" d=\"M0 -13L3.8 -4.6L13 -4.2L5.8 1.6L8.2 10.6L0 5.4L-8.2 10.6L-5.8 1.6L-13 -4.2L-3.8 -4.6Z\" fill=\"none\" stroke=\"#fff09a\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/>");
ch_246.S("<path transform=\"translate(").V(d2_248.Get(0)).S(" ").V(d2_248.Get(1)).S(") scale(").N(H74((ToNum(d2_248.Get(2)) * 1.3))).S(")\" d=\"M0 9C-14 0 -12 -12 -5 -11C-2 -10.5 0 -8 0 -6C0 -8 2 -10.5 5 -11C12 -12 14 0 0 9Z\" fill=\"none\" stroke=\"#ff9fd0\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/>");
ch_246.S("<g transform=\"translate(").V(d3_249.Get(0)).S(" ").V(d3_249.Get(1)).S(") scale(").N(H74((ToNum(d3_249.Get(2)) * 1.2))).S(")\" fill=\"none\" stroke=\"#9fd8ff\" stroke-width=\"2.4\" stroke-linecap=\"round\"><circle r=\"6\"/><path d=\"M0 -10V-14M0 10V14M-10 0H-14M10 0H14M7 -7L10 -10M-7 7L-10 10M7 7L10 10M-7 -7L-10 -10\"/></g>");
ch_246.S("<g transform=\"translate(").V(d4_250.Get(0)).S(" ").V(d4_250.Get(1)).S(") scale(").N(H74((ToNum(d4_250.Get(2)) * 1.2))).S(")\" fill=\"none\" stroke=\"#b6f0a0\" stroke-width=\"2.4\" stroke-linecap=\"round\"><path d=\"M-10 6Q0 -12 10 6\"/><path d=\"M-6 6Q0 -4 6 6\"/></g>");
b_242.S("<g filter=\"url(#").V(u_237).S("ch)\">").S(ch_246.Str).S("</g>");
pb_251 = CallT(P_239, V.Undef, ((V)(0.1)), ((V)(4.55)));
b_242.S("<ellipse cx=\"").V(pb_251.Get(0)).S("\" cy=\"").N(H74(ToNum(Add(pb_251.Get(1), ((V)(2D)))))).S("\" rx=\"").N(H74((10D * ToNum(pb_251.Get(2))))).S("\" ry=\"").N(H74((4D * ToNum(pb_251.Get(2))))).S("\" fill=\"#4a3a48\" opacity=\"0.3\"/><ellipse cx=\"").V(pb_251.Get(0)).S("\" cy=\"").V(pb_251.Get(1)).S("\" rx=\"").N(H74((9D * ToNum(pb_251.Get(2))))).S("\" ry=\"").N(H74((6D * ToNum(pb_251.Get(2))))).S("\" fill=\"#8a7f92\" stroke=\"#5a5064\" stroke-width=\"1\"/><ellipse cx=\"").N(H74((ToNum(pb_251.Get(0)) - 2D))).S("\" cy=\"").N(H74((ToNum(pb_251.Get(1)) - 2D))).S("\" rx=\"").N(H74((3D * ToNum(pb_251.Get(2))))).S("\" ry=\"").N(H74((1.6 * ToNum(pb_251.Get(2))))).S("\" fill=\"#ffffff\" opacity=\"0.5\"/>");
ck_252 = CallT(P_239, V.Undef, ((V)((-1.25))), ((V)(0.2)));
b_242.S("<g transform=\"translate(").V(ck_252.Get(0)).S(" ").V(ck_252.Get(1)).S(") rotate(-24)\"><rect x=\"-14\" y=\"-4.5\" width=\"28\" height=\"9\" rx=\"4.5\" fill=\"#ff9fd0\"/><rect x=\"-14\" y=\"-4.5\" width=\"9\" height=\"9\" rx=\"4.5\" fill=\"#ffffff\" opacity=\"0.6\"/></g>");
sh_253 = CallT(P_239, V.Undef, ((V)(1.22)), ((V)(1.2)));
b_242.S("<ellipse cx=\"").V(sh_253.Get(0)).S("\" cy=\"").V(sh_253.Get(1)).S("\" rx=\"").N(H74((52D * ToNum(sh_253.Get(2))))).S("\" ry=\"").N(H74((12D * ToNum(sh_253.Get(2))))).S("\" fill=\"#3a2040\" opacity=\"0.25\"/>");
b_242.S("<g fill=\"#ffffff\" opacity=\"0.7\"><circle cx=\"").N(H74((ToNum(sh_253.Get(0)) - 40D))).S("\" cy=\"").N(H74(ToNum(Add(sh_253.Get(1), ((V)(2D)))))).S("\" r=\"6\"/><circle cx=\"").N(H74((ToNum(sh_253.Get(0)) - 50D))).S("\" cy=\"").N(H74((ToNum(sh_253.Get(1)) - 6D))).S("\" r=\"4\"/><circle cx=\"").N(H74(ToNum(Add(sh_253.Get(0), ((V)(44D)))))).S("\" cy=\"").N(H74((ToNum(sh_253.Get(1)) - 2D))).S("\" r=\"5\"/></g>");
b_242.V(Call(stk_27, V.Undef, u_237, GetC(c_238, "src", ref _ic[29]), sh_253.Get(0), ((V)(H74((ToNum(sh_253.Get(1)) - 40D)))), ((V)(128D)), ((V)((-8D))), (false ? V.True : V.False), NewObj(8).Put("sq", ((V)((-0.06)))).Put("lift", ((V)(6D))).Put("footL", ((V)(3D))).Put("armL", ((V)(70D))).Put("armR", ((V)(70D))).Put("tilt", ((V)(2D))).Put("smile", ((V)(0.5))).Put("open", ((V)(0.3))).V));
b_242.S("<path d=\"M").N(H74((ToNum(sh_253.Get(0)) - 52D))).S(" ").N(H74((ToNum(sh_253.Get(1)) - 66D))).S("q-10 14 -2 30M").N(H74(ToNum(Add(sh_253.Get(0), ((V)(54D)))))).S(" ").N(H74((ToNum(sh_253.Get(1)) - 70D))).S("q10 14 2 30\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3.5\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
b_242.V(Add(Add(Call(spark_23, V.Undef, ((V)(60D)), ((V)(170D)), ((V)(7D))), Call(spark_23, V.Undef, ((V)(318D)), ((V)(168D)), ((V)(6D)))), Call(spark_23, V.Undef, ((V)(226D)), ((V)(150D)), ((V)(4D)))));
return Call(wrap_31, V.Undef, u_237, defs_241, ((V)(JsStrBuf.Begin().S(b_242.Str).V(GetC(L_240, "body", ref _ic[30])).End())));
return default;
}, 2, "hop", false);
tramp_37 = Fn((V _self315, int _argc316, V u_322, V c_323, V _a320, V _a321, V[] _rest317) => {
V L_324 = default;
V defs_325 = default;
JsStrBuf b_326 = null;
if (_self315.IsNullish) _self315 = GlobalV;
L_324 = Call(logo_26, V.Undef, u_322, Arr(((V)("BOUNCE UP!"))), ((V)(180D)), ((V)(80D)), NewObj(7).Put("size", ((V)(52D))).Put("top", ((V)("#ffffff"))).Put("bot", ((V)("#b9c2ff"))).Put("hi", ((V)("#ffffff"))).Put("ink", ((V)("#2a1f7a"))).Put("shade", ((V)("#160f48"))).Put("rot", ((V)((-4D)))).V);
defs_325 = Add(Add(Add(GetC(L_324, "defs", ref _ic[31]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_322).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#2e2f9a"))), Arr(((V)(0.38)), ((V)("#6f78f0"))), Arr(((V)(0.75)), ((V)("#a9cbff"))), Arr(((V)(1D)), ((V)("#dff0ff")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_322).S("gl").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.7))), Arr(((V)(1D)), ((V)("#ffffff")), ((V)(0D)))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_322).S("mt").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#3a3a4e"))), Arr(((V)(1D)), ((V)("#1e1e2a"))))));
b_326 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_322).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(180D)), ((V)(214D)), ((V)(24D)), ((V)("#ffffff")), ((V)(0.1)))).End());
InvokeC(Arr(Arr(((V)(30D)), ((V)(40D)), ((V)(5D))), Arr(((V)(76D)), ((V)(120D)), ((V)(3D))), Arr(((V)(320D)), ((V)(46D)), ((V)(4D))), Arr(((V)(286D)), ((V)(132D)), ((V)(3D))), Arr(((V)(340D)), ((V)(186D)), ((V)(3D))), Arr(((V)(24D)), ((V)(196D)), ((V)(3D))), Arr(((V)(130D)), ((V)(26D)), ((V)(3D))), Arr(((V)(232D)), ((V)(22D)), ((V)(4D)))), "forEach", ref _ic[32], Fn((V _arrowThis340, int _argc327, V _a329, V _a330, V _a331, V _a332, V[] _rest328) => {
V x_335 = default;
V y_337 = default;
V r_339 = default;
{ V _t333 = ListOf(_a329);
{ V _t334 = GetIdx(_t333, 0D);
x_335 = _t334; }
{ V _t336 = GetIdx(_t333, 1D);
y_337 = _t336; }
{ V _t338 = GetIdx(_t333, 2D);
r_339 = _t338; }
}
b_326.V(Call(spark_23, V.Undef, x_335, y_337, r_339, ((V)("#fff8d0")), ((V)(0.95))));
return default;
}, 1, "", true));
b_326.S("<g><rect x=\"12\" y=\"150\" width=\"20\" height=\"230\" rx=\"10\" fill=\"#ffffff\" opacity=\"0.25\"/>");
{
double i_341 = 0;
i_341 = 0D;
while (true) {
if (!((i_341 <= 10D))) break;
double y_343 = 0;
y_343 = (372D - (i_341 * 21.5));
b_326.S("<path d=\"M14 ").N(y_343).S("H").N((NumTruthy((i_341 % 5D)) ? 22D : 30D)).S("\" stroke=\"#ffffff\" stroke-width=\"").N((NumTruthy((i_341 % 5D)) ? 2D : 3D)).S("\" opacity=\"0.85\"/>");
i_341++;
}
}
b_326.S("<text x=\"36\" y=\"160\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"13\" fill=\"#ffffff\">10 m</text><text x=\"36\" y=\"268\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"13\" fill=\"#ffffff\" opacity=\"0.8\">5 m</text></g>");
b_326.V(Add(Add(Add(Call(cloud_24, V.Undef, ((V)(296D)), ((V)(300D)), ((V)(0.95)), ((V)(0.95))), Call(cloud_24, V.Undef, ((V)(70D)), ((V)(330D)), ((V)(0.8)), ((V)(0.9)))), Call(cloud_24, V.Undef, ((V)(188D)), ((V)(352D)), ((V)(1.1)), ((V)(0.95)))), Call(cloud_24, V.Undef, ((V)(318D)), ((V)(214D)), ((V)(0.45)), ((V)(0.7)))));
b_326.S("<g transform=\"translate(180 384)\"><path d=\"M-92 4L-80 46M92 4L80 46M-30 16L-26 54M30 16L26 54\" stroke=\"#2a2a3a\" stroke-width=\"5\" stroke-linecap=\"round\"/><ellipse rx=\"104\" ry=\"24\" fill=\"#4f8fff\"/><ellipse rx=\"104\" ry=\"24\" fill=\"none\" stroke=\"#2f5fd0\" stroke-width=\"3\"/><ellipse rx=\"86\" ry=\"18\" fill=\"url(#").V(u_322).S("mt)\"/>").S("<path d=\"M-78 -2Q0 14 78 -2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2\" opacity=\"0.18\"/></g>");
b_326.S("<path d=\"M178 370Q160 300 176 250\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
b_326.S("<circle cx=\"180\" cy=\"190\" r=\"104\" fill=\"url(#").V(u_322).S("gl)\"/>");
b_326.S("<g fill=\"none\" stroke=\"#ffffff\" stroke-linecap=\"round\" opacity=\"0.9\"><path d=\"M98 196A86 26 -14 0 0 268 158\" stroke-width=\"5\"/><path d=\"M106 226A80 22 -14 0 0 256 196\" stroke-width=\"3.5\" opacity=\"0.7\"/></g>");
b_326.V(Call(stk_27, V.Undef, u_322, GetC(c_323, "src", ref _ic[33]), ((V)(182D)), ((V)(262D)), ((V)(156D)), ((V)(14D)), (false ? V.True : V.False), NewObj(7).Put("armL", ((V)(150D))).Put("armR", ((V)(150D))).Put("hap", ((V)(1D))).Put("open", ((V)(0.7))).Put("sq", ((V)((-0.1)))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).V));
b_326.S("<path d=\"M268 158A86 26 -14 0 0 98 196\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-dasharray=\"0 120 140 400\" opacity=\"0.9\"/>");
b_326.V(Add(Add(Call(spark_23, V.Undef, ((V)(270D)), ((V)(112D)), ((V)(9D)), ((V)("#fff6c8"))), Call(spark_23, V.Undef, ((V)(96D)), ((V)(140D)), ((V)(7D)), ((V)("#ffffff")))), Call(spark_23, V.Undef, ((V)(290D)), ((V)(250D)), ((V)(6D)), ((V)("#ffffff")))));
return Call(wrap_31, V.Undef, u_322, defs_325, ((V)(JsStrBuf.Begin().S(b_326.Str).V(GetC(L_324, "body", ref _ic[34])).End())));
return default;
}, 2, "tramp", false);
slide_38 = Fn((V _self344, int _argc345, V u_351, V c_352, V _a349, V _a350, V[] _rest346) => {
V L_353 = default;
double A_354 = 0;
double B_355 = 0;
double FX_356 = 0;
double FY_357 = 0;
double LX_358 = 0;
double LY_359 = 0;
double HW_360 = 0;
double OX_361 = 0;
double OY_362 = 0;
V P_363 = default;
V pt_364 = default;
V pl_365 = default;
double S0_366 = 0;
double RS_367 = 0;
double LE_368 = 0;
double RH_369 = 0;
double CH_370 = 0;
V hr_371 = default;
double WH_372 = 0;
V bands_373 = default;
V ss_374 = default;
V defs_375 = default;
JsStrBuf b_376 = null;
double T0_377 = 0;
double tH_378 = 0;
V post_379 = default;
V fp_380 = default;
Tup pc_381 = default;
V kp_382 = default;
V edge_383 = default;
V rev_384 = default;
V gp_385 = default;
V q_386 = default;
V sp_387 = default;
V gn_388 = default;
V rk_389 = default;
V spl_390 = default;
Tup me_391 = default;
if (_self344.IsNullish) _self344 = GlobalV;
L_353 = Call(logo_26, V.Undef, u_351, Arr(((V)("SLIDE & SPLASH!"))), ((V)(250D)), ((V)(54D)), NewObj(7).Put("size", ((V)(44D))).Put("top", ((V)("#ffffff"))).Put("bot", ((V)("#7ff0e0"))).Put("hi", ((V)("#ffffff"))).Put("ink", ((V)("#0e4a6a"))).Put("shade", ((V)("#072c44"))).Put("rot", ((V)((-3D)))).V);
A_354 = ((32D * System.Math.PI) / 180D);
B_355 = (((-24D) * System.Math.PI) / 180D);
FX_356 = FdLibm.Cos(A_354);
FY_357 = FdLibm.Sin(A_354);
LX_358 = FdLibm.Cos(B_355);
LY_359 = FdLibm.Sin(B_355);
HW_360 = 44D;
OX_361 = 196D;
OY_362 = 208D;
P_363 = FnTup((V _arrowThis401, int _argc392, V s_398, V l_399, V h_400, V _a397, V[] _rest393) => {
return new Tup(((V)(((OX_361 + (ToNum(s_398) * FX_356)) + ((ToNum(l_399) * HW_360) * LX_358)))), ((V)((((OY_362 + (ToNum(s_398) * FY_357)) + ((ToNum(l_399) * HW_360) * LY_359)) - ToNum((h_400 is var _t402 && Truthy(_t402) ? _t402 : ((V)(0D))))))));
}, 3, "", true);
pt_364 = Fn((V _arrowThis410, int _argc403, V q_409, V _a406, V _a407, V _a408, V[] _rest404) => {
return ((V)(JsStrBuf.Begin().N(H74(ToNum(GetIdx(q_409, 0D)))).S(" ").N(H74(ToNum(GetIdx(q_409, 1D)))).End()));
}, 1, "", true);
pl_365 = Fn((V _arrowThis418, int _argc411, V a_417, V _a414, V _a415, V _a416, V[] _rest412) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(a_417, "map", ref _ic[35], pt_364), "join", ref _ic[36], ((V)("L")))).S("Z").End()));
}, 1, "", true);
S0_366 = (-150D);
RS_367 = 92D;
LE_368 = 162D;
RH_369 = 30D;
CH_370 = 30D;
hr_371 = Fn((V _arrowThis426, int _argc419, V s_425, V _a422, V _a423, V _a424, V[] _rest420) => {
return ((V)((CH_370 + (LeN(s_425, RS_367) ? 0D : (RH_369 * Pow(((ToNum(s_425) - RS_367) / (LE_368 - RS_367)), 2D))))));
}, 1, "", true);
WH_372 = 10D;
bands_373 = Arr(((V)("#ff7a8a")), ((V)("#ffa95a")), ((V)("#ffdc5a")), ((V)("#7fd870")), ((V)("#5cb8ff")), ((V)("#a98bff")));
ss_374 = Arr();
{
double s_427 = 0;
s_427 = S0_366;
while (true) {
if (!((s_427 <= (LE_368 + 0.1)))) break;
InvokeC(ss_374, "push", ref _ic[37], ((V)(s_427)));
s_427 = (s_427 + ((s_427 < RS_367) ? (RS_367 - S0_366) : ((LE_368 - RS_367) / 10D)));
}
}
defs_375 = Add(Add(Add(GetC(L_353, "defs", ref _ic[38]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_351).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#a6e07e"))), Arr(((V)(1D)), ((V)("#5fae4a")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_351).S("wt").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#8fe0ff"))), Arr(((V)(1D)), ((V)("#3fa6e6")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_351).S("gd").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#fff6b0"))), Arr(((V)(1D)), ((V)("#ffd84a"))))));
b_376 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_351).S("gr)\"/>").V(Call(rays_22, V.Undef, ((V)(400D)), ((V)(300D)), ((V)(26D)), ((V)("#ffffff")), ((V)(0.12)))).End());
InvokeC(Arr(Arr(((V)(40D)), ((V)(300D))), Arr(((V)(120D)), ((V)(330D))), Arr(((V)(24D)), ((V)(236D))), Arr(((V)(300D)), ((V)(120D))), Arr(((V)(420D)), ((V)(160D))), Arr(((V)(470D)), ((V)(118D))), Arr(((V)(250D)), ((V)(336D))), Arr(((V)(380D)), ((V)(210D))), Arr(((V)(150D)), ((V)(270D)))), "forEach", ref _ic[39], Fn((V _arrowThis441, int _argc429, V _a431, V i_435, V _a433, V _a434, V[] _rest430) => {
V x_438 = default;
V y_440 = default;
{ V _t436 = ListOf(_a431);
{ V _t437 = GetIdx(_t436, 0D);
x_438 = _t437; }
{ V _t439 = GetIdx(_t436, 1D);
y_440 = _t439; }
}
b_376.S("<path d=\"M").N((ToNum(x_438) - 5D)).S(" ").V(y_440).S("l2 -8l3 6l3 -10l3 10l3 -7l2 9Z\" fill=\"#4f9a3e\" opacity=\"0.7\"/>");
if (NumTruthy((ToNum(i_435) % 2D))) {
{
double j_442 = 0;
j_442 = 0D;
while (true) {
if (!((j_442 < 5D))) break;
b_376.S("<circle cx=\"").N(H74(ToNum(Add(Add(x_438, ((V)(12D))), ((V)((FdLibm.Cos((j_442 * 1.2566)) * 2.6))))))).S("\" cy=\"").N(H74(((ToNum(y_440) - 4D) + (FdLibm.Sin((j_442 * 1.2566)) * 2.6)))).S("\" r=\"2\" fill=\"").V(GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (ToNum(i_435) % 4D))).S("\"/>");
j_442++;
}
}
}
return default;
}, 2, "", true));
InvokeC(Arr(Arr(((V)(352D)), ((V)(176D)), ((V)(0.75))), Arr(((V)(430D)), ((V)(150D)), ((V)(0.95))), Arr(((V)(520D)), ((V)(120D)), ((V)(1.1)))), "forEach", ref _ic[40], Fn((V _arrowThis457, int _argc444, V _a446, V _a447, V _a448, V _a449, V[] _rest445) => {
V x_452 = default;
V y_454 = default;
V k_456 = default;
{ V _t450 = ListOf(_a446);
{ V _t451 = GetIdx(_t450, 0D);
x_452 = _t451; }
{ V _t453 = GetIdx(_t450, 1D);
y_454 = _t453; }
{ V _t455 = GetIdx(_t450, 2D);
k_456 = _t455; }
}
b_376.S("<ellipse cx=\"").V(x_452).S("\" cy=\"").V(Add(y_454, ((V)(2D)))).S("\" rx=\"").N(H74((34D * ToNum(k_456)))).S("\" ry=\"").N(H74((12D * ToNum(k_456)))).S("\" fill=\"#2d4a22\" opacity=\"0.2\"/><g transform=\"translate(").V(x_452).S(" ").V(y_454).S(") scale(").V(k_456).S(")\"><rect x=\"-5\" y=\"-38\" width=\"10\" height=\"40\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-17\" cy=\"-48\" r=\"21\" fill=\"#57a854\"/><circle cx=\"15\" cy=\"-50\" r=\"23\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-70\" r=\"25\" fill=\"#6cbb5c\"/><circle cx=\"-7\" cy=\"-76\" r=\"10\" fill=\"#8fd47a\" opacity=\"0.8\"/></g>");
return default;
}, 1, "", true));
T0_377 = (S0_366 - 64D);
tH_378 = CH_370;
post_379 = Fn((V _arrowThis468, int _argc458, V s_464, V l_465, V h0_466, V h1_467, V[] _rest459) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_464, l_465, h0_466))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_464, l_465, h1_467))).S("\" stroke=\"#a89ad0\" stroke-width=\"8.5\" stroke-linecap=\"round\"/><path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_464, l_465, h0_466))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_464, l_465, h1_467))).S("\" stroke=\"#ffffff\" stroke-width=\"6\" stroke-linecap=\"round\"/>").End()));
}, 4, "", true);
b_376.S("<path d=\"").V(Call(pl_365, V.Undef, Arr(Call(P_363, V.Undef, ((V)((T0_377 - 8D))), ((V)((-1.25))), ((V)(0D))), Call(P_363, V.Undef, ((V)((S0_366 + 14D))), ((V)((-1.25))), ((V)(0D))), Call(P_363, V.Undef, ((V)((S0_366 + 14D))), ((V)(1.25)), ((V)(0D))), Call(P_363, V.Undef, ((V)((T0_377 - 8D))), ((V)(1.25)), ((V)(0D)))))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").V(Call(post_379, V.Undef, ((V)(T0_377)), ((V)(1.15)), ((V)(0D)), ((V)((tH_378 + 44D))))).V(Call(post_379, V.Undef, ((V)(S0_366)), ((V)(1.15)), ((V)(0D)), ((V)((tH_378 + 44D))))).V(Call(post_379, V.Undef, ((V)(T0_377)), ((V)((-1.15))), ((V)(0D)), ((V)((tH_378 + 44D)))));
b_376.S("<path d=\"").V(Call(pl_365, V.Undef, Arr(Call(P_363, V.Undef, ((V)(T0_377)), ((V)((-1.15))), ((V)(tH_378))), Call(P_363, V.Undef, ((V)(S0_366)), ((V)((-1.15))), ((V)(tH_378))), Call(P_363, V.Undef, ((V)(S0_366)), ((V)(1.15)), ((V)(tH_378))), Call(P_363, V.Undef, ((V)(T0_377)), ((V)(1.15)), ((V)(tH_378)))))).S("\" fill=\"#c9b8f2\" stroke=\"#a89ad0\" stroke-width=\"1.5\"/><path d=\"").V(Call(pl_365, V.Undef, Arr(Call(P_363, V.Undef, ((V)(T0_377)), ((V)((-1.15))), ((V)((tH_378 - 8D)))), Call(P_363, V.Undef, ((V)(S0_366)), ((V)((-1.15))), ((V)((tH_378 - 8D)))), Call(P_363, V.Undef, ((V)(S0_366)), ((V)((-1.15))), ((V)(tH_378))), Call(P_363, V.Undef, ((V)(T0_377)), ((V)((-1.15))), ((V)(tH_378)))))).S("\" fill=\"#cfc6ec\"/>");
InvokeC(Arr(((V)(22D)), ((V)(42D))), "forEach", ref _ic[41], Fn((V _arrowThis476, int _argc469, V h_475, V _a472, V _a473, V _a474, V[] _rest470) => {
b_376.S("<path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(T0_377)), ((V)((-1.15))), Add(((V)(tH_378)), h_475)))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(T0_377)), ((V)(1.15)), Add(((V)(tH_378)), h_475)))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(S0_366)), ((V)(1.15)), Add(((V)(tH_378)), h_475)))).S("\" stroke=\"#a89ad0\" stroke-width=\"6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(T0_377)), ((V)((-1.15))), Add(((V)(tH_378)), h_475)))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(T0_377)), ((V)(1.15)), Add(((V)(tH_378)), h_475)))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(S0_366)), ((V)(1.15)), Add(((V)(tH_378)), h_475)))).S("\" stroke=\"#ffffff\" stroke-width=\"3.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
return default;
}, 1, "", true));
fp_380 = Call(P_363, V.Undef, ((V)(T0_377)), ((V)((-1.15))), ((V)((tH_378 + 44D))));
b_376.S("<path d=\"M").V(Call(pt_364, V.Undef, fp_380)).S("V").N(H74((ToNum(GetIdx(fp_380, 1D)) - 26D))).S("\" stroke=\"#a89ad0\" stroke-width=\"2.2\"/><path d=\"M").N(H74(ToNum(GetIdx(fp_380, 0D)))).S(" ").N(H74((ToNum(GetIdx(fp_380, 1D)) - 26D))).S("l18 5l-18 6Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.2\"/>");
pc_381 = CallT(P_363, V.Undef, ((V)(206D)), ((V)(0.15)), ((V)(0D)));
kp_382 = Call(Fn((V _arrowThis483, int _argc477, V _a479, V _a480, V _a481, V _a482, V[] _rest478) => {
V cx_484 = default;
double cy_485 = 0;
double RXp_486 = 0;
double RYp_487 = 0;
double T_488 = 0;
V arcF_489 = default;
JsStrBuf k_490 = null;
cx_484 = pc_381.Get(0);
cy_485 = (ToNum(pc_381.Get(1)) - 4D);
RXp_486 = 86D;
RYp_487 = 25D;
T_488 = 9D;
arcF_489 = Fn((V _arrowThis500, int _argc491, V y_497, V rx_498, V ry_499, V _a496, V[] _rest492) => {
return ((V)(JsStrBuf.Begin().S("M").N(H74((ToNum(cx_484) - ToNum(rx_498)))).S(" ").N(H74(ToNum(y_497))).S("A").V(rx_498).S(" ").V(ry_499).S(" 0 0 0 ").N(H74(ToNum(Add(cx_484, rx_498)))).S(" ").N(H74(ToNum(y_497))).End()));
}, 3, "", true);
k_490 = new JsStrBuf(JsStrBuf.Begin().S("<ellipse cx=\"").N(H74(ToNum(Add(cx_484, ((V)(4D)))))).S("\" cy=\"").N(H74(((cy_485 + (3D * T_488)) + 8D))).S("\" rx=\"").N((RXp_486 + 12D)).S("\" ry=\"").N(H74((RYp_487 * 0.7))).S("\" fill=\"#2a4a20\" opacity=\"0.2\"/><ellipse cx=\"").N(H74(ToNum(cx_484))).S("\" cy=\"").N(H74(cy_485)).S("\" rx=\"").N(RXp_486).S("\" ry=\"").N(RYp_487).S("\" fill=\"#3f9af0\"/><ellipse cx=\"").N(H74(ToNum(cx_484))).S("\" cy=\"").N(H74((cy_485 + 1D))).S("\" rx=\"").N((RXp_486 - 12D)).S("\" ry=\"").N((RYp_487 - 5D)).S("\" fill=\"#1b5fae\"/><ellipse cx=\"").N(H74(ToNum(cx_484))).S("\" cy=\"").N(H74((cy_485 + 5D))).S("\" rx=\"").N((RXp_486 - 15D)).S("\" ry=\"").N((RYp_487 - 9D)).S("\" fill=\"url(#").V(u_351).S("wt)\"/>").End());
k_490.S("<path d=\"").V(Call(arcF_489, V.Undef, ((V)(cy_485)), ((V)(RXp_486)), ((V)(RYp_487)))).S("L").N(H74((ToNum(Add(cx_484, ((V)(RXp_486)))) - 12D))).S(" ").N(H74((cy_485 + 1D))).S("A").N((RXp_486 - 12D)).S(" ").N((RYp_487 - 5D)).S(" 0 0 1 ").N(H74(((ToNum(cx_484) - RXp_486) + 12D))).S(" ").N(H74((cy_485 + 1D))).S("Z\" fill=\"#3f9af0\"/>");
InvokeC(Arr(((V)("#2a86e6")), ((V)("#f6f9fc")), ((V)("#2a86e6"))), "forEach", ref _ic[42], Fn((V _arrowThis509, int _argc501, V c_507, V j_508, V _a505, V _a506, V[] _rest502) => {
double yt_510 = 0;
double yb_511 = 0;
yt_510 = ((cy_485 + 2D) + (ToNum(j_508) * T_488));
yb_511 = (yt_510 + T_488);
k_490.S("<path d=\"").V(Call(arcF_489, V.Undef, ((V)(yt_510)), ((V)(RXp_486)), ((V)(RYp_487)))).S("L").N(H74(ToNum(Add(cx_484, ((V)(RXp_486)))))).S(" ").N(H74(yb_511)).S("A").N(RXp_486).S(" ").N(RYp_487).S(" 0 0 1 ").N(H74((ToNum(cx_484) - RXp_486))).S(" ").N(H74(yb_511)).S("Z\" fill=\"").V(c_507).S("\" stroke=\"").S((SEqN(j_508, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/><path d=\"").V(Call(arcF_489, V.Undef, ((V)((yt_510 + 3D))), ((V)((RXp_486 - 8D))), ((V)(RYp_487)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.8\" opacity=\"").N((SEqN(j_508, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-0.6))), ((V)((-0.15))), ((V)(0.35)), ((V)(0.75))), "forEach", ref _ic[43], Fn((V _arrowThis520, int _argc512, V v_518, V i_519, V _a516, V _a517, V[] _rest513) => {
k_490.S("<g transform=\"translate(").N(H74(ToNum(Add(cx_484, ((V)(((ToNum(v_518) * RXp_486) * 0.92))))))).S(" ").N(H74((((cy_485 + 2D) + (T_488 * 1.5)) + (RYp_487 * System.Math.Sqrt((1D - ((ToNum(v_518) * ToNum(v_518)) * 0.85))))))).S(") scale(0.9)\">").S((NumTruthy((ToNum(i_519) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
return ((V)(JsStrBuf.Begin().S(k_490.Str).S("<g transform=\"translate(").N(H74((ToNum(cx_484) - 46D))).S(" ").N(H74((cy_485 + 4D))).S(") scale(0.75)\"><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/></g>").End()));
return default;
}, 0, "", true), V.Undef);
b_376.V(kp_382);
{
double s_521 = 0;
s_521 = (S0_366 + 25D);
while (true) {
if (!((s_521 < LE_368))) break;
b_376.V(Call(post_379, V.Undef, ((V)(s_521)), ((V)(1.05)), ((V)(0D)), ((V)((ToNum(Call(hr_371, V.Undef, ((V)(s_521)))) - 4D)))));
s_521 = (s_521 + 45D);
}
}
{
double j_523 = 0;
j_523 = 0D;
while (true) {
if (!((j_523 < (ToNum(GetC(ss_374, "length", ref _ic[44])) - 1D)))) break;
V a_525 = default;
V z_526 = default;
a_525 = GetIdx(ss_374, j_523);
z_526 = GetIdx(ss_374, (j_523 + 1D));
InvokeC(bands_373, "forEach", ref _ic[45], Fn((V _arrowThis535, int _argc527, V col_533, V i_534, V _a531, V _a532, V[] _rest528) => {
double l0_536 = 0;
double l1_537 = 0;
l0_536 = ((-1D) + (ToNum(i_534) / 3D));
l1_537 = ((-1D) + (ToNum(Add(i_534, ((V)(1D)))) / 3D));
b_376.S("<path d=\"").V(Call(pl_365, V.Undef, Arr(Call(P_363, V.Undef, a_525, ((V)(l0_536)), Call(hr_371, V.Undef, a_525)), Call(P_363, V.Undef, z_526, ((V)(l0_536)), Call(hr_371, V.Undef, z_526)), Call(P_363, V.Undef, z_526, ((V)(l1_537)), Call(hr_371, V.Undef, z_526)), Call(P_363, V.Undef, a_525, ((V)(l1_537)), Call(hr_371, V.Undef, a_525))))).S("\" fill=\"").V(col_533).S("\" stroke=\"").V(col_533).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
j_523++;
}
}
{
double s_538 = 0;
s_538 = (S0_366 + 30D);
while (true) {
if (!((s_538 < RS_367))) break;
b_376.S("<path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(s_538)), ((V)((-1D))), ((V)(CH_370))))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(s_538)), ((V)(1D)), ((V)(CH_370))))).S("\" stroke=\"#ffffff\" stroke-width=\"2\" opacity=\"0.5\"/>");
s_538 = (s_538 + 50D);
}
}
InvokeC(Arr(Arr(((V)((-60D))), ((V)(0.5))), Arr(((V)(20D)), ((V)((-0.5))))), "forEach", ref _ic[46], Fn((V _arrowThis551, int _argc540, V _a542, V _a543, V _a544, V _a545, V[] _rest541) => {
V s_548 = default;
V l_550 = default;
{ V _t546 = ListOf(_a542);
{ V _t547 = GetIdx(_t546, 0D);
s_548 = _t547; }
{ V _t549 = GetIdx(_t546, 1D);
l_550 = _t549; }
}
b_376.S("<path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_548, l_550, ((V)(CH_370))))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, Add(s_548, ((V)(60D))), l_550, ((V)(CH_370))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.55\"/>");
return default;
}, 1, "", true));
edge_383 = Fn((V _arrowThis561, int _argc552, V l_558, V h0_559, V h1_560, V _a557, V[] _rest553) => {
return InvokeC(ss_374, "map", ref _ic[47], FnTup((V _arrowThis569, int _argc562, V s_568, V _a565, V _a566, V _a567, V[] _rest563) => {
return CallT(P_363, V.Undef, s_568, l_558, Add(((V)((ToNum(Call(hr_371, V.Undef, s_568)) * ToNum(h0_559)))), h1_560));
}, 1, "", true));
}, 3, "", true);
rev_384 = Fn((V _arrowThis577, int _argc570, V a_576, V _a573, V _a574, V _a575, V[] _rest571) => {
return InvokeC(InvokeC(a_576, "slice", ref _ic[48]), "reverse", ref _ic[49]);
}, 1, "", true);
b_376.S("<path d=\"").V(Call(pl_365, V.Undef, InvokeC(Call(edge_383, V.Undef, ((V)(1D)), ((V)(1D)), ((V)(0D))), "concat", ref _ic[50], Call(rev_384, V.Undef, Call(edge_383, V.Undef, ((V)(1D)), ((V)(1D)), ((V)(WH_372))))))).S("\" fill=\"#e6e0f6\"/><path d=\"").V(Call(pl_365, V.Undef, InvokeC(Call(edge_383, V.Undef, ((V)(1D)), ((V)(1D)), ((V)(WH_372))), "concat", ref _ic[51], Call(rev_384, V.Undef, Call(edge_383, V.Undef, ((V)(1.1)), ((V)(1D)), ((V)(WH_372))))))).S("\" fill=\"#ffffff\" stroke=\"#cfc6ec\" stroke-width=\"1.2\"/>");
gp_385 = Call(P_363, V.Undef, ((V)(52D)), ((V)(0.02)), ((V)(CH_370)));
q_386 = FnTup((V _arrowThis586, int _argc578, V a_584, V w_585, V _a582, V _a583, V[] _rest579) => {
return new Tup(((V)(((ToNum(a_584) * FX_356) + (ToNum(w_585) * LX_358)))), ((V)(((ToNum(a_584) * FY_357) + (ToNum(w_585) * LY_359)))));
}, 2, "", true);
b_376.S("<g transform=\"translate(").V(Call(pt_364, V.Undef, gp_385)).S(")\"><path d=\"").V(Call(pl_365, V.Undef, Arr(Call(q_386, V.Undef, ((V)((-26D))), ((V)((-19D)))), Call(q_386, V.Undef, ((V)(26D)), ((V)((-19D)))), Call(q_386, V.Undef, ((V)(26D)), ((V)(19D))), Call(q_386, V.Undef, ((V)((-26D))), ((V)(19D)))))).S("\" fill=\"url(#").V(u_351).S("gd)\" stroke=\"#d79a22\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>");
InvokeC(Arr(((V)((-13D))), ((V)(2D)), ((V)(17D))), "forEach", ref _ic[52], Fn((V _arrowThis594, int _argc587, V d_593, V _a590, V _a591, V _a592, V[] _rest588) => {
b_376.S("<path d=\"").V(Call(pl_365, V.Undef, Arr(Call(q_386, V.Undef, ((V)((ToNum(d_593) - 7D))), ((V)((-11D)))), Call(q_386, V.Undef, Add(d_593, ((V)(4D))), ((V)(0D))), Call(q_386, V.Undef, ((V)((ToNum(d_593) - 7D))), ((V)(11D))), Call(q_386, V.Undef, ((V)((ToNum(d_593) - 2D))), ((V)(11D))), Call(q_386, V.Undef, Add(d_593, ((V)(9D))), ((V)(0D))), Call(q_386, V.Undef, ((V)((ToNum(d_593) - 2D))), ((V)((-11D))))))).S("\" fill=\"#ff8a3d\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>");
return default;
}, 1, "", true));
b_376.S("</g>");
sp_387 = Call(P_363, V.Undef, ((V)((-40D))), ((V)((-0.5))), ((V)(CH_370)));
b_376.S("<ellipse cx=\"").N(H74(ToNum(GetIdx(sp_387, 0D)))).S("\" cy=\"").N(H74(ToNum(GetIdx(sp_387, 1D)))).S("\" rx=\"30\" ry=\"12\" transform=\"rotate(8 ").V(Call(pt_364, V.Undef, sp_387)).S(")\" fill=\"#9fe2ff\" stroke=\"#ffffff\" stroke-width=\"2.2\"/><path d=\"M").N(H74((ToNum(GetIdx(sp_387, 0D)) - 16D))).S(" ").N(H74((ToNum(GetIdx(sp_387, 1D)) - 2D))).S("l20 2\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
gn_388 = Call(P_363, V.Undef, ((V)((-58D))), ((V)(0.6)), ((V)(CH_370)));
b_376.S("<g transform=\"translate(").V(Call(pt_364, V.Undef, gn_388)).S(") rotate(-8) scale(0.85)\"><ellipse cy=\"2\" rx=\"15\" ry=\"5\" fill=\"#2d4a22\" opacity=\"0.22\"/><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/></g>");
rk_389 = Call(P_363, V.Undef, ((V)(70D)), ((V)((-0.55))), ((V)(CH_370)));
b_376.S("<g transform=\"translate(").V(Call(pt_364, V.Undef, rk_389)).S(") scale(0.7)\"><ellipse cy=\"3\" rx=\"26\" ry=\"8\" fill=\"#2d4a22\" opacity=\"0.22\"/><path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/></g>");
{
double s_595 = 0;
s_595 = (S0_366 + 25D);
while (true) {
if (!((s_595 < LE_368))) break;
b_376.V(Call(post_379, V.Undef, ((V)(s_595)), ((V)((-1.05))), ((V)(0D)), ((V)((ToNum(Call(hr_371, V.Undef, ((V)(s_595)))) - 4D)))));
s_595 = (s_595 + 45D);
}
}
b_376.S("<path d=\"").V(Call(pl_365, V.Undef, InvokeC(Call(edge_383, V.Undef, ((V)((-1.1))), ((V)(1D)), ((V)((-6D)))), "concat", ref _ic[53], Call(rev_384, V.Undef, Call(edge_383, V.Undef, ((V)((-1.1))), ((V)(1D)), ((V)(WH_372))))))).S("\" fill=\"#cfc6ec\"/><path d=\"").V(Call(pl_365, V.Undef, InvokeC(Call(edge_383, V.Undef, ((V)((-1.1))), ((V)(1D)), ((V)(WH_372))), "concat", ref _ic[54], Call(rev_384, V.Undef, Call(edge_383, V.Undef, ((V)((-1D))), ((V)(1D)), ((V)(WH_372))))))).S("\" fill=\"#ffffff\" stroke=\"#cfc6ec\" stroke-width=\"1.2\"/>");
b_376.V(Add(Call(post_379, V.Undef, ((V)(T0_377)), ((V)((-1.15))), ((V)(0D)), ((V)((tH_378 + 44D)))), Call(post_379, V.Undef, ((V)(S0_366)), ((V)((-1.15))), ((V)(0D)), ((V)((tH_378 + 44D))))));
InvokeC(Arr(((V)((T0_377 + 14D))), ((V)((T0_377 + 50D)))), "forEach", ref _ic[55], Fn((V _arrowThis604, int _argc597, V s_603, V _a600, V _a601, V _a602, V[] _rest598) => {
b_376.S("<path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_603, ((V)((-1.8))), ((V)(0D))))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_603, ((V)((-1.15))), ((V)((tH_378 + 16D)))))).S("\" stroke=\"#a89ad0\" stroke-width=\"6.5\" stroke-linecap=\"round\"/><path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_603, ((V)((-1.8))), ((V)(0D))))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, s_603, ((V)((-1.15))), ((V)((tH_378 + 16D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
return default;
}, 1, "", true));
{
double k_605 = 0;
k_605 = 1D;
while (true) {
if (!((k_605 <= 4D))) break;
double h_607 = 0;
double l_608 = 0;
h_607 = ((k_605 * tH_378) / 5D);
l_608 = ((-1.8) + ((0.65 * h_607) / (tH_378 + 16D)));
b_376.S("<path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)((T0_377 + 14D))), ((V)(l_608)), ((V)(h_607))))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)((T0_377 + 50D))), ((V)(l_608)), ((V)(h_607))))).S("\" stroke=\"#ffffff\" stroke-width=\"3.4\" stroke-linecap=\"round\"/>");
k_605++;
}
}
b_376.S("<path d=\"").V(Call(pl_365, V.Undef, Arr(Call(P_363, V.Undef, ((V)(LE_368)), ((V)((-1.1))), ((V)((ToNum(Call(hr_371, V.Undef, ((V)(LE_368)))) - 6D)))), Call(P_363, V.Undef, ((V)(LE_368)), ((V)(1.1)), ((V)((ToNum(Call(hr_371, V.Undef, ((V)(LE_368)))) - 6D)))), Call(P_363, V.Undef, ((V)(LE_368)), ((V)(1.1)), Add(Call(hr_371, V.Undef, ((V)(LE_368))), ((V)(WH_372)))), Call(P_363, V.Undef, ((V)(LE_368)), ((V)((-1.1))), Add(Call(hr_371, V.Undef, ((V)(LE_368))), ((V)(WH_372))))))).S("\" fill=\"#cfc6ec\" stroke=\"#b6aadc\" stroke-width=\"1.5\"/><path d=\"M").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(LE_368)), ((V)((-1D))), Add(Call(hr_371, V.Undef, ((V)(LE_368))), ((V)(1D)))))).S("L").V(Call(pt_364, V.Undef, Call(P_363, V.Undef, ((V)(LE_368)), ((V)(1D)), Add(Call(hr_371, V.Undef, ((V)(LE_368))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
spl_390 = Arr(pc_381.Get(0), Add(pc_381.Get(1), ((V)(2D))));
b_376.S("<g transform=\"translate(").V(Call(pt_364, V.Undef, spl_390)).S(")\"><ellipse rx=\"50\" ry=\"15\" fill=\"#ffffff\" opacity=\"0.75\"/><ellipse rx=\"70\" ry=\"22\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3\" opacity=\"0.7\"/><path d=\"M-16 0C-20 -70 -8 -150 2 -164C12 -150 22 -70 16 0Z\" fill=\"#ffffff\" opacity=\"0.96\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-40D))), ((V)((-86D)))), Arr(((V)((-26D))), ((V)((-118D)))), Arr(((V)(28D)), ((V)((-108D)))), Arr(((V)(42D)), ((V)((-76D)))), Arr(((V)((-52D))), ((V)((-54D)))), Arr(((V)(54D)), ((V)((-48D))))), "map", ref _ic[56], Fn((V _arrowThis620, int _argc609, V _a611, V _a612, V _a613, V _a614, V[] _rest610) => {
V x_617 = default;
V h_619 = default;
{ V _t615 = ListOf(_a611);
{ V _t616 = GetIdx(_t615, 0D);
x_617 = _t616; }
{ V _t618 = GetIdx(_t615, 1D);
h_619 = _t618; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(H74(((ToNum(x_617) * 0.4) - 5D))).S(" 0C").N(H74(((ToNum(x_617) * 0.4) - 6D))).S(" ").N(H74((ToNum(h_619) * 0.55))).S(" ").N(H74((ToNum(x_617) - 3D))).S(" ").N(H74((ToNum(h_619) * 0.95))).S(" ").N(H74(ToNum(x_617))).S(" ").N(H74(ToNum(h_619))).S("C").N(H74(ToNum(Add(x_617, ((V)(3D)))))).S(" ").N(H74((ToNum(h_619) * 0.95))).S(" ").N(H74(((ToNum(x_617) * 0.4) + 6D))).S(" ").N(H74((ToNum(h_619) * 0.55))).S(" ").N(H74(((ToNum(x_617) * 0.4) + 5D))).S(" 0Z\" fill=\"#e6f8ff\" stroke=\"#a8e0ff\" stroke-width=\"1.2\"/>").End()));
}, 1, "", true)), "join", ref _ic[57], ((V)("")))).S("<path d=\"M-42 -2Q-52 -28 -62 -32Q-48 -24 -34 -4ZM42 -2Q54 -26 64 -30Q50 -22 34 -4Z\" fill=\"#e6f8ff\" stroke=\"#a8e0ff\" stroke-width=\"1.2\"/></g>");
InvokeC(Arr(Arr(((V)((ToNum(GetIdx(spl_390, 0D)) - 48D))), ((V)((ToNum(GetIdx(spl_390, 1D)) - 136D))), ((V)(5D))), Arr(Add(GetIdx(spl_390, 0D), ((V)(38D))), ((V)((ToNum(GetIdx(spl_390, 1D)) - 160D))), ((V)(6D))), Arr(Add(GetIdx(spl_390, 0D), ((V)(58D))), ((V)((ToNum(GetIdx(spl_390, 1D)) - 100D))), ((V)(4.5))), Arr(((V)((ToNum(GetIdx(spl_390, 0D)) - 64D))), ((V)((ToNum(GetIdx(spl_390, 1D)) - 90D))), ((V)(4D))), Arr(Add(GetIdx(spl_390, 0D), ((V)(10D))), ((V)((ToNum(GetIdx(spl_390, 1D)) - 196D))), ((V)(4D))), Arr(((V)((ToNum(GetIdx(spl_390, 0D)) - 28D))), ((V)((ToNum(GetIdx(spl_390, 1D)) - 182D))), ((V)(3.5)))), "forEach", ref _ic[58], Fn((V _arrowThis634, int _argc621, V _a623, V _a624, V _a625, V _a626, V[] _rest622) => {
V x_629 = default;
V y_631 = default;
V r_633 = default;
{ V _t627 = ListOf(_a623);
{ V _t628 = GetIdx(_t627, 0D);
x_629 = _t628; }
{ V _t630 = GetIdx(_t627, 1D);
y_631 = _t630; }
{ V _t632 = GetIdx(_t627, 2D);
r_633 = _t632; }
}
b_376.S("<path transform=\"translate(").N(H74(ToNum(x_629))).S(" ").N(H74(ToNum(y_631))).S(") scale(").N((ToNum(r_633) / 6D)).S(")\" d=\"M0 -9Q6 -1 6 3A6 6 0 0 1 -6 3Q-6 -1 0 -9Z\" fill=\"#cdf4ff\" stroke=\"#4fb8e8\" stroke-width=\"1.4\"/>");
return default;
}, 1, "", true));
me_391 = CallT(P_363, V.Undef, ((V)((-6D))), ((V)((-0.02))), ((V)(CH_370)));
b_376.S("<ellipse cx=\"").N(H74(ToNum(Add(me_391.Get(0), ((V)(2D)))))).S("\" cy=\"").N(H74(ToNum(Add(me_391.Get(1), ((V)(2D)))))).S("\" rx=\"40\" ry=\"13\" fill=\"#2a3a20\" opacity=\"0.2\"/>").V(Call(speed_25, V.Undef, ((V)((ToNum(me_391.Get(0)) - 22D))), ((V)((ToNum(me_391.Get(1)) - 56D))), ((V)(A_354)), ((V)(4D)), ((V)(56D)), ((V)("#ffffff")), ((V)(0.9))));
InvokeC(Arr(Arr(((V)((-52D))), ((V)((-8D)))), Arr(((V)((-64D))), ((V)((-1D)))), Arr(((V)((-45D))), ((V)(4D))), Arr(((V)((-74D))), ((V)((-12D))))), "forEach", ref _ic[59], Fn((V _arrowThis647, int _argc635, V _a637, V i_641, V _a639, V _a640, V[] _rest636) => {
V dx_644 = default;
V dy_646 = default;
{ V _t642 = ListOf(_a637);
{ V _t643 = GetIdx(_t642, 0D);
dx_644 = _t643; }
{ V _t645 = GetIdx(_t642, 1D);
dy_646 = _t645; }
}
b_376.S("<circle cx=\"").N(H74(ToNum(Add(me_391.Get(0), dx_644)))).S("\" cy=\"").N(H74(ToNum(Add(me_391.Get(1), dy_646)))).S("\" r=\"").N((3.6 - (ToNum(i_641) * 0.5))).S("\" fill=\"#dff4ff\" stroke=\"#8fd6ff\" stroke-width=\"1\"/>");
return default;
}, 2, "", true));
b_376.V(Call(stk_27, V.Undef, u_351, GetC(c_352, "src", ref _ic[60]), me_391.Get(0), Add(me_391.Get(1), ((V)(5D))), ((V)(118D)), ((V)(0D)), (false ? V.True : V.False), NewObj(7).Put("sit", ((V)(1D))).Put("armL", ((V)(155D))).Put("armR", ((V)(150D))).Put("hap", ((V)(1D))).Put("open", ((V)(0.85))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.55)))).V, V.Null, V.Null, ((V)(58D))));
b_376.V(Call(badge_30, V.Undef, ((V)(76D)), ((V)(300D)), ((V)(23D)), ((V)("WHEE!")), ((V)((-10D))), ((V)("#ffd84a")), ((V)("#7a3a10")), ((V)(17D))));
b_376.V(Add(Add(Call(spark_23, V.Undef, ((V)(110D)), ((V)(120D)), ((V)(6D))), Call(spark_23, V.Undef, ((V)(390D)), ((V)(92D)), ((V)(6D)), ((V)("#fff6c8")))), Call(spark_23, V.Undef, ((V)(300D)), ((V)(300D)), ((V)(5D)))));
return Call(wrapL_32, V.Undef, u_351, defs_375, ((V)(JsStrBuf.Begin().S(b_376.Str).V(GetC(L_353, "body", ref _ic[61])).End())));
return default;
}, 2, "slide", false);
corn_39 = Fn((V _self648, int _argc649, V u_655, V c_656, V _a653, V _a654, V[] _rest650) => {
V L_657 = default;
V defs_658 = default;
JsStrBuf b_659 = null;
V top_660 = default;
V bag_661 = default;
if (_self648.IsNullish) _self648 = GlobalV;
L_657 = Call(logo_26, V.Undef, u_655, Arr(((V)("CORNHOLE"))), ((V)(180D)), ((V)(78D)), NewObj(7).Put("size", ((V)(52D))).Put("top", ((V)("#ffffff"))).Put("bot", ((V)("#ffd36a"))).Put("hi", ((V)("#ffffff"))).Put("ink", ((V)("#1e3a8a"))).Put("shade", ((V)("#0f2258"))).Put("rot", ((V)((-4D)))).V);
defs_658 = Add(Add(Add(Add(GetC(L_657, "defs", ref _ic[62]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_655).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#5aa8ff"))), Arr(((V)(0.65)), ((V)("#b6dcff"))), Arr(((V)(1D)), ((V)("#eef8ff")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_655).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#9fdc6e"))), Arr(((V)(1D)), ((V)("#5fb04a")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_655).S("bd").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#6aa4ff"))), Arr(((V)(1D)), ((V)("#3a72e0")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_655).S("bg").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#ff7a6a"))), Arr(((V)(1D)), ((V)("#d63a3a"))))));
b_659 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_655).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(206D)), ((V)(242D)), ((V)(22D)), ((V)("#ffffff")), ((V)(0.17)))).V(Call(cloud_24, V.Undef, ((V)(70D)), ((V)(150D)), ((V)(0.6)), ((V)(0.8)))).V(Call(cloud_24, V.Undef, ((V)(300D)), ((V)(176D)), ((V)(0.5)), ((V)(0.7)))).End());
b_659.V(Call(backdrop_33, V.Undef, ((V)(290D)), Arr(((V)("#4f9a3e")), ((V)("#62ad4c"))), ((V)(0.9)))).S("<path d=\"M-420 286H980V640H-420Z\" fill=\"url(#").V(u_655).S("gr)\"/>");
b_659.S("<path d=\"M326 140V300\" stroke=\"#e8e0d4\" stroke-width=\"5\" stroke-linecap=\"round\"/><circle cx=\"326\" cy=\"138\" r=\"5\" fill=\"#ffd84a\"/><path d=\"M326 146C304 140 292 154 272 150C286 160 290 170 276 182C296 180 308 168 326 176Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linejoin=\"round\"/>");
b_659.S("<path d=\"M262 160h-18M258 170h-12\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.8\"/>");
top_660 = Arr(Arr(((V)(118D)), ((V)(362D))), Arr(((V)(298D)), ((V)(362D))), Arr(((V)(262D)), ((V)(214D))), Arr(((V)(154D)), ((V)(214D))));
b_659.S("<ellipse cx=\"208\" cy=\"368\" rx=\"104\" ry=\"12\" fill=\"#2a4a20\" opacity=\"0.25\"/><path d=\"M160 214L156 252M256 214L260 252\" stroke=\"#a87444\" stroke-width=\"7\" stroke-linecap=\"round\"/>");
b_659.S("<path d=\"M118 362L298 362L298 372L118 372Z\" fill=\"#c98d54\"/><path d=\"M").V(InvokeC(InvokeC(top_660, "map", ref _ic[64], Fn((V _arrowThis669, int _argc662, V p_668, V _a665, V _a666, V _a667, V[] _rest663) => {
return InvokeC(p_668, "join", ref _ic[63], ((V)(" ")));
}, 1, "", true)), "join", ref _ic[65], ((V)("L")))).S("Z\" fill=\"url(#").V(u_655).S("bd)\" stroke=\"#2a56b8\" stroke-width=\"3\" stroke-linejoin=\"round\"/>");
b_659.S("<path d=\"M133 300L284 300L276 268L141 268Z\" fill=\"#ffffff\" opacity=\"0.9\"/><path d=\"M137 286L281 286\" stroke=\"#ff5e6c\" stroke-width=\"6\"/>");
b_659.S("<ellipse cx=\"208\" cy=\"238\" rx=\"22\" ry=\"8\" fill=\"#14224a\"/><ellipse cx=\"208\" cy=\"236\" rx=\"22\" ry=\"8\" fill=\"none\" stroke=\"#9fc4ff\" stroke-width=\"2\"/>");
bag_661 = Fn((V _arrowThis680, int _argc670, V x_676, V y_677, V k_678, V r_679, V[] _rest671) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_676).S(" ").V(y_677).S(") rotate(").V(r_679).S(") scale(").V(k_678).S(")\"><path d=\"M-17 -13Q0 -17 17 -13Q21 0 17 13Q0 17 -17 13Q-21 0 -17 -13Z\" fill=\"url(#").V(u_655).S("bg)\" stroke=\"#8a1c24\" stroke-width=\"2\"/><path d=\"M-13 -9Q0 -12 13 -9\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.6\" stroke-dasharray=\"2 3\" opacity=\"0.8\"/><ellipse cx=\"-5\" cy=\"-5\" rx=\"6\" ry=\"3\" fill=\"#ffffff\" opacity=\"0.35\"/></g>").End()));
}, 4, "", true);
b_659.V(Call(bag_661, V.Undef, ((V)(246D)), ((V)(252D)), ((V)(0.8)), ((V)(18D))));
b_659.S("<path d=\"M112 232Q142 70 200 220\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.95\"/>").V(Call(speed_25, V.Undef, ((V)(176D)), ((V)(150D)), ((V)(0.95)), ((V)(3D)), ((V)(46D)), ((V)("#ffffff")), ((V)(0.8)))).V(Call(bag_661, V.Undef, ((V)(184D)), ((V)(168D)), ((V)(1.15)), ((V)(34D))));
b_659.V(Call(badge_30, V.Undef, ((V)(276D)), ((V)(112D)), ((V)(30D)), ((V)("+3")), ((V)(10D)), ((V)("#ffd84a")), ((V)("#7a3a10")), ((V)(26D))));
b_659.V(Add(Add(Call(spark_23, V.Undef, ((V)(226D)), ((V)(214D)), ((V)(7D))), Call(spark_23, V.Undef, ((V)(140D)), ((V)(120D)), ((V)(6D)))), Call(spark_23, V.Undef, ((V)(196D)), ((V)(270D)), ((V)(5D)), ((V)("#ffffff")), ((V)(0.9)))));
b_659.S("<ellipse cx=\"76\" cy=\"346\" rx=\"58\" ry=\"11\" fill=\"#2a4a20\" opacity=\"0.25\"/>").V(Call(stk_27, V.Undef, u_655, GetC(c_656, "src", ref _ic[66]), ((V)(76D)), ((V)(350D)), ((V)(150D)), ((V)((-6D))), (false ? V.True : V.False), NewObj(9).Put("hRx", ((V)((-2D)))).Put("hRy", ((V)((-6D)))).Put("armR", ((V)(100D))).Put("lean", ((V)(0.8))).Put("footL", ((V)(2D))).Put("sq", ((V)((-0.03)))).Put("open", ((V)(0.3))).Put("lx", ((V)(0.8))).Put("ly", ((V)((-0.2)))).V));
return Call(wrap_31, V.Undef, u_655, defs_658, ((V)(JsStrBuf.Begin().S(b_659.Str).V(GetC(L_657, "body", ref _ic[67])).End())));
return default;
}, 2, "corn", false);
pong_40 = Fn((V _self681, int _argc682, V u_688, V c_689, V _a686, V _a687, V[] _rest683) => {
V L_690 = default;
V defs_691 = default;
V paddle_692 = default;
JsStrBuf b_693 = null;
if (_self681.IsNullish) _self681 = GlobalV;
L_690 = Call(logo_26, V.Undef, u_688, Arr(((V)("PING-PONG"))), ((V)(180D)), ((V)(74D)), NewObj(7).Put("size", ((V)(50D))).Put("top", ((V)("#ffffff"))).Put("bot", ((V)("#9ff0c8"))).Put("hi", ((V)("#ffffff"))).Put("ink", ((V)("#0e4a3a"))).Put("shade", ((V)("#062a20"))).Put("rot", ((V)((-4D)))).V);
defs_691 = Add(Add(Add(Add(Add(GetC(L_690, "defs", ref _ic[68]), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_688).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#1f8a62"))), Arr(((V)(0.55)), ((V)("#5fcf9a"))), Arr(((V)(1D)), ((V)("#d6f6e6")))))), Call(lg_20, V.Undef, ((V)(JsStrBuf.Begin().V(u_688).S("tb").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#3a74e0"))), Arr(((V)(1D)), ((V)("#2a5ccc")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_688).S("pd").End())), ((V)("40%")), ((V)("35%")), ((V)("70%")), Arr(Arr(((V)(0D)), ((V)("#ff8a7a"))), Arr(((V)(1D)), ((V)("#d0303a")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_688).S("pb").End())), ((V)("40%")), ((V)("35%")), ((V)("70%")), Arr(Arr(((V)(0D)), ((V)("#7fb0ff"))), Arr(((V)(1D)), ((V)("#2a5ccc")))))), Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_688).S("ball").End())), ((V)("35%")), ((V)("30%")), ((V)("70%")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(1D)), ((V)("#e8dcc8"))))));
paddle_692 = Fn((V _arrowThis703, int _argc694, V fill_700, V rot_701, V k_702, V _a699, V[] _rest695) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"rotate(").V(rot_701).S(") scale(").V(k_702).S(")\"><rect x=\"-7\" y=\"-6\" width=\"14\" height=\"40\" rx=\"6\" fill=\"#c98d54\" stroke=\"#4a3a2e\" stroke-width=\"3\"/><rect x=\"-7\" y=\"6\" width=\"14\" height=\"5\" fill=\"#8a5a34\" opacity=\"0.5\"/><ellipse cy=\"-38\" rx=\"30\" ry=\"33\" fill=\"url(#").V(u_688).V(fill_700).S(")\" stroke=\"#4a3a2e\" stroke-width=\"3.5\"/><ellipse cx=\"-9\" cy=\"-50\" rx=\"10\" ry=\"6\" fill=\"#ffffff\" opacity=\"0.3\" transform=\"rotate(-20 -9 -50)\"/></g>").End()));
}, 3, "", true);
b_693 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"-420\" width=\"1400\" height=\"640\" fill=\"url(#").V(u_688).S("sk)\"/>").V(Call(rays_22, V.Undef, ((V)(180D)), ((V)(212D)), ((V)(24D)), ((V)("#ffffff")), ((V)(0.12)))).End());
b_693.V(Call(backdrop_33, V.Undef, ((V)(226D)), Arr(((V)("#2f8a5a")), ((V)("#3fa06a"))), ((V)(0.7)))).S("<path d=\"M-420 222H980V640H-420Z\" fill=\"#e8dcc8\"/>");
{
double i_704 = 0;
i_704 = (-7D);
while (true) {
if (!((i_704 <= 7D))) break;
b_693.S("<path d=\"M").N((180D + (i_704 * 20D))).S(" 222L").N((180D + (i_704 * 90D))).S(" 640\" stroke=\"#d4c6ae\" stroke-width=\"2\"/>");
i_704++;
}
}
InvokeC(Arr(((V)(236D)), ((V)(258D)), ((V)(290D)), ((V)(336D)), ((V)(404D))), "forEach", ref _ic[69], Fn((V _arrowThis713, int _argc706, V y_712, V _a709, V _a710, V _a711, V[] _rest707) => {
b_693.S("<path d=\"M-10 ").V(y_712).S("H370\" stroke=\"#d4c6ae\" stroke-width=\"2\"/>");
return default;
}, 1, "", true));
b_693.S("<ellipse cx=\"196\" cy=\"236\" rx=\"34\" ry=\"7\" fill=\"#3a2a2a\" opacity=\"0.2\"/>").V(Call(stk_27, V.Undef, u_688, ((V)("")), ((V)(196D)), ((V)(240D)), ((V)(104D)), ((V)((-3D))), (false ? V.True : V.False), NewObj(7).Put("armR", ((V)(70D))).Put("hRy", ((V)((-4D)))).Put("lift", ((V)(1D))).Put("sq", ((V)(0.04))).Put("open", ((V)(0.3))).Put("lx", ((V)(0.3))).Put("ly", ((V)(0.4))).V, NewObj(2).Put("at", ((V)("pawR"))).Put("svg", Call(paddle_692, V.Undef, ((V)("pb")), ((V)(30D)), ((V)(0.36)))).V, ((V)("opp"))));
b_693.S("<path d=\"M60 360L64 410M300 360L296 410M104 232L106 262M256 232L254 262\" stroke=\"#3a3a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/>");
b_693.S("<path d=\"M24 352L336 352L336 364L24 364Z\" fill=\"#1e3e8a\"/><path d=\"M24 352L336 352L268 226L92 226Z\" fill=\"url(#").V(u_688).S("tb)\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/><path d=\"M180 352L180 226\" stroke=\"#ffffff\" stroke-width=\"2.5\"/>");
b_693.S("<path d=\"M62 280H298\" stroke=\"#1a2a5a\" stroke-width=\"3\" opacity=\"0.35\"/><path d=\"M58 258L302 258L302 282L58 282Z\" fill=\"#ffffff\" opacity=\"0.3\"/><g stroke=\"#ffffff\" stroke-width=\"1\" opacity=\"0.7\">");
{
double x_714 = 0;
x_714 = 64D;
while (true) {
if (!((x_714 < 302D))) break;
b_693.S("<path d=\"M").N(x_714).S(" 258V282\"/>");
x_714 = (x_714 + 8D);
}
}
b_693.S("</g><path d=\"M54 258H306\" stroke=\"#ffffff\" stroke-width=\"4\"/><path d=\"M56 256V286M304 256V286\" stroke=\"#2a2a3a\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
b_693.S("<path d=\"M206 214Q194 250 176 318L168 300Q156 262 150 236\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-dasharray=\"1 10\" stroke-linecap=\"round\" opacity=\"0.95\"/><ellipse cx=\"174\" cy=\"318\" rx=\"11\" ry=\"3.5\" fill=\"#ffffff\" opacity=\"0.6\"/>");
b_693.V(Call(speed_25, V.Undef, ((V)(150D)), ((V)(232D)), ((V)(1.85)), ((V)(3D)), ((V)(30D)), ((V)("#ffffff")), ((V)(0.8)))).S("<circle cx=\"150\" cy=\"228\" r=\"10\" fill=\"url(#").V(u_688).S("ball)\" stroke=\"#c8b898\" stroke-width=\"1\"/>");
b_693.S("<ellipse cx=\"236\" cy=\"452\" rx=\"74\" ry=\"14\" fill=\"#3a2a2a\" opacity=\"0.2\"/>").V(Call(stk_27, V.Undef, u_688, GetC(c_689, "src", ref _ic[70]), ((V)(236D)), ((V)(456D)), ((V)(200D)), ((V)(3D)), (false ? V.True : V.False), NewObj(5).Put("armR", ((V)(120D))).Put("hRy", ((V)((-8D)))).Put("lift", ((V)(2D))).Put("sq", ((V)((-0.04)))).Put("tilt", ((V)((-3D)))).V, NewObj(2).Put("at", ((V)("pawR"))).Put("svg", Call(paddle_692, V.Undef, ((V)("pd")), ((V)((-26D))), ((V)(0.8)))).V, V.Null, ((V)(180D))));
b_693.V(Call(badge_30, V.Undef, ((V)(70D)), ((V)(168D)), ((V)(28D)), ((V)("RALLY!")), ((V)((-8D))), ((V)("#ffd84a")), ((V)("#7a3a10")), ((V)(17D))));
b_693.V(Add(Add(Call(spark_23, V.Undef, ((V)(300D)), ((V)(182D)), ((V)(7D))), Call(spark_23, V.Undef, ((V)(46D)), ((V)(236D)), ((V)(5D)))), Call(spark_23, V.Undef, ((V)(118D)), ((V)(200D)), ((V)(5D)))));
return Call(wrap_31, V.Undef, u_688, defs_691, ((V)(JsStrBuf.Begin().S(b_693.Str).V(GetC(L_690, "body", ref _ic[71])).End())));
return default;
}, 2, "pong", false);
YG_16 = GetC(G("window"), "YardGames", ref _ic[72]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[73]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
TAU_17 = (System.Math.PI * 2D);
f_18 = Fn((V _arrowThis722, int _argc716, V v_75, V _a719, V _a720, V _a721, V[] _rest717) => {
return ((V)((Round((ToNum(v_75) * 10D)) / 10D)));
}, 1, "", true);
esc_19 = Fn((V _arrowThis730, int _argc723, V s_729, V _a726, V _a727, V _a728, V[] _rest724) => {
return InvokeC(((V)(ToStrS((s_729.IsNullish ? ((V)("")) : s_729)))), "replace", ref _ic[74], NewRegExp(RX0, "[&<>\"]", "g"), Fn((V _arrowThis738, int _argc731, V c_737, V _a734, V _a735, V _a736, V[] _rest732) => {
return GetK(NewObj(4).Put("&", ((V)("&amp;"))).Put("<", ((V)("&lt;"))).Put(">", ((V)("&gt;"))).Put("\"", ((V)("&quot;"))).V, c_737);
}, 1, "", true));
}, 1, "", true);
lg_20 = Fn((V _arrowThis749, int _argc739, V id_745, V x2_746, V y2_747, V stops_748, V[] _rest740) => {
return ((V)(JsStrBuf.Begin().S("<linearGradient id=\"").V(id_745).S("\" x1=\"0\" y1=\"0\" x2=\"").V(x2_746).S("\" y2=\"").V(y2_747).S("\">").V(InvokeC(InvokeC(stops_748, "map", ref _ic[75], Fn((V _arrowThis763, int _argc750, V _a752, V _a753, V _a754, V _a755, V[] _rest751) => {
V o_758 = default;
V c_760 = default;
V a_762 = default;
{ V _t756 = ListOf(_a752);
{ V _t757 = GetIdx(_t756, 0D);
o_758 = _t757; }
{ V _t759 = GetIdx(_t756, 1D);
c_760 = _t759; }
{ V _t761 = GetIdx(_t756, 2D);
a_762 = _t761; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_758).S("\" stop-color=\"").V(c_760).S("\"").S((!a_762.IsNullish ? JsStrBuf.Begin().S(" stop-opacity=\"").V(a_762).S("\"").End() : "")).S("/>").End()));
}, 1, "", true)), "join", ref _ic[76], ((V)("")))).S("</linearGradient>").End()));
}, 4, "", true);
rg_21 = Fn((V _arrowThis775, int _argc764, V id_770, V cx_771, V cy_772, V r_773, V[] _rest765) => {
V stops_774 = default;
stops_774 = (_argc764 > 4 ? _rest765[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_770).S("\" cx=\"").V(cx_771).S("\" cy=\"").V(cy_772).S("\" r=\"").V(r_773).S("\">").V(InvokeC(InvokeC(stops_774, "map", ref _ic[77], Fn((V _arrowThis789, int _argc776, V _a778, V _a779, V _a780, V _a781, V[] _rest777) => {
V o_784 = default;
V c_786 = default;
V a_788 = default;
{ V _t782 = ListOf(_a778);
{ V _t783 = GetIdx(_t782, 0D);
o_784 = _t783; }
{ V _t785 = GetIdx(_t782, 1D);
c_786 = _t785; }
{ V _t787 = GetIdx(_t782, 2D);
a_788 = _t787; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_784).S("\" stop-color=\"").V(c_786).S("\"").S((!a_788.IsNullish ? JsStrBuf.Begin().S(" stop-opacity=\"").V(a_788).S("\"").End() : "")).S("/>").End()));
}, 1, "", true)), "join", ref _ic[78], ((V)("")))).S("</radialGradient>").End()));
}, 5, "", true);
rays_22 = Fn((V _arrowThis802, int _argc790, V cx_796, V cy_797, V n_798, V col_799, V[] _rest791) => {
JsStrBuf d_803 = null;
V op_800 = default;
V a0_801 = default;
op_800 = (_argc790 > 4 ? _rest791[0] : V.Undef);
a0_801 = (_argc790 > 5 ? _rest791[1] : V.Undef);
d_803 = JsStrBuf.Local("");
{
double i_804 = 0;
i_804 = 0D;
while (true) {
if (!(Lt(((V)(i_804)), n_798))) break;
V a_806 = default;
V b_807 = default;
a_806 = Add((a0_801 is var _t808 && Truthy(_t808) ? _t808 : ((V)(0D))), ((V)(((i_804 / ToNum(n_798)) * TAU_17))));
b_807 = Add(a_806, ((V)(((TAU_17 / ToNum(n_798)) / 2D))));
d_803.S("M").V(cx_796).S(" ").V(cy_797).S("L").N(H74(ToNum(Add(cx_796, ((V)((FdLibm.Cos(ToNum(a_806)) * 1100D))))))).S(" ").N(H74(ToNum(Add(cy_797, ((V)((FdLibm.Sin(ToNum(a_806)) * 1100D))))))).S("L").N(H74(ToNum(Add(cx_796, ((V)((FdLibm.Cos(ToNum(b_807)) * 1100D))))))).S(" ").N(H74(ToNum(Add(cy_797, ((V)((FdLibm.Sin(ToNum(b_807)) * 1100D))))))).S("Z");
i_804++;
}
}
return ((V)(JsStrBuf.Begin().S("<path d=\"").S(d_803.Str).S("\" fill=\"").V(col_799).S("\" opacity=\"").V(op_800).S("\"/>").End()));
return default;
}, 6, "", true);
spark_23 = Fn((V _arrowThis820, int _argc809, V x_815, V y_816, V r_817, V col_818, V[] _rest810) => {
V op_819 = default;
op_819 = (_argc809 > 4 ? _rest810[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path transform=\"translate(").N(H74(ToNum(x_815))).S(" ").N(H74(ToNum(y_816))).S(") scale(").V(r_817).S(")\" d=\"M0 -1C0.13 -0.3 0.3 -0.13 1 0C0.3 0.13 0.13 0.3 0 1C-0.13 0.3 -0.3 0.13 -1 0C-0.3 -0.13 -0.13 -0.3 0 -1Z\" fill=\"").V((col_818 is var _t821 && Truthy(_t821) ? _t821 : ((V)("#ffffff")))).S("\"").S((!op_819.IsNullish ? JsStrBuf.Begin().S(" opacity=\"").V(op_819).S("\"").End() : "")).S("/>").End()));
}, 5, "", true);
cloud_24 = Fn((V _arrowThis832, int _argc822, V x_828, V y_829, V k_830, V op_831, V[] _rest823) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_828).S(" ").V(y_829).S(") scale(").V(k_830).S(")\" fill=\"#ffffff\" opacity=\"").V((op_831 is var _t833 && Truthy(_t833) ? _t833 : ((V)(0.95)))).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 4, "", true);
speed_25 = Fn((V _arrowThis847, int _argc834, V x_840, V y_841, V ang_842, V n_843, V[] _rest835) => {
JsStrBuf s_848 = null;
double ca_849 = 0;
double sa_850 = 0;
V len_844 = default;
V col_845 = default;
V op_846 = default;
len_844 = (_argc834 > 4 ? _rest835[0] : V.Undef);
col_845 = (_argc834 > 5 ? _rest835[1] : V.Undef);
op_846 = (_argc834 > 6 ? _rest835[2] : V.Undef);
s_848 = JsStrBuf.Local("");
ca_849 = FdLibm.Cos(ToNum(ang_842));
sa_850 = FdLibm.Sin(ToNum(ang_842));
{
double i_851 = 0;
i_851 = 0D;
while (true) {
if (!(Lt(((V)(i_851)), n_843))) break;
double o_853 = 0;
double l_854 = 0;
double bx_855 = 0;
double by_856 = 0;
o_853 = ((i_851 - ((ToNum(n_843) - 1D) / 2D)) * 11D);
l_854 = (ToNum(len_844) * (0.6 + ((0.4 * ((i_851 * 37D) % 10D)) / 10D)));
bx_855 = ((ToNum(x_840) - (sa_850 * o_853)) - (ca_849 * (14D + ((i_851 % 2D) * 8D))));
by_856 = (ToNum(Add(y_841, ((V)((ca_849 * o_853))))) - (sa_850 * (14D + ((i_851 % 2D) * 8D))));
s_848.S("<path d=\"M").N(H74(bx_855)).S(" ").N(H74(by_856)).S("L").N(H74((bx_855 - (ca_849 * l_854)))).S(" ").N(H74((by_856 - (sa_850 * l_854)))).S("\" stroke=\"").V((col_845 is var _t857 && Truthy(_t857) ? _t857 : ((V)("#ffffff")))).S("\" stroke-width=\"").N((NumTruthy((i_851 % 2D)) ? 3D : 4.5)).S("\" stroke-linecap=\"round\" opacity=\"").V((op_846 is var _t858 && Truthy(_t858) ? _t858 : ((V)(0.8)))).S("\"/>");
i_851++;
}
}
return ((V)(s_848.Str));
return default;
}, 7, "", true);
stk_27 = Fn((V _arrowThis876, int _argc859, V u_865, V src_866, V x_867, V y_868, V[] _rest860) => {
V w_869 = default;
V rot_870 = default;
V flip_871 = default;
V pose_872 = default;
V prop_873 = default;
V who_874 = default;
V yaw_875 = default;
w_869 = (_argc859 > 4 ? _rest860[0] : V.Undef);
rot_870 = (_argc859 > 5 ? _rest860[1] : V.Undef);
flip_871 = (_argc859 > 6 ? _rest860[2] : V.Undef);
pose_872 = (_argc859 > 7 ? _rest860[3] : V.Undef);
prop_873 = (_argc859 > 8 ? _rest860[4] : V.Undef);
who_874 = (_argc859 > 9 ? _rest860[5] : V.Undef);
yaw_875 = (_argc859 > 10 ? _rest860[6] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H74(ToNum(x_867))).S(" ").N(H74(ToNum(y_868))).S(") rotate(").V((rot_870 is var _t877 && Truthy(_t877) ? _t877 : ((V)(0D)))).S(")").S((Truthy(flip_871) ? " scale(-1 1)" : "")).S("\"><g class=\"ygp-cr\" style=\"opacity:0;transition:opacity .25s ease\" data-w=\"").V(w_869).S("\" data-src=\"").V(Call(esc_19, V.Undef, src_866)).S("\"").S((Truthy(pose_872) ? JsStrBuf.Begin().S(" data-pose=\"").V(Call(esc_19, V.Undef, InvokeC(G("JSON"), "stringify", ref _ic[79], pose_872))).S("\"").End() : "")).S((Truthy(who_874) ? JsStrBuf.Begin().S(" data-who=\"").V(who_874).S("\"").End() : "")).S((Truthy(yaw_875) ? JsStrBuf.Begin().S(" data-yaw=\"").V(yaw_875).S("\"").End() : "")).S("></g>").S((Truthy(prop_873) ? JsStrBuf.Begin().S("<g class=\"ygp-prop\" data-at=\"").V(GetC(prop_873, "at", ref _ic[80])).S("\" style=\"opacity:0;transition:opacity .25s ease\">").V(GetC(prop_873, "svg", ref _ic[81])).S("</g>").End() : "")).S("</g>").End()));
}, 11, "", true);
POOL_28 = Arr(((V)("biscuit")), ((V)("pip")), ((V)("mallow")), ((V)("nimbo")), ((V)("ribbit")), ((V)("bao")), ((V)("mittens")), ((V)("sealy")), ((V)("frybo")), ((V)("poppy")));
Set(YG_16, "posterRig", Fn((V _self878, int _argc879, V el_885, V key0_886, V o_887, V _a884, V[] _rest880) => {
V R_888 = default;
V SQ_889 = default;
V pool_890 = default;
V opp_891 = default;
if (_self878.IsNullish) _self878 = GlobalV;
R_888 = GetC(G("window"), "RiveRig", ref _ic[82]);
o_887 = (o_887 is var _t892 && Truthy(_t892) ? _t892 : NewObj(0).V);
SQ_889 = GetC(G("window"), "SquishSquad", ref _ic[83]);
pool_890 = (Truthy((SQ_889 is var _t911 && !Truthy(_t911) ? _t911 : GetC(SQ_889, "ROSTER", ref _ic[91]))) ? InvokeC(InvokeC(GetC(SQ_889, "ROSTER", ref _ic[88]), "filter", ref _ic[89], Fn((V _arrowThis908, int _argc901, V c_907, V _a904, V _a905, V _a906, V[] _rest902) => {
return (c_907 is var _t910 && !Truthy(_t910) ? _t910 : InvokeC((GetC(YG_16, "SETS", ref _ic[86]) is var _t909 && Truthy(_t909) ? _t909 : Arr(((V)("snack")), ((V)("fruit")), ((V)("pet")))), "includes", ref _ic[87], GetC(c_907, "set", ref _ic[85])));
}, 1, "", true)), "map", ref _ic[90], Fn((V _arrowThis900, int _argc893, V c_899, V _a896, V _a897, V _a898, V[] _rest894) => {
return GetC(c_899, "key", ref _ic[84]);
}, 1, "", true)) : POOL_28);
opp_891 = (GetC(o_887, "opp", ref _ic[92]) is var _t928 && Truthy(_t928) ? _t928 : Call(Fn((V _arrowThis927, int _argc920, V L_926, V _a923, V _a924, V _a925, V[] _rest921) => {
return GetIdx(L_926, System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[94])) * ToNum(GetC(L_926, "length", ref _ic[95])))));
}, 1, "", true), V.Undef, InvokeC(pool_890, "filter", ref _ic[93], Fn((V _arrowThis919, int _argc912, V k_918, V _a915, V _a916, V _a917, V[] _rest913) => {
return (!SEq(k_918, key0_886) ? V.True : V.False);
}, 1, "", true))));
InvokeC(InvokeC(el_885, "querySelectorAll", ref _ic[160], ((V)(".ygp-cr"))), "forEach", ref _ic[161], Fn((V _arrowThis936, int _argc929, V g_935, V _a932, V _a933, V _a934, V[] _rest930) => {
double w_937 = 0;
V key_938 = default;
V flatSrc_939 = default;
V flat_940 = default;
V host_941 = default;
V C_942 = default;
V I_943 = default;
V svg_944 = default;
V prop_945 = default;
V hold_946 = default;
V t0_947 = default;
V end_948 = default;
V wait_949 = default;
w_937 = ToNum(GetC(GetC(g_935, "dataset", ref _ic[96]), "w", ref _ic[97]));
key_938 = (SEqS(GetC(GetC(g_935, "dataset", ref _ic[98]), "who", ref _ic[99]), "opp") ? opp_891 : key0_886);
flatSrc_939 = (SEqS(GetC(GetC(g_935, "dataset", ref _ic[102]), "who", ref _ic[103]), "opp") ? ((V)("")) : GetC(GetC(g_935, "dataset", ref _ic[100]), "src", ref _ic[101]));
flat_940 = Fn((V _arrowThis956, int _argc950, V _a952, V _a953, V _a954, V _a955, V[] _rest951) => {
if (!(Truthy(flatSrc_939))) {
return default;
}
if (!(Truthy(InvokeC(g_935, "querySelector", ref _ic[104], ((V)("image")))))) {
InvokeC(g_935, "insertAdjacentHTML", ref _ic[105], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<image href=\"").V(Call(esc_19, V.Undef, flatSrc_939)).S("\" x=\"").N(H74(((-w_937) / 2D))).S("\" y=\"").N(H74(((-w_937) * 0.95))).S("\" width=\"").N(w_937).S("\" height=\"").N(w_937).S("\" preserveAspectRatio=\"xMidYMax meet\"/>").End())));
}
Set(GetC(g_935, "style", ref _ic[106]), "opacity", ((V)(1D)));
return default;
}, 0, "", true);
if (((!(Truthy(R_888)) || !(Truthy(GetC(R_888, "mount", ref _ic[107])))) || !(Truthy(key_938)))) {
return Call(flat_940, V.Undef);
}
host_941 = InvokeC(G("document"), "createElement", ref _ic[108], ((V)("div")));
Set(GetC(host_941, "style", ref _ic[109]), "cssText", ((V)(JsStrBuf.Begin().S("position:fixed;left:-5000px;top:0;width:").N(w_937).S("px;height:").N(w_937).S("px;pointer-events:none;").End())));
InvokeC(GetC(G("document"), "body", ref _ic[110]), "appendChild", ref _ic[111], host_941);
C_942 = V.Null;
try {
C_942 = InvokeC(R_888, "mount", ref _ic[112], host_941, key_938, NewObj(2).Put("fidgets", (false ? V.True : V.False)).Put("look", ((V)(3D))).V);
} catch (System.Exception _ex957) {
V e_958 = default;
e_958 = Caught(_ex957);
InvokeC(host_941, "remove", ref _ic[113]);
return Call(flat_940, V.Undef);
}
I_943 = (C_942 is var _t959 && !Truthy(_t959) ? _t959 : GetC(C_942, "_I", ref _ic[114]));
svg_944 = InvokeC(host_941, "querySelector", ref _ic[115], ((V)("svg")));
if ((!(Truthy(I_943)) || !(Truthy(svg_944)))) {
try {
if (Truthy(C_942)) {
InvokeC(C_942, "destroy", ref _ic[116]);
}
} catch (System.Exception _ex960) {
V e_961 = default;
e_961 = Caught(_ex960);

}
InvokeC(host_941, "remove", ref _ic[117]);
return Call(flat_940, V.Undef);
}
Set(I_943, "fidgets", (false ? V.True : V.False));
Set(I_943, "ptr", V.Null);
Set(I_943, "blinkAt", ((V)(1000000000000000D)));
Set(I_943, "glAt", ((V)(1000000000000000D)));
Set(I_943, "blinkT", ((V)((-1000000000D))));
if (Truthy(GetC(GetC(g_935, "dataset", ref _ic[118]), "pose", ref _ic[119]))) {
try {
Set(I_943, "ext", InvokeC(G("JSON"), "parse", ref _ic[122], GetC(GetC(g_935, "dataset", ref _ic[120]), "pose", ref _ic[121])));
} catch (System.Exception _ex962) {
V e_963 = default;
e_963 = Caught(_ex962);

}
}
if (Truthy(GetC(GetC(g_935, "dataset", ref _ic[123]), "yaw", ref _ic[124]))) {
Set(I_943, "spinOff", ((V)(ToNum(GetC(GetC(g_935, "dataset", ref _ic[125]), "yaw", ref _ic[126])))));
}
if (Truthy(GetC(I_943, "shadow", ref _ic[127]))) {
Set(GetC(GetC(I_943, "shadow", ref _ic[128]), "style", ref _ic[129]), "display", ((V)("none")));
}
InvokeC(svg_944, "setAttribute", ref _ic[130], ((V)("style")), ((V)("overflow:visible")));
InvokeC(svg_944, "setAttribute", ref _ic[131], ((V)("x")), ((V)(H74(((-w_937) / 2D)))));
InvokeC(svg_944, "setAttribute", ref _ic[132], ((V)("y")), ((V)(H74(((-w_937) * 0.93)))));
InvokeC(svg_944, "setAttribute", ref _ic[133], ((V)("width")), ((V)(w_937)));
InvokeC(svg_944, "setAttribute", ref _ic[134], ((V)("height")), ((V)(w_937)));
InvokeC(g_935, "appendChild", ref _ic[135], svg_944);
prop_945 = (GetC(g_935, "parentNode", ref _ic[136]) is var _t973 && !Truthy(_t973) ? _t973 : InvokeC(new ArrBuilder().Spread(GetC(GetC(g_935, "parentNode", ref _ic[140]), "children", ref _ic[141])).V, "find", ref _ic[142], Fn((V _arrowThis971, int _argc964, V e_970, V _a967, V _a968, V _a969, V[] _rest965) => {
return (GetC(e_970, "classList", ref _ic[137]) is var _t972 && !Truthy(_t972) ? _t972 : InvokeC(GetC(e_970, "classList", ref _ic[138]), "contains", ref _ic[139], ((V)("ygp-prop"))));
}, 1, "", true)));
hold_946 = Fn((V _arrowThis980, int _argc974, V _a976, V _a977, V _a978, V _a979, V[] _rest975) => {
V p_981 = default;
if (!(Truthy(prop_945))) {
return default;
}
p_981 = (GetC(I_943, "W", ref _ic[143]) is var _t982 && !Truthy(_t982) ? _t982 : GetK(GetC(I_943, "W", ref _ic[144]), GetC(GetC(prop_945, "dataset", ref _ic[145]), "at", ref _ic[146])));
if (Truthy(p_981)) {
InvokeC(prop_945, "setAttribute", ref _ic[147], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H74((((-w_937) / 2D) + ((ToNum(GetIdx(p_981, 0D)) * w_937) / 100D)))).S(" ").N(H74((((-w_937) * 0.93) + ((ToNum(GetIdx(p_981, 1D)) * w_937) / 100D)))).S(")").End())));
}
Set(GetC(prop_945, "style", ref _ic[148]), "opacity", ((V)(1D)));
return default;
}, 0, "", true);
t0_947 = InvokeC(G("performance"), "now", ref _ic[149]);
end_948 = Fn((V _arrowThis990, int _argc983, V still_989, V _a986, V _a987, V _a988, V[] _rest984) => {
if (Truthy(still_989)) {
Call(hold_946, V.Undef);
} else {
if (Truthy(prop_945)) {
InvokeC(prop_945, "remove", ref _ic[150]);
}
}
try {
InvokeC(C_942, "destroy", ref _ic[151]);
} catch (System.Exception _ex991) {
V e_992 = default;
e_992 = Caught(_ex991);

}
InvokeC(host_941, "remove", ref _ic[152]);
if (!(Truthy(still_989))) {
InvokeC(svg_944, "remove", ref _ic[153]);
Call(flat_940, V.Undef);
}
return default;
}, 1, "", true);
wait_949 = Fn((V _arrowThis999, int _argc993, V _a995, V _a996, V _a997, V _a998, V[] _rest994) => {
double t_1000 = 0;
t_1000 = (ToNum(InvokeC(G("performance"), "now", ref _ic[154])) - ToNum(t0_947));
if (!(Truthy(GetC(g_935, "isConnected", ref _ic[155])))) {
return Call(end_948, V.Undef, (true ? V.True : V.False));
}
if (Truthy((GetC(I_943, "generic", ref _ic[156]) is var _t1001 && !Truthy(_t1001) ? _t1001 : (!(Truthy(GetC(I_943, "ready", ref _ic[157]))) ? V.True : V.False)))) {
if ((t_1000 > 8000D)) {
return Call(end_948, V.Undef, (false ? V.True : V.False));
}
return Call(G("requestAnimationFrame"), V.Undef, wait_949);
}
if (Truthy(GetC(I_943, "err", ref _ic[158]))) {
return Call(end_948, V.Undef, (false ? V.True : V.False));
}
Set(I_943, "blinkAt", ((V)(1000000000000000D)));
Set(I_943, "blinkT", ((V)((-1000000000D))));
if ((t_1000 > 250D)) {
Set(GetC(g_935, "style", ref _ic[159]), "opacity", ((V)(1D)));
Call(hold_946, V.Undef);
}
if ((t_1000 < 900D)) {
return Call(G("requestAnimationFrame"), V.Undef, wait_949);
}
Call(end_948, V.Undef, (true ? V.True : V.False));
return default;
}, 0, "", true);
Call(G("requestAnimationFrame"), V.Undef, wait_949);
return default;
}, 1, "", true));
return default;
}, 3, "", false));
STK_29 = Fn((V _arrowThis1009, int _argc1002, V u_1008, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
return ((V)(JsStrBuf.Begin().S("<filter id=\"").V(u_1008).S("stk\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"145%\" color-interpolation-filters=\"sRGB\"><feMorphology in=\"SourceAlpha\" operator=\"dilate\" radius=\"3.4\" result=\"d\"/><feFlood flood-color=\"#ffffff\"/><feComposite in2=\"d\" operator=\"in\" result=\"w\"/>").S("<feGaussianBlur in=\"d\" stdDeviation=\"4\"/><feOffset dy=\"6\" result=\"b\"/><feFlood flood-color=\"#2a1048\" flood-opacity=\"0.32\"/><feComposite in2=\"b\" operator=\"in\" result=\"sh\"/><feMerge><feMergeNode in=\"sh\"/><feMergeNode in=\"w\"/><feMergeNode in=\"SourceGraphic\"/></feMerge></filter>").S("<filter id=\"").V(u_1008).S("soft\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"5\"/></filter>").End()));
}, 1, "", true);
wrap_31 = Fn((V _arrowThis1019, int _argc1010, V u_1016, V defs_1017, V body_1018, V _a1015, V[] _rest1011) => {
return ((V)(JsStrBuf.Begin().S("<svg viewBox=\"-40 16 780 360\" preserveAspectRatio=\"xMidYMid slice\" aria-hidden=\"true\"><defs>").V(Call(STK_29, V.Undef, u_1016)).V(Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_1016).S("vig").End())), ((V)("40%")), ((V)("45%")), ((V)("80%")), Arr(Arr(((V)(0.6)), ((V)("#000000")), ((V)(0D))), Arr(((V)(1D)), ((V)("#1a0830")), ((V)(0.26)))))).V(defs_1017).S("</defs>").V(body_1018).S("<rect x=\"-40\" y=\"16\" width=\"780\" height=\"360\" fill=\"url(#").V(u_1016).S("vig)\" pointer-events=\"none\"/></svg>").End()));
}, 3, "", true);
wrapL_32 = Fn((V _arrowThis1029, int _argc1020, V u_1026, V defs_1027, V body_1028, V _a1025, V[] _rest1021) => {
return ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 780 360\" preserveAspectRatio=\"xMidYMid slice\" aria-hidden=\"true\"><defs>").V(Call(STK_29, V.Undef, u_1026)).V(Call(rg_21, V.Undef, ((V)(JsStrBuf.Begin().V(u_1026).S("vig").End())), ((V)("40%")), ((V)("45%")), ((V)("80%")), Arr(Arr(((V)(0.6)), ((V)("#000000")), ((V)(0D))), Arr(((V)(1D)), ((V)("#1a0830")), ((V)(0.26)))))).V(defs_1027).S("</defs>").V(body_1028).S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_1026).S("vig)\" pointer-events=\"none\"/></svg>").End()));
}, 3, "", true);
Set(YG_16, "POSTER", Object_assign((GetC(YG_16, "POSTER", ref _ic[162]) is var _t1030 && Truthy(_t1030) ? _t1030 : NewObj(0).V), NewObj(7).Put("hoop", hoop_34).Put("soccer", soccer_35).Put("hop", hop_36).Put("tramp", tramp_37).Put("slide", slide_38).Put("corn", corn_39).Put("pong", pong_40).V));
Set(YG_16, "POSTER_KIT", NewObj(14).Put("TAU", ((V)(TAU_17))).Put("f", f_18).Put("esc", esc_19).Put("lg", lg_20).Put("rg", rg_21).Put("rays", rays_22).Put("spark", spark_23).Put("cloud", cloud_24).Put("speed", speed_25).Put("logo", logo_26).Put("stk", stk_27).Put("wrapL", wrapL_32).Put("badge", badge_30).Put("backdrop", backdrop_33).V);
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
