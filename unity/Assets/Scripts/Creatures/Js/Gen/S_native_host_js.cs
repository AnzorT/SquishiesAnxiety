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
_mc = NewMC(50);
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
MC[] _mc586 = _mc;
IC[] _ic230 = _ic;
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
MC[] _mc110 = _mc;
IC[] _ic80 = _ic;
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
V fk_77 = default;
V txt_78 = default;
V clean_79 = default;
if (Truthy(GetK(movesMemo_21, key_59))) {
return GetK(movesMemo_21, key_59);
}
RS_60 = GetC(G_8, "RiveRig", ref _ic80[1]);
if (((!(Truthy(RS_60)) || !(Truthy(GetC(RS_60, "GROUPS", ref _ic80[2])))) || !(Truthy(GetC(RS_60, "STATES", ref _ic80[3]))))) {
return ((V)(""));
}
ck_61 = (GetK((GetC(G_8, "SQ_ALIAS", ref _ic80[4]) is var _t81 && Truthy(_t81) ? _t81 : NewObj(0).V), key_59) is var _t82 && Truthy(_t82) ? _t82 : key_59);
HS_62 = (GetC(RS_60, "HS", ref _ic80[5]) is var _t83 && Truthy(_t83) ? _t83 : NewObj(0).V);
DK_63 = ((GetC(RS_60, "DESC", ref _ic80[6]) is var _t84 && !Truthy(_t84) ? _t84 : GetK(GetC(RS_60, "DESC", ref _ic80[7]), ck_61)) is var _t85 && Truthy(_t85) ? _t85 : NewObj(0).V);
C_64 = GetC(G_8, "SquishConfig", ref _ic80[8]);
on_65 = Fn((V _self86, int _argc87, V k_93, V _a90, V _a91, V _a92, V[] _rest88) => {
MC[] _mc95 = _mc;
IC[] _ic94 = _ic;
return (((!(Truthy(C_64)) || !(Truthy(GetC(C_64, "allowed", ref _ic94[9])))) ? V.True : V.False) is var _t96 && Truthy(_t96) ? _t96 : InvokeC(C_64, "allowed", ref _mc95[0], key_59, k_93));
return default;
}, 1, "", false);
has_66 = Fn((V _self97, int _argc98, V k_104, V _a101, V _a102, V _a103, V[] _rest99) => {
IC[] _ic105 = _ic;
return ((!(!(Truthy((GetK(GetC(RS_60, "STATES", ref _ic105[10]), ((V)(JsStrBuf.Begin().V(k_104).S("@").V(ck_61).End()))) is var _t107 && Truthy(_t107) ? _t107 : (GetK(GetC(RS_60, "STATES", ref _ic105[11]), k_104) is var _t106 && !Truthy(_t106) ? _t106 : (!SEqS(k_104, "idle_quirk") ? V.True : V.False)))))) ? V.True : V.False) is var _t108 && !Truthy(_t108) ? _t108 : Call(on_65, V.Undef, k_104));
return default;
}, 1, "", false);
@out_67 = Arr();
{
gi_68 = ((V)(0D));
while (true) {
if (!(Lt(gi_68, GetLen(GetC(RS_60, "GROUPS", ref _ic80[12]))))) break;
g_70 = GetK(GetC(RS_60, "GROUPS", ref _ic80[13]), gi_68);
it_71 = Arr();
if (Truthy((GetC(g_70, "only", ref _ic80[14]) is var _t111 && !Truthy(_t111) ? _t111 : (LtN(InvokeC(GetC(g_70, "only", ref _ic80[15]), "indexOf", ref _mc110[1], ck_61), 0D) ? V.True : V.False)))) {
goto _cont109;
}
{
j_69 = ((V)(0D));
while (true) {
if (!(Lt(j_69, GetLen(GetC(g_70, "items", ref _ic80[16]))))) break;
x_72 = GetK(GetC(g_70, "items", ref _ic80[17]), j_69);
if (!(Truthy(Call(has_66, V.Undef, GetI(x_72, 0))))) {
goto _cont112;
}
PushC(it_71, ref _mc110[2], Arr(GetI(x_72, 0), (Truthy(GetK(DK_63, GetI(x_72, 0))) ? GetI(GetK(DK_63, GetI(x_72, 0)), 0) : GetI(x_72, 1))));
_cont112: ;
PostInc(ref j_69, 1D);
}
}
if (Truthy(GetLen(it_71))) {
PushC(@out_67, ref _mc110[3], Arr(GetC(g_70, "name", ref _ic80[18]), it_71));
}
_cont109: ;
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
if ((!SEqS(InvokeC(k_76, "charAt", ref _mc110[4], ((V)(0D))), "~") && !(Truthy(((GetK(HS_62, ((V)(JsStrBuf.Begin().V(k_76).S("@").V(ck_61).End()))) is var _t115 && Truthy(_t115) ? _t115 : GetK(HS_62, k_76)) is var _t116 && !Truthy(_t116) ? _t116 : Call(on_65, V.Undef, k_76)))))) {
goto _cont114;
}
PushC(hi_74, ref _mc110[5], Arr(k_76, GetI(y_75, 1)));
_cont114: ;
PostInc(ref j_69, 1D);
}
}
if (Truthy(GetLen(hi_74))) {
PushC(@out_67, ref _mc110[6], Arr(GetI(h_73, 0), hi_74));
}
PostInc(ref gi_68, 1D);
}
}
fk_77 = InvokeC(((GetC(RS_60, "FIDK", ref _ic80[19]) is var _t126 && !Truthy(_t126) ? _t126 : GetK(GetC(RS_60, "FIDK", ref _ic80[20]), ck_61)) is var _t127 && Truthy(_t127) ? _t127 : Arr()), "filter", ref _mc110[8], Fn((V _self117, int _argc118, V n_124, V _a121, V _a122, V _a123, V[] _rest119) => {
MC[] _mc125 = _mc;
return InvokeC(NewRegExp(RX0, "^hf", ""), "test", ref _mc125[7], n_124);
return default;
}, 1, "", false));
if (Truthy(GetLen(fk_77))) {
PushC(@out_67, ref _mc110[10], Arr(((V)("House \u00b7 Stand-idle fidgets")), InvokeC(fk_77, "map", ref _mc110[9], FnTup((V _self128, int _argc129, V n_135, V i_136, V _a133, V _a134, V[] _rest130) => {
return new Tup(n_135, ((V)(JsStrBuf.Begin().S("Fidget ").V(Add(i_136, ((V)(1D)))).End())));
return default;
}, 2, "", false))));
}
txt_78 = Arr();
clean_79 = Fn((V _self137, int _argc138, V t_144, V _a141, V _a142, V _a143, V[] _rest139) => {
MC[] _mc145 = _mc;
return InvokeC(((V)(ToStrS(t_144))), "replace", ref _mc145[11], NewRegExp(RX1, "[\\t\\n]", "g"), ((V)(" ")));
return default;
}, 1, "", false);
{
gi_68 = ((V)(0D));
while (true) {
if (!(Lt(gi_68, GetLen(@out_67)))) break;
PushC(txt_78, ref _mc110[12], ((V)(JsStrBuf.Begin().S("G\t").V(Call(clean_79, V.Undef, GetI(GetK(@out_67, gi_68), 0))).End())));
{
j_69 = ((V)(0D));
while (true) {
if (!(Lt(j_69, GetLen(GetI(GetK(@out_67, gi_68), 1))))) break;
PushC(txt_78, ref _mc110[13], ((V)(JsStrBuf.Begin().S("M\t").V(GetI(GetK(GetI(GetK(@out_67, gi_68), 1), j_69), 0)).S("\t").V(Call(clean_79, V.Undef, GetI(GetK(GetI(GetK(@out_67, gi_68), 1), j_69), 1))).End())));
PostInc(ref j_69, 1D);
}
}
PostInc(ref gi_68, 1D);
}
}
return SetK(movesMemo_21, key_59, InvokeC(txt_78, "join", ref _mc110[14], ((V)("\n"))));
return default;
}, 1, "movesOf", false);
playMove_24 = Fn((V _self148, int _argc149, V id_155, V key_156, V k_157, V _a154, V[] _rest150) => {
MC[] _mc165 = _mc;
IC[] _ic163 = _ic;
V c_158 = default;
V i_159 = default;
V m_160 = default;
V q_161 = default;
c_158 = GetK(ctl_9, id_155);
i_159 = Call(I_18, V.Undef, id_155);
if (((!(Truthy(c_158)) || !(Truthy(i_159))) || !(Truthy(k_157)))) {
return default;
}
m_160 = (GetK(mv_23, id_155) is var _t162 && Truthy(_t162) ? _t162 : SetK(mv_23, id_155, Lit(ref _sh[0], _ln[0], NewObj(0).V, ((V)("idle")), V.Null, V.Null, (false ? V.True : V.False), key_156)));
if (Truthy(GetC(m_160, "walk", ref _ic163[21]))) {
{
foreach (V _k164 in ForInKeys(GetC(m_160, "E", ref _ic163[22]))) {
q_161 = _k164;
SetK(GetC(m_160, "E", ref _ic163[23]), q_161, ((V)(0D)));
}
}
if (SEq(GetC(i_159, "ext", ref _ic163[24]), GetC(m_160, "E", ref _ic163[25]))) {
SetC(i_159, "ext", GetC(m_160, "prev", ref _ic163[26]), ref _ic163[27]);
}
SetC(m_160, "walk", V.Null, ref _ic163[28]);
}
if (SEqS(InvokeC(k_157, "charAt", ref _mc165[15], ((V)(0D))), "~")) {
InvokeC(c_158, "play", ref _mc165[16], ((V)("idle")));
SetC(m_160, "prev", GetC(i_159, "ext", ref _ic163[29]), ref _ic163[30]);
SetC(m_160, "E", NewObj(0).V, ref _ic163[31]);
SetC(i_159, "ext", GetC(m_160, "E", ref _ic163[32]), ref _ic163[33]);
SetC(m_160, "walk", Lit(ref _sh[1], _ln[1], NewObj(0).V, ((V)(0D)), (SEqS(InvokeC(k_157, "charAt", ref _mc165[17], ((V)(1D))), "r") ? V.True : V.False), ((V)(ToNum(InvokeC(k_157, "slice", ref _mc165[18], ((V)(2D)))))), InvokeC(GetC(G_8, "performance", ref _ic163[34]), "now", ref _mc165[19])), ref _ic163[35]);
SetC(m_160, "act", k_157, ref _ic163[36]);
SetC(m_160, "last", V.Null, ref _ic163[37]);
} else {
SetC(m_160, "last", k_157, ref _ic163[38]);
SetC(m_160, "act", k_157, ref _ic163[39]);
SetC(m_160, "seen", (false ? V.True : V.False), ref _ic163[40]);
InvokeC(c_158, "play", ref _mc165[20], k_157);
}
Call(loop_25, V.Undef, id_155);
return default;
}, 3, "playMove", false);
loop_25 = Fn((V _self166, int _argc167, V id_173, V _a170, V _a171, V _a172, V[] _rest168) => {
MC[] _mc199 = _mc;
IC[] _ic176 = _ic;
V m_174 = default;
V tick_175 = default;
m_174 = GetK(mv_23, id_173);
if (Truthy(((!(Truthy(m_174)) ? V.True : V.False) is var _t177 && Truthy(_t177) ? _t177 : GetC(m_174, "loop", ref _ic176[41])))) {
return default;
}
if ((!(Truthy(GetC(m_174, "walk", ref _ic176[42]))) && !(Truthy(GetK(HNEXT_20, GetC(m_174, "last", ref _ic176[43])))))) {
return default;
}
SetC(m_174, "loop", (true ? V.True : V.False), ref _ic176[44]);
tick_175 = Fn((V _self178, int _argc179, V _a181, V _a182, V _a183, V _a184, V[] _rest180) => {
MC[] _mc194 = _mc;
IC[] _ic193 = _ic;
V c_185 = default;
V i_186 = default;
V W_187 = default;
V now_188 = default;
V dt_189 = default;
V E_190 = default;
V q_191 = default;
V nx_192 = default;
c_185 = GetK(ctl_9, id_173);
i_186 = Call(I_18, V.Undef, id_173);
if (!SEq(GetK(mv_23, id_173), m_174)) {
return default;
}
if ((!(Truthy(c_185)) || !(Truthy(i_186)))) {
DeleteK(mv_23, id_173);
return default;
}
W_187 = GetC(m_174, "walk", ref _ic193[45]);
if (Truthy(W_187)) {
now_188 = InvokeC(GetC(G_8, "performance", ref _ic193[46]), "now", ref _mc194[21]);
dt_189 = ((V)(Min(0.05, ((ToNum(now_188) - ToNum(GetC(W_187, "t", ref _ic193[47]))) / 1000D))));
SetC(W_187, "t", now_188, ref _ic193[48]);
E_190 = GetC(m_174, "E", ref _ic193[49]);
{
foreach (V _k195 in ForInKeys(E_190)) {
q_191 = _k195;
SetK(E_190, q_191, ((V)(0D)));
}
}
SetC(W_187, "w", ((V)(Min(1D, ToNum(Add(GetC(W_187, "w", ref _ic193[50]), ((V)((ToNum(dt_189) * 4D)))))))), ref _ic193[51]);
SetC(GetC(W_187, "st", ref _ic193[53]), "run", ((V)((Truthy(GetC(W_187, "run", ref _ic193[52])) ? 1D : 0D))), ref _ic193[54]);
if (Truthy(GetC(G_8, "HouseWalk", ref _ic193[55]))) {
try {
Invoke(GetC(G_8, "HouseWalk", ref _ic193[60]), "step", GetC(m_174, "key", ref _ic193[56]), GetC(W_187, "st", ref _ic193[57]), E_190, GetC(W_187, "w", ref _ic193[58]), dt_189, ((V)(1D)), GetC(W_187, "spin", ref _ic193[59]));
} catch (System.Exception _ex196) {
V e_197 = default;
e_197 = Caught(_ex196);

}
}
SetC(E_190, "spin", GetC(W_187, "spin", ref _ic193[61]), ref _ic193[62]);
} else {
if (Truthy((GetK(HNEXT_20, GetC(m_174, "last", ref _ic193[63])) is var _t198 && !Truthy(_t198) ? _t198 : GetC(i_186, "cur", ref _ic193[64])))) {
if (!SEqS(GetC(GetC(i_186, "cur", ref _ic193[65]), "name", ref _ic193[66]), "idle")) {
SetC(m_174, "seen", (true ? V.True : V.False), ref _ic193[67]);
} else {
if (Truthy(GetC(m_174, "seen", ref _ic193[68]))) {
nx_192 = GetK(HNEXT_20, GetC(m_174, "last", ref _ic193[69]));
SetC(m_174, "last", nx_192, ref _ic193[70]);
SetC(m_174, "act", nx_192, ref _ic193[71]);
SetC(m_174, "seen", (false ? V.True : V.False), ref _ic193[72]);
InvokeC(c_185, "play", ref _mc194[22], nx_192);
}
}
}
}
if ((!(Truthy(GetC(m_174, "walk", ref _ic193[73]))) && !(Truthy(GetK(HNEXT_20, GetC(m_174, "last", ref _ic193[74])))))) {
SetC(m_174, "loop", (false ? V.True : V.False), ref _ic193[75]);
return default;
}
InvokeC(G_8, "requestAnimationFrame", ref _mc194[23], tick_175);
return default;
}, 0, "", false);
InvokeC(G_8, "requestAnimationFrame", ref _mc199[24], tick_175);
return default;
}, 1, "loop", false);
lookOf_28 = Fn((V _self200, int _argc201, V key_207, V _a204, V _a205, V _a206, V[] _rest202) => {
MC[] _mc209 = _mc;
IC[] _ic208 = _ic;
if (Truthy((GetC(LOOK_26, "keys", ref _ic208[76]) is var _t210 && !Truthy(_t210) ? _t210 : (LtN(InvokeC(GetC(LOOK_26, "keys", ref _ic208[77]), "indexOf", ref _mc209[25], key_207), 0D) ? V.True : V.False)))) {
return ((V)(0D));
}
return (!GetK(GetC(LOOK_26, "over", ref _ic208[80]), key_207).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetK(GetC(LOOK_26, "over", ref _ic208[78]), key_207))) | ToInt32(0D))))))) : GetC(LOOK_26, "n", ref _ic208[79]));
return default;
}, 1, "lookOf", false);
alive_29 = Fn((V _self211, int _argc212, V r_218, V _a215, V _a216, V _a217, V[] _rest213) => {
IC[] _ic220 = _ic;
V s_219 = default;
s_219 = GetC(GetC(r_218, "I", ref _ic220[81]), "shadow", ref _ic220[82]);
return ((!(Truthy(s_219)) ? V.True : V.False) is var _t221 && Truthy(_t221) ? _t221 : GetC(s_219, "isConnected", ref _ic220[83]));
return default;
}, 1, "alive", false);
ctl_9 = NewObj(0).V;
ext_10 = NewObj(0).V;
walk_11 = NewObj(0).V;
park_12 = NewObj(0).V;
els_13 = NewObj(0).V;
EIO_14 = Fn((V _self222, int _argc223, V t_229, V _a226, V _a227, V _a228, V[] _rest224) => {
return ((V)((LtN(t_229, 0.5) ? ((2D * ToNum(t_229)) * ToNum(t_229)) : (1D - (Pow((((-2D) * ToNum(t_229)) + 2D), 2D) / 2D)))));
return default;
}, 1, "", false);
mount_15 = GetC(GetC(G_8, "__live", ref _ic230[84]), "mount", ref _ic230[85]);
SetC(GetC(G_8, "__live", ref _ic230[92]), "mount", Fn((V _self231, int _argc232, V key_238, V _a235, V _a236, V _a237, V[] _rest233) => {
IC[] _ic241 = _ic;
V id_239 = default;
V b_240 = default;
id_239 = Call(mount_15, V.Undef, key_238);
b_240 = GetC(GetC(GetC(G_8, "document", ref _ic241[86]), "body", ref _ic241[87]), "childNodes", ref _ic241[88]);
SetK(ctl_9, id_239, (GetC(G_8, "RiveRig", ref _ic241[89]) is var _t242 && !Truthy(_t242) ? _t242 : GetC(GetC(G_8, "RiveRig", ref _ic241[90]), "_last", ref _ic241[91])));
SetK(els_13, id_239, GetIdx(b_240, (ToNum(GetLen(b_240)) - 1D)));
return id_239;
return default;
}, 1, "", false), ref _ic230[93]);
unmount_17 = GetC(GetC(G_8, "__live", ref _ic230[94]), "unmount", ref _ic230[95]);
SetC(GetC(G_8, "__live", ref _ic230[96]), "unmount", Fn((V _self243, int _argc244, V id_250, V _a247, V _a248, V _a249, V[] _rest245) => {
DeleteK(ctl_9, id_250);
DeleteK(ext_10, id_250);
DeleteK(walk_11, id_250);
DeleteK(park_12, id_250);
DeleteK(els_13, id_250);
DeleteK(mv_23, id_250);
return Call(unmount_17, V.Undef, id_250);
return default;
}, 1, "", false), ref _ic230[97]);
SetC(G_8, "__native", Lit(ref _sh[8], _ln[8], Fn((V _self251, int _argc252, V id_258, V _a255, V _a256, V _a257, V[] _rest253) => {
return (GetK(ctl_9, id_258) is var _t259 && Truthy(_t259) ? _t259 : V.Null);
return default;
}, 1, "ctl", false), Fn((V _self260, int _argc261, V id_267, V _a264, V _a265, V _a266, V[] _rest262) => {
return (GetK(els_13, id_267) is var _t268 && Truthy(_t268) ? _t268 : V.Null);
return default;
}, 1, "host", false), Fn((V _self269, int _argc270, V id_276, V o_277, V _a274, V _a275, V[] _rest271) => {
MC[] _mc283 = _mc;
IC[] _ic282 = _ic;
V c_278 = default;
V h_279 = default;
V k_280 = default;
V k2_281 = default;
c_278 = GetK(ctl_9, id_276);
if (!(Truthy(c_278))) {
return default;
}
h_279 = GetK(ext_10, id_276);
if (!(Truthy(h_279))) {
h_279 = SetK(ext_10, id_276, NewObj(0).V);
if (Truthy(GetC(c_278, "ext", ref _ic282[98]))) {
InvokeC(c_278, "ext", ref _mc283[26], h_279);
}
}
{
foreach (V _k284 in ForInKeys(h_279)) {
k_280 = _k284;
SetK(h_279, k_280, ((V)(0D)));
}
}
{
foreach (V _k285 in ForInKeys(o_277)) {
k2_281 = _k285;
SetK(h_279, k2_281, GetK(o_277, k2_281));
}
}
return default;
}, 2, "ext", false), Fn((V _self286, int _argc287, V id_293, V _a290, V _a291, V _a292, V[] _rest288) => {
MC[] _mc295 = _mc;
IC[] _ic294 = _ic;
return InvokeC(GV("JSON", ref _ic294[100]), "parse", ref _mc295[28], InvokeC(GetC(G_8, "__live", ref _ic294[99]), "events", ref _mc295[27], id_293));
return default;
}, 1, "events", false), Fn((V _self296, int _argc297, V id_303, V key_304, V w_305, V dt_306, V[] _rest298) => {
IC[] _ic312 = _ic;
V i_308 = default;
V s_309 = default;
V k_310 = default;
V spin_307 = default;
spin_307 = (_argc297 > 4 ? _rest298[0] : V.Undef);
i_308 = Call(I_18, V.Undef, id_303);
if (!(Truthy(i_308))) {
return default;
}
s_309 = (GetK(walk_11, id_303) is var _t311 && Truthy(_t311) ? _t311 : SetK(walk_11, id_303, Lit(ref _sh[2], _ln[2], NewObj(0).V, NewObj(0).V)));
if (!SEq(GetC(i_308, "ext", ref _ic312[101]), GetC(s_309, "E", ref _ic312[102]))) {
SetC(i_308, "ext", GetC(s_309, "E", ref _ic312[103]), ref _ic312[104]);
}
{
foreach (V _k313 in ForInKeys(GetC(s_309, "E", ref _ic312[105]))) {
k_310 = _k313;
SetK(GetC(s_309, "E", ref _ic312[106]), k_310, ((V)(0D)));
}
}
if (Truthy(((GtN(w_305, 0D) ? V.True : V.False) is var _t314 && !Truthy(_t314) ? _t314 : GetC(G_8, "HouseWalk", ref _ic312[107])))) {
try {
Invoke(GetC(G_8, "HouseWalk", ref _ic312[110]), "step", key_304, GetC(s_309, "ws", ref _ic312[108]), GetC(s_309, "E", ref _ic312[109]), w_305, dt_306, ((V)(1D)), spin_307);
} catch (System.Exception _ex315) {
V e_316 = default;
e_316 = Caught(_ex315);

}
}
return default;
}, 5, "walkStep", false), Fn((V _self317, int _argc318, V id_324, V kind_325, V at_326, V x_327, V[] _rest319) => {
MC[] _mc335 = _mc;
IC[] _ic332 = _ic;
V i_330 = default;
V p_331 = default;
V y_328 = default;
V n_329 = default;
y_328 = (_argc318 > 4 ? _rest319[0] : V.Undef);
n_329 = (_argc318 > 5 ? _rest319[1] : V.Undef);
i_330 = Call(I_18, V.Undef, id_324);
if ((!(Truthy(i_330)) || !(Truthy(GetC(GetC(G_8, "RiveRig", ref _ic332[111]), "emit", ref _ic332[112]))))) {
return default;
}
p_331 = (Truthy(at_326) ? ((GetC(i_330, "W", ref _ic332[113]) is var _t333 && !Truthy(_t333) ? _t333 : GetK(GetC(i_330, "W", ref _ic332[114]), at_326)) is var _t334 && Truthy(_t334) ? _t334 : Arr(((V)(50D)), ((V)(50D)))) : Arr(x_327, y_328));
InvokeC(GetC(G_8, "RiveRig", ref _ic332[115]), "emit", ref _mc335[29], i_330, kind_325, p_331, (GtN(n_329, 0D) ? n_329 : ((V)(0D))));
return default;
}, 6, "emit", false), Fn((V _self336, int _argc337, V id_343, V key_344, V enter_345, V _a342, V[] _rest338) => {
IC[] _ic356 = _ic;
V i_346 = default;
V c_347 = default;
V HW_348 = default;
V E_349 = default;
V ws_350 = default;
V prev_351 = default;
V ph_352 = default;
V turn_353 = default;
V walkMs_354 = default;
V dir_355 = default;
i_346 = Call(I_18, V.Undef, id_343);
c_347 = GetK(ctl_9, id_343);
if (!(Truthy(i_346))) {
return default;
}
HW_348 = GetC(G_8, "HouseWalk", ref _ic356[116]);
E_349 = NewObj(0).V;
ws_350 = NewObj(0).V;
prev_351 = GetC(i_346, "ext", ref _ic356[117]);
ph_352 = ((V)(0D));
turn_353 = ((V)((Truthy(enter_345) ? 380D : 340D)));
walkMs_354 = ((V)((Truthy(enter_345) ? 2300D : 2100D)));
dir_355 = ((V)((Truthy(enter_345) ? (-90D) : 90D)));
SetK(park_12, id_343, Fn((V _self357, int _argc358, V now_364, V _a361, V _a362, V _a363, V[] _rest359) => {
MC[] _mc369 = _mc;
IC[] _ic370 = _ic;
V tt_365 = default;
V w_366 = default;
V k_367 = default;
V k2_368 = default;
if (SEqN(ph_352, 0D)) {
InvokeC(c_347, "play", ref _mc369[30], ((V)("idle")));
ph_352 = ((V)(1D));
}
if (Lt(now_364, turn_353)) {
SetC(i_346, "spinOff", ((V)((ToNum(dir_355) * ToNum(Call(EIO_14, V.Undef, ((V)((ToNum(now_364) / ToNum(turn_353))))))))), ref _ic370[118]);
return default;
}
if (Lt(now_364, Add(turn_353, walkMs_354))) {
if (!SEq(GetC(i_346, "ext", ref _ic370[119]), E_349)) {
SetC(i_346, "ext", E_349, ref _ic370[120]);
}
tt_365 = ((V)(((ToNum(now_364) - ToNum(turn_353)) / ToNum(walkMs_354))));
w_366 = ((V)(Min(1D, (ToNum(tt_365) / 0.08), ((1D - ToNum(tt_365)) / 0.1))));
{
foreach (V _k371 in ForInKeys(E_349)) {
k_367 = _k371;
SetK(E_349, k_367, ((V)(0D)));
}
}
try {
Invoke(HW_348, "step", key_344, ws_350, E_349, ((V)(Max(0D, ToNum(w_366)))), ((V)(0.016)), ((V)(1D)), dir_355);
} catch (System.Exception _ex372) {
V e_373 = default;
e_373 = Caught(_ex372);

}
SetC(i_346, "spinOff", dir_355, ref _ic370[121]);
return default;
}
if (SEq(GetC(i_346, "ext", ref _ic370[122]), E_349)) {
{
foreach (V _k374 in ForInKeys(E_349)) {
k2_368 = _k374;
SetK(E_349, k2_368, ((V)(0D)));
}
}
SetC(i_346, "ext", prev_351, ref _ic370[123]);
}
if (Lt(now_364, Add(((V)((2D * ToNum(turn_353)))), walkMs_354))) {
SetC(i_346, "spinOff", ((V)((ToNum(dir_355) * (1D - ToNum(Call(EIO_14, V.Undef, ((V)((((ToNum(now_364) - ToNum(turn_353)) - ToNum(walkMs_354)) / ToNum(turn_353)))))))))), ref _ic370[124]);
return default;
}
if (SEqN(ph_352, 1D)) {
SetC(i_346, "spinOff", ((V)(0D)), ref _ic370[125]);
InvokeC(c_347, "play", ref _mc369[31], ((V)("happy")));
ph_352 = ((V)(2D));
DeleteK(park_12, id_343);
}
return default;
}, 1, "", false));
return default;
}, 3, "parkStart", false), Fn((V _self375, int _argc376, V id_382, V ms_383, V _a380, V _a381, V[] _rest377) => {
if (Truthy(GetK(park_12, id_382))) {
InvokeK(park_12, id_382, ms_383);
}
return default;
}, 2, "parkStep", false), Fn((V _self384, int _argc385, V id_391, V type_392, V x_393, V y_394, V[] _rest386) => {
MC[] _mc412 = _mc;
IC[] _ic397 = _ic;
V el_395 = default;
V w_396 = default;
el_395 = Call(hostEl_16, V.Undef, id_391);
if (!(Truthy(el_395))) {
return default;
}
SetC(el_395, "__rect", Lit(ref _sh[3], _ln[3], ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(100D))), ref _ic397[126]);
w_396 = GetC(el_395, "firstChild", ref _ic397[127]);
if (!(Truthy(w_396))) {
return default;
}
InvokeC(w_396, "dispatchEvent", ref _mc412[32], Lit(ref _sh[4], _ln[4], type_392, x_393, y_394, ((V)(1D)), Fn((V _self398, int _argc399, V _a401, V _a402, V _a403, V _a404, V[] _rest400) => {

return default;
}, 0, "preventDefault", false), Fn((V _self405, int _argc406, V _a408, V _a409, V _a410, V _a411, V[] _rest407) => {

return default;
}, 0, "stopPropagation", false)));
return default;
}, 4, "pointer", false), Fn((V _self413, int _argc414, V id_420, V _a417, V _a418, V _a419, V[] _rest415) => {
MC[] _mc423 = _mc;
IC[] _ic422 = _ic;
V i_421 = default;
i_421 = Call(I_18, V.Undef, id_420);
if (Truthy(i_421)) {
SetC(i_421, "press", (true ? V.True : V.False), ref _ic422[128]);
SetC(i_421, "pressT", InvokeC(GetC(G_8, "performance", ref _ic422[129]), "now", ref _mc423[33]), ref _ic422[130]);
}
return default;
}, 1, "press", false), Fn((V _self424, int _argc425, V id_431, V json_432, V _a429, V _a430, V[] _rest426) => {
MC[] _mc436 = _mc;
IC[] _ic434 = _ic;
V c_433 = default;
c_433 = GetK(ctl_9, id_431);
if (Truthy((c_433 is var _t435 && !Truthy(_t435) ? _t435 : GetC(c_433, "light", ref _ic434[131])))) {
InvokeC(c_433, "light", ref _mc436[35], (Truthy(json_432) ? InvokeC(GV("JSON", ref _ic434[132]), "parse", ref _mc436[34], json_432) : V.Null));
}
return default;
}, 2, "light", false), Fn((V _self437, int _argc438, V id_444, V _a441, V _a442, V _a443, V[] _rest439) => {
MC[] _mc452 = _mc;
IC[] _ic450 = _ic;
V c_445 = default;
V i_446 = default;
V el_447 = default;
V svg_448 = default;
V b_449 = default;
c_445 = GetK(ctl_9, id_444);
i_446 = Call(I_18, V.Undef, id_444);
el_447 = GetK(els_13, id_444);
if ((!(Truthy(c_445)) || !(Truthy(el_447)))) {
return V.Null;
}
if (Truthy((GetC(i_446, "generic", ref _ic450[133]) is var _t451 && !Truthy(_t451) ? _t451 : (!(Truthy(GetC(i_446, "ready", ref _ic450[134]))) ? V.True : V.False)))) {
return V.Null;
}
if (!(Truthy(GetC(G_8, "__heroPre", ref _ic450[135])))) {
SetC(G_8, "__heroPre", ((V)(1D)), ref _ic450[136]);
Object_assign(GetC(GetC(G_8, "RiveRig", ref _ic450[137]), "PRE", ref _ic450[138]), Lit(ref _sh[7], _ln[7], Lit(ref _sh[5], _ln[5], ((V)(8D)), ((V)(26D)), ((V)((-5D))), ((V)(10D)), ((V)(650D)), Arr(((V)(1.4)), ((V)(2.6))), Arr(((V)("#ffffff")), ((V)("#fff6e6")), ((V)("#f6e2c4"))), ((V)("dot"))), Lit(ref _sh[6], _ln[6], ((V)(8D)), ((V)(34D)), ((V)((-14D))), ((V)(0D)), ((V)(800D)), Arr(((V)(2.2)), ((V)(3.8))), Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5"))), ((V)("star")))));
}
InvokeC(c_445, "_pose", ref _mc452[36], ((V)("idle")), ((V)(0D)));
svg_448 = InvokeC(el_447, "querySelector", ref _mc452[37], ((V)("svg")));
b_449 = V.Null;
try {
b_449 = (svg_448 is var _t453 && !Truthy(_t453) ? _t453 : InvokeC(svg_448, "getBBox", ref _mc452[38]));
} catch (System.Exception _ex454) {
V e_455 = default;
e_455 = Caught(_ex454);

}
if ((!(Truthy(b_449)) || !(GtN(GetC(b_449, "width", ref _ic450[139]), 1D)))) {
return V.Null;
}
return Arr(GetC(b_449, "x", ref _ic450[140]), GetC(b_449, "y", ref _ic450[141]), GetC(b_449, "width", ref _ic450[142]), GetC(b_449, "height", ref _ic450[143]));
return default;
}, 1, "restBox", false), Fn((V _self456, int _argc457, V id_463, V _a460, V _a461, V _a462, V[] _rest458) => {
IC[] _ic465 = _ic;
V i_464 = default;
i_464 = Call(I_18, V.Undef, id_463);
return (Truthy((i_464 is var _t466 && !Truthy(_t466) ? _t466 : GetC(i_464, "cur", ref _ic465[146]))) ? GetC(GetC(i_464, "cur", ref _ic465[144]), "name", ref _ic465[145]) : V.Null);
return default;
}, 1, "state", false), Fn((V _self467, int _argc468, V id_474, V deg_475, V _a472, V _a473, V[] _rest469) => {
IC[] _ic477 = _ic;
V i_476 = default;
i_476 = Call(I_18, V.Undef, id_474);
if (Truthy(i_476)) {
SetC(i_476, "spinOff", deg_475, ref _ic477[147]);
}
return default;
}, 2, "spinOff", false), Fn((V _self478, int _argc479, V n_485, V over_486, V keys_487, V _a484, V[] _rest480) => {
MC[] _mc489 = _mc;
IC[] _ic488 = _ic;
SetC(LOOK_26, "n", ((V)((n_485.IsNullish ? 4D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(n_485)) | ToInt32(0D)))))))), ref _ic488[148]);
SetC(LOOK_26, "over", (Truthy(over_486) ? (InvokeC(GV("JSON", ref _ic488[149]), "parse", ref _mc489[39], over_486) is var _t490 && Truthy(_t490) ? _t490 : NewObj(0).V) : NewObj(0).V), ref _ic488[150]);
SetC(LOOK_26, "keys", (Truthy(keys_487) ? InvokeC(GV("JSON", ref _ic488[151]), "parse", ref _mc489[40], keys_487) : V.Null), ref _ic488[152]);
auto_27 = InvokeC(auto_27, "filter", ref _mc489[41], alive_29);
InvokeC(auto_27, "forEach", ref _mc489[42], Fn((V _self491, int _argc492, V r_498, V _a495, V _a496, V _a497, V[] _rest493) => {
IC[] _ic499 = _ic;
SetC(GetC(r_498, "I", ref _ic499[154]), "lookM", Call(lookOf_28, V.Undef, GetC(r_498, "key", ref _ic499[153])), ref _ic499[155]);
return default;
}, 1, "", false));
if (Truthy((GetC(G_8, "RiveRig", ref _ic488[156]) is var _t500 && !Truthy(_t500) ? _t500 : GetC(GetC(G_8, "RiveRig", ref _ic488[157]), "setLook", ref _ic488[158])))) {
InvokeC(GetC(G_8, "RiveRig", ref _ic488[160]), "setLook", ref _mc489[43], GetC(LOOK_26, "n", ref _ic488[159]));
}
return default;
}, 3, "looks", false), Fn((V _self501, int _argc502, V key_508, V _a505, V _a506, V _a507, V[] _rest503) => {
return Call(lookOf_28, V.Undef, key_508);
return default;
}, 1, "lookOf", false), Fn((V _self509, int _argc510, V id_516, V n_517, V _a514, V _a515, V[] _rest511) => {
MC[] _mc531 = _mc;
IC[] _ic520 = _ic;
V c_518 = default;
V i_519 = default;
c_518 = GetK(ctl_9, id_516);
i_519 = (c_518 is var _t521 && !Truthy(_t521) ? _t521 : GetC(c_518, "_I", ref _ic520[161]));
if (!(Truthy(i_519))) {
return default;
}
auto_27 = InvokeC(auto_27, "filter", ref _mc531[44], Fn((V _self522, int _argc523, V r_529, V _a526, V _a527, V _a528, V[] _rest524) => {
IC[] _ic530 = _ic;
return (!SEq(GetC(r_529, "I", ref _ic530[162]), i_519) ? V.True : V.False);
return default;
}, 1, "", false));
SetC(i_519, "lookM", ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(n_517)) | ToInt32(0D))))))), ref _ic520[163]);
if (Truthy(GetC(c_518, "light", ref _ic520[164]))) {
InvokeC(c_518, "light", ref _mc531[45], (GetC(i_519, "sceneL", ref _ic520[165]) is var _t532 && Truthy(_t532) ? _t532 : V.Null));
}
return default;
}, 2, "look", false), Fn((V _self533, int _argc534, V key_540, V _a537, V _a538, V _a539, V[] _rest535) => {
return Call(movesOf_22, V.Undef, key_540);
return default;
}, 1, "moves", false), Fn((V _self541, int _argc542, V id_548, V key_549, V k_550, V _a547, V[] _rest543) => {
Call(playMove_24, V.Undef, id_548, key_549, k_550);
return default;
}, 3, "playMove", false), Fn((V _self551, int _argc552, V id_558, V _a555, V _a556, V _a557, V[] _rest553) => {
IC[] _ic561 = _ic;
V m_559 = default;
V i_560 = default;
m_559 = GetK(mv_23, id_558);
i_560 = Call(I_18, V.Undef, id_558);
if ((!(Truthy(m_559)) || !(Truthy(i_560)))) {
return ((V)("idle"));
}
return (Truthy(GetC(m_559, "walk", ref _ic561[170])) ? GetC(m_559, "act", ref _ic561[166]) : ((GetC(i_560, "cur", ref _ic561[167]) is var _t562 && !Truthy(_t562) ? _t562 : GetC(GetC(i_560, "cur", ref _ic561[168]), "name", ref _ic561[169])) is var _t563 && Truthy(_t563) ? _t563 : ((V)("idle"))));
return default;
}, 1, "moveNow", false)), ref _ic230[171]);
HG_19 = Arr(Arr(((V)("House \u00b7 Sitting")), Arr(Arr(((V)("sitdown")), ((V)("Sit down"))), Arr(((V)("sit")), ((V)("Sit"))), Arr(((V)("standup")), ((V)("Stand up"))), Arr(((V)("sitdown_lounge")), ((V)("Sit down to lounge"))), Arr(((V)("lounge")), ((V)("Lounge"))), Arr(((V)("sitdown_watch")), ((V)("Sit down for TV"))), Arr(((V)("watch")), ((V)("Watch TV"))), Arr(((V)("snuggleL")), ((V)("Snuggle (left seat)"))), Arr(((V)("snuggleR")), ((V)("Snuggle (right seat)"))), Arr(((V)("poufin")), ((V)("Pouf: hop on"))), Arr(((V)("pouf")), ((V)("Pouf: bounce"))), Arr(((V)("poufout")), ((V)("Pouf: hop off"))))), Arr(((V)("House \u00b7 Bedtime")), Arr(Arr(((V)("bedin")), ((V)("Bed: climb in"))), Arr(((V)("bed")), ((V)("Bed: sleep"))), Arr(((V)("bedwake")), ((V)("Bed: wake up"))), Arr(((V)("bedout")), ((V)("Bed: climb out"))), Arr(((V)("liein")), ((V)("Lie down"))), Arr(((V)("lie")), ((V)("Lie and sleep"))), Arr(((V)("liewake")), ((V)("Lie: wake up"))), Arr(((V)("lieout")), ((V)("Lie: get up"))), Arr(((V)("beanin")), ((V)("Beanbag: sink in"))), Arr(((V)("bean")), ((V)("Beanbag nap"))), Arr(((V)("beanwake")), ((V)("Beanbag: wake up"))), Arr(((V)("beanout")), ((V)("Beanbag: get out"))))), Arr(((V)("House \u00b7 Bathroom & water")), Arr(Arr(((V)("tubin")), ((V)("Tub: climb in"))), Arr(((V)("tub")), ((V)("Bathe"))), Arr(((V)("tubout")), ((V)("Tub: climb out"))), Arr(((V)("showerin")), ((V)("Shower: step in"))), Arr(((V)("shower")), ((V)("Shower"))), Arr(((V)("showerout")), ((V)("Shower: step out"))), Arr(((V)("shake")), ((V)("Shake dry"))), Arr(((V)("sinkwash")), ((V)("Wash at sink"))), Arr(((V)("brush")), ((V)("Brush teeth"))), Arr(((V)("swimin")), ((V)("Swim: wade in"))), Arr(((V)("swim")), ((V)("Swim"))), Arr(((V)("swimout")), ((V)("Swim: climb out"))), Arr(((V)("splashin")), ((V)("Kiddie pool: in"))), Arr(((V)("splash")), ((V)("Pool splash"))), Arr(((V)("splashout")), ((V)("Kiddie pool: out"))), Arr(((V)("surf")), ((V)("Surf"))), Arr(((V)("fishing")), ((V)("Fish"))), Arr(((V)("sunin")), ((V)("Sunbathe: lie down"))), Arr(((V)("sun")), ((V)("Sunbathe"))), Arr(((V)("sunout")), ((V)("Sunbathe: get up"))), Arr(((V)("shellpick")), ((V)("Pick up shell"))))), Arr(((V)("House \u00b7 Kitchen")), Arr(Arr(((V)("fridge")), ((V)("Fridge rummage"))), Arr(((V)("cookin")), ((V)("Cook: step up"))), Arr(((V)("cook")), ((V)("Cook"))), Arr(((V)("bowl")), ((V)("Eat from bowl"))), Arr(((V)("dinein")), ((V)("Table: sit down"))), Arr(((V)("dine")), ((V)("Eat at table"))), Arr(((V)("dineout")), ((V)("Table: get up"))), Arr(((V)("dishes")), ((V)("Wash dishes"))), Arr(((V)("toastwait")), ((V)("Toaster: wait"))), Arr(((V)("toast")), ((V)("Toaster: catch toast"))), Arr(((V)("grill")), ((V)("Grill"))), Arr(((V)("roastin")), ((V)("Bonfire: sit down"))), Arr(((V)("roast")), ((V)("Roast marshmallow"))), Arr(((V)("roastout")), ((V)("Bonfire: get up"))))), Arr(((V)("House \u00b7 Play")), Arr(Arr(((V)("swingin")), ((V)("Swing: get on"))), Arr(((V)("swing")), ((V)("Swing"))), Arr(((V)("swingout")), ((V)("Swing: hop off"))), Arr(((V)("ridein")), ((V)("Rocking horse: get on"))), Arr(((V)("ride")), ((V)("Rocking horse"))), Arr(((V)("rideout")), ((V)("Rocking horse: get off"))), Arr(((V)("slide")), ((V)("Slide"))), Arr(((V)("bouncein")), ((V)("Trampoline: climb on"))), Arr(((V)("bounce")), ((V)("Trampoline"))), Arr(((V)("bounceout")), ((V)("Trampoline: get off"))), Arr(((V)("digin")), ((V)("Sand: sit down"))), Arr(((V)("dig")), ((V)("Dig / build sand"))), Arr(((V)("digout")), ((V)("Sand: get up"))), Arr(((V)("blocksin")), ((V)("Blocks: sit down"))), Arr(((V)("blocks")), ((V)("Stack blocks"))), Arr(((V)("blocksout")), ((V)("Blocks: get up"))), Arr(((V)("water")), ((V)("Water plants"))), Arr(((V)("kick")), ((V)("Kick ball"))))), Arr(((V)("House \u00b7 Games")), Arr(Arr(((V)("g_goal")), ((V)("Soccer goal"))), Arr(((V)("g_keep")), ((V)("Goalkeeper"))), Arr(((V)("g_hoop")), ((V)("Basketball hoop"))), Arr(((V)("g_golf")), ((V)("Putting green"))), Arr(((V)("g_dome")), ((V)("Climbing dome"))), Arr(((V)("g_agility")), ((V)("Agility course"))), Arr(((V)("g_bocce")), ((V)("Bocce / ping-pong"))), Arr(((V)("g_pong")), ((V)("Pong"))), Arr(((V)("g_tether")), ((V)("Tetherball"))), Arr(((V)("g_villa")), ((V)("Pet villa"))), Arr(((V)("g_cornhole")), ((V)("Cornhole"))), Arr(((V)("g_hop")), ((V)("Hopscotch"))), Arr(((V)("g_shoe")), ((V)("Horseshoes"))), Arr(((V)("g_tunnel")), ((V)("Tunnel"))), Arr(((V)("g_frisbee")), ((V)("Frisbee"))), Arr(((V)("g_cheer")), ((V)("Cheering spectator"))), Arr(((V)("pinball")), ((V)("Pinball"))), Arr(((V)("dancecab")), ((V)("Dance cabinet"))), Arr(((V)("hockey")), ((V)("Air hockey"))), Arr(((V)("billiards")), ((V)("Billiards"))))), Arr(((V)("House \u00b7 Stage & club")), Arr(Arr(((V)("perform")), ((V)("Stage: sing"))), Arr(((V)("dj")), ((V)("DJ booth"))))), Arr(((V)("House \u00b7 Walk & run")), Arr(Arr(((V)("~w90")), ((V)("Walk (side)"))), Arr(((V)("~w0")), ((V)("Walk (toward you)"))), Arr(((V)("~w180")), ((V)("Walk (away)"))), Arr(((V)("~w45")), ((V)("Walk (three-quarter)"))), Arr(((V)("~r90")), ((V)("Run (side)"))), Arr(((V)("~r0")), ((V)("Run (toward you)"))))));
HNEXT_20 = Lit(ref _sh[9], _ln[9], ((V)("sit")), ((V)("lounge")), ((V)("watch")), ((V)("pouf")), ((V)("bed")), ((V)("bedout")), ((V)("lie")), ((V)("lieout")), ((V)("bean")), ((V)("beanout")), ((V)("tub")), ((V)("shower")), ((V)("swim")), ((V)("splash")), ((V)("sun")), ((V)("cook")), ((V)("dine")), ((V)("toast")), ((V)("roast")), ((V)("swing")), ((V)("ride")), ((V)("bounce")), ((V)("dig")), ((V)("blocks")));
movesMemo_21 = NewObj(0).V;
mv_23 = NewObj(0).V;
LOOK_26 = Lit(ref _sh[10], _ln[10], ((V)(4D)), NewObj(0).V, V.Null);
auto_27 = Arr();
R_30 = GetC(G_8, "RiveRig", ref _ic230[172]);
if (Truthy(((R_30 is var _t564 && !Truthy(_t564) ? _t564 : (string.Equals(Typeof(GetC(R_30, "mount", ref _ic230[173])), "function") ? V.True : V.False)) is var _t565 && !Truthy(_t565) ? _t565 : (!(Truthy(GetC(R_30, "__unityLook", ref _ic230[174]))) ? V.True : V.False)))) {
rmount_31 = GetC(R_30, "mount", ref _ic230[175]);
SetC(R_30, "mount", Fn((V _self566, int _argc567, V host_573, V key_574, V o_575, V _a572, V[] _rest568) => {
MC[] _mc583 = _mc;
IC[] _ic580 = _ic;
V own_576 = default;
V oo_577 = default;
V k_578 = default;
V c_579 = default;
own_576 = (!(!(Truthy((o_575 is var _t581 && !Truthy(_t581) ? _t581 : (!GetC(o_575, "look", ref _ic580[176]).IsNullish ? V.True : V.False))))) ? V.True : V.False);
oo_577 = o_575;
if (!(Truthy(own_576))) {
oo_577 = NewObj(0).V;
if (Truthy(o_575)) {
{
foreach (V _k582 in ForInKeys(o_575)) {
k_578 = _k582;
SetK(oo_577, k_578, GetK(o_575, k_578));
}
}
}
SetC(oo_577, "look", Call(lookOf_28, V.Undef, key_574), ref _ic580[177]);
}
c_579 = InvokeC(rmount_31, "call", ref _mc583[46], _self566, host_573, key_574, oo_577);
if (Truthy((((!(Truthy(own_576)) ? V.True : V.False) is var _t584 && !Truthy(_t584) ? _t584 : c_579) is var _t585 && !Truthy(_t585) ? _t585 : GetC(c_579, "_I", ref _ic580[178])))) {
auto_27 = InvokeC(auto_27, "filter", ref _mc583[47], alive_29);
PushC(auto_27, ref _mc583[48], Lit(ref _sh[11], _ln[11], GetC(c_579, "_I", ref _ic580[179]), key_574));
}
return c_579;
return default;
}, 3, "", false), ref _ic230[180]);
SetC(R_30, "__unityLook", (true ? V.True : V.False), ref _ic230[181]);
if (Truthy(GetC(R_30, "setLook", ref _ic230[182]))) {
InvokeC(R_30, "setLook", ref _mc586[49], GetC(LOOK_26, "n", ref _ic230[183]));
}
}
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
