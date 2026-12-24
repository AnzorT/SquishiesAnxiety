// stage-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_stage_host_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("(translate|scale|rotate)\\(([^)]*)\\)", "g");
RX1 = JsRegExp.Compile("inset\\(([^)]*)\\)", "");
RX2 = JsRegExp.Compile("\\s+", "");
RX3 = JsRegExp.Compile("%$", "");
_ic = NewIC(73);
_mc = NewMC(14);
_sh = new Shape[1];
_ln = new string[][] {
new string[] { "size", "ready", "call", "out", "read", "host", "clip" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic67 = _ic;
V S_9 = default;
V api_10 = default;
V RE_11 = default;
V matrix_12 = default;
V num_13 = default;
V tm_14 = default;
api_10 = Fn((V _self15, int _argc16, V page_22, V _a19, V _a20, V _a21, V[] _rest17) => {
IC[] _ic24 = _ic;
V s_23 = default;
s_23 = GetK(S_9, page_22);
return ((s_23 is var _t25 && !Truthy(_t25) ? _t25 : GetK(GetC(s_23, "win", ref _ic24[0]), ((V)(JsStrBuf.Begin().V(page_22).S("Stage").End())))) is var _t26 && Truthy(_t26) ? _t26 : V.Null);
return default;
}, 1, "api", false);
matrix_12 = Fn((V _self27, int _argc28, V tf_34, V _a31, V _a32, V _a33, V[] _rest29) => {
MC[] _mc45 = _mc;
IC[] _ic43 = _ic;
V m_35 = default;
V r_36 = default;
V a_37 = default;
V t_38 = default;
V i_39 = default;
V q_40 = default;
V c_41 = default;
V s_42 = default;
m_35 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)));
SetC(RE_11, "lastIndex", ((V)(0D)), ref _ic43[1]);
while (Truthy((r_36 = InvokeC(RE_11, "exec", ref _mc45[0], (tf_34 is var _t44 && Truthy(_t44) ? _t44 : ((V)(""))))))) {
a_37 = InvokeC(GetI(r_36, 2), "split", ref _mc45[1], ((V)(",")));
{
i_39 = ((V)(0D));
while (true) {
if (!(Lt(i_39, GetLen(a_37)))) break;
SetK(a_37, i_39, ((V)(ParseFloat(GetK(a_37, i_39)))));
PostInc(ref i_39, 1D);
}
}
if (SEqS(GetI(r_36, 1), "translate")) {
t_38 = Arr(((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), GetI(a_37, 0), (GtN(GetLen(a_37), 1D) ? GetI(a_37, 1) : ((V)(0D))));
} else {
if (SEqS(GetI(r_36, 1), "scale")) {
t_38 = Arr(GetI(a_37, 0), ((V)(0D)), ((V)(0D)), (GtN(GetLen(a_37), 1D) ? GetI(a_37, 1) : GetI(a_37, 0)), ((V)(0D)), ((V)(0D)));
} else {
q_40 = ((V)(((ToNum(GetI(a_37, 0)) * System.Math.PI) / 180D)));
c_41 = ((V)(FdLibm.Cos(ToNum(q_40))));
s_42 = ((V)(FdLibm.Sin(ToNum(q_40))));
t_38 = Arr(c_41, s_42, ((V)((-ToNum(s_42)))), c_41, ((V)(0D)), ((V)(0D)));
}
}
m_35 = Arr(((V)(((ToNum(GetI(m_35, 0)) * ToNum(GetI(t_38, 0))) + (ToNum(GetI(m_35, 2)) * ToNum(GetI(t_38, 1)))))), ((V)(((ToNum(GetI(m_35, 1)) * ToNum(GetI(t_38, 0))) + (ToNum(GetI(m_35, 3)) * ToNum(GetI(t_38, 1)))))), ((V)(((ToNum(GetI(m_35, 0)) * ToNum(GetI(t_38, 2))) + (ToNum(GetI(m_35, 2)) * ToNum(GetI(t_38, 3)))))), ((V)(((ToNum(GetI(m_35, 1)) * ToNum(GetI(t_38, 2))) + (ToNum(GetI(m_35, 3)) * ToNum(GetI(t_38, 3)))))), Add(((V)(((ToNum(GetI(m_35, 0)) * ToNum(GetI(t_38, 4))) + (ToNum(GetI(m_35, 2)) * ToNum(GetI(t_38, 5)))))), GetI(m_35, 4)), Add(((V)(((ToNum(GetI(m_35, 1)) * ToNum(GetI(t_38, 4))) + (ToNum(GetI(m_35, 3)) * ToNum(GetI(t_38, 5)))))), GetI(m_35, 5)));
}
return m_35;
return default;
}, 1, "matrix", false);
num_13 = Fn((V _self47, int _argc48, V v_54, V d_55, V _a52, V _a53, V[] _rest49) => {
V n_56 = default;
n_56 = ((V)(ParseFloat(v_54)));
return (double.IsNaN(ToNum(n_56)) ? d_55 : n_56);
return default;
}, 2, "num", false);
tm_14 = Fn((V _self57, int _argc58, V el_64, V _a61, V _a62, V _a63, V[] _rest59) => {
IC[] _ic66 = _ic;
V t_65 = default;
t_65 = GetC(GetC(el_64, "style", ref _ic66[2]), "transform", ref _ic66[3]);
if ((!(Truthy(GetC(el_64, "__tmM", ref _ic66[4]))) || !SEq(GetC(el_64, "__tmS", ref _ic66[5]), t_65))) {
SetC(el_64, "__tmS", t_65, ref _ic66[6]);
SetC(el_64, "__tmM", Call(matrix_12, V.Undef, t_65), ref _ic66[7]);
}
return GetC(el_64, "__tmM", ref _ic66[8]);
return default;
}, 1, "tm", false);
S_9 = (GetC(G_8, "__stages", ref _ic67[9]) is var _t68 && Truthy(_t68) ? _t68 : SetC(G_8, "__stages", NewObj(0).V, ref _ic67[10]));
RE_11 = NewRegExp(RX0, "(translate|scale|rotate)\\(([^)]*)\\)", "g");
SetC(G_8, "__stage", Lit(ref _sh[0], _ln[0], Fn((V _self69, int _argc70, V page_76, V w_77, V h_78, V _a75, V[] _rest71) => {
IC[] _ic80 = _ic;
V s_79 = default;
s_79 = GetK(S_9, page_76);
if (Truthy(s_79)) {
SetC(GetC(s_79, "win", ref _ic80[11]), "innerWidth", w_77, ref _ic80[12]);
SetC(GetC(s_79, "win", ref _ic80[13]), "innerHeight", h_78, ref _ic80[14]);
}
return default;
}, 3, "size", false), Fn((V _self81, int _argc82, V page_88, V _a85, V _a86, V _a87, V[] _rest83) => {
return (!(!(Truthy(Call(api_10, V.Undef, page_88)))) ? V.True : V.False);
return default;
}, 1, "ready", false), Fn((V _self89, int _argc90, V page_96, V fn_97, V json_98, V _a95, V[] _rest91) => {
MC[] _mc101 = _mc;
IC[] _ic100 = _ic;
V a_99 = default;
a_99 = Call(api_10, V.Undef, page_96);
if ((!(Truthy(a_99)) || !string.Equals(Typeof(GetK(a_99, fn_97)), "function"))) {
return (false ? V.True : V.False);
}
InvokeC(GetK(a_99, fn_97), "apply", ref _mc101[3], a_99, (Truthy(json_98) ? InvokeC(GV("JSON", ref _ic100[15]), "parse", ref _mc101[2], json_98) : Arr()));
if (Truthy(GetC(a_99, "_C", ref _ic100[16]))) {
InvokeC(GetC(a_99, "_C", ref _ic100[20]), "forEach", ref _mc101[4], Fn((V _self102, int _argc103, V c_109, V _a106, V _a107, V _a108, V[] _rest104) => {
IC[] _ic110 = _ic;
if (Truthy(GetC(c_109, "I", ref _ic110[17]))) {
SetC(GetC(c_109, "I", ref _ic110[18]), "sqHold", (false ? V.True : V.False), ref _ic110[19]);
}
return default;
}, 1, "", false));
}
return (true ? V.True : V.False);
return default;
}, 3, "call", false), Fn((V _self111, int _argc112, V page_118, V _a115, V _a116, V _a117, V[] _rest113) => {
MC[] _mc123 = _mc;
IC[] _ic122 = _ic;
V s_119 = default;
V k_120 = default;
V o_121 = default;
s_119 = GetK(S_9, page_118);
if (!(Truthy(s_119))) {
return ((V)("[]"));
}
k_120 = ((V)(JsStrBuf.Begin().S("__").V(page_118).S("Out").End()));
o_121 = GetK(GetC(s_119, "win", ref _ic122[21]), k_120);
if ((!(Truthy(o_121)) || !(Truthy(GetLen(o_121))))) {
return ((V)("[]"));
}
SetK(GetC(s_119, "win", ref _ic122[22]), k_120, Arr());
return InvokeC(GV("JSON", ref _ic122[23]), "stringify", ref _mc123[5], o_121);
return default;
}, 1, "out", false), Fn((V _self124, int _argc125, V page_131, V holds_132, V _a129, V _a130, V[] _rest126) => {
MC[] _mc138 = _mc;
IC[] _ic137 = _ic;
V a_133 = default;
V @out_134 = default;
V now_135 = default;
V s_136 = default;
a_133 = Call(api_10, V.Undef, page_131);
@out_134 = Arr();
if ((!(Truthy(a_133)) || !(Truthy(GetC(a_133, "_C", ref _ic137[24]))))) {
return @out_134;
}
now_135 = InvokeC(GetC(G_8, "performance", ref _ic137[25]), "now", ref _mc138[6]);
s_136 = GetK(S_9, page_131);
SetC(s_136, "turn", ((V)(((double)(ToInt32(ToNum((GetC(s_136, "turn", ref _ic137[26]) is var _t139 && Truthy(_t139) ? _t139 : ((V)(0D))))) ^ ToInt32(1D))))), ref _ic137[27]);
InvokeC(GetC(a_133, "_C", ref _ic137[63]), "forEach", ref _mc138[8], Fn((V _self140, int _argc141, V c_147, V _a144, V _a145, V _a146, V[] _rest142) => {
MC[] _mc173 = _mc;
IC[] _ic159 = _ic;
V st_148 = default;
V m_149 = default;
V I_150 = default;
V ticked_151 = default;
V held_152 = default;
V drawn_153 = default;
V idle_154 = default;
V next_155 = default;
V row_156 = default;
V ss_157 = default;
V sm_158 = default;
if (!(Truthy(GetC(c_147, "el", ref _ic159[28])))) {
return default;
}
st_148 = GetC(GetC(c_147, "el", ref _ic159[29]), "style", ref _ic159[30]);
m_149 = Call(tm_14, V.Undef, GetC(c_147, "el", ref _ic159[31]));
I_150 = GetC(c_147, "I", ref _ic159[32]);
ticked_151 = ((!(Truthy(I_150)) || SEq(GetC(I_150, "sqT", ref _ic159[33]), now_135)) ? V.True : V.False);
held_152 = (!(!(Truthy((I_150 is var _t160 && !Truthy(_t160) ? _t160 : GetC(I_150, "sqHold", ref _ic159[34]))))) ? V.True : V.False);
drawn_153 = ((V)((Truthy((ticked_151 is var _t162 && !Truthy(_t162) ? _t162 : (((!(Truthy(I_150)) || !(Truthy(GetC(I_150, "generic", ref _ic159[35])))) ? V.True : V.False) is var _t161 && Truthy(_t161) ? _t161 : GetC(I_150, "ready", ref _ic159[36])))) ? 1D : 0D)));
idle_154 = (!(!(Truthy((((((((I_150 is var _t163 && !Truthy(_t163) ? _t163 : GetC(c_147, "moves", ref _ic159[37])) is var _t164 && !Truthy(_t164) ? _t164 : (SEqN(GetLen(GetC(c_147, "moves", ref _ic159[38])), 0D) ? V.True : V.False)) is var _t165 && !Truthy(_t165) ? _t165 : GetC(I_150, "cur", ref _ic159[39])) is var _t166 && !Truthy(_t166) ? _t166 : (SEqS(GetC(GetC(I_150, "cur", ref _ic159[40]), "name", ref _ic159[41]), "idle") ? V.True : V.False)) is var _t167 && !Truthy(_t167) ? _t167 : (!(Truthy(GetC(I_150, "prev", ref _ic159[42]))) ? V.True : V.False)) is var _t168 && !Truthy(_t168) ? _t168 : (!(Truthy(GetC(I_150, "press", ref _ic159[43]))) ? V.True : V.False)) is var _t169 && !Truthy(_t169) ? _t169 : (!(Truthy(GetC(I_150, "down", ref _ic159[44]))) ? V.True : V.False))))) ? V.True : V.False);
if (GetC(c_147, "holdTurn", ref _ic159[45]).IsNullish) {
SetC(c_147, "holdTurn", ((V)(((double)(ToInt32(ToNum(SetC(s_136, "turns", Add((GetC(s_136, "turns", ref _ic159[46]) is var _t170 && Truthy(_t170) ? _t170 : ((V)(0D))), ((V)(1D))), ref _ic159[47]))) & ToInt32(1D))))), ref _ic159[48]);
}
next_155 = (((!SEq(holds_132, (false ? V.True : V.False)) ? V.True : V.False) is var _t171 && !Truthy(_t171) ? _t171 : idle_154) is var _t172 && !Truthy(_t172) ? _t172 : ((((double)(ToInt32(ToNum(Add(GetC(s_136, "turn", ref _ic159[49]), GetC(c_147, "holdTurn", ref _ic159[50])))) & ToInt32(1D))) == 1D) ? V.True : V.False));
if (Truthy(I_150)) {
SetC(I_150, "sqHold", next_155, ref _ic159[51]);
}
drawn_153 = ((V)(((double)(ToInt32(ToNum(drawn_153)) | ToInt32(((double)(ToInt32(((double)(ToInt32((Truthy(idle_154) ? 2D : 0D)) | ToInt32((Truthy(held_152) ? 4D : 0D))))) | ToInt32((Truthy(next_155) ? 8D : 0D)))))))));
row_156 = Arr(GetC(c_147, "id", ref _ic159[52]), GetC(c_147, "key", ref _ic159[53]), GetC(c_147, "inner", ref _ic159[54]), GetI(m_149, 0), GetI(m_149, 1), GetI(m_149, 2), GetI(m_149, 3), GetI(m_149, 4), GetI(m_149, 5), Call(num_13, V.Undef, GetC(st_148, "opacity", ref _ic159[55]), ((V)(1D))), Call(num_13, V.Undef, GetC(st_148, "zIndex", ref _ic159[56]), ((V)(0D))), drawn_153);
if (Truthy(GetC(c_147, "sh", ref _ic159[57]))) {
ss_157 = GetC(GetC(c_147, "sh", ref _ic159[58]), "style", ref _ic159[59]);
sm_158 = Call(tm_14, V.Undef, GetC(c_147, "sh", ref _ic159[60]));
Invoke(row_156, "push", GetI(sm_158, 0), GetI(sm_158, 1), GetI(sm_158, 2), GetI(sm_158, 3), GetI(sm_158, 4), GetI(sm_158, 5), Call(num_13, V.Undef, GetC(ss_157, "opacity", ref _ic159[61]), ((V)(1D))), Call(num_13, V.Undef, GetC(ss_157, "zIndex", ref _ic159[62]), ((V)(0D))));
}
PushC(@out_134, ref _mc173[7], row_156);
return default;
}, 1, "", false));
return @out_134;
return default;
}, 2, "read", false), Fn((V _self174, int _argc175, V page_181, V id_182, V _a179, V _a180, V[] _rest176) => {
MC[] _mc187 = _mc;
IC[] _ic185 = _ic;
V a_183 = default;
V c_184 = default;
a_183 = Call(api_10, V.Undef, page_181);
c_184 = ((a_183 is var _t186 && !Truthy(_t186) ? _t186 : GetC(a_183, "_C", ref _ic185[64])) is var _t188 && !Truthy(_t188) ? _t188 : InvokeC(GetC(a_183, "_C", ref _ic185[65]), "get", ref _mc187[9], id_182));
return (Truthy(c_184) ? GetC(c_184, "inner", ref _ic185[66]) : V.Null);
return default;
}, 2, "host", false), FnTup((V _self189, int _argc190, V page_196, V _a193, V _a194, V _a195, V[] _rest191) => {
MC[] _mc206 = _mc;
IC[] _ic205 = _ic;
V s_197 = default;
V cp_198 = default;
V r_199 = default;
V v_200 = default;
V W_201 = default;
V px_202 = default;
V right_203 = default;
V left_204 = default;
s_197 = GetK(S_9, page_196);
if (!(Truthy(s_197))) {
return Tup.Of(V.Null);
}
cp_198 = GetC(GetC(GetC(s_197, "board", ref _ic205[67]), "style", ref _ic205[68]), "clipPath", ref _ic205[69]);
if (!(Truthy(cp_198))) {
return Tup.Of(V.Null);
}
r_199 = InvokeC(NewRegExp(RX1, "inset\\(([^)]*)\\)", ""), "exec", ref _mc206[10], cp_198);
if (!(Truthy(r_199))) {
return Tup.Of(V.Null);
}
v_200 = InvokeC(InvokeC(GetI(r_199, 1), "trim", ref _mc206[11]), "split", ref _mc206[12], NewRegExp(RX2, "\\s+", ""));
W_201 = GetC(GetC(s_197, "win", ref _ic205[70]), "innerWidth", ref _ic205[71]);
px_202 = Fn((V _self207, int _argc208, V x_214, V _a211, V _a212, V _a213, V[] _rest209) => {
MC[] _mc215 = _mc;
return ((V)((Truthy(InvokeC(NewRegExp(RX3, "%$", ""), "test", ref _mc215[13], x_214)) ? ((ParseFloat(x_214) / 100D) * ToNum(W_201)) : ParseFloat(x_214))));
return default;
}, 1, "", false);
right_203 = Call(px_202, V.Undef, (GetI(v_200, 1) is var _t216 && Truthy(_t216) ? _t216 : GetI(v_200, 0)));
left_204 = Call(px_202, V.Undef, ((GetI(v_200, 3) is var _t217 && Truthy(_t217) ? _t217 : GetI(v_200, 1)) is var _t218 && Truthy(_t218) ? _t218 : GetI(v_200, 0)));
return new Tup(left_204, ((V)((ToNum(W_201) - ToNum(right_203)))));
return default;
}, 1, "clip", false)), ref _ic67[72]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
