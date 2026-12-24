// live-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_live_host_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^(hf\\d|idle_)", "");
RX1 = JsRegExp.Compile("\\n", "g");
RX2 = JsRegExp.Compile("href=\"shim-canvas:[^\"]*\"", "g");
_ic = NewIC(64);
_mc = NewMC(17);
_sh = new Shape[5];
_ln = new string[][] {
new string[] { "readFile" },
new string[] { "el", "ev" },
new string[] { "onState" },
new string[] { "get", "set", "configurable" },
new string[] { "install", "mount", "play", "ext", "events", "yaw", "fidgets", "fidg", "hold", "unguard", "frame", "now", "svg", "unmount" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic234 = _ic;
V hosts_9 = default;
V seq_10 = default;
V call_11 = default;
call_11 = Fn((V _self12, int _argc13, V f_19, V a_20, V _a17, V _a18, V[] _rest14) => {
MC[] _mc21 = _mc;
return (string.Equals(Typeof(f_19), "function") ? Call(f_19, V.Undef, a_20) : InvokeC(f_19, "Invoke", ref _mc21[0], a_20));
return default;
}, 2, "call", false);
hosts_9 = NewObj(0).V;
seq_10 = ((V)(0D));
SetC(G_8, "__live", Lit(ref _sh[4], _ln[4], Fn((V _self22, int _argc23, V readFile_29, V _a26, V _a27, V _a28, V[] _rest24) => {
MC[] _mc39 = _mc;
IC[] _ic38 = _ic;
SetC(G_8, "__readFile", Fn((V _self30, int _argc31, V p_37, V _a34, V _a35, V _a36, V[] _rest32) => {
return Call(call_11, V.Undef, readFile_29, p_37);
return default;
}, 1, "", false), ref _ic38[0]);
InvokeC(GV("RigDomShim", ref _ic38[2]), "install", ref _mc39[1], G_8, Lit(ref _sh[0], _ln[0], GetC(G_8, "__readFile", ref _ic38[1])));
return default;
}, 1, "install", false), Fn((V _self40, int _argc41, V key_47, V _a44, V _a45, V _a46, V[] _rest42) => {
MC[] _mc52 = _mc;
IC[] _ic51 = _ic;
V el_48 = default;
V id_49 = default;
V h_50 = default;
el_48 = InvokeC(GV("document", ref _ic51[3]), "createElement", ref _mc52[2], ((V)("div")));
InvokeC(GetC(GV("document", ref _ic51[4]), "body", ref _ic51[5]), "appendChild", ref _mc52[3], el_48);
id_49 = ((V)(PreInc(ref seq_10, 1D)));
h_50 = SetK(hosts_9, id_49, Lit(ref _sh[1], _ln[1], el_48, Arr()));
SetC(h_50, "ctl", InvokeC(GV("RiveRig", ref _ic51[7]), "mount", ref _mc52[5], el_48, key_47, Lit(ref _sh[2], _ln[2], Fn((V _self53, int _argc54, V n_60, V _a57, V _a58, V _a59, V[] _rest55) => {
MC[] _mc62 = _mc;
IC[] _ic61 = _ic;
PushC(GetC(h_50, "ev", ref _ic61[6]), ref _mc62[4], n_60);
return default;
}, 1, "onState", false))), ref _ic51[8]);
return id_49;
return default;
}, 1, "mount", false), Fn((V _self63, int _argc64, V id_70, V move_71, V _a68, V _a69, V[] _rest65) => {
MC[] _mc76 = _mc;
IC[] _ic73 = _ic;
V h_72 = default;
h_72 = GetK(hosts_9, id_70);
if (Truthy(((h_72 is var _t74 && !Truthy(_t74) ? _t74 : GetC(h_72, "ctl", ref _ic73[9])) is var _t75 && !Truthy(_t75) ? _t75 : GetC(GetC(h_72, "ctl", ref _ic73[10]), "play", ref _ic73[11])))) {
InvokeC(GetC(h_72, "ctl", ref _ic73[12]), "play", ref _mc76[6], move_71);
}
return default;
}, 2, "play", false), Fn((V _self77, int _argc78, V id_84, V json_85, V _a82, V _a83, V[] _rest79) => {
MC[] _mc91 = _mc;
IC[] _ic90 = _ic;
V h_86 = default;
V o_87 = default;
V k_88 = default;
V k2_89 = default;
h_86 = GetK(hosts_9, id_84);
if ((!(Truthy(h_86)) || !(Truthy(GetC(h_86, "ctl", ref _ic90[13]))))) {
return default;
}
if (!(Truthy(GetC(h_86, "ext", ref _ic90[14])))) {
SetC(h_86, "ext", NewObj(0).V, ref _ic90[15]);
if (Truthy(GetC(GetC(h_86, "ctl", ref _ic90[16]), "ext", ref _ic90[17]))) {
InvokeC(GetC(h_86, "ctl", ref _ic90[19]), "ext", ref _mc91[7], GetC(h_86, "ext", ref _ic90[18]));
}
}
o_87 = InvokeC(GV("JSON", ref _ic90[20]), "parse", ref _mc91[8], json_85);
{
foreach (V _k92 in ForInKeys(GetC(h_86, "ext", ref _ic90[21]))) {
k_88 = _k92;
SetK(GetC(h_86, "ext", ref _ic90[22]), k_88, ((V)(0D)));
}
}
{
foreach (V _k93 in ForInKeys(o_87)) {
k2_89 = _k93;
SetK(GetC(h_86, "ext", ref _ic90[23]), k2_89, GetK(o_87, k2_89));
}
}
return default;
}, 2, "ext", false), Fn((V _self94, int _argc95, V id_101, V _a98, V _a99, V _a100, V[] _rest96) => {
MC[] _mc105 = _mc;
IC[] _ic104 = _ic;
V h_102 = default;
V e_103 = default;
h_102 = GetK(hosts_9, id_101);
if ((!(Truthy(h_102)) || !(Truthy(GetLen(GetC(h_102, "ev", ref _ic104[24])))))) {
return ((V)("[]"));
}
e_103 = InvokeC(GV("JSON", ref _ic104[26]), "stringify", ref _mc105[9], GetC(h_102, "ev", ref _ic104[25]));
SetC(h_102, "ev", Arr(), ref _ic104[27]);
return e_103;
return default;
}, 1, "events", false), Fn((V _self106, int _argc107, V id_113, V deg_114, V _a111, V _a112, V[] _rest108) => {
IC[] _ic117 = _ic;
V h_115 = default;
V I_116 = default;
h_115 = GetK(hosts_9, id_113);
I_116 = ((h_115 is var _t118 && !Truthy(_t118) ? _t118 : GetC(h_115, "ctl", ref _ic117[28])) is var _t119 && !Truthy(_t119) ? _t119 : GetC(GetC(h_115, "ctl", ref _ic117[29]), "_I", ref _ic117[30]));
if (Truthy(I_116)) {
SetC(I_116, "spinOff", deg_114, ref _ic117[31]);
}
return default;
}, 2, "yaw", false), Fn((V _self120, int _argc121, V id_127, V on_128, V _a125, V _a126, V[] _rest122) => {
IC[] _ic131 = _ic;
V h_129 = default;
V I_130 = default;
h_129 = GetK(hosts_9, id_127);
I_130 = ((h_129 is var _t132 && !Truthy(_t132) ? _t132 : GetC(h_129, "ctl", ref _ic131[32])) is var _t133 && !Truthy(_t133) ? _t133 : GetC(GetC(h_129, "ctl", ref _ic131[33]), "_I", ref _ic131[34]));
if (Truthy(I_130)) {
SetC(I_130, "fidgets", (!(!(Truthy(on_128))) ? V.True : V.False), ref _ic131[35]);
SetC(I_130, "hfid", ((V)(1D)), ref _ic131[36]);
}
return default;
}, 2, "fidgets", false), Fn((V _self134, int _argc135, V id_141, V _a138, V _a139, V _a140, V[] _rest136) => {
MC[] _mc148 = _mc;
IC[] _ic144 = _ic;
V h_142 = default;
V I_143 = default;
h_142 = GetK(hosts_9, id_141);
I_143 = ((h_142 is var _t145 && !Truthy(_t145) ? _t145 : GetC(h_142, "ctl", ref _ic144[37])) is var _t146 && !Truthy(_t146) ? _t146 : GetC(GetC(h_142, "ctl", ref _ic144[38]), "_I", ref _ic144[39]));
return (!(!(Truthy(((I_143 is var _t147 && !Truthy(_t147) ? _t147 : GetC(I_143, "cur", ref _ic144[40])) is var _t149 && !Truthy(_t149) ? _t149 : InvokeC(NewRegExp(RX0, "^(hf\\d|idle_)", ""), "test", ref _mc148[10], GetC(GetC(I_143, "cur", ref _ic144[41]), "name", ref _ic144[42])))))) ? V.True : V.False);
return default;
}, 1, "fidg", false), Fn((V _self150, int _argc151, V id_157, V on_158, V _a155, V _a156, V[] _rest152) => {
IC[] _ic161 = _ic;
V h_159 = default;
V I_160 = default;
h_159 = GetK(hosts_9, id_157);
I_160 = ((h_159 is var _t162 && !Truthy(_t162) ? _t162 : GetC(h_159, "ctl", ref _ic161[43])) is var _t163 && !Truthy(_t163) ? _t163 : GetC(GetC(h_159, "ctl", ref _ic161[44]), "_I", ref _ic161[45]));
if (Truthy(I_160)) {
SetC(I_160, "sqHold", (!(!(Truthy(on_158))) ? V.True : V.False), ref _ic161[46]);
}
return default;
}, 2, "hold", false), Fn((V _self164, int _argc165, V _a167, V _a168, V _a169, V _a170, V[] _rest166) => {
IC[] _ic172 = _ic;
V P_171 = default;
P_171 = GetC(G_8, "SquishPerf", ref _ic172[47]);
if (!(Truthy(P_171))) {
return default;
}
try {
Object_defineProperty(P_171, ((V)("step")), Lit(ref _sh[3], _ln[3], Fn((V _self173, int _argc174, V _a176, V _a177, V _a178, V _a179, V[] _rest175) => {
return ((V)(1D));
return default;
}, 0, "get", false), Fn((V _self180, int _argc181, V _a183, V _a184, V _a185, V _a186, V[] _rest182) => {

return default;
}, 0, "set", false), (true ? V.True : V.False)));
} catch (System.Exception _ex187) {
V e_188 = default;
e_188 = Caught(_ex187);
SetC(P_171, "step", ((V)(1D)), ref _ic172[48]);
}
return default;
}, 0, "unguard", false), Fn((V _self189, int _argc190, V ms_196, V _a193, V _a194, V _a195, V[] _rest191) => {
MC[] _mc198 = _mc;
IC[] _ic197 = _ic;
InvokeC(GetC(G_8, "__clock", ref _ic197[49]), "frame", ref _mc198[11], ms_196);
return default;
}, 1, "frame", false), Fn((V _self199, int _argc200, V _a202, V _a203, V _a204, V _a205, V[] _rest201) => {
IC[] _ic206 = _ic;
return GetC(GetC(G_8, "__clock", ref _ic206[50]), "now", ref _ic206[51]);
return default;
}, 0, "now", false), Fn((V _self207, int _argc208, V id_214, V _a211, V _a212, V _a213, V[] _rest209) => {
MC[] _mc218 = _mc;
IC[] _ic217 = _ic;
V h_215 = default;
V s_216 = default;
h_215 = GetK(hosts_9, id_214);
s_216 = (h_215 is var _t219 && !Truthy(_t219) ? _t219 : InvokeC(GetC(h_215, "el", ref _ic217[52]), "querySelector", ref _mc218[12], ((V)("svg"))));
return (Truthy(s_216) ? InvokeC(InvokeC(GetC(s_216, "outerHTML", ref _ic217[53]), "replace", ref _mc218[13], NewRegExp(RX2, "href=\"shim-canvas:[^\"]*\"", "g"), ((V)("href=\"grain\""))), "replace", ref _mc218[14], NewRegExp(RX1, "\\n", "g"), ((V)(" "))) : V.Null);
return default;
}, 1, "svg", false), Fn((V _self220, int _argc221, V id_227, V _a224, V _a225, V _a226, V[] _rest222) => {
MC[] _mc231 = _mc;
IC[] _ic229 = _ic;
V h_228 = default;
h_228 = GetK(hosts_9, id_227);
if (!(Truthy(h_228))) {
return default;
}
try {
if (Truthy((GetC(h_228, "ctl", ref _ic229[54]) is var _t230 && !Truthy(_t230) ? _t230 : GetC(GetC(h_228, "ctl", ref _ic229[55]), "destroy", ref _ic229[56])))) {
InvokeC(GetC(h_228, "ctl", ref _ic229[57]), "destroy", ref _mc231[15]);
}
} catch (System.Exception _ex232) {
V e_233 = default;
e_233 = Caught(_ex232);

}
if (Truthy(GetC(GetC(h_228, "el", ref _ic229[58]), "parentNode", ref _ic229[59]))) {
InvokeC(GetC(GetC(h_228, "el", ref _ic229[61]), "parentNode", ref _ic229[62]), "removeChild", ref _mc231[16], GetC(h_228, "el", ref _ic229[60]));
}
DeleteK(hosts_9, id_227);
return default;
}, 1, "unmount", false)), ref _ic234[63]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
