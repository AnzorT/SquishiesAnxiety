// live-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_live_host_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^(hf\\d|idle_)", "");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("\\n", "g");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("href=\"shim-canvas:[^\"]*\"", "g");

        static readonly IC[] _ic = new IC[66];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
V hosts_9 = default;
V seq_10 = default;
V call_11 = default;
call_11 = Fn((V _self12, int _argc13, V f_19, V a_20, V _a17, V _a18, V[] _rest14) => {
return (string.Equals(Typeof(f_19), "function") ? Call(f_19, V.Undef, a_20) : InvokeC(f_19, "Invoke", ref _ic[0], a_20));
return default;
}, 2, "call", false);
hosts_9 = NewObj(0).V;
seq_10 = ((V)(0D));
Set(G_8, "__live", NewObj(14).Put("install", Fn((V _self21, int _argc22, V readFile_28, V _a25, V _a26, V _a27, V[] _rest23) => {
Set(G_8, "__readFile", Fn((V _self29, int _argc30, V p_36, V _a33, V _a34, V _a35, V[] _rest31) => {
return Call(call_11, V.Undef, readFile_28, p_36);
return default;
}, 1, "", false));
InvokeC(G("RigDomShim"), "install", ref _ic[2], G_8, NewObj(1).Put("readFile", GetC(G_8, "__readFile", ref _ic[1])).V);
return default;
}, 1, "install", false)).Put("mount", Fn((V _self37, int _argc38, V key_44, V _a41, V _a42, V _a43, V[] _rest39) => {
V el_45 = default;
V id_46 = default;
V h_47 = default;
el_45 = InvokeC(G("document"), "createElement", ref _ic[3], ((V)("div")));
InvokeC(GetC(G("document"), "body", ref _ic[4]), "appendChild", ref _ic[5], el_45);
id_46 = ((V)(PreInc(ref seq_10, 1D)));
h_47 = SetK(hosts_9, id_46, NewObj(2).Put("el", el_45).Put("ev", Arr()).V);
Set(h_47, "ctl", InvokeC(G("RiveRig"), "mount", ref _ic[8], el_45, key_44, NewObj(1).Put("onState", Fn((V _self48, int _argc49, V n_55, V _a52, V _a53, V _a54, V[] _rest50) => {
InvokeC(GetC(h_47, "ev", ref _ic[6]), "push", ref _ic[7], n_55);
return default;
}, 1, "onState", false)).V));
return id_46;
return default;
}, 1, "mount", false)).Put("play", Fn((V _self56, int _argc57, V id_63, V move_64, V _a61, V _a62, V[] _rest58) => {
V h_65 = default;
h_65 = GetK(hosts_9, id_63);
if (Truthy(((h_65 is var _t66 && !Truthy(_t66) ? _t66 : GetC(h_65, "ctl", ref _ic[9])) is var _t67 && !Truthy(_t67) ? _t67 : GetC(GetC(h_65, "ctl", ref _ic[10]), "play", ref _ic[11])))) {
InvokeC(GetC(h_65, "ctl", ref _ic[12]), "play", ref _ic[13], move_64);
}
return default;
}, 2, "play", false)).Put("ext", Fn((V _self68, int _argc69, V id_75, V json_76, V _a73, V _a74, V[] _rest70) => {
V h_77 = default;
V o_78 = default;
V k_79 = default;
V k2_80 = default;
h_77 = GetK(hosts_9, id_75);
if ((!(Truthy(h_77)) || !(Truthy(GetC(h_77, "ctl", ref _ic[14]))))) {
return default;
}
if (!(Truthy(GetC(h_77, "ext", ref _ic[15])))) {
Set(h_77, "ext", NewObj(0).V);
if (Truthy(GetC(GetC(h_77, "ctl", ref _ic[16]), "ext", ref _ic[17]))) {
InvokeC(GetC(h_77, "ctl", ref _ic[19]), "ext", ref _ic[20], GetC(h_77, "ext", ref _ic[18]));
}
}
o_78 = InvokeC(G("JSON"), "parse", ref _ic[21], json_76);
{
foreach (V _k81 in ForInKeys(GetC(h_77, "ext", ref _ic[22]))) {
k_79 = _k81;
SetK(GetC(h_77, "ext", ref _ic[23]), k_79, ((V)(0D)));
}
}
{
foreach (V _k82 in ForInKeys(o_78)) {
k2_80 = _k82;
SetK(GetC(h_77, "ext", ref _ic[24]), k2_80, GetK(o_78, k2_80));
}
}
return default;
}, 2, "ext", false)).Put("events", Fn((V _self83, int _argc84, V id_90, V _a87, V _a88, V _a89, V[] _rest85) => {
V h_91 = default;
V e_92 = default;
h_91 = GetK(hosts_9, id_90);
if ((!(Truthy(h_91)) || !(Truthy(GetC(GetC(h_91, "ev", ref _ic[25]), "length", ref _ic[26]))))) {
return ((V)("[]"));
}
e_92 = InvokeC(G("JSON"), "stringify", ref _ic[28], GetC(h_91, "ev", ref _ic[27]));
Set(h_91, "ev", Arr());
return e_92;
return default;
}, 1, "events", false)).Put("yaw", Fn((V _self93, int _argc94, V id_100, V deg_101, V _a98, V _a99, V[] _rest95) => {
V h_102 = default;
V I_103 = default;
h_102 = GetK(hosts_9, id_100);
I_103 = ((h_102 is var _t104 && !Truthy(_t104) ? _t104 : GetC(h_102, "ctl", ref _ic[29])) is var _t105 && !Truthy(_t105) ? _t105 : GetC(GetC(h_102, "ctl", ref _ic[30]), "_I", ref _ic[31]));
if (Truthy(I_103)) {
Set(I_103, "spinOff", deg_101);
}
return default;
}, 2, "yaw", false)).Put("fidgets", Fn((V _self106, int _argc107, V id_113, V on_114, V _a111, V _a112, V[] _rest108) => {
V h_115 = default;
V I_116 = default;
h_115 = GetK(hosts_9, id_113);
I_116 = ((h_115 is var _t117 && !Truthy(_t117) ? _t117 : GetC(h_115, "ctl", ref _ic[32])) is var _t118 && !Truthy(_t118) ? _t118 : GetC(GetC(h_115, "ctl", ref _ic[33]), "_I", ref _ic[34]));
if (Truthy(I_116)) {
Set(I_116, "fidgets", (!(!(Truthy(on_114))) ? V.True : V.False));
Set(I_116, "hfid", ((V)(1D)));
}
return default;
}, 2, "fidgets", false)).Put("fidg", Fn((V _self119, int _argc120, V id_126, V _a123, V _a124, V _a125, V[] _rest121) => {
V h_127 = default;
V I_128 = default;
h_127 = GetK(hosts_9, id_126);
I_128 = ((h_127 is var _t129 && !Truthy(_t129) ? _t129 : GetC(h_127, "ctl", ref _ic[35])) is var _t130 && !Truthy(_t130) ? _t130 : GetC(GetC(h_127, "ctl", ref _ic[36]), "_I", ref _ic[37]));
return (!(!(Truthy(((I_128 is var _t131 && !Truthy(_t131) ? _t131 : GetC(I_128, "cur", ref _ic[38])) is var _t132 && !Truthy(_t132) ? _t132 : InvokeC(NewRegExp(RX0, "^(hf\\d|idle_)", ""), "test", ref _ic[41], GetC(GetC(I_128, "cur", ref _ic[39]), "name", ref _ic[40])))))) ? V.True : V.False);
return default;
}, 1, "fidg", false)).Put("hold", Fn((V _self133, int _argc134, V id_140, V on_141, V _a138, V _a139, V[] _rest135) => {
V h_142 = default;
V I_143 = default;
h_142 = GetK(hosts_9, id_140);
I_143 = ((h_142 is var _t144 && !Truthy(_t144) ? _t144 : GetC(h_142, "ctl", ref _ic[42])) is var _t145 && !Truthy(_t145) ? _t145 : GetC(GetC(h_142, "ctl", ref _ic[43]), "_I", ref _ic[44]));
if (Truthy(I_143)) {
Set(I_143, "sqHold", (!(!(Truthy(on_141))) ? V.True : V.False));
}
return default;
}, 2, "hold", false)).Put("unguard", Fn((V _self146, int _argc147, V _a149, V _a150, V _a151, V _a152, V[] _rest148) => {
V P_153 = default;
P_153 = GetC(G_8, "SquishPerf", ref _ic[45]);
if (!(Truthy(P_153))) {
return default;
}
try {
Object_defineProperty(P_153, ((V)("step")), NewObj(3).Put("get", Fn((V _self154, int _argc155, V _a157, V _a158, V _a159, V _a160, V[] _rest156) => {
return ((V)(1D));
return default;
}, 0, "get", false)).Put("set", Fn((V _self161, int _argc162, V _a164, V _a165, V _a166, V _a167, V[] _rest163) => {

return default;
}, 0, "set", false)).Put("configurable", (true ? V.True : V.False)).V);
} catch (System.Exception _ex168) {
V e_169 = default;
e_169 = Caught(_ex168);
Set(P_153, "step", ((V)(1D)));
}
return default;
}, 0, "unguard", false)).Put("frame", Fn((V _self170, int _argc171, V ms_177, V _a174, V _a175, V _a176, V[] _rest172) => {
InvokeC(GetC(G_8, "__clock", ref _ic[46]), "frame", ref _ic[47], ms_177);
return default;
}, 1, "frame", false)).Put("now", Fn((V _self178, int _argc179, V _a181, V _a182, V _a183, V _a184, V[] _rest180) => {
return GetC(GetC(G_8, "__clock", ref _ic[48]), "now", ref _ic[49]);
return default;
}, 0, "now", false)).Put("svg", Fn((V _self185, int _argc186, V id_192, V _a189, V _a190, V _a191, V[] _rest187) => {
V h_193 = default;
V s_194 = default;
h_193 = GetK(hosts_9, id_192);
s_194 = (h_193 is var _t195 && !Truthy(_t195) ? _t195 : InvokeC(GetC(h_193, "el", ref _ic[50]), "querySelector", ref _ic[51], ((V)("svg"))));
return (Truthy(s_194) ? InvokeC(InvokeC(GetC(s_194, "outerHTML", ref _ic[52]), "replace", ref _ic[53], NewRegExp(RX2, "href=\"shim-canvas:[^\"]*\"", "g"), ((V)("href=\"grain\""))), "replace", ref _ic[54], NewRegExp(RX1, "\\n", "g"), ((V)(" "))) : V.Null);
return default;
}, 1, "svg", false)).Put("unmount", Fn((V _self196, int _argc197, V id_203, V _a200, V _a201, V _a202, V[] _rest198) => {
V h_204 = default;
h_204 = GetK(hosts_9, id_203);
if (!(Truthy(h_204))) {
return default;
}
try {
if (Truthy((GetC(h_204, "ctl", ref _ic[55]) is var _t205 && !Truthy(_t205) ? _t205 : GetC(GetC(h_204, "ctl", ref _ic[56]), "destroy", ref _ic[57])))) {
InvokeC(GetC(h_204, "ctl", ref _ic[58]), "destroy", ref _ic[59]);
}
} catch (System.Exception _ex206) {
V e_207 = default;
e_207 = Caught(_ex206);

}
if (Truthy(GetC(GetC(h_204, "el", ref _ic[60]), "parentNode", ref _ic[61]))) {
InvokeC(GetC(GetC(h_204, "el", ref _ic[63]), "parentNode", ref _ic[64]), "removeChild", ref _ic[65], GetC(h_204, "el", ref _ic[62]));
}
DeleteK(hosts_9, id_203);
return default;
}, 1, "unmount", false)).V);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
