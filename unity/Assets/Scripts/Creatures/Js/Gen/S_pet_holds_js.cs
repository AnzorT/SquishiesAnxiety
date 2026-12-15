// pet-holds.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_pet_holds_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("[LR]$", "");
_ic = NewIC(145);
_mc = NewMC(178);
_sh = new Shape[115];
_ln = new string[][] {
new string[] { "x" },
new string[] { "x" },
new string[] { "head", "ear", "cheek", "nose", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "cheek", "nose", "belly", "side", "foot", "tail" },
new string[] { "press", "hold", "noBlink" },
new string[] { "press", "breakAt", "noBlink" },
new string[] { "close", "sqz", "cross", "hap", "smile", "blush", "winkL", "winkR", "wide", "sl", "frown", "red", "puff", "open", "mw" },
new string[] { "x" },
new string[] { "open", "puff" },
new string[] { "armL", "armR", "hap", "smile" },
new string[] { "sl", "frown", "red", "puff", "hap", "smile", "hyaw", "lx", "pitch", "htilt" },
new string[] { "armL", "armR", "open", "puff", "hyaw", "lx", "ly", "pitch", "htilt", "x", "tilt", "lean", "sq" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "sq" },
new string[] { "prs", "sq", "pitch", "close", "sqz", "smile", "blush", "open", "mw", "earL", "earR", "armL", "armR" },
new string[] { "x", "htilt" },
new string[] { "sq", "x", "htilt" },
new string[] { "sq" },
new string[] { "sq", "x" },
new string[] { "sq", "earL", "earR", "open", "wide" },
new string[] { "sq", "earL", "earR", "wide" },
new string[] { "lift", "sq", "armL", "armR", "open" },
new string[] { "prs", "sq", "lift", "armL", "armR", "close", "sqz", "wide", "open", "hap", "mw", "earL", "earR" },
new string[] { "hRx", "hRy", "armR", "hap", "open", "blush", "ly", "htilt", "smile" },
new string[] { "hRx", "htilt" },
new string[] { "hRx", "htilt" },
new string[] { "armR", "hap", "smile", "open", "ly" },
new string[] { "ly", "pitch" },
new string[] { "sq", "earL", "earR" },
new string[] { "lift", "sq" },
new string[] { "prs", "sq", "lift", "earL", "earR" },
new string[] { "prs", "sq", "pitch", "hap", "smile", "open", "blush", "armL", "armR" },
new string[] { "armL", "armR", "sq", "pitch" },
new string[] { "sq", "hLy", "hRy", "footL", "footR" },
new string[] { "sq", "htilt", "hLy", "hRy", "footL", "footR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "pitch", "sq", "htilt", "armL", "armR" },
new string[] { "sq" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "prs", "sq", "lift", "pitch", "armL", "armR", "hap", "open" },
new string[] { "sq", "open" },
new string[] { "sq", "open" },
new string[] { "ly", "pitch", "hap", "open" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "smile", "blush", "ly", "pitch" },
new string[] { "ly" },
new string[] { "hLz", "hRz", "pitch", "sq" },
new string[] { "hLz", "hRz", "prs", "pitch", "sq", "footL", "footR", "htilt" },
new string[] { "htilt", "hyaw", "lean", "puff", "open" },
new string[] { "htilt", "puff" },
new string[] { "htilt", "puff" },
new string[] { "lx" },
new string[] { "htilt", "hyaw", "lean" },
new string[] { "hap", "open", "blush", "smile" },
new string[] { "hap", "smile", "open" },
new string[] { "lx", "ly" },
new string[] { "sq" },
new string[] { "prs", "pitch", "sq", "cross", "ly", "close", "mw", "open", "smile", "blush" },
new string[] { "pitch", "sq", "armL", "armR", "earL", "earR" },
new string[] { "pitch", "sq", "armL", "armR", "earL", "earR" },
new string[] { "pitch" },
new string[] { "pitch", "sq", "armL", "armR", "x" },
new string[] { "sqz", "open" },
new string[] { "pitch", "open", "sq", "earL", "earR", "lean" },
new string[] { "pitch", "open", "sqz", "close", "sq", "lean", "earL", "earR" },
new string[] { "prs", "pitch", "open", "close", "sq", "cross", "ly", "smile", "mw" },
new string[] { "hap", "open", "blush", "smile" },
new string[] { "hRx", "hRy", "hap", "smile", "open" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "ly", "pitch" },
new string[] { "pitch", "open", "sqz", "sq", "earL", "earR" },
new string[] { "pitch", "open", "sqz", "close", "sq", "hyaw", "earL", "earR" },
new string[] { "pitch", "open", "close" },
new string[] { "prs", "pitch", "hyaw", "sq", "open" },
new string[] { "x" },
new string[] { "lx" },
new string[] { "sq" },
new string[] { "prs", "sq", "wide", "smile", "open", "blush", "ly", "lx", "pitch", "hyaw" },
new string[] { "tilt", "sq", "armL", "armR" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "hap", "open", "blush", "smile" },
new string[] { "pitch", "ly", "lx", "hyaw", "armL", "armR", "open", "wide", "sq", "hap", "smile" },
new string[] { "ly" },
new string[] { "sq", "armL", "armR", "hyaw" },
new string[] { "prs", "curl", "wag", "sq", "wide", "open", "smile", "blush", "lx" },
new string[] { "spin", "turn", "sq" },
new string[] { "spin", "turn", "lean", "x", "tilt", "wag", "curl", "armL", "armR", "sq" },
new string[] { "footL", "footR", "x", "sq" },
new string[] { "footL", "footR", "armL", "armR", "x", "sq" },
new string[] { "spin", "turn", "armL", "armR" },
new string[] { "tilt", "lean", "sq", "armL", "armR", "wide", "open" },
new string[] { "footL", "tilt", "sq" },
new string[] { "footL" },
new string[] { "prs", "x", "lean", "tilt", "curl", "wag", "armL", "armR", "wide", "open", "lx" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "spin", "turn", "ly", "lean", "tilt", "htilt", "wide", "open", "hap", "smile", "curl" },
new string[] { "ly", "htilt", "hap", "open", "blush", "smile", "curl", "wag" },
new string[] { "x" },
new string[] { "lx" },
new string[] { "spin", "turn", "lean", "curl" },
new string[] { "lean", "tilt", "wag" },
new string[] { "prs", "curl", "wag", "x", "lean", "tilt" },
new string[] { "x", "curl" },
new string[] { "seq", "k" },
new string[] { "name", "where", "items" }
};
Call(Named(boot_50 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc214 = _mc;
IC[] _ic49 = _ic;
V R_8 = default;
V TL_9 = default;
V S_10 = default;
V hand_11 = default;
V both_12 = default;
V o_13 = default;
V NOHANDS_14 = default;
V steps_15 = default;
V CARD_16 = default;
V DESC_17 = default;
V headShake_18 = default;
V para_19 = default;
V pawShake_20 = default;
V shiver_21 = default;
V ST_22 = default;
V KEY_23 = default;
V A_24 = default;
V D_25 = default;
V GTXT_26 = default;
V GMAD_27 = default;
V T0_28 = default;
V mk_29 = default;
V SC_30 = default;
V wide_31 = default;
V PET_32 = default;
V ANG_33 = default;
V grr_34 = default;
V YELL_35 = default;
V huff_36 = default;
V make_37 = default;
V EAR_38 = default;
V NOSE_39 = default;
V NOFEET_40 = default;
V ARMUP_41 = default;
V WIDE_42 = default;
V TAIL_43 = default;
V HAS_44 = default;
V ORDER_45 = default;
V KEYS_46 = default;
V ITEMS_47 = default;
V DM_48 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(GV("window", ref _ic49[0]), "RiveRig", ref _ic49[1]);
SetC(boot_50.v, "n", Add((GetC(boot_50.v, "n", ref _ic49[2]) is var _t51 && Truthy(_t51) ? _t51 : ((V)(0D))), ((V)(1D))), ref _ic49[3]);
if ((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "PETLIB", ref _ic49[4])))) || !(Truthy(GetC(R_8, "POKELIB", ref _ic49[5])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic49[6]), "poke_head@mittens", ref _ic49[7]))))) {
Call(GV("setTimeout", ref _ic49[8]), V.Undef, boot_50.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "holdV", ref _ic49[9]))) {
return default;
}
if ((!(Truthy(((((GetC(R_8, "snackPokeV", ref _ic49[10]) is var _t52 && !Truthy(_t52) ? _t52 : GetC(R_8, "snack2PokeV", ref _ic49[11])) is var _t53 && !Truthy(_t53) ? _t53 : GetC(R_8, "oceanPokeV", ref _ic49[12])) is var _t54 && !Truthy(_t54) ? _t54 : GetC(R_8, "pet2PokeV", ref _ic49[13])) is var _t55 && !Truthy(_t55) ? _t55 : GetC(R_8, "fruitPokeV", ref _ic49[14])))) && LtN(GetC(boot_50.v, "n", ref _ic49[15]), 120D))) {
Call(GV("setTimeout", ref _ic49[16]), V.Undef, boot_50.v, ((V)(25D)));
return default;
}
SetC(R_8, "holdV", ((V)(1D)), ref _ic49[17]);
{ V _t56 = GetC(R_8, "PETLIB", ref _ic49[18]);
if (_t56.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t56));
{ V _t57 = Get(_t56, "TL");
TL_9 = _t57; }
{ V _t58 = Get(_t56, "S");
S_10 = _t58; }
{ V _t59 = Get(_t56, "hand");
hand_11 = _t59; }
{ V _t60 = Get(_t56, "both");
both_12 = _t60; }
{ V _t61 = Get(_t56, "o");
o_13 = _t61; }
{ V _t62 = Get(_t56, "NOHANDS");
NOHANDS_14 = _t62; }
{ V _t63 = Get(_t56, "steps");
steps_15 = _t63; }
{ V _t64 = Get(_t56, "CARD");
CARD_16 = _t64; }
{ V _t65 = Get(_t56, "DESC");
DESC_17 = _t65; } }
{ V _t66 = GetC(R_8, "POKELIB", ref _ic49[19]);
if (_t66.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t66));
{ V _t67 = Get(_t66, "headShake");
headShake_18 = _t67; }
{ V _t68 = Get(_t66, "para");
para_19 = _t68; }
{ V _t69 = Get(_t66, "pawShake");
pawShake_20 = _t69; } }
shiver_21 = Fn((V _arrowThis79, int _argc70, V t_76, V dur_77, V A_78, V _a75, V[] _rest71) => {
return Invoke(t_76, "osc", dur_77, ((V)(Max(2D, Round((ToNum(dur_77) / 70D))))), Call(o_13, V.Undef, Lit(ref _sh[0], _ln[0], ((V)(0.3))), (A_78 is var _t80 && Truthy(_t80) ? _t80 : NewObj(0).V)), Call(o_13, V.Undef, Lit(ref _sh[1], _ln[1], ((V)((-0.3)))), (A_78 is var _t81 && Truthy(_t81) ? _t81 : NewObj(0).V)), ((V)("io")));
}, 3, "", true);
ST_22 = NewObj(0).V;
KEY_23 = ((V)("mittens"));
A_24 = V.Null;
D_25 = V.Null;
GTXT_26 = Lit(ref _sh[2], _ln[2], ((V)("Squashed flat, eyes squeezed shut with a giggly \"eek\" smile - the face stays. Paws shoot up and bat at your finger, then push up against it: stop squashing me! Let go: a boing up tall, a head shake and a rub.")), ((V)("Ear pinned: the head tips over to that side, that eye shut with a giggly smile - the face stays. A paw shoots up and bats at your finger, a tug away, pulled back. Let go: the ear springs up, a quick head shake.")), ((V)("Face squished sideways - that eye shut, a big blushing smile - and it stays. A paw pushes your finger off, the head pushes back, the other paw shoos you. Let go: the cheek wobbles back and gets a rub.")), ((V)("Boop - held: cross-eyed with a silly smile that stays. A sneeze keeps trying to come - ah... ah... - but can't while you hold. Let go: AH-CHOO! Then a nose rub.")), ((V)("Tummy squished: a giggle fit at once - happy eyes and a big open smile that stay - feet kicking, paws patting your finger. Let go: pops back up, catches a breath, pats the tummy.")), ((V)("Pushed over: tips away with a grinning \"whoa!\" that stays, snaps back and shoves against your finger again and again. Let go: lurches into the gap, catches itself and smooths down.")), ((V)("Foot pinned: looks down at it with a surprised grin that stays, yanks and wobbles with arms flung out. Let go: the foot pops free and gets shaken out.")), ((V)("Tail caught: a giggly \"hey!\" face with eyes on the tail, and it stays. A glance back, then marching on the spot to get away, looking back over the shoulder. Let go: shoots forward, stumbles, turns round with a cheeky grin.")));
GMAD_27 = Lit(ref _sh[3], _ln[3], ((V)("shoves your finger off the top with both paws")), ((V)("yanks the ear free with a jerk of the head")), ((V)("yanks the face free and swats your finger away")), ((V)("jerks the nose free - and the stuck sneeze bursts out, AH-CHOO")), ((V)("shoves your finger off the tummy with both paws")), ((V)("gives your finger one big shove off")), ((V)("yanks the foot free and stomps it down")), ((V)("yanks the tail free with a lurch and turns round")));
T0_28 = Fn((V _arrowThis88, int _argc82, V _a84, V _a85, V _a86, V _a87, V[] _rest83) => {
IC[] _ic89 = _ic;
return Call(TL_9, V.Undef, NewObj(0).V, ((GetK(CARD_16, KEY_23) is var _t90 && !Truthy(_t90) ? _t90 : GetC(GetK(CARD_16, KEY_23), "T", ref _ic89[20])) is var _t91 && Truthy(_t91) ? _t91 : ((V)(1D))));
}, 0, "", true);
mk_29 = Fn((V _arrowThis105, int _argc92, V name_98, V label_99, V txt_100, V press_101, V[] _rest93) => {
MC[] _mc110 = _mc;
IC[] _ic114 = _ic;
V nm_106 = default;
V spot_107 = default;
V t_108 = default;
V h_109 = default;
V fn_102 = default;
V mad_103 = default;
V mtxt_104 = default;
fn_102 = (_argc92 > 4 ? _rest93[0] : V.Undef);
mad_103 = (_argc92 > 5 ? _rest93[1] : V.Undef);
mtxt_104 = (_argc92 > 6 ? _rest93[2] : V.Undef);
nm_106 = InvokeC(name_98, "slice", ref _mc110[0], ((V)(5D)));
spot_107 = InvokeC(nm_106, "replace", ref _mc110[1], NewRegExp(RX0, "[LR]$", ""), ((V)("")));
if (Truthy((A_24 is var _t111 && !Truthy(_t111) ? _t111 : (!(Truthy(InvokeC(A_24, "has", ref _mc110[2], spot_107))) ? V.True : V.False)))) {
return default;
}
if (!SEqS(KEY_23, "mittens")) {
V pk_112 = default;
V pl_113 = default;
pk_112 = GetK(GetC(R_8, "STATES", ref _ic114[21]), ((V)(JsStrBuf.Begin().S("poke_").V(nm_106).S("@").V(KEY_23).End())));
pl_113 = (GetK(DESC_17, KEY_23) is var _t115 && !Truthy(_t115) ? _t115 : GetK(GetK(DESC_17, KEY_23), ((V)(JsStrBuf.Begin().S("poke_").V(nm_106).End()))));
if (Truthy((pk_112 is var _t116 && !Truthy(_t116) ? _t116 : GetC(pk_112, "tap", ref _ic114[22])))) {
press_101 = GetC(pk_112, "tap", ref _ic114[23]);
}
if (Truthy(pl_113)) {
label_99 = GetI(pl_113, 0);
}
txt_100 = GetK(GTXT_26, spot_107);
mtxt_104 = ((V)(JsStrBuf.Begin().S("Held too long: the face turns angry, a grr - then ").V(GetK(GMAD_27, spot_107)).S("; arms folded, nose up... and can't stay cross.").End()));
}
t_108 = Call(T0_28, V.Undef);
h_109 = Call(fn_102, V.Undef, t_108);
InvokeC(t_108, "rest", ref _mc110[3], ((V)(400D)));
SetK(ST_22, ((V)(JsStrBuf.Begin().V(name_98).S("@").V(KEY_23).End())), Call(wide_31, V.Undef, InvokeC(t_108, "done", ref _mc110[4], Lit(ref _sh[4], _ln[4], press_101, (Truthy(mad_103) ? Arr(GetI(h_109, 0), GetI(h_109, 1), Add(GetI(h_109, 0), ((V)((2D * (ToNum(GetI(h_109, 1)) - ToNum(GetI(h_109, 0)))))))) : h_109), ((V)(1D))))));
SetK(D_25, name_98, Arr(label_99, txt_100));
if (Truthy(mad_103)) {
V m_117 = default;
V bk_118 = default;
m_117 = Call(T0_28, V.Undef);
SetC(m_117, "mad", (true ? V.True : V.False), ref _ic114[24]);
bk_118 = Call(fn_102, V.Undef, m_117);
Call(mad_103, V.Undef, m_117);
InvokeC(m_117, "rest", ref _mc110[5], ((V)(400D)));
SetK(ST_22, ((V)(JsStrBuf.Begin().V(name_98).S("_mad@").V(KEY_23).End())), Call(wide_31, V.Undef, InvokeC(m_117, "done", ref _mc110[6], Lit(ref _sh[5], _ln[5], press_101, bk_118, ((V)(1D))))));
SetK(D_25, ((V)(JsStrBuf.Begin().V(name_98).S("_mad").End())), Arr(((V)(JsStrBuf.Begin().V(label_99).S(" - held too long").End())), mtxt_104));
}
return default;
}, 7, "", true);
SC_30 = Fn((V _arrowThis128, int _argc119, V st_125, V ch_126, V f_127, V _a124, V[] _rest120) => {
MC[] _mc141 = _mc;
IC[] _ic129 = _ic;
if (Truthy((GetC(st_125, "k", ref _ic129[25]) is var _t130 && !Truthy(_t130) ? _t130 : GetK(GetC(st_125, "k", ref _ic129[26]), ch_126)))) {
SetK(GetC(st_125, "k", ref _ic129[28]), ch_126, InvokeC(GetK(GetC(st_125, "k", ref _ic129[27]), ch_126), "map", ref _mc141[9], Fn((V _arrowThis138, int _argc131, V q_137, V _a134, V _a135, V _a136, V[] _rest132) => {
MC[] _mc140 = _mc;
V v_139 = default;
v_139 = Call(f_127, V.Undef, GetI(q_137, 1));
return (SEq(v_139, GetI(q_137, 1)) ? q_137 : InvokeC(Arr(GetI(q_137, 0), v_139), "concat", ref _mc140[8], InvokeC(q_137, "slice", ref _mc140[7], ((V)(2D)))));
return default;
}, 1, "", true)));
}
return default;
}, 3, "", true);
wide_31 = Fn((V _arrowThis149, int _argc142, V st_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc150 = _mc;
if (Truthy(InvokeC(WIDE_42, "includes", ref _mc150[10], KEY_23))) {
Call(SC_30, V.Undef, st_148, ((V)("sq")), Fn((V _arrowThis158, int _argc151, V v_157, V _a154, V _a155, V _a156, V[] _rest152) => {
return (GtN(v_157, 0D) ? ((V)((ToNum(v_157) * 0.55))) : v_157);
}, 1, "", true));
Call(SC_30, V.Undef, st_148, ((V)("x")), Fn((V _arrowThis166, int _argc159, V v_165, V _a162, V _a163, V _a164, V[] _rest160) => {
return ((V)((ToNum(v_165) * 0.6)));
}, 1, "", true));
Call(SC_30, V.Undef, st_148, ((V)("tilt")), Fn((V _arrowThis174, int _argc167, V v_173, V _a170, V _a171, V _a172, V[] _rest168) => {
return ((V)((ToNum(v_173) * 0.6)));
}, 1, "", true));
}
if (!SEqS(KEY_23, "mittens")) {
Call(SC_30, V.Undef, st_148, ((V)("sq")), Fn((V _arrowThis182, int _argc175, V v_181, V _a178, V _a179, V _a180, V[] _rest176) => {
return (LtN(v_181, 0D) ? ((V)((ToNum(v_181) * 0.5))) : v_181);
}, 1, "", true));
Call(SC_30, V.Undef, st_148, ((V)("lift")), Fn((V _arrowThis190, int _argc183, V v_189, V _a186, V _a187, V _a188, V[] _rest184) => {
return ((V)((ToNum(v_189) * 0.5)));
}, 1, "", true));
}
if (!(Truthy(InvokeC(PET_32, "includes", ref _mc150[11], KEY_23)))) {
Call(SC_30, V.Undef, st_148, ((V)("hLx")), Fn((V _arrowThis198, int _argc191, V v_197, V _a194, V _a195, V _a196, V[] _rest192) => {
return ((V)(Max(ToNum(v_197), (-1D))));
}, 1, "", true));
Call(SC_30, V.Undef, st_148, ((V)("hRx")), Fn((V _arrowThis206, int _argc199, V v_205, V _a202, V _a203, V _a204, V[] _rest200) => {
return ((V)(Min(ToNum(v_205), 1D)));
}, 1, "", true));
Call(SC_30, V.Undef, st_148, ((V)("red")), Fn((V _arrowThis213, int _argc207, V _a209, V _a210, V _a211, V _a212, V[] _rest208) => {
return ((V)(0D));
}, 0, "", true));
}
return st_148;
return default;
}, 1, "", true);
PET_32 = InvokeC(((V)("mittens biscuit bean zippy quill mamapaws chilla clover duchess mimi nibbles pico poppy puddles ribbit shelly tilly truffle waffles")), "split", ref _mc214[12], ((V)(" ")));
ANG_33 = Lit(ref _sh[6], _ln[6], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(1D)), ((V)(0.3)), ((V)(0.4)), ((V)(0D)), ((V)(0.75)));
grr_34 = Fn((V _arrowThis223, int _argc215, V t_221, V F_222, V _a219, V _a220, V[] _rest216) => {
MC[] _mc225 = _mc;
InvokeC(t_221, "to", ref _mc225[13], ((V)(150D)), Call(o_13, V.Undef, ANG_33, (F_222 is var _t224 && Truthy(_t224) ? _t224 : NewObj(0).V)), ((V)("o")));
Call(shiver_21, V.Undef, t_221, ((V)(280D)));
InvokeC(t_221, "to", ref _mc225[14], ((V)(60D)), Lit(ref _sh[7], _ln[7], ((V)(0D))), ((V)("io")));
return t_221;
return default;
}, 2, "", true);
YELL_35 = Lit(ref _sh[8], _ln[8], ((V)(0.6)), ((V)(0D)));
huff_36 = Fn((V _arrowThis234, int _argc226, V t_232, V away_233, V _a230, V _a231, V[] _rest227) => {
MC[] _mc235 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_232, "to", ref _mc235[15], ((V)(200D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)((-1D))), ((V)(17D)), ((V)((-8D)))), Call(hand_11, V.Undef, ((V)(1D)), ((V)(17D)), ((V)((-5D)))), Lit(ref _sh[11], _ln[11], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4)), ((V)((ToNum(away_233) * 0.3))), ((V)((ToNum(away_233) * 0.6))), ((V)(0D)), ((V)(0.1)), ((V)(((-ToNum(away_233)) * 3D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("o"))), "wait", ref _mc235[16], ((V)(650D))), "to", ref _mc235[17], ((V)(320D)), Lit(ref _sh[10], _ln[10], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.9)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc235[18], ((V)(220D))), "to", ref _mc235[19], ((V)(240D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5)))), ((V)("io")));
}, 2, "", true);
make_37 = Fn((V _arrowThis242, int _argc236, V _a238, V _a239, V _a240, V _a241, V[] _rest237) => {
MC[] _mc252 = _mc;
V AU_243 = default;
V up0_244 = default;
V bat_245 = default;
V push_246 = default;
V shove_247 = default;
V cheek_248 = default;
V ear_249 = default;
V side_250 = default;
V foot_251 = default;
AU_243 = InvokeC(ARMUP_41, "includes", ref _mc252[20], KEY_23);
up0_244 = (Truthy(AU_243) ? Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[12], _ln[12], ((V)(152D)), ((V)(145D)))) : Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)((-1D))), ((V)((-1D))), ((V)((-38D)))), Call(hand_11, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-35D)))), Lit(ref _sh[13], _ln[13], ((V)(38D)), ((V)(33D)))));
bat_245 = Fn((V _arrowThis260, int _argc253, V a_259, V _a256, V _a257, V _a258, V[] _rest254) => {
return (Truthy(AU_243) ? Call(o_13, V.Undef, NOHANDS_14, NewObj(2).PutK(((V)(string.Concat("arm", (LtN(a_259, 0D) ? "L" : "R")))), ((V)(170D))).PutK(((V)(string.Concat("arm", (LtN(a_259, 0D) ? "R" : "L")))), ((V)(138D))).V) : Call(o_13, V.Undef, Call(hand_11, V.Undef, a_259, ((V)((-1D))), ((V)((-44D)))), Call(hand_11, V.Undef, ((V)((-ToNum(a_259)))), ((V)((-1D))), ((V)((-33D)))), NewObj(2).PutK(((V)(string.Concat("arm", (LtN(a_259, 0D) ? "L" : "R")))), ((V)(43D))).PutK(((V)(string.Concat("arm", (LtN(a_259, 0D) ? "R" : "L")))), ((V)(30D))).V));
}, 1, "", true);
push_246 = (Truthy(AU_243) ? Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[14], _ln[14], ((V)(168D)), ((V)(168D)))) : Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)((-1D))), ((V)((-43D)))), Lit(ref _sh[15], _ln[15], ((V)(42D)), ((V)(42D)))));
shove_247 = (Truthy(AU_243) ? Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[16], _ln[16], ((V)(175D)), ((V)(175D)))) : Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)((-1D))), ((V)((-47D)))), Lit(ref _sh[17], _ln[17], ((V)(50D)), ((V)(50D)))));
Call(mk_29, V.Undef, ((V)("hold_head")), ((V)("Top of head")), ((V)("Squashed flat with his eyes squeezed shut and a big giggly \"eek\" smile - the eyes stay shut. His paws shoot straight up and bat at your finger, then push up against it: stop squashing me! Let go and he boings up tall, eyes pop open, shakes his head and rubs it, grinning.")), Arr(((V)(50D)), ((V)(22D))), FnTup((V _arrowThis268, int _argc261, V t_267, V _a264, V _a265, V _a266, V[] _rest262) => {
MC[] _mc272 = _mc;
IC[] _ic273 = _ic;
V A_269 = default;
V LP_270 = default;
V B_271 = default;
InvokeC(InvokeC(t_267, "to", ref _mc272[21], ((V)(90D)), Lit(ref _sh[19], _ln[19], ((V)(1.3)), ((V)(0.28)), ((V)((-0.28))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.6)), ((V)(0.3)), ((V)(0.85)), ((V)(24D)), ((V)(24D)), ((V)(18D)), ((V)(18D))), ((V)("o"))), "to", ref _mc272[22], ((V)(130D)), Lit(ref _sh[18], _ln[18], ((V)(0.24))), ((V)("io")));
InvokeC(t_267, "to", ref _mc272[23], ((V)(150D)), up0_244, ((V)("o")));
A_269 = GetC(t_267, "t", ref _ic273[29]);
LP_270 = Fn((V _arrowThis280, int _argc274, V _a276, V _a277, V _a278, V _a279, V[] _rest275) => {
MC[] _mc284 = _mc;
{
double i_281 = 0;
i_281 = 0D;
while (true) {
if (!((i_281 < 8D))) break;
double a_283 = 0;
a_283 = (NumTruthy((i_281 % 2D)) ? 1D : (-1D));
InvokeC(t_267, "to", ref _mc284[24], ((V)(120D)), Call(o_13, V.Undef, Call(bat_245, V.Undef, ((V)(a_283))), Lit(ref _sh[20], _ln[20], ((V)((a_283 * 0.4))), ((V)((a_283 * 1.5))))), ((V)("o")));
i_281++;
}
}
InvokeC(t_267, "to", ref _mc284[25], ((V)(110D)), Call(o_13, V.Undef, push_246, Lit(ref _sh[21], _ln[21], ((V)(0.22)), ((V)(0D)), ((V)(0D)))), ((V)("o")));
Call(shiver_21, V.Undef, t_267, ((V)(420D)), Lit(ref _sh[22], _ln[22], ((V)(0.23))));
InvokeC(t_267, "to", ref _mc284[26], ((V)(120D)), Call(o_13, V.Undef, up0_244, Lit(ref _sh[23], _ln[23], ((V)(0.24)), ((V)(0D)))), ((V)("o")));
return default;
}, 0, "", true);
Call(LP_270, V.Undef);
B_271 = GetC(t_267, "t", ref _ic273[30]);
if (Truthy(GetC(t_267, "mad", ref _ic273[31]))) {
Call(LP_270, V.Undef);
return Tup.Of(GetC(t_267, "t", ref _ic273[32]));
}
InvokeC(InvokeC(InvokeC(InvokeC(t_267, "to", ref _mc272[27], ((V)(80D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)((-0.18))), ((V)(1.2)), ((V)(62D)), ((V)(62D)), ((V)(0D)), ((V)(0D)), ((V)(0.9)), ((V)(0.55)), ((V)(0.4)), ((V)(1D)), ((V)((-10D))), ((V)((-10D))))), ((V)("o"))), "to", ref _mc272[28], ((V)(200D)), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(0.13)), ((V)(10D)), ((V)(10D)), ((V)(0.2))), ((V)("i"))), "to", ref _mc272[29], ((V)(160D)), Lit(ref _sh[25], _ln[25], ((V)((-0.03))), ((V)(4D)), ((V)(4D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc272[30], ((V)(130D)), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(headShake_18, V.Undef, t_267, ((V)(0.9)), ((V)(85D)));
InvokeC(Invoke(InvokeC(t_267, "to", ref _mc272[31], ((V)(160D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)((-30D)))), Lit(ref _sh[31], _ln[31], ((V)(25D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)((-0.8))))), ((V)("o"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[29], _ln[29], ((V)((-4D))), ((V)(3D))), Lit(ref _sh[30], _ln[30], ((V)(4D)), ((V)((-3D)))), ((V)("io"))), "to", ref _mc272[32], ((V)(200D)), Lit(ref _sh[28], _ln[28], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return new Tup(A_269, B_271);
return default;
}, 1, "", true), Fn((V _arrowThis292, int _argc285, V t_291, V _a288, V _a289, V _a290, V[] _rest286) => {
MC[] _mc293 = _mc;
Call(grr_34, V.Undef, t_291, Lit(ref _sh[32], _ln[32], ((V)((-0.8))), ((V)((-0.1)))));
InvokeC(InvokeC(InvokeC(t_291, "to", ref _mc293[33], ((V)(110D)), Call(o_13, V.Undef, shove_247, YELL_35, Lit(ref _sh[35], _ln[35], ((V)(0D)), ((V)((-0.07))), ((V)(0.6)), ((V)((-12D))), ((V)((-12D))))), ((V)("o"))), "to", ref _mc293[34], ((V)(200D)), Lit(ref _sh[34], _ln[34], ((V)(0D)), ((V)(0.1))), ((V)("i"))), "to", ref _mc293[35], ((V)(160D)), Lit(ref _sh[33], _ln[33], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(huff_36, V.Undef, t_291, ((V)(1D)));
return default;
}, 1, "", true), ((V)("Hold him too long and his face turns angry - he grits it out, then shoves your finger off his head with both paws, folds his arms and turns his nose up... and can't stay cross.")));
Call(mk_29, V.Undef, ((V)("hold_belly")), ((V)("Belly")), ((V)("Tummy squished: he bursts out giggling at once - happy squeezed-shut eyes and a big open smile that stay - kicks his feet and pats at your finger, laughing. Let go and he pops back up, catches his breath and pats his tummy.")), Arr(((V)(50D)), ((V)(80D))), FnTup((V _arrowThis301, int _argc294, V t_300, V _a297, V _a298, V _a299, V[] _rest295) => {
MC[] _mc306 = _mc;
IC[] _ic307 = _ic;
V p0_302 = default;
V A_303 = default;
V LP_304 = default;
V B_305 = default;
InvokeC(t_300, "to", ref _mc306[36], ((V)(90D)), Lit(ref _sh[36], _ln[36], ((V)(1.4)), ((V)(0.2)), ((V)((-0.24))), ((V)(1D)), ((V)(1D)), ((V)(0.55)), ((V)(0.7)), ((V)(14D)), ((V)(14D))), ((V)("o")));
p0_302 = Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)(2D))), Lit(ref _sh[37], _ln[37], ((V)(14D)), ((V)(14D)), ((V)(0.18)), ((V)((-0.16)))));
InvokeC(t_300, "to", ref _mc306[37], ((V)(140D)), p0_302, ((V)("o")));
A_303 = GetC(t_300, "t", ref _ic307[33]);
LP_304 = Fn((V _arrowThis314, int _argc308, V _a310, V _a311, V _a312, V _a313, V[] _rest309) => {
MC[] _mc318 = _mc;
{
double i_315 = 0;
i_315 = 0D;
while (true) {
if (!((i_315 < 6D))) break;
double a_317 = 0;
a_317 = (NumTruthy((i_315 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(t_300, "to", ref _mc318[38], ((V)(120D)), Lit(ref _sh[39], _ln[39], ((V)(0.23)), ((V)((a_317 * 4D))), ((V)(((a_317 < 0D) ? (-2D) : 4D))), ((V)(((a_317 < 0D) ? 4D : (-2D)))), ((V)(((a_317 < 0D) ? 3.4 : 0D))), ((V)(((a_317 < 0D) ? 0D : 3.4)))), ((V)("o"))), "to", ref _mc318[39], ((V)(120D)), Lit(ref _sh[38], _ln[38], ((V)(0.17)), ((V)(2D)), ((V)(2D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_315++;
}
}
Invoke(InvokeC(t_300, "to", ref _mc318[40], ((V)(160D)), Lit(ref _sh[42], _ln[42], ((V)(0.2)), ((V)(0.14)), ((V)(0D)), ((V)(30D)), ((V)(30D))), ((V)("o"))), "osc", ((V)(400D)), ((V)(4D)), Lit(ref _sh[40], _ln[40], ((V)(0.18))), Lit(ref _sh[41], _ln[41], ((V)(0.13))), ((V)("io")));
InvokeC(t_300, "to", ref _mc318[41], ((V)(160D)), p0_302, ((V)("o")));
return default;
}, 0, "", true);
Call(LP_304, V.Undef);
B_305 = GetC(t_300, "t", ref _ic307[34]);
if (Truthy(GetC(t_300, "mad", ref _ic307[35]))) {
Call(LP_304, V.Undef);
return Tup.Of(GetC(t_300, "t", ref _ic307[36]));
}
InvokeC(InvokeC(InvokeC(t_300, "to", ref _mc306[42], ((V)(80D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[45], _ln[45], ((V)(0D)), ((V)((-0.12))), ((V)(1.2)), ((V)(0.1)), ((V)(40D)), ((V)(40D)), ((V)(0.6)), ((V)(0.4)))), ((V)("o"))), "to", ref _mc306[43], ((V)(200D)), Lit(ref _sh[44], _ln[44], ((V)(0D)), ((V)(0.08)), ((V)(6D)), ((V)(6D))), ((V)("i"))), "to", ref _mc306[44], ((V)(160D)), Lit(ref _sh[43], _ln[43], ((V)(0D))), ((V)("io")));
Invoke(t_300, "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[46], _ln[46], ((V)(0.05)), ((V)(0.35))), Lit(ref _sh[47], _ln[47], ((V)((-0.02))), ((V)(0.1))), ((V)("s")));
InvokeC(Invoke(InvokeC(t_300, "to", ref _mc306[45], ((V)(160D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)(0D))), Lit(ref _sh[51], _ln[51], ((V)(0.8)), ((V)(0.5)), ((V)(0.6)), ((V)((-0.12))))), ((V)("o"))), "osc", ((V)(480D)), ((V)(2D)), Lit(ref _sh[49], _ln[49], ((V)(2D)), ((V)((-1D)))), Lit(ref _sh[50], _ln[50], ((V)((-1D))), ((V)(2D))), ((V)("io"))), "to", ref _mc306[46], ((V)(200D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
return new Tup(A_303, B_305);
return default;
}, 1, "", true), Fn((V _arrowThis326, int _argc319, V t_325, V _a322, V _a323, V _a324, V[] _rest320) => {
MC[] _mc327 = _mc;
Call(grr_34, V.Undef, t_325, Lit(ref _sh[52], _ln[52], ((V)(0.4))));
InvokeC(InvokeC(t_325, "to", ref _mc327[47], ((V)(110D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)((-1D)))), YELL_35, Lit(ref _sh[54], _ln[54], ((V)(9D)), ((V)(9D)), ((V)(0D)), ((V)(0.1)), ((V)((-0.1))), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("o"))), "to", ref _mc327[48], ((V)(200D)), Lit(ref _sh[53], _ln[53], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.03))), ((V)("io")));
Call(huff_36, V.Undef, t_325, ((V)((-1D))));
return default;
}, 1, "", true), ((V)("Tickled too long: the giggles stop, his face turns angry and he shoves your finger off his tummy with both paws, then folds his arms in a huff... and can't stay cross.")));
cheek_248 = Fn((V _arrowThis335, int _argc328, V s_334, V _a331, V _a332, V _a333, V[] _rest329) => {
V k_336 = default;
V j_337 = default;
k_336 = Call(S_10, V.Undef, s_334);
j_337 = Call(S_10, V.Undef, ((V)((-ToNum(s_334)))));
Call(mk_29, V.Undef, ((V)(string.Concat("hold_cheek", (LtN(s_334, 0D) ? "L" : "R")))), ((V)(string.Concat((LtN(s_334, 0D) ? "Left" : "Right"), " cheek"))), ((V)("His face squishes sideways - that eye squeezed shut, cheek pushed up, a big blushing smile and a side-glance at your finger - and stays that way. His paw is straight up on your finger pushing it off, his head pushes back, the other paw shoos you. Let go and his cheek wobbles back; he rubs it.")), Arr(((V)((LtN(s_334, 0D) ? 33D : 67D))), ((V)(58D))), FnTup((V _arrowThis345, int _argc338, V t_344, V _a341, V _a342, V _a343, V[] _rest339) => {
MC[] _mc351 = _mc;
IC[] _ic350 = _ic;
V p0_346 = default;
V A_347 = default;
V LP_348 = default;
V B_349 = default;
InvokeC(t_344, "to", ref _mc351[49], ((V)(90D)), NewObj(13).Put("prs", ((V)(1.3))).Put("htilt", ((V)(((-ToNum(s_334)) * 12D)))).Put("hyaw", ((V)(((-ToNum(s_334)) * 0.14)))).Put("lean", ((V)(((-ToNum(s_334)) * 2D)))).PutK(GetC(k_336, "wink", ref _ic350[37]), ((V)(1D))).Put("puff", ((V)(0.35))).Put("mw", ((V)(0.8))).Put("smile", ((V)(0.9))).Put("blush", ((V)(0.7))).Put("open", ((V)(0.2))).Put("lx", ((V)((ToNum(s_334) * 0.7)))).Put("ly", ((V)(0.2))).Put("sq", ((V)(0.06))).V, ((V)("o")));
p0_346 = Call(o_13, V.Undef, Call(hand_11, V.Undef, s_334, ((V)(3D)), ((V)((-18D)))), NewObj(4).PutK(GetC(k_336, "arm", ref _ic350[38]), ((V)(18D))).PutK(GetC(j_337, "arm", ref _ic350[39]), ((V)(0D))).Put("htilt", ((V)(((-ToNum(s_334)) * 12D)))).Put("lean", ((V)(((-ToNum(s_334)) * 2D)))).V);
InvokeC(t_344, "to", ref _mc351[50], ((V)(150D)), p0_346, ((V)("o")));
A_347 = GetC(t_344, "t", ref _ic350[40]);
LP_348 = Fn((V _arrowThis358, int _argc352, V _a354, V _a355, V _a356, V _a357, V[] _rest353) => {
MC[] _mc362 = _mc;
IC[] _ic361 = _ic;
{
double i_359 = 0;
i_359 = 0D;
while (true) {
if (!((i_359 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_344, "to", ref _mc362[51], ((V)(140D)), NewObj(3).PutK(GetC(k_336, "hx", ref _ic361[42]), ((V)((LtN(s_334, 0D) ? (-3D) : 3D)))).Put("htilt", ((V)(((-ToNum(s_334)) * 6D)))).Put("lean", ((V)(((-ToNum(s_334)) * 0.4)))).V, ((V)("o"))), "wait", ref _mc362[52], ((V)(110D))), "to", ref _mc362[53], ((V)(200D)), NewObj(3).PutK(GetC(k_336, "hx", ref _ic361[41]), ((V)((LtN(s_334, 0D) ? 3D : (-3D))))).Put("htilt", ((V)(((-ToNum(s_334)) * 12D)))).Put("lean", ((V)(((-ToNum(s_334)) * 2D)))).V, ((V)("io")));
i_359++;
}
}
{
double i_363 = 0;
i_363 = 0D;
while (true) {
if (!((i_363 < 3D))) break;
InvokeC(InvokeC(t_344, "to", ref _mc362[54], ((V)(110D)), NewObj(2).PutK(GetC(j_337, "arm", ref _ic361[45]), ((V)(56D))).PutK(GetC(k_336, "hx", ref _ic361[46]), ((V)((LtN(s_334, 0D) ? (-1D) : 1D)))).V, ((V)("o"))), "to", ref _mc362[55], ((V)(110D)), NewObj(2).PutK(GetC(j_337, "arm", ref _ic361[43]), ((V)(30D))).PutK(GetC(k_336, "hx", ref _ic361[44]), ((V)((LtN(s_334, 0D) ? 3D : (-3D))))).V, ((V)("io")));
i_363++;
}
}
InvokeC(t_344, "to", ref _mc362[56], ((V)(130D)), p0_346, ((V)("o")));
return default;
}, 0, "", true);
Call(LP_348, V.Undef);
B_349 = GetC(t_344, "t", ref _ic350[47]);
if (Truthy(GetC(t_344, "mad", ref _ic350[48]))) {
Call(LP_348, V.Undef);
return Tup.Of(GetC(t_344, "t", ref _ic350[49]));
}
InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _mc351[57], ((V)(90D)), Call(o_13, V.Undef, NOHANDS_14, NewObj(13).Put("prs", ((V)(0D))).Put("htilt", ((V)((ToNum(s_334) * 5D)))).Put("hyaw", ((V)((ToNum(s_334) * 0.05)))).Put("lean", ((V)((ToNum(s_334) * 1D)))).PutK(GetC(k_336, "wink", ref _ic350[50]), ((V)(0D))).Put("puff", ((V)(0.6))).Put("mw", ((V)(1D))).Put("open", ((V)(0.3))).Put("hap", ((V)(1D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).PutK(GetC(k_336, "arm", ref _ic350[51]), ((V)(0D))).PutK(GetC(j_337, "arm", ref _ic350[52]), ((V)(0D))).V), ((V)("o"))), "to", ref _mc351[58], ((V)(170D)), Lit(ref _sh[57], _ln[57], ((V)(((-ToNum(s_334)) * 2D))), ((V)(0.15))), ((V)("io"))), "to", ref _mc351[59], ((V)(150D)), Lit(ref _sh[56], _ln[56], ((V)((ToNum(s_334) * 1D))), ((V)(0.4))), ((V)("io"))), "to", ref _mc351[60], ((V)(170D)), Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_344, "to", ref _mc351[61], ((V)(160D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_334, ((V)(2D)), ((V)((-18D)))), NewObj(1).PutK(GetC(k_336, "arm", ref _ic350[56]), ((V)(18D))).V), ((V)("o"))), "osc", ((V)(560D)), ((V)(3D)), NewObj(2).PutK(GetC(k_336, "hy", ref _ic350[54]), ((V)((-20D)))).Put("htilt", ((V)(((-ToNum(s_334)) * 3D)))).V, NewObj(2).PutK(GetC(k_336, "hy", ref _ic350[55]), ((V)((-16D)))).Put("htilt", ((V)(((-ToNum(s_334)) * 1D)))).V, ((V)("io"))), "to", ref _mc351[62], ((V)(200D)), Call(o_13, V.Undef, NOHANDS_14, NewObj(6).PutK(GetC(k_336, "arm", ref _ic350[53]), ((V)(0D))).Put("htilt", ((V)(0D))).Put("hap", ((V)(0D))).Put("open", ((V)(0D))).Put("blush", ((V)(0D))).Put("smile", ((V)(0.5))).V), ((V)("io")));
return new Tup(A_347, B_349);
return default;
}, 1, "", true), Fn((V _arrowThis372, int _argc365, V t_371, V _a368, V _a369, V _a370, V[] _rest366) => {
MC[] _mc374 = _mc;
IC[] _ic373 = _ic;
Call(grr_34, V.Undef, t_371, Lit(ref _sh[58], _ln[58], ((V)((ToNum(s_334) * 0.7)))));
InvokeC(InvokeC(t_371, "to", ref _mc374[63], ((V)(110D)), Call(o_13, V.Undef, YELL_35, NewObj(7).Put("prs", ((V)(0D))).Put("htilt", ((V)((ToNum(s_334) * 8D)))).Put("hyaw", ((V)((ToNum(s_334) * 0.12)))).Put("lean", ((V)((ToNum(s_334) * 1.5)))).PutK(GetC(k_336, "hx", ref _ic373[57]), ((V)((LtN(s_334, 0D) ? (-9D) : 9D)))).PutK(GetC(k_336, "arm", ref _ic373[58]), ((V)(40D))).PutK(GetC(j_337, "arm", ref _ic373[59]), ((V)(0D))).V), ((V)("o"))), "to", ref _mc374[64], ((V)(220D)), Lit(ref _sh[59], _ln[59], ((V)((ToNum(s_334) * 2D))), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(huff_36, V.Undef, t_371, ((V)((-ToNum(s_334)))));
return default;
}, 1, "", true), ((V)("Squished too long: his face turns angry, he yanks it free and swats your finger away, then folds his arms and looks away... and can't stay cross.")));
return default;
}, 1, "", true);
Call(cheek_248, V.Undef, ((V)((-1D))));
Call(cheek_248, V.Undef, ((V)(1D)));
ear_249 = Fn((V _arrowThis382, int _argc375, V s_381, V _a378, V _a379, V _a380, V[] _rest376) => {
V k_383 = default;
k_383 = Call(S_10, V.Undef, s_381);
Call(mk_29, V.Undef, ((V)(string.Concat("hold_ear", (LtN(s_381, 0D) ? "L" : "R")))), ((V)(string.Concat((LtN(s_381, 0D) ? "Left" : "Right"), " ear"))), ((V)("Ear pinned down: his head tips over to that side - that eye shut, a giggly smile, looking up at it - and the face stays. His paw shoots up and bats at your finger, then he tugs his head away and gets pulled back. Let go and the ear springs up, a quick head shake.")), Arr(((V)((LtN(s_381, 0D) ? 29D : 71D))), ((V)(17D))), FnTup((V _arrowThis391, int _argc384, V t_390, V _a387, V _a388, V _a389, V[] _rest385) => {
MC[] _mc396 = _mc;
IC[] _ic395 = _ic;
V A_392 = default;
V LP_393 = default;
V B_394 = default;
InvokeC(InvokeC(t_390, "to", ref _mc396[65], ((V)(90D)), NewObj(12).Put("prs", ((V)(1.2))).PutK(GetC(k_383, "ear", ref _ic395[61]), ((V)((-26D)))).Put("htilt", ((V)((ToNum(s_381) * 9D)))).Put("hyaw", ((V)((ToNum(s_381) * 0.06)))).PutK(GetC(k_383, "wink", ref _ic395[62]), ((V)(1D))).Put("smile", ((V)(0.8))).Put("open", ((V)(0.25))).Put("blush", ((V)(0.5))).Put("mw", ((V)(0.9))).Put("lx", ((V)((ToNum(s_381) * 0.7)))).Put("ly", ((V)((-0.7)))).Put("sq", ((V)(0.06))).V, ((V)("o"))), "to", ref _mc396[66], ((V)(110D)), NewObj(2).PutK(GetC(k_383, "ear", ref _ic395[60]), ((V)((-22D)))).Put("sq", ((V)(0.03))).V, ((V)("io")));
A_392 = GetC(t_390, "t", ref _ic395[63]);
LP_393 = Fn((V _arrowThis403, int _argc397, V _a399, V _a400, V _a401, V _a402, V[] _rest398) => {
MC[] _mc405 = _mc;
IC[] _ic404 = _ic;
InvokeC(t_390, "to", ref _mc405[67], ((V)(140D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_381, ((V)((-5D))), ((V)((-37D)))), NewObj(1).PutK(GetC(k_383, "arm", ref _ic404[64]), ((V)(42D))).V), ((V)("o")));
{
double i_406 = 0;
i_406 = 0D;
while (true) {
if (!((i_406 < 4D))) break;
InvokeC(InvokeC(t_390, "to", ref _mc405[68], ((V)(100D)), NewObj(2).PutK(GetC(k_383, "hy", ref _ic404[67]), ((V)((-41D)))).PutK(GetC(k_383, "hx", ref _ic404[68]), ((V)((LtN(s_381, 0D) ? (-7D) : 7D)))).V, ((V)("o"))), "to", ref _mc405[69], ((V)(100D)), NewObj(2).PutK(GetC(k_383, "hy", ref _ic404[65]), ((V)((-35D)))).PutK(GetC(k_383, "hx", ref _ic404[66]), ((V)((LtN(s_381, 0D) ? (-3D) : 3D)))).V, ((V)("io")));
i_406++;
}
}
InvokeC(t_390, "to", ref _mc405[70], ((V)(130D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_381, ((V)(0D)), ((V)(0D))), NewObj(1).PutK(GetC(k_383, "arm", ref _ic404[69]), ((V)(0D))).V), ((V)("io")));
{
double i_408 = 0;
i_408 = 0D;
while (true) {
if (!((i_408 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_390, "to", ref _mc405[71], ((V)(180D)), NewObj(4).Put("htilt", ((V)((ToNum(s_381) * 2D)))).Put("hyaw", ((V)(((-ToNum(s_381)) * 0.1)))).PutK(GetC(k_383, "ear", ref _ic404[71]), ((V)((-31D)))).Put("lean", ((V)(((-ToNum(s_381)) * 1.5)))).V, ((V)("o"))), "wait", ref _mc405[72], ((V)(90D))), "to", ref _mc405[73], ((V)(160D)), NewObj(4).Put("htilt", ((V)((ToNum(s_381) * 9D)))).Put("hyaw", ((V)((ToNum(s_381) * 0.06)))).PutK(GetC(k_383, "ear", ref _ic404[70]), ((V)((-22D)))).Put("lean", ((V)(0D))).V, ((V)("o")));
i_408++;
}
}
return default;
}, 0, "", true);
Call(LP_393, V.Undef);
B_394 = GetC(t_390, "t", ref _ic395[72]);
if (Truthy(GetC(t_390, "mad", ref _ic395[73]))) {
Call(LP_393, V.Undef);
return Tup.Of(GetC(t_390, "t", ref _ic395[74]));
}
InvokeC(InvokeC(InvokeC(InvokeC(t_390, "to", ref _mc396[74], ((V)(80D)), NewObj(10).Put("prs", ((V)(0D))).PutK(GetC(k_383, "ear", ref _ic395[78]), ((V)(18D))).Put("htilt", ((V)(((-ToNum(s_381)) * 4D)))).Put("hyaw", ((V)(0D))).PutK(GetC(k_383, "wink", ref _ic395[79]), ((V)(0D))).Put("sq", ((V)((-0.05)))).Put("hap", ((V)(1D))).Put("mw", ((V)(1D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).V, ((V)("o"))), "to", ref _mc396[75], ((V)(140D)), NewObj(3).PutK(GetC(k_383, "ear", ref _ic395[77]), ((V)((-9D)))).Put("htilt", ((V)((ToNum(s_381) * 2D)))).Put("sq", ((V)(0.02))).V, ((V)("io"))), "to", ref _mc396[76], ((V)(140D)), NewObj(3).PutK(GetC(k_383, "ear", ref _ic395[76]), ((V)(4D))).Put("htilt", ((V)(0D))).Put("sq", ((V)(0D))).V, ((V)("io"))), "to", ref _mc396[77], ((V)(120D)), NewObj(1).PutK(GetC(k_383, "ear", ref _ic395[75]), ((V)(0D))).V, ((V)("io")));
Call(headShake_18, V.Undef, t_390, ((V)(1D)), ((V)(85D)));
InvokeC(InvokeC(InvokeC(t_390, "to", ref _mc396[78], ((V)(180D)), Lit(ref _sh[61], _ln[61], ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc396[79], ((V)(250D))), "to", ref _mc396[80], ((V)(200D)), Lit(ref _sh[60], _ln[60], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return new Tup(A_392, B_394);
return default;
}, 1, "", true), Fn((V _arrowThis417, int _argc410, V t_416, V _a413, V _a414, V _a415, V[] _rest411) => {
MC[] _mc419 = _mc;
IC[] _ic418 = _ic;
Call(grr_34, V.Undef, t_416, Lit(ref _sh[62], _ln[62], ((V)((ToNum(s_381) * 0.7))), ((V)((-0.7)))));
InvokeC(InvokeC(InvokeC(t_416, "to", ref _mc419[81], ((V)(110D)), Call(o_13, V.Undef, YELL_35, NewObj(5).Put("prs", ((V)(0D))).Put("htilt", ((V)(((-ToNum(s_381)) * 8D)))).Put("hyaw", ((V)(((-ToNum(s_381)) * 0.12)))).PutK(GetC(k_383, "ear", ref _ic418[82]), ((V)(20D))).Put("lean", ((V)(((-ToNum(s_381)) * 2D)))).V), ((V)("o"))), "to", ref _mc419[82], ((V)(160D)), NewObj(2).PutK(GetC(k_383, "ear", ref _ic418[81]), ((V)((-6D)))).Put("htilt", ((V)(((-ToNum(s_381)) * 2D)))).V, ((V)("io"))), "to", ref _mc419[83], ((V)(140D)), NewObj(3).PutK(GetC(k_383, "ear", ref _ic418[80]), ((V)(0D))).Put("htilt", ((V)(0D))).Put("lean", ((V)(0D))).V, ((V)("io")));
Call(huff_36, V.Undef, t_416, ((V)((-ToNum(s_381)))));
return default;
}, 1, "", true), ((V)("Pinned too long: his face turns angry and he yanks his ear free with a jerk of his head, then folds his arms and looks away... and can't stay cross.")));
return default;
}, 1, "", true);
Call(ear_249, V.Undef, ((V)((-1D))));
Call(ear_249, V.Undef, ((V)(1D)));
Call(mk_29, V.Undef, ((V)("hold_nose")), ((V)("Nose")), ((V)("Boop - held: cross-eyed at your finger with a silly smile, and he stays that way. A sneeze keeps trying to come - his head jerks back, ah... ah... - but it can't while you hold it. Let go: AH-CHOO! Then he rubs his nose.")), Arr(((V)(50D)), ((V)(54D))), FnTup((V _arrowThis427, int _argc420, V t_426, V _a423, V _a424, V _a425, V[] _rest421) => {
MC[] _mc431 = _mc;
IC[] _ic432 = _ic;
V A_428 = default;
V LP_429 = default;
V B_430 = default;
InvokeC(InvokeC(t_426, "to", ref _mc431[84], ((V)(90D)), Lit(ref _sh[64], _ln[64], ((V)(1.1)), ((V)((-0.08))), ((V)(0.05)), ((V)(1D)), ((V)(0.7)), ((V)(0.3)), ((V)(0.8)), ((V)(0.25)), ((V)(0.8)), ((V)(0.5))), ((V)("o"))), "to", ref _mc431[85], ((V)(120D)), Lit(ref _sh[63], _ln[63], ((V)(0.03))), ((V)("io")));
A_428 = GetC(t_426, "t", ref _ic432[83]);
LP_429 = Fn((V _arrowThis439, int _argc433, V _a435, V _a436, V _a437, V _a438, V[] _rest434) => {
MC[] _mc442 = _mc;
{
double i_440 = 0;
i_440 = 0D;
while (true) {
if (!((i_440 < 3D))) break;
InvokeC(InvokeC(t_426, "to", ref _mc442[86], ((V)(170D)), Lit(ref _sh[66], _ln[66], ((V)((0.26 + (i_440 * 0.05)))), ((V)((-0.04))), ((V)(22D)), ((V)(22D)), ((V)((-6D))), ((V)((-6D)))), ((V)("o"))), "to", ref _mc442[87], ((V)(150D)), Lit(ref _sh[65], _ln[65], ((V)(0.04)), ((V)(0.03)), ((V)(6D)), ((V)(6D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_440++;
}
}
InvokeC(t_426, "to", ref _mc442[88], ((V)(120D)), Lit(ref _sh[67], _ln[67], ((V)(0.12))), ((V)("o")));
Call(shiver_21, V.Undef, t_426, ((V)(280D)));
InvokeC(t_426, "to", ref _mc442[89], ((V)(150D)), Lit(ref _sh[68], _ln[68], ((V)((-0.08))), ((V)(0.03)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 0, "", true);
Call(LP_429, V.Undef);
B_430 = GetC(t_426, "t", ref _ic432[84]);
if (Truthy(GetC(t_426, "mad", ref _ic432[85]))) {
Call(LP_429, V.Undef);
return Tup.Of(GetC(t_426, "t", ref _ic432[86]));
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_426, "to", ref _mc431[90], ((V)(200D)), Lit(ref _sh[72], _ln[72], ((V)(0D)), ((V)(0.48)), ((V)(0.55)), ((V)(0.85)), ((V)((-0.12))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("o"))), "to", ref _mc431[91], ((V)(80D)), Lit(ref _sh[71], _ln[71], ((V)((-0.55))), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)(0.24)), ((V)(0.5)), ((V)(16D)), ((V)(16D))), ((V)("o"))), "e", ref _mc431[92], ((V)("emit")), ((V)("sneeze")), ((V)("nose")), ((V)(12D))), "to", ref _mc431[93], ((V)(240D)), Lit(ref _sh[70], _ln[70], ((V)((-0.1))), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc431[94], ((V)(200D)), Lit(ref _sh[69], _ln[69], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_426, "to", ref _mc431[95], ((V)(160D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-18D))))), ((V)("o"))), "osc", ref _mc431[96], ((V)(400D)), ((V)(3D)), Lit(ref _sh[75], _ln[75], ((V)((-15D)))), Lit(ref _sh[76], _ln[76], ((V)((-11D))))), "to", ref _mc431[97], ((V)(220D)), Lit(ref _sh[74], _ln[74], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc431[98], ((V)(200D))), "to", ref _mc431[99], ((V)(200D)), Lit(ref _sh[73], _ln[73], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return new Tup(A_428, B_430);
return default;
}, 1, "", true), Fn((V _arrowThis450, int _argc443, V t_449, V _a446, V _a447, V _a448, V[] _rest444) => {
MC[] _mc451 = _mc;
Call(grr_34, V.Undef, t_449, Lit(ref _sh[77], _ln[77], ((V)(0.3)), ((V)(0D))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_449, "to", ref _mc451[100], ((V)(110D)), Call(o_13, V.Undef, YELL_35, Lit(ref _sh[81], _ln[81], ((V)(0D)), ((V)(0.32)), ((V)(0.15)), ((V)((-0.08))), ((V)(0.4)))), ((V)("o"))), "to", ref _mc451[101], ((V)(160D)), Lit(ref _sh[80], _ln[80], ((V)(0.42)), ((V)(0.5)), ((V)(0.6))), ((V)("io"))), "to", ref _mc451[102], ((V)(80D)), Lit(ref _sh[79], _ln[79], ((V)((-0.45))), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(14D)), ((V)(14D))), ((V)("o"))), "e", ref _mc451[103], ((V)("emit")), ((V)("sneeze")), ((V)("nose")), ((V)(12D))), "to", ref _mc451[104], ((V)(220D)), Lit(ref _sh[78], _ln[78], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(huff_36, V.Undef, t_449, ((V)(1D)));
return default;
}, 1, "", true), ((V)("Held too long: his face turns angry, he jerks his nose free - and the stuck sneeze bursts out, AH-CHOO - then he folds his arms and turns his nose up... and can't stay cross.")));
side_250 = Fn((V _arrowThis459, int _argc452, V s_458, V _a455, V _a456, V _a457, V[] _rest453) => {
V k_460 = default;
V j_461 = default;
double d_462 = 0;
k_460 = Call(S_10, V.Undef, s_458);
j_461 = Call(S_10, V.Undef, ((V)((-ToNum(s_458)))));
d_462 = (-ToNum(s_458));
Call(mk_29, V.Undef, ((V)(string.Concat("hold_side", (LtN(s_458, 0D) ? "L" : "R")))), ((V)(string.Concat((LtN(s_458, 0D) ? "Left" : "Right"), " side"))), ((V)("Pushed over: he tips away on one foot with a wide-eyed, grinning \"whoa!\" face that stays. He snaps back onto his feet, both paws on your finger, and shoves back against it again and again. Let go and he lurches into the gap, catches himself and brushes his fur.")), Arr(((V)((LtN(s_458, 0D) ? 30D : 70D))), ((V)(76D))), FnTup((V _arrowThis470, int _argc463, V t_469, V _a466, V _a467, V _a468, V[] _rest464) => {
MC[] _mc477 = _mc;
IC[] _ic476 = _ic;
V p0_471 = default;
V A_472 = default;
V LP_473 = default;
V B_474 = default;
V a_475 = default;
InvokeC(t_469, "to", ref _mc477[105], ((V)(90D)), NewObj(13).Put("prs", ((V)(1.3))).Put("x", ((V)((d_462 * 3D)))).Put("lean", ((V)((d_462 * 3.5)))).Put("tilt", ((V)((d_462 * 9D)))).Put("sq", ((V)(0.05))).Put("wide", ((V)(0.7))).Put("open", ((V)(0.45))).Put("smile", ((V)(0.8))).Put("blush", ((V)(0.4))).Put("lx", ((V)((ToNum(s_458) * 0.8)))).PutK(GetC(k_460, "foot", ref _ic476[87]), ((V)(3D))).PutK(GetC(j_461, "arm", ref _ic476[88]), ((V)(55D))).PutK(GetC(k_460, "arm", ref _ic476[89]), ((V)(20D))).V, ((V)("o")));
InvokeC(t_469, "to", ref _mc477[106], ((V)(200D)), NewObj(8).Put("tilt", ((V)((d_462 * 5D)))).Put("lean", ((V)((d_462 * 2D)))).Put("x", ((V)((d_462 * 4D)))).PutK(GetC(k_460, "foot", ref _ic476[90]), ((V)(0D))).PutK(GetC(j_461, "arm", ref _ic476[91]), ((V)(8D))).PutK(GetC(k_460, "arm", ref _ic476[92]), ((V)(6D))).Put("turn", ((V)((ToNum(s_458) * 0.2)))).Put("sq", ((V)(0.06))).V, ((V)("io")));
p0_471 = Call(o_13, V.Undef, Call(hand_11, V.Undef, s_458, ((V)((-6D))), ((V)((-2D)))), Call(hand_11, V.Undef, ((V)((-ToNum(s_458)))), ((V)(15D)), ((V)((-4D)))), NewObj(5).PutK(GetC(k_460, "arm", ref _ic476[93]), ((V)(8D))).PutK(GetC(j_461, "arm", ref _ic476[94]), ((V)(6D))).Put("tilt", ((V)((d_462 * 5D)))).Put("x", ((V)((d_462 * 4D)))).Put("sq", ((V)(0.06))).V);
InvokeC(t_469, "to", ref _mc477[107], ((V)(140D)), p0_471, ((V)("o")));
A_472 = GetC(t_469, "t", ref _ic476[95]);
LP_473 = Fn((V _arrowThis484, int _argc478, V _a480, V _a481, V _a482, V _a483, V[] _rest479) => {
MC[] _mc488 = _mc;
IC[] _ic487 = _ic;
{
double i_485 = 0;
i_485 = 0D;
while (true) {
if (!((i_485 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_469, "to", ref _mc488[108], ((V)(150D)), NewObj(5).Put("tilt", ((V)((d_462 * 2.5)))).Put("x", ((V)((d_462 * 3D)))).Put("sq", ((V)(0.08))).PutK(GetC(j_461, "foot", ref _ic487[98]), ((V)(2D))).PutK(GetC(k_460, "hx", ref _ic487[99]), ((V)((LtN(s_458, 0D) ? (-8D) : 8D)))).V, ((V)("o"))), "to", ref _mc488[109], ((V)(90D)), NewObj(1).PutK(GetC(j_461, "foot", ref _ic487[97]), ((V)(0D))).V, ((V)("i"))), "to", ref _mc488[110], ((V)(200D)), NewObj(4).Put("tilt", ((V)((d_462 * 6D)))).Put("x", ((V)((d_462 * 4.2)))).Put("sq", ((V)(0.05))).PutK(GetC(k_460, "hx", ref _ic487[96]), ((V)((LtN(s_458, 0D) ? (-6D) : 6D)))).V, ((V)("io")));
i_485++;
}
}
InvokeC(t_469, "to", ref _mc488[111], ((V)(140D)), p0_471, ((V)("o")));
return default;
}, 0, "", true);
Call(LP_473, V.Undef);
B_474 = GetC(t_469, "t", ref _ic476[100]);
if (Truthy(GetC(t_469, "mad", ref _ic476[101]))) {
Call(LP_473, V.Undef);
return Tup.Of(GetC(t_469, "t", ref _ic476[102]));
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_469, "to", ref _mc477[112], ((V)(100D)), Call(o_13, V.Undef, NOHANDS_14, NewObj(8).Put("prs", ((V)(0D))).Put("tilt", ((V)(((-d_462) * 9D)))).Put("x", ((V)(((-d_462) * 2D)))).Put("lean", ((V)(((-d_462) * 3D)))).Put("wide", ((V)(0.9))).Put("open", ((V)(0.45))).PutK(GetC(j_461, "arm", ref _ic476[109]), ((V)(55D))).PutK(GetC(k_460, "arm", ref _ic476[110]), ((V)(55D))).V), ((V)("o"))), "to", ref _mc477[113], ((V)(140D)), NewObj(2).PutK(GetC(k_460, "foot", ref _ic476[108]), ((V)(3.5))).Put("x", ((V)(((-d_462) * 3D)))).V, ((V)("o"))), "to", ref _mc477[114], ((V)(160D)), NewObj(3).PutK(GetC(k_460, "foot", ref _ic476[107]), ((V)(0D))).Put("tilt", ((V)(((-d_462) * 3D)))).Put("sq", ((V)(0.07))).V, ((V)("i"))), "to", ref _mc477[115], ((V)(220D)), NewObj(6).Put("tilt", ((V)((d_462 * 1D)))).Put("sq", ((V)(0D))).PutK(GetC(j_461, "arm", ref _ic476[105]), ((V)(10D))).PutK(GetC(k_460, "arm", ref _ic476[106]), ((V)(10D))).Put("wide", ((V)(0.2))).Put("open", ((V)(0D))).V, ((V)("io"))), "to", ref _mc477[116], ((V)(220D)), NewObj(7).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).Put("turn", ((V)(0D))).Put("lx", ((V)(0D))).PutK(GetC(j_461, "arm", ref _ic476[103]), ((V)(0D))).PutK(GetC(k_460, "arm", ref _ic476[104]), ((V)(0D))).Put("wide", ((V)(0D))).V, ((V)("io")));
a_475 = GetC(t_469, "t", ref _ic476[111]);
InvokeC(t_469, "to", ref _mc477[117], ((V)(400D)), Lit(ref _sh[82], _ln[82], ((V)(0D))), ((V)("io")));
Call(para_19, V.Undef, t_469, a_475, Fn((V _arrowThis496, int _argc489, V u_495, V _a492, V _a493, V _a494, V[] _rest490) => {
return Call(steps_15, V.Undef, u_495, ((V)(400D)), ((V)(2D)), ((V)(2.2)));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_469, "to", ref _mc477[118], ((V)(160D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_458, ((V)((-3D))), ((V)((-2D)))), NewObj(4).PutK(GetC(k_460, "arm", ref _ic476[117]), ((V)(10D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.2))).V), ((V)("o"))), "to", ref _mc477[119], ((V)(320D)), NewObj(2).PutK(GetC(k_460, "hy", ref _ic476[115]), ((V)(7D))).PutK(GetC(k_460, "hx", ref _ic476[116]), ((V)((LtN(s_458, 0D) ? (-2D) : 2D)))).V, ((V)("io"))), "to", ref _mc477[120], ((V)(200D)), NewObj(7).PutK(GetC(k_460, "hx", ref _ic476[112]), ((V)(0D))).PutK(GetC(k_460, "hy", ref _ic476[113]), ((V)(0D))).PutK(GetC(k_460, "arm", ref _ic476[114]), ((V)(0D))).Put("hap", ((V)(0D))).Put("open", ((V)(0D))).Put("blush", ((V)(0D))).Put("smile", ((V)(0.5))).V, ((V)("io")));
return new Tup(A_472, B_474);
return default;
}, 1, "", true), Fn((V _arrowThis504, int _argc497, V t_503, V _a500, V _a501, V _a502, V[] _rest498) => {
MC[] _mc506 = _mc;
IC[] _ic505 = _ic;
Call(grr_34, V.Undef, t_503, Lit(ref _sh[83], _ln[83], ((V)((ToNum(s_458) * 0.6)))));
InvokeC(InvokeC(t_503, "to", ref _mc506[121], ((V)(110D)), Call(o_13, V.Undef, YELL_35, NewObj(4).Put("prs", ((V)(0D))).Put("tilt", ((V)(((-d_462) * 4D)))).Put("x", ((V)((d_462 * 1D)))).PutK(GetC(k_460, "hx", ref _ic505[120]), ((V)((LtN(s_458, 0D) ? (-12D) : 12D)))).V), ((V)("o"))), "to", ref _mc506[122], ((V)(240D)), Call(o_13, V.Undef, NOHANDS_14, NewObj(5).Put("tilt", ((V)(0D))).Put("x", ((V)(0D))).Put("turn", ((V)(0D))).PutK(GetC(k_460, "arm", ref _ic505[118]), ((V)(0D))).PutK(GetC(j_461, "arm", ref _ic505[119]), ((V)(0D))).V), ((V)("io")));
Call(huff_36, V.Undef, t_503, ((V)((-ToNum(s_458)))));
return default;
}, 1, "", true), ((V)("Pushed too long: his face turns angry and he gives your finger one big shove off his side, then folds his arms and turns away... and can't stay cross.")));
return default;
}, 1, "", true);
Call(side_250, V.Undef, ((V)((-1D))));
Call(side_250, V.Undef, ((V)(1D)));
foot_251 = Fn((V _arrowThis514, int _argc507, V s_513, V _a510, V _a511, V _a512, V[] _rest508) => {
V k_515 = default;
V j_516 = default;
double d_517 = 0;
k_515 = Call(S_10, V.Undef, s_513);
j_516 = Call(S_10, V.Undef, ((V)((-ToNum(s_513)))));
d_517 = (-ToNum(s_513));
Call(mk_29, V.Undef, ((V)(string.Concat("hold_foot", (LtN(s_513, 0D) ? "L" : "R")))), ((V)(string.Concat((LtN(s_513, 0D) ? "Left" : "Right"), " foot"))), ((V)("Foot pinned to the floor: he looks down at it, wide-eyed with a surprised grin - and keeps that look. He yanks to pull it free and can't - tugs, wobbles with his arms flung out, tugs again. Let go and the foot pops free; he shakes it out.")), Arr(((V)((LtN(s_513, 0D) ? 38D : 62D))), ((V)(92D))), FnTup((V _arrowThis525, int _argc518, V t_524, V _a521, V _a522, V _a523, V[] _rest519) => {
MC[] _mc529 = _mc;
IC[] _ic530 = _ic;
V A_526 = default;
V LP_527 = default;
V B_528 = default;
InvokeC(InvokeC(t_524, "to", ref _mc529[123], ((V)(90D)), Lit(ref _sh[85], _ln[85], ((V)(1.1)), ((V)(0.06)), ((V)(0.5)), ((V)(0.8)), ((V)(0.3)), ((V)(0.4)), ((V)(1D)), ((V)((ToNum(s_513) * 0.5))), ((V)((-0.3))), ((V)((ToNum(s_513) * 0.12)))), ((V)("o"))), "to", ref _mc529[124], ((V)(110D)), Lit(ref _sh[84], _ln[84], ((V)(0.03))), ((V)("io")));
A_526 = GetC(t_524, "t", ref _ic530[121]);
LP_527 = Fn((V _arrowThis537, int _argc531, V _a533, V _a534, V _a535, V _a536, V[] _rest532) => {
MC[] _mc541 = _mc;
IC[] _ic540 = _ic;
{
double i_538 = 0;
i_538 = 0D;
while (true) {
if (!((i_538 < 3D))) break;
InvokeC(InvokeC(Invoke(InvokeC(t_524, "to", ref _mc541[125], ((V)(150D)), NewObj(7).Put("tilt", ((V)((d_517 * 5.5)))).Put("x", ((V)((d_517 * 1.3)))).Put("lean", ((V)((d_517 * 2.5)))).Put("sq", ((V)((-0.05)))).PutK(GetC(j_516, "foot", ref _ic540[123]), ((V)(1.6))).Put("armL", ((V)(42D))).Put("armR", ((V)(42D))).V, ((V)("o"))), "osc", ((V)(240D)), ((V)(3D)), Lit(ref _sh[87], _ln[87], ((V)((d_517 * 7D)))), Lit(ref _sh[88], _ln[88], ((V)((d_517 * 4.5)))), ((V)("io"))), "to", ref _mc541[126], ((V)(150D)), NewObj(7).Put("tilt", ((V)(((-d_517) * 1D)))).Put("x", ((V)(0D))).Put("lean", ((V)(0D))).Put("sq", ((V)(0.05))).PutK(GetC(j_516, "foot", ref _ic540[122]), ((V)(0D))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).V, ((V)("o"))), "to", ref _mc541[127], ((V)(110D)), Lit(ref _sh[86], _ln[86], ((V)(0D)), ((V)(0.03)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_538++;
}
}
return default;
}, 0, "", true);
Call(LP_527, V.Undef);
B_528 = GetC(t_524, "t", ref _ic530[124]);
if (Truthy(GetC(t_524, "mad", ref _ic530[125]))) {
Call(LP_527, V.Undef);
return Tup.Of(GetC(t_524, "t", ref _ic530[126]));
}
InvokeC(InvokeC(t_524, "to", ref _mc529[128], ((V)(100D)), NewObj(9).Put("prs", ((V)(0D))).PutK(GetC(k_515, "foot", ref _ic530[128]), ((V)(5.5))).Put("lift", ((V)(1.2))).Put("tilt", ((V)(((-d_517) * 4D)))).Put("sq", ((V)((-0.08)))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("wide", ((V)(0.8))).Put("open", ((V)(0.3))).V, ((V)("o"))), "to", ref _mc529[129], ((V)(200D)), NewObj(7).Put("lift", ((V)(0D))).PutK(GetC(k_515, "foot", ref _ic530[127]), ((V)(3D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0.03))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).Put("wide", ((V)(0.2))).V, ((V)("io")));
Call(pawShake_20, V.Undef, t_524, s_513, ((V)(1D)));
InvokeC(InvokeC(InvokeC(t_524, "to", ref _mc529[130], ((V)(220D)), Lit(ref _sh[90], _ln[90], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc529[131], ((V)(200D))), "to", ref _mc529[132], ((V)(200D)), Lit(ref _sh[89], _ln[89], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return new Tup(A_526, B_528);
return default;
}, 1, "", true), Fn((V _arrowThis549, int _argc542, V t_548, V _a545, V _a546, V _a547, V[] _rest543) => {
MC[] _mc551 = _mc;
IC[] _ic550 = _ic;
Call(grr_34, V.Undef, t_548, Lit(ref _sh[91], _ln[91], ((V)(0.8))));
InvokeC(InvokeC(InvokeC(t_548, "to", ref _mc551[133], ((V)(110D)), Call(o_13, V.Undef, YELL_35, NewObj(5).Put("prs", ((V)(0D))).PutK(GetC(k_515, "foot", ref _ic550[130]), ((V)(6D))).Put("tilt", ((V)(((-d_517) * 3D)))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).V), ((V)("o"))), "to", ref _mc551[134], ((V)(130D)), NewObj(3).PutK(GetC(k_515, "foot", ref _ic550[129]), ((V)(0D))).Put("sq", ((V)(0.12))).Put("tilt", ((V)(0D))).V, ((V)("i"))), "to", ref _mc551[135], ((V)(160D)), Lit(ref _sh[92], _ln[92], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(huff_36, V.Undef, t_548, ((V)((-ToNum(s_513)))));
return default;
}, 1, "", true), ((V)("Pinned too long: his face turns angry, he yanks his foot free and stomps it down, then folds his arms and looks away... and can't stay cross.")));
return default;
}, 1, "", true);
Call(foot_251, V.Undef, ((V)((-1D))));
Call(foot_251, V.Undef, ((V)(1D)));
Call(mk_29, V.Undef, ((V)("hold_tail")), ((V)("Tail")), ((V)("Tail caught: a wide-eyed, giggly \"hey!\" face, eyes on his tail - and that face stays. He glances back at it, then tries to march away - feet going, arms pumping, nowhere fast - looking back over his shoulder. Let go and he shoots forward, stumbles, and turns round with a cheeky head-tilt grin, tail swishing.")), Arr(((V)(86D)), ((V)(70D))), FnTup((V _arrowThis559, int _argc552, V t_558, V _a555, V _a556, V _a557, V[] _rest553) => {
MC[] _mc565 = _mc;
IC[] _ic566 = _ic;
V p0_560 = default;
V A_561 = default;
V LP_562 = default;
V B_563 = default;
V a_564 = default;
InvokeC(t_558, "to", ref _mc565[136], ((V)(90D)), Lit(ref _sh[93], _ln[93], ((V)(1.1)), ((V)((-0.3))), ((V)(12D)), ((V)(0.1)), ((V)(0.8)), ((V)(0.5)), ((V)(0.85)), ((V)(0.4)), ((V)(0.9))), ((V)("o")));
InvokeC(InvokeC(t_558, "to", ref _mc565[137], ((V)(240D)), Lit(ref _sh[94], _ln[94], ((V)(34D)), ((V)(0.55)), ((V)(0.05))), ((V)("io"))), "wait", ref _mc565[138], ((V)(100D)));
p0_560 = Lit(ref _sh[95], _ln[95], ((V)((-14D))), ((V)((-0.25))), ((V)((-2.5))), ((V)((-1.5))), ((V)((-4D))), ((V)(16D)), ((V)((-0.4))), ((V)(0D)), ((V)(0D)), ((V)(0.05)));
InvokeC(t_558, "to", ref _mc565[139], ((V)(240D)), p0_560, ((V)("io")));
A_561 = GetC(t_558, "t", ref _ic566[131]);
LP_562 = Fn((V _arrowThis573, int _argc567, V _a569, V _a570, V _a571, V _a572, V[] _rest568) => {
MC[] _mc577 = _mc;
{
double i_574 = 0;
i_574 = 0D;
while (true) {
if (!((i_574 < 6D))) break;
double a_576 = 0;
a_576 = (i_574 % 2D);
InvokeC(InvokeC(t_558, "to", ref _mc577[140], ((V)(120D)), Lit(ref _sh[97], _ln[97], ((V)((NumTruthy(a_576) ? 0D : 3D))), ((V)((NumTruthy(a_576) ? 3D : 0D))), ((V)((NumTruthy(a_576) ? 32D : 4D))), ((V)((NumTruthy(a_576) ? 4D : 32D))), ((V)((-2.2))), ((V)(0.02))), ((V)("o"))), "to", ref _mc577[141], ((V)(100D)), Lit(ref _sh[96], _ln[96], ((V)(0D)), ((V)(0D)), ((V)((-1.5))), ((V)(0.05))), ((V)("i")));
i_574++;
}
}
InvokeC(InvokeC(InvokeC(t_558, "to", ref _mc577[142], ((V)(220D)), Lit(ref _sh[98], _ln[98], ((V)(30D)), ((V)(0.55)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc577[143], ((V)(260D))), "to", ref _mc577[144], ((V)(220D)), p0_560, ((V)("io")));
return default;
}, 0, "", true);
Call(LP_562, V.Undef);
B_563 = GetC(t_558, "t", ref _ic566[132]);
if (Truthy(GetC(t_558, "mad", ref _ic566[133]))) {
Call(LP_562, V.Undef);
return Tup.Of(GetC(t_558, "t", ref _ic566[134]));
}
InvokeC(InvokeC(InvokeC(InvokeC(t_558, "to", ref _mc565[145], ((V)(110D)), Lit(ref _sh[102], _ln[102], ((V)(0D)), ((V)((-7D))), ((V)((-4.5))), ((V)((-9D))), ((V)(0.4)), ((V)(0D)), ((V)(50D)), ((V)(50D)), ((V)(0.8)), ((V)(0.4)), ((V)(0D))), ((V)("o"))), "to", ref _mc565[146], ((V)(130D)), Lit(ref _sh[101], _ln[101], ((V)(3.5))), ((V)("o"))), "to", ref _mc565[147], ((V)(160D)), Lit(ref _sh[100], _ln[100], ((V)(0D)), ((V)((-2D))), ((V)(0.08))), ((V)("i"))), "to", ref _mc565[148], ((V)(220D)), Lit(ref _sh[99], _ln[99], ((V)(1D)), ((V)((-1D))), ((V)(0D)), ((V)(8D)), ((V)(8D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_558, "to", ref _mc565[149], ((V)(380D)), Lit(ref _sh[105], _ln[105], ((V)(0D)), ((V)(0D)), ((V)((-0.1))), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0.3)), ((V)(1D)), ((V)(1D)), ((V)(0.9))), ((V)("io"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[103], _ln[103], ((V)(26D))), Lit(ref _sh[104], _ln[104], ((V)((-16D)))), ((V)("io"))), "wait", ref _mc565[150], ((V)(120D)));
InvokeC(t_558, "to", ref _mc565[151], ((V)(380D)), Lit(ref _sh[106], _ln[106], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_564 = GetC(t_558, "t", ref _ic566[135]);
InvokeC(t_558, "to", ref _mc565[152], ((V)(420D)), Lit(ref _sh[107], _ln[107], ((V)(0D))), ((V)("io")));
Call(para_19, V.Undef, t_558, a_564, Fn((V _arrowThis585, int _argc578, V u_584, V _a581, V _a582, V _a583, V[] _rest579) => {
return Call(steps_15, V.Undef, u_584, ((V)(420D)), ((V)(2D)), ((V)(2.2)));
}, 1, "", true));
return new Tup(A_561, B_563);
return default;
}, 1, "", true), Fn((V _arrowThis593, int _argc586, V t_592, V _a589, V _a590, V _a591, V[] _rest587) => {
MC[] _mc595 = _mc;
IC[] _ic596 = _ic;
V a_594 = default;
Call(grr_34, V.Undef, t_592, Lit(ref _sh[108], _ln[108], ((V)(0.9))));
InvokeC(InvokeC(InvokeC(t_592, "to", ref _mc595[153], ((V)(110D)), Call(o_13, V.Undef, YELL_35, Lit(ref _sh[111], _ln[111], ((V)(0D)), ((V)(0.9)), ((V)((-20D))), ((V)((-4D))), ((V)((-3D))), ((V)((-5D))))), ((V)("o"))), "to", ref _mc595[154], ((V)(200D)), Lit(ref _sh[110], _ln[110], ((V)((-1D))), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc595[155], ((V)(320D)), Lit(ref _sh[109], _ln[109], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
Call(huff_36, V.Undef, t_592, ((V)(1D)));
a_594 = GetC(t_592, "t", ref _ic596[136]);
InvokeC(t_592, "to", ref _mc595[156], ((V)(380D)), Lit(ref _sh[112], _ln[112], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(para_19, V.Undef, t_592, a_594, Fn((V _arrowThis604, int _argc597, V u_603, V _a600, V _a601, V _a602, V[] _rest598) => {
return Call(steps_15, V.Undef, u_603, ((V)(380D)), ((V)(2D)), ((V)(2.2)));
}, 1, "", true));
return default;
}, 1, "", true), ((V)("Held too long: his face turns angry, he yanks his tail free with a lurch, turns round, folds his arms and turns his nose up... and can't stay cross.")));
return default;
}, 0, "", true);
EAR_38 = InvokeC(((V)("mittens biscuit bean zippy quill mamapaws mimi truffle poppy chilla nibbles waffles duchess clover teddy acorn fawn hoot panko leo kiko lumi hana unibun gumdrop batty hexie mumbles pixie jinni")), "split", ref _mc214[157], ((V)(" ")));
NOSE_39 = InvokeC(((V)("mittens biscuit bean zippy quill mamapaws mimi truffle poppy chilla nibbles waffles duchess clover tilly pico puddles teddy acorn fawn hoot panko leo pip sealy hexie drako ember")), "split", ref _mc214[158], ((V)(" ")));
NOFEET_40 = InvokeC(((V)("sunny scoop flossie bunbun boba corny perry coco tutti finn sealy octo jelli marina pearl bubbly breeze aurora boo jinni puddi cakey twinkle")), "split", ref _mc214[159], ((V)(" ")));
ARMUP_41 = InvokeC(((V)("dunkie frybo sunny noodle bao frankie toco churro scoop chefbun flossie mallow bunbun choco boba peppi nori khinki maki corny nana appy blueby razzy bing perry mangie pina melo peachy plummy avo berri lemmy kiwi pitaya clemmy coco grana tutti pip finn puff seaturtle sealy octo jelli pearl sprout nimbo plip breeze bubbly zappi twinkle aurora floof ember cuppy chip twisty crois maca puddi mochi cakey gourdy kernel boo")), "split", ref _mc214[160], ((V)(" ")));
WIDE_42 = InvokeC(((V)("moss gourdy kiko frankie toco bunbun mallow bao chefbun noodle melo peppi maca puddi cakey crois twisty nimbo breeze aurora seaturtle shelly poppy mamapaws zappi sprout floof puff batty countsquishula aeroswift pitaya tutti dusty crystalline phantasm chronoshade hoot drako")), "split", ref _mc214[161], ((V)(" ")));
TAIL_43 = InvokeC(((V)("mittens zippy mimi truffle duchess pico acorn leo drako hexie mumbles finn sealy pearl aurora")), "split", ref _mc214[162], ((V)(" ")));
HAS_44 = Fn((V _arrowThis612, int _argc605, V k_611, V _a608, V _a609, V _a610, V[] _rest606) => {
MC[] _mc613 = _mc;
IC[] _ic614 = _ic;
return New(GV("Set", ref _ic614[137]), InvokeC(Arr(((V)("head")), ((V)("cheek")), ((V)("belly")), ((V)("side"))), "concat", ref _mc613[167], (Truthy(InvokeC(EAR_38, "includes", ref _mc613[163], k_611)) ? Arr(((V)("ear"))) : Arr()), (Truthy(InvokeC(NOSE_39, "includes", ref _mc613[164], k_611)) ? Arr(((V)("nose"))) : Arr()), (Truthy(InvokeC(NOFEET_40, "includes", ref _mc613[165], k_611)) ? Arr() : Arr(((V)("foot")))), (Truthy(InvokeC(TAIL_43, "includes", ref _mc613[166], k_611)) ? Arr(((V)("tail"))) : Arr())));
}, 1, "", true);
ORDER_45 = Arr(((V)("hold_head")), ((V)("hold_belly")), ((V)("hold_cheekL")), ((V)("hold_earR")), ((V)("hold_nose")), ((V)("hold_sideL")), ((V)("hold_footR")), ((V)("hold_tail")), ((V)("hold_cheekR")), ((V)("hold_earL")), ((V)("hold_sideR")), ((V)("hold_footL")));
KEYS_46 = InvokeC(((V)("mittens dunkie frybo sunny noodle bao frankie toco churro scoop chefbun flossie mallow bunbun choco boba peppi nori khinki maki corny nana appy blueby razzy bing perry mangie pina melo peachy plummy avo berri lemmy kiwi pitaya clemmy coco grana tutti pip finn puff seaturtle sealy octo jelli marina pearl biscuit bean zippy quill mamapaws tilly mimi truffle poppy pico chilla nibbles waffles duchess ribbit shelly clover puddles teddy acorn fawn moss hoot panko leo kiko sprout nimbo plip breeze dusty bubbly zappi twinkle lumi aurora hana boo pixie floof unibun gumdrop ember drako jinni cuppy chip twisty crois maca puddi mochi cakey sugarplum wisecrack crystalline aeroswift magmara gigagrowth phantasm chronoshade gourdy batty kernel hexie mumbles hocus countsquishula")), "split", ref _mc214[168], ((V)(" ")));
InvokeC(KEYS_46, "forEach", ref _mc214[170], Fn((V _arrowThis622, int _argc615, V k_621, V _a618, V _a619, V _a620, V[] _rest616) => {
MC[] _mc633 = _mc;
IC[] _ic634 = _ic;
V sq_623 = default;
KEY_23 = k_621;
A_24 = Call(HAS_44, V.Undef, k_621);
D_25 = SetK(DESC_17, k_621, (GetK(DESC_17, k_621) is var _t624 && Truthy(_t624) ? _t624 : NewObj(0).V));
Call(make_37, V.Undef);
sq_623 = InvokeC(ORDER_45, "filter", ref _mc633[169], Fn((V _arrowThis632, int _argc625, V n_631, V _a628, V _a629, V _a630, V[] _rest626) => {
return GetK(ST_22, ((V)(JsStrBuf.Begin().V(n_631).S("@").V(k_621).End())));
}, 1, "", true));
SetK(ST_22, ((V)(JsStrBuf.Begin().S("hold_all@").V(k_621).End())), Lit(ref _sh[113], _ln[113], sq_623, NewObj(0).V));
SetC(D_25, "hold_all", Arr(((V)("Every spot in turn")), ((V)(JsStrBuf.Begin().S("Plays all ").V(GetLen(sq_623)).S(" hold reactions one after another.").End()))), ref _ic634[138]);
return default;
}, 1, "", true));
InvokeC(R_8, "add", ref _mc214[171], ST_22);
ITEMS_47 = InvokeC(Arr(((V)("hold_all")), ((V)("hold_head")), ((V)("hold_earL")), ((V)("hold_earR")), ((V)("hold_cheekL")), ((V)("hold_cheekR")), ((V)("hold_nose")), ((V)("hold_belly")), ((V)("hold_sideL")), ((V)("hold_sideR")), ((V)("hold_footL")), ((V)("hold_footR")), ((V)("hold_tail"))), "reduce", ref _mc214[173], Fn((V _arrowThis643, int _argc635, V a_641, V n_642, V _a639, V _a640, V[] _rest636) => {
MC[] _mc644 = _mc;
return InvokeC(a_641, "concat", ref _mc644[172], (SEqS(n_642, "hold_all") ? Arr(n_642) : Arr(n_642, ((V)(JsStrBuf.Begin().V(n_642).S("_mad").End())))));
}, 2, "", true), Arr());
DM_48 = GetC(DESC_17, "mittens", ref _ic49[139]);
if (!(Truthy(InvokeC(GetC(R_8, "GROUPS", ref _ic49[141]), "some", ref _mc214[174], Fn((V _arrowThis652, int _argc645, V g_651, V _a648, V _a649, V _a650, V[] _rest646) => {
IC[] _ic653 = _ic;
return (SEqS(GetC(g_651, "name", ref _ic653[140]), "Hold & squish") ? V.True : V.False);
}, 1, "", true))))) {
V i_654 = default;
i_654 = InvokeC(GetC(R_8, "GROUPS", ref _ic49[143]), "findIndex", ref _mc214[175], Fn((V _arrowThis662, int _argc655, V g_661, V _a658, V _a659, V _a660, V[] _rest656) => {
IC[] _ic663 = _ic;
return (SEqS(GetC(g_661, "name", ref _ic663[142]), "Poke") ? V.True : V.False);
}, 1, "", true));
InvokeC(GetC(R_8, "GROUPS", ref _ic49[144]), "splice", ref _mc214[177], Add(i_654, ((V)(1D))), ((V)(0D)), Lit(ref _sh[114], _ln[114], ((V)("Hold & squish")), ((V)("Press and hold a spot")), InvokeC(ITEMS_47, "map", ref _mc214[176], FnTup((V _arrowThis671, int _argc664, V n_670, V _a667, V _a668, V _a669, V[] _rest665) => {
return new Tup(n_670, GetI(GetK(DM_48, n_670), 0), GetI(GetK(DM_48, n_670), 1));
}, 1, "", true))));
}
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
