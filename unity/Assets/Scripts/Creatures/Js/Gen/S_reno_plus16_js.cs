// reno-plus16.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus16_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(112);
_mc = NewMC(214);
_sh = new Shape[248];
_ln = new string[][] {
new string[] { "length" },
new string[] { "emit", "noOut" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "mat", "soft" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "shine" },
new string[] { "q", "n" },
new string[] { "q", "n", "cap" },
new string[] { "q", "n", "cap" },
new string[] { "faces", "pts", "col", "soft", "shine", "emit", "cv", "zb", "noOut", "part", "op", "mat" },
new string[] { "n" },
new string[] { "k", "n", "shine" },
new string[] { "k", "n", "sy", "shine", "mat" },
new string[] { "k", "n", "shine", "mat", "noOut" },
new string[] { "k", "n", "shine", "noOut" },
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "r", "bev" },
new string[] { "r", "bev" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "k", "n", "sz", "noOut", "shine" },
new string[] { "k", "n", "sy", "noOut", "shine" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw", "noOut" },
new string[] { "r", "yaw", "noOut" },
new string[] { "sy", "sx", "k", "n", "shine" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut", "mat" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n", "rg" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "noOut", "mat" },
new string[] { "k", "n", "sz", "noOut", "shine" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "yaw" },
new string[] { "k", "n", "sy", "noOut" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "r" },
new string[] { "r", "bev", "soft" },
new string[] { "soft" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "soft" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "soft" },
new string[] { "sx", "sy", "sz", "k", "n", "shine", "noOut" },
new string[] { "sz", "k", "n", "noOut", "mat" },
new string[] { "sz", "k", "n", "noOut", "mat" },
new string[] { "r", "soft" },
new string[] { "r", "bev", "soft" },
new string[] { "r", "noOut", "mat" },
new string[] { "n" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "r" },
new string[] { "r", "bev", "soft" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "rb", "soft" },
new string[] { "r", "noOut", "mat" },
new string[] { "r", "soft" },
new string[] { "n" },
new string[] { "r", "noOut" },
new string[] { "r", "soft" },
new string[] { "r", "bev", "soft" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "r", "soft" },
new string[] { "r", "bev", "soft" },
new string[] { "k", "n", "sz" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "sy", "sz", "k", "n" },
new string[] { "sy", "sz", "k", "n", "part", "mat", "shine" },
new string[] { "shell", "part", "oc", "ox", "oy", "fz" },
new string[] { "x", "z", "h" },
new string[] { "ow", "oh", "oc" },
new string[] { "k", "n", "part" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "op", "rg" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "under" },
new string[] { "w", "d", "act", "seats", "anim", "pad", "build", "fx" },
new string[] { "x", "z", "h" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "rb" },
new string[] { "r", "rb" },
new string[] { "sz", "k", "n" },
new string[] { "r", "bev" },
new string[] { "r", "bev" },
new string[] { "r", "noOut" },
new string[] { "n" },
new string[] { "k", "n", "sz", "noOut" },
new string[] { "n", "rg" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "k", "n", "sy", "shine" },
new string[] { "r", "yaw" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "r", "yaw", "noOut", "mat" },
new string[] { "r", "yaw", "noOut" },
new string[] { "front" },
new string[] { "w", "d", "act", "seats", "build", "fx" },
new string[] { "x", "z", "h" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "rz", "yaw", "n", "rg" },
new string[] { "n", "rz", "rg" },
new string[] { "k", "n", "sy", "noOut", "shine" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "n" },
new string[] { "k", "n", "sy" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "r", "bev" },
new string[] { "k", "n", "sy", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k", "n", "sz", "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "soft" },
new string[] { "n" },
new string[] { "r", "bev" },
new string[] { "k", "n", "sy", "noOut" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "ow", "oh", "oc" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "soft" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "front", "under" },
new string[] { "w", "d", "act", "seats", "anim", "pad", "build", "fx" },
new string[] { "r", "mat" },
new string[] { "r", "mat", "noOut" },
new string[] { "r", "mat" },
new string[] { "r", "mat", "noOut" },
new string[] { "x", "z", "h" },
new string[] { "r", "mat" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "front" },
new string[] { "w", "d", "act", "seats", "build", "fx" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "name", "spec", "note" },
new string[] { "name", "spec", "colors", "note" },
new string[] { "name", "spec", "note" },
new string[] { "name", "spec", "note" },
new string[] { "name", "spec", "colors", "live", "note" },
new string[] { "name", "spec", "note" },
new string[] { "name", "spec", "note" },
new string[] { "name", "spec", "colors", "note" },
new string[] { "name", "spec", "colors", "note" },
new string[] { "name", "spec", "note" },
new string[] { "name", "spec", "colors", "live", "note" },
new string[] { "name", "spec", "note" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "MOV-013", "MOV-033", "MOV-053", "MOV-073", "MOV-093", "MOV-101", "MOV-016", "MOV-036", "MOV-056", "MOV-076", "MOV-096", "MOV-019", "MOV-003", "MOV-023", "MOV-043", "MOV-063", "MOV-083", "MOV-007", "MOV-047", "MOV-067", "MOV-087", "MOV-017", "MOV-037", "MOV-057", "MOV-077", "MOV-097", "MOV-008", "MOV-028", "MOV-048", "MOV-068", "MOV-088" },
new string[] { "loft", "xf", "tilt", "tiltAll", "rotF", "rod", "pipe", "fxEll", "frame", "kern", "cup", "holder", "bobA", "an", "FONT", "W_", "M_", "F_", "L_", "PL", "G_", "em", "rep" }
};
Call(Named(boot_72 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic68 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cyl_13 = default;
V ball_14 = default;
V slab_15 = default;
V slabX_16 = default;
V arcW_17 = default;
V disc_18 = default;
V pillowY_19 = default;
V pillowZ_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V N_24 = default;
double PI_25 = 0;
V GOLD_26 = default;
V CH_27 = default;
V rep_28 = default;
V em_29 = default;
V W__30 = default;
V M__31 = default;
V F__32 = default;
V L__33 = default;
V PL_34 = default;
V G__35 = default;
V cr_36 = default;
V dt_37 = default;
V rotF_38 = default;
V xf_39 = default;
V tilt_40 = default;
V tiltAll_41 = default;
V newell_42 = default;
V loft_43 = default;
V rod_44 = default;
V pipe_45 = default;
V n4_46 = default;
V P2_47 = default;
V an_48 = default;
V bobA_49 = default;
V fxEll_50 = default;
V FONT_51 = default;
V mtx_52 = default;
V frame_53 = default;
V kern_54 = default;
V cup_55 = default;
V holder_56 = default;
V PIL33_57 = default;
V egg_58 = default;
V partOf_59 = default;
V BBR_60 = default;
V bbAt_61 = default;
V COUCH_62 = default;
V POD_63 = default;
V CORD_64 = default;
V VELC_65 = default;
V EGG_66 = default;
V edit15_67 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic68[0]), "RenoDraw", ref _ic68[1]);
X_9 = GetC(GV("window", ref _ic68[2]), "House3D", ref _ic68[3]);
if (!(Truthy((((RD_8 is var _t69 && !Truthy(_t69) ? _t69 : GetC(RD_8, "PLUS15", ref _ic68[4])) is var _t70 && !Truthy(_t70) ? _t70 : X_9) is var _t71 && !Truthy(_t71) ? _t71 : GetC(X_9, "K", ref _ic68[5]))))) {
Call(GV("setTimeout", ref _ic68[6]), V.Undef, boot_72.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS16", ref _ic68[7]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic68[8]);
{ V _t73 = K_10;
if (_t73.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t73));
{ V _t74 = Get(_t73, "solid");
solid_11 = _t74; }
{ V _t75 = Get(_t73, "box");
box_12 = _t75; }
{ V _t76 = Get(_t73, "cyl");
cyl_13 = _t76; }
{ V _t77 = Get(_t73, "ball");
ball_14 = _t77; }
{ V _t78 = Get(_t73, "slab");
slab_15 = _t78; }
{ V _t79 = Get(_t73, "slabX");
slabX_16 = _t79; }
{ V _t80 = Get(_t73, "arcW");
arcW_17 = _t80; }
{ V _t81 = Get(_t73, "disc");
disc_18 = _t81; }
{ V _t82 = Get(_t73, "pillowY");
pillowY_19 = _t82; }
{ V _t83 = Get(_t73, "pillowZ");
pillowZ_20 = _t83; }
{ V _t84 = Get(_t73, "shade");
shade_21 = _t84; }
{ V _t85 = Get(_t73, "mix");
mix_22 = _t85; }
{ V _t86 = Get(_t73, "f1");
f1_23 = _t86; } }
N_24 = GetC(RD_8, "N", ref _ic68[9]);
PI_25 = System.Math.PI;
GOLD_26 = ((V)("#e2b14a"));
CH_27 = ((V)("#d5dde2"));
rep_28 = Fn((V _arrowThis95, int _argc87, V n_93, V f_94, V _a91, V _a92, V[] _rest88) => {
return Array_from(Lit(ref _sh[0], _ln[0], n_93), Fn((V _arrowThis104, int _argc96, V __102, V i_103, V _a100, V _a101, V[] _rest97) => {
return Call(f_94, V.Undef, i_103);
}, 2, "", true));
}, 2, "", true);
em_29 = Fn((V _arrowThis112, int _argc105, V o_111, V _a108, V _a109, V _a110, V[] _rest106) => {
return Object_assign(Lit(ref _sh[1], _ln[1], ((V)(1D)), ((V)(1D))), (o_111 is var _t113 && Truthy(_t113) ? _t113 : NewObj(0).V));
}, 1, "", true);
W__30 = Fn((V _arrowThis121, int _argc114, V o_120, V _a117, V _a118, V _a119, V[] _rest115) => {
return Object_assign(Lit(ref _sh[2], _ln[2], ((V)("wood"))), (o_120 is var _t122 && Truthy(_t122) ? _t122 : NewObj(0).V));
}, 1, "", true);
M__31 = Fn((V _arrowThis130, int _argc123, V o_129, V _a126, V _a127, V _a128, V[] _rest124) => {
return Object_assign(Lit(ref _sh[3], _ln[3], ((V)("metal"))), (o_129 is var _t131 && Truthy(_t131) ? _t131 : NewObj(0).V));
}, 1, "", true);
F__32 = Fn((V _arrowThis139, int _argc132, V o_138, V _a135, V _a136, V _a137, V[] _rest133) => {
return Object_assign(Lit(ref _sh[4], _ln[4], ((V)("fab")), ((V)(1D))), (o_138 is var _t140 && Truthy(_t140) ? _t140 : NewObj(0).V));
}, 1, "", true);
L__33 = Fn((V _arrowThis148, int _argc141, V o_147, V _a144, V _a145, V _a146, V[] _rest142) => {
return Object_assign(Lit(ref _sh[5], _ln[5], ((V)("lea"))), (o_147 is var _t149 && Truthy(_t149) ? _t149 : NewObj(0).V));
}, 1, "", true);
PL_34 = Fn((V _arrowThis157, int _argc150, V o_156, V _a153, V _a154, V _a155, V[] _rest151) => {
return Object_assign(Lit(ref _sh[6], _ln[6], ((V)("pl"))), (o_156 is var _t158 && Truthy(_t158) ? _t158 : NewObj(0).V));
}, 1, "", true);
G__35 = Fn((V _arrowThis166, int _argc159, V o_165, V _a162, V _a163, V _a164, V[] _rest160) => {
return Object_assign(Lit(ref _sh[7], _ln[7], ((V)(1D))), (o_165 is var _t167 && Truthy(_t167) ? _t167 : NewObj(0).V));
}, 1, "", true);
cr_36 = FnTup((V _arrowThis176, int _argc168, V a_174, V b_175, V _a172, V _a173, V[] _rest169) => {
return new Tup(((V)(((ToNum(GetI(a_174, 1)) * ToNum(GetI(b_175, 2))) - (ToNum(GetI(a_174, 2)) * ToNum(GetI(b_175, 1)))))), ((V)(((ToNum(GetI(a_174, 2)) * ToNum(GetI(b_175, 0))) - (ToNum(GetI(a_174, 0)) * ToNum(GetI(b_175, 2)))))), ((V)(((ToNum(GetI(a_174, 0)) * ToNum(GetI(b_175, 1))) - (ToNum(GetI(a_174, 1)) * ToNum(GetI(b_175, 0)))))));
}, 2, "", true);
dt_37 = Fn((V _arrowThis185, int _argc177, V a_183, V b_184, V _a181, V _a182, V[] _rest178) => {
return ((V)((((ToNum(GetI(a_183, 0)) * ToNum(GetI(b_184, 0))) + (ToNum(GetI(a_183, 1)) * ToNum(GetI(b_184, 1)))) + (ToNum(GetI(a_183, 2)) * ToNum(GetI(b_184, 2))))));
}, 2, "", true);
rotF_38 = Fn((V _arrowThis194, int _argc186, V ax_192, V an_193, V _a190, V _a191, V[] _rest187) => {
MC[] _mc208 = _mc;
V L_195 = default;
V k_196 = default;
double c_197 = 0;
double s_198 = 0;
L_195 = (((V)(Hypot(ToNum(GetI(ax_192, 0)), ToNum(GetI(ax_192, 1)), ToNum(GetI(ax_192, 2))))) is var _t199 && Truthy(_t199) ? _t199 : ((V)(1D)));
k_196 = InvokeC(ax_192, "map", ref _mc208[0], Fn((V _arrowThis207, int _argc200, V v_206, V _a203, V _a204, V _a205, V[] _rest201) => {
return ((V)((ToNum(v_206) / ToNum(L_195))));
}, 1, "", true));
c_197 = FdLibm.Cos(ToNum(an_193));
s_198 = FdLibm.Sin(ToNum(an_193));
return Fn((V _arrowThis216, int _argc209, V v_215, V _a212, V _a213, V _a214, V[] _rest210) => {
MC[] _mc227 = _mc;
V kv_217 = default;
V kd_218 = default;
kv_217 = Call(cr_36, V.Undef, k_196, v_215);
kd_218 = Call(dt_37, V.Undef, k_196, v_215);
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc227[1], Fn((V _arrowThis226, int _argc219, V i_225, V _a222, V _a223, V _a224, V[] _rest220) => {
return ((V)((((ToNum(GetK(v_215, i_225)) * c_197) + (ToNum(GetK(kv_217, i_225)) * s_198)) + ((ToNum(GetK(k_196, i_225)) * ToNum(kd_218)) * (1D - c_197)))));
}, 1, "", true));
return default;
}, 1, "", true);
return default;
}, 2, "", true);
xf_39 = Fn((V _arrowThis238, int _argc228, V S_234, V R_235, V piv_236, V off_237, V[] _rest229) => {
MC[] _mc254 = _mc;
IC[] _ic243 = _ic;
V seen_239 = default;
V mv_240 = default;
piv_236 = (piv_236 is var _t241 && Truthy(_t241) ? _t241 : Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
off_237 = (off_237 is var _t242 && Truthy(_t242) ? _t242 : Arr(((V)(0D)), ((V)(0D)), ((V)(0D))));
seen_239 = New(GV("Set", ref _ic243[10]));
mv_240 = Fn((V _arrowThis251, int _argc244, V p_250, V _a247, V _a248, V _a249, V[] _rest245) => {
MC[] _mc253 = _mc;
Tup q_252 = default;
if (Truthy(InvokeC(seen_239, "has", ref _mc253[2], p_250))) {
return default;
}
InvokeC(seen_239, "add", ref _mc253[3], p_250);
q_252 = CallT(R_235, V.Undef, Arr(((V)((ToNum(GetI(p_250, 0)) - ToNum(GetI(piv_236, 0))))), ((V)((ToNum(GetI(p_250, 1)) - ToNum(GetI(piv_236, 1))))), ((V)((ToNum(GetI(p_250, 2)) - ToNum(GetI(piv_236, 2)))))));
SetIdx(p_250, 0D, Add(Add(q_252.Get(0), GetI(piv_236, 0)), GetI(off_237, 0)));
SetIdx(p_250, 1D, Add(Add(q_252.Get(1), GetI(piv_236, 1)), GetI(off_237, 1)));
SetIdx(p_250, 2D, Add(Add(q_252.Get(2), GetI(piv_236, 2)), GetI(off_237, 2)));
return default;
}, 1, "", true);
InvokeC(GetC(S_234, "pts", ref _ic243[11]), "forEach", ref _mc254[4], mv_240);
InvokeC(GetC(S_234, "faces", ref _ic243[17]), "forEach", ref _mc254[6], Fn((V _arrowThis262, int _argc255, V F_261, V _a258, V _a259, V _a260, V[] _rest256) => {
MC[] _mc265 = _mc;
IC[] _ic264 = _ic;
Tup n_263 = default;
InvokeC(GetC(F_261, "q", ref _ic264[12]), "forEach", ref _mc265[5], mv_240);
n_263 = CallT(R_235, V.Undef, GetC(F_261, "n", ref _ic264[13]));
SetIdx(GetC(F_261, "n", ref _ic264[14]), 0D, n_263.Get(0));
SetIdx(GetC(F_261, "n", ref _ic264[15]), 1D, n_263.Get(1));
SetIdx(GetC(F_261, "n", ref _ic264[16]), 2D, n_263.Get(2));
return default;
}, 1, "", true));
return S_234;
return default;
}, 4, "", true);
tilt_40 = Fn((V _arrowThis276, int _argc266, V S_272, V ax_273, V an_274, V piv_275, V[] _rest267) => {
return Call(xf_39, V.Undef, S_272, Call(rotF_38, V.Undef, ax_273, an_274), piv_275);
}, 4, "", true);
tiltAll_41 = Fn((V _arrowThis287, int _argc277, V L_283, V ax_284, V an_285, V piv_286, V[] _rest278) => {
MC[] _mc296 = _mc;
return InvokeC(L_283, "map", ref _mc296[7], Fn((V _arrowThis295, int _argc288, V S_294, V _a291, V _a292, V _a293, V[] _rest289) => {
return Call(tilt_40, V.Undef, S_294, ax_284, an_285, piv_286);
}, 1, "", true));
}, 4, "", true);
newell_42 = Fn((V _arrowThis304, int _argc297, V q_303, V _a300, V _a301, V _a302, V[] _rest298) => {
V n_305 = default;
n_305 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
{
double i_306 = 0;
i_306 = 0D;
while (true) {
if (!(Lt(((V)(i_306)), GetLen(q_303)))) break;
V a_308 = default;
V b_309 = default;
a_308 = GetIdx(q_303, i_306);
b_309 = GetIdx(q_303, ((i_306 + 1D) % ToNum(GetLen(q_303))));
OpSetK(n_305, ((V)(0D)), 0, ((V)(((ToNum(GetI(a_308, 1)) - ToNum(GetI(b_309, 1))) * ToNum(Add(GetI(a_308, 2), GetI(b_309, 2)))))));
OpSetK(n_305, ((V)(1D)), 0, ((V)(((ToNum(GetI(a_308, 2)) - ToNum(GetI(b_309, 2))) * ToNum(Add(GetI(a_308, 0), GetI(b_309, 0)))))));
OpSetK(n_305, ((V)(2D)), 0, ((V)(((ToNum(GetI(a_308, 0)) - ToNum(GetI(b_309, 0))) * ToNum(Add(GetI(a_308, 1), GetI(b_309, 1)))))));
i_306++;
}
}
return n_305;
return default;
}, 1, "", true);
loft_43 = Fn((V _arrowThis319, int _argc310, V R_316, V col_317, V o_318, V _a315, V[] _rest311) => {
MC[] _mc354 = _mc;
IC[] _ic325 = _ic;
V n_320 = default;
V RR_321 = default;
V faces_322 = default;
V lr_323 = default;
o_318 = (o_318 is var _t324 && Truthy(_t324) ? _t324 : NewObj(0).V);
n_320 = (GetC(o_318, "n", ref _ic325[18]) is var _t326 && Truthy(_t326) ? _t326 : ((V)(24D)));
RR_321 = InvokeC(R_316, "map", ref _mc354[8], Fn((V _arrowThis344, int _argc327, V _a329, V _a330, V _a331, V _a332, V[] _rest328) => {
V y_335 = default;
V cx_337 = default;
V cz_339 = default;
V a_341 = default;
V b_343 = default;
{ V _t333 = ListOf(_a329);
{ V _t334 = GetIdx(_t333, 0D);
y_335 = _t334; }
{ V _t336 = GetIdx(_t333, 1D);
cx_337 = _t336; }
{ V _t338 = GetIdx(_t333, 2D);
cz_339 = _t338; }
{ V _t340 = GetIdx(_t333, 3D);
a_341 = _t340; }
{ V _t342 = GetIdx(_t333, 4D);
b_343 = _t342; }
}
return Call(rep_28, V.Undef, n_320, FnTup((V _arrowThis352, int _argc345, V i_351, V _a348, V _a349, V _a350, V[] _rest346) => {
double t_353 = 0;
t_353 = (((ToNum(i_351) / ToNum(n_320)) * 2D) * PI_25);
return new Tup(Add(cx_337, ((V)((ToNum(a_341) * FdLibm.Cos(t_353))))), y_335, Add(cz_339, ((V)((ToNum(b_343) * FdLibm.Sin(t_353))))));
return default;
}, 1, "", true));
}, 1, "", true));
faces_322 = Arr();
{
double k_355 = 0;
k_355 = 0D;
while (true) {
if (!((k_355 < (ToNum(GetLen(RR_321)) - 1D)))) break;
{
double i_357 = 0;
i_357 = 0D;
while (true) {
if (!(Lt(((V)(i_357)), n_320))) break;
double j_359 = 0;
V q_360 = default;
V nn_361 = default;
double L_362 = 0;
double mx_363 = 0;
double mz_364 = 0;
j_359 = ((i_357 + 1D) % ToNum(n_320));
q_360 = Arr(GetIdx(GetIdx(RR_321, k_355), i_357), GetIdx(GetIdx(RR_321, k_355), j_359), GetIdx(GetIdx(RR_321, (k_355 + 1D)), j_359), GetIdx(GetIdx(RR_321, (k_355 + 1D)), i_357));
nn_361 = Call(newell_42, V.Undef, q_360);
L_362 = Hypot(ToNum(GetI(nn_361, 0)), ToNum(GetI(nn_361, 1)), ToNum(GetI(nn_361, 2)));
if ((L_362 < 0.02)) {
goto _cont358;
}
nn_361 = InvokeC(nn_361, "map", ref _mc354[9], Fn((V _arrowThis372, int _argc365, V v_371, V _a368, V _a369, V _a370, V[] _rest366) => {
return ((V)((ToNum(v_371) / L_362)));
}, 1, "", true));
mx_363 = ((ToNum(Add(Add(Add(GetI(GetI(q_360, 0), 0), GetI(GetI(q_360, 1), 0)), GetI(GetI(q_360, 2), 0)), GetI(GetI(q_360, 3), 0))) / 4D) - (ToNum(Add(GetI(GetIdx(R_316, k_355), 1), GetI(GetIdx(R_316, (k_355 + 1D)), 1))) / 2D));
mz_364 = ((ToNum(Add(Add(Add(GetI(GetI(q_360, 0), 2), GetI(GetI(q_360, 1), 2)), GetI(GetI(q_360, 2), 2)), GetI(GetI(q_360, 3), 2))) / 4D) - (ToNum(Add(GetI(GetIdx(R_316, k_355), 2), GetI(GetIdx(R_316, (k_355 + 1D)), 2))) / 2D));
if ((((mx_363 * ToNum(GetI(nn_361, 0))) + (mz_364 * ToNum(GetI(nn_361, 2)))) < 0D)) {
nn_361 = InvokeC(nn_361, "map", ref _mc354[10], Fn((V _arrowThis380, int _argc373, V v_379, V _a376, V _a377, V _a378, V[] _rest374) => {
return ((V)((-ToNum(v_379))));
}, 1, "", true));
}
PushC(faces_322, ref _mc354[11], Lit(ref _sh[8], _ln[8], q_360, nn_361));
_cont358: ;
i_357++;
}
}
k_355++;
}
}
PushC(faces_322, ref _mc354[12], Lit(ref _sh[9], _ln[9], GetI(RR_321, 0), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)(1D))));
lr_323 = GetIdx(R_316, (ToNum(GetLen(R_316)) - 1D));
if (GtN(GetI(lr_323, 3), 0.4)) {
PushC(faces_322, ref _mc354[13], Lit(ref _sh[10], _ln[10], GetIdx(RR_321, (ToNum(GetLen(RR_321)) - 1D)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(2D))));
}
return Lit(ref _sh[11], _ln[11], faces_322, InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(RR_321).V), col_317, GetC(o_318, "soft", ref _ic325[19]), GetC(o_318, "shine", ref _ic325[20]), GetC(o_318, "emit", ref _ic325[21]), ((V)(1D)), (GetC(o_318, "zb", ref _ic325[22]) is var _t381 && Truthy(_t381) ? _t381 : ((V)(0D))), GetC(o_318, "noOut", ref _ic325[23]), GetC(o_318, "part", ref _ic325[24]), GetC(o_318, "op", ref _ic325[25]), GetC(o_318, "mat", ref _ic325[26]));
return default;
}, 3, "", true);
rod_44 = Fn((V _arrowThis393, int _argc382, V a_388, V b_389, V r_390, V col_391, V[] _rest383) => {
MC[] _mc408 = _mc;
V d_394 = default;
double L_395 = 0;
V u_396 = default;
V S_397 = default;
V ax_398 = default;
double sn_399 = 0;
V o_392 = default;
o_392 = (_argc382 > 4 ? _rest383[0] : V.Undef);
d_394 = Arr(((V)((ToNum(GetI(b_389, 0)) - ToNum(GetI(a_388, 0))))), ((V)((ToNum(GetI(b_389, 1)) - ToNum(GetI(a_388, 1))))), ((V)((ToNum(GetI(b_389, 2)) - ToNum(GetI(a_388, 2))))));
L_395 = Hypot(ToNum(GetI(d_394, 0)), ToNum(GetI(d_394, 1)), ToNum(GetI(d_394, 2)));
u_396 = InvokeC(d_394, "map", ref _mc408[14], Fn((V _arrowThis407, int _argc400, V v_406, V _a403, V _a404, V _a405, V[] _rest401) => {
return ((V)((ToNum(v_406) / L_395)));
}, 1, "", true));
S_397 = Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), r_390, ((V)(L_395)), col_391, Object_assign(Lit(ref _sh[12], _ln[12], ((V)(10D))), (o_392 is var _t409 && Truthy(_t409) ? _t409 : NewObj(0).V)));
ax_398 = Call(cr_36, V.Undef, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), u_396);
sn_399 = Hypot(ToNum(GetI(ax_398, 0)), ToNum(GetI(ax_398, 1)), ToNum(GetI(ax_398, 2)));
return Call(xf_39, V.Undef, S_397, ((sn_399 < 0.000001) ? (GtN(GetI(u_396, 1), 0D) ? Fn((V _arrowThis417, int _argc410, V v_416, V _a413, V _a414, V _a415, V[] _rest411) => {
return v_416;
}, 1, "", true) : Call(rotF_38, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(PI_25)))) : Call(rotF_38, V.Undef, ax_398, ((V)(FdLibm.Atan2(sn_399, ToNum(GetI(u_396, 1))))))), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), a_388);
return default;
}, 5, "", true);
pipe_45 = Fn((V _arrowThis428, int _argc418, V P_424, V r_425, V col_426, V o_427, V[] _rest419) => {
MC[] _mc432 = _mc;
V @out_429 = default;
@out_429 = Arr();
{
double i_430 = 0;
i_430 = 0D;
while (true) {
if (!((i_430 < (ToNum(GetLen(P_424)) - 1D)))) break;
PushC(@out_429, ref _mc432[15], Call(rod_44, V.Undef, GetIdx(P_424, i_430), GetIdx(P_424, (i_430 + 1D)), r_425, col_426, o_427));
i_430++;
}
}
{
double i_433 = 0;
i_433 = 1D;
while (true) {
if (!((i_433 < (ToNum(GetLen(P_424)) - 1D)))) break;
PushC(@out_429, ref _mc432[16], Call(ball_14, V.Undef, GetI(GetIdx(P_424, i_433), 0), ((V)((ToNum(GetI(GetIdx(P_424, i_433), 1)) - ToNum(r_425)))), GetI(GetIdx(P_424, i_433), 2), r_425, col_426, Object_assign(Lit(ref _sh[13], _ln[13], ((V)(3D)), ((V)(8D)), ((V)(0D))), (o_427 is var _t435 && Truthy(_t435) ? _t435 : NewObj(0).V))));
i_433++;
}
}
return @out_429;
return default;
}, 4, "", true);
n4_46 = Fn((V _arrowThis443, int _argc436, V v_442, V _a439, V _a440, V _a441, V[] _rest437) => {
return ((V)((Round((ToNum(v_442) * 10000D)) / 10000D)));
}, 1, "", true);
P2_47 = Fn((V _arrowThis451, int _argc444, V q_450, V _a447, V _a448, V _a449, V[] _rest445) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_450, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_450, 1))).End()));
}, 1, "", true);
an_48 = Fn((V _arrowThis462, int _argc452, V a_458, V v_459, V d_460, V b_461, V[] _rest453) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_458).S("\" values=\"").V(v_459).S("\" dur=\"").V(d_460).S("s\"").S((Truthy(b_461) ? JsStrBuf.Begin().S(" begin=\"").V(b_461).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
bobA_49 = Fn((V _arrowThis471, int _argc463, V a_469, V d_470, V _a467, V _a468, V[] _rest464) => {
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 ").N((-ToNum(a_469))).S(";0 0\" dur=\"").V(d_470).S("s\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.45 0 0.55 1;0.45 0 0.55 1\" repeatCount=\"indefinite\"/>").End()));
}, 2, "", true);
fxEll_50 = Fn((V _arrowThis485, int _argc472, V c_478, V x_479, V y_480, V z_481, V[] _rest473) => {
MC[] _mc487 = _mc;
IC[] _ic488 = _ic;
V q_486 = default;
V R_482 = default;
V fill_483 = default;
V extra_484 = default;
R_482 = (_argc472 > 4 ? _rest473[0] : V.Undef);
fill_483 = (_argc472 > 5 ? _rest473[1] : V.Undef);
extra_484 = (_argc472 > 6 ? _rest473[2] : V.Undef);
q_486 = InvokeC(c_478, "p", ref _mc487[17], x_479, y_480, z_481);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_486, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_486, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(R_482) * ToNum(GetC(c_478, "k", ref _ic488[27]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(R_482) * ToNum(GetC(c_478, "k", ref _ic488[28]))) * ToNum(GetC(X_9, "SA", ref _ic488[29]))))))).S("\" fill=\"").V(fill_483).S("\">").V((extra_484 is var _t489 && Truthy(_t489) ? _t489 : ((V)("")))).S("</ellipse>").End()));
return default;
}, 7, "", true);
FONT_51 = ((V)(string.Concat("font-family=\"'Fredoka','Arial Rounded MT Bold',sans-serif\" font-weight=\"700\"", "")));
mtx_52 = Fn((V _arrowThis499, int _argc490, V o_496, V a_497, V b_498, V _a495, V[] _rest491) => {
MC[] _mc500 = _mc;
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetI(a_497, 0)) - ToNum(GetI(o_496, 0))))), ((V)((ToNum(GetI(a_497, 1)) - ToNum(GetI(o_496, 1))))), ((V)((ToNum(GetI(b_498, 0)) - ToNum(GetI(o_496, 0))))), ((V)((ToNum(GetI(b_498, 1)) - ToNum(GetI(o_496, 1))))), GetI(o_496, 0), GetI(o_496, 1)), "map", ref _mc500[18], n4_46), "join", ref _mc500[19], ((V)(" ")))).S(")").End()));
}, 3, "", true);
frame_53 = Fn((V _arrowThis511, int _argc501, V p_507, V O_508, V U_509, V Vd_510, V[] _rest502) => {
return Call(mtx_52, V.Undef, CallSpread1(p_507, V.Undef, O_508), Call(p_507, V.Undef, Add(GetI(O_508, 0), GetI(U_509, 0)), Add(GetI(O_508, 1), GetI(U_509, 1)), Add(GetI(O_508, 2), GetI(U_509, 2))), Call(p_507, V.Undef, Add(GetI(O_508, 0), GetI(Vd_510, 0)), Add(GetI(O_508, 1), GetI(Vd_510, 1)), Add(GetI(O_508, 2), GetI(Vd_510, 2))));
}, 4, "", true);
kern_54 = FnTup((V _arrowThis523, int _argc512, V x_518, V y_519, V z_520, V r_521, V[] _rest513) => {
V C_524 = default;
V i_522 = default;
i_522 = (_argc512 > 4 ? _rest513[0] : V.Undef);
C_524 = Arr(((V)("#fffaf0")), ((V)("#fff4d6")), ((V)("#ffefc0")));
return new Tup(Call(ball_14, V.Undef, x_518, y_519, z_520, ((V)((ToNum(r_521) * 1.1))), GetIdx(C_524, (ToNum(i_522) % 3D)), Lit(ref _sh[14], _ln[14], ((V)(3D)), ((V)(9D)), ((V)(0.85)), ((V)(0D)), ((V)("fab")))), Call(ball_14, V.Undef, Add(x_518, ((V)((ToNum(r_521) * 0.7)))), Add(y_519, ((V)((ToNum(r_521) * 0.5)))), Add(z_520, ((V)((ToNum(r_521) * 0.4)))), ((V)((ToNum(r_521) * 0.8))), GetIdx(C_524, (ToNum(Add(i_522, ((V)(1D)))) % 3D)), Lit(ref _sh[15], _ln[15], ((V)(3D)), ((V)(8D)), ((V)(0D)), ((V)("fab")), ((V)(1D)))), Call(ball_14, V.Undef, ((V)((ToNum(x_518) - (ToNum(r_521) * 0.5)))), Add(y_519, ((V)((ToNum(r_521) * 0.6)))), ((V)((ToNum(z_520) - (ToNum(r_521) * 0.3)))), ((V)((ToNum(r_521) * 0.55))), ((V)("#f6cf5a")), Lit(ref _sh[16], _ln[16], ((V)(3D)), ((V)(8D)), ((V)(0D)), ((V)(1D)))));
return default;
}, 5, "", true);
cup_55 = Fn((V _arrowThis538, int _argc525, V x_531, V y_532, V z_533, V r_534, V[] _rest526) => {
V h_535 = default;
V col_536 = default;
V band_537 = default;
h_535 = (_argc525 > 4 ? _rest526[0] : V.Undef);
col_536 = (_argc525 > 5 ? _rest526[1] : V.Undef);
band_537 = (_argc525 > 6 ? _rest526[2] : V.Undef);
return Arr(Call(cyl_13, V.Undef, x_531, y_532, z_533, ((V)((ToNum(r_534) * 0.84))), h_535, col_536, Call(PL_34, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.84))), Arr(h_535, ((V)(0D)), ((V)(1D))))))), Call(cyl_13, V.Undef, x_531, Add(y_532, ((V)((ToNum(h_535) * 0.45)))), z_533, ((V)((ToNum(r_534) * 0.95))), ((V)((ToNum(h_535) * 0.2))), (band_537 is var _t539 && Truthy(_t539) ? _t539 : ((V)("#ffffff"))), Call(PL_34, V.Undef, Lit(ref _sh[18], _ln[18], ((V)(12D)), ((V)(1D))))), Call(cyl_13, V.Undef, x_531, Add(y_532, h_535), z_533, ((V)((ToNum(r_534) * 1.04))), ((V)(1.1)), ((V)("#ffffff")), Call(PL_34, V.Undef, Lit(ref _sh[19], _ln[19], ((V)(12D))))), Call(rod_44, V.Undef, Arr(x_531, Add(y_532, h_535), z_533), Arr(Add(x_531, ((V)((ToNum(r_534) * 0.5)))), Add(Add(y_532, h_535), ((V)(7D))), ((V)((ToNum(z_533) - (ToNum(r_534) * 0.3))))), ((V)(0.55)), ((V)("#f4f4f4")), Call(PL_34, V.Undef, Lit(ref _sh[20], _ln[20], ((V)(5D))))));
}, 7, "", true);
holder_56 = Fn((V _arrowThis551, int _argc540, V x_546, V y_547, V z_548, V r_549, V[] _rest541) => {
V o_552 = default;
V ring_550 = default;
ring_550 = (_argc540 > 4 ? _rest541[0] : V.Undef);
o_552 = Arr(Call(cyl_13, V.Undef, x_546, y_547, z_548, r_549, ((V)(1D)), (ring_550 is var _t553 && Truthy(_t553) ? _t553 : CH_27), Call(M__31, V.Undef, Lit(ref _sh[21], _ln[21], ((V)(16D))))), Call(cyl_13, V.Undef, x_546, Add(y_547, ((V)(0.2))), z_548, ((V)((ToNum(r_549) * 0.76))), ((V)(1D)), ((V)("#141416")), Lit(ref _sh[22], _ln[22], ((V)(16D)), ((V)(1D)))));
return o_552;
return default;
}, 5, "", true);
SetC(N_24, "futon16", Fn((V _arrowThis561, int _argc554, V S_560, V _a557, V _a558, V _a559, V[] _rest555) => {
double W_562 = 0;
double Dp_563 = 0;
double by_564 = 0;
V PN_565 = default;
V PD_566 = default;
V FAB_567 = default;
V FL_568 = default;
V FD_569 = default;
V TIE_570 = default;
V sag_571 = default;
W_562 = 150D;
Dp_563 = 74D;
by_564 = 14D;
PN_565 = ((V)("#dcb37a"));
PD_566 = ((V)("#b98a50"));
FAB_567 = ((V)("#6f84a8"));
FL_568 = Call(shade_21, V.Undef, FAB_567, ((V)(1.1)));
FD_569 = Call(shade_21, V.Undef, FAB_567, ((V)(0.8)));
TIE_570 = Call(shade_21, V.Undef, FAB_567, ((V)(0.55)));
sag_571 = Fn((V _arrowThis579, int _argc572, V x_578, V _a575, V _a576, V _a577, V[] _rest573) => {
return ((V)(((by_564 + 16.6) - (3.4 * (1D - Min(1D, (System.Math.Abs(ToNum(x_578)) / 74D)))))));
}, 1, "", true);
return Lit(ref _sh[46], _ln[46], ((V)((W_562 + 16D))), ((V)((Dp_563 + 8D))), ((V)("sit")), Arr(Lit(ref _sh[23], _ln[23], ((V)((-34D))), ((V)(8D)), ((V)(36D))), Lit(ref _sh[24], _ln[24], ((V)(34D)), ((V)(8D)), ((V)(36D)))), Fn((V _arrowThis586, int _argc580, V _a582, V _a583, V _a584, V _a585, V[] _rest581) => {
MC[] _mc636 = _mc;
IC[] _ic690 = _ic;
V o_587 = default;
V on_588 = default;
V FP_589 = default;
V SE_590 = default;
V BK_591 = default;
V bt_592 = default;
V pa_593 = default;
V BC_594 = default;
V PW_595 = default;
V PS_596 = default;
o_587 = Arr();
on_588 = Fn((V _arrowThis605, int _argc597, V p_603, V L_604, V _a601, V _a602, V[] _rest598) => {
MC[] _mc616 = _mc;
return InvokeC(L_604, "map", ref _mc616[21], Fn((V _arrowThis613, int _argc606, V k_612, V _a609, V _a610, V _a611, V[] _rest607) => {
MC[] _mc615 = _mc;
IC[] _ic614 = _ic;
SetC(k_612, "par", p_603, ref _ic614[30]);
PushC(o_587, ref _mc615[20], k_612);
return k_612;
return default;
}, 1, "", true));
}, 2, "", true);
FP_589 = NewObj(0).V;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc636[25], Fn((V _arrowThis624, int _argc617, V sg_623, V _a620, V _a621, V _a622, V[] _rest618) => {
MC[] _mc626 = _mc;
double x_625 = 0;
x_625 = (ToNum(sg_623) * ((W_562 / 2D) + 3D));
InvokeC(o_587, "push", ref _mc626[22], Call(box_12, V.Undef, ((V)(x_625)), ((V)(0D)), ((V)((((-Dp_563) / 2D) + 5D))), ((V)(8D)), ((V)(64D)), ((V)(8D)), PD_566, Call(W__30, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(2.4)), ((V)(1.6))))), SetK(FP_589, sg_623, Call(box_12, V.Undef, ((V)(x_625)), ((V)(0D)), ((V)(((Dp_563 / 2D) - 5D))), ((V)(8D)), ((V)(36D)), ((V)(8D)), PD_566, Call(W__30, V.Undef, Lit(ref _sh[26], _ln[26], ((V)(2.4)), ((V)(1.6)))))));
InvokeC(o_587, "push", ref _mc626[23], Call(box_12, V.Undef, ((V)(x_625)), ((V)(31D)), ((V)(0D)), ((V)(10D)), ((V)(5D)), ((V)((Dp_563 - 18D))), PN_565, Call(W__30, V.Undef, Lit(ref _sh[27], _ln[27], ((V)(2D)), ((V)(1.5))))), Call(box_12, V.Undef, ((V)(x_625)), ((V)(6D)), ((V)(0D)), ((V)(6D)), ((V)(4D)), ((V)((Dp_563 - 18D))), PD_566, Call(W__30, V.Undef, Lit(ref _sh[28], _ln[28], ((V)(1D))))));
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis634, int _argc627, V i_633, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc635 = _mc;
return PushC(o_587, ref _mc635[24], Call(box_12, V.Undef, ((V)(x_625)), ((V)(10D)), ((V)(((((-Dp_563) / 2D) + 20D) + (ToNum(i_633) * 17D)))), ((V)(4.6)), ((V)(21D)), ((V)(3.6)), PN_565, Call(W__30, V.Undef, Lit(ref _sh[29], _ln[29], ((V)(1.2))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_587, "push", ref _mc636[26], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(58D)), ((V)((((-Dp_563) / 2D) + 3D))), ((V)((W_562 - 4D))), ((V)(6D)), ((V)(6D)), PN_565, Call(W__30, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(2D))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(((Dp_563 / 2D) - 4D))), ((V)((W_562 - 4D))), ((V)(9D)), ((V)(4D)), PN_565, Call(W__30, V.Undef, Lit(ref _sh[31], _ln[31], ((V)(1.5))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((by_564 - 6D))), ((V)(0D)), ((V)((W_562 - 6D))), ((V)(4D)), ((V)((Dp_563 - 14D))), PD_566, Call(W__30, V.Undef, Lit(ref _sh[32], _ln[32], ((V)(1D))))));
Call(on_588, V.Undef, GetIdx(FP_589, (-1D)), Arr(Call(box_12, V.Undef, ((V)((((-W_562) / 2D) - 3D))), ((V)(18D)), ((V)(((Dp_563 / 2D) - 5D))), ((V)(9.4)), ((V)(4D)), ((V)(9.4)), ((V)("#b9bec4")), Lit(ref _sh[33], _ln[33], ((V)(1.2)), ((V)("pl"))))));
PushC(o_587, ref _mc636[27], Call(box_12, V.Undef, ((V)(0D)), ((V)((by_564 - 2D))), ((V)(0D)), ((V)((W_562 - 6D))), ((V)(3D)), ((V)((Dp_563 - 14D))), FD_569, Call(F__32, V.Undef, Lit(ref _sh[34], _ln[34], ((V)(6D))))));
SE_590 = NewObj(0).V;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc636[29], Fn((V _arrowThis644, int _argc637, V sg_643, V _a640, V _a641, V _a642, V[] _rest638) => {
MC[] _mc645 = _mc;
return PushC(o_587, ref _mc645[28], SetK(SE_590, sg_643, Call(tilt_40, V.Undef, Call(pillowY_19, V.Undef, ((V)((ToNum(sg_643) * 36.5))), ((V)((by_564 + 4.6))), ((V)(7D)), ((V)(72D)), ((V)(12D)), ((V)(44D)), FL_568, Call(F__32, V.Undef)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)((ToNum(sg_643) * 0.046))), Arr(((V)((ToNum(sg_643) * 72.5))), ((V)((by_564 + 4.6))), ((V)(7D))))));
}, 1, "", true));
BK_591 = Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)((by_564 + 12D))), ((V)((-21.5))), ((V)((W_562 - 6D))), ((V)(38D)), ((V)(12D)), FAB_567, Call(F__32, V.Undef));
bt_592 = Arr();
InvokeC(Arr(((V)((-54D))), ((V)((-18D))), ((V)(18D)), ((V)(54D))), "forEach", ref _mc636[32], Fn((V _arrowThis653, int _argc646, V x_652, V _a649, V _a650, V _a651, V[] _rest647) => {
MC[] _mc663 = _mc;
return InvokeC(Arr(((V)(10D)), ((V)(26D))), "forEach", ref _mc663[31], Fn((V _arrowThis661, int _argc654, V h_660, V _a657, V _a658, V _a659, V[] _rest655) => {
MC[] _mc662 = _mc;
return PushC(bt_592, ref _mc662[30], Call(ball_14, V.Undef, x_652, Add(((V)((by_564 + 12D))), h_660), ((V)((-14.8))), ((V)(1.7)), TIE_570, Lit(ref _sh[35], _ln[35], ((V)(3D)), ((V)(8D)), ((V)(0.5)), ((V)(1D)), ((V)(0D)))));
}, 1, "", true));
}, 1, "", true));
Call(tiltAll_41, V.Undef, InvokeC(Arr(BK_591), "concat", ref _mc636[33], bt_592), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.08))), Arr(((V)(0D)), ((V)((by_564 + 12D))), ((V)((-21.5)))));
PushC(o_587, ref _mc636[34], BK_591);
InvokeC(Call(on_588, V.Undef, BK_591, bt_592), "forEach", ref _mc636[35], Fn((V _arrowThis671, int _argc664, V k_670, V _a667, V _a668, V _a669, V[] _rest665) => {
IC[] _ic672 = _ic;
return SetC(k_670, "fn", Arr(((V)(0D)), ((V)(0.08)), ((V)(1D))), ref _ic672[31]);
}, 1, "", true));
InvokeC(Arr(((V)((-54D))), ((V)((-18D))), ((V)(18D)), ((V)(54D))), "forEach", ref _mc636[36], Fn((V _arrowThis680, int _argc673, V x_679, V _a676, V _a677, V _a678, V[] _rest674) => {
return Call(on_588, V.Undef, GetIdx(SE_590, Sign(ToNum(x_679))), Arr(Call(ball_14, V.Undef, x_679, ((V)((ToNum(Call(sag_571, V.Undef, x_679)) - 0.6))), ((V)(10D)), ((V)(1.7)), TIE_570, Lit(ref _sh[36], _ln[36], ((V)(3D)), ((V)(8D)), ((V)(0.5)), ((V)(1D)), ((V)(0D))))));
}, 1, "", true));
{ Tup _t681 = CallT(on_588, V.Undef, GetI(SE_590, 1), Arr(Call(box_12, V.Undef, ((V)(46D)), ((V)((ToNum(Call(sag_571, V.Undef, ((V)(46D)))) - 0.3))), ((V)(14D)), ((V)(17D)), ((V)(0.9)), ((V)(13D)), ((V)("#c8584a")), Call(F__32, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(1D)), ((V)(0.25))))))).Listed();
pa_593 = _t681.Get(0);
}
Call(on_588, V.Undef, pa_593, Arr(Call(box_12, V.Undef, ((V)(46D)), Add(Call(sag_571, V.Undef, ((V)(46D))), ((V)(0.5))), ((V)(14D)), ((V)(17D)), ((V)(0.2)), ((V)(2D)), ((V)("#f0d49a")), Lit(ref _sh[38], _ln[38], ((V)(0D)), ((V)(0.25)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(46D)), Add(Call(sag_571, V.Undef, ((V)(46D))), ((V)(0.5))), ((V)(14D)), ((V)(2D)), ((V)(0.2)), ((V)(13D)), ((V)("#f0d49a")), Lit(ref _sh[39], _ln[39], ((V)(0D)), ((V)(0.25)), ((V)(1D))))));
Call(on_588, V.Undef, GetIdx(SE_590, (-1D)), Arr(Call(ball_14, V.Undef, ((V)((-54D))), ((V)((ToNum(Call(sag_571, V.Undef, ((V)((-54D))))) - 1.5))), ((V)(8D)), ((V)(14D)), ((V)("#e2b45a")), Call(F__32, V.Undef, Lit(ref _sh[40], _ln[40], ((V)(0.42)), ((V)(1.2)), ((V)(4D)), ((V)(14D)), ((V)(0D))))), Call(ball_14, V.Undef, ((V)((-46D))), Add(Call(sag_571, V.Undef, ((V)((-46D)))), ((V)(3D))), ((V)(2D)), ((V)(8D)), ((V)("#ecc472")), Call(F__32, V.Undef, Lit(ref _sh[41], _ln[41], ((V)(0.55)), ((V)(4D)), ((V)(12D)), ((V)(0D))))), Call(ball_14, V.Undef, ((V)((-60D))), Add(Call(sag_571, V.Undef, ((V)((-60D)))), ((V)(4D))), ((V)((-2D))), ((V)(6D)), ((V)("#d9a84c")), Call(F__32, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(0.6)), ((V)(4D)), ((V)(10D)), ((V)(0D)))))));
BC_594 = Call(box_12, V.Undef, ((V)((-58D))), ((V)((by_564 - 3D))), ((V)(((Dp_563 / 2D) + 1.5))), ((V)(20D)), ((V)(18D)), ((V)(3D)), ((V)("#e2b45a")), Call(F__32, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(3D)))));
PushC(o_587, ref _mc636[37], BC_594);
Call(on_588, V.Undef, BC_594, Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis689, int _argc682, V i_688, V _a685, V _a686, V _a687, V[] _rest683) => {
return Call(box_12, V.Undef, ((V)(((-66D) + (ToNum(i_688) * 4D)))), ((V)((by_564 - 6D))), ((V)(((Dp_563 / 2D) + 3.2))), ((V)(1D)), ((V)(4D)), ((V)(1D)), ((V)("#c99a40")), Lit(ref _sh[44], _ln[44], ((V)(0D)), ((V)(1D))));
}, 1, "", true)));
PW_595 = Call(pillowZ_20, V.Undef, ((V)(54D)), ((V)((by_564 + 19D))), ((V)((-10D))), ((V)(28D)), ((V)(26D)), ((V)(9D)), ((V)("#efe4cc")), Call(F__32, V.Undef));
PS_596 = Call(slabX_16, V.Undef, ((V)(54D)), ((V)((by_564 + 30D))), ((V)((-5.3))), ((V)(26D)), ((V)(3D)), ((V)(0.6)), ((V)("#7fa4c8")), Lit(ref _sh[45], _ln[45], ((V)(0.4)), ((V)(1D)), ((V)("fab"))));
Call(tiltAll_41, V.Undef, Arr(PW_595, PS_596), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(0.18)), Arr(((V)(54D)), ((V)((by_564 + 19D))), ((V)((-10D)))));
PushC(o_587, ref _mc636[38], PW_595);
SetC(CallT(on_588, V.Undef, PW_595, Arr(PS_596)).Get(0), "fn", Arr(((V)((-0.18))), ((V)(0D)), ((V)(1D))), ref _ic690[32]);
return o_587;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic68[33]);
PIL33_57 = Arr(Arr(((V)("#f3d27a")), ((V)("#f3ead8"))), Arr(((V)("#f3ead8")), ((V)("#7fb2c9"))), Arr(((V)("#f3ead8")), ((V)("#e98f74"))), Arr(((V)("#f3ead8")), ((V)("#9cbf8a"))), Arr(((V)("#f3d27a")), ((V)("#f3ead8"))));
SetC(N_24, "couch16", Fn((V _arrowThis698, int _argc691, V S_697, V _a694, V _a695, V _a696, V[] _rest692) => {
MC[] _mc724 = _mc;
IC[] _ic715 = _ic;
double n_699 = 0;
double SW_700 = 0;
double AW_701 = 0;
double Wd_702 = 0;
double Dp_703 = 0;
double by_704 = 0;
V xs_705 = default;
V PC_706 = default;
n_699 = 3D;
SW_700 = 54D;
AW_701 = 22D;
Wd_702 = ((n_699 * SW_700) + (2D * AW_701));
Dp_703 = 90D;
by_704 = 10D;
xs_705 = Call(rep_28, V.Undef, ((V)(n_699)), Fn((V _arrowThis714, int _argc707, V i_713, V _a710, V _a711, V _a712, V[] _rest708) => {
return ((V)(((((-Wd_702) / 2D) + AW_701) + (SW_700 * ToNum(Add(i_713, ((V)(0.5))))))));
}, 1, "", true));
PC_706 = GetIdx(PIL33_57, (((double)(ToInt32(ToNum(GetC(S_697, "ci", ref _ic715[34]))) | ToInt32(0D))) % ToNum(GetLen(PIL33_57))));
return Lit(ref _sh[60], _ln[60], ((V)((Wd_702 + 14D))), ((V)((Dp_703 + 6D))), ((V)("sit")), InvokeC(xs_705, "map", ref _mc724[39], Fn((V _arrowThis723, int _argc716, V x_722, V _a719, V _a720, V _a721, V[] _rest717) => {
return Lit(ref _sh[47], _ln[47], x_722, ((V)(8D)), ((V)((by_704 + 28D))));
}, 1, "", true)), Fn((V _arrowThis732, int _argc725, V P_731, V _a728, V _a729, V _a730, V[] _rest726) => {
MC[] _mc776 = _mc;
IC[] _ic741 = _ic;
V o_733 = default;
V A_734 = default;
V AL_735 = default;
V AD_736 = default;
V WD_737 = default;
double IW_738 = 0;
V on_739 = default;
V ARM_740 = default;
o_733 = Arr();
A_734 = GetC(P_731, "a", ref _ic741[35]);
AL_735 = GetC(P_731, "aL", ref _ic741[36]);
AD_736 = GetC(P_731, "aD", ref _ic741[37]);
WD_737 = ((V)("#b07c48"));
IW_738 = (Wd_702 - (2D * AW_701));
on_739 = Fn((V _arrowThis751, int _argc742, V p_748, V L_749, V fn_750, V _a747, V[] _rest743) => {
MC[] _mc762 = _mc;
return InvokeC(L_749, "map", ref _mc762[41], Fn((V _arrowThis759, int _argc752, V k_758, V _a755, V _a756, V _a757, V[] _rest753) => {
MC[] _mc761 = _mc;
IC[] _ic760 = _ic;
SetC(k_758, "par", p_748, ref _ic760[38]);
if (Truthy(fn_750)) {
SetC(k_758, "fn", fn_750, ref _ic760[39]);
}
PushC(o_733, ref _mc761[40], k_758);
return k_758;
return default;
}, 1, "", true));
}, 3, "", true);
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc776[43], Fn((V _arrowThis774, int _argc763, V _a765, V _a766, V _a767, V _a768, V[] _rest764) => {
MC[] _mc775 = _mc;
V sx_771 = default;
V sz_773 = default;
{ V _t769 = ListOf(_a765);
{ V _t770 = GetIdx(_t769, 0D);
sx_771 = _t770; }
{ V _t772 = GetIdx(_t769, 1D);
sz_773 = _t772; }
}
return PushC(o_733, ref _mc775[42], Call(cyl_13, V.Undef, ((V)((ToNum(sx_771) * ((Wd_702 / 2D) - 12D)))), ((V)(0D)), ((V)((ToNum(sz_773) * ((Dp_703 / 2D) - 12D)))), ((V)(3.4)), ((V)(by_704)), WD_737, Call(W__30, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(by_704)), ((V)(0D)), ((V)(1.1))))))));
}, 1, "", true));
PushC(o_733, ref _mc776[44], Call(box_12, V.Undef, ((V)(0D)), ((V)(by_704)), ((V)(0D)), ((V)(IW_738)), ((V)(14D)), ((V)((Dp_703 - 4D))), AD_736, Call(F__32, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(10D)), ((V)(4D))))));
PushC(o_733, ref _mc776[45], Call(slab_15, V.Undef, ((V)(0D)), ((V)((by_704 + 14D))), ((V)((((-Dp_703) / 2D) + 9D))), ((V)(IW_738)), ((V)(42D)), ((V)(16D)), A_734, Call(F__32, V.Undef, Lit(ref _sh[50], _ln[50], ((V)(14D))))));
InvokeC(xs_705, "forEach", ref _mc776[47], Fn((V _arrowThis784, int _argc777, V x_783, V _a780, V _a781, V _a782, V[] _rest778) => {
MC[] _mc785 = _mc;
return PushC(o_733, ref _mc785[46], Call(pillowY_19, V.Undef, x_783, ((V)((by_704 + 14D))), ((V)(11D)), ((V)((SW_700 - 2D))), ((V)(15D)), ((V)((Dp_703 - 36D))), AL_735, Call(F__32, V.Undef)));
}, 1, "", true));
InvokeC(xs_705, "forEach", ref _mc776[49], Fn((V _arrowThis793, int _argc786, V x_792, V _a789, V _a790, V _a791, V[] _rest787) => {
MC[] _mc794 = _mc;
return PushC(o_733, ref _mc794[48], Call(tilt_40, V.Undef, Call(pillowZ_20, V.Undef, x_792, ((V)((by_704 + 29D))), ((V)((((-Dp_703) / 2D) + 25.5))), ((V)((SW_700 - 3D))), ((V)(34D)), ((V)(14D)), AL_735, Call(F__32, V.Undef)), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.07))), Arr(x_792, ((V)((by_704 + 29D))), ((V)((((-Dp_703) / 2D) + 25.5))))));
}, 1, "", true));
ARM_740 = NewObj(0).V;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc776[51], Fn((V _arrowThis802, int _argc795, V sg_801, V _a798, V _a799, V _a800, V[] _rest796) => {
MC[] _mc806 = _mc;
double x_803 = 0;
double z1_804 = 0;
V dc_805 = default;
x_803 = (ToNum(sg_801) * ((Wd_702 / 2D) - (AW_701 / 2D)));
z1_804 = ((Dp_703 / 2D) - 3D);
PushC(o_733, ref _mc806[50], SetK(ARM_740, sg_801, Call(slab_15, V.Undef, ((V)(x_803)), ((V)(by_704)), ((V)(0D)), ((V)(AW_701)), ((V)(40D)), ((V)((Dp_703 - 6D))), A_734, Call(F__32, V.Undef, Lit(ref _sh[51], _ln[51], ((V)(((AW_701 / 2D) - 0.5))))))));
{ Tup _t807 = CallT(on_739, V.Undef, GetK(ARM_740, sg_801), Arr(Call(disc_18, V.Undef, ((V)(x_803)), ((V)((by_704 + 29D))), ((V)((z1_804 + 0.6))), ((V)(((AW_701 / 2D) - 2.5))), ((V)(0.9)), AD_736, Call(F__32, V.Undef, Lit(ref _sh[52], _ln[52], ((V)(18D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Listed();
dc_805 = _t807.Get(0);
}
Call(on_739, V.Undef, dc_805, Arr(Call(disc_18, V.Undef, ((V)(x_803)), ((V)((by_704 + 29D))), ((V)((z1_804 + 1.5))), ((V)(2.2)), ((V)(0.6)), Call(shade_21, V.Undef, A_734, ((V)(0.7))), Lit(ref _sh[53], _ln[53], ((V)(10D)), ((V)(1D)), ((V)("fab"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc776[57], Fn((V _arrowThis815, int _argc808, V sg_814, V _a811, V _a812, V _a813, V[] _rest809) => {
MC[] _mc840 = _mc;
double px_816 = 0;
double pz_817 = 0;
double py_818 = 0;
V col_819 = default;
V PW_820 = default;
V L_821 = default;
px_816 = (ToNum(sg_814) * (((Wd_702 / 2D) - AW_701) - 20D));
pz_817 = (((-Dp_703) / 2D) + 40D);
py_818 = (by_704 + 30.6);
col_819 = (LtN(sg_814, 0D) ? GetI(PC_706, 0) : GetI(PC_706, 1));
PW_820 = Call(pillowZ_20, V.Undef, ((V)(px_816)), ((V)(py_818)), ((V)(pz_817)), ((V)(32D)), ((V)(30D)), ((V)(10D)), col_819, Call(F__32, V.Undef));
L_821 = Arr();
if (GtN(sg_814, 0D)) {
Call(rep_28, V.Undef, ((V)(5D)), Fn((V _arrowThis829, int _argc822, V i_828, V _a825, V _a826, V _a827, V[] _rest823) => {
MC[] _mc830 = _mc;
return PushC(L_821, ref _mc830[52], Call(ball_14, V.Undef, ((V)((((px_816 - 9D) + ((ToNum(i_828) % 3D) * 9D)) + (GtN(i_828, 2D) ? 4.5 : 0D)))), ((V)(((py_818 + 8D) + (GtN(i_828, 2D) ? 13D : 0D)))), ((V)((pz_817 + 5.3))), ((V)(1.8)), Call(shade_21, V.Undef, col_819, ((V)(0.7))), Lit(ref _sh[54], _ln[54], ((V)(3D)), ((V)(8D)), ((V)(0.4)), ((V)(1D)), ((V)(0D)))));
}, 1, "", true));
} else {
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _mc840[54], Fn((V _arrowThis838, int _argc831, V j_837, V _a834, V _a835, V _a836, V[] _rest832) => {
MC[] _mc839 = _mc;
return PushC(L_821, ref _mc839[53], Call(slabX_16, V.Undef, ((V)(px_816)), ((V)(((py_818 + 9D) + (ToNum(j_837) * 10D)))), ((V)((pz_817 + 5.2))), ((V)(27D)), ((V)(2.4)), ((V)(0.6)), Call(shade_21, V.Undef, col_819, ((V)(0.78))), Lit(ref _sh[55], _ln[55], ((V)(0.4)), ((V)(1D)), ((V)("fab")))));
}, 1, "", true));
}
Call(tiltAll_41, V.Undef, Call(tiltAll_41, V.Undef, InvokeC(Arr(PW_820), "concat", ref _mc840[55], L_821), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(((-ToNum(sg_814)) * 0.08))), Arr(((V)(px_816)), ((V)(py_818)), ((V)(pz_817)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.08))), Arr(((V)(px_816)), ((V)(py_818)), ((V)(pz_817))));
PushC(o_733, ref _mc840[56], PW_820);
Call(on_739, V.Undef, PW_820, L_821, Arr(((V)(0D)), ((V)(0.08)), ((V)(1D))));
return default;
}, 1, "", true));
{
double xa_841 = 0;
V THR_842 = default;
V ST_843 = default;
double y0_844 = 0;
V T1_845 = default;
V T2_846 = default;
xa_841 = ((Wd_702 / 2D) - (AW_701 / 2D));
THR_842 = ((V)((SEqS(GetI(PC_706, 0), "#f3d27a") ? "#e98f74" : "#f3d27a")));
ST_843 = Call(shade_21, V.Undef, THR_842, ((V)(0.78)));
y0_844 = (by_704 + 39.6);
{ Tup _t847 = CallT(on_739, V.Undef, GetI(ARM_740, 1), Arr(Call(pillowY_19, V.Undef, ((V)(xa_841)), ((V)(y0_844)), ((V)(6D)), ((V)((AW_701 + 2D))), ((V)(5D)), ((V)(36D)), THR_842, Call(F__32, V.Undef)))).Listed();
T1_845 = _t847.Get(0);
}
{ Tup _t848 = CallT(on_739, V.Undef, T1_845, Arr(Call(pillowY_19, V.Undef, ((V)(xa_841)), ((V)((y0_844 + 4.4))), ((V)(5D)), ((V)((AW_701 - 2D))), ((V)(5D)), ((V)(33D)), Call(mix_22, V.Undef, THR_842, ((V)("#ffffff")), ((V)(0.12))), Call(F__32, V.Undef)))).Listed();
T2_846 = _t848.Get(0);
}
Call(on_739, V.Undef, T2_846, Arr(Call(slabX_16, V.Undef, ((V)(xa_841)), ((V)((y0_844 + 6.6))), ((V)((5D + 16.7))), ((V)((AW_701 - 6D))), ((V)(1.4)), ((V)(0.5)), ST_843, Lit(ref _sh[56], _ln[56], ((V)(0.3)), ((V)(1D)), ((V)("fab"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_739, V.Undef, T1_845, Call(rep_28, V.Undef, ((V)(7D)), Fn((V _arrowThis856, int _argc849, V i_855, V _a852, V _a853, V _a854, V[] _rest850) => {
return Call(box_12, V.Undef, ((V)(((xa_841 - (AW_701 / 2D)) + ((ToNum(i_855) * AW_701) / 6D)))), ((V)((y0_844 - 1.6))), ((V)((6D + 18.4))), ((V)(1.1)), ((V)(3D)), ((V)(1.1)), ST_843, Lit(ref _sh[57], _ln[57], ((V)(0.4)), ((V)(1D)), ((V)("fab"))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}
{
double x_857 = 0;
V RM_858 = default;
x_857 = (((-Wd_702) / 2D) + (AW_701 / 2D));
{ Tup _t859 = CallT(on_739, V.Undef, GetIdx(ARM_740, (-1D)), Arr(Call(box_12, V.Undef, ((V)(x_857)), ((V)((by_704 + 39.6))), ((V)(14D)), ((V)(6D)), ((V)(2.2)), ((V)(16D)), ((V)("#3a3b40")), Call(PL_34, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(1.6)), ((V)(0.2))))))).Listed();
RM_858 = _t859.Get(0);
}
Call(on_739, V.Undef, RM_858, InvokeC(Arr(Arr(((V)("#ff5a4a")), ((V)(0D))), Arr(((V)("#4fd06a")), ((V)(4D))), Arr(((V)("#4fa8ff")), ((V)(8D)))), "map", ref _mc776[58], Fn((V _arrowThis871, int _argc860, V _a862, V _a863, V _a864, V _a865, V[] _rest861) => {
V c_868 = default;
V dz_870 = default;
{ V _t866 = ListOf(_a862);
{ V _t867 = GetIdx(_t866, 0D);
c_868 = _t867; }
{ V _t869 = GetIdx(_t866, 1D);
dz_870 = _t869; }
}
return Call(ball_14, V.Undef, ((V)((x_857 + (ToNum(dz_870) * 0.2)))), ((V)((by_704 + 41.8))), Add(((V)(9D)), dz_870), ((V)(0.9)), c_868, Lit(ref _sh[59], _ln[59], ((V)(2D)), ((V)(6D)), ((V)(0.5)), ((V)(1D))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
}
return o_733;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic68[40]);
SetC(N_24, "loveseat16", Fn((V _arrowThis879, int _argc872, V S_878, V _a875, V _a876, V _a877, V[] _rest873) => {
MC[] _mc908 = _mc;
double n_880 = 0;
double SW_881 = 0;
double AW_882 = 0;
double Wd_883 = 0;
double Dp_884 = 0;
double by_885 = 0;
V xs_886 = default;
V LEA_887 = default;
V LL_888 = default;
V LD_889 = default;
V BTN_890 = default;
V STI_891 = default;
n_880 = 2D;
SW_881 = 60D;
AW_882 = 26D;
Wd_883 = ((n_880 * SW_881) + (2D * AW_882));
Dp_884 = 92D;
by_885 = 21D;
xs_886 = Call(rep_28, V.Undef, ((V)(n_880)), Fn((V _arrowThis899, int _argc892, V i_898, V _a895, V _a896, V _a897, V[] _rest893) => {
return ((V)(((((-Wd_883) / 2D) + AW_882) + (SW_881 * ToNum(Add(i_898, ((V)(0.5))))))));
}, 1, "", true));
LEA_887 = ((V)("#a65a33"));
LL_888 = Call(shade_21, V.Undef, LEA_887, ((V)(1.12)));
LD_889 = Call(shade_21, V.Undef, LEA_887, ((V)(0.8)));
BTN_890 = Call(shade_21, V.Undef, LEA_887, ((V)(0.5)));
STI_891 = Call(shade_21, V.Undef, LEA_887, ((V)(1.4)));
return Lit(ref _sh[76], _ln[76], ((V)((Wd_883 + 6D))), ((V)((Dp_884 + 6D))), ((V)("sit")), InvokeC(xs_886, "map", ref _mc908[59], Fn((V _arrowThis907, int _argc900, V x_906, V _a903, V _a904, V _a905, V[] _rest901) => {
return Lit(ref _sh[61], _ln[61], x_906, ((V)(8D)), ((V)(36D)));
}, 1, "", true)), Fn((V _arrowThis915, int _argc909, V _a911, V _a912, V _a913, V _a914, V[] _rest910) => {
MC[] _mc946 = _mc;
V o_916 = default;
double IW_917 = 0;
V on_918 = default;
V PLN_919 = default;
double bz_920 = 0;
double zf_921 = 0;
double yb_922 = 0;
double yt_923 = 0;
V BF_924 = default;
o_916 = Arr();
IW_917 = (Wd_883 - (2D * AW_882));
on_918 = Fn((V _arrowThis934, int _argc925, V p_931, V L_932, V fn_933, V _a930, V[] _rest926) => {
MC[] _mc945 = _mc;
return InvokeC(L_932, "map", ref _mc945[61], Fn((V _arrowThis942, int _argc935, V k_941, V _a938, V _a939, V _a940, V[] _rest936) => {
MC[] _mc944 = _mc;
IC[] _ic943 = _ic;
SetC(k_941, "par", p_931, ref _ic943[41]);
if (Truthy(fn_933)) {
SetC(k_941, "fn", fn_933, ref _ic943[42]);
}
PushC(o_916, ref _mc944[60], k_941);
return k_941;
return default;
}, 1, "", true));
}, 3, "", true);
PLN_919 = Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_883 - 14D))), ((V)(7D)), ((V)((Dp_884 - 16D))), ((V)("#232326")), Call(PL_34, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(3D)))));
PushC(o_916, ref _mc946[62], PLN_919);
Call(on_918, V.Undef, PLN_919, Arr(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(1.6)), ((V)(((Dp_884 / 2D) - 7.6))), ((V)((Wd_883 - 18D))), ((V)(1.8)), ((V)(0.6)), ((V)("#ffc870")), Call(em_29, V.Undef))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
PushC(o_916, ref _mc946[63], Call(box_12, V.Undef, ((V)(0D)), ((V)(7D)), ((V)(0D)), ((V)(IW_917)), ((V)(14D)), ((V)((Dp_884 - 4D))), LD_889, Call(L__33, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(10D)), ((V)(4D)), ((V)(1D))))));
InvokeC(xs_886, "forEach", ref _mc946[65], Fn((V _arrowThis954, int _argc947, V x_953, V _a950, V _a951, V _a952, V[] _rest948) => {
MC[] _mc956 = _mc;
V SC_955 = default;
SC_955 = Call(pillowY_19, V.Undef, x_953, ((V)(by_885)), ((V)(10D)), ((V)((SW_881 - 2D))), ((V)(15D)), ((V)((Dp_884 - 34D))), LL_888, Call(L__33, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(1D)))));
PushC(o_916, ref _mc956[64], SC_955);
Call(on_918, V.Undef, SC_955, Arr(Call(slabX_16, V.Undef, x_953, ((V)((by_885 + 8D))), ((V)(39.3)), ((V)((SW_881 - 12D))), ((V)(0.7)), ((V)(0.6)), STI_891, Lit(ref _sh[65], _ln[65], ((V)(0.3)), ((V)(1D)), ((V)("lea"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
bz_920 = (((-Dp_884) / 2D) + 10D);
zf_921 = (-20D);
yb_922 = 32D;
yt_923 = 72D;
BF_924 = Call(slab_15, V.Undef, ((V)(0D)), ((V)(by_885)), ((V)(bz_920)), ((V)(IW_917)), ((V)(59D)), ((V)(16D)), LEA_887, Call(L__33, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(14D)), ((V)(1D)))));
PushC(o_916, ref _mc946[66], BF_924);
Call(on_918, V.Undef, BF_924, Arr(Call(slabX_16, V.Undef, ((V)(0D)), ((V)((by_885 + 58.4))), ((V)((bz_920 + 4D))), ((V)((IW_917 - 16D))), ((V)(0.7)), ((V)(0.6)), STI_891, Lit(ref _sh[67], _ln[67], ((V)(0.3)), ((V)(1D)), ((V)("lea"))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
InvokeC(xs_886, "forEach", ref _mc946[71], Fn((V _arrowThis964, int _argc957, V x_963, V _a960, V _a961, V _a962, V[] _rest958) => {
MC[] _mc969 = _mc;
V BC_965 = default;
V T_966 = default;
double PX_967 = 0;
V rows_968 = default;
BC_965 = Call(slab_15, V.Undef, x_963, ((V)(yb_922)), ((V)((zf_921 - 4D))), ((V)((SW_881 - 3D))), ((V)((yt_923 - yb_922))), ((V)(8D)), LD_889, Call(L__33, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(7D)), ((V)(1D)))));
T_966 = Arr();
PushC(o_916, ref _mc969[67], BC_965);
PX_967 = 13D;
rows_968 = Arr(((V)(43D)), ((V)(53.5)), ((V)(64D)));
InvokeC(rows_968, "forEach", ref _mc969[69], Fn((V _arrowThis978, int _argc970, V y_976, V j_977, V _a974, V _a975, V[] _rest971) => {
double odd_979 = 0;
double nI_980 = 0;
odd_979 = (ToNum(j_977) % 2D);
nI_980 = (NumTruthy(odd_979) ? 3D : 4D);
Call(rep_28, V.Undef, ((V)(nI_980)), Fn((V _arrowThis988, int _argc981, V i_987, V _a984, V _a985, V _a986, V[] _rest982) => {
MC[] _mc990 = _mc;
V px_989 = default;
px_989 = Add(x_963, ((V)(((ToNum(i_987) - ((nI_980 - 1D) / 2D)) * PX_967))));
PushC(T_966, ref _mc990[68], Call(ball_14, V.Undef, px_989, y_976, ((V)(zf_921)), ((V)(6.4)), (((ToNum(i_987) % 2D) == (odd_979 % 2D)) ? LL_888 : Call(shade_21, V.Undef, LL_888, ((V)(0.96)))), Call(L__33, V.Undef, Lit(ref _sh[69], _ln[69], ((V)(1.18)), ((V)(1D)), ((V)(0.4)), ((V)(4D)), ((V)(14D)), ((V)(0.5)), ((V)(1D))))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
Call(on_918, V.Undef, BC_965, T_966, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(rep_28, V.Undef, ((V)(2D)), Fn((V _arrowThis998, int _argc991, V j_997, V _a994, V _a995, V _a996, V[] _rest992) => {
double y_999 = 0;
y_999 = (ToNum(Add(GetK(rows_968, j_997), GetK(rows_968, Add(j_997, ((V)(1D)))))) / 2D);
Call(rep_28, V.Undef, ((V)(3D)), Fn((V _arrowThis1007, int _argc1000, V i_1006, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
return Call(on_918, V.Undef, BC_965, Arr(Call(ball_14, V.Undef, Add(x_963, ((V)(((ToNum(i_1006) - 1D) * PX_967)))), ((V)(y_999)), ((V)((zf_921 + 2.3))), ((V)(1.3)), BTN_890, Lit(ref _sh[70], _ln[70], ((V)(0.6)), ((V)(3D)), ((V)(8D)), ((V)(1D)), ((V)("lea"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc969[70], Fn((V _arrowThis1015, int _argc1008, V sg_1014, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
return Call(on_918, V.Undef, BC_965, Arr(Call(ball_14, V.Undef, Add(x_963, ((V)(((ToNum(sg_1014) * 1.5) * PX_967)))), GetI(rows_968, 1), ((V)((zf_921 + 2.3))), ((V)(1.3)), BTN_890, Lit(ref _sh[71], _ln[71], ((V)(0.6)), ((V)(3D)), ((V)(8D)), ((V)(1D)), ((V)("lea"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc946[75], Fn((V _arrowThis1023, int _argc1016, V sg_1022, V _a1019, V _a1020, V _a1021, V[] _rest1017) => {
MC[] _mc1028 = _mc;
double x_1024 = 0;
double z_1025 = 0;
V AB_1026 = default;
V CP_1027 = default;
x_1024 = (ToNum(sg_1022) * ((Wd_883 / 2D) - (AW_882 / 2D)));
z_1025 = ((Dp_884 / 2D) - 16D);
AB_1026 = Call(box_12, V.Undef, ((V)(x_1024)), ((V)(7D)), ((V)(0D)), ((V)(AW_882)), ((V)(35D)), ((V)((Dp_884 - 6D))), LEA_887, Call(L__33, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(8D)), ((V)(1D)))));
CP_1027 = Call(box_12, V.Undef, ((V)(x_1024)), ((V)(42D)), ((V)(0D)), ((V)(AW_882)), ((V)(5D)), ((V)((Dp_884 - 4D))), LL_888, Call(L__33, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(6D)), ((V)(2.5)), ((V)(1D)))));
InvokeC(o_916, "push", ref _mc1028[72], AB_1026, CP_1027);
Call(on_918, V.Undef, AB_1026, Arr(Call(slabX_16, V.Undef, ((V)(x_1024)), ((V)(30D)), ((V)(((Dp_884 / 2D) - 2.6))), ((V)((AW_882 - 6D))), ((V)(0.7)), ((V)(0.6)), STI_891, Lit(ref _sh[74], _ln[74], ((V)(0.3)), ((V)(1D)), ((V)("lea"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
Call(on_918, V.Undef, CP_1027, InvokeC(Arr(Call(cyl_13, V.Undef, ((V)(x_1024)), ((V)(46.6)), ((V)(z_1025)), ((V)(6D)), ((V)(0.5)), ((V)("#7fd8ff")), Call(em_29, V.Undef, Lit(ref _sh[75], _ln[75], ((V)(16D)))))), "concat", ref _mc1028[73], Call(holder_56, V.Undef, ((V)(x_1024)), ((V)(46.8)), ((V)(z_1025)), ((V)(5D)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
if (GtN(sg_1022, 0D)) {
V c0_1029 = default;
V cr_1030 = default;
{ V _t1031 = Call(cup_55, V.Undef, ((V)(x_1024)), ((V)(47D)), ((V)(z_1025)), ((V)(4D)), ((V)(12D)), ((V)("#d9363b")));
{ V _t1032 = ListOf(_t1031);
{ V _t1033 = GetIdx(_t1032, 0D);
c0_1029 = _t1033; }
cr_1030 = RestFrom(_t1032, 1);
} }
PushC(o_916, ref _mc1028[74], c0_1029);
Call(on_918, V.Undef, c0_1029, cr_1030);
}
return default;
}, 1, "", true));
return o_916;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic68[43]);
SetC(N_24, "recliner16", Fn((V _arrowThis1041, int _argc1034, V S_1040, V _a1037, V _a1038, V _a1039, V[] _rest1035) => {
MC[] _mc1081 = _mc;
double n_1042 = 0;
double SW_1043 = 0;
double CW_1044 = 0;
double EW_1045 = 0;
double Wd_1046 = 0;
double Dp_1047 = 0;
double by_1048 = 0;
V LEA_1049 = default;
V LL_1050 = default;
V LD_1051 = default;
V STI_1052 = default;
V xs_1053 = default;
V cxs_1054 = default;
V rec_1055 = default;
n_1042 = 3D;
SW_1043 = 56D;
CW_1044 = 18D;
EW_1045 = 20D;
Wd_1046 = (((n_1042 * SW_1043) + ((n_1042 - 1D) * CW_1044)) + (2D * EW_1045));
Dp_1047 = 96D;
by_1048 = 12D;
LEA_1049 = ((V)("#b8703e"));
LL_1050 = Call(shade_21, V.Undef, LEA_1049, ((V)(1.12)));
LD_1051 = Call(shade_21, V.Undef, LEA_1049, ((V)(0.78)));
STI_1052 = Call(shade_21, V.Undef, LEA_1049, ((V)(1.45)));
xs_1053 = Call(rep_28, V.Undef, ((V)(n_1042)), Fn((V _arrowThis1063, int _argc1056, V i_1062, V _a1059, V _a1060, V _a1061, V[] _rest1057) => {
return ((V)((((((-Wd_1046) / 2D) + EW_1045) + (SW_1043 / 2D)) + (ToNum(i_1062) * (SW_1043 + CW_1044)))));
}, 1, "", true));
cxs_1054 = Call(rep_28, V.Undef, ((V)((n_1042 - 1D))), Fn((V _arrowThis1071, int _argc1064, V i_1070, V _a1067, V _a1068, V _a1069, V[] _rest1065) => {
return Add(Add(GetK(xs_1053, i_1070), ((V)((SW_1043 / 2D)))), ((V)((CW_1044 / 2D))));
}, 1, "", true));
rec_1055 = Arr(((V)(0D)), ((V)(1D)), ((V)(0D)));
return Lit(ref _sh[96], _ln[96], ((V)((Wd_1046 + 6D))), ((V)((Dp_1047 + 30D))), ((V)("sit")), InvokeC(xs_1053, "map", ref _mc1081[76], Fn((V _arrowThis1080, int _argc1072, V x_1078, V i_1079, V _a1076, V _a1077, V[] _rest1073) => {
return Lit(ref _sh[77], _ln[77], x_1078, ((V)((Truthy(GetK(rec_1055, i_1079)) ? 4D : 8D))), ((V)((by_1048 + 28D))));
}, 2, "", true)), Fn((V _arrowThis1088, int _argc1082, V _a1084, V _a1085, V _a1086, V _a1087, V[] _rest1083) => {
MC[] _mc1112 = _mc;
V o_1089 = default;
V on_1090 = default;
o_1089 = Arr();
on_1090 = Fn((V _arrowThis1100, int _argc1091, V p_1097, V L_1098, V fn_1099, V _a1096, V[] _rest1092) => {
MC[] _mc1111 = _mc;
return InvokeC(L_1098, "map", ref _mc1111[78], Fn((V _arrowThis1108, int _argc1101, V k_1107, V _a1104, V _a1105, V _a1106, V[] _rest1102) => {
MC[] _mc1110 = _mc;
IC[] _ic1109 = _ic;
SetC(k_1107, "par", p_1097, ref _ic1109[44]);
if (Truthy(fn_1099)) {
SetC(k_1107, "fn", fn_1099, ref _ic1109[45]);
}
PushC(o_1089, ref _mc1110[77], k_1107);
return k_1107;
return default;
}, 1, "", true));
}, 3, "", true);
PushC(o_1089, ref _mc1112[79], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_1046 - 10D))), ((V)(by_1048)), ((V)((Dp_1047 - 14D))), ((V)("#2b2320")), Call(PL_34, V.Undef, Lit(ref _sh[78], _ln[78], ((V)(3D))))));
InvokeC(xs_1053, "forEach", ref _mc1112[85], Fn((V _arrowThis1121, int _argc1113, V x_1119, V i_1120, V _a1117, V _a1118, V[] _rest1114) => {
MC[] _mc1132 = _mc;
V r_1122 = default;
V SB_1123 = default;
V SP_1124 = default;
double th_1125 = 0;
V piv_1126 = default;
V BK_1127 = default;
V CU_1128 = default;
V HD_1129 = default;
V ST_1130 = default;
V fn_1131 = default;
r_1122 = GetK(rec_1055, i_1120);
SB_1123 = Call(box_12, V.Undef, x_1119, ((V)(by_1048)), ((V)(4.5)), ((V)((SW_1043 - 2D))), ((V)(15D)), ((V)((Dp_1047 - 15D))), LD_1051, Call(L__33, V.Undef, Lit(ref _sh[79], _ln[79], ((V)(8D)), ((V)(3D)), ((V)(1D)))));
SP_1124 = Call(pillowY_19, V.Undef, x_1119, ((V)((by_1048 + 15D))), ((V)((Truthy(r_1122) ? 1.5 : 8D))), ((V)((SW_1043 - 4D))), ((V)(14D)), ((V)((Truthy(r_1122) ? 75D : (Dp_1047 - 34D)))), LL_1050, Call(L__33, V.Undef));
InvokeC(o_1089, "push", ref _mc1132[80], SB_1123, SP_1124);
Call(on_1090, V.Undef, SP_1124, Arr(Call(slabX_16, V.Undef, x_1119, ((V)((by_1048 + 22D))), ((V)(37.3)), ((V)((SW_1043 - 12D))), ((V)(0.7)), ((V)(0.6)), STI_1052, Lit(ref _sh[80], _ln[80], ((V)(0.3)), ((V)(1D)), ((V)("lea"))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
th_1125 = (Truthy(r_1122) ? (-0.42) : (-0.06));
piv_1126 = Arr(x_1119, ((V)(by_1048)), ((V)((((-Dp_1047) / 2D) + 2D))));
BK_1127 = Call(slab_15, V.Undef, x_1119, ((V)(by_1048)), ((V)((((-Dp_1047) / 2D) + 7D))), ((V)((SW_1043 - 2D))), ((V)((Truthy(r_1122) ? 66D : 72D))), ((V)(10D)), LD_1051, Call(L__33, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(16D)), ((V)(4D)), ((V)(1D)))));
CU_1128 = Call(pillowZ_20, V.Undef, x_1119, ((V)((by_1048 + 18D))), ((V)((((-Dp_1047) / 2D) + 18D))), ((V)((SW_1043 - 8D))), ((V)(42D)), ((V)(12D)), LEA_1049, Call(L__33, V.Undef));
HD_1129 = Call(pillowZ_20, V.Undef, x_1119, ((V)((by_1048 + 60D))), ((V)((((-Dp_1047) / 2D) + 18.5))), ((V)((SW_1043 - 12D))), ((V)(12D)), ((V)(11D)), LL_1050, Call(L__33, V.Undef));
ST_1130 = Call(slabX_16, V.Undef, x_1119, ((V)((by_1048 + 38D))), ((V)((((-Dp_1047) / 2D) + 24.4))), ((V)((SW_1043 - 14D))), ((V)(0.7)), ((V)(0.6)), STI_1052, Lit(ref _sh[82], _ln[82], ((V)(0.3)), ((V)(1D)), ((V)("lea"))));
Call(tiltAll_41, V.Undef, Arr(BK_1127, CU_1128, HD_1129, ST_1130), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(th_1125)), piv_1126);
PushC(o_1089, ref _mc1132[81], BK_1127);
fn_1131 = Arr(((V)(0D)), ((V)(FdLibm.Sin((-th_1125)))), ((V)(FdLibm.Cos(th_1125))));
if (Truthy(r_1122)) {
Call(on_1090, V.Undef, BK_1127, Arr(CU_1128, HD_1129), fn_1131);
} else {
InvokeC(o_1089, "push", ref _mc1132[82], CU_1128, HD_1129);
}
Call(on_1090, V.Undef, CU_1128, Arr(ST_1130), fn_1131);
if (Truthy(r_1122)) {
V FR_1133 = default;
FR_1133 = Call(tilt_40, V.Undef, Call(box_12, V.Undef, x_1119, ((V)((by_1048 + 5D))), ((V)(((Dp_1047 / 2D) + 10D))), ((V)((SW_1043 - 6D))), ((V)(7D)), ((V)(24D)), LEA_1049, Call(L__33, V.Undef, Lit(ref _sh[83], _ln[83], ((V)(4D)), ((V)(1D))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.1)), Arr(x_1119, ((V)((by_1048 + 5D))), ((V)(((Dp_1047 / 2D) - 2D)))));
Call(on_1090, V.Undef, SB_1123, InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc1132[83], Fn((V _arrowThis1141, int _argc1134, V sg_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
return Call(rod_44, V.Undef, Arr(Add(x_1119, ((V)((ToNum(sg_1140) * 20D)))), ((V)((by_1048 + 4D))), ((V)(((Dp_1047 / 2D) - 4D)))), Arr(Add(x_1119, ((V)((ToNum(sg_1140) * 20D)))), ((V)((by_1048 + 6D))), ((V)(((Dp_1047 / 2D) + 6D)))), ((V)(1D)), ((V)("#9aa0a6")), Call(M__31, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(6D)))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
PushC(o_1089, ref _mc1132[84], FR_1133);
} else {
Call(on_1090, V.Undef, SB_1123, Arr(Call(slabX_16, V.Undef, x_1119, ((V)((by_1048 + 4D))), ((V)(((Dp_1047 / 2D) - 3.2))), ((V)((SW_1043 - 8D))), ((V)(0.8)), ((V)(0.8)), Call(shade_21, V.Undef, LEA_1049, ((V)(0.6))), Lit(ref _sh[85], _ln[85], ((V)(0.3)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}
return default;
}, 2, "", true));
InvokeC(cxs_1054, "forEach", ref _mc1112[91], Fn((V _arrowThis1150, int _argc1142, V x_1148, V i_1149, V _a1146, V _a1147, V[] _rest1143) => {
MC[] _mc1154 = _mc;
double z_1151 = 0;
V CB_1152 = default;
V CP_1153 = default;
z_1151 = ((Dp_1047 / 2D) - 18D);
CB_1152 = Call(box_12, V.Undef, x_1148, ((V)(by_1048)), ((V)(0D)), ((V)(CW_1044)), ((V)(24D)), ((V)((Dp_1047 - 12D))), LD_1051, Call(L__33, V.Undef, Lit(ref _sh[86], _ln[86], ((V)(5D)), ((V)(1D)))));
CP_1153 = Call(box_12, V.Undef, x_1148, ((V)((by_1048 + 24D))), ((V)(0D)), ((V)(CW_1044)), ((V)(5D)), ((V)((Dp_1047 - 10D))), LEA_1049, Call(L__33, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(4D)), ((V)(2D)), ((V)(1D)))));
InvokeC(o_1089, "push", ref _mc1154[86], CB_1152, CP_1153);
Call(on_1090, V.Undef, CP_1153, InvokeC(Arr(Call(slabX_16, V.Undef, x_1148, ((V)((by_1048 + 29.1))), ((V)((-4D))), ((V)((CW_1044 - 3D))), ((V)(0.3)), ((V)(0.6)), Call(shade_21, V.Undef, LEA_1049, ((V)(0.55))), Lit(ref _sh[88], _ln[88], ((V)(0D)), ((V)(1D)))), Call(cyl_13, V.Undef, x_1148, ((V)((by_1048 + 29.2))), ((V)(z_1151)), ((V)(6.2)), ((V)(0.5)), ((V)("#5fc8ff")), Call(em_29, V.Undef, Lit(ref _sh[89], _ln[89], ((V)(16D)))))), "concat", ref _mc1154[87], Call(holder_56, V.Undef, x_1148, ((V)((by_1048 + 29.4))), ((V)(z_1151)), ((V)(5.2)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(on_1090, V.Undef, CB_1152, Arr(Call(ball_14, V.Undef, x_1148, ((V)((by_1048 + 18D))), ((V)(((Dp_1047 / 2D) - 6.5))), ((V)(1D)), ((V)("#5fc8ff")), Call(em_29, V.Undef, Lit(ref _sh[90], _ln[90], ((V)(2D)), ((V)(6D)))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
if (SEqN(i_1149, 0D)) {
V c0_1155 = default;
V cr_1156 = default;
{ V _t1157 = Call(cup_55, V.Undef, x_1148, ((V)((by_1048 + 29D))), ((V)(z_1151)), ((V)(4D)), ((V)(12D)), ((V)("#3a8fd8")));
{ V _t1158 = ListOf(_t1157);
{ V _t1159 = GetIdx(_t1158, 0D);
c0_1155 = _t1159; }
cr_1156 = RestFrom(_t1158, 1);
} }
PushC(o_1089, ref _mc1154[88], c0_1155);
Call(on_1090, V.Undef, c0_1155, cr_1156);
} else {
V BU_1160 = default;
BU_1160 = Call(cyl_13, V.Undef, x_1148, ((V)((by_1048 + 29D))), ((V)(z_1151)), ((V)(4.6)), ((V)(9D)), ((V)("#ffffff")), Call(PL_34, V.Undef, Lit(ref _sh[91], _ln[91], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D)))))));
PushC(o_1089, ref _mc1154[89], BU_1160);
Call(on_1090, V.Undef, BU_1160, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc1154[90], Fn((V _arrowThis1168, int _argc1161, V k_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
return Call(rod_44, V.Undef, Arr(((V)(((ToNum(x_1148) - 3.4) + (ToNum(k_1167) * 3.4)))), ((V)((by_1048 + 29.2))), ((V)((z_1151 + 4D)))), Arr(((V)(((ToNum(x_1148) - 4D) + (ToNum(k_1167) * 4D)))), ((V)((by_1048 + 37.8))), ((V)((z_1151 + 4.4)))), ((V)(0.9)), ((V)("#d9363b")), Call(PL_34, V.Undef, Lit(ref _sh[92], _ln[92], ((V)(4D)), ((V)(1D)))));
}, 1, "", true)));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis1176, int _argc1169, V k_1175, V _a1172, V _a1173, V _a1174, V[] _rest1170) => {
return Call(on_1090, V.Undef, BU_1160, Call(kern_54, V.Undef, ((V)(((ToNum(x_1148) - 3D) + ((ToNum(k_1175) % 3D) * 3D)))), ((V)(((by_1048 + 37.8) + (GtN(k_1175, 2D) ? 1.6 : 0D)))), ((V)(((z_1151 - 1.5) + (GtN(k_1175, 2D) ? 3D : 0D)))), ((V)(1.5)), k_1175));
}, 1, "", true));
}
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1112[94], Fn((V _arrowThis1184, int _argc1177, V sg_1183, V _a1180, V _a1181, V _a1182, V[] _rest1178) => {
MC[] _mc1187 = _mc;
double x_1185 = 0;
V AB_1186 = default;
x_1185 = (ToNum(sg_1183) * ((Wd_1046 / 2D) - (EW_1045 / 2D)));
AB_1186 = Call(box_12, V.Undef, ((V)(x_1185)), ((V)(by_1048)), ((V)(0D)), ((V)(EW_1045)), ((V)(26D)), ((V)((Dp_1047 - 8D))), LEA_1049, Call(L__33, V.Undef, Lit(ref _sh[93], _ln[93], ((V)(8D)), ((V)(1D)))));
InvokeC(o_1089, "push", ref _mc1187[92], AB_1186, Call(box_12, V.Undef, ((V)(x_1185)), ((V)((by_1048 + 26D))), ((V)(0D)), ((V)(EW_1045)), ((V)(5D)), ((V)((Dp_1047 - 6D))), LL_1050, Call(L__33, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(5D)), ((V)(2D)), ((V)(1D))))));
Call(on_1090, V.Undef, AB_1186, InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc1187[93], Fn((V _arrowThis1195, int _argc1188, V k_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
return Call(ball_14, V.Undef, ((V)((x_1185 - (ToNum(sg_1183) * 4D)))), ((V)(((by_1048 + 20D) - (ToNum(k_1194) * 5D)))), ((V)(((Dp_1047 / 2D) - 4.2))), ((V)(1.3)), ((V)("#c9ced3")), Call(M__31, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(3D)), ((V)(8D)), ((V)(0.5)))));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
return o_1089;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic68[46]);
egg_58 = Fn((V _arrowThis1211, int _argc1196, V x_1202, V y0_1203, V z_1204, V rx_1205, V[] _rest1197) => {
IC[] _ic1217 = _ic;
double ox_1212 = 0;
double oy_1213 = 0;
V oc_1214 = default;
V fz_1215 = default;
V ry_1206 = default;
V rz_1207 = default;
V SH_1208 = default;
V ID_1209 = default;
V o_1210 = default;
ry_1206 = (_argc1196 > 4 ? _rest1197[0] : V.Undef);
rz_1207 = (_argc1196 > 5 ? _rest1197[1] : V.Undef);
SH_1208 = (_argc1196 > 6 ? _rest1197[2] : V.Undef);
ID_1209 = (_argc1196 > 7 ? _rest1197[3] : V.Undef);
o_1210 = (_argc1196 > 8 ? _rest1197[4] : V.Undef);
o_1210 = (o_1210 is var _t1216 && Truthy(_t1216) ? _t1216 : NewObj(0).V);
ox_1212 = (ToNum(rx_1205) * ToNum((GetC(o_1210, "ow", ref _ic1217[47]) is var _t1218 && Truthy(_t1218) ? _t1218 : ((V)(0.76)))));
oy_1213 = (ToNum(ry_1206) * ToNum((GetC(o_1210, "oh", ref _ic1217[48]) is var _t1219 && Truthy(_t1219) ? _t1219 : ((V)(0.62)))));
oc_1214 = Add(y0_1203, ((V)((ToNum(ry_1206) * ToNum((GetC(o_1210, "oc", ref _ic1217[49]) is var _t1220 && Truthy(_t1220) ? _t1220 : ((V)(0.9))))))));
fz_1215 = Add(z_1204, ((V)((ToNum(rz_1207) * 0.58))));
return Lit(ref _sh[99], _ln[99], Arr(Call(ball_14, V.Undef, x_1202, y0_1203, z_1204, rx_1205, SH_1208, Call(G__35, V.Undef, Lit(ref _sh[97], _ln[97], ((V)((ToNum(ry_1206) / ToNum(rx_1205)))), ((V)((ToNum(rz_1207) / ToNum(rx_1205)))), ((V)(9D)), ((V)(24D)))))), Arr(Call(ball_14, V.Undef, x_1202, ((V)((ToNum(oc_1214) - oy_1213))), fz_1215, ((V)(ox_1212)), ID_1209, Lit(ref _sh[98], _ln[98], ((V)((oy_1213 / ox_1212))), ((V)(((ToNum(rz_1207) * 0.4) / ox_1212))), ((V)(7D)), ((V)(22D)), ((V)(1D)), ((V)("fab")), ((V)(0D))))), oc_1214, ((V)(ox_1212)), ((V)(oy_1213)), Add(fz_1215, ((V)((ToNum(rz_1207) * 0.4)))));
return default;
}, 9, "", true);
partOf_59 = Fn((V _arrowThis1228, int _argc1221, V L_1227, V _a1224, V _a1225, V _a1226, V[] _rest1222) => {
MC[] _mc1238 = _mc;
return InvokeC(L_1227, "map", ref _mc1238[95], Fn((V _arrowThis1236, int _argc1229, V S_1235, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
IC[] _ic1237 = _ic;
SetC(S_1235, "part", ((V)(1D)), ref _ic1237[50]);
return S_1235;
return default;
}, 1, "", true));
}, 1, "", true);
SetC(N_24, "pods16", Fn((V _arrowThis1246, int _argc1239, V S_1245, V _a1242, V _a1243, V _a1244, V[] _rest1240) => {
MC[] _mc1280 = _mc;
double n_1247 = 0;
double R_1248 = 0;
double CW_1249 = 0;
double Wd_1250 = 0;
double by_1251 = 0;
V xs_1252 = default;
V cxs_1253 = default;
V SH_1254 = default;
double TL_1255 = 0;
n_1247 = 3D;
R_1248 = 30D;
CW_1249 = 18D;
Wd_1250 = (((n_1247 * 2D) * R_1248) + ((n_1247 - 1D) * CW_1249));
by_1251 = 14D;
xs_1252 = Call(rep_28, V.Undef, ((V)(n_1247)), Fn((V _arrowThis1263, int _argc1256, V i_1262, V _a1259, V _a1260, V _a1261, V[] _rest1257) => {
return ((V)(((((-Wd_1250) / 2D) + R_1248) + (ToNum(i_1262) * ((2D * R_1248) + CW_1249)))));
}, 1, "", true));
cxs_1253 = Call(rep_28, V.Undef, ((V)((n_1247 - 1D))), Fn((V _arrowThis1271, int _argc1264, V i_1270, V _a1267, V _a1268, V _a1269, V[] _rest1265) => {
return Add(Add(GetK(xs_1252, i_1270), ((V)(R_1248))), ((V)((CW_1249 / 2D))));
}, 1, "", true));
SH_1254 = ((V)("#f2f4f8"));
TL_1255 = (-0.32);
return Lit(ref _sh[111], _ln[111], ((V)((Wd_1250 + 8D))), ((V)(((2D * R_1248) + 14D))), ((V)("sit")), InvokeC(xs_1252, "map", ref _mc1280[96], Fn((V _arrowThis1279, int _argc1272, V x_1278, V _a1275, V _a1276, V _a1277, V[] _rest1273) => {
return Lit(ref _sh[100], _ln[100], x_1278, ((V)(12D)), ((V)((by_1251 + 22D))));
}, 1, "", true)), Call(bobA_49, V.Undef, ((V)(4D)), ((V)(3.6))), Arr(((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0D))), Fn((V _arrowThis1288, int _argc1281, V P_1287, V _a1284, V _a1285, V _a1286, V[] _rest1282) => {
MC[] _mc1317 = _mc;
IC[] _ic1293 = _ic;
V o_1289 = default;
V IN_1290 = default;
V IL_1291 = default;
V ID_1292 = default;
o_1289 = Arr();
IN_1290 = GetC(P_1287, "a", ref _ic1293[51]);
IL_1291 = GetC(P_1287, "aL", ref _ic1293[52]);
ID_1292 = Call(shade_21, V.Undef, GetC(P_1287, "aD", ref _ic1293[53]), ((V)(0.8)));
InvokeC(xs_1252, "forEach", ref _mc1317[101], Fn((V _arrowThis1301, int _argc1294, V x_1300, V _a1297, V _a1298, V _a1299, V[] _rest1295) => {
MC[] _mc1307 = _mc;
IC[] _ic1306 = _ic;
V E_1302 = default;
V piv_1303 = default;
V cz_1304 = default;
V L_1305 = default;
E_1302 = Call(egg_58, V.Undef, x_1300, ((V)((by_1251 - 6D))), ((V)(0D)), ((V)(R_1248)), ((V)(38D)), ((V)(R_1248)), SH_1254, ID_1292, Lit(ref _sh[101], _ln[101], ((V)(0.74)), ((V)(0.6)), ((V)(0.92))));
piv_1303 = Arr(x_1300, ((V)(by_1251)), ((V)(0D)));
cz_1304 = GetC(E_1302, "fz", ref _ic1306[54]);
L_1305 = InvokeC(GetC(E_1302, "shell", ref _ic1306[56]), "concat", ref _mc1307[97], GetC(E_1302, "part", ref _ic1306[55]), Call(partOf_59, V.Undef, Arr(Call(pillowY_19, V.Undef, x_1300, ((V)((by_1251 + 6D))), ((V)((ToNum(cz_1304) - 2D))), ((V)(38D)), ((V)(11D)), ((V)(20D)), IL_1291, Call(L__33, V.Undef)), Call(pillowZ_20, V.Undef, x_1300, ((V)((by_1251 + 14D))), ((V)((ToNum(cz_1304) - 5D))), ((V)(36D)), ((V)(34D)), ((V)(7D)), IN_1290, Call(L__33, V.Undef)), Call(pillowZ_20, V.Undef, x_1300, ((V)((by_1251 + 44D))), ((V)((ToNum(cz_1304) - 6D))), ((V)(24D)), ((V)(10D)), ((V)(6D)), IL_1291, Call(L__33, V.Undef)), Call(ball_14, V.Undef, x_1300, ((V)((by_1251 + 53D))), ((V)((ToNum(cz_1304) - 9D))), ((V)(2.4)), ((V)("#7ff0ff")), Call(em_29, V.Undef, Lit(ref _sh[102], _ln[102], ((V)(3D)), ((V)(8D)), ((V)(1D))))))));
InvokeC(Call(tiltAll_41, V.Undef, L_1305, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(TL_1255)), piv_1303), "forEach", ref _mc1307[99], Fn((V _arrowThis1315, int _argc1308, V s_1314, V _a1311, V _a1312, V _a1313, V[] _rest1309) => {
MC[] _mc1316 = _mc;
return PushC(o_1289, ref _mc1316[98], s_1314);
}, 1, "", true));
PushC(o_1289, ref _mc1307[100], Call(cyl_13, V.Undef, x_1300, ((V)((by_1251 - 9D))), ((V)(0D)), ((V)(10D)), ((V)(1.4)), ((V)("#8ff6ff")), Call(em_29, V.Undef, Lit(ref _sh[103], _ln[103], ((V)(18D))))));
return default;
}, 1, "", true));
InvokeC(cxs_1253, "forEach", ref _mc1317[104], Fn((V _arrowThis1326, int _argc1318, V x_1324, V i_1325, V _a1322, V _a1323, V[] _rest1319) => {
MC[] _mc1327 = _mc;
InvokeC(o_1289, "push", ref _mc1327[102], Call(cyl_13, V.Undef, x_1324, ((V)((by_1251 - 4D))), ((V)(6D)), ((V)(7D)), ((V)(30D)), SH_1254, Call(G__35, V.Undef, Lit(ref _sh[104], _ln[104], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_13, V.Undef, x_1324, ((V)((by_1251 + 26D))), ((V)(6D)), ((V)(7.4)), ((V)(1D)), ((V)("#7ff0ff")), Call(em_29, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(16D))))), Call(cyl_13, V.Undef, x_1324, ((V)((by_1251 + 26.6))), ((V)(6D)), ((V)(5D)), ((V)(0.6)), ((V)("#1a1d2a")), Lit(ref _sh[106], _ln[106], ((V)(14D)))));
InvokeC(o_1289, "push", ref _mc1327[103], Call(cyl_13, V.Undef, x_1324, ((V)((by_1251 + 27D))), ((V)(6D)), ((V)(3D)), ((V)(9D)), ((V)("#bfefff")), Lit(ref _sh[107], _ln[107], ((V)(12D)), ((V)(0.55)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_13, V.Undef, x_1324, ((V)((by_1251 + 27.4))), ((V)(6D)), ((V)(2.5)), ((V)(6D)), ((V)((Truthy(i_1325) ? "#ff6fae" : "#7ff0ff"))), Call(em_29, V.Undef, Lit(ref _sh[108], _ln[108], ((V)(12D)), ((V)(0.85))))), Call(rod_44, V.Undef, Arr(x_1324, ((V)((by_1251 + 36D))), ((V)(6D))), Arr(Add(x_1324, ((V)(1.4))), ((V)((by_1251 + 42D))), ((V)(5D))), ((V)(0.5)), ((V)("#ffffff")), Call(PL_34, V.Undef, Lit(ref _sh[109], _ln[109], ((V)(4D))))));
return default;
}, 2, "", true));
return o_1289;
return default;
}, 1, "build", true), Fn((V _arrowThis1335, int _argc1328, V c_1334, V _a1331, V _a1332, V _a1333, V[] _rest1329) => {
MC[] _mc1347 = _mc;
JsStrBuf u_1336 = null;
u_1336 = new JsStrBuf("<defs><radialGradient id=\"p16hv\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.85\"/><stop offset=\"0.55\" stop-color=\"#5fd8ff\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#5fd8ff\" stop-opacity=\"0\"/></radialGradient></defs>");
InvokeC(xs_1252, "forEach", ref _mc1347[105], Fn((V _arrowThis1345, int _argc1337, V x_1343, V i_1344, V _a1341, V _a1342, V[] _rest1338) => {
IC[] _ic1346 = _ic;
u_1336.V(Add(Call(fxEll_50, V.Undef, c_1334, x_1343, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)("url(#p16hv)")), Call(an_48, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(3.6)), ((V)(((-ToNum(i_1344)) * 0.4))))), Call(fxEll_50, V.Undef, c_1334, x_1343, ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(JsStrBuf.Begin().S("none\" stroke=\"#8ff6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(GetC(c_1334, "k", ref _ic1346[57]))))))).S("\" stroke-opacity=\"0.8").End())), Add(Add(Call(an_48, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((8D * ToNum(GetC(c_1334, "k", ref _ic1346[58]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((30D * ToNum(GetC(c_1334, "k", ref _ic1346[59]))))))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1344)) * 0.8)))), Call(an_48, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((8D * ToNum(GetC(c_1334, "k", ref _ic1346[60]))) * ToNum(GetC(X_9, "SA", ref _ic1346[61]))))))).S(";").V(Call(f1_23, V.Undef, ((V)(((30D * ToNum(GetC(c_1334, "k", ref _ic1346[62]))) * ToNum(GetC(X_9, "SA", ref _ic1346[63]))))))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1344)) * 0.8))))), Call(an_48, V.Undef, ((V)("stroke-opacity")), ((V)("0.9;0")), ((V)(2.4)), ((V)(((-ToNum(i_1344)) * 0.8))))))));
return default;
}, 2, "", true));
return Lit(ref _sh[110], _ln[110], ((V)(u_1336.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic68[64]);
SetC(N_24, "royal16", Fn((V _arrowThis1355, int _argc1348, V S_1354, V _a1351, V _a1352, V _a1353, V[] _rest1349) => {
MC[] _mc1402 = _mc;
double n_1356 = 0;
double SW_1357 = 0;
double AW_1358 = 0;
double Wd_1359 = 0;
double Dp_1360 = 0;
V MAH_1361 = default;
V MAL_1362 = default;
V VEL_1363 = default;
V VL_1364 = default;
V VD_1365 = default;
V xs_1366 = default;
V axs_1367 = default;
double AR_1368 = 0;
V archTop_1369 = default;
n_1356 = 3D;
SW_1357 = 56D;
AW_1358 = 15D;
Wd_1359 = ((n_1356 * SW_1357) + ((n_1356 + 1D) * AW_1358));
Dp_1360 = 100D;
MAH_1361 = ((V)("#6a2a1c"));
MAL_1362 = Call(shade_21, V.Undef, MAH_1361, ((V)(1.22)));
VEL_1363 = ((V)("#a3202f"));
VL_1364 = Call(shade_21, V.Undef, VEL_1363, ((V)(1.16)));
VD_1365 = Call(shade_21, V.Undef, VEL_1363, ((V)(0.76)));
xs_1366 = Call(rep_28, V.Undef, ((V)(n_1356)), Fn((V _arrowThis1377, int _argc1370, V i_1376, V _a1373, V _a1374, V _a1375, V[] _rest1371) => {
return ((V)((((((-Wd_1359) / 2D) + AW_1358) + (SW_1357 / 2D)) + (ToNum(i_1376) * (SW_1357 + AW_1358)))));
}, 1, "", true));
axs_1367 = Call(rep_28, V.Undef, ((V)((n_1356 + 1D))), Fn((V _arrowThis1385, int _argc1378, V i_1384, V _a1381, V _a1382, V _a1383, V[] _rest1379) => {
return ((V)(((((-Wd_1359) / 2D) + (AW_1358 / 2D)) + (ToNum(i_1384) * (SW_1357 + AW_1358)))));
}, 1, "", true));
AR_1368 = 26D;
archTop_1369 = Fn((V _arrowThis1393, int _argc1386, V xo_1392, V _a1389, V _a1390, V _a1391, V[] _rest1387) => {
return ((V)((71D + System.Math.Sqrt(Max(0D, ((AR_1368 * AR_1368) - Pow(Max(0D, (System.Math.Abs(ToNum(xo_1392)) - 1D)), 2D)))))));
}, 1, "", true);
return Lit(ref _sh[127], _ln[127], ((V)((Wd_1359 + 10D))), ((V)((Dp_1360 + 6D))), ((V)("sit")), InvokeC(xs_1366, "map", ref _mc1402[106], Fn((V _arrowThis1401, int _argc1394, V x_1400, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
return Lit(ref _sh[112], _ln[112], x_1400, ((V)(10D)), ((V)(34D)));
}, 1, "", true)), Fn((V _arrowThis1409, int _argc1403, V _a1405, V _a1406, V _a1407, V _a1408, V[] _rest1404) => {
MC[] _mc1411 = _mc;
V o_1410 = default;
o_1410 = Arr();
InvokeC(o_1410, "push", ref _mc1411[107], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_1359 + 8D))), ((V)(8D)), ((V)((Dp_1360 + 4D))), MAH_1361, Call(W__30, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(3D)), ((V)(1.2))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(6.2)), ((V)(((Dp_1360 / 2D) + 2.1))), ((V)((Wd_1359 + 7D))), ((V)(1.6)), ((V)(1.2)), GOLD_26, Call(M__31, V.Undef, Lit(ref _sh[114], _ln[114], ((V)(0.5))))));
Call(rep_28, V.Undef, ((V)(9D)), Fn((V _arrowThis1419, int _argc1412, V i_1418, V _a1415, V _a1416, V _a1417, V[] _rest1413) => {
MC[] _mc1420 = _mc;
return PushC(o_1410, ref _mc1420[108], Call(ball_14, V.Undef, ((V)(((((-Wd_1359) / 2D) + 10D) + ((ToNum(i_1418) * (Wd_1359 - 20D)) / 8D)))), ((V)(2.6)), ((V)(((Dp_1360 / 2D) + 2.4))), ((V)(1.2)), ((V)("#ffd98a")), Call(em_29, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(2D)), ((V)(6D))))));
}, 1, "", true));
InvokeC(xs_1366, "forEach", ref _mc1411[115], Fn((V _arrowThis1428, int _argc1421, V x_1427, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
MC[] _mc1431 = _mc;
double bz_1429 = 0;
V B_1430 = default;
bz_1429 = (((-Dp_1360) / 2D) + 14D);
InvokeC(o_1410, "push", ref _mc1431[109], Call(box_12, V.Undef, x_1427, ((V)(8D)), ((V)(6D)), ((V)((SW_1357 - 2D))), ((V)(15D)), ((V)((Dp_1360 - 22D))), VD_1365, Call(F__32, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(6D))))), Call(pillowY_19, V.Undef, x_1427, ((V)(22D)), ((V)(9D)), ((V)((SW_1357 - 6D))), ((V)(11D)), ((V)((Dp_1360 - 36D))), VL_1364, Call(F__32, V.Undef)), Call(slabX_16, V.Undef, x_1427, ((V)(22.6)), ((V)(((9D + ((Dp_1360 - 36D) / 2D)) - 0.4))), ((V)((SW_1357 - 10D))), ((V)(1.2)), ((V)(1D)), GOLD_26, Call(M__31, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(0.4)), ((V)(1D))))));
B_1430 = Arr(Call(slab_15, V.Undef, x_1427, ((V)(20D)), ((V)((bz_1429 - 1.8))), ((V)((SW_1357 + 2D))), ((V)(78D)), ((V)(10D)), GOLD_26, Call(M__31, V.Undef, Lit(ref _sh[118], _ln[118], ((V)((AR_1368 + 1D))), ((V)(4D))))), Call(slab_15, V.Undef, x_1427, ((V)(21D)), ((V)(bz_1429)), ((V)((SW_1357 - 2D))), ((V)(76D)), ((V)(13D)), VEL_1363, Call(F__32, V.Undef, Lit(ref _sh[119], _ln[119], ((V)(AR_1368)), ((V)(4D))))));
InvokeC(Arr(((V)((-19.5))), ((V)((-6.5))), ((V)(6.5)), ((V)(19.5))), "forEach", ref _mc1431[111], Fn((V _arrowThis1439, int _argc1432, V xo_1438, V _a1435, V _a1436, V _a1437, V[] _rest1433) => {
MC[] _mc1441 = _mc;
double top_1440 = 0;
top_1440 = (ToNum(Call(archTop_1369, V.Undef, xo_1438)) - 5.5);
PushC(B_1430, ref _mc1441[110], Call(pillowZ_20, V.Undef, Add(x_1427, xo_1438), ((V)(31D)), ((V)((bz_1429 + 10D))), ((V)(12.6)), ((V)((top_1440 - 31D))), ((V)(5.4)), VEL_1363, Call(F__32, V.Undef)));
return default;
}, 1, "", true));
PushC(B_1430, ref _mc1431[112], Call(ball_14, V.Undef, x_1427, ((V)(97.6)), ((V)((bz_1429 - 1.8))), ((V)(3D)), GOLD_26, Call(M__31, V.Undef, Lit(ref _sh[120], _ln[120], ((V)(0.5)), ((V)(4D)), ((V)(12D))))));
InvokeC(Call(tiltAll_41, V.Undef, B_1430, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.05))), Arr(x_1427, ((V)(22D)), ((V)(bz_1429)))), "forEach", ref _mc1431[114], Fn((V _arrowThis1449, int _argc1442, V s_1448, V _a1445, V _a1446, V _a1447, V[] _rest1443) => {
MC[] _mc1450 = _mc;
return PushC(o_1410, ref _mc1450[113], s_1448);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(axs_1367, "forEach", ref _mc1411[125], Fn((V _arrowThis1459, int _argc1451, V x_1457, V i_1458, V _a1455, V _a1456, V[] _rest1452) => {
MC[] _mc1462 = _mc;
double z_1460 = 0;
double zf_1461 = 0;
z_1460 = ((Dp_1360 / 2D) - 16D);
zf_1461 = (2D + ((Dp_1360 - 14D) / 2D));
InvokeC(o_1410, "push", ref _mc1462[116], Call(box_12, V.Undef, x_1457, ((V)(8D)), ((V)(2D)), ((V)(AW_1358)), ((V)(27D)), ((V)((Dp_1360 - 14D))), MAH_1361, Call(W__30, V.Undef, Lit(ref _sh[121], _ln[121], ((V)(4D)), ((V)(1.4))))), Call(box_12, V.Undef, x_1457, ((V)(35D)), ((V)(2D)), ((V)((AW_1358 + 2D))), ((V)(5D)), ((V)((Dp_1360 - 10D))), VEL_1363, Call(F__32, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(4D)), ((V)(2.2))))));
InvokeC(o_1410, "push", ref _mc1462[117], Call(slab_15, V.Undef, x_1457, ((V)(13D)), ((V)((zf_1461 + 0.2))), ((V)((AW_1358 - 5D))), ((V)(16D)), ((V)(0.6)), MAL_1362, Call(W__30, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(2.4)), ((V)(1D))))), Call(disc_18, V.Undef, x_1457, ((V)(21D)), ((V)((zf_1461 + 0.6))), ((V)(3D)), ((V)(0.8)), GOLD_26, Call(M__31, V.Undef, Lit(ref _sh[124], _ln[124], ((V)(16D))))), Call(ball_14, V.Undef, x_1457, ((V)(20.4)), ((V)((zf_1461 + 1.3))), ((V)(1.2)), Call(shade_21, V.Undef, GOLD_26, ((V)(1.2))), Call(M__31, V.Undef, Lit(ref _sh[125], _ln[125], ((V)(3D)), ((V)(8D)), ((V)(0.4)), ((V)(1D))))));
InvokeC(Call(holder_56, V.Undef, x_1457, ((V)(40D)), ((V)(z_1460)), ((V)(4.8)), GOLD_26), "forEach", ref _mc1462[119], Fn((V _arrowThis1470, int _argc1463, V s_1469, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
MC[] _mc1471 = _mc;
return PushC(o_1410, ref _mc1471[118], s_1469);
}, 1, "", true));
if (SEqN(i_1458, 1D)) {
InvokeC(Call(cup_55, V.Undef, x_1457, ((V)(40.6)), ((V)(z_1460)), ((V)(3.8)), ((V)(12D)), ((V)("#ffffff")), ((V)("#d9363b"))), "forEach", ref _mc1462[121], Fn((V _arrowThis1479, int _argc1472, V s_1478, V _a1475, V _a1476, V _a1477, V[] _rest1473) => {
MC[] _mc1480 = _mc;
return PushC(o_1410, ref _mc1480[120], s_1478);
}, 1, "", true));
}
if (SEqN(i_1458, 2D)) {
PushC(o_1410, ref _mc1462[122], Call(cyl_13, V.Undef, x_1457, ((V)(40.6)), ((V)(z_1460)), ((V)(4.4)), ((V)(9D)), ((V)("#d4a640")), Call(M__31, V.Undef, Lit(ref _sh[126], _ln[126], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))))));
Call(rep_28, V.Undef, ((V)(6D)), Fn((V _arrowThis1488, int _argc1481, V k_1487, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
MC[] _mc1498 = _mc;
return InvokeC(Call(kern_54, V.Undef, ((V)(((ToNum(x_1457) - 2.8) + ((ToNum(k_1487) % 3D) * 2.8)))), ((V)((49.4 + (GtN(k_1487, 2D) ? 1.6 : 0D)))), ((V)(((z_1460 - 1.4) + (GtN(k_1487, 2D) ? 2.8 : 0D)))), ((V)(1.5)), k_1487), "forEach", ref _mc1498[124], Fn((V _arrowThis1496, int _argc1489, V s_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
MC[] _mc1497 = _mc;
return PushC(o_1410, ref _mc1497[123], s_1495);
}, 1, "", true));
}, 1, "", true));
}
return default;
}, 2, "", true));
return o_1410;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic68[65]);
SetC(N_24, "camp16", Fn((V _arrowThis1506, int _argc1499, V S_1505, V _a1502, V _a1503, V _a1504, V[] _rest1500) => {
V FR_1507 = default;
V CAN_1508 = default;
V CL_1509 = default;
V CD_1510 = default;
double hw_1511 = 0;
double hd_1512 = 0;
double ht_1513 = 0;
FR_1507 = ((V)("#2c2e33"));
CAN_1508 = ((V)("#3f7a52"));
CL_1509 = Call(shade_21, V.Undef, CAN_1508, ((V)(1.12)));
CD_1510 = Call(shade_21, V.Undef, CAN_1508, ((V)(0.72)));
hw_1511 = 22D;
hd_1512 = 19D;
ht_1513 = 29D;
return Lit(ref _sh[143], _ln[143], ((V)(64D)), ((V)(52D)), ((V)("sit")), Arr(Lit(ref _sh[128], _ln[128], ((V)(0D)), ((V)(2D)), ((V)(31D)))), Fn((V _arrowThis1520, int _argc1514, V _a1516, V _a1517, V _a1518, V _a1519, V[] _rest1515) => {
MC[] _mc1541 = _mc;
V o_1521 = default;
V T_1522 = default;
o_1521 = Arr();
T_1522 = Fn((V _arrowThis1531, int _argc1523, V a_1529, V b_1530, V _a1527, V _a1528, V[] _rest1524) => {
MC[] _mc1532 = _mc;
return PushC(o_1521, ref _mc1532[126], Call(rod_44, V.Undef, a_1529, b_1530, ((V)(1.15)), FR_1507, Call(M__31, V.Undef, Lit(ref _sh[129], _ln[129], ((V)(8D))))));
}, 2, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1541[127], Fn((V _arrowThis1540, int _argc1533, V sz_1539, V _a1536, V _a1537, V _a1538, V[] _rest1534) => {
Call(T_1522, V.Undef, Arr(((V)((-hw_1511))), ((V)(0D)), ((V)((ToNum(sz_1539) * hd_1512)))), Arr(((V)(hw_1511)), ((V)(ht_1513)), ((V)((ToNum(sz_1539) * hd_1512)))));
Call(T_1522, V.Undef, Arr(((V)(hw_1511)), ((V)(0D)), ((V)((ToNum(sz_1539) * hd_1512)))), Arr(((V)((-hw_1511))), ((V)(ht_1513)), ((V)((ToNum(sz_1539) * hd_1512)))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1541[131], Fn((V _arrowThis1549, int _argc1542, V sx_1548, V _a1545, V _a1546, V _a1547, V[] _rest1543) => {
MC[] _mc1559 = _mc;
Call(T_1522, V.Undef, Arr(((V)((ToNum(sx_1548) * hw_1511))), ((V)(0D)), ((V)(hd_1512))), Arr(((V)((ToNum(sx_1548) * hw_1511))), ((V)(ht_1513)), ((V)((-hd_1512)))));
Call(T_1522, V.Undef, Arr(((V)((ToNum(sx_1548) * hw_1511))), ((V)(0D)), ((V)((-hd_1512)))), Arr(((V)((ToNum(sx_1548) * hw_1511))), ((V)(ht_1513)), ((V)(hd_1512))));
Call(T_1522, V.Undef, Arr(((V)((ToNum(sx_1548) * (hw_1511 - 1D)))), ((V)(ht_1513)), ((V)((-hd_1512)))), Arr(((V)((ToNum(sx_1548) * (hw_1511 - 2D)))), ((V)(64D)), ((V)((-26D)))));
Call(T_1522, V.Undef, Arr(((V)((ToNum(sx_1548) * hw_1511))), ((V)(ht_1513)), ((V)(hd_1512))), Arr(((V)((ToNum(sx_1548) * (hw_1511 + 1D)))), ((V)(44D)), ((V)(17D))));
Call(T_1522, V.Undef, Arr(((V)((ToNum(sx_1548) * (hw_1511 + 1D)))), ((V)(44D)), ((V)(17D))), Arr(((V)((ToNum(sx_1548) * (hw_1511 - 1.5)))), ((V)(46D)), ((V)((-23D)))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1559[129], Fn((V _arrowThis1557, int _argc1550, V sz_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
MC[] _mc1558 = _mc;
return PushC(o_1521, ref _mc1558[128], Call(ball_14, V.Undef, ((V)((ToNum(sx_1548) * hw_1511))), ((V)((-0.6))), ((V)((ToNum(sz_1556) * hd_1512))), ((V)(2D)), ((V)("#18191c")), Lit(ref _sh[130], _ln[130], ((V)(3D)), ((V)(8D)), ((V)(0.6)), ((V)(0D)))));
}, 1, "", true));
PushC(o_1521, ref _mc1559[130], Call(box_12, V.Undef, ((V)((ToNum(sx_1548) * (hw_1511 + 0.5)))), ((V)(45.6)), ((V)((-3D))), ((V)(6D)), ((V)(1.6)), ((V)(36D)), CAN_1508, Call(F__32, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(1.4)), ((V)(0D))))));
return default;
}, 1, "", true));
InvokeC(o_1521, "push", ref _mc1541[132], Call(box_12, V.Undef, ((V)(0D)), ((V)(26.5)), ((V)(0D)), ((V)(42D)), ((V)(3D)), ((V)(38D)), CAN_1508, Call(F__32, V.Undef, Lit(ref _sh[132], _ln[132], ((V)(2D)), ((V)(1D))))), Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(25.4)), ((V)(0D)), ((V)(34D)), ((V)(4D)), ((V)(30D)), CL_1509, Call(F__32, V.Undef)), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(27D)), ((V)((hd_1512 - 0.4))), ((V)(42D)), ((V)(2.4)), ((V)(1D)), CD_1510, Call(F__32, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(0.6))))));
InvokeC(Call(tiltAll_41, V.Undef, Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(((-hd_1512) - 0.6))), ((V)(39D)), ((V)(29D)), ((V)(2.2)), CAN_1508, Call(F__32, V.Undef, Lit(ref _sh[134], _ln[134], ((V)(2D))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(((-hd_1512) - 0.6))), ((V)(39D)), ((V)(2.4)), ((V)(2.6)), CD_1510, Call(F__32, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(0.8))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(((-hd_1512) - 0.6))), ((V)(39D)), ((V)(2.4)), ((V)(2.6)), CD_1510, Call(F__32, V.Undef, Lit(ref _sh[136], _ln[136], ((V)(0.8)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.197))), Arr(((V)(0D)), ((V)(ht_1513)), ((V)((-hd_1512))))), "forEach", ref _mc1541[134], Fn((V _arrowThis1567, int _argc1560, V s_1566, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
MC[] _mc1568 = _mc;
return PushC(o_1521, ref _mc1568[133], s_1566);
}, 1, "", true));
InvokeC(o_1521, "push", ref _mc1541[135], Call(rod_44, V.Undef, Arr(((V)((hw_1511 + 1D))), ((V)(42D)), ((V)(13D))), Arr(((V)((hw_1511 + 7D))), ((V)(40D)), ((V)(13D))), ((V)(0.8)), FR_1507, Call(M__31, V.Undef, Lit(ref _sh[137], _ln[137], ((V)(6D))))), Call(arcW_17, V.Undef, ((V)((hw_1511 + 8D))), ((V)(33D)), ((V)(13D)), ((V)(5D)), ((V)(5D)), ((V)(0.7)), ((V)(7D)), ((V)(0D)), ((V)((2D * PI_25))), CD_1510, Call(F__32, V.Undef, Lit(ref _sh[138], _ln[138], ((V)(12D))))), Call(cyl_13, V.Undef, ((V)((hw_1511 + 8D))), ((V)(33D)), ((V)(13D)), ((V)(4.6)), ((V)(0.6)), CD_1510, Lit(ref _sh[139], _ln[139], ((V)(12D)))));
InvokeC(o_1521, "push", ref _mc1541[136], Call(cyl_13, V.Undef, ((V)((hw_1511 + 8D))), ((V)(33.4)), ((V)(13D)), ((V)(3.6)), ((V)(11D)), ((V)("#d9363b")), Call(M__31, V.Undef, Lit(ref _sh[140], _ln[140], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(0.8)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.82))))))), Call(cyl_13, V.Undef, ((V)((hw_1511 + 8D))), ((V)(38D)), ((V)(13D)), ((V)(3.7)), ((V)(2D)), ((V)("#ffffff")), Lit(ref _sh[141], _ln[141], ((V)(12D)), ((V)(1D)))), Call(cyl_13, V.Undef, ((V)((hw_1511 + 8D))), ((V)(44.4)), ((V)(13D)), ((V)(3D)), ((V)(0.4)), CH_27, Call(M__31, V.Undef, Lit(ref _sh[142], _ln[142], ((V)(10D))))));
return o_1521;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic68[66]);
BBR_60 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(36D)), ((V)(33D))), Arr(((V)(3D)), ((V)(0D)), ((V)(4D)), ((V)(42D)), ((V)(38D))), Arr(((V)(9D)), ((V)(0D)), ((V)(4D)), ((V)(45D)), ((V)(41D))), Arr(((V)(15D)), ((V)(0D)), ((V)(3D)), ((V)(45D)), ((V)(40.5))), Arr(((V)(20D)), ((V)(0D)), ((V)(1D)), ((V)(43D)), ((V)(37D))), Arr(((V)(24D)), ((V)(0D)), ((V)((-2D))), ((V)(40D)), ((V)(32D))), Arr(((V)(27D)), ((V)(0D)), ((V)((-7D))), ((V)(36.5)), ((V)(26D))), Arr(((V)(30D)), ((V)(0D)), ((V)((-11D))), ((V)(33.5)), ((V)(21D))), Arr(((V)(35D)), ((V)(0D)), ((V)((-14D))), ((V)(30D)), ((V)(17D))), Arr(((V)(40D)), ((V)(0D)), ((V)((-15D))), ((V)(26D)), ((V)(14D))), Arr(((V)(44D)), ((V)(0D)), ((V)((-15.5))), ((V)(19.5)), ((V)(10.5))), Arr(((V)(46.6)), ((V)(0D)), ((V)((-15.5))), ((V)(10.5)), ((V)(6D))), Arr(((V)(47.4)), ((V)(0D)), ((V)((-15.5))), ((V)(2D)), ((V)(1.4))));
bbAt_61 = FnTup((V _arrowThis1577, int _argc1569, V k_1575, V f_1576, V _a1573, V _a1574, V[] _rest1570) => {
V q_1578 = default;
q_1578 = GetK(BBR_60, k_1575);
return new Tup(Add(GetI(q_1578, 1), ((V)((ToNum(GetI(q_1578, 3)) * FdLibm.Cos(ToNum(f_1576)))))), GetI(q_1578, 0), Add(GetI(q_1578, 2), ((V)((ToNum(GetI(q_1578, 4)) * FdLibm.Sin(ToNum(f_1576)))))));
return default;
}, 2, "", true);
SetC(N_24, "bean16", Fn((V _arrowThis1586, int _argc1579, V S_1585, V _a1582, V _a1583, V _a1584, V[] _rest1580) => {
return Lit(ref _sh[149], _ln[149], ((V)(92D)), ((V)(84D)), ((V)("sit")), Arr(Lit(ref _sh[144], _ln[144], ((V)(0D)), ((V)(13D)), ((V)(27D)))), Fn((V _arrowThis1594, int _argc1587, V P_1593, V _a1590, V _a1591, V _a1592, V[] _rest1588) => {
MC[] _mc1599 = _mc;
IC[] _ic1598 = _ic;
V o_1595 = default;
V A_1596 = default;
V AD_1597 = default;
o_1595 = Arr();
A_1596 = GetC(P_1593, "a", ref _ic1598[67]);
AD_1597 = GetC(P_1593, "aD", ref _ic1598[68]);
PushC(o_1595, ref _mc1599[137], Call(loft_43, V.Undef, BBR_60, A_1596, Call(F__32, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(30D))))));
{
double f_1600 = 0;
Tup q_1601 = default;
f_1600 = (PI_25 * 0.3);
q_1601 = CallT(bbAt_61, V.Undef, ((V)(3D)), ((V)(f_1600)));
InvokeC(o_1595, "push", ref _mc1599[138], Call(box_12, V.Undef, Add(q_1601.Get(0), ((V)((FdLibm.Cos(f_1600) * 0.7)))), ((V)(9D)), Add(q_1601.Get(2), ((V)((FdLibm.Sin(f_1600) * 0.7)))), ((V)(6D)), ((V)(6.4)), ((V)(0.9)), ((V)("#f3ead8")), Lit(ref _sh[146], _ln[146], ((V)(0.6)), ((V)((f_1600 + (PI_25 / 2D)))), ((V)(1D)), ((V)("fab")))), Call(box_12, V.Undef, Add(q_1601.Get(0), ((V)((FdLibm.Cos(f_1600) * 1.2)))), ((V)(12.8)), Add(q_1601.Get(2), ((V)((FdLibm.Sin(f_1600) * 1.2)))), ((V)(6.1)), ((V)(1.4)), ((V)(0.4)), ((V)("#d9363b")), Lit(ref _sh[147], _ln[147], ((V)(0D)), ((V)((f_1600 + (PI_25 / 2D)))), ((V)(1D)))));
}
return o_1595;
return default;
}, 1, "build", true), Fn((V _arrowThis1609, int _argc1602, V c_1608, V _a1605, V _a1606, V _a1607, V[] _rest1603) => {
MC[] _mc1630 = _mc;
IC[] _ic1628 = _ic;
V A_1610 = default;
V DK_1611 = default;
V LT_1612 = default;
V o0_1613 = default;
V e1_1614 = default;
double cT_1615 = 0;
double sT_1616 = 0;
V k_1617 = default;
V vis_1618 = default;
JsStrBuf wl_1619 = null;
V seam_1620 = default;
V sm_1621 = default;
V dn_1622 = default;
double dr_1623 = 0;
V crease_1624 = default;
V rim_1625 = default;
V fold_1626 = default;
V lip_1627 = default;
A_1610 = (GetC(GetC(c_1608, "P", ref _ic1628[69]), "a", ref _ic1628[70]) is var _t1629 && Truthy(_t1629) ? _t1629 : ((V)("#d99a35")));
DK_1611 = Call(shade_21, V.Undef, A_1610, ((V)(0.5)));
LT_1612 = Call(mix_22, V.Undef, A_1610, ((V)("#ffffff")), ((V)(0.45)));
o0_1613 = InvokeC(c_1608, "p", ref _mc1630[139], ((V)(0D)), ((V)(0D)), ((V)(0D)));
e1_1614 = InvokeC(c_1608, "p", ref _mc1630[140], ((V)(1D)), ((V)(0D)), ((V)(0D)));
cT_1615 = ((ToNum(GetI(e1_1614, 0)) - ToNum(GetI(o0_1613, 0))) / ToNum(GetC(c_1608, "k", ref _ic1628[71])));
sT_1616 = ((-(ToNum(GetI(e1_1614, 1)) - ToNum(GetI(o0_1613, 1)))) / (ToNum(GetC(c_1608, "k", ref _ic1628[72])) * ToNum(GetC(X_9, "SA", ref _ic1628[73]))));
k_1617 = GetC(c_1608, "k", ref _ic1628[74]);
vis_1618 = Fn((V _arrowThis1639, int _argc1631, V k2_1637, V f_1638, V _a1635, V _a1636, V[] _rest1632) => {
V q_1640 = default;
q_1640 = GetK(BBR_60, k2_1637);
return ((V)((((-(FdLibm.Cos(ToNum(f_1638)) / ToNum(GetI(q_1640, 3)))) * sT_1616) + ((FdLibm.Sin(ToNum(f_1638)) / ToNum(GetI(q_1640, 4))) * cT_1615))));
return default;
}, 2, "", true);
wl_1619 = new JsStrBuf("");
{
double j_1641 = 0;
j_1641 = 0D;
while (true) {
if (!((j_1641 < 34D))) break;
double f_1643 = 0;
V seg_1644 = default;
V pts_1645 = default;
f_1643 = (((j_1641 / 34D) * 2D) * PI_25);
seg_1644 = Arr();
pts_1645 = Arr();
{
double k2_1646 = 0;
k2_1646 = 1D;
while (true) {
if (!((k2_1646 < (ToNum(GetLen(BBR_60)) - 1D)))) break;
if (GtN(Call(vis_1618, V.Undef, ((V)(k2_1646)), ((V)(f_1643))), 0.004)) {
PushC(pts_1645, ref _mc1630[141], Call(P2_47, V.Undef, InvokeSpread(c_1608, "p", new ArrBuilder().Spread(Call(bbAt_61, V.Undef, ((V)(k2_1646)), ((V)(f_1643)))).V)));
} else {
if (GtN(GetLen(pts_1645), 1D)) {
PushC(seg_1644, ref _mc1630[142], pts_1645);
}
pts_1645 = Arr();
}
k2_1646++;
}
}
if (GtN(GetLen(pts_1645), 1D)) {
PushC(seg_1644, ref _mc1630[143], pts_1645);
}
InvokeC(seg_1644, "forEach", ref _mc1630[145], Fn((V _arrowThis1655, int _argc1648, V P_1654, V _a1651, V _a1652, V _a1653, V[] _rest1649) => {
MC[] _mc1656 = _mc;
return ((V)(wl_1619.S("M").V(InvokeC(P_1654, "join", ref _mc1656[144], ((V)("L")))).Str));
}, 1, "", true));
j_1641++;
}
}
seam_1620 = Fn((V _arrowThis1664, int _argc1657, V k2_1663, V _a1660, V _a1661, V _a1662, V[] _rest1658) => {
MC[] _mc1670 = _mc;
JsStrBuf s_1665 = null;
V pts_1666 = default;
s_1665 = JsStrBuf.Local("");
pts_1666 = Arr();
{
double j_1667 = 0;
j_1667 = 0D;
while (true) {
if (!((j_1667 <= 56D))) break;
double f_1669 = 0;
f_1669 = (((j_1667 / 56D) * 2D) * PI_25);
if (GtN(Call(vis_1618, V.Undef, k2_1663, ((V)(f_1669))), 0.004)) {
PushC(pts_1666, ref _mc1670[146], Call(P2_47, V.Undef, InvokeSpread(c_1608, "p", new ArrBuilder().Spread(Call(bbAt_61, V.Undef, k2_1663, ((V)(f_1669)))).V)));
} else {
if (GtN(GetLen(pts_1666), 1D)) {
s_1665.S("M").V(InvokeC(pts_1666, "join", ref _mc1670[147], ((V)("L"))));
}
pts_1666 = Arr();
}
j_1667++;
}
}
if (GtN(GetLen(pts_1666), 1D)) {
s_1665.S("M").V(InvokeC(pts_1666, "join", ref _mc1670[148], ((V)("L"))));
}
return ((V)(s_1665.Str));
return default;
}, 1, "", true);
sm_1621 = Call(seam_1620, V.Undef, ((V)(2D)));
dn_1622 = InvokeC(c_1608, "p", ref _mc1630[149], ((V)(0D)), ((V)(26.4)), ((V)(14D)));
dr_1623 = (20D * ToNum(k_1617));
crease_1624 = InvokeC(InvokeC(Arr(Arr(((V)((-15D))), ((V)(24D)), ((V)(26D)), ((V)((-24D))), ((V)(16D)), ((V)(32D))), Arr(((V)(13D)), ((V)(24.5)), ((V)(27D)), ((V)(22D)), ((V)(17D)), ((V)(33D))), Arr(((V)((-26D))), ((V)(26.5)), ((V)(6D)), ((V)((-34D))), ((V)(20D)), ((V)(14D))), Arr(((V)(26D)), ((V)(27D)), ((V)(7D)), ((V)(34D)), ((V)(20.5)), ((V)(15D)))), "map", ref _mc1630[153], Fn((V _arrowThis1690, int _argc1671, V _a1673, V _a1674, V _a1675, V _a1676, V[] _rest1672) => {
MC[] _mc1694 = _mc;
V a_1691 = default;
V b_1692 = default;
V m_1693 = default;
V x0_1679 = default;
V y0_1681 = default;
V z0_1683 = default;
V x1_1685 = default;
V y1_1687 = default;
V z1_1689 = default;
{ V _t1677 = ListOf(_a1673);
{ V _t1678 = GetIdx(_t1677, 0D);
x0_1679 = _t1678; }
{ V _t1680 = GetIdx(_t1677, 1D);
y0_1681 = _t1680; }
{ V _t1682 = GetIdx(_t1677, 2D);
z0_1683 = _t1682; }
{ V _t1684 = GetIdx(_t1677, 3D);
x1_1685 = _t1684; }
{ V _t1686 = GetIdx(_t1677, 4D);
y1_1687 = _t1686; }
{ V _t1688 = GetIdx(_t1677, 5D);
z1_1689 = _t1688; }
}
a_1691 = InvokeC(c_1608, "p", ref _mc1694[150], x0_1679, y0_1681, z0_1683);
b_1692 = InvokeC(c_1608, "p", ref _mc1694[151], x1_1685, y1_1687, z1_1689);
m_1693 = InvokeC(c_1608, "p", ref _mc1694[152], ((V)(((ToNum(Add(x0_1679, x1_1685)) / 2D) + (LtN(x0_1679, 0D) ? (-2D) : 2D)))), ((V)(((ToNum(Add(y0_1681, y1_1687)) / 2D) + 1.5))), ((V)((ToNum(Add(z0_1683, z1_1689)) / 2D))));
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_47, V.Undef, a_1691)).S("Q").V(Call(P2_47, V.Undef, m_1693)).S(" ").V(Call(P2_47, V.Undef, b_1692)).End()));
return default;
}, 1, "", true)), "join", ref _mc1630[154], ((V)("")));
rim_1625 = Call(Fn((V _arrowThis1701, int _argc1695, V _a1697, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
MC[] _mc1705 = _mc;
V a_1702 = default;
V m_1703 = default;
V b_1704 = default;
a_1702 = InvokeC(c_1608, "p", ref _mc1705[155], ((V)((-22D))), ((V)(29.6)), ((V)(1D)));
m_1703 = InvokeC(c_1608, "p", ref _mc1705[156], ((V)(0D)), ((V)(32.6)), ((V)((-6D))));
b_1704 = InvokeC(c_1608, "p", ref _mc1705[157], ((V)(22D)), ((V)(29.6)), ((V)(1D)));
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_47, V.Undef, a_1702)).S("Q").V(Call(P2_47, V.Undef, m_1703)).S(" ").V(Call(P2_47, V.Undef, b_1704)).End()));
return default;
}, 0, "", true), V.Undef);
fold_1626 = Call(Fn((V _arrowThis1712, int _argc1706, V _a1708, V _a1709, V _a1710, V _a1711, V[] _rest1707) => {
MC[] _mc1716 = _mc;
V a_1713 = default;
V m_1714 = default;
V b_1715 = default;
a_1713 = InvokeC(c_1608, "p", ref _mc1716[158], ((V)((-21D))), ((V)(27.6)), ((V)(3D)));
m_1714 = InvokeC(c_1608, "p", ref _mc1716[159], ((V)(0D)), ((V)(29.4)), ((V)((-2D))));
b_1715 = InvokeC(c_1608, "p", ref _mc1716[160], ((V)(21D)), ((V)(27.6)), ((V)(3D)));
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_47, V.Undef, a_1713)).S("Q").V(Call(P2_47, V.Undef, m_1714)).S(" ").V(Call(P2_47, V.Undef, b_1715)).End()));
return default;
}, 0, "", true), V.Undef);
lip_1627 = Call(Fn((V _arrowThis1723, int _argc1717, V _a1719, V _a1720, V _a1721, V _a1722, V[] _rest1718) => {
MC[] _mc1727 = _mc;
V a_1724 = default;
V m_1725 = default;
V b_1726 = default;
a_1724 = InvokeC(c_1608, "p", ref _mc1727[161], ((V)((-24D))), ((V)(24.4)), ((V)(24D)));
m_1725 = InvokeC(c_1608, "p", ref _mc1727[162], ((V)(0D)), ((V)(25.6)), ((V)(36D)));
b_1726 = InvokeC(c_1608, "p", ref _mc1727[163], ((V)(24D)), ((V)(24.4)), ((V)(24D)));
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_47, V.Undef, a_1724)).S("Q").V(Call(P2_47, V.Undef, m_1725)).S(" ").V(Call(P2_47, V.Undef, b_1726)).End()));
return default;
}, 0, "", true), V.Undef);
return Lit(ref _sh[148], _ln[148], ((V)(JsStrBuf.Begin().S("<defs><radialGradient id=\"b16dn\" cx=\"50%\" cy=\"44%\" r=\"50%\"><stop offset=\"0\" stop-color=\"").V(DK_1611).S("\" stop-opacity=\"0.6\"/><stop offset=\"0.6\" stop-color=\"").V(DK_1611).S("\" stop-opacity=\"0.22\"/><stop offset=\"1\" stop-color=\"").V(DK_1611).S("\" stop-opacity=\"0\"/></radialGradient></defs>").S("<path d=\"").S(wl_1619.Str).S("\" fill=\"none\" stroke=\"").V(DK_1611).S("\" stroke-opacity=\"0.11\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(k_1617)))))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(dn_1622, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(dn_1622, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(dr_1623)))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((dr_1623 * 0.56))))).S("\" fill=\"url(#b16dn)\"/>").S("<path d=\"").V(fold_1626).S("\" fill=\"none\" stroke=\"").V(DK_1611).S("\" stroke-opacity=\"0.45\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.3 * ToNum(k_1617)))))).S("\" stroke-linecap=\"round\"/><path d=\"").V(rim_1625).S("\" fill=\"none\" stroke=\"").V(LT_1612).S("\" stroke-opacity=\"0.7\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(k_1617)))))).S("\" stroke-linecap=\"round\"/><path d=\"").V(lip_1627).S("\" fill=\"none\" stroke=\"").V(LT_1612).S("\" stroke-opacity=\"0.5\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(k_1617)))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(crease_1624).S("\" fill=\"none\" stroke=\"").V(DK_1611).S("\" stroke-opacity=\"0.32\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(k_1617)))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(sm_1621).S("\" fill=\"none\" stroke=\"").V(DK_1611).S("\" stroke-opacity=\"0.45\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(k_1617)))))).S("\" stroke-linecap=\"round\"/><path d=\"").V(sm_1621).S("\" fill=\"none\" stroke=\"").V(LT_1612).S("\" stroke-opacity=\"0.6\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.35 * ToNum(k_1617)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((1.1 * ToNum(k_1617)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.1 * ToNum(k_1617)))))).S("\" transform=\"translate(0 ").V(Call(f1_23, V.Undef, ((V)(((-0.9) * ToNum(k_1617)))))).S(")\"/>").End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic68[75]);
SetC(N_24, "barrel16", Fn((V _arrowThis1735, int _argc1728, V S_1734, V _a1731, V _a1732, V _a1733, V[] _rest1729) => {
V BR_1736 = default;
double R_1737 = 0;
double NC_1738 = 0;
double a0_1739 = 0;
double a1_1740 = 0;
double rc_1741 = 0;
double dA_1742 = 0;
BR_1736 = ((V)("#d4a548"));
R_1737 = 26D;
NC_1738 = 13D;
a0_1739 = (PI_25 * 0.8);
a1_1740 = (PI_25 * 2.2);
rc_1741 = (R_1737 - 4.8);
dA_1742 = ((a1_1740 - a0_1739) / (NC_1738 - 1D));
return Lit(ref _sh[158], _ln[158], ((V)(60D)), ((V)(60D)), ((V)("sit")), Arr(Lit(ref _sh[150], _ln[150], ((V)(0D)), ((V)(5D)), ((V)(34D)))), Fn((V _arrowThis1750, int _argc1743, V P_1749, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
MC[] _mc1756 = _mc;
IC[] _ic1755 = _ic;
V o_1751 = default;
V V_1752 = default;
V VL_1753 = default;
V VD_1754 = default;
o_1751 = Arr();
V_1752 = GetC(P_1749, "a", ref _ic1755[76]);
VL_1753 = GetC(P_1749, "aL", ref _ic1755[77]);
VD_1754 = GetC(P_1749, "aD", ref _ic1755[78]);
InvokeC(o_1751, "push", ref _mc1756[164], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(2.4)), BR_1736, Call(M__31, V.Undef, Lit(ref _sh[151], _ln[151], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.5)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.4)), ((V)(0.8)), ((V)(0.9))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(4.2)), ((V)(7.4)), BR_1736, Call(M__31, V.Undef, Lit(ref _sh[152], _ln[152], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.5))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(7.4)), ((V)(0D)), ((V)(0.85))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(9.6)), ((V)(0D)), ((V)(19D)), ((V)(1.4)), BR_1736, Call(M__31, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(26D))))));
PushC(o_1751, ref _mc1756[165], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(0D)), ((V)(R_1737)), ((V)(15D)), VD_1754, Call(F__32, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(30D)), Arr(Arr(((V)(0D)), ((V)(1.6)), ((V)(0.93))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(13D)), ((V)(0D)), ((V)(1D))), Arr(((V)(15D)), ((V)(0.5)), ((V)(0.99))))))));
Call(rep_28, V.Undef, ((V)(NC_1738)), Fn((V _arrowThis1764, int _argc1757, V i_1763, V _a1760, V _a1761, V _a1762, V[] _rest1758) => {
MC[] _mc1770 = _mc;
double t_1765 = 0;
double d_1766 = 0;
double top_1767 = 0;
double h_1768 = 0;
V end_1769 = default;
t_1765 = (a0_1739 + (ToNum(i_1763) * dA_1742));
d_1766 = (System.Math.Abs((t_1765 - (PI_25 * 1.5))) / (PI_25 * 0.7));
top_1767 = (39D + (16D * (0.5 + (0.5 * FdLibm.Cos((PI_25 * Min(1D, d_1766)))))));
h_1768 = (top_1767 - 24D);
end_1769 = ((SEqN(i_1763, 0D) || SEqN(i_1763, (NC_1738 - 1D))) ? V.True : V.False);
PushC(o_1751, ref _mc1770[166], Call(cyl_13, V.Undef, ((V)((FdLibm.Cos(t_1765) * rc_1741))), ((V)(24D)), ((V)((FdLibm.Sin(t_1765) * rc_1741))), ((V)(((rc_1741 * dA_1742) * 0.62))), ((V)(h_1768)), (Truthy(end_1769) ? VL_1753 : V_1752), Call(F__32, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(5D)), ((V)((t_1765 + (PI_25 / 2D)))), ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((h_1768 - 3.6))), ((V)(0D)), ((V)(1D))), Arr(((V)((h_1768 - 1.6))), ((V)(0.6)), ((V)(0.86))), Arr(((V)((h_1768 - 0.5))), ((V)(1.2)), ((V)(0.62))), Arr(((V)(h_1768)), ((V)(1.6)), ((V)(0.34))))))));
return default;
}, 1, "", true));
InvokeC(o_1751, "push", ref _mc1756[167], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24.6)), ((V)(4D)), ((V)(16.6)), ((V)(9.6)), VL_1753, Call(F__32, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(26D)), ((V)(18.6)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5.4)), ((V)(0D)), ((V)(1.02))), Arr(((V)(8D)), ((V)(2D)), ((V)(0.95))), Arr(((V)(9.6)), ((V)(5D)), ((V)(0.8))))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(33.9)), ((V)(4D)), ((V)(1.4)), VD_1754, Lit(ref _sh[157], _ln[157], ((V)(3D)), ((V)(8D)), ((V)(0.5)), ((V)(1D)), ((V)(0D)))));
return o_1751;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic68[79]);
SetC(N_24, "eames16", Fn((V _arrowThis1778, int _argc1771, V S_1777, V _a1774, V _a1775, V _a1776, V[] _rest1772) => {
V RW_1779 = default;
V LEA_1780 = default;
V LL_1781 = default;
V AL_1782 = default;
V BT_1783 = default;
V star_1784 = default;
RW_1779 = ((V)("#5e2f1d"));
LEA_1780 = ((V)("#2a2628"));
LL_1781 = ((V)("#3a3538"));
AL_1782 = ((V)("#c9ced3"));
BT_1783 = ((V)("#141214"));
star_1784 = Fn((V _arrowThis1797, int _argc1785, V cx_1791, V cz_1792, V r_1793, V nL_1794, V[] _rest1786) => {
V @out_1798 = default;
V y_1795 = default;
V ph_1796 = default;
y_1795 = (_argc1785 > 4 ? _rest1786[0] : V.Undef);
ph_1796 = (_argc1785 > 5 ? _rest1786[1] : V.Undef);
@out_1798 = Arr();
Call(rep_28, V.Undef, nL_1794, Fn((V _arrowThis1806, int _argc1799, V i_1805, V _a1802, V _a1803, V _a1804, V[] _rest1800) => {
MC[] _mc1809 = _mc;
V t_1807 = default;
Tup e_1808 = default;
t_1807 = Add(ph_1796, ((V)((((ToNum(i_1805) * 2D) * PI_25) / ToNum(nL_1794)))));
e_1808 = new Tup(Add(cx_1791, ((V)((FdLibm.Cos(ToNum(t_1807)) * ToNum(r_1793))))), y_1795, Add(cz_1792, ((V)((FdLibm.Sin(ToNum(t_1807)) * ToNum(r_1793))))));
InvokeC(@out_1798, "push", ref _mc1809[168], Call(rod_44, V.Undef, Arr(cx_1791, Add(y_1795, ((V)(3D))), cz_1792), Arr(e_1808.Get(0), Add(y_1795, ((V)(1.2))), e_1808.Get(2)), ((V)(1.6)), LEA_1780, Call(M__31, V.Undef, Lit(ref _sh[159], _ln[159], ((V)(8D))))), Call(ball_14, V.Undef, e_1808.Get(0), ((V)(0D)), e_1808.Get(2), ((V)(2D)), AL_1782, Call(M__31, V.Undef, Lit(ref _sh[160], _ln[160], ((V)(3D)), ((V)(8D)), ((V)(0.7))))));
return default;
}, 1, "", true));
return @out_1798;
return default;
}, 6, "", true);
return Lit(ref _sh[175], _ln[175], ((V)(70D)), ((V)(104D)), ((V)("sit")), Arr(Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)((-8D))), ((V)(32D)))), Fn((V _arrowThis1816, int _argc1810, V _a1812, V _a1813, V _a1814, V _a1815, V[] _rest1811) => {
MC[] _mc1832 = _mc;
V o_1817 = default;
double cz_1818 = 0;
double oz_1819 = 0;
V seat_1820 = default;
double bz_1821 = 0;
V back_1822 = default;
o_1817 = Arr();
cz_1818 = (-10D);
oz_1819 = 34D;
InvokeC(Call(star_1784, V.Undef, ((V)(0D)), ((V)(cz_1818)), ((V)(22D)), ((V)(5D)), ((V)(1D)), ((V)((PI_25 / 10D)))), "forEach", ref _mc1832[170], Fn((V _arrowThis1830, int _argc1823, V s_1829, V _a1826, V _a1827, V _a1828, V[] _rest1824) => {
MC[] _mc1831 = _mc;
return PushC(o_1817, ref _mc1831[169], s_1829);
}, 1, "", true));
PushC(o_1817, ref _mc1832[171], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(cz_1818)), ((V)(3.2)), ((V)(13D)), AL_1782, Call(M__31, V.Undef, Lit(ref _sh[162], _ln[162], ((V)(12D))))));
seat_1820 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(17D)), ((V)((cz_1818 + 2D))), ((V)(42D)), ((V)(4D)), ((V)(40D)), RW_1779, Call(W__30, V.Undef, Lit(ref _sh[163], _ln[163], ((V)(10D)), ((V)(1.6))))), Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(20.6)), ((V)((cz_1818 + 3D))), ((V)(39D)), ((V)(10D)), ((V)(36D)), LEA_1780, Call(L__33, V.Undef)));
InvokeC(Arr(((V)((-9D))), ((V)(9D))), "forEach", ref _mc1832[173], Fn((V _arrowThis1840, int _argc1833, V x_1839, V _a1836, V _a1837, V _a1838, V[] _rest1834) => {
MC[] _mc1841 = _mc;
return PushC(seat_1820, ref _mc1841[172], Call(ball_14, V.Undef, x_1839, ((V)(30.2)), ((V)((cz_1818 + 2D))), ((V)(1.1)), BT_1783, Lit(ref _sh[164], _ln[164], ((V)(3D)), ((V)(6D)), ((V)(0.4)), ((V)(1D)))));
}, 1, "", true));
InvokeC(Call(tiltAll_41, V.Undef, seat_1820, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.07))), Arr(((V)(0D)), ((V)(17D)), ((V)((cz_1818 + 2D))))), "forEach", ref _mc1832[175], Fn((V _arrowThis1849, int _argc1842, V s_1848, V _a1845, V _a1846, V _a1847, V[] _rest1843) => {
MC[] _mc1850 = _mc;
return PushC(o_1817, ref _mc1850[174], s_1848);
}, 1, "", true));
bz_1821 = (cz_1818 - 18D);
back_1822 = Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(bz_1821)), ((V)(42D)), ((V)(30D)), ((V)(4D)), RW_1779, Call(W__30, V.Undef, Lit(ref _sh[165], _ln[165], ((V)(12D))))), Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)(25D)), ((V)((bz_1821 + 5D))), ((V)(39D)), ((V)(28D)), ((V)(8D)), LEA_1780, Call(L__33, V.Undef)), Call(slab_15, V.Undef, ((V)(0D)), ((V)(56D)), ((V)(bz_1821)), ((V)(38D)), ((V)(17D)), ((V)(4D)), RW_1779, Call(W__30, V.Undef, Lit(ref _sh[166], _ln[166], ((V)(8D))))), Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)(57D)), ((V)((bz_1821 + 5D))), ((V)(35D)), ((V)(15D)), ((V)(7D)), LL_1781, Call(L__33, V.Undef)));
InvokeC(Arr(Arr(((V)((-9D))), ((V)(37D))), Arr(((V)(9D)), ((V)(37D))), Arr(((V)(0D)), ((V)(65D)))), "forEach", ref _mc1832[177], Fn((V _arrowThis1862, int _argc1851, V _a1853, V _a1854, V _a1855, V _a1856, V[] _rest1852) => {
MC[] _mc1863 = _mc;
V x_1859 = default;
V y_1861 = default;
{ V _t1857 = ListOf(_a1853);
{ V _t1858 = GetIdx(_t1857, 0D);
x_1859 = _t1858; }
{ V _t1860 = GetIdx(_t1857, 1D);
y_1861 = _t1860; }
}
return PushC(back_1822, ref _mc1863[176], Call(ball_14, V.Undef, x_1859, y_1861, ((V)((bz_1821 + 9.2))), ((V)(1.1)), BT_1783, Lit(ref _sh[167], _ln[167], ((V)(3D)), ((V)(6D)), ((V)(0.4)), ((V)(1D)))));
}, 1, "", true));
PushC(back_1822, ref _mc1832[178], Call(rod_44, V.Undef, Arr(((V)(0D)), ((V)(52D)), ((V)((bz_1821 - 2.2)))), Arr(((V)(0D)), ((V)(60D)), ((V)((bz_1821 - 2.2)))), ((V)(1.6)), ((V)("#3a3a3e")), Call(M__31, V.Undef, Lit(ref _sh[168], _ln[168], ((V)(6D))))));
InvokeC(Call(tiltAll_41, V.Undef, back_1822, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((-0.34))), Arr(((V)(0D)), ((V)(24D)), ((V)(bz_1821)))), "forEach", ref _mc1832[180], Fn((V _arrowThis1871, int _argc1864, V s_1870, V _a1867, V _a1868, V _a1869, V[] _rest1865) => {
MC[] _mc1872 = _mc;
return PushC(o_1817, ref _mc1872[179], s_1870);
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1832[182], Fn((V _arrowThis1880, int _argc1873, V sg_1879, V _a1876, V _a1877, V _a1878, V[] _rest1874) => {
MC[] _mc1882 = _mc;
double x_1881 = 0;
x_1881 = (ToNum(sg_1879) * 22.5);
InvokeC(o_1817, "push", ref _mc1882[181], Call(rod_44, V.Undef, Arr(((V)(x_1881)), ((V)(21D)), ((V)((cz_1818 + 10D)))), Arr(((V)(x_1881)), ((V)(33D)), ((V)((cz_1818 + 6D)))), ((V)(1D)), AL_1782, Call(M__31, V.Undef, Lit(ref _sh[169], _ln[169], ((V)(6D))))), Call(rod_44, V.Undef, Arr(((V)(x_1881)), ((V)(21D)), ((V)((cz_1818 - 14D)))), Arr(((V)(x_1881)), ((V)(33D)), ((V)((cz_1818 - 16D)))), ((V)(1D)), AL_1782, Call(M__31, V.Undef, Lit(ref _sh[170], _ln[170], ((V)(6D))))), Call(box_12, V.Undef, ((V)(x_1881)), ((V)(33D)), ((V)((cz_1818 - 4D))), ((V)(6D)), ((V)(3.2)), ((V)(30D)), LEA_1780, Call(L__33, V.Undef, Lit(ref _sh[171], _ln[171], ((V)(2.5)), ((V)(1D))))));
return default;
}, 1, "", true));
InvokeC(Call(star_1784, V.Undef, ((V)(0D)), ((V)(oz_1819)), ((V)(15D)), ((V)(4D)), ((V)(1D)), ((V)((PI_25 / 4D)))), "forEach", ref _mc1832[184], Fn((V _arrowThis1890, int _argc1883, V s_1889, V _a1886, V _a1887, V _a1888, V[] _rest1884) => {
MC[] _mc1891 = _mc;
return PushC(o_1817, ref _mc1891[183], s_1889);
}, 1, "", true));
PushC(o_1817, ref _mc1832[185], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(oz_1819)), ((V)(2.8)), ((V)(8D)), AL_1782, Call(M__31, V.Undef, Lit(ref _sh[172], _ln[172], ((V)(12D))))));
InvokeC(Call(tiltAll_41, V.Undef, Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(oz_1819)), ((V)(36D)), ((V)(3.6)), ((V)(30D)), RW_1779, Call(W__30, V.Undef, Lit(ref _sh[173], _ln[173], ((V)(9D)), ((V)(1.4))))), Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(15.4)), ((V)(oz_1819)), ((V)(34D)), ((V)(8D)), ((V)(27D)), LEA_1780, Call(L__33, V.Undef)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(23.2)), ((V)(oz_1819)), ((V)(1.1)), BT_1783, Lit(ref _sh[174], _ln[174], ((V)(3D)), ((V)(6D)), ((V)(0.4)), ((V)(1D))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.08)), Arr(((V)(0D)), ((V)(12D)), ((V)(oz_1819)))), "forEach", ref _mc1832[187], Fn((V _arrowThis1899, int _argc1892, V s_1898, V _a1895, V _a1896, V _a1897, V[] _rest1893) => {
MC[] _mc1900 = _mc;
return PushC(o_1817, ref _mc1900[186], s_1898);
}, 1, "", true));
return o_1817;
return default;
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic68[80]);
SetC(N_24, "hover16", Fn((V _arrowThis1908, int _argc1901, V S_1907, V _a1904, V _a1905, V _a1906, V[] _rest1902) => {
double by_1909 = 0;
double zc_1910 = 0;
V SH_1911 = default;
V E0_1912 = default;
by_1909 = 16D;
zc_1910 = (-4D);
SH_1911 = ((V)("#f4f6fa"));
E0_1912 = Lit(ref _sh[176], _ln[176], ((V)(0.78)), ((V)(0.6)), ((V)(0.86)));
return Lit(ref _sh[184], _ln[184], ((V)(76D)), ((V)(74D)), ((V)("sit")), Arr(Lit(ref _sh[177], _ln[177], ((V)(0D)), ((V)(8D)), ((V)((by_1909 + 16D))))), Call(bobA_49, V.Undef, ((V)(4D)), ((V)(3.2))), Arr(((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0D))), Fn((V _arrowThis1920, int _argc1913, V P_1919, V _a1916, V _a1917, V _a1918, V[] _rest1914) => {
MC[] _mc1937 = _mc;
IC[] _ic1927 = _ic;
V o_1921 = default;
V IN_1922 = default;
V IL_1923 = default;
V ID_1924 = default;
V E_1925 = default;
V cz_1926 = default;
o_1921 = Arr();
IN_1922 = GetC(P_1919, "a", ref _ic1927[81]);
IL_1923 = GetC(P_1919, "aL", ref _ic1927[82]);
ID_1924 = Call(shade_21, V.Undef, GetC(P_1919, "aD", ref _ic1927[83]), ((V)(0.8)));
E_1925 = Call(egg_58, V.Undef, ((V)(0D)), ((V)((by_1909 - 8D))), ((V)(zc_1910)), ((V)(33D)), ((V)(44D)), ((V)(31D)), SH_1911, ID_1924, E0_1912);
cz_1926 = GetC(E_1925, "fz", ref _ic1927[84]);
InvokeC(InvokeC(GetC(E_1925, "shell", ref _ic1927[86]), "concat", ref _mc1937[189], GetC(E_1925, "part", ref _ic1927[85])), "forEach", ref _mc1937[190], Fn((V _arrowThis1935, int _argc1928, V s_1934, V _a1931, V _a1932, V _a1933, V[] _rest1929) => {
MC[] _mc1936 = _mc;
return PushC(o_1921, ref _mc1936[188], s_1934);
}, 1, "", true));
InvokeC(o_1921, "push", ref _mc1937[191], Call(cyl_13, V.Undef, ((V)(0D)), ((V)((by_1909 - 9.2))), ((V)(zc_1910)), ((V)(12D)), ((V)(1.2)), ((V)("#8ff6ff")), Call(em_29, V.Undef, Lit(ref _sh[178], _ln[178], ((V)(18D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)((by_1909 - 2D))), ((V)(zc_1910)), ((V)(33.4)), ((V)(31.4)), ((V)(1D)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_25))), ((V)("#7ff0ff")), Call(em_29, V.Undef, Lit(ref _sh[179], _ln[179], ((V)(28D))))));
InvokeC(Call(partOf_59, V.Undef, Arr(Call(pillowY_19, V.Undef, ((V)(0D)), ((V)((by_1909 + 2D))), ((V)((ToNum(cz_1926) - 3D))), ((V)(42D)), ((V)(12D)), ((V)(22D)), IL_1923, Call(L__33, V.Undef)), Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)((by_1909 + 12D))), ((V)((ToNum(cz_1926) - 6D))), ((V)(40D)), ((V)(38D)), ((V)(8D)), IN_1922, Call(L__33, V.Undef)), Call(pillowZ_20, V.Undef, ((V)(0D)), ((V)((by_1909 + 46D))), ((V)((ToNum(cz_1926) - 7D))), ((V)(26D)), ((V)(11D)), ((V)(7D)), IL_1923, Call(L__33, V.Undef)), Call(box_12, V.Undef, ((V)(25D)), ((V)((by_1909 + 12D))), ((V)((ToNum(cz_1926) - 6D))), ((V)(6D)), ((V)(5D)), ((V)(18D)), Call(shade_21, V.Undef, IN_1922, ((V)(0.85))), Call(L__33, V.Undef, Lit(ref _sh[180], _ln[180], ((V)(2.4)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(25D)), ((V)((by_1909 + 17D))), ((V)((ToNum(cz_1926) - 1D))), ((V)(4.4)), ((V)(0.6)), ((V)(6D)), ((V)("#1a1d2a")), Lit(ref _sh[181], _ln[181], ((V)(1D)))), Call(ball_14, V.Undef, ((V)(25D)), ((V)((by_1909 + 17.6))), ((V)((ToNum(cz_1926) - 1D))), ((V)(1D)), ((V)("#7ff0ff")), Call(em_29, V.Undef, Lit(ref _sh[182], _ln[182], ((V)(2D)), ((V)(6D))))))), "forEach", ref _mc1937[193], Fn((V _arrowThis1945, int _argc1938, V s_1944, V _a1941, V _a1942, V _a1943, V[] _rest1939) => {
MC[] _mc1946 = _mc;
return PushC(o_1921, ref _mc1946[192], s_1944);
}, 1, "", true));
return o_1921;
return default;
}, 1, "build", true), Fn((V _arrowThis1954, int _argc1947, V c_1953, V _a1950, V _a1951, V _a1952, V[] _rest1948) => {
MC[] _mc1992 = _mc;
double cz_1955 = 0;
V node_1956 = default;
JsStrBuf f_1957 = null;
V u_1958 = default;
cz_1955 = ((zc_1910 + (31D * 0.58)) + (31D * 0.4));
node_1956 = Fn((V _arrowThis1968, int _argc1959, V x_1965, V y_1966, V i_1967, V _a1964, V[] _rest1960) => {
MC[] _mc1971 = _mc;
IC[] _ic1972 = _ic;
V q_1969 = default;
double r_1970 = 0;
q_1969 = InvokeC(c_1953, "p", ref _mc1971[194], x_1965, y_1966, ((V)((cz_1955 - 1.6))));
r_1970 = (1.5 * ToNum(GetC(c_1953, "k", ref _ic1972[87])));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(q_1969, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_1969, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((r_1970 * 2.4))))).S("\" fill=\"#7ff0ff\" opacity=\"0\">").V(Call(an_48, V.Undef, ((V)("opacity")), ((V)("0;0.5;0")), ((V)(1.6)), ((V)(((-ToNum(i_1967)) * 0.27))))).S("</circle><circle cx=\"").V(Call(f1_23, V.Undef, GetI(q_1969, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_1969, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(r_1970)))).S("\" fill=\"#dffcff\" stroke=\"#3fc8d8\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.3 * ToNum(GetC(c_1953, "k", ref _ic1972[88]))))))).S("\">").V(Call(an_48, V.Undef, ((V)("opacity")), ((V)("0.45;1;0.45")), ((V)(1.6)), ((V)(((-ToNum(i_1967)) * 0.27))))).S("</circle>").End()));
return default;
}, 3, "", true);
f_1957 = new JsStrBuf("");
InvokeC(Arr(((V)((by_1909 + 24D))), ((V)((by_1909 + 34D))), ((V)((by_1909 + 44D)))), "forEach", ref _mc1992[196], Fn((V _arrowThis1981, int _argc1973, V y_1979, V j_1980, V _a1977, V _a1978, V[] _rest1974) => {
MC[] _mc1991 = _mc;
return InvokeC(Arr(((V)((-8D))), ((V)(8D))), "forEach", ref _mc1991[195], Fn((V _arrowThis1990, int _argc1982, V x_1988, V i_1989, V _a1986, V _a1987, V[] _rest1983) => {
return ((V)(f_1957.V(Call(node_1956, V.Undef, x_1988, y_1979, Add(((V)((ToNum(j_1980) * 2D))), i_1989))).Str));
}, 2, "", true));
}, 2, "", true));
u_1958 = ((V)(JsStrBuf.Begin().S("<defs><radialGradient id=\"p16hc\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.85\"/><stop offset=\"0.55\" stop-color=\"#5fd8ff\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#5fd8ff\" stop-opacity=\"0\"/></radialGradient></defs>").V(Call(fxEll_50, V.Undef, c_1953, ((V)(0D)), ((V)(0D)), ((V)(zc_1910)), ((V)(32D)), ((V)("url(#p16hc)")), Call(an_48, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(3.2))))).V(InvokeC(Call(rep_28, V.Undef, ((V)(2D)), Fn((V _arrowThis2000, int _argc1993, V i_1999, V _a1996, V _a1997, V _a1998, V[] _rest1994) => {
IC[] _ic2001 = _ic;
return Call(fxEll_50, V.Undef, c_1953, ((V)(0D)), ((V)(0D)), ((V)(zc_1910)), ((V)(16D)), ((V)(JsStrBuf.Begin().S("none\" stroke=\"#8ff6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * ToNum(GetC(c_1953, "k", ref _ic2001[89]))))))).S("\" stroke-opacity=\"0.8").End())), Add(Add(Call(an_48, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((8D * ToNum(GetC(c_1953, "k", ref _ic2001[90]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((32D * ToNum(GetC(c_1953, "k", ref _ic2001[91]))))))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1999)) * 1.2)))), Call(an_48, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((8D * ToNum(GetC(c_1953, "k", ref _ic2001[92]))) * ToNum(GetC(X_9, "SA", ref _ic2001[93]))))))).S(";").V(Call(f1_23, V.Undef, ((V)(((32D * ToNum(GetC(c_1953, "k", ref _ic2001[94]))) * ToNum(GetC(X_9, "SA", ref _ic2001[95]))))))).End())), ((V)(2.4)), ((V)(((-ToNum(i_1999)) * 1.2))))), Call(an_48, V.Undef, ((V)("stroke-opacity")), ((V)("0.9;0")), ((V)(2.4)), ((V)(((-ToNum(i_1999)) * 1.2))))));
}, 1, "", true)), "join", ref _mc1992[197], ((V)("")))).End()));
return Lit(ref _sh[183], _ln[183], ((V)(f_1957.Str)), u_1958);
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic68[96]);
SetC(N_24, "pnest16", Fn((V _arrowThis2009, int _argc2002, V S_2008, V _a2005, V _a2006, V _a2007, V[] _rest2003) => {
V WHT_2010 = default;
V RED_2011 = default;
V CB_2012 = default;
double hw_2013 = 0;
double hd_2014 = 0;
V wallZ_2015 = default;
V wallX_2016 = default;
WHT_2010 = ((V)("#fbf6ec"));
RED_2011 = ((V)("#d9363b"));
CB_2012 = ((V)("#d8b88a"));
hw_2013 = 24D;
hd_2014 = 21D;
wallZ_2015 = Fn((V _arrowThis2026, int _argc2017, V z_2023, V h_2024, V sg_2025, V _a2022, V[] _rest2018) => {
V L_2027 = default;
L_2027 = Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), z_2023, ((V)((2D * hw_2013))), h_2024, ((V)(2.4)), WHT_2010, Lit(ref _sh[185], _ln[185], ((V)(1.2)), ((V)("pl")))));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis2035, int _argc2028, V i_2034, V _a2031, V _a2032, V _a2033, V[] _rest2029) => {
MC[] _mc2036 = _mc;
return PushC(L_2027, ref _mc2036[198], Call(slab_15, V.Undef, ((V)((((-hw_2013) + 6D) + (ToNum(i_2034) * 12D)))), ((V)(0.4)), Add(z_2023, ((V)((ToNum(sg_2025) * 1.35)))), ((V)(6D)), ((V)((ToNum(h_2024) - 0.8))), ((V)(0.3)), RED_2011, Lit(ref _sh[186], _ln[186], ((V)(0.4)), ((V)("pl")), ((V)(1D)))));
}, 1, "", true));
return Call(tiltAll_41, V.Undef, L_2027, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)((ToNum(sg_2025) * 0.12))), Arr(((V)(0D)), ((V)(0D)), z_2023));
return default;
}, 3, "", true);
wallX_2016 = Fn((V _arrowThis2046, int _argc2037, V x_2043, V h_2044, V sg_2045, V _a2042, V[] _rest2038) => {
V L_2047 = default;
L_2047 = Arr(Call(box_12, V.Undef, x_2043, ((V)(0D)), ((V)(0D)), ((V)(2.4)), h_2044, ((V)((2D * hd_2014))), WHT_2010, Lit(ref _sh[187], _ln[187], ((V)(1.2)), ((V)("pl")))));
Call(rep_28, V.Undef, ((V)(4D)), Fn((V _arrowThis2055, int _argc2048, V i_2054, V _a2051, V _a2052, V _a2053, V[] _rest2049) => {
MC[] _mc2056 = _mc;
return PushC(L_2047, ref _mc2056[199], Call(box_12, V.Undef, Add(x_2043, ((V)((ToNum(sg_2045) * 1.35)))), ((V)(0.4)), ((V)((((-hd_2014) + 5D) + (ToNum(i_2054) * 10.6)))), ((V)(0.3)), ((V)((ToNum(h_2044) - 0.8))), ((V)(5.2)), RED_2011, Lit(ref _sh[188], _ln[188], ((V)(0.4)), ((V)("pl")), ((V)(1D)))));
}, 1, "", true));
return Call(tiltAll_41, V.Undef, L_2047, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(((-ToNum(sg_2045)) * 0.12))), Arr(x_2043, ((V)(0D)), ((V)(0D))));
return default;
}, 3, "", true);
return Lit(ref _sh[193], _ln[193], ((V)(64D)), ((V)(58D)), ((V)("sit")), Arr(Lit(ref _sh[189], _ln[189], ((V)(0D)), ((V)(2D)), ((V)(14D)))), Fn((V _arrowThis2063, int _argc2057, V _a2059, V _a2060, V _a2061, V _a2062, V[] _rest2058) => {
MC[] _mc2065 = _mc;
V o_2064 = default;
o_2064 = Arr();
PushC(o_2064, ref _mc2065[200], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((2D * hw_2013))), ((V)(2D)), ((V)((2D * hd_2014))), CB_2012, Lit(ref _sh[190], _ln[190], ((V)(1.5)), ((V)("pl")))));
InvokeC(InvokeC(Call(wallZ_2015, V.Undef, ((V)((-hd_2014))), ((V)(36D)), ((V)((-1D)))), "concat", ref _mc2065[202], Call(wallX_2016, V.Undef, ((V)((-hw_2013))), ((V)(28D)), ((V)((-1D)))), Call(wallX_2016, V.Undef, ((V)(hw_2013)), ((V)(28D)), ((V)(1D))), Call(wallZ_2015, V.Undef, ((V)(hd_2014)), ((V)(15D)), ((V)(1D)))), "forEach", ref _mc2065[203], Fn((V _arrowThis2073, int _argc2066, V s_2072, V _a2069, V _a2070, V _a2071, V[] _rest2067) => {
MC[] _mc2074 = _mc;
return PushC(o_2064, ref _mc2074[201], s_2072);
}, 1, "", true));
InvokeC(o_2064, "push", ref _mc2065[204], Call(pillowY_19, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(1D)), ((V)(((2D * hw_2013) - 6D))), ((V)(11D)), ((V)(((2D * hd_2014) - 6D))), ((V)("#fff3dc")), Call(F__32, V.Undef)), Call(ball_14, V.Undef, ((V)((-8D))), ((V)(12.5)), ((V)((-6D))), ((V)(6D)), ((V)("#ffe9c4")), Call(F__32, V.Undef, Lit(ref _sh[191], _ln[191], ((V)(0.45)), ((V)(4D)), ((V)(12D)), ((V)(0D))))));
InvokeC(Arr(Arr(((V)((-16D))), ((V)(25D)), ((V)((-16D)))), Arr(((V)((-10D))), ((V)(22D)), ((V)((-17D)))), Arr(((V)(14D)), ((V)(24D)), ((V)((-16D)))), Arr(((V)(18D)), ((V)(15.5)), ((V)((-10D)))), Arr(((V)((-17D))), ((V)(15D)), ((V)((-9D)))), Arr(((V)(6D)), ((V)(13.6)), ((V)(10D)))), "forEach", ref _mc2065[207], Fn((V _arrowThis2089, int _argc2075, V _a2077, V i_2081, V _a2079, V _a2080, V[] _rest2076) => {
MC[] _mc2099 = _mc;
V x_2084 = default;
V y_2086 = default;
V z_2088 = default;
{ V _t2082 = ListOf(_a2077);
{ V _t2083 = GetIdx(_t2082, 0D);
x_2084 = _t2083; }
{ V _t2085 = GetIdx(_t2082, 1D);
y_2086 = _t2085; }
{ V _t2087 = GetIdx(_t2082, 2D);
z_2088 = _t2087; }
}
return InvokeC(Call(kern_54, V.Undef, x_2084, y_2086, z_2088, ((V)(2D)), i_2081), "forEach", ref _mc2099[206], Fn((V _arrowThis2097, int _argc2090, V s_2096, V _a2093, V _a2094, V _a2095, V[] _rest2091) => {
MC[] _mc2098 = _mc;
return PushC(o_2064, ref _mc2098[205], s_2096);
}, 1, "", true));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(0D)), ((V)(18D))), Arr(((V)(34D)), ((V)(0D)), ((V)(10D))), Arr(((V)((-30D))), ((V)(0D)), ((V)(22D)))), "forEach", ref _mc2065[210], Fn((V _arrowThis2114, int _argc2100, V _a2102, V i_2106, V _a2104, V _a2105, V[] _rest2101) => {
MC[] _mc2124 = _mc;
V x_2109 = default;
V y_2111 = default;
V z_2113 = default;
{ V _t2107 = ListOf(_a2102);
{ V _t2108 = GetIdx(_t2107, 0D);
x_2109 = _t2108; }
{ V _t2110 = GetIdx(_t2107, 1D);
y_2111 = _t2110; }
{ V _t2112 = GetIdx(_t2107, 2D);
z_2113 = _t2112; }
}
return InvokeC(Call(kern_54, V.Undef, x_2109, y_2111, z_2113, ((V)(1.8)), Add(i_2106, ((V)(2D)))), "forEach", ref _mc2124[209], Fn((V _arrowThis2122, int _argc2115, V s_2121, V _a2118, V _a2119, V _a2120, V[] _rest2116) => {
MC[] _mc2123 = _mc;
return PushC(o_2064, ref _mc2123[208], s_2121);
}, 1, "", true));
}, 2, "", true));
return o_2064;
return default;
}, 0, "build", true), Fn((V _arrowThis2132, int _argc2125, V c_2131, V _a2128, V _a2129, V _a2130, V[] _rest2126) => {
IC[] _ic2136 = _ic;
V O_2133 = default;
V Vd_2134 = default;
V M_2135 = default;
O_2133 = Call(Call(rotF_38, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.12))), V.Undef, Arr(((V)(0D)), ((V)(8.4)), ((V)(1.4))));
Vd_2134 = Call(Call(rotF_38, V.Undef, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)(0.12))), V.Undef, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
M_2135 = Call(frame_53, V.Undef, GetC(c_2131, "p", ref _ic2136[97]), Arr(GetI(O_2133, 0), GetI(O_2133, 1), Add(GetI(O_2133, 2), ((V)(hd_2014)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Vd_2134);
return Lit(ref _sh[192], _ln[192], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(M_2135).S("\"><rect x=\"-16\" y=\"-4.2\" width=\"32\" height=\"8.4\" rx=\"4.2\" fill=\"#ffd23f\" stroke=\"#b8202a\" stroke-width=\"0.7\"/><text x=\"0\" y=\"2.2\" text-anchor=\"middle\" ").V(FONT_51).S(" font-size=\"6\" fill=\"#c8202a\" letter-spacing=\"0.4\">POPCORN</text></g>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic68[98]);
COUCH_62 = Arr(Lit(ref _sh[194], _ln[194], ((V)("Sage")), ((V)("#9cbf8a"))), Lit(ref _sh[195], _ln[195], ((V)("Coral")), ((V)("#e98f74"))), Lit(ref _sh[196], _ln[196], ((V)("Denim")), ((V)("#6f8fc0"))), Lit(ref _sh[197], _ln[197], ((V)("Mustard")), ((V)("#e0b04c"))), Lit(ref _sh[198], _ln[198], ((V)("Lilac")), ((V)("#b39ad8"))));
POD_63 = Arr(Lit(ref _sh[199], _ln[199], ((V)("Teal")), ((V)("#3fc7c9"))), Lit(ref _sh[200], _ln[200], ((V)("Violet")), ((V)("#8a6ee0"))), Lit(ref _sh[201], _ln[201], ((V)("Hot pink")), ((V)("#ff6fae"))), Lit(ref _sh[202], _ln[202], ((V)("Midnight")), ((V)("#3a4466"))));
CORD_64 = Arr(Lit(ref _sh[203], _ln[203], ((V)("Mustard")), ((V)("#d99a35"))), Lit(ref _sh[204], _ln[204], ((V)("Rust")), ((V)("#c4643a"))), Lit(ref _sh[205], _ln[205], ((V)("Olive")), ((V)("#8a9a4a"))), Lit(ref _sh[206], _ln[206], ((V)("Plum")), ((V)("#8a4f7a"))));
VELC_65 = Arr(Lit(ref _sh[207], _ln[207], ((V)("Emerald")), ((V)("#2f7a5e"))), Lit(ref _sh[208], _ln[208], ((V)("Blush")), ((V)("#d98a8f"))), Lit(ref _sh[209], _ln[209], ((V)("Navy")), ((V)("#34477a"))), Lit(ref _sh[210], _ln[210], ((V)("Mustard")), ((V)("#d0a03c"))));
EGG_66 = Arr(Lit(ref _sh[211], _ln[211], ((V)("Ice")), ((V)("#7fd6e0"))), Lit(ref _sh[212], _ln[212], ((V)("Lavender")), ((V)("#b6a2f0"))), Lit(ref _sh[213], _ln[213], ((V)("Peach")), ((V)("#ffb38a"))), Lit(ref _sh[214], _ln[214], ((V)("Mint")), ((V)("#8ee6b4"))));
SetC(RD_8, "DEL16", New(GV("Set", ref _ic68[99]), Arr(((V)("MOV-027")), ((V)("MOV-039")), ((V)("MOV-059")), ((V)("MOV-079")), ((V)("MOV-099")), ((V)("LIV-034")), ((V)("LIV-074")), ((V)("LIV-094")))), ref _ic68[100]);
SetC(RD_8, "SET16", Lit(ref _sh[246], _ln[246], Lit(ref _sh[215], _ln[215], ((V)("Old Futon")), ((V)("futon16")), ((V)("A saggy blue futon on a pine slat frame: the mattress dips in the middle, a plaid patch covers a hole, a mustard blanket is crumpled on one end and an old striped pillow slumps on the other. Duct tape holds one leg together."))), Lit(ref _sh[216], _ln[216], ((V)("Comfy Couch")), ((V)("couch16")), COUCH_62, ((V)("A big puffy 3-seat couch on wooden legs: rolled arms, three fat seat cushions and three back cushions, two throw pillows, a striped knit throw folded over one arm and the TV remote on the other. Pick a colour."))), Lit(ref _sh[217], _ln[217], ((V)("Leather Loveseat")), ((V)("loveseat16")), ((V)("A cognac leather 2-seater with a tall rolled back and two thick diamond-tufted back cushions (pillowy diamonds with buttons in the dimples), plump seat cushions and padded arms with glowing cup holders. Sits on a black plinth with a warm light strip underneath."))), Lit(ref _sh[218], _ln[218], ((V)("Recliner Sofa")), ((V)("recliner16")), ((V)("Three caramel leather recliners in a row with consoles between them: cup holders with blue light rings, a cola and a tub of popcorn. The middle seat is reclined with its footrest out."))), Lit(ref _sh[219], _ln[219], ((V)("Zero-G Pods")), ((V)("pods16")), POD_63, ((V)("Floating")), ((V)("Three white egg pods floating over glowing hover pads, with cushy seats, a light line inside each shell and glowing drink pillars between them. Pick the cushion colour."))), Lit(ref _sh[220], _ln[220], ((V)("Royal Cinema Seats")), ((V)("royal16")), ((V)("Three crimson velvet cinema seats with tall arched channel-tufted backs framed in gold, padded arms on mahogany with gold medallions, on a mahogany step with little floor lights. Gold cup holders hold a soda and a gold tub of popcorn."))), Lit(ref _sh[221], _ln[221], ((V)("Camp Chair")), ((V)("camp16")), ((V)("A green folding camp chair on a black steel X frame, with canvas arms and a mesh cup holder holding a can of soda."))), Lit(ref _sh[222], _ln[222], ((V)("Beanbag")), ((V)("bean16")), CORD_64, ((V)("A big slouchy corduroy beanbag with a deep dent to sink into, a soft lump behind to lean on, a stitched seam round the bottom and a little tag. Pick a colour."))), Lit(ref _sh[223], _ln[223], ((V)("Velvet Swivel Chair")), ((V)("barrel16")), VELC_65, ((V)("A round velvet scallop chair: puffy channel tufts wrap round a deep button cushion, tall at the back and curving down into the arms, on a brass swivel base. Pick a colour."))), Lit(ref _sh[224], _ln[224], ((V)("Wood Lounge Chair")), ((V)("eames16")), ((V)("A classic rosewood lounge chair with black leather cushions and buttons, leaning back on a five-star base, with its matching footstool in front."))), Lit(ref _sh[225], _ln[225], ((V)("Hover Egg Chair")), ((V)("hover16")), EGG_66, ((V)("Massage lights")), ((V)("A white egg chair floating over a glowing hover pad. Light lines trace its opening and six massage lights pulse on the back cushion. Pick the cushion colour."))), Lit(ref _sh[226], _ln[226], ((V)("Popcorn Box Bed")), ((V)("pnest16")), ((V)("A giant red-and-white popcorn box turned into a pet bed: the front is cut low to climb in, a fluffy cushion fills the bottom and a few popcorn pieces are scattered around."))), Lit(ref _sh[227], _ln[227], ((V)("Crate Table"))), Lit(ref _sh[228], _ln[228], ((V)("Snack Table"))), Lit(ref _sh[229], _ln[229], ((V)("Glass Coffee Table"))), Lit(ref _sh[230], _ln[230], ((V)("Fridge Table"))), Lit(ref _sh[231], _ln[231], ((V)("Holo Table"))), Lit(ref _sh[232], _ln[232], ((V)("TV Tray"))), Lit(ref _sh[233], _ln[233], ((V)("Brass Side Table"))), Lit(ref _sh[234], _ln[234], ((V)("Marble Side Table"))), Lit(ref _sh[235], _ln[235], ((V)("Robot Butler"))), Lit(ref _sh[236], _ln[236], ((V)("Brick Shelf"))), Lit(ref _sh[237], _ln[237], ((V)("DVD Tower"))), Lit(ref _sh[238], _ln[238], ((V)("Wood Media Console"))), Lit(ref _sh[239], _ln[239], ((V)("Movie Vault"))), Lit(ref _sh[240], _ln[240], ((V)("Holo Movie Library"))), Lit(ref _sh[241], _ln[241], ((V)("Candy & 3D Glasses"))), Lit(ref _sh[242], _ln[242], ((V)("Popcorn Bucket"))), Lit(ref _sh[243], _ln[243], ((V)("Director Kit"))), Lit(ref _sh[244], _ln[244], ((V)("Gold Trophy"))), Lit(ref _sh[245], _ln[245], ((V)("Holo Mascot")))), ref _ic68[101]);
edit15_67 = GetC(RD_8, "edit", ref _ic68[102]);
SetC(RD_8, "edit", Fn((V _arrowThis2144, int _argc2137, V rows_2143, V _a2140, V _a2141, V _a2142, V[] _rest2138) => {
MC[] _mc2164 = _mc;
return InvokeC(InvokeC(Call(edit15_67, V.Undef, rows_2143), "filter", ref _mc2164[212], Fn((V _arrowThis2161, int _argc2154, V r_2160, V _a2157, V _a2158, V _a2159, V[] _rest2155) => {
MC[] _mc2163 = _mc;
IC[] _ic2162 = _ic;
return (!(Truthy(InvokeC(GetC(RD_8, "DEL16", ref _ic2162[108]), "has", ref _mc2163[211], GetC(r_2160, "id", ref _ic2162[107])))) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc2164[213], Fn((V _arrowThis2152, int _argc2145, V r_2151, V _a2148, V _a2149, V _a2150, V[] _rest2146) => {
IC[] _ic2153 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET16", ref _ic2153[105]), GetC(r_2151, "id", ref _ic2153[106]))) ? Object_assign(NewObj(0).V, r_2151, GetK(GetC(RD_8, "SET16", ref _ic2153[103]), GetC(r_2151, "id", ref _ic2153[104]))) : r_2151);
}, 1, "", true));
}, 1, "", true), ref _ic68[109]);
SetC(RD_8, "H16", Lit(ref _sh[247], _ln[247], loft_43, xf_39, tilt_40, tiltAll_41, rotF_38, rod_44, pipe_45, fxEll_50, frame_53, kern_54, cup_55, holder_56, bobA_49, an_48, FONT_51, W__30, M__31, F__32, L__33, PL_34, G__35, em_29, rep_28), ref _ic68[110]);
SetC(RD_8, "PLUS16", ((V)(1D)), ref _ic68[111]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
