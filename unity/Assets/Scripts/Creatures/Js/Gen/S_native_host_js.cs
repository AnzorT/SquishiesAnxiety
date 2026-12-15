// native-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_native_host_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^hf", "");
RX1 = JsRegExp.Compile("[\\t\\n]", "g");
_ic = NewIC(186);
_mc = NewMC(52);
_sh = new Shape[12];
_ln = new string[][] {
new string[] { "E", "act", "last", "walk", "loop", "key" },
new string[] { "st", "w", "run", "spin", "t" },
new string[] { "E", "ws" },
new string[] { "left", "top", "width", "height" },
new string[] { "type", "clientX", "clientY", "pointerId", "preventDefault", "stopPropagation" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "unDust", "unSpark" },
new string[] { "ctl", "host", "ext", "events", "follow", "walkStep", "emit", "parkStart", "parkStep", "pointer", "press", "light", "restBox", "state", "spinOff", "looks", "lookOf", "look", "moves", "playMove", "moveNow" },
new string[] { "sitdown", "sitdown_lounge", "sitdown_watch", "poufin", "bedin", "bedwake", "liein", "liewake", "beanin", "beanwake", "tubin", "showerin", "swimin", "splashin", "sunin", "cookin", "dinein", "toastwait", "roastin", "swingin", "ridein", "bouncein", "digin", "blocksin" },
new string[] { "n", "over", "keys" },
new string[] { "I", "key" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc600 = _mc;
IC[] _ic233 = _ic;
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
IC[] _ic50 = _ic;
V c_49 = default;
c_49 = GetK(ctl_9, id_48);
return (c_49 is var _t51 && !Truthy(_t51) ? _t51 : GetC(c_49, "_I", ref _ic50[0]));
return default;
}, 1, "I", false);
movesOf_22 = Fn((V _self52, int _argc53, V key_59, V _a56, V _a57, V _a58, V[] _rest54) => {
MC[] _mc112 = _mc;
IC[] _ic82 = _ic;
V RS_60 = default;
V ck_61 = default;
V HS_62 = default;
V DK_63 = default;
V C_64 = default;
V on_65 = default;
V has_66 = default;
V @out_67 = default;
V gi_68 = default;
V j_69 = default;
V g_70 = default;
V it_71 = default;
V x_72 = default;
V h_73 = default;
V hi_74 = default;
V y_75 = default;
V k_76 = default;
V hbI_77 = default;
V baI_78 = default;
V fk_79 = default;
V txt_80 = default;
V clean_81 = default;
if (Truthy(GetK(movesMemo_21, key_59))) {
return GetK(movesMemo_21, key_59);
}
RS_60 = GetC(G_8, "RiveRig", ref _ic82[1]);
if (((!(Truthy(RS_60)) || !(Truthy(GetC(RS_60, "GROUPS", ref _ic82[2])))) || !(Truthy(GetC(RS_60, "STATES", ref _ic82[3]))))) {
return ((V)(""));
}
ck_61 = (GetK((GetC(G_8, "SQ_ALIAS", ref _ic82[4]) is var _t83 && Truthy(_t83) ? _t83 : NewObj(0).V), key_59) is var _t84 && Truthy(_t84) ? _t84 : key_59);
HS_62 = (GetC(RS_60, "HS", ref _ic82[5]) is var _t85 && Truthy(_t85) ? _t85 : NewObj(0).V);
DK_63 = ((GetC(RS_60, "DESC", ref _ic82[6]) is var _t86 && !Truthy(_t86) ? _t86 : GetK(GetC(RS_60, "DESC", ref _ic82[7]), ck_61)) is var _t87 && Truthy(_t87) ? _t87 : NewObj(0).V);
C_64 = GetC(G_8, "SquishConfig", ref _ic82[8]);
on_65 = Fn((V _self88, int _argc89, V k_95, V _a92, V _a93, V _a94, V[] _rest90) => {
MC[] _mc97 = _mc;
IC[] _ic96 = _ic;
return (((!(Truthy(C_64)) || !(Truthy(GetC(C_64, "allowed", ref _ic96[9])))) ? V.True : V.False) is var _t98 && Truthy(_t98) ? _t98 : InvokeC(C_64, "allowed", ref _mc97[0], key_59, k_95));
return default;
}, 1, "", false);
has_66 = Fn((V _self99, int _argc100, V k_106, V _a103, V _a104, V _a105, V[] _rest101) => {
IC[] _ic107 = _ic;
return ((!(!(Truthy((GetK(GetC(RS_60, "STATES", ref _ic107[10]), ((V)(JsStrBuf.Begin().V(k_106).S("@").V(ck_61).End()))) is var _t109 && Truthy(_t109) ? _t109 : (GetK(GetC(RS_60, "STATES", ref _ic107[11]), k_106) is var _t108 && !Truthy(_t108) ? _t108 : (!SEqS(k_106, "idle_quirk") ? V.True : V.False)))))) ? V.True : V.False) is var _t110 && !Truthy(_t110) ? _t110 : Call(on_65, V.Undef, k_106));
return default;
}, 1, "", false);
@out_67 = Arr();
{
gi_68 = ((V)(0D));
while (true) {
if (!(Lt(gi_68, GetLen(GetC(RS_60, "GROUPS", ref _ic82[12]))))) break;
g_70 = GetK(GetC(RS_60, "GROUPS", ref _ic82[13]), gi_68);
it_71 = Arr();
if (Truthy((GetC(g_70, "only", ref _ic82[14]) is var _t113 && !Truthy(_t113) ? _t113 : (LtN(InvokeC(GetC(g_70, "only", ref _ic82[15]), "indexOf", ref _mc112[1], ck_61), 0D) ? V.True : V.False)))) {
goto _cont111;
}
{
j_69 = ((V)(0D));
while (true) {
if (!(Lt(j_69, GetLen(GetC(g_70, "items", ref _ic82[16]))))) break;
x_72 = GetK(GetC(g_70, "items", ref _ic82[17]), j_69);
if (!(Truthy(Call(has_66, V.Undef, GetI(x_72, 0))))) {
goto _cont114;
}
PushC(it_71, ref _mc112[2], Arr(GetI(x_72, 0), (Truthy(GetK(DK_63, GetI(x_72, 0))) ? GetI(GetK(DK_63, GetI(x_72, 0)), 0) : GetI(x_72, 1))));
_cont114: ;
PostInc(ref j_69, 1D);
}
}
if (Truthy(GetLen(it_71))) {
PushC(@out_67, ref _mc112[3], Arr(GetC(g_70, "name", ref _ic82[18]), it_71));
}
_cont111: ;
PostInc(ref gi_68, 1D);
}
}
{
gi_68 = ((V)(0D));
while (true) {
if (!(Lt(gi_68, GetLen(HG_19)))) break;
h_73 = GetK(HG_19, gi_68);
hi_74 = Arr();
{
j_69 = ((V)(0D));
while (true) {
if (!(Lt(j_69, GetLen(GetI(h_73, 1))))) break;
y_75 = GetK(GetI(h_73, 1), j_69);
k_76 = GetI(y_75, 0);
if ((!SEqS(InvokeC(k_76, "charAt", ref _mc112[4], ((V)(0D))), "~") && !(Truthy(((GetK(HS_62, ((V)(JsStrBuf.Begin().V(k_76).S("@").V(ck_61).End()))) is var _t117 && Truthy(_t117) ? _t117 : GetK(HS_62, k_76)) is var _t118 && !Truthy(_t118) ? _t118 : Call(on_65, V.Undef, k_76)))))) {
goto _cont116;
}
PushC(hi_74, ref _mc112[5], Arr(k_76, GetI(y_75, 1)));
_cont116: ;
PostInc(ref j_69, 1D);
}
}
if (Truthy(GetLen(hi_74))) {
PushC(@out_67, ref _mc112[6], Arr(GetI(h_73, 0), hi_74));
}
PostInc(ref gi_68, 1D);
}
}
hbI_77 = ((V)((-1D)));
baI_78 = ((V)((-1D)));
{
gi_68 = ((V)(0D));
while (true) {
if (!(Lt(gi_68, GetLen(@out_67)))) break;
if (SEqS(GetI(GetK(@out_67, gi_68), 0), "House \u00b7 Bathroom")) {
hbI_77 = gi_68;
}
if (SEqS(GetI(GetK(@out_67, gi_68), 0), "Bathing")) {
baI_78 = gi_68;
}
PostInc(ref gi_68, 1D);
}
}
if (GeN(hbI_77, 0D)) {
if (GeN(baI_78, 0D)) {
SetIdx(GetK(@out_67, baI_78), 1D, InvokeC(GetI(GetK(@out_67, baI_78), 1), "concat", ref _mc112[7], GetI(GetK(@out_67, hbI_77), 1)));
InvokeC(@out_67, "splice", ref _mc112[8], hbI_77, ((V)(1D)));
} else {
SetIdx(GetK(@out_67, hbI_77), 0D, ((V)("Bathing")));
}
}
fk_79 = InvokeC(((GetC(RS_60, "FIDK", ref _ic82[19]) is var _t129 && !Truthy(_t129) ? _t129 : GetK(GetC(RS_60, "FIDK", ref _ic82[20]), ck_61)) is var _t130 && Truthy(_t130) ? _t130 : Arr()), "filter", ref _mc112[10], Fn((V _self120, int _argc121, V n_127, V _a124, V _a125, V _a126, V[] _rest122) => {
MC[] _mc128 = _mc;
return InvokeC(NewRegExp(RX0, "^hf", ""), "test", ref _mc128[9], n_127);
return default;
}, 1, "", false));
if (Truthy(GetLen(fk_79))) {
PushC(@out_67, ref _mc112[12], Arr(((V)("House \u00b7 Stand-idle fidgets")), InvokeC(fk_79, "map", ref _mc112[11], FnTup((V _self131, int _argc132, V n_138, V i_139, V _a136, V _a137, V[] _rest133) => {
return new Tup(n_138, ((V)(JsStrBuf.Begin().S("Fidget ").V(Add(i_139, ((V)(1D)))).End())));
return default;
}, 2, "", false))));
}
txt_80 = Arr();
clean_81 = Fn((V _self140, int _argc141, V t_147, V _a144, V _a145, V _a146, V[] _rest142) => {
MC[] _mc148 = _mc;
return InvokeC(((V)(ToStrS(t_147))), "replace", ref _mc148[13], NewRegExp(RX1, "[\\t\\n]", "g"), ((V)(" ")));
return default;
}, 1, "", false);
{
gi_68 = ((V)(0D));
while (true) {
if (!(Lt(gi_68, GetLen(@out_67)))) break;
PushC(txt_80, ref _mc112[14], ((V)(JsStrBuf.Begin().S("G\t").V(Call(clean_81, V.Undef, GetI(GetK(@out_67, gi_68), 0))).End())));
{
j_69 = ((V)(0D));
while (true) {
if (!(Lt(j_69, GetLen(GetI(GetK(@out_67, gi_68), 1))))) break;
PushC(txt_80, ref _mc112[15], ((V)(JsStrBuf.Begin().S("M\t").V(GetI(GetK(GetI(GetK(@out_67, gi_68), 1), j_69), 0)).S("\t").V(Call(clean_81, V.Undef, GetI(GetK(GetI(GetK(@out_67, gi_68), 1), j_69), 1))).End())));
PostInc(ref j_69, 1D);
}
}
PostInc(ref gi_68, 1D);
}
}
return SetK(movesMemo_21, key_59, InvokeC(txt_80, "join", ref _mc112[16], ((V)("\n"))));
return default;
}, 1, "movesOf", false);
playMove_24 = Fn((V _self151, int _argc152, V id_158, V key_159, V k_160, V _a157, V[] _rest153) => {
MC[] _mc168 = _mc;
IC[] _ic166 = _ic;
V c_161 = default;
V i_162 = default;
V m_163 = default;
V q_164 = default;
c_161 = GetK(ctl_9, id_158);
i_162 = Call(I_18, V.Undef, id_158);
if (((!(Truthy(c_161)) || !(Truthy(i_162))) || !(Truthy(k_160)))) {
return default;
}
m_163 = (GetK(mv_23, id_158) is var _t165 && Truthy(_t165) ? _t165 : SetK(mv_23, id_158, Lit(ref _sh[0], _ln[0], NewObj(0).V, ((V)("idle")), V.Null, V.Null, (false ? V.True : V.False), key_159)));
if (Truthy(GetC(m_163, "walk", ref _ic166[21]))) {
{
foreach (V _k167 in ForInKeys(GetC(m_163, "E", ref _ic166[22]))) {
q_164 = _k167;
SetK(GetC(m_163, "E", ref _ic166[23]), q_164, ((V)(0D)));
}
}
if (SEq(GetC(i_162, "ext", ref _ic166[24]), GetC(m_163, "E", ref _ic166[25]))) {
SetC(i_162, "ext", GetC(m_163, "prev", ref _ic166[26]), ref _ic166[27]);
}
SetC(m_163, "walk", V.Null, ref _ic166[28]);
}
if (SEqS(InvokeC(k_160, "charAt", ref _mc168[17], ((V)(0D))), "~")) {
InvokeC(c_161, "play", ref _mc168[18], ((V)("idle")));
SetC(m_163, "prev", GetC(i_162, "ext", ref _ic166[29]), ref _ic166[30]);
SetC(m_163, "E", NewObj(0).V, ref _ic166[31]);
SetC(i_162, "ext", GetC(m_163, "E", ref _ic166[32]), ref _ic166[33]);
SetC(m_163, "walk", Lit(ref _sh[1], _ln[1], NewObj(0).V, ((V)(0D)), (SEqS(InvokeC(k_160, "charAt", ref _mc168[19], ((V)(1D))), "r") ? V.True : V.False), ((V)(ToNum(InvokeC(k_160, "slice", ref _mc168[20], ((V)(2D)))))), InvokeC(GetC(G_8, "performance", ref _ic166[34]), "now", ref _mc168[21])), ref _ic166[35]);
SetC(m_163, "act", k_160, ref _ic166[36]);
SetC(m_163, "last", V.Null, ref _ic166[37]);
} else {
SetC(m_163, "last", k_160, ref _ic166[38]);
SetC(m_163, "act", k_160, ref _ic166[39]);
SetC(m_163, "seen", (false ? V.True : V.False), ref _ic166[40]);
InvokeC(c_161, "play", ref _mc168[22], k_160);
}
Call(loop_25, V.Undef, id_158);
return default;
}, 3, "playMove", false);
loop_25 = Fn((V _self169, int _argc170, V id_176, V _a173, V _a174, V _a175, V[] _rest171) => {
MC[] _mc202 = _mc;
IC[] _ic179 = _ic;
V m_177 = default;
V tick_178 = default;
m_177 = GetK(mv_23, id_176);
if (Truthy(((!(Truthy(m_177)) ? V.True : V.False) is var _t180 && Truthy(_t180) ? _t180 : GetC(m_177, "loop", ref _ic179[41])))) {
return default;
}
if ((!(Truthy(GetC(m_177, "walk", ref _ic179[42]))) && !(Truthy(GetK(HNEXT_20, GetC(m_177, "last", ref _ic179[43])))))) {
return default;
}
SetC(m_177, "loop", (true ? V.True : V.False), ref _ic179[44]);
tick_178 = Fn((V _self181, int _argc182, V _a184, V _a185, V _a186, V _a187, V[] _rest183) => {
MC[] _mc197 = _mc;
IC[] _ic196 = _ic;
V c_188 = default;
V i_189 = default;
V W_190 = default;
V now_191 = default;
V dt_192 = default;
V E_193 = default;
V q_194 = default;
V nx_195 = default;
c_188 = GetK(ctl_9, id_176);
i_189 = Call(I_18, V.Undef, id_176);
if (!SEq(GetK(mv_23, id_176), m_177)) {
return default;
}
if ((!(Truthy(c_188)) || !(Truthy(i_189)))) {
DeleteK(mv_23, id_176);
return default;
}
W_190 = GetC(m_177, "walk", ref _ic196[45]);
if (Truthy(W_190)) {
now_191 = InvokeC(GetC(G_8, "performance", ref _ic196[46]), "now", ref _mc197[23]);
dt_192 = ((V)(Min(0.05, ((ToNum(now_191) - ToNum(GetC(W_190, "t", ref _ic196[47]))) / 1000D))));
SetC(W_190, "t", now_191, ref _ic196[48]);
E_193 = GetC(m_177, "E", ref _ic196[49]);
{
foreach (V _k198 in ForInKeys(E_193)) {
q_194 = _k198;
SetK(E_193, q_194, ((V)(0D)));
}
}
SetC(W_190, "w", ((V)(Min(1D, ToNum(Add(GetC(W_190, "w", ref _ic196[50]), ((V)((ToNum(dt_192) * 4D)))))))), ref _ic196[51]);
SetC(GetC(W_190, "st", ref _ic196[53]), "run", ((V)((Truthy(GetC(W_190, "run", ref _ic196[52])) ? 1D : 0D))), ref _ic196[54]);
if (Truthy(GetC(G_8, "HouseWalk", ref _ic196[55]))) {
try {
Invoke(GetC(G_8, "HouseWalk", ref _ic196[60]), "step", GetC(m_177, "key", ref _ic196[56]), GetC(W_190, "st", ref _ic196[57]), E_193, GetC(W_190, "w", ref _ic196[58]), dt_192, ((V)(1D)), GetC(W_190, "spin", ref _ic196[59]));
} catch (System.Exception _ex199) {
V e_200 = default;
e_200 = Caught(_ex199);

}
}
SetC(E_193, "spin", GetC(W_190, "spin", ref _ic196[61]), ref _ic196[62]);
} else {
if (Truthy((GetK(HNEXT_20, GetC(m_177, "last", ref _ic196[63])) is var _t201 && !Truthy(_t201) ? _t201 : GetC(i_189, "cur", ref _ic196[64])))) {
if (!SEqS(GetC(GetC(i_189, "cur", ref _ic196[65]), "name", ref _ic196[66]), "idle")) {
SetC(m_177, "seen", (true ? V.True : V.False), ref _ic196[67]);
} else {
if (Truthy(GetC(m_177, "seen", ref _ic196[68]))) {
nx_195 = GetK(HNEXT_20, GetC(m_177, "last", ref _ic196[69]));
SetC(m_177, "last", nx_195, ref _ic196[70]);
SetC(m_177, "act", nx_195, ref _ic196[71]);
SetC(m_177, "seen", (false ? V.True : V.False), ref _ic196[72]);
InvokeC(c_188, "play", ref _mc197[24], nx_195);
}
}
}
}
if ((!(Truthy(GetC(m_177, "walk", ref _ic196[73]))) && !(Truthy(GetK(HNEXT_20, GetC(m_177, "last", ref _ic196[74])))))) {
SetC(m_177, "loop", (false ? V.True : V.False), ref _ic196[75]);
return default;
}
InvokeC(G_8, "requestAnimationFrame", ref _mc197[25], tick_178);
return default;
}, 0, "", false);
InvokeC(G_8, "requestAnimationFrame", ref _mc202[26], tick_178);
return default;
}, 1, "loop", false);
lookOf_28 = Fn((V _self203, int _argc204, V key_210, V _a207, V _a208, V _a209, V[] _rest205) => {
MC[] _mc212 = _mc;
IC[] _ic211 = _ic;
if (Truthy((GetC(LOOK_26, "keys", ref _ic211[76]) is var _t213 && !Truthy(_t213) ? _t213 : (LtN(InvokeC(GetC(LOOK_26, "keys", ref _ic211[77]), "indexOf", ref _mc212[27], key_210), 0D) ? V.True : V.False)))) {
return ((V)(0D));
}
return (!GetK(GetC(LOOK_26, "over", ref _ic211[80]), key_210).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetK(GetC(LOOK_26, "over", ref _ic211[78]), key_210))) | ToInt32(0D))))))) : GetC(LOOK_26, "n", ref _ic211[79]));
return default;
}, 1, "lookOf", false);
alive_29 = Fn((V _self214, int _argc215, V r_221, V _a218, V _a219, V _a220, V[] _rest216) => {
IC[] _ic223 = _ic;
V s_222 = default;
s_222 = GetC(GetC(r_221, "I", ref _ic223[81]), "shadow", ref _ic223[82]);
return ((!(Truthy(s_222)) ? V.True : V.False) is var _t224 && Truthy(_t224) ? _t224 : GetC(s_222, "isConnected", ref _ic223[83]));
return default;
}, 1, "alive", false);
ctl_9 = NewObj(0).V;
ext_10 = NewObj(0).V;
walk_11 = NewObj(0).V;
park_12 = NewObj(0).V;
els_13 = NewObj(0).V;
EIO_14 = Fn((V _self225, int _argc226, V t_232, V _a229, V _a230, V _a231, V[] _rest227) => {
return ((V)((LtN(t_232, 0.5) ? ((2D * ToNum(t_232)) * ToNum(t_232)) : (1D - (Pow((((-2D) * ToNum(t_232)) + 2D), 2D) / 2D)))));
return default;
}, 1, "", false);
mount_15 = GetC(GetC(G_8, "__live", ref _ic233[84]), "mount", ref _ic233[85]);
SetC(GetC(G_8, "__live", ref _ic233[92]), "mount", Fn((V _self234, int _argc235, V key_241, V _a238, V _a239, V _a240, V[] _rest236) => {
IC[] _ic244 = _ic;
V id_242 = default;
V b_243 = default;
id_242 = Call(mount_15, V.Undef, key_241);
b_243 = GetC(GetC(GetC(G_8, "document", ref _ic244[86]), "body", ref _ic244[87]), "childNodes", ref _ic244[88]);
SetK(ctl_9, id_242, (GetC(G_8, "RiveRig", ref _ic244[89]) is var _t245 && !Truthy(_t245) ? _t245 : GetC(GetC(G_8, "RiveRig", ref _ic244[90]), "_last", ref _ic244[91])));
SetK(els_13, id_242, GetIdx(b_243, (ToNum(GetLen(b_243)) - 1D)));
return id_242;
return default;
}, 1, "", false), ref _ic233[93]);
unmount_17 = GetC(GetC(G_8, "__live", ref _ic233[94]), "unmount", ref _ic233[95]);
SetC(GetC(G_8, "__live", ref _ic233[96]), "unmount", Fn((V _self246, int _argc247, V id_253, V _a250, V _a251, V _a252, V[] _rest248) => {
DeleteK(ctl_9, id_253);
DeleteK(ext_10, id_253);
DeleteK(walk_11, id_253);
DeleteK(park_12, id_253);
DeleteK(els_13, id_253);
DeleteK(mv_23, id_253);
return Call(unmount_17, V.Undef, id_253);
return default;
}, 1, "", false), ref _ic233[97]);
SetC(G_8, "__native", Lit(ref _sh[8], _ln[8], Fn((V _self254, int _argc255, V id_261, V _a258, V _a259, V _a260, V[] _rest256) => {
return (GetK(ctl_9, id_261) is var _t262 && Truthy(_t262) ? _t262 : V.Null);
return default;
}, 1, "ctl", false), Fn((V _self263, int _argc264, V id_270, V _a267, V _a268, V _a269, V[] _rest265) => {
return (GetK(els_13, id_270) is var _t271 && Truthy(_t271) ? _t271 : V.Null);
return default;
}, 1, "host", false), Fn((V _self272, int _argc273, V id_279, V o_280, V _a277, V _a278, V[] _rest274) => {
MC[] _mc286 = _mc;
IC[] _ic285 = _ic;
V c_281 = default;
V h_282 = default;
V k_283 = default;
V k2_284 = default;
c_281 = GetK(ctl_9, id_279);
if (!(Truthy(c_281))) {
return default;
}
h_282 = GetK(ext_10, id_279);
if (!(Truthy(h_282))) {
h_282 = SetK(ext_10, id_279, NewObj(0).V);
if (Truthy(GetC(c_281, "ext", ref _ic285[98]))) {
InvokeC(c_281, "ext", ref _mc286[28], h_282);
}
}
{
foreach (V _k287 in ForInKeys(h_282)) {
k_283 = _k287;
SetK(h_282, k_283, ((V)(0D)));
}
}
{
foreach (V _k288 in ForInKeys(o_280)) {
k2_284 = _k288;
SetK(h_282, k2_284, GetK(o_280, k2_284));
}
}
return default;
}, 2, "ext", false), Fn((V _self289, int _argc290, V id_296, V _a293, V _a294, V _a295, V[] _rest291) => {
MC[] _mc298 = _mc;
IC[] _ic297 = _ic;
return InvokeC(GV("JSON", ref _ic297[100]), "parse", ref _mc298[30], InvokeC(GetC(G_8, "__live", ref _ic297[99]), "events", ref _mc298[29], id_296));
return default;
}, 1, "events", false), Fn((V _self299, int _argc300, V id_306, V on_307, V _a304, V _a305, V[] _rest301) => {
IC[] _ic309 = _ic;
V i_308 = default;
i_308 = Call(I_18, V.Undef, id_306);
if (Truthy(i_308)) {
SetC(i_308, "follow", (!(!(Truthy(on_307))) ? V.True : V.False), ref _ic309[101]);
SetC(i_308, "fPend", V.Null, ref _ic309[102]);
}
return default;
}, 2, "follow", false), Fn((V _self310, int _argc311, V id_317, V key_318, V w_319, V dt_320, V[] _rest312) => {
IC[] _ic326 = _ic;
V i_322 = default;
V s_323 = default;
V k_324 = default;
V spin_321 = default;
spin_321 = (_argc311 > 4 ? _rest312[0] : V.Undef);
i_322 = Call(I_18, V.Undef, id_317);
if (!(Truthy(i_322))) {
return default;
}
s_323 = (GetK(walk_11, id_317) is var _t325 && Truthy(_t325) ? _t325 : SetK(walk_11, id_317, Lit(ref _sh[2], _ln[2], NewObj(0).V, NewObj(0).V)));
if (!SEq(GetC(i_322, "ext", ref _ic326[103]), GetC(s_323, "E", ref _ic326[104]))) {
SetC(i_322, "ext", GetC(s_323, "E", ref _ic326[105]), ref _ic326[106]);
}
{
foreach (V _k327 in ForInKeys(GetC(s_323, "E", ref _ic326[107]))) {
k_324 = _k327;
SetK(GetC(s_323, "E", ref _ic326[108]), k_324, ((V)(0D)));
}
}
if (Truthy(((GtN(w_319, 0D) ? V.True : V.False) is var _t328 && !Truthy(_t328) ? _t328 : GetC(G_8, "HouseWalk", ref _ic326[109])))) {
try {
Invoke(GetC(G_8, "HouseWalk", ref _ic326[112]), "step", key_318, GetC(s_323, "ws", ref _ic326[110]), GetC(s_323, "E", ref _ic326[111]), w_319, dt_320, ((V)(1D)), spin_321);
} catch (System.Exception _ex329) {
V e_330 = default;
e_330 = Caught(_ex329);

}
}
return default;
}, 5, "walkStep", false), Fn((V _self331, int _argc332, V id_338, V kind_339, V at_340, V x_341, V[] _rest333) => {
MC[] _mc349 = _mc;
IC[] _ic346 = _ic;
V i_344 = default;
V p_345 = default;
V y_342 = default;
V n_343 = default;
y_342 = (_argc332 > 4 ? _rest333[0] : V.Undef);
n_343 = (_argc332 > 5 ? _rest333[1] : V.Undef);
i_344 = Call(I_18, V.Undef, id_338);
if ((!(Truthy(i_344)) || !(Truthy(GetC(GetC(G_8, "RiveRig", ref _ic346[113]), "emit", ref _ic346[114]))))) {
return default;
}
p_345 = (Truthy(at_340) ? ((GetC(i_344, "W", ref _ic346[115]) is var _t347 && !Truthy(_t347) ? _t347 : GetK(GetC(i_344, "W", ref _ic346[116]), at_340)) is var _t348 && Truthy(_t348) ? _t348 : Arr(((V)(50D)), ((V)(50D)))) : Arr(x_341, y_342));
InvokeC(GetC(G_8, "RiveRig", ref _ic346[117]), "emit", ref _mc349[31], i_344, kind_339, p_345, (GtN(n_343, 0D) ? n_343 : ((V)(0D))));
return default;
}, 6, "emit", false), Fn((V _self350, int _argc351, V id_357, V key_358, V enter_359, V _a356, V[] _rest352) => {
IC[] _ic370 = _ic;
V i_360 = default;
V c_361 = default;
V HW_362 = default;
V E_363 = default;
V ws_364 = default;
V prev_365 = default;
V ph_366 = default;
V turn_367 = default;
V walkMs_368 = default;
V dir_369 = default;
i_360 = Call(I_18, V.Undef, id_357);
c_361 = GetK(ctl_9, id_357);
if (!(Truthy(i_360))) {
return default;
}
HW_362 = GetC(G_8, "HouseWalk", ref _ic370[118]);
E_363 = NewObj(0).V;
ws_364 = NewObj(0).V;
prev_365 = GetC(i_360, "ext", ref _ic370[119]);
ph_366 = ((V)(0D));
turn_367 = ((V)((Truthy(enter_359) ? 380D : 340D)));
walkMs_368 = ((V)((Truthy(enter_359) ? 2300D : 2100D)));
dir_369 = ((V)((Truthy(enter_359) ? (-90D) : 90D)));
SetK(park_12, id_357, Fn((V _self371, int _argc372, V now_378, V _a375, V _a376, V _a377, V[] _rest373) => {
MC[] _mc383 = _mc;
IC[] _ic384 = _ic;
V tt_379 = default;
V w_380 = default;
V k_381 = default;
V k2_382 = default;
if (SEqN(ph_366, 0D)) {
InvokeC(c_361, "play", ref _mc383[32], ((V)("idle")));
ph_366 = ((V)(1D));
}
if (Lt(now_378, turn_367)) {
SetC(i_360, "spinOff", ((V)((ToNum(dir_369) * ToNum(Call(EIO_14, V.Undef, ((V)((ToNum(now_378) / ToNum(turn_367))))))))), ref _ic384[120]);
return default;
}
if (Lt(now_378, Add(turn_367, walkMs_368))) {
if (!SEq(GetC(i_360, "ext", ref _ic384[121]), E_363)) {
SetC(i_360, "ext", E_363, ref _ic384[122]);
}
tt_379 = ((V)(((ToNum(now_378) - ToNum(turn_367)) / ToNum(walkMs_368))));
w_380 = ((V)(Min(1D, (ToNum(tt_379) / 0.08), ((1D - ToNum(tt_379)) / 0.1))));
{
foreach (V _k385 in ForInKeys(E_363)) {
k_381 = _k385;
SetK(E_363, k_381, ((V)(0D)));
}
}
try {
Invoke(HW_362, "step", key_358, ws_364, E_363, ((V)(Max(0D, ToNum(w_380)))), ((V)(0.016)), ((V)(1D)), dir_369);
} catch (System.Exception _ex386) {
V e_387 = default;
e_387 = Caught(_ex386);

}
SetC(i_360, "spinOff", dir_369, ref _ic384[123]);
return default;
}
if (SEq(GetC(i_360, "ext", ref _ic384[124]), E_363)) {
{
foreach (V _k388 in ForInKeys(E_363)) {
k2_382 = _k388;
SetK(E_363, k2_382, ((V)(0D)));
}
}
SetC(i_360, "ext", prev_365, ref _ic384[125]);
}
if (Lt(now_378, Add(((V)((2D * ToNum(turn_367)))), walkMs_368))) {
SetC(i_360, "spinOff", ((V)((ToNum(dir_369) * (1D - ToNum(Call(EIO_14, V.Undef, ((V)((((ToNum(now_378) - ToNum(turn_367)) - ToNum(walkMs_368)) / ToNum(turn_367)))))))))), ref _ic384[126]);
return default;
}
if (SEqN(ph_366, 1D)) {
SetC(i_360, "spinOff", ((V)(0D)), ref _ic384[127]);
InvokeC(c_361, "play", ref _mc383[33], ((V)("happy")));
ph_366 = ((V)(2D));
DeleteK(park_12, id_357);
}
return default;
}, 1, "", false));
return default;
}, 3, "parkStart", false), Fn((V _self389, int _argc390, V id_396, V ms_397, V _a394, V _a395, V[] _rest391) => {
if (Truthy(GetK(park_12, id_396))) {
InvokeK(park_12, id_396, ms_397);
}
return default;
}, 2, "parkStep", false), Fn((V _self398, int _argc399, V id_405, V type_406, V x_407, V y_408, V[] _rest400) => {
MC[] _mc426 = _mc;
IC[] _ic411 = _ic;
V el_409 = default;
V w_410 = default;
el_409 = Call(hostEl_16, V.Undef, id_405);
if (!(Truthy(el_409))) {
return default;
}
SetC(el_409, "__rect", Lit(ref _sh[3], _ln[3], ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(100D))), ref _ic411[128]);
w_410 = GetC(el_409, "firstChild", ref _ic411[129]);
if (!(Truthy(w_410))) {
return default;
}
InvokeC(w_410, "dispatchEvent", ref _mc426[34], Lit(ref _sh[4], _ln[4], type_406, x_407, y_408, ((V)(1D)), Fn((V _self412, int _argc413, V _a415, V _a416, V _a417, V _a418, V[] _rest414) => {

return default;
}, 0, "preventDefault", false), Fn((V _self419, int _argc420, V _a422, V _a423, V _a424, V _a425, V[] _rest421) => {

return default;
}, 0, "stopPropagation", false)));
return default;
}, 4, "pointer", false), Fn((V _self427, int _argc428, V id_434, V _a431, V _a432, V _a433, V[] _rest429) => {
MC[] _mc437 = _mc;
IC[] _ic436 = _ic;
V i_435 = default;
i_435 = Call(I_18, V.Undef, id_434);
if (Truthy(i_435)) {
SetC(i_435, "press", (true ? V.True : V.False), ref _ic436[130]);
SetC(i_435, "pressT", InvokeC(GetC(G_8, "performance", ref _ic436[131]), "now", ref _mc437[35]), ref _ic436[132]);
}
return default;
}, 1, "press", false), Fn((V _self438, int _argc439, V id_445, V json_446, V _a443, V _a444, V[] _rest440) => {
MC[] _mc450 = _mc;
IC[] _ic448 = _ic;
V c_447 = default;
c_447 = GetK(ctl_9, id_445);
if (Truthy((c_447 is var _t449 && !Truthy(_t449) ? _t449 : GetC(c_447, "light", ref _ic448[133])))) {
InvokeC(c_447, "light", ref _mc450[37], (Truthy(json_446) ? InvokeC(GV("JSON", ref _ic448[134]), "parse", ref _mc450[36], json_446) : V.Null));
}
return default;
}, 2, "light", false), Fn((V _self451, int _argc452, V id_458, V _a455, V _a456, V _a457, V[] _rest453) => {
MC[] _mc466 = _mc;
IC[] _ic464 = _ic;
V c_459 = default;
V i_460 = default;
V el_461 = default;
V svg_462 = default;
V b_463 = default;
c_459 = GetK(ctl_9, id_458);
i_460 = Call(I_18, V.Undef, id_458);
el_461 = GetK(els_13, id_458);
if ((!(Truthy(c_459)) || !(Truthy(el_461)))) {
return V.Null;
}
if (Truthy((GetC(i_460, "generic", ref _ic464[135]) is var _t465 && !Truthy(_t465) ? _t465 : (!(Truthy(GetC(i_460, "ready", ref _ic464[136]))) ? V.True : V.False)))) {
return V.Null;
}
if (!(Truthy(GetC(G_8, "__heroPre", ref _ic464[137])))) {
SetC(G_8, "__heroPre", ((V)(1D)), ref _ic464[138]);
Object_assign(GetC(GetC(G_8, "RiveRig", ref _ic464[139]), "PRE", ref _ic464[140]), Lit(ref _sh[7], _ln[7], Lit(ref _sh[5], _ln[5], ((V)(8D)), ((V)(26D)), ((V)((-5D))), ((V)(10D)), ((V)(650D)), Arr(((V)(1.4)), ((V)(2.6))), Arr(((V)("#ffffff")), ((V)("#fff6e6")), ((V)("#f6e2c4"))), ((V)("dot"))), Lit(ref _sh[6], _ln[6], ((V)(8D)), ((V)(34D)), ((V)((-14D))), ((V)(0D)), ((V)(800D)), Arr(((V)(2.2)), ((V)(3.8))), Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5"))), ((V)("star")))));
}
InvokeC(c_459, "_pose", ref _mc466[38], ((V)("idle")), ((V)(0D)));
svg_462 = InvokeC(el_461, "querySelector", ref _mc466[39], ((V)("svg")));
b_463 = V.Null;
try {
b_463 = (svg_462 is var _t467 && !Truthy(_t467) ? _t467 : InvokeC(svg_462, "getBBox", ref _mc466[40]));
} catch (System.Exception _ex468) {
V e_469 = default;
e_469 = Caught(_ex468);

}
if ((!(Truthy(b_463)) || !(GtN(GetC(b_463, "width", ref _ic464[141]), 1D)))) {
return V.Null;
}
return Arr(GetC(b_463, "x", ref _ic464[142]), GetC(b_463, "y", ref _ic464[143]), GetC(b_463, "width", ref _ic464[144]), GetC(b_463, "height", ref _ic464[145]));
return default;
}, 1, "restBox", false), Fn((V _self470, int _argc471, V id_477, V _a474, V _a475, V _a476, V[] _rest472) => {
IC[] _ic479 = _ic;
V i_478 = default;
i_478 = Call(I_18, V.Undef, id_477);
return (Truthy((i_478 is var _t480 && !Truthy(_t480) ? _t480 : GetC(i_478, "cur", ref _ic479[148]))) ? GetC(GetC(i_478, "cur", ref _ic479[146]), "name", ref _ic479[147]) : V.Null);
return default;
}, 1, "state", false), Fn((V _self481, int _argc482, V id_488, V deg_489, V _a486, V _a487, V[] _rest483) => {
IC[] _ic491 = _ic;
V i_490 = default;
i_490 = Call(I_18, V.Undef, id_488);
if (Truthy(i_490)) {
SetC(i_490, "spinOff", deg_489, ref _ic491[149]);
}
return default;
}, 2, "spinOff", false), Fn((V _self492, int _argc493, V n_499, V over_500, V keys_501, V _a498, V[] _rest494) => {
MC[] _mc503 = _mc;
IC[] _ic502 = _ic;
SetC(LOOK_26, "n", ((V)((n_499.IsNullish ? 4D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(n_499)) | ToInt32(0D)))))))), ref _ic502[150]);
SetC(LOOK_26, "over", (Truthy(over_500) ? (InvokeC(GV("JSON", ref _ic502[151]), "parse", ref _mc503[41], over_500) is var _t504 && Truthy(_t504) ? _t504 : NewObj(0).V) : NewObj(0).V), ref _ic502[152]);
SetC(LOOK_26, "keys", (Truthy(keys_501) ? InvokeC(GV("JSON", ref _ic502[153]), "parse", ref _mc503[42], keys_501) : V.Null), ref _ic502[154]);
auto_27 = InvokeC(auto_27, "filter", ref _mc503[43], alive_29);
InvokeC(auto_27, "forEach", ref _mc503[44], Fn((V _self505, int _argc506, V r_512, V _a509, V _a510, V _a511, V[] _rest507) => {
IC[] _ic513 = _ic;
SetC(GetC(r_512, "I", ref _ic513[156]), "lookM", Call(lookOf_28, V.Undef, GetC(r_512, "key", ref _ic513[155])), ref _ic513[157]);
return default;
}, 1, "", false));
if (Truthy((GetC(G_8, "RiveRig", ref _ic502[158]) is var _t514 && !Truthy(_t514) ? _t514 : GetC(GetC(G_8, "RiveRig", ref _ic502[159]), "setLook", ref _ic502[160])))) {
InvokeC(GetC(G_8, "RiveRig", ref _ic502[162]), "setLook", ref _mc503[45], GetC(LOOK_26, "n", ref _ic502[161]));
}
return default;
}, 3, "looks", false), Fn((V _self515, int _argc516, V key_522, V _a519, V _a520, V _a521, V[] _rest517) => {
return Call(lookOf_28, V.Undef, key_522);
return default;
}, 1, "lookOf", false), Fn((V _self523, int _argc524, V id_530, V n_531, V _a528, V _a529, V[] _rest525) => {
MC[] _mc545 = _mc;
IC[] _ic534 = _ic;
V c_532 = default;
V i_533 = default;
c_532 = GetK(ctl_9, id_530);
i_533 = (c_532 is var _t535 && !Truthy(_t535) ? _t535 : GetC(c_532, "_I", ref _ic534[163]));
if (!(Truthy(i_533))) {
return default;
}
auto_27 = InvokeC(auto_27, "filter", ref _mc545[46], Fn((V _self536, int _argc537, V r_543, V _a540, V _a541, V _a542, V[] _rest538) => {
IC[] _ic544 = _ic;
return (!SEq(GetC(r_543, "I", ref _ic544[164]), i_533) ? V.True : V.False);
return default;
}, 1, "", false));
SetC(i_533, "lookM", ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(n_531)) | ToInt32(0D))))))), ref _ic534[165]);
if (Truthy(GetC(c_532, "light", ref _ic534[166]))) {
InvokeC(c_532, "light", ref _mc545[47], (GetC(i_533, "sceneL", ref _ic534[167]) is var _t546 && Truthy(_t546) ? _t546 : V.Null));
}
return default;
}, 2, "look", false), Fn((V _self547, int _argc548, V key_554, V _a551, V _a552, V _a553, V[] _rest549) => {
return Call(movesOf_22, V.Undef, key_554);
return default;
}, 1, "moves", false), Fn((V _self555, int _argc556, V id_562, V key_563, V k_564, V _a561, V[] _rest557) => {
Call(playMove_24, V.Undef, id_562, key_563, k_564);
return default;
}, 3, "playMove", false), Fn((V _self565, int _argc566, V id_572, V _a569, V _a570, V _a571, V[] _rest567) => {
IC[] _ic575 = _ic;
V m_573 = default;
V i_574 = default;
m_573 = GetK(mv_23, id_572);
i_574 = Call(I_18, V.Undef, id_572);
if ((!(Truthy(m_573)) || !(Truthy(i_574)))) {
return ((V)("idle"));
}
return (Truthy(GetC(m_573, "walk", ref _ic575[172])) ? GetC(m_573, "act", ref _ic575[168]) : ((GetC(i_574, "cur", ref _ic575[169]) is var _t576 && !Truthy(_t576) ? _t576 : GetC(GetC(i_574, "cur", ref _ic575[170]), "name", ref _ic575[171])) is var _t577 && Truthy(_t577) ? _t577 : ((V)("idle"))));
return default;
}, 1, "moveNow", false)), ref _ic233[173]);
HG_19 = Arr(Arr(((V)("House \u00b7 Sitting")), Arr(Arr(((V)("sitdown")), ((V)("Sit down"))), Arr(((V)("sit")), ((V)("Sit"))), Arr(((V)("standup")), ((V)("Stand up"))), Arr(((V)("sitdown_lounge")), ((V)("Sit down to lounge"))), Arr(((V)("lounge")), ((V)("Lounge"))), Arr(((V)("sitdown_watch")), ((V)("Sit down for TV"))), Arr(((V)("watch")), ((V)("Watch TV"))), Arr(((V)("snuggleL")), ((V)("Snuggle (left seat)"))), Arr(((V)("snuggleR")), ((V)("Snuggle (right seat)"))), Arr(((V)("poufin")), ((V)("Pouf: hop on"))), Arr(((V)("pouf")), ((V)("Pouf: bounce"))), Arr(((V)("poufout")), ((V)("Pouf: hop off"))))), Arr(((V)("House \u00b7 Bedtime")), Arr(Arr(((V)("bedin")), ((V)("Bed: climb in"))), Arr(((V)("bed")), ((V)("Bed: sleep"))), Arr(((V)("bedwake")), ((V)("Bed: wake up"))), Arr(((V)("bedout")), ((V)("Bed: climb out"))), Arr(((V)("liein")), ((V)("Lie down"))), Arr(((V)("lie")), ((V)("Lie and sleep"))), Arr(((V)("liewake")), ((V)("Lie: wake up"))), Arr(((V)("lieout")), ((V)("Lie: get up"))), Arr(((V)("beanin")), ((V)("Beanbag: sink in"))), Arr(((V)("bean")), ((V)("Beanbag nap"))), Arr(((V)("beanwake")), ((V)("Beanbag: wake up"))), Arr(((V)("beanout")), ((V)("Beanbag: get out"))))), Arr(((V)("House \u00b7 Bathroom")), Arr(Arr(((V)("tubin")), ((V)("Tub: climb in"))), Arr(((V)("tub")), ((V)("Bathe"))), Arr(((V)("tubout")), ((V)("Tub: climb out"))), Arr(((V)("showerin")), ((V)("Shower: step in"))), Arr(((V)("shower")), ((V)("Shower"))), Arr(((V)("showerout")), ((V)("Shower: step out"))), Arr(((V)("shake")), ((V)("Shake dry"))), Arr(((V)("sinkwash")), ((V)("Wash at sink"))), Arr(((V)("brush")), ((V)("Brush teeth"))))), Arr(((V)("Beach")), Arr(Arr(((V)("swimin")), ((V)("Swim: wade in"))), Arr(((V)("swim")), ((V)("Swim"))), Arr(((V)("swimout")), ((V)("Swim: climb out"))), Arr(((V)("splashin")), ((V)("Kiddie pool: in"))), Arr(((V)("splash")), ((V)("Pool splash"))), Arr(((V)("splashout")), ((V)("Kiddie pool: out"))), Arr(((V)("surf")), ((V)("Surf"))), Arr(((V)("fishing")), ((V)("Fish"))), Arr(((V)("sunin")), ((V)("Sunbathe: lie down"))), Arr(((V)("sun")), ((V)("Sunbathe"))), Arr(((V)("sunout")), ((V)("Sunbathe: get up"))), Arr(((V)("shellpick")), ((V)("Pick up shell"))))), Arr(((V)("House \u00b7 Walk & run")), Arr(Arr(((V)("~w90")), ((V)("Walk (side)"))), Arr(((V)("~w0")), ((V)("Walk (toward you)"))), Arr(((V)("~w180")), ((V)("Walk (away)"))), Arr(((V)("~w45")), ((V)("Walk (three-quarter)"))), Arr(((V)("~r90")), ((V)("Run (side)"))), Arr(((V)("~r0")), ((V)("Run (toward you)"))))));
HNEXT_20 = Lit(ref _sh[9], _ln[9], ((V)("sit")), ((V)("lounge")), ((V)("watch")), ((V)("pouf")), ((V)("bed")), ((V)("bedout")), ((V)("lie")), ((V)("lieout")), ((V)("bean")), ((V)("beanout")), ((V)("tub")), ((V)("shower")), ((V)("swim")), ((V)("splash")), ((V)("sun")), ((V)("cook")), ((V)("dine")), ((V)("toast")), ((V)("roast")), ((V)("swing")), ((V)("ride")), ((V)("bounce")), ((V)("dig")), ((V)("blocks")));
movesMemo_21 = NewObj(0).V;
mv_23 = NewObj(0).V;
LOOK_26 = Lit(ref _sh[10], _ln[10], ((V)(4D)), NewObj(0).V, V.Null);
auto_27 = Arr();
R_30 = GetC(G_8, "RiveRig", ref _ic233[174]);
if (Truthy(((R_30 is var _t578 && !Truthy(_t578) ? _t578 : (string.Equals(Typeof(GetC(R_30, "mount", ref _ic233[175])), "function") ? V.True : V.False)) is var _t579 && !Truthy(_t579) ? _t579 : (!(Truthy(GetC(R_30, "__unityLook", ref _ic233[176]))) ? V.True : V.False)))) {
rmount_31 = GetC(R_30, "mount", ref _ic233[177]);
SetC(R_30, "mount", Fn((V _self580, int _argc581, V host_587, V key_588, V o_589, V _a586, V[] _rest582) => {
MC[] _mc597 = _mc;
IC[] _ic594 = _ic;
V own_590 = default;
V oo_591 = default;
V k_592 = default;
V c_593 = default;
own_590 = (!(!(Truthy((o_589 is var _t595 && !Truthy(_t595) ? _t595 : (!GetC(o_589, "look", ref _ic594[178]).IsNullish ? V.True : V.False))))) ? V.True : V.False);
oo_591 = o_589;
if (!(Truthy(own_590))) {
oo_591 = NewObj(0).V;
if (Truthy(o_589)) {
{
foreach (V _k596 in ForInKeys(o_589)) {
k_592 = _k596;
SetK(oo_591, k_592, GetK(o_589, k_592));
}
}
}
SetC(oo_591, "look", Call(lookOf_28, V.Undef, key_588), ref _ic594[179]);
}
c_593 = InvokeC(rmount_31, "call", ref _mc597[48], _self580, host_587, key_588, oo_591);
if (Truthy((((!(Truthy(own_590)) ? V.True : V.False) is var _t598 && !Truthy(_t598) ? _t598 : c_593) is var _t599 && !Truthy(_t599) ? _t599 : GetC(c_593, "_I", ref _ic594[180])))) {
auto_27 = InvokeC(auto_27, "filter", ref _mc597[49], alive_29);
PushC(auto_27, ref _mc597[50], Lit(ref _sh[11], _ln[11], GetC(c_593, "_I", ref _ic594[181]), key_588));
}
return c_593;
return default;
}, 3, "", false), ref _ic233[182]);
SetC(R_30, "__unityLook", (true ? V.True : V.False), ref _ic233[183]);
if (Truthy(GetC(R_30, "setLook", ref _ic233[184]))) {
InvokeC(R_30, "setLook", ref _mc600[51], GetC(LOOK_26, "n", ref _ic233[185]));
}
}
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
