// snack-eats.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_snack_eats_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("y$", "");
_ic = NewIC(21);
_mc = NewMC(73);
_sh = new Shape[67];
_ln = new string[][] {
new string[] { "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "armR", "close", "open" },
new string[] { "armR", "open", "mw", "puff" },
new string[] { "open", "mw", "puff" },
new string[] { "armR", "close" },
new string[] { "close" },
new string[] { "close", "smile" },
new string[] { "sq" },
new string[] { "sq", "hap", "smile" },
new string[] { "blush" },
new string[] { "savor", "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "puff", "open", "mw", "pitch" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "pitch", "ly" },
new string[] { "hap", "smile" },
new string[] { "chewMs", "crumbs", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "pitch", "ly", "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "pitch", "ly", "sq" },
new string[] { "hap", "smile" },
new string[] { "tilt", "x" },
new string[] { "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "pitch", "ly" },
new string[] { "fw", "earL", "earR" },
new string[] { "fw" },
new string[] { "hap", "smile", "earL", "earR" },
new string[] { "chewMs", "chewN", "crumbs", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "split", "open", "wide" },
new string[] { "split", "open", "wide" },
new string[] { "split" },
new string[] { "split" },
new string[] { "hap", "smile" },
new string[] { "fan", "tilt" },
new string[] { "open", "crumbs", "puff", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "sq", "tw" },
new string[] { "melt", "sq", "tw", "close" },
new string[] { "melt", "sq", "hap", "smile", "close" },
new string[] { "blush" },
new string[] { "open", "savor", "chewMs", "crumbs", "armsUp", "txt", "post", "yum", "love" },
new string[] { "tongue", "open", "pitch" },
new string[] { "tongue", "open" },
new string[] { "pitch", "ly" },
new string[] { "chy" },
new string[] { "chy", "htilt" },
new string[] { "chb", "htilt" },
new string[] { "chb", "htilt" },
new string[] { "hap", "smile" },
new string[] { "open", "chewMs", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "swirl", "pitch" },
new string[] { "pitch", "ly", "swirl" },
new string[] { "swirl", "pop" },
new string[] { "swirl", "pop" },
new string[] { "hap", "smile" },
new string[] { "stw", "pop" },
new string[] { "stw", "pop" },
new string[] { "chewMs", "crumbs", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "close", "htilt", "pitch" },
new string[] { "close", "htilt", "pitch" },
new string[] { "hap", "smile" },
new string[] { "open", "chewMs", "savor", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun" }
};
Call(Named(boot_28 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic27 = _ic;
V R_8 = default;
V hand_9 = default;
V both_10 = default;
V o_11 = default;
V NOHANDS_12 = default;
V jump_13 = default;
V swing_14 = default;
V jelly_15 = default;
V EAR_16 = default;
V sniffF_17 = default;
V lipLick_18 = default;
V hearts_19 = default;
V para_20 = default;
V pat_21 = default;
V buildAll_22 = default;
V REACT_23 = default;
V hop_24 = default;
V kiss_25 = default;
V CARDS_26 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(GV("window", ref _ic27[0]), "RiveRig", ref _ic27[1]);
if ((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "EATKIT", ref _ic27[2])))) || !(Truthy(GetC(R_8, "SNACKLIB", ref _ic27[3])))) || !(Truthy(GetC(R_8, "EATLIB", ref _ic27[4]))))) {
Call(GV("setTimeout", ref _ic27[5]), V.Undef, boot_28.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "snackEatV", ref _ic27[6]))) {
return default;
}
SetC(R_8, "snackEatV", ((V)(1D)), ref _ic27[7]);
{ V _t29 = GetC(R_8, "PETLIB", ref _ic27[8]);
if (_t29.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t29));
{ V _t30 = Get(_t29, "hand");
hand_9 = _t30; }
{ V _t31 = Get(_t29, "both");
both_10 = _t31; }
{ V _t32 = Get(_t29, "o");
o_11 = _t32; }
{ V _t33 = Get(_t29, "NOHANDS");
NOHANDS_12 = _t33; }
{ V _t34 = Get(_t29, "jump");
jump_13 = _t34; }
{ V _t35 = Get(_t29, "swing");
swing_14 = _t35; }
{ V _t36 = Get(_t29, "jelly");
jelly_15 = _t36; } }
{ V _t37 = GetC(R_8, "EATKIT", ref _ic27[9]);
if (_t37.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t37));
{ V _t38 = Get(_t37, "EAR");
EAR_16 = _t38; }
{ V _t39 = Get(_t37, "sniffF");
sniffF_17 = _t39; }
{ V _t40 = Get(_t37, "lipLick");
lipLick_18 = _t40; }
{ V _t41 = Get(_t37, "hearts");
hearts_19 = _t41; }
{ V _t42 = Get(_t37, "para");
para_20 = _t42; }
{ V _t43 = Get(_t37, "pat");
pat_21 = _t43; }
{ V _t44 = Get(_t37, "buildAll");
buildAll_22 = _t44; } }
{ V _t45 = GetC(R_8, "EATLIB", ref _ic27[10]);
if (_t45.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t45));
{ V _t46 = Get(_t45, "REACT");
REACT_23 = _t46; } }
Object_assign(EAR_16, Lit(ref _sh[0], _ln[0], ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(1D)), ((V)(1D))));
hop_24 = Fn((V _arrowThis56, int _argc47, V t_53, V h_54, V ev_55, V _a52, V[] _rest48) => {
return Call(jump_13, V.Undef, t_53, Lit(ref _sh[1], _ln[1], (h_54 is var _t57 && Truthy(_t57) ? _t57 : ((V)(6D))), ((V)(140D)), ((V)(190D)), ((V)(0.14)), ((V)(40D)), ev_55));
}, 3, "", true);
kiss_25 = Fn((V _arrowThis65, int _argc58, V t_64, V _a61, V _a62, V _a63, V[] _rest59) => {
MC[] _mc66 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_64, "to", ref _mc66[0], ((V)(260D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D)))), Lit(ref _sh[5], _ln[5], ((V)(20D)), ((V)(0.9)))), ((V)("io"))), "to", ref _mc66[1], ((V)(130D)), Lit(ref _sh[4], _ln[4], ((V)(0.3)), ((V)(0.5)), ((V)((-0.2)))), ((V)("o"))), "to", ref _mc66[2], ((V)(220D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-10D)))), Lit(ref _sh[3], _ln[3], ((V)(80D)), ((V)(0.25)), ((V)(1D)), ((V)(0D)))), ((V)("o"))), "e", ref _mc66[3], ((V)("emit")), ((V)("spark")), ((V)("pawR")), ((V)(3D))), "wait", ref _mc66[4], ((V)(250D))), "to", ref _mc66[5], ((V)(300D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[2], _ln[2], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
}, 1, "", true);
CARDS_26 = Lit(ref _sh[66], _ln[66], Lit(ref _sh[11], _ln[11], ((V)(0.7)), ((V)(145D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)("Slow soft bites, savours it with eyes shut, then sinks into a happy wobble.")), Fn((V _arrowThis74, int _argc67, V t_73, V _a70, V _a71, V _a72, V[] _rest68) => {
return Call(sniffF_17, V.Undef, t_73, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis82, int _argc75, V t_81, V _a78, V _a79, V _a80, V[] _rest76) => {
MC[] _mc83 = _mc;
return InvokeC(InvokeC(InvokeC(t_81, "to", ref _mc83[6], ((V)(300D)), Lit(ref _sh[7], _ln[7], ((V)(0.6)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc83[7], ((V)(250D))), "to", ref _mc83[8], ((V)(250D)), Lit(ref _sh[6], _ln[6], ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis91, int _argc84, V t_90, V _a87, V _a88, V _a89, V[] _rest85) => {
MC[] _mc92 = _mc;
InvokeC(InvokeC(t_90, "to", ref _mc92[9], ((V)(500D)), Lit(ref _sh[9], _ln[9], ((V)(0.16)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc92[10], ((V)(900D)), Lit(ref _sh[8], _ln[8], ((V)((-0.03)))), ((V)("o")));
Call(jelly_15, V.Undef, t_90, ((V)(0.06)), ((V)(2D)), ((V)(300D)));
return default;
}, 1, "yum", true), Fn((V _arrowThis100, int _argc93, V t_99, V _a96, V _a97, V _a98, V[] _rest94) => {
MC[] _mc101 = _mc;
IC[] _ic102 = _ic;
Call(hearts_19, V.Undef, t_99, ((V)(2D)));
InvokeC(t_99, "to", ref _mc101[11], ((V)(300D)), Lit(ref _sh[10], _ln[10], ((V)(1D))), ((V)("io")));
InvokeC(GetC(CARDS_26, "mallow", ref _ic102[11]), "yum", ref _mc101[12], t_99);
return default;
}, 1, "love", true)), Lit(ref _sh[16], _ln[16], ((V)(135D)), ((V)(1D)), ((V)(1D)), ((V)("Blows on it to cool it first (a puff of steam), neat bites, steam puffs out of his knot when he is happy.")), Fn((V _arrowThis110, int _argc103, V t_109, V _a106, V _a107, V _a108, V[] _rest104) => {
MC[] _mc111 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_109, "to", ref _mc111[13], ((V)(250D)), Lit(ref _sh[14], _ln[14], ((V)(0.6)), ((V)((-0.08))), ((V)(0.6))), ((V)("io"))), "to", ref _mc111[14], ((V)(160D)), Lit(ref _sh[13], _ln[13], ((V)((-0.3))), ((V)(0.3)), ((V)(0.5))), ((V)("o"))), "e", ref _mc111[15], ((V)("emit")), ((V)("steam")), ((V)("mouth")), ((V)(2D))), "to", ref _mc111[16], ((V)(260D)), Lit(ref _sh[12], _ln[12], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis119, int _argc112, V t_118, V _a115, V _a116, V _a117, V[] _rest113) => {
return Call(lipLick_18, V.Undef, t_118);
}, 1, "post", true), Fn((V _arrowThis127, int _argc120, V t_126, V _a123, V _a124, V _a125, V[] _rest121) => {
MC[] _mc128 = _mc;
InvokeC(t_126, "to", ref _mc128[17], ((V)(160D)), Lit(ref _sh[15], _ln[15], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(hop_24, V.Undef, t_126, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(4D)))));
return default;
}, 1, "yum", true), Fn((V _arrowThis136, int _argc129, V t_135, V _a132, V _a133, V _a134, V[] _rest130) => {
MC[] _mc137 = _mc;
IC[] _ic138 = _ic;
Call(hearts_19, V.Undef, t_135, ((V)(2D)));
InvokeC(t_135, "e", ref _mc137[18], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D)));
InvokeC(GetC(CARDS_26, "bao", ref _ic138[12]), "yum", ref _mc137[19], t_135);
return default;
}, 1, "love", true)), Lit(ref _sh[23], _ln[23], ((V)(2D)), ((V)(0.8)), ((V)(1D)), ((V)("Dunks it first, like a donut in coffee, then happy chomps; rocks like a rolling wheel when he likes it.")), Fn((V _arrowThis147, int _argc139, V t_145, V H_146, V _a143, V _a144, V[] _rest140) => {
MC[] _mc152 = _mc;
IC[] _ic149 = _ic;
V L_148 = default;
L_148 = Call(o_11, V.Undef, GetC(H_146, "chest", ref _ic149[13]));
{
foreach (V _k150 in ForInKeys(L_148)) {
V q_151 = default;
q_151 = _k150;
if (Truthy(InvokeC(NewRegExp(RX0, "y$", ""), "test", ref _mc152[20], q_151))) {
OpSetK(L_148, q_151, 0, ((V)(7D)));
}
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_145, "to", ref _mc152[21], ((V)(320D)), Call(o_11, V.Undef, L_148, Lit(ref _sh[20], _ln[20], ((V)((-0.22))), ((V)(0.9)), ((V)(0.04)))), ((V)("io"))), "to", ref _mc152[22], ((V)(120D)), Lit(ref _sh[19], _ln[19], ((V)(0.08))), ((V)("o"))), "e", ref _mc152[23], ((V)("emit")), ((V)("drop")), Arr(((V)(50D)), ((V)(82D))), ((V)(2D))), "to", ref _mc152[24], ((V)(160D)), Lit(ref _sh[18], _ln[18], ((V)(0.03))), ((V)("io"))), "to", ref _mc152[25], ((V)(320D)), Call(o_11, V.Undef, GetC(H_146, "chest", ref _ic149[14]), Lit(ref _sh[17], _ln[17], ((V)((-0.05))), ((V)(0.4)), ((V)(0D)))), ((V)("io")));
return default;
}, 2, "pre", true), Fn((V _arrowThis160, int _argc153, V t_159, V _a156, V _a157, V _a158, V[] _rest154) => {
return Call(lipLick_18, V.Undef, t_159, (true ? V.True : V.False));
}, 1, "post", true), Fn((V _arrowThis168, int _argc161, V t_167, V _a164, V _a165, V _a166, V[] _rest162) => {
MC[] _mc169 = _mc;
InvokeC(InvokeC(t_167, "to", ref _mc169[26], ((V)(160D)), Lit(ref _sh[21], _ln[21], ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc169[27], ((V)("emit")), ((V)("sprinkle")), ((V)("head")), ((V)(4D)));
Call(swing_14, V.Undef, t_167, ((V)(1100D)), ((V)(3D)), Lit(ref _sh[22], _ln[22], ((V)(10D)), ((V)(2.5))));
return default;
}, 1, "yum", true), Fn((V _arrowThis177, int _argc170, V t_176, V _a173, V _a174, V _a175, V[] _rest171) => {
MC[] _mc179 = _mc;
IC[] _ic178 = _ic;
Call(hearts_19, V.Undef, t_176, ((V)(2D)));
InvokeC(GetC(CARDS_26, "dunkie", ref _ic178[15]), "yum", ref _mc179[28], t_176);
return default;
}, 1, "love", true)), Lit(ref _sh[30], _ln[30], ((V)(110D)), ((V)(0.9)), ((V)(2D)), ((V)(1D)), ((V)("Salts it first, quick crunchy bites, his fries wave when he is happy.")), Fn((V _arrowThis187, int _argc180, V t_186, V _a183, V _a184, V _a185, V[] _rest181) => {
MC[] _mc188 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_186, "to", ref _mc188[29], ((V)(200D)), Lit(ref _sh[26], _ln[26], ((V)((-0.1))), ((V)(0.7))), ((V)("io"))), "to", ref _mc188[30], ((V)(120D)), Lit(ref _sh[25], _ln[25], ((V)((-8D))), ((V)((-8D)))), ((V)("o"))), "e", ref _mc188[31], ((V)("emit")), ((V)("salt")), ((V)("head")), ((V)(4D))), "to", ref _mc188[32], ((V)(220D)), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(sniffF_17, V.Undef, t_186, ((V)(1D)));
return default;
}, 1, "pre", true), Fn((V _arrowThis196, int _argc189, V t_195, V _a192, V _a193, V _a194, V[] _rest190) => {
return Call(lipLick_18, V.Undef, t_195);
}, 1, "post", true), Fn((V _arrowThis204, int _argc197, V t_203, V _a200, V _a201, V _a202, V[] _rest198) => {
MC[] _mc205 = _mc;
InvokeC(InvokeC(InvokeC(t_203, "to", ref _mc205[33], ((V)(160D)), Lit(ref _sh[29], _ln[29], ((V)(1D)), ((V)(1D)), ((V)((-10D))), ((V)((-10D)))), ((V)("io"))), "to", ref _mc205[34], ((V)(700D)), Lit(ref _sh[28], _ln[28], ((V)(1.3))), ((V)("io"))), "to", ref _mc205[35], ((V)(400D)), Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis213, int _argc206, V t_212, V _a209, V _a210, V _a211, V[] _rest207) => {
MC[] _mc215 = _mc;
IC[] _ic214 = _ic;
Call(hearts_19, V.Undef, t_212, ((V)(2D)));
InvokeC(GetC(CARDS_26, "frybo", ref _ic214[16]), "yum", ref _mc215[36], t_212);
return default;
}, 1, "love", true)), Lit(ref _sh[37], _ln[37], ((V)(0.95)), ((V)(3D)), ((V)(1.15)), ((V)(1D)), ((V)("Opens wide (his layers lift apart), big chomps, crumbs everywhere, a cheesy squeak when he likes it.")), Fn((V _arrowThis223, int _argc216, V t_222, V _a219, V _a220, V _a221, V[] _rest217) => {
MC[] _mc224 = _mc;
return InvokeC(InvokeC(InvokeC(t_222, "to", ref _mc224[37], ((V)(220D)), Lit(ref _sh[32], _ln[32], ((V)(0.45)), ((V)(0.5)), ((V)(0.3))), ((V)("o"))), "wait", ref _mc224[38], ((V)(160D))), "to", ref _mc224[39], ((V)(220D)), Lit(ref _sh[31], _ln[31], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis232, int _argc225, V t_231, V _a228, V _a229, V _a230, V[] _rest226) => {
return Call(pat_21, V.Undef, t_231, ((V)(2D)));
}, 1, "post", true), Fn((V _arrowThis240, int _argc233, V t_239, V _a236, V _a237, V _a238, V[] _rest234) => {
MC[] _mc241 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_239, "to", ref _mc241[40], ((V)(140D)), Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc241[41], ((V)("emit")), ((V)("note")), ((V)("head")), ((V)(1D))), "to", ref _mc241[42], ((V)(160D)), Lit(ref _sh[34], _ln[34], ((V)(0.5))), ((V)("o"))), "to", ref _mc241[43], ((V)(260D)), Lit(ref _sh[33], _ln[33], ((V)(0D))), ((V)("io")));
Call(swing_14, V.Undef, t_239, ((V)(900D)), ((V)(3D)), Lit(ref _sh[36], _ln[36], ((V)(0.5)), ((V)(3D))));
return default;
}, 1, "yum", true), Fn((V _arrowThis249, int _argc242, V t_248, V _a245, V _a246, V _a247, V[] _rest243) => {
MC[] _mc251 = _mc;
IC[] _ic250 = _ic;
Call(hearts_19, V.Undef, t_248, ((V)(2D)));
InvokeC(GetC(CARDS_26, "bunbun", ref _ic250[17]), "yum", ref _mc251[44], t_248);
return default;
}, 1, "love", true)), Lit(ref _sh[44], _ln[44], ((V)(0.5)), ((V)(0.6)), ((V)(140D)), ((V)(1D)), ((V)(1D)), ((V)("Neat little snapping bites, savours it, melts a little with happiness, then firms up.")), Fn((V _arrowThis259, int _argc252, V t_258, V _a255, V _a256, V _a257, V[] _rest253) => {
MC[] _mc260 = _mc;
return InvokeC(InvokeC(t_258, "to", ref _mc260[45], ((V)(80D)), Lit(ref _sh[39], _ln[39], ((V)(1D))), ((V)("o"))), "to", ref _mc260[46], ((V)(300D)), Lit(ref _sh[38], _ln[38], ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis268, int _argc261, V t_267, V _a264, V _a265, V _a266, V[] _rest262) => {
MC[] _mc269 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_267, "to", ref _mc269[47], ((V)(700D)), Lit(ref _sh[42], _ln[42], ((V)(0.5)), ((V)(0.06)), ((V)(1D)), ((V)(1D)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc269[48], ((V)(300D))), "to", ref _mc269[49], ((V)(140D)), Lit(ref _sh[41], _ln[41], ((V)(0D)), ((V)((-0.04))), ((V)(1D)), ((V)(0D))), ((V)("o"))), "to", ref _mc269[50], ((V)(300D)), Lit(ref _sh[40], _ln[40], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis277, int _argc270, V t_276, V _a273, V _a274, V _a275, V[] _rest271) => {
MC[] _mc278 = _mc;
IC[] _ic279 = _ic;
Call(hearts_19, V.Undef, t_276, ((V)(2D)));
InvokeC(t_276, "to", ref _mc278[51], ((V)(250D)), Lit(ref _sh[43], _ln[43], ((V)(1D))), ((V)("io")));
InvokeC(GetC(CARDS_26, "choco", ref _ic279[18]), "yum", ref _mc278[52], t_276);
return default;
}, 1, "love", true)), Lit(ref _sh[53], _ln[53], ((V)(0.55)), ((V)(130D)), ((V)(1D)), ((V)("A little lick first, small bites, his cherry bobs and pops when he likes it.")), Fn((V _arrowThis287, int _argc280, V t_286, V _a283, V _a284, V _a285, V[] _rest281) => {
MC[] _mc288 = _mc;
return InvokeC(InvokeC(InvokeC(t_286, "to", ref _mc288[53], ((V)(200D)), Lit(ref _sh[47], _ln[47], ((V)((-0.08))), ((V)(0.7))), ((V)("io"))), "to", ref _mc288[54], ((V)(150D)), Lit(ref _sh[46], _ln[46], ((V)(0.9)), ((V)(0.2))), ((V)("o"))), "to", ref _mc288[55], ((V)(200D)), Lit(ref _sh[45], _ln[45], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis296, int _argc289, V t_295, V _a292, V _a293, V _a294, V[] _rest290) => {
return Call(lipLick_18, V.Undef, t_295);
}, 1, "post", true), Fn((V _arrowThis304, int _argc297, V t_303, V _a300, V _a301, V _a302, V[] _rest298) => {
MC[] _mc305 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_303, "to", ref _mc305[56], ((V)(160D)), Lit(ref _sh[52], _ln[52], ((V)(1D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[50], _ln[50], ((V)(1D)), ((V)(3D))), Lit(ref _sh[51], _ln[51], ((V)(0D)), ((V)((-3D)))), ((V)("io"))), "to", ref _mc305[57], ((V)(150D)), Lit(ref _sh[49], _ln[49], ((V)(0.8)), ((V)(0D))), ((V)("o"))), "to", ref _mc305[58], ((V)(280D)), Lit(ref _sh[48], _ln[48], ((V)(0D))), ((V)("i")));
return default;
}, 1, "yum", true), Fn((V _arrowThis313, int _argc306, V t_312, V _a309, V _a310, V _a311, V[] _rest307) => {
MC[] _mc315 = _mc;
IC[] _ic314 = _ic;
Call(hearts_19, V.Undef, t_312, ((V)(2D)));
InvokeC(GetC(CARDS_26, "scoop", ref _ic314[19]), "yum", ref _mc315[59], t_312);
return default;
}, 1, "love", true)), Lit(ref _sh[61], _ln[61], ((V)(125D)), ((V)(1D)), ((V)(1D)), ((V)("Gulps it down with his pearls swirling as he chews, then happy bubbles.")), Fn((V _arrowThis323, int _argc316, V t_322, V _a319, V _a320, V _a321, V[] _rest317) => {
MC[] _mc324 = _mc;
return InvokeC(InvokeC(t_322, "to", ref _mc324[60], ((V)(250D)), Lit(ref _sh[55], _ln[55], ((V)((-0.08))), ((V)(0.7)), ((V)(1D))), ((V)("io"))), "to", ref _mc324[61], ((V)(250D)), Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis332, int _argc325, V t_331, V _a328, V _a329, V _a330, V[] _rest326) => {
MC[] _mc333 = _mc;
return InvokeC(InvokeC(InvokeC(t_331, "to", ref _mc333[62], ((V)(300D)), Lit(ref _sh[57], _ln[57], ((V)(1.5)), ((V)(0.8))), ((V)("io"))), "e", ref _mc333[63], ((V)("emit")), ((V)("bubble")), ((V)("mouth")), ((V)(2D))), "to", ref _mc333[64], ((V)(400D)), Lit(ref _sh[56], _ln[56], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis341, int _argc334, V t_340, V _a337, V _a338, V _a339, V[] _rest335) => {
MC[] _mc342 = _mc;
InvokeC(t_340, "to", ref _mc342[65], ((V)(150D)), Lit(ref _sh[58], _ln[58], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(hop_24, V.Undef, t_340, ((V)(6D)));
InvokeC(InvokeC(t_340, "to", ref _mc342[66], ((V)(160D)), Lit(ref _sh[60], _ln[60], ((V)(1.5)), ((V)(1.5))), ((V)("o"))), "to", ref _mc342[67], ((V)(500D)), Lit(ref _sh[59], _ln[59], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis350, int _argc343, V t_349, V _a346, V _a347, V _a348, V[] _rest344) => {
MC[] _mc352 = _mc;
IC[] _ic351 = _ic;
Call(hearts_19, V.Undef, t_349, ((V)(2D)));
InvokeC(GetC(CARDS_26, "boba", ref _ic351[20]), "yum", ref _mc352[68], t_349);
return default;
}, 1, "love", true)), Lit(ref _sh[65], _ln[65], ((V)(0.6)), ((V)(145D)), ((V)(0.5)), ((V)(1D)), ((V)("Sniffs it like a food critic, a careful taste, thinks about it, then eats; a chef's kiss after.")), Fn((V _arrowThis360, int _argc353, V t_359, V _a356, V _a357, V _a358, V[] _rest354) => {
MC[] _mc361 = _mc;
Call(sniffF_17, V.Undef, t_359, ((V)(2D)));
InvokeC(InvokeC(InvokeC(t_359, "to", ref _mc361[69], ((V)(350D)), Lit(ref _sh[63], _ln[63], ((V)(0.85)), ((V)(6D)), ((V)(0.08))), ((V)("io"))), "wait", ref _mc361[70], ((V)(350D))), "to", ref _mc361[71], ((V)(250D)), Lit(ref _sh[62], _ln[62], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis369, int _argc362, V t_368, V _a365, V _a366, V _a367, V[] _rest363) => {
return Call(kiss_25, V.Undef, t_368);
}, 1, "post", true), Fn((V _arrowThis377, int _argc370, V t_376, V _a373, V _a374, V _a375, V[] _rest371) => {
MC[] _mc378 = _mc;
InvokeC(t_376, "to", ref _mc378[72], ((V)(160D)), Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(hop_24, V.Undef, t_376, ((V)(5D)));
return default;
}, 1, "yum", true), Fn((V _arrowThis386, int _argc379, V t_385, V _a382, V _a383, V _a384, V[] _rest380) => {
Call(hearts_19, V.Undef, t_385, ((V)(2D)));
Call(kiss_25, V.Undef, t_385);
Call(hop_24, V.Undef, t_385, ((V)(5D)));
return default;
}, 1, "love", true)));
Call(buildAll_22, V.Undef, CARDS_26);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
