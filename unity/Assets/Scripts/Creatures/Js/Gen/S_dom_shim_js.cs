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
_ic = NewIC(689);
_mc = NewMC(266);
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
MC[] _mc2490 = _mc;
IC[] _ic1389 = _ic;
V SVG_NS_9 = default;
V Node_10 = default;
V Text_11 = default;
V Fragment_12 = default;
V camel_13 = default;
V kebab_14 = default;
V Style_15 = default;
V ClassList_16 = default;
V NEXT_ID_17 = default;
V Element_18 = default;
V walk_19 = default;
V SEL_CACHE_20 = default;
V parseSelectors_21 = default;
V splitTop_22 = default;
V compound_23 = default;
V matchCompound_24 = default;
V matchSteps_25 = default;
V matchesList_26 = default;
V VOID_HTML_27 = default;
V ENT_28 = default;
V unescape_29 = default;
V parseInto_30 = default;
V escAttr_31 = default;
V escText_32 = default;
V serialize_33 = default;
V F_34 = default;
V SVGRect_35 = default;
V bbox_36 = default;
V rect_37 = default;
V F32_38 = default;
V U32_39 = default;
V nextUp_40 = default;
V fromBounds_41 = default;
V unite_42 = default;
V mapRect_43 = default;
V validUnitDivide_44 = default;
V unitQuadRoots_45 = default;
V cubicExtremaT_46 = default;
V evalCubic_47 = default;
V SINZ_48 = default;
V COSZ_49 = default;
V PIF_50 = default;
V DEG_51 = default;
V rotM_52 = default;
V arcToConics_53 = default;
V conicExtremaT_54 = default;
V evalConic_55 = default;
V pathTight_56 = default;
V boxOf_57 = default;
V mul_58 = default;
V parseTransform_59 = default;
V CS_INH_60 = default;
V CS_DEF_61 = default;
V CS_PAINT_62 = default;
V CS_NUM_63 = default;
V NAMED_64 = default;
V specified_65 = default;
V cssColor_66 = default;
V computed_67 = default;
V CStyle_68 = default;
V Mat_69 = default;
V Pt_70 = default;
V hostRect_71 = default;
V GEO_ATTRS_72 = default;
V geoOf_73 = default;
V shapeSubs_74 = default;
V pathSubs_75 = default;
V arcFlat_76 = default;
V CANVASES_77 = default;
V Ctx2D_78 = default;
V install_79 = default;
Node_10 = Fn((V _self80, int _argc81, V _a83, V _a84, V _a85, V _a86, V[] _rest82) => {
IC[] _ic87 = _ic;
SetC(_self80, "parentNode", V.Null, ref _ic87[0]);
SetC(_self80, "childNodes", Arr(), ref _ic87[1]);
return default;
}, 0, "Node", false);
Text_11 = Fn((V _self88, int _argc89, V t_95, V _a92, V _a93, V _a94, V[] _rest90) => {
MC[] _mc96 = _mc;
IC[] _ic97 = _ic;
InvokeC(Node_10, "call", ref _mc96[0], _self88);
SetC(_self88, "nodeType", ((V)(3D)), ref _ic97[2]);
SetC(_self88, "data", ((V)(ToStrS(t_95))), ref _ic97[3]);
return default;
}, 1, "Text", false);
Fragment_12 = Fn((V _self98, int _argc99, V _a101, V _a102, V _a103, V _a104, V[] _rest100) => {
MC[] _mc105 = _mc;
IC[] _ic106 = _ic;
InvokeC(Node_10, "call", ref _mc105[1], _self98);
SetC(_self98, "nodeType", ((V)(11D)), ref _ic106[4]);
return default;
}, 0, "Fragment", false);
Style_15 = Fn((V _self107, int _argc108, V _a110, V _a111, V _a112, V _a113, V[] _rest109) => {

return default;
}, 0, "Style", false);
ClassList_16 = Fn((V _self114, int _argc115, V el_121, V _a118, V _a119, V _a120, V[] _rest116) => {
IC[] _ic122 = _ic;
SetC(_self114, "el", el_121, ref _ic122[5]);
return default;
}, 1, "ClassList", false);
Element_18 = Fn((V _self123, int _argc124, V tag_130, V ns_131, V _a128, V _a129, V[] _rest125) => {
MC[] _mc132 = _mc;
IC[] _ic133 = _ic;
InvokeC(Node_10, "call", ref _mc132[2], _self123);
SetC(_self123, "nodeType", ((V)(1D)), ref _ic133[6]);
SetC(_self123, "namespaceURI", (ns_131 is var _t134 && Truthy(_t134) ? _t134 : SVG_NS_9), ref _ic133[7]);
SetC(_self123, "localName", (SEq(GetC(_self123, "namespaceURI", ref _ic133[8]), SVG_NS_9) ? tag_130 : InvokeC(((V)(ToStrS(tag_130))), "toLowerCase", ref _mc132[3])), ref _ic133[9]);
SetC(_self123, "tagName", SetC(_self123, "nodeName", (SEq(GetC(_self123, "namespaceURI", ref _ic133[11]), SVG_NS_9) ? tag_130 : InvokeC(GetC(_self123, "localName", ref _ic133[10]), "toUpperCase", ref _mc132[4])), ref _ic133[12]), ref _ic133[13]);
SetC(_self123, "_attrs", Arr(), ref _ic133[14]);
SetC(_self123, "style", New(Style_15), ref _ic133[15]);
SetC(_self123, "_listeners", NewObj(0).V, ref _ic133[16]);
SetC(_self123, "__id", ((V)(PostInc(ref NEXT_ID_17, 1D))), ref _ic133[17]);
return default;
}, 2, "Element", false);
walk_19 = Fn((V _self135, int _argc136, V el_142, V fn_143, V _a140, V _a141, V[] _rest137) => {
IC[] _ic147 = _ic;
V i_144 = default;
V c_145 = default;
{
i_144 = ((V)(0D));
while (true) {
if (!(Lt(i_144, GetLen(GetC(el_142, "childNodes", ref _ic147[18]))))) break;
c_145 = GetK(GetC(el_142, "childNodes", ref _ic147[19]), i_144);
if (SEqN(GetC(c_145, "nodeType", ref _ic147[20]), 1D)) {
Call(fn_143, V.Undef, c_145);
Call(walk_19, V.Undef, c_145, fn_143);
}
PostInc(ref i_144, 1D);
}
}
return default;
}, 2, "walk", false);
parseSelectors_21 = Fn((V _self148, int _argc149, V sel_155, V _a152, V _a153, V _a154, V[] _rest150) => {
MC[] _mc170 = _mc;
V list_156 = default;
if (Truthy(GetK(SEL_CACHE_20, sel_155))) {
return GetK(SEL_CACHE_20, sel_155);
}
list_156 = InvokeC(Call(splitTop_22, V.Undef, sel_155, ((V)(","))), "map", ref _mc170[8], Fn((V _self157, int _argc158, V one_164, V _a161, V _a162, V _a163, V[] _rest159) => {
MC[] _mc169 = _mc;
V steps_165 = default;
V comb_166 = default;
V re_167 = default;
V m_168 = default;
steps_165 = Arr();
comb_166 = ((V)(" "));
re_167 = NewRegExp(RX0, "\\s*(>)\\s*|\\s+|([^\\s>]+)", "g");
one_164 = InvokeC(one_164, "trim", ref _mc169[5]);
while (Truthy((m_168 = InvokeC(re_167, "exec", ref _mc169[6], one_164)))) {
if (Truthy(GetI(m_168, 1))) {
comb_166 = ((V)(">"));
continue;
}
if (!(Truthy(GetI(m_168, 2)))) {
if (Truthy(GetLen(steps_165))) {
comb_166 = ((V)((SEqS(comb_166, ">") ? ">" : " ")));
}
continue;
}
PushC(steps_165, ref _mc169[7], Lit(ref _sh[0], _ln[0], (Truthy(GetLen(steps_165)) ? comb_166 : V.Null), Call(compound_23, V.Undef, GetI(m_168, 2))));
comb_166 = ((V)(" "));
}
return steps_165;
return default;
}, 1, "", false));
return SetK(SEL_CACHE_20, sel_155, list_156);
return default;
}, 1, "parseSelectors", false);
splitTop_22 = Fn((V _self171, int _argc172, V s_178, V ch_179, V _a176, V _a177, V[] _rest173) => {
MC[] _mc187 = _mc;
V @out_180 = default;
V d_181 = default;
V q_182 = default;
V cur_183 = default;
V i_184 = default;
V c_185 = default;
@out_180 = Arr();
d_181 = ((V)(0D));
q_182 = V.Null;
cur_183 = ((V)(""));
{
i_184 = ((V)(0D));
while (true) {
if (!(Lt(i_184, GetLen(s_178)))) break;
c_185 = GetK(s_178, i_184);
if (Truthy(q_182)) {
if (SEq(c_185, q_182)) {
q_182 = V.Null;
}
} else {
if ((SEqS(c_185, "\"") || SEqS(c_185, "'"))) {
q_182 = c_185;
} else {
if (SEqS(c_185, "[")) {
PostInc(ref d_181, 1D);
} else {
if (SEqS(c_185, "]")) {
PostInc(ref d_181, -1D);
} else {
if ((SEq(c_185, ch_179) && !(Truthy(d_181)))) {
PushC(@out_180, ref _mc187[9], cur_183);
cur_183 = ((V)(""));
goto _cont186;
}
}
}
}
}
cur_183 = Add(cur_183, c_185);
_cont186: ;
PostInc(ref i_184, 1D);
}
}
PushC(@out_180, ref _mc187[10], cur_183);
return @out_180;
return default;
}, 2, "splitTop", false);
compound_23 = Fn((V _self188, int _argc189, V s_195, V _a192, V _a193, V _a194, V[] _rest190) => {
MC[] _mc199 = _mc;
IC[] _ic200 = _ic;
V p_196 = default;
V re_197 = default;
V m_198 = default;
p_196 = Lit(ref _sh[1], _ln[1], V.Null, V.Null, Arr(), Arr());
re_197 = NewRegExp(RX1, "([a-zA-Z][\\w-]*)|#([\\w-]+)|\\.([\\w-]+)|\\[\\s*([\\w:-]+)\\s*(?:([\\^$*~|]?=)\\s*(?:\"([^\"]*)\"|'([^']*)'|([^\\]\\s]*)))?\\s*\\]|(\\*)", "g");
while (Truthy((m_198 = InvokeC(re_197, "exec", ref _mc199[11], s_195)))) {
if (Truthy(GetI(m_198, 1))) {
SetC(p_196, "tag", InvokeC(GetI(m_198, 1), "toLowerCase", ref _mc199[12]), ref _ic200[21]);
} else {
if (Truthy(GetI(m_198, 2))) {
SetC(p_196, "id", GetI(m_198, 2), ref _ic200[22]);
} else {
if (Truthy(GetI(m_198, 3))) {
PushC(GetC(p_196, "cls", ref _ic200[23]), ref _mc199[13], GetI(m_198, 3));
} else {
if (Truthy(GetI(m_198, 4))) {
PushC(GetC(p_196, "attrs", ref _ic200[24]), ref _mc199[14], Lit(ref _sh[2], _ln[2], GetI(m_198, 4), (GetI(m_198, 5) is var _t201 && Truthy(_t201) ? _t201 : V.Null), (!GetI(m_198, 6).IsNullish ? GetI(m_198, 6) : (!GetI(m_198, 7).IsNullish ? GetI(m_198, 7) : GetI(m_198, 8)))));
}
}
}
}
}
return p_196;
return default;
}, 1, "compound", false);
matchCompound_24 = Fn((V _self202, int _argc203, V e_209, V p_210, V _a207, V _a208, V[] _rest204) => {
MC[] _mc217 = _mc;
IC[] _ic216 = _ic;
V c_211 = default;
V i_212 = default;
V j_213 = default;
V a_214 = default;
V v_215 = default;
if (Truthy((GetC(p_210, "tag", ref _ic216[25]) is var _t218 && !Truthy(_t218) ? _t218 : (!SEq(InvokeC(GetC(e_209, "localName", ref _ic216[26]), "toLowerCase", ref _mc217[15]), GetC(p_210, "tag", ref _ic216[27])) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
if (Truthy((GetC(p_210, "id", ref _ic216[28]) is var _t219 && !Truthy(_t219) ? _t219 : (!SEq(InvokeC(e_209, "getAttribute", ref _mc217[16], ((V)("id"))), GetC(p_210, "id", ref _ic216[29])) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
if (Truthy(GetLen(GetC(p_210, "cls", ref _ic216[30])))) {
c_211 = InvokeC((InvokeC(e_209, "getAttribute", ref _mc217[17], ((V)("class"))) is var _t220 && Truthy(_t220) ? _t220 : ((V)(""))), "split", ref _mc217[18], NewRegExp(RX2, "\\s+", ""));
{
i_212 = ((V)(0D));
while (true) {
if (!(Lt(i_212, GetLen(GetC(p_210, "cls", ref _ic216[31]))))) break;
if (LtN(InvokeC(c_211, "indexOf", ref _mc217[19], GetK(GetC(p_210, "cls", ref _ic216[32]), i_212)), 0D)) {
return (false ? V.True : V.False);
}
PostInc(ref i_212, 1D);
}
}
}
{
j_213 = ((V)(0D));
while (true) {
if (!(Lt(j_213, GetLen(GetC(p_210, "attrs", ref _ic216[33]))))) break;
a_214 = GetK(GetC(p_210, "attrs", ref _ic216[34]), j_213);
v_215 = InvokeC(e_209, "getAttribute", ref _mc217[20], GetC(a_214, "name", ref _ic216[35]));
if (SEq(v_215, V.Null)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_214, "op", ref _ic216[36])))) {
goto _cont222;
}
if ((SEqS(GetC(a_214, "op", ref _ic216[37]), "=") && !SEq(v_215, GetC(a_214, "val", ref _ic216[38])))) {
return (false ? V.True : V.False);
}
if ((SEqS(GetC(a_214, "op", ref _ic216[39]), "^=") && !SEqN(InvokeC(v_215, "indexOf", ref _mc217[21], GetC(a_214, "val", ref _ic216[40])), 0D))) {
return (false ? V.True : V.False);
}
if ((SEqS(GetC(a_214, "op", ref _ic216[41]), "$=") && !SEq(InvokeC(v_215, "slice", ref _mc217[22], ((V)((-ToNum(GetLen(GetC(a_214, "val", ref _ic216[42]))))))), GetC(a_214, "val", ref _ic216[43])))) {
return (false ? V.True : V.False);
}
if ((SEqS(GetC(a_214, "op", ref _ic216[44]), "*=") && LtN(InvokeC(v_215, "indexOf", ref _mc217[23], GetC(a_214, "val", ref _ic216[45])), 0D))) {
return (false ? V.True : V.False);
}
if ((SEqS(GetC(a_214, "op", ref _ic216[46]), "~=") && LtN(InvokeC(InvokeC(v_215, "split", ref _mc217[24], NewRegExp(RX2, "\\s+", "")), "indexOf", ref _mc217[25], GetC(a_214, "val", ref _ic216[47])), 0D))) {
return (false ? V.True : V.False);
}
_cont222: ;
PostInc(ref j_213, 1D);
}
}
return (true ? V.True : V.False);
return default;
}, 2, "matchCompound", false);
matchSteps_25 = Fn((V _self223, int _argc224, V e_230, V steps_231, V k_232, V _a229, V[] _rest225) => {
IC[] _ic235 = _ic;
V comb_233 = default;
V p_234 = default;
if (!(Truthy(Call(matchCompound_24, V.Undef, e_230, GetC(GetK(steps_231, k_232), "parts", ref _ic235[48]))))) {
return (false ? V.True : V.False);
}
if (SEqN(k_232, 0D)) {
return (true ? V.True : V.False);
}
comb_233 = GetC(GetK(steps_231, k_232), "comb", ref _ic235[49]);
p_234 = GetC(e_230, "parentNode", ref _ic235[50]);
if (SEqS(comb_233, ">")) {
return (((!(!(Truthy(p_234))) && SEqN(GetC(p_234, "nodeType", ref _ic235[51]), 1D)) ? V.True : V.False) is var _t236 && !Truthy(_t236) ? _t236 : Call(matchSteps_25, V.Undef, p_234, steps_231, ((V)((ToNum(k_232) - 1D)))));
}
while (Truthy((p_234 is var _t237 && !Truthy(_t237) ? _t237 : (SEqN(GetC(p_234, "nodeType", ref _ic235[52]), 1D) ? V.True : V.False)))) {
if (Truthy(Call(matchSteps_25, V.Undef, p_234, steps_231, ((V)((ToNum(k_232) - 1D)))))) {
return (true ? V.True : V.False);
}
p_234 = GetC(p_234, "parentNode", ref _ic235[53]);
}
return (false ? V.True : V.False);
return default;
}, 3, "matchSteps", false);
matchesList_26 = Fn((V _self238, int _argc239, V e_245, V list_246, V _a243, V _a244, V[] _rest240) => {
V i_247 = default;
{
i_247 = ((V)(0D));
while (true) {
if (!(Lt(i_247, GetLen(list_246)))) break;
if (Truthy(Call(matchSteps_25, V.Undef, e_245, GetK(list_246, i_247), ((V)((ToNum(GetLen(GetK(list_246, i_247))) - 1D)))))) {
return (true ? V.True : V.False);
}
PostInc(ref i_247, 1D);
}
}
return (false ? V.True : V.False);
return default;
}, 2, "matchesList", false);
parseInto_30 = Fn(Dom.ParseIntoFn, 3, "parseInto", false);
serialize_33 = Fn(Dom.SerializeFn, 1, "serialize", false);
SVGRect_35 = Fn((V _self249, int _argc250, V x_256, V y_257, V w_258, V h_259, V[] _rest251) => {
IC[] _ic260 = _ic;
SetC(_self249, "_r", Arr(x_256, y_257, w_258, h_259), ref _ic260[54]);
return default;
}, 4, "SVGRect", false);
bbox_36 = Fn((V _self261, int _argc262, V el_268, V _a265, V _a266, V _a267, V[] _rest263) => {
IC[] _ic271 = _ic;
V r_269 = default;
V o_270 = default;
r_269 = Call(boxOf_57, V.Undef, el_268);
o_270 = Object_create(GetC(SVGRect_35, "prototype", ref _ic271[55]));
Object_defineProperty(o_270, ((V)("_r")), Lit(ref _sh[3], _ln[3], (Truthy(r_269) ? Arr(GetC(r_269, "x", ref _ic271[56]), GetC(r_269, "y", ref _ic271[57]), GetC(r_269, "w", ref _ic271[58]), GetC(r_269, "h", ref _ic271[59])) : Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), (true ? V.True : V.False), (false ? V.True : V.False)));
return o_270;
return default;
}, 1, "bbox", false);
rect_37 = Fn((V _self272, int _argc273, V x_279, V y_280, V w_281, V h_282, V[] _rest274) => {
return Lit(ref _sh[4], _ln[4], Call(F_34, V.Undef, x_279), Call(F_34, V.Undef, y_280), Call(F_34, V.Undef, w_281), Call(F_34, V.Undef, h_282));
return default;
}, 4, "rect", false);
nextUp_40 = Fn((V _self283, int _argc284, V v_290, V _a287, V _a288, V _a289, V[] _rest285) => {
if ((!SEq(v_290, v_290) || SEqN(v_290, double.PositiveInfinity))) {
return v_290;
}
if (SEqN(v_290, 0D)) {
return Call(F_34, V.Undef, ((V)(1.401298464324817e-45)));
}
SetIdx(F32_38, 0D, v_290);
OpSetK(U32_39, ((V)(0D)), 0, ((V)((GtN(v_290, 0D) ? 1D : (-1D)))));
return GetI(F32_38, 0);
return default;
}, 1, "nextUp", false);
fromBounds_41 = Fn((V _self291, int _argc292, V l_298, V t_299, V r_300, V b_301, V[] _rest293) => {
V w_302 = default;
V h_303 = default;
w_302 = Call(F_34, V.Undef, ((V)((ToNum(r_300) - ToNum(l_298)))));
h_303 = Call(F_34, V.Undef, ((V)((ToNum(b_301) - ToNum(t_299)))));
if (Lt(Call(F_34, V.Undef, Add(l_298, w_302)), r_300)) {
w_302 = Call(nextUp_40, V.Undef, w_302);
}
if (Lt(Call(F_34, V.Undef, Add(t_299, h_303)), b_301)) {
h_303 = Call(nextUp_40, V.Undef, h_303);
}
return Lit(ref _sh[5], _ln[5], l_298, t_299, w_302, h_303);
return default;
}, 4, "fromBounds", false);
unite_42 = Fn((V _self304, int _argc305, V a_311, V b_312, V _a309, V _a310, V[] _rest306) => {
IC[] _ic317 = _ic;
V x0_313 = default;
V y0_314 = default;
V x1_315 = default;
V y1_316 = default;
if (!(Truthy(a_311))) {
return b_312;
}
if (!(Truthy(b_312))) {
return a_311;
}
x0_313 = ((V)(Min(ToNum(GetC(a_311, "x", ref _ic317[60])), ToNum(GetC(b_312, "x", ref _ic317[61])))));
y0_314 = ((V)(Min(ToNum(GetC(a_311, "y", ref _ic317[62])), ToNum(GetC(b_312, "y", ref _ic317[63])))));
x1_315 = ((V)(Max(ToNum(Call(F_34, V.Undef, Add(GetC(a_311, "x", ref _ic317[64]), GetC(a_311, "w", ref _ic317[65])))), ToNum(Call(F_34, V.Undef, Add(GetC(b_312, "x", ref _ic317[66]), GetC(b_312, "w", ref _ic317[67])))))));
y1_316 = ((V)(Max(ToNum(Call(F_34, V.Undef, Add(GetC(a_311, "y", ref _ic317[68]), GetC(a_311, "h", ref _ic317[69])))), ToNum(Call(F_34, V.Undef, Add(GetC(b_312, "y", ref _ic317[70]), GetC(b_312, "h", ref _ic317[71])))))));
return Call(fromBounds_41, V.Undef, x0_313, y0_314, x1_315, y1_316);
return default;
}, 2, "unite", false);
mapRect_43 = Fn((V _self318, int _argc319, V m_325, V r_326, V _a323, V _a324, V[] _rest320) => {
MC[] _mc337 = _mc;
IC[] _ic335 = _ic;
V xs_327 = default;
V ys_328 = default;
V pts_329 = default;
V i_330 = default;
V x0_331 = default;
V y0_332 = default;
V x1_333 = default;
V y1_334 = default;
if (!(Truthy(m_325))) {
return r_326;
}
xs_327 = Arr();
ys_328 = Arr();
pts_329 = Arr(Arr(GetC(r_326, "x", ref _ic335[72]), GetC(r_326, "y", ref _ic335[73])), Arr(Call(F_34, V.Undef, Add(GetC(r_326, "x", ref _ic335[74]), GetC(r_326, "w", ref _ic335[75]))), GetC(r_326, "y", ref _ic335[76])), Arr(Call(F_34, V.Undef, Add(GetC(r_326, "x", ref _ic335[77]), GetC(r_326, "w", ref _ic335[78]))), Call(F_34, V.Undef, Add(GetC(r_326, "y", ref _ic335[79]), GetC(r_326, "h", ref _ic335[80])))), Arr(GetC(r_326, "x", ref _ic335[81]), Call(F_34, V.Undef, Add(GetC(r_326, "y", ref _ic335[82]), GetC(r_326, "h", ref _ic335[83])))));
{
i_330 = ((V)(0D));
while (true) {
if (!(LtN(i_330, 4D))) break;
PushC(xs_327, ref _mc337[26], Call(F_34, V.Undef, Add(((V)(((ToNum(GetI(m_325, 0)) * ToNum(GetI(GetK(pts_329, i_330), 0))) + (ToNum(GetI(m_325, 2)) * ToNum(GetI(GetK(pts_329, i_330), 1)))))), GetI(m_325, 4))));
PushC(ys_328, ref _mc337[27], Call(F_34, V.Undef, Add(((V)(((ToNum(GetI(m_325, 1)) * ToNum(GetI(GetK(pts_329, i_330), 0))) + (ToNum(GetI(m_325, 3)) * ToNum(GetI(GetK(pts_329, i_330), 1)))))), GetI(m_325, 5))));
PostInc(ref i_330, 1D);
}
}
x0_331 = InvokeC(GetC(GV("Math", ref _ic335[84]), "min", ref _ic335[85]), "apply", ref _mc337[28], V.Null, xs_327);
y0_332 = InvokeC(GetC(GV("Math", ref _ic335[86]), "min", ref _ic335[87]), "apply", ref _mc337[29], V.Null, ys_328);
x1_333 = InvokeC(GetC(GV("Math", ref _ic335[88]), "max", ref _ic335[89]), "apply", ref _mc337[30], V.Null, xs_327);
y1_334 = InvokeC(GetC(GV("Math", ref _ic335[90]), "max", ref _ic335[91]), "apply", ref _mc337[31], V.Null, ys_328);
return Call(fromBounds_41, V.Undef, x0_331, y0_332, x1_333, y1_334);
return default;
}, 2, "mapRect", false);
validUnitDivide_44 = Fn((V _self338, int _argc339, V n_345, V d_346, V _a343, V _a344, V[] _rest340) => {
V r_347 = default;
if (LtN(n_345, 0D)) {
n_345 = ((V)((-ToNum(n_345))));
d_346 = ((V)((-ToNum(d_346))));
}
if (((SEqN(d_346, 0D) || SEqN(n_345, 0D)) || Ge(n_345, d_346))) {
return V.Null;
}
r_347 = Call(F_34, V.Undef, ((V)((ToNum(n_345) / ToNum(d_346)))));
return ((!SEq(r_347, r_347) || SEqN(r_347, 0D)) ? V.Null : r_347);
return default;
}, 2, "validUnitDivide", false);
unitQuadRoots_45 = FnTup((V _self348, int _argc349, V A_355, V B_356, V C_357, V _a354, V[] _rest350) => {
MC[] _mc365 = _mc;
V r0_358 = default;
V dr_359 = default;
V R_360 = default;
V Q_361 = default;
V @out_362 = default;
V a_363 = default;
V b_364 = default;
if (SEqN(A_355, 0D)) {
r0_358 = Call(validUnitDivide_44, V.Undef, ((V)((-ToNum(C_357)))), B_356);
return (SEq(r0_358, V.Null) ? Tup.Of(Arr()) : new Tup(r0_358));
}
dr_359 = ((V)(((ToNum(B_356) * ToNum(B_356)) - ((4D * ToNum(A_355)) * ToNum(C_357)))));
if (LtN(dr_359, 0D)) {
return Tup.Of(Arr());
}
R_360 = Call(F_34, V.Undef, ((V)(System.Math.Sqrt(ToNum(dr_359)))));
if (!(IsFiniteV(R_360))) {
return Tup.Of(Arr());
}
Q_361 = (LtN(B_356, 0D) ? Call(F_34, V.Undef, ((V)((-ToNum(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(B_356) - ToNum(R_360)))))) / 2D))))))))) : Call(F_34, V.Undef, ((V)((-ToNum(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(B_356, R_360))) / 2D))))))))));
@out_362 = Arr();
a_363 = Call(validUnitDivide_44, V.Undef, Q_361, A_355);
b_364 = Call(validUnitDivide_44, V.Undef, C_357, Q_361);
if (!SEq(a_363, V.Null)) {
PushC(@out_362, ref _mc365[32], a_363);
}
if (!SEq(b_364, V.Null)) {
PushC(@out_362, ref _mc365[33], b_364);
}
if (SEqN(GetLen(@out_362), 2D)) {
if (Gt(GetI(@out_362, 0), GetI(@out_362, 1))) {
InvokeC(@out_362, "reverse", ref _mc365[34]);
} else {
if (SEq(GetI(@out_362, 0), GetI(@out_362, 1))) {
InvokeC(@out_362, "pop", ref _mc365[35]);
}
}
}
return Tup.Of(@out_362);
return default;
}, 3, "unitQuadRoots", false);
cubicExtremaT_46 = FnTup((V _self366, int _argc367, V a_373, V b_374, V c_375, V d_376, V[] _rest368) => {
return CallT(unitQuadRoots_45, V.Undef, Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(d_376) - ToNum(a_373))))), Call(F_34, V.Undef, ((V)((3D * ToNum(Call(F_34, V.Undef, ((V)((ToNum(b_374) - ToNum(c_375)))))))))))), Call(F_34, V.Undef, ((V)((2D * ToNum(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(a_373) - ToNum(b_374)))))) - ToNum(b_374))))), c_375))))))), Call(F_34, V.Undef, ((V)((ToNum(b_374) - ToNum(a_373))))));
return default;
}, 4, "cubicExtremaT", false);
evalCubic_47 = Fn((V _self377, int _argc378, V p_384, V t_385, V k_386, V _a383, V[] _rest379) => {
V P0_387 = default;
V P1_388 = default;
V P2_389 = default;
V P3_390 = default;
V A_391 = default;
V B_392 = default;
V C_393 = default;
P0_387 = GetK(GetI(p_384, 0), k_386);
P1_388 = GetK(GetI(p_384, 1), k_386);
P2_389 = GetK(GetI(p_384, 2), k_386);
P3_390 = GetK(GetI(p_384, 3), k_386);
A_391 = Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(P3_390, Call(F_34, V.Undef, ((V)((3D * ToNum(Call(F_34, V.Undef, ((V)((ToNum(P1_388) - ToNum(P2_389))))))))))))) - ToNum(P0_387)))));
B_392 = Call(F_34, V.Undef, ((V)((3D * ToNum(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(P2_389) - ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(P1_388)))))))))), P0_387)))))));
C_393 = Call(F_34, V.Undef, ((V)((3D * ToNum(Call(F_34, V.Undef, ((V)((ToNum(P1_388) - ToNum(P0_387))))))))));
return Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(A_391) * ToNum(t_385))))), B_392))) * ToNum(t_385))))), C_393))) * ToNum(t_385))))), P0_387));
return default;
}, 3, "evalCubic", false);
rotM_52 = FnTup((V _self394, int _argc395, V deg_401, V _a398, V _a399, V _a400, V[] _rest396) => {
V rad_402 = default;
rad_402 = Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, deg_401)) * ToNum(DEG_51)))));
return new Tup(Call(COSZ_49, V.Undef, rad_402), Call(SINZ_48, V.Undef, rad_402));
return default;
}, 1, "rotM", false);
arcToConics_53 = Fn((V _self403, int _argc404, V cur_410, V rx_411, V ry_412, V angle_413, V[] _rest405) => {
MC[] _mc504 = _mc;
V mdx_417 = default;
V mdy_418 = default;
V r1_419 = default;
V tmx_420 = default;
V tmy_421 = default;
V srx_422 = default;
V sry_423 = default;
V sx_424 = default;
V sy_425 = default;
V rs_426 = default;
V irx_427 = default;
V iry_428 = default;
V USX_429 = default;
V UKX_430 = default;
V UKY_431 = default;
V USY_432 = default;
V mapU_433 = default;
V u0_434 = default;
V u1_435 = default;
V dx_436 = default;
V dy_437 = default;
V dd_438 = default;
V sfs_439 = default;
V sf_440 = default;
V ccw_441 = default;
V cx_442 = default;
V cy_443 = default;
V a0x_444 = default;
V a0y_445 = default;
V a1x_446 = default;
V a1y_447 = default;
V th1_448 = default;
V th2_449 = default;
V arc_450 = default;
V PI2_451 = default;
V r2m_452 = default;
V BSX_453 = default;
V BKY_454 = default;
V BKX_455 = default;
V BSY_456 = default;
V mapB_457 = default;
V segs_458 = default;
V tw_459 = default;
V t_460 = default;
V w_461 = default;
V isInt_462 = default;
V expectInts_463 = default;
V @out_464 = default;
V st_465 = default;
V i_466 = default;
V et_467 = default;
V se_468 = default;
V ce_469 = default;
V p1_470 = default;
V p0_471 = default;
V m0_472 = default;
V m1_473 = default;
V large_414 = default;
V sweep_415 = default;
V to_416 = default;
large_414 = (_argc404 > 4 ? _rest405[0] : V.Undef);
sweep_415 = (_argc404 > 5 ? _rest405[1] : V.Undef);
to_416 = (_argc404 > 6 ? _rest405[2] : V.Undef);
if ((!(Truthy(rx_411)) || !(Truthy(ry_412)))) {
return V.Null;
}
if ((SEq(GetI(cur_410, 0), GetI(to_416, 0)) && SEq(GetI(cur_410, 1), GetI(to_416, 1)))) {
return V.Null;
}
rx_411 = Call(F_34, V.Undef, ((V)(System.Math.Abs(ToNum(rx_411)))));
ry_412 = Call(F_34, V.Undef, ((V)(System.Math.Abs(ToNum(ry_412)))));
mdx_417 = Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(GetI(cur_410, 0)) - ToNum(GetI(to_416, 0))))))) * 0.5))));
mdy_418 = Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(GetI(cur_410, 1)) - ToNum(GetI(to_416, 1))))))) * 0.5))));
r1_419 = Call(rotM_52, V.Undef, ((V)((-ToNum(angle_413)))));
tmx_420 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(mdx_417) * ToNum(GetI(r1_419, 0)))))), Call(F_34, V.Undef, ((V)((ToNum(mdy_418) * (-ToNum(GetI(r1_419, 1)))))))));
tmy_421 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(mdy_418) * ToNum(GetI(r1_419, 0)))))), Call(F_34, V.Undef, ((V)((ToNum(mdx_417) * ToNum(GetI(r1_419, 1))))))));
if ((SEqN(GetI(r1_419, 1), 0D) && SEqN(GetI(r1_419, 0), 1D))) {
tmx_420 = mdx_417;
tmy_421 = mdy_418;
}
srx_422 = Call(F_34, V.Undef, ((V)((ToNum(rx_411) * ToNum(rx_411)))));
sry_423 = Call(F_34, V.Undef, ((V)((ToNum(ry_412) * ToNum(ry_412)))));
sx_424 = Call(F_34, V.Undef, ((V)((ToNum(tmx_420) * ToNum(tmx_420)))));
sy_425 = Call(F_34, V.Undef, ((V)((ToNum(tmy_421) * ToNum(tmy_421)))));
rs_426 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(sx_424) / ToNum(srx_422))))), Call(F_34, V.Undef, ((V)((ToNum(sy_425) / ToNum(sry_423)))))));
if (GtN(rs_426, 1D)) {
rs_426 = Call(F_34, V.Undef, ((V)(System.Math.Sqrt(ToNum(rs_426)))));
rx_411 = Call(F_34, V.Undef, ((V)((ToNum(rx_411) * ToNum(rs_426)))));
ry_412 = Call(F_34, V.Undef, ((V)((ToNum(ry_412) * ToNum(rs_426)))));
}
irx_427 = Call(F_34, V.Undef, ((V)((1D / ToNum(rx_411)))));
iry_428 = Call(F_34, V.Undef, ((V)((1D / ToNum(ry_412)))));
USX_429 = Call(F_34, V.Undef, ((V)((ToNum(irx_427) * ToNum(GetI(r1_419, 0))))));
UKX_430 = Call(F_34, V.Undef, ((V)((ToNum(irx_427) * (-ToNum(GetI(r1_419, 1)))))));
UKY_431 = Call(F_34, V.Undef, ((V)((ToNum(iry_428) * ToNum(GetI(r1_419, 1))))));
USY_432 = Call(F_34, V.Undef, ((V)((ToNum(iry_428) * ToNum(GetI(r1_419, 0))))));
mapU_433 = FnTup((V _self474, int _argc475, V p_481, V _a478, V _a479, V _a480, V[] _rest476) => {
if ((SEqN(GetI(r1_419, 1), 0D) && SEqN(GetI(r1_419, 0), 1D))) {
return new Tup(Call(F_34, V.Undef, ((V)((ToNum(GetI(p_481, 0)) * ToNum(irx_427))))), Call(F_34, V.Undef, ((V)((ToNum(GetI(p_481, 1)) * ToNum(iry_428))))));
}
return new Tup(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(GetI(p_481, 0)) * ToNum(USX_429))))), Call(F_34, V.Undef, ((V)((ToNum(GetI(p_481, 1)) * ToNum(UKX_430))))))), Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(GetI(p_481, 1)) * ToNum(USY_432))))), Call(F_34, V.Undef, ((V)((ToNum(GetI(p_481, 0)) * ToNum(UKY_431))))))));
return default;
}, 1, "", false);
u0_434 = Call(mapU_433, V.Undef, cur_410);
u1_435 = Call(mapU_433, V.Undef, to_416);
dx_436 = Call(F_34, V.Undef, ((V)((ToNum(GetI(u1_435, 0)) - ToNum(GetI(u0_434, 0))))));
dy_437 = Call(F_34, V.Undef, ((V)((ToNum(GetI(u1_435, 1)) - ToNum(GetI(u0_434, 1))))));
dd_438 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(dx_436) * ToNum(dx_436))))), Call(F_34, V.Undef, ((V)((ToNum(dy_437) * ToNum(dy_437)))))));
sfs_439 = ((V)(Max(ToNum(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((1D / ToNum(dd_438)))))) - 0.25))))), 0D)));
sf_440 = Call(F_34, V.Undef, ((V)(System.Math.Sqrt(ToNum(sfs_439)))));
ccw_441 = (!(Truthy(sweep_415)) ? V.True : V.False);
if (!SEq(ccw_441, (!(!(Truthy(large_414))) ? V.True : V.False))) {
sf_440 = ((V)((-ToNum(sf_440))));
}
dx_436 = Call(F_34, V.Undef, ((V)((ToNum(dx_436) * ToNum(sf_440)))));
dy_437 = Call(F_34, V.Undef, ((V)((ToNum(dy_437) * ToNum(sf_440)))));
cx_442 = Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(GetI(u0_434, 0), GetI(u1_435, 0)))) * 0.5))))) - ToNum(dy_437)))));
cy_443 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(GetI(u0_434, 1), GetI(u1_435, 1)))) * 0.5)))), dx_436));
a0x_444 = Call(F_34, V.Undef, ((V)((ToNum(GetI(u0_434, 0)) - ToNum(cx_442)))));
a0y_445 = Call(F_34, V.Undef, ((V)((ToNum(GetI(u0_434, 1)) - ToNum(cy_443)))));
a1x_446 = Call(F_34, V.Undef, ((V)((ToNum(GetI(u1_435, 0)) - ToNum(cx_442)))));
a1y_447 = Call(F_34, V.Undef, ((V)((ToNum(GetI(u1_435, 1)) - ToNum(cy_443)))));
th1_448 = Call(F_34, V.Undef, ((V)(FdLibm.Atan2(ToNum(a0y_445), ToNum(a0x_444)))));
th2_449 = Call(F_34, V.Undef, ((V)(FdLibm.Atan2(ToNum(a1y_447), ToNum(a1x_446)))));
arc_450 = Call(F_34, V.Undef, ((V)((ToNum(th2_449) - ToNum(th1_448)))));
PI2_451 = Call(F_34, V.Undef, ((V)((ToNum(PIF_50) * 2D))));
if (Truthy(((LtN(arc_450, 0D) ? V.True : V.False) is var _t482 && !Truthy(_t482) ? _t482 : sweep_415))) {
arc_450 = Call(F_34, V.Undef, Add(arc_450, PI2_451));
} else {
if ((GtN(arc_450, 0D) && !(Truthy(sweep_415)))) {
arc_450 = Call(F_34, V.Undef, ((V)((ToNum(arc_450) - ToNum(PI2_451)))));
}
}
if (Lt(((V)(System.Math.Abs(ToNum(arc_450)))), Call(F_34, V.Undef, ((V)((ToNum(PIF_50) / (1000D * 1000D))))))) {
return V.Null;
}
r2m_452 = Call(rotM_52, V.Undef, angle_413);
BSX_453 = Call(F_34, V.Undef, ((V)((ToNum(GetI(r2m_452, 0)) * ToNum(rx_411)))));
BKY_454 = Call(F_34, V.Undef, ((V)((ToNum(GetI(r2m_452, 1)) * ToNum(rx_411)))));
BKX_455 = Call(F_34, V.Undef, ((V)(((-ToNum(GetI(r2m_452, 1))) * ToNum(ry_412)))));
BSY_456 = Call(F_34, V.Undef, ((V)((ToNum(GetI(r2m_452, 0)) * ToNum(ry_412)))));
mapB_457 = FnTup((V _self483, int _argc484, V p_490, V _a487, V _a488, V _a489, V[] _rest485) => {
if ((SEqN(GetI(r2m_452, 1), 0D) && SEqN(GetI(r2m_452, 0), 1D))) {
return new Tup(Call(F_34, V.Undef, ((V)((ToNum(GetI(p_490, 0)) * ToNum(rx_411))))), Call(F_34, V.Undef, ((V)((ToNum(GetI(p_490, 1)) * ToNum(ry_412))))));
}
return new Tup(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(GetI(p_490, 0)) * ToNum(BSX_453))))), Call(F_34, V.Undef, ((V)((ToNum(GetI(p_490, 1)) * ToNum(BKX_455))))))), Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(GetI(p_490, 1)) * ToNum(BSY_456))))), Call(F_34, V.Undef, ((V)((ToNum(GetI(p_490, 0)) * ToNum(BKY_454))))))));
return default;
}, 1, "", false);
segs_458 = ((V)(System.Math.Ceiling(System.Math.Abs(ToNum(Call(F_34, V.Undef, ((V)((ToNum(arc_450) / ToNum(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(PIF_50)))))) / 3D))))))))))))));
tw_459 = Call(F_34, V.Undef, ((V)((ToNum(arc_450) / ToNum(segs_458)))));
t_460 = Call(F_34, V.Undef, ((V)(FdLibm.Tan(ToNum(Call(F_34, V.Undef, ((V)((0.5 * ToNum(tw_459))))))))));
if (!(IsFiniteV(t_460))) {
return Arr();
}
w_461 = Call(F_34, V.Undef, ((V)(System.Math.Sqrt(ToNum(Call(F_34, V.Undef, Add(((V)(0.5)), Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)(FdLibm.Cos(ToNum(tw_459)))))) * 0.5)))))))))));
isInt_462 = Fn((V _self491, int _argc492, V v_498, V _a495, V _a496, V _a497, V[] _rest493) => {
return (SEqN(v_498, System.Math.Floor(ToNum(v_498))) ? V.True : V.False);
return default;
}, 1, "", false);
expectInts_463 = (((((Le(((V)(System.Math.Abs(ToNum(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(PIF_50) / 2D))))) - System.Math.Abs(ToNum(tw_459)))))))))), Call(F_34, V.Undef, ((V)((1D / 4096D))))) ? V.True : V.False) is var _t499 && !Truthy(_t499) ? _t499 : Call(isInt_462, V.Undef, rx_411)) is var _t500 && !Truthy(_t500) ? _t500 : Call(isInt_462, V.Undef, ry_412)) is var _t501 && !Truthy(_t501) ? _t501 : Call(isInt_462, V.Undef, GetI(to_416, 0))) is var _t502 && !Truthy(_t502) ? _t502 : Call(isInt_462, V.Undef, GetI(to_416, 1)));
@out_464 = Arr();
st_465 = th1_448;
{
i_466 = ((V)(0D));
while (true) {
if (!(Lt(i_466, segs_458))) break;
et_467 = Call(F_34, V.Undef, Add(st_465, tw_459));
se_468 = Call(SINZ_48, V.Undef, et_467);
ce_469 = Call(COSZ_49, V.Undef, et_467);
p1_470 = Arr(Call(F_34, V.Undef, Add(ce_469, cx_442)), Call(F_34, V.Undef, Add(se_468, cy_443)));
p0_471 = Arr(Call(F_34, V.Undef, Add(GetI(p1_470, 0), Call(F_34, V.Undef, ((V)((ToNum(t_460) * ToNum(se_468))))))), Call(F_34, V.Undef, ((V)((ToNum(GetI(p1_470, 1)) - ToNum(Call(F_34, V.Undef, ((V)((ToNum(t_460) * ToNum(ce_469)))))))))));
m0_472 = Call(mapB_457, V.Undef, p0_471);
m1_473 = Call(mapB_457, V.Undef, p1_470);
if (Truthy(expectInts_463)) {
m0_472 = Arr(((V)(Round(ToNum(GetI(m0_472, 0))))), ((V)(Round(ToNum(GetI(m0_472, 1))))));
m1_473 = Arr(((V)(Round(ToNum(GetI(m1_473, 0))))), ((V)(Round(ToNum(GetI(m1_473, 1))))));
}
PushC(@out_464, ref _mc504[36], Arr(m0_472, m1_473, w_461));
st_465 = et_467;
PostInc(ref i_466, 1D);
}
}
if (Truthy(GetLen(@out_464))) {
SetIdx(GetIdx(@out_464, (ToNum(GetLen(@out_464)) - 1D)), 1D, Arr(GetI(to_416, 0), GetI(to_416, 1)));
}
return @out_464;
return default;
}, 7, "arcToConics", false);
conicExtremaT_54 = Fn((V _self505, int _argc506, V a_512, V b_513, V c_514, V w_515, V[] _rest507) => {
V P20_516 = default;
V P10_517 = default;
V wP10_518 = default;
V r_519 = default;
P20_516 = Call(F_34, V.Undef, ((V)((ToNum(c_514) - ToNum(a_512)))));
P10_517 = Call(F_34, V.Undef, ((V)((ToNum(b_513) - ToNum(a_512)))));
wP10_518 = Call(F_34, V.Undef, ((V)((ToNum(w_515) * ToNum(P10_517)))));
r_519 = Call(unitQuadRoots_45, V.Undef, Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(w_515) * ToNum(P20_516)))))) - ToNum(P20_516))))), Call(F_34, V.Undef, ((V)((ToNum(P20_516) - ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(wP10_518)))))))))), wP10_518);
return (SEqN(GetLen(r_519), 1D) ? r_519 : Arr());
return default;
}, 4, "conicExtremaT", false);
evalConic_55 = Fn((V _self520, int _argc521, V p_527, V w_528, V t_529, V k_530, V[] _rest522) => {
V p0_531 = default;
V p1w_532 = default;
V p2_533 = default;
V nA_534 = default;
V nB_535 = default;
V dB_536 = default;
V dA_537 = default;
V num_538 = default;
V den_539 = default;
p0_531 = GetK(GetI(p_527, 0), k_530);
p1w_532 = Call(F_34, V.Undef, ((V)((ToNum(GetK(GetI(p_527, 1), k_530)) * ToNum(w_528)))));
p2_533 = GetK(GetI(p_527, 2), k_530);
nA_534 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(p2_533) - ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(p1w_532)))))))))), p0_531));
nB_535 = Call(F_34, V.Undef, ((V)((2D * ToNum(Call(F_34, V.Undef, ((V)((ToNum(p1w_532) - ToNum(p0_531))))))))));
dB_536 = Call(F_34, V.Undef, ((V)((2D * ToNum(Call(F_34, V.Undef, ((V)((ToNum(w_528) - 1D)))))))));
dA_537 = Call(F_34, V.Undef, ((V)((0D - ToNum(dB_536)))));
num_538 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(nA_534) * ToNum(t_529))))), nB_535))) * ToNum(t_529))))), p0_531));
den_539 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(dA_537) * ToNum(t_529))))), dB_536))) * ToNum(t_529))))), ((V)(1D))));
return Call(F_34, V.Undef, ((V)((ToNum(num_538) / ToNum(den_539)))));
return default;
}, 4, "evalConic", false);
pathTight_56 = Fn((V _self540, int _argc541, V d_547, V _a544, V _a545, V _a546, V[] _rest542) => {
MC[] _mc595 = _mc;
IC[] _ic615 = _ic;
V tk_548 = default;
V i_549 = default;
V cmd_550 = default;
V cur_551 = default;
V start_552 = default;
V lastC_553 = default;
V lastQ_554 = default;
V segs_555 = default;
V n_556 = default;
V abs_557 = default;
V C_558 = default;
V rel_559 = default;
V p_560 = default;
V hx_561 = default;
V vy_562 = default;
V c1_563 = default;
V c2_564 = default;
V e_565 = default;
V qc_566 = default;
V qe_567 = default;
V rx_568 = default;
V ry_569 = default;
V ang_570 = default;
V lg_571 = default;
V sw_572 = default;
V to_573 = default;
V conics_574 = default;
V from_575 = default;
V k_576 = default;
V first_577 = default;
V x0_578 = default;
V y0_579 = default;
V x1_580 = default;
V y1_581 = default;
V add_582 = default;
V s2_583 = default;
V g_584 = default;
V kts_585 = default;
V jk_586 = default;
V qts_587 = default;
V qa_588 = default;
V qb_589 = default;
V jq_590 = default;
V tq_591 = default;
V ev_592 = default;
V ts_593 = default;
V j_594 = default;
tk_548 = (InvokeC(d_547, "match", ref _mc595[37], NewRegExp(RX3, "[a-zA-Z]|[-+]?(?:\\d*\\.\\d+|\\d+\\.?)(?:[eE][-+]?\\d+)?", "g")) is var _t596 && Truthy(_t596) ? _t596 : Arr());
i_549 = ((V)(0D));
cmd_550 = ((V)(""));
cur_551 = Arr(((V)(0D)), ((V)(0D)));
start_552 = Arr(((V)(0D)), ((V)(0D)));
lastC_553 = V.Null;
lastQ_554 = V.Null;
segs_555 = Arr();
n_556 = Fn((V _self597, int _argc598, V _a600, V _a601, V _a602, V _a603, V[] _rest599) => {
return Call(F_34, V.Undef, ((V)(ToNum(GetIdx(tk_548, PostInc(ref i_549, 1D))))));
return default;
}, 0, "", false);
abs_557 = FnTup((V _self604, int _argc605, V rel_611, V x_612, V y_613, V _a610, V[] _rest606) => {
return (Truthy(rel_611) ? new Tup(Call(F_34, V.Undef, Add(GetI(cur_551, 0), x_612)), Call(F_34, V.Undef, Add(GetI(cur_551, 1), y_613))) : new Tup(x_612, y_613));
return default;
}, 3, "", false);
while (Lt(i_549, GetLen(tk_548))) {
if (Truthy(InvokeC(NewRegExp(RX4, "[a-zA-Z]", ""), "test", ref _mc595[38], GetK(tk_548, i_549)))) {
cmd_550 = GetIdx(tk_548, PostInc(ref i_549, 1D));
}
C_558 = InvokeC(cmd_550, "toUpperCase", ref _mc595[39]);
rel_559 = (!SEq(cmd_550, C_558) ? V.True : V.False);
if (SEqS(C_558, "Z")) {
PushC(segs_555, ref _mc595[40], Lit(ref _sh[6], _ln[6], ((V)("Z"))));
cur_551 = start_552;
lastC_553 = (lastQ_554 = V.Null);
if ((Lt(i_549, GetLen(tk_548)) && !(Truthy(InvokeC(NewRegExp(RX4, "[a-zA-Z]", ""), "test", ref _mc595[41], GetK(tk_548, i_549)))))) {
PostInc(ref i_549, 1D);
}
continue;
}
if (Ge(i_549, GetLen(tk_548))) {
break;
}
if (SEqS(C_558, "M")) {
p_560 = Call(abs_557, V.Undef, rel_559, Call(n_556, V.Undef), Call(n_556, V.Undef));
PushC(segs_555, ref _mc595[42], Lit(ref _sh[7], _ln[7], ((V)("M")), Arr(p_560)));
cur_551 = (start_552 = p_560);
cmd_550 = ((V)((Truthy(rel_559) ? "l" : "L")));
lastC_553 = (lastQ_554 = V.Null);
continue;
}
if (SEqS(C_558, "L")) {
p_560 = Call(abs_557, V.Undef, rel_559, Call(n_556, V.Undef), Call(n_556, V.Undef));
PushC(segs_555, ref _mc595[43], Lit(ref _sh[8], _ln[8], ((V)("L")), Arr(cur_551, p_560)));
cur_551 = p_560;
lastC_553 = (lastQ_554 = V.Null);
continue;
}
if (SEqS(C_558, "H")) {
hx_561 = Call(n_556, V.Undef);
p_560 = Arr((Truthy(rel_559) ? Call(F_34, V.Undef, Add(GetI(cur_551, 0), hx_561)) : hx_561), GetI(cur_551, 1));
PushC(segs_555, ref _mc595[44], Lit(ref _sh[9], _ln[9], ((V)("L")), Arr(cur_551, p_560)));
cur_551 = p_560;
lastC_553 = (lastQ_554 = V.Null);
continue;
}
if (SEqS(C_558, "V")) {
vy_562 = Call(n_556, V.Undef);
p_560 = Arr(GetI(cur_551, 0), (Truthy(rel_559) ? Call(F_34, V.Undef, Add(GetI(cur_551, 1), vy_562)) : vy_562));
PushC(segs_555, ref _mc595[45], Lit(ref _sh[10], _ln[10], ((V)("L")), Arr(cur_551, p_560)));
cur_551 = p_560;
lastC_553 = (lastQ_554 = V.Null);
continue;
}
if ((SEqS(C_558, "C") || SEqS(C_558, "S"))) {

if (SEqS(C_558, "C")) {
c1_563 = Call(abs_557, V.Undef, rel_559, Call(n_556, V.Undef), Call(n_556, V.Undef));
} else {
c1_563 = (Truthy(lastC_553) ? Arr(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(GetI(cur_551, 0))))))) - ToNum(GetI(lastC_553, 0)))))), Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(GetI(cur_551, 1))))))) - ToNum(GetI(lastC_553, 1))))))) : cur_551);
}
c2_564 = Call(abs_557, V.Undef, rel_559, Call(n_556, V.Undef), Call(n_556, V.Undef));
e_565 = Call(abs_557, V.Undef, rel_559, Call(n_556, V.Undef), Call(n_556, V.Undef));
PushC(segs_555, ref _mc595[46], Lit(ref _sh[11], _ln[11], ((V)("C")), Arr(cur_551, c1_563, c2_564, e_565)));
lastC_553 = c2_564;
lastQ_554 = V.Null;
cur_551 = e_565;
continue;
}
if ((SEqS(C_558, "Q") || SEqS(C_558, "T"))) {
qc_566 = (SEqS(C_558, "Q") ? Call(abs_557, V.Undef, rel_559, Call(n_556, V.Undef), Call(n_556, V.Undef)) : (Truthy(lastQ_554) ? Arr(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(GetI(cur_551, 0))))))) - ToNum(GetI(lastQ_554, 0)))))), Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(GetI(cur_551, 1))))))) - ToNum(GetI(lastQ_554, 1))))))) : cur_551));
qe_567 = Call(abs_557, V.Undef, rel_559, Call(n_556, V.Undef), Call(n_556, V.Undef));
PushC(segs_555, ref _mc595[47], Lit(ref _sh[12], _ln[12], ((V)("Q")), Arr(cur_551, qc_566, qe_567)));
lastQ_554 = qc_566;
lastC_553 = V.Null;
cur_551 = qe_567;
continue;
}
if (SEqS(C_558, "A")) {
rx_568 = Call(n_556, V.Undef);
ry_569 = Call(n_556, V.Undef);
ang_570 = Call(n_556, V.Undef);
lg_571 = Call(n_556, V.Undef);
sw_572 = Call(n_556, V.Undef);
to_573 = Call(abs_557, V.Undef, rel_559, Call(n_556, V.Undef), Call(n_556, V.Undef));
conics_574 = Call(arcToConics_53, V.Undef, cur_551, rx_568, ry_569, ang_570, lg_571, sw_572, to_573);
if (!(Truthy(conics_574))) {
PushC(segs_555, ref _mc595[48], Lit(ref _sh[13], _ln[13], ((V)("L")), Arr(cur_551, to_573)));
} else {
from_575 = cur_551;
{
k_576 = ((V)(0D));
while (true) {
if (!(Lt(k_576, GetLen(conics_574)))) break;
PushC(segs_555, ref _mc595[49], Lit(ref _sh[14], _ln[14], ((V)("K")), Arr(from_575, GetI(GetK(conics_574, k_576), 0), GetI(GetK(conics_574, k_576), 1)), GetI(GetK(conics_574, k_576), 2)));
from_575 = GetI(GetK(conics_574, k_576), 1);
PostInc(ref k_576, 1D);
}
}
}
cur_551 = to_573;
lastC_553 = (lastQ_554 = V.Null);
continue;
}
PostInc(ref i_549, 1D);
}
if (!(Truthy(GetLen(segs_555)))) {
return V.Null;
}
first_577 = (Truthy(GetC(GetI(segs_555, 0), "p", ref _ic615[93])) ? GetI(GetC(GetI(segs_555, 0), "p", ref _ic615[92]), 0) : Arr(((V)(0D)), ((V)(0D))));
x0_578 = GetI(first_577, 0);
y0_579 = GetI(first_577, 1);
x1_580 = x0_578;
y1_581 = y0_579;
add_582 = Fn((V _self616, int _argc617, V x_623, V y_624, V _a621, V _a622, V[] _rest618) => {
if (Lt(x_623, x0_578)) {
x0_578 = x_623;
}
if (Gt(x_623, x1_580)) {
x1_580 = x_623;
}
if (Lt(y_624, y0_579)) {
y0_579 = y_624;
}
if (Gt(y_624, y1_581)) {
y1_581 = y_624;
}
return default;
}, 2, "", false);
{
s2_583 = ((V)(0D));
while (true) {
if (!(Lt(s2_583, GetLen(segs_555)))) break;
g_584 = GetK(segs_555, s2_583);
if (SEqS(GetC(g_584, "v", ref _ic615[94]), "M")) {
Call(add_582, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[95]), 0), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[96]), 0), 1));
} else {
if (SEqS(GetC(g_584, "v", ref _ic615[97]), "L")) {
Call(add_582, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[98]), 1), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[99]), 1), 1));
} else {
if (SEqS(GetC(g_584, "v", ref _ic615[100]), "K")) {
kts_585 = InvokeC(Call(conicExtremaT_54, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[105]), 0), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[106]), 1), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[107]), 2), 0), GetC(g_584, "w", ref _ic615[108])), "concat", ref _mc595[50], Call(conicExtremaT_54, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[101]), 0), 1), GetI(GetI(GetC(g_584, "p", ref _ic615[102]), 1), 1), GetI(GetI(GetC(g_584, "p", ref _ic615[103]), 2), 1), GetC(g_584, "w", ref _ic615[104])));
{
jk_586 = ((V)(0D));
while (true) {
if (!(Lt(jk_586, GetLen(kts_585)))) break;
Call(add_582, V.Undef, Call(evalConic_55, V.Undef, GetC(g_584, "p", ref _ic615[109]), GetC(g_584, "w", ref _ic615[110]), GetK(kts_585, jk_586), ((V)(0D))), Call(evalConic_55, V.Undef, GetC(g_584, "p", ref _ic615[111]), GetC(g_584, "w", ref _ic615[112]), GetK(kts_585, jk_586), ((V)(1D))));
PostInc(ref jk_586, 1D);
}
}
Call(add_582, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[113]), 2), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[114]), 2), 1));
} else {
if (SEqS(GetC(g_584, "v", ref _ic615[115]), "Q")) {
qts_587 = Arr();
qa_588 = Call(validUnitDivide_44, V.Undef, Call(F_34, V.Undef, ((V)((ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[116]), 0), 0)) - ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[117]), 1), 0)))))), Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[118]), 0), 0)) - ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[119]), 1), 0))))))) - ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[120]), 1), 0)))))), GetI(GetI(GetC(g_584, "p", ref _ic615[121]), 2), 0))));
qb_589 = Call(validUnitDivide_44, V.Undef, Call(F_34, V.Undef, ((V)((ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[122]), 0), 1)) - ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[123]), 1), 1)))))), Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, ((V)((ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[124]), 0), 1)) - ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[125]), 1), 1))))))) - ToNum(GetI(GetI(GetC(g_584, "p", ref _ic615[126]), 1), 1)))))), GetI(GetI(GetC(g_584, "p", ref _ic615[127]), 2), 1))));
if (!SEq(qa_588, V.Null)) {
PushC(qts_587, ref _mc595[51], qa_588);
}
if (!SEq(qb_589, V.Null)) {
PushC(qts_587, ref _mc595[52], qb_589);
}
{
jq_590 = ((V)(0D));
while (true) {
if (!(Lt(jq_590, GetLen(qts_587)))) break;
tq_591 = GetK(qts_587, jq_590);
ev_592 = Fn((V _self628, int _argc629, V k_635, V _a632, V _a633, V _a634, V[] _rest630) => {
IC[] _ic641 = _ic;
V P0_636 = default;
V P1_637 = default;
V P2_638 = default;
V A_639 = default;
V B_640 = default;
P0_636 = GetK(GetI(GetC(g_584, "p", ref _ic641[128]), 0), k_635);
P1_637 = GetK(GetI(GetC(g_584, "p", ref _ic641[129]), 1), k_635);
P2_638 = GetK(GetI(GetC(g_584, "p", ref _ic641[130]), 2), k_635);
A_639 = Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(P2_638) - ToNum(Call(F_34, V.Undef, ((V)((2D * ToNum(P1_637)))))))))), P0_636));
B_640 = Call(F_34, V.Undef, ((V)((2D * ToNum(Call(F_34, V.Undef, ((V)((ToNum(P1_637) - ToNum(P0_636))))))))));
return Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(Call(F_34, V.Undef, Add(Call(F_34, V.Undef, ((V)((ToNum(A_639) * ToNum(tq_591))))), B_640))) * ToNum(tq_591))))), P0_636));
return default;
}, 1, "", false);
Call(add_582, V.Undef, Call(ev_592, V.Undef, ((V)(0D))), Call(ev_592, V.Undef, ((V)(1D))));
PostInc(ref jq_590, 1D);
}
}
Call(add_582, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[131]), 2), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[132]), 2), 1));
} else {
if (SEqS(GetC(g_584, "v", ref _ic615[133]), "C")) {
ts_593 = InvokeC(Call(cubicExtremaT_46, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[138]), 0), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[139]), 1), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[140]), 2), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[141]), 3), 0)), "concat", ref _mc595[53], Call(cubicExtremaT_46, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[134]), 0), 1), GetI(GetI(GetC(g_584, "p", ref _ic615[135]), 1), 1), GetI(GetI(GetC(g_584, "p", ref _ic615[136]), 2), 1), GetI(GetI(GetC(g_584, "p", ref _ic615[137]), 3), 1)));
{
j_594 = ((V)(0D));
while (true) {
if (!(Lt(j_594, GetLen(ts_593)))) break;
Call(add_582, V.Undef, Call(evalCubic_47, V.Undef, GetC(g_584, "p", ref _ic615[142]), GetK(ts_593, j_594), ((V)(0D))), Call(evalCubic_47, V.Undef, GetC(g_584, "p", ref _ic615[143]), GetK(ts_593, j_594), ((V)(1D))));
PostInc(ref j_594, 1D);
}
}
Call(add_582, V.Undef, GetI(GetI(GetC(g_584, "p", ref _ic615[144]), 3), 0), GetI(GetI(GetC(g_584, "p", ref _ic615[145]), 3), 1));
}
}
}
}
}
PostInc(ref s2_583, 1D);
}
}
return Call(fromBounds_41, V.Undef, x0_578, y0_579, x1_580, y1_581);
return default;
}, 1, "pathTight", false);
boxOf_57 = Fn((V _self643, int _argc644, V el_650, V _a647, V _a648, V _a649, V[] _rest645) => {
MC[] _mc679 = _mc;
IC[] _ic667 = _ic;
V tag_651 = default;
V num_652 = default;
V r_653 = default;
V rx_654 = default;
V ry_655 = default;
V x1_656 = default;
V y1_657 = default;
V x2_658 = default;
V y2_659 = default;
V p_660 = default;
V b2_661 = default;
V i_662 = default;
V u_663 = default;
V c_664 = default;
V ch_665 = default;
V cb_666 = default;
tag_651 = GetC(el_650, "localName", ref _ic667[146]);
num_652 = Fn((V _self668, int _argc669, V k_675, V _a672, V _a673, V _a674, V[] _rest670) => {
MC[] _mc676 = _mc;
return Call(F_34, V.Undef, (((V)(ParseFloat((InvokeC(el_650, "getAttribute", ref _mc676[54], k_675) is var _t677 && Truthy(_t677) ? _t677 : ((V)("0")))))) is var _t678 && Truthy(_t678) ? _t678 : ((V)(0D))));
return default;
}, 1, "", false);
if (SEqS(tag_651, "path")) {
return Call(pathTight_56, V.Undef, (InvokeC(el_650, "getAttribute", ref _mc679[55], ((V)("d"))) is var _t680 && Truthy(_t680) ? _t680 : ((V)(""))));
}
if (SEqS(tag_651, "rect")) {
return Call(rect_37, V.Undef, Call(num_652, V.Undef, ((V)("x"))), Call(num_652, V.Undef, ((V)("y"))), Call(num_652, V.Undef, ((V)("width"))), Call(num_652, V.Undef, ((V)("height"))));
}
if (SEqS(tag_651, "circle")) {
r_653 = Call(num_652, V.Undef, ((V)("r")));
return Call(rect_37, V.Undef, Call(F_34, V.Undef, ((V)((ToNum(Call(num_652, V.Undef, ((V)("cx")))) - ToNum(r_653))))), Call(F_34, V.Undef, ((V)((ToNum(Call(num_652, V.Undef, ((V)("cy")))) - ToNum(r_653))))), Call(F_34, V.Undef, ((V)((ToNum(r_653) * 2D)))), Call(F_34, V.Undef, ((V)((ToNum(r_653) * 2D)))));
}
if (SEqS(tag_651, "ellipse")) {
rx_654 = Call(num_652, V.Undef, ((V)("rx")));
ry_655 = Call(num_652, V.Undef, ((V)("ry")));
return Call(rect_37, V.Undef, Call(F_34, V.Undef, ((V)((ToNum(Call(num_652, V.Undef, ((V)("cx")))) - ToNum(rx_654))))), Call(F_34, V.Undef, ((V)((ToNum(Call(num_652, V.Undef, ((V)("cy")))) - ToNum(ry_655))))), Call(F_34, V.Undef, ((V)((ToNum(rx_654) * 2D)))), Call(F_34, V.Undef, ((V)((ToNum(ry_655) * 2D)))));
}
if (SEqS(tag_651, "line")) {
x1_656 = Call(num_652, V.Undef, ((V)("x1")));
y1_657 = Call(num_652, V.Undef, ((V)("y1")));
x2_658 = Call(num_652, V.Undef, ((V)("x2")));
y2_659 = Call(num_652, V.Undef, ((V)("y2")));
return Call(rect_37, V.Undef, ((V)(Min(ToNum(x1_656), ToNum(x2_658)))), ((V)(Min(ToNum(y1_657), ToNum(y2_659)))), ((V)(System.Math.Abs((ToNum(x2_658) - ToNum(x1_656))))), ((V)(System.Math.Abs((ToNum(y2_659) - ToNum(y1_657))))));
}
if ((SEqS(tag_651, "polygon") || SEqS(tag_651, "polyline"))) {
p_660 = InvokeC(InvokeC(InvokeC((InvokeC(el_650, "getAttribute", ref _mc679[56], ((V)("points"))) is var _t681 && Truthy(_t681) ? _t681 : ((V)(""))), "split", ref _mc679[57], NewRegExp(RX5, "[\\s,]+", "")), "filter", ref _mc679[58], GV("Boolean", ref _ic667[148])), "map", ref _mc679[59], GV("Number", ref _ic667[147]));
b2_661 = V.Null;
{
i_662 = ((V)(0D));
while (true) {
if (!(Lt(Add(i_662, ((V)(1D))), GetLen(p_660)))) break;
b2_661 = Call(unite_42, V.Undef, b2_661, Call(rect_37, V.Undef, GetK(p_660, i_662), GetK(p_660, Add(i_662, ((V)(1D)))), ((V)(0D)), ((V)(0D))));
i_662 = Add(i_662, ((V)(2D)));
}
}
return b2_661;
}
if ((((SEqS(tag_651, "g") || SEqS(tag_651, "svg")) || SEqS(tag_651, "a")) || SEqS(tag_651, "switch"))) {
u_663 = V.Null;
{
c_664 = ((V)(0D));
while (true) {
if (!(Lt(c_664, GetLen(GetC(el_650, "childNodes", ref _ic667[149]))))) break;
ch_665 = GetK(GetC(el_650, "childNodes", ref _ic667[150]), c_664);
if (Truthy(((!SEqN(GetC(ch_665, "nodeType", ref _ic667[151]), 1D) ? V.True : V.False) is var _t684 && Truthy(_t684) ? _t684 : InvokeC(NewRegExp(RX6, "^(defs|clipPath|mask|linearGradient|radialGradient|pattern|filter|style|title|desc|metadata|script|symbol|marker)$", ""), "test", ref _mc679[60], GetC(ch_665, "localName", ref _ic667[152]))))) {
goto _cont683;
}
if (Truthy((((SEqS(GetC(GetC(ch_665, "style", ref _ic667[153]), "display", ref _ic667[154]), "none") || SEqS(InvokeC(ch_665, "getAttribute", ref _mc679[61], ((V)("display"))), "none")) ? V.True : V.False) is var _t686 && Truthy(_t686) ? _t686 : (GetC(root_8, "__cssHidden", ref _ic667[155]) is var _t685 && !Truthy(_t685) ? _t685 : InvokeC(root_8, "__cssHidden", ref _mc679[62], ch_665))))) {
goto _cont683;
}
cb_666 = Call(boxOf_57, V.Undef, ch_665);
if (Truthy(cb_666)) {
u_663 = Call(unite_42, V.Undef, u_663, Call(mapRect_43, V.Undef, Call(parseTransform_59, V.Undef, InvokeC(ch_665, "getAttribute", ref _mc679[63], ((V)("transform")))), cb_666));
}
_cont683: ;
PostInc(ref c_664, 1D);
}
}
return u_663;
}
return V.Null;
return default;
}, 1, "boxOf", false);
mul_58 = Fn((V _self687, int _argc688, V a_694, V c_695, V _a692, V _a693, V[] _rest689) => {
if (!(Truthy(a_694))) {
return c_695;
}
if (!(Truthy(c_695))) {
return a_694;
}
return Arr(((V)(((ToNum(GetI(a_694, 0)) * ToNum(GetI(c_695, 0))) + (ToNum(GetI(a_694, 2)) * ToNum(GetI(c_695, 1)))))), ((V)(((ToNum(GetI(a_694, 1)) * ToNum(GetI(c_695, 0))) + (ToNum(GetI(a_694, 3)) * ToNum(GetI(c_695, 1)))))), ((V)(((ToNum(GetI(a_694, 0)) * ToNum(GetI(c_695, 2))) + (ToNum(GetI(a_694, 2)) * ToNum(GetI(c_695, 3)))))), ((V)(((ToNum(GetI(a_694, 1)) * ToNum(GetI(c_695, 2))) + (ToNum(GetI(a_694, 3)) * ToNum(GetI(c_695, 3)))))), Add(((V)(((ToNum(GetI(a_694, 0)) * ToNum(GetI(c_695, 4))) + (ToNum(GetI(a_694, 2)) * ToNum(GetI(c_695, 5)))))), GetI(a_694, 4)), Add(((V)(((ToNum(GetI(a_694, 1)) * ToNum(GetI(c_695, 4))) + (ToNum(GetI(a_694, 3)) * ToNum(GetI(c_695, 5)))))), GetI(a_694, 5)));
return default;
}, 2, "mul", false);
parseTransform_59 = Fn((V _self696, int _argc697, V s_703, V _a700, V _a701, V _a702, V[] _rest698) => {
MC[] _mc712 = _mc;
IC[] _ic721 = _ic;
V m_704 = default;
V re_705 = default;
V t_706 = default;
V v_707 = default;
V k_708 = default;
V rr_709 = default;
V cs_710 = default;
V sn_711 = default;
if (!(Truthy(s_703))) {
return V.Null;
}
m_704 = V.Null;
re_705 = NewRegExp(RX7, "(matrix|translate|scale|rotate|skewX|skewY)\\s*\\(([^)]*)\\)", "g");
while (Truthy((t_706 = InvokeC(re_705, "exec", ref _mc712[64], s_703)))) {
v_707 = InvokeC(InvokeC(InvokeC(GetI(t_706, 2), "split", ref _mc712[65], NewRegExp(RX5, "[\\s,]+", "")), "filter", ref _mc712[66], GV("Boolean", ref _ic721[156])), "map", ref _mc712[67], Fn((V _self713, int _argc714, V x_720, V _a717, V _a718, V _a719, V[] _rest715) => {
return Call(F_34, V.Undef, ((V)(ToNum(x_720))));
return default;
}, 1, "", false));
if (SEqS(GetI(t_706, 1), "matrix")) {
k_708 = v_707;
} else {
if (SEqS(GetI(t_706, 1), "translate")) {
k_708 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), (GetI(v_707, 0) is var _t722 && Truthy(_t722) ? _t722 : ((V)(0D))), (GetI(v_707, 1) is var _t723 && Truthy(_t723) ? _t723 : ((V)(0D))));
} else {
if (SEqS(GetI(t_706, 1), "scale")) {
k_708 = Arr(GetI(v_707, 0), ((V)(0D)), ((V)(0D)), (GtN(GetLen(v_707), 1D) ? GetI(v_707, 1) : GetI(v_707, 0)), ((V)(0D)), ((V)(0D)));
} else {
if (SEqS(GetI(t_706, 1), "rotate")) {
rr_709 = ((V)(((ToNum(GetI(v_707, 0)) * System.Math.PI) / 180D)));
cs_710 = ((V)(FdLibm.Cos(ToNum(rr_709))));
sn_711 = ((V)(FdLibm.Sin(ToNum(rr_709))));
k_708 = Arr(cs_710, sn_711, ((V)((-ToNum(sn_711)))), cs_710, ((V)(0D)), ((V)(0D)));
if (GtN(GetLen(v_707), 2D)) {
k_708 = Call(mul_58, V.Undef, Call(mul_58, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), GetI(v_707, 1), GetI(v_707, 2)), k_708), Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)((-ToNum(GetI(v_707, 1))))), ((V)((-ToNum(GetI(v_707, 2)))))));
}
} else {
if (SEqS(GetI(t_706, 1), "skewX")) {
k_708 = Arr(((V)(1D)), ((V)(0D)), ((V)(FdLibm.Tan(((ToNum(GetI(v_707, 0)) * System.Math.PI) / 180D)))), ((V)(1D)), ((V)(0D)), ((V)(0D)));
} else {
k_708 = Arr(((V)(1D)), ((V)(FdLibm.Tan(((ToNum(GetI(v_707, 0)) * System.Math.PI) / 180D)))), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)));
}
}
}
}
}
m_704 = Call(mul_58, V.Undef, m_704, k_708);
}
return m_704;
return default;
}, 1, "parseTransform", false);
specified_65 = Fn((V _self724, int _argc725, V el_731, V k_732, V _a729, V _a730, V[] _rest726) => {
MC[] _mc739 = _mc;
IC[] _ic737 = _ic;
V att_733 = default;
V e_734 = default;
V v_735 = default;
att_733 = Call(kebab_14, V.Undef, k_732);
{
e_734 = el_731;
while (true) {
if (!(Truthy((e_734 is var _t738 && !Truthy(_t738) ? _t738 : (SEqN(GetC(e_734, "nodeType", ref _ic737[157]), 1D) ? V.True : V.False))))) break;
v_735 = GetK(GetC(e_734, "style", ref _ic737[158]), k_732);
if ((v_735.IsNullish || SEqS(v_735, ""))) {
v_735 = InvokeC(e_734, "getAttribute", ref _mc739[68], att_733);
}
if (((!v_735.IsNullish && !SEqS(v_735, "")) && !SEqS(v_735, "inherit"))) {
return InvokeC(((V)(ToStrS(v_735))), "trim", ref _mc739[69]);
}
if ((!(Truthy(GetK(CS_INH_60, k_732))) && !SEqS(v_735, "inherit"))) {
return V.Null;
}
e_734 = GetC(e_734, "parentNode", ref _ic737[159]);
}
}
return V.Null;
return default;
}, 2, "specified", false);
cssColor_66 = Fn((V _self740, int _argc741, V v_747, V _a744, V _a745, V _a746, V[] _rest742) => {
MC[] _mc759 = _mc;
IC[] _ic760 = _ic;
V s_748 = default;
V c_749 = default;
V a_750 = default;
V m_751 = default;
V h_752 = default;
V p_753 = default;
V q_754 = default;
V H_755 = default;
V S_756 = default;
V L_757 = default;
V hue_758 = default;
s_748 = InvokeC(InvokeC(((V)(ToStrS(v_747))), "trim", ref _mc759[70]), "toLowerCase", ref _mc759[71]);
c_749 = V.Null;
a_750 = ((V)(1D));
if (SEqS(s_748, "transparent")) {
return ((V)("rgba(0, 0, 0, 0)"));
}
if (Truthy(GetK(NAMED_64, s_748))) {
c_749 = GetK(NAMED_64, s_748);
} else {
if (Truthy((m_751 = InvokeC(NewRegExp(RX8, "^#([0-9a-f]{3,8})$", ""), "exec", ref _mc759[72], s_748)))) {
h_752 = GetI(m_751, 1);
if ((SEqN(GetLen(h_752), 3D) || SEqN(GetLen(h_752), 4D))) {
h_752 = InvokeC(h_752, "replace", ref _mc759[73], NewRegExp(RX9, ".", "g"), ((V)("$&$&")));
}
if ((!SEqN(GetLen(h_752), 6D) && !SEqN(GetLen(h_752), 8D))) {
return V.Null;
}
c_749 = Arr(((V)(ParseInt(InvokeC(h_752, "slice", ref _mc759[74], ((V)(0D)), ((V)(2D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(h_752, "slice", ref _mc759[75], ((V)(2D)), ((V)(4D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(h_752, "slice", ref _mc759[76], ((V)(4D)), ((V)(6D))), ((V)(16D))))));
if (SEqN(GetLen(h_752), 8D)) {
a_750 = ((V)((ParseInt(InvokeC(h_752, "slice", ref _mc759[77], ((V)(6D)), ((V)(8D))), ((V)(16D))) / 255D)));
}
} else {
if (Truthy((m_751 = InvokeC(NewRegExp(RX10, "^rgba?\\(([^)]*)\\)$", ""), "exec", ref _mc759[78], s_748)))) {
p_753 = InvokeC(InvokeC(GetI(m_751, 1), "split", ref _mc759[79], NewRegExp(RX11, "[\\s,\\/]+", "")), "filter", ref _mc759[80], GV("Boolean", ref _ic760[160]));
c_749 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc759[82], Fn((V _self761, int _argc762, V i_768, V _a765, V _a766, V _a767, V[] _rest763) => {
MC[] _mc771 = _mc;
V x_769 = default;
x_769 = (GetK(p_753, i_768) is var _t770 && Truthy(_t770) ? _t770 : ((V)("0")));
return ((V)(Round((SEqS(InvokeC(x_769, "slice", ref _mc771[81], ((V)((-1D)))), "%") ? (ParseFloat(x_769) * 2.55) : ParseFloat(x_769)))));
return default;
}, 1, "", false));
if (!GetI(p_753, 3).IsNullish) {
a_750 = ((V)((SEqS(InvokeC(GetI(p_753, 3), "slice", ref _mc759[83], ((V)((-1D)))), "%") ? (ParseFloat(GetI(p_753, 3)) / 100D) : ParseFloat(GetI(p_753, 3)))));
}
} else {
if (Truthy((m_751 = InvokeC(NewRegExp(RX12, "^hsla?\\(([^)]*)\\)$", ""), "exec", ref _mc759[84], s_748)))) {
q_754 = InvokeC(InvokeC(GetI(m_751, 1), "split", ref _mc759[85], NewRegExp(RX11, "[\\s,\\/]+", "")), "filter", ref _mc759[86], GV("Boolean", ref _ic760[161]));
H_755 = ((V)(((((ParseFloat(GetI(q_754, 0)) % 360D) + 360D) % 360D) / 360D)));
S_756 = ((V)((ParseFloat(GetI(q_754, 1)) / 100D)));
L_757 = ((V)((ParseFloat(GetI(q_754, 2)) / 100D)));
hue_758 = Fn((V _self772, int _argc773, V t_779, V _a776, V _a777, V _a778, V[] _rest774) => {
V Q_780 = default;
V P_781 = default;
t_779 = ((V)((ToNum(Add(t_779, ((V)(1D)))) % 1D)));
Q_780 = ((V)((LtN(L_757, 0.5) ? (ToNum(L_757) * ToNum(Add(((V)(1D)), S_756))) : (ToNum(Add(L_757, S_756)) - (ToNum(L_757) * ToNum(S_756))))));
P_781 = ((V)(((2D * ToNum(L_757)) - ToNum(Q_780))));
return (LtN(t_779, (1D / 6D)) ? Add(P_781, ((V)((((ToNum(Q_780) - ToNum(P_781)) * 6D) * ToNum(t_779))))) : (LtN(t_779, 0.5) ? Q_780 : (LtN(t_779, (2D / 3D)) ? Add(P_781, ((V)((((ToNum(Q_780) - ToNum(P_781)) * ((2D / 3D) - ToNum(t_779))) * 6D)))) : P_781)));
return default;
}, 1, "", false);
c_749 = InvokeC(Arr(Call(hue_758, V.Undef, Add(H_755, ((V)((1D / 3D))))), Call(hue_758, V.Undef, H_755), Call(hue_758, V.Undef, ((V)((ToNum(H_755) - (1D / 3D)))))), "map", ref _mc759[87], Fn((V _self782, int _argc783, V x_789, V _a786, V _a787, V _a788, V[] _rest784) => {
return ((V)(Round((ToNum(x_789) * 255D))));
return default;
}, 1, "", false));
if (!GetI(q_754, 3).IsNullish) {
a_750 = ((V)((SEqS(InvokeC(GetI(q_754, 3), "slice", ref _mc759[88], ((V)((-1D)))), "%") ? (ParseFloat(GetI(q_754, 3)) / 100D) : ParseFloat(GetI(q_754, 3)))));
}
}
}
}
}
if (Truthy(((!(Truthy(c_749)) ? V.True : V.False) is var _t798 && Truthy(_t798) ? _t798 : InvokeC(c_749, "some", ref _mc759[89], Fn((V _self790, int _argc791, V x_797, V _a794, V _a795, V _a796, V[] _rest792) => {
return (!SEq(x_797, x_797) ? V.True : V.False);
return default;
}, 1, "", false))))) {
return V.Null;
}
c_749 = InvokeC(c_749, "map", ref _mc759[90], Fn((V _self799, int _argc800, V x_806, V _a803, V _a804, V _a805, V[] _rest801) => {
return ((V)(Max(0D, Min(255D, ToNum(x_806)))));
return default;
}, 1, "", false));
return ((V)(((GeN(a_750, 1D) || !SEq(a_750, a_750)) ? JsStrBuf.Begin().S("rgb(").V(InvokeC(c_749, "join", ref _mc759[91], ((V)(", ")))).S(")").End() : JsStrBuf.Begin().S("rgba(").V(InvokeC(c_749, "join", ref _mc759[92], ((V)(", ")))).S(", ").N(Max(0D, ToNum(a_750))).S(")").End())));
return default;
}, 1, "cssColor", false);
computed_67 = Fn((V _self807, int _argc808, V el_814, V k_815, V _a812, V _a813, V[] _rest809) => {
MC[] _mc822 = _mc;
IC[] _ic821 = _ic;
V v_816 = default;
V u_817 = default;
V n_818 = default;
V w_819 = default;
v_816 = Call(specified_65, V.Undef, el_814, k_815);
if (SEqS(k_815, "display")) {
return (Truthy(((SEqS(v_816, "none") ? V.True : V.False) is var _t824 && Truthy(_t824) ? _t824 : (GetC(root_8, "__cssHidden", ref _ic821[162]) is var _t823 && !Truthy(_t823) ? _t823 : InvokeC(root_8, "__cssHidden", ref _mc822[93], el_814)))) ? ((V)("none")) : (v_816 is var _t820 && Truthy(_t820) ? _t820 : ((V)("inline"))));
}
if (v_816.IsNullish) {
v_816 = GetK(CS_DEF_61, k_815);
}
if (Truthy(GetK(CS_PAINT_62, k_815))) {
if (SEqS(InvokeC(v_816, "toLowerCase", ref _mc822[94]), "currentcolor")) {
return Call(computed_67, V.Undef, el_814, ((V)("color")));
}
u_817 = InvokeC(NewRegExp(RX13, "^url\\(\\s*[\"']?([^\"')]+)[\"']?\\s*\\)", ""), "exec", ref _mc822[95], v_816);
if (Truthy(u_817)) {
return ((V)(JsStrBuf.Begin().S("url(\"").V(GetI(u_817, 1)).S("\")").End()));
}
if (SEqS(v_816, "none")) {
return ((V)("none"));
}
return (Call(cssColor_66, V.Undef, v_816) is var _t825 && Truthy(_t825) ? _t825 : v_816);
}
if (Truthy(GetK(CS_NUM_63, k_815))) {
n_818 = ((V)((SEqS(InvokeC(v_816, "slice", ref _mc822[96], ((V)((-1D)))), "%") ? (ParseFloat(v_816) / 100D) : ParseFloat(v_816))));
return ((V)(ToStrS(((V)((!SEq(n_818, n_818) ? 1D : Max(0D, Min(1D, ToNum(n_818)))))))));
}
if (SEqS(k_815, "strokeWidth")) {
w_819 = ((V)(ParseFloat(v_816)));
return ((V)(JsStrBuf.Begin().V((!SEq(w_819, w_819) ? ((V)(1D)) : w_819)).S("px").End()));
}
return v_816;
return default;
}, 2, "computed", false);
CStyle_68 = Fn((V _self826, int _argc827, V el_833, V _a830, V _a831, V _a832, V[] _rest828) => {
MC[] _mc839 = _mc;
IC[] _ic836 = _ic;
V st_834 = default;
V k_835 = default;
Object_defineProperty(_self826, ((V)("_el")), Lit(ref _sh[15], _ln[15], el_833, (false ? V.True : V.False)));
st_834 = (el_833 is var _t837 && !Truthy(_t837) ? _t837 : GetC(el_833, "style", ref _ic836[163]));
if (Truthy(st_834)) {
{
foreach (V _k838 in ForInKeys(st_834)) {
k_835 = _k838;
if (Truthy((InvokeC(GetC(GetC(GV("Object", ref _ic836[164]), "prototype", ref _ic836[165]), "hasOwnProperty", ref _ic836[166]), "call", ref _mc839[97], st_834, k_835) is var _t840 && !Truthy(_t840) ? _t840 : (!(Truthy(InvokeC(GetC(GetC(GV("Object", ref _ic836[167]), "prototype", ref _ic836[168]), "hasOwnProperty", ref _ic836[169]), "call", ref _mc839[98], CS_DEF_61, k_835))) ? V.True : V.False)))) {
SetK(_self826, k_835, GetK(st_834, k_835));
}
}
}
}
return default;
}, 1, "CStyle", false);
Mat_69 = Fn((V _self841, int _argc842, V a_848, V b_849, V c_850, V d_851, V[] _rest843) => {
IC[] _ic854 = _ic;
V e_852 = default;
V f_853 = default;
e_852 = (_argc842 > 4 ? _rest843[0] : V.Undef);
f_853 = (_argc842 > 5 ? _rest843[1] : V.Undef);
SetC(_self841, "a", a_848, ref _ic854[170]);
SetC(_self841, "b", b_849, ref _ic854[171]);
SetC(_self841, "c", c_850, ref _ic854[172]);
SetC(_self841, "d", d_851, ref _ic854[173]);
SetC(_self841, "e", e_852, ref _ic854[174]);
SetC(_self841, "f", f_853, ref _ic854[175]);
return default;
}, 6, "Mat", false);
Pt_70 = Fn((V _self855, int _argc856, V x_862, V y_863, V _a860, V _a861, V[] _rest857) => {
IC[] _ic865 = _ic;
SetC(_self855, "x", (((V)(ToNum(x_862))) is var _t864 && Truthy(_t864) ? _t864 : ((V)(0D))), ref _ic865[176]);
SetC(_self855, "y", (((V)(ToNum(y_863))) is var _t866 && Truthy(_t866) ? _t866 : ((V)(0D))), ref _ic865[177]);
SetC(_self855, "z", ((V)(0D)), ref _ic865[178]);
SetC(_self855, "w", ((V)(1D)), ref _ic865[179]);
return default;
}, 2, "Pt", false);
geoOf_73 = Fn((V _self867, int _argc868, V el_874, V _a871, V _a872, V _a873, V[] _rest869) => {
MC[] _mc890 = _mc;
IC[] _ic889 = _ic;
V tag_875 = default;
V key_876 = default;
V i_877 = default;
V g_878 = default;
V subs_879 = default;
V len_880 = default;
V x0_881 = default;
V y0_882 = default;
V x1_883 = default;
V y1_884 = default;
V s_885 = default;
V p_886 = default;
V n_887 = default;
V j_888 = default;
tag_875 = GetC(el_874, "localName", ref _ic889[180]);
if (SEqS(tag_875, "path")) {
key_876 = (InvokeC(el_874, "getAttribute", ref _mc890[99], ((V)("d"))) is var _t891 && Truthy(_t891) ? _t891 : ((V)("")));
} else {
if (Truthy(GetK(GEO_ATTRS_72, tag_875))) {
key_876 = ((V)(""));
{
i_877 = ((V)(0D));
while (true) {
if (!(Lt(i_877, GetLen(GetK(GEO_ATTRS_72, tag_875))))) break;
key_876 = ((V)(JsStrBuf.Begin().V(key_876).V(InvokeC(el_874, "getAttribute", ref _mc890[100], GetK(GetK(GEO_ATTRS_72, tag_875), i_877))).S(",").End()));
PostInc(ref i_877, 1D);
}
}
} else {
return V.Null;
}
}
g_878 = GetC(el_874, "__geo", ref _ic889[181]);
if (Truthy((g_878 is var _t893 && !Truthy(_t893) ? _t893 : (SEq(GetC(g_878, "key", ref _ic889[182]), key_876) ? V.True : V.False)))) {
return g_878;
}
subs_879 = (SEqS(tag_875, "path") ? Call(pathSubs_75, V.Undef, key_876) : Call(shapeSubs_74, V.Undef, el_874, tag_875));
len_880 = ((V)(0D));
x0_881 = ((V)(double.PositiveInfinity));
y0_882 = ((V)(double.PositiveInfinity));
x1_883 = ((V)((-double.PositiveInfinity)));
y1_884 = ((V)((-double.PositiveInfinity)));
{
s_885 = ((V)(0D));
while (true) {
if (!(Lt(s_885, GetLen(subs_879)))) break;
p_886 = GetC(GetK(subs_879, s_885), "p", ref _ic889[183]);
n_887 = GetLen(p_886);
{
j_888 = ((V)(0D));
while (true) {
if (!(Lt(j_888, n_887))) break;
if (Lt(GetK(p_886, j_888), x0_881)) {
x0_881 = GetK(p_886, j_888);
}
if (Gt(GetK(p_886, j_888), x1_883)) {
x1_883 = GetK(p_886, j_888);
}
if (Lt(GetK(p_886, Add(j_888, ((V)(1D)))), y0_882)) {
y0_882 = GetK(p_886, Add(j_888, ((V)(1D))));
}
if (Gt(GetK(p_886, Add(j_888, ((V)(1D)))), y1_884)) {
y1_884 = GetK(p_886, Add(j_888, ((V)(1D))));
}
if (GeN(j_888, 2D)) {
len_880 = Add(len_880, ((V)(Hypot((ToNum(GetK(p_886, j_888)) - ToNum(GetIdx(p_886, (ToNum(j_888) - 2D)))), (ToNum(GetK(p_886, Add(j_888, ((V)(1D))))) - ToNum(GetIdx(p_886, (ToNum(j_888) - 1D))))))));
}
j_888 = Add(j_888, ((V)(2D)));
}
}
if (Truthy((GetC(GetK(subs_879, s_885), "closed", ref _ic889[184]) is var _t896 && !Truthy(_t896) ? _t896 : (GeN(n_887, 4D) ? V.True : V.False)))) {
len_880 = Add(len_880, ((V)(Hypot((ToNum(GetI(p_886, 0)) - ToNum(GetIdx(p_886, (ToNum(n_887) - 2D)))), (ToNum(GetI(p_886, 1)) - ToNum(GetIdx(p_886, (ToNum(n_887) - 1D))))))));
}
PostInc(ref s_885, 1D);
}
}
g_878 = Lit(ref _sh[16], _ln[16], key_876, subs_879, len_880, x0_881, y0_882, x1_883, y1_884, (SEqS(Call(computed_67, V.Undef, el_874, ((V)("fillRule"))), "evenodd") ? V.True : V.False));
SetC(el_874, "__geo", g_878, ref _ic889[185]);
return g_878;
return default;
}, 1, "geoOf", false);
shapeSubs_74 = FnTup((V _self897, int _argc898, V el_904, V tag_905, V _a902, V _a903, V[] _rest899) => {
MC[] _mc937 = _mc;
IC[] _ic954 = _ic;
V num_906 = default;
V p_907 = default;
V N_908 = default;
V i_909 = default;
V cx_910 = default;
V cy_911 = default;
V rx_912 = default;
V ry_913 = default;
V t_914 = default;
V x_915 = default;
V y_916 = default;
V w_917 = default;
V h_918 = default;
V rX_919 = default;
V rY_920 = default;
V ax_921 = default;
V ay_922 = default;
V corner_923 = default;
V v_924 = default;
num_906 = Fn((V _self925, int _argc926, V k_932, V _a929, V _a930, V _a931, V[] _rest927) => {
MC[] _mc933 = _mc;
return (((V)(ParseFloat((InvokeC(el_904, "getAttribute", ref _mc933[101], k_932) is var _t934 && Truthy(_t934) ? _t934 : ((V)("0")))))) is var _t935 && Truthy(_t935) ? _t935 : ((V)(0D)));
return default;
}, 1, "", false);
p_907 = Arr();
N_908 = ((V)(32D));
if ((SEqS(tag_905, "circle") || SEqS(tag_905, "ellipse"))) {
cx_910 = Call(num_906, V.Undef, ((V)("cx")));
cy_911 = Call(num_906, V.Undef, ((V)("cy")));
rx_912 = (SEqS(tag_905, "circle") ? Call(num_906, V.Undef, ((V)("r"))) : Call(num_906, V.Undef, ((V)("rx"))));
ry_913 = (SEqS(tag_905, "circle") ? rx_912 : Call(num_906, V.Undef, ((V)("ry"))));
if ((!(GtN(rx_912, 0D)) || !(GtN(ry_913, 0D)))) {
return Tup.Of(Arr());
}
{
i_909 = ((V)(0D));
while (true) {
if (!(Lt(i_909, N_908))) break;
t_914 = ((V)((((2D * System.Math.PI) * ToNum(i_909)) / ToNum(N_908))));
InvokeC(p_907, "push", ref _mc937[102], Add(cx_910, ((V)((ToNum(rx_912) * FdLibm.Cos(ToNum(t_914)))))), Add(cy_911, ((V)((ToNum(ry_913) * FdLibm.Sin(ToNum(t_914)))))));
PostInc(ref i_909, 1D);
}
}
return new Tup(Lit(ref _sh[17], _ln[17], p_907, (true ? V.True : V.False)));
}
if (SEqS(tag_905, "rect")) {
x_915 = Call(num_906, V.Undef, ((V)("x")));
y_916 = Call(num_906, V.Undef, ((V)("y")));
w_917 = Call(num_906, V.Undef, ((V)("width")));
h_918 = Call(num_906, V.Undef, ((V)("height")));
rX_919 = InvokeC(el_904, "getAttribute", ref _mc937[103], ((V)("rx")));
rY_920 = InvokeC(el_904, "getAttribute", ref _mc937[104], ((V)("ry")));
if ((!(GtN(w_917, 0D)) || !(GtN(h_918, 0D)))) {
return Tup.Of(Arr());
}
ax_921 = ((V)(Min((ToNum(w_917) / 2D), Max(0D, ToNum((((V)(ParseFloat((!rX_919.IsNullish ? rX_919 : rY_920)))) is var _t938 && Truthy(_t938) ? _t938 : ((V)(0D))))))));
ay_922 = ((V)(Min((ToNum(h_918) / 2D), Max(0D, ToNum((((V)(ParseFloat((!rY_920.IsNullish ? rY_920 : rX_919)))) is var _t939 && Truthy(_t939) ? _t939 : ((V)(0D))))))));
if ((!(Truthy(ax_921)) || !(Truthy(ay_922)))) {
return new Tup(Lit(ref _sh[18], _ln[18], Arr(x_915, y_916, Add(x_915, w_917), y_916, Add(x_915, w_917), Add(y_916, h_918), x_915, Add(y_916, h_918)), (true ? V.True : V.False)));
}
corner_923 = Fn((V _self940, int _argc941, V cx2_947, V cy2_948, V a0_949, V _a946, V[] _rest942) => {
MC[] _mc953 = _mc;
V k_950 = default;
V t2_951 = default;
{
k_950 = ((V)(0D));
while (true) {
if (!(LeN(k_950, 4D))) break;
t2_951 = Add(a0_949, ((V)((((System.Math.PI / 2D) * ToNum(k_950)) / 4D))));
InvokeC(p_907, "push", ref _mc953[105], Add(cx2_947, ((V)((ToNum(ax_921) * FdLibm.Cos(ToNum(t2_951)))))), Add(cy2_948, ((V)((ToNum(ay_922) * FdLibm.Sin(ToNum(t2_951)))))));
PostInc(ref k_950, 1D);
}
}
return default;
}, 3, "", false);
Call(corner_923, V.Undef, ((V)((ToNum(Add(x_915, w_917)) - ToNum(ax_921)))), Add(y_916, ay_922), ((V)(((-System.Math.PI) / 2D))));
Call(corner_923, V.Undef, ((V)((ToNum(Add(x_915, w_917)) - ToNum(ax_921)))), ((V)((ToNum(Add(y_916, h_918)) - ToNum(ay_922)))), ((V)(0D)));
Call(corner_923, V.Undef, Add(x_915, ax_921), ((V)((ToNum(Add(y_916, h_918)) - ToNum(ay_922)))), ((V)((System.Math.PI / 2D))));
Call(corner_923, V.Undef, Add(x_915, ax_921), Add(y_916, ay_922), ((V)(System.Math.PI)));
return new Tup(Lit(ref _sh[19], _ln[19], p_907, (true ? V.True : V.False)));
}
if (SEqS(tag_905, "line")) {
return new Tup(Lit(ref _sh[20], _ln[20], Arr(Call(num_906, V.Undef, ((V)("x1"))), Call(num_906, V.Undef, ((V)("y1"))), Call(num_906, V.Undef, ((V)("x2"))), Call(num_906, V.Undef, ((V)("y2")))), (false ? V.True : V.False)));
}
v_924 = InvokeC(InvokeC(InvokeC((InvokeC(el_904, "getAttribute", ref _mc937[106], ((V)("points"))) is var _t955 && Truthy(_t955) ? _t955 : ((V)(""))), "split", ref _mc937[107], NewRegExp(RX5, "[\\s,]+", "")), "filter", ref _mc937[108], GV("Boolean", ref _ic954[187])), "map", ref _mc937[109], GV("Number", ref _ic954[186]));
if (NumTruthy((ToNum(GetLen(v_924)) % 2D))) {
InvokeC(v_924, "pop", ref _mc937[110]);
}
return (GeN(GetLen(v_924), 4D) ? new Tup(Lit(ref _sh[21], _ln[21], v_924, (SEqS(tag_905, "polygon") ? V.True : V.False))) : Tup.Of(Arr()));
return default;
}, 2, "shapeSubs", false);
pathSubs_75 = Fn((V _self956, int _argc957, V d_963, V _a960, V _a961, V _a962, V[] _rest958) => {
MC[] _mc1006 = _mc;
IC[] _ic1034 = _ic;
V tk_964 = default;
V i_965 = default;
V cmd_966 = default;
V subs_967 = default;
V cur_968 = default;
V x_969 = default;
V y_970 = default;
V sx_971 = default;
V sy_972 = default;
V lcx_973 = default;
V lcy_974 = default;
V lqx_975 = default;
V lqy_976 = default;
V n_977 = default;
V start_978 = default;
V to_979 = default;
V C_980 = default;
V rel_981 = default;
V ox_982 = default;
V oy_983 = default;
V k_984 = default;
V c1x_985 = default;
V c1y_986 = default;
V c2x_987 = default;
V c2y_988 = default;
V ex_989 = default;
V ey_990 = default;
V t_991 = default;
V u_992 = default;
V qx_993 = default;
V qy_994 = default;
V qex_995 = default;
V qey_996 = default;
V t3_997 = default;
V u3_998 = default;
V rx_999 = default;
V ry_1000 = default;
V ang_1001 = default;
V fa_1002 = default;
V fs_1003 = default;
V ax_1004 = default;
V ay_1005 = default;
tk_964 = (InvokeC(d_963, "match", ref _mc1006[111], NewRegExp(RX3, "[a-zA-Z]|[-+]?(?:\\d*\\.\\d+|\\d+\\.?)(?:[eE][-+]?\\d+)?", "g")) is var _t1007 && Truthy(_t1007) ? _t1007 : Arr());
i_965 = ((V)(0D));
cmd_966 = ((V)(""));
subs_967 = Arr();
cur_968 = V.Null;
x_969 = ((V)(0D));
y_970 = ((V)(0D));
sx_971 = ((V)(0D));
sy_972 = ((V)(0D));
lcx_973 = V.Null;
lcy_974 = ((V)(0D));
lqx_975 = V.Null;
lqy_976 = ((V)(0D));
n_977 = Fn((V _self1008, int _argc1009, V _a1011, V _a1012, V _a1013, V _a1014, V[] _rest1010) => {
return ((V)(ToNum(GetIdx(tk_964, PostInc(ref i_965, 1D)))));
return default;
}, 0, "", false);
start_978 = Fn((V _self1015, int _argc1016, V _a1018, V _a1019, V _a1020, V _a1021, V[] _rest1017) => {
MC[] _mc1022 = _mc;
cur_968 = Lit(ref _sh[22], _ln[22], Arr(x_969, y_970), (false ? V.True : V.False));
PushC(subs_967, ref _mc1022[112], cur_968);
return default;
}, 0, "", false);
to_979 = Fn((V _self1023, int _argc1024, V nx_1030, V ny_1031, V _a1028, V _a1029, V[] _rest1025) => {
MC[] _mc1033 = _mc;
IC[] _ic1032 = _ic;
if (!(Truthy(cur_968))) {
Call(start_978, V.Undef);
}
InvokeC(GetC(cur_968, "p", ref _ic1032[188]), "push", ref _mc1033[113], nx_1030, ny_1031);
return default;
}, 2, "", false);
while (Lt(i_965, GetLen(tk_964))) {
if (Truthy(InvokeC(NewRegExp(RX4, "[a-zA-Z]", ""), "test", ref _mc1006[114], GetK(tk_964, i_965)))) {
cmd_966 = GetIdx(tk_964, PostInc(ref i_965, 1D));
}
C_980 = InvokeC(cmd_966, "toUpperCase", ref _mc1006[115]);
rel_981 = (!SEq(cmd_966, C_980) ? V.True : V.False);
ox_982 = (Truthy(rel_981) ? x_969 : ((V)(0D)));
oy_983 = (Truthy(rel_981) ? y_970 : ((V)(0D)));
if (SEqS(C_980, "Z")) {
if (Truthy(cur_968)) {
SetC(cur_968, "closed", (true ? V.True : V.False), ref _ic1034[189]);
cur_968 = V.Null;
}
x_969 = sx_971;
y_970 = sy_972;
lcx_973 = (lqx_975 = V.Null);
if ((Lt(i_965, GetLen(tk_964)) && !(Truthy(InvokeC(NewRegExp(RX4, "[a-zA-Z]", ""), "test", ref _mc1006[116], GetK(tk_964, i_965)))))) {
PostInc(ref i_965, 1D);
}
continue;
}
if (Ge(i_965, GetLen(tk_964))) {
break;
}
if (SEqS(C_980, "M")) {
x_969 = Add(ox_982, Call(n_977, V.Undef));
y_970 = Add(oy_983, Call(n_977, V.Undef));
sx_971 = x_969;
sy_972 = y_970;
Call(start_978, V.Undef);
cmd_966 = ((V)((Truthy(rel_981) ? "l" : "L")));
lcx_973 = (lqx_975 = V.Null);
continue;
}
if (SEqS(C_980, "L")) {
x_969 = Add(ox_982, Call(n_977, V.Undef));
y_970 = Add(oy_983, Call(n_977, V.Undef));
Call(to_979, V.Undef, x_969, y_970);
lcx_973 = (lqx_975 = V.Null);
continue;
}
if (SEqS(C_980, "H")) {
x_969 = Add(ox_982, Call(n_977, V.Undef));
Call(to_979, V.Undef, x_969, y_970);
lcx_973 = (lqx_975 = V.Null);
continue;
}
if (SEqS(C_980, "V")) {
y_970 = Add(oy_983, Call(n_977, V.Undef));
Call(to_979, V.Undef, x_969, y_970);
lcx_973 = (lqx_975 = V.Null);
continue;
}
if ((SEqS(C_980, "C") || SEqS(C_980, "S"))) {

if (SEqS(C_980, "C")) {
c1x_985 = Add(ox_982, Call(n_977, V.Undef));
c1y_986 = Add(oy_983, Call(n_977, V.Undef));
} else {
c1x_985 = (!lcx_973.IsNullish ? ((V)(((2D * ToNum(x_969)) - ToNum(lcx_973)))) : x_969);
c1y_986 = (!lcx_973.IsNullish ? ((V)(((2D * ToNum(y_970)) - ToNum(lcy_974)))) : y_970);
}
c2x_987 = Add(ox_982, Call(n_977, V.Undef));
c2y_988 = Add(oy_983, Call(n_977, V.Undef));
ex_989 = Add(ox_982, Call(n_977, V.Undef));
ey_990 = Add(oy_983, Call(n_977, V.Undef));
{
k_984 = ((V)(1D));
while (true) {
if (!(LeN(k_984, 8D))) break;
t_991 = ((V)((ToNum(k_984) / 8D)));
u_992 = ((V)((1D - ToNum(t_991))));
Call(to_979, V.Undef, ((V)(((((((ToNum(u_992) * ToNum(u_992)) * ToNum(u_992)) * ToNum(x_969)) + ((((3D * ToNum(u_992)) * ToNum(u_992)) * ToNum(t_991)) * ToNum(c1x_985))) + ((((3D * ToNum(u_992)) * ToNum(t_991)) * ToNum(t_991)) * ToNum(c2x_987))) + (((ToNum(t_991) * ToNum(t_991)) * ToNum(t_991)) * ToNum(ex_989))))), ((V)(((((((ToNum(u_992) * ToNum(u_992)) * ToNum(u_992)) * ToNum(y_970)) + ((((3D * ToNum(u_992)) * ToNum(u_992)) * ToNum(t_991)) * ToNum(c1y_986))) + ((((3D * ToNum(u_992)) * ToNum(t_991)) * ToNum(t_991)) * ToNum(c2y_988))) + (((ToNum(t_991) * ToNum(t_991)) * ToNum(t_991)) * ToNum(ey_990))))));
PostInc(ref k_984, 1D);
}
}
lcx_973 = c2x_987;
lcy_974 = c2y_988;
lqx_975 = V.Null;
x_969 = ex_989;
y_970 = ey_990;
continue;
}
if ((SEqS(C_980, "Q") || SEqS(C_980, "T"))) {

if (SEqS(C_980, "Q")) {
qx_993 = Add(ox_982, Call(n_977, V.Undef));
qy_994 = Add(oy_983, Call(n_977, V.Undef));
} else {
qx_993 = (!lqx_975.IsNullish ? ((V)(((2D * ToNum(x_969)) - ToNum(lqx_975)))) : x_969);
qy_994 = (!lqx_975.IsNullish ? ((V)(((2D * ToNum(y_970)) - ToNum(lqy_976)))) : y_970);
}
qex_995 = Add(ox_982, Call(n_977, V.Undef));
qey_996 = Add(oy_983, Call(n_977, V.Undef));
{
k_984 = ((V)(1D));
while (true) {
if (!(LeN(k_984, 6D))) break;
t3_997 = ((V)((ToNum(k_984) / 6D)));
u3_998 = ((V)((1D - ToNum(t3_997))));
Call(to_979, V.Undef, ((V)(((((ToNum(u3_998) * ToNum(u3_998)) * ToNum(x_969)) + (((2D * ToNum(u3_998)) * ToNum(t3_997)) * ToNum(qx_993))) + ((ToNum(t3_997) * ToNum(t3_997)) * ToNum(qex_995))))), ((V)(((((ToNum(u3_998) * ToNum(u3_998)) * ToNum(y_970)) + (((2D * ToNum(u3_998)) * ToNum(t3_997)) * ToNum(qy_994))) + ((ToNum(t3_997) * ToNum(t3_997)) * ToNum(qey_996))))));
PostInc(ref k_984, 1D);
}
}
lqx_975 = qx_993;
lqy_976 = qy_994;
lcx_973 = V.Null;
x_969 = qex_995;
y_970 = qey_996;
continue;
}
if (SEqS(C_980, "A")) {
rx_999 = Call(n_977, V.Undef);
ry_1000 = Call(n_977, V.Undef);
ang_1001 = Call(n_977, V.Undef);
fa_1002 = Call(n_977, V.Undef);
fs_1003 = Call(n_977, V.Undef);
ax_1004 = Add(ox_982, Call(n_977, V.Undef));
ay_1005 = Add(oy_983, Call(n_977, V.Undef));
if (!(Truthy(cur_968))) {
Call(start_978, V.Undef);
}
Call(arcFlat_76, V.Undef, GetC(cur_968, "p", ref _ic1034[190]), x_969, y_970, rx_999, ry_1000, ang_1001, (!(!(Truthy(fa_1002))) ? V.True : V.False), (!(!(Truthy(fs_1003))) ? V.True : V.False), ax_1004, ay_1005);
x_969 = ax_1004;
y_970 = ay_1005;
lcx_973 = (lqx_975 = V.Null);
continue;
}
PostInc(ref i_965, 1D);
}
return subs_967;
return default;
}, 1, "pathSubs", false);
arcFlat_76 = Fn((V _self1037, int _argc1038, V @out_1044, V x1_1045, V y1_1046, V rx_1047, V[] _rest1039) => {
MC[] _mc1078 = _mc;
V r_1054 = default;
V cs_1055 = default;
V sn_1056 = default;
V dx_1057 = default;
V dy_1058 = default;
V xp_1059 = default;
V yp_1060 = default;
V lam_1061 = default;
V s_1062 = default;
V num_1063 = default;
V den_1064 = default;
V co_1065 = default;
V cxp_1066 = default;
V cyp_1067 = default;
V cx_1068 = default;
V cy_1069 = default;
V ang_1070 = default;
V t1_1071 = default;
V dt_1072 = default;
V steps_1073 = default;
V i_1074 = default;
V t_1075 = default;
V ex_1076 = default;
V ey_1077 = default;
V ry_1048 = default;
V phi_1049 = default;
V fa_1050 = default;
V fs_1051 = default;
V x2_1052 = default;
V y2_1053 = default;
ry_1048 = (_argc1038 > 4 ? _rest1039[0] : V.Undef);
phi_1049 = (_argc1038 > 5 ? _rest1039[1] : V.Undef);
fa_1050 = (_argc1038 > 6 ? _rest1039[2] : V.Undef);
fs_1051 = (_argc1038 > 7 ? _rest1039[3] : V.Undef);
x2_1052 = (_argc1038 > 8 ? _rest1039[4] : V.Undef);
y2_1053 = (_argc1038 > 9 ? _rest1039[5] : V.Undef);
if ((SEq(x1_1045, x2_1052) && SEq(y1_1046, y2_1053))) {
return default;
}
rx_1047 = ((V)(System.Math.Abs(ToNum(rx_1047))));
ry_1048 = ((V)(System.Math.Abs(ToNum(ry_1048))));
if ((!(Truthy(rx_1047)) || !(Truthy(ry_1048)))) {
InvokeC(@out_1044, "push", ref _mc1078[117], x2_1052, y2_1053);
return default;
}
r_1054 = ((V)(((ToNum(phi_1049) * System.Math.PI) / 180D)));
cs_1055 = ((V)(FdLibm.Cos(ToNum(r_1054))));
sn_1056 = ((V)(FdLibm.Sin(ToNum(r_1054))));
dx_1057 = ((V)(((ToNum(x1_1045) - ToNum(x2_1052)) / 2D)));
dy_1058 = ((V)(((ToNum(y1_1046) - ToNum(y2_1053)) / 2D)));
xp_1059 = ((V)(((ToNum(cs_1055) * ToNum(dx_1057)) + (ToNum(sn_1056) * ToNum(dy_1058)))));
yp_1060 = ((V)((((-ToNum(sn_1056)) * ToNum(dx_1057)) + (ToNum(cs_1055) * ToNum(dy_1058)))));
lam_1061 = ((V)((((ToNum(xp_1059) * ToNum(xp_1059)) / (ToNum(rx_1047) * ToNum(rx_1047))) + ((ToNum(yp_1060) * ToNum(yp_1060)) / (ToNum(ry_1048) * ToNum(ry_1048))))));
if (GtN(lam_1061, 1D)) {
s_1062 = ((V)(System.Math.Sqrt(ToNum(lam_1061))));
rx_1047 = ((V)((ToNum(rx_1047) * ToNum(s_1062))));
ry_1048 = ((V)((ToNum(ry_1048) * ToNum(s_1062))));
}
num_1063 = ((V)((((((ToNum(rx_1047) * ToNum(rx_1047)) * ToNum(ry_1048)) * ToNum(ry_1048)) - (((ToNum(rx_1047) * ToNum(rx_1047)) * ToNum(yp_1060)) * ToNum(yp_1060))) - (((ToNum(ry_1048) * ToNum(ry_1048)) * ToNum(xp_1059)) * ToNum(xp_1059)))));
den_1064 = ((V)(((((ToNum(rx_1047) * ToNum(rx_1047)) * ToNum(yp_1060)) * ToNum(yp_1060)) + (((ToNum(ry_1048) * ToNum(ry_1048)) * ToNum(xp_1059)) * ToNum(xp_1059)))));
co_1065 = ((V)(((Truthy(den_1064) ? System.Math.Sqrt(Max(0D, (ToNum(num_1063) / ToNum(den_1064)))) : 0D) * (SEq(fa_1050, fs_1051) ? (-1D) : 1D))));
cxp_1066 = ((V)((((ToNum(co_1065) * ToNum(rx_1047)) * ToNum(yp_1060)) / ToNum(ry_1048))));
cyp_1067 = ((V)(((((-ToNum(co_1065)) * ToNum(ry_1048)) * ToNum(xp_1059)) / ToNum(rx_1047))));
cx_1068 = ((V)((((ToNum(cs_1055) * ToNum(cxp_1066)) - (ToNum(sn_1056) * ToNum(cyp_1067))) + (ToNum(Add(x1_1045, x2_1052)) / 2D))));
cy_1069 = ((V)((((ToNum(sn_1056) * ToNum(cxp_1066)) + (ToNum(cs_1055) * ToNum(cyp_1067))) + (ToNum(Add(y1_1046, y2_1053)) / 2D))));
ang_1070 = Fn((V _self1079, int _argc1080, V ux_1086, V uy_1087, V vx_1088, V vy_1089, V[] _rest1081) => {
return ((V)(FdLibm.Atan2(((ToNum(ux_1086) * ToNum(vy_1089)) - (ToNum(uy_1087) * ToNum(vx_1088))), ((ToNum(ux_1086) * ToNum(vx_1088)) + (ToNum(uy_1087) * ToNum(vy_1089))))));
return default;
}, 4, "", false);
t1_1071 = Call(ang_1070, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(((ToNum(xp_1059) - ToNum(cxp_1066)) / ToNum(rx_1047)))), ((V)(((ToNum(yp_1060) - ToNum(cyp_1067)) / ToNum(ry_1048)))));
dt_1072 = Call(ang_1070, V.Undef, ((V)(((ToNum(xp_1059) - ToNum(cxp_1066)) / ToNum(rx_1047)))), ((V)(((ToNum(yp_1060) - ToNum(cyp_1067)) / ToNum(ry_1048)))), ((V)((((-ToNum(xp_1059)) - ToNum(cxp_1066)) / ToNum(rx_1047)))), ((V)((((-ToNum(yp_1060)) - ToNum(cyp_1067)) / ToNum(ry_1048)))));
if ((!(Truthy(fs_1051)) && GtN(dt_1072, 0D))) {
dt_1072 = ((V)((ToNum(dt_1072) - (2D * System.Math.PI))));
} else {
if (Truthy((fs_1051 is var _t1090 && !Truthy(_t1090) ? _t1090 : (LtN(dt_1072, 0D) ? V.True : V.False)))) {
dt_1072 = Add(dt_1072, ((V)((2D * System.Math.PI))));
}
}
steps_1073 = ((V)(Max(2D, System.Math.Ceiling((System.Math.Abs(ToNum(dt_1072)) / (System.Math.PI / 8D))))));
{
i_1074 = ((V)(1D));
while (true) {
if (!(Lt(i_1074, steps_1073))) break;
t_1075 = Add(t1_1071, ((V)(((ToNum(dt_1072) * ToNum(i_1074)) / ToNum(steps_1073)))));
ex_1076 = ((V)((ToNum(rx_1047) * FdLibm.Cos(ToNum(t_1075)))));
ey_1077 = ((V)((ToNum(ry_1048) * FdLibm.Sin(ToNum(t_1075)))));
InvokeC(@out_1044, "push", ref _mc1078[118], Add(((V)(((ToNum(cs_1055) * ToNum(ex_1076)) - (ToNum(sn_1056) * ToNum(ey_1077))))), cx_1068), Add(((V)(((ToNum(sn_1056) * ToNum(ex_1076)) + (ToNum(cs_1055) * ToNum(ey_1077))))), cy_1069));
PostInc(ref i_1074, 1D);
}
}
InvokeC(@out_1044, "push", ref _mc1078[119], x2_1052, y2_1053);
return default;
}, 10, "arcFlat", false);
Ctx2D_78 = Fn((V _self1092, int _argc1093, V cv_1099, V _a1096, V _a1097, V _a1098, V[] _rest1094) => {
IC[] _ic1100 = _ic;
SetC(_self1092, "canvas", cv_1099, ref _ic1100[191]);
SetC(_self1092, "fillStyle", ((V)("#000")), ref _ic1100[192]);
SetC(_self1092, "globalAlpha", ((V)(1D)), ref _ic1100[193]);
return default;
}, 1, "Ctx2D", false);
install_79 = Fn((V _self1101, int _argc1102, V G_1108, V opts_1109, V _a1106, V _a1107, V[] _rest1103) => {
MC[] _mc1119 = _mc;
IC[] _ic1118 = _ic;
V html_1110 = default;
V head_1111 = default;
V body_1112 = default;
V docListeners_1113 = default;
V document_1114 = default;
V store_1115 = default;
V winListeners_1116 = default;
opts_1109 = (opts_1109 is var _t1117 && Truthy(_t1117) ? _t1117 : NewObj(0).V);
html_1110 = New(Element_18, ((V)("html")), ((V)("http://www.w3.org/1999/xhtml")));
head_1111 = New(Element_18, ((V)("head")), GetC(html_1110, "namespaceURI", ref _ic1118[194]));
body_1112 = New(Element_18, ((V)("body")), GetC(html_1110, "namespaceURI", ref _ic1118[195]));
SetC(html_1110, "__isRoot", (true ? V.True : V.False), ref _ic1118[196]);
InvokeC(html_1110, "appendChild", ref _mc1119[120], head_1111);
InvokeC(html_1110, "appendChild", ref _mc1119[121], body_1112);
docListeners_1113 = NewObj(0).V;
document_1114 = Lit(ref _sh[24], _ln[24], ((V)(9D)), ((V)("complete")), html_1110, head_1111, body_1112, (false ? V.True : V.False), ((V)("visible")), Lit(ref _sh[23], _ln[23], InvokeC(GV("Promise", ref _ic1118[197]), "resolve", ref _mc1119[122])), Fn((V _self1120, int _argc1121, V ns_1127, V tag_1128, V _a1125, V _a1126, V[] _rest1122) => {
return New(Element_18, tag_1128, ns_1127);
return default;
}, 2, "createElementNS", false), Fn((V _self1129, int _argc1130, V tag_1136, V _a1133, V _a1134, V _a1135, V[] _rest1131) => {
MC[] _mc1137 = _mc;
return New(Element_18, InvokeC(((V)(ToStrS(tag_1136))), "toLowerCase", ref _mc1137[123]), ((V)("http://www.w3.org/1999/xhtml")));
return default;
}, 1, "createElement", false), Fn((V _self1138, int _argc1139, V t_1145, V _a1142, V _a1143, V _a1144, V[] _rest1140) => {
return New(Text_11, t_1145);
return default;
}, 1, "createTextNode", false), Fn((V _self1146, int _argc1147, V _a1149, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
return New(Fragment_12);
return default;
}, 0, "createDocumentFragment", false), Fn((V _self1153, int _argc1154, V id_1160, V _a1157, V _a1158, V _a1159, V[] _rest1155) => {
MC[] _mc1161 = _mc;
return InvokeC(html_1110, "querySelector", ref _mc1161[124], ((V)(JsStrBuf.Begin().S("#").V(id_1160).End())));
return default;
}, 1, "getElementById", false), Fn((V _self1162, int _argc1163, V s_1169, V _a1166, V _a1167, V _a1168, V[] _rest1164) => {
MC[] _mc1170 = _mc;
return InvokeC(html_1110, "querySelector", ref _mc1170[125], s_1169);
return default;
}, 1, "querySelector", false), Fn((V _self1171, int _argc1172, V s_1178, V _a1175, V _a1176, V _a1177, V[] _rest1173) => {
MC[] _mc1179 = _mc;
return InvokeC(html_1110, "querySelectorAll", ref _mc1179[126], s_1178);
return default;
}, 1, "querySelectorAll", false), Fn((V _self1180, int _argc1181, V t_1187, V fn_1188, V _a1185, V _a1186, V[] _rest1182) => {
MC[] _mc1190 = _mc;
PushC(SetK(docListeners_1113, t_1187, (GetK(docListeners_1113, t_1187) is var _t1189 && Truthy(_t1189) ? _t1189 : Arr())), ref _mc1190[127], fn_1188);
return default;
}, 2, "addEventListener", false), Fn((V _self1191, int _argc1192, V _a1194, V _a1195, V _a1196, V _a1197, V[] _rest1193) => {

return default;
}, 0, "removeEventListener", false));
SetC(G_1108, "window", G_1108, ref _ic1118[198]);
SetC(G_1108, "self", G_1108, ref _ic1118[199]);
SetC(G_1108, "globalThis", G_1108, ref _ic1118[200]);
SetC(G_1108, "Node", Node_10, ref _ic1118[201]);
SetC(G_1108, "Element", SetC(G_1108, "SVGElement", SetC(G_1108, "HTMLElement", Element_18, ref _ic1118[202]), ref _ic1118[203]), ref _ic1118[204]);
SetC(G_1108, "Text", Text_11, ref _ic1118[205]);
SetC(G_1108, "DocumentFragment", Fragment_12, ref _ic1118[206]);
SetC(G_1108, "document", document_1114, ref _ic1118[207]);
SetC(G_1108, "navigator", (GetC(G_1108, "navigator", ref _ic1118[208]) is var _t1205 && Truthy(_t1205) ? _t1205 : Lit(ref _sh[25], _ln[25], ((V)("SquishRigHost")), ((V)(8D)), ((V)(4D)), ((V)(5D)), Fn((V _self1198, int _argc1199, V _a1201, V _a1202, V _a1203, V _a1204, V[] _rest1200) => {
return (false ? V.True : V.False);
return default;
}, 0, "vibrate", false))), ref _ic1118[209]);
SetC(G_1108, "location", (GetC(G_1108, "location", ref _ic1118[210]) is var _t1206 && Truthy(_t1206) ? _t1206 : Lit(ref _sh[26], _ln[26], ((V)("app:")), ((V)("app://rig/")), ((V)("")), ((V)("")), ((V)("/")))), ref _ic1118[211]);
store_1115 = NewObj(0).V;
SetC(G_1108, "localStorage", (GetC(G_1108, "localStorage", ref _ic1118[212]) is var _t1241 && Truthy(_t1241) ? _t1241 : Lit(ref _sh[27], _ln[27], Fn((V _self1207, int _argc1208, V k_1214, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
MC[] _mc1216 = _mc;
IC[] _ic1215 = _ic;
return (Truthy(InvokeC(GetC(GetC(GV("Object", ref _ic1215[213]), "prototype", ref _ic1215[214]), "hasOwnProperty", ref _ic1215[215]), "call", ref _mc1216[128], store_1115, k_1214)) ? GetK(store_1115, k_1214) : V.Null);
return default;
}, 1, "getItem", false), Fn((V _self1217, int _argc1218, V k_1224, V v_1225, V _a1222, V _a1223, V[] _rest1219) => {
SetK(store_1115, k_1224, ((V)(ToStrS(v_1225))));
return default;
}, 2, "setItem", false), Fn((V _self1226, int _argc1227, V k_1233, V _a1230, V _a1231, V _a1232, V[] _rest1228) => {
DeleteK(store_1115, k_1233);
return default;
}, 1, "removeItem", false), Fn((V _self1234, int _argc1235, V _a1237, V _a1238, V _a1239, V _a1240, V[] _rest1236) => {
store_1115 = NewObj(0).V;
return default;
}, 0, "clear", false))), ref _ic1118[216]);
SetC(G_1108, "sessionStorage", (GetC(G_1108, "sessionStorage", ref _ic1118[217]) is var _t1242 && Truthy(_t1242) ? _t1242 : GetC(G_1108, "localStorage", ref _ic1118[218])), ref _ic1118[219]);
winListeners_1116 = NewObj(0).V;
SetC(G_1108, "addEventListener", Fn((V _self1243, int _argc1244, V t_1250, V fn_1251, V _a1248, V _a1249, V[] _rest1245) => {
MC[] _mc1253 = _mc;
PushC(SetK(winListeners_1116, t_1250, (GetK(winListeners_1116, t_1250) is var _t1252 && Truthy(_t1252) ? _t1252 : Arr())), ref _mc1253[129], fn_1251);
return default;
}, 2, "", false), ref _ic1118[220]);
SetC(G_1108, "removeEventListener", Fn((V _self1254, int _argc1255, V _a1257, V _a1258, V _a1259, V _a1260, V[] _rest1256) => {

return default;
}, 0, "", false), ref _ic1118[221]);
SetC(G_1108, "dispatchEvent", Fn((V _self1261, int _argc1262, V ev_1268, V _a1265, V _a1266, V _a1267, V[] _rest1263) => {
MC[] _mc1279 = _mc;
IC[] _ic1277 = _ic;
InvokeC(InvokeC((GetK(winListeners_1116, GetC(ev_1268, "type", ref _ic1277[222])) is var _t1278 && Truthy(_t1278) ? _t1278 : Arr()), "slice", ref _mc1279[130]), "forEach", ref _mc1279[131], Fn((V _self1269, int _argc1270, V f_1276, V _a1273, V _a1274, V _a1275, V[] _rest1271) => {
Call(f_1276, V.Undef, ev_1268);
return default;
}, 1, "", false));
return (true ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1118[223]);
SetC(G_1108, "getComputedStyle", Fn((V _self1280, int _argc1281, V el_1287, V _a1284, V _a1285, V _a1286, V[] _rest1282) => {
return New(CStyle_68, el_1287);
return default;
}, 1, "", false), ref _ic1118[224]);
SetC(G_1108, "DOMPoint", SetC(G_1108, "DOMPointReadOnly", Pt_70, ref _ic1118[225]), ref _ic1118[226]);
SetC(G_1108, "matchMedia", Fn((V _self1288, int _argc1289, V _a1291, V _a1292, V _a1293, V _a1294, V[] _rest1290) => {
return Lit(ref _sh[28], _ln[28], (false ? V.True : V.False), Fn((V _self1295, int _argc1296, V _a1298, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {

return default;
}, 0, "addListener", false), Fn((V _self1302, int _argc1303, V _a1305, V _a1306, V _a1307, V _a1308, V[] _rest1304) => {

return default;
}, 0, "removeListener", false), Fn((V _self1309, int _argc1310, V _a1312, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {

return default;
}, 0, "addEventListener", false));
return default;
}, 0, "", false), ref _ic1118[227]);
SetC(G_1108, "innerWidth", ((V)(832D)), ref _ic1118[228]);
SetC(G_1108, "innerHeight", ((V)(384D)), ref _ic1118[229]);
SetC(G_1108, "devicePixelRatio", ((V)(2.8125)), ref _ic1118[230]);
SetC(G_1108, "Image", Fn((V _self1316, int _argc1317, V _a1319, V _a1320, V _a1321, V _a1322, V[] _rest1318) => {
V e_1323 = default;
e_1323 = New(Element_18, ((V)("img")), ((V)("http://www.w3.org/1999/xhtml")));
return e_1323;
return default;
}, 0, "", false), ref _ic1118[231]);
SetC(G_1108, "console", (GetC(G_1108, "console", ref _ic1118[232]) is var _t1345 && Truthy(_t1345) ? _t1345 : Lit(ref _sh[29], _ln[29], Fn((V _self1324, int _argc1325, V _a1327, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {

return default;
}, 0, "log", false), Fn((V _self1331, int _argc1332, V _a1334, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {

return default;
}, 0, "warn", false), Fn((V _self1338, int _argc1339, V _a1341, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {

return default;
}, 0, "error", false))), ref _ic1118[233]);
if (Truthy(GetC(opts_1109, "readFile", ref _ic1118[234]))) {
SetC(G_1108, "fetch", Fn((V _self1346, int _argc1347, V url_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
MC[] _mc1355 = _mc;
IC[] _ic1388 = _ic;
V path_1354 = default;
path_1354 = InvokeC(GetI(InvokeC(GetI(InvokeC(((V)(ToStrS(url_1353))), "split", ref _mc1355[132], ((V)("?"))), 0), "split", ref _mc1355[133], ((V)("#"))), 0), "replace", ref _mc1355[134], NewRegExp(RX14, "^\\.\\/", ""), ((V)("")));
return New(GV("Promise", ref _ic1388[238]), Fn((V _self1356, int _argc1357, V res_1363, V _a1360, V _a1361, V _a1362, V[] _rest1358) => {
MC[] _mc1365 = _mc;
V text_1364 = default;
text_1364 = V.Null;
try {
text_1364 = InvokeC(opts_1109, "readFile", ref _mc1365[135], path_1354);
} catch (System.Exception _ex1366) {
V e_1367 = default;
e_1367 = Caught(_ex1366);
text_1364 = V.Null;
}
Call(res_1363, V.Undef, Lit(ref _sh[30], _ln[30], (!text_1364.IsNullish ? V.True : V.False), ((V)((!text_1364.IsNullish ? 200D : 404D))), Fn((V _self1368, int _argc1369, V _a1371, V _a1372, V _a1373, V _a1374, V[] _rest1370) => {
MC[] _mc1377 = _mc;
IC[] _ic1376 = _ic;
return InvokeC(GV("Promise", ref _ic1376[235]), "resolve", ref _mc1377[136], (text_1364 is var _t1375 && Truthy(_t1375) ? _t1375 : ((V)(""))));
return default;
}, 0, "text", false), Fn((V _self1378, int _argc1379, V _a1381, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
MC[] _mc1387 = _mc;
IC[] _ic1386 = _ic;
return InvokeC(GV("Promise", ref _ic1386[237]), "resolve", ref _mc1387[138], InvokeC(GV("JSON", ref _ic1386[236]), "parse", ref _mc1387[137], (text_1364 is var _t1385 && Truthy(_t1385) ? _t1385 : ((V)("null")))));
return default;
}, 0, "json", false)));
return default;
}, 1, "", false));
return default;
}, 1, "", false), ref _ic1118[239]);
}
SetC(G_1108, "__rigShim", Lit(ref _sh[31], _ln[31], Element_18, serialize_33, CANVASES_77, parseTransform_59), ref _ic1118[240]);
return G_1108;
return default;
}, 2, "install", false);
SVG_NS_9 = ((V)("http://www.w3.org/2000/svg"));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1389[241]), ((V)("firstChild")), Lit(ref _sh[32], _ln[32], Fn((V _self1390, int _argc1391, V _a1393, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
IC[] _ic1397 = _ic;
return (GetI(GetC(_self1390, "childNodes", ref _ic1397[242]), 0) is var _t1398 && Truthy(_t1398) ? _t1398 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1389[243]), ((V)("lastChild")), Lit(ref _sh[33], _ln[33], Fn((V _self1399, int _argc1400, V _a1402, V _a1403, V _a1404, V _a1405, V[] _rest1401) => {
IC[] _ic1406 = _ic;
return (GetIdx(GetC(_self1399, "childNodes", ref _ic1406[244]), (ToNum(GetLen(GetC(_self1399, "childNodes", ref _ic1406[245]))) - 1D)) is var _t1407 && Truthy(_t1407) ? _t1407 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1389[246]), ((V)("nextSibling")), Lit(ref _sh[34], _ln[34], Fn((V _self1408, int _argc1409, V _a1411, V _a1412, V _a1413, V _a1414, V[] _rest1410) => {
MC[] _mc1418 = _mc;
IC[] _ic1417 = _ic;
V p_1415 = default;
V i_1416 = default;
p_1415 = GetC(_self1408, "parentNode", ref _ic1417[247]);
if (!(Truthy(p_1415))) {
return V.Null;
}
i_1416 = InvokeC(GetC(p_1415, "childNodes", ref _ic1417[248]), "indexOf", ref _mc1418[139], _self1408);
return (GetK(GetC(p_1415, "childNodes", ref _ic1417[249]), Add(i_1416, ((V)(1D)))) is var _t1419 && Truthy(_t1419) ? _t1419 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1389[250]), ((V)("previousSibling")), Lit(ref _sh[35], _ln[35], Fn((V _self1420, int _argc1421, V _a1423, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
MC[] _mc1430 = _mc;
IC[] _ic1429 = _ic;
V p_1427 = default;
V i_1428 = default;
p_1427 = GetC(_self1420, "parentNode", ref _ic1429[251]);
if (!(Truthy(p_1427))) {
return V.Null;
}
i_1428 = InvokeC(GetC(p_1427, "childNodes", ref _ic1429[252]), "indexOf", ref _mc1430[140], _self1420);
return (GtN(i_1428, 0D) ? GetIdx(GetC(p_1427, "childNodes", ref _ic1429[253]), (ToNum(i_1428) - 1D)) : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Node_10, "prototype", ref _ic1389[254]), ((V)("parentElement")), Lit(ref _sh[36], _ln[36], Fn((V _self1431, int _argc1432, V _a1434, V _a1435, V _a1436, V _a1437, V[] _rest1433) => {
IC[] _ic1438 = _ic;
return (Truthy((GetC(_self1431, "parentNode", ref _ic1438[256]) is var _t1439 && !Truthy(_t1439) ? _t1439 : (SEqN(GetC(GetC(_self1431, "parentNode", ref _ic1438[257]), "nodeType", ref _ic1438[258]), 1D) ? V.True : V.False))) ? GetC(_self1431, "parentNode", ref _ic1438[255]) : V.Null);
return default;
}, 0, "get", false)));
SetC(GetC(Node_10, "prototype", ref _ic1389[259]), "appendChild", Fn((V _self1440, int _argc1441, V n_1447, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1448 = _mc;
return InvokeC(_self1440, "insertBefore", ref _mc1448[141], n_1447, V.Null);
return default;
}, 1, "", false), ref _ic1389[260]);
SetC(GetC(Node_10, "prototype", ref _ic1389[269]), "insertBefore", Fn((V _self1449, int _argc1450, V n_1456, V @ref_1457, V _a1454, V _a1455, V[] _rest1451) => {
MC[] _mc1462 = _mc;
IC[] _ic1461 = _ic;
V kids_1458 = default;
V k_1459 = default;
V i_1460 = default;
if (SEqN(GetC(n_1456, "nodeType", ref _ic1461[261]), 11D)) {
kids_1458 = InvokeC(GetC(n_1456, "childNodes", ref _ic1461[262]), "slice", ref _mc1462[142]);
{
k_1459 = ((V)(0D));
while (true) {
if (!(Lt(k_1459, GetLen(kids_1458)))) break;
InvokeC(_self1449, "insertBefore", ref _mc1462[143], GetK(kids_1458, k_1459), @ref_1457);
PostInc(ref k_1459, 1D);
}
}
return n_1456;
}
if (Truthy(GetC(n_1456, "parentNode", ref _ic1461[263]))) {
InvokeC(GetC(n_1456, "parentNode", ref _ic1461[264]), "removeChild", ref _mc1462[144], n_1456);
}
i_1460 = (Truthy(@ref_1457) ? InvokeC(GetC(_self1449, "childNodes", ref _ic1461[265]), "indexOf", ref _mc1462[145], @ref_1457) : ((V)((-1D))));
if (LtN(i_1460, 0D)) {
PushC(GetC(_self1449, "childNodes", ref _ic1461[266]), ref _mc1462[146], n_1456);
} else {
InvokeC(GetC(_self1449, "childNodes", ref _ic1461[267]), "splice", ref _mc1462[147], i_1460, ((V)(0D)), n_1456);
}
SetC(n_1456, "parentNode", _self1449, ref _ic1461[268]);
return n_1456;
return default;
}, 2, "", false), ref _ic1389[270]);
SetC(GetC(Node_10, "prototype", ref _ic1389[274]), "removeChild", Fn((V _self1464, int _argc1465, V n_1471, V _a1468, V _a1469, V _a1470, V[] _rest1466) => {
MC[] _mc1474 = _mc;
IC[] _ic1473 = _ic;
V i_1472 = default;
i_1472 = InvokeC(GetC(_self1464, "childNodes", ref _ic1473[271]), "indexOf", ref _mc1474[148], n_1471);
if (GeN(i_1472, 0D)) {
InvokeC(GetC(_self1464, "childNodes", ref _ic1473[272]), "splice", ref _mc1474[149], i_1472, ((V)(1D)));
SetC(n_1471, "parentNode", V.Null, ref _ic1473[273]);
}
return n_1471;
return default;
}, 1, "", false), ref _ic1389[275]);
SetC(GetC(Node_10, "prototype", ref _ic1389[276]), "replaceChild", Fn((V _self1475, int _argc1476, V n_1482, V old_1483, V _a1480, V _a1481, V[] _rest1477) => {
MC[] _mc1484 = _mc;
InvokeC(_self1475, "insertBefore", ref _mc1484[150], n_1482, old_1483);
return InvokeC(_self1475, "removeChild", ref _mc1484[151], old_1483);
return default;
}, 2, "", false), ref _ic1389[277]);
SetC(GetC(Node_10, "prototype", ref _ic1389[280]), "after", Fn((V _self1485, int _argc1486, V _a1488, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
MC[] _mc1499 = _mc;
IC[] _ic1497 = _ic;
V p_1493 = default;
V @ref_1494 = default;
V i_1495 = default;
V n_1496 = default;
V _arguments1492 = Arguments(_argc1486, _a1488, _a1489, _a1490, _a1491, _rest1487);
p_1493 = GetC(_self1485, "parentNode", ref _ic1497[278]);
if (!(Truthy(p_1493))) {
return default;
}
@ref_1494 = GetC(_self1485, "nextSibling", ref _ic1497[279]);
{
i_1495 = ((V)(0D));
while (true) {
if (!(Lt(i_1495, GetLen(_arguments1492)))) break;
n_1496 = GetK(_arguments1492, i_1495);
if (string.Equals(Typeof(n_1496), "string")) {
n_1496 = New(Text_11, n_1496);
}
InvokeC(p_1493, "insertBefore", ref _mc1499[152], n_1496, @ref_1494);
PostInc(ref i_1495, 1D);
}
}
return default;
}, 0, "", false), ref _ic1389[281]);
SetC(GetC(Node_10, "prototype", ref _ic1389[283]), "before", Fn((V _self1500, int _argc1501, V _a1503, V _a1504, V _a1505, V _a1506, V[] _rest1502) => {
MC[] _mc1513 = _mc;
IC[] _ic1511 = _ic;
V p_1508 = default;
V i_1509 = default;
V n_1510 = default;
V _arguments1507 = Arguments(_argc1501, _a1503, _a1504, _a1505, _a1506, _rest1502);
p_1508 = GetC(_self1500, "parentNode", ref _ic1511[282]);
if (!(Truthy(p_1508))) {
return default;
}
{
i_1509 = ((V)(0D));
while (true) {
if (!(Lt(i_1509, GetLen(_arguments1507)))) break;
n_1510 = GetK(_arguments1507, i_1509);
if (string.Equals(Typeof(n_1510), "string")) {
n_1510 = New(Text_11, n_1510);
}
InvokeC(p_1508, "insertBefore", ref _mc1513[153], n_1510, _self1500);
PostInc(ref i_1509, 1D);
}
}
return default;
}, 0, "", false), ref _ic1389[284]);
SetC(GetC(Node_10, "prototype", ref _ic1389[287]), "remove", Fn((V _self1514, int _argc1515, V _a1517, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
MC[] _mc1522 = _mc;
IC[] _ic1521 = _ic;
if (Truthy(GetC(_self1514, "parentNode", ref _ic1521[285]))) {
InvokeC(GetC(_self1514, "parentNode", ref _ic1521[286]), "removeChild", ref _mc1522[154], _self1514);
}
return default;
}, 0, "", false), ref _ic1389[288]);
SetC(GetC(Node_10, "prototype", ref _ic1389[293]), "compareDocumentPosition", Fn((V _self1523, int _argc1524, V other_1530, V _a1527, V _a1528, V _a1529, V[] _rest1525) => {
MC[] _mc1536 = _mc;
IC[] _ic1537 = _ic;
V a_1531 = default;
V b_1532 = default;
V n_1533 = default;
V i_1534 = default;
V p_1535 = default;
if (SEq(other_1530, _self1523)) {
return ((V)(0D));
}
a_1531 = Arr();
b_1532 = Arr();
n_1533 = _self1523;
while (Truthy(n_1533)) {
InvokeC(a_1531, "unshift", ref _mc1536[155], n_1533);
n_1533 = GetC(n_1533, "parentNode", ref _ic1537[289]);
}
n_1533 = other_1530;
while (Truthy(n_1533)) {
InvokeC(b_1532, "unshift", ref _mc1536[156], n_1533);
n_1533 = GetC(n_1533, "parentNode", ref _ic1537[290]);
}
if (!SEq(GetI(a_1531, 0), GetI(b_1532, 0))) {
return ((V)(((double)(ToInt32(1D) | ToInt32(32D)))));
}
i_1534 = ((V)(0D));
while (((Lt(i_1534, GetLen(a_1531)) && Lt(i_1534, GetLen(b_1532))) && SEq(GetK(a_1531, i_1534), GetK(b_1532, i_1534)))) {
PostInc(ref i_1534, 1D);
}
if (SEq(i_1534, GetLen(a_1531))) {
return ((V)(((double)(ToInt32(16D) | ToInt32(4D)))));
}
if (SEq(i_1534, GetLen(b_1532))) {
return ((V)(((double)(ToInt32(8D) | ToInt32(2D)))));
}
p_1535 = GetIdx(a_1531, (ToNum(i_1534) - 1D));
return ((V)((Gt(InvokeC(GetC(p_1535, "childNodes", ref _ic1537[291]), "indexOf", ref _mc1536[157], GetK(b_1532, i_1534)), InvokeC(GetC(p_1535, "childNodes", ref _ic1537[292]), "indexOf", ref _mc1536[158], GetK(a_1531, i_1534))) ? 4D : 2D)));
return default;
}, 1, "", false), ref _ic1389[294]);
SetC(GetC(Node_10, "prototype", ref _ic1389[296]), "contains", Fn((V _self1538, int _argc1539, V n_1545, V _a1542, V _a1543, V _a1544, V[] _rest1540) => {
IC[] _ic1546 = _ic;
while (Truthy(n_1545)) {
if (SEq(n_1545, _self1538)) {
return (true ? V.True : V.False);
}
n_1545 = GetC(n_1545, "parentNode", ref _ic1546[295]);
}
return (false ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1389[297]);
SetC(GetC(Node_10, "prototype", ref _ic1389[299]), "hasChildNodes", Fn((V _self1547, int _argc1548, V _a1550, V _a1551, V _a1552, V _a1553, V[] _rest1549) => {
IC[] _ic1554 = _ic;
return (GtN(GetLen(GetC(_self1547, "childNodes", ref _ic1554[298])), 0D) ? V.True : V.False);
return default;
}, 0, "", false), ref _ic1389[300]);
SetC(Text_11, "prototype", Object_create(GetC(Node_10, "prototype", ref _ic1389[301])), ref _ic1389[302]);
Object_defineProperty(GetC(Text_11, "prototype", ref _ic1389[303]), ((V)("textContent")), Lit(ref _sh[37], _ln[37], Fn((V _self1555, int _argc1556, V _a1558, V _a1559, V _a1560, V _a1561, V[] _rest1557) => {
IC[] _ic1562 = _ic;
return GetC(_self1555, "data", ref _ic1562[304]);
return default;
}, 0, "get", false), Fn((V _self1563, int _argc1564, V v_1570, V _a1567, V _a1568, V _a1569, V[] _rest1565) => {
IC[] _ic1571 = _ic;
SetC(_self1563, "data", ((V)(ToStrS(v_1570))), ref _ic1571[305]);
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Text_11, "prototype", ref _ic1389[306]), ((V)("nodeValue")), Lit(ref _sh[38], _ln[38], Fn((V _self1572, int _argc1573, V _a1575, V _a1576, V _a1577, V _a1578, V[] _rest1574) => {
IC[] _ic1579 = _ic;
return GetC(_self1572, "data", ref _ic1579[307]);
return default;
}, 0, "get", false), Fn((V _self1580, int _argc1581, V v_1587, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
IC[] _ic1588 = _ic;
SetC(_self1580, "data", ((V)(ToStrS(v_1587))), ref _ic1588[308]);
return default;
}, 1, "set", false)));
SetC(GetC(Text_11, "prototype", ref _ic1389[310]), "cloneNode", Fn((V _self1589, int _argc1590, V _a1592, V _a1593, V _a1594, V _a1595, V[] _rest1591) => {
IC[] _ic1596 = _ic;
return New(Text_11, GetC(_self1589, "data", ref _ic1596[309]));
return default;
}, 0, "", false), ref _ic1389[311]);
SetC(Fragment_12, "prototype", Object_create(GetC(Node_10, "prototype", ref _ic1389[312])), ref _ic1389[313]);
camel_13 = Fn((V _self1597, int _argc1598, V s_1604, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
MC[] _mc1615 = _mc;
return InvokeC(InvokeC(InvokeC(s_1604, "trim", ref _mc1615[160]), "replace", ref _mc1615[161], NewRegExp(RX16, "^-webkit-", ""), ((V)("webkit-"))), "replace", ref _mc1615[162], NewRegExp(RX15, "-([a-z])", "g"), Fn((V _self1605, int _argc1606, V m_1612, V c_1613, V _a1610, V _a1611, V[] _rest1607) => {
MC[] _mc1614 = _mc;
return InvokeC(c_1613, "toUpperCase", ref _mc1614[159]);
return default;
}, 2, "", false));
return default;
}, 1, "", false);
kebab_14 = Fn((V _self1616, int _argc1617, V s_1623, V _a1620, V _a1621, V _a1622, V[] _rest1618) => {
MC[] _mc1633 = _mc;
return InvokeC(InvokeC(s_1623, "replace", ref _mc1633[164], NewRegExp(RX18, "[A-Z]", "g"), Fn((V _self1624, int _argc1625, V c_1631, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
MC[] _mc1632 = _mc;
return ((V)(JsStrBuf.Begin().S("-").V(InvokeC(c_1631, "toLowerCase", ref _mc1632[163])).End()));
return default;
}, 1, "", false)), "replace", ref _mc1633[165], NewRegExp(RX17, "^webkit-", ""), ((V)("-webkit-")));
return default;
}, 1, "", false);
Object_defineProperty(GetC(Style_15, "prototype", ref _ic1389[314]), ((V)("cssText")), Lit(ref _sh[39], _ln[39], Fn((V _self1634, int _argc1635, V _a1637, V _a1638, V _a1639, V _a1640, V[] _rest1636) => {
MC[] _mc1645 = _mc;
IC[] _ic1644 = _ic;
V o_1641 = default;
V k_1642 = default;
o_1641 = Arr();
{
foreach (V _k1643 in ForInKeys(_self1634)) {
k_1642 = _k1643;
if (Truthy(((InvokeC(GetC(GetC(GV("Object", ref _ic1644[315]), "prototype", ref _ic1644[316]), "hasOwnProperty", ref _ic1644[317]), "call", ref _mc1645[166], _self1634, k_1642) is var _t1646 && !Truthy(_t1646) ? _t1646 : (!SEqS(GetK(_self1634, k_1642), "") ? V.True : V.False)) is var _t1647 && !Truthy(_t1647) ? _t1647 : (!GetK(_self1634, k_1642).IsNullish ? V.True : V.False)))) {
PushC(o_1641, ref _mc1645[167], ((V)(JsStrBuf.Begin().V(Call(kebab_14, V.Undef, k_1642)).S(": ").V(GetK(_self1634, k_1642)).S(";").End())));
}
}
}
return InvokeC(o_1641, "join", ref _mc1645[168], ((V)(" ")));
return default;
}, 0, "get", false), Fn((V _self1648, int _argc1649, V v_1655, V _a1652, V _a1653, V _a1654, V[] _rest1650) => {
MC[] _mc1662 = _mc;
IC[] _ic1661 = _ic;
V k_1656 = default;
V parts_1657 = default;
V i_1658 = default;
V j_1659 = default;
{
foreach (V _k1660 in ForInKeys(_self1648)) {
k_1656 = _k1660;
if (Truthy(InvokeC(GetC(GetC(GV("Object", ref _ic1661[318]), "prototype", ref _ic1661[319]), "hasOwnProperty", ref _ic1661[320]), "call", ref _mc1662[169], _self1648, k_1656))) {
DeleteK(_self1648, k_1656);
}
}
}
parts_1657 = InvokeC(((V)(ToStrS(v_1655))), "split", ref _mc1662[170], ((V)(";")));
{
i_1658 = ((V)(0D));
while (true) {
if (!(Lt(i_1658, GetLen(parts_1657)))) break;
j_1659 = InvokeC(GetK(parts_1657, i_1658), "indexOf", ref _mc1662[171], ((V)(":")));
if (GtN(j_1659, 0D)) {
SetK(_self1648, Call(camel_13, V.Undef, InvokeC(GetK(parts_1657, i_1658), "slice", ref _mc1662[174], ((V)(0D)), j_1659)), InvokeC(InvokeC(GetK(parts_1657, i_1658), "slice", ref _mc1662[172], Add(j_1659, ((V)(1D)))), "trim", ref _mc1662[173]));
}
PostInc(ref i_1658, 1D);
}
}
return default;
}, 1, "set", false)));
SetC(GetC(Style_15, "prototype", ref _ic1389[321]), "setProperty", Fn((V _self1664, int _argc1665, V k_1671, V v_1672, V _a1669, V _a1670, V[] _rest1666) => {
SetK(_self1664, Call(camel_13, V.Undef, k_1671), ((V)(ToStrS(v_1672))));
return default;
}, 2, "", false), ref _ic1389[322]);
SetC(GetC(Style_15, "prototype", ref _ic1389[323]), "getPropertyValue", Fn((V _self1673, int _argc1674, V k_1680, V _a1677, V _a1678, V _a1679, V[] _rest1675) => {
return (GetK(_self1673, Call(camel_13, V.Undef, k_1680)) is var _t1681 && Truthy(_t1681) ? _t1681 : ((V)("")));
return default;
}, 1, "", false), ref _ic1389[324]);
SetC(GetC(Style_15, "prototype", ref _ic1389[325]), "removeProperty", Fn((V _self1682, int _argc1683, V k_1689, V _a1686, V _a1687, V _a1688, V[] _rest1684) => {
V c_1690 = default;
V v_1691 = default;
c_1690 = Call(camel_13, V.Undef, k_1689);
v_1691 = (GetK(_self1682, c_1690) is var _t1692 && Truthy(_t1692) ? _t1692 : ((V)("")));
DeleteK(_self1682, c_1690);
return v_1691;
return default;
}, 1, "", false), ref _ic1389[326]);
SetC(GetC(ClassList_16, "prototype", ref _ic1389[329]), "_get", Fn((V _self1693, int _argc1694, V _a1696, V _a1697, V _a1698, V _a1699, V[] _rest1695) => {
MC[] _mc1701 = _mc;
IC[] _ic1700 = _ic;
return InvokeC(InvokeC((InvokeC(GetC(_self1693, "el", ref _ic1700[328]), "getAttribute", ref _mc1701[175], ((V)("class"))) is var _t1702 && Truthy(_t1702) ? _t1702 : ((V)(""))), "split", ref _mc1701[176], NewRegExp(RX2, "\\s+", "")), "filter", ref _mc1701[177], GV("Boolean", ref _ic1700[327]));
return default;
}, 0, "", false), ref _ic1389[330]);
SetC(GetC(ClassList_16, "prototype", ref _ic1389[332]), "_set", Fn((V _self1703, int _argc1704, V a_1710, V _a1707, V _a1708, V _a1709, V[] _rest1705) => {
MC[] _mc1711 = _mc;
IC[] _ic1712 = _ic;
InvokeC(GetC(_self1703, "el", ref _ic1712[331]), "setAttribute", ref _mc1711[179], ((V)("class")), InvokeC(a_1710, "join", ref _mc1711[178], ((V)(" "))));
return default;
}, 1, "", false), ref _ic1389[333]);
SetC(GetC(ClassList_16, "prototype", ref _ic1389[334]), "contains", Fn((V _self1713, int _argc1714, V c_1720, V _a1717, V _a1718, V _a1719, V[] _rest1715) => {
MC[] _mc1721 = _mc;
return (GeN(InvokeC(InvokeC(_self1713, "_get", ref _mc1721[180]), "indexOf", ref _mc1721[181], c_1720), 0D) ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1389[335]);
SetC(GetC(ClassList_16, "prototype", ref _ic1389[336]), "add", Fn((V _self1722, int _argc1723, V _a1725, V _a1726, V _a1727, V _a1728, V[] _rest1724) => {
MC[] _mc1732 = _mc;
V a_1730 = default;
V i_1731 = default;
V _arguments1729 = Arguments(_argc1723, _a1725, _a1726, _a1727, _a1728, _rest1724);
a_1730 = InvokeC(_self1722, "_get", ref _mc1732[182]);
{
i_1731 = ((V)(0D));
while (true) {
if (!(Lt(i_1731, GetLen(_arguments1729)))) break;
if (LtN(InvokeC(a_1730, "indexOf", ref _mc1732[183], GetK(_arguments1729, i_1731)), 0D)) {
PushC(a_1730, ref _mc1732[184], GetK(_arguments1729, i_1731));
}
PostInc(ref i_1731, 1D);
}
}
InvokeC(_self1722, "_set", ref _mc1732[185], a_1730);
return default;
}, 0, "", false), ref _ic1389[337]);
SetC(GetC(ClassList_16, "prototype", ref _ic1389[339]), "remove", Fn((V _self1734, int _argc1735, V _a1737, V _a1738, V _a1739, V _a1740, V[] _rest1736) => {
MC[] _mc1744 = _mc;
IC[] _ic1743 = _ic;
V r_1742 = default;
V _arguments1741 = Arguments(_argc1735, _a1737, _a1738, _a1739, _a1740, _rest1736);
r_1742 = InvokeC(GetC(Arr(), "slice", ref _ic1743[338]), "call", ref _mc1744[186], _arguments1741);
InvokeC(_self1734, "_set", ref _mc1744[190], InvokeC(InvokeC(_self1734, "_get", ref _mc1744[188]), "filter", ref _mc1744[189], Fn((V _self1745, int _argc1746, V c_1752, V _a1749, V _a1750, V _a1751, V[] _rest1747) => {
MC[] _mc1753 = _mc;
return (LtN(InvokeC(r_1742, "indexOf", ref _mc1753[187], c_1752), 0D) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 0, "", false), ref _ic1389[340]);
SetC(GetC(ClassList_16, "prototype", ref _ic1389[341]), "toggle", Fn((V _self1754, int _argc1755, V c_1761, V on_1762, V _a1759, V _a1760, V[] _rest1756) => {
MC[] _mc1764 = _mc;
V has_1763 = default;
has_1763 = InvokeC(_self1754, "contains", ref _mc1764[191], c_1761);
if (SEq(on_1762, V.Undef)) {
on_1762 = (!(Truthy(has_1763)) ? V.True : V.False);
}
if (Truthy((on_1762 is var _t1765 && !Truthy(_t1765) ? _t1765 : (!(Truthy(has_1763)) ? V.True : V.False)))) {
InvokeC(_self1754, "add", ref _mc1764[192], c_1761);
}
if (Truthy(((!(Truthy(on_1762)) ? V.True : V.False) is var _t1766 && !Truthy(_t1766) ? _t1766 : has_1763))) {
InvokeC(_self1754, "remove", ref _mc1764[193], c_1761);
}
return on_1762;
return default;
}, 2, "", false), ref _ic1389[342]);
NEXT_ID_17 = ((V)(1D));
SetC(Element_18, "prototype", Object_create(GetC(Node_10, "prototype", ref _ic1389[343])), ref _ic1389[344]);
SetC(GetC(Element_18, "prototype", ref _ic1389[351]), "setAttribute", Fn((V _self1767, int _argc1768, V k_1774, V v_1775, V _a1772, V _a1773, V[] _rest1769) => {
MC[] _mc1779 = _mc;
IC[] _ic1777 = _ic;
V i_1776 = default;
k_1774 = ((V)(ToStrS(k_1774)));
v_1775 = ((V)(ToStrS(v_1775)));
if (SEqS(k_1774, "style")) {
SetC(GetC(_self1767, "style", ref _ic1777[345]), "cssText", v_1775, ref _ic1777[346]);
return default;
}
{
i_1776 = ((V)(0D));
while (true) {
if (!(Lt(i_1776, GetLen(GetC(_self1767, "_attrs", ref _ic1777[347]))))) break;
if (SEq(GetI(GetK(GetC(_self1767, "_attrs", ref _ic1777[348]), i_1776), 0), k_1774)) {
SetIdx(GetK(GetC(_self1767, "_attrs", ref _ic1777[349]), i_1776), 1D, v_1775);
return default;
}
PostInc(ref i_1776, 1D);
}
}
PushC(GetC(_self1767, "_attrs", ref _ic1777[350]), ref _mc1779[194], Arr(k_1774, v_1775));
return default;
}, 2, "", false), ref _ic1389[352]);
SetC(GetC(Element_18, "prototype", ref _ic1389[353]), "setAttributeNS", Fn((V _self1780, int _argc1781, V ns_1787, V k_1788, V v_1789, V _a1786, V[] _rest1782) => {
MC[] _mc1790 = _mc;
InvokeC(_self1780, "setAttribute", ref _mc1790[195], k_1788, v_1789);
return default;
}, 3, "", false), ref _ic1389[354]);
SetC(GetC(Element_18, "prototype", ref _ic1389[360]), "getAttribute", Fn((V _self1791, int _argc1792, V k_1798, V _a1795, V _a1796, V _a1797, V[] _rest1793) => {
IC[] _ic1801 = _ic;
V s_1799 = default;
V i_1800 = default;
if (SEqS(k_1798, "style")) {
s_1799 = GetC(GetC(_self1791, "style", ref _ic1801[355]), "cssText", ref _ic1801[356]);
return (s_1799 is var _t1802 && Truthy(_t1802) ? _t1802 : V.Null);
}
{
i_1800 = ((V)(0D));
while (true) {
if (!(Lt(i_1800, GetLen(GetC(_self1791, "_attrs", ref _ic1801[357]))))) break;
if (SEq(GetI(GetK(GetC(_self1791, "_attrs", ref _ic1801[358]), i_1800), 0), k_1798)) {
return GetI(GetK(GetC(_self1791, "_attrs", ref _ic1801[359]), i_1800), 1);
}
PostInc(ref i_1800, 1D);
}
}
return V.Null;
return default;
}, 1, "", false), ref _ic1389[361]);
SetC(GetC(Element_18, "prototype", ref _ic1389[362]), "getAttributeNS", Fn((V _self1804, int _argc1805, V ns_1811, V k_1812, V _a1809, V _a1810, V[] _rest1806) => {
MC[] _mc1813 = _mc;
return InvokeC(_self1804, "getAttribute", ref _mc1813[196], k_1812);
return default;
}, 2, "", false), ref _ic1389[363]);
SetC(GetC(Element_18, "prototype", ref _ic1389[364]), "hasAttribute", Fn((V _self1814, int _argc1815, V k_1821, V _a1818, V _a1819, V _a1820, V[] _rest1816) => {
MC[] _mc1822 = _mc;
return (!SEq(InvokeC(_self1814, "getAttribute", ref _mc1822[197], k_1821), V.Null) ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1389[365]);
SetC(GetC(Element_18, "prototype", ref _ic1389[371]), "removeAttribute", Fn((V _self1823, int _argc1824, V k_1830, V _a1827, V _a1828, V _a1829, V[] _rest1825) => {
MC[] _mc1834 = _mc;
IC[] _ic1832 = _ic;
V i_1831 = default;
if (SEqS(k_1830, "style")) {
SetC(GetC(_self1823, "style", ref _ic1832[366]), "cssText", ((V)("")), ref _ic1832[367]);
return default;
}
{
i_1831 = ((V)(0D));
while (true) {
if (!(Lt(i_1831, GetLen(GetC(_self1823, "_attrs", ref _ic1832[368]))))) break;
if (SEq(GetI(GetK(GetC(_self1823, "_attrs", ref _ic1832[369]), i_1831), 0), k_1830)) {
InvokeC(GetC(_self1823, "_attrs", ref _ic1832[370]), "splice", ref _mc1834[198], i_1831, ((V)(1D)));
return default;
}
PostInc(ref i_1831, 1D);
}
}
return default;
}, 1, "", false), ref _ic1389[372]);
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[373]), ((V)("attributes")), Lit(ref _sh[41], _ln[41], Fn((V _self1835, int _argc1836, V _a1838, V _a1839, V _a1840, V _a1841, V[] _rest1837) => {
MC[] _mc1851 = _mc;
IC[] _ic1850 = _ic;
return InvokeC(GetC(_self1835, "_attrs", ref _ic1850[374]), "map", ref _mc1851[199], Fn((V _self1842, int _argc1843, V a_1849, V _a1846, V _a1847, V _a1848, V[] _rest1844) => {
return Lit(ref _sh[40], _ln[40], GetI(a_1849, 0), GetI(a_1849, 1), GetI(a_1849, 0), GetI(a_1849, 1));
return default;
}, 1, "", false));
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[375]), ((V)("children")), Lit(ref _sh[42], _ln[42], Fn((V _self1852, int _argc1853, V _a1855, V _a1856, V _a1857, V _a1858, V[] _rest1854) => {
MC[] _mc1869 = _mc;
IC[] _ic1868 = _ic;
return InvokeC(GetC(_self1852, "childNodes", ref _ic1868[377]), "filter", ref _mc1869[200], Fn((V _self1859, int _argc1860, V n_1866, V _a1863, V _a1864, V _a1865, V[] _rest1861) => {
IC[] _ic1867 = _ic;
return (SEqN(GetC(n_1866, "nodeType", ref _ic1867[376]), 1D) ? V.True : V.False);
return default;
}, 1, "", false));
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[378]), ((V)("childElementCount")), Lit(ref _sh[43], _ln[43], Fn((V _self1870, int _argc1871, V _a1873, V _a1874, V _a1875, V _a1876, V[] _rest1872) => {
IC[] _ic1877 = _ic;
return GetLen(GetC(_self1870, "children", ref _ic1877[379]));
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[380]), ((V)("firstElementChild")), Lit(ref _sh[44], _ln[44], Fn((V _self1878, int _argc1879, V _a1881, V _a1882, V _a1883, V _a1884, V[] _rest1880) => {
IC[] _ic1885 = _ic;
return (GetI(GetC(_self1878, "children", ref _ic1885[381]), 0) is var _t1886 && Truthy(_t1886) ? _t1886 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[382]), ((V)("lastElementChild")), Lit(ref _sh[45], _ln[45], Fn((V _self1887, int _argc1888, V _a1890, V _a1891, V _a1892, V _a1893, V[] _rest1889) => {
IC[] _ic1895 = _ic;
V c_1894 = default;
c_1894 = GetC(_self1887, "children", ref _ic1895[383]);
return (GetIdx(c_1894, (ToNum(GetLen(c_1894)) - 1D)) is var _t1896 && Truthy(_t1896) ? _t1896 : V.Null);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[384]), ((V)("classList")), Lit(ref _sh[46], _ln[46], Fn((V _self1897, int _argc1898, V _a1900, V _a1901, V _a1902, V _a1903, V[] _rest1899) => {
return New(ClassList_16, _self1897);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[385]), ((V)("id")), Lit(ref _sh[47], _ln[47], Fn((V _self1904, int _argc1905, V _a1907, V _a1908, V _a1909, V _a1910, V[] _rest1906) => {
MC[] _mc1911 = _mc;
return (InvokeC(_self1904, "getAttribute", ref _mc1911[201], ((V)("id"))) is var _t1912 && Truthy(_t1912) ? _t1912 : ((V)("")));
return default;
}, 0, "get", false), Fn((V _self1913, int _argc1914, V v_1920, V _a1917, V _a1918, V _a1919, V[] _rest1915) => {
MC[] _mc1921 = _mc;
InvokeC(_self1913, "setAttribute", ref _mc1921[202], ((V)("id")), v_1920);
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[386]), ((V)("className")), Lit(ref _sh[48], _ln[48], Fn((V _self1922, int _argc1923, V _a1925, V _a1926, V _a1927, V _a1928, V[] _rest1924) => {
MC[] _mc1929 = _mc;
return (InvokeC(_self1922, "getAttribute", ref _mc1929[203], ((V)("class"))) is var _t1930 && Truthy(_t1930) ? _t1930 : ((V)("")));
return default;
}, 0, "get", false), Fn((V _self1931, int _argc1932, V v_1938, V _a1935, V _a1936, V _a1937, V[] _rest1933) => {
MC[] _mc1939 = _mc;
InvokeC(_self1931, "setAttribute", ref _mc1939[204], ((V)("class")), v_1938);
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[387]), ((V)("textContent")), Lit(ref _sh[49], _ln[49], Fn((V _self1940, int _argc1941, V _a1943, V _a1944, V _a1945, V _a1946, V[] _rest1942) => {
MC[] _mc1957 = _mc;
IC[] _ic1956 = _ic;
return InvokeC(InvokeC(GetC(_self1940, "childNodes", ref _ic1956[389]), "map", ref _mc1957[205], Fn((V _self1947, int _argc1948, V n_1954, V _a1951, V _a1952, V _a1953, V[] _rest1949) => {
IC[] _ic1955 = _ic;
return GetC(n_1954, "textContent", ref _ic1955[388]);
return default;
}, 1, "", false)), "join", ref _mc1957[206], ((V)("")));
return default;
}, 0, "get", false), Fn((V _self1958, int _argc1959, V v_1965, V _a1962, V _a1963, V _a1964, V[] _rest1960) => {
MC[] _mc1976 = _mc;
IC[] _ic1975 = _ic;
InvokeC(GetC(_self1958, "childNodes", ref _ic1975[391]), "forEach", ref _mc1976[207], Fn((V _self1966, int _argc1967, V n_1973, V _a1970, V _a1971, V _a1972, V[] _rest1968) => {
IC[] _ic1974 = _ic;
SetC(n_1973, "parentNode", V.Null, ref _ic1974[390]);
return default;
}, 1, "", false));
SetC(_self1958, "childNodes", Arr(), ref _ic1975[392]);
if ((!SEqS(v_1965, "") && !v_1965.IsNullish)) {
InvokeC(_self1958, "appendChild", ref _mc1976[208], New(Text_11, v_1965));
}
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[393]), ((V)("innerHTML")), Lit(ref _sh[50], _ln[50], Fn((V _self1977, int _argc1978, V _a1980, V _a1981, V _a1982, V _a1983, V[] _rest1979) => {
MC[] _mc1985 = _mc;
IC[] _ic1984 = _ic;
return InvokeC(InvokeC(GetC(_self1977, "childNodes", ref _ic1984[394]), "map", ref _mc1985[209], serialize_33), "join", ref _mc1985[210], ((V)("")));
return default;
}, 0, "get", false), Fn((V _self1986, int _argc1987, V v_1993, V _a1990, V _a1991, V _a1992, V[] _rest1988) => {
MC[] _mc2004 = _mc;
IC[] _ic2003 = _ic;
InvokeC(GetC(_self1986, "childNodes", ref _ic2003[396]), "forEach", ref _mc2004[211], Fn((V _self1994, int _argc1995, V n_2001, V _a1998, V _a1999, V _a2000, V[] _rest1996) => {
IC[] _ic2002 = _ic;
SetC(n_2001, "parentNode", V.Null, ref _ic2002[395]);
return default;
}, 1, "", false));
SetC(_self1986, "childNodes", Arr(), ref _ic2003[397]);
Call(parseInto_30, V.Undef, _self1986, ((V)(ToStrS(v_1993))), GetC(_self1986, "namespaceURI", ref _ic2003[398]));
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[399]), ((V)("outerHTML")), Lit(ref _sh[51], _ln[51], Fn((V _self2005, int _argc2006, V _a2008, V _a2009, V _a2010, V _a2011, V[] _rest2007) => {
return Call(serialize_33, V.Undef, _self2005);
return default;
}, 0, "get", false)));
SetC(GetC(Element_18, "prototype", ref _ic1389[409]), "cloneNode", Fn((V _self2012, int _argc2013, V deep_2019, V _a2016, V _a2017, V _a2018, V[] _rest2014) => {
MC[] _mc2030 = _mc;
IC[] _ic2021 = _ic;
V e_2020 = default;
e_2020 = New(Element_18, GetC(_self2012, "tagName", ref _ic2021[400]), GetC(_self2012, "namespaceURI", ref _ic2021[401]));
SetC(e_2020, "_attrs", InvokeC(GetC(_self2012, "_attrs", ref _ic2021[402]), "map", ref _mc2030[212], FnTup((V _self2022, int _argc2023, V a_2029, V _a2026, V _a2027, V _a2028, V[] _rest2024) => {
return new Tup(GetI(a_2029, 0), GetI(a_2029, 1));
return default;
}, 1, "", false)), ref _ic2021[403]);
SetC(GetC(e_2020, "style", ref _ic2021[406]), "cssText", GetC(GetC(_self2012, "style", ref _ic2021[404]), "cssText", ref _ic2021[405]), ref _ic2021[407]);
if (Truthy(deep_2019)) {
InvokeC(GetC(_self2012, "childNodes", ref _ic2021[408]), "forEach", ref _mc2030[215], Fn((V _self2031, int _argc2032, V c_2038, V _a2035, V _a2036, V _a2037, V[] _rest2033) => {
MC[] _mc2039 = _mc;
InvokeC(e_2020, "appendChild", ref _mc2039[214], InvokeC(c_2038, "cloneNode", ref _mc2039[213], (true ? V.True : V.False)));
return default;
}, 1, "", false));
}
return e_2020;
return default;
}, 1, "", false), ref _ic1389[410]);
SetC(GetC(Element_18, "prototype", ref _ic1389[413]), "addEventListener", Fn((V _self2040, int _argc2041, V t_2047, V fn_2048, V _a2045, V _a2046, V[] _rest2042) => {
MC[] _mc2051 = _mc;
IC[] _ic2049 = _ic;
PushC(SetK(GetC(_self2040, "_listeners", ref _ic2049[412]), t_2047, (GetK(GetC(_self2040, "_listeners", ref _ic2049[411]), t_2047) is var _t2050 && Truthy(_t2050) ? _t2050 : Arr())), ref _mc2051[216], fn_2048);
return default;
}, 2, "", false), ref _ic1389[414]);
SetC(GetC(Element_18, "prototype", ref _ic1389[416]), "removeEventListener", Fn((V _self2052, int _argc2053, V t_2059, V fn_2060, V _a2057, V _a2058, V[] _rest2054) => {
MC[] _mc2064 = _mc;
IC[] _ic2063 = _ic;
V a_2061 = default;
V i_2062 = default;
a_2061 = GetK(GetC(_self2052, "_listeners", ref _ic2063[415]), t_2059);
if (Truthy(a_2061)) {
i_2062 = InvokeC(a_2061, "indexOf", ref _mc2064[217], fn_2060);
if (GeN(i_2062, 0D)) {
InvokeC(a_2061, "splice", ref _mc2064[218], i_2062, ((V)(1D)));
}
}
return default;
}, 2, "", false), ref _ic1389[417]);
SetC(GetC(Element_18, "prototype", ref _ic1389[422]), "dispatchEvent", Fn((V _self2065, int _argc2066, V ev_2072, V _a2069, V _a2070, V _a2071, V[] _rest2067) => {
MC[] _mc2078 = _mc;
IC[] _ic2075 = _ic;
V a_2073 = default;
V i_2074 = default;
SetC(ev_2072, "target", (GetC(ev_2072, "target", ref _ic2075[418]) is var _t2076 && Truthy(_t2076) ? _t2076 : _self2065), ref _ic2075[419]);
a_2073 = InvokeC((GetK(GetC(_self2065, "_listeners", ref _ic2075[420]), GetC(ev_2072, "type", ref _ic2075[421])) is var _t2077 && Truthy(_t2077) ? _t2077 : Arr()), "slice", ref _mc2078[219]);
{
i_2074 = ((V)(0D));
while (true) {
if (!(Lt(i_2074, GetLen(a_2073)))) break;
InvokeC(GetK(a_2073, i_2074), "call", ref _mc2078[220], _self2065, ev_2072);
PostInc(ref i_2074, 1D);
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1389[423]);
SetC(GetC(Element_18, "prototype", ref _ic1389[431]), "insertAdjacentHTML", Fn((V _self2080, int _argc2081, V where_2087, V html_2088, V _a2085, V _a2086, V[] _rest2082) => {
MC[] _mc2091 = _mc;
IC[] _ic2090 = _ic;
V f_2089 = default;
f_2089 = New(Fragment_12);
Call(parseInto_30, V.Undef, f_2089, ((V)(ToStrS(html_2088))), GetC(_self2080, "namespaceURI", ref _ic2090[424]));
if (SEqS(where_2087, "beforeend")) {
InvokeC(_self2080, "appendChild", ref _mc2091[221], f_2089);
} else {
if (SEqS(where_2087, "afterbegin")) {
InvokeC(_self2080, "insertBefore", ref _mc2091[222], f_2089, GetC(_self2080, "firstChild", ref _ic2090[425]));
} else {
if (Truthy(((SEqS(where_2087, "beforebegin") ? V.True : V.False) is var _t2092 && !Truthy(_t2092) ? _t2092 : GetC(_self2080, "parentNode", ref _ic2090[426])))) {
InvokeC(GetC(_self2080, "parentNode", ref _ic2090[427]), "insertBefore", ref _mc2091[223], f_2089, _self2080);
} else {
if (Truthy(((SEqS(where_2087, "afterend") ? V.True : V.False) is var _t2093 && !Truthy(_t2093) ? _t2093 : GetC(_self2080, "parentNode", ref _ic2090[428])))) {
InvokeC(GetC(_self2080, "parentNode", ref _ic2090[430]), "insertBefore", ref _mc2091[224], f_2089, GetC(_self2080, "nextSibling", ref _ic2090[429]));
}
}
}
}
return default;
}, 2, "", false), ref _ic1389[432]);
SetC(GetC(Element_18, "prototype", ref _ic1389[437]), "insertAdjacentElement", Fn((V _self2094, int _argc2095, V where_2101, V el_2102, V _a2099, V _a2100, V[] _rest2096) => {
MC[] _mc2105 = _mc;
IC[] _ic2106 = _ic;
V f_2103 = default;
V h_2104 = default;
f_2103 = New(Fragment_12);
InvokeC(f_2103, "appendChild", ref _mc2105[225], el_2102);
h_2104 = _self2094;
if (SEqS(where_2101, "beforeend")) {
InvokeC(h_2104, "appendChild", ref _mc2105[226], el_2102);
} else {
if (SEqS(where_2101, "afterbegin")) {
InvokeC(h_2104, "insertBefore", ref _mc2105[227], el_2102, GetC(h_2104, "firstChild", ref _ic2106[433]));
} else {
if (SEqS(where_2101, "beforebegin")) {
InvokeC(GetC(h_2104, "parentNode", ref _ic2106[434]), "insertBefore", ref _mc2105[228], el_2102, h_2104);
} else {
InvokeC(GetC(h_2104, "parentNode", ref _ic2106[436]), "insertBefore", ref _mc2105[229], el_2102, GetC(h_2104, "nextSibling", ref _ic2106[435]));
}
}
}
return el_2102;
return default;
}, 2, "", false), ref _ic1389[438]);
SetC(GetC(Element_18, "prototype", ref _ic1389[439]), "append", Fn((V _self2107, int _argc2108, V _a2110, V _a2111, V _a2112, V _a2113, V[] _rest2109) => {
MC[] _mc2118 = _mc;
V i_2115 = default;
V a_2116 = default;
V _arguments2114 = Arguments(_argc2108, _a2110, _a2111, _a2112, _a2113, _rest2109);
{
i_2115 = ((V)(0D));
while (true) {
if (!(Lt(i_2115, GetLen(_arguments2114)))) break;
a_2116 = GetK(_arguments2114, i_2115);
InvokeC(_self2107, "appendChild", ref _mc2118[230], (string.Equals(Typeof(a_2116), "string") ? New(Text_11, a_2116) : a_2116));
PostInc(ref i_2115, 1D);
}
}
return default;
}, 0, "", false), ref _ic1389[440]);
SetC(GetC(Element_18, "prototype", ref _ic1389[442]), "prepend", Fn((V _self2119, int _argc2120, V _a2122, V _a2123, V _a2124, V _a2125, V[] _rest2121) => {
MC[] _mc2132 = _mc;
IC[] _ic2130 = _ic;
V first_2127 = default;
V i_2128 = default;
V a_2129 = default;
V _arguments2126 = Arguments(_argc2120, _a2122, _a2123, _a2124, _a2125, _rest2121);
first_2127 = GetC(_self2119, "firstChild", ref _ic2130[441]);
{
i_2128 = ((V)(0D));
while (true) {
if (!(Lt(i_2128, GetLen(_arguments2126)))) break;
a_2129 = GetK(_arguments2126, i_2128);
InvokeC(_self2119, "insertBefore", ref _mc2132[231], (string.Equals(Typeof(a_2129), "string") ? New(Text_11, a_2129) : a_2129), first_2127);
PostInc(ref i_2128, 1D);
}
}
return default;
}, 0, "", false), ref _ic1389[443]);
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[444]), ((V)("nextElementSibling")), Lit(ref _sh[52], _ln[52], Fn((V _self2133, int _argc2134, V _a2136, V _a2137, V _a2138, V _a2139, V[] _rest2135) => {
IC[] _ic2141 = _ic;
V n_2140 = default;
n_2140 = GetC(_self2133, "nextSibling", ref _ic2141[445]);
while (Truthy((n_2140 is var _t2142 && !Truthy(_t2142) ? _t2142 : (!SEqN(GetC(n_2140, "nodeType", ref _ic2141[446]), 1D) ? V.True : V.False)))) {
n_2140 = GetC(n_2140, "nextSibling", ref _ic2141[447]);
}
return n_2140;
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[448]), ((V)("previousElementSibling")), Lit(ref _sh[53], _ln[53], Fn((V _self2143, int _argc2144, V _a2146, V _a2147, V _a2148, V _a2149, V[] _rest2145) => {
IC[] _ic2151 = _ic;
V n_2150 = default;
n_2150 = GetC(_self2143, "previousSibling", ref _ic2151[449]);
while (Truthy((n_2150 is var _t2152 && !Truthy(_t2152) ? _t2152 : (!SEqN(GetC(n_2150, "nodeType", ref _ic2151[450]), 1D) ? V.True : V.False)))) {
n_2150 = GetC(n_2150, "previousSibling", ref _ic2151[451]);
}
return n_2150;
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[452]), ((V)("ownerSVGElement")), Lit(ref _sh[54], _ln[54], Fn((V _self2153, int _argc2154, V _a2156, V _a2157, V _a2158, V _a2159, V[] _rest2155) => {
IC[] _ic2161 = _ic;
V p_2160 = default;
p_2160 = GetC(_self2153, "parentNode", ref _ic2161[453]);
while (Truthy((p_2160 is var _t2162 && !Truthy(_t2162) ? _t2162 : (SEqN(GetC(p_2160, "nodeType", ref _ic2161[454]), 1D) ? V.True : V.False)))) {
if (SEqS(GetC(p_2160, "localName", ref _ic2161[455]), "svg")) {
return p_2160;
}
p_2160 = GetC(p_2160, "parentNode", ref _ic2161[456]);
}
return V.Null;
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[457]), ((V)("isConnected")), Lit(ref _sh[55], _ln[55], Fn((V _self2163, int _argc2164, V _a2166, V _a2167, V _a2168, V _a2169, V[] _rest2165) => {
IC[] _ic2171 = _ic;
V p_2170 = default;
p_2170 = _self2163;
while (Truthy(GetC(p_2170, "parentNode", ref _ic2171[458]))) {
p_2170 = GetC(p_2170, "parentNode", ref _ic2171[459]);
}
return (!(!(Truthy(GetC(p_2170, "__isRoot", ref _ic2171[460])))) ? V.True : V.False);
return default;
}, 0, "get", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[461]), ((V)("dataset")), Lit(ref _sh[57], _ln[57], Fn((V _self2172, int _argc2173, V _a2175, V _a2176, V _a2177, V _a2178, V[] _rest2174) => {
MC[] _mc2186 = _mc;
IC[] _ic2183 = _ic;
V el_2179 = default;
V o_2180 = default;
V a_2181 = default;
V i_2182 = default;
el_2179 = _self2172;
if (string.Equals(GTypeof("Proxy"), "undefined")) {
o_2180 = NewObj(0).V;
a_2181 = (GetC(el_2179, "_attrs", ref _ic2183[462]) is var _t2184 && Truthy(_t2184) ? _t2184 : Arr());
{
i_2182 = ((V)(0D));
while (true) {
if (!(Lt(i_2182, GetLen(a_2181)))) break;
if (SEqN(InvokeC(GetI(GetK(a_2181, i_2182), 0), "indexOf", ref _mc2186[232], ((V)("data-"))), 0D)) {
SetK(o_2180, InvokeC(InvokeC(GetI(GetK(a_2181, i_2182), 0), "slice", ref _mc2186[234], ((V)(5D))), "replace", ref _mc2186[235], NewRegExp(RX15, "-([a-z])", "g"), Fn((V _self2187, int _argc2188, V m_2194, V c_2195, V _a2192, V _a2193, V[] _rest2189) => {
MC[] _mc2196 = _mc;
return InvokeC(c_2195, "toUpperCase", ref _mc2196[233]);
return default;
}, 2, "", false)), GetI(GetK(a_2181, i_2182), 1));
}
PostInc(ref i_2182, 1D);
}
}
return o_2180;
}
return New(GV("Proxy", ref _ic2183[463]), NewObj(0).V, Lit(ref _sh[56], _ln[56], Fn((V _self2197, int _argc2198, V t_2204, V k_2205, V _a2202, V _a2203, V[] _rest2199) => {
MC[] _mc2207 = _mc;
V v_2206 = default;
v_2206 = InvokeC(el_2179, "getAttribute", ref _mc2207[236], ((V)(JsStrBuf.Begin().S("data-").V(Call(kebab_14, V.Undef, ((V)(ToStrS(k_2205))))).End())));
return (SEq(v_2206, V.Null) ? V.Undef : v_2206);
return default;
}, 2, "get", false), Fn((V _self2208, int _argc2209, V t_2215, V k_2216, V v_2217, V _a2214, V[] _rest2210) => {
MC[] _mc2218 = _mc;
InvokeC(el_2179, "setAttribute", ref _mc2218[237], ((V)(JsStrBuf.Begin().S("data-").V(Call(kebab_14, V.Undef, ((V)(ToStrS(k_2216))))).End())), v_2217);
return (true ? V.True : V.False);
return default;
}, 3, "set", false), Fn((V _self2219, int _argc2220, V t_2226, V k_2227, V _a2224, V _a2225, V[] _rest2221) => {
MC[] _mc2228 = _mc;
InvokeC(el_2179, "removeAttribute", ref _mc2228[238], ((V)(JsStrBuf.Begin().S("data-").V(Call(kebab_14, V.Undef, ((V)(ToStrS(k_2227))))).End())));
return (true ? V.True : V.False);
return default;
}, 2, "deleteProperty", false)));
return default;
}, 0, "get", false)));
SetC(GetC(Element_18, "prototype", ref _ic1389[464]), "setPointerCapture", Fn((V _self2229, int _argc2230, V _a2232, V _a2233, V _a2234, V _a2235, V[] _rest2231) => {

return default;
}, 0, "", false), ref _ic1389[465]);
SetC(GetC(Element_18, "prototype", ref _ic1389[466]), "releasePointerCapture", Fn((V _self2236, int _argc2237, V _a2239, V _a2240, V _a2241, V _a2242, V[] _rest2238) => {

return default;
}, 0, "", false), ref _ic1389[467]);
SetC(GetC(Element_18, "prototype", ref _ic1389[468]), "hasPointerCapture", Fn((V _self2243, int _argc2244, V _a2246, V _a2247, V _a2248, V _a2249, V[] _rest2245) => {
return (false ? V.True : V.False);
return default;
}, 0, "", false), ref _ic1389[469]);
SetC(GetC(Element_18, "prototype", ref _ic1389[470]), "focus", Fn((V _self2250, int _argc2251, V _a2253, V _a2254, V _a2255, V _a2256, V[] _rest2252) => {

return default;
}, 0, "", false), ref _ic1389[471]);
SetC(GetC(Element_18, "prototype", ref _ic1389[472]), "blur", Fn((V _self2257, int _argc2258, V _a2260, V _a2261, V _a2262, V _a2263, V[] _rest2259) => {

return default;
}, 0, "", false), ref _ic1389[473]);
SetC(GetC(Element_18, "prototype", ref _ic1389[487]), "getBoundingClientRect", Fn((V _self2264, int _argc2265, V _a2267, V _a2268, V _a2269, V _a2270, V[] _rest2266) => {
IC[] _ic2273 = _ic;
V e_2271 = default;
V r_2272 = default;
e_2271 = _self2264;
while (Truthy((e_2271 is var _t2274 && !Truthy(_t2274) ? _t2274 : (!(Truthy(GetC(e_2271, "__rect", ref _ic2273[474]))) ? V.True : V.False)))) {
e_2271 = GetC(e_2271, "parentNode", ref _ic2273[475]);
}
r_2272 = ((e_2271 is var _t2275 && !Truthy(_t2275) ? _t2275 : GetC(e_2271, "__rect", ref _ic2273[476])) is var _t2276 && Truthy(_t2276) ? _t2276 : Lit(ref _sh[58], _ln[58], ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(100D))));
return Lit(ref _sh[59], _ln[59], GetC(r_2272, "left", ref _ic2273[477]), GetC(r_2272, "top", ref _ic2273[478]), GetC(r_2272, "left", ref _ic2273[479]), GetC(r_2272, "top", ref _ic2273[480]), GetC(r_2272, "width", ref _ic2273[481]), GetC(r_2272, "height", ref _ic2273[482]), Add(GetC(r_2272, "left", ref _ic2273[483]), GetC(r_2272, "width", ref _ic2273[484])), Add(GetC(r_2272, "top", ref _ic2273[485]), GetC(r_2272, "height", ref _ic2273[486])));
return default;
}, 0, "", false), ref _ic1389[488]);
SetC(GetC(Element_18, "prototype", ref _ic1389[489]), "getBBox", Fn((V _self2277, int _argc2278, V _a2280, V _a2281, V _a2282, V _a2283, V[] _rest2279) => {
return Call(bbox_36, V.Undef, _self2277);
return default;
}, 0, "", false), ref _ic1389[490]);
SetC(GetC(Element_18, "prototype", ref _ic1389[491]), "matches", Fn((V _self2284, int _argc2285, V sel_2291, V _a2288, V _a2289, V _a2290, V[] _rest2286) => {
return Call(matchesList_26, V.Undef, _self2284, Call(parseSelectors_21, V.Undef, sel_2291));
return default;
}, 1, "", false), ref _ic1389[492]);
SetC(GetC(Element_18, "prototype", ref _ic1389[495]), "closest", Fn((V _self2292, int _argc2293, V sel_2299, V _a2296, V _a2297, V _a2298, V[] _rest2294) => {
IC[] _ic2302 = _ic;
V s_2300 = default;
V e_2301 = default;
s_2300 = Call(parseSelectors_21, V.Undef, sel_2299);
e_2301 = _self2292;
while (Truthy((e_2301 is var _t2303 && !Truthy(_t2303) ? _t2303 : (SEqN(GetC(e_2301, "nodeType", ref _ic2302[493]), 1D) ? V.True : V.False)))) {
if (Truthy(Call(matchesList_26, V.Undef, e_2301, s_2300))) {
return e_2301;
}
e_2301 = GetC(e_2301, "parentNode", ref _ic2302[494]);
}
return V.Null;
return default;
}, 1, "", false), ref _ic1389[496]);
SetC(GetC(Element_18, "prototype", ref _ic1389[497]), "querySelectorAll", Fn((V _self2304, int _argc2305, V sel_2311, V _a2308, V _a2309, V _a2310, V[] _rest2306) => {
V s_2312 = default;
V @out_2313 = default;
s_2312 = Call(parseSelectors_21, V.Undef, sel_2311);
@out_2313 = Arr();
Call(walk_19, V.Undef, _self2304, Fn((V _self2314, int _argc2315, V e_2321, V _a2318, V _a2319, V _a2320, V[] _rest2316) => {
MC[] _mc2322 = _mc;
if (Truthy(Call(matchesList_26, V.Undef, e_2321, s_2312))) {
PushC(@out_2313, ref _mc2322[239], e_2321);
}
return default;
}, 1, "", false));
return @out_2313;
return default;
}, 1, "", false), ref _ic1389[498]);
SetC(GetC(Element_18, "prototype", ref _ic1389[499]), "querySelector", Fn((V _self2323, int _argc2324, V sel_2330, V _a2327, V _a2328, V _a2329, V[] _rest2325) => {
V s_2331 = default;
V hit_2332 = default;
s_2331 = Call(parseSelectors_21, V.Undef, sel_2330);
hit_2332 = V.Null;
Call(walk_19, V.Undef, _self2323, Fn((V _self2333, int _argc2334, V e_2340, V _a2337, V _a2338, V _a2339, V[] _rest2335) => {
if (Truthy(((!(Truthy(hit_2332)) ? V.True : V.False) is var _t2341 && !Truthy(_t2341) ? _t2341 : Call(matchesList_26, V.Undef, e_2340, s_2331)))) {
hit_2332 = e_2340;
}
return default;
}, 1, "", false));
return hit_2332;
return default;
}, 1, "", false), ref _ic1389[500]);
SetC(GetC(Element_18, "prototype", ref _ic1389[501]), "getElementsByTagName", Fn((V _self2342, int _argc2343, V t_2349, V _a2346, V _a2347, V _a2348, V[] _rest2344) => {
MC[] _mc2350 = _mc;
return InvokeC(_self2342, "querySelectorAll", ref _mc2350[240], t_2349);
return default;
}, 1, "", false), ref _ic1389[502]);
SetC(GetC(Element_18, "prototype", ref _ic1389[503]), "getElementById", Fn((V _self2351, int _argc2352, V id_2358, V _a2355, V _a2356, V _a2357, V[] _rest2353) => {
V hit_2359 = default;
hit_2359 = V.Null;
Call(walk_19, V.Undef, _self2351, Fn((V _self2360, int _argc2361, V e_2367, V _a2364, V _a2365, V _a2366, V[] _rest2362) => {
MC[] _mc2368 = _mc;
if ((!(Truthy(hit_2359)) && SEq(InvokeC(e_2367, "getAttribute", ref _mc2368[241], ((V)("id"))), id_2358))) {
hit_2359 = e_2367;
}
return default;
}, 1, "", false));
return hit_2359;
return default;
}, 1, "", false), ref _ic1389[504]);
SetC(GetC(Element_18, "prototype", ref _ic1389[508]), "getContext", Fn((V _self2369, int _argc2370, V kind_2376, V _a2373, V _a2374, V _a2375, V[] _rest2371) => {
IC[] _ic2377 = _ic;
return ((SEqS(kind_2376, "2d") && SEqS(GetC(_self2369, "localName", ref _ic2377[507]), "canvas")) ? SetC(_self2369, "_ctx", (GetC(_self2369, "_ctx", ref _ic2377[505]) is var _t2378 && Truthy(_t2378) ? _t2378 : New(Ctx2D_78, _self2369)), ref _ic2377[506]) : V.Null);
return default;
}, 1, "", false), ref _ic1389[509]);
SetC(GetC(Element_18, "prototype", ref _ic1389[511]), "toDataURL", Fn((V _self2379, int _argc2380, V _a2382, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
IC[] _ic2387 = _ic;
V id_2386 = default;
id_2386 = ((V)(JsStrBuf.Begin().S("shim-canvas:").V(GetC(_self2379, "__id", ref _ic2387[510])).End()));
SetK(CANVASES_77, id_2386, _self2379);
return id_2386;
return default;
}, 0, "", false), ref _ic1389[512]);
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[513]), ((V)("width")), Lit(ref _sh[60], _ln[60], Fn((V _self2388, int _argc2389, V _a2391, V _a2392, V _a2393, V _a2394, V[] _rest2390) => {
MC[] _mc2395 = _mc;
IC[] _ic2396 = _ic;
return ((V)(ToNum((InvokeC(_self2388, "getAttribute", ref _mc2395[242], ((V)("width"))) is var _t2397 && Truthy(_t2397) ? _t2397 : ((V)((SEqS(GetC(_self2388, "localName", ref _ic2396[514]), "canvas") ? 300D : 0D)))))));
return default;
}, 0, "get", false), Fn((V _self2398, int _argc2399, V v_2405, V _a2402, V _a2403, V _a2404, V[] _rest2400) => {
MC[] _mc2406 = _mc;
InvokeC(_self2398, "setAttribute", ref _mc2406[243], ((V)("width")), v_2405);
return default;
}, 1, "set", false)));
Object_defineProperty(GetC(Element_18, "prototype", ref _ic1389[515]), ((V)("height")), Lit(ref _sh[61], _ln[61], Fn((V _self2407, int _argc2408, V _a2410, V _a2411, V _a2412, V _a2413, V[] _rest2409) => {
MC[] _mc2414 = _mc;
IC[] _ic2415 = _ic;
return ((V)(ToNum((InvokeC(_self2407, "getAttribute", ref _mc2414[244], ((V)("height"))) is var _t2416 && Truthy(_t2416) ? _t2416 : ((V)((SEqS(GetC(_self2407, "localName", ref _ic2415[516]), "canvas") ? 150D : 0D)))))));
return default;
}, 0, "get", false), Fn((V _self2417, int _argc2418, V v_2424, V _a2421, V _a2422, V _a2423, V[] _rest2419) => {
MC[] _mc2425 = _mc;
InvokeC(_self2417, "setAttribute", ref _mc2425[245], ((V)("height")), v_2424);
return default;
}, 1, "set", false)));
SEL_CACHE_20 = NewObj(0).V;
VOID_HTML_27 = Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
ENT_28 = Lit(ref _sh[63], _ln[63], ((V)("&")), ((V)("<")), ((V)(">")), ((V)("\"")), ((V)("'")), ((V)("\u00a0")));
unescape_29 = Fn((V _self2426, int _argc2427, V s_2433, V _a2430, V _a2431, V _a2432, V[] _rest2428) => {
MC[] _mc2444 = _mc;
return InvokeC(s_2433, "replace", ref _mc2444[248], NewRegExp(RX19, "&(#x[0-9a-f]+|#\\d+|[a-z]+);", "gi"), Fn((V _self2434, int _argc2435, V m_2441, V e_2442, V _a2439, V _a2440, V[] _rest2436) => {
MC[] _mc2443 = _mc;
if (SEqS(GetI(e_2442, 0), "#")) {
return ((V)(String_fromCharCode(((V)(((SEqS(GetI(e_2442, 1), "x") || SEqS(GetI(e_2442, 1), "X")) ? ParseInt(InvokeC(e_2442, "slice", ref _mc2443[246], ((V)(2D))), ((V)(16D))) : ToNum(InvokeC(e_2442, "slice", ref _mc2443[247], ((V)(1D))))))))));
}
return (!GetK(ENT_28, e_2442).IsNullish ? GetK(ENT_28, e_2442) : m_2441);
return default;
}, 2, "", false));
return default;
}, 1, "", false);
escAttr_31 = Fn((V _self2445, int _argc2446, V s_2452, V _a2449, V _a2450, V _a2451, V[] _rest2447) => {
MC[] _mc2453 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(s_2452, "replace", ref _mc2453[249], NewRegExp(RX24, "&", "g"), ((V)("&amp;"))), "replace", ref _mc2453[250], NewRegExp(RX23, "\"", "g"), ((V)("&quot;"))), "replace", ref _mc2453[251], NewRegExp(RX22, "\u00a0", "g"), ((V)("&nbsp;"))), "replace", ref _mc2453[252], NewRegExp(RX21, "<", "g"), ((V)("&lt;"))), "replace", ref _mc2453[253], NewRegExp(RX20, ">", "g"), ((V)("&gt;")));
return default;
}, 1, "", false);
escText_32 = Fn((V _self2454, int _argc2455, V s_2461, V _a2458, V _a2459, V _a2460, V[] _rest2456) => {
MC[] _mc2462 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(s_2461, "replace", ref _mc2462[254], NewRegExp(RX24, "&", "g"), ((V)("&amp;"))), "replace", ref _mc2462[255], NewRegExp(RX21, "<", "g"), ((V)("&lt;"))), "replace", ref _mc2462[256], NewRegExp(RX20, ">", "g"), ((V)("&gt;"))), "replace", ref _mc2462[257], NewRegExp(RX22, "\u00a0", "g"), ((V)("&nbsp;")));
return default;
}, 1, "", false);
F_34 = GetC(GV("Math", ref _ic1389[517]), "fround", ref _ic1389[518]);
InvokeC(Arr(((V)("x")), ((V)("y")), ((V)("width")), ((V)("height"))), "forEach", ref _mc2490[258], Fn((V _self2463, int _argc2464, V k_2470, V i_2471, V _a2468, V _a2469, V[] _rest2465) => {
IC[] _ic2472 = _ic;
Object_defineProperty(GetC(SVGRect_35, "prototype", ref _ic2472[519]), k_2470, Lit(ref _sh[64], _ln[64], Fn((V _self2473, int _argc2474, V _a2476, V _a2477, V _a2478, V _a2479, V[] _rest2475) => {
IC[] _ic2480 = _ic;
return GetK(GetC(_self2473, "_r", ref _ic2480[520]), i_2471);
return default;
}, 0, "get", false), Fn((V _self2481, int _argc2482, V v_2488, V _a2485, V _a2486, V _a2487, V[] _rest2483) => {
IC[] _ic2489 = _ic;
SetK(GetC(_self2481, "_r", ref _ic2489[521]), i_2471, ((V)(ToNum(v_2488))));
return default;
}, 1, "set", false), (true ? V.True : V.False)));
return default;
}, 2, "", false));
Object_defineProperty(GetC(SVGRect_35, "prototype", ref _ic1389[522]), ((V)("_r")), Lit(ref _sh[65], _ln[65], (true ? V.True : V.False), (false ? V.True : V.False), V.Null));
F32_38 = New(GV("Float32Array", ref _ic1389[523]), ((V)(1D)));
U32_39 = New(GV("Uint32Array", ref _ic1389[525]), GetC(F32_38, "buffer", ref _ic1389[524]));
SINZ_48 = Fn((V _self2491, int _argc2492, V r_2498, V _a2495, V _a2496, V _a2497, V[] _rest2493) => {
V v_2499 = default;
v_2499 = Call(F_34, V.Undef, ((V)(FdLibm.Sin(ToNum(r_2498)))));
return (Le(((V)(System.Math.Abs(ToNum(v_2499)))), Call(F_34, V.Undef, ((V)((1D / 4096D))))) ? ((V)(0D)) : v_2499);
return default;
}, 1, "", false);
COSZ_49 = Fn((V _self2500, int _argc2501, V r_2507, V _a2504, V _a2505, V _a2506, V[] _rest2502) => {
V v_2508 = default;
v_2508 = Call(F_34, V.Undef, ((V)(FdLibm.Cos(ToNum(r_2507)))));
return (Le(((V)(System.Math.Abs(ToNum(v_2508)))), Call(F_34, V.Undef, ((V)((1D / 4096D))))) ? ((V)(0D)) : v_2508);
return default;
}, 1, "", false);
PIF_50 = Call(F_34, V.Undef, ((V)(System.Math.PI)));
DEG_51 = Call(F_34, V.Undef, ((V)((ToNum(PIF_50) / 180D))));
CS_INH_60 = Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
CS_DEF_61 = Lit(ref _sh[67], _ln[67], ((V)("#000")), ((V)("1")), ((V)("nonzero")), ((V)("none")), ((V)("1")), ((V)("1")), ((V)("none")), ((V)("butt")), ((V)("miter")), ((V)("visible")), ((V)("#000")), ((V)("1")), ((V)("inline")), ((V)("#000")), ((V)("1")));
CS_PAINT_62 = Lit(ref _sh[68], _ln[68], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
CS_NUM_63 = Lit(ref _sh[69], _ln[69], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
NAMED_64 = Lit(ref _sh[70], _ln[70], Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(255D)), ((V)(255D)), ((V)(255D))), Arr(((V)(255D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(128D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(255D))), Arr(((V)(255D)), ((V)(255D)), ((V)(0D))), Arr(((V)(255D)), ((V)(165D)), ((V)(0D))), Arr(((V)(255D)), ((V)(192D)), ((V)(203D))), Arr(((V)(128D)), ((V)(0D)), ((V)(128D))), Arr(((V)(165D)), ((V)(42D)), ((V)(42D))), Arr(((V)(128D)), ((V)(128D)), ((V)(128D))), Arr(((V)(128D)), ((V)(128D)), ((V)(128D))), Arr(((V)(255D)), ((V)(215D)), ((V)(0D))));
InvokeC(Object_keys(CS_DEF_61), "forEach", ref _mc2490[259], Fn((V _self2509, int _argc2510, V k_2516, V _a2513, V _a2514, V _a2515, V[] _rest2511) => {
IC[] _ic2517 = _ic;
Object_defineProperty(GetC(CStyle_68, "prototype", ref _ic2517[526]), k_2516, Lit(ref _sh[71], _ln[71], Fn((V _self2518, int _argc2519, V _a2521, V _a2522, V _a2523, V _a2524, V[] _rest2520) => {
IC[] _ic2525 = _ic;
return (Truthy((GetC(_self2518, "_el", ref _ic2525[528]) is var _t2526 && !Truthy(_t2526) ? _t2526 : (SEqN(GetC(GetC(_self2518, "_el", ref _ic2525[529]), "nodeType", ref _ic2525[530]), 1D) ? V.True : V.False))) ? Call(computed_67, V.Undef, GetC(_self2518, "_el", ref _ic2525[527]), k_2516) : GetK(CS_DEF_61, k_2516));
return default;
}, 0, "get", false), (true ? V.True : V.False)));
return default;
}, 1, "", false));
SetC(GetC(CStyle_68, "prototype", ref _ic1389[534]), "getPropertyValue", Fn((V _self2527, int _argc2528, V k_2534, V _a2531, V _a2532, V _a2533, V[] _rest2529) => {
MC[] _mc2538 = _mc;
IC[] _ic2537 = _ic;
V c_2535 = default;
c_2535 = Call(camel_13, V.Undef, k_2534);
return (Truthy(InvokeC(GetC(GetC(GV("Object", ref _ic2537[531]), "prototype", ref _ic2537[532]), "hasOwnProperty", ref _ic2537[533]), "call", ref _mc2538[260], CS_DEF_61, c_2535)) ? GetK(_self2527, c_2535) : (GetK(_self2527, c_2535) is var _t2536 && Truthy(_t2536) ? _t2536 : ((V)(""))));
return default;
}, 1, "", false), ref _ic1389[535]);
SetC(GetC(Mat_69, "prototype", ref _ic1389[562]), "multiply", Fn((V _self2539, int _argc2540, V o_2546, V _a2543, V _a2544, V _a2545, V[] _rest2541) => {
IC[] _ic2547 = _ic;
return New(Mat_69, ((V)(((ToNum(GetC(_self2539, "a", ref _ic2547[536])) * ToNum(GetC(o_2546, "a", ref _ic2547[537]))) + (ToNum(GetC(_self2539, "c", ref _ic2547[538])) * ToNum(GetC(o_2546, "b", ref _ic2547[539])))))), ((V)(((ToNum(GetC(_self2539, "b", ref _ic2547[540])) * ToNum(GetC(o_2546, "a", ref _ic2547[541]))) + (ToNum(GetC(_self2539, "d", ref _ic2547[542])) * ToNum(GetC(o_2546, "b", ref _ic2547[543])))))), ((V)(((ToNum(GetC(_self2539, "a", ref _ic2547[544])) * ToNum(GetC(o_2546, "c", ref _ic2547[545]))) + (ToNum(GetC(_self2539, "c", ref _ic2547[546])) * ToNum(GetC(o_2546, "d", ref _ic2547[547])))))), ((V)(((ToNum(GetC(_self2539, "b", ref _ic2547[548])) * ToNum(GetC(o_2546, "c", ref _ic2547[549]))) + (ToNum(GetC(_self2539, "d", ref _ic2547[550])) * ToNum(GetC(o_2546, "d", ref _ic2547[551])))))), Add(((V)(((ToNum(GetC(_self2539, "a", ref _ic2547[552])) * ToNum(GetC(o_2546, "e", ref _ic2547[553]))) + (ToNum(GetC(_self2539, "c", ref _ic2547[554])) * ToNum(GetC(o_2546, "f", ref _ic2547[555])))))), GetC(_self2539, "e", ref _ic2547[556])), Add(((V)(((ToNum(GetC(_self2539, "b", ref _ic2547[557])) * ToNum(GetC(o_2546, "e", ref _ic2547[558]))) + (ToNum(GetC(_self2539, "d", ref _ic2547[559])) * ToNum(GetC(o_2546, "f", ref _ic2547[560])))))), GetC(_self2539, "f", ref _ic2547[561])));
return default;
}, 1, "", false), ref _ic1389[563]);
SetC(GetC(Mat_69, "prototype", ref _ic1389[580]), "inverse", Fn((V _self2548, int _argc2549, V _a2551, V _a2552, V _a2553, V _a2554, V[] _rest2550) => {
IC[] _ic2556 = _ic;
V det_2555 = default;
det_2555 = ((V)(((ToNum(GetC(_self2548, "a", ref _ic2556[564])) * ToNum(GetC(_self2548, "d", ref _ic2556[565]))) - (ToNum(GetC(_self2548, "b", ref _ic2556[566])) * ToNum(GetC(_self2548, "c", ref _ic2556[567]))))));
if (!(Truthy(det_2555))) {
return New(Mat_69, ((V)(double.NaN)), ((V)(double.NaN)), ((V)(double.NaN)), ((V)(double.NaN)), ((V)(double.NaN)), ((V)(double.NaN)));
}
return New(Mat_69, ((V)((ToNum(GetC(_self2548, "d", ref _ic2556[568])) / ToNum(det_2555)))), ((V)(((-ToNum(GetC(_self2548, "b", ref _ic2556[569]))) / ToNum(det_2555)))), ((V)(((-ToNum(GetC(_self2548, "c", ref _ic2556[570]))) / ToNum(det_2555)))), ((V)((ToNum(GetC(_self2548, "a", ref _ic2556[571])) / ToNum(det_2555)))), ((V)((((ToNum(GetC(_self2548, "c", ref _ic2556[572])) * ToNum(GetC(_self2548, "f", ref _ic2556[573]))) - (ToNum(GetC(_self2548, "d", ref _ic2556[574])) * ToNum(GetC(_self2548, "e", ref _ic2556[575])))) / ToNum(det_2555)))), ((V)((((ToNum(GetC(_self2548, "b", ref _ic2556[576])) * ToNum(GetC(_self2548, "e", ref _ic2556[577]))) - (ToNum(GetC(_self2548, "a", ref _ic2556[578])) * ToNum(GetC(_self2548, "f", ref _ic2556[579])))) / ToNum(det_2555)))));
return default;
}, 0, "", false), ref _ic1389[581]);
SetC(GetC(Pt_70, "prototype", ref _ic1389[592]), "matrixTransform", Fn((V _self2557, int _argc2558, V m_2564, V _a2561, V _a2562, V _a2563, V[] _rest2559) => {
IC[] _ic2565 = _ic;
return New(Pt_70, Add(((V)(((ToNum(GetC(m_2564, "a", ref _ic2565[582])) * ToNum(GetC(_self2557, "x", ref _ic2565[583]))) + (ToNum(GetC(m_2564, "c", ref _ic2565[584])) * ToNum(GetC(_self2557, "y", ref _ic2565[585])))))), GetC(m_2564, "e", ref _ic2565[586])), Add(((V)(((ToNum(GetC(m_2564, "b", ref _ic2565[587])) * ToNum(GetC(_self2557, "x", ref _ic2565[588]))) + (ToNum(GetC(m_2564, "d", ref _ic2565[589])) * ToNum(GetC(_self2557, "y", ref _ic2565[590])))))), GetC(m_2564, "f", ref _ic2565[591])));
return default;
}, 1, "", false), ref _ic1389[593]);
SetC(GetC(Element_18, "prototype", ref _ic1389[600]), "getCTM", Fn((V _self2566, int _argc2567, V _a2569, V _a2570, V _a2571, V _a2572, V[] _rest2568) => {
MC[] _mc2579 = _mc;
IC[] _ic2576 = _ic;
V m_2573 = default;
V e_2574 = default;
V t_2575 = default;
if (!SEq(GetC(_self2566, "namespaceURI", ref _ic2576[594]), SVG_NS_9)) {
return V.Null;
}
if (SEqS(GetC(_self2566, "localName", ref _ic2576[595]), "svg")) {
return New(Mat_69, ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)));
}
m_2573 = V.Null;
e_2574 = _self2566;
while (Truthy(((e_2574 is var _t2577 && !Truthy(_t2577) ? _t2577 : (SEqN(GetC(e_2574, "nodeType", ref _ic2576[596]), 1D) ? V.True : V.False)) is var _t2578 && !Truthy(_t2578) ? _t2578 : (!SEqS(GetC(e_2574, "localName", ref _ic2576[597]), "svg") ? V.True : V.False)))) {
t_2575 = Call(parseTransform_59, V.Undef, InvokeC(e_2574, "getAttribute", ref _mc2579[261], ((V)("transform"))));
if (Truthy(t_2575)) {
m_2573 = Call(mul_58, V.Undef, t_2575, m_2573);
}
e_2574 = GetC(e_2574, "parentNode", ref _ic2576[598]);
}
if ((!(Truthy(e_2574)) || !SEqN(GetC(e_2574, "nodeType", ref _ic2576[599]), 1D))) {
return V.Null;
}
m_2573 = (m_2573 is var _t2580 && Truthy(_t2580) ? _t2580 : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D))));
return New(Mat_69, GetI(m_2573, 0), GetI(m_2573, 1), GetI(m_2573, 2), GetI(m_2573, 3), GetI(m_2573, 4), GetI(m_2573, 5));
return default;
}, 0, "", false), ref _ic1389[601]);
SetC(GetC(Element_18, "prototype", ref _ic1389[604]), "getScreenCTM", GetC(GetC(Element_18, "prototype", ref _ic1389[602]), "getCTM", ref _ic1389[603]), ref _ic1389[605]);
hostRect_71 = GetC(GetC(Element_18, "prototype", ref _ic1389[606]), "getBoundingClientRect", ref _ic1389[607]);
SetC(GetC(Element_18, "prototype", ref _ic1389[627]), "getBoundingClientRect", Fn((V _self2581, int _argc2582, V _a2584, V _a2585, V _a2586, V _a2587, V[] _rest2583) => {
MC[] _mc2592 = _mc;
IC[] _ic2591 = _ic;
V m_2588 = default;
V b_2589 = default;
V r_2590 = default;
if (((SEq(GetC(_self2581, "namespaceURI", ref _ic2591[608]), SVG_NS_9) && !SEqS(GetC(_self2581, "localName", ref _ic2591[609]), "svg")) && !(Truthy(GetC(_self2581, "__rect", ref _ic2591[610]))))) {
m_2588 = InvokeC(_self2581, "getCTM", ref _mc2592[262]);
if (Truthy(m_2588)) {
b_2589 = Call(boxOf_57, V.Undef, _self2581);
r_2590 = (Truthy(b_2589) ? Call(mapRect_43, V.Undef, Arr(GetC(m_2588, "a", ref _ic2591[611]), GetC(m_2588, "b", ref _ic2591[612]), GetC(m_2588, "c", ref _ic2591[613]), GetC(m_2588, "d", ref _ic2591[614]), GetC(m_2588, "e", ref _ic2591[615]), GetC(m_2588, "f", ref _ic2591[616])), b_2589) : Lit(ref _sh[72], _ln[72], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[73], _ln[73], GetC(r_2590, "x", ref _ic2591[617]), GetC(r_2590, "y", ref _ic2591[618]), GetC(r_2590, "x", ref _ic2591[619]), GetC(r_2590, "y", ref _ic2591[620]), GetC(r_2590, "w", ref _ic2591[621]), GetC(r_2590, "h", ref _ic2591[622]), Add(GetC(r_2590, "x", ref _ic2591[623]), GetC(r_2590, "w", ref _ic2591[624])), Add(GetC(r_2590, "y", ref _ic2591[625]), GetC(r_2590, "h", ref _ic2591[626])));
}
}
return InvokeC(hostRect_71, "call", ref _mc2592[263], _self2581);
return default;
}, 0, "", false), ref _ic1389[628]);
GEO_ATTRS_72 = Lit(ref _sh[74], _ln[74], Arr(((V)("x")), ((V)("y")), ((V)("width")), ((V)("height")), ((V)("rx")), ((V)("ry"))), Arr(((V)("cx")), ((V)("cy")), ((V)("r"))), Arr(((V)("cx")), ((V)("cy")), ((V)("rx")), ((V)("ry"))), Arr(((V)("x1")), ((V)("y1")), ((V)("x2")), ((V)("y2"))), Arr(((V)("points"))), Arr(((V)("points"))));
SetC(GetC(Element_18, "prototype", ref _ic1389[630]), "getTotalLength", Fn((V _self2593, int _argc2594, V _a2596, V _a2597, V _a2598, V _a2599, V[] _rest2595) => {
IC[] _ic2601 = _ic;
V g_2600 = default;
g_2600 = Call(geoOf_73, V.Undef, _self2593);
return (Truthy(g_2600) ? GetC(g_2600, "len", ref _ic2601[629]) : ((V)(0D)));
return default;
}, 0, "", false), ref _ic1389[631]);
SetC(GetC(Element_18, "prototype", ref _ic1389[643]), "getPointAtLength", Fn((V _self2602, int _argc2603, V L_2609, V _a2606, V _a2607, V _a2608, V[] _rest2604) => {
IC[] _ic2624 = _ic;
V g_2610 = default;
V left_2611 = default;
V last_2612 = default;
V s_2613 = default;
V p_2614 = default;
V n_2615 = default;
V m_2616 = default;
V j_2617 = default;
V ax_2618 = default;
V ay_2619 = default;
V bx_2620 = default;
V by_2621 = default;
V sl_2622 = default;
V f_2623 = default;
g_2610 = Call(geoOf_73, V.Undef, _self2602);
if ((!(Truthy(g_2610)) || !(Truthy(GetLen(GetC(g_2610, "subs", ref _ic2624[632])))))) {
return New(Pt_70, ((V)(0D)), ((V)(0D)));
}
left_2611 = ((V)(Max(0D, Min(ToNum(GetC(g_2610, "len", ref _ic2624[633])), ToNum((((V)(ToNum(L_2609))) is var _t2625 && Truthy(_t2625) ? _t2625 : ((V)(0D))))))));
last_2612 = V.Null;
{
s_2613 = ((V)(0D));
while (true) {
if (!(Lt(s_2613, GetLen(GetC(g_2610, "subs", ref _ic2624[634]))))) break;
p_2614 = GetC(GetK(GetC(g_2610, "subs", ref _ic2624[635]), s_2613), "p", ref _ic2624[636]);
n_2615 = GetLen(p_2614);
m_2616 = (Truthy(GetC(GetK(GetC(g_2610, "subs", ref _ic2624[637]), s_2613), "closed", ref _ic2624[638])) ? Add(n_2615, ((V)(2D))) : n_2615);
{
j_2617 = ((V)(2D));
while (true) {
if (!(Lt(j_2617, m_2616))) break;
ax_2618 = GetIdx(p_2614, (ToNum(j_2617) - 2D));
ay_2619 = GetIdx(p_2614, (ToNum(j_2617) - 1D));
bx_2620 = GetIdx(p_2614, (ToNum(j_2617) % ToNum(n_2615)));
by_2621 = GetIdx(p_2614, (ToNum(Add(j_2617, ((V)(1D)))) % ToNum(n_2615)));
sl_2622 = ((V)(Hypot((ToNum(bx_2620) - ToNum(ax_2618)), (ToNum(by_2621) - ToNum(ay_2619)))));
if ((Le(left_2611, sl_2622) && GtN(sl_2622, 0D))) {
f_2623 = ((V)((ToNum(left_2611) / ToNum(sl_2622))));
return New(Pt_70, Add(ax_2618, ((V)(((ToNum(bx_2620) - ToNum(ax_2618)) * ToNum(f_2623))))), Add(ay_2619, ((V)(((ToNum(by_2621) - ToNum(ay_2619)) * ToNum(f_2623))))));
}
left_2611 = ((V)((ToNum(left_2611) - ToNum(sl_2622))));
last_2612 = Arr(bx_2620, by_2621);
j_2617 = Add(j_2617, ((V)(2D)));
}
}
PostInc(ref s_2613, 1D);
}
}
return (Truthy(last_2612) ? New(Pt_70, GetI(last_2612, 0), GetI(last_2612, 1)) : New(Pt_70, GetI(GetC(GetI(GetC(g_2610, "subs", ref _ic2624[639]), 0), "p", ref _ic2624[640]), 0), GetI(GetC(GetI(GetC(g_2610, "subs", ref _ic2624[641]), 0), "p", ref _ic2624[642]), 1)));
return default;
}, 1, "", false), ref _ic1389[644]);
SetC(GetC(Element_18, "prototype", ref _ic1389[655]), "isPointInFill", Fn((V _self2628, int _argc2629, V pt_2635, V _a2632, V _a2633, V _a2634, V[] _rest2630) => {
IC[] _ic2648 = _ic;
V g_2636 = default;
V x_2637 = default;
V y_2638 = default;
V w_2639 = default;
V s_2640 = default;
V p_2641 = default;
V n_2642 = default;
V j_2643 = default;
V x1_2644 = default;
V y1_2645 = default;
V x2_2646 = default;
V y2_2647 = default;
g_2636 = Call(geoOf_73, V.Undef, _self2628);
if ((!(Truthy(g_2636)) || !(Truthy(pt_2635)))) {
return (false ? V.True : V.False);
}
x_2637 = ((V)(ToNum(GetC(pt_2635, "x", ref _ic2648[645]))));
y_2638 = ((V)(ToNum(GetC(pt_2635, "y", ref _ic2648[646]))));
if (!((((Ge(x_2637, GetC(g_2636, "x0", ref _ic2648[647])) && Le(x_2637, GetC(g_2636, "x1", ref _ic2648[648]))) && Ge(y_2638, GetC(g_2636, "y0", ref _ic2648[649]))) && Le(y_2638, GetC(g_2636, "y1", ref _ic2648[650]))))) {
return (false ? V.True : V.False);
}
w_2639 = ((V)(0D));
{
s_2640 = ((V)(0D));
while (true) {
if (!(Lt(s_2640, GetLen(GetC(g_2636, "subs", ref _ic2648[651]))))) break;
p_2641 = GetC(GetK(GetC(g_2636, "subs", ref _ic2648[652]), s_2640), "p", ref _ic2648[653]);
n_2642 = GetLen(p_2641);
if (LtN(n_2642, 6D)) {
goto _cont2649;
}
{
j_2643 = ((V)(0D));
while (true) {
if (!(Lt(j_2643, n_2642))) break;
x1_2644 = GetK(p_2641, j_2643);
y1_2645 = GetK(p_2641, Add(j_2643, ((V)(1D))));
x2_2646 = GetIdx(p_2641, (ToNum(Add(j_2643, ((V)(2D)))) % ToNum(n_2642)));
y2_2647 = GetIdx(p_2641, (ToNum(Add(j_2643, ((V)(3D)))) % ToNum(n_2642)));
if (Le(y1_2645, y_2638)) {
if ((Gt(y2_2647, y_2638) && ((((ToNum(x2_2646) - ToNum(x1_2644)) * (ToNum(y_2638) - ToNum(y1_2645))) - ((ToNum(x_2637) - ToNum(x1_2644)) * (ToNum(y2_2647) - ToNum(y1_2645)))) > 0D))) {
PostInc(ref w_2639, 1D);
}
} else {
if ((Le(y2_2647, y_2638) && ((((ToNum(x2_2646) - ToNum(x1_2644)) * (ToNum(y_2638) - ToNum(y1_2645))) - ((ToNum(x_2637) - ToNum(x1_2644)) * (ToNum(y2_2647) - ToNum(y1_2645)))) < 0D))) {
PostInc(ref w_2639, -1D);
}
}
j_2643 = Add(j_2643, ((V)(2D)));
}
}
_cont2649: ;
PostInc(ref s_2640, 1D);
}
}
return ((Truthy(GetC(g_2636, "rule", ref _ic2648[654])) ? ((System.Math.Abs(ToNum(w_2639)) % 2D) == 1D) : !SEqN(w_2639, 0D)) ? V.True : V.False);
return default;
}, 1, "", false), ref _ic1389[656]);
SetC(GetC(Element_18, "prototype", ref _ic1389[657]), "isPointInStroke", Fn((V _self2651, int _argc2652, V _a2654, V _a2655, V _a2656, V _a2657, V[] _rest2653) => {
return (false ? V.True : V.False);
return default;
}, 0, "", false), ref _ic1389[658]);
CANVASES_77 = NewObj(0).V;
SetC(GetC(Ctx2D_78, "prototype", ref _ic1389[660]), "createImageData", Fn((V _self2658, int _argc2659, V w_2665, V h_2666, V _a2663, V _a2664, V[] _rest2660) => {
IC[] _ic2667 = _ic;
return Lit(ref _sh[75], _ln[75], w_2665, h_2666, New(GV("Uint8ClampedArray", ref _ic2667[659]), ((V)(((ToNum(w_2665) * ToNum(h_2666)) * 4D)))));
return default;
}, 2, "", false), ref _ic1389[661]);
SetC(GetC(Ctx2D_78, "prototype", ref _ic1389[667]), "putImageData", Fn((V _self2668, int _argc2669, V im_2675, V _a2672, V _a2673, V _a2674, V[] _rest2670) => {
IC[] _ic2676 = _ic;
SetC(GetC(_self2668, "canvas", ref _ic2676[665]), "_pixels", Lit(ref _sh[76], _ln[76], GetC(im_2675, "width", ref _ic2676[662]), GetC(im_2675, "height", ref _ic2676[663]), GetC(im_2675, "data", ref _ic2676[664])), ref _ic2676[666]);
return default;
}, 1, "", false), ref _ic1389[668]);
SetC(GetC(Ctx2D_78, "prototype", ref _ic1389[674]), "getImageData", Fn((V _self2677, int _argc2678, V x_2684, V y_2685, V w_2686, V h_2687, V[] _rest2679) => {
MC[] _mc2690 = _mc;
IC[] _ic2689 = _ic;
V p_2688 = default;
p_2688 = GetC(GetC(_self2677, "canvas", ref _ic2689[669]), "_pixels", ref _ic2689[670]);
return (Truthy(p_2688) ? Lit(ref _sh[77], _ln[77], GetC(p_2688, "width", ref _ic2689[671]), GetC(p_2688, "height", ref _ic2689[672]), GetC(p_2688, "data", ref _ic2689[673])) : InvokeC(_self2677, "createImageData", ref _mc2690[264], w_2686, h_2687));
return default;
}, 4, "", false), ref _ic1389[675]);
SetC(GetC(Ctx2D_78, "prototype", ref _ic1389[676]), "createPattern", Fn((V _self2691, int _argc2692, V src_2698, V rep_2699, V _a2696, V _a2697, V[] _rest2693) => {
return Lit(ref _sh[78], _ln[78], src_2698, rep_2699);
return default;
}, 2, "", false), ref _ic1389[677]);
SetC(GetC(Ctx2D_78, "prototype", ref _ic1389[685]), "fillRect", Fn((V _self2700, int _argc2701, V x_2707, V y_2708, V w_2709, V h_2710, V[] _rest2702) => {
IC[] _ic2711 = _ic;
if (Truthy((GetC(_self2700, "fillStyle", ref _ic2711[678]) is var _t2712 && !Truthy(_t2712) ? _t2712 : GetC(GetC(_self2700, "fillStyle", ref _ic2711[679]), "pattern", ref _ic2711[680])))) {
SetC(GetC(_self2700, "canvas", ref _ic2711[683]), "_tiled", Lit(ref _sh[79], _ln[79], GetC(GetC(_self2700, "fillStyle", ref _ic2711[681]), "pattern", ref _ic2711[682]), w_2709, h_2710), ref _ic2711[684]);
}
return default;
}, 4, "", false), ref _ic1389[686]);
InvokeC(Arr(((V)("clearRect")), ((V)("save")), ((V)("restore")), ((V)("translate")), ((V)("scale")), ((V)("rotate")), ((V)("beginPath")), ((V)("closePath")), ((V)("moveTo")), ((V)("lineTo")), ((V)("arc")), ((V)("fill")), ((V)("stroke")), ((V)("drawImage")), ((V)("setTransform"))), "forEach", ref _mc2490[265], Fn((V _self2713, int _argc2714, V k_2720, V _a2717, V _a2718, V _a2719, V[] _rest2715) => {
IC[] _ic2728 = _ic;
SetK(GetC(Ctx2D_78, "prototype", ref _ic2728[687]), k_2720, Fn((V _self2721, int _argc2722, V _a2724, V _a2725, V _a2726, V _a2727, V[] _rest2723) => {

return default;
}, 0, "", false));
return default;
}, 1, "", false));
SetC(root_8, "RigDomShim", Lit(ref _sh[80], _ln[80], install_79), ref _ic1389[688]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
