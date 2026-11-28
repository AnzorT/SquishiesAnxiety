// reno-plus17.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus17_js
    {

        // n4 (reno-plus17.js:8), called directly
        static double H179(double v_117) { return (Round((v_117 * 10000D)) / 10000D); }
        // rA (reno-plus17.js:250), called directly
        static double H1475(double y_1462) { return ((12D * (0.8 + ((0.2 * y_1462) / 24D))) + 0.15); }
        static readonly IC[] _ic = new IC[329];
        public static void Run()
        {
Call(Named(boot_66 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
V pillowY_19 = default;
V pillowZ_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V N_24 = default;
double PI_25 = 0;
V GOLD_26 = default;
V CH_27 = default;
V xf_28 = default;
V tilt_29 = default;
V tiltAll_30 = default;
V rotF_31 = default;
V rod_32 = default;
V pipe_33 = default;
V fxEll_34 = default;
V frame_35 = default;
V kern_36 = default;
V cup_37 = default;
V holder_38 = default;
V an_39 = default;
V FONT_40 = default;
V W__41 = default;
V M__42 = default;
V F__43 = default;
V L__44 = default;
V PL_45 = default;
V G__46 = default;
V em_47 = default;
V rep_48 = default;
V P2_49 = default;
V n4_50 = default;
V R0_51 = default;
V CASE_52 = default;
V spark_53 = default;
V puffs_54 = default;
V can_55 = default;
V slTilt_56 = default;
V SLP_57 = default;
V slAt_58 = default;
double TX_59 = 0;
double STY_60 = 0;
V edit16_61 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[0]);
X_9 = GetC(G("window"), "House3D", ref _ic[1]);
if (!(Truthy(((((RD_8 is var _t62 && !Truthy(_t62) ? _t62 : GetC(RD_8, "PLUS16", ref _ic[2])) is var _t63 && !Truthy(_t63) ? _t63 : GetC(RD_8, "H16", ref _ic[3])) is var _t64 && !Truthy(_t64) ? _t64 : X_9) is var _t65 && !Truthy(_t65) ? _t65 : GetC(X_9, "K", ref _ic[4]))))) {
Call(G("setTimeout"), V.Undef, boot_66.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS17", ref _ic[5]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[6]);
{ V _t67 = K_10;
if (_t67.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t67));
{ V _t68 = Get(_t67, "solid");
solid_11 = _t68; }
{ V _t69 = Get(_t67, "box");
box_12 = _t69; }
{ V _t70 = Get(_t67, "cyl");
cyl_13 = _t70; }
{ V _t71 = Get(_t67, "ball");
ball_14 = _t71; }
{ V _t72 = Get(_t67, "slab");
slab_15 = _t72; }
{ V _t73 = Get(_t67, "slabX");
slabX_16 = _t73; }
{ V _t74 = Get(_t67, "arcW");
arcW_17 = _t74; }
{ V _t75 = Get(_t67, "disc");
disc_18 = _t75; }
{ V _t76 = Get(_t67, "pillowY");
pillowY_19 = _t76; }
{ V _t77 = Get(_t67, "pillowZ");
pillowZ_20 = _t77; }
{ V _t78 = Get(_t67, "shade");
shade_21 = _t78; }
{ V _t79 = Get(_t67, "mix");
mix_22 = _t79; }
{ V _t80 = Get(_t67, "f1");
f1_23 = _t80; } }
N_24 = GetC(RD_8, "N", ref _ic[7]);
PI_25 = System.Math.PI;
GOLD_26 = ((V)("#e2b14a"));
CH_27 = ((V)("#d5dde2"));
{ V _t81 = GetC(RD_8, "H16", ref _ic[8]);
if (_t81.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t81));
{ V _t82 = Get(_t81, "xf");
xf_28 = _t82; }
{ V _t83 = Get(_t81, "tilt");
tilt_29 = _t83; }
{ V _t84 = Get(_t81, "tiltAll");
tiltAll_30 = _t84; }
{ V _t85 = Get(_t81, "rotF");
rotF_31 = _t85; }
{ V _t86 = Get(_t81, "rod");
rod_32 = _t86; }
{ V _t87 = Get(_t81, "pipe");
pipe_33 = _t87; }
{ V _t88 = Get(_t81, "fxEll");
fxEll_34 = _t88; }
{ V _t89 = Get(_t81, "frame");
frame_35 = _t89; }
{ V _t90 = Get(_t81, "kern");
kern_36 = _t90; }
{ V _t91 = Get(_t81, "cup");
cup_37 = _t91; }
{ V _t92 = Get(_t81, "holder");
holder_38 = _t92; }
{ V _t93 = Get(_t81, "an");
an_39 = _t93; }
{ V _t94 = Get(_t81, "FONT");
FONT_40 = _t94; }
{ V _t95 = Get(_t81, "W_");
W__41 = _t95; }
{ V _t96 = Get(_t81, "M_");
M__42 = _t96; }
{ V _t97 = Get(_t81, "F_");
F__43 = _t97; }
{ V _t98 = Get(_t81, "L_");
L__44 = _t98; }
{ V _t99 = Get(_t81, "PL");
PL_45 = _t99; }
{ V _t100 = Get(_t81, "G_");
G__46 = _t100; }
{ V _t101 = Get(_t81, "em");
em_47 = _t101; }
{ V _t102 = Get(_t81, "rep");
rep_48 = _t102; } }
P2_49 = Fn((V _arrowThis110, int _argc103, V q_109, V _a106, V _a107, V _a108, V[] _rest104) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_109, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_109, 1D))).End()));
}, 1, "", true);
n4_50 = Fn((V _arrowThis118, int _argc111, V v_117, V _a114, V _a115, V _a116, V[] _rest112) => {
return ((V)((Round((ToNum(v_117) * 10000D)) / 10000D)));
}, 1, "", true);
R0_51 = Fn((V _arrowThis126, int _argc119, V s_125, V _a122, V _a123, V _a124, V[] _rest120) => {
V h_127 = default;
h_127 = ((V)(7D));
{
foreach (V _k128 in new JsIter(((V)(ToStrS(s_125))))) {
V ch_129 = default;
ch_129 = _k128;
h_127 = ((V)(((double)(ToInt32(ToNum(Add(((V)((ToNum(h_127) * 31D))), InvokeC(ch_129, "charCodeAt", ref _ic[9], ((V)(0D)))))) | ToInt32(0D)))));
}
}
h_127 = (((V)(System.Math.Abs(ToNum(h_127)))) is var _t130 && Truthy(_t130) ? _t130 : ((V)(1D)));
return Fn((V _arrowThis137, int _argc131, V _a133, V _a134, V _a135, V _a136, V[] _rest132) => {
h_127 = ((V)(((double)(ToInt32(((ToNum(h_127) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_127)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
CASE_52 = Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#f2c94c")), ((V)("#4f9a4a")), ((V)("#8a55c8")), ((V)("#ff9d4a")), ((V)("#2a2d34")), ((V)("#e86fa8")), ((V)("#3fc0c8")));
spark_53 = Fn((V _arrowThis151, int _argc138, V c_144, V x_145, V y_146, V z_147, V[] _rest139) => {
V s_148 = default;
V b_149 = default;
V col_150 = default;
s_148 = (_argc138 > 4 ? _rest139[0] : V.Undef);
b_149 = (_argc138 > 5 ? _rest139[1] : V.Undef);
col_150 = (_argc138 > 6 ? _rest139[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_49, V.Undef, InvokeC(c_144, "p", ref _ic[10], x_145, y_146, z_147))).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(c_144, "k", ref _ic[11])) * ToNum((s_148 is var _t152 && Truthy(_t152) ? _t152 : ((V)(1D))))))))).S(")\"><path d=\"M0 -4L1 -1L4 0L1 1L0 4L-1 1L-4 0L-1 -1Z\" fill=\"").V((col_150 is var _t153 && Truthy(_t153) ? _t153 : ((V)("#ffffff")))).S("\" opacity=\"0\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(1.8)), b_149)).S("</path></g>").End()));
}, 7, "", true);
puffs_54 = Fn((V _arrowThis167, int _argc154, V c_160, V x_161, V y_162, V z_163, V[] _rest155) => {
V n_164 = default;
V col_165 = default;
V d_166 = default;
n_164 = (_argc154 > 4 ? _rest155[0] : V.Undef);
col_165 = (_argc154 > 5 ? _rest155[1] : V.Undef);
d_166 = (_argc154 > 6 ? _rest155[2] : V.Undef);
return InvokeC(Call(rep_48, V.Undef, n_164, Fn((V _arrowThis175, int _argc168, V i_174, V _a171, V _a172, V _a173, V[] _rest169) => {
V q_176 = default;
double b_177 = 0;
q_176 = InvokeC(c_160, "p", ref _ic[12], Add(x_161, ((V)((((ToNum(i_174) % 3D) - 1D) * 2.4)))), y_162, z_163);
b_177 = H179((((-ToNum(i_174)) * ToNum((d_166 is var _t178 && Truthy(_t178) ? _t178 : ((V)(2.4))))) / ToNum(n_164)));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_176, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_176, 1D))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(GetC(c_160, "k", ref _ic[13]))))))).S("\" fill=\"").V((col_165 is var _t180 && Truthy(_t180) ? _t180 : ((V)("#ffffff")))).S("\" opacity=\"0\">").V(Call(an_39, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_176, 1D))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_176, 1D)) - (14D * ToNum(GetC(c_160, "k", ref _ic[14])))))))).End())), (d_166 is var _t181 && Truthy(_t181) ? _t181 : ((V)(2.4))), ((V)(b_177)))).V(Call(an_39, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(GetC(c_160, "k", ref _ic[15]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((3.4 * ToNum(GetC(c_160, "k", ref _ic[16]))))))).End())), (d_166 is var _t182 && Truthy(_t182) ? _t182 : ((V)(2.4))), ((V)(b_177)))).V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), (d_166 is var _t183 && Truthy(_t183) ? _t183 : ((V)(2.4))), ((V)(b_177)))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _ic[17], ((V)("")));
}, 7, "", true);
can_55 = FnTup((V _arrowThis195, int _argc184, V x_190, V y_191, V z_192, V col_193, V[] _rest185) => {
V h_194 = default;
h_194 = (_argc184 > 4 ? _rest185[0] : V.Undef);
return new Tup(Call(cyl_13, V.Undef, x_190, y_191, z_192, ((V)(3.2)), (h_194 is var _t196 && Truthy(_t196) ? _t196 : ((V)(10D))), col_193, Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(0.8)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum((h_194 is var _t197 && Truthy(_t197) ? _t197 : ((V)(10D)))) - 0.8))), ((V)(0D)), ((V)(1D))), Arr((h_194 is var _t198 && Truthy(_t198) ? _t198 : ((V)(10D))), ((V)(0D)), ((V)(0.8))))).V)), Call(cyl_13, V.Undef, x_190, Add(y_191, ((V)((ToNum((h_194 is var _t199 && Truthy(_t199) ? _t199 : ((V)(10D)))) * 0.42)))), z_192, ((V)(3.25)), ((V)(2D)), ((V)("#ffffff")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V), Call(cyl_13, V.Undef, x_190, Add(y_191, (h_194 is var _t200 && Truthy(_t200) ? _t200 : ((V)(10D)))), z_192, ((V)(2.6)), ((V)(0.3)), CH_27, Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).V)));
}, 5, "", true);
Set(N_24, "crate17", Fn((V _arrowThis208, int _argc201, V S_207, V _a204, V _a205, V _a206, V[] _rest202) => {
return NewObj(5).Put("w", ((V)(98D))).Put("d", ((V)(50D))).Put("topH", ((V)(31D))).Put("topW", ((V)(60D))).Put("build", Fn((V _arrowThis215, int _argc209, V _a211, V _a212, V _a213, V _a214, V[] _rest210) => {
V o_216 = default;
V BL_217 = default;
V BD_218 = default;
V PLY_219 = default;
o_216 = Arr();
BL_217 = ((V)("#3f7fc8"));
BD_218 = Call(shade_21, V.Undef, BL_217, ((V)(0.68)));
PLY_219 = ((V)("#d9b98a"));
InvokeC(Arr(((V)((-21D))), ((V)(21D))), "forEach", ref _ic[21], Fn((V _arrowThis227, int _argc220, V x_226, V _a223, V _a224, V _a225, V[] _rest221) => {
double w_228 = 0;
double h_229 = 0;
double d_230 = 0;
w_228 = 40D;
h_229 = 28D;
d_230 = 38D;
InvokeC(o_216, "push", ref _ic[18], Call(box_12, V.Undef, x_226, ((V)(0D)), ((V)(0D)), ((V)(w_228)), ((V)(h_229)), ((V)(d_230)), BL_217, Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(3D))).Put("bev", ((V)(1.2))).V)), Call(box_12, V.Undef, x_226, ((V)(0D)), ((V)(0D)), ((V)((w_228 + 1.4))), ((V)(3.4)), ((V)((d_230 + 1.4))), Call(shade_21, V.Undef, BL_217, ((V)(0.88))), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(3.4))).V)), Call(box_12, V.Undef, x_226, ((V)((h_229 - 3.4))), ((V)(0D)), ((V)((w_228 + 1.4))), ((V)(3.4)), ((V)((d_230 + 1.4))), Call(shade_21, V.Undef, BL_217, ((V)(0.88))), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(3.4))).V)));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis238, int _argc231, V i_237, V _a234, V _a235, V _a236, V[] _rest232) => {
return Call(rep_48, V.Undef, ((V)(2D)), Fn((V _arrowThis246, int _argc239, V j_245, V _a242, V _a243, V _a244, V[] _rest240) => {
return InvokeC(o_216, "push", ref _ic[19], Call(box_12, V.Undef, ((V)(((ToNum(x_226) - 12D) + (ToNum(i_237) * 12D)))), ((V)((6D + (ToNum(j_245) * 9.6)))), ((V)(((d_230 / 2D) + 0.05))), ((V)(8.4)), ((V)(6.6)), ((V)(0.4)), BD_218, NewObj(3).Put("r", ((V)(1.6))).Put("noOut", ((V)(1D))).Put("mat", ((V)("pl"))).V));
}, 1, "", true));
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis254, int _argc247, V i_253, V _a250, V _a251, V _a252, V[] _rest248) => {
return Call(rep_48, V.Undef, ((V)(2D)), Fn((V _arrowThis262, int _argc255, V j_261, V _a258, V _a259, V _a260, V[] _rest256) => {
return InvokeC(o_216, "push", ref _ic[20], Call(box_12, V.Undef, Add(Add(x_226, ((V)((w_228 / 2D)))), ((V)(0.05))), ((V)((6D + (ToNum(j_261) * 9.6)))), ((V)(((-12D) + (ToNum(i_253) * 12D)))), ((V)(0.4)), ((V)(6.6)), ((V)(8.4)), BD_218, NewObj(3).Put("r", ((V)(1.6))).Put("noOut", ((V)(1D))).Put("mat", ((V)("pl"))).V));
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_216, "push", ref _ic[22], Call(box_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(1D)), ((V)(94D)), ((V)(2.4)), ((V)(46D)), PLY_219, Call(W__41, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("yaw", ((V)(0.035))).V)), Call(cyl_13, V.Undef, ((V)(26D)), ((V)(30.45)), ((V)((-10D))), ((V)(5D)), ((V)(0.1)), ((V)("#8a6a40")), NewObj(3).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.35))).V));
InvokeC(o_216, "push", ref _ic[23], Call(box_12, V.Undef, ((V)((-16D))), ((V)(30.4)), ((V)(3D)), ((V)(32D)), ((V)(3.8)), ((V)(30D)), ((V)("#ead6ae")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("yaw", ((V)((-0.14)))).V)), Call(cyl_13, V.Undef, ((V)((-16D))), ((V)(34.2)), ((V)(3D)), ((V)(6.4)), ((V)(0.25)), ((V)("#d9363b")), NewObj(2).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)((-16D))), ((V)(34.5)), ((V)(3D)), ((V)(4D)), ((V)(0.2)), ((V)("#ffffff")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V), Call(cyl_13, V.Undef, ((V)((-24D))), ((V)(34.25)), ((V)(10D)), ((V)(3D)), ((V)(0.1)), ((V)("#c9a060")), NewObj(3).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.5))).V));
InvokeC(Call(can_55, V.Undef, ((V)(20D)), ((V)(30.4)), ((V)(8D)), ((V)("#4f9a4a"))), "forEach", ref _ic[25], Fn((V _arrowThis270, int _argc263, V s_269, V _a266, V _a267, V _a268, V[] _rest264) => {
return InvokeC(o_216, "push", ref _ic[24], s_269);
}, 1, "", true));
InvokeC(o_216, "push", ref _ic[26], Call(ball_14, V.Undef, ((V)(33D)), ((V)(30.4)), ((V)(12D)), ((V)(3.2)), ((V)("#ffffff")), NewObj(5).Put("sy", ((V)(0.8))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).V), Call(ball_14, V.Undef, ((V)(31D)), ((V)(30.4)), ((V)(15D)), ((V)(2.4)), ((V)("#f3f3f3")), NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).V));
return o_216;
return default;
}, 0, "build", true)).V;
}, 1, "", true));
Set(N_24, "lift17", Fn((V _arrowThis278, int _argc271, V S_277, V _a274, V _a275, V _a276, V[] _rest272) => {
double W_279 = 0;
double D2_280 = 0;
V OAK_281 = default;
V WH_282 = default;
V LG_283 = default;
double FL_284 = 0;
double TY_285 = 0;
double TZ_286 = 0;
double TD_287 = 0;
W_279 = 96D;
D2_280 = 50D;
OAK_281 = ((V)("#d9a066"));
WH_282 = ((V)("#f4efe6"));
LG_283 = ((V)("#b98048"));
FL_284 = 13D;
TY_285 = 40D;
TZ_286 = (-14D);
TD_287 = 30D;
return NewObj(6).Put("w", ((V)((W_279 + 6D)))).Put("d", ((V)((D2_280 + 14D)))).Put("topH", ((V)((TY_285 + 3D)))).Put("topZ", ((V)(TZ_286))).Put("topW", ((V)(50D))).Put("build", Fn((V _arrowThis294, int _argc288, V _a290, V _a291, V _a292, V _a293, V[] _rest289) => {
V o_295 = default;
double BX_296 = 0;
double BZ_297 = 0;
V R_298 = default;
o_295 = Arr();
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[28], Fn((V _arrowThis310, int _argc299, V _a301, V _a302, V _a303, V _a304, V[] _rest300) => {
V sx_307 = default;
V sz_309 = default;
{ V _t305 = ListOf(_a301);
{ V _t306 = GetIdx(_t305, 0D);
sx_307 = _t306; }
{ V _t308 = GetIdx(_t305, 1D);
sz_309 = _t308; }
}
return InvokeC(o_295, "push", ref _ic[27], Call(cyl_13, V.Undef, ((V)((ToNum(sx_307) * ((W_279 / 2D) - 7D)))), ((V)(0D)), ((V)((ToNum(sz_309) * ((D2_280 / 2D) - 7D)))), ((V)(2.6)), ((V)(6D)), LG_283, Call(W__41, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V)));
}, 1, "", true));
InvokeC(o_295, "push", ref _ic[29], Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(W_279)), ((V)((FL_284 - 6D))), ((V)(D2_280)), WH_282, Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(2D))).Put("bev", ((V)(1.2))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(FL_284)), ((V)(0D)), ((V)((W_279 - 6D))), ((V)(0.4)), ((V)((D2_280 - 6D))), ((V)("#4a3a40")), NewObj(3).Put("r", ((V)(0.6))).Put("noOut", ((V)(1D))).Put("mat", ((V)("fab"))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[31], Fn((V _arrowThis318, int _argc311, V sz_317, V _a314, V _a315, V _a316, V[] _rest312) => {
return InvokeC(o_295, "push", ref _ic[30], Call(box_12, V.Undef, ((V)(0D)), ((V)(FL_284)), ((V)((ToNum(sz_317) * ((D2_280 / 2D) - 1.5)))), ((V)(W_279)), ((V)((26D - FL_284))), ((V)(3D)), WH_282, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[33], Fn((V _arrowThis326, int _argc319, V sx_325, V _a322, V _a323, V _a324, V[] _rest320) => {
return InvokeC(o_295, "push", ref _ic[32], Call(box_12, V.Undef, ((V)((ToNum(sx_325) * ((W_279 / 2D) - 1.5)))), ((V)(FL_284)), ((V)(0D)), ((V)(3D)), ((V)((26D - FL_284))), ((V)((D2_280 - 6D))), WH_282, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
}, 1, "", true));
InvokeC(o_295, "push", ref _ic[34], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(9D)), ((V)(((D2_280 / 2D) + 0.05))), ((V)((W_279 - 12D))), ((V)(0.6)), ((V)(0.4)), Call(shade_21, V.Undef, WH_282, ((V)(0.85))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[36], Fn((V _arrowThis334, int _argc327, V sz_333, V _a330, V _a331, V _a332, V[] _rest328) => {
return InvokeC(o_295, "push", ref _ic[35], Call(box_12, V.Undef, ((V)(0D)), ((V)(26D)), ((V)((ToNum(sz_333) * ((D2_280 / 2D) - 1.6)))), ((V)((W_279 + 1D))), ((V)(2.2)), ((V)(3.4)), OAK_281, Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[38], Fn((V _arrowThis342, int _argc335, V sx_341, V _a338, V _a339, V _a340, V[] _rest336) => {
return InvokeC(o_295, "push", ref _ic[37], Call(box_12, V.Undef, ((V)((ToNum(sx_341) * ((W_279 / 2D) - 1.6)))), ((V)(26D)), ((V)(0D)), ((V)(3.4)), ((V)(2.2)), ((V)((D2_280 - 5D))), OAK_281, Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(9D)), Fn((V _arrowThis350, int _argc343, V i_349, V _a346, V _a347, V _a348, V[] _rest344) => {
return InvokeC(o_295, "push", ref _ic[39], Call(box_12, V.Undef, ((V)(((-38D) + (ToNum(i_349) * 3.1)))), ((V)((FL_284 + 0.4))), ((V)(6D)), ((V)(2.4)), ((V)(12.6)), ((V)(11D)), GetIdx(CASE_52, (ToNum(i_349) % 9D)), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", ((V)((((ToNum(i_349) % 3D) - 1D) * 0.05)))).V)));
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(7D)), Fn((V _arrowThis358, int _argc351, V i_357, V _a354, V _a355, V _a356, V[] _rest352) => {
return InvokeC(o_295, "push", ref _ic[40], Call(box_12, V.Undef, ((V)((8D + (ToNum(i_357) * 3.1)))), ((V)((FL_284 + 0.4))), ((V)(6D)), ((V)(2.4)), ((V)(12.6)), ((V)(11D)), GetIdx(CASE_52, (ToNum(Add(i_357, ((V)(4D)))) % 9D)), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", ((V)(((ToNum(i_357) % 2D) * 0.06)))).V)));
}, 1, "", true));
InvokeC(o_295, "push", ref _ic[41], Call(box_12, V.Undef, ((V)((-2D))), ((V)((FL_284 + 0.4))), ((V)(9D)), ((V)(10D)), ((V)(1.6)), ((V)(13D)), ((V)("#2a2d34")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", ((V)(0.2))).V)), Call(box_12, V.Undef, ((V)((-1.5))), ((V)((FL_284 + 2D))), ((V)(9D)), ((V)(9.4)), ((V)(1.4)), ((V)(12.4)), ((V)("#e86fa8")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", ((V)(0.32))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[42], Fn((V _arrowThis366, int _argc359, V sg_365, V _a362, V _a363, V _a364, V[] _rest360) => {
double x_367 = 0;
x_367 = (ToNum(sg_365) * 41.5);
Invoke(o_295, "push", Call(rod_32, V.Undef, Arr(((V)(x_367)), ((V)((FL_284 + 1.8))), ((V)((-4D)))), Arr(((V)(x_367)), ((V)((TY_285 - 1.8))), ((V)((TZ_286 - 10D)))), ((V)(0.8)), CH_27, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(rod_32, V.Undef, Arr(((V)(x_367)), ((V)((FL_284 + 1.8))), ((V)((-18D)))), Arr(((V)(x_367)), ((V)((TY_285 - 1.8))), ((V)((TZ_286 + 8D)))), ((V)(0.8)), CH_27, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(ball_14, V.Undef, ((V)(x_367)), ((V)((((FL_284 + TY_285) / 2D) - 0.9))), ((V)((-11D))), ((V)(1.3)), CH_27, Call(M__42, V.Undef, NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(8D))).V)), Call(box_12, V.Undef, ((V)(x_367)), ((V)(FL_284)), ((V)((-11D))), ((V)(3D)), ((V)(1D)), ((V)(16D)), CH_27, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_12, V.Undef, ((V)(x_367)), ((V)((TY_285 - 1D))), ((V)(TZ_286)), ((V)(3D)), ((V)(1D)), ((V)(24D)), CH_27, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
return default;
}, 1, "", true));
InvokeC(o_295, "push", ref _ic[43], Call(box_12, V.Undef, ((V)(0D)), ((V)(TY_285)), ((V)((TZ_286 - 2D))), ((V)((W_279 - 2D))), ((V)(3D)), ((V)(TD_287)), OAK_281, Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
BX_296 = (-12D);
BZ_297 = (TZ_286 + 4D);
InvokeC(o_295, "push", ref _ic[44], Call(cyl_13, V.Undef, ((V)(BX_296)), ((V)((TY_285 + 3D))), ((V)(BZ_297)), ((V)(8.4)), ((V)(4.6)), ((V)("#e86f5a")), Call(PL_45, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(4.6)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_13, V.Undef, ((V)(BX_296)), ((V)((TY_285 + 7.2))), ((V)(BZ_297)), ((V)(7.6)), ((V)(0.4)), ((V)("#a8402c")), NewObj(2).Put("n", ((V)(16D))).Put("noOut", ((V)(1D))).V));
R_298 = Call(R0_51, V.Undef, ((V)("chips")));
Call(rep_48, V.Undef, ((V)(9D)), Fn((V _arrowThis375, int _argc368, V i_374, V _a371, V _a372, V _a373, V[] _rest369) => {
return InvokeC(o_295, "push", ref _ic[45], Call(ball_14, V.Undef, ((V)((BX_296 + ((ToNum(Call(R_298, V.Undef)) - 0.5) * 10D)))), ((V)(((TY_285 + 7.2) + (ToNum(Call(R_298, V.Undef)) * 2D)))), ((V)((BZ_297 + ((ToNum(Call(R_298, V.Undef)) - 0.5) * 8D)))), ((V)(2.4)), ((V)((NumTruthy((ToNum(i_374) % 2D)) ? "#f2c94c" : "#e8b23a"))), NewObj(4).Put("sy", ((V)(0.32))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V));
}, 1, "", true));
InvokeC(Call(can_55, V.Undef, ((V)(14D)), ((V)((TY_285 + 3D))), ((V)((TZ_286 + 2D))), ((V)("#d9363b"))), "forEach", ref _ic[47], Fn((V _arrowThis383, int _argc376, V s_382, V _a379, V _a380, V _a381, V[] _rest377) => {
return InvokeC(o_295, "push", ref _ic[46], s_382);
}, 1, "", true));
InvokeC(o_295, "push", ref _ic[48], Call(box_12, V.Undef, ((V)(30D)), ((V)((TY_285 + 3D))), ((V)((TZ_286 - 2D))), ((V)(5D)), ((V)(1.8)), ((V)(14D)), ((V)("#3a3b40")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(1.4))).Put("yaw", ((V)(0.3))).V)));
return o_295;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "glass17", Fn((V _arrowThis391, int _argc384, V S_390, V _a387, V _a388, V _a389, V[] _rest385) => {
double W_392 = 0;
double D2_393 = 0;
double H_394 = 0;
V ST_395 = default;
V GL_396 = default;
W_392 = 100D;
D2_393 = 52D;
H_394 = 28D;
ST_395 = ((V)("#26272b"));
GL_396 = ((V)("#5a6470"));
return NewObj(5).Put("w", ((V)((W_392 + 6D)))).Put("d", ((V)((D2_393 + 6D)))).Put("topH", ((V)((H_394 + 1.6)))).Put("topW", ((V)(60D))).Put("build", Fn((V _arrowThis403, int _argc397, V _a399, V _a400, V _a401, V _a402, V[] _rest398) => {
V o_404 = default;
V R_405 = default;
o_404 = Arr();
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[50], Fn((V _arrowThis417, int _argc406, V _a408, V _a409, V _a410, V _a411, V[] _rest407) => {
V sx_414 = default;
V sz_416 = default;
{ V _t412 = ListOf(_a408);
{ V _t413 = GetIdx(_t412, 0D);
sx_414 = _t413; }
{ V _t415 = GetIdx(_t412, 1D);
sz_416 = _t415; }
}
return InvokeC(o_404, "push", ref _ic[49], Call(box_12, V.Undef, ((V)((ToNum(sx_414) * ((W_392 / 2D) - 2D)))), ((V)(0D)), ((V)((ToNum(sz_416) * ((D2_393 / 2D) - 2D)))), ((V)(3D)), ((V)(H_394)), ((V)(3D)), ST_395, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((H_394 - 2.4))), ((V)(5D))), "forEach", ref _ic[55], Fn((V _arrowThis425, int _argc418, V y_424, V _a421, V _a422, V _a423, V[] _rest419) => {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[52], Fn((V _arrowThis433, int _argc426, V sz_432, V _a429, V _a430, V _a431, V[] _rest427) => {
return InvokeC(o_404, "push", ref _ic[51], Call(slabX_16, V.Undef, ((V)(0D)), y_424, ((V)((ToNum(sz_432) * ((D2_393 / 2D) - 2D)))), ((V)((W_392 - 4D))), ((V)(2.4)), ((V)(2.4)), ST_395, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[54], Fn((V _arrowThis441, int _argc434, V sx_440, V _a437, V _a438, V _a439, V[] _rest435) => {
return InvokeC(o_404, "push", ref _ic[53], Call(box_12, V.Undef, ((V)((ToNum(sx_440) * ((W_392 / 2D) - 2D)))), y_424, ((V)(0D)), ((V)(2.4)), ((V)(2.4)), ((V)((D2_393 - 4D))), ST_395, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_404, "push", ref _ic[56], Call(box_12, V.Undef, ((V)(0D)), ((V)(7.4)), ((V)(0D)), ((V)((W_392 - 6D))), ((V)(1.2)), ((V)((D2_393 - 6D))), GL_396, NewObj(3).Put("r", ((V)(1D))).Put("op", ((V)(0.5))).Put("shine", ((V)(1D))).V));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _ic[58], Fn((V _arrowThis449, int _argc442, V i_448, V _a445, V _a446, V _a447, V[] _rest443) => {
return InvokeC(o_404, "push", ref _ic[57], Call(box_12, V.Undef, ((V)(((-24D) + (ToNum(i_448) * 2D)))), ((V)((8.6 + (ToNum(i_448) * 1.6)))), ((V)(2D)), ((V)(18D)), ((V)(1.6)), ((V)(13D)), GetK(Arr(((V)("#3f7fc8")), ((V)("#2a2d34")), ((V)("#d9363b"))), i_448), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("yaw", ((V)(((ToNum(i_448) * 0.12) - 0.1)))).V)));
}, 1, "", true));
InvokeC(o_404, "push", ref _ic[59], Call(box_12, V.Undef, ((V)(22D)), ((V)(8.6)), ((V)(4D)), ((V)(16D)), ((V)(3D)), ((V)(9D)), ((V)("#2a2c33")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(3D))).Put("yaw", ((V)((-0.3)))).V)), Call(ball_14, V.Undef, ((V)(18D)), ((V)(11.4)), ((V)(2D)), ((V)(1D)), ((V)("#4fd06a")), NewObj(3).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(26D)), ((V)(11.4)), ((V)(6D)), ((V)(1D)), ((V)("#ff5a4a")), NewObj(3).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("noOut", ((V)(1D))).V));
InvokeC(o_404, "push", ref _ic[60], Call(box_12, V.Undef, ((V)(0D)), ((V)(H_394)), ((V)(0D)), ((V)(W_392)), ((V)(1.6)), ((V)(D2_393)), GL_396, NewObj(3).Put("r", ((V)(2D))).Put("op", ((V)(0.55))).Put("shine", ((V)(1D))).V));
InvokeC(o_404, "push", ref _ic[61], Call(cyl_13, V.Undef, ((V)((-20D))), ((V)((H_394 + 1.6))), ((V)((-6D))), ((V)(9D)), ((V)(5D)), ((V)("#cfe8f2")), NewObj(4).Put("n", ((V)(18D))).Put("op", ((V)(0.55))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))).V));
R_405 = Call(R0_51, V.Undef, ((V)("candy")));
Call(rep_48, V.Undef, ((V)(10D)), Fn((V _arrowThis457, int _argc450, V i_456, V _a453, V _a454, V _a455, V[] _rest451) => {
return InvokeC(o_404, "push", ref _ic[62], Call(ball_14, V.Undef, ((V)(((-20D) + ((ToNum(Call(R_405, V.Undef)) - 0.5) * 11D)))), ((V)(((H_394 + 3D) + (ToNum(Call(R_405, V.Undef)) * 2D)))), ((V)(((-6D) + ((ToNum(Call(R_405, V.Undef)) - 0.5) * 9D)))), ((V)(1.6)), GetIdx(CASE_52, (ToNum(i_456) % 6D)), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 1, "", true));
InvokeC(o_404, "push", ref _ic[63], Call(cyl_13, V.Undef, ((V)(24D)), ((V)((H_394 + 1.6))), ((V)((-8D))), ((V)(4.6)), ((V)(6D)), ((V)("#e9e2d4")), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V));
Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis465, int _argc458, V i_464, V _a461, V _a462, V _a463, V[] _rest459) => {
return InvokeC(o_404, "push", ref _ic[64], Call(ball_14, V.Undef, ((V)((24D + (FdLibm.Cos((ToNum(i_464) * 1.26)) * 2.4)))), ((V)(((H_394 + 7D) + ((ToNum(i_464) % 2D) * 2D)))), ((V)(((-8D) + (FdLibm.Sin((ToNum(i_464) * 1.26)) * 2.4)))), ((V)(2.4)), ((V)((NumTruthy((ToNum(i_464) % 2D)) ? "#6fae5a" : "#86c46a"))), NewObj(3).Put("sy", ((V)(1.3))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(8D)), ((V)(12D))), Arr(((V)((-6D))), ((V)(14D)))), "forEach", ref _ic[66], Fn((V _arrowThis477, int _argc466, V _a468, V _a469, V _a470, V _a471, V[] _rest467) => {
V x_474 = default;
V z_476 = default;
{ V _t472 = ListOf(_a468);
{ V _t473 = GetIdx(_t472, 0D);
x_474 = _t473; }
{ V _t475 = GetIdx(_t472, 1D);
z_476 = _t475; }
}
return InvokeC(o_404, "push", ref _ic[65], Call(cyl_13, V.Undef, x_474, ((V)((H_394 + 1.6))), z_476, ((V)(4D)), ((V)(0.5)), ((V)("#c9a87a")), NewObj(1).Put("n", ((V)(14D))).V));
}, 1, "", true));
return o_404;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "fridgeT17", Fn((V _arrowThis485, int _argc478, V S_484, V _a481, V _a482, V _a483, V[] _rest479) => {
double W_486 = 0;
double D2_487 = 0;
V BODY_488 = default;
V TOPC_489 = default;
V CANS_490 = default;
W_486 = 120D;
D2_487 = 56D;
BODY_488 = ((V)("#2b2d33"));
TOPC_489 = ((V)("#14161c"));
CANS_490 = Arr(((V)("#d9363b")), ((V)("#3f7fc8")), ((V)("#f2c94c")), ((V)("#4f9a4a")), ((V)("#ff9d4a")), ((V)("#e86fa8")));
return NewObj(7).Put("w", ((V)((W_486 + 6D)))).Put("d", ((V)((D2_487 + 14D)))).Put("topH", ((V)(36.4))).Put("topW", ((V)(70D))).Put("glow", Fn((V _arrowThis497, int _argc491, V _a493, V _a494, V _a495, V _a496, V[] _rest492) => {
return NewObj(3).Put("y", ((V)(18D))).Put("r", ((V)(70D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis504, int _argc498, V _a500, V _a501, V _a502, V _a503, V[] _rest499) => {
V o_505 = default;
o_505 = Arr();
InvokeC(o_505, "push", ref _ic[67], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_486 - 10D))), ((V)(4D)), ((V)((D2_487 - 10D))), ((V)("#141519")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(((D2_487 / 2D) - 4.6))), ((V)((W_486 - 14D))), ((V)(1.2)), ((V)(0.5)), ((V)("#5fc8ff")), Call(em_47, V.Undef)));
InvokeC(o_505, "push", ref _ic[68], Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(W_486)), ((V)(30D)), ((V)(D2_487)), BODY_488, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)((W_486 + 2D))), ((V)(2.4)), ((V)((D2_487 + 2D))), TOPC_489, Call(G__46, V.Undef, NewObj(1).Put("r", ((V)(3D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[75], Fn((V _arrowThis513, int _argc506, V sg_512, V _a509, V _a510, V _a511, V[] _rest507) => {
double x_514 = 0;
double zf_515 = 0;
x_514 = (ToNum(sg_512) * 29D);
zf_515 = (D2_487 / 2D);
InvokeC(o_505, "push", ref _ic[69], Call(box_12, V.Undef, ((V)(x_514)), ((V)(6.4)), ((V)((zf_515 + 2.4))), ((V)(52D)), ((V)(24D)), ((V)(5D)), ((V)("#3a3d44")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(x_514)), ((V)(8.4)), ((V)((zf_515 + 4.95))), ((V)(47D)), ((V)(20D)), ((V)(0.4)), ((V)("#cfeeff")), Call(em_47, V.Undef, NewObj(1).Put("op", ((V)(0.95))).V)));
InvokeC(Arr(Arr(((V)(10.4)), ((V)(0D))), Arr(((V)(19.6)), ((V)(1D)))), "forEach", ref _ic[71], Fn((V _arrowThis527, int _argc516, V _a518, V _a519, V _a520, V _a521, V[] _rest517) => {
V y_524 = default;
V j_526 = default;
{ V _t522 = ListOf(_a518);
{ V _t523 = GetIdx(_t522, 0D);
y_524 = _t523; }
{ V _t525 = GetIdx(_t522, 1D);
j_526 = _t525; }
}
return Call(rep_48, V.Undef, ((V)(6D)), Fn((V _arrowThis535, int _argc528, V i_534, V _a531, V _a532, V _a533, V[] _rest529) => {
return InvokeC(o_505, "push", ref _ic[70], Call(cyl_13, V.Undef, ((V)(((x_514 - 18.5) + (ToNum(i_534) * 7.4)))), y_524, ((V)((zf_515 + 7.6))), ((V)(2.8)), ((V)(8D)), GetIdx(CANS_490, (ToNum(Add(Add(i_534, ((V)((ToNum(j_526) * 2D)))), ((V)((GtN(sg_512, 0D) ? 3D : 0D))))) % 6D)), Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(0.7)), ((V)(0D)), ((V)(1D))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.85))))).V)));
}, 1, "", true));
}, 1, "", true));
InvokeC(o_505, "push", ref _ic[72], Call(box_12, V.Undef, ((V)(x_514)), ((V)(6.4)), ((V)((zf_515 + 10.6))), ((V)(52D)), ((V)(24D)), ((V)(0.8)), ((V)("#d8f0ff")), NewObj(3).Put("r", ((V)(1.6))).Put("op", ((V)(0.28))).Put("shine", ((V)(1D))).V), Call(slabX_16, V.Undef, ((V)(x_514)), ((V)(27.2)), ((V)((zf_515 + 11.8))), ((V)(34D)), ((V)(1.6)), ((V)(1.6)), CH_27, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
InvokeC(Arr(((V)(6.4)), ((V)(29.4))), "forEach", ref _ic[74], Fn((V _arrowThis543, int _argc536, V y_542, V _a539, V _a540, V _a541, V[] _rest537) => {
return InvokeC(o_505, "push", ref _ic[73], Call(slabX_16, V.Undef, ((V)(x_514)), y_542, ((V)((zf_515 + 10.8))), ((V)(52D)), ((V)(1D)), ((V)(1.2)), ((V)("#4a4d55")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_505, "push", ref _ic[76], Call(cyl_13, V.Undef, ((V)(32D)), ((V)(36.4)), ((V)((-8D))), ((V)(9D)), ((V)(0.6)), ((V)("#1d1f26")), NewObj(1).Put("n", ((V)(20D))).V), Call(arcW_17, V.Undef, ((V)(32D)), ((V)(36.6)), ((V)((-8D))), ((V)(8.4)), ((V)(8.4)), ((V)(0.8)), ((V)(0.4)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#5fc8ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(box_12, V.Undef, ((V)(32D)), ((V)(37.2)), ((V)((-8D))), ((V)(7.4)), ((V)(0.9)), ((V)(13.6)), ((V)("#23252c")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(1.6))).Put("yaw", ((V)(0.25))).V)), Call(box_12, V.Undef, ((V)(32D)), ((V)(38.1)), ((V)((-8D))), ((V)(6D)), ((V)(0.2)), ((V)(11.6)), ((V)("#3fa8ff")), Call(em_47, V.Undef, NewObj(3).Put("r", ((V)(1D))).Put("yaw", ((V)(0.25))).Put("op", ((V)(0.75))).V)));
InvokeC(o_505, "push", ref _ic[77], Call(cyl_13, V.Undef, ((V)((-30D))), ((V)(36.4)), ((V)((-6D))), ((V)(10D)), ((V)(4D)), ((V)("#f4efe6")), NewObj(3).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.65))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))))).V));
Call(rep_48, V.Undef, ((V)(8D)), Fn((V _arrowThis551, int _argc544, V i_550, V _a547, V _a548, V _a549, V[] _rest545) => {
return InvokeC(Call(kern_36, V.Undef, ((V)(((-30D) + (FdLibm.Cos((ToNum(i_550) * 0.8)) * 5D)))), ((V)((39.4 + ((ToNum(i_550) % 3D) * 0.8)))), ((V)(((-6D) + (FdLibm.Sin((ToNum(i_550) * 0.8)) * 4D)))), ((V)(1.7)), i_550), "forEach", ref _ic[79], Fn((V _arrowThis559, int _argc552, V s_558, V _a555, V _a556, V _a557, V[] _rest553) => {
return InvokeC(o_505, "push", ref _ic[78], s_558);
}, 1, "", true));
}, 1, "", true));
return o_505;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis567, int _argc560, V c_566, V _a563, V _a564, V _a565, V[] _rest561) => {
V q_568 = default;
q_568 = InvokeC(c_566, "p", ref _ic[80], ((V)(32D)), ((V)(36.8)), ((V)((-8D))));
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_568, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_568, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((11D * ToNum(GetC(c_566, "k", ref _ic[81]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((11D * ToNum(GetC(c_566, "k", ref _ic[82]))) * ToNum(GetC(X_9, "SA", ref _ic[83]))))))).S("\" fill=\"none\" stroke=\"#7fd8ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(GetC(c_566, "k", ref _ic[84]))))))).S("\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0;0.9;0")), ((V)(2D)))).V(Call(an_39, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((8D * ToNum(GetC(c_566, "k", ref _ic[85]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((13D * ToNum(GetC(c_566, "k", ref _ic[86]))))))).End())), ((V)(2D)))).V(Call(an_39, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((8D * ToNum(GetC(c_566, "k", ref _ic[87]))) * ToNum(GetC(X_9, "SA", ref _ic[88]))))))).S(";").V(Call(f1_23, V.Undef, ((V)(((13D * ToNum(GetC(c_566, "k", ref _ic[89]))) * ToNum(GetC(X_9, "SA", ref _ic[90]))))))).End())), ((V)(2D)))).S("</ellipse>").V(Call(puffs_54, V.Undef, c_566, ((V)((-29D))), ((V)(30D)), ((V)(((D2_487 / 2D) + 12D))), ((V)(4D)), ((V)("#e8f8ff")), ((V)(3D)))).V(Call(puffs_54, V.Undef, c_566, ((V)(29D)), ((V)(30D)), ((V)(((D2_487 / 2D) + 12D))), ((V)(4D)), ((V)("#e8f8ff")), ((V)(3D)))).End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "holoT17", Fn((V _arrowThis576, int _argc569, V S_575, V _a572, V _a573, V _a574, V[] _rest570) => {
V WH_577 = default;
double R_578 = 0;
WH_577 = ((V)("#f2f4f8"));
R_578 = 32D;
return NewObj(6).Put("w", ((V)(((2D * R_578) + 8D)))).Put("d", ((V)(((2D * R_578) + 8D)))).Put("topH", ((V)(30D))).Put("topW", ((V)(44D))).Put("build", Fn((V _arrowThis585, int _argc579, V _a581, V _a582, V _a583, V _a584, V[] _rest580) => {
V o_586 = default;
o_586 = Arr();
InvokeC(o_586, "push", ref _ic[91], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(18D)), ((V)(3D)), WH_577, Call(G__46, V.Undef, NewObj(2).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.86))))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(18.4)), ((V)(18.4)), ((V)(0.9)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)));
InvokeC(o_586, "push", ref _ic[92], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(6D)), ((V)(23D)), WH_577, Call(G__46, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(23D)), ((V)(0D)), ((V)(1.4))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(12D)), ((V)(1D)), ((V)("#7ff0ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)));
InvokeC(o_586, "push", ref _ic[93], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(25D)), ((V)(0D)), ((V)(R_578)), ((V)(3.4)), WH_577, Call(G__46, V.Undef, NewObj(2).Put("n", ((V)(30D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(1.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(1D))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(28.4)), ((V)(0D)), ((V)((R_578 - 1.6))), ((V)(1.2)), ((V)("#bfefff")), NewObj(3).Put("n", ((V)(30D))).Put("op", ((V)(0.5))).Put("shine", ((V)(1D))).V), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(28.6)), ((V)(0D)), ((V)((R_578 - 0.4))), ((V)((R_578 - 0.4))), ((V)(0.8)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(30D))).V)));
Call(rep_48, V.Undef, ((V)(8D)), Fn((V _arrowThis594, int _argc587, V i_593, V _a590, V _a591, V _a592, V[] _rest588) => {
double t_595 = 0;
V col_596 = default;
t_595 = (((ToNum(i_593) * PI_25) / 4D) + (PI_25 / 8D));
col_596 = GetIdx(Arr(((V)("#7ff0ff")), ((V)("#ff6fae")), ((V)("#ffd66b")), ((V)("#8fff9e"))), (ToNum(i_593) % 4D));
InvokeC(o_586, "push", ref _ic[94], Call(box_12, V.Undef, ((V)((FdLibm.Cos(t_595) * (R_578 - 7D)))), ((V)(29.7)), ((V)((FdLibm.Sin(t_595) * (R_578 - 7D)))), ((V)(5D)), ((V)(0.3)), ((V)(3D)), col_596, Call(em_47, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("yaw", ((V)((t_595 + (PI_25 / 2D))))).V)));
return default;
}, 1, "", true));
InvokeC(o_586, "push", ref _ic[95], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(29.6)), ((V)(0D)), ((V)(5D)), ((V)(0.6)), ((V)("#1a1d2a")), NewObj(1).Put("n", ((V)(16D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30.2)), ((V)(0D)), ((V)(3.6)), ((V)(0.3)), ((V)("#7ff0ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)));
return o_586;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis604, int _argc597, V c_603, V _a600, V _a601, V _a602, V[] _rest598) => {
V b_605 = default;
V t_606 = default;
V k_607 = default;
V cx_608 = default;
V cy_609 = default;
JsStrBuf f_610 = null;
double rr_611 = 0;
V hole_612 = default;
b_605 = InvokeC(c_603, "p", ref _ic[96], ((V)(0D)), ((V)(30.4)), ((V)(0D)));
t_606 = InvokeC(c_603, "p", ref _ic[97], ((V)(0D)), ((V)(62D)), ((V)(0D)));
k_607 = GetC(c_603, "k", ref _ic[98]);
cx_608 = Call(f1_23, V.Undef, GetIdx(t_606, 0D));
cy_609 = Call(f1_23, V.Undef, Add(GetIdx(t_606, 1D), ((V)((6D * ToNum(k_607))))));
f_610 = new JsStrBuf("<defs><linearGradient id=\"p17hb\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0\"/></linearGradient><pattern id=\"p17sc\" width=\"4\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"0.7\" fill=\"#ffffff\" opacity=\"0.35\"/></pattern></defs>");
f_610.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(b_605, 0D)) - (3.6 * ToNum(k_607))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(b_605, 1D))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(t_606, 0D)) - (16D * ToNum(k_607))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(t_606, 1D))).S("H").V(Call(f1_23, V.Undef, Add(GetIdx(t_606, 0D), ((V)((16D * ToNum(k_607))))))).S("L").V(Call(f1_23, V.Undef, Add(GetIdx(b_605, 0D), ((V)((3.6 * ToNum(k_607))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(b_605, 1D))).S("Z\" fill=\"url(#p17hb)\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.7;0.95;0.6")), ((V)(2.2)))).S("</path>");
rr_611 = (12D * ToNum(k_607));
hole_612 = Fn((V _arrowThis620, int _argc613, V i_619, V _a616, V _a617, V _a618, V[] _rest614) => {
double a_621 = 0;
a_621 = (((ToNum(i_619) * 2D) * PI_25) / 5D);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Cos(a_621) * rr_611) * 0.55))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Sin(a_621) * rr_611) * 0.55))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((rr_611 * 0.2))))).S("\" fill=\"#0d3a4a\" fill-opacity=\"0.55\"/>").End()));
return default;
}, 1, "", true);
f_610.S("<g transform=\"translate(").V(cx_608).S(" ").V(cy_609).S(")\" opacity=\"0.9\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.85;0.95;0.6;0.95;0.85")), ((V)(1.7)))).S("<g>").S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"6s\" repeatCount=\"indefinite\"/>").S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(rr_611)))).S("\" fill=\"#8ff6ff\" fill-opacity=\"0.45\" stroke=\"#dffcff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_607)))))).S("\"/>").V(InvokeC(Call(rep_48, V.Undef, ((V)(5D)), hole_612), "join", ref _ic[99], ((V)("")))).S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((rr_611 * 0.16))))).S("\" fill=\"#dffcff\"/></g>").S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)(rr_611)))).S("\" fill=\"url(#p17sc)\"/>").S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((rr_611 * 0.9))))).S(" ").V(Call(f1_23, V.Undef, ((V)((rr_611 * 0.7))))).S("q").V(Call(f1_23, V.Undef, ((V)((rr_611 * 0.6))))).S(" ").V(Call(f1_23, V.Undef, ((V)((rr_611 * 0.3))))).S(" ").V(Call(f1_23, V.Undef, ((V)((rr_611 * 1.1))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-rr_611) * 0.1))))).S("\" stroke=\"#8ff6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(k_607)))))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.7\"/></g>");
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis629, int _argc622, V i_628, V _a625, V _a626, V _a627, V[] _rest623) => {
V a_630 = default;
a_630 = InvokeC(c_603, "p", ref _ic[100], ((V)(((-20D) + (ToNum(i_628) * 20D)))), ((V)((44D + ((ToNum(i_628) % 2D) * 6D)))), ((V)(6D)));
f_610.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(a_630, 0D)) - (4D * ToNum(k_607))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(a_630, 1D)) - (2.4 * ToNum(k_607))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(k_607)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((4.8 * ToNum(k_607)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(k_607)))))).S("\" fill=\"#8ff6ff\" fill-opacity=\"0.18\" stroke=\"#8ff6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_607)))))).S("\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), ((V)((2D + (ToNum(i_628) * 0.4)))), ((V)(((-ToNum(i_628)) * 0.5))))).S("</rect>");
return default;
}, 1, "", true));
return NewObj(2).Put("front", ((V)(f_610.Str))).Put("bb", Arr(((V)((ToNum(GetIdx(t_606, 0D)) - (26D * ToNum(k_607))))), ((V)((ToNum(GetIdx(t_606, 1D)) - (10D * ToNum(k_607))))), Add(GetIdx(t_606, 0D), ((V)((26D * ToNum(k_607))))), Add(GetIdx(t_606, 1D), ((V)((30D * ToNum(k_607))))))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "tray17", Fn((V _arrowThis638, int _argc631, V S_637, V _a634, V _a635, V _a636, V[] _rest632) => {
V MU_639 = default;
V GT_640 = default;
MU_639 = ((V)("#e8a23a"));
GT_640 = ((V)("#d8b04a"));
return NewObj(5).Put("w", ((V)(50D))).Put("d", ((V)(40D))).Put("topH", ((V)(33.6))).Put("topW", ((V)(26D))).Put("build", Fn((V _arrowThis647, int _argc641, V _a643, V _a644, V _a645, V _a646, V[] _rest642) => {
V o_648 = default;
o_648 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[104], Fn((V _arrowThis656, int _argc649, V sx_655, V _a652, V _a653, V _a654, V[] _rest650) => {
double x_657 = 0;
x_657 = (ToNum(sx_655) * 17D);
InvokeC(o_648, "push", ref _ic[101], Call(rod_32, V.Undef, Arr(((V)(x_657)), ((V)(0D)), ((V)((-13D)))), Arr(((V)(x_657)), ((V)(29.4)), ((V)(11D))), ((V)(0.9)), GT_640, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(rod_32, V.Undef, Arr(((V)(x_657)), ((V)(0D)), ((V)(13D))), Arr(((V)(x_657)), ((V)(29.4)), ((V)((-11D)))), ((V)(0.9)), GT_640, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
InvokeC(Arr(((V)((-13D))), ((V)(13D))), "forEach", ref _ic[103], Fn((V _arrowThis665, int _argc658, V z_664, V _a661, V _a662, V _a663, V[] _rest659) => {
return InvokeC(o_648, "push", ref _ic[102], Call(ball_14, V.Undef, ((V)(x_657)), ((V)((-0.4))), z_664, ((V)(1.4)), ((V)("#3a3530")), NewObj(4).Put("k", ((V)(3D))).Put("n", ((V)(6D))).Put("sy", ((V)(0.6))).Put("shine", ((V)(0D))).V));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_648, "push", ref _ic[105], Call(rod_32, V.Undef, Arr(((V)((-17D))), ((V)(3.4)), ((V)((-12D)))), Arr(((V)(17D)), ((V)(3.4)), ((V)((-12D)))), ((V)(0.8)), GT_640, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)));
InvokeC(o_648, "push", ref _ic[106], Call(box_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(44D)), ((V)(1.6)), ((V)(32D)), MU_639, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[109], Fn((V _arrowThis673, int _argc666, V s_672, V _a669, V _a670, V _a671, V[] _rest667) => {
InvokeC(o_648, "push", ref _ic[107], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(31.6)), ((V)((ToNum(s_672) * 15.4))), ((V)(44D)), ((V)(1.6)), ((V)(1.2)), Call(shade_21, V.Undef, MU_639, ((V)(0.82))), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
InvokeC(o_648, "push", ref _ic[108], Call(box_12, V.Undef, ((V)((ToNum(s_672) * 21.4))), ((V)(31.6)), ((V)(0D)), ((V)(1.2)), ((V)(1.6)), ((V)(30D)), Call(shade_21, V.Undef, MU_639, ((V)(0.82))), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-9D)))), Arr(((V)(14D)), ((V)(8D))), Arr(((V)((-15D))), ((V)(9D))), Arr(((V)(15D)), ((V)((-9D))))), "forEach", ref _ic[111], Fn((V _arrowThis685, int _argc674, V _a676, V _a677, V _a678, V _a679, V[] _rest675) => {
V x_682 = default;
V z_684 = default;
{ V _t680 = ListOf(_a676);
{ V _t681 = GetIdx(_t680, 0D);
x_682 = _t681; }
{ V _t683 = GetIdx(_t680, 1D);
z_684 = _t683; }
}
InvokeC(o_648, "push", ref _ic[110], Call(cyl_13, V.Undef, x_682, ((V)(31.62)), z_684, ((V)(3.4)), ((V)(0.1)), ((V)("#fff3dc")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V), Call(cyl_13, V.Undef, x_682, ((V)(31.7)), z_684, ((V)(1.3)), ((V)(0.1)), ((V)("#e86f2a")), NewObj(2).Put("n", ((V)(10D))).Put("noOut", ((V)(1D))).V));
return default;
}, 1, "", true));
InvokeC(o_648, "push", ref _ic[112], Call(box_12, V.Undef, ((V)(1D)), ((V)(31.6)), ((V)(0D)), ((V)(26D)), ((V)(2.2)), ((V)(19D)), ((V)("#c9ced3")), Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(1.6))).V)), Call(slabX_16, V.Undef, ((V)(1D)), ((V)(31.9)), ((V)((-1D))), ((V)(24D)), ((V)(1.8)), ((V)(0.5)), ((V)("#aeb4ba")), Call(M__42, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)((-4D))), ((V)(31.9)), ((V)(4.6)), ((V)(0.5)), ((V)(1.8)), ((V)(8D)), ((V)("#aeb4ba")), Call(M__42, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
InvokeC(o_648, "push", ref _ic[113], Call(ball_14, V.Undef, ((V)(5D)), ((V)(33.2)), ((V)((-5D))), ((V)(4.4)), ((V)("#fffaf0")), NewObj(5).Put("sy", ((V)(0.5))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).Put("shine", ((V)(0D))).Put("mat", ((V)("fab"))).V), Call(ball_14, V.Undef, ((V)(4D)), ((V)(35D)), ((V)((-5.6))), ((V)(1D)), ((V)("#ffd34a")), NewObj(3).Put("k", ((V)(2D))).Put("n", ((V)(6D))).Put("sy", ((V)(0.5))).V));
Call(rep_48, V.Undef, ((V)(7D)), Fn((V _arrowThis693, int _argc686, V i_692, V _a689, V _a690, V _a691, V[] _rest687) => {
return InvokeC(o_648, "push", ref _ic[114], Call(ball_14, V.Undef, ((V)(((-9D) + ((ToNum(i_692) % 4D) * 2.2)))), ((V)((33.4 + (GtN(i_692, 3D) ? 0.4 : 0D)))), ((V)((3D + (System.Math.Floor((ToNum(i_692) / 4D)) * 2.6)))), ((V)(1.05)), ((V)("#6fbf4a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(7D)), ((V)(4D))), Arr(((V)(10.4)), ((V)(5D))), Arr(((V)(8.5)), ((V)(7.4)))), "forEach", ref _ic[116], Fn((V _arrowThis705, int _argc694, V _a696, V _a697, V _a698, V _a699, V[] _rest695) => {
V x_702 = default;
V z_704 = default;
{ V _t700 = ListOf(_a696);
{ V _t701 = GetIdx(_t700, 0D);
x_702 = _t701; }
{ V _t703 = GetIdx(_t700, 1D);
z_704 = _t703; }
}
return InvokeC(o_648, "push", ref _ic[115], Call(ball_14, V.Undef, x_702, ((V)(33.4)), z_704, ((V)(2D)), ((V)("#c8823a")), NewObj(4).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V));
}, 1, "", true));
InvokeC(o_648, "push", ref _ic[117], Call(rod_32, V.Undef, Arr(((V)((-11D))), ((V)(32.6)), ((V)((-4D)))), Arr(((V)((-11D))), ((V)(32.6)), ((V)(9D))), ((V)(0.45)), ((V)("#e9ecef")), Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)), Call(box_12, V.Undef, ((V)((-11D))), ((V)(32.4)), ((V)((-6D))), ((V)(2.2)), ((V)(0.4)), ((V)(3.4)), ((V)("#e9ecef")), Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
return o_648;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "ctable17", Fn((V _arrowThis713, int _argc706, V S_712, V _a709, V _a710, V _a711, V[] _rest707) => {
V BR_714 = default;
V WAL_715 = default;
BR_714 = ((V)("#d4a548"));
WAL_715 = ((V)("#7a4a2a"));
return NewObj(5).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("topH", ((V)(38.6))).Put("topW", ((V)(22D))).Put("build", Fn((V _arrowThis722, int _argc716, V _a718, V _a719, V _a720, V _a721, V[] _rest717) => {
V o_723 = default;
o_723 = Arr();
InvokeC(o_723, "push", ref _ic[118], Call(box_12, V.Undef, ((V)((-2D))), ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(2D)), ((V)(26D)), BR_714, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(8D))).V)), Call(box_12, V.Undef, ((V)((-15D))), ((V)(2D)), ((V)(0D)), ((V)(3D)), ((V)(34D)), ((V)(16D)), BR_714, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)), Call(box_12, V.Undef, ((V)((-9D))), ((V)(34D)), ((V)(0D)), ((V)(13D)), ((V)(2D)), ((V)(16D)), BR_714, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)));
InvokeC(o_723, "push", ref _ic[119], Call(cyl_13, V.Undef, ((V)(1D)), ((V)(36D)), ((V)(0D)), ((V)(17D)), ((V)(2.6)), WAL_715, Call(W__41, V.Undef, NewObj(1).Put("n", ((V)(26D))).V)), Call(arcW_17, V.Undef, ((V)(1D)), ((V)(36D)), ((V)(0D)), ((V)(17.4)), ((V)(17.4)), ((V)(0.7)), ((V)(2.6)), ((V)(0D)), ((V)((2D * PI_25))), BR_714, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(26D))).V)));
InvokeC(o_723, "push", ref _ic[120], Call(cyl_13, V.Undef, ((V)(6D)), ((V)(38.6)), ((V)(4D)), ((V)(5.2)), ((V)(0.7)), ((V)("#b98a58")), NewObj(2).Put("n", ((V)(16D))).Put("mat", ((V)("fab"))).V), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(39.3)), ((V)(4D)), ((V)(3.6)), ((V)(12D)), ((V)("#e8f6ff")), NewObj(4).Put("n", ((V)(14D))).Put("op", ((V)(0.5))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.86))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(39.7)), ((V)(4D)), ((V)(3.1)), ((V)(9D)), ((V)("#6a2a12")), NewObj(2).Put("n", ((V)(14D))).Put("op", ((V)(0.85))).V));
InvokeC(o_723, "push", ref _ic[121], Call(box_12, V.Undef, ((V)(5D)), ((V)(46.6)), ((V)(3D)), ((V)(2.2)), ((V)(2.2)), ((V)(2.2)), ((V)("#ffffff")), NewObj(3).Put("r", ((V)(0.4))).Put("op", ((V)(0.8))).Put("yaw", ((V)(0.4))).V), Call(box_12, V.Undef, ((V)(7D)), ((V)(47.4)), ((V)(5D)), ((V)(2D)), ((V)(2D)), ((V)(2D)), ((V)("#ffffff")), NewObj(3).Put("r", ((V)(0.4))).Put("op", ((V)(0.8))).Put("yaw", ((V)(1D))).V), Call(rod_32, V.Undef, Arr(((V)(6.6)), ((V)(49D)), ((V)(4D))), Arr(((V)(8.4)), ((V)(56D)), ((V)(2.6))), ((V)(0.5)), ((V)("#ff5a7a")), Call(PL_45, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)));
InvokeC(o_723, "push", ref _ic[122], Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(38.6)), ((V)((-5D))), ((V)(6D)), ((V)(4D)), ((V)("#ffffff")), NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))))).V));
Call(rep_48, V.Undef, ((V)(6D)), Fn((V _arrowThis731, int _argc724, V i_730, V _a727, V _a728, V _a729, V[] _rest725) => {
return InvokeC(Call(kern_36, V.Undef, ((V)(((-6D) + (FdLibm.Cos(ToNum(i_730)) * 3D)))), ((V)((41.6 + (ToNum(i_730) % 2D)))), ((V)(((-5D) + (FdLibm.Sin(ToNum(i_730)) * 2.6)))), ((V)(1.5)), i_730), "forEach", ref _ic[124], Fn((V _arrowThis739, int _argc732, V s_738, V _a735, V _a736, V _a737, V[] _rest733) => {
return InvokeC(o_723, "push", ref _ic[123], s_738);
}, 1, "", true));
}, 1, "", true));
return o_723;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "marbleT17", Fn((V _arrowThis747, int _argc740, V S_746, V _a743, V _a744, V _a745, V[] _rest741) => {
V MB_748 = default;
MB_748 = ((V)("#f3efe8"));
return NewObj(6).Put("w", ((V)(44D))).Put("d", ((V)(44D))).Put("topH", ((V)(34D))).Put("topW", ((V)(26D))).Put("build", Fn((V _arrowThis755, int _argc749, V _a751, V _a752, V _a753, V _a754, V[] _rest750) => {
V o_756 = default;
o_756 = Arr();
InvokeC(o_756, "push", ref _ic[125], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(2.6)), GOLD_26, Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.6)), ((V)(0D)), ((V)(0.82))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(5D)), ((V)(26D)), GOLD_26, Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(26D)), ((V)(0D)), ((V)(1.5))))).V)));
Call(rep_48, V.Undef, ((V)(8D)), Fn((V _arrowThis764, int _argc757, V i_763, V _a760, V _a761, V _a762, V[] _rest758) => {
double t_765 = 0;
t_765 = ((ToNum(i_763) * PI_25) / 4D);
InvokeC(o_756, "push", ref _ic[126], Call(rod_32, V.Undef, Arr(((V)((FdLibm.Cos(t_765) * 4.7))), ((V)(6.6)), ((V)((FdLibm.Sin(t_765) * 4.7)))), Arr(((V)((FdLibm.Cos(t_765) * 4.7))), ((V)(24.6)), ((V)((FdLibm.Sin(t_765) * 4.7)))), ((V)(0.45)), Call(shade_21, V.Undef, GOLD_26, ((V)(0.78))), Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(4D))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
InvokeC(o_756, "push", ref _ic[127], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(28.6)), ((V)(0D)), ((V)(10D)), ((V)(2.4)), GOLD_26, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(19D)), ((V)(3D)), MB_748, NewObj(2).Put("n", ((V)(28D))).Put("mat", ((V)("cer"))).V), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(19.4)), ((V)(19.4)), ((V)(0.8)), ((V)(3D)), ((V)(0D)), ((V)((2D * PI_25))), GOLD_26, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(28D))).V)));
InvokeC(o_756, "push", ref _ic[128], Call(cyl_13, V.Undef, ((V)(4D)), ((V)(34D)), ((V)(2D)), ((V)(6D)), ((V)(0.8)), ((V)("#7fd8ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)), Call(cyl_13, V.Undef, ((V)(4D)), ((V)(34.8)), ((V)(2D)), ((V)(3.8)), ((V)(12D)), ((V)("#e8f6ff")), NewObj(4).Put("n", ((V)(14D))).Put("op", ((V)(0.55))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_13, V.Undef, ((V)(4D)), ((V)(35.2)), ((V)(2D)), ((V)(3.2)), ((V)(8.6)), ((V)("#7a3216")), NewObj(2).Put("n", ((V)(14D))).Put("op", ((V)(0.85))).V));
InvokeC(o_756, "push", ref _ic[129], Call(box_12, V.Undef, ((V)(3D)), ((V)(42.4)), ((V)(1.4)), ((V)(2.4)), ((V)(2.4)), ((V)(2.4)), ((V)("#f4fbff")), NewObj(3).Put("r", ((V)(0.5))).Put("op", ((V)(0.85))).Put("yaw", ((V)(0.5))).V), Call(box_12, V.Undef, ((V)(5.4)), ((V)(43D)), ((V)(3D)), ((V)(2D)), ((V)(2D)), ((V)(2D)), ((V)("#f4fbff")), NewObj(3).Put("r", ((V)(0.5))).Put("op", ((V)(0.85))).Put("yaw", ((V)(1.1))).V), Call(disc_18, V.Undef, ((V)(4.6)), ((V)(46.4)), ((V)(5.6)), ((V)(2.6)), ((V)(0.6)), ((V)("#f2d23a")), NewObj(1).Put("n", ((V)(12D))).V));
return o_756;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis773, int _argc766, V c_772, V _a769, V _a770, V _a771, V[] _rest767) => {
V q_774 = default;
V V_775 = default;
V veins_776 = default;
q_774 = InvokeC(c_772, "p", ref _ic[130], ((V)(4D)), ((V)(34.6)), ((V)(2D)));
V_775 = ((V)("<path d=\"M-3 0Q0 -1 3 0\" stroke=\"#b8b2a8\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/>"));
veins_776 = InvokeC(InvokeC(Arr(Arr(((V)((-10D))), ((V)((-6D))), ((V)(0.3))), Arr(((V)((-4D))), ((V)(8D)), ((V)((-0.4)))), Arr(((V)(9D)), ((V)((-9D))), ((V)(0.8)))), "map", ref _ic[133], Fn((V _arrowThis790, int _argc777, V _a779, V _a780, V _a781, V _a782, V[] _rest778) => {
V o_791 = default;
V x_785 = default;
V z_787 = default;
V a_789 = default;
{ V _t783 = ListOf(_a779);
{ V _t784 = GetIdx(_t783, 0D);
x_785 = _t784; }
{ V _t786 = GetIdx(_t783, 1D);
z_787 = _t786; }
{ V _t788 = GetIdx(_t783, 2D);
a_789 = _t788; }
}
o_791 = InvokeC(c_772, "p", ref _ic[131], x_785, ((V)(34.05)), z_787);
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_35, V.Undef, GetC(c_772, "p", ref _ic[132]), Arr(x_785, ((V)(34.05)), z_787), Arr(((V)((FdLibm.Cos(ToNum(a_789)) * 2D))), ((V)(0D)), ((V)((FdLibm.Sin(ToNum(a_789)) * 2D)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))).S("\" opacity=\"0.6\">").V(V_775).S("</g>").End()));
return default;
}, 1, "", true)), "join", ref _ic[134], ((V)("")));
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().V(veins_776).S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetIdx(q_774, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetIdx(q_774, 1D))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(GetC(c_772, "k", ref _ic[135]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((8D * ToNum(GetC(c_772, "k", ref _ic[136]))) * ToNum(GetC(X_9, "SA", ref _ic[137]))))))).S("\" fill=\"#7fd8ff\" opacity=\"0.3\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.15;0.45;0.15")), ((V)(2.4)))).S("</ellipse>").V(Call(puffs_54, V.Undef, c_772, ((V)(4D)), ((V)(36D)), ((V)(6.4)), ((V)(5D)), ((V)("#ffffff")), ((V)(3D)))).V(Call(spark_53, V.Undef, c_772, ((V)(1D)), ((V)(44D)), ((V)(6D)), ((V)(0.4)), ((V)((-0.3))))).V(Call(spark_53, V.Undef, c_772, ((V)(8D)), ((V)(40D)), ((V)(6D)), ((V)(0.35)), ((V)((-1.1))))).End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "bot17", Fn((V _arrowThis799, int _argc792, V S_798, V _a795, V _a796, V _a797, V[] _rest793) => {
V WH_800 = default;
V CY_801 = default;
WH_800 = ((V)("#f2f4f8"));
CY_801 = ((V)("#5fe0ff"));
return NewObj(5).Put("w", ((V)(44D))).Put("d", ((V)(48D))).Put("roam", ((V)(1D))).Put("build", Fn((V _arrowThis808, int _argc802, V _a804, V _a805, V _a806, V _a807, V[] _rest803) => {
V o_809 = default;
o_809 = Arr();
InvokeC(o_809, "push", ref _ic[138], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(1.6)), ((V)(0D)), ((V)(15D)), ((V)(5D)), ((V)("#3a3d44")), Call(PL_45, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.92))))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(15.4)), ((V)(15.4)), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_25))), CY_801, Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis817, int _argc810, V i_816, V _a813, V _a814, V _a815, V[] _rest811) => {
double t_818 = 0;
t_818 = ((((ToNum(i_816) * 2D) * PI_25) / 3D) + (PI_25 / 2D));
InvokeC(o_809, "push", ref _ic[139], Call(ball_14, V.Undef, ((V)((FdLibm.Cos(t_818) * 10D))), ((V)(0D)), ((V)((FdLibm.Sin(t_818) * 10D))), ((V)(2.2)), ((V)("#1d1e22")), NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(0D))).V));
return default;
}, 1, "", true));
Invoke(o_809, "push", Call(ball_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(15D)), WH_800, Call(G__46, V.Undef, NewObj(3).Put("sy", ((V)(1.22))).Put("k", ((V)(8D))).Put("n", ((V)(20D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(14D)), ((V)(10D)), ((V)(8D)), ((V)(1.4)), ((V)("#1a1d2a")), NewObj(1).Put("r", ((V)(2.4))).V), Call(box_12, V.Undef, ((V)((-2.4))), ((V)(22D)), ((V)(14.8)), ((V)(1.8)), ((V)(1.8)), ((V)(0.4)), ((V)("#ff6fae")), Call(em_47, V.Undef, NewObj(1).Put("r", ((V)(0.9))).V)), Call(box_12, V.Undef, ((V)(1.2)), ((V)(22D)), ((V)(14.8)), ((V)(1.8)), ((V)(1.8)), ((V)(0.4)), CY_801, Call(em_47, V.Undef, NewObj(1).Put("r", ((V)(0.9))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(19D)), ((V)(14.8)), ((V)(7D)), ((V)(1.2)), ((V)(0.4)), ((V)("#8fff9e")), Call(em_47, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
InvokeC(o_809, "push", ref _ic[140], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(41D)), ((V)(0D)), ((V)(7D)), ((V)(3D)), ((V)("#c9ced3")), Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)(13D)), WH_800, Call(G__46, V.Undef, NewObj(3).Put("sy", ((V)(0.86))).Put("k", ((V)(7D))).Put("n", ((V)(20D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(47D)), ((V)(9.6)), ((V)(17D)), ((V)(10D)), ((V)(2D)), ((V)("#1a1d2a")), NewObj(1).Put("r", ((V)(4.6))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[142], Fn((V _arrowThis826, int _argc819, V sg_825, V _a822, V _a823, V _a824, V[] _rest820) => {
return InvokeC(o_809, "push", ref _ic[141], Call(ball_14, V.Undef, ((V)((ToNum(sg_825) * 12.6))), ((V)(52D)), ((V)(0D)), ((V)(2.6)), ((V)("#c9ced3")), Call(M__42, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("sx", ((V)(0.6))).V)));
}, 1, "", true));
InvokeC(o_809, "push", ref _ic[143], Call(rod_32, V.Undef, Arr(((V)(0D)), ((V)(64.6)), ((V)(0D))), Arr(((V)(0D)), ((V)(71D)), ((V)((-1D)))), ((V)(0.6)), ((V)("#9aa0a6")), Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(70D)), ((V)((-1D))), ((V)(1.8)), ((V)("#ff5a7a")), Call(em_47, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[146], Fn((V _arrowThis834, int _argc827, V sg_833, V _a830, V _a831, V _a832, V[] _rest828) => {
return InvokeC(Call(pipe_33, V.Undef, Arr(Arr(((V)((ToNum(sg_833) * 13.6))), ((V)(30D)), ((V)(3D))), Arr(((V)((ToNum(sg_833) * 17D))), ((V)(26D)), ((V)(10D))), Arr(((V)((ToNum(sg_833) * 11D))), ((V)(32D)), ((V)(18D)))), ((V)(1.4)), ((V)("#c9ced3")), Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), "forEach", ref _ic[145], Fn((V _arrowThis842, int _argc835, V s_841, V _a838, V _a839, V _a840, V[] _rest836) => {
return InvokeC(o_809, "push", ref _ic[144], s_841);
}, 1, "", true));
}, 1, "", true));
InvokeC(o_809, "push", ref _ic[147], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(33.4)), ((V)(18D)), ((V)(13D)), ((V)(1.4)), CH_27, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(34.8)), ((V)(18D)), ((V)(13D)), ((V)(13D)), ((V)(0.8)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_25))), CH_27, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)));
InvokeC(Call(cup_37, V.Undef, ((V)((-5D))), ((V)(34.8)), ((V)(18D)), ((V)(3.4)), ((V)(10D)), ((V)("#d9363b"))), "forEach", ref _ic[149], Fn((V _arrowThis850, int _argc843, V s_849, V _a846, V _a847, V _a848, V[] _rest844) => {
return InvokeC(o_809, "push", ref _ic[148], s_849);
}, 1, "", true));
InvokeC(o_809, "push", ref _ic[150], Call(cyl_13, V.Undef, ((V)(5D)), ((V)(34.8)), ((V)(19D)), ((V)(4D)), ((V)(7D)), ((V)("#ffffff")), Call(PL_45, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))).V)));
Call(rep_48, V.Undef, ((V)(6D)), Fn((V _arrowThis858, int _argc851, V i_857, V _a854, V _a855, V _a856, V[] _rest852) => {
return InvokeC(Call(kern_36, V.Undef, ((V)((5D + (((ToNum(i_857) % 3D) - 1D) * 2.4)))), ((V)((41.6 + (GtN(i_857, 2D) ? 1.4 : 0D)))), ((V)((19D + (GtN(i_857, 2D) ? 1.6 : (-1D))))), ((V)(1.4)), i_857), "forEach", ref _ic[152], Fn((V _arrowThis866, int _argc859, V s_865, V _a862, V _a863, V _a864, V[] _rest860) => {
return InvokeC(o_809, "push", ref _ic[151], s_865);
}, 1, "", true));
}, 1, "", true));
return o_809;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis874, int _argc867, V c_873, V _a870, V _a871, V _a872, V[] _rest868) => {
V M_875 = default;
V eye_876 = default;
V a_877 = default;
M_875 = Call(frame_35, V.Undef, GetC(c_873, "p", ref _ic[153]), Arr(((V)(0D)), ((V)(52D)), ((V)(10.7))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
eye_876 = Fn((V _arrowThis885, int _argc878, V x_884, V _a881, V _a882, V _a883, V[] _rest879) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N((ToNum(x_884) - 1.8)).S("\" y=\"-2.4\" width=\"3.6\" height=\"4.4\" rx=\"1.8\" fill=\"#7ff0ff\"><animate attributeName=\"height\" values=\"4.4;4.4;0.6;4.4;4.4\" keyTimes=\"0;0.9;0.94;0.98;1\" dur=\"3.4s\" repeatCount=\"indefinite\"/><animate attributeName=\"y\" values=\"-2.4;-2.4;-0.3;-2.4;-2.4\" keyTimes=\"0;0.9;0.94;0.98;1\" dur=\"3.4s\" repeatCount=\"indefinite\"/></rect>").End()));
}, 1, "", true);
a_877 = InvokeC(c_873, "p", ref _ic[154], ((V)(0D)), ((V)(72.6)), ((V)((-1D))));
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_875).S("\">").V(Call(eye_876, V.Undef, ((V)((-4D))))).V(Call(eye_876, V.Undef, ((V)(4D)))).S("<path d=\"M-2.4 3Q0 4.8 2.4 3\" stroke=\"#7ff0ff\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"-6.6\" cy=\"2.6\" r=\"1.1\" fill=\"#ff8fb4\" opacity=\"0.6\"/><circle cx=\"6.6\" cy=\"2.6\" r=\"1.1\" fill=\"#ff8fb4\" opacity=\"0.6\"/></g>").S("<circle cx=\"").V(Call(f1_23, V.Undef, GetIdx(a_877, 0D))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetIdx(a_877, 1D), ((V)((1.6 * ToNum(GetC(c_873, "k", ref _ic[155])))))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((3.6 * ToNum(GetC(c_873, "k", ref _ic[156]))))))).S("\" fill=\"#ff5a7a\" opacity=\"0\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0;0.6;0")), ((V)(1.4)))).S("</circle>").End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "brick17", Fn((V _arrowThis893, int _argc886, V S_892, V _a889, V _a890, V _a891, V[] _rest887) => {
V CB_894 = default;
V PN_895 = default;
double W_896 = 0;
double Dd_897 = 0;
double BH_898 = 0;
double TH_899 = 0;
CB_894 = ((V)("#a9a7a1"));
PN_895 = ((V)("#dcb37a"));
W_896 = 104D;
Dd_897 = 24D;
BH_898 = 11D;
TH_899 = 2.4;
return NewObj(5).Put("w", ((V)((W_896 + 6D)))).Put("d", ((V)((Dd_897 + 6D)))).Put("topH", ((V)((3D * (BH_898 + TH_899))))).Put("topW", ((V)(50D))).Put("build", Fn((V _arrowThis906, int _argc900, V _a902, V _a903, V _a904, V _a905, V[] _rest901) => {
V o_907 = default;
V R_908 = default;
V tape_909 = default;
o_907 = Arr();
R_908 = Call(R0_51, V.Undef, ((V)("vhs")));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis917, int _argc910, V l_916, V _a913, V _a914, V _a915, V[] _rest911) => {
double y_918 = 0;
y_918 = (ToNum(l_916) * (BH_898 + TH_899));
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _ic[160], Fn((V _arrowThis926, int _argc919, V x_925, V _a922, V _a923, V _a924, V[] _rest920) => {
InvokeC(o_907, "push", ref _ic[157], Call(box_12, V.Undef, x_925, ((V)(y_918)), ((V)(0D)), ((V)(18D)), ((V)(BH_898)), ((V)((Dd_897 - 2D))), Call(shade_21, V.Undef, CB_894, ((V)((1D - (ToNum(l_916) * 0.03))))), NewObj(2).Put("r", ((V)(0.8))).Put("mat", ((V)("paint"))).V));
InvokeC(Arr(((V)((-4.2))), ((V)(4.2))), "forEach", ref _ic[159], Fn((V _arrowThis934, int _argc927, V dx_933, V _a930, V _a931, V _a932, V[] _rest928) => {
return InvokeC(o_907, "push", ref _ic[158], Call(box_12, V.Undef, Add(x_925, dx_933), ((V)((y_918 + 2.2))), ((V)((((Dd_897 - 2D) / 2D) + 0.05))), ((V)(6D)), ((V)((BH_898 - 4.4))), ((V)(0.3)), ((V)("#5a5853")), NewObj(2).Put("r", ((V)(0.8))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_907, "push", ref _ic[161], Call(box_12, V.Undef, ((V)(0D)), ((V)((y_918 + BH_898))), ((V)(0D)), ((V)(W_896)), ((V)(TH_899)), ((V)(Dd_897)), PN_895, Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
return default;
}, 1, "", true));
tape_909 = FnTup((V _arrowThis946, int _argc935, V x_941, V y_942, V z_943, V yaw_944, V[] _rest936) => {
V col_945 = default;
col_945 = (_argc935 > 4 ? _rest936[0] : V.Undef);
return new Tup(Call(box_12, V.Undef, x_941, y_942, z_943, ((V)(3.4)), ((V)(11.4)), ((V)(17D)), ((V)("#1d1d21")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", yaw_944).V)), Call(box_12, V.Undef, x_941, Add(y_942, ((V)(1.2))), Add(z_943, ((V)(8.55))), ((V)(3D)), ((V)(9D)), ((V)(0.2)), col_945, NewObj(3).Put("r", ((V)(0.2))).Put("yaw", yaw_944).Put("noOut", ((V)(1D))).V));
}, 5, "", true);
Call(rep_48, V.Undef, ((V)(7D)), Fn((V _arrowThis954, int _argc947, V i_953, V _a950, V _a951, V _a952, V[] _rest948) => {
return InvokeC(Call(tape_909, V.Undef, ((V)(((-30D) + (ToNum(i_953) * 4.2)))), ((V)((BH_898 + TH_899))), ((V)(0D)), ((V)(0D)), GetK(CASE_52, i_953)), "forEach", ref _ic[163], Fn((V _arrowThis962, int _argc955, V s_961, V _a958, V _a959, V _a960, V[] _rest956) => {
return InvokeC(o_907, "push", ref _ic[162], s_961);
}, 1, "", true));
}, 1, "", true));
InvokeC(Call(tiltAll_30, V.Undef, Call(tape_909, V.Undef, ((V)(1.6)), ((V)((BH_898 + TH_899))), ((V)(0D)), ((V)(0D)), ((V)("#ffffff"))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)((-0.4))), Arr(((V)(3.4)), ((V)((BH_898 + TH_899))), ((V)(0D)))), "forEach", ref _ic[165], Fn((V _arrowThis970, int _argc963, V s_969, V _a966, V _a967, V _a968, V[] _rest964) => {
return InvokeC(o_907, "push", ref _ic[164], s_969);
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(4D)), Fn((V _arrowThis978, int _argc971, V i_977, V _a974, V _a975, V _a976, V[] _rest972) => {
return InvokeC(o_907, "push", ref _ic[166], Call(box_12, V.Undef, ((V)(((-18D) + ((ToNum(i_977) % 2D) * 1.4)))), ((V)(((2D * (BH_898 + TH_899)) + (ToNum(i_977) * 3.4)))), ((V)(0D)), ((V)(19D)), ((V)(3.4)), ((V)(11D)), ((V)((NumTruthy((ToNum(i_977) % 2D)) ? "#26262a" : "#1d1d21"))), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", ((V)(((ToNum(Call(R_908, V.Undef)) - 0.5) * 0.3)))).V)), Call(box_12, V.Undef, ((V)(((-18D) + ((ToNum(i_977) % 2D) * 1.4)))), ((V)((((2D * (BH_898 + TH_899)) + (ToNum(i_977) * 3.4)) + 0.6))), ((V)(5.55)), ((V)(15D)), ((V)(2.2)), ((V)(0.2)), GetK(CASE_52, Add(i_977, ((V)(3D)))), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
InvokeC(o_907, "push", ref _ic[167], Call(cyl_13, V.Undef, ((V)(16D)), ((V)((2D * (BH_898 + TH_899)))), ((V)(2D)), ((V)(4.4)), ((V)(8D)), ((V)("#c9ced3")), Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_13, V.Undef, ((V)(16D)), ((V)(((2D * (BH_898 + TH_899)) + 3D))), ((V)(2D)), ((V)(4.5)), ((V)(2.6)), ((V)("#d9363b")), NewObj(2).Put("n", ((V)(14D))).Put("noOut", ((V)(1D))).V));
Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis986, int _argc979, V i_985, V _a982, V _a983, V _a984, V[] _rest980) => {
double t_987 = 0;
t_987 = (ToNum(i_985) * 1.25);
InvokeC(o_907, "push", ref _ic[168], Call(ball_14, V.Undef, ((V)((16D + (FdLibm.Cos(t_987) * 2.2)))), ((V)((((2D * (BH_898 + TH_899)) + 8D) + ((ToNum(i_985) % 2D) * 3D)))), ((V)((2D + (FdLibm.Sin(t_987) * 2.2)))), ((V)(2.6)), ((V)((NumTruthy((ToNum(i_985) % 2D)) ? "#5fa84a" : "#79c25a"))), NewObj(3).Put("sy", ((V)(1.4))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
return default;
}, 1, "", true));
{
double y_988 = 0;
y_988 = (3D * (BH_898 + TH_899));
InvokeC(o_907, "push", ref _ic[169], Call(box_12, V.Undef, ((V)((-10D))), ((V)(y_988)), ((V)(0D)), ((V)(5D)), ((V)(14D)), ((V)(19D)), ((V)("#f7f3ea")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)((-10D))), ((V)((y_988 + 2D))), ((V)(9.55)), ((V)(4.6)), ((V)(10D)), ((V)(0.2)), ((V)("#ff9d4a")), NewObj(2).Put("r", ((V)(0.2))).Put("noOut", ((V)(1D))).V), Call(box_12, V.Undef, ((V)((-4D))), ((V)(y_988)), ((V)(0D)), ((V)(5D)), ((V)(14D)), ((V)(19D)), ((V)("#26262a")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("yaw", ((V)(0.06))).V)));
}
InvokeC(o_907, "push", ref _ic[170], Call(box_12, V.Undef, ((V)(24D)), ((V)((3D * (BH_898 + TH_899)))), ((V)(0D)), ((V)(22D)), ((V)(9D)), ((V)(10D)), ((V)("#4a4c52")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(cyl_13, V.Undef, ((V)(18D)), ((V)(((3D * (BH_898 + TH_899)) + 4.5))), ((V)(5.1)), ((V)(3.2)), ((V)(0.4)), ((V)("#2a2a2e")), NewObj(1).Put("n", ((V)(14D))).V));
InvokeC(o_907, "push", ref _ic[171], Call(disc_18, V.Undef, ((V)(18D)), ((V)(((3D * (BH_898 + TH_899)) + 4.5))), ((V)(5.1)), ((V)(3.2)), ((V)(0.5)), ((V)("#2a2a2e")), NewObj(1).Put("n", ((V)(14D))).V), Call(disc_18, V.Undef, ((V)(30D)), ((V)(((3D * (BH_898 + TH_899)) + 4.5))), ((V)(5.1)), ((V)(3.2)), ((V)(0.5)), ((V)("#2a2a2e")), NewObj(1).Put("n", ((V)(14D))).V), Call(box_12, V.Undef, ((V)(24D)), ((V)(((3D * (BH_898 + TH_899)) + 7D))), ((V)(5.2)), ((V)(5D)), ((V)(1.4)), ((V)(0.3)), ((V)("#7dff9e")), Call(em_47, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(rod_32, V.Undef, Arr(((V)(16D)), ((V)(((3D * (BH_898 + TH_899)) + 9D))), ((V)(0D))), Arr(((V)(32D)), ((V)(((3D * (BH_898 + TH_899)) + 9D))), ((V)(0D))), ((V)(0.6)), ((V)("#9aa0a6")), Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(5D))).V)));
return o_907;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "dvd17", Fn((V _arrowThis996, int _argc989, V S_995, V _a992, V _a993, V _a994, V[] _rest990) => {
V ST_997 = default;
V TY_998 = default;
double RR_999 = 0;
ST_997 = ((V)("#2c2e33"));
TY_998 = Arr(((V)(6D)), ((V)(28D)), ((V)(50D)), ((V)(72D)));
RR_999 = 13D;
return NewObj(3).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("build", Fn((V _arrowThis1006, int _argc1000, V _a1002, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
V o_1007 = default;
o_1007 = Arr();
InvokeC(o_1007, "push", ref _ic[172], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(2.4)), ST_997, Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.4)), ((V)(0D)), ((V)(0.9))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(1.4)), ((V)(92D)), CH_27, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(93D)), ((V)(0D)), ((V)(3D)), ((V)("#d9363b")), Call(G__46, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)));
InvokeC(TY_998, "forEach", ref _ic[177], Fn((V _arrowThis1016, int _argc1008, V y_1014, V l_1015, V _a1012, V _a1013, V[] _rest1009) => {
InvokeC(o_1007, "push", ref _ic[173], Call(cyl_13, V.Undef, ((V)(0D)), y_1014, ((V)(0D)), ((V)((RR_999 + 1D))), ((V)(1D)), ST_997, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), Add(y_1014, ((V)(13D))), ((V)(0D)), ((V)((RR_999 + 1D))), ((V)((RR_999 + 1D))), ((V)(0.8)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_25))), ST_997, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)));
Call(rep_48, V.Undef, ((V)(10D)), Fn((V _arrowThis1024, int _argc1017, V i_1023, V _a1020, V _a1021, V _a1022, V[] _rest1018) => {
double t_1025 = 0;
V col_1026 = default;
t_1025 = ((((ToNum(i_1023) * 2D) * PI_25) / 10D) + (ToNum(l_1015) * 0.3));
col_1026 = GetIdx(CASE_52, (ToNum(Add(i_1023, ((V)((ToNum(l_1015) * 3D))))) % ToNum(GetC(CASE_52, "length", ref _ic[174]))));
InvokeC(o_1007, "push", ref _ic[175], Call(box_12, V.Undef, ((V)((FdLibm.Cos(t_1025) * (RR_999 - 2D)))), Add(y_1014, ((V)(1D))), ((V)((FdLibm.Sin(t_1025) * (RR_999 - 2D)))), ((V)(7.4)), ((V)(11D)), ((V)(1.4)), col_1026, Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", ((V)((t_1025 + (PI_25 / 2D))))).V)), Call(box_12, V.Undef, ((V)((FdLibm.Cos(t_1025) * (RR_999 - 1.25)))), Add(y_1014, ((V)(7D))), ((V)((FdLibm.Sin(t_1025) * (RR_999 - 1.25)))), ((V)(5D)), ((V)(3D)), ((V)(0.1)), ((V)("#ffffff")), NewObj(4).Put("r", ((V)(0.3))).Put("yaw", ((V)((t_1025 + (PI_25 / 2D))))).Put("noOut", ((V)(1D))).Put("op", ((V)(0.75))).V));
return default;
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(4D)), Fn((V _arrowThis1034, int _argc1027, V i_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
double t_1035 = 0;
t_1035 = (((ToNum(i_1033) * PI_25) / 2D) + (PI_25 / 4D));
InvokeC(o_1007, "push", ref _ic[176], Call(rod_32, V.Undef, Arr(((V)((FdLibm.Cos(t_1035) * (RR_999 + 0.6)))), Add(y_1014, ((V)(1D))), ((V)((FdLibm.Sin(t_1035) * (RR_999 + 0.6))))), Arr(((V)((FdLibm.Cos(t_1035) * (RR_999 + 0.6)))), Add(y_1014, ((V)(13.4))), ((V)((FdLibm.Sin(t_1035) * (RR_999 + 0.6))))), ((V)(0.4)), ST_997, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
return o_1007;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "console17", Fn((V _arrowThis1043, int _argc1036, V S_1042, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
double W_1044 = 0;
double Dd_1045 = 0;
V WAL_1046 = default;
V WL_1047 = default;
V WD_1048 = default;
V BR_1049 = default;
W_1044 = 140D;
Dd_1045 = 40D;
WAL_1046 = ((V)("#7a4a2a"));
WL_1047 = Call(shade_21, V.Undef, WAL_1046, ((V)(1.18)));
WD_1048 = Call(shade_21, V.Undef, WAL_1046, ((V)(0.72)));
BR_1049 = ((V)("#d4a548"));
return NewObj(5).Put("w", ((V)((W_1044 + 8D)))).Put("d", ((V)((Dd_1045 + 8D)))).Put("topH", ((V)(42.4))).Put("topW", ((V)(80D))).Put("build", Fn((V _arrowThis1056, int _argc1050, V _a1052, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
V o_1057 = default;
o_1057 = Arr();
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[179], Fn((V _arrowThis1069, int _argc1058, V _a1060, V _a1061, V _a1062, V _a1063, V[] _rest1059) => {
V sx_1066 = default;
V sz_1068 = default;
{ V _t1064 = ListOf(_a1060);
{ V _t1065 = GetIdx(_t1064, 0D);
sx_1066 = _t1065; }
{ V _t1067 = GetIdx(_t1064, 1D);
sz_1068 = _t1067; }
}
return InvokeC(o_1057, "push", ref _ic[178], Call(rod_32, V.Undef, Arr(((V)((ToNum(sx_1066) * ((W_1044 / 2D) - 9D)))), ((V)(12D)), ((V)((ToNum(sz_1068) * ((Dd_1045 / 2D) - 7D))))), Arr(((V)((ToNum(sx_1066) * ((W_1044 / 2D) - 4D)))), ((V)(0D)), ((V)((ToNum(sz_1068) * ((Dd_1045 / 2D) - 3D))))), ((V)(1.8)), WD_1048, Call(W__41, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)));
}, 1, "", true));
InvokeC(o_1057, "push", ref _ic[180], Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(W_1044)), ((V)(28D)), ((V)(Dd_1045)), WAL_1046, Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)((W_1044 + 2D))), ((V)(2.4)), ((V)((Dd_1045 + 2D))), WL_1047, Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(1.6))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[184], Fn((V _arrowThis1077, int _argc1070, V sg_1076, V _a1073, V _a1074, V _a1075, V[] _rest1071) => {
double x_1078 = 0;
x_1078 = (ToNum(sg_1076) * 46D);
InvokeC(o_1057, "push", ref _ic[181], Call(box_12, V.Undef, ((V)(x_1078)), ((V)(14D)), ((V)(((Dd_1045 / 2D) + 0.4))), ((V)(44D)), ((V)(24D)), ((V)(1D)), WL_1047, Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
Call(rep_48, V.Undef, ((V)(10D)), Fn((V _arrowThis1086, int _argc1079, V i_1085, V _a1082, V _a1083, V _a1084, V[] _rest1080) => {
return InvokeC(o_1057, "push", ref _ic[182], Call(box_12, V.Undef, ((V)(((x_1078 - 19.8) + (ToNum(i_1085) * 4.4)))), ((V)(15D)), ((V)(((Dd_1045 / 2D) + 1.1))), ((V)(2.4)), ((V)(22D)), ((V)(0.8)), (NumTruthy((ToNum(i_1085) % 2D)) ? WAL_1046 : Call(shade_21, V.Undef, WAL_1046, ((V)(0.88)))), Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
}, 1, "", true));
InvokeC(o_1057, "push", ref _ic[183], Call(ball_14, V.Undef, ((V)((x_1078 - (ToNum(sg_1076) * 18D)))), ((V)(25.4)), ((V)(((Dd_1045 / 2D) + 2.2))), ((V)(1.2)), BR_1049, Call(M__42, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("sz", ((V)(0.6))).V)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(14D)), ((V)(26D))), "forEach", ref _ic[186], Fn((V _arrowThis1094, int _argc1087, V y_1093, V _a1090, V _a1091, V _a1092, V[] _rest1088) => {
InvokeC(o_1057, "push", ref _ic[185], Call(box_12, V.Undef, ((V)(0D)), y_1093, ((V)(((Dd_1045 / 2D) + 0.4))), ((V)(44D)), ((V)(11D)), ((V)(1.2)), WL_1047, Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slabX_16, V.Undef, ((V)(0D)), Add(y_1093, ((V)(7.4))), ((V)(((Dd_1045 / 2D) + 1.4))), ((V)(12D)), ((V)(1.4)), ((V)(1D)), BR_1049, Call(M__42, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
return default;
}, 1, "", true));
InvokeC(o_1057, "push", ref _ic[187], Call(cyl_13, V.Undef, ((V)((-50D))), ((V)(42.4)), ((V)((-4D))), ((V)(5D)), ((V)(9D)), ((V)("#e9e2d4")), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))).V));
Call(rep_48, V.Undef, ((V)(7D)), Fn((V _arrowThis1102, int _argc1095, V i_1101, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
double t_1103 = 0;
t_1103 = (ToNum(i_1101) * 0.9);
InvokeC(o_1057, "push", ref _ic[188], Call(tilt_29, V.Undef, Call(box_12, V.Undef, ((V)(((-50D) + (FdLibm.Cos(t_1103) * 2.4)))), ((V)(50D)), ((V)(((-4D) + (FdLibm.Sin(t_1103) * 2.4)))), ((V)(2.4)), ((V)(14D)), ((V)(1D)), ((V)((NumTruthy((ToNum(i_1101) % 2D)) ? "#5fa84a" : "#79c25a"))), NewObj(1).Put("r", ((V)(1D))).V), Arr(((V)(FdLibm.Sin(t_1103))), ((V)(0D)), ((V)((-FdLibm.Cos(t_1103))))), ((V)(0.45)), Arr(((V)((-50D))), ((V)(50D)), ((V)((-4D))))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _ic[190], Fn((V _arrowThis1111, int _argc1104, V i_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
return InvokeC(o_1057, "push", ref _ic[189], Call(box_12, V.Undef, ((V)((40D + (ToNum(i_1110) * 0.8)))), ((V)((42.4 + (ToNum(i_1110) * 1.8)))), ((V)((-2D))), ((V)(16D)), ((V)(1.8)), ((V)(12D)), GetK(Arr(((V)("#3f7fc8")), ((V)("#d9363b")), ((V)("#2a2d34"))), i_1110), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("yaw", ((V)(((ToNum(i_1110) * 0.15) - 0.1)))).V)));
}, 1, "", true));
InvokeC(o_1057, "push", ref _ic[191], Call(cyl_13, V.Undef, ((V)(14D)), ((V)(42.4)), ((V)((-8D))), ((V)(9D)), ((V)(1.4)), ((V)("#1a1a1d")), NewObj(1).Put("n", ((V)(20D))).V), Call(cyl_13, V.Undef, ((V)(14D)), ((V)(43.8)), ((V)((-8D))), ((V)(2D)), ((V)(0.6)), ((V)("#e86f5a")), NewObj(1).Put("n", ((V)(10D))).V), Call(box_12, V.Undef, ((V)((-6D))), ((V)(42.4)), ((V)((-6D))), ((V)(16D)), ((V)(3D)), ((V)(12D)), ((V)("#26272b")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(ball_14, V.Undef, ((V)((-2D))), ((V)(45.4)), ((V)((-1D))), ((V)(0.8)), ((V)("#5fe0ff")), Call(em_47, V.Undef, NewObj(2).Put("k", ((V)(2D))).Put("n", ((V)(6D))).V)));
return o_1057;
return default;
}, 0, "build", true)).V;
return default;
}, 1, "", true));
Set(N_24, "vault17", Fn((V _arrowThis1119, int _argc1112, V S_1118, V _a1115, V _a1116, V _a1117, V[] _rest1113) => {
double W_1120 = 0;
double Dd_1121 = 0;
double H_1122 = 0;
V FR_1123 = default;
V STL_1124 = default;
W_1120 = 92D;
Dd_1121 = 34D;
H_1122 = 150D;
FR_1123 = ((V)("#1e1d22"));
STL_1124 = Arr(((V)("#aab3bb")), ((V)("#7d858e")), ((V)("#d4a548")), ((V)("#9a3a3a")), ((V)("#3f6aa8")), ((V)("#c9ced3")), ((V)("#5a5e66")), ((V)("#b07a3a")));
return NewObj(4).Put("w", ((V)((W_1120 + 6D)))).Put("d", ((V)((Dd_1121 + 8D)))).Put("build", Fn((V _arrowThis1131, int _argc1125, V _a1127, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
V o_1132 = default;
V sh_1133 = default;
o_1132 = Arr();
InvokeC(o_1132, "push", ref _ic[192], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(W_1120)), ((V)(8D)), ((V)(Dd_1121)), FR_1123, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((H_1122 - 6D))), ((V)(0D)), ((V)((W_1120 + 2D))), ((V)(6D)), ((V)((Dd_1121 + 2D))), FR_1123, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(slab_15, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((((-Dd_1121) / 2D) + 1.5))), ((V)((W_1120 - 4D))), ((V)((H_1122 - 14D))), ((V)(2D)), ((V)("#2c2a36")), NewObj(2).Put("r", ((V)(1D))).Put("mat", ((V)("pl"))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[194], Fn((V _arrowThis1141, int _argc1134, V sg_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
return InvokeC(o_1132, "push", ref _ic[193], Call(box_12, V.Undef, ((V)((ToNum(sg_1140) * ((W_1120 / 2D) - 2D)))), ((V)(8D)), ((V)(0D)), ((V)(4D)), ((V)((H_1122 - 14D))), ((V)(Dd_1121)), FR_1123, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
}, 1, "", true));
sh_1133 = Arr(((V)(8D)), ((V)(35D)), ((V)(62D)), ((V)(89D)), ((V)(116D)));
InvokeC(sh_1133, "forEach", ref _ic[200], Fn((V _arrowThis1150, int _argc1142, V y_1148, V l_1149, V _a1146, V _a1147, V[] _rest1143) => {
if (Truthy(l_1149)) {
InvokeC(o_1132, "push", ref _ic[195], Call(box_12, V.Undef, ((V)(0D)), y_1148, ((V)(0D)), ((V)((W_1120 - 8D))), ((V)(1.2)), ((V)((Dd_1121 - 4D))), ((V)("#cfe8f2")), NewObj(3).Put("r", ((V)(0.5))).Put("op", ((V)(0.45))).Put("shine", ((V)(1D))).V));
}
InvokeC(o_1132, "push", ref _ic[196], Call(slabX_16, V.Undef, ((V)(0D)), Add(y_1148, ((V)(26D))), ((V)(((Dd_1121 / 2D) - 4D))), ((V)((W_1120 - 10D))), ((V)(0.8)), ((V)(0.8)), ((V)("#fff2c8")), Call(em_47, V.Undef)));
Call(rep_48, V.Undef, ((V)(6D)), Fn((V _arrowThis1158, int _argc1151, V i_1157, V _a1154, V _a1155, V _a1156, V[] _rest1152) => {
double x_1159 = 0;
V col_1160 = default;
double yaw_1161 = 0;
V front_1162 = default;
x_1159 = ((((-W_1120) / 2D) + 13D) + (ToNum(i_1157) * 13.2));
col_1160 = GetIdx(STL_1124, (ToNum(Add(i_1157, ((V)((ToNum(l_1149) * 3D))))) % ToNum(GetC(STL_1124, "length", ref _ic[197]))));
yaw_1161 = ((SEqN(i_1157, 2D) || SEqN(i_1157, 5D)) ? 0.35 : 0D);
front_1162 = ((yaw_1161 == 0D) ? V.True : V.False);
InvokeC(o_1132, "push", ref _ic[198], Call(box_12, V.Undef, ((V)(x_1159)), Add(y_1148, ((V)(1.2))), ((V)((Truthy(front_1162) ? (-4D) : (-2D)))), ((V)(10D)), ((V)((16D - ((ToNum(i_1157) % 2D) * 1.6)))), ((V)(1.6)), col_1160, Call(M__42, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("yaw", ((V)(yaw_1161))).V)), Call(box_12, V.Undef, ((V)(x_1159)), Add(Add(y_1148, ((V)(4D))), ((V)((ToNum(i_1157) % 2D)))), ((V)(((Truthy(front_1162) ? (-4D) : (-2D)) + 0.85))), ((V)(7D)), ((V)(6D)), ((V)(0.2)), Call(shade_21, V.Undef, col_1160, ((V)(1.35))), NewObj(3).Put("r", ((V)(0.6))).Put("yaw", ((V)(yaw_1161))).Put("noOut", ((V)(1D))).V));
if (!(Truthy(front_1162))) {
InvokeC(o_1132, "push", ref _ic[199], Call(box_12, V.Undef, ((V)(x_1159)), Add(y_1148, ((V)(1.2))), ((V)(0.6)), ((V)(7D)), ((V)(2D)), ((V)(4D)), ((V)("#2c2e33")), Call(PL_45, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("yaw", ((V)(yaw_1161))).V)));
}
return default;
}, 1, "", true));
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[207], Fn((V _arrowThis1170, int _argc1163, V sg_1169, V _a1166, V _a1167, V _a1168, V[] _rest1164) => {
double x_1171 = 0;
x_1171 = (ToNum(sg_1169) * ((W_1120 / 4D) - 0.6));
InvokeC(o_1132, "push", ref _ic[201], Call(box_12, V.Undef, ((V)(x_1171)), ((V)(9D)), ((V)(((Dd_1121 / 2D) + 0.8))), ((V)(((W_1120 / 2D) - 3.6))), ((V)((H_1122 - 16D))), ((V)(0.8)), ((V)("#d6eef8")), NewObj(4).Put("r", ((V)(1D))).Put("op", ((V)(0.2))).Put("shine", ((V)(1D))).Put("noOut", ((V)(1D))).V));
InvokeC(Arr(((V)(9D)), ((V)((H_1122 - 9D)))), "forEach", ref _ic[203], Fn((V _arrowThis1179, int _argc1172, V y_1178, V _a1175, V _a1176, V _a1177, V[] _rest1173) => {
return InvokeC(o_1132, "push", ref _ic[202], Call(slabX_16, V.Undef, ((V)(x_1171)), ((V)((ToNum(y_1178) - 0.8))), ((V)(((Dd_1121 / 2D) + 1D))), ((V)(((W_1120 / 2D) - 3.6))), ((V)(1.6)), ((V)(1.4)), FR_1123, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((x_1171 - (ToNum(sg_1169) * ((W_1120 / 4D) - 2.4))))), ((V)((x_1171 + (ToNum(sg_1169) * ((W_1120 / 4D) - 2.4)))))), "forEach", ref _ic[205], Fn((V _arrowThis1187, int _argc1180, V xx_1186, V _a1183, V _a1184, V _a1185, V[] _rest1181) => {
return InvokeC(o_1132, "push", ref _ic[204], Call(box_12, V.Undef, xx_1186, ((V)(9D)), ((V)(((Dd_1121 / 2D) + 1D))), ((V)(1.6)), ((V)((H_1122 - 18D))), ((V)(1.4)), FR_1123, Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
InvokeC(o_1132, "push", ref _ic[206], Call(rod_32, V.Undef, Arr(((V)((ToNum(sg_1169) * 3.4))), ((V)(60D)), ((V)(((Dd_1121 / 2D) + 3D)))), Arr(((V)((ToNum(sg_1169) * 3.4))), ((V)(92D)), ((V)(((Dd_1121 / 2D) + 3D)))), ((V)(0.8)), GOLD_26, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(rod_32, V.Undef, Arr(((V)((ToNum(sg_1169) * 3.4))), ((V)(60D)), ((V)(((Dd_1121 / 2D) + 1.6)))), Arr(((V)((ToNum(sg_1169) * 3.4))), ((V)(60D)), ((V)(((Dd_1121 / 2D) + 3D)))), ((V)(0.6)), GOLD_26, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)), Call(rod_32, V.Undef, Arr(((V)((ToNum(sg_1169) * 3.4))), ((V)(92D)), ((V)(((Dd_1121 / 2D) + 1.6)))), Arr(((V)((ToNum(sg_1169) * 3.4))), ((V)(92D)), ((V)(((Dd_1121 / 2D) + 3D)))), ((V)(0.6)), GOLD_26, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(4D))).V)));
return default;
}, 1, "", true));
InvokeC(o_1132, "push", ref _ic[208], Call(box_12, V.Undef, ((V)(((W_1120 / 2D) + 0.4))), ((V)(70D)), ((V)(((Dd_1121 / 2D) - 6D))), ((V)(1.2)), ((V)(9D)), ((V)(6D)), ((V)("#26272b")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_12, V.Undef, ((V)(((W_1120 / 2D) + 1.1))), ((V)(76D)), ((V)(((Dd_1121 / 2D) - 6D))), ((V)(0.3)), ((V)(1.6)), ((V)(4D)), ((V)("#7dff9e")), Call(em_47, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
return o_1132;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1195, int _argc1188, V c_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
V A_1196 = default;
V B_1197 = default;
V k_1198 = default;
A_1196 = InvokeC(c_1194, "p", ref _ic[209], ((V)((((-W_1120) / 2D) + 4D))), ((V)((H_1122 - 10D))), ((V)(((Dd_1121 / 2D) + 1.4))));
B_1197 = InvokeC(c_1194, "p", ref _ic[210], ((V)(((W_1120 / 2D) - 4D))), ((V)(10D)), ((V)(((Dd_1121 / 2D) + 1.4))));
k_1198 = GetC(c_1194, "k", ref _ic[211]);
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<defs><clipPath id=\"p17vc\"><path d=\"M").V(Call(P2_49, V.Undef, InvokeC(c_1194, "p", ref _ic[212], ((V)((((-W_1120) / 2D) + 3D))), ((V)((H_1122 - 9D))), ((V)(((Dd_1121 / 2D) + 1.4)))))).S("L").V(Call(P2_49, V.Undef, InvokeC(c_1194, "p", ref _ic[213], ((V)(((W_1120 / 2D) - 3D))), ((V)((H_1122 - 9D))), ((V)(((Dd_1121 / 2D) + 1.4)))))).S("L").V(Call(P2_49, V.Undef, InvokeC(c_1194, "p", ref _ic[214], ((V)(((W_1120 / 2D) - 3D))), ((V)(9D)), ((V)(((Dd_1121 / 2D) + 1.4)))))).S("L").V(Call(P2_49, V.Undef, InvokeC(c_1194, "p", ref _ic[215], ((V)((((-W_1120) / 2D) + 3D))), ((V)(9D)), ((V)(((Dd_1121 / 2D) + 1.4)))))).S("Z\"/></clipPath></defs><g clip-path=\"url(#p17vc)\"><rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(A_1196, 0D)) - (30D * ToNum(k_1198))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((Min(ToNum(GetIdx(A_1196, 1D)), ToNum(GetIdx(B_1197, 1D))) - (20D * ToNum(k_1198))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((16D * ToNum(k_1198)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((System.Math.Abs((ToNum(GetIdx(B_1197, 1D)) - ToNum(GetIdx(A_1196, 1D)))) + (60D * ToNum(k_1198))))))).S("\" fill=\"#ffffff\" opacity=\"0.22\" transform=\"skewX(-20)\">").V(Call(an_39, V.Undef, ((V)("x")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(A_1196, 0D)) - (60D * ToNum(k_1198))))))).S(";").V(Call(f1_23, V.Undef, Add(GetIdx(B_1197, 0D), ((V)((60D * ToNum(k_1198))))))).End())), ((V)(6D)))).S("</rect></g>").End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "holoLib17", Fn((V _arrowThis1206, int _argc1199, V S_1205, V _a1202, V _a1203, V _a1204, V[] _rest1200) => {
V WH_1207 = default;
WH_1207 = ((V)("#eef1f6"));
return NewObj(5).Put("w", ((V)(56D))).Put("d", ((V)(56D))).Put("glow", Fn((V _arrowThis1214, int _argc1208, V _a1210, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
return NewObj(3).Put("y", ((V)(40D))).Put("r", ((V)(60D))).Put("c", ((V)("url(#gNeon)"))).V;
}, 0, "glow", true)).Put("build", Fn((V _arrowThis1221, int _argc1215, V _a1217, V _a1218, V _a1219, V _a1220, V[] _rest1216) => {
V o_1222 = default;
o_1222 = Arr();
InvokeC(o_1222, "push", ref _ic[216], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(4D)), WH_1207, Call(G__46, V.Undef, NewObj(2).Put("n", ((V)(26D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.9))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(15D)), ((V)(7D)), WH_1207, Call(G__46, V.Undef, NewObj(2).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.82))))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(3.6)), ((V)(0D)), ((V)(22.4)), ((V)(22.4)), ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(26D))).V)));
InvokeC(o_1222, "push", ref _ic[217], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(0D)), ((V)(11D)), ((V)(1D)), ((V)("#1a1d2a")), NewObj(1).Put("n", ((V)(20D))).V), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(8D)), ((V)(0.6)), ((V)("#7ff0ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(18D))).V)));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis1230, int _argc1223, V i_1229, V _a1226, V _a1227, V _a1228, V[] _rest1224) => {
return InvokeC(o_1222, "push", ref _ic[218], Call(box_12, V.Undef, ((V)(((-6D) + (ToNum(i_1229) * 6D)))), ((V)(6D)), ((V)(13.6)), ((V)(3.4)), ((V)(1.4)), ((V)(0.6)), GetK(Arr(((V)("#7ff0ff")), ((V)("#ff6fae")), ((V)("#ffd66b"))), i_1229), Call(em_47, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
}, 1, "", true));
return o_1222;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1238, int _argc1231, V c_1237, V _a1234, V _a1235, V _a1236, V[] _rest1232) => {
V k_1239 = default;
V b_1240 = default;
V t_1241 = default;
V ring_1242 = default;
JsStrBuf f_1243 = null;
V s_1244 = default;
k_1239 = GetC(c_1237, "k", ref _ic[219]);
b_1240 = InvokeC(c_1237, "p", ref _ic[220], ((V)(0D)), ((V)(12.6)), ((V)(0D)));
t_1241 = InvokeC(c_1237, "p", ref _ic[221], ((V)(0D)), ((V)(86D)), ((V)(0D)));
ring_1242 = Fn((V _arrowThis1259, int _argc1245, V y_1251, V r_1252, V n_1253, V d_1254, V[] _rest1246) => {
V q_1260 = default;
double rx_1261 = 0;
double ry_1262 = 0;
V path_1263 = default;
V rev_1255 = default;
V w_1256 = default;
V h_1257 = default;
V sh_1258 = default;
rev_1255 = (_argc1245 > 4 ? _rest1246[0] : V.Undef);
w_1256 = (_argc1245 > 5 ? _rest1246[1] : V.Undef);
h_1257 = (_argc1245 > 6 ? _rest1246[2] : V.Undef);
sh_1258 = (_argc1245 > 7 ? _rest1246[3] : V.Undef);
q_1260 = InvokeC(c_1237, "p", ref _ic[222], ((V)(0D)), y_1251, ((V)(0D)));
rx_1261 = (ToNum(r_1252) * ToNum(k_1239));
ry_1262 = ((ToNum(r_1252) * ToNum(k_1239)) * ToNum(GetC(X_9, "SA", ref _ic[223])));
path_1263 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_23, V.Undef, Add(GetIdx(q_1260, 0D), ((V)((Truthy(rev_1255) ? (-rx_1261) : rx_1261)))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_1260, 1D))).S("A").V(Call(f1_23, V.Undef, ((V)(rx_1261)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1262)))).S(" 0 1 ").N((Truthy(rev_1255) ? 0D : 1D)).S(" ").V(Call(f1_23, V.Undef, Add(GetIdx(q_1260, 0D), ((V)((Truthy(rev_1255) ? rx_1261 : (-rx_1261))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_1260, 1D))).S("A").V(Call(f1_23, V.Undef, ((V)(rx_1261)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1262)))).S(" 0 1 ").N((Truthy(rev_1255) ? 0D : 1D)).S(" ").V(Call(f1_23, V.Undef, Add(GetIdx(q_1260, 0D), ((V)((Truthy(rev_1255) ? (-rx_1261) : rx_1261)))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_1260, 1D))).End()));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_1260, 0D)) - rx_1261))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_1260, 1D))).S("a").V(Call(f1_23, V.Undef, ((V)(rx_1261)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1262)))).S(" 0 1 0 ").V(Call(f1_23, V.Undef, ((V)((2D * rx_1261))))).S(" 0a").V(Call(f1_23, V.Undef, ((V)(rx_1261)))).S(" ").V(Call(f1_23, V.Undef, ((V)(ry_1262)))).S(" 0 1 0 ").V(Call(f1_23, V.Undef, ((V)(((-2D) * rx_1261))))).S(" 0\" fill=\"none\" stroke=\"#8ff6ff\" stroke-opacity=\"0.35\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1239)))))).S("\"/>").V(InvokeC(Call(rep_48, V.Undef, n_1253, Fn((V _arrowThis1271, int _argc1264, V i_1270, V _a1267, V _a1268, V _a1269, V[] _rest1265) => {
double bg_1272 = 0;
V col_1273 = default;
bg_1272 = H179((((-ToNum(i_1270)) * ToNum(d_1254)) / ToNum(n_1253)));
col_1273 = GetIdx(CASE_52, (ToNum(Add(i_1270, sh_1258)) % ToNum(GetC(CASE_52, "length", ref _ic[224]))));
return ((V)(JsStrBuf.Begin().S("<g opacity=\"1\"><animateMotion dur=\"").V(d_1254).S("s\" begin=\"").N(bg_1272).S("s\" repeatCount=\"indefinite\" path=\"").V(path_1263).S("\"/><animate attributeName=\"opacity\" values=\"1;1;0.35;0.35;1\" keyTimes=\"0;0.42;0.55;0.92;1\" dur=\"").V(d_1254).S("s\" begin=\"").N(bg_1272).S("s\" repeatCount=\"indefinite\"/>").S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((((-ToNum(w_1256)) / 2D) * ToNum(k_1239)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((((-ToNum(h_1257)) / 2D) * ToNum(k_1239)))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(w_1256) * ToNum(k_1239)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(h_1257) * ToNum(k_1239)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1239)))))).S("\" fill=\"").V(col_1273).S("\" fill-opacity=\"0.75\" stroke=\"#dffcff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1239)))))).S("\"/><rect x=\"").V(Call(f1_23, V.Undef, ((V)(((((-ToNum(w_1256)) / 2D) * ToNum(k_1239)) + (1.2 * ToNum(k_1239))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((((ToNum(h_1257) / 2D) * ToNum(k_1239)) - (3.6 * ToNum(k_1239))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(w_1256) - 2.4) * ToNum(k_1239)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1239)))))).S("\" fill=\"#ffffff\" fill-opacity=\"0.7\"/><circle cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((((-ToNum(h_1257)) * 0.12) * ToNum(k_1239)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(w_1256) * 0.22) * ToNum(k_1239)))))).S("\" fill=\"#ffffff\" fill-opacity=\"0.45\"/></g>").End()));
return default;
}, 1, "", true)), "join", ref _ic[225], ((V)("")))).End()));
return default;
}, 8, "", true);
f_1243 = JsStrBuf.Local("<defs><linearGradient id=\"p17lb\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0\"/></linearGradient></defs>");
f_1243.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(b_1240, 0D)) - (8D * ToNum(k_1239))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(b_1240, 1D))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(t_1241, 0D)) - (14D * ToNum(k_1239))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(t_1241, 1D))).S("H").V(Call(f1_23, V.Undef, Add(GetIdx(t_1241, 0D), ((V)((14D * ToNum(k_1239))))))).S("L").V(Call(f1_23, V.Undef, Add(GetIdx(b_1240, 0D), ((V)((8D * ToNum(k_1239))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(b_1240, 1D))).S("Z\" fill=\"url(#p17lb)\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.75;0.95;0.6")), ((V)(2.6)))).S("</path>");
f_1243.V(Add(Call(ring_1242, V.Undef, ((V)(34D)), ((V)(24D)), ((V)(8D)), ((V)(12D)), ((V)(0D)), ((V)(8D)), ((V)(11D)), ((V)(0D))), Call(ring_1242, V.Undef, ((V)(60D)), ((V)(18D)), ((V)(6D)), ((V)(9D)), ((V)(1D)), ((V)(7D)), ((V)(9.6)), ((V)(3D)))));
s_1244 = InvokeC(c_1237, "p", ref _ic[226], ((V)(0D)), ((V)(80D)), ((V)(0D)));
f_1243.S("<g transform=\"translate(").V(Call(P2_49, V.Undef, s_1244)).S(")\"><g>").S("<animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;0.15 1;1 1\" dur=\"3s\" repeatCount=\"indefinite\"/><circle r=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(k_1239)))))).S("\" fill=\"#8ff6ff\" fill-opacity=\"0.3\" stroke=\"#dffcff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1239)))))).S("\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1239)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-2.6) * ToNum(k_1239)))))).S("L").V(Call(f1_23, V.Undef, ((V)((2.8 * ToNum(k_1239)))))).S(" 0L").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1239)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(k_1239)))))).S("Z\" fill=\"#ffffff\"/></g></g>");
return NewObj(1).Put("front", ((V)(f_1243.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_24, "candy17", Fn((V _arrowThis1281, int _argc1274, V S_1280, V _a1277, V _a1278, V _a1279, V[] _rest1275) => {
return NewObj(5).Put("w", ((V)(62D))).Put("d", ((V)(40D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis1288, int _argc1282, V _a1284, V _a1285, V _a1286, V _a1287, V[] _rest1283) => {
V o_1289 = default;
V CC_1290 = default;
double gx_1291 = 0;
double gz_1292 = 0;
o_1289 = Arr();
CC_1290 = Arr(((V)("#d9363b")), ((V)("#f2c94c")), ((V)("#3f7fc8")), ((V)("#4f9a4a")), ((V)("#ff9d4a")), ((V)("#8a55c8")), ((V)("#ff7fb0")));
InvokeC(o_1289, "push", ref _ic[227], Call(box_12, V.Undef, ((V)((-10D))), ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(8D)), ((V)(18D)), ((V)("#d9363b")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)), Call(box_12, V.Undef, ((V)((-10D))), ((V)(7.6)), ((V)(0D)), ((V)(26D)), ((V)(0.6)), ((V)(16D)), ((V)("#7a1a1e")), NewObj(2).Put("r", ((V)(0.8))).Put("noOut", ((V)(1D))).V), Call(slabX_16, V.Undef, ((V)((-10D))), ((V)(3D)), ((V)(9.05)), ((V)(24D)), ((V)(2D)), ((V)(0.2)), ((V)("#f2c94c")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
InvokeC(Call(tiltAll_30, V.Undef, Arr(Call(slab_15, V.Undef, ((V)((-10D))), ((V)(8D)), ((V)((-9D))), ((V)(28D)), ((V)(13D)), ((V)(0.8)), ((V)("#f2c94c")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(slab_15, V.Undef, ((V)((-10D))), ((V)(10D)), ((V)((-8.55))), ((V)(22D)), ((V)(9D)), ((V)(0.2)), ((V)("#d9363b")), NewObj(2).Put("r", ((V)(2D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.4))), Arr(((V)((-10D))), ((V)(8D)), ((V)((-9D))))), "forEach", ref _ic[229], Fn((V _arrowThis1300, int _argc1293, V s_1299, V _a1296, V _a1297, V _a1298, V[] _rest1294) => {
return InvokeC(o_1289, "push", ref _ic[228], s_1299);
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(16D)), Fn((V _arrowThis1308, int _argc1301, V i_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
return InvokeC(o_1289, "push", ref _ic[231], Call(ball_14, V.Undef, ((V)((((-20D) + ((ToNum(i_1307) % 6D) * 4D)) + ((System.Math.Floor((ToNum(i_1307) / 6D)) % 2D) * 2D)))), ((V)(7.2)), ((V)(((-5D) + (System.Math.Floor((ToNum(i_1307) / 6D)) * 4.6)))), ((V)(1.9)), GetIdx(CC_1290, (ToNum(i_1307) % ToNum(GetC(CC_1290, "length", ref _ic[230])))), NewObj(3).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(8D)), ((V)(12D))), Arr(((V)(11D)), ((V)(7D))), Arr(((V)(4D)), ((V)(16D))), Arr(((V)((-24D))), ((V)(13D)))), "forEach", ref _ic[234], Fn((V _arrowThis1321, int _argc1309, V _a1311, V i_1315, V _a1313, V _a1314, V[] _rest1310) => {
V x_1318 = default;
V z_1320 = default;
{ V _t1316 = ListOf(_a1311);
{ V _t1317 = GetIdx(_t1316, 0D);
x_1318 = _t1317; }
{ V _t1319 = GetIdx(_t1316, 1D);
z_1320 = _t1319; }
}
return InvokeC(o_1289, "push", ref _ic[233], Call(ball_14, V.Undef, x_1318, ((V)(0D)), z_1320, ((V)(1.9)), GetIdx(CC_1290, (ToNum(Add(i_1315, ((V)(2D)))) % ToNum(GetC(CC_1290, "length", ref _ic[232])))), NewObj(3).Put("sy", ((V)(0.6))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 2, "", true));
gx_1291 = 20D;
gz_1292 = 8D;
InvokeC(o_1289, "push", ref _ic[235], Call(slab_15, V.Undef, ((V)(gx_1291)), ((V)(2.2)), ((V)(gz_1292)), ((V)(20D)), ((V)(7D)), ((V)(0.8)), ((V)("#f5f2ea")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1.6))).V)), Call(slab_15, V.Undef, ((V)((gx_1291 - 5D))), ((V)(3.4)), ((V)((gz_1292 + 0.5))), ((V)(7D)), ((V)(4.6)), ((V)(0.3)), ((V)("#ff4a5a")), NewObj(4).Put("r", ((V)(1.4))).Put("op", ((V)(0.85))).Put("noOut", ((V)(1D))).Put("shine", ((V)(1D))).V), Call(slab_15, V.Undef, ((V)((gx_1291 + 5D))), ((V)(3.4)), ((V)((gz_1292 + 0.5))), ((V)(7D)), ((V)(4.6)), ((V)(0.3)), ((V)("#3fd0ff")), NewObj(4).Put("r", ((V)(1.4))).Put("op", ((V)(0.85))).Put("noOut", ((V)(1D))).Put("shine", ((V)(1D))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[237], Fn((V _arrowThis1329, int _argc1322, V sg_1328, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
return InvokeC(o_1289, "push", ref _ic[236], Call(tilt_29, V.Undef, Call(box_12, V.Undef, ((V)((gx_1291 + (ToNum(sg_1328) * 9.6)))), ((V)(0D)), ((V)((gz_1292 - 8D))), ((V)(0.8)), ((V)(3.4)), ((V)(16D)), ((V)("#f5f2ea")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.05)), Arr(((V)(gx_1291)), ((V)(0D)), ((V)(gz_1292)))));
}, 1, "", true));
return o_1289;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1337, int _argc1330, V c_1336, V _a1333, V _a1334, V _a1335, V[] _rest1331) => {
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_35, V.Undef, GetC(c_1336, "p", ref _ic[238]), InvokeC(Call(Call(rotF_31, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.4)))), V.Undef, Arr(((V)(0D)), ((V)(6.2)), ((V)(0.9)))), "map", ref _ic[239], Fn((V _arrowThis1346, int _argc1338, V v_1344, V i_1345, V _a1342, V _a1343, V[] _rest1339) => {
return Add(v_1344, GetK(Arr(((V)((-10D))), ((V)(8D)), ((V)((-9D)))), i_1345));
}, 2, "", true)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Call(Call(rotF_31, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.4)))), V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))))).S("\"><text x=\"0\" y=\"1.4\" text-anchor=\"middle\" ").V(FONT_40).S(" font-size=\"4\" fill=\"#ffffff\" stroke=\"#7a1a1e\" stroke-width=\"0.3\" paint-order=\"stroke\">CANDY</text></g>").End()))).V;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "pop17", Fn((V _arrowThis1354, int _argc1347, V S_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
return NewObj(5).Put("w", ((V)(56D))).Put("d", ((V)(46D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis1361, int _argc1355, V _a1357, V _a1358, V _a1359, V _a1360, V[] _rest1356) => {
V o_1362 = default;
V RED_1363 = default;
V R_1364 = default;
o_1362 = Arr();
RED_1363 = ((V)("#d9363b"));
R_1364 = Call(R0_51, V.Undef, ((V)("pop")));
InvokeC(o_1362, "push", ref _ic[240], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(24D)), ((V)("#fbf6ec")), Call(PL_45, V.Undef, NewObj(3).Put("n", ((V)(22D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(24D)), ((V)(0D)), ((V)(1D))))).Put("r", ((V)(15D))).V)));
InvokeC(o_1362, "push", ref _ic[241], Call(arcW_17, V.Undef, ((V)(0D)), ((V)(23D)), ((V)(0D)), ((V)(12.6)), ((V)(12.6)), ((V)(1.6)), ((V)(1.8)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#ffffff")), Call(PL_45, V.Undef, NewObj(1).Put("n", ((V)(22D))).V)));
Call(rep_48, V.Undef, ((V)(30D)), Fn((V _arrowThis1372, int _argc1365, V i_1371, V _a1368, V _a1369, V _a1370, V[] _rest1366) => {
double a_1373 = 0;
double rr_1374 = 0;
double h_1375 = 0;
a_1373 = ((ToNum(Call(R_1364, V.Undef)) * 2D) * PI_25);
rr_1374 = (System.Math.Sqrt(ToNum(Call(R_1364, V.Undef))) * 11D);
h_1375 = ((24D + ((1D - ((rr_1374 / 11D) * (rr_1374 / 11D))) * 9D)) + (ToNum(Call(R_1364, V.Undef)) * 2D));
InvokeC(Call(kern_36, V.Undef, ((V)((FdLibm.Cos(a_1373) * rr_1374))), ((V)((h_1375 - 2D))), ((V)((FdLibm.Sin(a_1373) * rr_1374))), ((V)(2.3)), i_1371), "forEach", ref _ic[243], Fn((V _arrowThis1383, int _argc1376, V s_1382, V _a1379, V _a1380, V _a1381, V[] _rest1377) => {
return InvokeC(o_1362, "push", ref _ic[242], s_1382);
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_48, V.Undef, ((V)(4D)), Fn((V _arrowThis1391, int _argc1384, V i_1390, V _a1387, V _a1388, V _a1389, V[] _rest1385) => {
return InvokeC(o_1362, "push", ref _ic[244], Call(ball_14, V.Undef, ((V)(((ToNum(Call(R_1364, V.Undef)) - 0.5) * 10D))), ((V)((30D + (ToNum(Call(R_1364, V.Undef)) * 4D)))), ((V)(((ToNum(Call(R_1364, V.Undef)) - 0.2) * 8D))), ((V)(1.2)), ((V)("#ffd34a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(16D)), ((V)(0D)), ((V)(12D))), Arr(((V)((-15D))), ((V)(0D)), ((V)(14D))), Arr(((V)(19D)), ((V)(0D)), ((V)((-2D))))), "forEach", ref _ic[247], Fn((V _arrowThis1406, int _argc1392, V _a1394, V i_1398, V _a1396, V _a1397, V[] _rest1393) => {
V x_1401 = default;
V y_1403 = default;
V z_1405 = default;
{ V _t1399 = ListOf(_a1394);
{ V _t1400 = GetIdx(_t1399, 0D);
x_1401 = _t1400; }
{ V _t1402 = GetIdx(_t1399, 1D);
y_1403 = _t1402; }
{ V _t1404 = GetIdx(_t1399, 2D);
z_1405 = _t1404; }
}
return InvokeC(Call(kern_36, V.Undef, x_1401, y_1403, z_1405, ((V)(2D)), i_1398), "forEach", ref _ic[246], Fn((V _arrowThis1414, int _argc1407, V s_1413, V _a1410, V _a1411, V _a1412, V[] _rest1408) => {
return InvokeC(o_1362, "push", ref _ic[245], s_1413);
}, 1, "", true));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(18D)), ((V)(12D)), ((V)(0.4)), ((V)("#f2932c"))), Arr(((V)(24D)), ((V)(4D)), ((V)((-0.3))), ((V)("#ffd66b")))), "forEach", ref _ic[249], Fn((V _arrowThis1430, int _argc1415, V _a1417, V _a1418, V _a1419, V _a1420, V[] _rest1416) => {
V x_1423 = default;
V z_1425 = default;
V yw_1427 = default;
V col_1429 = default;
{ V _t1421 = ListOf(_a1417);
{ V _t1422 = GetIdx(_t1421, 0D);
x_1423 = _t1422; }
{ V _t1424 = GetIdx(_t1421, 1D);
z_1425 = _t1424; }
{ V _t1426 = GetIdx(_t1421, 2D);
yw_1427 = _t1426; }
{ V _t1428 = GetIdx(_t1421, 3D);
col_1429 = _t1428; }
}
return InvokeC(o_1362, "push", ref _ic[248], Call(box_12, V.Undef, x_1423, ((V)(0D)), z_1425, ((V)(15D)), ((V)(0.6)), ((V)(7D)), col_1429, Call(PL_45, V.Undef, NewObj(2).Put("yaw", yw_1427).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)((ToNum(x_1423) - (4.4 * FdLibm.Cos(ToNum(yw_1427)))))), ((V)(0.6)), ((V)((ToNum(z_1425) - (4.4 * FdLibm.Sin(ToNum(yw_1427)))))), ((V)(0.4)), ((V)(0.15)), ((V)(6.4)), ((V)("#ffffff")), NewObj(3).Put("yaw", yw_1427).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
return o_1362;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1438, int _argc1431, V c_1437, V _a1434, V _a1435, V _a1436, V[] _rest1432) => {
V k_1439 = default;
V rA_1440 = default;
V P_1441 = default;
V fac_1442 = default;
double Y0_1443 = 0;
double Y1_1444 = 0;
double st_1445 = 0;
V vis_1446 = default;
V xs_1447 = default;
V x0_1448 = default;
V x1_1449 = default;
V U_1450 = default;
V band_1451 = default;
V inV_1452 = default;
JsStrBuf red_1453 = null;
V hl_1454 = default;
JsStrBuf f_1455 = null;
k_1439 = GetC(c_1437, "k", ref _ic[250]);
rA_1440 = Fn((V _arrowThis1463, int _argc1456, V y_1462, V _a1459, V _a1460, V _a1461, V[] _rest1457) => {
return ((V)(((12D * (0.8 + ((0.2 * ToNum(y_1462)) / 24D))) + 0.15)));
}, 1, "", true);
P_1441 = Fn((V _arrowThis1473, int _argc1464, V t_1470, V y_1471, V dr_1472, V _a1469, V[] _rest1465) => {
V r_1474 = default;
r_1474 = Add(((V)(H1475(ToNum(y_1471)))), (dr_1472 is var _t1476 && Truthy(_t1476) ? _t1476 : ((V)(0D))));
return InvokeC(c_1437, "p", ref _ic[251], ((V)((FdLibm.Cos(ToNum(t_1470)) * ToNum(r_1474)))), y_1471, ((V)((FdLibm.Sin(ToNum(t_1470)) * ToNum(r_1474)))));
return default;
}, 3, "", true);
fac_1442 = Fn((V _arrowThis1484, int _argc1477, V t_1483, V _a1480, V _a1481, V _a1482, V[] _rest1478) => {
return (((ToNum(CallT(P_1441, V.Undef, t_1483, ((V)(12D)), ((V)(2D))).Get(1)) - ToNum(CallT(P_1441, V.Undef, t_1483, ((V)(12D))).Get(1))) > (0.02 * ToNum(k_1439))) ? V.True : V.False);
}, 1, "", true);
Y0_1443 = 0.7;
Y1_1444 = 22.9;
st_1445 = (PI_25 / 96D);
vis_1446 = Arr();
{
double t_1485 = 0;
t_1485 = 0D;
while (true) {
if (!((t_1485 < (2D * PI_25)))) break;
if (Truthy(Call(fac_1442, V.Undef, ((V)(t_1485))))) {
InvokeC(vis_1446, "push", ref _ic[252], ((V)(t_1485)));
}
t_1485 = (t_1485 + st_1445);
}
}
if (!(Truthy(GetC(vis_1446, "length", ref _ic[253])))) {
return NewObj(0).V;
}
xs_1447 = InvokeC(vis_1446, "map", ref _ic[254], Fn((V _arrowThis1494, int _argc1487, V t_1493, V _a1490, V _a1491, V _a1492, V[] _rest1488) => {
return CallT(P_1441, V.Undef, t_1493, ((V)(12D))).Get(0);
}, 1, "", true));
x0_1448 = InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_1447).V);
x1_1449 = InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_1447).V);
U_1450 = Fn((V _arrowThis1502, int _argc1495, V t_1501, V _a1498, V _a1499, V _a1500, V[] _rest1496) => {
return ((V)(((ToNum(CallT(P_1441, V.Undef, t_1501, ((V)(12D))).Get(0)) - ToNum(x0_1448)) / Max(0.001, (ToNum(x1_1449) - ToNum(x0_1448))))));
}, 1, "", true);
band_1451 = Fn((V _arrowThis1510, int _argc1503, V ts_1509, V _a1506, V _a1507, V _a1508, V[] _rest1504) => {
return ((V)((LtN(GetC(ts_1509, "length", ref _ic[261]), 2D) ? "" : JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(ts_1509, "map", ref _ic[255], Fn((V _arrowThis1518, int _argc1511, V t_1517, V _a1514, V _a1515, V _a1516, V[] _rest1512) => {
return Call(P2_49, V.Undef, Call(P_1441, V.Undef, t_1517, ((V)(Y0_1443))));
}, 1, "", true)), "join", ref _ic[256], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(ts_1509, "slice", ref _ic[257]), "reverse", ref _ic[258]), "map", ref _ic[259], Fn((V _arrowThis1526, int _argc1519, V t_1525, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
return Call(P2_49, V.Undef, Call(P_1441, V.Undef, t_1525, ((V)(Y1_1444))));
}, 1, "", true)), "join", ref _ic[260], ((V)("L")))).S("Z").End())));
}, 1, "", true);
inV_1452 = Fn((V _arrowThis1535, int _argc1527, V a_1533, V b_1534, V _a1531, V _a1532, V[] _rest1528) => {
V r_1536 = default;
r_1536 = Arr();
{
V t_1537 = default;
t_1537 = a_1533;
while (true) {
if (!(Le(t_1537, Add(b_1534, ((V)(0.000001)))))) break;
double tt_1539 = 0;
tt_1539 = (((ToNum(t_1537) % (2D * PI_25)) + (2D * PI_25)) % (2D * PI_25));
if (Truthy(Call(fac_1442, V.Undef, ((V)(tt_1539))))) {
InvokeC(r_1536, "push", ref _ic[262], t_1537);
}
t_1537 = Add(t_1537, ((V)((st_1445 / 2D))));
}
}
return r_1536;
return default;
}, 2, "", true);
red_1453 = new JsStrBuf("");
Call(rep_48, V.Undef, ((V)(8D)), Fn((V _arrowThis1547, int _argc1540, V s_1546, V _a1543, V _a1544, V _a1545, V[] _rest1541) => {
double a_1548 = 0;
a_1548 = ((PI_25 / 16D) + ((ToNum(s_1546) * PI_25) / 4D));
red_1453.V(Call(band_1451, V.Undef, Call(inV_1452, V.Undef, ((V)(a_1548)), ((V)((a_1548 + (PI_25 / 8D)))))));
return default;
}, 1, "", true));
hl_1454 = Call(band_1451, V.Undef, InvokeC(InvokeC(vis_1446, "filter", ref _ic[263], Fn((V _arrowThis1565, int _argc1558, V t_1564, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
V u_1566 = default;
u_1566 = Call(U_1450, V.Undef, t_1564);
return ((GtN(u_1566, 0.2) && LtN(u_1566, 0.3)) ? V.True : V.False);
return default;
}, 1, "", true)), "sort", ref _ic[264], Fn((V _arrowThis1557, int _argc1549, V a_1555, V b_1556, V _a1553, V _a1554, V[] _rest1550) => {
return ((V)((ToNum(a_1555) - ToNum(b_1556))));
}, 2, "", true)));
f_1455 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs><linearGradient id=\"p17pk\" gradientUnits=\"userSpaceOnUse\" x1=\"").V(Call(f1_23, V.Undef, x0_1448)).S("\" y1=\"0\" x2=\"").V(Call(f1_23, V.Undef, x1_1449)).S("\" y2=\"0\"><stop offset=\"0\" stop-color=\"#f0574c\"/><stop offset=\"0.3\" stop-color=\"#e2403b\"/><stop offset=\"0.75\" stop-color=\"#c62a2d\"/><stop offset=\"1\" stop-color=\"#9c1d24\"/></linearGradient></defs>").End());
f_1455.S("<path d=\"").S(red_1453.Str).S("\" fill=\"url(#p17pk)\"/>").S((Truthy(hl_1454) ? JsStrBuf.Begin().S("<path d=\"").V(hl_1454).S("\" fill=\"#ffffff\" opacity=\"0.22\"/>").End() : ""));
if (Truthy(Call(fac_1442, V.Undef, ((V)((PI_25 / 2D)))))) {
V ts_1567 = default;
ts_1567 = Arr();
{
double t_1568 = 0;
t_1568 = ((PI_25 / 2D) - 0.44);
while (true) {
if (!((t_1568 <= ((PI_25 / 2D) + 0.44)))) break;
InvokeC(ts_1567, "push", ref _ic[265], ((V)(t_1568)));
t_1568 = (t_1568 + 0.04);
}
}
f_1455.S("<path d=\"M").V(InvokeC(InvokeC(ts_1567, "map", ref _ic[266], Fn((V _arrowThis1577, int _argc1570, V t_1576, V _a1573, V _a1574, V _a1575, V[] _rest1571) => {
return Call(P2_49, V.Undef, Call(P_1441, V.Undef, t_1576, ((V)(9.4)), ((V)(0.1))));
}, 1, "", true)), "join", ref _ic[267], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(ts_1567, "slice", ref _ic[268]), "reverse", ref _ic[269]), "map", ref _ic[270], Fn((V _arrowThis1585, int _argc1578, V t_1584, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
return Call(P2_49, V.Undef, Call(P_1441, V.Undef, t_1584, ((V)(17.4)), ((V)(0.1))));
}, 1, "", true)), "join", ref _ic[271], ((V)("L")))).S("Z\" fill=\"#ffd23f\" stroke=\"#c8202a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1439)))))).S("\" stroke-linejoin=\"round\"/>").S("<g transform=\"").V(Call(frame_35, V.Undef, GetC(c_1437, "p", ref _ic[272]), Arr(((V)(0D)), ((V)(13.4)), ((V)((H1475(13.4) + 0.3)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\"><text x=\"0\" y=\"1.3\" text-anchor=\"middle\" ").V(FONT_40).S(" font-size=\"3.6\" fill=\"#c8202a\">POP</text></g>");
}
return NewObj(1).Put("front", ((V)(f_1455.Str))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
slTilt_56 = Call(rotF_31, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.22))));
SLP_57 = Arr(((V)((-6D))), ((V)(0D)), ((V)(0D)));
slAt_58 = Fn((V _arrowThis1593, int _argc1586, V v_1592, V _a1589, V _a1590, V _a1591, V[] _rest1587) => {
return InvokeC(Call(slTilt_56, V.Undef, v_1592), "map", ref _ic[273], Fn((V _arrowThis1602, int _argc1594, V a_1600, V i_1601, V _a1598, V _a1599, V[] _rest1595) => {
return Add(a_1600, GetK(SLP_57, i_1601));
}, 2, "", true));
}, 1, "", true);
Set(N_24, "director17", Fn((V _arrowThis1610, int _argc1603, V S_1609, V _a1606, V _a1607, V _a1608, V[] _rest1604) => {
return NewObj(6).Put("w", ((V)(70D))).Put("d", ((V)(40D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis1617, int _argc1611, V _a1613, V _a1614, V _a1615, V _a1616, V[] _rest1612) => {
V o_1618 = default;
V RED_1619 = default;
V mg_1620 = default;
o_1618 = Arr();
RED_1619 = ((V)("#d9363b"));
InvokeC(o_1618, "push", ref _ic[274], Call(box_12, V.Undef, ((V)((-6D))), ((V)(0D)), ((V)(4D)), ((V)(22D)), ((V)(2D)), ((V)(12D)), ((V)("#4a3a2a")), Call(W__41, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
InvokeC(Call(tiltAll_30, V.Undef, Arr(Call(slab_15, V.Undef, ((V)((-6D))), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(21D)), ((V)(2D)), ((V)("#1d1d21")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)), Call(slab_15, V.Undef, ((V)((-6D))), ((V)(19.2)), ((V)(0D)), ((V)(30D)), ((V)(2.6)), ((V)(2.2)), ((V)("#f4f4f4")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.22))), SLP_57), "forEach", ref _ic[276], Fn((V _arrowThis1628, int _argc1621, V s_1627, V _a1624, V _a1625, V _a1626, V[] _rest1622) => {
return InvokeC(o_1618, "push", ref _ic[275], s_1627);
}, 1, "", true));
mg_1620 = Arr(Call(solid_11, V.Undef, Call(PL_45, V.Undef, NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(7D)))).Put("a", ((V)(2.6))).Put("b", ((V)(2.6))).Put("n", ((V)(16D))).Put("rings", Arr(Arr(((V)(12D)), ((V)(0D)), ((V)(1D))), Arr(((V)(16D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(30D)), ((V)(0D)), ((V)(2.5))), Arr(((V)(31D)), ((V)(0D)), ((V)(2.7))))).Put("col", RED_1619).V)), Call(solid_11, V.Undef, Call(PL_45, V.Undef, NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(7D)))).Put("a", ((V)(7.4))).Put("b", ((V)(7.4))).Put("n", ((V)(18D))).Put("rings", Arr(Arr(((V)(30.4)), ((V)(0D)), ((V)(1D))), Arr(((V)(32.2)), ((V)(0D)), ((V)(1D))))).Put("col", ((V)("#ffffff"))).V)), Call(solid_11, V.Undef, Call(PL_45, V.Undef, NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(7D)))).Put("a", ((V)(2.2))).Put("b", ((V)(2.2))).Put("n", ((V)(12D))).Put("rings", Arr(Arr(((V)(8D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D))))).Put("col", ((V)("#26272b"))).V)), Call(box_12, V.Undef, ((V)(19D)), ((V)(0.8)), ((V)(0D)), ((V)(3D)), ((V)(4.4)), ((V)(2.4)), ((V)("#26272b")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(solid_11, V.Undef, Call(PL_45, V.Undef, NewObj(9).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(7D)))).Put("a", ((V)(6.2))).Put("b", ((V)(6.2))).Put("n", ((V)(18D))).Put("rings", Arr(Arr(((V)(32.3)), ((V)(0D)), ((V)(1D))), Arr(((V)(32.5)), ((V)(0D)), ((V)(1D))))).Put("col", ((V)("#3a3b40"))).Put("noOut", ((V)(1D))).V)));
InvokeC(Call(tiltAll_30, V.Undef, mg_1620, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)((-0.5))), Arr(((V)(20D)), ((V)(0D)), ((V)(0D)))), "forEach", ref _ic[278], Fn((V _arrowThis1636, int _argc1629, V s_1635, V _a1632, V _a1633, V _a1634, V[] _rest1630) => {
return InvokeC(o_1618, "push", ref _ic[277], Call(xf_28, V.Undef, s_1635, Fn((V _arrowThis1644, int _argc1637, V v_1643, V _a1640, V _a1641, V _a1642, V[] _rest1638) => {
return v_1643;
}, 1, "", true), V.Null, Arr(((V)((-2D))), ((V)(0D)), ((V)(12D)))));
}, 1, "", true));
return o_1618;
return default;
}, 0, "build", true)).Put("layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis1651, int _argc1645, V _a1647, V _a1648, V _a1649, V _a1650, V[] _rest1646) => {
V L_1652 = default;
L_1652 = Arr(Call(box_12, V.Undef, ((V)((-6D))), ((V)(21.8)), ((V)(0D)), ((V)(30D)), ((V)(3.4)), ((V)(2.2)), ((V)("#1d1d21")), Call(PL_45, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1660, int _argc1653, V i_1659, V _a1656, V _a1657, V _a1658, V[] _rest1654) => {
return InvokeC(L_1652, "push", ref _ic[279], Call(tilt_29, V.Undef, Call(box_12, V.Undef, ((V)(((-17D) + (ToNum(i_1659) * 5.6)))), ((V)(22D)), ((V)(1.15)), ((V)(2.6)), ((V)(3D)), ((V)(0.2)), ((V)("#f4f4f4")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.6)), Arr(((V)(((-17D) + (ToNum(i_1659) * 5.6)))), ((V)(23.5)), ((V)(1.15)))));
}, 1, "", true));
return Call(tiltAll_30, V.Undef, L_1652, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.22))), SLP_57);
return default;
}, 0, "build", true)).Put("wrap", Fn((V _arrowThis1669, int _argc1661, V p_1667, V s_1668, V _a1665, V _a1666, V[] _rest1662) => {
Tup h_1670 = default;
V q_1671 = default;
h_1670 = CallT(slAt_58, V.Undef, Arr(((V)((-20.6))), ((V)(21.8)), ((V)(0D))));
q_1671 = Call(p_1667, V.Undef, h_1670.Get(0), h_1670.Get(1), h_1670.Get(2));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_49, V.Undef, q_1671)).S(")\"><g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;-24;-24;0;0\" keyTimes=\"0;0.18;0.62;0.68;1\" dur=\"2.8s\" calcMode=\"spline\" keySplines=\"0.3 0 0.4 1;0 0 1 1;0.7 0 1 1;0 0 1 1\" repeatCount=\"indefinite\"/><g transform=\"translate(").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetIdx(q_1671, 0D))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetIdx(q_1671, 1D))))))).S(")\">").V(s_1668).S("</g></g></g>").End()));
return default;
}, 2, "wrap", true)).V)).Put("fx", Fn((V _arrowThis1679, int _argc1672, V c_1678, V _a1675, V _a1676, V _a1677, V[] _rest1673) => {
V O_1680 = default;
V M_1681 = default;
Tup h_1682 = default;
V q_1683 = default;
V k_1684 = default;
V pop_1685 = default;
O_1680 = Call(slAt_58, V.Undef, Arr(((V)((-6D))), ((V)(14D)), ((V)(1.15))));
M_1681 = Call(frame_35, V.Undef, GetC(c_1678, "p", ref _ic[280]), O_1680, Call(slTilt_56, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))), Call(slTilt_56, V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))));
h_1682 = CallT(slAt_58, V.Undef, Arr(((V)((-6D))), ((V)(24D)), ((V)(1.4))));
q_1683 = InvokeC(c_1678, "p", ref _ic[281], h_1682.Get(0), h_1682.Get(1), h_1682.Get(2));
k_1684 = GetC(c_1678, "k", ref _ic[282]);
pop_1685 = InvokeC(Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1693, int _argc1686, V i_1692, V _a1689, V _a1690, V _a1691, V[] _rest1687) => {
double a_1694 = 0;
a_1694 = ((-PI_25) * (0.15 + (ToNum(i_1692) * 0.17)));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_23, V.Undef, Add(GetIdx(q_1683, 0D), ((V)(((FdLibm.Cos(a_1694) * 18D) * ToNum(k_1684))))))).S(" ").V(Call(f1_23, V.Undef, Add(GetIdx(q_1683, 1D), ((V)(((FdLibm.Sin(a_1694) * 9D) * ToNum(k_1684))))))).S("l").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Cos(a_1694) * 4D) * ToNum(k_1684)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((FdLibm.Sin(a_1694) * 4D) * ToNum(k_1684)))))).S("\" stroke=\"#ffd23f\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1684)))))).S("\" stroke-linecap=\"round\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0;1;0;0\" keyTimes=\"0;0.67;0.7;0.82;1\" dur=\"2.8s\" repeatCount=\"indefinite\"/></path>").End()));
return default;
}, 1, "", true)), "join", ref _ic[283], ((V)("")));
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_1681).S("\" fill=\"none\" stroke=\"#f4f4f4\" stroke-width=\"0.35\" stroke-linecap=\"round\"><path d=\"M-13 -5H13M-13 1H13M0 -5V7\"/><text x=\"-12\" y=\"-1.4\" ").V(FONT_40).S(" font-size=\"2.6\" fill=\"#f4f4f4\" stroke=\"none\">SCENE 1</text><text x=\"1.4\" y=\"-1.4\" ").V(FONT_40).S(" font-size=\"2.6\" fill=\"#f4f4f4\" stroke=\"none\">TAKE 3</text><text x=\"-12\" y=\"5\" ").V(FONT_40).S(" font-size=\"2.4\" fill=\"#f4f4f4\" stroke=\"none\">SQUISH</text><text x=\"1.4\" y=\"5\" ").V(FONT_40).S(" font-size=\"2.4\" fill=\"#f4f4f4\" stroke=\"none\">MOVIE</text></g>").V(pop_1685).End()))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
TX_59 = (-8D);
STY_60 = 46D;
Set(N_24, "trophy17", Fn((V _arrowThis1702, int _argc1695, V S_1701, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
return NewObj(5).Put("w", ((V)(58D))).Put("d", ((V)(40D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis1709, int _argc1703, V _a1705, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
V o_1710 = default;
V BLK_1711 = default;
V GD_1712 = default;
V GL_1713 = default;
V GLS_1714 = default;
V AMB_1715 = default;
double DX_1716 = 0;
double DZ_1717 = 0;
o_1710 = Arr();
BLK_1711 = ((V)("#24202a"));
GD_1712 = Call(shade_21, V.Undef, GOLD_26, ((V)(0.8)));
GL_1713 = Call(shade_21, V.Undef, GOLD_26, ((V)(1.16)));
GLS_1714 = ((V)("#e6f4fb"));
AMB_1715 = ((V)("#c26a1e"));
InvokeC(o_1710, "push", ref _ic[284], Call(box_12, V.Undef, ((V)(TX_59)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(5D)), ((V)(18D)), BLK_1711, NewObj(3).Put("r", ((V)(1.6))).Put("bev", ((V)(1D))).Put("mat", ((V)("cer"))).V), Call(box_12, V.Undef, ((V)(TX_59)), ((V)(5D)), ((V)(0D)), ((V)(15D)), ((V)(4D)), ((V)(13D)), BLK_1711, NewObj(3).Put("r", ((V)(1.4))).Put("bev", ((V)(0.8))).Put("mat", ((V)("cer"))).V), Call(box_12, V.Undef, ((V)(TX_59)), ((V)(1.2)), ((V)(9.05)), ((V)(12D)), ((V)(2.6)), ((V)(0.4)), GOLD_26, Call(M__42, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("noOut", ((V)(1D))).V)));
InvokeC(o_1710, "push", ref _ic[285], Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(9D)), ((V)(0D)), ((V)(5.4)), ((V)(2D)), GOLD_26, Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.9)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.62))))).V)), Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(10.8)), ((V)(0D)), ((V)(1.7)), ((V)(5D)), GD_1712, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(ball_14, V.Undef, ((V)(TX_59)), ((V)(12.2)), ((V)(0D)), ((V)(2.6)), GOLD_26, Call(M__42, V.Undef, NewObj(3).Put("k", ((V)(4D))).Put("n", ((V)(12D))).Put("sy", ((V)(0.8))).V)));
InvokeC(o_1710, "push", ref _ic[286], Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(16D)), ((V)(0D)), ((V)(9D)), ((V)(15D)), GOLD_26, Call(G__46, V.Undef, NewObj(3).Put("mat", ((V)("metal"))).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.2))), Arr(((V)(2D)), ((V)(0D)), ((V)(0.52))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(13D)), ((V)(0D)), ((V)(1D))), Arr(((V)(15D)), ((V)(0D)), ((V)(1.04))))).V)));
InvokeC(o_1710, "push", ref _ic[287], Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(30.6)), ((V)(0D)), ((V)(9.8)), ((V)(1.4)), GL_1713, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(24D))).V)), Call(ball_14, V.Undef, ((V)(TX_59)), ((V)(31.8)), ((V)(0D)), ((V)(8.6)), GOLD_26, Call(M__42, V.Undef, NewObj(3).Put("sy", ((V)(0.42))).Put("k", ((V)(5D))).Put("n", ((V)(22D))).V)), Call(cyl_13, V.Undef, ((V)(TX_59)), ((V)(35.2)), ((V)(0D)), ((V)(1.4)), ((V)(3.6)), GD_1712, Call(M__42, V.Undef, NewObj(1).Put("n", ((V)(10D))).V)), Call(ball_14, V.Undef, ((V)(TX_59)), ((V)(37.8)), ((V)(0D)), ((V)(2D)), GL_1713, Call(M__42, V.Undef, NewObj(2).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)));
DX_1716 = 15D;
DZ_1717 = (-7D);
InvokeC(o_1710, "push", ref _ic[288], Call(box_12, V.Undef, ((V)(DX_1716)), ((V)(0D)), ((V)(DZ_1717)), ((V)(11D)), ((V)(9.6)), ((V)(11D)), AMB_1715, NewObj(4).Put("r", ((V)(1.8))).Put("bev", ((V)(1D))).Put("op", ((V)(0.9))).Put("mat", ((V)("pl"))).V), Call(box_12, V.Undef, ((V)(DX_1716)), ((V)(0D)), ((V)(DZ_1717)), ((V)(12D)), ((V)(15D)), ((V)(12D)), GLS_1714, Call(G__46, V.Undef, NewObj(3).Put("r", ((V)(2.4))).Put("bev", ((V)(3.4))).Put("op", ((V)(0.48))).V)));
InvokeC(o_1710, "push", ref _ic[289], Call(cyl_13, V.Undef, ((V)(DX_1716)), ((V)(15D)), ((V)(DZ_1717)), ((V)(2.2)), ((V)(4.4)), GLS_1714, Call(G__46, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("op", ((V)(0.6))).V)), Call(cyl_13, V.Undef, ((V)(DX_1716)), ((V)(19D)), ((V)(DZ_1717)), ((V)(3D)), ((V)(1D)), GLS_1714, Call(G__46, V.Undef, NewObj(2).Put("n", ((V)(12D))).Put("op", ((V)(0.7))).V)), Call(ball_14, V.Undef, ((V)(DX_1716)), ((V)(19.8)), ((V)(DZ_1717)), ((V)(3.4)), GLS_1714, Call(G__46, V.Undef, NewObj(4).Put("k", ((V)(2D))).Put("n", ((V)(8D))).Put("sy", ((V)(1.15))).Put("op", ((V)(0.8))).V)));
InvokeC(o_1710, "push", ref _ic[290], Call(cyl_13, V.Undef, ((V)((DX_1716 + 4D))), ((V)(0D)), ((V)(10D)), ((V)(3.2)), ((V)(3.4)), AMB_1715, NewObj(3).Put("n", ((V)(14D))).Put("op", ((V)(0.9))).Put("mat", ((V)("pl"))).V), Call(box_12, V.Undef, ((V)((DX_1716 + 4D))), ((V)(2.4)), ((V)(10D)), ((V)(2.4)), ((V)(2.4)), ((V)(2.4)), ((V)("#f4fbff")), NewObj(3).Put("r", ((V)(0.5))).Put("op", ((V)(0.9))).Put("yaw", ((V)(0.4))).V), Call(cyl_13, V.Undef, ((V)((DX_1716 + 4D))), ((V)(0D)), ((V)(10D)), ((V)(3.7)), ((V)(6.4)), GLS_1714, Call(G__46, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("op", ((V)(0.45))).V)));
return o_1710;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1725, int _argc1718, V c_1724, V _a1721, V _a1722, V _a1723, V[] _rest1719) => {
V q_1726 = default;
V k_1727 = default;
double R1_1728 = 0;
double R2_1729 = 0;
V T_1730 = default;
V V_1731 = default;
V pt_1732 = default;
V outl_1733 = default;
V back_1734 = default;
JsStrBuf fac_1735 = null;
V stem_1736 = default;
V o0_1737 = default;
V e1_1738 = default;
double sT_1739 = 0;
V hd_1740 = default;
V nearR_1741 = default;
V hb_1742 = default;
V hB_1743 = default;
V hF_1744 = default;
V bb_1745 = default;
double cT_1746 = 0;
double ac_1747 = 0;
double N2_1748 = 0;
V ON_1749 = default;
V top_1750 = default;
V bot_1751 = default;
JsStrBuf holes_1752 = null;
V band_1753 = default;
q_1726 = InvokeC(c_1724, "p", ref _ic[291], ((V)(TX_59)), ((V)(STY_60)), ((V)(0D)));
k_1727 = GetC(c_1724, "k", ref _ic[292]);
R1_1728 = (7.6 * ToNum(k_1727));
R2_1729 = (3.1 * ToNum(k_1727));
T_1730 = Call(rep_48, V.Undef, ((V)(5D)), FnTup((V _arrowThis1761, int _argc1754, V i_1760, V _a1757, V _a1758, V _a1759, V[] _rest1755) => {
double a_1762 = 0;
a_1762 = (((-PI_25) / 2D) + (((ToNum(i_1760) * 2D) * PI_25) / 5D));
return new Tup(Add(GetIdx(q_1726, 0D), ((V)((FdLibm.Cos(a_1762) * R1_1728)))), Add(GetIdx(q_1726, 1D), ((V)((FdLibm.Sin(a_1762) * R1_1728)))));
return default;
}, 1, "", true));
V_1731 = Call(rep_48, V.Undef, ((V)(5D)), FnTup((V _arrowThis1770, int _argc1763, V i_1769, V _a1766, V _a1767, V _a1768, V[] _rest1764) => {
double a_1771 = 0;
a_1771 = ((((-PI_25) / 2D) + (PI_25 / 5D)) + (((ToNum(i_1769) * 2D) * PI_25) / 5D));
return new Tup(Add(GetIdx(q_1726, 0D), ((V)((FdLibm.Cos(a_1771) * R2_1729)))), Add(GetIdx(q_1726, 1D), ((V)((FdLibm.Sin(a_1771) * R2_1729)))));
return default;
}, 1, "", true));
pt_1732 = Fn((V _arrowThis1779, int _argc1772, V p_1778, V _a1775, V _a1776, V _a1777, V[] _rest1773) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(p_1778, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(p_1778, 1D))).End()));
}, 1, "", true);
outl_1733 = InvokeC(Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1787, int _argc1780, V i_1786, V _a1783, V _a1784, V _a1785, V[] _rest1781) => {
return ((V)(JsStrBuf.Begin().V(Call(pt_1732, V.Undef, GetK(T_1730, i_1786))).S("L").V(Call(pt_1732, V.Undef, GetK(V_1731, i_1786))).End()));
}, 1, "", true)), "join", ref _ic[293], ((V)("L")));
back_1734 = InvokeC(Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1795, int _argc1788, V i_1794, V _a1791, V _a1792, V _a1793, V[] _rest1789) => {
return ((V)(JsStrBuf.Begin().V(Call(pt_1732, V.Undef, Arr(Add(GetIdx(GetK(T_1730, i_1794), 0D), ((V)((0.9 * ToNum(k_1727))))), Add(GetIdx(GetK(T_1730, i_1794), 1D), ((V)((1.1 * ToNum(k_1727)))))))).S("L").V(Call(pt_1732, V.Undef, Arr(Add(GetIdx(GetK(V_1731, i_1794), 0D), ((V)((0.9 * ToNum(k_1727))))), Add(GetIdx(GetK(V_1731, i_1794), 1D), ((V)((1.1 * ToNum(k_1727)))))))).End()));
}, 1, "", true)), "join", ref _ic[294], ((V)("L")));
fac_1735 = new JsStrBuf("");
Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1803, int _argc1796, V i_1802, V _a1799, V _a1800, V _a1801, V[] _rest1797) => {
double a_1804 = 0;
a_1804 = (((-PI_25) / 2D) + (((ToNum(i_1802) * 2D) * PI_25) / 5D));
InvokeC(Arr(Arr(GetIdx(V_1731, (ToNum(Add(i_1802, ((V)(4D)))) % 5D)), ((V)((a_1804 - 0.32)))), Arr(GetK(V_1731, i_1802), ((V)((a_1804 + 0.32))))), "forEach", ref _ic[295], Fn((V _arrowThis1816, int _argc1805, V _a1807, V _a1808, V _a1809, V _a1810, V[] _rest1806) => {
double l_1817 = 0;
V col_1818 = default;
V v_1813 = default;
V m_1815 = default;
{ V _t1811 = ListOf(_a1807);
{ V _t1812 = GetIdx(_t1811, 0D);
v_1813 = _t1812; }
{ V _t1814 = GetIdx(_t1811, 1D);
m_1815 = _t1814; }
}
l_1817 = (0.5 - (0.5 * ((FdLibm.Cos(ToNum(m_1815)) * 0.6) + (FdLibm.Sin(ToNum(m_1815)) * 0.8))));
col_1818 = Call(mix_22, V.Undef, ((V)("#b8801a")), ((V)("#fff3b0")), ((V)(l_1817)));
fac_1735.S("<path d=\"M").V(Call(pt_1732, V.Undef, q_1726)).S("L").V(Call(pt_1732, V.Undef, GetK(T_1730, i_1802))).S("L").V(Call(pt_1732, V.Undef, v_1813)).S("Z\" fill=\"").V(col_1818).S("\"/>");
return default;
}, 1, "", true));
return default;
}, 1, "", true));
stem_1736 = InvokeC(c_1724, "p", ref _ic[296], ((V)(TX_59)), ((V)(39.6)), ((V)(0D)));
o0_1737 = InvokeC(c_1724, "p", ref _ic[297], ((V)(0D)), ((V)(0D)), ((V)(0D)));
e1_1738 = InvokeC(c_1724, "p", ref _ic[298], ((V)(1D)), ((V)(0D)), ((V)(0D)));
sT_1739 = ((-(ToNum(GetIdx(e1_1738, 1D)) - ToNum(GetIdx(o0_1737, 1D)))) / (ToNum(k_1727) * ToNum(GetC(X_9, "SA", ref _ic[299]))));
hd_1740 = Fn((V _arrowThis1826, int _argc1819, V sg_1825, V _a1822, V _a1823, V _a1824, V[] _rest1820) => {
V P_1827 = default;
JsStrBuf d_1828 = null;
P_1827 = InvokeC(Arr(Arr(((V)(8.2)), ((V)(28.4))), Arr(((V)(12.6)), ((V)(29.6))), Arr(((V)(15D)), ((V)(26.2))), Arr(((V)(13.4)), ((V)(21.2))), Arr(((V)(7.4)), ((V)(18.6)))), "map", ref _ic[301], Fn((V _arrowThis1840, int _argc1829, V _a1831, V _a1832, V _a1833, V _a1834, V[] _rest1830) => {
V x_1837 = default;
V y_1839 = default;
{ V _t1835 = ListOf(_a1831);
{ V _t1836 = GetIdx(_t1835, 0D);
x_1837 = _t1836; }
{ V _t1838 = GetIdx(_t1835, 1D);
y_1839 = _t1838; }
}
return InvokeC(c_1724, "p", ref _ic[300], ((V)((TX_59 + (ToNum(sg_1825) * ToNum(x_1837))))), y_1839, ((V)(0D)));
}, 1, "", true));
InvokeC(P_1827, "forEach", ref _ic[303], Fn((V _arrowThis1848, int _argc1841, V p_1847, V _a1844, V _a1845, V _a1846, V[] _rest1842) => {
return InvokeC(hb_1742, "push", ref _ic[302], p_1847);
}, 1, "", true));
d_1828 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(pt_1732, V.Undef, GetIdx(P_1827, 0D))).End());
{
double i_1849 = 0;
i_1849 = 0D;
while (true) {
if (!((i_1849 < (ToNum(GetC(P_1827, "length", ref _ic[304])) - 1D)))) break;
V a_1851 = default;
V b_1852 = default;
V e_1853 = default;
V f_1854 = default;
a_1851 = GetIdx(P_1827, Max(0D, (i_1849 - 1D)));
b_1852 = GetIdx(P_1827, i_1849);
e_1853 = GetIdx(P_1827, (i_1849 + 1D));
f_1854 = GetIdx(P_1827, Min((ToNum(GetC(P_1827, "length", ref _ic[305])) - 1D), (i_1849 + 2D)));
d_1828.S("C").V(Call(pt_1732, V.Undef, Arr(Add(GetIdx(b_1852, 0D), ((V)(((ToNum(GetIdx(e_1853, 0D)) - ToNum(GetIdx(a_1851, 0D))) / 6D)))), Add(GetIdx(b_1852, 1D), ((V)(((ToNum(GetIdx(e_1853, 1D)) - ToNum(GetIdx(a_1851, 1D))) / 6D))))))).S(" ").V(Call(pt_1732, V.Undef, Arr(((V)((ToNum(GetIdx(e_1853, 0D)) - ((ToNum(GetIdx(f_1854, 0D)) - ToNum(GetIdx(b_1852, 0D))) / 6D)))), ((V)((ToNum(GetIdx(e_1853, 1D)) - ((ToNum(GetIdx(f_1854, 1D)) - ToNum(GetIdx(b_1852, 1D))) / 6D))))))).S(" ").V(Call(pt_1732, V.Undef, e_1853));
i_1849++;
}
}
return ((V)(JsStrBuf.Begin().S("<g fill=\"none\" stroke-linecap=\"round\"><path d=\"").S(d_1828.Str).S("\" stroke=\"#7a5410\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((3.6 * ToNum(k_1727)))))).S("\"/><path d=\"").S(d_1828.Str).S("\" stroke=\"").V(GOLD_26).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.3 * ToNum(k_1727)))))).S("\"/><path d=\"").S(d_1828.Str).S("\" stroke=\"#fff3b0\" stroke-opacity=\"0.8\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1727)))))).S("\" transform=\"translate(").V(Call(f1_23, V.Undef, ((V)(((-0.4) * ToNum(k_1727)))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-0.5) * ToNum(k_1727)))))).S(")\"/></g>").End()));
return default;
}, 1, "", true);
nearR_1741 = (((-sT_1739) > 0D) ? V.True : V.False);
hb_1742 = Arr(Arr(((V)(((ToNum(GetIdx(q_1726, 0D)) - R1_1728) - (2D * ToNum(k_1727))))), ((V)(((ToNum(GetIdx(q_1726, 1D)) - R1_1728) - (3D * ToNum(k_1727)))))), Arr(Add(Add(GetIdx(q_1726, 0D), ((V)(R1_1728))), ((V)((4D * ToNum(k_1727))))), GetIdx(q_1726, 1D)));
hB_1743 = Call(hd_1740, V.Undef, ((V)((Truthy(nearR_1741) ? (-1D) : 1D))));
hF_1744 = Call(hd_1740, V.Undef, ((V)((Truthy(nearR_1741) ? 1D : (-1D)))));
bb_1745 = Arr(((V)((ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(InvokeC(hb_1742, "map", ref _ic[306], Fn((V _arrowThis1862, int _argc1855, V p_1861, V _a1858, V _a1859, V _a1860, V[] _rest1856) => {
return GetIdx(p_1861, 0D);
}, 1, "", true))).V)) - (3D * ToNum(k_1727))))), ((V)((ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(InvokeC(hb_1742, "map", ref _ic[307], Fn((V _arrowThis1870, int _argc1863, V p_1869, V _a1866, V _a1867, V _a1868, V[] _rest1864) => {
return GetIdx(p_1869, 1D);
}, 1, "", true))).V)) - (3D * ToNum(k_1727))))), Add(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(InvokeC(hb_1742, "map", ref _ic[308], Fn((V _arrowThis1878, int _argc1871, V p_1877, V _a1874, V _a1875, V _a1876, V[] _rest1872) => {
return GetIdx(p_1877, 0D);
}, 1, "", true))).V), ((V)((3D * ToNum(k_1727))))), Add(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(InvokeC(hb_1742, "map", ref _ic[309], Fn((V _arrowThis1886, int _argc1879, V p_1885, V _a1882, V _a1883, V _a1884, V[] _rest1880) => {
return GetIdx(p_1885, 1D);
}, 1, "", true))).V), ((V)((3D * ToNum(k_1727))))));
cT_1746 = ((ToNum(GetIdx(e1_1738, 0D)) - ToNum(GetIdx(o0_1737, 0D))) / ToNum(k_1727));
ac_1747 = FdLibm.Atan2(cT_1746, (-sT_1739));
N2_1748 = 24D;
ON_1749 = Fn((V _arrowThis1896, int _argc1887, V a_1893, V y_1894, V r_1895, V _a1892, V[] _rest1888) => {
return InvokeC(c_1724, "p", ref _ic[310], ((V)((TX_59 + (FdLibm.Cos(ToNum(a_1893)) * ToNum(r_1895))))), y_1894, ((V)((FdLibm.Sin(ToNum(a_1893)) * ToNum(r_1895)))));
}, 3, "", true);
top_1750 = Call(rep_48, V.Undef, ((V)((N2_1748 + 1D))), Fn((V _arrowThis1904, int _argc1897, V i_1903, V _a1900, V _a1901, V _a1902, V[] _rest1898) => {
return Call(ON_1749, V.Undef, ((V)(((ac_1747 - (PI_25 / 2D)) + ((ToNum(i_1903) * PI_25) / N2_1748)))), ((V)(27D)), ((V)(8.9)));
}, 1, "", true));
bot_1751 = Call(rep_48, V.Undef, ((V)((N2_1748 + 1D))), Fn((V _arrowThis1912, int _argc1905, V i_1911, V _a1908, V _a1909, V _a1910, V[] _rest1906) => {
return Call(ON_1749, V.Undef, ((V)(((ac_1747 + (PI_25 / 2D)) - ((ToNum(i_1911) * PI_25) / N2_1748)))), ((V)(23.6)), ((V)(8.1)));
}, 1, "", true));
holes_1752 = new JsStrBuf("");
Call(rep_48, V.Undef, ((V)(13D)), Fn((V _arrowThis1920, int _argc1913, V i_1919, V _a1916, V _a1917, V _a1918, V[] _rest1914) => {
double a_1921 = 0;
double w_1922 = 0;
a_1921 = ((ac_1747 - (PI_25 / 2D)) + ((ToNum(Add(i_1919, ((V)(0.5)))) * PI_25) / 13D));
w_1922 = FdLibm.Cos((a_1921 - ac_1747));
if ((w_1922 < 0.25)) {
return default;
}
InvokeC(Arr(Arr(((V)(24.4)), ((V)(8.3))), Arr(((V)(26.2)), ((V)(8.75)))), "forEach", ref _ic[311], Fn((V _arrowThis1934, int _argc1923, V _a1925, V _a1926, V _a1927, V _a1928, V[] _rest1924) => {
Tup p_1935 = default;
V y_1931 = default;
V r_1933 = default;
{ V _t1929 = ListOf(_a1925);
{ V _t1930 = GetIdx(_t1929, 0D);
y_1931 = _t1930; }
{ V _t1932 = GetIdx(_t1929, 1D);
r_1933 = _t1932; }
}
p_1935 = CallT(ON_1749, V.Undef, ((V)(a_1921)), y_1931, r_1933);
holes_1752.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(p_1935.Get(0)) - ((0.45 * ToNum(k_1727)) * w_1922)))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(p_1935.Get(1)) - (0.35 * ToNum(k_1727))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)(((0.9 * ToNum(k_1727)) * w_1922))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1727)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((0.15 * ToNum(k_1727)))))).S("\" fill=\"#f4efe2\"/>");
return default;
}, 1, "", true));
return default;
}, 1, "", true));
band_1753 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(InvokeC(top_1750, "concat", ref _ic[312], bot_1751), "map", ref _ic[313], pt_1732), "join", ref _ic[314], ((V)("L")))).S("Z\" fill=\"#2b2a30\" stroke=\"#121116\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_1727)))))).S("\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(top_1750, "map", ref _ic[315], pt_1732), "join", ref _ic[316], ((V)("L")))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.25\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(k_1727)))))).S("\" transform=\"translate(0 ").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1727)))))).S(")\"/>").S(holes_1752.Str).End()));
return NewObj(3).Put("bb", bb_1745).Put("back", hB_1743).Put("front", ((V)(JsStrBuf.Begin().V(Add(band_1753, hF_1744)).S("<path d=\"M").V(Call(pt_1732, V.Undef, stem_1736)).S("L").V(Call(pt_1732, V.Undef, Arr(GetIdx(q_1726, 0D), Add(GetIdx(q_1726, 1D), ((V)((R2_1729 * 0.6))))))).S("\" stroke=\"#b8801a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(k_1727)))))).S("\"/><path d=\"M").V(back_1734).S("Z\" fill=\"#7a5410\" stroke=\"#5e400a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(k_1727)))))).S("\" stroke-linejoin=\"round\"/>").S(fac_1735.Str).S("<path d=\"M").V(outl_1733).S("Z\" fill=\"none\" stroke=\"#7a5410\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * ToNum(k_1727)))))).S("\" stroke-linejoin=\"round\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_1726, 0D)) - (1.4 * ToNum(k_1727))))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_1726, 1D)) - (1.6 * ToNum(k_1727))))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(k_1727)))))).S("\" fill=\"#ffffff\" opacity=\"0.85\"/>").V(InvokeC(Call(rep_48, V.Undef, ((V)(5D)), Fn((V _arrowThis1943, int _argc1936, V i_1942, V _a1939, V _a1940, V _a1941, V[] _rest1937) => {
return Call(spark_53, V.Undef, c_1724, Add(((V)(TX_59)), GetK(Arr(((V)((-11D))), ((V)(10D)), ((V)((-13D))), ((V)(13D)), ((V)(2D))), i_1942)), GetK(Arr(((V)(50D)), ((V)(44D)), ((V)(27D)), ((V)(20D)), ((V)(56D))), i_1942), ((V)(0D)), ((V)(0.6)), ((V)(((-ToNum(i_1942)) * 0.38))), ((V)("#fff6c8")));
}, 1, "", true)), "join", ref _ic[317], ((V)("")))).End()))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(N_24, "mascot17", Fn((V _arrowThis1951, int _argc1944, V S_1950, V _a1947, V _a1948, V _a1949, V[] _rest1945) => {
return NewObj(5).Put("w", ((V)(36D))).Put("d", ((V)(36D))).Put("small", ((V)(1D))).Put("build", Fn((V _arrowThis1958, int _argc1952, V _a1954, V _a1955, V _a1956, V _a1957, V[] _rest1953) => {
V o_1959 = default;
o_1959 = Arr();
InvokeC(o_1959, "push", ref _ic[318], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(4D)), ((V)("#2c2e36")), Call(M__42, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.86))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(5D)), ((V)(0.5)), ((V)("#7ff0ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(8.4)), ((V)(8.4)), ((V)(0.6)), ((V)(0.3)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_47, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)));
Call(rep_48, V.Undef, ((V)(3D)), Fn((V _arrowThis1967, int _argc1960, V i_1966, V _a1963, V _a1964, V _a1965, V[] _rest1961) => {
return InvokeC(o_1959, "push", ref _ic[319], Call(box_12, V.Undef, ((V)(((-3D) + (ToNum(i_1966) * 3D)))), ((V)(1.6)), ((V)(9.7)), ((V)(1.6)), ((V)(0.9)), ((V)(0.3)), GetK(Arr(((V)("#7dff9e")), ((V)("#7ff0ff")), ((V)("#ff6fae"))), i_1966), Call(em_47, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
return o_1959;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis1975, int _argc1968, V c_1974, V _a1971, V _a1972, V _a1973, V[] _rest1969) => {
V k_1976 = default;
V b_1977 = default;
V q_1978 = default;
V u_1979 = default;
V body_1980 = default;
V arm_1981 = default;
k_1976 = GetC(c_1974, "k", ref _ic[320]);
b_1977 = InvokeC(c_1974, "p", ref _ic[321], ((V)(0D)), ((V)(4.6)), ((V)(0D)));
q_1978 = InvokeC(c_1974, "p", ref _ic[322], ((V)(0D)), ((V)(22D)), ((V)(0D)));
u_1979 = k_1976;
body_1980 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"2\" rx=\"").V(Call(f1_23, V.Undef, ((V)((7D * ToNum(u_1979)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.4 * ToNum(u_1979)))))).S("\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-4.6) * ToNum(u_1979)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-4D) * ToNum(u_1979)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_1979)))))).S("\"/><circle cx=\"").V(Call(f1_23, V.Undef, ((V)((4.6 * ToNum(u_1979)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-4D) * ToNum(u_1979)))))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_1979)))))).S("\"/>").End()));
arm_1981 = ((V)(JsStrBuf.Begin().S("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0 ").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(u_1979)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_1979)))))).S(";-40 ").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(u_1979)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_1979)))))).S(";0 ").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(u_1979)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_1979)))))).S("\" dur=\"1.2s\" repeatCount=\"indefinite\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)((8.6 * ToNum(u_1979)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(u_1979)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(u_1979)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_1979)))))).S("\"/></g>").End()));
return NewObj(1).Put("front", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"p17mb\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0\"/></linearGradient><pattern id=\"p17ms\" width=\"4\" height=\"1.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"0.6\" fill=\"#ffffff\" opacity=\"0.4\"/></pattern></defs>").S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(b_1977, 0D)) - (4D * ToNum(k_1976))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(b_1977, 1D))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_1978, 0D)) - (11D * ToNum(k_1976))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetIdx(q_1978, 1D)) - (10D * ToNum(k_1976))))))).S("H").V(Call(f1_23, V.Undef, Add(GetIdx(q_1978, 0D), ((V)((11D * ToNum(k_1976))))))).S("L").V(Call(f1_23, V.Undef, Add(GetIdx(b_1977, 0D), ((V)((4D * ToNum(k_1976))))))).S(" ").V(Call(f1_23, V.Undef, GetIdx(b_1977, 1D))).S("Z\" fill=\"url(#p17mb)\">").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.7;0.95;0.6")), ((V)(2.2)))).S("</path>").S("<g transform=\"translate(").V(Call(P2_49, V.Undef, q_1978)).S(")\"><g>").S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-1.6) * ToNum(k_1976)))))).S(";0 0\" dur=\"2s\" repeatCount=\"indefinite\"/>").V(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.9;0.95;0.55;0.95;0.9")), ((V)(1.9)))).S("<g fill=\"#8ff6ff\" fill-opacity=\"0.55\" stroke=\"#dffcff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.45 * ToNum(u_1979)))))).S("\">").V(body_1980).V(arm_1981).S("</g><g fill=\"url(#p17ms)\">").V(body_1980).S("</g>").S("<g fill=\"#0d3a4a\"><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-2.4) * ToNum(u_1979)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_1979)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_1979)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(u_1979)))))).S("\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_1979)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_1979)))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_1979)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(u_1979)))))).S("\"/></g><path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-1.4) * ToNum(u_1979)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3.6 * ToNum(u_1979)))))).S("Q0 ").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(u_1979)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(u_1979)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3.6 * ToNum(u_1979)))))).S("\" stroke=\"#0d3a4a\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(u_1979)))))).S("\" fill=\"none\" stroke-linecap=\"round\"/></g></g>").End()))).V;
return default;
}, 1, "fx", true)).V;
}, 1, "", true));
Set(RD_8, "SET17", NewObj(19).Put("MOV-003", NewObj(2).Put("spec", ((V)("crate17"))).Put("note", ((V)("Two blue milk crates turned upside down with a crooked plywood board on top. A pizza box, a can of soda and a crumpled napkin sit on it."))).V).Put("MOV-023", NewObj(2).Put("spec", ((V)("lift17"))).Put("note", ((V)("A white coffee table whose oak top lifts up and back toward the sofa on chrome scissor arms, opening a storage well packed with movies. A bowl of chips, a soda and the remote wait on the raised top."))).V).Put("MOV-043", NewObj(2).Put("spec", ((V)("glass17"))).Put("note", ((V)("A black steel table with a smoked glass top and a glass shelf underneath holding movie cases and a game controller. A candy bowl, a little plant and two coasters on top."))).V).Put("MOV-063", NewObj(3).Put("spec", ((V)("fridgeT17"))).Put("live", ((V)("Chilled"))).Put("note", ((V)("A charcoal coffee table with two lit glass fridge drawers full of cold cans (a little cold mist drifts out), a wireless charging pad with a phone that pulses, and a bowl of popcorn."))).V).Put("MOV-083", NewObj(3).Put("spec", ((V)("holoT17"))).Put("live", ((V)("Hologram"))).Put("note", ((V)("A round white table on a glowing pedestal, with touch lights round the glass top and a spinning film-reel hologram beaming up from the middle."))).V).Put("MOV-007", NewObj(2).Put("spec", ((V)("tray17"))).Put("note", ((V)("A mustard folding TV tray with flower prints on gold legs, holding a TV dinner: mashed potato, peas, nuggets and a fork."))).V).Put("MOV-047", NewObj(2).Put("spec", ((V)("ctable17"))).Put("note", ((V)("A brass C-shaped side table that slides under the sofa, with a round walnut top, a cola on ice and a bowl of popcorn."))).V).Put("MOV-067", NewObj(3).Put("spec", ((V)("marbleT17"))).Put("live", ((V)("Chilled coaster"))).Put("note", ((V)("A white marble table on a fluted gold pedestal. Its blue glowing coaster keeps a frosty soda with ice and lemon ice-cold, with little puffs of cold rising."))).V).Put("MOV-087", NewObj(3).Put("spec", ((V)("bot17"))).Put("live", ((V)("Rolls around"))).Put("note", ((V)("A round little robot butler on glowing wheels. It blinks, flashes its antenna and carries a tray with a soda and popcorn."))).V).Put("MOV-017", NewObj(2).Put("spec", ((V)("brick17"))).Put("note", ((V)("Grey cinder blocks and pine boards stacked into a shelf, full of VHS tapes (one has tipped over), a plant in a tin can, a SQUISH tape box and an old tape player."))).V).Put("MOV-037", NewObj(2).Put("spec", ((V)("dvd17"))).Put("note", ((V)("A tall wire tower with four round racks of colourful DVDs all the way round, topped with a red knob."))).V).Put("MOV-057", NewObj(2).Put("spec", ((V)("console17"))).Put("note", ((V)("A low walnut media console on splayed legs, with slatted doors, two drawers with brass pulls, and a plant, a record and a stack of movies on top."))).V).Put("MOV-077", NewObj(3).Put("spec", ((V)("vault17"))).Put("live", ((V)("Glass glare"))).Put("note", ((V)("A tall black cabinet with glass doors and lit glass shelves full of shiny metal movie cases, gold handles and a glowing keypad lock."))).V).Put("MOV-097", NewObj(3).Put("spec", ((V)("holoLib17"))).Put("live", ((V)("Orbiting covers"))).Put("note", ((V)("A white pedestal that beams up a hologram library: two rings of glowing movie covers orbit round it and a play button spins on top."))).V).Put("MOV-008", NewObj(2).Put("spec", ((V)("candy17"))).Put("note", ((V)("An open box of colourful candy with its lid flipped up (a few pieces spilled) and a pair of red-and-blue 3D glasses."))).V).Put("MOV-028", NewObj(2).Put("spec", ((V)("pop17"))).Put("note", ((V)("A red-and-white striped bucket overflowing with buttery popcorn, with a few pieces dropped and two ticket stubs."))).V).Put("MOV-048", NewObj(3).Put("spec", ((V)("director17"))).Put("live", ((V)("Clapping"))).Put("note", ((V)("A movie clapperboard (SCENE 1, TAKE 3) that keeps snapping shut with a clap, next to a red director megaphone."))).V).Put("MOV-068", NewObj(3).Put("spec", ((V)("trophy17"))).Put("live", ((V)("Sparkles"))).Put("note", ((V)("A shiny gold award cup with curly handles, a film-strip band and a bevelled gold star on its lid, on a black base with a gold plate, next to a crystal decanter and a glass."))).V).Put("MOV-088", NewObj(3).Put("spec", ((V)("mascot17"))).Put("live", ((V)("Hologram"))).Put("note", ((V)("A little projector puck that beams up a waving hologram buddy."))).V).V);
edit16_61 = GetC(RD_8, "edit", ref _ic[323]);
Set(RD_8, "edit", Fn((V _arrowThis1989, int _argc1982, V rows_1988, V _a1985, V _a1986, V _a1987, V[] _rest1983) => {
return InvokeC(Call(edit16_61, V.Undef, rows_1988), "map", ref _ic[328], Fn((V _arrowThis1997, int _argc1990, V r_1996, V _a1993, V _a1994, V _a1995, V[] _rest1991) => {
return (Truthy(GetK(GetC(RD_8, "SET17", ref _ic[326]), GetC(r_1996, "id", ref _ic[327]))) ? Object_assign(NewObj(0).V, r_1996, GetK(GetC(RD_8, "SET17", ref _ic[324]), GetC(r_1996, "id", ref _ic[325]))) : r_1996);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "PLUS17", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
