// reno-plus5.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus5_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("play", "");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("(^|\\|)(on|play)$", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("bill", "i");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile("[.@*+]", "");
        // yT (reno-plus5.js:40), called directly
        static double H606(double x_421) { return (57D - (((x_421 + 59D) * 8D) / 118D)); }
        // top (reno-plus5.js:78), called directly
        static double H678(double u_659) { return (-(57D - ((u_659 * 8D) / 118D))); }
        // bot (reno-plus5.js:78), called directly
        static double H679(double u_667) { return (-(37D - ((u_667 * 4D) / 118D))); }
        static readonly IC[] _ic = new IC[366];
        public static void Run()
        {
Call(Named(boot_81 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
V rep_24 = default;
V rng_25 = default;
V n4_26 = default;
V P2_27 = default;
V mtx_28 = default;
V plane_29 = default;
V planeH_30 = default;
V an_31 = default;
V atS_32 = default;
V BLUR_33 = default;
V bbOf_34 = default;
V mt_35 = default;
V wd_36 = default;
V cer_37 = default;
V pt_38 = default;
V N_39 = default;
V em_40 = default;
double PI_41 = 0;
V SA_42 = default;
V CA_43 = default;
V CH_44 = default;
V GOLD_45 = default;
V TI_46 = default;
V CG_47 = default;
V OB_48 = default;
V OB2_49 = default;
V B_50 = default;
V anK_51 = default;
V anD_52 = default;
V atK_53 = default;
V atL_54 = default;
V surf_55 = default;
V isPlay_56 = default;
V isOn_57 = default;
V modeOf_58 = default;
V kts_59 = default;
V pts_60 = default;
V G_61 = default;
V glowL_62 = default;
V polyD_63 = default;
V flash_64 = default;
V plen_65 = default;
V PL_66 = default;
V plOf_67 = default;
V plBB_68 = default;
V PAW_69 = default;
V pawS_70 = default;
V plume_71 = default;
V FGD_72 = default;
V DJV_73 = default;
V draw4_74 = default;
V DJN_75 = default;
V edit4_76 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[0]);
X_9 = GetC(G("window"), "House3D", ref _ic[1]);
if (!(Truthy(((((RD_8 is var _t77 && !Truthy(_t77) ? _t77 : GetC(RD_8, "PLUS4", ref _ic[2])) is var _t78 && !Truthy(_t78) ? _t78 : GetC(RD_8, "H3", ref _ic[3])) is var _t79 && !Truthy(_t79) ? _t79 : X_9) is var _t80 && !Truthy(_t80) ? _t80 : GetC(X_9, "K", ref _ic[4]))))) {
Call(G("setTimeout"), V.Undef, boot_81.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS5", ref _ic[5]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[6]);
{ V _t82 = K_10;
if (_t82.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t82));
{ V _t83 = Get(_t82, "solid");
solid_11 = _t83; }
{ V _t84 = Get(_t82, "box");
box_12 = _t84; }
{ V _t85 = Get(_t82, "cyl");
cyl_13 = _t85; }
{ V _t86 = Get(_t82, "ball");
ball_14 = _t86; }
{ V _t87 = Get(_t82, "slab");
slab_15 = _t87; }
{ V _t88 = Get(_t82, "slabX");
slabX_16 = _t88; }
{ V _t89 = Get(_t82, "arcW");
arcW_17 = _t89; }
{ V _t90 = Get(_t82, "disc");
disc_18 = _t90; }
{ V _t91 = Get(_t82, "prism");
prism_19 = _t91; }
{ V _t92 = Get(_t82, "prismZ");
prismZ_20 = _t92; }
{ V _t93 = Get(_t82, "shade");
shade_21 = _t93; }
{ V _t94 = Get(_t82, "mix");
mix_22 = _t94; }
{ V _t95 = Get(_t82, "f1");
f1_23 = _t95; } }
{ V _t96 = GetC(RD_8, "H3", ref _ic[7]);
if (_t96.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t96));
{ V _t97 = Get(_t96, "rep");
rep_24 = _t97; }
{ V _t98 = Get(_t96, "rng");
rng_25 = _t98; }
{ V _t99 = Get(_t96, "n4");
n4_26 = _t99; }
{ V _t100 = Get(_t96, "P2");
P2_27 = _t100; }
{ V _t101 = Get(_t96, "mtx");
mtx_28 = _t101; }
{ V _t102 = Get(_t96, "plane");
plane_29 = _t102; }
{ V _t103 = Get(_t96, "planeH");
planeH_30 = _t103; }
{ V _t104 = Get(_t96, "an");
an_31 = _t104; }
{ V _t105 = Get(_t96, "atS");
atS_32 = _t105; }
{ V _t106 = Get(_t96, "BLUR");
BLUR_33 = _t106; }
{ V _t107 = Get(_t96, "bbOf");
bbOf_34 = _t107; }
{ V _t108 = Get(_t96, "mt");
mt_35 = _t108; }
{ V _t109 = Get(_t96, "wd");
wd_36 = _t109; }
{ V _t110 = Get(_t96, "cer");
cer_37 = _t110; }
{ V _t111 = Get(_t96, "pt");
pt_38 = _t111; } }
N_39 = GetC(RD_8, "N", ref _ic[8]);
em_40 = GetC(GetC(RD_8, "H", ref _ic[9]), "em", ref _ic[10]);
PI_41 = System.Math.PI;
SA_42 = GetC(X_9, "SA", ref _ic[11]);
CA_43 = GetC(X_9, "CA", ref _ic[12]);
CH_44 = ((V)("#d5dde2"));
GOLD_45 = ((V)("#e2b14a"));
TI_46 = ((V)("#b8bcc4"));
CG_47 = ((V)("#cdb48a"));
OB_48 = ((V)("#141318"));
OB2_49 = ((V)("#211f28"));
B_50 = Fn((V _arrowThis119, int _argc112, V b_118, V _a115, V _a116, V _a117, V[] _rest113) => {
return ((V)((Truthy(b_118) ? JsStrBuf.Begin().S(" begin=\"").V(Call(n4_26, V.Undef, b_118)).S("s\"").End() : "")));
}, 1, "", true);
anK_51 = Fn((V _arrowThis132, int _argc120, V a_126, V v_127, V d_128, V kt_129, V[] _rest121) => {
V b_130 = default;
V dis_131 = default;
b_130 = (_argc120 > 4 ? _rest121[0] : V.Undef);
dis_131 = (_argc120 > 5 ? _rest121[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_126).S("\" values=\"").V(v_127).S("\" keyTimes=\"").V(kt_129).S("\" dur=\"").V(Call(n4_26, V.Undef, d_128)).S("s\"").S((Truthy(dis_131) ? " calcMode=\"discrete\"" : "")).V(Call(B_50, V.Undef, b_130)).S(" repeatCount=\"indefinite\"/>").End()));
}, 6, "", true);
anD_52 = Fn((V _arrowThis143, int _argc133, V a_139, V v_140, V d_141, V b_142, V[] _rest134) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_139).S("\" values=\"").V(v_140).S("\" dur=\"").V(Call(n4_26, V.Undef, d_141)).S("s\" calcMode=\"discrete\"").V(Call(B_50, V.Undef, b_142)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
atK_53 = Fn((V _arrowThis155, int _argc144, V t_150, V v_151, V d_152, V kt_153, V[] _rest145) => {
V b_154 = default;
b_154 = (_argc144 > 4 ? _rest145[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_150).S("\" values=\"").V(v_151).S("\" keyTimes=\"").V(kt_153).S("\" dur=\"").V(Call(n4_26, V.Undef, d_152)).S("s\"").V(Call(B_50, V.Undef, b_154)).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
atL_54 = Fn((V _arrowThis166, int _argc156, V t_162, V v_163, V d_164, V b_165, V[] _rest157) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_162).S("\" values=\"").V(v_163).S("\" dur=\"").V(Call(n4_26, V.Undef, d_164)).S("s\"").V(Call(B_50, V.Undef, b_165)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
surf_55 = Fn((V _arrowThis177, int _argc167, V p_173, V O_174, V U_175, V V_176, V[] _rest168) => {
return Call(mtx_28, V.Undef, Call(p_173, V.Undef, GetIdx(O_174, 0D), GetIdx(O_174, 1D), GetIdx(O_174, 2D)), Call(p_173, V.Undef, Add(GetIdx(O_174, 0D), GetIdx(U_175, 0D)), Add(GetIdx(O_174, 1D), GetIdx(U_175, 1D)), Add(GetIdx(O_174, 2D), GetIdx(U_175, 2D))), Call(p_173, V.Undef, Add(GetIdx(O_174, 0D), GetIdx(V_176, 0D)), Add(GetIdx(O_174, 1D), GetIdx(V_176, 1D)), Add(GetIdx(O_174, 2D), GetIdx(V_176, 2D))));
}, 4, "", true);
isPlay_56 = Fn((V _arrowThis185, int _argc178, V S_184, V _a181, V _a182, V _a183, V[] _rest179) => {
return InvokeC(NewRegExp(RX0, "play", ""), "test", ref _ic[14], (GetC(S_184, "st", ref _ic[13]) is var _t186 && Truthy(_t186) ? _t186 : ((V)(""))));
}, 1, "", true);
isOn_57 = Fn((V _arrowThis194, int _argc187, V S_193, V _a190, V _a191, V _a192, V[] _rest188) => {
return InvokeC(NewRegExp(RX1, "(^|\\|)(on|play)$", ""), "test", ref _ic[16], (GetC(S_193, "st", ref _ic[15]) is var _t195 && Truthy(_t195) ? _t195 : ((V)(""))));
}, 1, "", true);
modeOf_58 = Fn((V _arrowThis203, int _argc196, V S_202, V _a199, V _a200, V _a201, V[] _rest197) => {
return GetIdx(InvokeC((GetC(S_202, "st", ref _ic[17]) is var _t204 && Truthy(_t204) ? _t204 : ((V)(""))), "split", ref _ic[18], ((V)("|"))), 0D);
}, 1, "", true);
kts_59 = Fn((V _arrowThis212, int _argc205, V a_211, V _a208, V _a209, V _a210, V[] _rest206) => {
return InvokeC(InvokeC(a_211, "map", ref _ic[19], n4_26), "join", ref _ic[20], ((V)(";")));
}, 1, "", true);
pts_60 = Fn((V _arrowThis220, int _argc213, V a_219, V _a216, V _a217, V _a218, V[] _rest214) => {
return InvokeC(InvokeC(a_219, "map", ref _ic[21], Fn((V _arrowThis228, int _argc221, V q_227, V _a224, V _a225, V _a226, V[] _rest222) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_227, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_227, 1D))).End()));
}, 1, "", true)), "join", ref _ic[22], ((V)(";")));
}, 1, "", true);
G_61 = Fn((V _arrowThis238, int _argc229, V id_235, V stops_236, V o_237, V _a234, V[] _rest230) => {
return ((V)(JsStrBuf.Begin().S("<").S((Truthy((o_237 is var _t239 && !Truthy(_t239) ? _t239 : GetC(o_237, "r", ref _ic[23]))) ? "radialGradient" : "linearGradient")).S(" id=\"").V(id_235).S("\"").S((Truthy((o_237 is var _t240 && !Truthy(_t240) ? _t240 : GetC(o_237, "a", ref _ic[25]))) ? JsStrBuf.Begin().S(" ").V(GetC(o_237, "a", ref _ic[24])).End() : "")).S(">").V(InvokeC(InvokeC(stops_236, "map", ref _ic[26], Fn((V _arrowThis248, int _argc241, V s_247, V _a244, V _a245, V _a246, V[] _rest242) => {
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(GetIdx(s_247, 0D)).S("\" stop-color=\"").V(GetIdx(s_247, 1D)).S("\"").S((!GetIdx(s_247, 2D).IsNullish ? JsStrBuf.Begin().S(" stop-opacity=\"").V(GetIdx(s_247, 2D)).S("\"").End() : "")).S("/>").End()));
}, 1, "", true)), "join", ref _ic[27], ((V)("")))).S("</").S((Truthy((o_237 is var _t249 && !Truthy(_t249) ? _t249 : GetC(o_237, "r", ref _ic[28]))) ? "radialGradient" : "linearGradient")).S(">").End()));
}, 3, "", true);
glowL_62 = Fn((V _arrowThis260, int _argc250, V d_256, V c_257, V w_258, V f_259, V[] _rest251) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_256).S("\" fill=\"none\" stroke=\"").V(c_257).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_258) * 4.2))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.14\"/><path d=\"").V(d_256).S("\" fill=\"none\" stroke=\"").V(c_257).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_258) * 2.6))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.26\"/><path d=\"").V(d_256).S("\" fill=\"none\" stroke=\"").V(c_257).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, w_258)).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"").V(d_256).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_258) * 0.35))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.85\"/>").End()));
}, 4, "", true);
polyD_63 = Fn((V _arrowThis268, int _argc261, V a_267, V _a264, V _a265, V _a266, V[] _rest262) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(a_267, "map", ref _ic[29], P2_27), "join", ref _ic[30], ((V)("L")))).End()));
}, 1, "", true);
flash_64 = Fn((V _arrowThis279, int _argc269, V fs_275, V lo_276, V hi_277, V w_278, V[] _rest270) => {
V q_280 = default;
q_280 = Arr(Arr(((V)(0D)), lo_276));
InvokeC(InvokeC(InvokeC(fs_275, "slice", ref _ic[33]), "sort", ref _ic[34], Fn((V _arrowThis300, int _argc292, V a_298, V b_299, V _a296, V _a297, V[] _rest293) => {
return ((V)((ToNum(a_298) - ToNum(b_299))));
}, 2, "", true)), "forEach", ref _ic[35], Fn((V _arrowThis288, int _argc281, V f_287, V _a284, V _a285, V _a286, V[] _rest282) => {
double a_289 = 0;
double b_290 = 0;
double c_291 = 0;
a_289 = Max(ToNum(Add(GetIdx(GetIdx(q_280, (ToNum(GetC(q_280, "length", ref _ic[31])) - 1D)), 0D), ((V)(0.002)))), (ToNum(f_287) - 0.003));
b_290 = (a_289 + 0.003);
c_291 = Min(0.998, ToNum(Add(((V)(b_290)), w_278)));
if ((c_291 <= (b_290 + 0.001))) {
return default;
}
InvokeC(q_280, "push", ref _ic[32], Arr(((V)(a_289)), lo_276), Arr(((V)(b_290)), hi_277), Arr(((V)(c_291)), lo_276));
return default;
}, 1, "", true));
InvokeC(q_280, "push", ref _ic[36], Arr(((V)(1D)), lo_276));
return NewObj(2).Put("v", InvokeC(InvokeC(q_280, "map", ref _ic[37], Fn((V _arrowThis308, int _argc301, V x_307, V _a304, V _a305, V _a306, V[] _rest302) => {
return GetIdx(x_307, 1D);
}, 1, "", true)), "join", ref _ic[38], ((V)(";")))).Put("kt", InvokeC(InvokeC(q_280, "map", ref _ic[39], Fn((V _arrowThis316, int _argc309, V x_315, V _a312, V _a313, V _a314, V[] _rest310) => {
return Call(n4_26, V.Undef, GetIdx(x_315, 0D));
}, 1, "", true)), "join", ref _ic[40], ((V)(";")))).V;
return default;
}, 4, "", true);
plen_65 = Fn((V _arrowThis324, int _argc317, V P_323, V _a320, V _a321, V _a322, V[] _rest318) => {
V L_325 = default;
L_325 = Arr(((V)(0D)));
{
double i_326 = 0;
i_326 = 1D;
while (true) {
if (!(Lt(((V)(i_326)), GetC(P_323, "length", ref _ic[41])))) break;
InvokeC(L_325, "push", ref _ic[42], Add(GetIdx(L_325, (i_326 - 1D)), ((V)(Hypot((ToNum(GetIdx(GetIdx(P_323, i_326), 0D)) - ToNum(GetIdx(GetIdx(P_323, (i_326 - 1D)), 0D))), (ToNum(GetIdx(GetIdx(P_323, i_326), 1D)) - ToNum(GetIdx(GetIdx(P_323, (i_326 - 1D)), 1D))))))));
i_326++;
}
}
return InvokeC(L_325, "map", ref _ic[44], Fn((V _arrowThis335, int _argc328, V l_334, V _a331, V _a332, V _a333, V[] _rest329) => {
return ((V)((ToNum(l_334) / ToNum(GetIdx(L_325, (ToNum(GetC(L_325, "length", ref _ic[43])) - 1D))))));
}, 1, "", true));
return default;
}, 1, "", true);
PL_66 = NewObj(4).Put("pinball5", Arr(NewObj(4).Put("x", ((V)(88D))).Put("z", ((V)(2D))).Put("v", ((V)("left"))).Put("a", ((V)("pin"))).V)).Put("danceCab", Arr(NewObj(4).Put("x", ((V)((-42D)))).Put("z", ((V)(62D))).Put("v", ((V)("back"))).Put("a", ((V)("dance"))).V, NewObj(5).Put("x", ((V)(42D))).Put("z", ((V)(62D))).Put("v", ((V)("back"))).Put("a", ((V)("dance"))).Put("d", ((V)(0.5))).V)).Put("glowTable", FnTup((V _arrowThis343, int _argc336, V st_342, V _a339, V _a340, V _a341, V[] _rest337) => {
return (Truthy(InvokeC(NewRegExp(RX2, "bill", "i"), "test", ref _ic[45], st_342)) ? new Tup(NewObj(5).Put("x", ((V)((-106D)))).Put("z", ((V)((-2D)))).Put("v", ((V)("right"))).Put("a", ((V)("watch"))).Put("b", ((V)(1D))).V, NewObj(4).Put("x", ((V)(106D))).Put("z", ((V)(4D))).Put("v", ((V)("left"))).Put("a", ((V)("pool"))).V) : new Tup(NewObj(5).Put("x", ((V)((-106D)))).Put("z", ((V)((-2D)))).Put("v", ((V)("right"))).Put("a", ((V)("hockey"))).Put("b", ((V)(1D))).V, NewObj(5).Put("x", ((V)(106D))).Put("z", ((V)(4D))).Put("v", ((V)("left"))).Put("a", ((V)("hockey"))).Put("d", ((V)(0.5))).V));
}, 1, "glowTable", true)).Put("djBooth", Arr(NewObj(5).Put("x", ((V)(0D))).Put("z", ((V)((-44D)))).Put("v", ((V)("front"))).Put("a", ((V)("dj"))).Put("b", ((V)(1D))).V)).V;
plOf_67 = Fn((V _arrowThis352, int _argc344, V k_350, V st_351, V _a348, V _a349, V[] _rest345) => {
V L_353 = default;
L_353 = GetK(PL_66, k_350);
return (string.Equals(Typeof(L_353), "function") ? Call(L_353, V.Undef, (st_351 is var _t354 && Truthy(_t354) ? _t354 : ((V)("")))) : L_353);
return default;
}, 2, "", true);
plBB_68 = Fn((V _arrowThis363, int _argc355, V p_361, V L_362, V _a359, V _a360, V[] _rest356) => {
return InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(InvokeC(L_362, "map", ref _ic[48], FnTup((V _arrowThis371, int _argc364, V o_370, V _a367, V _a368, V _a369, V[] _rest365) => {
Tup q_372 = default;
q_372 = CallT(p_361, V.Undef, GetC(o_370, "x", ref _ic[46]), ((V)(0D)), GetC(o_370, "z", ref _ic[47]));
return new Tup(Arr(((V)((ToNum(q_372.Get(0)) - 40D))), ((V)((ToNum(q_372.Get(1)) - 74D)))), Arr(Add(q_372.Get(0), ((V)(40D))), Add(q_372.Get(1), ((V)(6D)))));
return default;
}, 1, "", true))).V);
}, 2, "", true);
PAW_69 = ((V)("<radialGradient id=\"pwG\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffd9a8\"/><stop offset=\"0.55\" stop-color=\"#eba45e\"/><stop offset=\"1\" stop-color=\"#b8692c\"/></radialGradient>"));
pawS_70 = Fn((V _arrowThis380, int _argc373, V k_379, V _a376, V _a377, V _a378, V[] _rest374) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_379)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((5.8 * ToNum(k_379)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_379)))))).S("\" fill=\"#000000\" opacity=\"0.2\"/><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((5.4 * ToNum(k_379)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((4.2 * ToNum(k_379)))))).S("\" fill=\"url(#pwG)\" stroke=\"#a35a24\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_379)))))).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-3.1))), ((V)((-2.7)))), Arr(((V)(0D)), ((V)((-3.5)))), Arr(((V)(3.1)), ((V)((-2.7))))), "map", ref _ic[49], Fn((V _arrowThis392, int _argc381, V _a383, V _a384, V _a385, V _a386, V[] _rest382) => {
V x_389 = default;
V y_391 = default;
{ V _t387 = ListOf(_a383);
{ V _t388 = GetIdx(_t387, 0D);
x_389 = _t388; }
{ V _t390 = GetIdx(_t387, 1D);
y_391 = _t390; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(x_389) * ToNum(k_379)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(y_391) * ToNum(k_379)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((1.55 * ToNum(k_379)))))).S("\" fill=\"url(#pwG)\" stroke=\"#a35a24\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.3 * ToNum(k_379)))))).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[50], ((V)("")))).S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-1.4) * ToNum(k_379)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-1.2) * ToNum(k_379)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_379)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(k_379)))))).S("\" fill=\"#ffffff\" opacity=\"0.45\"/>").End()));
}, 1, "", true);
Set(N_39, "pinball5", Fn((V _arrowThis400, int _argc393, V S_399, V _a396, V _a397, V _a398, V[] _rest394) => {
V play_401 = default;
V BODY_402 = default;
V TRIM_403 = default;
V NP_404 = default;
V NC_405 = default;
V NY_406 = default;
double TT_407 = 0;
V yT_408 = default;
V PF_409 = default;
V BUMP_410 = default;
V BALL_411 = default;
V FB_412 = default;
V D_413 = default;
V field_414 = default;
play_401 = Call(isPlay_56, V.Undef, S_399);
BODY_402 = ((V)("#1d1538"));
TRIM_403 = ((V)("#2e2452"));
NP_404 = ((V)("#ff4fb8"));
NC_405 = ((V)("#3ff0ff"));
NY_406 = ((V)("#ffe14f"));
TT_407 = 4.2;
yT_408 = Fn((V _arrowThis422, int _argc415, V x_421, V _a418, V _a419, V _a420, V[] _rest416) => {
return ((V)((57D - ((ToNum(Add(x_421, ((V)(59D)))) * 8D) / 118D))));
}, 1, "", true);
PF_409 = Fn((V _arrowThis430, int _argc423, V p_429, V _a426, V _a427, V _a428, V[] _rest424) => {
return Call(surf_55, V.Undef, p_429, Arr(((V)((-59D))), ((V)(57.3)), ((V)(0D))), Arr(((V)(1D)), ((V)(((-8D) / 118D))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
BUMP_410 = Arr(Arr(((V)(30D)), ((V)((-7D))), ((V)("#ff4f6a"))), Arr(((V)(30D)), ((V)(8D)), ((V)("#ffd84f"))), Arr(((V)(44D)), ((V)(0.5)), ((V)("#3fb8ff"))));
BALL_411 = Arr(Arr(((V)(105D)), ((V)((-4.2)))), Arr(((V)(64D)), ((V)((-13D)))), Arr(((V)(47D)), ((V)((-5.8)))), Arr(((V)(37D)), ((V)(0.6))), Arr(((V)(27D)), ((V)(13.4))), Arr(((V)(17D)), ((V)(3D))), Arr(((V)(36D)), ((V)(15.6))), Arr(((V)(79D)), ((V)(17.4))), Arr(((V)(99.5)), ((V)(6D))), Arr(((V)(58D)), ((V)(9D))), Arr(((V)(26D)), ((V)((-15.4)))), Arr(((V)(14D)), ((V)((-5D)))), Arr(((V)(33D)), ((V)(1.8))), Arr(((V)(74D)), ((V)((-17D)))), Arr(((V)(105D)), ((V)((-4.2)))));
FB_412 = Call(plen_65, V.Undef, BALL_411);
D_413 = NewObj(2).Put("w", ((V)(150D))).Put("d", ((V)(64D))).V;
Set(D_413, "build", Fn((V _arrowThis438, int _argc431, V P_437, V _a434, V _a435, V _a436, V[] _rest432) => {
V o_439 = default;
o_439 = Arr();
InvokeC(Arr(Arr(((V)(50D)), ((V)(33.4))), Arr(((V)((-50D))), ((V)(37.4)))), "forEach", ref _ic[53], Fn((V _arrowThis451, int _argc440, V _a442, V _a443, V _a444, V _a445, V[] _rest441) => {
V x_448 = default;
V h_450 = default;
{ V _t446 = ListOf(_a442);
{ V _t447 = GetIdx(_t446, 0D);
x_448 = _t447; }
{ V _t449 = GetIdx(_t446, 1D);
h_450 = _t449; }
}
return InvokeC(Arr(((V)((-21D))), ((V)(21D))), "forEach", ref _ic[52], Fn((V _arrowThis459, int _argc452, V z_458, V _a455, V _a456, V _a457, V[] _rest453) => {
return InvokeC(o_439, "push", ref _ic[51], Call(cyl_13, V.Undef, x_448, ((V)(0D)), z_458, ((V)(3.6)), ((V)(1.6)), ((V)("#26262c")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_13, V.Undef, x_448, ((V)(1.6)), z_458, ((V)(2D)), ((V)((ToNum(h_450) - 5.2))), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, x_448, ((V)((ToNum(h_450) - 3.8))), z_458, ((V)(6.4)), ((V)(4D)), ((V)(6.4)), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
}, 1, "", true));
InvokeC(o_439, "push", ref _ic[54], Call(prismZ_20, V.Undef, ((V)((-25D))), ((V)(25D)), Arr(Arr(((V)(59D)), ((V)(33D))), Arr(((V)(59D)), ((V)(49D))), Arr(((V)((-59D))), ((V)(57D))), Arr(((V)((-59D))), ((V)(37D)))), BODY_402, Call(pt_38, V.Undef)));
InvokeC(o_439, "push", ref _ic[55], Call(slabX_16, V.Undef, ((V)(59.5)), ((V)(34.5)), ((V)(0D)), ((V)(1.2)), ((V)(11D)), ((V)(24D)), ((V)("#2c2c34")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slabX_16, V.Undef, ((V)(60.2)), ((V)(41.4)), ((V)((-5D))), ((V)(0.5)), ((V)(3D)), ((V)(2.2)), NY_406, Call(em_40, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(slabX_16, V.Undef, ((V)(60.2)), ((V)(41.4)), ((V)(5D)), ((V)(0.5)), ((V)(3D)), ((V)(2.2)), NY_406, Call(em_40, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(slabX_16, V.Undef, ((V)(60.2)), ((V)(36.4)), ((V)(0D)), ((V)(0.5)), ((V)(1.8)), ((V)(12D)), ((V)("#70758a")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
InvokeC(o_439, "push", ref _ic[56], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((-17D))), ((V)(45.6)))).Put("a", ((V)(0.9))).Put("b", ((V)(0.9))).Put("n", ((V)(8D))).Put("rings", Arr(Arr(((V)(59D)), ((V)(0D))), Arr(((V)(64.5)), ((V)(0D))))).Put("col", CH_44).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(66D)), ((V)(45.6)), ((V)((-17D))), ((V)(2.1)), ((V)("#e8343c")), NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V));
InvokeC(o_439, "push", ref _ic[57], Call(disc_18, V.Undef, ((V)(52D)), ((V)(43.2)), ((V)(25D)), ((V)(1.9)), ((V)(1.3)), NP_404, Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
InvokeC(o_439, "push", ref _ic[58], Call(box_12, V.Undef, ((V)((-55.6))), ((V)(55.4)), ((V)(0D)), ((V)(8D)), ((V)(3.4)), ((V)(48D)), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((-56D))), ((V)(58.6)), ((V)(0D)), ((V)(10D)), ((V)(50D)), ((V)(54D)), BODY_402, Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)((-56D))), ((V)(108.6)), ((V)(0D)), ((V)(11.4)), ((V)(2.6)), ((V)(55.4)), TRIM_403, Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
return o_439;
return default;
}, 1, "", true));
field_414 = Fn((V _arrowThis467, int _argc460, V p_466, V _a463, V _a464, V _a465, V[] _rest461) => {
JsStrBuf f_468 = null;
V flip_469 = default;
f_468 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(PF_409, V.Undef, p_466)).S("\"><g clip-path=\"url(#pbClip)\">").End());
f_468.S("<rect x=\"8\" y=\"-23.4\" width=\"107.5\" height=\"46.8\" fill=\"url(#pbF)\"/><circle cx=\"62\" cy=\"0\" r=\"36\" fill=\"url(#pbGl)\"/>");
f_468.V(InvokeC(Call(rep_24, V.Undef, ((V)(12D)), Fn((V _arrowThis477, int _argc470, V i_476, V _a473, V _a474, V _a475, V[] _rest471) => {
double a_478 = 0;
a_478 = ((ToNum(i_476) * PI_41) / 6D);
return ((V)(JsStrBuf.Begin().S("<path d=\"M62 0L").V(Call(f1_23, V.Undef, ((V)((62D + (FdLibm.Cos((a_478 - 0.09)) * 60D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin((a_478 - 0.09)) * 60D))))).S("L").V(Call(f1_23, V.Undef, ((V)((62D + (FdLibm.Cos((a_478 + 0.09)) * 60D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin((a_478 + 0.09)) * 60D))))).S("Z\" fill=\"#ffffff\" opacity=\"0.06\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[59], ((V)(""))));
f_468.V(InvokeC(Call(rep_24, V.Undef, ((V)(26D)), Fn((V _arrowThis486, int _argc479, V i_485, V _a482, V _a483, V _a484, V[] _rest480) => {
V R2_487 = default;
R2_487 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("pbs").V(i_485).End())));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((10D + (ToNum(Call(R2_487, V.Undef)) * 100D)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-22D) + (ToNum(Call(R2_487, V.Undef)) * 44D)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.25 + (ToNum(Call(R2_487, V.Undef)) * 0.4)))))).S("\" fill=\"#ffffff\" opacity=\"0.6\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[60], ((V)("")))).S("</g>");
f_468.S("<path d=\"M40 -23 Q11 -23 11 0 Q11 23 40 23\" fill=\"none\" stroke=\"#d5dde2\" stroke-width=\"1.3\"/><path d=\"M24 -18.6H110\" stroke=\"#d5dde2\" stroke-width=\"1\"/>");
InvokeC(Arr(((V)((-10D))), ((V)((-2D))), ((V)(6D)), ((V)(14D))), "forEach", ref _ic[61], Fn((V _arrowThis495, int _argc488, V b_494, V _a491, V _a492, V _a493, V[] _rest489) => {
return ((V)(f_468.S("<path d=\"M15 ").V(b_494).S("H23\" stroke=\"#d5dde2\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>").Str));
}, 1, "", true));
InvokeC(Arr(((V)((-6D))), ((V)(2D)), ((V)(10D))), "forEach", ref _ic[62], Fn((V _arrowThis504, int _argc496, V b_502, V i_503, V _a500, V _a501, V[] _rest497) => {
return ((V)(f_468.S("<circle cx=\"19\" cy=\"").V(b_502).S("\" r=\"1.4\" fill=\"").V(NY_406).S("\">").V(Call(anD_52, V.Undef, ((V)("opacity")), ((V)((SEqN(i_503, 0D) ? "1;0.25;0.25" : (SEqN(i_503, 1D) ? "0.25;1;0.25" : "0.25;0.25;1")))), ((V)((Truthy(play_401) ? 0.6 : 1.5))))).S("</circle>").Str));
}, 2, "", true));
Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis512, int _argc505, V i_511, V _a508, V _a509, V _a510, V[] _rest506) => {
return ((V)(f_468.S("<path d=\"M").N((60D + (ToNum(i_511) * 6D))).S(" 0l4.2 -2.8v5.6Z\" fill=\"").V(GetK(Arr(NP_404, NC_405, NY_406, ((V)("#7dff6a"))), i_511)).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\">").V(Call(anD_52, V.Undef, ((V)("opacity")), InvokeC(Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis520, int _argc513, V j_519, V _a516, V _a517, V _a518, V[] _rest514) => {
return ((V)((SEqN(j_519, (3D - ToNum(i_511))) ? 1D : 0.22)));
}, 1, "", true)), "join", ref _ic[63], ((V)(";"))), ((V)((Truthy(play_401) ? 0.5 : 1.4))))).S("</path>").Str));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(72D)), ((V)(12D))), Arr(((V)(72D)), ((V)((-12D))))), "forEach", ref _ic[64], Fn((V _arrowThis533, int _argc521, V _a523, V i_527, V _a525, V _a526, V[] _rest522) => {
V a_530 = default;
V b_532 = default;
{ V _t528 = ListOf(_a523);
{ V _t529 = GetIdx(_t528, 0D);
a_530 = _t529; }
{ V _t531 = GetIdx(_t528, 1D);
b_532 = _t531; }
}
return ((V)(f_468.S("<path d=\"M").V(a_530).S(" ").N((ToNum(b_532) - 3D)).S("l0.9 2.1 2.2 0.2-1.7 1.4 0.6 2.2-2-1.2-2 1.2 0.6-2.2-1.7-1.4 2.2-0.2z\" fill=\"").V((Truthy(i_527) ? NC_405 : NP_404)).S("\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.1)), ((V)(((-ToNum(i_527)) * 0.5))))).S("</path>").Str));
}, 2, "", true));
InvokeC(BUMP_410, "forEach", ref _ic[69], Fn((V _arrowThis548, int _argc534, V _a536, V j_540, V _a538, V _a539, V[] _rest535) => {
V hits_549 = default;
V F_550 = default;
V a_543 = default;
V b_545 = default;
V c_547 = default;
{ V _t541 = ListOf(_a536);
{ V _t542 = GetIdx(_t541, 0D);
a_543 = _t542; }
{ V _t544 = GetIdx(_t541, 1D);
b_545 = _t544; }
{ V _t546 = GetIdx(_t541, 2D);
c_547 = _t546; }
}
hits_549 = InvokeC(InvokeC(BALL_411, "map", ref _ic[65], Fn((V _arrowThis567, int _argc559, V q_565, V i_566, V _a563, V _a564, V[] _rest560) => {
return ((Hypot((ToNum(GetIdx(q_565, 0D)) - ToNum(a_543)), (ToNum(GetIdx(q_565, 1D)) - ToNum(b_545))) < 9.5) ? GetK(FB_412, i_566) : ((V)((-1D))));
}, 2, "", true)), "filter", ref _ic[66], Fn((V _arrowThis558, int _argc551, V x_557, V _a554, V _a555, V _a556, V[] _rest552) => {
return (GeN(x_557, 0D) ? V.True : V.False);
}, 1, "", true));
F_550 = Call(flash_64, V.Undef, hits_549, ((V)(0.15)), ((V)(1D)), ((V)(0.08)));
f_468.S("<circle cx=\"").V(a_543).S("\" cy=\"").V(b_545).S("\" r=\"7.4\" fill=\"").V(c_547).S("\" opacity=\"0.15\">").V((Truthy(play_401) ? Call(anK_51, V.Undef, ((V)("opacity")), GetC(F_550, "v", ref _ic[67]), ((V)(TT_407)), GetC(F_550, "kt", ref _ic[68])) : Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.1;0.35;0.1")), ((V)(1.6)), ((V)(((-ToNum(j_540)) * 0.5)))))).S("</circle>").S("<circle cx=\"").V(Add(a_543, ((V)(0.6)))).S("\" cy=\"").V(Add(b_545, ((V)(0.6)))).S("\" r=\"5\" fill=\"#000000\" opacity=\"0.35\"/><circle cx=\"").V(a_543).S("\" cy=\"").V(b_545).S("\" r=\"4.7\" fill=\"#f2f2f6\" stroke=\"#8a8fa0\" stroke-width=\"0.4\"/><circle cx=\"").V(a_543).S("\" cy=\"").V(b_545).S("\" r=\"3.4\" fill=\"").V(c_547).S("\" stroke=\"").V(Call(shade_21, V.Undef, c_547, ((V)(0.6)))).S("\" stroke-width=\"0.4\"/><circle cx=\"").N((ToNum(a_543) - 1D)).S("\" cy=\"").N((ToNum(b_545) - 1D)).S("\" r=\"1.1\" fill=\"#ffffff\" opacity=\"0.75\"/>");
return default;
}, 2, "", true));
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _ic[70], Fn((V _arrowThis575, int _argc568, V sg_574, V _a571, V _a572, V _a573, V[] _rest569) => {
f_468.S("<path d=\"M80 ").N((19.5 * ToNum(sg_574))).S("L94 ").N((13D * ToNum(sg_574))).S("L82 ").N((13.4 * ToNum(sg_574))).S("Z\" fill=\"").V((GtN(sg_574, 0D) ? NP_404 : NC_405)).S("\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linejoin=\"round\"/><path d=\"M84 ").N((GtN(sg_574, 0D) ? 22D : (-18D))).S("L96.6 ").N((16.4 * ToNum(sg_574))).S("\" stroke=\"#d5dde2\" stroke-width=\"1.1\" stroke-linecap=\"round\"/>");
return default;
}, 1, "", true));
f_468.S("<path d=\"M108 -18.6H115.5V23.4H108Z\" fill=\"#241a48\"/><path d=\"M108 -18.6V-6L103 -2.6M108 23.4V8L103 4.4\" fill=\"none\" stroke=\"#d5dde2\" stroke-width=\"0.8\"/>");
flip_469 = Fn((V _arrowThis587, int _argc576, V px_582, V pz_583, V rest_584, V up_585, V[] _rest577) => {
V F_588 = default;
V fs_586 = default;
fs_586 = (_argc576 > 4 ? _rest577[0] : V.Undef);
F_588 = Call(flash_64, V.Undef, fs_586, rest_584, up_585, ((V)(0.06)));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(px_582).S(" ").V(pz_583).S(")\"><g transform=\"rotate(").V(rest_584).S(")\">").S((Truthy(play_401) ? JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"").V(GetC(F_588, "v", ref _ic[71])).S("\" keyTimes=\"").V(GetC(F_588, "kt", ref _ic[72])).S("\" dur=\"").N(TT_407).S("s\" repeatCount=\"indefinite\"/>").End() : "")).S("<path d=\"M0.4 -1.9A2.3 2.3 0 0 0 0.4 2.7L12 1.7A1.1 1.1 0 0 0 12 -0.5Z\" fill=\"#000000\" opacity=\"0.3\"/><path d=\"M0 -2.3A2.3 2.3 0 0 0 0 2.3L11.6 1.1A1.1 1.1 0 0 0 11.6 -1.1Z\" fill=\"#f6f6f2\" stroke=\"").V(NP_404).S("\" stroke-width=\"0.7\"/><circle r=\"0.9\" fill=\"#c9ccd6\"/></g></g>").End()));
return default;
}, 5, "", true);
f_468.V(Add(Call(flip_469, V.Undef, ((V)(96D)), ((V)(15D)), ((V)((-51D))), ((V)((-93D))), Arr(GetIdx(FB_412, 8D))), Call(flip_469, V.Undef, ((V)(96D)), ((V)((-15D))), ((V)(51D)), ((V)(93D)), Arr(((V)(0.001))))));
f_468.S((Truthy(play_401) ? JsStrBuf.Begin().S("<circle r=\"1.9\" fill=\"url(#pbBl)\" stroke=\"#6a6f80\" stroke-width=\"0.2\"><animateMotion dur=\"").N(TT_407).S("s\" repeatCount=\"indefinite\" path=\"").V(Call(polyD_63, V.Undef, BALL_411)).S("\"/></circle>").End() : "<circle cx=\"111.5\" cy=\"-21\" r=\"1.9\" fill=\"url(#pbBl)\" stroke=\"#6a6f80\" stroke-width=\"0.2\"/>"));
return ((V)(string.Concat(f_468.Str, "</g>")));
return default;
}, 1, "", true);
Set(D_413, "layers", Arr(NewObj(2).Put("build", FnTup((V _arrowThis596, int _argc589, V P_595, V _a592, V _a593, V _a594, V[] _rest590) => {
V rl_597 = default;
rl_597 = Fn((V _arrowThis605, int _argc598, V z0_604, V _a601, V _a602, V _a603, V[] _rest599) => {
return Call(prismZ_20, V.Undef, z0_604, Add(z0_604, ((V)(2.6))), Arr(Arr(((V)(59.2)), ((V)(48.6))), Arr(((V)(59.2)), ((V)(51.4))), Arr(((V)((-51D))), ((V)((H606((-51D)) + 2.6)))), Arr(((V)((-51D))), ((V)((H606((-51D)) - 0.4))))), CH_44, Call(mt_35, V.Undef, NewObj(1).Put("shine", ((V)(1D))).V));
}, 1, "", true);
return new Tup(Call(rl_597, V.Undef, ((V)(22.8))), Call(rl_597, V.Undef, ((V)((-25.4)))), Call(box_12, V.Undef, ((V)(57D)), ((V)(48.4)), ((V)(0D)), ((V)(4.6)), ((V)(3.4)), ((V)(52.4)), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(1.4))).Put("shine", ((V)(1D))).V)));
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis615, int _argc607, V p_613, V s_614, V _a611, V _a612, V[] _rest608) => {
return Add(Call(field_414, V.Undef, p_613), s_614);
}, 2, "wrap", true)).V));
Set(D_413, "fx", Fn((V _arrowThis623, int _argc616, V c_622, V _a619, V _a620, V _a621, V[] _rest617) => {
V p_624 = default;
V k_625 = default;
JsStrBuf f_626 = null;
V FF_627 = default;
double ZS_628 = 0;
V BGV_629 = default;
V SD_630 = default;
V top_631 = default;
V bot_632 = default;
V band_633 = default;
V BG_634 = default;
JsStrBuf bg_635 = null;
V dmd_636 = default;
Tup fl_637 = default;
V un_638 = default;
V defs_639 = default;
p_624 = GetC(c_622, "p", ref _ic[73]);
k_625 = GetC(c_622, "k", ref _ic[74]);
f_626 = new JsStrBuf("");
f_626.S("<g transform=\"").V(Call(PF_409, V.Undef, p_624)).S("\"><rect x=\"8\" y=\"-23\" width=\"107.5\" height=\"46\" fill=\"url(#pbGlass)\"/><path d=\"M14 -21L40 21\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"0.25\"/></g>");
FF_627 = Fn((V _arrowThis649, int _argc640, V O_646, V U_647, V V_648, V _a645, V[] _rest641) => {
Tup a_650 = default;
Tup b_651 = default;
Tup c2_652 = default;
a_650 = CallT(p_624, V.Undef, GetIdx(O_646, 0D), GetIdx(O_646, 1D), GetIdx(O_646, 2D));
b_651 = CallT(p_624, V.Undef, Add(GetIdx(O_646, 0D), GetIdx(U_647, 0D)), Add(GetIdx(O_646, 1D), GetIdx(U_647, 1D)), Add(GetIdx(O_646, 2D), GetIdx(U_647, 2D)));
c2_652 = CallT(p_624, V.Undef, Add(GetIdx(O_646, 0D), GetIdx(V_648, 0D)), Add(GetIdx(O_646, 1D), GetIdx(V_648, 1D)), Add(GetIdx(O_646, 2D), GetIdx(V_648, 2D)));
return (((((ToNum(b_651.Get(0)) - ToNum(a_650.Get(0))) * (ToNum(c2_652.Get(1)) - ToNum(a_650.Get(1)))) - ((ToNum(b_651.Get(1)) - ToNum(a_650.Get(1))) * (ToNum(c2_652.Get(0)) - ToNum(a_650.Get(0))))) > 0D) ? V.True : V.False);
return default;
}, 3, "", true);
ZS_628 = (Truthy(Call(FF_627, V.Undef, Arr(((V)((-59D))), ((V)(0D)), ((V)(25.4))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))) ? 25.4 : (-25.4));
BGV_629 = Call(FF_627, V.Undef, Arr(((V)((-50.8))), ((V)(108.2)), ((V)(25.6))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
Set(c_622, "pbZ", ((V)(ZS_628)));
Set(c_622, "pbBG", BGV_629);
SD_630 = Call(surf_55, V.Undef, p_624, Arr(((V)((-59D))), ((V)(0D)), ((V)(ZS_628))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
top_631 = Fn((V _arrowThis660, int _argc653, V u_659, V _a656, V _a657, V _a658, V[] _rest654) => {
return ((V)((-(57D - ((ToNum(u_659) * 8D) / 118D)))));
}, 1, "", true);
bot_632 = Fn((V _arrowThis668, int _argc661, V u_667, V _a664, V _a665, V _a666, V[] _rest662) => {
return ((V)((-(37D - ((ToNum(u_667) * 4D) / 118D)))));
}, 1, "", true);
band_633 = Fn((V _arrowThis677, int _argc669, V a_675, V b_676, V _a673, V _a674, V[] _rest670) => {
return ((V)(JsStrBuf.Begin().S("M0 ").V(Call(f1_23, V.Undef, Add(((V)(H678(0D))), a_675))).S("L118 ").V(Call(f1_23, V.Undef, Add(((V)(H678(118D))), a_675))).S("L118 ").V(Call(f1_23, V.Undef, Add(((V)(H678(118D))), b_676))).S("L0 ").V(Call(f1_23, V.Undef, Add(((V)(H678(0D))), b_676))).S("Z").End()));
}, 2, "", true);
f_626.S("<g transform=\"").V(SD_630).S("\"><path d=\"").V(Call(band_633, V.Undef, ((V)(2.6)), ((V)(5.4)))).S("\" fill=\"").V(NP_404).S("\">").V((Truthy(play_401) ? Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.55;1")), ((V)(0.8))) : ((V)("")))).S("</path><path d=\"").V(Call(band_633, V.Undef, ((V)(6.6)), ((V)(7.8)))).S("\" fill=\"").V(NC_405).S("\">").V((Truthy(play_401) ? Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.55")), ((V)(0.8))) : ((V)("")))).S("</path>").S("<path d=\"M28 -48l2.4 5.6 6 0.5-4.6 3.9 1.4 5.9-5.2-3.2-5.2 3.2 1.4-5.9-4.6-3.9 6-0.5z\" fill=\"").V(NY_406).S("\" stroke=\"#ffffff\" stroke-width=\"0.5\"/><path d=\"M60 -46l-6 7h4l-3 6 8-8h-4l3-5z\" fill=\"").V(NC_405).S("\"/><circle cx=\"84\" cy=\"-43\" r=\"1.3\" fill=\"#ffffff\" opacity=\"0.7\"/><circle cx=\"96\" cy=\"-40\" r=\"0.9\" fill=\"#ffffff\" opacity=\"0.6\"/>").S("<path d=\"M0 ").V(Call(f1_23, V.Undef, ((V)(H678(0D))))).S("L118 ").V(Call(f1_23, V.Undef, ((V)(H678(118D))))).S("L118 ").V(Call(f1_23, V.Undef, ((V)(H679(118D))))).S("L0 ").V(Call(f1_23, V.Undef, ((V)(H679(0D))))).S("Z\" fill=\"url(#pbSide)\"/></g>");
BG_634 = Call(surf_55, V.Undef, p_624, Arr(((V)((-50.8))), ((V)(108.2)), ((V)(25.6))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
bg_635 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"1.5\" y=\"1.5\" width=\"48.2\" height=\"32\" rx=\"1.5\" fill=\"url(#pbBG)\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(18D)), Fn((V _arrowThis687, int _argc680, V i_686, V _a683, V _a684, V _a685, V[] _rest681) => {
V R2_688 = default;
R2_688 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("bgs").V(i_686).End())));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((3D + (ToNum(Call(R2_688, V.Undef)) * 45D)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((3D + (ToNum(Call(R2_688, V.Undef)) * 28D)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.2 + (ToNum(Call(R2_688, V.Undef)) * 0.4)))))).S("\" fill=\"#ffffff\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), Call(n4_26, V.Undef, ((V)((1D + (ToNum(Call(R2_688, V.Undef)) * 2D))))), ((V)(((-ToNum(Call(R2_688, V.Undef))) * 2D))))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _ic[75], ((V)("")))).End());
bg_635.S("<circle cx=\"39\" cy=\"10\" r=\"5.6\" fill=\"url(#pbPl)\"/><ellipse cx=\"39\" cy=\"10.6\" rx=\"9\" ry=\"2\" fill=\"none\" stroke=\"").V(NY_406).S("\" stroke-width=\"0.7\" transform=\"rotate(-14 39 10.6)\"/><path d=\"M9 6l-3 6h3l-2 5 6-7h-3l2-4z\" fill=\"").V(NY_406).S("\"/>");
bg_635.S("<text x=\"25.6\" y=\"25.4\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"8.2\" fill=\"").V(NP_404).S("\" filter=\"url(#pbBl2)\" opacity=\"0.9\">STAR BALL").V((Truthy(play_401) ? Call(anD_52, V.Undef, ((V)("opacity")), ((V)("0.9;0.4")), ((V)(0.5))) : ((V)("")))).S("</text><text x=\"25.6\" y=\"25.4\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"8.2\" fill=\"#ffffff\" stroke=\"").V(NP_404).S("\" stroke-width=\"0.45\">STAR BALL</text>");
bg_635.S("<rect x=\"5\" y=\"36\" width=\"41.4\" height=\"10.6\" rx=\"0.8\" fill=\"#140900\" stroke=\"#3a2a10\" stroke-width=\"0.5\"/>");
dmd_636 = Fn((V _arrowThis697, int _argc689, V t_695, V op_696, V _a693, V _a694, V[] _rest690) => {
return ((V)(JsStrBuf.Begin().S("<text x=\"25.7\" y=\"43.6\" text-anchor=\"middle\" font-family=\"Courier New, monospace\" font-weight=\"700\" font-size=\"5.4\" fill=\"#ff9a2e\" opacity=\"").V(op_696).S("\">").V(t_695).End()));
}, 2, "", true);
if (Truthy(play_401)) {
V SC_698 = default;
V nS_699 = default;
SC_698 = Arr(((V)("1,284,500")), ((V)("1,302,750")), ((V)("1,327,000")), ((V)("1,358,250")), ((V)("JACKPOT!")));
nS_699 = GetC(SC_698, "length", ref _ic[76]);
InvokeC(SC_698, "forEach", ref _ic[78], Fn((V _arrowThis708, int _argc700, V t_706, V i_707, V _a704, V _a705, V[] _rest701) => {
return ((V)(bg_635.V(Add(Call(dmd_636, V.Undef, t_706, ((V)((Truthy(i_707) ? 0D : 1D)))), Call(anD_52, V.Undef, ((V)("opacity")), InvokeC(Call(rep_24, V.Undef, nS_699, Fn((V _arrowThis716, int _argc709, V j_715, V _a712, V _a713, V _a714, V[] _rest710) => {
return ((V)((SEq(j_715, i_707) ? 1D : 0D)));
}, 1, "", true)), "join", ref _ic[77], ((V)(";"))), ((V)((ToNum(nS_699) * 0.84)))))).S("</text>").Str));
}, 2, "", true));
} else {
InvokeC(Arr(((V)("PRESS START")), ((V)("HI 9,870,120"))), "forEach", ref _ic[79], Fn((V _arrowThis725, int _argc717, V t_723, V i_724, V _a721, V _a722, V[] _rest718) => {
return ((V)(bg_635.V(Add(Call(dmd_636, V.Undef, t_723, ((V)((Truthy(i_724) ? 0D : 1D)))), Call(anD_52, V.Undef, ((V)("opacity")), ((V)((Truthy(i_724) ? "0;1" : "1;0"))), ((V)(3.2))))).S("</text>").Str));
}, 2, "", true));
}
bg_635.S("<rect x=\"5\" y=\"36\" width=\"41.4\" height=\"10.6\" fill=\"url(#pbDot)\"/>");
if (Truthy(BGV_629)) {
f_626.S("<g transform=\"").V(BG_634).S("\">").S(bg_635.Str).S("<rect x=\"1.5\" y=\"1.5\" width=\"48.2\" height=\"32\" rx=\"1.5\" fill=\"url(#pbGlass)\"/></g>");
}
InvokeC(Arr(((V)((-27.4))), ((V)(27.4))), "forEach", ref _ic[80], Fn((V _arrowThis734, int _argc726, V z_732, V i_733, V _a730, V _a731, V[] _rest727) => {
V a_735 = default;
V b_736 = default;
a_735 = Call(p_624, V.Undef, ((V)((-51D))), ((V)(59D)), z_732);
b_736 = Call(p_624, V.Undef, ((V)((-51D))), ((V)(108D)), z_732);
f_626.S("<g>").V((Truthy(play_401) ? Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.55;1")), ((V)(0.6)), ((V)(((-ToNum(i_733)) * 0.3)))) : ((V)("")))).V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, a_735)).S("L").V(Call(P2_27, V.Undef, b_736)).End())), (Truthy(i_733) ? NC_405 : NP_404), ((V)((1.1 * ToNum(k_625)))), ((V)("pbBl2")))).S("</g>");
return default;
}, 2, "", true));
{
V a_737 = default;
V b_738 = default;
a_737 = Call(p_624, V.Undef, ((V)((-51D))), ((V)(110.6)), ((V)((-27.4))));
b_738 = Call(p_624, V.Undef, ((V)((-51D))), ((V)(110.6)), ((V)(27.4)));
f_626.V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, a_737)).S("L").V(Call(P2_27, V.Undef, b_738)).End())), NY_406, ((V)((1D * ToNum(k_625)))), ((V)("pbBl2"))));
}
fl_637 = CallT(p_624, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_638 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_637.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_637.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((80D * ToNum(k_625)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((80D * ToNum(k_625)) * ToNum(SA_42)) * 0.55))))).S("\" fill=\"").V(NP_404).S("\" opacity=\"").N((Truthy(play_401) ? 0.24 : 0.12)).S("\" filter=\"url(#pbBl2)\">").V((Truthy(play_401) ? Call(an_31, V.Undef, ((V)("fill")), ((V)(JsStrBuf.Begin().V(NP_404).S(";").V(NC_405).S(";").V(NP_404).End())), ((V)(1.6))) : ((V)("")))).S("</ellipse>").End()));
defs_639 = ((V)(JsStrBuf.Begin().V(Add(PAW_69, Call(BLUR_33, V.Undef, ((V)("pbBl2")), ((V)(1.2))))).S("<clipPath id=\"pbClip\"><rect x=\"8\" y=\"-23.4\" width=\"107.5\" height=\"46.8\"/></clipPath>").V(Call(G_61, V.Undef, ((V)("pbF")), Arr(Arr(((V)(0D)), ((V)("#1a0f4a"))), Arr(((V)(0.55)), ((V)("#3a1678"))), Arr(((V)(1D)), ((V)("#121a52")))))).V(Call(G_61, V.Undef, ((V)("pbGl")), Arr(Arr(((V)(0D)), ((V)("#ff4fb8")), ((V)(0.45))), Arr(((V)(1D)), ((V)("#ff4fb8")), ((V)(0D)))), NewObj(1).Put("r", ((V)(1D))).V)).V(Call(G_61, V.Undef, ((V)("pbBl")), Arr(Arr(((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0.5)), ((V)("#c9ccd6"))), Arr(((V)(1D)), ((V)("#5a5f70")))), NewObj(2).Put("r", ((V)(1D))).Put("a", ((V)("cx=\"35%\" cy=\"30%\" r=\"70%\""))).V)).V(Call(G_61, V.Undef, ((V)("pbGlass")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.42)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.48)), ((V)("#ffffff")), ((V)(0.3))), Arr(((V)(0.56)), ((V)("#ffffff")), ((V)(0.05))), Arr(((V)(0.62)), ((V)("#ffffff")), ((V)(0.18))), Arr(((V)(0.68)), ((V)("#ffffff")), ((V)(0D)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))).V)).V(Call(G_61, V.Undef, ((V)("pbBG")), Arr(Arr(((V)(0D)), ((V)("#2a0a5a"))), Arr(((V)(0.6)), ((V)("#8a1a8a"))), Arr(((V)(1D)), ((V)("#ff6a3c")))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))).V)).V(Call(G_61, V.Undef, ((V)("pbPl")), Arr(Arr(((V)(0D)), ((V)("#9fe8ff"))), Arr(((V)(1D)), ((V)("#2a5aa8")))), NewObj(2).Put("r", ((V)(1D))).Put("a", ((V)("cx=\"35%\" cy=\"30%\" r=\"75%\""))).V)).V(Call(G_61, V.Undef, ((V)("pbSide")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.16))), Arr(((V)(0.4)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.25)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))).V)).S("<pattern id=\"pbDot\" width=\"0.9\" height=\"0.9\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0H0.9V0.9\" fill=\"none\" stroke=\"#140900\" stroke-width=\"0.28\"/></pattern>").End()));
return NewObj(4).Put("defs", defs_639).Put("under", un_638).Put("front", ((V)(f_626.Str))).Put("bb", Call(bbOf_34, V.Undef, InvokeC(Arr(Call(p_624, V.Undef, ((V)((-62D))), ((V)(113D)), ((V)((-28D)))), Call(p_624, V.Undef, ((V)((-62D))), ((V)(113D)), ((V)(28D))), Call(p_624, V.Undef, ((V)(66D)), ((V)(0D)), ((V)(26D))), Call(p_624, V.Undef, ((V)(66D)), ((V)(0D)), ((V)((-26D)))), Call(p_624, V.Undef, ((V)((-62D))), ((V)(0D)), ((V)(26D)))), "concat", ref _ic[82], Call(plBB_68, V.Undef, p_624, GetC(PL_66, "pinball5", ref _ic[81]))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_413;
return default;
}, 1, "", true));
Set(N_39, "danceCab", Fn((V _arrowThis746, int _argc739, V S_745, V _a742, V _a743, V _a744, V[] _rest740) => {
V play_747 = default;
V BODY_748 = default;
V WING_749 = default;
V NC_750 = default;
V NP_751 = default;
V NY_752 = default;
double BEAT_753 = 0;
double CYC_754 = 0;
V CAB_755 = default;
V WG_756 = default;
V PADX_757 = default;
double PZ_758 = 0;
double CELL_759 = 0;
V DIRC_760 = default;
V ROT_761 = default;
V STEPS_762 = default;
V ARW_763 = default;
V CELLS_764 = default;
V D_765 = default;
play_747 = Call(isPlay_56, V.Undef, S_745);
BODY_748 = ((V)("#20232c"));
WING_749 = ((V)("#c9d0d8"));
NC_750 = ((V)("#3ff0ff"));
NP_751 = ((V)("#ff4fb8"));
NY_752 = ((V)("#ffe14f"));
BEAT_753 = 0.36;
CYC_754 = (BEAT_753 * 8D);
CAB_755 = Arr(Arr(((V)((-30D))), ((V)(0D))), Arr(((V)(12D)), ((V)(0D))), Arr(((V)(12D)), ((V)(50D))), Arr(((V)(0D)), ((V)(116D))), Arr(((V)(10D)), ((V)(122D))), Arr(((V)(10D)), ((V)(150D))), Arr(((V)((-30D))), ((V)(150D))));
WG_756 = Arr(Arr(((V)((-32D))), ((V)(0D))), Arr(((V)(16D)), ((V)(0D))), Arr(((V)(16D)), ((V)(52D))), Arr(((V)(4D)), ((V)(116D))), Arr(((V)(14D)), ((V)(121D))), Arr(((V)(14D)), ((V)(152D))), Arr(((V)((-32D))), ((V)(152D))));
PADX_757 = Arr(((V)((-42D))), ((V)(42D)));
PZ_758 = 62D;
CELL_759 = 22D;
DIRC_760 = Arr(((V)("#ff5fc8")), ((V)("#5fb0ff")), ((V)("#5fffb8")), ((V)("#ffd85f")));
ROT_761 = Arr(((V)((-90D))), ((V)(180D)), ((V)(0D)), ((V)(90D)));
STEPS_762 = Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(2D)), ((V)(1D)), ((V)(0D)), ((V)(3D))), Arr(((V)(3D)), ((V)(2D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(0D))));
ARW_763 = ((V)("M0 -2.8L2.8 0H1.2V2.8H-1.2V0H-2.8Z"));
CELLS_764 = Arr(Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(1D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(2D))), Arr(((V)(1D)), ((V)(0D)), ((V)(3D))));
D_765 = NewObj(2).Put("w", ((V)(176D))).Put("d", ((V)(140D))).V;
Set(D_765, "build", Fn((V _arrowThis773, int _argc766, V P_772, V _a769, V _a770, V _a771, V[] _rest767) => {
V o_774 = default;
o_774 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(178D)), ((V)(5D)), ((V)(80D)), ((V)("#2a2c34")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(0.6)), ((V)(100.4)), ((V)(176D)), ((V)(3D)), ((V)(0.6)), NC_750, Call(em_40, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(PADX_757, "forEach", ref _ic[85], Fn((V _arrowThis782, int _argc775, V px_781, V _a778, V _a779, V _a780, V[] _rest776) => {
InvokeC(o_774, "push", ref _ic[83], Call(box_12, V.Undef, px_781, ((V)(5D)), ((V)(PZ_758)), ((V)(72D)), ((V)(1D)), ((V)(72D)), ((V)("#8e96a0")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
{
double i_783 = 0;
i_783 = (-1D);
while (true) {
if (!((i_783 <= 1D))) break;
{
double j_785 = 0;
j_785 = (-1D);
while (true) {
if (!((j_785 <= 1D))) break;
V arrow_787 = default;
arrow_787 = (!SEq(((i_783 == 0D) ? V.True : V.False), ((j_785 == 0D) ? V.True : V.False)) ? V.True : V.False);
InvokeC(o_774, "push", ref _ic[84], Call(box_12, V.Undef, Add(px_781, ((V)((i_783 * (CELL_759 + 1D))))), ((V)(6D)), ((V)((PZ_758 + (j_785 * (CELL_759 + 1D))))), ((V)(CELL_759)), ((V)(1.3)), ((V)(CELL_759)), ((V)((Truthy(arrow_787) ? "#1a2433" : "#b9c0c8"))), (Truthy(arrow_787) ? Call(cer_37, V.Undef, NewObj(2).Put("r", ((V)(1.4))).Put("op", ((V)(0.96))).V) : Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(1.4))).Put("shine", ((V)(1D))).V))));
j_785++;
}
}
i_783++;
}
}
return default;
}, 1, "", true));
InvokeC(o_774, "push", ref _ic[86], Call(prism_19, V.Undef, ((V)((-40D))), ((V)(40D)), CAB_755, BODY_748, Call(pt_38, V.Undef)), Call(prism_19, V.Undef, ((V)((-46D))), ((V)((-40D))), WG_756, WING_749, Call(mt_35, V.Undef, NewObj(1).Put("shine", ((V)(1D))).V)), Call(prism_19, V.Undef, ((V)(40D)), ((V)(46D)), WG_756, WING_749, Call(mt_35, V.Undef, NewObj(1).Put("shine", ((V)(1D))).V)));
InvokeC(Arr(((V)((-22D))), ((V)(22D))), "forEach", ref _ic[88], Fn((V _arrowThis795, int _argc788, V x_794, V _a791, V _a792, V _a793, V[] _rest789) => {
return InvokeC(o_774, "push", ref _ic[87], Call(disc_18, V.Undef, x_794, ((V)(28D)), ((V)(12D)), ((V)(10D)), ((V)(1D)), ((V)("#121318")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(disc_18, V.Undef, x_794, ((V)(28D)), ((V)(13D)), ((V)(7.4)), ((V)(0.8)), ((V)("#2a2c33")), NewObj(1).Put("n", ((V)(18D))).V), Call(disc_18, V.Undef, x_794, ((V)(28D)), ((V)(13.8)), ((V)(2.6)), ((V)(0.8)), ((V)("#44474f")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
}, 1, "", true));
Invoke(o_774, "push", Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(12.6)), ((V)(13D)), ((V)(14D)), ((V)(0.8)), ((V)("#3a3d48")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slab_15, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(13.1)), ((V)(6D)), ((V)(1.6)), ((V)(0.4)), NY_752, Call(em_40, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(47D)), ((V)(16D)), ((V)(80D)), ((V)(4D)), ((V)(10D)), ((V)("#2c2f3a")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(cyl_13, V.Undef, ((V)((-30D))), ((V)(51D)), ((V)(16D)), ((V)(2.4)), ((V)(1.2)), NP_751, Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_13, V.Undef, ((V)(30D)), ((V)(51D)), ((V)(16D)), ((V)(2.4)), ((V)(1.2)), NC_750, Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_13, V.Undef, ((V)((-24D))), ((V)(51D)), ((V)(16D)), ((V)(1.6)), ((V)(1D)), ((V)("#f4f6f8")), NewObj(1).Put("n", ((V)(10D))).V), Call(cyl_13, V.Undef, ((V)(24D)), ((V)(51D)), ((V)(16D)), ((V)(1.6)), ((V)(1D)), ((V)("#f4f6f8")), NewObj(1).Put("n", ((V)(10D))).V));
InvokeC(o_774, "push", ref _ic[89], Call(slab_15, V.Undef, ((V)(0D)), ((V)(123D)), ((V)(10.3)), ((V)(76D)), ((V)(25D)), ((V)(0.6)), ((V)("#140a3a")), NewObj(1).Put("r", ((V)(1D))).V));
InvokeC(Arr(((V)((-43D))), ((V)(43D))), "forEach", ref _ic[91], Fn((V _arrowThis803, int _argc796, V x_802, V _a799, V _a800, V _a801, V[] _rest797) => {
return InvokeC(o_774, "push", ref _ic[90], Call(cyl_13, V.Undef, x_802, ((V)(152D)), ((V)((-8D))), ((V)(3.8)), ((V)(3D)), ((V)("#2a2c34")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(cyl_13, V.Undef, x_802, ((V)(155D)), ((V)((-8D))), ((V)(3D)), ((V)(22D)), ((V)("#f2f8ff")), Call(cer_37, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("op", ((V)(0.5))).V)), Call(cyl_13, V.Undef, x_802, ((V)(177D)), ((V)((-8D))), ((V)(3.8)), ((V)(2.4)), ((V)("#2a2c34")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
}, 1, "", true));
return o_774;
return default;
}, 1, "", true));
Set(D_765, "fx", Fn((V _arrowThis811, int _argc804, V c_810, V _a807, V _a808, V _a809, V[] _rest805) => {
V p_812 = default;
V k_813 = default;
JsStrBuf f_814 = null;
JsStrBuf un_815 = null;
V SCR_816 = default;
JsStrBuf s_817 = null;
V MQ_818 = default;
JsStrBuf m_819 = null;
V bl_820 = default;
Tup fl_821 = default;
V defs_822 = default;
p_812 = GetC(c_810, "p", ref _ic[92]);
k_813 = GetC(c_810, "k", ref _ic[93]);
f_814 = new JsStrBuf("");
un_815 = JsStrBuf.Local("");
SCR_816 = Call(surf_55, V.Undef, p_812, Arr(((V)((-32D))), ((V)(112D)), ((V)(1.4))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-0.9839))), ((V)(0.1789))));
s_817 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"64\" height=\"57\" rx=\"1.5\" fill=\"url(#dcS)\"/><g transform=\"translate(32 30)\" opacity=\"0.22\"><g>").V(Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(16D)))).V(InvokeC(Call(rep_24, V.Undef, ((V)(8D)), Fn((V _arrowThis830, int _argc823, V i_829, V _a826, V _a827, V _a828, V[] _rest824) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos((((ToNum(i_829) * PI_41) / 4D) - 0.12)) * 50D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin((((ToNum(i_829) * PI_41) / 4D) - 0.12)) * 50D))))).S("L").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos((((ToNum(i_829) * PI_41) / 4D) + 0.12)) * 50D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin((((ToNum(i_829) * PI_41) / 4D) + 0.12)) * 50D))))).S("Z\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _ic[94], ((V)("")))).S("</g></g>").End());
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _ic[98], Fn((V _arrowThis838, int _argc831, V pl_837, V _a834, V _a835, V _a836, V[] _rest832) => {
double x0_839 = 0;
x0_839 = (Truthy(pl_837) ? 39D : 7D);
s_817.S("<rect x=\"").N((x0_839 - 3.6)).S("\" y=\"4\" width=\"24.2\" height=\"52\" rx=\"1\" fill=\"#000000\" opacity=\"0.3\"/><rect x=\"").N((x0_839 - 3.4)).S("\" y=\"1.4\" width=\"24\" height=\"1.8\" rx=\"0.9\" fill=\"#2a2a40\"/><rect x=\"").N((x0_839 - 3.4)).S("\" y=\"1.4\" width=\"17\" height=\"1.8\" rx=\"0.9\" fill=\"url(#dcL)\">").V(Call(an_31, V.Undef, ((V)("width")), ((V)((Truthy(play_747) ? "15;21;18;23;15" : "12;14;12"))), ((V)((Truthy(play_747) ? 2.4 : 4D))))).S("</rect>");
Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis847, int _argc840, V d_846, V _a843, V _a844, V _a845, V[] _rest841) => {
double lx_848 = 0;
V hit_849 = default;
lx_848 = (x0_839 + (ToNum(d_846) * 6D));
hit_849 = InvokeC(InvokeC(GetK(STEPS_762, pl_837), "map", ref _ic[95], Fn((V _arrowThis857, int _argc850, V v_856, V _a853, V _a854, V _a855, V[] _rest851) => {
return ((V)((SEq(v_856, d_846) ? 1D : 0.18)));
}, 1, "", true)), "join", ref _ic[96], ((V)(";")));
s_817.S("<g transform=\"translate(").N(lx_848).S(" 7) rotate(").V(GetK(ROT_761, d_846)).S(")\"><path d=\"").V(ARW_763).S("\" fill=\"none\" stroke=\"#c9d0e8\" stroke-width=\"0.6\"/><path d=\"").V(ARW_763).S("\" fill=\"").V(GetK(DIRC_760, d_846)).S("\" opacity=\"0.18\" transform=\"scale(1.25)\">").V(Call(anD_52, V.Undef, ((V)("opacity")), hit_849, ((V)(CYC_754)))).S("</path></g>");
return default;
}, 1, "", true));
InvokeC(GetK(STEPS_762, pl_837), "forEach", ref _ic[97], Fn((V _arrowThis866, int _argc858, V d_864, V i_865, V _a862, V _a863, V[] _rest859) => {
double lx_867 = 0;
double b_868 = 0;
lx_867 = (x0_839 + (ToNum(d_864) * 6D));
b_868 = ((ToNum(i_865) * BEAT_753) - (CYC_754 / 2D));
s_817.S("<g transform=\"translate(").N(lx_867).S(" 56)\">").V(Call(atK_53, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().N(lx_867).S(" 56;").N(lx_867).S(" 7;").N(lx_867).S(" 7").End())), ((V)(CYC_754)), ((V)("0;0.5;1")), ((V)(b_868)))).V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("1;0")), ((V)(CYC_754)), ((V)("0;0.5")), ((V)(b_868)), ((V)(1D)))).S("<g transform=\"rotate(").V(GetK(ROT_761, d_864)).S(")\"><path d=\"").V(ARW_763).S("\" fill=\"").V(GetK(DIRC_760, d_864)).S("\" stroke=\"#ffffff\" stroke-width=\"0.4\" transform=\"scale(1.1)\"/></g></g>");
return default;
}, 2, "", true));
return default;
}, 1, "", true));
if (Truthy(play_747)) {
s_817.S("<text x=\"32\" y=\"33\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"6.4\" fill=\"#ffe14f\" stroke=\"#ff4fb8\" stroke-width=\"0.35\">PERFECT!!").V(Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.35")), ((V)(BEAT_753)))).S("</text><text x=\"32\" y=\"40\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"3.6\" fill=\"#ffffff\">COMBO 128</text>");
} else {
s_817.S("<text x=\"32\" y=\"32\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"7\" fill=\"#ffffff\" stroke=\"#3ff0ff\" stroke-width=\"0.35\">BEAT STEP</text><text x=\"32\" y=\"40\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"3.6\" fill=\"#ffe14f\">PRESS START").V(Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0")), ((V)(1.2)))).S("</text>");
}
s_817.S("<rect width=\"64\" height=\"57\" rx=\"1.5\" fill=\"url(#dcGl)\"/><rect width=\"64\" height=\"57\" rx=\"1.5\" fill=\"none\" stroke=\"#0b0c10\" stroke-width=\"1.6\"/>");
f_814.S("<g transform=\"").V(SCR_816).S("\">").S(s_817.Str).S("</g>");
MQ_818 = Call(surf_55, V.Undef, p_812, Arr(((V)((-38D))), ((V)(147.6)), ((V)(10.95))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
m_819 = new JsStrBuf("<rect width=\"76\" height=\"23\" rx=\"1.4\" fill=\"url(#dcM)\"/><text x=\"38\" y=\"14.6\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-style=\"italic\" font-size=\"11\" fill=\"#ffe14f\" stroke=\"#ff4fb8\" stroke-width=\"0.6\" letter-spacing=\"0.4\">BEAT STEP</text><text x=\"38\" y=\"20\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"3.4\" fill=\"#ffffff\" letter-spacing=\"1.2\">2 PLAYER DANCE</text>");
bl_820 = Arr();
Call(rep_24, V.Undef, ((V)(13D)), Fn((V _arrowThis876, int _argc869, V i_875, V _a872, V _a873, V _a874, V[] _rest870) => {
return InvokeC(bl_820, "push", ref _ic[99], Arr(((V)((3D + (ToNum(i_875) * 5.83)))), ((V)(1.8))));
}, 1, "", true));
Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis884, int _argc877, V i_883, V _a880, V _a881, V _a882, V[] _rest878) => {
return InvokeC(bl_820, "push", ref _ic[100], Arr(((V)(74.2)), ((V)((6.6 + (ToNum(i_883) * 5D))))));
}, 1, "", true));
Call(rep_24, V.Undef, ((V)(13D)), Fn((V _arrowThis892, int _argc885, V i_891, V _a888, V _a889, V _a890, V[] _rest886) => {
return InvokeC(bl_820, "push", ref _ic[101], Arr(((V)((73D - (ToNum(i_891) * 5.83)))), ((V)(21.2))));
}, 1, "", true));
Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis900, int _argc893, V i_899, V _a896, V _a897, V _a898, V[] _rest894) => {
return InvokeC(bl_820, "push", ref _ic[102], Arr(((V)(1.8)), ((V)((16.6 - (ToNum(i_899) * 5D))))));
}, 1, "", true));
InvokeC(bl_820, "forEach", ref _ic[104], Fn((V _arrowThis913, int _argc901, V _a903, V i_907, V _a905, V _a906, V[] _rest902) => {
V x_910 = default;
V y_912 = default;
{ V _t908 = ListOf(_a903);
{ V _t909 = GetIdx(_t908, 0D);
x_910 = _t909; }
{ V _t911 = GetIdx(_t908, 1D);
y_912 = _t911; }
}
return ((V)(m_819.S("<circle cx=\"").V(Call(f1_23, V.Undef, x_910)).S("\" cy=\"").V(Call(f1_23, V.Undef, y_912)).S("\" r=\"0.9\" fill=\"#fff6c8\">").V(Call(anD_52, V.Undef, ((V)("opacity")), InvokeC(Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis921, int _argc914, V j_920, V _a917, V _a918, V _a919, V[] _rest915) => {
return ((V)((SEqN(j_920, (ToNum(i_907) % 4D)) ? 1D : 0.25)));
}, 1, "", true)), "join", ref _ic[103], ((V)(";"))), ((V)((Truthy(play_747) ? 0.32 : 0.8))))).S("</circle>").Str));
}, 2, "", true));
f_814.S("<g transform=\"").V(MQ_818).S("\">").S(m_819.Str).S("<rect width=\"76\" height=\"23\" rx=\"1.4\" fill=\"url(#dcGl)\"/></g>");
InvokeC(Arr(((V)((-43D))), ((V)(43D))), "forEach", ref _ic[108], Fn((V _arrowThis930, int _argc922, V x_928, V i_929, V _a926, V _a927, V[] _rest923) => {
V pp_931 = default;
Tup q_932 = default;
pp_931 = InvokeC(InvokeC(WG_756, "slice", ref _ic[105], ((V)(1D)), ((V)(6D))), "map", ref _ic[106], Fn((V _arrowThis944, int _argc933, V _a935, V _a936, V _a937, V _a938, V[] _rest934) => {
V z_941 = default;
V y_943 = default;
{ V _t939 = ListOf(_a935);
{ V _t940 = GetIdx(_t939, 0D);
z_941 = _t940; }
{ V _t942 = GetIdx(_t939, 1D);
y_943 = _t942; }
}
return Call(p_812, V.Undef, x_928, y_943, Add(z_941, ((V)(0.4))));
}, 1, "", true));
f_814.S("<g>").V((Truthy(play_747) ? Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.5;1")), ((V)((BEAT_753 * 2D))), ((V)(((-ToNum(i_929)) * BEAT_753)))) : ((V)("")))).V(Call(glowL_62, V.Undef, Call(polyD_63, V.Undef, pp_931), (Truthy(i_929) ? NC_750 : NP_751), ((V)((1.1 * ToNum(k_813)))), ((V)("dcB")))).S("</g>");
q_932 = CallT(p_812, V.Undef, x_928, ((V)(166D)), ((V)((-8D))));
f_814.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, q_932.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_932.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_813)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((13D * ToNum(k_813)))))).S("\" fill=\"").V((Truthy(i_929) ? NC_750 : NP_751)).S("\" opacity=\"0.6\" filter=\"url(#dcB)\">").V(Call(an_31, V.Undef, ((V)("fill")), InvokeC(Arr(NP_751, NY_752, NC_750, NP_751), "join", ref _ic[107], ((V)(";"))), ((V)((Truthy(play_747) ? 1.4 : 4D))), ((V)(((-ToNum(i_929)) * 0.7))))).S("</ellipse>");
return default;
}, 2, "", true));
if (Truthy(play_747)) {
InvokeC(Arr(((V)((-22D))), ((V)(22D))), "forEach", ref _ic[109], Fn((V _arrowThis953, int _argc945, V x_951, V i_952, V _a949, V _a950, V[] _rest946) => {
Tup q_954 = default;
q_954 = CallT(p_812, V.Undef, x_951, ((V)(28D)), ((V)(14D)));
f_814.S("<circle cx=\"").V(Call(f1_23, V.Undef, q_954.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_954.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((10D * ToNum(k_813)))))).S("\" fill=\"none\" stroke=\"").V(NC_750).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_813)))))).S("\">").V(Call(an_31, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((8D * ToNum(k_813)))))).S(";").V(Call(f1_23, V.Undef, ((V)((16D * ToNum(k_813)))))).End())), ((V)(BEAT_753)))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(BEAT_753)))).S("</circle>");
return default;
}, 2, "", true));
}
InvokeC(PADX_757, "forEach", ref _ic[114], Fn((V _arrowThis963, int _argc955, V px_961, V pl_962, V _a959, V _a960, V[] _rest956) => {
return InvokeC(CELLS_764, "forEach", ref _ic[113], Fn((V _arrowThis977, int _argc964, V _a966, V _a967, V _a968, V _a969, V[] _rest965) => {
V g_978 = default;
V hit_979 = default;
V idle_980 = default;
V i_972 = default;
V j_974 = default;
V d_976 = default;
{ V _t970 = ListOf(_a966);
{ V _t971 = GetIdx(_t970, 0D);
i_972 = _t971; }
{ V _t973 = GetIdx(_t970, 1D);
j_974 = _t973; }
{ V _t975 = GetIdx(_t970, 2D);
d_976 = _t975; }
}
g_978 = Call(planeH_30, V.Undef, p_812, ((V)(7.4)), Add(px_961, ((V)((ToNum(i_972) * (CELL_759 + 1D))))), ((V)((PZ_758 + (ToNum(j_974) * (CELL_759 + 1D))))));
hit_979 = InvokeC(InvokeC(GetK(STEPS_762, pl_962), "map", ref _ic[110], Fn((V _arrowThis988, int _argc981, V v_987, V _a984, V _a985, V _a986, V[] _rest982) => {
return ((V)((SEq(v_987, d_976) ? 1D : (Truthy(play_747) ? 0.16 : 0.3))));
}, 1, "", true)), "join", ref _ic[111], ((V)(";")));
idle_980 = InvokeC(Call(rep_24, V.Undef, ((V)(8D)), Fn((V _arrowThis996, int _argc989, V t_995, V _a992, V _a993, V _a994, V[] _rest990) => {
return ((V)((((ToNum(Add(Add(t_995, d_976), pl_962)) % 4D) == 0D) ? 0.85 : 0.25)));
}, 1, "", true)), "join", ref _ic[112], ((V)(";")));
f_814.S("<g transform=\"").V(g_978).S("\"><rect x=\"-10\" y=\"-10\" width=\"20\" height=\"20\" rx=\"1.6\" fill=\"").V(GetK(DIRC_760, d_976)).S("\" opacity=\"0.3\" filter=\"url(#dcB)\">").V(Call(anD_52, V.Undef, ((V)("opacity")), (Truthy(play_747) ? hit_979 : idle_980), ((V)(CYC_754)))).S("</rect><g transform=\"rotate(").V(GetK(ROT_761, d_976)).S(") scale(2.4)\"><path d=\"").V(ARW_763).S("\" fill=\"").V(GetK(DIRC_760, d_976)).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\">").V(Call(anD_52, V.Undef, ((V)("opacity")), (Truthy(play_747) ? hit_979 : idle_980), ((V)(CYC_754)))).S("</path></g></g>");
return default;
}, 1, "", true));
}, 2, "", true));
fl_821 = CallT(p_812, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(60D)));
un_815.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_821.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_821.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((110D * ToNum(k_813)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((110D * ToNum(k_813)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(NC_750).S("\" opacity=\"").N((Truthy(play_747) ? 0.22 : 0.1)).S("\" filter=\"url(#dcB)\">").V((Truthy(play_747) ? Call(an_31, V.Undef, ((V)("fill")), ((V)(JsStrBuf.Begin().V(NC_750).S(";").V(NP_751).S(";").V(NC_750).End())), ((V)(CYC_754))) : ((V)("")))).S("</ellipse>");
defs_822 = Add(Add(Add(Add(Call(BLUR_33, V.Undef, ((V)("dcB")), ((V)(1.4))), Call(G_61, V.Undef, ((V)("dcS")), Arr(Arr(((V)(0D)), ((V)("#14093a"))), Arr(((V)(0.55)), ((V)("#3a1670"))), Arr(((V)(1D)), ((V)("#0b2a5a")))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))).V)), Call(G_61, V.Undef, ((V)("dcL")), Arr(Arr(((V)(0D)), ((V)("#3ff0ff"))), Arr(((V)(1D)), ((V)("#7dff6a")))))), Call(G_61, V.Undef, ((V)("dcM")), Arr(Arr(((V)(0D)), ((V)("#1a0a4a"))), Arr(((V)(0.5)), ((V)("#6a1a9a"))), Arr(((V)(1D)), ((V)("#1a0a4a")))))), Call(G_61, V.Undef, ((V)("dcGl")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.22))), Arr(((V)(0.35)), ((V)("#ffffff")), ((V)(0.02))), Arr(((V)(0.6)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(1D)), ((V)("#ffffff")), ((V)(0.06)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))).V));
return NewObj(4).Put("defs", defs_822).Put("under", ((V)(un_815.Str))).Put("front", ((V)(f_814.Str))).Put("bb", Call(bbOf_34, V.Undef, InvokeC(Arr(Call(p_812, V.Undef, ((V)((-47D))), ((V)(180D)), ((V)((-30D)))), Call(p_812, V.Undef, ((V)(47D)), ((V)(180D)), ((V)((-30D)))), Call(p_812, V.Undef, ((V)((-90D))), ((V)(0D)), ((V)(102D))), Call(p_812, V.Undef, ((V)(90D)), ((V)(0D)), ((V)(102D))), Call(p_812, V.Undef, ((V)(90D)), ((V)(0D)), ((V)(18D))), Call(p_812, V.Undef, ((V)((-90D))), ((V)(0D)), ((V)(18D)))), "concat", ref _ic[116], Call(plBB_68, V.Undef, p_812, GetC(PL_66, "danceCab", ref _ic[115]))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_765;
return default;
}, 1, "", true));
Set(N_39, "glowTable", Fn((V _arrowThis1004, int _argc997, V S_1003, V _a1000, V _a1001, V _a1002, V[] _rest998) => {
V bill_1005 = default;
V play_1006 = default;
V BODY_1007 = default;
V RAIL_1008 = default;
V LED_1009 = default;
V LED2_1010 = default;
V BRS_1011 = default;
double HX_1012 = 0;
double HZ_1013 = 0;
double SY_1014 = 0;
V D_1015 = default;
V art_1016 = default;
V kOf2_1017 = default;
bill_1005 = InvokeC(NewRegExp(RX2, "bill", "i"), "test", ref _ic[117], Call(modeOf_58, V.Undef, S_1003));
play_1006 = Call(isPlay_56, V.Undef, S_1003);
BODY_1007 = ((V)("#4a2c1a"));
RAIL_1008 = ((V)("#5c3822"));
LED_1009 = ((V)((Truthy(bill_1005) ? "#ffb45a" : "#ffd9a0")));
LED2_1010 = ((V)("#f6c070"));
BRS_1011 = ((V)("#c8a050"));
HX_1012 = 75D;
HZ_1013 = 42D;
SY_1014 = 38.6;
D_1015 = NewObj(2).Put("w", ((V)(160D))).Put("d", ((V)(92D))).V;
Set(D_1015, "build", Fn((V _arrowThis1025, int _argc1018, V P_1024, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
V o_1026 = default;
o_1026 = Arr();
InvokeC(Arr(((V)((-46D))), ((V)(46D))), "forEach", ref _ic[118], Fn((V _arrowThis1034, int _argc1027, V x_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
return Invoke(o_1026, "push", Call(box_12, V.Undef, x_1033, ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(4D)), ((V)(62D)), ((V)("#2e1c10")), Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, x_1033, ((V)(0D)), ((V)(0D)), ((V)(28.4)), ((V)(0.8)), ((V)(62.4)), BRS_1011, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(2D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, x_1033, ((V)(4D)), ((V)(0D)), ((V)(20D)), ((V)(24D)), ((V)(48D)), BODY_1007, Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, x_1033, ((V)(4D)), ((V)(0D)), ((V)(21D)), ((V)(1.4)), ((V)(49D)), BRS_1011, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, x_1033, ((V)(20D)), ((V)(24.2)), ((V)(12D)), ((V)(2.6)), ((V)(0.6)), BRS_1011, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
InvokeC(o_1026, "push", ref _ic[119], Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(74D)), ((V)(8D)), ((V)(14D)), BODY_1007, Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)((2D * HX_1012))), ((V)(10D)), ((V)((2D * HZ_1013))), BODY_1007, Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(27.4)), ((V)(0D)), ((V)(((2D * HX_1012) + 0.6))), ((V)(1.2)), ((V)(((2D * HZ_1013) + 0.6))), BRS_1011, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(3D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(30.6)), ((V)((HZ_1013 + 0.1))), ((V)(36D)), ((V)(5.6)), ((V)(0.8)), ((V)("#0b0c10")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
return o_1026;
return default;
}, 1, "", true));
art_1016 = Fn((V _arrowThis1042, int _argc1035, V p_1041, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
JsStrBuf f_1043 = null;
f_1043 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_30, V.Undef, p_1041, ((V)(SY_1014)))).S("\">").End());
if (!(Truthy(bill_1005))) {
f_1043.S("<rect x=\"-69\" y=\"-36\" width=\"138\" height=\"72\" rx=\"3\" fill=\"url(#gtI)\"/><rect x=\"-69\" y=\"-36\" width=\"138\" height=\"72\" rx=\"3\" fill=\"url(#gtH)\" opacity=\"0.6\"/>").S("<path d=\"M0 -36V36\" stroke=\"#b8323a\" stroke-width=\"1.4\"/><path d=\"M-24 -36V36M24 -36V36\" stroke=\"#2a4a8a\" stroke-width=\"0.9\"/><circle r=\"10\" fill=\"none\" stroke=\"#2a4a8a\" stroke-width=\"0.9\"/><circle r=\"1.4\" fill=\"#2a4a8a\"/>").S("<path d=\"M-69 -12A12 12 0 0 1 -69 12M69 -12A12 12 0 0 0 69 12\" fill=\"none\" stroke=\"#b8323a\" stroke-width=\"0.9\"/><rect x=\"-69.6\" y=\"-9\" width=\"2.6\" height=\"18\" fill=\"#0a0b10\"/><rect x=\"67\" y=\"-9\" width=\"2.6\" height=\"18\" fill=\"#0a0b10\"/>");
f_1043.S((Truthy(play_1006) ? "<g><animateMotion dur=\"2.4s\" repeatCount=\"indefinite\" path=\"M-60 0L-22 33L16 -33L58 3L24 33L-14 -33L-60 0\"/><ellipse cx=\"0.5\" cy=\"0.6\" rx=\"3.4\" ry=\"3.4\" fill=\"#000000\" opacity=\"0.25\"/><circle r=\"3.2\" fill=\"#ff3b5c\" stroke=\"#8a1a2a\" stroke-width=\"0.5\"/><circle r=\"1.9\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.6\"/></g>" : "<circle r=\"3.2\" fill=\"#ff3b5c\" stroke=\"#8a1a2a\" stroke-width=\"0.5\"/>"));
} else {
f_1043.S("<rect x=\"-69\" y=\"-36\" width=\"138\" height=\"72\" rx=\"2\" fill=\"url(#gtF)\"/><path d=\"M34 -36V36\" stroke=\"#efe6cc\" stroke-width=\"0.4\" stroke-dasharray=\"2 2\" opacity=\"0.45\"/><circle cx=\"-34\" cy=\"0\" r=\"0.8\" fill=\"#efe6cc\"/><circle cx=\"34\" cy=\"0\" r=\"0.8\" fill=\"#efe6cc\"/>");
InvokeC(Arr(Arr(((V)((-69D))), ((V)((-36D)))), Arr(((V)(0D)), ((V)((-37.5)))), Arr(((V)(69D)), ((V)((-36D)))), Arr(((V)((-69D))), ((V)(36D))), Arr(((V)(0D)), ((V)(37.5))), Arr(((V)(69D)), ((V)(36D)))), "forEach", ref _ic[120], Fn((V _arrowThis1056, int _argc1044, V _a1046, V i_1050, V _a1048, V _a1049, V[] _rest1045) => {
V x_1053 = default;
V z_1055 = default;
{ V _t1051 = ListOf(_a1046);
{ V _t1052 = GetIdx(_t1051, 0D);
x_1053 = _t1052; }
{ V _t1054 = GetIdx(_t1051, 1D);
z_1055 = _t1054; }
}
return ((V)(f_1043.S("<circle cx=\"").V(x_1053).S("\" cy=\"").V(z_1055).S("\" r=\"4.6\" fill=\"#120c08\"/><circle cx=\"").V(x_1053).S("\" cy=\"").V(z_1055).S("\" r=\"3.4\" fill=\"#2a1a10\"/><circle cx=\"").V(x_1053).S("\" cy=\"").V(z_1055).S("\" r=\"4.6\" fill=\"none\" stroke=\"").V(BRS_1011).S("\" stroke-width=\"1.1\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.75;1")), ((V)(1.6)), ((V)(((-ToNum(i_1050)) * 0.27))))).S("</circle>").Str));
}, 2, "", true));
}
f_1043.S("<rect x=\"-69\" y=\"-36\" width=\"138\" height=\"72\" rx=\"3\" fill=\"none\" stroke=\"").V(LED_1009).S("\" stroke-width=\"1.4\" opacity=\"0.4\" filter=\"url(#gtB)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.45;0.25;0.45")), ((V)((Truthy(play_1006) ? 1.2 : 3D))))).S("</rect>");
return ((V)(string.Concat(f_1043.Str, "</g>")));
return default;
}, 1, "", true);
Set(D_1015, "layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis1064, int _argc1057, V P_1063, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)((HZ_1013 - 3D))), ((V)((2D * HX_1012))), ((V)(4.6)), ((V)(6D)), RAIL_1008, Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)((-(HZ_1013 - 3D)))), ((V)((2D * HX_1012))), ((V)(4.6)), ((V)(6D)), RAIL_1008, Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(box_12, V.Undef, ((V)((HX_1012 - 3D))), ((V)(38D)), ((V)(0D)), ((V)(6D)), ((V)(4.6)), ((V)(((2D * HZ_1013) - 12D))), RAIL_1008, Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(box_12, V.Undef, ((V)((-(HX_1012 - 3D)))), ((V)(38D)), ((V)(0D)), ((V)(6D)), ((V)(4.6)), ((V)(((2D * HZ_1013) - 12D))), RAIL_1008, Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1073, int _argc1065, V p_1071, V s_1072, V _a1069, V _a1070, V[] _rest1066) => {
V k_1074 = default;
JsStrBuf e_1075 = null;
k_1074 = Call(kOf2_1017, V.Undef, p_1071);
e_1075 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(((-HX_1012) + 6D))), ((V)((HZ_1013 - 6D))), ((V)((HX_1012 - 6D))), ((V)((HZ_1013 - 6D)))), Arr(((V)(((-HX_1012) + 6D))), ((V)(((-HZ_1013) + 6D))), ((V)((HX_1012 - 6D))), ((V)(((-HZ_1013) + 6D)))), Arr(((V)((HX_1012 - 6D))), ((V)(((-HZ_1013) + 6D))), ((V)((HX_1012 - 6D))), ((V)((HZ_1013 - 6D)))), Arr(((V)(((-HX_1012) + 6D))), ((V)(((-HZ_1013) + 6D))), ((V)(((-HX_1012) + 6D))), ((V)((HZ_1013 - 6D))))), "forEach", ref _ic[121], Fn((V _arrowThis1092, int _argc1076, V _a1078, V i_1082, V _a1080, V _a1081, V[] _rest1077) => {
V a_1085 = default;
V b_1087 = default;
V c2_1089 = default;
V d_1091 = default;
{ V _t1083 = ListOf(_a1078);
{ V _t1084 = GetIdx(_t1083, 0D);
a_1085 = _t1084; }
{ V _t1086 = GetIdx(_t1083, 1D);
b_1087 = _t1086; }
{ V _t1088 = GetIdx(_t1083, 2D);
c2_1089 = _t1088; }
{ V _t1090 = GetIdx(_t1083, 3D);
d_1091 = _t1090; }
}
return ((V)(e_1075.V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, Call(p_1071, V.Undef, a_1085, ((V)(42.7)), b_1087))).S("L").V(Call(P2_27, V.Undef, Call(p_1071, V.Undef, c2_1089, ((V)(42.7)), d_1091))).End())), (NumTruthy((ToNum(i_1082) % 2D)) ? LED2_1010 : LED_1009), ((V)((0.7 * ToNum(k_1074)))), ((V)("gtB")))).Str));
}, 2, "", true));
if (Truthy(bill_1005)) {
Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1100, int _argc1093, V i_1099, V _a1096, V _a1097, V _a1098, V[] _rest1094) => {
double x_1101 = 0;
Tup a_1102 = default;
Tup b_1103 = default;
x_1101 = ((-50D) + (ToNum(i_1099) * 20D));
a_1102 = CallT(p_1071, V.Undef, ((V)(x_1101)), ((V)(42.7)), ((V)((HZ_1013 - 3D))));
b_1103 = CallT(p_1071, V.Undef, ((V)(x_1101)), ((V)(42.7)), ((V)(((-HZ_1013) + 3D))));
e_1075.S("<circle cx=\"").V(Call(f1_23, V.Undef, a_1102.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, a_1102.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1074)))))).S("\" fill=\"#ffffff\"/><circle cx=\"").V(Call(f1_23, V.Undef, b_1103.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, b_1103.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1074)))))).S("\" fill=\"#ffffff\"/>");
return default;
}, 1, "", true));
}
return ((V)(JsStrBuf.Begin().V(Add(Call(art_1016, V.Undef, p_1071), s_1072)).S(e_1075.Str).End()));
return default;
}, 2, "wrap", true)).V));
kOf2_1017 = Fn((V _arrowThis1111, int _argc1104, V p_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
return ((V)(((ToNum(CallT(p_1110, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_1110, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(CA_43))));
}, 1, "", true);
Set(D_1015, "fx", Fn((V _arrowThis1119, int _argc1112, V c_1118, V _a1115, V _a1116, V _a1117, V[] _rest1113) => {
V p_1120 = default;
V k_1121 = default;
JsStrBuf f_1122 = null;
V SC_1123 = default;
Tup fl_1124 = default;
V un_1125 = default;
V defs_1126 = default;
p_1120 = GetC(c_1118, "p", ref _ic[122]);
k_1121 = GetC(c_1118, "k", ref _ic[123]);
f_1122 = new JsStrBuf("");
if (!(Truthy(bill_1005))) {
V H_1127 = default;
Tup FH_1128 = default;
V f3_1129 = default;
V mallet_1130 = default;
H_1127 = Arr(Arr(((V)((-60D))), ((V)(0D))), Arr(((V)((-22D))), ((V)(33D))), Arr(((V)(16D)), ((V)((-33D)))), Arr(((V)(58D)), ((V)(3D))), Arr(((V)(24D)), ((V)(33D))), Arr(((V)((-14D))), ((V)((-33D)))), Arr(((V)((-60D))), ((V)(0D))));
FH_1128 = CallT(plen_65, V.Undef, H_1127);
f3_1129 = FH_1128.Get(3);
mallet_1130 = Fn((V _arrowThis1139, int _argc1131, V col_1137, V kf_1138, V _a1135, V _a1136, V[] _rest1132) => {
V vals_1140 = default;
vals_1140 = InvokeC(kf_1138, "map", ref _ic[124], Fn((V _arrowThis1154, int _argc1141, V _a1143, V _a1144, V _a1145, V _a1146, V[] _rest1142) => {
V t_1149 = default;
V x_1151 = default;
V z_1153 = default;
{ V _t1147 = ListOf(_a1143);
{ V _t1148 = GetIdx(_t1147, 0D);
t_1149 = _t1148; }
{ V _t1150 = GetIdx(_t1147, 1D);
x_1151 = _t1150; }
{ V _t1152 = GetIdx(_t1147, 2D);
z_1153 = _t1152; }
}
return Call(p_1120, V.Undef, x_1151, ((V)(SY_1014)), z_1153);
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_27, V.Undef, GetIdx(vals_1140, 0D))).S(")\">").V((Truthy(play_1006) ? Call(atK_53, V.Undef, ((V)("translate")), Call(pts_60, V.Undef, vals_1140), ((V)(2.4)), Call(kts_59, V.Undef, InvokeC(kf_1138, "map", ref _ic[125], Fn((V _arrowThis1162, int _argc1155, V q_1161, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
return GetIdx(q_1161, 0D);
}, 1, "", true)))) : ((V)("")))).S("<ellipse cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_1121)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((5D * ToNum(k_1121)) * ToNum(SA_42)))))).S("\" fill=\"#000000\" opacity=\"0.25\"/><ellipse rx=\"").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((4.6 * ToNum(k_1121)) * ToNum(SA_42)))))).S("\" fill=\"").V(Call(shade_21, V.Undef, col_1137, ((V)(0.7)))).S("\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-4.6) * ToNum(k_1121)))))).S(" 0V").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1121)))))).S("A").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((4.6 * ToNum(k_1121)) * ToNum(SA_42)))))).S(" 0 0 1 ").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1121)))))).S("V0Z\" fill=\"").V(col_1137).S("\"/>").S("<ellipse cy=\"").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1121)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(k_1121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((4.6 * ToNum(k_1121)) * ToNum(SA_42)))))).S("\" fill=\"").V(Call(mix_22, V.Undef, col_1137, ((V)("#ffffff")), ((V)(0.25)))).S("\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-1.1) * ToNum(k_1121)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((-6.4) * ToNum(k_1121)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * ToNum(k_1121)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((4.8 * ToNum(k_1121)))))).S("\" fill=\"").V(Call(shade_21, V.Undef, col_1137, ((V)(0.85)))).S("\"/><ellipse cy=\"").V(Call(f1_23, V.Undef, ((V)(((-6.6) * ToNum(k_1121)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_1121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1121)))))).S("\" fill=\"").V(col_1137).S("\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-0.7) * ToNum(k_1121)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-7D) * ToNum(k_1121)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1121)))))).S("\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
return default;
}, 2, "", true);
f_1122.V(Call(mallet_1130, V.Undef, ((V)("#ffd84f")), (Truthy(play_1006) ? Arr(Arr(((V)(0D)), ((V)((-64D))), ((V)(0D))), Arr(((V)(0.08)), ((V)((-58D))), ((V)(1D))), Arr(((V)(0.4)), ((V)((-64D))), ((V)(12D))), Arr(((V)(0.75)), ((V)((-63D))), ((V)((-10D)))), Arr(((V)(0.93)), ((V)((-67D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-64D))), ((V)(0D)))) : Arr(Arr(((V)(0D)), ((V)((-60D))), ((V)(0D)))))));
f_1122.V(Call(mallet_1130, V.Undef, ((V)("#3fdc6a")), (Truthy(play_1006) ? Arr(Arr(((V)(0D)), ((V)(64D)), ((V)((-8D)))), Arr(((V)((ToNum(f3_1129) - 0.12))), ((V)(66D)), ((V)(5D))), Arr(f3_1129, ((V)(62D)), ((V)(3D))), Arr(Add(f3_1129, ((V)(0.08))), ((V)(57D)), ((V)(2D))), Arr(((V)(0.8)), ((V)(64D)), ((V)(12D))), Arr(((V)(1D)), ((V)(64D)), ((V)((-8D))))) : Arr(Arr(((V)(0D)), ((V)(60D)), ((V)(0D)))))));
if (Truthy(play_1006)) {
InvokeC(Arr(Arr(((V)(0.001)), ((V)((-60D))), ((V)(0D))), Arr(f3_1129, ((V)(58D)), ((V)(3D)))), "forEach", ref _ic[128], Fn((V _arrowThis1176, int _argc1163, V _a1165, V _a1166, V _a1167, V _a1168, V[] _rest1164) => {
Tup q_1177 = default;
V F_1178 = default;
V t_1171 = default;
V x_1173 = default;
V z_1175 = default;
{ V _t1169 = ListOf(_a1165);
{ V _t1170 = GetIdx(_t1169, 0D);
t_1171 = _t1170; }
{ V _t1172 = GetIdx(_t1169, 1D);
x_1173 = _t1172; }
{ V _t1174 = GetIdx(_t1169, 2D);
z_1175 = _t1174; }
}
q_1177 = CallT(p_1120, V.Undef, x_1173, ((V)((SY_1014 + 2D))), z_1175);
F_1178 = Call(flash_64, V.Undef, Arr(t_1171), ((V)(0D)), ((V)(1D)), ((V)(0.06)));
f_1122.S("<circle cx=\"").V(Call(f1_23, V.Undef, q_1177.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_1177.Get(1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1121)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(anK_51, V.Undef, ((V)("opacity")), GetC(F_1178, "v", ref _ic[126]), ((V)(2.4)), GetC(F_1178, "kt", ref _ic[127]))).S("</circle>");
return default;
}, 1, "", true));
}
} else {
V BC_1179 = default;
V R2_1180 = default;
V rack_1181 = default;
V dst_1182 = default;
V KT_1183 = default;
V ballS_1184 = default;
JsStrBuf gd_1185 = null;
V ord_1186 = default;
BC_1179 = Arr(((V)("#ffd84f")), ((V)("#3b7bff")), ((V)("#ff3b5c")), ((V)("#b04bff")), ((V)("#ff9d3c")), ((V)("#3fdc6a")), ((V)("#ff4fb8")), ((V)("#1a1a20")), ((V)("#7df9ff")), ((V)("#c8ff4f")));
R2_1180 = Call(rng_25, V.Undef, ((V)("pool")));
rack_1181 = Arr();
{
double r_1187 = 0;
r_1187 = 0D;
while (true) {
if (!((r_1187 < 4D))) break;
{
double j_1189 = 0;
j_1189 = 0D;
while (true) {
if (!((j_1189 <= r_1187))) break;
InvokeC(rack_1181, "push", ref _ic[129], Arr(((V)(((-30D) - (r_1187 * 4.6)))), ((V)(((j_1189 - (r_1187 / 2D)) * 5.3)))));
j_1189++;
}
}
r_1187++;
}
}
dst_1182 = InvokeC(rack_1181, "map", ref _ic[130], FnTup((V _arrowThis1199, int _argc1191, V q_1197, V i_1198, V _a1195, V _a1196, V[] _rest1192) => {
return (SEqN(i_1198, 7D) ? new Tup(((V)((-69D))), ((V)((-36D)))) : (SEqN(i_1198, 3D) ? new Tup(((V)(0D)), ((V)(37.5))) : new Tup(((V)(((-60D) + (ToNum(Call(R2_1180, V.Undef)) * 100D)))), ((V)(((-30D) + (ToNum(Call(R2_1180, V.Undef)) * 60D)))))));
}, 2, "", true));
KT_1183 = ((V)("0;0.28;0.5;0.88;0.94;0.97;1"));
ballS_1184 = Fn((V _arrowThis1209, int _argc1200, V col_1206, V kf_1207, V op_1208, V _a1205, V[] _rest1201) => {
V vals_1210 = default;
double r_1211 = 0;
vals_1210 = InvokeC(kf_1207, "map", ref _ic[131], Fn((V _arrowThis1223, int _argc1212, V _a1214, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
V x_1220 = default;
V z_1222 = default;
{ V _t1218 = ListOf(_a1214);
{ V _t1219 = GetIdx(_t1218, 0D);
x_1220 = _t1219; }
{ V _t1221 = GetIdx(_t1218, 1D);
z_1222 = _t1221; }
}
return Call(p_1120, V.Undef, x_1220, ((V)((SY_1014 + 2.6))), z_1222);
}, 1, "", true));
r_1211 = (2.6 * ToNum(k_1121));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_27, V.Undef, GetIdx(vals_1210, 0D))).S(")\">").V((Truthy(play_1006) ? Add(Call(atK_53, V.Undef, ((V)("translate")), Call(pts_60, V.Undef, vals_1210), ((V)(5D)), KT_1183), Call(anK_51, V.Undef, ((V)("opacity")), (op_1208 is var _t1224 && Truthy(_t1224) ? _t1224 : ((V)("1;1;1;1;0;0;1"))), ((V)(5D)), KT_1183)) : ((V)("")))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((r_1211 * 1.8))))).S("\" fill=\"").V(col_1206).S("\" opacity=\"0.35\" filter=\"url(#gtB)\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)(r_1211)))).S("\" fill=\"url(#gtb").V(InvokeC(col_1206, "slice", ref _ic[132], ((V)(1D)))).S(")\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1211) * 0.35))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1211) * 0.4))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_1211 * 0.3))))).S("\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
return default;
}, 3, "", true);
gd_1185 = new JsStrBuf("");
InvokeC(InvokeC(BC_1179, "concat", ref _ic[134], ((V)("#f4f6f8"))), "forEach", ref _ic[135], Fn((V _arrowThis1232, int _argc1225, V c2_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
return ((V)(gd_1185.V(Call(G_61, V.Undef, ((V)(JsStrBuf.Begin().S("gtb").V(InvokeC(c2_1231, "slice", ref _ic[133], ((V)(1D)))).End())), Arr(Arr(((V)(0D)), Call(mix_22, V.Undef, c2_1231, ((V)("#ffffff")), ((V)(0.55)))), Arr(((V)(0.6)), c2_1231), Arr(((V)(1D)), Call(shade_21, V.Undef, c2_1231, ((V)(0.55))))), NewObj(2).Put("r", ((V)(1D))).Put("a", ((V)("cx=\"35%\" cy=\"30%\" r=\"70%\""))).V)).Str));
}, 1, "", true));
f_1122.S("<defs>").S(gd_1185.Str).S("</defs>");
ord_1186 = InvokeC(InvokeC(rack_1181, "map", ref _ic[136], Fn((V _arrowThis1250, int _argc1242, V q_1248, V i_1249, V _a1246, V _a1247, V[] _rest1243) => {
return i_1249;
}, 2, "", true)), "sort", ref _ic[137], Fn((V _arrowThis1241, int _argc1233, V a_1239, V b_1240, V _a1237, V _a1238, V[] _rest1234) => {
return ((V)((((ToNum(GetIdx(GetK(rack_1181, a_1239), 1D)) * 0.866) + (ToNum(GetIdx(GetK(rack_1181, a_1239), 0D)) * 0.5)) - ((ToNum(GetIdx(GetK(rack_1181, b_1240), 1D)) * 0.866) + (ToNum(GetIdx(GetK(rack_1181, b_1240), 0D)) * 0.5)))));
}, 2, "", true));
InvokeC(ord_1186, "forEach", ref _ic[138], Fn((V _arrowThis1258, int _argc1251, V i_1257, V _a1254, V _a1255, V _a1256, V[] _rest1252) => {
V q_1259 = default;
V e_1260 = default;
q_1259 = GetK(rack_1181, i_1257);
e_1260 = GetK(dst_1182, i_1257);
f_1122.V(Call(ballS_1184, V.Undef, GetK(BC_1179, i_1257), (Truthy(play_1006) ? Arr(q_1259, q_1259, e_1260, e_1260, e_1260, q_1259, q_1259) : Arr(q_1259)), ((SEqN(i_1257, 7D) || SEqN(i_1257, 3D)) ? ((V)("1;1;0;0;0;0;1")) : V.Null)));
return default;
}, 1, "", true));
f_1122.V(Call(ballS_1184, V.Undef, ((V)("#f4f6f8")), (Truthy(play_1006) ? Arr(Arr(((V)(34D)), ((V)(0D))), Arr(((V)((-25D))), ((V)(0D))), Arr(((V)((-12D))), ((V)(8D))), Arr(((V)((-12D))), ((V)(8D))), Arr(((V)((-12D))), ((V)(8D))), Arr(((V)(34D)), ((V)(0D))), Arr(((V)(34D)), ((V)(0D)))) : Arr(Arr(((V)(34D)), ((V)(0D)))))));
if (Truthy(play_1006)) {
V t_1261 = default;
V u_1262 = default;
double dx_1263 = 0;
double dy_1264 = 0;
V off_1265 = default;
t_1261 = Call(p_1120, V.Undef, ((V)(37.4)), ((V)((SY_1014 + 2.6))), ((V)(0.3)));
u_1262 = Call(p_1120, V.Undef, ((V)(98D)), ((V)((SY_1014 + 7D))), ((V)(3.2)));
dx_1263 = ((ToNum(GetIdx(u_1262, 0D)) - ToNum(GetIdx(t_1261, 0D))) / Hypot((ToNum(GetIdx(u_1262, 0D)) - ToNum(GetIdx(t_1261, 0D))), (ToNum(GetIdx(u_1262, 1D)) - ToNum(GetIdx(t_1261, 1D)))));
dy_1264 = ((ToNum(GetIdx(u_1262, 1D)) - ToNum(GetIdx(t_1261, 1D))) / Hypot((ToNum(GetIdx(u_1262, 0D)) - ToNum(GetIdx(t_1261, 0D))), (ToNum(GetIdx(u_1262, 1D)) - ToNum(GetIdx(t_1261, 1D)))));
off_1265 = Fn((V _arrowThis1273, int _argc1266, V d_1272, V _a1269, V _a1270, V _a1271, V[] _rest1267) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((dx_1263 * ToNum(d_1272)) * ToNum(k_1121)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((dy_1264 * ToNum(d_1272)) * ToNum(k_1121)))))).End()));
}, 1, "", true);
f_1122.S("<g>").V(Call(atK_53, V.Undef, ((V)("translate")), InvokeC(InvokeC(Arr(((V)(6D)), ((V)(13D)), ((V)(0D)), ((V)(1.5)), ((V)(14D)), ((V)(14D)), ((V)(6D))), "map", ref _ic[139], off_1265), "join", ref _ic[140], ((V)(";"))), ((V)(5D)), ((V)("0;0.11;0.16;0.2;0.4;0.95;1")))).S("<path d=\"M").V(Call(P2_27, V.Undef, t_1261)).S("L").V(Call(P2_27, V.Undef, u_1262)).S("\" stroke=\"#5a3418\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * ToNum(k_1121)))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_27, V.Undef, t_1261)).S("L").V(Call(P2_27, V.Undef, u_1262)).S("\" stroke=\"url(#gtCue)\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_1121)))))).S("\" stroke-linecap=\"round\"/><circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(t_1261, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(t_1261, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1121)))))).S("\" fill=\"#3b7bff\"/></g>");
}
}
SC_1123 = Call(surf_55, V.Undef, p_1120, Arr(((V)((-18D))), ((V)(35.9)), ((V)((HZ_1013 + 0.6)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_1122.S("<g transform=\"").V(SC_1123).S("\"><rect x=\"1\" y=\"0.6\" width=\"34\" height=\"4.4\" rx=\"0.6\" fill=\"#050608\"/>").S((Truthy(bill_1005) ? JsStrBuf.Begin().S("<text x=\"18\" y=\"4.1\" text-anchor=\"middle\" font-family=\"Courier New, monospace\" font-weight=\"700\" font-size=\"3.6\" fill=\"").V(LED_1009).S("\">8-BALL ").S((Truthy(play_1006) ? "P1" : "--")).S("</text>").End() : JsStrBuf.Begin().S("<text x=\"18\" y=\"4.1\" text-anchor=\"middle\" font-family=\"Courier New, monospace\" font-weight=\"700\" font-size=\"3.6\" fill=\"#ffb45a\">").S((Truthy(play_1006) ? "3 : 2" : "0 : 0")).V((Truthy(play_1006) ? Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.5")), ((V)(0.6))) : ((V)("")))).S("</text>").End())).S("</g>");
fl_1124 = CallT(p_1120, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_1125 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1124.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1124.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((96D * ToNum(k_1121)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((96D * ToNum(k_1121)) * ToNum(SA_42)) * 0.62))))).S("\" fill=\"").V(LED_1009).S("\" opacity=\"").N((Truthy(play_1006) ? 0.32 : 0.2)).S("\" filter=\"url(#gtB)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)((Truthy(play_1006) ? "0.32;0.18;0.32" : "0.2;0.12;0.2"))), ((V)((Truthy(play_1006) ? 1.2 : 3D))))).S("</ellipse>").End()));
defs_1126 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Call(BLUR_33, V.Undef, ((V)("gtB")), ((V)(1.3))), Call(G_61, V.Undef, ((V)("gtI")), Arr(Arr(((V)(0D)), ((V)("#fffdf8"))), Arr(((V)(0.6)), ((V)("#f6f0e6"))), Arr(((V)(1D)), ((V)("#e6dccb")))), NewObj(1).Put("r", ((V)(1D))).V)), Call(G_61, V.Undef, ((V)("gtF")), Arr(Arr(((V)(0D)), ((V)("#2f7a5a"))), Arr(((V)(0.7)), ((V)("#1f5e44"))), Arr(((V)(1D)), ((V)("#154430")))), NewObj(1).Put("r", ((V)(1D))).V)), Call(G_61, V.Undef, ((V)("gtCue")), Arr(Arr(((V)(0D)), ((V)("#f4e4c0"))), Arr(((V)(0.7)), ((V)("#c99a5a"))), Arr(((V)(1D)), ((V)("#2a1a10")))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\""))).V))).S("<pattern id=\"gtH\" width=\"3.2\" height=\"3.2\" patternUnits=\"userSpaceOnUse\"><circle cx=\"1.6\" cy=\"1.6\" r=\"0.3\" fill=\"#a8987e\"/></pattern>").End()));
return NewObj(4).Put("defs", defs_1126).Put("under", un_1125).Put("front", ((V)(f_1122.Str))).Put("bb", Call(bbOf_34, V.Undef, InvokeC(Arr(Call(p_1120, V.Undef, ((V)((-80D))), ((V)(44D)), ((V)((-45D)))), Call(p_1120, V.Undef, ((V)(80D)), ((V)(44D)), ((V)((-45D)))), Call(p_1120, V.Undef, ((V)(80D)), ((V)(0D)), ((V)(46D))), Call(p_1120, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)(46D)))), "concat", ref _ic[142], Call(plBB_68, V.Undef, p_1120, Call(plOf_67, V.Undef, ((V)("glowTable")), GetC(S_1003, "st", ref _ic[141])))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_1015;
return default;
}, 1, "", true));
Set(N_39, "bubbleFan", Fn((V _arrowThis1281, int _argc1274, V S_1280, V _a1277, V _a1278, V _a1279, V[] _rest1275) => {
V on_1282 = default;
double T_1283 = 0;
double A0_1284 = 0;
double HY_1285 = 0;
double R_1286 = 0;
V PLc_1287 = default;
V PL2_1288 = default;
double NB_1289 = 0;
V D_1290 = default;
on_1282 = Call(isOn_57, V.Undef, S_1280);
T_1283 = 5.6;
A0_1284 = 34D;
HY_1285 = 80D;
R_1286 = 19D;
PLc_1287 = ((V)("#efeadf"));
PL2_1288 = ((V)("#d8d0bf"));
NB_1289 = (Truthy(on_1282) ? 30D : 14D);
D_1290 = NewObj(2).Put("w", ((V)(60D))).Put("d", ((V)(50D))).V;
Set(D_1290, "build", Fn((V _arrowThis1298, int _argc1291, V P_1297, V _a1294, V _a1295, V _a1296, V[] _rest1292) => {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(17D)), ((V)(2D)), PL2_1288, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(24D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(16D)), ((V)(4.4)), PLc_1287, Call(pt_38, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4.4)), ((V)(0D)), ((V)(0.72))))).V))).Spread(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis1306, int _argc1299, V i_1305, V _a1302, V _a1303, V _a1304, V[] _rest1300) => {
return Call(box_12, V.Undef, ((V)(((-5.2) + (ToNum(i_1305) * 5.2)))), ((V)(3.6)), ((V)(11.6)), ((V)(4.4)), ((V)(2.2)), ((V)(4D)), ((V)((SEqN(i_1305, (Truthy(on_1282) ? 2D : 0D)) ? "#7fd0ff" : "#f7f4ec"))), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V));
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6.4)), ((V)(0D)), ((V)(2.6)), ((V)(30D)), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(3.6)), ((V)(3D)), PLc_1287, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(12D))).V))).Add(Call(slabX_16, V.Undef, ((V)(3.6)), ((V)(37.5)), ((V)(0D)), ((V)(2.4)), ((V)(1.2)), ((V)(1.2)), PL2_1288)).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(39D)), ((V)(0D)), ((V)(1.9)), ((V)(27D)), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(64D)), ((V)(0D)), ((V)(4.4)), ((V)(5D)), PLc_1287, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(14D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(69D)), ((V)(0D)), ((V)(2.4)), ((V)(5D)), PL2_1288, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(10D))).V))).V;
}, 1, "", true));
Set(D_1290, "fx", Fn((V _arrowThis1314, int _argc1307, V c_1313, V _a1310, V _a1311, V _a1312, V[] _rest1308) => {
V p_1315 = default;
V k_1316 = default;
double NS_1317 = 0;
V th_1318 = default;
V frame_1319 = default;
JsStrBuf f_1320 = null;
V ends_1321 = default;
V defs_1322 = default;
p_1315 = GetC(c_1313, "p", ref _ic[143]);
k_1316 = GetC(c_1313, "k", ref _ic[144]);
NS_1317 = 16D;
th_1318 = Fn((V _arrowThis1330, int _argc1323, V i_1329, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
return ((V)((((A0_1284 * FdLibm.Sin((((2D * PI_41) * ToNum(i_1329)) / NS_1317))) * PI_41) / 180D)));
}, 1, "", true);
frame_1319 = Fn((V _arrowThis1338, int _argc1331, V off_1337, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
V tr_1339 = default;
V sk_1340 = default;
V sc_1341 = default;
tr_1339 = Arr();
sk_1340 = Arr();
sc_1341 = Arr();
Call(rep_24, V.Undef, ((V)((NS_1317 + 1D))), Fn((V _arrowThis1349, int _argc1342, V i_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
V t_1350 = default;
V ph_1351 = default;
Tup d_1352 = default;
V q_1353 = default;
double a_1354 = 0;
double cc_1355 = 0;
t_1350 = Call(th_1318, V.Undef, i_1348);
ph_1351 = t_1350;
d_1352 = new Tup(((V)(FdLibm.Sin(ToNum(Add(t_1350, ((V)((PI_41 / 6D)))))))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(Add(t_1350, ((V)((PI_41 / 6D)))))))));
q_1353 = Call(p_1315, V.Undef, ((V)((ToNum(d_1352.Get(0)) * ToNum(off_1337)))), ((V)(HY_1285)), ((V)((ToNum(d_1352.Get(2)) * ToNum(off_1337)))));
a_1354 = FdLibm.Cos(ToNum(ph_1351));
cc_1355 = ((-ToNum(SA_42)) * FdLibm.Sin(ToNum(ph_1351)));
InvokeC(tr_1339, "push", ref _ic[145], Call(P2_27, V.Undef, q_1353));
InvokeC(sk_1340, "push", ref _ic[146], Call(n4_26, V.Undef, ((V)(((FdLibm.Atan2(cc_1355, a_1354) * 180D) / PI_41)))));
InvokeC(sc_1341, "push", ref _ic[147], ((V)(JsStrBuf.Begin().V(Call(n4_26, V.Undef, ((V)((ToNum(k_1316) * a_1354))))).S(" ").V(Call(n4_26, V.Undef, ((V)((ToNum(k_1316) * ToNum(CA_43)))))).End())));
return default;
}, 1, "", true));
return NewObj(2).Put("o", ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(GetIdx(tr_1339, 0D)).S(")\">").V(Call(atL_54, V.Undef, ((V)("translate")), InvokeC(tr_1339, "join", ref _ic[148], ((V)(";"))), ((V)(T_1283)))).S("<g transform=\"skewY(").V(GetIdx(sk_1340, 0D)).S(")\">").V(Call(atL_54, V.Undef, ((V)("skewY")), InvokeC(sk_1340, "join", ref _ic[149], ((V)(";"))), ((V)(T_1283)))).S("<g transform=\"scale(").V(GetIdx(sc_1341, 0D)).S(")\">").V(Call(atL_54, V.Undef, ((V)("scale")), InvokeC(sc_1341, "join", ref _ic[150], ((V)(";"))), ((V)(T_1283)))).End()))).Put("c", ((V)("</g></g></g>"))).V;
return default;
}, 1, "", true);
f_1320 = new JsStrBuf("");
InvokeC(Arr(((V)((-14D))), ((V)((-11D))), ((V)((-8D))), ((V)((-5D))), ((V)((-2.5)))), "forEach", ref _ic[153], Fn((V _arrowThis1364, int _argc1356, V off_1362, V i_1363, V _a1360, V _a1361, V[] _rest1357) => {
V F_1365 = default;
F_1365 = Call(frame_1319, V.Undef, off_1362);
f_1320.V(GetC(F_1365, "o", ref _ic[151])).S("<circle r=\"").N((SEqN(i_1363, 0D) ? 7.5 : 9.4)).S("\" fill=\"url(#bfM)\" stroke=\"").V(Call(shade_21, V.Undef, PL2_1288, ((V)(0.8)))).S("\" stroke-width=\"0.4\"/>").S((SEqN(i_1363, 4D) ? "<circle r=\"9.4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"0.3\"/>" : "")).V(GetC(F_1365, "c", ref _ic[152]));
return default;
}, 2, "", true));
{
V F_1366 = default;
F_1366 = Call(frame_1319, V.Undef, ((V)((-0.5))));
f_1320.V(GetC(F_1366, "o", ref _ic[154])).S("<circle r=\"").N(R_1286).S("\" fill=\"#dfeaf2\" fill-opacity=\"0.18\" stroke=\"#e7e2d6\" stroke-width=\"1\"/>").V(GetC(F_1366, "c", ref _ic[155]));
}
{
V F_1367 = default;
F_1367 = Call(frame_1319, V.Undef, ((V)(1.5)));
f_1320.V(GetC(F_1367, "o", ref _ic[156])).S("<circle r=\"17\" fill=\"#bfe2f5\" opacity=\"0.25\"/><g>").V(Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)((Truthy(on_1282) ? 0.32 : 0.5))))).V(InvokeC(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis1375, int _argc1368, V i_1374, V _a1371, V _a1372, V _a1373, V[] _rest1369) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0C5 -4.5 15 -6.5 16.4 -0.6C16 4.6 7 5.4 0 0Z\" fill=\"#8fcbef\" fill-opacity=\"0.78\" stroke=\"#5a9cc4\" stroke-width=\"0.35\" transform=\"rotate(").N((ToNum(i_1374) * 120D)).S(")\"/>").End()));
}, 1, "", true)), "join", ref _ic[157], ((V)("")))).S("</g><circle r=\"3.6\" fill=\"").V(PLc_1287).S("\" stroke=\"").V(PL2_1288).S("\" stroke-width=\"0.4\"/>").V(GetC(F_1367, "c", ref _ic[158]));
}
{
V F_1376 = default;
JsStrBuf g_1377 = null;
F_1376 = Call(frame_1319, V.Undef, ((V)(4D)));
g_1377 = new JsStrBuf("");
InvokeC(Arr(((V)(R_1286)), ((V)((R_1286 * 0.74))), ((V)((R_1286 * 0.48)))), "forEach", ref _ic[159], Fn((V _arrowThis1386, int _argc1378, V r_1384, V i_1385, V _a1382, V _a1383, V[] _rest1379) => {
return ((V)(g_1377.S("<circle r=\"").V(Call(f1_23, V.Undef, r_1384)).S("\" fill=\"none\" stroke=\"#f6f3ec\" stroke-width=\"").N((Truthy(i_1385) ? 0.5 : 1.3)).S("\"/>").Str));
}, 2, "", true));
Call(rep_24, V.Undef, ((V)(18D)), Fn((V _arrowThis1394, int _argc1387, V i_1393, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
double a_1395 = 0;
a_1395 = ((ToNum(i_1393) * PI_41) / 9D);
g_1377.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos(a_1395) * 4.2))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin(a_1395) * 4.2))))).S("L").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos(a_1395) * R_1286))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin(a_1395) * R_1286))))).S("\" stroke=\"#f6f3ec\" stroke-width=\"0.45\"/>");
return default;
}, 1, "", true));
g_1377.S("<circle r=\"4.4\" fill=\"").V(PLc_1287).S("\" stroke=\"").V(PL2_1288).S("\" stroke-width=\"0.5\"/><circle r=\"2.6\" fill=\"none\" stroke=\"#7fd0ff\" stroke-width=\"0.6\"/><path d=\"M-12 -14A18 18 0 0 1 8 -16\" stroke=\"#ffffff\" stroke-width=\"0.8\" fill=\"none\" opacity=\"0.7\"/>");
f_1320.V(GetC(F_1376, "o", ref _ic[160])).S(g_1377.Str).V(GetC(F_1376, "c", ref _ic[161]));
}
{
V F_1396 = default;
JsStrBuf g_1397 = null;
F_1396 = Call(frame_1319, V.Undef, ((V)(7.5)));
g_1397 = JsStrBuf.Local("<path d=\"M-3 19L-4.5 27M3 19L4.5 27\" stroke=\"#2fa8b8\" stroke-width=\"1.1\"/><path d=\"M-14 25H14L12 31Q0 33 -12 31Z\" fill=\"#2fa8b8\" stroke=\"#1d7c8a\" stroke-width=\"0.4\"/><path d=\"M-13 26.4H13\" stroke=\"#bff4ff\" stroke-width=\"1.2\" opacity=\"0.8\"/>");
g_1397.S("<g transform=\"translate(0 15)\"><g>").V(Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)((Truthy(on_1282) ? 3.2 : 5D))))).V(InvokeC(Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1405, int _argc1398, V i_1404, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
double a_1406 = 0;
double x_1407 = 0;
double y_1408 = 0;
a_1406 = ((ToNum(i_1404) * PI_41) / 3D);
x_1407 = (FdLibm.Cos(a_1406) * 9D);
y_1408 = (FdLibm.Sin(a_1406) * 9D);
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(Call(f1_23, V.Undef, ((V)((x_1407 * 0.72))))).S(" ").V(Call(f1_23, V.Undef, ((V)((y_1408 * 0.72))))).S("\" stroke=\"#ffc93c\" stroke-width=\"0.9\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_1407)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_1408)))).S("\" r=\"2.6\" fill=\"#dff4ff\" fill-opacity=\"0.35\" stroke=\"#ffc93c\" stroke-width=\"0.8\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[162], ((V)("")))).S("</g><circle r=\"2\" fill=\"#ff9d3c\" stroke=\"#c86a1a\" stroke-width=\"0.3\"/></g>");
f_1320.V(GetC(F_1396, "o", ref _ic[163])).S(g_1397.Str).V(GetC(F_1396, "c", ref _ic[164]));
}
ends_1321 = Arr();
Call(rep_24, V.Undef, ((V)(NB_1289)), Fn((V _arrowThis1416, int _argc1409, V i_1415, V _a1412, V _a1413, V _a1414, V[] _rest1410) => {
double t0_1417 = 0;
double t_1418 = 0;
Tup d_1419 = default;
Tup e1_1420 = default;
V R2_1421 = default;
double L_1422 = 0;
double sw_1423 = 0;
double rise_1424 = 0;
V at_1425 = default;
V P0_1426 = default;
V P1_1427 = default;
V P2a_1428 = default;
double r_1429 = 0;
double b_1430 = 0;
t0_1417 = ((ToNum(i_1415) * T_1283) / NB_1289);
t_1418 = ((((A0_1284 * FdLibm.Sin((((2D * PI_41) * t0_1417) / T_1283))) * PI_41) / 180D) + (PI_41 / 6D));
d_1419 = new Tup(((V)(FdLibm.Sin(t_1418))), ((V)(0D)), ((V)(FdLibm.Cos(t_1418))));
e1_1420 = new Tup(((V)(FdLibm.Cos(t_1418))), ((V)(0D)), ((V)((-FdLibm.Sin(t_1418)))));
R2_1421 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("bub").V(i_1415).End())));
L_1422 = (70D + (ToNum(Call(R2_1421, V.Undef)) * 60D));
sw_1423 = ((ToNum(Call(R2_1421, V.Undef)) - 0.5) * 40D);
rise_1424 = (30D + (ToNum(Call(R2_1421, V.Undef)) * 34D));
at_1425 = FnTup((V _arrowThis1438, int _argc1431, V s2_1437, V _a1434, V _a1435, V _a1436, V[] _rest1432) => {
return new Tup(((V)(((ToNum(d_1419.Get(0)) * (9D + (L_1422 * ToNum(s2_1437)))) + ((ToNum(e1_1420.Get(0)) * sw_1423) * ToNum(s2_1437))))), ((V)(((HY_1285 + 1D) + (rise_1424 * Pow(ToNum(s2_1437), 1.2))))), ((V)(((ToNum(d_1419.Get(2)) * (9D + (L_1422 * ToNum(s2_1437)))) + ((ToNum(e1_1420.Get(2)) * sw_1423) * ToNum(s2_1437))))));
}, 1, "", true);
P0_1426 = CallSpread(p_1315, V.Undef, new ArrBuilder().Spread(Call(at_1425, V.Undef, ((V)(0D)))).V);
P1_1427 = CallSpread(p_1315, V.Undef, new ArrBuilder().Spread(Call(at_1425, V.Undef, ((V)(0.45)))).V);
P2a_1428 = CallSpread(p_1315, V.Undef, new ArrBuilder().Spread(Call(at_1425, V.Undef, ((V)(1D)))).V);
r_1429 = ((2.2 + (ToNum(Call(R2_1421, V.Undef)) * 2.6)) * ToNum(k_1316));
InvokeC(ends_1321, "push", ref _ic[165], P2a_1428);
b_1430 = (-(T_1283 - t0_1417));
f_1320.S("<g transform=\"translate(").V(Call(P2_27, V.Undef, P0_1426)).S(")\">").V(Call(atK_53, V.Undef, ((V)("translate")), Call(pts_60, V.Undef, Arr(P0_1426, P1_1427, P2a_1428, P2a_1428)), ((V)(T_1283)), ((V)("0;0.35;0.72;1")), ((V)(b_1430)))).V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("0;1;0.95;0;0")), ((V)(T_1283)), ((V)("0;0.05;0.66;0.72;1")), ((V)(b_1430)))).S("<g>").V(Call(atK_53, V.Undef, ((V)("scale")), ((V)("0.3;1;1.05;1.3;1.3")), ((V)(T_1283)), ((V)("0;0.12;0.66;0.72;1")), ((V)(b_1430)))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(r_1429)))).S("\" fill=\"url(#bfB)\" stroke=\"#ffffff\" stroke-opacity=\"0.75\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.25 * ToNum(k_1316)))))).S("\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1429) * 0.35))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1429) * 0.4))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_1429 * 0.22))))).S("\" fill=\"#ffffff\" opacity=\"0.9\"/></g></g>");
return default;
}, 1, "", true));
defs_1322 = Add(Call(G_61, V.Undef, ((V)("bfM")), Arr(Arr(((V)(0D)), ((V)("#fbf8f1"))), Arr(((V)(0.6)), PLc_1287), Arr(((V)(1D)), ((V)("#b9b09c")))), NewObj(2).Put("r", ((V)(1D))).Put("a", ((V)("cx=\"38%\" cy=\"32%\" r=\"70%\""))).V), Call(G_61, V.Undef, ((V)("bfB")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.04))), Arr(((V)(0.7)), ((V)("#bfefff")), ((V)(0.12))), Arr(((V)(0.86)), ((V)("#ff9ee0")), ((V)(0.3))), Arr(((V)(1D)), ((V)("#7fe0ff")), ((V)(0.5)))), NewObj(1).Put("r", ((V)(1D))).V));
return NewObj(3).Put("defs", defs_1322).Put("front", ((V)(f_1320.Str))).Put("bb", Call(bbOf_34, V.Undef, InvokeC(ends_1321, "concat", ref _ic[166], Arr(Call(p_1315, V.Undef, ((V)((-24D))), ((V)((HY_1285 + 24D))), ((V)(0D))), Call(p_1315, V.Undef, ((V)(24D)), ((V)((HY_1285 + 24D))), ((V)(0D))), Call(p_1315, V.Undef, ((V)((-20D))), ((V)((HY_1285 - 24D))), ((V)(20D))), Call(p_1315, V.Undef, ((V)(20D)), ((V)((HY_1285 - 24D))), ((V)(20D))), Call(p_1315, V.Undef, ((V)((-18D))), ((V)(0D)), ((V)(18D))), Call(p_1315, V.Undef, ((V)(18D)), ((V)(0D)), ((V)((-18D)))))), ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1290;
return default;
}, 1, "", true));
plume_71 = Fn((V _arrowThis1453, int _argc1439, V o_1445, V dir_1446, V n_1447, V L_1448, V[] _rest1440) => {
V col_1449 = default;
V dur_1450 = default;
V k_1451 = default;
V spread_1452 = default;
col_1449 = (_argc1439 > 4 ? _rest1440[0] : V.Undef);
dur_1450 = (_argc1439 > 5 ? _rest1440[1] : V.Undef);
k_1451 = (_argc1439 > 6 ? _rest1440[2] : V.Undef);
spread_1452 = (_argc1439 > 7 ? _rest1440[3] : V.Undef);
return InvokeC(Call(rep_24, V.Undef, n_1447, Fn((V _arrowThis1461, int _argc1454, V i_1460, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
V R2_1462 = default;
double b_1463 = 0;
double sp_1464 = 0;
V ex_1465 = default;
double ey_1466 = 0;
double r0_1467 = 0;
double r1_1468 = 0;
R2_1462 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("pl").V(i_1460).V(L_1448).End())));
b_1463 = (((-ToNum(i_1460)) * ToNum(dur_1450)) / ToNum(n_1447));
sp_1464 = ((ToNum(Call(R2_1462, V.Undef)) - 0.5) * ToNum((spread_1452 is var _t1469 && Truthy(_t1469) ? _t1469 : ((V)(0.5)))));
ex_1465 = Add(GetIdx(o_1445, 0D), ((V)((ToNum(Add(GetIdx(dir_1446, 0D), ((V)((sp_1464 * ToNum(GetIdx(dir_1446, 1D))))))) * ToNum(L_1448)))));
ey_1466 = (ToNum(Add(GetIdx(o_1445, 1D), ((V)(((ToNum(GetIdx(dir_1446, 1D)) - (sp_1464 * ToNum(GetIdx(dir_1446, 0D)))) * ToNum(L_1448)))))) - (ToNum(L_1448) * 0.15));
r0_1467 = (2D * ToNum(k_1451));
r1_1468 = ((9D + (ToNum(Call(R2_1462, V.Undef)) * 6D)) * ToNum(k_1451));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(o_1445, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(o_1445, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(r0_1467)))).S("\" fill=\"").V(col_1449).S("\" filter=\"url(#fgB)\">").V(Call(an_31, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(o_1445, 0D))).S(";").V(Call(f1_23, V.Undef, ex_1465)).End())), dur_1450, ((V)(b_1463)))).V(Call(an_31, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(o_1445, 1D))).S(";").V(Call(f1_23, V.Undef, ((V)(ey_1466)))).End())), dur_1450, ((V)(b_1463)))).V(Call(an_31, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(r0_1467)))).S(";").V(Call(f1_23, V.Undef, ((V)(r1_1468)))).End())), dur_1450, ((V)(b_1463)))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.85;0.5;0")), dur_1450, ((V)(b_1463)))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _ic[167], ((V)("")));
}, 8, "", true);
FGD_72 = Add(Call(BLUR_33, V.Undef, ((V)("fgB")), ((V)(2.2))), Call(BLUR_33, V.Undef, ((V)("fgb")), ((V)(0.9))));
Set(N_39, "fogMini", Fn((V _arrowThis1477, int _argc1470, V S_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
V on_1478 = default;
V BK_1479 = default;
V OR_1480 = default;
V D_1481 = default;
on_1478 = Call(isOn_57, V.Undef, S_1476);
BK_1479 = ((V)("#1d1d22"));
OR_1480 = ((V)("#ff8a1e"));
D_1481 = NewObj(2).Put("w", ((V)(70D))).Put("d", ((V)(48D))).V;
Set(D_1481, "build", Fn((V _arrowThis1489, int _argc1482, V P_1488, V _a1485, V _a1486, V _a1487, V[] _rest1483) => {
V o_1490 = default;
o_1490 = Arr();
InvokeC(Arr(Arr(((V)((-20D))), ((V)((-11D)))), Arr(((V)(16D)), ((V)((-11D)))), Arr(((V)((-20D))), ((V)(11D))), Arr(((V)(16D)), ((V)(11D)))), "forEach", ref _ic[169], Fn((V _arrowThis1502, int _argc1491, V _a1493, V _a1494, V _a1495, V _a1496, V[] _rest1492) => {
V x_1499 = default;
V z_1501 = default;
{ V _t1497 = ListOf(_a1493);
{ V _t1498 = GetIdx(_t1497, 0D);
x_1499 = _t1498; }
{ V _t1500 = GetIdx(_t1497, 1D);
z_1501 = _t1500; }
}
return InvokeC(o_1490, "push", ref _ic[168], Call(cyl_13, V.Undef, x_1499, ((V)(0D)), z_1501, ((V)(2D)), ((V)(3D)), ((V)("#111114")), NewObj(1).Put("n", ((V)(10D))).V));
}, 1, "", true));
InvokeC(o_1490, "push", ref _ic[170], Call(box_12, V.Undef, ((V)((-2D))), ((V)(3D)), ((V)(0D)), ((V)(44D)), ((V)(20D)), ((V)(30D)), BK_1479, Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(2.5))).V)), Call(box_12, V.Undef, ((V)((-2D))), ((V)(3.4)), ((V)(0D)), ((V)(44.6)), ((V)(3.6)), ((V)(30.6)), OR_1480, Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slabX_16, V.Undef, ((V)(20.4)), ((V)(7D)), ((V)(0D)), ((V)(1D)), ((V)(13D)), ((V)(22D)), ((V)("#2b2b31")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(o_1490, "push", ref _ic[171], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(15D)))).Put("a", ((V)(3.4))).Put("b", ((V)(3.4))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)(20.6)), ((V)(0D))), Arr(((V)(25D)), ((V)(0D)), ((V)(0.92))))).Put("col", CH_44).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(15D)))).Put("a", ((V)(3D))).Put("b", ((V)(3D))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)(25D)), ((V)(0D))), Arr(((V)(26.6)), ((V)(0D)), ((V)(0.8))))).Put("col", ((V)("#c9a046"))).Put("mat", ((V)("metal"))).V));
InvokeC(o_1490, "push", ref _ic[172], Call(box_12, V.Undef, ((V)((-14D))), ((V)(23D)), ((V)(0D)), ((V)(3D)), ((V)(6D)), ((V)(4D)), ((V)("#2a2a30")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(10D)), ((V)(23D)), ((V)(0D)), ((V)(3D)), ((V)(6D)), ((V)(4D)), ((V)("#2a2a30")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slabX_16, V.Undef, ((V)((-2D))), ((V)(28.4)), ((V)(0D)), ((V)(28D)), ((V)(3.2)), ((V)(5D)), ((V)("#2a2a30")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
InvokeC(o_1490, "push", ref _ic[173], Call(box_12, V.Undef, ((V)((-14D))), ((V)(23D)), ((V)((-8D))), ((V)(12D)), ((V)(13D)), ((V)(11D)), ((V)("#e2d8ff")), Call(cer_37, V.Undef, NewObj(2).Put("op", ((V)(0.4))).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)((-14D))), ((V)(23.4)), ((V)((-8D))), ((V)(10.6)), ((V)(8.6)), ((V)(9.6)), ((V)("#8f5bd8")), Call(cer_37, V.Undef, NewObj(2).Put("op", ((V)(0.82))).Put("r", ((V)(1.6))).V)), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(36D)), ((V)((-8D))), ((V)(2.6)), ((V)(2D)), OR_1480, Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)));
InvokeC(o_1490, "push", ref _ic[174], Call(box_12, V.Undef, ((V)(28D)), ((V)(0D)), ((V)(24D)), ((V)(10D)), ((V)(3D)), ((V)(6.4)), ((V)("#26262b")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)), Call(cyl_13, V.Undef, ((V)(26D)), ((V)(3D)), ((V)(24D)), ((V)(1.5)), ((V)(1D)), ((V)("#e8343c")), Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(cyl_13, V.Undef, ((V)(31D)), ((V)(3D)), ((V)(24D)), ((V)(0.7)), ((V)(0.6)), ((V)((Truthy(on_1478) ? "#ffb43c" : "#4fdc6a"))), Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
return o_1490;
return default;
}, 1, "", true));
Set(D_1481, "fx", Fn((V _arrowThis1510, int _argc1503, V c_1509, V _a1506, V _a1507, V _a1508, V[] _rest1504) => {
V p_1511 = default;
V k_1512 = default;
JsStrBuf f_1513 = null;
V SD_1514 = default;
JsStrBuf g_1515 = null;
V rm_1516 = default;
V bd_1517 = default;
V nz_1518 = default;
p_1511 = GetC(c_1509, "p", ref _ic[175]);
k_1512 = GetC(c_1509, "k", ref _ic[176]);
f_1513 = JsStrBuf.Local("");
SD_1514 = Call(plane_29, V.Undef, p_1511, ((V)(15.3)), ((V)(22D)), ((V)((-22D))));
g_1515 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"2\" y=\"3.6\" width=\"40\" height=\"12\" rx=\"1\" fill=\"#26262c\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis1526, int _argc1519, V i_1525, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N((4D + (ToNum(i_1525) * 2.4))).S("\" y=\"5.4\" width=\"1.1\" height=\"8.4\" rx=\"0.5\" fill=\"#0c0c0f\"/>").End()));
}, 1, "", true)), "join", ref _ic[177], ((V)("")))).End());
g_1515.S("<circle cx=\"31.5\" cy=\"9.4\" r=\"5.2\" fill=\"").V(OR_1480).S("\" stroke=\"#b85a10\" stroke-width=\"0.4\"/><path d=\"M31.5 4.2q1.2-1.4 2.2-0.6\" stroke=\"#3a7a2a\" stroke-width=\"0.8\" fill=\"none\"/><path d=\"M29 8l1.4-1.4 1.4 1.4zM32.4 8l1.4-1.4 1.4 1.4zM28.6 11q2.9 2.4 5.8 0l-1 0.8-0.9-0.6-0.9 0.6-0.9-0.6-0.9 0.6z\" fill=\"#2a1406\"/>");
g_1515.S("<path d=\"M22 6q1.4-1.2 2.6 0q1.2-1.2 2.6 0q-1.3 0.2-2.6 1.4q-1.3-1.2-2.6-1.4z\" fill=\"#0c0c0f\"/><path d=\"M38 14q1-0.9 2 0q1-0.9 2 0q-1 0.2-2 1q-1-0.8-2-1z\" fill=\"#0c0c0f\"/>");
g_1515.S("<circle cx=\"40\" cy=\"6\" r=\"0.9\" fill=\"").S((Truthy(on_1478) ? "#ffb43c" : "#4fdc6a")).S("\">").V((Truthy(on_1478) ? Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.2")), ((V)(0.6))) : ((V)("")))).S("</circle>");
f_1513.S("<g transform=\"").V(SD_1514).S("\">").S(g_1515.Str).S("</g>");
rm_1516 = Call(p_1511, V.Undef, ((V)(28D)), ((V)(1.5)), ((V)(21D)));
bd_1517 = Call(p_1511, V.Undef, ((V)((-6D))), ((V)(3.5)), ((V)(15.4)));
f_1513.S("<path d=\"M").V(Call(P2_27, V.Undef, rm_1516)).S("Q").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetIdx(rm_1516, 0D), GetIdx(bd_1517, 0D))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((Max(ToNum(GetIdx(rm_1516, 1D)), ToNum(GetIdx(bd_1517, 1D))) + (10D * ToNum(k_1512))))))).S(" ").V(Call(P2_27, V.Undef, bd_1517)).S("\" fill=\"none\" stroke=\"#111114\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1512)))))).S("\"/>");
nz_1518 = Call(p_1511, V.Undef, ((V)(27D)), ((V)(15D)), ((V)(0D)));
f_1513.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(nz_1518, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(nz_1518, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((1.7 * ToNum(k_1512)))))).S("\" fill=\"#0c0c0f\"/>");
if (Truthy(on_1478)) {
Tup o0_1527 = default;
Tup dv_1528 = default;
double L_1529 = 0;
o0_1527 = CallT(p_1511, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dv_1528 = CallT(p_1511, V.Undef, ((V)(1D)), ((V)(0.05)), ((V)(0.3)));
L_1529 = Hypot((ToNum(dv_1528.Get(0)) - ToNum(o0_1527.Get(0))), (ToNum(dv_1528.Get(1)) - ToNum(o0_1527.Get(1))));
f_1513.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(nz_1518, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(nz_1518, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_1512)))))).S("\" fill=\"#ffb43c\" opacity=\"0.5\" filter=\"url(#fgb)\"/>").V(Call(plume_71, V.Undef, nz_1518, Arr(((V)(((ToNum(dv_1528.Get(0)) - ToNum(o0_1527.Get(0))) / L_1529))), ((V)(((ToNum(dv_1528.Get(1)) - ToNum(o0_1527.Get(1))) / L_1529)))), ((V)(7D)), ((V)((34D * ToNum(k_1512)))), ((V)("#eef1f6")), ((V)(1.6)), k_1512, ((V)(0.5))));
}
return NewObj(3).Put("defs", FGD_72).Put("front", ((V)(f_1513.Str))).Put("bb", Call(bbOf_34, V.Undef, Arr(Call(p_1511, V.Undef, ((V)((-26D))), ((V)(40D)), ((V)((-18D)))), Call(p_1511, V.Undef, ((V)(28D)), ((V)(0D)), ((V)(30D))), Call(p_1511, V.Undef, ((V)((-26D))), ((V)(0D)), ((V)(18D))), Call(p_1511, V.Undef, ((V)(70D)), ((V)(30D)), ((V)(20D)))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_1481;
return default;
}, 1, "", true));
Set(N_39, "hazer", Fn((V _arrowThis1537, int _argc1530, V S_1536, V _a1533, V _a1534, V _a1535, V[] _rest1531) => {
V on_1538 = default;
V UV_1539 = default;
V D_1540 = default;
on_1538 = Call(isOn_57, V.Undef, S_1536);
UV_1539 = ((V)("#9a6bff"));
D_1540 = NewObj(2).Put("w", ((V)(130D))).Put("d", ((V)(80D))).V;
Set(D_1540, "build", Fn((V _arrowThis1548, int _argc1541, V P_1547, V _a1544, V _a1545, V _a1546, V[] _rest1542) => {
V o_1549 = default;
o_1549 = Arr(Call(box_12, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(0D)), ((V)(64D)), ((V)(18D)), ((V)(40D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)((-14D))), ((V)(8.4)), ((V)(20.2)), ((V)(64D)), ((V)(1.2)), ((V)(0.6)), ((V)("#9aa3a8")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(Arr(((V)((-44D))), ((V)(16D))), "forEach", ref _ic[180], Fn((V _arrowThis1557, int _argc1550, V x_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
return InvokeC(Arr(((V)((-19D))), ((V)(19D))), "forEach", ref _ic[179], Fn((V _arrowThis1565, int _argc1558, V z_1564, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
return InvokeC(o_1549, "push", ref _ic[178], Call(box_12, V.Undef, Add(x_1556, ((V)((LtN(x_1556, 0D) ? 1.6 : (-1.6))))), ((V)(0D)), z_1564, ((V)(3.6)), ((V)(18D)), ((V)(3.6)), ((V)("#b9c0c6")), Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-30D))), ((V)(2D))), "forEach", ref _ic[182], Fn((V _arrowThis1573, int _argc1566, V x_1572, V _a1569, V _a1570, V _a1571, V[] _rest1567) => {
return InvokeC(o_1549, "push", ref _ic[181], Call(slab_15, V.Undef, x_1572, ((V)(10.6)), ((V)(20.6)), ((V)(6D)), ((V)(3D)), ((V)(0.8)), ((V)("#b9c0c6")), Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
InvokeC(o_1549, "push", ref _ic[183], Call(box_12, V.Undef, ((V)((-16D))), ((V)(18D)), ((V)(0D)), ((V)(52D)), ((V)(26D)), ((V)(34D)), ((V)("#18191d")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(2.5))).V)), Call(slabX_16, V.Undef, ((V)(10.4)), ((V)(21D)), ((V)(0D)), ((V)(0.8)), ((V)(20D)), ((V)(26D)), ((V)("#22242a")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slabX_16, V.Undef, ((V)((-16D))), ((V)(44D)), ((V)((-12D))), ((V)(30D)), ((V)(3D)), ((V)(4D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)), Call(slabX_16, V.Undef, ((V)((-16D))), ((V)(44D)), ((V)(12D)), ((V)(30D)), ((V)(3D)), ((V)(4D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)));
InvokeC(o_1549, "push", ref _ic[184], Call(box_12, V.Undef, ((V)((-46D))), ((V)(18D)), ((V)((-8D))), ((V)(10D)), ((V)(18D)), ((V)(10D)), ((V)("#f4f6f8")), Call(cer_37, V.Undef, NewObj(2).Put("r", ((V)(3D))).Put("op", ((V)(0.92))).V)), Call(box_12, V.Undef, ((V)((-46D))), ((V)(18.4)), ((V)((-8D))), ((V)(9D)), ((V)(9D)), ((V)(9D)), ((V)("#bfe4ff")), Call(cer_37, V.Undef, NewObj(2).Put("r", ((V)(2.6))).Put("op", ((V)(0.7))).V)), Call(cyl_13, V.Undef, ((V)((-46D))), ((V)(36D)), ((V)((-8D))), ((V)(2.4)), ((V)(2.4)), ((V)("#3f7fc8")), Call(pt_38, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)));
InvokeC(Arr(((V)((-24D))), ((V)(24D))), "forEach", ref _ic[185], Fn((V _arrowThis1581, int _argc1574, V z_1580, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
double x_1582 = 0;
x_1582 = 44D;
Invoke(o_1549, "push", Call(cyl_13, V.Undef, ((V)(x_1582)), ((V)(0D)), z_1580, ((V)(8D)), ((V)(1.6)), ((V)("#1d1e22")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_13, V.Undef, ((V)(x_1582)), ((V)(1.6)), z_1580, ((V)(1.5)), ((V)(28D)), ((V)("#3a3c44")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(box_12, V.Undef, ((V)(x_1582)), ((V)(28D)), z_1580, ((V)(18D)), ((V)(3D)), ((V)(3D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(x_1582)), ((V)(30D)), z_1580, ((V)(7.4)), ((V)(13D)), ((V)("#141418")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(cyl_13, V.Undef, ((V)(x_1582)), ((V)(32D)), z_1580, ((V)(8.2)), ((V)(1.2)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(cyl_13, V.Undef, ((V)(x_1582)), ((V)(37D)), z_1580, ((V)(8.2)), ((V)(1.2)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(cyl_13, V.Undef, ((V)(x_1582)), ((V)(43D)), z_1580, ((V)(6.6)), ((V)(0.8)), ((V)((Truthy(on_1538) ? "#c9a6ff" : "#3a2a6a"))), Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
return default;
}, 1, "", true));
return o_1549;
return default;
}, 1, "", true));
Set(D_1540, "fx", Fn((V _arrowThis1590, int _argc1583, V c_1589, V _a1586, V _a1587, V _a1588, V[] _rest1584) => {
V p_1591 = default;
V k_1592 = default;
JsStrBuf f_1593 = null;
JsStrBuf un_1594 = null;
V FR_1595 = default;
V LC_1596 = default;
V defs_1597 = default;
p_1591 = GetC(c_1589, "p", ref _ic[186]);
k_1592 = GetC(c_1589, "k", ref _ic[187]);
f_1593 = new JsStrBuf("");
un_1594 = new JsStrBuf("");
FR_1595 = Call(surf_55, V.Undef, p_1591, Arr(((V)(10.9)), ((V)(31D)), ((V)(13D))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_1593.S("<g transform=\"").V(FR_1595).S("\"><circle cx=\"13\" cy=\"0\" r=\"9\" fill=\"#0a0a0d\"/><g transform=\"translate(13 0)\"><g>").V((Truthy(on_1538) ? Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(0.25))) : ((V)("")))).V(InvokeC(Call(rep_24, V.Undef, ((V)(5D)), Fn((V _arrowThis1605, int _argc1598, V i_1604, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0C3 -3 7.6 -3 8 0C6 1.6 3 1.2 0 0Z\" fill=\"#3a3c44\" transform=\"rotate(").N((ToNum(i_1604) * 72D)).S(")\"/>").End()));
}, 1, "", true)), "join", ref _ic[188], ((V)("")))).S("</g>").V(InvokeC(Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis1613, int _argc1606, V i_1612, V _a1609, V _a1610, V _a1611, V[] _rest1607) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").N((2.2 + (ToNum(i_1612) * 2.2))).S("\" fill=\"none\" stroke=\"#6a6f78\" stroke-width=\"0.45\"/>").End()));
}, 1, "", true)), "join", ref _ic[189], ((V)("")))).S("<path d=\"M-9 0H9M0 -9V9\" stroke=\"#6a6f78\" stroke-width=\"0.45\"/></g></g>");
LC_1596 = Call(plane_29, V.Undef, p_1591, ((V)(17.4)), ((V)(40D)), ((V)((-38D))));
f_1593.S("<g transform=\"").V(LC_1596).S("\"><rect x=\"2\" y=\"2\" width=\"20\" height=\"8\" rx=\"1\" fill=\"#0a1830\"/><text x=\"12\" y=\"7.6\" text-anchor=\"middle\" font-family=\"Courier New, monospace\" font-weight=\"700\" font-size=\"3.6\" fill=\"#6ac8ff\">").S((Truthy(on_1538) ? "HAZE 80%" : "READY")).V((Truthy(on_1538) ? Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.6")), ((V)(0.8))) : ((V)("")))).S("</text><rect x=\"26\" y=\"3\" width=\"4\" height=\"2.4\" rx=\"0.6\" fill=\"#3a3c44\"/><rect x=\"31\" y=\"3\" width=\"4\" height=\"2.4\" rx=\"0.6\" fill=\"#3a3c44\"/><circle cx=\"40\" cy=\"5\" r=\"1\" fill=\"").S((Truthy(on_1538) ? "#4fdc6a" : "#ff9d3c")).S("\"/>").S("<text x=\"2\" y=\"16\" font-family=\"Arial, sans-serif\" font-weight=\"800\" font-size=\"3\" fill=\"#9aa3a8\" letter-spacing=\"0.6\">HZ-1500</text></g>");
InvokeC(Arr(((V)((-24D))), ((V)(24D))), "forEach", ref _ic[191], Fn((V _arrowThis1622, int _argc1614, V z_1620, V i_1621, V _a1618, V _a1619, V[] _rest1615) => {
Tup o_1623 = default;
o_1623 = CallT(p_1591, V.Undef, ((V)(44D)), ((V)(44D)), z_1620);
if (Truthy(on_1538)) {
double L_1624 = 0;
Tup fl_1625 = default;
L_1624 = (120D * ToNum(k_1592));
f_1593.S("<g opacity=\"0.75\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.75;0.5;0.75")), ((V)(1.4)), ((V)(((-ToNum(i_1621)) * 0.7))))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1623.Get(0)) - (6D * ToNum(k_1592))))))).S(" ").V(Call(f1_23, V.Undef, o_1623.Get(1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1623.Get(0)) - (38D * ToNum(k_1592))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1623.Get(1)) - L_1624))))).S("L").V(Call(f1_23, V.Undef, Add(o_1623.Get(0), ((V)((38D * ToNum(k_1592))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1623.Get(1)) - L_1624))))).S("L").V(Call(f1_23, V.Undef, Add(o_1623.Get(0), ((V)((6D * ToNum(k_1592))))))).S(" ").V(Call(f1_23, V.Undef, o_1623.Get(1))).S("Z\" fill=\"url(#hzU)\"/></g>").V(InvokeC(Call(rep_24, V.Undef, ((V)(12D)), Fn((V _arrowThis1633, int _argc1626, V j_1632, V _a1629, V _a1630, V _a1631, V[] _rest1627) => {
V R2_1634 = default;
V x_1635 = default;
double y_1636 = 0;
R2_1634 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("uv").V(i_1621).V(j_1632).End())));
x_1635 = Add(o_1623.Get(0), ((V)((((ToNum(Call(R2_1634, V.Undef)) - 0.5) * 56D) * ToNum(k_1592)))));
y_1636 = (ToNum(o_1623.Get(1)) - ((20D + (ToNum(Call(R2_1634, V.Undef)) * 90D)) * ToNum(k_1592)));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, x_1635)).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_1636)))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_1592)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#d9ff4f")), ((V)("#ff4fb8")), ((V)("#3ff0ff"))), (ToNum(j_1632) % 3D))).S("\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0;1;0")), Call(n4_26, V.Undef, Add(((V)(1.2)), Call(R2_1634, V.Undef))), ((V)(((-ToNum(Call(R2_1634, V.Undef))) * 2D))))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _ic[190], ((V)(""))));
fl_1625 = CallT(p_1591, V.Undef, ((V)(44D)), ((V)(0D)), z_1620);
un_1594.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1625.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1625.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((40D * ToNum(k_1592)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((40D * ToNum(k_1592)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(UV_1539).S("\" opacity=\"0.3\" filter=\"url(#fgB)\"/>");
}
f_1593.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, o_1623.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, o_1623.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((6.6 * ToNum(k_1592)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((6.6 * ToNum(k_1592)) * ToNum(SA_42)))))).S("\" fill=\"").S((Truthy(on_1538) ? "#e2d4ff" : "#4a3a7a")).S("\" opacity=\"0.9\"/>");
return default;
}, 2, "", true));
if (Truthy(on_1538)) {
Tup o0_1637 = default;
Tup dv_1638 = default;
double L_1639 = 0;
o0_1637 = CallT(p_1591, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dv_1638 = CallT(p_1591, V.Undef, ((V)(1D)), ((V)(0.1)), ((V)(0.35)));
L_1639 = Hypot((ToNum(dv_1638.Get(0)) - ToNum(o0_1637.Get(0))), (ToNum(dv_1638.Get(1)) - ToNum(o0_1637.Get(1))));
f_1593.V(Call(plume_71, V.Undef, Call(p_1591, V.Undef, ((V)(12D)), ((V)(31D)), ((V)(0D))), Arr(((V)(((ToNum(dv_1638.Get(0)) - ToNum(o0_1637.Get(0))) / L_1639))), ((V)(((ToNum(dv_1638.Get(1)) - ToNum(o0_1637.Get(1))) / L_1639)))), ((V)(9D)), ((V)((40D * ToNum(k_1592)))), ((V)("#efeaff")), ((V)(2.2)), k_1592, ((V)(0.9))));
}
defs_1597 = Add(FGD_72, Call(G_61, V.Undef, ((V)("hzU")), Arr(Arr(((V)(0D)), UV_1539, ((V)(0.7))), Arr(((V)(1D)), UV_1539, ((V)(0D)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\""))).V));
return NewObj(4).Put("defs", defs_1597).Put("under", ((V)(un_1594.Str))).Put("front", ((V)(f_1593.Str))).Put("bb", Call(bbOf_34, V.Undef, Arr(Call(p_1591, V.Undef, ((V)((-52D))), ((V)(46D)), ((V)((-22D)))), Call(p_1591, V.Undef, ((V)(54D)), ((V)(44D)), ((V)(32D))), Call(p_1591, V.Undef, ((V)((-48D))), ((V)(0D)), ((V)(22D))), Call(p_1591, V.Undef, ((V)(56D)), ((V)(0D)), ((V)((-32D)))), (Truthy(on_1538) ? Call(p_1591, V.Undef, ((V)(44D)), ((V)(160D)), ((V)(0D))) : Call(p_1591, V.Undef, ((V)(44D)), ((V)(46D)), ((V)(0D))))), ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1540;
return default;
}, 1, "", true));
Set(N_39, "cryoJets", Fn((V _arrowThis1647, int _argc1640, V S_1646, V _a1643, V _a1644, V _a1645, V[] _rest1641) => {
V on_1648 = default;
V JX_1649 = default;
double JZ_1650 = 0;
V D_1651 = default;
on_1648 = Call(isOn_57, V.Undef, S_1646);
JX_1649 = Arr(((V)((-40D))), ((V)(40D)));
JZ_1650 = 10D;
D_1651 = NewObj(2).Put("w", ((V)(130D))).Put("d", ((V)(76D))).V;
Set(D_1651, "build", Fn((V _arrowThis1659, int _argc1652, V P_1658, V _a1655, V _a1656, V _a1657, V[] _rest1653) => {
V o_1660 = default;
o_1660 = Arr();
InvokeC(JX_1649, "forEach", ref _ic[192], Fn((V _arrowThis1668, int _argc1661, V x_1667, V _a1664, V _a1665, V _a1666, V[] _rest1662) => {
return Invoke(o_1660, "push", Call(box_12, V.Undef, x_1667, ((V)(0D)), ((V)(JZ_1650)), ((V)(22D)), ((V)(3D)), ((V)(22D)), ((V)("#1d1e22")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, x_1667, ((V)(3D)), ((V)(JZ_1650)), ((V)(12D)), ((V)(24D)), ((V)(12D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(slab_15, V.Undef, x_1667, ((V)(14D)), ((V)((JZ_1650 + 6.1))), ((V)(8D)), ((V)(6D)), ((V)(0.4)), ((V)("#3f7fc8")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(cyl_13, V.Undef, x_1667, ((V)(27D)), ((V)(JZ_1650)), ((V)(3D)), ((V)(14D)), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, x_1667, ((V)(41D)), ((V)(JZ_1650)), ((V)(3.2)), ((V)(5D)), CH_44, Call(mt_35, V.Undef, NewObj(3).Put("n", ((V)(12D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1.3))))).V)), Call(cyl_13, V.Undef, x_1667, ((V)(46D)), ((V)(JZ_1650)), ((V)(2.2)), ((V)(0.4)), ((V)("#0c0c10")), NewObj(1).Put("n", ((V)(10D))).V));
}, 1, "", true));
Invoke(o_1660, "push", Call(cyl_13, V.Undef, ((V)((-4D))), ((V)(0D)), ((V)((-22D))), ((V)(9.4)), ((V)(76D)), ((V)("#7f8f9c")), Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("shine", ((V)(1D))).V)), Call(ball_14, V.Undef, ((V)((-4D))), ((V)(76D)), ((V)((-22D))), ((V)(9.4)), ((V)("#7f8f9c")), Call(mt_35, V.Undef, NewObj(4).Put("sy", ((V)(0.5))).Put("k", ((V)(5D))).Put("n", ((V)(22D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)((-4D))), ((V)(44D)), ((V)((-22D))), ((V)(9.8)), ((V)(2D)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)), Call(cyl_13, V.Undef, ((V)((-4D))), ((V)(80D)), ((V)((-22D))), ((V)(2.4)), ((V)(6D)), GOLD_45, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((-4D))), ((V)(85D)), ((V)((-22D))), ((V)(8D)), ((V)(2D)), ((V)(2D)), GOLD_45, Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(disc_18, V.Undef, ((V)((-4D))), ((V)(84D)), ((V)((-19.6))), ((V)(3D)), ((V)(1D)), ((V)("#f4f6f8")), NewObj(1).Put("n", ((V)(14D))).V));
Invoke(o_1660, "push", Call(box_12, V.Undef, ((V)(6D)), ((V)(0D)), ((V)(24D)), ((V)(16D)), ((V)(3D)), ((V)(16D)), ((V)("#1d1e22")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(3D)), ((V)(24D)), ((V)(5D)), ((V)(30D)), ((V)("#161618")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(10D)), ((V)(24D)), ((V)(5.4)), ((V)(1.6)), GOLD_45, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(24D)), ((V)(24D)), ((V)(5.4)), ((V)(1.6)), GOLD_45, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(33D)), ((V)(24D)), ((V)(5.8)), ((V)(2D)), GOLD_45, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(34.6)), ((V)(24D)), ((V)(4D)), ((V)(0.5)), ((V)("#0c0c10")), NewObj(1).Put("n", ((V)(14D))).V));
return o_1660;
return default;
}, 1, "", true));
Set(D_1651, "fx", Fn((V _arrowThis1676, int _argc1669, V c_1675, V _a1672, V _a1673, V _a1674, V[] _rest1670) => {
V p_1677 = default;
V k_1678 = default;
JsStrBuf f_1679 = null;
JsStrBuf un_1680 = null;
V t0_1681 = default;
V gg_1682 = default;
V cm_1683 = default;
V defs_1684 = default;
p_1677 = GetC(c_1675, "p", ref _ic[193]);
k_1678 = GetC(c_1675, "k", ref _ic[194]);
f_1679 = new JsStrBuf("");
un_1680 = new JsStrBuf("");
t0_1681 = Call(p_1677, V.Undef, ((V)((-4D))), ((V)(2D)), ((V)((-14D))));
InvokeC(JX_1649, "forEach", ref _ic[195], Fn((V _arrowThis1692, int _argc1685, V x_1691, V _a1688, V _a1689, V _a1690, V[] _rest1686) => {
V j_1693 = default;
j_1693 = Call(p_1677, V.Undef, x_1691, ((V)(2D)), ((V)((JZ_1650 - 8D))));
f_1679.S("<path d=\"M").V(Call(P2_27, V.Undef, t0_1681)).S("Q").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetIdx(t0_1681, 0D), GetIdx(j_1693, 0D))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((Max(ToNum(GetIdx(t0_1681, 1D)), ToNum(GetIdx(j_1693, 1D))) + (8D * ToNum(k_1678))))))).S(" ").V(Call(P2_27, V.Undef, j_1693)).S("\" fill=\"none\" stroke=\"#0e0e12\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1678)))))).S("\"/><path d=\"M").V(Call(P2_27, V.Undef, t0_1681)).S("Q").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetIdx(t0_1681, 0D), GetIdx(j_1693, 0D))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((Max(ToNum(GetIdx(t0_1681, 1D)), ToNum(GetIdx(j_1693, 1D))) + (8D * ToNum(k_1678))))))).S(" ").V(Call(P2_27, V.Undef, j_1693)).S("\" fill=\"none\" stroke=\"#5a5f6a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1678)))))).S("\"/>");
return default;
}, 1, "", true));
gg_1682 = Call(p_1677, V.Undef, ((V)((-4D))), ((V)(84D)), ((V)((-19D))));
f_1679.S("<path d=\"M").V(Call(P2_27, V.Undef, gg_1682)).S("l").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1678)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-1.2) * ToNum(k_1678)))))).S("\" stroke=\"#e8343c\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1678)))))).S("\"/>");
cm_1683 = Call(p_1677, V.Undef, ((V)(6D)), ((V)(35D)), ((V)(24D)));
Call(rep_24, V.Undef, ((V)(8D)), Fn((V _arrowThis1701, int _argc1694, V i_1700, V _a1697, V _a1698, V _a1699, V[] _rest1695) => {
V R2_1702 = default;
R2_1702 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("cf").V(i_1700).End())));
f_1679.S("<rect x=\"").V(Call(f1_23, V.Undef, Add(GetIdx(cm_1683, 0D), ((V)((((ToNum(Call(R2_1702, V.Undef)) - 0.5) * 6D) * ToNum(k_1678))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(cm_1683, 1D)) - ((ToNum(Call(R2_1702, V.Undef)) * 1.5) * ToNum(k_1678))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_1678)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1678)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#ff4f6a")), ((V)("#ffd84f")), ((V)("#3ff0ff")), ((V)("#7dff6a"))), (ToNum(i_1700) % 4D))).S("\"/>");
return default;
}, 1, "", true));
if (Truthy(on_1648)) {
InvokeC(JX_1649, "forEach", ref _ic[197], Fn((V _arrowThis1711, int _argc1703, V x_1709, V i_1710, V _a1707, V _a1708, V[] _rest1704) => {
Tup o_1712 = default;
double H_1713 = 0;
Tup fl_1714 = default;
o_1712 = CallT(p_1677, V.Undef, x_1709, ((V)(46D)), ((V)(JZ_1650)));
H_1713 = (130D * ToNum(k_1678));
f_1679.S("<g>").V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("0;1;1;0;0")), ((V)(2.4)), ((V)("0;0.04;0.28;0.42;1")), ((V)(((-ToNum(i_1710)) * 0.08))))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1712.Get(0)) - (2D * ToNum(k_1678))))))).S(" ").V(Call(f1_23, V.Undef, o_1712.Get(1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1712.Get(0)) - (16D * ToNum(k_1678))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1712.Get(1)) - H_1713))))).S("Q").V(Call(f1_23, V.Undef, o_1712.Get(0))).S(" ").V(Call(f1_23, V.Undef, ((V)(((ToNum(o_1712.Get(1)) - H_1713) - (14D * ToNum(k_1678))))))).S(" ").V(Call(f1_23, V.Undef, Add(o_1712.Get(0), ((V)((16D * ToNum(k_1678))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(o_1712.Get(1)) - H_1713))))).S("L").V(Call(f1_23, V.Undef, Add(o_1712.Get(0), ((V)((2D * ToNum(k_1678))))))).S(" ").V(Call(f1_23, V.Undef, o_1712.Get(1))).S("Z\" fill=\"url(#cjP)\" filter=\"url(#fgb)\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis1722, int _argc1715, V j_1721, V _a1718, V _a1719, V _a1720, V[] _rest1716) => {
double y_1723 = 0;
double w_1724 = 0;
y_1723 = (ToNum(o_1712.Get(1)) - (H_1713 * (0.2 + (ToNum(j_1721) * 0.12))));
w_1724 = ((5D + (ToNum(j_1721) * 2D)) * ToNum(k_1678));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, Add(o_1712.Get(0), ((V)(((NumTruthy((ToNum(j_1721) % 2D)) ? 2D : (-2D)) * ToNum(k_1678))))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_1723)))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(w_1724)))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((w_1724 * 0.7))))).S("\" fill=\"#ffffff\" opacity=\"0.55\" filter=\"url(#fgB)\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[196], ((V)("")))).S("</g>");
fl_1714 = CallT(p_1677, V.Undef, x_1709, ((V)(0D)), ((V)(JZ_1650)));
un_1680.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1714.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1714.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((34D * ToNum(k_1678)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((34D * ToNum(k_1678)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"#bfe8ff\" opacity=\"0.4\" filter=\"url(#fgB)\"/>");
return default;
}, 2, "", true));
Call(rep_24, V.Undef, ((V)(26D)), Fn((V _arrowThis1732, int _argc1725, V i_1731, V _a1728, V _a1729, V _a1730, V[] _rest1726) => {
V R2_1733 = default;
double vx_1734 = 0;
double H_1735 = 0;
V x1_1736 = default;
double y1_1737 = 0;
V x2_1738 = default;
double y2_1739 = 0;
double b_1740 = 0;
R2_1733 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("cft").V(i_1731).End())));
vx_1734 = (((ToNum(Call(R2_1733, V.Undef)) - 0.5) * 120D) * ToNum(k_1678));
H_1735 = ((90D + (ToNum(Call(R2_1733, V.Undef)) * 70D)) * ToNum(k_1678));
x1_1736 = Add(GetIdx(cm_1683, 0D), ((V)((vx_1734 * 0.5))));
y1_1737 = (ToNum(GetIdx(cm_1683, 1D)) - H_1735);
x2_1738 = Add(GetIdx(cm_1683, 0D), ((V)(vx_1734)));
y2_1739 = ((ToNum(GetIdx(cm_1683, 1D)) - (H_1735 * 0.3)) + ((ToNum(Call(R2_1733, V.Undef)) * 30D) * ToNum(k_1678)));
b_1740 = ((-1.2) - (ToNum(Call(R2_1733, V.Undef)) * 0.1));
f_1679.S("<rect x=\"0\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(k_1678)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1678)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#ff4f6a")), ((V)("#ffd84f")), ((V)("#3ff0ff")), ((V)("#7dff6a")), ((V)("#b04bff")), ((V)("#ffffff"))), (ToNum(i_1731) % 6D))).S("\">").V(Call(atK_53, V.Undef, ((V)("translate")), Call(pts_60, V.Undef, Arr(cm_1683, cm_1683, Arr(x1_1736, ((V)(y1_1737))), Arr(x2_1738, ((V)(y2_1739))), Arr(x2_1738, ((V)(y2_1739))))), ((V)(2.4)), ((V)("0;0.5;0.66;0.98;1")), ((V)(b_1740)))).V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("0;0;1;0.9;0")), ((V)(2.4)), ((V)("0;0.5;0.52;0.95;1")), ((V)(b_1740)))).S("</rect>");
return default;
}, 1, "", true));
}
defs_1684 = Add(FGD_72, Call(G_61, V.Undef, ((V)("cjP")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.95))), Arr(((V)(0.7)), ((V)("#e6f6ff")), ((V)(0.55))), Arr(((V)(1D)), ((V)("#e6f6ff")), ((V)(0D)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\""))).V));
return NewObj(4).Put("defs", defs_1684).Put("under", ((V)(un_1680.Str))).Put("front", ((V)(f_1679.Str))).Put("bb", Call(bbOf_34, V.Undef, Arr(Call(p_1677, V.Undef, ((V)((-58D))), ((V)(0D)), ((V)(24D))), Call(p_1677, V.Undef, ((V)(58D)), ((V)(0D)), ((V)(24D))), Call(p_1677, V.Undef, ((V)((-14D))), ((V)(90D)), ((V)((-32D)))), Call(p_1677, V.Undef, ((V)(56D)), ((V)(50D)), ((V)((-4D)))), (Truthy(on_1648) ? Call(p_1677, V.Undef, ((V)(0D)), ((V)(190D)), ((V)(0D))) : Call(p_1677, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)))), (Truthy(on_1648) ? Call(p_1677, V.Undef, ((V)((-90D))), ((V)(120D)), ((V)(20D))) : Call(p_1677, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)))), (Truthy(on_1648) ? Call(p_1677, V.Undef, ((V)(90D)), ((V)(120D)), ((V)(20D))) : Call(p_1677, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))))), ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1651;
return default;
}, 1, "", true));
Set(N_39, "mistMatrix", Fn((V _arrowThis1748, int _argc1741, V S_1747, V _a1744, V _a1745, V _a1746, V[] _rest1742) => {
V on_1749 = default;
V ICE_1750 = default;
V RINGS_1751 = default;
V D_1752 = default;
on_1749 = Call(isOn_57, V.Undef, S_1747);
ICE_1750 = ((V)("#e6f7ff"));
RINGS_1751 = Arr(Arr(((V)(82D)), ((V)(18D)), ((V)(0D))), Arr(((V)(96D)), ((V)(15D)), ((V)(0.9))), Arr(((V)(108D)), ((V)(11D)), ((V)(1.7))));
D_1752 = NewObj(2).Put("w", ((V)(96D))).Put("d", ((V)(96D))).V;
Set(D_1752, "build", Fn((V _arrowThis1760, int _argc1753, V P_1759, V _a1756, V _a1757, V _a1758, V[] _rest1754) => {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(33D)), ((V)(3.4)), ((V)("#0c0b10")), Call(cer_37, V.Undef, NewObj(1).Put("n", ((V)(30D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)), ((V)(31D)), ((V)(10D)), OB2_49, Call(cer_37, V.Undef, NewObj(2).Put("n", ((V)(30D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.9))))).V))).Add(Call(arcW_17, V.Undef, ((V)(0D)), ((V)(7.6)), ((V)(0D)), ((V)(31.4)), ((V)(31.4)), ((V)(0.8)), ((V)(0.9)), ((V)(0D)), ((V)((2D * PI_41))), CG_47, Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(30D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(13.4)), ((V)(0D)), ((V)(28.4)), ((V)(1.4)), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(30D))).Put("shine", ((V)(1D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14.8)), ((V)(0D)), ((V)(26.6)), ((V)(2D)), OB_48, Call(cer_37, V.Undef, NewObj(1).Put("n", ((V)(28D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(16.8)), ((V)(0D)), ((V)(9.6)), ((V)(52D)), OB_48, Call(cer_37, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.08))), Arr(((V)(52D)), ((V)(0D)), ((V)(0.88))))).V))).Spread(InvokeC(Arr(((V)(30D)), ((V)(48D))), "map", ref _ic[198], Fn((V _arrowThis1768, int _argc1761, V y_1767, V _a1764, V _a1765, V _a1766, V[] _rest1762) => {
return Call(cyl_13, V.Undef, ((V)(0D)), y_1767, ((V)(0D)), ((V)((9.9 - ((ToNum(y_1767) - 17D) * 0.004)))), ((V)(1.4)), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("shine", ((V)(1D))).V));
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(68.8)), ((V)(0D)), ((V)(12.4)), ((V)(3D)), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("shine", ((V)(1D))).V))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(71.8)), ((V)(0D)), ((V)(10.4)), ((V)(1.4)), OB_48, Call(cer_37, V.Undef, NewObj(1).Put("n", ((V)(22D))).V))).Add(Call(arcW_17, V.Undef, ((V)(0D)), ((V)(71.8)), ((V)(0D)), ((V)(10.6)), ((V)(10.6)), ((V)(0.5)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_41))), ICE_1750, Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(22D))).V))).V;
}, 1, "", true));
Set(D_1752, "layers", InvokeC(RINGS_1751, "map", ref _ic[199], Fn((V _arrowThis1782, int _argc1769, V _a1771, V _a1772, V _a1773, V _a1774, V[] _rest1770) => {
V y_1777 = default;
V r_1779 = default;
V ph_1781 = default;
{ V _t1775 = ListOf(_a1771);
{ V _t1776 = GetIdx(_t1775, 0D);
y_1777 = _t1776; }
{ V _t1778 = GetIdx(_t1775, 1D);
r_1779 = _t1778; }
{ V _t1780 = GetIdx(_t1775, 2D);
ph_1781 = _t1780; }
}
return NewObj(2).Put("anim", ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -2.4;0 0\" dur=\"3.4s\" begin=\"").N((-ToNum(ph_1781))).S("s\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.42 0 0.58 1;0.42 0 0.58 1\" repeatCount=\"indefinite\"/>").End()))).Put("build", Fn((V _arrowThis1790, int _argc1783, V P_1789, V _a1786, V _a1787, V _a1788, V[] _rest1784) => {
return new ArrBuilder().Add(Call(arcW_17, V.Undef, ((V)(0D)), y_1777, ((V)(0D)), r_1779, r_1779, ((V)(2.4)), ((V)(2.2)), ((V)(0D)), ((V)((2D * PI_41))), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("shine", ((V)(1D))).V))).Add(Call(arcW_17, V.Undef, ((V)(0D)), Add(y_1777, ((V)(2.2))), ((V)(0D)), ((V)((ToNum(r_1779) - 0.4))), ((V)((ToNum(r_1779) - 0.4))), ((V)(1.2)), ((V)(0.4)), ((V)(0D)), ((V)((2D * PI_41))), OB_48, Call(cer_37, V.Undef, NewObj(1).Put("n", ((V)(28D))).V))).Spread(Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1798, int _argc1791, V i_1797, V _a1794, V _a1795, V _a1796, V[] _rest1792) => {
V a_1799 = default;
a_1799 = Add(((V)(((ToNum(i_1797) * PI_41) / 3D))), ph_1781);
return Call(cyl_13, V.Undef, ((V)((FdLibm.Cos(ToNum(a_1799)) * ToNum(r_1779)))), Add(y_1777, ((V)(2.2))), ((V)((FdLibm.Sin(ToNum(a_1799)) * ToNum(r_1779)))), ((V)(0.9)), ((V)(1D)), ICE_1750, Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(8D))).V));
return default;
}, 1, "", true))).V;
}, 1, "build", true)).V;
}, 1, "", true)));
InvokeC(GetC(D_1752, "layers", ref _ic[200]), "push", ref _ic[201], NewObj(2).Put("anim", ((V)("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -3.4;0 0\" dur=\"4.2s\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.42 0 0.58 1;0.42 0 0.58 1\" repeatCount=\"indefinite\"/>"))).Put("build", FnTup((V _arrowThis1807, int _argc1800, V P_1806, V _a1803, V _a1804, V _a1805, V[] _rest1801) => {
return new Tup(Call(ball_14, V.Undef, ((V)(0D)), ((V)(116D)), ((V)(0D)), ((V)(9.4)), ((V)("#eef8ff")), Call(cer_37, V.Undef, NewObj(4).Put("op", ((V)(0.4))).Put("k", ((V)(6D))).Put("n", ((V)(20D))).Put("shine", ((V)(1D))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(120.4)), ((V)(0D)), ((V)(4.4)), ICE_1750, Call(em_40, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(14D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(119.6)), ((V)(0D)), ((V)(9.8)), ((V)(9.8)), ((V)(0.6)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_41))), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("shine", ((V)(1D))).V)));
}, 1, "build", true)).V);
Set(D_1752, "fx", Fn((V _arrowThis1815, int _argc1808, V c_1814, V _a1811, V _a1812, V _a1813, V[] _rest1809) => {
V p_1816 = default;
V k_1817 = default;
JsStrBuf f_1818 = null;
JsStrBuf bk_1819 = null;
JsStrBuf un_1820 = null;
Tup cg_1821 = default;
Tup oc_1822 = default;
double nb_1823 = 0;
Tup fl_1824 = default;
V defs_1825 = default;
p_1816 = GetC(c_1814, "p", ref _ic[202]);
k_1817 = GetC(c_1814, "k", ref _ic[203]);
f_1818 = new JsStrBuf("");
bk_1819 = JsStrBuf.Local("");
un_1820 = JsStrBuf.Local("");
cg_1821 = CallT(p_1816, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(0D)));
bk_1819.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, cg_1821.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, cg_1821.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((30D * ToNum(k_1817)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((70D * ToNum(k_1817)))))).S("\" fill=\"url(#mmH)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)((Truthy(on_1749) ? "0.9;1;0.9" : "0.55;0.75;0.55"))), ((V)(4D)))).S("</ellipse>");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[204], Fn((V _arrowThis1833, int _argc1826, V s_1832, V _a1829, V _a1830, V _a1831, V[] _rest1827) => {
V a_1834 = default;
V b_1835 = default;
a_1834 = Call(p_1816, V.Undef, ((V)((ToNum(s_1832) * 6.6))), ((V)(19D)), ((V)(6.6)));
b_1835 = Call(p_1816, V.Undef, ((V)((ToNum(s_1832) * 6D))), ((V)(66D)), ((V)(6D)));
f_1818.V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, a_1834)).S("L").V(Call(P2_27, V.Undef, b_1835)).End())), (GtN(s_1832, 0D) ? ICE_1750 : CG_47), ((V)((0.45 * ToNum(k_1817)))), ((V)("mmB"))));
return default;
}, 1, "", true));
oc_1822 = CallT(p_1816, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(0D)));
nb_1823 = (Truthy(on_1749) ? 22D : 12D);
Call(rep_24, V.Undef, ((V)(nb_1823)), Fn((V _arrowThis1843, int _argc1836, V i_1842, V _a1839, V _a1840, V _a1841, V[] _rest1837) => {
V R2_1844 = default;
double rx_1845 = 0;
double ry_1846 = 0;
double cy_1847 = 0;
V d_1848 = default;
double r_1849 = 0;
double b_1850 = 0;
V path_1851 = default;
R2_1844 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("mb").V(i_1842).End())));
rx_1845 = ((16D + (ToNum(Call(R2_1844, V.Undef)) * 18D)) * ToNum(k_1817));
ry_1846 = (rx_1845 * 0.32);
cy_1847 = (ToNum(oc_1822.Get(1)) - (((ToNum(Call(R2_1844, V.Undef)) * 26D) - 10D) * ToNum(k_1817)));
d_1848 = Call(n4_26, V.Undef, ((V)((6D + (ToNum(Call(R2_1844, V.Undef)) * 6D)))));
r_1849 = ((1.4 + (ToNum(Call(R2_1844, V.Undef)) * 2.4)) * ToNum(k_1817));
b_1850 = ((-ToNum(Call(R2_1844, V.Undef))) * ToNum(d_1848));
path_1851 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_23, V.Undef, ((V)((ToNum(oc_1822.Get(0)) - rx_1845))))).S(" ").V(Call(f1_23, V.Undef, ((V)(cy_1847)))).S("A").V(Call(f1_23, V.Undef, ((V)(rx_1845)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1846)))).S(" 0 1 0 ").V(Call(f1_23, V.Undef, Add(oc_1822.Get(0), ((V)(rx_1845))))).S(" ").V(Call(f1_23, V.Undef, ((V)(cy_1847)))).S("A").V(Call(f1_23, V.Undef, ((V)(rx_1845)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1846)))).S(" 0 1 0 ").V(Call(f1_23, V.Undef, ((V)((ToNum(oc_1822.Get(0)) - rx_1845))))).S(" ").V(Call(f1_23, V.Undef, ((V)(cy_1847)))).End()));
f_1818.S("<g><animateMotion dur=\"").V(d_1848).S("s\" begin=\"").V(Call(n4_26, V.Undef, ((V)(b_1850)))).S("s\" repeatCount=\"indefinite\" path=\"").V(path_1851).S("\"/>").V(Call(anK_51, V.Undef, ((V)("opacity")), ((V)("1;1;0.25;0.25;1")), d_1848, ((V)("0;0.44;0.54;0.94;1")), ((V)(b_1850)))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(r_1849)))).S("\" fill=\"url(#mmBb)\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.2 * ToNum(k_1817)))))).S("\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1849) * 0.35))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-r_1849) * 0.4))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_1849 * 0.24))))).S("\" fill=\"#ffffff\" opacity=\"0.9\"/></g>");
return default;
}, 1, "", true));
if (Truthy(on_1749)) {
InvokeC(RINGS_1751, "forEach", ref _ic[205], Fn((V _arrowThis1866, int _argc1852, V _a1854, V j_1858, V _a1856, V _a1857, V[] _rest1853) => {
V y_1861 = default;
V r_1863 = default;
V ph_1865 = default;
{ V _t1859 = ListOf(_a1854);
{ V _t1860 = GetIdx(_t1859, 0D);
y_1861 = _t1860; }
{ V _t1862 = GetIdx(_t1859, 1D);
r_1863 = _t1862; }
{ V _t1864 = GetIdx(_t1859, 2D);
ph_1865 = _t1864; }
}
return Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1874, int _argc1867, V i_1873, V _a1870, V _a1871, V _a1872, V[] _rest1868) => {
V a_1875 = default;
V q_1876 = default;
V ex_1877 = default;
double ey_1878 = 0;
double b_1879 = 0;
a_1875 = Add(((V)(((ToNum(i_1873) * PI_41) / 3D))), ph_1865);
q_1876 = Call(p_1816, V.Undef, ((V)((FdLibm.Cos(ToNum(a_1875)) * ToNum(r_1863)))), Add(y_1861, ((V)(2.4))), ((V)((FdLibm.Sin(ToNum(a_1875)) * ToNum(r_1863)))));
ex_1877 = Add(GetIdx(q_1876, 0D), ((V)(((FdLibm.Cos((ToNum(a_1875) - (PI_41 / 6D))) * 22D) * ToNum(k_1817)))));
ey_1878 = ((ToNum(GetIdx(q_1876, 1D)) - (10D * ToNum(k_1817))) + ((FdLibm.Sin(ToNum(a_1875)) * 8D) * ToNum(k_1817)));
b_1879 = (-((ToNum(i_1873) * 0.4) + (ToNum(j_1858) * 0.2)));
f_1818.S("<path d=\"M").V(Call(P2_27, V.Undef, q_1876)).S("q").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(k_1817)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-6D) * ToNum(k_1817)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(ex_1877) - ToNum(GetIdx(q_1876, 0D))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ey_1878 - ToNum(GetIdx(q_1876, 1D))))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_1817)))))).S("\" stroke-linecap=\"round\" opacity=\"0\" filter=\"url(#mmB)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), ((V)(2.4)), ((V)(b_1879)))).V(Call(an_31, V.Undef, ((V)("stroke-width")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1D * ToNum(k_1817)))))).S(";").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1817)))))).End())), ((V)(2.4)), ((V)(b_1879)))).S("</path>");
return default;
}, 1, "", true));
}, 2, "", true));
}
fl_1824 = CallT(p_1816, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_1820.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1824.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1824.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((60D * ToNum(k_1817)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((60D * ToNum(k_1817)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(CG_47).S("\" opacity=\"").N((Truthy(on_1749) ? 0.3 : 0.16)).S("\" filter=\"url(#mmB)\"/>");
defs_1825 = Add(Add(Call(BLUR_33, V.Undef, ((V)("mmB")), ((V)(1.2))), Call(G_61, V.Undef, ((V)("mmH")), Arr(Arr(((V)(0D)), ICE_1750, ((V)(0.45))), Arr(((V)(0.6)), ((V)("#bcd8ff")), ((V)(0.12))), Arr(((V)(1D)), ((V)("#bcd8ff")), ((V)(0D)))), NewObj(1).Put("r", ((V)(1D))).V)), Call(G_61, V.Undef, ((V)("mmBb")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.04))), Arr(((V)(0.7)), ((V)("#cfeeff")), ((V)(0.14))), Arr(((V)(0.86)), ((V)("#f6c8ff")), ((V)(0.32))), Arr(((V)(1D)), ((V)("#9fe6ff")), ((V)(0.52)))), NewObj(1).Put("r", ((V)(1D))).V));
return NewObj(5).Put("defs", defs_1825).Put("under", ((V)(un_1820.Str))).Put("back", ((V)(bk_1819.Str))).Put("front", ((V)(f_1818.Str))).Put("bb", Call(bbOf_34, V.Undef, Arr(Call(p_1816, V.Undef, ((V)((-36D))), ((V)(160D)), ((V)(0D))), Call(p_1816, V.Undef, ((V)(36D)), ((V)(160D)), ((V)(0D))), Call(p_1816, V.Undef, ((V)((-36D))), ((V)(0D)), ((V)(36D))), Call(p_1816, V.Undef, ((V)(36D)), ((V)(0D)), ((V)((-36D)))), Call(p_1816, V.Undef, ((V)((-36D))), ((V)(0D)), ((V)((-36D)))), Call(p_1816, V.Undef, ((V)(36D)), ((V)(0D)), ((V)(36D)))), ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1752;
return default;
}, 1, "", true));
Set(N_39, "bassReactor", Fn((V _arrowThis1887, int _argc1880, V S_1886, V _a1883, V _a1884, V _a1885, V[] _rest1881) => {
V play_1888 = default;
V ICE_1889 = default;
V WARM_1890 = default;
double TX_1891 = 0;
double TZ_1892 = 0;
V GM_1893 = default;
V DRV_1894 = default;
V D_1895 = default;
play_1888 = Call(isPlay_56, V.Undef, S_1886);
ICE_1889 = ((V)("#e8f4ff"));
WARM_1890 = ((V)("#f2d9a6"));
TX_1891 = 44D;
TZ_1892 = (-6D);
GM_1893 = ((V)("#3a3c44"));
DRV_1894 = Arr(((V)(26D)), ((V)(52D)), ((V)(78D)));
D_1895 = NewObj(2).Put("w", ((V)(150D))).Put("d", ((V)(70D))).V;
Set(D_1895, "build", Fn((V _arrowThis1903, int _argc1896, V P_1902, V _a1899, V _a1900, V _a1901, V[] _rest1897) => {
V o_1904 = default;
o_1904 = Arr();
InvokeC(Arr(((V)((-TX_1891))), ((V)(TX_1891))), "forEach", ref _ic[212], Fn((V _arrowThis1912, int _argc1905, V x_1911, V _a1908, V _a1909, V _a1910, V[] _rest1906) => {
InvokeC(o_1904, "push", ref _ic[206], Call(box_12, V.Undef, x_1911, ((V)(0D)), ((V)(TZ_1892)), ((V)(29D)), ((V)(4D)), ((V)(29D)), ((V)("#0c0c10")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, x_1911, ((V)(4D)), ((V)(TZ_1892)), ((V)(24D)), ((V)(96D)), ((V)(24D)), OB_48, Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(6D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[208], Fn((V _arrowThis1920, int _argc1913, V s_1919, V _a1916, V _a1917, V _a1918, V[] _rest1914) => {
return Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis1928, int _argc1921, V i_1927, V _a1924, V _a1925, V _a1926, V[] _rest1922) => {
return InvokeC(o_1904, "push", ref _ic[207], Call(box_12, V.Undef, Add(x_1911, ((V)((ToNum(s_1919) * 12.6)))), ((V)((14D + (ToNum(i_1927) * 13.6)))), ((V)(TZ_1892)), ((V)(1.8)), ((V)(8D)), ((V)(19D)), GM_1893, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
}, 1, "", true));
InvokeC(o_1904, "push", ref _ic[209], Call(box_12, V.Undef, x_1911, ((V)(100D)), ((V)(TZ_1892)), ((V)(25.6)), ((V)(3D)), ((V)(25.6)), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(3D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, x_1911, ((V)(99.6)), ((V)(TZ_1892)), ((V)(26D)), ((V)(0.6)), ((V)(26D)), CG_47, Call(em_40, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(cyl_13, V.Undef, x_1911, ((V)(103D)), ((V)(TZ_1892)), ((V)(7.4)), ((V)(6D)), ((V)("#0c0c10")), Call(cer_37, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1.1))))).V)), Call(cyl_13, V.Undef, x_1911, ((V)(108.6)), ((V)(TZ_1892)), ((V)(8.4)), ((V)(1.2)), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("shine", ((V)(1D))).V)));
InvokeC(DRV_1894, "forEach", ref _ic[211], Fn((V _arrowThis1936, int _argc1929, V y_1935, V _a1932, V _a1933, V _a1934, V[] _rest1930) => {
return InvokeC(o_1904, "push", ref _ic[210], Call(disc_18, V.Undef, x_1911, y_1935, ((V)((TZ_1892 + 12D))), ((V)(8.8)), ((V)(1D)), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("shine", ((V)(1D))).V)), Call(disc_18, V.Undef, x_1911, y_1935, ((V)((TZ_1892 + 13D))), ((V)(7.2)), ((V)(0.8)), ((V)("#0a0a0e")), Call(cer_37, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)), Call(disc_18, V.Undef, x_1911, y_1935, ((V)((TZ_1892 + 13.8))), ((V)(2.6)), ((V)(1.4)), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_1904, "push", ref _ic[213], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(21D)), ((V)(3D)), ((V)("#0c0c10")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(28D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(4D)), ((V)(18D)), ((V)(6D)), OB2_49, Call(cer_37, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.86))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(9D)), ((V)(4D)), ((V)(15.4)), ((V)(1D)), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("shine", ((V)(1D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(4D)), ((V)(12D)), ((V)(12D)), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)((2D * PI_41))), ICE_1889, Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(26D))).V)));
return o_1904;
return default;
}, 1, "", true));
Set(D_1895, "layers", Arr(NewObj(2).Put("anim", ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -3;0 0\" dur=\"").N((Truthy(play_1888) ? 0.9 : 3.6)).S("s\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.42 0 0.58 1;0.42 0 0.58 1\" repeatCount=\"indefinite\"/>").End()))).Put("build", FnTup((V _arrowThis1944, int _argc1937, V P_1943, V _a1940, V _a1941, V _a1942, V[] _rest1938) => {
return new Tup(Call(ball_14, V.Undef, ((V)(0D)), ((V)(21D)), ((V)(4D)), ((V)(15D)), ((V)("#0d0d12")), Call(cer_37, V.Undef, NewObj(3).Put("k", ((V)(8D))).Put("n", ((V)(24D))).Put("shine", ((V)(1D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(35.2)), ((V)(4D)), ((V)(15.3)), ((V)(15.3)), ((V)(0.9)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_41))), TI_46, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("shine", ((V)(1D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(36.6)), ((V)(4D)), ((V)(15.4)), ((V)(15.4)), ((V)(0.4)), ((V)(0.3)), ((V)(0D)), ((V)((2D * PI_41))), WARM_1890, Call(em_40, V.Undef, NewObj(1).Put("n", ((V)(28D))).V)));
}, 1, "build", true)).V));
Set(D_1895, "fx", Fn((V _arrowThis1952, int _argc1945, V c_1951, V _a1948, V _a1949, V _a1950, V[] _rest1946) => {
V p_1953 = default;
V k_1954 = default;
JsStrBuf f_1955 = null;
JsStrBuf un_1956 = null;
V sp_1957 = default;
Tup fl_1958 = default;
V defs_1959 = default;
p_1953 = GetC(c_1951, "p", ref _ic[214]);
k_1954 = GetC(c_1951, "k", ref _ic[215]);
f_1955 = new JsStrBuf("");
un_1956 = JsStrBuf.Local("");
InvokeC(Arr(((V)((-TX_1891))), ((V)(TX_1891))), "forEach", ref _ic[218], Fn((V _arrowThis1968, int _argc1960, V x_1966, V i_1967, V _a1964, V _a1965, V[] _rest1961) => {
V a_1969 = default;
V b_1970 = default;
Tup tp_1971 = default;
a_1969 = Call(p_1953, V.Undef, x_1966, ((V)(8D)), ((V)((TZ_1892 + 12.3))));
b_1970 = Call(p_1953, V.Undef, x_1966, ((V)(96D)), ((V)((TZ_1892 + 12.3))));
f_1955.V(Call(glowL_62, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P2_27, V.Undef, Call(p_1953, V.Undef, ((V)((ToNum(x_1966) - 9.6))), ((V)(9D)), ((V)((TZ_1892 + 12.3)))))).S("L").V(Call(P2_27, V.Undef, Call(p_1953, V.Undef, ((V)((ToNum(x_1966) - 9.6))), ((V)(94D)), ((V)((TZ_1892 + 12.3)))))).End())), ICE_1889, ((V)((0.4 * ToNum(k_1954)))), ((V)("brB"))));
InvokeC(DRV_1894, "forEach", ref _ic[217], Fn((V _arrowThis1980, int _argc1972, V y_1978, V j_1979, V _a1976, V _a1977, V[] _rest1973) => {
V g_1981 = default;
g_1981 = Call(plane_29, V.Undef, p_1953, ((V)((TZ_1892 + 14.2))), y_1978, x_1966);
f_1955.S("<g transform=\"").V(g_1981).S("\"><circle r=\"7.2\" fill=\"url(#brC)\"/><circle r=\"2.2\" fill=\"").V((Truthy(play_1888) ? ICE_1889 : ((V)("#3a3c44")))).S("\" opacity=\"").N((Truthy(play_1888) ? 0.9 : 0.6)).S("\">").V((Truthy(play_1888) ? Call(an_31, V.Undef, ((V)("r")), ((V)("1.8;3;1.8")), ((V)(0.45)), ((V)(((-ToNum(j_1979)) * 0.15)))) : ((V)("")))).S("</circle>").V((Truthy(play_1888) ? InvokeC(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis1989, int _argc1982, V r2_1988, V _a1985, V _a1986, V _a1987, V[] _rest1983) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"8\" fill=\"none\" stroke=\"").V((SEqN(j_1979, 1D) ? WARM_1890 : ICE_1889)).S("\" stroke-width=\"0.6\">").V(Call(an_31, V.Undef, ((V)("r")), ((V)("8;36")), ((V)(1.35)), ((V)((((-ToNum(r2_1988)) * 0.45) - (ToNum(j_1979) * 0.2)))))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(1.35)), ((V)((((-ToNum(r2_1988)) * 0.45) - (ToNum(j_1979) * 0.2)))))).S("</circle>").End()));
}, 1, "", true)), "join", ref _ic[216], ((V)(""))) : ((V)("")))).S("</g>");
return default;
}, 2, "", true));
tp_1971 = CallT(p_1953, V.Undef, x_1966, ((V)(109D)), ((V)(TZ_1892)));
if (Truthy(play_1888)) {
f_1955.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(tp_1971.Get(0)) - (4D * ToNum(k_1954))))))).S(" ").V(Call(f1_23, V.Undef, tp_1971.Get(1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(tp_1971.Get(0)) - (16D * ToNum(k_1954))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(tp_1971.Get(1)) - (90D * ToNum(k_1954))))))).S("L").V(Call(f1_23, V.Undef, Add(tp_1971.Get(0), ((V)((16D * ToNum(k_1954))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(tp_1971.Get(1)) - (90D * ToNum(k_1954))))))).S("L").V(Call(f1_23, V.Undef, Add(tp_1971.Get(0), ((V)((4D * ToNum(k_1954))))))).S(" ").V(Call(f1_23, V.Undef, tp_1971.Get(1))).S("Z\" fill=\"url(#brBeam)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("1;0.4;1")), ((V)(0.9)), ((V)(((-ToNum(i_1967)) * 0.45))))).S("</path>");
}
return default;
}, 2, "", true));
sp_1957 = Call(p_1953, V.Undef, ((V)(0D)), ((V)(21D)), ((V)(4D)));
f_1955.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(sp_1957, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(sp_1957, 1D)) - (3D * ToNum(k_1954))))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((26D * ToNum(k_1954)))))).S("\" fill=\"none\" stroke=\"").V(ICE_1889).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_1954)))))).S("\" opacity=\"0.4\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1954)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_1954)))))).S("\">").V(Call(atL_54, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(P2_27, V.Undef, sp_1957)).S(";360 ").V(Call(P2_27, V.Undef, sp_1957)).End())), ((V)((Truthy(play_1888) ? 4D : 16D))))).S("</circle>");
un_1956.S("<g transform=\"").V(Call(planeH_30, V.Undef, p_1953, ((V)(0.5)), ((V)(0D)), ((V)(4D)))).S("\">").V(InvokeC(Call(rep_24, V.Undef, ((V)((Truthy(play_1888) ? 4D : 2D))), Fn((V _arrowThis1997, int _argc1990, V j_1996, V _a1993, V _a1994, V _a1995, V[] _rest1991) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"20\" ry=\"20\" fill=\"none\" stroke=\"").V((NumTruthy((ToNum(j_1996) % 2D)) ? WARM_1890 : ICE_1889)).S("\" stroke-width=\"1.1\">").V(Call(an_31, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().S("20;").N((Truthy(play_1888) ? 90D : 46D)).End())), ((V)((Truthy(play_1888) ? 1.8 : 4D))), ((V)(((-ToNum(j_1996)) * (Truthy(play_1888) ? 0.45 : 2D)))))).V(Call(an_31, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().S("20;").N((Truthy(play_1888) ? 90D : 46D)).End())), ((V)((Truthy(play_1888) ? 1.8 : 4D))), ((V)(((-ToNum(j_1996)) * (Truthy(play_1888) ? 0.45 : 2D)))))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.7;0")), ((V)((Truthy(play_1888) ? 1.8 : 4D))), ((V)(((-ToNum(j_1996)) * (Truthy(play_1888) ? 0.45 : 2D)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _ic[219], ((V)("")))).S("</g>");
fl_1958 = CallT(p_1953, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_1956.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_1958.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_1958.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((86D * ToNum(k_1954)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((86D * ToNum(k_1954)) * ToNum(SA_42)) * 0.55))))).S("\" fill=\"").V(ICE_1889).S("\" opacity=\"").N((Truthy(play_1888) ? 0.24 : 0.12)).S("\" filter=\"url(#brB)\"/>");
defs_1959 = Add(Add(Call(BLUR_33, V.Undef, ((V)("brB")), ((V)(1.2))), Call(G_61, V.Undef, ((V)("brC")), Arr(Arr(((V)(0D)), ((V)("#2a2c34"))), Arr(((V)(0.7)), ((V)("#0a0a0e"))), Arr(((V)(1D)), ((V)("#000000")))), NewObj(1).Put("r", ((V)(1D))).V)), Call(G_61, V.Undef, ((V)("brBeam")), Arr(Arr(((V)(0D)), ICE_1889, ((V)(0.55))), Arr(((V)(1D)), ICE_1889, ((V)(0D)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\""))).V));
return NewObj(4).Put("defs", defs_1959).Put("under", ((V)(un_1956.Str))).Put("front", ((V)(f_1955.Str))).Put("bb", Call(bbOf_34, V.Undef, Arr(Call(p_1953, V.Undef, ((V)(((-TX_1891) - 16D))), ((V)(112D)), ((V)((TZ_1892 - 14D)))), Call(p_1953, V.Undef, ((V)((TX_1891 + 16D))), ((V)(112D)), ((V)((TZ_1892 - 14D)))), Call(p_1953, V.Undef, ((V)(((-TX_1891) - 16D))), ((V)(0D)), ((V)((TZ_1892 + 16D)))), Call(p_1953, V.Undef, ((V)((TX_1891 + 16D))), ((V)(0D)), ((V)((TZ_1892 + 16D)))), Call(p_1953, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(40D))), (Truthy(play_1888) ? Call(p_1953, V.Undef, ((V)((-TX_1891))), ((V)(200D)), ((V)(TZ_1892))) : Call(p_1953, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)))), (Truthy(play_1888) ? Call(p_1953, V.Undef, ((V)(TX_1891)), ((V)(200D)), ((V)(TZ_1892))) : Call(p_1953, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))))), ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1895;
return default;
}, 1, "", true));
DJV_73 = NewObj(8).Put("table", NewObj(2).Put("body", ((V)("table"))).Put("gear", ((V)("ctrl"))).V).Put("plywood", NewObj(2).Put("body", ((V)("ply"))).Put("gear", ((V)("tt"))).V).Put("truss", NewObj(2).Put("body", ((V)("truss"))).Put("gear", ((V)("cdj"))).V).Put("altar", NewObj(2).Put("body", ((V)("altar"))).Put("gear", ((V)("cdj"))).V).Put("cyber", NewObj(2).Put("body", ((V)("cyber"))).Put("gear", ((V)("holo"))).V).Put("ctrl", NewObj(2).Put("body", ((V)("desk"))).Put("gear", ((V)("ctrl"))).V).Put("vinyl", NewObj(2).Put("body", ((V)("desk"))).Put("gear", ((V)("tt"))).V).Put("quad", NewObj(2).Put("body", ((V)("deskW"))).Put("gear", ((V)("cdj4"))).V).V;
Set(N_39, "djBooth", Fn((V _arrowThis2005, int _argc1998, V S_2004, V _a2001, V _a2002, V _a2003, V[] _rest1999) => {
V V_2006 = default;
V play_2007 = default;
double W_2008 = 0;
double HW_2009 = 0;
double DD_2010 = 0;
double TOP_2011 = 0;
V LUX_2012 = default;
V CY_2013 = default;
V MG_2014 = default;
V BRS_2015 = default;
V decks_2016 = default;
double DZ_2017 = 0;
double DR_2018 = 0;
double DY_2019 = 0;
V D_2020 = default;
V_2006 = (GetK(DJV_73, GetC(S_2004, "v", ref _ic[220])) is var _t2021 && Truthy(_t2021) ? _t2021 : GetC(DJV_73, "plywood", ref _ic[221]));
play_2007 = Call(isPlay_56, V.Undef, S_2004);
W_2008 = (SEqS(GetC(V_2006, "body", ref _ic[222]), "deskW") ? 140D : 124D);
HW_2009 = (W_2008 / 2D);
DD_2010 = 50D;
TOP_2011 = 40D;
LUX_2012 = (((SEqS(GetC(V_2006, "body", ref _ic[223]), "altar") || SEqS(GetC(V_2006, "body", ref _ic[224]), "cyber")) || SEqS(GetC(V_2006, "body", ref _ic[225]), "deskW")) ? V.True : V.False);
CY_2013 = ((V)((Truthy(LUX_2012) ? "#ffcf8a" : "#3ff0ff")));
MG_2014 = ((V)((Truthy(LUX_2012) ? "#ff9a8a" : "#ff4fb8")));
BRS_2015 = ((V)("#c8a050"));
decks_2016 = (SEqS(GetC(V_2006, "gear", ref _ic[228]), "cdj4") ? Arr(((V)((-58D))), ((V)((-30D))), ((V)(30D)), ((V)(58D))) : (SEqS(GetC(V_2006, "gear", ref _ic[227]), "tt") ? Arr(((V)((-34D))), ((V)(34D))) : (SEqS(GetC(V_2006, "gear", ref _ic[226]), "ctrl") ? Arr(((V)((-22D))), ((V)(22D))) : Arr(((V)((-32D))), ((V)(32D))))));
DZ_2017 = 2D;
DR_2018 = (SEqS(GetC(V_2006, "gear", ref _ic[230]), "tt") ? 12D : (SEqS(GetC(V_2006, "gear", ref _ic[229]), "ctrl") ? 9D : 10.5));
DY_2019 = (TOP_2011 + (SEqS(GetC(V_2006, "gear", ref _ic[233]), "tt") ? 6.6 : (SEqS(GetC(V_2006, "gear", ref _ic[232]), "ctrl") ? 3.4 : (SEqS(GetC(V_2006, "gear", ref _ic[231]), "holo") ? 3.6 : 7D))));
D_2020 = NewObj(2).Put("w", ((V)((W_2008 + 8D)))).Put("d", ((V)((DD_2010 + 10D)))).V;
Set(D_2020, "build", Fn((V _arrowThis2029, int _argc2022, V P_2028, V _a2025, V _a2026, V _a2027, V[] _rest2023) => {
V o_2030 = default;
V b_2031 = default;
V g_2032 = default;
o_2030 = Arr();
b_2031 = GetC(V_2006, "body", ref _ic[234]);
if (SEqS(b_2031, "table")) {
InvokeC(o_2030, "push", ref _ic[235], Call(box_12, V.Undef, ((V)(0D)), ((V)(36.6)), ((V)(0D)), ((V)(W_2008)), ((V)(3D)), ((V)(DD_2010)), ((V)("#ecebe6")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(34.6)), ((V)(0D)), ((V)((W_2008 - 8D))), ((V)(2D)), ((V)((DD_2010 - 6D))), ((V)("#8a8f96")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[239], Fn((V _arrowThis2040, int _argc2033, V s_2039, V _a2036, V _a2037, V _a2038, V[] _rest2034) => {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[237], Fn((V _arrowThis2048, int _argc2041, V t_2047, V _a2044, V _a2045, V _a2046, V[] _rest2042) => {
return InvokeC(o_2030, "push", ref _ic[236], Call(cyl_13, V.Undef, ((V)((ToNum(s_2039) * (HW_2009 - 8D)))), ((V)(0D)), ((V)((ToNum(t_2047) * 19D))), ((V)(1.3)), ((V)(34.6)), ((V)("#9aa1a8")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 1, "", true));
InvokeC(o_2030, "push", ref _ic[238], Call(box_12, V.Undef, ((V)((ToNum(s_2039) * (HW_2009 - 8D)))), ((V)(8D)), ((V)(0D)), ((V)(1.6)), ((V)(1.6)), ((V)(38D)), ((V)("#9aa1a8")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
return default;
}, 1, "", true));
InvokeC(o_2030, "push", ref _ic[240], Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(((DD_2010 / 2D) + 0.6))), ((V)((W_2008 - 6D))), ((V)(30D)), ((V)(0.6)), ((V)("#f1ece0")), NewObj(3).Put("r", ((V)(1D))).Put("soft", ((V)(1D))).Put("mat", ((V)("fab"))).V));
} else {
if (SEqS(b_2031, "ply")) {
InvokeC(o_2030, "push", ref _ic[241], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_2008)), ((V)(38D)), ((V)(DD_2010)), ((V)("#d9b98a")), Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)((W_2008 + 2D))), ((V)(2D)), ((V)((DD_2010 + 2D))), ((V)("#c49a62")), Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_2008 + 1D))), ((V)(3D)), ((V)((DD_2010 + 1D))), ((V)("#2a2a2e")), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
} else {
if (SEqS(b_2031, "truss")) {
InvokeC(o_2030, "push", ref _ic[242], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-2D))), ((V)((W_2008 - 8D))), ((V)(36D)), ((V)((DD_2010 - 8D))), ((V)("#141519")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)((W_2008 - 2D))), ((V)(4D)), ((V)((DD_2010 - 2D))), ((V)("#1b1c21")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[246], Fn((V _arrowThis2056, int _argc2049, V s_2055, V _a2052, V _a2053, V _a2054, V[] _rest2050) => {
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[245], Fn((V _arrowThis2064, int _argc2057, V t_2063, V _a2060, V _a2061, V _a2062, V[] _rest2058) => {
return InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _ic[244], Fn((V _arrowThis2072, int _argc2065, V e_2071, V _a2068, V _a2069, V _a2070, V[] _rest2066) => {
return InvokeC(o_2030, "push", ref _ic[243], Call(cyl_13, V.Undef, ((V)((ToNum(s_2055) * ((HW_2009 - 3D) - (ToNum(e_2071) * 4D))))), ((V)(0D)), ((V)((ToNum(t_2063) * ((DD_2010 / 2D) - 3D)))), ((V)(1D)), ((V)(36D)), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)(0D)), ((V)(34D))), "forEach", ref _ic[249], Fn((V _arrowThis2080, int _argc2073, V y_2079, V _a2076, V _a2077, V _a2078, V[] _rest2074) => {
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[248], Fn((V _arrowThis2088, int _argc2081, V t_2087, V _a2084, V _a2085, V _a2086, V[] _rest2082) => {
return InvokeC(o_2030, "push", ref _ic[247], Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((ToNum(t_2087) * ((DD_2010 / 2D) - 3D)))), Add(y_2079, ((V)(1D))))).Put("a", ((V)(1D))).Put("b", ((V)(1D))).Put("n", ((V)(8D))).Put("rings", Arr(Arr(((V)(((-HW_2009) + 3D))), ((V)(0D))), Arr(((V)((HW_2009 - 3D))), ((V)(0D))))).Put("col", CH_44).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V));
}, 1, "", true));
}, 1, "", true));
InvokeC(o_2030, "push", ref _ic[250], Call(slab_15, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(((DD_2010 / 2D) + 0.2))), ((V)((W_2008 - 4D))), ((V)(32D)), ((V)(1.2)), ((V)("#cfe8f2")), Call(cer_37, V.Undef, NewObj(2).Put("op", ((V)(0.26))).Put("r", ((V)(1D))).V)));
} else {
if (SEqS(b_2031, "altar")) {
Invoke(o_2030, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_2008)), ((V)(2.6)), ((V)((DD_2010 + 2D))), ((V)("#0a0a0d")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(W_2008)), ((V)(0.8)), ((V)((DD_2010 + 2D))), BRS_2015, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)), ((V)(W_2008)), ((V)(0.6)), ((V)((DD_2010 + 2D))), ((V)("#0a0a0d")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(prism_19, V.Undef, ((V)((-HW_2009))), ((V)(HW_2009)), Arr(Arr(((V)(((-DD_2010) / 2D))), ((V)(4D))), Arr(((V)(((DD_2010 / 2D) - 6D))), ((V)(4D))), Arr(((V)(((DD_2010 / 2D) + 1D))), ((V)(16D))), Arr(((V)(((DD_2010 / 2D) - 3D))), ((V)(38D))), Arr(((V)(((-DD_2010) / 2D))), ((V)(38D)))), OB_48, Call(cer_37, V.Undef)), Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)((W_2008 + 1D))), ((V)(0.8)), ((V)((DD_2010 + 1D))), BRS_2015, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(38.8)), ((V)(0D)), ((V)((W_2008 + 1D))), ((V)(1.2)), ((V)((DD_2010 + 1D))), ((V)("#2e2418")), Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V)));
} else {
if (SEqS(b_2031, "cyber")) {
InvokeC(o_2030, "push", ref _ic[251], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_2008 + 6D))), ((V)(3.4)), ((V)((DD_2010 + 8D))), ((V)("#141216")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(3.4)), ((V)(0D)), ((V)((W_2008 + 6D))), ((V)(0.8)), ((V)((DD_2010 + 8D))), BRS_2015, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(3D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(4.2)), ((V)(0D)), ((V)((W_2008 + 6D))), ((V)(0.8)), ((V)((DD_2010 + 8D))), ((V)("#141216")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(((DD_2010 / 2D) + 3.6))), ((V)((W_2008 + 4D))), ((V)(0.8)), ((V)(0.6)), CY_2013, Call(em_40, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[254], Fn((V _arrowThis2096, int _argc2089, V s_2095, V _a2092, V _a2093, V _a2094, V[] _rest2090) => {
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[253], Fn((V _arrowThis2104, int _argc2097, V t_2103, V _a2100, V _a2101, V _a2102, V[] _rest2098) => {
return InvokeC(o_2030, "push", ref _ic[252], Call(cyl_13, V.Undef, ((V)((ToNum(s_2095) * (HW_2009 - 10D)))), ((V)(5D)), ((V)((ToNum(t_2103) * 14D))), ((V)(3.2)), ((V)(6D)), BRS_2015, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)((ToNum(s_2095) * (HW_2009 - 10D)))), ((V)(11D)), ((V)((ToNum(t_2103) * 14D))), ((V)(1.8)), ((V)(4D)), CH_44, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
}, 1, "", true));
Invoke(o_2030, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(0D)), ((V)(W_2008)), ((V)(1.2)), ((V)(DD_2010)), BRS_2015, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(4D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(16.2)), ((V)(0D)), ((V)(W_2008)), ((V)(21.8)), ((V)(DD_2010)), ((V)("#1a1418")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(4D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(15.4)), ((V)(((DD_2010 / 2D) + 0.2))), ((V)((W_2008 - 4D))), ((V)(1D)), ((V)(0.6)), CY_2013, Call(em_40, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)((W_2008 + 1D))), ((V)(0.8)), ((V)((DD_2010 + 1D))), BRS_2015, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(38.8)), ((V)(0D)), ((V)((W_2008 + 1D))), ((V)(1.2)), ((V)((DD_2010 + 1D))), ((V)("#2e2418")), Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("shine", ((V)(1D))).V)));
} else {
V gd_2105 = default;
V WN_2106 = default;
gd_2105 = (SEqS(b_2031, "deskW") ? V.True : V.False);
WN_2106 = ((V)("#4a2c1a"));
InvokeC(o_2030, "push", ref _ic[255], Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(W_2008)), ((V)(4D)), ((V)((DD_2010 - 4D))), (Truthy(gd_2105) ? WN_2106 : ((V)("#1d1e22"))), (Truthy(gd_2105) ? Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V) : Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V))), Call(box_12, V.Undef, ((V)(0D)), ((V)(39.6)), ((V)(0D)), ((V)((W_2008 + 0.4))), ((V)(0.6)), ((V)((DD_2010 - 3.6))), (Truthy(gd_2105) ? GOLD_45 : ((V)("#2c2e35"))), Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(1.5))).Put("shine", ((V)(1D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[257], Fn((V _arrowThis2114, int _argc2107, V s_2113, V _a2110, V _a2111, V _a2112, V[] _rest2108) => {
return InvokeC(o_2030, "push", ref _ic[256], Call(box_12, V.Undef, ((V)((ToNum(s_2113) * (HW_2009 - 3D)))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(36D)), ((V)((DD_2010 - 8D))), ((V)((Truthy(gd_2105) ? "#3e2416" : "#26282e"))), (Truthy(gd_2105) ? Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(1D))).V) : Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))), Call(box_12, V.Undef, ((V)((ToNum(s_2113) * (HW_2009 - 3D)))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(2D)), ((V)((DD_2010 - 4D))), (Truthy(gd_2105) ? GOLD_45 : ((V)("#3a3c44"))), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
}, 1, "", true));
InvokeC(o_2030, "push", ref _ic[258], Call(box_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((-12D))), ((V)((W_2008 - 8D))), ((V)(3D)), ((V)(3D)), (Truthy(gd_2105) ? GOLD_45 : ((V)("#26282e"))), Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)((Truthy(gd_2105) ? 1D : 0D)))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(((DD_2010 / 2D) - 3D))), ((V)((W_2008 - 6D))), ((V)(1D)), ((V)(0.6)), (Truthy(gd_2105) ? GOLD_45 : CY_2013), Call(em_40, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
if (SEqS(GetC(V_2006, "gear", ref _ic[259]), "tt")) {
InvokeSpread(o_2030, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(((-HW_2009) + 16D))), ((V)(0D)), ((V)(6D)), ((V)(22D)), ((V)(16D)), ((V)(18D)), ((V)("#3a2a1e")), Call(wd_36, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))).Spread(Call(rep_24, V.Undef, ((V)(8D)), Fn((V _arrowThis2122, int _argc2115, V i_2121, V _a2118, V _a2119, V _a2120, V[] _rest2116) => {
return Call(slab_15, V.Undef, ((V)((((-HW_2009) + 7.6) + (ToNum(i_2121) * 2.4)))), ((V)(2D)), ((V)(6D)), ((V)(0.8)), ((V)(18D)), ((V)(15D)), GetK(Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#f2c14a")), ((V)("#2c2d31")), ((V)("#4f9a4a")), ((V)("#e3946a")), ((V)("#8f7bff")), ((V)("#f4f1ea"))), i_2121), Call(pt_38, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
}, 1, "", true))).V);
}
}
}
}
}
}
g_2032 = GetC(V_2006, "gear", ref _ic[260]);
if (SEqS(g_2032, "ctrl")) {
InvokeSpread(o_2030, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(TOP_2011)), ((V)(DZ_2017)), ((V)(76D)), ((V)(3.4)), ((V)(32D)), ((V)("#1a1b20")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(2D))).V))).Spread(InvokeC(decks_2016, "map", ref _ic[261], Fn((V _arrowThis2130, int _argc2123, V x_2129, V _a2126, V _a2127, V _a2128, V[] _rest2124) => {
return Call(cyl_13, V.Undef, x_2129, ((V)((TOP_2011 + 3.4))), ((V)((DZ_2017 + 2D))), ((V)(DR_2018)), ((V)(0.1)), ((V)("#2c2e35")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(24D))).V));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(((-HW_2009) + 14D))), ((V)(TOP_2011)), ((V)((-10D))), ((V)(18D)), ((V)(7D)), ((V)(14D)), ((V)("#9aa3a8")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))).Add(Call(slab_15, V.Undef, ((V)(((-HW_2009) + 14D))), ((V)((TOP_2011 + 7D))), ((V)((-16.6))), ((V)(22D)), ((V)(13D)), ((V)(0.8)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V))).V);
} else {
if (SEqS(g_2032, "tt")) {
InvokeC(decks_2016, "forEach", ref _ic[263], Fn((V _arrowThis2138, int _argc2131, V x_2137, V _a2134, V _a2135, V _a2136, V[] _rest2132) => {
return InvokeC(o_2030, "push", ref _ic[262], Call(box_12, V.Undef, x_2137, ((V)(TOP_2011)), ((V)(DZ_2017)), ((V)(36D)), ((V)(5D)), ((V)(32D)), ((V)("#2a2b30")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(cyl_13, V.Undef, ((V)((ToNum(x_2137) - 2D))), ((V)((TOP_2011 + 5D))), ((V)((DZ_2017 + 1D))), ((V)(13D)), ((V)(1.6)), ((V)("#c9cdd2")), Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(26D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, Add(x_2137, ((V)(13D))), ((V)((TOP_2011 + 5D))), ((V)((DZ_2017 - 10D))), ((V)(2D)), ((V)(2D)), CH_44, Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(box_12, V.Undef, Add(x_2137, ((V)(14D))), ((V)((TOP_2011 + 5D))), ((V)((DZ_2017 + 9D))), ((V)(2D)), ((V)(1D)), ((V)(7D)), ((V)("#5a5f6a")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
InvokeC(o_2030, "push", ref _ic[264], Call(box_12, V.Undef, ((V)(0D)), ((V)(TOP_2011)), ((V)(DZ_2017)), ((V)(24D)), ((V)(6D)), ((V)(30D)), ((V)("#1d1e22")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
} else {
if ((SEqS(g_2032, "cdj") || SEqS(g_2032, "cdj4"))) {
InvokeC(decks_2016, "forEach", ref _ic[266], Fn((V _arrowThis2146, int _argc2139, V x_2145, V _a2142, V _a2143, V _a2144, V[] _rest2140) => {
return InvokeC(o_2030, "push", ref _ic[265], Call(box_12, V.Undef, x_2145, ((V)(TOP_2011)), ((V)(DZ_2017)), ((V)((SEqS(g_2032, "cdj4") ? 26D : 30D))), ((V)(6D)), ((V)(36D)), ((V)("#1f2026")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(cyl_13, V.Undef, x_2145, ((V)((TOP_2011 + 6D))), ((V)((DZ_2017 + 3D))), ((V)(DR_2018)), ((V)(0.8)), ((V)("#3a3c44")), Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(26D))).Put("shine", ((V)(1D))).V)), Call(slab_15, V.Undef, x_2145, ((V)((TOP_2011 + 6D))), ((V)((DZ_2017 - 13D))), ((V)((SEqS(g_2032, "cdj4") ? 18D : 22D))), ((V)(6D)), ((V)(1D)), ((V)("#0b0c10")), NewObj(1).Put("r", ((V)(0.8))).V));
}, 1, "", true));
InvokeC(o_2030, "push", ref _ic[267], Call(box_12, V.Undef, ((V)(0D)), ((V)(TOP_2011)), ((V)(DZ_2017)), ((V)((SEqS(g_2032, "cdj4") ? 30D : 24D))), ((V)(7D)), ((V)(36D)), ((V)("#1a1b20")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
if (SEqS(g_2032, "cdj4")) {
Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis2154, int _argc2147, V i_2153, V _a2150, V _a2151, V _a2152, V[] _rest2148) => {
return InvokeC(o_2030, "push", ref _ic[268], Call(cyl_13, V.Undef, ((V)(((-9D) + (ToNum(i_2153) * 6D)))), ((V)((TOP_2011 + 7D))), ((V)((DZ_2017 - 4D))), ((V)(2.4)), ((V)(2.6)), GOLD_45, Call(mt_35, V.Undef, NewObj(2).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
}
if (SEqS(GetC(V_2006, "body", ref _ic[269]), "truss")) {
InvokeC(o_2030, "push", ref _ic[270], Call(box_12, V.Undef, ((V)(((-HW_2009) + 10D))), ((V)(TOP_2011)), ((V)((-14D))), ((V)(14D)), ((V)(6D)), ((V)(12D)), ((V)("#9aa3a8")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slab_15, V.Undef, ((V)(((-HW_2009) + 10D))), ((V)((TOP_2011 + 6D))), ((V)((-19.6))), ((V)(18D)), ((V)(11D)), ((V)(0.8)), ((V)("#2a2c33")), Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
}
} else {
if (SEqS(g_2032, "holo")) {
InvokeC(decks_2016, "forEach", ref _ic[272], Fn((V _arrowThis2162, int _argc2155, V x_2161, V _a2158, V _a2159, V _a2160, V[] _rest2156) => {
return InvokeC(o_2030, "push", ref _ic[271], Call(box_12, V.Undef, x_2161, ((V)(TOP_2011)), ((V)(DZ_2017)), ((V)(30D)), ((V)(2.4)), ((V)(30D)), ((V)("#1a1418")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(cyl_13, V.Undef, x_2161, ((V)((TOP_2011 + 2.4))), ((V)(DZ_2017)), ((V)(11.4)), ((V)(0.6)), CY_2013, Call(em_40, V.Undef, NewObj(2).Put("n", ((V)(26D))).Put("op", ((V)(0.6))).V)));
}, 1, "", true));
InvokeC(o_2030, "push", ref _ic[273], Call(box_12, V.Undef, ((V)(0D)), ((V)(TOP_2011)), ((V)(DZ_2017)), ((V)(22D)), ((V)(3D)), ((V)(30D)), ((V)("#1a1418")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)));
}
}
}
}
return o_2030;
return default;
}, 1, "", true));
Set(D_2020, "fx", Fn((V _arrowThis2170, int _argc2163, V c_2169, V _a2166, V _a2167, V _a2168, V[] _rest2164) => {
V p_2171 = default;
V k_2172 = default;
JsStrBuf f_2173 = null;
JsStrBuf un_2174 = null;
V bk_2175 = default;
V g_2176 = default;
double FZ_2177 = 0;
V FP_2178 = default;
V defs_2179 = default;
p_2171 = GetC(c_2169, "p", ref _ic[274]);
k_2172 = GetC(c_2169, "k", ref _ic[275]);
f_2173 = new JsStrBuf("");
un_2174 = JsStrBuf.Local("");
bk_2175 = ((V)(""));
g_2176 = GetC(V_2006, "gear", ref _ic[276]);
InvokeC(decks_2016, "forEach", ref _ic[278], Fn((V _arrowThis2188, int _argc2180, V x_2186, V i_2187, V _a2184, V _a2185, V[] _rest2181) => {
V cx_2189 = default;
double cz_2190 = 0;
V M_2191 = default;
V spin_2192 = default;
JsStrBuf s_2193 = null;
cx_2189 = (SEqS(g_2176, "tt") ? ((V)((ToNum(x_2186) - 2D))) : x_2186);
cz_2190 = (DZ_2017 + (SEqS(g_2176, "tt") ? 1D : (SEqS(g_2176, "holo") ? 0D : (SEqS(g_2176, "ctrl") ? 2D : 3D))));
M_2191 = Call(planeH_30, V.Undef, p_2171, ((V)(DY_2019)), cx_2189, ((V)(cz_2190)));
spin_2192 = (Truthy(play_2007) ? Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)((SEqS(g_2176, "tt") ? 1.8 : 2.4))), ((V)(((-ToNum(i_2187)) * 0.3)))) : ((V)("")));
s_2193 = JsStrBuf.Local("");
if (SEqS(g_2176, "tt")) {
s_2193.Set(JsStrBuf.Begin().S("<circle r=\"").N(DR_2018).S("\" fill=\"#0d0d10\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(5D)), Fn((V _arrowThis2201, int _argc2194, V j_2200, V _a2197, V _a2198, V _a2199, V[] _rest2195) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(((DR_2018 - 1.6) - (ToNum(j_2200) * 1.4)))))).S("\" fill=\"none\" stroke=\"#2c2c32\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _ic[277], ((V)("")))).S("<g>").V(spin_2192).S("<circle r=\"4.2\" fill=\"").V(GetIdx(Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#f2c14a")), ((V)("#4f9a4a"))), (ToNum(i_2187) % 4D))).S("\"/><path d=\"M0 -4.2V-").N(DR_2018).S("\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"0.5\"/><path d=\"M-1.6 -2.2h3.2\" stroke=\"#ffffff\" stroke-width=\"0.5\"/></g><circle r=\"0.6\" fill=\"#d5dde2\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-DR_2018) * 0.7))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-DR_2018) * 0.45))))).S("A").N(DR_2018).S(" ").N(DR_2018).S(" 0 0 1 ").V(Call(f1_23, V.Undef, ((V)((DR_2018 * 0.2))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-DR_2018) * 0.95))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.25\"/>").End());
} else {
if (SEqS(g_2176, "holo")) {
s_2193.Set(JsStrBuf.Begin().S("<g>").V((Truthy(play_2007) ? Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(1.6)), ((V)(((-ToNum(i_2187)) * 0.4)))) : Call(atL_54, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(8D))))).S("<circle r=\"").N(DR_2018).S("\" fill=\"none\" stroke=\"").V(CY_2013).S("\" stroke-width=\"0.8\" stroke-dasharray=\"3 1.4\" opacity=\"0.9\"/><circle r=\"").N((DR_2018 - 3D)).S("\" fill=\"none\" stroke=\"").V(MG_2014).S("\" stroke-width=\"0.5\" stroke-dasharray=\"1 1.6\"/></g><circle r=\"3\" fill=\"").V(CY_2013).S("\" opacity=\"0.5\"/>").End());
} else {
s_2193.Set(JsStrBuf.Begin().S("<circle r=\"").N(DR_2018).S("\" fill=\"url(#djJ)\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((DR_2018 - 2.2))))).S("\" fill=\"#202228\" stroke=\"#4a4d58\" stroke-width=\"0.3\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((DR_2018 * 0.42))))).S("\" fill=\"#0b0c10\" stroke=\"").V((Truthy(play_2007) ? CY_2013 : ((V)("#3a3c44")))).S("\" stroke-width=\"0.5\"/><g>").V(spin_2192).S("<path d=\"M0 ").V(Call(f1_23, V.Undef, ((V)(((-DR_2018) * 0.42))))).S("V").V(Call(f1_23, V.Undef, ((V)(((-DR_2018) * 0.2))))).S("\" stroke=\"").V((Truthy(play_2007) ? CY_2013 : ((V)("#6a6f78")))).S("\" stroke-width=\"0.7\"/><circle cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-DR_2018) + 1.1))))).S("\" r=\"0.5\" fill=\"#9aa3a8\"/></g>").End());
}
}
f_2173.S("<g transform=\"").V(M_2191).S("\">").S(s_2193.Str).S("</g>");
if (SEqS(g_2176, "tt")) {
V pv_2202 = default;
V tip_2203 = default;
pv_2202 = Call(p_2171, V.Undef, Add(x_2186, ((V)(13D))), ((V)((TOP_2011 + 7D))), ((V)((DZ_2017 - 10D))));
tip_2203 = Call(p_2171, V.Undef, ((V)(((ToNum(x_2186) - 2D) + (DR_2018 * 0.55)))), ((V)((DY_2019 + 0.6))), ((V)(((DZ_2017 + 1D) + (DR_2018 * 0.25)))));
f_2173.S("<path d=\"M").V(Call(P2_27, V.Undef, pv_2202)).S("L").V(Call(P2_27, V.Undef, tip_2203)).S("\" stroke=\"#d5dde2\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_2172)))))).S("\" stroke-linecap=\"round\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(tip_2203, 0D)) - (1.2 * ToNum(k_2172))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(tip_2203, 1D)) - (0.8 * ToNum(k_2172))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_2172)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_2172)))))).S("\" fill=\"#2a2b30\"/>");
}
if ((SEqS(g_2176, "cdj") || SEqS(g_2176, "cdj4"))) {
V sc_2204 = default;
sc_2204 = Call(surf_55, V.Undef, p_2171, Arr(((V)((ToNum(x_2186) - 9D))), ((V)((TOP_2011 + 12D))), ((V)((DZ_2017 - 12.4)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_2173.S("<g transform=\"").V(sc_2204).S("\"><rect x=\"0.6\" y=\"0.6\" width=\"16.8\" height=\"4.8\" rx=\"0.5\" fill=\"#0a1830\"/><path d=\"M1.4 3H16.6\" stroke=\"#ff9d3c\" stroke-width=\"0.4\"/><path d=\"").V(Call(polyD_63, V.Undef, Call(rep_24, V.Undef, ((V)(16D)), FnTup((V _arrowThis2212, int _argc2205, V j_2211, V _a2208, V _a2209, V _a2210, V[] _rest2206) => {
return new Tup(Add(((V)(1.4)), j_2211), ((V)((3D + (FdLibm.Sin(ToNum(Add(((V)((ToNum(j_2211) * 1.7))), i_2187))) * 1.4)))));
}, 1, "", true)))).S("\" fill=\"none\" stroke=\"#6ac8ff\" stroke-width=\"0.35\"/>").S((Truthy(play_2007) ? JsStrBuf.Begin().S("<rect x=\"1.4\" y=\"1\" width=\"0.4\" height=\"4\" fill=\"#ffffff\">").V(Call(an_31, V.Undef, ((V)("x")), ((V)("1.4;16.4")), ((V)(2.4)), ((V)(((-ToNum(i_2187)) * 0.6))))).S("</rect>").End() : "")).S("</g>");
}
return default;
}, 2, "", true));
{
double mw_2213 = 0;
double my_2214 = 0;
V M_2215 = default;
JsStrBuf s_2216 = null;
double nch_2217 = 0;
mw_2213 = (SEqS(g_2176, "cdj4") ? 30D : (SEqS(g_2176, "tt") ? 24D : (SEqS(g_2176, "ctrl") ? 24D : 22D)));
my_2214 = ((TOP_2011 + (SEqS(g_2176, "tt") ? 6D : (SEqS(g_2176, "ctrl") ? 3.4 : (SEqS(g_2176, "holo") ? 3D : 7D)))) + 0.1);
M_2215 = Call(planeH_30, V.Undef, p_2171, ((V)(my_2214)), ((V)(0D)), ((V)(DZ_2017)));
s_2216 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((((-mw_2213) / 2D) + 1.4))))).S("\" y=\"-13\" width=\"").V(Call(f1_23, V.Undef, ((V)((mw_2213 - 2.8))))).S("\" height=\"26\" rx=\"1\" fill=\"").S((SEqS(g_2176, "holo") ? "#0a1a24" : "#111216")).S("\" opacity=\"0.9\"/>").End());
nch_2217 = (SEqS(g_2176, "cdj4") ? 4D : 2D);
Call(rep_24, V.Undef, ((V)(nch_2217)), Fn((V _arrowThis2225, int _argc2218, V i_2224, V _a2221, V _a2222, V _a2223, V[] _rest2219) => {
double x_2226 = 0;
x_2226 = ((((-mw_2213) / 2D) + 4D) + ((ToNum(i_2224) * (mw_2213 - 8D)) / Max(1D, (nch_2217 - 1D))));
s_2216.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(x_2226)))).S(" -2V7\" stroke=\"#000000\" stroke-width=\"1\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)((x_2226 - 1.4))))).S("\" y=\"").N((Truthy(play_2007) ? 0D : 3D)).S("\" width=\"2.8\" height=\"1.4\" rx=\"0.3\" fill=\"#e8eaee\">").V((Truthy(play_2007) ? Call(an_31, V.Undef, ((V)("y")), ((V)("0;4;1;3;0")), ((V)(1.8)), ((V)(((-ToNum(i_2224)) * 0.4)))) : ((V)("")))).S("</rect>").V(InvokeC(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis2234, int _argc2227, V j_2233, V _a2230, V _a2231, V _a2232, V[] _rest2228) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_2226)))).S("\" cy=\"").N(((-11D) + (ToNum(j_2233) * 3D))).S("\" r=\"1.1\" fill=\"").V((SEqS(g_2176, "cdj4") ? GOLD_45 : ((V)("#3a3c44")))).S("\" stroke=\"#9aa3a8\" stroke-width=\"0.2\"/>").End()));
}, 1, "", true)), "join", ref _ic[279], ((V)("")))).V(InvokeC(Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis2242, int _argc2235, V j_2241, V _a2238, V _a2239, V _a2240, V[] _rest2236) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((x_2226 + 2.1))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((6D - (ToNum(j_2241) * 1.3)))))).S("\" width=\"1\" height=\"0.9\" fill=\"").S((GtN(j_2241, 4D) ? "#ff3b3b" : (GtN(j_2241, 3D) ? "#ffd84f" : "#4fdc6a"))).S("\" opacity=\"0.25\">").V((Truthy(play_2007) ? Call(anD_52, V.Undef, ((V)("opacity")), InvokeC(Call(rep_24, V.Undef, ((V)(5D)), Fn((V _arrowThis2250, int _argc2243, V t_2249, V _a2246, V _a2247, V _a2248, V[] _rest2244) => {
return ((V)((Ge(((V)(((((ToNum(t_2249) * 7D) + (ToNum(j_2241) * 3D)) + (ToNum(i_2224) * 5D)) % 6D))), j_2241) ? 1D : 0.2)));
}, 1, "", true)), "join", ref _ic[280], ((V)(";"))), ((V)(0.5)), ((V)(((-ToNum(i_2224)) * 0.13)))) : ((V)("")))).S("</rect>").End()));
}, 1, "", true)), "join", ref _ic[281], ((V)(""))));
return default;
}, 1, "", true));
s_2216.S("<path d=\"M-6 10.6H6\" stroke=\"#000000\" stroke-width=\"1.2\"/><g transform=\"translate(0 10.6)\"><rect x=\"-1\" y=\"-1.3\" width=\"2\" height=\"2.6\" rx=\"0.3\" fill=\"#e8eaee\">").V((Truthy(play_2007) ? Call(an_31, V.Undef, ((V)("x")), ((V)("-1;-6;3;-5;4;-1")), ((V)(1.2))) : ((V)("")))).S("</rect></g>");
f_2173.S("<g transform=\"").V(M_2215).S("\">").S(s_2216.Str).S("</g>");
}
if ((SEqS(g_2176, "ctrl") || (SEqS(g_2176, "cdj") && SEqS(GetC(V_2006, "body", ref _ic[282]), "truss")))) {
double lx_2251 = 0;
double ly_2252 = 0;
double lz_2253 = 0;
V sc_2254 = default;
lx_2251 = ((-HW_2009) + (SEqS(g_2176, "ctrl") ? 14D : 10D));
ly_2252 = (TOP_2011 + (SEqS(g_2176, "ctrl") ? 7D : 6D));
lz_2253 = (SEqS(g_2176, "ctrl") ? (-16.1) : (-19.1));
sc_2254 = Call(surf_55, V.Undef, p_2171, Arr(((V)((lx_2251 - 9.5))), ((V)((ly_2252 + 11.6))), ((V)(lz_2253))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
f_2173.S("<g transform=\"").V(sc_2254).S("\"><rect x=\"0.6\" y=\"0.6\" width=\"17.8\" height=\"10\" rx=\"0.5\" fill=\"#0b1426\"/>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[283], Fn((V _arrowThis2262, int _argc2255, V j_2261, V _a2258, V _a2259, V _a2260, V[] _rest2256) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(polyD_63, V.Undef, Call(rep_24, V.Undef, ((V)(17D)), FnTup((V _arrowThis2270, int _argc2263, V t_2269, V _a2266, V _a2267, V _a2268, V[] _rest2264) => {
return new Tup(Add(((V)(1.2)), t_2269), ((V)(((3.4 + (ToNum(j_2261) * 4D)) + (FdLibm.Sin(((ToNum(t_2269) * 1.3) + (ToNum(j_2261) * 2D))) * 1.2)))));
}, 1, "", true)))).S("\" fill=\"none\" stroke=\"").V((Truthy(j_2261) ? MG_2014 : CY_2013)).S("\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _ic[284], ((V)("")))).S((Truthy(play_2007) ? JsStrBuf.Begin().S("<rect x=\"9\" y=\"1\" width=\"0.3\" height=\"9.4\" fill=\"#ffffff\">").V(Call(an_31, V.Undef, ((V)("x")), ((V)("2;16")), ((V)(2D)))).S("</rect>").End() : "")).S("</g>");
}
FZ_2177 = (SEqS(GetC(V_2006, "body", ref _ic[287]), "table") ? ((DD_2010 / 2D) + 1D) : (SEqS(GetC(V_2006, "body", ref _ic[286]), "truss") ? ((DD_2010 / 2D) + 0.9) : (SEqS(GetC(V_2006, "body", ref _ic[285]), "altar") ? ((DD_2010 / 2D) + 1.1) : ((DD_2010 / 2D) + 0.25))));
FP_2178 = Fn((V _arrowThis2279, int _argc2271, V y_2277, V x0_2278, V _a2275, V _a2276, V[] _rest2272) => {
return Call(plane_29, V.Undef, p_2171, ((V)(FZ_2177)), y_2277, x0_2278);
}, 2, "", true);
if (SEqS(GetC(V_2006, "body", ref _ic[288]), "table")) {
JsStrBuf s_2280 = null;
s_2280 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"M0 0H").N((W_2008 - 6D)).S("V30H0Z\" fill=\"url(#djSh)\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis2288, int _argc2281, V i_2287, V _a2284, V _a2285, V _a2286, V[] _rest2282) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((10D + (ToNum(i_2287) * 19D))).S(" 0Q").N((13D + (ToNum(i_2287) * 19D))).S(" 15 ").N((9D + (ToNum(i_2287) * 19D))).S(" 30\" stroke=\"#c9bfa8\" stroke-width=\"0.6\" fill=\"none\" opacity=\"0.6\"/>").End()));
}, 1, "", true)), "join", ref _ic[289], ((V)("")))).End());
s_2280.S("<text x=\"").N(((W_2008 / 2D) - 3D)).S("\" y=\"19\" text-anchor=\"middle\" font-family=\"Comic Sans MS, Marker Felt, cursive\" font-weight=\"700\" font-size=\"12\" fill=\"#1d1d22\" transform=\"rotate(-3 ").N((W_2008 / 2D)).S(" 16)\">DJ SQUISH</text>").V(InvokeC(Call(rep_24, V.Undef, ((V)(5D)), Fn((V _arrowThis2296, int _argc2289, V i_2295, V _a2292, V _a2293, V _a2294, V[] _rest2290) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((34D + (ToNum(i_2295) * 13D))).S(" ").N((20D + (ToNum(i_2295) % 2D))).S("v").N((3D + (ToNum(i_2295) % 3D))).S("\" stroke=\"#1d1d22\" stroke-width=\"0.7\" stroke-linecap=\"round\"/>").End()));
}, 1, "", true)), "join", ref _ic[290], ((V)(""))));
s_2280.S("<path d=\"M92 0L95 6L91 11L96 17L93 24\" fill=\"none\" stroke=\"#8a7f68\" stroke-width=\"0.9\"/><path d=\"M92.5 0L95 6L91 11L96 17L93 24L94.6 23L97.4 16.6L92.6 11L96.6 6L94 0Z\" fill=\"#2a2620\" opacity=\"0.6\"/>");
s_2280.S("<rect x=\"-2\" y=\"-1\" width=\"10\" height=\"4\" fill=\"#b9bdc4\" opacity=\"0.92\" transform=\"rotate(-12 3 1)\"/><rect x=\"").N((W_2008 - 14D)).S("\" y=\"-1\" width=\"10\" height=\"4\" fill=\"#b9bdc4\" opacity=\"0.92\" transform=\"rotate(10 ").N((W_2008 - 9D)).S(" 1)\"/><path d=\"M14 8l1 2 2 0.2-1.6 1.4 0.6 2-2-1-1.8 1 0.4-2-1.4-1.4 2-0.2z\" fill=\"#f2c14a\"/>");
f_2173.S("<g transform=\"").V(Call(FP_2178, V.Undef, ((V)(36D)), ((V)(((-HW_2009) + 3D))))).S("\">").S(s_2280.Str).S("</g>");
} else {
if (SEqS(GetC(V_2006, "body", ref _ic[291]), "ply")) {
JsStrBuf s_2297 = null;
s_2297 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"").N(W_2008).S("\" height=\"38\" fill=\"url(#djPly)\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis2305, int _argc2298, V i_2304, V _a2301, V _a2302, V _a2303, V[] _rest2299) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 ").N((4D + (ToNum(i_2304) * 5D))).S("Q").N((W_2008 / 2D)).S(" ").N(((3D + (ToNum(i_2304) * 5D)) + (NumTruthy((ToNum(i_2304) % 2D)) ? 1.5 : (-1D)))).S(" ").N(W_2008).S(" ").N((5D + (ToNum(i_2304) * 5D))).S("\" stroke=\"#b8925e\" stroke-width=\"0.4\" fill=\"none\" opacity=\"0.6\"/>").End()));
}, 1, "", true)), "join", ref _ic[292], ((V)("")))).End());
{
V BB_2306 = default;
double cx0_2307 = 0;
double cy0_2308 = 0;
BB_2306 = Arr(Arr(((V)((-16D))), ((V)(0D)), ((V)(7.4))), Arr(((V)((-6D))), ((V)((-3D))), ((V)(8.6))), Arr(((V)(5D)), ((V)((-1D))), ((V)(8D))), Arr(((V)(15D)), ((V)(1D)), ((V)(7D))), Arr(((V)((-10D))), ((V)(6D)), ((V)(6D))), Arr(((V)(9D)), ((V)(6D)), ((V)(6.4))), Arr(((V)(22D)), ((V)(4D)), ((V)(5D))));
cx0_2307 = (W_2008 / 2D);
cy0_2308 = 19D;
s_2297.S("<g transform=\"rotate(-4 ").N(cx0_2307).S(" ").N(cy0_2308).S(")\">").V(InvokeC(InvokeC(BB_2306, "map", ref _ic[293], Fn((V _arrowThis2322, int _argc2309, V _a2311, V _a2312, V _a2313, V _a2314, V[] _rest2310) => {
V x_2317 = default;
V y_2319 = default;
V r_2321 = default;
{ V _t2315 = ListOf(_a2311);
{ V _t2316 = GetIdx(_t2315, 0D);
x_2317 = _t2316; }
{ V _t2318 = GetIdx(_t2315, 1D);
y_2319 = _t2318; }
{ V _t2320 = GetIdx(_t2315, 2D);
r_2321 = _t2320; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Add(Add(((V)(cx0_2307)), x_2317), ((V)(1.2)))).S("\" cy=\"").V(Add(Add(((V)(cy0_2308)), y_2319), ((V)(1.4)))).S("\" r=\"").V(Add(r_2321, ((V)(1.2)))).S("\" fill=\"#1d1d22\"/>").End()));
}, 1, "", true)), "join", ref _ic[294], ((V)("")))).V(InvokeC(InvokeC(BB_2306, "map", ref _ic[295], Fn((V _arrowThis2336, int _argc2323, V _a2325, V _a2326, V _a2327, V _a2328, V[] _rest2324) => {
V x_2331 = default;
V y_2333 = default;
V r_2335 = default;
{ V _t2329 = ListOf(_a2325);
{ V _t2330 = GetIdx(_t2329, 0D);
x_2331 = _t2330; }
{ V _t2332 = GetIdx(_t2329, 1D);
y_2333 = _t2332; }
{ V _t2334 = GetIdx(_t2329, 2D);
r_2335 = _t2334; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Add(((V)(cx0_2307)), x_2331)).S("\" cy=\"").V(Add(((V)(cy0_2308)), y_2333)).S("\" r=\"").V(Add(r_2335, ((V)(0.9)))).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _ic[296], ((V)("")))).V(InvokeC(InvokeC(BB_2306, "map", ref _ic[297], Fn((V _arrowThis2350, int _argc2337, V _a2339, V _a2340, V _a2341, V _a2342, V[] _rest2338) => {
V x_2345 = default;
V y_2347 = default;
V r_2349 = default;
{ V _t2343 = ListOf(_a2339);
{ V _t2344 = GetIdx(_t2343, 0D);
x_2345 = _t2344; }
{ V _t2346 = GetIdx(_t2343, 1D);
y_2347 = _t2346; }
{ V _t2348 = GetIdx(_t2343, 2D);
r_2349 = _t2348; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Add(((V)(cx0_2307)), x_2345)).S("\" cy=\"").V(Add(((V)(cy0_2308)), y_2347)).S("\" r=\"").V(r_2349).S("\" fill=\"url(#djGr)\"/>").End()));
}, 1, "", true)), "join", ref _ic[298], ((V)("")))).V(InvokeC(InvokeC(BB_2306, "map", ref _ic[299], Fn((V _arrowThis2364, int _argc2351, V _a2353, V _a2354, V _a2355, V _a2356, V[] _rest2352) => {
V x_2359 = default;
V y_2361 = default;
V r_2363 = default;
{ V _t2357 = ListOf(_a2353);
{ V _t2358 = GetIdx(_t2357, 0D);
x_2359 = _t2358; }
{ V _t2360 = GetIdx(_t2357, 1D);
y_2361 = _t2360; }
{ V _t2362 = GetIdx(_t2357, 2D);
r_2363 = _t2362; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(((V)(cx0_2307)), x_2359)) - (ToNum(r_2363) * 0.55)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(((V)(cy0_2308)), y_2361)) - (ToNum(r_2363) * 0.2)))))).S("q").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2363) * 0.2))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-ToNum(r_2363)) * 0.5))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(r_2363) * 0.6))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-ToNum(r_2363)) * 0.55))))).S("\" stroke=\"#ffffff\" stroke-width=\"0.9\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.85\"/>").End()));
}, 1, "", true)), "join", ref _ic[300], ((V)("")))).S("<path d=\"M").N((cx0_2307 - 26D)).S(" ").N((cy0_2308 - 2D)).S("l-5 -3m5 6l-6 1\" stroke=\"#1d1d22\" stroke-width=\"1\" stroke-linecap=\"round\"/><path d=\"M").N((cx0_2307 + 28D)).S(" ").N((cy0_2308 - 6D)).S("l5 -4m-4 8l6 -1\" stroke=\"#1d1d22\" stroke-width=\"1\" stroke-linecap=\"round\"/></g>");
}
InvokeC(Arr(Arr(((V)(3D)), ((V)(3D))), Arr(((V)((W_2008 - 3D))), ((V)(3D))), Arr(((V)(3D)), ((V)(35D))), Arr(((V)((W_2008 - 3D))), ((V)(35D))), Arr(((V)((W_2008 / 2D))), ((V)(3D))), Arr(((V)((W_2008 / 2D))), ((V)(35D)))), "forEach", ref _ic[301], Fn((V _arrowThis2376, int _argc2365, V _a2367, V _a2368, V _a2369, V _a2370, V[] _rest2366) => {
V x_2373 = default;
V y_2375 = default;
{ V _t2371 = ListOf(_a2367);
{ V _t2372 = GetIdx(_t2371, 0D);
x_2373 = _t2372; }
{ V _t2374 = GetIdx(_t2371, 1D);
y_2375 = _t2374; }
}
return ((V)(s_2297.S("<circle cx=\"").V(x_2373).S("\" cy=\"").V(y_2375).S("\" r=\"0.8\" fill=\"#8a8f96\" stroke=\"#4a4d52\" stroke-width=\"0.25\"/><path d=\"M").N((ToNum(x_2373) - 0.5)).S(" ").V(y_2375).S("h1\" stroke=\"#4a4d52\" stroke-width=\"0.25\"/>").Str));
}, 1, "", true));
s_2297.S("<rect x=\"22\" y=\"4\" width=\"9\" height=\"6\" rx=\"0.6\" fill=\"#f4f1ea\" transform=\"rotate(8 26 7)\"/><circle cx=\"26.4\" cy=\"7\" r=\"1.8\" fill=\"#d9363b\" transform=\"rotate(8 26 7)\"/><rect x=\"").N((W_2008 - 44D)).S("\" y=\"28\" width=\"8\" height=\"8\" rx=\"4\" fill=\"#ffd84f\" opacity=\"0.9\"/><path d=\"M").N((W_2008 - 42D)).S(" 32.6q2 1.6 4 0\" stroke=\"#1d1d22\" stroke-width=\"0.5\" fill=\"none\"/>");
Call(rep_24, V.Undef, ((V)(14D)), Fn((V _arrowThis2384, int _argc2377, V i_2383, V _a2380, V _a2381, V _a2382, V[] _rest2378) => {
V R3_2385 = default;
R3_2385 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("ply").V(i_2383).End())));
s_2297.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(Call(R3_2385, V.Undef)) * W_2008))))).S(" ").V(Call(f1_23, V.Undef, ((V)((32D + (ToNum(Call(R3_2385, V.Undef)) * 6D)))))).S("l").V(Call(f1_23, V.Undef, ((V)((2D + (ToNum(Call(R3_2385, V.Undef)) * 6D)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((ToNum(Call(R3_2385, V.Undef)) - 0.5) * 1.4))))).S("\" stroke=\"#3a2a1a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.3 + (ToNum(Call(R3_2385, V.Undef)) * 0.5)))))).S("\" opacity=\"0.35\"/>");
return default;
}, 1, "", true));
s_2297.V(InvokeC(Call(rep_24, V.Undef, ((V)(9D)), Fn((V _arrowThis2393, int _argc2386, V i_2392, V _a2389, V _a2390, V _a2391, V[] _rest2387) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((((W_2008 / 2D) - 22D) + (ToNum(i_2392) * 5.5))).S(" ").N((26D + (ToNum(i_2392) % 3D))).S("v").N((3D + ((ToNum(i_2392) * 7D) % 5D))).S("\" stroke=\"").V(GetIdx(Arr(((V)("#ff4fb8")), ((V)("#3ff0ff")), ((V)("#ffd84f"))), (ToNum(i_2392) % 3D))).S("\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>").End()));
}, 1, "", true)), "join", ref _ic[302], ((V)(""))));
s_2297.S("<path d=\"M8 30q6-14 14-6t12-8\" fill=\"none\" stroke=\"#3ff0ff\" stroke-width=\"2.2\" stroke-linecap=\"round\"/><path d=\"M").N((W_2008 - 30D)).S(" 10l4 8 8 1-6 5 2 8-8-4-7 4 2-8-6-5 8-1z\" fill=\"#ffd84f\" stroke=\"#1d1d22\" stroke-width=\"0.6\"/><path d=\"M").N((W_2008 - 14D)).S(" 30c-3-6 3-10 0-16\" stroke=\"#ff4fb8\" stroke-width=\"1.8\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"14\" cy=\"10\" r=\"3\" fill=\"#7dff6a\" opacity=\"0.85\"/>");
Call(rep_24, V.Undef, ((V)(30D)), Fn((V _arrowThis2401, int _argc2394, V i_2400, V _a2397, V _a2398, V _a2399, V[] _rest2395) => {
V R2_2402 = default;
R2_2402 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("spr").V(i_2400).End())));
s_2297.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(Call(R2_2402, V.Undef)) * W_2008))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(Call(R2_2402, V.Undef)) * 36D))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.2 + (ToNum(Call(R2_2402, V.Undef)) * 0.4)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#ff4fb8")), ((V)("#3ff0ff")), ((V)("#1d1d22"))), (ToNum(i_2400) % 3D))).S("\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
f_2173.S("<g transform=\"").V(Call(FP_2178, V.Undef, ((V)(38D)), ((V)((-HW_2009))))).S("\">").S(s_2297.Str).S("</g>");
} else {
if (SEqS(GetC(V_2006, "body", ref _ic[303]), "truss")) {
V s_2403 = default;
s_2403 = ((V)(JsStrBuf.Begin().S("<rect width=\"").N((W_2008 - 4D)).S("\" height=\"32\" rx=\"1\" fill=\"url(#djAc)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)((Truthy(play_2007) ? "1;0.6;1" : "0.7;0.85;0.7"))), ((V)((Truthy(play_2007) ? 0.9 : 3D))))).S("</rect><text x=\"").N(((W_2008 / 2D) - 2D)).S("\" y=\"20\" text-anchor=\"middle\" font-family=\"Arial Black, Arial, sans-serif\" font-weight=\"900\" font-size=\"9\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"0.5\" opacity=\"0.8\" letter-spacing=\"2\">SQUISH</text><rect width=\"").N((W_2008 - 4D)).S("\" height=\"32\" rx=\"1\" fill=\"none\" stroke=\"").V(CY_2013).S("\" stroke-width=\"0.8\" opacity=\"0.9\"/>").End()));
f_2173.S("<g transform=\"").V(Call(FP_2178, V.Undef, ((V)(34D)), ((V)(((-HW_2009) + 2D))))).S("\">").V(s_2403).S("</g>");
} else {
if (SEqS(GetC(V_2006, "body", ref _ic[304]), "altar")) {
V R2_2404 = default;
double cols_2405 = 0;
double rows_2406 = 0;
double cw_2407 = 0;
double rh_2408 = 0;
JsStrBuf s_2409 = null;
R2_2404 = Call(rng_25, V.Undef, ((V)("alt")));
cols_2405 = 9D;
rows_2406 = 3D;
cw_2407 = (W_2008 / cols_2405);
rh_2408 = 12D;
s_2409 = JsStrBuf.Local("");
{
double r_2410 = 0;
r_2410 = 0D;
while (true) {
if (!((r_2410 < rows_2406))) break;
{
double i_2412 = 0;
i_2412 = 0D;
while (true) {
if (!((i_2412 < cols_2405))) break;
double x_2414 = 0;
double y_2415 = 0;
double j_2416 = 0;
V tri_2417 = default;
V tri2_2418 = default;
V mirror_2419 = default;
x_2414 = (i_2412 * cw_2407);
y_2415 = ((r_2410 * rh_2408) + ((r_2410 == 2D) ? 0D : 0D));
j_2416 = ((ToNum(Call(R2_2404, V.Undef)) - 0.5) * 3D);
tri_2417 = Arr(Arr(((V)(x_2414)), ((V)(y_2415))), Arr(((V)((x_2414 + cw_2407))), ((V)((y_2415 + (j_2416 * 0.5))))), Arr(((V)(((x_2414 + (cw_2407 * 0.5)) + j_2416))), ((V)((y_2415 + rh_2408)))));
tri2_2418 = Arr(Arr(((V)((x_2414 + cw_2407))), ((V)((y_2415 + (j_2416 * 0.5))))), Arr(((V)(((x_2414 + (cw_2407 * 1.5)) + j_2416))), ((V)((y_2415 + rh_2408)))), Arr(((V)(((x_2414 + (cw_2407 * 0.5)) + j_2416))), ((V)((y_2415 + rh_2408)))));
mirror_2419 = (LtN(Call(R2_2404, V.Undef), 0.3) ? V.True : V.False);
s_2409.S("<path d=\"").V(Call(polyD_63, V.Undef, tri_2417)).S("Z\" fill=\"").V((Truthy(mirror_2419) ? ((V)("url(#djMi)")) : Call(mix_22, V.Undef, OB_48, ((V)("#3a3026")), ((V)((ToNum(Call(R2_2404, V.Undef)) * 0.6)))))).S("\" stroke=\"#8a6c3a\" stroke-width=\"0.3\"/>").S(((i_2412 < (cols_2405 - 1D)) ? JsStrBuf.Begin().S("<path d=\"").V(Call(polyD_63, V.Undef, tri2_2418)).S("Z\" fill=\"").V(Call(mix_22, V.Undef, OB_48, ((V)("#2e261e")), Call(R2_2404, V.Undef))).S("\" stroke=\"#8a6c3a\" stroke-width=\"0.3\"/>").End() : ""));
if (Truthy(mirror_2419)) {
s_2409.S("<path d=\"").V(Call(polyD_63, V.Undef, tri_2417)).S("Z\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0;0.6;0")), ((V)(2.6)), ((V)(((-ToNum(Call(R2_2404, V.Undef))) * 2.6))))).S("</path>");
}
i_2412++;
}
}
r_2410++;
}
}
s_2409.S("<path d=\"M0 6L").N(W_2008).S(" 30M0 30L").N(W_2008).S(" 4\" stroke=\"").S((Truthy(play_2007) ? "#ffd28a" : "#b8945a")).S("\" stroke-width=\"0.6\" stroke-dasharray=\"6 60\" fill=\"none\">").V(Call(an_31, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-132")), ((V)((Truthy(play_2007) ? 1.4 : 4D))))).S("</path>");
f_2173.S("<g transform=\"").V(Call(FP_2178, V.Undef, ((V)(37D)), ((V)((-HW_2009))))).S("\"><g clip-path=\"url(#djAlt)\">").S(s_2409.Str).S("</g></g>");
} else {
if (SEqS(GetC(V_2006, "body", ref _ic[305]), "cyber")) {
Tup hc_2420 = default;
Tup fl_2421 = default;
hc_2420 = CallT(p_2171, V.Undef, ((V)(0D)), ((V)((TOP_2011 + 1D))), ((V)(0D)));
f_2173.S("<g opacity=\"0.85\"><ellipse cx=\"").V(Call(f1_23, V.Undef, hc_2420.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, hc_2420.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((HW_2009 + 14D) * ToNum(k_2172)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((((HW_2009 + 14D) * ToNum(k_2172)) * ToNum(SA_42)) * 0.62))))).S("\" fill=\"none\" stroke=\"").V(CY_2013).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_2172)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_2172)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(k_2172)))))).S("\">").V(Call(an_31, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;").V(Call(f1_23, V.Undef, ((V)(((-32D) * ToNum(k_2172)))))).End())), ((V)((Truthy(play_2007) ? 0.8 : 3D))))).S("</ellipse><ellipse cx=\"").V(Call(f1_23, V.Undef, hc_2420.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(hc_2420.Get(1)) - (8D * ToNum(k_2172))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((HW_2009 + 8D) * ToNum(k_2172)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((((HW_2009 + 8D) * ToNum(k_2172)) * ToNum(SA_42)) * 0.62))))).S("\" fill=\"none\" stroke=\"").V(MG_2014).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_2172)))))).S("\" opacity=\"0.6\"/></g>");
fl_2421 = CallT(p_2171, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)));
un_2174.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_2421.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_2421.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((HW_2009 * 1.1) * ToNum(k_2172)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((((HW_2009 * 1.1) * ToNum(k_2172)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(CY_2013).S("\" opacity=\"0.35\" filter=\"url(#djB)\"/>");
}
}
}
}
}
if (Truthy(play_2007)) {
double n_2422 = 0;
double ew_2423 = 0;
double x0_2424 = 0;
double bw_2425 = 0;
double ey_2426 = 0;
double eh_2427 = 0;
double yb_2428 = 0;
JsStrBuf s_2429 = null;
n_2422 = 22D;
ew_2423 = (W_2008 * 0.62);
x0_2424 = ((-ew_2423) / 2D);
bw_2425 = (ew_2423 / n_2422);
ey_2426 = (SEqS(GetC(V_2006, "body", ref _ic[308]), "table") ? 3D : (SEqS(GetC(V_2006, "body", ref _ic[307]), "ply") ? 3.2 : (SEqS(GetC(V_2006, "body", ref _ic[306]), "altar") ? 3D : 4D)));
eh_2427 = (SEqS(GetC(V_2006, "body", ref _ic[309]), "truss") ? 12D : 8D);
yb_2428 = (((TOP_2011 - ey_2426) - 1D) - eh_2427);
s_2429 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((x0_2424 - 1.2))))).S("\" y=\"0\" width=\"").V(Call(f1_23, V.Undef, ((V)((ew_2423 + 2.4))))).S("\" height=\"").N((eh_2427 + 2D)).S("\" rx=\"1\" fill=\"#08090c\" opacity=\"0.88\"/>").End());
Call(rep_24, V.Undef, ((V)(n_2422)), Fn((V _arrowThis2437, int _argc2430, V i_2436, V _a2433, V _a2434, V _a2435, V[] _rest2431) => {
V R2_2438 = default;
V hs_2439 = default;
V h0_2440 = default;
R2_2438 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("eq").V(i_2436).V(GetC(S_2004, "v", ref _ic[310])).End())));
hs_2439 = Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis2447, int _argc2441, V _a2443, V _a2444, V _a2445, V _a2446, V[] _rest2442) => {
return Call(f1_23, V.Undef, ((V)((1D + (ToNum(Call(R2_2438, V.Undef)) * (eh_2427 - 1D))))));
}, 0, "", true));
h0_2440 = (Truthy(play_2007) ? GetIdx(hs_2439, 0D) : ((V)("1")));
s_2429.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((x0_2424 + (ToNum(i_2436) * bw_2425)) + 0.3))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((eh_2427 + 1D) - ToNum(h0_2440)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((bw_2425 - 0.6))))).S("\" height=\"").V(h0_2440).S("\" fill=\"url(#").S((Truthy(LUX_2012) ? "djEqW" : "djEq")).S(")\">").V((Truthy(play_2007) ? Add(Call(an_31, V.Undef, ((V)("height")), InvokeC(InvokeC(hs_2439, "concat", ref _ic[311], GetIdx(hs_2439, 0D)), "join", ref _ic[312], ((V)(";"))), Call(n4_26, V.Undef, ((V)((0.7 + (ToNum(Call(R2_2438, V.Undef)) * 0.5)))))), Call(an_31, V.Undef, ((V)("y")), InvokeC(InvokeC(InvokeC(hs_2439, "concat", ref _ic[313], GetIdx(hs_2439, 0D)), "map", ref _ic[314], Fn((V _arrowThis2455, int _argc2448, V h_2454, V _a2451, V _a2452, V _a2453, V[] _rest2449) => {
return Call(f1_23, V.Undef, ((V)(((eh_2427 + 1D) - ToNum(h_2454)))));
}, 1, "", true)), "join", ref _ic[315], ((V)(";"))), Call(n4_26, V.Undef, ((V)((0.7 + (ToNum(Call(R2_2438, V.Undef)) * 0.5))))))) : Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.4")), ((V)(2.4)), ((V)(((-ToNum(i_2436)) * 0.1)))))).S("</rect>");
return default;
}, 1, "", true));
f_2173.S("<g transform=\"").V(Call(plane_29, V.Undef, p_2171, ((V)((FZ_2177 + 0.2))), ((V)(((yb_2428 + eh_2427) + 2D))), ((V)(0D)))).S("\">").S(s_2429.Str).S("</g>");
}
if (Truthy(play_2007)) {
Tup fl_2456 = default;
Call(rep_24, V.Undef, ((V)(6D)), Fn((V _arrowThis2464, int _argc2457, V i_2463, V _a2460, V _a2461, V _a2462, V[] _rest2458) => {
double s_2465 = 0;
V st_2466 = default;
V R2_2467 = default;
double dx_2468 = 0;
double dy_2469 = 0;
double b_2470 = 0;
s_2465 = (NumTruthy((ToNum(i_2463) % 2D)) ? 1D : (-1D));
st_2466 = Call(p_2171, V.Undef, ((V)((s_2465 * (HW_2009 + 4D)))), ((V)((TOP_2011 + 14D))), ((V)(12D)));
R2_2467 = Call(rng_25, V.Undef, ((V)(JsStrBuf.Begin().S("nt").V(i_2463).End())));
dx_2468 = ((s_2465 * (14D + (ToNum(Call(R2_2467, V.Undef)) * 18D))) * ToNum(k_2172));
dy_2469 = ((-(50D + (ToNum(Call(R2_2467, V.Undef)) * 30D))) * ToNum(k_2172));
b_2470 = ((-ToNum(i_2463)) * 0.45);
f_2173.S("<g transform=\"translate(").V(Call(P2_27, V.Undef, st_2466)).S(")\">").V(Call(atL_54, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().V(Call(P2_27, V.Undef, st_2466)).S(";").V(Call(f1_23, V.Undef, Add(GetIdx(st_2466, 0D), ((V)(dx_2468))))).S(" ").V(Call(f1_23, V.Undef, Add(GetIdx(st_2466, 1D), ((V)(dy_2469))))).End())), ((V)(2.7)), ((V)(b_2470)))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), ((V)(2.7)), ((V)(b_2470)))).S("<g transform=\"scale(").V(Call(n4_26, V.Undef, ((V)((ToNum(k_2172) * 1.1))))).S(")\"><path d=\"M0 0V-7L5 -8.6V-1.6\" fill=\"none\" stroke=\"").V(GetIdx(Arr(CY_2013, MG_2014, ((V)("#ffd84f"))), (ToNum(i_2463) % 3D))).S("\" stroke-width=\"1\"/><ellipse cx=\"-1.3\" cy=\"0.2\" rx=\"1.6\" ry=\"1.2\" fill=\"").V(GetIdx(Arr(CY_2013, MG_2014, ((V)("#ffd84f"))), (ToNum(i_2463) % 3D))).S("\"/><ellipse cx=\"3.7\" cy=\"-1.4\" rx=\"1.6\" ry=\"1.2\" fill=\"").V(GetIdx(Arr(CY_2013, MG_2014, ((V)("#ffd84f"))), (ToNum(i_2463) % 3D))).S("\"/></g></g>");
return default;
}, 1, "", true));
un_2174.S("<g transform=\"").V(Call(planeH_30, V.Undef, p_2171, ((V)(0.4)), ((V)(0D)), ((V)(0D)))).S("\">").V(InvokeC(Call(rep_24, V.Undef, ((V)(3D)), Fn((V _arrowThis2478, int _argc2471, V j_2477, V _a2474, V _a2475, V _a2476, V[] _rest2472) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").N(HW_2009).S("\" ry=\"").N((DD_2010 * 0.8)).S("\" fill=\"none\" stroke=\"").V((NumTruthy((ToNum(j_2477) % 2D)) ? MG_2014 : CY_2013)).S("\" stroke-width=\"1.4\">").V(Call(an_31, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().N(HW_2009).S(";").N((HW_2009 + 70D)).End())), ((V)(2.1)), ((V)(((-ToNum(j_2477)) * 0.7))))).V(Call(an_31, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().N((DD_2010 * 0.8)).S(";").N(((DD_2010 * 0.8) + 70D)).End())), ((V)(2.1)), ((V)(((-ToNum(j_2477)) * 0.7))))).V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(2.1)), ((V)(((-ToNum(j_2477)) * 0.7))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _ic[316], ((V)("")))).S("</g>");
fl_2456 = CallT(p_2171, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
un_2174.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, fl_2456.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, fl_2456.Get(1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((HW_2009 * 1.4) * ToNum(k_2172)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((((HW_2009 * 1.4) * ToNum(k_2172)) * ToNum(SA_42)) * 0.6))))).S("\" fill=\"").V(MG_2014).S("\" opacity=\"0.2\" filter=\"url(#djB)\">").V(Call(an_31, V.Undef, ((V)("fill")), ((V)(JsStrBuf.Begin().V(MG_2014).S(";").V(CY_2013).S(";").V(MG_2014).End())), ((V)(2.4)))).S("</ellipse>");
}
defs_2179 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Add(Add(Add(Add(Add(PAW_69, Call(BLUR_33, V.Undef, ((V)("djB")), ((V)(1.4)))), Call(G_61, V.Undef, ((V)("djJ")), Arr(Arr(((V)(0D)), ((V)("#5a5f6a"))), Arr(((V)(0.5)), ((V)("#2a2c33"))), Arr(((V)(1D)), ((V)("#14151a")))), NewObj(2).Put("r", ((V)(1D))).Put("a", ((V)("cx=\"40%\" cy=\"35%\" r=\"70%\""))).V)), Call(G_61, V.Undef, ((V)("djEq")), Arr(Arr(((V)(0D)), ((V)("#ff4fb8"))), Arr(((V)(0.5)), ((V)("#ffd84f"))), Arr(((V)(1D)), ((V)("#3ff0ff")))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))).V)), Call(G_61, V.Undef, ((V)("djEqW")), Arr(Arr(((V)(0D)), ((V)("#fff0c8"))), Arr(((V)(0.5)), ((V)("#ffd28a"))), Arr(((V)(1D)), ((V)("#e8945a")))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))).V)), Call(G_61, V.Undef, ((V)("djSh")), Arr(Arr(((V)(0D)), ((V)("#f6f2e8"))), Arr(((V)(0.5)), ((V)("#ece4d2"))), Arr(((V)(1D)), ((V)("#d9cfb8")))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\""))).V)), Call(G_61, V.Undef, ((V)("djPly")), Arr(Arr(((V)(0D)), ((V)("#e2c496"))), Arr(((V)(1D)), ((V)("#c9a46e")))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))).V)), Call(G_61, V.Undef, ((V)("djGr")), Arr(Arr(((V)(0D)), ((V)("#ff4fb8"))), Arr(((V)(0.5)), ((V)("#ffd84f"))), Arr(((V)(1D)), ((V)("#3ff0ff")))))), Call(G_61, V.Undef, ((V)("djAc")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.55))), Arr(((V)(0.5)), ((V)("#f2f0ec")), ((V)(0.3))), Arr(((V)(1D)), ((V)("#ffe6c4")), ((V)(0.5)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))).V)), Call(G_61, V.Undef, ((V)("djMi")), Arr(Arr(((V)(0D)), ((V)("#fff6e6"))), Arr(((V)(0.45)), ((V)("#b8a68a"))), Arr(((V)(0.55)), ((V)("#f2e6d0"))), Arr(((V)(1D)), ((V)("#7a6a54")))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))).V))).S("<clipPath id=\"djAlt\"><rect width=\"").N(W_2008).S("\" height=\"34\"/></clipPath>").End()));
return NewObj(5).Put("defs", defs_2179).Put("under", ((V)(un_2174.Str))).Put("back", bk_2175).Put("front", ((V)(f_2173.Str))).Put("bb", Call(bbOf_34, V.Undef, InvokeC(Arr(Call(p_2171, V.Undef, ((V)(((-HW_2009) - 6D))), ((V)((TOP_2011 + 20D))), ((V)((((-DD_2010) / 2D) - 6D)))), Call(p_2171, V.Undef, ((V)((HW_2009 + 6D))), ((V)((TOP_2011 + 20D))), ((V)((((-DD_2010) / 2D) - 6D)))), Call(p_2171, V.Undef, ((V)(((-HW_2009) - 6D))), ((V)(0D)), ((V)(((DD_2010 / 2D) + 6D)))), Call(p_2171, V.Undef, ((V)((HW_2009 + 6D))), ((V)(0D)), ((V)(((DD_2010 / 2D) + 6D)))), Call(p_2171, V.Undef, ((V)(((-HW_2009) - 30D))), ((V)((TOP_2011 + 70D))), ((V)(12D))), Call(p_2171, V.Undef, ((V)((HW_2009 + 30D))), ((V)((TOP_2011 + 70D))), ((V)(12D)))), "concat", ref _ic[318], Call(plBB_68, V.Undef, p_2171, GetC(PL_66, "djBooth", ref _ic[317]))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_2020;
return default;
}, 1, "", true));
Set(N_39, "microLux", Fn((V _arrowThis2486, int _argc2479, V S_2485, V _a2482, V _a2483, V _a2484, V[] _rest2480) => {
V OAK_2487 = default;
V GR_2488 = default;
V SS_2489 = default;
V D_2490 = default;
OAK_2487 = ((V)("#c99a62"));
GR_2488 = ((V)("#2b2d31"));
SS_2489 = ((V)("#cfd3d8"));
D_2490 = NewObj(2).Put("w", ((V)(58D))).Put("d", ((V)(48D))).V;
Set(D_2490, "build", Fn((V _arrowThis2498, int _argc2491, V P_2497, V _a2494, V _a2495, V _a2496, V[] _rest2492) => {
V o_2499 = default;
o_2499 = Arr();
InvokeC(Arr(Arr(((V)((-12D))), ((V)((-10D)))), Arr(((V)(12D)), ((V)((-10D)))), Arr(((V)((-12D))), ((V)(10D))), Arr(((V)(12D)), ((V)(10D)))), "forEach", ref _ic[320], Fn((V _arrowThis2511, int _argc2500, V _a2502, V _a2503, V _a2504, V _a2505, V[] _rest2501) => {
V x_2508 = default;
V z_2510 = default;
{ V _t2506 = ListOf(_a2502);
{ V _t2507 = GetIdx(_t2506, 0D);
x_2508 = _t2507; }
{ V _t2509 = GetIdx(_t2506, 1D);
z_2510 = _t2509; }
}
return InvokeC(o_2499, "push", ref _ic[319], Call(cyl_13, V.Undef, x_2508, ((V)(0D)), z_2510, ((V)(1.3)), ((V)(36D)), ((V)("#1d1d20")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 1, "", true));
InvokeC(o_2499, "push", ref _ic[321], Call(arcW_17, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(0D)), ((V)(13.4)), ((V)(11.4)), ((V)(1.1)), ((V)(1.1)), ((V)(0D)), ((V)((2D * PI_41))), ((V)("#1d1d20")), Call(mt_35, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(20D)), ((V)(3.2)), OAK_2487, Call(wd_36, V.Undef, NewObj(3).Put("rz", ((V)(16.5))).Put("n", ((V)(30D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(2.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.2)), ((V)(0D)), ((V)(0.97))))).V)));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-11D)))), Arr(((V)(17D)), ((V)((-11D)))), Arr(((V)((-17D))), ((V)(11D))), Arr(((V)(17D)), ((V)(11D)))), "forEach", ref _ic[323], Fn((V _arrowThis2523, int _argc2512, V _a2514, V _a2515, V _a2516, V _a2517, V[] _rest2513) => {
V x_2520 = default;
V z_2522 = default;
{ V _t2518 = ListOf(_a2514);
{ V _t2519 = GetIdx(_t2518, 0D);
x_2520 = _t2519; }
{ V _t2521 = GetIdx(_t2518, 1D);
z_2522 = _t2521; }
}
return InvokeC(o_2499, "push", ref _ic[322], Call(cyl_13, V.Undef, x_2520, ((V)(39.2)), z_2522, ((V)(1.4)), ((V)(0.8)), ((V)("#111114")), NewObj(1).Put("n", ((V)(8D))).V));
}, 1, "", true));
Invoke(o_2499, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(44D)), ((V)(25D)), ((V)(31D)), GR_2488, Call(mt_35, V.Undef, NewObj(1).Put("r", ((V)(3.4))).V)), Call(slab_15, V.Undef, ((V)(0D)), ((V)(40.4)), ((V)(15.6)), ((V)(43.2)), ((V)(24.2)), ((V)(0.6)), SS_2489, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(3.2))).Put("shine", ((V)(1D))).V)), Call(slab_15, V.Undef, ((V)((-5.2))), ((V)(41.4)), ((V)(16.1)), ((V)(32D)), ((V)(22.2)), ((V)(0.7)), ((V)("#0c0d10")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(2.2))).V)), Call(slab_15, V.Undef, ((V)(16.2)), ((V)(41.4)), ((V)(16.1)), ((V)(9.2)), ((V)(22.2)), ((V)(0.7)), ((V)("#141518")), Call(cer_37, V.Undef, NewObj(1).Put("r", ((V)(1.8))).V)), Call(box_12, V.Undef, ((V)(10.4)), ((V)(43D)), ((V)(16.6)), ((V)(0.8)), ((V)(18D)), ((V)(1.2)), SS_2489, Call(mt_35, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("shine", ((V)(1D))).V)));
return o_2499;
return default;
}, 1, "", true));
Set(D_2490, "fx", Fn((V _arrowThis2531, int _argc2524, V c_2530, V _a2527, V _a2528, V _a2529, V[] _rest2525) => {
V p_2532 = default;
V k_2533 = default;
JsStrBuf f_2534 = null;
JsStrBuf v_2535 = null;
V tp_2536 = default;
V defs_2537 = default;
p_2532 = GetC(c_2530, "p", ref _ic[324]);
k_2533 = GetC(c_2530, "k", ref _ic[325]);
f_2534 = JsStrBuf.Local("");
f_2534.S("<g transform=\"").V(Call(plane_29, V.Undef, p_2532, ((V)(16.9)), ((V)(61.4)), ((V)((-19D))))).S("\"><rect x=\"0.6\" y=\"0.6\" width=\"26\" height=\"17\" rx=\"1.6\" fill=\"url(#mlW)\">").V(Call(an_31, V.Undef, ((V)("opacity")), ((V)("0.8;1;0.8")), ((V)(2.2)))).S("</rect><g transform=\"translate(13.6 13.4)\"><ellipse rx=\"9\" ry=\"1.8\" fill=\"#ffffff\" opacity=\"0.3\"/><g>").V(Call(atS_32, V.Undef, ((V)("scale")), ((V)("1 1;0.6 1;1 1")), ((V)(3D)))).S("<path d=\"M-3.6 0L-3 -6Q0 -7.6 3 -6L3.6 0Z\" fill=\"#f6efdc\" stroke=\"#cbb48a\" stroke-width=\"0.3\"/><g>").V(Call(atS_32, V.Undef, ((V)("scale")), ((V)("1 1;1.06 1.12;1 1")), ((V)(1.4)))).S("<rect x=\"-2.8\" y=\"-4.6\" width=\"5.6\" height=\"1.6\" fill=\"#d9363b\"/></g></g></g>").S("<rect x=\"0.6\" y=\"0.6\" width=\"26\" height=\"17\" rx=\"1.6\" fill=\"url(#mlG)\"/><path d=\"M4 2L10 17\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.18\"/></g>");
f_2534.S("<g transform=\"").V(Call(plane_29, V.Undef, p_2532, ((V)(16.9)), ((V)(62.4)), ((V)(12.2)))).S("\"><rect x=\"0.6\" y=\"1\" width=\"7.2\" height=\"3.4\" rx=\"0.6\" fill=\"#05070a\"/><text x=\"4.2\" y=\"3.6\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"2.5\" fill=\"#7fe8ff\">1:30").V(Call(anD_52, V.Undef, ((V)("opacity")), ((V)("1;0.55")), ((V)(1D)))).S("</text>").S("<circle cx=\"4.2\" cy=\"9.4\" r=\"2.6\" fill=\"none\" stroke=\"#7fe8ff\" stroke-width=\"0.35\" opacity=\"0.8\"/><circle cx=\"4.2\" cy=\"9.4\" r=\"1.9\" fill=\"#1d1f24\" stroke=\"").V(SS_2489).S("\" stroke-width=\"0.3\"/>").V(InvokeC(Call(rep_24, V.Undef, ((V)(4D)), Fn((V _arrowThis2545, int _argc2538, V i_2544, V _a2541, V _a2542, V _a2543, V[] _rest2539) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N((1.8 + (ToNum(i_2544) * 1.6))).S("\" cy=\"14.6\" r=\"0.5\" fill=\"#9aa3a8\"/>").End()));
}, 1, "", true)), "join", ref _ic[326], ((V)("")))).S("<rect x=\"1.4\" y=\"17\" width=\"5.6\" height=\"2\" rx=\"0.5\" fill=\"none\" stroke=\"#4fdc6a\" stroke-width=\"0.3\"/></g>");
v_2535 = new JsStrBuf("");
Call(rep_24, V.Undef, ((V)(7D)), Fn((V _arrowThis2553, int _argc2546, V i_2552, V _a2549, V _a2550, V _a2551, V[] _rest2547) => {
return ((V)(v_2535.S("<path d=\"M").N((3D + (ToNum(i_2552) * 3.4))).S(" 4V15\" stroke=\"#1a1b1e\" stroke-width=\"0.7\" stroke-linecap=\"round\"/>").Str));
}, 1, "", true));
f_2534.S("<g transform=\"").V(InvokeC(GetC(RD_8, "H3", ref _ic[327]), "planeX", ref _ic[328], p_2532, ((V)(22.15)), ((V)(62D)), ((V)((-10D))))).S("\">").S(v_2535.Str).S("</g>");
tp_2536 = Call(surf_55, V.Undef, p_2532, Arr(((V)((-22D))), ((V)(65.1)), ((V)((-15.5)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
f_2534.S("<g transform=\"").V(tp_2536).S("\"><rect x=\"1\" y=\"1\" width=\"42\" height=\"29\" rx=\"3\" fill=\"url(#mlT)\"/></g>");
defs_2537 = Add(Add(Call(G_61, V.Undef, ((V)("mlW")), Arr(Arr(((V)(0D)), ((V)("#ffe6a8"))), Arr(((V)(0.6)), ((V)("#f2b45a"))), Arr(((V)(1D)), ((V)("#8a4f1e")))), NewObj(2).Put("r", ((V)(1D))).Put("a", ((V)("cx=\"50%\" cy=\"65%\" r=\"75%\""))).V), Call(G_61, V.Undef, ((V)("mlG")), Arr(Arr(((V)(0D)), ((V)("#0a0b0e")), ((V)(0.55))), Arr(((V)(0.4)), ((V)("#0a0b0e")), ((V)(0.2))), Arr(((V)(0.55)), ((V)("#ffffff")), ((V)(0.12))), Arr(((V)(0.6)), ((V)("#0a0b0e")), ((V)(0.25))), Arr(((V)(1D)), ((V)("#0a0b0e")), ((V)(0.55)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))).V)), Call(G_61, V.Undef, ((V)("mlT")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.18))), Arr(((V)(0.5)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.15)))), NewObj(1).Put("a", ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))).V));
return NewObj(2).Put("defs", defs_2537).Put("front", ((V)(f_2534.Str))).V;
return default;
}, 1, "", true));
return D_2490;
return default;
}, 1, "", true));
draw4_74 = GetC(RD_8, "draw", ref _ic[329]);
Set(RD_8, "draw", Fn((V _arrowThis2562, int _argc2554, V r_2560, V o_2561, V _a2558, V _a2559, V[] _rest2555) => {
V res_2563 = default;
res_2563 = Call(draw4_74, V.Undef, r_2560, o_2561);
if (Truthy(((!(Truthy(res_2563)) ? V.True : V.False) is var _t2564 && Truthy(_t2564) ? _t2564 : GetC(res_2563, "_p5", ref _ic[330])))) {
return res_2563;
}
Set(res_2563, "_p5", ((V)(1D)));
try {
V p_2565 = default;
V sp_2566 = default;
p_2565 = InvokeC(RD_8, "projOf", ref _ic[331], ((V)(1D)));
sp_2566 = (Truthy(GetC(r_2560, "spec", ref _ic[334])) ? GetIdx(InvokeC(GetC(r_2560, "spec", ref _ic[332]), "split", ref _ic[333], NewRegExp(RX3, "[.@*+]", "")), 0D) : ((V)("")));
if (Truthy((GetK(PL_66, sp_2566) is var _t2567 && !Truthy(_t2567) ? _t2567 : GetC(res_2563, "bb", ref _ic[335])))) {
Set(res_2563, "players", InvokeC(Call(plOf_67, V.Undef, sp_2566, (o_2561 is var _t2578 && !Truthy(_t2578) ? _t2578 : GetC(o_2561, "st", ref _ic[342]))), "map", ref _ic[343], Fn((V _arrowThis2575, int _argc2568, V q_2574, V _a2571, V _a2572, V _a2573, V[] _rest2569) => {
Tup s_2576 = default;
s_2576 = CallT(p_2565, V.Undef, GetC(q_2574, "x", ref _ic[336]), ((V)(0D)), GetC(q_2574, "z", ref _ic[337]));
return NewObj(6).Put("x", s_2576.Get(0)).Put("y", s_2576.Get(1)).Put("v", GetC(q_2574, "v", ref _ic[338])).Put("a", GetC(q_2574, "a", ref _ic[339])).Put("b", (!(!(Truthy(GetC(q_2574, "b", ref _ic[340])))) ? V.True : V.False)).Put("d", (GetC(q_2574, "d", ref _ic[341]) is var _t2577 && Truthy(_t2577) ? _t2577 : ((V)(0D)))).V;
return default;
}, 1, "", true)));
}
if (Truthy((GetC(r_2560, "fog", ref _ic[344]) is var _t2579 && !Truthy(_t2579) ? _t2579 : GetC(res_2563, "bb", ref _ic[345])))) {
V F_2580 = default;
V pr_2581 = default;
Tup o0_2582 = default;
Tup dv_2583 = default;
V dl_2584 = default;
F_2580 = GetC(r_2560, "fog", ref _ic[346]);
pr_2581 = Fn((V _arrowThis2592, int _argc2585, V q_2591, V _a2588, V _a2589, V _a2590, V[] _rest2586) => {
return Call(p_2565, V.Undef, GetIdx(q_2591, 0D), GetIdx(q_2591, 1D), GetIdx(q_2591, 2D));
}, 1, "", true);
o0_2582 = CallT(p_2565, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dv_2583 = CallT(pr_2581, V.Undef, (GetC(F_2580, "dir", ref _ic[347]) is var _t2593 && Truthy(_t2593) ? _t2593 : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
dl_2584 = (((V)(Hypot((ToNum(dv_2583.Get(0)) - ToNum(o0_2582.Get(0))), (ToNum(dv_2583.Get(1)) - ToNum(o0_2582.Get(1)))))) is var _t2594 && Truthy(_t2594) ? _t2594 : ((V)(1D)));
Set(res_2563, "fog", NewObj(7).Put("t", GetC(F_2580, "t", ref _ic[348])).Put("style", GetC(F_2580, "style", ref _ic[349])).Put("tint", GetC(F_2580, "tint", ref _ic[350])).Put("pts", InvokeC(GetC(F_2580, "at", ref _ic[351]), "map", ref _ic[352], pr_2581)).Put("dir", Arr(((V)(((ToNum(dv_2583.Get(0)) - ToNum(o0_2582.Get(0))) / ToNum(dl_2584)))), ((V)(((ToNum(dv_2583.Get(1)) - ToNum(o0_2582.Get(1))) / ToNum(dl_2584)))))).Put("fl", Call(pr_2581, V.Undef, (GetC(F_2580, "fl", ref _ic[353]) is var _t2595 && Truthy(_t2595) ? _t2595 : Arr(GetIdx(GetIdx(GetC(F_2580, "at", ref _ic[354]), 0D), 0D), ((V)(0D)), GetIdx(GetIdx(GetC(F_2580, "at", ref _ic[355]), 0D), 2D))))).Put("cf", (Truthy(GetC(F_2580, "cf", ref _ic[357])) ? Call(pr_2581, V.Undef, GetC(F_2580, "cf", ref _ic[356])) : V.Null)).V);
}
} catch (System.Exception _ex2596) {
V e_2597 = default;
e_2597 = Caught(_ex2596);
InvokeC(G("console"), "warn", ref _ic[359], ((V)("reno plus5")), GetC(r_2560, "id", ref _ic[358]), e_2597);
}
return res_2563;
return default;
}, 2, "", true));
DJN_75 = ((V)("Tap the booth and a creature steps up in boss shades and a studio headset: one paw holding the ear cup, the other pumping the crowd, head bobbing to the beat while the decks spin and the EQ pumps."));
Set(RD_8, "SET5", NewObj(18).Put("CLB-031", NewObj(4).Put("spec", ((V)("pinball5"))).Put("play", ((V)("pin"))).Put("live", ((V)("Playable"))).Put("note", ((V)("A classic pinball cabinet: angled playfield under glass, two flippers, three pop bumpers, slingshots, a lit backglass with a score display and neon trim. Tap to play a ball."))).V).Put("CLB-051", NewObj(4).Put("spec", ((V)("danceCab"))).Put("play", ((V)("dance"))).Put("live", ((V)("2-player"))).Put("note", ((V)("An upright rhythm cabinet with a big screen, light-up marquee and two floor pads. Arrows scroll up the screen and the pad panels light on the beat. Tap and two creatures dance."))).V).Put("CLB-071", NewObj(6).Put("spec", ((V)("glowTable"))).Put("play", ((V)("table"))).Put("live", ((V)("2-player"))).Put("modes", Arr(((V)("Air Hockey")), ((V)("Billiards")))).Put("modeLbl", ((V)("GAME"))).Put("note", ((V)("A flip-top glow table: an icy air-hockey surface or a UV billiards felt with LED pockets. Tap and two creatures play a live match."))).V).Put("CLB-010", NewObj(4).Put("spec", ((V)("bubbleFan"))).Put("live", ((V)("Blows bubbles"))).Put("fog", NewObj(4).Put("t", ((V)(1D))).Put("style", ((V)("bubble"))).Put("at", Arr(Arr(((V)(0D)), ((V)(82D)), ((V)(10D))))).Put("dir", Arr(((V)(0.5)), ((V)(0.25)), ((V)(0.87)))).V).Put("note", ((V)("A retro floor fan that turns side to side, with a bubble-wand wheel spinning through a soap tray in front of the grille. Tap to switch on more bubbles."))).V).Put("CLB-030", NewObj(4).Put("spec", ((V)("fogMini"))).Put("live", ((V)("Fog \u00b7 light"))).Put("fog", NewObj(5).Put("t", ((V)(2D))).Put("style", ((V)("jet"))).Put("at", Arr(Arr(((V)(27D)), ((V)(15D)), ((V)(0D))))).Put("dir", Arr(((V)(1D)), ((V)(0.05)), ((V)(0.3)))).Put("fl", Arr(((V)(40D)), ((V)(0D)), ((V)(10D)))).V).Put("note", ((V)("A small Halloween fog machine with a carry handle, fluid tank and wired remote. Tap for short, light puffs that clear quickly."))).V).Put("CLB-050", NewObj(4).Put("spec", ((V)("hazer"))).Put("live", ((V)("Haze \u00b7 medium"))).Put("fog", NewObj(6).Put("t", ((V)(3D))).Put("style", ((V)("haze"))).Put("at", Arr(Arr(((V)(12D)), ((V)(31D)), ((V)(0D))))).Put("dir", Arr(((V)(1D)), ((V)(0.1)), ((V)(0.35)))).Put("fl", Arr(((V)(20D)), ((V)(0D)), ((V)(20D)))).Put("tint", Arr(((V)("#f2efff")), ((V)("#d6c8ff")), ((V)("#f6f6fa")))).V).Put("note", ((V)("A pro hazer on a road case with two UV blacklight cannons. Tap for a wider haze that settles into a low fog bank under UV light."))).V).Put("CLB-070", NewObj(4).Put("spec", ((V)("cryoJets"))).Put("live", ((V)("CO2 \u00b7 heavy"))).Put("fog", NewObj(6).Put("t", ((V)(4D))).Put("style", ((V)("up"))).Put("at", Arr(Arr(((V)((-40D))), ((V)(47D)), ((V)(10D))), Arr(((V)(40D)), ((V)(47D)), ((V)(10D))))).Put("fl", Arr(((V)(0D)), ((V)(0D)), ((V)(16D)))).Put("cf", Arr(((V)(6D)), ((V)(36D)), ((V)(24D)))).Put("tint", Arr(((V)("#ffffff")), ((V)("#e6f4ff")))).V).Put("note", ((V)("Two cryo CO2 jets on a steel tank shoot freezing white columns, and a confetti cannon fires on the beat. Tap for dense bursts and a thick, lasting floor fog."))).V).Put("CLB-090", NewObj(4).Put("spec", ((V)("mistMatrix"))).Put("live", ((V)("Mist \u00b7 max"))).Put("fog", NewObj(5).Put("t", ((V)(5D))).Put("style", ((V)("mist"))).Put("at", Arr(Arr(((V)(0D)), ((V)(84D)), ((V)(0D))), Arr(((V)(0D)), ((V)(98D)), ((V)(0D))), Arr(((V)(0D)), ((V)(110D)), ((V)(0D))))).Put("fl", Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))).Put("tint", Arr(((V)("#f6fbff")), ((V)("#eaf2ff")), ((V)("#fff4e6")))).V).Put("note", ((V)("An obsidian and titanium column with three floating mist rings and a zero-gravity bubble cloud. Tap for the densest, longest-lasting mist in the club."))).V).Put("CLB-082", NewObj(4).Put("spec", ((V)("bassReactor"))).Put("live", ((V)("Bass + haze"))).Put("fog", NewObj(5).Put("t", ((V)(5D))).Put("style", ((V)("ring"))).Put("at", Arr(Arr(((V)(0D)), ((V)(6D)), ((V)(4D))))).Put("fl", Arr(((V)(0D)), ((V)(0D)), ((V)(4D)))).Put("tint", Arr(((V)("#eef6ff")), ((V)("#f6ead6")))).V).Put("note", ((V)("Twin obsidian reactor towers with titanium drivers and a black-glass sub sphere levitating between them. Tap to play: sonic beams pulse and a haze ring rolls out across the floor."))).V).Put("CLB-015", NewObj(5).Put("spec", ((V)("djBooth"))).Put("sx", NewObj(1).Put("v", ((V)("table"))).V).Put("play", ((V)("dj"))).Put("live", ((V)("DJ set"))).Put("note", ((V)(JsStrBuf.Begin().S("A folding table with a cracked bed-sheet banner and a cheap 2-deck controller. ").V(DJN_75).End()))).V).Put("CLB-035", NewObj(5).Put("spec", ((V)("djBooth"))).Put("sx", NewObj(1).Put("v", ((V)("plywood"))).V).Put("play", ((V)("dj"))).Put("live", ((V)("DJ set"))).Put("note", ((V)(JsStrBuf.Begin().S("A plywood booth with a graffiti front, two turntables and a club mixer. ").V(DJN_75).End()))).V).Put("CLB-055", NewObj(5).Put("spec", ((V)("djBooth"))).Put("sx", NewObj(1).Put("v", ((V)("truss"))).V).Put("play", ((V)("dj"))).Put("live", ((V)("DJ set"))).Put("note", ((V)(JsStrBuf.Begin().S("Brushed aluminium truss with an edge-lit acrylic shield, two CDJs, a mixer and a laptop. ").V(DJN_75).End()))).V).Put("CLB-075", NewObj(5).Put("spec", ((V)("djBooth"))).Put("sx", NewObj(1).Put("v", ((V)("altar"))).V).Put("play", ((V)("dj"))).Put("live", ((V)("DJ set"))).Put("note", ((V)(JsStrBuf.Begin().S("A faceted obsidian altar with mirror shards and projection-mapped light lines. ").V(DJN_75).End()))).V).Put("CLB-095", NewObj(5).Put("spec", ((V)("djBooth"))).Put("sx", NewObj(1).Put("v", ((V)("cyber"))).V).Put("play", ((V)("dj"))).Put("live", ((V)("DJ set"))).Put("note", ((V)(JsStrBuf.Begin().S("A booth lifted on hydraulic pistons, with holographic jog rings and a 360\u00b0 hologram halo. ").V(DJN_75).End()))).V).Put("CLB-038", NewObj(5).Put("spec", ((V)("djBooth"))).Put("sx", NewObj(1).Put("v", ((V)("ctrl"))).V).Put("play", ((V)("dj"))).Put("live", ((V)("DJ set"))).Put("note", ((V)(JsStrBuf.Begin().S("A 2-channel controller and laptop on a black DJ desk. ").V(DJN_75).End()))).V).Put("CLB-058", NewObj(5).Put("spec", ((V)("djBooth"))).Put("sx", NewObj(1).Put("v", ((V)("vinyl"))).V).Put("play", ((V)("dj"))).Put("live", ((V)("DJ set"))).Put("note", ((V)(JsStrBuf.Begin().S("Two direct-drive turntables and a 4-channel mixer, with a crate of records under the desk. ").V(DJN_75).End()))).V).Put("CLB-078", NewObj(5).Put("spec", ((V)("djBooth"))).Put("sx", NewObj(1).Put("v", ((V)("quad"))).V).Put("play", ((V)("dj"))).Put("live", ((V)("DJ set"))).Put("note", ((V)(JsStrBuf.Begin().S("Four flagship CDJs around a gold rotary mixer on a wide gold-trimmed desk. ").V(DJN_75).End()))).V).Put("MOV-011", NewObj(4).Put("spec", ((V)("microLux"))).Put("name", ((V)("Compact Graphite Microwave on an Oak Stool"))).Put("live", ((V)("Popping"))).Put("note", ((V)("A modern compact microwave: graphite body, flush black-glass door, touch strip with a glowing timer, on a round oak stool. Popcorn puffs up inside."))).V).V);
edit4_76 = GetC(RD_8, "edit", ref _ic[360]);
Set(RD_8, "edit", Fn((V _arrowThis2605, int _argc2598, V rows_2604, V _a2601, V _a2602, V _a2603, V[] _rest2599) => {
return InvokeC(Call(edit4_76, V.Undef, rows_2604), "map", ref _ic[365], Fn((V _arrowThis2613, int _argc2606, V r_2612, V _a2609, V _a2610, V _a2611, V[] _rest2607) => {
return (Truthy(GetK(GetC(RD_8, "SET5", ref _ic[363]), GetC(r_2612, "id", ref _ic[364]))) ? Object_assign(NewObj(0).V, r_2612, GetK(GetC(RD_8, "SET5", ref _ic[361]), GetC(r_2612, "id", ref _ic[362]))) : r_2612);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "PLUS5", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
