// reno-flora.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_flora_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(191);
_mc = NewMC(184);
_sh = new Shape[175];
_ln = new string[][] {
new string[] { "lance", "oval", "heart", "fiddle", "sword", "grass", "coin", "petal", "needle" },
new string[] { "d", "s", "L" },
new string[] { "sy", "hl", "ow", "db", "L" },
new string[] { "b", "az", "el", "len", "wid", "droop", "roll", "sh", "col", "col2", "simple", "seg", "lk", "L" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "n", "rg" },
new string[] { "mat" },
new string[] { "n", "noOut", "shine", "mat" },
new string[] { "dk", "md", "lt", "ol", "ev" },
new string[] { "b", "az", "el", "len", "wid", "droop", "roll", "sh", "col", "col2", "band", "edge", "seg" },
new string[] { "b", "az", "el", "len", "wid", "droop", "roll", "sh", "col", "band", "gloss", "seg", "edge" },
new string[] { "bark" },
new string[] { "b", "az", "el", "len", "wid", "droop", "roll", "sh", "col", "vein", "gloss", "seg" },
new string[] { "bark" },
new string[] { "R", "cols", "len", "wid", "droop", "top" },
new string[] { "bark" },
new string[] { "bark" },
new string[] { "R", "cols", "col2", "len", "wid", "sh", "droop", "top" },
new string[] { "shine", "db" },
new string[] { "b", "az", "el", "len", "wid", "droop", "roll", "sh", "col", "simple", "seg", "lk" },
new string[] { "node" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "seg", "gloss" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "col2", "seg", "simple" },
new string[] { "b", "az", "el", "len", "wid", "droop", "curl", "sh", "col", "vein", "seg" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "simple", "seg" },
new string[] { "sy", "db" },
new string[] { "n", "pw", "ctr" },
new string[] { "n", "pw", "ctr", "db" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "gloss", "seg" },
new string[] { "n", "pw", "ctr", "sq", "rot" },
new string[] { "w", "d" },
new string[] { "base" },
new string[] { "split", "piv", "sw" },
new string[] { "w", "d", "build", "fx" },
new string[] { "n", "rg", "mat", "op" },
new string[] { "n", "rg", "noOut" },
new string[] { "n", "noOut" },
new string[] { "r", "noOut" },
new string[] { "split", "piv", "sw" },
new string[] { "w", "d", "build", "fx" },
new string[] { "mat", "base", "lip" },
new string[] { "split", "piv", "sw" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "mat", "base", "lip" },
new string[] { "split", "piv", "sw" },
new string[] { "w", "d", "build", "fx" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "build", "wrap" },
new string[] { "split" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build", "layers", "fx" },
new string[] { "base", "lip", "mat" },
new string[] { "split", "piv", "sw" },
new string[] { "w", "d", "build", "fx" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "piv", "sw", "dur" },
new string[] { "w", "d", "mount", "elev", "build", "fx" },
new string[] { "n", "op" },
new string[] { "n", "noOut" },
new string[] { "n", "op", "noOut" },
new string[] { "mat", "base", "lip" },
new string[] { "split", "piv", "sw" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r" },
new string[] { "r", "op", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "n", "noOut" },
new string[] { "piv", "sw" },
new string[] { "R", "cols", "len", "wid", "droop" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "simple", "seg" },
new string[] { "w", "d", "build", "fx" },
new string[] { "n" },
new string[] { "rz", "n", "op" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "split", "piv", "sw" },
new string[] { "w", "d", "build", "fx" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "r" },
new string[] { "split", "piv", "sw", "dur" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "vein", "seg" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "vein", "seg" },
new string[] { "w", "d", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "split", "piv", "sw" },
new string[] { "bark" },
new string[] { "R", "cols", "len", "wid", "sh", "droop", "top", "simple" },
new string[] { "sx", "sy", "shine", "db" },
new string[] { "ctr", "db" },
new string[] { "w", "d", "build", "fx" },
new string[] { "n", "noOut", "mat" },
new string[] { "split", "piv", "sw", "dur" },
new string[] { "bark" },
new string[] { "ctr", "rot" },
new string[] { "w", "d", "build", "fx" },
new string[] { "rz", "n", "noOut", "mat" },
new string[] { "split", "piv", "sw", "dur" },
new string[] { "R", "cols", "len", "wid", "sh", "droop", "top" },
new string[] { "w", "d", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "n", "noOut", "mat" },
new string[] { "split", "piv", "sw", "dur" },
new string[] { "bark" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "n", "mat" },
new string[] { "n", "noOut" },
new string[] { "split", "piv", "sw" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "simple", "seg" },
new string[] { "n", "pw", "ctr" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "split", "piv", "sw" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "vein", "seg" },
new string[] { "shine", "db" },
new string[] { "w", "d", "build", "fx" },
new string[] { "base", "lip" },
new string[] { "base", "lip" },
new string[] { "base", "lip" },
new string[] { "split", "piv", "sw" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "vein", "seg" },
new string[] { "sx", "shine", "db" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "simple", "seg" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "gloss", "seg" },
new string[] { "b", "az", "el", "len", "wid", "droop", "sh", "col", "simple", "seg" },
new string[] { "ctr", "db" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r" },
new string[] { "sy", "soft", "mat", "k", "n" },
new string[] { "r", "bev", "soft", "mat" },
new string[] { "build", "wrap" },
new string[] { "split", "piv", "sw" },
new string[] { "R", "cols", "len", "wid", "droop" },
new string[] { "w", "d", "build", "layers", "fx" },
new string[] { "mat", "base", "lip" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "build", "wrap" },
new string[] { "split", "piv", "sw" },
new string[] { "w", "d", "build", "layers", "fx" },
new string[] { "snake", "pothos", "fiddle", "bonsaiOlive", "terrarium", "fern", "euca", "bambooFern", "mossWall", "koi", "sapling", "lemon", "cherry", "grove", "willow", "tire", "cedarBed", "tower", "parterre", "orchidIsles" },
new string[] { "pl" },
new string[] { "spec", "sx" },
new string[] { "live" },
new string[] { "faux" },
new string[] { "live" },
new string[] { "live" },
new string[] { "live" },
new string[] { "live" },
new string[] { "live" },
new string[] { "LIV-020", "LIV-040", "LIV-060", "LIV-080", "LIV-100", "BTH-017", "BTH-037", "BTH-057", "BTH-077", "BTH-097", "YRD-011", "YRD-031", "YRD-051", "YRD-071", "YRD-091", "YRD-007", "YRD-027", "YRD-047", "YRD-067", "YRD-087" },
new string[] { "Flora", "FL", "dep", "sm", "SHP", "potT", "fern", "euca", "bamboo", "bonsai", "orchid", "LT" }
};
Call(Named(boot_88 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic83 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cyl_13 = default;
V ball_14 = default;
V slab_15 = default;
V arcW_16 = default;
V disc_17 = default;
V shade_18 = default;
V mix_19 = default;
V f1_20 = default;
V H3_21 = default;
V rep_22 = default;
V rng_23 = default;
V n4_24 = default;
V P2_25 = default;
V plane_26 = default;
V planeH_27 = default;
V an_28 = default;
V anS_29 = default;
V atS_30 = default;
V BLUR_31 = default;
V mt_32 = default;
V wd_33 = default;
V cer_34 = default;
V pt_35 = default;
V N_36 = default;
V em_37 = default;
double PI_38 = 0;
V SA_39 = default;
V CA_40 = default;
V GOLD_41 = default;
V GL_42 = default;
V LT_43 = default;
V dep_44 = default;
V sub_45 = default;
V addv_46 = default;
V cross_47 = default;
V SHP_48 = default;
V Flora_49 = default;
V sm_50 = default;
V FL_51 = default;
V potT_52 = default;
V lift_53 = default;
V LEAF_54 = default;
V snake_55 = default;
V pothos_56 = default;
V fiddle_57 = default;
V bonsai_58 = default;
V olive_59 = default;
V fern_60 = default;
V bamboo_61 = default;
V euca_62 = default;
V lettuce_63 = default;
V carrot_64 = default;
V rose_65 = default;
V orchid_66 = default;
V PT_67 = default;
V S0_68 = default;
V PL_69 = default;
if (_self1.IsNullish) _self1 = GlobalV;
Flora_49 = Fn((V _self70, int _argc71, V c_77, V o_78, V _a75, V _a76, V[] _rest72) => {
IC[] _ic80 = _ic;
if (_self70.IsNullish) _self70 = GlobalV;
o_78 = (o_78 is var _t79 && Truthy(_t79) ? _t79 : NewObj(0).V);
SetC(_self70, "c", c_77, ref _ic80[0]);
SetC(_self70, "p", GetC(c_77, "p", ref _ic80[1]), ref _ic80[2]);
SetC(_self70, "k", GetC(c_77, "k", ref _ic80[3]), ref _ic80[4]);
SetC(_self70, "it", Arr(), ref _ic80[5]);
SetC(_self70, "G", New(GV("Map", ref _ic80[6])), ref _ic80[7]);
SetC(_self70, "split", (GetC(o_78, "split", ref _ic80[9]).IsNullish ? ((V)((-1000000000D))) : GetC(o_78, "split", ref _ic80[8])), ref _ic80[10]);
SetC(_self70, "bb", Arr(((V)(1000000000D)), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)((-1000000000D)))), ref _ic80[11]);
SetC(_self70, "sw", (GetC(o_78, "sw", ref _ic80[13]).IsNullish ? ((V)(1.2)) : GetC(o_78, "sw", ref _ic80[12])), ref _ic80[14]);
SetC(_self70, "piv", GetC(o_78, "piv", ref _ic80[15]), ref _ic80[16]);
SetC(_self70, "dur", (GetC(o_78, "dur", ref _ic80[17]) is var _t81 && Truthy(_t81) ? _t81 : ((V)(5.2))), ref _ic80[18]);
SetC(_self70, "defs", ((V)("")), ref _ic80[19]);
SetC(_self70, "dp", (GetC(o_78, "dp", ref _ic80[20]) is var _t82 && Truthy(_t82) ? _t82 : dep_44), ref _ic80[21]);
return default;
}, 2, "Flora", false);
RD_8 = GetC(GV("window", ref _ic83[22]), "RenoDraw", ref _ic83[23]);
X_9 = GetC(GV("window", ref _ic83[24]), "House3D", ref _ic83[25]);
if (!(Truthy(((((RD_8 is var _t84 && !Truthy(_t84) ? _t84 : GetC(RD_8, "PLUS3", ref _ic83[26])) is var _t85 && !Truthy(_t85) ? _t85 : GetC(RD_8, "H3", ref _ic83[27])) is var _t86 && !Truthy(_t86) ? _t86 : X_9) is var _t87 && !Truthy(_t87) ? _t87 : GetC(X_9, "K", ref _ic83[28]))))) {
Call(GV("setTimeout", ref _ic83[29]), V.Undef, boot_88.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "FLORA", ref _ic83[30]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic83[31]);
{ V _t89 = K_10;
if (_t89.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t89));
{ V _t90 = Get(_t89, "solid");
solid_11 = _t90; }
{ V _t91 = Get(_t89, "box");
box_12 = _t91; }
{ V _t92 = Get(_t89, "cyl");
cyl_13 = _t92; }
{ V _t93 = Get(_t89, "ball");
ball_14 = _t93; }
{ V _t94 = Get(_t89, "slab");
slab_15 = _t94; }
{ V _t95 = Get(_t89, "arcW");
arcW_16 = _t95; }
{ V _t96 = Get(_t89, "disc");
disc_17 = _t96; }
{ V _t97 = Get(_t89, "shade");
shade_18 = _t97; }
{ V _t98 = Get(_t89, "mix");
mix_19 = _t98; }
{ V _t99 = Get(_t89, "f1");
f1_20 = _t99; } }
H3_21 = GetC(RD_8, "H3", ref _ic83[32]);
{ V _t100 = H3_21;
if (_t100.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t100));
{ V _t101 = Get(_t100, "rep");
rep_22 = _t101; }
{ V _t102 = Get(_t100, "rng");
rng_23 = _t102; }
{ V _t103 = Get(_t100, "n4");
n4_24 = _t103; }
{ V _t104 = Get(_t100, "P2");
P2_25 = _t104; }
{ V _t105 = Get(_t100, "plane");
plane_26 = _t105; }
{ V _t106 = Get(_t100, "planeH");
planeH_27 = _t106; }
{ V _t107 = Get(_t100, "an");
an_28 = _t107; }
{ V _t108 = Get(_t100, "anS");
anS_29 = _t108; }
{ V _t109 = Get(_t100, "atS");
atS_30 = _t109; }
{ V _t110 = Get(_t100, "BLUR");
BLUR_31 = _t110; }
{ V _t111 = Get(_t100, "mt");
mt_32 = _t111; }
{ V _t112 = Get(_t100, "wd");
wd_33 = _t112; }
{ V _t113 = Get(_t100, "cer");
cer_34 = _t113; }
{ V _t114 = Get(_t100, "pt");
pt_35 = _t114; } }
N_36 = GetC(RD_8, "N", ref _ic83[33]);
em_37 = GetC(GetC(RD_8, "H", ref _ic83[34]), "em", ref _ic83[35]);
PI_38 = System.Math.PI;
SA_39 = GetC(X_9, "SA", ref _ic83[36]);
CA_40 = GetC(X_9, "CA", ref _ic83[37]);
GOLD_41 = ((V)("#e2b14a"));
GL_42 = ((V)("#cfe8f2"));
LT_43 = Arr(((V)(((-0.5) / 1.24))), ((V)((1D / 1.24))), ((V)((0.55 / 1.24))));
dep_44 = Fn((V _arrowThis124, int _argc115, V x_121, V y_122, V z_123, V _a120, V[] _rest116) => {
return ((V)(((ToNum(y_122) * ToNum(SA_39)) + (((0.5 * ToNum(x_121)) + (0.866 * ToNum(z_123))) * ToNum(CA_40)))));
}, 3, "", true);
sub_45 = FnTup((V _arrowThis133, int _argc125, V a_131, V b_132, V _a129, V _a130, V[] _rest126) => {
return new Tup(((V)((ToNum(GetI(a_131, 0)) - ToNum(GetI(b_132, 0))))), ((V)((ToNum(GetI(a_131, 1)) - ToNum(GetI(b_132, 1))))), ((V)((ToNum(GetI(a_131, 2)) - ToNum(GetI(b_132, 2))))));
}, 2, "", true);
addv_46 = FnTup((V _arrowThis143, int _argc134, V a_140, V b_141, V k_142, V _a139, V[] _rest135) => {
return new Tup(Add(GetI(a_140, 0), ((V)((ToNum(GetI(b_141, 0)) * ToNum(k_142))))), Add(GetI(a_140, 1), ((V)((ToNum(GetI(b_141, 1)) * ToNum(k_142))))), Add(GetI(a_140, 2), ((V)((ToNum(GetI(b_141, 2)) * ToNum(k_142))))));
}, 3, "", true);
cross_47 = FnTup((V _arrowThis152, int _argc144, V a_150, V b_151, V _a148, V _a149, V[] _rest145) => {
return new Tup(((V)(((ToNum(GetI(a_150, 1)) * ToNum(GetI(b_151, 2))) - (ToNum(GetI(a_150, 2)) * ToNum(GetI(b_151, 1)))))), ((V)(((ToNum(GetI(a_150, 2)) * ToNum(GetI(b_151, 0))) - (ToNum(GetI(a_150, 0)) * ToNum(GetI(b_151, 2)))))), ((V)(((ToNum(GetI(a_150, 0)) * ToNum(GetI(b_151, 1))) - (ToNum(GetI(a_150, 1)) * ToNum(GetI(b_151, 0)))))));
}, 2, "", true);
SHP_48 = Lit(ref _sh[0], _ln[0], Fn((V _arrowThis160, int _argc153, V t_159, V _a156, V _a157, V _a158, V[] _rest154) => {
return ((V)((Pow(FdLibm.Sin((PI_38 * ToNum(t_159))), 0.9) * (1D - (0.25 * ToNum(t_159))))));
}, 1, "lance", true), Fn((V _arrowThis168, int _argc161, V t_167, V _a164, V _a165, V _a166, V[] _rest162) => {
return ((V)(Pow(FdLibm.Sin((PI_38 * ToNum(t_167))), 0.7)));
}, 1, "oval", true), Fn((V _arrowThis176, int _argc169, V t_175, V _a172, V _a173, V _a174, V[] _rest170) => {
return ((V)(Pow(FdLibm.Sin((PI_38 * Pow(ToNum(t_175), 0.62))), 0.8)));
}, 1, "heart", true), Fn((V _arrowThis184, int _argc177, V t_183, V _a180, V _a181, V _a182, V[] _rest178) => {
return ((V)((Pow(FdLibm.Sin((PI_38 * Pow(ToNum(t_183), 1.45))), 0.75) * (1D + (0.05 * FdLibm.Sin((ToNum(t_183) * 22D)))))));
}, 1, "fiddle", true), Fn((V _arrowThis192, int _argc185, V t_191, V _a188, V _a189, V _a190, V[] _rest186) => {
return ((V)(Pow(FdLibm.Sin((PI_38 * Pow(ToNum(t_191), 0.8))), 0.55)));
}, 1, "sword", true), Fn((V _arrowThis200, int _argc193, V t_199, V _a196, V _a197, V _a198, V[] _rest194) => {
return ((V)((Pow((1D - ToNum(t_199)), 0.8) * Min(1D, (ToNum(t_199) * 8D)))));
}, 1, "grass", true), Fn((V _arrowThis208, int _argc201, V t_207, V _a204, V _a205, V _a206, V[] _rest202) => {
return ((V)(Pow(FdLibm.Sin((PI_38 * ToNum(t_207))), 0.5)));
}, 1, "coin", true), Fn((V _arrowThis216, int _argc209, V t_215, V _a212, V _a213, V _a214, V[] _rest210) => {
return ((V)(Pow(FdLibm.Sin((PI_38 * Pow(ToNum(t_215), 0.8))), 0.6)));
}, 1, "petal", true), Fn((V _arrowThis224, int _argc217, V t_223, V _a220, V _a221, V _a222, V[] _rest218) => {
return ((V)(((0.5 * Min(1D, (ToNum(t_223) * 6D))) * (1D - (ToNum(t_223) * 0.6)))));
}, 1, "needle", true));
SetC(GetC(Flora_49, "prototype", ref _ic83[39]), "q", Fn((V _self225, int _argc226, V P_232, V _a229, V _a230, V _a231, V[] _rest227) => {
MC[] _mc235 = _mc;
IC[] _ic236 = _ic;
V q_233 = default;
V b_234 = default;
if (_self225.IsNullish) _self225 = GlobalV;
q_233 = InvokeC(_self225, "p", ref _mc235[0], GetI(P_232, 0), GetI(P_232, 1), GetI(P_232, 2));
b_234 = GetC(_self225, "bb", ref _ic236[38]);
if (Lt(GetI(q_233, 0), GetI(b_234, 0))) {
SetIdx(b_234, 0D, GetI(q_233, 0));
}
if (Lt(GetI(q_233, 1), GetI(b_234, 1))) {
SetIdx(b_234, 1D, GetI(q_233, 1));
}
if (Gt(GetI(q_233, 0), GetI(b_234, 2))) {
SetIdx(b_234, 2D, GetI(q_233, 0));
}
if (Gt(GetI(q_233, 1), GetI(b_234, 3))) {
SetIdx(b_234, 3D, GetI(q_233, 1));
}
return q_233;
return default;
}, 1, "", false), ref _ic83[40]);
SetC(GetC(Flora_49, "prototype", ref _ic83[42]), "add", Fn((V _self237, int _argc238, V d_244, V s_245, V layer_246, V _a243, V[] _rest239) => {
MC[] _mc248 = _mc;
IC[] _ic247 = _ic;
if (_self237.IsNullish) _self237 = GlobalV;
PushC(GetC(_self237, "it", ref _ic247[41]), ref _mc248[1], Lit(ref _sh[1], _ln[1], d_244, s_245, layer_246));
return default;
}, 3, "", false), ref _ic83[43]);
SetC(GetC(Flora_49, "prototype", ref _ic83[46]), "grad", Fn((V _self249, int _argc250, V c0_256, V c1_257, V _a254, V _a255, V[] _rest251) => {
MC[] _mc259 = _mc;
IC[] _ic260 = _ic;
V id_258 = default;
if (_self249.IsNullish) _self249 = GlobalV;
id_258 = ((V)(JsStrBuf.Begin().S("fg").V(InvokeC(c0_256, "slice", ref _mc259[2], ((V)(1D)))).V(InvokeC(c1_257, "slice", ref _mc259[3], ((V)(1D)))).End()));
if (!(Truthy(InvokeC(GetC(_self249, "G", ref _ic260[44]), "has", ref _mc259[4], id_258)))) {
InvokeC(GetC(_self249, "G", ref _ic260[45]), "set", ref _mc259[5], id_258, ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_258).S("\" cx=\"34%\" cy=\"30%\" r=\"78%\"><stop offset=\"0\" stop-color=\"").V(c0_256).S("\"/><stop offset=\"1\" stop-color=\"").V(c1_257).S("\"/></radialGradient>").End())));
}
return id_258;
return default;
}, 2, "", false), ref _ic83[47]);
sm_50 = Fn((V _arrowThis269, int _argc261, V Q_267, V close_268, V _a265, V _a266, V[] _rest262) => {
JsStrBuf d_270 = null;
d_270 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_25, V.Undef, GetI(Q_267, 0))).End());
{
double i_271 = 0;
i_271 = 1D;
while (true) {
if (!((i_271 < (ToNum(GetLen(Q_267)) - 1D)))) break;
d_270.S("Q").V(Call(P2_25, V.Undef, GetIdx(Q_267, i_271))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(GetI(GetIdx(Q_267, i_271), 0), GetI(GetIdx(Q_267, (i_271 + 1D)), 0))) / 2D))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(GetI(GetIdx(Q_267, i_271), 1), GetI(GetIdx(Q_267, (i_271 + 1D)), 1))) / 2D)))));
i_271++;
}
}
return ((V)(JsStrBuf.Begin().S(d_270.Str).S("L").V(Call(P2_25, V.Undef, GetIdx(Q_267, (ToNum(GetLen(Q_267)) - 1D)))).S((Truthy(close_268) ? "Z" : "")).End()));
return default;
}, 2, "", true);
SetC(GetC(Flora_49, "prototype", ref _ic83[74]), "leaf", Fn((V _self273, int _argc274, V o_280, V _a277, V _a278, V _a279, V[] _rest275) => {
MC[] _mc325 = _mc;
IC[] _ic318 = _ic;
V n_281 = default;
V b_282 = default;
V len_283 = default;
V wid_284 = default;
V droop_285 = default;
V sh_286 = default;
V col_287 = default;
V az_288 = default;
double cz_289 = 0;
double sz_290 = 0;
V M_291 = default;
V e_292 = default;
V P_293 = default;
double em2_294 = 0;
V dir_295 = default;
V upv_296 = default;
Tup w0_297 = default;
V rl_298 = default;
V W_299 = default;
V Lp_300 = default;
V Rp_301 = default;
V nn_302 = default;
V L_303 = default;
double nzr_304 = 0;
double nxr_305 = 0;
double vis_306 = 0;
double lit_307 = 0;
V back_308 = default;
V @base_309 = default;
double k_310 = 0;
V c1_311 = default;
V c2_312 = default;
V oc_313 = default;
V qm_314 = default;
V ql_315 = default;
V qr_316 = default;
V s_317 = default;
if (_self273.IsNullish) _self273 = GlobalV;
n_281 = (GetC(o_280, "seg", ref _ic318[48]) is var _t319 && Truthy(_t319) ? _t319 : ((V)(7D)));
b_282 = GetC(o_280, "b", ref _ic318[49]);
len_283 = GetC(o_280, "len", ref _ic318[50]);
wid_284 = GetC(o_280, "wid", ref _ic318[51]);
droop_285 = (GetC(o_280, "droop", ref _ic318[53]).IsNullish ? ((V)(0.5)) : GetC(o_280, "droop", ref _ic318[52]));
sh_286 = GetK(SHP_48, (GetC(o_280, "sh", ref _ic318[54]) is var _t320 && Truthy(_t320) ? _t320 : ((V)("lance"))));
col_287 = GetC(o_280, "col", ref _ic318[55]);
az_288 = GetC(o_280, "az", ref _ic318[56]);
cz_289 = FdLibm.Cos(ToNum(az_288));
sz_290 = FdLibm.Sin(ToNum(az_288));
M_291 = Arr(b_282);
e_292 = GetC(o_280, "el", ref _ic318[57]);
P_293 = b_282;
{
double i_321 = 0;
i_321 = 0D;
while (true) {
if (!(Lt(((V)(i_321)), n_281))) break;
double t_323 = 0;
t_323 = ((i_321 + 0.5) / ToNum(n_281));
e_292 = ((V)(((ToNum(GetC(o_280, "el", ref _ic318[58])) - ((ToNum(droop_285) * t_323) * 1.7)) + ((ToNum((GetC(o_280, "curl", ref _ic318[59]) is var _t324 && Truthy(_t324) ? _t324 : ((V)(0D)))) * t_323) * t_323))));
P_293 = Call(addv_46, V.Undef, P_293, Arr(((V)((FdLibm.Cos(ToNum(e_292)) * cz_289))), ((V)(FdLibm.Sin(ToNum(e_292)))), ((V)((FdLibm.Cos(ToNum(e_292)) * sz_290)))), ((V)((ToNum(len_283) / ToNum(n_281)))));
PushC(M_291, ref _mc325[6], P_293);
i_321++;
}
}
em2_294 = (ToNum(GetC(o_280, "el", ref _ic318[60])) - (ToNum(droop_285) * 0.85));
dir_295 = Arr(((V)((FdLibm.Cos(em2_294) * cz_289))), ((V)(FdLibm.Sin(em2_294))), ((V)((FdLibm.Cos(em2_294) * sz_290))));
upv_296 = Arr(((V)(((-FdLibm.Sin(em2_294)) * cz_289))), ((V)(FdLibm.Cos(em2_294))), ((V)(((-FdLibm.Sin(em2_294)) * sz_290))));
w0_297 = new Tup(((V)((-sz_290))), ((V)(0D)), ((V)(cz_289)));
rl_298 = (GetC(o_280, "roll", ref _ic318[61]) is var _t326 && Truthy(_t326) ? _t326 : ((V)(0D)));
W_299 = Call(addv_46, V.Undef, Arr(((V)((ToNum(w0_297.Get(0)) * FdLibm.Cos(ToNum(rl_298))))), ((V)(0D)), ((V)((ToNum(w0_297.Get(2)) * FdLibm.Cos(ToNum(rl_298)))))), upv_296, ((V)(FdLibm.Sin(ToNum(rl_298)))));
Lp_300 = Arr();
Rp_301 = Arr();
InvokeC(M_291, "forEach", ref _mc325[9], Fn((V _arrowThis335, int _argc327, V m_333, V i_334, V _a331, V _a332, V[] _rest328) => {
MC[] _mc338 = _mc;
double t_336 = 0;
double f_337 = 0;
t_336 = (ToNum(i_334) / ToNum(n_281));
f_337 = ((ToNum(Call(sh_286, V.Undef, ((V)(t_336)))) * ToNum(wid_284)) / 2D);
PushC(Lp_300, ref _mc338[7], Call(addv_46, V.Undef, m_333, W_299, ((V)(f_337))));
PushC(Rp_301, ref _mc338[8], Call(addv_46, V.Undef, m_333, W_299, ((V)((-f_337)))));
return default;
}, 2, "", true));
nn_302 = Call(cross_47, V.Undef, dir_295, W_299);
L_303 = (((V)(Hypot(ToNum(GetI(nn_302, 0)), ToNum(GetI(nn_302, 1)), ToNum(GetI(nn_302, 2))))) is var _t339 && Truthy(_t339) ? _t339 : ((V)(1D)));
nn_302 = InvokeC(nn_302, "map", ref _mc325[10], Fn((V _arrowThis347, int _argc340, V v_346, V _a343, V _a344, V _a345, V[] _rest341) => {
return ((V)((ToNum(v_346) / ToNum(L_303))));
}, 1, "", true));
nzr_304 = ((0.5 * ToNum(GetI(nn_302, 0))) + (0.866 * ToNum(GetI(nn_302, 2))));
nxr_305 = ((0.866 * ToNum(GetI(nn_302, 0))) - (0.5 * ToNum(GetI(nn_302, 2))));
vis_306 = ((ToNum(GetI(nn_302, 1)) * ToNum(SA_39)) + (nzr_304 * ToNum(CA_40)));
lit_307 = (((nxr_305 * ToNum(GetI(LT_43, 0))) + (ToNum(GetI(nn_302, 1)) * ToNum(GetI(LT_43, 1)))) + (nzr_304 * ToNum(GetI(LT_43, 2))));
back_308 = ((vis_306 < 0D) ? V.True : V.False);
if (Truthy(back_308)) {
lit_307 = (-lit_307);
}
@base_309 = (Truthy(back_308) ? (GetC(o_280, "col2", ref _ic318[62]) is var _t348 && Truthy(_t348) ? _t348 : Call(mix_19, V.Undef, col_287, ((V)("#ffffff")), ((V)(0.18)))) : col_287);
k_310 = ((0.66 + (0.46 * Max(0D, lit_307))) * ToNum((GetC(o_280, "lk", ref _ic318[63]) is var _t349 && Truthy(_t349) ? _t349 : ((V)(1D)))));
c1_311 = Call(shade_18, V.Undef, @base_309, ((V)((k_310 * 1.04))));
c2_312 = Call(shade_18, V.Undef, @base_309, ((V)((k_310 * 0.84))));
oc_313 = Call(shade_18, V.Undef, col_287, ((V)(0.5)));
qm_314 = InvokeC(M_291, "map", ref _mc325[12], Fn((V _arrowThis357, int _argc350, V m_356, V _a353, V _a354, V _a355, V[] _rest351) => {
MC[] _mc358 = _mc;
return InvokeC(_self273, "q", ref _mc358[11], m_356);
}, 1, "", true));
ql_315 = InvokeC(Lp_300, "map", ref _mc325[14], Fn((V _arrowThis366, int _argc359, V m_365, V _a362, V _a363, V _a364, V[] _rest360) => {
MC[] _mc367 = _mc;
return InvokeC(_self273, "q", ref _mc367[13], m_365);
}, 1, "", true));
qr_316 = InvokeC(Rp_301, "map", ref _mc325[16], Fn((V _arrowThis375, int _argc368, V m_374, V _a371, V _a372, V _a373, V[] _rest369) => {
MC[] _mc376 = _mc;
return InvokeC(_self273, "q", ref _mc376[15], m_374);
}, 1, "", true));
s_317 = V.Undef;
if (Truthy(GetC(o_280, "simple", ref _ic318[64]))) {
s_317 = ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(sm_50, V.Undef, InvokeC(ql_315, "concat", ref _mc325[19], InvokeC(InvokeC(qr_316, "slice", ref _mc325[17]), "reverse", ref _mc325[18])), ((V)(1D)))).S("\" fill=\"").V(c1_311).S("\" stroke=\"").V(oc_313).S("\" stroke-width=\"0.3\"/>").End()));
} else {
s_317 = ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(sm_50, V.Undef, InvokeC(qm_314, "concat", ref _mc325[22], InvokeC(InvokeC(ql_315, "slice", ref _mc325[20]), "reverse", ref _mc325[21])), ((V)(1D)))).S("\" fill=\"").V(c1_311).S("\"/><path d=\"").V(Call(sm_50, V.Undef, InvokeC(qm_314, "concat", ref _mc325[25], InvokeC(InvokeC(qr_316, "slice", ref _mc325[23]), "reverse", ref _mc325[24])), ((V)(1D)))).S("\" fill=\"").V(c2_312).S("\"/>").End()));
if (Truthy(GetC(o_280, "band", ref _ic318[65]))) {
JsStrBuf d_377 = null;
d_377 = JsStrBuf.Local("");
{
double i_378 = 0;
i_378 = 1D;
while (true) {
if (!(Lt(((V)(i_378)), n_281))) break;
V a_380 = default;
V bq_381 = default;
V m_382 = default;
a_380 = GetIdx(ql_315, i_378);
bq_381 = GetIdx(qr_316, i_378);
m_382 = GetIdx(qm_314, i_378);
d_377.S("M").V(Call(P2_25, V.Undef, a_380)).S("Q").V(Call(f1_20, V.Undef, GetI(m_382, 0))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(m_382, 1)) - 0.8))))).S(" ").V(Call(P2_25, V.Undef, bq_381));
i_378 = (i_378 + 1D);
}
}
s_317 = ((V)(JsStrBuf.Begin().V(s_317).S("<path d=\"").S(d_377.Str).S("\" fill=\"none\" stroke=\"").V(GetC(o_280, "band", ref _ic318[66])).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)(((ToNum(len_283) / ToNum(n_281)) * 0.32))))).S("\" opacity=\"0.55\"/>").End()));
}
if (Truthy(GetC(o_280, "vein", ref _ic318[67]))) {
JsStrBuf d_383 = null;
d_383 = JsStrBuf.Local("");
{
double i_384 = 0;
i_384 = 1D;
while (true) {
if (!(Lt(((V)(i_384)), n_281))) break;
d_383.S("M").V(Call(P2_25, V.Undef, GetIdx(qm_314, i_384))).S("L").V(Call(P2_25, V.Undef, GetIdx(ql_315, Min(ToNum(n_281), (i_384 + 1D))))).S("M").V(Call(P2_25, V.Undef, GetIdx(qm_314, i_384))).S("L").V(Call(P2_25, V.Undef, GetIdx(qr_316, Min(ToNum(n_281), (i_384 + 1D)))));
i_384++;
}
}
s_317 = ((V)(JsStrBuf.Begin().V(s_317).S("<path d=\"").S(d_383.Str).S("\" fill=\"none\" stroke=\"").V(Call(mix_19, V.Undef, @base_309, ((V)("#ffffff")), ((V)(0.32)))).S("\" stroke-width=\"0.28\" opacity=\"0.7\"/>").End()));
}
if (Truthy(GetC(o_280, "slit", ref _ic318[68]))) {
JsStrBuf d_386 = null;
d_386 = JsStrBuf.Local("");
{
double i_387 = 0;
i_387 = 2D;
while (true) {
if (!((i_387 < (ToNum(n_281) - 1D)))) break;
d_386.S("M").V(Call(P2_25, V.Undef, GetIdx(ql_315, i_387))).S("L").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetI(GetIdx(ql_315, i_387), 0)) * 0.55) + (ToNum(GetI(GetIdx(qm_314, i_387), 0)) * 0.45)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetI(GetIdx(ql_315, i_387), 1)) * 0.55) + (ToNum(GetI(GetIdx(qm_314, i_387), 1)) * 0.45)))))).S("M").V(Call(P2_25, V.Undef, GetIdx(qr_316, i_387))).S("L").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetI(GetIdx(qr_316, i_387), 0)) * 0.55) + (ToNum(GetI(GetIdx(qm_314, i_387), 0)) * 0.45)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetI(GetIdx(qr_316, i_387), 1)) * 0.55) + (ToNum(GetI(GetIdx(qm_314, i_387), 1)) * 0.45))))));
i_387 = (i_387 + 1D);
}
}
s_317 = ((V)(JsStrBuf.Begin().V(s_317).S("<path d=\"").S(d_386.Str).S("\" fill=\"none\" stroke=\"").V(Call(shade_18, V.Undef, @base_309, ((V)(0.45)))).S("\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>").End()));
}
s_317 = ((V)(JsStrBuf.Begin().V(s_317).S("<path d=\"").V(Call(sm_50, V.Undef, InvokeC(InvokeC(ql_315, "concat", ref _mc325[28], InvokeC(InvokeC(qr_316, "slice", ref _mc325[26], ((V)(1D)), ((V)((-1D)))), "reverse", ref _mc325[27])), "concat", ref _mc325[29], Arr(GetI(ql_315, 0))))).S("\" fill=\"none\" stroke=\"").V((GetC(o_280, "edge", ref _ic318[69]) is var _t389 && Truthy(_t389) ? _t389 : oc_313)).S("\" stroke-width=\"").N((Truthy(GetC(o_280, "edge", ref _ic318[70])) ? 0.6 : 0.35)).S("\" stroke-linejoin=\"round\"/><path d=\"").V(Call(sm_50, V.Undef, qm_314)).S("\" fill=\"none\" stroke=\"").V(Call(mix_19, V.Undef, @base_309, ((V)("#ffffff")), ((V)(0.38)))).S("\" stroke-width=\"0.35\"/>").End()));
if (Truthy((GetC(o_280, "gloss", ref _ic318[71]) is var _t390 && !Truthy(_t390) ? _t390 : (!(Truthy(back_308)) ? V.True : V.False)))) {
s_317 = ((V)(JsStrBuf.Begin().V(s_317).S("<path d=\"").V(Call(sm_50, V.Undef, InvokeC(InvokeC(qm_314, "slice", ref _mc325[30], ((V)(1D)), ((V)(System.Math.Ceiling((ToNum(n_281) * 0.7))))), "map", ref _mc325[31], FnTup((V _arrowThis399, int _argc391, V m_397, V i_398, V _a395, V _a396, V[] _rest392) => {
return new Tup(((V)(((ToNum(GetI(m_397, 0)) * 0.6) + (ToNum(GetI(GetK(ql_315, Add(i_398, ((V)(1D)))), 0)) * 0.4)))), ((V)(((ToNum(GetI(m_397, 1)) * 0.6) + (ToNum(GetI(GetK(ql_315, Add(i_398, ((V)(1D)))), 1)) * 0.4)))));
}, 2, "", true)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\" opacity=\"0.32\" stroke-linecap=\"round\"/>").End()));
}
}
InvokeC(_self273, "add", ref _mc325[32], Add(InvokeSpread(_self273, "dp", new ArrBuilder().Spread(GetIdx(M_291, System.Math.Floor((ToNum(n_281) / 2D)))).V), (GetC(o_280, "db", ref _ic318[72]) is var _t400 && Truthy(_t400) ? _t400 : ((V)(0D)))), s_317, GetC(o_280, "L", ref _ic318[73]));
return GetK(M_291, n_281);
return default;
}, 1, "", false), ref _ic83[75]);
SetC(GetC(Flora_49, "prototype", ref _ic83[81]), "stem", Fn((V _self401, int _argc402, V pts_408, V w0_409, V w1_410, V col_411, V[] _rest403) => {
MC[] _mc421 = _mc;
IC[] _ic422 = _ic;
double n_413 = 0;
V o_412 = default;
if (_self401.IsNullish) _self401 = GlobalV;
o_412 = (_argc402 > 4 ? _rest403[0] : V.Undef);
o_412 = (o_412 is var _t414 && Truthy(_t414) ? _t414 : NewObj(0).V);
n_413 = (ToNum(GetLen(pts_408)) - 1D);
{
double i_415 = 0;
i_415 = 0D;
while (true) {
if (!((i_415 < n_413))) break;
V a_417 = default;
V b_418 = default;
double w_419 = 0;
V s_420 = default;
a_417 = InvokeC(_self401, "q", ref _mc421[33], GetIdx(pts_408, i_415));
b_418 = InvokeC(_self401, "q", ref _mc421[34], GetIdx(pts_408, (i_415 + 1D)));
w_419 = (ToNum(Add(w0_409, ((V)((((ToNum(w1_410) - ToNum(w0_409)) * (i_415 + 0.5)) / n_413))))) * ToNum(GetC(_self401, "k", ref _ic422[76])));
s_420 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_25, V.Undef, a_417)).S("L").V(Call(P2_25, V.Undef, b_418)).S("\" stroke=\"").V(Call(shade_18, V.Undef, col_411, ((V)(0.6)))).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((w_419 + 0.7))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_25, V.Undef, a_417)).S("L").V(Call(P2_25, V.Undef, b_418)).S("\" stroke=\"").V(col_411).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)(w_419)))).S("\" stroke-linecap=\"round\"/>").S(((w_419 > 1.6) ? JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(a_417, 0)) - (w_419 * 0.22)))))).S(" ").V(Call(f1_20, V.Undef, GetI(a_417, 1))).S("L").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_418, 0)) - (w_419 * 0.22)))))).S(" ").V(Call(f1_20, V.Undef, GetI(b_418, 1))).S("\" stroke=\"").V(Call(mix_19, V.Undef, col_411, ((V)("#ffffff")), ((V)(0.3)))).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((w_419 * 0.28))))).S("\" stroke-linecap=\"round\" opacity=\"0.8\"/>").End() : "")).S((Truthy((GetC(o_412, "bark", ref _ic422[77]) is var _t423 && !Truthy(_t423) ? _t423 : ((w_419 > 2D) ? V.True : V.False))) ? JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_20, V.Undef, Add(GetI(a_417, 0), ((V)((w_419 * 0.18)))))).S(" ").V(Call(f1_20, V.Undef, GetI(a_417, 1))).S("L").V(Call(f1_20, V.Undef, Add(GetI(b_418, 0), ((V)((w_419 * 0.12)))))).S(" ").V(Call(f1_20, V.Undef, GetI(b_418, 1))).S("\" stroke=\"").V(Call(shade_18, V.Undef, col_411, ((V)(0.7)))).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((w_419 * 0.12))))).S("\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((w_419 * 0.6))))).S(" ").V(Call(f1_20, V.Undef, ((V)((w_419 * 0.4))))).S("\"/>").End() : "")).S((Truthy((GetC(o_412, "node", ref _ic422[78]) is var _t424 && !Truthy(_t424) ? _t424 : ((V)(i_415)))) ? JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(a_417, 0)) - (w_419 * 0.55)))))).S(" ").V(Call(f1_20, V.Undef, GetI(a_417, 1))).S("h").V(Call(f1_20, V.Undef, ((V)((w_419 * 1.1))))).S("\" stroke=\"").V(Call(shade_18, V.Undef, col_411, ((V)(0.68)))).S("\" stroke-width=\"0.6\"/>").End() : "")).End()));
InvokeC(_self401, "add", ref _mc421[35], Add(((V)(((ToNum(InvokeSpread(_self401, "dp", new ArrBuilder().Spread(GetIdx(pts_408, i_415)).V)) * 0.5) + (ToNum(InvokeSpread(_self401, "dp", new ArrBuilder().Spread(GetIdx(pts_408, (i_415 + 1D))).V)) * 0.5)))), (GetC(o_412, "db", ref _ic422[79]) is var _t425 && Truthy(_t425) ? _t425 : ((V)(0D)))), s_420, GetC(o_412, "L", ref _ic422[80]));
i_415++;
}
}
return default;
}, 5, "", false), ref _ic83[82]);
SetC(GetC(Flora_49, "prototype", ref _ic83[95]), "blob", Fn((V _self426, int _argc427, V P_433, V r_434, V col_435, V o_436, V[] _rest428) => {
MC[] _mc441 = _mc;
IC[] _ic442 = _ic;
V q_437 = default;
double R_438 = 0;
V s_439 = default;
if (_self426.IsNullish) _self426 = GlobalV;
o_436 = (o_436 is var _t440 && Truthy(_t440) ? _t440 : NewObj(0).V);
q_437 = InvokeC(_self426, "q", ref _mc441[36], P_433);
R_438 = (ToNum(r_434) * ToNum(GetC(_self426, "k", ref _ic442[83])));
s_439 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetI(q_437, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(q_437, 1))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((R_438 * ToNum((GetC(o_436, "sx", ref _ic442[84]) is var _t443 && Truthy(_t443) ? _t443 : ((V)(1D))))))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((R_438 * ToNum((GetC(o_436, "sy", ref _ic442[85]) is var _t444 && Truthy(_t444) ? _t444 : ((V)(0.86))))))))).S("\" fill=\"url(#").V(InvokeC(_self426, "grad", ref _mc441[37], Call(mix_19, V.Undef, col_435, ((V)("#ffffff")), (GetC(o_436, "hl", ref _ic442[87]).IsNullish ? ((V)(0.35)) : GetC(o_436, "hl", ref _ic442[86]))), Call(shade_18, V.Undef, col_435, ((V)(0.62))))).S(")\" stroke=\"").V(Call(shade_18, V.Undef, col_435, ((V)(0.5)))).S("\" stroke-width=\"").V((GetC(o_436, "ow", ref _ic442[88]) is var _t445 && Truthy(_t445) ? _t445 : ((V)(0.4)))).S("\"").S((Truthy(GetC(o_436, "op", ref _ic442[90])) ? JsStrBuf.Begin().S(" opacity=\"").V(GetC(o_436, "op", ref _ic442[89])).S("\"").End() : "")).S("/>").S((Truthy(GetC(o_436, "shine", ref _ic442[91])) ? JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_437, 0)) - (R_438 * 0.32)))))).S("\" cy=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_437, 1)) - (R_438 * 0.34)))))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((R_438 * 0.26))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((R_438 * 0.18))))).S("\" fill=\"#ffffff\" opacity=\"0.6\"/>").End() : "")).V((Truthy(GetC(o_436, "extra", ref _ic442[92])) ? InvokeC(o_436, "extra", ref _mc441[38], q_437, ((V)(R_438))) : ((V)("")))).End()));
InvokeC(_self426, "q", ref _mc441[39], Arr(((V)((ToNum(GetI(P_433, 0)) - ToNum(r_434)))), ((V)((ToNum(GetI(P_433, 1)) - ToNum(r_434)))), GetI(P_433, 2)));
InvokeC(_self426, "q", ref _mc441[40], Arr(Add(GetI(P_433, 0), r_434), Add(GetI(P_433, 1), r_434), GetI(P_433, 2)));
InvokeC(_self426, "add", ref _mc441[41], Add(InvokeSpread(_self426, "dp", new ArrBuilder().Spread(P_433).V), (GetC(o_436, "db", ref _ic442[93]) is var _t446 && Truthy(_t446) ? _t446 : ((V)(0D)))), s_439, GetC(o_436, "L", ref _ic442[94]));
return default;
}, 4, "", false), ref _ic83[96]);
SetC(GetC(Flora_49, "prototype", ref _ic83[105]), "flower", Fn((V _self447, int _argc448, V P_454, V r_455, V col_456, V o_457, V[] _rest449) => {
MC[] _mc464 = _mc;
IC[] _ic465 = _ic;
V q_458 = default;
double R_459 = 0;
V n_460 = default;
V rot_461 = default;
JsStrBuf s_462 = null;
if (_self447.IsNullish) _self447 = GlobalV;
o_457 = (o_457 is var _t463 && Truthy(_t463) ? _t463 : NewObj(0).V);
q_458 = InvokeC(_self447, "q", ref _mc464[42], P_454);
R_459 = (ToNum(r_455) * ToNum(GetC(_self447, "k", ref _ic465[97])));
n_460 = (GetC(o_457, "n", ref _ic465[98]) is var _t466 && Truthy(_t466) ? _t466 : ((V)(5D)));
rot_461 = (GetC(o_457, "rot", ref _ic465[99]) is var _t467 && Truthy(_t467) ? _t467 : ((V)(0D)));
s_462 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_25, V.Undef, q_458)).S(") scale(1 ").V((GetC(o_457, "sq", ref _ic465[100]) is var _t468 && Truthy(_t468) ? _t468 : ((V)(0.78)))).S(") rotate(").V(Call(f1_20, V.Undef, rot_461)).S(")\">").End());
Call(rep_22, V.Undef, n_460, Fn((V _arrowThis476, int _argc469, V i_475, V _a472, V _a473, V _a474, V[] _rest470) => {
IC[] _ic478 = _ic;
double a_477 = 0;
a_477 = ((ToNum(i_475) * 360D) / ToNum(n_460));
s_462.S("<ellipse cx=\"0\" cy=\"").V(Call(f1_20, V.Undef, ((V)(((-R_459) * 0.55))))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((R_459 * ToNum((GetC(o_457, "pw", ref _ic478[101]) is var _t479 && Truthy(_t479) ? _t479 : ((V)(0.42))))))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((R_459 * 0.58))))).S("\" transform=\"rotate(").V(Call(f1_20, V.Undef, ((V)(a_477)))).S(")\" fill=\"").V(col_456).S("\" stroke=\"").V(Call(shade_18, V.Undef, col_456, ((V)(0.72)))).S("\" stroke-width=\"0.25\"/>");
return default;
}, 1, "", true));
s_462.S("<circle r=\"").V(Call(f1_20, V.Undef, ((V)((R_459 * 0.24))))).S("\" fill=\"").V((GetC(o_457, "ctr", ref _ic465[102]) is var _t480 && Truthy(_t480) ? _t480 : ((V)("#f2c94c")))).S("\"/></g>");
InvokeC(_self447, "add", ref _mc464[43], Add(Add(InvokeSpread(_self447, "dp", new ArrBuilder().Spread(P_454).V), ((V)(0.4))), (GetC(o_457, "db", ref _ic465[103]) is var _t481 && Truthy(_t481) ? _t481 : ((V)(0D)))), ((V)(s_462.Str)), GetC(o_457, "L", ref _ic465[104]));
return default;
}, 4, "", false), ref _ic83[106]);
SetC(GetC(Flora_49, "prototype", ref _ic83[119]), "clump", Fn((V _self482, int _argc483, V C_489, V rx_490, V ry_491, V rz_492, V[] _rest484) => {
MC[] _mc498 = _mc;
IC[] _ic497 = _ic;
V R_495 = default;
V cols_496 = default;
V n_493 = default;
V o_494 = default;
if (_self482.IsNullish) _self482 = GlobalV;
n_493 = (_argc483 > 4 ? _rest484[0] : V.Undef);
o_494 = (_argc483 > 5 ? _rest484[1] : V.Undef);
R_495 = GetC(o_494, "R", ref _ic497[107]);
cols_496 = GetC(o_494, "cols", ref _ic497[108]);
InvokeC(_self482, "blob", ref _mc498[44], Arr(GetI(C_489, 0), ((V)((ToNum(GetI(C_489, 1)) - (ToNum(ry_491) * 0.4)))), GetI(C_489, 2)), ((V)((Max(ToNum(rx_490), ToNum(rz_492)) * 0.82))), Call(shade_18, V.Undef, GetI(cols_496, 0), ((V)(0.72))), Lit(ref _sh[2], _ln[2], ((V)(((ToNum(ry_491) / Max(ToNum(rx_490), ToNum(rz_492))) * 0.9))), ((V)(0.15)), ((V)(0.3)), ((V)(((-ToNum(ry_491)) * 0.6))), GetC(o_494, "L", ref _ic497[109])));
Call(rep_22, V.Undef, n_493, Fn((V _arrowThis506, int _argc499, V i_505, V _a502, V _a503, V _a504, V[] _rest500) => {
MC[] _mc517 = _mc;
IC[] _ic514 = _ic;
double u_507 = 0;
double v_508 = 0;
double sh_509 = 0;
Tup d_510 = default;
V P_511 = default;
double li_512 = 0;
V col_513 = default;
u_507 = ((ToNum(Call(R_495, V.Undef)) * 2D) * PI_38);
v_508 = FdLibm.Acos((1D - (2D * Pow(ToNum(Call(R_495, V.Undef)), ToNum((GetC(o_494, "top", ref _ic514[110]) is var _t515 && Truthy(_t515) ? _t515 : ((V)(0.8))))))));
sh_509 = (0.72 + (ToNum(Call(R_495, V.Undef)) * 0.32));
d_510 = new Tup(((V)((FdLibm.Sin(v_508) * FdLibm.Cos(u_507)))), ((V)(FdLibm.Cos(v_508))), ((V)((FdLibm.Sin(v_508) * FdLibm.Sin(u_507)))));
P_511 = Arr(Add(GetI(C_489, 0), ((V)(((ToNum(d_510.Get(0)) * ToNum(rx_490)) * sh_509)))), Add(GetI(C_489, 1), ((V)(((ToNum(d_510.Get(1)) * ToNum(ry_491)) * sh_509)))), Add(GetI(C_489, 2), ((V)(((ToNum(d_510.Get(2)) * ToNum(rz_492)) * sh_509)))));
li_512 = (ToNum(Add(Add(((V)(((-ToNum(d_510.Get(0))) * 0.5))), d_510.Get(1)), ((V)((ToNum(d_510.Get(2)) * 0.55))))) / 1.24);
col_513 = GetIdx(cols_496, System.Math.Floor((ToNum(Call(R_495, V.Undef)) * ToNum(GetLen(cols_496)))));
InvokeC(_self482, "leaf", ref _mc517[45], Lit(ref _sh[3], _ln[3], P_511, ((V)((FdLibm.Atan2(ToNum(d_510.Get(2)), ToNum(d_510.Get(0))) + ((ToNum(Call(R_495, V.Undef)) - 0.5) * 1.6)))), ((V)(((FdLibm.Asin(Max((-1D), Min(1D, ToNum(d_510.Get(1))))) * 0.6) + ((ToNum(Call(R_495, V.Undef)) - 0.3) * 0.8)))), ((V)((ToNum(GetC(o_494, "len", ref _ic514[111])) * (0.8 + (ToNum(Call(R_495, V.Undef)) * 0.4))))), ((V)((ToNum(GetC(o_494, "wid", ref _ic514[112])) * (0.8 + (ToNum(Call(R_495, V.Undef)) * 0.4))))), (GetC(o_494, "droop", ref _ic514[114]).IsNullish ? ((V)(0.25)) : GetC(o_494, "droop", ref _ic514[113])), ((V)(((ToNum(Call(R_495, V.Undef)) - 0.5) * 1.2))), (GetC(o_494, "sh", ref _ic514[115]) is var _t516 && Truthy(_t516) ? _t516 : ((V)("oval"))), col_513, GetC(o_494, "col2", ref _ic514[116]), (!SEqN(GetC(o_494, "simple", ref _ic514[117]), 0D) ? V.True : V.False), ((V)(4D)), ((V)((0.9 + (li_512 * 0.25)))), GetC(o_494, "L", ref _ic514[118])));
return default;
}, 1, "", true));
return default;
}, 6, "", false), ref _ic83[120]);
SetC(GetC(Flora_49, "prototype", ref _ic83[143]), "out", Fn((V _self518, int _argc519, V _a521, V _a522, V _a523, V _a524, V[] _rest520) => {
MC[] _mc543 = _mc;
IC[] _ic542 = _ic;
V B_525 = default;
V F_526 = default;
V pv_527 = default;
V sw_528 = default;
V wrap_529 = default;
double m_530 = 0;
V b_531 = default;
if (_self518.IsNullish) _self518 = GlobalV;
InvokeC(GetC(_self518, "it", ref _ic542[123]), "sort", ref _mc543[46], Fn((V _arrowThis540, int _argc532, V a_538, V b_539, V _a536, V _a537, V[] _rest533) => {
IC[] _ic541 = _ic;
return ((V)((ToNum(GetC(a_538, "d", ref _ic541[121])) - ToNum(GetC(b_539, "d", ref _ic541[122])))));
}, 2, "", true));
B_525 = InvokeC(GetC(_self518, "it", ref _ic542[128]), "filter", ref _mc543[47], Fn((V _arrowThis551, int _argc544, V e_550, V _a547, V _a548, V _a549, V[] _rest545) => {
IC[] _ic552 = _ic;
return ((SEqS(GetC(e_550, "L", ref _ic552[124]), "b") || (GetC(e_550, "L", ref _ic552[125]).IsNullish && Lt(GetC(e_550, "d", ref _ic552[126]), GetC(_self518, "split", ref _ic552[127])))) ? V.True : V.False);
}, 1, "", true));
F_526 = InvokeC(GetC(_self518, "it", ref _ic542[133]), "filter", ref _mc543[48], Fn((V _arrowThis560, int _argc553, V e_559, V _a556, V _a557, V _a558, V[] _rest554) => {
IC[] _ic561 = _ic;
return (!((SEqS(GetC(e_559, "L", ref _ic561[129]), "b") || (GetC(e_559, "L", ref _ic561[130]).IsNullish && Lt(GetC(e_559, "d", ref _ic561[131]), GetC(_self518, "split", ref _ic561[132]))))) ? V.True : V.False);
}, 1, "", true));
pv_527 = (Truthy(GetC(_self518, "piv", ref _ic542[135])) ? InvokeSpread(_self518, "p", new ArrBuilder().Spread(GetC(_self518, "piv", ref _ic542[134])).V) : V.Null);
sw_528 = GetC(_self518, "sw", ref _ic542[136]);
wrap_529 = Fn((V _arrowThis569, int _argc562, V L_568, V _a565, V _a566, V _a567, V[] _rest563) => {
MC[] _mc580 = _mc;
IC[] _ic581 = _ic;
V s_570 = default;
s_570 = InvokeC(InvokeC(L_568, "map", ref _mc580[49], Fn((V _arrowThis578, int _argc571, V e_577, V _a574, V _a575, V _a576, V[] _rest572) => {
IC[] _ic579 = _ic;
return GetC(e_577, "s", ref _ic579[137]);
}, 1, "", true)), "join", ref _mc580[50], ((V)("")));
return ((!(Truthy(pv_527)) || !(Truthy(sw_528))) ? s_570 : ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_30, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(P2_25, V.Undef, pv_527)).S(";").V(sw_528).S(" ").V(Call(P2_25, V.Undef, pv_527)).S(";").N(((-ToNum(sw_528)) * 0.7)).S(" ").V(Call(P2_25, V.Undef, pv_527)).S(";0 ").V(Call(P2_25, V.Undef, pv_527)).End())), GetC(_self518, "dur", ref _ic581[138]))).V(s_570).S("</g>").End())));
return default;
}, 1, "", true);
m_530 = 3D;
b_531 = GetC(_self518, "bb", ref _ic542[139]);
return Lit(ref _sh[4], _ln[4], Add(InvokeC(new ArrBuilder().Spread(InvokeC(GetC(_self518, "G", ref _ic542[140]), "values", ref _mc543[51])).V, "join", ref _mc543[52], ((V)(""))), GetC(_self518, "defs", ref _ic542[141])), Call(wrap_529, V.Undef, B_525), Add(Call(wrap_529, V.Undef, F_526), (GetC(_self518, "over", ref _ic542[142]) is var _t582 && Truthy(_t582) ? _t582 : ((V)("")))), Arr(((V)((ToNum(GetI(b_531, 0)) - m_530))), ((V)((ToNum(GetI(b_531, 1)) - m_530))), Add(GetI(b_531, 2), ((V)(m_530))), Add(GetI(b_531, 3), ((V)(m_530)))));
return default;
}, 0, "", false), ref _ic83[144]);
FL_51 = Fn((V _arrowThis591, int _argc583, V opt_589, V draw_590, V _a587, V _a588, V[] _rest584) => {
return Fn((V _arrowThis599, int _argc592, V c_598, V _a595, V _a596, V _a597, V[] _rest593) => {
MC[] _mc601 = _mc;
V E_600 = default;
E_600 = New(Flora_49, c_598, (string.Equals(Typeof(opt_589), "function") ? Call(opt_589, V.Undef, c_598) : opt_589));
Call(draw_590, V.Undef, E_600, c_598);
return InvokeC(E_600, "out", ref _mc601[53]);
return default;
}, 1, "", true);
}, 2, "", true);
potT_52 = FnTup((V _arrowThis614, int _argc602, V x_608, V z_609, V r_610, V h_611, V[] _rest603) => {
IC[] _ic617 = _ic;
V lip_615 = default;
V col_612 = default;
V o_613 = default;
col_612 = (_argc602 > 4 ? _rest603[0] : V.Undef);
o_613 = (_argc602 > 5 ? _rest603[1] : V.Undef);
o_613 = (o_613 is var _t616 && Truthy(_t616) ? _t616 : NewObj(0).V);
lip_615 = (GetC(o_613, "lip", ref _ic617[146]).IsNullish ? ((V)(4D)) : GetC(o_613, "lip", ref _ic617[145]));
return new Tup(Call(cyl_13, V.Undef, x_608, ((V)(0D)), z_609, r_610, h_611, col_612, Object_assign(Lit(ref _sh[5], _ln[5], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), (GetC(o_613, "base", ref _ic617[147]) is var _t618 && Truthy(_t618) ? _t618 : ((V)(0.74)))), Arr(((V)((ToNum(h_611) - ToNum(lip_615)))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(h_611) - ToNum(lip_615)))), ((V)(0D)), ((V)(1.1))), Arr(h_611, ((V)(0D)), ((V)(1.1))))), (Truthy(GetC(o_613, "mat", ref _ic617[149])) ? Lit(ref _sh[6], _ln[6], GetC(o_613, "mat", ref _ic617[148])) : Call(pt_35, V.Undef)))), Call(cyl_13, V.Undef, x_608, ((V)((ToNum(h_611) - 1.2))), z_609, ((V)((ToNum(r_610) * 0.96))), ((V)(1.8)), (GetC(o_613, "soil", ref _ic617[150]) is var _t619 && Truthy(_t619) ? _t619 : ((V)("#4a3020"))), Lit(ref _sh[7], _ln[7], ((V)(20D)), ((V)(1D)), ((V)(0D)), ((V)("paint")))));
return default;
}, 6, "", true);
lift_53 = Fn((V _arrowThis628, int _argc620, V arr_626, V dy_627, V _a624, V _a625, V[] _rest621) => {
MC[] _mc647 = _mc;
return InvokeC(arr_626, "map", ref _mc647[55], Fn((V _arrowThis636, int _argc629, V s0_635, V _a632, V _a633, V _a634, V[] _rest630) => {
MC[] _mc646 = _mc;
IC[] _ic645 = _ic;
InvokeC(GetC(s0_635, "pts", ref _ic645[151]), "forEach", ref _mc646[54], Fn((V _arrowThis644, int _argc637, V q_643, V _a640, V _a641, V _a642, V[] _rest638) => {
return OpSetK(q_643, ((V)(1D)), 0, dy_627);
}, 1, "", true));
return s0_635;
return default;
}, 1, "", true));
}, 2, "", true);
LEAF_54 = Lit(ref _sh[8], _ln[8], ((V)("#2f6b3a")), ((V)("#3f8f3a")), ((V)("#6fb04a")), ((V)("#7d8f6a")), ((V)("#2e6a2c")));
snake_55 = Fn((V _arrowThis660, int _argc648, V E_654, V x_655, V y_656, V z_657, V[] _rest649) => {
V s_658 = default;
V R_659 = default;
s_658 = (_argc648 > 4 ? _rest649[0] : V.Undef);
R_659 = (_argc648 > 5 ? _rest649[1] : V.Undef);
Call(rep_22, V.Undef, ((V)(9D)), Fn((V _arrowThis668, int _argc661, V i_667, V _a664, V _a665, V _a666, V[] _rest662) => {
MC[] _mc671 = _mc;
double a_669 = 0;
double rr_670 = 0;
a_669 = ((ToNum(i_667) * 2.4) + (ToNum(Call(R_659, V.Undef)) * 0.4));
rr_670 = (1.5 + (ToNum(Call(R_659, V.Undef)) * 3.5));
InvokeC(E_654, "leaf", ref _mc671[56], Lit(ref _sh[9], _ln[9], Arr(Add(x_655, ((V)((FdLibm.Cos(a_669) * rr_670)))), y_656, Add(z_657, ((V)((FdLibm.Sin(a_669) * rr_670))))), ((V)(a_669)), ((V)((1.33 + (ToNum(Call(R_659, V.Undef)) * 0.17)))), ((V)(((40D + (ToNum(Call(R_659, V.Undef)) * 22D)) * ToNum(s_658)))), ((V)(((6.5 + (ToNum(Call(R_659, V.Undef)) * 1.5)) * ToNum(s_658)))), ((V)(0.04)), ((V)(((ToNum(Call(R_659, V.Undef)) - 0.5) * 1.2))), ((V)("sword")), ((V)((NumTruthy((ToNum(i_667) % 3D)) ? "#2f6b3a" : "#3a7a40"))), ((V)("#4a8a4a")), ((V)("#a9cf8a")), ((V)("#d8d06a")), ((V)(9D))));
return default;
}, 1, "", true));
return default;
}, 6, "", true);
pothos_56 = Fn((V _arrowThis686, int _argc672, V E_678, V x_679, V y_680, V z_681, V[] _rest673) => {
V s_682 = default;
V R_683 = default;
V wilt_684 = default;
V rim_685 = default;
s_682 = (_argc672 > 4 ? _rest673[0] : V.Undef);
R_683 = (_argc672 > 5 ? _rest673[1] : V.Undef);
wilt_684 = (_argc672 > 6 ? _rest673[2] : V.Undef);
rim_685 = (_argc672 > 7 ? _rest673[3] : V.Undef);
Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis694, int _argc687, V v_693, V _a690, V _a691, V _a692, V[] _rest688) => {
MC[] _mc701 = _mc;
double a_695 = 0;
double cz_696 = 0;
double sz_697 = 0;
V @out_698 = default;
double drop_699 = 0;
V pts_700 = default;
a_695 = ((ToNum(v_693) * 1.05) + (ToNum(Call(R_683, V.Undef)) * 0.3));
cz_696 = FdLibm.Cos(a_695);
sz_697 = FdLibm.Sin(a_695);
@out_698 = Add(rim_685, ((V)(4D)));
drop_699 = (Truthy(wilt_684) ? (16D + (ToNum(Call(R_683, V.Undef)) * 10D)) : (10D + (ToNum(Call(R_683, V.Undef)) * 22D)));
pts_700 = Arr(Arr(Add(x_679, ((V)((cz_696 * 2D)))), y_680, Add(z_681, ((V)((sz_697 * 2D))))), Arr(Add(x_679, ((V)((cz_696 * (ToNum(rim_685) * 0.6))))), Add(y_680, ((V)(6D))), Add(z_681, ((V)((sz_697 * (ToNum(rim_685) * 0.6)))))), Arr(Add(x_679, ((V)((cz_696 * ToNum(@out_698))))), Add(y_680, ((V)(3D))), Add(z_681, ((V)((sz_697 * ToNum(@out_698)))))), Arr(Add(x_679, ((V)((cz_696 * ToNum(Add(@out_698, ((V)(3D)))))))), ((V)((ToNum(y_680) - (drop_699 * 0.5)))), Add(z_681, ((V)((sz_697 * ToNum(Add(@out_698, ((V)(3D))))))))), Arr(Add(x_679, ((V)((cz_696 * ToNum(Add(@out_698, ((V)(4D)))))))), ((V)((ToNum(y_680) - drop_699))), Add(z_681, ((V)((sz_697 * ToNum(Add(@out_698, ((V)(4D))))))))));
InvokeC(E_678, "stem", ref _mc701[57], pts_700, ((V)(0.9)), ((V)(0.6)), ((V)((Truthy(wilt_684) ? "#8a9a4a" : "#5a8a3a"))));
{
double t_702 = 0;
t_702 = 0.15;
while (true) {
if (!((t_702 < 1D))) break;
double i_704 = 0;
double f_705 = 0;
V P_706 = default;
V yel_707 = default;
i_704 = Min(3D, System.Math.Floor((t_702 * 4D)));
f_705 = ((t_702 * 4D) - i_704);
P_706 = InvokeC(GetIdx(pts_700, i_704), "map", ref _mc701[58], Fn((V _arrowThis716, int _argc708, V v0_714, V k_715, V _a712, V _a713, V[] _rest709) => {
return Add(v0_714, ((V)(((ToNum(GetK(GetIdx(pts_700, (i_704 + 1D)), k_715)) - ToNum(v0_714)) * f_705))));
}, 2, "", true));
yel_707 = (wilt_684 is var _t717 && !Truthy(_t717) ? _t717 : (LtN(Call(R_683, V.Undef), 0.45) ? V.True : V.False));
InvokeC(E_678, "leaf", ref _mc701[59], Lit(ref _sh[10], _ln[10], P_706, ((V)((a_695 + ((LtN(Call(R_683, V.Undef), 0.5) ? 1D : (-1D)) * (0.7 + (ToNum(Call(R_683, V.Undef)) * 0.6)))))), ((V)((0.25 - (t_702 * 0.6)))), ((V)((((7D + (ToNum(Call(R_683, V.Undef)) * 3D)) * ToNum(s_682)) * (Truthy(wilt_684) ? 0.85 : 1D)))), ((V)(((6D + (ToNum(Call(R_683, V.Undef)) * 2D)) * ToNum(s_682)))), ((V)((Truthy(wilt_684) ? 1D : 0.55))), ((V)(((ToNum(Call(R_683, V.Undef)) - 0.5) * 0.8))), ((V)("heart")), ((V)((Truthy(yel_707) ? (LtN(Call(R_683, V.Undef), 0.5) ? "#d8c45a" : "#b89a4a") : "#3f8f3a"))), (Truthy(yel_707) ? V.Null : ((V)("#d8d27a"))), (!(Truthy(yel_707)) ? V.True : V.False), ((V)(6D)), (Truthy(yel_707) ? ((V)("#8a6a2a")) : V.Null)));
t_702 = (t_702 + 0.2);
}
}
return default;
}, 1, "", true));
return default;
}, 8, "", true);
fiddle_57 = Fn((V _arrowThis730, int _argc718, V E_724, V x_725, V y_726, V z_727, V[] _rest719) => {
V T_731 = default;
V s_728 = default;
V R_729 = default;
s_728 = (_argc718 > 4 ? _rest719[0] : V.Undef);
R_729 = (_argc718 > 5 ? _rest719[1] : V.Undef);
T_731 = Arr(Arr(x_725, y_726, z_727), Arr(Add(x_725, ((V)(1D))), Add(y_726, ((V)((20D * ToNum(s_728))))), z_727), Arr(((V)((ToNum(x_725) - 1.5))), Add(y_726, ((V)((42D * ToNum(s_728))))), Add(z_727, ((V)(1D)))), Arr(Add(x_725, ((V)(1D))), Add(y_726, ((V)((64D * ToNum(s_728))))), z_727), Arr(x_725, Add(y_726, ((V)((80D * ToNum(s_728))))), z_727));
Invoke(E_724, "stem", T_731, ((V)(3D)), ((V)(1.6)), ((V)("#7a6a52")), Lit(ref _sh[11], _ln[11], ((V)(1D))));
Call(rep_22, V.Undef, ((V)(17D)), Fn((V _arrowThis739, int _argc732, V i_738, V _a735, V _a736, V _a737, V[] _rest733) => {
MC[] _mc754 = _mc;
double t_740 = 0;
double j_741 = 0;
double f_742 = 0;
V P_743 = default;
double a_744 = 0;
t_740 = (0.42 + ((0.58 * ToNum(i_738)) / 16D));
j_741 = Min(3D, System.Math.Floor((t_740 * 4D)));
f_742 = ((t_740 * 4D) - j_741);
P_743 = InvokeC(GetIdx(T_731, j_741), "map", ref _mc754[60], Fn((V _arrowThis753, int _argc745, V v0_751, V k_752, V _a749, V _a750, V[] _rest746) => {
return Add(v0_751, ((V)(((ToNum(GetK(GetIdx(T_731, (j_741 + 1D)), k_752)) - ToNum(v0_751)) * f_742))));
}, 2, "", true));
a_744 = (ToNum(i_738) * 2.39);
InvokeC(E_724, "leaf", ref _mc754[61], Lit(ref _sh[12], _ln[12], P_743, ((V)(a_744)), ((V)(((0.55 + (ToNum(Call(R_729, V.Undef)) * 0.4)) - ((1D - t_740) * 0.3)))), ((V)(((15D + (ToNum(Call(R_729, V.Undef)) * 5D)) * ToNum(s_728)))), ((V)(((11D + (ToNum(Call(R_729, V.Undef)) * 3D)) * ToNum(s_728)))), ((V)(0.4)), ((V)(((ToNum(Call(R_729, V.Undef)) - 0.5) * 0.7))), ((V)("fiddle")), ((V)((NumTruthy((ToNum(i_738) % 4D)) ? "#2e6a2c" : "#3a7a34"))), ((V)(1D)), ((V)(1D)), ((V)(7D))));
return default;
}, 1, "", true));
return default;
}, 6, "", true);
bonsai_58 = Fn((V _arrowThis768, int _argc755, V E_761, V x_762, V y_763, V z_764, V[] _rest756) => {
MC[] _mc783 = _mc;
V T_769 = default;
V s_765 = default;
V R_766 = default;
V pads_767 = default;
s_765 = (_argc755 > 4 ? _rest756[0] : V.Undef);
R_766 = (_argc755 > 5 ? _rest756[1] : V.Undef);
pads_767 = (_argc755 > 6 ? _rest756[2] : V.Undef);
T_769 = Arr(Arr(x_762, y_763, z_764), Arr(((V)((ToNum(x_762) - (3D * ToNum(s_765))))), Add(y_763, ((V)((6D * ToNum(s_765))))), z_764), Arr(((V)((ToNum(x_762) - (6D * ToNum(s_765))))), Add(y_763, ((V)((12D * ToNum(s_765))))), Add(z_764, ((V)(1D)))), Arr(((V)((ToNum(x_762) - (3D * ToNum(s_765))))), Add(y_763, ((V)((18D * ToNum(s_765))))), z_764), Arr(Add(x_762, ((V)((3D * ToNum(s_765))))), Add(y_763, ((V)((22D * ToNum(s_765))))), ((V)((ToNum(z_764) - 1D)))), Arr(Add(x_762, ((V)((7D * ToNum(s_765))))), Add(y_763, ((V)((25D * ToNum(s_765))))), z_764));
Invoke(E_761, "stem", T_769, ((V)((5.2 * ToNum(s_765)))), ((V)((2.2 * ToNum(s_765)))), ((V)("#6a5444")), Lit(ref _sh[13], _ln[13], ((V)(1D))));
InvokeC(Arr(Arr(((V)((-1D))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D))), Arr(((V)(0.4)), ((V)(1D)))), "forEach", ref _mc783[63], Fn((V _arrowThis781, int _argc770, V _a772, V _a773, V _a774, V _a775, V[] _rest771) => {
MC[] _mc782 = _mc;
V dx_778 = default;
V dz_780 = default;
{ V _t776 = ListOf(_a772);
{ V _t777 = GetIdx(_t776, 0D);
dx_778 = _t777; }
{ V _t779 = GetIdx(_t776, 1D);
dz_780 = _t779; }
}
return InvokeC(E_761, "stem", ref _mc782[62], Arr(Arr(x_762, Add(y_763, ((V)(0.5))), z_764), Arr(Add(x_762, ((V)(((ToNum(dx_778) * 5D) * ToNum(s_765))))), y_763, Add(z_764, ((V)(((ToNum(dz_780) * 4D) * ToNum(s_765))))))), ((V)((2.2 * ToNum(s_765)))), ((V)((1D * ToNum(s_765)))), ((V)("#6a5444")));
}, 1, "", true));
InvokeC((pads_767 is var _t806 && Truthy(_t806) ? _t806 : Arr(Arr(((V)((-15D))), ((V)(14D)), ((V)(2D)), ((V)(13D)), ((V)(5D)), ((V)(10D))), Arr(((V)(11D)), ((V)(19D)), ((V)((-2D))), ((V)(11.5)), ((V)(4.6)), ((V)(9D))), Arr(((V)(4D)), ((V)(29D)), ((V)(0D)), ((V)(13D)), ((V)(5.4)), ((V)(10D))), Arr(((V)((-6D))), ((V)(23D)), ((V)(3D)), ((V)(8D)), ((V)(3.6)), ((V)(7D))))), "forEach", ref _mc783[65], Fn((V _arrowThis804, int _argc784, V _a786, V i_790, V _a788, V _a789, V[] _rest785) => {
MC[] _mc805 = _mc;
V dx_793 = default;
V dy_795 = default;
V dz_797 = default;
V rx_799 = default;
V ry_801 = default;
V rz_803 = default;
{ V _t791 = ListOf(_a786);
{ V _t792 = GetIdx(_t791, 0D);
dx_793 = _t792; }
{ V _t794 = GetIdx(_t791, 1D);
dy_795 = _t794; }
{ V _t796 = GetIdx(_t791, 2D);
dz_797 = _t796; }
{ V _t798 = GetIdx(_t791, 3D);
rx_799 = _t798; }
{ V _t800 = GetIdx(_t791, 4D);
ry_801 = _t800; }
{ V _t802 = GetIdx(_t791, 5D);
rz_803 = _t802; }
}
InvokeC(E_761, "stem", ref _mc805[64], Arr(GetIdx(T_769, Min(5D, ToNum(Add(((V)(2D)), i_790)))), Arr(Add(x_762, ((V)(((ToNum(dx_793) * ToNum(s_765)) * 0.8)))), ((V)((ToNum(Add(y_763, ((V)((ToNum(dy_795) * ToNum(s_765)))))) - 1D))), Add(z_764, ((V)((ToNum(dz_797) * ToNum(s_765))))))), ((V)((1.6 * ToNum(s_765)))), ((V)((0.8 * ToNum(s_765)))), ((V)("#6a5444")));
Invoke(E_761, "clump", Arr(Add(x_762, ((V)((ToNum(dx_793) * ToNum(s_765))))), Add(y_763, ((V)((ToNum(dy_795) * ToNum(s_765))))), Add(z_764, ((V)((ToNum(dz_797) * ToNum(s_765)))))), ((V)((ToNum(rx_799) * ToNum(s_765)))), ((V)((ToNum(ry_801) * ToNum(s_765)))), ((V)((ToNum(rz_803) * ToNum(s_765)))), ((V)(Max(14D, Round(((46D * ToNum(s_765)) * (ToNum(rx_799) / 10D)))))), Lit(ref _sh[14], _ln[14], R_766, Arr(((V)("#3f6f2e")), ((V)("#4f8a36")), ((V)("#5f9a3e")), ((V)("#2f5a26"))), ((V)((3.6 * ToNum(s_765)))), ((V)((2.4 * ToNum(s_765)))), ((V)(0.1)), ((V)(0.55))));
return default;
}, 2, "", true));
return default;
}, 7, "", true);
olive_59 = Fn((V _arrowThis819, int _argc807, V E_813, V x_814, V y_815, V z_816, V[] _rest808) => {
MC[] _mc842 = _mc;
V T1_820 = default;
V T2_821 = default;
V s_817 = default;
V R_818 = default;
s_817 = (_argc807 > 4 ? _rest808[0] : V.Undef);
R_818 = (_argc807 > 5 ? _rest808[1] : V.Undef);
T1_820 = Arr(Arr(x_814, y_815, z_816), Arr(Add(x_814, ((V)((2D * ToNum(s_817))))), Add(y_815, ((V)((16D * ToNum(s_817))))), z_816), Arr(((V)((ToNum(x_814) - (2D * ToNum(s_817))))), Add(y_815, ((V)((32D * ToNum(s_817))))), Add(z_816, ((V)(1D)))), Arr(Add(x_814, ((V)((1D * ToNum(s_817))))), Add(y_815, ((V)((46D * ToNum(s_817))))), z_816));
T2_821 = Arr(Arr(Add(x_814, ((V)(1D))), y_815, z_816), Arr(((V)((ToNum(x_814) - (3D * ToNum(s_817))))), Add(y_815, ((V)((14D * ToNum(s_817))))), ((V)((ToNum(z_816) - 1D)))), Arr(Add(x_814, ((V)((3D * ToNum(s_817))))), Add(y_815, ((V)((30D * ToNum(s_817))))), z_816), Arr(Add(x_814, ((V)((6D * ToNum(s_817))))), Add(y_815, ((V)((44D * ToNum(s_817))))), ((V)((ToNum(z_816) - 1D)))));
Invoke(E_813, "stem", T1_820, ((V)((3.2 * ToNum(s_817)))), ((V)((1.4 * ToNum(s_817)))), ((V)("#8a7a62")), Lit(ref _sh[15], _ln[15], ((V)(1D))));
Invoke(E_813, "stem", T2_821, ((V)((2.6 * ToNum(s_817)))), ((V)((1.2 * ToNum(s_817)))), ((V)("#7a6a52")), Lit(ref _sh[16], _ln[16], ((V)(1D))));
InvokeC(Arr(Arr(((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(14D)), ((V)(9D)), ((V)(12D))), Arr(((V)((-10D))), ((V)(42D)), ((V)(3D)), ((V)(9D)), ((V)(6D)), ((V)(8D))), Arr(((V)(11D)), ((V)(45D)), ((V)((-2D))), ((V)(10D)), ((V)(7D)), ((V)(8D))), Arr(((V)(3D)), ((V)(58D)), ((V)(1D)), ((V)(9D)), ((V)(6D)), ((V)(8D)))), "forEach", ref _mc842[66], Fn((V _arrowThis841, int _argc822, V _a824, V _a825, V _a826, V _a827, V[] _rest823) => {
V dx_830 = default;
V dy_832 = default;
V dz_834 = default;
V rx_836 = default;
V ry_838 = default;
V rz_840 = default;
{ V _t828 = ListOf(_a824);
{ V _t829 = GetIdx(_t828, 0D);
dx_830 = _t829; }
{ V _t831 = GetIdx(_t828, 1D);
dy_832 = _t831; }
{ V _t833 = GetIdx(_t828, 2D);
dz_834 = _t833; }
{ V _t835 = GetIdx(_t828, 3D);
rx_836 = _t835; }
{ V _t837 = GetIdx(_t828, 4D);
ry_838 = _t837; }
{ V _t839 = GetIdx(_t828, 5D);
rz_840 = _t839; }
}
return Invoke(E_813, "clump", Arr(Add(x_814, ((V)((ToNum(dx_830) * ToNum(s_817))))), Add(y_815, ((V)((ToNum(dy_832) * ToNum(s_817))))), Add(z_816, ((V)((ToNum(dz_834) * ToNum(s_817)))))), ((V)((ToNum(rx_836) * ToNum(s_817)))), ((V)((ToNum(ry_838) * ToNum(s_817)))), ((V)((ToNum(rz_840) * ToNum(s_817)))), ((V)(Round((30D * ToNum(s_817))))), Lit(ref _sh[17], _ln[17], R_818, Arr(((V)("#7d8f6a")), ((V)("#8a9a72")), ((V)("#6f8060"))), ((V)("#c8cdb8")), ((V)((6D * ToNum(s_817)))), ((V)((1.6 * ToNum(s_817)))), ((V)("lance")), ((V)(0.4)), ((V)(0.9))));
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(7D)), Fn((V _arrowThis850, int _argc843, V i_849, V _a846, V _a847, V _a848, V[] _rest844) => {
MC[] _mc851 = _mc;
return InvokeC(E_813, "blob", ref _mc851[67], Arr(Add(x_814, ((V)((((ToNum(Call(R_818, V.Undef)) - 0.5) * 22D) * ToNum(s_817))))), Add(y_815, ((V)(((42D + (ToNum(Call(R_818, V.Undef)) * 14D)) * ToNum(s_817))))), Add(z_816, ((V)((((ToNum(Call(R_818, V.Undef)) - 0.2) * 10D) * ToNum(s_817)))))), ((V)((0.9 * ToNum(s_817)))), ((V)((NumTruthy((ToNum(i_849) % 2D)) ? "#3a2a3a" : "#6a7a3a"))), Lit(ref _sh[18], _ln[18], ((V)(1D)), ((V)(6D))));
}, 1, "", true));
return default;
}, 6, "", true);
fern_60 = Fn((V _arrowThis865, int _argc852, V E_858, V x_859, V y_860, V z_861, V[] _rest853) => {
V s_862 = default;
V R_863 = default;
V faux_864 = default;
s_862 = (_argc852 > 4 ? _rest853[0] : V.Undef);
R_863 = (_argc852 > 5 ? _rest853[1] : V.Undef);
faux_864 = (_argc852 > 6 ? _rest853[2] : V.Undef);
Call(rep_22, V.Undef, ((V)(14D)), Fn((V _arrowThis873, int _argc866, V i_872, V _a869, V _a870, V _a871, V[] _rest867) => {
MC[] _mc885 = _mc;
double a_874 = 0;
double cz_875 = 0;
double sz_876 = 0;
double el0_877 = 0;
double len_878 = 0;
double n_879 = 0;
V P_880 = default;
V pts_881 = default;
a_874 = ((ToNum(i_872) * 2.4) + (ToNum(Call(R_863, V.Undef)) * 0.3));
cz_875 = FdLibm.Cos(a_874);
sz_876 = FdLibm.Sin(a_874);
el0_877 = (0.6 + (ToNum(Call(R_863, V.Undef)) * 0.7));
len_878 = ((26D + (ToNum(Call(R_863, V.Undef)) * 12D)) * ToNum(s_862));
n_879 = 9D;
P_880 = Arr(Add(x_859, ((V)((cz_875 * 1.5)))), y_860, Add(z_861, ((V)((sz_876 * 1.5)))));
pts_881 = Arr(P_880);
{
double j_882 = 0;
j_882 = 0D;
while (true) {
if (!((j_882 < n_879))) break;
double e_884 = 0;
e_884 = (el0_877 - (1.8 * (j_882 / n_879)));
P_880 = Call(addv_46, V.Undef, P_880, Arr(((V)((FdLibm.Cos(e_884) * cz_875))), ((V)(FdLibm.Sin(e_884))), ((V)((FdLibm.Cos(e_884) * sz_876)))), ((V)((len_878 / n_879))));
PushC(pts_881, ref _mc885[68], P_880);
j_882++;
}
}
InvokeC(E_858, "stem", ref _mc885[69], pts_881, ((V)(0.7)), ((V)(0.3)), ((V)((Truthy(faux_864) ? "#4aa83a" : "#4a7a2a"))));
{
V j_886 = default;
j_886 = ((V)(1D));
while (true) {
V j_886_it = j_886;
if (!(LtN(j_886_it, n_879))) break;
double t_888 = 0;
double e_889 = 0;
t_888 = (ToNum(j_886_it) / n_879);
e_889 = (el0_877 - (1.8 * t_888));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc885[71], Fn((V _arrowThis897, int _argc890, V sg_896, V _a893, V _a894, V _a895, V[] _rest891) => {
MC[] _mc898 = _mc;
return InvokeC(E_858, "leaf", ref _mc898[70], Lit(ref _sh[19], _ln[19], GetK(pts_881, j_886_it), ((V)((a_874 + (ToNum(sg_896) * 1.25)))), ((V)((e_889 - 0.25))), ((V)(((4.8 * ToNum(s_862)) * (1D - (t_888 * 0.55))))), ((V)((1.8 * ToNum(s_862)))), ((V)(0.25)), ((V)((0.3 * ToNum(sg_896)))), ((V)("lance")), ((V)((Truthy(faux_864) ? "#56b84a" : (NumTruthy((ToNum(j_886_it) % 2D)) ? "#4c9a3a" : "#5aa844")))), ((V)(1D)), ((V)(3D)), ((V)((Truthy(faux_864) ? 1.15 : 1D)))));
}, 1, "", true));
j_886 = j_886_it;
PostInc(ref j_886, 1D);
}
}
return default;
}, 1, "", true));
return default;
}, 7, "", true);
bamboo_61 = Fn((V _arrowThis911, int _argc899, V E_905, V x_906, V y_907, V z_908, V[] _rest900) => {
V s_909 = default;
V R_910 = default;
s_909 = (_argc899 > 4 ? _rest900[0] : V.Undef);
R_910 = (_argc899 > 5 ? _rest900[1] : V.Undef);
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis919, int _argc912, V i_918, V _a915, V _a916, V _a917, V[] _rest913) => {
double a_920 = 0;
double rr_921 = 0;
double h_922 = 0;
V curly_923 = default;
V pts_924 = default;
V top_925 = default;
a_920 = (ToNum(i_918) * 1.3);
rr_921 = 2.2;
h_922 = (((34D + (ToNum(i_918) * 7D)) + (ToNum(Call(R_910, V.Undef)) * 6D)) * ToNum(s_909));
curly_923 = (SEqN(i_918, 2D) ? V.True : V.False);
pts_924 = Call(rep_22, V.Undef, ((V)(6D)), FnTup((V _arrowThis933, int _argc926, V j_932, V _a929, V _a930, V _a931, V[] _rest927) => {
double t_934 = 0;
t_934 = (ToNum(j_932) / 5D);
return new Tup(Add(Add(x_906, ((V)((FdLibm.Cos(a_920) * rr_921)))), ((V)((Truthy(curly_923) ? (FdLibm.Sin((t_934 * 6D)) * 3D) : 0D)))), Add(y_907, ((V)((h_922 * t_934)))), Add(Add(z_908, ((V)((FdLibm.Sin(a_920) * rr_921)))), ((V)((Truthy(curly_923) ? (FdLibm.Cos((t_934 * 6D)) * 3D) : 0D)))));
return default;
}, 1, "", true));
Invoke(E_905, "stem", pts_924, ((V)(1.7)), ((V)(1.5)), ((V)("#7fb84a")), Lit(ref _sh[20], _ln[20], ((V)(1D))));
top_925 = GetI(pts_924, 5);
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis942, int _argc935, V j_941, V _a938, V _a939, V _a940, V[] _rest936) => {
MC[] _mc943 = _mc;
return InvokeC(E_905, "leaf", ref _mc943[72], Lit(ref _sh[21], _ln[21], top_925, ((V)((a_920 + (ToNum(j_941) * 2.1)))), ((V)(0.5)), ((V)((9D * ToNum(s_909)))), ((V)((2.6 * ToNum(s_909)))), ((V)(0.7)), ((V)("lance")), ((V)("#4f9a3a")), ((V)(5D)), ((V)(1D))));
}, 1, "", true));
return default;
}, 1, "", true));
return default;
}, 6, "", true);
euca_62 = Fn((V _arrowThis956, int _argc944, V E_950, V x_951, V y_952, V z_953, V[] _rest945) => {
V s_954 = default;
V R_955 = default;
s_954 = (_argc944 > 4 ? _rest945[0] : V.Undef);
R_955 = (_argc944 > 5 ? _rest945[1] : V.Undef);
Call(rep_22, V.Undef, ((V)(7D)), Fn((V _arrowThis964, int _argc957, V i_963, V _a960, V _a961, V _a962, V[] _rest958) => {
MC[] _mc977 = _mc;
double a_965 = 0;
double len_966 = 0;
V pts_967 = default;
a_965 = (((-0.9) + (ToNum(i_963) * 0.3)) + ((ToNum(Call(R_955, V.Undef)) - 0.5) * 0.2));
len_966 = ((30D + (ToNum(Call(R_955, V.Undef)) * 10D)) * ToNum(s_954));
pts_967 = Call(rep_22, V.Undef, ((V)(6D)), FnTup((V _arrowThis975, int _argc968, V j_974, V _a971, V _a972, V _a973, V[] _rest969) => {
double t_976 = 0;
t_976 = (ToNum(j_974) / 5D);
return new Tup(Add(x_951, ((V)((((FdLibm.Sin(a_965) * len_966) * t_976) * 0.5)))), ((V)((ToNum(y_952) - (len_966 * t_976)))), Add(Add(z_953, ((V)(4D))), ((V)(((FdLibm.Cos(a_965) * 3D) * t_976)))));
return default;
}, 1, "", true));
InvokeC(E_950, "stem", ref _mc977[73], pts_967, ((V)(0.7)), ((V)(0.4)), ((V)("#7a5a4a")));
{
V j_978 = default;
j_978 = ((V)(1D));
while (true) {
V j_978_it = j_978;
if (!(LtN(j_978_it, 6D))) break;
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc977[75], Fn((V _arrowThis987, int _argc980, V sg_986, V _a983, V _a984, V _a985, V[] _rest981) => {
MC[] _mc988 = _mc;
return InvokeC(E_950, "leaf", ref _mc988[74], Lit(ref _sh[22], _ln[22], GetK(pts_967, j_978_it), ((V)(((PI_38 / 2D) + (ToNum(sg_986) * 1.4)))), ((V)((-0.6))), ((V)((3.8 * ToNum(s_954)))), ((V)((3.6 * ToNum(s_954)))), ((V)(0.4)), ((V)("coin")), ((V)("#7ea896")), ((V)("#a9c4b8")), ((V)(4D)), ((V)(1D))));
}, 1, "", true));
j_978 = j_978_it;
PostInc(ref j_978, 1D);
}
}
return default;
}, 1, "", true));
return default;
}, 6, "", true);
lettuce_63 = Fn((V _arrowThis1002, int _argc989, V E_995, V x_996, V y_997, V z_998, V[] _rest990) => {
V s_999 = default;
V R_1000 = default;
V col_1001 = default;
s_999 = (_argc989 > 4 ? _rest990[0] : V.Undef);
R_1000 = (_argc989 > 5 ? _rest990[1] : V.Undef);
col_1001 = (_argc989 > 6 ? _rest990[2] : V.Undef);
Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis1010, int _argc1003, V i_1009, V _a1006, V _a1007, V _a1008, V[] _rest1004) => {
MC[] _mc1014 = _mc;
double a_1011 = 0;
double rr_1012 = 0;
a_1011 = (ToNum(i_1009) * 2.4);
rr_1012 = (LtN(i_1009, 5D) ? 0.6 : 2D);
InvokeC(E_995, "leaf", ref _mc1014[76], Lit(ref _sh[23], _ln[23], Arr(Add(x_996, ((V)((FdLibm.Cos(a_1011) * rr_1012)))), y_997, Add(z_998, ((V)((FdLibm.Sin(a_1011) * rr_1012))))), ((V)(a_1011)), ((V)((LtN(i_1009, 5D) ? 1.1 : 0.55))), ((V)(((LtN(i_1009, 5D) ? 6D : 8D) * ToNum(s_999)))), ((V)(((LtN(i_1009, 5D) ? 6D : 8D) * ToNum(s_999)))), ((V)((LtN(i_1009, 5D) ? 0.2 : 0.6))), ((V)(0.6)), ((V)("oval")), (col_1001 is var _t1013 && Truthy(_t1013) ? _t1013 : ((V)((LtN(i_1009, 5D) ? "#9fd65a" : "#6fb04a")))), ((V)(1D)), ((V)(5D))));
return default;
}, 1, "", true));
return default;
}, 7, "", true);
carrot_64 = Fn((V _arrowThis1027, int _argc1015, V E_1021, V x_1022, V y_1023, V z_1024, V[] _rest1016) => {
MC[] _mc1048 = _mc;
V s_1025 = default;
V R_1026 = default;
s_1025 = (_argc1015 > 4 ? _rest1016[0] : V.Undef);
R_1026 = (_argc1015 > 5 ? _rest1016[1] : V.Undef);
Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis1035, int _argc1028, V i_1034, V _a1031, V _a1032, V _a1033, V[] _rest1029) => {
MC[] _mc1038 = _mc;
double a_1036 = 0;
V pts_1037 = default;
a_1036 = (ToNum(i_1034) * 1.05);
pts_1037 = Arr(Arr(x_1022, y_1023, z_1024), Arr(Add(x_1022, ((V)((FdLibm.Cos(a_1036) * 3D)))), Add(y_1023, ((V)((7D * ToNum(s_1025))))), Add(z_1024, ((V)((FdLibm.Sin(a_1036) * 3D))))), Arr(Add(x_1022, ((V)((FdLibm.Cos(a_1036) * 6D)))), Add(y_1023, ((V)((12D * ToNum(s_1025))))), Add(z_1024, ((V)((FdLibm.Sin(a_1036) * 6D))))));
InvokeC(E_1021, "stem", ref _mc1038[77], pts_1037, ((V)(0.5)), ((V)(0.3)), ((V)("#5a9a3a")));
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis1046, int _argc1039, V j_1045, V _a1042, V _a1043, V _a1044, V[] _rest1040) => {
MC[] _mc1047 = _mc;
return InvokeC(E_1021, "leaf", ref _mc1047[78], Lit(ref _sh[24], _ln[24], GetIdx(pts_1037, (1D + (ToNum(j_1045) % 2D))), ((V)((a_1036 + ((ToNum(j_1045) - 2D) * 0.6)))), ((V)(0.6)), ((V)((3.4 * ToNum(s_1025)))), ((V)((1.6 * ToNum(s_1025)))), ((V)(0.3)), ((V)("lance")), ((V)("#5fa84a")), ((V)(1D)), ((V)(3D))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(E_1021, "blob", ref _mc1048[79], Arr(x_1022, ((V)((ToNum(y_1023) - 1.6))), Add(z_1024, ((V)(0.5)))), ((V)((1.6 * ToNum(s_1025)))), ((V)("#f2932c")), Lit(ref _sh[25], _ln[25], ((V)(0.8)), ((V)(4D))));
return default;
}, 6, "", true);
rose_65 = Fn((V _arrowThis1059, int _argc1049, V E_1055, V P_1056, V s_1057, V col_1058, V[] _rest1050) => {
MC[] _mc1060 = _mc;
InvokeC(E_1055, "flower", ref _mc1060[80], P_1056, ((V)((2.4 * ToNum(s_1057)))), col_1058, Lit(ref _sh[26], _ln[26], ((V)(6D)), ((V)(0.5)), Call(shade_18, V.Undef, col_1058, ((V)(0.7)))));
InvokeC(E_1055, "flower", ref _mc1060[81], Arr(GetI(P_1056, 0), Add(GetI(P_1056, 1), ((V)(0.3))), Add(GetI(P_1056, 2), ((V)(0.2)))), ((V)((1.4 * ToNum(s_1057)))), Call(shade_18, V.Undef, col_1058, ((V)(0.85))), Lit(ref _sh[27], _ln[27], ((V)(5D)), ((V)(0.5)), Call(shade_18, V.Undef, col_1058, ((V)(0.55))), ((V)(0.5))));
return default;
}, 4, "", true);
orchid_66 = Fn((V _arrowThis1073, int _argc1061, V E_1067, V x_1068, V y_1069, V z_1070, V[] _rest1062) => {
MC[] _mc1109 = _mc;
V s_1071 = default;
V R_1072 = default;
s_1071 = (_argc1061 > 4 ? _rest1062[0] : V.Undef);
R_1072 = (_argc1061 > 5 ? _rest1062[1] : V.Undef);
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis1081, int _argc1074, V i_1080, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
MC[] _mc1082 = _mc;
return InvokeC(E_1067, "leaf", ref _mc1082[82], Lit(ref _sh[28], _ln[28], Arr(x_1068, y_1069, z_1070), ((V)(((ToNum(i_1080) * 1.6) + 0.3))), ((V)(0.3)), ((V)((13D * ToNum(s_1071)))), ((V)((5D * ToNum(s_1071)))), ((V)(0.5)), ((V)("oval")), ((V)("#3f7a34")), ((V)(1D)), ((V)(6D))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("#f6f0f8"))), Arr(((V)(1D)), ((V)("#e06ab8")))), "forEach", ref _mc1109[85], Fn((V _arrowThis1094, int _argc1083, V _a1085, V _a1086, V _a1087, V _a1088, V[] _rest1084) => {
MC[] _mc1105 = _mc;
V pts_1095 = default;
V sg_1091 = default;
V col_1093 = default;
{ V _t1089 = ListOf(_a1085);
{ V _t1090 = GetIdx(_t1089, 0D);
sg_1091 = _t1090; }
{ V _t1092 = GetIdx(_t1089, 1D);
col_1093 = _t1092; }
}
pts_1095 = Call(rep_22, V.Undef, ((V)(7D)), FnTup((V _arrowThis1103, int _argc1096, V j_1102, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
double t_1104 = 0;
t_1104 = (ToNum(j_1102) / 6D);
return new Tup(Add(x_1068, ((V)(((ToNum(sg_1091) * (t_1104 * 16D)) * ToNum(s_1071))))), Add(y_1069, ((V)((((t_1104 * 30D) - ((t_1104 * t_1104) * 10D)) * ToNum(s_1071))))), Add(z_1070, ((V)(2D))));
return default;
}, 1, "", true));
InvokeC(E_1067, "stem", ref _mc1105[83], pts_1095, ((V)(0.6)), ((V)(0.4)), ((V)("#5a7a3a")));
{
double j_1106 = 0;
j_1106 = 3D;
while (true) {
if (!((j_1106 < 7D))) break;
V P_1108 = default;
P_1108 = GetIdx(pts_1095, j_1106);
InvokeC(E_1067, "flower", ref _mc1105[84], Arr(Add(GetI(P_1108, 0), ((V)((ToNum(sg_1091) * 1D)))), ((V)((ToNum(GetI(P_1108, 1)) - 1.8))), Add(GetI(P_1108, 2), ((V)(1D)))), ((V)((3.2 * ToNum(s_1071)))), col_1093, Lit(ref _sh[29], _ln[29], ((V)(5D)), ((V)(0.62)), ((V)("#f2c94c")), ((V)(0.95)), ((V)((ToNum(sg_1091) * 10D)))));
j_1106++;
}
}
return default;
}, 1, "", true));
return default;
}, 6, "", true);
PT_67 = Fn((V _arrowThis1117, int _argc1110, V D_1116, V _a1113, V _a1114, V _a1115, V[] _rest1111) => {
return Object_assign(Lit(ref _sh[30], _ln[30], ((V)(40D)), ((V)(40D))), D_1116);
}, 1, "", true);
S0_68 = Fn((V _arrowThis1127, int _argc1118, V x_1124, V y_1125, V z_1126, V _a1123, V[] _rest1119) => {
return Call(dep_44, V.Undef, x_1124, y_1125, z_1126);
}, 3, "", true);
SetC(N_36, "flora", Fn((V _arrowThis1135, int _argc1128, V S_1134, V _a1131, V _a1132, V _a1133, V[] _rest1129) => {
IC[] _ic1139 = _ic;
V v_1136 = default;
V R_1137 = default;
V recipes_1138 = default;
v_1136 = (GetC(S_1134, "pl", ref _ic1139[152]) is var _t1140 && Truthy(_t1140) ? _t1140 : ((V)("snake")));
R_1137 = Fn((V _arrowThis1147, int _argc1141, V _a1143, V _a1144, V _a1145, V _a1146, V[] _rest1142) => {
IC[] _ic1148 = _ic;
return Call(rng_23, V.Undef, ((V)(JsStrBuf.Begin().S("flora").V(v_1136).V((GetC(S_1134, "nm", ref _ic1148[153]) is var _t1149 && Truthy(_t1149) ? _t1149 : ((V)("")))).End())));
}, 0, "", true);
recipes_1138 = Lit(ref _sh[163], _ln[163], Fn((V _arrowThis1156, int _argc1150, V _a1152, V _a1153, V _a1154, V _a1155, V[] _rest1151) => {
return Call(PT_67, V.Undef, Lit(ref _sh[33], _ln[33], ((V)(40D)), ((V)(40D)), Fn((V _arrowThis1164, int _argc1157, V P_1163, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
return Call(potT_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(22D)), ((V)("#c8693f")), Lit(ref _sh[31], _ln[31], ((V)(0.76))));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1172, int _argc1165, V c_1171, V _a1168, V _a1169, V _a1170, V[] _rest1166) => {
return Lit(ref _sh[32], _ln[32], Call(S0_68, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D))), Arr(((V)(0D)), ((V)(22D)), ((V)(0D))), ((V)(0.8)));
}, 1, "", true), Fn((V _arrowThis1180, int _argc1173, V E_1179, V _a1176, V _a1177, V _a1178, V[] _rest1174) => {
return Call(snake_55, V.Undef, E_1179, ((V)(0D)), ((V)(23.2)), ((V)(0D)), ((V)(1D)), Call(R_1137, V.Undef));
}, 1, "", true))));
}, 0, "snake", true), Fn((V _arrowThis1187, int _argc1181, V _a1183, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
return Call(PT_67, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(40D)), ((V)(40D)), Fn((V _arrowThis1195, int _argc1188, V P_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(15D)), ((V)("#f4f2ec")), Lit(ref _sh[34], _ln[34], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(15D)), ((V)(0D)), ((V)(1D)))), ((V)("cer")), ((V)(0.96)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(10.2)), ((V)(5D)), ((V)("#6ac8ff")), Lit(ref _sh[35], _ln[35], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.91))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.95)))), ((V)(1D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(9.6)), ((V)(1.6)), ((V)("#4a3020")), Lit(ref _sh[36], _ln[36], ((V)(18D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(7.6)), ((V)(9.6)), ((V)(6D)), ((V)(1.6)), ((V)(0.4)), ((V)("#ffffff")), Lit(ref _sh[37], _ln[37], ((V)(0.4)), ((V)(1D)))));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1203, int _argc1196, V c_1202, V _a1199, V _a1200, V _a1201, V[] _rest1197) => {
return Lit(ref _sh[38], _ln[38], Call(S0_68, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(0D))), Arr(((V)(0D)), ((V)(15D)), ((V)(0D))), ((V)(1D)));
}, 1, "", true), Fn((V _arrowThis1211, int _argc1204, V E_1210, V _a1207, V _a1208, V _a1209, V[] _rest1205) => {
return Call(pothos_56, V.Undef, E_1210, ((V)(0D)), ((V)(15.6)), ((V)(0D)), ((V)(1D)), Call(R_1137, V.Undef), ((V)(1D)), ((V)(10D)));
}, 1, "", true))));
}, 0, "pothos", true), Fn((V _arrowThis1218, int _argc1212, V _a1214, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
return Call(PT_67, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(48D)), ((V)(48D)), Fn((V _arrowThis1226, int _argc1219, V P_1225, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
MC[] _mc1245 = _mc;
V o_1227 = default;
o_1227 = Arr();
InvokeC(Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(0D)))), "forEach", ref _mc1245[87], Fn((V _arrowThis1239, int _argc1228, V _a1230, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
MC[] _mc1244 = _mc;
double x0_1240 = 0;
double z0_1241 = 0;
double x1_1242 = 0;
double z1_1243 = 0;
V a_1236 = default;
V b_1238 = default;
{ V _t1234 = ListOf(_a1230);
{ V _t1235 = GetIdx(_t1234, 0D);
a_1236 = _t1235; }
{ V _t1237 = GetIdx(_t1234, 1D);
b_1238 = _t1237; }
}
x0_1240 = (ToNum(a_1236) * 12D);
z0_1241 = (ToNum(b_1238) * 12D);
x1_1242 = (ToNum(a_1236) * 7D);
z1_1243 = (ToNum(b_1238) * 7D);
PushC(o_1227, ref _mc1244[86], (Truthy(a_1236) ? Invoke(K_10, "prismZ", ((V)((z0_1241 - 1D))), ((V)((z0_1241 + 1D))), Arr(Arr(((V)((x0_1240 - 1.2))), ((V)(0D))), Arr(((V)((x0_1240 + 1.2))), ((V)(0D))), Arr(((V)((x1_1242 + 1.2))), ((V)(14D))), Arr(((V)((x1_1242 - 1.2))), ((V)(14D)))), ((V)("#a86b36")), Call(wd_33, V.Undef)) : Invoke(K_10, "prism", ((V)((x0_1240 - 1D))), ((V)((x0_1240 + 1D))), Arr(Arr(((V)((z0_1241 - 1.2))), ((V)(0D))), Arr(((V)((z0_1241 + 1.2))), ((V)(0D))), Arr(((V)((z1_1243 + 1.2))), ((V)(14D))), Arr(((V)((z1_1243 - 1.2))), ((V)(14D)))), ((V)("#a86b36")), Call(wd_33, V.Undef))));
return default;
}, 1, "", true));
return InvokeC(o_1227, "concat", ref _mc1245[88], Call(lift_53, V.Undef, Call(potT_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(22D)), ((V)("#ece8e0")), Lit(ref _sh[40], _ln[40], ((V)("cer")), ((V)(0.82)), ((V)(2D)))), ((V)(13D))));
return default;
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1253, int _argc1246, V c_1252, V _a1249, V _a1250, V _a1251, V[] _rest1247) => {
return Lit(ref _sh[41], _ln[41], Call(S0_68, V.Undef, ((V)(0D)), ((V)(35D)), ((V)(0D))), Arr(((V)(0D)), ((V)(35D)), ((V)(0D))), ((V)(0.9)));
}, 1, "", true), Fn((V _arrowThis1261, int _argc1254, V E_1260, V _a1257, V _a1258, V _a1259, V[] _rest1255) => {
return Call(fiddle_57, V.Undef, E_1260, ((V)(0D)), ((V)(35.6)), ((V)(0D)), ((V)(1D)), Call(R_1137, V.Undef));
}, 1, "", true))));
}, 0, "fiddle", true), Fn((V _arrowThis1268, int _argc1262, V _a1264, V _a1265, V _a1266, V _a1267, V[] _rest1263) => {
return Call(PT_67, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(96D)), ((V)(50D)), Fn((V _arrowThis1276, int _argc1269, V P_1275, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
MC[] _mc1289 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)((-20D))), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(2D)), ((V)(26D)), ((V)("#2c3a4a")), Call(cer_34, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(2D)))))).Spread(InvokeC(Arr(Arr(((V)((-38D))), ((V)((-10D)))), Arr(((V)((-2D))), ((V)((-10D)))), Arr(((V)((-38D))), ((V)(10D))), Arr(((V)((-2D))), ((V)(10D)))), "map", ref _mc1289[89], Fn((V _arrowThis1288, int _argc1277, V _a1279, V _a1280, V _a1281, V _a1282, V[] _rest1278) => {
V x_1285 = default;
V z_1287 = default;
{ V _t1283 = ListOf(_a1279);
{ V _t1284 = GetIdx(_t1283, 0D);
x_1285 = _t1284; }
{ V _t1286 = GetIdx(_t1283, 1D);
z_1287 = _t1286; }
}
return Call(box_12, V.Undef, x_1285, ((V)((-0.01))), z_1287, ((V)(4D)), ((V)(0.01)), ((V)(4D)), ((V)("#2c3a4a")), Call(cer_34, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(1D)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)((-20D))), ((V)(2D)), ((V)(0D)), ((V)(46D)), ((V)(8D)), ((V)(28D)), ((V)("#3f6a8a")), Call(cer_34, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(2.5)))))).Add(Call(box_12, V.Undef, ((V)((-20D))), ((V)(8.4)), ((V)(0D)), ((V)(43D)), ((V)(1.6)), ((V)(25D)), ((V)("#4a3a28")), Lit(ref _sh[46], _ln[46], ((V)(2D)), ((V)(1D))))).Spread(Call(potT_52, V.Undef, ((V)(28D)), ((V)(2D)), ((V)(13D)), ((V)(24D)), ((V)("#d8d0c0")), Lit(ref _sh[47], _ln[47], ((V)("cer")), ((V)(0.82)), ((V)(2.6))))).V;
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1297, int _argc1290, V c_1296, V _a1293, V _a1294, V _a1295, V[] _rest1291) => {
return Lit(ref _sh[48], _ln[48], Call(S0_68, V.Undef, ((V)(4D)), ((V)(20D)), ((V)(0D))), Arr(((V)(0D)), ((V)(10D)), ((V)(0D))), ((V)(0.5)));
}, 1, "", true), Fn((V _arrowThis1305, int _argc1298, V E_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
Call(bonsai_58, V.Undef, E_1304, ((V)((-20D))), ((V)(10D)), ((V)(0D)), ((V)(1D)), Call(R_1137, V.Undef));
Call(olive_59, V.Undef, E_1304, ((V)(28D)), ((V)(24.6)), ((V)(2D)), ((V)(1D)), Call(R_1137, V.Undef));
return default;
}, 1, "", true))));
}, 0, "bonsaiOlive", true), Fn((V _arrowThis1312, int _argc1306, V _a1308, V _a1309, V _a1310, V _a1311, V[] _rest1307) => {
V isl_1313 = default;
isl_1313 = Fn((V _arrowThis1323, int _argc1314, V x_1320, V y_1321, V z_1322, V _a1319, V[] _rest1315) => {
return Arr(Call(ball_14, V.Undef, x_1320, y_1321, z_1322, ((V)(16D)), ((V)("#7a6a5a")), Lit(ref _sh[50], _ln[50], ((V)(0.55)), ((V)(6D)), ((V)(16D)))), Call(ball_14, V.Undef, ((V)((ToNum(x_1320) - 4D))), ((V)((ToNum(y_1321) - 5D))), Add(z_1322, ((V)(2D))), ((V)(9D)), ((V)("#6a5a4a")), Lit(ref _sh[51], _ln[51], ((V)(0.9)), ((V)(5D)), ((V)(12D)))), Call(ball_14, V.Undef, Add(x_1320, ((V)(5D))), ((V)((ToNum(y_1321) - 9D))), ((V)((ToNum(z_1322) - 1D))), ((V)(6D)), ((V)("#5a4a3a")), Lit(ref _sh[52], _ln[52], ((V)(5D)), ((V)(10D)))), Call(ball_14, V.Undef, x_1320, Add(y_1321, ((V)(14.4))), z_1322, ((V)(15D)), ((V)("#4f8a36")), Lit(ref _sh[53], _ln[53], ((V)(0.14)), ((V)(3D)), ((V)(16D)))));
}, 3, "", true);
return Lit(ref _sh[59], _ln[59], ((V)(60D)), ((V)(50D)), FnTup((V _arrowThis1331, int _argc1324, V P_1330, V _a1327, V _a1328, V _a1329, V[] _rest1325) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(3D)), ((V)("#2c2d31")), Call(mt_32, V.Undef, Lit(ref _sh[54], _ln[54], ((V)(20D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(10D)), ((V)(0.8)), ((V)("#6ac8ff")), Call(em_37, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(18D))))));
}, 1, "build", true), Arr(Lit(ref _sh[56], _ln[56], Fn((V _arrowThis1339, int _argc1332, V P_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
return Call(isl_1313, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)));
}, 1, "build", true), Fn((V _arrowThis1348, int _argc1340, V p_1346, V s_1347, V _a1344, V _a1345, V[] _rest1341) => {
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_30, V.Undef, ((V)("translate")), ((V)("0 0;0 -4;0 0")), ((V)(4D)))).V(s_1347).S("</g>").End()));
}, 2, "wrap", true))), Fn((V _arrowThis1356, int _argc1349, V c_1355, V _a1352, V _a1353, V _a1354, V[] _rest1350) => {
MC[] _mc1364 = _mc;
IC[] _ic1363 = _ic;
V E_1357 = default;
V k_1358 = default;
V o_1359 = default;
V w0_1360 = default;
V w1_1361 = default;
V wf_1362 = default;
E_1357 = New(Flora_49, c_1355, Lit(ref _sh[57], _ln[57], ((V)((-1000000000D)))));
Call(bonsai_58, V.Undef, E_1357, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(0.75)), Call(R_1137, V.Undef));
k_1358 = GetC(c_1355, "k", ref _ic1363[154]);
o_1359 = InvokeC(E_1357, "out", ref _mc1364[90]);
w0_1360 = InvokeC(c_1355, "p", ref _mc1364[91], ((V)(12D)), ((V)(40D)), ((V)(6D)));
w1_1361 = InvokeC(c_1355, "p", ref _mc1364[92], ((V)(14D)), ((V)(4D)), ((V)(6D)));
wf_1362 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_25, V.Undef, w0_1360)).S("Q").V(Call(f1_20, V.Undef, Add(GetI(w0_1360, 0), ((V)((6D * ToNum(k_1358))))))).S(" ").V(Call(f1_20, V.Undef, Add(GetI(w0_1360, 1), ((V)((6D * ToNum(k_1358))))))).S(" ").V(Call(P2_25, V.Undef, w1_1361)).S("\" fill=\"none\" stroke=\"#bfe8ff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((1.3 * ToNum(k_1358)))))).S("\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((2D * ToNum(k_1358)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((1.4 * ToNum(k_1358)))))).S("\" opacity=\"0.8\">").V(Call(an_28, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_20, V.Undef, ((V)((10D * ToNum(k_1358)))))).End())), ((V)(0.6)))).S("</path>").End()));
return Lit(ref _sh[58], _ln[58], GetC(o_1359, "defs", ref _ic1363[155]), ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_30, V.Undef, ((V)("translate")), ((V)("0 0;0 -4;0 0")), ((V)(4D)))).V(GetC(o_1359, "front", ref _ic1363[156])).V(wf_1362).S("</g>").End())), GetC(o_1359, "bb", ref _ic1363[157]));
return default;
}, 1, "fx", true));
return default;
}, 0, "terrarium", true), Fn((V _arrowThis1371, int _argc1365, V _a1367, V _a1368, V _a1369, V _a1370, V[] _rest1366) => {
return Call(PT_67, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(54D)), ((V)(54D)), Fn((V _arrowThis1379, int _argc1372, V P_1378, V _a1375, V _a1376, V _a1377, V[] _rest1373) => {
IC[] _ic1380 = _ic;
return Call(potT_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)(16D)), ((V)((Truthy(GetC(S_1134, "faux", ref _ic1380[158])) ? "#e9e4da" : "#c8693f"))), Lit(ref _sh[60], _ln[60], ((V)(0.8)), ((V)(3D)), (Truthy(GetC(S_1134, "faux", ref _ic1380[159])) ? ((V)("cer")) : V.Null)));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1388, int _argc1381, V c_1387, V _a1384, V _a1385, V _a1386, V[] _rest1382) => {
return Lit(ref _sh[61], _ln[61], Call(S0_68, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D))), Arr(((V)(0D)), ((V)(16D)), ((V)(0D))), ((V)(1.4)));
}, 1, "", true), Fn((V _arrowThis1396, int _argc1389, V E_1395, V _a1392, V _a1393, V _a1394, V[] _rest1390) => {
IC[] _ic1397 = _ic;
return Call(fern_60, V.Undef, E_1395, ((V)(0D)), ((V)(17D)), ((V)(0D)), ((V)((Truthy(GetC(S_1134, "faux", ref _ic1397[160])) ? 0.8 : 1D))), Call(R_1137, V.Undef), GetC(S_1134, "faux", ref _ic1397[161]));
}, 1, "", true))));
}, 0, "fern", true), Fn((V _arrowThis1404, int _argc1398, V _a1400, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
return Lit(ref _sh[68], _ln[68], ((V)(40D)), ((V)(30D)), ((V)("wall")), ((V)(70D)), Fn((V _arrowThis1412, int _argc1405, V P_1411, V _a1408, V _a1409, V _a1410, V[] _rest1406) => {
MC[] _mc1413 = _mc;
return Arr(Call(disc_17, V.Undef, ((V)(0D)), ((V)(30D)), ((V)((-4D))), ((V)(3.4)), ((V)(2D)), ((V)("#d5dde2")), Call(mt_32, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(14D))))), InvokeC(K_10, "solid", ref _mc1413[93], Lit(ref _sh[64], _ln[64], ((V)("z")), ((V)("el")), Arr(((V)(0D)), ((V)(30D))), ((V)(1.2)), ((V)(1.2)), ((V)(10D)), Arr(Arr(((V)((-2D))), ((V)(0D))), Arr(((V)(10D)), ((V)(0D)))), ((V)("#d5dde2")), ((V)("metal")))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(12D)), ((V)(6D)), ((V)(6D)), ((V)("#c9d0d6")), Call(mt_32, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.4))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(23.4)), ((V)(12D)), ((V)(5.6)), ((V)(0.6)), ((V)("#9aa3a8")), Call(mt_32, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(16D))))));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1421, int _argc1414, V c_1420, V _a1417, V _a1418, V _a1419, V[] _rest1415) => {
return Lit(ref _sh[67], _ln[67], Arr(((V)(0D)), ((V)(22D)), ((V)(14D))), ((V)(2.4)), ((V)(4D)));
}, 1, "", true), Fn((V _arrowThis1429, int _argc1422, V E_1428, V _a1425, V _a1426, V _a1427, V[] _rest1423) => {
MC[] _mc1430 = _mc;
Call(euca_62, V.Undef, E_1428, ((V)(0D)), ((V)(22D)), ((V)(8D)), ((V)(1D)), Call(R_1137, V.Undef));
InvokeC(E_1428, "stem", ref _mc1430[94], Arr(Arr(((V)((-2D))), ((V)(21.5)), ((V)(9D))), Arr(((V)(2D)), ((V)(21.5)), ((V)(9D)))), ((V)(2.2)), ((V)(2.2)), ((V)("#c9a873")));
return default;
}, 1, "", true)));
}, 0, "euca", true), Fn((V _arrowThis1437, int _argc1431, V _a1433, V _a1434, V _a1435, V _a1436, V[] _rest1432) => {
return Call(PT_67, V.Undef, Lit(ref _sh[74], _ln[74], ((V)(70D)), ((V)(44D)), Fn((V _arrowThis1445, int _argc1438, V P_1444, V _a1441, V _a1442, V _a1443, V[] _rest1439) => {
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(16D)), GL_42, Call(cer_34, V.Undef, Lit(ref _sh[69], _ln[69], ((V)(18D)), ((V)(0.3)))))).Add(Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(0.4)), ((V)(0D)), ((V)(6.4)), ((V)(3D)), ((V)("#d8cdb8")), Lit(ref _sh[70], _ln[70], ((V)(16D)), ((V)(1D))))).Add(Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(3.4)), ((V)(0D)), ((V)(6.4)), ((V)(9D)), ((V)("#bfe4f2")), Lit(ref _sh[71], _ln[71], ((V)(16D)), ((V)(0.45)), ((V)(1D))))).Spread(Call(potT_52, V.Undef, ((V)(18D)), ((V)(0D)), ((V)(12D)), ((V)(15D)), ((V)("#e9e4da")), Lit(ref _sh[72], _ln[72], ((V)("cer")), ((V)(0.82)), ((V)(2D))))).V;
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1453, int _argc1446, V c_1452, V _a1449, V _a1450, V _a1451, V[] _rest1447) => {
return Lit(ref _sh[73], _ln[73], Call(S0_68, V.Undef, ((V)(2D)), ((V)(12D)), ((V)(0D))), Arr(((V)(0D)), ((V)(12D)), ((V)(0D))), ((V)(0.9)));
}, 1, "", true), Fn((V _arrowThis1461, int _argc1454, V E_1460, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
Call(bamboo_61, V.Undef, E_1460, ((V)((-14D))), ((V)(3D)), ((V)(0D)), ((V)(1D)), Call(R_1137, V.Undef));
Call(fern_60, V.Undef, E_1460, ((V)(18D)), ((V)(15.6)), ((V)(0D)), ((V)(0.85)), Call(R_1137, V.Undef));
return default;
}, 1, "", true))));
}, 0, "bambooFern", true), Fn((V _arrowThis1468, int _argc1462, V _a1464, V _a1465, V _a1466, V _a1467, V[] _rest1463) => {
return Lit(ref _sh[84], _ln[84], ((V)(90D)), ((V)(34D)), Fn((V _arrowThis1476, int _argc1469, V P_1475, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
MC[] _mc1477 = _mc;
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(84D)), ((V)(10D)), ((V)(26D)), ((V)("#8a8a84")), Call(cer_34, V.Undef, Lit(ref _sh[75], _ln[75], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(8.4)), ((V)(4D)), ((V)(80D)), ((V)(1.6)), ((V)(22D)), ((V)("#9fd6ea")), Lit(ref _sh[76], _ln[76], ((V)(2D)), ((V)(0.85)), ((V)(1D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(10D)), ((V)((-8D))), ((V)(84D)), ((V)(84D)), ((V)(6D)), ((V)("#6b4226")), Call(wd_33, V.Undef, Lit(ref _sh[77], _ln[77], ((V)(2D))))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(14D)), ((V)((-4.6))), ((V)(76D)), ((V)(76D)), ((V)(1D)), ((V)("#3a5a26")), Lit(ref _sh[78], _ln[78], ((V)(1.5)))), InvokeC(K_10, "solid", ref _mc1477[95], Lit(ref _sh[79], _ln[79], ((V)("z")), ((V)("el")), Arr(((V)(22D)), ((V)(78D))), ((V)(2.4)), ((V)(2.4)), ((V)(12D)), Arr(Arr(((V)((-5D))), ((V)(0D))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.9)))), ((V)("#c9b26a")), ((V)("wood")))), Call(disc_17, V.Undef, ((V)(22D)), ((V)(78D)), ((V)(12D)), ((V)(2D)), ((V)(0.4)), ((V)("#5a7a3a")), Lit(ref _sh[80], _ln[80], ((V)(10D)), ((V)(1D)))));
}, 1, "build", true), Fn((V _arrowThis1485, int _argc1478, V c_1484, V _a1481, V _a1482, V _a1483, V[] _rest1479) => {
MC[] _mc1517 = _mc;
IC[] _ic1518 = _ic;
V E_1486 = default;
V R0_1487 = default;
V o_1488 = default;
V k_1489 = default;
V w0_1490 = default;
V w1_1491 = default;
E_1486 = New(Flora_49, c_1484, Lit(ref _sh[81], _ln[81], Arr(((V)(0D)), ((V)(14D)), ((V)((-4D)))), ((V)(0.4))));
R0_1487 = Call(R_1137, V.Undef);
{
double j_1492 = 0;
j_1492 = 0D;
while (true) {
if (!((j_1492 < 7D))) break;
{
double i_1494 = 0;
i_1494 = 0D;
while (true) {
if (!((i_1494 < 7D))) break;
Invoke(E_1486, "clump", Arr(((V)((((-33D) + (i_1494 * 11D)) + ((ToNum(Call(R0_1487, V.Undef)) - 0.5) * 3D)))), ((V)(((18D + (j_1492 * 11D)) + ((ToNum(Call(R0_1487, V.Undef)) - 0.5) * 3D)))), ((V)((-3D)))), ((V)(6D)), ((V)(5.4)), ((V)(1.6)), ((V)(9D)), Lit(ref _sh[82], _ln[82], R0_1487, Arr(((V)("#4f8a36")), ((V)("#5f9a3e")), ((V)("#6fae46")), ((V)("#3f7a2e"))), ((V)(2.6)), ((V)(2.4)), ((V)(0.1))));
i_1494++;
}
}
j_1492++;
}
}
InvokeC(Arr(Arr(((V)((-24D))), ((V)(30D))), Arr(((V)(10D)), ((V)(54D))), Arr(((V)((-8D))), ((V)(74D)))), "forEach", ref _mc1517[97], Fn((V _arrowThis1507, int _argc1496, V _a1498, V _a1499, V _a1500, V _a1501, V[] _rest1497) => {
V x_1504 = default;
V y_1506 = default;
{ V _t1502 = ListOf(_a1498);
{ V _t1503 = GetIdx(_t1502, 0D);
x_1504 = _t1503; }
{ V _t1505 = GetIdx(_t1502, 1D);
y_1506 = _t1505; }
}
return Call(rep_22, V.Undef, ((V)(7D)), Fn((V _arrowThis1515, int _argc1508, V i_1514, V _a1511, V _a1512, V _a1513, V[] _rest1509) => {
MC[] _mc1516 = _mc;
return InvokeC(E_1486, "leaf", ref _mc1516[96], Lit(ref _sh[83], _ln[83], Arr(x_1504, y_1506, ((V)((-2D)))), ((V)(((PI_38 / 2D) + ((ToNum(i_1514) - 3D) * 0.45)))), ((V)(0.4)), ((V)(9D)), ((V)(2.6)), ((V)(0.5)), ((V)("lance")), ((V)("#5aa844")), ((V)(1D)), ((V)(4D))));
}, 1, "", true));
}, 1, "", true));
o_1488 = InvokeC(E_1486, "out", ref _mc1517[98]);
k_1489 = GetC(c_1484, "k", ref _ic1518[162]);
w0_1490 = InvokeC(c_1484, "p", ref _mc1517[99], ((V)(22D)), ((V)(77D)), ((V)(12.4)));
w1_1491 = InvokeC(c_1484, "p", ref _mc1517[100], ((V)(22D)), ((V)(10D)), ((V)(12.4)));
OpSetC(o_1488, "front", 0, ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_25, V.Undef, w0_1490)).S("Q").V(Call(f1_20, V.Undef, Add(GetI(w0_1490, 0), ((V)((2D * ToNum(k_1489))))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(GetI(w0_1490, 1), GetI(w1_1491, 1))) / 2D))))).S(" ").V(Call(P2_25, V.Undef, w1_1491)).S("\" fill=\"none\" stroke=\"#d8f2ff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((1.1 * ToNum(k_1489)))))).S("\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((2.2 * ToNum(k_1489)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((1.2 * ToNum(k_1489)))))).S("\" opacity=\"0.85\">").V(Call(an_28, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_20, V.Undef, ((V)((10D * ToNum(k_1489)))))).End())), ((V)(0.5)))).S("</path><g transform=\"").V(Call(planeH_27, V.Undef, GetC(c_1484, "p", ref _ic1518[163]), ((V)(10.1)), ((V)(22D)), ((V)(12D)))).S("\">").V(InvokeC(Call(rep_22, V.Undef, ((V)(2D)), Fn((V _arrowThis1526, int _argc1519, V i_1525, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"2\" ry=\"2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.4\">").V(Call(an_28, V.Undef, ((V)("rx")), ((V)("1;7")), ((V)(1.4)), ((V)(((-ToNum(i_1525)) * 0.7))))).V(Call(an_28, V.Undef, ((V)("ry")), ((V)("1;7")), ((V)(1.4)), ((V)(((-ToNum(i_1525)) * 0.7))))).V(Call(an_28, V.Undef, ((V)("opacity")), ((V)("0.9;0")), ((V)(1.4)), ((V)(((-ToNum(i_1525)) * 0.7))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc1517[101], ((V)("")))).S("</g>").End())), ref _ic1518[164]);
return o_1488;
return default;
}, 1, "fx", true));
}, 0, "mossWall", true), Fn((V _arrowThis1533, int _argc1527, V _a1529, V _a1530, V _a1531, V _a1532, V[] _rest1528) => {
return Lit(ref _sh[92], _ln[92], ((V)(110D)), ((V)(90D)), Fn((V _arrowThis1541, int _argc1534, V P_1540, V _a1537, V _a1538, V _a1539, V[] _rest1535) => {
MC[] _mc1554 = _mc;
V o_1542 = default;
V R0_1543 = default;
o_1542 = Arr(Call(arcW_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(40D)), ((V)(7D)), ((V)(10D)), ((V)(0D)), ((V)((2D * PI_38))), ((V)("#8a8a84")), Call(cer_34, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(30D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(46D)), ((V)(7D)), ((V)("#3f8fb0")), Lit(ref _sh[86], _ln[86], ((V)(34D)), ((V)(30D)), ((V)(0.95)))));
R0_1543 = Call(rng_23, V.Undef, ((V)("koirock")));
Call(rep_22, V.Undef, ((V)(14D)), Fn((V _arrowThis1551, int _argc1544, V i_1550, V _a1547, V _a1548, V _a1549, V[] _rest1545) => {
MC[] _mc1553 = _mc;
double a_1552 = 0;
a_1552 = (((ToNum(i_1550) / 14D) * 2D) * PI_38);
PushC(o_1542, ref _mc1553[102], Call(ball_14, V.Undef, ((V)((FdLibm.Cos(a_1552) * 50D))), ((V)(8D)), ((V)((FdLibm.Sin(a_1552) * 38D))), ((V)((4D + (ToNum(Call(R0_1543, V.Undef)) * 2D)))), ((V)("#9a9a92")), Call(cer_34, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(0.55)), ((V)(4D)), ((V)(10D))))));
return default;
}, 1, "", true));
InvokeC(o_1542, "push", ref _mc1554[103], Call(ball_14, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((-4D))), ((V)(18D)), ((V)("#7a6a5a")), Lit(ref _sh[88], _ln[88], ((V)(0.9)), ((V)(6D)), ((V)(16D)))), Call(ball_14, V.Undef, ((V)((-8D))), ((V)(4D)), ((V)(2D)), ((V)(10D)), ((V)("#6a5a4a")), Lit(ref _sh[89], _ln[89], ((V)(5D)), ((V)(12D)))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(33D)), ((V)((-4D))), ((V)(16D)), ((V)("#4f8a36")), Lit(ref _sh[90], _ln[90], ((V)(0.14)), ((V)(3D)), ((V)(16D)))));
return o_1542;
return default;
}, 1, "build", true), Fn((V _arrowThis1562, int _argc1555, V c_1561, V _a1558, V _a1559, V _a1560, V[] _rest1556) => {
MC[] _mc1570 = _mc;
IC[] _ic1571 = _ic;
V E_1563 = default;
V o_1564 = default;
V p_1565 = default;
V k_1566 = default;
JsStrBuf f_1567 = null;
V w0_1568 = default;
V w1_1569 = default;
E_1563 = New(Flora_49, c_1561, Lit(ref _sh[91], _ln[91], ((V)((-1000000000D))), Arr(((V)(0D)), ((V)(36D)), ((V)((-4D)))), ((V)(0.5))));
Call(bonsai_58, V.Undef, E_1563, ((V)(0D)), ((V)(35D)), ((V)((-4D))), ((V)(0.85)), Call(R_1137, V.Undef));
o_1564 = InvokeC(E_1563, "out", ref _mc1570[104]);
p_1565 = GetC(c_1561, "p", ref _ic1571[165]);
k_1566 = GetC(c_1561, "k", ref _ic1571[166]);
f_1567 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)("#ff7a22")), ((V)(0D))), Arr(((V)("#ffffff")), ((V)(1D))), Arr(((V)("#ff9d4a")), ((V)(2D)))), "forEach", ref _mc1570[105], Fn((V _arrowThis1583, int _argc1572, V _a1574, V _a1575, V _a1576, V _a1577, V[] _rest1573) => {
V col_1580 = default;
V i_1582 = default;
{ V _t1578 = ListOf(_a1574);
{ V _t1579 = GetIdx(_t1578, 0D);
col_1580 = _t1579; }
{ V _t1581 = GetIdx(_t1578, 1D);
i_1582 = _t1581; }
}
f_1567.S("<g transform=\"").V(Call(planeH_27, V.Undef, p_1565, ((V)(7.1)))).S("\"><g><animateMotion dur=\"").N((9D + (ToNum(i_1582) * 2D))).S("s\" begin=\"").N(((-ToNum(i_1582)) * 3D)).S("s\" repeatCount=\"indefinite\" rotate=\"auto\" path=\"M36 0A36 26 0 1 1 -36 0A36 26 0 1 1 36 0\"/><path d=\"M-5 0Q-2 -2.4 2.6 -1.2Q5 0 2.6 1.2Q-2 2.4 -5 0L-7 -2L-6.6 0L-7 2Z\" fill=\"").V(col_1580).S("\" stroke=\"#b8501a\" stroke-width=\"0.3\"/><circle cx=\"-1\" cy=\"-0.6\" r=\"0.9\" fill=\"#ff5a1a\" opacity=\"").N((SEqN(i_1582, 1D) ? 0.9 : 0D)).S("\"/></g></g>");
return default;
}, 1, "", true));
w0_1568 = Call(p_1565, V.Undef, ((V)(10D)), ((V)(30D)), ((V)(8D)));
w1_1569 = Call(p_1565, V.Undef, ((V)(14D)), ((V)(7.2)), ((V)(14D)));
f_1567.S("<path d=\"M").V(Call(P2_25, V.Undef, w0_1568)).S("Q").V(Call(f1_20, V.Undef, Add(GetI(w0_1568, 0), ((V)((5D * ToNum(k_1566))))))).S(" ").V(Call(f1_20, V.Undef, Add(GetI(w0_1568, 1), ((V)((4D * ToNum(k_1566))))))).S(" ").V(Call(P2_25, V.Undef, w1_1569)).S("\" fill=\"none\" stroke=\"#d8f2ff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((1.6 * ToNum(k_1566)))))).S("\" stroke-dasharray=\"").V(Call(f1_20, V.Undef, ((V)((2D * ToNum(k_1566)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((1.2 * ToNum(k_1566)))))).S("\" opacity=\"0.85\">").V(Call(an_28, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_20, V.Undef, ((V)((10D * ToNum(k_1566)))))).End())), ((V)(0.5)))).S("</path>");
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis1591, int _argc1584, V i_1590, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
Tup q_1592 = default;
q_1592 = CallT(p_1565, V.Undef, ((V)(((-20D) + (ToNum(i_1590) * 10D)))), ((V)(9D)), ((V)((10D - (ToNum(i_1590) * 3D)))));
f_1567.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, q_1592.Get(0))).S("\" cy=\"").V(Call(f1_20, V.Undef, q_1592.Get(1))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((8D * ToNum(k_1566)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((3D * ToNum(k_1566)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_28, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, q_1592.Get(1))).S(";").V(Call(f1_20, V.Undef, ((V)((ToNum(q_1592.Get(1)) - (14D * ToNum(k_1566))))))).End())), ((V)(4D)), ((V)(((-ToNum(i_1590)) * 0.8))))).V(Call(an_28, V.Undef, ((V)("opacity")), ((V)("0;0.3;0")), ((V)(4D)), ((V)(((-ToNum(i_1590)) * 0.8))))).S("</ellipse>");
return default;
}, 1, "", true));
OpSetC(o_1564, "front", 0, ((V)(f_1567.Str)), ref _ic1571[167]);
return o_1564;
return default;
}, 1, "fx", true));
}, 0, "koi", true), Fn((V _arrowThis1599, int _argc1593, V _a1595, V _a1596, V _a1597, V _a1598, V[] _rest1594) => {
return Call(PT_67, V.Undef, Lit(ref _sh[98], _ln[98], ((V)(50D)), ((V)(40D)), FnTup((V _arrowThis1607, int _argc1600, V P_1606, V _a1603, V _a1604, V _a1605, V[] _rest1601) => {
return new Tup(Call(ball_14, V.Undef, ((V)(0D)), ((V)((-2D))), ((V)(0D)), ((V)(16D)), ((V)("#6a4a2a")), Lit(ref _sh[93], _ln[93], ((V)(0.3)), ((V)(4D)), ((V)(16D)), ((V)("paint")))), Call(box_12, V.Undef, ((V)(9D)), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(64D)), ((V)(2D)), ((V)("#b98a58")), Call(wd_33, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(0.4))))));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1615, int _argc1608, V c_1614, V _a1611, V _a1612, V _a1613, V[] _rest1609) => {
return Lit(ref _sh[95], _ln[95], Call(S0_68, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D))), Arr(((V)(0D)), ((V)(2D)), ((V)(0D))), ((V)(1.8)), ((V)(4.4)));
}, 1, "", true), Fn((V _arrowThis1623, int _argc1616, V E_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
MC[] _mc1626 = _mc;
V R0_1624 = default;
V T_1625 = default;
R0_1624 = Call(R_1137, V.Undef);
T_1625 = Arr(Arr(((V)(0D)), ((V)(2D)), ((V)(0D))), Arr(((V)(1D)), ((V)(22D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(44D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(64D)), ((V)(0D))), Arr(((V)(0D)), ((V)(74D)), ((V)(0D))));
InvokeC(E_1622, "stem", ref _mc1626[106], T_1625, ((V)(1.7)), ((V)(0.7)), ((V)("#8a6a4a")));
InvokeC(Arr(Arr(((V)(1D)), ((V)(0.6))), Arr(((V)(2D)), ((V)((-0.8)))), Arr(((V)(3D)), ((V)(0.4)))), "forEach", ref _mc1626[109], Fn((V _arrowThis1638, int _argc1627, V _a1629, V _a1630, V _a1631, V _a1632, V[] _rest1628) => {
MC[] _mc1641 = _mc;
V P_1639 = default;
V E2_1640 = default;
V j_1635 = default;
V a_1637 = default;
{ V _t1633 = ListOf(_a1629);
{ V _t1634 = GetIdx(_t1633, 0D);
j_1635 = _t1634; }
{ V _t1636 = GetIdx(_t1633, 1D);
a_1637 = _t1636; }
}
P_1639 = GetK(T_1625, j_1635);
E2_1640 = Arr(Add(GetI(P_1639, 0), ((V)((FdLibm.Cos(ToNum(a_1637)) * 12D)))), Add(GetI(P_1639, 1), ((V)(6D))), Add(GetI(P_1639, 2), ((V)((FdLibm.Sin(ToNum(a_1637)) * 6D)))));
InvokeC(E_1622, "stem", ref _mc1641[107], Arr(P_1639, E2_1640), ((V)(0.8)), ((V)(0.4)), ((V)("#8a6a4a")));
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis1649, int _argc1642, V i_1648, V _a1645, V _a1646, V _a1647, V[] _rest1643) => {
MC[] _mc1650 = _mc;
return InvokeC(E_1622, "leaf", ref _mc1650[108], Lit(ref _sh[96], _ln[96], E2_1640, Add(a_1637, ((V)(((ToNum(i_1648) - 1D) * 0.9)))), ((V)(0.2)), ((V)(6D)), ((V)(3.4)), ((V)(0.6)), ((V)("oval")), ((V)((LtN(Call(R0_1624, V.Undef), 0.3) ? "#c8b44a" : "#6fa84a"))), ((V)(1D)), ((V)(5D))));
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis1658, int _argc1651, V i_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
MC[] _mc1659 = _mc;
return InvokeC(E_1622, "leaf", ref _mc1659[110], Lit(ref _sh[97], _ln[97], GetI(T_1625, 4), ((V)((ToNum(i_1657) * 1.6))), ((V)(0.5)), ((V)(6D)), ((V)(3.6)), ((V)(0.4)), ((V)("oval")), ((V)("#7ab84e")), ((V)(1D)), ((V)(5D))));
}, 1, "", true));
InvokeC(Arr(((V)(30D)), ((V)(52D))), "forEach", ref _mc1626[114], Fn((V _arrowThis1667, int _argc1660, V y_1666, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
MC[] _mc1670 = _mc;
V a_1668 = default;
V b_1669 = default;
a_1668 = InvokeC(E_1622, "q", ref _mc1670[111], Arr(((V)(0D)), y_1666, ((V)(0D))));
b_1669 = InvokeC(E_1622, "q", ref _mc1670[112], Arr(((V)(9D)), y_1666, ((V)(0D))));
InvokeC(E_1622, "add", ref _mc1670[113], Call(dep_44, V.Undef, ((V)(5D)), y_1666, ((V)(1.2))), ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_25, V.Undef, a_1668)).S("L").V(Call(P2_25, V.Undef, b_1669)).S("\" stroke=\"#c9a873\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_25, V.Undef, a_1668)).S("L").V(Call(P2_25, V.Undef, b_1669)).S("\" stroke=\"#8a6a3a\" stroke-width=\"1.6\" stroke-dasharray=\"0.5 0.7\"/>").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true))));
}, 0, "sapling", true), Fn((V _arrowThis1677, int _argc1671, V _a1673, V _a1674, V _a1675, V _a1676, V[] _rest1672) => {
return Call(PT_67, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(80D)), ((V)(70D)), Fn((V _arrowThis1685, int _argc1678, V P_1684, V _a1681, V _a1682, V _a1683, V[] _rest1679) => {
MC[] _mc1696 = _mc;
V o_1686 = default;
o_1686 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(24D)), ((V)(26D)), ((V)("#9a6a3a")), Call(wd_33, V.Undef, Lit(ref _sh[99], _ln[99], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(13D)), ((V)(0D)), ((V)(1.04))), Arr(((V)(26D)), ((V)(0D)), ((V)(0.96))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24.6)), ((V)(0D)), ((V)(22.6)), ((V)(1.6)), ((V)("#4a3020")), Lit(ref _sh[100], _ln[100], ((V)(22D)), ((V)(1D)))));
InvokeC(Arr(((V)(4D)), ((V)(20D))), "forEach", ref _mc1696[116], Fn((V _arrowThis1694, int _argc1687, V y_1693, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
MC[] _mc1695 = _mc;
return PushC(o_1686, ref _mc1695[115], Call(arcW_16, V.Undef, ((V)(0D)), y_1693, ((V)(0D)), ((V)(25.2)), ((V)(25.2)), ((V)(1.2)), ((V)(2.4)), ((V)(0D)), ((V)((2D * PI_38))), ((V)("#4a4c52")), Call(mt_32, V.Undef, Lit(ref _sh[101], _ln[101], ((V)(24D))))));
}, 1, "", true));
return o_1686;
return default;
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1704, int _argc1697, V c_1703, V _a1700, V _a1701, V _a1702, V[] _rest1698) => {
return Lit(ref _sh[102], _ln[102], Call(S0_68, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D))), Arr(((V)(0D)), ((V)(26D)), ((V)(0D))), ((V)(0.8)));
}, 1, "", true), Fn((V _arrowThis1713, int _argc1705, V E_1711, V c_1712, V _a1709, V _a1710, V[] _rest1706) => {
MC[] _mc1729 = _mc;
V R0_1714 = default;
V pl_1715 = default;
JsStrBuf s_1716 = null;
R0_1714 = Call(R_1137, V.Undef);
pl_1715 = Arr();
s_1716 = new JsStrBuf("");
Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis1724, int _argc1717, V i_1723, V _a1720, V _a1721, V _a1722, V[] _rest1718) => {
MC[] _mc1728 = _mc;
double a_1725 = 0;
V q1_1726 = default;
V q2_1727 = default;
a_1725 = (((ToNum(i_1723) / 12D) * 2D) * PI_38);
q1_1726 = InvokeC(c_1712, "p", ref _mc1728[117], ((V)((FdLibm.Cos(a_1725) * 23.8))), ((V)(3D)), ((V)((FdLibm.Sin(a_1725) * 23.8))));
q2_1727 = InvokeC(c_1712, "p", ref _mc1728[118], ((V)((FdLibm.Cos(a_1725) * 24.8))), ((V)(24D)), ((V)((FdLibm.Sin(a_1725) * 24.8))));
if ((FdLibm.Sin((a_1725 + (PI_38 / 6D))) > (-0.2))) {
s_1716.S("<path d=\"M").V(Call(P2_25, V.Undef, q1_1726)).S("L").V(Call(P2_25, V.Undef, q2_1727)).S("\" stroke=\"#6a4422\" stroke-width=\"0.5\" opacity=\"0.7\"/>");
}
return default;
}, 1, "", true));
InvokeC(E_1711, "add", ref _mc1729[119], Call(dep_44, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(30D))), ((V)(s_1716.Str)), ((V)("f0")));
Invoke(E_1711, "stem", Arr(Arr(((V)(0D)), ((V)(26D)), ((V)(0D))), Arr(((V)(1D)), ((V)(40D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(52D)), ((V)(0D)))), ((V)(3D)), ((V)(2D)), ((V)("#7a5a3a")), Lit(ref _sh[103], _ln[103], ((V)(1D))));
InvokeC(Arr(Arr(((V)((-8D))), ((V)(50D)), ((V)(2D))), Arr(((V)(8D)), ((V)(54D)), ((V)((-2D)))), Arr(((V)(0D)), ((V)(62D)), ((V)(0D)))), "forEach", ref _mc1729[121], Fn((V _arrowThis1737, int _argc1730, V P_1736, V _a1733, V _a1734, V _a1735, V[] _rest1731) => {
MC[] _mc1738 = _mc;
return InvokeC(E_1711, "stem", ref _mc1738[120], Arr(Arr(((V)(0D)), ((V)(50D)), ((V)(0D))), P_1736), ((V)(1.6)), ((V)(1D)), ((V)("#7a5a3a")));
}, 1, "", true));
Invoke(E_1711, "clump", Arr(((V)(0D)), ((V)(64D)), ((V)(0D))), ((V)(26D)), ((V)(18D)), ((V)(22D)), ((V)(110D)), Lit(ref _sh[104], _ln[104], R0_1714, Arr(((V)("#2f6f2e")), ((V)("#3a7f34")), ((V)("#2a5f28"))), ((V)(6.4)), ((V)(3.4)), ((V)("oval")), ((V)(0.3)), ((V)(0.9)), ((V)(0D))));
Call(rep_22, V.Undef, ((V)(11D)), Fn((V _arrowThis1746, int _argc1739, V i_1745, V _a1742, V _a1743, V _a1744, V[] _rest1740) => {
MC[] _mc1750 = _mc;
double u_1747 = 0;
double v_1748 = 0;
V P_1749 = default;
u_1747 = ((ToNum(Call(R0_1714, V.Undef)) * 2D) * PI_38);
v_1748 = (0.4 + (ToNum(Call(R0_1714, V.Undef)) * 1.6));
P_1749 = Arr(((V)(((FdLibm.Sin(v_1748) * FdLibm.Cos(u_1747)) * 24D))), ((V)(((64D + (FdLibm.Cos(v_1748) * 16D)) - 4D))), ((V)(((FdLibm.Sin(v_1748) * FdLibm.Sin(u_1747)) * 20D))));
InvokeC(E_1711, "blob", ref _mc1750[122], P_1749, ((V)(3.2)), ((V)("#f2d23a")), Lit(ref _sh[105], _ln[105], ((V)(0.82)), ((V)(1D)), ((V)(1D)), ((V)(3D))));
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis1758, int _argc1751, V i_1757, V _a1754, V _a1755, V _a1756, V[] _rest1752) => {
MC[] _mc1759 = _mc;
return InvokeC(E_1711, "flower", ref _mc1759[123], Arr(((V)(((ToNum(Call(R0_1714, V.Undef)) - 0.5) * 40D))), ((V)((66D + (ToNum(Call(R0_1714, V.Undef)) * 14D)))), ((V)((10D + (ToNum(Call(R0_1714, V.Undef)) * 10D))))), ((V)(1.4)), ((V)("#ffffff")), Lit(ref _sh[106], _ln[106], ((V)("#f2c94c")), ((V)(4D))));
}, 1, "", true));
return default;
}, 2, "", true))));
}, 0, "lemon", true), Fn((V _arrowThis1766, int _argc1760, V _a1762, V _a1763, V _a1764, V _a1765, V[] _rest1761) => {
return Call(PT_67, V.Undef, Lit(ref _sh[112], _ln[112], ((V)(120D)), ((V)(90D)), FnTup((V _arrowThis1774, int _argc1767, V P_1773, V _a1770, V _a1771, V _a1772, V[] _rest1768) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(1.4)), ((V)("#5a3a20")), Lit(ref _sh[108], _ln[108], ((V)(22D)), ((V)(1D)), ((V)("paint")))));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1782, int _argc1775, V c_1781, V _a1778, V _a1779, V _a1780, V[] _rest1776) => {
return Lit(ref _sh[109], _ln[109], ((V)((-1000000000D))), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)(1D)), ((V)(6D)));
}, 1, "", true), Fn((V _arrowThis1791, int _argc1783, V E_1789, V c_1790, V _a1787, V _a1788, V[] _rest1784) => {
IC[] _ic1834 = _ic;
V R0_1792 = default;
V T_1793 = default;
JsStrBuf fp_1794 = null;
R0_1792 = Call(R_1137, V.Undef);
T_1793 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(2D)), ((V)(20D)), ((V)(0D))), Arr(((V)((-2D))), ((V)(42D)), ((V)(1D))), Arr(((V)(1D)), ((V)(62D)), ((V)(0D))), Arr(((V)(0D)), ((V)(74D)), ((V)(0D))));
Invoke(E_1789, "stem", T_1793, ((V)(5D)), ((V)(2.6)), ((V)("#5a3a2a")), Lit(ref _sh[110], _ln[110], ((V)(1D))));
Call(rep_22, V.Undef, ((V)(9D)), Fn((V _arrowThis1802, int _argc1795, V i_1801, V _a1798, V _a1799, V _a1800, V[] _rest1796) => {
MC[] _mc1808 = _mc;
double a_1803 = 0;
double cz_1804 = 0;
double sz_1805 = 0;
double r1_1806 = 0;
V pts_1807 = default;
a_1803 = ((ToNum(i_1801) * 0.7) + (ToNum(Call(R0_1792, V.Undef)) * 0.3));
cz_1804 = FdLibm.Cos(a_1803);
sz_1805 = FdLibm.Sin(a_1803);
r1_1806 = (22D + (ToNum(Call(R0_1792, V.Undef)) * 14D));
pts_1807 = Arr(GetI(T_1793, 3), Arr(((V)(((cz_1804 * r1_1806) * 0.6))), ((V)((84D + (ToNum(Call(R0_1792, V.Undef)) * 6D)))), ((V)(((sz_1805 * r1_1806) * 0.5)))), Arr(((V)((cz_1804 * r1_1806))), ((V)(76D)), ((V)(((sz_1805 * r1_1806) * 0.8)))), Arr(((V)((cz_1804 * (r1_1806 + 6D)))), ((V)((52D - (ToNum(Call(R0_1792, V.Undef)) * 8D)))), ((V)(((sz_1805 * (r1_1806 + 6D)) * 0.8)))), Arr(((V)((cz_1804 * (r1_1806 + 8D)))), ((V)((30D - (ToNum(Call(R0_1792, V.Undef)) * 10D)))), ((V)(((sz_1805 * (r1_1806 + 8D)) * 0.8)))));
InvokeC(E_1789, "stem", ref _mc1808[124], pts_1807, ((V)(1.8)), ((V)(0.5)), ((V)("#5a3a2a")));
{
double t_1809 = 0;
t_1809 = 0.25;
while (true) {
if (!((t_1809 < 1D))) break;
double j_1811 = 0;
double f_1812 = 0;
V P_1813 = default;
j_1811 = Min(3D, System.Math.Floor((t_1809 * 4D)));
f_1812 = ((t_1809 * 4D) - j_1811);
P_1813 = InvokeC(GetIdx(pts_1807, j_1811), "map", ref _mc1808[125], Fn((V _arrowThis1822, int _argc1814, V v0_1820, V k_1821, V _a1818, V _a1819, V[] _rest1815) => {
return Add(v0_1820, ((V)(((ToNum(GetK(GetIdx(pts_1807, (j_1811 + 1D)), k_1821)) - ToNum(v0_1820)) * f_1812))));
}, 2, "", true));
InvokeC(E_1789, "flower", ref _mc1808[126], Arr(Add(GetI(P_1813, 0), ((V)(((ToNum(Call(R0_1792, V.Undef)) - 0.5) * 3D)))), ((V)((ToNum(GetI(P_1813, 1)) - (ToNum(Call(R0_1792, V.Undef)) * 2D)))), Add(GetI(P_1813, 2), ((V)(((ToNum(Call(R0_1792, V.Undef)) - 0.5) * 3D))))), ((V)((2D + (ToNum(Call(R0_1792, V.Undef)) * 0.8)))), ((V)((LtN(Call(R0_1792, V.Undef), 0.5) ? "#f6b8cc" : "#fbd4e0"))), Lit(ref _sh[111], _ln[111], ((V)("#e06a8a")), ((V)((ToNum(Call(R0_1792, V.Undef)) * 70D)))));
t_1809 = (t_1809 + 0.07);
}
}
return default;
}, 1, "", true));
fp_1794 = new JsStrBuf("");
Call(rep_22, V.Undef, ((V)(10D)), Fn((V _arrowThis1830, int _argc1823, V i_1829, V _a1826, V _a1827, V _a1828, V[] _rest1824) => {
MC[] _mc1833 = _mc;
V q_1831 = default;
V d_1832 = default;
q_1831 = InvokeC(c_1790, "p", ref _mc1833[127], ((V)(((ToNum(Call(R0_1792, V.Undef)) - 0.5) * 70D))), ((V)(70D)), ((V)(((ToNum(Call(R0_1792, V.Undef)) - 0.5) * 40D))));
d_1832 = InvokeC(((V)((5D + (ToNum(Call(R0_1792, V.Undef)) * 4D)))), "toFixed", ref _mc1833[128], ((V)(1D)));
fp_1794.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetI(q_1831, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(q_1831, 1))).S("\" rx=\"1.4\" ry=\"0.9\" fill=\"#f6b8cc\">").V(Call(an_28, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(q_1831, 1))).S(";").V(Call(f1_20, V.Undef, Add(GetI(q_1831, 1), ((V)(80D))))).End())), d_1832, ((V)(((-ToNum(i_1829)) * 0.7))))).V(Call(an_28, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(q_1831, 0))).S(";").V(Call(f1_20, V.Undef, Add(GetI(q_1831, 0), ((V)(14D))))).S(";").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_1831, 0)) - 6D))))).End())), d_1832, ((V)(((-ToNum(i_1829)) * 0.7))))).V(Call(an_28, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), d_1832, ((V)(((-ToNum(i_1829)) * 0.7))))).S("</ellipse>");
return default;
}, 1, "", true));
SetC(E_1789, "over", ((V)(fp_1794.Str)), ref _ic1834[168]);
return default;
}, 2, "", true))));
}, 0, "cherry", true), Fn((V _arrowThis1841, int _argc1835, V _a1837, V _a1838, V _a1839, V _a1840, V[] _rest1836) => {
return Call(PT_67, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(120D)), ((V)(80D)), FnTup((V _arrowThis1849, int _argc1842, V P_1848, V _a1845, V _a1846, V _a1847, V[] _rest1843) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(34D)), ((V)(1.4)), ((V)("#7a6a4a")), Lit(ref _sh[113], _ln[113], ((V)(24D)), ((V)(24D)), ((V)(1D)), ((V)("paint")))));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1857, int _argc1850, V c_1856, V _a1853, V _a1854, V _a1855, V[] _rest1851) => {
return Lit(ref _sh[114], _ln[114], ((V)((-1000000000D))), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)(0.6)), ((V)(7D)));
}, 1, "", true), Fn((V _arrowThis1865, int _argc1858, V E_1864, V _a1861, V _a1862, V _a1863, V[] _rest1859) => {
MC[] _mc1881 = _mc;
V R0_1866 = default;
R0_1866 = Call(R_1137, V.Undef);
InvokeC(Arr(Arr(((V)(24D)), ((V)((-14D)))), Arr(((V)(38D)), ((V)((-4D))))), "forEach", ref _mc1881[130], Fn((V _arrowThis1879, int _argc1867, V _a1869, V i_1873, V _a1871, V _a1872, V[] _rest1868) => {
MC[] _mc1880 = _mc;
V x_1876 = default;
V z_1878 = default;
{ V _t1874 = ListOf(_a1869);
{ V _t1875 = GetIdx(_t1874, 0D);
x_1876 = _t1875; }
{ V _t1877 = GetIdx(_t1874, 1D);
z_1878 = _t1877; }
}
InvokeC(E_1864, "stem", ref _mc1880[129], Arr(Arr(x_1876, ((V)(0D)), z_1878), Arr(x_1876, ((V)(10D)), z_1878)), ((V)(2.6)), ((V)(2.2)), ((V)("#5a4a3a")));
Invoke(E_1864, "clump", Arr(x_1876, ((V)((50D + (ToNum(i_1873) * 6D)))), z_1878), ((V)(7.5)), ((V)((44D + (ToNum(i_1873) * 6D)))), ((V)(7.5)), ((V)(150D)), Lit(ref _sh[115], _ln[115], R0_1866, Arr(((V)("#2f4a2a")), ((V)("#3a5a32")), ((V)("#2a4026"))), ((V)(3.2)), ((V)(1.4)), ((V)("needle")), ((V)(0.1)), ((V)(1D))));
return default;
}, 2, "", true));
Call(olive_59, V.Undef, E_1864, ((V)((-14D))), ((V)(0D)), ((V)(8D)), ((V)(1.2)), R0_1866);
return default;
}, 1, "", true))));
}, 0, "grove", true), Fn((V _arrowThis1888, int _argc1882, V _a1884, V _a1885, V _a1886, V _a1887, V[] _rest1883) => {
return Call(PT_67, V.Undef, Lit(ref _sh[121], _ln[121], ((V)(140D)), ((V)(100D)), Fn((V _arrowThis1895, int _argc1889, V _a1891, V _a1892, V _a1893, V _a1894, V[] _rest1890) => {
return Lit(ref _sh[117], _ln[117], ((V)(70D)), ((V)(90D)), ((V)("url(#fwg)")));
}, 0, "glow", true), FnTup((V _arrowThis1903, int _argc1896, V P_1902, V _a1899, V _a1900, V _a1901, V[] _rest1897) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(1.4)), ((V)("#2a3a3a")), Lit(ref _sh[118], _ln[118], ((V)(24D)), ((V)(1D)), ((V)("paint")))));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1911, int _argc1904, V c_1910, V _a1907, V _a1908, V _a1909, V[] _rest1905) => {
return Lit(ref _sh[119], _ln[119], ((V)((-1000000000D))), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)(0.5)), ((V)(8D)));
}, 1, "", true), Fn((V _arrowThis1920, int _argc1912, V E_1918, V c_1919, V _a1916, V _a1917, V[] _rest1913) => {
IC[] _ic1934 = _ic;
V R0_1921 = default;
V T_1922 = default;
JsStrBuf m_1923 = null;
R0_1921 = Call(R_1137, V.Undef);
T_1922 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(3D)), ((V)(24D)), ((V)(0D))), Arr(((V)((-3D))), ((V)(50D)), ((V)(1D))), Arr(((V)(0D)), ((V)(74D)), ((V)(0D))), Arr(((V)(0D)), ((V)(88D)), ((V)(0D))));
Invoke(E_1918, "stem", T_1922, ((V)(9D)), ((V)(4D)), ((V)("#4a3a4a")), Lit(ref _sh[120], _ln[120], ((V)(1D))));
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis1931, int _argc1924, V i_1930, V _a1927, V _a1928, V _a1929, V[] _rest1925) => {
MC[] _mc1933 = _mc;
double a_1932 = 0;
a_1932 = (ToNum(i_1930) * 1.6);
InvokeC(E_1918, "stem", ref _mc1933[131], Arr(Arr(((V)(0D)), ((V)(2D)), ((V)(0D))), Arr(((V)((FdLibm.Cos(a_1932) * 12D))), ((V)((-1D))), ((V)((FdLibm.Sin(a_1932) * 9D))))), ((V)(4D)), ((V)(1.6)), ((V)("#4a3a4a")));
return default;
}, 1, "", true));
SetC(E_1918, "defs", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"fwg\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#7ff0ff\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#7ff0ff\" stop-opacity=\"0\"/></radialGradient>").V(Call(BLUR_31, V.Undef, ((V)("fwb")), ((V)(1.2)))).End())), ref _ic1934[169]);
Call(rep_22, V.Undef, ((V)(26D)), Fn((V _arrowThis1942, int _argc1935, V i_1941, V _a1938, V _a1939, V _a1940, V[] _rest1936) => {
MC[] _mc1951 = _mc;
double a_1943 = 0;
double r1_1944 = 0;
V top_1945 = default;
double len_1946 = 0;
V q0_1947 = default;
V q1_1948 = default;
V d_1949 = default;
JsStrBuf s_1950 = null;
a_1943 = ((ToNum(i_1941) * 2.4) + (ToNum(Call(R0_1921, V.Undef)) * 0.3));
r1_1944 = (18D + (ToNum(Call(R0_1921, V.Undef)) * 34D));
top_1945 = Arr(((V)((FdLibm.Cos(a_1943) * r1_1944))), ((V)(((92D - (r1_1944 * 0.25)) + (ToNum(Call(R0_1921, V.Undef)) * 6D)))), ((V)(((FdLibm.Sin(a_1943) * r1_1944) * 0.7))));
InvokeC(E_1918, "stem", ref _mc1951[132], Arr(GetI(T_1922, 3), Arr(((V)((ToNum(GetI(top_1945, 0)) * 0.5))), Add(GetI(top_1945, 1), ((V)(8D))), ((V)((ToNum(GetI(top_1945, 2)) * 0.5)))), top_1945), ((V)(1.4)), ((V)(0.6)), ((V)("#4a3a4a")));
len_1946 = (40D + (ToNum(Call(R0_1921, V.Undef)) * 34D));
q0_1947 = InvokeC(E_1918, "q", ref _mc1951[133], top_1945);
q1_1948 = InvokeC(E_1918, "q", ref _mc1951[134], Arr(((V)((ToNum(GetI(top_1945, 0)) * 1.08))), ((V)((ToNum(GetI(top_1945, 1)) - len_1946))), ((V)((ToNum(GetI(top_1945, 2)) * 1.08)))));
d_1949 = InvokeC(((V)((2.4 + (ToNum(Call(R0_1921, V.Undef)) * 2D)))), "toFixed", ref _mc1951[135], ((V)(1D)));
s_1950 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_25, V.Undef, q0_1947)).S("Q").V(Call(f1_20, V.Undef, Add(GetI(q0_1947, 0), ((V)(((ToNum(Call(R0_1921, V.Undef)) - 0.5) * 6D)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(GetI(q0_1947, 1), GetI(q1_1948, 1))) / 2D))))).S(" ").V(Call(P2_25, V.Undef, q1_1948)).S("\" fill=\"none\" stroke=\"#7ff0ff\" stroke-width=\"2.6\" opacity=\"0.35\" filter=\"url(#fwb)\">").V(Call(an_28, V.Undef, ((V)("opacity")), ((V)("0.2;0.55;0.2")), d_1949, ((V)(((-ToNum(i_1941)) * 0.3))))).S("</path><path d=\"M").V(Call(P2_25, V.Undef, q0_1947)).S("Q").V(Call(f1_20, V.Undef, Add(GetI(q0_1947, 0), ((V)(((ToNum(Call(R0_1921, V.Undef)) - 0.5) * 6D)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(GetI(q0_1947, 1), GetI(q1_1948, 1))) / 2D))))).S(" ").V(Call(P2_25, V.Undef, q1_1948)).S("\" fill=\"none\" stroke=\"#c9fbff\" stroke-width=\"0.7\" stroke-dasharray=\"1.6 1.2\"/>").End());
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis1959, int _argc1952, V j_1958, V _a1955, V _a1956, V _a1957, V[] _rest1953) => {
double t_1960 = 0;
t_1960 = (ToNum(Add(j_1958, ((V)(1D)))) / 6D);
s_1950.S("<ellipse cx=\"").V(Call(f1_20, V.Undef, Add(GetI(q0_1947, 0), ((V)(((ToNum(GetI(q1_1948, 0)) - ToNum(GetI(q0_1947, 0))) * t_1960)))))).S("\" cy=\"").V(Call(f1_20, V.Undef, Add(GetI(q0_1947, 1), ((V)(((ToNum(GetI(q1_1948, 1)) - ToNum(GetI(q0_1947, 1))) * t_1960)))))).S("\" rx=\"1.4\" ry=\"0.7\" fill=\"").S((NumTruthy((ToNum(j_1958) % 2D)) ? "#7ff0ff" : "#b8ffcf")).S("\">").V(Call(an_28, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.4")), d_1949, ((V)((((-ToNum(j_1958)) * 0.4) - (ToNum(i_1941) * 0.2)))))).S("</ellipse>");
return default;
}, 1, "", true));
InvokeC(E_1918, "add", ref _mc1951[136], ((V)((ToNum(CallSpread1(dep_44, V.Undef, top_1945)) - 2D))), ((V)(s_1950.Str)));
return default;
}, 1, "", true));
m_1923 = new JsStrBuf("");
Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis1968, int _argc1961, V i_1967, V _a1964, V _a1965, V _a1966, V[] _rest1962) => {
MC[] _mc1971 = _mc;
V q_1969 = default;
V d_1970 = default;
q_1969 = InvokeC(c_1919, "p", ref _mc1971[137], ((V)(((ToNum(Call(R0_1921, V.Undef)) - 0.5) * 100D))), ((V)(4D)), ((V)(((ToNum(Call(R0_1921, V.Undef)) - 0.5) * 50D))));
d_1970 = InvokeC(((V)((4D + (ToNum(Call(R0_1921, V.Undef)) * 3D)))), "toFixed", ref _mc1971[138], ((V)(1D)));
m_1923.S("<circle cx=\"").V(Call(f1_20, V.Undef, GetI(q_1969, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(q_1969, 1))).S("\" r=\"0.9\" fill=\"#c9fbff\">").V(Call(an_28, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, GetI(q_1969, 1))).S(";").V(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_1969, 1)) - 90D))))).End())), d_1970, ((V)(((-ToNum(i_1967)) * 0.6))))).V(Call(an_28, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_1970, ((V)(((-ToNum(i_1967)) * 0.6))))).S("</circle>");
return default;
}, 1, "", true));
SetC(E_1918, "over", ((V)(m_1923.Str)), ref _ic1934[170]);
return default;
}, 2, "", true))));
}, 0, "willow", true), Fn((V _arrowThis1978, int _argc1972, V _a1974, V _a1975, V _a1976, V _a1977, V[] _rest1973) => {
return Call(PT_67, V.Undef, Lit(ref _sh[127], _ln[127], ((V)(56D)), ((V)(50D)), FnTup((V _arrowThis1986, int _argc1979, V P_1985, V _a1982, V _a1983, V _a1984, V[] _rest1980) => {
return new Tup(Call(arcW_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(22D)), ((V)(7D)), ((V)(10D)), ((V)(0D)), ((V)((2D * PI_38))), ((V)("#2a2b2e")), Lit(ref _sh[122], _ln[122], ((V)(28D)), ((V)("paint")))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(15.6)), ((V)(6.6)), ((V)("#4a3020")), Lit(ref _sh[123], _ln[123], ((V)(22D)), ((V)(1D)))));
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis1994, int _argc1987, V c_1993, V _a1990, V _a1991, V _a1992, V[] _rest1988) => {
return Lit(ref _sh[124], _ln[124], Call(S0_68, V.Undef, ((V)(0D)), ((V)(9D)), ((V)(0D))), Arr(((V)(0D)), ((V)(9D)), ((V)(0D))), ((V)(1.2)));
}, 1, "", true), Fn((V _arrowThis2003, int _argc1995, V E_2001, V c_2002, V _a1999, V _a2000, V[] _rest1996) => {
MC[] _mc2018 = _mc;
V R0_2004 = default;
JsStrBuf t_2005 = null;
R0_2004 = Call(R_1137, V.Undef);
t_2005 = new JsStrBuf("");
Call(rep_22, V.Undef, ((V)(28D)), Fn((V _arrowThis2013, int _argc2006, V i_2012, V _a2009, V _a2010, V _a2011, V[] _rest2007) => {
MC[] _mc2017 = _mc;
double a_2014 = 0;
V q1_2015 = default;
V q2_2016 = default;
a_2014 = (((ToNum(i_2012) / 28D) * 2D) * PI_38);
if ((FdLibm.Sin((a_2014 + (PI_38 / 6D))) < (-0.1))) {
return default;
}
q1_2015 = InvokeC(c_2002, "p", ref _mc2017[139], ((V)((FdLibm.Cos(a_2014) * 22.2))), ((V)(1.4)), ((V)((FdLibm.Sin(a_2014) * 22.2))));
q2_2016 = InvokeC(c_2002, "p", ref _mc2017[140], ((V)((FdLibm.Cos(a_2014) * 22.2))), ((V)(8.6)), ((V)((FdLibm.Sin(a_2014) * 22.2))));
t_2005.S("<path d=\"M").V(Call(P2_25, V.Undef, q1_2015)).S("L").V(Call(P2_25, V.Undef, q2_2016)).S("\" stroke=\"#141416\" stroke-width=\"1.1\"/>");
return default;
}, 1, "", true));
InvokeC(E_2001, "add", ref _mc2018[141], Call(dep_44, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(24D))), ((V)(t_2005.Str)), ((V)("f0")));
InvokeC(Arr(Arr(((V)((-7D))), ((V)((-4D)))), Arr(((V)(6D)), ((V)((-6D)))), Arr(((V)(0D)), ((V)(6D))), Arr(((V)((-8D))), ((V)(7D))), Arr(((V)(9D)), ((V)(5D)))), "forEach", ref _mc2018[145], Fn((V _arrowThis2031, int _argc2019, V _a2021, V i_2025, V _a2023, V _a2024, V[] _rest2020) => {
MC[] _mc2042 = _mc;
V top_2032 = default;
V x_2028 = default;
V z_2030 = default;
{ V _t2026 = ListOf(_a2021);
{ V _t2027 = GetIdx(_t2026, 0D);
x_2028 = _t2027; }
{ V _t2029 = GetIdx(_t2026, 1D);
z_2030 = _t2029; }
}
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis2040, int _argc2033, V j_2039, V _a2036, V _a2037, V _a2038, V[] _rest2034) => {
MC[] _mc2041 = _mc;
return InvokeC(E_2001, "leaf", ref _mc2041[142], Lit(ref _sh[125], _ln[125], Arr(x_2028, ((V)(9D)), z_2030), ((V)((ToNum(j_2039) * 1.3))), ((V)(0.6)), ((V)(5.4)), ((V)(3D)), ((V)(0.5)), ((V)("lance")), ((V)("#4f8a36")), ((V)(1D)), ((V)(4D))));
}, 1, "", true));
top_2032 = Arr(x_2028, ((V)((17D + (ToNum(Call(R0_2004, V.Undef)) * 4D)))), z_2030);
InvokeC(E_2001, "stem", ref _mc2042[143], Arr(Arr(x_2028, ((V)(9D)), z_2030), top_2032), ((V)(0.6)), ((V)(0.5)), ((V)("#4f8a36")));
InvokeC(E_2001, "flower", ref _mc2042[144], top_2032, ((V)(3D)), GetIdx(Arr(((V)("#ff9d2a")), ((V)("#ffc23a")), ((V)("#f2732a"))), (ToNum(i_2025) % 3D)), Lit(ref _sh[126], _ln[126], ((V)(9D)), ((V)(0.34)), ((V)("#a8501a"))));
return default;
}, 2, "", true));
return default;
}, 2, "", true))));
}, 0, "tire", true), Fn((V _arrowThis2049, int _argc2043, V _a2045, V _a2046, V _a2047, V _a2048, V[] _rest2044) => {
return Call(PT_67, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(110D)), ((V)(64D)), Fn((V _arrowThis2057, int _argc2050, V P_2056, V _a2053, V _a2054, V _a2055, V[] _rest2051) => {
MC[] _mc2084 = _mc;
V o_2058 = default;
o_2058 = Arr();
InvokeC(Arr(Arr(((V)(0D)), ((V)(26.5)), ((V)(100D)), ((V)(4D))), Arr(((V)(0D)), ((V)((-26.5))), ((V)(100D)), ((V)(4D)))), "forEach", ref _mc2084[147], Fn((V _arrowThis2074, int _argc2059, V _a2061, V _a2062, V _a2063, V _a2064, V[] _rest2060) => {
V x_2067 = default;
V z_2069 = default;
V w_2071 = default;
V d_2073 = default;
{ V _t2065 = ListOf(_a2061);
{ V _t2066 = GetIdx(_t2065, 0D);
x_2067 = _t2066; }
{ V _t2068 = GetIdx(_t2065, 1D);
z_2069 = _t2068; }
{ V _t2070 = GetIdx(_t2065, 2D);
w_2071 = _t2070; }
{ V _t2072 = GetIdx(_t2065, 3D);
d_2073 = _t2072; }
}
return Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis2082, int _argc2075, V j_2081, V _a2078, V _a2079, V _a2080, V[] _rest2076) => {
MC[] _mc2083 = _mc;
return PushC(o_2058, ref _mc2083[146], Call(box_12, V.Undef, x_2067, ((V)((ToNum(j_2081) * 7.4))), z_2069, w_2071, ((V)(7D)), d_2073, ((V)((NumTruthy((ToNum(j_2081) % 2D)) ? "#b8693f" : "#c8794a"))), Call(wd_33, V.Undef, Lit(ref _sh[128], _ln[128], ((V)(0.6))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-48D))), ((V)(48D))), "forEach", ref _mc2084[149], Fn((V _arrowThis2092, int _argc2085, V x_2091, V _a2088, V _a2089, V _a2090, V[] _rest2086) => {
return Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis2100, int _argc2093, V j_2099, V _a2096, V _a2097, V _a2098, V[] _rest2094) => {
MC[] _mc2101 = _mc;
return PushC(o_2058, ref _mc2101[148], Call(box_12, V.Undef, x_2091, ((V)((ToNum(j_2099) * 7.4))), ((V)(0D)), ((V)(4D)), ((V)(7D)), ((V)(49D)), ((V)((NumTruthy((ToNum(j_2099) % 2D)) ? "#b8693f" : "#c8794a"))), Call(wd_33, V.Undef, Lit(ref _sh[129], _ln[129], ((V)(0.6))))));
}, 1, "", true));
}, 1, "", true));
PushC(o_2058, ref _mc2084[150], Call(box_12, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(0D)), ((V)(92D)), ((V)(2.6)), ((V)(49D)), ((V)("#4a3020")), Lit(ref _sh[130], _ln[130], ((V)(1D)), ((V)(1D)))));
InvokeC(Arr(((V)((-48D))), ((V)(48D))), "forEach", ref _mc2084[153], Fn((V _arrowThis2109, int _argc2102, V x_2108, V _a2105, V _a2106, V _a2107, V[] _rest2103) => {
MC[] _mc2119 = _mc;
return InvokeC(Arr(((V)((-26.5))), ((V)(26.5))), "forEach", ref _mc2119[152], Fn((V _arrowThis2117, int _argc2110, V z_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
MC[] _mc2118 = _mc;
return PushC(o_2058, ref _mc2118[151], Call(box_12, V.Undef, x_2108, ((V)(0D)), z_2116, ((V)(5D)), ((V)(23.6)), ((V)(5D)), ((V)("#9a5a32")), Call(wd_33, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(0.8))))));
}, 1, "", true));
}, 1, "", true));
return o_2058;
return default;
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis2127, int _argc2120, V c_2126, V _a2123, V _a2124, V _a2125, V[] _rest2121) => {
return Lit(ref _sh[132], _ln[132], Call(S0_68, V.Undef, ((V)(0D)), ((V)(20.6)), ((V)(0D))), Arr(((V)(0D)), ((V)(20.6)), ((V)(0D))), ((V)(0.9)));
}, 1, "", true), Fn((V _arrowThis2136, int _argc2128, V E_2134, V c_2135, V _a2132, V _a2133, V[] _rest2129) => {
MC[] _mc2148 = _mc;
V R0_2137 = default;
V T_2138 = default;
R0_2137 = Call(R_1137, V.Undef);
InvokeC(Arr(((V)((-32D))), ((V)((-14D)))), "forEach", ref _mc2148[154], Fn((V _arrowThis2147, int _argc2139, V x_2145, V i_2146, V _a2143, V _a2144, V[] _rest2140) => {
return Call(lettuce_63, V.Undef, E_2134, x_2145, ((V)(20.6)), ((V)((8D - (ToNum(i_2146) * 14D)))), ((V)(1D)), R0_2137, (Truthy(i_2146) ? ((V)("#8fc23a")) : V.Null));
}, 2, "", true));
InvokeC(Arr(((V)(2D)), ((V)(10D)), ((V)(18D))), "forEach", ref _mc2148[155], Fn((V _arrowThis2157, int _argc2149, V x_2155, V i_2156, V _a2153, V _a2154, V[] _rest2150) => {
return Call(carrot_64, V.Undef, E_2134, x_2155, ((V)(20.6)), ((V)(((ToNum(i_2156) - 1D) * 12D))), ((V)(1D)), R0_2137);
}, 2, "", true));
T_2138 = Arr(Arr(((V)(34D)), ((V)(20.6)), ((V)(0D))), Arr(((V)(34D)), ((V)(34D)), ((V)(0D))), Arr(((V)(34D)), ((V)(48D)), ((V)(1D))));
InvokeC(E_2134, "stem", ref _mc2148[156], T_2138, ((V)(1.2)), ((V)(0.8)), ((V)("#4f8a36")));
Call(rep_22, V.Undef, ((V)(10D)), Fn((V _arrowThis2165, int _argc2158, V i_2164, V _a2161, V _a2162, V _a2163, V[] _rest2159) => {
MC[] _mc2166 = _mc;
return InvokeC(E_2134, "leaf", ref _mc2166[157], Lit(ref _sh[133], _ln[133], GetIdx(T_2138, (1D + (ToNum(i_2164) % 2D))), ((V)((ToNum(i_2164) * 1.3))), ((V)(0.3)), ((V)(8D)), ((V)(3.6)), ((V)(0.5)), ((V)("lance")), ((V)("#4a8a34")), ((V)(1D)), ((V)(5D))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(36D)), ((V)(5D))), Arr(((V)(38D)), ((V)(30D)), ((V)(4D))), Arr(((V)(36D)), ((V)(42D)), ((V)((-4D)))), Arr(((V)(30D)), ((V)(28D)), ((V)((-3D))))), "forEach", ref _mc2148[159], Fn((V _arrowThis2174, int _argc2167, V P_2173, V _a2170, V _a2171, V _a2172, V[] _rest2168) => {
MC[] _mc2175 = _mc;
return InvokeC(E_2134, "blob", ref _mc2175[158], P_2173, ((V)(2.6)), ((V)("#d9363b")), Lit(ref _sh[134], _ln[134], ((V)(1D)), ((V)(4D))));
}, 1, "", true));
InvokeC(Arr(((V)(26D)), ((V)(38D)), ((V)(50D))), "forEach", ref _mc2148[162], Fn((V _arrowThis2184, int _argc2176, V y_2182, V i_2183, V _a2180, V _a2181, V[] _rest2177) => {
MC[] _mc2187 = _mc;
IC[] _ic2188 = _ic;
V g_2185 = default;
V k_2186 = default;
g_2185 = InvokeC(c_2135, "p", ref _mc2187[160], ((V)(34D)), y_2182, ((V)(0D)));
k_2186 = GetC(c_2135, "k", ref _ic2188[171]);
InvokeC(E_2134, "add", ref _mc2187[161], Call(dep_44, V.Undef, ((V)(34D)), y_2182, ((V)(8D))), ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_20, V.Undef, GetI(g_2185, 0))).S("\" cy=\"").V(Call(f1_20, V.Undef, GetI(g_2185, 1))).S("\" rx=\"").N((ToNum(Call(f1_20, V.Undef, ((V)((9D - (ToNum(i_2183) * 1.5)))))) * ToNum(k_2186))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((((9D - (ToNum(i_2183) * 1.5)) * 0.45) * ToNum(k_2186)))))).S("\" fill=\"none\" stroke=\"#9aa3a8\" stroke-width=\"0.6\"/>").End())));
return default;
}, 2, "", true));
return default;
}, 2, "", true))));
}, 0, "cedarBed", true), Fn((V _arrowThis2195, int _argc2189, V _a2191, V _a2192, V _a2193, V _a2194, V[] _rest2190) => {
return Call(PT_67, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(60D)), ((V)(60D)), Fn((V _arrowThis2203, int _argc2196, V P_2202, V _a2199, V _a2200, V _a2201, V[] _rest2197) => {
return new ArrBuilder().Spread(Call(potT_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(14D)), ((V)("#c8693f")), Lit(ref _sh[136], _ln[136], ((V)(0.8)), ((V)(3D))))).Spread(Call(lift_53, V.Undef, Call(potT_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(15D)), ((V)(13D)), ((V)("#c8693f")), Lit(ref _sh[137], _ln[137], ((V)(0.8)), ((V)(3D)))), ((V)(14D)))).Spread(Call(lift_53, V.Undef, Call(potT_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(12D)), ((V)("#c8693f")), Lit(ref _sh[138], _ln[138], ((V)(0.8)), ((V)(2.4)))), ((V)(27D)))).V;
}, 1, "build", true), Call(FL_51, V.Undef, Fn((V _arrowThis2211, int _argc2204, V c_2210, V _a2207, V _a2208, V _a2209, V[] _rest2205) => {
return Lit(ref _sh[139], _ln[139], Call(S0_68, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D))), Arr(((V)(0D)), ((V)(14D)), ((V)(0D))), ((V)(0.7)));
}, 1, "", true), Fn((V _arrowThis2219, int _argc2212, V E_2218, V _a2215, V _a2216, V _a2217, V[] _rest2213) => {
MC[] _mc2278 = _mc;
V R0_2220 = default;
R0_2220 = Call(R_1137, V.Undef);
Call(rep_22, V.Undef, ((V)(10D)), Fn((V _arrowThis2228, int _argc2221, V i_2227, V _a2224, V _a2225, V _a2226, V[] _rest2222) => {
MC[] _mc2240 = _mc;
double a_2229 = 0;
V P_2230 = default;
a_2229 = (((ToNum(i_2227) / 10D) * 2D) * PI_38);
P_2230 = Arr(((V)((FdLibm.Cos(a_2229) * 18D))), ((V)(14.6)), ((V)((FdLibm.Sin(a_2229) * 18D))));
if (NumTruthy((ToNum(i_2227) % 2D))) {
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis2238, int _argc2231, V j_2237, V _a2234, V _a2235, V _a2236, V[] _rest2232) => {
MC[] _mc2239 = _mc;
return InvokeC(E_2218, "leaf", ref _mc2239[163], Lit(ref _sh[140], _ln[140], P_2230, ((V)((a_2229 + ((ToNum(j_2237) - 1D) * 0.7)))), ((V)(0.2)), ((V)(5D)), ((V)(4D)), ((V)(0.6)), ((V)("oval")), ((V)("#3f8a34")), ((V)(1D)), ((V)(4D))));
}, 1, "", true));
InvokeC(E_2218, "stem", ref _mc2240[164], Arr(P_2230, Arr(((V)((ToNum(GetI(P_2230, 0)) * 1.25))), ((V)(8D)), ((V)((ToNum(GetI(P_2230, 2)) * 1.25))))), ((V)(0.4)), ((V)(0.3)), ((V)("#5a8a3a")));
InvokeC(E_2218, "blob", ref _mc2240[165], Arr(((V)((ToNum(GetI(P_2230, 0)) * 1.27))), ((V)(5.4)), ((V)((ToNum(GetI(P_2230, 2)) * 1.27)))), ((V)(2.2)), ((V)("#d9283b")), Lit(ref _sh[141], _ln[141], ((V)(0.85)), ((V)(1D)), ((V)(3D))));
} else {
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis2248, int _argc2241, V j_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
MC[] _mc2249 = _mc;
return InvokeC(E_2218, "leaf", ref _mc2249[166], Lit(ref _sh[142], _ln[142], P_2230, ((V)((a_2229 + ((ToNum(j_2247) - 2D) * 0.4)))), ((V)(0.9)), ((V)(8D)), ((V)(1D)), ((V)(0.2)), ((V)("needle")), ((V)("#5a7a4a")), ((V)(1D)), ((V)(3D))));
}, 1, "", true));
}
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis2257, int _argc2250, V i_2256, V _a2253, V _a2254, V _a2255, V[] _rest2251) => {
double a_2258 = 0;
V P_2259 = default;
a_2258 = ((((ToNum(i_2256) / 6D) * 2D) * PI_38) + 0.4);
P_2259 = Arr(((V)((FdLibm.Cos(a_2258) * 11D))), ((V)(27.6)), ((V)((FdLibm.Sin(a_2258) * 11D))));
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis2267, int _argc2260, V j_2266, V _a2263, V _a2264, V _a2265, V[] _rest2261) => {
MC[] _mc2268 = _mc;
return InvokeC(E_2218, "leaf", ref _mc2268[167], Lit(ref _sh[143], _ln[143], P_2259, ((V)((a_2258 + ((ToNum(j_2266) - 1D) * 0.8)))), ((V)(0.4)), ((V)(5.6)), ((V)(3.6)), ((V)(0.4)), ((V)("oval")), ((V)("#5ab83a")), ((V)(1D)), ((V)(4D))));
}, 1, "", true));
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(9D)), Fn((V _arrowThis2276, int _argc2269, V i_2275, V _a2272, V _a2273, V _a2274, V[] _rest2270) => {
MC[] _mc2277 = _mc;
return InvokeC(E_2218, "leaf", ref _mc2277[168], Lit(ref _sh[144], _ln[144], Arr(((V)(0D)), ((V)(39.6)), ((V)(0D))), ((V)((ToNum(i_2275) * 0.7))), ((V)(1D)), ((V)(9D)), ((V)(1.6)), ((V)(0.15)), ((V)("needle")), ((V)("#4a6a3a")), ((V)(1D)), ((V)(4D))));
}, 1, "", true));
InvokeC(E_2218, "flower", ref _mc2278[169], Arr(((V)(4D)), ((V)(30D)), ((V)(9D))), ((V)(1.6)), ((V)("#ffffff")), Lit(ref _sh[145], _ln[145], ((V)("#f2c94c")), ((V)(3D))));
return default;
}, 1, "", true))));
}, 0, "tower", true), Fn((V _arrowThis2285, int _argc2279, V _a2281, V _a2282, V _a2283, V _a2284, V[] _rest2280) => {
V HG_2286 = default;
V hedges_2287 = default;
HG_2286 = ((V)("#3f6a32"));
hedges_2287 = Arr(Arr(((V)((-40D))), ((V)(20D)), ((V)(30D)), ((V)(5D))), Arr(((V)(0D)), ((V)(20D)), ((V)(30D)), ((V)(5D))), Arr(((V)(40D)), ((V)(20D)), ((V)(30D)), ((V)(5D))), Arr(((V)((-40D))), ((V)((-16D))), ((V)(30D)), ((V)(5D))), Arr(((V)(40D)), ((V)((-16D))), ((V)(30D)), ((V)(5D))), Arr(((V)((-55D))), ((V)(2D)), ((V)(5D)), ((V)(31D))), Arr(((V)(55D)), ((V)(2D)), ((V)(5D)), ((V)(31D))), Arr(((V)((-25D))), ((V)(2D)), ((V)(5D)), ((V)(31D))), Arr(((V)(25D)), ((V)(2D)), ((V)(5D)), ((V)(31D))));
return Lit(ref _sh[153], _ln[153], ((V)(130D)), ((V)(76D)), FnTup((V _arrowThis2295, int _argc2288, V P_2294, V _a2291, V _a2292, V _a2293, V[] _rest2289) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(124D)), ((V)(1.4)), ((V)(70D)), ((V)("#d8cdb8")), Call(pt_35, V.Undef, Lit(ref _sh[147], _ln[147], ((V)(3D))))));
}, 1, "build", true), Arr(Lit(ref _sh[150], _ln[150], Fn((V _arrowThis2303, int _argc2296, V P_2302, V _a2299, V _a2300, V _a2301, V[] _rest2297) => {
MC[] _mc2320 = _mc;
return InvokeC(InvokeC(hedges_2287, "map", ref _mc2320[170], Fn((V _arrowThis2319, int _argc2304, V _a2306, V _a2307, V _a2308, V _a2309, V[] _rest2305) => {
V x_2312 = default;
V z_2314 = default;
V w_2316 = default;
V d_2318 = default;
{ V _t2310 = ListOf(_a2306);
{ V _t2311 = GetIdx(_t2310, 0D);
x_2312 = _t2311; }
{ V _t2313 = GetIdx(_t2310, 1D);
z_2314 = _t2313; }
{ V _t2315 = GetIdx(_t2310, 2D);
w_2316 = _t2315; }
{ V _t2317 = GetIdx(_t2310, 3D);
d_2318 = _t2317; }
}
return Call(box_12, V.Undef, x_2312, ((V)(1.4)), z_2314, w_2316, ((V)(9D)), d_2318, HG_2286, Lit(ref _sh[149], _ln[149], ((V)(2.4)), ((V)(1.6)), ((V)(1D)), ((V)("fab"))));
}, 1, "", true)), "concat", ref _mc2320[171], Arr(Call(ball_14, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(2D)), ((V)(6D)), HG_2286, Lit(ref _sh[148], _ln[148], ((V)(1.4)), ((V)(1D)), ((V)("fab")), ((V)(6D)), ((V)(14D))))));
}, 1, "build", true), Fn((V _arrowThis2329, int _argc2321, V p_2327, V s_2328, V _a2325, V _a2326, V[] _rest2322) => {
MC[] _mc2330 = _mc;
return InvokeC(H3_21, "tex", ref _mc2330[172], s_2328, Arr(Arr(((V)("fleaf")), ((V)(0.75)))));
}, 2, "wrap", true))), Call(FL_51, V.Undef, Fn((V _arrowThis2338, int _argc2331, V c_2337, V _a2334, V _a2335, V _a2336, V[] _rest2332) => {
return Lit(ref _sh[151], _ln[151], Call(S0_68, V.Undef, ((V)(0D)), ((V)(10D)), ((V)((-12D)))), Arr(((V)(0D)), ((V)(1D)), ((V)((-28D)))), ((V)(0.3)));
}, 1, "", true), Fn((V _arrowThis2347, int _argc2339, V E_2345, V c_2346, V _a2343, V _a2344, V[] _rest2340) => {
MC[] _mc2361 = _mc;
IC[] _ic2351 = _ic;
V R0_2348 = default;
V ap_2349 = default;
V rp_2350 = default;
R0_2348 = Call(R_1137, V.Undef);
SetC(E_2345, "defs", ((V)("<pattern id=\"fleaf\" width=\"3.1\" height=\"2.7\" patternUnits=\"userSpaceOnUse\"><ellipse cx=\"0.8\" cy=\"0.7\" rx=\"0.75\" ry=\"0.42\" fill=\"#8fc86a\" opacity=\"0.45\" transform=\"rotate(-25 0.8 0.7)\"/><ellipse cx=\"2.3\" cy=\"1.9\" rx=\"0.75\" ry=\"0.42\" fill=\"#1f3a1a\" opacity=\"0.3\" transform=\"rotate(30 2.3 1.9)\"/><ellipse cx=\"1.6\" cy=\"2.4\" rx=\"0.5\" ry=\"0.3\" fill=\"#6fae46\" opacity=\"0.4\"/></pattern>")), ref _ic2351[172]);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2361[174], Fn((V _arrowThis2359, int _argc2352, V sg_2358, V _a2355, V _a2356, V _a2357, V[] _rest2353) => {
MC[] _mc2360 = _mc;
return InvokeC(E_2345, "stem", ref _mc2360[173], Arr(Arr(((V)((ToNum(sg_2358) * 22D))), ((V)(1D)), ((V)((-30D)))), Arr(((V)((ToNum(sg_2358) * 22D))), ((V)(52D)), ((V)((-30D))))), ((V)(1.2)), ((V)(1.2)), ((V)("#2c2d31")));
}, 1, "", true));
ap_2349 = Call(rep_22, V.Undef, ((V)(13D)), FnTup((V _arrowThis2369, int _argc2362, V i_2368, V _a2365, V _a2366, V _a2367, V[] _rest2363) => {
double a_2370 = 0;
a_2370 = (PI_38 - ((ToNum(i_2368) * PI_38) / 12D));
return new Tup(((V)((FdLibm.Cos(a_2370) * 22D))), ((V)((52D + (FdLibm.Sin(a_2370) * 16D)))), ((V)((-30D))));
return default;
}, 1, "", true));
InvokeC(E_2345, "stem", ref _mc2361[175], ap_2349, ((V)(1.2)), ((V)(1.2)), ((V)("#2c2d31")));
rp_2350 = InvokeC(ap_2349, "concat", ref _mc2361[176], Call(rep_22, V.Undef, ((V)(6D)), FnTup((V _arrowThis2378, int _argc2371, V i_2377, V _a2374, V _a2375, V _a2376, V[] _rest2372) => {
return new Tup(((V)((-22D))), ((V)((8D + (ToNum(i_2377) * 8D)))), ((V)((-30D))));
}, 1, "", true)), Call(rep_22, V.Undef, ((V)(6D)), FnTup((V _arrowThis2386, int _argc2379, V i_2385, V _a2382, V _a2383, V _a2384, V[] _rest2380) => {
return new Tup(((V)(22D)), ((V)((8D + (ToNum(i_2385) * 8D)))), ((V)((-30D))));
}, 1, "", true)));
InvokeC(rp_2350, "forEach", ref _mc2361[177], Fn((V _arrowThis2395, int _argc2387, V P_2393, V i_2394, V _a2391, V _a2392, V[] _rest2388) => {
Invoke(E_2345, "clump", Arr(GetI(P_2393, 0), GetI(P_2393, 1), Add(GetI(P_2393, 2), ((V)(1D)))), ((V)(4D)), ((V)(3.4)), ((V)(2.6)), ((V)(7D)), Lit(ref _sh[152], _ln[152], R0_2348, Arr(((V)("#3f7a2e")), ((V)("#4f8a36"))), ((V)(3D)), ((V)(2D)), ((V)(0.2))));
if (((ToNum(i_2394) % 2D) == 0D)) {
Call(rose_65, V.Undef, E_2345, Arr(Add(GetI(P_2393, 0), ((V)(((ToNum(Call(R0_2348, V.Undef)) - 0.5) * 3D)))), Add(GetI(P_2393, 1), ((V)(1D))), Add(GetI(P_2393, 2), ((V)(3D)))), ((V)(1D)), ((V)((NumTruthy((ToNum(i_2394) % 4D)) ? "#c8243a" : "#e94a6a"))));
}
return default;
}, 2, "", true));
return default;
}, 2, "", true)));
return default;
}, 0, "parterre", true), Fn((V _arrowThis2402, int _argc2396, V _a2398, V _a2399, V _a2400, V _a2401, V[] _rest2397) => {
MC[] _mc2454 = _mc;
return Lit(ref _sh[162], _ln[162], ((V)(100D)), ((V)(50D)), Fn((V _arrowThis2410, int _argc2403, V P_2409, V _a2406, V _a2407, V _a2408, V[] _rest2404) => {
MC[] _mc2419 = _mc;
return new ArrBuilder().Spread(Call(potT_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(12D)), ((V)("#f4f1ea")), Lit(ref _sh[154], _ln[154], ((V)("cer")), ((V)(0.82)), ((V)(2D))))).Spread(InvokeC(Arr(((V)((-34D))), ((V)(34D))), "map", ref _mc2419[178], Fn((V _arrowThis2418, int _argc2411, V x_2417, V _a2414, V _a2415, V _a2416, V[] _rest2412) => {
return Call(cyl_13, V.Undef, x_2417, ((V)(0D)), ((V)((-4D))), ((V)(8D)), ((V)(2.4)), ((V)("#2c2d31")), Call(mt_32, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(16D)))));
}, 1, "", true))).Spread(InvokeC(Arr(((V)((-34D))), ((V)(34D))), "map", ref _mc2419[179], Fn((V _arrowThis2427, int _argc2420, V x_2426, V _a2423, V _a2424, V _a2425, V[] _rest2421) => {
return Call(cyl_13, V.Undef, x_2426, ((V)(2.4)), ((V)((-4D))), ((V)(6D)), ((V)(0.6)), ((V)("#6ac8ff")), Call(em_37, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(14D)))));
}, 1, "", true))).V;
}, 1, "build", true), InvokeC(Arr(((V)((-34D))), ((V)(34D))), "map", ref _mc2454[180], Fn((V _arrowThis2436, int _argc2428, V x_2434, V i_2435, V _a2432, V _a2433, V[] _rest2429) => {
return Lit(ref _sh[160], _ln[160], FnTup((V _arrowThis2444, int _argc2437, V P_2443, V _a2440, V _a2441, V _a2442, V[] _rest2438) => {
return new Tup(Call(ball_14, V.Undef, x_2434, ((V)(16D)), ((V)((-4D))), ((V)(10D)), ((V)("#7a6a5a")), Lit(ref _sh[157], _ln[157], ((V)(0.5)), ((V)(6D)), ((V)(14D)))), Call(ball_14, V.Undef, x_2434, ((V)(10D)), ((V)((-4D))), ((V)(6D)), ((V)("#6a5a4a")), Lit(ref _sh[158], _ln[158], ((V)(5D)), ((V)(10D)))), Call(ball_14, V.Undef, x_2434, ((V)(25.6)), ((V)((-4D))), ((V)(9.4)), ((V)("#4f8a36")), Lit(ref _sh[159], _ln[159], ((V)(0.14)), ((V)(3D)), ((V)(14D)))));
}, 1, "build", true), Fn((V _arrowThis2453, int _argc2445, V p_2451, V s_2452, V _a2449, V _a2450, V[] _rest2446) => {
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_30, V.Undef, ((V)("translate")), ((V)("0 0;0 -3.6;0 0")), Add(((V)(3.6)), i_2435), ((V)(((-ToNum(i_2435)) * 1.3))))).V(s_2452).S("</g>").End()));
}, 2, "wrap", true));
}, 2, "", true)), Fn((V _arrowThis2462, int _argc2455, V c_2461, V _a2458, V _a2459, V _a2460, V[] _rest2456) => {
MC[] _mc2465 = _mc;
V E_2463 = default;
V o_2464 = default;
E_2463 = New(Flora_49, c_2461, Lit(ref _sh[161], _ln[161], Call(dep_44, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D))), Arr(((V)(0D)), ((V)(12D)), ((V)(0D))), ((V)(0.6))));
Call(orchid_66, V.Undef, E_2463, ((V)(0D)), ((V)(12.6)), ((V)(0D)), ((V)(1D)), Call(R_1137, V.Undef));
o_2464 = InvokeC(E_2463, "out", ref _mc2465[181]);
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _mc2465[183], Fn((V _arrowThis2474, int _argc2466, V x_2472, V i_2473, V _a2470, V _a2471, V[] _rest2467) => {
MC[] _mc2477 = _mc;
IC[] _ic2478 = _ic;
V E2_2475 = default;
V o2_2476 = default;
E2_2475 = New(Flora_49, c_2461, NewObj(0).V);
Call(bonsai_58, V.Undef, E2_2475, x_2472, ((V)(27D)), ((V)((-4D))), ((V)(0.55)), Call(R_1137, V.Undef));
o2_2476 = InvokeC(E2_2475, "out", ref _mc2477[182]);
OpSetC(o_2464, "defs", 0, GetC(o2_2476, "defs", ref _ic2478[173]), ref _ic2478[174]);
OpSetC(o_2464, "front", 0, ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_30, V.Undef, ((V)("translate")), ((V)("0 0;0 -3.6;0 0")), Add(((V)(3.6)), i_2473), ((V)(((-ToNum(i_2473)) * 1.3))))).V(GetC(o2_2476, "front", ref _ic2478[175])).S("</g>").End())), ref _ic2478[176]);
SetC(o_2464, "bb", Arr(((V)(Min(ToNum(GetI(GetC(o_2464, "bb", ref _ic2478[177]), 0)), ToNum(GetI(GetC(o2_2476, "bb", ref _ic2478[178]), 0))))), ((V)(Min(ToNum(GetI(GetC(o_2464, "bb", ref _ic2478[179]), 1)), ToNum(GetI(GetC(o2_2476, "bb", ref _ic2478[180]), 1))))), ((V)(Max(ToNum(GetI(GetC(o_2464, "bb", ref _ic2478[181]), 2)), ToNum(GetI(GetC(o2_2476, "bb", ref _ic2478[182]), 2))))), ((V)(Max(ToNum(GetI(GetC(o_2464, "bb", ref _ic2478[183]), 3)), ToNum(GetI(GetC(o2_2476, "bb", ref _ic2478[184]), 3)))))), ref _ic2478[185]);
return default;
}, 2, "", true));
return o_2464;
return default;
}, 1, "fx", true));
}, 0, "orchidIsles", true));
return Call((GetK(recipes_1138, v_1136) is var _t2479 && Truthy(_t2479) ? _t2479 : GetC(recipes_1138, "snake", ref _ic1139[186])), V.Undef);
return default;
}, 1, "", true), ref _ic83[187]);
PL_69 = Fn((V _arrowThis2488, int _argc2480, V pl_2486, V ex_2487, V _a2484, V _a2485, V[] _rest2481) => {
return Object_assign(Lit(ref _sh[165], _ln[165], ((V)("flora")), Object_assign(Lit(ref _sh[164], _ln[164], pl_2486), (ex_2487 is var _t2489 && Truthy(_t2489) ? _t2489 : NewObj(0).V))));
}, 2, "", true);
Object_assign(GetC(RD_8, "SET3", ref _ic83[188]), Lit(ref _sh[173], _ln[173], Call(PL_69, V.Undef, ((V)("pothos"))), Call(PL_69, V.Undef, ((V)("snake"))), Call(PL_69, V.Undef, ((V)("fiddle"))), Call(PL_69, V.Undef, ((V)("bonsaiOlive"))), Object_assign(Call(PL_69, V.Undef, ((V)("terrarium"))), Lit(ref _sh[166], _ln[166], ((V)("Levitating")))), Call(PL_69, V.Undef, ((V)("fern")), Lit(ref _sh[167], _ln[167], ((V)(1D)))), Call(PL_69, V.Undef, ((V)("euca"))), Call(PL_69, V.Undef, ((V)("bambooFern"))), Object_assign(Call(PL_69, V.Undef, ((V)("mossWall"))), Lit(ref _sh[168], _ln[168], ((V)("Trickling water")))), Object_assign(Call(PL_69, V.Undef, ((V)("koi"))), Lit(ref _sh[169], _ln[169], ((V)("Koi swim")))), Call(PL_69, V.Undef, ((V)("sapling"))), Call(PL_69, V.Undef, ((V)("lemon"))), Object_assign(Call(PL_69, V.Undef, ((V)("cherry"))), Lit(ref _sh[170], _ln[170], ((V)("Falling petals")))), Call(PL_69, V.Undef, ((V)("grove"))), Object_assign(Call(PL_69, V.Undef, ((V)("willow"))), Lit(ref _sh[171], _ln[171], ((V)("Glowing")))), Call(PL_69, V.Undef, ((V)("tire"))), Call(PL_69, V.Undef, ((V)("cedarBed"))), Call(PL_69, V.Undef, ((V)("tower"))), Call(PL_69, V.Undef, ((V)("parterre"))), Object_assign(Call(PL_69, V.Undef, ((V)("orchidIsles"))), Lit(ref _sh[172], _ln[172], ((V)("Floating islands"))))));
SetC(RD_8, "FLX", Lit(ref _sh[174], _ln[174], Flora_49, FL_51, dep_44, sm_50, SHP_48, potT_52, fern_60, euca_62, bamboo_61, bonsai_58, orchid_66, LT_43), ref _ic83[189]);
SetC(RD_8, "FLORA", ((V)(1D)), ref _ic83[190]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
