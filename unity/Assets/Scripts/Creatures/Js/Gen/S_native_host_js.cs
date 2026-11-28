// native-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_native_host_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^hf", "");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("[\\t\\n]", "g");

        static readonly IC[] _ic = new IC[196];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
V ctl_9 = default;
V ext_10 = default;
V walk_11 = default;
V park_12 = default;
V els_13 = default;
V EIO_14 = default;
V mount_15 = default;
V hostEl_16 = default;
V unmount_17 = default;
V I_18 = default;
V HG_19 = default;
V HNEXT_20 = default;
V movesMemo_21 = default;
V movesOf_22 = default;
V mv_23 = default;
V playMove_24 = default;
V loop_25 = default;
V LOOK_26 = default;
V auto_27 = default;
V lookOf_28 = default;
V alive_29 = default;
V R_30 = default;
V rmount_31 = default;
hostEl_16 = Fn((V _self32, int _argc33, V id_39, V _a36, V _a37, V _a38, V[] _rest34) => {
return (GetK(els_13, id_39) is var _t40 && Truthy(_t40) ? _t40 : V.Null);
return default;
}, 1, "hostEl", false);
I_18 = Fn((V _self41, int _argc42, V id_48, V _a45, V _a46, V _a47, V[] _rest43) => {
V c_49 = default;
c_49 = GetK(ctl_9, id_48);
return (c_49 is var _t50 && !Truthy(_t50) ? _t50 : GetC(c_49, "_I", ref _ic[0]));
return default;
}, 1, "I", false);
movesOf_22 = Fn((V _self51, int _argc52, V key_58, V _a55, V _a56, V _a57, V[] _rest53) => {
V RS_59 = default;
V ck_60 = default;
V HS_61 = default;
V DK_62 = default;
V C_63 = default;
V on_64 = default;
V has_65 = default;
V @out_66 = default;
V gi_67 = default;
V j_68 = default;
V g_69 = default;
V it_70 = default;
V x_71 = default;
V h_72 = default;
V hi_73 = default;
V y_74 = default;
V k_75 = default;
V fk_76 = default;
V txt_77 = default;
V clean_78 = default;
if (Truthy(GetK(movesMemo_21, key_58))) {
return GetK(movesMemo_21, key_58);
}
RS_59 = GetC(G_8, "RiveRig", ref _ic[1]);
if (((!(Truthy(RS_59)) || !(Truthy(GetC(RS_59, "GROUPS", ref _ic[2])))) || !(Truthy(GetC(RS_59, "STATES", ref _ic[3]))))) {
return ((V)(""));
}
ck_60 = (GetK((GetC(G_8, "SQ_ALIAS", ref _ic[4]) is var _t79 && Truthy(_t79) ? _t79 : NewObj(0).V), key_58) is var _t80 && Truthy(_t80) ? _t80 : key_58);
HS_61 = (GetC(RS_59, "HS", ref _ic[5]) is var _t81 && Truthy(_t81) ? _t81 : NewObj(0).V);
DK_62 = ((GetC(RS_59, "DESC", ref _ic[6]) is var _t82 && !Truthy(_t82) ? _t82 : GetK(GetC(RS_59, "DESC", ref _ic[7]), ck_60)) is var _t83 && Truthy(_t83) ? _t83 : NewObj(0).V);
C_63 = GetC(G_8, "SquishConfig", ref _ic[8]);
on_64 = Fn((V _self84, int _argc85, V k_91, V _a88, V _a89, V _a90, V[] _rest86) => {
return (((!(Truthy(C_63)) || !(Truthy(GetC(C_63, "allowed", ref _ic[9])))) ? V.True : V.False) is var _t92 && Truthy(_t92) ? _t92 : InvokeC(C_63, "allowed", ref _ic[10], key_58, k_91));
return default;
}, 1, "", false);
has_65 = Fn((V _self93, int _argc94, V k_100, V _a97, V _a98, V _a99, V[] _rest95) => {
return ((!(!(Truthy((GetK(GetC(RS_59, "STATES", ref _ic[11]), ((V)(JsStrBuf.Begin().V(k_100).S("@").V(ck_60).End()))) is var _t102 && Truthy(_t102) ? _t102 : (GetK(GetC(RS_59, "STATES", ref _ic[12]), k_100) is var _t101 && !Truthy(_t101) ? _t101 : (!SEqS(k_100, "idle_quirk") ? V.True : V.False)))))) ? V.True : V.False) is var _t103 && !Truthy(_t103) ? _t103 : Call(on_64, V.Undef, k_100));
return default;
}, 1, "", false);
@out_66 = Arr();
{
gi_67 = ((V)(0D));
while (true) {
if (!(Lt(gi_67, GetC(GetC(RS_59, "GROUPS", ref _ic[13]), "length", ref _ic[14])))) break;
g_69 = GetK(GetC(RS_59, "GROUPS", ref _ic[15]), gi_67);
it_70 = Arr();
if (Truthy((GetC(g_69, "only", ref _ic[16]) is var _t105 && !Truthy(_t105) ? _t105 : (LtN(InvokeC(GetC(g_69, "only", ref _ic[17]), "indexOf", ref _ic[18], ck_60), 0D) ? V.True : V.False)))) {
goto _cont104;
}
{
j_68 = ((V)(0D));
while (true) {
if (!(Lt(j_68, GetC(GetC(g_69, "items", ref _ic[19]), "length", ref _ic[20])))) break;
x_71 = GetK(GetC(g_69, "items", ref _ic[21]), j_68);
if (!(Truthy(Call(has_65, V.Undef, GetIdx(x_71, 0D))))) {
goto _cont106;
}
InvokeC(it_70, "push", ref _ic[22], Arr(GetIdx(x_71, 0D), (Truthy(GetK(DK_62, GetIdx(x_71, 0D))) ? GetIdx(GetK(DK_62, GetIdx(x_71, 0D)), 0D) : GetIdx(x_71, 1D))));
_cont106: ;
PostInc(ref j_68, 1D);
}
}
if (Truthy(GetC(it_70, "length", ref _ic[23]))) {
InvokeC(@out_66, "push", ref _ic[25], Arr(GetC(g_69, "name", ref _ic[24]), it_70));
}
_cont104: ;
PostInc(ref gi_67, 1D);
}
}
{
gi_67 = ((V)(0D));
while (true) {
if (!(Lt(gi_67, GetC(HG_19, "length", ref _ic[26])))) break;
h_72 = GetK(HG_19, gi_67);
hi_73 = Arr();
{
j_68 = ((V)(0D));
while (true) {
if (!(Lt(j_68, GetC(GetIdx(h_72, 1D), "length", ref _ic[27])))) break;
y_74 = GetK(GetIdx(h_72, 1D), j_68);
k_75 = GetIdx(y_74, 0D);
if ((!SEqS(InvokeC(k_75, "charAt", ref _ic[28], ((V)(0D))), "~") && !(Truthy(((GetK(HS_61, ((V)(JsStrBuf.Begin().V(k_75).S("@").V(ck_60).End()))) is var _t109 && Truthy(_t109) ? _t109 : GetK(HS_61, k_75)) is var _t110 && !Truthy(_t110) ? _t110 : Call(on_64, V.Undef, k_75)))))) {
goto _cont108;
}
InvokeC(hi_73, "push", ref _ic[29], Arr(k_75, GetIdx(y_74, 1D)));
_cont108: ;
PostInc(ref j_68, 1D);
}
}
if (Truthy(GetC(hi_73, "length", ref _ic[30]))) {
InvokeC(@out_66, "push", ref _ic[31], Arr(GetIdx(h_72, 0D), hi_73));
}
PostInc(ref gi_67, 1D);
}
}
fk_76 = InvokeC(((GetC(RS_59, "FIDK", ref _ic[33]) is var _t119 && !Truthy(_t119) ? _t119 : GetK(GetC(RS_59, "FIDK", ref _ic[34]), ck_60)) is var _t120 && Truthy(_t120) ? _t120 : Arr()), "filter", ref _ic[35], Fn((V _self111, int _argc112, V n_118, V _a115, V _a116, V _a117, V[] _rest113) => {
return InvokeC(NewRegExp(RX0, "^hf", ""), "test", ref _ic[32], n_118);
return default;
}, 1, "", false));
if (Truthy(GetC(fk_76, "length", ref _ic[36]))) {
InvokeC(@out_66, "push", ref _ic[38], Arr(((V)("House \u00b7 Stand-idle fidgets")), InvokeC(fk_76, "map", ref _ic[37], FnTup((V _self121, int _argc122, V n_128, V i_129, V _a126, V _a127, V[] _rest123) => {
return new Tup(n_128, ((V)(JsStrBuf.Begin().S("Fidget ").V(Add(i_129, ((V)(1D)))).End())));
return default;
}, 2, "", false))));
}
txt_77 = Arr();
clean_78 = Fn((V _self130, int _argc131, V t_137, V _a134, V _a135, V _a136, V[] _rest132) => {
return InvokeC(((V)(ToStrS(t_137))), "replace", ref _ic[39], NewRegExp(RX1, "[\\t\\n]", "g"), ((V)(" ")));
return default;
}, 1, "", false);
{
gi_67 = ((V)(0D));
while (true) {
if (!(Lt(gi_67, GetC(@out_66, "length", ref _ic[40])))) break;
InvokeC(txt_77, "push", ref _ic[41], ((V)(JsStrBuf.Begin().S("G\t").V(Call(clean_78, V.Undef, GetIdx(GetK(@out_66, gi_67), 0D))).End())));
{
j_68 = ((V)(0D));
while (true) {
if (!(Lt(j_68, GetC(GetIdx(GetK(@out_66, gi_67), 1D), "length", ref _ic[42])))) break;
InvokeC(txt_77, "push", ref _ic[43], ((V)(JsStrBuf.Begin().S("M\t").V(GetIdx(GetK(GetIdx(GetK(@out_66, gi_67), 1D), j_68), 0D)).S("\t").V(Call(clean_78, V.Undef, GetIdx(GetK(GetIdx(GetK(@out_66, gi_67), 1D), j_68), 1D))).End())));
PostInc(ref j_68, 1D);
}
}
PostInc(ref gi_67, 1D);
}
}
return SetK(movesMemo_21, key_58, InvokeC(txt_77, "join", ref _ic[44], ((V)("\n"))));
return default;
}, 1, "movesOf", false);
playMove_24 = Fn((V _self140, int _argc141, V id_147, V key_148, V k_149, V _a146, V[] _rest142) => {
V c_150 = default;
V i_151 = default;
V m_152 = default;
V q_153 = default;
c_150 = GetK(ctl_9, id_147);
i_151 = Call(I_18, V.Undef, id_147);
if (((!(Truthy(c_150)) || !(Truthy(i_151))) || !(Truthy(k_149)))) {
return default;
}
m_152 = (GetK(mv_23, id_147) is var _t154 && Truthy(_t154) ? _t154 : SetK(mv_23, id_147, NewObj(6).Put("E", NewObj(0).V).Put("act", ((V)("idle"))).Put("last", V.Null).Put("walk", V.Null).Put("loop", (false ? V.True : V.False)).Put("key", key_148).V));
if (Truthy(GetC(m_152, "walk", ref _ic[45]))) {
{
foreach (V _k155 in ForInKeys(GetC(m_152, "E", ref _ic[46]))) {
q_153 = _k155;
SetK(GetC(m_152, "E", ref _ic[47]), q_153, ((V)(0D)));
}
}
if (SEq(GetC(i_151, "ext", ref _ic[48]), GetC(m_152, "E", ref _ic[49]))) {
Set(i_151, "ext", GetC(m_152, "prev", ref _ic[50]));
}
Set(m_152, "walk", V.Null);
}
if (SEqS(InvokeC(k_149, "charAt", ref _ic[51], ((V)(0D))), "~")) {
InvokeC(c_150, "play", ref _ic[52], ((V)("idle")));
Set(m_152, "prev", GetC(i_151, "ext", ref _ic[53]));
Set(m_152, "E", NewObj(0).V);
Set(i_151, "ext", GetC(m_152, "E", ref _ic[54]));
Set(m_152, "walk", NewObj(5).Put("st", NewObj(0).V).Put("w", ((V)(0D))).Put("run", (SEqS(InvokeC(k_149, "charAt", ref _ic[55], ((V)(1D))), "r") ? V.True : V.False)).Put("spin", ((V)(ToNum(InvokeC(k_149, "slice", ref _ic[56], ((V)(2D))))))).Put("t", InvokeC(GetC(G_8, "performance", ref _ic[57]), "now", ref _ic[58])).V);
Set(m_152, "act", k_149);
Set(m_152, "last", V.Null);
} else {
Set(m_152, "last", k_149);
Set(m_152, "act", k_149);
Set(m_152, "seen", (false ? V.True : V.False));
InvokeC(c_150, "play", ref _ic[59], k_149);
}
Call(loop_25, V.Undef, id_147);
return default;
}, 3, "playMove", false);
loop_25 = Fn((V _self156, int _argc157, V id_163, V _a160, V _a161, V _a162, V[] _rest158) => {
V m_164 = default;
V tick_165 = default;
m_164 = GetK(mv_23, id_163);
if (Truthy(((!(Truthy(m_164)) ? V.True : V.False) is var _t166 && Truthy(_t166) ? _t166 : GetC(m_164, "loop", ref _ic[60])))) {
return default;
}
if ((!(Truthy(GetC(m_164, "walk", ref _ic[61]))) && !(Truthy(GetK(HNEXT_20, GetC(m_164, "last", ref _ic[62])))))) {
return default;
}
Set(m_164, "loop", (true ? V.True : V.False));
tick_165 = Fn((V _self167, int _argc168, V _a170, V _a171, V _a172, V _a173, V[] _rest169) => {
V c_174 = default;
V i_175 = default;
V W_176 = default;
V now_177 = default;
V dt_178 = default;
V E_179 = default;
V q_180 = default;
V nx_181 = default;
c_174 = GetK(ctl_9, id_163);
i_175 = Call(I_18, V.Undef, id_163);
if (!SEq(GetK(mv_23, id_163), m_164)) {
return default;
}
if ((!(Truthy(c_174)) || !(Truthy(i_175)))) {
DeleteK(mv_23, id_163);
return default;
}
W_176 = GetC(m_164, "walk", ref _ic[63]);
if (Truthy(W_176)) {
now_177 = InvokeC(GetC(G_8, "performance", ref _ic[64]), "now", ref _ic[65]);
dt_178 = ((V)(Min(0.05, ((ToNum(now_177) - ToNum(GetC(W_176, "t", ref _ic[66]))) / 1000D))));
Set(W_176, "t", now_177);
E_179 = GetC(m_164, "E", ref _ic[67]);
{
foreach (V _k182 in ForInKeys(E_179)) {
q_180 = _k182;
SetK(E_179, q_180, ((V)(0D)));
}
}
Set(W_176, "w", ((V)(Min(1D, ToNum(Add(GetC(W_176, "w", ref _ic[68]), ((V)((ToNum(dt_178) * 4D)))))))));
Set(GetC(W_176, "st", ref _ic[70]), "run", ((V)((Truthy(GetC(W_176, "run", ref _ic[69])) ? 1D : 0D))));
if (Truthy(GetC(G_8, "HouseWalk", ref _ic[71]))) {
try {
Invoke(GetC(G_8, "HouseWalk", ref _ic[76]), "step", GetC(m_164, "key", ref _ic[72]), GetC(W_176, "st", ref _ic[73]), E_179, GetC(W_176, "w", ref _ic[74]), dt_178, ((V)(1D)), GetC(W_176, "spin", ref _ic[75]));
} catch (System.Exception _ex183) {
V e_184 = default;
e_184 = Caught(_ex183);

}
}
Set(E_179, "spin", GetC(W_176, "spin", ref _ic[77]));
} else {
if (Truthy((GetK(HNEXT_20, GetC(m_164, "last", ref _ic[78])) is var _t185 && !Truthy(_t185) ? _t185 : GetC(i_175, "cur", ref _ic[79])))) {
if (!SEqS(GetC(GetC(i_175, "cur", ref _ic[80]), "name", ref _ic[81]), "idle")) {
Set(m_164, "seen", (true ? V.True : V.False));
} else {
if (Truthy(GetC(m_164, "seen", ref _ic[82]))) {
nx_181 = GetK(HNEXT_20, GetC(m_164, "last", ref _ic[83]));
Set(m_164, "last", nx_181);
Set(m_164, "act", nx_181);
Set(m_164, "seen", (false ? V.True : V.False));
InvokeC(c_174, "play", ref _ic[84], nx_181);
}
}
}
}
if ((!(Truthy(GetC(m_164, "walk", ref _ic[85]))) && !(Truthy(GetK(HNEXT_20, GetC(m_164, "last", ref _ic[86])))))) {
Set(m_164, "loop", (false ? V.True : V.False));
return default;
}
InvokeC(G_8, "requestAnimationFrame", ref _ic[87], tick_165);
return default;
}, 0, "", false);
InvokeC(G_8, "requestAnimationFrame", ref _ic[88], tick_165);
return default;
}, 1, "loop", false);
lookOf_28 = Fn((V _self186, int _argc187, V key_193, V _a190, V _a191, V _a192, V[] _rest188) => {
if (Truthy((GetC(LOOK_26, "keys", ref _ic[89]) is var _t194 && !Truthy(_t194) ? _t194 : (LtN(InvokeC(GetC(LOOK_26, "keys", ref _ic[90]), "indexOf", ref _ic[91], key_193), 0D) ? V.True : V.False)))) {
return ((V)(0D));
}
return (!GetK(GetC(LOOK_26, "over", ref _ic[94]), key_193).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetK(GetC(LOOK_26, "over", ref _ic[92]), key_193))) | ToInt32(0D))))))) : GetC(LOOK_26, "n", ref _ic[93]));
return default;
}, 1, "lookOf", false);
alive_29 = Fn((V _self195, int _argc196, V r_202, V _a199, V _a200, V _a201, V[] _rest197) => {
V s_203 = default;
s_203 = GetC(GetC(r_202, "I", ref _ic[95]), "shadow", ref _ic[96]);
return ((!(Truthy(s_203)) ? V.True : V.False) is var _t204 && Truthy(_t204) ? _t204 : GetC(s_203, "isConnected", ref _ic[97]));
return default;
}, 1, "alive", false);
ctl_9 = NewObj(0).V;
ext_10 = NewObj(0).V;
walk_11 = NewObj(0).V;
park_12 = NewObj(0).V;
els_13 = NewObj(0).V;
EIO_14 = Fn((V _self205, int _argc206, V t_212, V _a209, V _a210, V _a211, V[] _rest207) => {
return ((V)((LtN(t_212, 0.5) ? ((2D * ToNum(t_212)) * ToNum(t_212)) : (1D - (Pow((((-2D) * ToNum(t_212)) + 2D), 2D) / 2D)))));
return default;
}, 1, "", false);
mount_15 = GetC(GetC(G_8, "__live", ref _ic[98]), "mount", ref _ic[99]);
Set(GetC(G_8, "__live", ref _ic[107]), "mount", Fn((V _self213, int _argc214, V key_220, V _a217, V _a218, V _a219, V[] _rest215) => {
V id_221 = default;
V b_222 = default;
id_221 = Call(mount_15, V.Undef, key_220);
b_222 = GetC(GetC(GetC(G_8, "document", ref _ic[100]), "body", ref _ic[101]), "childNodes", ref _ic[102]);
SetK(ctl_9, id_221, (GetC(G_8, "RiveRig", ref _ic[103]) is var _t223 && !Truthy(_t223) ? _t223 : GetC(GetC(G_8, "RiveRig", ref _ic[104]), "_last", ref _ic[105])));
SetK(els_13, id_221, GetIdx(b_222, (ToNum(GetC(b_222, "length", ref _ic[106])) - 1D)));
return id_221;
return default;
}, 1, "", false));
unmount_17 = GetC(GetC(G_8, "__live", ref _ic[108]), "unmount", ref _ic[109]);
Set(GetC(G_8, "__live", ref _ic[110]), "unmount", Fn((V _self224, int _argc225, V id_231, V _a228, V _a229, V _a230, V[] _rest226) => {
DeleteK(ctl_9, id_231);
DeleteK(ext_10, id_231);
DeleteK(walk_11, id_231);
DeleteK(park_12, id_231);
DeleteK(els_13, id_231);
DeleteK(mv_23, id_231);
return Call(unmount_17, V.Undef, id_231);
return default;
}, 1, "", false));
Set(G_8, "__native", NewObj(20).Put("ctl", Fn((V _self232, int _argc233, V id_239, V _a236, V _a237, V _a238, V[] _rest234) => {
return (GetK(ctl_9, id_239) is var _t240 && Truthy(_t240) ? _t240 : V.Null);
return default;
}, 1, "ctl", false)).Put("host", Fn((V _self241, int _argc242, V id_248, V _a245, V _a246, V _a247, V[] _rest243) => {
return (GetK(els_13, id_248) is var _t249 && Truthy(_t249) ? _t249 : V.Null);
return default;
}, 1, "host", false)).Put("ext", Fn((V _self250, int _argc251, V id_257, V o_258, V _a255, V _a256, V[] _rest252) => {
V c_259 = default;
V h_260 = default;
V k_261 = default;
V k2_262 = default;
c_259 = GetK(ctl_9, id_257);
if (!(Truthy(c_259))) {
return default;
}
h_260 = GetK(ext_10, id_257);
if (!(Truthy(h_260))) {
h_260 = SetK(ext_10, id_257, NewObj(0).V);
if (Truthy(GetC(c_259, "ext", ref _ic[111]))) {
InvokeC(c_259, "ext", ref _ic[112], h_260);
}
}
{
foreach (V _k263 in ForInKeys(h_260)) {
k_261 = _k263;
SetK(h_260, k_261, ((V)(0D)));
}
}
{
foreach (V _k264 in ForInKeys(o_258)) {
k2_262 = _k264;
SetK(h_260, k2_262, GetK(o_258, k2_262));
}
}
return default;
}, 2, "ext", false)).Put("events", Fn((V _self265, int _argc266, V id_272, V _a269, V _a270, V _a271, V[] _rest267) => {
return InvokeC(G("JSON"), "parse", ref _ic[115], InvokeC(GetC(G_8, "__live", ref _ic[113]), "events", ref _ic[114], id_272));
return default;
}, 1, "events", false)).Put("walkStep", Fn((V _self273, int _argc274, V id_280, V key_281, V w_282, V dt_283, V[] _rest275) => {
V i_285 = default;
V s_286 = default;
V k_287 = default;
V spin_284 = default;
spin_284 = (_argc274 > 4 ? _rest275[0] : V.Undef);
i_285 = Call(I_18, V.Undef, id_280);
if (!(Truthy(i_285))) {
return default;
}
s_286 = (GetK(walk_11, id_280) is var _t288 && Truthy(_t288) ? _t288 : SetK(walk_11, id_280, NewObj(2).Put("E", NewObj(0).V).Put("ws", NewObj(0).V).V));
if (!SEq(GetC(i_285, "ext", ref _ic[116]), GetC(s_286, "E", ref _ic[117]))) {
Set(i_285, "ext", GetC(s_286, "E", ref _ic[118]));
}
{
foreach (V _k289 in ForInKeys(GetC(s_286, "E", ref _ic[119]))) {
k_287 = _k289;
SetK(GetC(s_286, "E", ref _ic[120]), k_287, ((V)(0D)));
}
}
if (Truthy(((GtN(w_282, 0D) ? V.True : V.False) is var _t290 && !Truthy(_t290) ? _t290 : GetC(G_8, "HouseWalk", ref _ic[121])))) {
try {
Invoke(GetC(G_8, "HouseWalk", ref _ic[124]), "step", key_281, GetC(s_286, "ws", ref _ic[122]), GetC(s_286, "E", ref _ic[123]), w_282, dt_283, ((V)(1D)), spin_284);
} catch (System.Exception _ex291) {
V e_292 = default;
e_292 = Caught(_ex291);

}
}
return default;
}, 5, "walkStep", false)).Put("emit", Fn((V _self293, int _argc294, V id_300, V kind_301, V at_302, V x_303, V[] _rest295) => {
V i_306 = default;
V p_307 = default;
V y_304 = default;
V n_305 = default;
y_304 = (_argc294 > 4 ? _rest295[0] : V.Undef);
n_305 = (_argc294 > 5 ? _rest295[1] : V.Undef);
i_306 = Call(I_18, V.Undef, id_300);
if ((!(Truthy(i_306)) || !(Truthy(GetC(GetC(G_8, "RiveRig", ref _ic[125]), "emit", ref _ic[126]))))) {
return default;
}
p_307 = (Truthy(at_302) ? ((GetC(i_306, "W", ref _ic[127]) is var _t308 && !Truthy(_t308) ? _t308 : GetK(GetC(i_306, "W", ref _ic[128]), at_302)) is var _t309 && Truthy(_t309) ? _t309 : Arr(((V)(50D)), ((V)(50D)))) : Arr(x_303, y_304));
InvokeC(GetC(G_8, "RiveRig", ref _ic[129]), "emit", ref _ic[130], i_306, kind_301, p_307, (GtN(n_305, 0D) ? n_305 : ((V)(0D))));
return default;
}, 6, "emit", false)).Put("parkStart", Fn((V _self310, int _argc311, V id_317, V key_318, V enter_319, V _a316, V[] _rest312) => {
V i_320 = default;
V c_321 = default;
V HW_322 = default;
V E_323 = default;
V ws_324 = default;
V prev_325 = default;
V ph_326 = default;
V turn_327 = default;
V walkMs_328 = default;
V dir_329 = default;
i_320 = Call(I_18, V.Undef, id_317);
c_321 = GetK(ctl_9, id_317);
if (!(Truthy(i_320))) {
return default;
}
HW_322 = GetC(G_8, "HouseWalk", ref _ic[131]);
E_323 = NewObj(0).V;
ws_324 = NewObj(0).V;
prev_325 = GetC(i_320, "ext", ref _ic[132]);
ph_326 = ((V)(0D));
turn_327 = ((V)((Truthy(enter_319) ? 380D : 340D)));
walkMs_328 = ((V)((Truthy(enter_319) ? 2300D : 2100D)));
dir_329 = ((V)((Truthy(enter_319) ? (-90D) : 90D)));
SetK(park_12, id_317, Fn((V _self330, int _argc331, V now_337, V _a334, V _a335, V _a336, V[] _rest332) => {
V tt_338 = default;
V w_339 = default;
V k_340 = default;
V k2_341 = default;
if (SEqN(ph_326, 0D)) {
InvokeC(c_321, "play", ref _ic[133], ((V)("idle")));
ph_326 = ((V)(1D));
}
if (Lt(now_337, turn_327)) {
Set(i_320, "spinOff", ((V)((ToNum(dir_329) * ToNum(Call(EIO_14, V.Undef, ((V)((ToNum(now_337) / ToNum(turn_327))))))))));
return default;
}
if (Lt(now_337, Add(turn_327, walkMs_328))) {
if (!SEq(GetC(i_320, "ext", ref _ic[134]), E_323)) {
Set(i_320, "ext", E_323);
}
tt_338 = ((V)(((ToNum(now_337) - ToNum(turn_327)) / ToNum(walkMs_328))));
w_339 = ((V)(Min(1D, (ToNum(tt_338) / 0.08), ((1D - ToNum(tt_338)) / 0.1))));
{
foreach (V _k342 in ForInKeys(E_323)) {
k_340 = _k342;
SetK(E_323, k_340, ((V)(0D)));
}
}
try {
Invoke(HW_322, "step", key_318, ws_324, E_323, ((V)(Max(0D, ToNum(w_339)))), ((V)(0.016)), ((V)(1D)), dir_329);
} catch (System.Exception _ex343) {
V e_344 = default;
e_344 = Caught(_ex343);

}
Set(i_320, "spinOff", dir_329);
return default;
}
if (SEq(GetC(i_320, "ext", ref _ic[135]), E_323)) {
{
foreach (V _k345 in ForInKeys(E_323)) {
k2_341 = _k345;
SetK(E_323, k2_341, ((V)(0D)));
}
}
Set(i_320, "ext", prev_325);
}
if (Lt(now_337, Add(((V)((2D * ToNum(turn_327)))), walkMs_328))) {
Set(i_320, "spinOff", ((V)((ToNum(dir_329) * (1D - ToNum(Call(EIO_14, V.Undef, ((V)((((ToNum(now_337) - ToNum(turn_327)) - ToNum(walkMs_328)) / ToNum(turn_327)))))))))));
return default;
}
if (SEqN(ph_326, 1D)) {
Set(i_320, "spinOff", ((V)(0D)));
InvokeC(c_321, "play", ref _ic[136], ((V)("happy")));
ph_326 = ((V)(2D));
DeleteK(park_12, id_317);
}
return default;
}, 1, "", false));
return default;
}, 3, "parkStart", false)).Put("parkStep", Fn((V _self346, int _argc347, V id_353, V ms_354, V _a351, V _a352, V[] _rest348) => {
if (Truthy(GetK(park_12, id_353))) {
InvokeK(park_12, id_353, ms_354);
}
return default;
}, 2, "parkStep", false)).Put("pointer", Fn((V _self355, int _argc356, V id_362, V type_363, V x_364, V y_365, V[] _rest357) => {
V el_366 = default;
V w_367 = default;
el_366 = Call(hostEl_16, V.Undef, id_362);
if (!(Truthy(el_366))) {
return default;
}
Set(el_366, "__rect", NewObj(4).Put("left", ((V)(0D))).Put("top", ((V)(0D))).Put("width", ((V)(100D))).Put("height", ((V)(100D))).V);
w_367 = GetC(el_366, "firstChild", ref _ic[137]);
if (!(Truthy(w_367))) {
return default;
}
InvokeC(w_367, "dispatchEvent", ref _ic[138], NewObj(6).Put("type", type_363).Put("clientX", x_364).Put("clientY", y_365).Put("pointerId", ((V)(1D))).Put("preventDefault", Fn((V _self368, int _argc369, V _a371, V _a372, V _a373, V _a374, V[] _rest370) => {

return default;
}, 0, "preventDefault", false)).Put("stopPropagation", Fn((V _self375, int _argc376, V _a378, V _a379, V _a380, V _a381, V[] _rest377) => {

return default;
}, 0, "stopPropagation", false)).V);
return default;
}, 4, "pointer", false)).Put("press", Fn((V _self382, int _argc383, V id_389, V _a386, V _a387, V _a388, V[] _rest384) => {
V i_390 = default;
i_390 = Call(I_18, V.Undef, id_389);
if (Truthy(i_390)) {
Set(i_390, "press", (true ? V.True : V.False));
Set(i_390, "pressT", InvokeC(GetC(G_8, "performance", ref _ic[139]), "now", ref _ic[140]));
}
return default;
}, 1, "press", false)).Put("light", Fn((V _self391, int _argc392, V id_398, V json_399, V _a396, V _a397, V[] _rest393) => {
V c_400 = default;
c_400 = GetK(ctl_9, id_398);
if (Truthy((c_400 is var _t401 && !Truthy(_t401) ? _t401 : GetC(c_400, "light", ref _ic[141])))) {
InvokeC(c_400, "light", ref _ic[143], (Truthy(json_399) ? InvokeC(G("JSON"), "parse", ref _ic[142], json_399) : V.Null));
}
return default;
}, 2, "light", false)).Put("restBox", Fn((V _self402, int _argc403, V id_409, V _a406, V _a407, V _a408, V[] _rest404) => {
V c_410 = default;
V i_411 = default;
V el_412 = default;
V svg_413 = default;
V b_414 = default;
c_410 = GetK(ctl_9, id_409);
i_411 = Call(I_18, V.Undef, id_409);
el_412 = GetK(els_13, id_409);
if ((!(Truthy(c_410)) || !(Truthy(el_412)))) {
return V.Null;
}
if (Truthy((GetC(i_411, "generic", ref _ic[144]) is var _t415 && !Truthy(_t415) ? _t415 : (!(Truthy(GetC(i_411, "ready", ref _ic[145]))) ? V.True : V.False)))) {
return V.Null;
}
if (!(Truthy(GetC(G_8, "__heroPre", ref _ic[146])))) {
Set(G_8, "__heroPre", ((V)(1D)));
Object_assign(GetC(GetC(G_8, "RiveRig", ref _ic[147]), "PRE", ref _ic[148]), NewObj(2).Put("unDust", NewObj(8).Put("n", ((V)(8D))).Put("sp", ((V)(26D))).Put("vy", ((V)((-5D)))).Put("g", ((V)(10D))).Put("life", ((V)(650D))).Put("r", Arr(((V)(1.4)), ((V)(2.6)))).Put("col", Arr(((V)("#ffffff")), ((V)("#fff6e6")), ((V)("#f6e2c4")))).Put("kind", ((V)("dot"))).V).Put("unSpark", NewObj(8).Put("n", ((V)(8D))).Put("sp", ((V)(34D))).Put("vy", ((V)((-14D)))).Put("g", ((V)(0D))).Put("life", ((V)(800D))).Put("r", Arr(((V)(2.2)), ((V)(3.8)))).Put("col", Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5")))).Put("kind", ((V)("star"))).V).V);
}
InvokeC(c_410, "_pose", ref _ic[149], ((V)("idle")), ((V)(0D)));
svg_413 = InvokeC(el_412, "querySelector", ref _ic[150], ((V)("svg")));
b_414 = V.Null;
try {
b_414 = (svg_413 is var _t416 && !Truthy(_t416) ? _t416 : InvokeC(svg_413, "getBBox", ref _ic[151]));
} catch (System.Exception _ex417) {
V e_418 = default;
e_418 = Caught(_ex417);

}
if ((!(Truthy(b_414)) || !(GtN(GetC(b_414, "width", ref _ic[152]), 1D)))) {
return V.Null;
}
return Arr(GetC(b_414, "x", ref _ic[153]), GetC(b_414, "y", ref _ic[154]), GetC(b_414, "width", ref _ic[155]), GetC(b_414, "height", ref _ic[156]));
return default;
}, 1, "restBox", false)).Put("state", Fn((V _self419, int _argc420, V id_426, V _a423, V _a424, V _a425, V[] _rest421) => {
V i_427 = default;
i_427 = Call(I_18, V.Undef, id_426);
return (Truthy((i_427 is var _t428 && !Truthy(_t428) ? _t428 : GetC(i_427, "cur", ref _ic[159]))) ? GetC(GetC(i_427, "cur", ref _ic[157]), "name", ref _ic[158]) : V.Null);
return default;
}, 1, "state", false)).Put("spinOff", Fn((V _self429, int _argc430, V id_436, V deg_437, V _a434, V _a435, V[] _rest431) => {
V i_438 = default;
i_438 = Call(I_18, V.Undef, id_436);
if (Truthy(i_438)) {
Set(i_438, "spinOff", deg_437);
}
return default;
}, 2, "spinOff", false)).Put("looks", Fn((V _self439, int _argc440, V n_446, V over_447, V keys_448, V _a445, V[] _rest441) => {
Set(LOOK_26, "n", ((V)((n_446.IsNullish ? 4D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(n_446)) | ToInt32(0D)))))))));
Set(LOOK_26, "over", (Truthy(over_447) ? (InvokeC(G("JSON"), "parse", ref _ic[160], over_447) is var _t449 && Truthy(_t449) ? _t449 : NewObj(0).V) : NewObj(0).V));
Set(LOOK_26, "keys", (Truthy(keys_448) ? InvokeC(G("JSON"), "parse", ref _ic[161], keys_448) : V.Null));
auto_27 = InvokeC(auto_27, "filter", ref _ic[162], alive_29);
InvokeC(auto_27, "forEach", ref _ic[165], Fn((V _self450, int _argc451, V r_457, V _a454, V _a455, V _a456, V[] _rest452) => {
Set(GetC(r_457, "I", ref _ic[164]), "lookM", Call(lookOf_28, V.Undef, GetC(r_457, "key", ref _ic[163])));
return default;
}, 1, "", false));
if (Truthy((GetC(G_8, "RiveRig", ref _ic[166]) is var _t458 && !Truthy(_t458) ? _t458 : GetC(GetC(G_8, "RiveRig", ref _ic[167]), "setLook", ref _ic[168])))) {
InvokeC(GetC(G_8, "RiveRig", ref _ic[170]), "setLook", ref _ic[171], GetC(LOOK_26, "n", ref _ic[169]));
}
return default;
}, 3, "looks", false)).Put("lookOf", Fn((V _self459, int _argc460, V key_466, V _a463, V _a464, V _a465, V[] _rest461) => {
return Call(lookOf_28, V.Undef, key_466);
return default;
}, 1, "lookOf", false)).Put("look", Fn((V _self467, int _argc468, V id_474, V n_475, V _a472, V _a473, V[] _rest469) => {
V c_476 = default;
V i_477 = default;
c_476 = GetK(ctl_9, id_474);
i_477 = (c_476 is var _t478 && !Truthy(_t478) ? _t478 : GetC(c_476, "_I", ref _ic[172]));
if (!(Truthy(i_477))) {
return default;
}
auto_27 = InvokeC(auto_27, "filter", ref _ic[174], Fn((V _self479, int _argc480, V r_486, V _a483, V _a484, V _a485, V[] _rest481) => {
return (!SEq(GetC(r_486, "I", ref _ic[173]), i_477) ? V.True : V.False);
return default;
}, 1, "", false));
Set(i_477, "lookM", ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(n_475)) | ToInt32(0D))))))));
if (Truthy(GetC(c_476, "light", ref _ic[175]))) {
InvokeC(c_476, "light", ref _ic[177], (GetC(i_477, "sceneL", ref _ic[176]) is var _t487 && Truthy(_t487) ? _t487 : V.Null));
}
return default;
}, 2, "look", false)).Put("moves", Fn((V _self488, int _argc489, V key_495, V _a492, V _a493, V _a494, V[] _rest490) => {
return Call(movesOf_22, V.Undef, key_495);
return default;
}, 1, "moves", false)).Put("playMove", Fn((V _self496, int _argc497, V id_503, V key_504, V k_505, V _a502, V[] _rest498) => {
Call(playMove_24, V.Undef, id_503, key_504, k_505);
return default;
}, 3, "playMove", false)).Put("moveNow", Fn((V _self506, int _argc507, V id_513, V _a510, V _a511, V _a512, V[] _rest508) => {
V m_514 = default;
V i_515 = default;
m_514 = GetK(mv_23, id_513);
i_515 = Call(I_18, V.Undef, id_513);
if ((!(Truthy(m_514)) || !(Truthy(i_515)))) {
return ((V)("idle"));
}
return (Truthy(GetC(m_514, "walk", ref _ic[182])) ? GetC(m_514, "act", ref _ic[178]) : ((GetC(i_515, "cur", ref _ic[179]) is var _t516 && !Truthy(_t516) ? _t516 : GetC(GetC(i_515, "cur", ref _ic[180]), "name", ref _ic[181])) is var _t517 && Truthy(_t517) ? _t517 : ((V)("idle"))));
return default;
}, 1, "moveNow", false)).V);
HG_19 = Arr(Arr(((V)("House \u00b7 Sitting")), Arr(Arr(((V)("sitdown")), ((V)("Sit down"))), Arr(((V)("sit")), ((V)("Sit"))), Arr(((V)("standup")), ((V)("Stand up"))), Arr(((V)("sitdown_lounge")), ((V)("Sit down to lounge"))), Arr(((V)("lounge")), ((V)("Lounge"))), Arr(((V)("sitdown_watch")), ((V)("Sit down for TV"))), Arr(((V)("watch")), ((V)("Watch TV"))), Arr(((V)("snuggleL")), ((V)("Snuggle (left seat)"))), Arr(((V)("snuggleR")), ((V)("Snuggle (right seat)"))), Arr(((V)("poufin")), ((V)("Pouf: hop on"))), Arr(((V)("pouf")), ((V)("Pouf: bounce"))), Arr(((V)("poufout")), ((V)("Pouf: hop off"))))), Arr(((V)("House \u00b7 Bedtime")), Arr(Arr(((V)("bedin")), ((V)("Bed: climb in"))), Arr(((V)("bed")), ((V)("Bed: sleep"))), Arr(((V)("bedwake")), ((V)("Bed: wake up"))), Arr(((V)("bedout")), ((V)("Bed: climb out"))), Arr(((V)("liein")), ((V)("Lie down"))), Arr(((V)("lie")), ((V)("Lie and sleep"))), Arr(((V)("liewake")), ((V)("Lie: wake up"))), Arr(((V)("lieout")), ((V)("Lie: get up"))), Arr(((V)("beanin")), ((V)("Beanbag: sink in"))), Arr(((V)("bean")), ((V)("Beanbag nap"))), Arr(((V)("beanwake")), ((V)("Beanbag: wake up"))), Arr(((V)("beanout")), ((V)("Beanbag: get out"))))), Arr(((V)("House \u00b7 Bathroom & water")), Arr(Arr(((V)("tubin")), ((V)("Tub: climb in"))), Arr(((V)("tub")), ((V)("Bathe"))), Arr(((V)("tubout")), ((V)("Tub: climb out"))), Arr(((V)("showerin")), ((V)("Shower: step in"))), Arr(((V)("shower")), ((V)("Shower"))), Arr(((V)("showerout")), ((V)("Shower: step out"))), Arr(((V)("shake")), ((V)("Shake dry"))), Arr(((V)("sinkwash")), ((V)("Wash at sink"))), Arr(((V)("brush")), ((V)("Brush teeth"))), Arr(((V)("swimin")), ((V)("Swim: wade in"))), Arr(((V)("swim")), ((V)("Swim"))), Arr(((V)("swimout")), ((V)("Swim: climb out"))), Arr(((V)("splashin")), ((V)("Kiddie pool: in"))), Arr(((V)("splash")), ((V)("Pool splash"))), Arr(((V)("splashout")), ((V)("Kiddie pool: out"))), Arr(((V)("surf")), ((V)("Surf"))), Arr(((V)("fishing")), ((V)("Fish"))), Arr(((V)("sunin")), ((V)("Sunbathe: lie down"))), Arr(((V)("sun")), ((V)("Sunbathe"))), Arr(((V)("sunout")), ((V)("Sunbathe: get up"))), Arr(((V)("shellpick")), ((V)("Pick up shell"))))), Arr(((V)("House \u00b7 Kitchen")), Arr(Arr(((V)("fridge")), ((V)("Fridge rummage"))), Arr(((V)("cookin")), ((V)("Cook: step up"))), Arr(((V)("cook")), ((V)("Cook"))), Arr(((V)("bowl")), ((V)("Eat from bowl"))), Arr(((V)("dinein")), ((V)("Table: sit down"))), Arr(((V)("dine")), ((V)("Eat at table"))), Arr(((V)("dineout")), ((V)("Table: get up"))), Arr(((V)("dishes")), ((V)("Wash dishes"))), Arr(((V)("toastwait")), ((V)("Toaster: wait"))), Arr(((V)("toast")), ((V)("Toaster: catch toast"))), Arr(((V)("grill")), ((V)("Grill"))), Arr(((V)("roastin")), ((V)("Bonfire: sit down"))), Arr(((V)("roast")), ((V)("Roast marshmallow"))), Arr(((V)("roastout")), ((V)("Bonfire: get up"))))), Arr(((V)("House \u00b7 Play")), Arr(Arr(((V)("swingin")), ((V)("Swing: get on"))), Arr(((V)("swing")), ((V)("Swing"))), Arr(((V)("swingout")), ((V)("Swing: hop off"))), Arr(((V)("ridein")), ((V)("Rocking horse: get on"))), Arr(((V)("ride")), ((V)("Rocking horse"))), Arr(((V)("rideout")), ((V)("Rocking horse: get off"))), Arr(((V)("slide")), ((V)("Slide"))), Arr(((V)("bouncein")), ((V)("Trampoline: climb on"))), Arr(((V)("bounce")), ((V)("Trampoline"))), Arr(((V)("bounceout")), ((V)("Trampoline: get off"))), Arr(((V)("digin")), ((V)("Sand: sit down"))), Arr(((V)("dig")), ((V)("Dig / build sand"))), Arr(((V)("digout")), ((V)("Sand: get up"))), Arr(((V)("blocksin")), ((V)("Blocks: sit down"))), Arr(((V)("blocks")), ((V)("Stack blocks"))), Arr(((V)("blocksout")), ((V)("Blocks: get up"))), Arr(((V)("water")), ((V)("Water plants"))), Arr(((V)("kick")), ((V)("Kick ball"))))), Arr(((V)("House \u00b7 Games")), Arr(Arr(((V)("g_goal")), ((V)("Soccer goal"))), Arr(((V)("g_keep")), ((V)("Goalkeeper"))), Arr(((V)("g_hoop")), ((V)("Basketball hoop"))), Arr(((V)("g_golf")), ((V)("Putting green"))), Arr(((V)("g_dome")), ((V)("Climbing dome"))), Arr(((V)("g_agility")), ((V)("Agility course"))), Arr(((V)("g_bocce")), ((V)("Bocce / ping-pong"))), Arr(((V)("g_pong")), ((V)("Pong"))), Arr(((V)("g_tether")), ((V)("Tetherball"))), Arr(((V)("g_villa")), ((V)("Pet villa"))), Arr(((V)("g_cornhole")), ((V)("Cornhole"))), Arr(((V)("g_hop")), ((V)("Hopscotch"))), Arr(((V)("g_shoe")), ((V)("Horseshoes"))), Arr(((V)("g_tunnel")), ((V)("Tunnel"))), Arr(((V)("g_frisbee")), ((V)("Frisbee"))), Arr(((V)("g_cheer")), ((V)("Cheering spectator"))), Arr(((V)("pinball")), ((V)("Pinball"))), Arr(((V)("dancecab")), ((V)("Dance cabinet"))), Arr(((V)("hockey")), ((V)("Air hockey"))), Arr(((V)("billiards")), ((V)("Billiards"))))), Arr(((V)("House \u00b7 Stage & club")), Arr(Arr(((V)("perform")), ((V)("Stage: sing"))), Arr(((V)("dj")), ((V)("DJ booth"))))), Arr(((V)("House \u00b7 Walk & run")), Arr(Arr(((V)("~w90")), ((V)("Walk (side)"))), Arr(((V)("~w0")), ((V)("Walk (toward you)"))), Arr(((V)("~w180")), ((V)("Walk (away)"))), Arr(((V)("~w45")), ((V)("Walk (three-quarter)"))), Arr(((V)("~r90")), ((V)("Run (side)"))), Arr(((V)("~r0")), ((V)("Run (toward you)"))))));
HNEXT_20 = NewObj(24).Put("sitdown", ((V)("sit"))).Put("sitdown_lounge", ((V)("lounge"))).Put("sitdown_watch", ((V)("watch"))).Put("poufin", ((V)("pouf"))).Put("bedin", ((V)("bed"))).Put("bedwake", ((V)("bedout"))).Put("liein", ((V)("lie"))).Put("liewake", ((V)("lieout"))).Put("beanin", ((V)("bean"))).Put("beanwake", ((V)("beanout"))).Put("tubin", ((V)("tub"))).Put("showerin", ((V)("shower"))).Put("swimin", ((V)("swim"))).Put("splashin", ((V)("splash"))).Put("sunin", ((V)("sun"))).Put("cookin", ((V)("cook"))).Put("dinein", ((V)("dine"))).Put("toastwait", ((V)("toast"))).Put("roastin", ((V)("roast"))).Put("swingin", ((V)("swing"))).Put("ridein", ((V)("ride"))).Put("bouncein", ((V)("bounce"))).Put("digin", ((V)("dig"))).Put("blocksin", ((V)("blocks"))).V;
movesMemo_21 = NewObj(0).V;
mv_23 = NewObj(0).V;
LOOK_26 = NewObj(3).Put("n", ((V)(4D))).Put("over", NewObj(0).V).Put("keys", V.Null).V;
auto_27 = Arr();
R_30 = GetC(G_8, "RiveRig", ref _ic[183]);
if (Truthy(((R_30 is var _t518 && !Truthy(_t518) ? _t518 : (string.Equals(Typeof(GetC(R_30, "mount", ref _ic[184])), "function") ? V.True : V.False)) is var _t519 && !Truthy(_t519) ? _t519 : (!(Truthy(GetC(R_30, "__unityLook", ref _ic[185]))) ? V.True : V.False)))) {
rmount_31 = GetC(R_30, "mount", ref _ic[186]);
Set(R_30, "mount", Fn((V _self520, int _argc521, V host_527, V key_528, V o_529, V _a526, V[] _rest522) => {
V own_530 = default;
V oo_531 = default;
V k_532 = default;
V c_533 = default;
own_530 = (!(!(Truthy((o_529 is var _t534 && !Truthy(_t534) ? _t534 : (!GetC(o_529, "look", ref _ic[187]).IsNullish ? V.True : V.False))))) ? V.True : V.False);
oo_531 = o_529;
if (!(Truthy(own_530))) {
oo_531 = NewObj(0).V;
if (Truthy(o_529)) {
{
foreach (V _k535 in ForInKeys(o_529)) {
k_532 = _k535;
SetK(oo_531, k_532, GetK(o_529, k_532));
}
}
}
Set(oo_531, "look", Call(lookOf_28, V.Undef, key_528));
}
c_533 = InvokeC(rmount_31, "call", ref _ic[188], _self520, host_527, key_528, oo_531);
if (Truthy((((!(Truthy(own_530)) ? V.True : V.False) is var _t536 && !Truthy(_t536) ? _t536 : c_533) is var _t537 && !Truthy(_t537) ? _t537 : GetC(c_533, "_I", ref _ic[189])))) {
auto_27 = InvokeC(auto_27, "filter", ref _ic[190], alive_29);
InvokeC(auto_27, "push", ref _ic[192], NewObj(2).Put("I", GetC(c_533, "_I", ref _ic[191])).Put("key", key_528).V);
}
return c_533;
return default;
}, 3, "", false));
Set(R_30, "__unityLook", (true ? V.True : V.False));
if (Truthy(GetC(R_30, "setLook", ref _ic[193]))) {
InvokeC(R_30, "setLook", ref _ic[195], GetC(LOOK_26, "n", ref _ic[194]));
}
}
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
