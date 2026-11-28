// vac-bot.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_vac_bot_js
    {

        // r1 (vac-bot.js:8), called directly
        static double H41(double v_42) { return (Round((v_42 * 10D)) / 10D); }
        static readonly IC[] _ic = new IC[169];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V B_8 = default;
V r1_9 = default;
V mk_10 = default;
V put_11 = default;
V face_12 = default;
V dust_13 = default;
V go_14 = default;
V wander_15 = default;
V kill_16 = default;
V start_17 = default;
V stop_18 = default;
if (_self1.IsNullish) _self1 = GlobalV;
mk_10 = Fn((V _self19, int _argc20, V o_26, V _a23, V _a24, V _a25, V[] _rest21) => {
V d_27 = default;
V w_28 = default;
V im_29 = default;
if (_self19.IsNullish) _self19 = GlobalV;
d_27 = InvokeC(G("document"), "createElement", ref _ic[0], ((V)("div")));
Set(GetC(d_27, "style", ref _ic[1]), "cssText", ((V)("position:absolute;left:0;top:0;width:0;height:0;pointer-events:none;transform-origin:0 0")));
w_28 = InvokeC(G("document"), "createElement", ref _ic[2], ((V)("div")));
Set(GetC(w_28, "style", ref _ic[3]), "cssText", ((V)("position:absolute;left:0;top:0;width:0;height:0;transform-origin:0 0")));
im_29 = InvokeC(G("document"), "createElement", ref _ic[4], ((V)("img")));
Set(im_29, "src", GetC(o_26, "src", ref _ic[5]));
Set(im_29, "alt", ((V)("")));
Set(im_29, "draggable", (false ? V.True : V.False));
Set(GetC(im_29, "style", ref _ic[10]), "cssText", ((V)(JsStrBuf.Begin().S("position:absolute;max-width:none;left:").V(GetIdx(GetC(o_26, "bb", ref _ic[6]), 0D)).S("px;top:").V(GetIdx(GetC(o_26, "bb", ref _ic[7]), 1D)).S("px;width:").V(GetIdx(GetC(o_26, "bb", ref _ic[8]), 2D)).S("px;height:").V(GetIdx(GetC(o_26, "bb", ref _ic[9]), 3D)).S("px").End())));
InvokeC(w_28, "appendChild", ref _ic[11], im_29);
InvokeC(d_27, "appendChild", ref _ic[12], w_28);
return NewObj(3).Put("d", d_27).Put("w", w_28).Put("im", im_29).V;
return default;
}, 1, "mk", false);
put_11 = Fn((V _self30, int _argc31, V b_37, V x_38, V y_39, V _a36, V[] _rest32) => {
V s_40 = default;
if (_self30.IsNullish) _self30 = GlobalV;
Set(b_37, "x", x_38);
Set(b_37, "y", y_39);
s_40 = InvokeC(GetC(b_37, "o", ref _ic[13]), "sAt", ref _ic[14], y_39);
Set(GetC(GetC(GetC(b_37, "E", ref _ic[15]), "d", ref _ic[16]), "style", ref _ic[17]), "left", ((V)(JsStrBuf.Begin().N(H41(ToNum(x_38))).S("px").End())));
Set(GetC(GetC(GetC(b_37, "E", ref _ic[18]), "d", ref _ic[19]), "style", ref _ic[20]), "top", ((V)(JsStrBuf.Begin().N(H41(ToNum(y_39))).S("px").End())));
Set(GetC(GetC(GetC(b_37, "E", ref _ic[22]), "d", ref _ic[23]), "style", ref _ic[24]), "transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(s_40, "toFixed", ref _ic[21], ((V)(3D)))).S(")").End())));
Set(GetC(GetC(GetC(b_37, "E", ref _ic[27]), "d", ref _ic[28]), "style", ref _ic[29]), "zIndex", ((V)(ToStrS(InvokeC(GetC(b_37, "o", ref _ic[25]), "z", ref _ic[26], y_39)))));
return default;
}, 3, "put", false);
face_12 = Fn((V _self43, int _argc44, V b_50, V dx_51, V _a48, V _a49, V[] _rest45) => {
double f_52 = 0;
if (_self43.IsNullish) _self43 = GlobalV;
if ((System.Math.Abs(ToNum(dx_51)) < 3D)) {
return default;
}
f_52 = (LtN(dx_51, 0D) ? (-1D) : 1D);
if (SEqN(GetC(b_50, "f", ref _ic[30]), f_52)) {
return default;
}
Set(b_50, "f", ((V)(f_52)));
InvokeC(GetC(GetC(b_50, "E", ref _ic[31]), "w", ref _ic[32]), "animate", ref _ic[33], Arr(NewObj(1).Put("transform", ((V)("rotate(0deg)"))).V, NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("rotate(").N((f_52 * 7D)).S("deg) translateY(-1px)").End()))).V, NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("rotate(").N(((-f_52) * 3D)).S("deg)").End()))).V, NewObj(1).Put("transform", ((V)("rotate(0deg)"))).V), NewObj(2).Put("duration", ((V)(420D))).Put("easing", ((V)("ease-out"))).V);
return default;
}, 2, "face", false);
dust_13 = Fn((V _self53, int _argc54, V b_60, V _a57, V _a58, V _a59, V[] _rest55) => {
V h_61 = default;
V cs_62 = default;
double x_63 = 0;
double y_64 = 0;
V s_65 = default;
V e_66 = default;
double sz_67 = 0;
V a_68 = default;
if (_self53.IsNullish) _self53 = GlobalV;
h_61 = GetC(GetC(b_60, "o", ref _ic[34]), "host", ref _ic[35]);
if ((!(Truthy(h_61)) || !(Truthy(GetC(GetC(GetC(b_60, "E", ref _ic[36]), "d", ref _ic[37]), "isConnected", ref _ic[38]))))) {
return default;
}
cs_62 = Call(G("getComputedStyle"), V.Undef, GetC(GetC(b_60, "E", ref _ic[41]), "d", ref _ic[42]));
x_63 = ParseFloat(GetC(cs_62, "left", ref _ic[43]));
y_64 = ParseFloat(GetC(cs_62, "top", ref _ic[44]));
s_65 = InvokeC(GetC(b_60, "o", ref _ic[45]), "sAt", ref _ic[46], ((V)(y_64)));
e_66 = InvokeC(G("document"), "createElement", ref _ic[47], ((V)("div")));
sz_67 = ((9D * ToNum(s_65)) * ToNum((GetC(GetC(b_60, "o", ref _ic[48]), "k", ref _ic[49]) is var _t69 && Truthy(_t69) ? _t69 : ((V)(1D)))));
Set(GetC(e_66, "style", ref _ic[53]), "cssText", ((V)(JsStrBuf.Begin().S("position:absolute;pointer-events:none;left:").N(H41(((x_63 - (sz_67 / 2D)) + (((ToNum(InvokeC(G("Math"), "random", ref _ic[50])) - 0.5) * 16D) * ToNum(s_65))))).S("px;top:").N(H41(((y_64 - (sz_67 / 2D)) - (3D * ToNum(s_65))))).S("px;width:").N(H41(sz_67)).S("px;height:").N(H41(sz_67)).S("px;z-index:").V(InvokeC(GetC(b_60, "o", ref _ic[51]), "z", ref _ic[52], ((V)((y_64 - 1D))))).S(";background:radial-gradient(circle,#ffffff 0,#ffffff 18%,rgba(223,246,255,0.7) 34%,rgba(223,246,255,0) 68%);clip-path:polygon(50% 0,61% 39%,100% 50%,61% 61%,50% 100%,39% 61%,0 50%,39% 39%)").End())));
InvokeC(h_61, "appendChild", ref _ic[54], e_66);
a_68 = InvokeC(e_66, "animate", ref _ic[55], Arr(NewObj(2).Put("opacity", ((V)(0D))).Put("transform", ((V)("scale(0.4)"))).V, NewObj(3).Put("opacity", ((V)(1D))).Put("transform", ((V)("scale(1.1)"))).Put("offset", ((V)(0.25))).V, NewObj(2).Put("opacity", ((V)(0D))).Put("transform", ((V)("scale(0.6) translateY(-6px)"))).V), NewObj(2).Put("duration", ((V)(1300D))).Put("easing", ((V)("ease-out"))).V);
Set(a_68, "onfinish", Fn((V _arrowThis76, int _argc70, V _a72, V _a73, V _a74, V _a75, V[] _rest71) => {
return InvokeC(e_66, "remove", ref _ic[56]);
}, 0, "", true));
return default;
}, 1, "dust", false);
go_14 = Fn((V _self77, int _argc78, V b_84, V p_85, V cb_86, V ms_87, V[] _rest79) => {
V x0_88 = default;
V y0_89 = default;
double dx_90 = 0;
double dy_91 = 0;
double dist_92 = 0;
V s0_93 = default;
V s1_94 = default;
V dur_95 = default;
if (_self77.IsNullish) _self77 = GlobalV;
if (Truthy(GetC(b_84, "dead", ref _ic[57]))) {
return default;
}
x0_88 = GetC(b_84, "x", ref _ic[58]);
y0_89 = GetC(b_84, "y", ref _ic[59]);
dx_90 = (ToNum(GetC(p_85, "x", ref _ic[60])) - ToNum(x0_88));
dy_91 = (ToNum(GetC(p_85, "y", ref _ic[61])) - ToNum(y0_89));
dist_92 = Hypot(dx_90, dy_91);
s0_93 = InvokeC(GetC(b_84, "o", ref _ic[62]), "sAt", ref _ic[63], y0_89);
s1_94 = InvokeC(GetC(b_84, "o", ref _ic[65]), "sAt", ref _ic[66], GetC(p_85, "y", ref _ic[64]));
Call(face_12, V.Undef, b_84, ((V)(dx_90)));
dur_95 = (ms_87 is var _t97 && Truthy(_t97) ? _t97 : ((V)(Max(350D, ((dist_92 / ToNum((GetC(GetC(b_84, "o", ref _ic[67]), "speed", ref _ic[68]) is var _t96 && Truthy(_t96) ? _t96 : ((V)(42D))))) * 1000D)))));
Set(b_84, "an", InvokeC(GetC(GetC(b_84, "E", ref _ic[78]), "d", ref _ic[79]), "animate", ref _ic[80], Arr(NewObj(4).Put("left", ((V)(JsStrBuf.Begin().N(H41(ToNum(x0_88))).S("px").End()))).Put("top", ((V)(JsStrBuf.Begin().N(H41(ToNum(y0_89))).S("px").End()))).Put("transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(s0_93, "toFixed", ref _ic[69], ((V)(3D)))).S(")").End()))).Put("zIndex", InvokeC(GetC(b_84, "o", ref _ic[70]), "z", ref _ic[71], y0_89)).V, NewObj(4).Put("left", ((V)(JsStrBuf.Begin().N(H41(ToNum(GetC(p_85, "x", ref _ic[72])))).S("px").End()))).Put("top", ((V)(JsStrBuf.Begin().N(H41(ToNum(GetC(p_85, "y", ref _ic[73])))).S("px").End()))).Put("transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(s1_94, "toFixed", ref _ic[74], ((V)(3D)))).S(")").End()))).Put("zIndex", InvokeC(GetC(b_84, "o", ref _ic[76]), "z", ref _ic[77], GetC(p_85, "y", ref _ic[75]))).V), NewObj(3).Put("duration", dur_95).Put("easing", ((V)("cubic-bezier(.45,0,.55,1)"))).Put("fill", ((V)("forwards"))).V));
Set(GetC(b_84, "an", ref _ic[84]), "onfinish", Fn((V _arrowThis104, int _argc98, V _a100, V _a101, V _a102, V _a103, V[] _rest99) => {
if (Truthy(GetC(b_84, "dead", ref _ic[81]))) {
return default;
}
Set(b_84, "an", V.Null);
Call(put_11, V.Undef, b_84, GetC(p_85, "x", ref _ic[82]), GetC(p_85, "y", ref _ic[83]));
if (Truthy(cb_86)) {
Call(cb_86, V.Undef);
}
return default;
}, 0, "", true));
return default;
}, 4, "go", false);
wander_15 = Fn((V _self105, int _argc106, V b_112, V _a109, V _a110, V _a111, V[] _rest107) => {
V p_113 = default;
if (_self105.IsNullish) _self105 = GlobalV;
if (Truthy((GetC(b_112, "dead", ref _ic[85]) is var _t114 && Truthy(_t114) ? _t114 : (!SEqS(GetC(b_112, "mode", ref _ic[86]), "out") ? V.True : V.False)))) {
return default;
}
p_113 = InvokeC(GetC(b_112, "o", ref _ic[87]), "spot", ref _ic[88]);
if (!(Truthy(p_113))) {
Set(b_112, "tw", Call(G("setTimeout"), V.Undef, Fn((V _arrowThis128, int _argc122, V _a124, V _a125, V _a126, V _a127, V[] _rest123) => {
return Call(wander_15, V.Undef, b_112);
}, 0, "", true), ((V)(800D))));
return default;
}
Call(go_14, V.Undef, b_112, p_113, Fn((V _arrowThis135, int _argc129, V _a131, V _a132, V _a133, V _a134, V[] _rest130) => {
Set(b_112, "tw", Call(G("setTimeout"), V.Undef, Fn((V _arrowThis149, int _argc143, V _a145, V _a146, V _a147, V _a148, V[] _rest144) => {
return Call(wander_15, V.Undef, b_112);
}, 0, "", true), ((V)((250D + (ToNum(InvokeC(G("Math"), "random", ref _ic[90])) * 700D))))));
return default;
}, 0, "", true));
return default;
}, 1, "wander", false);
kill_16 = Fn((V _self150, int _argc151, V key_157, V _a154, V _a155, V _a156, V[] _rest152) => {
V b_158 = default;
if (_self150.IsNullish) _self150 = GlobalV;
b_158 = InvokeC(B_8, "get", ref _ic[91], key_157);
if (!(Truthy(b_158))) {
return default;
}
Set(b_158, "dead", (true ? V.True : V.False));
Call(G("clearTimeout"), V.Undef, GetC(b_158, "tm", ref _ic[93]));
Call(G("clearTimeout"), V.Undef, GetC(b_158, "tw", ref _ic[95]));
Call(G("clearInterval"), V.Undef, GetC(b_158, "ti", ref _ic[97]));
if (Truthy(GetC(b_158, "an", ref _ic[98]))) {
InvokeC(GetC(b_158, "an", ref _ic[99]), "cancel", ref _ic[100]);
}
InvokeC(GetC(GetC(b_158, "E", ref _ic[101]), "d", ref _ic[102]), "remove", ref _ic[103]);
InvokeC(B_8, "delete", ref _ic[104], key_157);
return default;
}, 1, "kill", false);
start_17 = Fn((V _self159, int _argc160, V key_166, V o_167, V _a164, V _a165, V[] _rest161) => {
V h_168 = default;
V b_169 = default;
if (_self159.IsNullish) _self159 = GlobalV;
if (Truthy(InvokeC(B_8, "has", ref _ic[105], key_166))) {
return (false ? V.True : V.False);
}
h_168 = (GetC(o_167, "home", ref _ic[106]) is var _t170 && !Truthy(_t170) ? _t170 : InvokeC(o_167, "home", ref _ic[107]));
if ((!(Truthy(h_168)) || !(Truthy(GetC(o_167, "host", ref _ic[108]))))) {
return (false ? V.True : V.False);
}
b_169 = NewObj(6).Put("o", o_167).Put("E", Call(mk_10, V.Undef, o_167)).Put("mode", ((V)("out"))).Put("f", ((V)(1D))).Put("x", GetC(h_168, "x", ref _ic[109])).Put("y", GetC(h_168, "y", ref _ic[110])).V;
InvokeC(B_8, "set", ref _ic[111], key_166, b_169);
InvokeC(GetC(o_167, "host", ref _ic[114]), "appendChild", ref _ic[115], GetC(GetC(b_169, "E", ref _ic[112]), "d", ref _ic[113]));
Call(put_11, V.Undef, b_169, GetC(h_168, "x", ref _ic[116]), GetC(h_168, "y", ref _ic[117]));
InvokeC(GetC(GetC(b_169, "E", ref _ic[118]), "im", ref _ic[119]), "animate", ref _ic[120], Arr(NewObj(1).Put("transform", ((V)("rotate(-1.2deg)"))).V, NewObj(1).Put("transform", ((V)("rotate(1.2deg)"))).V), NewObj(4).Put("duration", ((V)(240D))).Put("direction", ((V)("alternate"))).Put("iterations", ((V)(double.PositiveInfinity))).Put("easing", ((V)("ease-in-out"))).V);
Set(b_169, "ti", Call(G("setInterval"), V.Undef, Fn((V _arrowThis184, int _argc178, V _a180, V _a181, V _a182, V _a183, V[] _rest179) => {
if (Truthy(GetC(b_169, "an", ref _ic[122]))) {
Call(dust_13, V.Undef, b_169);
}
return default;
}, 0, "", true), ((V)(420D))));
Set(b_169, "tm", Call(G("setTimeout"), V.Undef, Fn((V _arrowThis199, int _argc193, V _a195, V _a196, V _a197, V _a198, V[] _rest194) => {
return Call(stop_18, V.Undef, key_166);
}, 0, "", true), (GetC(o_167, "ms", ref _ic[124]) is var _t200 && Truthy(_t200) ? _t200 : ((V)(300000D)))));
Call(go_14, V.Undef, b_169, NewObj(2).Put("x", Add(GetC(h_168, "x", ref _ic[125]), (Truthy(GetC(o_167, "out", ref _ic[127])) ? GetIdx(GetC(o_167, "out", ref _ic[126]), 0D) : ((V)(0D))))).Put("y", Add(GetC(h_168, "y", ref _ic[128]), (Truthy(GetC(o_167, "out", ref _ic[130])) ? GetIdx(GetC(o_167, "out", ref _ic[129]), 1D) : ((V)(34D))))).V, Fn((V _arrowThis207, int _argc201, V _a203, V _a204, V _a205, V _a206, V[] _rest202) => {
return Call(wander_15, V.Undef, b_169);
}, 0, "", true), ((V)(1100D)));
return (true ? V.True : V.False);
return default;
}, 2, "start", false);
stop_18 = Fn((V _self208, int _argc209, V key_215, V now_216, V _a213, V _a214, V[] _rest210) => {
V b_217 = default;
V h_218 = default;
V o_219 = default;
V ox_220 = default;
V oy_221 = default;
if (_self208.IsNullish) _self208 = GlobalV;
b_217 = InvokeC(B_8, "get", ref _ic[131], key_215);
if (!(Truthy(b_217))) {
return default;
}
if (Truthy(now_216)) {
Call(kill_16, V.Undef, key_215);
return default;
}
if (SEqS(GetC(b_217, "mode", ref _ic[132]), "back")) {
return default;
}
Set(b_217, "mode", ((V)("back")));
Call(G("clearTimeout"), V.Undef, GetC(b_217, "tm", ref _ic[134]));
Call(G("clearTimeout"), V.Undef, GetC(b_217, "tw", ref _ic[136]));
if (Truthy(GetC(b_217, "an", ref _ic[137]))) {
V cs_222 = default;
double x_223 = 0;
double y_224 = 0;
cs_222 = Call(G("getComputedStyle"), V.Undef, GetC(GetC(b_217, "E", ref _ic[140]), "d", ref _ic[141]));
x_223 = ParseFloat(GetC(cs_222, "left", ref _ic[142]));
y_224 = ParseFloat(GetC(cs_222, "top", ref _ic[143]));
InvokeC(GetC(b_217, "an", ref _ic[144]), "cancel", ref _ic[145]);
Set(b_217, "an", V.Null);
Call(put_11, V.Undef, b_217, ((V)(x_223)), ((V)(y_224)));
}
h_218 = (GetC(GetC(b_217, "o", ref _ic[146]), "home", ref _ic[147]) is var _t225 && !Truthy(_t225) ? _t225 : InvokeC(GetC(b_217, "o", ref _ic[148]), "home", ref _ic[149]));
if (!(Truthy(h_218))) {
V cb_226 = default;
cb_226 = GetC(GetC(b_217, "o", ref _ic[150]), "onDone", ref _ic[151]);
Call(kill_16, V.Undef, key_215);
if (Truthy(cb_226)) {
Call(cb_226, V.Undef);
}
return default;
}
o_219 = GetC(b_217, "o", ref _ic[152]);
ox_220 = (Truthy(GetC(o_219, "out", ref _ic[154])) ? GetIdx(GetC(o_219, "out", ref _ic[153]), 0D) : ((V)(0D)));
oy_221 = (Truthy(GetC(o_219, "out", ref _ic[156])) ? GetIdx(GetC(o_219, "out", ref _ic[155]), 1D) : ((V)(34D)));
Call(go_14, V.Undef, b_217, NewObj(2).Put("x", Add(GetC(h_218, "x", ref _ic[157]), ox_220)).Put("y", Add(GetC(h_218, "y", ref _ic[158]), oy_221)).V, Fn((V _arrowThis233, int _argc227, V _a229, V _a230, V _a231, V _a232, V[] _rest228) => {
V h2_234 = default;
h2_234 = (InvokeC(o_219, "home", ref _ic[159]) is var _t235 && Truthy(_t235) ? _t235 : h_218);
Call(go_14, V.Undef, b_217, h2_234, Fn((V _arrowThis242, int _argc236, V _a238, V _a239, V _a240, V _a241, V[] _rest237) => {
V cb_243 = default;
cb_243 = GetC(o_219, "onDone", ref _ic[160]);
if (Truthy(cb_243)) {
Call(cb_243, V.Undef);
}
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis257, int _argc251, V _a253, V _a254, V _a255, V _a256, V[] _rest252) => {
return Call(kill_16, V.Undef, key_215);
}, 0, "", true), ((V)(140D)));
return default;
}, 0, "", true), ((V)(1100D)));
return default;
}, 0, "", true));
return default;
}, 2, "stop", false);
if (Truthy(GetC(G("window"), "VacBot", ref _ic[161]))) {
return default;
}
B_8 = New(G("Map"));
r1_9 = Fn((V _arrowThis264, int _argc258, V v_42, V _a261, V _a262, V _a263, V[] _rest259) => {
return ((V)((Round((ToNum(v_42) * 10D)) / 10D)));
}, 1, "", true);
Set(G("window"), "VacBot", NewObj(6).Put("start", start_17).Put("stop", stop_18).Put("isOn", Fn((V _arrowThis272, int _argc265, V k_271, V _a268, V _a269, V _a270, V[] _rest266) => {
return (InvokeC(B_8, "has", ref _ic[162], k_271) is var _t273 && !Truthy(_t273) ? _t273 : (SEqS(GetC(InvokeC(B_8, "get", ref _ic[163], k_271), "mode", ref _ic[164]), "out") ? V.True : V.False));
}, 1, "isOn", true)).Put("busy", Fn((V _arrowThis281, int _argc274, V k_280, V _a277, V _a278, V _a279, V[] _rest275) => {
return InvokeC(B_8, "has", ref _ic[165], k_280);
}, 1, "busy", true)).Put("stopAll", Fn((V _arrowThis289, int _argc282, V now_288, V _a285, V _a286, V _a287, V[] _rest283) => {
return InvokeC(new ArrBuilder().Spread(InvokeC(B_8, "keys", ref _ic[166])).V, "forEach", ref _ic[167], Fn((V _arrowThis297, int _argc290, V k_296, V _a293, V _a294, V _a295, V[] _rest291) => {
return (Truthy(now_288) ? Call(kill_16, V.Undef, k_296) : Call(stop_18, V.Undef, k_296));
}, 1, "", true));
}, 1, "stopAll", true)).Put("keys", Fn((V _arrowThis304, int _argc298, V _a300, V _a301, V _a302, V _a303, V[] _rest299) => {
return new ArrBuilder().Spread(InvokeC(B_8, "keys", ref _ic[168])).V;
}, 0, "keys", true)).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
