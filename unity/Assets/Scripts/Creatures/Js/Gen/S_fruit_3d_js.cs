// fruit-3d.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_fruit_3d_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // A (fruit-3d.js:209), called directly
        static double H1742(double u_1737) { return (((40D + (62D * u_1737)) * System.Math.PI) / 180D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^url\\(#l", "");
_ic = NewIC(403);
_mc = NewMC(191);
_sh = new Shape[80];
_ln = new string[][] {
new string[] { "O", "yT", "yB", "rT", "cx", "kz", "zAt", "at", "fOf", "rmax" },
new string[] { "c", "s", "cx", "cy", "up" },
new string[] { "e", "L", "c", "op", "dA", "line" },
new string[] { "fill", "opacity" },
new string[] { "e", "L" },
new string[] { "f", "y", "p", "k" },
new string[] { "b", "tp", "L" },
new string[] { "G", "L", "o" },
new string[] { "R", "cfg", "rT", "zAt", "rx", "ya", "yb", "zE" },
new string[] { "fill", "opacity" },
new string[] { "P", "r", "e" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "P", "e" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "e" },
new string[] { "length" },
new string[] { "fill" },
new string[] { "a", "id", "e" },
new string[] { "R", "up" },
new string[] { "id", "e", "z" },
new string[] { "ax", "ay", "curl" },
new string[] { "fy", "shine", "rx", "top" },
new string[] { "pred", "drop" },
new string[] { "n", "c", "op", "r", "min", "seed" },
new string[] { "ax", "ay", "curl" },
new string[] { "fy", "shine", "rx", "dc", "face", "spk", "top" },
new string[] { "pred", "copies" },
new string[] { "n", "c", "op", "r", "min", "seed" },
new string[] { "ax", "ay", "curl" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fy", "shine", "rx", "dc", "hide", "face", "spk", "top", "extra" },
new string[] { "fill" },
new string[] { "y", "R", "r0", "w", "up", "spin", "mid" },
new string[] { "id", "e" },
new string[] { "length" },
new string[] { "fy", "shine", "rx", "fix", "extra" },
new string[] { "pred" },
new string[] { "n", "c", "op", "w", "min", "seed" },
new string[] { "sq", "bend", "lean", "tilt" },
new string[] { "fy", "shine", "rx", "dc", "hide", "face", "fib", "extra" },
new string[] { "pred", "copies" },
new string[] { "n", "c", "op", "r", "min", "seed" },
new string[] { "ax", "ay", "curl" },
new string[] { "fy", "shine", "rx", "dc", "hide", "face", "spk", "top" },
new string[] { "pred", "drop" },
new string[] { "F", "y0", "y1", "c", "op", "w" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "length" },
new string[] { "y", "R", "r0", "w", "up", "spin", "mid", "dip" },
new string[] { "id", "e" },
new string[] { "id", "e" },
new string[] { "id", "e" },
new string[] { "fy", "shine", "rx", "dc", "ridge", "extra" },
new string[] { "pred", "copies" },
new string[] { "n", "c", "op", "r", "min", "seed" },
new string[] { "ax", "ay", "curl" },
new string[] { "fy", "shine", "rx", "kz", "cx", "dc", "hide", "face", "spk", "top" },
new string[] { "pred", "drop" },
new string[] { "f", "y", "s" },
new string[] { "fill", "d" },
new string[] { "fill" },
new string[] { "c", "z", "s" },
new string[] { "id", "e" },
new string[] { "y", "R", "r0", "w", "up", "spin", "mid" },
new string[] { "fy", "shine", "rx", "dc", "extra" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "KZ", "rd", "sk", "skC", "tip", "rx", "ya", "yb", "rT", "zAt", "zE" },
new string[] { "c", "N", "T", "w" },
new string[] { "c", "V", "A" },
new string[] { "pred" },
new string[] { "n", "c", "op", "r", "min", "seed" },
new string[] { "ax", "ay", "curl" },
new string[] { "e", "op" },
new string[] { "fill", "opacity" },
new string[] { "fy", "shine", "rx", "dc", "fix", "hide", "face", "spk", "top", "extra" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc1233 = _mc;
IC[] _ic61 = _ic;
V SN_8 = default;
V M_9 = default;
V el_10 = default;
V pt_11 = default;
V polyD_12 = default;
V polyW_13 = default;
V circD_14 = default;
V runs_15 = default;
V clamp_16 = default;
V SM_17 = default;
V r2_18 = default;
V rnd_19 = default;
V subs_20 = default;
V decD_21 = default;
double TAU_22 = 0;
V SA_23 = default;
V REV_24 = default;
V SIL_25 = default;
V PEL_26 = default;
V fade_27 = default;
V ROLLF_28 = default;
V DECS_29 = default;
V decDraw_30 = default;
V FIX_31 = default;
V fixDraw_32 = default;
V SHINE_33 = default;
V SCAT_34 = default;
V faceAvoid_35 = default;
V dotsDraw_36 = default;
V fibDraw_37 = default;
V ridgeDraw_38 = default;
V TOPS_39 = default;
V topDraw_40 = default;
V FRUIT_41 = default;
V isTag_42 = default;
V SEPALS_43 = default;
V sepalDraw_44 = default;
double NTF_45 = 0;
V NC_46 = default;
V NW_47 = default;
V NT_48 = default;
V inDc_49 = default;
if (_self1.IsNullish) _self1 = GlobalV;
inDc_49 = Fn((V _self50, int _argc51, V q_57, V _a54, V _a55, V _a56, V[] _rest52) => {
MC[] _mc59 = _mc;
IC[] _ic58 = _ic;
if (_self50.IsNullish) _self50 = GlobalV;
return (!(!(Truthy((GetC(GetC(q_57, "e", ref _ic58[0]), "closest", ref _ic58[1]) is var _t60 && !Truthy(_t60) ? _t60 : InvokeC(GetC(q_57, "e", ref _ic58[2]), "closest", ref _mc59[0], ((V)("[data-k=\"dc\"]"))))))) ? V.True : V.False);
return default;
}, 1, "inDc", false);
SN_8 = GetC(GV("window", ref _ic61[3]), "SN3D", ref _ic61[4]);
if (Truthy(((!(Truthy(SN_8)) ? V.True : V.False) is var _t62 && Truthy(_t62) ? _t62 : GetC(SN_8, "FRUIT", ref _ic61[5])))) {
return default;
}
SetC(SN_8, "FRUIT", ((V)(1D)), ref _ic61[6]);
M_9 = GetC(SN_8, "MODELS", ref _ic61[7]);
{ V _t63 = GetC(SN_8, "h", ref _ic61[8]);
if (_t63.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t63));
{ V _t64 = Get(_t63, "el");
el_10 = _t64; }
{ V _t65 = Get(_t63, "pt");
pt_11 = _t65; }
{ V _t66 = Get(_t63, "polyD");
polyD_12 = _t66; }
{ V _t67 = Get(_t63, "polyW");
polyW_13 = _t67; }
{ V _t68 = Get(_t63, "circD");
circD_14 = _t68; }
{ V _t69 = Get(_t63, "runs");
runs_15 = _t69; }
{ V _t70 = Get(_t63, "clamp");
clamp_16 = _t70; }
{ V _t71 = Get(_t63, "SM");
SM_17 = _t71; }
{ V _t72 = Get(_t63, "r2");
r2_18 = _t72; }
{ V _t73 = Get(_t63, "rnd");
rnd_19 = _t73; }
{ V _t74 = Get(_t63, "subs");
subs_20 = _t74; }
{ V _t75 = Get(_t63, "decD");
decD_21 = _t75; } }
TAU_22 = (System.Math.PI * 2D);
SA_23 = Fn((V _arrowThis85, int _argc76, V e_82, V k_83, V v_84, V _a81, V[] _rest77) => {
MC[] _mc86 = _mc;
if (!SEq(GetK(e_82, ((V)(JsStrBuf.Begin().S("_").V(k_83).End()))), v_84)) {
SetK(e_82, ((V)(JsStrBuf.Begin().S("_").V(k_83).End())), v_84);
InvokeC(e_82, "setAttribute", ref _mc86[1], k_83, v_84);
}
return default;
}, 3, "", true);
REV_24 = Fn((V _arrowThis95, int _argc87, V S_93, V o_94, V _a91, V _a92, V[] _rest88) => {
MC[] _mc114 = _mc;
IC[] _ic112 = _ic;
V O_96 = default;
V yT_97 = default;
V yB_98 = default;
V ext_99 = default;
double N_100 = 0;
V RR_101 = default;
V CX_102 = default;
V look_103 = default;
V kz_104 = default;
V cx_105 = default;
V rT_106 = default;
V dr_107 = default;
V rmax_108 = default;
V zAt_109 = default;
V at_110 = default;
V fOf_111 = default;
O_96 = InvokeC(S_93, "outline", ref _mc114[2], GetC(S_93, "sk", ref _ic112[9]), (GetC(o_94, "n", ref _ic112[10]) is var _t113 && Truthy(_t113) ? _t113 : ((V)(96D))));
yT_97 = ((V)(1000000000D));
yB_98 = ((V)((-1000000000D)));
InvokeC(O_96, "forEach", ref _mc114[3], Fn((V _arrowThis122, int _argc115, V p_121, V _a118, V _a119, V _a120, V[] _rest116) => {
if (Lt(GetI(p_121, 1), yT_97)) {
yT_97 = GetI(p_121, 1);
}
if (Gt(GetI(p_121, 1), yB_98)) {
yB_98 = GetI(p_121, 1);
}
return default;
}, 1, "", true));
ext_99 = FnTup((V _arrowThis130, int _argc123, V y_129, V _a126, V _a127, V _a128, V[] _rest124) => {
V lo_131 = default;
V hi_132 = default;
lo_131 = ((V)(1000000000D));
hi_132 = ((V)((-1000000000D)));
{
double i_133 = 0;
i_133 = 0D;
while (true) {
if (!(Lt(((V)(i_133)), GetLen(O_96)))) break;
V a_135 = default;
V b_136 = default;
a_135 = GetIdx(O_96, i_133);
b_136 = GetIdx(O_96, ((i_133 + 1D) % ToNum(GetLen(O_96))));
if (((((ToNum(GetI(a_135, 1)) - ToNum(y_129)) * (ToNum(GetI(b_136, 1)) - ToNum(y_129))) <= 0D) && !SEq(GetI(a_135, 1), GetI(b_136, 1)))) {
V x_137 = default;
x_137 = Add(GetI(a_135, 0), ((V)((((ToNum(GetI(b_136, 0)) - ToNum(GetI(a_135, 0))) * (ToNum(y_129) - ToNum(GetI(a_135, 1)))) / (ToNum(GetI(b_136, 1)) - ToNum(GetI(a_135, 1)))))));
if (Lt(x_137, lo_131)) {
lo_131 = x_137;
}
if (Gt(x_137, hi_132)) {
hi_132 = x_137;
}
}
i_133++;
}
}
return (Lt(hi_132, lo_131) ? new Tup(((V)(50D)), ((V)(50D))) : new Tup(lo_131, hi_132));
return default;
}, 1, "", true);
N_100 = System.Math.Ceiling(((ToNum(yB_98) - ToNum(yT_97)) / 0.5));
RR_101 = Arr();
CX_102 = Arr();
{
double i_138 = 0;
i_138 = 0D;
while (true) {
if (!((i_138 <= N_100))) break;
Tup e_140 = default;
e_140 = CallT(ext_99, V.Undef, ((V)(Min(ToNum(yB_98), ToNum(Add(yT_97, ((V)((i_138 * 0.5)))))))));
PushC(RR_101, ref _mc114[4], ((V)(((ToNum(e_140.Get(1)) - ToNum(e_140.Get(0))) / 2D))));
PushC(CX_102, ref _mc114[5], ((V)((ToNum(Add(e_140.Get(0), e_140.Get(1))) / 2D))));
i_138++;
}
}
look_103 = Fn((V _arrowThis149, int _argc141, V A_147, V y_148, V _a145, V _a146, V[] _rest142) => {
V u_150 = default;
double i_151 = 0;
double f_152 = 0;
u_150 = Call(clamp_16, V.Undef, ((V)(((ToNum(y_148) - ToNum(yT_97)) / 0.5))), ((V)(0D)), ((V)(N_100)));
i_151 = Min((N_100 - 1D), System.Math.Floor(ToNum(u_150)));
f_152 = (ToNum(u_150) - i_151);
return Add(GetIdx(A_147, i_151), ((V)(((ToNum(GetIdx(A_147, (i_151 + 1D))) - ToNum(GetIdx(A_147, i_151))) * f_152))));
return default;
}, 2, "", true);
kz_104 = (GetC(o_94, "kz", ref _ic112[11]) is var _t153 && Truthy(_t153) ? _t153 : ((V)(1D)));
cx_105 = (SEqS(GetC(o_94, "cx", ref _ic112[13]), "mid") ? Fn((V _arrowThis161, int _argc154, V y_160, V _a157, V _a158, V _a159, V[] _rest155) => {
return Call(look_103, V.Undef, CX_102, y_160);
}, 1, "", true) : Fn((V _arrowThis168, int _argc162, V _a164, V _a165, V _a166, V _a167, V[] _rest163) => {
IC[] _ic169 = _ic;
return (GetC(o_94, "cx", ref _ic169[12]) is var _t170 && Truthy(_t170) ? _t170 : ((V)(50D)));
}, 0, "", true));
rT_106 = Fn((V _arrowThis178, int _argc171, V y_177, V _a174, V _a175, V _a176, V[] _rest172) => {
return Call(look_103, V.Undef, RR_101, y_177);
}, 1, "", true);
dr_107 = Fn((V _arrowThis186, int _argc179, V y_185, V _a182, V _a183, V _a184, V[] _rest180) => {
return ((V)((ToNum(Call(rT_106, V.Undef, Add(y_185, ((V)(0.5))))) - ToNum(Call(rT_106, V.Undef, ((V)((ToNum(y_185) - 0.5))))))));
}, 1, "", true);
rmax_108 = ((V)(0D));
InvokeC(RR_101, "forEach", ref _mc114[6], Fn((V _arrowThis194, int _argc187, V r_193, V _a190, V _a191, V _a192, V[] _rest188) => {
if (Gt(r_193, rmax_108)) {
rmax_108 = r_193;
}
return default;
}, 1, "", true));
zAt_109 = Fn((V _arrowThis203, int _argc195, V x_201, V y_202, V _a199, V _a200, V[] _rest196) => {
V r_204 = default;
double d_205 = 0;
r_204 = Call(rT_106, V.Undef, y_202);
d_205 = (ToNum(x_201) - ToNum(Call(cx_105, V.Undef, y_202)));
return ((V)((((d_205 * d_205) < (ToNum(r_204) * ToNum(r_204))) ? (ToNum(kz_104) * System.Math.Sqrt(((ToNum(r_204) * ToNum(r_204)) - (d_205 * d_205)))) : 0D)));
return default;
}, 2, "", true);
at_110 = Fn((V _arrowThis215, int _argc206, V f_212, V y_213, V lift_214, V _a211, V[] _rest207) => {
V r_216 = default;
double s_217 = 0;
double c_218 = 0;
double nx_219 = 0;
double nz_220 = 0;
double ny_221 = 0;
V L_222 = default;
r_216 = Add(Call(rT_106, V.Undef, y_213), (lift_214 is var _t223 && Truthy(_t223) ? _t223 : ((V)(0D))));
s_217 = FdLibm.Sin(ToNum(f_212));
c_218 = FdLibm.Cos(ToNum(f_212));
nx_219 = s_217;
nz_220 = (c_218 / ToNum(kz_104));
ny_221 = (-ToNum(Call(dr_107, V.Undef, y_213)));
L_222 = (((V)(Hypot(nx_219, ny_221, nz_220))) is var _t224 && Truthy(_t224) ? _t224 : ((V)(1D)));
return Arr(Add(Call(cx_105, V.Undef, y_213), ((V)((ToNum(r_216) * s_217)))), y_213, ((V)(((ToNum(kz_104) * ToNum(r_216)) * c_218))), ((V)((nx_219 / ToNum(L_222)))), ((V)((ny_221 / ToNum(L_222)))), ((V)((nz_220 / ToNum(L_222)))));
return default;
}, 3, "", true);
fOf_111 = Fn((V _arrowThis233, int _argc225, V x_231, V y_232, V _a229, V _a230, V[] _rest226) => {
V r_234 = default;
r_234 = Call(rT_106, V.Undef, y_232);
return ((V)(FdLibm.Asin(ToNum(Call(clamp_16, V.Undef, ((V)(((ToNum(x_231) - ToNum(Call(cx_105, V.Undef, y_232))) / ToNum((r_234 is var _t235 && Truthy(_t235) ? _t235 : ((V)(1D))))))), ((V)((-1D))), ((V)(1D)))))));
return default;
}, 2, "", true);
return Lit(ref _sh[0], _ln[0], O_96, yT_97, yB_98, rT_106, cx_105, kz_104, zAt_109, at_110, fOf_111, rmax_108);
return default;
}, 2, "", true);
SIL_25 = Fn((V _arrowThis244, int _argc236, V D_242, V R_243, V _a240, V _a241, V[] _rest237) => {
MC[] _mc270 = _mc;
IC[] _ic249 = _ic;
V P3_245 = default;
double n_246 = 0;
double st_247 = 0;
V G_248 = default;
P3_245 = GetC(D_242, "P3", ref _ic249[14]);
n_246 = Max(2D, System.Math.Ceiling(((ToNum(GetC(R_243, "yB", ref _ic249[15])) - ToNum(GetC(R_243, "yT", ref _ic249[16]))) / 2.5)));
st_247 = ((ToNum(GetC(R_243, "yB", ref _ic249[17])) - ToNum(GetC(R_243, "yT", ref _ic249[18]))) / n_246);
G_248 = Arr();
{
double i_250 = 0;
i_250 = 0D;
while (true) {
if (!((i_250 <= n_246))) break;
V y_252 = default;
V cx_253 = default;
Tup c_254 = default;
Tup e1_255 = default;
Tup e2_256 = default;
Tup a_257 = default;
double E1x_258 = 0;
double E1y_259 = 0;
double E2x_260 = 0;
double E2y_261 = 0;
double Ax_262 = 0;
double Ay_263 = 0;
V L_264 = default;
double nx_265 = 0;
double ny_266 = 0;
double an_267 = 0;
double ca_268 = 0;
double sa_269 = 0;
y_252 = Add(GetC(R_243, "yT", ref _ic249[19]), ((V)((i_250 * st_247))));
cx_253 = InvokeC(R_243, "cx", ref _mc270[7], y_252);
c_254 = CallT(P3_245, V.Undef, cx_253, y_252, ((V)(0D)));
e1_255 = CallT(P3_245, V.Undef, Add(cx_253, ((V)(1D))), y_252, ((V)(0D)));
e2_256 = CallT(P3_245, V.Undef, cx_253, y_252, GetC(R_243, "kz", ref _ic249[20]));
a_257 = CallT(P3_245, V.Undef, cx_253, Add(y_252, ((V)(1D))), ((V)(0D)));
E1x_258 = (ToNum(e1_255.Get(0)) - ToNum(c_254.Get(0)));
E1y_259 = (ToNum(e1_255.Get(1)) - ToNum(c_254.Get(1)));
E2x_260 = (ToNum(e2_256.Get(0)) - ToNum(c_254.Get(0)));
E2y_261 = (ToNum(e2_256.Get(1)) - ToNum(c_254.Get(1)));
Ax_262 = (ToNum(a_257.Get(0)) - ToNum(c_254.Get(0)));
Ay_263 = (ToNum(a_257.Get(1)) - ToNum(c_254.Get(1)));
L_264 = (((V)(Hypot(Ax_262, Ay_263))) is var _t271 && Truthy(_t271) ? _t271 : ((V)(1D)));
nx_265 = (Ay_263 / ToNum(L_264));
ny_266 = ((-Ax_262) / ToNum(L_264));
an_267 = FdLibm.Atan2(((nx_265 * E2x_260) + (ny_266 * E2y_261)), ((nx_265 * E1x_258) + (ny_266 * E1y_259)));
ca_268 = FdLibm.Cos(an_267);
sa_269 = FdLibm.Sin(an_267);
PushC(G_248, ref _mc270[8], Arr(c_254.Get(0), c_254.Get(1), ((V)(((E1x_258 * ca_268) + (E2x_260 * sa_269)))), ((V)(((E1y_259 * ca_268) + (E2y_261 * sa_269))))));
i_250++;
}
}
return Call(polyD_12, V.Undef, InvokeC(GetC(R_243, "O", ref _ic249[22]), "map", ref _mc270[10], FnTup((V _arrowThis279, int _argc272, V p_278, V _a275, V _a276, V _a277, V[] _rest273) => {
MC[] _mc288 = _mc;
IC[] _ic287 = _ic;
V u_280 = default;
double i_281 = 0;
double f_282 = 0;
V A_283 = default;
V B_284 = default;
double d_285 = 0;
V q_286 = default;
u_280 = Call(clamp_16, V.Undef, ((V)(((ToNum(GetI(p_278, 1)) - ToNum(GetC(R_243, "yT", ref _ic287[21]))) / st_247))), ((V)(0D)), ((V)(n_246)));
i_281 = Min((n_246 - 1D), System.Math.Floor(ToNum(u_280)));
f_282 = (ToNum(u_280) - i_281);
A_283 = GetIdx(G_248, i_281);
B_284 = GetIdx(G_248, (i_281 + 1D));
d_285 = (ToNum(GetI(p_278, 0)) - ToNum(InvokeC(R_243, "cx", ref _mc288[9], GetI(p_278, 1))));
q_286 = Fn((V _arrowThis296, int _argc289, V k_295, V _a292, V _a293, V _a294, V[] _rest290) => {
return Add(GetK(A_283, k_295), ((V)(((ToNum(GetK(B_284, k_295)) - ToNum(GetK(A_283, k_295))) * f_282))));
}, 1, "", true);
return new Tup(Add(Call(q_286, V.Undef, ((V)(0D))), ((V)((d_285 * ToNum(Call(q_286, V.Undef, ((V)(2D)))))))), Add(Call(q_286, V.Undef, ((V)(1D))), ((V)((d_285 * ToNum(Call(q_286, V.Undef, ((V)(3D)))))))));
return default;
}, 1, "", true)));
return default;
}, 2, "", true);
PEL_26 = Fn((V _arrowThis307, int _argc297, V D_303, V EL_304, V ax_305, V ay_306, V[] _rest298) => {
return FnTup((V _arrowThis317, int _argc308, V x_314, V y_315, V z_316, V _a313, V[] _rest309) => {
MC[] _mc319 = _mc;
V p_318 = default;
p_318 = InvokeC(D_303, "P3", ref _mc319[11], x_314, y_315, z_316);
return new Tup(GetI(p_318, 0), Add(GetI(p_318, 1), ((V)((ToNum(EL_304) * (ToNum(InvokeC(D_303, "Z3", ref _mc319[12], x_314, y_315, z_316)) - ToNum(InvokeC(D_303, "Z3", ref _mc319[13], ax_305, ay_306, ((V)(0D))))))))));
return default;
}, 3, "", true);
}, 4, "", true);
fade_27 = Fn((V _arrowThis329, int _argc320, V f_326, V a_327, V w_328, V _a325, V[] _rest321) => {
return Call(SM_17, V.Undef, ((V)(((ToNum(f_326) - ToNum(a_327)) / ToNum(w_328)))));
}, 3, "", true);
ROLLF_28 = Fn((V _arrowThis338, int _argc330, V R_336, V cy0_337, V _a334, V _a335, V[] _rest331) => {
MC[] _mc350 = _mc;
IC[] _ic349 = _ic;
V OS_339 = default;
OS_339 = InvokeC(GetC(R_336, "O", ref _ic349[23]), "filter", ref _mc350[14], Fn((V _arrowThis348, int _argc340, V p_346, V i_347, V _a344, V _a345, V[] _rest341) => {
return (((ToNum(i_347) % 3D) == 0D) ? V.True : V.False);
}, 2, "", true));
return Fn((V _arrowThis361, int _argc351, V a_357, V P_358, V G_359, V sy_360, V[] _rest352) => {
MC[] _mc383 = _mc;
IC[] _ic369 = _ic;
double c_362 = 0;
double s_363 = 0;
V lf_364 = default;
V px_365 = default;
V cx_366 = default;
double cy_367 = 0;
double my_368 = 0;
c_362 = FdLibm.Cos(ToNum(a_357));
s_363 = FdLibm.Sin(ToNum(a_357));
lf_364 = (((V)(ToNum(GetC(P_358, "lift", ref _ic369[24])))) is var _t370 && Truthy(_t370) ? _t370 : ((V)(0D)));
px_365 = (((V)(ToNum(GetC(P_358, "x", ref _ic369[25])))) is var _t371 && Truthy(_t371) ? _t371 : ((V)(0D)));
cx_366 = Add(((V)(50D)), px_365);
cy_367 = ((ToNum(G_359) - ToNum(lf_364)) - ((ToNum(G_359) - ToNum(cy0_337)) * ToNum(sy_360)));
my_368 = (-1000000000D);
InvokeC(OS_339, "forEach", ref _mc383[15], Fn((V _arrowThis379, int _argc372, V p_378, V _a375, V _a376, V _a377, V[] _rest373) => {
V gx_380 = default;
double gy_381 = 0;
double y_382 = 0;
gx_380 = Add(GetI(p_378, 0), px_365);
gy_381 = ((ToNum(G_359) - ToNum(lf_364)) - ((ToNum(G_359) - ToNum(GetI(p_378, 1))) * ToNum(sy_360)));
y_382 = ((cy_367 + ((ToNum(gx_380) - ToNum(cx_366)) * s_363)) + ((gy_381 - cy_367) * c_362));
if ((y_382 > my_368)) {
my_368 = y_382;
}
return default;
}, 1, "", true));
return Lit(ref _sh[1], _ln[1], ((V)(c_362)), ((V)(s_363)), cx_366, ((V)(cy_367)), ((V)((my_368 - (ToNum(G_359) - ToNum(lf_364))))));
return default;
}, 4, "", true);
return default;
}, 2, "", true);
DECS_29 = Fn((V _arrowThis395, int _argc384, V S_390, V R_391, V pred_392, V copies_393, V[] _rest385) => {
MC[] _mc447 = _mc;
V @out_396 = default;
V par_394 = default;
par_394 = (_argc384 > 4 ? _rest385[0] : V.Undef);
@out_396 = Arr();
InvokeC(InvokeC(S_390, "decals", ref _mc447[24], pred_392, par_394), "forEach", ref _mc447[25], Fn((V _arrowThis404, int _argc397, V o_403, V _a400, V _a401, V _a402, V[] _rest398) => {
MC[] _mc429 = _mc;
IC[] _ic428 = _ic;
V sx_405 = default;
V sy_406 = default;
double n_407 = 0;
V c_408 = default;
double op_409 = 0;
V line_410 = default;
sx_405 = ((V)(0D));
sy_406 = ((V)(0D));
n_407 = 0D;
InvokeC(GetC(o_403, "L", ref _ic428[26]), "forEach", ref _mc429[17], Fn((V _arrowThis418, int _argc411, V L_417, V _a414, V _a415, V _a416, V[] _rest412) => {
MC[] _mc427 = _mc;
return InvokeC(L_417, "forEach", ref _mc427[16], Fn((V _arrowThis426, int _argc419, V p_425, V _a422, V _a423, V _a424, V[] _rest420) => {
sx_405 = Add(sx_405, GetI(p_425, 0));
sy_406 = Add(sy_406, GetI(p_425, 1));
n_407++;
return default;
}, 1, "", true));
}, 1, "", true));
c_408 = Arr(((V)((ToNum(sx_405) / ToNum((((V)(n_407)) is var _t430 && Truthy(_t430) ? _t430 : ((V)(1D))))))), ((V)((ToNum(sy_406) / ToNum((((V)(n_407)) is var _t431 && Truthy(_t431) ? _t431 : ((V)(1D))))))));
op_409 = ToNum((InvokeC(GetC(o_403, "e", ref _ic428[27]), "getAttribute", ref _mc429[18], ((V)("opacity"))) is var _t432 && Truthy(_t432) ? _t432 : ((V)(1D))));
line_410 = (SEqS((InvokeC(GetC(o_403, "e", ref _ic428[28]), "getAttribute", ref _mc429[19], ((V)("fill"))) is var _t433 && Truthy(_t433) ? _t433 : ((V)(""))), "none") ? V.True : V.False);
InvokeC((copies_393 is var _t446 && Truthy(_t446) ? _t446 : Arr(((V)(0D)))), "forEach", ref _mc429[23], Fn((V _arrowThis442, int _argc434, V dA_440, V i_441, V _a438, V _a439, V[] _rest435) => {
MC[] _mc445 = _mc;
IC[] _ic444 = _ic;
V e_443 = default;
e_443 = (Truthy(i_441) ? InvokeC(GetC(GetC(o_403, "e", ref _ic444[32]), "parentNode", ref _ic444[33]), "insertBefore", ref _mc445[21], InvokeC(GetC(o_403, "e", ref _ic444[29]), "cloneNode", ref _mc445[20]), GetC(GetC(o_403, "e", ref _ic444[30]), "nextSibling", ref _ic444[31])) : GetC(o_403, "e", ref _ic444[34]));
PushC(@out_396, ref _mc445[22], Lit(ref _sh[2], _ln[2], e_443, GetC(o_403, "L", ref _ic444[35]), c_408, ((V)(op_409)), dA_440, line_410));
return default;
}, 2, "", true));
return default;
}, 1, "", true));
return @out_396;
return default;
}, 5, "", true);
decDraw_30 = Fn((V _arrowThis457, int _argc448, V D_454, V R_455, V list_456, V _a453, V[] _rest449) => {
MC[] _mc512 = _mc;
return InvokeC(list_456, "forEach", ref _mc512[41], Fn((V _arrowThis465, int _argc458, V o_464, V _a461, V _a462, V _a463, V[] _rest459) => {
MC[] _mc471 = _mc;
IC[] _ic470 = _ic;
V f0_466 = default;
V s_467 = default;
V v_468 = default;
V map_469 = default;
f0_466 = Add(InvokeC(R_455, "fOf", ref _mc471[26], GetI(GetC(o_464, "c", ref _ic470[36]), 0), GetI(GetC(o_464, "c", ref _ic470[37]), 1)), GetC(o_464, "dA", ref _ic470[38]));
s_467 = InvokeC(R_455, "at", ref _mc471[27], f0_466, GetI(GetC(o_464, "c", ref _ic470[39]), 1));
v_468 = Call(fade_27, V.Undef, Invoke(D_454, "facing", GetI(s_467, 0), GetI(s_467, 1), GetI(s_467, 2), GetI(s_467, 3), GetI(s_467, 4), GetI(s_467, 5)), ((V)(0.02)), ((V)(0.28)));
if (LtN(v_468, 0.01)) {
if (!SEqN(GetC(o_464, "on", ref _ic470[40]), 0D)) {
SetC(o_464, "on", ((V)(0D)), ref _ic470[41]);
InvokeC(GetC(o_464, "e", ref _ic470[42]), "setAttribute", ref _mc471[28], ((V)("opacity")), ((V)(0D)));
}
return default;
}
SetC(o_464, "on", ((V)(1D)), ref _ic470[43]);
Call(SA_23, V.Undef, GetC(o_464, "e", ref _ic470[44]), ((V)("opacity")), Call(r2_18, V.Undef, ((V)((ToNum(GetC(o_464, "op", ref _ic470[45])) * ToNum(v_468))))));
map_469 = Fn((V _arrowThis480, int _argc472, V x_478, V y_479, V _a476, V _a477, V[] _rest473) => {
MC[] _mc482 = _mc;
IC[] _ic483 = _ic;
V p_481 = default;
p_481 = InvokeC(R_455, "at", ref _mc482[30], Add(InvokeC(R_455, "fOf", ref _mc482[29], x_478, y_479), GetC(o_464, "dA", ref _ic483[46])), y_479, ((V)(0.12)));
return InvokeC(D_454, "P3", ref _mc482[31], GetI(p_481, 0), GetI(p_481, 1), GetI(p_481, 2));
return default;
}, 2, "", true);
if (Truthy(GetC(o_464, "line", ref _ic470[47]))) {
JsStrBuf d_484 = null;
d_484 = new JsStrBuf("");
InvokeC(GetC(o_464, "L", ref _ic470[49]), "forEach", ref _mc471[38], Fn((V _arrowThis492, int _argc485, V L_491, V _a488, V _a489, V _a490, V[] _rest486) => {
MC[] _mc510 = _mc;
V Q_493 = default;
V ok_494 = default;
Q_493 = Arr();
ok_494 = Arr();
InvokeC(L_491, "forEach", ref _mc510[37], Fn((V _arrowThis506, int _argc495, V _a497, V _a498, V _a499, V _a500, V[] _rest496) => {
MC[] _mc508 = _mc;
IC[] _ic509 = _ic;
V p_507 = default;
V x_503 = default;
V y_505 = default;
{ V _t501 = ListOf(_a497);
{ V _t502 = GetIdx(_t501, 0D);
x_503 = _t502; }
{ V _t504 = GetIdx(_t501, 1D);
y_505 = _t504; }
}
p_507 = InvokeC(R_455, "at", ref _mc508[33], Add(InvokeC(R_455, "fOf", ref _mc508[32], x_503, y_505), GetC(o_464, "dA", ref _ic509[48])), y_505, ((V)(0.12)));
PushC(Q_493, ref _mc508[35], InvokeC(D_454, "P3", ref _mc508[34], GetI(p_507, 0), GetI(p_507, 1), GetI(p_507, 2)));
PushC(ok_494, ref _mc508[36], (GtN(Invoke(D_454, "facing", GetI(p_507, 0), GetI(p_507, 1), GetI(p_507, 2), GetI(p_507, 3), GetI(p_507, 4), GetI(p_507, 5)), 0.03) ? V.True : V.False));
return default;
}, 1, "", true));
d_484.V(Call(runs_15, V.Undef, Q_493, ok_494));
return default;
}, 1, "", true));
InvokeC(GetC(o_464, "e", ref _ic470[50]), "setAttribute", ref _mc471[39], ((V)("d")), (((V)(d_484.Str)) is var _t511 && Truthy(_t511) ? _t511 : ((V)("M0 0"))));
} else {
InvokeC(GetC(o_464, "e", ref _ic470[51]), "setAttribute", ref _mc471[40], ((V)("d")), Call(decD_21, V.Undef, o_464, map_469));
}
return default;
}, 1, "", true));
}, 3, "", true);
FIX_31 = Fn((V _arrowThis522, int _argc513, V S_519, V pred_520, V par_521, V _a518, V[] _rest514) => {
MC[] _mc531 = _mc;
return InvokeC(InvokeC(S_519, "decals", ref _mc531[42], pred_520, par_521), "map", ref _mc531[43], Fn((V _arrowThis530, int _argc523, V o_529, V _a526, V _a527, V _a528, V[] _rest524) => {
return o_529;
}, 1, "", true));
}, 3, "", true);
fixDraw_32 = Fn((V _arrowThis540, int _argc532, V D_538, V list_539, V _a536, V _a537, V[] _rest533) => {
MC[] _mc561 = _mc;
return InvokeC(list_539, "forEach", ref _mc561[46], Fn((V _arrowThis548, int _argc541, V o_547, V _a544, V _a545, V _a546, V[] _rest542) => {
MC[] _mc560 = _mc;
IC[] _ic559 = _ic;
return InvokeC(GetC(o_547, "e", ref _ic559[52]), "setAttribute", ref _mc560[45], ((V)("d")), Call(decD_21, V.Undef, o_547, Fn((V _arrowThis557, int _argc549, V x_555, V y_556, V _a553, V _a554, V[] _rest550) => {
MC[] _mc558 = _mc;
return InvokeC(D_538, "glob", ref _mc558[44], x_555, y_556);
}, 2, "", true)));
}, 1, "", true));
}, 2, "", true);
SHINE_33 = Fn((V _arrowThis569, int _argc562, V S_568, V _a565, V _a566, V _a567, V[] _rest563) => {
MC[] _mc592 = _mc;
return InvokeC(InvokeC(S_568, "hide", ref _mc592[49], Fn((V _arrowThis590, int _argc583, V q_589, V _a586, V _a587, V _a588, V[] _rest584) => {
IC[] _ic591 = _ic;
return ((SEqS(GetC(q_589, "role", ref _ic591[59]), "shine") && !(Truthy(GetC(q_589, "inBody", ref _ic591[60])))) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc592[50], Fn((V _arrowThis577, int _argc570, V q_576, V _a573, V _a574, V _a575, V[] _rest571) => {
MC[] _mc580 = _mc;
IC[] _ic579 = _ic;
V e_578 = default;
e_578 = Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[3], _ln[3], (InvokeC(GetC(q_576, "e", ref _ic579[53]), "getAttribute", ref _mc580[47], ((V)("fill"))) is var _t581 && Truthy(_t581) ? _t581 : ((V)("#fff"))), (InvokeC(GetC(q_576, "e", ref _ic579[54]), "getAttribute", ref _mc580[48], ((V)("opacity"))) is var _t582 && Truthy(_t582) ? _t582 : ((V)(0.85)))), GetC(GetC(q_576, "e", ref _ic579[55]), "parentNode", ref _ic579[56]), GetC(q_576, "e", ref _ic579[57]));
return Lit(ref _sh[4], _ln[4], e_578, Call(subs_20, V.Undef, GetC(q_576, "segs", ref _ic579[58]), ((V)(8D))));
return default;
}, 1, "", true));
}, 1, "", true);
SCAT_34 = Fn((V _arrowThis604, int _argc593, V R_599, V n_600, V seed_601, V min_602, V[] _rest594) => {
MC[] _mc612 = _mc;
IC[] _ic611 = _ic;
V @out_605 = default;
V avoid_603 = default;
avoid_603 = (_argc593 > 4 ? _rest594[0] : V.Undef);
@out_605 = Arr();
{
double k_606 = 0;
k_606 = 0D;
while (true) {
if (!((Lt(GetLen(@out_605), n_600) && (k_606 < (ToNum(n_600) * 60D))))) break;
V y_608 = default;
double f_609 = 0;
V p_610 = default;
y_608 = Add(Add(GetC(R_599, "yT", ref _ic611[61]), ((V)(2.5))), ((V)((ToNum(Call(rnd_19, V.Undef, Add(seed_601, ((V)((k_606 * 1.31)))))) * ((ToNum(GetC(R_599, "yB", ref _ic611[62])) - ToNum(GetC(R_599, "yT", ref _ic611[63]))) - 5D)))));
f_609 = (((ToNum(Call(rnd_19, V.Undef, Add(seed_601, ((V)((k_606 * 2.77)))))) * 2D) - 1D) * System.Math.PI);
if (GtN(Call(rnd_19, V.Undef, Add(seed_601, ((V)((k_606 * 5.13))))), (ToNum(InvokeC(R_599, "rT", ref _mc612[51], y_608)) / ToNum(GetC(R_599, "rmax", ref _ic611[64]))))) {
goto _cont607;
}
if (Truthy((avoid_603 is var _t613 && !Truthy(_t613) ? _t613 : Call(avoid_603, V.Undef, ((V)(f_609)), y_608)))) {
goto _cont607;
}
p_610 = InvokeC(R_599, "at", ref _mc612[52], ((V)(f_609)), y_608);
if (Truthy(InvokeC(@out_605, "some", ref _mc612[53], Fn((V _arrowThis621, int _argc614, V q_620, V _a617, V _a618, V _a619, V[] _rest615) => {
IC[] _ic622 = _ic;
return (Lt(((V)(Hypot((ToNum(GetI(GetC(q_620, "p", ref _ic622[65]), 0)) - ToNum(GetI(p_610, 0))), (ToNum(GetI(GetC(q_620, "p", ref _ic622[66]), 1)) - ToNum(GetI(p_610, 1))), (ToNum(GetI(GetC(q_620, "p", ref _ic622[67]), 2)) - ToNum(GetI(p_610, 2)))))), min_602) ? V.True : V.False);
}, 1, "", true)))) {
goto _cont607;
}
PushC(@out_605, ref _mc612[54], Lit(ref _sh[5], _ln[5], ((V)(f_609)), y_608, p_610, Call(rnd_19, V.Undef, Add(seed_601, ((V)((k_606 * 7.7)))))));
_cont607: ;
k_606++;
}
}
return @out_605;
return default;
}, 5, "", true);
faceAvoid_35 = Fn((V _arrowThis632, int _argc623, V y0_629, V y1_630, V fw_631, V _a628, V[] _rest624) => {
return Fn((V _arrowThis641, int _argc633, V f_639, V y_640, V _a637, V _a638, V[] _rest634) => {
return (((Lt(((V)(System.Math.Abs(ToNum(f_639)))), (fw_631 is var _t642 && Truthy(_t642) ? _t642 : ((V)(0.72)))) && Gt(y_640, y0_629)) && Lt(y_640, y1_630)) ? V.True : V.False);
}, 2, "", true);
}, 3, "", true);
dotsDraw_36 = Fn((V _arrowThis652, int _argc643, V D_649, V R_650, V o_651, V _a648, V[] _rest644) => {
MC[] _mc667 = _mc;
IC[] _ic655 = _ic;
JsStrBuf d_653 = null;
double r_654 = 0;
d_653 = new JsStrBuf("");
r_654 = (ToNum(GetC(o_651, "r", ref _ic655[68])) * ToNum(GetC(D_649, "kS", ref _ic655[69])));
InvokeC(GetC(o_651, "P", ref _ic655[73]), "forEach", ref _mc667[57], Fn((V _arrowThis663, int _argc656, V s_662, V _a659, V _a660, V _a661, V[] _rest657) => {
MC[] _mc666 = _mc;
IC[] _ic665 = _ic;
V p_664 = default;
p_664 = InvokeC(R_650, "at", ref _mc666[55], GetC(s_662, "f", ref _ic665[70]), GetC(s_662, "y", ref _ic665[71]), ((V)(0.1)));
if (LtN(Invoke(D_649, "facing", GetI(p_664, 0), GetI(p_664, 1), GetI(p_664, 2), GetI(p_664, 3), GetI(p_664, 4), GetI(p_664, 5)), 0.1)) {
return default;
}
d_653.V(Call(circD_14, V.Undef, InvokeC(D_649, "P3", ref _mc666[56], GetI(p_664, 0), GetI(p_664, 1), GetI(p_664, 2)), ((V)((r_654 * (0.8 + (ToNum(GetC(s_662, "k", ref _ic665[72])) * 0.4)))))));
return default;
}, 1, "", true));
Call(SA_23, V.Undef, GetC(o_651, "e", ref _ic655[74]), ((V)("d")), (((V)(d_653.Str)) is var _t668 && Truthy(_t668) ? _t668 : ((V)("M0 0"))));
return default;
}, 3, "", true);
fibDraw_37 = Fn((V _arrowThis678, int _argc669, V D_675, V R_676, V o_677, V _a674, V[] _rest670) => {
MC[] _mc681 = _mc;
IC[] _ic696 = _ic;
JsStrBuf d_679 = null;
V fz_680 = default;
d_679 = new JsStrBuf("");
fz_680 = Call(clamp_16, V.Undef, InvokeC(D_675, "bv", ref _mc681[58], ((V)("fz"))), ((V)(0D)), ((V)(1.3)));
InvokeC(GetC(o_677, "P", ref _ic696[83]), "forEach", ref _mc681[64], Fn((V _arrowThis689, int _argc682, V s_688, V _a685, V _a686, V _a687, V[] _rest683) => {
MC[] _mc695 = _mc;
IC[] _ic694 = _ic;
V p_690 = default;
double a_691 = 0;
double L_692 = 0;
V q_693 = default;
p_690 = InvokeC(R_676, "at", ref _mc695[59], GetC(s_688, "f", ref _ic694[75]), GetC(s_688, "y", ref _ic694[76]), ((V)(0.1)));
if (LtN(Invoke(D_675, "facing", GetI(p_690, 0), GetI(p_690, 1), GetI(p_690, 2), GetI(p_690, 3), GetI(p_690, 4), GetI(p_690, 5)), 0.12)) {
return default;
}
a_691 = (ToNum(GetC(s_688, "k", ref _ic694[77])) * TAU_22);
L_692 = ((1.8 + (ToNum(GetC(s_688, "k", ref _ic694[78])) * 1.2)) * (1D - (ToNum(fz_680) * 0.25)));
q_693 = InvokeC(R_676, "at", ref _mc695[61], Add(GetC(s_688, "f", ref _ic694[79]), ((V)(((FdLibm.Cos(a_691) * L_692) / Max(4D, ToNum(InvokeC(R_676, "rT", ref _mc695[60], GetC(s_688, "y", ref _ic694[80])))))))), Add(GetC(s_688, "y", ref _ic694[81]), ((V)((FdLibm.Sin(a_691) * L_692)))), ((V)((0.1 + (ToNum(fz_680) * (1.6 + (ToNum(GetC(s_688, "k", ref _ic694[82])) * 1.4)))))));
d_679.S("M").V(Call(pt_11, V.Undef, InvokeC(D_675, "P3", ref _mc695[62], GetI(p_690, 0), GetI(p_690, 1), GetI(p_690, 2)))).S("L").V(Call(pt_11, V.Undef, InvokeC(D_675, "P3", ref _mc695[63], GetI(q_693, 0), GetI(q_693, 1), GetI(q_693, 2))));
return default;
}, 1, "", true));
Call(SA_23, V.Undef, GetC(o_677, "e", ref _ic696[84]), ((V)("d")), (((V)(d_679.Str)) is var _t697 && Truthy(_t697) ? _t697 : ((V)("M0 0"))));
return default;
}, 3, "", true);
ridgeDraw_38 = Fn((V _arrowThis707, int _argc698, V D_704, V R_705, V o_706, V _a703, V[] _rest699) => {
MC[] _mc725 = _mc;
IC[] _ic724 = _ic;
JsStrBuf d_708 = null;
d_708 = new JsStrBuf("");
InvokeC(GetC(o_706, "F", ref _ic724[87]), "forEach", ref _mc725[69], Fn((V _arrowThis716, int _argc709, V f_715, V _a712, V _a713, V _a714, V[] _rest710) => {
MC[] _mc723 = _mc;
IC[] _ic720 = _ic;
V Q_717 = default;
V ok_718 = default;
Q_717 = Arr();
ok_718 = Arr();
{
V y_719 = default;
y_719 = GetC(o_706, "y0", ref _ic720[85]);
while (true) {
if (!(Le(y_719, GetC(o_706, "y1", ref _ic720[86])))) break;
V p_722 = default;
p_722 = InvokeC(R_705, "at", ref _mc723[65], f_715, y_719, ((V)(0.05)));
PushC(Q_717, ref _mc723[67], InvokeC(D_704, "P3", ref _mc723[66], GetI(p_722, 0), GetI(p_722, 1), GetI(p_722, 2)));
PushC(ok_718, ref _mc723[68], (GtN(Invoke(D_704, "facing", GetI(p_722, 0), GetI(p_722, 1), GetI(p_722, 2), GetI(p_722, 3), GetI(p_722, 4), GetI(p_722, 5)), 0.12) ? V.True : V.False));
y_719 = Add(y_719, ((V)(1.5)));
}
}
d_708.V(Call(runs_15, V.Undef, Q_717, ok_718));
return default;
}, 1, "", true));
Call(SA_23, V.Undef, GetC(o_706, "e", ref _ic724[88]), ((V)("d")), (((V)(d_708.Str)) is var _t726 && Truthy(_t726) ? _t726 : ((V)("M0 0"))));
return default;
}, 3, "", true);
TOPS_39 = Fn((V _arrowThis735, int _argc727, V S_733, V o_734, V _a731, V _a732, V[] _rest728) => {
MC[] _mc739 = _mc;
V G_736 = default;
V L_737 = default;
double n_738 = 0;
G_736 = InvokeC(S_733, "g", ref _mc739[70]);
L_737 = InvokeC(InvokeC(S_733, "decals", ref _mc739[76], Fn((V _arrowThis780, int _argc773, V q_779, V _a776, V _a777, V _a778, V[] _rest774) => {
MC[] _mc781 = _mc;
return InvokeC(S_733, "dk", ref _mc781[75], q_779, ((V)("top")));
}, 1, "", true), G_736), "map", ref _mc739[77], Fn((V _arrowThis747, int _argc740, V d_746, V _a743, V _a744, V _a745, V[] _rest741) => {
MC[] _mc749 = _mc;
IC[] _ic748 = _ic;
if (Truthy(InvokeC(NewRegExp(RX0, "^url\\(#l", ""), "test", ref _mc749[72], (InvokeC(GetC(d_746, "e", ref _ic748[89]), "getAttribute", ref _mc749[71], ((V)("fill"))) is var _t750 && Truthy(_t750) ? _t750 : ((V)("")))))) {
V b_751 = default;
V tp_752 = default;
double md_753 = 0;
b_751 = GetI(GetI(GetC(d_746, "L", ref _ic748[90]), 0), 0);
tp_752 = b_751;
md_753 = 0D;
InvokeC(GetC(d_746, "L", ref _ic748[91]), "forEach", ref _mc749[74], Fn((V _arrowThis761, int _argc754, V Q_760, V _a757, V _a758, V _a759, V[] _rest755) => {
MC[] _mc771 = _mc;
return InvokeC(Q_760, "forEach", ref _mc771[73], Fn((V _arrowThis769, int _argc762, V p_768, V _a765, V _a766, V _a767, V[] _rest763) => {
double m_770 = 0;
m_770 = Hypot((ToNum(GetI(p_768, 0)) - ToNum(GetI(b_751, 0))), (ToNum(GetI(p_768, 1)) - ToNum(GetI(b_751, 1))));
if ((m_770 > md_753)) {
md_753 = m_770;
tp_752 = p_768;
}
return default;
}, 1, "", true));
}, 1, "", true));
SetC(d_746, "leaf", Lit(ref _sh[6], _ln[6], b_751, tp_752, (((V)(md_753)) is var _t772 && Truthy(_t772) ? _t772 : ((V)(1D)))), ref _ic748[92]);
}
return d_746;
return default;
}, 1, "", true));
n_738 = 0D;
InvokeC(L_737, "forEach", ref _mc739[78], Fn((V _arrowThis789, int _argc782, V d_788, V _a785, V _a786, V _a787, V[] _rest783) => {
IC[] _ic790 = _ic;
if (Truthy(GetC(d_788, "leaf", ref _ic790[93]))) {
SetC(GetC(d_788, "leaf", ref _ic790[100]), "ro", ((V)(((ToNum((GetC(o_734, "roll", ref _ic790[95]).IsNullish ? ((V)(0.5)) : GetC(o_734, "roll", ref _ic790[94]))) * (NumTruthy((n_738++ % 2D)) ? (-1D) : 1D)) * (Lt(GetI(GetC(GetC(d_788, "leaf", ref _ic790[96]), "tp", ref _ic790[97]), 0), GetI(GetC(GetC(d_788, "leaf", ref _ic790[98]), "b", ref _ic790[99]), 0)) ? (-1D) : 1D)))), ref _ic790[101]);
}
return default;
}, 1, "", true));
return Lit(ref _sh[7], _ln[7], G_736, L_737, o_734);
return default;
}, 2, "", true);
topDraw_40 = Fn((V _arrowThis799, int _argc791, V D_797, V T_798, V _a795, V _a796, V[] _rest792) => {
MC[] _mc809 = _mc;
IC[] _ic808 = _ic;
V o_800 = default;
V lf_801 = default;
V tw_802 = default;
V th_803 = default;
double c_804 = 0;
double s_805 = 0;
double tc_806 = 0;
double ts_807 = 0;
o_800 = GetC(T_798, "o", ref _ic808[102]);
lf_801 = Call(clamp_16, V.Undef, InvokeC(D_797, "bv", ref _mc809[79], ((V)("lf"))), ((V)(0D)), ((V)(1.2)));
tw_802 = Call(clamp_16, V.Undef, InvokeC(D_797, "bv", ref _mc809[80], ((V)("stw"))), ((V)((-1D))), ((V)(1D)));
th_803 = Add(Add(Call(clamp_16, V.Undef, ((V)(((-ToNum(GetC(D_797, "ox", ref _ic808[103]))) * 0.045))), ((V)((-0.5))), ((V)(0.5))), ((V)((ToNum((GetC(o_800, "wob", ref _ic808[105]).IsNullish ? ((V)(0.035)) : GetC(o_800, "wob", ref _ic808[104]))) * FdLibm.Sin((ToNum(GetC(D_797, "ts", ref _ic808[106])) * 1.6)))))), ((V)(((ToNum(lf_801) * 0.2) * FdLibm.Sin((ToNum(GetC(D_797, "ts", ref _ic808[107])) * 14D))))));
c_804 = FdLibm.Cos(ToNum(th_803));
s_805 = FdLibm.Sin(ToNum(th_803));
tc_806 = FdLibm.Cos((ToNum(tw_802) * System.Math.PI));
ts_807 = FdLibm.Sin((ToNum(tw_802) * System.Math.PI));
InvokeC(GetC(T_798, "L", ref _ic808[133]), "forEach", ref _mc809[83], Fn((V _arrowThis817, int _argc810, V d_816, V _a813, V _a814, V _a815, V[] _rest811) => {
MC[] _mc848 = _mc;
IC[] _ic820 = _ic;
V lv_818 = default;
double fl_819 = 0;
lv_818 = GetC(d_816, "leaf", ref _ic820[108]);
fl_819 = (Truthy(lv_818) ? ((ToNum(lf_801) * 0.6) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_797, "ts", ref _ic820[109])) * 17D))), GetI(GetC(lv_818, "b", ref _ic820[110]), 0))))) : 0D);
InvokeC(GetC(d_816, "e", ref _ic820[132]), "setAttribute", ref _mc848[82], ((V)("d")), Call(decD_21, V.Undef, d_816, Fn((V _arrowThis829, int _argc821, V x_827, V y_828, V _a825, V _a826, V[] _rest822) => {
MC[] _mc847 = _mc;
IC[] _ic843 = _ic;
double z_830 = 0;
double dx_831 = 0;
double dy_832 = 0;
double X_833 = 0;
double Y_834 = 0;
double xx_835 = 0;
double zz_836 = 0;
z_830 = 0D;
if (Truthy(lv_818)) {
double vx_837 = 0;
double vy_838 = 0;
double w_839 = 0;
double u_840 = 0;
V ro_841 = default;
double k_842 = 0;
vx_837 = (ToNum(GetI(GetC(lv_818, "tp", ref _ic843[111]), 0)) - ToNum(GetI(GetC(lv_818, "b", ref _ic843[112]), 0)));
vy_838 = (ToNum(GetI(GetC(lv_818, "tp", ref _ic843[113]), 1)) - ToNum(GetI(GetC(lv_818, "b", ref _ic843[114]), 1)));
w_839 = ((((ToNum(x_827) - ToNum(GetI(GetC(lv_818, "b", ref _ic843[115]), 0))) * vy_838) - ((ToNum(y_828) - ToNum(GetI(GetC(lv_818, "b", ref _ic843[116]), 1))) * vx_837)) / ToNum(GetC(lv_818, "L", ref _ic843[117])));
u_840 = ((((ToNum(x_827) - ToNum(GetI(GetC(lv_818, "b", ref _ic843[118]), 0))) * vx_837) + ((ToNum(y_828) - ToNum(GetI(GetC(lv_818, "b", ref _ic843[119]), 1))) * vy_838)) / (ToNum(GetC(lv_818, "L", ref _ic843[120])) * ToNum(GetC(lv_818, "L", ref _ic843[121]))));
ro_841 = GetC(lv_818, "ro", ref _ic843[122]);
k_842 = (1D - FdLibm.Cos(ToNum(ro_841)));
x_827 = ((V)((ToNum(x_827) - (((w_839 * vy_838) / ToNum(GetC(lv_818, "L", ref _ic843[123]))) * k_842))));
y_828 = Add(y_828, ((V)((((w_839 * vx_837) / ToNum(GetC(lv_818, "L", ref _ic843[124]))) * k_842))));
z_830 = ((((w_839 * FdLibm.Sin(ToNum(ro_841))) + ((ToNum((GetC(o_800, "curl", ref _ic843[125]) is var _t844 && Truthy(_t844) ? _t844 : ((V)(0.12)))) * w_839) * w_839)) + (ToNum((GetC(o_800, "lz", ref _ic843[126]) is var _t845 && Truthy(_t845) ? _t845 : ((V)(0D)))) * u_840)) + (((fl_819 * u_840) * u_840) * 3D));
}
dx_831 = (ToNum(x_827) - ToNum(GetC(o_800, "ax", ref _ic843[127])));
dy_832 = (ToNum(y_828) - ToNum(GetC(o_800, "ay", ref _ic843[128])));
X_833 = ((dx_831 * c_804) - (dy_832 * s_805));
Y_834 = ((dx_831 * s_805) + (dy_832 * c_804));
xx_835 = ((X_833 * tc_806) - (z_830 * ts_807));
zz_836 = ((X_833 * ts_807) + (z_830 * tc_806));
return InvokeC(D_797, "P3", ref _mc847[81], Add(GetC(o_800, "ax", ref _ic843[129]), ((V)(xx_835))), Add(GetC(o_800, "ay", ref _ic843[130]), ((V)(Y_834))), Add(((V)(zz_836)), (GetC(o_800, "z", ref _ic843[131]) is var _t846 && Truthy(_t846) ? _t846 : ((V)(0D)))));
return default;
}, 2, "", true)));
return default;
}, 1, "", true));
return default;
}, 2, "", true);
FRUIT_41 = Fn((V _arrowThis856, int _argc849, V cfg_855, V _a852, V _a853, V _a854, V[] _rest850) => {
return NewObj(2).Put("setup", Fn((V _self857, int _argc858, V S_864, V _a861, V _a862, V _a863, V[] _rest859) => {
MC[] _mc884 = _mc;
IC[] _ic867 = _ic;
V R_865 = default;
V B_866 = default;
if (_self857.IsNullish) _self857 = GlobalV;
R_865 = Call(REV_24, V.Undef, S_864, cfg_855);
B_866 = Lit(ref _sh[8], _ln[8], R_865, cfg_855, GetC(R_865, "rT", ref _ic867[134]), GetC(R_865, "zAt", ref _ic867[135]), (GetC(cfg_855, "rx", ref _ic867[136]) is var _t868 && Truthy(_t868) ? _t868 : ((V)(30D))), Add(GetC(R_865, "yT", ref _ic867[137]), ((V)(5D))), ((V)((ToNum(GetC(R_865, "yB", ref _ic867[138])) - 2D))), Fn((V _arrowThis877, int _argc869, V dx_875, V dy_876, V _a873, V _a874, V[] _rest870) => {
MC[] _mc883 = _mc;
IC[] _ic881 = _ic;
V y_878 = default;
V fy_879 = default;
double d_880 = 0;
y_878 = Add(GetC(S_864, "HY", ref _ic881[139]), dy_876);
fy_879 = (GetC(cfg_855, "fy", ref _ic881[140]) is var _t882 && Truthy(_t882) ? _t882 : y_878);
d_880 = (ToNum(y_878) - ToNum(fy_879));
return ((V)(((ToNum(InvokeC(R_865, "zAt", ref _mc883[84], Add(GetC(S_864, "HX", ref _ic881[141]), dx_875), fy_879)) - ((d_880 * d_880) / 60D)) + 0.3)));
return default;
}, 2, "zE", true));
if (Truthy(GetC(cfg_855, "hide", ref _ic867[142]))) {
InvokeC(S_864, "hide", ref _mc884[85], GetC(cfg_855, "hide", ref _ic867[143]));
}
SetC(B_866, "dc", (Truthy(GetC(cfg_855, "dc", ref _ic867[147])) ? Call(DECS_29, V.Undef, S_864, R_865, Fn((V _arrowThis892, int _argc885, V q_891, V _a888, V _a889, V _a890, V[] _rest886) => {
MC[] _mc893 = _mc;
IC[] _ic894 = _ic;
return (InvokeC(S_864, "dk", ref _mc893[86], q_891, ((V)("dc"))) is var _t895 && !Truthy(_t895) ? _t895 : InvokeC(GetC(cfg_855, "dc", ref _ic894[144]), "pred", ref _mc893[87], q_891));
}, 1, "", true), GetC(GetC(cfg_855, "dc", ref _ic867[145]), "copies", ref _ic867[146])) : Arr()), ref _ic867[148]);
if (Truthy((GetC(cfg_855, "dc", ref _ic867[149]) is var _t896 && !Truthy(_t896) ? _t896 : GetC(GetC(cfg_855, "dc", ref _ic867[150]), "drop", ref _ic867[151])))) {
InvokeC(S_864, "hide", ref _mc884[89], Fn((V _arrowThis904, int _argc897, V q_903, V _a900, V _a901, V _a902, V[] _rest898) => {
MC[] _mc905 = _mc;
return InvokeC(S_864, "dk", ref _mc905[88], q_903, ((V)("dc")));
}, 1, "", true));
}
SetC(B_866, "fx", (Truthy(GetC(cfg_855, "fix", ref _ic867[152])) ? Call(FIX_31, V.Undef, S_864, Fn((V _arrowThis913, int _argc906, V q_912, V _a909, V _a910, V _a911, V[] _rest907) => {
MC[] _mc914 = _mc;
return (InvokeC(S_864, "dk", ref _mc914[90], q_912, ((V)("dc"))) is var _t915 && !Truthy(_t915) ? _t915 : InvokeC(cfg_855, "fix", ref _mc914[91], q_912));
}, 1, "", true)) : Arr()), ref _ic867[153]);
if (Truthy(GetC(cfg_855, "spk", ref _ic867[154]))) {
SetC(B_866, "spk", Lit(ref _sh[10], _ln[10], Call(SCAT_34, V.Undef, R_865, GetC(GetC(cfg_855, "spk", ref _ic867[155]), "n", ref _ic867[156]), (GetC(GetC(cfg_855, "spk", ref _ic867[157]), "seed", ref _ic867[158]) is var _t916 && Truthy(_t916) ? _t916 : ((V)(3D))), (GetC(GetC(cfg_855, "spk", ref _ic867[159]), "min", ref _ic867[160]) is var _t917 && Truthy(_t917) ? _t917 : ((V)(4D))), (GetC(cfg_855, "face", ref _ic867[161]) is var _t918 && !Truthy(_t918) ? _t918 : Call(faceAvoid_35, V.Undef, GetI(GetC(cfg_855, "face", ref _ic867[162]), 0), GetI(GetC(cfg_855, "face", ref _ic867[163]), 1)))), (GetC(GetC(cfg_855, "spk", ref _ic867[164]), "r", ref _ic867[165]) is var _t919 && Truthy(_t919) ? _t919 : ((V)(0.55))), InvokeC(S_864, "path", ref _mc884[92], Lit(ref _sh[9], _ln[9], GetC(GetC(cfg_855, "spk", ref _ic867[166]), "c", ref _ic867[167]), (GetC(GetC(cfg_855, "spk", ref _ic867[168]), "op", ref _ic867[169]) is var _t920 && Truthy(_t920) ? _t920 : ((V)(0.7)))))), ref _ic867[170]);
}
if (Truthy(GetC(cfg_855, "fib", ref _ic867[171]))) {
SetC(B_866, "fib", Lit(ref _sh[12], _ln[12], Call(SCAT_34, V.Undef, R_865, GetC(GetC(cfg_855, "fib", ref _ic867[172]), "n", ref _ic867[173]), (GetC(GetC(cfg_855, "fib", ref _ic867[174]), "seed", ref _ic867[175]) is var _t921 && Truthy(_t921) ? _t921 : ((V)(7D))), (GetC(GetC(cfg_855, "fib", ref _ic867[176]), "min", ref _ic867[177]) is var _t922 && Truthy(_t922) ? _t922 : ((V)(3.6))), (GetC(cfg_855, "face", ref _ic867[178]) is var _t923 && !Truthy(_t923) ? _t923 : Call(faceAvoid_35, V.Undef, GetI(GetC(cfg_855, "face", ref _ic867[179]), 0), GetI(GetC(cfg_855, "face", ref _ic867[180]), 1)))), InvokeC(S_864, "path", ref _mc884[93], Lit(ref _sh[11], _ln[11], ((V)("none")), GetC(GetC(cfg_855, "fib", ref _ic867[181]), "c", ref _ic867[182]), (GetC(GetC(cfg_855, "fib", ref _ic867[183]), "w", ref _ic867[184]) is var _t924 && Truthy(_t924) ? _t924 : ((V)(0.55))), ((V)("round")), (GetC(GetC(cfg_855, "fib", ref _ic867[185]), "op", ref _ic867[186]) is var _t925 && Truthy(_t925) ? _t925 : ((V)(0.6)))))), ref _ic867[187]);
}
if (Truthy(GetC(cfg_855, "ridge", ref _ic867[188]))) {
SetC(B_866, "rdg", Object_assign(Lit(ref _sh[14], _ln[14], InvokeC(S_864, "path", ref _mc884[94], Lit(ref _sh[13], _ln[13], ((V)("none")), GetC(GetC(cfg_855, "ridge", ref _ic867[189]), "c", ref _ic867[190]), (GetC(GetC(cfg_855, "ridge", ref _ic867[191]), "w", ref _ic867[192]) is var _t926 && Truthy(_t926) ? _t926 : ((V)(1.1))), ((V)("round")), (GetC(GetC(cfg_855, "ridge", ref _ic867[193]), "op", ref _ic867[194]) is var _t927 && Truthy(_t927) ? _t927 : ((V)(0.3)))))), GetC(cfg_855, "ridge", ref _ic867[195])), ref _ic867[196]);
}
if (Truthy(GetC(cfg_855, "extra", ref _ic867[197]))) {
InvokeC(GetC(cfg_855, "extra", ref _ic867[198]), "setup", ref _mc884[95], S_864, B_866, R_865);
}
SetC(B_866, "top", (Truthy(GetC(cfg_855, "top", ref _ic867[200])) ? Call(TOPS_39, V.Undef, S_864, GetC(cfg_855, "top", ref _ic867[199])) : Seq(InvokeC(S_864, "hide", ref _mc884[97], Fn((V _arrowThis935, int _argc928, V q_934, V _a931, V _a932, V _a933, V[] _rest929) => {
MC[] _mc936 = _mc;
return InvokeC(S_864, "dk", ref _mc936[96], q_934, ((V)("top")));
}, 1, "", true)), V.Null)), ref _ic867[201]);
SetC(B_866, "sh", (SEqS(GetC(cfg_855, "shine", ref _ic867[202]), "fix") ? Call(SHINE_33, V.Undef, S_864) : V.Null), ref _ic867[203]);
return B_866;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self937, int _argc938, V B_944, V D_945, V _a942, V _a943, V[] _rest939) => {
MC[] _mc948 = _mc;
IC[] _ic947 = _ic;
V R_946 = default;
if (_self937.IsNullish) _self937 = GlobalV;
R_946 = GetC(B_944, "R", ref _ic947[204]);
SetC(B_944, "d", Call(SIL_25, V.Undef, D_945, R_946), ref _ic947[205]);
Call(decDraw_30, V.Undef, D_945, R_946, GetC(B_944, "dc", ref _ic947[206]));
if (Truthy(GetLen(GetC(B_944, "fx", ref _ic947[207])))) {
Call(fixDraw_32, V.Undef, D_945, GetC(B_944, "fx", ref _ic947[208]));
}
if (Truthy(GetC(B_944, "spk", ref _ic947[209]))) {
Call(dotsDraw_36, V.Undef, D_945, R_946, GetC(B_944, "spk", ref _ic947[210]));
}
if (Truthy(GetC(B_944, "fib", ref _ic947[211]))) {
Call(fibDraw_37, V.Undef, D_945, R_946, GetC(B_944, "fib", ref _ic947[212]));
}
if (Truthy(GetC(B_944, "rdg", ref _ic947[213]))) {
Call(ridgeDraw_38, V.Undef, D_945, R_946, GetC(B_944, "rdg", ref _ic947[214]));
}
if (Truthy(GetC(GetC(B_944, "cfg", ref _ic947[215]), "extra", ref _ic947[216]))) {
InvokeC(GetC(GetC(B_944, "cfg", ref _ic947[217]), "extra", ref _ic947[218]), "draw", ref _mc948[98], B_944, D_945, R_946);
}
if (Truthy(GetC(B_944, "top", ref _ic947[219]))) {
Call(topDraw_40, V.Undef, D_945, GetC(B_944, "top", ref _ic947[220]));
}
if (Truthy(GetC(B_944, "sh", ref _ic947[221]))) {
Call(fixDraw_32, V.Undef, D_945, GetC(B_944, "sh", ref _ic947[222]));
}
return default;
}, 2, "draw", false)).V;
}, 1, "", true);
isTag_42 = Fn((V _arrowThis956, int _argc949, V t_955, V _a952, V _a953, V _a954, V[] _rest950) => {
return Fn((V _arrowThis964, int _argc957, V q_963, V _a960, V _a961, V _a962, V[] _rest958) => {
IC[] _ic965 = _ic;
return (SEq(GetC(q_963, "tag", ref _ic965[223]), t_955) ? V.True : V.False);
}, 1, "", true);
}, 1, "", true);
SEPALS_43 = Fn((V _arrowThis977, int _argc966, V S_972, V fill_973, V n_974, V ph_975, V[] _rest967) => {
V par_976 = default;
par_976 = (_argc966 > 4 ? _rest967[0] : V.Undef);
return Array_from(Lit(ref _sh[15], _ln[15], n_974), Fn((V _arrowThis986, int _argc978, V __984, V i_985, V _a982, V _a983, V[] _rest979) => {
return Lit(ref _sh[17], _ln[17], Add(ph_975, ((V)(((ToNum(i_985) * TAU_22) / ToNum(n_974))))), ((V)(JsStrBuf.Begin().S("s").V(i_985).End())), Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[16], _ln[16], fill_973), par_976));
}, 2, "", true));
}, 5, "", true);
sepalDraw_44 = Fn((V _arrowThis997, int _argc987, V D_993, V list_994, V P_995, V o_996, V[] _rest988) => {
MC[] _mc1001 = _mc;
IC[] _ic1002 = _ic;
V cf_998 = default;
V up0_999 = default;
V L_1000 = default;
cf_998 = Call(clamp_16, V.Undef, InvokeC(D_993, "bv", ref _mc1001[99], ((V)("crf"))), ((V)((-0.5))), ((V)(1.2)));
up0_999 = GetC(o_996, "up", ref _ic1002[224]);
o_996 = Object_assign(NewObj(0).V, o_996, Lit(ref _sh[18], _ln[18], ((V)((ToNum(GetC(o_996, "R", ref _ic1002[225])) * (1D + (0.28 * ToNum(cf_998)))))), ((V)(((ToNum(up0_999) * (1D - (0.55 * ToNum(cf_998)))) + (LtN(cf_998, 0D) ? ((-ToNum(cf_998)) * 3D) : 0D))))));
L_1000 = InvokeC(InvokeC(list_994, "map", ref _mc1001[103], Fn((V _arrowThis1020, int _argc1013, V s_1019, V _a1016, V _a1017, V _a1018, V[] _rest1014) => {
MC[] _mc1042 = _mc;
IC[] _ic1031 = _ic;
V a_1021 = default;
V w_1022 = default;
V R_1023 = default;
V tip_1024 = default;
V c1_1025 = default;
V c2_1026 = default;
V m_1027 = default;
V s1_1028 = default;
V s2_1029 = default;
V C_1030 = default;
a_1021 = Add(GetC(s_1019, "a", ref _ic1031[228]), GetC(o_996, "spin", ref _ic1031[229]));
w_1022 = GetC(o_996, "w", ref _ic1031[230]);
R_1023 = GetC(o_996, "R", ref _ic1031[231]);
tip_1024 = Arr(((V)((50D + (ToNum(R_1023) * FdLibm.Cos(ToNum(a_1021)))))), ((V)((ToNum(GetC(o_996, "y", ref _ic1031[232])) - ToNum(GetC(o_996, "up", ref _ic1031[233]))))), ((V)((ToNum(R_1023) * FdLibm.Sin(ToNum(a_1021))))));
c1_1025 = Arr(((V)((50D + (ToNum(GetC(o_996, "r0", ref _ic1031[234])) * FdLibm.Cos((ToNum(a_1021) - ToNum(w_1022))))))), GetC(o_996, "y", ref _ic1031[235]), ((V)((ToNum(GetC(o_996, "r0", ref _ic1031[236])) * FdLibm.Sin((ToNum(a_1021) - ToNum(w_1022)))))));
c2_1026 = Arr(((V)((50D + (ToNum(GetC(o_996, "r0", ref _ic1031[237])) * FdLibm.Cos(ToNum(Add(a_1021, w_1022))))))), GetC(o_996, "y", ref _ic1031[238]), ((V)((ToNum(GetC(o_996, "r0", ref _ic1031[239])) * FdLibm.Sin(ToNum(Add(a_1021, w_1022)))))));
m_1027 = (GetC(o_996, "mid", ref _ic1031[240]) is var _t1032 && Truthy(_t1032) ? _t1032 : ((V)(0.5)));
s1_1028 = Arr(((V)((50D + ((ToNum(R_1023) * ToNum(m_1027)) * FdLibm.Cos((ToNum(a_1021) - (ToNum(w_1022) * 0.55))))))), ((V)((ToNum(GetC(o_996, "y", ref _ic1031[241])) - ((ToNum(GetC(o_996, "up", ref _ic1031[242])) * ToNum(m_1027)) * 0.6)))), ((V)(((ToNum(R_1023) * ToNum(m_1027)) * FdLibm.Sin((ToNum(a_1021) - (ToNum(w_1022) * 0.55)))))));
s2_1029 = Arr(((V)((50D + ((ToNum(R_1023) * ToNum(m_1027)) * FdLibm.Cos(ToNum(Add(a_1021, ((V)((ToNum(w_1022) * 0.55)))))))))), ((V)((ToNum(GetC(o_996, "y", ref _ic1031[243])) - ((ToNum(GetC(o_996, "up", ref _ic1031[244])) * ToNum(m_1027)) * 0.6)))), ((V)(((ToNum(R_1023) * ToNum(m_1027)) * FdLibm.Sin(ToNum(Add(a_1021, ((V)((ToNum(w_1022) * 0.55))))))))));
C_1030 = Arr(((V)(50D)), Add(GetC(o_996, "y", ref _ic1031[245]), (GetC(o_996, "dip", ref _ic1031[246]) is var _t1033 && Truthy(_t1033) ? _t1033 : ((V)(0D)))), ((V)(0D)));
InvokeC(GetC(s_1019, "e", ref _ic1031[247]), "setAttribute", ref _mc1042[101], ((V)("d")), Call(polyW_13, V.Undef, InvokeC(Arr(C_1030, c1_1025, s1_1028, tip_1024, s2_1029, c2_1026), "map", ref _mc1042[100], Fn((V _arrowThis1041, int _argc1034, V p_1040, V _a1037, V _a1038, V _a1039, V[] _rest1035) => {
return Call(P_995, V.Undef, GetI(p_1040, 0), GetI(p_1040, 1), GetI(p_1040, 2));
}, 1, "", true))));
return Lit(ref _sh[19], _ln[19], GetC(s_1019, "id", ref _ic1031[248]), GetC(s_1019, "e", ref _ic1031[249]), InvokeC(D_993, "Z3", ref _mc1042[102], GetI(tip_1024, 0), GetI(tip_1024, 1), GetI(tip_1024, 2)));
return default;
}, 1, "", true)), "sort", ref _mc1001[104], Fn((V _arrowThis1011, int _argc1003, V a_1009, V b_1010, V _a1007, V _a1008, V[] _rest1004) => {
IC[] _ic1012 = _ic;
return ((V)((ToNum(GetC(a_1009, "z", ref _ic1012[226])) - ToNum(GetC(b_1010, "z", ref _ic1012[227])))));
}, 2, "", true));
return L_1000;
return default;
}, 4, "", true);
SetC(M_9, "bing", Call(FRUIT_41, V.Undef, Lit(ref _sh[21], _ln[21], ((V)(62D)), ((V)("fix")), ((V)(32D)), Lit(ref _sh[20], _ln[20], ((V)(50D)), ((V)(34.8)), ((V)(0.14))))), ref _ic61[250]);
SetC(M_9, "clemmy", Call(FRUIT_41, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(63D)), ((V)("fix")), ((V)(33D)), Lit(ref _sh[22], _ln[22], Fn((V _arrowThis1049, int _argc1043, V _a1045, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
return (false ? V.True : V.False);
}, 0, "pred", true), ((V)(1D))), Arr(((V)(52D)), ((V)(73D))), Lit(ref _sh[23], _ln[23], ((V)(120D)), ((V)("#e2701a")), ((V)(0.6)), ((V)(0.55)), ((V)(4.2)), ((V)(4D))), Lit(ref _sh[24], _ln[24], ((V)(50D)), ((V)(36.4)), ((V)(0.14))))), ref _ic61[251]);
SetC(M_9, "appy", Call(FRUIT_41, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(62D)), ((V)("fix")), ((V)(33D)), Lit(ref _sh[26], _ln[26], Call(isTag_42, V.Undef, ((V)("ellipse"))), Arr(((V)(0D)), ((V)(2.6)))), Fn((V _arrowThis1057, int _argc1050, V q_1056, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
IC[] _ic1058 = _ic;
return (Call(inDc_49, V.Undef, q_1056) is var _t1059 && !Truthy(_t1059) ? _t1059 : (!SEqS(GetC(q_1056, "tag", ref _ic1058[252]), "ellipse") ? V.True : V.False));
}, 1, "hide", true), Arr(((V)(51D)), ((V)(71D))), Lit(ref _sh[27], _ln[27], ((V)(26D)), ((V)("#f2ffd0")), ((V)(0.8)), ((V)(0.5)), ((V)(7D)), ((V)(5D))), Lit(ref _sh[28], _ln[28], ((V)(50D)), ((V)(33D)), ((V)(0.14))), NewObj(2).Put("setup", Fn((V _self1060, int _argc1061, V S_1067, V B_1068, V _a1065, V _a1066, V[] _rest1062) => {
MC[] _mc1069 = _mc;
IC[] _ic1070 = _ic;
if (_self1060.IsNullish) _self1060 = GlobalV;
SetC(B_1068, "cav", InvokeC(S_1067, "path", ref _mc1069[105], Lit(ref _sh[29], _ln[29], ((V)("none")), ((V)("#4e8a26")), ((V)(1.2)), ((V)("round")), ((V)(0.45)))), ref _ic1070[253]);
return default;
}, 2, "setup", false)).Put("draw", Fn((V _self1071, int _argc1072, V B_1078, V D_1079, V R_1080, V _a1077, V[] _rest1073) => {
MC[] _mc1092 = _mc;
IC[] _ic1091 = _ic;
V P_1081 = default;
V Q_1082 = default;
if (_self1071.IsNullish) _self1071 = GlobalV;
P_1081 = Call(PEL_26, V.Undef, D_1079, ((V)(0.3)), ((V)(50D)), ((V)(34.5)));
Q_1082 = InvokeC(InvokeC(GetC(SN_8, "h", ref _ic1091[254]), "frontArc", ref _mc1092[106], D_1079, ((V)(6D)), ((V)(34.5)), ((V)(48D))), "map", ref _mc1092[107], Fn((V _arrowThis1090, int _argc1083, V f_1089, V _a1086, V _a1087, V _a1088, V[] _rest1084) => {
return Call(P_1081, V.Undef, ((V)((50D + (6D * FdLibm.Sin(ToNum(f_1089)))))), ((V)(34.5)), ((V)((6D * FdLibm.Cos(ToNum(f_1089))))));
}, 1, "", true));
Call(SA_23, V.Undef, GetC(B_1078, "cav", ref _ic1091[255]), ((V)("d")), (GtN(GetLen(Q_1082), 1D) ? Call(runs_15, V.Undef, Q_1082, InvokeC(Q_1082, "map", ref _mc1092[108], Fn((V _arrowThis1099, int _argc1093, V _a1095, V _a1096, V _a1097, V _a1098, V[] _rest1094) => {
return (true ? V.True : V.False);
}, 0, "", true))) : ((V)("M0 0"))));
return default;
}, 3, "draw", false)).V)), ref _ic61[256]);
SetC(M_9, "blueby", Call(FRUIT_41, V.Undef, Lit(ref _sh[35], _ln[35], ((V)(63D)), ((V)("fix")), ((V)(33D)), Fn((V _arrowThis1106, int _argc1100, V _a1102, V _a1103, V _a1104, V _a1105, V[] _rest1101) => {
return (true ? V.True : V.False);
}, 0, "fix", true), NewObj(2).Put("setup", Fn((V _self1107, int _argc1108, V S_1114, V B_1115, V R_1116, V _a1113, V[] _rest1109) => {
MC[] _mc1129 = _mc;
IC[] _ic1139 = _ic;
V cr_1117 = default;
V st_1118 = default;
V F_1119 = default;
if (_self1107.IsNullish) _self1107 = GlobalV;
cr_1117 = InvokeC(S_1114, "hide", ref _mc1129[110], Fn((V _arrowThis1127, int _argc1120, V q_1126, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
MC[] _mc1128 = _mc;
return InvokeC(S_1114, "dk", ref _mc1128[109], q_1126, ((V)("cr")));
}, 1, "", true));
st_1118 = InvokeC(cr_1117, "find", ref _mc1129[111], Fn((V _arrowThis1137, int _argc1130, V q_1136, V _a1133, V _a1134, V _a1135, V[] _rest1131) => {
IC[] _ic1138 = _ic;
return (SEqS(GetC(q_1136, "tag", ref _ic1138[257]), "path") ? V.True : V.False);
}, 1, "", true));
F_1119 = (Truthy(st_1118) ? InvokeC(S_1114, "f", ref _mc1129[112], st_1118) : ((V)("#3a4296")));
SetC(B_1115, "CG", InvokeC(S_1114, "g", ref _mc1129[113]), ref _ic1139[258]);
SetC(B_1115, "sep", Call(SEPALS_43, V.Undef, S_1114, F_1119, ((V)(5D)), ((V)(((-System.Math.PI) / 2D))), GetC(B_1115, "CG", ref _ic1139[259])), ref _ic1139[260]);
SetC(B_1115, "hole", Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], ((V)("#26296a"))), GetC(B_1115, "CG", ref _ic1139[261])), ref _ic1139[262]);
SetC(B_1115, "roll", Call(ROLLF_28, V.Undef, R_1116, ((V)(61D))), ref _ic1139[263]);
return default;
}, 3, "setup", false)).Put("draw", Fn((V _self1140, int _argc1141, V B_1147, V D_1148, V _a1145, V _a1146, V[] _rest1142) => {
MC[] _mc1152 = _mc;
IC[] _ic1153 = _ic;
double spin_1149 = 0;
V P_1150 = default;
V L_1151 = default;
if (_self1140.IsNullish) _self1140 = GlobalV;
spin_1149 = ((ToNum(Call(clamp_16, V.Undef, InvokeC(D_1148, "bv", ref _mc1152[114], ((V)("stw"))), ((V)((-1D))), ((V)(1D)))) * System.Math.PI) * 0.4);
P_1150 = Call(PEL_26, V.Undef, D_1148, ((V)(0.45)), ((V)(50D)), ((V)(38.3)));
L_1151 = Call(sepalDraw_44, V.Undef, D_1148, GetC(B_1147, "sep", ref _ic1153[264]), P_1150, Lit(ref _sh[32], _ln[32], ((V)(38.3)), ((V)(12.5)), ((V)(4.6)), ((V)(0.62)), ((V)(1.6)), ((V)(spin_1149)), ((V)(0.45))));
InvokeC(SN_8, "order", ref _mc1152[116], GetC(B_1147, "CG", ref _ic1153[265]), InvokeC(L_1151, "concat", ref _mc1152[115], Arr(Lit(ref _sh[33], _ln[33], ((V)("h")), GetC(B_1147, "hole", ref _ic1153[266])))));
InvokeC(GetC(B_1147, "hole", ref _ic1153[267]), "setAttribute", ref _mc1152[117], ((V)("d")), Call(polyW_13, V.Undef, Array_from(Lit(ref _sh[34], _ln[34], ((V)(20D))), Fn((V _arrowThis1162, int _argc1154, V __1160, V k_1161, V _a1158, V _a1159, V[] _rest1155) => {
double f_1163 = 0;
f_1163 = ((ToNum(k_1161) / 20D) * TAU_22);
return Call(P_1150, V.Undef, ((V)((50D + (4.2 * FdLibm.Cos(f_1163))))), ((V)(38D)), ((V)((4.2 * FdLibm.Sin(f_1163)))));
return default;
}, 2, "", true))));
return default;
}, 2, "draw", false)).V)), ref _ic61[268]);
SetC(M_9, "coco", Call(FRUIT_41, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(61D)), ((V)("fix")), ((V)(33D)), Lit(ref _sh[36], _ln[36], Call(isTag_42, V.Undef, ((V)("circle")))), Fn((V _arrowThis1171, int _argc1164, V q_1170, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
IC[] _ic1172 = _ic;
return (Call(inDc_49, V.Undef, q_1170) is var _t1173 && !Truthy(_t1173) ? _t1173 : (SEqS(GetC(q_1170, "tag", ref _ic1172[269]), "path") ? V.True : V.False));
}, 1, "hide", true), Arr(((V)(50D)), ((V)(71D))), Lit(ref _sh[37], _ln[37], ((V)(150D)), ((V)("#5a3820")), ((V)(0.6)), ((V)(0.55)), ((V)(3.4)), ((V)(7D))), NewObj(2).Put("setup", Fn((V _self1174, int _argc1175, V S_1181, V B_1182, V R_1183, V _a1180, V[] _rest1176) => {
IC[] _ic1184 = _ic;
if (_self1174.IsNullish) _self1174 = GlobalV;
SetC(B_1182, "roll", Call(ROLLF_28, V.Undef, R_1183, ((V)(59D))), ref _ic1184[270]);
SetC(B_1182, "pre", Fn((V _arrowThis1192, int _argc1185, V P_1191, V _a1188, V _a1189, V _a1190, V[] _rest1186) => {
IC[] _ic1194 = _ic;
V k_1193 = default;
k_1193 = Call(clamp_16, V.Undef, (((V)(ToNum(GetC(P_1191, "rig", ref _ic1194[271])))) is var _t1195 && Truthy(_t1195) ? _t1195 : ((V)(0D))), ((V)(0D)), ((V)(1D)));
if (LtN(k_1193, 0.01)) {
return P_1191;
}
if (GtN(k_1193, 0.5)) {
SetC(GetC(S_1181, "I", ref _ic1194[272]), "ms", V.Null, ref _ic1194[273]);
}
return Object_assign(NewObj(0).V, P_1191, Lit(ref _sh[38], _ln[38], ((V)((ToNum((((V)(ToNum(GetC(P_1191, "sq", ref _ic1194[274])))) is var _t1196 && Truthy(_t1196) ? _t1196 : ((V)(0D)))) * (1D - ToNum(k_1193))))), ((V)((ToNum((((V)(ToNum(GetC(P_1191, "bend", ref _ic1194[275])))) is var _t1197 && Truthy(_t1197) ? _t1197 : ((V)(0D)))) * (1D - ToNum(k_1193))))), ((V)((ToNum((((V)(ToNum(GetC(P_1191, "lean", ref _ic1194[276])))) is var _t1198 && Truthy(_t1198) ? _t1198 : ((V)(0D)))) * (1D - ToNum(k_1193))))), Add((((V)(ToNum(GetC(P_1191, "tilt", ref _ic1194[277])))) is var _t1199 && Truthy(_t1199) ? _t1199 : ((V)(0D))), ((V)(((ToNum((((V)(ToNum(GetC(P_1191, "lean", ref _ic1194[278])))) is var _t1200 && Truthy(_t1200) ? _t1200 : ((V)(0D)))) * 0.8) * ToNum(k_1193)))))));
return default;
}, 1, "", true), ref _ic1184[279]);
return default;
}, 3, "setup", false)).Put("draw", Fn((V _self1201, int _argc1202, V _a1204, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
if (_self1201.IsNullish) _self1201 = GlobalV;

return default;
}, 0, "draw", false)).V)), ref _ic61[280]);
SetC(M_9, "perry", Call(FRUIT_41, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(65D)), ((V)("fix")), ((V)(30D)), Lit(ref _sh[40], _ln[40], Call(isTag_42, V.Undef, ((V)("ellipse"))), Arr(((V)(0D)), ((V)(2.8)))), Fn((V _arrowThis1215, int _argc1208, V q_1214, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
IC[] _ic1216 = _ic;
return (Call(inDc_49, V.Undef, q_1214) is var _t1217 && !Truthy(_t1217) ? _t1217 : (SEqS(GetC(q_1214, "tag", ref _ic1216[281]), "circle") ? V.True : V.False));
}, 1, "hide", true), Arr(((V)(54D)), ((V)(74D))), Lit(ref _sh[41], _ln[41], ((V)(70D)), ((V)("#8a9a3a")), ((V)(0.65)), ((V)(0.5)), ((V)(5D)), ((V)(9D))), Lit(ref _sh[42], _ln[42], ((V)(50D)), ((V)(27D)), ((V)(0.14))))), ref _ic61[282]);
SetC(M_9, "grana", Call(FRUIT_41, V.Undef, Lit(ref _sh[54], _ln[54], ((V)(63D)), ((V)("fix")), ((V)(33D)), Lit(ref _sh[44], _ln[44], Fn((V _arrowThis1224, int _argc1218, V _a1220, V _a1221, V _a1222, V _a1223, V[] _rest1219) => {
return (false ? V.True : V.False);
}, 0, "pred", true), ((V)(1D))), Lit(ref _sh[45], _ln[45], InvokeC(Arr(((V)((-5D))), ((V)((-3D))), ((V)((-1D))), ((V)(1D)), ((V)(3D)), ((V)(5D))), "map", ref _mc1233[118], Fn((V _arrowThis1232, int _argc1225, V k_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
return ((V)(((ToNum(k_1231) * System.Math.PI) / 6D)));
}, 1, "", true)), ((V)(40D)), ((V)(84D)), ((V)("#a81e2e")), ((V)(0.3)), ((V)(1.1))), NewObj(2).Put("setup", Fn((V _self1234, int _argc1235, V S_1241, V B_1242, V _a1239, V _a1240, V[] _rest1236) => {
MC[] _mc1254 = _mc;
IC[] _ic1255 = _ic;
V cr_1243 = default;
V F_1244 = default;
if (_self1234.IsNullish) _self1234 = GlobalV;
cr_1243 = InvokeC(S_1241, "hide", ref _mc1254[120], Fn((V _arrowThis1252, int _argc1245, V q_1251, V _a1248, V _a1249, V _a1250, V[] _rest1246) => {
MC[] _mc1253 = _mc;
return InvokeC(S_1241, "dk", ref _mc1253[119], q_1251, ((V)("cr")));
}, 1, "", true));
F_1244 = (Truthy(GetLen(cr_1243)) ? InvokeC(S_1241, "f", ref _mc1254[121], GetI(cr_1243, 0)) : ((V)("#b02a34")));
SetC(B_1242, "CG", InvokeC(S_1241, "g", ref _mc1254[122]), ref _ic1255[283]);
SetC(B_1242, "neck", Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[46], _ln[46], F_1244), GetC(B_1242, "CG", ref _ic1255[284])), ref _ic1255[285]);
SetC(B_1242, "open", Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[47], _ln[47], ((V)("#5a0e18"))), GetC(B_1242, "CG", ref _ic1255[286])), ref _ic1255[287]);
SetC(B_1242, "rim", Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[48], _ln[48], ((V)("none")), ((V)("#e86a6a")), ((V)(0.6)), ((V)(0.6))), GetC(B_1242, "CG", ref _ic1255[288])), ref _ic1255[289]);
SetC(B_1242, "sep", Call(SEPALS_43, V.Undef, S_1241, F_1244, ((V)(6D)), ((V)((((-System.Math.PI) / 2D) + (System.Math.PI / 6D)))), GetC(B_1242, "CG", ref _ic1255[290])), ref _ic1255[291]);
return default;
}, 2, "setup", false)).Put("draw", Fn((V _self1256, int _argc1257, V B_1263, V D_1264, V _a1261, V _a1262, V[] _rest1258) => {
MC[] _mc1290 = _mc;
IC[] _ic1291 = _ic;
V P_1265 = default;
V ring_1266 = default;
double spin_1267 = 0;
V L_1268 = default;
V bk_1269 = default;
V fr_1270 = default;
if (_self1256.IsNullish) _self1256 = GlobalV;
P_1265 = Call(PEL_26, V.Undef, D_1264, ((V)(0.3)), ((V)(50D)), ((V)(31D)));
ring_1266 = Fn((V _arrowThis1279, int _argc1271, V r_1277, V y_1278, V _a1275, V _a1276, V[] _rest1272) => {
return Array_from(Lit(ref _sh[49], _ln[49], ((V)(24D))), Fn((V _arrowThis1288, int _argc1280, V __1286, V k_1287, V _a1284, V _a1285, V[] _rest1281) => {
double f_1289 = 0;
f_1289 = ((ToNum(k_1287) / 24D) * TAU_22);
return Call(P_1265, V.Undef, ((V)((50D + (ToNum(r_1277) * FdLibm.Cos(f_1289))))), y_1278, ((V)((ToNum(r_1277) * FdLibm.Sin(f_1289)))));
return default;
}, 2, "", true));
}, 2, "", true);
spin_1267 = ((ToNum(Call(clamp_16, V.Undef, InvokeC(D_1264, "bv", ref _mc1290[123], ((V)("stw"))), ((V)((-1D))), ((V)(1D)))) * System.Math.PI) * 0.35);
InvokeC(GetC(B_1263, "neck", ref _ic1291[292]), "setAttribute", ref _mc1290[126], ((V)("d")), InvokeC(D_1264, "hull", ref _mc1290[125], InvokeC(Call(ring_1266, V.Undef, ((V)(7.4)), ((V)(36D))), "concat", ref _mc1290[124], Call(ring_1266, V.Undef, ((V)(6.1)), ((V)(31D))))));
InvokeC(GetC(B_1263, "open", ref _ic1291[293]), "setAttribute", ref _mc1290[127], ((V)("d")), Call(polyW_13, V.Undef, Call(ring_1266, V.Undef, ((V)(4.6)), ((V)(30.9)))));
InvokeC(GetC(B_1263, "rim", ref _ic1291[294]), "setAttribute", ref _mc1290[128], ((V)("d")), Call(polyW_13, V.Undef, Call(ring_1266, V.Undef, ((V)(6.1)), ((V)(31D)))));
L_1268 = Call(sepalDraw_44, V.Undef, D_1264, GetC(B_1263, "sep", ref _ic1291[295]), P_1265, Lit(ref _sh[50], _ln[50], ((V)(31D)), ((V)(9.6)), ((V)(4.2)), ((V)(0.42)), ((V)(7D)), ((V)(spin_1267)), ((V)(0.5)), ((V)(0D))));
bk_1269 = InvokeC(L_1268, "filter", ref _mc1290[129], Fn((V _arrowThis1299, int _argc1292, V o_1298, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
IC[] _ic1300 = _ic;
return (LtN(GetC(o_1298, "z", ref _ic1300[296]), 0D) ? V.True : V.False);
}, 1, "", true));
fr_1270 = InvokeC(L_1268, "filter", ref _mc1290[130], Fn((V _arrowThis1308, int _argc1301, V o_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
IC[] _ic1309 = _ic;
return (GeN(GetC(o_1307, "z", ref _ic1309[297]), 0D) ? V.True : V.False);
}, 1, "", true));
InvokeC(SN_8, "order", ref _mc1290[132], GetC(B_1263, "CG", ref _ic1291[298]), InvokeC(bk_1269, "concat", ref _mc1290[131], Arr(Lit(ref _sh[51], _ln[51], ((V)("n")), GetC(B_1263, "neck", ref _ic1291[299])), Lit(ref _sh[52], _ln[52], ((V)("o")), GetC(B_1263, "open", ref _ic1291[300])), Lit(ref _sh[53], _ln[53], ((V)("r")), GetC(B_1263, "rim", ref _ic1291[301]))), fr_1270));
return default;
}, 2, "draw", false)).V)), ref _ic61[302]);
SetC(M_9, "mangie", Call(FRUIT_41, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(61D)), ((V)("fix")), ((V)(30D)), ((V)(0.85)), ((V)("mid")), Lit(ref _sh[55], _ln[55], Call(isTag_42, V.Undef, ((V)("ellipse"))), Arr(((V)(0D)), ((V)(System.Math.PI)))), Fn((V _arrowThis1317, int _argc1310, V q_1316, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
IC[] _ic1318 = _ic;
return (Call(inDc_49, V.Undef, q_1316) is var _t1319 && !Truthy(_t1319) ? _t1319 : (SEqS(GetC(q_1316, "tag", ref _ic1318[303]), "circle") ? V.True : V.False));
}, 1, "hide", true), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[56], _ln[56], ((V)(30D)), ((V)("#fff6c8")), ((V)(0.7)), ((V)(0.5)), ((V)(6.5)), ((V)(13D))), Lit(ref _sh[57], _ln[57], ((V)(47.6)), ((V)(30.6)), ((V)(0.12))))), ref _ic61[304]);
SetC(M_9, "razzy", Call(FRUIT_41, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(59D)), ((V)("fix")), ((V)(30D)), Lit(ref _sh[59], _ln[59], Fn((V _arrowThis1326, int _argc1320, V _a1322, V _a1323, V _a1324, V _a1325, V[] _rest1321) => {
return (false ? V.True : V.False);
}, 0, "pred", true), ((V)(1D))), NewObj(2).Put("setup", Fn((V _self1327, int _argc1328, V S_1334, V B_1335, V R_1336, V _a1333, V[] _rest1329) => {
MC[] _mc1353 = _mc;
IC[] _ic1382 = _ic;
V gr_1337 = default;
V GF_1338 = default;
V cr_1339 = default;
V CF_1340 = default;
V DR_1341 = default;
V nf_1342 = default;
double row_1343 = 0;
if (_self1327.IsNullish) _self1327 = GlobalV;
gr_1337 = InvokeC(S_1334, "hide", ref _mc1353[134], Fn((V _arrowThis1351, int _argc1344, V q_1350, V _a1347, V _a1348, V _a1349, V[] _rest1345) => {
MC[] _mc1352 = _mc;
return InvokeC(S_1334, "dk", ref _mc1352[133], q_1350, ((V)("gr")));
}, 1, "", true));
GF_1338 = (Truthy(GetLen(gr_1337)) ? InvokeC(S_1334, "f", ref _mc1353[135], GetI(gr_1337, 0)) : ((V)("#ec3a6c")));
cr_1339 = InvokeC(S_1334, "hide", ref _mc1353[137], Fn((V _arrowThis1361, int _argc1354, V q_1360, V _a1357, V _a1358, V _a1359, V[] _rest1355) => {
MC[] _mc1362 = _mc;
return InvokeC(S_1334, "dk", ref _mc1362[136], q_1360, ((V)("cr")));
}, 1, "", true));
CF_1340 = (Truthy(GetC((InvokeC(cr_1339, "find", ref _mc1353[140], Fn((V _arrowThis1379, int _argc1372, V q_1378, V _a1375, V _a1376, V _a1377, V[] _rest1373) => {
IC[] _ic1380 = _ic;
return (SEqS(GetC(q_1378, "tag", ref _ic1380[306]), "path") ? V.True : V.False);
}, 1, "", true)) is var _t1381 && Truthy(_t1381) ? _t1381 : NewObj(0).V), "e", ref _ic1382[307])) ? InvokeC(S_1334, "f", ref _mc1353[139], InvokeC(cr_1339, "find", ref _mc1353[138], Fn((V _arrowThis1370, int _argc1363, V q_1369, V _a1366, V _a1367, V _a1368, V[] _rest1364) => {
IC[] _ic1371 = _ic;
return (SEqS(GetC(q_1369, "tag", ref _ic1371[305]), "path") ? V.True : V.False);
}, 1, "", true))) : ((V)("#6ab83a")));
DR_1341 = Arr();
nf_1342 = Fn((V _arrowThis1391, int _argc1383, V f_1389, V y_1390, V _a1387, V _a1388, V[] _rest1384) => {
MC[] _mc1393 = _mc;
double x_1392 = 0;
if ((FdLibm.Cos(ToNum(f_1389)) < 0.3)) {
return (false ? V.True : V.False);
}
x_1392 = (50D + ((ToNum(InvokeC(R_1336, "rT", ref _mc1393[141], y_1390)) - 1.6) * FdLibm.Sin(ToNum(f_1389))));
return ((((Hypot((x_1392 - 40D), (ToNum(y_1390) - 56D)) < 5.6) || (Hypot((x_1392 - 60D), (ToNum(y_1390) - 56D)) < 5.6)) || (Hypot((x_1392 - 50D), (ToNum(y_1390) - 63.5)) < 4.2)) ? V.True : V.False);
return default;
}, 2, "", true);
row_1343 = 0D;
{
double y_1394 = 0;
y_1394 = 34.5;
while (true) {
if (!((y_1394 < 87D))) break;
double r_1396 = 0;
double n_1397 = 0;
r_1396 = Max(0D, (ToNum(InvokeC(R_1336, "rT", ref _mc1353[142], ((V)(y_1394)))) - 1.6));
n_1397 = Max(1D, Round(((TAU_22 * r_1396) / 8.2)));
{
double i_1398 = 0;
i_1398 = 0D;
while (true) {
if (!((i_1398 < n_1397))) break;
double f_1400 = 0;
double yy_1401 = 0;
f_1400 = ((((i_1398 + ((row_1343 % 2D) * 0.5)) + ((ToNum(Call(rnd_19, V.Undef, ((V)(((y_1394 * 3D) + i_1398))))) - 0.5) * 0.2)) / n_1397) * TAU_22);
yy_1401 = (y_1394 + ((ToNum(Call(rnd_19, V.Undef, ((V)(((y_1394 * 5D) + i_1398))))) - 0.5) * 1.2));
if (!(Truthy(Call(nf_1342, V.Undef, ((V)(f_1400)), ((V)(yy_1401)))))) {
PushC(DR_1341, ref _mc1353[143], Lit(ref _sh[60], _ln[60], ((V)(f_1400)), ((V)(yy_1401)), ((V)(((0.93 + (ToNum(Call(rnd_19, V.Undef, ((V)((y_1394 + (i_1398 * 1.7)))))) * 0.12)) * ((y_1394 > 82D) ? 0.8 : 1D))))));
}
i_1398++;
}
}
y_1394 = (y_1394 + 6.3);
row_1343++;
}
}
SetC(B_1335, "DR", DR_1341, ref _ic1382[308]);
SetC(B_1335, "DG", InvokeC(S_1334, "g", ref _mc1353[144]), ref _ic1382[309]);
InvokeC(GetC(B_1335, "DG", ref _ic1382[310]), "setAttribute", ref _mc1353[145], ((V)("data-ol")), ((V)(0.8)));
SetC(B_1335, "pool", InvokeC(DR_1341, "map", ref _mc1353[146], Fn((V _arrowThis1408, int _argc1402, V _a1404, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
IC[] _ic1409 = _ic;
return Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[61], _ln[61], GF_1338, ((V)("M0 0"))), GetC(B_1335, "DG", ref _ic1409[311]));
}, 0, "", true)), ref _ic1382[312]);
SetC(B_1335, "CG", InvokeC(S_1334, "g", ref _mc1353[147]), ref _ic1382[313]);
SetC(B_1335, "stalk", Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[62], _ln[62], ((V)("#5a9a2a"))), GetC(B_1335, "CG", ref _ic1382[314])), ref _ic1382[315]);
SetC(B_1335, "sep", Call(SEPALS_43, V.Undef, S_1334, CF_1340, ((V)(6D)), ((V)(((-System.Math.PI) / 2D))), GetC(B_1335, "CG", ref _ic1382[316])), ref _ic1382[317]);
return default;
}, 3, "setup", false)).Put("draw", Fn((V _self1410, int _argc1411, V B_1417, V D_1418, V R_1419, V _a1416, V[] _rest1412) => {
MC[] _mc1425 = _mc;
IC[] _ic1426 = _ic;
V jg_1420 = default;
V L_1421 = default;
double rr_1422 = 0;
V P_1423 = default;
double spin_1424 = 0;
if (_self1410.IsNullish) _self1410 = GlobalV;
jg_1420 = Call(clamp_16, V.Undef, InvokeC(D_1418, "bv", ref _mc1425[148], ((V)("jig"))), ((V)(0D)), ((V)(1.5)));
L_1421 = Arr();
rr_1422 = (4.25 * ToNum(GetC(D_1418, "kS", ref _ic1426[318])));
InvokeC(GetC(B_1417, "DR", ref _ic1426[323]), "forEach", ref _mc1425[153], Fn((V _arrowThis1435, int _argc1427, V o_1433, V i_1434, V _a1431, V _a1432, V[] _rest1428) => {
MC[] _mc1440 = _mc;
IC[] _ic1439 = _ic;
double j_1436 = 0;
V p_1437 = default;
V fz_1438 = default;
j_1436 = ((ToNum(jg_1420) * 0.5) * FdLibm.Sin(((ToNum(GetC(D_1418, "ts", ref _ic1439[319])) * 19D) + (ToNum(i_1434) * 1.3))));
p_1437 = InvokeC(R_1419, "at", ref _mc1440[149], GetC(o_1433, "f", ref _ic1439[320]), GetC(o_1433, "y", ref _ic1439[321]), ((V)(((-1.6) + j_1436))));
fz_1438 = Invoke(D_1418, "facing", GetI(p_1437, 0), GetI(p_1437, 1), GetI(p_1437, 2), GetI(p_1437, 3), GetI(p_1437, 4), GetI(p_1437, 5));
if (LtN(fz_1438, (-0.15))) {
return default;
}
PushC(L_1421, ref _mc1440[152], Lit(ref _sh[63], _ln[63], InvokeC(D_1418, "P3", ref _mc1440[150], GetI(p_1437, 0), GetI(p_1437, 1), GetI(p_1437, 2)), InvokeC(D_1418, "Z3", ref _mc1440[151], GetI(p_1437, 0), GetI(p_1437, 1), GetI(p_1437, 2)), GetC(o_1433, "s", ref _ic1439[322])));
return default;
}, 2, "", true));
InvokeC(L_1421, "sort", ref _mc1425[154], Fn((V _arrowThis1449, int _argc1441, V a_1447, V b_1448, V _a1445, V _a1446, V[] _rest1442) => {
IC[] _ic1450 = _ic;
return ((V)((ToNum(GetC(a_1447, "z", ref _ic1450[324])) - ToNum(GetC(b_1448, "z", ref _ic1450[325])))));
}, 2, "", true));
InvokeC(GetC(B_1417, "pool", ref _ic1426[328]), "forEach", ref _mc1425[155], Fn((V _arrowThis1459, int _argc1451, V e_1457, V i_1458, V _a1455, V _a1456, V[] _rest1452) => {
IC[] _ic1461 = _ic;
V o_1460 = default;
o_1460 = GetK(L_1421, i_1458);
Call(SA_23, V.Undef, e_1457, ((V)("d")), (Truthy(o_1460) ? Call(circD_14, V.Undef, GetC(o_1460, "c", ref _ic1461[326]), ((V)((rr_1422 * ToNum(GetC(o_1460, "s", ref _ic1461[327])))))) : ((V)("M0 0"))));
return default;
}, 2, "", true));
P_1423 = Call(PEL_26, V.Undef, D_1418, ((V)(0.38)), ((V)(50D)), ((V)(31D)));
spin_1424 = ((ToNum(Call(clamp_16, V.Undef, InvokeC(D_1418, "bv", ref _mc1425[156], ((V)("stw"))), ((V)((-1D))), ((V)(1D)))) * System.Math.PI) * 0.4);
InvokeC(GetC(B_1417, "stalk", ref _ic1426[330]), "setAttribute", ref _mc1425[158], ((V)("d")), InvokeC(GetC(SN_8, "h", ref _ic1426[329]), "tubeD", ref _mc1425[157], D_1418, Arr(Arr(((V)(50D)), ((V)(31.1)), ((V)(0D))), Arr(((V)(50D)), ((V)(27.3)), ((V)(0D))), Arr(((V)(50.3)), ((V)(23.6)), ((V)(0D)))), Arr(((V)(1.05)), ((V)(1D)), ((V)(0.95)))));
InvokeC(SN_8, "order", ref _mc1425[160], GetC(B_1417, "CG", ref _ic1426[331]), InvokeC(Call(sepalDraw_44, V.Undef, D_1418, GetC(B_1417, "sep", ref _ic1426[333]), P_1423, Lit(ref _sh[65], _ln[65], ((V)(31D)), ((V)(12D)), ((V)(2.6)), ((V)(0.5)), ((V)(1.4)), ((V)(spin_1424)), ((V)(0.5)))), "concat", ref _mc1425[159], Arr(Lit(ref _sh[64], _ln[64], ((V)("st")), GetC(B_1417, "stalk", ref _ic1426[332])))));
return default;
}, 3, "draw", false)).V)), ref _ic61[334]);
NTF_45 = FdLibm.Sin((System.Math.PI * 0.553));
NC_46 = FnTup((V _arrowThis1470, int _argc1462, V t_1468, V cv_1469, V _a1466, V _a1467, V[] _rest1463) => {
return new Tup(((V)((((63D - (8D * ToNum(t_1468))) - ((12D * ToNum(Add(((V)(1D)), (cv_1469 is var _t1471 && Truthy(_t1471) ? _t1471 : ((V)(0D)))))) * FdLibm.Sin((System.Math.PI * ToNum(t_1468))))) + ((12D * ToNum((cv_1469 is var _t1472 && Truthy(_t1472) ? _t1472 : ((V)(0D))))) * NTF_45)))), ((V)((12D + (76D * ToNum(t_1468))))));
}, 2, "", true);
NW_47 = Fn((V _arrowThis1480, int _argc1473, V t_1479, V _a1476, V _a1477, V _a1478, V[] _rest1474) => {
return ((V)((3D + (15.5 * Pow(FdLibm.Sin((System.Math.PI * ToNum(Call(clamp_16, V.Undef, ((V)(((ToNum(t_1479) - 0.02) / 0.96))), ((V)(0D)), ((V)(1D)))))), 0.55)))));
}, 1, "", true);
NT_48 = FnTup((V _arrowThis1489, int _argc1481, V t_1487, V cv_1488, V _a1485, V _a1486, V[] _rest1482) => {
double dx_1490 = 0;
double dy_1491 = 0;
double L_1492 = 0;
dx_1490 = ((-8D) - (((12D * ToNum(Add(((V)(1D)), (cv_1488 is var _t1493 && Truthy(_t1493) ? _t1493 : ((V)(0D)))))) * System.Math.PI) * FdLibm.Cos((System.Math.PI * ToNum(t_1487)))));
dy_1491 = 76D;
L_1492 = Hypot(dx_1490, dy_1491);
return new Tup(((V)((dx_1490 / L_1492))), ((V)((dy_1491 / L_1492))));
return default;
}, 2, "", true);
SetC(M_9, "nana", NewObj(2).Put("setup", Fn((V _self1494, int _argc1495, V S_1501, V _a1498, V _a1499, V _a1500, V[] _rest1496) => {
MC[] _mc1518 = _mc;
IC[] _ic1533 = _ic;
double KZ_1502 = 0;
V ST_1503 = default;
V zAt_1504 = default;
V rd_1505 = default;
V sk_1506 = default;
V skC_1507 = default;
V tip_1508 = default;
if (_self1494.IsNullish) _self1494 = GlobalV;
KZ_1502 = 0.9;
InvokeC(S_1501, "hide", ref _mc1518[162], Fn((V _arrowThis1516, int _argc1509, V q_1515, V _a1512, V _a1513, V _a1514, V[] _rest1510) => {
MC[] _mc1517 = _mc;
return InvokeC(S_1501, "dk", ref _mc1517[161], q_1515);
}, 1, "", true));
ST_1503 = InvokeC(S_1501, "rgrad", ref _mc1518[163], ((V)("nst")), Arr(Arr(((V)(0D)), ((V)("#b8905a"))), Arr(((V)(0.6)), ((V)("#7a5a2a"))), Arr(((V)(1D)), ((V)("#4a3418")))));
zAt_1504 = Fn((V _arrowThis1527, int _argc1519, V x_1525, V y_1526, V _a1523, V _a1524, V[] _rest1520) => {
V t_1528 = default;
Tup c_1529 = default;
Tup T_1530 = default;
V w_1531 = default;
double d_1532 = 0;
t_1528 = Call(clamp_16, V.Undef, ((V)(((ToNum(y_1526) - 12D) / 76D))), ((V)(0D)), ((V)(1D)));
c_1529 = CallT(NC_46, V.Undef, t_1528);
T_1530 = CallT(NT_48, V.Undef, t_1528);
w_1531 = Call(NW_47, V.Undef, t_1528);
d_1532 = ((ToNum(x_1525) - ToNum(c_1529.Get(0))) * ToNum(T_1530.Get(1)));
return ((V)((((d_1532 * d_1532) < (ToNum(w_1531) * ToNum(w_1531))) ? (KZ_1502 * System.Math.Sqrt(((ToNum(w_1531) * ToNum(w_1531)) - (d_1532 * d_1532)))) : 0D)));
return default;
}, 2, "", true);
rd_1505 = InvokeC(S_1501, "path", ref _mc1518[164], Lit(ref _sh[67], _ln[67], ((V)("none")), ((V)("#d9a820")), ((V)(0.9)), ((V)("round")), ((V)(0.6))));
sk_1506 = Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ST_1503), GetC(S_1501, "LG", ref _ic1533[335]));
skC_1507 = Call(el_10, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)("#4a3418"))), GetC(S_1501, "LG", ref _ic1533[336]));
tip_1508 = InvokeC(S_1501, "path", ref _mc1518[165], Lit(ref _sh[70], _ln[70], ((V)("#6a4a24"))));
return Lit(ref _sh[71], _ln[71], ((V)(KZ_1502)), rd_1505, sk_1506, skC_1507, tip_1508, ((V)(24D)), ((V)(20D)), ((V)(86D)), Fn((V _arrowThis1541, int _argc1534, V y_1540, V _a1537, V _a1538, V _a1539, V[] _rest1535) => {
V t_1542 = default;
t_1542 = Call(clamp_16, V.Undef, ((V)(((ToNum(y_1540) - 12D) / 76D))), ((V)(0D)), ((V)(1D)));
return ((V)((ToNum(Call(NW_47, V.Undef, t_1542)) / Max(0.5, ToNum(CallT(NT_48, V.Undef, t_1542).Get(1))))));
return default;
}, 1, "rT", true), zAt_1504, Fn((V _arrowThis1551, int _argc1543, V dx_1549, V dy_1550, V _a1547, V _a1548, V[] _rest1544) => {
IC[] _ic1552 = _ic;
return Add(Call(zAt_1504, V.Undef, Add(GetC(S_1501, "HX", ref _ic1552[337]), dx_1549), Add(GetC(S_1501, "HY", ref _ic1552[338]), dy_1550)), ((V)(0.3)));
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self1553, int _argc1554, V B_1560, V D_1561, V _a1558, V _a1559, V[] _rest1555) => {
MC[] _mc1582 = _mc;
IC[] _ic1581 = _ic;
V P3_1562 = default;
V KZ_1563 = default;
double n_1564 = 0;
V Rt_1565 = default;
V Lt_1566 = default;
V cv_1567 = default;
V ring_1568 = default;
V ext_1569 = default;
V G_1570 = default;
V cap_1571 = default;
JsStrBuf rd_1572 = null;
V sw_1573 = default;
double dx0_1574 = 0;
V C0_1575 = default;
V C1_1576 = default;
V C2_1577 = default;
Tup e_1578 = default;
if (_self1553.IsNullish) _self1553 = GlobalV;
{ V _t1579 = D_1561;
if (_t1579.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1579));
{ V _t1580 = Get(_t1579, "P3");
P3_1562 = _t1580; } }
KZ_1563 = GetC(B_1560, "KZ", ref _ic1581[339]);
n_1564 = 30D;
Rt_1565 = Arr();
Lt_1566 = Arr();
cv_1567 = Call(clamp_16, V.Undef, InvokeC(D_1561, "bv", ref _mc1582[166], ((V)("cv"))), ((V)((-1D))), ((V)(1.2)));
ring_1568 = Fn((V _arrowThis1590, int _argc1583, V t_1589, V _a1586, V _a1587, V _a1588, V[] _rest1584) => {
Tup c_1591 = default;
Tup T_1592 = default;
Tup N_1593 = default;
V w_1594 = default;
c_1591 = CallT(NC_46, V.Undef, t_1589, cv_1567);
T_1592 = CallT(NT_48, V.Undef, t_1589, cv_1567);
N_1593 = new Tup(T_1592.Get(1), ((V)((-ToNum(T_1592.Get(0))))));
w_1594 = Call(NW_47, V.Undef, t_1589);
return Lit(ref _sh[72], _ln[72], Arr(c_1591.Get(0), c_1591.Get(1), ((V)(0D))), Arr(N_1593.Get(0), N_1593.Get(1), ((V)(0D))), Arr(T_1592.Get(0), T_1592.Get(1), ((V)(0D))), w_1594);
return default;
}, 1, "", true);
ext_1569 = Fn((V _arrowThis1602, int _argc1595, V g_1601, V _a1598, V _a1599, V _a1600, V[] _rest1596) => {
IC[] _ic1615 = _ic;
V c_1603 = default;
Tup e1_1604 = default;
Tup e2_1605 = default;
Tup a_1606 = default;
Tup E1_1607 = default;
Tup E2_1608 = default;
Tup A_1609 = default;
V L_1610 = default;
double nx_1611 = 0;
double ny_1612 = 0;
double an_1613 = 0;
V V_1614 = default;
c_1603 = Call(P3_1562, V.Undef, GetI(GetC(g_1601, "c", ref _ic1615[340]), 0), GetI(GetC(g_1601, "c", ref _ic1615[341]), 1), ((V)(0D)));
e1_1604 = CallT(P3_1562, V.Undef, Add(GetI(GetC(g_1601, "c", ref _ic1615[342]), 0), GetI(GetC(g_1601, "N", ref _ic1615[343]), 0)), Add(GetI(GetC(g_1601, "c", ref _ic1615[344]), 1), GetI(GetC(g_1601, "N", ref _ic1615[345]), 1)), ((V)(0D)));
e2_1605 = CallT(P3_1562, V.Undef, GetI(GetC(g_1601, "c", ref _ic1615[346]), 0), GetI(GetC(g_1601, "c", ref _ic1615[347]), 1), KZ_1563);
a_1606 = CallT(P3_1562, V.Undef, Add(GetI(GetC(g_1601, "c", ref _ic1615[348]), 0), GetI(GetC(g_1601, "T", ref _ic1615[349]), 0)), Add(GetI(GetC(g_1601, "c", ref _ic1615[350]), 1), GetI(GetC(g_1601, "T", ref _ic1615[351]), 1)), ((V)(0D)));
E1_1607 = new Tup(((V)((ToNum(e1_1604.Get(0)) - ToNum(GetI(c_1603, 0))))), ((V)((ToNum(e1_1604.Get(1)) - ToNum(GetI(c_1603, 1))))));
E2_1608 = new Tup(((V)((ToNum(e2_1605.Get(0)) - ToNum(GetI(c_1603, 0))))), ((V)((ToNum(e2_1605.Get(1)) - ToNum(GetI(c_1603, 1))))));
A_1609 = new Tup(((V)((ToNum(a_1606.Get(0)) - ToNum(GetI(c_1603, 0))))), ((V)((ToNum(a_1606.Get(1)) - ToNum(GetI(c_1603, 1))))));
L_1610 = (((V)(Hypot(ToNum(A_1609.Get(0)), ToNum(A_1609.Get(1))))) is var _t1616 && Truthy(_t1616) ? _t1616 : ((V)(1D)));
nx_1611 = (ToNum(A_1609.Get(1)) / ToNum(L_1610));
ny_1612 = ((-ToNum(A_1609.Get(0))) / ToNum(L_1610));
an_1613 = FdLibm.Atan2(((nx_1611 * ToNum(E2_1608.Get(0))) + (ny_1612 * ToNum(E2_1608.Get(1)))), ((nx_1611 * ToNum(E1_1607.Get(0))) + (ny_1612 * ToNum(E1_1607.Get(1)))));
V_1614 = Arr(((V)(((ToNum(E1_1607.Get(0)) * FdLibm.Cos(an_1613)) + (ToNum(E2_1608.Get(0)) * FdLibm.Sin(an_1613))))), ((V)(((ToNum(E1_1607.Get(1)) * FdLibm.Cos(an_1613)) + (ToNum(E2_1608.Get(1)) * FdLibm.Sin(an_1613))))));
return Lit(ref _sh[73], _ln[73], c_1603, V_1614, Arr(((V)((ToNum(A_1609.Get(0)) / ToNum(L_1610)))), ((V)((ToNum(A_1609.Get(1)) / ToNum(L_1610))))));
return default;
}, 1, "", true);
G_1570 = Arr();
{
double i_1617 = 0;
i_1617 = 0D;
while (true) {
if (!((i_1617 <= n_1564))) break;
PushC(G_1570, ref _mc1582[167], Call(ext_1569, V.Undef, Call(ring_1568, V.Undef, ((V)((i_1617 / n_1564))))));
i_1617++;
}
}
InvokeC(G_1570, "forEach", ref _mc1582[170], Fn((V _arrowThis1627, int _argc1619, V g_1625, V i_1626, V _a1623, V _a1624, V[] _rest1620) => {
MC[] _mc1630 = _mc;
IC[] _ic1629 = _ic;
V w_1628 = default;
w_1628 = Call(NW_47, V.Undef, ((V)((ToNum(i_1626) / n_1564))));
PushC(Rt_1565, ref _mc1630[168], Arr(Add(GetI(GetC(g_1625, "c", ref _ic1629[352]), 0), ((V)((ToNum(GetI(GetC(g_1625, "V", ref _ic1629[353]), 0)) * ToNum(w_1628))))), Add(GetI(GetC(g_1625, "c", ref _ic1629[354]), 1), ((V)((ToNum(GetI(GetC(g_1625, "V", ref _ic1629[355]), 1)) * ToNum(w_1628)))))));
PushC(Lt_1566, ref _mc1630[169], Arr(((V)((ToNum(GetI(GetC(g_1625, "c", ref _ic1629[356]), 0)) - (ToNum(GetI(GetC(g_1625, "V", ref _ic1629[357]), 0)) * ToNum(w_1628))))), ((V)((ToNum(GetI(GetC(g_1625, "c", ref _ic1629[358]), 1)) - (ToNum(GetI(GetC(g_1625, "V", ref _ic1629[359]), 1)) * ToNum(w_1628)))))));
return default;
}, 2, "", true));
cap_1571 = Fn((V _arrowThis1641, int _argc1631, V g_1637, V w_1638, V sg_1639, V rev_1640, V[] _rest1632) => {
MC[] _mc1652 = _mc;
IC[] _ic1647 = _ic;
V vl_1642 = default;
double r_1643 = 0;
double vx_1644 = 0;
double vy_1645 = 0;
V o_1646 = default;
vl_1642 = (((V)(Hypot(ToNum(GetI(GetC(g_1637, "V", ref _ic1647[360]), 0)), ToNum(GetI(GetC(g_1637, "V", ref _ic1647[361]), 1))))) is var _t1648 && Truthy(_t1648) ? _t1648 : ((V)(1D)));
r_1643 = (ToNum(vl_1642) * ToNum(w_1638));
vx_1644 = (ToNum(GetI(GetC(g_1637, "V", ref _ic1647[362]), 0)) / ToNum(vl_1642));
vy_1645 = (ToNum(GetI(GetC(g_1637, "V", ref _ic1647[363]), 1)) / ToNum(vl_1642));
o_1646 = Arr();
{
double k_1649 = 0;
k_1649 = 1D;
while (true) {
if (!((k_1649 < 8D))) break;
double a_1651 = 0;
a_1651 = (((Truthy(rev_1640) ? (8D - k_1649) : k_1649) / 8D) * System.Math.PI);
PushC(o_1646, ref _mc1652[171], Arr(Add(GetI(GetC(g_1637, "c", ref _ic1647[364]), 0), ((V)((r_1643 * ((vx_1644 * FdLibm.Cos(a_1651)) + ((ToNum(sg_1639) * ToNum(GetI(GetC(g_1637, "A", ref _ic1647[365]), 0))) * FdLibm.Sin(a_1651))))))), Add(GetI(GetC(g_1637, "c", ref _ic1647[366]), 1), ((V)((r_1643 * ((vy_1645 * FdLibm.Cos(a_1651)) + ((ToNum(sg_1639) * ToNum(GetI(GetC(g_1637, "A", ref _ic1647[367]), 1))) * FdLibm.Sin(a_1651)))))))));
k_1649++;
}
}
return o_1646;
return default;
}, 4, "", true);
SetC(B_1560, "d", Call(polyD_12, V.Undef, InvokeC(Rt_1565, "concat", ref _mc1582[173], Call(cap_1571, V.Undef, GetIdx(G_1570, n_1564), Call(NW_47, V.Undef, ((V)(1D))), ((V)(1D)), ((V)(0D))), InvokeC(Lt_1566, "reverse", ref _mc1582[172]), Call(cap_1571, V.Undef, GetI(G_1570, 0), Call(NW_47, V.Undef, ((V)(0D))), ((V)((-1D))), ((V)(1D))))), ref _ic1581[368]);
rd_1572 = new JsStrBuf("");
InvokeC(Arr(((V)((-0.63))), ((V)(0.63)), ((V)((-1.9))), ((V)(1.9)), ((V)(System.Math.PI))), "forEach", ref _mc1582[176], Fn((V _arrowThis1660, int _argc1653, V f_1659, V _a1656, V _a1657, V _a1658, V[] _rest1654) => {
MC[] _mc1672 = _mc;
IC[] _ic1671 = _ic;
V Q_1661 = default;
V ok_1662 = default;
Q_1661 = Arr();
ok_1662 = Arr();
{
double i_1663 = 0;
i_1663 = 2D;
while (true) {
if (!((i_1663 <= 27D))) break;
V g_1665 = default;
double sf_1666 = 0;
double cf_1667 = 0;
V x_1668 = default;
V y_1669 = default;
double z_1670 = 0;
g_1665 = Call(ring_1568, V.Undef, ((V)((i_1663 / n_1564))));
sf_1666 = FdLibm.Sin(ToNum(f_1659));
cf_1667 = FdLibm.Cos(ToNum(f_1659));
x_1668 = Add(GetI(GetC(g_1665, "c", ref _ic1671[369]), 0), ((V)(((ToNum(GetC(g_1665, "w", ref _ic1671[370])) * ToNum(GetI(GetC(g_1665, "N", ref _ic1671[371]), 0))) * sf_1666))));
y_1669 = Add(GetI(GetC(g_1665, "c", ref _ic1671[372]), 1), ((V)(((ToNum(GetC(g_1665, "w", ref _ic1671[373])) * ToNum(GetI(GetC(g_1665, "N", ref _ic1671[374]), 1))) * sf_1666))));
z_1670 = ((ToNum(GetC(g_1665, "w", ref _ic1671[375])) * ToNum(KZ_1563)) * cf_1667);
PushC(Q_1661, ref _mc1672[174], Call(P3_1562, V.Undef, x_1668, y_1669, ((V)(z_1670))));
PushC(ok_1662, ref _mc1672[175], (GtN(Invoke(D_1561, "facing", x_1668, y_1669, ((V)(z_1670)), ((V)((ToNum(GetI(GetC(g_1665, "N", ref _ic1671[376]), 0)) * sf_1666))), ((V)((ToNum(GetI(GetC(g_1665, "N", ref _ic1671[377]), 1)) * sf_1666))), ((V)((cf_1667 / ToNum(KZ_1563))))), 0.1) ? V.True : V.False));
i_1663++;
}
}
rd_1572.V(Call(runs_15, V.Undef, Q_1661, ok_1662));
return default;
}, 1, "", true));
Call(SA_23, V.Undef, GetC(B_1560, "rd", ref _ic1581[378]), ((V)("d")), (((V)(rd_1572.Str)) is var _t1673 && Truthy(_t1673) ? _t1673 : ((V)("M0 0"))));
sw_1573 = Add(Call(clamp_16, V.Undef, ((V)(((-ToNum(GetC(D_1561, "ox", ref _ic1581[379]))) * 0.08))), ((V)((-0.6))), ((V)(0.6))), ((V)(((ToNum(CallT(NT_48, V.Undef, ((V)(0D)), cv_1567).Get(0)) - ToNum(CallT(NT_48, V.Undef, ((V)(0D)), ((V)(0D))).Get(0))) * 0.6))));
dx0_1574 = (ToNum(CallT(NC_46, V.Undef, ((V)(0.033)), cv_1567).Get(0)) - ToNum(CallT(NC_46, V.Undef, ((V)(0.033)), ((V)(0D))).Get(0)));
C0_1575 = Arr(((V)((63.1 + dx0_1574))), ((V)(14.6)), ((V)(0D)));
C1_1576 = Arr(((V)(((63.6 + dx0_1574) + (ToNum(sw_1573) * 2D)))), ((V)(9.6)), ((V)(0D)));
C2_1577 = Arr(((V)(((64.4 + dx0_1574) + (ToNum(sw_1573) * 4.5)))), ((V)(5D)), ((V)(0D)));
InvokeC(GetC(B_1560, "sk", ref _ic1581[381]), "setAttribute", ref _mc1582[178], ((V)("d")), InvokeC(GetC(SN_8, "h", ref _ic1581[380]), "tubeD", ref _mc1582[177], D_1561, Arr(C0_1575, C1_1576, C2_1577), Arr(((V)(2.5)), ((V)(2.2)), ((V)(1.95)))));
InvokeC(GetC(B_1560, "skC", ref _ic1581[383]), "setAttribute", ref _mc1582[179], ((V)("d")), Call(circD_14, V.Undef, Call(P3_1562, V.Undef, GetI(C2_1577, 0), ((V)((ToNum(GetI(C2_1577, 1)) - 0.6))), ((V)(0D))), ((V)((1.75 * ToNum(GetC(D_1561, "kS", ref _ic1581[382])))))));
e_1578 = CallT(NC_46, V.Undef, ((V)(0.985)), cv_1567);
InvokeC(GetC(B_1560, "tip", ref _ic1581[385]), "setAttribute", ref _mc1582[180], ((V)("d")), Call(circD_14, V.Undef, Call(P3_1562, V.Undef, e_1578.Get(0), e_1578.Get(1), ((V)(0D))), ((V)((2.7 * ToNum(GetC(D_1561, "kS", ref _ic1581[384])))))));
return default;
}, 2, "draw", false)).V, ref _ic61[386]);
SetC(M_9, "plummy", Call(FRUIT_41, V.Undef, Lit(ref _sh[79], _ln[79], ((V)(62D)), ((V)("fix")), ((V)(31D)), Lit(ref _sh[74], _ln[74], Call(isTag_42, V.Undef, ((V)("path")))), Call(isTag_42, V.Undef, ((V)("ellipse"))), Fn((V _arrowThis1681, int _argc1674, V q_1680, V _a1677, V _a1678, V _a1679, V[] _rest1675) => {
IC[] _ic1682 = _ic;
return (Call(inDc_49, V.Undef, q_1680) is var _t1683 && !Truthy(_t1683) ? _t1683 : (SEqS(GetC(q_1680, "tag", ref _ic1682[387]), "circle") ? V.True : V.False));
}, 1, "hide", true), Arr(((V)(51D)), ((V)(72D))), Lit(ref _sh[75], _ln[75], ((V)(55D)), ((V)("#ead0f0")), ((V)(0.5)), ((V)(0.45)), ((V)(5.5)), ((V)(11D))), Lit(ref _sh[76], _ln[76], ((V)(50D)), ((V)(32D)), ((V)(0.14))), NewObj(2).Put("setup", Fn((V _self1684, int _argc1685, V S_1691, V B_1692, V _a1689, V _a1690, V[] _rest1686) => {
MC[] _mc1705 = _mc;
IC[] _ic1704 = _ic;
if (_self1684.IsNullish) _self1684 = GlobalV;
SetC(B_1692, "bloom", InvokeC(GetC(B_1692, "fx", ref _ic1704[390]), "map", ref _mc1705[182], Fn((V _arrowThis1700, int _argc1693, V o_1699, V _a1696, V _a1697, V _a1698, V[] _rest1694) => {
MC[] _mc1702 = _mc;
IC[] _ic1701 = _ic;
return Lit(ref _sh[77], _ln[77], GetC(o_1699, "e", ref _ic1701[388]), ((V)(ToNum((InvokeC(GetC(o_1699, "e", ref _ic1701[389]), "getAttribute", ref _mc1702[181], ((V)("opacity"))) is var _t1703 && Truthy(_t1703) ? _t1703 : ((V)(1D)))))));
}, 1, "", true)), ref _ic1704[391]);
SetC(B_1692, "gl", InvokeC(S_1691, "path", ref _mc1705[183], Lit(ref _sh[78], _ln[78], ((V)("#ffffff")), ((V)(0D)))), ref _ic1704[392]);
return default;
}, 2, "setup", false)).Put("draw", Fn((V _self1706, int _argc1707, V B_1713, V D_1714, V _a1711, V _a1712, V[] _rest1708) => {
MC[] _mc1719 = _mc;
IC[] _ic1730 = _ic;
V p_1715 = default;
V Q_1716 = default;
double N_1717 = 0;
V A_1718 = default;
if (_self1706.IsNullish) _self1706 = GlobalV;
p_1715 = Call(clamp_16, V.Undef, InvokeC(D_1714, "bv", ref _mc1719[184], ((V)("pol"))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(B_1713, "bloom", ref _ic1730[395]), "forEach", ref _mc1719[186], Fn((V _arrowThis1727, int _argc1720, V b_1726, V _a1723, V _a1724, V _a1725, V[] _rest1721) => {
MC[] _mc1729 = _mc;
IC[] _ic1728 = _ic;
return InvokeC(GetC(b_1726, "e", ref _ic1728[394]), "setAttribute", ref _mc1729[185], ((V)("opacity")), Call(r2_18, V.Undef, ((V)((ToNum(GetC(b_1726, "op", ref _ic1728[393])) * (1D - (0.92 * ToNum(p_1715))))))));
}, 1, "", true));
if (LtN(p_1715, 0.02)) {
if (!SEqN(GetC(B_1713, "glOn", ref _ic1730[396]), 0D)) {
SetC(B_1713, "glOn", ((V)(0D)), ref _ic1730[397]);
Call(SA_23, V.Undef, GetC(B_1713, "gl", ref _ic1730[398]), ((V)("opacity")), ((V)(0D)));
}
return default;
}
SetC(B_1713, "glOn", ((V)(1D)), ref _ic1730[399]);
Q_1716 = Arr();
N_1717 = 14D;
A_1718 = Fn((V _arrowThis1738, int _argc1731, V u_1737, V _a1734, V _a1735, V _a1736, V[] _rest1732) => {
return ((V)((((40D + (62D * ToNum(u_1737))) * System.Math.PI) / 180D)));
}, 1, "", true);
{
double i_1739 = 0;
i_1739 = 0D;
while (true) {
if (!((i_1739 <= N_1717))) break;
double a_1741 = 0;
a_1741 = H1742((i_1739 / N_1717));
PushC(Q_1716, ref _mc1719[188], InvokeC(D_1714, "glob", ref _mc1719[187], ((V)((50D + (28D * FdLibm.Sin(a_1741))))), ((V)((60D - (27D * FdLibm.Cos(a_1741)))))));
i_1739++;
}
}
{
double i_1743 = 0;
i_1743 = N_1717;
while (true) {
if (!((i_1743 >= 0D))) break;
double u_1745 = 0;
double a_1746 = 0;
double k_1747 = 0;
u_1745 = (i_1743 / N_1717);
a_1746 = H1742(u_1745);
k_1747 = (28D - (3D * FdLibm.Sin((System.Math.PI * u_1745))));
PushC(Q_1716, ref _mc1719[190], InvokeC(D_1714, "glob", ref _mc1719[189], ((V)((50D + (k_1747 * FdLibm.Sin(a_1746))))), ((V)((60D - ((k_1747 - 1D) * FdLibm.Cos(a_1746)))))));
i_1743--;
}
}
Call(SA_23, V.Undef, GetC(B_1713, "gl", ref _ic1730[400]), ((V)("d")), Call(polyW_13, V.Undef, Q_1716));
Call(SA_23, V.Undef, GetC(B_1713, "gl", ref _ic1730[401]), ((V)("opacity")), Call(r2_18, V.Undef, ((V)((0.6 * ToNum(p_1715))))));
return default;
}, 2, "draw", false)).V)), ref _ic61[402]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
