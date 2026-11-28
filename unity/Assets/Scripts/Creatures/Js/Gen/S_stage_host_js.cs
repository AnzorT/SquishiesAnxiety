// stage-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_stage_host_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("(translate|scale|rotate)\\(([^)]*)\\)", "g");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("inset\\(([^)]*)\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("\\s+", "");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile("%$", "");

        static readonly IC[] _ic = new IC[78];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
V S_9 = default;
V api_10 = default;
V RE_11 = default;
V matrix_12 = default;
V num_13 = default;
V tm_14 = default;
api_10 = Fn((V _self15, int _argc16, V page_22, V _a19, V _a20, V _a21, V[] _rest17) => {
V s_23 = default;
s_23 = GetK(S_9, page_22);
return ((s_23 is var _t24 && !Truthy(_t24) ? _t24 : GetK(GetC(s_23, "win", ref _ic[0]), ((V)(JsStrBuf.Begin().V(page_22).S("Stage").End())))) is var _t25 && Truthy(_t25) ? _t25 : V.Null);
return default;
}, 1, "api", false);
matrix_12 = Fn((V _self26, int _argc27, V tf_33, V _a30, V _a31, V _a32, V[] _rest28) => {
V m_34 = default;
V r_35 = default;
V a_36 = default;
V t_37 = default;
V i_38 = default;
V q_39 = default;
V c_40 = default;
V s_41 = default;
m_34 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)));
Set(RE_11, "lastIndex", ((V)(0D)));
while (Truthy((r_35 = InvokeC(RE_11, "exec", ref _ic[1], (tf_33 is var _t42 && Truthy(_t42) ? _t42 : ((V)(""))))))) {
a_36 = InvokeC(GetIdx(r_35, 2D), "split", ref _ic[2], ((V)(",")));
{
i_38 = ((V)(0D));
while (true) {
if (!(Lt(i_38, GetC(a_36, "length", ref _ic[3])))) break;
SetK(a_36, i_38, ((V)(ParseFloat(GetK(a_36, i_38)))));
PostInc(ref i_38, 1D);
}
}
if (SEqS(GetIdx(r_35, 1D), "translate")) {
t_37 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), GetIdx(a_36, 0D), (GtN(GetC(a_36, "length", ref _ic[4]), 1D) ? GetIdx(a_36, 1D) : ((V)(0D))));
} else {
if (SEqS(GetIdx(r_35, 1D), "scale")) {
t_37 = Arr(GetIdx(a_36, 0D), ((V)(0D)), ((V)(0D)), (GtN(GetC(a_36, "length", ref _ic[5]), 1D) ? GetIdx(a_36, 1D) : GetIdx(a_36, 0D)), ((V)(0D)), ((V)(0D)));
} else {
q_39 = ((V)(((ToNum(GetIdx(a_36, 0D)) * System.Math.PI) / 180D)));
c_40 = ((V)(FdLibm.Cos(ToNum(q_39))));
s_41 = ((V)(FdLibm.Sin(ToNum(q_39))));
t_37 = Arr(c_40, s_41, ((V)((-ToNum(s_41)))), c_40, ((V)(0D)), ((V)(0D)));
}
}
m_34 = Arr(((V)(((ToNum(GetIdx(m_34, 0D)) * ToNum(GetIdx(t_37, 0D))) + (ToNum(GetIdx(m_34, 2D)) * ToNum(GetIdx(t_37, 1D)))))), ((V)(((ToNum(GetIdx(m_34, 1D)) * ToNum(GetIdx(t_37, 0D))) + (ToNum(GetIdx(m_34, 3D)) * ToNum(GetIdx(t_37, 1D)))))), ((V)(((ToNum(GetIdx(m_34, 0D)) * ToNum(GetIdx(t_37, 2D))) + (ToNum(GetIdx(m_34, 2D)) * ToNum(GetIdx(t_37, 3D)))))), ((V)(((ToNum(GetIdx(m_34, 1D)) * ToNum(GetIdx(t_37, 2D))) + (ToNum(GetIdx(m_34, 3D)) * ToNum(GetIdx(t_37, 3D)))))), Add(((V)(((ToNum(GetIdx(m_34, 0D)) * ToNum(GetIdx(t_37, 4D))) + (ToNum(GetIdx(m_34, 2D)) * ToNum(GetIdx(t_37, 5D)))))), GetIdx(m_34, 4D)), Add(((V)(((ToNum(GetIdx(m_34, 1D)) * ToNum(GetIdx(t_37, 4D))) + (ToNum(GetIdx(m_34, 3D)) * ToNum(GetIdx(t_37, 5D)))))), GetIdx(m_34, 5D)));
}
return m_34;
return default;
}, 1, "matrix", false);
num_13 = Fn((V _self44, int _argc45, V v_51, V d_52, V _a49, V _a50, V[] _rest46) => {
V n_53 = default;
n_53 = ((V)(ParseFloat(v_51)));
return (double.IsNaN(ToNum(n_53)) ? d_52 : n_53);
return default;
}, 2, "num", false);
tm_14 = Fn((V _self54, int _argc55, V el_61, V _a58, V _a59, V _a60, V[] _rest56) => {
V t_62 = default;
t_62 = GetC(GetC(el_61, "style", ref _ic[6]), "transform", ref _ic[7]);
if ((!(Truthy(GetC(el_61, "__tmM", ref _ic[8]))) || !SEq(GetC(el_61, "__tmS", ref _ic[9]), t_62))) {
Set(el_61, "__tmS", t_62);
Set(el_61, "__tmM", Call(matrix_12, V.Undef, t_62));
}
return GetC(el_61, "__tmM", ref _ic[10]);
return default;
}, 1, "tm", false);
S_9 = (GetC(G_8, "__stages", ref _ic[11]) is var _t63 && Truthy(_t63) ? _t63 : Set(G_8, "__stages", NewObj(0).V));
RE_11 = NewRegExp(RX0, "(translate|scale|rotate)\\(([^)]*)\\)", "g");
Set(G_8, "__stage", NewObj(7).Put("size", Fn((V _self64, int _argc65, V page_71, V w_72, V h_73, V _a70, V[] _rest66) => {
V s_74 = default;
s_74 = GetK(S_9, page_71);
if (Truthy(s_74)) {
Set(GetC(s_74, "win", ref _ic[12]), "innerWidth", w_72);
Set(GetC(s_74, "win", ref _ic[13]), "innerHeight", h_73);
}
return default;
}, 3, "size", false)).Put("ready", Fn((V _self75, int _argc76, V page_82, V _a79, V _a80, V _a81, V[] _rest77) => {
return (!(!(Truthy(Call(api_10, V.Undef, page_82)))) ? V.True : V.False);
return default;
}, 1, "ready", false)).Put("call", Fn((V _self83, int _argc84, V page_90, V fn_91, V json_92, V _a89, V[] _rest85) => {
V a_93 = default;
a_93 = Call(api_10, V.Undef, page_90);
if ((!(Truthy(a_93)) || !string.Equals(Typeof(GetK(a_93, fn_91)), "function"))) {
return (false ? V.True : V.False);
}
InvokeC(GetK(a_93, fn_91), "apply", ref _ic[15], a_93, (Truthy(json_92) ? InvokeC(G("JSON"), "parse", ref _ic[14], json_92) : Arr()));
if (Truthy(GetC(a_93, "_C", ref _ic[16]))) {
InvokeC(GetC(a_93, "_C", ref _ic[19]), "forEach", ref _ic[20], Fn((V _self94, int _argc95, V c_101, V _a98, V _a99, V _a100, V[] _rest96) => {
if (Truthy(GetC(c_101, "I", ref _ic[17]))) {
Set(GetC(c_101, "I", ref _ic[18]), "sqHold", (false ? V.True : V.False));
}
return default;
}, 1, "", false));
}
return (true ? V.True : V.False);
return default;
}, 3, "call", false)).Put("out", Fn((V _self102, int _argc103, V page_109, V _a106, V _a107, V _a108, V[] _rest104) => {
V s_110 = default;
V k_111 = default;
V o_112 = default;
s_110 = GetK(S_9, page_109);
if (!(Truthy(s_110))) {
return ((V)("[]"));
}
k_111 = ((V)(JsStrBuf.Begin().S("__").V(page_109).S("Out").End()));
o_112 = GetK(GetC(s_110, "win", ref _ic[21]), k_111);
if ((!(Truthy(o_112)) || !(Truthy(GetC(o_112, "length", ref _ic[22]))))) {
return ((V)("[]"));
}
SetK(GetC(s_110, "win", ref _ic[23]), k_111, Arr());
return InvokeC(G("JSON"), "stringify", ref _ic[24], o_112);
return default;
}, 1, "out", false)).Put("read", Fn((V _self113, int _argc114, V page_120, V holds_121, V _a118, V _a119, V[] _rest115) => {
V a_122 = default;
V @out_123 = default;
V now_124 = default;
V s_125 = default;
a_122 = Call(api_10, V.Undef, page_120);
@out_123 = Arr();
if ((!(Truthy(a_122)) || !(Truthy(GetC(a_122, "_C", ref _ic[25]))))) {
return @out_123;
}
now_124 = InvokeC(GetC(G_8, "performance", ref _ic[26]), "now", ref _ic[27]);
s_125 = GetK(S_9, page_120);
Set(s_125, "turn", ((V)(((double)(ToInt32(ToNum((GetC(s_125, "turn", ref _ic[28]) is var _t126 && Truthy(_t126) ? _t126 : ((V)(0D))))) ^ ToInt32(1D))))));
InvokeC(GetC(a_122, "_C", ref _ic[63]), "forEach", ref _ic[64], Fn((V _self127, int _argc128, V c_134, V _a131, V _a132, V _a133, V[] _rest129) => {
V st_135 = default;
V m_136 = default;
V I_137 = default;
V ticked_138 = default;
V held_139 = default;
V drawn_140 = default;
V idle_141 = default;
V next_142 = default;
V row_143 = default;
V ss_144 = default;
V sm_145 = default;
if (!(Truthy(GetC(c_134, "el", ref _ic[29])))) {
return default;
}
st_135 = GetC(GetC(c_134, "el", ref _ic[30]), "style", ref _ic[31]);
m_136 = Call(tm_14, V.Undef, GetC(c_134, "el", ref _ic[32]));
I_137 = GetC(c_134, "I", ref _ic[33]);
ticked_138 = ((!(Truthy(I_137)) || SEq(GetC(I_137, "sqT", ref _ic[34]), now_124)) ? V.True : V.False);
held_139 = (!(!(Truthy((I_137 is var _t146 && !Truthy(_t146) ? _t146 : GetC(I_137, "sqHold", ref _ic[35]))))) ? V.True : V.False);
drawn_140 = ((V)((Truthy((ticked_138 is var _t148 && !Truthy(_t148) ? _t148 : (((!(Truthy(I_137)) || !(Truthy(GetC(I_137, "generic", ref _ic[36])))) ? V.True : V.False) is var _t147 && Truthy(_t147) ? _t147 : GetC(I_137, "ready", ref _ic[37])))) ? 1D : 0D)));
idle_141 = (!(!(Truthy((((((((I_137 is var _t149 && !Truthy(_t149) ? _t149 : GetC(c_134, "moves", ref _ic[38])) is var _t150 && !Truthy(_t150) ? _t150 : (SEqN(GetC(GetC(c_134, "moves", ref _ic[39]), "length", ref _ic[40]), 0D) ? V.True : V.False)) is var _t151 && !Truthy(_t151) ? _t151 : GetC(I_137, "cur", ref _ic[41])) is var _t152 && !Truthy(_t152) ? _t152 : (SEqS(GetC(GetC(I_137, "cur", ref _ic[42]), "name", ref _ic[43]), "idle") ? V.True : V.False)) is var _t153 && !Truthy(_t153) ? _t153 : (!(Truthy(GetC(I_137, "prev", ref _ic[44]))) ? V.True : V.False)) is var _t154 && !Truthy(_t154) ? _t154 : (!(Truthy(GetC(I_137, "press", ref _ic[45]))) ? V.True : V.False)) is var _t155 && !Truthy(_t155) ? _t155 : (!(Truthy(GetC(I_137, "down", ref _ic[46]))) ? V.True : V.False))))) ? V.True : V.False);
if (GetC(c_134, "holdTurn", ref _ic[47]).IsNullish) {
Set(c_134, "holdTurn", ((V)(((double)(ToInt32(ToNum(Set(s_125, "turns", Add((GetC(s_125, "turns", ref _ic[48]) is var _t156 && Truthy(_t156) ? _t156 : ((V)(0D))), ((V)(1D)))))) & ToInt32(1D))))));
}
next_142 = (((!SEq(holds_121, (false ? V.True : V.False)) ? V.True : V.False) is var _t157 && !Truthy(_t157) ? _t157 : idle_141) is var _t158 && !Truthy(_t158) ? _t158 : ((((double)(ToInt32(ToNum(Add(GetC(s_125, "turn", ref _ic[49]), GetC(c_134, "holdTurn", ref _ic[50])))) & ToInt32(1D))) == 1D) ? V.True : V.False));
if (Truthy(I_137)) {
Set(I_137, "sqHold", next_142);
}
drawn_140 = ((V)(((double)(ToInt32(ToNum(drawn_140)) | ToInt32(((double)(ToInt32(((double)(ToInt32((Truthy(idle_141) ? 2D : 0D)) | ToInt32((Truthy(held_139) ? 4D : 0D))))) | ToInt32((Truthy(next_142) ? 8D : 0D)))))))));
row_143 = Arr(GetC(c_134, "id", ref _ic[51]), GetC(c_134, "key", ref _ic[52]), GetC(c_134, "inner", ref _ic[53]), GetIdx(m_136, 0D), GetIdx(m_136, 1D), GetIdx(m_136, 2D), GetIdx(m_136, 3D), GetIdx(m_136, 4D), GetIdx(m_136, 5D), Call(num_13, V.Undef, GetC(st_135, "opacity", ref _ic[54]), ((V)(1D))), Call(num_13, V.Undef, GetC(st_135, "zIndex", ref _ic[55]), ((V)(0D))), drawn_140);
if (Truthy(GetC(c_134, "sh", ref _ic[56]))) {
ss_144 = GetC(GetC(c_134, "sh", ref _ic[57]), "style", ref _ic[58]);
sm_145 = Call(tm_14, V.Undef, GetC(c_134, "sh", ref _ic[59]));
Invoke(row_143, "push", GetIdx(sm_145, 0D), GetIdx(sm_145, 1D), GetIdx(sm_145, 2D), GetIdx(sm_145, 3D), GetIdx(sm_145, 4D), GetIdx(sm_145, 5D), Call(num_13, V.Undef, GetC(ss_144, "opacity", ref _ic[60]), ((V)(1D))), Call(num_13, V.Undef, GetC(ss_144, "zIndex", ref _ic[61]), ((V)(0D))));
}
InvokeC(@out_123, "push", ref _ic[62], row_143);
return default;
}, 1, "", false));
return @out_123;
return default;
}, 2, "read", false)).Put("host", Fn((V _self159, int _argc160, V page_166, V id_167, V _a164, V _a165, V[] _rest161) => {
V a_168 = default;
V c_169 = default;
a_168 = Call(api_10, V.Undef, page_166);
c_169 = ((a_168 is var _t170 && !Truthy(_t170) ? _t170 : GetC(a_168, "_C", ref _ic[65])) is var _t171 && !Truthy(_t171) ? _t171 : InvokeC(GetC(a_168, "_C", ref _ic[66]), "get", ref _ic[67], id_167));
return (Truthy(c_169) ? GetC(c_169, "inner", ref _ic[68]) : V.Null);
return default;
}, 2, "host", false)).Put("clip", FnTup((V _self172, int _argc173, V page_179, V _a176, V _a177, V _a178, V[] _rest174) => {
V s_180 = default;
V cp_181 = default;
V r_182 = default;
V v_183 = default;
V W_184 = default;
V px_185 = default;
V right_186 = default;
V left_187 = default;
s_180 = GetK(S_9, page_179);
if (!(Truthy(s_180))) {
return Tup.Of(V.Null);
}
cp_181 = GetC(GetC(GetC(s_180, "board", ref _ic[69]), "style", ref _ic[70]), "clipPath", ref _ic[71]);
if (!(Truthy(cp_181))) {
return Tup.Of(V.Null);
}
r_182 = InvokeC(NewRegExp(RX1, "inset\\(([^)]*)\\)", ""), "exec", ref _ic[72], cp_181);
if (!(Truthy(r_182))) {
return Tup.Of(V.Null);
}
v_183 = InvokeC(InvokeC(GetIdx(r_182, 1D), "trim", ref _ic[73]), "split", ref _ic[74], NewRegExp(RX2, "\\s+", ""));
W_184 = GetC(GetC(s_180, "win", ref _ic[75]), "innerWidth", ref _ic[76]);
px_185 = Fn((V _self188, int _argc189, V x_195, V _a192, V _a193, V _a194, V[] _rest190) => {
return ((V)((Truthy(InvokeC(NewRegExp(RX3, "%$", ""), "test", ref _ic[77], x_195)) ? ((ParseFloat(x_195) / 100D) * ToNum(W_184)) : ParseFloat(x_195))));
return default;
}, 1, "", false);
right_186 = Call(px_185, V.Undef, (GetIdx(v_183, 1D) is var _t196 && Truthy(_t196) ? _t196 : GetIdx(v_183, 0D)));
left_187 = Call(px_185, V.Undef, ((GetIdx(v_183, 3D) is var _t197 && Truthy(_t197) ? _t197 : GetIdx(v_183, 1D)) is var _t198 && Truthy(_t198) ? _t198 : GetIdx(v_183, 0D)));
return new Tup(left_187, ((V)((ToNum(W_184) - ToNum(right_186)))));
return default;
}, 1, "clip", false)).V);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
