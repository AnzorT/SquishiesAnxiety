// pet-holds.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_pet_holds_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(103);
_mc = NewMC(119);
_sh = new Shape[77];
_ln = new string[][] {
new string[] { "press", "hold", "noBlink" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sq" },
new string[] { "prs", "sq", "pitch", "close", "sqz", "smile", "blush", "open", "mw", "earL", "earR", "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR", "sq", "x", "htilt" },
new string[] { "sq" },
new string[] { "sq", "x" },
new string[] { "sq", "earL", "earR", "open", "wide" },
new string[] { "sq", "earL", "earR", "wide" },
new string[] { "lift", "sq", "armL", "armR", "open" },
new string[] { "prs", "sq", "lift", "armL", "armR", "close", "sqz", "wide", "open", "hap", "mw", "earL", "earR" },
new string[] { "hRx", "hRy", "armR", "hap", "open", "blush", "ly", "htilt", "smile" },
new string[] { "hRx", "htilt" },
new string[] { "hRx", "htilt" },
new string[] { "armR", "hap", "smile", "open", "ly" },
new string[] { "prs", "sq", "pitch", "hap", "smile", "open", "blush", "armL", "armR" },
new string[] { "armL", "armR", "sq", "pitch" },
new string[] { "sq", "hLy", "hRy", "footL", "footR" },
new string[] { "sq", "htilt", "hLy", "hRy", "footL", "footR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "pitch", "sq", "htilt", "armL", "armR" },
new string[] { "sq" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "prs", "sq", "lift", "pitch", "armL", "armR", "hap", "open" },
new string[] { "sq", "open" },
new string[] { "sq", "open" },
new string[] { "ly", "pitch", "hap", "open" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "smile", "blush", "ly", "pitch" },
new string[] { "htilt", "hyaw", "lean", "puff", "open" },
new string[] { "htilt", "puff" },
new string[] { "htilt", "puff" },
new string[] { "hap", "open", "blush", "smile" },
new string[] { "hap", "smile", "open" },
new string[] { "sq" },
new string[] { "prs", "pitch", "sq", "cross", "ly", "close", "mw", "open", "smile", "blush" },
new string[] { "pitch", "sq", "armL", "armR", "earL", "earR" },
new string[] { "pitch", "sq", "armL", "armR", "earL", "earR" },
new string[] { "pitch" },
new string[] { "pitch", "sq", "armL", "armR", "x" },
new string[] { "sqz", "open" },
new string[] { "pitch", "open", "sq", "earL", "earR", "lean" },
new string[] { "pitch", "open", "sqz", "close", "sq", "lean", "earL", "earR" },
new string[] { "prs", "pitch", "open", "close", "sq", "cross", "ly", "smile", "mw" },
new string[] { "hap", "open", "blush", "smile" },
new string[] { "hRx", "hRy", "hap", "smile", "open" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "x" },
new string[] { "sq" },
new string[] { "prs", "sq", "wide", "smile", "open", "blush", "ly", "lx", "pitch", "hyaw" },
new string[] { "tilt", "sq", "armL", "armR" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "hap", "open", "blush", "smile" },
new string[] { "pitch", "ly", "lx", "hyaw", "armL", "armR", "open", "wide", "sq", "hap", "smile" },
new string[] { "prs", "curl", "wag", "sq", "wide", "open", "smile", "blush", "lx" },
new string[] { "spin", "turn", "sq" },
new string[] { "spin", "turn", "lean", "x", "tilt", "wag", "curl", "armL", "armR", "sq" },
new string[] { "footL", "footR", "x", "sq" },
new string[] { "footL", "footR", "armL", "armR", "x", "sq" },
new string[] { "spin", "turn", "armL", "armR" },
new string[] { "tilt", "lean", "sq", "armL", "armR", "wide", "open" },
new string[] { "footL", "tilt", "sq" },
new string[] { "footL" },
new string[] { "prs", "x", "lean", "tilt", "curl", "wag", "armL", "armR", "wide", "open", "lx" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "spin", "turn", "ly", "lean", "tilt", "htilt", "wide", "open", "hap", "smile", "curl" },
new string[] { "ly", "htilt", "hap", "open", "blush", "smile", "curl", "wag" },
new string[] { "x" },
new string[] { "seq", "k" },
new string[] { "name", "where", "only", "items" }
};
Call(Named(boot_31 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc260 = _mc;
IC[] _ic30 = _ic;
V R_8 = default;
V TL_9 = default;
V S_10 = default;
V hand_11 = default;
V both_12 = default;
V o_13 = default;
V NOHANDS_14 = default;
V steps_15 = default;
V CARD_16 = default;
V DESC_17 = default;
V headShake_18 = default;
V para_19 = default;
V pawShake_20 = default;
V ST_21 = default;
V D_22 = default;
V mk_23 = default;
V shiver_24 = default;
V cheek_25 = default;
V ear_26 = default;
V side_27 = default;
V foot_28 = default;
V ITEMS_29 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(GV("window", ref _ic30[0]), "RiveRig", ref _ic30[1]);
if ((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "PETLIB", ref _ic30[2])))) || !(Truthy(GetC(R_8, "POKELIB", ref _ic30[3])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic30[4]), "poke_head@mittens", ref _ic30[5]))))) {
Call(GV("setTimeout", ref _ic30[6]), V.Undef, boot_31.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "holdV", ref _ic30[7]))) {
return default;
}
SetC(R_8, "holdV", ((V)(1D)), ref _ic30[8]);
{ V _t32 = GetC(R_8, "PETLIB", ref _ic30[9]);
if (_t32.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t32));
{ V _t33 = Get(_t32, "TL");
TL_9 = _t33; }
{ V _t34 = Get(_t32, "S");
S_10 = _t34; }
{ V _t35 = Get(_t32, "hand");
hand_11 = _t35; }
{ V _t36 = Get(_t32, "both");
both_12 = _t36; }
{ V _t37 = Get(_t32, "o");
o_13 = _t37; }
{ V _t38 = Get(_t32, "NOHANDS");
NOHANDS_14 = _t38; }
{ V _t39 = Get(_t32, "steps");
steps_15 = _t39; }
{ V _t40 = Get(_t32, "CARD");
CARD_16 = _t40; }
{ V _t41 = Get(_t32, "DESC");
DESC_17 = _t41; } }
{ V _t42 = GetC(R_8, "POKELIB", ref _ic30[10]);
if (_t42.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t42));
{ V _t43 = Get(_t42, "headShake");
headShake_18 = _t43; }
{ V _t44 = Get(_t42, "para");
para_19 = _t44; }
{ V _t45 = Get(_t42, "pawShake");
pawShake_20 = _t45; } }
ST_21 = NewObj(0).V;
D_22 = SetC(DESC_17, "mittens", (GetC(DESC_17, "mittens", ref _ic30[11]) is var _t46 && Truthy(_t46) ? _t46 : NewObj(0).V), ref _ic30[12]);
mk_23 = Fn((V _arrowThis58, int _argc47, V name_53, V label_54, V txt_55, V press_56, V[] _rest48) => {
MC[] _mc64 = _mc;
IC[] _ic61 = _ic;
V t_59 = default;
V h_60 = default;
V fn_57 = default;
fn_57 = (_argc47 > 4 ? _rest48[0] : V.Undef);
t_59 = Call(TL_9, V.Undef, NewObj(0).V, ((GetC(CARD_16, "mittens", ref _ic61[13]) is var _t62 && !Truthy(_t62) ? _t62 : GetC(GetC(CARD_16, "mittens", ref _ic61[14]), "T", ref _ic61[15])) is var _t63 && Truthy(_t63) ? _t63 : ((V)(1D))));
h_60 = Call(fn_57, V.Undef, t_59);
InvokeC(t_59, "rest", ref _mc64[0], ((V)(400D)));
SetK(ST_21, ((V)(JsStrBuf.Begin().V(name_53).S("@mittens").End())), InvokeC(t_59, "done", ref _mc64[1], Lit(ref _sh[0], _ln[0], press_56, h_60, ((V)(1D)))));
SetK(D_22, name_53, Arr(label_54, txt_55));
return default;
}, 5, "", true);
shiver_24 = Fn((V _arrowThis74, int _argc65, V t_71, V dur_72, V A_73, V _a70, V[] _rest66) => {
return Invoke(t_71, "osc", dur_72, ((V)(Max(2D, Round((ToNum(dur_72) / 70D))))), Call(o_13, V.Undef, Lit(ref _sh[1], _ln[1], ((V)(0.3))), (A_73 is var _t75 && Truthy(_t75) ? _t75 : NewObj(0).V)), Call(o_13, V.Undef, Lit(ref _sh[2], _ln[2], ((V)((-0.3)))), (A_73 is var _t76 && Truthy(_t76) ? _t76 : NewObj(0).V)), ((V)("io")));
}, 3, "", true);
Call(mk_23, V.Undef, ((V)("hold_head")), ((V)("Top of head")), ((V)("Squashed flat with his eyes squeezed shut and a big giggly \"eek\" smile - the eyes stay shut. His paws shoot straight up and bat at your finger, then push up against it: stop squashing me! Let go and he boings up tall, eyes pop open, shakes his head and rubs it, grinning.")), Arr(((V)(50D)), ((V)(22D))), FnTup((V _arrowThis84, int _argc77, V t_83, V _a80, V _a81, V _a82, V[] _rest78) => {
MC[] _mc88 = _mc;
IC[] _ic89 = _ic;
V up0_85 = default;
V A_86 = default;
V B_87 = default;
InvokeC(InvokeC(t_83, "to", ref _mc88[2], ((V)(90D)), Lit(ref _sh[4], _ln[4], ((V)(1.3)), ((V)(0.28)), ((V)((-0.28))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.6)), ((V)(0.3)), ((V)(0.85)), ((V)(24D)), ((V)(24D)), ((V)(18D)), ((V)(18D))), ((V)("o"))), "to", ref _mc88[3], ((V)(130D)), Lit(ref _sh[3], _ln[3], ((V)(0.24))), ((V)("io")));
up0_85 = Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)((-1D))), ((V)((-1D))), ((V)((-38D)))), Call(hand_11, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-35D)))), Lit(ref _sh[5], _ln[5], ((V)(38D)), ((V)(33D))));
InvokeC(t_83, "to", ref _mc88[4], ((V)(150D)), up0_85, ((V)("o")));
A_86 = GetC(t_83, "t", ref _ic89[16]);
{
double i_90 = 0;
i_90 = 0D;
while (true) {
if (!((i_90 < 8D))) break;
double a_92 = 0;
a_92 = (NumTruthy((i_90 % 2D)) ? 1D : (-1D));
InvokeC(t_83, "to", ref _mc88[5], ((V)(120D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(a_92)), ((V)((-1D))), ((V)((-44D)))), Call(hand_11, V.Undef, ((V)((-a_92))), ((V)((-1D))), ((V)((-33D)))), NewObj(4).PutK(((V)(string.Concat("arm", ((a_92 < 0D) ? "L" : "R")))), ((V)(43D))).PutK(((V)(string.Concat("arm", ((a_92 < 0D) ? "R" : "L")))), ((V)(30D))).Put("x", ((V)((a_92 * 0.4)))).Put("htilt", ((V)((a_92 * 1.5)))).V), ((V)("o")));
i_90++;
}
}
InvokeC(t_83, "to", ref _mc88[6], ((V)(110D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)((-1D))), ((V)((-43D)))), Lit(ref _sh[6], _ln[6], ((V)(42D)), ((V)(42D)), ((V)(0.22)), ((V)(0D)), ((V)(0D)))), ((V)("o")));
Call(shiver_24, V.Undef, t_83, ((V)(420D)), Lit(ref _sh[7], _ln[7], ((V)(0.23))));
InvokeC(t_83, "to", ref _mc88[7], ((V)(120D)), Call(o_13, V.Undef, up0_85, Lit(ref _sh[8], _ln[8], ((V)(0.24)), ((V)(0D)))), ((V)("o")));
B_87 = GetC(t_83, "t", ref _ic89[17]);
InvokeC(InvokeC(InvokeC(InvokeC(t_83, "to", ref _mc88[8], ((V)(80D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[12], _ln[12], ((V)(0D)), ((V)((-0.18))), ((V)(1.2)), ((V)(62D)), ((V)(62D)), ((V)(0D)), ((V)(0D)), ((V)(0.9)), ((V)(0.55)), ((V)(0.4)), ((V)(1D)), ((V)((-10D))), ((V)((-10D))))), ((V)("o"))), "to", ref _mc88[9], ((V)(200D)), Lit(ref _sh[11], _ln[11], ((V)(0D)), ((V)(0.13)), ((V)(10D)), ((V)(10D)), ((V)(0.2))), ((V)("i"))), "to", ref _mc88[10], ((V)(160D)), Lit(ref _sh[10], _ln[10], ((V)((-0.03))), ((V)(4D)), ((V)(4D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc88[11], ((V)(130D)), Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(headShake_18, V.Undef, t_83, ((V)(0.9)), ((V)(85D)));
InvokeC(Invoke(InvokeC(t_83, "to", ref _mc88[12], ((V)(160D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)((-30D)))), Lit(ref _sh[16], _ln[16], ((V)(25D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)((-0.8))))), ((V)("o"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[14], _ln[14], ((V)((-4D))), ((V)(3D))), Lit(ref _sh[15], _ln[15], ((V)(4D)), ((V)((-3D)))), ((V)("io"))), "to", ref _mc88[13], ((V)(200D)), Lit(ref _sh[13], _ln[13], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return new Tup(A_86, B_87);
return default;
}, 1, "", true));
Call(mk_23, V.Undef, ((V)("hold_belly")), ((V)("Belly")), ((V)("Tummy squished: he bursts out giggling at once - happy squeezed-shut eyes and a big open smile that stay - kicks his feet and pats at your finger, laughing. Let go and he pops back up, catches his breath and pats his tummy.")), Arr(((V)(50D)), ((V)(80D))), FnTup((V _arrowThis100, int _argc93, V t_99, V _a96, V _a97, V _a98, V[] _rest94) => {
MC[] _mc104 = _mc;
IC[] _ic105 = _ic;
V p0_101 = default;
V A_102 = default;
V B_103 = default;
InvokeC(t_99, "to", ref _mc104[14], ((V)(90D)), Lit(ref _sh[17], _ln[17], ((V)(1.4)), ((V)(0.2)), ((V)((-0.24))), ((V)(1D)), ((V)(1D)), ((V)(0.55)), ((V)(0.7)), ((V)(14D)), ((V)(14D))), ((V)("o")));
p0_101 = Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)(2D))), Lit(ref _sh[18], _ln[18], ((V)(14D)), ((V)(14D)), ((V)(0.18)), ((V)((-0.16)))));
InvokeC(t_99, "to", ref _mc104[15], ((V)(140D)), p0_101, ((V)("o")));
A_102 = GetC(t_99, "t", ref _ic105[18]);
{
double i_106 = 0;
i_106 = 0D;
while (true) {
if (!((i_106 < 6D))) break;
double a_108 = 0;
a_108 = (NumTruthy((i_106 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(t_99, "to", ref _mc104[16], ((V)(120D)), Lit(ref _sh[20], _ln[20], ((V)(0.23)), ((V)((a_108 * 4D))), ((V)(((a_108 < 0D) ? (-2D) : 4D))), ((V)(((a_108 < 0D) ? 4D : (-2D)))), ((V)(((a_108 < 0D) ? 3.4 : 0D))), ((V)(((a_108 < 0D) ? 0D : 3.4)))), ((V)("o"))), "to", ref _mc104[17], ((V)(120D)), Lit(ref _sh[19], _ln[19], ((V)(0.17)), ((V)(2D)), ((V)(2D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_106++;
}
}
Invoke(InvokeC(t_99, "to", ref _mc104[18], ((V)(160D)), Lit(ref _sh[23], _ln[23], ((V)(0.2)), ((V)(0.14)), ((V)(0D)), ((V)(30D)), ((V)(30D))), ((V)("o"))), "osc", ((V)(400D)), ((V)(4D)), Lit(ref _sh[21], _ln[21], ((V)(0.18))), Lit(ref _sh[22], _ln[22], ((V)(0.13))), ((V)("io")));
InvokeC(t_99, "to", ref _mc104[19], ((V)(160D)), p0_101, ((V)("o")));
B_103 = GetC(t_99, "t", ref _ic105[19]);
InvokeC(InvokeC(InvokeC(t_99, "to", ref _mc104[20], ((V)(80D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)((-0.12))), ((V)(1.2)), ((V)(0.1)), ((V)(40D)), ((V)(40D)), ((V)(0.6)), ((V)(0.4)))), ((V)("o"))), "to", ref _mc104[21], ((V)(200D)), Lit(ref _sh[25], _ln[25], ((V)(0D)), ((V)(0.08)), ((V)(6D)), ((V)(6D))), ((V)("i"))), "to", ref _mc104[22], ((V)(160D)), Lit(ref _sh[24], _ln[24], ((V)(0D))), ((V)("io")));
Invoke(t_99, "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[27], _ln[27], ((V)(0.05)), ((V)(0.35))), Lit(ref _sh[28], _ln[28], ((V)((-0.02))), ((V)(0.1))), ((V)("s")));
InvokeC(Invoke(InvokeC(t_99, "to", ref _mc104[23], ((V)(160D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)(0D))), Lit(ref _sh[32], _ln[32], ((V)(0.8)), ((V)(0.5)), ((V)(0.6)), ((V)((-0.12))))), ((V)("o"))), "osc", ((V)(480D)), ((V)(2D)), Lit(ref _sh[30], _ln[30], ((V)(2D)), ((V)((-1D)))), Lit(ref _sh[31], _ln[31], ((V)((-1D))), ((V)(2D))), ((V)("io"))), "to", ref _mc104[24], ((V)(200D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[29], _ln[29], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
return new Tup(A_102, B_103);
return default;
}, 1, "", true));
cheek_25 = Fn((V _arrowThis116, int _argc109, V s_115, V _a112, V _a113, V _a114, V[] _rest110) => {
V k_117 = default;
V j_118 = default;
k_117 = Call(S_10, V.Undef, s_115);
j_118 = Call(S_10, V.Undef, ((V)((-ToNum(s_115)))));
Call(mk_23, V.Undef, ((V)(string.Concat("hold_cheek", (LtN(s_115, 0D) ? "L" : "R")))), ((V)(string.Concat((LtN(s_115, 0D) ? "Left" : "Right"), " cheek"))), ((V)("His face squishes sideways - that eye squeezed shut, cheek pushed up, a big blushing smile and a side-glance at your finger - and stays that way. His paw is straight up on your finger pushing it off, his head pushes back, the other paw shoos you. Let go and his cheek wobbles back; he rubs it.")), Arr(((V)((LtN(s_115, 0D) ? 33D : 67D))), ((V)(58D))), FnTup((V _arrowThis126, int _argc119, V t_125, V _a122, V _a123, V _a124, V[] _rest120) => {
MC[] _mc131 = _mc;
IC[] _ic130 = _ic;
V p0_127 = default;
V A_128 = default;
V B_129 = default;
InvokeC(t_125, "to", ref _mc131[25], ((V)(90D)), NewObj(13).Put("prs", ((V)(1.3))).Put("htilt", ((V)(((-ToNum(s_115)) * 12D)))).Put("hyaw", ((V)(((-ToNum(s_115)) * 0.14)))).Put("lean", ((V)(((-ToNum(s_115)) * 2D)))).PutK(GetC(k_117, "wink", ref _ic130[20]), ((V)(1D))).Put("puff", ((V)(0.35))).Put("mw", ((V)(0.8))).Put("smile", ((V)(0.9))).Put("blush", ((V)(0.7))).Put("open", ((V)(0.2))).Put("lx", ((V)((ToNum(s_115) * 0.7)))).Put("ly", ((V)(0.2))).Put("sq", ((V)(0.06))).V, ((V)("o")));
p0_127 = Call(o_13, V.Undef, Call(hand_11, V.Undef, s_115, ((V)(3D)), ((V)((-18D)))), NewObj(4).PutK(GetC(k_117, "arm", ref _ic130[21]), ((V)(18D))).PutK(GetC(j_118, "arm", ref _ic130[22]), ((V)(0D))).Put("htilt", ((V)(((-ToNum(s_115)) * 12D)))).Put("lean", ((V)(((-ToNum(s_115)) * 2D)))).V);
InvokeC(t_125, "to", ref _mc131[26], ((V)(150D)), p0_127, ((V)("o")));
A_128 = GetC(t_125, "t", ref _ic130[23]);
{
double i_132 = 0;
i_132 = 0D;
while (true) {
if (!((i_132 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_125, "to", ref _mc131[27], ((V)(140D)), NewObj(3).PutK(GetC(k_117, "hx", ref _ic130[25]), ((V)((LtN(s_115, 0D) ? (-3D) : 3D)))).Put("htilt", ((V)(((-ToNum(s_115)) * 6D)))).Put("lean", ((V)(((-ToNum(s_115)) * 0.4)))).V, ((V)("o"))), "wait", ref _mc131[28], ((V)(110D))), "to", ref _mc131[29], ((V)(200D)), NewObj(3).PutK(GetC(k_117, "hx", ref _ic130[24]), ((V)((LtN(s_115, 0D) ? 3D : (-3D))))).Put("htilt", ((V)(((-ToNum(s_115)) * 12D)))).Put("lean", ((V)(((-ToNum(s_115)) * 2D)))).V, ((V)("io")));
i_132++;
}
}
{
double i_134 = 0;
i_134 = 0D;
while (true) {
if (!((i_134 < 3D))) break;
InvokeC(InvokeC(t_125, "to", ref _mc131[30], ((V)(110D)), NewObj(2).PutK(GetC(j_118, "arm", ref _ic130[28]), ((V)(56D))).PutK(GetC(k_117, "hx", ref _ic130[29]), ((V)((LtN(s_115, 0D) ? (-1D) : 1D)))).V, ((V)("o"))), "to", ref _mc131[31], ((V)(110D)), NewObj(2).PutK(GetC(j_118, "arm", ref _ic130[26]), ((V)(30D))).PutK(GetC(k_117, "hx", ref _ic130[27]), ((V)((LtN(s_115, 0D) ? 3D : (-3D))))).V, ((V)("io")));
i_134++;
}
}
InvokeC(t_125, "to", ref _mc131[32], ((V)(130D)), p0_127, ((V)("o")));
B_129 = GetC(t_125, "t", ref _ic130[30]);
InvokeC(InvokeC(InvokeC(InvokeC(t_125, "to", ref _mc131[33], ((V)(90D)), Call(o_13, V.Undef, NOHANDS_14, NewObj(13).Put("prs", ((V)(0D))).Put("htilt", ((V)((ToNum(s_115) * 5D)))).Put("hyaw", ((V)((ToNum(s_115) * 0.05)))).Put("lean", ((V)((ToNum(s_115) * 1D)))).PutK(GetC(k_117, "wink", ref _ic130[31]), ((V)(0D))).Put("puff", ((V)(0.6))).Put("mw", ((V)(1D))).Put("open", ((V)(0.3))).Put("hap", ((V)(1D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).PutK(GetC(k_117, "arm", ref _ic130[32]), ((V)(0D))).PutK(GetC(j_118, "arm", ref _ic130[33]), ((V)(0D))).V), ((V)("o"))), "to", ref _mc131[34], ((V)(170D)), Lit(ref _sh[35], _ln[35], ((V)(((-ToNum(s_115)) * 2D))), ((V)(0.15))), ((V)("io"))), "to", ref _mc131[35], ((V)(150D)), Lit(ref _sh[34], _ln[34], ((V)((ToNum(s_115) * 1D))), ((V)(0.4))), ((V)("io"))), "to", ref _mc131[36], ((V)(170D)), Lit(ref _sh[33], _ln[33], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_125, "to", ref _mc131[37], ((V)(160D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_115, ((V)(2D)), ((V)((-18D)))), NewObj(1).PutK(GetC(k_117, "arm", ref _ic130[37]), ((V)(18D))).V), ((V)("o"))), "osc", ((V)(560D)), ((V)(3D)), NewObj(2).PutK(GetC(k_117, "hy", ref _ic130[35]), ((V)((-20D)))).Put("htilt", ((V)(((-ToNum(s_115)) * 3D)))).V, NewObj(2).PutK(GetC(k_117, "hy", ref _ic130[36]), ((V)((-16D)))).Put("htilt", ((V)(((-ToNum(s_115)) * 1D)))).V, ((V)("io"))), "to", ref _mc131[38], ((V)(200D)), Call(o_13, V.Undef, NOHANDS_14, NewObj(6).PutK(GetC(k_117, "arm", ref _ic130[34]), ((V)(0D))).Put("htilt", ((V)(0D))).Put("hap", ((V)(0D))).Put("open", ((V)(0D))).Put("blush", ((V)(0D))).Put("smile", ((V)(0.5))).V), ((V)("io")));
return new Tup(A_128, B_129);
return default;
}, 1, "", true));
return default;
}, 1, "", true);
Call(cheek_25, V.Undef, ((V)((-1D))));
Call(cheek_25, V.Undef, ((V)(1D)));
ear_26 = Fn((V _arrowThis143, int _argc136, V s_142, V _a139, V _a140, V _a141, V[] _rest137) => {
V k_144 = default;
k_144 = Call(S_10, V.Undef, s_142);
Call(mk_23, V.Undef, ((V)(string.Concat("hold_ear", (LtN(s_142, 0D) ? "L" : "R")))), ((V)(string.Concat((LtN(s_142, 0D) ? "Left" : "Right"), " ear"))), ((V)("Ear pinned down: his head tips over to that side - that eye shut, a giggly smile, looking up at it - and the face stays. His paw shoots up and bats at your finger, then he tugs his head away and gets pulled back. Let go and the ear springs up, a quick head shake.")), Arr(((V)((LtN(s_142, 0D) ? 29D : 71D))), ((V)(17D))), FnTup((V _arrowThis152, int _argc145, V t_151, V _a148, V _a149, V _a150, V[] _rest146) => {
MC[] _mc156 = _mc;
IC[] _ic155 = _ic;
V A_153 = default;
V B_154 = default;
InvokeC(InvokeC(t_151, "to", ref _mc156[39], ((V)(90D)), NewObj(12).Put("prs", ((V)(1.2))).PutK(GetC(k_144, "ear", ref _ic155[39]), ((V)((-26D)))).Put("htilt", ((V)((ToNum(s_142) * 9D)))).Put("hyaw", ((V)((ToNum(s_142) * 0.06)))).PutK(GetC(k_144, "wink", ref _ic155[40]), ((V)(1D))).Put("smile", ((V)(0.8))).Put("open", ((V)(0.25))).Put("blush", ((V)(0.5))).Put("mw", ((V)(0.9))).Put("lx", ((V)((ToNum(s_142) * 0.7)))).Put("ly", ((V)((-0.7)))).Put("sq", ((V)(0.06))).V, ((V)("o"))), "to", ref _mc156[40], ((V)(110D)), NewObj(2).PutK(GetC(k_144, "ear", ref _ic155[38]), ((V)((-22D)))).Put("sq", ((V)(0.03))).V, ((V)("io")));
A_153 = GetC(t_151, "t", ref _ic155[41]);
InvokeC(t_151, "to", ref _mc156[41], ((V)(140D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_142, ((V)((-5D))), ((V)((-37D)))), NewObj(1).PutK(GetC(k_144, "arm", ref _ic155[42]), ((V)(42D))).V), ((V)("o")));
{
double i_157 = 0;
i_157 = 0D;
while (true) {
if (!((i_157 < 4D))) break;
InvokeC(InvokeC(t_151, "to", ref _mc156[42], ((V)(100D)), NewObj(2).PutK(GetC(k_144, "hy", ref _ic155[45]), ((V)((-41D)))).PutK(GetC(k_144, "hx", ref _ic155[46]), ((V)((LtN(s_142, 0D) ? (-7D) : 7D)))).V, ((V)("o"))), "to", ref _mc156[43], ((V)(100D)), NewObj(2).PutK(GetC(k_144, "hy", ref _ic155[43]), ((V)((-35D)))).PutK(GetC(k_144, "hx", ref _ic155[44]), ((V)((LtN(s_142, 0D) ? (-3D) : 3D)))).V, ((V)("io")));
i_157++;
}
}
InvokeC(t_151, "to", ref _mc156[44], ((V)(130D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_142, ((V)(0D)), ((V)(0D))), NewObj(1).PutK(GetC(k_144, "arm", ref _ic155[47]), ((V)(0D))).V), ((V)("io")));
{
double i_159 = 0;
i_159 = 0D;
while (true) {
if (!((i_159 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_151, "to", ref _mc156[45], ((V)(180D)), NewObj(4).Put("htilt", ((V)((ToNum(s_142) * 2D)))).Put("hyaw", ((V)(((-ToNum(s_142)) * 0.1)))).PutK(GetC(k_144, "ear", ref _ic155[49]), ((V)((-31D)))).Put("lean", ((V)(((-ToNum(s_142)) * 1.5)))).V, ((V)("o"))), "wait", ref _mc156[46], ((V)(90D))), "to", ref _mc156[47], ((V)(160D)), NewObj(4).Put("htilt", ((V)((ToNum(s_142) * 9D)))).Put("hyaw", ((V)((ToNum(s_142) * 0.06)))).PutK(GetC(k_144, "ear", ref _ic155[48]), ((V)((-22D)))).Put("lean", ((V)(0D))).V, ((V)("o")));
i_159++;
}
}
B_154 = GetC(t_151, "t", ref _ic155[50]);
InvokeC(InvokeC(InvokeC(InvokeC(t_151, "to", ref _mc156[48], ((V)(80D)), NewObj(10).Put("prs", ((V)(0D))).PutK(GetC(k_144, "ear", ref _ic155[54]), ((V)(18D))).Put("htilt", ((V)(((-ToNum(s_142)) * 4D)))).Put("hyaw", ((V)(0D))).PutK(GetC(k_144, "wink", ref _ic155[55]), ((V)(0D))).Put("sq", ((V)((-0.05)))).Put("hap", ((V)(1D))).Put("mw", ((V)(1D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).V, ((V)("o"))), "to", ref _mc156[49], ((V)(140D)), NewObj(3).PutK(GetC(k_144, "ear", ref _ic155[53]), ((V)((-9D)))).Put("htilt", ((V)((ToNum(s_142) * 2D)))).Put("sq", ((V)(0.02))).V, ((V)("io"))), "to", ref _mc156[50], ((V)(140D)), NewObj(3).PutK(GetC(k_144, "ear", ref _ic155[52]), ((V)(4D))).Put("htilt", ((V)(0D))).Put("sq", ((V)(0D))).V, ((V)("io"))), "to", ref _mc156[51], ((V)(120D)), NewObj(1).PutK(GetC(k_144, "ear", ref _ic155[51]), ((V)(0D))).V, ((V)("io")));
Call(headShake_18, V.Undef, t_151, ((V)(1D)), ((V)(85D)));
InvokeC(InvokeC(InvokeC(t_151, "to", ref _mc156[52], ((V)(180D)), Lit(ref _sh[37], _ln[37], ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc156[53], ((V)(250D))), "to", ref _mc156[54], ((V)(200D)), Lit(ref _sh[36], _ln[36], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return new Tup(A_153, B_154);
return default;
}, 1, "", true));
return default;
}, 1, "", true);
Call(ear_26, V.Undef, ((V)((-1D))));
Call(ear_26, V.Undef, ((V)(1D)));
Call(mk_23, V.Undef, ((V)("hold_nose")), ((V)("Nose")), ((V)("Boop - held: cross-eyed at your finger with a silly smile, and he stays that way. A sneeze keeps trying to come - his head jerks back, ah... ah... - but it can't while you hold it. Let go: AH-CHOO! Then he rubs his nose.")), Arr(((V)(50D)), ((V)(54D))), FnTup((V _arrowThis168, int _argc161, V t_167, V _a164, V _a165, V _a166, V[] _rest162) => {
MC[] _mc171 = _mc;
IC[] _ic172 = _ic;
V A_169 = default;
V B_170 = default;
InvokeC(InvokeC(t_167, "to", ref _mc171[55], ((V)(90D)), Lit(ref _sh[39], _ln[39], ((V)(1.1)), ((V)((-0.08))), ((V)(0.05)), ((V)(1D)), ((V)(0.7)), ((V)(0.3)), ((V)(0.8)), ((V)(0.25)), ((V)(0.8)), ((V)(0.5))), ((V)("o"))), "to", ref _mc171[56], ((V)(120D)), Lit(ref _sh[38], _ln[38], ((V)(0.03))), ((V)("io")));
A_169 = GetC(t_167, "t", ref _ic172[56]);
{
double i_173 = 0;
i_173 = 0D;
while (true) {
if (!((i_173 < 3D))) break;
InvokeC(InvokeC(t_167, "to", ref _mc171[57], ((V)(170D)), Lit(ref _sh[41], _ln[41], ((V)((0.26 + (i_173 * 0.05)))), ((V)((-0.04))), ((V)(22D)), ((V)(22D)), ((V)((-6D))), ((V)((-6D)))), ((V)("o"))), "to", ref _mc171[58], ((V)(150D)), Lit(ref _sh[40], _ln[40], ((V)(0.04)), ((V)(0.03)), ((V)(6D)), ((V)(6D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_173++;
}
}
InvokeC(t_167, "to", ref _mc171[59], ((V)(120D)), Lit(ref _sh[42], _ln[42], ((V)(0.12))), ((V)("o")));
Call(shiver_24, V.Undef, t_167, ((V)(280D)));
InvokeC(t_167, "to", ref _mc171[60], ((V)(150D)), Lit(ref _sh[43], _ln[43], ((V)((-0.08))), ((V)(0.03)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
B_170 = GetC(t_167, "t", ref _ic172[57]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_167, "to", ref _mc171[61], ((V)(200D)), Lit(ref _sh[47], _ln[47], ((V)(0D)), ((V)(0.48)), ((V)(0.55)), ((V)(0.85)), ((V)((-0.12))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("o"))), "to", ref _mc171[62], ((V)(80D)), Lit(ref _sh[46], _ln[46], ((V)((-0.55))), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)(0.24)), ((V)(0.5)), ((V)(16D)), ((V)(16D))), ((V)("o"))), "e", ref _mc171[63], ((V)("emit")), ((V)("sneeze")), ((V)("nose")), ((V)(12D))), "to", ref _mc171[64], ((V)(240D)), Lit(ref _sh[45], _ln[45], ((V)((-0.1))), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc171[65], ((V)(200D)), Lit(ref _sh[44], _ln[44], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_167, "to", ref _mc171[66], ((V)(160D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-18D))))), ((V)("o"))), "osc", ref _mc171[67], ((V)(400D)), ((V)(3D)), Lit(ref _sh[50], _ln[50], ((V)((-15D)))), Lit(ref _sh[51], _ln[51], ((V)((-11D))))), "to", ref _mc171[68], ((V)(220D)), Lit(ref _sh[49], _ln[49], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc171[69], ((V)(200D))), "to", ref _mc171[70], ((V)(200D)), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return new Tup(A_169, B_170);
return default;
}, 1, "", true));
side_27 = Fn((V _arrowThis182, int _argc175, V s_181, V _a178, V _a179, V _a180, V[] _rest176) => {
V k_183 = default;
V j_184 = default;
double d_185 = 0;
k_183 = Call(S_10, V.Undef, s_181);
j_184 = Call(S_10, V.Undef, ((V)((-ToNum(s_181)))));
d_185 = (-ToNum(s_181));
Call(mk_23, V.Undef, ((V)(string.Concat("hold_side", (LtN(s_181, 0D) ? "L" : "R")))), ((V)(string.Concat((LtN(s_181, 0D) ? "Left" : "Right"), " side"))), ((V)("Pushed over: he tips away on one foot with a wide-eyed, grinning \"whoa!\" face that stays. He snaps back onto his feet, both paws on your finger, and shoves back against it again and again. Let go and he lurches into the gap, catches himself and brushes his fur.")), Arr(((V)((LtN(s_181, 0D) ? 30D : 70D))), ((V)(76D))), FnTup((V _arrowThis193, int _argc186, V t_192, V _a189, V _a190, V _a191, V[] _rest187) => {
MC[] _mc199 = _mc;
IC[] _ic198 = _ic;
V p0_194 = default;
V A_195 = default;
V B_196 = default;
V a_197 = default;
InvokeC(t_192, "to", ref _mc199[71], ((V)(90D)), NewObj(13).Put("prs", ((V)(1.3))).Put("x", ((V)((d_185 * 3D)))).Put("lean", ((V)((d_185 * 3.5)))).Put("tilt", ((V)((d_185 * 9D)))).Put("sq", ((V)(0.05))).Put("wide", ((V)(0.7))).Put("open", ((V)(0.45))).Put("smile", ((V)(0.8))).Put("blush", ((V)(0.4))).Put("lx", ((V)((ToNum(s_181) * 0.8)))).PutK(GetC(k_183, "foot", ref _ic198[58]), ((V)(3D))).PutK(GetC(j_184, "arm", ref _ic198[59]), ((V)(55D))).PutK(GetC(k_183, "arm", ref _ic198[60]), ((V)(20D))).V, ((V)("o")));
InvokeC(t_192, "to", ref _mc199[72], ((V)(200D)), NewObj(8).Put("tilt", ((V)((d_185 * 5D)))).Put("lean", ((V)((d_185 * 2D)))).Put("x", ((V)((d_185 * 4D)))).PutK(GetC(k_183, "foot", ref _ic198[61]), ((V)(0D))).PutK(GetC(j_184, "arm", ref _ic198[62]), ((V)(8D))).PutK(GetC(k_183, "arm", ref _ic198[63]), ((V)(6D))).Put("turn", ((V)((ToNum(s_181) * 0.2)))).Put("sq", ((V)(0.06))).V, ((V)("io")));
p0_194 = Call(o_13, V.Undef, Call(hand_11, V.Undef, s_181, ((V)((-6D))), ((V)((-2D)))), Call(hand_11, V.Undef, ((V)((-ToNum(s_181)))), ((V)(15D)), ((V)((-4D)))), NewObj(5).PutK(GetC(k_183, "arm", ref _ic198[64]), ((V)(8D))).PutK(GetC(j_184, "arm", ref _ic198[65]), ((V)(6D))).Put("tilt", ((V)((d_185 * 5D)))).Put("x", ((V)((d_185 * 4D)))).Put("sq", ((V)(0.06))).V);
InvokeC(t_192, "to", ref _mc199[73], ((V)(140D)), p0_194, ((V)("o")));
A_195 = GetC(t_192, "t", ref _ic198[66]);
{
double i_200 = 0;
i_200 = 0D;
while (true) {
if (!((i_200 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_192, "to", ref _mc199[74], ((V)(150D)), NewObj(5).Put("tilt", ((V)((d_185 * 2.5)))).Put("x", ((V)((d_185 * 3D)))).Put("sq", ((V)(0.08))).PutK(GetC(j_184, "foot", ref _ic198[69]), ((V)(2D))).PutK(GetC(k_183, "hx", ref _ic198[70]), ((V)((LtN(s_181, 0D) ? (-8D) : 8D)))).V, ((V)("o"))), "to", ref _mc199[75], ((V)(90D)), NewObj(1).PutK(GetC(j_184, "foot", ref _ic198[68]), ((V)(0D))).V, ((V)("i"))), "to", ref _mc199[76], ((V)(200D)), NewObj(4).Put("tilt", ((V)((d_185 * 6D)))).Put("x", ((V)((d_185 * 4.2)))).Put("sq", ((V)(0.05))).PutK(GetC(k_183, "hx", ref _ic198[67]), ((V)((LtN(s_181, 0D) ? (-6D) : 6D)))).V, ((V)("io")));
i_200++;
}
}
InvokeC(t_192, "to", ref _mc199[77], ((V)(140D)), p0_194, ((V)("o")));
B_196 = GetC(t_192, "t", ref _ic198[71]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_192, "to", ref _mc199[78], ((V)(100D)), Call(o_13, V.Undef, NOHANDS_14, NewObj(8).Put("prs", ((V)(0D))).Put("tilt", ((V)(((-d_185) * 9D)))).Put("x", ((V)(((-d_185) * 2D)))).Put("lean", ((V)(((-d_185) * 3D)))).Put("wide", ((V)(0.9))).Put("open", ((V)(0.45))).PutK(GetC(j_184, "arm", ref _ic198[78]), ((V)(55D))).PutK(GetC(k_183, "arm", ref _ic198[79]), ((V)(55D))).V), ((V)("o"))), "to", ref _mc199[79], ((V)(140D)), NewObj(2).PutK(GetC(k_183, "foot", ref _ic198[77]), ((V)(3.5))).Put("x", ((V)(((-d_185) * 3D)))).V, ((V)("o"))), "to", ref _mc199[80], ((V)(160D)), NewObj(3).PutK(GetC(k_183, "foot", ref _ic198[76]), ((V)(0D))).Put("tilt", ((V)(((-d_185) * 3D)))).Put("sq", ((V)(0.07))).V, ((V)("i"))), "to", ref _mc199[81], ((V)(220D)), NewObj(6).Put("tilt", ((V)((d_185 * 1D)))).Put("sq", ((V)(0D))).PutK(GetC(j_184, "arm", ref _ic198[74]), ((V)(10D))).PutK(GetC(k_183, "arm", ref _ic198[75]), ((V)(10D))).Put("wide", ((V)(0.2))).Put("open", ((V)(0D))).V, ((V)("io"))), "to", ref _mc199[82], ((V)(220D)), NewObj(7).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).Put("turn", ((V)(0D))).Put("lx", ((V)(0D))).PutK(GetC(j_184, "arm", ref _ic198[72]), ((V)(0D))).PutK(GetC(k_183, "arm", ref _ic198[73]), ((V)(0D))).Put("wide", ((V)(0D))).V, ((V)("io")));
a_197 = GetC(t_192, "t", ref _ic198[80]);
InvokeC(t_192, "to", ref _mc199[83], ((V)(400D)), Lit(ref _sh[52], _ln[52], ((V)(0D))), ((V)("io")));
Call(para_19, V.Undef, t_192, a_197, Fn((V _arrowThis209, int _argc202, V u_208, V _a205, V _a206, V _a207, V[] _rest203) => {
return Call(steps_15, V.Undef, u_208, ((V)(400D)), ((V)(2D)), ((V)(2.2)));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_192, "to", ref _mc199[84], ((V)(160D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_181, ((V)((-3D))), ((V)((-2D)))), NewObj(4).PutK(GetC(k_183, "arm", ref _ic198[86]), ((V)(10D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.2))).V), ((V)("o"))), "to", ref _mc199[85], ((V)(320D)), NewObj(2).PutK(GetC(k_183, "hy", ref _ic198[84]), ((V)(7D))).PutK(GetC(k_183, "hx", ref _ic198[85]), ((V)((LtN(s_181, 0D) ? (-2D) : 2D)))).V, ((V)("io"))), "to", ref _mc199[86], ((V)(200D)), NewObj(7).PutK(GetC(k_183, "hx", ref _ic198[81]), ((V)(0D))).PutK(GetC(k_183, "hy", ref _ic198[82]), ((V)(0D))).PutK(GetC(k_183, "arm", ref _ic198[83]), ((V)(0D))).Put("hap", ((V)(0D))).Put("open", ((V)(0D))).Put("blush", ((V)(0D))).Put("smile", ((V)(0.5))).V, ((V)("io")));
return new Tup(A_195, B_196);
return default;
}, 1, "", true));
return default;
}, 1, "", true);
Call(side_27, V.Undef, ((V)((-1D))));
Call(side_27, V.Undef, ((V)(1D)));
foot_28 = Fn((V _arrowThis217, int _argc210, V s_216, V _a213, V _a214, V _a215, V[] _rest211) => {
V k_218 = default;
V j_219 = default;
double d_220 = 0;
k_218 = Call(S_10, V.Undef, s_216);
j_219 = Call(S_10, V.Undef, ((V)((-ToNum(s_216)))));
d_220 = (-ToNum(s_216));
Call(mk_23, V.Undef, ((V)(string.Concat("hold_foot", (LtN(s_216, 0D) ? "L" : "R")))), ((V)(string.Concat((LtN(s_216, 0D) ? "Left" : "Right"), " foot"))), ((V)("Foot pinned to the floor: he looks down at it, wide-eyed with a surprised grin - and keeps that look. He yanks to pull it free and can't - tugs, wobbles with his arms flung out, tugs again. Let go and the foot pops free; he shakes it out.")), Arr(((V)((LtN(s_216, 0D) ? 38D : 62D))), ((V)(92D))), FnTup((V _arrowThis228, int _argc221, V t_227, V _a224, V _a225, V _a226, V[] _rest222) => {
MC[] _mc231 = _mc;
IC[] _ic232 = _ic;
V A_229 = default;
V B_230 = default;
InvokeC(InvokeC(t_227, "to", ref _mc231[87], ((V)(90D)), Lit(ref _sh[54], _ln[54], ((V)(1.1)), ((V)(0.06)), ((V)(0.5)), ((V)(0.8)), ((V)(0.3)), ((V)(0.4)), ((V)(1D)), ((V)((ToNum(s_216) * 0.5))), ((V)((-0.3))), ((V)((ToNum(s_216) * 0.12)))), ((V)("o"))), "to", ref _mc231[88], ((V)(110D)), Lit(ref _sh[53], _ln[53], ((V)(0.03))), ((V)("io")));
A_229 = GetC(t_227, "t", ref _ic232[87]);
{
double i_233 = 0;
i_233 = 0D;
while (true) {
if (!((i_233 < 3D))) break;
InvokeC(InvokeC(Invoke(InvokeC(t_227, "to", ref _mc231[89], ((V)(150D)), NewObj(7).Put("tilt", ((V)((d_220 * 5.5)))).Put("x", ((V)((d_220 * 1.3)))).Put("lean", ((V)((d_220 * 2.5)))).Put("sq", ((V)((-0.05)))).PutK(GetC(j_219, "foot", ref _ic232[89]), ((V)(1.6))).Put("armL", ((V)(42D))).Put("armR", ((V)(42D))).V, ((V)("o"))), "osc", ((V)(240D)), ((V)(3D)), Lit(ref _sh[56], _ln[56], ((V)((d_220 * 7D)))), Lit(ref _sh[57], _ln[57], ((V)((d_220 * 4.5)))), ((V)("io"))), "to", ref _mc231[90], ((V)(150D)), NewObj(7).Put("tilt", ((V)(((-d_220) * 1D)))).Put("x", ((V)(0D))).Put("lean", ((V)(0D))).Put("sq", ((V)(0.05))).PutK(GetC(j_219, "foot", ref _ic232[88]), ((V)(0D))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).V, ((V)("o"))), "to", ref _mc231[91], ((V)(110D)), Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0.03)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_233++;
}
}
B_230 = GetC(t_227, "t", ref _ic232[90]);
InvokeC(InvokeC(t_227, "to", ref _mc231[92], ((V)(100D)), NewObj(9).Put("prs", ((V)(0D))).PutK(GetC(k_218, "foot", ref _ic232[92]), ((V)(5.5))).Put("lift", ((V)(1.2))).Put("tilt", ((V)(((-d_220) * 4D)))).Put("sq", ((V)((-0.08)))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("wide", ((V)(0.8))).Put("open", ((V)(0.3))).V, ((V)("o"))), "to", ref _mc231[93], ((V)(200D)), NewObj(7).Put("lift", ((V)(0D))).PutK(GetC(k_218, "foot", ref _ic232[91]), ((V)(3D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0.03))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).Put("wide", ((V)(0.2))).V, ((V)("io")));
Call(pawShake_20, V.Undef, t_227, s_216, ((V)(1D)));
InvokeC(InvokeC(InvokeC(t_227, "to", ref _mc231[94], ((V)(220D)), Lit(ref _sh[59], _ln[59], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc231[95], ((V)(200D))), "to", ref _mc231[96], ((V)(200D)), Lit(ref _sh[58], _ln[58], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return new Tup(A_229, B_230);
return default;
}, 1, "", true));
return default;
}, 1, "", true);
Call(foot_28, V.Undef, ((V)((-1D))));
Call(foot_28, V.Undef, ((V)(1D)));
Call(mk_23, V.Undef, ((V)("hold_tail")), ((V)("Tail")), ((V)("Tail caught: a wide-eyed, giggly \"hey!\" face, eyes on his tail - and that face stays. He glances back at it, then tries to march away - feet going, arms pumping, nowhere fast - looking back over his shoulder. Let go and he shoots forward, stumbles, and turns round with a cheeky head-tilt grin, tail swishing.")), Arr(((V)(86D)), ((V)(70D))), FnTup((V _arrowThis242, int _argc235, V t_241, V _a238, V _a239, V _a240, V[] _rest236) => {
MC[] _mc247 = _mc;
IC[] _ic248 = _ic;
V p0_243 = default;
V A_244 = default;
V B_245 = default;
V a_246 = default;
InvokeC(t_241, "to", ref _mc247[97], ((V)(90D)), Lit(ref _sh[60], _ln[60], ((V)(1.1)), ((V)((-0.3))), ((V)(12D)), ((V)(0.1)), ((V)(0.8)), ((V)(0.5)), ((V)(0.85)), ((V)(0.4)), ((V)(0.9))), ((V)("o")));
InvokeC(InvokeC(t_241, "to", ref _mc247[98], ((V)(240D)), Lit(ref _sh[61], _ln[61], ((V)(34D)), ((V)(0.55)), ((V)(0.05))), ((V)("io"))), "wait", ref _mc247[99], ((V)(100D)));
p0_243 = Lit(ref _sh[62], _ln[62], ((V)((-14D))), ((V)((-0.25))), ((V)((-2.5))), ((V)((-1.5))), ((V)((-4D))), ((V)(16D)), ((V)((-0.4))), ((V)(0D)), ((V)(0D)), ((V)(0.05)));
InvokeC(t_241, "to", ref _mc247[100], ((V)(240D)), p0_243, ((V)("io")));
A_244 = GetC(t_241, "t", ref _ic248[93]);
{
double i_249 = 0;
i_249 = 0D;
while (true) {
if (!((i_249 < 6D))) break;
double a_251 = 0;
a_251 = (i_249 % 2D);
InvokeC(InvokeC(t_241, "to", ref _mc247[101], ((V)(120D)), Lit(ref _sh[64], _ln[64], ((V)((NumTruthy(a_251) ? 0D : 3D))), ((V)((NumTruthy(a_251) ? 3D : 0D))), ((V)((NumTruthy(a_251) ? 32D : 4D))), ((V)((NumTruthy(a_251) ? 4D : 32D))), ((V)((-2.2))), ((V)(0.02))), ((V)("o"))), "to", ref _mc247[102], ((V)(100D)), Lit(ref _sh[63], _ln[63], ((V)(0D)), ((V)(0D)), ((V)((-1.5))), ((V)(0.05))), ((V)("i")));
i_249++;
}
}
InvokeC(InvokeC(InvokeC(t_241, "to", ref _mc247[103], ((V)(220D)), Lit(ref _sh[65], _ln[65], ((V)(30D)), ((V)(0.55)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc247[104], ((V)(260D))), "to", ref _mc247[105], ((V)(220D)), p0_243, ((V)("io")));
B_245 = GetC(t_241, "t", ref _ic248[94]);
InvokeC(InvokeC(InvokeC(InvokeC(t_241, "to", ref _mc247[106], ((V)(110D)), Lit(ref _sh[69], _ln[69], ((V)(0D)), ((V)((-7D))), ((V)((-4.5))), ((V)((-9D))), ((V)(0.4)), ((V)(0D)), ((V)(50D)), ((V)(50D)), ((V)(0.8)), ((V)(0.4)), ((V)(0D))), ((V)("o"))), "to", ref _mc247[107], ((V)(130D)), Lit(ref _sh[68], _ln[68], ((V)(3.5))), ((V)("o"))), "to", ref _mc247[108], ((V)(160D)), Lit(ref _sh[67], _ln[67], ((V)(0D)), ((V)((-2D))), ((V)(0.08))), ((V)("i"))), "to", ref _mc247[109], ((V)(220D)), Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)((-1D))), ((V)(0D)), ((V)(8D)), ((V)(8D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_241, "to", ref _mc247[110], ((V)(380D)), Lit(ref _sh[72], _ln[72], ((V)(0D)), ((V)(0D)), ((V)((-0.1))), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0.3)), ((V)(1D)), ((V)(1D)), ((V)(0.9))), ((V)("io"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[70], _ln[70], ((V)(26D))), Lit(ref _sh[71], _ln[71], ((V)((-16D)))), ((V)("io"))), "wait", ref _mc247[111], ((V)(120D)));
InvokeC(t_241, "to", ref _mc247[112], ((V)(380D)), Lit(ref _sh[73], _ln[73], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_246 = GetC(t_241, "t", ref _ic248[95]);
InvokeC(t_241, "to", ref _mc247[113], ((V)(420D)), Lit(ref _sh[74], _ln[74], ((V)(0D))), ((V)("io")));
Call(para_19, V.Undef, t_241, a_246, Fn((V _arrowThis259, int _argc252, V u_258, V _a255, V _a256, V _a257, V[] _rest253) => {
return Call(steps_15, V.Undef, u_258, ((V)(420D)), ((V)(2D)), ((V)(2.2)));
}, 1, "", true));
return new Tup(A_244, B_245);
return default;
}, 1, "", true));
SetC(ST_21, "hold_all@mittens", Lit(ref _sh[75], _ln[75], Arr(((V)("hold_head")), ((V)("hold_belly")), ((V)("hold_cheekL")), ((V)("hold_earR")), ((V)("hold_nose")), ((V)("hold_sideL")), ((V)("hold_footR")), ((V)("hold_tail")), ((V)("hold_cheekR")), ((V)("hold_earL")), ((V)("hold_sideR")), ((V)("hold_footL"))), NewObj(0).V), ref _ic30[96]);
SetC(D_22, "hold_all", Arr(((V)("Every spot in turn")), ((V)("Plays all 12 hold reactions one after another."))), ref _ic30[97]);
InvokeC(R_8, "add", ref _mc260[114], ST_21);
ITEMS_29 = Arr(((V)("hold_all")), ((V)("hold_head")), ((V)("hold_earL")), ((V)("hold_earR")), ((V)("hold_cheekL")), ((V)("hold_cheekR")), ((V)("hold_nose")), ((V)("hold_belly")), ((V)("hold_sideL")), ((V)("hold_sideR")), ((V)("hold_footL")), ((V)("hold_footR")), ((V)("hold_tail")));
if (!(Truthy(InvokeC(GetC(R_8, "GROUPS", ref _ic30[99]), "some", ref _mc260[115], Fn((V _arrowThis268, int _argc261, V g_267, V _a264, V _a265, V _a266, V[] _rest262) => {
IC[] _ic269 = _ic;
return (SEqS(GetC(g_267, "name", ref _ic269[98]), "Hold & squish") ? V.True : V.False);
}, 1, "", true))))) {
V i_270 = default;
i_270 = InvokeC(GetC(R_8, "GROUPS", ref _ic30[101]), "findIndex", ref _mc260[116], Fn((V _arrowThis278, int _argc271, V g_277, V _a274, V _a275, V _a276, V[] _rest272) => {
IC[] _ic279 = _ic;
return (SEqS(GetC(g_277, "name", ref _ic279[100]), "Poke") ? V.True : V.False);
}, 1, "", true));
InvokeC(GetC(R_8, "GROUPS", ref _ic30[102]), "splice", ref _mc260[118], Add(i_270, ((V)(1D))), ((V)(0D)), Lit(ref _sh[76], _ln[76], ((V)("Hold & squish")), ((V)("Press and hold a spot")), Arr(((V)("mittens"))), InvokeC(ITEMS_29, "map", ref _mc260[117], FnTup((V _arrowThis287, int _argc280, V n_286, V _a283, V _a284, V _a285, V[] _rest281) => {
return new Tup(n_286, GetI(GetK(D_22, n_286), 0), GetI(GetK(D_22, n_286), 1));
}, 1, "", true))));
}
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
