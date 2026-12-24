// virtual-clock.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_virtual_clock_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(42);
_mc = NewMC(14);
_sh = new Shape[5];
_ln = new string[][] {
new string[] { "id", "at", "fn", "args", "every" },
new string[] { "now" },
new string[] { "value", "configurable" },
new string[] { "id", "cb" },
new string[] { "timers", "raf" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic56 = _ic;
V now_9 = default;
V T0_10 = default;
V seq_11 = default;
V timers_12 = default;
V raf_13 = default;
V rafSeq_14 = default;
V s_15 = default;
V perf_16 = default;
V add_17 = default;
V frame_18 = default;
add_17 = Fn((V _self19, int _argc20, V fn_26, V ms_27, V args_28, V every_29, V[] _rest21) => {
MC[] _mc33 = _mc;
V id_30 = default;
id_30 = ((V)(PreInc(ref seq_11, 1D)));
PushC(timers_12, ref _mc33[0], Lit(ref _sh[0], _ln[0], id_30, Add(now_9, ((V)(Max(0D, ToNum((((V)(ToNum(ms_27))) is var _t31 && Truthy(_t31) ? _t31 : ((V)(0D)))))))), fn_26, args_28, ((V)((Truthy(every_29) ? Max(1D, ToNum((((V)(ToNum(ms_27))) is var _t32 && Truthy(_t32) ? _t32 : ((V)(0D))))) : 0D)))));
return id_30;
return default;
}, 4, "add", false);
frame_18 = Fn((V _self34, int _argc35, V ms_41, V _a38, V _a39, V _a40, V[] _rest36) => {
MC[] _mc50 = _mc;
IC[] _ic49 = _ic;
V end_42 = default;
V next_43 = default;
V i_44 = default;
V q_45 = default;
V j_46 = default;
end_42 = Add(now_9, (ms_41.IsNullish ? ((V)(16D)) : ms_41));
{
while (true) {
next_43 = V.Null;
{
i_44 = ((V)(0D));
while (true) {
if (!(Lt(i_44, GetLen(timers_12)))) break;
if ((Le(GetC(GetK(timers_12, i_44), "at", ref _ic49[0]), end_42) && ((!(Truthy(next_43)) || Lt(GetC(GetK(timers_12, i_44), "at", ref _ic49[1]), GetC(next_43, "at", ref _ic49[2]))) || (SEq(GetC(GetK(timers_12, i_44), "at", ref _ic49[3]), GetC(next_43, "at", ref _ic49[4])) && Lt(GetC(GetK(timers_12, i_44), "id", ref _ic49[5]), GetC(next_43, "id", ref _ic49[6])))))) {
next_43 = GetK(timers_12, i_44);
}
PostInc(ref i_44, 1D);
}
}
if (!(Truthy(next_43))) {
break;
}
now_9 = ((V)(Max(ToNum(now_9), ToNum(GetC(next_43, "at", ref _ic49[7])))));
if (Truthy(GetC(next_43, "every", ref _ic49[8]))) {
OpSetC(next_43, "at", 0, GetC(next_43, "every", ref _ic49[9]), ref _ic49[10]);
} else {
InvokeC(timers_12, "splice", ref _mc50[2], InvokeC(timers_12, "indexOf", ref _mc50[1], next_43), ((V)(1D)));
}
try {
InvokeC(GetC(next_43, "fn", ref _ic49[12]), "apply", ref _mc50[3], G_8, GetC(next_43, "args", ref _ic49[11]));
} catch (System.Exception _ex51) {
V e_52 = default;
e_52 = Caught(_ex51);
if (Truthy(GetC(G_8, "console", ref _ic49[13]))) {
InvokeC(GetC(G_8, "console", ref _ic49[14]), "error", ref _mc50[4], e_52);
}
}
}
}
now_9 = end_42;
q_45 = raf_13;
raf_13 = Arr();
{
j_46 = ((V)(0D));
while (true) {
if (!(Lt(j_46, GetLen(q_45)))) break;
try {
InvokeC(GetK(q_45, j_46), "cb", ref _mc50[5], now_9);
} catch (System.Exception _ex54) {
V e_55 = default;
e_55 = Caught(_ex54);
if (Truthy(GetC(G_8, "console", ref _ic49[15]))) {
InvokeC(GetC(G_8, "console", ref _ic49[16]), "error", ref _mc50[6], e_55);
}
}
PostInc(ref j_46, 1D);
}
}
return default;
}, 1, "frame", false);
now_9 = ((V)(0D));
T0_10 = Invoke(GV("Date", ref _ic56[17]), "UTC", ((V)(2026D)), ((V)(10D)), ((V)(13D)), ((V)(12D)), ((V)(0D)), ((V)(0D)));
seq_11 = ((V)(0D));
timers_12 = Arr();
raf_13 = Arr();
rafSeq_14 = ((V)(0D));
s_15 = ((V)(49723809D));
SetC(GV("Math", ref _ic56[18]), "random", Fn((V _self57, int _argc58, V _a60, V _a61, V _a62, V _a63, V[] _rest59) => {
s_15 = ((V)(((double)(ToInt32(ToNum(s_15)) ^ ToInt32(((double)(ToInt32(ToNum(s_15)) << (int)(ToUint32(13D) & 31))))))));
s_15 = ((V)(((double)(ToUint32(ToNum(s_15)) >> (int)(ToUint32(0D) & 31)))));
s_15 = ((V)(((double)(ToInt32(ToNum(s_15)) ^ ToInt32(((double)(ToUint32(ToNum(s_15)) >> (int)(ToUint32(17D) & 31))))))));
s_15 = ((V)(((double)(ToInt32(ToNum(s_15)) ^ ToInt32(((double)(ToInt32(ToNum(s_15)) << (int)(ToUint32(5D) & 31))))))));
s_15 = ((V)(((double)(ToUint32(ToNum(s_15)) >> (int)(ToUint32(0D) & 31)))));
return ((V)((ToNum(s_15) / 4294967296D)));
return default;
}, 0, "", false), ref _ic56[19]);
SetC(G_8, "__realSetTimeout", (GetC(G_8, "__realSetTimeout", ref _ic56[20]) is var _t64 && Truthy(_t64) ? _t64 : GetC(G_8, "setTimeout", ref _ic56[21])), ref _ic56[22]);
perf_16 = (GetC(G_8, "performance", ref _ic56[23]) is var _t65 && Truthy(_t65) ? _t65 : SetC(G_8, "performance", NewObj(0).V, ref _ic56[24]));
try {
SetC(perf_16, "now", Fn((V _self66, int _argc67, V _a69, V _a70, V _a71, V _a72, V[] _rest68) => {
return now_9;
return default;
}, 0, "", false), ref _ic56[25]);
} catch (System.Exception _ex73) {
V e_74 = default;
e_74 = Caught(_ex73);
Object_defineProperty(G_8, ((V)("performance")), Lit(ref _sh[2], _ln[2], Lit(ref _sh[1], _ln[1], Fn((V _self75, int _argc76, V _a78, V _a79, V _a80, V _a81, V[] _rest77) => {
return now_9;
return default;
}, 0, "now", false)), (true ? V.True : V.False)));
}
SetC(GV("Date", ref _ic56[26]), "now", Fn((V _self82, int _argc83, V _a85, V _a86, V _a87, V _a88, V[] _rest84) => {
return Add(T0_10, now_9);
return default;
}, 0, "", false), ref _ic56[27]);
SetC(G_8, "setTimeout", Fn((V _self89, int _argc90, V fn_96, V ms_97, V _a94, V _a95, V[] _rest91) => {
MC[] _mc100 = _mc;
IC[] _ic99 = _ic;
V _arguments98 = Arguments(_argc90, fn_96, ms_97, _a94, _a95, _rest91);
return Call(add_17, V.Undef, fn_96, ms_97, InvokeC(GetC(Arr(), "slice", ref _ic99[28]), "call", ref _mc100[7], _arguments98, ((V)(2D))), (false ? V.True : V.False));
return default;
}, 2, "", false), ref _ic56[29]);
SetC(G_8, "setInterval", Fn((V _self101, int _argc102, V fn_108, V ms_109, V _a106, V _a107, V[] _rest103) => {
MC[] _mc112 = _mc;
IC[] _ic111 = _ic;
V _arguments110 = Arguments(_argc102, fn_108, ms_109, _a106, _a107, _rest103);
return Call(add_17, V.Undef, fn_108, ms_109, InvokeC(GetC(Arr(), "slice", ref _ic111[30]), "call", ref _mc112[8], _arguments110, ((V)(2D))), (true ? V.True : V.False));
return default;
}, 2, "", false), ref _ic56[31]);
SetC(G_8, "clearTimeout", SetC(G_8, "clearInterval", Fn((V _self113, int _argc114, V id_120, V _a117, V _a118, V _a119, V[] _rest115) => {
MC[] _mc124 = _mc;
IC[] _ic123 = _ic;
V i_121 = default;
{
i_121 = ((V)(0D));
while (true) {
if (!(Lt(i_121, GetLen(timers_12)))) break;
if (SEq(GetC(GetK(timers_12, i_121), "id", ref _ic123[32]), id_120)) {
InvokeC(timers_12, "splice", ref _mc124[9], i_121, ((V)(1D)));
return default;
}
PostInc(ref i_121, 1D);
}
}
return default;
}, 1, "", false), ref _ic56[33]), ref _ic56[34]);
SetC(G_8, "requestAnimationFrame", Fn((V _self125, int _argc126, V cb_132, V _a129, V _a130, V _a131, V[] _rest127) => {
MC[] _mc134 = _mc;
V id_133 = default;
id_133 = ((V)(PreInc(ref rafSeq_14, 1D)));
PushC(raf_13, ref _mc134[10], Lit(ref _sh[3], _ln[3], id_133, cb_132));
return id_133;
return default;
}, 1, "", false), ref _ic56[35]);
SetC(G_8, "cancelAnimationFrame", Fn((V _self135, int _argc136, V id_142, V _a139, V _a140, V _a141, V[] _rest137) => {
MC[] _mc146 = _mc;
IC[] _ic145 = _ic;
V i_143 = default;
{
i_143 = ((V)(0D));
while (true) {
if (!(Lt(i_143, GetLen(raf_13)))) break;
if (SEq(GetC(GetK(raf_13, i_143), "id", ref _ic145[36]), id_142)) {
InvokeC(raf_13, "splice", ref _mc146[11], i_143, ((V)(1D)));
return default;
}
PostInc(ref i_143, 1D);
}
}
return default;
}, 1, "", false), ref _ic56[37]);
SetC(G_8, "queueMicrotask", (GetC(G_8, "queueMicrotask", ref _ic56[38]) is var _t157 && Truthy(_t157) ? _t157 : Fn((V _self147, int _argc148, V f_154, V _a151, V _a152, V _a153, V[] _rest149) => {
MC[] _mc156 = _mc;
IC[] _ic155 = _ic;
InvokeC(InvokeC(GV("Promise", ref _ic155[39]), "resolve", ref _mc156[12]), "then", ref _mc156[13], f_154);
return default;
}, 1, "", false)), ref _ic56[40]);
SetC(G_8, "__clock", NewObj(3).Put("frame", frame_18).Getter("now", Fn((V _self158, int _argc159, V _a161, V _a162, V _a163, V _a164, V[] _rest160) => {
return now_9;
return default;
}, 0, "now", false)).Put("pending", Fn((V _self165, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
return Lit(ref _sh[4], _ln[4], GetLen(timers_12), GetLen(raf_13));
return default;
}, 0, "pending", false)).V, ref _ic56[41]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
