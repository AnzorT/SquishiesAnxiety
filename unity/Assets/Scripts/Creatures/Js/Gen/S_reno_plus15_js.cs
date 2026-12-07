// reno-plus15.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus15_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(47);
_mc = NewMC(37);
_sh = new Shape[50];
_ln = new string[][] {
new string[] { "mat", "tpat", "gl", "olw", "olo", "olc", "edge" },
new string[] { "mat", "pat", "olw", "olo" },
new string[] { "w", "d", "build" },
new string[] { "f", "t", "r" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "f", "t", "r" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "f", "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "f", "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "f", "t", "r", "l" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "mount", "elev", "act", "use" },
new string[] { "scr", "r", "emit", "noOut", "op" },
new string[] { "c", "w", "h", "d", "r", "col" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "mat" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "mount", "elev", "act", "use" },
new string[] { "scr", "r", "emit", "noOut", "op" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "f", "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "MOV-006", "MOV-010", "MOV-062", "MOV-082" },
new string[] { "DEF15", "cone", "curve", "box3", "cyl3" }
};
Call(Named(boot_46 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc103 = _mc;
IC[] _ic39 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V shade_11 = default;
V slab_12 = default;
V N_13 = default;
V H_14 = default;
V cam_15 = default;
V FR_16 = default;
V an_17 = default;
V at_18 = default;
V SPL_19 = default;
V f1_20 = default;
V n4_21 = default;
V rep_22 = default;
V P2_23 = default;
V FONT_24 = default;
V shadow_25 = default;
V isPlay_26 = default;
V yawA_27 = default;
V DEF11_28 = default;
V ext_29 = default;
V zsort_30 = default;
V WD_31 = default;
V box3_32 = default;
V cyl3_33 = default;
V DEF15_34 = default;
V HAND_35 = default;
V cone_36 = default;
V curve_37 = default;
V edit14_38 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic39[0]), "RenoDraw", ref _ic39[1]);
X_9 = GetC(GV("window", ref _ic39[2]), "House3D", ref _ic39[3]);
if (!(Truthy(((((((RD_8 is var _t40 && !Truthy(_t40) ? _t40 : GetC(RD_8, "PLUS14", ref _ic39[4])) is var _t41 && !Truthy(_t41) ? _t41 : GetC(RD_8, "H12", ref _ic39[5])) is var _t42 && !Truthy(_t42) ? _t42 : GetC(RD_8, "H11", ref _ic39[6])) is var _t43 && !Truthy(_t43) ? _t43 : GetC(RD_8, "H10", ref _ic39[7])) is var _t44 && !Truthy(_t44) ? _t44 : X_9) is var _t45 && !Truthy(_t45) ? _t45 : GetC(X_9, "K", ref _ic39[8]))))) {
Call(GV("setTimeout", ref _ic39[9]), V.Undef, boot_46.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS15", ref _ic39[10]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic39[11]);
shade_11 = GetC(K_10, "shade", ref _ic39[12]);
slab_12 = GetC(K_10, "slab", ref _ic39[13]);
N_13 = GetC(RD_8, "N", ref _ic39[14]);
H_14 = GetC(RD_8, "H10", ref _ic39[15]);
{ V _t47 = H_14;
if (_t47.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t47));
{ V _t48 = Get(_t47, "cam");
cam_15 = _t48; }
{ V _t49 = Get(_t47, "FR");
FR_16 = _t49; }
{ V _t50 = Get(_t47, "an");
an_17 = _t50; }
{ V _t51 = Get(_t47, "at");
at_18 = _t51; }
{ V _t52 = Get(_t47, "SPL");
SPL_19 = _t52; }
{ V _t53 = Get(_t47, "f1");
f1_20 = _t53; }
{ V _t54 = Get(_t47, "n4");
n4_21 = _t54; }
{ V _t55 = Get(_t47, "rep");
rep_22 = _t55; }
{ V _t56 = Get(_t47, "P2");
P2_23 = _t56; }
{ V _t57 = Get(_t47, "FONT");
FONT_24 = _t57; }
{ V _t58 = Get(_t47, "shadow");
shadow_25 = _t58; }
{ V _t59 = Get(_t47, "isPlay");
isPlay_26 = _t59; }
{ V _t60 = Get(_t47, "yawA");
yawA_27 = _t60; } }
{ V _t61 = GetC(RD_8, "H11", ref _ic39[16]);
if (_t61.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t61));
{ V _t62 = Get(_t61, "DEF11");
DEF11_28 = _t62; }
{ V _t63 = Get(_t61, "ext");
ext_29 = _t63; }
{ V _t64 = Get(_t61, "zsort");
zsort_30 = _t64; } }
{ V _t65 = GetC(RD_8, "H12", ref _ic39[17]);
if (_t65.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t65));
{ V _t66 = Get(_t65, "WD");
WD_31 = _t66; } }
box3_32 = Fn((V _arrowThis75, int _argc67, V C_73, V o_74, V _a71, V _a72, V[] _rest68) => {
MC[] _mc77 = _mc;
IC[] _ic76 = _ic;
return InvokeC(H_14, "box3", ref _mc77[0], C_73, Object_assign(NewObj(0).V, o_74, Lit(ref _sh[0], _ln[0], V.Null, V.Null, ((V)((Truthy(GetC(o_74, "gl", ref _ic76[19])) ? Min(ToNum(GetC(o_74, "gl", ref _ic76[18])), 0.2) : 0D))), ((V)(1D)), ((V)(0.95)), Call(shade_11, V.Undef, GetC(o_74, "col", ref _ic76[20]), ((V)(0.32))), ((V)(0.5)))));
}, 2, "", true);
cyl3_33 = Fn((V _arrowThis90, int _argc78, V C_84, V a_85, V b_86, V r_87, V[] _rest79) => {
IC[] _ic92 = _ic;
V col_88 = default;
V o_89 = default;
col_88 = (_argc78 > 4 ? _rest79[0] : V.Undef);
o_89 = (_argc78 > 5 ? _rest79[1] : V.Undef);
return Invoke(H_14, "cyl3", C_84, a_85, b_86, r_87, col_88, Object_assign(NewObj(0).V, (o_89 is var _t91 && Truthy(_t91) ? _t91 : NewObj(0).V), Lit(ref _sh[1], _ln[1], ((V)((Truthy((o_89 is var _t93 && !Truthy(_t93) ? _t93 : (SEqS(GetC(o_89, "mat", ref _ic92[21]), "gloss") ? V.True : V.False))) ? "gloss" : "plastic"))), V.Null, ((V)(0.8)), ((V)(0.95)))));
}, 6, "", true);
DEF15_34 = ((V)(JsStrBuf.Begin().V(DEF11_28).S("<radialGradient id=\"p15cn\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#7a6e60\"/><stop offset=\"1\" stop-color=\"#2a241e\"/></radialGradient>").S("<radialGradient id=\"p15lens\" cx=\"40%\" cy=\"36%\" r=\"65%\"><stop offset=\"0\" stop-color=\"#6a74c8\"/><stop offset=\"0.5\" stop-color=\"#1d2246\"/><stop offset=\"1\" stop-color=\"#06070c\"/></radialGradient>").S("<radialGradient id=\"p15glow\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#dff0ff\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#bfe0ff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"p15scr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfdfb\"/><stop offset=\"0.6\" stop-color=\"#f2f2ed\"/><stop offset=\"1\" stop-color=\"#e2e2dc\"/></linearGradient>").S("<linearGradient id=\"p15shn\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"p15gls\" x1=\"0\" y1=\"0\" x2=\"0.4\" y2=\"1\"><stop offset=\"0\" stop-color=\"#262a40\"/><stop offset=\"0.5\" stop-color=\"#0d0e18\"/><stop offset=\"1\" stop-color=\"#05060a\"/></linearGradient>").S("<linearGradient id=\"p15bm\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0\"/></linearGradient>").S("<pattern id=\"p15px\" width=\"2.4\" height=\"2.4\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.1H2.4M0.1 0V2.4\" stroke=\"#000000\" stroke-opacity=\"0.35\" stroke-width=\"0.25\"/></pattern>").V(InvokeC(InvokeC(Arr(((V)("#3fd0ff")), ((V)("#9a5bff")), ((V)("#ff5fb4")), ((V)("#5bffc8"))), "map", ref _mc103[1], Fn((V _arrowThis102, int _argc94, V c_100, V i_101, V _a98, V _a99, V[] _rest95) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"p15o").V(i_101).S("\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"").V(c_100).S("\" stop-opacity=\"1\"/><stop offset=\"0.55\" stop-color=\"").V(c_100).S("\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-color=\"").V(c_100).S("\" stop-opacity=\"0\"/></radialGradient>").End()));
}, 2, "", true)), "join", ref _mc103[2], ((V)("")))).S("<radialGradient id=\"p15em\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#3fd0ff\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#3fd0ff\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"p15b1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.8\"/></filter><filter id=\"p15b2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"2.4\"/></filter>").S("<filter id=\"p15b3\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"6\"/></filter><filter id=\"p15b4\" x=\"-40%\" y=\"-40%\" width=\"180%\" height=\"180%\"><feGaussianBlur stdDeviation=\"12\"/></filter>").End()));
HAND_35 = ((V)(string.Concat("font-family=\"'Comic Sans MS','Chalkboard SE',cursive\" font-weight=\"700\"", "")));
cone_36 = Fn((V _arrowThis115, int _argc104, V cx_110, V cy_111, V r_112, V on_113, V[] _rest105) => {
V ph_114 = default;
ph_114 = (_argc104 > 4 ? _rest105[0] : V.Undef);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_20, V.Undef, cx_110)), " ", ToStr(Call(f1_20, V.Undef, cy_111)), ")\"><circle r=\"", ToStr(Call(f1_20, V.Undef, r_112)), "\" fill=\"#2b2622\"/><g>", ToStr((Truthy(on_113) ? Call(at_18, V.Undef, ((V)("scale")), ((V)("1;1.12;0.95;1")), ((V)(0.46)), (ph_114 is var _t116 && Truthy(_t116) ? _t116 : ((V)(0D))), Call(SPL_19, V.Undef, ((V)(3D)))) : ((V)("")))), "<circle r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_112) * 0.84))))), "\" fill=\"url(#p15cn)\"/><circle r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_112) * 0.62))))), "\" fill=\"none\" stroke=\"#1c1916\" stroke-opacity=\"0.5\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_112) * 0.08))))), "\"/><circle r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_112) * 0.3))))), "\" fill=\"#1c1916\"/><circle cx=\"", ToStr(Call(f1_20, V.Undef, ((V)(((-ToNum(r_112)) * 0.12))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)(((-ToNum(r_112)) * 0.12))))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_112) * 0.1))))), "\" fill=\"#ffffff\" opacity=\"0.5\"/></g></g>")));
}, 5, "", true);
curve_37 = Fn((V _arrowThis127, int _argc117, V C_123, V P_124, V col_125, V w_126, V[] _rest118) => {
MC[] _mc130 = _mc;
IC[] _ic129 = _ic;
V q_128 = default;
q_128 = InvokeC(P_124, "map", ref _mc130[3], GetC(C_123, "P", ref _ic129[22]));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_23, V.Undef, GetI(q_128, 0))), "C", ToStr(Call(P2_23, V.Undef, GetI(q_128, 1))), " ", ToStr(Call(P2_23, V.Undef, GetI(q_128, 2))), " ", ToStr(Call(P2_23, V.Undef, GetI(q_128, 3))), "\" stroke=\"", ToStr(col_125), "\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(w_126) * ToNum(GetC(C_123, "k", ref _ic129[23]))))))), "\" fill=\"none\" stroke-linecap=\"round\"/>")));
return default;
}, 4, "", true);
SetC(N_13, "vhs15", Fn((V _arrowThis138, int _argc131, V S_137, V _a134, V _a135, V _a136, V[] _rest132) => {
MC[] _mc173 = _mc;
IC[] _ic231 = _ic;
V on_139 = default;
V CB_140 = default;
V DK_141 = default;
V PJ_142 = default;
double BX_143 = 0;
double PX_144 = 0;
double LX_145 = 0;
double LY_146 = 0;
double LZ_147 = 0;
V D_148 = default;
V boxF_149 = default;
V boxT_150 = default;
V boxR_151 = default;
V disp_152 = default;
V deckF_153 = default;
V deckT_154 = default;
V pjF_155 = default;
V pjT_156 = default;
V pjR_157 = default;
on_139 = Call(isPlay_26, V.Undef, S_137);
CB_140 = ((V)("#c9995a"));
DK_141 = ((V)("#3a3b41"));
PJ_142 = ((V)("#e8dec6"));
BX_143 = (-8D);
PX_144 = (BX_143 - 1D);
LX_145 = (PX_144 + 4D);
LY_146 = 26.5;
LZ_147 = 10D;
D_148 = Lit(ref _sh[2], _ln[2], ((V)(70D)), ((V)(34D)), Fn((V _arrowThis164, int _argc158, V _a160, V _a161, V _a162, V _a163, V[] _rest159) => {
return Arr();
}, 0, "build", true));
boxF_149 = ((V)(string.Concat(string.Concat("<rect x=\"18.4\" width=\"3.2\" height=\"14\" fill=\"#e6cf9c\" opacity=\"0.9\"/><path d=\"M4 9.6l2 -2.4 2 2.4M6 7.3v4.4M31 9.6l2 -2.4 2 2.4M33 7.3v4.4\" stroke=\"#5a3e1c\" stroke-width=\"0.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", ""), string.Concat("<g transform=\"rotate(-8 29 4.4)\"><rect x=\"23.2\" y=\"2.4\" width=\"11.6\" height=\"3.8\" rx=\"0.4\" fill=\"none\" stroke=\"#c0392b\" stroke-width=\"0.5\"/><text x=\"29\" y=\"5.25\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"2.4\" fill=\"#c0392b\">FRAGILE</text></g>"))));
boxT_150 = ((V)(string.Concat("<rect x=\"18.4\" width=\"3.2\" height=\"28\" fill=\"#e6cf9c\" opacity=\"0.9\"/><path d=\"M0 14H40\" stroke=\"#8a6334\" stroke-width=\"0.45\"/>", "")));
boxR_151 = ((V)(string.Concat("<path d=\"M4 4H24\" stroke=\"#8a6334\" stroke-width=\"0.4\" stroke-dasharray=\"1.2 0.8\"/><text x=\"14\" y=\"10\" text-anchor=\"middle\" ", ToStr(HAND_35), " font-size=\"2.2\" fill=\"#5a3e1c\">MOVIES</text>")));
disp_152 = ((V)((Truthy(on_139) ? string.Concat("<text x=\"25.8\" y=\"3.95\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"2.4\" fill=\"#7dff9e\">\u25b6 0:12</text>") : string.Concat("<text x=\"25.8\" y=\"3.95\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"2.6\" fill=\"#7dff9e\">12:00<animate attributeName=\"opacity\" values=\"1;0\" dur=\"1.1s\" calcMode=\"discrete\" repeatCount=\"indefinite\"/></text>"))));
deckF_153 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"2.4\" y=\"1.2\" width=\"15\" height=\"3.5\" rx=\"0.5\" fill=\"#141418\"/><path d=\"M2.9 2H16.9\" stroke=\"#5a5b63\" stroke-width=\"0.4\"/>", "")).S(string.Concat("<rect x=\"20\" y=\"1.1\" width=\"11.6\" height=\"3.7\" rx=\"0.5\" fill=\"#0b1310\"/>", ToStr(disp_152))).V(InvokeC(Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis172, int _argc165, V i_171, V _a168, V _a169, V _a170, V[] _rest166) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_20, V.Undef, ((V)((2.6 + (ToNum(i_171) * 3D)))))), "\" y=\"5.35\" width=\"2.4\" height=\"0.9\" rx=\"0.3\" fill=\"#9a9ca4\"/>")));
}, 1, "", true)), "join", ref _mc173[4], ((V)("")))).S(string.Concat("<circle cx=\"18.6\" cy=\"5.8\" r=\"0.55\" fill=\"#d03a30\"/>", "")).S(string.Concat("<text x=\"33.4\" y=\"6.35\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"1.4\" fill=\"#b9bcc4\">VHS</text><circle cx=\"33.4\" cy=\"2.6\" r=\"0.6\" fill=\"", (Truthy(on_139) ? "#5dff7a" : "#ff5a4a"), "\"/>")).End()));
deckT_154 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_22, V.Undef, ((V)(8D)), Fn((V _arrowThis181, int _argc174, V i_180, V _a177, V _a178, V _a179, V[] _rest175) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_20, V.Undef, ((V)((20D + (ToNum(i_180) * 1.6)))))), "\" y=\"3\" width=\"0.8\" height=\"7\" rx=\"0.4\" fill=\"#000000\" fill-opacity=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc173[5], ((V)("")))).S(string.Concat("<path d=\"M2 21H34\" stroke=\"#55565e\" stroke-width=\"0.4\"/>", "")).End()));
pjF_155 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis189, int _argc182, V i_188, V _a185, V _a186, V _a187, V[] _rest183) => {
return ((V)(string.Concat("<rect x=\"1.6\" y=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.8 + (ToNum(i_188) * 1.5)))))), "\" width=\"6.4\" height=\"0.75\" rx=\"0.35\" fill=\"#8a826e\"/>")));
}, 1, "", true)), "join", ref _mc173[6], ((V)("")))).S(string.Concat("<text x=\"4.8\" y=\"10.2\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"1.2\" fill=\"#8a826e\">MINI\u00b7PRO</text>")).End()));
pjT_156 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"11.5\" y=\"3\" width=\"4.6\" height=\"2.2\" rx=\"0.6\" fill=\"#b5ab92\"/>", "")).V(InvokeC(Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis197, int _argc190, V i_196, V _a193, V _a194, V _a195, V[] _rest191) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((12.2 + (ToNum(i_196) * 0.8)))))), " 3.2v1.8\" stroke=\"#8a826e\" stroke-width=\"0.25\"/>")));
}, 1, "", true)), "join", ref _mc173[7], ((V)("")))).S(string.Concat("<g transform=\"rotate(-10 6 10)\"><rect x=\"1.8\" y=\"8.2\" width=\"8.6\" height=\"3.8\" fill=\"#fff6a8\" stroke=\"#d8c860\" stroke-width=\"0.25\"/><text x=\"6.1\" y=\"10.9\" text-anchor=\"middle\" ", ToStr(HAND_35), " font-size=\"2.1\" fill=\"#3a2a7a\">MOM'S</text></g>")).End()));
pjR_157 = InvokeC(Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis205, int _argc198, V i_204, V _a201, V _a202, V _a203, V[] _rest199) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, ((V)((4D + (ToNum(i_204) * 2.6)))))), "\" cy=\"5.5\" r=\"0.75\" fill=\"#8a826e\"/>")));
}, 1, "", true)), "join", ref _mc173[8], ((V)("")));
SetC(D_148, "fx", Fn((V _arrowThis213, int _argc206, V ctx_212, V _a209, V _a210, V _a211, V[] _rest207) => {
MC[] _mc219 = _mc;
V C_214 = default;
V L_215 = default;
V st_216 = default;
V G_217 = default;
V tape_218 = default;
C_214 = Call(cam_15, V.Undef, ctx_212);
L_215 = Arr();
st_216 = Call(shadow_25, V.Undef, C_214, ((V)(BX_143)), ((V)(0D)), ((V)(27D)), ((V)(19D)), ((V)(0.85)));
st_216 = Add(st_216, Call(box3_32, V.Undef, C_214, Lit(ref _sh[4], _ln[4], Arr(((V)(BX_143)), ((V)(0D)), ((V)(0D))), ((V)(40D)), ((V)(14D)), ((V)(28D)), ((V)(1D)), CB_140, Lit(ref _sh[3], _ln[3], boxF_149, boxT_150, boxR_151))));
st_216 = Add(st_216, Call(box3_32, V.Undef, C_214, Lit(ref _sh[6], _ln[6], Arr(((V)(BX_143)), ((V)(14D)), ((V)(0D))), ((V)(36D)), ((V)(7D)), ((V)(24D)), ((V)(1.2)), DK_141, Lit(ref _sh[5], _ln[5], deckF_153, deckT_154))));
st_216 = Add(st_216, Call(box3_32, V.Undef, C_214, Lit(ref _sh[8], _ln[8], Arr(((V)(PX_144)), ((V)(21D)), ((V)(2D))), ((V)(18D)), ((V)(11D)), ((V)(16D)), ((V)(2.2)), PJ_142, Lit(ref _sh[7], _ln[7], pjF_155, pjT_156, pjR_157))));
st_216 = Add(st_216, Add(Call(cyl3_33, V.Undef, C_214, Arr(((V)(LX_145)), ((V)(LY_146)), ((V)(LZ_147))), Arr(((V)(LX_145)), ((V)(LY_146)), ((V)((LZ_147 + 2.6)))), ((V)(3.5)), ((V)("#2b2b30"))), Call(cyl3_33, V.Undef, C_214, Arr(((V)(LX_145)), ((V)(LY_146)), ((V)((LZ_147 + 2.6)))), Arr(((V)(LX_145)), ((V)(LY_146)), ((V)((LZ_147 + 3.1)))), ((V)(3.2)), ((V)("#4a4b52")))));
G_217 = ((V)(string.Concat(string.Concat("<g transform=\"", ToStr(Call(FR_16, V.Undef, C_214, Arr(((V)(LX_145)), ((V)(LY_146)), ((V)((LZ_147 + 3.15)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><circle r=\"2.7\" fill=\"url(#p15lens)\"/><circle r=\"2.7\" fill=\"none\" stroke=\"#6a6c75\" stroke-width=\"0.35\"/><ellipse cx=\"-0.9\" cy=\"-0.95\" rx=\"0.9\" ry=\"0.55\" fill=\"#ffffff\" opacity=\"0.8\" transform=\"rotate(-35 -0.9 -0.95)\"/>"), (Truthy(on_139) ? string.Concat("<circle r=\"8\" fill=\"url(#p15glow)\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.8;0.95;0.75")), ((V)(1.6)))), "</circle><circle r=\"2.4\" fill=\"#ffffff\" opacity=\"0.9\"/>") : ""), "</g>")));
st_216 = Add(st_216, G_217);
PushC(L_215, ref _mc219[9], Lit(ref _sh[9], _ln[9], Arr(((V)(BX_143)), ((V)(14D)), ((V)(0D))), st_216));
tape_218 = Fn((V _arrowThis230, int _argc220, V y_226, V yaw_227, V lab_228, V col_229, V[] _rest221) => {
return Call(box3_32, V.Undef, C_214, Lit(ref _sh[11], _ln[11], Arr(((V)(24D)), y_226, ((V)(6D))), Call(yawA_27, V.Undef, yaw_227), ((V)(19.5)), ((V)(2.6)), ((V)(11D)), ((V)(0.4)), ((V)("#1d1d21")), Lit(ref _sh[10], _ln[10], ((V)(string.Concat("<rect x=\"2\" y=\"0.45\" width=\"15.5\" height=\"1.7\" fill=\"", ToStr(col_229), "\"/><text x=\"9.75\" y=\"1.75\" text-anchor=\"middle\" ", ToStr(HAND_35), " font-size=\"1.3\" fill=\"#222222\">", ToStr(lab_228), "</text>"))), ((V)(string.Concat("<rect x=\"4\" y=\"2.5\" width=\"11.5\" height=\"6\" rx=\"0.6\" fill=\"#2a2a30\"/><circle cx=\"7\" cy=\"5.5\" r=\"1.4\" fill=\"#111114\"/><circle cx=\"12.5\" cy=\"5.5\" r=\"1.4\" fill=\"#111114\"/>", ""))))));
}, 4, "", true);
PushC(L_215, ref _mc219[10], Lit(ref _sh[12], _ln[12], Arr(((V)(24D)), ((V)(2D)), ((V)(6D))), Add(Add(Call(shadow_25, V.Undef, C_214, ((V)(24D)), ((V)(6D)), ((V)(13D)), ((V)(8D)), ((V)(0.7))), Call(tape_218, V.Undef, ((V)(0D)), ((V)(0.18)), ((V)("HOME MOVIES")), ((V)("#f4f1e6")))), Call(tape_218, V.Undef, ((V)(2.6)), ((V)((-0.08))), ((V)("SQUISH TOONS")), ((V)("#ffe27a"))))));
PushC(L_215, ref _mc219[11], Lit(ref _sh[13], _ln[13], Arr(((V)((-30D))), ((V)(3D)), ((V)((-6D)))), Call(curve_37, V.Undef, C_214, Arr(Arr(((V)((BX_143 - 16D))), ((V)(17D)), ((V)((-10D)))), Arr(((V)((-36D))), ((V)(8D)), ((V)((-10D)))), Arr(((V)((-36D))), ((V)(0.3)), ((V)(4D))), Arr(((V)((-26D))), ((V)(0.3)), ((V)(14D)))), ((V)("#1a1a1d")), ((V)(1.5)))));
return Lit(ref _sh[14], _ln[14], DEF15_34, Call(zsort_30, V.Undef, C_214, L_215), InvokeC(C_214, "bb", ref _mc219[12], ((V)(4D))));
return default;
}, 1, "", true), ref _ic231[24]);
return D_148;
return default;
}, 1, "", true), ref _ic39[25]);
SetC(N_13, "pcspk15", Fn((V _arrowThis239, int _argc232, V S_238, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc273 = _mc;
IC[] _ic317 = _ic;
V on_240 = default;
V BG_241 = default;
V D_242 = default;
V led_243 = default;
V knob_244 = default;
V stk_245 = default;
V fr_246 = default;
V top_247 = default;
V side_248 = default;
V book_249 = default;
on_240 = Call(isPlay_26, V.Undef, S_238);
BG_241 = ((V)("#dcd2b9"));
D_242 = Lit(ref _sh[15], _ln[15], ((V)(62D)), ((V)(26D)), Fn((V _arrowThis256, int _argc250, V _a252, V _a253, V _a254, V _a255, V[] _rest251) => {
return Arr();
}, 0, "build", true));
led_243 = ((V)(string.Concat("<circle cx=\"2.8\" cy=\"14.6\" r=\"0.6\" fill=\"#5dff7a\">", (Truthy(on_240) ? "" : string.Concat("<animate attributeName=\"opacity\" values=\"1;1;0.2;1;0.3;1;1\" keyTimes=\"0;0.56;0.6;0.64;0.68;0.72;1\" dur=\"2.6s\" repeatCount=\"indefinite\"/>", "")), "</circle><circle cx=\"2.8\" cy=\"14.6\" r=\"1.4\" fill=\"#5dff7a\" opacity=\"0.25\"/>")));
knob_244 = ((V)(string.Concat("<circle cx=\"7.9\" cy=\"14.4\" r=\"1.3\" fill=\"#8a8270\"/><circle cx=\"7.9\" cy=\"14.4\" r=\"1\" fill=\"#c4baa2\"/><path d=\"M7.9 14.4l-0.6 -0.75\" stroke=\"#3a342a\" stroke-width=\"0.4\" stroke-linecap=\"round\"/>", "")));
stk_245 = ((V)(string.Concat("<g transform=\"rotate(-7 5.5 15)\"><rect x=\"2.3\" y=\"13.8\" width=\"6.4\" height=\"1.9\" fill=\"#c8ccd4\"/><text x=\"5.5\" y=\"15.2\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"1.05\" fill=\"#2a2a7a\">MEGA BASS</text><path d=\"M8.7 13.8h-1.1l1.1 1.1z\" fill=\"#f4f4f4\"/></g>")));
fr_246 = Fn((V _arrowThis264, int _argc257, V left_263, V _a260, V _a261, V _a262, V[] _rest258) => {
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"1\" y=\"1\" width=\"9\" height=\"15.2\" rx=\"1.3\" fill=\"", ToStr(Call(shade_11, V.Undef, BG_241, ((V)(0.9)))), "\"/><circle cx=\"5.5\" cy=\"3.8\" r=\"1.6\" fill=\"#2b2622\"/><circle cx=\"5.5\" cy=\"3.8\" r=\"0.9\" fill=\"#6a6052\"/><circle cx=\"5.2\" cy=\"3.5\" r=\"0.3\" fill=\"#ffffff\" opacity=\"0.6\"/>")).V(Call(cone_36, V.Undef, ((V)(5.5)), ((V)(9.3)), ((V)(3.7)), on_240, ((V)((Truthy(left_263) ? 0D : 0.23))))).V((Truthy(left_263) ? Add(led_243, knob_244) : stk_245)).End()));
}, 1, "", true);
top_247 = ((V)(string.Concat("<path d=\"M1 5H10\" stroke=\"#000000\" stroke-opacity=\"0.12\" stroke-width=\"0.4\"/>", "")));
side_248 = InvokeC(Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis272, int _argc265, V i_271, V _a268, V _a269, V _a270, V[] _rest266) => {
return ((V)(string.Concat("<path d=\"M2.5 ", ToStr(Call(f1_20, V.Undef, ((V)((4D + (ToNum(i_271) * 1.3)))))), "H7.5\" stroke=\"#000000\" stroke-opacity=\"0.18\" stroke-width=\"0.5\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _mc273[13], ((V)("")));
book_249 = Fn((V _arrowThis286, int _argc274, V C_280, V x_281, V y_282, V yaw_283, V[] _rest275) => {
V col_284 = default;
V lab_285 = default;
col_284 = (_argc274 > 4 ? _rest275[0] : V.Undef);
lab_285 = (_argc274 > 5 ? _rest275[1] : V.Undef);
return Call(box3_32, V.Undef, C_280, Lit(ref _sh[17], _ln[17], Arr(x_281, y_282, ((V)(0D))), Call(yawA_27, V.Undef, yaw_283), ((V)(15D)), ((V)(2.8)), ((V)(13D)), ((V)(0.5)), col_284, Lit(ref _sh[16], _ln[16], ((V)(string.Concat("<rect x=\"0.6\" y=\"0.45\" width=\"13.8\" height=\"1.9\" fill=\"#f3ecd8\"/><path d=\"M0.8 1H14.2M0.8 1.5H14.2M0.8 2H14.2\" stroke=\"#c9bfa4\" stroke-width=\"0.15\"/>", ""))), ((V)((Truthy(lab_285) ? string.Concat("<text x=\"7.5\" y=\"11.6\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"1.6\" fill=\"#3a2a10\">", ToStr(lab_285), "</text>") : ""))))));
}, 6, "", true);
SetC(D_242, "fx", Fn((V _arrowThis294, int _argc287, V ctx_293, V _a290, V _a291, V _a292, V[] _rest288) => {
MC[] _mc312 = _mc;
IC[] _ic313 = _ic;
V C_295 = default;
V L_296 = default;
JsStrBuf s_297 = null;
V pe_298 = default;
V pa_299 = default;
C_295 = Call(cam_15, V.Undef, ctx_293);
L_296 = Arr();
s_297 = JsStrBuf.Local("");
s_297.V(Add(Call(curve_37, V.Undef, C_295, Arr(Arr(((V)((-12D))), ((V)(9D)), ((V)((-5D)))), Arr(((V)((-8D))), ((V)(0.3)), ((V)((-13D)))), Arr(((V)(8D)), ((V)(0.3)), ((V)((-13D)))), Arr(((V)(12D)), ((V)(9D)), ((V)((-5D))))), ((V)("#8a8270")), ((V)(1.6))), Call(curve_37, V.Undef, C_295, Arr(Arr(((V)((-12D))), ((V)(9D)), ((V)((-5D)))), Arr(((V)((-8D))), ((V)(0.3)), ((V)((-13D)))), Arr(((V)(8D)), ((V)(0.3)), ((V)((-13D)))), Arr(((V)(12D)), ((V)(9D)), ((V)((-5D))))), ((V)("#d6ccb2")), ((V)(0.9)))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc312[15], Fn((V _arrowThis307, int _argc300, V sg_306, V _a303, V _a304, V _a305, V[] _rest301) => {
MC[] _mc311 = _mc;
double x_308 = 0;
double yaw_309 = 0;
V g_310 = default;
x_308 = (ToNum(sg_306) * 14D);
yaw_309 = ((-ToNum(sg_306)) * 0.22);
g_310 = Add(Add(Add(Call(shadow_25, V.Undef, C_295, ((V)(x_308)), ((V)(0D)), ((V)(10D)), ((V)(8.5)), ((V)(0.8))), Call(book_249, V.Undef, C_295, ((V)(x_308)), ((V)(0D)), ((V)(((yaw_309 * 0.5) + (0.06 * ToNum(sg_306))))), ((V)("#f0cd45")), ((V)("PHONE BOOK")))), Call(book_249, V.Undef, C_295, ((V)((x_308 + (ToNum(sg_306) * 0.5)))), ((V)(2.8)), ((V)((yaw_309 - (0.1 * ToNum(sg_306))))), ((V)("#5a9fd6")), ((V)("")))), Call(box3_32, V.Undef, C_295, Lit(ref _sh[19], _ln[19], Arr(((V)(x_308)), ((V)(5.6)), ((V)(0D))), Call(yawA_27, V.Undef, ((V)(yaw_309))), ((V)(11D)), ((V)(17D)), ((V)(10D)), ((V)(1.8)), BG_241, Lit(ref _sh[18], _ln[18], Call(fr_246, V.Undef, (LtN(sg_306, 0D) ? V.True : V.False)), top_247, side_248, side_248))));
if ((GtN(sg_306, 0D) && !(Truthy(on_240)))) {
g_310 = ((V)(string.Concat("<g>", ToStr(Call(at_18, V.Undef, ((V)("translate")), ((V)("0 0;0 0;0.35 0;-0.35 0;0.3 -0.1;0 0;0 0")), ((V)(2.6)), ((V)(0D)), ((V)(" keyTimes=\"0;0.56;0.6;0.64;0.68;0.72;1\"")))), ToStr(g_310), "</g>")));
}
PushC(L_296, ref _mc311[14], Lit(ref _sh[20], _ln[20], Arr(((V)(x_308)), ((V)(8D)), ((V)(0D))), g_310));
return default;
}, 1, "", true));
s_297.V(Call(zsort_30, V.Undef, C_295, L_296));
pe_298 = InvokeC(C_295, "p", ref _mc312[16], ((V)((-24D))), ((V)(0.3)), ((V)(13D)));
pa_299 = InvokeC(C_295, "p", ref _mc312[17], ((V)((-21D))), ((V)(0.3)), ((V)(16.5)));
s_297.V(Add(Call(curve_37, V.Undef, C_295, Arr(Arr(((V)((-19D))), ((V)(7D)), ((V)((-2D)))), Arr(((V)((-26D))), ((V)(2D)), ((V)((-3D)))), Arr(((V)((-30D))), ((V)(0.3)), ((V)(8D))), Arr(((V)((-24D))), ((V)(0.3)), ((V)(13D)))), ((V)("#8a8270")), ((V)(1.4))), Call(curve_37, V.Undef, C_295, Arr(Arr(((V)((-19D))), ((V)(7D)), ((V)((-2D)))), Arr(((V)((-26D))), ((V)(2D)), ((V)((-3D)))), Arr(((V)((-30D))), ((V)(0.3)), ((V)(8D))), Arr(((V)((-24D))), ((V)(0.3)), ((V)(13D)))), ((V)("#d6ccb2")), ((V)(0.75))))).S(string.Concat("<path d=\"M", ToStr(Call(P2_23, V.Undef, pe_298)), "L", ToStr(Call(P2_23, V.Undef, pa_299)), "\" stroke=\"#5a5550\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.8 * ToNum(GetC(C_295, "k", ref _ic313[26]))))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_23, V.Undef, pe_298)), "L", ToStr(Call(P2_23, V.Undef, pa_299)), "\" stroke=\"#d9dce2\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(GetC(C_295, "k", ref _ic313[27]))))))), "\" stroke-linecap=\"round\"/>"));
if (!(Truthy(on_240))) {
V b_314 = default;
V k_315 = default;
V z_316 = default;
b_314 = InvokeC(C_295, "p", ref _mc312[18], ((V)(21D)), ((V)(21D)), ((V)(2D)));
k_315 = GetC(C_295, "k", ref _ic313[28]);
z_316 = ((V)(string.Concat("l", ToStr(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(k_315)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-1.1) * ToNum(k_315)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(k_315)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((1.1 * ToNum(k_315)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(k_315)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-1.1) * ToNum(k_315)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(k_315)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((1.1 * ToNum(k_315)))))))));
s_297.S(string.Concat("<g fill=\"none\" stroke=\"#5a4a2a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_315)))))), "\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0;1;1;0;0\" keyTimes=\"0;0.55;0.58;0.72;0.76;1\" dur=\"2.6s\" repeatCount=\"indefinite\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, GetI(b_314, 0))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_314, 1)) - (2D * ToNum(k_315))))))), ToStr(z_316), "\" transform=\"rotate(-25 ", ToStr(Call(f1_20, V.Undef, GetI(b_314, 0))), " ", ToStr(Call(f1_20, V.Undef, GetI(b_314, 1))), ")\"/><path d=\"M", ToStr(Call(f1_20, V.Undef, Add(GetI(b_314, 0), ((V)((1D * ToNum(k_315))))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(b_314, 1), ((V)((1.2 * ToNum(k_315))))))), ToStr(z_316), "\"/><path d=\"M", ToStr(Call(f1_20, V.Undef, GetI(b_314, 0))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(b_314, 1), ((V)((4.6 * ToNum(k_315))))))), ToStr(z_316), "\" transform=\"rotate(22 ", ToStr(Call(f1_20, V.Undef, GetI(b_314, 0))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(b_314, 1), ((V)((4.6 * ToNum(k_315))))))), ")\"/>")).S(string.Concat("<text x=\"", ToStr(Call(f1_20, V.Undef, Add(GetI(b_314, 0), ((V)((5.4 * ToNum(k_315))))))), "\" y=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_314, 1)) - (2.2 * ToNum(k_315))))))), "\" ", ToStr(FONT_24), " font-size=\"", ToStr(Call(f1_20, V.Undef, ((V)((2.2 * ToNum(k_315)))))), "\" fill=\"#5a4a2a\" stroke=\"none\">bzz</text></g>"));
Call(ext_29, V.Undef, C_295, Arr(Arr(((V)(30D)), ((V)(26D)), ((V)(2D)))));
}
return Lit(ref _sh[21], _ln[21], DEF15_34, ((V)(s_297.Str)), InvokeC(C_295, "bb", ref _mc312[19], ((V)(4D))));
return default;
}, 1, "", true), ref _ic317[29]);
return D_242;
return default;
}, 1, "", true), ref _ic39[30]);
SetC(N_13, "drop15", Fn((V _arrowThis325, int _argc318, V S_324, V _a321, V _a322, V _a323, V[] _rest319) => {
IC[] _ic348 = _ic;
double SW_326 = 0;
double SH_327 = 0;
double BD_328 = 0;
double DR_329 = 0;
double FW_330 = 0;
double FH_331 = 0;
double Y0_332 = 0;
double YH_333 = 0;
double HH_334 = 0;
double HW_335 = 0;
double ZS_336 = 0;
V D_337 = default;
V fab_338 = default;
V hsF_339 = default;
V capF_340 = default;
SW_326 = 252D;
SH_327 = 141.75;
BD_328 = 4D;
DR_329 = 12D;
FW_330 = (SW_326 + (2D * BD_328));
FH_331 = ((BD_328 + SH_327) + DR_329);
Y0_332 = 4D;
YH_333 = (Y0_332 + FH_331);
HH_334 = 9D;
HW_335 = (FW_330 + 14D);
ZS_336 = 6D;
D_337 = Lit(ref _sh[23], _ln[23], ((V)((HW_335 + 12D))), ((V)(12D)), ((V)("wall")), ((V)(22D)), ((V)("watch")), Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(180D))));
SetC(D_337, "build", FnTup((V _arrowThis347, int _argc341, V _a343, V _a344, V _a345, V _a346, V[] _rest342) => {
return new Tup(Call(slab_12, V.Undef, ((V)(0D)), ((V)((Y0_332 + BD_328))), ((V)((ZS_336 + 0.4))), ((V)(SW_326)), ((V)(SH_327)), ((V)(0.2)), ((V)("#000000")), Lit(ref _sh[24], _ln[24], ((V)(1D)), ((V)(0.3)), ((V)(1D)), ((V)(1D)), ((V)(0D)))));
}, 0, "", true), ref _ic348[31]);
fab_338 = ((V)(string.Concat(string.Concat("<rect width=\"", NumStr(FW_330), "\" height=\"", NumStr(FH_331), "\" fill=\"#16171b\"/><rect x=\"", NumStr(BD_328), "\" y=\"", NumStr(DR_329), "\" width=\"", NumStr(SW_326), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(SH_327)))), "\" fill=\"url(#p15scr)\"/>"), string.Concat("<rect x=\"", NumStr(BD_328), "\" y=\"", NumStr(DR_329), "\" width=\"", NumStr(SW_326), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(SH_327)))), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/>"), string.Concat("<defs><clipPath id=\"dp15c\"><rect x=\"", NumStr(BD_328), "\" y=\"", NumStr(DR_329), "\" width=\"", NumStr(SW_326), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(SH_327)))), "\"/></clipPath></defs><g clip-path=\"url(#dp15c)\"><rect x=\"-60\" y=\"", NumStr(DR_329), "\" width=\"40\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(SH_327)))), "\" fill=\"url(#p15shn)\" opacity=\"0.45\" transform=\"skewX(-14)\">", ToStr(Call(an_17, V.Undef, ((V)("x")), ((V)(string.Concat("-60;", NumStr((FW_330 + 80D))))), ((V)(9D)))), "</rect></g>"), string.Concat("<path d=\"M", NumStr(BD_328), " ", NumStr((DR_329 + 0.4)), "H", NumStr((BD_328 + SW_326)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"0.4\"/>"))));
hsF_339 = ((V)(string.Concat("<rect x=\"6\" y=\"", NumStr((HH_334 - 1.4)), "\" width=\"", NumStr((HW_335 - 12D)), "\" height=\"1\" rx=\"0.5\" fill=\"#08080a\"/><path d=\"M3 0.6H", NumStr((HW_335 - 3D)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.2\" stroke-width=\"0.4\"/><text x=\"", NumStr((HW_335 - 22D)), "\" y=\"5.4\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"2.4\" letter-spacing=\"0.8\" fill=\"#8a8e98\">LUMA 150</text>")));
capF_340 = ((V)(string.Concat("<circle cx=\"2.5\" cy=\"3\" r=\"0.7\" fill=\"#4ab8ff\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("1;0.35;1")), ((V)(2.4)))), "</circle><circle cx=\"2.5\" cy=\"3\" r=\"1.6\" fill=\"#4ab8ff\" opacity=\"0.25\"/><rect x=\"1.4\" y=\"5.6\" width=\"2.2\" height=\"2.2\" rx=\"0.4\" fill=\"#3a1414\"/>")));
SetC(D_337, "fx", Fn((V _arrowThis356, int _argc349, V ctx_355, V _a352, V _a353, V _a354, V[] _rest350) => {
MC[] _mc367 = _mc;
V C_357 = default;
JsStrBuf s_358 = null;
C_357 = Call(cam_15, V.Undef, ctx_355);
s_358 = new JsStrBuf("");
s_358.V(Call(WD_31, V.Undef, C_357, ((V)((((-FW_330) / 2D) + 1D))), ((V)((YH_333 - 3D))), ((V)(0.1)), ((V)(string.Concat("<rect width=\"", NumStr((FW_330 + 4D)), "\" height=\"", NumStr((FH_331 + 4D)), "\" rx=\"3\" fill=\"#000000\" opacity=\"0.1\"/><rect x=\"2\" y=\"1.5\" width=\"", NumStr(FW_330), "\" height=\"", NumStr((FH_331 + 1D)), "\" rx=\"2\" fill=\"#000000\" opacity=\"0.14\"/>"))), ((V)(FW_330)), ((V)(FH_331))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc367[20], Fn((V _arrowThis366, int _argc359, V sg_365, V _a362, V _a363, V _a364, V[] _rest360) => {
return ((V)(s_358.V(Call(box3_32, V.Undef, C_357, Lit(ref _sh[25], _ln[25], Arr(((V)((ToNum(sg_365) * ((HW_335 / 2D) - 24D)))), ((V)((YH_333 - 2D))), ((V)(0.6))), ((V)(6D)), ((V)(13D)), ((V)(1.2)), ((V)(0.3)), ((V)("#3a3c42"))))).Str));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc367[21], Fn((V _arrowThis375, int _argc368, V sg_374, V _a371, V _a372, V _a373, V[] _rest369) => {
return ((V)(s_358.V(Call(cyl3_33, V.Undef, C_357, Arr(((V)((ToNum(sg_374) * ((FW_330 / 2D) + 1.4)))), ((V)(Y0_332)), ((V)((ZS_336 + 0.4)))), Arr(((V)((ToNum(sg_374) * ((FW_330 / 2D) + 1.4)))), ((V)(YH_333)), ((V)((ZS_336 + 0.4)))), ((V)(0.35)), ((V)("#4a4c52")))).Str));
}, 1, "", true));
s_358.V(Call(box3_32, V.Undef, C_357, Lit(ref _sh[27], _ln[27], Arr(((V)(0D)), ((V)(Y0_332)), ((V)(ZS_336))), ((V)(FW_330)), ((V)(FH_331)), ((V)(0.6)), ((V)(0.1)), ((V)("#eeeee8")), Lit(ref _sh[26], _ln[26], fab_338))));
s_358.V(Call(cyl3_33, V.Undef, C_357, Arr(((V)((((-FW_330) / 2D) - 2D))), ((V)(Y0_332)), ((V)((ZS_336 + 0.4)))), Arr(((V)(((FW_330 / 2D) + 2D))), ((V)(Y0_332)), ((V)((ZS_336 + 0.4)))), ((V)(2D)), ((V)("#1d1e22")), Lit(ref _sh[28], _ln[28], ((V)("gloss")))));
s_358.V(Call(box3_32, V.Undef, C_357, Lit(ref _sh[30], _ln[30], Arr(((V)(0D)), ((V)(YH_333)), ((V)(5D))), ((V)(HW_335)), ((V)(HH_334)), ((V)(10D)), ((V)(2D)), ((V)("#2a2c31")), Lit(ref _sh[29], _ln[29], hsF_339))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc367[22], Fn((V _arrowThis383, int _argc376, V sg_382, V _a379, V _a380, V _a381, V[] _rest377) => {
return ((V)(s_358.V(Call(box3_32, V.Undef, C_357, Lit(ref _sh[32], _ln[32], Arr(((V)((ToNum(sg_382) * ((HW_335 / 2D) + 2.4)))), ((V)((YH_333 - 0.5))), ((V)(5D))), ((V)(5D)), ((V)(10D)), ((V)(11D)), ((V)(1.4)), ((V)("#1c1d21")), (GtN(sg_382, 0D) ? Lit(ref _sh[31], _ln[31], capF_340) : V.Null)))).Str));
}, 1, "", true));
return Lit(ref _sh[33], _ln[33], DEF15_34, ((V)(s_358.Str)), InvokeC(C_357, "bb", ref _mc367[23], ((V)(4D))));
return default;
}, 1, "", true), ref _ic348[32]);
return D_337;
return default;
}, 1, "", true), ref _ic39[33]);
SetC(N_13, "holo15", Fn((V _arrowThis391, int _argc384, V S_390, V _a387, V _a388, V _a389, V[] _rest385) => {
IC[] _ic416 = _ic;
double SW_392 = 0;
double SH_393 = 0;
double BZ_394 = 0;
double PW_395 = 0;
double PH_396 = 0;
double WW_397 = 0;
double A_398 = 0;
double NS_399 = 0;
double SL_400 = 0;
double Y0_401 = 0;
double ZC_402 = 0;
V D_403 = default;
V top_404 = default;
V panF_405 = default;
V BLOB_406 = default;
V wingC_407 = default;
V seg_408 = default;
SW_392 = 300D;
SH_393 = 168.75;
BZ_394 = 1.6;
PW_395 = (SW_392 + (2D * BZ_394));
PH_396 = (SH_393 + (2D * BZ_394));
WW_397 = 84D;
A_398 = 0.8;
NS_399 = 3D;
SL_400 = (WW_397 / NS_399);
Y0_401 = 18D;
ZC_402 = 10D;
D_403 = Lit(ref _sh[35], _ln[35], ((V)(((PW_395 + ((2D * WW_397) * 0.8)) + 24D))), ((V)(14D)), ((V)("wall")), ((V)(16D)), ((V)("watch")), Lit(ref _sh[34], _ln[34], ((V)(0D)), ((V)(200D))));
SetC(D_403, "build", FnTup((V _arrowThis415, int _argc409, V _a411, V _a412, V _a413, V _a414, V[] _rest410) => {
return new Tup(Call(slab_12, V.Undef, ((V)(0D)), ((V)((Y0_401 + BZ_394))), ((V)((ZC_402 + 1.55))), ((V)(SW_392)), ((V)(SH_393)), ((V)(0.2)), ((V)("#000000")), Lit(ref _sh[36], _ln[36], ((V)(1D)), ((V)(0.3)), ((V)(1D)), ((V)(1D)), ((V)(0D)))));
}, 0, "", true), ref _ic416[34]);
top_404 = Fn((V _arrowThis425, int _argc417, V w_423, V d_424, V _a421, V _a422, V[] _rest418) => {
return ((V)(string.Concat("<path d=\"M0 0.5H", ToStr(Call(f1_20, V.Undef, w_423)), "\" stroke=\"#8ff6ff\" stroke-width=\"0.7\" stroke-dasharray=\"7 11\" stroke-linecap=\"round\">", ToStr(Call(an_17, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-36")), ((V)(3D)))), "</path>")));
}, 2, "", true);
panF_405 = ((V)(string.Concat(string.Concat("<rect width=\"", ToStr(Call(f1_20, V.Undef, ((V)(PW_395)))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(PH_396)))), "\" fill=\"#0b0c12\"/><rect x=\"", NumStr(BZ_394), "\" y=\"", NumStr(BZ_394), "\" width=\"", NumStr(SW_392), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(SH_393)))), "\" fill=\"url(#p15gls)\"/>"), string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((PW_395 * 0.52))))), " ", NumStr(BZ_394), "H", ToStr(Call(f1_20, V.Undef, ((V)((PW_395 * 0.7))))), "L", ToStr(Call(f1_20, V.Undef, ((V)((PW_395 * 0.5))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((PH_396 - BZ_394))))), "H", ToStr(Call(f1_20, V.Undef, ((V)((PW_395 * 0.32))))), "Z\" fill=\"#ffffff\" opacity=\"0.045\"/>"), string.Concat("<rect x=\"0.3\" y=\"0.3\" width=\"", ToStr(Call(f1_20, V.Undef, ((V)((PW_395 - 0.6))))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((PH_396 - 0.6))))), "\" fill=\"none\" stroke=\"#8ff6ff\" stroke-opacity=\"0.5\" stroke-width=\"0.5\">", ToStr(Call(an_17, V.Undef, ((V)("stroke-opacity")), ((V)("0.3;0.7;0.3")), ((V)(3.6)))), "</rect>"))));
BLOB_406 = Arr(Arr(((V)("#3fd0ff")), ((V)(9D))), Arr(((V)("#9a5bff")), ((V)(11D))), Arr(((V)("#ff5fb4")), ((V)(8D))), Arr(((V)("#5bffc8")), ((V)(12.5))));
wingC_407 = Fn((V _arrowThis434, int _argc426, V right_432, V uid_433, V _a430, V _a431, V[] _rest427) => {
MC[] _mc453 = _mc;
double W_435 = 0;
double Hh_436 = 0;
V fd_437 = default;
W_435 = WW_397;
Hh_436 = PH_396;
fd_437 = ((V)(JsStrBuf.Begin().V(uid_433).S("f").End()));
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><linearGradient id=\"", ToStr(fd_437), "\" x1=\"", NumStr((Truthy(right_432) ? 1D : 0D)), "\" y1=\"0\" x2=\"", NumStr((Truthy(right_432) ? 0D : 1D)), "\" y2=\"0\"><stop offset=\"0\" stop-color=\"#05060c\" stop-opacity=\"0.9\"/><stop offset=\"1\" stop-color=\"#05060c\" stop-opacity=\"0\"/></linearGradient></defs>")).S(string.Concat("<rect width=\"", NumStr(W_435), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(Hh_436)))), "\" fill=\"#0a0c1c\"/><g>")).V(InvokeC(InvokeC(BLOB_406, "map", ref _mc453[24], Fn((V _arrowThis450, int _argc438, V _a440, V i_444, V _a442, V _a443, V[] _rest439) => {
double y0_451 = 0;
double x0_452 = 0;
V c_447 = default;
V T_449 = default;
{ V _t445 = ListOf(_a440);
{ V _t446 = GetIdx(_t445, 0D);
c_447 = _t446; }
{ V _t448 = GetIdx(_t445, 1D);
T_449 = _t448; }
}
y0_451 = (Hh_436 * (0.2 + (0.22 * ToNum(i_444))));
x0_452 = (W_435 * (Truthy(right_432) ? 0.3 : 0.7));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, ((V)(x0_452)))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)(y0_451)))), "\" rx=\"36\" ry=\"46\" fill=\"url(#p15o", ToStr(i_444), ")\">", ToStr(Call(an_17, V.Undef, ((V)("cy")), ((V)(string.Concat(ToStr(Call(f1_20, V.Undef, ((V)(y0_451)))), ";", ToStr(Call(f1_20, V.Undef, ((V)(((y0_451 + (Hh_436 * 0.45)) % Hh_436))))), ";", ToStr(Call(f1_20, V.Undef, ((V)(y0_451))))))), T_449, ((V)(((-ToNum(i_444)) * 1.7))), Call(SPL_19, V.Undef, ((V)(2D))))), ToStr(Call(an_17, V.Undef, ((V)("cx")), ((V)(string.Concat(ToStr(Call(f1_20, V.Undef, ((V)(x0_452)))), ";", ToStr(Call(f1_20, V.Undef, ((V)((W_435 - x0_452))))), ";", ToStr(Call(f1_20, V.Undef, ((V)(x0_452))))))), ((V)((ToNum(T_449) * 1.3))), ((V)((-ToNum(i_444)))), Call(SPL_19, V.Undef, ((V)(2D))))), "</ellipse>")));
return default;
}, 2, "", true)), "join", ref _mc453[25], ((V)("")))).S(string.Concat("</g><rect width=\"", NumStr(W_435), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(Hh_436)))), "\" fill=\"url(#p15px)\"/><rect width=\"", NumStr(W_435), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(Hh_436)))), "\" fill=\"url(#", ToStr(fd_437), ")\"/>")).S(string.Concat("<rect x=\"-24\" width=\"16\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(Hh_436)))), "\" fill=\"url(#p15shn)\" opacity=\"0.35\">", ToStr(Call(an_17, V.Undef, ((V)("x")), ((V)(string.Concat("-24;", NumStr((W_435 + 24D))))), ((V)(5.5)), ((V)((Truthy(right_432) ? (-2.75) : 0D))))), "</rect>")).End()));
return default;
}, 2, "", true);
seg_408 = Fn((V _arrowThis463, int _argc454, V cnt_460, V off_461, V cl_462, V _a459, V[] _rest455) => {
return ((V)(string.Concat("<defs><clipPath id=\"", ToStr(cl_462), "\"><rect width=\"", ToStr(Call(f1_20, V.Undef, ((V)(SL_400)))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(PH_396)))), "\"/></clipPath></defs><g clip-path=\"url(#", ToStr(cl_462), ")\"><g transform=\"translate(", ToStr(Call(f1_20, V.Undef, ((V)((-ToNum(off_461)))))), " 0)\">", ToStr(cnt_460), "</g></g><rect x=\"0.3\" y=\"0.3\" width=\"", ToStr(Call(f1_20, V.Undef, ((V)((SL_400 - 0.6))))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((PH_396 - 0.6))))), "\" fill=\"none\" stroke=\"#8ff6ff\" stroke-opacity=\"0.3\" stroke-width=\"0.4\"/>")));
}, 3, "", true);
SetC(D_403, "fx", Fn((V _arrowThis471, int _argc464, V ctx_470, V _a467, V _a468, V _a469, V[] _rest465) => {
MC[] _mc512 = _mc;
IC[] _ic513 = _ic;
V C_472 = default;
JsStrBuf s_473 = null;
V GC_474 = default;
V gs_475 = default;
V k_476 = default;
double ty_477 = 0;
double ey_478 = 0;
V b0_479 = default;
V b1_480 = default;
V t0_481 = default;
V t1_482 = default;
V emF_483 = default;
C_472 = Call(cam_15, V.Undef, ctx_470);
s_473 = new JsStrBuf("");
GC_474 = ((V)("#5b6cff;#b04dff;#ff5a8a;#33c9d6;#5b6cff"));
gs_475 = Fn((V _arrowThis492, int _argc484, V o_490, V op_491, V _a488, V _a489, V[] _rest485) => {
return ((V)(string.Concat("<stop offset=\"", ToStr(o_490), "\" stop-color=\"#5b6cff\" stop-opacity=\"", ToStr(op_491), "\">", ToStr(Call(an_17, V.Undef, ((V)("stop-color")), GC_474, ((V)(16D)))), "</stop>")));
}, 2, "", true);
s_473.V(Call(WD_31, V.Undef, C_472, ((V)((((-PW_395) / 2D) - 70D))), ((V)(((Y0_401 + PH_396) + 34D))), ((V)(0.05)), ((V)(string.Concat("<defs><radialGradient id=\"hl15g\" cx=\"50%\" cy=\"50%\" r=\"50%\">", ToStr(Call(gs_475, V.Undef, ((V)(0D)), ((V)(0.8)))), ToStr(Call(gs_475, V.Undef, ((V)(0.66)), ((V)(0.6)))), ToStr(Call(gs_475, V.Undef, ((V)(1D)), ((V)(0D)))), "</radialGradient></defs><rect width=\"", ToStr(Call(f1_20, V.Undef, ((V)((PW_395 + 140D))))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((PH_396 + 64D))))), "\" fill=\"url(#hl15g)\"/>"))), ((V)((PW_395 + 140D))), ((V)((PH_396 + 64D)))));
s_473.V(Call(WD_31, V.Undef, C_472, ((V)((((-PW_395) / 2D) + 1D))), ((V)(((Y0_401 + PH_396) - 2D))), ((V)(0.1)), ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_20, V.Undef, ((V)((PW_395 + 4D))))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((PH_396 + 4D))))), "\" rx=\"3\" fill=\"#000000\" opacity=\"0.12\"/><rect x=\"2\" y=\"1.5\" width=\"", ToStr(Call(f1_20, V.Undef, ((V)(PW_395)))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((PH_396 + 1D))))), "\" rx=\"2\" fill=\"#000000\" opacity=\"0.16\"/>")))));
s_473.V(Call(box3_32, V.Undef, C_472, Lit(ref _sh[38], _ln[38], Arr(((V)(0D)), ((V)(Y0_401)), ((V)(ZC_402))), ((V)(PW_395)), ((V)(PH_396)), ((V)(3D)), ((V)(0.4)), ((V)("#15161c")), Lit(ref _sh[37], _ln[37], panF_405, Call(top_404, V.Undef, ((V)(PW_395)))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc512[28], Fn((V _arrowThis500, int _argc493, V sg_499, V _a496, V _a497, V _a498, V[] _rest494) => {
MC[] _mc504 = _mc;
V cnt_501 = default;
double px_502 = 0;
double pz_503 = 0;
cnt_501 = Call(wingC_407, V.Undef, (GtN(sg_499, 0D) ? V.True : V.False), InvokeC(C_472, "u", ref _mc504[26], ((V)("hw"))));
px_502 = ((ToNum(sg_499) * PW_395) / 2D);
pz_503 = ZC_402;
{
double i_505 = 0;
i_505 = 0D;
while (true) {
if (!((i_505 < NS_399))) break;
double a_507 = 0;
double dx_508 = 0;
double dz_509 = 0;
V c_510 = default;
double off_511 = 0;
a_507 = ((A_398 * (i_505 + 1D)) / NS_399);
dx_508 = (ToNum(sg_499) * FdLibm.Cos(a_507));
dz_509 = FdLibm.Sin(a_507);
c_510 = Arr(((V)((px_502 + ((dx_508 * SL_400) / 2D)))), ((V)(Y0_401)), ((V)((pz_503 + ((dz_509 * SL_400) / 2D)))));
off_511 = (LtN(sg_499, 0D) ? (WW_397 - ((i_505 + 1D) * SL_400)) : (i_505 * SL_400));
s_473.V(Call(box3_32, V.Undef, C_472, Lit(ref _sh[40], _ln[40], c_510, Call(yawA_27, V.Undef, ((V)((LtN(sg_499, 0D) ? a_507 : (-a_507))))), ((V)((SL_400 + 0.4))), ((V)(PH_396)), ((V)(3D)), ((V)(0.2)), ((V)("#15161c")), Lit(ref _sh[39], _ln[39], Call(seg_408, V.Undef, cnt_501, ((V)(off_511)), InvokeC(C_472, "u", ref _mc504[27], ((V)("hs")))), Call(top_404, V.Undef, ((V)(SL_400)))))));
px_502 = (px_502 + (dx_508 * SL_400));
pz_503 = (pz_503 + (dz_509 * SL_400));
i_505++;
}
}
return default;
}, 1, "", true));
k_476 = GetC(C_472, "k", ref _ic513[35]);
ty_477 = ((Y0_401 + PH_396) + 1D);
s_473.V(InvokeC(Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis521, int _argc514, V i_520, V _a517, V _a518, V _a519, V[] _rest515) => {
MC[] _mc525 = _mc;
double x_522 = 0;
V p_523 = default;
double d_524 = 0;
x_522 = ((((-PW_395) / 2D) + ((PW_395 * ToNum(Add(i_520, ((V)(0.5))))) / 12D)) + (NumTruthy((ToNum(i_520) % 2D)) ? 6D : (-4D)));
p_523 = InvokeC(C_472, "p", ref _mc525[29], ((V)(x_522)), ((V)(ty_477)), ((V)((ZC_402 + 1.5))));
d_524 = (3D + (((ToNum(i_520) * 7D) % 5D) * 0.6));
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(k_476)))))), "\" fill=\"#dffcff\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.95;0\" dur=\"", ToStr(Call(n4_21, V.Undef, ((V)(d_524)))), "s\" begin=\"", ToStr(Call(n4_21, V.Undef, ((V)(((-ToNum(i_520)) * 0.37))))), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"", ToStr(Call(n4_21, V.Undef, ((V)(d_524)))), "s\" begin=\"", ToStr(Call(n4_21, V.Undef, ((V)(((-ToNum(i_520)) * 0.37))))), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_23, V.Undef, p_523)), "l", ToStr(Call(f1_20, V.Undef, ((V)(((((ToNum(i_520) % 3D) - 1D) * 2D) * ToNum(k_476)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-18D) * ToNum(k_476)))))), "\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _mc512[30], ((V)(""))));
Call(ext_29, V.Undef, C_472, Arr(Arr(((V)(0D)), ((V)((ty_477 + 20D))), ((V)(ZC_402)))));
ey_478 = (Y0_401 - 15D);
b0_479 = InvokeC(C_472, "p", ref _mc512[31], ((V)((-80D))), ((V)((ey_478 + 4.4))), ((V)(ZC_402)));
b1_480 = InvokeC(C_472, "p", ref _mc512[32], ((V)(80D)), ((V)((ey_478 + 4.4))), ((V)(ZC_402)));
t0_481 = InvokeC(C_472, "p", ref _mc512[33], ((V)(((-SW_392) / 2D))), ((V)(Y0_401)), ((V)((ZC_402 + 1.5))));
t1_482 = InvokeC(C_472, "p", ref _mc512[34], ((V)((SW_392 / 2D))), ((V)(Y0_401)), ((V)((ZC_402 + 1.5))));
s_473.S(string.Concat("<path d=\"M", ToStr(Call(P2_23, V.Undef, b0_479)), "L", ToStr(Call(P2_23, V.Undef, t0_481)), "L", ToStr(Call(P2_23, V.Undef, t1_482)), "L", ToStr(Call(P2_23, V.Undef, b1_480)), "Z\" fill=\"url(#p15bm)\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.5;0.9;0.6;0.85;0.5")), ((V)(2.8)))), "</path>"));
emF_483 = ((V)(string.Concat("<rect x=\"6\" y=\"1.6\" width=\"148\" height=\"1.2\" rx=\"0.6\" fill=\"#8ff6ff\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.55")), ((V)(2.2)))), "</rect><text x=\"80\" y=\"4.1\" text-anchor=\"middle\" ", ToStr(FONT_24), " font-size=\"1.1\" letter-spacing=\"0.8\" fill=\"#6a7088\">16K MicroLED</text>")));
s_473.S(string.Concat("<g>", ToStr(Call(at_18, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 ", ToStr(Call(f1_20, V.Undef, ((V)(((-1.2) * ToNum(k_476)))))), ";0 0"))), ((V)(3.4)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))), ToStr(Call(WD_31, V.Undef, C_472, ((V)((-60D))), ((V)((ey_478 - 6D))), ((V)(0.05)), ((V)(string.Concat("<ellipse cx=\"60\" cy=\"3\" rx=\"70\" ry=\"6\" fill=\"url(#p15em)\"/>", ""))))), ToStr(Call(box3_32, V.Undef, C_472, Lit(ref _sh[42], _ln[42], Arr(((V)(0D)), ((V)(ey_478)), ((V)(ZC_402))), ((V)(160D)), ((V)(4.4)), ((V)(7D)), ((V)(2D)), ((V)("#1c1e28")), Lit(ref _sh[41], _ln[41], emF_483)))), "</g>"));
return Lit(ref _sh[43], _ln[43], DEF15_34, ((V)(s_473.Str)), InvokeC(C_472, "bb", ref _mc512[35], ((V)(4D))));
return default;
}, 1, "", true), ref _ic416[36]);
return D_403;
return default;
}, 1, "", true), ref _ic39[37]);
SetC(RD_8, "SET15", Lit(ref _sh[48], _ln[48], Lit(ref _sh[44], _ln[44], ((V)("vhs15")), ((V)("A chunky old VHS deck with its clock stuck blinking 12:00, a boxy beige mini projector on top with a hand-written \"MOM'S\" sticker, all stacked on a FRAGILE moving box. Two labelled tapes lie beside it and the cable trails off to the wall."))), Lit(ref _sh[45], _ln[45], ((V)("pcspk15")), ((V)("Buzzing")), ((V)("Two yellowed beige PC speakers propped up on old phone books, toed in toward the sofa: little tweeters, a volume knob with a green power light and a peeling MEGA BASS sticker. Every few seconds the right one buzzes and shakes. Tap it to play music: the cones pump."))), Lit(ref _sh[46], _ln[46], ((V)("drop15")), ((V)("Sheen sweeps")), ((V)("A 150-inch matte white screen hanging from a black motor housing with a blue status light, black masking borders, tab-tension side cables and a weighted bottom bar that keeps it perfectly flat."))), Lit(ref _sh[47], _ln[47], ((V)("holo15")), ((V)("Holo wings")), ((V)("A curved wall-to-wall MicroLED screen: the black glass centre shows the movie while the two wings curve toward you, flowing with holographic colour. Light sparkles rise off the top edge and a floating 16K emitter beams up from below, with a colour glow on the wall behind.")))), ref _ic39[38]);
edit14_38 = GetC(RD_8, "edit", ref _ic39[39]);
SetC(RD_8, "edit", Fn((V _arrowThis533, int _argc526, V rows_532, V _a529, V _a530, V _a531, V[] _rest527) => {
MC[] _mc543 = _mc;
return InvokeC(Call(edit14_38, V.Undef, rows_532), "map", ref _mc543[36], Fn((V _arrowThis541, int _argc534, V r_540, V _a537, V _a538, V _a539, V[] _rest535) => {
IC[] _ic542 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET15", ref _ic542[42]), GetC(r_540, "id", ref _ic542[43]))) ? Object_assign(NewObj(0).V, r_540, GetK(GetC(RD_8, "SET15", ref _ic542[40]), GetC(r_540, "id", ref _ic542[41]))) : r_540);
}, 1, "", true));
}, 1, "", true), ref _ic39[44]);
SetC(RD_8, "H15", Lit(ref _sh[49], _ln[49], DEF15_34, cone_36, curve_37, box3_32, cyl3_33), ref _ic39[45]);
SetC(RD_8, "PLUS15", ((V)(1D)), ref _ic39[46]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
