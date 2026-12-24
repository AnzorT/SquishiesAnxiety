// app/boot.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_app_boot_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(39);
_mc = NewMC(8);
_sh = new Shape[4];
_ln = new string[][] {
new string[] { "html", "js", "json", "csv", "svg", "css", "png", "jpg", "webp", "wav", "mp3", "txt" },
new string[] { "Content-Type" },
new string[] { "status", "headers" },
new string[] { "status", "statusText" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic9 = _ic;
V append_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
append_8 = GetC(GetC(GV("Node", ref _ic9[0]), "prototype", ref _ic9[1]), "appendChild", ref _ic9[2]);
SetC(GetC(GV("Node", ref _ic9[8]), "prototype", ref _ic9[9]), "appendChild", Fn((V _self10, int _argc11, V el_17, V _a14, V _a15, V _a16, V[] _rest12) => {
MC[] _mc22 = _mc;
IC[] _ic18 = _ic;
if (_self10.IsNullish) _self10 = GlobalV;
if (Truthy((((((SEq(_self10, GetC(GV("document", ref _ic18[3]), "head", ref _ic18[4])) ? V.True : V.False) is var _t19 && !Truthy(_t19) ? _t19 : el_17) is var _t20 && !Truthy(_t20) ? _t20 : (SEqS(GetC(el_17, "tagName", ref _ic18[5]), "SCRIPT") ? V.True : V.False)) is var _t21 && !Truthy(_t21) ? _t21 : GetC(el_17, "src", ref _ic18[6])) is var _t23 && !Truthy(_t23) ? _t23 : (!(Truthy(InvokeC(el_17, "hasAttribute", ref _mc22[0], ((V)("async"))))) ? V.True : V.False)))) {
SetC(el_17, "async", (false ? V.True : V.False), ref _ic18[7]);
}
return InvokeC(append_8, "call", ref _mc22[1], _self10, el_17);
return default;
}, 1, "", false), ref _ic9[10]);
return default;
}, 0, "", false), V.Undef);
Call(Fn((V _self24, int _argc25, V _a27, V _a28, V _a29, V _a30, V[] _rest26) => {
MC[] _mc34 = _mc;
IC[] _ic33 = _ic;
V nativeFetch_31 = default;
V TYPES_32 = default;
if (_self24.IsNullish) _self24 = GlobalV;
if ((!SEqS(GetC(GV("location", ref _ic33[11]), "protocol", ref _ic33[12]), "file:") || !(Truthy(GetC(GV("window", ref _ic33[13]), "fetch", ref _ic33[14]))))) {
return default;
}
nativeFetch_31 = InvokeC(GetC(GV("window", ref _ic33[16]), "fetch", ref _ic33[17]), "bind", ref _mc34[2], GV("window", ref _ic33[15]));
TYPES_32 = Lit(ref _sh[0], _ln[0], ((V)("text/html")), ((V)("text/javascript")), ((V)("application/json")), ((V)("text/csv")), ((V)("image/svg+xml")), ((V)("text/css")), ((V)("image/png")), ((V)("image/jpeg")), ((V)("image/webp")), ((V)("audio/wav")), ((V)("audio/mpeg")), ((V)("text/plain")));
SetC(GV("window", ref _ic33[37]), "fetch", Fn((V _self35, int _argc36, V input_42, V init_43, V _a40, V _a41, V[] _rest37) => {
IC[] _ic46 = _ic;
V raw_44 = default;
V url_45 = default;
if (_self35.IsNullish) _self35 = GlobalV;
raw_44 = (string.Equals(Typeof(input_42), "string") ? input_42 : (input_42 is var _t47 && !Truthy(_t47) ? _t47 : GetC(input_42, "url", ref _ic46[18])));

try {
url_45 = New(GV("URL", ref _ic46[21]), raw_44, GetC(GV("location", ref _ic46[19]), "href", ref _ic46[20]));
} catch (System.Exception _ex48) {
V e_49 = default;
e_49 = Caught(_ex48);
return Call(nativeFetch_31, V.Undef, input_42, init_43);
}
if (!SEqS(GetC(url_45, "protocol", ref _ic46[22]), "file:")) {
return Call(nativeFetch_31, V.Undef, input_42, init_43);
}
return New(GV("Promise", ref _ic46[36]), Fn((V _self50, int _argc51, V resolve_57, V reject_58, V _a55, V _a56, V[] _rest52) => {
MC[] _mc61 = _mc;
IC[] _ic60 = _ic;
V x_59 = default;
if (_self50.IsNullish) _self50 = GlobalV;
x_59 = New(GV("XMLHttpRequest", ref _ic60[23]));
InvokeC(x_59, "open", ref _mc61[3], ((V)("GET")), GetC(url_45, "href", ref _ic60[24]));
SetC(x_59, "responseType", ((V)("arraybuffer")), ref _ic60[25]);
SetC(x_59, "onload", Fn((V _self62, int _argc63, V _a65, V _a66, V _a67, V _a68, V[] _rest64) => {
MC[] _mc72 = _mc;
IC[] _ic71 = _ic;
V ok_69 = default;
V ext_70 = default;
if (_self62.IsNullish) _self62 = GlobalV;
ok_69 = ((SEqN(GetC(x_59, "status", ref _ic71[26]), 0D) || (GeN(GetC(x_59, "status", ref _ic71[27]), 200D) && LtN(GetC(x_59, "status", ref _ic71[28]), 300D))) ? V.True : V.False);
ext_70 = InvokeC((InvokeC(InvokeC(GetC(url_45, "pathname", ref _ic71[29]), "split", ref _mc72[4], ((V)("."))), "pop", ref _mc72[5]) is var _t73 && Truthy(_t73) ? _t73 : ((V)(""))), "toLowerCase", ref _mc72[6]);
Call(resolve_57, V.Undef, New(GV("Response", ref _ic71[32]), (Truthy(ok_69) ? GetC(x_59, "response", ref _ic71[30]) : V.Null), Lit(ref _sh[2], _ln[2], (Truthy(ok_69) ? ((V)(200D)) : GetC(x_59, "status", ref _ic71[31])), Lit(ref _sh[1], _ln[1], (GetK(TYPES_32, ext_70) is var _t74 && Truthy(_t74) ? _t74 : ((V)("application/octet-stream")))))));
return default;
}, 0, "", false), ref _ic60[33]);
SetC(x_59, "onerror", Fn((V _self75, int _argc76, V _a78, V _a79, V _a80, V _a81, V[] _rest77) => {
IC[] _ic82 = _ic;
if (_self75.IsNullish) _self75 = GlobalV;
Call(resolve_57, V.Undef, New(GV("Response", ref _ic82[34]), V.Null, Lit(ref _sh[3], _ln[3], ((V)(404D)), ((V)("Not Found")))));
return default;
}, 0, "", false), ref _ic60[35]);
InvokeC(x_59, "send", ref _mc61[7]);
return default;
}, 2, "", false));
return default;
}, 2, "", false), ref _ic33[38]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
