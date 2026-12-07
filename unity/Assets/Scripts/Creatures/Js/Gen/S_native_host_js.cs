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
_ic = NewIC(184);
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
new string[] { "ctl", "host", "ext", "events", "walkStep", "emit", "parkStart", "parkStep", "pointer", "press", "light", "restBox", "state", "spinOff", "looks", "lookOf", "look", "moves", "playMove", "moveNow" },
new string[] { "sitdown", "sitdown_lounge", "sitdown_watch", "poufin", "bedin", "bedwake", "liein", "liewake", "beanin", "beanwake", "tubin", "showerin", "swimin", "splashin", "sunin", "cookin", "dinein", "toastwait", "roastin", "swingin", "ridein", "bouncein", "digin", "blocksin" },
new string[] { "n", "over", "keys" },
new string[] { "I", "key" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc589 = _mc;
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
}, 1, "events", false), Fn((V _self299, int _argc300, V id_306, V key_307, V w_308, V dt_309, V[] _rest301) => {
IC[] _ic315 = _ic;
V i_311 = default;
V s_312 = default;
V k_313 = default;
V spin_310 = default;
spin_310 = (_argc300 > 4 ? _rest301[0] : V.Undef);
i_311 = Call(I_18, V.Undef, id_306);
if (!(Truthy(i_311))) {
return default;
}
s_312 = (GetK(walk_11, id_306) is var _t314 && Truthy(_t314) ? _t314 : SetK(walk_11, id_306, Lit(ref _sh[2], _ln[2], NewObj(0).V, NewObj(0).V)));
if (!SEq(GetC(i_311, "ext", ref _ic315[101]), GetC(s_312, "E", ref _ic315[102]))) {
SetC(i_311, "ext", GetC(s_312, "E", ref _ic315[103]), ref _ic315[104]);
}
{
foreach (V _k316 in ForInKeys(GetC(s_312, "E", ref _ic315[105]))) {
k_313 = _k316;
SetK(GetC(s_312, "E", ref _ic315[106]), k_313, ((V)(0D)));
}
}
if (Truthy(((GtN(w_308, 0D) ? V.True : V.False) is var _t317 && !Truthy(_t317) ? _t317 : GetC(G_8, "HouseWalk", ref _ic315[107])))) {
try {
Invoke(GetC(G_8, "HouseWalk", ref _ic315[110]), "step", key_307, GetC(s_312, "ws", ref _ic315[108]), GetC(s_312, "E", ref _ic315[109]), w_308, dt_309, ((V)(1D)), spin_310);
} catch (System.Exception _ex318) {
V e_319 = default;
e_319 = Caught(_ex318);

}
}
return default;
}, 5, "walkStep", false), Fn((V _self320, int _argc321, V id_327, V kind_328, V at_329, V x_330, V[] _rest322) => {
MC[] _mc338 = _mc;
IC[] _ic335 = _ic;
V i_333 = default;
V p_334 = default;
V y_331 = default;
V n_332 = default;
y_331 = (_argc321 > 4 ? _rest322[0] : V.Undef);
n_332 = (_argc321 > 5 ? _rest322[1] : V.Undef);
i_333 = Call(I_18, V.Undef, id_327);
if ((!(Truthy(i_333)) || !(Truthy(GetC(GetC(G_8, "RiveRig", ref _ic335[111]), "emit", ref _ic335[112]))))) {
return default;
}
p_334 = (Truthy(at_329) ? ((GetC(i_333, "W", ref _ic335[113]) is var _t336 && !Truthy(_t336) ? _t336 : GetK(GetC(i_333, "W", ref _ic335[114]), at_329)) is var _t337 && Truthy(_t337) ? _t337 : Arr(((V)(50D)), ((V)(50D)))) : Arr(x_330, y_331));
InvokeC(GetC(G_8, "RiveRig", ref _ic335[115]), "emit", ref _mc338[31], i_333, kind_328, p_334, (GtN(n_332, 0D) ? n_332 : ((V)(0D))));
return default;
}, 6, "emit", false), Fn((V _self339, int _argc340, V id_346, V key_347, V enter_348, V _a345, V[] _rest341) => {
IC[] _ic359 = _ic;
V i_349 = default;
V c_350 = default;
V HW_351 = default;
V E_352 = default;
V ws_353 = default;
V prev_354 = default;
V ph_355 = default;
V turn_356 = default;
V walkMs_357 = default;
V dir_358 = default;
i_349 = Call(I_18, V.Undef, id_346);
c_350 = GetK(ctl_9, id_346);
if (!(Truthy(i_349))) {
return default;
}
HW_351 = GetC(G_8, "HouseWalk", ref _ic359[116]);
E_352 = NewObj(0).V;
ws_353 = NewObj(0).V;
prev_354 = GetC(i_349, "ext", ref _ic359[117]);
ph_355 = ((V)(0D));
turn_356 = ((V)((Truthy(enter_348) ? 380D : 340D)));
walkMs_357 = ((V)((Truthy(enter_348) ? 2300D : 2100D)));
dir_358 = ((V)((Truthy(enter_348) ? (-90D) : 90D)));
SetK(park_12, id_346, Fn((V _self360, int _argc361, V now_367, V _a364, V _a365, V _a366, V[] _rest362) => {
MC[] _mc372 = _mc;
IC[] _ic373 = _ic;
V tt_368 = default;
V w_369 = default;
V k_370 = default;
V k2_371 = default;
if (SEqN(ph_355, 0D)) {
InvokeC(c_350, "play", ref _mc372[32], ((V)("idle")));
ph_355 = ((V)(1D));
}
if (Lt(now_367, turn_356)) {
SetC(i_349, "spinOff", ((V)((ToNum(dir_358) * ToNum(Call(EIO_14, V.Undef, ((V)((ToNum(now_367) / ToNum(turn_356))))))))), ref _ic373[118]);
return default;
}
if (Lt(now_367, Add(turn_356, walkMs_357))) {
if (!SEq(GetC(i_349, "ext", ref _ic373[119]), E_352)) {
SetC(i_349, "ext", E_352, ref _ic373[120]);
}
tt_368 = ((V)(((ToNum(now_367) - ToNum(turn_356)) / ToNum(walkMs_357))));
w_369 = ((V)(Min(1D, (ToNum(tt_368) / 0.08), ((1D - ToNum(tt_368)) / 0.1))));
{
foreach (V _k374 in ForInKeys(E_352)) {
k_370 = _k374;
SetK(E_352, k_370, ((V)(0D)));
}
}
try {
Invoke(HW_351, "step", key_347, ws_353, E_352, ((V)(Max(0D, ToNum(w_369)))), ((V)(0.016)), ((V)(1D)), dir_358);
} catch (System.Exception _ex375) {
V e_376 = default;
e_376 = Caught(_ex375);

}
SetC(i_349, "spinOff", dir_358, ref _ic373[121]);
return default;
}
if (SEq(GetC(i_349, "ext", ref _ic373[122]), E_352)) {
{
foreach (V _k377 in ForInKeys(E_352)) {
k2_371 = _k377;
SetK(E_352, k2_371, ((V)(0D)));
}
}
SetC(i_349, "ext", prev_354, ref _ic373[123]);
}
if (Lt(now_367, Add(((V)((2D * ToNum(turn_356)))), walkMs_357))) {
SetC(i_349, "spinOff", ((V)((ToNum(dir_358) * (1D - ToNum(Call(EIO_14, V.Undef, ((V)((((ToNum(now_367) - ToNum(turn_356)) - ToNum(walkMs_357)) / ToNum(turn_356)))))))))), ref _ic373[124]);
return default;
}
if (SEqN(ph_355, 1D)) {
SetC(i_349, "spinOff", ((V)(0D)), ref _ic373[125]);
InvokeC(c_350, "play", ref _mc372[33], ((V)("happy")));
ph_355 = ((V)(2D));
DeleteK(park_12, id_346);
}
return default;
}, 1, "", false));
return default;
}, 3, "parkStart", false), Fn((V _self378, int _argc379, V id_385, V ms_386, V _a383, V _a384, V[] _rest380) => {
if (Truthy(GetK(park_12, id_385))) {
InvokeK(park_12, id_385, ms_386);
}
return default;
}, 2, "parkStep", false), Fn((V _self387, int _argc388, V id_394, V type_395, V x_396, V y_397, V[] _rest389) => {
MC[] _mc415 = _mc;
IC[] _ic400 = _ic;
V el_398 = default;
V w_399 = default;
el_398 = Call(hostEl_16, V.Undef, id_394);
if (!(Truthy(el_398))) {
return default;
}
SetC(el_398, "__rect", Lit(ref _sh[3], _ln[3], ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(100D))), ref _ic400[126]);
w_399 = GetC(el_398, "firstChild", ref _ic400[127]);
if (!(Truthy(w_399))) {
return default;
}
InvokeC(w_399, "dispatchEvent", ref _mc415[34], Lit(ref _sh[4], _ln[4], type_395, x_396, y_397, ((V)(1D)), Fn((V _self401, int _argc402, V _a404, V _a405, V _a406, V _a407, V[] _rest403) => {

return default;
}, 0, "preventDefault", false), Fn((V _self408, int _argc409, V _a411, V _a412, V _a413, V _a414, V[] _rest410) => {

return default;
}, 0, "stopPropagation", false)));
return default;
}, 4, "pointer", false), Fn((V _self416, int _argc417, V id_423, V _a420, V _a421, V _a422, V[] _rest418) => {
MC[] _mc426 = _mc;
IC[] _ic425 = _ic;
V i_424 = default;
i_424 = Call(I_18, V.Undef, id_423);
if (Truthy(i_424)) {
SetC(i_424, "press", (true ? V.True : V.False), ref _ic425[128]);
SetC(i_424, "pressT", InvokeC(GetC(G_8, "performance", ref _ic425[129]), "now", ref _mc426[35]), ref _ic425[130]);
}
return default;
}, 1, "press", false), Fn((V _self427, int _argc428, V id_434, V json_435, V _a432, V _a433, V[] _rest429) => {
MC[] _mc439 = _mc;
IC[] _ic437 = _ic;
V c_436 = default;
c_436 = GetK(ctl_9, id_434);
if (Truthy((c_436 is var _t438 && !Truthy(_t438) ? _t438 : GetC(c_436, "light", ref _ic437[131])))) {
InvokeC(c_436, "light", ref _mc439[37], (Truthy(json_435) ? InvokeC(GV("JSON", ref _ic437[132]), "parse", ref _mc439[36], json_435) : V.Null));
}
return default;
}, 2, "light", false), Fn((V _self440, int _argc441, V id_447, V _a444, V _a445, V _a446, V[] _rest442) => {
MC[] _mc455 = _mc;
IC[] _ic453 = _ic;
V c_448 = default;
V i_449 = default;
V el_450 = default;
V svg_451 = default;
V b_452 = default;
c_448 = GetK(ctl_9, id_447);
i_449 = Call(I_18, V.Undef, id_447);
el_450 = GetK(els_13, id_447);
if ((!(Truthy(c_448)) || !(Truthy(el_450)))) {
return V.Null;
}
if (Truthy((GetC(i_449, "generic", ref _ic453[133]) is var _t454 && !Truthy(_t454) ? _t454 : (!(Truthy(GetC(i_449, "ready", ref _ic453[134]))) ? V.True : V.False)))) {
return V.Null;
}
if (!(Truthy(GetC(G_8, "__heroPre", ref _ic453[135])))) {
SetC(G_8, "__heroPre", ((V)(1D)), ref _ic453[136]);
Object_assign(GetC(GetC(G_8, "RiveRig", ref _ic453[137]), "PRE", ref _ic453[138]), Lit(ref _sh[7], _ln[7], Lit(ref _sh[5], _ln[5], ((V)(8D)), ((V)(26D)), ((V)((-5D))), ((V)(10D)), ((V)(650D)), Arr(((V)(1.4)), ((V)(2.6))), Arr(((V)("#ffffff")), ((V)("#fff6e6")), ((V)("#f6e2c4"))), ((V)("dot"))), Lit(ref _sh[6], _ln[6], ((V)(8D)), ((V)(34D)), ((V)((-14D))), ((V)(0D)), ((V)(800D)), Arr(((V)(2.2)), ((V)(3.8))), Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5"))), ((V)("star")))));
}
InvokeC(c_448, "_pose", ref _mc455[38], ((V)("idle")), ((V)(0D)));
svg_451 = InvokeC(el_450, "querySelector", ref _mc455[39], ((V)("svg")));
b_452 = V.Null;
try {
b_452 = (svg_451 is var _t456 && !Truthy(_t456) ? _t456 : InvokeC(svg_451, "getBBox", ref _mc455[40]));
} catch (System.Exception _ex457) {
V e_458 = default;
e_458 = Caught(_ex457);

}
if ((!(Truthy(b_452)) || !(GtN(GetC(b_452, "width", ref _ic453[139]), 1D)))) {
return V.Null;
}
return Arr(GetC(b_452, "x", ref _ic453[140]), GetC(b_452, "y", ref _ic453[141]), GetC(b_452, "width", ref _ic453[142]), GetC(b_452, "height", ref _ic453[143]));
return default;
}, 1, "restBox", false), Fn((V _self459, int _argc460, V id_466, V _a463, V _a464, V _a465, V[] _rest461) => {
IC[] _ic468 = _ic;
V i_467 = default;
i_467 = Call(I_18, V.Undef, id_466);
return (Truthy((i_467 is var _t469 && !Truthy(_t469) ? _t469 : GetC(i_467, "cur", ref _ic468[146]))) ? GetC(GetC(i_467, "cur", ref _ic468[144]), "name", ref _ic468[145]) : V.Null);
return default;
}, 1, "state", false), Fn((V _self470, int _argc471, V id_477, V deg_478, V _a475, V _a476, V[] _rest472) => {
IC[] _ic480 = _ic;
V i_479 = default;
i_479 = Call(I_18, V.Undef, id_477);
if (Truthy(i_479)) {
SetC(i_479, "spinOff", deg_478, ref _ic480[147]);
}
return default;
}, 2, "spinOff", false), Fn((V _self481, int _argc482, V n_488, V over_489, V keys_490, V _a487, V[] _rest483) => {
MC[] _mc492 = _mc;
IC[] _ic491 = _ic;
SetC(LOOK_26, "n", ((V)((n_488.IsNullish ? 4D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(n_488)) | ToInt32(0D)))))))), ref _ic491[148]);
SetC(LOOK_26, "over", (Truthy(over_489) ? (InvokeC(GV("JSON", ref _ic491[149]), "parse", ref _mc492[41], over_489) is var _t493 && Truthy(_t493) ? _t493 : NewObj(0).V) : NewObj(0).V), ref _ic491[150]);
SetC(LOOK_26, "keys", (Truthy(keys_490) ? InvokeC(GV("JSON", ref _ic491[151]), "parse", ref _mc492[42], keys_490) : V.Null), ref _ic491[152]);
auto_27 = InvokeC(auto_27, "filter", ref _mc492[43], alive_29);
InvokeC(auto_27, "forEach", ref _mc492[44], Fn((V _self494, int _argc495, V r_501, V _a498, V _a499, V _a500, V[] _rest496) => {
IC[] _ic502 = _ic;
SetC(GetC(r_501, "I", ref _ic502[154]), "lookM", Call(lookOf_28, V.Undef, GetC(r_501, "key", ref _ic502[153])), ref _ic502[155]);
return default;
}, 1, "", false));
if (Truthy((GetC(G_8, "RiveRig", ref _ic491[156]) is var _t503 && !Truthy(_t503) ? _t503 : GetC(GetC(G_8, "RiveRig", ref _ic491[157]), "setLook", ref _ic491[158])))) {
InvokeC(GetC(G_8, "RiveRig", ref _ic491[160]), "setLook", ref _mc492[45], GetC(LOOK_26, "n", ref _ic491[159]));
}
return default;
}, 3, "looks", false), Fn((V _self504, int _argc505, V key_511, V _a508, V _a509, V _a510, V[] _rest506) => {
return Call(lookOf_28, V.Undef, key_511);
return default;
}, 1, "lookOf", false), Fn((V _self512, int _argc513, V id_519, V n_520, V _a517, V _a518, V[] _rest514) => {
MC[] _mc534 = _mc;
IC[] _ic523 = _ic;
V c_521 = default;
V i_522 = default;
c_521 = GetK(ctl_9, id_519);
i_522 = (c_521 is var _t524 && !Truthy(_t524) ? _t524 : GetC(c_521, "_I", ref _ic523[161]));
if (!(Truthy(i_522))) {
return default;
}
auto_27 = InvokeC(auto_27, "filter", ref _mc534[46], Fn((V _self525, int _argc526, V r_532, V _a529, V _a530, V _a531, V[] _rest527) => {
IC[] _ic533 = _ic;
return (!SEq(GetC(r_532, "I", ref _ic533[162]), i_522) ? V.True : V.False);
return default;
}, 1, "", false));
SetC(i_522, "lookM", ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(n_520)) | ToInt32(0D))))))), ref _ic523[163]);
if (Truthy(GetC(c_521, "light", ref _ic523[164]))) {
InvokeC(c_521, "light", ref _mc534[47], (GetC(i_522, "sceneL", ref _ic523[165]) is var _t535 && Truthy(_t535) ? _t535 : V.Null));
}
return default;
}, 2, "look", false), Fn((V _self536, int _argc537, V key_543, V _a540, V _a541, V _a542, V[] _rest538) => {
return Call(movesOf_22, V.Undef, key_543);
return default;
}, 1, "moves", false), Fn((V _self544, int _argc545, V id_551, V key_552, V k_553, V _a550, V[] _rest546) => {
Call(playMove_24, V.Undef, id_551, key_552, k_553);
return default;
}, 3, "playMove", false), Fn((V _self554, int _argc555, V id_561, V _a558, V _a559, V _a560, V[] _rest556) => {
IC[] _ic564 = _ic;
V m_562 = default;
V i_563 = default;
m_562 = GetK(mv_23, id_561);
i_563 = Call(I_18, V.Undef, id_561);
if ((!(Truthy(m_562)) || !(Truthy(i_563)))) {
return ((V)("idle"));
}
return (Truthy(GetC(m_562, "walk", ref _ic564[170])) ? GetC(m_562, "act", ref _ic564[166]) : ((GetC(i_563, "cur", ref _ic564[167]) is var _t565 && !Truthy(_t565) ? _t565 : GetC(GetC(i_563, "cur", ref _ic564[168]), "name", ref _ic564[169])) is var _t566 && Truthy(_t566) ? _t566 : ((V)("idle"))));
return default;
}, 1, "moveNow", false)), ref _ic233[171]);
HG_19 = Arr(Arr(((V)("House \u00b7 Sitting")), Arr(Arr(((V)("sitdown")), ((V)("Sit down"))), Arr(((V)("sit")), ((V)("Sit"))), Arr(((V)("standup")), ((V)("Stand up"))), Arr(((V)("sitdown_lounge")), ((V)("Sit down to lounge"))), Arr(((V)("lounge")), ((V)("Lounge"))), Arr(((V)("sitdown_watch")), ((V)("Sit down for TV"))), Arr(((V)("watch")), ((V)("Watch TV"))), Arr(((V)("snuggleL")), ((V)("Snuggle (left seat)"))), Arr(((V)("snuggleR")), ((V)("Snuggle (right seat)"))), Arr(((V)("poufin")), ((V)("Pouf: hop on"))), Arr(((V)("pouf")), ((V)("Pouf: bounce"))), Arr(((V)("poufout")), ((V)("Pouf: hop off"))))), Arr(((V)("House \u00b7 Bedtime")), Arr(Arr(((V)("bedin")), ((V)("Bed: climb in"))), Arr(((V)("bed")), ((V)("Bed: sleep"))), Arr(((V)("bedwake")), ((V)("Bed: wake up"))), Arr(((V)("bedout")), ((V)("Bed: climb out"))), Arr(((V)("liein")), ((V)("Lie down"))), Arr(((V)("lie")), ((V)("Lie and sleep"))), Arr(((V)("liewake")), ((V)("Lie: wake up"))), Arr(((V)("lieout")), ((V)("Lie: get up"))), Arr(((V)("beanin")), ((V)("Beanbag: sink in"))), Arr(((V)("bean")), ((V)("Beanbag nap"))), Arr(((V)("beanwake")), ((V)("Beanbag: wake up"))), Arr(((V)("beanout")), ((V)("Beanbag: get out"))))), Arr(((V)("House \u00b7 Bathroom")), Arr(Arr(((V)("tubin")), ((V)("Tub: climb in"))), Arr(((V)("tub")), ((V)("Bathe"))), Arr(((V)("tubout")), ((V)("Tub: climb out"))), Arr(((V)("showerin")), ((V)("Shower: step in"))), Arr(((V)("shower")), ((V)("Shower"))), Arr(((V)("showerout")), ((V)("Shower: step out"))), Arr(((V)("shake")), ((V)("Shake dry"))), Arr(((V)("sinkwash")), ((V)("Wash at sink"))), Arr(((V)("brush")), ((V)("Brush teeth"))))), Arr(((V)("Beach")), Arr(Arr(((V)("swimin")), ((V)("Swim: wade in"))), Arr(((V)("swim")), ((V)("Swim"))), Arr(((V)("swimout")), ((V)("Swim: climb out"))), Arr(((V)("splashin")), ((V)("Kiddie pool: in"))), Arr(((V)("splash")), ((V)("Pool splash"))), Arr(((V)("splashout")), ((V)("Kiddie pool: out"))), Arr(((V)("surf")), ((V)("Surf"))), Arr(((V)("fishing")), ((V)("Fish"))), Arr(((V)("sunin")), ((V)("Sunbathe: lie down"))), Arr(((V)("sun")), ((V)("Sunbathe"))), Arr(((V)("sunout")), ((V)("Sunbathe: get up"))), Arr(((V)("shellpick")), ((V)("Pick up shell"))))), Arr(((V)("House \u00b7 Walk & run")), Arr(Arr(((V)("~w90")), ((V)("Walk (side)"))), Arr(((V)("~w0")), ((V)("Walk (toward you)"))), Arr(((V)("~w180")), ((V)("Walk (away)"))), Arr(((V)("~w45")), ((V)("Walk (three-quarter)"))), Arr(((V)("~r90")), ((V)("Run (side)"))), Arr(((V)("~r0")), ((V)("Run (toward you)"))))));
HNEXT_20 = Lit(ref _sh[9], _ln[9], ((V)("sit")), ((V)("lounge")), ((V)("watch")), ((V)("pouf")), ((V)("bed")), ((V)("bedout")), ((V)("lie")), ((V)("lieout")), ((V)("bean")), ((V)("beanout")), ((V)("tub")), ((V)("shower")), ((V)("swim")), ((V)("splash")), ((V)("sun")), ((V)("cook")), ((V)("dine")), ((V)("toast")), ((V)("roast")), ((V)("swing")), ((V)("ride")), ((V)("bounce")), ((V)("dig")), ((V)("blocks")));
movesMemo_21 = NewObj(0).V;
mv_23 = NewObj(0).V;
LOOK_26 = Lit(ref _sh[10], _ln[10], ((V)(4D)), NewObj(0).V, V.Null);
auto_27 = Arr();
R_30 = GetC(G_8, "RiveRig", ref _ic233[172]);
if (Truthy(((R_30 is var _t567 && !Truthy(_t567) ? _t567 : (string.Equals(Typeof(GetC(R_30, "mount", ref _ic233[173])), "function") ? V.True : V.False)) is var _t568 && !Truthy(_t568) ? _t568 : (!(Truthy(GetC(R_30, "__unityLook", ref _ic233[174]))) ? V.True : V.False)))) {
rmount_31 = GetC(R_30, "mount", ref _ic233[175]);
SetC(R_30, "mount", Fn((V _self569, int _argc570, V host_576, V key_577, V o_578, V _a575, V[] _rest571) => {
MC[] _mc586 = _mc;
IC[] _ic583 = _ic;
V own_579 = default;
V oo_580 = default;
V k_581 = default;
V c_582 = default;
own_579 = (!(!(Truthy((o_578 is var _t584 && !Truthy(_t584) ? _t584 : (!GetC(o_578, "look", ref _ic583[176]).IsNullish ? V.True : V.False))))) ? V.True : V.False);
oo_580 = o_578;
if (!(Truthy(own_579))) {
oo_580 = NewObj(0).V;
if (Truthy(o_578)) {
{
foreach (V _k585 in ForInKeys(o_578)) {
k_581 = _k585;
SetK(oo_580, k_581, GetK(o_578, k_581));
}
}
}
SetC(oo_580, "look", Call(lookOf_28, V.Undef, key_577), ref _ic583[177]);
}
c_582 = InvokeC(rmount_31, "call", ref _mc586[48], _self569, host_576, key_577, oo_580);
if (Truthy((((!(Truthy(own_579)) ? V.True : V.False) is var _t587 && !Truthy(_t587) ? _t587 : c_582) is var _t588 && !Truthy(_t588) ? _t588 : GetC(c_582, "_I", ref _ic583[178])))) {
auto_27 = InvokeC(auto_27, "filter", ref _mc586[49], alive_29);
PushC(auto_27, ref _mc586[50], Lit(ref _sh[11], _ln[11], GetC(c_582, "_I", ref _ic583[179]), key_577));
}
return c_582;
return default;
}, 3, "", false), ref _ic233[180]);
SetC(R_30, "__unityLook", (true ? V.True : V.False), ref _ic233[181]);
if (Truthy(GetC(R_30, "setLook", ref _ic233[182]))) {
InvokeC(R_30, "setLook", ref _mc589[51], GetC(LOOK_26, "n", ref _ic233[183]));
}
}
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
