// reno-plus3.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus3_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("<path d=\"([^\"]+)\" fill=\"url\\(#h[SR][^\"]*\\)\"[^>]*\\/>", "g");
        // n4 (reno-plus3.js:12), called directly
        static double H710(double v_630) { return (Round((v_630 * 10000D)) / 10000D); }
        // yb (reno-plus3.js:228), called directly
        static double H2092(double r_2065) { return ((7D + 12D) + ((r_2065 > 15D) ? 3D : 0D)); }
        // lz (reno-plus3.js:265), called directly
        static double H2397(double y_2295) { return (50D - ((y_2295 / 132D) * 28D)); }
        static readonly IC[] _ic = new IC[366];
        public static void Run()
        {
Call(Named(boot_518 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
cell_109 = (GetC(o_108, "cell", ref _ic[0]) is var _t123 && Truthy(_t123) ? _t123 : ((V)(15D)));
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
odd_121 = Fn((V _arrowThis132, int _argc124, V i_130, V j_131, V _a128, V _a129, V[] _rest125) => {
return (((((ToNum(Add(i_130, j_131)) % 2D) + 2D) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true);
{
double j_133 = 0;
j_133 = (-1D);
while (true) {
if (!((j_133 <= ((2D * R_111) + 1D)))) break;
{
double i_135 = 0;
i_135 = (-1D);
while (true) {
if (!((i_135 <= ((2D * C_110) + 1D)))) break;
double x_137 = 0;
double y_138 = 0;
x_137 = (i_135 * du_112);
y_138 = (v0_114 + (j_133 * dv_113));
if (Truthy(Call(odd_121, V.Undef, ((V)(i_135)), ((V)(j_133))))) {
puff_117.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((x_137 - du_112))))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_138)))).S("L").V(Call(f1_23, V.Undef, ((V)(x_137)))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_138 - dv_113))))).S("L").V(Call(f1_23, V.Undef, ((V)((x_137 + du_112))))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_138)))).S("L").V(Call(f1_23, V.Undef, ((V)(x_137)))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_138 + dv_113))))).S("Z\" fill=\"url(#p3puff)\"/>");
} else {
crs_118.S("M").V(Call(f1_23, V.Undef, ((V)(x_137)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_138)))).S("L").V(Call(f1_23, V.Undef, ((V)((x_137 + du_112))))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_138 + dv_113))))).S("M").V(Call(f1_23, V.Undef, ((V)(x_137)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_138)))).S("L").V(Call(f1_23, V.Undef, ((V)((x_137 + du_112))))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_138 - dv_113)))));
if (((((x_137 > 0.5) && (x_137 < (ToNum(w_104) - 0.5))) && (y_138 > 0.5)) && (y_138 < (ToNum(h_105) - 0.5)))) {
bt_119.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_137)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((y_138 + 0.25))))).S("\" r=\"2.2\" fill=\"#000000\" opacity=\"0.32\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_137)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_138)))).S("\" r=\"1.35\" fill=\"").V(btn_107).S("\" stroke=\"").V(Call(shade_21, V.Undef, btn_107, ((V)(0.55)))).S("\" stroke-width=\"0.3\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)((x_137 - 0.4))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((y_138 - 0.45))))).S("\" r=\"0.45\" fill=\"#ffffff\" opacity=\"0.7\"/>");
if (Truthy((GetC(o_108, "pleat", ref _ic[1]) is var _t139 && !Truthy(_t139) ? _t139 : (((y_138 + dv_113) > (ToNum(h_105) - 0.5)) ? V.True : V.False)))) {
pl_120.S("M").V(Call(f1_23, V.Undef, ((V)(x_137)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_138)))).S("L").V(Call(f1_23, V.Undef, ((V)((x_137 - (du_112 * 0.35)))))).S(" ").V(Call(f1_23, V.Undef, h_105)).S("M").V(Call(f1_23, V.Undef, ((V)(x_137)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_138)))).S("L").V(Call(f1_23, V.Undef, ((V)((x_137 + (du_112 * 0.35)))))).S(" ").V(Call(f1_23, V.Undef, h_105));
}
}
}
i_135++;
}
}
j_133++;
}
}
return ((V)(JsStrBuf.Begin().S("<defs>").V(GetC(cl_115, "d", ref _ic[2])).S("</defs><g clip-path=\"url(#").V(GetC(cl_115, "id", ref _ic[3])).S(")\">").S(puff_117.Str).S("<path d=\"").S(crs_118.Str).S("\" transform=\"translate(0 0.6)\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.14\" stroke-width=\"0.5\"/><path d=\"").S(crs_118.Str).S(pl_120.Str).S("\" fill=\"none\" stroke=\"").V(cr_116).S("\" stroke-opacity=\"0.9\" stroke-width=\"0.65\" stroke-linecap=\"round\"/>").S(bt_119.Str).S("</g>").End()));
return default;
}, 5, "tuft", false);
chan_64 = Fn((V _self140, int _argc141, V w_147, V h_148, V col_149, V cw_150, V[] _rest142) => {
double n_151 = 0;
double c_152 = 0;
V cl_153 = default;
JsStrBuf s_154 = null;
JsStrBuf sm_155 = null;
if (_self140.IsNullish) _self140 = GlobalV;
n_151 = Max(3D, Round((ToNum(w_147) / ToNum((cw_150 is var _t156 && Truthy(_t156) ? _t156 : ((V)(9D)))))));
c_152 = (ToNum(w_147) / n_151);
cl_153 = Call(clipR_62, V.Undef, w_147, h_148);
s_154 = new JsStrBuf("");
sm_155 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(n_151)), Fn((V _arrowThis164, int _argc157, V i_163, V _a160, V _a161, V _a162, V[] _rest158) => {
s_154.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(i_163) * c_152))))).S("\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, ((V)(c_152)))).S("\" height=\"").V(Call(f1_23, V.Undef, h_148)).S("\" fill=\"url(#p3chan)\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(i_163, ((V)(0.5)))) * c_152))))).S("\" cy=\"2.6\" rx=\"").V(Call(f1_23, V.Undef, ((V)((c_152 * 0.36))))).S("\" ry=\"1.6\" fill=\"#ffffff\" opacity=\"0.2\"/>");
if (Truthy(i_163)) {
sm_155.S("M").V(Call(f1_23, V.Undef, ((V)((ToNum(i_163) * c_152))))).S(" 0V").V(Call(f1_23, V.Undef, h_148));
}
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<defs>").V(GetC(cl_153, "d", ref _ic[4])).S("</defs><g clip-path=\"url(#").V(GetC(cl_153, "id", ref _ic[5])).S(")\">").S(s_154.Str).S("<path d=\"").S(sm_155.Str).S("\" fill=\"none\" stroke=\"").V(Call(shade_21, V.Undef, col_149, ((V)(0.5)))).S("\" stroke-width=\"0.75\"/><path d=\"").S(sm_155.Str).S("\" transform=\"translate(0.7 0)\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.16\" stroke-width=\"0.4\"/></g>").End()));
return default;
}, 4, "chan", false);
concreteFloor_84 = Fn((V _self165, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
V R_172 = default;
V T_173 = default;
JsStrBuf s_174 = null;
V J_175 = default;
JsStrBuf cr_176 = null;
double u_177 = 0;
double v_178 = 0;
V cable_179 = default;
V tape_180 = default;
V c1_181 = default;
V c2_182 = default;
if (_self165.IsNullish) _self165 = GlobalV;
R_172 = Call(rng_40, V.Undef, ((V)("concrete5")));
T_173 = ((V)("M14 0H66L80 56H0Z"));
s_174 = new JsStrBuf(JsStrBuf.Begin().S("<defs><linearGradient id=\"cf0\" x1=\"0\" y1=\"0\" x2=\"0.3\" y2=\"1\"><stop offset=\"0\" stop-color=\"#aba79f\"/><stop offset=\"1\" stop-color=\"#8f8b84\"/></linearGradient><clipPath id=\"cfc\"><path d=\"").V(T_173).S("\"/></clipPath>").V(Call(BLUR_56, V.Undef, ((V)("cfb")), ((V)(2D)))).S("</defs><g clip-path=\"url(#cfc)\"><path d=\"").V(T_173).S("\" fill=\"url(#cf0)\"/>").End());
s_174.S("<g filter=\"url(#cfb)\">");
Call(rep_38, V.Undef, ((V)(18D)), Fn((V _arrowThis190, int _argc183, V i_189, V _a186, V _a187, V _a188, V[] _rest184) => {
Tup q_191 = default;
q_191 = CallT(px_82, V.Undef, Call(R_172, V.Undef), Call(R_172, V.Undef));
s_174.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, q_191.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_191.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D + (ToNum(Call(R_172, V.Undef)) * 9D)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2D + (ToNum(Call(R_172, V.Undef)) * 4D)))))).S("\" fill=\"").S((NumTruthy((ToNum(i_189) % 2D)) ? "#bdb9b0" : "#7f7b74")).S("\" opacity=\"0.35\"/>");
return default;
}, 1, "", true));
s_174.S("</g>");
Call(rep_38, V.Undef, ((V)(90D)), Fn((V _arrowThis199, int _argc192, V i_198, V _a195, V _a196, V _a197, V[] _rest193) => {
Tup q_200 = default;
q_200 = CallT(px_82, V.Undef, Call(R_172, V.Undef), Call(R_172, V.Undef));
s_174.S("<circle cx=\"").V(Call(f1_23, V.Undef, q_200.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_200.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.12 + (ToNum(Call(R_172, V.Undef)) * 0.25)))))).S("\" fill=\"").S((NumTruthy((ToNum(i_198) % 3D)) ? "#6f6b65" : "#d4d0c8")).S("\" opacity=\"0.5\"/>");
return default;
}, 1, "", true));
J_175 = Fn((V _arrowThis209, int _argc201, V a_207, V b_208, V _a205, V _a206, V[] _rest202) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(a_207).S("L").V(b_208).S("\" stroke=\"#6b675f\" stroke-width=\"0.5\"/><path d=\"M").V(a_207).S("L").V(b_208).S("\" stroke=\"#cfcbc2\" stroke-width=\"0.3\" transform=\"translate(0.45 0.35)\"/>").End()));
}, 2, "", true);
s_174.V(Add(Add(Call(J_175, V.Undef, Call(PU_83, V.Undef, ((V)((1D / 3D))), ((V)(0D))), Call(PU_83, V.Undef, ((V)((1D / 3D))), ((V)(1D)))), Call(J_175, V.Undef, Call(PU_83, V.Undef, ((V)((2D / 3D))), ((V)(0D))), Call(PU_83, V.Undef, ((V)((2D / 3D))), ((V)(1D))))), Call(J_175, V.Undef, Call(PU_83, V.Undef, ((V)(0D)), ((V)(0.45))), Call(PU_83, V.Undef, ((V)(1D)), ((V)(0.45))))));
cr_176 = new JsStrBuf(JsStrBuf.Begin().S("M").V(Call(PU_83, V.Undef, ((V)(0.55)), ((V)(0.12)))).End());
u_177 = 0.55;
v_178 = 0.12;
Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis216, int _argc210, V _a212, V _a213, V _a214, V _a215, V[] _rest211) => {
u_177 = (u_177 + ((ToNum(Call(R_172, V.Undef)) - 0.45) * 0.05));
v_178 = (v_178 + (0.035 + (ToNum(Call(R_172, V.Undef)) * 0.02)));
cr_176.S("L").V(Call(PU_83, V.Undef, ((V)(u_177)), ((V)(v_178))));
return default;
}, 0, "", true));
s_174.S("<path d=\"").S(cr_176.Str).S("\" fill=\"none\" stroke=\"#5f5b55\" stroke-width=\"0.32\" opacity=\"0.8\"/><path d=\"").S(cr_176.Str).S("\" fill=\"none\" stroke=\"#d8d4cc\" stroke-width=\"0.2\" transform=\"translate(0.3 0.25)\" opacity=\"0.6\"/>");
cable_179 = Fn((V _arrowThis226, int _argc217, V pts_223, V col_224, V w_225, V _a222, V[] _rest218) => {
JsStrBuf d_227 = null;
d_227 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(PU_83, V.Undef, GetIdx(GetIdx(pts_223, 0D), 0D), GetIdx(GetIdx(pts_223, 0D), 1D))).End());
{
double i_228 = 0;
i_228 = 1D;
while (true) {
if (!((i_228 < (ToNum(GetC(pts_223, "length", ref _ic[6])) - 1D)))) break;
Tup m_230 = default;
m_230 = new Tup(((V)((ToNum(Add(GetIdx(GetIdx(pts_223, i_228), 0D), GetIdx(GetIdx(pts_223, (i_228 + 1D)), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetIdx(pts_223, i_228), 1D), GetIdx(GetIdx(pts_223, (i_228 + 1D)), 1D))) / 2D))));
d_227.S("Q").V(Call(PU_83, V.Undef, GetIdx(GetIdx(pts_223, i_228), 0D), GetIdx(GetIdx(pts_223, i_228), 1D))).S(" ").V(Call(PU_83, V.Undef, m_230.Get(0), m_230.Get(1)));
i_228++;
}
}
d_227.S("L").V(Call(PU_83, V.Undef, GetIdx(GetIdx(pts_223, (ToNum(GetC(pts_223, "length", ref _ic[7])) - 1D)), 0D), GetIdx(GetIdx(pts_223, (ToNum(GetC(pts_223, "length", ref _ic[8])) - 1D)), 1D)));
return ((V)(JsStrBuf.Begin().S("<path d=\"").S(d_227.Str).S("\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.28\" stroke-width=\"").V(Add(w_225, ((V)(0.6)))).S("\" transform=\"translate(0.4 0.5)\" stroke-linecap=\"round\"/><path d=\"").S(d_227.Str).S("\" fill=\"none\" stroke=\"").V(col_224).S("\" stroke-width=\"").V(w_225).S("\" stroke-linecap=\"round\"/><path d=\"").S(d_227.Str).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.3\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_225) * 0.3))))).S("\" transform=\"translate(-0.2 -0.25)\" stroke-linecap=\"round\"/>").End()));
return default;
}, 3, "", true);
tape_180 = Fn((V _arrowThis241, int _argc231, V u_237, V v_238, V du_239, V dv_240, V[] _rest232) => {
V L_242 = default;
double tu_243 = 0;
double tv_244 = 0;
double nu_245 = 0;
double nv_246 = 0;
double a_247 = 0;
double b_248 = 0;
V C_249 = default;
L_242 = (((V)(Hypot(ToNum(du_239), ToNum(dv_240)))) is var _t250 && Truthy(_t250) ? _t250 : ((V)(1D)));
tu_243 = (ToNum(du_239) / ToNum(L_242));
tv_244 = (ToNum(dv_240) / ToNum(L_242));
nu_245 = (-tv_244);
nv_246 = tu_243;
a_247 = 0.05;
b_248 = 0.022;
C_249 = Arr(Arr(((V)((ToNum(Add(u_237, ((V)((nu_245 * a_247))))) - (tu_243 * b_248)))), ((V)((ToNum(Add(v_238, ((V)(((nv_246 * a_247) * 1.4))))) - (tv_244 * b_248))))), Arr(Add(Add(u_237, ((V)((nu_245 * a_247)))), ((V)((tu_243 * b_248)))), Add(Add(v_238, ((V)(((nv_246 * a_247) * 1.4)))), ((V)((tv_244 * b_248))))), Arr(((V)(((ToNum(u_237) - (nu_245 * a_247)) + (tu_243 * b_248)))), ((V)(((ToNum(v_238) - ((nv_246 * a_247) * 1.4)) + (tv_244 * b_248))))), Arr(((V)(((ToNum(u_237) - (nu_245 * a_247)) - (tu_243 * b_248)))), ((V)(((ToNum(v_238) - ((nv_246 * a_247) * 1.4)) - (tv_244 * b_248))))));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(C_249, "map", ref _ic[9], Fn((V _arrowThis258, int _argc251, V q_257, V _a254, V _a255, V _a256, V[] _rest252) => {
return Call(PU_83, V.Undef, GetIdx(q_257, 0D), GetIdx(q_257, 1D));
}, 1, "", true)), "join", ref _ic[10], ((V)("L")))).S("Z\" fill=\"#c3c6c9\" stroke=\"#8f9297\" stroke-width=\"0.25\" opacity=\"0.95\"/><path d=\"M").V(Call(PU_83, V.Undef, ((V)((ToNum(Add(GetIdx(GetIdx(C_249, 0D), 0D), GetIdx(GetIdx(C_249, 1D), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetIdx(C_249, 0D), 1D), GetIdx(GetIdx(C_249, 1D), 1D))) / 2D))))).S("L").V(Call(PU_83, V.Undef, ((V)((ToNum(Add(GetIdx(GetIdx(C_249, 2D), 0D), GetIdx(GetIdx(C_249, 3D), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetIdx(C_249, 2D), 1D), GetIdx(GetIdx(C_249, 3D), 1D))) / 2D))))).S("\" stroke=\"#e4e6e8\" stroke-width=\"0.3\" opacity=\"0.8\"/>").End()));
return default;
}, 4, "", true);
c1_181 = Arr(Arr(((V)(0.08)), ((V)((-0.05)))), Arr(((V)(0.1)), ((V)(0.35))), Arr(((V)(0.12)), ((V)(0.62))), Arr(((V)(0.22)), ((V)(0.78))), Arr(((V)(0.5)), ((V)(0.82))), Arr(((V)(1.05)), ((V)(0.84))));
c2_182 = Arr(Arr(((V)(0.7)), ((V)((-0.05)))), Arr(((V)(0.74)), ((V)(0.3))), Arr(((V)(0.78)), ((V)(0.55))), Arr(((V)(0.9)), ((V)(0.62))), Arr(((V)(1.05)), ((V)(0.64))));
s_174.V(Add(Call(cable_179, V.Undef, c1_181, ((V)("#1e1f22")), ((V)(1.15))), Call(cable_179, V.Undef, c2_182, ((V)("#e8742a")), ((V)(0.95)))));
InvokeC(Arr(Arr(((V)(0.1)), ((V)(0.18)), ((V)(0.02)), ((V)(1D))), Arr(((V)(0.12)), ((V)(0.52)), ((V)(0.02)), ((V)(1D))), Arr(((V)(0.36)), ((V)(0.81)), ((V)(1D)), ((V)(0.05))), Arr(((V)(0.74)), ((V)(0.83)), ((V)(1D)), ((V)(0.02))), Arr(((V)(0.745)), ((V)(0.15)), ((V)(0.04)), ((V)(1D))), Arr(((V)(0.86)), ((V)(0.61)), ((V)(1D)), ((V)(0.2)))), "forEach", ref _ic[11], Fn((V _arrowThis274, int _argc259, V _a261, V _a262, V _a263, V _a264, V[] _rest260) => {
V u_267 = default;
V v_269 = default;
V du_271 = default;
V dv_273 = default;
{ V _t265 = ListOf(_a261);
{ V _t266 = GetIdx(_t265, 0D);
u_267 = _t266; }
{ V _t268 = GetIdx(_t265, 1D);
v_269 = _t268; }
{ V _t270 = GetIdx(_t265, 2D);
du_271 = _t270; }
{ V _t272 = GetIdx(_t265, 3D);
dv_273 = _t272; }
}
return ((V)(s_174.V(Call(tape_180, V.Undef, u_267, v_269, du_271, dv_273)).Str));
}, 1, "", true));
return ((V)(string.Concat(s_174.Str, "</g>")));
return default;
}, 0, "concreteFloor", false);
obsidianWall_85 = Fn((V _self275, int _argc276, V _a278, V _a279, V _a280, V _a281, V[] _rest277) => {
V R_282 = default;
JsStrBuf s_283 = null;
if (_self275.IsNullish) _self275 = GlobalV;
R_282 = Call(rng_40, V.Undef, ((V)("obsidian")));
s_283 = new JsStrBuf("<defs><linearGradient id=\"og0\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1d1b24\"/><stop offset=\"1\" stop-color=\"#0c0b10\"/></linearGradient><pattern id=\"ofab\" width=\"1.6\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.4\" cy=\"0.4\" r=\"0.22\" fill=\"#ffffff\" fill-opacity=\"0.035\"/><circle cx=\"1.2\" cy=\"1.2\" r=\"0.22\" fill=\"#000000\" fill-opacity=\"0.3\"/></pattern><linearGradient id=\"osh\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"1\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs>");
s_283.S("<rect width=\"80\" height=\"56\" fill=\"#08070b\"/>");
{
double j_284 = 0;
j_284 = 0D;
while (true) {
if (!((j_284 < 4D))) break;
{
double i_286 = 0;
i_286 = 0D;
while (true) {
if (!((i_286 < 5D))) break;
double x_288 = 0;
double y_289 = 0;
double w_290 = 0;
double h_291 = 0;
double a_292 = 0;
double gx_293 = 0;
x_288 = ((i_286 * 16D) + 0.5);
y_289 = ((j_284 * 14D) + 0.5);
w_290 = 15D;
h_291 = 13D;
s_283.S("<rect x=\"").N(x_288).S("\" y=\"").N(y_289).S("\" width=\"").N(w_290).S("\" height=\"").N(h_291).S("\" rx=\"0.9\" fill=\"url(#og0)\"/><path d=\"M").N((x_288 + 0.5)).S(" ").N(((y_289 + h_291) - 0.6)).S("V").N((y_289 + 0.5)).S("H").N(((x_288 + w_290) - 0.6)).S("\" fill=\"none\" stroke=\"#3a3842\" stroke-width=\"0.45\"/><path d=\"M").N((x_288 + 0.6)).S(" ").N(((y_289 + h_291) - 0.4)).S("H").N(((x_288 + w_290) - 0.4)).S("V").N((y_289 + 0.6)).S("\" fill=\"none\" stroke=\"#020203\" stroke-width=\"0.55\"/>");
a_292 = ((ToNum(Call(R_282, V.Undef)) * 0.8) - 0.4);
gx_293 = ((x_288 + 2D) + (ToNum(Call(R_282, V.Undef)) * 9D));
s_283.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(gx_293)))).S(" ").N((y_289 + 1D)).S("L").V(Call(f1_23, V.Undef, ((V)((gx_293 + 3D))))).S(" ").N((y_289 + 1D)).S("L").V(Call(f1_23, V.Undef, ((V)(((gx_293 + 3D) + (h_291 * a_292)))))).S(" ").N(((y_289 + h_291) - 1D)).S("L").V(Call(f1_23, V.Undef, ((V)((gx_293 + (h_291 * a_292)))))).S(" ").N(((y_289 + h_291) - 1D)).S("Z\" fill=\"#ffffff\" opacity=\"").V(Call(f1_23, V.Undef, ((V)((0.012 + (ToNum(Call(R_282, V.Undef)) * 0.022)))))).S("\"/>");
i_286++;
}
}
j_284++;
}
}
s_283.S("<rect width=\"80\" height=\"56\" fill=\"url(#ofab)\"/>");
Call(rep_38, V.Undef, ((V)(78D)), Fn((V _arrowThis301, int _argc294, V i_300, V _a297, V _a298, V _a299, V[] _rest295) => {
double x_302 = 0;
double y_303 = 0;
double r_304 = 0;
V col_305 = default;
V d_306 = default;
double b_307 = 0;
x_302 = (ToNum(Call(R_282, V.Undef)) * 80D);
y_303 = (ToNum(Call(R_282, V.Undef)) * 56D);
r_304 = (0.16 + (ToNum(Call(R_282, V.Undef)) * 0.3));
col_305 = GetIdx(Arr(((V)("#ffffff")), ((V)("#d6e8ff")), ((V)("#fff2d6")), ((V)("#cfe0ff"))), (ToNum(i_300) % 4D));
d_306 = InvokeC(((V)((1.6 + (ToNum(Call(R_282, V.Undef)) * 2.8)))), "toFixed", ref _ic[12], ((V)(2D)));
b_307 = (-(ToNum(Call(R_282, V.Undef)) * 4D));
if ((r_304 > 0.38)) {
s_283.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_302)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_303)))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_304 * 3D))))).S("\" fill=\"").V(col_305).S("\" opacity=\"0.15\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.04;0.22;0.04")), d_306, ((V)(b_307)))).S("</circle>");
}
s_283.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_302)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_303)))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(r_304)))).S("\" fill=\"").V(col_305).S("\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.25;1;0.25")), d_306, ((V)(b_307)))).S("</circle>");
return default;
}, 1, "", true));
s_283.S("<g opacity=\"0\"><rect x=\"-6\" y=\"-0.3\" width=\"12\" height=\"0.6\" rx=\"0.3\" fill=\"url(#osh)\" transform=\"translate(14 8) rotate(24)\"/>").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)(9D)), ((V)(0D)), ((V)("0;0.78;0.82;0.88;1")))).V(Call(at_54, V.Undef, ((V)("translate")), ((V)("0 0;0 0;14 7;24 12;24 12")), ((V)(9D)))).S("</g>");
return ((V)(s_283.Str));
return default;
}, 0, "obsidianWall", false);
trackLight_86 = Fn((V _self308, int _argc309, V _a311, V _a312, V _a313, V _a314, V[] _rest310) => {
JsStrBuf s_315 = null;
if (_self308.IsNullish) _self308 = GlobalV;
s_315 = new JsStrBuf("<defs><linearGradient id=\"tcone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3cf\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-color=\"#fff3cf\" stop-opacity=\"0\"/></linearGradient><linearGradient id=\"tcan\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#4a4d55\"/><stop offset=\"0.35\" stop-color=\"#2a2c32\"/><stop offset=\"1\" stop-color=\"#121316\"/></linearGradient><radialGradient id=\"tlens\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"1\" stop-color=\"#ffd98a\"/></radialGradient></defs>");
InvokeC(Arr(((V)(14D)), ((V)(66D))), "forEach", ref _ic[13], Fn((V _arrowThis323, int _argc316, V x_322, V _a319, V _a320, V _a321, V[] _rest317) => {
return ((V)(s_315.S("<path d=\"M").V(x_322).S(" 0V8\" stroke=\"#6a6d75\" stroke-width=\"0.6\"/><rect x=\"").N((ToNum(x_322) - 2D)).S("\" y=\"-0.2\" width=\"4\" height=\"1.4\" rx=\"0.4\" fill=\"#2a2c32\"/>").Str));
}, 1, "", true));
s_315.S("<path d=\"M8 9L11 7.3H75L72 9Z\" fill=\"#3a3c42\" stroke=\"#121316\" stroke-width=\"0.3\"/><rect x=\"8\" y=\"9\" width=\"64\" height=\"3.6\" fill=\"#1d1e22\" stroke=\"#0a0a0c\" stroke-width=\"0.3\"/><path d=\"M8.4 9.3H71.6\" stroke=\"#6a6d75\" stroke-width=\"0.35\"/><path d=\"M72 9L75 7.3V10.9L72 12.6Z\" fill=\"#141518\"/>");
InvokeC(Arr(Arr(((V)(18D)), ((V)((-16D)))), Arr(((V)(33D)), ((V)(8D))), Arr(((V)(48D)), ((V)((-8D)))), Arr(((V)(63D)), ((V)(15D)))), "forEach", ref _ic[16], Fn((V _arrowThis336, int _argc324, V _a326, V i_330, V _a328, V _a329, V[] _rest325) => {
double b_337 = 0;
V x_333 = default;
V a_335 = default;
{ V _t331 = ListOf(_a326);
{ V _t332 = GetIdx(_t331, 0D);
x_333 = _t332; }
{ V _t334 = GetIdx(_t331, 1D);
a_335 = _t334; }
}
b_337 = (-(ToNum(i_330) * 1.4));
s_315.S("<rect x=\"").N((ToNum(x_333) - 1.6)).S("\" y=\"12.6\" width=\"3.2\" height=\"2\" fill=\"#2a2b30\"/><g transform=\"rotate(").V(a_335).S(" ").V(x_333).S(" 19)\"><path d=\"M").N((ToNum(x_333) - 2.4)).S(" 26.4L").N((ToNum(x_333) - 12D)).S(" 60H").V(Add(x_333, ((V)(12D)))).S("L").V(Add(x_333, ((V)(2.4)))).S(" 26.4Z\" fill=\"url(#tcone)\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.15;0.7;0.15")), ((V)(6.4)), ((V)(b_337)))).S("</path>").S("<path d=\"M").N((ToNum(x_333) - 4.4)).S(" 14.6V20M").V(Add(x_333, ((V)(4.4)))).S(" 14.6V20M").N((ToNum(x_333) - 4.4)).S(" 14.6H").V(Add(x_333, ((V)(4.4)))).S("\" fill=\"none\" stroke=\"#2a2b30\" stroke-width=\"1.1\" stroke-linecap=\"round\"/><rect x=\"").N((ToNum(x_333) - 3.6)).S("\" y=\"15.6\" width=\"7.2\" height=\"10.5\" rx=\"1.6\" fill=\"url(#tcan)\" stroke=\"#0a0a0c\" stroke-width=\"0.3\"/>").V(InvokeC(InvokeC(Arr(((V)(16.8)), ((V)(17.9)), ((V)(19D)), ((V)(20.1))), "map", ref _ic[14], Fn((V _arrowThis345, int _argc338, V y_344, V _a341, V _a342, V _a343, V[] _rest339) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(x_333) - 3.2)).S(" ").V(y_344).S("H").V(Add(x_333, ((V)(3.2)))).S("\" stroke=\"#5a5d64\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _ic[15], ((V)("")))).S("<circle cx=\"").N((ToNum(x_333) - 4.4)).S("\" cy=\"19.6\" r=\"0.7\" fill=\"#6a6d75\"/><circle cx=\"").V(Add(x_333, ((V)(4.4)))).S("\" cy=\"19.6\" r=\"0.7\" fill=\"#6a6d75\"/>").S("<ellipse cx=\"").V(x_333).S("\" cy=\"26.1\" rx=\"3.7\" ry=\"1.25\" fill=\"#0e0f12\" stroke=\"#6a6d75\" stroke-width=\"0.35\"/><ellipse cx=\"").V(x_333).S("\" cy=\"26.1\" rx=\"2.7\" ry=\"0.9\" fill=\"url(#tlens)\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.35;1;0.35")), ((V)(6.4)), ((V)(b_337)))).S("</ellipse></g>");
return default;
}, 2, "", true));
s_315.S("<circle cx=\"74\" cy=\"10.8\" r=\"0.5\" fill=\"#ffd66b\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), ((V)(6.4)))).S("</circle>");
return ((V)(s_315.Str));
return default;
}, 0, "trackLight", false);
auroraHalo_87 = Fn((V _self346, int _argc347, V _a349, V _a350, V _a351, V _a352, V[] _rest348) => {
double cx_353 = 0;
double cy_354 = 0;
double rx_355 = 0;
double ry_356 = 0;
V CS_357 = default;
V pt2_358 = default;
JsStrBuf s_359 = null;
V rib_360 = default;
if (_self346.IsNullish) _self346 = GlobalV;
cx_353 = 40D;
cy_354 = 17D;
rx_355 = 27D;
ry_356 = 7D;
CS_357 = Arr(((V)("#5effb0")), ((V)("#4fe0d0")), ((V)("#8f7bff")), ((V)("#ff6ad5")), ((V)("#6ac8ff")), ((V)("#5effb0")));
pt2_358 = FnTup((V _arrowThis368, int _argc361, V a_367, V _a364, V _a365, V _a366, V[] _rest362) => {
return new Tup(((V)((cx_353 + (rx_355 * FdLibm.Cos(ToNum(a_367)))))), ((V)((cy_354 + (ry_356 * FdLibm.Sin(ToNum(a_367)))))));
}, 1, "", true);
s_359 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(Call(BLUR_56, V.Undef, ((V)("ab")), ((V)(1.2)))).V(InvokeC(Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis376, int _argc369, V i_375, V _a372, V _a373, V _a374, V[] _rest370) => {
return ((V)(JsStrBuf.Begin().S("<linearGradient id=\"au").V(i_375).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"").V(GetK(CS_357, i_375)).S("\" stop-opacity=\"0.85\">").V(Call(an_51, V.Undef, ((V)("stop-color")), InvokeC(InvokeC(InvokeC(CS_357, "slice", ref _ic[18], i_375), "concat", ref _ic[19], InvokeC(CS_357, "slice", ref _ic[17], ((V)(0D)), Add(i_375, ((V)(1D))))), "join", ref _ic[20], ((V)(";"))), ((V)(9D)), ((V)((-ToNum(i_375)))))).S("</stop><stop offset=\"0.55\" stop-color=\"").V(GetK(CS_357, Add(i_375, ((V)(1D))))).S("\" stop-opacity=\"0.35\">").V(Call(an_51, V.Undef, ((V)("stop-color")), InvokeC(InvokeC(InvokeC(CS_357, "slice", ref _ic[22], Add(i_375, ((V)(1D)))), "concat", ref _ic[23], InvokeC(CS_357, "slice", ref _ic[21], ((V)(0D)), Add(i_375, ((V)(2D))))), "join", ref _ic[24], ((V)(";"))), ((V)(9D)), ((V)((-ToNum(i_375)))))).S("</stop><stop offset=\"1\" stop-color=\"").V(GetK(CS_357, Add(i_375, ((V)(1D))))).S("\" stop-opacity=\"0\"/></linearGradient>").End()));
}, 1, "", true)), "join", ref _ic[25], ((V)("")))).S("<pattern id=\"aur\" width=\"1.6\" height=\"30\" patternUnits=\"userSpaceOnUse\"><rect width=\"0.5\" height=\"30\" fill=\"#ffffff\" opacity=\"0.22\"/></pattern></defs>").End());
InvokeC(Arr(Arr(((V)(22D)), ((V)(0D)), ((V)(17D)), ((V)(15D))), Arr(((V)(58D)), ((V)(0D)), ((V)(63D)), ((V)(15D))), Arr(((V)(40D)), ((V)(0D)), ((V)(40D)), ((V)(10D)))), "forEach", ref _ic[26], Fn((V _arrowThis392, int _argc377, V _a379, V _a380, V _a381, V _a382, V[] _rest378) => {
V a_385 = default;
V b_387 = default;
V c_389 = default;
V d_391 = default;
{ V _t383 = ListOf(_a379);
{ V _t384 = GetIdx(_t383, 0D);
a_385 = _t384; }
{ V _t386 = GetIdx(_t383, 1D);
b_387 = _t386; }
{ V _t388 = GetIdx(_t383, 2D);
c_389 = _t388; }
{ V _t390 = GetIdx(_t383, 3D);
d_391 = _t390; }
}
return ((V)(s_359.S("<path d=\"M").V(a_385).S(" ").V(b_387).S("L").V(c_389).S(" ").V(d_391).S("\" stroke=\"#9aa3a8\" stroke-width=\"0.35\"/>").Str));
}, 1, "", true));
rib_360 = Fn((V _arrowThis404, int _argc393, V a0_399, V a1_400, V h_401, V i_402, V[] _rest394) => {
V fr_405 = default;
V v_406 = default;
V front_403 = default;
front_403 = (_argc393 > 4 ? _rest394[0] : V.Undef);
fr_405 = Fn((V _arrowThis414, int _argc407, V ph_413, V _a410, V _a411, V _a412, V[] _rest408) => {
V top_415 = default;
V bot_416 = default;
top_415 = Call(rep_38, V.Undef, ((V)(9D)), FnTup((V _arrowThis424, int _argc417, V k_423, V _a420, V _a421, V _a422, V[] _rest418) => {
return CallT(pt2_358, V.Undef, Add(a0_399, ((V)((((ToNum(a1_400) - ToNum(a0_399)) * ToNum(k_423)) / 8D)))));
}, 1, "", true));
bot_416 = InvokeC(top_415, "map", ref _ic[27], FnTup((V _arrowThis437, int _argc425, V _a427, V k_431, V _a429, V _a430, V[] _rest426) => {
V x_434 = default;
V y_436 = default;
{ V _t432 = ListOf(_a427);
{ V _t433 = GetIdx(_t432, 0D);
x_434 = _t433; }
{ V _t435 = GetIdx(_t432, 1D);
y_436 = _t435; }
}
return new Tup(Add(x_434, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(k_431) * 0.8))), ph_413))) * 2.4)))), Add(y_436, ((V)((ToNum(h_401) * (0.75 + (0.25 * FdLibm.Sin(((ToNum(k_431) * 1.1) + (ToNum(ph_413) * 1.3))))))))));
}, 2, "", true));
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(top_415, "map", ref _ic[28], P2_42), "join", ref _ic[29], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(bot_416, "reverse", ref _ic[30]), "map", ref _ic[31], P2_42), "join", ref _ic[32], ((V)("L")))).S("Z").End()));
return default;
}, 1, "", true);
v_406 = InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1.6)), ((V)(3.2)), ((V)(0D))), "map", ref _ic[33], fr_405), "join", ref _ic[34], ((V)(";")));
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(fr_405, V.Undef, ((V)(0D)))).S("\" fill=\"url(#au").V(i_402).S(")\" opacity=\"").N((Truthy(front_403) ? 0.75 : 0.55)).S("\">").V(Call(anS_52, V.Undef, ((V)("d")), v_406, ((V)((6D + (ToNum(i_402) * 0.7)))), ((V)((-ToNum(i_402)))))).S("</path><path d=\"").V(Call(fr_405, V.Undef, ((V)(0D)))).S("\" fill=\"url(#aur)\" opacity=\"0.35\">").V(Call(anS_52, V.Undef, ((V)("d")), v_406, ((V)((6D + (ToNum(i_402) * 0.7)))), ((V)((-ToNum(i_402)))))).S("</path>").End()));
return default;
}, 5, "", true);
s_359.V(Add(Call(rib_360, V.Undef, ((V)((PI_30 * 1.05))), ((V)((PI_30 * 1.6))), ((V)(20D)), ((V)(0D))), Call(rib_360, V.Undef, ((V)((PI_30 * 1.45))), ((V)((PI_30 * 1.95))), ((V)(24D)), ((V)(1D)))));
s_359.S("<path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(PI_30))))).S("A").N(rx_355).S(" ").N(ry_356).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(0D))))).S("\" fill=\"none\" stroke=\"#7d858e\" stroke-width=\"2\"/><path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(PI_30))))).S("A").N(rx_355).S(" ").N(ry_356).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(0D))))).S("\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"0.7\" stroke-dasharray=\"3 2\" filter=\"url(#ab)\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-30")), ((V)(2.4)))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.6;0.95;0.45;1;0.5")), ((V)(1.4)))).S("</path>");
s_359.V(Add(Add(Call(rib_360, V.Undef, ((V)((PI_30 * 0.02))), ((V)((PI_30 * 0.5))), ((V)(26D)), ((V)(2D)), ((V)(1D))), Call(rib_360, V.Undef, ((V)((PI_30 * 0.45))), ((V)((PI_30 * 0.98))), ((V)(23D)), ((V)(3D)), ((V)(1D)))), Call(rib_360, V.Undef, ((V)((PI_30 * 0.25))), ((V)((PI_30 * 0.75))), ((V)(30D)), ((V)(4D)), ((V)(1D)))));
s_359.S("<path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(0D))))).S("A").N(rx_355).S(" ").N(ry_356).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(PI_30))))).S("\" fill=\"none\" stroke=\"#c9d0d6\" stroke-width=\"2.2\"/><path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(0D))))).S("A").N(rx_355).S(" ").N(ry_356).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(PI_30))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\" transform=\"translate(0 -0.7)\" opacity=\"0.8\"/><path d=\"M").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(0D))))).S("A").N(rx_355).S(" ").N(ry_356).S(" 0 0 1 ").V(Call(P2_42, V.Undef, Call(pt2_358, V.Undef, ((V)(PI_30))))).S("\" fill=\"none\" stroke=\"#5effb0\" stroke-width=\"0.8\" stroke-dasharray=\"2 1.6\" transform=\"translate(0 0.9)\" filter=\"url(#ab)\">").V(Call(an_51, V.Undef, ((V)("stroke")), InvokeC(CS_357, "join", ref _ic[35], ((V)(";"))), ((V)(8D)))).V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;30")), ((V)(2D)))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.5;1;0.7;0.6")), ((V)(1.1)))).S("</path>");
Call(rep_38, V.Undef, ((V)(8D)), Fn((V _arrowThis445, int _argc438, V i_444, V _a441, V _a442, V _a443, V[] _rest439) => {
return ((V)(s_359.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((16D + (ToNum(i_444) * 6.6)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((28D + ((ToNum(i_444) % 3D) * 6D)))))).S("\" r=\"0.45\" fill=\"#ffffff\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)((2D + ((ToNum(i_444) % 3D) * 0.5)))), ((V)(((-ToNum(i_444)) * 0.4))))).S("</circle>").Str));
}, 1, "", true));
return ((V)(s_359.Str));
return default;
}, 0, "auroraHalo", false);
blackWall_89 = Fn((V _self446, int _argc447, V _a449, V _a450, V _a451, V _a452, V[] _rest448) => {
JsStrBuf s_453 = null;
if (_self446.IsNullish) _self446 = GlobalV;
s_453 = JsStrBuf.Local("<defs><linearGradient id=\"bw0\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1c1c21\"/><stop offset=\"1\" stop-color=\"#0b0b0d\"/></linearGradient><pattern id=\"bwt\" width=\"1.4\" height=\"1.4\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.35\" cy=\"0.35\" r=\"0.2\" fill=\"#ffffff\" fill-opacity=\"0.03\"/><circle cx=\"1.05\" cy=\"1.05\" r=\"0.2\" fill=\"#000000\" fill-opacity=\"0.35\"/></pattern><linearGradient id=\"bwsh\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient><clipPath id=\"bwc\"><rect width=\"80\" height=\"56\" rx=\"4\"/></clipPath></defs><g clip-path=\"url(#bwc)\"><rect width=\"80\" height=\"56\" fill=\"url(#bw0)\"/>");
{
double i_454 = 0;
i_454 = 0D;
while (true) {
if (!((i_454 < 6D))) break;
double x_456 = 0;
x_456 = ((i_454 * 80D) / 6D);
s_453.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((x_456 + 0.4))))).S("\" y=\"0.4\" width=\"").V(Call(f1_23, V.Undef, ((V)(((80D / 6D) - 0.8))))).S("\" height=\"51\" rx=\"0.5\" fill=\"url(#bwsh)\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)(x_456)))).S(" 0V52\" stroke=\"#000000\" stroke-width=\"0.7\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)((x_456 + 0.5))))).S(" 0V52\" stroke=\"#2c2c33\" stroke-width=\"0.25\"/>");
i_454++;
}
}
return ((V)(string.Concat(s_453.Str, "<rect width=\"80\" height=\"56\" fill=\"url(#bwt)\"/><rect y=\"52\" width=\"80\" height=\"4\" fill=\"#050506\"/><path d=\"M0 52H80\" stroke=\"#30303a\" stroke-width=\"0.4\"/></g>")));
return default;
}, 0, "blackWall", false);
blackLedFloor_90 = Fn((V _self457, int _argc458, V _a460, V _a461, V _a462, V _a463, V[] _rest459) => {
V T_464 = default;
double C_465 = 0;
double R_466 = 0;
double Y0_467 = 0;
double Y1_468 = 0;
double XB_469 = 0;
double SL_470 = 0;
V q_471 = default;
V quad_472 = default;
JsStrBuf s_473 = null;
JsStrBuf t_474 = null;
if (_self457.IsNullish) _self457 = GlobalV;
T_464 = ((V)("M14 0H66L80 56H0Z"));
C_465 = 12D;
R_466 = 6D;
Y0_467 = 5.4;
Y1_468 = 53.8;
XB_469 = 15.6;
SL_470 = 0.25;
q_471 = Fn((V _arrowThis483, int _argc475, V u_481, V v_482, V _a479, V _a480, V[] _rest476) => {
double y_484 = 0;
double L_485 = 0;
double Rr_486 = 0;
y_484 = (Y0_467 + ((Y1_468 - Y0_467) * ToNum(v_482)));
L_485 = (XB_469 + ((Y1_468 - y_484) * SL_470));
Rr_486 = (80D - L_485);
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((L_485 + ((Rr_486 - L_485) * ToNum(u_481))))))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_484)))).End()));
return default;
}, 2, "", true);
quad_472 = Fn((V _arrowThis497, int _argc487, V a_493, V b_494, V c_495, V d_496, V[] _rest488) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(q_471, V.Undef, a_493, b_494)).S("L").V(Call(q_471, V.Undef, c_495, b_494)).S("L").V(Call(q_471, V.Undef, c_495, d_496)).S("L").V(Call(q_471, V.Undef, a_493, d_496)).S("Z").End()));
}, 4, "", true);
s_473 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs>").V(Call(BLUR_56, V.Undef, ((V)("blf")), ((V)(1.2)))).S("<clipPath id=\"blc\"><path d=\"").V(T_464).S("\"/></clipPath><linearGradient id=\"bl0\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#0d0d10\"/><stop offset=\"1\" stop-color=\"#050506\"/></linearGradient><linearGradient id=\"blsh\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.2\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><g clip-path=\"url(#blc)\"><path d=\"").V(T_464).S("\" fill=\"url(#bl0)\"/>").End());
t_474 = JsStrBuf.Local("");
{
double j_498 = 0;
j_498 = 0D;
while (true) {
if (!((j_498 < R_466))) break;
{
double i_500 = 0;
i_500 = 0D;
while (true) {
if (!((i_500 < C_465))) break;
double k_502 = 0;
V seq_503 = default;
double b_504 = 0;
double gu_505 = 0;
double gv_506 = 0;
k_502 = ((i_500 + (j_498 * 2D)) % ToNum(GetC(NEO_88, "length", ref _ic[36])));
seq_503 = InvokeC(InvokeC(Call(rep_38, V.Undef, GetC(NEO_88, "length", ref _ic[37]), Fn((V _arrowThis514, int _argc507, V m_513, V _a510, V _a511, V _a512, V[] _rest508) => {
return GetIdx(NEO_88, (ToNum(Add(((V)(k_502)), m_513)) % ToNum(GetC(NEO_88, "length", ref _ic[38]))));
}, 1, "", true)), "concat", ref _ic[39], GetIdx(NEO_88, k_502)), "join", ref _ic[40], ((V)(";")));
b_504 = (-ToNum(InvokeC(((V)(((i_500 + j_498) * 0.18))), "toFixed", ref _ic[41], ((V)(2D)))));
gu_505 = (0.09 / C_465);
gv_506 = (0.1 / R_466);
t_474.S("<path d=\"").V(Call(quad_472, V.Undef, ((V)(((i_500 / C_465) + gu_505))), ((V)(((j_498 / R_466) + gv_506))), ((V)((((i_500 + 1D) / C_465) - gu_505))), ((V)((((j_498 + 1D) / R_466) - gv_506))))).S("\" fill=\"").V(GetIdx(NEO_88, k_502)).S("\">").V(Call(an_51, V.Undef, ((V)("fill")), seq_503, ((V)(5.6)), ((V)(b_504)))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.4)), InvokeC(((V)((b_504 * 0.5))), "toFixed", ref _ic[42], ((V)(2D))))).S("</path>");
i_500++;
}
}
j_498++;
}
}
s_473.S("<path d=\"").V(Call(quad_472, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))).S("\" fill=\"#000000\"/><g filter=\"url(#blf)\" opacity=\"0.5\">").S(t_474.Str).S("</g>").S(t_474.Str).S("<path d=\"").V(Call(quad_472, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))).S("\" fill=\"url(#blsh)\"/><path d=\"").V(Call(quad_472, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#000000\" stroke-width=\"0.35\"/>");
return ((V)(string.Concat(s_473.Str, "</g>")));
return default;
}, 0, "blackLedFloor", false);
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[43]);
X_9 = GetC(G("window"), "House3D", ref _ic[44]);
if (!(Truthy((((RD_8 is var _t515 && !Truthy(_t515) ? _t515 : GetC(RD_8, "PLUS2", ref _ic[45])) is var _t516 && !Truthy(_t516) ? _t516 : X_9) is var _t517 && !Truthy(_t517) ? _t517 : GetC(X_9, "K", ref _ic[46]))))) {
Call(G("setTimeout"), V.Undef, boot_518.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS3", ref _ic[47]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[48]);
{ V _t519 = K_10;
if (_t519.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t519));
{ V _t520 = Get(_t519, "solid");
solid_11 = _t520; }
{ V _t521 = Get(_t519, "box");
box_12 = _t521; }
{ V _t522 = Get(_t519, "cyl");
cyl_13 = _t522; }
{ V _t523 = Get(_t519, "ball");
ball_14 = _t523; }
{ V _t524 = Get(_t519, "slab");
slab_15 = _t524; }
{ V _t525 = Get(_t519, "slabX");
slabX_16 = _t525; }
{ V _t526 = Get(_t519, "arcW");
arcW_17 = _t526; }
{ V _t527 = Get(_t519, "disc");
disc_18 = _t527; }
{ V _t528 = Get(_t519, "prism");
prism_19 = _t528; }
{ V _t529 = Get(_t519, "prismZ");
prismZ_20 = _t529; }
{ V _t530 = Get(_t519, "shade");
shade_21 = _t530; }
{ V _t531 = Get(_t519, "mix");
mix_22 = _t531; }
{ V _t532 = Get(_t519, "f1");
f1_23 = _t532; } }
N_24 = GetC(RD_8, "N", ref _ic[49]);
em_25 = GetC(GetC(RD_8, "H", ref _ic[50]), "em", ref _ic[51]);
GOLD_26 = ((V)("#e2b14a"));
CH_27 = ((V)("#d5dde2"));
WH_28 = ((V)("#ffffff"));
GL_29 = ((V)("#cfe8f2"));
PI_30 = System.Math.PI;
SA_31 = GetC(X_9, "SA", ref _ic[52]);
CA_32 = GetC(X_9, "CA", ref _ic[53]);
mt_33 = Fn((V _arrowThis540, int _argc533, V o_539, V _a536, V _a537, V _a538, V[] _rest534) => {
return Object_assign(NewObj(1).Put("mat", ((V)("metal"))).V, (o_539 is var _t541 && Truthy(_t541) ? _t541 : NewObj(0).V));
}, 1, "", true);
wd_34 = Fn((V _arrowThis549, int _argc542, V o_548, V _a545, V _a546, V _a547, V[] _rest543) => {
return Object_assign(NewObj(1).Put("mat", ((V)("wood"))).V, (o_548 is var _t550 && Truthy(_t550) ? _t550 : NewObj(0).V));
}, 1, "", true);
cer_35 = Fn((V _arrowThis558, int _argc551, V o_557, V _a554, V _a555, V _a556, V[] _rest552) => {
return Object_assign(NewObj(1).Put("mat", ((V)("cer"))).V, (o_557 is var _t559 && Truthy(_t559) ? _t559 : NewObj(0).V));
}, 1, "", true);
fb_36 = Fn((V _arrowThis567, int _argc560, V o_566, V _a563, V _a564, V _a565, V[] _rest561) => {
return Object_assign(NewObj(2).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V, (o_566 is var _t568 && Truthy(_t568) ? _t568 : NewObj(0).V));
}, 1, "", true);
pt_37 = Fn((V _arrowThis576, int _argc569, V o_575, V _a572, V _a573, V _a574, V[] _rest570) => {
return Object_assign(NewObj(1).Put("mat", ((V)("paint"))).V, (o_575 is var _t577 && Truthy(_t577) ? _t577 : NewObj(0).V));
}, 1, "", true);
rep_38 = Fn((V _arrowThis586, int _argc578, V n_584, V f_585, V _a582, V _a583, V[] _rest579) => {
return Array_from(NewObj(1).Put("length", n_584).V, Fn((V _arrowThis595, int _argc587, V __593, V i_594, V _a591, V _a592, V[] _rest588) => {
return Call(f_585, V.Undef, i_594);
}, 2, "", true));
}, 2, "", true);
hash_39 = Fn((V _arrowThis603, int _argc596, V s_602, V _a599, V _a600, V _a601, V[] _rest597) => {
double h_604 = 0;
h_604 = 7D;
{
foreach (V _k605 in new JsIter(((V)(ToStrS(s_602))))) {
V ch_606 = default;
ch_606 = _k605;
h_604 = ((double)(ToInt32(ToNum(Add(((V)((h_604 * 31D))), InvokeC(ch_606, "charCodeAt", ref _ic[54], ((V)(0D)))))) | ToInt32(0D)));
}
}
return ((V)(System.Math.Abs(h_604)));
return default;
}, 1, "", true);
rng_40 = Fn((V _arrowThis614, int _argc607, V s_613, V _a610, V _a611, V _a612, V[] _rest608) => {
V h_615 = default;
h_615 = (Call(hash_39, V.Undef, s_613) is var _t616 && Truthy(_t616) ? _t616 : ((V)(1D)));
return Fn((V _arrowThis623, int _argc617, V _a619, V _a620, V _a621, V _a622, V[] _rest618) => {
h_615 = ((V)(((double)(ToInt32(((ToNum(h_615) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_615)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
n4_41 = Fn((V _arrowThis631, int _argc624, V v_630, V _a627, V _a628, V _a629, V[] _rest625) => {
return ((V)((Round((ToNum(v_630) * 10000D)) / 10000D)));
}, 1, "", true);
P2_42 = Fn((V _arrowThis639, int _argc632, V q_638, V _a635, V _a636, V _a637, V[] _rest633) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_638, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_638, 1D))).End()));
}, 1, "", true);
mtx_43 = Fn((V _arrowThis649, int _argc640, V o_646, V a_647, V b_648, V _a645, V[] _rest641) => {
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetIdx(a_647, 0D)) - ToNum(GetIdx(o_646, 0D))))), ((V)((ToNum(GetIdx(a_647, 1D)) - ToNum(GetIdx(o_646, 1D))))), ((V)((ToNum(GetIdx(b_648, 0D)) - ToNum(GetIdx(o_646, 0D))))), ((V)((ToNum(GetIdx(b_648, 1D)) - ToNum(GetIdx(o_646, 1D))))), GetIdx(o_646, 0D), GetIdx(o_646, 1D)), "map", ref _ic[55], n4_41), "join", ref _ic[56], ((V)(" ")))).S(")").End()));
}, 3, "", true);
plane_44 = Fn((V _arrowThis660, int _argc650, V p_656, V z_657, V y_658, V x0_659, V[] _rest651) => {
x0_659 = (x0_659 is var _t661 && Truthy(_t661) ? _t661 : ((V)(0D)));
if (((ToNum(CallT(p_656, V.Undef, x0_659, y_658, Add(z_657, ((V)(1D)))).Get(1)) - ToNum(CallT(p_656, V.Undef, x0_659, y_658, z_657).Get(1))) <= 0.002)) {
return ((V)("scale(0)"));
}
return Call(mtx_43, V.Undef, Call(p_656, V.Undef, x0_659, y_658, z_657), Call(p_656, V.Undef, Add(x0_659, ((V)(1D))), y_658, z_657), Call(p_656, V.Undef, x0_659, ((V)((ToNum(y_658) - 1D))), z_657));
return default;
}, 4, "", true);
planeX_45 = Fn((V _arrowThis672, int _argc662, V p_668, V x_669, V y_670, V z0_671, V[] _rest663) => {
return (((ToNum(CallT(p_668, V.Undef, Add(x_669, ((V)(1D))), y_670, z0_671).Get(1)) - ToNum(CallT(p_668, V.Undef, x_669, y_670, z0_671).Get(1))) <= 0.002) ? ((V)("scale(0)")) : Call(mtx_43, V.Undef, Call(p_668, V.Undef, x_669, y_670, z0_671), Call(p_668, V.Undef, x_669, y_670, Add(z0_671, ((V)(1D)))), Call(p_668, V.Undef, x_669, ((V)((ToNum(y_670) - 1D))), z0_671)));
}, 4, "", true);
planeH_46 = Fn((V _arrowThis683, int _argc673, V p_679, V y_680, V x0_681, V z0_682, V[] _rest674) => {
x0_681 = (x0_681 is var _t684 && Truthy(_t684) ? _t684 : ((V)(0D)));
z0_682 = (z0_682 is var _t685 && Truthy(_t685) ? _t685 : ((V)(0D)));
return Call(mtx_43, V.Undef, Call(p_679, V.Undef, x0_681, y_680, z0_682), Call(p_679, V.Undef, Add(x0_681, ((V)(1D))), y_680, z0_682), Call(p_679, V.Undef, x0_681, y_680, Add(z0_682, ((V)(1D)))));
return default;
}, 4, "", true);
kOf_47 = Fn((V _arrowThis693, int _argc686, V p_692, V _a689, V _a690, V _a691, V[] _rest687) => {
return ((V)(((ToNum(CallT(p_692, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_692, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(CA_32))));
}, 1, "", true);
kt_48 = Fn((V _arrowThis701, int _argc694, V n_700, V _a697, V _a698, V _a699, V[] _rest695) => {
return InvokeC(Call(rep_38, V.Undef, Add(n_700, ((V)(1D))), Fn((V _arrowThis709, int _argc702, V i_708, V _a705, V _a706, V _a707, V[] _rest703) => {
return ((V)(H710((ToNum(i_708) / ToNum(n_700)))));
}, 1, "", true)), "join", ref _ic[57], ((V)(";")));
}, 1, "", true);
SPL_49 = Fn((V _arrowThis718, int _argc711, V n_717, V _a714, V _a715, V _a716, V[] _rest712) => {
return ((V)(JsStrBuf.Begin().S(" calcMode=\"spline\" keyTimes=\"").V(Call(kt_48, V.Undef, n_717)).S("\" keySplines=\"").V(InvokeC(Call(rep_38, V.Undef, n_717, Fn((V _arrowThis725, int _argc719, V _a721, V _a722, V _a723, V _a724, V[] _rest720) => {
return ((V)("0.42 0 0.58 1"));
}, 0, "", true)), "join", ref _ic[58], ((V)(";")))).S("\"").End()));
}, 1, "", true);
B_50 = Fn((V _arrowThis733, int _argc726, V b_732, V _a729, V _a730, V _a731, V[] _rest727) => {
return ((V)((Truthy(b_732) ? JsStrBuf.Begin().S(" begin=\"").N(H710(ToNum(b_732))).S("s\"").End() : "")));
}, 1, "", true);
an_51 = Fn((V _arrowThis745, int _argc734, V a_740, V v_741, V d_742, V b_743, V[] _rest735) => {
V kts_744 = default;
kts_744 = (_argc734 > 4 ? _rest735[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_740).S("\" values=\"").V(v_741).S("\" dur=\"").V(d_742).S("s\"").S((Truthy(kts_744) ? JsStrBuf.Begin().S(" keyTimes=\"").V(kts_744).S("\"").End() : "")).V(Call(B_50, V.Undef, b_743)).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
anS_52 = Fn((V _arrowThis756, int _argc746, V a_752, V v_753, V d_754, V b_755, V[] _rest747) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_752).S("\" values=\"").V(v_753).S("\" dur=\"").V(d_754).S("s\"").V(Call(SPL_49, V.Undef, ((V)((ToNum(GetC(InvokeC(v_753, "split", ref _ic[59], ((V)(";"))), "length", ref _ic[60])) - 1D))))).V(Call(B_50, V.Undef, b_755)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
anD_53 = Fn((V _arrowThis767, int _argc757, V a_763, V v_764, V d_765, V b_766, V[] _rest758) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_763).S("\" values=\"").V(v_764).S("\" dur=\"").V(d_765).S("s\" calcMode=\"discrete\"").V(Call(B_50, V.Undef, b_766)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
at_54 = Fn((V _arrowThis778, int _argc768, V t_774, V v_775, V d_776, V b_777, V[] _rest769) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_774).S("\" values=\"").V(v_775).S("\" dur=\"").V(d_776).S("s\"").V(Call(B_50, V.Undef, b_777)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
atS_55 = Fn((V _arrowThis789, int _argc779, V t_785, V v_786, V d_787, V b_788, V[] _rest780) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_785).S("\" values=\"").V(v_786).S("\" dur=\"").V(d_787).S("s\"").V(Call(SPL_49, V.Undef, ((V)((ToNum(GetC(InvokeC(v_786, "split", ref _ic[61], ((V)(";"))), "length", ref _ic[62])) - 1D))))).V(Call(B_50, V.Undef, b_788)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
BLUR_56 = Fn((V _arrowThis798, int _argc790, V id_796, V s_797, V _a794, V _a795, V[] _rest791) => {
return ((V)(JsStrBuf.Begin().S("<filter id=\"").V(id_796).S("\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"").V(s_797).S("\"/></filter>").End()));
}, 2, "", true);
bbOf_57 = Fn((V _arrowThis807, int _argc799, V pts_805, V m_806, V _a803, V _a804, V[] _rest800) => {
double a_808 = 0;
double b_809 = 0;
double c_810 = 0;
double d_811 = 0;
m_806 = (m_806 is var _t812 && Truthy(_t812) ? _t812 : ((V)(4D)));
a_808 = 1000000000D;
b_809 = 1000000000D;
c_810 = (-1000000000D);
d_811 = (-1000000000D);
InvokeC(pts_805, "forEach", ref _ic[63], Fn((V _arrowThis820, int _argc813, V q_819, V _a816, V _a817, V _a818, V[] _rest814) => {
a_808 = Min(a_808, ToNum(GetIdx(q_819, 0D)));
b_809 = Min(b_809, ToNum(GetIdx(q_819, 1D)));
c_810 = Max(c_810, ToNum(GetIdx(q_819, 0D)));
d_811 = Max(d_811, ToNum(GetIdx(q_819, 1D)));
return default;
}, 1, "", true));
return Arr(((V)((a_808 - ToNum(m_806)))), ((V)((b_809 - ToNum(m_806)))), Add(((V)(c_810)), m_806), Add(((V)(d_811)), m_806));
return default;
}, 2, "", true);
HULL_58 = NewRegExp(RX0, "<path d=\"([^\"]+)\" fill=\"url\\(#h[SR][^\"]*\\)\"[^>]*\\/>", "g");
tex_59 = Fn((V _arrowThis829, int _argc821, V s_827, V pats_828, V _a825, V _a826, V[] _rest822) => {
V hs_830 = default;
V o_831 = default;
hs_830 = Arr();
InvokeC(s_827, "replace", ref _ic[65], HULL_58, Fn((V _arrowThis840, int _argc832, V m_838, V d_839, V _a836, V _a837, V[] _rest833) => {
InvokeC(hs_830, "push", ref _ic[64], d_839);
return m_838;
return default;
}, 2, "", true));
if (!(Truthy(GetC(hs_830, "length", ref _ic[66])))) {
return s_827;
}
o_831 = s_827;
InvokeC(pats_828, "forEach", ref _ic[69], Fn((V _arrowThis852, int _argc841, V _a843, V _a844, V _a845, V _a846, V[] _rest842) => {
V id_849 = default;
V op_851 = default;
{ V _t847 = ListOf(_a843);
{ V _t848 = GetIdx(_t847, 0D);
id_849 = _t848; }
{ V _t850 = GetIdx(_t847, 1D);
op_851 = _t850; }
}
o_831 = ((V)(JsStrBuf.Begin().V(o_831).S("<g opacity=\"").V(op_851).S("\">").V(InvokeC(InvokeC(hs_830, "map", ref _ic[67], Fn((V _arrowThis860, int _argc853, V d_859, V _a856, V _a857, V _a858, V[] _rest854) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_859).S("\" fill=\"url(#").V(id_849).S(")\"/>").End()));
}, 1, "", true)), "join", ref _ic[68], ((V)("")))).S("</g>").End()));
return default;
}, 1, "", true));
return o_831;
return default;
}, 2, "", true);
PATS_60 = ((V)(JsStrBuf.Begin().S("<pattern id=\"p3bou\" width=\"3.4\" height=\"3.4\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.9\" cy=\"0.9\" r=\"0.62\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.55\" stroke-width=\"0.36\"/><circle cx=\"2.5\" cy=\"2.4\" r=\"0.7\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.16\" stroke-width=\"0.36\"/><circle cx=\"2.6\" cy=\"0.8\" r=\"0.42\" fill=\"#ffffff\" fill-opacity=\"0.3\"/><circle cx=\"0.9\" cy=\"2.6\" r=\"0.46\" fill=\"#000000\" fill-opacity=\"0.09\"/></pattern>").S("<pattern id=\"p3she\" width=\"4.2\" height=\"3.6\" patternUnits=\"userSpaceOnUse\"><path d=\"M0.3 1.7q0.7-1.3 1.4 0t1.4 0\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.65\" stroke-width=\"0.5\" stroke-linecap=\"round\"/><path d=\"M1.6 3.3q0.7-1.2 1.4 0t1.4 0\" fill=\"none\" stroke=\"#6a5a40\" stroke-opacity=\"0.25\" stroke-width=\"0.5\" stroke-linecap=\"round\"/></pattern>").S("<pattern id=\"p3lea\" width=\"10\" height=\"8\" patternUnits=\"userSpaceOnUse\"><path d=\"M0.6 2.4q2-0.7 3.8 0.3M5.2 5.8q1.9 0.5 3.6-0.4M2 6.6q0.8-0.4 1.6 0\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.16\" stroke-width=\"0.32\"/><circle cx=\"7.6\" cy=\"1.6\" r=\"0.3\" fill=\"#000000\" fill-opacity=\"0.12\"/><circle cx=\"3.2\" cy=\"4.4\" r=\"0.25\" fill=\"#ffffff\" fill-opacity=\"0.14\"/></pattern>").S("<linearGradient id=\"p3vel\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"0.32\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.72\" stop-color=\"#000000\" stop-opacity=\"0.16\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0.12\"/></linearGradient>").S("<radialGradient id=\"p3puff\" cx=\"45%\" cy=\"40%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.26\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.3\"/></radialGradient>").S("<linearGradient id=\"p3chan\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.24\"/><stop offset=\"0.42\" stop-color=\"#ffffff\" stop-opacity=\"0.22\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.24\"/></linearGradient>").S("<radialGradient id=\"p3nail\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#fff4c8\"/><stop offset=\"0.5\" stop-color=\"#d4a548\"/><stop offset=\"1\" stop-color=\"#7a5a1e\"/></radialGradient>").S("<linearGradient id=\"p3glass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.55\"/><stop offset=\"0.58\" stop-color=\"#ffffff\" stop-opacity=\"0.08\"/><stop offset=\"0.66\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"0.7\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"p3gold\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#fff6c8\"/><stop offset=\"0.45\" stop-color=\"#f0c24a\"/><stop offset=\"1\" stop-color=\"#9a6a14\"/></radialGradient>").End()));
CID_61 = 0D;
clipR_62 = Fn((V _arrowThis870, int _argc861, V w_867, V h_868, V r_869, V _a866, V[] _rest862) => {
V id_871 = default;
id_871 = ((V)(JsStrBuf.Begin().S("p3c").N(++CID_61).End()));
return NewObj(2).Put("id", id_871).Put("d", ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_871).S("\"><rect x=\"0\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, w_867)).S("\" height=\"").V(Call(f1_23, V.Undef, h_868)).S("\" rx=\"").V((r_869 is var _t872 && Truthy(_t872) ? _t872 : ((V)(1.5)))).S("\"/></clipPath>").End()))).V;
return default;
}, 3, "", true);
pleats_65 = Fn((V _arrowThis883, int _argc873, V rx_879, V ry_880, V col_881, V btn_882, V[] _rest874) => {
JsStrBuf d_884 = null;
d_884 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(11D)), Fn((V _arrowThis892, int _argc885, V i_891, V _a888, V _a889, V _a890, V[] _rest886) => {
double a_893 = 0;
a_893 = (PI_30 * (0.92 + (ToNum(i_891) * 0.116)));
d_884.S("M0 ").V(Call(f1_23, V.Undef, ((V)((ToNum(ry_880) * 0.3))))).S("L").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Cos(a_893) * ToNum(rx_879)) * 0.94))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Sin(a_893) * ToNum(ry_880)) * 0.94)))));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, rx_879)).S("\" ry=\"").V(Call(f1_23, V.Undef, ry_880)).S("\" fill=\"url(#p3puff)\" opacity=\"0.8\"/><path d=\"").S(d_884.Str).S("\" fill=\"none\" stroke=\"").V(Call(shade_21, V.Undef, col_881, ((V)(0.48)))).S("\" stroke-width=\"0.55\" stroke-linecap=\"round\"/><circle cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(ry_880) * 0.3))))).S("\" r=\"1.5\" fill=\"").V(btn_882).S("\" stroke=\"").V(Call(shade_21, V.Undef, btn_882, ((V)(0.55)))).S("\" stroke-width=\"0.3\"/>").End()));
return default;
}, 4, "", true);
nailRow_66 = Fn((V _arrowThis902, int _argc894, V pts_900, V sp_901, V _a898, V _a899, V[] _rest895) => {
JsStrBuf s_903 = null;
s_903 = JsStrBuf.Local("");
{
double i_904 = 0;
i_904 = 0D;
while (true) {
if (!((i_904 < (ToNum(GetC(pts_900, "length", ref _ic[70])) - 1D)))) break;
V a_906 = default;
V b_907 = default;
double L_908 = 0;
double m_909 = 0;
a_906 = GetIdx(pts_900, i_904);
b_907 = GetIdx(pts_900, (i_904 + 1D));
L_908 = Hypot((ToNum(GetIdx(b_907, 0D)) - ToNum(GetIdx(a_906, 0D))), (ToNum(GetIdx(b_907, 1D)) - ToNum(GetIdx(a_906, 1D))));
m_909 = Max(1D, Round((L_908 / ToNum(sp_901))));
{
double k_910 = 0;
k_910 = 0D;
while (true) {
if (!((k_910 < m_909))) break;
double t_912 = 0;
t_912 = (k_910 / m_909);
s_903.S("<circle cx=\"").V(Call(f1_23, V.Undef, Add(GetIdx(a_906, 0D), ((V)(((ToNum(GetIdx(b_907, 0D)) - ToNum(GetIdx(a_906, 0D))) * t_912)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetIdx(a_906, 1D), ((V)(((ToNum(GetIdx(b_907, 1D)) - ToNum(GetIdx(a_906, 1D))) * t_912)))))).S("\" r=\"0.78\" fill=\"url(#p3nail)\" stroke=\"#5a3e12\" stroke-width=\"0.2\"/>");
k_910++;
}
}
i_904++;
}
}
return ((V)(s_903.Str));
return default;
}, 2, "", true);
seatC_67 = Fn((V _arrowThis927, int _argc913, V x_919, V y_920, V z_921, V w_922, V[] _rest914) => {
V h_923 = default;
V d_924 = default;
V col_925 = default;
V o_926 = default;
h_923 = (_argc913 > 4 ? _rest914[0] : V.Undef);
d_924 = (_argc913 > 5 ? _rest914[1] : V.Undef);
col_925 = (_argc913 > 6 ? _rest914[2] : V.Undef);
o_926 = (_argc913 > 7 ? _rest914[3] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_919, z_921)).Put("a", ((V)((ToNum(w_922) / 2D)))).Put("b", ((V)((ToNum(d_924) / 2D)))).Put("r", ((V)((Min(ToNum(w_922), ToNum(d_924)) * 0.15)))).Put("rings", Arr(Arr(y_920, ((V)(1.4)), ((V)(0.97))), Arr(Add(y_920, ((V)(1.4))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_920, h_923)) - 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_920, h_923)) - 1D))), ((V)(1.4)), ((V)(0.99))), Arr(Add(y_920, h_923), ((V)(4.2)), ((V)(0.95))), Arr(Add(Add(y_920, h_923), ((V)(1.6))), ((V)(10D)), ((V)(0.85))))).Put("col", col_925).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V, (o_926 is var _t928 && Truthy(_t928) ? _t928 : NewObj(0).V)));
}, 8, "", true);
throwP_68 = Fn((V _arrowThis941, int _argc929, V x_935, V y_936, V z_937, V s_938, V[] _rest930) => {
V col_939 = default;
V o_940 = default;
col_939 = (_argc929 > 4 ? _rest930[0] : V.Undef);
o_940 = (_argc929 > 5 ? _rest930[1] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(NewObj(10).Put("ax", ((V)("z"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_935, Add(y_936, ((V)((ToNum(s_938) / 2D)))))).Put("a", ((V)((ToNum(s_938) / 2D)))).Put("b", ((V)((ToNum(s_938) / 2D)))).Put("r", ((V)((ToNum(s_938) * 0.3)))).Put("rings", Arr(Arr(((V)((ToNum(z_937) - 4.5))), ((V)(4D)), ((V)(0.82))), Arr(((V)((ToNum(z_937) - 2.6))), ((V)(1D)), ((V)(0.97))), Arr(z_937, ((V)(0D)), ((V)(1D))), Arr(Add(z_937, ((V)(2.6))), ((V)(1D)), ((V)(0.97))), Arr(Add(z_937, ((V)(4.5))), ((V)(4D)), ((V)(0.82))))).Put("col", col_939).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V, (o_940 is var _t942 && Truthy(_t942) ? _t942 : NewObj(0).V)));
}, 6, "", true);
veinsSVG_69 = Fn((V _arrowThis954, int _argc943, V R_949, V w_950, V h_951, V n_952, V[] _rest944) => {
JsStrBuf s_955 = null;
V col_953 = default;
col_953 = (_argc943 > 4 ? _rest944[0] : V.Undef);
s_955 = new JsStrBuf("");
Call(rep_38, V.Undef, n_952, Fn((V _arrowThis962, int _argc956, V _a958, V _a959, V _a960, V _a961, V[] _rest957) => {
double x_963 = 0;
double y_964 = 0;
JsStrBuf d_965 = null;
x_963 = (ToNum(Call(R_949, V.Undef)) * ToNum(w_950));
y_964 = (ToNum(Call(R_949, V.Undef)) * ToNum(h_951));
d_965 = new JsStrBuf(JsStrBuf.Begin().S("M").V(Call(f1_23, V.Undef, ((V)(x_963)))).S(" ").V(Call(f1_23, V.Undef, ((V)(y_964)))).End());
Call(rep_38, V.Undef, ((V)(4D)), Fn((V _arrowThis972, int _argc966, V _a968, V _a969, V _a970, V _a971, V[] _rest967) => {
double nx_973 = 0;
double ny_974 = 0;
nx_973 = ((x_963 + 6D) + (ToNum(Call(R_949, V.Undef)) * 14D));
ny_974 = (y_964 + ((ToNum(Call(R_949, V.Undef)) - 0.4) * 6D));
d_965.S("Q").V(Call(f1_23, V.Undef, ((V)((((x_963 + nx_973) / 2D) + ((ToNum(Call(R_949, V.Undef)) - 0.5) * 4D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((((y_964 + ny_974) / 2D) + ((ToNum(Call(R_949, V.Undef)) - 0.5) * 4D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(nx_973)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ny_974))));
x_963 = nx_973;
y_964 = ny_974;
return default;
}, 0, "", true));
s_955.S("<path d=\"").S(d_965.Str).S("\" fill=\"none\" stroke=\"").V((col_953 is var _t975 && Truthy(_t975) ? _t975 : ((V)("#b9ae98")))).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.25 + (ToNum(Call(R_949, V.Undef)) * 0.35)))))).S("\" opacity=\"0.6\"/>");
return default;
}, 0, "", true));
return ((V)(s_955.Str));
return default;
}, 5, "", true);
Set(N_24, "chester", Fn((V _arrowThis983, int _argc976, V S_982, V _a979, V _a980, V _a981, V[] _rest977) => {
V n_984 = default;
V ch_985 = default;
V gold_986 = default;
V lea_987 = default;
V bou_988 = default;
V mar_989 = default;
double SW_990 = 0;
double AW_991 = 0;
double Wd_992 = 0;
double Dp_993 = 0;
double B0_994 = 0;
double RT_995 = 0;
double ST_996 = 0;
double CT_997 = 0;
double TOP_998 = 0;
double BZ0_999 = 0;
double BZ1_1000 = 0;
double ZF_1001 = 0;
V xs_1002 = default;
double xl_1003 = 0;
double xr_1004 = 0;
V legc_1005 = default;
V F_1006 = default;
V BT_1007 = default;
V pats_1008 = default;
double rollY_1009 = 0;
double rA_1010 = 0;
double rB_1011 = 0;
V rX_1012 = default;
double z0_1013 = 0;
V arm_1014 = default;
V D_1015 = default;
V pal_1016 = default;
n_984 = (GetC(S_982, "n", ref _ic[71]) is var _t1017 && Truthy(_t1017) ? _t1017 : ((V)(3D)));
ch_985 = (SEqS(GetC(S_982, "st", ref _ic[72]), "channel") ? V.True : V.False);
gold_986 = (!(!(Truthy(GetC(S_982, "gold", ref _ic[73])))) ? V.True : V.False);
lea_987 = (!(!(Truthy(GetC(S_982, "leather", ref _ic[74])))) ? V.True : V.False);
bou_988 = (!(!(Truthy(GetC(S_982, "boucle", ref _ic[75])))) ? V.True : V.False);
mar_989 = GetC(S_982, "plinth", ref _ic[76]);
SW_990 = 58D;
AW_991 = (Truthy(ch_985) ? 21D : 24D);
Wd_992 = ((ToNum(n_984) * SW_990) + (AW_991 * 2D));
Dp_993 = 94D;
B0_994 = (Truthy(mar_989) ? 13D : 9D);
RT_995 = (B0_994 + 13D);
ST_996 = (RT_995 + 9D);
CT_997 = (ST_996 + 13D);
TOP_998 = (RT_995 + (Truthy(ch_985) ? 50D : 46D));
BZ0_999 = ((-Dp_993) / 2D);
BZ1_1000 = (BZ0_999 + 18D);
ZF_1001 = (Dp_993 / 2D);
xs_1002 = Call(rep_38, V.Undef, n_984, Fn((V _arrowThis1025, int _argc1018, V i_1024, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
return ((V)(((((-Wd_992) / 2D) + AW_991) + (SW_990 * ToNum(Add(i_1024, ((V)(0.5))))))));
}, 1, "", true));
xl_1003 = (((-Wd_992) / 2D) + AW_991);
xr_1004 = ((Wd_992 / 2D) - AW_991);
legc_1005 = (Truthy(gold_986) ? GOLD_26 : (GetC(S_982, "wood", ref _ic[77]) is var _t1026 && Truthy(_t1026) ? _t1026 : ((V)("#4a2c1a"))));
F_1006 = Fn((V _arrowThis1034, int _argc1027, V P_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
return ((GetC(P_1033, "c", ref _ic[78]) is var _t1035 && !Truthy(_t1035) ? _t1035 : GetC(GetC(P_1033, "c", ref _ic[79]), "a", ref _ic[80])) is var _t1036 && Truthy(_t1036) ? _t1036 : GetC(P_1033, "a", ref _ic[81]));
}, 1, "", true);
BT_1007 = Fn((V _arrowThis1044, int _argc1037, V P_1043, V _a1040, V _a1041, V _a1042, V[] _rest1038) => {
return (Truthy(gold_986) ? ((V)("#f0c24a")) : Call(shade_21, V.Undef, Call(F_1006, V.Undef, P_1043), ((V)((Truthy(lea_987) ? 0.62 : 0.72)))));
}, 1, "", true);
pats_1008 = (Truthy(lea_987) ? Arr(Arr(((V)("p3lea")), ((V)(0.8))), Arr(((V)("p3vel")), ((V)(0.6)))) : (Truthy(bou_988) ? Arr(Arr(((V)("p3bou")), ((V)(0.55))), Arr(((V)("p3vel")), ((V)(0.3)))) : Arr(Arr(((V)("p3vel")), ((V)(0.55))))));
rollY_1009 = (TOP_998 - (Truthy(ch_985) ? 5D : 6D));
rA_1010 = (Truthy(ch_985) ? (AW_991 / 2D) : ((AW_991 / 2D) + 3.2));
rB_1011 = (Truthy(ch_985) ? 6D : 7.6);
rX_1012 = Fn((V _arrowThis1052, int _argc1045, V sg_1051, V _a1048, V _a1049, V _a1050, V[] _rest1046) => {
return ((V)((ToNum(sg_1051) * (((Wd_992 / 2D) - (AW_991 / 2D)) + (Truthy(ch_985) ? 0D : 3D)))));
}, 1, "", true);
z0_1013 = (BZ0_999 + 3D);
arm_1014 = FnTup((V _arrowThis1061, int _argc1053, V P_1059, V sg_1060, V _a1057, V _a1058, V[] _rest1054) => {
V f_1062 = default;
double x_1063 = 0;
f_1062 = Call(F_1006, V.Undef, P_1059);
x_1063 = (ToNum(sg_1060) * ((Wd_992 / 2D) - (AW_991 / 2D)));
return new Tup(Call(box_12, V.Undef, ((V)(x_1063)), ((V)(RT_995)), ((V)(((z0_1013 + ZF_1001) / 2D))), ((V)(AW_991)), ((V)((rollY_1009 - RT_995))), ((V)((ZF_1001 - z0_1013))), f_1062, Call(fb_36, V.Undef, NewObj(1).Put("r", ((V)(5D))).V)), Call(solid_11, V.Undef, Call(fb_36, V.Undef, NewObj(8).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(Call(rX_1012, V.Undef, sg_1060), ((V)(rollY_1009)))).Put("a", ((V)(rA_1010))).Put("b", ((V)(rB_1011))).Put("n", ((V)(18D))).Put("rings", Arr(Arr(((V)(z0_1013)), ((V)(0D)), ((V)(0.9))), Arr(((V)((z0_1013 + 2.5))), ((V)(0D)), ((V)(1D))), Arr(((V)((ZF_1001 - 0.5))), ((V)(0D)), ((V)(1D))), Arr(((V)((ZF_1001 + 2D))), ((V)(0D)), ((V)(0.9))))).Put("col", f_1062).V)));
return default;
}, 2, "", true);
D_1015 = NewObj(4).Put("w", ((V)((Wd_992 + (Truthy(ch_985) ? 4D : 10D))))).Put("d", ((V)((Dp_993 + 6D)))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_1002, "map", ref _ic[82], Fn((V _arrowThis1071, int _argc1064, V x_1070, V _a1067, V _a1068, V _a1069, V[] _rest1065) => {
return NewObj(3).Put("x", x_1070).Put("z", ((V)(((BZ1_1000 + ZF_1001) / 2D)))).Put("h", ((V)((CT_997 + 1D)))).V;
}, 1, "", true))).V;
pal_1016 = Fn((V _arrowThis1078, int _argc1072, V _a1074, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
return InvokeC(X_9, "pal", ref _ic[83], D_1015, ((V)(0D)));
}, 0, "", true);
Set(D_1015, "layers", Arr(NewObj(3).Put("back", ((V)(1D))).Put("build", FnTup((V _arrowThis1086, int _argc1079, V P_1085, V _a1082, V _a1083, V _a1084, V[] _rest1080) => {
V f_1087 = default;
f_1087 = Call(F_1006, V.Undef, P_1085);
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(RT_995)), ((V)(((BZ0_999 + BZ1_1000) / 2D))), ((V)((Wd_992 - 2D))), ((V)(((TOP_998 - RT_995) - 4D))), ((V)((BZ1_1000 - BZ0_999))), f_1087, Call(fb_36, V.Undef, NewObj(1).Put("r", ((V)(4D))).V)), Call(solid_11, V.Undef, Call(fb_36, V.Undef, NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(((BZ0_999 + BZ1_1000) / 2D))), ((V)((TOP_998 - 4D))))).Put("a", ((V)((((BZ1_1000 - BZ0_999) / 2D) + 0.6)))).Put("b", ((V)(5D))).Put("n", ((V)(16D))).Put("rings", Arr(Arr(((V)((((-Wd_992) / 2D) + 1D))), ((V)(0D)), ((V)(0.82))), Arr(((V)((((-Wd_992) / 2D) + 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)(((Wd_992 / 2D) - 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)(((Wd_992 / 2D) - 1D))), ((V)(0D)), ((V)(0.82))))).Put("col", f_1087).V)));
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1096, int _argc1088, V p_1094, V s_1095, V _a1092, V _a1093, V[] _rest1089) => {
V P_1097 = default;
V f_1098 = default;
double w_1099 = 0;
double h_1100 = 0;
P_1097 = Call(pal_1016, V.Undef);
f_1098 = Call(F_1006, V.Undef, P_1097);
w_1099 = (xr_1004 - xl_1003);
h_1100 = ((TOP_998 - 9.5) - (ST_996 + 1D));
return ((V)(JsStrBuf.Begin().V(Call(tex_59, V.Undef, s_1095, pats_1008)).S("<g transform=\"").V(Call(plane_44, V.Undef, p_1094, ((V)((BZ1_1000 + 0.1))), ((V)((TOP_998 - 9.5))), ((V)(xl_1003)))).S("\">").V((Truthy(ch_985) ? Call(chan_64, V.Undef, ((V)(w_1099)), ((V)(h_1100)), f_1098) : Call(tuft_63, V.Undef, ((V)(w_1099)), ((V)(h_1100)), f_1098, Call(BT_1007, V.Undef, P_1097), NewObj(1).Put("pleat", ((V)(1D))).V))).S("</g>").End()));
return default;
}, 2, "wrap", true)).V, NewObj(3).Put("back", ((V)(1D))).Put("build", FnTup((V _arrowThis1108, int _argc1101, V P_1107, V _a1104, V _a1105, V _a1106, V[] _rest1102) => {
return CallT(arm_1014, V.Undef, P_1107, ((V)((-1D))));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1117, int _argc1109, V p_1115, V s_1116, V _a1113, V _a1114, V[] _rest1110) => {
V P_1118 = default;
V f_1119 = default;
V o_1120 = default;
P_1118 = Call(pal_1016, V.Undef);
f_1119 = Call(F_1006, V.Undef, P_1118);
o_1120 = Call(tex_59, V.Undef, s_1116, pats_1008);
if (!(Truthy(ch_985))) {
double h_1121 = 0;
h_1121 = (((rollY_1009 - rB_1011) - 0.6) - (ST_996 + 1D));
o_1120 = ((V)(JsStrBuf.Begin().V(o_1120).S("<g transform=\"").V(Call(planeX_45, V.Undef, p_1115, ((V)((xl_1003 + 0.1))), ((V)(((rollY_1009 - rB_1011) - 0.6))), ((V)((BZ1_1000 + 1D))))).S("\">").V(Call(tuft_63, V.Undef, ((V)(((ZF_1001 - BZ1_1000) - 3D))), ((V)(h_1121)), f_1119, Call(BT_1007, V.Undef, P_1118), NewObj(1).Put("cell", ((V)(13D))).V)).S("</g><g transform=\"").V(Call(plane_44, V.Undef, p_1115, ((V)((ZF_1001 + 2.1))), ((V)(rollY_1009)), Call(rX_1012, V.Undef, ((V)((-1D)))))).S("\">").V(Call(pleats_65, V.Undef, ((V)((rA_1010 * 0.88))), ((V)((rB_1011 * 0.88))), f_1119, Call(BT_1007, V.Undef, P_1118))).S("</g>").End()));
}
if (Truthy(lea_987)) {
o_1120 = ((V)(JsStrBuf.Begin().V(o_1120).S("<g transform=\"").V(Call(plane_44, V.Undef, p_1115, ((V)((ZF_1001 + 0.25))), ((V)(0D)), ((V)((((-Wd_992) / 2D) + (AW_991 / 2D)))))).S("\">").V(Call(nailRow_66, V.Undef, Arr(Arr(((V)((((-AW_991) / 2D) + 1.6))), ((V)((-(RT_995 + 1.5))))), Arr(((V)((((-AW_991) / 2D) + 1.6))), ((V)((-(rollY_1009 - rB_1011))))), Arr(((V)(((AW_991 / 2D) - 1.6))), ((V)((-(rollY_1009 - rB_1011))))), Arr(((V)(((AW_991 / 2D) - 1.6))), ((V)((-(RT_995 + 1.5)))))), ((V)(2.3)))).S("</g>").End()));
}
return o_1120;
return default;
}, 2, "wrap", true)).V, NewObj(2).Put("build", Fn((V _arrowThis1129, int _argc1122, V P_1128, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
V f_1130 = default;
V fl_1131 = default;
V o_1132 = default;
V pc_1133 = default;
f_1130 = Call(F_1006, V.Undef, P_1128);
fl_1131 = Call(mix_22, V.Undef, f_1130, ((V)("#ffffff")), ((V)((Truthy(lea_987) ? 0.05 : 0.09))));
o_1132 = Arr();
InvokeC(xs_1002, "forEach", ref _ic[85], Fn((V _arrowThis1141, int _argc1134, V x_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
return InvokeC(o_1132, "push", ref _ic[84], Call(seatC_67, V.Undef, x_1140, ((V)(ST_996)), ((V)((((BZ1_1000 + ZF_1001) / 2D) + 1D))), ((V)((SW_990 - 2D))), ((V)((CT_997 - ST_996))), ((V)(((ZF_1001 - BZ1_1000) - 1D))), fl_1131));
}, 1, "", true));
pc_1133 = (GetC(S_982, "pil", ref _ic[86]) is var _t1142 && Truthy(_t1142) ? _t1142 : ((V)((Truthy(lea_987) ? "#e9dcc0" : (Truthy(gold_986) ? "#e9c66a" : (Truthy(bou_988) ? "#c9a35a" : "#d8b25a"))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[88], Fn((V _arrowThis1150, int _argc1143, V sg_1149, V _a1146, V _a1147, V _a1148, V[] _rest1144) => {
return InvokeC(o_1132, "push", ref _ic[87], Call(throwP_68, V.Undef, ((V)((ToNum(sg_1149) * (((Wd_992 / 2D) - AW_991) - 16D)))), ((V)((CT_997 - 1.5))), ((V)((BZ1_1000 + 5.2))), ((V)(24D)), (LtN(sg_1149, 0D) ? pc_1133 : Call(shade_21, V.Undef, pc_1133, ((V)(0.9))))));
}, 1, "", true));
if (GeN(n_984, 4D)) {
InvokeC(o_1132, "push", ref _ic[89], Call(solid_11, V.Undef, Call(fb_36, V.Undef, NewObj(8).Put("ax", ((V)("z"))).Put("sh", ((V)("rr"))).Put("c", Arr(((V)(0D)), ((V)((CT_997 + 7D))))).Put("a", ((V)(17D))).Put("b", ((V)(7.5))).Put("r", ((V)(6D))).Put("rings", Arr(Arr(((V)((BZ1_1000 + 0.6))), ((V)(3D)), ((V)(0.82))), Arr(((V)((BZ1_1000 + 2.6))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((BZ1_1000 + 5D))), ((V)(0D)), ((V)(1D))), Arr(((V)((BZ1_1000 + 7.4))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((BZ1_1000 + 9.4))), ((V)(3D)), ((V)(0.82))))).Put("col", (Truthy(gold_986) ? ((V)("#1f4f3e")) : Call(shade_21, V.Undef, pc_1133, ((V)(1.08))))).V)));
}
return o_1132;
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1159, int _argc1151, V p_1157, V s_1158, V _a1155, V _a1156, V[] _rest1152) => {
return Call(tex_59, V.Undef, s_1158, pats_1008);
}, 2, "wrap", true)).V, NewObj(2).Put("build", FnTup((V _arrowThis1167, int _argc1160, V P_1166, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
return CallT(arm_1014, V.Undef, P_1166, ((V)(1D)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1176, int _argc1168, V p_1174, V s_1175, V _a1172, V _a1173, V[] _rest1169) => {
V P_1177 = default;
V f_1178 = default;
V o_1179 = default;
P_1177 = Call(pal_1016, V.Undef);
f_1178 = Call(F_1006, V.Undef, P_1177);
o_1179 = Call(tex_59, V.Undef, s_1175, pats_1008);
if (!(Truthy(ch_985))) {
double h_1180 = 0;
h_1180 = (((rollY_1009 - rB_1011) - 0.6) - (RT_995 + 1.5));
o_1179 = ((V)(JsStrBuf.Begin().V(o_1179).S("<g transform=\"").V(Call(planeX_45, V.Undef, p_1174, ((V)(((Wd_992 / 2D) + 0.1))), ((V)(((rollY_1009 - rB_1011) - 0.6))), ((V)((z0_1013 + 1.5))))).S("\">").V(Call(tuft_63, V.Undef, ((V)(((ZF_1001 - z0_1013) - 3D))), ((V)(h_1180)), f_1178, Call(BT_1007, V.Undef, P_1177), NewObj(1).Put("cell", ((V)(13D))).V)).S("</g><g transform=\"").V(Call(plane_44, V.Undef, p_1174, ((V)((ZF_1001 + 2.1))), ((V)(rollY_1009)), Call(rX_1012, V.Undef, ((V)(1D))))).S("\">").V(Call(pleats_65, V.Undef, ((V)((rA_1010 * 0.88))), ((V)((rB_1011 * 0.88))), f_1178, Call(BT_1007, V.Undef, P_1177))).S("</g>").End()));
}
if (Truthy(lea_987)) {
o_1179 = ((V)(JsStrBuf.Begin().V(o_1179).S("<g transform=\"").V(Call(plane_44, V.Undef, p_1174, ((V)((ZF_1001 + 0.25))), ((V)(0D)), ((V)(((Wd_992 / 2D) - (AW_991 / 2D)))))).S("\">").V(Call(nailRow_66, V.Undef, Arr(Arr(((V)((((-AW_991) / 2D) + 1.6))), ((V)((-(RT_995 + 1.5))))), Arr(((V)((((-AW_991) / 2D) + 1.6))), ((V)((-(rollY_1009 - rB_1011))))), Arr(((V)(((AW_991 / 2D) - 1.6))), ((V)((-(rollY_1009 - rB_1011))))), Arr(((V)(((AW_991 / 2D) - 1.6))), ((V)((-(RT_995 + 1.5)))))), ((V)(2.3)))).S("</g>").End()));
}
return o_1179;
return default;
}, 2, "wrap", true)).V));
Set(D_1015, "build", Fn((V _arrowThis1188, int _argc1181, V P_1187, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
V f_1189 = default;
V o_1190 = default;
f_1189 = Call(F_1006, V.Undef, P_1187);
o_1190 = Arr();
if (Truthy(mar_989)) {
InvokeC(o_1190, "push", ref _ic[90], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_992 + 8D))), ((V)((B0_994 - 3.2))), ((V)((Dp_993 + 6D))), mar_989, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((B0_994 - 3.2))), ((V)(0D)), ((V)((Wd_992 + 1D))), ((V)(3D)), ((V)((Dp_993 - 1D))), GOLD_26, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
} else {
double lx_1191 = 0;
double lz_1192 = 0;
V L_1193 = default;
lx_1191 = ((Wd_992 / 2D) - 8D);
lz_1192 = ((Dp_993 / 2D) - 9D);
L_1193 = Arr(Arr(((V)((-lx_1191))), ((V)((-lz_1192)))), Arr(((V)(lx_1191)), ((V)((-lz_1192)))), Arr(((V)((-lx_1191))), ((V)(lz_1192))), Arr(((V)(lx_1191)), ((V)(lz_1192))));
if (GeN(n_984, 4D)) {
InvokeC(L_1193, "push", ref _ic[91], Arr(((V)(0D)), ((V)(lz_1192))), Arr(((V)(0D)), ((V)((-lz_1192)))));
}
InvokeC(L_1193, "forEach", ref _ic[93], Fn((V _arrowThis1205, int _argc1194, V _a1196, V _a1197, V _a1198, V _a1199, V[] _rest1195) => {
V x_1202 = default;
V z_1204 = default;
{ V _t1200 = ListOf(_a1196);
{ V _t1201 = GetIdx(_t1200, 0D);
x_1202 = _t1201; }
{ V _t1203 = GetIdx(_t1200, 1D);
z_1204 = _t1203; }
}
return InvokeC(o_1190, "push", ref _ic[92], Call(ball_14, V.Undef, x_1202, ((V)(0.6)), z_1204, ((V)(4.2)), legc_1005, Object_assign(NewObj(3).Put("sy", ((V)(0.92))).Put("k", ((V)(6D))).Put("n", ((V)(14D))).V, (Truthy(gold_986) ? Call(mt_33, V.Undef, NewObj(1).Put("shine", ((V)(1D))).V) : Call(wd_34, V.Undef)))), Call(cyl_13, V.Undef, x_1202, ((V)(0D)), z_1204, ((V)(2.2)), ((V)(0.8)), ((V)("#1d140c")), NewObj(1).Put("n", ((V)(10D))).V), Call(cyl_13, V.Undef, x_1202, ((V)(7.8)), z_1204, ((V)(3.4)), ((V)((B0_994 - 7.8))), legc_1005, (Truthy(gold_986) ? Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(12D))).V) : Call(wd_34, V.Undef, NewObj(1).Put("n", ((V)(12D))).V))));
}, 1, "", true));
}
InvokeC(o_1190, "push", ref _ic[94], Call(box_12, V.Undef, ((V)(0D)), ((V)(B0_994)), ((V)(0D)), ((V)(Wd_992)), ((V)((RT_995 - B0_994))), ((V)(Dp_993)), (Truthy(gold_986) ? GOLD_26 : f_1189), (Truthy(gold_986) ? Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(3D))).V) : Call(fb_36, V.Undef, NewObj(1).Put("r", ((V)(4D))).V))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)((RT_995 - 1.6))), ((V)((ZF_1001 + 0.35))), ((V)((Wd_992 - 4D))), ((V)(1.6)), ((V)(1.4)), Call(shade_21, V.Undef, f_1189, ((V)(0.78))), Call(fb_36, V.Undef, NewObj(1).Put("r", ((V)(0.7))).V)));
InvokeC(o_1190, "push", ref _ic[95], Call(box_12, V.Undef, ((V)(0D)), ((V)(RT_995)), ((V)(((BZ1_1000 + ZF_1001) / 2D))), ((V)((xr_1004 - xl_1003))), ((V)((ST_996 - RT_995))), ((V)((ZF_1001 - BZ1_1000))), Call(shade_21, V.Undef, f_1189, ((V)(0.86))), Call(fb_36, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)((ST_996 - 1.2))), ((V)((ZF_1001 + 0.3))), ((V)(((xr_1004 - xl_1003) - 2D))), ((V)(1.2)), ((V)(1.2)), Call(shade_21, V.Undef, f_1189, ((V)(0.74))), Call(fb_36, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
return o_1190;
return default;
}, 1, "", true));
Set(D_1015, "fx", Fn((V _arrowThis1213, int _argc1206, V c_1212, V _a1209, V _a1210, V _a1211, V[] _rest1207) => {
V p_1214 = default;
V R_1215 = default;
JsStrBuf fr_1216 = null;
p_1214 = GetC(c_1212, "p", ref _ic[96]);
R_1215 = Call(rng_40, V.Undef, (GetC(S_982, "nm", ref _ic[97]) is var _t1217 && Truthy(_t1217) ? _t1217 : ((V)("ch"))));
fr_1216 = JsStrBuf.Local("");
if (Truthy(gold_986)) {
double h_1218 = 0;
double w_1219 = 0;
JsStrBuf s_1220 = null;
h_1218 = ((RT_995 - B0_994) - 2.4);
w_1219 = Wd_992;
s_1220 = JsStrBuf.Local("");
{
double u_1221 = 0;
u_1221 = 2D;
while (true) {
if (!((u_1221 < (w_1219 - 1D)))) break;
s_1220.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(u_1221)))).S("\" cy=\"1.1\" r=\"0.55\" fill=\"#fff1b0\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(u_1221)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((h_1218 - 0.8))))).S("\" r=\"0.55\" fill=\"#fff1b0\"/>");
u_1221 = (u_1221 + 2.3);
}
}
{
double u_1223 = 0;
u_1223 = 6D;
while (true) {
if (!((u_1223 < (w_1219 - 6D)))) break;
if ((System.Math.Abs((u_1223 - (w_1219 / 2D))) < 14D)) {
goto _cont1224;
}
s_1220.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(u_1223)))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 * 0.55))))).S("c2 -3.2 5 -3.2 6 0s-2 3 -3 1.2\" fill=\"none\" stroke=\"#9a6a14\" stroke-width=\"0.55\"/>");
_cont1224: ;
u_1223 = (u_1223 + 12D);
}
}
s_1220.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) - 11D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 / 2D))))).S("C").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) - 6D))))).S(" -0.5 ").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) - 2D))))).S(" -0.5 ").V(Call(f1_23, V.Undef, ((V)((w_1219 / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 / 2D))))).S("C").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) + 2D))))).S(" -0.5 ").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) + 6D))))).S(" -0.5 ").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) + 11D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 / 2D))))).S("C").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) + 6D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 + 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) + 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 + 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)((w_1219 / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 / 2D))))).S("C").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) - 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 + 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) - 6D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 + 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((w_1219 / 2D) - 11D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((h_1218 / 2D))))).S("Z\" fill=\"url(#p3gold)\" stroke=\"#9a6a14\" stroke-width=\"0.5\"/>");
fr_1216.S("<g transform=\"").V(Call(plane_44, V.Undef, p_1214, ((V)((ZF_1001 + 0.12))), ((V)((RT_995 - 1.8))), ((V)(((-Wd_992) / 2D))))).S("\">").S(s_1220.Str).S("</g>");
}
if (Truthy(lea_987)) {
fr_1216.S("<g transform=\"").V(Call(plane_44, V.Undef, p_1214, ((V)((ZF_1001 + 1.2))), ((V)(0D)), ((V)(0D)))).S("\">").V(Call(nailRow_66, V.Undef, Arr(Arr(((V)((((-Wd_992) / 2D) + 2D))), ((V)((-(RT_995 - 3.4))))), Arr(((V)(((Wd_992 / 2D) - 2D))), ((V)((-(RT_995 - 3.4)))))), ((V)(2.4)))).S("</g>");
}
if (Truthy(mar_989)) {
fr_1216.S("<g transform=\"").V(Call(plane_44, V.Undef, p_1214, ((V)(((Dp_993 / 2D) + 3.06))), ((V)((B0_994 - 3.4))), ((V)((((-Wd_992) / 2D) - 4D))))).S("\">").V(Call(veinsSVG_69, V.Undef, R_1215, ((V)((Wd_992 + 8D))), ((V)((B0_994 - 3.4))), ((V)(9D)))).S("<rect x=\"0\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, ((V)((Wd_992 + 8D))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((B0_994 - 3.4))))).S("\" fill=\"url(#p3glass)\" opacity=\"0.5\"/></g>");
}
return NewObj(2).Put("defs", PATS_60).Put("front", ((V)(fr_1216.Str))).V;
return default;
}, 1, "", true));
return D_1015;
return default;
}, 1, "", true));
Set(N_24, "cloudPit", Fn((V _arrowThis1232, int _argc1225, V S_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
V n_1233 = default;
double a0_1234 = 0;
double a1_1235 = 0;
double da_1236 = 0;
double RF_1237 = 0;
double RO_1238 = 0;
double RB_1239 = 0;
double zc_1240 = 0;
V F_1241 = default;
V Pp_1242 = default;
V wedge_1243 = default;
V wsol_1244 = default;
V puffR_1245 = default;
V mods_1246 = default;
V D_1247 = default;
n_1233 = (GetC(S_1231, "n", ref _ic[98]) is var _t1248 && Truthy(_t1248) ? _t1248 : ((V)(5D)));
a0_1234 = (PI_30 * 0.95);
a1_1235 = (PI_30 * 2.05);
da_1236 = ((a1_1235 - a0_1234) / ToNum(n_1233));
RF_1237 = 54D;
RO_1238 = 126D;
RB_1239 = 104D;
zc_1240 = ((RO_1238 - (FdLibm.Sin((PI_30 - a0_1234)) * RO_1238)) / 2D);
F_1241 = Fn((V _arrowThis1256, int _argc1249, V P_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
return ((GetC(P_1255, "c", ref _ic[99]) is var _t1257 && !Truthy(_t1257) ? _t1257 : GetC(GetC(P_1255, "c", ref _ic[100]), "a", ref _ic[101])) is var _t1258 && Truthy(_t1258) ? _t1258 : GetC(P_1255, "a", ref _ic[102]));
}, 1, "", true);
Pp_1242 = FnTup((V _arrowThis1267, int _argc1259, V r_1265, V t_1266, V _a1263, V _a1264, V[] _rest1260) => {
return new Tup(((V)((FdLibm.Cos(ToNum(t_1266)) * ToNum(r_1265)))), ((V)((zc_1240 + (FdLibm.Sin(ToNum(t_1266)) * ToNum(r_1265))))));
}, 2, "", true);
wedge_1243 = Fn((V _arrowThis1280, int _argc1268, V r0_1274, V r1_1275, V t0_1276, V t1_1277, V[] _rest1269) => {
double tm_1281 = 0;
V C_1282 = default;
V o_1283 = default;
double d1_1284 = 0;
double d0_1285 = 0;
V bz_1286 = default;
V arc_1287 = default;
V rc_1278 = default;
V m_1279 = default;
rc_1278 = (_argc1268 > 4 ? _rest1269[0] : V.Undef);
m_1279 = (_argc1268 > 5 ? _rest1269[1] : V.Undef);
tm_1281 = (ToNum(Add(t0_1276, t1_1277)) / 2D);
C_1282 = Call(Pp_1242, V.Undef, ((V)((ToNum(Add(r0_1274, r1_1275)) / 2D))), ((V)(tm_1281)));
o_1283 = Arr();
d1_1284 = (ToNum(rc_1278) / ToNum(r1_1275));
d0_1285 = (ToNum(rc_1278) / ToNum(r0_1274));
bz_1286 = Fn((V _arrowThis1297, int _argc1288, V a_1294, V k_1295, V b_1296, V _a1293, V[] _rest1289) => {
return InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "forEach", ref _ic[104], Fn((V _arrowThis1305, int _argc1298, V s_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
return InvokeC(o_1283, "push", ref _ic[103], Arr(((V)((((((1D - ToNum(s_1304)) * (1D - ToNum(s_1304))) * ToNum(GetIdx(a_1294, 0D))) + (((2D * (1D - ToNum(s_1304))) * ToNum(s_1304)) * ToNum(GetIdx(k_1295, 0D)))) + ((ToNum(s_1304) * ToNum(s_1304)) * ToNum(GetIdx(b_1296, 0D)))))), ((V)((((((1D - ToNum(s_1304)) * (1D - ToNum(s_1304))) * ToNum(GetIdx(a_1294, 1D))) + (((2D * (1D - ToNum(s_1304))) * ToNum(s_1304)) * ToNum(GetIdx(k_1295, 1D)))) + ((ToNum(s_1304) * ToNum(s_1304)) * ToNum(GetIdx(b_1296, 1D))))))));
}, 1, "", true));
}, 3, "", true);
arc_1287 = Fn((V _arrowThis1315, int _argc1306, V r_1312, V ta_1313, V tb_1314, V _a1311, V[] _rest1307) => {
{
double i_1316 = 0;
i_1316 = 0D;
while (true) {
if (!(Le(((V)(i_1316)), m_1279))) break;
InvokeC(o_1283, "push", ref _ic[105], Call(Pp_1242, V.Undef, r_1312, Add(ta_1313, ((V)((((ToNum(tb_1314) - ToNum(ta_1313)) * i_1316) / ToNum(m_1279)))))));
i_1316++;
}
}
return default;
}, 3, "", true);
InvokeC(o_1283, "push", ref _ic[106], Call(Pp_1242, V.Undef, ((V)((ToNum(r1_1275) - ToNum(rc_1278)))), t0_1276));
Call(bz_1286, V.Undef, Call(Pp_1242, V.Undef, ((V)((ToNum(r1_1275) - ToNum(rc_1278)))), t0_1276), Call(Pp_1242, V.Undef, r1_1275, t0_1276), Call(Pp_1242, V.Undef, r1_1275, Add(t0_1276, ((V)(d1_1284)))));
Call(arc_1287, V.Undef, r1_1275, Add(t0_1276, ((V)(d1_1284))), ((V)((ToNum(t1_1277) - d1_1284))));
Call(bz_1286, V.Undef, Call(Pp_1242, V.Undef, r1_1275, ((V)((ToNum(t1_1277) - d1_1284)))), Call(Pp_1242, V.Undef, r1_1275, t1_1277), Call(Pp_1242, V.Undef, ((V)((ToNum(r1_1275) - ToNum(rc_1278)))), t1_1277));
InvokeC(o_1283, "push", ref _ic[107], Call(Pp_1242, V.Undef, Add(r0_1274, rc_1278), t1_1277));
Call(bz_1286, V.Undef, Call(Pp_1242, V.Undef, Add(r0_1274, rc_1278), t1_1277), Call(Pp_1242, V.Undef, r0_1274, t1_1277), Call(Pp_1242, V.Undef, r0_1274, ((V)((ToNum(t1_1277) - d0_1285)))));
Call(arc_1287, V.Undef, r0_1274, ((V)((ToNum(t1_1277) - d0_1285))), Add(t0_1276, ((V)(d0_1285))));
Call(bz_1286, V.Undef, Call(Pp_1242, V.Undef, r0_1274, Add(t0_1276, ((V)(d0_1285)))), Call(Pp_1242, V.Undef, r0_1274, t0_1276), Call(Pp_1242, V.Undef, Add(r0_1274, rc_1278), t0_1276));
return NewObj(2).Put("c", C_1282).Put("pts", InvokeC(o_1283, "map", ref _ic[108], FnTup((V _arrowThis1325, int _argc1318, V p_1324, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
return new Tup(((V)((ToNum(GetIdx(p_1324, 0D)) - ToNum(GetIdx(C_1282, 0D))))), ((V)((ToNum(GetIdx(p_1324, 1D)) - ToNum(GetIdx(C_1282, 1D))))));
}, 1, "", true))).V;
return default;
}, 6, "", true);
wsol_1244 = Fn((V _arrowThis1336, int _argc1326, V W_1332, V rings_1333, V col_1334, V o_1335, V[] _rest1327) => {
return Call(solid_11, V.Undef, Object_assign(NewObj(6).Put("ax", ((V)("y"))).Put("sh", ((V)("poly"))).Put("c", GetC(W_1332, "c", ref _ic[109])).Put("pts", GetC(W_1332, "pts", ref _ic[110])).Put("rings", rings_1333).Put("col", col_1334).V, o_1335));
}, 4, "", true);
puffR_1245 = Fn((V _arrowThis1346, int _argc1337, V y0_1343, V y1_1344, V top_1345, V _a1342, V[] _rest1338) => {
return Arr(Arr(y0_1343, ((V)(0D)), ((V)(0.95))), Arr(Add(y0_1343, ((V)(3D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(y1_1344) - (Truthy(top_1345) ? 7D : 5D)))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(y1_1344) - (Truthy(top_1345) ? 3D : 2D)))), ((V)(0D)), ((V)((Truthy(top_1345) ? 0.94 : 0.97)))), Arr(y1_1344, ((V)(0D)), ((V)((Truthy(top_1345) ? 0.8 : 0.88)))));
}, 3, "", true);
mods_1246 = Call(rep_38, V.Undef, n_1233, Fn((V _arrowThis1354, int _argc1347, V i_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
return NewObj(3).Put("t0", ((V)((a0_1234 + (da_1236 * ToNum(i_1353)))))).Put("t1", ((V)((a0_1234 + (da_1236 * ToNum(Add(i_1353, ((V)(1D))))))))).Put("t", ((V)((a0_1234 + (da_1236 * ToNum(Add(i_1353, ((V)(0.5))))))))).V;
}, 1, "", true));
D_1247 = NewObj(4).Put("w", ((V)(((RO_1238 * 2D) + 4D)))).Put("d", ((V)(((RO_1238 + (FdLibm.Sin((PI_30 - a0_1234)) * RO_1238)) + 4D)))).Put("act", ((V)("sit"))).Put("seats", InvokeC(mods_1246, "map", ref _ic[114], Fn((V _arrowThis1362, int _argc1355, V m_1361, V _a1358, V _a1359, V _a1360, V[] _rest1356) => {
Tup q_1363 = default;
q_1363 = CallT(Pp_1242, V.Undef, ((V)(80D)), GetC(m_1361, "t", ref _ic[111]));
return NewObj(4).Put("x", q_1363.Get(0)).Put("z", q_1363.Get(1)).Put("h", ((V)(26D))).Put("f", ((V)(((FdLibm.Atan2((-FdLibm.Cos(ToNum(GetC(m_1361, "t", ref _ic[112])))), (-FdLibm.Sin(ToNum(GetC(m_1361, "t", ref _ic[113]))))) * 180D) / PI_30)))).V;
return default;
}, 1, "", true))).V;
Set(D_1247, "build", Fn((V _arrowThis1371, int _argc1364, V P_1370, V _a1367, V _a1368, V _a1369, V[] _rest1365) => {
V f_1372 = default;
V sc_1373 = default;
V bc_1374 = default;
V o_1375 = default;
V backs_1376 = default;
f_1372 = Call(F_1241, V.Undef, P_1370);
sc_1373 = Call(mix_22, V.Undef, f_1372, ((V)("#ffffff")), ((V)(0.06)));
bc_1374 = Call(shade_21, V.Undef, f_1372, ((V)(0.97)));
o_1375 = Arr();
backs_1376 = Arr();
InvokeC(mods_1246, "forEach", ref _ic[126], Fn((V _arrowThis1384, int _argc1377, V m_1383, V _a1380, V _a1381, V _a1382, V[] _rest1378) => {
InvokeC(o_1375, "push", ref _ic[117], Call(wsol_1244, V.Undef, Call(wedge_1243, V.Undef, ((V)(60D)), ((V)(120D)), Add(GetC(m_1383, "t0", ref _ic[115]), ((V)(0.012))), ((V)((ToNum(GetC(m_1383, "t1", ref _ic[116])) - 0.012))), ((V)(4D)), ((V)(5D))), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.97))), Arr(((V)(4.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.98)))), ((V)("#3a332c")), Call(wd_34, V.Undef)));
InvokeC(o_1375, "push", ref _ic[120], Call(wsol_1244, V.Undef, Call(wedge_1243, V.Undef, ((V)(RF_1237)), ((V)(RO_1238)), GetC(m_1383, "t0", ref _ic[118]), GetC(m_1383, "t1", ref _ic[119]), ((V)(9D)), ((V)(6D))), Call(puffR_1245, V.Undef, ((V)(5D)), ((V)(26D))), sc_1373, Call(fb_36, V.Undef)));
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _ic[125], Fn((V _arrowThis1392, int _argc1385, V h_1391, V _a1388, V _a1389, V _a1390, V[] _rest1386) => {
V b_1393 = default;
b_1393 = Call(wsol_1244, V.Undef, Call(wedge_1243, V.Undef, ((V)(RB_1239)), ((V)(RO_1238)), Add(GetC(m_1383, "t0", ref _ic[121]), ((V)(((da_1236 * ToNum(h_1391)) / 2D)))), Add(GetC(m_1383, "t0", ref _ic[122]), ((V)(((da_1236 * ToNum(Add(h_1391, ((V)(1D))))) / 2D)))), ((V)(6D)), ((V)(4D))), Call(puffR_1245, V.Undef, ((V)(26.1)), ((V)(55D)), ((V)(1D))), bc_1374, Call(fb_36, V.Undef));
InvokeC(backs_1376, "push", ref _ic[123], b_1393);
InvokeC(o_1375, "push", ref _ic[124], b_1393);
return default;
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((a0_1234 + (da_1236 * 0.28)))), GetIdx(backs_1376, 0D), ((V)("#b9a48a"))), Arr(((V)((a1_1235 - (da_1236 * 0.28)))), GetIdx(backs_1376, (ToNum(GetC(backs_1376, "length", ref _ic[128])) - 1D)), ((V)("#c9a35a")))), "forEach", ref _ic[129], Fn((V _arrowThis1407, int _argc1394, V _a1396, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
Tup q_1408 = default;
V b_1409 = default;
V t_1402 = default;
V par_1404 = default;
V col_1406 = default;
{ V _t1400 = ListOf(_a1396);
{ V _t1401 = GetIdx(_t1400, 0D);
t_1402 = _t1401; }
{ V _t1403 = GetIdx(_t1400, 1D);
par_1404 = _t1403; }
{ V _t1405 = GetIdx(_t1400, 2D);
col_1406 = _t1405; }
}
q_1408 = CallT(Pp_1242, V.Undef, ((V)(97D)), t_1402);
b_1409 = Call(ball_14, V.Undef, q_1408.Get(0), ((V)(26.2)), q_1408.Get(1), ((V)(10D)), col_1406, NewObj(6).Put("sx", ((V)(1.1))).Put("sy", ((V)(0.92))).Put("sz", ((V)(0.62))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).Put("yaw", Add(t_1402, ((V)((PI_30 / 2D))))).V);
Set(b_1409, "par", par_1404);
Set(b_1409, "fn", Arr(((V)((-FdLibm.Cos(ToNum(t_1402))))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(t_1402)))))));
InvokeC(o_1375, "push", ref _ic[127], b_1409);
return default;
}, 1, "", true));
return o_1375;
return default;
}, 1, "", true));
Set(D_1247, "fx", Fn((V _arrowThis1416, int _argc1410, V _a1412, V _a1413, V _a1414, V _a1415, V[] _rest1411) => {
return NewObj(1).Put("defs", PATS_60).V;
}, 0, "", true));
return D_1247;
return default;
}, 1, "", true));
Set(N_24, "vipPods", Fn((V _arrowThis1424, int _argc1417, V S_1423, V _a1420, V _a1421, V _a1422, V[] _rest1418) => {
V n_1425 = default;
double PW_1426 = 0;
double CW_1427 = 0;
double Wd_1428 = 0;
V xs_1429 = default;
V cxs_1430 = default;
V SHL_1431 = default;
V GUN_1432 = default;
V CY_1433 = default;
V F_1434 = default;
V u_1435 = default;
V nv_1436 = default;
V S0_1437 = default;
V S1_1438 = default;
V add_1439 = default;
V D_1440 = default;
V pod_1441 = default;
V con_1442 = default;
n_1425 = (GetC(S_1423, "n", ref _ic[130]) is var _t1443 && Truthy(_t1443) ? _t1443 : ((V)(3D)));
PW_1426 = 62D;
CW_1427 = 13D;
Wd_1428 = ((ToNum(n_1425) * PW_1426) + (ToNum(Add(n_1425, ((V)(1D)))) * CW_1427));
xs_1429 = Call(rep_38, V.Undef, n_1425, Fn((V _arrowThis1451, int _argc1444, V i_1450, V _a1447, V _a1448, V _a1449, V[] _rest1445) => {
return ((V)((((((-Wd_1428) / 2D) + CW_1427) + (PW_1426 / 2D)) + (ToNum(i_1450) * (PW_1426 + CW_1427)))));
}, 1, "", true));
cxs_1430 = Call(rep_38, V.Undef, Add(n_1425, ((V)(1D))), Fn((V _arrowThis1459, int _argc1452, V i_1458, V _a1455, V _a1456, V _a1457, V[] _rest1453) => {
return ((V)(((((-Wd_1428) / 2D) + (CW_1427 / 2D)) + (ToNum(i_1458) * (PW_1426 + CW_1427)))));
}, 1, "", true));
SHL_1431 = ((V)("#e9ebee"));
GUN_1432 = ((V)("#2a2d34"));
CY_1433 = ((V)("#4fe0ff"));
F_1434 = Fn((V _arrowThis1467, int _argc1460, V P_1466, V _a1463, V _a1464, V _a1465, V[] _rest1461) => {
return ((GetC(P_1466, "c", ref _ic[131]) is var _t1468 && !Truthy(_t1468) ? _t1468 : GetC(GetC(P_1466, "c", ref _ic[132]), "a", ref _ic[133])) is var _t1469 && Truthy(_t1469) ? _t1469 : ((V)("#2a2a30")));
}, 1, "", true);
u_1435 = Arr(((V)((-0.433))), ((V)(0.9)));
nv_1436 = Arr(((V)(0.9)), ((V)(0.433)));
S0_1437 = Arr(((V)((-26D))), ((V)(34D)));
S1_1438 = Arr(((V)((-52D))), ((V)(88D)));
add_1439 = FnTup((V _arrowThis1479, int _argc1470, V a_1476, V b_1477, V k_1478, V _a1475, V[] _rest1471) => {
return new Tup(Add(GetIdx(a_1476, 0D), ((V)((ToNum(GetIdx(b_1477, 0D)) * ToNum(k_1478))))), Add(GetIdx(a_1476, 1D), ((V)((ToNum(GetIdx(b_1477, 1D)) * ToNum(k_1478))))));
}, 3, "", true);
D_1440 = NewObj(4).Put("w", ((V)((Wd_1428 + 8D)))).Put("d", ((V)(132D))).Put("act", ((V)("sit"))).Put("seats", InvokeC(xs_1429, "map", ref _ic[134], Fn((V _arrowThis1487, int _argc1480, V x_1486, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
return NewObj(3).Put("x", x_1486).Put("z", ((V)(2D))).Put("h", ((V)(44D))).V;
}, 1, "", true))).V;
Set(D_1440, "build", Fn((V _arrowThis1495, int _argc1488, V P_1494, V _a1491, V _a1492, V _a1493, V[] _rest1489) => {
V o_1496 = default;
o_1496 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)((Wd_1428 + 6D))), ((V)(4D)), ((V)(122D)), ((V)("#1c1d22")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(65.2)), ((V)((Wd_1428 + 2D))), ((V)(1.2)), ((V)(0.8)), CY_1433, Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(xs_1429, "forEach", ref _ic[138], Fn((V _arrowThis1504, int _argc1497, V x_1503, V _a1500, V _a1501, V _a1502, V[] _rest1498) => {
InvokeC(o_1496, "push", ref _ic[135], Call(cyl_13, V.Undef, x_1503, ((V)(4D)), ((V)((-4D))), ((V)(22D)), ((V)(5D)), GUN_1432, Call(mt_33, V.Undef, NewObj(2).Put("rz", ((V)(17D))).Put("n", ((V)(24D))).V)), Call(cyl_13, V.Undef, x_1503, ((V)(9D)), ((V)((-4D))), ((V)(19D)), ((V)(0.8)), CY_1433, Call(em_25, V.Undef, NewObj(2).Put("rz", ((V)(14.6))).Put("n", ((V)(24D))).V)));
InvokeC(Arr(Arr(((V)((-12D))), ((V)((-14D)))), Arr(((V)(12D)), ((V)((-14D)))), Arr(((V)(0D)), ((V)(8D)))), "forEach", ref _ic[137], Fn((V _arrowThis1516, int _argc1505, V _a1507, V _a1508, V _a1509, V _a1510, V[] _rest1506) => {
V dx_1513 = default;
V dz_1515 = default;
{ V _t1511 = ListOf(_a1507);
{ V _t1512 = GetIdx(_t1511, 0D);
dx_1513 = _t1512; }
{ V _t1514 = GetIdx(_t1511, 1D);
dz_1515 = _t1514; }
}
return InvokeC(o_1496, "push", ref _ic[136], Call(cyl_13, V.Undef, Add(x_1503, dx_1513), ((V)(9.8)), Add(((V)((-4D))), dz_1515), ((V)(2.5)), ((V)(11D)), CH_27, Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, Add(x_1503, dx_1513), ((V)(12.6)), Add(((V)((-4D))), dz_1515), ((V)(3.3)), ((V)(2.4)), ((V)("#16171b")), NewObj(1).Put("n", ((V)(10D))).V));
}, 1, "", true));
return default;
}, 1, "", true));
return o_1496;
return default;
}, 1, "", true));
pod_1441 = Fn((V _arrowThis1525, int _argc1517, V x_1523, V i_1524, V _a1521, V _a1522, V[] _rest1518) => {
return NewObj(2).Put("build", Fn((V _arrowThis1533, int _argc1526, V P_1532, V _a1529, V _a1530, V _a1531, V[] _rest1527) => {
V L_1534 = default;
V LL_1535 = default;
V o_1536 = default;
double hw_1537 = 0;
Tup H_1538 = default;
L_1534 = Call(F_1434, V.Undef, P_1532);
LL_1535 = Call(mix_22, V.Undef, L_1534, ((V)("#ffffff")), ((V)(0.08)));
o_1536 = Arr();
hw_1537 = (PW_1426 / 2D);
InvokeC(o_1536, "push", ref _ic[139], Call(box_12, V.Undef, x_1523, ((V)(20D)), ((V)((-2D))), ((V)((PW_1426 - 8D))), ((V)(13D)), ((V)(54D)), SHL_1431, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(9D))).V)), Call(box_12, V.Undef, x_1523, ((V)(21D)), ((V)(25D)), ((V)((PW_1426 - 12D))), ((V)(1D)), ((V)(1D)), CY_1433, Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(o_1536, "push", ref _ic[140], Call(prism_19, V.Undef, ((V)(((ToNum(x_1523) - hw_1537) + 7D))), ((V)((ToNum(Add(x_1523, ((V)(hw_1537)))) - 7D))), Arr(Arr(((V)((-25D))), ((V)(33D))), Arr(((V)(25D)), ((V)(36D))), Arr(((V)(25D)), ((V)(44.5))), Arr(((V)((-25D))), ((V)(41.5)))), LL_1535, NewObj(2).Put("soft", ((V)(1D))).Put("mat", ((V)("paint"))).V));
InvokeC(o_1536, "push", ref _ic[141], Call(prism_19, V.Undef, ((V)(((ToNum(x_1523) - hw_1537) + 3D))), ((V)((ToNum(Add(x_1523, ((V)(hw_1537)))) - 3D))), Arr(Call(add_1439, V.Undef, S0_1437, nv_1436, ((V)((-5D)))), Call(add_1439, V.Undef, S1_1438, nv_1436, ((V)((-5D)))), S1_1438, S0_1437), SHL_1431, Call(cer_35, V.Undef)), Call(prism_19, V.Undef, ((V)(((ToNum(x_1523) - hw_1537) + 8D))), ((V)((ToNum(Add(x_1523, ((V)(hw_1537)))) - 8D))), Arr(S0_1437, S1_1438, Call(add_1439, V.Undef, S1_1438, nv_1436, ((V)(8D))), Call(add_1439, V.Undef, S0_1437, nv_1436, ((V)(8D)))), L_1534, NewObj(2).Put("soft", ((V)(1D))).Put("mat", ((V)("paint"))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[143], Fn((V _arrowThis1546, int _argc1539, V sg_1545, V _a1542, V _a1543, V _a1544, V[] _rest1540) => {
return InvokeC(o_1536, "push", ref _ic[142], Call(prism_19, V.Undef, ((V)((ToNum(Add(x_1523, ((V)((ToNum(sg_1545) * (hw_1537 - 8D)))))) - (GtN(sg_1545, 0D) ? 0D : 3.4)))), Add(Add(x_1523, ((V)((ToNum(sg_1545) * (hw_1537 - 8D))))), ((V)((GtN(sg_1545, 0D) ? 3.4 : 0D)))), Arr(Call(add_1439, V.Undef, S0_1437, nv_1436, ((V)(0.4))), Call(add_1439, V.Undef, S1_1438, nv_1436, ((V)(0.4))), Call(add_1439, V.Undef, S1_1438, nv_1436, ((V)(11D))), Call(add_1439, V.Undef, S0_1437, nv_1436, ((V)(11D)))), Call(shade_21, V.Undef, L_1534, ((V)(0.9))), NewObj(2).Put("soft", ((V)(1D))).Put("mat", ((V)("paint"))).V));
}, 1, "", true));
H_1538 = CallT(add_1439, V.Undef, Call(add_1439, V.Undef, S1_1438, nv_1436, ((V)(11D))), u_1435, ((V)((-9D))));
InvokeC(o_1536, "push", ref _ic[144], Call(ball_14, V.Undef, x_1523, ((V)((ToNum(H_1538.Get(1)) - 5.5))), H_1538.Get(0), ((V)(13D)), LL_1535, NewObj(7).Put("sx", ((V)(1.25))).Put("sy", ((V)(0.5))).Put("sz", ((V)(0.55))).Put("soft", ((V)(1D))).Put("mat", ((V)("paint"))).Put("k", ((V)(6D))).Put("n", ((V)(16D))).V));
InvokeC(o_1536, "push", ref _ic[145], Call(prism_19, V.Undef, ((V)(((ToNum(x_1523) - hw_1537) + 7D))), ((V)((ToNum(Add(x_1523, ((V)(hw_1537)))) - 7D))), Arr(Arr(((V)(22D)), ((V)(30D))), Arr(((V)(60D)), ((V)(37D))), Arr(((V)(61D)), ((V)(40D))), Arr(((V)(22D)), ((V)(34D)))), SHL_1431, Call(cer_35, V.Undef)), Call(prism_19, V.Undef, ((V)(((ToNum(x_1523) - hw_1537) + 8D))), ((V)((ToNum(Add(x_1523, ((V)(hw_1537)))) - 8D))), Arr(Arr(((V)(24D)), ((V)(34.5))), Arr(((V)(61D)), ((V)(40.5))), Arr(((V)(61D)), ((V)(48D))), Arr(((V)(24D)), ((V)(43.5)))), LL_1535, NewObj(2).Put("soft", ((V)(1D))).Put("mat", ((V)("paint"))).V), Call(box_12, V.Undef, x_1523, ((V)(38D)), ((V)(63.4)), ((V)((PW_1426 - 18D))), ((V)(2.4)), ((V)(2.4)), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[147], Fn((V _arrowThis1554, int _argc1547, V sg_1553, V _a1550, V _a1551, V _a1552, V[] _rest1548) => {
V ax_1555 = default;
ax_1555 = Add(x_1523, ((V)((ToNum(sg_1553) * (hw_1537 - 3.5)))));
InvokeC(o_1536, "push", ref _ic[146], Call(box_12, V.Undef, ax_1555, ((V)(30D)), ((V)((-6D))), ((V)(7D)), ((V)(19D)), ((V)(54D)), SHL_1431, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ax_1555, ((V)(49D)), ((V)((-6D))), ((V)(8D)), ((V)(3D)), ((V)(52D)), L_1534, NewObj(3).Put("r", ((V)(1.5))).Put("soft", ((V)(1D))).Put("mat", ((V)("paint"))).V), Call(slab_15, V.Undef, ax_1555, ((V)(38D)), ((V)(21.4)), ((V)(5D)), ((V)(6D)), ((V)(0.6)), ((V)("#0e1a24")), NewObj(1).Put("r", ((V)(1D))).V), Call(slab_15, V.Undef, ax_1555, ((V)(39D)), ((V)(21.9)), ((V)(3.6)), ((V)(4D)), ((V)(0.3)), CY_1433, Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
return default;
}, 1, "", true));
return o_1536;
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1564, int _argc1556, V p_1562, V s_1563, V _a1560, V _a1561, V[] _rest1557) => {
V L_1565 = default;
V q_1566 = default;
double w_1567 = 0;
Tup O_1568 = default;
V cl_1569 = default;
JsStrBuf ch_1570 = null;
V pm_1571 = default;
L_1565 = Call(F_1434, V.Undef, InvokeC(X_9, "pal", ref _ic[148], D_1440, ((V)(0D))));
q_1566 = Call(p_1562, V.Undef, x_1523, ((V)(20D)), ((V)((-2D))));
w_1567 = (PW_1426 - 16D);
O_1568 = CallT(add_1439, V.Undef, Call(add_1439, V.Undef, S1_1438, nv_1436, ((V)(8.1))), u_1435, ((V)((-0.5))));
cl_1569 = Call(clipR_62, V.Undef, ((V)(w_1567)), ((V)(46D)), ((V)(3D)));
ch_1570 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(7D)), Fn((V _arrowThis1579, int _argc1572, V j_1578, V _a1575, V _a1576, V _a1577, V[] _rest1573) => {
double v_1580 = 0;
v_1580 = (5D + (ToNum(j_1578) * 6D));
ch_1570.S("<path d=\"M0 ").N(v_1580).S("H").N(w_1567).S("\" stroke=\"").V(Call(shade_21, V.Undef, L_1565, ((V)(0.5)))).S("\" stroke-width=\"0.7\"/><path d=\"M0 ").N((v_1580 + 0.7)).S("H").N(w_1567).S("\" stroke=\"#ffffff\" stroke-opacity=\"0.16\" stroke-width=\"0.45\"/><path d=\"M1 ").N((v_1580 - 1.6)).S("H").N((w_1567 - 1D)).S("\" stroke=\"").V(Call(shade_21, V.Undef, L_1565, ((V)(1.6)))).S("\" stroke-opacity=\"0.35\" stroke-width=\"0.25\" stroke-dasharray=\"1 0.8\"/>");
return default;
}, 1, "", true));
pm_1571 = Call(mtx_43, V.Undef, Call(p_1562, V.Undef, ((V)((ToNum(x_1523) - (w_1567 / 2D)))), O_1568.Get(1), O_1568.Get(0)), Call(p_1562, V.Undef, ((V)(((ToNum(x_1523) - (w_1567 / 2D)) + 1D))), O_1568.Get(1), O_1568.Get(0)), Call(p_1562, V.Undef, ((V)((ToNum(x_1523) - (w_1567 / 2D)))), ((V)((ToNum(O_1568.Get(1)) - ToNum(GetIdx(u_1435, 1D))))), ((V)((ToNum(O_1568.Get(0)) - ToNum(GetIdx(u_1435, 0D)))))));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(P2_42, V.Undef, q_1566)).S(";-1.3 ").V(Call(P2_42, V.Undef, q_1566)).S(";0.9 ").V(Call(P2_42, V.Undef, q_1566)).S(";-0.5 ").V(Call(P2_42, V.Undef, q_1566)).S(";0 ").V(Call(P2_42, V.Undef, q_1566)).End())), ((V)(4.6)), ((V)(((-ToNum(i_1524)) * 1.3))))).V(Call(tex_59, V.Undef, s_1563, Arr(Arr(((V)("p3lea")), ((V)(0.85))), Arr(((V)("p3vel")), ((V)(0.8)))))).S("<g transform=\"").V(pm_1571).S("\"><defs>").V(GetC(cl_1569, "d", ref _ic[149])).S("</defs><g clip-path=\"url(#").V(GetC(cl_1569, "id", ref _ic[150])).S(")\">").S(ch_1570.Str).S("</g></g></g>").End()));
return default;
}, 2, "wrap", true)).V;
}, 2, "", true);
con_1442 = Fn((V _arrowThis1588, int _argc1581, V cx_1587, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
return NewObj(1).Put("build", Fn((V _arrowThis1596, int _argc1589, V P_1595, V _a1592, V _a1593, V _a1594, V[] _rest1590) => {
V L_1597 = default;
L_1597 = Call(F_1434, V.Undef, P_1595);
return Arr(Call(box_12, V.Undef, cx_1587, ((V)(4D)), ((V)((-6D))), ((V)((CW_1427 - 1.5))), ((V)(46D)), ((V)(70D)), GUN_1432, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, cx_1587, ((V)(50D)), ((V)((-6D))), ((V)(CW_1427)), ((V)(3D)), ((V)(72D)), L_1597, NewObj(3).Put("r", ((V)(2D))).Put("soft", ((V)(1D))).Put("mat", ((V)("paint"))).V), Call(arcW_17, V.Undef, cx_1587, ((V)(53D)), ((V)(16D)), ((V)(4.2)), ((V)(4.2)), ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_30))), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_13, V.Undef, cx_1587, ((V)(53D)), ((V)(16D)), ((V)(3.3)), ((V)(11D)), ((V)("#d9363b")), Call(pt_37, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(11D)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_13, V.Undef, cx_1587, ((V)(64D)), ((V)(16D)), ((V)(3.5)), ((V)(1D)), ((V)("#ffffff")), NewObj(1).Put("n", ((V)(14D))).V), Call(cyl_13, V.Undef, Add(cx_1587, ((V)(1D))), ((V)(65D)), ((V)(16D)), ((V)(0.45)), ((V)(6D)), ((V)("#ffffff")), NewObj(1).Put("n", ((V)(4D))).V), Call(slab_15, V.Undef, cx_1587, ((V)(38D)), ((V)(29.4)), ((V)((CW_1427 - 4D))), ((V)(8D)), ((V)(0.6)), ((V)("#0e1a24")), NewObj(1).Put("r", ((V)(1D))).V), Call(slab_15, V.Undef, cx_1587, ((V)(39.2)), ((V)(29.9)), ((V)((CW_1427 - 6D))), ((V)(5.6)), ((V)(0.3)), CY_1433, Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, cx_1587, ((V)(5D)), ((V)(29.2)), ((V)((CW_1427 - 3D))), ((V)(1D)), ((V)(0.6)), CY_1433, Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
return default;
}, 1, "build", true)).V;
}, 1, "", true);
Set(D_1440, "layers", Arr());
InvokeC(cxs_1430, "forEach", ref _ic[155], Fn((V _arrowThis1606, int _argc1598, V cx_1604, V i_1605, V _a1602, V _a1603, V[] _rest1599) => {
InvokeC(GetC(D_1440, "layers", ref _ic[151]), "push", ref _ic[152], Call(con_1442, V.Undef, cx_1604));
if (Lt(i_1605, n_1425)) {
InvokeC(GetC(D_1440, "layers", ref _ic[153]), "push", ref _ic[154], Call(pod_1441, V.Undef, GetK(xs_1429, i_1605), i_1605));
}
return default;
}, 2, "", true));
Set(D_1440, "fx", Fn((V _arrowThis1614, int _argc1607, V c_1613, V _a1610, V _a1611, V _a1612, V[] _rest1608) => {
V p_1615 = default;
JsStrBuf un_1616 = null;
V tick_1617 = default;
p_1615 = GetC(c_1613, "p", ref _ic[156]);
un_1616 = new JsStrBuf("");
InvokeC(xs_1429, "forEach", ref _ic[157], Fn((V _arrowThis1626, int _argc1618, V x_1624, V i_1625, V _a1622, V _a1623, V[] _rest1619) => {
return ((V)(un_1616.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_1615, ((V)(4.2)), x_1624, ((V)((-4D))))).S("\"><ellipse rx=\"34\" ry=\"30\" fill=\"#4fe0ff\" opacity=\"0.12\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.06;0.22;0.06")), ((V)(2.3)), ((V)(((-ToNum(i_1625)) * 0.7))))).S("</ellipse></g>").Str));
}, 2, "", true));
tick_1617 = InvokeC(InvokeC(xs_1429, "map", ref _ic[158], Fn((V _arrowThis1635, int _argc1627, V x_1633, V i_1634, V _a1631, V _a1632, V[] _rest1628) => {
Tup q_1636 = default;
q_1636 = CallT(p_1615, V.Undef, ((V)((ToNum(x_1633) - 9D))), ((V)(40.2)), ((V)(22D)));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, q_1636.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_1636.Get(1))).S("\" r=\"0.6\" fill=\"#ffffff\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(1.2)), ((V)(((-ToNum(i_1634)) * 0.4))))).S("</circle>").End()));
return default;
}, 2, "", true)), "join", ref _ic[159], ((V)("")));
return NewObj(3).Put("defs", PATS_60).Put("under", ((V)(un_1616.Str))).Put("front", tick_1617).V;
return default;
}, 1, "", true));
return D_1440;
return default;
}, 1, "", true));
Set(N_24, "qHolo", Fn((V _arrowThis1644, int _argc1637, V S_1643, V _a1640, V _a1641, V _a1642, V[] _rest1638) => {
V G_1645 = default;
V CY_1646 = default;
V NODES_1647 = default;
V SAT_1648 = default;
V D_1649 = default;
G_1645 = ((V)("#2b2e36"));
CY_1646 = ((V)("#7ff0ff"));
NODES_1647 = Arr(Arr(((V)((-22D))), ((V)((-16D)))), Arr(((V)(22D)), ((V)((-16D)))), Arr(((V)((-22D))), ((V)(16D))), Arr(((V)(22D)), ((V)(16D))));
SAT_1648 = Call(rep_38, V.Undef, ((V)(3D)), FnTup((V _arrowThis1657, int _argc1650, V i_1656, V _a1653, V _a1654, V _a1655, V[] _rest1651) => {
double a_1658 = 0;
a_1658 = ((PI_30 / 2D) + (((ToNum(i_1656) * 2D) * PI_30) / 3D));
return new Tup(((V)((FdLibm.Cos(a_1658) * 19D))), ((V)((FdLibm.Sin(a_1658) * 19D))));
return default;
}, 1, "", true));
D_1649 = NewObj(3).Put("w", ((V)(86D))).Put("d", ((V)(80D))).Put("glow", Fn((V _arrowThis1665, int _argc1659, V _a1661, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
return NewObj(3).Put("y", ((V)(80D))).Put("r", ((V)(62D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).V;
Set(D_1649, "build", Fn((V _arrowThis1673, int _argc1666, V P_1672, V _a1669, V _a1670, V _a1671, V[] _rest1667) => {
V o_1674 = default;
o_1674 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(37D)), ((V)(3D)), ((V)("#1c1d22")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(37D)), ((V)(37D)), ((V)(1.4)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_30))), CY_1646, Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
InvokeC(NODES_1647, "forEach", ref _ic[161], Fn((V _arrowThis1686, int _argc1675, V _a1677, V _a1678, V _a1679, V _a1680, V[] _rest1676) => {
V x_1683 = default;
V z_1685 = default;
{ V _t1681 = ListOf(_a1677);
{ V _t1682 = GetIdx(_t1681, 0D);
x_1683 = _t1682; }
{ V _t1684 = GetIdx(_t1681, 1D);
z_1685 = _t1684; }
}
return InvokeC(o_1674, "push", ref _ic[160], Call(cyl_13, V.Undef, x_1683, ((V)(3D)), z_1685, ((V)(6D)), ((V)(7D)), G_1645, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_13, V.Undef, x_1683, ((V)(10D)), z_1685, ((V)(6.3)), ((V)(0.9)), CY_1646, Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_13, V.Undef, x_1683, ((V)(10.9)), z_1685, ((V)(2.6)), ((V)(6D)), CH_27, Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
return o_1674;
return default;
}, 1, "", true));
Set(D_1649, "layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis1694, int _argc1687, V P_1693, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
V o_1695 = default;
o_1695 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(32D)), ((V)(5.6)), G_1645, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(21.6)), ((V)(0D)), ((V)(32.8)), ((V)(1D)), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(22.6)), ((V)(0D)), ((V)(24D)), ((V)(2.4)), ((V)("#1a1c22")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(25D)), ((V)(0D)), ((V)(24D)), ((V)(24D)), ((V)(1.2)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_30))), CY_1646, Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(25D)), ((V)(0D)), ((V)(10D)), ((V)(9D)), ((V)("#23252c")), Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.1))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.9))))).V)));
InvokeC(Arr(((V)(34D)), ((V)(37D)), ((V)(40D))), "forEach", ref _ic[163], Fn((V _arrowThis1704, int _argc1696, V y_1702, V i_1703, V _a1700, V _a1701, V[] _rest1697) => {
return InvokeC(o_1695, "push", ref _ic[162], Call(cyl_13, V.Undef, ((V)(0D)), y_1702, ((V)(0D)), ((V)((8.6 - (ToNum(i_1703) * 1.2)))), ((V)(2D)), ((V)("#bfefff")), Call(cer_35, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("op", ((V)(0.55))).V)), Call(cyl_13, V.Undef, ((V)(0D)), Add(y_1702, ((V)(2D))), ((V)(0D)), ((V)((6.4 - ToNum(i_1703)))), ((V)(1D)), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)));
}, 2, "", true));
InvokeC(o_1695, "push", ref _ic[164], Call(ball_14, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)(5.4)), ((V)("#dffaff")), Call(cer_35, V.Undef, NewObj(3).Put("sy", ((V)(0.6))).Put("op", ((V)(0.7))).Put("n", ((V)(16D))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(43.8)), ((V)(0D)), ((V)(2.6)), CY_1646, Call(em_25, V.Undef, NewObj(1).Put("k", ((V)(4D))).V)));
InvokeC(SAT_1648, "forEach", ref _ic[166], Fn((V _arrowThis1716, int _argc1705, V _a1707, V _a1708, V _a1709, V _a1710, V[] _rest1706) => {
V x_1713 = default;
V z_1715 = default;
{ V _t1711 = ListOf(_a1707);
{ V _t1712 = GetIdx(_t1711, 0D);
x_1713 = _t1712; }
{ V _t1714 = GetIdx(_t1711, 1D);
z_1715 = _t1714; }
}
return InvokeC(o_1695, "push", ref _ic[165], Call(cyl_13, V.Undef, x_1713, ((V)(25D)), z_1715, ((V)(3.6)), ((V)(8D)), G_1645, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_13, V.Undef, x_1713, ((V)(33D)), z_1715, ((V)(3.9)), ((V)(1.2)), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(ball_14, V.Undef, x_1713, ((V)(34.2)), z_1715, ((V)(2.3)), CY_1646, Call(em_25, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
}, 1, "", true));
return o_1695;
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1725, int _argc1717, V p_1723, V s_1724, V _a1721, V _a1722, V[] _rest1718) => {
V k_1726 = default;
V q_1727 = default;
Tup a_1728 = default;
Tup b_1729 = default;
V pl_1730 = default;
double w0_1731 = 0;
double w1_1732 = 0;
double R_1733 = 0;
JsStrBuf h_1734 = null;
k_1726 = Call(kOf_47, V.Undef, p_1723);
q_1727 = Call(p_1723, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)));
a_1728 = CallT(p_1723, V.Undef, ((V)(0D)), ((V)(47D)), ((V)(0D)));
b_1729 = CallT(p_1723, V.Undef, ((V)(0D)), ((V)(112D)), ((V)(0D)));
pl_1730 = Call(p_1723, V.Undef, ((V)(0D)), ((V)(82D)), ((V)(0D)));
w0_1731 = (5D * ToNum(k_1726));
w1_1732 = (34D * ToNum(k_1726));
R_1733 = (14D * ToNum(k_1726));
h_1734 = new JsStrBuf("");
h_1734.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(a_1728.Get(0)) - w0_1731))))).S(" ").V(Call(f1_23, V.Undef, a_1728.Get(1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(b_1729.Get(0)) - w1_1732))))).S(" ").V(Call(f1_23, V.Undef, b_1729.Get(1))).S("L").V(Call(f1_23, V.Undef, Add(b_1729.Get(0), ((V)(w1_1732))))).S(" ").V(Call(f1_23, V.Undef, b_1729.Get(1))).S("L").V(Call(f1_23, V.Undef, Add(a_1728.Get(0), ((V)(w0_1731))))).S(" ").V(Call(f1_23, V.Undef, a_1728.Get(1))).S("Z\" fill=\"url(#qcone)\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.8;0.95;0.75")), ((V)(2.2)))).S("</path>");
InvokeC(SAT_1648, "forEach", ref _ic[167], Fn((V _arrowThis1747, int _argc1735, V _a1737, V i_1741, V _a1739, V _a1740, V[] _rest1736) => {
V e_1748 = default;
V x_1744 = default;
V z_1746 = default;
{ V _t1742 = ListOf(_a1737);
{ V _t1743 = GetIdx(_t1742, 0D);
x_1744 = _t1743; }
{ V _t1745 = GetIdx(_t1742, 1D);
z_1746 = _t1745; }
}
e_1748 = Call(p_1723, V.Undef, x_1744, ((V)(36.5)), z_1746);
h_1734.S("<path d=\"M").V(Call(P2_42, V.Undef, e_1748)).S("L").V(Call(P2_42, V.Undef, pl_1730)).S("\" stroke=\"#bff8ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1726)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_1726)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1726)))))).S("\" opacity=\"0.7\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((10D * ToNum(k_1726)))))).End())), ((V)(0.6)), ((V)(((-ToNum(i_1741)) * 0.2))))).S("</path>");
return default;
}, 2, "", true));
h_1734.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_1723, ((V)(64D)))).S("\"><ellipse rx=\"27\" ry=\"27\" fill=\"none\" stroke=\"#8fe8ff\" stroke-width=\"4.4\" stroke-dasharray=\"5 1.4\" opacity=\"0.32\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-64")), ((V)(5D)))).S("</ellipse><ellipse rx=\"27\" ry=\"27\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\" stroke-dasharray=\"1 1.6\" opacity=\"0.6\" transform=\"scale(1.07)\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-52")), ((V)(5D)))).S("</ellipse><ellipse rx=\"27\" ry=\"27\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\" stroke-dasharray=\"1 1.6\" opacity=\"0.6\" transform=\"scale(0.93)\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-52")), ((V)(5D)))).S("</ellipse></g>");
h_1734.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, pl_1730)).S(")\"><g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-3D) * ToNum(k_1726)))))).S(";0 0").End())), ((V)(3D)))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(R_1733)))).S("\" fill=\"url(#qpl)\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1726)))))).S("\"/>");
Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis1756, int _argc1749, V i_1755, V _a1752, V _a1753, V _a1754, V[] _rest1750) => {
return ((V)(h_1734.S("<ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)(R_1733)))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(R_1733)))).S("\" fill=\"none\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_1726)))))).S("\" opacity=\"0.7\">").V(Call(an_51, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(R_1733)))).S(";").V(Call(f1_23, V.Undef, ((V)((R_1733 * 0.05))))).S(";").V(Call(f1_23, V.Undef, ((V)(R_1733)))).End())), ((V)(4.2)), ((V)(((-ToNum(i_1755)) * 1.4))))).S("</ellipse>").Str));
}, 1, "", true));
InvokeC(Arr(((V)((-0.5))), ((V)(0D)), ((V)(0.5))), "forEach", ref _ic[168], Fn((V _arrowThis1764, int _argc1757, V t_1763, V _a1760, V _a1761, V _a1762, V[] _rest1758) => {
return ((V)(h_1734.S("<ellipse cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(t_1763) * R_1733))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((R_1733 * System.Math.Sqrt((1D - (ToNum(t_1763) * ToNum(t_1763))))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((R_1733 * 0.22) * System.Math.Sqrt((1D - (ToNum(t_1763) * ToNum(t_1763))))))))).S("\" fill=\"none\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.3 * ToNum(k_1726)))))).S("\" opacity=\"0.6\"/>").Str));
}, 1, "", true));
h_1734.S("<g transform=\"rotate(-14)\"><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((R_1733 * 1.75))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((R_1733 * 0.42))))).S("\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1726)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((4D * ToNum(k_1726)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.5 * ToNum(k_1726)))))).S("\" opacity=\"0.8\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((40D * ToNum(k_1726)))))).End())), ((V)(3D)))).S("</ellipse><circle r=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1726)))))).S("\" fill=\"#ffffff\"><animateMotion dur=\"4s\" repeatCount=\"indefinite\" path=\"M").V(Call(f1_23, V.Undef, ((V)((R_1733 * 1.75))))).S(" 0A").V(Call(f1_23, V.Undef, ((V)((R_1733 * 1.75))))).S(" ").V(Call(f1_23, V.Undef, ((V)((R_1733 * 0.42))))).S(" 0 1 1 ").V(Call(f1_23, V.Undef, ((V)(((-R_1733) * 1.75))))).S(" 0A").V(Call(f1_23, V.Undef, ((V)((R_1733 * 1.75))))).S(" ").V(Call(f1_23, V.Undef, ((V)((R_1733 * 0.42))))).S(" 0 1 1 ").V(Call(f1_23, V.Undef, ((V)((R_1733 * 1.75))))).S(" 0\"/></circle></g>");
Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis1772, int _argc1765, V i_1771, V _a1768, V _a1769, V _a1770, V[] _rest1766) => {
return ((V)(h_1734.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((-R_1733))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((-R_1733) + ((ToNum(i_1771) * R_1733) / 3D)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((2D * R_1733))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1726)))))).S("\" fill=\"#ffffff\" opacity=\"0.25\">").V(Call(an_51, V.Undef, ((V)("y")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((-R_1733))))).S(";").V(Call(f1_23, V.Undef, ((V)(R_1733)))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1771)) * 0.4))))).S("</rect>").Str));
}, 1, "", true));
h_1734.S("</g></g>");
Call(rep_38, V.Undef, ((V)(10D)), Fn((V _arrowThis1780, int _argc1773, V i_1779, V _a1776, V _a1777, V _a1778, V[] _rest1774) => {
double x_1781 = 0;
double z_1782 = 0;
Tup e0_1783 = default;
Tup e1_1784 = default;
V d_1785 = default;
x_1781 = (((ToNum(i_1779) % 5D) - 2D) * 9D);
z_1782 = (NumTruthy((ToNum(i_1779) % 2D)) ? 6D : (-6D));
e0_1783 = CallT(p_1723, V.Undef, ((V)(x_1781)), ((V)(48D)), ((V)(z_1782)));
e1_1784 = CallT(p_1723, V.Undef, ((V)((x_1781 * 1.6))), ((V)(110D)), ((V)(z_1782)));
d_1785 = InvokeC(((V)((2.4 + ((ToNum(i_1779) % 3D) * 0.5)))), "toFixed", ref _ic[169], ((V)(1D)));
h_1734.S("<circle cx=\"").V(Call(f1_23, V.Undef, e0_1783.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, e0_1783.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1726)))))).S("\" fill=\"#e8fdff\">").V(Call(an_51, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, e0_1783.Get(1))).S(";").V(Call(f1_23, V.Undef, e1_1784.Get(1))).End())), d_1785, ((V)(((-ToNum(i_1779)) * 0.37))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_1785, ((V)(((-ToNum(i_1779)) * 0.37))))).S("</circle>");
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(P2_42, V.Undef, q_1727)).S(";-1.6 ").V(Call(P2_42, V.Undef, q_1727)).S(";1.2 ").V(Call(P2_42, V.Undef, q_1727)).S(";-0.8 ").V(Call(P2_42, V.Undef, q_1727)).S(";0 ").V(Call(P2_42, V.Undef, q_1727)).End())), ((V)(3.6)))).V(Call(atS_55, V.Undef, ((V)("translate")), ((V)("0 0;0 -1.2;0 0.4;0 -0.8;0 0")), ((V)(3.6)))).V(s_1724).S(h_1734.Str).S("</g>").End()));
return default;
}, 2, "wrap", true)).V));
Set(D_1649, "fx", Fn((V _arrowThis1793, int _argc1786, V c_1792, V _a1789, V _a1790, V _a1791, V[] _rest1787) => {
V p_1794 = default;
V k_1795 = default;
JsStrBuf un_1796 = null;
JsStrBuf f_1797 = null;
V top_1798 = default;
V l_1799 = default;
V r_1800 = default;
p_1794 = GetC(c_1792, "p", ref _ic[170]);
k_1795 = GetC(c_1792, "k", ref _ic[171]);
un_1796 = new JsStrBuf("");
f_1797 = new JsStrBuf("");
InvokeC(NODES_1647, "forEach", ref _ic[173], Fn((V _arrowThis1813, int _argc1801, V _a1803, V i_1807, V _a1805, V _a1806, V[] _rest1802) => {
V x_1810 = default;
V z_1812 = default;
{ V _t1808 = ListOf(_a1803);
{ V _t1809 = GetIdx(_t1808, 0D);
x_1810 = _t1809; }
{ V _t1811 = GetIdx(_t1808, 1D);
z_1812 = _t1811; }
}
un_1796.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_1794, ((V)(3.2)), x_1810, z_1812)).S("\">").V(InvokeC(Call(rep_38, V.Undef, ((V)(2D)), Fn((V _arrowThis1821, int _argc1814, V j_1820, V _a1817, V _a1818, V _a1819, V[] _rest1815) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"6\" ry=\"6\" fill=\"none\" stroke=\"#7ff0ff\" stroke-width=\"0.8\">").V(Call(an_51, V.Undef, ((V)("rx")), ((V)("6;18")), ((V)(2D)), ((V)((((-ToNum(i_1807)) * 0.5) - ToNum(j_1820)))))).V(Call(an_51, V.Undef, ((V)("ry")), ((V)("6;18")), ((V)(2D)), ((V)((((-ToNum(i_1807)) * 0.5) - ToNum(j_1820)))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(2D)), ((V)((((-ToNum(i_1807)) * 0.5) - ToNum(j_1820)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _ic[172], ((V)("")))).S("</g>");
Call(rep_38, V.Undef, ((V)(2D)), Fn((V _arrowThis1829, int _argc1822, V j_1828, V _a1825, V _a1826, V _a1827, V[] _rest1823) => {
Tup e_1830 = default;
e_1830 = CallT(p_1794, V.Undef, x_1810, ((V)(10D)), z_1812);
f_1797.S("<circle cx=\"").V(Call(f1_23, V.Undef, e_1830.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, e_1830.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * ToNum(k_1795)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_51, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, e_1830.Get(1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(e_1830.Get(1)) - (22D * ToNum(k_1795))))))).End())), ((V)(3D)), ((V)((((-ToNum(i_1807)) * 0.8) - (ToNum(j_1828) * 1.5)))))).V(Call(an_51, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1795)))))).S(";").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1795)))))).End())), ((V)(3D)), ((V)((((-ToNum(i_1807)) * 0.8) - (ToNum(j_1828) * 1.5)))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;0.35;0")), ((V)(3D)), ((V)((((-ToNum(i_1807)) * 0.8) - (ToNum(j_1828) * 1.5)))))).S("</circle>");
return default;
}, 1, "", true));
return default;
}, 2, "", true));
top_1798 = Call(p_1794, V.Undef, ((V)(0D)), ((V)(116D)), ((V)(0D)));
l_1799 = Call(p_1794, V.Undef, ((V)((-40D))), ((V)(60D)), ((V)(0D)));
r_1800 = Call(p_1794, V.Undef, ((V)(40D)), ((V)(60D)), ((V)(0D)));
return NewObj(4).Put("defs", ((V)("<linearGradient id=\"qcone\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8fe8ff\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#8fe8ff\" stop-opacity=\"0.02\"/></linearGradient><radialGradient id=\"qpl\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#e8fdff\" stop-opacity=\"0.85\"/><stop offset=\"0.6\" stop-color=\"#6fd8ff\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#3a8fd8\" stop-opacity=\"0.25\"/></radialGradient>"))).Put("under", ((V)(un_1796.Str))).Put("front", ((V)(f_1797.Str))).Put("bb", Call(bbOf_57, V.Undef, Arr(top_1798, l_1799, r_1800), ((V)(6D)))).V;
return default;
}, 1, "", true));
return D_1649;
return default;
}, 1, "", true));
Set(N_24, "reelSculpt", Fn((V _arrowThis1838, int _argc1831, V S_1837, V _a1834, V _a1835, V _a1836, V[] _rest1832) => {
V RL_1839 = default;
V D_1840 = default;
RL_1839 = Arr(Arr(((V)((-30D))), ((V)(46D)), ((V)(21D)), ((V)(7D))), Arr(((V)(30D)), ((V)(58D)), ((V)(16D)), ((V)((-5.5)))));
D_1840 = NewObj(5).Put("w", ((V)(124D))).Put("d", ((V)(14D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(46D))).Put("glow", Fn((V _arrowThis1847, int _argc1841, V _a1843, V _a1844, V _a1845, V _a1846, V[] _rest1842) => {
return NewObj(3).Put("y", ((V)(52D))).Put("r", ((V)(70D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).V;
Set(D_1840, "build", Fn((V _arrowThis1855, int _argc1848, V P_1854, V _a1851, V _a1852, V _a1853, V[] _rest1849) => {
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-4D))), ((V)(116D)), ((V)(5D)), ((V)(6D)), ((V)("#23252e")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(2D))).V))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)((-0.7))), ((V)(108D)), ((V)(1.4)), ((V)(0.6)), ((V)("#8fe8ff")), Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))).Spread(InvokeC(Arr(((V)((-44D))), ((V)(44D))), "map", ref _ic[174], Fn((V _arrowThis1863, int _argc1856, V x_1862, V _a1859, V _a1860, V _a1861, V[] _rest1857) => {
return Call(cyl_13, V.Undef, x_1862, ((V)(5D)), ((V)((-4D))), ((V)(2D)), ((V)(1.2)), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(10D))).V));
}, 1, "", true))).V;
}, 1, "", true));
Set(D_1840, "fx", Fn((V _arrowThis1871, int _argc1864, V c_1870, V _a1867, V _a1868, V _a1869, V[] _rest1865) => {
V p_1872 = default;
JsStrBuf f_1873 = null;
V fs_1874 = default;
p_1872 = GetC(c_1870, "p", ref _ic[175]);
f_1873 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_1872, ((V)(2D)), ((V)(0D)))).S("\">").End());
f_1873.S("<path d=\"M-56 -5L-70 -96H70L56 -5Z\" fill=\"url(#rbeam)\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.5;0.9;0.5")), ((V)(3D)))).S("</path>");
InvokeC(RL_1839, "forEach", ref _ic[177], Fn((V _arrowThis1891, int _argc1875, V _a1877, V i_1881, V _a1879, V _a1880, V[] _rest1876) => {
V cx_1892 = default;
double cy_1893 = 0;
V ho_1894 = default;
V x_1884 = default;
V y_1886 = default;
V r_1888 = default;
V d_1890 = default;
{ V _t1882 = ListOf(_a1877);
{ V _t1883 = GetIdx(_t1882, 0D);
x_1884 = _t1883; }
{ V _t1885 = GetIdx(_t1882, 1D);
y_1886 = _t1885; }
{ V _t1887 = GetIdx(_t1882, 2D);
r_1888 = _t1887; }
{ V _t1889 = GetIdx(_t1882, 3D);
d_1890 = _t1889; }
}
cx_1892 = x_1884;
cy_1893 = (-ToNum(y_1886));
ho_1894 = InvokeC(Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis1902, int _argc1895, V j_1901, V _a1898, V _a1899, V _a1900, V[] _rest1896) => {
double a_1903 = 0;
a_1903 = (((ToNum(j_1901) * 2D) * PI_30) / 5D);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Cos(a_1903) * ToNum(r_1888)) * 0.55))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Sin(a_1903) * ToNum(r_1888)) * 0.55))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1888) * 0.22))))).S("\" fill=\"#06222e\" fill-opacity=\"0.55\" stroke=\"#e8fdff\" stroke-width=\"0.6\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[176], ((V)("")));
f_1873.S("<g transform=\"translate(").V(cx_1892).S(" ").N(cy_1893).S(")\"><g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)("0 0;0 -3;0 0")), ((V)(3.4)), ((V)(((-ToNum(i_1881)) * 1.2))))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1888) * 1.25))))).S("\" fill=\"#8fe8ff\" opacity=\"0.25\" filter=\"url(#rbl)\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.15;0.45;0.15")), ((V)(2.4)), ((V)((-ToNum(i_1881)))))).S("</circle><g>").V(Call(at_54, V.Undef, ((V)("rotate")), ((V)((GtN(d_1890, 0D) ? "0;360" : "360;0"))), ((V)(System.Math.Abs(ToNum(d_1890)))))).S("<circle r=\"").V(r_1888).S("\" fill=\"url(#rdisc)\" stroke=\"#e8fdff\" stroke-width=\"1.4\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1888) - 2.4))))).S("\" fill=\"none\" stroke=\"#8fe8ff\" stroke-width=\"0.6\" stroke-dasharray=\"1.6 1.2\"/>").V(ho_1894).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1888) * 0.16))))).S("\" fill=\"#e8fdff\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1888) * 0.07))))).S("\" fill=\"#06222e\"/></g>").S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-ToNum(r_1888)) * 0.35))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-ToNum(r_1888)) * 0.4))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1888) * 0.35))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_1888) * 0.18))))).S("\" fill=\"#ffffff\" opacity=\"0.35\" transform=\"rotate(-30)\"/></g></g>");
return default;
}, 2, "", true));
fs_1874 = ((V)("M-30 -25C-6 -16 4 -84 30 -74C48 -66 52 -38 30 -42"));
f_1873.S("<path d=\"").V(fs_1874).S("\" fill=\"none\" stroke=\"#8fe8ff\" stroke-width=\"5.2\" opacity=\"0.35\"/><path d=\"").V(fs_1874).S("\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"5.2\" stroke-dasharray=\"4.4 1\" opacity=\"0.28\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-21")), ((V)(1.4)))).S("</path><path d=\"").V(fs_1874).S("\" fill=\"none\" stroke=\"#06222e\" stroke-width=\"0.9\" stroke-dasharray=\"0.9 1.3\" transform=\"translate(0 1.8)\" opacity=\"0.7\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-22")), ((V)(1.4)))).S("</path><path d=\"").V(fs_1874).S("\" fill=\"none\" stroke=\"#06222e\" stroke-width=\"0.9\" stroke-dasharray=\"0.9 1.3\" transform=\"translate(0 -1.8)\" opacity=\"0.7\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-22")), ((V)(1.4)))).S("</path>");
Call(rep_38, V.Undef, ((V)(8D)), Fn((V _arrowThis1911, int _argc1904, V i_1910, V _a1907, V _a1908, V _a1909, V[] _rest1905) => {
return ((V)(f_1873.S("<circle cx=\"").N(((-50D) + (ToNum(i_1910) * 14D))).S("\" cy=\"-8\" r=\"0.8\" fill=\"#e8fdff\">").V(Call(an_51, V.Undef, ((V)("cy")), ((V)("-8;-90")), ((V)((3D + ((ToNum(i_1910) % 3D) * 0.6)))), ((V)(((-ToNum(i_1910)) * 0.5))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)((3D + ((ToNum(i_1910) % 3D) * 0.6)))), ((V)(((-ToNum(i_1910)) * 0.5))))).S("</circle>").Str));
}, 1, "", true));
f_1873.S("</g>");
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(Call(BLUR_56, V.Undef, ((V)("rbl")), ((V)(3D)))).S("<linearGradient id=\"rbeam\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8fe8ff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#8fe8ff\" stop-opacity=\"0\"/></linearGradient><radialGradient id=\"rdisc\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#e8fdff\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-color=\"#3ab8e8\" stop-opacity=\"0.35\"/></radialGradient>").End()))).Put("front", ((V)(f_1873.Str))).Put("bb", Call(bbOf_57, V.Undef, Arr(Call(p_1872, V.Undef, ((V)((-72D))), ((V)(100D)), ((V)(2D))), Call(p_1872, V.Undef, ((V)(72D)), ((V)(100D)), ((V)(2D))), Call(p_1872, V.Undef, ((V)((-72D))), ((V)(0D)), ((V)(2D))), Call(p_1872, V.Undef, ((V)(72D)), ((V)(0D)), ((V)(2D)))), ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1840;
return default;
}, 1, "", true));
NF_70 = NewObj(7).Put("N", ((V)("M0 10V0L6 10V0"))).Put("O", ((V)("M3 0C6.8 0 6.8 10 3 10C-0.8 10 -0.8 0 3 0Z"))).Put("W", ((V)("M0 0L1.6 10L3 3.6L4.4 10L6 0"))).Put("S", ((V)("M5.8 1.7C5 0.4 4 0 3 0C1.1 0 0.1 1.1 0.1 2.6C0.1 5.2 6 4.6 6 7.5C6 9 4.8 10 3 10C1.8 10 0.6 9.4 0 8.2"))).Put("H", ((V)("M0 0V10M6 0V10M0 5H6"))).Put("I", ((V)("M1 0V10"))).Put("G", ((V)("M5.8 1.9C5.1 0.6 4.1 0 3 0C0.8 0 0 2.4 0 5C0 7.6 0.8 10 3 10C5 10 6 8.6 6 6.6V5.8H3.4"))).V;
word_71 = Fn((V _arrowThis1923, int _argc1912, V str_1918, V x_1919, V y_1920, V s_1921, V[] _rest1913) => {
JsStrBuf o_1924 = null;
V cx_1925 = default;
V W_1926 = default;
V tot_1927 = default;
V gap_1922 = default;
gap_1922 = (_argc1912 > 4 ? _rest1913[0] : V.Undef);
o_1924 = new JsStrBuf("");
cx_1925 = ((V)(0D));
W_1926 = Fn((V _arrowThis1935, int _argc1928, V ch_1934, V _a1931, V _a1932, V _a1933, V[] _rest1929) => {
return ((V)((SEqS(ch_1934, "I") ? 2D : 6D)));
}, 1, "", true);
tot_1927 = InvokeC(InvokeC(str_1918, "split", ref _ic[178], ((V)(""))), "reduce", ref _ic[179], Fn((V _arrowThis1944, int _argc1936, V a_1942, V ch_1943, V _a1940, V _a1941, V[] _rest1937) => {
return Add(Add(a_1942, Call(W_1926, V.Undef, ch_1943)), gap_1922);
}, 2, "", true), ((V)((-ToNum(gap_1922)))));
cx_1925 = ((V)(((-ToNum(tot_1927)) / 2D)));
InvokeC(InvokeC(str_1918, "split", ref _ic[180], ((V)(""))), "forEach", ref _ic[181], Fn((V _arrowThis1952, int _argc1945, V ch_1951, V _a1948, V _a1949, V _a1950, V[] _rest1946) => {
o_1924.S("<path d=\"").V(GetK(NF_70, ch_1951)).S("\" transform=\"translate(").V(Call(f1_23, V.Undef, cx_1925)).S(" 0)\"/>");
cx_1925 = Add(cx_1925, Add(Call(W_1926, V.Undef, ch_1951), gap_1922));
return default;
}, 1, "", true));
return NewObj(2).Put("g", ((V)(o_1924.Str))).Put("t", ((V)(JsStrBuf.Begin().S("translate(").V(x_1919).S(" ").V(y_1920).S(") scale(").V(s_1921).S(")").End()))).V;
return default;
}, 5, "", true);
tube_72 = Fn((V _arrowThis1964, int _argc1953, V g_1959, V t_1960, V col_1961, V s_1962, V[] _rest1954) => {
V extra_1963 = default;
extra_1963 = (_argc1953 > 4 ? _rest1954[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(t_1960).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\">").V((extra_1963 is var _t1965 && Truthy(_t1965) ? _t1965 : ((V)("")))).S("<g stroke=\"").V(col_1961).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((3.6 / ToNum(s_1962)))))).S("\" opacity=\"0.55\" filter=\"url(#nbl)\">").V(g_1959).S("</g><g stroke=\"").V(col_1961).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.7 / ToNum(s_1962)))))).S("\">").V(g_1959).S("</g><g stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 / ToNum(s_1962)))))).S("\" opacity=\"0.85\">").V(g_1959).S("</g></g>").End()));
}, 5, "", true);
Set(N_24, "neonShow", Fn((V _arrowThis1973, int _argc1966, V S_1972, V _a1969, V _a1970, V _a1971, V[] _rest1967) => {
return NewObj(7).Put("w", ((V)(124D))).Put("d", ((V)(10D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(50D))).Put("glow", Fn((V _arrowThis1980, int _argc1974, V _a1976, V _a1977, V _a1978, V _a1979, V[] _rest1975) => {
return NewObj(3).Put("y", ((V)(32D))).Put("r", ((V)(76D))).Put("c", ((V)("url(#npink)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1988, int _argc1981, V P_1987, V _a1984, V _a1985, V _a1986, V[] _rest1982) => {
return new ArrBuilder().Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1.5))), ((V)(116D)), ((V)(64D)), ((V)(3D)), ((V)("#1c1a2a")), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V))).Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0.3)), ((V)(110D)), ((V)(60D)), ((V)(0.6)), ((V)("#14121e")), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(5D))).V))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)((-6D))), ((V)((-2D))), ((V)(22D)), ((V)(6D)), ((V)(4D)), ((V)("#4a4c52")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))).Spread(InvokeC(Arr(Arr(((V)((-50D))), ((V)(6D))), Arr(((V)(50D)), ((V)(6D))), Arr(((V)((-50D))), ((V)(58D))), Arr(((V)(50D)), ((V)(58D)))), "map", ref _ic[182], Fn((V _arrowThis2000, int _argc1989, V _a1991, V _a1992, V _a1993, V _a1994, V[] _rest1990) => {
V x_1997 = default;
V y_1999 = default;
{ V _t1995 = ListOf(_a1991);
{ V _t1996 = GetIdx(_t1995, 0D);
x_1997 = _t1996; }
{ V _t1998 = GetIdx(_t1995, 1D);
y_1999 = _t1998; }
}
return Call(disc_18, V.Undef, x_1997, y_1999, ((V)(0.6)), ((V)(1.4)), ((V)(1.6)), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(10D))).V));
}, 1, "", true))).V;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2008, int _argc2001, V c_2007, V _a2004, V _a2005, V _a2006, V[] _rest2002) => {
V p_2009 = default;
JsStrBuf f_2010 = null;
V A_2011 = default;
V Bw_2012 = default;
p_2009 = GetC(c_2007, "p", ref _ic[183]);
f_2010 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_2009, ((V)(1.2)), ((V)(64D)))).S("\">").End());
f_2010.V(Call(tube_72, V.Undef, ((V)("<rect x=\"-52\" y=\"5\" width=\"104\" height=\"54\" rx=\"7\" stroke-dasharray=\"40 1.4 30 1.4 70 1.4 50 1.4\"/>")), ((V)("")), ((V)("#ffb347")), ((V)(1D)), ((V)(""))));
A_2011 = Call(word_71, V.Undef, ((V)("NOW")), ((V)(0D)), ((V)(13D)), ((V)(1.6)), ((V)(2.4)));
Bw_2012 = Call(word_71, V.Undef, ((V)("SHOWING")), ((V)(0D)), ((V)(37D)), ((V)(1.2)), ((V)(1.8)));
f_2010.S("<g>").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("1;1;0.25;1;0.5;1;1")), ((V)(4.6)), ((V)(0D)), ((V)("0;0.62;0.64;0.66;0.69;0.72;1")))).V(Call(tube_72, V.Undef, GetC(A_2011, "g", ref _ic[184]), GetC(A_2011, "t", ref _ic[185]), ((V)("#ff4fa3")), ((V)(1.6)))).S("</g>");
f_2010.S("<g>").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.92;1;0.95;1;0.92")), ((V)(0.18)))).V(Call(tube_72, V.Undef, GetC(Bw_2012, "g", ref _ic[186]), GetC(Bw_2012, "t", ref _ic[187]), ((V)("#4fe8ff")), ((V)(1.2)))).S("</g>");
f_2010.V(Call(tube_72, V.Undef, ((V)("<path d=\"M-40 31H-24M24 31H40M-36 28L-40 31L-36 34M36 28L40 31L36 34\"/>")), ((V)("")), ((V)("#ffd66b")), ((V)(1D))));
InvokeC(Arr(Arr(((V)((-30D))), ((V)(22D))), Arr(((V)(30D)), ((V)(22D))), Arr(((V)((-44D))), ((V)(47D))), Arr(((V)(44D)), ((V)(47D))), Arr(((V)((-10D))), ((V)(52D))), Arr(((V)(10D)), ((V)(52D)))), "forEach", ref _ic[188], Fn((V _arrowThis2024, int _argc2013, V _a2015, V _a2016, V _a2017, V _a2018, V[] _rest2014) => {
V x_2021 = default;
V y_2023 = default;
{ V _t2019 = ListOf(_a2015);
{ V _t2020 = GetIdx(_t2019, 0D);
x_2021 = _t2020; }
{ V _t2022 = GetIdx(_t2019, 1D);
y_2023 = _t2022; }
}
return ((V)(f_2010.S("<rect x=\"").N((ToNum(x_2021) - 1.2)).S("\" y=\"").N((ToNum(y_2023) - 0.6)).S("\" width=\"2.4\" height=\"1.2\" rx=\"0.3\" fill=\"#8a8d94\"/>").Str));
}, 1, "", true));
f_2010.S("</g>");
return NewObj(2).Put("defs", ((V)(JsStrBuf.Begin().V(Call(BLUR_56, V.Undef, ((V)("nbl")), ((V)(1.3)))).S("<radialGradient id=\"npink\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ff6ab8\" stop-opacity=\"0.45\"/><stop offset=\"0.6\" stop-color=\"#4fe8ff\" stop-opacity=\"0.12\"/><stop offset=\"1\" stop-color=\"#4fe8ff\" stop-opacity=\"0\"/></radialGradient>").End()))).Put("front", ((V)(f_2010.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "sphereAudio", Fn((V _arrowThis2032, int _argc2025, V S_2031, V _a2028, V _a2029, V _a2030, V[] _rest2026) => {
V SP_2033 = default;
V D_2034 = default;
V yb_2035 = default;
SP_2033 = Arr(Arr(((V)((-46D))), ((V)(12D)), ((V)(13D)), ((V)(0.6))), Arr(((V)(0D)), ((V)((-4D))), ((V)(20D)), ((V)(0D))), Arr(((V)(46D)), ((V)(12D)), ((V)(13D)), ((V)(1.3))));
D_2034 = NewObj(2).Put("w", ((V)(140D))).Put("d", ((V)(70D))).V;
Set(D_2034, "build", Fn((V _arrowThis2043, int _argc2036, V P_2042, V _a2039, V _a2040, V _a2041, V[] _rest2037) => {
V o_2044 = default;
o_2044 = Arr();
InvokeC(SP_2033, "forEach", ref _ic[190], Fn((V _arrowThis2058, int _argc2045, V _a2047, V _a2048, V _a2049, V _a2050, V[] _rest2046) => {
V x_2053 = default;
V z_2055 = default;
V r_2057 = default;
{ V _t2051 = ListOf(_a2047);
{ V _t2052 = GetIdx(_t2051, 0D);
x_2053 = _t2052; }
{ V _t2054 = GetIdx(_t2051, 1D);
z_2055 = _t2054; }
{ V _t2056 = GetIdx(_t2051, 2D);
r_2057 = _t2056; }
}
return InvokeC(o_2044, "push", ref _ic[189], Call(cyl_13, V.Undef, x_2053, ((V)(0D)), z_2055, Add(r_2057, ((V)(4D))), ((V)(3D)), ((V)("#121318")), Call(cer_35, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)), Call(cyl_13, V.Undef, x_2053, ((V)(3D)), z_2055, Add(r_2057, ((V)(1D))), ((V)(3.4)), ((V)("#1d1f26")), Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(0.82))))).V)), Call(arcW_17, V.Undef, x_2053, ((V)(6.4)), z_2055, ((V)((ToNum(r_2057) * 0.75))), ((V)((ToNum(r_2057) * 0.75))), ((V)(1.1)), ((V)(0.7)), ((V)(0D)), ((V)((2D * PI_30))), ((V)("#6ac8ff")), Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)), Call(cyl_13, V.Undef, x_2053, ((V)(6.4)), z_2055, ((V)((ToNum(r_2057) * 0.4))), ((V)(0.6)), ((V)("#2c2f38")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)));
}, 1, "", true));
return o_2044;
return default;
}, 1, "", true));
yb_2035 = Fn((V _arrowThis2066, int _argc2059, V r_2065, V _a2062, V _a2063, V _a2064, V[] _rest2060) => {
return ((V)(((7D + 12D) + (GtN(r_2065, 15D) ? 3D : 0D))));
}, 1, "", true);
Set(D_2034, "layers", InvokeC(SP_2033, "map", ref _ic[193], Fn((V _arrowThis2082, int _argc2067, V _a2069, V _a2070, V _a2071, V _a2072, V[] _rest2068) => {
V x_2075 = default;
V z_2077 = default;
V r_2079 = default;
V ph_2081 = default;
{ V _t2073 = ListOf(_a2069);
{ V _t2074 = GetIdx(_t2073, 0D);
x_2075 = _t2074; }
{ V _t2076 = GetIdx(_t2073, 1D);
z_2077 = _t2076; }
{ V _t2078 = GetIdx(_t2073, 2D);
r_2079 = _t2078; }
{ V _t2080 = GetIdx(_t2073, 3D);
ph_2081 = _t2080; }
}
return NewObj(2).Put("build", Fn((V _arrowThis2090, int _argc2083, V P_2089, V _a2086, V _a2087, V _a2088, V[] _rest2084) => {
double y_2091 = 0;
y_2091 = H2092(ToNum(r_2079));
return Arr(Call(cyl_13, V.Undef, x_2075, ((V)((y_2091 - 1.6))), z_2077, ((V)((ToNum(r_2079) * 0.2))), ((V)(2.2)), CH_27, Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, x_2075, ((V)((y_2091 + 0.4))), z_2077, ((V)(0.7)), ((V)((ToNum(r_2079) * 0.78))), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(ball_14, V.Undef, x_2075, ((V)((y_2091 + (ToNum(r_2079) * 0.78)))), z_2077, ((V)((ToNum(r_2079) * 0.22))), ((V)("#c9a6ff")), Call(em_25, V.Undef, NewObj(1).Put("k", ((V)(5D))).V)), Call(ball_14, V.Undef, x_2075, ((V)(y_2091)), z_2077, r_2079, ((V)("#cfeaff")), Call(cer_35, V.Undef, NewObj(4).Put("op", ((V)(0.26))).Put("n", ((V)(22D))).Put("k", ((V)(9D))).Put("shine", ((V)(1D))).V)));
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis2101, int _argc2093, V p_2099, V s_2100, V _a2097, V _a2098, V[] _rest2094) => {
V k_2102 = default;
double y_2103 = 0;
V c0_2104 = default;
double Rs_2105 = 0;
V R_2106 = default;
JsStrBuf a_2107 = null;
k_2102 = Call(kOf_47, V.Undef, p_2099);
y_2103 = H2092(ToNum(r_2079));
c0_2104 = Call(p_2099, V.Undef, x_2075, Add(((V)(y_2103)), r_2079), z_2077);
Rs_2105 = ((ToNum(r_2079) * ToNum(k_2102)) * 0.93);
R_2106 = Call(rng_40, V.Undef, ((V)(JsStrBuf.Begin().S("arc").V(x_2075).End())));
a_2107 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis2115, int _argc2108, V j_2114, V _a2111, V _a2112, V _a2113, V[] _rest2109) => {
V vs_2116 = default;
vs_2116 = Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis2123, int _argc2117, V _a2119, V _a2120, V _a2121, V _a2122, V[] _rest2118) => {
double ph2_2124 = 0;
V e_2125 = default;
JsStrBuf d_2126 = null;
ph2_2124 = ((ToNum(j_2114) * 1.26) + (ToNum(Call(R_2106, V.Undef)) * 0.5));
e_2125 = Arr(Add(GetIdx(c0_2104, 0D), ((V)((FdLibm.Cos(ph2_2124) * Rs_2105)))), Add(GetIdx(c0_2104, 1D), ((V)(((FdLibm.Sin(ph2_2124) * Rs_2105) * 0.98)))));
d_2126 = new JsStrBuf(JsStrBuf.Begin().S("M").V(Call(P2_42, V.Undef, c0_2104)).End());
Call(rep_38, V.Undef, ((V)(4D)), Fn((V _arrowThis2134, int _argc2127, V m_2133, V _a2130, V _a2131, V _a2132, V[] _rest2128) => {
double t_2135 = 0;
double nx_2136 = 0;
double ny_2137 = 0;
V L_2138 = default;
double jj_2139 = 0;
t_2135 = (ToNum(Add(m_2133, ((V)(1D)))) / 5D);
nx_2136 = (-(ToNum(GetIdx(e_2125, 1D)) - ToNum(GetIdx(c0_2104, 1D))));
ny_2137 = (ToNum(GetIdx(e_2125, 0D)) - ToNum(GetIdx(c0_2104, 0D)));
L_2138 = (((V)(Hypot(nx_2136, ny_2137))) is var _t2140 && Truthy(_t2140) ? _t2140 : ((V)(1D)));
jj_2139 = (((ToNum(Call(R_2106, V.Undef)) - 0.5) * 0.35) * Rs_2105);
d_2126.S("L").V(Call(f1_23, V.Undef, Add(Add(GetIdx(c0_2104, 0D), ((V)(((ToNum(GetIdx(e_2125, 0D)) - ToNum(GetIdx(c0_2104, 0D))) * t_2135)))), ((V)(((nx_2136 / ToNum(L_2138)) * jj_2139)))))).S(" ").V(Call(f1_23, V.Undef, Add(Add(GetIdx(c0_2104, 1D), ((V)(((ToNum(GetIdx(e_2125, 1D)) - ToNum(GetIdx(c0_2104, 1D))) * t_2135)))), ((V)(((ny_2137 / ToNum(L_2138)) * jj_2139))))));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S(d_2126.Str).S("L").V(Call(P2_42, V.Undef, e_2125)).End()));
return default;
}, 0, "", true));
a_2107.S("<path d=\"").V(GetIdx(vs_2116, 0D)).S("\" fill=\"none\" stroke=\"#b48cff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2102)))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.28\">").V(Call(anD_53, V.Undef, ((V)("d")), InvokeC(vs_2116, "join", ref _ic[191], ((V)(";"))), ((V)(0.36)), ((V)(((-ToNum(j_2114)) * 0.07))))).S("</path><path d=\"").V(GetIdx(vs_2116, 0D)).S("\" fill=\"none\" stroke=\"#f4ecff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.45 * ToNum(k_2102)))))).S("\">").V(Call(anD_53, V.Undef, ((V)("d")), InvokeC(vs_2116, "join", ref _ic[192], ((V)(";"))), ((V)(0.36)), ((V)(((-ToNum(j_2114)) * 0.07))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("1;0.4;1;0.7;1")), ((V)(0.5)), ((V)(((-ToNum(j_2114)) * 0.1))))).S("</path>");
return default;
}, 1, "", true));
a_2107.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(c0_2104, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(c0_2104, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(r_2079) * 0.75) * ToNum(k_2102)))))).S("\" fill=\"url(#sbg)\" opacity=\"0.6\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.2;0.45;0.25;0.4;0.2")), ((V)(0.9)))).S("</circle>");
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-3.4) * ToNum(k_2102)))))).S(";0 0").End())), ((V)(3.4)), ((V)((-ToNum(ph_2081)))))).V(s_2100).S(a_2107.Str).S("</g>").End()));
return default;
}, 2, "wrap", true)).V;
}, 1, "", true)));
Set(D_2034, "fx", Fn((V _arrowThis2148, int _argc2141, V c_2147, V _a2144, V _a2145, V _a2146, V[] _rest2142) => {
V p_2149 = default;
JsStrBuf f_2150 = null;
p_2149 = GetC(c_2147, "p", ref _ic[194]);
f_2150 = new JsStrBuf("");
InvokeC(SP_2033, "forEach", ref _ic[196], Fn((V _arrowThis2165, int _argc2151, V _a2153, V i_2157, V _a2155, V _a2156, V[] _rest2152) => {
V x_2160 = default;
V z_2162 = default;
V r_2164 = default;
{ V _t2158 = ListOf(_a2153);
{ V _t2159 = GetIdx(_t2158, 0D);
x_2160 = _t2159; }
{ V _t2161 = GetIdx(_t2158, 1D);
z_2162 = _t2161; }
{ V _t2163 = GetIdx(_t2158, 2D);
r_2164 = _t2163; }
}
f_2150.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_2149, ((V)(7.4)), x_2160, z_2162)).S("\">").V(InvokeC(Call(rep_38, V.Undef, ((V)(2D)), Fn((V _arrowThis2173, int _argc2166, V j_2172, V _a2169, V _a2170, V _a2171, V[] _rest2167) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2164) * 0.6))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2164) * 0.6))))).S("\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.7\">").V(Call(an_51, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((ToNum(r_2164) * 0.5))))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2164) * 1.3))))).End())), ((V)(1.8)), ((V)((((-ToNum(i_2157)) * 0.4) - (ToNum(j_2172) * 0.9)))))).V(Call(an_51, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((ToNum(r_2164) * 0.5))))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2164) * 1.3))))).End())), ((V)(1.8)), ((V)((((-ToNum(i_2157)) * 0.4) - (ToNum(j_2172) * 0.9)))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(1.8)), ((V)((((-ToNum(i_2157)) * 0.4) - (ToNum(j_2172) * 0.9)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _ic[195], ((V)("")))).S("</g>");
return default;
}, 2, "", true));
return NewObj(2).Put("defs", ((V)("<radialGradient id=\"sbg\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#b48cff\" stop-opacity=\"0.9\"/><stop offset=\"0.45\" stop-color=\"#b48cff\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#b48cff\" stop-opacity=\"0\"/></radialGradient>"))).Put("under", ((V)(f_2150.Str))).V;
return default;
}, 1, "", true));
return D_2034;
return default;
}, 1, "", true));
Set(N_24, "coneHearth", Fn((V _arrowThis2181, int _argc2174, V S_2180, V _a2177, V _a2178, V _a2179, V[] _rest2175) => {
V BK_2182 = default;
BK_2182 = ((V)("#2a2b2e"));
return NewObj(4).Put("w", ((V)(110D))).Put("d", ((V)(84D))).Put("build", Fn((V _arrowThis2190, int _argc2183, V P_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
V o_2191 = default;
o_2191 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(3D)), ((V)("#3a3c40")), Call(cer_35, V.Undef, NewObj(2).Put("rz", ((V)(31D))).Put("n", ((V)(28D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(33D)), ((V)(0.8)), ((V)("#55585e")), Call(cer_35, V.Undef, NewObj(2).Put("rz", ((V)(28D))).Put("n", ((V)(28D))).V)));
Invoke(o_2191, "push", Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(26D)), ((V)(30D)), BK_2182, Call(pt_37, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(13D)), ((V)(0D)), ((V)(1D))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.6))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D)), ((V)(15.8)), ((V)(30D)), BK_2182, Call(pt_37, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.32))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(89.6)), ((V)(0D)), ((V)(5.2)), ((V)(104D)), BK_2182, Call(pt_37, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(188D)), ((V)(0D)), ((V)(9D)), ((V)(3.4)), BK_2182, Call(pt_37, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(0D)), ((V)(5.7)), ((V)(1.4)), ((V)("#3e4045")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D))), Arr(((V)(2D)), ((V)(0D))), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)(1.5)), ((V)(1D))), Arr(((V)(1D)), ((V)(2D)))), "forEach", ref _ic[198], Fn((V _arrowThis2203, int _argc2192, V _a2194, V _a2195, V _a2196, V _a2197, V[] _rest2193) => {
double x_2204 = 0;
double y_2205 = 0;
V i_2200 = default;
V j_2202 = default;
{ V _t2198 = ListOf(_a2194);
{ V _t2199 = GetIdx(_t2198, 0D);
i_2200 = _t2199; }
{ V _t2201 = GetIdx(_t2198, 1D);
j_2202 = _t2201; }
}
x_2204 = (46D + (ToNum(i_2200) * 7.6));
y_2205 = ((4D + 3.8) + (ToNum(j_2202) * 6.8));
InvokeC(o_2191, "push", ref _ic[197], Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(x_2204)), ((V)(y_2205)))).Put("a", ((V)(3.8))).Put("b", ((V)(3.6))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)((-14D))), ((V)(0D))), Arr(((V)(12D)), ((V)(0D))))).Put("col", ((V)((SEqN(j_2202, 2D) ? "#7a5234" : "#8a5a34")))).Put("mat", ((V)("wood"))).V), Call(disc_18, V.Undef, ((V)(x_2204)), ((V)(y_2205)), ((V)(12D)), ((V)(3.2)), ((V)(0.4)), ((V)("#d9b48a")), Call(wd_34, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
InvokeSpread(o_2191, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(53.6)), ((V)(0D)), ((V)((-15D))), ((V)(26D)), ((V)(1.2)), ((V)(1.4)), BK_2182, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))).Add(Call(box_12, V.Undef, ((V)(53.6)), ((V)(0D)), ((V)(13D)), ((V)(26D)), ((V)(1.2)), ((V)(1.4)), BK_2182, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V))).Spread(InvokeC(Arr(((V)(41.8)), ((V)(65.4))), "map", ref _ic[199], Fn((V _arrowThis2213, int _argc2206, V x_2212, V _a2209, V _a2210, V _a2211, V[] _rest2207) => {
return Call(box_12, V.Undef, x_2212, ((V)(0D)), ((V)((-1D))), ((V)(1.2)), ((V)(14D)), ((V)(28D)), BK_2182, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V));
}, 1, "", true))).V);
return o_2191;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2221, int _argc2214, V c_2220, V _a2217, V _a2218, V _a2219, V[] _rest2215) => {
V p_2222 = default;
V k_2223 = default;
V q_2224 = default;
JsStrBuf f_2225 = null;
V F_2226 = default;
Tup g_2227 = default;
p_2222 = GetC(c_2220, "p", ref _ic[200]);
k_2223 = GetC(c_2220, "k", ref _ic[201]);
q_2224 = Call(p_2222, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(22.6)));
f_2225 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_2224)).S(")\"><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((15D * ToNum(k_2223)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((9.5 * ToNum(k_2223)))))).S("\" fill=\"#141210\" stroke=\"#4a4c52\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.1 * ToNum(k_2223)))))).S("\"/><ellipse cy=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_2223)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((12D * ToNum(k_2223)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.5 * ToNum(k_2223)))))).S("\" fill=\"url(#chot)\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.75;0.95;0.6")), ((V)(1.8)))).S("</ellipse>").S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-9D) * ToNum(k_2223)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_2223)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((18D * ToNum(k_2223)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_2223)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(k_2223)))))).S("\" fill=\"#5a3418\" transform=\"rotate(-6)\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-8D) * ToNum(k_2223)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((4.4 * ToNum(k_2223)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((16D * ToNum(k_2223)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2223)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_2223)))))).S("\" fill=\"#6a3e1e\" transform=\"rotate(8)\"/></g>").End());
F_2226 = InvokeC(GetC(RD_8, "H", ref _ic[202]), "fire", ref _ic[203], c_2220, Arr(Arr(((V)((-3D))), ((V)(40D)), ((V)(21D)), ((V)(0.55))), Arr(((V)(3.5)), ((V)(40.5)), ((V)(21.5)), ((V)(0.48)))));
f_2225.S("<g clip-path=\"url(#cclip)\">").V(GetC(F_2226, "over", ref _ic[204])).S("</g>");
g_2227 = CallT(p_2222, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)));
f_2225.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, g_2227.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, g_2227.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((30D * ToNum(k_2223)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((14D * ToNum(k_2223)))))).S("\" fill=\"#ff9a3a\" opacity=\"0.12\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.08;0.18;0.1")), ((V)(1.6)))).S("</ellipse>");
return NewObj(2).Put("defs", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"chot\" cx=\"50%\" cy=\"70%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#ffcf6a\"/><stop offset=\"0.5\" stop-color=\"#ff7a22\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#3a1a0a\" stop-opacity=\"0\"/></radialGradient><clipPath id=\"cclip\"><ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_2224, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_2224, 1D)) - (5D * ToNum(k_2223))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((15D * ToNum(k_2223)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((14.5 * ToNum(k_2223)))))).S("\"/></clipPath>").End()))).Put("front", ((V)(f_2225.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
BOOKC_73 = Arr(((V)("#7f2030")), ((V)("#1f4f3e")), ((V)("#2b3f7a")), ((V)("#c99a2e")), ((V)("#5a2a5e")), ((V)("#e9dfcc")), ((V)("#3a2a22")), ((V)("#a8592b")), ((V)("#2c2d31")), ((V)("#6b8fb8")), ((V)("#9fb58c")), ((V)("#d9483b")));
shelfBooks_74 = Fn((V _arrowThis2242, int _argc2228, V o_2234, V R_2235, V x0_2236, V x1_2237, V[] _rest2229) => {
V x_2243 = default;
V y_2238 = default;
V zb_2239 = default;
V dmax_2240 = default;
V hmax_2241 = default;
y_2238 = (_argc2228 > 4 ? _rest2229[0] : V.Undef);
zb_2239 = (_argc2228 > 5 ? _rest2229[1] : V.Undef);
dmax_2240 = (_argc2228 > 6 ? _rest2229[2] : V.Undef);
hmax_2241 = (_argc2228 > 7 ? _rest2229[3] : V.Undef);
x_2243 = Add(x0_2236, ((V)(0.6)));
while (LtN(x_2243, (ToNum(x1_2237) - 2D))) {
V k_2244 = default;
double w_2245 = 0;
double h_2246 = 0;
double d_2247 = 0;
V col_2248 = default;
V zf_2249 = default;
k_2244 = Call(R_2235, V.Undef);
if ((LtN(k_2244, 0.08) && ((ToNum(x1_2237) - ToNum(x_2243)) > 14D))) {
V t_2250 = default;
t_2250 = Call(R_2235, V.Undef);
if (LtN(t_2250, 0.5)) {
InvokeC(o_2234, "push", ref _ic[205], Call(cyl_13, V.Undef, Add(x_2243, ((V)(4D))), y_2238, Add(zb_2239, ((V)((ToNum(dmax_2240) / 2D)))), ((V)(3.2)), ((V)((ToNum(hmax_2241) * 0.55))), GetIdx(Arr(((V)("#e9e4da")), ((V)("#3f6a8a")), ((V)("#c8693f"))), System.Math.Floor((ToNum(Call(R_2235, V.Undef)) * 3D))), Call(cer_35, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)((ToNum(hmax_2241) * 0.3))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(hmax_2241) * 0.55))), ((V)(0D)), ((V)(0.5))))).V)));
} else {
InvokeC(o_2234, "push", ref _ic[206], Call(cyl_13, V.Undef, Add(x_2243, ((V)(4D))), y_2238, Add(zb_2239, ((V)((ToNum(dmax_2240) / 2D)))), ((V)(2.6)), ((V)(1.4)), ((V)("#3a2a22")), Call(wd_34, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(ball_14, V.Undef, Add(x_2243, ((V)(4D))), Add(y_2238, ((V)(1.4))), Add(zb_2239, ((V)((ToNum(dmax_2240) / 2D)))), ((V)(3.6)), ((V)("#6b8fb8")), NewObj(2).Put("k", ((V)(6D))).Put("n", ((V)(12D))).V));
}
x_2243 = Add(x_2243, ((V)(9D)));
continue;
}
if ((LtN(k_2244, 0.16) && ((ToNum(x1_2237) - ToNum(x_2243)) > 14D))) {
double w_2251 = 0;
w_2251 = (11D + (ToNum(Call(R_2235, V.Undef)) * 3D));
Call(rep_38, V.Undef, ((V)((3D + System.Math.Floor((ToNum(Call(R_2235, V.Undef)) * 3D))))), Fn((V _arrowThis2259, int _argc2252, V j_2258, V _a2255, V _a2256, V _a2257, V[] _rest2253) => {
return InvokeC(o_2234, "push", ref _ic[207], Call(box_12, V.Undef, Add(x_2243, ((V)((w_2251 / 2D)))), Add(y_2238, ((V)((ToNum(j_2258) * 2.6)))), Add(zb_2239, ((V)((ToNum(dmax_2240) / 2D)))), ((V)((w_2251 - (ToNum(j_2258) * 0.6)))), ((V)(2.4)), ((V)(((ToNum(dmax_2240) - 2D) - (ToNum(j_2258) * 0.4)))), GetIdx(BOOKC_73, System.Math.Floor((ToNum(Call(R_2235, V.Undef)) * 12D))), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
}, 1, "", true));
x_2243 = Add(x_2243, ((V)((w_2251 + 1D))));
continue;
}
w_2245 = (2.4 + (ToNum(Call(R_2235, V.Undef)) * 2.6));
h_2246 = (ToNum(hmax_2241) * (0.7 + (ToNum(Call(R_2235, V.Undef)) * 0.28)));
d_2247 = (ToNum(dmax_2240) - (ToNum(Call(R_2235, V.Undef)) * 3D));
col_2248 = GetIdx(BOOKC_73, System.Math.Floor((ToNum(Call(R_2235, V.Undef)) * 12D)));
zf_2249 = Add(zb_2239, ((V)(d_2247)));
InvokeC(o_2234, "push", ref _ic[208], Call(box_12, V.Undef, Add(x_2243, ((V)((w_2245 / 2D)))), y_2238, Add(zb_2239, ((V)((d_2247 / 2D)))), ((V)(w_2245)), ((V)(h_2246)), ((V)(d_2247)), col_2248, Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
if (LtN(Call(R_2235, V.Undef), 0.7)) {
InvokeC(Arr(((V)(0.78)), ((V)(0.18))), "forEach", ref _ic[210], Fn((V _arrowThis2267, int _argc2260, V t_2266, V _a2263, V _a2264, V _a2265, V[] _rest2261) => {
return InvokeC(o_2234, "push", ref _ic[209], Call(box_12, V.Undef, Add(x_2243, ((V)((w_2245 / 2D)))), Add(y_2238, ((V)((h_2246 * ToNum(t_2266))))), Add(zf_2249, ((V)(0.15))), ((V)((w_2245 * 0.86))), ((V)(0.7)), ((V)(0.3)), GOLD_26, Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
}, 1, "", true));
}
x_2243 = Add(x_2243, ((V)((w_2245 + 0.2))));
}
return default;
}, 8, "", true);
Set(N_24, "library", Fn((V _arrowThis2275, int _argc2268, V S_2274, V _a2271, V _a2272, V _a2273, V[] _rest2269) => {
double W_2276 = 0;
double H_2277 = 0;
double DD_2278 = 0;
V WAL_2279 = default;
V WD_2280 = default;
V ys_2281 = default;
V bays_2282 = default;
double zb_2283 = 0;
double LX_2284 = 0;
V lz_2285 = default;
V R_2286 = default;
V lev_2287 = default;
V L_2288 = default;
W_2276 = 170D;
H_2277 = 150D;
DD_2278 = 38D;
WAL_2279 = ((V)("#5b3820"));
WD_2280 = ((V)("#4a2c18"));
ys_2281 = Arr(((V)(10D)), ((V)(38D)), ((V)(66D)), ((V)(94D)), ((V)(122D)));
bays_2282 = Arr(Arr(((V)((((-W_2276) / 2D) + 6D))), ((V)((-27D)))), Arr(((V)((-24.5))), ((V)(24.5))), Arr(((V)(27D)), ((V)(((W_2276 / 2D) - 6D)))));
zb_2283 = (((-DD_2278) / 2D) + 3D);
LX_2284 = 32D;
lz_2285 = Fn((V _arrowThis2296, int _argc2289, V y_2295, V _a2292, V _a2293, V _a2294, V[] _rest2290) => {
return ((V)((50D - ((ToNum(y_2295) / 132D) * 28D))));
}, 1, "", true);
R_2286 = Call(rng_40, V.Undef, ((V)(JsStrBuf.Begin().S("lib").V((GetC(S_2274, "nm", ref _ic[211]) is var _t2297 && Truthy(_t2297) ? _t2297 : ((V)("")))).End())));
lev_2287 = InvokeC(ys_2281, "map", ref _ic[215], Fn((V _arrowThis2306, int _argc2298, V y_2304, V j_2305, V _a2302, V _a2303, V[] _rest2299) => {
V o_2307 = default;
double top_2308 = 0;
o_2307 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(y_2304) - 2.4))), ((V)(0D)), ((V)((W_2276 - 10D))), ((V)(2.4)), ((V)((DD_2278 - 2D))), WAL_2279, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(y_2304) - 2.4))), ((V)(((DD_2278 / 2D) - 0.6))), ((V)((W_2276 - 10D))), ((V)(2.4)), ((V)(0.9)), Call(shade_21, V.Undef, WAL_2279, ((V)(1.15))), Call(wd_34, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V)));
top_2308 = (LtN(j_2305, 4D) ? (ToNum(GetK(ys_2281, Add(j_2305, ((V)(1D))))) - 2.4) : H_2277);
InvokeC(Arr(((V)((-25.75))), ((V)(25.75))), "forEach", ref _ic[213], Fn((V _arrowThis2316, int _argc2309, V x_2315, V _a2312, V _a2313, V _a2314, V[] _rest2310) => {
return InvokeC(o_2307, "push", ref _ic[212], Call(box_12, V.Undef, x_2315, y_2304, ((V)(0D)), ((V)(2.5)), ((V)((top_2308 - ToNum(y_2304)))), ((V)((DD_2278 - 2D))), WAL_2279, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
InvokeC(bays_2282, "forEach", ref _ic[214], Fn((V _arrowThis2328, int _argc2317, V _a2319, V _a2320, V _a2321, V _a2322, V[] _rest2318) => {
V a_2325 = default;
V b_2327 = default;
{ V _t2323 = ListOf(_a2319);
{ V _t2324 = GetIdx(_t2323, 0D);
a_2325 = _t2324; }
{ V _t2326 = GetIdx(_t2323, 1D);
b_2327 = _t2326; }
}
return Call(shelfBooks_74, V.Undef, o_2307, R_2286, a_2325, b_2327, y_2304, ((V)(zb_2283)), ((V)((DD_2278 - 9D))), ((V)(Min(24D, ((top_2308 - ToNum(y_2304)) - 3D)))));
}, 1, "", true));
return o_2307;
return default;
}, 2, "", true));
L_2288 = Arr(NewObj(2).Put("back", ((V)(1D))).Put("build", FnTup((V _arrowThis2336, int _argc2329, V P_2335, V _a2332, V _a2333, V _a2334, V[] _rest2330) => {
return new Tup(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((((-DD_2278) / 2D) + 1D))), ((V)((W_2276 - 4D))), ((V)(H_2277)), ((V)(2D)), WD_2280, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((-((W_2276 / 2D) - 3D)))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(H_2277)), ((V)(DD_2278)), WAL_2279, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
}, 1, "build", true)).V);
InvokeC(lev_2287, "forEach", ref _ic[217], Fn((V _arrowThis2344, int _argc2337, V o_2343, V _a2340, V _a2341, V _a2342, V[] _rest2338) => {
return InvokeC(L_2288, "push", ref _ic[216], NewObj(1).Put("build", Fn((V _arrowThis2352, int _argc2345, V P_2351, V _a2348, V _a2349, V _a2350, V[] _rest2346) => {
return o_2343;
}, 1, "build", true)).V);
}, 1, "", true));
InvokeC(L_2288, "push", ref _ic[218], NewObj(1).Put("build", FnTup((V _arrowThis2360, int _argc2353, V P_2359, V _a2356, V _a2357, V _a2358, V[] _rest2354) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(H_2277)), ((V)(0D)), ((V)((W_2276 + 4D))), ((V)(4D)), ((V)((DD_2278 + 4D))), WAL_2279, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_2277 + 4D))), ((V)((-1D))), ((V)((W_2276 + 8D))), ((V)(2.6)), ((V)((DD_2278 + 8D))), Call(shade_21, V.Undef, WAL_2279, ((V)(1.08))), Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_2277 - 1.2))), ((V)(((DD_2278 / 2D) - 1D))), ((V)((W_2276 - 10D))), ((V)(1D)), ((V)(0.6)), ((V)("#ffe9b0")), Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "build", true)).V, NewObj(1).Put("build", FnTup((V _arrowThis2368, int _argc2361, V P_2367, V _a2364, V _a2365, V _a2366, V[] _rest2362) => {
return new Tup(Call(box_12, V.Undef, ((V)(((W_2276 / 2D) - 3D))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(H_2277)), ((V)(DD_2278)), WAL_2279, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
}, 1, "build", true)).V);
InvokeC(L_2288, "push", ref _ic[223], NewObj(1).Put("build", Fn((V _arrowThis2376, int _argc2369, V P_2375, V _a2372, V _a2373, V _a2374, V[] _rest2370) => {
V o_2377 = default;
double ry_2378 = 0;
double rz_2379 = 0;
o_2377 = Arr();
ry_2378 = 134D;
rz_2379 = 22D;
InvokeSpread(o_2377, "push", new ArrBuilder().Add(Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(rz_2379)), ((V)(ry_2378)))).Put("a", ((V)(1.4))).Put("b", ((V)(1.4))).Put("n", ((V)(10D))).Put("rings", Arr(Arr(((V)((((-W_2276) / 2D) + 4D))), ((V)(0D))), Arr(((V)(((W_2276 / 2D) - 4D))), ((V)(0D))))).Put("col", ((V)("#d4a548"))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V)).Spread(InvokeC(Arr(((V)((((-W_2276) / 2D) + 8D))), ((V)(0D)), ((V)(((W_2276 / 2D) - 8D)))), "map", ref _ic[219], Fn((V _arrowThis2387, int _argc2380, V x_2386, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
return Call(box_12, V.Undef, x_2386, ((V)((ry_2378 - 1D))), ((V)((19.5 - 2D))), ((V)(2D)), ((V)(2.4)), ((V)(5D)), ((V)("#b8862e")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V));
}, 1, "", true))).V);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[221], Fn((V _arrowThis2395, int _argc2388, V sg_2394, V _a2391, V _a2392, V _a2393, V[] _rest2389) => {
double x_2396 = 0;
x_2396 = (LX_2284 + (ToNum(sg_2394) * 10D));
InvokeC(o_2377, "push", ref _ic[220], Call(prism_19, V.Undef, ((V)((x_2396 - 1.3))), ((V)((x_2396 + 1.3))), Arr(Arr(((V)((H2397(0D) + 1.6))), ((V)(0D))), Arr(((V)((H2397(0D) + 4.2))), ((V)(0D))), Arr(((V)((H2397(132D) + 2.6))), ((V)(132D))), Arr(((V)(H2397(132D))), ((V)(132D)))), ((V)("#7a4a2a")), Call(wd_34, V.Undef)), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((H2397(0D) + 2.9))), ((V)(2.6)))).Put("a", ((V)(2.6))).Put("b", ((V)(2.6))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)((x_2396 - 1.6))), ((V)(0D))), Arr(((V)((x_2396 + 1.6))), ((V)(0D))))).Put("col", ((V)("#2c2d31"))).Put("mat", ((V)("metal"))).V), Call(box_12, V.Undef, ((V)(x_2396)), ((V)(131D)), ((V)((H2397(132D) - 0.4))), ((V)(2D)), ((V)(4D)), ((V)(3D)), ((V)("#b8862e")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
return default;
}, 1, "", true));
Call(rep_38, V.Undef, ((V)(8D)), Fn((V _arrowThis2405, int _argc2398, V i_2404, V _a2401, V _a2402, V _a2403, V[] _rest2399) => {
double y_2406 = 0;
y_2406 = (14D + (ToNum(i_2404) * 15.5));
InvokeC(o_2377, "push", ref _ic[222], Call(slabX_16, V.Undef, ((V)(LX_2284)), ((V)(y_2406)), ((V)((H2397(y_2406) + 1.6))), ((V)(18.4)), ((V)(1.6)), ((V)(2.6)), ((V)("#8a5a34")), Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
return default;
}, 1, "", true));
return o_2377;
return default;
}, 1, "build", true)).V);
return NewObj(5).Put("w", ((V)((W_2276 + 6D)))).Put("d", ((V)((DD_2278 + 30D)))).Put("layers", L_2288).Put("build", FnTup((V _arrowThis2414, int _argc2407, V P_2413, V _a2410, V _a2411, V _a2412, V[] _rest2408) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_2276 - 6D))), ((V)(8D)), ((V)((DD_2278 - 4D))), Call(shade_21, V.Undef, WAL_2279, ((V)(0.85))), Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
}, 1, "build", true)).Put("glow", Fn((V _arrowThis2421, int _argc2415, V _a2417, V _a2418, V _a2419, V _a2420, V[] _rest2416) => {
return NewObj(3).Put("y", ((V)(120D))).Put("r", ((V)(70D))).Put("c", ((V)("url(#gWarm)"))).V;
}, 0, "glow", true)).V;
return default;
}, 1, "", true));
Set(N_24, "archBook", Fn((V _arrowThis2429, int _argc2422, V S_2428, V _a2425, V _a2426, V _a2427, V[] _rest2423) => {
double W_2430 = 0;
double H_2431 = 0;
double DD_2432 = 0;
V PNT_2433 = default;
V OAK_2434 = default;
V bays_2435 = default;
double ZF_2436 = 0;
double SPR_2437 = 0;
W_2430 = 176D;
H_2431 = 148D;
DD_2432 = 34D;
PNT_2433 = ((V)("#ece4d4"));
OAK_2434 = ((V)("#c8925a"));
bays_2435 = Arr(Arr(((V)((-58D))), ((V)(25D)), ((V)("b"))), Arr(((V)(0D)), ((V)(30D)), ((V)("n"))), Arr(((V)(58D)), ((V)(25D)), ((V)("b"))));
ZF_2436 = (DD_2432 / 2D);
SPR_2437 = 106D;
return NewObj(4).Put("w", ((V)((W_2430 + 6D)))).Put("d", ((V)((DD_2432 + 6D)))).Put("build", Fn((V _arrowThis2445, int _argc2438, V P_2444, V _a2441, V _a2442, V _a2443, V[] _rest2439) => {
V R_2446 = default;
V o_2447 = default;
double zb_2448 = 0;
R_2446 = Call(rng_40, V.Undef, ((V)(JsStrBuf.Begin().S("arch").V((GetC(S_2428, "nm", ref _ic[224]) is var _t2449 && Truthy(_t2449) ? _t2449 : ((V)("")))).End())));
o_2447 = Arr();
zb_2448 = (((-DD_2432) / 2D) + 2.5);
InvokeC(o_2447, "push", ref _ic[225], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((((-DD_2432) / 2D) + 1D))), ((V)((W_2430 - 4D))), ((V)(H_2431)), ((V)(2D)), ((V)("#d9cfbc")), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_2430)), ((V)(9D)), ((V)(DD_2432)), PNT_2433, Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[227], Fn((V _arrowThis2457, int _argc2450, V sg_2456, V _a2453, V _a2454, V _a2455, V[] _rest2451) => {
return InvokeC(o_2447, "push", ref _ic[226], Call(box_12, V.Undef, ((V)((ToNum(sg_2456) * ((W_2430 / 2D) - 3D)))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(H_2431)), ((V)(DD_2432)), PNT_2433, Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
}, 1, "", true));
InvokeC(o_2447, "push", ref _ic[228], Call(box_12, V.Undef, ((V)(0D)), ((V)(H_2431)), ((V)(0D)), ((V)((W_2430 + 4D))), ((V)(4D)), ((V)((DD_2432 + 4D))), PNT_2433, Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_2431 + 4D))), ((V)((-1D))), ((V)((W_2430 + 8D))), ((V)(3D)), ((V)((DD_2432 + 8D))), Call(mix_22, V.Undef, PNT_2433, ((V)("#ffffff")), ((V)(0.3))), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(bays_2435, "forEach", ref _ic[232], Fn((V _arrowThis2471, int _argc2458, V _a2460, V _a2461, V _a2462, V _a2463, V[] _rest2459) => {
V x_2466 = default;
V hw_2468 = default;
V t_2470 = default;
{ V _t2464 = ListOf(_a2460);
{ V _t2465 = GetIdx(_t2464, 0D);
x_2466 = _t2465; }
{ V _t2467 = GetIdx(_t2464, 1D);
hw_2468 = _t2467; }
{ V _t2469 = GetIdx(_t2464, 2D);
t_2470 = _t2469; }
}
if (SEqS(t_2470, "b")) {
InvokeC(Arr(((V)(36D)), ((V)(64D)), ((V)(92D)), ((V)(118D))), "forEach", ref _ic[230], Fn((V _arrowThis2479, int _argc2472, V y_2478, V _a2475, V _a2476, V _a2477, V[] _rest2473) => {
return InvokeC(o_2447, "push", ref _ic[229], Call(box_12, V.Undef, x_2466, ((V)((ToNum(y_2478) - 2.2))), ((V)((-1D))), ((V)((ToNum(hw_2468) * 2D))), ((V)(2.2)), ((V)((DD_2432 - 6D))), OAK_2434, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
}, 1, "", true));
InvokeC(Arr(((V)(9D)), ((V)(36D)), ((V)(64D)), ((V)(92D)), ((V)(118D))), "forEach", ref _ic[231], Fn((V _arrowThis2487, int _argc2480, V y_2486, V _a2483, V _a2484, V _a2485, V[] _rest2481) => {
return Call(shelfBooks_74, V.Undef, o_2447, R_2446, ((V)((ToNum(x_2466) - ToNum(hw_2468)))), Add(x_2466, hw_2468), y_2486, ((V)(zb_2448)), ((V)((DD_2432 - 10D))), ((V)(24D)));
}, 1, "", true));
} else {
Invoke(o_2447, "push", Call(box_12, V.Undef, x_2466, ((V)(9D)), ((V)(0D)), ((V)((ToNum(hw_2468) * 2D))), ((V)(22D)), ((V)((DD_2432 - 4D))), PNT_2433, Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("y"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_2466, ((V)(1D)))).Put("a", ((V)((ToNum(hw_2468) - 1D)))).Put("b", ((V)(((DD_2432 / 2D) - 3D)))).Put("r", ((V)(6D))).Put("rings", Arr(Arr(((V)(31D)), ((V)(1.4)), ((V)(0.97))), Arr(((V)(32.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(37D)), ((V)(0D)), ((V)(1D))), Arr(((V)(39D)), ((V)(3D)), ((V)(0.94))), Arr(((V)(40D)), ((V)(7D)), ((V)(0.84))))).Put("col", ((V)("#6b8fb8"))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((zb_2448 + 6D))), ((V)(46D)))).Put("a", ((V)(6D))).Put("b", ((V)(6D))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)(((ToNum(x_2466) - ToNum(hw_2468)) + 2D))), ((V)(0D)), ((V)(0.75))), Arr(((V)(((ToNum(x_2466) - ToNum(hw_2468)) + 4D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(x_2466, hw_2468)) - 4D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(x_2466, hw_2468)) - 2D))), ((V)(0D)), ((V)(0.75))))).Put("col", ((V)("#e9d9b0"))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V), Call(throwP_68, V.Undef, ((V)((ToNum(x_2466) - 14D))), ((V)(39D)), ((V)((zb_2448 + 13D))), ((V)(18D)), ((V)("#c99a2e"))), Call(throwP_68, V.Undef, Add(x_2466, ((V)(15D))), ((V)(39D)), ((V)((zb_2448 + 13D))), ((V)(16D)), ((V)("#efe4cc"))), Call(box_12, V.Undef, x_2466, ((V)(98D)), ((V)((zb_2448 + 0.6))), ((V)(2.4)), ((V)(2.4)), ((V)(3D)), GOLD_26, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(cyl_13, V.Undef, x_2466, ((V)(92D)), ((V)((zb_2448 + 4D))), ((V)(4.2)), ((V)(6D)), ((V)("#fff2c8")), NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V), Call(ball_14, V.Undef, x_2466, ((V)(93D)), ((V)((zb_2448 + 4D))), ((V)(1.6)), ((V)("#ffe9a0")), Call(em_25, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)), Call(slab_15, V.Undef, x_2466, ((V)(56D)), ((V)((zb_2448 + 0.3))), ((V)(30D)), ((V)(24D)), ((V)(1D)), ((V)("#3a2a22")), Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(slab_15, V.Undef, x_2466, ((V)(58D)), ((V)((zb_2448 + 1D))), ((V)(26D)), ((V)(20D)), ((V)(0.4)), ((V)("#9fb58c")), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}
return default;
}, 1, "", true));
return o_2447;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2495, int _argc2488, V c_2494, V _a2491, V _a2492, V _a2493, V[] _rest2489) => {
V p_2496 = default;
V open_2497 = default;
V frame_2498 = default;
V mold_2499 = default;
V key_2500 = default;
V f_2501 = default;
p_2496 = GetC(c_2494, "p", ref _ic[233]);
open_2497 = InvokeC(InvokeC(bays_2435, "map", ref _ic[234], Fn((V _arrowThis2515, int _argc2502, V _a2504, V _a2505, V _a2506, V _a2507, V[] _rest2503) => {
double bot_2516 = 0;
V x_2510 = default;
V hw_2512 = default;
V t_2514 = default;
{ V _t2508 = ListOf(_a2504);
{ V _t2509 = GetIdx(_t2508, 0D);
x_2510 = _t2509; }
{ V _t2511 = GetIdx(_t2508, 1D);
hw_2512 = _t2511; }
{ V _t2513 = GetIdx(_t2508, 2D);
t_2514 = _t2513; }
}
bot_2516 = (SEqS(t_2514, "n") ? 9D : 9D);
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_2510) - ToNum(hw_2512))).S(" ").N((H_2431 - bot_2516)).S("V").N((H_2431 - SPR_2437)).S("A").V(hw_2512).S(" ").V(hw_2512).S(" 0 0 1 ").V(Add(x_2510, hw_2512)).S(" ").N((H_2431 - SPR_2437)).S("V").N((H_2431 - bot_2516)).S("Z").End()));
return default;
}, 1, "", true)), "join", ref _ic[235], ((V)("")));
frame_2498 = ((V)(JsStrBuf.Begin().S("M").N(((-W_2430) / 2D)).S(" 0H").N((W_2430 / 2D)).S("V").N(H_2431).S("H").N(((-W_2430) / 2D)).S("Z").V(open_2497).End()));
mold_2499 = InvokeC(InvokeC(bays_2435, "map", ref _ic[236], Fn((V _arrowThis2528, int _argc2517, V _a2519, V _a2520, V _a2521, V _a2522, V[] _rest2518) => {
V x_2525 = default;
V hw_2527 = default;
{ V _t2523 = ListOf(_a2519);
{ V _t2524 = GetIdx(_t2523, 0D);
x_2525 = _t2524; }
{ V _t2526 = GetIdx(_t2523, 1D);
hw_2527 = _t2526; }
}
return ((V)(JsStrBuf.Begin().S("M").N(((ToNum(x_2525) - ToNum(hw_2527)) - 1.6)).S(" ").N((H_2431 - 9D)).S("V").N((H_2431 - SPR_2437)).S("A").V(Add(hw_2527, ((V)(1.6)))).S(" ").V(Add(hw_2527, ((V)(1.6)))).S(" 0 0 1 ").V(Add(Add(x_2525, hw_2527), ((V)(1.6)))).S(" ").N((H_2431 - SPR_2437)).S("V").N((H_2431 - 9D)).End()));
}, 1, "", true)), "join", ref _ic[237], ((V)("")));
key_2500 = InvokeC(InvokeC(bays_2435, "map", ref _ic[238], Fn((V _arrowThis2540, int _argc2529, V _a2531, V _a2532, V _a2533, V _a2534, V[] _rest2530) => {
V x_2537 = default;
V hw_2539 = default;
{ V _t2535 = ListOf(_a2531);
{ V _t2536 = GetIdx(_t2535, 0D);
x_2537 = _t2536; }
{ V _t2538 = GetIdx(_t2535, 1D);
hw_2539 = _t2538; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(x_2537) - 3D)).S(" ").V(Call(f1_23, V.Undef, ((V)((((H_2431 - SPR_2437) - ToNum(hw_2539)) - 3.5))))).S("H").V(Add(x_2537, ((V)(3D)))).S("L").V(Add(x_2537, ((V)(2D)))).S(" ").V(Call(f1_23, V.Undef, ((V)((((H_2431 - SPR_2437) - ToNum(hw_2539)) + 3D))))).S("H").N((ToNum(x_2537) - 2D)).S("Z\" fill=\"#f6f0e4\" stroke=\"#c9bfae\" stroke-width=\"0.4\"/>").End()));
}, 1, "", true)), "join", ref _ic[239], ((V)("")));
f_2501 = ((V)(JsStrBuf.Begin().S("<defs><clipPath id=\"abcl\"><path transform=\"").V(Call(plane_44, V.Undef, p_2496, ((V)((ZF_2436 + 0.2))), ((V)(H_2431)), ((V)(0D)))).S("\" d=\"").V(open_2497).S("\"/></clipPath></defs><g clip-path=\"url(#abcl)\"><g transform=\"").V(Call(plane_44, V.Undef, p_2496, ((V)((ZF_2436 - 4D))), ((V)(H_2431)), ((V)(0D)))).S("\"><path d=\"").V(frame_2498).S("\" fill=\"#c9bfae\" fill-rule=\"evenodd\"/></g></g><g transform=\"").V(Call(plane_44, V.Undef, p_2496, ((V)((ZF_2436 + 0.2))), ((V)(H_2431)), ((V)(0D)))).S("\"><path d=\"").V(frame_2498).S("\" fill=\"").V(PNT_2433).S("\" fill-rule=\"evenodd\" stroke=\"#a89c88\" stroke-width=\"0.8\"/><path d=\"").V(frame_2498).S("\" fill=\"url(#p3glass)\" fill-rule=\"evenodd\" opacity=\"0.35\"/><path d=\"").V(mold_2499).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.9\" opacity=\"0.8\"/><path d=\"").V(mold_2499).S("\" fill=\"none\" stroke=\"#b9ad98\" stroke-width=\"0.4\" transform=\"translate(0.9 0.9)\"/>").V(key_2500).S("</g>").End()));
return NewObj(2).Put("defs", PATS_60).Put("front", f_2501).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "vault", Fn((V _arrowThis2548, int _argc2541, V S_2547, V _a2544, V _a2545, V _a2546, V[] _rest2542) => {
double W_2549 = 0;
double H_2550 = 0;
double DD_2551 = 0;
V FR_2552 = default;
V ys_2553 = default;
double ZF_2554 = 0;
V STEEL_2555 = default;
W_2549 = 112D;
H_2550 = 160D;
DD_2551 = 36D;
FR_2552 = ((V)("#2b2622"));
ys_2553 = Arr(((V)(10D)), ((V)(42D)), ((V)(74D)), ((V)(106D)), ((V)(138D)));
ZF_2554 = (DD_2551 / 2D);
STEEL_2555 = Arr(((V)("#aab3bb")), ((V)("#7d858e")), ((V)("#d4a548")), ((V)("#9a3a3a")), ((V)("#3f6aa8")), ((V)("#c9ced3")), ((V)("#5a5e66")), ((V)("#b07a2a")));
return NewObj(5).Put("w", ((V)((W_2549 + 6D)))).Put("d", ((V)((DD_2551 + 6D)))).Put("glow", Fn((V _arrowThis2562, int _argc2556, V _a2558, V _a2559, V _a2560, V _a2561, V[] _rest2557) => {
return NewObj(3).Put("y", ((V)(80D))).Put("r", ((V)(70D))).Put("c", ((V)("url(#gWarm)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis2570, int _argc2563, V P_2569, V _a2566, V _a2567, V _a2568, V[] _rest2564) => {
V R_2571 = default;
V o_2572 = default;
R_2571 = Call(rng_40, V.Undef, ((V)("vault")));
o_2572 = Arr();
InvokeC(o_2572, "push", ref _ic[240], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((((-DD_2551) / 2D) + 1D))), ((V)((W_2549 - 2D))), ((V)(H_2550)), ((V)(2D)), ((V)("#1a1820")), Call(fb_36, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_2549)), ((V)(6D)), ((V)(DD_2551)), FR_2552, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_2550 - 4D))), ((V)(0D)), ((V)(W_2549)), ((V)(6D)), ((V)(DD_2551)), FR_2552, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[242], Fn((V _arrowThis2584, int _argc2573, V _a2575, V _a2576, V _a2577, V _a2578, V[] _rest2574) => {
V a_2581 = default;
V b_2583 = default;
{ V _t2579 = ListOf(_a2575);
{ V _t2580 = GetIdx(_t2579, 0D);
a_2581 = _t2580; }
{ V _t2582 = GetIdx(_t2579, 1D);
b_2583 = _t2582; }
}
return InvokeC(o_2572, "push", ref _ic[241], Call(box_12, V.Undef, ((V)((ToNum(a_2581) * ((W_2549 / 2D) - 1.8)))), ((V)(6D)), ((V)((ToNum(b_2583) * ((DD_2551 / 2D) - 1.8)))), ((V)(3.6)), ((V)((H_2550 - 10D))), ((V)(3.6)), FR_2552, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
}, 1, "", true));
InvokeC(InvokeC(ys_2553, "slice", ref _ic[244], ((V)(1D))), "forEach", ref _ic[245], Fn((V _arrowThis2592, int _argc2585, V y_2591, V _a2588, V _a2589, V _a2590, V[] _rest2586) => {
return InvokeC(o_2572, "push", ref _ic[243], Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(y_2591) - 1.2))), ((V)((-1D))), ((V)((W_2549 - 6D))), ((V)(1.2)), ((V)((DD_2551 - 6D))), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("op", ((V)(0.4))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(y_2591) - 2.1))), ((V)((ZF_2554 - 5D))), ((V)((W_2549 - 8D))), ((V)(0.8)), ((V)(0.8)), ((V)("#fff1c8")), Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
InvokeC(ys_2553, "forEach", ref _ic[248], Fn((V _arrowThis2601, int _argc2593, V y_2599, V j_2600, V _a2597, V _a2598, V[] _rest2594) => {
double x_2602 = 0;
double z_2603 = 0;
if (SEqN(j_2600, 4D)) {
return default;
}
x_2602 = (((-W_2549) / 2D) + 6D);
z_2603 = (-4D);
InvokeC(o_2572, "push", ref _ic[246], Call(box_12, V.Undef, ((V)((((-W_2549) / 2D) + 26D))), y_2599, ((V)((z_2603 + 2D))), ((V)(12D)), ((V)(2D)), ((V)(6D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(slab_15, V.Undef, ((V)((((-W_2549) / 2D) + 26D))), Add(y_2599, ((V)(2D))), ((V)((z_2603 + 2D))), ((V)(15D)), ((V)(21D)), ((V)(1.6)), GetIdx(STEEL_2555, ((ToNum(j_2600) * 3D) % 8D)), Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V)), Call(disc_18, V.Undef, ((V)(((((-W_2549) / 2D) + 26D) + (NumTruthy((ToNum(j_2600) % 2D)) ? 3D : (-3D))))), Add(y_2599, ((V)(14D))), ((V)((z_2603 + 2.9))), ((V)(3.6)), ((V)(0.3)), GetK(Arr(((V)("#ffd66b")), ((V)("#e8fdff")), ((V)("#ff9d4a")), ((V)("#a6f06a"))), j_2600), NewObj(2).Put("noOut", ((V)(1D))).Put("n", ((V)(14D))).V), Call(box_12, V.Undef, ((V)((((-W_2549) / 2D) + 26D))), Add(y_2599, ((V)(5D))), ((V)((z_2603 + 2.95))), ((V)(11D)), ((V)(1.6)), ((V)(0.3)), ((V)("#14151a")), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V));
x_2602 = (((-W_2549) / 2D) + 36D);
while ((x_2602 < ((W_2549 / 2D) - 6D))) {
double w_2604 = 0;
V col_2605 = default;
w_2604 = (1.5 + (ToNum(Call(R_2571, V.Undef)) * 0.5));
col_2605 = GetIdx(STEEL_2555, System.Math.Floor((ToNum(Call(R_2571, V.Undef)) * 8D)));
InvokeC(o_2572, "push", ref _ic[247], Call(box_12, V.Undef, ((V)((x_2602 + (w_2604 / 2D)))), y_2599, ((V)(z_2603)), ((V)(w_2604)), ((V)(19D)), ((V)(13.5)), col_2605, Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((x_2602 + (w_2604 / 2D)))), Add(y_2599, ((V)(14D))), ((V)((z_2603 + 6.9))), ((V)((w_2604 * 0.7))), ((V)(2.6)), ((V)(0.3)), ((V)((LtN(Call(R_2571, V.Undef), 0.5) ? "#ffffff" : "#14151a"))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
x_2602 = (x_2602 + (w_2604 + 0.25));
}
return default;
}, 2, "", true));
InvokeC(ys_2553, "forEach", ref _ic[250], Fn((V _arrowThis2613, int _argc2606, V y_2612, V _a2609, V _a2610, V _a2611, V[] _rest2607) => {
return InvokeC(o_2572, "push", ref _ic[249], Call(cyl_13, V.Undef, ((V)((-20D))), Add(y_2612, ((V)(26.6))), ((V)((-6D))), ((V)(1.8)), ((V)(0.8)), ((V)("#fff6dc")), Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(cyl_13, V.Undef, ((V)(20D)), Add(y_2612, ((V)(26.6))), ((V)((-6D))), ((V)(1.8)), ((V)(0.8)), ((V)("#fff6dc")), Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)));
}, 1, "", true));
InvokeC(o_2572, "push", ref _ic[251], Call(slab_15, V.Undef, ((V)(((-W_2549) / 4D))), ((V)(6D)), ((V)((ZF_2554 - 0.4))), ((V)(((W_2549 / 2D) - 2D))), ((V)((H_2550 - 10D))), ((V)(0.8)), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("op", ((V)(0.14))).V)), Call(slab_15, V.Undef, ((V)((W_2549 / 4D))), ((V)(6D)), ((V)((ZF_2554 - 0.4))), ((V)(((W_2549 / 2D) - 2D))), ((V)((H_2550 - 10D))), ((V)(0.8)), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("op", ((V)(0.14))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[253], Fn((V _arrowThis2621, int _argc2614, V sg_2620, V _a2617, V _a2618, V _a2619, V[] _rest2615) => {
return InvokeC(o_2572, "push", ref _ic[252], Call(box_12, V.Undef, ((V)((ToNum(sg_2620) * 0.9))), ((V)(6D)), ((V)((ZF_2554 + 0.2))), ((V)(1.8)), ((V)((H_2550 - 10D))), ((V)(1.8)), FR_2552, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(cyl_13, V.Undef, ((V)((ToNum(sg_2620) * 4D))), ((V)(50D)), ((V)((ZF_2554 + 2.2))), ((V)(0.7)), ((V)(60D)), ((V)("#d4a548")), Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((ToNum(sg_2620) * 4D))), ((V)(50D)), ((V)((ZF_2554 + 0.6))), ((V)(1.2)), ((V)(1.2)), ((V)(2.2)), ((V)("#d4a548")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_12, V.Undef, ((V)((ToNum(sg_2620) * 4D))), ((V)(109D)), ((V)((ZF_2554 + 0.6))), ((V)(1.2)), ((V)(1.2)), ((V)(2.2)), ((V)("#d4a548")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
return o_2572;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2629, int _argc2622, V c_2628, V _a2625, V _a2626, V _a2627, V[] _rest2623) => {
V p_2630 = default;
double w_2631 = 0;
double h_2632 = 0;
V cl_2633 = default;
JsStrBuf f_2634 = null;
p_2630 = GetC(c_2628, "p", ref _ic[254]);
w_2631 = ((W_2549 / 2D) - 2D);
h_2632 = (H_2550 - 10D);
cl_2633 = Call(clipR_62, V.Undef, ((V)(w_2631)), ((V)(h_2632)), ((V)(0.6)));
f_2634 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[257], Fn((V _arrowThis2643, int _argc2635, V sg_2641, V i_2642, V _a2639, V _a2640, V[] _rest2636) => {
V cl2_2644 = default;
cl2_2644 = Call(clipR_62, V.Undef, ((V)(w_2631)), ((V)(h_2632)), ((V)(0.6)));
f_2634.S("<g transform=\"").V(Call(plane_44, V.Undef, p_2630, ((V)((ZF_2554 + 0.1))), ((V)((H_2550 - 4D))), ((V)((LtN(sg_2641, 0D) ? (((-W_2549) / 2D) + 1D) : 1D))))).S("\"><defs>").V(GetC(cl2_2644, "d", ref _ic[255])).S("</defs><g clip-path=\"url(#").V(GetC(cl2_2644, "id", ref _ic[256])).S(")\"><rect x=\"-40\" y=\"0\" width=\"").N((w_2631 + 80D)).S("\" height=\"").N(h_2632).S("\" fill=\"url(#p3glass)\" opacity=\"0.8\">").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)("-30 0;30 0;-30 0")), ((V)(9D)), ((V)(((-ToNum(i_2642)) * 3D))))).S("</rect><path d=\"M2 2V").N((h_2632 - 2D)).S("\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.45\"/></g></g>");
return default;
}, 2, "", true));
return NewObj(2).Put("defs", PATS_60).Put("front", ((V)(f_2634.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "awardSet", Fn((V _arrowThis2652, int _argc2645, V S_2651, V _a2648, V _a2649, V _a2650, V[] _rest2646) => {
V G_2653 = default;
V gm_2654 = default;
G_2653 = ((V)("#e8b830"));
gm_2654 = Fn((V _arrowThis2662, int _argc2655, V o_2661, V _a2658, V _a2659, V _a2660, V[] _rest2656) => {
return Call(mt_33, V.Undef, Object_assign(NewObj(1).Put("shine", ((V)(1D))).V, (o_2661 is var _t2663 && Truthy(_t2663) ? _t2663 : NewObj(0).V)));
}, 1, "", true);
return NewObj(5).Put("w", ((V)(56D))).Put("d", ((V)(36D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis2671, int _argc2664, V P_2670, V _a2667, V _a2668, V _a2669, V[] _rest2665) => {
V o_2672 = default;
o_2672 = Arr();
InvokeC(o_2672, "push", ref _ic[258], Call(cyl_13, V.Undef, ((V)(8D)), ((V)(0D)), ((V)(4D)), ((V)(15D)), ((V)(1.2)), ((V)("#c9ced3")), Call(mt_33, V.Undef, NewObj(3).Put("rz", ((V)(9D))).Put("n", ((V)(24D))).Put("shine", ((V)(1D))).V)));
InvokeC(o_2672, "push", ref _ic[259], Call(box_12, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((-2D))), ((V)(16D)), ((V)(6D)), ((V)(14D)), ((V)("#16161a")), Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((-14D))), ((V)(6D)), ((V)((-2D))), ((V)(12D)), ((V)(3D)), ((V)(10D)), ((V)("#22222a")), Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(slab_15, V.Undef, ((V)((-14D))), ((V)(1.4)), ((V)(5.3)), ((V)(9D)), ((V)(3.2)), ((V)(0.4)), G_2653, Call(gm_2654, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(o_2672, "push", ref _ic[260], Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(9D)), ((V)((-2D))), ((V)(2.8)), ((V)(1.4)), G_2653, Call(gm_2654, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(10.4)), ((V)((-2D))), ((V)(2.4)), ((V)(14D)), G_2653, Call(gm_2654, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.15))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.85))))).V)), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(24.4)), ((V)((-2D))), ((V)(2.1)), ((V)(6D)), G_2653, Call(gm_2654, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.9))))).V)), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(30.2)), ((V)((-2D))), ((V)(2.1)), G_2653, Call(gm_2654, V.Undef, NewObj(2).Put("k", ((V)(6D))).Put("n", ((V)(12D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[262], Fn((V _arrowThis2680, int _argc2673, V sg_2679, V _a2676, V _a2677, V _a2678, V[] _rest2674) => {
return InvokeC(o_2672, "push", ref _ic[261], Call(cyl_13, V.Undef, ((V)(((-14D) + (ToNum(sg_2679) * 2.6)))), ((V)(27D)), ((V)((-2D))), ((V)(0.75)), ((V)(9D)), G_2653, Call(gm_2654, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(ball_14, V.Undef, ((V)(((-14D) + (ToNum(sg_2679) * 2.6)))), ((V)(35.6)), ((V)((-2D))), ((V)(0.9)), G_2653, Call(gm_2654, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
}, 1, "", true));
InvokeSpread(o_2672, "push", new ArrBuilder().Add(Call(disc_18, V.Undef, ((V)((-14D))), ((V)(41D)), ((V)((-2.6))), ((V)(5.4)), ((V)(1.4)), G_2653, Call(gm_2654, V.Undef, NewObj(1).Put("n", ((V)(18D))).V))).Spread(Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis2688, int _argc2681, V i_2687, V _a2684, V _a2685, V _a2686, V[] _rest2682) => {
double a_2689 = 0;
a_2689 = ((((ToNum(i_2687) * 2D) * PI_30) / 5D) - (PI_30 / 2D));
return Call(disc_18, V.Undef, ((V)(((-14D) + (FdLibm.Cos(a_2689) * 3D)))), ((V)((41D + (FdLibm.Sin(a_2689) * 3D)))), ((V)((-1.15))), ((V)(1.1)), ((V)(0.2)), ((V)("#7a5414")), NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V);
return default;
}, 1, "", true))).Add(Call(disc_18, V.Undef, ((V)((-14D))), ((V)(41D)), ((V)((-1.1))), ((V)(1D)), ((V)(0.3)), ((V)("#fff1b0")), NewObj(2).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).V)).V);
InvokeC(o_2672, "push", ref _ic[263], Call(cyl_13, V.Undef, ((V)(10D)), ((V)(1.2)), ((V)(0D)), ((V)(6.2)), ((V)(15D)), GL_29, Call(cer_35, V.Undef, NewObj(3).Put("n", ((V)(8D))).Put("op", ((V)(0.34))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))), Arr(((V)(13D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(15D)), ((V)(0D)), ((V)(0.32))))).V)), Call(cyl_13, V.Undef, ((V)(10D)), ((V)(1.6)), ((V)(0D)), ((V)(5.4)), ((V)(9.4)), ((V)("#c27a2a")), NewObj(2).Put("n", ((V)(8D))).Put("op", ((V)(0.75))).V), Call(cyl_13, V.Undef, ((V)(10D)), ((V)(16.2)), ((V)(0D)), ((V)(1.9)), ((V)(3.6)), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("op", ((V)(0.45))).V)), Call(ball_14, V.Undef, ((V)(10D)), ((V)(19.6)), ((V)(0D)), ((V)(2.6)), ((V)("#e8f6ff")), Call(cer_35, V.Undef, NewObj(4).Put("n", ((V)(8D))).Put("k", ((V)(3D))).Put("sy", ((V)(1.25))).Put("op", ((V)(0.65))).V)));
InvokeC(Arr(Arr(((V)(2D)), ((V)(9D))), Arr(((V)(18D)), ((V)(8D)))), "forEach", ref _ic[265], Fn((V _arrowThis2701, int _argc2690, V _a2692, V _a2693, V _a2694, V _a2695, V[] _rest2691) => {
V x_2698 = default;
V z_2700 = default;
{ V _t2696 = ListOf(_a2692);
{ V _t2697 = GetIdx(_t2696, 0D);
x_2698 = _t2697; }
{ V _t2699 = GetIdx(_t2696, 1D);
z_2700 = _t2699; }
}
return InvokeC(o_2672, "push", ref _ic[264], Call(cyl_13, V.Undef, x_2698, ((V)(1.2)), z_2700, ((V)(3D)), ((V)(5.4)), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("op", ((V)(0.35))).V)), Call(cyl_13, V.Undef, x_2698, ((V)(1.6)), z_2700, ((V)(2.6)), ((V)(1.8)), ((V)("#c27a2a")), NewObj(2).Put("n", ((V)(8D))).Put("op", ((V)(0.8))).V), Call(box_12, V.Undef, Add(x_2698, ((V)(0.6))), ((V)(3.4)), ((V)((ToNum(z_2700) - 0.4))), ((V)(1.6)), ((V)(1.4)), ((V)(1.6)), ((V)("#eaf6ff")), Call(cer_35, V.Undef, NewObj(2).Put("op", ((V)(0.6))).Put("r", ((V)(0.3))).V)));
}, 1, "", true));
return o_2672;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2709, int _argc2702, V c_2708, V _a2705, V _a2706, V _a2707, V[] _rest2703) => {
V p_2710 = default;
V k_2711 = default;
JsStrBuf f_2712 = null;
p_2710 = GetC(c_2708, "p", ref _ic[266]);
k_2711 = GetC(c_2708, "k", ref _ic[267]);
f_2712 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(10D)), ((V)(6D)), ((V)(6.1))), Arr(((V)(10D)), ((V)(10D)), ((V)(6.1)))), "forEach", ref _ic[268], Fn((V _arrowThis2727, int _argc2713, V _a2715, V i_2719, V _a2717, V _a2718, V[] _rest2714) => {
V a_2728 = default;
V b_2729 = default;
V x_2722 = default;
V y_2724 = default;
V z_2726 = default;
{ V _t2720 = ListOf(_a2715);
{ V _t2721 = GetIdx(_t2720, 0D);
x_2722 = _t2721; }
{ V _t2723 = GetIdx(_t2720, 1D);
y_2724 = _t2723; }
{ V _t2725 = GetIdx(_t2720, 2D);
z_2726 = _t2725; }
}
a_2728 = Call(p_2710, V.Undef, ((V)((ToNum(x_2722) - 2D))), y_2724, z_2726);
b_2729 = Call(p_2710, V.Undef, ((V)((ToNum(x_2722) - 2D))), Add(y_2724, ((V)(7D))), z_2726);
f_2712.S("<path d=\"M").V(Call(P2_42, V.Undef, a_2728)).S("L").V(Call(P2_42, V.Undef, b_2729)).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_2711)))))).S("\" opacity=\"0.7\"/>");
return default;
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-14D))), ((V)(44D)), ((V)(0D))), Arr(((V)((-16D))), ((V)(28D)), ((V)(1D))), Arr(((V)(10D)), ((V)(21D)), ((V)(2D)))), "forEach", ref _ic[269], Fn((V _arrowThis2742, int _argc2730, V _a2732, V i_2736, V _a2734, V _a2735, V[] _rest2731) => {
V q_2743 = default;
V x_2739 = default;
V y_2741 = default;
{ V _t2737 = ListOf(_a2732);
{ V _t2738 = GetIdx(_t2737, 0D);
x_2739 = _t2738; }
{ V _t2740 = GetIdx(_t2737, 1D);
y_2741 = _t2740; }
}
q_2743 = Call(p_2710, V.Undef, x_2739, y_2741, ((V)(2D)));
f_2712.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_2743)).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(k_2711) * 0.7))))).S(")\"><path d=\"M0 -4L1 -1L4 0L1 1L0 4L-1 1L-4 0L-1 -1Z\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(2.2)), ((V)(((-ToNum(i_2736)) * 0.7))))).S("</path></g>");
return default;
}, 2, "", true));
return NewObj(1).Put("front", ((V)(f_2712.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "shearChair", Fn((V _arrowThis2751, int _argc2744, V S_2750, V _a2747, V _a2748, V _a2749, V[] _rest2745) => {
V WAL_2752 = default;
V SHE_2753 = default;
V nv_2754 = default;
V F0_2755 = default;
V F1_2756 = default;
V add_2757 = default;
V B0_2758 = default;
V B1_2759 = default;
V side_2760 = default;
WAL_2752 = ((V)("#5b3820"));
SHE_2753 = ((V)("#efe6d6"));
nv_2754 = Arr(((V)(0.958)), ((V)(0.29)));
F0_2755 = Arr(((V)((-22D))), ((V)(30D)));
F1_2756 = Arr(((V)((-36D))), ((V)(76D)));
add_2757 = FnTup((V _arrowThis2770, int _argc2761, V a_2767, V b_2768, V k_2769, V _a2766, V[] _rest2762) => {
return new Tup(Add(GetIdx(a_2767, 0D), ((V)((ToNum(GetIdx(b_2768, 0D)) * ToNum(k_2769))))), Add(GetIdx(a_2767, 1D), ((V)((ToNum(GetIdx(b_2768, 1D)) * ToNum(k_2769))))));
}, 3, "", true);
B0_2758 = Call(add_2757, V.Undef, F0_2755, nv_2754, ((V)((-9D))));
B1_2759 = Call(add_2757, V.Undef, F1_2756, nv_2754, ((V)((-9D))));
side_2760 = Fn((V _arrowThis2778, int _argc2771, V sg_2777, V _a2774, V _a2775, V _a2776, V[] _rest2772) => {
double x0_2779 = 0;
double x1_2780 = 0;
double a_2781 = 0;
double b_2782 = 0;
x0_2779 = (ToNum(sg_2777) * 34D);
x1_2780 = (ToNum(sg_2777) * 39D);
a_2781 = Min(x0_2779, x1_2780);
b_2782 = Max(x0_2779, x1_2780);
return Arr(Call(prism_19, V.Undef, ((V)(a_2781)), ((V)(b_2782)), Arr(Arr(((V)((-34D))), ((V)(0D))), Arr(((V)(36D)), ((V)(0D))), Arr(((V)(38D)), ((V)(4D))), Arr(((V)((-36D))), ((V)(4D)))), WAL_2752, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)(a_2781)), ((V)(b_2782)), Arr(Arr(((V)(22D)), ((V)(4D))), Arr(((V)(30D)), ((V)(4D))), Arr(((V)(27D)), ((V)(31D))), Arr(((V)(19D)), ((V)(31D)))), WAL_2752, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)(a_2781)), ((V)(b_2782)), Arr(Arr(((V)((-31D))), ((V)(4D))), Arr(((V)((-23D))), ((V)(4D))), Arr(((V)((-19D))), ((V)(31D))), Arr(((V)((-27D))), ((V)(31D)))), WAL_2752, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)((a_2781 - 0.5))), ((V)((b_2782 + 0.5))), Arr(Arr(((V)((-30D))), ((V)(31D))), Arr(((V)(34D)), ((V)(33D))), Arr(((V)(36D)), ((V)(37D))), Arr(((V)(34D)), ((V)(39D))), Arr(((V)((-31D))), ((V)(37D)))), Call(shade_21, V.Undef, WAL_2752, ((V)(1.08))), Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)(a_2781)), ((V)(b_2782)), Arr(Call(add_2757, V.Undef, B0_2758, nv_2754, ((V)((-3.4)))), Call(add_2757, V.Undef, B1_2759, nv_2754, ((V)((-3.4)))), Call(add_2757, V.Undef, B1_2759, nv_2754, ((V)(0.6))), Call(add_2757, V.Undef, B0_2758, nv_2754, ((V)(0.6)))), WAL_2752, Call(wd_34, V.Undef)));
return default;
}, 1, "", true);
return NewObj(7).Put("w", ((V)(84D))).Put("d", ((V)(92D))).Put("act", ((V)("sit"))).Put("seats", Arr(NewObj(3).Put("x", ((V)(0D))).Put("z", ((V)(4D))).Put("h", ((V)(34D))).V)).Put("build", Fn((V _arrowThis2790, int _argc2783, V P_2789, V _a2786, V _a2787, V _a2788, V[] _rest2784) => {
return Arr();
}, 1, "build", true)).Put("layers", Arr(NewObj(2).Put("back", ((V)(1D))).Put("build", Fn((V _arrowThis2798, int _argc2791, V P_2797, V _a2794, V _a2795, V _a2796, V[] _rest2792) => {
return Call(side_2760, V.Undef, ((V)((-1D))));
}, 1, "build", true)).V, NewObj(3).Put("back", ((V)(1D))).Put("build", Fn((V _arrowThis2806, int _argc2799, V P_2805, V _a2802, V _a2803, V _a2804, V[] _rest2800) => {
return Arr(Call(prism_19, V.Undef, ((V)((-34D))), ((V)(34D)), Arr(Arr(((V)((-28D))), ((V)(14D))), Arr(((V)(32D)), ((V)(18D))), Arr(((V)(32D)), ((V)(22D))), Arr(((V)((-28D))), ((V)(18D)))), WAL_2752, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)((-35D))), ((V)(35D)), Arr(Call(add_2757, V.Undef, B0_2758, nv_2754, ((V)((-3D)))), Call(add_2757, V.Undef, B1_2759, nv_2754, ((V)((-3D)))), B1_2759, B0_2758), WAL_2752, Call(wd_34, V.Undef)), Call(prism_19, V.Undef, ((V)((-33D))), ((V)(33D)), Arr(Arr(((V)((-26D))), ((V)(18D))), Arr(((V)(31D)), ((V)(22D))), Arr(((V)(33D)), ((V)(30D))), Arr(((V)(30D)), ((V)(33.5))), Arr(((V)((-26D))), ((V)(30D)))), SHE_2753, Call(fb_36, V.Undef)), Call(solid_11, V.Undef, Call(fb_36, V.Undef, NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(30.5)), ((V)(28D)))).Put("a", ((V)(4.2))).Put("b", ((V)(4.8))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)((-33D))), ((V)(0D)), ((V)(0.8))), Arr(((V)((-31D))), ((V)(0D)), ((V)(1D))), Arr(((V)(31D)), ((V)(0D)), ((V)(1D))), Arr(((V)(33D)), ((V)(0D)), ((V)(0.8))))).Put("col", Call(mix_22, V.Undef, SHE_2753, ((V)("#ffffff")), ((V)(0.15)))).V)), Call(prism_19, V.Undef, ((V)((-32D))), ((V)(32D)), Arr(F0_2755, F1_2756, B1_2759, B0_2758), SHE_2753, Call(fb_36, V.Undef)), Call(solid_11, V.Undef, Call(fb_36, V.Undef, NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((ToNum(GetIdx(F1_2756, 0D)) - 3D))), ((V)((ToNum(GetIdx(F1_2756, 1D)) - 3D))))).Put("a", ((V)(6D))).Put("b", ((V)(5D))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)((-32D))), ((V)(0D)), ((V)(0.8))), Arr(((V)((-30D))), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(1D))), Arr(((V)(32D)), ((V)(0D)), ((V)(0.8))))).Put("col", Call(mix_22, V.Undef, SHE_2753, ((V)("#ffffff")), ((V)(0.12)))).V)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis2815, int _argc2807, V p_2813, V s_2814, V _a2811, V _a2812, V[] _rest2808) => {
return Call(tex_59, V.Undef, s_2814, Arr(Arr(((V)("p3she")), ((V)(1D))), Arr(((V)("p3vel")), ((V)(0.3)))));
}, 2, "wrap", true)).V, NewObj(1).Put("build", Fn((V _arrowThis2823, int _argc2816, V P_2822, V _a2819, V _a2820, V _a2821, V[] _rest2817) => {
return Call(side_2760, V.Undef, ((V)(1D)));
}, 1, "build", true)).V)).Put("fx", Fn((V _arrowThis2830, int _argc2824, V _a2826, V _a2827, V _a2828, V _a2829, V[] _rest2825) => {
return NewObj(1).Put("defs", PATS_60).V;
}, 0, "fx", true)).V;
return default;
}, 1, "", true));
apple_75 = FnTup((V _arrowThis2842, int _argc2831, V x_2837, V y_2838, V z_2839, V col_2840, V[] _rest2832) => {
V s_2841 = default;
s_2841 = (_argc2831 > 4 ? _rest2832[0] : V.Undef);
s_2841 = (s_2841 is var _t2843 && Truthy(_t2843) ? _t2843 : ((V)(1D)));
return new Tup(Call(ball_14, V.Undef, x_2837, y_2838, z_2839, ((V)((5.2 * ToNum(s_2841)))), col_2840, NewObj(3).Put("sy", ((V)(0.9))).Put("k", ((V)(6D))).Put("n", ((V)(14D))).V), Call(cyl_13, V.Undef, x_2837, Add(y_2838, ((V)((9D * ToNum(s_2841))))), z_2839, ((V)(0.5)), ((V)((2.6 * ToNum(s_2841)))), ((V)("#5a3a20")), NewObj(1).Put("n", ((V)(4D))).V), Call(ball_14, V.Undef, Add(x_2837, ((V)((1.8 * ToNum(s_2841))))), Add(y_2838, ((V)((10.4 * ToNum(s_2841))))), z_2839, ((V)((1.8 * ToNum(s_2841)))), ((V)("#5fa84a")), NewObj(4).Put("sx", ((V)(1.5))).Put("sy", ((V)(0.35))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
return default;
}, 5, "", true);
orange_76 = FnTup((V _arrowThis2854, int _argc2844, V x_2850, V y_2851, V z_2852, V s_2853, V[] _rest2845) => {
s_2853 = (s_2853 is var _t2855 && Truthy(_t2855) ? _t2855 : ((V)(1D)));
return new Tup(Call(ball_14, V.Undef, x_2850, y_2851, z_2852, ((V)((5.4 * ToNum(s_2853)))), ((V)("#f2932c")), NewObj(2).Put("k", ((V)(6D))).Put("n", ((V)(14D))).V), Call(ball_14, V.Undef, x_2850, Add(y_2851, ((V)((10.4 * ToNum(s_2853))))), z_2852, ((V)((0.9 * ToNum(s_2853)))), ((V)("#6a8a3a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
return default;
}, 4, "", true);
straw_77 = FnTup((V _arrowThis2866, int _argc2856, V x_2862, V y_2863, V z_2864, V s_2865, V[] _rest2857) => {
s_2865 = (s_2865 is var _t2867 && Truthy(_t2867) ? _t2867 : ((V)(1D)));
return new Tup(Call(ball_14, V.Undef, x_2862, y_2863, z_2864, ((V)((2.4 * ToNum(s_2865)))), ((V)("#d9283b")), NewObj(3).Put("sy", ((V)(1.2))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V), Call(ball_14, V.Undef, x_2862, Add(y_2863, ((V)((5.2 * ToNum(s_2865))))), z_2864, ((V)((1.9 * ToNum(s_2865)))), ((V)("#4f9a3a")), NewObj(4).Put("sy", ((V)(0.35))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V));
return default;
}, 4, "", true);
grapes_78 = Fn((V _arrowThis2878, int _argc2868, V x_2874, V y_2875, V z_2876, V col_2877, V[] _rest2869) => {
V o_2879 = default;
o_2879 = Arr();
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(2.6)), ((V)(0D)), ((V)(1D))), Arr(((V)((-2.6))), ((V)(0D)), ((V)(1D))), Arr(((V)(1.3)), ((V)(2.3)), ((V)(0D))), Arr(((V)((-1.3))), ((V)(2.3)), ((V)(0D))), Arr(((V)(0D)), ((V)(4.4)), ((V)(1D))), Arr(((V)(1.4)), ((V)((-2.2))), ((V)(1D))), Arr(((V)((-1.4))), ((V)((-2.2))), ((V)(0D)))), "forEach", ref _ic[271], Fn((V _arrowThis2893, int _argc2880, V _a2882, V _a2883, V _a2884, V _a2885, V[] _rest2881) => {
V dx_2888 = default;
V dy_2890 = default;
V dz_2892 = default;
{ V _t2886 = ListOf(_a2882);
{ V _t2887 = GetIdx(_t2886, 0D);
dx_2888 = _t2887; }
{ V _t2889 = GetIdx(_t2886, 1D);
dy_2890 = _t2889; }
{ V _t2891 = GetIdx(_t2886, 2D);
dz_2892 = _t2891; }
}
return InvokeC(o_2879, "push", ref _ic[270], Call(ball_14, V.Undef, Add(x_2874, dx_2888), ((V)((ToNum(Add(y_2875, ((V)(6D)))) - ToNum(dy_2890)))), Add(z_2876, ((V)((ToNum(dz_2892) * 1.8)))), ((V)(1.9)), col_2877, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V));
}, 1, "", true));
InvokeC(o_2879, "push", ref _ic[272], Call(cyl_13, V.Undef, x_2874, Add(y_2875, ((V)(12.4))), z_2876, ((V)(0.4)), ((V)(2.4)), ((V)("#6b4a20")), NewObj(1).Put("n", ((V)(4D))).V));
return o_2879;
return default;
}, 4, "", true);
kiwi_79 = FnTup((V _arrowThis2903, int _argc2894, V x_2900, V y_2901, V z_2902, V _a2899, V[] _rest2895) => {
return new Tup(Call(cyl_13, V.Undef, x_2900, y_2901, z_2902, ((V)(3.8)), ((V)(1.6)), ((V)("#8a6a3a")), NewObj(1).Put("n", ((V)(14D))).V), Call(cyl_13, V.Undef, x_2900, Add(y_2901, ((V)(1.6))), z_2902, ((V)(3.4)), ((V)(0.3)), ((V)("#8fc23a")), NewObj(1).Put("n", ((V)(14D))).V), Call(cyl_13, V.Undef, x_2900, Add(y_2901, ((V)(1.9))), z_2902, ((V)(1.2)), ((V)(0.2)), ((V)("#f4f2d6")), NewObj(2).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).V));
}, 3, "", true);
can_80 = FnTup((V _arrowThis2914, int _argc2904, V x_2910, V y_2911, V z_2912, V col_2913, V[] _rest2905) => {
return new Tup(Call(cyl_13, V.Undef, x_2910, y_2911, z_2912, ((V)(2.3)), ((V)(7.6)), col_2913, Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, x_2910, Add(y_2911, ((V)(7.6))), z_2912, ((V)(2D)), ((V)(0.6)), ((V)("#d5dde2")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
}, 4, "", true);
cakeSlice_81 = Fn((V _arrowThis2926, int _argc2915, V x_2921, V y_2922, V z_2923, V c1_2924, V[] _rest2916) => {
V c2_2925 = default;
c2_2925 = (_argc2915 > 4 ? _rest2916[0] : V.Undef);
return new ArrBuilder().Add(Call(prism_19, V.Undef, ((V)((ToNum(x_2921) - 3D))), Add(x_2921, ((V)(3D))), Arr(Arr(((V)((ToNum(z_2923) - 4D))), y_2922), Arr(Add(z_2923, ((V)(4D))), y_2922), Arr(Add(z_2923, ((V)(4D))), Add(y_2922, ((V)(3.4)))), Arr(((V)((ToNum(z_2923) - 4D))), Add(y_2922, ((V)(3.4))))), c1_2924, Call(pt_37, V.Undef))).Add(Call(prism_19, V.Undef, ((V)((ToNum(x_2921) - 3D))), Add(x_2921, ((V)(3D))), Arr(Arr(((V)((ToNum(z_2923) - 4D))), Add(y_2922, ((V)(3.4)))), Arr(Add(z_2923, ((V)(4D))), Add(y_2922, ((V)(3.4)))), Arr(Add(z_2923, ((V)(4D))), Add(y_2922, ((V)(4.4)))), Arr(((V)((ToNum(z_2923) - 4D))), Add(y_2922, ((V)(4.4))))), ((V)("#fff6ea")), Call(pt_37, V.Undef))).Add(Call(prism_19, V.Undef, ((V)((ToNum(x_2921) - 3D))), Add(x_2921, ((V)(3D))), Arr(Arr(((V)((ToNum(z_2923) - 4D))), Add(y_2922, ((V)(4.4)))), Arr(Add(z_2923, ((V)(4D))), Add(y_2922, ((V)(4.4)))), Arr(Add(z_2923, ((V)(4D))), Add(y_2922, ((V)(7.4)))), Arr(((V)((ToNum(z_2923) - 4D))), Add(y_2922, ((V)(7.4))))), c1_2924, Call(pt_37, V.Undef))).Add(Call(prism_19, V.Undef, ((V)((ToNum(x_2921) - 3.2))), Add(x_2921, ((V)(3.2))), Arr(Arr(((V)((ToNum(z_2923) - 4.2))), Add(y_2922, ((V)(7.4)))), Arr(Add(z_2923, ((V)(4.2))), Add(y_2922, ((V)(7.4)))), Arr(Add(z_2923, ((V)(4D))), Add(y_2922, ((V)(8.6)))), Arr(((V)((ToNum(z_2923) - 4D))), Add(y_2922, ((V)(8.6))))), c2_2925, Call(pt_37, V.Undef))).Spread(Call(straw_77, V.Undef, x_2921, Add(y_2922, ((V)(8.6))), z_2923, ((V)(0.55)))).V;
}, 5, "", true);
Set(RD_8, "FOOD3", NewObj(7).Put("apple", apple_75).Put("orange", orange_76).Put("straw", straw_77).Put("grapes", grapes_78).Put("kiwi", kiwi_79).Put("can", can_80).Put("cakeSlice", cakeSlice_81).V);
Set(N_24, "smartConsole", Fn((V _arrowThis2934, int _argc2927, V S_2933, V _a2930, V _a2931, V _a2932, V[] _rest2928) => {
double W_2935 = 0;
double D2_2936 = 0;
double TH_2937 = 0;
V BODY_2938 = default;
V TOPC_2939 = default;
V FRZ_2940 = default;
W_2935 = 132D;
D2_2936 = 62D;
TH_2937 = 40D;
BODY_2938 = ((V)("#2b2d33"));
TOPC_2939 = ((V)("#1d2027"));
FRZ_2940 = ((V)("#e8f6ff"));
return NewObj(6).Put("w", ((V)((W_2935 + 6D)))).Put("d", ((V)((D2_2936 + 6D)))).Put("topH", ((V)((TH_2937 + 1D)))).Put("topW", ((V)(50D))).Put("build", Fn((V _arrowThis2948, int _argc2941, V P_2947, V _a2944, V _a2945, V _a2946, V[] _rest2942) => {
V o_2949 = default;
double z0_2950 = 0;
double z1_2951 = 0;
V cc_2952 = default;
o_2949 = Arr();
z0_2950 = ((-D2_2936) / 2D);
z1_2951 = (D2_2936 / 2D);
InvokeC(o_2949, "push", ref _ic[273], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_2935 - 10D))), ((V)(4D)), ((V)((D2_2936 - 8D))), ((V)("#141519")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)((((-D2_2936) / 2D) + 2D))), ((V)(W_2935)), ((V)(33D)), ((V)(4D)), BODY_2938, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[275], Fn((V _arrowThis2960, int _argc2953, V sg_2959, V _a2956, V _a2957, V _a2958, V[] _rest2954) => {
return InvokeC(o_2949, "push", ref _ic[274], Call(box_12, V.Undef, ((V)((ToNum(sg_2959) * ((W_2935 / 2D) - 2D)))), ((V)(4D)), ((V)(0D)), ((V)(4D)), ((V)(33D)), ((V)(D2_2936)), BODY_2938, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
}, 1, "", true));
Invoke(o_2949, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)((W_2935 - 4D))), ((V)(2D)), ((V)((D2_2936 - 2D))), BODY_2938, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((-39D))), ((V)(20.6)), ((V)(0D)), ((V)(46D)), ((V)(1D)), ((V)((D2_2936 - 4D))), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("op", ((V)(0.4))).Put("r", ((V)(0.4))).V)), Call(box_12, V.Undef, ((V)(39D)), ((V)(20.6)), ((V)(0D)), ((V)(46D)), ((V)(1D)), ((V)((D2_2936 - 4D))), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("op", ((V)(0.4))).Put("r", ((V)(0.4))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((((-D2_2936) / 2D) + 4.2))), ((V)((W_2935 - 8D))), ((V)(30D)), ((V)(0.4)), FRZ_2940, Call(em_25, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("op", ((V)(0.9))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(30D)), ((V)(21D)), ((V)((D2_2936 - 2D))), BODY_2938, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((-8.6))), ((V)(25D)), ((V)(0D)), ((V)(0.8)), ((V)(12D)), ((V)(38D)), FRZ_2940, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_12, V.Undef, ((V)(8.6)), ((V)(25D)), ((V)(0D)), ((V)(0.8)), ((V)(12D)), ((V)(38D)), FRZ_2940, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
cc_2952 = Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#4f9a4a")), ((V)("#f2c14a")), ((V)("#2c2d31")), ((V)("#ff9d4a")));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[278], Fn((V _arrowThis2969, int _argc2961, V sg_2967, V i_2968, V _a2965, V _a2966, V[] _rest2962) => {
double cx_2970 = 0;
cx_2970 = (ToNum(sg_2967) * 39D);
Call(rep_38, V.Undef, ((V)(4D)), Fn((V _arrowThis2978, int _argc2971, V j_2977, V _a2974, V _a2975, V _a2976, V[] _rest2972) => {
return InvokeSpread(o_2949, "push", new ArrBuilder().Spread(Call(can_80, V.Undef, ((V)(((cx_2970 - 16D) + (ToNum(j_2977) * 5.6)))), ((V)(6D)), ((V)(((-10D) + ((ToNum(j_2977) % 2D) * 4D)))), GetIdx(cc_2952, (ToNum(Add(j_2977, ((V)((ToNum(i_2968) * 2D))))) % 6D)))).V);
}, 1, "", true));
InvokeC(o_2949, "push", ref _ic[276], Call(box_12, V.Undef, ((V)((cx_2970 + 13D))), ((V)(6D)), ((V)((-4D))), ((V)(10D)), ((V)(8D)), ((V)(6D)), ((V)((LtN(sg_2967, 0D) ? "#d9363b" : "#f2c94c"))), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)((cx_2970 + 13D))), ((V)(14D)), ((V)((-4D))), ((V)(8D)), ((V)(4D)), ((V)(5D)), ((V)("#ffffff")), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
if (Truthy(i_2968)) {
InvokeSpread(o_2949, "push", new ArrBuilder().Spread(Call(cakeSlice_81, V.Undef, ((V)((cx_2970 - 10D))), ((V)(21.6)), ((V)((-2D))), ((V)("#efc88a")), ((V)("#f6c6d2")))).Spread(Call(cakeSlice_81, V.Undef, ((V)((cx_2970 + 2D))), ((V)(21.6)), ((V)((-4D))), ((V)("#6b3a22")), ((V)("#3a2010")))).Spread(Call(grapes_78, V.Undef, ((V)((cx_2970 + 14D))), ((V)(21.6)), ((V)((-2D))), ((V)("#6b3a8a")))).V);
} else {
InvokeSpread(o_2949, "push", new ArrBuilder().Spread(Call(apple_75, V.Undef, ((V)((cx_2970 - 12D))), ((V)(21.6)), ((V)((-4D))), ((V)("#d9363b")), ((V)(0.9)))).Spread(Call(orange_76, V.Undef, ((V)((cx_2970 - 1D))), ((V)(21.6)), ((V)((-6D))), ((V)(0.9)))).Spread(Call(apple_75, V.Undef, ((V)((cx_2970 + 9D))), ((V)(21.6)), ((V)((-2D))), ((V)("#9fcf4a")), ((V)(0.85)))).Spread(Call(straw_77, V.Undef, ((V)((cx_2970 + 15D))), ((V)(21.6)), ((V)(2D)), ((V)(0.9)))).Spread(Call(straw_77, V.Undef, ((V)((cx_2970 + 3D))), ((V)(21.6)), ((V)(4D)), ((V)(0.8)))).V);
}
InvokeC(o_2949, "push", ref _ic[277], Call(slab_15, V.Undef, ((V)(cx_2970)), ((V)(5D)), ((V)((z1_2951 - 0.6))), ((V)(46D)), ((V)(31D)), ((V)(1D)), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("r", ((V)(1.2))).Put("op", ((V)(0.18))).V)), Call(box_12, V.Undef, ((V)(cx_2970)), ((V)(30D)), ((V)((z1_2951 + 0.3))), ((V)(30D)), ((V)(1.6)), ((V)(1.8)), CH_27, Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V)));
return default;
}, 2, "", true));
InvokeC(o_2949, "push", ref _ic[279], Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((z1_2951 - 0.6))), ((V)(26D)), ((V)(29D)), ((V)(1.2)), ((V)("#16181d")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slab_15, V.Undef, ((V)(0D)), ((V)(24D)), ((V)((z1_2951 + 0.2))), ((V)(16D)), ((V)(7D)), ((V)(0.4)), ((V)("#0e1a24")), NewObj(1).Put("r", ((V)(0.8))).V), Call(slab_15, V.Undef, ((V)(0D)), ((V)(25D)), ((V)((z1_2951 + 0.55))), ((V)(13D)), ((V)(5D)), ((V)(0.2)), ((V)("#6ac8ff")), Call(em_25, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("op", ((V)(0.85))).V)));
InvokeC(o_2949, "push", ref _ic[280], Call(box_12, V.Undef, ((V)((-37D))), ((V)(37D)), ((V)(0D)), ((V)(58D)), ((V)(3D)), ((V)(D2_2936)), TOPC_2939, Call(cer_35, V.Undef, NewObj(2).Put("r", ((V)(1.5))).Put("op", ((V)(0.95))).V)), Call(box_12, V.Undef, ((V)(37D)), ((V)(37D)), ((V)(0D)), ((V)(58D)), ((V)(3D)), ((V)(D2_2936)), TOPC_2939, Call(cer_35, V.Undef, NewObj(2).Put("r", ((V)(1.5))).Put("op", ((V)(0.95))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(37D)), ((V)((((-D2_2936) / 2D) + 6D))), ((V)(16D)), ((V)(3D)), ((V)(12D)), TOPC_2939, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(37D)), ((V)(((D2_2936 / 2D) - 6D))), ((V)(16D)), ((V)(3D)), ((V)(12D)), TOPC_2939, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeSpread(o_2949, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(16D)), ((V)(1D)), ((V)(38D)), FRZ_2940, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))).Spread(Call(apple_75, V.Undef, ((V)((-4D))), ((V)(27D)), ((V)((-9D))), ((V)("#c42a30")), ((V)(0.7)))).Spread(Call(orange_76, V.Undef, ((V)(4D)), ((V)(27D)), ((V)((-8D))), ((V)(0.68)))).Spread(Call(grapes_78, V.Undef, ((V)((-3D))), ((V)(27D)), ((V)(4D)), ((V)("#7fb84a")))).Spread(Call(kiwi_79, V.Undef, ((V)(5D)), ((V)(27D)), ((V)(6D)))).Spread(Call(straw_77, V.Undef, ((V)((-5D))), ((V)(27D)), ((V)(12D)), ((V)(0.7)))).Spread(Call(straw_77, V.Undef, ((V)(4D)), ((V)(27D)), ((V)(13D)), ((V)(0.65)))).V);
InvokeC(o_2949, "push", ref _ic[281], Call(box_12, V.Undef, ((V)(0D)), ((V)(39.6)), ((V)(0D)), ((V)(16.4)), ((V)(0.6)), ((V)(38.4)), GL_29, Call(cer_35, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("op", ((V)(0.2))).V)));
InvokeC(o_2949, "push", ref _ic[282], Call(box_12, V.Undef, ((V)((-46D))), ((V)(40D)), ((V)(4D)), ((V)(8D)), ((V)(0.6)), ((V)(15D)), ((V)("#14151a")), NewObj(1).Put("r", ((V)(1.2))).V), Call(slab_15, V.Undef, ((V)((-46D))), ((V)(40.1)), ((V)(4D)), ((V)(6.6)), ((V)(0.3)), ((V)(13D)), ((V)("#3a6ac8")), Call(em_25, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.5))).V)));
return o_2949;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis2986, int _argc2979, V c_2985, V _a2982, V _a2983, V _a2984, V[] _rest2980) => {
V p_2987 = default;
JsStrBuf f_2988 = null;
V q_2989 = default;
p_2987 = GetC(c_2985, "p", ref _ic[283]);
f_2988 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-46D))), ((V)((-14D)))), Arr(((V)((-26D))), ((V)(8D))), Arr(((V)(26D)), ((V)(8D))), Arr(((V)(46D)), ((V)((-12D))))), "forEach", ref _ic[284], Fn((V _arrowThis3002, int _argc2990, V _a2992, V i_2996, V _a2994, V _a2995, V[] _rest2991) => {
V x_2999 = default;
V z_3001 = default;
{ V _t2997 = ListOf(_a2992);
{ V _t2998 = GetIdx(_t2997, 0D);
x_2999 = _t2998; }
{ V _t3000 = GetIdx(_t2997, 1D);
z_3001 = _t3000; }
}
return ((V)(f_2988.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_2987, ((V)(40.2)), x_2999, z_3001)).S("\"><circle r=\"5.2\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.6\" opacity=\"0.8\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), ((V)(2.4)), ((V)(((-ToNum(i_2996)) * 0.6))))).S("</circle><circle r=\"3\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.4\" opacity=\"0.6\"/></g>").Str));
}, 2, "", true));
f_2988.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_2987, ((V)(40.2)), ((V)((-60D))), ((V)((-26D))))).S("\">").V(InvokeC(Call(rep_38, V.Undef, ((V)(10D)), Fn((V _arrowThis3010, int _argc3003, V i_3009, V _a3006, V _a3007, V _a3008, V[] _rest3004) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N((ToNum(i_3009) * 4D)).S("\" y=\"0\" width=\"2.6\" height=\"1.2\" rx=\"0.6\" fill=\"#6ac8ff\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.25;1;0.25")), ((V)(1.6)), ((V)(((-ToNum(i_3009)) * 0.16))))).S("</rect>").End()));
}, 1, "", true)), "join", ref _ic[285], ((V)("")))).S("</g>");
q_2989 = Call(p_2987, V.Undef, ((V)(0D)), ((V)(25.6)), ((V)(((D2_2936 / 2D) + 0.7))));
f_2988.S("<g transform=\"").V(Call(plane_44, V.Undef, p_2987, ((V)(((D2_2936 / 2D) + 0.7))), ((V)(30.6)), ((V)((-6.5))))).S("\"><text x=\"6.5\" y=\"3.6\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3\" fill=\"#e8fdff\">4\u00b0C</text></g>");
InvokeC(Arr(((V)((-39D))), ((V)(39D))), "forEach", ref _ic[287], Fn((V _arrowThis3019, int _argc3011, V x_3017, V i_3018, V _a3015, V _a3016, V[] _rest3012) => {
return ((V)(f_2988.S("<g transform=\"").V(Call(plane_44, V.Undef, p_2987, ((V)(((D2_2936 / 2D) + 0.2))), ((V)(36D)), ((V)((ToNum(x_3017) - 23D))))).S("\"><rect width=\"46\" height=\"31\" rx=\"1.2\" fill=\"url(#p3glass)\" opacity=\"0.7\"/>").V(InvokeC(Call(rep_38, V.Undef, ((V)(8D)), Fn((V _arrowThis3027, int _argc3020, V j_3026, V _a3023, V _a3024, V _a3025, V[] _rest3021) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N((4D + ((ToNum(j_3026) * 13D) % 40D))).S("\" cy=\"").N((5D + ((ToNum(j_3026) * 7D) % 22D))).S("\" r=\"0.5\" fill=\"#ffffff\" opacity=\"0.6\"/>").End()));
}, 1, "", true)), "join", ref _ic[286], ((V)("")))).S("</g>").Str));
}, 2, "", true));
Call(rep_38, V.Undef, ((V)(4D)), Fn((V _arrowThis3035, int _argc3028, V i_3034, V _a3031, V _a3032, V _a3033, V[] _rest3029) => {
Tup a_3036 = default;
a_3036 = CallT(p_2987, V.Undef, ((V)(((-6D) + (ToNum(i_3034) * 4D)))), ((V)(40D)), ((V)(((-10D) + ((ToNum(i_3034) % 2D) * 20D)))));
f_2988.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, a_3036.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, a_3036.Get(1))).S("\" rx=\"3\" ry=\"1.6\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_51, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, a_3036.Get(1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(a_3036.Get(1)) - 12D))))).End())), ((V)(3D)), ((V)(((-ToNum(i_3034)) * 0.8))))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;0.4;0")), ((V)(3D)), ((V)(((-ToNum(i_3034)) * 0.8))))).V(Call(an_51, V.Undef, ((V)("rx")), ((V)("2;6")), ((V)(3D)), ((V)(((-ToNum(i_3034)) * 0.8))))).S("</ellipse>");
return default;
}, 1, "", true));
return NewObj(2).Put("defs", PATS_60).Put("front", ((V)(f_2988.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "robButler", Fn((V _arrowThis3044, int _argc3037, V S_3043, V _a3040, V _a3041, V _a3042, V[] _rest3038) => {
V WHT_3045 = default;
V CY_3046 = default;
V CHR_3047 = default;
WHT_3045 = ((V)("#eef0f3"));
CY_3046 = ((V)("#4fe0ff"));
CHR_3047 = ((V)("#cfd6dc"));
return NewObj(5).Put("w", ((V)(64D))).Put("d", ((V)(64D))).Put("roam", ((V)(1D))).Put("build", Fn((V _arrowThis3055, int _argc3048, V P_3054, V _a3051, V _a3052, V _a3053, V[] _rest3049) => {
V o_3056 = default;
o_3056 = Arr();
Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis3064, int _argc3057, V i_3063, V _a3060, V _a3061, V _a3062, V[] _rest3058) => {
double a_3065 = 0;
double x_3066 = 0;
double z_3067 = 0;
a_3065 = ((((ToNum(i_3063) * 2D) * PI_30) / 3D) + (PI_30 / 2D));
x_3066 = (FdLibm.Cos(a_3065) * 14D);
z_3067 = (FdLibm.Sin(a_3065) * 14D);
InvokeC(o_3056, "push", ref _ic[288], Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(z_3067)), ((V)(4D)))).Put("a", ((V)(4D))).Put("b", ((V)(4D))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)((x_3066 - 1.6))), ((V)(0D))), Arr(((V)((x_3066 + 1.6))), ((V)(0D))))).Put("col", ((V)("#2c2d31"))).Put("mat", ((V)("metal"))).V));
return default;
}, 1, "", true));
InvokeC(o_3056, "push", ref _ic[289], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(20.5)), ((V)(3D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(20D)), ((V)(8D)), WHT_3045, Call(cer_35, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.98))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.9))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(18D)), ((V)(0.9)), CY_3046, Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(slab_15, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(19.4)), ((V)(12D)), ((V)(3D)), ((V)(0.6)), ((V)("#14151a")), NewObj(1).Put("r", ((V)(1.4))).V));
Invoke(o_3056, "push", Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14.9)), ((V)(0D)), ((V)(7D)), ((V)(15D)), CHR_3047, Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(29.9)), ((V)(0D)), ((V)(7.6)), ((V)(1.4)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(31.3)), ((V)(0D)), ((V)(5.6)), ((V)(12D)), CHR_3047, Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(43.3)), ((V)(0D)), ((V)(6.2)), ((V)(1.2)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(44.5)), ((V)(0D)), ((V)(4.3)), ((V)(9D)), CHR_3047, Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).V)));
InvokeSpread(o_3056, "push", new ArrBuilder().Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(13D)), WHT_3045, Call(cer_35, V.Undef, NewObj(4).Put("sy", ((V)(0.8))).Put("sz", ((V)(0.85))).Put("k", ((V)(7D))).Put("n", ((V)(18D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(72D)), ((V)(0D)), ((V)(3D)), ((V)(3D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(12D))).V))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(74.6)), ((V)(1D)), ((V)(20D)), ((V)(13D)), ((V)(10D)), ((V)("#1a1c22")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(4D))).V))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(74.2)), ((V)(1D)), ((V)(21D)), ((V)(1D)), ((V)(10.6)), WHT_3045, Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(4D))).V))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[290], Fn((V _arrowThis3075, int _argc3068, V sg_3074, V _a3071, V _a3072, V _a3073, V[] _rest3069) => {
return Call(ball_14, V.Undef, ((V)((ToNum(sg_3074) * 10.8))), ((V)(78D)), ((V)(1D)), ((V)(2.4)), CHR_3047, Call(mt_33, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("shine", ((V)(1D))).V));
}, 1, "", true))).V);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[291], Fn((V _arrowThis3083, int _argc3076, V sg_3082, V _a3079, V _a3080, V _a3081, V[] _rest3077) => {
double x_3084 = 0;
x_3084 = (ToNum(sg_3082) * 13.6);
Invoke(o_3056, "push", Call(ball_14, V.Undef, ((V)(x_3084)), ((V)(62D)), ((V)(0D)), ((V)(3.4)), CHR_3047, Call(mt_33, V.Undef, NewObj(2).Put("k", ((V)(5D))).Put("shine", ((V)(1D))).V)), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(x_3084)), ((V)(64.4)))).Put("a", ((V)(1.9))).Put("b", ((V)(1.9))).Put("n", ((V)(10D))).Put("rings", Arr(Arr(((V)(1D)), ((V)(0D))), Arr(((V)(12D)), ((V)(0D))))).Put("col", WHT_3045).Put("mat", ((V)("cer"))).V), Call(ball_14, V.Undef, ((V)(x_3084)), ((V)(62.2)), ((V)(12.6)), ((V)(2.4)), CHR_3047, Call(mt_33, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("shine", ((V)(1D))).V)), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(x_3084)), ((V)(64.6)))).Put("a", ((V)(1.6))).Put("b", ((V)(1.6))).Put("n", ((V)(10D))).Put("rings", Arr(Arr(((V)(14D)), ((V)(0D))), Arr(((V)(21D)), ((V)(0D))))).Put("col", ((V)("#2c2d31"))).Put("mat", ((V)("metal"))).V), Call(box_12, V.Undef, ((V)((x_3084 - (ToNum(sg_3082) * 1D)))), ((V)(63D)), ((V)(22.2)), ((V)(3D)), ((V)(2.6)), ((V)(3D)), CHR_3047, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
return default;
}, 1, "", true));
InvokeC(o_3056, "push", ref _ic[292], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(65.6)), ((V)(22D)), ((V)(15D)), ((V)(1.4)), CHR_3047, Call(mt_33, V.Undef, NewObj(3).Put("rz", ((V)(10D))).Put("n", ((V)(24D))).Put("shine", ((V)(1D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(67D)), ((V)(22D)), ((V)(15D)), ((V)(10D)), ((V)(0.8)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_30))), ((V)("#9aa3a8")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)));
InvokeSpread(o_3056, "push", new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(67D)), ((V)(22D)), ((V)(3.6)), ((V)(9D)), ((V)("#ffffff")), Call(pt_37, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V))).Spread(Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis3092, int _argc3085, V i_3091, V _a3088, V _a3089, V _a3090, V[] _rest3086) => {
return Call(ball_14, V.Undef, ((V)(((-6D) + (((ToNum(i_3091) % 3D) - 1D) * 2D)))), ((V)((75.6 + (GtN(i_3091, 2D) ? 1.4 : 0D)))), ((V)((22D + ((ToNum(i_3091) % 2D) * 1.6)))), ((V)(1.4)), ((V)("#fff6dc")), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(7D))).Put("shine", ((V)(0D))).V);
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(6D)), ((V)(67D)), ((V)(20D)), ((V)(2.6)), ((V)(9D)), ((V)("#d9363b")), Call(pt_37, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V))).Add(Call(cyl_13, V.Undef, ((V)(6D)), ((V)(76D)), ((V)(20D)), ((V)(2.8)), ((V)(0.8)), ((V)("#ffffff")), NewObj(1).Put("n", ((V)(12D))).V)).Add(Call(cyl_13, V.Undef, ((V)(6.8)), ((V)(76.8)), ((V)(20D)), ((V)(0.4)), ((V)(5D)), ((V)("#ffffff")), NewObj(1).Put("n", ((V)(4D))).V)).Add(Call(box_12, V.Undef, ((V)(4D)), ((V)(67D)), ((V)(27D)), ((V)(8D)), ((V)(0.6)), ((V)(5D)), ((V)("#ffffff")), NewObj(1).Put("r", ((V)(0.5))).V)).V);
return o_3056;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3100, int _argc3093, V c_3099, V _a3096, V _a3097, V _a3098, V[] _rest3094) => {
V p_3101 = default;
JsStrBuf f_3102 = null;
V q_3103 = default;
p_3101 = GetC(c_3099, "p", ref _ic[293]);
f_3102 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_3101, ((V)(6.15)), ((V)(85.8)), ((V)((-8D))))).S("\">").V(InvokeC(InvokeC(Arr(((V)(4.6)), ((V)(11.4))), "map", ref _ic[294], Fn((V _arrowThis3111, int _argc3104, V x_3110, V _a3107, V _a3108, V _a3109, V[] _rest3105) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_3110).S("\" cy=\"4.6\" rx=\"1.6\" ry=\"2\" fill=\"#4fe0ff\">").V(Call(an_51, V.Undef, ((V)("ry")), ((V)("2;2;0.2;2;2")), ((V)(4D)), ((V)(0D)), ((V)("0;0.9;0.93;0.96;1")))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _ic[295], ((V)("")))).S("<path d=\"M5.4 8.2Q8 9.8 10.6 8.2\" fill=\"none\" stroke=\"#4fe0ff\" stroke-width=\"0.6\" stroke-linecap=\"round\"/></g>").End());
q_3103 = Call(p_3101, V.Undef, ((V)(0D)), ((V)(14.4)), ((V)(0D)));
f_3102.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_3101, ((V)(14.5)))).S("\"><ellipse rx=\"18\" ry=\"18\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\" stroke-dasharray=\"6 50\" opacity=\"0.8\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-113")), ((V)(2D)))).S("</ellipse></g>");
return NewObj(1).Put("front", ((V)(f_3102.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "archiveWall", Fn((V _arrowThis3119, int _argc3112, V S_3118, V _a3115, V _a3116, V _a3117, V[] _rest3113) => {
double W_3120 = 0;
double H_3121 = 0;
double DD_3122 = 0;
V FRM_3123 = default;
V EDG_3124 = default;
double COLS_3125 = 0;
double ROWS_3126 = 0;
double cw_3127 = 0;
double rh_3128 = 0;
double x0_3129 = 0;
double y0_3130 = 0;
V LED_3131 = default;
V cell_3132 = default;
V R_3133 = default;
double zb_3134 = 0;
V rows_3135 = default;
W_3120 = 172D;
H_3121 = 150D;
DD_3122 = 24D;
FRM_3123 = ((V)("#34363c"));
EDG_3124 = ((V)("#b9c0c8"));
COLS_3125 = 5D;
ROWS_3126 = 4D;
cw_3127 = ((W_3120 - 8D) / COLS_3125);
rh_3128 = ((H_3121 - 14D) / ROWS_3126);
x0_3129 = (((-W_3120) / 2D) + 4D);
y0_3130 = 10D;
LED_3131 = Arr(((V)("#6ac8ff")), ((V)("#ffd66b")), ((V)("#b48cff")), ((V)("#4fe0d0")), ((V)("#ff9d4a")));
cell_3132 = Fn((V _arrowThis3144, int _argc3136, V i_3142, V j_3143, V _a3140, V _a3141, V[] _rest3137) => {
return NewObj(2).Put("x", ((V)((x0_3129 + (cw_3127 * ToNum(Add(i_3142, ((V)(0.5))))))))).Put("y", ((V)((y0_3130 + (rh_3128 * ToNum(j_3143)))))).V;
}, 2, "", true);
R_3133 = Call(rng_40, V.Undef, ((V)("arch2")));
zb_3134 = (((-DD_3122) / 2D) + 3D);
rows_3135 = Call(rep_38, V.Undef, ((V)(ROWS_3126)), Fn((V _arrowThis3152, int _argc3145, V j_3151, V _a3148, V _a3149, V _a3150, V[] _rest3146) => {
V o_3153 = default;
V g_3154 = default;
o_3153 = Arr();
g_3154 = Arr();
if (Truthy(j_3151)) {
InvokeC(g_3154, "push", ref _ic[296], Call(box_12, V.Undef, ((V)(0D)), ((V)(((y0_3130 + (rh_3128 * ToNum(j_3151))) - 1.2))), ((V)(0D)), ((V)((W_3120 - 6D))), ((V)(2.4)), ((V)((DD_3122 - 1D))), FRM_3123, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(((y0_3130 + (rh_3128 * ToNum(j_3151))) - 1.2))), ((V)(((DD_3122 / 2D) - 0.2))), ((V)((W_3120 - 6D))), ((V)(2.4)), ((V)(0.7)), EDG_3124, Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V)));
}
Call(rep_38, V.Undef, ((V)((COLS_3125 - 1D))), Fn((V _arrowThis3162, int _argc3155, V i_3161, V _a3158, V _a3159, V _a3160, V[] _rest3156) => {
double hh_3163 = 0;
double yy_3164 = 0;
hh_3163 = ((rh_3128 - (Truthy(j_3151) ? 1.2 : 0D)) - (LtN(j_3151, (ROWS_3126 - 1D)) ? 1.2 : 0D));
yy_3164 = ((y0_3130 + (rh_3128 * ToNum(j_3151))) + (Truthy(j_3151) ? 1.2 : 0D));
InvokeC(o_3153, "push", ref _ic[297], Call(box_12, V.Undef, ((V)((x0_3129 + (cw_3127 * ToNum(Add(i_3161, ((V)(1D)))))))), ((V)(yy_3164)), ((V)(0D)), ((V)(2.4)), ((V)(hh_3163)), ((V)((DD_3122 - 1D))), FRM_3123, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_12, V.Undef, ((V)((x0_3129 + (cw_3127 * ToNum(Add(i_3161, ((V)(1D)))))))), ((V)(yy_3164)), ((V)(((DD_3122 / 2D) - 0.2))), ((V)(2.4)), ((V)(hh_3163)), ((V)(0.7)), EDG_3124, Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
Call(rep_38, V.Undef, ((V)(COLS_3125)), Fn((V _arrowThis3172, int _argc3165, V i_3171, V _a3168, V _a3169, V _a3170, V[] _rest3166) => {
V x_3173 = default;
V y_3174 = default;
V b_3175 = default;
double t_3176 = 0;
double zc_3177 = 0;
{ V _t3178 = Call(cell_3132, V.Undef, i_3171, j_3151);
if (_t3178.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3178));
{ V _t3179 = Get(_t3178, "x");
x_3173 = _t3179; }
{ V _t3180 = Get(_t3178, "y");
y_3174 = _t3180; } }
b_3175 = Add(y_3174, ((V)(1.2)));
t_3176 = System.Math.Floor((ToNum(Call(R_3133, V.Undef)) * 5D));
zc_3177 = (zb_3134 + 7D);
InvokeC(o_3153, "push", ref _ic[298], Call(box_12, V.Undef, x_3173, ((V)((ToNum(Add(b_3175, ((V)(rh_3128)))) - 3.4))), ((V)(((DD_3122 / 2D) - 3D))), ((V)((cw_3127 - 6D))), ((V)(0.7)), ((V)(0.8)), ((V)("#ffffff")), Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
if ((t_3176 == 0D)) {
Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis3188, int _argc3181, V k_3187, V _a3184, V _a3185, V _a3186, V[] _rest3182) => {
return InvokeC(o_3153, "push", ref _ic[299], Call(box_12, V.Undef, ((V)(((ToNum(x_3173) - 8D) + (ToNum(k_3187) * 8D)))), b_3175, ((V)(zc_3177)), ((V)(7D)), ((V)(9D)), ((V)(12D)), GetK(Arr(((V)("#d8cdb8")), ((V)("#c9bba0")), ((V)("#e2d6c0"))), k_3187), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)), Call(slab_15, V.Undef, ((V)(((ToNum(x_3173) - 8D) + (ToNum(k_3187) * 8D)))), Add(b_3175, ((V)(5D))), ((V)((zc_3177 + 6.2))), ((V)(4D)), ((V)(2D)), ((V)(0.3)), ((V)("#ffffff")), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
} else {
if ((t_3176 == 1D)) {
Call(shelfBooks_74, V.Undef, o_3153, R_3133, ((V)(((ToNum(x_3173) - (cw_3127 / 2D)) + 2D))), ((V)((ToNum(Add(x_3173, ((V)((cw_3127 / 2D))))) - 2D))), b_3175, ((V)((zb_3134 + 1D))), ((V)(14D)), ((V)((rh_3128 - 7D))));
} else {
if ((t_3176 == 2D)) {
InvokeC(o_3153, "push", ref _ic[300], Call(cyl_13, V.Undef, ((V)((ToNum(x_3173) - 4D))), b_3175, ((V)(zc_3177)), ((V)(4.6)), ((V)(14D)), GetIdx(Arr(((V)("#2c2d31")), ((V)("#e9e4da")), ((V)("#3f6a8a"))), System.Math.Floor((ToNum(Call(R_3133, V.Undef)) * 3D))), Call(cer_35, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.75))))).V)), Call(cyl_13, V.Undef, Add(x_3173, ((V)(6D))), b_3175, ((V)((zc_3177 + 2D))), ((V)(3D)), ((V)(8D)), ((V)("#c8693f")), Call(cer_35, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))).V)));
} else {
if ((t_3176 == 3D)) {
InvokeC(o_3153, "push", ref _ic[301], Call(box_12, V.Undef, x_3173, b_3175, ((V)(zc_3177)), ((V)(10D)), ((V)(4D)), ((V)(10D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(ball_14, V.Undef, x_3173, Add(b_3175, ((V)(4D))), ((V)(zc_3177)), ((V)(6D)), GetIdx(Arr(((V)("#d4a548")), ((V)("#d5dde2")), ((V)("#e9e4da"))), System.Math.Floor((ToNum(Call(R_3133, V.Undef)) * 3D))), Call(mt_33, V.Undef, NewObj(3).Put("k", ((V)(7D))).Put("n", ((V)(16D))).Put("shine", ((V)(1D))).V)));
} else {
InvokeC(o_3153, "push", ref _ic[302], Call(box_12, V.Undef, x_3173, b_3175, ((V)(zc_3177)), ((V)(14D)), ((V)(2D)), ((V)(10D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)), Call(box_12, V.Undef, ((V)((ToNum(x_3173) - 2D))), Add(b_3175, ((V)(2D))), ((V)(zc_3177)), ((V)(6D)), ((V)(10D)), ((V)(6D)), ((V)("#e9e4da")), Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)), Call(box_12, V.Undef, Add(x_3173, ((V)(3D))), Add(b_3175, ((V)(2D))), ((V)((zc_3177 - 1D))), ((V)(4D)), ((V)(16D)), ((V)(4D)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
}
}
}
}
return default;
}, 1, "", true));
return NewObj(2).Put("g", g_3154).Put("o", o_3153).V;
return default;
}, 1, "", true));
return NewObj(5).Put("w", ((V)((W_3120 + 6D)))).Put("d", ((V)((DD_3122 + 20D)))).Put("build", FnTup((V _arrowThis3196, int _argc3189, V P_3195, V _a3192, V _a3193, V _a3194, V[] _rest3190) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_3120)), ((V)(y0_3130)), ((V)(DD_3122)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
}, 1, "build", true)).Put("layers", new ArrBuilder().Add(NewObj(3).Put("back", ((V)(1D))).Put("build", FnTup((V _arrowThis3204, int _argc3197, V P_3203, V _a3200, V _a3201, V _a3202, V[] _rest3198) => {
return new Tup(Call(slab_15, V.Undef, ((V)(0D)), ((V)(y0_3130)), ((V)((((-DD_3122) / 2D) + 1D))), ((V)((W_3120 - 4D))), ((V)(((H_3121 - 4D) - y0_3130))), ((V)(2D)), ((V)("#1c1e24")), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis3213, int _argc3205, V p_3211, V s_3212, V _a3209, V _a3210, V[] _rest3206) => {
JsStrBuf g_3214 = null;
g_3214 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_3211, ((V)((((-DD_3122) / 2D) + 2.1))), ((V)(0D)), ((V)(0D)))).S("\">").End());
Call(rep_38, V.Undef, ((V)(ROWS_3126)), Fn((V _arrowThis3222, int _argc3215, V j_3221, V _a3218, V _a3219, V _a3220, V[] _rest3216) => {
return Call(rep_38, V.Undef, ((V)(COLS_3125)), Fn((V _arrowThis3230, int _argc3223, V i_3229, V _a3226, V _a3227, V _a3228, V[] _rest3224) => {
V x_3231 = default;
V y_3232 = default;
V c0_3233 = default;
V seq_3234 = default;
double b_3235 = 0;
{ V _t3236 = Call(cell_3132, V.Undef, i_3229, j_3221);
if (_t3236.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3236));
{ V _t3237 = Get(_t3236, "x");
x_3231 = _t3237; }
{ V _t3238 = Get(_t3236, "y");
y_3232 = _t3238; } }
c0_3233 = GetIdx(LED_3131, (ToNum(Add(i_3229, j_3221)) % 5D));
seq_3234 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis3246, int _argc3239, V k_3245, V _a3242, V _a3243, V _a3244, V[] _rest3240) => {
return GetIdx(LED_3131, (ToNum(Add(Add(i_3229, j_3221), k_3245)) % 5D));
}, 1, "", true)), "join", ref _ic[303], ((V)(";")))).S(";").V(c0_3233).End()));
b_3235 = (-((ToNum(i_3229) * 0.45) + (ToNum(j_3221) * 0.3)));
g_3214.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(x_3231) - (cw_3127 / 2D)) + 2D))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((-(ToNum(Add(y_3232, ((V)(rh_3128)))) - 1.6)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((cw_3127 - 4D))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((rh_3128 - 3.2))))).S("\" rx=\"1\" fill=\"url(#awg").N((ToNum(Add(i_3229, j_3221)) % 5D)).S(")\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.55")), ((V)(3.2)), ((V)(b_3235)))).S("</rect>");
return default;
}, 1, "", true));
}, 1, "", true));
return ((V)(JsStrBuf.Begin().V(s_3212).S(g_3214.Str).S("</g>").End()));
return default;
}, 2, "wrap", true)).V).Add(NewObj(2).Put("back", ((V)(1D))).Put("build", FnTup((V _arrowThis3254, int _argc3247, V P_3253, V _a3250, V _a3251, V _a3252, V[] _rest3248) => {
return new Tup(Call(box_12, V.Undef, ((V)((-((W_3120 / 2D) - 2D)))), ((V)(y0_3130)), ((V)(0D)), ((V)(4D)), ((V)(((H_3121 - 4D) - y0_3130))), ((V)(DD_3122)), FRM_3123, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
}, 1, "build", true)).V).Spread(InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(rows_3135, "map", ref _ic[306], FnTup((V _arrowThis3263, int _argc3255, V r_3261, V j_3262, V _a3259, V _a3260, V[] _rest3256) => {
return new Tup(NewObj(2).Put("build", Fn((V _arrowThis3271, int _argc3264, V P_3270, V _a3267, V _a3268, V _a3269, V[] _rest3265) => {
return GetC(r_3261, "g", ref _ic[304]);
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis3280, int _argc3272, V p_3278, V s_3279, V _a3276, V _a3277, V[] _rest3273) => {
JsStrBuf gl_3281 = null;
gl_3281 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(COLS_3125)), Fn((V _arrowThis3289, int _argc3282, V i_3288, V _a3285, V _a3286, V _a3287, V[] _rest3283) => {
V x_3290 = default;
V y_3291 = default;
{ V _t3292 = Call(cell_3132, V.Undef, i_3288, j_3262);
if (_t3292.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3292));
{ V _t3293 = Get(_t3292, "x");
x_3290 = _t3293; }
{ V _t3294 = Get(_t3292, "y");
y_3291 = _t3294; } }
gl_3281.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_3278, Add(y_3291, ((V)(1.25))), x_3290, ((V)(0D)))).S("\"><rect x=\"").V(Call(f1_23, V.Undef, ((V)((((-cw_3127) / 2D) + 1.4))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((((-DD_3122) / 2D) + 1D))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((cw_3127 - 2.8))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((DD_3122 - 2D))))).S("\" fill=\"url(#awf").N((ToNum(Add(i_3288, j_3262)) % 5D)).S(")\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.45;0.95;0.45")), ((V)(3.2)), ((V)((-((ToNum(i_3288) * 0.45) + (ToNum(j_3262) * 0.3))))))).S("</rect></g>");
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().V(s_3279).S(gl_3281.Str).End()));
return default;
}, 2, "wrap", true)).V, NewObj(1).Put("build", Fn((V _arrowThis3302, int _argc3295, V P_3301, V _a3298, V _a3299, V _a3300, V[] _rest3296) => {
return GetC(r_3261, "o", ref _ic[305]);
}, 1, "build", true)).V);
}, 2, "", true))).V)).Add(NewObj(1).Put("build", Fn((V _arrowThis3310, int _argc3303, V P_3309, V _a3306, V _a3307, V _a3308, V[] _rest3304) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)((H_3121 - 4D))), ((V)(0D)), ((V)(W_3120)), ((V)(4D)), ((V)(DD_3122)), FRM_3123, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_3121 - 4D))), ((V)(((DD_3122 / 2D) - 0.1))), ((V)(W_3120)), ((V)(4D)), ((V)(0.7)), EDG_3124, Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("noOut", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(((W_3120 / 2D) - 2D))), ((V)(y0_3130)), ((V)(0D)), ((V)(4D)), ((V)(((H_3121 - 4D) - y0_3130))), ((V)(DD_3122)), FRM_3123, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_3121 - 8D))), ((V)(((DD_3122 / 2D) + 4D))), ((V)((W_3120 - 8D))), ((V)(3D)), ((V)(3D)), CH_27, Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
}, 1, "build", true)).V).Add(NewObj(2).Put("build", FnTup((V _arrowThis3318, int _argc3311, V P_3317, V _a3314, V _a3315, V _a3316, V[] _rest3312) => {
return new Tup(Call(box_12, V.Undef, ((V)((((-W_3120) / 2D) + 22D))), ((V)((H_3121 - 11D))), ((V)(((DD_3122 / 2D) + 4D))), ((V)(6D)), ((V)(6D)), ((V)(5D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((((-W_3120) / 2D) + 22D))), ((V)(12D)), ((V)(((DD_3122 / 2D) + 4D))), ((V)(2.4)), ((V)((H_3121 - 22D))), ((V)(2.4)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis3327, int _argc3319, V p_3325, V s_3326, V _a3323, V _a3324, V[] _rest3320) => {
Tup e_3328 = default;
Tup o0_3329 = default;
double dx_3330 = 0;
double dy_3331 = 0;
V T_3332 = default;
e_3328 = CallT(p_3325, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D)));
o0_3329 = CallT(p_3325, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_3330 = (ToNum(e_3328.Get(0)) - ToNum(o0_3329.Get(0)));
dy_3331 = (ToNum(e_3328.Get(1)) - ToNum(o0_3329.Get(1)));
T_3332 = Fn((V _arrowThis3340, int _argc3333, V d_3339, V _a3336, V _a3337, V _a3338, V[] _rest3334) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((dx_3330 * ToNum(d_3339)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((dy_3331 * ToNum(d_3339)))))).End()));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(Call(T_3332, V.Undef, ((V)(0D)))).S(";").V(Call(T_3332, V.Undef, ((V)(64D)))).S(";").V(Call(T_3332, V.Undef, ((V)(64D)))).S(";").V(Call(T_3332, V.Undef, ((V)(124D)))).S(";").V(Call(T_3332, V.Undef, ((V)(124D)))).S(";0 0").End())), ((V)(14D)))).V(s_3326).S("</g>").End()));
return default;
}, 2, "wrap", true)).V).Add(NewObj(2).Put("build", FnTup((V _arrowThis3348, int _argc3341, V P_3347, V _a3344, V _a3345, V _a3346, V[] _rest3342) => {
return new Tup(Call(box_12, V.Undef, ((V)((((-W_3120) / 2D) + 22D))), ((V)(70D)), ((V)(((DD_3122 / 2D) + 6D))), ((V)(9D)), ((V)(6D)), ((V)(8D)), ((V)("#2c2d31")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)), Call(box_12, V.Undef, ((V)((((-W_3120) / 2D) + 22D))), ((V)(64D)), ((V)(((DD_3122 / 2D) + 8D))), ((V)(7D)), ((V)(6D)), ((V)(7D)), ((V)("#d8cdb8")), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)), Call(box_12, V.Undef, ((V)((((-W_3120) / 2D) + 22D))), ((V)(72.6)), ((V)(((DD_3122 / 2D) + 10.1))), ((V)(4D)), ((V)(1D)), ((V)(0.4)), ((V)("#4fe0ff")), Call(em_25, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis3357, int _argc3349, V p_3355, V s_3356, V _a3353, V _a3354, V[] _rest3350) => {
Tup e_3358 = default;
Tup o0_3359 = default;
double dx_3360 = 0;
double dy_3361 = 0;
V k_3362 = default;
V T_3363 = default;
V Y_3364 = default;
e_3358 = CallT(p_3355, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D)));
o0_3359 = CallT(p_3355, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_3360 = (ToNum(e_3358.Get(0)) - ToNum(o0_3359.Get(0)));
dy_3361 = (ToNum(e_3358.Get(1)) - ToNum(o0_3359.Get(1)));
k_3362 = Call(kOf_47, V.Undef, p_3355);
T_3363 = Fn((V _arrowThis3372, int _argc3365, V d_3371, V _a3368, V _a3369, V _a3370, V[] _rest3366) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((dx_3360 * ToNum(d_3371)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((dy_3361 * ToNum(d_3371)))))).End()));
}, 1, "", true);
Y_3364 = Fn((V _arrowThis3380, int _argc3373, V d_3379, V _a3376, V _a3377, V _a3378, V[] _rest3374) => {
return ((V)(JsStrBuf.Begin().S("0 ").V(Call(f1_23, V.Undef, ((V)((((-ToNum(d_3379)) * ToNum(k_3362)) * ToNum(CA_32)))))).End()));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(Call(T_3363, V.Undef, ((V)(0D)))).S(";").V(Call(T_3363, V.Undef, ((V)(64D)))).S(";").V(Call(T_3363, V.Undef, ((V)(64D)))).S(";").V(Call(T_3363, V.Undef, ((V)(124D)))).S(";").V(Call(T_3363, V.Undef, ((V)(124D)))).S(";0 0").End())), ((V)(14D)))).S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().V(Call(Y_3364, V.Undef, ((V)((-40D))))).S(";").V(Call(Y_3364, V.Undef, ((V)(30D)))).S(";").V(Call(Y_3364, V.Undef, ((V)(30D)))).S(";").V(Call(Y_3364, V.Undef, ((V)((-20D))))).S(";").V(Call(Y_3364, V.Undef, ((V)((-20D))))).S(";").V(Call(Y_3364, V.Undef, ((V)(45D)))).S(";").V(Call(Y_3364, V.Undef, ((V)((-40D))))).End())), ((V)(14D)))).V(s_3356).S("</g></g>").End()));
return default;
}, 2, "wrap", true)).V).V).Put("fx", Fn((V _arrowThis3388, int _argc3381, V c_3387, V _a3384, V _a3385, V _a3386, V[] _rest3382) => {
return NewObj(1).Put("defs", InvokeC(InvokeC(LED_3131, "map", ref _ic[307], Fn((V _arrowThis3397, int _argc3389, V col_3395, V i_3396, V _a3393, V _a3394, V[] _rest3390) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"awg").V(i_3396).S("\" cx=\"50%\" cy=\"20%\" r=\"85%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.9\"/><stop offset=\"0.35\" stop-color=\"").V(col_3395).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V(col_3395).S("\" stop-opacity=\"0.15\"/></radialGradient><linearGradient id=\"awf").V(i_3396).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"").V(col_3395).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V(col_3395).S("\" stop-opacity=\"0.1\"/></linearGradient>").End()));
}, 2, "", true)), "join", ref _ic[308], ((V)("")))).V;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "chrono", Fn((V _arrowThis3405, int _argc3398, V S_3404, V _a3401, V _a3402, V _a3403, V[] _rest3399) => {
return NewObj(6).Put("w", ((V)(60D))).Put("d", ((V)(34D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis3413, int _argc3406, V P_3412, V _a3409, V _a3410, V _a3411, V[] _rest3407) => {
V o_3414 = default;
V R_3415 = default;
o_3414 = Arr();
R_3415 = Call(rng_40, V.Undef, ((V)("met")));
InvokeC(o_3414, "push", ref _ic[309], Call(box_12, V.Undef, ((V)((-12D))), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(5D)), ((V)(20D)), ((V)("#16161a")), Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(arcW_17, V.Undef, ((V)((-12D))), ((V)(5D)), ((V)(0D)), ((V)(7D)), ((V)(7D)), ((V)(1.2)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_30))), ((V)("#d4a548")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(cyl_13, V.Undef, ((V)((-12D))), ((V)(5D)), ((V)(0D)), ((V)(4.2)), ((V)(0.6)), ((V)("#6ac8ff")), Call(em_25, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)));
InvokeC(o_3414, "push", ref _ic[310], Call(cyl_13, V.Undef, ((V)(15D)), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(3D)), ((V)("#3a2416")), Call(wd_34, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_13, V.Undef, ((V)(15D)), ((V)(3D)), ((V)(0D)), ((V)(1.4)), ((V)(4D)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(5.4))), Arr(((V)((-3D))), ((V)(1.6)), ((V)(2D)), ((V)(3.8))), Arr(((V)(3.4)), ((V)(2.4)), ((V)((-1.6))), ((V)(3.6))), Arr(((V)(1D)), ((V)(4.4)), ((V)(1.6)), ((V)(3.4))), Arr(((V)((-2D))), ((V)(3.8)), ((V)((-2.4))), ((V)(3D))), Arr(((V)(2.6)), ((V)(0.4)), ((V)(3D)), ((V)(2.8)))), "forEach", ref _ic[312], Fn((V _arrowThis3431, int _argc3416, V _a3418, V _a3419, V _a3420, V _a3421, V[] _rest3417) => {
V dx_3424 = default;
V dy_3426 = default;
V dz_3428 = default;
V r_3430 = default;
{ V _t3422 = ListOf(_a3418);
{ V _t3423 = GetIdx(_t3422, 0D);
dx_3424 = _t3423; }
{ V _t3425 = GetIdx(_t3422, 1D);
dy_3426 = _t3425; }
{ V _t3427 = GetIdx(_t3422, 2D);
dz_3428 = _t3427; }
{ V _t3429 = GetIdx(_t3422, 3D);
r_3430 = _t3429; }
}
return InvokeC(o_3414, "push", ref _ic[311], Call(ball_14, V.Undef, Add(((V)(15D)), dx_3424), Add(((V)(6D)), dy_3426), dz_3428, r_3430, ((V)("#4b4a4c")), Call(mt_33, V.Undef, NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(9D))).Put("sy", ((V)(0.85))).V)));
}, 1, "", true));
Call(rep_38, V.Undef, ((V)(7D)), Fn((V _arrowThis3438, int _argc3432, V _a3434, V _a3435, V _a3436, V _a3437, V[] _rest3433) => {
return InvokeC(o_3414, "push", ref _ic[313], Call(ball_14, V.Undef, ((V)((15D + ((ToNum(Call(R_3415, V.Undef)) - 0.5) * 9D)))), ((V)((8D + (ToNum(Call(R_3415, V.Undef)) * 6D)))), ((V)((3.4 + (ToNum(Call(R_3415, V.Undef)) * 1.6)))), ((V)((0.9 + (ToNum(Call(R_3415, V.Undef)) * 0.8)))), ((V)("#2e2d30")), NewObj(5).Put("sy", ((V)(0.4))).Put("k", ((V)(2D))).Put("n", ((V)(8D))).Put("noOut", ((V)(1D))).Put("shine", ((V)(0D))).V));
}, 0, "", true));
return o_3414;
return default;
}, 1, "build", true)).Put("layers", Arr(NewObj(2).Put("build", FnTup((V _arrowThis3446, int _argc3439, V P_3445, V _a3442, V _a3443, V _a3444, V[] _rest3440) => {
return new Tup(Call(ball_14, V.Undef, ((V)((-12D))), ((V)(14D)), ((V)(0D)), ((V)(5.4)), ((V)("#d5dde2")), Call(mt_33, V.Undef, NewObj(3).Put("k", ((V)(8D))).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V)), Call(disc_18, V.Undef, ((V)((-12D))), ((V)(19.4)), ((V)(5D)), ((V)(3.2)), ((V)(0.3)), ((V)("#fffaf1")), NewObj(2).Put("n", ((V)(18D))).Put("noOut", ((V)(1D))).V));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis3455, int _argc3447, V p_3453, V s_3454, V _a3451, V _a3452, V[] _rest3448) => {
V k_3456 = default;
V q_3457 = default;
double R_3458 = 0;
V ring_3459 = default;
V r2_3460 = default;
k_3456 = Call(kOf_47, V.Undef, p_3453);
q_3457 = Call(p_3453, V.Undef, ((V)((-12D))), ((V)(19.4)), ((V)(0D)));
R_3458 = (9D * ToNum(k_3456));
ring_3459 = Fn((V _arrowThis3473, int _argc3461, V rx_3467, V ry_3468, V rot_3469, V col_3470, V[] _rest3462) => {
V w_3471 = default;
V d_3472 = default;
w_3471 = (_argc3461 > 4 ? _rest3462[0] : V.Undef);
d_3472 = (_argc3461 > 5 ? _rest3462[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"rotate(").V(rot_3469).S(")\"><ellipse rx=\"").V(Call(f1_23, V.Undef, rx_3467)).S("\" ry=\"").V(Call(f1_23, V.Undef, ry_3468)).S("\" fill=\"none\" stroke=\"#6a4a12\" stroke-width=\"").V(Call(f1_23, V.Undef, Add(w_3471, ((V)(0.5))))).S("\"/><ellipse rx=\"").V(Call(f1_23, V.Undef, rx_3467)).S("\" ry=\"").V(Call(f1_23, V.Undef, ry_3468)).S("\" fill=\"none\" stroke=\"").V(col_3470).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, w_3471)).S("\"/><ellipse rx=\"").V(Call(f1_23, V.Undef, rx_3467)).S("\" ry=\"").V(Call(f1_23, V.Undef, ry_3468)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_3471) * 0.3))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(rx_3467) * 0.8))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(rx_3467) * 5D))))).S("\" opacity=\"0.8\">").V(Call(an_51, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((ToNum(rx_3467) * 6.3))))).End())), d_3472)).S("</ellipse></g>").End()));
}, 6, "", true);
r2_3460 = ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_3457)).S(")\">").V(Call(ring_3459, V.Undef, ((V)(R_3458)), ((V)((R_3458 * 0.32))), ((V)((-18D))), ((V)("#e8c25a")), ((V)((0.9 * ToNum(k_3456)))), ((V)(3D)))).S("<g>").S("<ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((R_3458 * 0.86))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((R_3458 * 0.86))))).S("\" fill=\"none\" stroke=\"#c9ced3\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_3456)))))).S("\">").V(Call(anS_52, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((R_3458 * 0.86))))).S(";").V(Call(f1_23, V.Undef, ((V)((R_3458 * 0.08))))).S(";").V(Call(f1_23, V.Undef, ((V)((R_3458 * 0.86))))).End())), ((V)(5D)))).S("</ellipse></g>").V(Call(ring_3459, V.Undef, ((V)((R_3458 * 1.12))), ((V)((R_3458 * 0.42))), ((V)(24D)), ((V)("#d4a548")), ((V)((0.7 * ToNum(k_3456)))), ((V)(4.4)))).S("<g transform=\"rotate(-18)\"><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)(R_3458)))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((R_3458 * 0.32))))).S("\" fill=\"none\" stroke=\"#3a2a10\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.25 * ToNum(k_3456)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((0.25 * ToNum(k_3456)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_3456)))))).S("\"/></g>").S("<line x1=\"0\" y1=\"0\" x2=\"0\" y2=\"").V(Call(f1_23, V.Undef, ((V)(((-2.4) * ToNum(k_3456)))))).S("\" stroke=\"#2c2d31\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_3456)))))).S("\" transform=\"translate(").V(Call(f1_23, V.Undef, ((V)(0D)))).S(" ").V(Call(f1_23, V.Undef, ((V)(0D)))).S(")\">").V(Call(at_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(6D)))).S("</line><line x1=\"0\" y1=\"0\" x2=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_3456)))))).S("\" y2=\"0\" stroke=\"#2c2d31\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.45 * ToNum(k_3456)))))).S("\">").V(Call(at_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(40D)))).S("</line></g>").End()));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_55, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-2.6) * ToNum(k_3456)))))).S(";0 0").End())), ((V)(3.2)))).V(s_3454).V(r2_3460).S("</g>").End()));
return default;
}, 2, "wrap", true)).V)).Put("fx", Fn((V _arrowThis3481, int _argc3474, V c_3480, V _a3477, V _a3478, V _a3479, V[] _rest3475) => {
V p_3482 = default;
V q_3483 = default;
V k_3484 = default;
JsStrBuf f_3485 = null;
V g_3486 = default;
p_3482 = GetC(c_3480, "p", ref _ic[314]);
q_3483 = Call(p_3482, V.Undef, ((V)(15D)), ((V)(9D)), ((V)(5.4)));
k_3484 = GetC(c_3480, "k", ref _ic[315]);
f_3485 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_3483)).S(") scale(").V(Call(f1_23, V.Undef, k_3484)).S(")\"><path d=\"M-2.6 -2.4L2.8 -3L3.2 2.2L-2.2 2.8Z\" fill=\"#c9ced3\" stroke=\"#6b6f7a\" stroke-width=\"0.3\"/><path d=\"M-2 -2L2.6 2M-1 -2.6L3 1M-2.4 0L0.6 2.6M-2.2 1.6L2.6 -2.2M-0.6 2.6L3 -0.6M-2.6 -1L0.6 -2.8\" stroke=\"#8a8f96\" stroke-width=\"0.22\"/></g>").End());
g_3486 = Call(p_3482, V.Undef, ((V)((-12D))), ((V)(5.6)), ((V)(0D)));
f_3485.S("<g transform=\"").V(Call(planeH_46, V.Undef, p_3482, ((V)(5.6)), ((V)((-12D))), ((V)(0D)))).S("\"><ellipse rx=\"5\" ry=\"5\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.5\">").V(Call(an_51, V.Undef, ((V)("rx")), ((V)("3;8")), ((V)(1.8)))).V(Call(an_51, V.Undef, ((V)("ry")), ((V)("3;8")), ((V)(1.8)))).V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(1.8)))).S("</ellipse></g>");
Call(rep_38, V.Undef, ((V)(3D)), Fn((V _arrowThis3494, int _argc3487, V i_3493, V _a3490, V _a3491, V _a3492, V[] _rest3488) => {
Tup s_3495 = default;
s_3495 = CallT(p_3482, V.Undef, ((V)((15D + ((ToNum(i_3493) - 1D) * 3D)))), ((V)((10D + (ToNum(i_3493) * 1.6)))), ((V)(4D)));
f_3485.S("<circle cx=\"").V(Call(f1_23, V.Undef, s_3495.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, s_3495.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_3484)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_51, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(2.4)), ((V)(((-ToNum(i_3493)) * 0.8))))).S("</circle>");
return default;
}, 1, "", true));
return NewObj(1).Put("front", ((V)(f_3485.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "artBooks", Fn((V _arrowThis3503, int _argc3496, V S_3502, V _a3499, V _a3500, V _a3501, V[] _rest3497) => {
V BKS_3504 = default;
BKS_3504 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(5.2)), ((V)(30D)), ((V)("#2f4870")), ((V)("MODERN ART"))), Arr(((V)((-1.6))), ((V)(5.2)), ((V)(31D)), ((V)(4.6)), ((V)(26D)), ((V)("#7f2030")), ((V)("BAUHAUS"))), Arr(((V)(1.2)), ((V)(9.8)), ((V)(27D)), ((V)(4D)), ((V)(22D)), ((V)("#1f4f3e")), ((V)("MATISSE"))));
return NewObj(6).Put("w", ((V)(52D))).Put("d", ((V)(40D))).Put("small", ((V)(1D))).Put("topH", ((V)(14D))).Put("build", Fn((V _arrowThis3512, int _argc3505, V P_3511, V _a3508, V _a3509, V _a3510, V[] _rest3506) => {
V o_3513 = default;
double y_3514 = 0;
double mx_3515 = 0;
double mz_3516 = 0;
o_3513 = Arr();
InvokeC(BKS_3504, "forEach", ref _ic[317], Fn((V _arrowThis3536, int _argc3517, V _a3519, V _a3520, V _a3521, V _a3522, V[] _rest3518) => {
V dx_3525 = default;
V y_3527 = default;
V w_3529 = default;
V t_3531 = default;
V d_3533 = default;
V col_3535 = default;
{ V _t3523 = ListOf(_a3519);
{ V _t3524 = GetIdx(_t3523, 0D);
dx_3525 = _t3524; }
{ V _t3526 = GetIdx(_t3523, 1D);
y_3527 = _t3526; }
{ V _t3528 = GetIdx(_t3523, 2D);
w_3529 = _t3528; }
{ V _t3530 = GetIdx(_t3523, 3D);
t_3531 = _t3530; }
{ V _t3532 = GetIdx(_t3523, 4D);
d_3533 = _t3532; }
{ V _t3534 = GetIdx(_t3523, 5D);
col_3535 = _t3534; }
}
InvokeC(o_3513, "push", ref _ic[316], Call(box_12, V.Undef, dx_3525, y_3527, ((V)(0D)), w_3529, ((V)(0.9)), d_3533, col_3535, Call(fb_36, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("soft", ((V)(0D))).V)), Call(box_12, V.Undef, Add(dx_3525, ((V)(0.6))), Add(y_3527, ((V)(0.9))), ((V)((-0.4))), ((V)((ToNum(w_3529) - 2.4))), ((V)((ToNum(t_3531) - 1.8))), ((V)((ToNum(d_3533) - 2.4))), ((V)("#f6efe0")), Call(pt_37, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_12, V.Undef, dx_3525, ((V)((ToNum(Add(y_3527, t_3531)) - 0.9))), ((V)(0D)), w_3529, ((V)(0.9)), d_3533, col_3535, Call(fb_36, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("soft", ((V)(0D))).V)), Call(box_12, V.Undef, dx_3525, y_3527, ((V)(((ToNum(d_3533) / 2D) - 0.7))), w_3529, t_3531, ((V)(1.4)), Call(shade_21, V.Undef, col_3535, ((V)(0.92))), Call(fb_36, V.Undef, NewObj(2).Put("r", ((V)(0.7))).Put("soft", ((V)(0D))).V)));
return default;
}, 1, "", true));
y_3514 = 13.8;
mx_3515 = (-2D);
mz_3516 = (-3D);
InvokeC(o_3513, "push", ref _ic[318], Call(arcW_17, V.Undef, ((V)(mx_3515)), ((V)(y_3514)), ((V)(mz_3516)), ((V)(6.4)), ((V)(6.4)), ((V)(1.3)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_30))), ((V)("#d4a548")), Call(mt_33, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(mx_3515)), ((V)((y_3514 + 0.3))), ((V)(mz_3516)), ((V)(5.2)), ((V)(0.7)), ((V)("#dff2fb")), Call(cer_35, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("op", ((V)(0.4))).V)), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((mz_3516 + 1.6))), ((V)((y_3514 + 0.9))))).Put("a", ((V)(1.1))).Put("b", ((V)(1.1))).Put("n", ((V)(10D))).Put("rings", Arr(Arr(((V)((mx_3515 + 6.2))), ((V)(0D)), ((V)(0.9))), Arr(((V)((mx_3515 + 9D))), ((V)(0D)), ((V)(1D))))).Put("col", ((V)("#d4a548"))).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((mz_3516 + 2.4))), ((V)((y_3514 + 1D))))).Put("a", ((V)(1.5))).Put("b", ((V)(1.5))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)((mx_3515 + 9D))), ((V)(0D)), ((V)(1D))), Arr(((V)((mx_3515 + 19D))), ((V)(0D)), ((V)(1.1))), Arr(((V)((mx_3515 + 20D))), ((V)(0D)), ((V)(0.7))))).Put("col", ((V)("#3a2416"))).Put("mat", ((V)("wood"))).Put("shine", ((V)(1D))).V));
InvokeC(o_3513, "push", ref _ic[319], Call(box_12, V.Undef, ((V)((-8D))), ((V)(9.6)), ((V)(12.9)), ((V)(1.6)), ((V)(0.3)), ((V)(4D)), ((V)("#c8303a")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(box_12, V.Undef, ((V)((-8D))), ((V)(5.2)), ((V)(14.6)), ((V)(1.6)), ((V)(4.6)), ((V)(0.3)), ((V)("#c8303a")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
return o_3513;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3544, int _argc3537, V c_3543, V _a3540, V _a3541, V _a3542, V[] _rest3538) => {
V p_3545 = default;
JsStrBuf f_3546 = null;
V q_3547 = default;
p_3545 = GetC(c_3543, "p", ref _ic[320]);
f_3546 = new JsStrBuf("");
InvokeC(BKS_3504, "forEach", ref _ic[321], Fn((V _arrowThis3569, int _argc3548, V _a3550, V _a3551, V _a3552, V _a3553, V[] _rest3549) => {
JsStrBuf pl_3570 = null;
V dx_3556 = default;
V y_3558 = default;
V w_3560 = default;
V t_3562 = default;
V d_3564 = default;
V col_3566 = default;
V title_3568 = default;
{ V _t3554 = ListOf(_a3550);
{ V _t3555 = GetIdx(_t3554, 0D);
dx_3556 = _t3555; }
{ V _t3557 = GetIdx(_t3554, 1D);
y_3558 = _t3557; }
{ V _t3559 = GetIdx(_t3554, 2D);
w_3560 = _t3559; }
{ V _t3561 = GetIdx(_t3554, 3D);
t_3562 = _t3561; }
{ V _t3563 = GetIdx(_t3554, 4D);
d_3564 = _t3563; }
{ V _t3565 = GetIdx(_t3554, 5D);
col_3566 = _t3565; }
{ V _t3567 = GetIdx(_t3554, 6D);
title_3568 = _t3567; }
}
f_3546.S("<g transform=\"").V(Call(plane_44, V.Undef, p_3545, ((V)(((ToNum(d_3564) / 2D) + 0.75))), Add(y_3558, t_3562), ((V)((ToNum(dx_3556) - (ToNum(w_3560) / 2D)))))).S("\"><rect x=\"1\" y=\"0.5\" width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_3560) - 2D))))).S("\" height=\"0.35\" fill=\"#e2b14a\"/><rect x=\"1\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(t_3562) - 0.85))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_3560) - 2D))))).S("\" height=\"0.35\" fill=\"#e2b14a\"/><text x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_3560) / 2D))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(t_3562) / 2D) + 1.05))))).S("\" text-anchor=\"middle\" font-family=\"Georgia, 'Times New Roman', serif\" font-weight=\"700\" font-size=\"").V(Call(f1_23, V.Undef, ((V)(Min(2.8, (ToNum(t_3562) * 0.62)))))).S("\" letter-spacing=\"0.4\" fill=\"#f2d27a\">").V(title_3568).S("</text></g>");
pl_3570 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(5D)), Fn((V _arrowThis3578, int _argc3571, V j_3577, V _a3574, V _a3575, V _a3576, V[] _rest3572) => {
return ((V)(pl_3570.S("<path d=\"M0 ").V(Call(f1_23, V.Undef, ((V)((1.1 + ((ToNum(j_3577) * (ToNum(t_3562) - 2.2)) / 4D)))))).S("H").V(Call(f1_23, V.Undef, ((V)((ToNum(d_3564) - 3D))))).S("\" stroke=\"#d8ccb2\" stroke-width=\"0.18\"/>").Str));
}, 1, "", true));
f_3546.S("<g transform=\"").V(Call(planeX_45, V.Undef, p_3545, ((V)((ToNum(Add(dx_3556, ((V)((ToNum(w_3560) / 2D))))) - 1.15))), ((V)((ToNum(Add(y_3558, t_3562)) - 0.9))), ((V)((((-ToNum(d_3564)) / 2D) + 1D))))).S("\">").S(pl_3570.Str).S("</g>");
return default;
}, 1, "", true));
q_3547 = Call(p_3545, V.Undef, ((V)((-3.5))), ((V)(14.6)), ((V)((-4D))));
f_3546.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_3547)).S(")\"><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-3D) * ToNum(GetC(c_3543, "k", ref _ic[322]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-0.6) * ToNum(GetC(c_3543, "k", ref _ic[323]))))))).S("Q").V(Call(f1_23, V.Undef, ((V)(((-1D) * ToNum(GetC(c_3543, "k", ref _ic[324]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-2.6) * ToNum(GetC(c_3543, "k", ref _ic[325]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(GetC(c_3543, "k", ref _ic[326]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-1.8) * ToNum(GetC(c_3543, "k", ref _ic[327]))))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(GetC(c_3543, "k", ref _ic[328]))))))).S("\" opacity=\"0.8\"/></g>");
return NewObj(1).Put("front", ((V)(f_3546.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "microClean", Fn((V _arrowThis3586, int _argc3579, V S_3585, V _a3582, V _a3583, V _a3584, V[] _rest3580) => {
return NewObj(4).Put("w", ((V)(56D))).Put("d", ((V)(48D))).Put("build", Fn((V _arrowThis3594, int _argc3587, V P_3593, V _a3590, V _a3591, V _a3592, V[] _rest3588) => {
V o_3595 = default;
V BEE_3596 = default;
V SS_3597 = default;
o_3595 = Arr();
BEE_3596 = ((V)("#d6a46a"));
SS_3597 = ((V)("#c9cdd2"));
InvokeC(Arr(Arr(((V)((-13D))), ((V)((-10D)))), Arr(((V)(13D)), ((V)((-10D)))), Arr(((V)((-13D))), ((V)(10D))), Arr(((V)(13D)), ((V)(10D)))), "forEach", ref _ic[330], Fn((V _arrowThis3609, int _argc3598, V _a3600, V _a3601, V _a3602, V _a3603, V[] _rest3599) => {
V x_3606 = default;
V z_3608 = default;
{ V _t3604 = ListOf(_a3600);
{ V _t3605 = GetIdx(_t3604, 0D);
x_3606 = _t3605; }
{ V _t3607 = GetIdx(_t3604, 1D);
z_3608 = _t3607; }
}
return InvokeC(o_3595, "push", ref _ic[329], Call(cyl_13, V.Undef, x_3606, ((V)(0D)), z_3608, ((V)(1.9)), ((V)(38D)), BEE_3596, Call(wd_34, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(38D)), ((V)(0D)), ((V)(1.1))))).V)));
}, 1, "", true));
InvokeC(o_3595, "push", ref _ic[331], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(12D)), ((V)((-10D))), ((V)(26D)), ((V)(2.2)), ((V)(2.2)), BEE_3596, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(10D)), ((V)(26D)), ((V)(2.2)), ((V)(2.2)), BEE_3596, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_12, V.Undef, ((V)((-13D))), ((V)(16D)), ((V)(0D)), ((V)(2.2)), ((V)(2.2)), ((V)(20D)), BEE_3596, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_12, V.Undef, ((V)(13D)), ((V)(16D)), ((V)(0D)), ((V)(2.2)), ((V)(2.2)), ((V)(20D)), BEE_3596, Call(wd_34, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
InvokeC(o_3595, "push", ref _ic[332], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(20D)), ((V)(3.4)), BEE_3596, Call(wd_34, V.Undef, NewObj(3).Put("rz", ((V)(16D))).Put("n", ((V)(26D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.97))), Arr(((V)(2.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(0.96))))).V)));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-11D)))), Arr(((V)(17D)), ((V)((-11D)))), Arr(((V)((-17D))), ((V)(11D))), Arr(((V)(17D)), ((V)(11D)))), "forEach", ref _ic[334], Fn((V _arrowThis3621, int _argc3610, V _a3612, V _a3613, V _a3614, V _a3615, V[] _rest3611) => {
V x_3618 = default;
V z_3620 = default;
{ V _t3616 = ListOf(_a3612);
{ V _t3617 = GetIdx(_t3616, 0D);
x_3618 = _t3617; }
{ V _t3619 = GetIdx(_t3616, 1D);
z_3620 = _t3619; }
}
return InvokeC(o_3595, "push", ref _ic[333], Call(cyl_13, V.Undef, x_3618, ((V)(41.4)), z_3620, ((V)(1.4)), ((V)(1D)), ((V)("#1d1d20")), NewObj(1).Put("n", ((V)(8D))).V));
}, 1, "", true));
Invoke(o_3595, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(42.4)), ((V)(0D)), ((V)(44D)), ((V)(25D)), ((V)(30D)), SS_3597, Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(2.5))).Put("shine", ((V)(0D))).V)), Call(slab_15, V.Undef, ((V)((-6D))), ((V)(44.6)), ((V)(15.3)), ((V)(29D)), ((V)(20.6)), ((V)(0.6)), ((V)("#16181c")), Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(slab_15, V.Undef, ((V)((-7D))), ((V)(47D)), ((V)(15.75)), ((V)(22D)), ((V)(15D)), ((V)(0.3)), ((V)("#2a2010")), NewObj(2).Put("r", ((V)(1.4))).Put("noOut", ((V)(1D))).V), Call(slab_15, V.Undef, ((V)(14.6)), ((V)(44.6)), ((V)(15.3)), ((V)(10.4)), ((V)(20.6)), ((V)(0.6)), ((V)("#1d1f24")), Call(cer_35, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(box_12, V.Undef, ((V)(8D)), ((V)(46D)), ((V)(16.4)), ((V)(1.4)), ((V)(16D)), ((V)(1.4)), ((V)("#e3e7eb")), Call(mt_33, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(8D)), ((V)(46D)), ((V)(15.6)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)), Call(box_12, V.Undef, ((V)(8D)), ((V)(61D)), ((V)(15.6)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)));
InvokeC(o_3595, "push", ref _ic[335], Call(slab_15, V.Undef, ((V)(14.6)), ((V)(59D)), ((V)(15.7)), ((V)(8D)), ((V)(3.6)), ((V)(0.3)), ((V)("#0a1a14")), NewObj(2).Put("r", ((V)(0.6))).Put("noOut", ((V)(1D))).V));
Call(rep_38, V.Undef, ((V)(9D)), Fn((V _arrowThis3629, int _argc3622, V i_3628, V _a3625, V _a3626, V _a3627, V[] _rest3623) => {
return InvokeC(o_3595, "push", ref _ic[336], Call(slab_15, V.Undef, ((V)((12D + ((ToNum(i_3628) % 3D) * 2.6)))), ((V)((47.6 + (System.Math.Floor((ToNum(i_3628) / 3D)) * 3D)))), ((V)(15.75)), ((V)(1.8)), ((V)(1.8)), ((V)(0.3)), ((V)((SEqN(i_3628, 8D) ? "#4fc86a" : "#3a3d44"))), NewObj(2).Put("r", ((V)(0.6))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
InvokeC(o_3595, "push", ref _ic[337], Call(cyl_13, V.Undef, ((V)(14.6)), ((V)(56.6)), ((V)(15.6)), ((V)(1.6)), ((V)(0.4)), ((V)("#9aa3a8")), Call(mt_33, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
return o_3595;
return default;
}, 1, "build", true)).Put("fx", Fn((V _arrowThis3637, int _argc3630, V c_3636, V _a3633, V _a3634, V _a3635, V[] _rest3631) => {
V p_3638 = default;
JsStrBuf f_3639 = null;
JsStrBuf v_3640 = null;
p_3638 = GetC(c_3636, "p", ref _ic[338]);
f_3639 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, p_3638, ((V)(15.95)), ((V)(62D)), ((V)((-18D))))).S("\"><rect width=\"22\" height=\"15\" rx=\"1.4\" fill=\"url(#mwin)\">").V(Call(anS_52, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.75")), ((V)(2D)))).S("</rect><g transform=\"translate(11 9.6)\"><ellipse rx=\"6.5\" ry=\"1.4\" fill=\"#ffffff\" opacity=\"0.35\"/><g>").V(Call(atS_55, V.Undef, ((V)("scale")), ((V)("1 1;0.55 1;1 1")), ((V)(2.6)))).S("<path d=\"M-3.2 0L-2.6 -5.2Q0 -6.4 2.6 -5.2L3.2 0Z\" fill=\"#f4ecd8\" stroke=\"#c8b48a\" stroke-width=\"0.3\"/><rect x=\"-2.4\" y=\"-3.6\" width=\"4.8\" height=\"1.4\" fill=\"#d9363b\"/></g></g><rect width=\"22\" height=\"15\" rx=\"1.4\" fill=\"url(#p3glass)\" opacity=\"0.6\"/></g>").End());
f_3639.S("<g transform=\"").V(Call(plane_44, V.Undef, p_3638, ((V)(15.9)), ((V)(62.6)), ((V)(10.6)))).S("\"><text x=\"4\" y=\"2.6\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"2.6\" fill=\"#7fe8a0\">1:30").V(Call(anD_53, V.Undef, ((V)("opacity")), ((V)("1;0.4")), ((V)(1D)))).S("</text></g>");
v_3640 = new JsStrBuf("");
Call(rep_38, V.Undef, ((V)(6D)), Fn((V _arrowThis3648, int _argc3641, V i_3647, V _a3644, V _a3645, V _a3646, V[] _rest3642) => {
return ((V)(v_3640.S("<path d=\"M").N((3D + (ToNum(i_3647) * 3.6))).S(" 3V14\" stroke=\"#8a9096\" stroke-width=\"0.7\"/>").Str));
}, 1, "", true));
f_3639.S("<g transform=\"").V(Call(planeX_45, V.Undef, p_3638, ((V)(22.1)), ((V)(64D)), ((V)((-10D))))).S("\">").S(v_3640.Str).S("</g>");
return NewObj(2).Put("defs", ((V)(JsStrBuf.Begin().V(PATS_60).S("<radialGradient id=\"mwin\" cx=\"50%\" cy=\"55%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffe6a0\"/><stop offset=\"0.7\" stop-color=\"#e8a84a\"/><stop offset=\"1\" stop-color=\"#5a3a14\"/></radialGradient>").End()))).Put("front", ((V)(f_3639.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
px_82 = FnTup((V _arrowThis3657, int _argc3649, V u_3655, V v_3656, V _a3653, V _a3654, V[] _rest3650) => {
return new Tup(((V)(((14D - (14D * ToNum(v_3656))) + ((52D + (28D * ToNum(v_3656))) * ToNum(u_3655))))), ((V)((ToNum(v_3656) * 56D))));
}, 2, "", true);
PU_83 = Fn((V _arrowThis3666, int _argc3658, V u_3664, V v_3665, V _a3662, V _a3663, V[] _rest3659) => {
return Call(P2_42, V.Undef, Call(px_82, V.Undef, u_3664, v_3665));
}, 2, "", true);
NEO_88 = Arr(((V)("#ff3fb4")), ((V)("#a64dff")), ((V)("#3f8cff")), ((V)("#2fe0ff")), ((V)("#3fff9a")), ((V)("#ffe23f")), ((V)("#ff8a2f")));
SURF3_91 = NewObj(6).Put("concrete", concreteFloor_84).Put("obsidian", obsidianWall_85).Put("track", trackLight_86).Put("aurora", auroraHalo_87).Put("blackWall", blackWall_89).Put("blackLed", blackLedFloor_90).V;
draw2_92 = GetC(RD_8, "draw", ref _ic[339]);
Set(RD_8, "draw", Fn((V _arrowThis3675, int _argc3667, V r_3673, V o_3674, V _a3671, V _a3672, V[] _rest3668) => {
V res_3676 = default;
res_3676 = Call(draw2_92, V.Undef, r_3673, o_3674);
if (Truthy(((!(Truthy(res_3676)) ? V.True : V.False) is var _t3677 && Truthy(_t3677) ? _t3677 : GetC(res_3676, "_p3", ref _ic[340])))) {
return res_3676;
}
Set(res_3676, "_p3", ((V)(1D)));
try {
V f_3678 = default;
f_3678 = (GetC(r_3673, "s3", ref _ic[341]) is var _t3679 && !Truthy(_t3679) ? _t3679 : GetK(SURF3_91, GetC(r_3673, "s3", ref _ic[342])));
if (Truthy(((f_3678 is var _t3680 && !Truthy(_t3680) ? _t3680 : GetC(res_3676, "surf", ref _ic[343])) is var _t3681 && !Truthy(_t3681) ? _t3681 : GetC(res_3676, "vb", ref _ic[344])))) {
V v_3682 = default;
double k_3683 = 0;
V tx_3684 = default;
V ty_3685 = default;
v_3682 = InvokeC(InvokeC(GetC(res_3676, "vb", ref _ic[345]), "split", ref _ic[346], ((V)(" "))), "map", ref _ic[347], G("Number"));
k_3683 = Min((ToNum(GetIdx(v_3682, 2D)) / 80D), (ToNum(GetIdx(v_3682, 3D)) / 56D));
tx_3684 = Add(GetIdx(v_3682, 0D), ((V)(((ToNum(GetIdx(v_3682, 2D)) - (80D * k_3683)) / 2D))));
ty_3685 = Add(GetIdx(v_3682, 1D), ((V)(((ToNum(GetIdx(v_3682, 3D)) - (56D * k_3683)) / 2D))));
Set(res_3676, "svg", InvokeC(RD_8, "svgDoc", ref _ic[349], GetC(res_3676, "vb", ref _ic[348]), Arr(), ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H710(ToNum(tx_3684))).S(" ").N(H710(ToNum(ty_3685))).S(") scale(").N(H710(k_3683)).S(")\">").V(Call(f_3678, V.Undef)).S("</g>").End()))));
Set(res_3676, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, GetC(res_3676, "svg", ref _ic[351]))).End())));
}
} catch (System.Exception _ex3686) {
V e_3687 = default;
e_3687 = Caught(_ex3686);
InvokeC(G("console"), "warn", ref _ic[353], ((V)("reno plus3")), GetC(r_3673, "id", ref _ic[352]), e_3687);
}
return res_3676;
return default;
}, 2, "", true));
LEATHER_93 = Arr(NewObj(2).Put("n", ((V)("Midnight Black"))).Put("c", ((V)("#2a2a30"))).V, NewObj(2).Put("n", ((V)("Cognac"))).Put("c", ((V)("#9a4f26"))).V, NewObj(2).Put("n", ((V)("Oxblood"))).Put("c", ((V)("#6e2a24"))).V, NewObj(2).Put("n", ((V)("Ivory"))).Put("c", ((V)("#e4dccb"))).V);
BOUC_94 = Arr(NewObj(2).Put("n", ((V)("Cream Boucl\u00e9"))).Put("c", ((V)("#ece5d6"))).V, NewObj(2).Put("n", ((V)("Oat Boucl\u00e9"))).Put("c", ((V)("#d9cbb0"))).V, NewObj(2).Put("n", ((V)("Sage Boucl\u00e9"))).Put("c", ((V)("#b8c4a8"))).V, NewObj(2).Put("n", ((V)("Taupe Boucl\u00e9"))).Put("c", ((V)("#c2b4a4"))).V);
Set(RD_8, "SET3", NewObj(26).Put("MOV-086", NewObj(3).Put("spec", ((V)("qHolo"))).Put("live", ((V)("Live hologram"))).Put("note", ((V)("A lens stack and three satellite emitters project a spinning planet and a film-strip ring. The platform rocks on four 4DX motion nodes."))).V).Put("MOV-098", NewObj(3).Put("spec", ((V)("reelSculpt"))).Put("live", ((V)("Spinning reels"))).Put("note", ((V)("Two holographic film reels float and spin above a wall emitter, with film running between them."))).V).Put("MOV-081", NewObj(2).Put("s3", ((V)("obsidian"))).Put("live", ((V)("Twinkling stars"))).V).Put("MOV-038", NewObj(2).Put("spec", ((V)("neonShow"))).Put("live", ((V)("Flickering neon"))).V).Put("MOV-095", NewObj(2).Put("s3", ((V)("aurora"))).Put("live", ((V)("Live aurora"))).V).Put("MOV-035", NewObj(2).Put("s3", ((V)("track"))).Put("live", ((V)("Dimming spots"))).V).Put("MOV-090", NewObj(3).Put("spec", ((V)("sphereAudio"))).Put("live", ((V)("Plasma arcs"))).Put("note", ((V)("Three glass spheres float over magnetic bases, with plasma arcs crackling inside."))).V).Put("MOV-093", NewObj(4).Put("spec", ((V)("vipPods"))).Put("colors", LEATHER_93).Put("live", ((V)("Motion sync"))).Put("note", ((V)("Three reclining leather pods on motion actuators, with lit consoles and cup holders between them."))).V).Put("MOV-077", NewObj(1).Put("spec", ((V)("vault"))).V).Put("MOV-068", NewObj(1).Put("spec", ((V)("awardSet"))).V).Put("MOV-063", NewObj(2).Put("spec", ((V)("smartConsole"))).Put("live", ((V)("Chilled"))).V).Put("MOV-087", NewObj(2).Put("spec", ((V)("robButler"))).Put("live", ((V)("Rolls around"))).V).Put("MOV-011", NewObj(1).Put("spec", ((V)("microClean"))).V).Put("MOV-005", NewObj(1).Put("s3", ((V)("concrete"))).V).Put("LIV-107", NewObj(2).Put("spec", ((V)("chester"))).Put("sx", NewObj(2).Put("n", ((V)(3D))).Put("wood", ((V)("#4a2c1a"))).V).V).Put("LIV-110", NewObj(2).Put("spec", ((V)("chester"))).Put("sx", NewObj(2).Put("n", ((V)(4D))).Put("gold", ((V)(1D))).V).V).Put("LIV-108", NewObj(2).Put("spec", ((V)("chester"))).Put("sx", NewObj(3).Put("n", ((V)(3D))).Put("leather", ((V)(1D))).Put("wood", ((V)("#3a2416"))).V).V).Put("LIV-109", NewObj(2).Put("spec", ((V)("chester"))).Put("sx", NewObj(5).Put("n", ((V)(3D))).Put("st", ((V)("channel"))).Put("boucle", ((V)(1D))).Put("plinth", ((V)("#f2efea"))).Put("pil", ((V)("#c9a35a"))).V).V).Put("LIV-066", NewObj(3).Put("spec", ((V)("cloudPit"))).Put("sx", NewObj(1).Put("n", ((V)(5D))).V).Put("colors", BOUC_94).V).Put("LIV-067", NewObj(1).Put("spec", ((V)("library"))).V).Put("LIV-047", NewObj(1).Put("spec", ((V)("archBook"))).V).Put("LIV-075", NewObj(1).Put("spec", ((V)("coneHearth"))).V).Put("LIV-070", NewObj(2).Put("spec", ((V)("shearChair"))).Put("sx", NewObj(0).V).V).Put("LIV-087", NewObj(2).Put("spec", ((V)("archiveWall"))).Put("live", ((V)("Robot arm"))).V).Put("LIV-088", NewObj(2).Put("spec", ((V)("chrono"))).Put("live", ((V)("Levitating"))).V).Put("LIV-048", NewObj(1).Put("spec", ((V)("artBooks"))).V).V);
edit2_95 = GetC(RD_8, "edit", ref _ic[354]);
ADD3_96 = Arr(Arr(((V)(113D)), ((V)(1D)), ((V)("Wall Surface")), ((V)("Matte Black Club Walls")), ((V)("blackWall")), ((V)("A deep matte black wall that makes every light in the room pop."))), Arr(((V)(114D)), ((V)(2D)), ((V)("Floor Surface")), ((V)("Black LED Light-Up Dance Floor")), ((V)("blackLed")), ((V)("A black floor with a light-up LED tile grid set 10 px in from every edge. The tiles cycle through neon colours in a wave."))));
Set(RD_8, "edit", Fn((V _arrowThis3695, int _argc3688, V rows_3694, V _a3691, V _a3692, V _a3693, V[] _rest3689) => {
V R_3696 = default;
R_3696 = InvokeC(Call(edit2_95, V.Undef, rows_3694), "map", ref _ic[359], Fn((V _arrowThis3704, int _argc3697, V r_3703, V _a3700, V _a3701, V _a3702, V[] _rest3698) => {
return (Truthy(GetK(GetC(RD_8, "SET3", ref _ic[357]), GetC(r_3703, "id", ref _ic[358]))) ? Object_assign(NewObj(0).V, r_3703, GetK(GetC(RD_8, "SET3", ref _ic[355]), GetC(r_3703, "id", ref _ic[356]))) : r_3703);
}, 1, "", true));
InvokeC(ADD3_96, "forEach", ref _ic[365], Fn((V _arrowThis3724, int _argc3705, V _a3707, V _a3708, V _a3709, V _a3710, V[] _rest3706) => {
V b_3725 = default;
V num_3713 = default;
V slot_3715 = default;
V slotName_3717 = default;
V name_3719 = default;
V s3_3721 = default;
V note_3723 = default;
{ V _t3711 = ListOf(_a3707);
{ V _t3712 = GetIdx(_t3711, 0D);
num_3713 = _t3712; }
{ V _t3714 = GetIdx(_t3711, 1D);
slot_3715 = _t3714; }
{ V _t3716 = GetIdx(_t3711, 2D);
slotName_3717 = _t3716; }
{ V _t3718 = GetIdx(_t3711, 3D);
name_3719 = _t3718; }
{ V _t3720 = GetIdx(_t3711, 4D);
s3_3721 = _t3720; }
{ V _t3722 = GetIdx(_t3711, 5D);
note_3723 = _t3722; }
}
b_3725 = InvokeC(rows_3694, "find", ref _ic[363], Fn((V _arrowThis3733, int _argc3726, V r_3732, V _a3729, V _a3730, V _a3731, V[] _rest3727) => {
return (((SEqS(GetC(r_3732, "room", ref _ic[360]), "CLB") && SEqN(GetC(r_3732, "tier", ref _ic[361]), 3D)) && SEq(GetC(r_3732, "slot", ref _ic[362]), slot_3715)) ? V.True : V.False);
}, 1, "", true));
if (Truthy(b_3725)) {
InvokeC(R_3696, "push", ref _ic[364], Object_assign(NewObj(0).V, b_3725, NewObj(6).Put("id", ((V)(JsStrBuf.Begin().S("CLB-").V(num_3713).End()))).Put("slotName", slotName_3717).Put("name", name_3719).Put("s3", s3_3721).Put("note", note_3723).Put("add", ((V)(1D))).V, (SEqS(s3_3721, "blackLed") ? NewObj(1).Put("live", ((V)("Live LED"))).V : NewObj(0).V)));
}
return default;
}, 1, "", true));
return R_3696;
return default;
}, 1, "", true));
Object_assign(RD_8, NewObj(2).Put("PLUS3", ((V)(1D))).Put("H3", NewObj(24).Put("rep", rep_38).Put("rng", rng_40).Put("n4", n4_41).Put("P2", P2_42).Put("mtx", mtx_43).Put("plane", plane_44).Put("planeX", planeX_45).Put("planeH", planeH_46).Put("kOf", kOf_47).Put("an", an_51).Put("anS", anS_52).Put("at", at_54).Put("atS", atS_55).Put("BLUR", BLUR_56).Put("bbOf", bbOf_57).Put("tex", tex_59).Put("PATS", PATS_60).Put("mt", mt_33).Put("wd", wd_34).Put("cer", cer_35).Put("fb", fb_36).Put("pt", pt_37).Put("throwP", throwP_68).Put("seatC", seatC_67).V).V);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
