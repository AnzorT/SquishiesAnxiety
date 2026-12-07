// house-idle.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_idle_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(37);
_mc = NewMC(123);
_sh = new Shape[99];
_ln = new string[][] {
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "hap", "smile" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "tongue", "close", "htilt" },
new string[] { "tongue", "hRy" },
new string[] { "tongue", "hRy" },
new string[] { "armR", "close", "pitch" },
new string[] { "sq", "close", "hap", "smile" },
new string[] { "armL", "armR", "hLy", "hRy", "sq", "lift", "pitch", "open", "close", "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "armL", "armR", "hLy", "hRy", "sq", "lift", "close", "pitch", "open" },
new string[] { "hap", "smile", "open" },
new string[] { "sq", "lift", "footL", "footR", "armL", "armR" },
new string[] { "sq", "lift", "footL", "footR", "armL", "armR" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "spin" },
new string[] { "spin", "lift", "sq" },
new string[] { "sq", "hap", "smile", "open", "armL", "armR" },
new string[] { "wide", "hap", "smile" },
new string[] { "ly", "pitch", "lx", "turn", "wide", "lean", "sq" },
new string[] { "mw" },
new string[] { "mw" },
new string[] { "lx", "turn" },
new string[] { "mw", "sq", "puff" },
new string[] { "mw", "sq", "puff" },
new string[] { "pitch", "ly", "lean", "sq" },
new string[] { "wide", "sq", "hap", "smile" },
new string[] { "spin", "htilt", "sqz", "close", "sq", "wide", "earL", "earR" },
new string[] { "spin", "htilt", "sqz" },
new string[] { "spin", "htilt" },
new string[] { "sq", "close", "earL", "earR" },
new string[] { "lx", "turn", "htilt", "mw" },
new string[] { "sq" },
new string[] { "footR", "sq" },
new string[] { "footR" },
new string[] { "lx", "turn", "htilt" },
new string[] { "hap", "smile" },
new string[] { "armR", "hRy", "hRx" },
new string[] { "wide", "open", "ly" },
new string[] { "armR", "ly", "lx", "htilt", "mw", "pitch" },
new string[] { "blush", "hap", "smile" },
new string[] { "sqz", "open", "blush" },
new string[] { "pitch", "open", "sq", "lean" },
new string[] { "pitch", "open", "sqz", "close", "sq", "lean" },
new string[] { "pitch", "open" },
new string[] { "pitch", "open", "close", "sq" },
new string[] { "wide" },
new string[] { "close", "wide" },
new string[] { "armL", "armR" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "armL", "armR", "close", "mw" },
new string[] { "x", "tilt", "armL", "armR", "htilt" },
new string[] { "x", "tilt", "armL", "armR", "htilt" },
new string[] { "hap", "smile", "open" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "armL", "armR", "hap", "smile", "open" },
new string[] { "smile", "close" },
new string[] { "pitch", "lift", "footL", "footR" },
new string[] { "pitch", "lift", "footL", "footR" },
new string[] { "wide", "hap", "smile" },
new string[] { "spin", "turn", "lean" },
new string[] { "wide" },
new string[] { "hLx" },
new string[] { "hLx", "ly", "lx", "close" },
new string[] { "armL", "armR", "blush", "sq", "close", "htilt" },
new string[] { "armR", "mw", "open", "hap", "smile", "winkR" },
new string[] { "armR", "mw", "open", "close" },
new string[] { "armL", "armR", "close", "wide", "open", "hap", "smile", "sq", "lift" },
new string[] { "armL", "armR", "close", "sq" },
new string[] { "sq" },
new string[] { "hap", "smile" },
new string[] { "armL", "armR", "lift" },
new string[] { "armL", "armR", "lift" },
new string[] { "hap", "smile" },
new string[] { "winkR" },
new string[] { "pitch", "lean", "close", "armL", "armR", "sq", "hap", "smile" },
new string[] { "pitch", "lean", "close", "armL", "armR", "sq" },
new string[] { "winkL" },
new string[] { "sq", "lift", "pitch", "htilt", "close", "armL", "armR", "footR", "hap" },
new string[] { "sq", "lift", "pitch", "htilt", "close", "smile", "armL", "armR", "footR" },
new string[] { "hap" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "armL", "armR", "close", "smile" },
new string[] { "sq" },
new string[] { "lift", "sq", "armL", "armR", "footL", "footR", "wide" },
new string[] { "sq", "lift", "armL", "armR", "footL", "footR", "hap", "smile", "open", "wide" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "next", "blend" },
new string[] { "next", "blend" },
new string[] { "push" }
};
Call(Named(boot_23 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc305 = _mc;
IC[] _ic22 = _ic;
V R_8 = default;
V H_9 = default;
V TL_10 = default;
V hand_11 = default;
V both_12 = default;
V SIDE_13 = default;
V BEAT_14 = default;
V o_15 = default;
V REST_16 = default;
V sp_17 = default;
V SB_18 = default;
V FID_19 = default;
V SHARED_20 = default;
V W_21 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(GV("window", ref _ic22[0]), "RiveRig", ref _ic22[1]);
if (((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "HOUSE", ref _ic22[2])))) || !(Truthy(GetC(R_8, "FIDK", ref _ic22[3]))))) {
Call(GV("setTimeout", ref _ic22[4]), V.Undef, boot_23.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(R_8, "idleV", ref _ic22[5]))) {
return default;
}
SetC(R_8, "idleV", ((V)(1D)), ref _ic22[6]);
H_9 = GetC(R_8, "HOUSE", ref _ic22[7]);
{ V _t24 = H_9;
if (_t24.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t24));
{ V _t25 = Get(_t24, "TL");
TL_10 = _t25; }
{ V _t26 = Get(_t24, "hand");
hand_11 = _t26; }
{ V _t27 = Get(_t24, "both");
both_12 = _t27; }
{ V _t28 = Get(_t24, "SIDE");
SIDE_13 = _t28; }
{ V _t29 = Get(_t24, "BEAT");
BEAT_14 = _t29; }
{ V _t30 = Get(_t24, "o");
o_15 = _t30; } }
REST_16 = GetC(R_8, "REST", ref _ic22[8]);
sp_17 = Fn((V _arrowThis41, int _argc31, V t_37, V v_38, V d_39, V hold_40, V[] _rest32) => {
MC[] _mc51 = _mc;
V b_42 = default;
b_42 = NewObj(0).V;
InvokeC(Object_keys(v_38), "forEach", ref _mc51[0], Fn((V _arrowThis50, int _argc43, V k_49, V _a46, V _a47, V _a48, V[] _rest44) => {
return SetK(b_42, k_49, (!GetK(REST_16, k_49).IsNullish ? GetK(REST_16, k_49) : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_37, "to", ref _mc51[1], ((V)((ToNum((d_39 is var _t54 && Truthy(_t54) ? _t54 : ((V)(700D)))) * 0.4))), v_38, ((V)("o"))), "wait", ref _mc51[2], (hold_40 is var _t53 && Truthy(_t53) ? _t53 : ((V)(300D)))), "to", ref _mc51[3], ((V)((ToNum((d_39 is var _t52 && Truthy(_t52) ? _t52 : ((V)(700D)))) * 0.6))), b_42, ((V)("io")));
return t_37;
return default;
}, 4, "", true);
SB_18 = NewObj(24).Put("scratch", Fn((V _self55, int _argc56, V t_62, V s_63, V _a60, V _a61, V[] _rest57) => {
MC[] _mc67 = _mc;
IC[] _ic66 = _ic;
V K_64 = default;
if (_self55.IsNullish) _self55 = GlobalV;
s_63 = (s_63 is var _t65 && Truthy(_t65) ? _t65 : ((V)(1D)));
K_64 = Call(SIDE_13, V.Undef, s_63);
Invoke(InvokeC(Invoke(InvokeC(t_62, "to", ref _mc67[4], ((V)(380D)), Call(o_15, V.Undef, Call(hand_11, V.Undef, s_63, ((V)((-6D))), ((V)((-26D)))), NewObj(6).PutK(GetC(K_64, "arm", ref _ic66[16]), ((V)(35D))).Put("htilt", ((V)((ToNum(s_63) * 10D)))).Put("lean", ((V)((ToNum(s_63) * 1.2)))).PutK(GetC(K_64, "wink", ref _ic66[17]), ((V)(1D))).Put("tongue", ((V)(0.3))).PutK(GetC(K_64, "foot", ref _ic66[18]), ((V)(1.2))).V), ((V)("io"))), "osc", ((V)(1300D)), ((V)(7D)), NewObj(2).PutK(GetC(K_64, "hy", ref _ic66[12]), ((V)((-30D)))).PutK(GetC(K_64, "ear", ref _ic66[13]), ((V)(8D))).V, NewObj(2).PutK(GetC(K_64, "hy", ref _ic66[14]), ((V)((-24D)))).PutK(GetC(K_64, "ear", ref _ic66[15]), ((V)((-2D)))).V, ((V)("l"))), "to", ref _mc67[5], ((V)(280D)), Call(o_15, V.Undef, Call(hand_11, V.Undef, s_63, ((V)(0D)), ((V)(0D))), NewObj(8).PutK(GetC(K_64, "arm", ref _ic66[9]), ((V)(0D))).PutK(GetC(K_64, "wink", ref _ic66[10]), ((V)(0D))).Put("tongue", ((V)(0D))).PutK(GetC(K_64, "foot", ref _ic66[11]), ((V)(0D))).Put("htilt", ((V)(0D))).Put("lean", ((V)(0D))).Put("hap", ((V)(0.6))).Put("smile", ((V)(1D))).V), ((V)("io"))), "osc", ((V)(500D)), ((V)(3D)), Lit(ref _sh[0], _ln[0], ((V)(4D))), Lit(ref _sh[1], _ln[1], ((V)((-4D)))), ((V)("s")));
return t_62;
return default;
}, 2, "scratch", false)).Put("groom", Fn((V _self68, int _argc69, V t_75, V _a72, V _a73, V _a74, V[] _rest70) => {
MC[] _mc76 = _mc;
if (_self68.IsNullish) _self68 = GlobalV;
InvokeC(Invoke(InvokeC(Invoke(InvokeC(t_75, "to", ref _mc76[6], ((V)(380D)), Call(o_15, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-14D)))), Lit(ref _sh[8], _ln[8], ((V)(32D)), ((V)(0.6)), ((V)((-0.08))))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(5D)), Lit(ref _sh[6], _ln[6], ((V)(0.7)), ((V)((-16D)))), Lit(ref _sh[7], _ln[7], ((V)(0.15)), ((V)((-13D)))), ((V)("l"))), "to", ref _mc76[7], ((V)(300D)), Call(o_15, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-24D)))), Lit(ref _sh[5], _ln[5], ((V)(0D)), ((V)(0.8)), ((V)(7D)))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[3], _ln[3], ((V)(2D)), ((V)((-26D)))), Lit(ref _sh[4], _ln[4], ((V)((-6D))), ((V)((-20D)))), ((V)("s"))), "to", ref _mc76[8], ((V)(260D)), Lit(ref _sh[2], _ln[2], ((V)(0.5)), ((V)(0.8))));
return t_75;
return default;
}, 1, "groom", false)).Put("stretch", Fn((V _self77, int _argc78, V t_84, V _a81, V _a82, V _a83, V[] _rest79) => {
MC[] _mc85 = _mc;
if (_self77.IsNullish) _self77 = GlobalV;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_84, "to", ref _mc85[9], ((V)(620D)), Lit(ref _sh[13], _ln[13], ((V)(160D)), ((V)(160D)), ((V)((-4D))), ((V)((-4D))), ((V)((-0.1))), ((V)(1.6)), ((V)(0.85)), ((V)(0.3)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc85[10], ((V)(350D))), "osc", ((V)(560D)), ((V)(2D)), Lit(ref _sh[11], _ln[11], ((V)(1.6))), Lit(ref _sh[12], _ln[12], ((V)((-1.6)))), ((V)("s"))), "to", ref _mc85[11], ((V)(420D)), Lit(ref _sh[10], _ln[10], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0D))), ((V)("io"))), "to", ref _mc85[12], ((V)(260D)), Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0.8))), ((V)("o"))), "e", ref _mc85[13], ((V)("blink2")));
return t_84;
return default;
}, 1, "stretch", false)).Put("hops", Fn((V _self86, int _argc87, V t_93, V n_94, V _a91, V _a92, V[] _rest88) => {
MC[] _mc96 = _mc;
if (_self86.IsNullish) _self86 = GlobalV;
n_94 = (n_94 is var _t95 && Truthy(_t95) ? _t95 : ((V)(3D)));
InvokeC(t_93, "to", ref _mc96[14], ((V)(160D)), Lit(ref _sh[14], _ln[14], ((V)(0.9)), ((V)(1D)), ((V)(0.35))));
{
double i_97 = 0;
i_97 = 0D;
while (true) {
if (!(Lt(((V)(i_97)), n_94))) break;
InvokeC(InvokeC(InvokeC(t_93, "to", ref _mc96[15], ((V)(110D)), Lit(ref _sh[17], _ln[17], ((V)(0.1)), ((V)(0D))), ((V)("i"))), "to", ref _mc96[16], ((V)(190D)), Lit(ref _sh[16], _ln[16], ((V)((-0.07))), ((V)(5D)), ((V)(1.5)), ((V)(1.5)), ((V)(30D)), ((V)(30D))), ((V)("o"))), "to", ref _mc96[17], ((V)(170D)), Lit(ref _sh[15], _ln[15], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_97++;
}
}
InvokeC(t_93, "to", ref _mc96[18], ((V)(140D)), Lit(ref _sh[18], _ln[18], ((V)(0.06))), ((V)("o")));
return t_93;
return default;
}, 2, "hops", false)).Put("twirl", Fn((V _self99, int _argc100, V t_106, V d_107, V _a104, V _a105, V[] _rest101) => {
MC[] _mc109 = _mc;
if (_self99.IsNullish) _self99 = GlobalV;
d_107 = (d_107 is var _t108 && Truthy(_t108) ? _t108 : ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_106, "to", ref _mc109[19], ((V)(160D)), Lit(ref _sh[23], _ln[23], ((V)(0.07)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(40D)), ((V)(40D))), ((V)("io"))), "to", ref _mc109[20], ((V)(760D)), Lit(ref _sh[22], _ln[22], ((V)((ToNum(d_107) * 360D))), ((V)(3D)), ((V)((-0.05)))), ((V)("io"))), "to", ref _mc109[21], ((V)(1D)), Lit(ref _sh[21], _ln[21], ((V)(0D))), ((V)("l"))), "to", ref _mc109[22], ((V)(170D)), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)(0.07)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc109[23], ((V)(200D)), Lit(ref _sh[19], _ln[19], ((V)(0D))), ((V)("o"))), "e", ref _mc109[24], ((V)("blink")));
return t_106;
return default;
}, 2, "twirl", false)).Put("sniff", Fn((V _self110, int _argc111, V t_117, V _a114, V _a115, V _a116, V[] _rest112) => {
MC[] _mc118 = _mc;
if (_self110.IsNullish) _self110 = GlobalV;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(Invoke(InvokeC(t_117, "to", ref _mc118[25], ((V)(420D)), Lit(ref _sh[31], _ln[31], ((V)((-0.28))), ((V)(0.9)), ((V)(0.8)), ((V)(0.03))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(7D)), Lit(ref _sh[29], _ln[29], ((V)(0.55)), ((V)(0.05)), ((V)(0.2))), Lit(ref _sh[30], _ln[30], ((V)(1D)), ((V)(0.03)), ((V)(0D))), ((V)("l"))), "to", ref _mc118[26], ((V)(300D)), Lit(ref _sh[28], _ln[28], ((V)(0.7)), ((V)(0.2))), ((V)("io"))), "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[26], _ln[26], ((V)(0.55))), Lit(ref _sh[27], _ln[27], ((V)(1D))), ((V)("l"))), "to", ref _mc118[27], ((V)(220D)), Lit(ref _sh[25], _ln[25], ((V)((-0.2))), ((V)(0.08)), ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc118[28], ((V)(200D))), "to", ref _mc118[29], ((V)(240D)), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0.6)), ((V)(0.8))));
return t_117;
return default;
}, 1, "sniff", false)).Put("shake", Fn((V _self119, int _argc120, V t_126, V _a123, V _a124, V _a125, V[] _rest121) => {
MC[] _mc127 = _mc;
if (_self119.IsNullish) _self119 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_126, "to", ref _mc127[30], ((V)(360D)), Lit(ref _sh[36], _ln[36], ((V)(0.1)), ((V)(0.6)), ((V)(6D)), ((V)(6D))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(8D)), Lit(ref _sh[34], _ln[34], ((V)(24D)), ((V)((-8D))), ((V)(1D))), Lit(ref _sh[35], _ln[35], ((V)((-24D))), ((V)(8D))), ((V)("io"))), "to", ref _mc127[31], ((V)(240D)), Lit(ref _sh[33], _ln[33], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.05))), ((V)(0.6)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc127[32], ((V)(300D)), Lit(ref _sh[32], _ln[32], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))));
return t_126;
return default;
}, 1, "shake", false)).Put("tap", Fn((V _self128, int _argc129, V t_135, V _a132, V _a133, V _a134, V[] _rest130) => {
MC[] _mc136 = _mc;
if (_self128.IsNullish) _self128 = GlobalV;
InvokeC(t_135, "to", ref _mc136[33], ((V)(320D)), Lit(ref _sh[37], _ln[37], ((V)(0.9)), ((V)(0.25)), ((V)(5D)), ((V)(0.6))), ((V)("io")));
{
double i_137 = 0;
i_137 = 0D;
while (true) {
if (!((i_137 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_135, "to", ref _mc136[34], ((V)(130D)), Lit(ref _sh[40], _ln[40], ((V)(2.4))), ((V)("o"))), "to", ref _mc136[35], ((V)(150D)), Lit(ref _sh[39], _ln[39], ((V)(0D)), ((V)(0.02))), ((V)("i"))), "to", ref _mc136[36], ((V)(60D)), Lit(ref _sh[38], _ln[38], ((V)(0D))));
i_137++;
}
}
InvokeC(InvokeC(t_135, "to", ref _mc136[37], ((V)(300D)), Lit(ref _sh[41], _ln[41], ((V)((-0.6))), ((V)((-0.15))), ((V)((-3D)))), ((V)("io"))), "wait", ref _mc136[38], ((V)(300D)));
return t_135;
return default;
}, 1, "tap", false)).Put("ponder", Fn((V _self139, int _argc140, V t_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc147 = _mc;
if (_self139.IsNullish) _self139 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_146, "to", ref _mc147[39], ((V)(420D)), Call(o_15, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-12D)))), Lit(ref _sh[45], _ln[45], ((V)(30D)), ((V)((-1D))), ((V)(0.5)), ((V)(7D)), ((V)(0.5)), ((V)(0.12)))), ((V)("io"))), "wait", ref _mc147[40], ((V)(1100D))), "to", ref _mc147[41], ((V)(200D)), Lit(ref _sh[44], _ln[44], ((V)(0.7)), ((V)(0.3)), ((V)((-0.4)))), ((V)("o"))), "to", ref _mc147[42], ((V)(220D)), Lit(ref _sh[43], _ln[43], ((V)(90D)), ((V)((-6D))), ((V)(0D))), ((V)("o"))), "wait", ref _mc147[43], ((V)(400D))), "to", ref _mc147[44], ((V)(260D)), Lit(ref _sh[42], _ln[42], ((V)(1D)), ((V)(1D))));
return t_146;
return default;
}, 1, "ponder", false)).Put("sneeze", Fn((V _self148, int _argc149, V t_155, V _a152, V _a153, V _a154, V[] _rest150) => {
MC[] _mc156 = _mc;
if (_self148.IsNullish) _self148 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_155, "to", ref _mc156[45], ((V)(500D)), Lit(ref _sh[51], _ln[51], ((V)(0.35)), ((V)(0.45)), ((V)(0.7)), ((V)((-0.06)))), ((V)("io"))), "to", ref _mc156[46], ((V)(160D)), Lit(ref _sh[50], _ln[50], ((V)(0.45)), ((V)(0.6)))), "to", ref _mc156[47], ((V)(90D)), Lit(ref _sh[49], _ln[49], ((V)((-0.4))), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)(0.2)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc156[48], ((V)("sneeze")), ((V)("nose"))), "to", ref _mc156[49], ((V)(260D)), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0.1)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc156[50], ((V)(240D)), Lit(ref _sh[47], _ln[47], ((V)(0D)), ((V)(0D)), ((V)(0.7)))), "wait", ref _mc156[51], ((V)(300D))), "to", ref _mc156[52], ((V)(300D)), Lit(ref _sh[46], _ln[46], ((V)(0D)), ((V)(0.6)), ((V)(0.8))));
return t_155;
return default;
}, 1, "sneeze", false)).Put("rub", Fn((V _self157, int _argc158, V t_164, V _a161, V _a162, V _a163, V[] _rest159) => {
MC[] _mc165 = _mc;
if (_self157.IsNullish) _self157 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_164, "to", ref _mc165[53], ((V)(380D)), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)(6D)), ((V)((-18D)))), Lit(ref _sh[57], _ln[57], ((V)(24D)), ((V)(24D)), ((V)(1D)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(4D)), Lit(ref _sh[55], _ln[55], ((V)((-21D))), ((V)((-16D)))), Lit(ref _sh[56], _ln[56], ((V)((-16D))), ((V)((-21D)))), ((V)("s"))), "to", ref _mc165[54], ((V)(300D)), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)(0D)), ((V)(0D))), Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc165[55], ((V)(160D)), Lit(ref _sh[53], _ln[53], ((V)(0D)), ((V)(0.5))), ((V)("o"))), "e", ref _mc165[56], ((V)("blink2"))), "to", ref _mc165[57], ((V)(260D)), Lit(ref _sh[52], _ln[52], ((V)(0D))));
return t_164;
return default;
}, 1, "rub", false)).Put("shimmy", Fn((V _self166, int _argc167, V t_173, V _a170, V _a171, V _a172, V[] _rest168) => {
MC[] _mc174 = _mc;
if (_self166.IsNullish) _self166 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(t_173, "to", ref _mc174[58], ((V)(200D)), Lit(ref _sh[60], _ln[60], ((V)(1D)), ((V)(1D)), ((V)(0.3)))), "fx", ref _mc174[59], ((V)("note")), ((V)("head"))), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[58], _ln[58], ((V)(1.4)), ((V)(4D)), ((V)(60D)), ((V)(10D)), ((V)(4D))), Lit(ref _sh[59], _ln[59], ((V)((-1.4))), ((V)((-4D))), ((V)(10D)), ((V)(60D)), ((V)((-4D)))), ((V)("s"))), "fx", ref _mc174[60], ((V)("note")), ((V)("head")));
return t_173;
return default;
}, 1, "shimmy", false)).Put("clap", Fn((V _self175, int _argc176, V t_182, V _a179, V _a180, V _a181, V[] _rest177) => {
MC[] _mc183 = _mc;
if (_self175.IsNullish) _self175 = GlobalV;
InvokeC(Invoke(InvokeC(t_182, "to", ref _mc183[61], ((V)(300D)), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)(4D)), ((V)((-8D)))), Lit(ref _sh[63], _ln[63], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(1D)), ((V)(0.35)))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(5D)), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)(13D)), ((V)((-9D)))), Lit(ref _sh[61], _ln[61], ((V)(0.02)))), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)(4D)), ((V)((-8D)))), Lit(ref _sh[62], _ln[62], ((V)(0D)))), ((V)("o"))), "fx", ref _mc183[62], ((V)("spark")), ((V)("pawR")), ((V)(3D)));
return t_182;
return default;
}, 1, "clap", false)).Put("rock", Fn((V _self184, int _argc185, V t_191, V _a188, V _a189, V _a190, V[] _rest186) => {
MC[] _mc192 = _mc;
if (_self184.IsNullish) _self184 = GlobalV;
InvokeC(Invoke(t_191, "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[65], _ln[65], ((V)(0.12)), ((V)(0.8)), ((V)(0.6)), ((V)(0.6))), Lit(ref _sh[66], _ln[66], ((V)((-0.08))), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("s"))), "to", ref _mc192[63], ((V)(220D)), Lit(ref _sh[64], _ln[64], ((V)(0.8)), ((V)(0.4))));
return t_191;
return default;
}, 1, "rock", false)).Put("behind", Fn((V _self193, int _argc194, V t_200, V s_201, V _a198, V _a199, V[] _rest195) => {
MC[] _mc204 = _mc;
IC[] _ic203 = _ic;
if (_self193.IsNullish) _self193 = GlobalV;
s_201 = (s_201 is var _t202 && Truthy(_t202) ? _t202 : ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_200, "to", ref _mc204[64], ((V)(500D)), NewObj(4).Put("spin", ((V)((ToNum(s_201) * 120D)))).Put("turn", ((V)((ToNum(s_201) * 0.3)))).Put("lean", ((V)(((-ToNum(s_201)) * 0.8)))).PutK(GetC(Call(SIDE_13, V.Undef, s_201), "foot", ref _ic203[20]), ((V)(1.6))).V, ((V)("io"))), "to", ref _mc204[65], ((V)(200D)), NewObj(1).PutK(GetC(Call(SIDE_13, V.Undef, s_201), "foot", ref _ic203[19]), ((V)(0D))).V), "wait", ref _mc204[66], ((V)(700D))), "to", ref _mc204[67], ((V)(160D)), Lit(ref _sh[69], _ln[69], ((V)(0.6)))), "to", ref _mc204[68], ((V)(520D)), Lit(ref _sh[68], _ln[68], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc204[69], ((V)(220D)), Lit(ref _sh[67], _ln[67], ((V)(0D)), ((V)(0.5)), ((V)(0.8))));
return t_200;
return default;
}, 2, "behind", false)).Put("shy", Fn((V _self205, int _argc206, V t_212, V _a209, V _a210, V _a211, V[] _rest207) => {
MC[] _mc213 = _mc;
if (_self205.IsNullish) _self205 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_212, "to", ref _mc213[70], ((V)(420D)), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[72], _ln[72], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(0.05)), ((V)(0.5)), ((V)(6D)))), ((V)("io"))), "wait", ref _mc213[71], ((V)(800D))), "to", ref _mc213[72], ((V)(260D)), Lit(ref _sh[71], _ln[71], ((V)(4D)), ((V)(0.4)), ((V)((-0.6))), ((V)(0D)))), "wait", ref _mc213[73], ((V)(600D))), "to", ref _mc213[74], ((V)(220D)), Lit(ref _sh[70], _ln[70], ((V)(10D)))), "wait", ref _mc213[75], ((V)(300D)));
return t_212;
return default;
}, 1, "shy", false)).Put("kiss", Fn((V _self214, int _argc215, V t_221, V _a218, V _a219, V _a220, V[] _rest216) => {
MC[] _mc222 = _mc;
if (_self214.IsNullish) _self214 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_221, "to", ref _mc222[76], ((V)(360D)), Call(o_15, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(11D)), ((V)((-13D)))), Lit(ref _sh[74], _ln[74], ((V)(30D)), ((V)(0.35)), ((V)(0.12)), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc222[77], ((V)(300D))), "to", ref _mc222[78], ((V)(260D)), Call(o_15, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-6D)))), Lit(ref _sh[73], _ln[73], ((V)(80D)), ((V)(1D)), ((V)(0.3)), ((V)(1D)), ((V)(1D)), ((V)(1D)))), ((V)("o"))), "fx", ref _mc222[79], ((V)("heart")), ((V)("mouth")), ((V)(2D))), "wait", ref _mc222[80], ((V)(600D)));
return t_221;
return default;
}, 1, "kiss", false)).Put("peekaboo", Fn((V _self223, int _argc224, V t_230, V _a227, V _a228, V _a229, V[] _rest225) => {
MC[] _mc231 = _mc;
if (_self223.IsNullish) _self223 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_230, "to", ref _mc231[81], ((V)(380D)), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)(6D)), ((V)((-20D)))), Lit(ref _sh[76], _ln[76], ((V)(34D)), ((V)(34D)), ((V)(1D)), ((V)(0.04)))), ((V)("io"))), "wait", ref _mc231[82], ((V)(900D))), "to", ref _mc231[83], ((V)(180D)), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)((-6D))), ((V)((-12D)))), Lit(ref _sh[75], _ln[75], ((V)(70D)), ((V)(70D)), ((V)(0D)), ((V)(1D)), ((V)(0.5)), ((V)(1D)), ((V)(1D)), ((V)((-0.06))), ((V)(2D)))), ((V)("o"))), "wait", ref _mc231[84], ((V)(500D)));
return t_230;
return default;
}, 1, "peekaboo", false)).Put("stomp", Fn((V _self232, int _argc233, V t_239, V _a236, V _a237, V _a238, V[] _rest234) => {
MC[] _mc251 = _mc;
if (_self232.IsNullish) _self232 = GlobalV;
InvokeC(Arr(((V)(1D)), ((V)((-1D))), ((V)(1D))), "forEach", ref _mc251[89], Fn((V _arrowThis247, int _argc240, V s_246, V _a243, V _a244, V _a245, V[] _rest241) => {
MC[] _mc250 = _mc;
IC[] _ic249 = _ic;
V K_248 = default;
K_248 = Call(SIDE_13, V.Undef, s_246);
InvokeC(InvokeC(InvokeC(InvokeC(t_239, "to", ref _mc250[85], ((V)(240D)), NewObj(3).PutK(GetC(K_248, "foot", ref _ic249[22]), ((V)(3.6))).Put("tilt", ((V)((ToNum(s_246) * 4D)))).Put("lift", ((V)(1.4))).V, ((V)("o"))), "to", ref _mc250[86], ((V)(130D)), NewObj(4).PutK(GetC(K_248, "foot", ref _ic249[21]), ((V)(0D))).Put("tilt", ((V)(0D))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.1))).V, ((V)("i"))), "fx", ref _mc250[87], ((V)("dust")), ((V)((LtN(s_246, 0D) ? "footL" : "footR"))), ((V)(3D))), "to", ref _mc250[88], ((V)(160D)), Lit(ref _sh[77], _ln[77], ((V)(0D))), ((V)("o")));
return default;
}, 1, "", true));
InvokeC(t_239, "to", ref _mc251[90], ((V)(220D)), Lit(ref _sh[78], _ln[78], ((V)(0.8)), ((V)(1D))));
return t_239;
return default;
}, 1, "stomp", false)).Put("flap", Fn((V _self252, int _argc253, V t_259, V _a256, V _a257, V _a258, V[] _rest254) => {
MC[] _mc260 = _mc;
if (_self252.IsNullish) _self252 = GlobalV;
Invoke(InvokeC(t_259, "to", ref _mc260[91], ((V)(160D)), Lit(ref _sh[81], _ln[81], ((V)(0.8)), ((V)(1D)))), "osc", ((V)(1100D)), ((V)(6D)), Lit(ref _sh[79], _ln[79], ((V)(48D)), ((V)(48D)), ((V)(1.2))), Lit(ref _sh[80], _ln[80], ((V)(6D)), ((V)(6D)), ((V)(0D))), ((V)("o")));
return t_259;
return default;
}, 1, "flap", false)).Put("bow", Fn((V _self261, int _argc262, V t_268, V _a265, V _a266, V _a267, V[] _rest263) => {
MC[] _mc269 = _mc;
if (_self261.IsNullish) _self261 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_268, "to", ref _mc269[92], ((V)(500D)), Lit(ref _sh[84], _ln[84], ((V)((-0.4))), ((V)(0.6)), ((V)(0.8)), ((V)(20D)), ((V)(20D)), ((V)(0.04))), ((V)("io"))), "wait", ref _mc269[93], ((V)(500D))), "to", ref _mc269[94], ((V)(400D)), Lit(ref _sh[83], _ln[83], ((V)(0.05)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(1D))), ((V)("io"))), "to", ref _mc269[95], ((V)(200D)), Lit(ref _sh[82], _ln[82], ((V)(1D)))), "wait", ref _mc269[96], ((V)(300D)));
return t_268;
return default;
}, 1, "bow", false)).Put("curtsy", Fn((V _self270, int _argc271, V t_277, V _a274, V _a275, V _a276, V[] _rest272) => {
MC[] _mc278 = _mc;
if (_self270.IsNullish) _self270 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_277, "to", ref _mc278[97], ((V)(500D)), Lit(ref _sh[87], _ln[87], ((V)(0.1)), ((V)((-1.2))), ((V)((-0.15))), ((V)(6D)), ((V)(0.6)), ((V)(1D)), ((V)(26D)), ((V)(26D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc278[98], ((V)(500D))), "to", ref _mc278[99], ((V)(400D)), Lit(ref _sh[86], _ln[86], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.8))), ((V)("io"))), "to", ref _mc278[100], ((V)(200D)), Lit(ref _sh[85], _ln[85], ((V)(1D)))), "wait", ref _mc278[101], ((V)(300D)));
return t_277;
return default;
}, 1, "curtsy", false)).Put("belly", Fn((V _self279, int _argc280, V t_286, V _a283, V _a284, V _a285, V[] _rest281) => {
MC[] _mc287 = _mc;
if (_self279.IsNullish) _self279 = GlobalV;
InvokeC(Invoke(InvokeC(t_286, "to", ref _mc287[102], ((V)(400D)), Call(o_15, V.Undef, Call(both_12, V.Undef, ((V)(6D)), ((V)(6D))), Lit(ref _sh[91], _ln[91], ((V)(10D)), ((V)(10D)), ((V)(0.5)), ((V)(1D)))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[89], _ln[89], ((V)(9D)), ((V)(5D)), ((V)(0.02))), Lit(ref _sh[90], _ln[90], ((V)(5D)), ((V)(9D)), ((V)(0D))), ((V)("s"))), "to", ref _mc287[103], ((V)(200D)), Lit(ref _sh[88], _ln[88], ((V)(0.7))));
return t_286;
return default;
}, 1, "belly", false)).Put("jump", Fn((V _self288, int _argc289, V t_295, V _a292, V _a293, V _a294, V[] _rest290) => {
MC[] _mc296 = _mc;
if (_self288.IsNullish) _self288 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_295, "to", ref _mc296[104], ((V)(260D)), Lit(ref _sh[95], _ln[95], ((V)(0.14)), ((V)((-1D))), ((V)((-10D))), ((V)((-10D)))), ((V)("io"))), "to", ref _mc296[105], ((V)(260D)), Lit(ref _sh[94], _ln[94], ((V)((-0.12))), ((V)(10D)), ((V)(150D)), ((V)(150D)), ((V)(2D)), ((V)(2D)), ((V)(1D)), ((V)(1D)), ((V)(0.5)), ((V)(0.6))), ((V)("o"))), "to", ref _mc296[106], ((V)(240D)), Lit(ref _sh[93], _ln[93], ((V)(0D)), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "fx", ref _mc296[107], ((V)("spark")), ((V)("head")), ((V)(4D))), "to", ref _mc296[108], ((V)(220D)), Lit(ref _sh[92], _ln[92], ((V)(0D))), ((V)("o")));
return t_295;
return default;
}, 1, "jump", false)).V;
InvokeC(Arr(((V)("look")), ((V)("wiggle")), ((V)("hum")), ((V)("ears")), ((V)("wag")), ((V)("giggle")), ((V)("bounce")), ((V)("wave")), ((V)("nod"))), "forEach", ref _mc305[109], Fn((V _arrowThis304, int _argc297, V n_303, V _a300, V _a301, V _a302, V[] _rest298) => {
if (!(Truthy(GetK(SB_18, n_303)))) {
SetK(SB_18, n_303, GetK(BEAT_14, n_303));
}
return default;
}, 1, "", true));
FID_19 = GetC(R_8, "FIDK", ref _ic22[23]);
SHARED_20 = Arr(((V)("idle_look")), ((V)("idle_yawn")), ((V)("idle_waveR")));
InvokeC(Arr(((V)("wiggle")), ((V)("hum")), ((V)("nod")), ((V)("ears")), ((V)("giggle")), ((V)("bounce"))), "forEach", ref _mc305[112], Fn((V _arrowThis314, int _argc306, V n_312, V i_313, V _a310, V _a311, V[] _rest307) => {
MC[] _mc316 = _mc;
IC[] _ic317 = _ic;
V t_315 = default;
t_315 = Call(TL_10, V.Undef, REST_16);
InvokeK(SB_18, n_312, t_315);
InvokeC(t_315, "back", ref _mc316[110], ((V)(320D)));
SetK(GetC(R_8, "STATES", ref _ic317[24]), ((V)(JsStrBuf.Begin().S("hf").V(Add(i_313, ((V)(1D)))).End())), InvokeC(t_315, "out", ref _mc316[111], Lit(ref _sh[96], _ln[96], ((V)("idle")), ((V)(220D)))));
return default;
}, 2, "", true));
W_21 = SetC(GV("window", ref _ic22[31]), "HouseIdle", NewObj(4).Put("SB", SB_18).Put("sp", sp_17).Put("PROF", NewObj(0).V).Put("build", Fn((V _self318, int _argc319, V key_325, V list_326, V X_327, V _a324, V[] _rest320) => {
MC[] _mc348 = _mc;
IC[] _ic349 = _ic;
V S_328 = default;
V names_329 = default;
if (_self318.IsNullish) _self318 = GlobalV;
X_327 = (X_327 is var _t330 && Truthy(_t330) ? _t330 : NewObj(0).V);
S_328 = NewObj(0).V;
names_329 = Arr();
InvokeC(list_326, "forEach", ref _mc348[117], Fn((V _arrowThis339, int _argc331, V b_337, V i_338, V _a335, V _a336, V[] _rest332) => {
MC[] _mc342 = _mc;
IC[] _ic346 = _ic;
V t_340 = default;
V nm_341 = default;
t_340 = Call(TL_10, V.Undef, REST_16);
InvokeC(t_340, "e", ref _mc342[113], ((V)("blink")));
if (string.Equals(Typeof(b_337), "function")) {
Call(b_337, V.Undef, t_340);
} else {
V n_343 = default;
V a_344 = default;
{ Tup _t345 = (b_337.IsArr ? Tup.Of(b_337) : new Tup(b_337)).Listed();
n_343 = _t345.Get(0);
a_344 = _t345.Get(1);
}
Call((GetK(SB_18, n_343) is var _t347 && Truthy(_t347) ? _t347 : GetC(SB_18, "look", ref _ic346[25])), V.Undef, t_340, a_344);
}
InvokeC(t_340, "back", ref _mc342[114], ((V)(320D)));
nm_341 = ((V)(JsStrBuf.Begin().S("hf").V(Add(i_338, ((V)(1D)))).End()));
SetK(S_328, ((V)(JsStrBuf.Begin().V(nm_341).S("@").V(key_325).End())), InvokeC(t_340, "out", ref _mc342[115], Lit(ref _sh[97], _ln[97], ((V)("idle")), ((V)(220D)))));
PushC(names_329, ref _mc342[116], nm_341);
return default;
}, 2, "", true));
InvokeC(R_8, "add", ref _mc348[118], S_328);
SetC(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic349[26]) is var _t350 && Truthy(_t350) ? _t350 : NewObj(0).V), S_328), ref _ic349[27]);
SetK(FID_19, key_325, InvokeC(names_329, "concat", ref _mc348[121], (Truthy(GetC(X_327, "skip", ref _ic349[29])) ? InvokeC(SHARED_20, "filter", ref _mc348[120], Fn((V _arrowThis358, int _argc351, V n_357, V _a354, V _a355, V _a356, V[] _rest352) => {
MC[] _mc360 = _mc;
IC[] _ic359 = _ic;
return (!(Truthy(InvokeC(GetC(X_327, "skip", ref _ic359[28]), "includes", ref _mc360[119], n_357))) ? V.True : V.False);
}, 1, "", true)) : SHARED_20)));
SetK(GetC(W_21, "PROF", ref _ic349[30]), key_325, GetLen(list_326));
return default;
}, 3, "build", false)).V, ref _ic22[32]);
InvokeC((GetC(GV("window", ref _ic22[33]), "HouseIdleC", ref _ic22[34]) is var _t369 && Truthy(_t369) ? _t369 : Arr()), "forEach", ref _mc305[122], Fn((V _arrowThis368, int _argc361, V f_367, V _a364, V _a365, V _a366, V[] _rest362) => {
return Call(f_367, V.Undef, W_21);
}, 1, "", true));
SetC(GV("window", ref _ic22[35]), "HouseIdleC", Lit(ref _sh[98], _ln[98], Fn((V _arrowThis377, int _argc370, V f_376, V _a373, V _a374, V _a375, V[] _rest371) => {
return Call(f_376, V.Undef, W_21);
}, 1, "push", true)), ref _ic22[36]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
