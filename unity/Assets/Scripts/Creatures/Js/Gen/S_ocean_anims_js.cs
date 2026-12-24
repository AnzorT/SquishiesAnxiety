// ocean-anims.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_ocean_anims_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(65);
_mc = NewMC(249);
_sh = new Shape[217];
_ln = new string[][] {
new string[] { "dur" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "sq" },
new string[] { "hid", "sq", "wide", "nk" },
new string[] { "nk", "wide", "sq" },
new string[] { "nk" },
new string[] { "nk", "sq" },
new string[] { "nk", "sq", "lift" },
new string[] { "hid", "nk", "sq", "lift" },
new string[] { "armL", "armR", "lift", "pitch" },
new string[] { "armL", "armR", "lift", "pitch" },
new string[] { "T", "b", "s", "w" },
new string[] { "T", "b", "s", "w" },
new string[] { "shelly", "seaturtle" },
new string[] { "hap", "smile", "open" },
new string[] { "nk", "pitch", "sq" },
new string[] { "lx", "ly" },
new string[] { "armL", "armR", "tilt", "wag", "nk", "pitch", "ly" },
new string[] { "armL", "armR", "tilt", "wag" },
new string[] { "armL", "armR", "tilt", "wag" },
new string[] { "armL", "armR", "tilt", "wag" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "wide", "open", "mw", "nk" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "hid", "wide", "open" },
new string[] { "hap", "smile", "wide", "mw" },
new string[] { "sq", "hid", "hap", "close" },
new string[] { "sq", "nk" },
new string[] { "nk", "sq", "armL", "armR" },
new string[] { "hid", "nk", "sq", "close", "smile", "open", "armL", "armR" },
new string[] { "nk", "sq", "armL", "armR", "smile", "open", "hap" },
new string[] { "nk", "pitch", "close", "smile", "armL", "armR", "footL", "footR" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "armL", "armR", "footL", "footR", "nk", "pitch" },
new string[] { "close", "hap" },
new string[] { "close" },
new string[] { "close" },
new string[] { "pitch", "nk" },
new string[] { "hid", "sq" },
new string[] { "hid", "nk", "sq", "armL", "armR" },
new string[] { "dur", "k", "em" },
new string[] { "nk" },
new string[] { "k" },
new string[] { "k", "d1", "d2" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "nk" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile", "open" },
new string[] { "nk", "pitch" },
new string[] { "ly" },
new string[] { "armL", "armR", "lift", "sq", "wag" },
new string[] { "armL", "armR", "lift", "sq", "wag" },
new string[] { "armL", "armR", "wag", "nk", "pitch", "ly" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "wide", "open", "mw", "nk", "armL", "armR", "lift", "sq" },
new string[] { "sq" },
new string[] { "lift", "sq", "nk", "armL", "armR" },
new string[] { "lx", "wide" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "armL", "armR", "nk", "wide", "open", "mw", "hap", "smile" },
new string[] { "sq", "armL", "armR", "footL", "footR", "nk", "hap", "close" },
new string[] { "sq", "nk" },
new string[] { "sq", "nk", "armL", "armR" },
new string[] { "sq", "nk", "armL", "armR", "footL", "footR", "close", "smile", "open" },
new string[] { "nk", "sq", "armL", "armR", "smile", "open", "hap" },
new string[] { "close", "smile", "nk", "pitch" },
new string[] { "armL", "armR", "footL", "footR", "lift", "tilt" },
new string[] { "armL", "armR", "footL", "footR", "lift", "tilt" },
new string[] { "armL", "armR", "nk", "pitch" },
new string[] { "close", "hap" },
new string[] { "close" },
new string[] { "close" },
new string[] { "sq", "armL", "armR" },
new string[] { "nk", "sq", "armL", "armR" },
new string[] { "dur", "k", "em" },
new string[] { "nk" },
new string[] { "k" },
new string[] { "k", "d1", "d2" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "nk" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "shelly", "seaturtle" },
new string[] { "smile", "hap" },
new string[] { "nk", "pitch", "sq" },
new string[] { "nk", "sq", "hap" },
new string[] { "hap", "pitch" },
new string[] { "tilt", "lean", "sq" },
new string[] { "sq", "spin", "turn", "tilt", "lean", "wag" },
new string[] { "sq", "spin" },
new string[] { "sq" },
new string[] { "sq", "tilt", "lean", "wag" },
new string[] { "sblur", "sq", "turn", "tilt", "lean" },
new string[] { "tilt", "lean" },
new string[] { "tilt", "lean" },
new string[] { "tilt", "lean" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "sblur", "sq" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "cross", "open", "hap", "smile", "wide" },
new string[] { "dz" },
new string[] { "htilt", "tilt", "x", "hyaw", "nk" },
new string[] { "htilt", "tilt", "nk", "x", "hyaw" },
new string[] { "htilt", "tilt", "nk", "x", "hyaw" },
new string[] { "P", "env", "head", "roll", "ear", "chest" },
new string[] { "dz" },
new string[] { "cross", "wide", "hap", "smile", "open" },
new string[] { "stretch", "whip" },
new string[] { "smile", "hap" },
new string[] { "armL", "armR", "footL", "footR", "lift", "nk" },
new string[] { "armL", "armR", "footL", "footR", "lift", "x", "tilt", "nk" },
new string[] { "nk", "pitch" },
new string[] { "tilt", "lean", "armL", "armR" },
new string[] { "tilt", "lean", "armL", "armR" },
new string[] { "x", "tilt", "lean", "armL", "armR" },
new string[] { "armR", "hyaw" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR", "hyaw" },
new string[] { "spin", "nk" },
new string[] { "spin", "nk" },
new string[] { "spin" },
new string[] { "spin", "armL", "armR", "footL", "footR", "lift", "nk" },
new string[] { "winkL" },
new string[] { "winkL" },
new string[] { "armL", "armR", "footL", "footR", "lift", "nk" },
new string[] { "stretch" },
new string[] { "shelly", "seaturtle" },
new string[] { "sq" },
new string[] { "hid", "sq", "wide", "nk" },
new string[] { "nk", "wide" },
new string[] { "nk", "sq" },
new string[] { "nk", "sq" },
new string[] { "hid", "nk", "sq" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "ear", "head", "nose", "belly", "side", "foot", "tail" },
new string[] { "ear", "tail", "noWalk", "earTap", "lbl" },
new string[] { "ear", "head", "nose", "belly", "side", "foot", "tail" },
new string[] { "ear", "tail", "noWalk", "earTap", "lbl" },
new string[] { "shelly", "seaturtle" },
new string[] { "hid", "lx", "ly" },
new string[] { "tilt" },
new string[] { "tilt", "sq" },
new string[] { "tilt", "sq" },
new string[] { "nk", "cross" },
new string[] { "nk" },
new string[] { "P", "env", "head", "roll", "ear" },
new string[] { "hap", "smile", "open" },
new string[] { "footL", "footR", "armL", "armR", "tilt" },
new string[] { "footL", "footR", "armL", "armR", "tilt" },
new string[] { "footL", "footR", "armL", "armR", "tilt" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "sq" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "nk", "close", "sq" },
new string[] { "nk", "close", "sq" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "tilt" },
new string[] { "tilt", "sq" },
new string[] { "tilt", "sq" },
new string[] { "nk" },
new string[] { "nk" },
new string[] { "P", "env", "head", "roll", "ear" },
new string[] { "hap", "smile", "open" },
new string[] { "armL", "armR", "footL", "footR", "tilt" },
new string[] { "armL", "armR", "footL", "footR", "tilt" },
new string[] { "armL", "armR", "footL", "footR", "tilt" },
new string[] { "sq" },
new string[] { "wag" },
new string[] { "wag", "footL", "footR" },
new string[] { "wag", "footL", "footR" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "shelly", "seaturtle" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "shelly", "seaturtle" },
new string[] { "shelly", "seaturtle" },
new string[] { "nk" },
new string[] { "nk" },
new string[] { "nk" },
new string[] { "armL", "armR", "wag", "nk" },
new string[] { "armL", "armR", "wag" },
new string[] { "nk", "armL", "armR", "wag" },
new string[] { "hap", "smile" },
new string[] { "nk" },
new string[] { "hid", "nk" },
new string[] { "hid", "blush" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "nk" },
new string[] { "nk" },
new string[] { "nk" },
new string[] { "armL", "armR", "wag", "nk" },
new string[] { "armL", "armR", "wag" },
new string[] { "nk", "armL", "armR", "wag" },
new string[] { "hap", "smile" },
new string[] { "armL", "armR", "lift" },
new string[] { "blush", "armL", "armR", "lift" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "shelly", "seaturtle" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V KEYS_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
KEYS_8 = Arr(((V)("shelly")), ((V)("seaturtle")));
Call(Named(boot_35 => Fn((V _self9, int _argc10, V _a12, V _a13, V _a14, V _a15, V[] _rest11) => {
MC[] _mc45 = _mc;
IC[] _ic34 = _ic;
V R_16 = default;
V TL_17 = default;
V o_18 = default;
V jump_19 = default;
V look_20 = default;
V shake_21 = default;
V swing_22 = default;
V jelly_23 = default;
V land_24 = default;
V install_25 = default;
V loopN_26 = default;
V spinR_27 = default;
V duck_28 = default;
V popOut_29 = default;
V stroke_30 = default;
V CARDS_31 = default;
V MOVES_32 = default;
V DANCES_33 = default;
if (_self9.IsNullish) _self9 = GlobalV;
R_16 = GetC(GV("window", ref _ic34[0]), "RiveRig", ref _ic34[1]);
if ((((!(Truthy(R_16)) || !(Truthy(GetC(R_16, "PETLIB", ref _ic34[2])))) || !(Truthy(GetC(GetC(R_16, "PETLIB", ref _ic34[3]), "install", ref _ic34[4])))) || !(Truthy(GetC(R_16, "SOFT", ref _ic34[5]))))) {
Call(GV("setTimeout", ref _ic34[6]), V.Undef, boot_35.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_16, "oceanV", ref _ic34[7]))) {
return default;
}
SetC(R_16, "oceanV", ((V)(1D)), ref _ic34[8]);
InvokeC(Arr(((V)("hid")), ((V)("nk")), ((V)("swim")), ((V)("dz"))), "forEach", ref _mc45[0], Fn((V _arrowThis43, int _argc36, V k_42, V _a39, V _a40, V _a41, V[] _rest37) => {
IC[] _ic44 = _ic;
if (GetK(GetC(R_16, "REST", ref _ic44[9]), k_42).IsNullish) {
SetK(GetC(R_16, "REST", ref _ic44[10]), k_42, ((V)(0D)));
}
return default;
}, 1, "", true));
{ V _t46 = GetC(R_16, "PETLIB", ref _ic34[11]);
if (_t46.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t46));
{ V _t47 = Get(_t46, "TL");
TL_17 = _t47; }
{ V _t48 = Get(_t46, "o");
o_18 = _t48; }
{ V _t49 = Get(_t46, "jump");
jump_19 = _t49; }
{ V _t50 = Get(_t46, "look");
look_20 = _t50; }
{ V _t51 = Get(_t46, "shake");
shake_21 = _t51; }
{ V _t52 = Get(_t46, "swing");
swing_22 = _t52; }
{ V _t53 = Get(_t46, "jelly");
jelly_23 = _t53; }
{ V _t54 = Get(_t46, "land");
land_24 = _t54; }
{ V _t55 = Get(_t46, "install");
install_25 = _t55; } }
InvokeC(KEYS_8, "forEach", ref _mc45[2], Fn((V _arrowThis63, int _argc56, V k_62, V _a59, V _a60, V _a61, V[] _rest57) => {
MC[] _mc65 = _mc;
IC[] _ic64 = _ic;
return InvokeC(GetC(R_16, "SOFT", ref _ic64[12]), "add", ref _mc65[1], k_62);
}, 1, "", true));
loopN_26 = Fn((V _arrowThis74, int _argc66, V t_72, V n_73, V _a70, V _a71, V[] _rest67) => {
MC[] _mc75 = _mc;
IC[] _ic76 = _ic;
return Object_assign(InvokeC(t_72, "loop", ref _mc75[3]), Lit(ref _sh[0], _ln[0], ((V)((ToNum(GetC(t_72, "t", ref _ic76[13])) * ToNum((n_73 is var _t77 && Truthy(_t77) ? _t77 : ((V)(3D)))))))));
}, 2, "", true);
spinR_27 = Fn((V _arrowThis89, int _argc78, V t_84, V dur_85, V deg_86, V x_87, V[] _rest79) => {
MC[] _mc94 = _mc;
IC[] _ic91 = _ic;
V a_90 = default;
V ez_88 = default;
ez_88 = (_argc78 > 4 ? _rest79[0] : V.Undef);
a_90 = GetC(t_84, "t", ref _ic91[14]);
InvokeC(InvokeC(t_84, "to", ref _mc94[4], dur_85, Call(o_18, V.Undef, Lit(ref _sh[2], _ln[2], deg_86), (x_87 is var _t92 && Truthy(_t92) ? _t92 : NewObj(0).V)), (ez_88 is var _t93 && Truthy(_t93) ? _t93 : ((V)("io")))), "to", ref _mc94[5], ((V)(1D)), Lit(ref _sh[1], _ln[1], ((V)(0D))), ((V)("l")));
return a_90;
return default;
}, 5, "", true);
duck_28 = Fn((V _arrowThis103, int _argc95, V t_101, V x_102, V _a99, V _a100, V[] _rest96) => {
MC[] _mc105 = _mc;
return InvokeC(InvokeC(InvokeC(t_101, "to", ref _mc105[6], ((V)(110D)), Lit(ref _sh[5], _ln[5], ((V)(0.35)), ((V)(0.6)), ((V)((-0.04)))), ((V)("o"))), "to", ref _mc105[7], ((V)(120D)), Call(o_18, V.Undef, Lit(ref _sh[4], _ln[4], ((V)(1D)), ((V)(0.14)), ((V)(0D)), ((V)(0D))), (x_102 is var _t104 && Truthy(_t104) ? _t104 : NewObj(0).V)), ((V)("o"))), "to", ref _mc105[8], ((V)(160D)), Lit(ref _sh[3], _ln[3], ((V)(0.06))), ((V)("io")));
}, 2, "", true);
popOut_29 = Fn((V _arrowThis114, int _argc106, V t_112, V x_113, V _a110, V _a111, V[] _rest107) => {
MC[] _mc116 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(t_112, "to", ref _mc116[9], ((V)(160D)), Call(o_18, V.Undef, Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(1.1)), ((V)((-0.06))), ((V)(1.5))), (x_113 is var _t115 && Truthy(_t115) ? _t115 : NewObj(0).V)), ((V)("o"))), "to", ref _mc116[10], ((V)(220D)), Lit(ref _sh[8], _ln[8], ((V)(0.25)), ((V)(0.04)), ((V)(0D))), ((V)("io"))), "to", ref _mc116[11], ((V)(200D)), Lit(ref _sh[7], _ln[7], ((V)(0.45)), ((V)(0D))), ((V)("io"))), "to", ref _mc116[12], ((V)(220D)), Lit(ref _sh[6], _ln[6], ((V)(0.3))), ((V)("io")));
}, 2, "", true);
stroke_30 = Fn((V _arrowThis127, int _argc117, V t_123, V n_124, V per_125, V lift_126, V[] _rest118) => {
MC[] _mc132 = _mc;
{
double i_128 = 0;
i_128 = 0D;
while (true) {
if (!(Lt(((V)(i_128)), n_124))) break;
InvokeC(InvokeC(t_123, "to", ref _mc132[13], ((V)((ToNum(per_125) * 0.45))), Lit(ref _sh[11], _ln[11], ((V)(115D)), ((V)(115D)), Add((lift_126 is var _t131 && Truthy(_t131) ? _t131 : ((V)(0D))), ((V)(1.2))), ((V)(0.04))), ((V)("o"))), "to", ref _mc132[14], ((V)((ToNum(per_125) * 0.55))), Lit(ref _sh[10], _ln[10], ((V)((-15D))), ((V)((-15D))), (lift_126 is var _t130 && Truthy(_t130) ? _t130 : ((V)(0D))), ((V)((-0.02)))), ((V)("io")));
i_128++;
}
}
return t_123;
return default;
}, 4, "", true);
CARDS_31 = Lit(ref _sh[14], _ln[14], Lit(ref _sh[12], _ln[12], ((V)(1.15)), ((V)(0.85)), ((V)(0.95)), ((V)(1D))), Lit(ref _sh[13], _ln[13], ((V)(1.1)), ((V)(0.9)), ((V)(1D)), ((V)(1D))));
MOVES_32 = Lit(ref _sh[91], _ln[91], Lit(ref _sh[54], _ln[54], Arr(Call(Fn((V _arrowThis139, int _argc133, V _a135, V _a136, V _a137, V _a138, V[] _rest134) => {
MC[] _mc141 = _mc;
V t_140 = default;
t_140 = Call(TL_17, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)(1.1)));
InvokeC(InvokeC(t_140, "to", ref _mc141[15], ((V)(160D)), Lit(ref _sh[17], _ln[17], ((V)(0D)), ((V)((-0.4)))), ((V)("o"))), "to", ref _mc141[16], ((V)(320D)), Lit(ref _sh[16], _ln[16], ((V)(1.3)), ((V)(0.14)), ((V)((-0.04)))), ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(t_140, "to", ref _mc141[17], ((V)(260D)), Lit(ref _sh[21], _ln[21], ((V)(70D)), ((V)(0D)), ((V)((-3D))), ((V)(20D))), ((V)("io"))), "to", ref _mc141[18], ((V)(260D)), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)(70D)), ((V)(3D)), ((V)((-20D)))), ((V)("io"))), "to", ref _mc141[19], ((V)(260D)), Lit(ref _sh[19], _ln[19], ((V)(70D)), ((V)(0D)), ((V)((-3D))), ((V)(20D))), ((V)("io"))), "to", ref _mc141[20], ((V)(260D)), Lit(ref _sh[18], _ln[18], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_19, V.Undef, t_140, Lit(ref _sh[22], _ln[22], ((V)(4D)), ((V)(170D)), ((V)(200D)), ((V)(0.12)), ((V)(30D)), Arr(Arr(((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D))))));
return Call(loopN_26, V.Undef, InvokeC(t_140, "rest", ref _mc141[21], ((V)(320D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Stretches her neck up with a big smile, flaps her flippers left and right, then a little shell hop."))), Arr(Call(Fn((V _arrowThis148, int _argc142, V _a144, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc150 = _mc;
V t_149 = default;
t_149 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_149, "wait", ref _mc150[22], ((V)(150D))), "to", ref _mc150[23], ((V)(70D)), Lit(ref _sh[23], _ln[23], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(0.5))), ((V)("o")));
Call(duck_28, V.Undef, t_149);
InvokeC(t_149, "e", ref _mc150[24], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D)));
InvokeC(InvokeC(Invoke(t_149, "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[25], _ln[25], ((V)(2.2))), Lit(ref _sh[26], _ln[26], ((V)((-2.2)))), ((V)("io"))), "to", ref _mc150[25], ((V)(120D)), Lit(ref _sh[24], _ln[24], ((V)(0D))), ((V)("io"))), "wait", ref _mc150[26], ((V)(250D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_149, "to", ref _mc150[27], ((V)(380D)), Lit(ref _sh[30], _ln[30], ((V)(0.55)), ((V)(0.3)), ((V)(0D))), ((V)("io"))), "to", ref _mc150[28], ((V)(200D)), Lit(ref _sh[29], _ln[29], ((V)((-0.9)))), ((V)("o"))), "wait", ref _mc150[29], ((V)(220D))), "to", ref _mc150[30], ((V)(260D)), Lit(ref _sh[28], _ln[28], ((V)(0.9))), ((V)("io"))), "wait", ref _mc150[31], ((V)(220D))), "to", ref _mc150[32], ((V)(160D)), Lit(ref _sh[27], _ln[27], ((V)(0D))), ((V)("io")));
Call(popOut_29, V.Undef, t_149, Lit(ref _sh[31], _ln[31], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D))));
return InvokeC(InvokeC(t_149, "rest", ref _mc150[33], ((V)(420D))), "done", ref _mc150[34]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Eyes pop and she snaps into her shell, it trembles, she peeks out with darting eyes, then pops back out relieved."))), Arr(Call(Fn((V _arrowThis157, int _argc151, V _a153, V _a154, V _a155, V _a156, V[] _rest152) => {
MC[] _mc159 = _mc;
V t_158 = default;
t_158 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_158, "to", ref _mc159[35], ((V)(150D)), Lit(ref _sh[33], _ln[33], ((V)((-0.04))), ((V)(0.3))), ((V)("o"))), "to", ref _mc159[36], ((V)(320D)), Lit(ref _sh[32], _ln[32], ((V)(0.3)), ((V)(0.85)), ((V)(0.9)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc159[37], ((V)(300D)));
InvokeC(InvokeC(InvokeC(t_158, "to", ref _mc159[38], ((V)(140D)), Lit(ref _sh[35], _ln[35], ((V)(0D)), ((V)(1.5)), ((V)((-0.14))), ((V)(0D)), ((V)(1D)), ((V)(0.4)), ((V)(50D)), ((V)(50D))), ((V)("o"))), "e", ref _mc159[39], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(3D))), "to", ref _mc159[40], ((V)(200D)), Lit(ref _sh[34], _ln[34], ((V)(0.6)), ((V)(0.06)), ((V)(10D)), ((V)(10D))), ((V)("io")));
Call(jelly_23, V.Undef, t_158, ((V)(0.5)), ((V)(3D)), ((V)(300D)), ((V)("nk")));
InvokeC(t_158, "to", ref _mc159[41], ((V)(200D)), Lit(ref _sh[36], _ln[36], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_158);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, she pulls into her shell; let go and her neck boings out and wobbles."))), Arr(Call(Fn((V _arrowThis166, int _argc160, V _a162, V _a163, V _a164, V _a165, V[] _rest161) => {
MC[] _mc168 = _mc;
V t_167 = default;
t_167 = Call(TL_17, V.Undef);
InvokeC(t_167, "to", ref _mc168[42], ((V)(500D)), Lit(ref _sh[37], _ln[37], ((V)(1.25)), ((V)(0.2)), ((V)(1D)), ((V)(1D)), ((V)((-18D))), ((V)((-18D))), ((V)(1D)), ((V)(1D))), ((V)("io")));
InvokeC(Invoke(t_167, "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[38], _ln[38], ((V)((-0.03))), ((V)(0.4))), Lit(ref _sh[39], _ln[39], ((V)(0.02)), ((V)(0D))), ((V)("io"))), "e", ref _mc168[43], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_167, "to", ref _mc168[44], ((V)(420D)), Lit(ref _sh[44], _ln[44], ((V)(0.05)), ((V)(0.4))), ((V)("io"))), "to", ref _mc168[45], ((V)(250D)), Lit(ref _sh[43], _ln[43], ((V)(0.4))), ((V)("io"))), "to", ref _mc168[46], ((V)(140D)), Lit(ref _sh[42], _ln[42], ((V)(1D))), ((V)("i"))), "to", ref _mc168[47], ((V)(300D)), Lit(ref _sh[41], _ln[41], ((V)(0D)), ((V)(1D))), ((V)("io"))), "to", ref _mc168[48], ((V)(400D)), Lit(ref _sh[40], _ln[40], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_167, "wait", ref _mc168[49], ((V)(300D))), "rest", ref _mc168[50], ((V)(450D))), "done", ref _mc168[51]);
return default;
}, 0, "", true), V.Undef), ((V)("Sunbathe")), ((V)("Stretches her neck out to the sun with her flippers spread and eyes shut, two slow happy breaths, a slow turtle blink."))), Lit(ref _sh[45], _ln[45], ((V)(0.55)), ((V)(0.06))), Lit(ref _sh[47], _ln[47], ((V)(1100D)), Lit(ref _sh[46], _ln[46], Arr(Arr(((V)(0D)), ((V)(0.55))), Arr(((V)(140D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(1.3)), ((V)("o"))), Arr(((V)(420D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(650D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(270D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(40D)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(40D)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("bubble")), ((V)("head")), ((V)(3D))))), Call(Fn((V _arrowThis175, int _argc169, V _a171, V _a172, V _a173, V _a174, V[] _rest170) => {
MC[] _mc177 = _mc;
V t_176 = default;
t_176 = Call(TL_17, V.Undef);
InvokeC(t_176, "to", ref _mc177[52], ((V)(320D)), Lit(ref _sh[48], _ln[48], ((V)(0.55))), ((V)("io")));
Call(look_20, V.Undef, t_176, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[49], _ln[49], ((V)(0.7))));
InvokeC(t_176, "wait", ref _mc177[53], ((V)(700D)));
Call(look_20, V.Undef, t_176, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[50], _ln[50], ((V)(0.7)), ((V)(210D)), ((V)(250D))));
InvokeC(t_176, "wait", ref _mc177[54], ((V)(700D)));
Call(look_20, V.Undef, t_176, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[51], _ln[51], ((V)(0.7))));
return InvokeC(InvokeC(InvokeC(t_176, "to", ref _mc177[55], ((V)(320D)), Lit(ref _sh[53], _ln[53], ((V)(0D))), ((V)("io"))), "rest", ref _mc177[56], ((V)(300D))), "done", ref _mc177[57], Lit(ref _sh[52], _ln[52], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[90], _ln[90], Arr(Call(Fn((V _arrowThis184, int _argc178, V _a180, V _a181, V _a182, V _a183, V[] _rest179) => {
MC[] _mc186 = _mc;
V t_185 = default;
t_185 = Call(TL_17, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)(1.05)));
InvokeC(InvokeC(t_185, "to", ref _mc186[58], ((V)(160D)), Lit(ref _sh[57], _ln[57], ((V)((-0.4)))), ((V)("o"))), "to", ref _mc186[59], ((V)(300D)), Lit(ref _sh[56], _ln[56], ((V)(0.9)), ((V)(0.12))), ((V)("o")));
{
double i_187 = 0;
i_187 = 0D;
while (true) {
if (!((i_187 < 3D))) break;
InvokeC(InvokeC(t_185, "to", ref _mc186[60], ((V)(200D)), Lit(ref _sh[59], _ln[59], ((V)(75D)), ((V)(75D)), ((V)(1.2)), ((V)((-0.03))), ((V)(14D))), ((V)("o"))), "to", ref _mc186[61], ((V)(240D)), Lit(ref _sh[58], _ln[58], ((V)(5D)), ((V)(5D)), ((V)(0D)), ((V)(0.02)), ((V)((-14D)))), ((V)("io")));
i_187++;
}
}
InvokeC(t_185, "e", ref _mc186[62], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(3D)));
InvokeC(t_185, "to", ref _mc186[63], ((V)(260D)), Lit(ref _sh[60], _ln[60], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_19, V.Undef, t_185, Lit(ref _sh[61], _ln[61], ((V)(3D)), ((V)(160D)), ((V)(200D)), ((V)(0.1)), ((V)(0D))));
return Call(loopN_26, V.Undef, InvokeC(t_185, "rest", ref _mc186[64], ((V)(320D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Lifts its head with a big smile, flaps both front flippers three times like a swim stroke (bubbles!), then a little hop."))), Arr(Call(Fn((V _arrowThis195, int _argc189, V _a191, V _a192, V _a193, V _a194, V[] _rest190) => {
MC[] _mc197 = _mc;
V t_196 = default;
t_196 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_196, "wait", ref _mc197[65], ((V)(150D))), "to", ref _mc197[66], ((V)(80D)), Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(0.8)), ((V)(95D)), ((V)(95D)), ((V)(2.5)), ((V)((-0.08)))), ((V)("o"))), "e", ref _mc197[67], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D)));
InvokeC(InvokeC(t_196, "to", ref _mc197[68], ((V)(180D)), Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(0.08)), ((V)((-0.3))), ((V)(40D)), ((V)(40D))), ((V)("i"))), "to", ref _mc197[69], ((V)(200D)), Lit(ref _sh[63], _ln[63], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_196, "to", ref _mc197[70], ((V)(260D)), Lit(ref _sh[67], _ln[67], ((V)((-0.9)))), ((V)("io"))), "wait", ref _mc197[71], ((V)(200D))), "to", ref _mc197[72], ((V)(300D)), Lit(ref _sh[66], _ln[66], ((V)(0.9))), ((V)("io"))), "wait", ref _mc197[73], ((V)(200D))), "to", ref _mc197[74], ((V)(220D)), Lit(ref _sh[65], _ln[65], ((V)(0D)), ((V)(0.3))), ((V)("io")));
InvokeC(t_196, "to", ref _mc197[75], ((V)(320D)), Lit(ref _sh[68], _ln[68], ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_196, "rest", ref _mc197[76], ((V)(420D))), "done", ref _mc197[77]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Eyes pop and both flippers fly up, it plops back down with its neck tucked, looks left and right, then relaxes with a smile."))), Arr(Call(Fn((V _arrowThis204, int _argc198, V _a200, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc206 = _mc;
V t_205 = default;
t_205 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_205, "to", ref _mc206[78], ((V)(150D)), Lit(ref _sh[70], _ln[70], ((V)((-0.04))), ((V)(0.2))), ((V)("o"))), "to", ref _mc206[79], ((V)(320D)), Lit(ref _sh[69], _ln[69], ((V)(0.3)), ((V)((-25D))), ((V)((-25D))), ((V)(3D)), ((V)(3D)), ((V)((-0.4))), ((V)(0.9)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc206[80], ((V)(300D)));
InvokeC(InvokeC(InvokeC(t_205, "to", ref _mc206[81], ((V)(140D)), Lit(ref _sh[72], _ln[72], ((V)((-0.14))), ((V)(1D)), ((V)(70D)), ((V)(70D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc206[82], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(3D))), "to", ref _mc206[83], ((V)(200D)), Lit(ref _sh[71], _ln[71], ((V)(0.06)), ((V)(0.4)), ((V)(10D)), ((V)(10D))), ((V)("io")));
Call(jelly_23, V.Undef, t_205, ((V)(0.5)), ((V)(3D)), ((V)(300D)), ((V)("nk")));
InvokeC(t_205, "to", ref _mc206[84], ((V)(200D)), Lit(ref _sh[73], _ln[73], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_205);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed flat with its flippers splayed out; let go and it boings up with both flippers raised, its neck wobbling."))), Arr(Call(Fn((V _arrowThis213, int _argc207, V _a209, V _a210, V _a211, V _a212, V[] _rest208) => {
MC[] _mc215 = _mc;
V t_214 = default;
t_214 = Call(TL_17, V.Undef);
InvokeC(t_214, "to", ref _mc215[85], ((V)(500D)), Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(1D)), ((V)(0.5)), ((V)(0.06))), ((V)("io")));
{
double i_216 = 0;
i_216 = 0D;
while (true) {
if (!((i_216 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_214, "to", ref _mc215[86], ((V)(520D)), Lit(ref _sh[76], _ln[76], ((V)(60D)), ((V)(60D)), ((V)(2D)), ((V)(2D)), ((V)(0.8)), ((V)((NumTruthy((i_216 % 2D)) ? 2D : (-2D))))), ((V)("io"))), "to", ref _mc215[87], ((V)(620D)), Lit(ref _sh[75], _ln[75], ((V)((-10D))), ((V)((-10D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc215[88], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(1D)));
i_216++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_214, "to", ref _mc215[89], ((V)(300D)), Lit(ref _sh[80], _ln[80], ((V)(0.4))), ((V)("io"))), "to", ref _mc215[90], ((V)(140D)), Lit(ref _sh[79], _ln[79], ((V)(1D))), ((V)("i"))), "to", ref _mc215[91], ((V)(300D)), Lit(ref _sh[78], _ln[78], ((V)(0D)), ((V)(1D))), ((V)("io"))), "to", ref _mc215[92], ((V)(400D)), Lit(ref _sh[77], _ln[77], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_214, "wait", ref _mc215[93], ((V)(300D))), "rest", ref _mc215[94], ((V)(450D))), "done", ref _mc215[95]);
return default;
}, 0, "", true), V.Undef), ((V)("Sea Dream")), ((V)("Closes its eyes and dreams of the sea: three slow swimming strokes with its big flippers, bubbles rising, a slow blink."))), Lit(ref _sh[81], _ln[81], ((V)(0.1)), ((V)((-12D))), ((V)((-12D)))), Lit(ref _sh[83], _ln[83], ((V)(1000D)), Lit(ref _sh[82], _ln[82], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(1D)), ((V)("o"))), Arr(((V)(420D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(270D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(60D)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(60D)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("bubble")), ((V)("head")), ((V)(3D))))), Call(Fn((V _arrowThis224, int _argc218, V _a220, V _a221, V _a222, V _a223, V[] _rest219) => {
MC[] _mc226 = _mc;
V t_225 = default;
t_225 = Call(TL_17, V.Undef);
InvokeC(t_225, "to", ref _mc226[96], ((V)(320D)), Lit(ref _sh[84], _ln[84], ((V)(0.5))), ((V)("io")));
Call(look_20, V.Undef, t_225, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[85], _ln[85], ((V)(0.7))));
InvokeC(t_225, "wait", ref _mc226[97], ((V)(700D)));
Call(look_20, V.Undef, t_225, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[86], _ln[86], ((V)(0.7)), ((V)(210D)), ((V)(250D))));
InvokeC(t_225, "wait", ref _mc226[98], ((V)(700D)));
Call(look_20, V.Undef, t_225, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[87], _ln[87], ((V)(0.7))));
return InvokeC(InvokeC(InvokeC(t_225, "to", ref _mc226[99], ((V)(320D)), Lit(ref _sh[89], _ln[89], ((V)(0D))), ((V)("io"))), "rest", ref _mc226[100], ((V)(300D))), "done", ref _mc226[101], Lit(ref _sh[88], _ln[88], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)));
DANCES_33 = Lit(ref _sh[139], _ln[139], Arr(Call(Fn((V _arrowThis233, int _argc227, V _a229, V _a230, V _a231, V _a232, V[] _rest228) => {
MC[] _mc244 = _mc;
IC[] _ic245 = _ic;
V t_234 = default;
double d_235 = 0;
double V_236 = 0;
V s0_237 = default;
double END_238 = 0;
double RUN_239 = 0;
double TOT_240 = 0;
double nW_241 = 0;
V sk_242 = default;
V sk2_243 = default;
t_234 = Call(TL_17, V.Undef, Lit(ref _sh[92], _ln[92], ((V)(0.9)), ((V)(1D))));
d_235 = 1D;
InvokeC(InvokeC(t_234, "to", ref _mc244[102], ((V)(220D)), Lit(ref _sh[94], _ln[94], ((V)(0.9)), ((V)((-0.04))), ((V)(0.6))), ((V)("o"))), "to", ref _mc244[103], ((V)(160D)), Lit(ref _sh[93], _ln[93], ((V)(0.6)), ((V)((-0.08))), ((V)(0.03))), ((V)("io")));
Call(duck_28, V.Undef, t_234, Lit(ref _sh[95], _ln[95], ((V)(1D)), ((V)(0D))));
InvokeC(t_234, "e", ref _mc244[104], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(3D)));
InvokeC(t_234, "wait", ref _mc244[105], ((V)(140D)));
InvokeC(t_234, "to", ref _mc244[106], ((V)(75D)), Lit(ref _sh[96], _ln[96], ((V)((1.5 * d_235))), ((V)((0.4 * d_235))), ((V)(0.03))), ((V)("io")));
InvokeC(t_234, "to", ref _mc244[107], ((V)(155D)), Lit(ref _sh[97], _ln[97], ((V)(0.14)), ((V)(((-32D) * d_235))), ((V)(((-0.12) * d_235))), ((V)(((-3D) * d_235))), ((V)(((-1D) * d_235))), ((V)((14D * d_235)))), ((V)("o")));
InvokeC(t_234, "to", ref _mc244[108], ((V)(100D)), Lit(ref _sh[98], _ln[98], ((V)(0.16)), ((V)(((-36D) * d_235)))), ((V)("io")));
V_236 = 1980D;
s0_237 = GetC(t_234, "t", ref _ic245[15]);
END_238 = (59D * 360D);
RUN_239 = Round(((((END_238 + 18D) - 40D) / V_236) * 1000D));
TOT_240 = ((50D + RUN_239) + 200D);
InvokeC(InvokeC(InvokeC(t_234, "to", ref _mc244[109], ((V)(50D)), Lit(ref _sh[101], _ln[101], ((V)(0.5)), ((V)((-0.1))), ((V)(0D)), ((V)((4D * d_235))), ((V)((0.6 * d_235)))), ((V)("l"))), "to", ref _mc244[110], ((V)(110D)), Lit(ref _sh[100], _ln[100], ((V)(0.08)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc244[111], ((V)(160D)), Lit(ref _sh[99], _ln[99], ((V)(0.04))), ((V)("io")));
InvokeC(InvokeC(t_234, "at", ref _mc244[112], s0_237), "e", ref _mc244[113], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D)));
InvokeC(t_234, "at", ref _mc244[114], Add(s0_237, ((V)(250D))));
nW_241 = System.Math.Floor(((TOT_240 - 750D) / 400D));
{
double i_246 = 0;
i_246 = 0D;
while (true) {
if (!((i_246 < nW_241))) break;
double g_248 = 0;
double w_249 = 0;
g_248 = (Min(1D, (i_246 / 3D)) * ((i_246 > (nW_241 - 4D)) ? ((nW_241 - i_246) / 4D) : 1D));
w_249 = (2D + (4D * g_248));
InvokeC(InvokeC(t_234, "to", ref _mc244[115], ((V)(200D)), Lit(ref _sh[103], _ln[103], ((V)(w_249)), ((V)((w_249 * 0.5)))), ((V)("io"))), "to", ref _mc244[116], ((V)(200D)), Lit(ref _sh[102], _ln[102], ((V)((-w_249))), ((V)(((-w_249) * 0.5)))), ((V)("io")));
i_246++;
}
}
InvokeC(t_234, "to", ref _mc244[117], ((V)(300D)), Lit(ref _sh[104], _ln[104], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Arr(((V)(3200D)), ((V)(8200D))), "forEach", ref _mc244[119], Fn((V _arrowThis257, int _argc250, V h_256, V _a253, V _a254, V _a255, V[] _rest251) => {
MC[] _mc258 = _mc;
InvokeC(t_234, "at", ref _mc258[118], Add(s0_237, h_256));
Call(jump_19, V.Undef, t_234, Lit(ref _sh[105], _ln[105], ((V)(5D)), ((V)(140D)), ((V)(220D)), ((V)(0.1)), ((V)(0D)), Arr(Arr(((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(3D))))));
return default;
}, 1, "", true));
{
double k_259 = 0;
k_259 = 0D;
while (true) {
if (!(((k_259 * 400D) < (TOT_240 - 300D)))) break;
InvokeC(InvokeC(t_234, "at", ref _mc244[120], Add(Add(s0_237, ((V)(250D))), ((V)((k_259 * 400D))))), "e", ref _mc244[121], ((V)("emit")), ((V)((NumTruthy((k_259 % 2D)) ? "spark" : "dust"))), ((V)("body")), ((V)((NumTruthy((k_259 % 2D)) ? 2D : 1D))));
k_259++;
}
}
InvokeC(InvokeC(t_234, "at", ref _mc244[122], Add(Add(s0_237, ((V)(50D))), ((V)(RUN_239)))), "to", ref _mc244[123], ((V)(200D)), Lit(ref _sh[106], _ln[106], ((V)(0D)), ((V)(0.12))), ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_234, "at", ref _mc244[124], s0_237), "to", ref _mc244[125], ((V)(50D)), Lit(ref _sh[110], _ln[110], ((V)((40D * d_235)))), ((V)("l"))), "to", ref _mc244[126], ((V)(RUN_239)), Lit(ref _sh[109], _ln[109], ((V)(((END_238 + 18D) * d_235)))), ((V)("l"))), "to", ref _mc244[127], ((V)(200D)), Lit(ref _sh[108], _ln[108], ((V)((END_238 * d_235)))), ((V)("o"))), "to", ref _mc244[128], ((V)(1D)), Lit(ref _sh[107], _ln[107], ((V)(0D))), ((V)("l")));
InvokeC(t_234, "at", ref _mc244[129], Add(Add(s0_237, ((V)(TOT_240))), ((V)(60D))));
Call(popOut_29, V.Undef, t_234, Lit(ref _sh[111], _ln[111], ((V)(1D)), ((V)(0.4)), ((V)(0D)), ((V)(0.4)), ((V)(0.4))));
InvokeC(InvokeC(t_234, "at", ref _mc244[130], Add(Add(s0_237, ((V)(TOT_240))), ((V)(120D)))), "to", ref _mc244[131], ((V)(320D)), Lit(ref _sh[112], _ln[112], ((V)(1D))), ((V)("o")));
InvokeC(Invoke(t_234, "osc", ((V)(1500D)), ((V)(3D)), Lit(ref _sh[114], _ln[114], ((V)(10D)), ((V)(3.5)), ((V)(0.6)), ((V)(1.2)), ((V)(0.12))), Lit(ref _sh[115], _ln[115], ((V)((-10D))), ((V)((-3.5))), ((V)(0.15)), ((V)((-1.2))), ((V)((-0.12)))), ((V)("io"))), "to", ref _mc244[132], ((V)(220D)), Lit(ref _sh[113], _ln[113], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io")));
sk_242 = GetC(t_234, "t", ref _ic245[16]);
Call(shake_21, V.Undef, t_234, Lit(ref _sh[116], _ln[116], ((V)(115D)), Arr(((V)(0.7)), ((V)(1D)), ((V)(0.55)), ((V)(0.2))), ((V)(0.3)), ((V)(5D)), ((V)(0D)), ((V)(0.05))));
sk2_243 = GetC(t_234, "t", ref _ic245[17]);
InvokeC(InvokeC(InvokeC(t_234, "at", ref _mc244[133], Add(sk_242, ((V)(150D)))), "to", ref _mc244[134], ((V)((ToNum(sk2_243) - ToNum(sk_242)))), Lit(ref _sh[117], _ln[117], ((V)(0D))), ((V)("io"))), "at", ref _mc244[135], sk2_243);
InvokeC(t_234, "to", ref _mc244[136], ((V)(220D)), Lit(ref _sh[118], _ln[118], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.45))), ((V)("io")));
InvokeC(t_234, "wait", ref _mc244[137], ((V)(200D)));
return InvokeC(InvokeC(t_234, "rest", ref _mc244[138], ((V)(260D))), "loop", ref _mc244[139], Lit(ref _sh[119], _ln[119], ((V)(0.6)), ((V)(1D))));
return default;
}, 0, "", true), V.Undef), ((V)("Shell Spin")), ((V)("Ducks into her shell, then gets ready like a pirouette (the shell coils the other way and holds), whips round with a blur - and keeps spinning super fast (5.5 turns a second) for over 10 seconds like a spinning top (two hops along the way), lands facing you, pops out dizzy and cross-eyed with cartoon stars circling over her head, shakes it off - and goes again, until you stop her."))), Arr(Call(Fn((V _arrowThis267, int _argc261, V _a263, V _a264, V _a265, V _a266, V[] _rest262) => {
MC[] _mc281 = _mc;
V t_268 = default;
V stroke2_269 = default;
t_268 = Call(TL_17, V.Undef, Lit(ref _sh[120], _ln[120], ((V)(0.9)), ((V)(1D))));
stroke2_269 = Fn((V _arrowThis279, int _argc270, V dur_276, V x_277, V tl_278, V _a275, V[] _rest271) => {
MC[] _mc280 = _mc;
return InvokeC(InvokeC(t_268, "to", ref _mc280[140], ((V)((ToNum(dur_276) * 0.45))), Lit(ref _sh[122], _ln[122], ((V)(85D)), ((V)(85D)), ((V)(2D)), ((V)(2D)), ((V)(1.4)), x_277, tl_278, ((V)(0.6))), ((V)("o"))), "to", ref _mc280[141], ((V)((ToNum(dur_276) * 0.55))), Lit(ref _sh[121], _ln[121], ((V)((-8D))), ((V)((-8D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io")));
}, 3, "", true);
InvokeC(InvokeC(t_268, "to", ref _mc281[142], ((V)(300D)), Lit(ref _sh[123], _ln[123], ((V)(0.7)), ((V)(0.08))), ((V)("io"))), "e", ref _mc281[143], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D)));
Call(stroke2_269, V.Undef, ((V)(900D)), ((V)((-4D))), ((V)((-4D))));
Call(stroke2_269, V.Undef, ((V)(900D)), ((V)((-7D))), ((V)((-5D))));
InvokeC(t_268, "e", ref _mc281[144], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D)));
Call(stroke2_269, V.Undef, ((V)(900D)), ((V)(4D)), ((V)(4D)));
Call(stroke2_269, V.Undef, ((V)(900D)), ((V)(7D)), ((V)(5D)));
InvokeC(t_268, "e", ref _mc281[145], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D)));
InvokeC(InvokeC(InvokeC(t_268, "to", ref _mc281[146], ((V)(500D)), Lit(ref _sh[126], _ln[126], ((V)(0D)), ((V)((-14D))), ((V)((-4D))), ((V)(90D)), ((V)((-10D)))), ((V)("io"))), "to", ref _mc281[147], ((V)(700D)), Lit(ref _sh[125], _ln[125], ((V)(14D)), ((V)(4D)), ((V)((-10D))), ((V)(90D))), ((V)("io"))), "to", ref _mc281[148], ((V)(500D)), Lit(ref _sh[124], _ln[124], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_282 = 0;
i_282 = 0D;
while (true) {
if (!((i_282 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_268, "to", ref _mc281[149], ((V)(220D)), Lit(ref _sh[130], _ln[130], ((V)(100D)), ((V)(0.2))), ((V)("o"))), "to", ref _mc281[150], ((V)(220D)), Lit(ref _sh[129], _ln[129], ((V)(60D))), ((V)("io"))), "to", ref _mc281[151], ((V)(220D)), Lit(ref _sh[128], _ln[128], ((V)(100D))), ((V)("io"))), "to", ref _mc281[152], ((V)(240D)), Lit(ref _sh[127], _ln[127], ((V)(0D)), ((V)(0D))), ((V)("io")));
i_282++;
}
}
InvokeC(t_268, "to", ref _mc281[153], ((V)(700D)), Lit(ref _sh[131], _ln[131], ((V)(90D)), ((V)(0.8))), ((V)("io")));
Call(stroke2_269, V.Undef, ((V)(800D)), ((V)(0D)), ((V)(0D)));
Call(stroke2_269, V.Undef, ((V)(800D)), ((V)(0D)), ((V)(0D)));
InvokeC(t_268, "to", ref _mc281[154], ((V)(700D)), Lit(ref _sh[132], _ln[132], ((V)(0D)), ((V)(0.4))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_268, "to", ref _mc281[155], ((V)(1400D)), Lit(ref _sh[134], _ln[134], ((V)(360D)), ((V)(50D)), ((V)(50D)), ((V)(3D)), ((V)(3D)), ((V)(2D)), ((V)(0.9))), ((V)("io"))), "e", ref _mc281[156], ((V)("emit")), ((V)("bubble")), ((V)("body")), ((V)(4D))), "to", ref _mc281[157], ((V)(1D)), Lit(ref _sh[133], _ln[133], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_268, "to", ref _mc281[158], ((V)(400D)), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io"))), "to", ref _mc281[159], ((V)(200D)), Lit(ref _sh[136], _ln[136], ((V)(1D))), ((V)("o"))), "wait", ref _mc281[160], ((V)(250D))), "to", ref _mc281[161], ((V)(200D)), Lit(ref _sh[135], _ln[135], ((V)(0D))), ((V)("io"))), "e", ref _mc281[162], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return InvokeC(InvokeC(t_268, "rest", ref _mc281[163], ((V)(400D))), "loop", ref _mc281[164], Lit(ref _sh[138], _ln[138], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Ocean Glide")), ((V)("Swims on the spot: gliding strokes to the left and right with its big flippers, a slow graceful roll, waves a flipper at you, turns to show its side as it swims past, a dreamy full turn on the current, bubbles all along, then a wink."))));
InvokeC(KEYS_8, "forEach", ref _mc45[165], Fn((V _arrowThis291, int _argc284, V k_290, V _a287, V _a288, V _a289, V[] _rest285) => {
IC[] _ic292 = _ic;
SetC(GetK(MOVES_32, k_290), "dance", GetK(DANCES_33, k_290), ref _ic292[18]);
return default;
}, 1, "", true));
Call(install_25, V.Undef, MOVES_32, CARDS_31);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_321 => Fn((V _self293, int _argc294, V _a296, V _a297, V _a298, V _a299, V[] _rest295) => {
IC[] _ic320 = _ic;
V R_300 = default;
V S_301 = default;
V o_302 = default;
V jump_303 = default;
V shake_304 = default;
V jelly_305 = default;
V see_306 = default;
V unsee_307 = default;
V giggle_308 = default;
V sniff_309 = default;
V lick_310 = default;
V leanIn_311 = default;
V para_312 = default;
V build_313 = default;
V duck_314 = default;
V popOut_315 = default;
V tasteHeart_316 = default;
V BODY_317 = default;
V RE_318 = default;
V TXT_319 = default;
if (_self293.IsNullish) _self293 = GlobalV;
R_300 = GetC(GV("window", ref _ic320[19]), "RiveRig", ref _ic320[20]);
if ((((!(Truthy(R_300)) || !(Truthy(GetC(R_300, "POKELIB", ref _ic320[21])))) || !(Truthy(GetC(R_300, "oceanV", ref _ic320[22])))) || !(Truthy(GetC(GetC(R_300, "STATES", ref _ic320[23]), "poke_head", ref _ic320[24]))))) {
Call(GV("setTimeout", ref _ic320[25]), V.Undef, boot_321.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_300, "oceanPokeV", ref _ic320[26]))) {
return default;
}
SetC(R_300, "oceanPokeV", ((V)(1D)), ref _ic320[27]);
{ V _t322 = GetC(R_300, "PETLIB", ref _ic320[28]);
if (_t322.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t322));
{ V _t323 = Get(_t322, "S");
S_301 = _t323; }
{ V _t324 = Get(_t322, "o");
o_302 = _t324; }
{ V _t325 = Get(_t322, "jump");
jump_303 = _t325; }
{ V _t326 = Get(_t322, "shake");
shake_304 = _t326; }
{ V _t327 = Get(_t322, "jelly");
jelly_305 = _t327; } }
{ V _t328 = GetC(R_300, "POKELIB", ref _ic320[29]);
if (_t328.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t328));
{ V _t329 = Get(_t328, "see");
see_306 = _t329; }
{ V _t330 = Get(_t328, "unsee");
unsee_307 = _t330; }
{ V _t331 = Get(_t328, "giggle");
giggle_308 = _t331; }
{ V _t332 = Get(_t328, "sniff");
sniff_309 = _t332; }
{ V _t333 = Get(_t328, "lick");
lick_310 = _t333; }
{ V _t334 = Get(_t328, "leanIn");
leanIn_311 = _t334; }
{ V _t335 = Get(_t328, "para");
para_312 = _t335; }
{ V _t336 = Get(_t328, "build");
build_313 = _t336; } }
duck_314 = Fn((V _arrowThis345, int _argc337, V t_343, V a_344, V _a341, V _a342, V[] _rest338) => {
MC[] _mc346 = _mc;
return InvokeC(InvokeC(InvokeC(t_343, "to", ref _mc346[166], ((V)(110D)), Lit(ref _sh[142], _ln[142], ((V)(0.3)), ((V)(0.6))), ((V)("o"))), "to", ref _mc346[167], ((V)(120D)), Lit(ref _sh[141], _ln[141], (a_344.IsNullish ? ((V)(1D)) : a_344), ((V)(0.12)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc346[168], ((V)(150D)), Lit(ref _sh[140], _ln[140], ((V)(0.05))), ((V)("io")));
}, 2, "", true);
popOut_315 = Fn((V _arrowThis354, int _argc347, V t_353, V _a350, V _a351, V _a352, V[] _rest348) => {
MC[] _mc355 = _mc;
return InvokeC(InvokeC(InvokeC(t_353, "to", ref _mc355[169], ((V)(160D)), Lit(ref _sh[145], _ln[145], ((V)(0D)), ((V)(1D)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc355[170], ((V)(220D)), Lit(ref _sh[144], _ln[144], ((V)(0.2)), ((V)(0.03))), ((V)("io"))), "to", ref _mc355[171], ((V)(220D)), Lit(ref _sh[143], _ln[143], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
tasteHeart_316 = Fn((V _arrowThis363, int _argc356, V t_362, V _a359, V _a360, V _a361, V[] _rest357) => {
MC[] _mc364 = _mc;
Call(lick_310, V.Undef, t_362, ((V)(2D)));
return InvokeC(InvokeC(InvokeC(InvokeC(t_362, "to", ref _mc364[172], ((V)(220D)), Lit(ref _sh[147], _ln[147], ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc364[173], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc364[174], ((V)(320D))), "to", ref _mc364[175], ((V)(220D)), Lit(ref _sh[146], _ln[146], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true);
BODY_317 = Lit(ref _sh[152], _ln[152], Lit(ref _sh[149], _ln[149], ((V)(0D)), ((V)(1D)), ((V)(1D)), Arr(((V)(33D)), ((V)(37D))), Lit(ref _sh[148], _ln[148], ((V)("shell top")), ((V)("Head")), ((V)("Nose")), ((V)("Belly shell")), ((V)("shell")), ((V)("flipper")), ((V)("Little tail")))), Lit(ref _sh[151], _ln[151], ((V)(0D)), ((V)(1D)), ((V)(1D)), Arr(((V)(33D)), ((V)(37D))), Lit(ref _sh[150], _ln[150], ((V)("shell top")), ((V)("Head")), ((V)("Nose")), ((V)("Belly shell")), ((V)("shell")), ((V)("flipper")), ((V)("Little tail")))));
RE_318 = Lit(ref _sh[190], _ln[190], Lit(ref _sh[170], _ln[170], Fn((V _arrowThis373, int _argc365, V t_371, V s_372, V _a369, V _a370, V[] _rest366) => {
MC[] _mc374 = _mc;
Call(duck_314, V.Undef, t_371);
InvokeC(InvokeC(InvokeC(t_371, "wait", ref _mc374[176], ((V)(500D))), "to", ref _mc374[177], ((V)(300D)), Lit(ref _sh[153], _ln[153], ((V)(0.55)), ((V)(0D)), ((V)((-0.6)))), ((V)("io"))), "wait", ref _mc374[178], ((V)(300D)));
Call(popOut_315, V.Undef, t_371);
Call(giggle_308, V.Undef, t_371, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis383, int _argc375, V t_381, V s_382, V _a379, V _a380, V[] _rest376) => {
MC[] _mc385 = _mc;
IC[] _ic386 = _ic;
V k_384 = default;
k_384 = Call(S_301, V.Undef, s_382);
InvokeC(InvokeC(InvokeC(t_381, "to", ref _mc385[179], ((V)(80D)), Lit(ref _sh[156], _ln[156], ((V)((ToNum(s_382) * 4D))), ((V)(0.05))), ((V)("o"))), "to", ref _mc385[180], ((V)(260D)), Lit(ref _sh[155], _ln[155], ((V)(((-ToNum(s_382)) * 2D))), ((V)(0D))), ((V)("io"))), "to", ref _mc385[181], ((V)(200D)), Lit(ref _sh[154], _ln[154], ((V)(0D))), ((V)("io")));
Call(see_306, V.Undef, t_381, ((V)("ear")), s_382, ((V)(250D)));
InvokeC(Invoke(InvokeC(t_381, "to", ref _mc385[182], ((V)(260D)), NewObj(2).PutK(GetC(k_384, "arm", ref _ic386[33]), ((V)(70D))).Put("nk", ((V)(0.3))).V, ((V)("io"))), "osc", ((V)(420D)), ((V)(2D)), NewObj(1).PutK(GetC(k_384, "arm", ref _ic386[31]), ((V)(85D))).V, NewObj(1).PutK(GetC(k_384, "arm", ref _ic386[32]), ((V)(65D))).V, ((V)("io"))), "to", ref _mc385[183], ((V)(260D)), NewObj(1).PutK(GetC(k_384, "arm", ref _ic386[30]), ((V)(0D))).V, ((V)("io")));
Call(unsee_307, V.Undef, t_381);
Call(giggle_308, V.Undef, t_381, ((V)(1D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis395, int _argc387, V t_393, V s_394, V _a391, V _a392, V[] _rest388) => {
MC[] _mc396 = _mc;
InvokeC(t_393, "to", ref _mc396[184], ((V)(250D)), Lit(ref _sh[157], _ln[157], ((V)(0.7)), ((V)(0D))), ((V)("io")));
Call(sniff_309, V.Undef, t_393, ((V)(2D)));
Call(tasteHeart_316, V.Undef, t_393);
InvokeC(t_393, "to", ref _mc396[185], ((V)(250D)), Lit(ref _sh[158], _ln[158], ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis405, int _argc397, V t_403, V s_404, V _a401, V _a402, V[] _rest398) => {
MC[] _mc408 = _mc;
IC[] _ic407 = _ic;
V k_406 = default;
k_406 = Call(S_301, V.Undef, s_404);
InvokeC(InvokeC(InvokeC(InvokeC(t_403, "e", ref _mc408[186], ((V)("blink2"))), "to", ref _mc408[187], ((V)(200D)), NewObj(2).PutK(GetC(k_406, "wink", ref _ic407[35]), ((V)(1D))).Put("nk", ((V)((-0.3)))).V, ((V)("io"))), "wait", ref _mc408[188], ((V)(250D))), "to", ref _mc408[189], ((V)(220D)), NewObj(2).PutK(GetC(k_406, "wink", ref _ic407[34]), ((V)(0D))).Put("nk", ((V)(0D))).V, ((V)("io")));
Call(shake_304, V.Undef, t_403, Lit(ref _sh[159], _ln[159], ((V)(110D)), Arr(((V)(0.5)), ((V)(0.8)), ((V)(0.4))), ((V)(0.22)), ((V)(3D)), ((V)(0D))));
return default;
}, 2, "eye", true), Fn((V _arrowThis417, int _argc409, V t_415, V s_416, V _a413, V _a414, V[] _rest410) => {
Call(leanIn_311, V.Undef, t_415, s_416);
return default;
}, 2, "cheek", true), Fn((V _arrowThis426, int _argc418, V t_424, V s_425, V _a422, V _a423, V[] _rest419) => {
MC[] _mc428 = _mc;
IC[] _ic429 = _ic;
V a_427 = default;
InvokeC(t_424, "to", ref _mc428[190], ((V)(220D)), Lit(ref _sh[160], _ln[160], ((V)(1D)), ((V)(1D)), ((V)(0.4))), ((V)("io")));
a_427 = GetC(t_424, "t", ref _ic429[36]);
Call(giggle_308, V.Undef, t_424, ((V)(3D)), ((V)(0.9)));
Call(para_312, V.Undef, t_424, a_427, Fn((V _arrowThis437, int _argc430, V u_436, V _a433, V _a434, V _a435, V[] _rest431) => {
MC[] _mc438 = _mc;
return InvokeC(Invoke(u_436, "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[162], _ln[162], ((V)(3D)), ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(4D))), Lit(ref _sh[163], _ln[163], ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(30D)), ((V)((-4D)))), ((V)("io"))), "to", ref _mc438[191], ((V)(200D)), Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis447, int _argc439, V t_445, V s_446, V _a443, V _a444, V[] _rest440) => {
MC[] _mc448 = _mc;
Call(duck_314, V.Undef, t_445, ((V)(0.75)));
InvokeC(InvokeC(InvokeC(t_445, "to", ref _mc448[192], ((V)(420D)), Lit(ref _sh[165], _ln[165], ((V)(((-ToNum(s_446)) * 70D)))), ((V)("io"))), "wait", ref _mc448[193], ((V)(150D))), "to", ref _mc448[194], ((V)(460D)), Lit(ref _sh[164], _ln[164], ((V)(0D))), ((V)("io")));
Call(popOut_315, V.Undef, t_445);
Call(see_306, V.Undef, t_445, ((V)("side")), s_446, ((V)(200D)));
Call(unsee_307, V.Undef, t_445, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis457, int _argc449, V t_455, V s_456, V _a453, V _a454, V[] _rest450) => {
MC[] _mc460 = _mc;
IC[] _ic459 = _ic;
V k_458 = default;
k_458 = Call(S_301, V.Undef, s_456);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_455, "to", ref _mc460[195], ((V)(100D)), NewObj(2).PutK(GetC(k_458, "foot", ref _ic459[39]), ((V)(0D))).Put("hid", ((V)(0.4))).V, ((V)("o"))), "wait", ref _mc460[196], ((V)(250D))), "to", ref _mc460[197], ((V)(160D)), NewObj(2).Put("hid", ((V)(0D))).PutK(GetC(k_458, "foot", ref _ic459[38]), ((V)(3D))).V, ((V)("o"))), "to", ref _mc460[198], ((V)(120D)), NewObj(2).PutK(GetC(k_458, "foot", ref _ic459[37]), ((V)(0D))).Put("sq", ((V)(0.06))).V, ((V)("i"))), "e", ref _mc460[199], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(1D))), "to", ref _mc460[200], ((V)(150D)), Lit(ref _sh[166], _ln[166], ((V)(0D))), ((V)("io")));
Call(see_306, V.Undef, t_455, ((V)("foot")), s_456, ((V)(200D)));
Call(unsee_307, V.Undef, t_455);
return default;
}, 2, "foot", true), Fn((V _arrowThis469, int _argc461, V t_467, V s_468, V _a465, V _a466, V[] _rest462) => {
MC[] _mc470 = _mc;
InvokeC(Invoke(t_467, "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[168], _ln[168], ((V)(26D))), Lit(ref _sh[169], _ln[169], ((V)((-26D)))), ((V)("io"))), "to", ref _mc470[201], ((V)(150D)), Lit(ref _sh[167], _ln[167], ((V)(0D))), ((V)("io")));
Call(see_306, V.Undef, t_467, ((V)("tail")), ((V)(1D)), ((V)(350D)));
Call(unsee_307, V.Undef, t_467, ((V)(380D)));
Call(giggle_308, V.Undef, t_467, ((V)(1D)));
return default;
}, 2, "tail", true)), Lit(ref _sh[189], _ln[189], Fn((V _arrowThis479, int _argc471, V t_477, V s_478, V _a475, V _a476, V[] _rest472) => {
MC[] _mc480 = _mc;
InvokeC(InvokeC(t_477, "to", ref _mc480[202], ((V)(120D)), Lit(ref _sh[172], _ln[172], ((V)((-0.4))), ((V)(0.7)), ((V)(0.06))), ((V)("o"))), "to", ref _mc480[203], ((V)(260D)), Lit(ref _sh[171], _ln[171], ((V)(0.5)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_308, V.Undef, t_477, ((V)(2D)));
InvokeC(InvokeC(t_477, "to", ref _mc480[204], ((V)(260D)), Lit(ref _sh[174], _ln[174], ((V)(50D)), ((V)(50D))), ((V)("o"))), "to", ref _mc480[205], ((V)(300D)), Lit(ref _sh[173], _ln[173], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis489, int _argc481, V t_487, V s_488, V _a485, V _a486, V[] _rest482) => {
MC[] _mc491 = _mc;
IC[] _ic492 = _ic;
V k_490 = default;
k_490 = Call(S_301, V.Undef, s_488);
InvokeC(InvokeC(InvokeC(t_487, "to", ref _mc491[206], ((V)(80D)), Lit(ref _sh[177], _ln[177], ((V)((ToNum(s_488) * 4D))), ((V)(0.05))), ((V)("o"))), "to", ref _mc491[207], ((V)(260D)), Lit(ref _sh[176], _ln[176], ((V)(((-ToNum(s_488)) * 2D))), ((V)(0D))), ((V)("io"))), "to", ref _mc491[208], ((V)(200D)), Lit(ref _sh[175], _ln[175], ((V)(0D))), ((V)("io")));
Call(see_306, V.Undef, t_487, ((V)("ear")), s_488, ((V)(250D)));
InvokeC(Invoke(InvokeC(t_487, "to", ref _mc491[209], ((V)(260D)), NewObj(2).PutK(GetC(k_490, "arm", ref _ic492[43]), ((V)(80D))).Put("nk", ((V)(0.4))).V, ((V)("io"))), "osc", ((V)(420D)), ((V)(2D)), NewObj(1).PutK(GetC(k_490, "arm", ref _ic492[41]), ((V)(95D))).V, NewObj(1).PutK(GetC(k_490, "arm", ref _ic492[42]), ((V)(70D))).V, ((V)("io"))), "to", ref _mc491[210], ((V)(260D)), NewObj(1).PutK(GetC(k_490, "arm", ref _ic492[40]), ((V)(0D))).V, ((V)("io")));
Call(unsee_307, V.Undef, t_487);
Call(giggle_308, V.Undef, t_487, ((V)(1D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis501, int _argc493, V t_499, V s_500, V _a497, V _a498, V[] _rest494) => {
MC[] _mc502 = _mc;
InvokeC(t_499, "to", ref _mc502[211], ((V)(250D)), Lit(ref _sh[178], _ln[178], ((V)(0.8))), ((V)("io")));
Call(sniff_309, V.Undef, t_499, ((V)(2D)));
Call(tasteHeart_316, V.Undef, t_499);
InvokeC(t_499, "to", ref _mc502[212], ((V)(250D)), Lit(ref _sh[179], _ln[179], ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis511, int _argc503, V t_509, V s_510, V _a507, V _a508, V[] _rest504) => {
MC[] _mc514 = _mc;
IC[] _ic513 = _ic;
V k_512 = default;
k_512 = Call(S_301, V.Undef, s_510);
InvokeC(InvokeC(InvokeC(InvokeC(t_509, "e", ref _mc514[213], ((V)("blink2"))), "to", ref _mc514[214], ((V)(200D)), NewObj(2).PutK(GetC(k_512, "wink", ref _ic513[45]), ((V)(1D))).Put("nk", ((V)((-0.3)))).V, ((V)("io"))), "wait", ref _mc514[215], ((V)(250D))), "to", ref _mc514[216], ((V)(220D)), NewObj(2).PutK(GetC(k_512, "wink", ref _ic513[44]), ((V)(0D))).Put("nk", ((V)(0D))).V, ((V)("io")));
Call(shake_304, V.Undef, t_509, Lit(ref _sh[180], _ln[180], ((V)(110D)), Arr(((V)(0.5)), ((V)(0.8)), ((V)(0.4))), ((V)(0.22)), ((V)(3D)), ((V)(0D))));
return default;
}, 2, "eye", true), Fn((V _arrowThis523, int _argc515, V t_521, V s_522, V _a519, V _a520, V[] _rest516) => {
Call(leanIn_311, V.Undef, t_521, s_522);
return default;
}, 2, "cheek", true), Fn((V _arrowThis532, int _argc524, V t_530, V s_531, V _a528, V _a529, V[] _rest525) => {
MC[] _mc534 = _mc;
IC[] _ic535 = _ic;
V a_533 = default;
InvokeC(t_530, "to", ref _mc534[217], ((V)(220D)), Lit(ref _sh[181], _ln[181], ((V)(1D)), ((V)(1D)), ((V)(0.4))), ((V)("io")));
a_533 = GetC(t_530, "t", ref _ic535[46]);
Call(giggle_308, V.Undef, t_530, ((V)(3D)), ((V)(0.9)));
Call(para_312, V.Undef, t_530, a_533, Fn((V _arrowThis543, int _argc536, V u_542, V _a539, V _a540, V _a541, V[] _rest537) => {
MC[] _mc544 = _mc;
return InvokeC(Invoke(u_542, "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[183], _ln[183], ((V)(70D)), ((V)(10D)), ((V)(3D)), ((V)(0D)), ((V)(3D))), Lit(ref _sh[184], _ln[184], ((V)(10D)), ((V)(70D)), ((V)(0D)), ((V)(3D)), ((V)((-3D)))), ((V)("io"))), "to", ref _mc544[218], ((V)(200D)), Lit(ref _sh[182], _ln[182], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis553, int _argc545, V t_551, V s_552, V _a549, V _a550, V[] _rest546) => {
MC[] _mc555 = _mc;
IC[] _ic554 = _ic;
InvokeC(InvokeC(InvokeC(t_551, "to", ref _mc555[219], ((V)(380D)), NewObj(3).Put("spin", ((V)(((-ToNum(s_552)) * 40D)))).PutK(GetC(Call(S_301, V.Undef, ((V)((-ToNum(s_552))))), "arm", ref _ic554[48]), ((V)(60D))).Put("nk", ((V)(0.3))).V, ((V)("io"))), "wait", ref _mc555[220], ((V)(200D))), "to", ref _mc555[221], ((V)(420D)), NewObj(3).Put("spin", ((V)(0D))).PutK(GetC(Call(S_301, V.Undef, ((V)((-ToNum(s_552))))), "arm", ref _ic554[47]), ((V)(0D))).Put("nk", ((V)(0D))).V, ((V)("io")));
Call(see_306, V.Undef, t_551, ((V)("side")), s_552, ((V)(200D)));
Call(unsee_307, V.Undef, t_551, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis564, int _argc556, V t_562, V s_563, V _a560, V _a561, V[] _rest557) => {
MC[] _mc567 = _mc;
IC[] _ic566 = _ic;
V k_565 = default;
k_565 = Call(S_301, V.Undef, s_563);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_562, "to", ref _mc567[222], ((V)(120D)), NewObj(1).PutK(GetC(k_565, "arm", ref _ic566[52]), ((V)(90D))).V, ((V)("o"))), "osc", ((V)(500D)), ((V)(2D)), NewObj(1).PutK(GetC(k_565, "arm", ref _ic566[50]), ((V)(60D))).V, NewObj(1).PutK(GetC(k_565, "arm", ref _ic566[51]), ((V)(95D))).V, ((V)("io"))), "to", ref _mc567[223], ((V)(220D)), NewObj(2).PutK(GetC(k_565, "arm", ref _ic566[49]), ((V)(0D))).Put("sq", ((V)(0.05))).V, ((V)("i"))), "e", ref _mc567[224], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(1D))), "to", ref _mc567[225], ((V)(150D)), Lit(ref _sh[185], _ln[185], ((V)(0D))), ((V)("io")));
Call(see_306, V.Undef, t_562, ((V)("foot")), s_563, ((V)(200D)));
Call(unsee_307, V.Undef, t_562);
return default;
}, 2, "foot", true), Fn((V _arrowThis576, int _argc568, V t_574, V s_575, V _a572, V _a573, V[] _rest569) => {
MC[] _mc577 = _mc;
InvokeC(Invoke(t_574, "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[187], _ln[187], ((V)(26D)), ((V)(2D)), ((V)(2D))), Lit(ref _sh[188], _ln[188], ((V)((-26D))), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc577[226], ((V)(150D)), Lit(ref _sh[186], _ln[186], ((V)(0D))), ((V)("io")));
Call(see_306, V.Undef, t_574, ((V)("tail")), ((V)(1D)), ((V)(350D)));
Call(unsee_307, V.Undef, t_574, ((V)(380D)));
Call(giggle_308, V.Undef, t_574, ((V)(1D)));
return default;
}, 2, "tail", true)));
TXT_319 = Lit(ref _sh[193], _ln[193], Lit(ref _sh[191], _ln[191], ((V)("Boop! She ducks into her shell, peeks out and pops back out giggling.")), ((V)("Knock knock on her shell - it rocks, she looks up and pats the spot with a flipper.")), ((V)("Stretches her neck out to sniff your finger and licks it: a heart.")), ((V)("Blinks hard, tucks her neck a little, a small head shake.")), ((V)("Leans her head into your finger.")), ((V)("Ticklish: giggles with her little legs kicking and her shell rocking.")), ((V)("Tucks in and her shell turns away from the poke, then she turns back and peeks.")), ((V)("Pulls that flipper into her shell, then stomps it back down.")), ((V)("Her little tail wiggles, she looks back and giggles."))), Lit(ref _sh[192], _ln[192], ((V)("Boop! Its head bobs down, it giggles and gives a happy flipper flap.")), ((V)("Tap on its shell - it rocks, looks up and pats the spot with a big flipper.")), ((V)("Stretches its neck out to sniff your finger and licks it: a heart.")), ((V)("Blinks hard, tucks its neck a little, a small head shake.")), ((V)("Leans its head into your finger.")), ((V)("Ticklish: giggles while all four flippers paddle.")), ((V)("Turns a little away from the poke with a flipper flap, then turns back and peeks.")), ((V)("Waves that big flipper, then pats it down on the ground.")), ((V)("Its little tail wiggles with the back flippers, it looks back and giggles."))));
Call(build_313, V.Undef, RE_318, TXT_319, BODY_317);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_595 => Fn((V _self578, int _argc579, V _a581, V _a582, V _a583, V _a584, V[] _rest580) => {
IC[] _ic594 = _ic;
V R_585 = default;
V o_586 = default;
V jump_587 = default;
V EAR_588 = default;
V sniffF_589 = default;
V lipLick_590 = default;
V hearts_591 = default;
V buildAll_592 = default;
V CARDS_593 = default;
if (_self578.IsNullish) _self578 = GlobalV;
R_585 = GetC(GV("window", ref _ic594[53]), "RiveRig", ref _ic594[54]);
if ((((!(Truthy(R_585)) || !(Truthy(GetC(R_585, "EATKIT", ref _ic594[55])))) || !(Truthy(GetC(R_585, "oceanV", ref _ic594[56])))) || !(Truthy(GetC(R_585, "EATLIB", ref _ic594[57]))))) {
Call(GV("setTimeout", ref _ic594[58]), V.Undef, boot_595.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_585, "oceanEatV", ref _ic594[59]))) {
return default;
}
SetC(R_585, "oceanEatV", ((V)(1D)), ref _ic594[60]);
{ V _t596 = GetC(R_585, "PETLIB", ref _ic594[61]);
if (_t596.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t596));
{ V _t597 = Get(_t596, "o");
o_586 = _t597; }
{ V _t598 = Get(_t596, "jump");
jump_587 = _t598; } }
{ V _t599 = GetC(R_585, "EATKIT", ref _ic594[62]);
if (_t599.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t599));
{ V _t600 = Get(_t599, "EAR");
EAR_588 = _t600; }
{ V _t601 = Get(_t599, "sniffF");
sniffF_589 = _t601; }
{ V _t602 = Get(_t599, "lipLick");
lipLick_590 = _t602; }
{ V _t603 = Get(_t599, "hearts");
hearts_591 = _t603; }
{ V _t604 = Get(_t599, "buildAll");
buildAll_592 = _t604; } }
Object_assign(EAR_588, Lit(ref _sh[194], _ln[194], ((V)(0D)), ((V)(0D))));
CARDS_593 = Lit(ref _sh[216], _ln[216], Lit(ref _sh[205], _ln[205], ((V)(150D)), ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)("Stretches her neck out to sniff it, slow careful turtle bites; flaps her flippers and wags her little tail when she likes it.")), Fn((V _arrowThis612, int _argc605, V t_611, V _a608, V _a609, V _a610, V[] _rest606) => {
MC[] _mc613 = _mc;
InvokeC(t_611, "to", ref _mc613[227], ((V)(300D)), Lit(ref _sh[195], _ln[195], ((V)(0.8))), ((V)("io")));
Call(sniffF_589, V.Undef, t_611, ((V)(1D)));
InvokeC(t_611, "to", ref _mc613[228], ((V)(260D)), Lit(ref _sh[196], _ln[196], ((V)(0.3))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis621, int _argc614, V t_620, V _a617, V _a618, V _a619, V[] _rest615) => {
MC[] _mc622 = _mc;
Call(lipLick_590, V.Undef, t_620);
InvokeC(t_620, "to", ref _mc622[229], ((V)(250D)), Lit(ref _sh[197], _ln[197], ((V)(0D))), ((V)("io")));
return default;
}, 1, "post", true), Fn((V _arrowThis630, int _argc623, V t_629, V _a626, V _a627, V _a628, V[] _rest624) => {
MC[] _mc631 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_629, "to", ref _mc631[230], ((V)(160D)), Lit(ref _sh[201], _ln[201], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc631[231], ((V)(220D)), Lit(ref _sh[200], _ln[200], ((V)(1D)), ((V)(60D)), ((V)(0D)), ((V)(18D))), ((V)("io"))), "to", ref _mc631[232], ((V)(220D)), Lit(ref _sh[199], _ln[199], ((V)(0D)), ((V)(60D)), ((V)((-18D)))), ((V)("io"))), "to", ref _mc631[233], ((V)(240D)), Lit(ref _sh[198], _ln[198], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis639, int _argc632, V t_638, V _a635, V _a636, V _a637, V[] _rest633) => {
MC[] _mc640 = _mc;
IC[] _ic641 = _ic;
Call(hearts_591, V.Undef, t_638, ((V)(2D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_638, "to", ref _mc640[234], ((V)(120D)), Lit(ref _sh[204], _ln[204], ((V)(0.6)), ((V)(1D))), ((V)("o"))), "wait", ref _mc640[235], ((V)(200D))), "to", ref _mc640[236], ((V)(180D)), Lit(ref _sh[203], _ln[203], ((V)(0D)), ((V)(1D))), ((V)("o"))), "to", ref _mc640[237], ((V)(240D)), Lit(ref _sh[202], _ln[202], ((V)(0.2))), ((V)("io")));
InvokeC(GetC(CARDS_593, "shelly", ref _ic641[63]), "yum", ref _mc640[238], t_638);
return default;
}, 1, "love", true)), Lit(ref _sh[215], _ln[215], ((V)(150D)), ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)("Stretches its neck out to sniff it, slow careful sea-turtle bites; paddles its big flippers when it likes it.")), Fn((V _arrowThis649, int _argc642, V t_648, V _a645, V _a646, V _a647, V[] _rest643) => {
MC[] _mc650 = _mc;
InvokeC(t_648, "to", ref _mc650[239], ((V)(300D)), Lit(ref _sh[206], _ln[206], ((V)(0.8))), ((V)("io")));
Call(sniffF_589, V.Undef, t_648, ((V)(1D)));
InvokeC(t_648, "to", ref _mc650[240], ((V)(260D)), Lit(ref _sh[207], _ln[207], ((V)(0.3))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis658, int _argc651, V t_657, V _a654, V _a655, V _a656, V[] _rest652) => {
MC[] _mc659 = _mc;
Call(lipLick_590, V.Undef, t_657);
InvokeC(t_657, "to", ref _mc659[241], ((V)(250D)), Lit(ref _sh[208], _ln[208], ((V)(0D))), ((V)("io")));
return default;
}, 1, "post", true), Fn((V _arrowThis667, int _argc660, V t_666, V _a663, V _a664, V _a665, V[] _rest661) => {
MC[] _mc668 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_666, "to", ref _mc668[242], ((V)(160D)), Lit(ref _sh[212], _ln[212], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc668[243], ((V)(220D)), Lit(ref _sh[211], _ln[211], ((V)(0.9)), ((V)(70D)), ((V)(10D)), ((V)(14D))), ((V)("io"))), "to", ref _mc668[244], ((V)(220D)), Lit(ref _sh[210], _ln[210], ((V)(10D)), ((V)(70D)), ((V)((-14D)))), ((V)("io"))), "to", ref _mc668[245], ((V)(240D)), Lit(ref _sh[209], _ln[209], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis676, int _argc669, V t_675, V _a672, V _a673, V _a674, V[] _rest670) => {
MC[] _mc677 = _mc;
IC[] _ic678 = _ic;
Call(hearts_591, V.Undef, t_675, ((V)(2D)));
InvokeC(InvokeC(t_675, "to", ref _mc677[246], ((V)(160D)), Lit(ref _sh[214], _ln[214], ((V)(1D)), ((V)(90D)), ((V)(90D)), ((V)(1.5))), ((V)("o"))), "to", ref _mc677[247], ((V)(260D)), Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(GetC(CARDS_593, "seaturtle", ref _ic678[64]), "yum", ref _mc677[248], t_675);
return default;
}, 1, "love", true)));
Call(buildAll_592, V.Undef, CARDS_593);
return default;
}, 0, "boot", false)), V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
