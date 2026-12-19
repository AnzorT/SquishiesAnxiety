// dom-shim.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_dom_shim_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;
        static System.Text.RegularExpressions.Regex RX4;
        static System.Text.RegularExpressions.Regex RX5;
        static System.Text.RegularExpressions.Regex RX6;
        static System.Text.RegularExpressions.Regex RX7;
        static System.Text.RegularExpressions.Regex RX8;
        static System.Text.RegularExpressions.Regex RX9;
        static System.Text.RegularExpressions.Regex RX10;
        static System.Text.RegularExpressions.Regex RX11;
        static System.Text.RegularExpressions.Regex RX12;
        static System.Text.RegularExpressions.Regex RX13;
        static System.Text.RegularExpressions.Regex RX14;
        static System.Text.RegularExpressions.Regex RX15;
        static System.Text.RegularExpressions.Regex RX16;
        static System.Text.RegularExpressions.Regex RX17;
        static System.Text.RegularExpressions.Regex RX18;
        static System.Text.RegularExpressions.Regex RX19;
        static System.Text.RegularExpressions.Regex RX20;
        static System.Text.RegularExpressions.Regex RX21;
        static System.Text.RegularExpressions.Regex RX22;
        static System.Text.RegularExpressions.Regex RX23;
        static System.Text.RegularExpressions.Regex RX24;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("\\s*(>)\\s*|\\s+|([^\\s>]+)", "g");
RX1 = JsRegExp.Compile("([a-zA-Z][\\w-]*)|#([\\w-]+)|\\.([\\w-]+)|\\[\\s*([\\w:-]+)\\s*(?:([\\^$*~|]?=)\\s*(?:\"([^\"]*)\"|'([^']*)'|([^\\]\\s]*)))?\\s*\\]|(\\*)", "g");
RX2 = JsRegExp.Compile("\\s+", "");
RX3 = JsRegExp.Compile("[a-zA-Z]|[-+]?(?:\\d*\\.\\d+|\\d+\\.?)(?:[eE][-+]?\\d+)?", "g");
RX4 = JsRegExp.Compile("[a-zA-Z]", "");
RX5 = JsRegExp.Compile("[\\s,]+", "");
RX6 = JsRegExp.Compile("^(defs|clipPath|mask|linearGradient|radialGradient|pattern|filter|style|title|desc|metadata|script|symbol|marker)$", "");
RX7 = JsRegExp.Compile("(matrix|translate|scale|rotate|skewX|skewY)\\s*\\(([^)]*)\\)", "g");
RX8 = JsRegExp.Compile("^#([0-9a-f]{3,8})$", "");
RX9 = JsRegExp.Compile(".", "g");
RX10 = JsRegExp.Compile("^rgba?\\(([^)]*)\\)$", "");
RX11 = JsRegExp.Compile("[\\s,\\/]+", "");
RX12 = JsRegExp.Compile("^hsla?\\(([^)]*)\\)$", "");
RX13 = JsRegExp.Compile("^url\\(\\s*[\"']?([^\"')]+)[\"']?\\s*\\)", "");
RX14 = JsRegExp.Compile("^\\.\\/", "");
RX15 = JsRegExp.Compile("-([a-z])", "g");
RX16 = JsRegExp.Compile("^-webkit-", "");
RX17 = JsRegExp.Compile("^webkit-", "");
RX18 = JsRegExp.Compile("[A-Z]", "g");
RX19 = JsRegExp.Compile("&(#x[0-9a-f]+|#\\d+|[a-z]+);", "gi");
RX20 = JsRegExp.Compile(">", "g");
RX21 = JsRegExp.Compile("<", "g");
RX22 = JsRegExp.Compile("\u00a0", "g");
RX23 = JsRegExp.Compile("\"", "g");
RX24 = JsRegExp.Compile("&", "g");
_ic = NewIC(699);
_mc = NewMC(277);
_sh = new Shape[81];
_ln = new string[][] {
new string[] { "comb", "parts" },
new string[] { "tag", "id", "cls", "attrs" },
new string[] { "name", "op", "val" },
new string[] { "value", "writable", "enumerable" },
new string[] { "x", "y", "w", "h" },
new string[] { "x", "y", "w", "h" },
new string[] { "v" },
new string[] { "v", "p" },
new string[] { "v", "p" },
new string[] { "v", "p" },
new string[] { "v", "p" },
new string[] { "v", "p" },
new string[] { "v", "p" },
new string[] { "v", "p" },
new string[] { "v", "p", "w" },
new string[] { "value", "enumerable" },
new string[] { "key", "subs", "len", "x0", "y0", "x1", "y1", "rule" },
new string[] { "p", "closed" },
new string[] { "p", "closed" },
new string[] { "p", "closed" },
new string[] { "p", "closed" },
new string[] { "p", "closed" },
new string[] { "p", "closed" },
new string[] { "ready" },
new string[] { "nodeType", "readyState", "documentElement", "head", "body", "hidden", "visibilityState", "fonts", "createElementNS", "createElement", "createTextNode", "createDocumentFragment", "getElementById", "querySelector", "querySelectorAll", "addEventListener", "removeEventListener" },
new string[] { "userAgent", "hardwareConcurrency", "deviceMemory", "maxTouchPoints", "vibrate" },
new string[] { "protocol", "href", "search", "hash", "pathname" },
new string[] { "getItem", "setItem", "removeItem", "clear" },
new string[] { "matches", "addListener", "removeListener", "addEventListener" },
new string[] { "log", "warn", "error" },
new string[] { "ok", "status", "text", "json" },
new string[] { "Element", "serialize", "canvases", "parseTransform" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get", "set" },
new string[] { "get", "set" },
new string[] { "get", "set" },
new string[] { "name", "value", "nodeName", "nodeValue" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get", "set" },
new string[] { "get", "set" },
new string[] { "get", "set" },
new string[] { "get", "set" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get" },
new string[] { "get", "set", "deleteProperty" },
new string[] { "get" },
new string[] { "left", "top", "width", "height" },
new string[] { "left", "top", "x", "y", "width", "height", "right", "bottom" },
new string[] { "get", "set" },
new string[] { "get", "set" },
new string[] { "br", "img", "input", "hr", "meta", "link" },
new string[] { "amp", "lt", "gt", "quot", "apos", "nbsp" },
new string[] { "get", "set", "enumerable" },
new string[] { "writable", "enumerable", "value" },
new string[] { "fill", "fillOpacity", "fillRule", "stroke", "strokeWidth", "strokeOpacity", "strokeDasharray", "strokeLinecap", "strokeLinejoin", "visibility", "color" },
new string[] { "fill", "fillOpacity", "fillRule", "stroke", "strokeWidth", "strokeOpacity", "strokeDasharray", "strokeLinecap", "strokeLinejoin", "visibility", "color", "opacity", "display", "stopColor", "stopOpacity" },
new string[] { "fill", "stroke", "color", "stopColor" },
new string[] { "fillOpacity", "strokeOpacity", "opacity", "stopOpacity" },
new string[] { "black", "white", "red", "green", "blue", "yellow", "orange", "pink", "purple", "brown", "gray", "grey", "gold" },
new string[] { "get", "enumerable" },
new string[] { "x", "y", "w", "h" },
new string[] { "left", "top", "x", "y", "width", "height", "right", "bottom" },
new string[] { "rect", "circle", "ellipse", "line", "polygon", "polyline" },
new string[] { "width", "height", "data" },
new string[] { "width", "height", "data" },
new string[] { "width", "height", "data" },
new string[] { "pattern", "repeat" },
new string[] { "src", "w", "h" },
new string[] { "install" }
};
Call(Fn((V _self1, int _argc2, V root_8, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc2550 = _mc;
IC[] _ic1431 = _ic;
V SVG_NS_9 = default;
V Node_10 = default;
V Text_11 = default;
V Fragment_12 = default;
V camel_13 = default;
V KEB_14 = default;
V HOP_15 = default;
V kebab_16 = default;
V Style_17 = default;
V ClassList_18 = default;
V isWs_19 = default;
V hasToken_20 = default;
V tidy_21 = default;
V NEXT_ID_22 = default;
V Element_23 = default;
V walk_24 = default;
V SEL_CACHE_25 = default;
V parseSelectors_26 = default;
V splitTop_27 = default;
V compound_28 = default;
V matchCompound_29 = default;
V matchSteps_30 = default;
V matchesList_31 = default;
V VOID_HTML_32 = default;
V ENT_33 = default;
V unescape_34 = default;
V parseInto_35 = default;
V escAttr_36 = default;
V escText_37 = default;
V serialize_38 = default;
V F_39 = default;
V SVGRect_40 = default;
V bbox_41 = default;
V rect_42 = default;
V F32_43 = default;
V U32_44 = default;
V nextUp_45 = default;
V fromBounds_46 = default;
V unite_47 = default;
V mapRect_48 = default;
V validUnitDivide_49 = default;
V unitQuadRoots_50 = default;
V cubicExtremaT_51 = default;
V evalCubic_52 = default;
V SINZ_53 = default;
V COSZ_54 = default;
V PIF_55 = default;
V DEG_56 = default;
V rotM_57 = default;
V arcToConics_58 = default;
V conicExtremaT_59 = default;
V evalConic_60 = default;
V pathTight_61 = default;
V boxOf_62 = default;
V mul_63 = default;
V parseTransform_64 = default;
V CS_INH_65 = default;
V CS_DEF_66 = default;
V CS_PAINT_67 = default;
V CS_NUM_68 = default;
V NAMED_69 = default;
V specified_70 = default;
V cssColor_71 = default;
V computed_72 = default;
V CStyle_73 = default;
V Mat_74 = default;
V Pt_75 = default;
V hostRect_76 = default;
V GEO_ATTRS_77 = default;
V geoOf_78 = default;
V shapeSubs_79 = default;
V pathSubs_80 = default;
V arcFlat_81 = default;
V CANVASES_82 = default;
V Ctx2D_83 = default;
V install_84 = default;
Node_10 = Fn((V _self85, int _argc86, V _a88, V _a89, V _a90, V _a91, V[] _rest87) => {
IC[] _ic92 = _ic;
SetC(_self85, "parentNode", V.Null, ref _ic92[0]);
SetC(_self85, "childNodes", Arr(), ref _ic92[1]);
return default;
}, 0, "Node", false);
Text_11 = Fn((V _self93, int _argc94, V t_100, V _a97, V _a98, V _a99, V[] _rest95) => {
MC[] _mc101 = _mc;
IC[] _ic102 = _ic;
InvokeC(Node_10, "call", ref _mc101[0], _self93);
SetC(_self93, "nodeType", ((V)(3D)), ref _ic102[2]);
SetC(_self93, "data", ((V)(ToStrS(t_100))), ref _ic102[3]);
return default;
}, 1, "Text", false);
Fragment_12 = Fn((V _self103, int _argc104, V _a106, V _a107, V _a108, V _a109, V[] _rest105) => {
MC[] _mc110 = _mc;
IC[] _ic111 = _ic;
InvokeC(Node_10, "call", ref _mc110[1], _self103);
SetC(_self103, "nodeType", ((V)(11D)), ref _ic111[4]);
return default;
}, 0, "Fragment", false);
Style_17 = Fn((V _self112, int _argc113, V _a115, V _a116, V _a117, V _a118, V[] _rest114) => {

return default;
}, 0, "Style", false);
ClassList_18 = Fn((V _self119, int _argc120, V el_126, V _a123, V _a124, V _a125, V[] _rest121) => {
IC[] _ic127 = _ic;
SetC(_self119, "el", el_126, ref _ic127[5]);
return default;
}, 1, "ClassList", false);
isWs_19 = Fn((V _self128, int _argc129, V k_135, V _a132, V _a133, V _a134, V[] _rest130) => {
return (((((((((((SEqN(k_135, 32D) || (GeN(k_135, 9D) && LeN(k_135, 13D))) || SEqN(k_135, 160D)) || SEqN(k_135, 5760D)) || (GeN(k_135, 8192D) && LeN(k_135, 8202D))) || SEqN(k_135, 8232D)) || SEqN(k_135, 8233D)) || SEqN(k_135, 8239D)) || SEqN(k_135, 8287D)) || SEqN(k_135, 12288D)) || SEqN(k_135, 65279D)) ? V.True : V.False);
return default;
}, 1, "isWs", false);
hasToken_20 = Fn((V _self136, int _argc137, V s_143, V c_144, V _a141, V _a142, V[] _rest138) => {
MC[] _mc149 = _mc;
V j_145 = default;
V n_146 = default;
V i_147 = default;
if (((!string.Equals(Typeof(c_144), "string") || SEqN(GetLen(c_144), 0D)) || !(Truthy(s_143)))) {
return (false ? V.True : V.False);
}
{
j_145 = ((V)(0D));
while (true) {
if (!(Lt(j_145, GetLen(c_144)))) break;
if (Truthy(Call(isWs_19, V.Undef, InvokeC(c_144, "charCodeAt", ref _mc149[2], j_145)))) {
return (false ? V.True : V.False);
}
PostInc(ref j_145, 1D);
}
}
n_146 = GetLen(c_144);
i_147 = InvokeC(s_143, "indexOf", ref _mc149[3], c_144);
while (GeN(i_147, 0D)) {
if (Truthy((((SEqN(i_147, 0D) ? V.True : V.False) is var _t150 && Truthy(_t150) ? _t150 : Call(isWs_19, V.Undef, InvokeC(s_143, "charCodeAt", ref _mc149[4], ((V)((ToNum(i_147) - 1D)))))) is var _t152 && !Truthy(_t152) ? _t152 : ((SEq(Add(i_147, n_146), GetLen(s_143)) ? V.True : V.False) is var _t151 && Truthy(_t151) ? _t151 : Call(isWs_19, V.Undef, InvokeC(s_143, "charCodeAt", ref _mc149[5], Add(i_147, n_146))))))) {
return (true ? V.True : V.False);
}
i_147 = InvokeC(s_143, "indexOf", ref _mc149[6], c_144, Add(i_147, ((V)(1D))));
}
return (false ? V.True : V.False);
return default;
}, 2, "hasToken", false);
tidy_21 = Fn((V _self153, int _argc154, V s_160, V _a157, V _a158, V _a159, V[] _rest155) => {
MC[] _mc163 = _mc;
V i_161 = default;
V k_162 = default;
if (!(Truthy(s_160))) {
return (false ? V.True : V.False);
}
if ((SEqN(InvokeC(s_160, "charCodeAt", ref _mc163[7], ((V)(0D))), 32D) || SEqN(InvokeC(s_160, "charCodeAt", ref _mc163[8], ((V)((ToNum(GetLen(s_160)) - 1D)))), 32D))) {
return (false ? V.True : V.False);
}
{
i_161 = ((V)(0D));
while (true) {
if (!(Lt(i_161, GetLen(s_160)))) break;
k_162 = InvokeC(s_160, "charCodeAt", ref _mc163[9], i_161);
if (Truthy((!SEqN(k_162, 32D) ? Call(isWs_19, V.Undef, k_162) : (SEqN(InvokeC(s_160, "charCodeAt", ref _mc163[10], Add(i_161, ((V)(1D)))), 32D) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
PostInc(ref i_161, 1D);
}
}
return (true ? V.True : V.False);
return default;
}, 1, "tidy", false);
Element_23 = Fn((V _self165, int _argc166, V tag_172, V ns_173, V _a170, V _a171, V[] _rest167) => {
MC[] _mc174 = _mc;
IC[] _ic175 = _ic;
InvokeC(Node_10, "call", ref _mc174[11], _self165);
SetC(_self165, "nodeType", ((V)(1D)), ref _ic175[6]);
SetC(_self165, "namespaceURI", (ns_173 is var _t176 && Truthy(_t176) ? _t176 : SVG_NS_9), ref _ic175[7]);
SetC(_self165, "localName", (SEq(GetC(_self165, "namespaceURI", ref _ic175[8]), SVG_NS_9) ? tag_172 : InvokeC(((V)(ToStrS(tag_172))), "toLowerCase", ref _mc174[12])), ref _ic175[9]);
SetC(_self165, "tagName", SetC(_self165, "nodeName", (SEq(GetC(_self165, "namespaceURI", ref _ic175[11]), SVG_NS_9) ? tag_172 : InvokeC(GetC(_self165, "localName", ref _ic175[10]), "toUpperCase", ref _mc174[13])), ref _ic175[12]), ref _ic175[13]);
SetC(_self165, "_attrs", Arr(), ref _ic175[14]);
SetC(_self165, "style", New(Style_17), ref _ic175[15]);
SetC(_self165, "_listeners", NewObj(0).V, ref _ic175[16]);
SetC(_self165, "__id", ((V)(PostInc(ref NEXT_ID_22, 1D))), ref _ic175[17]);
SetC(_self165, "_av", ((V)(0D)), ref _ic175[18]);
return default;
}, 2, "Element", false);
walk_24 = Fn((V _self177, int _argc178, V el_184, V fn_185, V _a182, V _a183, V[] _rest179) => {
IC[] _ic189 = _ic;
V i_186 = default;
V c_187 = default;
{
i_186 = ((V)(0D));
while (true) {
if (!(Lt(i_186, GetLen(GetC(el_184, "childNodes", ref _ic189[19]))))) break;
c_187 = GetK(GetC(el_184, "childNodes", ref _ic189[20]), i_186);
if (SEqN(GetC(c_187, "nodeType", ref _ic189[21]), 1D)) {
Call(fn_185, V.Undef, c_187);
Call(walk_24, V.Undef, c_187, fn_185);
}
PostInc(ref i_186, 1D);
}
}
return default;
}, 2, "walk", false);
parseSelectors_26 = Fn((V _self190, int _argc191, V sel_197, V _a194, V _a195, V _a196, V[] _rest192) => {
MC[] _mc212 = _mc;
V list_198 = default;
if (Truthy(GetK(SEL_CACHE_25, sel_197))) {
return GetK(SEL_CACHE_25, sel_197);
}
list_198 = InvokeC(Call(splitTop_27, V.Undef, sel_197, ((V)(","))), "map", ref _mc212[17], Fn((V _self199, int _argc200, V one_206, V _a203, V _a204, V _a205, V[] _rest201) => {
MC[] _mc211 = _mc;
V steps_207 = default;
V comb_208 = default;
V re_209 = default;
V m_210 = default;
steps_207 = Arr();
comb_208 = ((V)(" "));
re_209 = NewRegExp(RX0, "\\s*(>)\\s*|\\s+|([^\\s>]+)", "g");
one_206 = InvokeC(one_206, "trim", ref _mc211[14]);
while (Truthy((m_210 = InvokeC(re_209, "exec", ref _mc211[15], one_206)))) {
if (Truthy(GetI(m_210, 1))) {
comb_208 = ((V)(">"));
continue;
}
if (!(Truthy(GetI(m_210, 2)))) {
if (Truthy(GetLen(steps_207))) {
comb_208 = ((V)((SEqS(comb_208, ">") ? ">" : " ")));
}
continue;
}
PushC(steps_207, ref _mc211[16], Lit(ref _sh[0], _ln[0], (Truthy(GetLen(steps_207)) ? comb_208 : V.Null), Call(compound_28, V.Undef, GetI(m_210, 2))));
comb_208 = ((V)(" "));
}
return steps_207;
return default;
}, 1, "", false));
return SetK(SEL_CACHE_25, sel_197, list_198);
return default;
}, 1, "parseSelectors", false);
splitTop_27 = Fn((V _self213, int _argc214, V s_220, V ch_221, V _a218, V _a219, V[] _rest215) => {
MC[] _mc229 = _mc;
V @out_222 = default;
V d_223 = default;
V q_224 = default;
V cur_225 = default;
V i_226 = default;
V c_227 = default;
@out_222 = Arr();
d_223 = ((V)(0D));
q_224 = V.Null;
cur_225 = ((V)(""));
{
i_226 = ((V)(0D));
while (true) {
if (!(Lt(i_226, GetLen(s_220)))) break;
c_227 = GetK(s_220, i_226);
if (Truthy(q_224)) {
if (SEq(c_227, q_224)) {
q_224 = V.Null;
}
} else {
if ((SEqS(c_227, "\"") || SEqS(c_227, "'"))) {
q_224 = c_227;
} else {
if (SEqS(c_227, "[")) {
PostInc(ref d_223, 1D);
} else {
if (SEqS(c_227, "]")) {
PostInc(ref d_223, -1D);
} else {
if ((SEq(c_227, ch_221) && !(Truthy(d_223)))) {
PushC(@out_222, ref _mc229[18], cur_225);
cur_225 = ((V)(""));
goto _cont228;
}
}
}
}
}
cur_225 = Add(cur_225, c_227);
_cont228: ;
PostInc(ref i_226, 1D);
}
}
PushC(@out_222, ref _mc229[19], cur_225);
return @out_222;
return default;
}, 2, "splitTop", false);
compound_28 = Fn((V _self230, int _argc231, V s_237, V _a234, V _a235, V _a236, V[] _rest232) => {
MC[] _mc241 = _mc;
IC[] _ic242 = _ic;
V p_238 = default;
V re_239 = default;
V m_240 = default;
p_238 = Lit(ref _sh[1], _ln[1], V.Null, V.Null, Arr(), Arr());
re_239 = NewRegExp(RX1, "([a-zA-Z][\\w-]*)|#([\\w-]+)|\\.([\\w-]+)|\\[\\s*([\\w:-]+)\\s*(?:([\\^$*~|]?=)\\s*(?:\"([^\"]*)\"|'([^']*)'|([^\\]\\s]*)))?\\s*\\]|(\\*)", "g");
while (Truthy((m_240 = InvokeC(re_239, "exec", ref _mc241[20], s_237)))) {
if (Truthy(GetI(m_240, 1))) {
SetC(p_238, "tag", InvokeC(GetI(m_240, 1), "toLowerCase", ref _mc241[21]), ref _ic242[22]);
} else {
if (Truthy(GetI(m_240, 2))) {
SetC(p_238, "id", GetI(m_240, 2), ref _ic242[23]);
} else {
if (Truthy(GetI(m_240, 3))) {
PushC(GetC(p_238, "cls", ref _ic242[24]), ref _mc241[22], GetI(m_240, 3));
} else {
if (Truthy(GetI(m_240, 4))) {
PushC(GetC(p_238, "attrs", ref _ic242[25]), ref _mc241[23], Lit(ref _sh[2], _ln[2], GetI(m_240, 4), (GetI(m_240, 5) is var _t243 && Truthy(_t243) ? _t243 : V.Null), (!GetI(m_240, 6).IsNullish ? GetI(m_240, 6) : (!GetI(m_240, 7).IsNullish ? GetI(m_240, 7) : GetI(m_240, 8)))));
}
}
}
}
}
return p_238;
return default;
}, 1, "compound", false);
matchCompound_29 = Fn((V _self244, int _argc245, V e_251, V p_252, V _a249, V _a250, V[] _rest246) => {
MC[] _mc259 = _mc;
IC[] _ic258 = _ic;
V c_253 = default;
V i_254 = default;
V j_255 = default;
V a_256 = default;
V v_257 = default;
if (Truthy((GetC(p_252, "tag", ref _ic258[26]) is var _t260 && !Truthy(_t260) ? _t260 : (!SEq(InvokeC(GetC(e_251, "localName", ref _ic258[27]), "toLowerCase", ref _mc259[24]), GetC(p_252, "tag", ref _ic258[28])) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
if (Truthy((GetC(p_252, "id", ref _ic258[29]) is var _t261 && !Truthy(_t261) ? _t261 : (!SEq(InvokeC(e_251, "getAttribute", ref _mc259[25], ((V)("id"))), GetC(p_252, "id", ref _ic258[30])) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
if (Truthy(GetLen(GetC(p_252, "cls", ref _ic258[31])))) {
c_253 = InvokeC((InvokeC(e_251, "getAttribute", ref _mc259[26], ((V)("class"))) is var _t262 && Truthy(_t262) ? _t262 : ((V)(""))), "split", ref _mc259[27], NewRegExp(RX2, "\\s+", ""));
{
i_254 = ((V)(0D));
while (true) {
if (!(Lt(i_254, GetLen(GetC(p_252, "cls", ref _ic258[32]))))) break;
if (LtN(InvokeC(c_253, "indexOf", ref _mc259[28], GetK(GetC(p_252, "cls", ref _ic258[33]), i_254)), 0D)) {
return (false ? V.True : V.False);
}
PostInc(ref i_254, 1D);
}
}
}
{
j_255 = ((V)(0D));
while (true) {
if (!(Lt(j_255, GetLen(GetC(p_252, "attrs", ref _ic258[34]))))) break;
a_256 = GetK(GetC(p_252, "attrs", ref _ic258[35]), j_255);
v_257 = InvokeC(e_251, "getAttribute", ref _mc259[29], GetC(a_256, "name", ref _ic258[36]));
if (SEq(v_257, V.Null)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_256, "op", ref _ic258[37])))) {
goto _cont264;
}
if ((SEqS(GetC(a_256, "op", ref _ic258[38]), "=") && !SEq(v_257, GetC(a_256, "val", ref _ic258[39])))) {
return (false ? V.True : V.False);
}
if ((SEqS(GetC(a_256, "op", ref _ic258[40]), "^=") && !SEqN(InvokeC(v_257, "indexOf", ref _mc259[30], GetC(a_256, "val", ref _ic258[41])), 0D))) {
return (false ? V.True : V.False);
}
if ((SEqS(GetC(a_256, "op", ref _ic258[42]), "$=") && !SEq(InvokeC(v_257, "slice", ref _mc259[31], ((V)((-ToNum(GetLen(GetC(a_256, "val", ref _ic258[43]))))))), GetC(a_256, "val", ref _ic258[44])))) {
return (false ? V.True : V.False);
}
if ((SEqS(GetC(a_256, "op", ref _ic258[45]), "*=") && LtN(InvokeC(v_257, "indexOf", ref _mc259[32], GetC(a_256, "val", ref _ic258[46])), 0D))) {
return (false ? V.True : V.False);
}
if ((SEqS(GetC(a_256, "op", ref _ic258[47]), "~=") && LtN(InvokeC(InvokeC(v_257, "split", ref _mc259[33], NewRegExp(RX2, "\\s+", "")), "indexOf", ref _mc259[34], GetC(a_256, "val", ref _ic258[48])), 0D))) {
return (false ? V.True : V.False);
}
_cont264: ;
PostInc(ref j_255, 1D);
}
}
return (true ? V.True : V.False);
return default;
}, 2, "matchCompound", false);
matchSteps_30 = Fn((V _self265, int _argc266, V e_272, V steps_273, V k_274, V _a271, V[] _rest267) => {
IC[] _ic277 = _ic;
V comb_275 = default;
V p_276 = default;
if (!(Truthy(Call(matchCompound_29, V.Undef, e_272, GetC(GetK(steps_273, k_274), "parts", ref _ic277[49]))))) {
return (false ? V.True : V.False);
}
if (SEqN(k_274, 0D)) {
return (true ? V.True : V.False);
}
comb_275 = GetC(GetK(steps_273, k_274), "comb", ref _ic277[50]);
p_276 = GetC(e_272, "parentNode", ref _ic277[51]);
if (SEqS(comb_275, ">")) {
return (((!(!(Truthy(p_276))) && SEqN(GetC(p_276, "nodeType", ref _ic277[52]), 1D)) ? V.True : V.False) is var _t278 && !Truthy(_t278) ? _t278 : Call(matchSteps_30, V.Undef, p_276, steps_273, ((V)((ToNum(k_274) - 1D)))));
}
while (Truthy((p_276 is var _t279 && !Truthy(_t279) ? _t279 : (SEqN(GetC(p_276, "nodeType", ref _ic277[53]), 1D) ? V.True : V.False)))) {
if (Truthy(Call(matchSteps_30, V.Undef, p_276, steps_273, ((V)((ToNum(k_274) - 1D)))))) {
return (true ? V.True : V.False);
}
p_276 = GetC(p_276, "parentNode", ref _ic277[54]);
}
return (false ? V.True : V.False);
return default;
}, 3, "matchSteps", false);
matchesList_31 = Fn((V _self280, int _argc281, V e_287, V list_288, V _a285, V _a286, V[] _rest282) => {
V i_289 = default;
{
i_289 = ((V)(0D));
while (true) {
if (!(Lt(i_289, GetLen(list_288)))) break;
if (Truthy(Call(matchSteps_30, V.Undef, e_287, GetK(list_288, i_289), ((V)((ToNum(GetLen(GetK(list_288, i_289))) - 1D)))))) {
return (true ? V.True : V.False);
}
PostInc(ref i_289, 1D);
}
}
return (false ? V.True : V.False);
return default;
}, 2, "matchesList", false);
parseInto_35 = Fn(Dom.ParseIntoFn, 3, "parseInto", false);
serialize_38 = Fn(Dom.SerializeFn, 1, "serialize", false);
SVGRect_40 = Fn((V _self291, int _argc292, V x_298, V y_299, V w_300, V h_301, V[] _rest293) => {
IC[] _ic302 = _ic;
SetC(_self291, "_r", Arr(x_298, y_299, w_300, h_301), ref _ic302[55]);
return default;
}, 4, "SVGRect", false);
bbox_41 = Fn((V _self303, int _argc304, V el_310, V _a307, V _a308, V _a309, V[] _rest305) => {
IC[] _ic313 = _ic;
V r_311 = default;
V o_312 = default;
r_311 = Call(boxOf_62, V.Undef, el_310);
o_312 = Object_create(GetC(SVGRect_40, "prototype", ref _ic313[56]));
Object_defineProperty(o_312, ((V)("_r")), Lit(ref _sh[3], _ln[3], (Truthy(r_311) ? Arr(GetC(r_311, "x", ref _ic313[57]), GetC(r_311, "y", ref _ic313[58]), GetC(r_311, "w", ref _ic313[59]), GetC(r_311, "h", ref _ic313[60])) : Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), (true ? V.True : V.False), (false ? V.True : V.False)));
return o_312;
return default;
}, 1, "bbox", false);
rect_42 = Fn((V _self314, int _argc315, V x_321, V y_322, V w_323, V h_324, V[] _rest316) => {
return Lit(ref _sh[4], _ln[4], Call(F_39, V.Undef, x_321), Call(F_39, V.Undef, y_322), Call(F_39, V.Undef, w_323), Call(F_39, V.Undef, h_324));
return default;
}, 4, "rect", false);
nextUp_45 = Fn((V _self325, int _argc326, V v_332, V _a329, V _a330, V _a331, V[] _rest327) => {
if ((!SEq(v_332, v_332) || SEqN(v_332, double.PositiveInfinity))) {
return v_332;
}
if (SEqN(v_332, 0D)) {
return Call(F_39, V.Undef, ((V)(1.401298464324817e-45)));
}
SetIdx(F32_43, 0D, v_332);
OpSetK(U32_44, ((V)(0D)), 0, ((V)((GtN(v_332, 0D) ? 1D : (-1D)))));
return GetI(F32_43, 0);
return default;
}, 1, "nextUp", false);
fromBounds_46 = Fn((V _self333, int _argc334, V l_340, V t_341, V r_342, V b_343, V[] _rest335) => {
V w_344 = default;
V h_345 = default;
w_344 = Call(F_39, V.Undef, ((V)((ToNum(r_342) - ToNum(l_340)))));
h_345 = Call(F_39, V.Undef, ((V)((ToNum(b_343) - ToNum(t_341)))));
if (Lt(Call(F_39, V.Undef, Add(l_340, w_344)), r_342)) {
w_344 = Call(nextUp_45, V.Undef, w_344);
}
if (Lt(Call(F_39, V.Undef, Add(t_341, h_345)), b_343)) {
h_345 = Call(nextUp_45, V.Undef, h_345);
}
return Lit(ref _sh[5], _ln[5], l_340, t_341, w_344, h_345);
return default;
}, 4, "fromBounds", false);
unite_47 = Fn((V _self346, int _argc347, V a_353, V b_354, V _a351, V _a352, V[] _rest348) => {
IC[] _ic359 = _ic;
V x0_355 = default;
V y0_356 = default;
V x1_357 = default;
V y1_358 = default;
if (!(Truthy(a_353))) {
return b_354;
}
if (!(Truthy(b_354))) {
return a_353;
}
x0_355 = ((V)(Min(ToNum(GetC(a_353, "x", ref _ic359[61])), ToNum(GetC(b_354, "x", ref _ic359[62])))));
y0_356 = ((V)(Min(ToNum(GetC(a_353, "y", ref _ic359[63])), ToNum(GetC(b_354, "y", ref _ic359[64])))));
x1_357 = ((V)(Max(ToNum(Call(F_39, V.Undef, Add(GetC(a_353, "x", ref _ic359[65]), GetC(a_353, "w", ref _ic359[66])))), ToNum(Call(F_39, V.Undef, Add(GetC(b_354, "x", ref _ic359[67]), GetC(b_354, "w", ref _ic359[68])))))));
y1_358 = ((V)(Max(ToNum(Call(F_39, V.Undef, Add(GetC(a_353, "y", ref _ic359[69]), GetC(a_353, "h", ref _ic359[70])))), ToNum(Call(F_39, V.Undef, Add(GetC(b_354, "y", ref _ic359[71]), GetC(b_354, "h", ref _ic359[72])))))));
return Call(fromBounds_46, V.Undef, x0_355, y0_356, x1_357, y1_358);
return default;
}, 2, "unite", false);
mapRect_48 = Fn((V _self360, int _argc361, V m_367, V r_368, V _a365, V _a366, V[] _rest362) => {
MC[] _mc379 = _mc;
IC[] _ic377 = _ic;
V xs_369 = default;
V ys_370 = default;
V pts_371 = default;
V i_372 = default;
V x0_373 = default;
V y0_374 = default;
V x1_375 = default;
V y1_376 = default;
if (!(Truthy(m_367))) {
return r_368;
}
xs_369 = Arr();
ys_370 = Arr();
pts_371 = Arr(Arr(GetC(r_368, "x", ref _ic377[73]), GetC(r_368, "y", ref _ic377[74])), Arr(Call(F_39, V.Undef, Add(GetC(r_368, "x", ref _ic377[75]), GetC(r_368, "w", ref _ic377[76]))), GetC(r_368, "y", ref _ic377[77])), Arr(Call(F_39, V.Undef, Add(GetC(r_368, "x", ref _ic377[78]), GetC(r_368, "w", ref _ic377[79]))), Call(F_39, V.Undef, Add(GetC(r_368, "y", ref _ic377[80]), GetC(r_368, "h", ref _ic377[81])))), Arr(GetC(r_368, "x", ref _ic377[82]), Call(F_39, V.Undef, Add(GetC(r_368, "y", ref _ic377[83]), GetC(r_368, "h", ref _ic377[84])))));
{
i_372 = ((V)(0D));
while (true) {
if (!(LtN(i_372, 4D))) break;
PushC(xs_369, ref _mc379[35], Call(F_39, V.Undef, Add(((V)(((ToNum(GetI(m_367, 0)) * ToNum(GetI(GetK(pts_371, i_372), 0))) + (ToNum(GetI(m_367, 2)) * ToNum(GetI(GetK(pts_371, i_372), 1)))))), GetI(m_367, 4))));
PushC(ys_370, ref _mc379[36], Call(F_39, V.Undef, Add(((V)(((ToNum(GetI(m_367, 1)) * ToNum(GetI(GetK(pts_371, i_372), 0))) + (ToNum(GetI(m_367, 3)) * ToNum(GetI(GetK(pts_371, i_372), 1)))))), GetI(m_367, 5))));
PostInc(ref i_372, 1D);
}
}
x0_373 = InvokeC(GetC(GV("Math", ref _ic377[85]), "min", ref _ic377[86]), "apply", ref _mc379[37], V.Null, xs_369);
y0_374 = InvokeC(GetC(GV("Math", ref _ic377[87]), "min", ref _ic377[88]), "apply", ref _mc379[38], V.Null, ys_370);
x1_375 = InvokeC(GetC(GV("Math", ref _ic377[89]), "max", ref _ic377[90]), "apply", ref _mc379[39], V.Null, xs_369);
y1_376 = InvokeC(GetC(GV("Math", ref _ic377[91]), "max", ref _ic377[92]), "apply", ref _mc379[40], V.Null, ys_370);
return Call(fromBounds_46, V.Undef, x0_373, y0_374, x1_375, y1_376);
return default;
}, 2, "mapRect", false);
validUnitDivide_49 = Fn((V _self380, int _argc381, V n_387, V d_388, V _a385, V _a386, V[] _rest382) => {
V r_389 = default;
if (LtN(n_387, 0D)) {
n_387 = ((V)((-ToNum(n_387))));
d_388 = ((V)((-ToNum(d_388))));
}
if (((SEqN(d_388, 0D) || SEqN(n_387, 0D)) || Ge(n_387, d_388))) {
return V.Null;
}
r_389 = Call(F_39, V.Undef, ((V)((ToNum(n_387) / ToNum(d_388)))));
return ((!SEq(r_389, r_389) || SEqN(r_389, 0D)) ? V.Null : r_389);
return default;
}, 2, "validUnitDivide", false);
unitQuadRoots_50 = FnTup((V _self390, int _argc391, V A_397, V B_398, V C_399, V _a396, V[] _rest392) => {
MC[] _mc407 = _mc;
V r0_400 = default;
V dr_401 = default;
V R_402 = default;
V Q_403 = default;
V @out_404 = default;
V a_405 = default;
V b_406 = default;
if (SEqN(A_397, 0D)) {
r0_400 = Call(validUnitDivide_49, V.Undef, ((V)((-ToNum(C_399)))), B_398);
return (SEq(r0_400, V.Null) ? Tup.Of(Arr()) : new Tup(r0_400));
}
dr_401 = ((V)(((ToNum(B_398) * ToNum(B_398)) - ((4D * ToNum(A_397)) * ToNum(C_399)))));
if (LtN(dr_401, 0D)) {
return Tup.Of(Arr());
}
R_402 = Call(F_39, V.Undef, ((V)(System.Math.Sqrt(ToNum(dr_401)))));
if (!(IsFiniteV(R_402))) {
return Tup.Of(Arr());
}
Q_403 = (LtN(B_398, 0D) ? Call(F_39, V.Undef, ((V)((-ToNum(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(B_398) - ToNum(R_402)))))) / 2D))))))))) : Call(F_39, V.Undef, ((V)((-ToNum(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(B_398, R_402))) / 2D))))))))));
@out_404 = Arr();
a_405 = Call(validUnitDivide_49, V.Undef, Q_403, A_397);
b_406 = Call(validUnitDivide_49, V.Undef, C_399, Q_403);
if (!SEq(a_405, V.Null)) {
PushC(@out_404, ref _mc407[41], a_405);
}
if (!SEq(b_406, V.Null)) {
PushC(@out_404, ref _mc407[42], b_406);
}
if (SEqN(GetLen(@out_404), 2D)) {
if (Gt(GetI(@out_404, 0), GetI(@out_404, 1))) {
InvokeC(@out_404, "reverse", ref _mc407[43]);
} else {
if (SEq(GetI(@out_404, 0), GetI(@out_404, 1))) {
InvokeC(@out_404, "pop", ref _mc407[44]);
}
}
}
return Tup.Of(@out_404);
return default;
}, 3, "unitQuadRoots", false);
cubicExtremaT_51 = FnTup((V _self408, int _argc409, V a_415, V b_416, V c_417, V d_418, V[] _rest410) => {
return CallT(unitQuadRoots_50, V.Undef, Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(d_418) - ToNum(a_415))))), Call(F_39, V.Undef, ((V)((3D * ToNum(Call(F_39, V.Undef, ((V)((ToNum(b_416) - ToNum(c_417)))))))))))), Call(F_39, V.Undef, ((V)((2D * ToNum(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(a_415) - ToNum(b_416)))))) - ToNum(b_416))))), c_417))))))), Call(F_39, V.Undef, ((V)((ToNum(b_416) - ToNum(a_415))))));
return default;
}, 4, "cubicExtremaT", false);
evalCubic_52 = Fn((V _self419, int _argc420, V p_426, V t_427, V k_428, V _a425, V[] _rest421) => {
V P0_429 = default;
V P1_430 = default;
V P2_431 = default;
V P3_432 = default;
V A_433 = default;
V B_434 = default;
V C_435 = default;
P0_429 = GetK(GetI(p_426, 0), k_428);
P1_430 = GetK(GetI(p_426, 1), k_428);
P2_431 = GetK(GetI(p_426, 2), k_428);
P3_432 = GetK(GetI(p_426, 3), k_428);
A_433 = Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(P3_432, Call(F_39, V.Undef, ((V)((3D * ToNum(Call(F_39, V.Undef, ((V)((ToNum(P1_430) - ToNum(P2_431))))))))))))) - ToNum(P0_429)))));
B_434 = Call(F_39, V.Undef, ((V)((3D * ToNum(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(P2_431) - ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(P1_430)))))))))), P0_429)))))));
C_435 = Call(F_39, V.Undef, ((V)((3D * ToNum(Call(F_39, V.Undef, ((V)((ToNum(P1_430) - ToNum(P0_429))))))))));
return Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(A_433) * ToNum(t_427))))), B_434))) * ToNum(t_427))))), C_435))) * ToNum(t_427))))), P0_429));
return default;
}, 3, "evalCubic", false);
rotM_57 = FnTup((V _self436, int _argc437, V deg_443, V _a440, V _a441, V _a442, V[] _rest438) => {
V rad_444 = default;
rad_444 = Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, deg_443)) * ToNum(DEG_56)))));
return new Tup(Call(COSZ_54, V.Undef, rad_444), Call(SINZ_53, V.Undef, rad_444));
return default;
}, 1, "rotM", false);
arcToConics_58 = Fn((V _self445, int _argc446, V cur_452, V rx_453, V ry_454, V angle_455, V[] _rest447) => {
MC[] _mc546 = _mc;
V mdx_459 = default;
V mdy_460 = default;
V r1_461 = default;
V tmx_462 = default;
V tmy_463 = default;
V srx_464 = default;
V sry_465 = default;
V sx_466 = default;
V sy_467 = default;
V rs_468 = default;
V irx_469 = default;
V iry_470 = default;
V USX_471 = default;
V UKX_472 = default;
V UKY_473 = default;
V USY_474 = default;
V mapU_475 = default;
V u0_476 = default;
V u1_477 = default;
V dx_478 = default;
V dy_479 = default;
V dd_480 = default;
V sfs_481 = default;
V sf_482 = default;
V ccw_483 = default;
V cx_484 = default;
V cy_485 = default;
V a0x_486 = default;
V a0y_487 = default;
V a1x_488 = default;
V a1y_489 = default;
V th1_490 = default;
V th2_491 = default;
V arc_492 = default;
V PI2_493 = default;
V r2m_494 = default;
V BSX_495 = default;
V BKY_496 = default;
V BKX_497 = default;
V BSY_498 = default;
V mapB_499 = default;
V segs_500 = default;
V tw_501 = default;
V t_502 = default;
V w_503 = default;
V isInt_504 = default;
V expectInts_505 = default;
V @out_506 = default;
V st_507 = default;
V i_508 = default;
V et_509 = default;
V se_510 = default;
V ce_511 = default;
V p1_512 = default;
V p0_513 = default;
V m0_514 = default;
V m1_515 = default;
V large_456 = default;
V sweep_457 = default;
V to_458 = default;
large_456 = (_argc446 > 4 ? _rest447[0] : V.Undef);
sweep_457 = (_argc446 > 5 ? _rest447[1] : V.Undef);
to_458 = (_argc446 > 6 ? _rest447[2] : V.Undef);
if ((!(Truthy(rx_453)) || !(Truthy(ry_454)))) {
return V.Null;
}
if ((SEq(GetI(cur_452, 0), GetI(to_458, 0)) && SEq(GetI(cur_452, 1), GetI(to_458, 1)))) {
return V.Null;
}
rx_453 = Call(F_39, V.Undef, ((V)(System.Math.Abs(ToNum(rx_453)))));
ry_454 = Call(F_39, V.Undef, ((V)(System.Math.Abs(ToNum(ry_454)))));
mdx_459 = Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(GetI(cur_452, 0)) - ToNum(GetI(to_458, 0))))))) * 0.5))));
mdy_460 = Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(GetI(cur_452, 1)) - ToNum(GetI(to_458, 1))))))) * 0.5))));
r1_461 = Call(rotM_57, V.Undef, ((V)((-ToNum(angle_455)))));
tmx_462 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(mdx_459) * ToNum(GetI(r1_461, 0)))))), Call(F_39, V.Undef, ((V)((ToNum(mdy_460) * (-ToNum(GetI(r1_461, 1)))))))));
tmy_463 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(mdy_460) * ToNum(GetI(r1_461, 0)))))), Call(F_39, V.Undef, ((V)((ToNum(mdx_459) * ToNum(GetI(r1_461, 1))))))));
if ((SEqN(GetI(r1_461, 1), 0D) && SEqN(GetI(r1_461, 0), 1D))) {
tmx_462 = mdx_459;
tmy_463 = mdy_460;
}
srx_464 = Call(F_39, V.Undef, ((V)((ToNum(rx_453) * ToNum(rx_453)))));
sry_465 = Call(F_39, V.Undef, ((V)((ToNum(ry_454) * ToNum(ry_454)))));
sx_466 = Call(F_39, V.Undef, ((V)((ToNum(tmx_462) * ToNum(tmx_462)))));
sy_467 = Call(F_39, V.Undef, ((V)((ToNum(tmy_463) * ToNum(tmy_463)))));
rs_468 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(sx_466) / ToNum(srx_464))))), Call(F_39, V.Undef, ((V)((ToNum(sy_467) / ToNum(sry_465)))))));
if (GtN(rs_468, 1D)) {
rs_468 = Call(F_39, V.Undef, ((V)(System.Math.Sqrt(ToNum(rs_468)))));
rx_453 = Call(F_39, V.Undef, ((V)((ToNum(rx_453) * ToNum(rs_468)))));
ry_454 = Call(F_39, V.Undef, ((V)((ToNum(ry_454) * ToNum(rs_468)))));
}
irx_469 = Call(F_39, V.Undef, ((V)((1D / ToNum(rx_453)))));
iry_470 = Call(F_39, V.Undef, ((V)((1D / ToNum(ry_454)))));
USX_471 = Call(F_39, V.Undef, ((V)((ToNum(irx_469) * ToNum(GetI(r1_461, 0))))));
UKX_472 = Call(F_39, V.Undef, ((V)((ToNum(irx_469) * (-ToNum(GetI(r1_461, 1)))))));
UKY_473 = Call(F_39, V.Undef, ((V)((ToNum(iry_470) * ToNum(GetI(r1_461, 1))))));
USY_474 = Call(F_39, V.Undef, ((V)((ToNum(iry_470) * ToNum(GetI(r1_461, 0))))));
mapU_475 = FnTup((V _self516, int _argc517, V p_523, V _a520, V _a521, V _a522, V[] _rest518) => {
if ((SEqN(GetI(r1_461, 1), 0D) && SEqN(GetI(r1_461, 0), 1D))) {
return new Tup(Call(F_39, V.Undef, ((V)((ToNum(GetI(p_523, 0)) * ToNum(irx_469))))), Call(F_39, V.Undef, ((V)((ToNum(GetI(p_523, 1)) * ToNum(iry_470))))));
}
return new Tup(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(GetI(p_523, 0)) * ToNum(USX_471))))), Call(F_39, V.Undef, ((V)((ToNum(GetI(p_523, 1)) * ToNum(UKX_472))))))), Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(GetI(p_523, 1)) * ToNum(USY_474))))), Call(F_39, V.Undef, ((V)((ToNum(GetI(p_523, 0)) * ToNum(UKY_473))))))));
return default;
}, 1, "", false);
u0_476 = Call(mapU_475, V.Undef, cur_452);
u1_477 = Call(mapU_475, V.Undef, to_458);
dx_478 = Call(F_39, V.Undef, ((V)((ToNum(GetI(u1_477, 0)) - ToNum(GetI(u0_476, 0))))));
dy_479 = Call(F_39, V.Undef, ((V)((ToNum(GetI(u1_477, 1)) - ToNum(GetI(u0_476, 1))))));
dd_480 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(dx_478) * ToNum(dx_478))))), Call(F_39, V.Undef, ((V)((ToNum(dy_479) * ToNum(dy_479)))))));
sfs_481 = ((V)(Max(ToNum(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((1D / ToNum(dd_480)))))) - 0.25))))), 0D)));
sf_482 = Call(F_39, V.Undef, ((V)(System.Math.Sqrt(ToNum(sfs_481)))));
ccw_483 = (!(Truthy(sweep_457)) ? V.True : V.False);
if (!SEq(ccw_483, (!(!(Truthy(large_456))) ? V.True : V.False))) {
sf_482 = ((V)((-ToNum(sf_482))));
}
dx_478 = Call(F_39, V.Undef, ((V)((ToNum(dx_478) * ToNum(sf_482)))));
dy_479 = Call(F_39, V.Undef, ((V)((ToNum(dy_479) * ToNum(sf_482)))));
cx_484 = Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(GetI(u0_476, 0), GetI(u1_477, 0)))) * 0.5))))) - ToNum(dy_479)))));
cy_485 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(GetI(u0_476, 1), GetI(u1_477, 1)))) * 0.5)))), dx_478));
a0x_486 = Call(F_39, V.Undef, ((V)((ToNum(GetI(u0_476, 0)) - ToNum(cx_484)))));
a0y_487 = Call(F_39, V.Undef, ((V)((ToNum(GetI(u0_476, 1)) - ToNum(cy_485)))));
a1x_488 = Call(F_39, V.Undef, ((V)((ToNum(GetI(u1_477, 0)) - ToNum(cx_484)))));
a1y_489 = Call(F_39, V.Undef, ((V)((ToNum(GetI(u1_477, 1)) - ToNum(cy_485)))));
th1_490 = Call(F_39, V.Undef, ((V)(FdLibm.Atan2(ToNum(a0y_487), ToNum(a0x_486)))));
th2_491 = Call(F_39, V.Undef, ((V)(FdLibm.Atan2(ToNum(a1y_489), ToNum(a1x_488)))));
arc_492 = Call(F_39, V.Undef, ((V)((ToNum(th2_491) - ToNum(th1_490)))));
PI2_493 = Call(F_39, V.Undef, ((V)((ToNum(PIF_55) * 2D))));
if (Truthy(((LtN(arc_492, 0D) ? V.True : V.False) is var _t524 && !Truthy(_t524) ? _t524 : sweep_457))) {
arc_492 = Call(F_39, V.Undef, Add(arc_492, PI2_493));
} else {
if ((GtN(arc_492, 0D) && !(Truthy(sweep_457)))) {
arc_492 = Call(F_39, V.Undef, ((V)((ToNum(arc_492) - ToNum(PI2_493)))));
}
}
if (Lt(((V)(System.Math.Abs(ToNum(arc_492)))), Call(F_39, V.Undef, ((V)((ToNum(PIF_55) / (1000D * 1000D))))))) {
return V.Null;
}
r2m_494 = Call(rotM_57, V.Undef, angle_455);
BSX_495 = Call(F_39, V.Undef, ((V)((ToNum(GetI(r2m_494, 0)) * ToNum(rx_453)))));
BKY_496 = Call(F_39, V.Undef, ((V)((ToNum(GetI(r2m_494, 1)) * ToNum(rx_453)))));
BKX_497 = Call(F_39, V.Undef, ((V)(((-ToNum(GetI(r2m_494, 1))) * ToNum(ry_454)))));
BSY_498 = Call(F_39, V.Undef, ((V)((ToNum(GetI(r2m_494, 0)) * ToNum(ry_454)))));
mapB_499 = FnTup((V _self525, int _argc526, V p_532, V _a529, V _a530, V _a531, V[] _rest527) => {
if ((SEqN(GetI(r2m_494, 1), 0D) && SEqN(GetI(r2m_494, 0), 1D))) {
return new Tup(Call(F_39, V.Undef, ((V)((ToNum(GetI(p_532, 0)) * ToNum(rx_453))))), Call(F_39, V.Undef, ((V)((ToNum(GetI(p_532, 1)) * ToNum(ry_454))))));
}
return new Tup(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(GetI(p_532, 0)) * ToNum(BSX_495))))), Call(F_39, V.Undef, ((V)((ToNum(GetI(p_532, 1)) * ToNum(BKX_497))))))), Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(GetI(p_532, 1)) * ToNum(BSY_498))))), Call(F_39, V.Undef, ((V)((ToNum(GetI(p_532, 0)) * ToNum(BKY_496))))))));
return default;
}, 1, "", false);
segs_500 = ((V)(System.Math.Ceiling(System.Math.Abs(ToNum(Call(F_39, V.Undef, ((V)((ToNum(arc_492) / ToNum(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(PIF_55)))))) / 3D))))))))))))));
tw_501 = Call(F_39, V.Undef, ((V)((ToNum(arc_492) / ToNum(segs_500)))));
t_502 = Call(F_39, V.Undef, ((V)(FdLibm.Tan(ToNum(Call(F_39, V.Undef, ((V)((0.5 * ToNum(tw_501))))))))));
if (!(IsFiniteV(t_502))) {
return Arr();
}
w_503 = Call(F_39, V.Undef, ((V)(System.Math.Sqrt(ToNum(Call(F_39, V.Undef, Add(((V)(0.5)), Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)(FdLibm.Cos(ToNum(tw_501)))))) * 0.5)))))))))));
isInt_504 = Fn((V _self533, int _argc534, V v_540, V _a537, V _a538, V _a539, V[] _rest535) => {
return (SEqN(v_540, System.Math.Floor(ToNum(v_540))) ? V.True : V.False);
return default;
}, 1, "", false);
expectInts_505 = (((((Le(((V)(System.Math.Abs(ToNum(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(PIF_55) / 2D))))) - System.Math.Abs(ToNum(tw_501)))))))))), Call(F_39, V.Undef, ((V)((1D / 4096D))))) ? V.True : V.False) is var _t541 && !Truthy(_t541) ? _t541 : Call(isInt_504, V.Undef, rx_453)) is var _t542 && !Truthy(_t542) ? _t542 : Call(isInt_504, V.Undef, ry_454)) is var _t543 && !Truthy(_t543) ? _t543 : Call(isInt_504, V.Undef, GetI(to_458, 0))) is var _t544 && !Truthy(_t544) ? _t544 : Call(isInt_504, V.Undef, GetI(to_458, 1)));
@out_506 = Arr();
st_507 = th1_490;
{
i_508 = ((V)(0D));
while (true) {
if (!(Lt(i_508, segs_500))) break;
et_509 = Call(F_39, V.Undef, Add(st_507, tw_501));
se_510 = Call(SINZ_53, V.Undef, et_509);
ce_511 = Call(COSZ_54, V.Undef, et_509);
p1_512 = Arr(Call(F_39, V.Undef, Add(ce_511, cx_484)), Call(F_39, V.Undef, Add(se_510, cy_485)));
p0_513 = Arr(Call(F_39, V.Undef, Add(GetI(p1_512, 0), Call(F_39, V.Undef, ((V)((ToNum(t_502) * ToNum(se_510))))))), Call(F_39, V.Undef, ((V)((ToNum(GetI(p1_512, 1)) - ToNum(Call(F_39, V.Undef, ((V)((ToNum(t_502) * ToNum(ce_511)))))))))));
m0_514 = Call(mapB_499, V.Undef, p0_513);
m1_515 = Call(mapB_499, V.Undef, p1_512);
if (Truthy(expectInts_505)) {
m0_514 = Arr(((V)(Round(ToNum(GetI(m0_514, 0))))), ((V)(Round(ToNum(GetI(m0_514, 1))))));
m1_515 = Arr(((V)(Round(ToNum(GetI(m1_515, 0))))), ((V)(Round(ToNum(GetI(m1_515, 1))))));
}
PushC(@out_506, ref _mc546[45], Arr(m0_514, m1_515, w_503));
st_507 = et_509;
PostInc(ref i_508, 1D);
}
}
if (Truthy(GetLen(@out_506))) {
SetIdx(GetIdx(@out_506, (ToNum(GetLen(@out_506)) - 1D)), 1D, Arr(GetI(to_458, 0), GetI(to_458, 1)));
}
return @out_506;
return default;
}, 7, "arcToConics", false);
conicExtremaT_59 = Fn((V _self547, int _argc548, V a_554, V b_555, V c_556, V w_557, V[] _rest549) => {
V P20_558 = default;
V P10_559 = default;
V wP10_560 = default;
V r_561 = default;
P20_558 = Call(F_39, V.Undef, ((V)((ToNum(c_556) - ToNum(a_554)))));
P10_559 = Call(F_39, V.Undef, ((V)((ToNum(b_555) - ToNum(a_554)))));
wP10_560 = Call(F_39, V.Undef, ((V)((ToNum(w_557) * ToNum(P10_559)))));
r_561 = Call(unitQuadRoots_50, V.Undef, Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(w_557) * ToNum(P20_558)))))) - ToNum(P20_558))))), Call(F_39, V.Undef, ((V)((ToNum(P20_558) - ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(wP10_560)))))))))), wP10_560);
return (SEqN(GetLen(r_561), 1D) ? r_561 : Arr());
return default;
}, 4, "conicExtremaT", false);
evalConic_60 = Fn((V _self562, int _argc563, V p_569, V w_570, V t_571, V k_572, V[] _rest564) => {
V p0_573 = default;
V p1w_574 = default;
V p2_575 = default;
V nA_576 = default;
V nB_577 = default;
V dB_578 = default;
V dA_579 = default;
V num_580 = default;
V den_581 = default;
p0_573 = GetK(GetI(p_569, 0), k_572);
p1w_574 = Call(F_39, V.Undef, ((V)((ToNum(GetK(GetI(p_569, 1), k_572)) * ToNum(w_570)))));
p2_575 = GetK(GetI(p_569, 2), k_572);
nA_576 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(p2_575) - ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(p1w_574)))))))))), p0_573));
nB_577 = Call(F_39, V.Undef, ((V)((2D * ToNum(Call(F_39, V.Undef, ((V)((ToNum(p1w_574) - ToNum(p0_573))))))))));
dB_578 = Call(F_39, V.Undef, ((V)((2D * ToNum(Call(F_39, V.Undef, ((V)((ToNum(w_570) - 1D)))))))));
dA_579 = Call(F_39, V.Undef, ((V)((0D - ToNum(dB_578)))));
num_580 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(nA_576) * ToNum(t_571))))), nB_577))) * ToNum(t_571))))), p0_573));
den_581 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(dA_579) * ToNum(t_571))))), dB_578))) * ToNum(t_571))))), ((V)(1D))));
return Call(F_39, V.Undef, ((V)((ToNum(num_580) / ToNum(den_581)))));
return default;
}, 4, "evalConic", false);
pathTight_61 = Fn((V _self582, int _argc583, V d_589, V _a586, V _a587, V _a588, V[] _rest584) => {
MC[] _mc637 = _mc;
IC[] _ic657 = _ic;
V tk_590 = default;
V i_591 = default;
V cmd_592 = default;
V cur_593 = default;
V start_594 = default;
V lastC_595 = default;
V lastQ_596 = default;
V segs_597 = default;
V n_598 = default;
V abs_599 = default;
V C_600 = default;
V rel_601 = default;
V p_602 = default;
V hx_603 = default;
V vy_604 = default;
V c1_605 = default;
V c2_606 = default;
V e_607 = default;
V qc_608 = default;
V qe_609 = default;
V rx_610 = default;
V ry_611 = default;
V ang_612 = default;
V lg_613 = default;
V sw_614 = default;
V to_615 = default;
V conics_616 = default;
V from_617 = default;
V k_618 = default;
V first_619 = default;
V x0_620 = default;
V y0_621 = default;
V x1_622 = default;
V y1_623 = default;
V add_624 = default;
V s2_625 = default;
V g_626 = default;
V kts_627 = default;
V jk_628 = default;
V qts_629 = default;
V qa_630 = default;
V qb_631 = default;
V jq_632 = default;
V tq_633 = default;
V ev_634 = default;
V ts_635 = default;
V j_636 = default;
tk_590 = (InvokeC(d_589, "match", ref _mc637[46], NewRegExp(RX3, "[a-zA-Z]|[-+]?(?:\\d*\\.\\d+|\\d+\\.?)(?:[eE][-+]?\\d+)?", "g")) is var _t638 && Truthy(_t638) ? _t638 : Arr());
i_591 = ((V)(0D));
cmd_592 = ((V)(""));
cur_593 = Arr(((V)(0D)), ((V)(0D)));
start_594 = Arr(((V)(0D)), ((V)(0D)));
lastC_595 = V.Null;
lastQ_596 = V.Null;
segs_597 = Arr();
n_598 = Fn((V _self639, int _argc640, V _a642, V _a643, V _a644, V _a645, V[] _rest641) => {
return Call(F_39, V.Undef, ((V)(ToNum(GetIdx(tk_590, PostInc(ref i_591, 1D))))));
return default;
}, 0, "", false);
abs_599 = FnTup((V _self646, int _argc647, V rel_653, V x_654, V y_655, V _a652, V[] _rest648) => {
return (Truthy(rel_653) ? new Tup(Call(F_39, V.Undef, Add(GetI(cur_593, 0), x_654)), Call(F_39, V.Undef, Add(GetI(cur_593, 1), y_655))) : new Tup(x_654, y_655));
return default;
}, 3, "", false);
while (Lt(i_591, GetLen(tk_590))) {
if (Truthy(InvokeC(NewRegExp(RX4, "[a-zA-Z]", ""), "test", ref _mc637[47], GetK(tk_590, i_591)))) {
cmd_592 = GetIdx(tk_590, PostInc(ref i_591, 1D));
}
C_600 = InvokeC(cmd_592, "toUpperCase", ref _mc637[48]);
rel_601 = (!SEq(cmd_592, C_600) ? V.True : V.False);
if (SEqS(C_600, "Z")) {
PushC(segs_597, ref _mc637[49], Lit(ref _sh[6], _ln[6], ((V)("Z"))));
cur_593 = start_594;
lastC_595 = (lastQ_596 = V.Null);
if ((Lt(i_591, GetLen(tk_590)) && !(Truthy(InvokeC(NewRegExp(RX4, "[a-zA-Z]", ""), "test", ref _mc637[50], GetK(tk_590, i_591)))))) {
PostInc(ref i_591, 1D);
}
continue;
}
if (Ge(i_591, GetLen(tk_590))) {
break;
}
if (SEqS(C_600, "M")) {
p_602 = Call(abs_599, V.Undef, rel_601, Call(n_598, V.Undef), Call(n_598, V.Undef));
PushC(segs_597, ref _mc637[51], Lit(ref _sh[7], _ln[7], ((V)("M")), Arr(p_602)));
cur_593 = (start_594 = p_602);
cmd_592 = ((V)((Truthy(rel_601) ? "l" : "L")));
lastC_595 = (lastQ_596 = V.Null);
continue;
}
if (SEqS(C_600, "L")) {
p_602 = Call(abs_599, V.Undef, rel_601, Call(n_598, V.Undef), Call(n_598, V.Undef));
PushC(segs_597, ref _mc637[52], Lit(ref _sh[8], _ln[8], ((V)("L")), Arr(cur_593, p_602)));
cur_593 = p_602;
lastC_595 = (lastQ_596 = V.Null);
continue;
}
if (SEqS(C_600, "H")) {
hx_603 = Call(n_598, V.Undef);
p_602 = Arr((Truthy(rel_601) ? Call(F_39, V.Undef, Add(GetI(cur_593, 0), hx_603)) : hx_603), GetI(cur_593, 1));
PushC(segs_597, ref _mc637[53], Lit(ref _sh[9], _ln[9], ((V)("L")), Arr(cur_593, p_602)));
cur_593 = p_602;
lastC_595 = (lastQ_596 = V.Null);
continue;
}
if (SEqS(C_600, "V")) {
vy_604 = Call(n_598, V.Undef);
p_602 = Arr(GetI(cur_593, 0), (Truthy(rel_601) ? Call(F_39, V.Undef, Add(GetI(cur_593, 1), vy_604)) : vy_604));
PushC(segs_597, ref _mc637[54], Lit(ref _sh[10], _ln[10], ((V)("L")), Arr(cur_593, p_602)));
cur_593 = p_602;
lastC_595 = (lastQ_596 = V.Null);
continue;
}
if ((SEqS(C_600, "C") || SEqS(C_600, "S"))) {

if (SEqS(C_600, "C")) {
c1_605 = Call(abs_599, V.Undef, rel_601, Call(n_598, V.Undef), Call(n_598, V.Undef));
} else {
c1_605 = (Truthy(lastC_595) ? Arr(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(GetI(cur_593, 0))))))) - ToNum(GetI(lastC_595, 0)))))), Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(GetI(cur_593, 1))))))) - ToNum(GetI(lastC_595, 1))))))) : cur_593);
}
c2_606 = Call(abs_599, V.Undef, rel_601, Call(n_598, V.Undef), Call(n_598, V.Undef));
e_607 = Call(abs_599, V.Undef, rel_601, Call(n_598, V.Undef), Call(n_598, V.Undef));
PushC(segs_597, ref _mc637[55], Lit(ref _sh[11], _ln[11], ((V)("C")), Arr(cur_593, c1_605, c2_606, e_607)));
lastC_595 = c2_606;
lastQ_596 = V.Null;
cur_593 = e_607;
continue;
}
if ((SEqS(C_600, "Q") || SEqS(C_600, "T"))) {
qc_608 = (SEqS(C_600, "Q") ? Call(abs_599, V.Undef, rel_601, Call(n_598, V.Undef), Call(n_598, V.Undef)) : (Truthy(lastQ_596) ? Arr(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(GetI(cur_593, 0))))))) - ToNum(GetI(lastQ_596, 0)))))), Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(GetI(cur_593, 1))))))) - ToNum(GetI(lastQ_596, 1))))))) : cur_593));
qe_609 = Call(abs_599, V.Undef, rel_601, Call(n_598, V.Undef), Call(n_598, V.Undef));
PushC(segs_597, ref _mc637[56], Lit(ref _sh[12], _ln[12], ((V)("Q")), Arr(cur_593, qc_608, qe_609)));
lastQ_596 = qc_608;
lastC_595 = V.Null;
cur_593 = qe_609;
continue;
}
if (SEqS(C_600, "A")) {
rx_610 = Call(n_598, V.Undef);
ry_611 = Call(n_598, V.Undef);
ang_612 = Call(n_598, V.Undef);
lg_613 = Call(n_598, V.Undef);
sw_614 = Call(n_598, V.Undef);
to_615 = Call(abs_599, V.Undef, rel_601, Call(n_598, V.Undef), Call(n_598, V.Undef));
conics_616 = Call(arcToConics_58, V.Undef, cur_593, rx_610, ry_611, ang_612, lg_613, sw_614, to_615);
if (!(Truthy(conics_616))) {
PushC(segs_597, ref _mc637[57], Lit(ref _sh[13], _ln[13], ((V)("L")), Arr(cur_593, to_615)));
} else {
from_617 = cur_593;
{
k_618 = ((V)(0D));
while (true) {
if (!(Lt(k_618, GetLen(conics_616)))) break;
PushC(segs_597, ref _mc637[58], Lit(ref _sh[14], _ln[14], ((V)("K")), Arr(from_617, GetI(GetK(conics_616, k_618), 0), GetI(GetK(conics_616, k_618), 1)), GetI(GetK(conics_616, k_618), 2)));
from_617 = GetI(GetK(conics_616, k_618), 1);
PostInc(ref k_618, 1D);
}
}
}
cur_593 = to_615;
lastC_595 = (lastQ_596 = V.Null);
continue;
}
PostInc(ref i_591, 1D);
}
if (!(Truthy(GetLen(segs_597)))) {
return V.Null;
}
first_619 = (Truthy(GetC(GetI(segs_597, 0), "p", ref _ic657[94])) ? GetI(GetC(GetI(segs_597, 0), "p", ref _ic657[93]), 0) : Arr(((V)(0D)), ((V)(0D))));
x0_620 = GetI(first_619, 0);
y0_621 = GetI(first_619, 1);
x1_622 = x0_620;
y1_623 = y0_621;
add_624 = Fn((V _self658, int _argc659, V x_665, V y_666, V _a663, V _a664, V[] _rest660) => {
if (Lt(x_665, x0_620)) {
x0_620 = x_665;
}
if (Gt(x_665, x1_622)) {
x1_622 = x_665;
}
if (Lt(y_666, y0_621)) {
y0_621 = y_666;
}
if (Gt(y_666, y1_623)) {
y1_623 = y_666;
}
return default;
}, 2, "", false);
{
s2_625 = ((V)(0D));
while (true) {
if (!(Lt(s2_625, GetLen(segs_597)))) break;
g_626 = GetK(segs_597, s2_625);
if (SEqS(GetC(g_626, "v", ref _ic657[95]), "M")) {
Call(add_624, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[96]), 0), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[97]), 0), 1));
} else {
if (SEqS(GetC(g_626, "v", ref _ic657[98]), "L")) {
Call(add_624, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[99]), 1), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[100]), 1), 1));
} else {
if (SEqS(GetC(g_626, "v", ref _ic657[101]), "K")) {
kts_627 = InvokeC(Call(conicExtremaT_59, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[106]), 0), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[107]), 1), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[108]), 2), 0), GetC(g_626, "w", ref _ic657[109])), "concat", ref _mc637[59], Call(conicExtremaT_59, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[102]), 0), 1), GetI(GetI(GetC(g_626, "p", ref _ic657[103]), 1), 1), GetI(GetI(GetC(g_626, "p", ref _ic657[104]), 2), 1), GetC(g_626, "w", ref _ic657[105])));
{
jk_628 = ((V)(0D));
while (true) {
if (!(Lt(jk_628, GetLen(kts_627)))) break;
Call(add_624, V.Undef, Call(evalConic_60, V.Undef, GetC(g_626, "p", ref _ic657[110]), GetC(g_626, "w", ref _ic657[111]), GetK(kts_627, jk_628), ((V)(0D))), Call(evalConic_60, V.Undef, GetC(g_626, "p", ref _ic657[112]), GetC(g_626, "w", ref _ic657[113]), GetK(kts_627, jk_628), ((V)(1D))));
PostInc(ref jk_628, 1D);
}
}
Call(add_624, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[114]), 2), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[115]), 2), 1));
} else {
if (SEqS(GetC(g_626, "v", ref _ic657[116]), "Q")) {
qts_629 = Arr();
qa_630 = Call(validUnitDivide_49, V.Undef, Call(F_39, V.Undef, ((V)((ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[117]), 0), 0)) - ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[118]), 1), 0)))))), Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[119]), 0), 0)) - ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[120]), 1), 0))))))) - ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[121]), 1), 0)))))), GetI(GetI(GetC(g_626, "p", ref _ic657[122]), 2), 0))));
qb_631 = Call(validUnitDivide_49, V.Undef, Call(F_39, V.Undef, ((V)((ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[123]), 0), 1)) - ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[124]), 1), 1)))))), Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, ((V)((ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[125]), 0), 1)) - ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[126]), 1), 1))))))) - ToNum(GetI(GetI(GetC(g_626, "p", ref _ic657[127]), 1), 1)))))), GetI(GetI(GetC(g_626, "p", ref _ic657[128]), 2), 1))));
if (!SEq(qa_630, V.Null)) {
PushC(qts_629, ref _mc637[60], qa_630);
}
if (!SEq(qb_631, V.Null)) {
PushC(qts_629, ref _mc637[61], qb_631);
}
{
jq_632 = ((V)(0D));
while (true) {
if (!(Lt(jq_632, GetLen(qts_629)))) break;
tq_633 = GetK(qts_629, jq_632);
ev_634 = Fn((V _self670, int _argc671, V k_677, V _a674, V _a675, V _a676, V[] _rest672) => {
IC[] _ic683 = _ic;
V P0_678 = default;
V P1_679 = default;
V P2_680 = default;
V A_681 = default;
V B_682 = default;
P0_678 = GetK(GetI(GetC(g_626, "p", ref _ic683[129]), 0), k_677);
P1_679 = GetK(GetI(GetC(g_626, "p", ref _ic683[130]), 1), k_677);
P2_680 = GetK(GetI(GetC(g_626, "p", ref _ic683[131]), 2), k_677);
A_681 = Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(P2_680) - ToNum(Call(F_39, V.Undef, ((V)((2D * ToNum(P1_679)))))))))), P0_678));
B_682 = Call(F_39, V.Undef, ((V)((2D * ToNum(Call(F_39, V.Undef, ((V)((ToNum(P1_679) - ToNum(P0_678))))))))));
return Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(Call(F_39, V.Undef, Add(Call(F_39, V.Undef, ((V)((ToNum(A_681) * ToNum(tq_633))))), B_682))) * ToNum(tq_633))))), P0_678));
return default;
}, 1, "", false);
Call(add_624, V.Undef, Call(ev_634, V.Undef, ((V)(0D))), Call(ev_634, V.Undef, ((V)(1D))));
PostInc(ref jq_632, 1D);
}
}
Call(add_624, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[132]), 2), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[133]), 2), 1));
} else {
if (SEqS(GetC(g_626, "v", ref _ic657[134]), "C")) {
ts_635 = InvokeC(Call(cubicExtremaT_51, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[139]), 0), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[140]), 1), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[141]), 2), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[142]), 3), 0)), "concat", ref _mc637[62], Call(cubicExtremaT_51, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[135]), 0), 1), GetI(GetI(GetC(g_626, "p", ref _ic657[136]), 1), 1), GetI(GetI(GetC(g_626, "p", ref _ic657[137]), 2), 1), GetI(GetI(GetC(g_626, "p", ref _ic657[138]), 3), 1)));
{
j_636 = ((V)(0D));
while (true) {
if (!(Lt(j_636, GetLen(ts_635)))) break;
Call(add_624, V.Undef, Call(evalCubic_52, V.Undef, GetC(g_626, "p", ref _ic657[143]), GetK(ts_635, j_636), ((V)(0D))), Call(evalCubic_52, V.Undef, GetC(g_626, "p", ref _ic657[144]), GetK(ts_635, j_636), ((V)(1D))));
PostInc(ref j_636, 1D);
}
}
Call(add_624, V.Undef, GetI(GetI(GetC(g_626, "p", ref _ic657[145]), 3), 0), GetI(GetI(GetC(g_626, "p", ref _ic657[146]), 3), 1));
}
}
}
}
}
PostInc(ref s2_625, 1D);
}
}
return Call(fromBounds_46, V.Undef, x0_620, y0_621, x1_622, y1_623);
return default;
}, 1, "pathTight", false);
boxOf_62 = Fn((V _self685, int _argc686, V el_692, V _a689, V _a690, V _a691, V[] _rest687) => {
MC[] _mc721 = _mc;
IC[] _ic709 = _ic;
V tag_693 = default;
V num_694 = default;
V r_695 = default;
V rx_696 = default;
V ry_697 = default;
V x1_698 = default;
V y1_699 = default;
V x2_700 = default;
V y2_701 = default;
V p_702 = default;
V b2_703 = default;
V i_704 = default;
V u_705 = default;
V c_706 = default;
V ch_707 = default;
V cb_708 = default;
tag_693 = GetC(el_692, "localName", ref _ic709[147]);
num_694 = Fn((V _self710, int _argc711, V k_717, V _a714, V _a715, V _a716, V[] _rest712) => {
MC[] _mc718 = _mc;
return Call(F_39, V.Undef, (((V)(ParseFloat((InvokeC(el_692, "getAttribute", ref _mc718[63], k_717) is var _t719 && Truthy(_t719) ? _t719 : ((V)("0")))))) is var _t720 && Truthy(_t720) ? _t720 : ((V)(0D))));
return default;
}, 1, "", false);
if (SEqS(tag_693, "path")) {
return Call(pathTight_61, V.Undef, (InvokeC(el_692, "getAttribute", ref _mc721[64], ((V)("d"))) is var _t722 && Truthy(_t722) ? _t722 : ((V)(""))));
}
if (SEqS(tag_693, "rect")) {
return Call(rect_42, V.Undef, Call(num_694, V.Undef, ((V)("x"))), Call(num_694, V.Undef, ((V)("y"))), Call(num_694, V.Undef, ((V)("width"))), Call(num_694, V.Undef, ((V)("height"))));
}
if (SEqS(tag_693, "circle")) {
r_695 = Call(num_694, V.Undef, ((V)("r")));
return Call(rect_42, V.Undef, Call(F_39, V.Undef, ((V)((ToNum(Call(num_694, V.Undef, ((V)("cx")))) - ToNum(r_695))))), Call(F_39, V.Undef, ((V)((ToNum(Call(num_694, V.Undef, ((V)("cy")))) - ToNum(r_695))))), Call(F_39, V.Undef, ((V)((ToNum(r_695) * 2D)))), Call(F_39, V.Undef, ((V)((ToNum(r_695) * 2D)))));
}
if (SEqS(tag_693, "ellipse")) {
rx_696 = Call(num_694, V.Undef, ((V)("rx")));
ry_697 = Call(num_694, V.Undef, ((V)("ry")));
return Call(rect_42, V.Undef, Call(F_39, V.Undef, ((V)((ToNum(Call(num_694, V.Undef, ((V)("cx")))) - ToNum(rx_696))))), Call(F_39, V.Undef, ((V)((ToNum(Call(num_694, V.Undef, ((V)("cy")))) - ToNum(ry_697))))), Call(F_39, V.Undef, ((V)((ToNum(rx_696) * 2D)))), Call(F_39, V.Undef, ((V)((ToNum(ry_697) * 2D)))));
}
if (SEqS(tag_693, "line")) {
x1_698 = Call(num_694, V.Undef, ((V)("x1")));
y1_699 = Call(num_694, V.Undef, ((V)("y1")));
x2_700 = Call(num_694, V.Undef, ((V)("x2")));
y2_701 = Call(num_694, V.Undef, ((V)("y2")));
return Call(rect_42, V.Undef, ((V)(Min(ToNum(x1_698), ToNum(x2_700)))), ((V)(Min(ToNum(y1_699), ToNum(y2_701)))), ((V)(System.Math.Abs((ToNum(x2_700) - ToNum(x1_698))))), ((V)(System.Math.Abs((ToNum(y2_701) - ToNum(y1_699))))));
}
if ((SEqS(tag_693, "polygon") || SEqS(tag_693, "polyline"))) {
p_702 = InvokeC(InvokeC(InvokeC((InvokeC(el_692, "getAttribute", ref _mc721[65], ((V)("points"))) is var _t723 && Truthy(_t723) ? _t723 : ((V)(""))), "split", ref _mc721[66], NewRegExp(RX5, "[\\s,]+", "")), "filter", ref _mc721[67], GV("Boolean", ref _ic709[149])), "map", ref _mc721[68], GV("Number", ref _ic709[148]));
b2_703 = V.Null;
{
i_704 = ((V)(0D));
while (true) {
if (!(Lt(Add(i_704, ((V)(1D))), GetLen(p_702)))) break;
b2_703 = Call(unite_47, V.Undef, b2_703, Call(rect_42, V.Undef, GetK(p_702, i_704), GetK(p_702, Add(i_704, ((V)(1D)))), ((V)(0D)), ((V)(0D))));
i_704 = Add(i_704, ((V)(2D)));
}
}
return b2_703;
}
if ((((SEqS(tag_693, "g") || SEqS(tag_693, "svg")) || SEqS(tag_693, "a")) || SEqS(tag_693, "switch"))) {
u_705 = V.Null;
{
c_706 = ((V)(0D));
while (true) {
if (!(Lt(c_706, GetLen(GetC(el_692, "childNodes", ref _ic709[150]))))) break;
ch_707 = GetK(GetC(el_692, "childNodes", ref _ic709[151]), c_706);
if (Truthy(((!SEqN(GetC(ch_707, "nodeType", ref _ic709[152]), 1D) ? V.True : V.False) is var _t726 && Truthy(_t726) ? _t726 : InvokeC(NewRegExp(RX6, "^(defs|clipPath|mask|linearGradient|radialGradient|pattern|filter|style|title|desc|metadata|script|symbol|marker)$", ""), "test", ref _mc721[69], GetC(ch_707, "localName", ref _ic709[153]))))) {
goto _cont725;
}
if (Truthy((((SEqS(GetC(GetC(ch_707, "style", ref _ic709[154]), "display", ref _ic709[155]), "none") || SEqS(InvokeC(ch_707, "getAttribute", ref _mc721[70], ((V)("display"))), "none")) ? V.True : V.False) is var _t728 && Truthy(_t728) ? _t728 : (GetC(root_8, "__cssHidden", ref _ic709[156]) is var _t727 && !Truthy(_t727) ? _t727 : InvokeC(root_8, "__cssHidden", ref _mc721[71], ch_707))))) {
goto _cont725;
}
cb_708 = Call(boxOf_62, V.Undef, ch_707);
if (Truthy(cb_708)) {
u_705 = Call(unite_47, V.Undef, u_705, Call(mapRect_48, V.Undef, Call(parseTransform_64, V.Undef, InvokeC(ch_707, "getAttribute", ref _mc721[72], ((V)("transform")))), cb_708));
}
_cont725: ;
PostInc(ref c_706, 1D);
}
}
return u_705;
}
return V.Null;
return default;
}, 1, "boxOf", false);
mul_63 = Fn((V _self729, int _argc730, V a_736, V c_737, V _a734, V _a735, V[] _rest731) => {
if (!(Truthy(a_736))) {
return c_737;
}
if (!(Truthy(c_737))) {
return a_736;
}
return Arr(((V)(((ToNum(GetI(a_736, 0)) * ToNum(GetI(c_737, 0))) + (ToNum(GetI(a_736, 2)) * ToNum(GetI(c_737, 1)))))), ((V)(((ToNum(GetI(a_736, 1)) * ToNum(GetI(c_737, 0))) + (ToNum(GetI(a_736, 3)) * ToNum(GetI(c_737, 1)))))), ((V)(((ToNum(GetI(a_736, 0)) * ToNum(GetI(c_737, 2))) + (ToNum(GetI(a_736, 2)) * ToNum(GetI(c_737, 3)))))), ((V)(((ToNum(GetI(a_736, 1)) * ToNum(GetI(c_737, 2))) + (ToNum(GetI(a_736, 3)) * ToNum(GetI(c_737, 3)))))), Add(((V)(((ToNum(GetI(a_736, 0)) * ToNum(GetI(c_737, 4))) + (ToNum(GetI(a_736, 2)) * ToNum(GetI(c_737, 5)))))), GetI(a_736, 4)), Add(((V)(((ToNum(GetI(a_736, 1)) * ToNum(GetI(c_737, 4))) + (ToNum(GetI(a_736, 3)) * ToNum(GetI(c_737, 5)))))), GetI(a_736, 5)));
return default;
}, 2, "mul", false);
parseTransform_64 = Fn((V _self738, int _argc739, V s_745, V _a742, V _a743, V _a744, V[] _rest740) => {
MC[] _mc754 = _mc;
IC[] _ic763 = _ic;
V m_746 = default;
V re_747 = default;
V t_748 = default;
V v_749 = default;
V k_750 = default;
V rr_751 = default;
V cs_752 = default;
V sn_753 = default;
if (!(Truthy(s_745))) {
return V.Null;
}
m_746 = V.Null;
re_747 = NewRegExp(RX7, "(matrix|translate|scale|rotate|skewX|skewY)\\s*\\(([^)]*)\\)", "g");
while (Truthy((t_748 = InvokeC(re_747, "exec", ref _mc754[73], s_745)))) {
v_749 = InvokeC(InvokeC(InvokeC(GetI(t_748, 2), "split", ref _mc754[74], NewRegExp(RX5, "[\\s,]+", "")), "filter", ref _mc754[75], GV("Boolean", ref _ic763[157])), "map", ref _mc754[76], Fn((V _self755, int _argc756, V x_762, V _a759, V _a760, V _a761, V[] _rest757) => {
return Call(F_39, V.Undef, ((V)(ToNum(x_762))));
return default;
}, 1, "", false));
if (SEqS(GetI(t_748, 1), "matrix")) {
k_750 = v_749;
} else {
if (SEqS(GetI(t_748, 1), "translate")) {
k_750 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), (GetI(v_749, 0) is var _t764 && Truthy(_t764) ? _t764 : ((V)(0D))), (GetI(v_749, 1) is var _t765 && Truthy(_t765) ? _t765 : ((V)(0D))));
} else {
if (SEqS(GetI(t_748, 1), "scale")) {
k_750 = Arr(GetI(v_749, 0), ((V)(0D)), ((V)(0D)), (GtN(GetLen(v_749), 1D) ? GetI(v_749, 1) : GetI(v_749, 0)), ((V)(0D)), ((V)(0D)));
} else {
if (SEqS(GetI(t_748, 1), "rotate")) {
rr_751 = ((V)(((ToNum(GetI(v_749, 0)) * System.Math.PI) / 180D)));
cs_752 = ((V)(FdLibm.Cos(ToNum(rr_751))));
sn_753 = ((V)(FdLibm.Sin(ToNum(rr_751))));
k_750 = Arr(cs_752, sn_753, ((V)((-ToNum(sn_753)))), cs_752, ((V)(0D)), ((V)(0D)));
if (GtN(GetLen(v_749), 2D)) {
k_750 = Call(mul_63, V.Undef, Call(mul_63, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), GetI(v_749, 1), GetI(v_749, 2)), k_750), Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)((-ToNum(GetI(v_749, 1))))), ((V)((-ToNum(GetI(v_749, 2)))))));
}
} else {
if (SEqS(GetI(t_748, 1), "skewX")) {
k_750 = Arr(((V)(1D)), ((V)(0D)), ((V)(FdLibm.Tan(((ToNum(GetI(v_749, 0)) * System.Math.PI) / 180D)))), ((V)(1D)), ((V)(0D)), ((V)(0D)));
} else {
k_750 = Arr(((V)(1D)), ((V)(FdLibm.Tan(((ToNum(GetI(v_749, 0)) * System.Math.PI) / 180D)))), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)));
}
}
}
}
}
m_746 = Call(mul_63, V.Undef, m_746, k_750);
}
return m_746;
return default;
}, 1, "parseTransform", false);
specified_70 = Fn((V _self766, int _argc767, V el_773, V k_774, V _a771, V _a772, V[] _rest768) => {
MC[] _mc781 = _mc;
IC[] _ic779 = _ic;
V att_775 = default;
V e_776 = default;
V v_777 = default;
att_775 = Call(kebab_16, V.Undef, k_774);
{
e_776 = el_773;
while (true) {
if (!(Truthy((e_776 is var _t780 && !Truthy(_t780) ? _t780 : (SEqN(GetC(e_776, "nodeType", ref _ic779[158]), 1D) ? V.True : V.False))))) break;
v_777 = GetK(GetC(e_776, "style", ref _ic779[159]), k_774);
if ((v_777.IsNullish || SEqS(v_777, ""))) {
v_777 = InvokeC(e_776, "getAttribute", ref _mc781[77], att_775);
}
if (((!v_777.IsNullish && !SEqS(v_777, "")) && !SEqS(v_777, "inherit"))) {
return InvokeC(((V)(ToStrS(v_777))), "trim", ref _mc781[78]);
}
if ((!(Truthy(GetK(CS_INH_65, k_774))) && !SEqS(v_777, "inherit"))) {
return V.Null;
}
e_776 = GetC(e_776, "parentNode", ref _ic779[160]);
}
}
return V.Null;
return default;
}, 2, "specified", false);
cssColor_71 = Fn((V _self782, int _argc783, V v_789, V _a786, V _a787, V _a788, V[] _rest784) => {
MC[] _mc801 = _mc;
IC[] _ic802 = _ic;
V s_790 = default;
V c_791 = default;
V a_792 = default;
V m_793 = default;
V h_794 = default;
V p_795 = default;
V q_796 = default;
V H_797 = default;
V S_798 = default;
V L_799 = default;
V hue_800 = default;
s_790 = InvokeC(InvokeC(((V)(ToStrS(v_789))), "trim", ref _mc801[79]), "toLowerCase", ref _mc801[80]);
c_791 = V.Null;
a_792 = ((V)(1D));
if (SEqS(s_790, "transparent")) {
return ((V)("rgba(0, 0, 0, 0)"));
}
if (Truthy(GetK(NAMED_69, s_790))) {
c_791 = GetK(NAMED_69, s_790);
} else {
if (Truthy((m_793 = InvokeC(NewRegExp(RX8, "^#([0-9a-f]{3,8})$", ""), "exec", ref _mc801[81], s_790)))) {
h_794 = GetI(m_793, 1);
if ((SEqN(GetLen(h_794), 3D) || SEqN(GetLen(h_794), 4D))) {
h_794 = InvokeC(h_794, "replace", ref _mc801[82], NewRegExp(RX9, ".", "g"), ((V)("$&$&")));
}
if ((!SEqN(GetLen(h_794), 6D) && !SEqN(GetLen(h_794), 8D))) {
return V.Null;
}
c_791 = Arr(((V)(ParseInt(InvokeC(h_794, "slice", ref _mc801[83], ((V)(0D)), ((V)(2D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(h_794, "slice", ref _mc801[84], ((V)(2D)), ((V)(4D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(h_794, "slice", ref _mc801[85], ((V)(4D)), ((V)(6D))), ((V)(16D))))));
if (SEqN(GetLen(h_794), 8D)) {
a_792 = ((V)((ParseInt(InvokeC(h_794, "slice", ref _mc801[86], ((V)(6D)), ((V)(8D))), ((V)(16D))) / 255D)));
}
} else {
if (Truthy((m_793 = InvokeC(NewRegExp(RX10, "^rgba?\\(([^)]*)\\)$", ""), "exec", ref _mc801[87], s_790)))) {
p_795 = InvokeC(InvokeC(GetI(m_793, 1), "split", ref _mc801[88], NewRegExp(RX11, "[\\s,\\/]+", "")), "filter", ref _mc801[89], GV("Boolean", ref _ic802[161]));
c_791 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc801[91], Fn((V _self803, int _argc804, V i_810, V _a807, V _a808, V _a809, V[] _rest805) => {
MC[] _mc813 = _mc;
V x_811 = default;
x_811 = (GetK(p_795, i_810) is var _t812 && Truthy(_t812) ? _t812 : ((V)("0")));
return ((V)(Round((SEqS(InvokeC(x_811, "slice", ref _mc813[90], ((V)((-1D)))), "%") ? (ParseFloat(x_811) * 2.55) : ParseFloat(x_811)))));
return default;
}, 1, "", false));
if (!GetI(p_795, 3).IsNullish) {
a_792 = ((V)((SEqS(InvokeC(GetI(p_795, 3), "slice", ref _mc801[92], ((V)((-1D)))), "%") ? (ParseFloat(GetI(p_795, 3)) / 100D) : ParseFloat(GetI(p_795, 3)))));
}
} else {
if (Truthy((m_793 = InvokeC(NewRegExp(RX12, "^hsla?\\(([^)]*)\\)$", ""), "exec", ref _mc801[93], s_790)))) {
q_796 = InvokeC(InvokeC(GetI(m_793, 1), "split", ref _mc801[94], NewRegExp(RX11, "[\\s,\\/]+", "")), "filter", ref _mc801[95], GV("Boolean", ref _ic802[162]));
H_797 = ((V)(((((ParseFloat(GetI(q_796, 0)) % 360D) + 360D) % 360D) / 360D)));
S_798 = ((V)((ParseFloat(GetI(q_796, 1)) / 100D)));
L_799 = ((V)((ParseFloat(GetI(q_796, 2)) / 100D)));
hue_800 = Fn((V _self814, int _argc815, V t_821, V _a818, V _a819, V _a820, V[] _rest816) => {
V Q_822 = default;
V P_823 = default;
t_821 = ((V)((ToNum(Add(t_821, ((V)(1D)))) % 1D)));
Q_822 = ((V)((LtN(L_799, 0.5) ? (ToNum(L_799) * ToNum(Add(((V)(1D)), S_798))) : (ToNum(Add(L_799, S_798)) - (ToNum(L_799) * ToNum(S_798))))));
P_823 = ((V)(((2D * ToNum(L_799)) - ToNum(Q_822))));
return (LtN(t_821, (1D / 6D)) ? Add(P_823, ((V)((((ToNum(Q_822) - ToNum(P_823)) * 6D) * ToNum(t_821))))) : (LtN(t_821, 0.5) ? Q_822 : (LtN(t_821, (2D / 3D)) ? Add(P_823, ((V)((((ToNum(Q_822) - ToNum(P_823)) * ((2D / 3D) - ToNum(t_821))) * 6D)))) : P_823)));
return default;
}, 1, "", false);
c_791 = InvokeC(Arr(Call(hue_800, V.Undef, Add(H_797, ((V)((1D / 3D))))), Call(hue_800, V.Undef, H_797), Call(hue_800, V.Undef, ((V)((ToNum(H_797) - (1D / 3D)))))), "map", ref _mc801[96], Fn((V _self824, int _argc825, V x_831, V _a828, V _a829, V _a830, V[] _rest826) => {
return ((V)(Round((ToNum(x_831) * 255D))));
return default;
}, 1, "", false));
if (!GetI(q_796, 3).IsNullish) {
a_792 = ((V)((SEqS(InvokeC(GetI(q_796, 3), "slice", ref _mc801[97], ((V)((-1D)))), "%") ? (ParseFloat(GetI(q_796, 3)) / 100D) : ParseFloat(GetI(q_796, 3)))));
}
}
}
}
}
if (Truthy(((!(Truthy(c_791)) ? V.True : V.False) is var _t840 && Truthy(_t840) ? _t840 : InvokeC(c_791, "some", ref _mc801[98], Fn((V _self832, int _argc833, V x_839, V _a836, V _a837, V _a838, V[] _rest834) => {
return (!SEq(x_839, x_839) ? V.True : V.False);
return default;
}, 1, "", false))))) {
return V.Null;
}
c_791 = InvokeC(c_791, "map", ref _mc801[99], Fn((V _self841, int _argc842, V x_848, V _a845, V _a846, V _a847, V[] _rest843) => {
return ((V)(Max(0D, Min(255D, ToNum(x_848)))));
return default;
}, 1, "", false));
return ((V)(((GeN(a_792, 1D) || !SEq(a_792, a_792)) ? JsStrBuf.Begin().S("rgb(").V(InvokeC(c_791, "join", ref _mc801[100], ((V)(", ")))).S(")").End() : JsStrBuf.Begin().S("rgba(").V(InvokeC(c_791, "join", ref _mc801[101], ((V)(", ")))).S(", ").N(Max(0D, ToNum(a_792))).S(")").End())));
return default;
}, 1, "cssColor", false);
computed_72 = Fn((V _self849, int _argc850, V el_856, V k_857, V _a854, V _a855, V[] _rest851) => {
MC[] _mc864 = _mc;
IC[] _ic863 = _ic;
V v_858 = default;
V u_859 = default;
V n_860 = default;
V w_861 = default;
v_858 = Call(specified_70, V.Undef, el_856, k_857);
if (SEqS(k_857, "display")) {
return (Truthy(((SEqS(v_858, "none") ? V.True : V.False) is var _t866 && Truthy(_t866) ? _t866 : (GetC(root_8, "__cssHidden", ref _ic863[163]) is var _t865 && !Truthy(_t865) ? _t865 : InvokeC(root_8, "__cssHidden", ref _mc864[102], el_856)))) ? ((V)("none")) : (v_858 is var _t862 && Truthy(_t862) ? _t862 : ((V)("inline"))));
}
if (v_858.IsNullish) {
v_858 = GetK(CS_DEF_66, k_857);
}
if (Truthy(GetK(CS_PAINT_67, k_857))) {
if (SEqS(InvokeC(v_858, "toLowerCase", ref _mc864[103]), "currentcolor")) {
return Call(computed_72, V.Undef, el_856, ((V)("color")));
}
u_859 = InvokeC(NewRegExp(RX13, "^url\\(\\s*[\"']?([^\"')]+)[\"']?\\s*\\)", ""), "exec", ref _mc864[104], v_858);
if (Truthy(u_859)) {
return ((V)(JsStrBuf.Begin().S("url(\"").V(GetI(u_859, 1)).S("\")").End()));
}
if (SEqS(v_858, "none")) {
return ((V)("none"));
}
return (Call(cssColor_71, V.Undef, v_858) is var _t867 && Truthy(_t867) ? _t867 : v_858);
}
if (Truthy(GetK(CS_NUM_68, k_857))) {
n_860 = ((V)((SEqS(InvokeC(v_858, "slice", ref _mc864[105], ((V)((-1D)))), "%") ? (ParseFloat(v_858) / 100D) : ParseFloat(v_858))));
return ((V)(ToStrS(((V)((!SEq(n_860, n_860) ? 1D : Max(0D, Min(1D, ToNum(n_860)))))))));
}
if (SEqS(k_857, "strokeWidth")) {
w_861 = ((V)(ParseFloat(v_858)));
return ((V)(JsStrBuf.Begin().V((!SEq(w_861, w_861) ? ((V)(1D)) : w_861)).S("px").End()));
}
return v_858;
return default;
}, 2, "computed", false);
CStyle_73 = Fn((V _self868, int _argc869, V el_875, V _a872, V _a873, V _a874, V[] _rest870) => {
MC[] _mc881 = _mc;
IC[] _ic878 = _ic;
V st_876 = default;
V k_877 = default;
Object_defineProperty(_self868, ((V)("_el")), Lit(ref _sh[15], _ln[15], el_875, (false ? V.True : V.False)));
st_876 = (el_875 is var _t879 && !Truthy(_t879) ? _t879 : GetC(el_875, "style", ref _ic878[164]));
if (Truthy(st_876)) {
{
foreach (V _k880 in ForInKeys(st_876)) {
k_877 = _k880;
if (Truthy((InvokeC(GetC(GetC(GV("Object", ref _ic878[165]), "prototype", ref _ic878[166]), "hasOwnProperty", ref _ic878[167]), "call", ref _mc881[106], st_876, k_877) is var _t882 && !Truthy(_t882) ? _t882 : (!(Truthy(InvokeC(GetC(GetC(GV("Object", ref _ic878[168]), "prototype", ref _ic878[169]), "hasOwnProperty", ref _ic878[170]), "call", ref _mc881[107], CS_DEF_66, k_877))) ? V.True : V.False)))) {
SetK(_self868, k_877, GetK(st_876, k_877));
}
}
}
}
return default;
}, 1, "CStyle", false);
Mat_74 = Fn((V _self883, int _argc884, V a_890, V b_891, V c_892, V d_893, V[] _rest885) => {
IC[] _ic896 = _ic;
V e_894 = default;
V f_895 = default;
e_894 = (_argc884 > 4 ? _rest885[0] : V.Undef);
f_895 = (_argc884 > 5 ? _rest885[1] : V.Undef);
SetC(_self883, "a", a_890, ref _ic896[171]);
SetC(_self883, "b", b_891, ref _ic896[172]);
SetC(_self883, "c", c_892, ref _ic896[173]);
SetC(_self883, "d", d_893, ref _ic896[174]);
SetC(_self883, "e", e_894, ref _ic896[175]);
SetC(_self883, "f", f_895, ref _ic896[176]);
return default;
}, 6, "Mat", false);
Pt_75 = Fn((V _self897, int _argc898, V x_904, V y_905, V _a902, V _a903, V[] _rest899) => {
IC[] _ic907 = _ic;
SetC(_self897, "x", (((V)(ToNum(x_904))) is var _t906 && Truthy(_t906) ? _t906 : ((V)(0D))), ref _ic907[177]);
SetC(_self897, "y", (((V)(ToNum(y_905))) is var _t908 && Truthy(_t908) ? _t908 : ((V)(0D))), ref _ic907[178]);
SetC(_self897, "z", ((V)(0D)), ref _ic907[179]);
SetC(_self897, "w", ((V)(1D)), ref _ic907[180]);
return default;
}, 2, "Pt", false);
geoOf_78 = Fn((V _self909, int _argc910, V el_916, V _a913, V _a914, V _a915, V[] _rest911) => {
MC[] _mc932 = _mc;
IC[] _ic931 = _ic;
V tag_917 = default;
V key_918 = default;
V i_919 = default;
V g_920 = default;
V subs_921 = default;
V len_922 = default;
V x0_923 = default;
V y0_924 = default;
V x1_925 = default;
V y1_926 = default;
V s_927 = default;
V p_928 = default;
V n_929 = default;
V j_930 = default;
tag_917 = GetC(el_916, "localName", ref _ic931[181]);
if (SEqS(tag_917, "path")) {
key_918 = (InvokeC(el_916, "getAttribute", ref _mc932[108], ((V)("d"))) is var _t933 && Truthy(_t933) ? _t933 : ((V)("")));
} else {
if (Truthy(GetK(GEO_ATTRS_77, tag_917))) {
key_918 = ((V)(""));
{
i_919 = ((V)(0D));
while (true) {
if (!(Lt(i_919, GetLen(GetK(GEO_ATTRS_77, tag_917))))) break;
key_918 = ((V)(JsStrBuf.Begin().V(key_918).V(InvokeC(el_916, "getAttribute", ref _mc932[109], GetK(GetK(GEO_ATTRS_77, tag_917), i_919))).S(",").End()));
PostInc(ref i_919, 1D);
}
}
} else {
return V.Null;
}
}
g_920 = GetC(el_916, "__geo", ref _ic931[182]);
if (Truthy((g_920 is var _t935 && !Truthy(_t935) ? _t935 : (SEq(GetC(g_920, "key", ref _ic931[183]), key_918) ? V.True : V.False)))) {
return g_920;
}
subs_921 = (SEqS(tag_917, "path") ? Call(pathSubs_80, V.Undef, key_918) : Call(shapeSubs_79, V.Undef, el_916, tag_917));
len_922 = ((V)(0D));
x0_923 = ((V)(double.PositiveInfinity));
y0_924 = ((V)(double.PositiveInfinity));
x1_925 = ((V)((-double.PositiveInfinity)));
y1_926 = ((V)((-double.PositiveInfinity)));
{
s_927 = ((V)(0D));
while (true) {
if (!(Lt(s_927, GetLen(subs_921)))) break;
p_928 = GetC(GetK(subs_921, s_927), "p", ref _ic931[184]);
n_929 = GetLen(p_928);
{
j_930 = ((V)(0D));
while (true) {
if (!(Lt(j_930, n_929))) break;
if (Lt(GetK(p_928, j_930), x0_923)) {
x0_923 = GetK(p_928, j_930);
}
if (Gt(GetK(p_928, j_930), x1_925)) {
x1_925 = GetK(p_928, j_930);
}
if (Lt(GetK(p_928, Add(j_930, ((V)(1D)))), y0_924)) {
y0_924 = GetK(p_928, Add(j_930, ((V)(1D))));
}
if (Gt(GetK(p_928, Add(j_930, ((V)(1D)))), y1_926)) {
y1_926 = GetK(p_928, Add(j_930, ((V)(1D))));
}
if (GeN(j_930, 2D)) {
len_922 = Add(len_922, ((V)(Hypot((ToNum(GetK(p_928, j_930)) - ToNum(GetIdx(p_928, (ToNum(j_930) - 2D)))), (ToNum(GetK(p_928, Add(j_930, ((V)(1D))))) - ToNum(GetIdx(p_928, (ToNum(j_930) - 1D))))))));
}
j_930 = Add(j_930, ((V)(2D)));
}
}
if (Truthy((GetC(GetK(subs_921, s_927), "closed", ref _ic931[185]) is var _t938 && !Truthy(_t938) ? _t938 : (GeN(n_929, 4D) ? V.True : V.False)))) {
len_922 = Add(len_922, ((V)(Hypot((ToNum(GetI(p_928, 0)) - ToNum(GetIdx(p_928, (ToNum(n_929) - 2D)))), (ToNum(GetI(p_928, 1)) - ToNum(GetIdx(p_928, (ToNum(n_929) - 1D))))))));
}
PostInc(ref s_927, 1D);
}
}
g_920 = Lit(ref _sh[16], _ln[16], key_918, subs_921, len_922, x0_923, y0_924, x1_925, y1_926, (SEqS(Call(computed_72, V.Undef, el_916, ((V)("fillRule"))), "evenodd") ? V.True : V.False));
SetC(el_916, "__geo", g_920, ref _ic931[186]);
return g_920;
return default;
}, 1, "geoOf", false);
shapeSubs_79 = FnTup((V _self939, int _argc940, V el_946, V tag_947, V _a944, V _a945, V[] _rest941) => {
MC[] _mc979 = _mc;
IC[] _ic996 = _ic;
V num_948 = default;
V p_949 = default;
V N_950 = default;
V i_951 = default;
V cx_952 = default;
V cy_953 = default;
V rx_954 = default;
V ry_955 = default;
V t_956 = default;
V x_957 = default;
V y_958 = default;
V w_959 = default;
V h_960 = default;
V rX_961 = default;
V rY_962 = default;
V ax_963 = default;
V ay_964 = default;
V corner_965 = default;
V v_966 = default;
num_948 = Fn((V _self967, int _argc968, V k_974, V _a971, V _a972, V _a973, V[] _rest969) => {
MC[] _mc975 = _mc;
return (((V)(ParseFloat((InvokeC(el_946, "getAttribute", ref _mc975[110], k_974) is var _t976 && Truthy(_t976) ? _t976 : ((V)("0")))))) is var _t977 && Truthy(_t977) ? _t977 : ((V)(0D)));
return default;
}, 1, "", false);
p_949 = Arr();
N_950 = ((V)(32D));
if ((SEqS(tag_947, "circle") || SEqS(tag_947, "ellipse"))) {
cx_952 = Call(num_948, V.Undef, ((V)("cx")));
cy_953 = Call(num_948, V.Undef, ((V)("cy")));
rx_954 = (SEqS(tag_947, "circle") ? Call(num_948, V.Undef, ((V)("r"))) : Call(num_948, V.Undef, ((V)("rx"))));
ry_955 = (SEqS(tag_947, "circle") ? rx_954 : Call(num_948, V.Undef, ((V)("ry"))));
if ((!(GtN(rx_954, 0D)) || !(GtN(ry_955, 0D)))) {
return Tup.Of(Arr());
}
{
i_951 = ((V)(0D));
while (true) {
if (!(Lt(i_951, N_950))) break;
t_956 = ((V)((((2D * System.Math.PI) * ToNum(i_951)) / ToNum(N_950))));
InvokeC(p_949, "push", ref _mc979[111], Add(cx_952, ((V)((ToNum(rx_954) * FdLibm.Cos(ToNum(t_956)))))), Add(cy_953, ((V)((ToNum(ry_955) * FdLibm.Sin(ToNum(t_956)))))));
PostInc(ref i_951, 1D);
}
}
return new Tup(Lit(ref _sh[17], _ln[17], p_949, (true ? V.True : V.False)));
}
if (SEqS(tag_947, "rect")) {
x_957 = Call(num_948, V.Undef, ((V)("x")));
y_958 = Call(num_948, V.Undef, ((V)("y")));
w_959 = Call(num_948, V.Undef, ((V)("width")));
h_960 = Call(num_948, V.Undef, ((V)("height")));
rX_961 = InvokeC(el_946, "getAttribute", ref _mc979[112], ((V)("rx")));
rY_962 = InvokeC(el_946, "getAttribute", ref _mc979[113], ((V)("ry")));
if ((!(GtN(w_959, 0D)) || !(GtN(h_960, 0D)))) {
return Tup.Of(Arr());
}
ax_963 = ((V)(Min((ToNum(w_959) / 2D), Max(0D, ToNum((((V)(ParseFloat((!rX_961.IsNullish ? rX_961 : rY_962)))) is var _t980 && Truthy(_t980) ? _t980 : ((V)(0D))))))));
ay_964 = ((V)(Min((ToNum(h_960) / 2D), Max(0D, ToNum((((V)(ParseFloat((!rY_962.IsNullish ? rY_962 : rX_961)))) is var _t981 && Truthy(_t981) ? _t981 : ((V)(0D))))))));
if ((!(Truthy(ax_963)) || !(Truthy(ay_964)))) {
return new Tup(Lit(ref _sh[18], _ln[18], Arr(x_957, y_958, Add(x_957, w_959), y_958, Add(x_957, w_959), Add(y_958, h_960), x_957, Add(y_958, h_960)), (true ? V.True : V.False)));
}
corner_965 = Fn((V _self982, int _argc983, V cx2_989, V cy2_990, V a0_991, V _a988, V[] _rest984) => {
MC[] _mc995 = _mc;
V k_992 = default;
V t2_993 = default;
{
k_992 = ((V)(0D));
while (true) {
if (!(LeN(k_992, 4D))) break;
t2_993 = Add(a0_991, ((V)((((System.Math.PI / 2D) * ToNum(k_992)) / 4D))));
InvokeC(p_949, "push", ref _mc995[114], Add(cx2_989, ((V)((ToNum(ax_963) * FdLibm.Cos(ToNum(t2_993)))))), Add(cy2_990, ((V)((ToNum(ay_964) * FdLibm.Sin(ToNum(t2_993)))))));
PostInc(ref k_992, 1D);
}
}
return default;
}, 3, "", false);
Call(corner_965, V.Undef, ((V)((ToNum(Add(x_957, w_959)) - ToNum(ax_963)))), Add(y_958, ay_964), ((V)(((-System.Math.PI) / 2D))));
Call(corner_965, V.Undef, ((V)((ToNum(Add(x_957, w_959)) - ToNum(ax_963)))), ((V)((ToNum(Add(y_958, h_960)) - ToNum(ay_964)))), ((V)(0D)));
Call(corner_965, V.Undef, Add(x_957, ax_963), ((V)((ToNum(Add(y_958, h_960)) - ToNum(ay_964)))), ((V)((System.Math.PI / 2D))));
Call(corner_965, V.Undef, Add(x_957, ax_963), Add(y_958, ay_964), ((V)(System.Math.PI)));
return new Tup(Lit(ref _sh[19], _ln[19], p_949, (true ? V.True : V.False)));
}
if (SEqS(tag_947, "line")) {
return new Tup(Lit(ref _sh[20], _ln[20], Arr(Call(num_948, V.Undef, ((V)("x1"))), Call(num_948, V.Undef, ((V)("y1"))), Call(num_948, V.Undef, ((V)("x2"))), Call(num_948, V.Undef, ((V)("y2")))), (false ? V.True : V.False)));
}
v_966 = InvokeC(InvokeC(InvokeC((InvokeC(el_946, "getAttribute", ref _mc979[115], ((V)("points"))) is var _t997 && Truthy(_t997) ? _t997 : ((V)(""))), "split", ref _mc979[116], NewRegExp(RX5, "[\\s,]+", "")), "filter", ref _mc979[117], GV("Boolean", ref _ic996[188])), "map", ref _mc979[118], GV("Number", ref _ic996[187]));
if (NumTruthy((ToNum(GetLen(v_966)) % 2D))) {
InvokeC(v_966, "pop", ref _mc979[119]);
}
return (GeN(GetLen(v_966), 4D) ? new Tup(Lit(ref _sh[21], _ln[21], v_966, (SEqS(tag_947, "polygon") ? V.True : V.False))) : Tup.Of(Arr()));
return default;
}, 2, "shapeSubs", false);
pathSubs_80 = Fn((V _self998, int _argc999, V d_1005, V _a1002, V _a1003, V _a1004, V[] _rest1000) => {
MC[] _mc1048 = _mc;
IC[] _ic1076 = _ic;
V tk_1006 = default;
V i_1007 = default;
V cmd_1008 = default;
V subs_1009 = default;
V cur_1010 = default;
V x_1011 = default;
V y_1012 = default;
V sx_1013 = default;
V sy_1014 = default;
V lcx_1015 = default;
V lcy_1016 = default;
V lqx_1017 = default;
V lqy_1018 = default;
V n_1019 = default;
V start_1020 = default;
V to_1021 = default;
V C_1022 = default;
V rel_1023 = default;
V ox_1024 = default;
V oy_1025 = default;
V k_1026 = default;
V c1x_1027 = default;
V c1y_1028 = default;
V c2x_1029 = default;
V c2y_1030 = default;
V ex_1031 = default;
V ey_1032 = default;
V t_1033 = default;
V u_1034 = default;
V qx_1035 = default;
V qy_1036 = default;
V qex_1037 = default;
V qey_1038 = default;
V t3_1039 = default;
V u3_1040 = default;
V rx_1041 = default;
V ry_1042 = default;
V ang_1043 = default;
V fa_1044 = default;
V fs_1045 = default;
V ax_1046 = default;
V ay_1047 = default;
tk_1006 = (InvokeC(d_1005, "match", ref _mc1048[120], NewRegExp(RX3, "[a-zA-Z]|[-+]?(?:\\d*\\.\\d+|\\d+\\.?)(?:[eE][-+]?\\d+)?", "g")) is var _t1049 && Truthy(_t1049) ? _t1049 : Arr());
i_1007 = ((V)(0D));
cmd_1008 = ((V)(""));
subs_1009 = Arr();
cur_1010 = V.Null;
x_1011 = ((V)(0D));
y_1012 = ((V)(0D));
sx_1013 = ((V)(0D));
sy_1014 = ((V)(0D));
lcx_1015 = V.Null;
lcy_1016 = ((V)(0D));
lqx_1017 = V.Null;
lqy_1018 = ((V)(0D));
n_1019 = Fn((V _self1050, int _argc1051, V _a1053, V _a1054, V _a1055, V _a1056, V[] _rest1052) => {
return ((V)(ToNum(GetIdx(tk_1006, PostInc(ref i_1007, 1D)))));
return default;
}, 0, "", false);
start_1020 = Fn((V _self1057, int _argc1058, V _a1060, V _a1061, V _a1062, V _a1063, V[] _rest1059) => {
MC[] _mc1064 = _mc;
cur_1010 = Lit(ref _sh[22], _ln[22], Arr(x_1011, y_1012), (false ? V.True : V.False));
PushC(subs_1009, ref _mc1064[121], cur_1010);
return default;
}, 0, "", false);
to_1021 = Fn((V _self1065, int _argc1066, V nx_1072, V ny_1073, V _a1070, V _a1071, V[] _rest1067) => {
MC[] _mc1075 = _mc;
IC[] _ic1074 = _ic;
if (!(Truthy(cur_1010))) {
Call(start_1020, V.Undef);
}
InvokeC(GetC(cur_1010, "p", ref _ic1074[189]), "push", ref _mc1075[122], nx_1072, ny_1073);
return default;
}, 2, "", false);
while (Lt(i_1007, GetLen(tk_1006))) {
if (Truthy(InvokeC(NewRegExp(RX4, "[a-zA-Z]", ""), "test", ref _mc1048[123], GetK(tk_1006, i_1007)))) {
cmd_1008 = GetIdx(tk_1006, PostInc(ref i_1007, 1D));
}
C_1022 = InvokeC(cmd_1008, "toUpperCase", ref _mc1048[124]);
rel_1023 = (!SEq(cmd_1008, C_1022) ? V.True : V.False);
ox_1024 = (Truthy(rel_1023) ? x_1011 : ((V)(0D)));
oy_1025 = (Truthy(rel_1023) ? y_1012 : ((V)(0D)));
if (SEqS(C_1022, "Z")) {
if (Truthy(cur_1010)) {
SetC(cur_1010, "closed", (true ? V.True : V.False), ref _ic1076[190]);
cur_1010 = V.Null;
}
x_1011 = sx_1013;
y_1012 = sy_1014;
lcx_1015 = (lqx_1017 = V.Null);
if ((Lt(i_1007, GetLen(tk_1006)) && !(Truthy(InvokeC(NewRegExp(RX4, "[a-zA-Z]", ""), "test", ref _mc1048[125], GetK(tk_1006, i_1007)))))) {
PostInc(ref i_1007, 1D);
}
continue;
}
if (Ge(i_1007, GetLen(tk_1006))) {
break;
}
if (SEqS(C_1022, "M")) {
x_1011 = Add(ox_1024, Call(n_1019, V.Undef));
y_1012 = Add(oy_1025, Call(n_1019, V.Undef));
sx_1013 = x_1011;
sy_1014 = y_1012;
Call(start_1020, V.Undef);
cmd_1008 = ((V)((Truthy(rel_1023) ? "l" : "L")));
lcx_1015 = (lqx_1017 = V.Null);
continue;
}
if (SEqS(C_1022, "L")) {
x_1011 = Add(ox_1024, Call(n_1019, V.Undef));
y_1012 = Add(oy_1025, Call(n_1019, V.Undef));
Call(to_1021, V.Undef, x_1011, y_1012);
lcx_1015 = (lqx_1017 = V.Null);
continue;
}
if (SEqS(C_1022, "H")) {
x_1011 = Add(ox_1024, Call(n_1019, V.Undef));
Call(to_1021, V.Undef, x_1011, y_1012);
lcx_1015 = (lqx_1017 = V.Null);
continue;
}
if (SEqS(C_1022, "V")) {
y_1012 = Add(oy_1025, Call(n_1019, V.Undef));
Call(to_1021, V.Undef, x_1011, y_1012);
lcx_1015 = (lqx_1017 = V.Null);
continue;
}
if ((SEqS(C_1022, "C") || SEqS(C_1022, "S"))) {

if (SEqS(C_1022, "C")) {
c1x_1027 = Add(ox_1024, Call(n_1019, V.Undef));
c1y_1028 = Add(oy_1025, Call(n_1019, V.Undef));
} else {
c1x_1027 = (!lcx_1015.IsNullish ? ((V)(((2D * ToNum(x_1011)) - ToNum(lcx_1015)))) : x_1011);
c1y_1028 = (!lcx_1015.IsNullish ? ((V)(((2D * ToNum(y_1012)) - ToNum(lcy_1016)))) : y_1012);
}
c2x_1029 = Add(ox_1024, Call(n_1019, V.Undef));
c2y_1030 = Add(oy_1025, Call(n_1019, V.Undef));
ex_1031 = Add(ox_1024, Call(n_1019, V.Undef));
ey_1032 = Add(oy_1025, Call(n_1019, V.Undef));
{
k_1026 = ((V)(1D));
while (true) {
if (!(LeN(k_1026, 8D))) break;
t_1033 = ((V)((ToNum(k_1026) / 8D)));
u_1034 = ((V)((1D - ToNum(t_1033))));
Call(to_1021, V.Undef, ((V)(((((((ToNum(u_1034) * ToNum(u_1034)) * ToNum(u_1034)) * ToNum(x_1011)) + ((((3D * ToNum(u_1034)) * ToNum(u_1034)) * ToNum(t_1033)) * ToNum(c1x_1027))) + ((((3D * ToNum(u_1034)) * ToNum(t_1033)) * ToNum(t_1033)) * ToNum(c2x_1029))) + (((ToNum(t_1033) * ToNum(t_1033)) * ToNum(t_1033)) * ToNum(ex_1031))))), ((V)(((((((ToNum(u_1034) * ToNum(u_1034)) * ToNum(u_1034)) * ToNum(y_1012)) + ((((3D * ToNum(u_1034)) * ToNum(u_1034)) * ToNum(t_1033)) * ToNum(c1y_1028))) + ((((3D * ToNum(u_1034)) * ToNum(t_1033)) * ToNum(t_1033)) * ToNum(c2y_1030))) + (((ToNum(t_1033) * ToNum(t_1033)) * ToNum(t_1033)) * ToNum(ey_1032))))));
PostInc(ref k_1026, 1D);
}
}
lcx_1015 = c2x_1029;
lcy_1016 = c2y_1030;
lqx_1017 = V.Null;
x_1011 = ex_1031;
y_1012 = ey_1032;
continue;
}
if ((SEqS(C_1022, "Q") || SEqS(C_1022, "T"))) {

if (SEqS(C_1022, "Q")) {
qx_1035 = Add(ox_1024, Call(n_1019, V.Undef));
qy_1036 = Add(oy_1025, Call(n_1019, V.Undef));
} else {
qx_1035 = (!lqx_1017.IsNullish ? ((V)(((2D * ToNum(x_1011)) - ToNum(lqx_1017)))) : x_1011);
qy_1036 = (!lqx_1017.IsNullish ? ((V)(((2D * ToNum(y_1012)) - ToNum(lqy_1018)))) : y_1012);
}
qex_1037 = Add(ox_1024, Call(n_1019, V.Undef));
qey_1038 = Add(oy_1025, Call(n_1019, V.Undef));
{
k_1026 = ((V)(1D));
while (true) {
if (!(LeN(k_1026, 6D))) break;
t3_1039 = ((V)((ToNum(k_1026) / 6D)));
u3_1040 = ((V)((1D - ToNum(t3_1039))));
Call(to_1021, V.Undef, ((V)(((((ToNum(u3_1040) * ToNum(u3_1040)) * ToNum(x_1011)) + (((2D * ToNum(u3_1040)) * ToNum(t3_1039)) * ToNum(qx_1035))) + ((ToNum(t3_1039) * ToNum(t3_1039)) * ToNum(qex_1037))))), ((V)(((((ToNum(u3_1040) * ToNum(u3_1040)) * ToNum(y_1012)) + (((2D * ToNum(u3_1040)) * ToNum(t3_1039)) * ToNum(qy_1036))) + ((ToNum(t3_1039) * ToNum(t3_1039)) * ToNum(qey_1038))))));
PostInc(ref k_1026, 1D);
}
}
lqx_1017 = qx_1035;
lqy_1018 = qy_1036;
lcx_1015 = V.Null;
x_1011 = qex_1037;
y_1012 = qey_1038;
continue;
}
if (SEqS(C_1022, "A")) {
rx_1041 = Call(n_1019, V.Undef);
ry_1042 = Call(n_1019, V.Undef);
ang_1043 = Call(n_1019, V.Undef);
fa_1044 = Call(n_1019, V.Undef);
fs_1045 = Call(n_1019, V.Undef);
ax_1046 = Add(ox_1024, Call(n_1019, V.Undef));
ay_1047 = Add(oy_1025, Call(n_1019, V.Undef));
if (!(Truthy(cur_1010))) {
Call(start_1020, V.Undef);
}
Call(arcFlat_81, V.Undef, GetC(cur_1010, "p", ref _ic1076[191]), x_1011, y_1012, rx_1041, ry_1042, ang_1043, (!(!(Truthy(fa_1044))) ? V.True : V.False), (!(!(Truthy(fs_1045))) ? V.True : V.False), ax_1046, ay_1047);
x_1011 = ax_1046;
y_1012 = ay_1047;
lcx_1015 = (lqx_1017 = V.Null);
continue;
}
PostInc(ref i_1007, 1D);
}
return subs_1009;
return default;
}, 1, "pathSubs", false);
arcFlat_81 = Fn((V _self1079, int _argc1080, V @out_1086, V x1_1087, V y1_1088, V rx_1089, V[] _rest1081) => {
MC[] _mc1120 = _mc;
V r_1096 = default;
V cs_1097 = default;
V sn_1098 = default;
V dx_1099 = default;
V dy_1100 = default;
V xp_1101 = default;
V yp_1102 = default;
V lam_1103 = default;
V s_1104 = default;
V num_1105 = default;
V den_1106 = default;
V co_1107 = default;
V cxp_1108 = default;
V cyp_1109 = default;
V cx_1110 = default;
V cy_1111 = default;
V ang_1112 = default;
V t1_1113 = default;
V dt_1114 = default;
V steps_1115 = default;
V i_1116 = default;
V t_1117 = default;
V ex_1118 = default;
V ey_1119 = default;
V ry_1090 = default;
V phi_1091 = default;
V fa_1092 = default;
V fs_1093 = default;
V x2_1094 = default;
V y2_1095 = default;
ry_1090 = (_argc1080 > 4 ? _rest1081[0] : V.Undef);
phi_1091 = (_argc1080 > 5 ? _rest1081[1] : V.Undef);
fa_1092 = (_argc1080 > 6 ? _rest1081[2] : V.Undef);
fs_1093 = (_argc1080 > 7 ? _rest1081[3] : V.Undef);
x2_1094 = (_argc1080 > 8 ? _rest1081[4] : V.Undef);
y2_1095 = (_argc1080 > 9 ? _rest1081[5] : V.Undef);
if ((SEq(x1_1087, x2_1094) && SEq(y1_1088, y2_1095))) {
return default;
}
rx_1089 = ((V)(System.Math.Abs(ToNum(rx_1089))));
ry_1090 = ((V)(System.Math.Abs(ToNum(ry_1090))));
if ((!(Truthy(rx_1089)) || !(Truthy(ry_1090)))) {
InvokeC(@out_1086, "push", ref _mc1120[126], x2_1094, y2_1095);
return default;
}
r_1096 = ((V)(((ToNum(phi_1091) * System.Math.PI) / 180D)));
cs_1097 = ((V)(FdLibm.Cos(ToNum(r_1096))));
sn_1098 = ((V)(FdLibm.Sin(ToNum(r_1096))));
dx_1099 = ((V)(((ToNum(x1_1087) - ToNum(x2_1094)) / 2D)));
dy_1100 = ((V)(((ToNum(y1_1088) - ToNum(y2_1095)) / 2D)));
xp_1101 = ((V)(((ToNum(cs_1097) * ToNum(dx_1099)) + (ToNum(sn_1098) * ToNum(dy_1100)))));
yp_1102 = ((V)((((-ToNum(sn_1098)) * ToNum(dx_1099)) + (ToNum(cs_1097) * ToNum(dy_1100)))));
lam_1103 = ((V)((((ToNum(xp_1101) * ToNum(xp_1101)) / (ToNum(rx_1089) * ToNum(rx_1089))) + ((ToNum(yp_1102) * ToNum(yp_1102)) / (ToNum(ry_1090) * ToNum(ry_1090))))));
if (GtN(lam_1103, 1D)) {
s_1104 = ((V)(System.Math.Sqrt(ToNum(lam_1103))));
rx_1089 = ((V)((ToNum(rx_1089) * ToNum(s_1104))));
ry_1090 = ((V)((ToNum(ry_1090) * ToNum(s_1104))));
}
num_1105 = ((V)((((((ToNum(rx_1089) * ToNum(rx_1089)) * ToNum(ry_1090)) * ToNum(ry_1090)) - (((ToNum(rx_1089) * ToNum(rx_1089)) * ToNum(yp_1102)) * ToNum(yp_1102))) - (((ToNum(ry_1090) * ToNum(ry_1090)) * ToNum(xp_1101)) * ToNum(xp_1101)))));
den_1106 = ((V)(((((ToNum(rx_1089) * ToNum(rx_1089)) * ToNum(yp_1102)) * ToNum(yp_1102)) + (((ToNum(ry_1090) * ToNum(ry_1090)) * ToNum(xp_1101)) * ToNum(xp_1101)))));
co_1107 = ((V)(((Truthy(den_1106) ? System.Math.Sqrt(Max(0D, (ToNum(num_1105) / ToNum(den_1106)))) : 0D) * (SEq(fa_1092, fs_1093) ? (-1D) : 1D))));
cxp_1108 = ((V)((((ToNum(co_1107) * ToNum(rx_1089)) * ToNum(yp_1102)) / ToNum(ry_1090))));
cyp_1109 = ((V)(((((-ToNum(co_1107)) * ToNum(ry_1090)) * ToNum(xp_1101)) / ToNum(rx_1089))));
cx_1110 = ((V)((((ToNum(cs_1097) * ToNum(cxp_1108)) - (ToNum(sn_1098) * ToNum(cyp_1109))) + (ToNum(Add(x1_1087, x2_1094)) / 2D))));
cy_1111 = ((V)((((ToNum(sn_1098) * ToNum(cxp_1108)) + (ToNum(cs_1097) * ToNum(cyp_1109))) + (ToNum(Add(y1_1088, y2_1095)) / 2D))));
ang_1112 = Fn((V _self1121, int _argc1122, V ux_1128, V uy_1129, V vx_1130, V vy_1131, V[] _rest1123) => {
return ((V)(FdLibm.Atan2(((ToNum(ux_1128) * ToNum(vy_1131)) - (ToNum(uy_1129) * ToNum(vx_1130))), ((ToNum(ux_1128) * ToNum(vx_1130)) + (ToNum(uy_1129) * ToNum(vy_1131))))));
return default;
}, 4, "", false);
t1_1113 = Call(ang_1112, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(((ToNum(xp_1101) - ToNum(cxp_1108)) / ToNum(rx_1089)))), ((V)(((ToNum(yp_1102) - ToNum(cyp_1109)) / ToNum(ry_1090)))));
dt_1114 = Call(ang_1112, V.Undef, ((V)(((ToNum(xp_1101) - ToNum(cxp_1108)) / ToNum(rx_1089)))), ((V)(((ToNum(yp_1102) - ToNum(cyp_1109)) / ToNum(ry_1090)))), ((V)((((-ToNum(xp_1101)) - ToNum(cxp_1108)) / ToNum(rx_1089)))), ((V)((((-ToNum(yp_1102)) - ToNum(cyp_1109)) / ToNum(ry_1090)))));
if ((!(Truthy(fs_1093)) && GtN(dt_1114, 0D))) {
dt_1114 = ((V)((ToNum(dt_1114) - (2D * System.Math.PI))));
} else {
if (Truthy((fs_1093 is var _t1132 && !Truthy(_t1132) ? _t1132 : (LtN(dt_1114, 0D) ? V.True : V.False)))) {
dt_1114 = Add(dt_1114, ((V)((2D * System.Math.PI))));
}
}
steps_1115 = ((V)(Max(2D, System.Math.Ceiling((System.Math.Abs(ToNum(dt_1114)) / (System.Math.PI / 8D))))));
{
i_1116 = ((V)(1D));
while (true) {
if (!(Lt(i_1116, steps_1115))) break;
t_1117 = Add(t1_1113, ((V)(((ToNum(dt_1114) * ToNum(i_1116)) / ToNum(steps_1115)))));
ex_1118 = ((V)((ToNum(rx_1089) * FdLibm.Cos(ToNum(t_1117)))));
ey_1119 = ((V)((ToNum(ry_1090) * FdLibm.Sin(ToNum(t_1117)))));
InvokeC(@out_1086, "push", ref _mc1120[127], Add(((V)(((ToNum(cs_1097) * ToNum(ex_1118)) - (ToNum(sn_1098) * ToNum(ey_1119))))), cx_1110), Add(((V)(((ToNum(sn_1098) * ToNum(ex_1118)) + (ToNum(cs_1097) * ToNum(ey_1119))))), cy_1111));
PostInc(ref i_1116, 1D);
}
}
InvokeC(@out_1086, "push", ref _mc1120[128], x2_1094, y2_1095);
return default;
}, 10, "arcFlat", false);
Ctx2D_83 = Fn((V _self1134, int _argc1135, V cv_1141, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
IC[] _ic1142 = _ic;
SetC(_self1134, "canvas", cv_1141, ref _ic1142[192]);
SetC(_self1134, "fillStyle", ((V)("#000")), ref _ic1142[193]);
SetC(_self1134, "globalAlpha", ((V)(1D)), ref _ic1142[194]);
return default;
}, 1, "Ctx2D", false);
install_84 = Fn((V _self1143, int _argc1144, V G_1150, V opts_1151, V _a1148, V _a1149, V[] _rest1145) => {
MC[] _mc1161 = _mc;
IC[] _ic1160 = _ic;
V html_1152 = default;
V head_1153 = default;
V body_1154 = default;
V docListeners_1155 = default;
V document_1156 = default;
V store_1157 = default;
V winListeners_1158 = default;
opts_1151 = (opts_1151 is var _t1159 && Truthy(_t1159) ? _t1159 : NewObj(0).V);
html_1152 = New(Element_23, ((V)("html")), ((V)("http://www.w3.org/1999/xhtml")));
head_1153 = New(Element_23, ((V)("head")), GetC(html_1152, "namespaceURI", ref _ic1160[195]));
body_1154 = New(Element_23, ((V)("body")), GetC(html_1152, "namespaceURI", ref _ic1160[196]));
SetC(html_1152, "__isRoot", (true ? V.True : V.False), ref _ic1160[197]);
InvokeC(html_1152, "appendChild", ref _mc1161[129], head_1153);
InvokeC(html_1152, "appendChild", ref _mc1161[130], body_1154);
docListeners_1155 = NewObj(0).V;
document_1156 = Lit(ref _sh[24], _ln[24], ((V)(9D)), ((V)("complete")), html_1152, head_1153, body_1154, (false ? V.True : V.False), ((V)("visible")), Lit(ref _sh[23], _ln[23], InvokeC(GV("Promise", ref _ic1160[198]), "resolve", ref _mc1161[131])), Fn((V _self1162, int _argc1163, V ns_1169, V tag_1170, V _a1167, V _a1168, V[] _rest1164) => {
return New(Element_23, tag_1170, ns_1169);
return default;
}, 2, "createElementNS", false), Fn((V _self1171, int _argc1172, V tag_1178, V _a1175, V _a1176, V _a1177, V[] _rest1173) => {
MC[] _mc1179 = _mc;
return New(Element_23, InvokeC(((V)(ToStrS(tag_1178))), "toLowerCase", ref _mc1179[132]), ((V)("http://www.w3.org/1999/xhtml")));
return default;
}, 1, "createElement", false), Fn((V _self1180, int _argc1181, V t_1187, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
return New(Text_11, t_1187);
return default;
}, 1, "createTextNode", false), Fn((V _self1188, int _argc1189, V _a1191, V _a1192, V _a1193, V _a1194, V[] _rest1190) => {
return New(Fragment_12);
return default;
}, 0, "createDocumentFragment", false), Fn((V _self1195, int _argc1196, V id_1202, V _a1199, V _a1200, V _a1201, V[] _rest1197) => {
MC[] _mc1203 = _mc;
return InvokeC(html_1152, "querySelector", ref _mc1203[133], ((V)(JsStrBuf.Begin().S("#").V(id_1202).End())));
return default;
}, 1, "getElementById", false), Fn((V _self1204, int _argc1205, V s_1211, V _a1208, V _a1209, V _a1210, V[] _rest1206) => {
MC[] _mc1212 = _mc;
return InvokeC(html_1152, "querySelector", ref _mc1212[134], s_1211);
return default;
}, 1, "querySelector", false), Fn((V _self1213, int _argc1214, V s_1220, V _a1217, V _a1218, V _a1219, V[] _rest1215) => {
MC[] _mc1221 = _mc;
return InvokeC(html_1152, "querySelectorAll", ref _mc1221[135], s_1220);
return default;
}, 1, "querySelectorAll", false), Fn((V _self1222, int _argc1223, V t_1229, V fn_1230, V _a1227, V _a1228, V[] _rest1224) => {
MC[] _mc1232 = _mc;
PushC(SetK(docListeners_1155, t_1229, (GetK(docListeners_1155, t_1229) is var _t1231 && Truthy(_t1231) ? _t1231 : Arr())), ref _mc1232[136], fn_1230);
return default;
}, 2, "addEventListener", false), Fn((V _self1233, int _argc1234, V _a1236, V _a1237, V _a1238, V _a1239, V[] _rest1235) => {

return default;
}, 0, "removeEventListener", false));
SetC(G_1150, "window", G_1150, ref _ic1160[199]);
SetC(G_1150, "self", G_1150, ref _ic1160[200]);
SetC(G_1150, "globalThis", G_1150, ref _ic1160[201]);
SetC(G_1150, "Node", Node_10, ref _ic1160[202]);
SetC(G_1150, "Element", SetC(G_1150, "SVGElement", SetC(G_1150, "HTMLElement", Element_23, ref _ic1160[203]), ref _ic1160[204]), ref _ic1160[205]);
SetC(G_1150, "Text", Text_11, ref _ic1160[206]);
SetC(G_1150, "DocumentFragment", Fragment_12, ref _ic1160[207]);
SetC(G_1150, "document", document_1156, ref _ic1160[208]);
SetC(G_1150, "navigator", (GetC(G_1150, "navigator", ref _ic1160[209]) is var _t1247 && Truthy(_t1247) ? _t1247 : Lit(ref _sh[25], _ln[25], ((V)("SquishRigHost")), ((V)(8D)), ((V)(4D)), ((V)(5D)), Fn((V _self1240, int _argc1241, V _a1243, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
return (false ? V.True : V.False);
return default;
}, 0, "vibrate", false))), ref _ic1160[210]);
SetC(G_1150, "location", (GetC(G_1150, "location", ref _ic1160[211]) is var _t1248 && Truthy(_t1248) ? _t1248 : Lit(ref _sh[26], _ln[26], ((V)("app:")), ((V)("app://rig/")), ((V)("")), ((V)("")), ((V)("/")))), ref _ic1160[212]);
store_1157 = NewObj(0).V;
SetC(G_1150, "localStorage", (GetC(G_1150, "localStorage", ref _ic1160[213]) is var _t1283 && Truthy(_t1283) ? _t1283 : Lit(ref _sh[27], _ln[27], Fn((V _self1249, int _argc1250, V k_1256, V _a1253, V _a1254, V _a1255, V[] _rest1251) => {
MC[] _mc1258 = _mc;
IC[] _ic1257 = _ic;
return (Truthy(InvokeC(GetC(GetC(GV("Object", ref _ic1257[214]), "prototype", ref _ic1257[215]), "hasOwnProperty", ref _ic1257[216]), "call", ref _mc1258[137], store_1157, k_1256)) ? GetK(store_1157, k_1256) : V.Null);
return default;
}, 1, "getItem", false), Fn((V _self1259, int _argc1260, V k_1266, V v_1267, V _a1264, V _a1265, V[] _rest1261) => {
SetK(store_1157, k_1266, ((V)(ToStrS(v_1267))));
return default;
}, 2, "setItem", false), Fn((V _self1268, int _argc1269, V k_1275, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
DeleteK(store_1157, k_1275);
return default;
}, 1, "removeItem", false), Fn((V _self1276, int _argc1277, V _a1279, V _a1280, V _a1281, V _a1282, V[] _rest1278) => {
store_1157 = NewObj(0).V;
return default;
}, 0, "clear", false))), ref _ic1160[217]);
SetC(G_1150, "sessionStorage", (GetC(G_1150, "sessionStorage", ref _ic1160[218]) is var _t1284 && Truthy(_t1284) ? _t1284 : GetC(G_1150, "localStorage", ref _ic1160[219])), ref _ic1160[220]);
winListeners_1158 = NewObj(0).V;
SetC(G_1150, "addEventListener", Fn((V _self1285, int _argc1286, V t_1292, V fn_1293, V _a1290, V _a1291, V[] _rest1287) => {
MC[] _mc1295 = _mc;
PushC(SetK(winListeners_1158, t_1292, (GetK(winListeners_1158, t_1292) is var _t1294 && Truthy(_t1294) ? _t1294 : Arr())), ref _mc1295[138], fn_1293);
return default;
}, 2, "", false), ref _ic1160[221]);
SetC(G_1150, "removeEventListener", Fn((V _self1296, int _argc1297, V _a1299, V _a1300, V _a1301, V _a1302, V[] _rest1298) => {

return default;
}, 0, "", false), ref _ic1160[222]);
SetC(G_1150, "dispatchEvent", Fn((V _self1303, int _argc1304, V ev_1310, V _a1307, V _a1308, V _a1309, V[] _rest1305) => {
MC[] _mc1321 = _mc;
IC[] _ic1319 = _ic;
InvokeC(InvokeC((GetK(winListeners_1158, GetC(ev_1310, "type", ref _ic1319[223])) is var _t1320 && Truthy(_t1320) ? _t1320 : Arr()), "slice", ref _mc1321[139]), "forEach", ref _mc1321[140], Fn((V _self1311, int _argc1312, V f_1318, V _a1315, V _a1316, V _a1317, V[] _rest1313) => {
Call(f_1318, V.Undef, ev_1310);
return default;
}, 1, "", false));
return (true ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1160[224]);
SetC(G_1150, "getComputedStyle", Fn((V _self1322, int _argc1323, V el_1329, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
return New(CStyle_73, el_1329);
return default;
}, 1, "", false), ref _ic1160[225]);
SetC(G_1150, "DOMPoint", SetC(G_1150, "DOMPointReadOnly", Pt_75, ref _ic1160[226]), ref _ic1160[227]);
SetC(G_1150, "matchMedia", Fn((V _self1330, int _argc1331, V _a1333, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
return Lit(ref _sh[28], _ln[28], (false ? V.True : V.False), Fn((V _self1337, int _argc1338, V _a1340, V _a1341, V _a1342, V _a1343, V[] _rest1339) => {

return default;
}, 0, "addListener", false), Fn((V _self1344, int _argc1345, V _a1347, V _a1348, V _a1349, V _a1350, V[] _rest1346) => {

return default;
}, 0, "removeListener", false), Fn((V _self1351, int _argc1352, V _a1354, V _a1355, V _a1356, V _a1357, V[] _rest1353) => {

return default;
}, 0, "addEventListener", false));
return default;
}, 0, "", false), ref _ic1160[228]);
SetC(G_1150, "innerWidth", ((V)(832D)), ref _ic1160[229]);
SetC(G_1150, "innerHeight", ((V)(384D)), ref _ic1160[230]);
SetC(G_1150, "devicePixelRatio", ((V)(2.8125)), ref _ic1160[231]);
SetC(G_1150, "Image", Fn((V _self1358, int _argc1359, V _a1361, V _a1362, V _a1363, V _a1364, V[] _rest1360) => {
V e_1365 = default;
e_1365 = New(Element_23, ((V)("img")), ((V)("http://www.w3.org/1999/xhtml")));
return e_1365;
return default;
}, 0, "", false), ref _ic1160[232]);
SetC(G_1150, "console", (GetC(G_1150, "console", ref _ic1160[233]) is var _t1387 && Truthy(_t1387) ? _t1387 : Lit(ref _sh[29], _ln[29], Fn((V _self1366, int _argc1367, V _a1369, V _a1370, V _a1371, V _a1372, V[] _rest1368) => {

return default;
}, 0, "log", false), Fn((V _self1373, int _argc1374, V _a1376, V _a1377, V _a1378, V _a1379, V[] _rest1375) => {

return default;
}, 0, "warn", false), Fn((V _self1380, int _argc1381, V _a1383, V _a1384, V _a1385, V _a1386, V[] _rest1382) => {

return default;
}, 0, "error", false))), ref _ic1160[234]);
if (Truthy(GetC(opts_1151, "readFile", ref _ic1160[235]))) {
SetC(G_1150, "fetch", Fn((V _self1388, int _argc1389, V url_1395, V _a1392, V _a1393, V _a1394, V[] _rest1390) => {
MC[] _mc1397 = _mc;
IC[] _ic1430 = _ic;
V path_1396 = default;
path_1396 = InvokeC(GetI(InvokeC(GetI(InvokeC(((V)(ToStrS(url_1395))), "split", ref _mc1397[141], ((V)("?"))), 0), "split", ref _mc1397[142], ((V)("#"))), 0), "replace", ref _mc1397[143], NewRegExp(RX14, "^\\.\\/", ""), ((V)("")));
return New(GV("Promise", ref _ic1430[239]), Fn((V _self1398, int _argc1399, V res_1405, V _a1402, V _a1403, V _a1404, V[] _rest1400) => {
MC[] _mc1407 = _mc;
V text_1406 = default;
text_1406 = V.Null;
try {
text_1406 = InvokeC(opts_1151, "readFile", ref _mc1407[144], path_1396);
} catch (System.Exception _ex1408) {
V e_1409 = default;
e_1409 = Caught(_ex1408);
text_1406 = V.Null;
}
Call(res_1405, V.Undef, Lit(ref _sh[30], _ln[30], (!text_1406.IsNullish ? V.True : V.False), ((V)((!text_1406.IsNullish ? 200D : 404D))), Fn((V _self1410, int _argc1411, V _a1413, V _a1414, V _a1415, V _a1416, V[] _rest1412) => {
MC[] _mc1419 = _mc;
IC[] _ic1418 = _ic;
return InvokeC(GV("Promise", ref _ic1418[236]), "resolve", ref _mc1419[145], (text_1406 is var _t1417 && Truthy(_t1417) ? _t1417 : ((V)(""))));
return default;
}, 0, "text", false), Fn((V _self1420, int _argc1421, V _a1423, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
MC[] _mc1429 = _mc;
IC[] _ic1428 = _ic;
return InvokeC(GV("Promise", ref _ic1428[238]), "resolve", ref _mc1429[147], InvokeC(GV("JSON", ref _ic1428[237]), "parse", ref _mc1429[146], (text_1406 is var _t1427 && Truthy(_t1427) ? _t1427 : ((V)("null")))));
return default;
}, 0, "json", false)));
return default;
}, 1, "", false));
return default;
}, 1, "", false), ref _ic1160[240]);
}
SetC(G_1150, "__rigShim", Lit(ref _sh[31], _ln[31], Element_23, serialize_38, CANVASES_82, parseTransform_64), ref _ic1160[241]);
return G_1150;
return default;
}, 2, "install", false);
SVG_NS_9 = ((V)("http://www.w3.org/2000/svg"));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1431[242]), ((V)("firstChild")), Lit(ref _sh[32], _ln[32], Fn((V _self1432, int _argc1433, V _a1435, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
IC[] _ic1439 = _ic;
return (GetI(GetC(_self1432, "childNodes", ref _ic1439[243]), 0) is var _t1440 && Truthy(_t1440) ? _t1440 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1431[244]), ((V)("lastChild")), Lit(ref _sh[33], _ln[33], Fn((V _self1441, int _argc1442, V _a1444, V _a1445, V _a1446, V _a1447, V[] _rest1443) => {
IC[] _ic1448 = _ic;
return (GetIdx(GetC(_self1441, "childNodes", ref _ic1448[245]), (ToNum(GetLen(GetC(_self1441, "childNodes", ref _ic1448[246]))) - 1D)) is var _t1449 && Truthy(_t1449) ? _t1449 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1431[247]), ((V)("nextSibling")), Lit(ref _sh[34], _ln[34], Fn((V _self1450, int _argc1451, V _a1453, V _a1454, V _a1455, V _a1456, V[] _rest1452) => {
MC[] _mc1460 = _mc;
IC[] _ic1459 = _ic;
V p_1457 = default;
V i_1458 = default;
p_1457 = GetC(_self1450, "parentNode", ref _ic1459[248]);
if (!(Truthy(p_1457))) {
return V.Null;
}
i_1458 = InvokeC(GetC(p_1457, "childNodes", ref _ic1459[249]), "indexOf", ref _mc1460[148], _self1450);
return (GetK(GetC(p_1457, "childNodes", ref _ic1459[250]), Add(i_1458, ((V)(1D)))) is var _t1461 && Truthy(_t1461) ? _t1461 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1431[251]), ((V)("previousSibling")), Lit(ref _sh[35], _ln[35], Fn((V _self1462, int _argc1463, V _a1465, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
MC[] _mc1472 = _mc;
IC[] _ic1471 = _ic;
V p_1469 = default;
V i_1470 = default;
p_1469 = GetC(_self1462, "parentNode", ref _ic1471[252]);
if (!(Truthy(p_1469))) {
return V.Null;
}
i_1470 = InvokeC(GetC(p_1469, "childNodes", ref _ic1471[253]), "indexOf", ref _mc1472[149], _self1462);
return (GtN(i_1470, 0D) ? GetIdx(GetC(p_1469, "childNodes", ref _ic1471[254]), (ToNum(i_1470) - 1D)) : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1431[255]), ((V)("parentElement")), Lit(ref _sh[36], _ln[36], Fn((V _self1473, int _argc1474, V _a1476, V _a1477, V _a1478, V _a1479, V[] _rest1475) => {
IC[] _ic1480 = _ic;
return (Truthy((GetC(_self1473, "parentNode", ref _ic1480[257]) is var _t1481 && !Truthy(_t1481) ? _t1481 : (SEqN(GetC(GetC(_self1473, "parentNode", ref _ic1480[258]), "nodeType", ref _ic1480[259]), 1D) ? V.True : V.False))) ? GetC(_self1473, "parentNode", ref _ic1480[256]) : V.Null);
return default;
}, 0, "get", false)));
SetC(GetC(Node_10, "prototype", ref _ic1431[260]), "appendChild", Fn((V _self1482, int _argc1483, V n_1489, V _a1486, V _a1487, V _a1488, V[] _rest1484) => {
MC[] _mc1490 = _mc;
return InvokeC(_self1482, "insertBefore", ref _mc1490[150], n_1489, V.Null);
return default;
}, 1, "", false), ref _ic1431[261]);
SetC(GetC(Node_10, "prototype", ref _ic1431[270]), "insertBefore", Fn((V _self1491, int _argc1492, V n_1498, V @ref_1499, V _a1496, V _a1497, V[] _rest1493) => {
MC[] _mc1504 = _mc;
IC[] _ic1503 = _ic;
V kids_1500 = default;
V k_1501 = default;
V i_1502 = default;
if (SEqN(GetC(n_1498, "nodeType", ref _ic1503[262]), 11D)) {
kids_1500 = InvokeC(GetC(n_1498, "childNodes", ref _ic1503[263]), "slice", ref _mc1504[151]);
{
k_1501 = ((V)(0D));
while (true) {
if (!(Lt(k_1501, GetLen(kids_1500)))) break;
InvokeC(_self1491, "insertBefore", ref _mc1504[152], GetK(kids_1500, k_1501), @ref_1499);
PostInc(ref k_1501, 1D);
}
}
return n_1498;
}
if (Truthy(GetC(n_1498, "parentNode", ref _ic1503[264]))) {
InvokeC(GetC(n_1498, "parentNode", ref _ic1503[265]), "removeChild", ref _mc1504[153], n_1498);
}
i_1502 = (Truthy(@ref_1499) ? InvokeC(GetC(_self1491, "childNodes", ref _ic1503[266]), "indexOf", ref _mc1504[154], @ref_1499) : ((V)((-1D))));
if (LtN(i_1502, 0D)) {
PushC(GetC(_self1491, "childNodes", ref _ic1503[267]), ref _mc1504[155], n_1498);
} else {
InvokeC(GetC(_self1491, "childNodes", ref _ic1503[268]), "splice", ref _mc1504[156], i_1502, ((V)(0D)), n_1498);
}
SetC(n_1498, "parentNode", _self1491, ref _ic1503[269]);
return n_1498;
return default;
}, 2, "", false), ref _ic1431[271]);
SetC(GetC(Node_10, "prototype", ref _ic1431[275]), "removeChild", Fn((V _self1506, int _argc1507, V n_1513, V _a1510, V _a1511, V _a1512, V[] _rest1508) => {
MC[] _mc1516 = _mc;
IC[] _ic1515 = _ic;
V i_1514 = default;
i_1514 = InvokeC(GetC(_self1506, "childNodes", ref _ic1515[272]), "indexOf", ref _mc1516[157], n_1513);
if (GeN(i_1514, 0D)) {
InvokeC(GetC(_self1506, "childNodes", ref _ic1515[273]), "splice", ref _mc1516[158], i_1514, ((V)(1D)));
SetC(n_1513, "parentNode", V.Null, ref _ic1515[274]);
}
return n_1513;
return default;
}, 1, "", false), ref _ic1431[276]);
SetC(GetC(Node_10, "prototype", ref _ic1431[277]), "replaceChild", Fn((V _self1517, int _argc1518, V n_1524, V old_1525, V _a1522, V _a1523, V[] _rest1519) => {
MC[] _mc1526 = _mc;
InvokeC(_self1517, "insertBefore", ref _mc1526[159], n_1524, old_1525);
return InvokeC(_self1517, "removeChild", ref _mc1526[160], old_1525);
return default;
}, 2, "", false), ref _ic1431[278]);
SetC(GetC(Node_10, "prototype", ref _ic1431[281]), "after", Fn((V _self1527, int _argc1528, V _a1530, V _a1531, V _a1532, V _a1533, V[] _rest1529) => {
MC[] _mc1541 = _mc;
IC[] _ic1539 = _ic;
V p_1535 = default;
V @ref_1536 = default;
V i_1537 = default;
V n_1538 = default;
V _arguments1534 = Arguments(_argc1528, _a1530, _a1531, _a1532, _a1533, _rest1529);
p_1535 = GetC(_self1527, "parentNode", ref _ic1539[279]);
if (!(Truthy(p_1535))) {
return default;
}
@ref_1536 = GetC(_self1527, "nextSibling", ref _ic1539[280]);
{
i_1537 = ((V)(0D));
while (true) {
if (!(Lt(i_1537, GetLen(_arguments1534)))) break;
n_1538 = GetK(_arguments1534, i_1537);
if (string.Equals(Typeof(n_1538), "string")) {
n_1538 = New(Text_11, n_1538);
}
InvokeC(p_1535, "insertBefore", ref _mc1541[161], n_1538, @ref_1536);
PostInc(ref i_1537, 1D);
}
}
return default;
}, 0, "", false), ref _ic1431[282]);
SetC(GetC(Node_10, "prototype", ref _ic1431[284]), "before", Fn((V _self1542, int _argc1543, V _a1545, V _a1546, V _a1547, V _a1548, V[] _rest1544) => {
MC[] _mc1555 = _mc;
IC[] _ic1553 = _ic;
V p_1550 = default;
V i_1551 = default;
V n_1552 = default;
V _arguments1549 = Arguments(_argc1543, _a1545, _a1546, _a1547, _a1548, _rest1544);
p_1550 = GetC(_self1542, "parentNode", ref _ic1553[283]);
if (!(Truthy(p_1550))) {
return default;
}
{
i_1551 = ((V)(0D));
while (true) {
if (!(Lt(i_1551, GetLen(_arguments1549)))) break;
n_1552 = GetK(_arguments1549, i_1551);
if (string.Equals(Typeof(n_1552), "string")) {
n_1552 = New(Text_11, n_1552);
}
InvokeC(p_1550, "insertBefore", ref _mc1555[162], n_1552, _self1542);
PostInc(ref i_1551, 1D);
}
}
return default;
}, 0, "", false), ref _ic1431[285]);
SetC(GetC(Node_10, "prototype", ref _ic1431[288]), "remove", Fn((V _self1556, int _argc1557, V _a1559, V _a1560, V _a1561, V _a1562, V[] _rest1558) => {
MC[] _mc1564 = _mc;
IC[] _ic1563 = _ic;
if (Truthy(GetC(_self1556, "parentNode", ref _ic1563[286]))) {
InvokeC(GetC(_self1556, "parentNode", ref _ic1563[287]), "removeChild", ref _mc1564[163], _self1556);
}
return default;
}, 0, "", false), ref _ic1431[289]);
SetC(GetC(Node_10, "prototype", ref _ic1431[294]), "compareDocumentPosition", Fn((V _self1565, int _argc1566, V other_1572, V _a1569, V _a1570, V _a1571, V[] _rest1567) => {
MC[] _mc1578 = _mc;
IC[] _ic1579 = _ic;
V a_1573 = default;
V b_1574 = default;
V n_1575 = default;
V i_1576 = default;
V p_1577 = default;
if (SEq(other_1572, _self1565)) {
return ((V)(0D));
}
a_1573 = Arr();
b_1574 = Arr();
n_1575 = _self1565;
while (Truthy(n_1575)) {
InvokeC(a_1573, "unshift", ref _mc1578[164], n_1575);
n_1575 = GetC(n_1575, "parentNode", ref _ic1579[290]);
}
n_1575 = other_1572;
while (Truthy(n_1575)) {
InvokeC(b_1574, "unshift", ref _mc1578[165], n_1575);
n_1575 = GetC(n_1575, "parentNode", ref _ic1579[291]);
}
if (!SEq(GetI(a_1573, 0), GetI(b_1574, 0))) {
return ((V)(((double)(ToInt32(1D) | ToInt32(32D)))));
}
i_1576 = ((V)(0D));
while (((Lt(i_1576, GetLen(a_1573)) && Lt(i_1576, GetLen(b_1574))) && SEq(GetK(a_1573, i_1576), GetK(b_1574, i_1576)))) {
PostInc(ref i_1576, 1D);
}
if (SEq(i_1576, GetLen(a_1573))) {
return ((V)(((double)(ToInt32(16D) | ToInt32(4D)))));
}
if (SEq(i_1576, GetLen(b_1574))) {
return ((V)(((double)(ToInt32(8D) | ToInt32(2D)))));
}
p_1577 = GetIdx(a_1573, (ToNum(i_1576) - 1D));
return ((V)((Gt(InvokeC(GetC(p_1577, "childNodes", ref _ic1579[292]), "indexOf", ref _mc1578[166], GetK(b_1574, i_1576)), InvokeC(GetC(p_1577, "childNodes", ref _ic1579[293]), "indexOf", ref _mc1578[167], GetK(a_1573, i_1576))) ? 4D : 2D)));
return default;
}, 1, "", false), ref _ic1431[295]);
SetC(GetC(Node_10, "prototype", ref _ic1431[297]), "contains", Fn((V _self1580, int _argc1581, V n_1587, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
IC[] _ic1588 = _ic;
while (Truthy(n_1587)) {
if (SEq(n_1587, _self1580)) {
return (true ? V.True : V.False);
}
n_1587 = GetC(n_1587, "parentNode", ref _ic1588[296]);
}
return (false ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1431[298]);
SetC(GetC(Node_10, "prototype", ref _ic1431[300]), "hasChildNodes", Fn((V _self1589, int _argc1590, V _a1592, V _a1593, V _a1594, V _a1595, V[] _rest1591) => {
IC[] _ic1596 = _ic;
return (GtN(GetLen(GetC(_self1589, "childNodes", ref _ic1596[299])), 0D) ? V.True : V.False);
return default;
}, 0, "", false), ref _ic1431[301]);
SetC(Text_11, "prototype", Object_create(GetC(Node_10, "prototype", ref _ic1431[302])), ref _ic1431[303]);
Object_defineProperty(GetC(Text_11, "prototype", ref _ic1431[304]), ((V)("textContent")), Lit(ref _sh[37], _ln[37], Fn((V _self1597, int _argc1598, V _a1600, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
IC[] _ic1604 = _ic;
return GetC(_self1597, "data", ref _ic1604[305]);
return default;
}, 0, "get", false), Fn((V _self1605, int _argc1606, V v_1612, V _a1609, V _a1610, V _a1611, V[] _rest1607) => {
IC[] _ic1613 = _ic;
SetC(_self1605, "data", ((V)(ToStrS(v_1612))), ref _ic1613[306]);
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Text_11, "prototype", ref _ic1431[307]), ((V)("nodeValue")), Lit(ref _sh[38], _ln[38], Fn((V _self1614, int _argc1615, V _a1617, V _a1618, V _a1619, V _a1620, V[] _rest1616) => {
IC[] _ic1621 = _ic;
return GetC(_self1614, "data", ref _ic1621[308]);
return default;
}, 0, "get", false), Fn((V _self1622, int _argc1623, V v_1629, V _a1626, V _a1627, V _a1628, V[] _rest1624) => {
IC[] _ic1630 = _ic;
SetC(_self1622, "data", ((V)(ToStrS(v_1629))), ref _ic1630[309]);
return default;
}, 1, "set", false)));
SetC(GetC(Text_11, "prototype", ref _ic1431[311]), "cloneNode", Fn((V _self1631, int _argc1632, V _a1634, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
IC[] _ic1638 = _ic;
return New(Text_11, GetC(_self1631, "data", ref _ic1638[310]));
return default;
}, 0, "", false), ref _ic1431[312]);
SetC(Fragment_12, "prototype", Object_create(GetC(Node_10, "prototype", ref _ic1431[313])), ref _ic1431[314]);
camel_13 = Fn((V _self1639, int _argc1640, V s_1646, V _a1643, V _a1644, V _a1645, V[] _rest1641) => {
MC[] _mc1657 = _mc;
return InvokeC(InvokeC(InvokeC(s_1646, "trim", ref _mc1657[169]), "replace", ref _mc1657[170], NewRegExp(RX16, "^-webkit-", ""), ((V)("webkit-"))), "replace", ref _mc1657[171], NewRegExp(RX15, "-([a-z])", "g"), Fn((V _self1647, int _argc1648, V m_1654, V c_1655, V _a1652, V _a1653, V[] _rest1649) => {
MC[] _mc1656 = _mc;
return InvokeC(c_1655, "toUpperCase", ref _mc1656[168]);
return default;
}, 2, "", false));
return default;
}, 1, "", false);
KEB_14 = NewObj(0).V;
HOP_15 = GetC(GetC(GV("Object", ref _ic1431[315]), "prototype", ref _ic1431[316]), "hasOwnProperty", ref _ic1431[317]);
kebab_16 = Fn((V _self1658, int _argc1659, V s_1665, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
MC[] _mc1666 = _mc;
if (Truthy(InvokeC(HOP_15, "call", ref _mc1666[172], KEB_14, s_1665))) {
return GetK(KEB_14, s_1665);
}
return SetK(KEB_14, s_1665, InvokeC(InvokeC(s_1665, "replace", ref _mc1666[174], NewRegExp(RX18, "[A-Z]", "g"), Fn((V _self1667, int _argc1668, V c_1674, V _a1671, V _a1672, V _a1673, V[] _rest1669) => {
MC[] _mc1675 = _mc;
return ((V)(JsStrBuf.Begin().S("-").V(InvokeC(c_1674, "toLowerCase", ref _mc1675[173])).End()));
return default;
}, 1, "", false)), "replace", ref _mc1666[175], NewRegExp(RX17, "^webkit-", ""), ((V)("-webkit-"))));
return default;
}, 1, "", false);
Object_defineProperty(GetC(Style_17, "prototype", ref _ic1431[318]), ((V)("cssText")), Lit(ref _sh[39], _ln[39], Fn((V _self1676, int _argc1677, V _a1679, V _a1680, V _a1681, V _a1682, V[] _rest1678) => {
MC[] _mc1687 = _mc;
IC[] _ic1686 = _ic;
V o_1683 = default;
V k_1684 = default;
o_1683 = Arr();
{
foreach (V _k1685 in ForInKeys(_self1676)) {
k_1684 = _k1685;
if (Truthy(((InvokeC(GetC(GetC(GV("Object", ref _ic1686[319]), "prototype", ref _ic1686[320]), "hasOwnProperty", ref _ic1686[321]), "call", ref _mc1687[176], _self1676, k_1684) is var _t1688 && !Truthy(_t1688) ? _t1688 : (!SEqS(GetK(_self1676, k_1684), "") ? V.True : V.False)) is var _t1689 && !Truthy(_t1689) ? _t1689 : (!GetK(_self1676, k_1684).IsNullish ? V.True : V.False)))) {
PushC(o_1683, ref _mc1687[177], ((V)(JsStrBuf.Begin().V(Call(kebab_16, V.Undef, k_1684)).S(": ").V(GetK(_self1676, k_1684)).S(";").End())));
}
}
}
return InvokeC(o_1683, "join", ref _mc1687[178], ((V)(" ")));
return default;
}, 0, "get", false), Fn((V _self1690, int _argc1691, V v_1697, V _a1694, V _a1695, V _a1696, V[] _rest1692) => {
MC[] _mc1704 = _mc;
IC[] _ic1703 = _ic;
V k_1698 = default;
V parts_1699 = default;
V i_1700 = default;
V j_1701 = default;
{
foreach (V _k1702 in ForInKeys(_self1690)) {
k_1698 = _k1702;
if (Truthy(InvokeC(GetC(GetC(GV("Object", ref _ic1703[322]), "prototype", ref _ic1703[323]), "hasOwnProperty", ref _ic1703[324]), "call", ref _mc1704[179], _self1690, k_1698))) {
DeleteK(_self1690, k_1698);
}
}
}
parts_1699 = InvokeC(((V)(ToStrS(v_1697))), "split", ref _mc1704[180], ((V)(";")));
{
i_1700 = ((V)(0D));
while (true) {
if (!(Lt(i_1700, GetLen(parts_1699)))) break;
j_1701 = InvokeC(GetK(parts_1699, i_1700), "indexOf", ref _mc1704[181], ((V)(":")));
if (GtN(j_1701, 0D)) {
SetK(_self1690, Call(camel_13, V.Undef, InvokeC(GetK(parts_1699, i_1700), "slice", ref _mc1704[184], ((V)(0D)), j_1701)), InvokeC(InvokeC(GetK(parts_1699, i_1700), "slice", ref _mc1704[182], Add(j_1701, ((V)(1D)))), "trim", ref _mc1704[183]));
}
PostInc(ref i_1700, 1D);
}
}
return default;
}, 1, "set", false)));
SetC(GetC(Style_17, "prototype", ref _ic1431[325]), "setProperty", Fn((V _self1706, int _argc1707, V k_1713, V v_1714, V _a1711, V _a1712, V[] _rest1708) => {
SetK(_self1706, Call(camel_13, V.Undef, k_1713), ((V)(ToStrS(v_1714))));
return default;
}, 2, "", false), ref _ic1431[326]);
SetC(GetC(Style_17, "prototype", ref _ic1431[327]), "getPropertyValue", Fn((V _self1715, int _argc1716, V k_1722, V _a1719, V _a1720, V _a1721, V[] _rest1717) => {
return (GetK(_self1715, Call(camel_13, V.Undef, k_1722)) is var _t1723 && Truthy(_t1723) ? _t1723 : ((V)("")));
return default;
}, 1, "", false), ref _ic1431[328]);
SetC(GetC(Style_17, "prototype", ref _ic1431[329]), "removeProperty", Fn((V _self1724, int _argc1725, V k_1731, V _a1728, V _a1729, V _a1730, V[] _rest1726) => {
V c_1732 = default;
V v_1733 = default;
c_1732 = Call(camel_13, V.Undef, k_1731);
v_1733 = (GetK(_self1724, c_1732) is var _t1734 && Truthy(_t1734) ? _t1734 : ((V)("")));
DeleteK(_self1724, c_1732);
return v_1733;
return default;
}, 1, "", false), ref _ic1431[330]);
SetC(GetC(ClassList_18, "prototype", ref _ic1431[333]), "_get", Fn((V _self1735, int _argc1736, V _a1738, V _a1739, V _a1740, V _a1741, V[] _rest1737) => {
MC[] _mc1743 = _mc;
IC[] _ic1742 = _ic;
return InvokeC(InvokeC((InvokeC(GetC(_self1735, "el", ref _ic1742[332]), "getAttribute", ref _mc1743[185], ((V)("class"))) is var _t1744 && Truthy(_t1744) ? _t1744 : ((V)(""))), "split", ref _mc1743[186], NewRegExp(RX2, "\\s+", "")), "filter", ref _mc1743[187], GV("Boolean", ref _ic1742[331]));
return default;
}, 0, "", false), ref _ic1431[334]);
SetC(GetC(ClassList_18, "prototype", ref _ic1431[336]), "_set", Fn((V _self1745, int _argc1746, V a_1752, V _a1749, V _a1750, V _a1751, V[] _rest1747) => {
MC[] _mc1753 = _mc;
IC[] _ic1754 = _ic;
InvokeC(GetC(_self1745, "el", ref _ic1754[335]), "setAttribute", ref _mc1753[189], ((V)("class")), InvokeC(a_1752, "join", ref _mc1753[188], ((V)(" "))));
return default;
}, 1, "", false), ref _ic1431[337]);
SetC(GetC(ClassList_18, "prototype", ref _ic1431[339]), "contains", Fn((V _self1755, int _argc1756, V c_1762, V _a1759, V _a1760, V _a1761, V[] _rest1757) => {
MC[] _mc1764 = _mc;
IC[] _ic1763 = _ic;
return Call(hasToken_20, V.Undef, InvokeC(GetC(_self1755, "el", ref _ic1763[338]), "getAttribute", ref _mc1764[190], ((V)("class"))), c_1762);
return default;
}, 1, "", false), ref _ic1431[340]);
SetC(GetC(ClassList_18, "prototype", ref _ic1431[342]), "add", Fn((V _self1765, int _argc1766, V _a1768, V _a1769, V _a1770, V _a1771, V[] _rest1767) => {
MC[] _mc1779 = _mc;
IC[] _ic1778 = _ic;
V s_1773 = default;
V all_1774 = default;
V i_1775 = default;
V a_1776 = default;
V i2_1777 = default;
V _arguments1772 = Arguments(_argc1766, _a1768, _a1769, _a1770, _a1771, _rest1767);
s_1773 = InvokeC(GetC(_self1765, "el", ref _ic1778[341]), "getAttribute", ref _mc1779[191], ((V)("class")));
all_1774 = ((GtN(GetLen(_arguments1772), 0D) ? V.True : V.False) is var _t1780 && !Truthy(_t1780) ? _t1780 : Call(tidy_21, V.Undef, s_1773));
{
i_1775 = ((V)(0D));
while (true) {
if (!(Truthy((all_1774 is var _t1782 && !Truthy(_t1782) ? _t1782 : (Lt(i_1775, GetLen(_arguments1772)) ? V.True : V.False))))) break;
all_1774 = Call(hasToken_20, V.Undef, s_1773, GetK(_arguments1772, i_1775));
PostInc(ref i_1775, 1D);
}
}
if (Truthy(all_1774)) {
return default;
}
a_1776 = InvokeC(_self1765, "_get", ref _mc1779[192]);
{
i2_1777 = ((V)(0D));
while (true) {
if (!(Lt(i2_1777, GetLen(_arguments1772)))) break;
if (LtN(InvokeC(a_1776, "indexOf", ref _mc1779[193], GetK(_arguments1772, i2_1777)), 0D)) {
PushC(a_1776, ref _mc1779[194], GetK(_arguments1772, i2_1777));
}
PostInc(ref i2_1777, 1D);
}
}
InvokeC(_self1765, "_set", ref _mc1779[195], a_1776);
return default;
}, 0, "", false), ref _ic1431[343]);
SetC(GetC(ClassList_18, "prototype", ref _ic1431[346]), "remove", Fn((V _self1784, int _argc1785, V _a1787, V _a1788, V _a1789, V _a1790, V[] _rest1786) => {
MC[] _mc1797 = _mc;
IC[] _ic1796 = _ic;
V s_1792 = default;
V none_1793 = default;
V i_1794 = default;
V r_1795 = default;
V _arguments1791 = Arguments(_argc1785, _a1787, _a1788, _a1789, _a1790, _rest1786);
s_1792 = InvokeC(GetC(_self1784, "el", ref _ic1796[344]), "getAttribute", ref _mc1797[196], ((V)("class")));
none_1793 = ((GtN(GetLen(_arguments1791), 0D) ? V.True : V.False) is var _t1798 && !Truthy(_t1798) ? _t1798 : Call(tidy_21, V.Undef, s_1792));
{
i_1794 = ((V)(0D));
while (true) {
if (!(Truthy((none_1793 is var _t1800 && !Truthy(_t1800) ? _t1800 : (Lt(i_1794, GetLen(_arguments1791)) ? V.True : V.False))))) break;
none_1793 = (!(Truthy(Call(hasToken_20, V.Undef, s_1792, GetK(_arguments1791, i_1794)))) ? V.True : V.False);
PostInc(ref i_1794, 1D);
}
}
if (Truthy(none_1793)) {
return default;
}
r_1795 = InvokeC(GetC(Arr(), "slice", ref _ic1796[345]), "call", ref _mc1797[197], _arguments1791);
InvokeC(_self1784, "_set", ref _mc1797[201], InvokeC(InvokeC(_self1784, "_get", ref _mc1797[199]), "filter", ref _mc1797[200], Fn((V _self1801, int _argc1802, V c_1808, V _a1805, V _a1806, V _a1807, V[] _rest1803) => {
MC[] _mc1809 = _mc;
return (LtN(InvokeC(r_1795, "indexOf", ref _mc1809[198], c_1808), 0D) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 0, "", false), ref _ic1431[347]);
SetC(GetC(ClassList_18, "prototype", ref _ic1431[348]), "toggle", Fn((V _self1810, int _argc1811, V c_1817, V on_1818, V _a1815, V _a1816, V[] _rest1812) => {
MC[] _mc1820 = _mc;
V has_1819 = default;
has_1819 = InvokeC(_self1810, "contains", ref _mc1820[202], c_1817);
if (SEq(on_1818, V.Undef)) {
on_1818 = (!(Truthy(has_1819)) ? V.True : V.False);
}
if (Truthy((on_1818 is var _t1821 && !Truthy(_t1821) ? _t1821 : (!(Truthy(has_1819)) ? V.True : V.False)))) {
InvokeC(_self1810, "add", ref _mc1820[203], c_1817);
}
if (Truthy(((!(Truthy(on_1818)) ? V.True : V.False) is var _t1822 && !Truthy(_t1822) ? _t1822 : has_1819))) {
InvokeC(_self1810, "remove", ref _mc1820[204], c_1817);
}
return on_1818;
return default;
}, 2, "", false), ref _ic1431[349]);
NEXT_ID_22 = ((V)(1D));
SetC(Element_23, "prototype", Object_create(GetC(Node_10, "prototype", ref _ic1431[350])), ref _ic1431[351]);
SetC(GetC(Element_23, "prototype", ref _ic1431[358]), "setAttribute", Fn((V _self1823, int _argc1824, V k_1830, V v_1831, V _a1828, V _a1829, V[] _rest1825) => {
MC[] _mc1835 = _mc;
IC[] _ic1833 = _ic;
V i_1832 = default;
k_1830 = ((V)(ToStrS(k_1830)));
v_1831 = ((V)(ToStrS(v_1831)));
if (SEqS(k_1830, "style")) {
SetC(GetC(_self1823, "style", ref _ic1833[352]), "cssText", v_1831, ref _ic1833[353]);
return default;
}
{
i_1832 = ((V)(0D));
while (true) {
if (!(Lt(i_1832, GetLen(GetC(_self1823, "_attrs", ref _ic1833[354]))))) break;
if (SEq(GetI(GetK(GetC(_self1823, "_attrs", ref _ic1833[355]), i_1832), 0), k_1830)) {
SetIdx(GetK(GetC(_self1823, "_attrs", ref _ic1833[356]), i_1832), 1D, v_1831);
IncM(_self1823, "_av", 1D, false);
return default;
}
PostInc(ref i_1832, 1D);
}
}
PushC(GetC(_self1823, "_attrs", ref _ic1833[357]), ref _mc1835[205], Arr(k_1830, v_1831));
IncM(_self1823, "_av", 1D, false);
return default;
}, 2, "", false), ref _ic1431[359]);
SetC(GetC(Element_23, "prototype", ref _ic1431[360]), "setAttributeNS", Fn((V _self1836, int _argc1837, V ns_1843, V k_1844, V v_1845, V _a1842, V[] _rest1838) => {
MC[] _mc1846 = _mc;
InvokeC(_self1836, "setAttribute", ref _mc1846[206], k_1844, v_1845);
return default;
}, 3, "", false), ref _ic1431[361]);
SetC(GetC(Element_23, "prototype", ref _ic1431[367]), "getAttribute", Fn((V _self1847, int _argc1848, V k_1854, V _a1851, V _a1852, V _a1853, V[] _rest1849) => {
IC[] _ic1857 = _ic;
V s_1855 = default;
V i_1856 = default;
if (SEqS(k_1854, "style")) {
s_1855 = GetC(GetC(_self1847, "style", ref _ic1857[362]), "cssText", ref _ic1857[363]);
return (s_1855 is var _t1858 && Truthy(_t1858) ? _t1858 : V.Null);
}
{
i_1856 = ((V)(0D));
while (true) {
if (!(Lt(i_1856, GetLen(GetC(_self1847, "_attrs", ref _ic1857[364]))))) break;
if (SEq(GetI(GetK(GetC(_self1847, "_attrs", ref _ic1857[365]), i_1856), 0), k_1854)) {
return GetI(GetK(GetC(_self1847, "_attrs", ref _ic1857[366]), i_1856), 1);
}
PostInc(ref i_1856, 1D);
}
}
return V.Null;
return default;
}, 1, "", false), ref _ic1431[368]);
SetC(GetC(Element_23, "prototype", ref _ic1431[369]), "getAttributeNS", Fn((V _self1860, int _argc1861, V ns_1867, V k_1868, V _a1865, V _a1866, V[] _rest1862) => {
MC[] _mc1869 = _mc;
return InvokeC(_self1860, "getAttribute", ref _mc1869[207], k_1868);
return default;
}, 2, "", false), ref _ic1431[370]);
SetC(GetC(Element_23, "prototype", ref _ic1431[371]), "hasAttribute", Fn((V _self1870, int _argc1871, V k_1877, V _a1874, V _a1875, V _a1876, V[] _rest1872) => {
MC[] _mc1878 = _mc;
return (!SEq(InvokeC(_self1870, "getAttribute", ref _mc1878[208], k_1877), V.Null) ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1431[372]);
SetC(GetC(Element_23, "prototype", ref _ic1431[378]), "removeAttribute", Fn((V _self1879, int _argc1880, V k_1886, V _a1883, V _a1884, V _a1885, V[] _rest1881) => {
MC[] _mc1890 = _mc;
IC[] _ic1888 = _ic;
V i_1887 = default;
if (SEqS(k_1886, "style")) {
SetC(GetC(_self1879, "style", ref _ic1888[373]), "cssText", ((V)("")), ref _ic1888[374]);
return default;
}
{
i_1887 = ((V)(0D));
while (true) {
if (!(Lt(i_1887, GetLen(GetC(_self1879, "_attrs", ref _ic1888[375]))))) break;
if (SEq(GetI(GetK(GetC(_self1879, "_attrs", ref _ic1888[376]), i_1887), 0), k_1886)) {
InvokeC(GetC(_self1879, "_attrs", ref _ic1888[377]), "splice", ref _mc1890[209], i_1887, ((V)(1D)));
IncM(_self1879, "_av", 1D, false);
return default;
}
PostInc(ref i_1887, 1D);
}
}
return default;
}, 1, "", false), ref _ic1431[379]);
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[380]), ((V)("attributes")), Lit(ref _sh[41], _ln[41], Fn((V _self1891, int _argc1892, V _a1894, V _a1895, V _a1896, V _a1897, V[] _rest1893) => {
MC[] _mc1907 = _mc;
IC[] _ic1906 = _ic;
return InvokeC(GetC(_self1891, "_attrs", ref _ic1906[381]), "map", ref _mc1907[210], Fn((V _self1898, int _argc1899, V a_1905, V _a1902, V _a1903, V _a1904, V[] _rest1900) => {
return Lit(ref _sh[40], _ln[40], GetI(a_1905, 0), GetI(a_1905, 1), GetI(a_1905, 0), GetI(a_1905, 1));
return default;
}, 1, "", false));
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[382]), ((V)("children")), Lit(ref _sh[42], _ln[42], Fn((V _self1908, int _argc1909, V _a1911, V _a1912, V _a1913, V _a1914, V[] _rest1910) => {
MC[] _mc1925 = _mc;
IC[] _ic1924 = _ic;
return InvokeC(GetC(_self1908, "childNodes", ref _ic1924[384]), "filter", ref _mc1925[211], Fn((V _self1915, int _argc1916, V n_1922, V _a1919, V _a1920, V _a1921, V[] _rest1917) => {
IC[] _ic1923 = _ic;
return (SEqN(GetC(n_1922, "nodeType", ref _ic1923[383]), 1D) ? V.True : V.False);
return default;
}, 1, "", false));
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[385]), ((V)("childElementCount")), Lit(ref _sh[43], _ln[43], Fn((V _self1926, int _argc1927, V _a1929, V _a1930, V _a1931, V _a1932, V[] _rest1928) => {
IC[] _ic1933 = _ic;
return GetLen(GetC(_self1926, "children", ref _ic1933[386]));
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[387]), ((V)("firstElementChild")), Lit(ref _sh[44], _ln[44], Fn((V _self1934, int _argc1935, V _a1937, V _a1938, V _a1939, V _a1940, V[] _rest1936) => {
IC[] _ic1941 = _ic;
return (GetI(GetC(_self1934, "children", ref _ic1941[388]), 0) is var _t1942 && Truthy(_t1942) ? _t1942 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[389]), ((V)("lastElementChild")), Lit(ref _sh[45], _ln[45], Fn((V _self1943, int _argc1944, V _a1946, V _a1947, V _a1948, V _a1949, V[] _rest1945) => {
IC[] _ic1951 = _ic;
V c_1950 = default;
c_1950 = GetC(_self1943, "children", ref _ic1951[390]);
return (GetIdx(c_1950, (ToNum(GetLen(c_1950)) - 1D)) is var _t1952 && Truthy(_t1952) ? _t1952 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[391]), ((V)("classList")), Lit(ref _sh[46], _ln[46], Fn((V _self1953, int _argc1954, V _a1956, V _a1957, V _a1958, V _a1959, V[] _rest1955) => {
IC[] _ic1960 = _ic;
return (GetC(_self1953, "__cl", ref _ic1960[392]) is var _t1961 && Truthy(_t1961) ? _t1961 : SetC(_self1953, "__cl", New(ClassList_18, _self1953), ref _ic1960[393]));
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[394]), ((V)("id")), Lit(ref _sh[47], _ln[47], Fn((V _self1962, int _argc1963, V _a1965, V _a1966, V _a1967, V _a1968, V[] _rest1964) => {
MC[] _mc1969 = _mc;
return (InvokeC(_self1962, "getAttribute", ref _mc1969[212], ((V)("id"))) is var _t1970 && Truthy(_t1970) ? _t1970 : ((V)("")));
return default;
}, 0, "get", false), Fn((V _self1971, int _argc1972, V v_1978, V _a1975, V _a1976, V _a1977, V[] _rest1973) => {
MC[] _mc1979 = _mc;
InvokeC(_self1971, "setAttribute", ref _mc1979[213], ((V)("id")), v_1978);
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[395]), ((V)("className")), Lit(ref _sh[48], _ln[48], Fn((V _self1980, int _argc1981, V _a1983, V _a1984, V _a1985, V _a1986, V[] _rest1982) => {
MC[] _mc1987 = _mc;
return (InvokeC(_self1980, "getAttribute", ref _mc1987[214], ((V)("class"))) is var _t1988 && Truthy(_t1988) ? _t1988 : ((V)("")));
return default;
}, 0, "get", false), Fn((V _self1989, int _argc1990, V v_1996, V _a1993, V _a1994, V _a1995, V[] _rest1991) => {
MC[] _mc1997 = _mc;
InvokeC(_self1989, "setAttribute", ref _mc1997[215], ((V)("class")), v_1996);
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[396]), ((V)("textContent")), Lit(ref _sh[49], _ln[49], Fn((V _self1998, int _argc1999, V _a2001, V _a2002, V _a2003, V _a2004, V[] _rest2000) => {
MC[] _mc2017 = _mc;
IC[] _ic2007 = _ic;
V k_2005 = default;
V t_2006 = default;
k_2005 = GetC(_self1998, "childNodes", ref _ic2007[397]);
if (SEqN(GetLen(k_2005), 0D)) {
return ((V)(""));
}
if (SEqN(GetLen(k_2005), 1D)) {
t_2006 = GetC(GetI(k_2005, 0), "textContent", ref _ic2007[398]);
if (string.Equals(Typeof(t_2006), "string")) {
return t_2006;
}
}
return InvokeC(InvokeC(k_2005, "map", ref _mc2017[216], Fn((V _self2008, int _argc2009, V n_2015, V _a2012, V _a2013, V _a2014, V[] _rest2010) => {
IC[] _ic2016 = _ic;
return GetC(n_2015, "textContent", ref _ic2016[399]);
return default;
}, 1, "", false)), "join", ref _mc2017[217], ((V)("")));
return default;
}, 0, "get", false), Fn((V _self2018, int _argc2019, V v_2025, V _a2022, V _a2023, V _a2024, V[] _rest2020) => {
MC[] _mc2036 = _mc;
IC[] _ic2035 = _ic;
InvokeC(GetC(_self2018, "childNodes", ref _ic2035[401]), "forEach", ref _mc2036[218], Fn((V _self2026, int _argc2027, V n_2033, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
IC[] _ic2034 = _ic;
SetC(n_2033, "parentNode", V.Null, ref _ic2034[400]);
return default;
}, 1, "", false));
SetC(_self2018, "childNodes", Arr(), ref _ic2035[402]);
if ((!SEqS(v_2025, "") && !v_2025.IsNullish)) {
InvokeC(_self2018, "appendChild", ref _mc2036[219], New(Text_11, v_2025));
}
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[403]), ((V)("innerHTML")), Lit(ref _sh[50], _ln[50], Fn((V _self2037, int _argc2038, V _a2040, V _a2041, V _a2042, V _a2043, V[] _rest2039) => {
MC[] _mc2045 = _mc;
IC[] _ic2044 = _ic;
return InvokeC(InvokeC(GetC(_self2037, "childNodes", ref _ic2044[404]), "map", ref _mc2045[220], serialize_38), "join", ref _mc2045[221], ((V)("")));
return default;
}, 0, "get", false), Fn((V _self2046, int _argc2047, V v_2053, V _a2050, V _a2051, V _a2052, V[] _rest2048) => {
MC[] _mc2064 = _mc;
IC[] _ic2063 = _ic;
InvokeC(GetC(_self2046, "childNodes", ref _ic2063[406]), "forEach", ref _mc2064[222], Fn((V _self2054, int _argc2055, V n_2061, V _a2058, V _a2059, V _a2060, V[] _rest2056) => {
IC[] _ic2062 = _ic;
SetC(n_2061, "parentNode", V.Null, ref _ic2062[405]);
return default;
}, 1, "", false));
SetC(_self2046, "childNodes", Arr(), ref _ic2063[407]);
Call(parseInto_35, V.Undef, _self2046, ((V)(ToStrS(v_2053))), GetC(_self2046, "namespaceURI", ref _ic2063[408]));
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[409]), ((V)("outerHTML")), Lit(ref _sh[51], _ln[51], Fn((V _self2065, int _argc2066, V _a2068, V _a2069, V _a2070, V _a2071, V[] _rest2067) => {
return Call(serialize_38, V.Undef, _self2065);
return default;
}, 0, "get", false)));
SetC(GetC(Element_23, "prototype", ref _ic1431[419]), "cloneNode", Fn((V _self2072, int _argc2073, V deep_2079, V _a2076, V _a2077, V _a2078, V[] _rest2074) => {
MC[] _mc2090 = _mc;
IC[] _ic2081 = _ic;
V e_2080 = default;
e_2080 = New(Element_23, GetC(_self2072, "tagName", ref _ic2081[410]), GetC(_self2072, "namespaceURI", ref _ic2081[411]));
SetC(e_2080, "_attrs", InvokeC(GetC(_self2072, "_attrs", ref _ic2081[412]), "map", ref _mc2090[223], FnTup((V _self2082, int _argc2083, V a_2089, V _a2086, V _a2087, V _a2088, V[] _rest2084) => {
return new Tup(GetI(a_2089, 0), GetI(a_2089, 1));
return default;
}, 1, "", false)), ref _ic2081[413]);
SetC(GetC(e_2080, "style", ref _ic2081[416]), "cssText", GetC(GetC(_self2072, "style", ref _ic2081[414]), "cssText", ref _ic2081[415]), ref _ic2081[417]);
if (Truthy(deep_2079)) {
InvokeC(GetC(_self2072, "childNodes", ref _ic2081[418]), "forEach", ref _mc2090[226], Fn((V _self2091, int _argc2092, V c_2098, V _a2095, V _a2096, V _a2097, V[] _rest2093) => {
MC[] _mc2099 = _mc;
InvokeC(e_2080, "appendChild", ref _mc2099[225], InvokeC(c_2098, "cloneNode", ref _mc2099[224], (true ? V.True : V.False)));
return default;
}, 1, "", false));
}
return e_2080;
return default;
}, 1, "", false), ref _ic1431[420]);
SetC(GetC(Element_23, "prototype", ref _ic1431[423]), "addEventListener", Fn((V _self2100, int _argc2101, V t_2107, V fn_2108, V _a2105, V _a2106, V[] _rest2102) => {
MC[] _mc2111 = _mc;
IC[] _ic2109 = _ic;
PushC(SetK(GetC(_self2100, "_listeners", ref _ic2109[422]), t_2107, (GetK(GetC(_self2100, "_listeners", ref _ic2109[421]), t_2107) is var _t2110 && Truthy(_t2110) ? _t2110 : Arr())), ref _mc2111[227], fn_2108);
return default;
}, 2, "", false), ref _ic1431[424]);
SetC(GetC(Element_23, "prototype", ref _ic1431[426]), "removeEventListener", Fn((V _self2112, int _argc2113, V t_2119, V fn_2120, V _a2117, V _a2118, V[] _rest2114) => {
MC[] _mc2124 = _mc;
IC[] _ic2123 = _ic;
V a_2121 = default;
V i_2122 = default;
a_2121 = GetK(GetC(_self2112, "_listeners", ref _ic2123[425]), t_2119);
if (Truthy(a_2121)) {
i_2122 = InvokeC(a_2121, "indexOf", ref _mc2124[228], fn_2120);
if (GeN(i_2122, 0D)) {
InvokeC(a_2121, "splice", ref _mc2124[229], i_2122, ((V)(1D)));
}
}
return default;
}, 2, "", false), ref _ic1431[427]);
SetC(GetC(Element_23, "prototype", ref _ic1431[432]), "dispatchEvent", Fn((V _self2125, int _argc2126, V ev_2132, V _a2129, V _a2130, V _a2131, V[] _rest2127) => {
MC[] _mc2138 = _mc;
IC[] _ic2135 = _ic;
V a_2133 = default;
V i_2134 = default;
SetC(ev_2132, "target", (GetC(ev_2132, "target", ref _ic2135[428]) is var _t2136 && Truthy(_t2136) ? _t2136 : _self2125), ref _ic2135[429]);
a_2133 = InvokeC((GetK(GetC(_self2125, "_listeners", ref _ic2135[430]), GetC(ev_2132, "type", ref _ic2135[431])) is var _t2137 && Truthy(_t2137) ? _t2137 : Arr()), "slice", ref _mc2138[230]);
{
i_2134 = ((V)(0D));
while (true) {
if (!(Lt(i_2134, GetLen(a_2133)))) break;
InvokeC(GetK(a_2133, i_2134), "call", ref _mc2138[231], _self2125, ev_2132);
PostInc(ref i_2134, 1D);
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1431[433]);
SetC(GetC(Element_23, "prototype", ref _ic1431[441]), "insertAdjacentHTML", Fn((V _self2140, int _argc2141, V where_2147, V html_2148, V _a2145, V _a2146, V[] _rest2142) => {
MC[] _mc2151 = _mc;
IC[] _ic2150 = _ic;
V f_2149 = default;
f_2149 = New(Fragment_12);
Call(parseInto_35, V.Undef, f_2149, ((V)(ToStrS(html_2148))), GetC(_self2140, "namespaceURI", ref _ic2150[434]));
if (SEqS(where_2147, "beforeend")) {
InvokeC(_self2140, "appendChild", ref _mc2151[232], f_2149);
} else {
if (SEqS(where_2147, "afterbegin")) {
InvokeC(_self2140, "insertBefore", ref _mc2151[233], f_2149, GetC(_self2140, "firstChild", ref _ic2150[435]));
} else {
if (Truthy(((SEqS(where_2147, "beforebegin") ? V.True : V.False) is var _t2152 && !Truthy(_t2152) ? _t2152 : GetC(_self2140, "parentNode", ref _ic2150[436])))) {
InvokeC(GetC(_self2140, "parentNode", ref _ic2150[437]), "insertBefore", ref _mc2151[234], f_2149, _self2140);
} else {
if (Truthy(((SEqS(where_2147, "afterend") ? V.True : V.False) is var _t2153 && !Truthy(_t2153) ? _t2153 : GetC(_self2140, "parentNode", ref _ic2150[438])))) {
InvokeC(GetC(_self2140, "parentNode", ref _ic2150[440]), "insertBefore", ref _mc2151[235], f_2149, GetC(_self2140, "nextSibling", ref _ic2150[439]));
}
}
}
}
return default;
}, 2, "", false), ref _ic1431[442]);
SetC(GetC(Element_23, "prototype", ref _ic1431[447]), "insertAdjacentElement", Fn((V _self2154, int _argc2155, V where_2161, V el_2162, V _a2159, V _a2160, V[] _rest2156) => {
MC[] _mc2165 = _mc;
IC[] _ic2166 = _ic;
V f_2163 = default;
V h_2164 = default;
f_2163 = New(Fragment_12);
InvokeC(f_2163, "appendChild", ref _mc2165[236], el_2162);
h_2164 = _self2154;
if (SEqS(where_2161, "beforeend")) {
InvokeC(h_2164, "appendChild", ref _mc2165[237], el_2162);
} else {
if (SEqS(where_2161, "afterbegin")) {
InvokeC(h_2164, "insertBefore", ref _mc2165[238], el_2162, GetC(h_2164, "firstChild", ref _ic2166[443]));
} else {
if (SEqS(where_2161, "beforebegin")) {
InvokeC(GetC(h_2164, "parentNode", ref _ic2166[444]), "insertBefore", ref _mc2165[239], el_2162, h_2164);
} else {
InvokeC(GetC(h_2164, "parentNode", ref _ic2166[446]), "insertBefore", ref _mc2165[240], el_2162, GetC(h_2164, "nextSibling", ref _ic2166[445]));
}
}
}
return el_2162;
return default;
}, 2, "", false), ref _ic1431[448]);
SetC(GetC(Element_23, "prototype", ref _ic1431[449]), "append", Fn((V _self2167, int _argc2168, V _a2170, V _a2171, V _a2172, V _a2173, V[] _rest2169) => {
MC[] _mc2178 = _mc;
V i_2175 = default;
V a_2176 = default;
V _arguments2174 = Arguments(_argc2168, _a2170, _a2171, _a2172, _a2173, _rest2169);
{
i_2175 = ((V)(0D));
while (true) {
if (!(Lt(i_2175, GetLen(_arguments2174)))) break;
a_2176 = GetK(_arguments2174, i_2175);
InvokeC(_self2167, "appendChild", ref _mc2178[241], (string.Equals(Typeof(a_2176), "string") ? New(Text_11, a_2176) : a_2176));
PostInc(ref i_2175, 1D);
}
}
return default;
}, 0, "", false), ref _ic1431[450]);
SetC(GetC(Element_23, "prototype", ref _ic1431[452]), "prepend", Fn((V _self2179, int _argc2180, V _a2182, V _a2183, V _a2184, V _a2185, V[] _rest2181) => {
MC[] _mc2192 = _mc;
IC[] _ic2190 = _ic;
V first_2187 = default;
V i_2188 = default;
V a_2189 = default;
V _arguments2186 = Arguments(_argc2180, _a2182, _a2183, _a2184, _a2185, _rest2181);
first_2187 = GetC(_self2179, "firstChild", ref _ic2190[451]);
{
i_2188 = ((V)(0D));
while (true) {
if (!(Lt(i_2188, GetLen(_arguments2186)))) break;
a_2189 = GetK(_arguments2186, i_2188);
InvokeC(_self2179, "insertBefore", ref _mc2192[242], (string.Equals(Typeof(a_2189), "string") ? New(Text_11, a_2189) : a_2189), first_2187);
PostInc(ref i_2188, 1D);
}
}
return default;
}, 0, "", false), ref _ic1431[453]);
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[454]), ((V)("nextElementSibling")), Lit(ref _sh[52], _ln[52], Fn((V _self2193, int _argc2194, V _a2196, V _a2197, V _a2198, V _a2199, V[] _rest2195) => {
IC[] _ic2201 = _ic;
V n_2200 = default;
n_2200 = GetC(_self2193, "nextSibling", ref _ic2201[455]);
while (Truthy((n_2200 is var _t2202 && !Truthy(_t2202) ? _t2202 : (!SEqN(GetC(n_2200, "nodeType", ref _ic2201[456]), 1D) ? V.True : V.False)))) {
n_2200 = GetC(n_2200, "nextSibling", ref _ic2201[457]);
}
return n_2200;
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[458]), ((V)("previousElementSibling")), Lit(ref _sh[53], _ln[53], Fn((V _self2203, int _argc2204, V _a2206, V _a2207, V _a2208, V _a2209, V[] _rest2205) => {
IC[] _ic2211 = _ic;
V n_2210 = default;
n_2210 = GetC(_self2203, "previousSibling", ref _ic2211[459]);
while (Truthy((n_2210 is var _t2212 && !Truthy(_t2212) ? _t2212 : (!SEqN(GetC(n_2210, "nodeType", ref _ic2211[460]), 1D) ? V.True : V.False)))) {
n_2210 = GetC(n_2210, "previousSibling", ref _ic2211[461]);
}
return n_2210;
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[462]), ((V)("ownerSVGElement")), Lit(ref _sh[54], _ln[54], Fn((V _self2213, int _argc2214, V _a2216, V _a2217, V _a2218, V _a2219, V[] _rest2215) => {
IC[] _ic2221 = _ic;
V p_2220 = default;
p_2220 = GetC(_self2213, "parentNode", ref _ic2221[463]);
while (Truthy((p_2220 is var _t2222 && !Truthy(_t2222) ? _t2222 : (SEqN(GetC(p_2220, "nodeType", ref _ic2221[464]), 1D) ? V.True : V.False)))) {
if (SEqS(GetC(p_2220, "localName", ref _ic2221[465]), "svg")) {
return p_2220;
}
p_2220 = GetC(p_2220, "parentNode", ref _ic2221[466]);
}
return V.Null;
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[467]), ((V)("isConnected")), Lit(ref _sh[55], _ln[55], Fn((V _self2223, int _argc2224, V _a2226, V _a2227, V _a2228, V _a2229, V[] _rest2225) => {
IC[] _ic2231 = _ic;
V p_2230 = default;
p_2230 = _self2223;
while (Truthy(GetC(p_2230, "parentNode", ref _ic2231[468]))) {
p_2230 = GetC(p_2230, "parentNode", ref _ic2231[469]);
}
return (!(!(Truthy(GetC(p_2230, "__isRoot", ref _ic2231[470])))) ? V.True : V.False);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[471]), ((V)("dataset")), Lit(ref _sh[57], _ln[57], Fn((V _self2232, int _argc2233, V _a2235, V _a2236, V _a2237, V _a2238, V[] _rest2234) => {
MC[] _mc2246 = _mc;
IC[] _ic2243 = _ic;
V el_2239 = default;
V o_2240 = default;
V a_2241 = default;
V i_2242 = default;
el_2239 = _self2232;
if (string.Equals(GTypeof("Proxy"), "undefined")) {
o_2240 = NewObj(0).V;
a_2241 = (GetC(el_2239, "_attrs", ref _ic2243[472]) is var _t2244 && Truthy(_t2244) ? _t2244 : Arr());
{
i_2242 = ((V)(0D));
while (true) {
if (!(Lt(i_2242, GetLen(a_2241)))) break;
if (SEqN(InvokeC(GetI(GetK(a_2241, i_2242), 0), "indexOf", ref _mc2246[243], ((V)("data-"))), 0D)) {
SetK(o_2240, InvokeC(InvokeC(GetI(GetK(a_2241, i_2242), 0), "slice", ref _mc2246[245], ((V)(5D))), "replace", ref _mc2246[246], NewRegExp(RX15, "-([a-z])", "g"), Fn((V _self2247, int _argc2248, V m_2254, V c_2255, V _a2252, V _a2253, V[] _rest2249) => {
MC[] _mc2256 = _mc;
return InvokeC(c_2255, "toUpperCase", ref _mc2256[244]);
return default;
}, 2, "", false)), GetI(GetK(a_2241, i_2242), 1));
}
PostInc(ref i_2242, 1D);
}
}
return o_2240;
}
return New(GV("Proxy", ref _ic2243[473]), NewObj(0).V, Lit(ref _sh[56], _ln[56], Fn((V _self2257, int _argc2258, V t_2264, V k_2265, V _a2262, V _a2263, V[] _rest2259) => {
MC[] _mc2267 = _mc;
V v_2266 = default;
v_2266 = InvokeC(el_2239, "getAttribute", ref _mc2267[247], ((V)(JsStrBuf.Begin().S("data-").V(Call(kebab_16, V.Undef, ((V)(ToStrS(k_2265))))).End())));
return (SEq(v_2266, V.Null) ? V.Undef : v_2266);
return default;
}, 2, "get", false), Fn((V _self2268, int _argc2269, V t_2275, V k_2276, V v_2277, V _a2274, V[] _rest2270) => {
MC[] _mc2278 = _mc;
InvokeC(el_2239, "setAttribute", ref _mc2278[248], ((V)(JsStrBuf.Begin().S("data-").V(Call(kebab_16, V.Undef, ((V)(ToStrS(k_2276))))).End())), v_2277);
return (true ? V.True : V.False);
return default;
}, 3, "set", false), Fn((V _self2279, int _argc2280, V t_2286, V k_2287, V _a2284, V _a2285, V[] _rest2281) => {
MC[] _mc2288 = _mc;
InvokeC(el_2239, "removeAttribute", ref _mc2288[249], ((V)(JsStrBuf.Begin().S("data-").V(Call(kebab_16, V.Undef, ((V)(ToStrS(k_2287))))).End())));
return (true ? V.True : V.False);
return default;
}, 2, "deleteProperty", false)));
return default;
}, 0, "get", false)));
SetC(GetC(Element_23, "prototype", ref _ic1431[474]), "setPointerCapture", Fn((V _self2289, int _argc2290, V _a2292, V _a2293, V _a2294, V _a2295, V[] _rest2291) => {

return default;
}, 0, "", false), ref _ic1431[475]);
SetC(GetC(Element_23, "prototype", ref _ic1431[476]), "releasePointerCapture", Fn((V _self2296, int _argc2297, V _a2299, V _a2300, V _a2301, V _a2302, V[] _rest2298) => {

return default;
}, 0, "", false), ref _ic1431[477]);
SetC(GetC(Element_23, "prototype", ref _ic1431[478]), "hasPointerCapture", Fn((V _self2303, int _argc2304, V _a2306, V _a2307, V _a2308, V _a2309, V[] _rest2305) => {
return (false ? V.True : V.False);
return default;
}, 0, "", false), ref _ic1431[479]);
SetC(GetC(Element_23, "prototype", ref _ic1431[480]), "focus", Fn((V _self2310, int _argc2311, V _a2313, V _a2314, V _a2315, V _a2316, V[] _rest2312) => {

return default;
}, 0, "", false), ref _ic1431[481]);
SetC(GetC(Element_23, "prototype", ref _ic1431[482]), "blur", Fn((V _self2317, int _argc2318, V _a2320, V _a2321, V _a2322, V _a2323, V[] _rest2319) => {

return default;
}, 0, "", false), ref _ic1431[483]);
SetC(GetC(Element_23, "prototype", ref _ic1431[497]), "getBoundingClientRect", Fn((V _self2324, int _argc2325, V _a2327, V _a2328, V _a2329, V _a2330, V[] _rest2326) => {
IC[] _ic2333 = _ic;
V e_2331 = default;
V r_2332 = default;
e_2331 = _self2324;
while (Truthy((e_2331 is var _t2334 && !Truthy(_t2334) ? _t2334 : (!(Truthy(GetC(e_2331, "__rect", ref _ic2333[484]))) ? V.True : V.False)))) {
e_2331 = GetC(e_2331, "parentNode", ref _ic2333[485]);
}
r_2332 = ((e_2331 is var _t2335 && !Truthy(_t2335) ? _t2335 : GetC(e_2331, "__rect", ref _ic2333[486])) is var _t2336 && Truthy(_t2336) ? _t2336 : Lit(ref _sh[58], _ln[58], ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(100D))));
return Lit(ref _sh[59], _ln[59], GetC(r_2332, "left", ref _ic2333[487]), GetC(r_2332, "top", ref _ic2333[488]), GetC(r_2332, "left", ref _ic2333[489]), GetC(r_2332, "top", ref _ic2333[490]), GetC(r_2332, "width", ref _ic2333[491]), GetC(r_2332, "height", ref _ic2333[492]), Add(GetC(r_2332, "left", ref _ic2333[493]), GetC(r_2332, "width", ref _ic2333[494])), Add(GetC(r_2332, "top", ref _ic2333[495]), GetC(r_2332, "height", ref _ic2333[496])));
return default;
}, 0, "", false), ref _ic1431[498]);
SetC(GetC(Element_23, "prototype", ref _ic1431[499]), "getBBox", Fn((V _self2337, int _argc2338, V _a2340, V _a2341, V _a2342, V _a2343, V[] _rest2339) => {
return Call(bbox_41, V.Undef, _self2337);
return default;
}, 0, "", false), ref _ic1431[500]);
SetC(GetC(Element_23, "prototype", ref _ic1431[501]), "matches", Fn((V _self2344, int _argc2345, V sel_2351, V _a2348, V _a2349, V _a2350, V[] _rest2346) => {
return Call(matchesList_31, V.Undef, _self2344, Call(parseSelectors_26, V.Undef, sel_2351));
return default;
}, 1, "", false), ref _ic1431[502]);
SetC(GetC(Element_23, "prototype", ref _ic1431[505]), "closest", Fn((V _self2352, int _argc2353, V sel_2359, V _a2356, V _a2357, V _a2358, V[] _rest2354) => {
IC[] _ic2362 = _ic;
V s_2360 = default;
V e_2361 = default;
s_2360 = Call(parseSelectors_26, V.Undef, sel_2359);
e_2361 = _self2352;
while (Truthy((e_2361 is var _t2363 && !Truthy(_t2363) ? _t2363 : (SEqN(GetC(e_2361, "nodeType", ref _ic2362[503]), 1D) ? V.True : V.False)))) {
if (Truthy(Call(matchesList_31, V.Undef, e_2361, s_2360))) {
return e_2361;
}
e_2361 = GetC(e_2361, "parentNode", ref _ic2362[504]);
}
return V.Null;
return default;
}, 1, "", false), ref _ic1431[506]);
SetC(GetC(Element_23, "prototype", ref _ic1431[507]), "querySelectorAll", Fn((V _self2364, int _argc2365, V sel_2371, V _a2368, V _a2369, V _a2370, V[] _rest2366) => {
V s_2372 = default;
V @out_2373 = default;
s_2372 = Call(parseSelectors_26, V.Undef, sel_2371);
@out_2373 = Arr();
Call(walk_24, V.Undef, _self2364, Fn((V _self2374, int _argc2375, V e_2381, V _a2378, V _a2379, V _a2380, V[] _rest2376) => {
MC[] _mc2382 = _mc;
if (Truthy(Call(matchesList_31, V.Undef, e_2381, s_2372))) {
PushC(@out_2373, ref _mc2382[250], e_2381);
}
return default;
}, 1, "", false));
return @out_2373;
return default;
}, 1, "", false), ref _ic1431[508]);
SetC(GetC(Element_23, "prototype", ref _ic1431[509]), "querySelector", Fn((V _self2383, int _argc2384, V sel_2390, V _a2387, V _a2388, V _a2389, V[] _rest2385) => {
V s_2391 = default;
V hit_2392 = default;
s_2391 = Call(parseSelectors_26, V.Undef, sel_2390);
hit_2392 = V.Null;
Call(walk_24, V.Undef, _self2383, Fn((V _self2393, int _argc2394, V e_2400, V _a2397, V _a2398, V _a2399, V[] _rest2395) => {
if (Truthy(((!(Truthy(hit_2392)) ? V.True : V.False) is var _t2401 && !Truthy(_t2401) ? _t2401 : Call(matchesList_31, V.Undef, e_2400, s_2391)))) {
hit_2392 = e_2400;
}
return default;
}, 1, "", false));
return hit_2392;
return default;
}, 1, "", false), ref _ic1431[510]);
SetC(GetC(Element_23, "prototype", ref _ic1431[511]), "getElementsByTagName", Fn((V _self2402, int _argc2403, V t_2409, V _a2406, V _a2407, V _a2408, V[] _rest2404) => {
MC[] _mc2410 = _mc;
return InvokeC(_self2402, "querySelectorAll", ref _mc2410[251], t_2409);
return default;
}, 1, "", false), ref _ic1431[512]);
SetC(GetC(Element_23, "prototype", ref _ic1431[513]), "getElementById", Fn((V _self2411, int _argc2412, V id_2418, V _a2415, V _a2416, V _a2417, V[] _rest2413) => {
V hit_2419 = default;
hit_2419 = V.Null;
Call(walk_24, V.Undef, _self2411, Fn((V _self2420, int _argc2421, V e_2427, V _a2424, V _a2425, V _a2426, V[] _rest2422) => {
MC[] _mc2428 = _mc;
if ((!(Truthy(hit_2419)) && SEq(InvokeC(e_2427, "getAttribute", ref _mc2428[252], ((V)("id"))), id_2418))) {
hit_2419 = e_2427;
}
return default;
}, 1, "", false));
return hit_2419;
return default;
}, 1, "", false), ref _ic1431[514]);
SetC(GetC(Element_23, "prototype", ref _ic1431[518]), "getContext", Fn((V _self2429, int _argc2430, V kind_2436, V _a2433, V _a2434, V _a2435, V[] _rest2431) => {
IC[] _ic2437 = _ic;
return ((SEqS(kind_2436, "2d") && SEqS(GetC(_self2429, "localName", ref _ic2437[517]), "canvas")) ? SetC(_self2429, "_ctx", (GetC(_self2429, "_ctx", ref _ic2437[515]) is var _t2438 && Truthy(_t2438) ? _t2438 : New(Ctx2D_83, _self2429)), ref _ic2437[516]) : V.Null);
return default;
}, 1, "", false), ref _ic1431[519]);
SetC(GetC(Element_23, "prototype", ref _ic1431[521]), "toDataURL", Fn((V _self2439, int _argc2440, V _a2442, V _a2443, V _a2444, V _a2445, V[] _rest2441) => {
IC[] _ic2447 = _ic;
V id_2446 = default;
id_2446 = ((V)(JsStrBuf.Begin().S("shim-canvas:").V(GetC(_self2439, "__id", ref _ic2447[520])).End()));
SetK(CANVASES_82, id_2446, _self2439);
return id_2446;
return default;
}, 0, "", false), ref _ic1431[522]);
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[523]), ((V)("width")), Lit(ref _sh[60], _ln[60], Fn((V _self2448, int _argc2449, V _a2451, V _a2452, V _a2453, V _a2454, V[] _rest2450) => {
MC[] _mc2455 = _mc;
IC[] _ic2456 = _ic;
return ((V)(ToNum((InvokeC(_self2448, "getAttribute", ref _mc2455[253], ((V)("width"))) is var _t2457 && Truthy(_t2457) ? _t2457 : ((V)((SEqS(GetC(_self2448, "localName", ref _ic2456[524]), "canvas") ? 300D : 0D)))))));
return default;
}, 0, "get", false), Fn((V _self2458, int _argc2459, V v_2465, V _a2462, V _a2463, V _a2464, V[] _rest2460) => {
MC[] _mc2466 = _mc;
InvokeC(_self2458, "setAttribute", ref _mc2466[254], ((V)("width")), v_2465);
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_23, "prototype", ref _ic1431[525]), ((V)("height")), Lit(ref _sh[61], _ln[61], Fn((V _self2467, int _argc2468, V _a2470, V _a2471, V _a2472, V _a2473, V[] _rest2469) => {
MC[] _mc2474 = _mc;
IC[] _ic2475 = _ic;
return ((V)(ToNum((InvokeC(_self2467, "getAttribute", ref _mc2474[255], ((V)("height"))) is var _t2476 && Truthy(_t2476) ? _t2476 : ((V)((SEqS(GetC(_self2467, "localName", ref _ic2475[526]), "canvas") ? 150D : 0D)))))));
return default;
}, 0, "get", false), Fn((V _self2477, int _argc2478, V v_2484, V _a2481, V _a2482, V _a2483, V[] _rest2479) => {
MC[] _mc2485 = _mc;
InvokeC(_self2477, "setAttribute", ref _mc2485[256], ((V)("height")), v_2484);
return default;
}, 1, "set", false)));
SEL_CACHE_25 = NewObj(0).V;
VOID_HTML_32 = Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
ENT_33 = Lit(ref _sh[63], _ln[63], ((V)("&")), ((V)("<")), ((V)(">")), ((V)("\"")), ((V)("'")), ((V)("\u00a0")));
unescape_34 = Fn((V _self2486, int _argc2487, V s_2493, V _a2490, V _a2491, V _a2492, V[] _rest2488) => {
MC[] _mc2504 = _mc;
return InvokeC(s_2493, "replace", ref _mc2504[259], NewRegExp(RX19, "&(#x[0-9a-f]+|#\\d+|[a-z]+);", "gi"), Fn((V _self2494, int _argc2495, V m_2501, V e_2502, V _a2499, V _a2500, V[] _rest2496) => {
MC[] _mc2503 = _mc;
if (SEqS(GetI(e_2502, 0), "#")) {
return ((V)(String_fromCharCode(((V)(((SEqS(GetI(e_2502, 1), "x") || SEqS(GetI(e_2502, 1), "X")) ? ParseInt(InvokeC(e_2502, "slice", ref _mc2503[257], ((V)(2D))), ((V)(16D))) : ToNum(InvokeC(e_2502, "slice", ref _mc2503[258], ((V)(1D))))))))));
}
return (!GetK(ENT_33, e_2502).IsNullish ? GetK(ENT_33, e_2502) : m_2501);
return default;
}, 2, "", false));
return default;
}, 1, "", false);
escAttr_36 = Fn((V _self2505, int _argc2506, V s_2512, V _a2509, V _a2510, V _a2511, V[] _rest2507) => {
MC[] _mc2513 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(s_2512, "replace", ref _mc2513[260], NewRegExp(RX24, "&", "g"), ((V)("&amp;"))), "replace", ref _mc2513[261], NewRegExp(RX23, "\"", "g"), ((V)("&quot;"))), "replace", ref _mc2513[262], NewRegExp(RX22, "\u00a0", "g"), ((V)("&nbsp;"))), "replace", ref _mc2513[263], NewRegExp(RX21, "<", "g"), ((V)("&lt;"))), "replace", ref _mc2513[264], NewRegExp(RX20, ">", "g"), ((V)("&gt;")));
return default;
}, 1, "", false);
escText_37 = Fn((V _self2514, int _argc2515, V s_2521, V _a2518, V _a2519, V _a2520, V[] _rest2516) => {
MC[] _mc2522 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(s_2521, "replace", ref _mc2522[265], NewRegExp(RX24, "&", "g"), ((V)("&amp;"))), "replace", ref _mc2522[266], NewRegExp(RX21, "<", "g"), ((V)("&lt;"))), "replace", ref _mc2522[267], NewRegExp(RX20, ">", "g"), ((V)("&gt;"))), "replace", ref _mc2522[268], NewRegExp(RX22, "\u00a0", "g"), ((V)("&nbsp;")));
return default;
}, 1, "", false);
F_39 = GetC(GV("Math", ref _ic1431[527]), "fround", ref _ic1431[528]);
InvokeC(Arr(((V)("x")), ((V)("y")), ((V)("width")), ((V)("height"))), "forEach", ref _mc2550[269], Fn((V _self2523, int _argc2524, V k_2530, V i_2531, V _a2528, V _a2529, V[] _rest2525) => {
IC[] _ic2532 = _ic;
Object_defineProperty(GetC(SVGRect_40, "prototype", ref _ic2532[529]), k_2530, Lit(ref _sh[64], _ln[64], Fn((V _self2533, int _argc2534, V _a2536, V _a2537, V _a2538, V _a2539, V[] _rest2535) => {
IC[] _ic2540 = _ic;
return GetK(GetC(_self2533, "_r", ref _ic2540[530]), i_2531);
return default;
}, 0, "get", false), Fn((V _self2541, int _argc2542, V v_2548, V _a2545, V _a2546, V _a2547, V[] _rest2543) => {
IC[] _ic2549 = _ic;
SetK(GetC(_self2541, "_r", ref _ic2549[531]), i_2531, ((V)(ToNum(v_2548))));
return default;
}, 1, "set", false), (true ? V.True : V.False)));
return default;
}, 2, "", false));
Object_defineProperty(GetC(SVGRect_40, "prototype", ref _ic1431[532]), ((V)("_r")), Lit(ref _sh[65], _ln[65], (true ? V.True : V.False), (false ? V.True : V.False), V.Null));
F32_43 = New(GV("Float32Array", ref _ic1431[533]), ((V)(1D)));
U32_44 = New(GV("Uint32Array", ref _ic1431[535]), GetC(F32_43, "buffer", ref _ic1431[534]));
SINZ_53 = Fn((V _self2551, int _argc2552, V r_2558, V _a2555, V _a2556, V _a2557, V[] _rest2553) => {
V v_2559 = default;
v_2559 = Call(F_39, V.Undef, ((V)(FdLibm.Sin(ToNum(r_2558)))));
return (Le(((V)(System.Math.Abs(ToNum(v_2559)))), Call(F_39, V.Undef, ((V)((1D / 4096D))))) ? ((V)(0D)) : v_2559);
return default;
}, 1, "", false);
COSZ_54 = Fn((V _self2560, int _argc2561, V r_2567, V _a2564, V _a2565, V _a2566, V[] _rest2562) => {
V v_2568 = default;
v_2568 = Call(F_39, V.Undef, ((V)(FdLibm.Cos(ToNum(r_2567)))));
return (Le(((V)(System.Math.Abs(ToNum(v_2568)))), Call(F_39, V.Undef, ((V)((1D / 4096D))))) ? ((V)(0D)) : v_2568);
return default;
}, 1, "", false);
PIF_55 = Call(F_39, V.Undef, ((V)(System.Math.PI)));
DEG_56 = Call(F_39, V.Undef, ((V)((ToNum(PIF_55) / 180D))));
CS_INH_65 = Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
CS_DEF_66 = Lit(ref _sh[67], _ln[67], ((V)("#000")), ((V)("1")), ((V)("nonzero")), ((V)("none")), ((V)("1")), ((V)("1")), ((V)("none")), ((V)("butt")), ((V)("miter")), ((V)("visible")), ((V)("#000")), ((V)("1")), ((V)("inline")), ((V)("#000")), ((V)("1")));
CS_PAINT_67 = Lit(ref _sh[68], _ln[68], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
CS_NUM_68 = Lit(ref _sh[69], _ln[69], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
NAMED_69 = Lit(ref _sh[70], _ln[70], Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(255D)), ((V)(255D)), ((V)(255D))), Arr(((V)(255D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(128D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(255D))), Arr(((V)(255D)), ((V)(255D)), ((V)(0D))), Arr(((V)(255D)), ((V)(165D)), ((V)(0D))), Arr(((V)(255D)), ((V)(192D)), ((V)(203D))), Arr(((V)(128D)), ((V)(0D)), ((V)(128D))), Arr(((V)(165D)), ((V)(42D)), ((V)(42D))), Arr(((V)(128D)), ((V)(128D)), ((V)(128D))), Arr(((V)(128D)), ((V)(128D)), ((V)(128D))), Arr(((V)(255D)), ((V)(215D)), ((V)(0D))));
InvokeC(Object_keys(CS_DEF_66), "forEach", ref _mc2550[270], Fn((V _self2569, int _argc2570, V k_2576, V _a2573, V _a2574, V _a2575, V[] _rest2571) => {
IC[] _ic2577 = _ic;
Object_defineProperty(GetC(CStyle_73, "prototype", ref _ic2577[536]), k_2576, Lit(ref _sh[71], _ln[71], Fn((V _self2578, int _argc2579, V _a2581, V _a2582, V _a2583, V _a2584, V[] _rest2580) => {
IC[] _ic2585 = _ic;
return (Truthy((GetC(_self2578, "_el", ref _ic2585[538]) is var _t2586 && !Truthy(_t2586) ? _t2586 : (SEqN(GetC(GetC(_self2578, "_el", ref _ic2585[539]), "nodeType", ref _ic2585[540]), 1D) ? V.True : V.False))) ? Call(computed_72, V.Undef, GetC(_self2578, "_el", ref _ic2585[537]), k_2576) : GetK(CS_DEF_66, k_2576));
return default;
}, 0, "get", false), (true ? V.True : V.False)));
return default;
}, 1, "", false));
SetC(GetC(CStyle_73, "prototype", ref _ic1431[544]), "getPropertyValue", Fn((V _self2587, int _argc2588, V k_2594, V _a2591, V _a2592, V _a2593, V[] _rest2589) => {
MC[] _mc2598 = _mc;
IC[] _ic2597 = _ic;
V c_2595 = default;
c_2595 = Call(camel_13, V.Undef, k_2594);
return (Truthy(InvokeC(GetC(GetC(GV("Object", ref _ic2597[541]), "prototype", ref _ic2597[542]), "hasOwnProperty", ref _ic2597[543]), "call", ref _mc2598[271], CS_DEF_66, c_2595)) ? GetK(_self2587, c_2595) : (GetK(_self2587, c_2595) is var _t2596 && Truthy(_t2596) ? _t2596 : ((V)(""))));
return default;
}, 1, "", false), ref _ic1431[545]);
SetC(GetC(Mat_74, "prototype", ref _ic1431[572]), "multiply", Fn((V _self2599, int _argc2600, V o_2606, V _a2603, V _a2604, V _a2605, V[] _rest2601) => {
IC[] _ic2607 = _ic;
return New(Mat_74, ((V)(((ToNum(GetC(_self2599, "a", ref _ic2607[546])) * ToNum(GetC(o_2606, "a", ref _ic2607[547]))) + (ToNum(GetC(_self2599, "c", ref _ic2607[548])) * ToNum(GetC(o_2606, "b", ref _ic2607[549])))))), ((V)(((ToNum(GetC(_self2599, "b", ref _ic2607[550])) * ToNum(GetC(o_2606, "a", ref _ic2607[551]))) + (ToNum(GetC(_self2599, "d", ref _ic2607[552])) * ToNum(GetC(o_2606, "b", ref _ic2607[553])))))), ((V)(((ToNum(GetC(_self2599, "a", ref _ic2607[554])) * ToNum(GetC(o_2606, "c", ref _ic2607[555]))) + (ToNum(GetC(_self2599, "c", ref _ic2607[556])) * ToNum(GetC(o_2606, "d", ref _ic2607[557])))))), ((V)(((ToNum(GetC(_self2599, "b", ref _ic2607[558])) * ToNum(GetC(o_2606, "c", ref _ic2607[559]))) + (ToNum(GetC(_self2599, "d", ref _ic2607[560])) * ToNum(GetC(o_2606, "d", ref _ic2607[561])))))), Add(((V)(((ToNum(GetC(_self2599, "a", ref _ic2607[562])) * ToNum(GetC(o_2606, "e", ref _ic2607[563]))) + (ToNum(GetC(_self2599, "c", ref _ic2607[564])) * ToNum(GetC(o_2606, "f", ref _ic2607[565])))))), GetC(_self2599, "e", ref _ic2607[566])), Add(((V)(((ToNum(GetC(_self2599, "b", ref _ic2607[567])) * ToNum(GetC(o_2606, "e", ref _ic2607[568]))) + (ToNum(GetC(_self2599, "d", ref _ic2607[569])) * ToNum(GetC(o_2606, "f", ref _ic2607[570])))))), GetC(_self2599, "f", ref _ic2607[571])));
return default;
}, 1, "", false), ref _ic1431[573]);
SetC(GetC(Mat_74, "prototype", ref _ic1431[590]), "inverse", Fn((V _self2608, int _argc2609, V _a2611, V _a2612, V _a2613, V _a2614, V[] _rest2610) => {
IC[] _ic2616 = _ic;
V det_2615 = default;
det_2615 = ((V)(((ToNum(GetC(_self2608, "a", ref _ic2616[574])) * ToNum(GetC(_self2608, "d", ref _ic2616[575]))) - (ToNum(GetC(_self2608, "b", ref _ic2616[576])) * ToNum(GetC(_self2608, "c", ref _ic2616[577]))))));
if (!(Truthy(det_2615))) {
return New(Mat_74, ((V)(double.NaN)), ((V)(double.NaN)), ((V)(double.NaN)), ((V)(double.NaN)), ((V)(double.NaN)), ((V)(double.NaN)));
}
return New(Mat_74, ((V)((ToNum(GetC(_self2608, "d", ref _ic2616[578])) / ToNum(det_2615)))), ((V)(((-ToNum(GetC(_self2608, "b", ref _ic2616[579]))) / ToNum(det_2615)))), ((V)(((-ToNum(GetC(_self2608, "c", ref _ic2616[580]))) / ToNum(det_2615)))), ((V)((ToNum(GetC(_self2608, "a", ref _ic2616[581])) / ToNum(det_2615)))), ((V)((((ToNum(GetC(_self2608, "c", ref _ic2616[582])) * ToNum(GetC(_self2608, "f", ref _ic2616[583]))) - (ToNum(GetC(_self2608, "d", ref _ic2616[584])) * ToNum(GetC(_self2608, "e", ref _ic2616[585])))) / ToNum(det_2615)))), ((V)((((ToNum(GetC(_self2608, "b", ref _ic2616[586])) * ToNum(GetC(_self2608, "e", ref _ic2616[587]))) - (ToNum(GetC(_self2608, "a", ref _ic2616[588])) * ToNum(GetC(_self2608, "f", ref _ic2616[589])))) / ToNum(det_2615)))));
return default;
}, 0, "", false), ref _ic1431[591]);
SetC(GetC(Pt_75, "prototype", ref _ic1431[602]), "matrixTransform", Fn((V _self2617, int _argc2618, V m_2624, V _a2621, V _a2622, V _a2623, V[] _rest2619) => {
IC[] _ic2625 = _ic;
return New(Pt_75, Add(((V)(((ToNum(GetC(m_2624, "a", ref _ic2625[592])) * ToNum(GetC(_self2617, "x", ref _ic2625[593]))) + (ToNum(GetC(m_2624, "c", ref _ic2625[594])) * ToNum(GetC(_self2617, "y", ref _ic2625[595])))))), GetC(m_2624, "e", ref _ic2625[596])), Add(((V)(((ToNum(GetC(m_2624, "b", ref _ic2625[597])) * ToNum(GetC(_self2617, "x", ref _ic2625[598]))) + (ToNum(GetC(m_2624, "d", ref _ic2625[599])) * ToNum(GetC(_self2617, "y", ref _ic2625[600])))))), GetC(m_2624, "f", ref _ic2625[601])));
return default;
}, 1, "", false), ref _ic1431[603]);
SetC(GetC(Element_23, "prototype", ref _ic1431[610]), "getCTM", Fn((V _self2626, int _argc2627, V _a2629, V _a2630, V _a2631, V _a2632, V[] _rest2628) => {
MC[] _mc2639 = _mc;
IC[] _ic2636 = _ic;
V m_2633 = default;
V e_2634 = default;
V t_2635 = default;
if (!SEq(GetC(_self2626, "namespaceURI", ref _ic2636[604]), SVG_NS_9)) {
return V.Null;
}
if (SEqS(GetC(_self2626, "localName", ref _ic2636[605]), "svg")) {
return New(Mat_74, ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)));
}
m_2633 = V.Null;
e_2634 = _self2626;
while (Truthy(((e_2634 is var _t2637 && !Truthy(_t2637) ? _t2637 : (SEqN(GetC(e_2634, "nodeType", ref _ic2636[606]), 1D) ? V.True : V.False)) is var _t2638 && !Truthy(_t2638) ? _t2638 : (!SEqS(GetC(e_2634, "localName", ref _ic2636[607]), "svg") ? V.True : V.False)))) {
t_2635 = Call(parseTransform_64, V.Undef, InvokeC(e_2634, "getAttribute", ref _mc2639[272], ((V)("transform"))));
if (Truthy(t_2635)) {
m_2633 = Call(mul_63, V.Undef, t_2635, m_2633);
}
e_2634 = GetC(e_2634, "parentNode", ref _ic2636[608]);
}
if ((!(Truthy(e_2634)) || !SEqN(GetC(e_2634, "nodeType", ref _ic2636[609]), 1D))) {
return V.Null;
}
m_2633 = (m_2633 is var _t2640 && Truthy(_t2640) ? _t2640 : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D))));
return New(Mat_74, GetI(m_2633, 0), GetI(m_2633, 1), GetI(m_2633, 2), GetI(m_2633, 3), GetI(m_2633, 4), GetI(m_2633, 5));
return default;
}, 0, "", false), ref _ic1431[611]);
SetC(GetC(Element_23, "prototype", ref _ic1431[614]), "getScreenCTM", GetC(GetC(Element_23, "prototype", ref _ic1431[612]), "getCTM", ref _ic1431[613]), ref _ic1431[615]);
hostRect_76 = GetC(GetC(Element_23, "prototype", ref _ic1431[616]), "getBoundingClientRect", ref _ic1431[617]);
SetC(GetC(Element_23, "prototype", ref _ic1431[637]), "getBoundingClientRect", Fn((V _self2641, int _argc2642, V _a2644, V _a2645, V _a2646, V _a2647, V[] _rest2643) => {
MC[] _mc2652 = _mc;
IC[] _ic2651 = _ic;
V m_2648 = default;
V b_2649 = default;
V r_2650 = default;
if (((SEq(GetC(_self2641, "namespaceURI", ref _ic2651[618]), SVG_NS_9) && !SEqS(GetC(_self2641, "localName", ref _ic2651[619]), "svg")) && !(Truthy(GetC(_self2641, "__rect", ref _ic2651[620]))))) {
m_2648 = InvokeC(_self2641, "getCTM", ref _mc2652[273]);
if (Truthy(m_2648)) {
b_2649 = Call(boxOf_62, V.Undef, _self2641);
r_2650 = (Truthy(b_2649) ? Call(mapRect_48, V.Undef, Arr(GetC(m_2648, "a", ref _ic2651[621]), GetC(m_2648, "b", ref _ic2651[622]), GetC(m_2648, "c", ref _ic2651[623]), GetC(m_2648, "d", ref _ic2651[624]), GetC(m_2648, "e", ref _ic2651[625]), GetC(m_2648, "f", ref _ic2651[626])), b_2649) : Lit(ref _sh[72], _ln[72], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[73], _ln[73], GetC(r_2650, "x", ref _ic2651[627]), GetC(r_2650, "y", ref _ic2651[628]), GetC(r_2650, "x", ref _ic2651[629]), GetC(r_2650, "y", ref _ic2651[630]), GetC(r_2650, "w", ref _ic2651[631]), GetC(r_2650, "h", ref _ic2651[632]), Add(GetC(r_2650, "x", ref _ic2651[633]), GetC(r_2650, "w", ref _ic2651[634])), Add(GetC(r_2650, "y", ref _ic2651[635]), GetC(r_2650, "h", ref _ic2651[636])));
}
}
return InvokeC(hostRect_76, "call", ref _mc2652[274], _self2641);
return default;
}, 0, "", false), ref _ic1431[638]);
GEO_ATTRS_77 = Lit(ref _sh[74], _ln[74], Arr(((V)("x")), ((V)("y")), ((V)("width")), ((V)("height")), ((V)("rx")), ((V)("ry"))), Arr(((V)("cx")), ((V)("cy")), ((V)("r"))), Arr(((V)("cx")), ((V)("cy")), ((V)("rx")), ((V)("ry"))), Arr(((V)("x1")), ((V)("y1")), ((V)("x2")), ((V)("y2"))), Arr(((V)("points"))), Arr(((V)("points"))));
SetC(GetC(Element_23, "prototype", ref _ic1431[640]), "getTotalLength", Fn((V _self2653, int _argc2654, V _a2656, V _a2657, V _a2658, V _a2659, V[] _rest2655) => {
IC[] _ic2661 = _ic;
V g_2660 = default;
g_2660 = Call(geoOf_78, V.Undef, _self2653);
return (Truthy(g_2660) ? GetC(g_2660, "len", ref _ic2661[639]) : ((V)(0D)));
return default;
}, 0, "", false), ref _ic1431[641]);
SetC(GetC(Element_23, "prototype", ref _ic1431[653]), "getPointAtLength", Fn((V _self2662, int _argc2663, V L_2669, V _a2666, V _a2667, V _a2668, V[] _rest2664) => {
IC[] _ic2684 = _ic;
V g_2670 = default;
V left_2671 = default;
V last_2672 = default;
V s_2673 = default;
V p_2674 = default;
V n_2675 = default;
V m_2676 = default;
V j_2677 = default;
V ax_2678 = default;
V ay_2679 = default;
V bx_2680 = default;
V by_2681 = default;
V sl_2682 = default;
V f_2683 = default;
g_2670 = Call(geoOf_78, V.Undef, _self2662);
if ((!(Truthy(g_2670)) || !(Truthy(GetLen(GetC(g_2670, "subs", ref _ic2684[642])))))) {
return New(Pt_75, ((V)(0D)), ((V)(0D)));
}
left_2671 = ((V)(Max(0D, Min(ToNum(GetC(g_2670, "len", ref _ic2684[643])), ToNum((((V)(ToNum(L_2669))) is var _t2685 && Truthy(_t2685) ? _t2685 : ((V)(0D))))))));
last_2672 = V.Null;
{
s_2673 = ((V)(0D));
while (true) {
if (!(Lt(s_2673, GetLen(GetC(g_2670, "subs", ref _ic2684[644]))))) break;
p_2674 = GetC(GetK(GetC(g_2670, "subs", ref _ic2684[645]), s_2673), "p", ref _ic2684[646]);
n_2675 = GetLen(p_2674);
m_2676 = (Truthy(GetC(GetK(GetC(g_2670, "subs", ref _ic2684[647]), s_2673), "closed", ref _ic2684[648])) ? Add(n_2675, ((V)(2D))) : n_2675);
{
j_2677 = ((V)(2D));
while (true) {
if (!(Lt(j_2677, m_2676))) break;
ax_2678 = GetIdx(p_2674, (ToNum(j_2677) - 2D));
ay_2679 = GetIdx(p_2674, (ToNum(j_2677) - 1D));
bx_2680 = GetIdx(p_2674, (ToNum(j_2677) % ToNum(n_2675)));
by_2681 = GetIdx(p_2674, (ToNum(Add(j_2677, ((V)(1D)))) % ToNum(n_2675)));
sl_2682 = ((V)(Hypot((ToNum(bx_2680) - ToNum(ax_2678)), (ToNum(by_2681) - ToNum(ay_2679)))));
if ((Le(left_2671, sl_2682) && GtN(sl_2682, 0D))) {
f_2683 = ((V)((ToNum(left_2671) / ToNum(sl_2682))));
return New(Pt_75, Add(ax_2678, ((V)(((ToNum(bx_2680) - ToNum(ax_2678)) * ToNum(f_2683))))), Add(ay_2679, ((V)(((ToNum(by_2681) - ToNum(ay_2679)) * ToNum(f_2683))))));
}
left_2671 = ((V)((ToNum(left_2671) - ToNum(sl_2682))));
last_2672 = Arr(bx_2680, by_2681);
j_2677 = Add(j_2677, ((V)(2D)));
}
}
PostInc(ref s_2673, 1D);
}
}
return (Truthy(last_2672) ? New(Pt_75, GetI(last_2672, 0), GetI(last_2672, 1)) : New(Pt_75, GetI(GetC(GetI(GetC(g_2670, "subs", ref _ic2684[649]), 0), "p", ref _ic2684[650]), 0), GetI(GetC(GetI(GetC(g_2670, "subs", ref _ic2684[651]), 0), "p", ref _ic2684[652]), 1)));
return default;
}, 1, "", false), ref _ic1431[654]);
SetC(GetC(Element_23, "prototype", ref _ic1431[665]), "isPointInFill", Fn((V _self2688, int _argc2689, V pt_2695, V _a2692, V _a2693, V _a2694, V[] _rest2690) => {
IC[] _ic2708 = _ic;
V g_2696 = default;
V x_2697 = default;
V y_2698 = default;
V w_2699 = default;
V s_2700 = default;
V p_2701 = default;
V n_2702 = default;
V j_2703 = default;
V x1_2704 = default;
V y1_2705 = default;
V x2_2706 = default;
V y2_2707 = default;
g_2696 = Call(geoOf_78, V.Undef, _self2688);
if ((!(Truthy(g_2696)) || !(Truthy(pt_2695)))) {
return (false ? V.True : V.False);
}
x_2697 = ((V)(ToNum(GetC(pt_2695, "x", ref _ic2708[655]))));
y_2698 = ((V)(ToNum(GetC(pt_2695, "y", ref _ic2708[656]))));
if (!((((Ge(x_2697, GetC(g_2696, "x0", ref _ic2708[657])) && Le(x_2697, GetC(g_2696, "x1", ref _ic2708[658]))) && Ge(y_2698, GetC(g_2696, "y0", ref _ic2708[659]))) && Le(y_2698, GetC(g_2696, "y1", ref _ic2708[660]))))) {
return (false ? V.True : V.False);
}
w_2699 = ((V)(0D));
{
s_2700 = ((V)(0D));
while (true) {
if (!(Lt(s_2700, GetLen(GetC(g_2696, "subs", ref _ic2708[661]))))) break;
p_2701 = GetC(GetK(GetC(g_2696, "subs", ref _ic2708[662]), s_2700), "p", ref _ic2708[663]);
n_2702 = GetLen(p_2701);
if (LtN(n_2702, 6D)) {
goto _cont2709;
}
{
j_2703 = ((V)(0D));
while (true) {
if (!(Lt(j_2703, n_2702))) break;
x1_2704 = GetK(p_2701, j_2703);
y1_2705 = GetK(p_2701, Add(j_2703, ((V)(1D))));
x2_2706 = GetIdx(p_2701, (ToNum(Add(j_2703, ((V)(2D)))) % ToNum(n_2702)));
y2_2707 = GetIdx(p_2701, (ToNum(Add(j_2703, ((V)(3D)))) % ToNum(n_2702)));
if (Le(y1_2705, y_2698)) {
if ((Gt(y2_2707, y_2698) && ((((ToNum(x2_2706) - ToNum(x1_2704)) * (ToNum(y_2698) - ToNum(y1_2705))) - ((ToNum(x_2697) - ToNum(x1_2704)) * (ToNum(y2_2707) - ToNum(y1_2705)))) > 0D))) {
PostInc(ref w_2699, 1D);
}
} else {
if ((Le(y2_2707, y_2698) && ((((ToNum(x2_2706) - ToNum(x1_2704)) * (ToNum(y_2698) - ToNum(y1_2705))) - ((ToNum(x_2697) - ToNum(x1_2704)) * (ToNum(y2_2707) - ToNum(y1_2705)))) < 0D))) {
PostInc(ref w_2699, -1D);
}
}
j_2703 = Add(j_2703, ((V)(2D)));
}
}
_cont2709: ;
PostInc(ref s_2700, 1D);
}
}
return ((Truthy(GetC(g_2696, "rule", ref _ic2708[664])) ? ((System.Math.Abs(ToNum(w_2699)) % 2D) == 1D) : !SEqN(w_2699, 0D)) ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1431[666]);
SetC(GetC(Element_23, "prototype", ref _ic1431[667]), "isPointInStroke", Fn((V _self2711, int _argc2712, V _a2714, V _a2715, V _a2716, V _a2717, V[] _rest2713) => {
return (false ? V.True : V.False);
return default;
}, 0, "", false), ref _ic1431[668]);
CANVASES_82 = NewObj(0).V;
SetC(GetC(Ctx2D_83, "prototype", ref _ic1431[670]), "createImageData", Fn((V _self2718, int _argc2719, V w_2725, V h_2726, V _a2723, V _a2724, V[] _rest2720) => {
IC[] _ic2727 = _ic;
return Lit(ref _sh[75], _ln[75], w_2725, h_2726, New(GV("Uint8ClampedArray", ref _ic2727[669]), ((V)(((ToNum(w_2725) * ToNum(h_2726)) * 4D)))));
return default;
}, 2, "", false), ref _ic1431[671]);
SetC(GetC(Ctx2D_83, "prototype", ref _ic1431[677]), "putImageData", Fn((V _self2728, int _argc2729, V im_2735, V _a2732, V _a2733, V _a2734, V[] _rest2730) => {
IC[] _ic2736 = _ic;
SetC(GetC(_self2728, "canvas", ref _ic2736[675]), "_pixels", Lit(ref _sh[76], _ln[76], GetC(im_2735, "width", ref _ic2736[672]), GetC(im_2735, "height", ref _ic2736[673]), GetC(im_2735, "data", ref _ic2736[674])), ref _ic2736[676]);
return default;
}, 1, "", false), ref _ic1431[678]);
SetC(GetC(Ctx2D_83, "prototype", ref _ic1431[684]), "getImageData", Fn((V _self2737, int _argc2738, V x_2744, V y_2745, V w_2746, V h_2747, V[] _rest2739) => {
MC[] _mc2750 = _mc;
IC[] _ic2749 = _ic;
V p_2748 = default;
p_2748 = GetC(GetC(_self2737, "canvas", ref _ic2749[679]), "_pixels", ref _ic2749[680]);
return (Truthy(p_2748) ? Lit(ref _sh[77], _ln[77], GetC(p_2748, "width", ref _ic2749[681]), GetC(p_2748, "height", ref _ic2749[682]), GetC(p_2748, "data", ref _ic2749[683])) : InvokeC(_self2737, "createImageData", ref _mc2750[275], w_2746, h_2747));
return default;
}, 4, "", false), ref _ic1431[685]);
SetC(GetC(Ctx2D_83, "prototype", ref _ic1431[686]), "createPattern", Fn((V _self2751, int _argc2752, V src_2758, V rep_2759, V _a2756, V _a2757, V[] _rest2753) => {
return Lit(ref _sh[78], _ln[78], src_2758, rep_2759);
return default;
}, 2, "", false), ref _ic1431[687]);
SetC(GetC(Ctx2D_83, "prototype", ref _ic1431[695]), "fillRect", Fn((V _self2760, int _argc2761, V x_2767, V y_2768, V w_2769, V h_2770, V[] _rest2762) => {
IC[] _ic2771 = _ic;
if (Truthy((GetC(_self2760, "fillStyle", ref _ic2771[688]) is var _t2772 && !Truthy(_t2772) ? _t2772 : GetC(GetC(_self2760, "fillStyle", ref _ic2771[689]), "pattern", ref _ic2771[690])))) {
SetC(GetC(_self2760, "canvas", ref _ic2771[693]), "_tiled", Lit(ref _sh[79], _ln[79], GetC(GetC(_self2760, "fillStyle", ref _ic2771[691]), "pattern", ref _ic2771[692]), w_2769, h_2770), ref _ic2771[694]);
}
return default;
}, 4, "", false), ref _ic1431[696]);
InvokeC(Arr(((V)("clearRect")), ((V)("save")), ((V)("restore")), ((V)("translate")), ((V)("scale")), ((V)("rotate")), ((V)("beginPath")), ((V)("closePath")), ((V)("moveTo")), ((V)("lineTo")), ((V)("arc")), ((V)("fill")), ((V)("stroke")), ((V)("drawImage")), ((V)("setTransform"))), "forEach", ref _mc2550[276], Fn((V _self2773, int _argc2774, V k_2780, V _a2777, V _a2778, V _a2779, V[] _rest2775) => {
IC[] _ic2788 = _ic;
SetK(GetC(Ctx2D_83, "prototype", ref _ic2788[697]), k_2780, Fn((V _self2781, int _argc2782, V _a2784, V _a2785, V _a2786, V _a2787, V[] _rest2783) => {

return default;
}, 0, "", false));
return default;
}, 1, "", false));
SetC(root_8, "RigDomShim", Lit(ref _sh[80], _ln[80], install_84), ref _ic1431[698]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
