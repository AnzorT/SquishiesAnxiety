// vac-bot.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_vac_bot_js
    {

        // r1 (vac-bot.js:8), called directly
        static double H45(double v_46) { return (Round((v_46 * 10D)) / 10D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(172);
_mc = NewMC(45);
_sh = new Shape[20];
_ln = new string[][] {
new string[] { "d", "w", "im" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "duration", "easing" },
new string[] { "opacity", "transform" },
new string[] { "opacity", "transform", "offset" },
new string[] { "opacity", "transform" },
new string[] { "duration", "easing" },
new string[] { "left", "top", "transform", "zIndex" },
new string[] { "left", "top", "transform", "zIndex" },
new string[] { "duration", "easing", "fill" },
new string[] { "o", "E", "mode", "f", "x", "y" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "duration", "direction", "iterations", "easing" },
new string[] { "x", "y" },
new string[] { "x", "y" },
new string[] { "start", "stop", "isOn", "busy", "stopAll", "keys" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic284 = _ic;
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
MC[] _mc31 = _mc;
IC[] _ic30 = _ic;
V d_27 = default;
V w_28 = default;
V im_29 = default;
if (_self19.IsNullish) _self19 = GlobalV;
d_27 = InvokeC(GV("document", ref _ic30[0]), "createElement", ref _mc31[0], ((V)("div")));
SetC(GetC(d_27, "style", ref _ic30[1]), "cssText", ((V)("position:absolute;left:0;top:0;width:0;height:0;pointer-events:none;transform-origin:0 0")), ref _ic30[2]);
w_28 = InvokeC(GV("document", ref _ic30[3]), "createElement", ref _mc31[1], ((V)("div")));
SetC(GetC(w_28, "style", ref _ic30[4]), "cssText", ((V)("position:absolute;left:0;top:0;width:0;height:0;transform-origin:0 0")), ref _ic30[5]);
im_29 = InvokeC(GV("document", ref _ic30[6]), "createElement", ref _mc31[2], ((V)("img")));
SetC(im_29, "src", GetC(o_26, "src", ref _ic30[7]), ref _ic30[8]);
SetC(im_29, "alt", ((V)("")), ref _ic30[9]);
SetC(im_29, "draggable", (false ? V.True : V.False), ref _ic30[10]);
SetC(GetC(im_29, "style", ref _ic30[15]), "cssText", ((V)(JsStrBuf.Begin().S("position:absolute;max-width:none;left:").V(GetI(GetC(o_26, "bb", ref _ic30[11]), 0)).S("px;top:").V(GetI(GetC(o_26, "bb", ref _ic30[12]), 1)).S("px;width:").V(GetI(GetC(o_26, "bb", ref _ic30[13]), 2)).S("px;height:").V(GetI(GetC(o_26, "bb", ref _ic30[14]), 3)).S("px").End())), ref _ic30[16]);
InvokeC(w_28, "appendChild", ref _mc31[3], im_29);
InvokeC(d_27, "appendChild", ref _mc31[4], w_28);
return Lit(ref _sh[0], _ln[0], d_27, w_28, im_29);
return default;
}, 1, "mk", false);
put_11 = Fn((V _self32, int _argc33, V b_39, V x_40, V y_41, V _a38, V[] _rest34) => {
MC[] _mc44 = _mc;
IC[] _ic43 = _ic;
V s_42 = default;
if (_self32.IsNullish) _self32 = GlobalV;
SetC(b_39, "x", x_40, ref _ic43[17]);
SetC(b_39, "y", y_41, ref _ic43[18]);
s_42 = InvokeC(GetC(b_39, "o", ref _ic43[19]), "sAt", ref _mc44[5], y_41);
SetC(GetC(GetC(GetC(b_39, "E", ref _ic43[20]), "d", ref _ic43[21]), "style", ref _ic43[22]), "left", ((V)(JsStrBuf.Begin().N(H45(ToNum(x_40))).S("px").End())), ref _ic43[23]);
SetC(GetC(GetC(GetC(b_39, "E", ref _ic43[24]), "d", ref _ic43[25]), "style", ref _ic43[26]), "top", ((V)(JsStrBuf.Begin().N(H45(ToNum(y_41))).S("px").End())), ref _ic43[27]);
SetC(GetC(GetC(GetC(b_39, "E", ref _ic43[28]), "d", ref _ic43[29]), "style", ref _ic43[30]), "transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(s_42, "toFixed", ref _mc44[6], ((V)(3D)))).S(")").End())), ref _ic43[31]);
SetC(GetC(GetC(GetC(b_39, "E", ref _ic43[33]), "d", ref _ic43[34]), "style", ref _ic43[35]), "zIndex", ((V)(ToStrS(InvokeC(GetC(b_39, "o", ref _ic43[32]), "z", ref _mc44[7], y_41)))), ref _ic43[36]);
return default;
}, 3, "put", false);
face_12 = Fn((V _self47, int _argc48, V b_54, V dx_55, V _a52, V _a53, V[] _rest49) => {
MC[] _mc58 = _mc;
IC[] _ic57 = _ic;
double f_56 = 0;
if (_self47.IsNullish) _self47 = GlobalV;
if ((System.Math.Abs(ToNum(dx_55)) < 3D)) {
return default;
}
f_56 = (LtN(dx_55, 0D) ? (-1D) : 1D);
if (SEqN(GetC(b_54, "f", ref _ic57[37]), f_56)) {
return default;
}
SetC(b_54, "f", ((V)(f_56)), ref _ic57[38]);
InvokeC(GetC(GetC(b_54, "E", ref _ic57[39]), "w", ref _ic57[40]), "animate", ref _mc58[8], Arr(Lit(ref _sh[1], _ln[1], ((V)("rotate(0deg)"))), Lit(ref _sh[2], _ln[2], ((V)(JsStrBuf.Begin().S("rotate(").N((f_56 * 7D)).S("deg) translateY(-1px)").End()))), Lit(ref _sh[3], _ln[3], ((V)(JsStrBuf.Begin().S("rotate(").N(((-f_56) * 3D)).S("deg)").End()))), Lit(ref _sh[4], _ln[4], ((V)("rotate(0deg)")))), Lit(ref _sh[5], _ln[5], ((V)(420D)), ((V)("ease-out"))));
return default;
}, 2, "face", false);
dust_13 = Fn((V _self59, int _argc60, V b_66, V _a63, V _a64, V _a65, V[] _rest61) => {
MC[] _mc76 = _mc;
IC[] _ic75 = _ic;
V h_67 = default;
V cs_68 = default;
double x_69 = 0;
double y_70 = 0;
V s_71 = default;
V e_72 = default;
double sz_73 = 0;
V a_74 = default;
if (_self59.IsNullish) _self59 = GlobalV;
h_67 = GetC(GetC(b_66, "o", ref _ic75[41]), "host", ref _ic75[42]);
if ((!(Truthy(h_67)) || !(Truthy(GetC(GetC(GetC(b_66, "E", ref _ic75[43]), "d", ref _ic75[44]), "isConnected", ref _ic75[45]))))) {
return default;
}
cs_68 = Call(GV("getComputedStyle", ref _ic75[50]), V.Undef, GetC(GetC(b_66, "E", ref _ic75[48]), "d", ref _ic75[49]));
x_69 = ParseFloat(GetC(cs_68, "left", ref _ic75[51]));
y_70 = ParseFloat(GetC(cs_68, "top", ref _ic75[52]));
s_71 = InvokeC(GetC(b_66, "o", ref _ic75[53]), "sAt", ref _mc76[9], ((V)(y_70)));
e_72 = InvokeC(GV("document", ref _ic75[54]), "createElement", ref _mc76[10], ((V)("div")));
sz_73 = ((9D * ToNum(s_71)) * ToNum((GetC(GetC(b_66, "o", ref _ic75[55]), "k", ref _ic75[56]) is var _t77 && Truthy(_t77) ? _t77 : ((V)(1D)))));
SetC(GetC(e_72, "style", ref _ic75[59]), "cssText", ((V)(JsStrBuf.Begin().S("position:absolute;pointer-events:none;left:").N(H45(((x_69 - (sz_73 / 2D)) + (((ToNum(InvokeC(GV("Math", ref _ic75[57]), "random", ref _mc76[11])) - 0.5) * 16D) * ToNum(s_71))))).S("px;top:").N(H45(((y_70 - (sz_73 / 2D)) - (3D * ToNum(s_71))))).S("px;width:").N(H45(sz_73)).S("px;height:").N(H45(sz_73)).S("px;z-index:").V(InvokeC(GetC(b_66, "o", ref _ic75[58]), "z", ref _mc76[12], ((V)((y_70 - 1D))))).S(";background:radial-gradient(circle,#ffffff 0,#ffffff 18%,rgba(223,246,255,0.7) 34%,rgba(223,246,255,0) 68%);clip-path:polygon(50% 0,61% 39%,100% 50%,61% 61%,50% 100%,39% 61%,0 50%,39% 39%)").End())), ref _ic75[60]);
InvokeC(h_67, "appendChild", ref _mc76[13], e_72);
a_74 = InvokeC(e_72, "animate", ref _mc76[14], Arr(Lit(ref _sh[6], _ln[6], ((V)(0D)), ((V)("scale(0.4)"))), Lit(ref _sh[7], _ln[7], ((V)(1D)), ((V)("scale(1.1)")), ((V)(0.25))), Lit(ref _sh[8], _ln[8], ((V)(0D)), ((V)("scale(0.6) translateY(-6px)")))), Lit(ref _sh[9], _ln[9], ((V)(1300D)), ((V)("ease-out"))));
SetC(a_74, "onfinish", Fn((V _arrowThis84, int _argc78, V _a80, V _a81, V _a82, V _a83, V[] _rest79) => {
MC[] _mc85 = _mc;
return InvokeC(e_72, "remove", ref _mc85[15]);
}, 0, "", true), ref _ic75[61]);
return default;
}, 1, "dust", false);
go_14 = Fn((V _self86, int _argc87, V b_93, V p_94, V cb_95, V ms_96, V[] _rest88) => {
MC[] _mc106 = _mc;
IC[] _ic105 = _ic;
V x0_97 = default;
V y0_98 = default;
double dx_99 = 0;
double dy_100 = 0;
double dist_101 = 0;
V s0_102 = default;
V s1_103 = default;
V dur_104 = default;
if (_self86.IsNullish) _self86 = GlobalV;
if (Truthy(GetC(b_93, "dead", ref _ic105[62]))) {
return default;
}
x0_97 = GetC(b_93, "x", ref _ic105[63]);
y0_98 = GetC(b_93, "y", ref _ic105[64]);
dx_99 = (ToNum(GetC(p_94, "x", ref _ic105[65])) - ToNum(x0_97));
dy_100 = (ToNum(GetC(p_94, "y", ref _ic105[66])) - ToNum(y0_98));
dist_101 = Hypot(dx_99, dy_100);
s0_102 = InvokeC(GetC(b_93, "o", ref _ic105[67]), "sAt", ref _mc106[16], y0_98);
s1_103 = InvokeC(GetC(b_93, "o", ref _ic105[69]), "sAt", ref _mc106[17], GetC(p_94, "y", ref _ic105[68]));
Call(face_12, V.Undef, b_93, ((V)(dx_99)));
dur_104 = (ms_96 is var _t108 && Truthy(_t108) ? _t108 : ((V)(Max(350D, ((dist_101 / ToNum((GetC(GetC(b_93, "o", ref _ic105[70]), "speed", ref _ic105[71]) is var _t107 && Truthy(_t107) ? _t107 : ((V)(42D))))) * 1000D)))));
SetC(b_93, "an", InvokeC(GetC(GetC(b_93, "E", ref _ic105[77]), "d", ref _ic105[78]), "animate", ref _mc106[22], Arr(Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().N(H45(ToNum(x0_97))).S("px").End())), ((V)(JsStrBuf.Begin().N(H45(ToNum(y0_98))).S("px").End())), ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(s0_102, "toFixed", ref _mc106[18], ((V)(3D)))).S(")").End())), InvokeC(GetC(b_93, "o", ref _ic105[72]), "z", ref _mc106[19], y0_98)), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().N(H45(ToNum(GetC(p_94, "x", ref _ic105[73])))).S("px").End())), ((V)(JsStrBuf.Begin().N(H45(ToNum(GetC(p_94, "y", ref _ic105[74])))).S("px").End())), ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(s1_103, "toFixed", ref _mc106[20], ((V)(3D)))).S(")").End())), InvokeC(GetC(b_93, "o", ref _ic105[76]), "z", ref _mc106[21], GetC(p_94, "y", ref _ic105[75])))), Lit(ref _sh[12], _ln[12], dur_104, ((V)("cubic-bezier(.45,0,.55,1)")), ((V)("forwards")))), ref _ic105[79]);
SetC(GetC(b_93, "an", ref _ic105[84]), "onfinish", Fn((V _arrowThis115, int _argc109, V _a111, V _a112, V _a113, V _a114, V[] _rest110) => {
IC[] _ic116 = _ic;
if (Truthy(GetC(b_93, "dead", ref _ic116[80]))) {
return default;
}
SetC(b_93, "an", V.Null, ref _ic116[81]);
Call(put_11, V.Undef, b_93, GetC(p_94, "x", ref _ic116[82]), GetC(p_94, "y", ref _ic116[83]));
if (Truthy(cb_95)) {
Call(cb_95, V.Undef);
}
return default;
}, 0, "", true), ref _ic105[85]);
return default;
}, 4, "go", false);
wander_15 = Fn((V _self117, int _argc118, V b_124, V _a121, V _a122, V _a123, V[] _rest119) => {
MC[] _mc128 = _mc;
IC[] _ic126 = _ic;
V p_125 = default;
if (_self117.IsNullish) _self117 = GlobalV;
if (Truthy((GetC(b_124, "dead", ref _ic126[86]) is var _t127 && Truthy(_t127) ? _t127 : (!SEqS(GetC(b_124, "mode", ref _ic126[87]), "out") ? V.True : V.False)))) {
return default;
}
p_125 = InvokeC(GetC(b_124, "o", ref _ic126[88]), "spot", ref _mc128[23]);
if (!(Truthy(p_125))) {
SetC(b_124, "tw", Call(GV("setTimeout", ref _ic126[89]), V.Undef, Fn((V _arrowThis142, int _argc136, V _a138, V _a139, V _a140, V _a141, V[] _rest137) => {
return Call(wander_15, V.Undef, b_124);
}, 0, "", true), ((V)(800D))), ref _ic126[90]);
return default;
}
Call(go_14, V.Undef, b_124, p_125, Fn((V _arrowThis149, int _argc143, V _a145, V _a146, V _a147, V _a148, V[] _rest144) => {
MC[] _mc158 = _mc;
IC[] _ic157 = _ic;
SetC(b_124, "tw", Call(GV("setTimeout", ref _ic157[93]), V.Undef, Fn((V _arrowThis165, int _argc159, V _a161, V _a162, V _a163, V _a164, V[] _rest160) => {
return Call(wander_15, V.Undef, b_124);
}, 0, "", true), ((V)((250D + (ToNum(InvokeC(GV("Math", ref _ic157[92]), "random", ref _mc158[25])) * 700D))))), ref _ic157[94]);
return default;
}, 0, "", true));
return default;
}, 1, "wander", false);
kill_16 = Fn((V _self166, int _argc167, V key_173, V _a170, V _a171, V _a172, V[] _rest168) => {
MC[] _mc175 = _mc;
IC[] _ic176 = _ic;
V b_174 = default;
if (_self166.IsNullish) _self166 = GlobalV;
b_174 = InvokeC(B_8, "get", ref _mc175[26], key_173);
if (!(Truthy(b_174))) {
return default;
}
SetC(b_174, "dead", (true ? V.True : V.False), ref _ic176[95]);
Call(GV("clearTimeout", ref _ic176[98]), V.Undef, GetC(b_174, "tm", ref _ic176[97]));
Call(GV("clearTimeout", ref _ic176[101]), V.Undef, GetC(b_174, "tw", ref _ic176[100]));
Call(GV("clearInterval", ref _ic176[104]), V.Undef, GetC(b_174, "ti", ref _ic176[103]));
if (Truthy(GetC(b_174, "an", ref _ic176[105]))) {
InvokeC(GetC(b_174, "an", ref _ic176[106]), "cancel", ref _mc175[27]);
}
InvokeC(GetC(GetC(b_174, "E", ref _ic176[107]), "d", ref _ic176[108]), "remove", ref _mc175[28]);
InvokeC(B_8, "delete", ref _mc175[29], key_173);
return default;
}, 1, "kill", false);
start_17 = Fn((V _self177, int _argc178, V key_184, V o_185, V _a182, V _a183, V[] _rest179) => {
MC[] _mc188 = _mc;
IC[] _ic189 = _ic;
V h_186 = default;
V b_187 = default;
if (_self177.IsNullish) _self177 = GlobalV;
if (Truthy(InvokeC(B_8, "has", ref _mc188[30], key_184))) {
return (false ? V.True : V.False);
}
h_186 = (GetC(o_185, "home", ref _ic189[109]) is var _t190 && !Truthy(_t190) ? _t190 : InvokeC(o_185, "home", ref _mc188[31]));
if ((!(Truthy(h_186)) || !(Truthy(GetC(o_185, "host", ref _ic189[110]))))) {
return (false ? V.True : V.False);
}
b_187 = Lit(ref _sh[13], _ln[13], o_185, Call(mk_10, V.Undef, o_185), ((V)("out")), ((V)(1D)), GetC(h_186, "x", ref _ic189[111]), GetC(h_186, "y", ref _ic189[112]));
InvokeC(B_8, "set", ref _mc188[32], key_184, b_187);
InvokeC(GetC(o_185, "host", ref _ic189[115]), "appendChild", ref _mc188[33], GetC(GetC(b_187, "E", ref _ic189[113]), "d", ref _ic189[114]));
Call(put_11, V.Undef, b_187, GetC(h_186, "x", ref _ic189[116]), GetC(h_186, "y", ref _ic189[117]));
InvokeC(GetC(GetC(b_187, "E", ref _ic189[118]), "im", ref _ic189[119]), "animate", ref _mc188[34], Arr(Lit(ref _sh[14], _ln[14], ((V)("rotate(-1.2deg)"))), Lit(ref _sh[15], _ln[15], ((V)("rotate(1.2deg)")))), Lit(ref _sh[16], _ln[16], ((V)(240D)), ((V)("alternate")), ((V)(double.PositiveInfinity)), ((V)("ease-in-out"))));
SetC(b_187, "ti", Call(GV("setInterval", ref _ic189[122]), V.Undef, Fn((V _arrowThis205, int _argc199, V _a201, V _a202, V _a203, V _a204, V[] _rest200) => {
IC[] _ic206 = _ic;
if (Truthy(GetC(b_187, "an", ref _ic206[121]))) {
Call(dust_13, V.Undef, b_187);
}
return default;
}, 0, "", true), ((V)(420D))), ref _ic189[123]);
SetC(b_187, "tm", Call(GV("setTimeout", ref _ic189[126]), V.Undef, Fn((V _arrowThis221, int _argc215, V _a217, V _a218, V _a219, V _a220, V[] _rest216) => {
return Call(stop_18, V.Undef, key_184);
}, 0, "", true), (GetC(o_185, "ms", ref _ic189[125]) is var _t222 && Truthy(_t222) ? _t222 : ((V)(300000D)))), ref _ic189[127]);
Call(go_14, V.Undef, b_187, Lit(ref _sh[17], _ln[17], Add(GetC(h_186, "x", ref _ic189[128]), (Truthy(GetC(o_185, "out", ref _ic189[130])) ? GetI(GetC(o_185, "out", ref _ic189[129]), 0) : ((V)(0D)))), Add(GetC(h_186, "y", ref _ic189[131]), (Truthy(GetC(o_185, "out", ref _ic189[133])) ? GetI(GetC(o_185, "out", ref _ic189[132]), 1) : ((V)(34D))))), Fn((V _arrowThis229, int _argc223, V _a225, V _a226, V _a227, V _a228, V[] _rest224) => {
return Call(wander_15, V.Undef, b_187);
}, 0, "", true), ((V)(1100D)));
return (true ? V.True : V.False);
return default;
}, 2, "start", false);
stop_18 = Fn((V _self230, int _argc231, V key_237, V now_238, V _a235, V _a236, V[] _rest232) => {
MC[] _mc244 = _mc;
IC[] _ic245 = _ic;
V b_239 = default;
V h_240 = default;
V o_241 = default;
V ox_242 = default;
V oy_243 = default;
if (_self230.IsNullish) _self230 = GlobalV;
b_239 = InvokeC(B_8, "get", ref _mc244[35], key_237);
if (!(Truthy(b_239))) {
return default;
}
if (Truthy(now_238)) {
Call(kill_16, V.Undef, key_237);
return default;
}
if (SEqS(GetC(b_239, "mode", ref _ic245[134]), "back")) {
return default;
}
SetC(b_239, "mode", ((V)("back")), ref _ic245[135]);
Call(GV("clearTimeout", ref _ic245[138]), V.Undef, GetC(b_239, "tm", ref _ic245[137]));
Call(GV("clearTimeout", ref _ic245[141]), V.Undef, GetC(b_239, "tw", ref _ic245[140]));
if (Truthy(GetC(b_239, "an", ref _ic245[142]))) {
V cs_246 = default;
double x_247 = 0;
double y_248 = 0;
cs_246 = Call(GV("getComputedStyle", ref _ic245[147]), V.Undef, GetC(GetC(b_239, "E", ref _ic245[145]), "d", ref _ic245[146]));
x_247 = ParseFloat(GetC(cs_246, "left", ref _ic245[148]));
y_248 = ParseFloat(GetC(cs_246, "top", ref _ic245[149]));
InvokeC(GetC(b_239, "an", ref _ic245[150]), "cancel", ref _mc244[36]);
SetC(b_239, "an", V.Null, ref _ic245[151]);
Call(put_11, V.Undef, b_239, ((V)(x_247)), ((V)(y_248)));
}
h_240 = (GetC(GetC(b_239, "o", ref _ic245[152]), "home", ref _ic245[153]) is var _t249 && !Truthy(_t249) ? _t249 : InvokeC(GetC(b_239, "o", ref _ic245[154]), "home", ref _mc244[37]));
if (!(Truthy(h_240))) {
V cb_250 = default;
cb_250 = GetC(GetC(b_239, "o", ref _ic245[155]), "onDone", ref _ic245[156]);
Call(kill_16, V.Undef, key_237);
if (Truthy(cb_250)) {
Call(cb_250, V.Undef);
}
return default;
}
o_241 = GetC(b_239, "o", ref _ic245[157]);
ox_242 = (Truthy(GetC(o_241, "out", ref _ic245[159])) ? GetI(GetC(o_241, "out", ref _ic245[158]), 0) : ((V)(0D)));
oy_243 = (Truthy(GetC(o_241, "out", ref _ic245[161])) ? GetI(GetC(o_241, "out", ref _ic245[160]), 1) : ((V)(34D)));
Call(go_14, V.Undef, b_239, Lit(ref _sh[18], _ln[18], Add(GetC(h_240, "x", ref _ic245[162]), ox_242), Add(GetC(h_240, "y", ref _ic245[163]), oy_243)), Fn((V _arrowThis257, int _argc251, V _a253, V _a254, V _a255, V _a256, V[] _rest252) => {
MC[] _mc259 = _mc;
V h2_258 = default;
h2_258 = (InvokeC(o_241, "home", ref _mc259[38]) is var _t260 && Truthy(_t260) ? _t260 : h_240);
Call(go_14, V.Undef, b_239, h2_258, Fn((V _arrowThis267, int _argc261, V _a263, V _a264, V _a265, V _a266, V[] _rest262) => {
IC[] _ic269 = _ic;
V cb_268 = default;
cb_268 = GetC(o_241, "onDone", ref _ic269[164]);
if (Truthy(cb_268)) {
Call(cb_268, V.Undef);
}
Call(GV("setTimeout", ref _ic269[165]), V.Undef, Fn((V _arrowThis283, int _argc277, V _a279, V _a280, V _a281, V _a282, V[] _rest278) => {
return Call(kill_16, V.Undef, key_237);
}, 0, "", true), ((V)(140D)));
return default;
}, 0, "", true), ((V)(1100D)));
return default;
}, 0, "", true));
return default;
}, 2, "stop", false);
if (Truthy(GetC(GV("window", ref _ic284[166]), "VacBot", ref _ic284[167]))) {
return default;
}
B_8 = New(GV("Map", ref _ic284[168]));
r1_9 = Fn((V _arrowThis291, int _argc285, V v_46, V _a288, V _a289, V _a290, V[] _rest286) => {
return ((V)((Round((ToNum(v_46) * 10D)) / 10D)));
}, 1, "", true);
SetC(GV("window", ref _ic284[170]), "VacBot", Lit(ref _sh[19], _ln[19], start_17, stop_18, Fn((V _arrowThis299, int _argc292, V k_298, V _a295, V _a296, V _a297, V[] _rest293) => {
MC[] _mc300 = _mc;
IC[] _ic301 = _ic;
return (InvokeC(B_8, "has", ref _mc300[39], k_298) is var _t302 && !Truthy(_t302) ? _t302 : (SEqS(GetC(InvokeC(B_8, "get", ref _mc300[40], k_298), "mode", ref _ic301[169]), "out") ? V.True : V.False));
}, 1, "isOn", true), Fn((V _arrowThis310, int _argc303, V k_309, V _a306, V _a307, V _a308, V[] _rest304) => {
MC[] _mc311 = _mc;
return InvokeC(B_8, "has", ref _mc311[41], k_309);
}, 1, "busy", true), Fn((V _arrowThis319, int _argc312, V now_318, V _a315, V _a316, V _a317, V[] _rest313) => {
MC[] _mc328 = _mc;
return InvokeC(new ArrBuilder().Spread(InvokeC(B_8, "keys", ref _mc328[42])).V, "forEach", ref _mc328[43], Fn((V _arrowThis327, int _argc320, V k_326, V _a323, V _a324, V _a325, V[] _rest321) => {
return (Truthy(now_318) ? Call(kill_16, V.Undef, k_326) : Call(stop_18, V.Undef, k_326));
}, 1, "", true));
}, 1, "stopAll", true), Fn((V _arrowThis335, int _argc329, V _a331, V _a332, V _a333, V _a334, V[] _rest330) => {
MC[] _mc336 = _mc;
return new ArrBuilder().Spread(InvokeC(B_8, "keys", ref _mc336[44])).V;
}, 0, "keys", true)), ref _ic284[171]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
