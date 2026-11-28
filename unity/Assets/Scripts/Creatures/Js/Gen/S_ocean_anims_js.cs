// ocean-anims.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_ocean_anims_js
    {


        static readonly IC[] _ic = new IC[304];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V KEYS_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
KEYS_8 = Arr(((V)("shelly")), ((V)("seaturtle")));
Call(Named(boot_34 => Fn((V _self9, int _argc10, V _a12, V _a13, V _a14, V _a15, V[] _rest11) => {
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
R_16 = GetC(G("window"), "RiveRig", ref _ic[0]);
if ((((!(Truthy(R_16)) || !(Truthy(GetC(R_16, "PETLIB", ref _ic[1])))) || !(Truthy(GetC(GetC(R_16, "PETLIB", ref _ic[2]), "install", ref _ic[3])))) || !(Truthy(GetC(R_16, "SOFT", ref _ic[4]))))) {
Call(G("setTimeout"), V.Undef, boot_34.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_16, "oceanV", ref _ic[5]))) {
return default;
}
Set(R_16, "oceanV", ((V)(1D)));
InvokeC(Arr(((V)("hid")), ((V)("nk")), ((V)("swim")), ((V)("dz"))), "forEach", ref _ic[8], Fn((V _arrowThis42, int _argc35, V k_41, V _a38, V _a39, V _a40, V[] _rest36) => {
if (GetK(GetC(R_16, "REST", ref _ic[6]), k_41).IsNullish) {
SetK(GetC(R_16, "REST", ref _ic[7]), k_41, ((V)(0D)));
}
return default;
}, 1, "", true));
{ V _t43 = GetC(R_16, "PETLIB", ref _ic[9]);
if (_t43.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t43));
{ V _t44 = Get(_t43, "TL");
TL_17 = _t44; }
{ V _t45 = Get(_t43, "o");
o_18 = _t45; }
{ V _t46 = Get(_t43, "jump");
jump_19 = _t46; }
{ V _t47 = Get(_t43, "look");
look_20 = _t47; }
{ V _t48 = Get(_t43, "shake");
shake_21 = _t48; }
{ V _t49 = Get(_t43, "swing");
swing_22 = _t49; }
{ V _t50 = Get(_t43, "jelly");
jelly_23 = _t50; }
{ V _t51 = Get(_t43, "land");
land_24 = _t51; }
{ V _t52 = Get(_t43, "install");
install_25 = _t52; } }
InvokeC(KEYS_8, "forEach", ref _ic[12], Fn((V _arrowThis60, int _argc53, V k_59, V _a56, V _a57, V _a58, V[] _rest54) => {
return InvokeC(GetC(R_16, "SOFT", ref _ic[10]), "add", ref _ic[11], k_59);
}, 1, "", true));
loopN_26 = Fn((V _arrowThis69, int _argc61, V t_67, V n_68, V _a65, V _a66, V[] _rest62) => {
return Object_assign(InvokeC(t_67, "loop", ref _ic[13]), NewObj(1).Put("dur", ((V)((ToNum(GetC(t_67, "t", ref _ic[14])) * ToNum((n_68 is var _t70 && Truthy(_t70) ? _t70 : ((V)(3D)))))))).V);
}, 2, "", true);
spinR_27 = Fn((V _arrowThis82, int _argc71, V t_77, V dur_78, V deg_79, V x_80, V[] _rest72) => {
V a_83 = default;
V ez_81 = default;
ez_81 = (_argc71 > 4 ? _rest72[0] : V.Undef);
a_83 = GetC(t_77, "t", ref _ic[15]);
InvokeC(InvokeC(t_77, "to", ref _ic[16], dur_78, Call(o_18, V.Undef, NewObj(1).Put("spin", deg_79).V, (x_80 is var _t84 && Truthy(_t84) ? _t84 : NewObj(0).V)), (ez_81 is var _t85 && Truthy(_t85) ? _t85 : ((V)("io")))), "to", ref _ic[17], ((V)(1D)), NewObj(1).Put("spin", ((V)(0D))).V, ((V)("l")));
return a_83;
return default;
}, 5, "", true);
duck_28 = Fn((V _arrowThis94, int _argc86, V t_92, V x_93, V _a90, V _a91, V[] _rest87) => {
return InvokeC(InvokeC(InvokeC(t_92, "to", ref _ic[18], ((V)(110D)), NewObj(3).Put("nk", ((V)(0.35))).Put("wide", ((V)(0.6))).Put("sq", ((V)((-0.04)))).V, ((V)("o"))), "to", ref _ic[19], ((V)(120D)), Call(o_18, V.Undef, NewObj(4).Put("hid", ((V)(1D))).Put("sq", ((V)(0.14))).Put("wide", ((V)(0D))).Put("nk", ((V)(0D))).V, (x_93 is var _t95 && Truthy(_t95) ? _t95 : NewObj(0).V)), ((V)("o"))), "to", ref _ic[20], ((V)(160D)), NewObj(1).Put("sq", ((V)(0.06))).V, ((V)("io")));
}, 2, "", true);
popOut_29 = Fn((V _arrowThis104, int _argc96, V t_102, V x_103, V _a100, V _a101, V[] _rest97) => {
return InvokeC(InvokeC(InvokeC(InvokeC(t_102, "to", ref _ic[21], ((V)(160D)), Call(o_18, V.Undef, NewObj(4).Put("hid", ((V)(0D))).Put("nk", ((V)(1.1))).Put("sq", ((V)((-0.06)))).Put("lift", ((V)(1.5))).V, (x_103 is var _t105 && Truthy(_t105) ? _t105 : NewObj(0).V)), ((V)("o"))), "to", ref _ic[22], ((V)(220D)), NewObj(3).Put("nk", ((V)(0.25))).Put("sq", ((V)(0.04))).Put("lift", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[23], ((V)(200D)), NewObj(2).Put("nk", ((V)(0.45))).Put("sq", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[24], ((V)(220D)), NewObj(1).Put("nk", ((V)(0.3))).V, ((V)("io")));
}, 2, "", true);
stroke_30 = Fn((V _arrowThis116, int _argc106, V t_112, V n_113, V per_114, V lift_115, V[] _rest107) => {
{
double i_117 = 0;
i_117 = 0D;
while (true) {
if (!(Lt(((V)(i_117)), n_113))) break;
InvokeC(InvokeC(t_112, "to", ref _ic[25], ((V)((ToNum(per_114) * 0.45))), NewObj(4).Put("armL", ((V)(115D))).Put("armR", ((V)(115D))).Put("lift", Add((lift_115 is var _t120 && Truthy(_t120) ? _t120 : ((V)(0D))), ((V)(1.2)))).Put("pitch", ((V)(0.04))).V, ((V)("o"))), "to", ref _ic[26], ((V)((ToNum(per_114) * 0.55))), NewObj(4).Put("armL", ((V)((-15D)))).Put("armR", ((V)((-15D)))).Put("lift", (lift_115 is var _t119 && Truthy(_t119) ? _t119 : ((V)(0D)))).Put("pitch", ((V)((-0.02)))).V, ((V)("io")));
i_117++;
}
}
return t_112;
return default;
}, 4, "", true);
CARDS_31 = NewObj(2).Put("shelly", NewObj(4).Put("T", ((V)(1.15))).Put("b", ((V)(0.85))).Put("s", ((V)(0.95))).Put("w", ((V)(1D))).V).Put("seaturtle", NewObj(4).Put("T", ((V)(1.1))).Put("b", ((V)(0.9))).Put("s", ((V)(1D))).Put("w", ((V)(1D))).V).V;
MOVES_32 = NewObj(2).Put("shelly", NewObj(7).Put("happy", Arr(Call(Fn((V _arrowThis127, int _argc121, V _a123, V _a124, V _a125, V _a126, V[] _rest122) => {
V t_128 = default;
t_128 = Call(TL_17, V.Undef, NewObj(3).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, ((V)(1.1)));
InvokeC(InvokeC(t_128, "to", ref _ic[27], ((V)(160D)), NewObj(2).Put("lx", ((V)(0D))).Put("ly", ((V)((-0.4)))).V, ((V)("o"))), "to", ref _ic[28], ((V)(320D)), NewObj(3).Put("nk", ((V)(1.3))).Put("pitch", ((V)(0.14))).Put("sq", ((V)((-0.04)))).V, ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(t_128, "to", ref _ic[29], ((V)(260D)), NewObj(4).Put("armL", ((V)(70D))).Put("armR", ((V)(0D))).Put("tilt", ((V)((-3D)))).Put("wag", ((V)(20D))).V, ((V)("io"))), "to", ref _ic[30], ((V)(260D)), NewObj(4).Put("armL", ((V)(0D))).Put("armR", ((V)(70D))).Put("tilt", ((V)(3D))).Put("wag", ((V)((-20D)))).V, ((V)("io"))), "to", ref _ic[31], ((V)(260D)), NewObj(4).Put("armL", ((V)(70D))).Put("armR", ((V)(0D))).Put("tilt", ((V)((-3D)))).Put("wag", ((V)(20D))).V, ((V)("io"))), "to", ref _ic[32], ((V)(260D)), NewObj(7).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("tilt", ((V)(0D))).Put("wag", ((V)(0D))).Put("nk", ((V)(0.6))).Put("pitch", ((V)(0D))).Put("ly", ((V)(0D))).V, ((V)("io")));
Call(jump_19, V.Undef, t_128, NewObj(6).Put("h", ((V)(4D))).Put("ant", ((V)(170D))).Put("up", ((V)(200D))).Put("c", ((V)(0.12))).Put("arm", ((V)(30D))).Put("ev", Arr(Arr(((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D))))).V);
return Call(loopN_26, V.Undef, InvokeC(t_128, "rest", ref _ic[33], ((V)(320D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Stretches her neck up with a big smile, flaps her flippers left and right, then a little shell hop.")))).Put("surprised", Arr(Call(Fn((V _arrowThis135, int _argc129, V _a131, V _a132, V _a133, V _a134, V[] _rest130) => {
V t_136 = default;
t_136 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_136, "wait", ref _ic[34], ((V)(150D))), "to", ref _ic[35], ((V)(70D)), NewObj(4).Put("wide", ((V)(1D))).Put("open", ((V)(0.5))).Put("mw", ((V)(0.7))).Put("nk", ((V)(0.5))).V, ((V)("o")));
Call(duck_28, V.Undef, t_136);
InvokeC(t_136, "e", ref _ic[36], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D)));
InvokeC(InvokeC(Invoke(t_136, "osc", ((V)(600D)), ((V)(4D)), NewObj(1).Put("tilt", ((V)(2.2))).V, NewObj(1).Put("tilt", ((V)((-2.2)))).V, ((V)("io"))), "to", ref _ic[37], ((V)(120D)), NewObj(1).Put("tilt", ((V)(0D))).V, ((V)("io"))), "wait", ref _ic[38], ((V)(250D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_136, "to", ref _ic[39], ((V)(380D)), NewObj(3).Put("hid", ((V)(0.55))).Put("wide", ((V)(0.3))).Put("open", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[40], ((V)(200D)), NewObj(1).Put("lx", ((V)((-0.9)))).V, ((V)("o"))), "wait", ref _ic[41], ((V)(220D))), "to", ref _ic[42], ((V)(260D)), NewObj(1).Put("lx", ((V)(0.9))).V, ((V)("io"))), "wait", ref _ic[43], ((V)(220D))), "to", ref _ic[44], ((V)(160D)), NewObj(1).Put("lx", ((V)(0D))).V, ((V)("io")));
Call(popOut_29, V.Undef, t_136, NewObj(4).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("wide", ((V)(0D))).Put("mw", ((V)(1D))).V);
return InvokeC(InvokeC(t_136, "rest", ref _ic[45], ((V)(420D))), "done", ref _ic[46]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Eyes pop and she snaps into her shell, it trembles, she peeks out with darting eyes, then pops back out relieved.")))).Put("squish", Arr(Call(Fn((V _arrowThis143, int _argc137, V _a139, V _a140, V _a141, V _a142, V[] _rest138) => {
V t_144 = default;
t_144 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_144, "to", ref _ic[47], ((V)(150D)), NewObj(2).Put("sq", ((V)((-0.04)))).Put("nk", ((V)(0.3))).V, ((V)("o"))), "to", ref _ic[48], ((V)(320D)), NewObj(4).Put("sq", ((V)(0.3))).Put("hid", ((V)(0.85))).Put("hap", ((V)(0.9))).Put("close", ((V)(0.6))).V, ((V)("io"))), "wait", ref _ic[49], ((V)(300D)));
InvokeC(InvokeC(InvokeC(t_144, "to", ref _ic[50], ((V)(140D)), NewObj(8).Put("hid", ((V)(0D))).Put("nk", ((V)(1.5))).Put("sq", ((V)((-0.14)))).Put("close", ((V)(0D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).Put("armL", ((V)(50D))).Put("armR", ((V)(50D))).V, ((V)("o"))), "e", ref _ic[51], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(3D))), "to", ref _ic[52], ((V)(200D)), NewObj(4).Put("nk", ((V)(0.6))).Put("sq", ((V)(0.06))).Put("armL", ((V)(10D))).Put("armR", ((V)(10D))).V, ((V)("io")));
Call(jelly_23, V.Undef, t_144, ((V)(0.5)), ((V)(3D)), ((V)(300D)), ((V)("nk")));
InvokeC(t_144, "to", ref _ic[53], ((V)(200D)), NewObj(7).Put("nk", ((V)(0D))).Put("sq", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("hap", ((V)(0D))).V, ((V)("io")));
return Call(loopN_26, V.Undef, t_144);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, she pulls into her shell; let go and her neck boings out and wobbles.")))).Put("quirk", Arr(Call(Fn((V _arrowThis151, int _argc145, V _a147, V _a148, V _a149, V _a150, V[] _rest146) => {
V t_152 = default;
t_152 = Call(TL_17, V.Undef);
InvokeC(t_152, "to", ref _ic[54], ((V)(500D)), NewObj(8).Put("nk", ((V)(1.25))).Put("pitch", ((V)(0.2))).Put("close", ((V)(1D))).Put("smile", ((V)(1D))).Put("armL", ((V)((-18D)))).Put("armR", ((V)((-18D)))).Put("footL", ((V)(1D))).Put("footR", ((V)(1D))).V, ((V)("io")));
InvokeC(Invoke(t_152, "osc", ((V)(1600D)), ((V)(2D)), NewObj(2).Put("sq", ((V)((-0.03)))).Put("lift", ((V)(0.4))).V, NewObj(2).Put("sq", ((V)(0.02))).Put("lift", ((V)(0D))).V, ((V)("io"))), "e", ref _ic[55], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_152, "to", ref _ic[56], ((V)(420D)), NewObj(2).Put("pitch", ((V)(0.05))).Put("nk", ((V)(0.4))).V, ((V)("io"))), "to", ref _ic[57], ((V)(250D)), NewObj(1).Put("close", ((V)(0.4))).V, ((V)("io"))), "to", ref _ic[58], ((V)(140D)), NewObj(1).Put("close", ((V)(1D))).V, ((V)("i"))), "to", ref _ic[59], ((V)(300D)), NewObj(2).Put("close", ((V)(0D))).Put("hap", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[60], ((V)(400D)), NewObj(6).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("nk", ((V)(0D))).Put("pitch", ((V)(0D))).V, ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_152, "wait", ref _ic[61], ((V)(300D))), "rest", ref _ic[62], ((V)(450D))), "done", ref _ic[63]);
return default;
}, 0, "", true), V.Undef), ((V)("Sunbathe")), ((V)("Stretches her neck out to the sun with her flippers spread and eyes shut, two slow happy breaths, a slow turtle blink.")))).Put("press", NewObj(2).Put("hid", ((V)(0.55))).Put("sq", ((V)(0.06))).V).Put("rel", NewObj(3).Put("dur", ((V)(1100D))).Put("k", NewObj(5).Put("hid", Arr(Arr(((V)(0D)), ((V)(0.55))), Arr(((V)(140D)), ((V)(0D)), ((V)("o"))))).Put("nk", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(1.3)), ((V)("o"))), Arr(((V)(420D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(650D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(270D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))))).Put("armL", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(40D)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io"))))).Put("armR", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(40D)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io"))))).V).Put("em", Arr(Arr(((V)("bubble")), ((V)("head")), ((V)(3D))))).V).Put("look", Call(Fn((V _arrowThis159, int _argc153, V _a155, V _a156, V _a157, V _a158, V[] _rest154) => {
V t_160 = default;
t_160 = Call(TL_17, V.Undef);
InvokeC(t_160, "to", ref _ic[64], ((V)(320D)), NewObj(1).Put("nk", ((V)(0.55))).V, ((V)("io")));
Call(look_20, V.Undef, t_160, ((V)(0D)), ((V)((-0.6))), NewObj(1).Put("k", ((V)(0.7))).V);
InvokeC(t_160, "wait", ref _ic[65], ((V)(700D)));
Call(look_20, V.Undef, t_160, ((V)((-0.6))), ((V)(0.6)), NewObj(3).Put("k", ((V)(0.7))).Put("d1", ((V)(210D))).Put("d2", ((V)(250D))).V);
InvokeC(t_160, "wait", ref _ic[66], ((V)(700D)));
Call(look_20, V.Undef, t_160, ((V)(0.6)), ((V)(0D)), NewObj(1).Put("k", ((V)(0.7))).V);
return InvokeC(InvokeC(InvokeC(t_160, "to", ref _ic[67], ((V)(320D)), NewObj(1).Put("nk", ((V)(0D))).V, ((V)("io"))), "rest", ref _ic[68], ((V)(300D))), "done", ref _ic[69], NewObj(2).Put("soft", ((V)(0.4))).Put("stretch", ((V)(0D))).V);
return default;
}, 0, "", true), V.Undef)).V).Put("seaturtle", NewObj(7).Put("happy", Arr(Call(Fn((V _arrowThis167, int _argc161, V _a163, V _a164, V _a165, V _a166, V[] _rest162) => {
V t_168 = default;
t_168 = Call(TL_17, V.Undef, NewObj(3).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, ((V)(1.05)));
InvokeC(InvokeC(t_168, "to", ref _ic[70], ((V)(160D)), NewObj(1).Put("ly", ((V)((-0.4)))).V, ((V)("o"))), "to", ref _ic[71], ((V)(300D)), NewObj(2).Put("nk", ((V)(0.9))).Put("pitch", ((V)(0.12))).V, ((V)("o")));
{
double i_169 = 0;
i_169 = 0D;
while (true) {
if (!((i_169 < 3D))) break;
InvokeC(InvokeC(t_168, "to", ref _ic[72], ((V)(200D)), NewObj(5).Put("armL", ((V)(75D))).Put("armR", ((V)(75D))).Put("lift", ((V)(1.2))).Put("sq", ((V)((-0.03)))).Put("wag", ((V)(14D))).V, ((V)("o"))), "to", ref _ic[73], ((V)(240D)), NewObj(5).Put("armL", ((V)(5D))).Put("armR", ((V)(5D))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.02))).Put("wag", ((V)((-14D)))).V, ((V)("io")));
i_169++;
}
}
InvokeC(t_168, "e", ref _ic[74], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(3D)));
InvokeC(t_168, "to", ref _ic[75], ((V)(260D)), NewObj(6).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("wag", ((V)(0D))).Put("nk", ((V)(0.5))).Put("pitch", ((V)(0D))).Put("ly", ((V)(0D))).V, ((V)("io")));
Call(jump_19, V.Undef, t_168, NewObj(5).Put("h", ((V)(3D))).Put("ant", ((V)(160D))).Put("up", ((V)(200D))).Put("c", ((V)(0.1))).Put("arm", ((V)(0D))).V);
return Call(loopN_26, V.Undef, InvokeC(t_168, "rest", ref _ic[76], ((V)(320D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Lifts its head with a big smile, flaps both front flippers three times like a swim stroke (bubbles!), then a little hop.")))).Put("surprised", Arr(Call(Fn((V _arrowThis177, int _argc171, V _a173, V _a174, V _a175, V _a176, V[] _rest172) => {
V t_178 = default;
t_178 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_178, "wait", ref _ic[77], ((V)(150D))), "to", ref _ic[78], ((V)(80D)), NewObj(8).Put("wide", ((V)(1D))).Put("open", ((V)(0.5))).Put("mw", ((V)(0.7))).Put("nk", ((V)(0.8))).Put("armL", ((V)(95D))).Put("armR", ((V)(95D))).Put("lift", ((V)(2.5))).Put("sq", ((V)((-0.08)))).V, ((V)("o"))), "e", ref _ic[79], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D)));
InvokeC(InvokeC(t_178, "to", ref _ic[80], ((V)(180D)), NewObj(5).Put("lift", ((V)(0D))).Put("sq", ((V)(0.08))).Put("nk", ((V)((-0.3)))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).V, ((V)("i"))), "to", ref _ic[81], ((V)(200D)), NewObj(1).Put("sq", ((V)(0D))).V, ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_178, "to", ref _ic[82], ((V)(260D)), NewObj(1).Put("lx", ((V)((-0.9)))).V, ((V)("io"))), "wait", ref _ic[83], ((V)(200D))), "to", ref _ic[84], ((V)(300D)), NewObj(1).Put("lx", ((V)(0.9))).V, ((V)("io"))), "wait", ref _ic[85], ((V)(200D))), "to", ref _ic[86], ((V)(220D)), NewObj(2).Put("lx", ((V)(0D))).Put("wide", ((V)(0.3))).V, ((V)("io")));
InvokeC(t_178, "to", ref _ic[87], ((V)(320D)), NewObj(8).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("nk", ((V)(0.2))).Put("wide", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, ((V)("io")));
return InvokeC(InvokeC(t_178, "rest", ref _ic[88], ((V)(420D))), "done", ref _ic[89]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Eyes pop and both flippers fly up, it plops back down with its neck tucked, looks left and right, then relaxes with a smile.")))).Put("squish", Arr(Call(Fn((V _arrowThis185, int _argc179, V _a181, V _a182, V _a183, V _a184, V[] _rest180) => {
V t_186 = default;
t_186 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_186, "to", ref _ic[90], ((V)(150D)), NewObj(2).Put("sq", ((V)((-0.04)))).Put("nk", ((V)(0.2))).V, ((V)("o"))), "to", ref _ic[91], ((V)(320D)), NewObj(8).Put("sq", ((V)(0.3))).Put("armL", ((V)((-25D)))).Put("armR", ((V)((-25D)))).Put("footL", ((V)(3D))).Put("footR", ((V)(3D))).Put("nk", ((V)((-0.4)))).Put("hap", ((V)(0.9))).Put("close", ((V)(0.6))).V, ((V)("io"))), "wait", ref _ic[92], ((V)(300D)));
InvokeC(InvokeC(InvokeC(t_186, "to", ref _ic[93], ((V)(140D)), NewObj(9).Put("sq", ((V)((-0.14)))).Put("nk", ((V)(1D))).Put("armL", ((V)(70D))).Put("armR", ((V)(70D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("close", ((V)(0D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).V, ((V)("o"))), "e", ref _ic[94], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(3D))), "to", ref _ic[95], ((V)(200D)), NewObj(4).Put("sq", ((V)(0.06))).Put("nk", ((V)(0.4))).Put("armL", ((V)(10D))).Put("armR", ((V)(10D))).V, ((V)("io")));
Call(jelly_23, V.Undef, t_186, ((V)(0.5)), ((V)(3D)), ((V)(300D)), ((V)("nk")));
InvokeC(t_186, "to", ref _ic[96], ((V)(200D)), NewObj(7).Put("nk", ((V)(0D))).Put("sq", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("hap", ((V)(0D))).V, ((V)("io")));
return Call(loopN_26, V.Undef, t_186);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed flat with its flippers splayed out; let go and it boings up with both flippers raised, its neck wobbling.")))).Put("quirk", Arr(Call(Fn((V _arrowThis193, int _argc187, V _a189, V _a190, V _a191, V _a192, V[] _rest188) => {
V t_194 = default;
t_194 = Call(TL_17, V.Undef);
InvokeC(t_194, "to", ref _ic[97], ((V)(500D)), NewObj(4).Put("close", ((V)(1D))).Put("smile", ((V)(1D))).Put("nk", ((V)(0.5))).Put("pitch", ((V)(0.06))).V, ((V)("io")));
{
double i_195 = 0;
i_195 = 0D;
while (true) {
if (!((i_195 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_194, "to", ref _ic[98], ((V)(520D)), NewObj(6).Put("armL", ((V)(60D))).Put("armR", ((V)(60D))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).Put("lift", ((V)(0.8))).Put("tilt", ((V)((NumTruthy((i_195 % 2D)) ? 2D : (-2D))))).V, ((V)("io"))), "to", ref _ic[99], ((V)(620D)), NewObj(6).Put("armL", ((V)((-10D)))).Put("armR", ((V)((-10D)))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).V, ((V)("io"))), "e", ref _ic[100], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(1D)));
i_195++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_194, "to", ref _ic[101], ((V)(300D)), NewObj(1).Put("close", ((V)(0.4))).V, ((V)("io"))), "to", ref _ic[102], ((V)(140D)), NewObj(1).Put("close", ((V)(1D))).V, ((V)("i"))), "to", ref _ic[103], ((V)(300D)), NewObj(2).Put("close", ((V)(0D))).Put("hap", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[104], ((V)(400D)), NewObj(4).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("nk", ((V)(0D))).Put("pitch", ((V)(0D))).V, ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_194, "wait", ref _ic[105], ((V)(300D))), "rest", ref _ic[106], ((V)(450D))), "done", ref _ic[107]);
return default;
}, 0, "", true), V.Undef), ((V)("Sea Dream")), ((V)("Closes its eyes and dreams of the sea: three slow swimming strokes with its big flippers, bubbles rising, a slow blink.")))).Put("press", NewObj(3).Put("sq", ((V)(0.1))).Put("armL", ((V)((-12D)))).Put("armR", ((V)((-12D)))).V).Put("rel", NewObj(3).Put("dur", ((V)(1000D))).Put("k", NewObj(4).Put("nk", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(1D)), ((V)("o"))), Arr(((V)(420D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(270D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))))).Put("armL", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(60D)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io"))))).Put("armR", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(60D)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io"))))).V).Put("em", Arr(Arr(((V)("bubble")), ((V)("head")), ((V)(3D))))).V).Put("look", Call(Fn((V _arrowThis203, int _argc197, V _a199, V _a200, V _a201, V _a202, V[] _rest198) => {
V t_204 = default;
t_204 = Call(TL_17, V.Undef);
InvokeC(t_204, "to", ref _ic[108], ((V)(320D)), NewObj(1).Put("nk", ((V)(0.5))).V, ((V)("io")));
Call(look_20, V.Undef, t_204, ((V)(0D)), ((V)((-0.6))), NewObj(1).Put("k", ((V)(0.7))).V);
InvokeC(t_204, "wait", ref _ic[109], ((V)(700D)));
Call(look_20, V.Undef, t_204, ((V)((-0.6))), ((V)(0.6)), NewObj(3).Put("k", ((V)(0.7))).Put("d1", ((V)(210D))).Put("d2", ((V)(250D))).V);
InvokeC(t_204, "wait", ref _ic[110], ((V)(700D)));
Call(look_20, V.Undef, t_204, ((V)(0.6)), ((V)(0D)), NewObj(1).Put("k", ((V)(0.7))).V);
return InvokeC(InvokeC(InvokeC(t_204, "to", ref _ic[111], ((V)(320D)), NewObj(1).Put("nk", ((V)(0D))).V, ((V)("io"))), "rest", ref _ic[112], ((V)(300D))), "done", ref _ic[113], NewObj(2).Put("soft", ((V)(0.4))).Put("stretch", ((V)(0D))).V);
return default;
}, 0, "", true), V.Undef)).V).V;
DANCES_33 = NewObj(2).Put("shelly", Arr(Call(Fn((V _arrowThis211, int _argc205, V _a207, V _a208, V _a209, V _a210, V[] _rest206) => {
V t_212 = default;
double d_213 = 0;
double V_214 = 0;
V s0_215 = default;
double END_216 = 0;
double RUN_217 = 0;
double TOT_218 = 0;
double nW_219 = 0;
V sk_220 = default;
V sk2_221 = default;
t_212 = Call(TL_17, V.Undef, NewObj(2).Put("smile", ((V)(0.9))).Put("hap", ((V)(1D))).V);
d_213 = 1D;
InvokeC(InvokeC(t_212, "to", ref _ic[114], ((V)(220D)), NewObj(3).Put("nk", ((V)(0.9))).Put("sq", ((V)((-0.04)))).Put("hap", ((V)(0.6))).V, ((V)("o"))), "to", ref _ic[115], ((V)(160D)), NewObj(3).Put("nk", ((V)(0.6))).Put("pitch", ((V)((-0.08)))).Put("sq", ((V)(0.03))).V, ((V)("io")));
Call(duck_28, V.Undef, t_212, NewObj(2).Put("hap", ((V)(1D))).Put("pitch", ((V)(0D))).V);
InvokeC(t_212, "e", ref _ic[116], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(3D)));
InvokeC(t_212, "wait", ref _ic[117], ((V)(140D)));
InvokeC(t_212, "to", ref _ic[118], ((V)(75D)), NewObj(3).Put("tilt", ((V)((1.5 * d_213)))).Put("lean", ((V)((0.4 * d_213)))).Put("sq", ((V)(0.03))).V, ((V)("io")));
InvokeC(t_212, "to", ref _ic[119], ((V)(155D)), NewObj(6).Put("sq", ((V)(0.14))).Put("spin", ((V)(((-32D) * d_213)))).Put("turn", ((V)(((-0.12) * d_213)))).Put("tilt", ((V)(((-3D) * d_213)))).Put("lean", ((V)(((-1D) * d_213)))).Put("wag", ((V)((14D * d_213)))).V, ((V)("o")));
InvokeC(t_212, "to", ref _ic[120], ((V)(100D)), NewObj(2).Put("sq", ((V)(0.16))).Put("spin", ((V)(((-36D) * d_213)))).V, ((V)("io")));
V_214 = 1980D;
s0_215 = GetC(t_212, "t", ref _ic[121]);
END_216 = (59D * 360D);
RUN_217 = Round(((((END_216 + 18D) - 40D) / V_214) * 1000D));
TOT_218 = ((50D + RUN_217) + 200D);
InvokeC(InvokeC(InvokeC(t_212, "to", ref _ic[122], ((V)(50D)), NewObj(5).Put("sblur", ((V)(0.5))).Put("sq", ((V)((-0.1)))).Put("turn", ((V)(0D))).Put("tilt", ((V)((4D * d_213)))).Put("lean", ((V)((0.6 * d_213)))).V, ((V)("l"))), "to", ref _ic[123], ((V)(110D)), NewObj(4).Put("sq", ((V)(0.08))).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).Put("wag", ((V)(0D))).V, ((V)("o"))), "to", ref _ic[124], ((V)(160D)), NewObj(1).Put("sq", ((V)(0.04))).V, ((V)("io")));
InvokeC(InvokeC(t_212, "at", ref _ic[125], s0_215), "e", ref _ic[126], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D)));
InvokeC(t_212, "at", ref _ic[127], Add(s0_215, ((V)(250D))));
nW_219 = System.Math.Floor(((TOT_218 - 750D) / 400D));
{
double i_222 = 0;
i_222 = 0D;
while (true) {
if (!((i_222 < nW_219))) break;
double g_224 = 0;
double w_225 = 0;
g_224 = (Min(1D, (i_222 / 3D)) * ((i_222 > (nW_219 - 4D)) ? ((nW_219 - i_222) / 4D) : 1D));
w_225 = (2D + (4D * g_224));
InvokeC(InvokeC(t_212, "to", ref _ic[128], ((V)(200D)), NewObj(2).Put("tilt", ((V)(w_225))).Put("lean", ((V)((w_225 * 0.5)))).V, ((V)("io"))), "to", ref _ic[129], ((V)(200D)), NewObj(2).Put("tilt", ((V)((-w_225)))).Put("lean", ((V)(((-w_225) * 0.5)))).V, ((V)("io")));
i_222++;
}
}
InvokeC(t_212, "to", ref _ic[130], ((V)(300D)), NewObj(2).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).V, ((V)("io")));
InvokeC(Arr(((V)(3200D)), ((V)(8200D))), "forEach", ref _ic[132], Fn((V _arrowThis233, int _argc226, V h_232, V _a229, V _a230, V _a231, V[] _rest227) => {
InvokeC(t_212, "at", ref _ic[131], Add(s0_215, h_232));
Call(jump_19, V.Undef, t_212, NewObj(6).Put("h", ((V)(5D))).Put("ant", ((V)(140D))).Put("up", ((V)(220D))).Put("c", ((V)(0.1))).Put("arm", ((V)(0D))).Put("ev", Arr(Arr(((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(3D))))).V);
return default;
}, 1, "", true));
{
double k_234 = 0;
k_234 = 0D;
while (true) {
if (!(((k_234 * 400D) < (TOT_218 - 300D)))) break;
InvokeC(InvokeC(t_212, "at", ref _ic[133], Add(Add(s0_215, ((V)(250D))), ((V)((k_234 * 400D))))), "e", ref _ic[134], ((V)("emit")), ((V)((NumTruthy((k_234 % 2D)) ? "spark" : "dust"))), ((V)("body")), ((V)((NumTruthy((k_234 % 2D)) ? 2D : 1D))));
k_234++;
}
}
InvokeC(InvokeC(t_212, "at", ref _ic[135], Add(Add(s0_215, ((V)(50D))), ((V)(RUN_217)))), "to", ref _ic[136], ((V)(200D)), NewObj(2).Put("sblur", ((V)(0D))).Put("sq", ((V)(0.12))).V, ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_212, "at", ref _ic[137], s0_215), "to", ref _ic[138], ((V)(50D)), NewObj(1).Put("spin", ((V)((40D * d_213)))).V, ((V)("l"))), "to", ref _ic[139], ((V)(RUN_217)), NewObj(1).Put("spin", ((V)(((END_216 + 18D) * d_213)))).V, ((V)("l"))), "to", ref _ic[140], ((V)(200D)), NewObj(1).Put("spin", ((V)((END_216 * d_213)))).V, ((V)("o"))), "to", ref _ic[141], ((V)(1D)), NewObj(1).Put("spin", ((V)(0D))).V, ((V)("l")));
InvokeC(t_212, "at", ref _ic[142], Add(Add(s0_215, ((V)(TOT_218))), ((V)(60D))));
Call(popOut_29, V.Undef, t_212, NewObj(5).Put("cross", ((V)(1D))).Put("open", ((V)(0.4))).Put("hap", ((V)(0D))).Put("smile", ((V)(0.4))).Put("wide", ((V)(0.4))).V);
InvokeC(InvokeC(t_212, "at", ref _ic[143], Add(Add(s0_215, ((V)(TOT_218))), ((V)(120D)))), "to", ref _ic[144], ((V)(320D)), NewObj(1).Put("dz", ((V)(1D))).V, ((V)("o")));
InvokeC(Invoke(t_212, "osc", ((V)(1500D)), ((V)(3D)), NewObj(5).Put("htilt", ((V)(10D))).Put("tilt", ((V)(3.5))).Put("nk", ((V)(0.6))).Put("x", ((V)(1.2))).Put("hyaw", ((V)(0.12))).V, NewObj(5).Put("htilt", ((V)((-10D)))).Put("tilt", ((V)((-3.5)))).Put("nk", ((V)(0.15))).Put("x", ((V)((-1.2)))).Put("hyaw", ((V)((-0.12)))).V, ((V)("io"))), "to", ref _ic[145], ((V)(220D)), NewObj(5).Put("htilt", ((V)(0D))).Put("tilt", ((V)(0D))).Put("x", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("nk", ((V)(0.3))).V, ((V)("io")));
sk_220 = GetC(t_212, "t", ref _ic[146]);
Call(shake_21, V.Undef, t_212, NewObj(6).Put("P", ((V)(115D))).Put("env", Arr(((V)(0.7)), ((V)(1D)), ((V)(0.55)), ((V)(0.2)))).Put("head", ((V)(0.3))).Put("roll", ((V)(5D))).Put("ear", ((V)(0D))).Put("chest", ((V)(0.05))).V);
sk2_221 = GetC(t_212, "t", ref _ic[147]);
InvokeC(InvokeC(InvokeC(t_212, "at", ref _ic[148], Add(sk_220, ((V)(150D)))), "to", ref _ic[149], ((V)((ToNum(sk2_221) - ToNum(sk_220)))), NewObj(1).Put("dz", ((V)(0D))).V, ((V)("io"))), "at", ref _ic[150], sk2_221);
InvokeC(t_212, "to", ref _ic[151], ((V)(220D)), NewObj(5).Put("cross", ((V)(0D))).Put("wide", ((V)(0D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.45))).V, ((V)("io")));
InvokeC(t_212, "wait", ref _ic[152], ((V)(200D)));
return InvokeC(InvokeC(t_212, "rest", ref _ic[153], ((V)(260D))), "loop", ref _ic[154], NewObj(2).Put("stretch", ((V)(0.6))).Put("whip", ((V)(1D))).V);
return default;
}, 0, "", true), V.Undef), ((V)("Shell Spin")), ((V)("Ducks into her shell, then gets ready like a pirouette (the shell coils the other way and holds), whips round with a blur - and keeps spinning super fast (5.5 turns a second) for over 10 seconds like a spinning top (two hops along the way), lands facing you, pops out dizzy and cross-eyed with cartoon stars circling over her head, shakes it off - and goes again, until you stop her.")))).Put("seaturtle", Arr(Call(Fn((V _arrowThis242, int _argc236, V _a238, V _a239, V _a240, V _a241, V[] _rest237) => {
V t_243 = default;
V stroke2_244 = default;
t_243 = Call(TL_17, V.Undef, NewObj(2).Put("smile", ((V)(0.9))).Put("hap", ((V)(1D))).V);
stroke2_244 = Fn((V _arrowThis254, int _argc245, V dur_251, V x_252, V tl_253, V _a250, V[] _rest246) => {
return InvokeC(InvokeC(t_243, "to", ref _ic[155], ((V)((ToNum(dur_251) * 0.45))), NewObj(8).Put("armL", ((V)(85D))).Put("armR", ((V)(85D))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).Put("lift", ((V)(1.4))).Put("x", x_252).Put("tilt", tl_253).Put("nk", ((V)(0.6))).V, ((V)("o"))), "to", ref _ic[156], ((V)((ToNum(dur_251) * 0.55))), NewObj(6).Put("armL", ((V)((-8D)))).Put("armR", ((V)((-8D)))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lift", ((V)(0D))).Put("nk", ((V)(0.3))).V, ((V)("io")));
}, 3, "", true);
InvokeC(InvokeC(t_243, "to", ref _ic[157], ((V)(300D)), NewObj(2).Put("nk", ((V)(0.7))).Put("pitch", ((V)(0.08))).V, ((V)("io"))), "e", ref _ic[158], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D)));
Call(stroke2_244, V.Undef, ((V)(900D)), ((V)((-4D))), ((V)((-4D))));
Call(stroke2_244, V.Undef, ((V)(900D)), ((V)((-7D))), ((V)((-5D))));
InvokeC(t_243, "e", ref _ic[159], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D)));
Call(stroke2_244, V.Undef, ((V)(900D)), ((V)(4D)), ((V)(4D)));
Call(stroke2_244, V.Undef, ((V)(900D)), ((V)(7D)), ((V)(5D)));
InvokeC(t_243, "e", ref _ic[160], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(2D)));
InvokeC(InvokeC(InvokeC(t_243, "to", ref _ic[161], ((V)(500D)), NewObj(5).Put("x", ((V)(0D))).Put("tilt", ((V)((-14D)))).Put("lean", ((V)((-4D)))).Put("armL", ((V)(90D))).Put("armR", ((V)((-10D)))).V, ((V)("io"))), "to", ref _ic[162], ((V)(700D)), NewObj(4).Put("tilt", ((V)(14D))).Put("lean", ((V)(4D))).Put("armL", ((V)((-10D)))).Put("armR", ((V)(90D))).V, ((V)("io"))), "to", ref _ic[163], ((V)(500D)), NewObj(4).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).V, ((V)("io")));
{
double i_255 = 0;
i_255 = 0D;
while (true) {
if (!((i_255 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_243, "to", ref _ic[164], ((V)(220D)), NewObj(2).Put("armR", ((V)(100D))).Put("hyaw", ((V)(0.2))).V, ((V)("o"))), "to", ref _ic[165], ((V)(220D)), NewObj(1).Put("armR", ((V)(60D))).V, ((V)("io"))), "to", ref _ic[166], ((V)(220D)), NewObj(1).Put("armR", ((V)(100D))).V, ((V)("io"))), "to", ref _ic[167], ((V)(240D)), NewObj(2).Put("armR", ((V)(0D))).Put("hyaw", ((V)(0D))).V, ((V)("io")));
i_255++;
}
}
InvokeC(t_243, "to", ref _ic[168], ((V)(700D)), NewObj(2).Put("spin", ((V)(90D))).Put("nk", ((V)(0.8))).V, ((V)("io")));
Call(stroke2_244, V.Undef, ((V)(800D)), ((V)(0D)), ((V)(0D)));
Call(stroke2_244, V.Undef, ((V)(800D)), ((V)(0D)), ((V)(0D)));
InvokeC(t_243, "to", ref _ic[169], ((V)(700D)), NewObj(2).Put("spin", ((V)(0D))).Put("nk", ((V)(0.4))).V, ((V)("io")));
InvokeC(InvokeC(InvokeC(t_243, "to", ref _ic[170], ((V)(1400D)), NewObj(7).Put("spin", ((V)(360D))).Put("armL", ((V)(50D))).Put("armR", ((V)(50D))).Put("footL", ((V)(3D))).Put("footR", ((V)(3D))).Put("lift", ((V)(2D))).Put("nk", ((V)(0.9))).V, ((V)("io"))), "e", ref _ic[171], ((V)("emit")), ((V)("bubble")), ((V)("body")), ((V)(4D))), "to", ref _ic[172], ((V)(1D)), NewObj(1).Put("spin", ((V)(0D))).V, ((V)("l")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_243, "to", ref _ic[173], ((V)(400D)), NewObj(6).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lift", ((V)(0D))).Put("nk", ((V)(0.3))).V, ((V)("io"))), "to", ref _ic[174], ((V)(200D)), NewObj(1).Put("winkL", ((V)(1D))).V, ((V)("o"))), "wait", ref _ic[175], ((V)(250D))), "to", ref _ic[176], ((V)(200D)), NewObj(1).Put("winkL", ((V)(0D))).V, ((V)("io"))), "e", ref _ic[177], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return InvokeC(InvokeC(t_243, "rest", ref _ic[178], ((V)(400D))), "loop", ref _ic[179], NewObj(1).Put("stretch", ((V)(0.6))).V);
return default;
}, 0, "", true), V.Undef), ((V)("Ocean Glide")), ((V)("Swims on the spot: gliding strokes to the left and right with its big flippers, a slow graceful roll, waves a flipper at you, turns to show its side as it swims past, a dreamy full turn on the current, bubbles all along, then a wink.")))).V;
InvokeC(KEYS_8, "forEach", ref _ic[180], Fn((V _arrowThis264, int _argc257, V k_263, V _a260, V _a261, V _a262, V[] _rest258) => {
Set(GetK(MOVES_32, k_263), "dance", GetK(DANCES_33, k_263));
return default;
}, 1, "", true));
Call(install_25, V.Undef, MOVES_32, CARDS_31);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_292 => Fn((V _self265, int _argc266, V _a268, V _a269, V _a270, V _a271, V[] _rest267) => {
V R_272 = default;
V S_273 = default;
V o_274 = default;
V jump_275 = default;
V shake_276 = default;
V jelly_277 = default;
V see_278 = default;
V unsee_279 = default;
V giggle_280 = default;
V sniff_281 = default;
V lick_282 = default;
V leanIn_283 = default;
V para_284 = default;
V build_285 = default;
V duck_286 = default;
V popOut_287 = default;
V tasteHeart_288 = default;
V BODY_289 = default;
V RE_290 = default;
V TXT_291 = default;
if (_self265.IsNullish) _self265 = GlobalV;
R_272 = GetC(G("window"), "RiveRig", ref _ic[181]);
if ((((!(Truthy(R_272)) || !(Truthy(GetC(R_272, "POKELIB", ref _ic[182])))) || !(Truthy(GetC(R_272, "oceanV", ref _ic[183])))) || !(Truthy(GetC(GetC(R_272, "STATES", ref _ic[184]), "poke_head", ref _ic[185]))))) {
Call(G("setTimeout"), V.Undef, boot_292.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_272, "oceanPokeV", ref _ic[186]))) {
return default;
}
Set(R_272, "oceanPokeV", ((V)(1D)));
{ V _t293 = GetC(R_272, "PETLIB", ref _ic[187]);
if (_t293.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t293));
{ V _t294 = Get(_t293, "S");
S_273 = _t294; }
{ V _t295 = Get(_t293, "o");
o_274 = _t295; }
{ V _t296 = Get(_t293, "jump");
jump_275 = _t296; }
{ V _t297 = Get(_t293, "shake");
shake_276 = _t297; }
{ V _t298 = Get(_t293, "jelly");
jelly_277 = _t298; } }
{ V _t299 = GetC(R_272, "POKELIB", ref _ic[188]);
if (_t299.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t299));
{ V _t300 = Get(_t299, "see");
see_278 = _t300; }
{ V _t301 = Get(_t299, "unsee");
unsee_279 = _t301; }
{ V _t302 = Get(_t299, "giggle");
giggle_280 = _t302; }
{ V _t303 = Get(_t299, "sniff");
sniff_281 = _t303; }
{ V _t304 = Get(_t299, "lick");
lick_282 = _t304; }
{ V _t305 = Get(_t299, "leanIn");
leanIn_283 = _t305; }
{ V _t306 = Get(_t299, "para");
para_284 = _t306; }
{ V _t307 = Get(_t299, "build");
build_285 = _t307; } }
duck_286 = Fn((V _arrowThis316, int _argc308, V t_314, V a_315, V _a312, V _a313, V[] _rest309) => {
return InvokeC(InvokeC(InvokeC(t_314, "to", ref _ic[189], ((V)(110D)), NewObj(2).Put("nk", ((V)(0.3))).Put("wide", ((V)(0.6))).V, ((V)("o"))), "to", ref _ic[190], ((V)(120D)), NewObj(4).Put("hid", (a_315.IsNullish ? ((V)(1D)) : a_315)).Put("sq", ((V)(0.12))).Put("wide", ((V)(0D))).Put("nk", ((V)(0D))).V, ((V)("o"))), "to", ref _ic[191], ((V)(150D)), NewObj(1).Put("sq", ((V)(0.05))).V, ((V)("io")));
}, 2, "", true);
popOut_287 = Fn((V _arrowThis324, int _argc317, V t_323, V _a320, V _a321, V _a322, V[] _rest318) => {
return InvokeC(InvokeC(InvokeC(t_323, "to", ref _ic[192], ((V)(160D)), NewObj(3).Put("hid", ((V)(0D))).Put("nk", ((V)(1D))).Put("sq", ((V)((-0.05)))).V, ((V)("o"))), "to", ref _ic[193], ((V)(220D)), NewObj(2).Put("nk", ((V)(0.2))).Put("sq", ((V)(0.03))).V, ((V)("io"))), "to", ref _ic[194], ((V)(220D)), NewObj(2).Put("nk", ((V)(0D))).Put("sq", ((V)(0D))).V, ((V)("io")));
}, 1, "", true);
tasteHeart_288 = Fn((V _arrowThis332, int _argc325, V t_331, V _a328, V _a329, V _a330, V[] _rest326) => {
Call(lick_282, V.Undef, t_331, ((V)(2D)));
return InvokeC(InvokeC(InvokeC(InvokeC(t_331, "to", ref _ic[195], ((V)(220D)), NewObj(2).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, ((V)("io"))), "e", ref _ic[196], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _ic[197], ((V)(320D))), "to", ref _ic[198], ((V)(220D)), NewObj(2).Put("hap", ((V)(0D))).Put("smile", ((V)(0D))).V, ((V)("io")));
return default;
}, 1, "", true);
BODY_289 = NewObj(2).Put("shelly", NewObj(5).Put("ear", ((V)(0D))).Put("tail", ((V)(1D))).Put("noWalk", ((V)(1D))).Put("earTap", Arr(((V)(33D)), ((V)(37D)))).Put("lbl", NewObj(7).Put("ear", ((V)("shell top"))).Put("head", ((V)("Head"))).Put("nose", ((V)("Nose"))).Put("belly", ((V)("Belly shell"))).Put("side", ((V)("shell"))).Put("foot", ((V)("flipper"))).Put("tail", ((V)("Little tail"))).V).V).Put("seaturtle", NewObj(5).Put("ear", ((V)(0D))).Put("tail", ((V)(1D))).Put("noWalk", ((V)(1D))).Put("earTap", Arr(((V)(33D)), ((V)(37D)))).Put("lbl", NewObj(7).Put("ear", ((V)("shell top"))).Put("head", ((V)("Head"))).Put("nose", ((V)("Nose"))).Put("belly", ((V)("Belly shell"))).Put("side", ((V)("shell"))).Put("foot", ((V)("flipper"))).Put("tail", ((V)("Little tail"))).V).V).V;
RE_290 = NewObj(2).Put("shelly", NewObj(9).Put("head", Fn((V _arrowThis341, int _argc333, V t_339, V s_340, V _a337, V _a338, V[] _rest334) => {
Call(duck_286, V.Undef, t_339);
InvokeC(InvokeC(InvokeC(t_339, "wait", ref _ic[199], ((V)(500D))), "to", ref _ic[200], ((V)(300D)), NewObj(3).Put("hid", ((V)(0.55))).Put("lx", ((V)(0D))).Put("ly", ((V)((-0.6)))).V, ((V)("io"))), "wait", ref _ic[201], ((V)(300D)));
Call(popOut_287, V.Undef, t_339);
Call(giggle_280, V.Undef, t_339, ((V)(2D)));
return default;
}, 2, "head", true)).Put("ear", Fn((V _arrowThis350, int _argc342, V t_348, V s_349, V _a346, V _a347, V[] _rest343) => {
V k_351 = default;
k_351 = Call(S_273, V.Undef, s_349);
InvokeC(InvokeC(InvokeC(t_348, "to", ref _ic[202], ((V)(80D)), NewObj(2).Put("tilt", ((V)((ToNum(s_349) * 4D)))).Put("sq", ((V)(0.05))).V, ((V)("o"))), "to", ref _ic[203], ((V)(260D)), NewObj(2).Put("tilt", ((V)(((-ToNum(s_349)) * 2D)))).Put("sq", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[204], ((V)(200D)), NewObj(1).Put("tilt", ((V)(0D))).V, ((V)("io")));
Call(see_278, V.Undef, t_348, ((V)("ear")), s_349, ((V)(250D)));
InvokeC(Invoke(InvokeC(t_348, "to", ref _ic[209], ((V)(260D)), NewObj(2).PutK(GetC(k_351, "arm", ref _ic[208]), ((V)(70D))).Put("nk", ((V)(0.3))).V, ((V)("io"))), "osc", ((V)(420D)), ((V)(2D)), NewObj(1).PutK(GetC(k_351, "arm", ref _ic[206]), ((V)(85D))).V, NewObj(1).PutK(GetC(k_351, "arm", ref _ic[207]), ((V)(65D))).V, ((V)("io"))), "to", ref _ic[210], ((V)(260D)), NewObj(1).PutK(GetC(k_351, "arm", ref _ic[205]), ((V)(0D))).V, ((V)("io")));
Call(unsee_279, V.Undef, t_348);
Call(giggle_280, V.Undef, t_348, ((V)(1D)));
return default;
}, 2, "ear", true)).Put("nose", Fn((V _arrowThis360, int _argc352, V t_358, V s_359, V _a356, V _a357, V[] _rest353) => {
InvokeC(t_358, "to", ref _ic[211], ((V)(250D)), NewObj(2).Put("nk", ((V)(0.7))).Put("cross", ((V)(0D))).V, ((V)("io")));
Call(sniff_281, V.Undef, t_358, ((V)(2D)));
Call(tasteHeart_288, V.Undef, t_358);
InvokeC(t_358, "to", ref _ic[212], ((V)(250D)), NewObj(1).Put("nk", ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "nose", true)).Put("eye", Fn((V _arrowThis369, int _argc361, V t_367, V s_368, V _a365, V _a366, V[] _rest362) => {
V k_370 = default;
k_370 = Call(S_273, V.Undef, s_368);
InvokeC(InvokeC(InvokeC(InvokeC(t_367, "e", ref _ic[215], ((V)("blink2"))), "to", ref _ic[216], ((V)(200D)), NewObj(2).PutK(GetC(k_370, "wink", ref _ic[214]), ((V)(1D))).Put("nk", ((V)((-0.3)))).V, ((V)("io"))), "wait", ref _ic[217], ((V)(250D))), "to", ref _ic[218], ((V)(220D)), NewObj(2).PutK(GetC(k_370, "wink", ref _ic[213]), ((V)(0D))).Put("nk", ((V)(0D))).V, ((V)("io")));
Call(shake_276, V.Undef, t_367, NewObj(5).Put("P", ((V)(110D))).Put("env", Arr(((V)(0.5)), ((V)(0.8)), ((V)(0.4)))).Put("head", ((V)(0.22))).Put("roll", ((V)(3D))).Put("ear", ((V)(0D))).V);
return default;
}, 2, "eye", true)).Put("cheek", Fn((V _arrowThis379, int _argc371, V t_377, V s_378, V _a375, V _a376, V[] _rest372) => {
Call(leanIn_283, V.Undef, t_377, s_378);
return default;
}, 2, "cheek", true)).Put("belly", Fn((V _arrowThis388, int _argc380, V t_386, V s_387, V _a384, V _a385, V[] _rest381) => {
V a_389 = default;
InvokeC(t_386, "to", ref _ic[219], ((V)(220D)), NewObj(3).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).V, ((V)("io")));
a_389 = GetC(t_386, "t", ref _ic[220]);
Call(giggle_280, V.Undef, t_386, ((V)(3D)), ((V)(0.9)));
Call(para_284, V.Undef, t_386, a_389, Fn((V _arrowThis397, int _argc390, V u_396, V _a393, V _a394, V _a395, V[] _rest391) => {
return InvokeC(Invoke(u_396, "osc", ((V)(1000D)), ((V)(3D)), NewObj(5).Put("footL", ((V)(3D))).Put("footR", ((V)(0D))).Put("armL", ((V)(30D))).Put("armR", ((V)(0D))).Put("tilt", ((V)(4D))).V, NewObj(5).Put("footL", ((V)(0D))).Put("footR", ((V)(3D))).Put("armL", ((V)(0D))).Put("armR", ((V)(30D))).Put("tilt", ((V)((-4D)))).V, ((V)("io"))), "to", ref _ic[221], ((V)(200D)), NewObj(5).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("tilt", ((V)(0D))).V, ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true)).Put("side", Fn((V _arrowThis406, int _argc398, V t_404, V s_405, V _a402, V _a403, V[] _rest399) => {
Call(duck_286, V.Undef, t_404, ((V)(0.75)));
InvokeC(InvokeC(InvokeC(t_404, "to", ref _ic[222], ((V)(420D)), NewObj(1).Put("spin", ((V)(((-ToNum(s_405)) * 70D)))).V, ((V)("io"))), "wait", ref _ic[223], ((V)(150D))), "to", ref _ic[224], ((V)(460D)), NewObj(1).Put("spin", ((V)(0D))).V, ((V)("io")));
Call(popOut_287, V.Undef, t_404);
Call(see_278, V.Undef, t_404, ((V)("side")), s_405, ((V)(200D)));
Call(unsee_279, V.Undef, t_404, ((V)(300D)));
return default;
}, 2, "side", true)).Put("foot", Fn((V _arrowThis415, int _argc407, V t_413, V s_414, V _a411, V _a412, V[] _rest408) => {
V k_416 = default;
k_416 = Call(S_273, V.Undef, s_414);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_413, "to", ref _ic[228], ((V)(100D)), NewObj(2).PutK(GetC(k_416, "foot", ref _ic[227]), ((V)(0D))).Put("hid", ((V)(0.4))).V, ((V)("o"))), "wait", ref _ic[229], ((V)(250D))), "to", ref _ic[230], ((V)(160D)), NewObj(2).Put("hid", ((V)(0D))).PutK(GetC(k_416, "foot", ref _ic[226]), ((V)(3D))).V, ((V)("o"))), "to", ref _ic[231], ((V)(120D)), NewObj(2).PutK(GetC(k_416, "foot", ref _ic[225]), ((V)(0D))).Put("sq", ((V)(0.06))).V, ((V)("i"))), "e", ref _ic[232], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(1D))), "to", ref _ic[233], ((V)(150D)), NewObj(1).Put("sq", ((V)(0D))).V, ((V)("io")));
Call(see_278, V.Undef, t_413, ((V)("foot")), s_414, ((V)(200D)));
Call(unsee_279, V.Undef, t_413);
return default;
}, 2, "foot", true)).Put("tail", Fn((V _arrowThis425, int _argc417, V t_423, V s_424, V _a421, V _a422, V[] _rest418) => {
InvokeC(Invoke(t_423, "osc", ((V)(600D)), ((V)(3D)), NewObj(1).Put("wag", ((V)(26D))).V, NewObj(1).Put("wag", ((V)((-26D)))).V, ((V)("io"))), "to", ref _ic[234], ((V)(150D)), NewObj(1).Put("wag", ((V)(0D))).V, ((V)("io")));
Call(see_278, V.Undef, t_423, ((V)("tail")), ((V)(1D)), ((V)(350D)));
Call(unsee_279, V.Undef, t_423, ((V)(380D)));
Call(giggle_280, V.Undef, t_423, ((V)(1D)));
return default;
}, 2, "tail", true)).V).Put("seaturtle", NewObj(9).Put("head", Fn((V _arrowThis434, int _argc426, V t_432, V s_433, V _a430, V _a431, V[] _rest427) => {
InvokeC(InvokeC(t_432, "to", ref _ic[235], ((V)(120D)), NewObj(3).Put("nk", ((V)((-0.4)))).Put("close", ((V)(0.7))).Put("sq", ((V)(0.06))).V, ((V)("o"))), "to", ref _ic[236], ((V)(260D)), NewObj(3).Put("nk", ((V)(0.5))).Put("close", ((V)(0D))).Put("sq", ((V)(0D))).V, ((V)("io")));
Call(giggle_280, V.Undef, t_432, ((V)(2D)));
InvokeC(InvokeC(t_432, "to", ref _ic[237], ((V)(260D)), NewObj(2).Put("armL", ((V)(50D))).Put("armR", ((V)(50D))).V, ((V)("o"))), "to", ref _ic[238], ((V)(300D)), NewObj(2).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "head", true)).Put("ear", Fn((V _arrowThis443, int _argc435, V t_441, V s_442, V _a439, V _a440, V[] _rest436) => {
V k_444 = default;
k_444 = Call(S_273, V.Undef, s_442);
InvokeC(InvokeC(InvokeC(t_441, "to", ref _ic[239], ((V)(80D)), NewObj(2).Put("tilt", ((V)((ToNum(s_442) * 4D)))).Put("sq", ((V)(0.05))).V, ((V)("o"))), "to", ref _ic[240], ((V)(260D)), NewObj(2).Put("tilt", ((V)(((-ToNum(s_442)) * 2D)))).Put("sq", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[241], ((V)(200D)), NewObj(1).Put("tilt", ((V)(0D))).V, ((V)("io")));
Call(see_278, V.Undef, t_441, ((V)("ear")), s_442, ((V)(250D)));
InvokeC(Invoke(InvokeC(t_441, "to", ref _ic[246], ((V)(260D)), NewObj(2).PutK(GetC(k_444, "arm", ref _ic[245]), ((V)(80D))).Put("nk", ((V)(0.4))).V, ((V)("io"))), "osc", ((V)(420D)), ((V)(2D)), NewObj(1).PutK(GetC(k_444, "arm", ref _ic[243]), ((V)(95D))).V, NewObj(1).PutK(GetC(k_444, "arm", ref _ic[244]), ((V)(70D))).V, ((V)("io"))), "to", ref _ic[247], ((V)(260D)), NewObj(1).PutK(GetC(k_444, "arm", ref _ic[242]), ((V)(0D))).V, ((V)("io")));
Call(unsee_279, V.Undef, t_441);
Call(giggle_280, V.Undef, t_441, ((V)(1D)));
return default;
}, 2, "ear", true)).Put("nose", Fn((V _arrowThis453, int _argc445, V t_451, V s_452, V _a449, V _a450, V[] _rest446) => {
InvokeC(t_451, "to", ref _ic[248], ((V)(250D)), NewObj(1).Put("nk", ((V)(0.8))).V, ((V)("io")));
Call(sniff_281, V.Undef, t_451, ((V)(2D)));
Call(tasteHeart_288, V.Undef, t_451);
InvokeC(t_451, "to", ref _ic[249], ((V)(250D)), NewObj(1).Put("nk", ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "nose", true)).Put("eye", Fn((V _arrowThis462, int _argc454, V t_460, V s_461, V _a458, V _a459, V[] _rest455) => {
V k_463 = default;
k_463 = Call(S_273, V.Undef, s_461);
InvokeC(InvokeC(InvokeC(InvokeC(t_460, "e", ref _ic[252], ((V)("blink2"))), "to", ref _ic[253], ((V)(200D)), NewObj(2).PutK(GetC(k_463, "wink", ref _ic[251]), ((V)(1D))).Put("nk", ((V)((-0.3)))).V, ((V)("io"))), "wait", ref _ic[254], ((V)(250D))), "to", ref _ic[255], ((V)(220D)), NewObj(2).PutK(GetC(k_463, "wink", ref _ic[250]), ((V)(0D))).Put("nk", ((V)(0D))).V, ((V)("io")));
Call(shake_276, V.Undef, t_460, NewObj(5).Put("P", ((V)(110D))).Put("env", Arr(((V)(0.5)), ((V)(0.8)), ((V)(0.4)))).Put("head", ((V)(0.22))).Put("roll", ((V)(3D))).Put("ear", ((V)(0D))).V);
return default;
}, 2, "eye", true)).Put("cheek", Fn((V _arrowThis472, int _argc464, V t_470, V s_471, V _a468, V _a469, V[] _rest465) => {
Call(leanIn_283, V.Undef, t_470, s_471);
return default;
}, 2, "cheek", true)).Put("belly", Fn((V _arrowThis481, int _argc473, V t_479, V s_480, V _a477, V _a478, V[] _rest474) => {
V a_482 = default;
InvokeC(t_479, "to", ref _ic[256], ((V)(220D)), NewObj(3).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).V, ((V)("io")));
a_482 = GetC(t_479, "t", ref _ic[257]);
Call(giggle_280, V.Undef, t_479, ((V)(3D)), ((V)(0.9)));
Call(para_284, V.Undef, t_479, a_482, Fn((V _arrowThis490, int _argc483, V u_489, V _a486, V _a487, V _a488, V[] _rest484) => {
return InvokeC(Invoke(u_489, "osc", ((V)(1000D)), ((V)(4D)), NewObj(5).Put("armL", ((V)(70D))).Put("armR", ((V)(10D))).Put("footL", ((V)(3D))).Put("footR", ((V)(0D))).Put("tilt", ((V)(3D))).V, NewObj(5).Put("armL", ((V)(10D))).Put("armR", ((V)(70D))).Put("footL", ((V)(0D))).Put("footR", ((V)(3D))).Put("tilt", ((V)((-3D)))).V, ((V)("io"))), "to", ref _ic[258], ((V)(200D)), NewObj(5).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("tilt", ((V)(0D))).V, ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true)).Put("side", Fn((V _arrowThis499, int _argc491, V t_497, V s_498, V _a495, V _a496, V[] _rest492) => {
InvokeC(InvokeC(InvokeC(t_497, "to", ref _ic[261], ((V)(380D)), NewObj(3).Put("spin", ((V)(((-ToNum(s_498)) * 40D)))).PutK(GetC(Call(S_273, V.Undef, ((V)((-ToNum(s_498))))), "arm", ref _ic[260]), ((V)(60D))).Put("nk", ((V)(0.3))).V, ((V)("io"))), "wait", ref _ic[262], ((V)(200D))), "to", ref _ic[263], ((V)(420D)), NewObj(3).Put("spin", ((V)(0D))).PutK(GetC(Call(S_273, V.Undef, ((V)((-ToNum(s_498))))), "arm", ref _ic[259]), ((V)(0D))).Put("nk", ((V)(0D))).V, ((V)("io")));
Call(see_278, V.Undef, t_497, ((V)("side")), s_498, ((V)(200D)));
Call(unsee_279, V.Undef, t_497, ((V)(300D)));
return default;
}, 2, "side", true)).Put("foot", Fn((V _arrowThis508, int _argc500, V t_506, V s_507, V _a504, V _a505, V[] _rest501) => {
V k_509 = default;
k_509 = Call(S_273, V.Undef, s_507);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_506, "to", ref _ic[268], ((V)(120D)), NewObj(1).PutK(GetC(k_509, "arm", ref _ic[267]), ((V)(90D))).V, ((V)("o"))), "osc", ((V)(500D)), ((V)(2D)), NewObj(1).PutK(GetC(k_509, "arm", ref _ic[265]), ((V)(60D))).V, NewObj(1).PutK(GetC(k_509, "arm", ref _ic[266]), ((V)(95D))).V, ((V)("io"))), "to", ref _ic[269], ((V)(220D)), NewObj(2).PutK(GetC(k_509, "arm", ref _ic[264]), ((V)(0D))).Put("sq", ((V)(0.05))).V, ((V)("i"))), "e", ref _ic[270], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(1D))), "to", ref _ic[271], ((V)(150D)), NewObj(1).Put("sq", ((V)(0D))).V, ((V)("io")));
Call(see_278, V.Undef, t_506, ((V)("foot")), s_507, ((V)(200D)));
Call(unsee_279, V.Undef, t_506);
return default;
}, 2, "foot", true)).Put("tail", Fn((V _arrowThis518, int _argc510, V t_516, V s_517, V _a514, V _a515, V[] _rest511) => {
InvokeC(Invoke(t_516, "osc", ((V)(600D)), ((V)(3D)), NewObj(3).Put("wag", ((V)(26D))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).V, NewObj(3).Put("wag", ((V)((-26D)))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[272], ((V)(150D)), NewObj(1).Put("wag", ((V)(0D))).V, ((V)("io")));
Call(see_278, V.Undef, t_516, ((V)("tail")), ((V)(1D)), ((V)(350D)));
Call(unsee_279, V.Undef, t_516, ((V)(380D)));
Call(giggle_280, V.Undef, t_516, ((V)(1D)));
return default;
}, 2, "tail", true)).V).V;
TXT_291 = NewObj(2).Put("shelly", NewObj(9).Put("head", ((V)("Boop! She ducks into her shell, peeks out and pops back out giggling."))).Put("ear", ((V)("Knock knock on her shell - it rocks, she looks up and pats the spot with a flipper."))).Put("nose", ((V)("Stretches her neck out to sniff your finger and licks it: a heart."))).Put("eye", ((V)("Blinks hard, tucks her neck a little, a small head shake."))).Put("cheek", ((V)("Leans her head into your finger."))).Put("belly", ((V)("Ticklish: giggles with her little legs kicking and her shell rocking."))).Put("side", ((V)("Tucks in and her shell turns away from the poke, then she turns back and peeks."))).Put("foot", ((V)("Pulls that flipper into her shell, then stomps it back down."))).Put("tail", ((V)("Her little tail wiggles, she looks back and giggles."))).V).Put("seaturtle", NewObj(9).Put("head", ((V)("Boop! Its head bobs down, it giggles and gives a happy flipper flap."))).Put("ear", ((V)("Tap on its shell - it rocks, looks up and pats the spot with a big flipper."))).Put("nose", ((V)("Stretches its neck out to sniff your finger and licks it: a heart."))).Put("eye", ((V)("Blinks hard, tucks its neck a little, a small head shake."))).Put("cheek", ((V)("Leans its head into your finger."))).Put("belly", ((V)("Ticklish: giggles while all four flippers paddle."))).Put("side", ((V)("Turns a little away from the poke with a flipper flap, then turns back and peeks."))).Put("foot", ((V)("Waves that big flipper, then pats it down on the ground."))).Put("tail", ((V)("Its little tail wiggles with the back flippers, it looks back and giggles."))).V).V;
Call(build_285, V.Undef, RE_290, TXT_291, BODY_289);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_535 => Fn((V _self519, int _argc520, V _a522, V _a523, V _a524, V _a525, V[] _rest521) => {
V R_526 = default;
V o_527 = default;
V jump_528 = default;
V EAR_529 = default;
V sniffF_530 = default;
V lipLick_531 = default;
V hearts_532 = default;
V buildAll_533 = default;
V CARDS_534 = default;
if (_self519.IsNullish) _self519 = GlobalV;
R_526 = GetC(G("window"), "RiveRig", ref _ic[273]);
if ((((!(Truthy(R_526)) || !(Truthy(GetC(R_526, "EATKIT", ref _ic[274])))) || !(Truthy(GetC(R_526, "oceanV", ref _ic[275])))) || !(Truthy(GetC(R_526, "EATLIB", ref _ic[276]))))) {
Call(G("setTimeout"), V.Undef, boot_535.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_526, "oceanEatV", ref _ic[277]))) {
return default;
}
Set(R_526, "oceanEatV", ((V)(1D)));
{ V _t536 = GetC(R_526, "PETLIB", ref _ic[278]);
if (_t536.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t536));
{ V _t537 = Get(_t536, "o");
o_527 = _t537; }
{ V _t538 = Get(_t536, "jump");
jump_528 = _t538; } }
{ V _t539 = GetC(R_526, "EATKIT", ref _ic[279]);
if (_t539.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t539));
{ V _t540 = Get(_t539, "EAR");
EAR_529 = _t540; }
{ V _t541 = Get(_t539, "sniffF");
sniffF_530 = _t541; }
{ V _t542 = Get(_t539, "lipLick");
lipLick_531 = _t542; }
{ V _t543 = Get(_t539, "hearts");
hearts_532 = _t543; }
{ V _t544 = Get(_t539, "buildAll");
buildAll_533 = _t544; } }
Object_assign(EAR_529, NewObj(2).Put("shelly", ((V)(0D))).Put("seaturtle", ((V)(0D))).V);
CARDS_534 = NewObj(2).Put("shelly", NewObj(9).Put("chewMs", ((V)(150D))).Put("crumbs", ((V)(1D))).Put("open", ((V)(0.6))).Put("armsUp", ((V)(1D))).Put("txt", ((V)("Stretches her neck out to sniff it, slow careful turtle bites; flaps her flippers and wags her little tail when she likes it."))).Put("pre", Fn((V _arrowThis552, int _argc545, V t_551, V _a548, V _a549, V _a550, V[] _rest546) => {
InvokeC(t_551, "to", ref _ic[280], ((V)(300D)), NewObj(1).Put("nk", ((V)(0.8))).V, ((V)("io")));
Call(sniffF_530, V.Undef, t_551, ((V)(1D)));
InvokeC(t_551, "to", ref _ic[281], ((V)(260D)), NewObj(1).Put("nk", ((V)(0.3))).V, ((V)("io")));
return default;
}, 1, "pre", true)).Put("post", Fn((V _arrowThis560, int _argc553, V t_559, V _a556, V _a557, V _a558, V[] _rest554) => {
Call(lipLick_531, V.Undef, t_559);
InvokeC(t_559, "to", ref _ic[282], ((V)(250D)), NewObj(1).Put("nk", ((V)(0D))).V, ((V)("io")));
return default;
}, 1, "post", true)).Put("yum", Fn((V _arrowThis568, int _argc561, V t_567, V _a564, V _a565, V _a566, V[] _rest562) => {
InvokeC(InvokeC(InvokeC(InvokeC(t_567, "to", ref _ic[283], ((V)(160D)), NewObj(2).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[284], ((V)(220D)), NewObj(4).Put("nk", ((V)(1D))).Put("armL", ((V)(60D))).Put("armR", ((V)(0D))).Put("wag", ((V)(18D))).V, ((V)("io"))), "to", ref _ic[285], ((V)(220D)), NewObj(3).Put("armL", ((V)(0D))).Put("armR", ((V)(60D))).Put("wag", ((V)((-18D)))).V, ((V)("io"))), "to", ref _ic[286], ((V)(240D)), NewObj(4).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("wag", ((V)(0D))).Put("nk", ((V)(0.2))).V, ((V)("io")));
return default;
}, 1, "yum", true)).Put("love", Fn((V _arrowThis576, int _argc569, V t_575, V _a572, V _a573, V _a574, V[] _rest570) => {
Call(hearts_532, V.Undef, t_575, ((V)(2D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_575, "to", ref _ic[287], ((V)(120D)), NewObj(2).Put("hid", ((V)(0.6))).Put("blush", ((V)(1D))).V, ((V)("o"))), "wait", ref _ic[288], ((V)(200D))), "to", ref _ic[289], ((V)(180D)), NewObj(2).Put("hid", ((V)(0D))).Put("nk", ((V)(1D))).V, ((V)("o"))), "to", ref _ic[290], ((V)(240D)), NewObj(1).Put("nk", ((V)(0.2))).V, ((V)("io")));
InvokeC(GetC(CARDS_534, "shelly", ref _ic[291]), "yum", ref _ic[292], t_575);
return default;
}, 1, "love", true)).V).Put("seaturtle", NewObj(9).Put("chewMs", ((V)(150D))).Put("crumbs", ((V)(1D))).Put("open", ((V)(0.6))).Put("armsUp", ((V)(1D))).Put("txt", ((V)("Stretches its neck out to sniff it, slow careful sea-turtle bites; paddles its big flippers when it likes it."))).Put("pre", Fn((V _arrowThis584, int _argc577, V t_583, V _a580, V _a581, V _a582, V[] _rest578) => {
InvokeC(t_583, "to", ref _ic[293], ((V)(300D)), NewObj(1).Put("nk", ((V)(0.8))).V, ((V)("io")));
Call(sniffF_530, V.Undef, t_583, ((V)(1D)));
InvokeC(t_583, "to", ref _ic[294], ((V)(260D)), NewObj(1).Put("nk", ((V)(0.3))).V, ((V)("io")));
return default;
}, 1, "pre", true)).Put("post", Fn((V _arrowThis592, int _argc585, V t_591, V _a588, V _a589, V _a590, V[] _rest586) => {
Call(lipLick_531, V.Undef, t_591);
InvokeC(t_591, "to", ref _ic[295], ((V)(250D)), NewObj(1).Put("nk", ((V)(0D))).V, ((V)("io")));
return default;
}, 1, "post", true)).Put("yum", Fn((V _arrowThis600, int _argc593, V t_599, V _a596, V _a597, V _a598, V[] _rest594) => {
InvokeC(InvokeC(InvokeC(InvokeC(t_599, "to", ref _ic[296], ((V)(160D)), NewObj(2).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[297], ((V)(220D)), NewObj(4).Put("nk", ((V)(0.9))).Put("armL", ((V)(70D))).Put("armR", ((V)(10D))).Put("wag", ((V)(14D))).V, ((V)("io"))), "to", ref _ic[298], ((V)(220D)), NewObj(3).Put("armL", ((V)(10D))).Put("armR", ((V)(70D))).Put("wag", ((V)((-14D)))).V, ((V)("io"))), "to", ref _ic[299], ((V)(240D)), NewObj(4).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("wag", ((V)(0D))).Put("nk", ((V)(0.2))).V, ((V)("io")));
return default;
}, 1, "yum", true)).Put("love", Fn((V _arrowThis608, int _argc601, V t_607, V _a604, V _a605, V _a606, V[] _rest602) => {
Call(hearts_532, V.Undef, t_607, ((V)(2D)));
InvokeC(InvokeC(t_607, "to", ref _ic[300], ((V)(160D)), NewObj(4).Put("blush", ((V)(1D))).Put("armL", ((V)(90D))).Put("armR", ((V)(90D))).Put("lift", ((V)(1.5))).V, ((V)("o"))), "to", ref _ic[301], ((V)(260D)), NewObj(3).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io")));
InvokeC(GetC(CARDS_534, "seaturtle", ref _ic[302]), "yum", ref _ic[303], t_607);
return default;
}, 1, "love", true)).V).V;
Call(buildAll_533, V.Undef, CARDS_534);
return default;
}, 0, "boot", false)), V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
