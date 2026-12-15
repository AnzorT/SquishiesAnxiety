// beach-items.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_beach_items_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("viewBox=\"([^\"]+)\"", "");
RX1 = JsRegExp.Compile("[.@*+]", "");
_ic = NewIC(273);
_mc = NewMC(181);
_sh = new Shape[308];
_ln = new string[][] {
new string[] { "i", "a", "b", "m", "dz" },
new string[] { "z", "s" },
new string[] { "s", "pts" },
new string[] { "mat", "soft" },
new string[] { "x", "z", "h", "k" },
new string[] { "x", "z", "h", "k" },
new string[] { "x", "z", "h", "k" },
new string[] { "w", "d", "act", "seats" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "sx", "sy", "k" },
new string[] { "r", "bev" },
new string[] { "n" },
new string[] { "r" },
new string[] { "sx", "sy", "sz", "k" },
new string[] { "sx", "sy", "sz", "k", "n", "shine" },
new string[] { "shine" },
new string[] { "sx", "sy", "k", "shine" },
new string[] { "n" },
new string[] { "defs", "front", "bb" },
new string[] { "cols", "R", "h", "y", "pole", "towel" },
new string[] { "cols", "R", "h", "y", "pole", "towel" },
new string[] { "cols", "R", "h", "y", "pole", "towel", "fringe", "n" },
new string[] { "cols", "R", "h", "y", "pole", "towel", "scallop", "tassel" },
new string[] { "cols", "R", "h", "y", "pole", "towel", "scallop", "n" },
new string[] { "x", "z", "h", "k" },
new string[] { "w", "d", "act", "seats" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "shine", "k" },
new string[] { "y", "h", "R", "n", "cols", "z", "fringe", "scallop", "tassel", "fl" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h", "k" },
new string[] { "w", "d", "flat", "act", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sx", "sy", "sz", "k" },
new string[] { "sx", "sy", "sz", "k" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "sy", "k", "shine" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "rx", "rz" },
new string[] { "sh", "y", "pal", "gl", "wave" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "r", "shine", "yaw" },
new string[] { "r", "yaw" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "r", "shine" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "y", "h", "R", "n", "a0", "cols", "fringe", "z", "droop", "fl" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k" },
new string[] { "k", "shine" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "n", "rg" },
new string[] { "k" },
new string[] { "k", "shine" },
new string[] { "y", "h", "R", "n", "x", "cols" },
new string[] { "y", "h", "R", "n", "a0", "cols", "fringe", "droop", "fl" },
new string[] { "i" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h", "k", "f" },
new string[] { "x", "z", "h", "k", "f" },
new string[] { "x", "z", "h", "k", "f" },
new string[] { "w", "d", "act", "seats" },
new string[] { "n", "rg" },
new string[] { "r", "yaw" },
new string[] { "k", "n", "sy" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "yaw" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "yaw" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "sp", "h", "w", "seed" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h", "k" },
new string[] { "x", "z", "h", "k" },
new string[] { "w", "d", "act", "seats" },
new string[] { "n", "rz" },
new string[] { "k", "n", "sy" },
new string[] { "k", "sy" },
new string[] { "rx", "rz" },
new string[] { "sh", "y", "pal", "gl", "wave", "caust" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "x", "z", "h", "k" },
new string[] { "w", "d", "sea", "act", "seats" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "k", "shine" },
new string[] { "sx", "sy", "k" },
new string[] { "rz", "n", "rg" },
new string[] { "rz", "n" },
new string[] { "r" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw" },
new string[] { "rz", "n", "shine", "rg" },
new string[] { "rz", "n" },
new string[] { "r", "shine" },
new string[] { "r", "shine" },
new string[] { "rz", "n", "shine", "rg" },
new string[] { "rz", "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "y", "h", "R", "n", "a0", "cols", "droop", "tassel" },
new string[] { "under", "front", "bb" },
new string[] { "x", "z", "h", "k" },
new string[] { "w", "d", "act", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "y", "h", "R", "n", "z", "cols" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n", "shine" },
new string[] { "n", "shine", "rg" },
new string[] { "n" },
new string[] { "front", "bb" },
new string[] { "w", "d", "round" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "nf", "L", "nuts", "tw", "leaf" },
new string[] { "nuts" },
new string[] { "trunk", "leaf", "nutC" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h", "k" },
new string[] { "w", "d", "act", "seats" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k" },
new string[] { "nuts" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h", "k" },
new string[] { "x", "z", "h", "k" },
new string[] { "w", "d", "act", "seats" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "sy", "sz", "k", "n" },
new string[] { "r" },
new string[] { "sx", "sy", "sz", "k" },
new string[] { "r" },
new string[] { "r" },
new string[] { "y", "h", "R", "n", "a0", "cols", "fringe", "droop", "fl" },
new string[] { "y", "h", "R", "n", "cols", "scallop", "tassel" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n", "shine", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "sx", "k", "shine" },
new string[] { "n", "rg", "shine" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use" },
new string[] { "n", "rg", "shine" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "shine" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "sun", "nap", "build", "surf", "treat", "roast", "splash", "ride", "sit", "dig", "game", "deco", "shells" },
new string[] { "surf", "tag" },
new string[] { "surf", "tag" },
new string[] { "surf", "tag" },
new string[] { "tag" },
new string[] { "tag" },
new string[] { "tag" },
new string[] { "tag" },
new string[] { "tag" },
new string[] { "tag", "game" },
new string[] { "tag" },
new string[] { "tag", "live" },
new string[] { "tag", "live" },
new string[] { "tag", "sea" },
new string[] { "tag" },
new string[] { "tag" },
new string[] { "tag", "live" },
new string[] { "tag" },
new string[] { "tag" },
new string[] { "tag", "kind" },
new string[] { "tag" },
new string[] { "id", "room", "roomName", "lv", "tier", "tierName", "rarity", "slot", "cat", "slotName", "name", "cost", "stat", "bonus", "spec", "catO", "btag", "beach" },
new string[] { "play", "need", "loop" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "bVolley" },
new string[] { "svg", "src", "w", "h", "surf", "vb", "kind", "arch", "band", "err" },
new string[] { "x", "y", "v", "a", "b", "d" }
};
Call(Named(boot_266 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc2306 = _mc;
IC[] _ic259 = _ic;
V RD_8 = default;
V X_9 = default;
V BE_10 = default;
V K_11 = default;
V box_12 = default;
V cush_13 = default;
V cyl_14 = default;
V ball_15 = default;
V slab_16 = default;
V arcW_17 = default;
V prismZ_18 = default;
V shade_19 = default;
V mix_20 = default;
V f1_21 = default;
V rep_22 = default;
V rng_23 = default;
V n4_24 = default;
V P2_25 = default;
V planeH_26 = default;
V bbOf_27 = default;
V mt_28 = default;
V wd_29 = default;
V cer_30 = default;
V pt_31 = default;
V atV_32 = default;
V tube_33 = default;
V curve_34 = default;
V water_35 = default;
V WP_36 = default;
V flames_37 = default;
V FDEF_38 = default;
V glowE_39 = default;
V isPlay_40 = default;
V ellPts_41 = default;
V N_42 = default;
double PI_43 = 0;
V GOLD_44 = default;
V WH_45 = default;
V em_46 = default;
V fb_47 = default;
V T_48 = default;
V SAND_49 = default;
V SANDD_50 = default;
V PP_51 = default;
V PQ_52 = default;
V AT_53 = default;
V AN_54 = default;
V sway_55 = default;
V ink_56 = default;
V cone_57 = default;
V palm_58 = default;
V crab_59 = default;
V star5_60 = default;
V ripples_61 = default;
V HUE_62 = default;
V GLW_63 = default;
V glowAt_64 = default;
V UMB_65 = default;
V BOARD_66 = default;
V TN_67 = default;
V RAR_68 = default;
V BASE_69 = default;
V TAG_70 = default;
V SLOTS_71 = default;
V ROWS_72 = default;
V LVOF_73 = default;
V edit0_74 = default;
V BPL_75 = default;
V SM_76 = default;
V d0_77 = default;
if (_self1.IsNullish) _self1 = GlobalV;
cone_57 = Fn((V _self78, int _argc79, V p_85, V k_86, V o_87, V _a84, V[] _rest80) => {
MC[] _mc134 = _mc;
IC[] _ic98 = _ic;
V n_88 = default;
V cx_89 = default;
V cz_90 = default;
V A_91 = default;
V R_92 = default;
V dr_93 = default;
JsStrBuf s_94 = null;
JsStrBuf fr_95 = null;
V rim_96 = default;
V W_97 = default;
if (_self78.IsNullish) _self78 = GlobalV;
n_88 = (GetC(o_87, "n", ref _ic98[0]) is var _t99 && Truthy(_t99) ? _t99 : ((V)(12D)));
cx_89 = (GetC(o_87, "x", ref _ic98[1]) is var _t100 && Truthy(_t100) ? _t100 : ((V)(0D)));
cz_90 = (GetC(o_87, "z", ref _ic98[2]) is var _t101 && Truthy(_t101) ? _t101 : ((V)(0D)));
A_91 = Arr(cx_89, Add(GetC(o_87, "y", ref _ic98[3]), GetC(o_87, "h", ref _ic98[4])), cz_90);
R_92 = GetC(o_87, "R", ref _ic98[5]);
dr_93 = (GetC(o_87, "droop", ref _ic98[7]).IsNullish ? ((V)(3D)) : GetC(o_87, "droop", ref _ic98[6]));
s_94 = new JsStrBuf("");
fr_95 = new JsStrBuf("");
rim_96 = FnTup((V _arrowThis109, int _argc102, V i_108, V _a105, V _a106, V _a107, V[] _rest103) => {
IC[] _ic111 = _ic;
V t_110 = default;
t_110 = Add(((V)((((ToNum(i_108) / ToNum(n_88)) * 2D) * PI_43))), (GetC(o_87, "a0", ref _ic111[8]) is var _t112 && Truthy(_t112) ? _t112 : ((V)(0D))));
return new Tup(Add(cx_89, ((V)((ToNum(R_92) * FdLibm.Cos(ToNum(t_110)))))), ((V)((ToNum(GetC(o_87, "y", ref _ic111[9])) - ToNum(dr_93)))), Add(cz_90, ((V)((ToNum(R_92) * FdLibm.Sin(ToNum(t_110)))))));
return default;
}, 1, "", true);
W_97 = InvokeC(Call(rep_22, V.Undef, n_88, Fn((V _arrowThis130, int _argc123, V i_129, V _a126, V _a127, V _a128, V[] _rest124) => {
V a_131 = default;
V b_132 = default;
V m_133 = default;
a_131 = Call(rim_96, V.Undef, i_129);
b_132 = Call(rim_96, V.Undef, Add(i_129, ((V)(1D))));
m_133 = Arr(((V)((ToNum(Add(GetI(a_131, 0), GetI(b_132, 0))) / 2D))), GetI(a_131, 1), ((V)((ToNum(Add(GetI(a_131, 2), GetI(b_132, 2))) / 2D))));
return Lit(ref _sh[0], _ln[0], i_129, a_131, b_132, m_133, GetI(CallSpread1(p_85, V.Undef, m_133), 1));
return default;
}, 1, "", true)), "sort", ref _mc134[0], Fn((V _arrowThis121, int _argc113, V u_119, V v_120, V _a117, V _a118, V[] _rest114) => {
IC[] _ic122 = _ic;
return ((V)((ToNum(GetC(u_119, "dz", ref _ic122[10])) - ToNum(GetC(v_120, "dz", ref _ic122[11])))));
}, 2, "", true));
InvokeC(W_97, "forEach", ref _mc134[1], Fn((V _arrowThis142, int _argc135, V w_141, V _a138, V _a139, V _a140, V[] _rest136) => {
IC[] _ic148 = _ic;
V c_143 = default;
V th_144 = default;
double li_145 = 0;
V col_146 = default;
V mid_147 = default;
c_143 = GetIdx(GetC(o_87, "cols", ref _ic148[12]), (ToNum(GetC(w_141, "i", ref _ic148[13])) % ToNum(GetLen(GetC(o_87, "cols", ref _ic148[14])))));
th_144 = Add(((V)((((ToNum(Add(GetC(w_141, "i", ref _ic148[15]), ((V)(0.5)))) / ToNum(n_88)) * 2D) * PI_43))), (GetC(o_87, "a0", ref _ic148[16]) is var _t149 && Truthy(_t149) ? _t149 : ((V)(0D))));
li_145 = (0.5 + (0.5 * FdLibm.Cos((ToNum(th_144) - 2.4))));
col_146 = Call(mix_20, V.Undef, Call(shade_19, V.Undef, c_143, ((V)((0.8 + (li_145 * 0.32))))), ((V)("#ffffff")), ((V)((li_145 * 0.12))));
mid_147 = Arr(((V)(((ToNum(Add(GetI(GetC(w_141, "a", ref _ic148[17]), 0), GetI(GetC(w_141, "b", ref _ic148[18]), 0))) / 2D) + ((FdLibm.Cos(ToNum(th_144)) * ToNum(R_92)) * 0.08)))), ((V)((ToNum(GetI(GetC(w_141, "a", ref _ic148[19]), 1)) - (Truthy(GetC(o_87, "scallop", ref _ic148[20])) ? 4D : 0D)))), ((V)(((ToNum(Add(GetI(GetC(w_141, "a", ref _ic148[21]), 2), GetI(GetC(w_141, "b", ref _ic148[22]), 2))) / 2D) + ((FdLibm.Sin(ToNum(th_144)) * ToNum(R_92)) * 0.08)))));
s_94.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, CallSpread1(p_85, V.Undef, A_91))), "L", ToStr(Call(P2_25, V.Undef, CallSpread1(p_85, V.Undef, GetC(w_141, "a", ref _ic148[24])))), (Truthy(GetC(o_87, "scallop", ref _ic148[29])) ? string.Concat("Q", ToStr(Call(P2_25, V.Undef, CallSpread1(p_85, V.Undef, mid_147))), " ", ToStr(Call(P2_25, V.Undef, CallSpread1(p_85, V.Undef, GetC(w_141, "b", ref _ic148[26]))))) : string.Concat("L", ToStr(Call(P2_25, V.Undef, CallSpread1(p_85, V.Undef, GetC(w_141, "b", ref _ic148[28])))))), "Z"))), col_146, Call(ink_56, V.Undef, c_143), ((V)(0.9))));
if (Truthy((GetC(o_87, "fringe", ref _ic148[30]) is var _t150 && !Truthy(_t150) ? _t150 : (GtN(GetI(CallSpread1(p_85, V.Undef, GetC(w_141, "m", ref _ic148[32])), 1), (ToNum(CallT(p_85, V.Undef, cx_89, GetC(o_87, "y", ref _ic148[33]), cz_90).Get(1)) - 2D)) ? V.True : V.False)))) {
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis158, int _argc151, V j_157, V _a154, V _a155, V _a156, V[] _rest152) => {
IC[] _ic163 = _ic;
double u_159 = 0;
V q_160 = default;
V q1_161 = default;
V q2_162 = default;
u_159 = (ToNum(Add(j_157, ((V)(0.5)))) / 3D);
q_160 = Arr(Add(GetI(GetC(w_141, "a", ref _ic163[34]), 0), ((V)(((ToNum(GetI(GetC(w_141, "b", ref _ic163[35]), 0)) - ToNum(GetI(GetC(w_141, "a", ref _ic163[36]), 0))) * u_159)))), GetI(GetC(w_141, "a", ref _ic163[37]), 1), Add(GetI(GetC(w_141, "a", ref _ic163[38]), 2), ((V)(((ToNum(GetI(GetC(w_141, "b", ref _ic163[39]), 2)) - ToNum(GetI(GetC(w_141, "a", ref _ic163[40]), 2))) * u_159)))));
q1_161 = CallSpread1(p_85, V.Undef, q_160);
q2_162 = Call(p_85, V.Undef, GetI(q_160, 0), ((V)((ToNum(GetI(q_160, 1)) - ToNum((GetC(o_87, "fl", ref _ic163[41]) is var _t164 && Truthy(_t164) ? _t164 : ((V)(7D))))))), GetI(q_160, 2));
fr_95.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q1_161)), "L", ToStr(Call(P2_25, V.Undef, q2_162))))), ((V)("none")), GetC(o_87, "fringe", ref _ic163[42]), ((V)(1.6))));
return default;
}, 1, "", true));
}
if (Truthy((GetC(o_87, "tassel", ref _ic148[43]) is var _t165 && !Truthy(_t165) ? _t165 : (Gt(GetI(CallSpread1(p_85, V.Undef, GetC(w_141, "m", ref _ic148[45])), 1), CallT(p_85, V.Undef, cx_89, GetC(o_87, "y", ref _ic148[46]), cz_90).Get(1)) ? V.True : V.False)))) {
V q_166 = default;
q_166 = CallSpread1(p_85, V.Undef, GetC(w_141, "a", ref _ic148[48]));
fr_95.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q_166)), "l0 5"))), ((V)("none")), GetC(o_87, "tassel", ref _ic148[49]), ((V)(1D)))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, GetI(q_166, 0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, Add(GetI(q_166, 1), ((V)(6D))))), "\" r=\"1.6\" fill=\"", ToStr(GetC(o_87, "tassel", ref _ic148[50])), "\"/>"));
}
return default;
}, 1, "", true));
return ((V)(string.Concat(s_94.Str, fr_95.Str)));
return default;
}, 3, "cone", false);
palm_58 = Fn((V _self167, int _argc168, V p_174, V k_175, V x_176, V z_177, V[] _rest169) => {
MC[] _mc204 = _mc;
IC[] _ic205 = _ic;
V R_182 = default;
V top_183 = default;
V @base_184 = default;
V mid_185 = default;
V pts_186 = default;
V sp_187 = default;
V tc_188 = default;
V s_189 = default;
V tq_190 = default;
JsStrBuf fr_191 = null;
V nf_192 = default;
V L0_193 = default;
JsStrBuf co_194 = null;
V H_178 = default;
V lean_179 = default;
V seed_180 = default;
V o_181 = default;
if (_self167.IsNullish) _self167 = GlobalV;
H_178 = (_argc168 > 4 ? _rest169[0] : V.Undef);
lean_179 = (_argc168 > 5 ? _rest169[1] : V.Undef);
seed_180 = (_argc168 > 6 ? _rest169[2] : V.Undef);
o_181 = (_argc168 > 7 ? _rest169[3] : V.Undef);
o_181 = (o_181 is var _t195 && Truthy(_t195) ? _t195 : NewObj(0).V);
R_182 = Call(rng_23, V.Undef, seed_180);
top_183 = Arr(Add(x_176, lean_179), H_178, Add(z_177, ((V)((ToNum(lean_179) * 0.3)))));
@base_184 = Arr(x_176, ((V)(0D)), z_177);
mid_185 = Arr(Add(x_176, ((V)((ToNum(lean_179) * 0.15)))), ((V)((ToNum(H_178) * 0.55))), z_177);
pts_186 = Call(curve_34, V.Undef, @base_184, mid_185, top_183, ((V)(8D)));
sp_187 = InvokeC(pts_186, "map", ref _mc204[2], Fn((V _arrowThis203, int _argc196, V q_202, V _a199, V _a200, V _a201, V[] _rest197) => {
return CallSpread1(p_174, V.Undef, q_202);
}, 1, "", true));
tc_188 = (GetC(o_181, "trunk", ref _ic205[51]) is var _t206 && Truthy(_t206) ? _t206 : ((V)("#b07a44")));
s_189 = Call(tube_33, V.Undef, sp_187, (GetC(o_181, "tw", ref _ic205[52]) is var _t207 && Truthy(_t207) ? _t207 : ((V)(4.2))), k_175, tc_188, Call(mix_20, V.Undef, tc_188, ((V)("#ffffff")), ((V)(0.35))), Call(ink_56, V.Undef, tc_188));
InvokeC(InvokeC(sp_187, "slice", ref _mc204[3], ((V)(1D)), ((V)((-1D)))), "forEach", ref _mc204[4], Fn((V _arrowThis216, int _argc208, V q_214, V i_215, V _a212, V _a213, V[] _rest209) => {
return (s_189 = Add(s_189, Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(q_214, 0)) - (4D * ToNum(k_175))))))), " ", ToStr(Call(f1_21, V.Undef, GetI(q_214, 1))), "h", ToStr(Call(f1_21, V.Undef, ((V)((8D * ToNum(k_175))))))))), ((V)("none")), Call(ink_56, V.Undef, tc_188), ((V)(0.8)), ((V)(" opacity=\"0.6\"")))));
}, 2, "", true));
tq_190 = CallSpread1(p_174, V.Undef, top_183);
fr_191 = new JsStrBuf("");
nf_192 = (GetC(o_181, "nf", ref _ic205[53]) is var _t217 && Truthy(_t217) ? _t217 : ((V)(8D)));
L0_193 = (GetC(o_181, "L", ref _ic205[54]) is var _t218 && Truthy(_t218) ? _t218 : ((V)(34D)));
Call(rep_22, V.Undef, nf_192, Fn((V _arrowThis226, int _argc219, V i_225, V _a222, V _a223, V _a224, V[] _rest220) => {
IC[] _ic237 = _ic;
double a_227 = 0;
double L_228 = 0;
V ex_229 = default;
V ez_230 = default;
double ey_231 = 0;
V m1_232 = default;
V e2_233 = default;
V m2_234 = default;
V c_235 = default;
double w_236 = 0;
a_227 = ((((ToNum(i_225) / ToNum(nf_192)) * 2D) * PI_43) + (ToNum(Call(R_182, V.Undef)) * 0.3));
L_228 = (ToNum(L0_193) * (0.8 + (ToNum(Call(R_182, V.Undef)) * 0.35)));
ex_229 = Add(GetI(top_183, 0), ((V)((FdLibm.Cos(a_227) * L_228))));
ez_230 = Add(GetI(top_183, 2), ((V)(((FdLibm.Sin(a_227) * L_228) * 0.7))));
ey_231 = (ToNum(H_178) - (L_228 * 0.42));
m1_232 = Arr(Add(GetI(top_183, 0), ((V)(((FdLibm.Cos(a_227) * L_228) * 0.5)))), Add(H_178, ((V)(6D))), Add(GetI(top_183, 2), ((V)(((FdLibm.Sin(a_227) * L_228) * 0.35)))));
e2_233 = Call(p_174, V.Undef, ex_229, ((V)(ey_231)), ez_230);
m2_234 = CallSpread1(p_174, V.Undef, m1_232);
c_235 = (Truthy(GetC(o_181, "leaf", ref _ic237[57])) ? GetIdx(GetC(o_181, "leaf", ref _ic237[55]), (ToNum(i_225) % ToNum(GetLen(GetC(o_181, "leaf", ref _ic237[56]))))) : ((V)((NumTruthy((ToNum(i_225) % 2D)) ? "#3f9a42" : "#52b04a"))));
w_236 = (6D * ToNum(k_175));
fr_191.V(GetC(Lit(ref _sh[1], _ln[1], GetI(e2_233, 1), Add(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, tq_190)), "Q", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(m2_234, 0)) - (w_236 * FdLibm.Sin(a_227))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(m2_234, 1)) - w_236))))), " ", ToStr(Call(P2_25, V.Undef, e2_233)), "Q", ToStr(Call(f1_21, V.Undef, Add(GetI(m2_234, 0), ((V)((w_236 * FdLibm.Sin(a_227))))))), " ", ToStr(Call(f1_21, V.Undef, Add(GetI(m2_234, 1), ((V)((w_236 * 0.4)))))), " ", ToStr(Call(P2_25, V.Undef, tq_190)), "Z"))), c_235, Call(ink_56, V.Undef, c_235), ((V)(0.8))), Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, tq_190)), "Q", ToStr(Call(P2_25, V.Undef, m2_234)), " ", ToStr(Call(P2_25, V.Undef, e2_233))))), ((V)("none")), Call(mix_20, V.Undef, c_235, ((V)("#ffffff")), ((V)(0.3))), ((V)(0.6)), ((V)(" opacity=\"0.7\""))))), "s", ref _ic237[58]));
return default;
}, 1, "", true));
co_194 = new JsStrBuf("");
if (!SEqN(GetC(o_181, "nuts", ref _ic205[59]), 0D)) {
Call(rep_22, V.Undef, (GetC(o_181, "nuts", ref _ic205[60]) is var _t238 && Truthy(_t238) ? _t238 : ((V)(3D))), Fn((V _arrowThis246, int _argc239, V i_245, V _a242, V _a243, V _a244, V[] _rest240) => {
IC[] _ic248 = _ic;
Tup q_247 = default;
q_247 = CallT(p_174, V.Undef, Add(GetI(top_183, 0), ((V)(((ToNum(i_245) - 1D) * 3D)))), ((V)((ToNum(H_178) - 4D))), Add(GetI(top_183, 2), ((V)(3D))));
co_194.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, q_247.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, q_247.Get(1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((3.2 * ToNum(k_175)))))), "\" fill=\"", ToStr((GetC(o_181, "nutC", ref _ic248[61]) is var _t249 && Truthy(_t249) ? _t249 : ((V)("#7a4e24")))), "\" stroke=\"#3a2410\" stroke-width=\"0.6\"/>"));
return default;
}, 1, "", true));
}
s_189 = ((V)(JsStrBuf.Begin().V(s_189).S(string.Concat("<g>", ToStr(Call(sway_55, V.Undef, tq_190, (GetC(o_181, "sw", ref _ic205[62]) is var _t250 && Truthy(_t250) ? _t250 : ((V)(2.4))), Add(((V)(4.6)), Call(R_182, V.Undef)), ((V)(((-ToNum(Call(R_182, V.Undef))) * 3D))))), fr_191.Str, co_194.Str, "</g>")).End()));
return Lit(ref _sh[2], _ln[2], s_189, Arr(CallSpread1(p_174, V.Undef, @base_184), tq_190, Call(p_174, V.Undef, ((V)((ToNum(GetI(top_183, 0)) - ToNum(L0_193)))), H_178, GetI(top_183, 2)), Call(p_174, V.Undef, Add(GetI(top_183, 0), L0_193), H_178, GetI(top_183, 2)), Call(p_174, V.Undef, GetI(top_183, 0), Add(H_178, ((V)(10D))), GetI(top_183, 2)), Call(p_174, V.Undef, GetI(top_183, 0), ((V)((ToNum(H_178) - (ToNum(L0_193) * 0.5)))), Add(GetI(top_183, 2), ((V)((ToNum(L0_193) * 0.7)))))));
return default;
}, 8, "palm", false);
LVOF_73 = Fn((V _self251, int _argc252, V _a254, V _a255, V _a256, V _a257, V[] _rest253) => {
IC[] _ic258 = _ic;
if (_self251.IsNullish) _self251 = GlobalV;
return GetC(BE_10, "LV", ref _ic258[63]);
return default;
}, 0, "LVOF", false);
RD_8 = GetC(GV("window", ref _ic259[64]), "RenoDraw", ref _ic259[65]);
X_9 = GetC(GV("window", ref _ic259[66]), "House3D", ref _ic259[67]);
BE_10 = GetC(GV("window", ref _ic259[68]), "Beach", ref _ic259[69]);
if (!(Truthy(((((((RD_8 is var _t260 && !Truthy(_t260) ? _t260 : GetC(RD_8, "PLUS9", ref _ic259[70])) is var _t261 && !Truthy(_t261) ? _t261 : GetC(RD_8, "H3", ref _ic259[71])) is var _t262 && !Truthy(_t262) ? _t262 : GetC(RD_8, "H7", ref _ic259[72])) is var _t263 && !Truthy(_t263) ? _t263 : X_9) is var _t264 && !Truthy(_t264) ? _t264 : GetC(X_9, "K", ref _ic259[73])) is var _t265 && !Truthy(_t265) ? _t265 : BE_10)))) {
Call(GV("setTimeout", ref _ic259[74]), V.Undef, boot_266.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "BEACH", ref _ic259[75]))) {
return default;
}
K_11 = GetC(X_9, "K", ref _ic259[76]);
{ V _t267 = K_11;
if (_t267.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t267));
{ V _t268 = Get(_t267, "box");
box_12 = _t268; }
{ V _t269 = Get(_t267, "cush");
cush_13 = _t269; }
{ V _t270 = Get(_t267, "cyl");
cyl_14 = _t270; }
{ V _t271 = Get(_t267, "ball");
ball_15 = _t271; }
{ V _t272 = Get(_t267, "slab");
slab_16 = _t272; }
{ V _t273 = Get(_t267, "arcW");
arcW_17 = _t273; }
{ V _t274 = Get(_t267, "prismZ");
prismZ_18 = _t274; }
{ V _t275 = Get(_t267, "shade");
shade_19 = _t275; }
{ V _t276 = Get(_t267, "mix");
mix_20 = _t276; }
{ V _t277 = Get(_t267, "f1");
f1_21 = _t277; } }
{ V _t278 = GetC(RD_8, "H3", ref _ic259[77]);
if (_t278.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t278));
{ V _t279 = Get(_t278, "rep");
rep_22 = _t279; }
{ V _t280 = Get(_t278, "rng");
rng_23 = _t280; }
{ V _t281 = Get(_t278, "n4");
n4_24 = _t281; }
{ V _t282 = Get(_t278, "P2");
P2_25 = _t282; }
{ V _t283 = Get(_t278, "planeH");
planeH_26 = _t283; }
{ V _t284 = Get(_t278, "bbOf");
bbOf_27 = _t284; }
{ V _t285 = Get(_t278, "mt");
mt_28 = _t285; }
{ V _t286 = Get(_t278, "wd");
wd_29 = _t286; }
{ V _t287 = Get(_t278, "cer");
cer_30 = _t287; }
{ V _t288 = Get(_t278, "pt");
pt_31 = _t288; } }
{ V _t289 = GetC(RD_8, "H7", ref _ic259[78]);
if (_t289.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t289));
{ V _t290 = Get(_t289, "atV");
atV_32 = _t290; }
{ V _t291 = Get(_t289, "tube");
tube_33 = _t291; }
{ V _t292 = Get(_t289, "curve");
curve_34 = _t292; }
{ V _t293 = Get(_t289, "water");
water_35 = _t293; }
{ V _t294 = Get(_t289, "WP");
WP_36 = _t294; }
{ V _t295 = Get(_t289, "flames");
flames_37 = _t295; }
{ V _t296 = Get(_t289, "FDEF");
FDEF_38 = _t296; }
{ V _t297 = Get(_t289, "glowE");
glowE_39 = _t297; }
{ V _t298 = Get(_t289, "isPlay");
isPlay_40 = _t298; }
{ V _t299 = Get(_t289, "ellPts");
ellPts_41 = _t299; } }
N_42 = GetC(RD_8, "N", ref _ic259[79]);
PI_43 = System.Math.PI;
GOLD_44 = ((V)("#e2b14a"));
WH_45 = ((V)("#ffffff"));
em_46 = GetC(GetC(RD_8, "H", ref _ic259[80]), "em", ref _ic259[81]);
fb_47 = Fn((V _arrowThis307, int _argc300, V o_306, V _a303, V _a304, V _a305, V[] _rest301) => {
return Object_assign(Lit(ref _sh[3], _ln[3], ((V)("fab")), ((V)(1D))), (o_306 is var _t308 && Truthy(_t308) ? _t308 : NewObj(0).V));
}, 1, "", true);
T_48 = Fn((V _arrowThis316, int _argc309, V S_315, V _a312, V _a313, V _a314, V[] _rest310) => {
IC[] _ic317 = _ic;
return ((GetC(S_315, "row", ref _ic317[82]) is var _t318 && !Truthy(_t318) ? _t318 : GetC(GetC(S_315, "row", ref _ic317[83]), "tier", ref _ic317[84])) is var _t319 && Truthy(_t319) ? _t319 : ((V)(1D)));
}, 1, "", true);
SAND_49 = ((V)("#e6c68a"));
SANDD_50 = ((V)("#c9a466"));
PP_51 = Fn((V _arrowThis331, int _argc320, V d_326, V f_327, V s_328, V w_329, V[] _rest321) => {
V ex_330 = default;
ex_330 = (_argc320 > 4 ? _rest321[0] : V.Undef);
return ((V)(string.Concat("<path d=\"", ToStr(d_326), "\" fill=\"", ToStr((f_327 is var _t332 && Truthy(_t332) ? _t332 : ((V)("none")))), "\"", (Truthy(s_328) ? string.Concat(" stroke=\"", ToStr(s_328), "\" stroke-width=\"", ToStr((w_329 is var _t333 && Truthy(_t333) ? _t333 : ((V)(1D)))), "\" stroke-linejoin=\"round\" stroke-linecap=\"round\"") : ""), ToStr((ex_330 is var _t334 && Truthy(_t334) ? _t334 : ((V)("")))), "/>")));
}, 5, "", true);
PQ_52 = Fn((V _arrowThis343, int _argc335, V p_341, V pts_342, V _a339, V _a340, V[] _rest336) => {
MC[] _mc352 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_342, "map", ref _mc352[5], Fn((V _arrowThis351, int _argc344, V q_350, V _a347, V _a348, V _a349, V[] _rest345) => {
return Call(P2_25, V.Undef, CallSpread1(p_341, V.Undef, q_350));
}, 1, "", true)), "join", ref _mc352[6], ((V)("L")))).S("Z").End()));
}, 2, "", true);
AT_53 = Fn((V _arrowThis363, int _argc353, V type_359, V vals_360, V d_361, V b_362, V[] _rest354) => {
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(type_359), "\" values=\"", ToStr(vals_360), "\" dur=\"", ToStr(Call(n4_24, V.Undef, d_361)), "s\"", (Truthy(b_362) ? string.Concat(" begin=\"", ToStr(Call(n4_24, V.Undef, b_362)), "s\"") : ""), " repeatCount=\"indefinite\"/>")));
}, 4, "", true);
AN_54 = Fn((V _arrowThis374, int _argc364, V a_370, V vals_371, V d_372, V b_373, V[] _rest365) => {
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_370), "\" values=\"", ToStr(vals_371), "\" dur=\"", ToStr(Call(n4_24, V.Undef, d_372)), "s\"", (Truthy(b_373) ? string.Concat(" begin=\"", ToStr(Call(n4_24, V.Undef, b_373)), "s\"") : ""), " repeatCount=\"indefinite\"/>")));
}, 4, "", true);
sway_55 = Fn((V _arrowThis385, int _argc375, V q_381, V a_382, V d_383, V b_384, V[] _rest376) => {
return Call(atV_32, V.Undef, ((V)("rotate")), Arr(((V)(string.Concat(NumStr((-ToNum(a_382))), " ", ToStr(Call(P2_25, V.Undef, q_381))))), ((V)(string.Concat(ToStr(a_382), " ", ToStr(Call(P2_25, V.Undef, q_381))))), ((V)(string.Concat(NumStr((-ToNum(a_382))), " ", ToStr(Call(P2_25, V.Undef, q_381)))))), d_383, b_384);
}, 4, "", true);
ink_56 = Fn((V _arrowThis393, int _argc386, V c_392, V _a389, V _a390, V _a391, V[] _rest387) => {
return Call(shade_19, V.Undef, c_392, ((V)(0.55)));
}, 1, "", true);
crab_59 = Fn((V _arrowThis406, int _argc394, V q_400, V k_401, V col_402, V d_403, V[] _rest395) => {
V b_404 = default;
V dx_405 = default;
b_404 = (_argc394 > 4 ? _rest395[0] : V.Undef);
dx_405 = (_argc394 > 5 ? _rest395[1] : V.Undef);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_400)), ") scale(", ToStr(Call(n4_24, V.Undef, k_401)), ")\"><g>", ToStr(Call(AT_53, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;", ToStr(dx_405), " 0;0 0;", NumStr(((-ToNum(dx_405)) * 0.6)), " 0;0 0"))), d_403, b_404)), "<path d=\"M-5 0Q-5 -4 0 -4Q5 -4 5 0Q0 2 -5 0Z\" fill=\"", ToStr(col_402), "\" stroke=\"", ToStr(Call(ink_56, V.Undef, col_402)), "\" stroke-width=\"0.7\"/><path d=\"M-5 -1L-8 -4M5 -1L8 -4M-4 0L-7 2M4 0L7 2\" stroke=\"", ToStr(Call(ink_56, V.Undef, col_402)), "\" stroke-width=\"0.8\" stroke-linecap=\"round\"/><circle cx=\"-2\" cy=\"-5\" r=\"1\" fill=\"#2a1a10\"/><circle cx=\"2\" cy=\"-5\" r=\"1\" fill=\"#2a1a10\"/></g></g>")));
}, 6, "", true);
star5_60 = Fn((V _arrowThis417, int _argc407, V q_413, V k_414, V col_415, V rot_416, V[] _rest408) => {
return ((V)(string.Concat("<path transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_413)), ") scale(", ToStr(Call(n4_24, V.Undef, k_414)), ") rotate(", ToStr((rot_416 is var _t418 && Truthy(_t418) ? _t418 : ((V)(0D)))), ")\" d=\"M0-5L1.4-1.6L5-1.6L2.2 0.6L3.2 4.4L0 2.2L-3.2 4.4L-2.2 0.6L-5-1.6L-1.4-1.6Z\" fill=\"", ToStr(col_415), "\" stroke=\"", ToStr(Call(ink_56, V.Undef, col_415)), "\" stroke-width=\"0.6\"/>")));
}, 4, "", true);
ripples_61 = Fn((V _arrowThis430, int _argc419, V p_425, V rx_426, V rz_427, V n_428, V[] _rest420) => {
MC[] _mc446 = _mc;
V d_429 = default;
d_429 = (_argc419 > 4 ? _rest420[0] : V.Undef);
return ((V)(string.Concat("<g transform=\"", ToStr(Call(planeH_26, V.Undef, p_425, ((V)(0.4)))), "\">", ToStr(InvokeC(Call(rep_22, V.Undef, (n_428 is var _t431 && Truthy(_t431) ? _t431 : ((V)(2D))), Fn((V _arrowThis439, int _argc432, V j_438, V _a435, V _a436, V _a437, V[] _rest433) => {
return ((V)(string.Concat("<ellipse cx=\"0\" cy=\"0\" rx=\"", ToStr(rx_426), "\" ry=\"", ToStr(rz_427), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.4\"><animate attributeName=\"rx\" values=\"", ToStr(rx_426), ";", NumStr((ToNum(rx_426) * 1.35)), "\" dur=\"", ToStr((d_429 is var _t440 && Truthy(_t440) ? _t440 : ((V)(2.6)))), "s\" begin=\"", NumStr((((-ToNum(j_438)) * ToNum((d_429 is var _t441 && Truthy(_t441) ? _t441 : ((V)(2.6))))) / 2D)), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"", ToStr(rz_427), ";", NumStr((ToNum(rz_427) * 1.35)), "\" dur=\"", ToStr((d_429 is var _t442 && Truthy(_t442) ? _t442 : ((V)(2.6)))), "s\" begin=\"", NumStr((((-ToNum(j_438)) * ToNum((d_429 is var _t443 && Truthy(_t443) ? _t443 : ((V)(2.6))))) / 2D)), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"", ToStr((d_429 is var _t444 && Truthy(_t444) ? _t444 : ((V)(2.6)))), "s\" begin=\"", NumStr((((-ToNum(j_438)) * ToNum((d_429 is var _t445 && Truthy(_t445) ? _t445 : ((V)(2.6))))) / 2D)), "s\" repeatCount=\"indefinite\"/></ellipse>")));
}, 1, "", true)), "join", ref _mc446[7], ((V)("")))), "</g>")));
}, 5, "", true);
HUE_62 = ((V)("<filter id=\"bhBlue\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feColorMatrix type=\"hueRotate\" values=\"190\"/></filter>"));
GLW_63 = ((V)("<radialGradient id=\"bhG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff2b0\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#fff2b0\" stop-opacity=\"0\"/></radialGradient><radialGradient id=\"bhC\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#bffcff\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"#4fe0f0\" stop-opacity=\"0\"/></radialGradient>"));
glowAt_64 = Fn((V _arrowThis457, int _argc447, V q_453, V r_454, V id_455, V op_456, V[] _rest448) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_21, V.Undef, GetI(q_453, 0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, GetI(q_453, 1))), "\" rx=\"", ToStr(Call(f1_21, V.Undef, r_454)), "\" ry=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(r_454) * 0.8))))), "\" fill=\"url(#", ToStr((id_455 is var _t458 && Truthy(_t458) ? _t458 : ((V)("bhG")))), ")\" opacity=\"", ToStr((op_456 is var _t459 && Truthy(_t459) ? _t459 : ((V)(1D)))), "\">", ToStr(Call(AN_54, V.Undef, ((V)("opacity")), ((V)(string.Concat(ToStr((op_456 is var _t460 && Truthy(_t460) ? _t460 : ((V)(1D)))), ";", ToStr(Call(n4_24, V.Undef, ((V)((ToNum((op_456 is var _t461 && Truthy(_t461) ? _t461 : ((V)(1D)))) * 0.6))))), ";", ToStr((op_456 is var _t462 && Truthy(_t462) ? _t462 : ((V)(1D))))))), ((V)(2.2)))), "</ellipse>")));
}, 4, "", true);
SetC(N_42, "bLounger", Fn((V _arrowThis470, int _argc463, V S_469, V _a466, V _a467, V _a468, V[] _rest464) => {
IC[] _ic600 = _ic;
V t_471 = default;
V H_472 = default;
V D_473 = default;
V back_474 = default;
t_471 = Call(T_48, V.Undef, S_469);
H_472 = GetIdx(Arr(((V)(13D)), ((V)(18D)), ((V)(20D)), ((V)(22D)), ((V)(18D))), (ToNum(t_471) - 1D));
D_473 = Lit(ref _sh[7], _ln[7], ((V)((SEqN(t_471, 4D) ? 160D : 150D))), ((V)((SEqN(t_471, 4D) ? 104D : 62D))), ((V)("sun")), (SEqN(t_471, 4D) ? Arr(Lit(ref _sh[4], _ln[4], ((V)((-18D))), ((V)(4D)), Add(H_472, ((V)(8D))), ((V)("sun"))), Lit(ref _sh[5], _ln[5], ((V)(34D)), ((V)(4D)), Add(H_472, ((V)(8D))), ((V)("sun")))) : Arr(Lit(ref _sh[6], _ln[6], ((V)(14D)), ((V)(2D)), Add(H_472, ((V)(4D))), ((V)("sun"))))));
back_474 = Fn((V _arrowThis487, int _argc475, V z0_481, V z1_482, V c_483, V y0_484, V[] _rest476) => {
V th_485 = default;
V o2_486 = default;
th_485 = (_argc475 > 4 ? _rest476[0] : V.Undef);
o2_486 = (_argc475 > 5 ? _rest476[1] : V.Undef);
return Call(prismZ_18, V.Undef, z0_481, z1_482, Arr(Arr(((V)((-40D))), y0_484), Arr(((V)((-36D))), Add(y0_484, th_485)), Arr(((V)((-62D))), Add(Add(y0_484, ((V)(40D))), th_485)), Arr(((V)((-68D))), Add(y0_484, ((V)(40D))))), c_483, (o2_486 is var _t488 && Truthy(_t488) ? _t488 : NewObj(0).V));
}, 6, "", true);
SetC(D_473, "build", Fn((V _arrowThis496, int _argc489, V P_495, V _a492, V _a493, V _a494, V[] _rest490) => {
MC[] _mc511 = _mc;
V o_497 = default;
o_497 = Arr();
if (SEqN(t_471, 1D)) {
InvokeC(Arr(Arr(((V)((-60D))), ((V)((-22D)))), Arr(((V)((-60D))), ((V)(22D))), Arr(((V)(58D)), ((V)((-22D)))), Arr(((V)(58D)), ((V)(22D)))), "forEach", ref _mc511[9], Fn((V _arrowThis509, int _argc498, V _a500, V _a501, V _a502, V _a503, V[] _rest499) => {
MC[] _mc510 = _mc;
V x_506 = default;
V z_508 = default;
{ V _t504 = ListOf(_a500);
{ V _t505 = GetIdx(_t504, 0D);
x_506 = _t505; }
{ V _t507 = GetIdx(_t504, 1D);
z_508 = _t507; }
}
return PushC(o_497, ref _mc510[8], Call(cyl_14, V.Undef, x_506, ((V)(0D)), z_508, ((V)(1.6)), H_472, ((V)("#b8bec4")), Call(mt_28, V.Undef, Lit(ref _sh[8], _ln[8], ((V)(6D))))));
}, 1, "", true));
InvokeC(Arr(((V)((-23D))), ((V)(23D))), "forEach", ref _mc511[11], Fn((V _arrowThis519, int _argc512, V z_518, V _a515, V _a516, V _a517, V[] _rest513) => {
MC[] _mc520 = _mc;
return PushC(o_497, ref _mc520[10], Call(box_12, V.Undef, ((V)(0D)), H_472, z_518, ((V)(128D)), ((V)(2D)), ((V)(2.4)), ((V)("#c9cdd2")), Call(mt_28, V.Undef, Lit(ref _sh[9], _ln[9], ((V)(1D))))));
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(8D)), Fn((V _arrowThis528, int _argc521, V i_527, V _a524, V _a525, V _a526, V[] _rest522) => {
MC[] _mc529 = _mc;
if (SEqN(i_527, 3D)) {
return default;
}
PushC(o_497, ref _mc529[12], Call(box_12, V.Undef, ((V)(((-38D) + (ToNum(i_527) * 14D)))), ((V)((ToNum(H_472) - 0.4))), ((V)(0D)), ((V)(9D)), ((V)(1.4)), ((V)(44D)), ((V)((NumTruthy((ToNum(i_527) % 2D)) ? "#f1f0e6" : "#7fbf7a"))), Call(fb_47, V.Undef, Lit(ref _sh[10], _ln[10], ((V)(0.6))))));
return default;
}, 1, "", true));
InvokeC(o_497, "push", ref _mc511[13], Call(back_474, V.Undef, ((V)((-22D))), ((V)(22D)), ((V)("#7fbf7a")), H_472, ((V)(2D)), Call(fb_47, V.Undef)), Call(box_12, V.Undef, ((V)((-12D))), ((V)((ToNum(H_472) - 3D))), ((V)(18D)), ((V)(8D)), ((V)(3D)), ((V)(6D)), ((V)("#7fbf7a")), Call(fb_47, V.Undef, Lit(ref _sh[11], _ln[11], ((V)(0.6))))));
} else {
if (SEqN(t_471, 2D)) {
InvokeC(Arr(Arr(((V)((-58D))), ((V)((-24D)))), Arr(((V)((-58D))), ((V)(24D))), Arr(((V)(56D)), ((V)((-24D)))), Arr(((V)(56D)), ((V)(24D)))), "forEach", ref _mc511[15], Fn((V _arrowThis541, int _argc530, V _a532, V _a533, V _a534, V _a535, V[] _rest531) => {
MC[] _mc542 = _mc;
V x_538 = default;
V z_540 = default;
{ V _t536 = ListOf(_a532);
{ V _t537 = GetIdx(_t536, 0D);
x_538 = _t537; }
{ V _t539 = GetIdx(_t536, 1D);
z_540 = _t539; }
}
return PushC(o_497, ref _mc542[14], Call(box_12, V.Undef, x_538, ((V)(0D)), z_540, ((V)(4D)), H_472, ((V)(4D)), ((V)("#b8804a")), Call(wd_29, V.Undef, Lit(ref _sh[12], _ln[12], ((V)(0.8))))));
}, 1, "", true));
InvokeC(Arr(((V)((-25D))), ((V)(25D))), "forEach", ref _mc511[17], Fn((V _arrowThis550, int _argc543, V z_549, V _a546, V _a547, V _a548, V[] _rest544) => {
MC[] _mc551 = _mc;
return PushC(o_497, ref _mc551[16], Call(box_12, V.Undef, ((V)(0D)), ((V)((ToNum(H_472) - 3D))), z_549, ((V)(124D)), ((V)(4D)), ((V)(3D)), ((V)("#c48a52")), Call(wd_29, V.Undef, Lit(ref _sh[13], _ln[13], ((V)(1D))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-24D))), ((V)((-8D))), ((V)("#e2554a"))), Arr(((V)((-8D))), ((V)(8D)), ((V)("#fffaf1"))), Arr(((V)(8D)), ((V)(24D)), ((V)("#e2554a")))), "forEach", ref _mc511[19], Fn((V _arrowThis565, int _argc552, V _a554, V _a555, V _a556, V _a557, V[] _rest553) => {
MC[] _mc566 = _mc;
V a_560 = default;
V b_562 = default;
V c_564 = default;
{ V _t558 = ListOf(_a554);
{ V _t559 = GetIdx(_t558, 0D);
a_560 = _t559; }
{ V _t561 = GetIdx(_t558, 1D);
b_562 = _t561; }
{ V _t563 = GetIdx(_t558, 2D);
c_564 = _t563; }
}
InvokeC(o_497, "push", ref _mc566[18], Call(box_12, V.Undef, ((V)(10D)), ((V)((ToNum(H_472) - 1D))), ((V)((ToNum(Add(a_560, b_562)) / 2D))), ((V)(100D)), ((V)(2.6)), ((V)((ToNum(b_562) - ToNum(a_560)))), c_564, Call(fb_47, V.Undef, Lit(ref _sh[14], _ln[14], ((V)(0.6))))), Call(back_474, V.Undef, a_560, b_562, c_564, ((V)((ToNum(H_472) - 1D))), ((V)(2.6)), Call(fb_47, V.Undef)));
return default;
}, 1, "", true));
} else {
if (SEqN(t_471, 3D)) {
InvokeSpread(o_497, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(140D)), ((V)((ToNum(H_472) - 6D))), ((V)(56D)), ((V)("#a8683a")), Call(wd_29, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(3D)), ((V)(1.4)))))).Spread(InvokeC(Arr(Arr(((V)((-64D))), ((V)((-24D)))), Arr(((V)((-64D))), ((V)(24D))), Arr(((V)(62D)), ((V)((-24D)))), Arr(((V)(62D)), ((V)(24D)))), "map", ref _mc511[20], Fn((V _arrowThis578, int _argc567, V _a569, V _a570, V _a571, V _a572, V[] _rest568) => {
V x_575 = default;
V z_577 = default;
{ V _t573 = ListOf(_a569);
{ V _t574 = GetIdx(_t573, 0D);
x_575 = _t574; }
{ V _t576 = GetIdx(_t573, 1D);
z_577 = _t576; }
}
return Call(box_12, V.Undef, x_575, ((V)(0D)), z_577, ((V)(6D)), ((V)(5D)), ((V)(6D)), ((V)("#7a4a24")), Call(wd_29, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(1D)))));
}, 1, "", true))).V);
InvokeC(o_497, "push", ref _mc511[21], Call(cush_13, V.Undef, ((V)(14D)), ((V)((ToNum(H_472) - 2D))), ((V)(0D)), ((V)(104D)), ((V)(8D)), ((V)(54D)), ((V)("#2f4f86")), Call(fb_47, V.Undef)), Call(back_474, V.Undef, ((V)((-26D))), ((V)(26D)), ((V)("#a8683a")), ((V)((ToNum(H_472) - 2D))), ((V)(3D)), Call(wd_29, V.Undef)), Call(back_474, V.Undef, ((V)((-25D))), ((V)(25D)), ((V)("#2f4f86")), Add(H_472, ((V)(1D))), ((V)(6D)), Call(fb_47, V.Undef)), Call(ball_15, V.Undef, ((V)((-44D))), Add(H_472, ((V)(18D))), ((V)(0D)), ((V)(8D)), ((V)("#fffaf1")), Call(fb_47, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(2.4)), ((V)(0.8)), ((V)(4D))))));
} else {
if (SEqN(t_471, 4D)) {
InvokeSpread(o_497, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(150D)), ((V)(12D)), ((V)(100D)), ((V)("#f4f1ea")), Call(pt_31, V.Undef, Lit(ref _sh[18], _ln[18], ((V)(4D)), ((V)(2D)))))).Add(Call(cush_13, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(142D)), ((V)(12D)), ((V)(92D)), ((V)("#ffffff")), Call(fb_47, V.Undef))).Spread(InvokeC(Arr(Arr(((V)((-77.6))), ((V)((-46D)))), Arr(((V)((-77.6))), ((V)(46D))), Arr(((V)(77.6)), ((V)((-46D)))), Arr(((V)(77.6)), ((V)(46D)))), "map", ref _mc511[22], Fn((V _arrowThis590, int _argc579, V _a581, V _a582, V _a583, V _a584, V[] _rest580) => {
V x_587 = default;
V z_589 = default;
{ V _t585 = ListOf(_a581);
{ V _t586 = GetIdx(_t585, 0D);
x_587 = _t586; }
{ V _t588 = GetIdx(_t585, 1D);
z_589 = _t588; }
}
return Call(cyl_14, V.Undef, x_587, ((V)(0D)), z_589, ((V)(2.6)), ((V)(94D)), ((V)("#e2b14a")), Call(mt_28, V.Undef, Lit(ref _sh[19], _ln[19], ((V)(8D)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(94D)), ((V)(0D)), ((V)(160D)), ((V)(5D)), ((V)(104D)), ((V)("#f4f1ea")), Call(fb_47, V.Undef, Lit(ref _sh[20], _ln[20], ((V)(3D)))))).Spread(InvokeC(Arr(((V)((-40D))), ((V)(0D)), ((V)(40D))), "map", ref _mc511[23], Fn((V _arrowThis599, int _argc591, V x_597, V i_598, V _a595, V _a596, V[] _rest592) => {
return Call(ball_15, V.Undef, x_597, ((V)(24D)), ((V)((-38D))), ((V)(9D)), GetK(Arr(((V)("#3fb0c8")), ((V)("#ffd66b")), ((V)("#3fb0c8"))), i_598), Call(fb_47, V.Undef, Lit(ref _sh[21], _ln[21], ((V)(1.8)), ((V)(1.1)), ((V)(0.7)), ((V)(4D)))));
}, 2, "", true))).V);
} else {
InvokeC(o_497, "push", ref _mc511[24], Call(ball_15, V.Undef, ((V)(10D)), ((V)((ToNum(H_472) - 4D))), ((V)(0D)), ((V)(52D)), ((V)("#ffe6dc")), Call(cer_30, V.Undef, Lit(ref _sh[22], _ln[22], ((V)(1.4)), ((V)(0.28)), ((V)(0.62)), ((V)(4D)), ((V)(20D)), ((V)(1D))))), Call(prismZ_18, V.Undef, ((V)((-26D))), ((V)(26D)), Arr(Arr(((V)((-44D))), ((V)((ToNum(H_472) - 8D)))), Arr(((V)((-30D))), H_472), Arr(((V)((-64D))), Add(H_472, ((V)(44D)))), Arr(((V)((-78D))), Add(H_472, ((V)(30D))))), ((V)("#ffd6c8")), Call(cer_30, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(1D))))), Call(ball_15, V.Undef, ((V)((-48D))), Add(H_472, ((V)(16D))), ((V)(0D)), ((V)(9D)), ((V)("#fffaf6")), Call(cer_30, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(2.2)), ((V)(0.9)), ((V)(5D)), ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(10D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(3D)), ((V)("#bfeffa")), Call(em_46, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(16D))))));
}
}
}
}
return o_497;
return default;
}, 1, "", true), ref _ic600[85]);
SetC(D_473, "fx", Fn((V _arrowThis608, int _argc601, V c_607, V _a604, V _a605, V _a606, V[] _rest602) => {
MC[] _mc635 = _mc;
IC[] _ic613 = _ic;
V p_609 = default;
V k_610 = default;
V f_611 = default;
V defs_612 = default;
p_609 = GetC(c_607, "p", ref _ic613[86]);
k_610 = GetC(c_607, "k", ref _ic613[87]);
f_611 = ((V)(""));
defs_612 = ((V)(""));
if (SEqN(t_471, 4D)) {
Call(rep_22, V.Undef, ((V)(14D)), Fn((V _arrowThis621, int _argc614, V i_620, V _a617, V _a618, V _a619, V[] _rest615) => {
double x_622 = 0;
V q_623 = default;
x_622 = ((-78D) + (ToNum(i_620) * 12D));
q_623 = Call(p_609, V.Undef, ((V)(x_622)), ((V)(94D)), ((V)(52D)));
f_611 = Add(f_611, Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q_623)), "l0 ", ToStr(Call(f1_21, V.Undef, ((V)((7D * ToNum(k_610))))))))), ((V)("none")), ((V)("#3fb0c8")), ((V)(1.4))));
return default;
}, 1, "", true));
}
if (SEqN(t_471, 5D)) {
defs_612 = GLW_63;
f_611 = Add(InvokeC(Call(rep_22, V.Undef, ((V)(7D)), Fn((V _arrowThis631, int _argc624, V i_630, V _a627, V _a628, V _a629, V[] _rest625) => {
double a_632 = 0;
V q0_633 = default;
V q1_634 = default;
a_632 = ((-0.7) + (ToNum(i_630) * 0.23));
q0_633 = Call(p_609, V.Undef, ((V)(10D)), Add(H_472, ((V)(9D))), ((V)(0D)));
q1_634 = Call(p_609, V.Undef, ((V)((10D + (FdLibm.Cos(a_632) * 66D)))), Add(H_472, ((V)(6D))), ((V)((FdLibm.Sin(a_632) * 32D))));
return Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q0_633)), "L", ToStr(Call(P2_25, V.Undef, q1_634))))), ((V)("none")), ((V)("#e8a898")), ((V)(1D)), ((V)(" opacity=\"0.7\"")));
return default;
}, 1, "", true)), "join", ref _mc635[25], ((V)(""))), Call(glowAt_64, V.Undef, Call(p_609, V.Undef, ((V)(10D)), ((V)(0D)), ((V)(0D))), ((V)((40D * ToNum(k_610)))), ((V)("bhC")), ((V)(0.7))));
}
if (SEqN(t_471, 1D)) {
f_611 = Add(f_611, Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_609, Arr(Arr(((V)((-8D))), Add(H_472, ((V)(1.2))), ((V)((-10D)))), Arr(((V)(4D)), Add(H_472, ((V)(1.2))), ((V)((-6D)))), Arr(((V)((-2D))), Add(H_472, ((V)(1.2))), ((V)(4D))))), ((V)("#5a4a3a")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.5\""))));
}
return Lit(ref _sh[26], _ln[26], defs_612, f_611, Call(bbOf_27, V.Undef, Arr(Call(p_609, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)((-50D)))), Call(p_609, V.Undef, ((V)(80D)), ((V)(0D)), ((V)(50D))), Call(p_609, V.Undef, ((V)((-80D))), ((V)(100D)), ((V)(0D))), Call(p_609, V.Undef, ((V)(80D)), ((V)(100D)), ((V)(0D))), Call(p_609, V.Undef, ((V)((-70D))), Add(H_472, ((V)(50D))), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic600[88]);
return D_473;
return default;
}, 1, "", true), ref _ic259[89]);
UMB_65 = Arr(Lit(ref _sh[27], _ln[27], Arr(((V)("#c9b8a0")), ((V)("#b4c4bc"))), ((V)(52D)), ((V)(18D)), ((V)(72D)), ((V)("#9aa1a6")), Arr(((V)("#b8b0a0")))), Lit(ref _sh[28], _ln[28], Arr(((V)("#ff6a5a")), ((V)("#ffb340")), ((V)("#ffe066")), ((V)("#6fd06a")), ((V)("#4fb0f0")), ((V)("#a07af0"))), ((V)(58D)), ((V)(20D)), ((V)(80D)), ((V)("#ffffff")), Arr(((V)("#4fb0f0")), ((V)("#ffffff")))), Lit(ref _sh[29], _ln[29], Arr(((V)("#d8b46a")), ((V)("#c9a45a"))), ((V)(56D)), ((V)(24D)), ((V)(78D)), ((V)("#8a5a2c")), Arr(((V)("#e3946a")), ((V)("#fff1d8"))), ((V)("#c49a50")), ((V)(16D))), Lit(ref _sh[30], _ln[30], Arr(((V)("#ffffff")), ((V)("#2f9fb8"))), ((V)(60D)), ((V)(20D)), ((V)(82D)), ((V)("#e2b14a")), Arr(((V)("#2f9fb8")), ((V)("#ffffff"))), ((V)(1D)), ((V)("#e2b14a"))), Lit(ref _sh[31], _ln[31], Arr(((V)("#ffe6dc")), ((V)("#ffd0c4"))), ((V)(64D)), ((V)(26D)), ((V)(86D)), ((V)("#f4e6d8")), Arr(((V)("#ffd6c8")), ((V)("#fffaf6"))), ((V)(1D)), ((V)(14D))));
SetC(N_42, "bUmbrella", Fn((V _arrowThis643, int _argc636, V S_642, V _a639, V _a640, V _a641, V[] _rest637) => {
IC[] _ic669 = _ic;
V t_644 = default;
V U_645 = default;
V D_646 = default;
t_644 = Call(T_48, V.Undef, S_642);
U_645 = GetIdx(UMB_65, (ToNum(t_644) - 1D));
D_646 = Lit(ref _sh[33], _ln[33], ((V)(130D)), ((V)(110D)), ((V)("nap")), Arr(Lit(ref _sh[32], _ln[32], ((V)((-4D))), ((V)(20D)), ((V)(3D)), ((V)("nap")))));
SetC(D_646, "build", Fn((V _arrowThis654, int _argc647, V P_653, V _a650, V _a651, V _a652, V[] _rest648) => {
MC[] _mc668 = _mc;
IC[] _ic656 = _ic;
V o_655 = default;
o_655 = Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-16D))), ((V)(2.2)), Add(GetC(U_645, "y", ref _ic656[90]), GetC(U_645, "h", ref _ic656[91])), GetC(U_645, "pole", ref _ic656[92]), Call(mt_28, V.Undef, Lit(ref _sh[34], _ln[34], ((V)(8D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-16D))), ((V)(6D)), ((V)(2D)), SANDD_50, Call(pt_31, V.Undef, Lit(ref _sh[35], _ln[35], ((V)(12D))))));
InvokeC(GetC(U_645, "towel", ref _ic656[95]), "forEach", ref _mc668[27], Fn((V _arrowThis665, int _argc657, V c_663, V i_664, V _a661, V _a662, V[] _rest658) => {
MC[] _mc667 = _mc;
IC[] _ic666 = _ic;
return PushC(o_655, ref _mc667[26], Call(box_12, V.Undef, ((V)((-4D))), ((V)(0D)), ((V)((20D + ((ToNum(i_664) - ((ToNum(GetLen(GetC(U_645, "towel", ref _ic666[93]))) - 1D) / 2D)) * 18D)))), ((V)(74D)), ((V)(1.4)), ((V)((GtN(GetLen(GetC(U_645, "towel", ref _ic666[94])), 1D) ? 18D : 40D))), c_663, Call(fb_47, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(1D))))));
}, 2, "", true));
if (SEqN(t_644, 5D)) {
PushC(o_655, ref _mc668[28], Call(ball_15, V.Undef, ((V)(0D)), Add(Add(GetC(U_645, "y", ref _ic656[96]), GetC(U_645, "h", ref _ic656[97])), ((V)(6D))), ((V)((-16D))), ((V)(6D)), ((V)("#fffaf6")), Call(cer_30, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(1D)), ((V)(5D))))));
}
return o_655;
return default;
}, 1, "", true), ref _ic669[98]);
SetC(D_646, "fx", Fn((V _arrowThis677, int _argc670, V c_676, V _a673, V _a674, V _a675, V[] _rest671) => {
IC[] _ic682 = _ic;
V p_678 = default;
V k_679 = default;
V f_680 = default;
V defs_681 = default;
p_678 = GetC(c_676, "p", ref _ic682[99]);
k_679 = GetC(c_676, "k", ref _ic682[100]);
f_680 = Call(cone_57, V.Undef, p_678, k_679, Lit(ref _sh[38], _ln[38], GetC(U_645, "y", ref _ic682[101]), GetC(U_645, "h", ref _ic682[102]), GetC(U_645, "R", ref _ic682[103]), (GetC(U_645, "n", ref _ic682[104]) is var _t683 && Truthy(_t683) ? _t683 : ((V)(12D))), GetC(U_645, "cols", ref _ic682[105]), ((V)((-16D))), GetC(U_645, "fringe", ref _ic682[106]), GetC(U_645, "scallop", ref _ic682[107]), GetC(U_645, "tassel", ref _ic682[108]), ((V)(9D))));
defs_681 = GLW_63;
if (SEqN(t_644, 1D)) {
Tup q_684 = default;
q_684 = CallT(p_678, V.Undef, ((V)(18D)), Add(GetC(U_645, "y", ref _ic682[109]), ((V)(6D))), ((V)(10D)));
f_680 = Add(f_680, Add(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_684.Get(0)) - (7D * ToNum(k_679))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_684.Get(1)) - (4D * ToNum(k_679))))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((12D * ToNum(k_679)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-2D) * ToNum(k_679)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((1D * ToNum(k_679)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((8D * ToNum(k_679)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-12D) * ToNum(k_679)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_679)))))), "Z"))), ((V)("#9fa88a")), ((V)("#5e584e")), ((V)(0.8))), Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_684.Get(0)) - (5D * ToNum(k_679))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_684.Get(1)) - (2D * ToNum(k_679))))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((8D * ToNum(k_679)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((3D * ToNum(k_679))))))))), ((V)("none")), ((V)("#5e584e")), ((V)(0.6)), ((V)(" stroke-dasharray=\"1.4 1.4\"")))));
}
if (SEqN(t_644, 2D)) {
V q_685 = default;
q_685 = Call(p_678, V.Undef, ((V)(30D)), ((V)(0.4)), ((V)(24D)));
f_680 = ((V)(JsStrBuf.Begin().V(f_680).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_685)), ") scale(", ToStr(Call(n4_24, V.Undef, k_679)), ")\"><ellipse cx=\"0\" cy=\"0\" rx=\"4\" ry=\"2\" fill=\"#ff6a5a\" stroke=\"#8a2a20\" stroke-width=\"0.6\"/><ellipse cx=\"9\" cy=\"1\" rx=\"4\" ry=\"2\" fill=\"#ff6a5a\" stroke=\"#8a2a20\" stroke-width=\"0.6\"/></g>")).End()));
}
if (SEqN(t_644, 5D)) {
f_680 = Add(f_680, Call(glowAt_64, V.Undef, Call(p_678, V.Undef, ((V)(0D)), Add(Add(GetC(U_645, "y", ref _ic682[110]), GetC(U_645, "h", ref _ic682[111])), ((V)(6D))), ((V)((-16D)))), ((V)((22D * ToNum(k_679)))), ((V)("bhG")), ((V)(0.8))));
}
return Lit(ref _sh[39], _ln[39], defs_681, f_680, Call(bbOf_27, V.Undef, Arr(Call(p_678, V.Undef, ((V)((-ToNum(GetC(U_645, "R", ref _ic682[112]))))), GetC(U_645, "y", ref _ic682[113]), ((V)(((-16D) - ToNum(GetC(U_645, "R", ref _ic682[114])))))), Call(p_678, V.Undef, GetC(U_645, "R", ref _ic682[115]), GetC(U_645, "y", ref _ic682[116]), Add(((V)((-16D))), GetC(U_645, "R", ref _ic682[117]))), Call(p_678, V.Undef, ((V)(0D)), Add(Add(GetC(U_645, "y", ref _ic682[118]), GetC(U_645, "h", ref _ic682[119])), ((V)(12D))), ((V)((-16D)))), Call(p_678, V.Undef, ((V)((-50D))), ((V)(0D)), ((V)(50D))), Call(p_678, V.Undef, ((V)(46D)), ((V)(0D)), ((V)(50D))), Call(p_678, V.Undef, ((V)((-ToNum(GetC(U_645, "R", ref _ic682[120]))))), ((V)((ToNum(GetC(U_645, "y", ref _ic682[121])) - 12D))), ((V)((-16D)))), Call(p_678, V.Undef, GetC(U_645, "R", ref _ic682[122]), ((V)((ToNum(GetC(U_645, "y", ref _ic682[123])) - 12D))), ((V)((-16D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic669[124]);
return D_646;
return default;
}, 1, "", true), ref _ic259[125]);
SetC(N_42, "bTowel", Fn((V _arrowThis693, int _argc686, V S_692, V _a689, V _a690, V _a691, V[] _rest687) => {
IC[] _ic720 = _ic;
V t_694 = default;
V round_695 = default;
V D_696 = default;
t_694 = Call(T_48, V.Undef, S_692);
round_695 = (SEqN(t_694, 3D) ? V.True : V.False);
D_696 = Lit(ref _sh[41], _ln[41], ((V)((Truthy(round_695) ? 96D : 110D))), ((V)((Truthy(round_695) ? 96D : 60D))), ((V)(1D)), ((V)("sun")), Arr(Lit(ref _sh[40], _ln[40], ((V)((Truthy(round_695) ? 0D : 6D))), ((V)(2D)), ((V)((SEqN(t_694, 4D) ? 7D : 2D))), ((V)("sun")))));
SetC(D_696, "build", Fn((V _arrowThis704, int _argc697, V P_703, V _a700, V _a701, V _a702, V[] _rest698) => {
MC[] _mc706 = _mc;
V o_705 = default;
o_705 = Arr();
if (SEqN(t_694, 1D)) {
PushC(o_705, ref _mc706[29], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(1.2)), ((V)(54D)), ((V)("#c9c4b6")), Call(fb_47, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(2D))))));
} else {
if (SEqN(t_694, 2D)) {
InvokeC(Arr(Arr(((V)("#3fb0c8")), ((V)((-18D)))), Arr(((V)("#ffffff")), ((V)((-6D)))), Arr(((V)("#ffd23f")), ((V)(6D))), Arr(((V)("#ffffff")), ((V)(18D)))), "forEach", ref _mc706[31], Fn((V _arrowThis718, int _argc707, V _a709, V _a710, V _a711, V _a712, V[] _rest708) => {
MC[] _mc719 = _mc;
V c_715 = default;
V z_717 = default;
{ V _t713 = ListOf(_a709);
{ V _t714 = GetIdx(_t713, 0D);
c_715 = _t714; }
{ V _t716 = GetIdx(_t713, 1D);
z_717 = _t716; }
}
return PushC(o_705, ref _mc719[30], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), z_717, ((V)(104D)), ((V)(1.4)), ((V)(12.2)), c_715, Call(fb_47, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(1D))))));
}, 1, "", true));
} else {
if (SEqN(t_694, 3D)) {
InvokeC(o_705, "push", ref _mc706[32], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(46D)), ((V)(1.4)), ((V)("#e3946a")), Call(fb_47, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(28D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(0D)), ((V)(34D)), ((V)(0.4)), ((V)("#ffd66b")), Call(fb_47, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(28D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(1.8)), ((V)(0D)), ((V)(20D)), ((V)(0.4)), ((V)("#2f9fb8")), Call(fb_47, V.Undef, Lit(ref _sh[46], _ln[46], ((V)(24D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(2.2)), ((V)(0D)), ((V)(8D)), ((V)(0.4)), ((V)("#fff1d8")), Call(fb_47, V.Undef, Lit(ref _sh[47], _ln[47], ((V)(16D))))));
} else {
if (SEqN(t_694, 4D)) {
InvokeC(o_705, "push", ref _mc706[33], Call(cush_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(108D)), ((V)(6D)), ((V)(58D)), ((V)("#f4efe4")), Call(fb_47, V.Undef)), Call(ball_15, V.Undef, ((V)((-42D))), ((V)(9D)), ((V)((-6D))), ((V)(8D)), ((V)("#2f9fb8")), Call(fb_47, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(1.2)), ((V)(0.6)), ((V)(1.7)), ((V)(4D))))), Call(ball_15, V.Undef, ((V)((-42D))), ((V)(9D)), ((V)(14D)), ((V)(7D)), ((V)("#ffd66b")), Call(fb_47, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(1.1)), ((V)(0.6)), ((V)(1.4)), ((V)(4D))))));
} else {
InvokeC(o_705, "push", ref _mc706[34], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(108D)), ((V)(1.8)), ((V)(60D)), ((V)("#e8b84a")), Call(fb_47, V.Undef, Lit(ref _sh[50], _ln[50], ((V)(2D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.8)), ((V)(0D)), ((V)(92D)), ((V)(0.4)), ((V)(44D)), ((V)("#f6d77a")), Call(fb_47, V.Undef, Lit(ref _sh[51], _ln[51], ((V)(2D)), ((V)(1D))))));
}
}
}
}
return o_705;
return default;
}, 1, "", true), ref _ic720[126]);
SetC(D_696, "fx", Fn((V _arrowThis728, int _argc721, V c_727, V _a724, V _a725, V _a726, V[] _rest722) => {
MC[] _mc754 = _mc;
IC[] _ic732 = _ic;
V p_729 = default;
V k_730 = default;
JsStrBuf f_731 = null;
p_729 = GetC(c_727, "p", ref _ic732[127]);
k_730 = GetC(c_727, "k", ref _ic732[128]);
f_731 = new JsStrBuf("");
if (SEqN(t_694, 1D)) {
InvokeC(Arr(Arr(((V)((-20D))), ((V)((-8D)))), Arr(((V)(24D)), ((V)(12D))), Arr(((V)(8D)), ((V)((-14D))))), "forEach", ref _mc754[36], Fn((V _arrowThis744, int _argc733, V _a735, V _a736, V _a737, V _a738, V[] _rest734) => {
MC[] _mc753 = _mc;
V x_741 = default;
V z_743 = default;
{ V _t739 = ListOf(_a735);
{ V _t740 = GetIdx(_t739, 0D);
x_741 = _t740; }
{ V _t742 = GetIdx(_t739, 1D);
z_743 = _t742; }
}
return ((V)(f_731.V(Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_729, InvokeC(Call(ellPts_41, V.Undef, x_741, z_743, ((V)(4D)), ((V)(3D)), ((V)(8D))), "map", ref _mc753[35], FnTup((V _arrowThis752, int _argc745, V q_751, V _a748, V _a749, V _a750, V[] _rest746) => {
return new Tup(GetI(q_751, 0), ((V)(1.3)), GetI(q_751, 1));
}, 1, "", true))), SANDD_50, ((V)("#8a7a5c")), ((V)(0.5)))).Str));
}, 1, "", true));
f_731.V(Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_729, Arr(Arr(((V)(50D)), ((V)(1.3)), ((V)((-27D)))), Arr(((V)(56D)), ((V)(1.3)), ((V)((-20D)))), Arr(((V)(50D)), ((V)(1.3)), ((V)((-14D)))))), ((V)("#a8a294")), ((V)("")), ((V)(0D))));
}
if (SEqN(t_694, 2D)) {
V q_755 = default;
q_755 = Call(p_729, V.Undef, ((V)(60D)), ((V)(0.5)), ((V)(30D)));
f_731.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_755)), ") scale(", ToStr(Call(n4_24, V.Undef, k_730)), ")\"><ellipse cx=\"0\" cy=\"0\" rx=\"3.4\" ry=\"7\" fill=\"#e2554a\" stroke=\"#7a2a20\" stroke-width=\"0.6\" transform=\"rotate(70)\"/><ellipse cx=\"6\" cy=\"4\" rx=\"3.4\" ry=\"7\" fill=\"#e2554a\" stroke=\"#7a2a20\" stroke-width=\"0.6\" transform=\"rotate(70 6 4)\"/></g>"));
}
if (SEqN(t_694, 3D)) {
Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis763, int _argc756, V i_762, V _a759, V _a760, V _a761, V[] _rest757) => {
double a_764 = 0;
a_764 = (((ToNum(i_762) / 12D) * 2D) * PI_43);
f_731.V(Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_729, Arr(Arr(((V)((FdLibm.Cos(a_764) * 22D))), ((V)(2.4)), ((V)((FdLibm.Sin(a_764) * 22D)))), Arr(((V)((FdLibm.Cos((a_764 + 0.18)) * 32D))), ((V)(2.4)), ((V)((FdLibm.Sin((a_764 + 0.18)) * 32D)))), Arr(((V)((FdLibm.Cos((a_764 - 0.18)) * 32D))), ((V)(2.4)), ((V)((FdLibm.Sin((a_764 - 0.18)) * 32D)))))), ((V)((NumTruthy((ToNum(i_762) % 2D)) ? "#fff1d8" : "#ff9d6a"))), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.9\""))));
return default;
}, 1, "", true));
}
if (SEqN(t_694, 5D)) {
InvokeC(Arr(Arr(((V)((-54D))), ((V)((-30D)))), Arr(((V)(54D)), ((V)((-30D)))), Arr(((V)((-54D))), ((V)(30D))), Arr(((V)(54D)), ((V)(30D)))), "forEach", ref _mc754[37], Fn((V _arrowThis776, int _argc765, V _a767, V _a768, V _a769, V _a770, V[] _rest766) => {
V q_777 = default;
V x_773 = default;
V z_775 = default;
{ V _t771 = ListOf(_a767);
{ V _t772 = GetIdx(_t771, 0D);
x_773 = _t772; }
{ V _t774 = GetIdx(_t771, 1D);
z_775 = _t774; }
}
q_777 = Call(p_729, V.Undef, x_773, ((V)(1D)), z_775);
f_731.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q_777)), "l", ToStr(Call(f1_21, V.Undef, ((V)((GtN(x_773, 0D) ? 4D : (-4D)))))), " 4"))), ((V)("none")), ((V)("#c9961f")), ((V)(2D)))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, Add(GetI(q_777, 0), ((V)((GtN(x_773, 0D) ? 4D : (-4D))))))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, Add(GetI(q_777, 1), ((V)(5D))))), "\" r=\"1.8\" fill=\"#e2b14a\"/>"));
return default;
}, 1, "", true));
f_731.S(string.Concat("<g transform=\"", ToStr(Call(planeH_26, V.Undef, p_729, ((V)(2.3)))), "\"><rect x=\"-46\" y=\"-22\" width=\"92\" height=\"44\" fill=\"url(#bhSh)\"/></g>"));
}
return Lit(ref _sh[52], _ln[52], ((V)((SEqN(t_694, 5D) ? "<linearGradient id=\"bhSh\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.2\" gradientTransform=\"translate(-1 0)\"><stop offset=\"0.35\" stop-color=\"#fff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff\" stop-opacity=\"0.7\"/><stop offset=\"0.65\" stop-color=\"#fff\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-1 0;1 0;1 0\" dur=\"4s\" repeatCount=\"indefinite\"/></linearGradient>" : ""))), ((V)(f_731.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_729, V.Undef, ((V)((-66D))), ((V)(0D)), ((V)((-40D)))), Call(p_729, V.Undef, ((V)(66D)), ((V)(0D)), ((V)(40D))), Call(p_729, V.Undef, ((V)((-66D))), ((V)(0D)), ((V)(40D))), Call(p_729, V.Undef, ((V)(66D)), ((V)(0D)), ((V)((-40D)))), Call(p_729, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic720[129]);
return D_696;
return default;
}, 1, "", true), ref _ic259[130]);
SetC(N_42, "bCastle", Fn((V _arrowThis785, int _argc778, V S_784, V _a781, V _a782, V _a783, V[] _rest779) => {
IC[] _ic824 = _ic;
V t_786 = default;
V sc_787 = default;
V D_788 = default;
V tower_789 = default;
t_786 = Call(T_48, V.Undef, S_784);
sc_787 = (SEqN(t_786, 5D) ? ((V)("#cfeefa")) : SAND_49);
D_788 = Lit(ref _sh[54], _ln[54], GetIdx(Arr(((V)(70D)), ((V)(90D)), ((V)(120D)), ((V)(140D)), ((V)(130D))), (ToNum(t_786) - 1D)), GetIdx(Arr(((V)(60D)), ((V)(70D)), ((V)(100D)), ((V)(110D)), ((V)(100D))), (ToNum(t_786) - 1D)), ((V)("build")), Lit(ref _sh[53], _ln[53], ((V)(0D)), GetIdx(Arr(((V)(44D)), ((V)(50D)), ((V)(64D)), ((V)(70D)), ((V)(64D))), (ToNum(t_786) - 1D))));
tower_789 = Fn((V _arrowThis802, int _argc790, V o_796, V x_797, V z_798, V r_799, V[] _rest791) => {
MC[] _mc803 = _mc;
V h_800 = default;
V cap_801 = default;
h_800 = (_argc790 > 4 ? _rest791[0] : V.Undef);
cap_801 = (_argc790 > 5 ? _rest791[1] : V.Undef);
PushC(o_796, ref _mc803[38], Call(cyl_14, V.Undef, x_797, ((V)(0D)), z_798, r_799, h_800, sc_787, (SEqN(t_786, 5D) ? Call(em_46, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.08))), Arr(h_800, ((V)(0D)), ((V)(0.94)))))) : Call(pt_31, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.1))), Arr(((V)((ToNum(h_800) * 0.6))), ((V)(0D)), ((V)(1D))), Arr(h_800, ((V)(0D)), ((V)(0.96)))))))));
if (SEqS(cap_801, "dome")) {
PushC(o_796, ref _mc803[39], Call(ball_15, V.Undef, x_797, h_800, z_798, ((V)((ToNum(r_799) * 0.95))), ((V)((SEqN(t_786, 4D) ? "#ffb3a0" : "#ffd6f0"))), Call(cer_30, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(1.1)), ((V)(4D)), ((V)(1D))))));
} else {
if (SEqS(cap_801, "spire")) {
PushC(o_796, ref _mc803[40], Call(cyl_14, V.Undef, x_797, h_800, z_798, ((V)((ToNum(r_799) * 0.9))), ((V)((ToNum(r_799) * 2.2))), ((V)("#bfeefa")), Call(em_46, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(r_799) * 2.2))), ((V)(0D)), ((V)(0.05))))))));
} else {
Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis811, int _argc804, V i_810, V _a807, V _a808, V _a809, V[] _rest805) => {
MC[] _mc813 = _mc;
double a_812 = 0;
a_812 = (((ToNum(i_810) / 6D) * 2D) * PI_43);
PushC(o_796, ref _mc813[41], Call(box_12, V.Undef, Add(x_797, ((V)(((FdLibm.Cos(a_812) * ToNum(r_799)) * 0.78)))), h_800, Add(z_798, ((V)(((FdLibm.Sin(a_812) * ToNum(r_799)) * 0.78)))), ((V)((ToNum(r_799) * 0.5))), ((V)(4D)), ((V)((ToNum(r_799) * 0.5))), sc_787, Call(pt_31, V.Undef, Lit(ref _sh[59], _ln[59], ((V)(0.6))))));
return default;
}, 1, "", true));
}
}
return default;
}, 6, "", true);
SetC(D_788, "build", Fn((V _arrowThis821, int _argc814, V P_820, V _a817, V _a818, V _a819, V[] _rest815) => {
MC[] _mc823 = _mc;
V o_822 = default;
o_822 = Arr();
if (SEqN(t_786, 1D)) {
InvokeC(o_822, "push", ref _mc823[42], Call(cyl_14, V.Undef, ((V)((-6D))), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(16D)), SAND_49, Call(pt_31, V.Undef, Lit(ref _sh[60], _ln[60], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.92))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.6))))))), Call(cyl_14, V.Undef, ((V)(18D)), ((V)(0D)), ((V)(10D)), ((V)(8D)), ((V)(12D)), SAND_49, Call(pt_31, V.Undef, Lit(ref _sh[61], _ln[61], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.8))))))), Call(cyl_14, V.Undef, ((V)((-26D))), ((V)(0D)), ((V)(18D)), ((V)(7D)), ((V)(12D)), ((V)("#e2554a")), Call(pt_31, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(12D)), ((V)(0D)), ((V)(1D))))))));
} else {
if (SEqN(t_786, 2D)) {
PushC(o_822, ref _mc823[43], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(14D)), ((V)(34D)), SAND_49, Call(pt_31, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(2D))))));
Call(tower_789, V.Undef, o_822, ((V)((-24D))), ((V)(0D)), ((V)(9D)), ((V)(26D)));
Call(tower_789, V.Undef, o_822, ((V)(24D)), ((V)(0D)), ((V)(9D)), ((V)(26D)));
Call(tower_789, V.Undef, o_822, ((V)(0D)), ((V)((-6D))), ((V)(11D)), ((V)(34D)));
PushC(o_822, ref _mc823[44], Call(cyl_14, V.Undef, ((V)(36D)), ((V)(0D)), ((V)(24D)), ((V)(7D)), ((V)(13D)), ((V)("#4fb0f0")), Call(pt_31, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(13D)), ((V)(0D)), ((V)(1D))))))));
} else {
if (SEqN(t_786, 3D)) {
PushC(o_822, ref _mc823[45], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-6D))), ((V)(64D)), ((V)(18D)), ((V)(44D)), SAND_49, Call(pt_31, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(2D))))));
Call(tower_789, V.Undef, o_822, ((V)((-32D))), ((V)((-6D))), ((V)(11D)), ((V)(30D)));
Call(tower_789, V.Undef, o_822, ((V)(32D)), ((V)((-6D))), ((V)(11D)), ((V)(30D)));
Call(tower_789, V.Undef, o_822, ((V)(0D)), ((V)((-14D))), ((V)(13D)), ((V)(44D)));
Call(tower_789, V.Undef, o_822, ((V)(0D)), ((V)(14D)), ((V)(8D)), ((V)(22D)));
} else {
if (SEqN(t_786, 4D)) {
InvokeC(o_822, "push", ref _mc823[46], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-6D))), ((V)(86D)), ((V)(20D)), ((V)(54D)), SAND_49, Call(pt_31, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(20D)), ((V)((-10D))), ((V)(50D)), ((V)(14D)), ((V)(30D)), SAND_49, Call(pt_31, V.Undef, Lit(ref _sh[67], _ln[67], ((V)(2D))))));
Call(tower_789, V.Undef, o_822, ((V)((-42D))), ((V)((-6D))), ((V)(12D)), ((V)(36D)), ((V)("dome")));
Call(tower_789, V.Undef, o_822, ((V)(42D)), ((V)((-6D))), ((V)(12D)), ((V)(36D)), ((V)("dome")));
Call(tower_789, V.Undef, o_822, ((V)(0D)), ((V)((-12D))), ((V)(15D)), ((V)(52D)), ((V)("dome")));
Call(tower_789, V.Undef, o_822, ((V)((-22D))), ((V)(18D)), ((V)(8D)), ((V)(26D)));
Call(tower_789, V.Undef, o_822, ((V)(22D)), ((V)(18D)), ((V)(8D)), ((V)(26D)));
} else {
PushC(o_822, ref _mc823[47], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-4D))), ((V)(70D)), ((V)(16D)), ((V)(46D)), ((V)("#e8f6fb")), Call(em_46, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(3D))))));
Call(tower_789, V.Undef, o_822, ((V)((-34D))), ((V)((-4D))), ((V)(10D)), ((V)(40D)), ((V)("spire")));
Call(tower_789, V.Undef, o_822, ((V)(34D)), ((V)((-4D))), ((V)(10D)), ((V)(40D)), ((V)("spire")));
Call(tower_789, V.Undef, o_822, ((V)(0D)), ((V)((-10D))), ((V)(13D)), ((V)(58D)), ((V)("spire")));
Call(tower_789, V.Undef, o_822, ((V)((-16D))), ((V)(16D)), ((V)(7D)), ((V)(26D)), ((V)("spire")));
Call(tower_789, V.Undef, o_822, ((V)(16D)), ((V)(16D)), ((V)(7D)), ((V)(26D)), ((V)("spire")));
}
}
}
}
return o_822;
return default;
}, 1, "", true), ref _ic824[131]);
SetC(D_788, "fx", Fn((V _arrowThis832, int _argc825, V c_831, V _a828, V _a829, V _a830, V[] _rest826) => {
MC[] _mc870 = _mc;
IC[] _ic838 = _ic;
V p_833 = default;
V k_834 = default;
JsStrBuf f_835 = null;
JsStrBuf u_836 = null;
JsStrBuf defs_837 = null;
p_833 = GetC(c_831, "p", ref _ic838[132]);
k_834 = GetC(c_831, "k", ref _ic838[133]);
f_835 = new JsStrBuf("");
u_836 = JsStrBuf.Local("");
defs_837 = JsStrBuf.Local("");
if (GeN(t_786, 3D)) {
V W_839 = default;
V W2_840 = default;
W_839 = Call(water_35, V.Undef, p_833, Lit(ref _sh[70], _ln[70], Lit(ref _sh[69], _ln[69], ((V)((SEqN(t_786, 3D) ? 52D : 66D))), ((V)((SEqN(t_786, 3D) ? 40D : 46D)))), ((V)(0.3)), GetC(WP_36, "kid", ref _ic838[134]), ((V)(3D)), ((V)(0.3))));
defs_837.V(GetC(W_839, "defs", ref _ic838[135]));
u_836.V(GetC(W_839, "svg", ref _ic838[136]));
W2_840 = ((V)(string.Concat("<g transform=\"", ToStr(Call(planeH_26, V.Undef, p_833, ((V)(0.5)))), "\"><ellipse cx=\"0\" cy=\"-4\" rx=\"", NumStr((SEqN(t_786, 3D) ? 40D : 52D)), "\" ry=\"", NumStr((SEqN(t_786, 3D) ? 30D : 36D)), "\" fill=\"", ToStr(SAND_49), "\"/></g>")));
u_836.V(W2_840);
}
if ((GeN(t_786, 2D) && LeN(t_786, 4D))) {
V top_841 = default;
V q0_842 = default;
V q1_843 = default;
top_841 = (SEqN(t_786, 2D) ? Arr(((V)(0D)), ((V)((34D + 4D))), ((V)((-6D)))) : (SEqN(t_786, 3D) ? Arr(((V)(0D)), ((V)(48D)), ((V)((-14D)))) : Arr(((V)(0D)), ((V)(64D)), ((V)((-12D))))));
q0_842 = CallSpread1(p_833, V.Undef, top_841);
q1_843 = Call(p_833, V.Undef, GetI(top_841, 0), Add(GetI(top_841, 1), ((V)(16D))), GetI(top_841, 2));
f_835.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q0_842)), "L", ToStr(Call(P2_25, V.Undef, q1_843))))), ((V)("none")), ((V)("#8a6a48")), ((V)(1.2)))).S(string.Concat("<g>", ToStr(Call(AT_53, V.Undef, ((V)("skewY")), ((V)("-8;8;-8")), ((V)(1.6)))), "<path d=\"M", ToStr(Call(P2_25, V.Undef, q1_843)), "l", ToStr(Call(f1_21, V.Undef, ((V)((11D * ToNum(k_834)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((3D * ToNum(k_834)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-11D) * ToNum(k_834)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((4D * ToNum(k_834)))))), "Z\" fill=\"", (SEqN(t_786, 4D) ? "#3f7fc8" : "#e2554a"), "\" stroke=\"#5a2a20\" stroke-width=\"0.6\"/></g>"));
}
if (SEqN(t_786, 4D)) {
Call(rep_22, V.Undef, ((V)(18D)), Fn((V _arrowThis851, int _argc844, V i_850, V _a847, V _a848, V _a849, V[] _rest845) => {
double a_852 = 0;
Tup q_853 = default;
a_852 = (((ToNum(i_850) / 18D) * 2D) * PI_43);
q_853 = CallT(p_833, V.Undef, ((V)((FdLibm.Cos(a_852) * 40D))), ((V)(10D)), ((V)(((-6D) + (FdLibm.Sin(a_852) * 26D)))));
if ((FdLibm.Sin(a_852) < (-0.2))) {
return default;
}
f_835.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, q_853.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, q_853.Get(1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.6 * ToNum(k_834)))))), "\" fill=\"", ToStr(GetIdx(Arr(((V)("#ffb3a0")), ((V)("#fff1d8")), ((V)("#9fe0e0"))), (ToNum(i_850) % 3D))), "\" stroke=\"#a8784a\" stroke-width=\"0.4\"/>"));
return default;
}, 1, "", true));
}
if (SEqN(t_786, 5D)) {
defs_837.V(GLW_63);
InvokeC(Arr(Arr(((V)((-34D))), ((V)(22D)), ((V)(6D))), Arr(((V)(34D)), ((V)(22D)), ((V)(6D))), Arr(((V)(0D)), ((V)(30D)), ((V)((-2D)))), Arr(((V)(0D)), ((V)(44D)), ((V)(2D))), Arr(((V)((-16D))), ((V)(14D)), ((V)(23D))), Arr(((V)(16D)), ((V)(14D)), ((V)(23D)))), "forEach", ref _mc870[48], Fn((V _arrowThis868, int _argc854, V _a856, V i_860, V _a858, V _a859, V[] _rest855) => {
Tup q_869 = default;
V x_863 = default;
V y_865 = default;
V z_867 = default;
{ V _t861 = ListOf(_a856);
{ V _t862 = GetIdx(_t861, 0D);
x_863 = _t862; }
{ V _t864 = GetIdx(_t861, 1D);
y_865 = _t864; }
{ V _t866 = GetIdx(_t861, 2D);
z_867 = _t866; }
}
q_869 = CallT(p_833, V.Undef, x_863, y_865, z_867);
f_835.S(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_869.Get(0)) - (1.6 * ToNum(k_834))))))), "\" y=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_869.Get(1)) - (3D * ToNum(k_834))))))), "\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)((3.2 * ToNum(k_834)))))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((5D * ToNum(k_834)))))), "\" rx=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.4 * ToNum(k_834)))))), "\" fill=\"#fff2a0\">", ToStr(Call(AN_54, V.Undef, ((V)("opacity")), ((V)("1;0.5;1")), ((V)((1.6 + (ToNum(i_860) * 0.3)))))), "</rect>"));
return default;
}, 2, "", true));
f_835.V(Call(glowAt_64, V.Undef, Call(p_833, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D))), ((V)((46D * ToNum(k_834)))), ((V)("bhC")), ((V)(0.5))));
}
if (SEqN(t_786, 2D)) {
f_835.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_833, V.Undef, ((V)(30D)), ((V)(0.4)), ((V)(30D))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((9D * ToNum(k_834)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-4D) * ToNum(k_834))))))))), ((V)("none")), ((V)("#c4651f")), ((V)(1.6))));
}
return Lit(ref _sh[71], _ln[71], ((V)(defs_837.Str)), ((V)(u_836.Str)), ((V)(f_835.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_833, V.Undef, ((V)((-70D))), ((V)(0D)), ((V)((-50D)))), Call(p_833, V.Undef, ((V)(70D)), ((V)(0D)), ((V)(50D))), Call(p_833, V.Undef, ((V)((-70D))), ((V)(0D)), ((V)(50D))), Call(p_833, V.Undef, ((V)(70D)), ((V)(0D)), ((V)((-50D)))), Call(p_833, V.Undef, ((V)(0D)), ((V)((SEqN(t_786, 5D) ? 90D : 76D))), ((V)((-12D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic824[137]);
return D_788;
return default;
}, 1, "", true), ref _ic259[138]);
BOARD_66 = Fn((V _arrowThis885, int _argc871, V o_877, V x_878, V z_879, V w_880, V[] _rest872) => {
MC[] _mc887 = _mc;
V h_881 = default;
V c_882 = default;
V stripe_883 = default;
V yaw_884 = default;
h_881 = (_argc871 > 4 ? _rest872[0] : V.Undef);
c_882 = (_argc871 > 5 ? _rest872[1] : V.Undef);
stripe_883 = (_argc871 > 6 ? _rest872[2] : V.Undef);
yaw_884 = (_argc871 > 7 ? _rest872[3] : V.Undef);
PushC(o_877, ref _mc887[49], Call(slab_16, V.Undef, x_878, ((V)(0D)), z_879, w_880, h_881, ((V)(3.6)), c_882, Call(cer_30, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(((ToNum(w_880) / 2D) - 0.5))), ((V)(1D)), (yaw_884 is var _t886 && Truthy(_t886) ? _t886 : ((V)(0D)))))));
if (Truthy(stripe_883)) {
PushC(o_877, ref _mc887[50], Call(slab_16, V.Undef, x_878, ((V)((ToNum(h_881) * 0.1))), Add(z_879, ((V)(1.9))), ((V)(2.6)), ((V)((ToNum(h_881) * 0.8))), ((V)(0.4)), stripe_883, Call(cer_30, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(1D)), (yaw_884 is var _t888 && Truthy(_t888) ? _t888 : ((V)(0D)))))));
}
return default;
}, 8, "", true);
SetC(N_42, "bSurf", Fn((V _arrowThis896, int _argc889, V S_895, V _a892, V _a893, V _a894, V[] _rest890) => {
IC[] _ic936 = _ic;
V t_897 = default;
V D_898 = default;
t_897 = Call(T_48, V.Undef, S_895);
D_898 = Lit(ref _sh[75], _ln[75], ((V)(110D)), ((V)(60D)), ((V)("surf")), Lit(ref _sh[74], _ln[74], ((V)(0D)), ((V)(46D))));
SetC(D_898, "build", Fn((V _arrowThis906, int _argc899, V P_905, V _a902, V _a903, V _a904, V[] _rest900) => {
MC[] _mc908 = _mc;
V o_907 = default;
o_907 = Arr();
if (SEqN(t_897, 1D)) {
PushC(o_907, ref _mc908[51], Call(cyl_14, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((-6D))), ((V)(4D)), ((V)(54D)), ((V)("#a8977c")), Call(wd_29, V.Undef, Lit(ref _sh[76], _ln[76], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(54D)), ((V)(0D)), ((V)(0.8))))))));
Call(BOARD_66, V.Undef, o_907, ((V)(6D)), ((V)((-2D))), ((V)(26D)), ((V)(44D)), ((V)("#5ab0e0")), ((V)("#ffffff")), ((V)(0.2)));
} else {
if (SEqN(t_897, 2D)) {
InvokeC(Arr(((V)((-24D))), ((V)(24D))), "forEach", ref _mc908[53], Fn((V _arrowThis916, int _argc909, V x_915, V _a912, V _a913, V _a914, V[] _rest910) => {
MC[] _mc917 = _mc;
return InvokeC(o_907, "push", ref _mc917[52], Call(box_12, V.Undef, x_915, ((V)(0D)), ((V)((-10D))), ((V)(4D)), ((V)(70D)), ((V)(4D)), ((V)("#b8804a")), Call(wd_29, V.Undef, Lit(ref _sh[77], _ln[77], ((V)(0.8))))), Call(box_12, V.Undef, x_915, ((V)(0D)), ((V)(6D)), ((V)(4D)), ((V)(18D)), ((V)(4D)), ((V)("#b8804a")), Call(wd_29, V.Undef, Lit(ref _sh[78], _ln[78], ((V)(0.8))))));
}, 1, "", true));
PushC(o_907, ref _mc908[54], Call(box_12, V.Undef, ((V)(0D)), ((V)(66D)), ((V)((-10D))), ((V)(58D)), ((V)(4D)), ((V)(5D)), ((V)("#c48a52")), Call(wd_29, V.Undef, Lit(ref _sh[79], _ln[79], ((V)(1D))))));
Call(BOARD_66, V.Undef, o_907, ((V)(0D)), ((V)((-4D))), ((V)(24D)), ((V)(96D)), ((V)("#ffe066")), ((V)("#e2554a")));
} else {
if (SEqN(t_897, 3D)) {
InvokeC(Arr(((V)((-46D))), ((V)(46D))), "forEach", ref _mc908[56], Fn((V _arrowThis925, int _argc918, V x_924, V _a921, V _a922, V _a923, V[] _rest919) => {
MC[] _mc926 = _mc;
return PushC(o_907, ref _mc926[55], Call(box_12, V.Undef, x_924, ((V)(0D)), ((V)((-12D))), ((V)(5D)), ((V)(76D)), ((V)(5D)), ((V)("#3e4046")), Call(mt_28, V.Undef, Lit(ref _sh[80], _ln[80], ((V)(1D))))));
}, 1, "", true));
PushC(o_907, ref _mc908[57], Call(box_12, V.Undef, ((V)(0D)), ((V)(72D)), ((V)((-12D))), ((V)(98D)), ((V)(5D)), ((V)(6D)), ((V)("#3e4046")), Call(mt_28, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(1D))))));
Call(BOARD_66, V.Undef, o_907, ((V)((-20D))), ((V)((-6D))), ((V)(22D)), ((V)(88D)), ((V)("#ffffff")), ((V)("#2f9fb8")));
Call(BOARD_66, V.Undef, o_907, ((V)(18D)), ((V)((-6D))), ((V)(22D)), ((V)(80D)), ((V)("#ff8a5a")), ((V)("#ffffff")));
PushC(o_907, ref _mc908[58], Call(slab_16, V.Undef, ((V)(40D)), ((V)(34D)), ((V)((-8D))), ((V)(14D)), ((V)(34D)), ((V)(3D)), ((V)("#2c2d31")), Call(fb_47, V.Undef, Lit(ref _sh[82], _ln[82], ((V)(5D))))));
} else {
if (SEqN(t_897, 4D)) {
InvokeC(Arr(((V)((-50D))), ((V)(50D))), "forEach", ref _mc908[60], Fn((V _arrowThis934, int _argc927, V x_933, V _a930, V _a931, V _a932, V[] _rest928) => {
MC[] _mc935 = _mc;
return PushC(o_907, ref _mc935[59], Call(cyl_14, V.Undef, x_933, ((V)(0D)), ((V)((-14D))), ((V)(3.4)), ((V)(86D)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[83], _ln[83], ((V)(8D))))));
}, 1, "", true));
PushC(o_907, ref _mc908[61], Call(box_12, V.Undef, ((V)(0D)), ((V)(82D)), ((V)((-14D))), ((V)(108D)), ((V)(4D)), ((V)(6D)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(1D))))));
Call(BOARD_66, V.Undef, o_907, ((V)((-28D))), ((V)((-8D))), ((V)(20D)), ((V)(84D)), ((V)("#ffd6c8")), ((V)("#e2554a")));
Call(BOARD_66, V.Undef, o_907, ((V)(0D)), ((V)((-8D))), ((V)(22D)), ((V)(92D)), ((V)("#9fe0e0")), ((V)("#ffffff")));
Call(BOARD_66, V.Undef, o_907, ((V)(28D)), ((V)((-8D))), ((V)(20D)), ((V)(80D)), ((V)("#ffe066")), ((V)("#3fa04a")));
} else {
InvokeC(o_907, "push", ref _mc908[62], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(6D)), ((V)("#2a3a5a")), Call(mt_28, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(24D)), ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(26D)), ((V)(1.4)), ((V)("#7af6ff")), Call(em_46, V.Undef, Lit(ref _sh[86], _ln[86], ((V)(24D))))));
}
}
}
}
return o_907;
return default;
}, 1, "", true), ref _ic936[139]);
if (SEqN(t_897, 5D)) {
SetC(D_898, "layers", Arr(Lit(ref _sh[89], _ln[89], FnTup((V _arrowThis944, int _argc937, V P_943, V _a940, V _a941, V _a942, V[] _rest938) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(96D)), ((V)(4D)), ((V)(26D)), ((V)("#ffffff")), Call(cer_30, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(12D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(70D)), ((V)(0.6)), ((V)(3D)), ((V)("#4fe0f0")), Call(em_46, V.Undef, Lit(ref _sh[88], _ln[88], ((V)(1D))))));
}, 1, "build", true), Fn((V _arrowThis953, int _argc945, V p_951, V s_952, V _a949, V _a950, V[] _rest946) => {
return ((V)(string.Concat("<g>", ToStr(Call(AT_53, V.Undef, ((V)("translate")), ((V)("0 0;0 -4;0 0")), ((V)(2.4)))), ToStr(s_952), "</g>")));
}, 2, "wrap", true))), ref _ic936[140]);
}
SetC(D_898, "fx", Fn((V _arrowThis961, int _argc954, V c_960, V _a957, V _a958, V _a959, V[] _rest955) => {
MC[] _mc993 = _mc;
IC[] _ic966 = _ic;
V p_962 = default;
V k_963 = default;
JsStrBuf f_964 = null;
V defs_965 = default;
p_962 = GetC(c_960, "p", ref _ic966[141]);
k_963 = GetC(c_960, "k", ref _ic966[142]);
f_964 = new JsStrBuf("");
defs_965 = ((V)(""));
if (SEqN(t_897, 4D)) {
f_964.V(Call(cone_57, V.Undef, p_962, k_963, Lit(ref _sh[90], _ln[90], ((V)(86D)), ((V)(14D)), ((V)(64D)), ((V)(4D)), ((V)((PI_43 / 4D))), Arr(((V)("#d8b46a")), ((V)("#c9a45a"))), ((V)("#b8924a")), ((V)((-14D))), ((V)(0D)), ((V)(8D)))));
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis974, int _argc967, V i_973, V _a970, V _a971, V _a972, V[] _rest968) => {
MC[] _mc984 = _mc;
Tup q_975 = default;
q_975 = CallT(p_962, V.Undef, ((V)(((-28D) + (ToNum(i_973) * 28D)))), ((V)(50D)), ((V)((-5D))));
f_964.V(InvokeC(Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis983, int _argc976, V j_982, V _a979, V _a980, V _a981, V[] _rest977) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, Add(q_975.Get(0), ((V)(((FdLibm.Cos((ToNum(j_982) * 1.256)) * 3.2) * ToNum(k_963))))))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, Add(q_975.Get(1), ((V)(((FdLibm.Sin((ToNum(j_982) * 1.256)) * 3.2) * ToNum(k_963))))))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((2.2 * ToNum(k_963)))))), "\" fill=\"#ff6a8a\"/>")));
}, 1, "", true)), "join", ref _mc984[63], ((V)("")))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, q_975.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, q_975.Get(1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.4 * ToNum(k_963)))))), "\" fill=\"#ffe066\"/>"));
return default;
}, 1, "", true));
}
if (SEqN(t_897, 5D)) {
defs_965 = GLW_63;
f_964.V(Add(Call(glowAt_64, V.Undef, Call(p_962, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D))), ((V)((44D * ToNum(k_963)))), ((V)("bhC")), ((V)(0.7))), InvokeC(Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis992, int _argc985, V i_991, V _a988, V _a989, V _a990, V[] _rest986) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.4 * ToNum(k_963)))))), "\" fill=\"#bffcff\"><animateMotion dur=\"", NumStr((2D + (ToNum(i_991) * 0.4))), "s\" begin=\"", NumStr(((-ToNum(i_991)) * 0.5)), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_25, V.Undef, Call(p_962, V.Undef, ((V)(((-30D) + (ToNum(i_991) * 20D)))), ((V)(8D)), ((V)(0D))))), "L", ToStr(Call(P2_25, V.Undef, Call(p_962, V.Undef, ((V)(((-30D) + (ToNum(i_991) * 20D)))), ((V)(22D)), ((V)(0D))))), "\"/>", ToStr(Call(AN_54, V.Undef, ((V)("opacity")), ((V)("1;0")), ((V)((2D + (ToNum(i_991) * 0.4)))), ((V)(((-ToNum(i_991)) * 0.5))))), "</circle>")));
}, 1, "", true)), "join", ref _mc993[64], ((V)("")))));
}
if (SEqN(t_897, 1D)) {
f_964.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_962, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((5D * ToNum(k_963)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((6D * ToNum(k_963)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-2D) * ToNum(k_963)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((5D * ToNum(k_963))))))))), ((V)("none")), ((V)("#2a5a7a")), ((V)(0.8))));
}
return Lit(ref _sh[91], _ln[91], defs_965, ((V)(f_964.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_962, V.Undef, ((V)((-66D))), ((V)(0D)), ((V)((-30D)))), Call(p_962, V.Undef, ((V)(66D)), ((V)(0D)), ((V)(30D))), Call(p_962, V.Undef, ((V)(0D)), ((V)(110D)), ((V)((-14D)))), Call(p_962, V.Undef, ((V)((-60D))), ((V)(90D)), ((V)((-14D)))), Call(p_962, V.Undef, ((V)(60D)), ((V)(90D)), ((V)((-14D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic936[143]);
return D_898;
return default;
}, 1, "", true), ref _ic259[144]);
SetC(N_42, "bVolley", Fn((V _arrowThis1001, int _argc994, V S_1000, V _a997, V _a998, V _a999, V[] _rest995) => {
IC[] _ic1027 = _ic;
V t_1002 = default;
V pl_1003 = default;
V D_1004 = default;
t_1002 = Call(T_48, V.Undef, S_1000);
pl_1003 = Call(isPlay_40, V.Undef, S_1000);
D_1004 = Lit(ref _sh[92], _ln[92], ((V)(170D)), ((V)(100D)));
SetC(D_1004, "build", Fn((V _arrowThis1012, int _argc1005, V P_1011, V _a1008, V _a1009, V _a1010, V[] _rest1006) => {
MC[] _mc1026 = _mc;
V o_1013 = default;
V pc_1014 = default;
double H_1015 = 0;
o_1013 = Arr();
pc_1014 = GetIdx(Arr(((V)("#a8977c")), ((V)("#ffffff")), ((V)("#3f7fc8")), ((V)("#e2554a")), ((V)("#2a2a40"))), (ToNum(t_1002) - 1D));
H_1015 = (SEqN(t_1002, 1D) ? 40D : 48D);
InvokeC(Arr(((V)((-72D))), ((V)(72D))), "forEach", ref _mc1026[66], Fn((V _arrowThis1024, int _argc1016, V x_1022, V i_1023, V _a1020, V _a1021, V[] _rest1017) => {
MC[] _mc1025 = _mc;
return PushC(o_1013, ref _mc1025[65], Call(cyl_14, V.Undef, x_1022, ((V)(0D)), ((V)(0D)), ((V)((SEqN(t_1002, 1D) ? 2.4 : 3D))), ((V)((H_1015 + (SEqN(t_1002, 1D) ? (Truthy(i_1023) ? (-4D) : 2D) : 4D)))), pc_1014, (SEqN(t_1002, 1D) ? Call(wd_29, V.Undef, Lit(ref _sh[93], _ln[93], ((V)(8D)))) : Call(mt_28, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(10D)))))));
}, 2, "", true));
if (SEqN(t_1002, 4D)) {
InvokeC(o_1013, "push", ref _mc1026[67], Call(box_12, V.Undef, ((V)((-90D))), ((V)(0D)), ((V)((-30D))), ((V)(6D)), ((V)(50D)), ((V)(6D)), ((V)("#3a3d44")), Call(mt_28, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(1D))))), Call(slab_16, V.Undef, ((V)((-90D))), ((V)(50D)), ((V)((-30D))), ((V)(40D)), ((V)(20D)), ((V)(3D)), ((V)("#1c1f3a")), Call(mt_28, V.Undef, Lit(ref _sh[96], _ln[96], ((V)(3D))))));
}
if (!(Truthy(pl_1003))) {
PushC(o_1013, ref _mc1026[68], Call(ball_15, V.Undef, ((V)(30D)), ((V)(7D)), ((V)(26D)), ((V)(7D)), ((V)((SEqN(t_1002, 5D) ? "#bffcff" : "#ffffff"))), (SEqN(t_1002, 5D) ? Call(em_46, V.Undef, Lit(ref _sh[97], _ln[97], ((V)(5D)))) : Call(cer_30, V.Undef, Lit(ref _sh[98], _ln[98], ((V)(5D)), ((V)(1D)))))));
}
return o_1013;
return default;
}, 1, "", true), ref _ic1027[145]);
SetC(D_1004, "fx", Fn((V _arrowThis1035, int _argc1028, V c_1034, V _a1031, V _a1032, V _a1033, V[] _rest1029) => {
MC[] _mc1060 = _mc;
IC[] _ic1047 = _ic;
V p_1036 = default;
V k_1037 = default;
double H_1038 = 0;
double top_1039 = 0;
JsStrBuf f_1040 = null;
JsStrBuf u_1041 = null;
V defs_1042 = default;
V nT_1043 = default;
V nB_1044 = default;
V pth_1045 = default;
JsStrBuf mesh_1046 = null;
p_1036 = GetC(c_1034, "p", ref _ic1047[146]);
k_1037 = GetC(c_1034, "k", ref _ic1047[147]);
H_1038 = (SEqN(t_1002, 1D) ? 40D : 48D);
top_1039 = (SEqN(t_1002, 1D) ? 6D : 0D);
f_1040 = new JsStrBuf("");
u_1041 = JsStrBuf.Local("");
defs_1042 = GLW_63;
if (GeN(t_1002, 2D)) {
u_1041.S(string.Concat("<g transform=\"", ToStr(Call(planeH_26, V.Undef, p_1036, ((V)(0.4)))), "\"><rect x=\"-80\" y=\"-44\" width=\"160\" height=\"88\" fill=\"none\" stroke=\"", (SEqN(t_1002, 5D) ? "#7af6ff" : "#ffffff"), "\" stroke-width=\"2.2\" opacity=\"0.85\"/><path d=\"M0 -44V44\" stroke=\"", (SEqN(t_1002, 5D) ? "#7af6ff" : "#ffffff"), "\" stroke-width=\"1.6\" opacity=\"0.6\"/></g>"));
}
nT_1043 = Arr(Arr(((V)((-70D))), ((V)((H_1038 - 2D)))), Arr(((V)((-35D))), ((V)(((H_1038 - 2D) - (top_1039 * 0.7))))), Arr(((V)(0D)), ((V)(((H_1038 - 2D) - top_1039)))), Arr(((V)(35D)), ((V)(((H_1038 - 2D) - (top_1039 * 0.7))))), Arr(((V)(70D)), ((V)((H_1038 - 2D)))));
nB_1044 = InvokeC(nT_1043, "map", ref _mc1060[69], FnTup((V _arrowThis1059, int _argc1048, V _a1050, V _a1051, V _a1052, V _a1053, V[] _rest1049) => {
V x_1056 = default;
V y_1058 = default;
{ V _t1054 = ListOf(_a1050);
{ V _t1055 = GetIdx(_t1054, 0D);
x_1056 = _t1055; }
{ V _t1057 = GetIdx(_t1054, 1D);
y_1058 = _t1057; }
}
return new Tup(x_1056, ((V)((ToNum(y_1058) - 18D))));
}, 1, "", true));
pth_1045 = Fn((V _arrowThis1069, int _argc1061, V A_1067, V B_1068, V _a1065, V _a1066, V[] _rest1062) => {
MC[] _mc1082 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(A_1067, "map", ref _mc1082[70], Fn((V _arrowThis1081, int _argc1070, V _a1072, V _a1073, V _a1074, V _a1075, V[] _rest1071) => {
V x_1078 = default;
V y_1080 = default;
{ V _t1076 = ListOf(_a1072);
{ V _t1077 = GetIdx(_t1076, 0D);
x_1078 = _t1077; }
{ V _t1079 = GetIdx(_t1076, 1D);
y_1080 = _t1079; }
}
return Call(P2_25, V.Undef, Call(p_1036, V.Undef, x_1078, y_1080, ((V)(0D))));
}, 1, "", true)), "join", ref _mc1082[71], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(B_1068, "slice", ref _mc1082[72]), "reverse", ref _mc1082[73]), "map", ref _mc1082[74], Fn((V _arrowThis1094, int _argc1083, V _a1085, V _a1086, V _a1087, V _a1088, V[] _rest1084) => {
V x_1091 = default;
V y_1093 = default;
{ V _t1089 = ListOf(_a1085);
{ V _t1090 = GetIdx(_t1089, 0D);
x_1091 = _t1090; }
{ V _t1092 = GetIdx(_t1089, 1D);
y_1093 = _t1092; }
}
return Call(P2_25, V.Undef, Call(p_1036, V.Undef, x_1091, y_1093, ((V)(0D))));
}, 1, "", true)), "join", ref _mc1082[75], ((V)("L")))).S("Z").End()));
}, 2, "", true);
mesh_1046 = new JsStrBuf("");
Call(rep_22, V.Undef, ((V)(15D)), Fn((V _arrowThis1102, int _argc1095, V i_1101, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
double x_1103 = 0;
double yt_1104 = 0;
x_1103 = ((-70D) + (ToNum(i_1101) * 10D));
yt_1104 = ((H_1038 - 2D) - (top_1039 * FdLibm.Sin((((x_1103 + 70D) / 140D) * PI_43))));
mesh_1046.S(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_1036, V.Undef, ((V)(x_1103)), ((V)(yt_1104)), ((V)(0D))))), "L", ToStr(Call(P2_25, V.Undef, Call(p_1036, V.Undef, ((V)(x_1103)), ((V)((yt_1104 - 18D))), ((V)(0D)))))));
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis1112, int _argc1105, V j_1111, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
MC[] _mc1123 = _mc;
mesh_1046.S("M").V(InvokeC(Call(rep_22, V.Undef, ((V)(15D)), Fn((V _arrowThis1120, int _argc1113, V i_1119, V _a1116, V _a1117, V _a1118, V[] _rest1114) => {
double x_1121 = 0;
double yt_1122 = 0;
x_1121 = ((-70D) + (ToNum(i_1119) * 10D));
yt_1122 = ((H_1038 - 2D) - (top_1039 * FdLibm.Sin((((x_1121 + 70D) / 140D) * PI_43))));
return Call(P2_25, V.Undef, Call(p_1036, V.Undef, ((V)(x_1121)), ((V)((yt_1122 - (4.5 * ToNum(Add(j_1111, ((V)(0.5)))))))), ((V)(0D))));
return default;
}, 1, "", true)), "join", ref _mc1123[76], ((V)("L"))));
return default;
}, 1, "", true));
f_1040.V(Add(Add(Add(Call(PP_51, V.Undef, Call(pth_1045, V.Undef, nT_1043, nB_1044), ((V)((SEqN(t_1002, 1D) ? "#c9b896" : "#ffffff"))), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.18\""))), Call(PP_51, V.Undef, ((V)(mesh_1046.Str)), ((V)("none")), ((V)((SEqN(t_1002, 1D) ? "#8a7a5c" : (SEqN(t_1002, 5D) ? "#7af6ff" : "#2a2a30")))), ((V)(0.6)), ((V)(" opacity=\"0.7\"")))), Call(PP_51, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(nT_1043, "map", ref _mc1060[77], Fn((V _arrowThis1135, int _argc1124, V _a1126, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
V x_1132 = default;
V y_1134 = default;
{ V _t1130 = ListOf(_a1126);
{ V _t1131 = GetIdx(_t1130, 0D);
x_1132 = _t1131; }
{ V _t1133 = GetIdx(_t1130, 1D);
y_1134 = _t1133; }
}
return Call(P2_25, V.Undef, Call(p_1036, V.Undef, x_1132, y_1134, ((V)(0D))));
}, 1, "", true)), "join", ref _mc1060[78], ((V)("L")))).End())), ((V)("none")), ((V)((SEqN(t_1002, 5D) ? "#bffcff" : "#ffffff"))), ((V)(2.4)))), Call(PP_51, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(nT_1043, "map", ref _mc1060[79], Fn((V _arrowThis1147, int _argc1136, V _a1138, V _a1139, V _a1140, V _a1141, V[] _rest1137) => {
V x_1144 = default;
V y_1146 = default;
{ V _t1142 = ListOf(_a1138);
{ V _t1143 = GetIdx(_t1142, 0D);
x_1144 = _t1143; }
{ V _t1145 = GetIdx(_t1142, 1D);
y_1146 = _t1145; }
}
return Call(P2_25, V.Undef, Call(p_1036, V.Undef, x_1144, y_1146, ((V)(0D))));
}, 1, "", true)), "join", ref _mc1060[80], ((V)("L")))).End())), ((V)("none")), ((V)((SEqN(t_1002, 5D) ? "#4fe0f0" : "#2a2a30"))), ((V)(0.8)))));
if (GeN(t_1002, 3D)) {
InvokeC(Arr(((V)((-72D))), ((V)(72D))), "forEach", ref _mc1060[81], Fn((V _arrowThis1156, int _argc1148, V x_1154, V i_1155, V _a1152, V _a1153, V[] _rest1149) => {
V q_1157 = default;
q_1157 = Call(p_1036, V.Undef, x_1154, ((V)((H_1038 + 4D))), ((V)(0D)));
f_1040.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q_1157)), "l0 ", ToStr(Call(f1_21, V.Undef, ((V)(((-14D) * ToNum(k_1037))))))))), ((V)("none")), ((V)("#2a2a30")), ((V)(1D)))).S(string.Concat("<g>", ToStr(Call(AT_53, V.Undef, ((V)("skewY")), ((V)("-10;10;-10")), ((V)(1.4)), ((V)(((-ToNum(i_1155)) * 0.4))))), "<path d=\"M", ToStr(Call(f1_21, V.Undef, GetI(q_1157, 0))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(q_1157, 1)) - (14D * ToNum(k_1037))))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((12D * ToNum(k_1037)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((3D * ToNum(k_1037)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-12D) * ToNum(k_1037)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((4D * ToNum(k_1037)))))), "Z\" fill=\"", (Truthy(i_1155) ? "#ffd23f" : "#e2554a"), "\"/></g>"));
return default;
}, 2, "", true));
}
if (SEqN(t_1002, 4D)) {
Tup q_1158 = default;
q_1158 = CallT(p_1036, V.Undef, ((V)((-90D))), ((V)(60D)), ((V)((-28D))));
f_1040.S(string.Concat("<text x=\"", ToStr(Call(f1_21, V.Undef, q_1158.Get(0))), "\" y=\"", ToStr(Call(f1_21, V.Undef, Add(q_1158.Get(1), ((V)(3D))))), "\" text-anchor=\"middle\" font-family=\"Fredoka, sans-serif\" font-weight=\"700\" font-size=\"", ToStr(Call(f1_21, V.Undef, ((V)((9D * ToNum(k_1037)))))), "\" fill=\"#ffd23f\">", (Truthy(pl_1003) ? "3-2" : "0-0"), "</text>"));
}
if (SEqN(t_1002, 5D)) {
f_1040.V(Call(glowAt_64, V.Undef, Call(p_1036, V.Undef, ((V)(0D)), ((V)(H_1038)), ((V)(0D))), ((V)((60D * ToNum(k_1037)))), ((V)("bhC")), ((V)(0.35))));
}
if (Truthy(pl_1003)) {
V a_1159 = default;
V b_1160 = default;
V cc_1161 = default;
a_1159 = Call(p_1036, V.Undef, ((V)((-50D))), ((V)(20D)), ((V)(10D)));
b_1160 = Call(p_1036, V.Undef, ((V)(0D)), ((V)((H_1038 + 40D))), ((V)(0D)));
cc_1161 = Call(p_1036, V.Undef, ((V)(50D)), ((V)(20D)), ((V)((-8D))));
f_1040.S(string.Concat("<g><animateMotion dur=\"1.8s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_25, V.Undef, a_1159)), "Q", ToStr(Call(P2_25, V.Undef, b_1160)), " ", ToStr(Call(P2_25, V.Undef, cc_1161)), "Q", ToStr(Call(P2_25, V.Undef, b_1160)), " ", ToStr(Call(P2_25, V.Undef, a_1159)), "\"/><circle r=\"", ToStr(Call(f1_21, V.Undef, ((V)((6D * ToNum(k_1037)))))), "\" fill=\"", (SEqN(t_1002, 5D) ? "#bffcff" : "#ffffff"), "\" stroke=\"#8a8a90\" stroke-width=\"0.8\"/><path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)(((-6D) * ToNum(k_1037)))))), " 0Q0 ", ToStr(Call(f1_21, V.Undef, ((V)(((-3D) * ToNum(k_1037)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((6D * ToNum(k_1037)))))), " 0\" stroke=\"#3fb0c8\" stroke-width=\"1.2\" fill=\"none\"/></g>"));
}
return Lit(ref _sh[99], _ln[99], defs_1042, ((V)(u_1041.Str)), ((V)(f_1040.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_1036, V.Undef, ((V)((-96D))), ((V)(0D)), ((V)((-50D)))), Call(p_1036, V.Undef, ((V)(96D)), ((V)(0D)), ((V)(50D))), Call(p_1036, V.Undef, ((V)((-96D))), ((V)(0D)), ((V)(50D))), Call(p_1036, V.Undef, ((V)(96D)), ((V)(0D)), ((V)((-50D)))), Call(p_1036, V.Undef, ((V)(0D)), ((V)((H_1038 + 50D))), ((V)(0D))), Call(p_1036, V.Undef, ((V)((-90D))), ((V)(74D)), ((V)((-30D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1027[148]);
return D_1004;
return default;
}, 1, "", true), ref _ic259[149]);
SetC(N_42, "bShack", Fn((V _arrowThis1169, int _argc1162, V S_1168, V _a1165, V _a1166, V _a1167, V[] _rest1163) => {
IC[] _ic1248 = _ic;
V t_1170 = default;
V D_1171 = default;
t_1170 = Call(T_48, V.Undef, S_1168);
D_1171 = Lit(ref _sh[101], _ln[101], ((V)(130D)), ((V)(80D)), ((V)("treat")), Lit(ref _sh[100], _ln[100], ((V)(0D)), ((V)(56D))));
SetC(D_1171, "build", Fn((V _arrowThis1179, int _argc1172, V P_1178, V _a1175, V _a1176, V _a1177, V[] _rest1173) => {
MC[] _mc1193 = _mc;
V o_1180 = default;
o_1180 = Arr();
if (SEqN(t_1170, 1D)) {
Invoke(o_1180, "push", Call(box_12, V.Undef, ((V)((-18D))), ((V)(0D)), ((V)(0D)), ((V)(40D)), ((V)(30D)), ((V)(34D)), ((V)("#c49a62")), Call(wd_29, V.Undef, Lit(ref _sh[102], _ln[102], ((V)(1D))))), Call(box_12, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(30D)), ((V)(34D)), ((V)("#b8894e")), Call(wd_29, V.Undef, Lit(ref _sh[103], _ln[103], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(82D)), ((V)(3D)), ((V)(38D)), ((V)("#d8b07a")), Call(wd_29, V.Undef, Lit(ref _sh[104], _ln[104], ((V)(1D))))), Call(cyl_14, V.Undef, ((V)((-14D))), ((V)(33D)), ((V)(0D)), ((V)(7D)), ((V)(16D)), ((V)("#fff6a0")), Call(cer_30, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(14D)), ((V)(1D))))), Call(cyl_14, V.Undef, ((V)((-14D))), ((V)(49D)), ((V)(0D)), ((V)(7.4)), ((V)(2D)), ((V)("#f2c255")), Call(pt_31, V.Undef, Lit(ref _sh[106], _ln[106], ((V)(14D))))), Call(slab_16, V.Undef, ((V)(18D)), ((V)(33D)), ((V)((-12D))), ((V)(34D)), ((V)(26D)), ((V)(2D)), ((V)("#fff8ea")), Call(pt_31, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(1D))))));
} else {
if (SEqN(t_1170, 2D)) {
InvokeSpread(o_1180, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(92D)), ((V)(40D)), ((V)(46D)), ((V)("#fffaf1")), Call(pt_31, V.Undef, Lit(ref _sh[108], _ln[108], ((V)(6D)), ((V)(2D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(96D)), ((V)(4D)), ((V)(50D)), ((V)("#7fd0e0")), Call(pt_31, V.Undef, Lit(ref _sh[109], _ln[109], ((V)(4D)))))).Spread(InvokeC(Arr(Arr(((V)((-34D))), ((V)(24D))), Arr(((V)(34D)), ((V)(24D))), Arr(((V)((-34D))), ((V)((-24D)))), Arr(((V)(34D)), ((V)((-24D))))), "map", ref _mc1193[82], Fn((V _arrowThis1192, int _argc1181, V _a1183, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
V x_1189 = default;
V z_1191 = default;
{ V _t1187 = ListOf(_a1183);
{ V _t1188 = GetIdx(_t1187, 0D);
x_1189 = _t1188; }
{ V _t1190 = GetIdx(_t1187, 1D);
z_1191 = _t1190; }
}
return Call(cyl_14, V.Undef, x_1189, ((V)(0D)), z_1191, ((V)(6D)), ((V)(12D)), ((V)("#3a3d44")), Call(mt_28, V.Undef, Lit(ref _sh[110], _ln[110], ((V)(12D)))));
}, 1, "", true))).Add(Call(cyl_14, V.Undef, ((V)(46D)), ((V)(12D)), ((V)(0D)), ((V)(1.6)), ((V)(74D)), ((V)("#9aa1a6")), Call(mt_28, V.Undef, Lit(ref _sh[111], _ln[111], ((V)(6D)))))).V);
InvokeC(Arr(Arr(((V)((-28D))), ((V)("#ffb3c8"))), Arr(((V)((-14D))), ((V)("#fff1b8"))), Arr(((V)(0D)), ((V)("#c9f0b0"))), Arr(((V)(14D)), ((V)("#cfe0ff")))), "forEach", ref _mc1193[84], Fn((V _arrowThis1205, int _argc1194, V _a1196, V _a1197, V _a1198, V _a1199, V[] _rest1195) => {
MC[] _mc1206 = _mc;
V x_1202 = default;
V c_1204 = default;
{ V _t1200 = ListOf(_a1196);
{ V _t1201 = GetIdx(_t1200, 0D);
x_1202 = _t1201; }
{ V _t1203 = GetIdx(_t1200, 1D);
c_1204 = _t1203; }
}
return PushC(o_1180, ref _mc1206[83], Call(cyl_14, V.Undef, x_1202, ((V)(56D)), ((V)(0D)), ((V)(5.4)), ((V)(6D)), c_1204, Call(fb_47, V.Undef, Lit(ref _sh[112], _ln[112], ((V)(12D))))));
}, 1, "", true));
} else {
if (SEqN(t_1170, 3D)) {
InvokeSpread(o_1180, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(110D)), ((V)(34D)), ((V)(30D)), ((V)("#c48a52")), Call(wd_29, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(2D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(12D)), ((V)(116D)), ((V)(4D)), ((V)(36D)), ((V)("#e8c88a")), Call(wd_29, V.Undef, Lit(ref _sh[114], _ln[114], ((V)(1D)))))).Spread(InvokeC(Arr(Arr(((V)((-52D))), ((V)((-26D)))), Arr(((V)(52D)), ((V)((-26D)))), Arr(((V)((-52D))), ((V)(24D))), Arr(((V)(52D)), ((V)(24D)))), "map", ref _mc1193[85], Fn((V _arrowThis1218, int _argc1207, V _a1209, V _a1210, V _a1211, V _a1212, V[] _rest1208) => {
V x_1215 = default;
V z_1217 = default;
{ V _t1213 = ListOf(_a1209);
{ V _t1214 = GetIdx(_t1213, 0D);
x_1215 = _t1214; }
{ V _t1216 = GetIdx(_t1213, 1D);
z_1217 = _t1216; }
}
return Call(cyl_14, V.Undef, x_1215, ((V)(0D)), z_1217, ((V)(3D)), ((V)(74D)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(8D)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-24D))), ((V)(104D)), ((V)(52D)), ((V)(6D)), ((V)("#b8804a")), Call(wd_29, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(1D)))))).V);
InvokeC(Arr(Arr(((V)((-30D))), ((V)("#ff8ab0"))), Arr(((V)((-12D))), ((V)("#ffd66b"))), Arr(((V)(8D)), ((V)("#a6e870")))), "forEach", ref _mc1193[87], Fn((V _arrowThis1230, int _argc1219, V _a1221, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
MC[] _mc1231 = _mc;
V x_1227 = default;
V c_1229 = default;
{ V _t1225 = ListOf(_a1221);
{ V _t1226 = GetIdx(_t1225, 0D);
x_1227 = _t1226; }
{ V _t1228 = GetIdx(_t1225, 1D);
c_1229 = _t1228; }
}
return InvokeC(o_1180, "push", ref _mc1231[86], Call(cyl_14, V.Undef, x_1227, ((V)(38D)), ((V)(14D)), ((V)(5.4)), ((V)(14D)), c_1229, Call(cer_30, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(12D)), ((V)(1D))))), Call(cyl_14, V.Undef, Add(x_1227, ((V)(2D))), ((V)(52D)), ((V)(14D)), ((V)(0.8)), ((V)(8D)), ((V)("#ffffff")), Call(pt_31, V.Undef, Lit(ref _sh[118], _ln[118], ((V)(6D))))));
}, 1, "", true));
} else {
if (SEqN(t_1170, 4D)) {
InvokeSpread(o_1180, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(120D)), ((V)(46D)), ((V)(44D)), ((V)("#f4f1ea")), Call(pt_31, V.Undef, Lit(ref _sh[119], _ln[119], ((V)(3D)), ((V)(2D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(6D)), ((V)(126D)), ((V)(4D)), ((V)(56D)), ((V)("#3fb0c8")), Call(pt_31, V.Undef, Lit(ref _sh[120], _ln[120], ((V)(2D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-26D))), ((V)(120D)), ((V)(76D)), ((V)(8D)), ((V)("#3fb0c8")), Call(pt_31, V.Undef, Lit(ref _sh[121], _ln[121], ((V)(2D)))))).Spread(InvokeC(Arr(((V)((-40D))), ((V)((-20D))), ((V)(0D)), ((V)(20D)), ((V)(40D))), "map", ref _mc1193[88], Fn((V _arrowThis1239, int _argc1232, V x_1238, V _a1235, V _a1236, V _a1237, V[] _rest1233) => {
return Call(cyl_14, V.Undef, x_1238, ((V)(0D)), ((V)(30D)), ((V)(5D)), ((V)(22D)), ((V)("#e2554a")), Call(mt_28, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(12D)))));
}, 1, "", true))).Spread(InvokeC(Arr(((V)((-40D))), ((V)((-20D))), ((V)(0D)), ((V)(20D)), ((V)(40D))), "map", ref _mc1193[89], Fn((V _arrowThis1247, int _argc1240, V x_1246, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
return Call(cyl_14, V.Undef, x_1246, ((V)(22D)), ((V)(30D)), ((V)(7D)), ((V)(2.4)), ((V)("#2c2d31")), Call(fb_47, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(12D)))));
}, 1, "", true))).V);
} else {
Invoke(o_1180, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(46D)), ((V)(44D)), ((V)("#fff6e2")), Call(cer_30, V.Undef, Lit(ref _sh[124], _ln[124], ((V)(28D)), ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(50D)), ((V)(4D)), GOLD_44, Call(mt_28, V.Undef, Lit(ref _sh[125], _ln[125], ((V)(28D)), ((V)(1D))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(44D)), ((V)("#ffd6e8")), Call(cer_30, V.Undef, Lit(ref _sh[126], _ln[126], ((V)(0.62)), ((V)(6D)), ((V)(28D)), ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(74D)), ((V)(0D)), ((V)(8D)), ((V)(24D)), ((V)("#e8b84a")), Call(pt_31, V.Undef, Lit(ref _sh[127], _ln[127], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.2))), Arr(((V)(24D)), ((V)(0D)), ((V)(1D))))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(102D)), ((V)(0D)), ((V)(11D)), ((V)("#ff9ac8")), Call(fb_47, V.Undef, Lit(ref _sh[128], _ln[128], ((V)(5D))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(112D)), ((V)(0D)), ((V)(4D)), ((V)("#e2554a")), Call(cer_30, V.Undef, Lit(ref _sh[129], _ln[129], ((V)(4D)), ((V)(1D))))));
}
}
}
}
return o_1180;
return default;
}, 1, "", true), ref _ic1248[150]);
SetC(D_1171, "fx", Fn((V _arrowThis1256, int _argc1249, V c_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
MC[] _mc1295 = _mc;
IC[] _ic1262 = _ic;
V p_1257 = default;
V k_1258 = default;
JsStrBuf f_1259 = null;
V defs_1260 = default;
V sign_1261 = default;
p_1257 = GetC(c_1255, "p", ref _ic1262[151]);
k_1258 = GetC(c_1255, "k", ref _ic1262[152]);
f_1259 = JsStrBuf.Local("");
defs_1260 = GLW_63;
sign_1261 = Fn((V _arrowThis1274, int _argc1263, V q_1269, V txt_1270, V col_1271, V bg_1272, V[] _rest1264) => {
V sz_1273 = default;
sz_1273 = (_argc1263 > 4 ? _rest1264[0] : V.Undef);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_1269)), ")\"><text text-anchor=\"middle\" y=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(sz_1273) * 0.35))))), "\" font-family=\"Fredoka, sans-serif\" font-weight=\"700\" font-size=\"", ToStr(Call(f1_21, V.Undef, sz_1273)), "\" fill=\"", ToStr(col_1271), "\" stroke=\"", ToStr(bg_1272), "\" stroke-width=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(sz_1273) * 0.22))))), "\" paint-order=\"stroke\">", ToStr(txt_1270), "</text></g>")));
}, 5, "", true);
if (SEqN(t_1170, 1D)) {
f_1259.V(Call(sign_1261, V.Undef, Call(p_1257, V.Undef, ((V)(18D)), ((V)(48D)), ((V)((-10D)))), ((V)("LEMONADE")), ((V)("#e2554a")), ((V)("#fff8ea")), ((V)((4.6 * ToNum(k_1258))))));
}
if (SEqN(t_1170, 2D)) {
f_1259.V(Call(cone_57, V.Undef, p_1257, k_1258, Lit(ref _sh[130], _ln[130], ((V)(84D)), ((V)(12D)), ((V)(30D)), ((V)(10D)), ((V)(46D)), Arr(((V)("#ff6a8a")), ((V)("#ffffff"))))));
f_1259.V(Call(sign_1261, V.Undef, Call(p_1257, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(24D))), ((V)("ICE CREAM")), ((V)("#2f9fb8")), ((V)("#fffaf1")), ((V)((6D * ToNum(k_1258))))));
}
if (SEqN(t_1170, 3D)) {
f_1259.V(Call(cone_57, V.Undef, p_1257, k_1258, Lit(ref _sh[131], _ln[131], ((V)(74D)), ((V)(22D)), ((V)(74D)), ((V)(4D)), ((V)((PI_43 / 4D))), Arr(((V)("#d8b46a")), ((V)("#c9a45a"))), ((V)("#b8924a")), ((V)(0D)), ((V)(10D)))));
f_1259.V(Call(sign_1261, V.Undef, Call(p_1257, V.Undef, ((V)(0D)), ((V)(50D)), ((V)((-20D)))), ((V)("SMOOTHIES")), ((V)("#ffffff")), ((V)("#8a5a2c")), ((V)((6.4 * ToNum(k_1258))))));
}
if (SEqN(t_1170, 4D)) {
V sc_1275 = default;
V q_1276 = default;
sc_1275 = InvokeC(InvokeC(Call(rep_22, V.Undef, ((V)(7D)), Fn((V _arrowThis1294, int _argc1287, V i_1293, V _a1290, V _a1291, V _a1292, V[] _rest1288) => {
return Lit(ref _sh[132], _ln[132], i_1293);
}, 1, "", true)), "map", ref _mc1295[90], Fn((V _arrowThis1285, int _argc1277, V _a1279, V _a1280, V _a1281, V _a1282, V[] _rest1278) => {
double x_1286 = 0;
V i_1284 = default;
if (_a1279.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a1279));
{ V _t1283 = Get(_a1279, "i");
i_1284 = _t1283; }
x_1286 = ((-63D) + (ToNum(i_1284) * 18D));
return Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_1257, Arr(Arr(((V)(x_1286)), ((V)(50D)), ((V)(34D))), Arr(((V)((x_1286 + 18D))), ((V)(50D)), ((V)(34D))), Arr(((V)((x_1286 + 18D))), ((V)(42D)), ((V)(40D))), Arr(((V)(x_1286)), ((V)(42D)), ((V)(40D))))), ((V)((NumTruthy((ToNum(i_1284) % 2D)) ? "#ffffff" : "#e2554a"))), Call(ink_56, V.Undef, ((V)("#e2554a"))), ((V)(0.6)));
return default;
}, 1, "", true)), "join", ref _mc1295[91], ((V)("")));
f_1259.V(sc_1275);
q_1276 = Call(p_1257, V.Undef, ((V)(30D)), ((V)(60D)), ((V)((-24D))));
f_1259.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_1276)), ") scale(", ToStr(Call(n4_24, V.Undef, k_1258)), ")\"><path d=\"M-5 0L0 14L5 0Z\" fill=\"#ffb340\" stroke=\"#ff7a22\" stroke-width=\"1.6\"><animate attributeName=\"stroke-opacity\" values=\"1;0.4;1\" dur=\"1.2s\" repeatCount=\"indefinite\"/></path><circle cx=\"0\" cy=\"-3\" r=\"6\" fill=\"#ff8ac8\" stroke=\"#ff4fd8\" stroke-width=\"1.6\"/></g>")).V(Call(glowAt_64, V.Undef, q_1276, ((V)((18D * ToNum(k_1258)))), ((V)("bhG")), ((V)(0.6)))).V(Call(sign_1261, V.Undef, Call(p_1257, V.Undef, ((V)((-20D))), ((V)(62D)), ((V)((-24D)))), ((V)("SNACKS")), ((V)("#ffffff")), ((V)("#2f7a8a")), ((V)((7D * ToNum(k_1258))))));
}
if (SEqN(t_1170, 5D)) {
f_1259.V(Add(Call(glowAt_64, V.Undef, Call(p_1257, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D))), ((V)((60D * ToNum(k_1258)))), ((V)("bhG")), ((V)(0.5))), InvokeC(Call(rep_22, V.Undef, ((V)(8D)), Fn((V _arrowThis1303, int _argc1296, V i_1302, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
double a_1304 = 0;
Tup q_1305 = default;
a_1304 = (((ToNum(i_1302) / 8D) * 2D) * PI_43);
q_1305 = CallT(p_1257, V.Undef, ((V)((FdLibm.Cos(a_1304) * 48D))), ((V)(46D)), ((V)((FdLibm.Sin(a_1304) * 48D))));
return ((V)(((FdLibm.Sin(a_1304) > (-0.2)) ? string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, q_1305.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, q_1305.Get(1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.8 * ToNum(k_1258)))))), "\" fill=\"#fff6c8\">", ToStr(Call(AN_54, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.2)), ((V)(((-ToNum(i_1302)) * 0.15))))), "</circle>") : "")));
return default;
}, 1, "", true)), "join", ref _mc1295[92], ((V)("")))));
}
return Lit(ref _sh[133], _ln[133], defs_1260, ((V)(f_1259.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_1257, V.Undef, ((V)((-76D))), ((V)(0D)), ((V)((-44D)))), Call(p_1257, V.Undef, ((V)(76D)), ((V)(0D)), ((V)(44D))), Call(p_1257, V.Undef, ((V)((-76D))), ((V)(0D)), ((V)(44D))), Call(p_1257, V.Undef, ((V)(76D)), ((V)(0D)), ((V)((-44D)))), Call(p_1257, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(0D))), Call(p_1257, V.Undef, ((V)((-70D))), ((V)(96D)), ((V)((-20D)))), Call(p_1257, V.Undef, ((V)(70D)), ((V)(96D)), ((V)((-20D)))), Call(p_1257, V.Undef, ((V)(76D)), ((V)(90D)), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1248[153]);
return D_1171;
return default;
}, 1, "", true), ref _ic259[154]);
SetC(N_42, "bFire", Fn((V _arrowThis1313, int _argc1306, V S_1312, V _a1309, V _a1310, V _a1311, V[] _rest1307) => {
IC[] _ic1383 = _ic;
V t_1314 = default;
V D_1315 = default;
t_1314 = Call(T_48, V.Undef, S_1312);
D_1315 = Lit(ref _sh[137], _ln[137], ((V)(140D)), ((V)(110D)), ((V)("roast")), Arr(Lit(ref _sh[134], _ln[134], ((V)((-54D))), ((V)(8D)), ((V)(((SEqN(t_1314, 2D) || SEqN(t_1314, 4D)) ? 12D : 3D))), ((V)("roast")), ((V)(90D))), Lit(ref _sh[135], _ln[135], ((V)(54D)), ((V)(8D)), ((V)(((SEqN(t_1314, 2D) || SEqN(t_1314, 4D)) ? 12D : 3D))), ((V)("roast")), ((V)((-90D)))), Lit(ref _sh[136], _ln[136], ((V)(0D)), ((V)((-46D))), ((V)((SEqN(t_1314, 4D) ? 12D : 3D))), ((V)("roast")), ((V)(0D)))));
SetC(D_1315, "build", Fn((V _arrowThis1323, int _argc1316, V P_1322, V _a1319, V _a1320, V _a1321, V[] _rest1317) => {
MC[] _mc1325 = _mc;
V o_1324 = default;
o_1324 = Arr();
if (SEqN(t_1314, 1D)) {
PushC(o_1324, ref _mc1325[93], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(2D)), SANDD_50, Call(pt_31, V.Undef, Lit(ref _sh[138], _ln[138], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(2D)), ((V)(0D)), ((V)(1D))))))));
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis1333, int _argc1326, V i_1332, V _a1329, V _a1330, V _a1331, V[] _rest1327) => {
MC[] _mc1335 = _mc;
double a_1334 = 0;
a_1334 = (((ToNum(i_1332) / 5D) * 2D) * PI_43);
PushC(o_1324, ref _mc1335[94], Call(box_12, V.Undef, ((V)((FdLibm.Cos(a_1334) * 6D))), ((V)(2D)), ((V)((FdLibm.Sin(a_1334) * 6D))), ((V)(18D)), ((V)(2.4)), ((V)(2.4)), ((V)("#8a6a48")), Call(wd_29, V.Undef, Lit(ref _sh[139], _ln[139], ((V)(1D)), ((V)(a_1334))))));
return default;
}, 1, "", true));
} else {
if (SEqN(t_1314, 2D)) {
Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis1343, int _argc1336, V i_1342, V _a1339, V _a1340, V _a1341, V[] _rest1337) => {
MC[] _mc1345 = _mc;
double a_1344 = 0;
a_1344 = (((ToNum(i_1342) / 12D) * 2D) * PI_43);
PushC(o_1324, ref _mc1345[95], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1344) * 20D))), ((V)(3D)), ((V)((FdLibm.Sin(a_1344) * 16D))), ((V)(5D)), ((V)((NumTruthy((ToNum(i_1342) % 2D)) ? "#9a948a" : "#b4ada0"))), Call(pt_31, V.Undef, Lit(ref _sh[140], _ln[140], ((V)(3D)), ((V)(8D)), ((V)(0.7))))));
return default;
}, 1, "", true));
InvokeC(o_1324, "push", ref _mc1325[96], Call(box_12, V.Undef, ((V)((-54D))), ((V)(0D)), ((V)(8D)), ((V)(22D)), ((V)(10D)), ((V)(40D)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[141], _ln[141], ((V)(5D))))), Call(box_12, V.Undef, ((V)(54D)), ((V)(0D)), ((V)(8D)), ((V)(22D)), ((V)(10D)), ((V)(40D)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[142], _ln[142], ((V)(5D))))));
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis1353, int _argc1346, V i_1352, V _a1349, V _a1350, V _a1351, V[] _rest1347) => {
MC[] _mc1354 = _mc;
return PushC(o_1324, ref _mc1354[97], Call(box_12, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(22D)), ((V)(3D)), ((V)(3D)), ((V)("#6a4a2a")), Call(wd_29, V.Undef, Lit(ref _sh[143], _ln[143], ((V)(1.2)), ((V)((ToNum(i_1352) * 0.8)))))));
}, 1, "", true));
} else {
if (SEqN(t_1314, 3D)) {
InvokeSpread(o_1324, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc1325[98], Fn((V _arrowThis1362, int _argc1355, V i_1361, V _a1358, V _a1359, V _a1360, V[] _rest1356) => {
return Call(box_12, V.Undef, ((V)((FdLibm.Cos((ToNum(i_1361) * 2.09)) * 14D))), ((V)(0D)), ((V)((FdLibm.Sin((ToNum(i_1361) * 2.09)) * 14D))), ((V)(3D)), ((V)(12D)), ((V)(3D)), ((V)("#2c2d31")), Call(mt_28, V.Undef, Lit(ref _sh[144], _ln[144], ((V)(0.6)))));
}, 1, "", true))).Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(24D)), ((V)(10D)), ((V)("#3a3d44")), Call(mt_28, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D)))))))).Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(19.4)), ((V)(0D)), ((V)(24.6)), ((V)(1.2)), ((V)("#55585e")), Call(mt_28, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(22D)))))).V);
} else {
if (SEqN(t_1314, 4D)) {
InvokeC(o_1324, "push", ref _mc1325[99], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(24D)), ((V)(6D)), ((V)("#9a948a")), Call(pt_31, V.Undef, Lit(ref _sh[147], _ln[147], ((V)(20D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(18D)), ((V)(1D)), ((V)("#3a2a20")), Call(pt_31, V.Undef, Lit(ref _sh[148], _ln[148], ((V)(18D))))));
Call(rep_22, V.Undef, ((V)(7D)), Fn((V _arrowThis1370, int _argc1363, V i_1369, V _a1366, V _a1367, V _a1368, V[] _rest1364) => {
MC[] _mc1372 = _mc;
double a_1371 = 0;
a_1371 = ((PI_43 * 0.15) + (((ToNum(i_1369) / 7D) * 2D) * PI_43));
PushC(o_1324, ref _mc1372[100], Call(cush_13, V.Undef, ((V)((FdLibm.Cos(a_1371) * 52D))), ((V)(0D)), ((V)((FdLibm.Sin(a_1371) * 40D))), ((V)(22D)), ((V)(12D)), ((V)(22D)), ((V)((NumTruthy((ToNum(i_1369) % 2D)) ? "#e3946a" : "#2f9fb8"))), Call(fb_47, V.Undef, Lit(ref _sh[149], _ln[149], ((V)((-a_1371)))))));
return default;
}, 1, "", true));
} else {
Call(rep_22, V.Undef, ((V)(9D)), Fn((V _arrowThis1380, int _argc1373, V i_1379, V _a1376, V _a1377, V _a1378, V[] _rest1374) => {
MC[] _mc1382 = _mc;
double a_1381 = 0;
a_1381 = (((ToNum(i_1379) / 9D) * 2D) * PI_43);
PushC(o_1324, ref _mc1382[101], Call(cyl_14, V.Undef, ((V)((FdLibm.Cos(a_1381) * 22D))), ((V)(0D)), ((V)((FdLibm.Sin(a_1381) * 18D))), ((V)(4D)), ((V)((10D + ((ToNum(i_1379) % 3D) * 5D)))), ((V)("#bfeefa")), Call(em_46, V.Undef, Lit(ref _sh[150], _ln[150], ((V)(6D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((10D + ((ToNum(i_1379) % 3D) * 5D)))), ((V)(0D)), ((V)(0.1))))))));
return default;
}, 1, "", true));
PushC(o_1324, ref _mc1325[102], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(2D)), ((V)("#3a3a5a")), Call(pt_31, V.Undef, Lit(ref _sh[151], _ln[151], ((V)(16D))))));
}
}
}
}
return o_1324;
return default;
}, 1, "", true), ref _ic1383[155]);
SetC(D_1315, "fx", Fn((V _arrowThis1391, int _argc1384, V c_1390, V _a1387, V _a1388, V _a1389, V[] _rest1385) => {
IC[] _ic1398 = _ic;
V p_1392 = default;
V k_1393 = default;
double fy_1394 = 0;
JsStrBuf f_1395 = null;
V defs_1396 = default;
V fl_1397 = default;
p_1392 = GetC(c_1390, "p", ref _ic1398[156]);
k_1393 = GetC(c_1390, "k", ref _ic1398[157]);
fy_1394 = (SEqN(t_1314, 3D) ? 20D : (SEqN(t_1314, 4D) ? 6D : 3D));
f_1395 = new JsStrBuf("");
defs_1396 = Add(Add(FDEF_38, HUE_62), GLW_63);
fl_1397 = Call(flames_37, V.Undef, Call(p_1392, V.Undef, ((V)(0D)), ((V)(fy_1394)), ((V)(0D))), ((V)((ToNum(k_1393) * (SEqN(t_1314, 1D) ? 0.75 : 1D)))), Lit(ref _sh[152], _ln[152], ((V)((SEqN(t_1314, 1D) ? 3D : 5D))), ((V)((SEqN(t_1314, 1D) ? 5D : 9D))), ((V)((SEqN(t_1314, 1D) ? 14D : 20D))), ((V)(3.8)), ((V)(JsStrBuf.Begin().S("bf").V(t_1314).End()))));
f_1395.V((SEqN(t_1314, 5D) ? ((V)(string.Concat("<g filter=\"url(#bhBlue)\">", ToStr(fl_1397), "</g>"))) : fl_1397));
if (SEqN(t_1314, 3D)) {
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis1406, int _argc1399, V i_1405, V _a1402, V _a1403, V _a1404, V[] _rest1400) => {
double a_1407 = 0;
V q0_1408 = default;
V q1_1409 = default;
a_1407 = ((-0.6) + (ToNum(i_1405) * 0.6));
q0_1408 = Call(p_1392, V.Undef, ((V)((FdLibm.Cos(a_1407) * 46D))), ((V)(18D)), ((V)(((FdLibm.Sin(a_1407) * 30D) + 10D))));
q1_1409 = Call(p_1392, V.Undef, ((V)((FdLibm.Cos(a_1407) * 12D))), ((V)(26D)), ((V)((FdLibm.Sin(a_1407) * 8D))));
f_1395.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q0_1408)), "L", ToStr(Call(P2_25, V.Undef, q1_1409))))), ((V)("none")), ((V)("#8a6a48")), ((V)(1.2)))).S(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(q1_1409, 0)) - (2.4 * ToNum(k_1393))))))), "\" y=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(q1_1409, 1)) - (1.6 * ToNum(k_1393))))))), "\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)((4.8 * ToNum(k_1393)))))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((3.6 * ToNum(k_1393)))))), "\" rx=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.4 * ToNum(k_1393)))))), "\" fill=\"#fffaf1\" stroke=\"#d8c8b0\" stroke-width=\"0.5\"/>"));
return default;
}, 1, "", true));
}
f_1395.V(Call(glowAt_64, V.Undef, Call(p_1392, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D))), ((V)((44D * ToNum(k_1393)))), ((V)((SEqN(t_1314, 5D) ? "bhC" : "bhG"))), ((V)(0.45))));
return Lit(ref _sh[153], _ln[153], defs_1396, ((V)(f_1395.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_1392, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)((-56D)))), Call(p_1392, V.Undef, ((V)(80D)), ((V)(0D)), ((V)(56D))), Call(p_1392, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)(56D))), Call(p_1392, V.Undef, ((V)(80D)), ((V)(0D)), ((V)((-56D)))), Call(p_1392, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1383[158]);
return D_1315;
return default;
}, 1, "", true), ref _ic259[159]);
SetC(N_42, "bTide", Fn((V _arrowThis1417, int _argc1410, V S_1416, V _a1413, V _a1414, V _a1415, V[] _rest1411) => {
IC[] _ic1455 = _ic;
V t_1418 = default;
double RX_1419 = 0;
double RZ_1420 = 0;
V rc_1421 = default;
V D_1422 = default;
t_1418 = Call(T_48, V.Undef, S_1416);
RX_1419 = 40D;
RZ_1420 = 28D;
rc_1421 = ((V)((SEqN(t_1418, 3D) ? "#7f8f78" : (SEqN(t_1418, 4D) ? "#e8907a" : (SEqN(t_1418, 5D) ? "#6a6f9a" : "#9a948a")))));
D_1422 = Lit(ref _sh[156], _ln[156], ((V)(120D)), ((V)(90D)), ((V)("splash")), Arr(Lit(ref _sh[154], _ln[154], ((V)((-14D))), ((V)(0D)), ((V)(2D)), ((V)("splash"))), Lit(ref _sh[155], _ln[155], ((V)(16D)), ((V)(4D)), ((V)(2D)), ((V)("splash")))));
SetC(D_1422, "build", Fn((V _arrowThis1430, int _argc1423, V P_1429, V _a1426, V _a1427, V _a1428, V[] _rest1424) => {
MC[] _mc1434 = _mc;
V o_1431 = default;
V R_1432 = default;
double n_1433 = 0;
o_1431 = Arr();
R_1432 = Call(rng_23, V.Undef, ((V)(JsStrBuf.Begin().S("tide").V(t_1418).End())));
n_1433 = (SEqN(t_1418, 1D) ? 0D : 13D);
if (SEqN(t_1418, 1D)) {
PushC(o_1431, ref _mc1434[103], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((RX_1419 + 6D))), ((V)(1D)), ((V)("#8a7a5c")), Call(pt_31, V.Undef, Lit(ref _sh[157], _ln[157], ((V)(20D)), ((V)((RZ_1420 + 5D)))))));
}
Call(rep_22, V.Undef, ((V)(n_1433)), Fn((V _arrowThis1442, int _argc1435, V i_1441, V _a1438, V _a1439, V _a1440, V[] _rest1436) => {
MC[] _mc1445 = _mc;
double a_1443 = 0;
double r_1444 = 0;
a_1443 = (((ToNum(i_1441) / n_1433) * 2D) * PI_43);
r_1444 = (7D + (ToNum(Call(R_1432, V.Undef)) * 6D));
PushC(o_1431, ref _mc1445[104], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1443) * (RX_1419 + 4D)))), ((V)((r_1444 * 0.4))), ((V)((FdLibm.Sin(a_1443) * (RZ_1420 + 4D)))), ((V)(r_1444)), (((ToNum(i_1441) % 3D) == 0D) ? Call(shade_19, V.Undef, rc_1421, ((V)(1.1))) : rc_1421), Call(pt_31, V.Undef, Lit(ref _sh[158], _ln[158], ((V)(3D)), ((V)(9D)), ((V)(0.75))))));
return default;
}, 1, "", true));
if (SEqN(t_1418, 3D)) {
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis1453, int _argc1446, V i_1452, V _a1449, V _a1450, V _a1451, V[] _rest1447) => {
MC[] _mc1454 = _mc;
return PushC(o_1431, ref _mc1454[105], Call(ball_15, V.Undef, ((V)(((-24D) + (ToNum(i_1452) * 16D)))), ((V)(2D)), ((V)(((NumTruthy((ToNum(i_1452) % 2D)) ? 1D : (-1D)) * 10D))), ((V)(3.4)), GetK(Arr(((V)("#ff7aa0")), ((V)("#ffb3c8")), ((V)("#ff9a6a")), ((V)("#ff7aa0"))), i_1452), Call(fb_47, V.Undef, Lit(ref _sh[159], _ln[159], ((V)(3D)), ((V)(1.4))))));
}, 1, "", true));
}
return o_1431;
return default;
}, 1, "", true), ref _ic1455[160]);
SetC(D_1422, "fx", Fn((V _arrowThis1463, int _argc1456, V c_1462, V _a1459, V _a1460, V _a1461, V[] _rest1457) => {
IC[] _ic1471 = _ic;
V p_1464 = default;
V k_1465 = default;
V pal_1466 = default;
V W_1467 = default;
JsStrBuf f_1468 = null;
V defs_1469 = default;
double nc_1470 = 0;
p_1464 = GetC(c_1462, "p", ref _ic1471[161]);
k_1465 = GetC(c_1462, "k", ref _ic1471[162]);
pal_1466 = (SEqN(t_1418, 1D) ? Arr(((V)("#4a3a24")), ((V)("#6a5a3e")), ((V)("#a8987a")), ((V)("#e8dcc0"))) : (SEqN(t_1418, 5D) ? Arr(((V)("#0a1838")), ((V)("#183a6a")), ((V)("#4f7ab8")), ((V)("#bfe6ff"))) : (SEqN(t_1418, 4D) ? GetC(WP_36, "lagoon", ref _ic1471[163]) : GetC(WP_36, "pool", ref _ic1471[164]))));
W_1467 = Call(water_35, V.Undef, p_1464, Lit(ref _sh[161], _ln[161], Lit(ref _sh[160], _ln[160], ((V)(RX_1419)), ((V)(RZ_1420))), ((V)(1.2)), pal_1466, ((V)((SEqN(t_1418, 1D) ? 1D : 5D))), ((V)(0.35)), ((V)((SEqN(t_1418, 1D) ? 0.1 : 0.4)))));
f_1468 = new JsStrBuf("");
defs_1469 = Add(GetC(W_1467, "defs", ref _ic1471[165]), GLW_63);
if ((SEqN(t_1418, 2D) || SEqN(t_1418, 3D))) {
f_1468.V(Add(Call(star5_60, V.Undef, Call(p_1464, V.Undef, ((V)((-20D))), ((V)(1.6)), ((V)(10D))), ((V)((ToNum(k_1465) * 1.2))), ((V)("#ff8a4a")), ((V)(20D))), Call(star5_60, V.Undef, Call(p_1464, V.Undef, ((V)(22D)), ((V)(1.6)), ((V)((-8D)))), k_1465, ((V)("#ffb340")), ((V)((-10D))))));
}
if (SEqN(t_1418, 4D)) {
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis1479, int _argc1472, V i_1478, V _a1475, V _a1476, V _a1477, V[] _rest1473) => {
V q_1480 = default;
q_1480 = Call(p_1464, V.Undef, ((V)(((-26D) + (ToNum(i_1478) * 24D)))), ((V)(1.4)), ((V)(((-12D) + ((ToNum(i_1478) % 2D) * 16D)))));
f_1468.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_1480)), ") scale(", ToStr(Call(n4_24, V.Undef, k_1465)), ")\"><path d=\"M0 0V-10M0 -6l-4 -4M0 -4l4 -5M0 -8l3 -3\" stroke=\"", ToStr(GetK(Arr(((V)("#ff7a5a")), ((V)("#ffb3c8")), ((V)("#ffd66b"))), i_1478)), "\" stroke-width=\"2\" stroke-linecap=\"round\" fill=\"none\"/></g>"));
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis1488, int _argc1481, V i_1487, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
return ((V)(f_1468.S(string.Concat("<g><animateMotion dur=\"", ToStr(Add(((V)(5D)), i_1487)), "s\" begin=\"", NumStr(((-ToNum(i_1487)) * 1.6)), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_25, V.Undef, Call(p_1464, V.Undef, ((V)((-26D))), ((V)(1.4)), ((V)(((-8D) + (ToNum(i_1487) * 7D))))))), "Q", ToStr(Call(P2_25, V.Undef, Call(p_1464, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)((16D - (ToNum(i_1487) * 8D))))))), " ", ToStr(Call(P2_25, V.Undef, Call(p_1464, V.Undef, ((V)(26D)), ((V)(1.4)), ((V)(((-6D) + (ToNum(i_1487) * 6D))))))), "Q", ToStr(Call(P2_25, V.Undef, Call(p_1464, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(((-18D) + (ToNum(i_1487) * 6D))))))), " ", ToStr(Call(P2_25, V.Undef, Call(p_1464, V.Undef, ((V)((-26D))), ((V)(1.4)), ((V)(((-8D) + (ToNum(i_1487) * 7D))))))), "\" rotate=\"auto\"/><path d=\"M-3 0Q0 -2 3 0Q0 2 -3 0ZM-3 0L-5.4 -1.6V1.6Z\" fill=\"", ToStr(GetK(Arr(((V)("#ffb340")), ((V)("#ff7a6a")), ((V)("#ffe066"))), i_1487)), "\" transform=\"scale(", ToStr(Call(n4_24, V.Undef, k_1465)), ")\"/></g>")).Str));
}, 1, "", true));
}
if (SEqN(t_1418, 5D)) {
f_1468.V(Call(glowAt_64, V.Undef, Call(p_1464, V.Undef, ((V)(0D)), ((V)(1.2)), ((V)(0D))), ((V)((40D * ToNum(k_1465)))), ((V)("bhC")), ((V)(0.6)))).S(string.Concat("<g transform=\"", ToStr(Call(planeH_26, V.Undef, p_1464, ((V)(1.3)))), "\"><circle cx=\"6\" cy=\"-4\" r=\"7\" fill=\"#fff8dc\" opacity=\"0.85\">", ToStr(Call(AN_54, V.Undef, ((V)("opacity")), ((V)("0.85;0.5;0.85")), ((V)(3D)))), "</circle></g>"));
}
nc_1470 = (SEqN(t_1418, 1D) ? 1D : (SEqN(t_1418, 2D) ? 2D : 3D));
Call(rep_22, V.Undef, ((V)(nc_1470)), Fn((V _arrowThis1496, int _argc1489, V i_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
double a_1497 = 0;
V q_1498 = default;
a_1497 = (PI_43 * (0.25 + (ToNum(i_1495) * 0.5)));
q_1498 = Call(p_1464, V.Undef, ((V)((FdLibm.Cos(a_1497) * (RX_1419 + 2D)))), ((V)(7D)), ((V)((FdLibm.Sin(a_1497) * (RZ_1420 + 3D)))));
f_1468.V(Call(crab_59, V.Undef, q_1498, k_1465, ((V)((SEqN(t_1418, 5D) ? "#ff9ac8" : "#e2554a"))), Add(((V)(3D)), i_1495), ((V)(((-ToNum(i_1495)) * 1.3))), ((V)((5D * ToNum(k_1465))))));
return default;
}, 1, "", true));
return Lit(ref _sh[162], _ln[162], defs_1469, GetC(W_1467, "svg", ref _ic1471[166]), ((V)(f_1468.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_1464, V.Undef, ((V)(((-RX_1419) - 14D))), ((V)(0D)), ((V)(((-RZ_1420) - 14D)))), Call(p_1464, V.Undef, ((V)((RX_1419 + 14D))), ((V)(0D)), ((V)((RZ_1420 + 14D)))), Call(p_1464, V.Undef, ((V)(((-RX_1419) - 14D))), ((V)(0D)), ((V)((RZ_1420 + 14D)))), Call(p_1464, V.Undef, ((V)((RX_1419 + 14D))), ((V)(0D)), ((V)(((-RZ_1420) - 14D)))), Call(p_1464, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1455[167]);
return D_1422;
return default;
}, 1, "", true), ref _ic259[168]);
SetC(N_42, "bFloat", Fn((V _arrowThis1506, int _argc1499, V S_1505, V _a1502, V _a1503, V _a1504, V[] _rest1500) => {
IC[] _ic1531 = _ic;
V t_1507 = default;
V D_1508 = default;
t_1507 = Call(T_48, V.Undef, S_1505);
D_1508 = Lit(ref _sh[164], _ln[164], GetIdx(Arr(((V)(70D)), ((V)(80D)), ((V)(130D)), ((V)(120D)), ((V)(150D))), (ToNum(t_1507) - 1D)), GetIdx(Arr(((V)(70D)), ((V)(74D)), ((V)(56D)), ((V)(64D)), ((V)(70D))), (ToNum(t_1507) - 1D)), ((V)(1D)), ((V)("ride")), Arr(Lit(ref _sh[163], _ln[163], ((V)((GeN(t_1507, 3D) ? 8D : 0D))), ((V)(0D)), GetIdx(Arr(((V)(7D)), ((V)(8D)), ((V)(10D)), ((V)(12D)), ((V)(14D))), (ToNum(t_1507) - 1D)), ((V)("ride")))));
SetC(D_1508, "build", Fn((V _arrowThis1516, int _argc1509, V P_1515, V _a1512, V _a1513, V _a1514, V[] _rest1510) => {
MC[] _mc1518 = _mc;
V o_1517 = default;
o_1517 = Arr();
if (SEqN(t_1507, 1D)) {
PushC(o_1517, ref _mc1518[106], Call(arcW_17, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(30D)), ((V)(13D)), ((V)(9D)), ((V)(0D)), ((V)((2D * PI_43))), ((V)("#3a3d44")), Call(fb_47, V.Undef, Lit(ref _sh[165], _ln[165], ((V)(24D)), ((V)(1D))))));
} else {
if (SEqN(t_1507, 2D)) {
InvokeC(o_1517, "push", ref _mc1518[107], Call(arcW_17, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(32D)), ((V)(30D)), ((V)(14D)), ((V)(10D)), ((V)(0D)), ((V)((2D * PI_43))), ((V)("#ffd23f")), Call(cer_30, V.Undef, Lit(ref _sh[166], _ln[166], ((V)(24D)), ((V)(1D))))), Call(ball_15, V.Undef, ((V)((-30D))), ((V)(22D)), ((V)(0D)), ((V)(10D)), ((V)("#ffd23f")), Call(cer_30, V.Undef, Lit(ref _sh[167], _ln[167], ((V)(5D)), ((V)(1D))))), Call(ball_15, V.Undef, ((V)((-40D))), ((V)(20D)), ((V)(0D)), ((V)(4D)), ((V)("#ff8a2a")), Call(cer_30, V.Undef, Lit(ref _sh[168], _ln[168], ((V)(1.8)), ((V)(0.6)), ((V)(3D))))));
} else {
if (SEqN(t_1507, 3D)) {
Invoke(o_1517, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)((-2D))), ((V)(0D)), ((V)(62D)), ((V)(14D)), ((V)("#b8804a")), Call(wd_29, V.Undef, Lit(ref _sh[169], _ln[169], ((V)(24D)), ((V)(26D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(56D)), ((V)(1D)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[170], _ln[170], ((V)(19D)), ((V)(24D))))), Call(box_12, V.Undef, ((V)(8D)), ((V)(8D)), ((V)(0D)), ((V)(14D)), ((V)(2.4)), ((V)(38D)), ((V)("#c48a52")), Call(wd_29, V.Undef, Lit(ref _sh[171], _ln[171], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((-6D))), ((V)(13D)), ((V)(26D)), ((V)(70D)), ((V)(2D)), ((V)(3D)), ((V)("#d8b07a")), Call(wd_29, V.Undef, Lit(ref _sh[172], _ln[172], ((V)(1D)), ((V)(0.2))))), Call(box_12, V.Undef, ((V)((-6D))), ((V)(13D)), ((V)((-26D))), ((V)(70D)), ((V)(2D)), ((V)(3D)), ((V)("#d8b07a")), Call(wd_29, V.Undef, Lit(ref _sh[173], _ln[173], ((V)(1D)), ((V)((-0.2)))))));
} else {
if (SEqN(t_1507, 4D)) {
InvokeC(o_1517, "push", ref _mc1518[108], Call(cyl_14, V.Undef, ((V)(0D)), ((V)((-2D))), ((V)(0D)), ((V)(56D)), ((V)(16D)), ((V)("#fffaf6")), Call(cer_30, V.Undef, Lit(ref _sh[174], _ln[174], ((V)(30D)), ((V)(26D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(48D)), ((V)(1D)), ((V)("#3fb0c8")), Call(fb_47, V.Undef, Lit(ref _sh[175], _ln[175], ((V)(24D)), ((V)(24D))))), Call(slab_16, V.Undef, ((V)((-14D))), ((V)(12D)), ((V)((-24D))), ((V)(40D)), ((V)(18D)), ((V)(4D)), ((V)("#fffaf6")), Call(cer_30, V.Undef, Lit(ref _sh[176], _ln[176], ((V)(9D)), ((V)(1D))))), Call(slab_16, V.Undef, ((V)((-14D))), ((V)(12D)), ((V)(24D)), ((V)(40D)), ((V)(18D)), ((V)(4D)), ((V)("#fffaf6")), Call(cer_30, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(9D)), ((V)(1D))))));
} else {
InvokeSpread(o_1517, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)((-2D))), ((V)(0D)), ((V)(72D)), ((V)(18D)), ((V)("#e8b84a")), Call(mt_28, V.Undef, Lit(ref _sh[178], _ln[178], ((V)(32D)), ((V)(28D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D)))))))).Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(64D)), ((V)(1.4)), ((V)("#7a1e2c")), Call(fb_47, V.Undef, Lit(ref _sh[179], _ln[179], ((V)(26D)), ((V)(26D)))))).Spread(InvokeC(Arr(Arr(((V)((-40D))), ((V)((-18D)))), Arr(((V)((-40D))), ((V)(18D))), Arr(((V)(40D)), ((V)((-18D)))), Arr(((V)(40D)), ((V)(18D)))), "map", ref _mc1518[109], Fn((V _arrowThis1530, int _argc1519, V _a1521, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
V x_1527 = default;
V z_1529 = default;
{ V _t1525 = ListOf(_a1521);
{ V _t1526 = GetIdx(_t1525, 0D);
x_1527 = _t1526; }
{ V _t1528 = GetIdx(_t1525, 1D);
z_1529 = _t1528; }
}
return Call(cyl_14, V.Undef, x_1527, ((V)(16D)), z_1529, ((V)(1.8)), ((V)(50D)), GOLD_44, Call(mt_28, V.Undef, Lit(ref _sh[180], _ln[180], ((V)(8D)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(66D)), ((V)(0D)), ((V)(88D)), ((V)(3D)), ((V)(42D)), ((V)("#7a1e2c")), Call(fb_47, V.Undef, Lit(ref _sh[181], _ln[181], ((V)(2D)))))).V);
}
}
}
}
return o_1517;
return default;
}, 1, "", true), ref _ic1531[169]);
SetC(D_1508, "fx", Fn((V _arrowThis1539, int _argc1532, V c_1538, V _a1535, V _a1536, V _a1537, V[] _rest1533) => {
MC[] _mc1556 = _mc;
IC[] _ic1544 = _ic;
V p_1540 = default;
V k_1541 = default;
JsStrBuf f_1542 = null;
V u_1543 = default;
p_1540 = GetC(c_1538, "p", ref _ic1544[170]);
k_1541 = GetC(c_1538, "k", ref _ic1544[171]);
f_1542 = JsStrBuf.Local("");
u_1543 = Call(ripples_61, V.Undef, p_1540, ((V)((ToNum(GetC(D_1508, "w", ref _ic1544[172])) * 0.55))), ((V)((ToNum(GetC(D_1508, "d", ref _ic1544[173])) * 0.5))), ((V)(2D)), ((V)(2.8)));
if (SEqN(t_1507, 1D)) {
f_1542.V(Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_1540, Arr(Arr(((V)(16D)), ((V)(9.2)), ((V)(18D))), Arr(((V)(26D)), ((V)(9.2)), ((V)(10D))), Arr(((V)(22D)), ((V)(9.2)), ((V)(22D))))), ((V)("#e2554a")), ((V)("#7a2a20")), ((V)(0.6))));
}
if (SEqN(t_1507, 2D)) {
Tup q_1545 = default;
q_1545 = CallT(p_1540, V.Undef, ((V)((-34D))), ((V)(26D)), ((V)(0D)));
f_1542.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1545.Get(0)) - (3D * ToNum(k_1541))))))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1545.Get(1)) - (1D * ToNum(k_1541))))))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.4 * ToNum(k_1541)))))), "\" fill=\"#2a1a10\"/>"));
}
if (SEqN(t_1507, 4D)) {
V pts_1546 = default;
Tup hq_1547 = default;
pts_1546 = InvokeC(Call(curve_34, V.Undef, Arr(((V)((-50D))), ((V)(10D)), ((V)(0D))), Arr(((V)((-66D))), ((V)(40D)), ((V)(0D))), Arr(((V)((-52D))), ((V)(62D)), ((V)(0D))), ((V)(8D))), "map", ref _mc1556[110], Fn((V _arrowThis1555, int _argc1548, V q_1554, V _a1551, V _a1552, V _a1553, V[] _rest1549) => {
return CallSpread1(p_1540, V.Undef, q_1554);
}, 1, "", true));
f_1542.V(Call(tube_33, V.Undef, pts_1546, ((V)(6D)), k_1541, ((V)("#fffaf6")), ((V)("#ffffff")), ((V)("#9aa4b0"))));
hq_1547 = CallT(p_1540, V.Undef, ((V)((-52D))), ((V)(66D)), ((V)(0D)));
f_1542.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, hq_1547.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, hq_1547.Get(1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((7D * ToNum(k_1541)))))), "\" fill=\"#fffaf6\" stroke=\"#9aa4b0\" stroke-width=\"0.8\"/><path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(hq_1547.Get(0)) - (6D * ToNum(k_1541))))))), " ", ToStr(Call(f1_21, V.Undef, hq_1547.Get(1))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-8D) * ToNum(k_1541)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1541)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((8D * ToNum(k_1541)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((3D * ToNum(k_1541)))))), "Z\" fill=\"#ff8a2a\" stroke=\"#c4561c\" stroke-width=\"0.6\"/><circle cx=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(hq_1547.Get(0)) - (2D * ToNum(k_1541))))))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(hq_1547.Get(1)) - (2D * ToNum(k_1541))))))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.2 * ToNum(k_1541)))))), "\" fill=\"#2a1a10\"/>"));
}
if (SEqN(t_1507, 5D)) {
V q_1557 = default;
f_1542.V(Call(cone_57, V.Undef, p_1540, k_1541, Lit(ref _sh[182], _ln[182], ((V)(69D)), ((V)(14D)), ((V)(56D)), ((V)(4D)), ((V)((PI_43 / 4D))), Arr(((V)("#a8243a")), ((V)("#7a1e2c"))), ((V)(0D)), GOLD_44)));
q_1557 = Call(p_1540, V.Undef, ((V)(0D)), ((V)(84D)), ((V)(0D)));
f_1542.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q_1557)), "l0 ", ToStr(Call(f1_21, V.Undef, ((V)(((-14D) * ToNum(k_1541))))))))), ((V)("none")), GOLD_44, ((V)(1.4)))).S(string.Concat("<g>", ToStr(Call(AT_53, V.Undef, ((V)("skewY")), ((V)("-8;8;-8")), ((V)(1.6)))), "<path d=\"M", ToStr(Call(f1_21, V.Undef, GetI(q_1557, 0))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(q_1557, 1)) - (14D * ToNum(k_1541))))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((12D * ToNum(k_1541)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((3D * ToNum(k_1541)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-12D) * ToNum(k_1541)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((4D * ToNum(k_1541)))))), "Z\" fill=\"#ffd23f\"/></g>"));
}
return Lit(ref _sh[183], _ln[183], u_1543, ((V)(f_1542.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_1540, V.Undef, ((V)(((-ToNum(GetC(D_1508, "w", ref _ic1544[174]))) * 0.7))), ((V)(0D)), ((V)(((-ToNum(GetC(D_1508, "d", ref _ic1544[175]))) * 0.7)))), Call(p_1540, V.Undef, ((V)((ToNum(GetC(D_1508, "w", ref _ic1544[176])) * 0.7))), ((V)(0D)), ((V)((ToNum(GetC(D_1508, "d", ref _ic1544[177])) * 0.7)))), Call(p_1540, V.Undef, ((V)(((-ToNum(GetC(D_1508, "w", ref _ic1544[178]))) * 0.7))), ((V)(0D)), ((V)((ToNum(GetC(D_1508, "d", ref _ic1544[179])) * 0.7)))), Call(p_1540, V.Undef, ((V)((ToNum(GetC(D_1508, "w", ref _ic1544[180])) * 0.7))), ((V)(0D)), ((V)(((-ToNum(GetC(D_1508, "d", ref _ic1544[181]))) * 0.7)))), Call(p_1540, V.Undef, ((V)(0D)), ((V)((SEqN(t_1507, 5D) ? 100D : (SEqN(t_1507, 4D) ? 76D : 40D)))), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1531[182]);
return D_1508;
return default;
}, 1, "", true), ref _ic259[183]);
SetC(N_42, "bTower", Fn((V _arrowThis1565, int _argc1558, V S_1564, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
IC[] _ic1623 = _ic;
V t_1566 = default;
V H_1567 = default;
V D_1568 = default;
t_1566 = Call(T_48, V.Undef, S_1564);
H_1567 = GetIdx(Arr(((V)(24D)), ((V)(52D)), ((V)(60D)), ((V)(64D)), ((V)(70D))), (ToNum(t_1566) - 1D));
D_1568 = Lit(ref _sh[185], _ln[185], ((V)(100D)), ((V)(90D)), ((V)("sit")), Arr(Lit(ref _sh[184], _ln[184], ((V)(0D)), ((V)((SEqN(t_1566, 1D) ? 2D : 10D))), Add(H_1567, ((V)(4D))), ((V)("sit")))));
SetC(D_1568, "build", Fn((V _arrowThis1576, int _argc1569, V P_1575, V _a1572, V _a1573, V _a1574, V[] _rest1570) => {
MC[] _mc1578 = _mc;
V o_1577 = default;
o_1577 = Arr();
if (SEqN(t_1566, 1D)) {
InvokeC(o_1577, "push", ref _mc1578[111], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(38D)), H_1567, ((V)(34D)), ((V)("#c49a62")), Call(wd_29, V.Undef, Lit(ref _sh[186], _ln[186], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(17.4)), ((V)(34D)), ((V)(3D)), ((V)(0.6)), ((V)("#8a6a42")), Call(wd_29, V.Undef)), Call(box_12, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(17.4)), ((V)(34D)), ((V)(3D)), ((V)(0.6)), ((V)("#8a6a42")), Call(wd_29, V.Undef)));
} else {
if (SEqN(t_1566, 2D)) {
InvokeC(Arr(Arr(((V)((-18D))), ((V)((-14D)))), Arr(((V)(18D)), ((V)((-14D)))), Arr(((V)((-18D))), ((V)(18D))), Arr(((V)(18D)), ((V)(18D)))), "forEach", ref _mc1578[113], Fn((V _arrowThis1590, int _argc1579, V _a1581, V _a1582, V _a1583, V _a1584, V[] _rest1580) => {
MC[] _mc1591 = _mc;
V x_1587 = default;
V z_1589 = default;
{ V _t1585 = ListOf(_a1581);
{ V _t1586 = GetIdx(_t1585, 0D);
x_1587 = _t1586; }
{ V _t1588 = GetIdx(_t1585, 1D);
z_1589 = _t1588; }
}
return PushC(o_1577, ref _mc1591[112], Call(box_12, V.Undef, x_1587, ((V)(0D)), z_1589, ((V)(4D)), H_1567, ((V)(4D)), ((V)("#f4f1ea")), Call(pt_31, V.Undef, Lit(ref _sh[187], _ln[187], ((V)(1D))))));
}, 1, "", true));
InvokeSpread(o_1577, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), H_1567, ((V)(2D)), ((V)(44D)), ((V)(4D)), ((V)(40D)), ((V)("#f4f1ea")), Call(pt_31, V.Undef, Lit(ref _sh[188], _ln[188], ((V)(1D)))))).Add(Call(slab_16, V.Undef, ((V)(0D)), Add(H_1567, ((V)(4D))), ((V)((-16D))), ((V)(44D)), ((V)(26D)), ((V)(3D)), ((V)("#f4f1ea")), Call(pt_31, V.Undef, Lit(ref _sh[189], _ln[189], ((V)(2D)))))).Spread(InvokeC(Arr(((V)(12D)), ((V)(26D)), ((V)(40D))), "map", ref _mc1578[114], Fn((V _arrowThis1599, int _argc1592, V y_1598, V _a1595, V _a1596, V _a1597, V[] _rest1593) => {
return Call(box_12, V.Undef, ((V)(0D)), y_1598, ((V)(18D)), ((V)(36D)), ((V)(2D)), ((V)(2D)), ((V)("#e8e2d6")), Call(pt_31, V.Undef, Lit(ref _sh[190], _ln[190], ((V)(0.6)))));
}, 1, "", true))).V);
} else {
V hc_1600 = default;
V st_1601 = default;
hc_1600 = ((V)((SEqN(t_1566, 3D) ? "#e2554a" : (SEqN(t_1566, 4D) ? "#f4f1ea" : "#ffffff"))));
st_1601 = ((V)((SEqN(t_1566, 5D) ? "#e2554a" : "#ffffff")));
if (SEqN(t_1566, 5D)) {
InvokeSpread(o_1577, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-6D))), ((V)(26D)), H_1567, ((V)("#ffffff")), Call(pt_31, V.Undef, Lit(ref _sh[191], _ln[191], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.1))), Arr(H_1567, ((V)(0D)), ((V)(0.86)))))))).Spread(InvokeC(Arr(((V)(0.2)), ((V)(0.5)), ((V)(0.8))), "map", ref _mc1578[115], Fn((V _arrowThis1609, int _argc1602, V u_1608, V _a1605, V _a1606, V _a1607, V[] _rest1603) => {
return Call(cyl_14, V.Undef, ((V)(0D)), ((V)((ToNum(H_1567) * ToNum(u_1608)))), ((V)((-6D))), ((V)(((26D * (1.1 - (0.24 * ToNum(u_1608)))) + 0.4))), ((V)((ToNum(H_1567) * 0.14))), ((V)("#e2554a")), Call(pt_31, V.Undef, Lit(ref _sh[192], _ln[192], ((V)(22D)))));
}, 1, "", true))).Add(Call(cyl_14, V.Undef, ((V)(0D)), H_1567, ((V)((-6D))), ((V)(30D)), ((V)(4D)), ((V)("#2c2d31")), Call(mt_28, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(22D)))))).V);
} else {
InvokeC(Arr(Arr(((V)((-26D))), ((V)((-22D)))), Arr(((V)(26D)), ((V)((-22D)))), Arr(((V)((-26D))), ((V)(18D))), Arr(((V)(26D)), ((V)(18D)))), "forEach", ref _mc1578[117], Fn((V _arrowThis1621, int _argc1610, V _a1612, V _a1613, V _a1614, V _a1615, V[] _rest1611) => {
MC[] _mc1622 = _mc;
V x_1618 = default;
V z_1620 = default;
{ V _t1616 = ListOf(_a1612);
{ V _t1617 = GetIdx(_t1616, 0D);
x_1618 = _t1617; }
{ V _t1619 = GetIdx(_t1616, 1D);
z_1620 = _t1619; }
}
return PushC(o_1577, ref _mc1622[116], Call(box_12, V.Undef, x_1618, ((V)(0D)), z_1620, ((V)(5D)), H_1567, ((V)(5D)), ((V)("#f4f1ea")), Call(wd_29, V.Undef, Lit(ref _sh[194], _ln[194], ((V)(1D))))));
}, 1, "", true));
InvokeC(o_1577, "push", ref _mc1578[118], Call(box_12, V.Undef, ((V)(0D)), H_1567, ((V)((-2D))), ((V)(64D)), ((V)(4D)), ((V)(52D)), ((V)("#d8b07a")), Call(wd_29, V.Undef, Lit(ref _sh[195], _ln[195], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), Add(H_1567, ((V)(4D))), ((V)((-12D))), ((V)(50D)), ((V)(34D)), ((V)(30D)), hc_1600, Call(pt_31, V.Undef, Lit(ref _sh[196], _ln[196], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), Add(H_1567, ((V)(38D))), ((V)((-12D))), ((V)(58D)), ((V)(4D)), ((V)(38D)), st_1601, Call(pt_31, V.Undef, Lit(ref _sh[197], _ln[197], ((V)(2D))))), Call(prismZ_18, V.Undef, ((V)((-10D))), ((V)(10D)), Arr(Arr(((V)(20D)), ((V)(0D))), Arr(((V)(30D)), ((V)(0D))), Arr(((V)(26D)), ((V)(4D))), Arr(((V)(8D)), H_1567), Arr(((V)(2D)), H_1567)), ((V)("#d8b07a")), Call(wd_29, V.Undef)));
}
if (SEqN(t_1566, 4D)) {
PushC(o_1577, ref _mc1578[119], Call(cyl_14, V.Undef, ((V)(32D)), ((V)(0D)), ((V)((-30D))), ((V)(1.8)), Add(H_1567, ((V)(70D))), ((V)("#9aa1a6")), Call(mt_28, V.Undef, Lit(ref _sh[198], _ln[198], ((V)(6D))))));
}
}
}
return o_1577;
return default;
}, 1, "", true), ref _ic1623[184]);
SetC(D_1568, "fx", Fn((V _arrowThis1631, int _argc1624, V c_1630, V _a1627, V _a1628, V _a1629, V[] _rest1625) => {
IC[] _ic1636 = _ic;
V p_1632 = default;
V k_1633 = default;
JsStrBuf f_1634 = null;
V defs_1635 = default;
p_1632 = GetC(c_1630, "p", ref _ic1636[185]);
k_1633 = GetC(c_1630, "k", ref _ic1636[186]);
f_1634 = JsStrBuf.Local("");
defs_1635 = GLW_63;
if (SEqN(t_1566, 2D)) {
f_1634.V(Add(Call(cone_57, V.Undef, p_1632, k_1633, Lit(ref _sh[199], _ln[199], Add(H_1567, ((V)(52D))), ((V)(10D)), ((V)(34D)), ((V)(10D)), ((V)((-10D))), Arr(((V)("#e2554a")), ((V)("#ffffff"))))), Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_1632, V.Undef, ((V)(0D)), Add(H_1567, ((V)(30D))), ((V)((-16D)))))), "L", ToStr(Call(P2_25, V.Undef, Call(p_1632, V.Undef, ((V)(0D)), Add(H_1567, ((V)(52D))), ((V)((-10D))))))))), ((V)("none")), ((V)("#9aa1a6")), ((V)(1.4)))));
}
if ((SEqN(t_1566, 3D) || SEqN(t_1566, 4D))) {
V q_1637 = default;
q_1637 = Call(p_1632, V.Undef, ((V)(0D)), Add(H_1567, ((V)(22D))), ((V)(3.4)));
f_1634.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_1637)), ") scale(", ToStr(Call(n4_24, V.Undef, k_1633)), ")\"><circle r=\"7\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3.4\"/><circle r=\"7\" fill=\"none\" stroke=\"#e2554a\" stroke-width=\"3.4\" stroke-dasharray=\"5.5 5.5\"/></g>"));
}
if (SEqN(t_1566, 4D)) {
V q_1638 = default;
q_1638 = Call(p_1632, V.Undef, ((V)(32D)), Add(H_1567, ((V)(70D))), ((V)((-30D))));
f_1634.S(string.Concat("<g>", ToStr(Call(AT_53, V.Undef, ((V)("skewY")), ((V)("-8;8;-8")), ((V)(1.5)))), "<path d=\"M", ToStr(Call(P2_25, V.Undef, q_1638)), "l", ToStr(Call(f1_21, V.Undef, ((V)((18D * ToNum(k_1633)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((4D * ToNum(k_1633)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-18D) * ToNum(k_1633)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((6D * ToNum(k_1633)))))), "Z\" fill=\"#ffd23f\" stroke=\"#8a5d00\" stroke-width=\"0.6\"/><path d=\"M", ToStr(Call(f1_21, V.Undef, GetI(q_1638, 0))), " ", ToStr(Call(f1_21, V.Undef, Add(GetI(q_1638, 1), ((V)((3D * ToNum(k_1633))))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((18D * ToNum(k_1633)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((1D * ToNum(k_1633)))))), "\" stroke=\"#e2554a\" stroke-width=\"", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1633)))))), "\"/></g>"));
}
if (SEqN(t_1566, 5D)) {
Tup q_1639 = default;
q_1639 = CallT(p_1632, V.Undef, ((V)(0D)), Add(H_1567, ((V)(14D))), ((V)((-6D))));
f_1634.S(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1639.Get(0)) - (10D * ToNum(k_1633))))))), "\" y=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1639.Get(1)) - (12D * ToNum(k_1633))))))), "\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)((20D * ToNum(k_1633)))))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((12D * ToNum(k_1633)))))), "\" rx=\"", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1633)))))), "\" fill=\"#fff6c8\" stroke=\"#2c2d31\" stroke-width=\"1\"/>")).V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1639.Get(0)) - (12D * ToNum(k_1633))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1639.Get(1)) - (12D * ToNum(k_1633))))))), "L", ToStr(Call(f1_21, V.Undef, q_1639.Get(0))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1639.Get(1)) - (22D * ToNum(k_1633))))))), "L", ToStr(Call(f1_21, V.Undef, Add(q_1639.Get(0), ((V)((12D * ToNum(k_1633))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1639.Get(1)) - (12D * ToNum(k_1633))))))), "Z"))), ((V)("#e2554a")), ((V)("#7a2a20")), ((V)(1D)))).V(Call(glowAt_64, V.Undef, Arr(q_1639.Get(0), ((V)((ToNum(q_1639.Get(1)) - (6D * ToNum(k_1633)))))), ((V)((26D * ToNum(k_1633)))), ((V)("bhG")), ((V)(0.8))));
}
return Lit(ref _sh[200], _ln[200], defs_1635, ((V)(f_1634.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_1632, V.Undef, ((V)((-56D))), ((V)(0D)), ((V)((-46D)))), Call(p_1632, V.Undef, ((V)(56D)), ((V)(0D)), ((V)(46D))), Call(p_1632, V.Undef, ((V)((-56D))), ((V)(0D)), ((V)(46D))), Call(p_1632, V.Undef, ((V)(56D)), ((V)(0D)), ((V)((-46D)))), Call(p_1632, V.Undef, ((V)(0D)), Add(H_1567, ((V)((SEqN(t_1566, 4D) ? 80D : 70D)))), ((V)((-10D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1623[187]);
return D_1568;
return default;
}, 1, "", true), ref _ic259[188]);
SetC(N_42, "bCooler", Fn((V _arrowThis1647, int _argc1640, V S_1646, V _a1643, V _a1644, V _a1645, V[] _rest1641) => {
IC[] _ic1696 = _ic;
V t_1648 = default;
V D_1649 = default;
t_1648 = Call(T_48, V.Undef, S_1646);
D_1649 = Lit(ref _sh[202], _ln[202], ((V)(70D)), ((V)(50D)), ((V)("treat")), Lit(ref _sh[201], _ln[201], ((V)(0D)), ((V)(40D))));
SetC(D_1649, "build", Fn((V _arrowThis1657, int _argc1650, V P_1656, V _a1653, V _a1654, V _a1655, V[] _rest1651) => {
MC[] _mc1659 = _mc;
V o_1658 = default;
o_1658 = Arr();
if (SEqN(t_1648, 1D)) {
InvokeC(o_1658, "push", ref _mc1659[120], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(24D)), ((V)(30D)), ((V)("#f4f1ea")), Call(pt_31, V.Undef, Lit(ref _sh[203], _ln[203], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(46D)), ((V)(5D)), ((V)(32D)), ((V)("#e8e4dc")), Call(pt_31, V.Undef, Lit(ref _sh[204], _ln[204], ((V)(3D))))));
} else {
if (SEqN(t_1648, 2D)) {
InvokeC(o_1658, "push", ref _mc1659[121], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(48D)), ((V)(26D)), ((V)(32D)), ((V)("#e2554a")), Call(pt_31, V.Undef, Lit(ref _sh[205], _ln[205], ((V)(4D)), ((V)(1.6))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(50D)), ((V)(6D)), ((V)(34D)), ((V)("#ffffff")), Call(pt_31, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(4D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(30D)), ((V)(2D)), ((V)(4D)), ((V)("#9aa1a6")), Call(mt_28, V.Undef, Lit(ref _sh[207], _ln[207], ((V)(1D))))));
} else {
if (SEqN(t_1648, 3D)) {
InvokeSpread(o_1658, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(60D)), ((V)(26D)), ((V)(36D)), ((V)("#3fb0c8")), Call(pt_31, V.Undef, Lit(ref _sh[208], _ln[208], ((V)(3D)))))).Spread(InvokeC(Arr(Arr(((V)((-24D))), ((V)(16D))), Arr(((V)(24D)), ((V)(16D))), Arr(((V)((-24D))), ((V)((-16D)))), Arr(((V)(24D)), ((V)((-16D))))), "map", ref _mc1659[122], Fn((V _arrowThis1671, int _argc1660, V _a1662, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
V x_1668 = default;
V z_1670 = default;
{ V _t1666 = ListOf(_a1662);
{ V _t1667 = GetIdx(_t1666, 0D);
x_1668 = _t1667; }
{ V _t1669 = GetIdx(_t1666, 1D);
z_1670 = _t1669; }
}
return Call(cyl_14, V.Undef, x_1668, ((V)(0D)), z_1670, ((V)(5D)), ((V)(12D)), ((V)("#3a3d44")), Call(mt_28, V.Undef, Lit(ref _sh[209], _ln[209], ((V)(10D)))));
}, 1, "", true))).Spread(InvokeC(Arr(((V)((-18D))), ((V)(0D)), ((V)(18D))), "map", ref _mc1659[123], Fn((V _arrowThis1679, int _argc1672, V x_1678, V _a1675, V _a1676, V _a1677, V[] _rest1673) => {
return Call(ball_15, V.Undef, x_1678, ((V)(44D)), ((V)(0D)), ((V)(7.4)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[210], _ln[210], ((V)(5D)))));
}, 1, "", true))).V);
} else {
if (SEqN(t_1648, 4D)) {
InvokeSpread(o_1658, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(40D)), ((V)("#a8683a")), Call(wd_29, V.Undef, Lit(ref _sh[211], _ln[211], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(20D)), ((V)(0D)), ((V)(1D))), Arr(((V)(40D)), ((V)(0D)), ((V)(0.9)))))))).Spread(InvokeC(Arr(((V)(8D)), ((V)(32D))), "map", ref _mc1659[124], Fn((V _arrowThis1687, int _argc1680, V y_1686, V _a1683, V _a1684, V _a1685, V[] _rest1681) => {
return Call(cyl_14, V.Undef, ((V)(0D)), y_1686, ((V)(0D)), ((V)((22D * 0.98))), ((V)(2D)), ((V)("#3a3d44")), Call(mt_28, V.Undef, Lit(ref _sh[212], _ln[212], ((V)(20D)))));
}, 1, "", true))).Spread(InvokeC(Arr(((V)((-12D))), ((V)(12D))), "map", ref _mc1659[125], Fn((V _arrowThis1695, int _argc1688, V x_1694, V _a1691, V _a1692, V _a1693, V[] _rest1689) => {
return Call(cyl_14, V.Undef, x_1694, ((V)(40D)), ((V)(0D)), ((V)(6D)), ((V)(10D)), ((V)("#ffd23f")), Call(pt_31, V.Undef, Lit(ref _sh[213], _ln[213], ((V)(12D)))));
}, 1, "", true))).V);
} else {
InvokeC(o_1658, "push", ref _mc1659[126], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(12D)), GOLD_44, Call(mt_28, V.Undef, Lit(ref _sh[214], _ln[214], ((V)(18D)), ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(6D)), ((V)(20D)), GOLD_44, Call(mt_28, V.Undef, Lit(ref _sh[215], _ln[215], ((V)(12D)), ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(0D)), ((V)(22D)), ((V)(8D)), GOLD_44, Call(mt_28, V.Undef, Lit(ref _sh[216], _ln[216], ((V)(20D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(39D)), ((V)(0D)), ((V)(20D)), ((V)(1D)), ((V)("#9fe8f6")), Call(em_46, V.Undef, Lit(ref _sh[217], _ln[217], ((V)(20D))))));
}
}
}
}
return o_1658;
return default;
}, 1, "", true), ref _ic1696[189]);
SetC(D_1649, "fx", Fn((V _arrowThis1704, int _argc1697, V c_1703, V _a1700, V _a1701, V _a1702, V[] _rest1698) => {
MC[] _mc1719 = _mc;
IC[] _ic1708 = _ic;
V p_1705 = default;
V k_1706 = default;
JsStrBuf f_1707 = null;
p_1705 = GetC(c_1703, "p", ref _ic1708[190]);
k_1706 = GetC(c_1703, "k", ref _ic1708[191]);
f_1707 = new JsStrBuf("");
if (SEqN(t_1648, 1D)) {
f_1707.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_1705, V.Undef, ((V)((-16D))), ((V)(18D)), ((V)(15.2))))), "q", ToStr(Call(f1_21, V.Undef, ((V)((4D * ToNum(k_1706)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((3D * ToNum(k_1706)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((8D * ToNum(k_1706)))))), " 0"))), ((V)("none")), ((V)("#b8b0a0")), ((V)(1D))));
}
if (SEqN(t_1648, 3D)) {
InvokeC(Arr(((V)((-18D))), ((V)(0D)), ((V)(18D))), "forEach", ref _mc1719[127], Fn((V _arrowThis1717, int _argc1709, V x_1715, V i_1716, V _a1713, V _a1714, V[] _rest1710) => {
V q_1718 = default;
q_1718 = Call(p_1705, V.Undef, x_1715, ((V)(50D)), ((V)(0D)));
f_1707.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q_1718)), "l", ToStr(Call(f1_21, V.Undef, ((V)((((ToNum(i_1716) - 1D) * 3D) * ToNum(k_1706)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-12D) * ToNum(k_1706))))))))), ((V)("none")), GetK(Arr(((V)("#ff6a8a")), ((V)("#ffd23f")), ((V)("#6fd06a"))), i_1716), ((V)(1.6))));
return default;
}, 2, "", true));
}
if (SEqN(t_1648, 4D)) {
InvokeC(Arr(((V)((-12D))), ((V)(12D))), "forEach", ref _mc1719[128], Fn((V _arrowThis1727, int _argc1720, V x_1726, V _a1723, V _a1724, V _a1725, V[] _rest1721) => {
Tup q_1728 = default;
q_1728 = CallT(p_1705, V.Undef, x_1726, ((V)(50D)), ((V)(0D)));
f_1707.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_1728.Get(0)) - (4D * ToNum(k_1706))))))), " ", ToStr(Call(f1_21, V.Undef, q_1728.Get(1))), "l", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1706)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-7D) * ToNum(k_1706)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1706)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((5D * ToNum(k_1706)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1706)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-6D) * ToNum(k_1706)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1706)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((8D * ToNum(k_1706))))))))), ((V)("#3f9a42")), ((V)("#1e5a2a")), ((V)(0.6))));
return default;
}, 1, "", true));
}
if (SEqN(t_1648, 5D)) {
V a_1729 = default;
V b_1730 = default;
a_1729 = Call(p_1705, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)));
b_1730 = Call(p_1705, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(0D)));
f_1707.V(InvokeC(Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis1738, int _argc1731, V i_1737, V _a1734, V _a1735, V _a1736, V[] _rest1732) => {
V e_1739 = default;
e_1739 = Call(p_1705, V.Undef, ((V)((FdLibm.Cos((ToNum(i_1737) * 1.57)) * 18D))), ((V)(40D)), ((V)((FdLibm.Sin((ToNum(i_1737) * 1.57)) * 18D))));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_25, V.Undef, a_1729)), "Q", ToStr(Call(P2_25, V.Undef, b_1730)), " ", ToStr(Call(P2_25, V.Undef, e_1739)), "\" fill=\"none\" stroke=\"#bfeefa\" stroke-width=\"", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1706)))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"4 3\" opacity=\"0.9\">", ToStr(Call(AN_54, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-14")), ((V)(0.7)))), "</path>")));
return default;
}, 1, "", true)), "join", ref _mc1719[129], ((V)(""))));
}
return Lit(ref _sh[218], _ln[218], ((V)(f_1707.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_1705, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)((-30D)))), Call(p_1705, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(30D))), Call(p_1705, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)(30D))), Call(p_1705, V.Undef, ((V)(40D)), ((V)(0D)), ((V)((-30D)))), Call(p_1705, V.Undef, ((V)(0D)), ((V)((SEqN(t_1648, 5D) ? 66D : 60D))), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1696[192]);
return D_1649;
return default;
}, 1, "", true), ref _ic259[193]);
SetC(N_42, "bPalm", Fn((V _arrowThis1747, int _argc1740, V S_1746, V _a1743, V _a1744, V _a1745, V[] _rest1741) => {
IC[] _ic1759 = _ic;
V t_1748 = default;
V D_1749 = default;
t_1748 = Call(T_48, V.Undef, S_1746);
D_1749 = Lit(ref _sh[219], _ln[219], ((V)((GeN(t_1748, 3D) ? 90D : 50D))), ((V)(50D)), ((V)(1D)));
SetC(D_1749, "build", Fn((V _arrowThis1757, int _argc1750, V P_1756, V _a1753, V _a1754, V _a1755, V[] _rest1751) => {
MC[] _mc1758 = _mc;
return InvokeC(Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((GeN(t_1748, 3D) ? 34D : 18D))), ((V)(4D)), SAND_49, Call(pt_31, V.Undef, Lit(ref _sh[221], _ln[221], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.15))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.8)))))))), "concat", ref _mc1758[130], (SEqN(t_1748, 5D) ? Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(14D)), ((V)(1D)), ((V)("#ffe08a")), Call(em_46, V.Undef, Lit(ref _sh[220], _ln[220], ((V)(16D)))))) : Arr()));
}, 1, "", true), ref _ic1759[194]);
SetC(D_1749, "fx", Fn((V _arrowThis1767, int _argc1760, V c_1766, V _a1763, V _a1764, V _a1765, V[] _rest1761) => {
MC[] _mc1807 = _mc;
IC[] _ic1774 = _ic;
V p_1768 = default;
V k_1769 = default;
JsStrBuf f_1770 = null;
V bb_1771 = default;
V defs_1772 = default;
V add_1773 = default;
p_1768 = GetC(c_1766, "p", ref _ic1774[195]);
k_1769 = GetC(c_1766, "k", ref _ic1774[196]);
f_1770 = new JsStrBuf("");
bb_1771 = Arr(Call(p_1768, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)((-30D)))), Call(p_1768, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(30D))));
defs_1772 = GLW_63;
add_1773 = Fn((V _arrowThis1782, int _argc1775, V r_1781, V _a1778, V _a1779, V _a1780, V[] _rest1776) => {
MC[] _mc1784 = _mc;
IC[] _ic1783 = _ic;
f_1770.V(GetC(r_1781, "s", ref _ic1783[197]));
bb_1771 = InvokeC(bb_1771, "concat", ref _mc1784[131], GetC(r_1781, "pts", ref _ic1783[198]));
return default;
}, 1, "", true);
if (SEqN(t_1748, 1D)) {
Call(add_1773, V.Undef, Call(palm_58, V.Undef, p_1768, k_1769, ((V)(0D)), ((V)(0D)), ((V)(62D)), ((V)(22D)), ((V)("p1")), Lit(ref _sh[222], _ln[222], ((V)(5D)), ((V)(22D)), ((V)(0D)), ((V)(3.2)), Arr(((V)("#7a9a4a")), ((V)("#8aa85a"))))));
} else {
if (SEqN(t_1748, 2D)) {
Call(add_1773, V.Undef, Call(palm_58, V.Undef, p_1768, k_1769, ((V)(0D)), ((V)(0D)), ((V)(120D)), ((V)(16D)), ((V)("p2"))));
} else {
if (SEqN(t_1748, 3D)) {
Call(add_1773, V.Undef, Call(palm_58, V.Undef, p_1768, k_1769, ((V)((-18D))), ((V)((-6D))), ((V)(112D)), ((V)((-18D))), ((V)("p3a"))));
Call(add_1773, V.Undef, Call(palm_58, V.Undef, p_1768, k_1769, ((V)(18D)), ((V)(6D)), ((V)(128D)), ((V)(18D)), ((V)("p3b"))));
} else {
if (SEqN(t_1748, 4D)) {
V a_1785 = default;
V b_1786 = default;
V cc_1787 = default;
V lt_1788 = default;
Call(add_1773, V.Undef, Call(palm_58, V.Undef, p_1768, k_1769, ((V)((-26D))), ((V)((-8D))), ((V)(108D)), ((V)((-16D))), ((V)("p4a"))));
Call(add_1773, V.Undef, Call(palm_58, V.Undef, p_1768, k_1769, ((V)(24D)), ((V)((-4D))), ((V)(126D)), ((V)(14D)), ((V)("p4b"))));
Call(add_1773, V.Undef, Call(palm_58, V.Undef, p_1768, k_1769, ((V)(0D)), ((V)(14D)), ((V)(92D)), ((V)(6D)), ((V)("p4c")), Lit(ref _sh[223], _ln[223], ((V)(2D)))));
a_1785 = Call(p_1768, V.Undef, ((V)((-42D))), ((V)(96D)), ((V)((-12D))));
b_1786 = Call(p_1768, V.Undef, ((V)(38D)), ((V)(112D)), ((V)((-2D))));
cc_1787 = Call(p_1768, V.Undef, ((V)(6D)), ((V)(86D)), ((V)(16D)));
lt_1788 = Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, a_1785)), "Q", ToStr(Call(P2_25, V.Undef, Call(p_1768, V.Undef, ((V)(0D)), ((V)(82D)), ((V)((-6D)))))), " ", ToStr(Call(P2_25, V.Undef, b_1786)), "M", ToStr(Call(P2_25, V.Undef, a_1785)), "Q", ToStr(Call(P2_25, V.Undef, Call(p_1768, V.Undef, ((V)((-18D))), ((V)(76D)), ((V)(4D))))), " ", ToStr(Call(P2_25, V.Undef, cc_1787))))), ((V)("none")), ((V)("#4a3a30")), ((V)(0.8)));
Call(rep_22, V.Undef, ((V)(8D)), Fn((V _arrowThis1796, int _argc1789, V i_1795, V _a1792, V _a1793, V _a1794, V[] _rest1790) => {
double u_1797 = 0;
Tup q_1798 = default;
u_1797 = (ToNum(Add(i_1795, ((V)(0.5)))) / 8D);
q_1798 = new Tup(Add(GetI(a_1785, 0), ((V)(((ToNum(GetI(b_1786, 0)) - ToNum(GetI(a_1785, 0))) * u_1797)))), Add(Add(GetI(a_1785, 1), ((V)(((ToNum(GetI(b_1786, 1)) - ToNum(GetI(a_1785, 1))) * u_1797)))), ((V)(((FdLibm.Sin((u_1797 * PI_43)) * 10D) * ToNum(k_1769))))));
lt_1788 = ((V)(JsStrBuf.Begin().V(lt_1788).S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, q_1798.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, Add(q_1798.Get(1), ((V)(2D))))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_1769)))))), "\" fill=\"", ToStr(GetIdx(Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#6ac8ff")), ((V)("#a6f06a"))), (ToNum(i_1795) % 4D))), "\">", ToStr(Call(AN_54, V.Undef, ((V)("opacity")), ((V)("1;0.4;1")), ((V)(1.4)), ((V)(((-ToNum(i_1795)) * 0.2))))), "</circle>")).End()));
return default;
}, 1, "", true));
f_1770.V(lt_1788);
} else {
Call(add_1773, V.Undef, Call(palm_58, V.Undef, p_1768, k_1769, ((V)(0D)), ((V)(0D)), ((V)(124D)), ((V)(14D)), ((V)("p5")), Lit(ref _sh[224], _ln[224], ((V)("#e2b14a")), Arr(((V)("#3fae7a")), ((V)("#e8c84a")), ((V)("#4fc08a"))), ((V)("#fff6c8")))));
f_1770.V(Add(Call(glowAt_64, V.Undef, Call(p_1768, V.Undef, ((V)(14D)), ((V)(124D)), ((V)(4D))), ((V)((54D * ToNum(k_1769)))), ((V)("bhG")), ((V)(0.6))), InvokeC(Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis1806, int _argc1799, V i_1805, V _a1802, V _a1803, V _a1804, V[] _rest1800) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.4 * ToNum(k_1769)))))), "\" fill=\"#fff6c8\"><animateMotion dur=\"", NumStr((3D + (ToNum(i_1805) * 0.5))), "s\" begin=\"", NumStr(((-ToNum(i_1805)) * 0.6)), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_25, V.Undef, Call(p_1768, V.Undef, ((V)(((-20D) + (ToNum(i_1805) * 8D)))), ((V)(20D)), ((V)(6D))))), "L", ToStr(Call(P2_25, V.Undef, Call(p_1768, V.Undef, ((V)(((-24D) + (ToNum(i_1805) * 9D)))), ((V)(120D)), ((V)(6D))))), "\"/>", ToStr(Call(AN_54, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)((3D + (ToNum(i_1805) * 0.5)))), ((V)(((-ToNum(i_1805)) * 0.6))))), "</circle>")));
}, 1, "", true)), "join", ref _mc1807[132], ((V)("")))));
}
}
}
}
return Lit(ref _sh[225], _ln[225], defs_1772, ((V)(f_1770.Str)), Call(bbOf_27, V.Undef, bb_1771, ((V)(6D))));
return default;
}, 1, "", true), ref _ic1759[199]);
return D_1749;
return default;
}, 1, "", true), ref _ic259[200]);
SetC(N_42, "bHammock", Fn((V _arrowThis1815, int _argc1808, V S_1814, V _a1811, V _a1812, V _a1813, V[] _rest1809) => {
IC[] _ic1867 = _ic;
V t_1816 = default;
double XP_1817 = 0;
double HP_1818 = 0;
V D_1819 = default;
t_1816 = Call(T_48, V.Undef, S_1814);
XP_1817 = 62D;
HP_1818 = 58D;
D_1819 = Lit(ref _sh[227], _ln[227], ((V)(160D)), ((V)(50D)), ((V)("nap")), Arr(Lit(ref _sh[226], _ln[226], ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)("nap")))));
SetC(D_1819, "build", Fn((V _arrowThis1827, int _argc1820, V P_1826, V _a1823, V _a1824, V _a1825, V[] _rest1821) => {
MC[] _mc1839 = _mc;
V o_1828 = default;
o_1828 = Arr();
if (SEqN(t_1816, 1D)) {
InvokeC(Arr(((V)((-XP_1817))), ((V)(XP_1817))), "forEach", ref _mc1839[134], Fn((V _arrowThis1837, int _argc1829, V x_1835, V i_1836, V _a1833, V _a1834, V[] _rest1830) => {
MC[] _mc1838 = _mc;
return PushC(o_1828, ref _mc1838[133], Call(cyl_14, V.Undef, x_1835, ((V)(0D)), ((V)(0D)), ((V)(3.4)), ((V)((HP_1818 + (Truthy(i_1836) ? 2D : (-2D))))), ((V)("#a8977c")), Call(wd_29, V.Undef, Lit(ref _sh[228], _ln[228], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(HP_1818)), ((V)(0D)), ((V)(0.75))))))));
}, 2, "", true));
} else {
if (SEqN(t_1816, 2D)) {
InvokeC(Arr(((V)((-XP_1817))), ((V)(XP_1817))), "forEach", ref _mc1839[136], Fn((V _arrowThis1847, int _argc1840, V x_1846, V _a1843, V _a1844, V _a1845, V[] _rest1841) => {
MC[] _mc1848 = _mc;
return InvokeC(o_1828, "push", ref _mc1848[135], Call(box_12, V.Undef, x_1846, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(HP_1818)), ((V)(4D)), ((V)("#3e4046")), Call(mt_28, V.Undef, Lit(ref _sh[229], _ln[229], ((V)(1D))))), Call(box_12, V.Undef, x_1846, ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(3D)), ((V)(36D)), ((V)("#3e4046")), Call(mt_28, V.Undef, Lit(ref _sh[230], _ln[230], ((V)(1D))))));
}, 1, "", true));
PushC(o_1828, ref _mc1839[137], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(((2D * XP_1817) + 6D))), ((V)(3D)), ((V)(4D)), ((V)("#3e4046")), Call(mt_28, V.Undef, Lit(ref _sh[231], _ln[231], ((V)(1D))))));
} else {
if (SEqN(t_1816, 4D)) {
InvokeC(Arr(((V)((-XP_1817))), ((V)(XP_1817))), "forEach", ref _mc1839[139], Fn((V _arrowThis1856, int _argc1849, V x_1855, V _a1852, V _a1853, V _a1854, V[] _rest1850) => {
MC[] _mc1857 = _mc;
return PushC(o_1828, ref _mc1857[138], Call(cyl_14, V.Undef, x_1855, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)(90D)), ((V)("#c49a62")), Call(wd_29, V.Undef, Lit(ref _sh[232], _ln[232], ((V)(8D))))));
}, 1, "", true));
} else {
if (SEqN(t_1816, 5D)) {
InvokeC(Arr(((V)((-XP_1817))), ((V)(XP_1817))), "forEach", ref _mc1839[141], Fn((V _arrowThis1865, int _argc1858, V x_1864, V _a1861, V _a1862, V _a1863, V[] _rest1859) => {
MC[] _mc1866 = _mc;
return InvokeC(o_1828, "push", ref _mc1866[140], Call(cyl_14, V.Undef, x_1864, ((V)(0D)), ((V)(0D)), ((V)(2.4)), ((V)((HP_1818 + 8D))), ((V)("#f4f1ea")), Call(pt_31, V.Undef, Lit(ref _sh[233], _ln[233], ((V)(8D))))), Call(ball_15, V.Undef, x_1864, ((V)((HP_1818 + 10D))), ((V)(0D)), ((V)(4D)), ((V)("#fff6c8")), Call(em_46, V.Undef, Lit(ref _sh[234], _ln[234], ((V)(4D))))));
}, 1, "", true));
}
}
}
}
return o_1828;
return default;
}, 1, "", true), ref _ic1867[201]);
SetC(D_1819, "fx", Fn((V _arrowThis1875, int _argc1868, V c_1874, V _a1871, V _a1872, V _a1873, V[] _rest1869) => {
MC[] _mc1906 = _mc;
IC[] _ic1888 = _ic;
V p_1876 = default;
V k_1877 = default;
JsStrBuf f_1878 = null;
V bb_1879 = default;
V defs_1880 = default;
double W_1881 = 0;
double sag_1882 = 0;
V cols_1883 = default;
V edge_1884 = default;
V A_1885 = default;
V Bk_1886 = default;
JsStrBuf band_1887 = null;
p_1876 = GetC(c_1874, "p", ref _ic1888[202]);
k_1877 = GetC(c_1874, "k", ref _ic1888[203]);
f_1878 = new JsStrBuf("");
bb_1879 = Arr(Call(p_1876, V.Undef, ((V)((-90D))), ((V)(0D)), ((V)((-30D)))), Call(p_1876, V.Undef, ((V)(90D)), ((V)(0D)), ((V)(30D))), Call(p_1876, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(0D))));
defs_1880 = GLW_63;
if (SEqN(t_1816, 3D)) {
InvokeC(Arr(Arr(((V)((-XP_1817))), ((V)("h3a")), ((V)((-10D)))), Arr(((V)(XP_1817)), ((V)("h3b")), ((V)(12D)))), "forEach", ref _mc1906[143], Fn((V _arrowThis1902, int _argc1889, V _a1891, V _a1892, V _a1893, V _a1894, V[] _rest1890) => {
MC[] _mc1905 = _mc;
IC[] _ic1904 = _ic;
V r_1903 = default;
V x_1897 = default;
V sd_1899 = default;
V l_1901 = default;
{ V _t1895 = ListOf(_a1891);
{ V _t1896 = GetIdx(_t1895, 0D);
x_1897 = _t1896; }
{ V _t1898 = GetIdx(_t1895, 1D);
sd_1899 = _t1898; }
{ V _t1900 = GetIdx(_t1895, 2D);
l_1901 = _t1900; }
}
r_1903 = Call(palm_58, V.Undef, p_1876, k_1877, x_1897, ((V)(0D)), ((V)(104D)), l_1901, sd_1899, Lit(ref _sh[235], _ln[235], ((V)(2D))));
f_1878.V(GetC(r_1903, "s", ref _ic1904[204]));
bb_1879 = InvokeC(bb_1879, "concat", ref _mc1905[142], GetC(r_1903, "pts", ref _ic1904[205]));
return default;
}, 1, "", true));
}
W_1881 = 16D;
sag_1882 = 24D;
cols_1883 = GetIdx(Arr(Arr(((V)("#c9b896")), ((V)("#a89878"))), Arr(((V)("#ffffff")), ((V)("#3fb0c8"))), Arr(((V)("#e8d2a0")), ((V)("#c9a870"))), Arr(((V)("#f6efe0")), ((V)("#e3946a"))), Arr(((V)("#ffffff")), ((V)("#e6f0ff")))), (ToNum(t_1816) - 1D));
edge_1884 = Fn((V _arrowThis1914, int _argc1907, V z_1913, V _a1910, V _a1911, V _a1912, V[] _rest1908) => {
return Call(rep_22, V.Undef, ((V)(13D)), FnTup((V _arrowThis1922, int _argc1915, V i_1921, V _a1918, V _a1919, V _a1920, V[] _rest1916) => {
double u_1923 = 0;
double x_1924 = 0;
u_1923 = (ToNum(i_1921) / 12D);
x_1924 = (((-XP_1817) + 6D) + (((2D * XP_1817) - 12D) * u_1923));
return new Tup(((V)(x_1924)), ((V)(((HP_1818 - 4D) - (FdLibm.Sin((u_1923 * PI_43)) * sag_1882)))), z_1913);
return default;
}, 1, "", true));
}, 1, "", true);
A_1885 = Call(edge_1884, V.Undef, ((V)(((-W_1881) / 2D))));
Bk_1886 = Call(edge_1884, V.Undef, ((V)((W_1881 / 2D))));
band_1887 = new JsStrBuf("");
Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis1932, int _argc1925, V i_1931, V _a1928, V _a1929, V _a1930, V[] _rest1926) => {
V q_1933 = default;
q_1933 = Arr(GetK(A_1885, i_1931), GetK(A_1885, Add(i_1931, ((V)(1D)))), GetK(Bk_1886, Add(i_1931, ((V)(1D)))), GetK(Bk_1886, i_1931));
band_1887.V(Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_1876, q_1933), GetIdx(cols_1883, (Truthy((((V)((ToNum(i_1931) % 2D))) is var _t1934 && !Truthy(_t1934) ? _t1934 : (SEqN(t_1816, 2D) ? V.True : V.False))) ? 1D : 0D)), Call(ink_56, V.Undef, GetI(cols_1883, 0)), ((V)(0.4))));
return default;
}, 1, "", true));
f_1878.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)((-XP_1817))), ((V)(HP_1818)), ((V)(0D))))), "L", ToStr(Call(P2_25, V.Undef, CallSpread1(p_1876, V.Undef, GetI(A_1885, 0)))), "M", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)((-XP_1817))), ((V)(HP_1818)), ((V)(0D))))), "L", ToStr(Call(P2_25, V.Undef, CallSpread1(p_1876, V.Undef, GetI(Bk_1886, 0)))), "M", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)(XP_1817)), ((V)(HP_1818)), ((V)(0D))))), "L", ToStr(Call(P2_25, V.Undef, CallSpread1(p_1876, V.Undef, GetI(A_1885, 12)))), "M", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)(XP_1817)), ((V)(HP_1818)), ((V)(0D))))), "L", ToStr(Call(P2_25, V.Undef, CallSpread1(p_1876, V.Undef, GetI(Bk_1886, 12))))))), ((V)("none")), ((V)("#8a6a48")), ((V)(1D)))).S(band_1887.Str);
if (SEqN(t_1816, 1D)) {
f_1878.V(Call(PP_51, V.Undef, InvokeC(Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis1942, int _argc1935, V i_1941, V _a1938, V _a1939, V _a1940, V[] _rest1936) => {
return ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, CallSpread1(p_1876, V.Undef, GetK(A_1885, i_1941)))), "L", ToStr(Call(P2_25, V.Undef, CallSpread1(p_1876, V.Undef, GetK(Bk_1886, Add(i_1941, ((V)(1D))))))), "M", ToStr(Call(P2_25, V.Undef, CallSpread1(p_1876, V.Undef, GetK(Bk_1886, i_1941)))), "L", ToStr(Call(P2_25, V.Undef, CallSpread1(p_1876, V.Undef, GetK(A_1885, Add(i_1941, ((V)(1D))))))))));
}, 1, "", true)), "join", ref _mc1906[144], ((V)(""))), ((V)("none")), ((V)("#6a5a44")), ((V)(0.6))));
}
if (SEqN(t_1816, 4D)) {
f_1878.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)((-XP_1817))), ((V)(90D)), ((V)(0D))))), "Q", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)(0D)), ((V)(78D)), ((V)((-24D)))))), " ", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)(XP_1817)), ((V)(90D)), ((V)(0D))))), "L", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(30D))))), "Z"))), ((V)("#fffaf1")), ((V)("#c9b896")), ((V)(1D)), ((V)(" opacity=\"0.92\""))));
Call(rep_22, V.Undef, ((V)(10D)), Fn((V _arrowThis1950, int _argc1943, V i_1949, V _a1946, V _a1947, V _a1948, V[] _rest1944) => {
double u_1951 = 0;
V q_1952 = default;
u_1951 = (ToNum(Add(i_1949, ((V)(0.5)))) / 10D);
q_1952 = Call(p_1876, V.Undef, ((V)(((-XP_1817) + ((2D * XP_1817) * u_1951)))), ((V)(((HP_1818 - 4D) - (FdLibm.Sin((u_1951 * PI_43)) * sag_1882)))), ((V)((W_1881 / 2D))));
f_1878.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q_1952)), "l0 ", ToStr(Call(f1_21, V.Undef, ((V)((8D * ToNum(k_1877))))))))), ((V)("none")), ((V)("#e3946a")), ((V)(1.2))));
return default;
}, 1, "", true));
}
if (SEqN(t_1816, 5D)) {
JsStrBuf fl_1953 = null;
Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis1961, int _argc1954, V i_1960, V _a1957, V _a1958, V _a1959, V[] _rest1955) => {
double u_1962 = 0;
Tup q_1963 = default;
u_1962 = (ToNum(Add(i_1960, ((V)(0.5)))) / 6D);
q_1963 = CallT(p_1876, V.Undef, ((V)(((-XP_1817) + ((2D * XP_1817) * u_1962)))), ((V)(((HP_1818 - 6D) - (FdLibm.Sin((u_1962 * PI_43)) * sag_1882)))), ((V)(((W_1881 / 2D) + 2D))));
f_1878.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, q_1963.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, Add(q_1963.Get(1), ((V)(3D))))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((5D * ToNum(k_1877)))))), "\" fill=\"#ffffff\" opacity=\"0.9\"/>"));
return default;
}, 1, "", true));
fl_1953 = new JsStrBuf("");
Call(rep_22, V.Undef, ((V)(12D)), Fn((V _arrowThis1971, int _argc1964, V i_1970, V _a1967, V _a1968, V _a1969, V[] _rest1965) => {
double u_1972 = 0;
Tup q_1973 = default;
u_1972 = (ToNum(Add(i_1970, ((V)(0.5)))) / 12D);
q_1973 = CallT(p_1876, V.Undef, ((V)(((-XP_1817) + ((2D * XP_1817) * u_1972)))), ((V)(((HP_1818 + 8D) - (FdLibm.Sin((u_1972 * PI_43)) * 8D)))), ((V)(0D)));
fl_1953.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, q_1973.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, q_1973.Get(1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.6 * ToNum(k_1877)))))), "\" fill=\"#fff6c8\">", ToStr(Call(AN_54, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.6)), ((V)(((-ToNum(i_1970)) * 0.13))))), "</circle>"));
return default;
}, 1, "", true));
f_1878.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)((-XP_1817))), ((V)((HP_1818 + 8D))), ((V)(0D))))), "Q", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)(0D)), ((V)(HP_1818)), ((V)(0D))))), " ", ToStr(Call(P2_25, V.Undef, Call(p_1876, V.Undef, ((V)(XP_1817)), ((V)((HP_1818 + 8D))), ((V)(0D)))))))), ((V)("none")), ((V)("#6a5a4a")), ((V)(0.6)))).S(fl_1953.Str);
}
return Lit(ref _sh[236], _ln[236], defs_1880, ((V)(f_1878.Str)), Call(bbOf_27, V.Undef, bb_1879, ((V)(4D))));
return default;
}, 1, "", true), ref _ic1867[206]);
return D_1819;
return default;
}, 1, "", true), ref _ic259[207]);
SetC(N_42, "bCabana", Fn((V _arrowThis1981, int _argc1974, V S_1980, V _a1977, V _a1978, V _a1979, V[] _rest1975) => {
IC[] _ic2020 = _ic;
V t_1982 = default;
double W_1983 = 0;
double DZ_1984 = 0;
V H_1985 = default;
V D_1986 = default;
t_1982 = Call(T_48, V.Undef, S_1980);
W_1983 = 50D;
DZ_1984 = 34D;
H_1985 = GetIdx(Arr(((V)(58D)), ((V)(54D)), ((V)(78D)), ((V)(76D)), ((V)(84D))), (ToNum(t_1982) - 1D));
D_1986 = Lit(ref _sh[239], _ln[239], ((V)(130D)), ((V)(100D)), ((V)("nap")), Arr(Lit(ref _sh[237], _ln[237], ((V)((-18D))), ((V)(4D)), ((V)((GeN(t_1982, 3D) ? 16D : 3D))), ((V)("nap"))), Lit(ref _sh[238], _ln[238], ((V)(20D)), ((V)(4D)), ((V)((GeN(t_1982, 3D) ? 16D : 3D))), ((V)("sit")))));
SetC(D_1986, "build", Fn((V _arrowThis1994, int _argc1987, V P_1993, V _a1990, V _a1991, V _a1992, V[] _rest1988) => {
MC[] _mc2010 = _mc;
V o_1995 = default;
V post_1996 = default;
o_1995 = Arr();
post_1996 = GetK(NewObj(4).Put("1", ((V)("#9a8f80"))).Put("3", ((V)("#ffffff"))).Put("4", ((V)("#8a5a2c"))).Put("5", GOLD_44).V, t_1982);
if (Truthy(post_1996)) {
InvokeC(Arr(Arr(((V)((-W_1983))), ((V)((-DZ_1984)))), Arr(((V)(W_1983)), ((V)((-DZ_1984)))), Arr(((V)((-W_1983))), ((V)(DZ_1984))), Arr(((V)(W_1983)), ((V)(DZ_1984)))), "forEach", ref _mc2010[146], Fn((V _arrowThis2008, int _argc1997, V _a1999, V _a2000, V _a2001, V _a2002, V[] _rest1998) => {
MC[] _mc2009 = _mc;
V x_2005 = default;
V z_2007 = default;
{ V _t2003 = ListOf(_a1999);
{ V _t2004 = GetIdx(_t2003, 0D);
x_2005 = _t2004; }
{ V _t2006 = GetIdx(_t2003, 1D);
z_2007 = _t2006; }
}
return PushC(o_1995, ref _mc2009[145], Call(cyl_14, V.Undef, x_2005, ((V)(0D)), z_2007, ((V)((SEqN(t_1982, 1D) ? 1.6 : 2.6))), H_1985, post_1996, (SEqN(t_1982, 5D) ? Call(mt_28, V.Undef, Lit(ref _sh[240], _ln[240], ((V)(10D)), ((V)(1D)))) : Call(wd_29, V.Undef, Lit(ref _sh[241], _ln[241], ((V)(8D)))))));
}, 1, "", true));
}
if (SEqN(t_1982, 2D)) {
InvokeC(o_1995, "push", ref _mc2010[147], Call(ball_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)("#3fb0c8")), Call(fb_47, V.Undef, Lit(ref _sh[242], _ln[242], ((V)(0.9)), ((V)(0.7)), ((V)(6D)), ((V)(22D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(1.4)), ((V)(70D)), ((V)("#2f8aa8")), Call(fb_47, V.Undef, Lit(ref _sh[243], _ln[243], ((V)(3D))))));
}
if (GeN(t_1982, 3D)) {
InvokeSpread(o_1995, "push", new ArrBuilder().Add(Call(cush_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(((2D * W_1983) - 8D))), ((V)(14D)), ((V)(((2D * DZ_1984) - 12D))), ((V)((SEqN(t_1982, 5D) ? "#f6e2b6" : "#ffffff"))), Call(fb_47, V.Undef))).Spread(InvokeC(Arr(((V)((-24D))), ((V)(0D)), ((V)(24D))), "map", ref _mc2010[148], Fn((V _arrowThis2019, int _argc2011, V x_2017, V i_2018, V _a2015, V _a2016, V[] _rest2012) => {
return Call(ball_15, V.Undef, x_2017, ((V)(18D)), ((V)((-18D))), ((V)(7D)), GetK(Arr(((V)("#3fb0c8")), ((V)("#ffd66b")), ((V)("#e3946a"))), i_2018), Call(fb_47, V.Undef, Lit(ref _sh[244], _ln[244], ((V)(1.5)), ((V)(1.1)), ((V)(0.7)), ((V)(4D)))));
}, 2, "", true))).V);
} else {
if (SEqN(t_1982, 1D)) {
PushC(o_1995, ref _mc2010[149], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(80D)), ((V)(1.2)), ((V)(56D)), ((V)("#d8d0c0")), Call(fb_47, V.Undef, Lit(ref _sh[245], _ln[245], ((V)(2D))))));
}
}
if (SEqN(t_1982, 3D)) {
PushC(o_1995, ref _mc2010[150], Call(box_12, V.Undef, ((V)(0D)), H_1985, ((V)(0D)), ((V)(((2D * W_1983) + 8D))), ((V)(4D)), ((V)(((2D * DZ_1984) + 8D))), ((V)("#ffffff")), Call(fb_47, V.Undef, Lit(ref _sh[246], _ln[246], ((V)(2D))))));
}
return o_1995;
return default;
}, 1, "", true), ref _ic2020[208]);
SetC(D_1986, "fx", Fn((V _arrowThis2028, int _argc2021, V c_2027, V _a2024, V _a2025, V _a2026, V[] _rest2022) => {
MC[] _mc2053 = _mc;
IC[] _ic2033 = _ic;
V p_2029 = default;
V k_2030 = default;
JsStrBuf f_2031 = null;
V defs_2032 = default;
p_2029 = GetC(c_2027, "p", ref _ic2033[209]);
k_2030 = GetC(c_2027, "k", ref _ic2033[210]);
f_2031 = new JsStrBuf("");
defs_2032 = GLW_63;
if (SEqN(t_1982, 1D)) {
f_2031.V(Add(Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_2029, Arr(Arr(((V)(((-W_1983) - 4D))), Add(H_1985, ((V)(2D))), ((V)(((-DZ_1984) - 4D)))), Arr(((V)((W_1983 + 4D))), Add(H_1985, ((V)(2D))), ((V)(((-DZ_1984) - 4D)))), Arr(((V)((W_1983 + 6D))), ((V)((ToNum(H_1985) - 10D))), ((V)((DZ_1984 + 8D)))), Arr(((V)(((-W_1983) - 6D))), ((V)((ToNum(H_1985) - 14D))), ((V)((DZ_1984 + 6D)))))), ((V)("#efe8d8")), ((V)("#b8ae9a")), ((V)(1D)), ((V)(" opacity=\"0.95\""))), Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, Call(p_2029, V.Undef, ((V)(((-W_1983) + 10D))), ((V)((ToNum(H_1985) - 6D))), ((V)(0D))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((10D * ToNum(k_2030)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((2D * ToNum(k_2030))))))))), ((V)("none")), ((V)("#d8a0a0")), ((V)(2D)))));
}
if (SEqN(t_1982, 2D)) {
Tup q_2034 = default;
q_2034 = CallT(p_2029, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(40D)));
f_2031.V(Add(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_2034.Get(0)) - (12D * ToNum(k_2030))))))), " ", ToStr(Call(f1_21, V.Undef, Add(q_2034.Get(1), ((V)((12D * ToNum(k_2030))))))), "Q", ToStr(Call(f1_21, V.Undef, q_2034.Get(0))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(q_2034.Get(1)) - (18D * ToNum(k_2030))))))), " ", ToStr(Call(f1_21, V.Undef, Add(q_2034.Get(0), ((V)((12D * ToNum(k_2030))))))), " ", ToStr(Call(f1_21, V.Undef, Add(q_2034.Get(1), ((V)((12D * ToNum(k_2030))))))), "Z"))), ((V)("#1e5a72")), ((V)("#123a4a")), ((V)(0.8))), InvokeC(Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis2042, int _argc2035, V i_2041, V _a2038, V _a2039, V _a2040, V[] _rest2036) => {
return Call(PP_51, V.Undef, Call(PQ_52, V.Undef, p_2029, Call(rep_22, V.Undef, ((V)(9D)), FnTup((V _arrowThis2050, int _argc2043, V j_2049, V _a2046, V _a2047, V _a2048, V[] _rest2044) => {
double a_2051 = 0;
double r_2052 = 0;
a_2051 = (((-PI_43) / 2D) + ((ToNum(j_2049) / 8D) * PI_43));
r_2052 = 56D;
return new Tup(((V)((((FdLibm.Cos(a_2051) * r_2052) * 0.3) * (ToNum(i_2041) - 2D)))), ((V)((FdLibm.Sin((a_2051 + (PI_43 / 2D))) * 50D))), ((V)((FdLibm.Cos(a_2051) * 0D))));
return default;
}, 1, "", true))), ((V)("none")), ((V)("#ffffff")), ((V)(0D)), ((V)("")));
}, 1, "", true)), "join", ref _mc2053[151], ((V)("")))));
}
if (SEqN(t_1982, 3D)) {
InvokeC(Arr(Arr(((V)((-W_1983))), ((V)((-DZ_1984)))), Arr(((V)(W_1983)), ((V)((-DZ_1984)))), Arr(((V)((-W_1983))), ((V)(DZ_1984))), Arr(((V)(W_1983)), ((V)(DZ_1984)))), "forEach", ref _mc2053[152], Fn((V _arrowThis2066, int _argc2054, V _a2056, V i_2060, V _a2058, V _a2059, V[] _rest2055) => {
V a_2067 = default;
V b_2068 = default;
V x_2063 = default;
V z_2065 = default;
{ V _t2061 = ListOf(_a2056);
{ V _t2062 = GetIdx(_t2061, 0D);
x_2063 = _t2062; }
{ V _t2064 = GetIdx(_t2061, 1D);
z_2065 = _t2064; }
}
a_2067 = Call(p_2029, V.Undef, x_2063, H_1985, z_2065);
b_2068 = Call(p_2029, V.Undef, Add(x_2063, ((V)((LtN(x_2063, 0D) ? 10D : (-10D))))), ((V)((ToNum(H_1985) * 0.45))), z_2065);
f_2031.S(string.Concat("<g>", ToStr(Call(sway_55, V.Undef, a_2067, ((V)(1.6)), ((V)(4D)), ((V)((-ToNum(i_2060)))))), ToStr(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, a_2067)), "Q", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(b_2068, 0)) - (4D * ToNum(k_2030))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(Add(GetI(a_2067, 1), GetI(b_2068, 1))) / 2D))))), " ", ToStr(Call(P2_25, V.Undef, b_2068)), "Q", ToStr(Call(f1_21, V.Undef, Add(GetI(b_2068, 0), ((V)((2D * ToNum(k_2030))))))), " ", ToStr(Call(f1_21, V.Undef, Add(GetI(b_2068, 1), ((V)((14D * ToNum(k_2030))))))), " ", ToStr(Call(P2_25, V.Undef, Call(p_2029, V.Undef, x_2063, ((V)(0D)), z_2065))), "L", ToStr(Call(f1_21, V.Undef, Add(CallT(p_2029, V.Undef, x_2063, ((V)(0D)), z_2065).Get(0), ((V)(((LtN(x_2063, 0D) ? (-3D) : 3D) * ToNum(k_2030))))))), " ", ToStr(Call(f1_21, V.Undef, CallT(p_2029, V.Undef, x_2063, ((V)(0D)), z_2065).Get(1))), "Q", ToStr(Call(P2_25, V.Undef, Call(p_2029, V.Undef, x_2063, ((V)((ToNum(H_1985) * 0.6))), z_2065))), " ", ToStr(Call(f1_21, V.Undef, Add(GetI(a_2067, 0), ((V)(((LtN(x_2063, 0D) ? (-2D) : 2D) * ToNum(k_2030))))))), " ", ToStr(Call(f1_21, V.Undef, GetI(a_2067, 1))), "Z"))), ((V)("#fffaf6")), ((V)("#d8d0c4")), ((V)(0.8)), ((V)(" opacity=\"0.95\"")))), "</g>"));
return default;
}, 2, "", true));
}
if (SEqN(t_1982, 4D)) {
f_2031.V(Call(cone_57, V.Undef, p_2029, k_2030, Lit(ref _sh[247], _ln[247], H_1985, ((V)(26D)), ((V)(76D)), ((V)(4D)), ((V)((PI_43 / 4D))), Arr(((V)("#d8b46a")), ((V)("#c9a45a"))), ((V)("#b8924a")), ((V)(0D)), ((V)(10D)))));
}
if (SEqN(t_1982, 5D)) {
V q_2069 = default;
f_2031.V(Call(cone_57, V.Undef, p_2029, k_2030, Lit(ref _sh[248], _ln[248], H_1985, ((V)(30D)), ((V)(70D)), ((V)(8D)), Arr(((V)("#f6efe0")), ((V)("#e8d6f0"))), ((V)(1D)), GOLD_44)));
q_2069 = Call(p_2029, V.Undef, ((V)(0D)), Add(H_1985, ((V)(30D))), ((V)(0D)));
f_2031.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, q_2069)), "l0 ", ToStr(Call(f1_21, V.Undef, ((V)(((-10D) * ToNum(k_2030))))))))), ((V)("none")), GOLD_44, ((V)(2D)))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, GetI(q_2069, 0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(q_2069, 1)) - (12D * ToNum(k_2030))))))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((3D * ToNum(k_2030)))))), "\" fill=\"", ToStr(GOLD_44), "\" stroke=\"#8a5d00\" stroke-width=\"0.6\"/>")).V(Call(glowAt_64, V.Undef, Call(p_2029, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(0D))), ((V)((50D * ToNum(k_2030)))), ((V)("bhG")), ((V)(0.4))));
}
return Lit(ref _sh[249], _ln[249], defs_2032, ((V)(f_2031.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_2029, V.Undef, ((V)(((-W_1983) - 16D))), ((V)(0D)), ((V)(((-DZ_1984) - 16D)))), Call(p_2029, V.Undef, ((V)((W_1983 + 16D))), ((V)(0D)), ((V)((DZ_1984 + 16D)))), Call(p_2029, V.Undef, ((V)(((-W_1983) - 16D))), ((V)(0D)), ((V)((DZ_1984 + 16D)))), Call(p_2029, V.Undef, ((V)((W_1983 + 16D))), ((V)(0D)), ((V)(((-DZ_1984) - 16D)))), Call(p_2029, V.Undef, ((V)(0D)), Add(H_1985, ((V)(44D))), ((V)(0D))), Call(p_2029, V.Undef, ((V)(((-W_1983) - 16D))), H_1985, ((V)(0D))), Call(p_2029, V.Undef, ((V)((W_1983 + 16D))), H_1985, ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic2020[211]);
return D_1986;
return default;
}, 1, "", true), ref _ic259[212]);
SetC(N_42, "bShells", Fn((V _arrowThis2077, int _argc2070, V S_2076, V _a2073, V _a2074, V _a2075, V[] _rest2071) => {
IC[] _ic2106 = _ic;
V t_2078 = default;
V D_2079 = default;
t_2078 = Call(T_48, V.Undef, S_2076);
D_2079 = Lit(ref _sh[250], _ln[250], ((V)(70D)), ((V)(50D)));
SetC(D_2079, "build", Fn((V _arrowThis2087, int _argc2080, V P_2086, V _a2083, V _a2084, V _a2085, V[] _rest2081) => {
MC[] _mc2089 = _mc;
V o_2088 = default;
o_2088 = Arr();
if (SEqN(t_2078, 1D)) {
InvokeC(o_2088, "push", ref _mc2089[153], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(22D)), ((V)("#dff2f6")), Call(cer_30, V.Undef, Lit(ref _sh[251], _ln[251], ((V)(14D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.76))))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(8D)), ((V)(3D)), ((V)("#c9cdd2")), Call(mt_28, V.Undef, Lit(ref _sh[252], _ln[252], ((V)(12D))))));
} else {
if (SEqN(t_2078, 2D)) {
InvokeC(o_2088, "push", ref _mc2089[154], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(2.4)), ((V)(70D)), ((V)("#a8977c")), Call(wd_29, V.Undef, Lit(ref _sh[253], _ln[253], ((V)(8D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(2D)), SANDD_50, Call(pt_31, V.Undef, Lit(ref _sh[254], _ln[254], ((V)(10D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(66D)), ((V)(0D)), ((V)(34D)), ((V)(3D)), ((V)(3D)), ((V)("#b8a07a")), Call(wd_29, V.Undef, Lit(ref _sh[255], _ln[255], ((V)(1D))))));
} else {
if (SEqN(t_2078, 3D)) {
InvokeSpread(o_2088, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(74D)), ((V)(4D)), ((V)(30D)), ((V)("#a8977c")), Call(wd_29, V.Undef, Lit(ref _sh[256], _ln[256], ((V)(2D)))))).Spread(InvokeC(Arr(((V)((-30D))), ((V)(30D))), "map", ref _mc2089[155], Fn((V _arrowThis2097, int _argc2090, V x_2096, V _a2093, V _a2094, V _a2095, V[] _rest2091) => {
return Call(box_12, V.Undef, x_2096, ((V)(4D)), ((V)(0D)), ((V)(6D)), ((V)(34D)), ((V)(26D)), ((V)("#a8977c")), Call(wd_29, V.Undef, Lit(ref _sh[257], _ln[257], ((V)(1D)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(66D)), ((V)(3D)), ((V)(26D)), ((V)("#b8a68a")), Call(wd_29, V.Undef, Lit(ref _sh[258], _ln[258], ((V)(1D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(74D)), ((V)(4D)), ((V)(30D)), ((V)("#a8977c")), Call(wd_29, V.Undef, Lit(ref _sh[259], _ln[259], ((V)(2D)))))).V);
} else {
if (SEqN(t_2078, 4D)) {
InvokeSpread(o_2088, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)(26D)), ((V)(36D)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[260], _ln[260], ((V)(3D)), ((V)(1.6)))))).Spread(InvokeC(Arr(((V)((-20D))), ((V)(20D))), "map", ref _mc2089[156], Fn((V _arrowThis2105, int _argc2098, V x_2104, V _a2101, V _a2102, V _a2103, V[] _rest2099) => {
return Call(box_12, V.Undef, x_2104, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(27D)), ((V)(37D)), GOLD_44, Call(mt_28, V.Undef, Lit(ref _sh[261], _ln[261], ((V)(1D)))));
}, 1, "", true))).Add(Call(prismZ_18, V.Undef, ((V)((-18D))), ((V)(18D)), Arr(Arr(((V)((-28D))), ((V)(26D))), Arr(((V)(28D)), ((V)(26D))), Arr(((V)(26D)), ((V)(38D))), Arr(((V)((-26D))), ((V)(38D)))), ((V)("#9a6a38")), Call(wd_29, V.Undef))).V);
} else {
InvokeC(o_2088, "push", ref _mc2089[157], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(6D)), ((V)("#f4efe6")), Call(cer_30, V.Undef, Lit(ref _sh[262], _ln[262], ((V)(20D)), ((V)(1D))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(18D)), ((V)("#ffd6c8")), Call(cer_30, V.Undef, Lit(ref _sh[263], _ln[263], ((V)(1.3)), ((V)(6D)), ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(10D)), ((V)(30D)), ((V)(0D)), ((V)(9D)), ((V)(22D)), ((V)("#ffe6dc")), Call(cer_30, V.Undef, Lit(ref _sh[264], _ln[264], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.1)))), ((V)(1D))))));
}
}
}
}
return o_2088;
return default;
}, 1, "", true), ref _ic2106[213]);
SetC(D_2079, "fx", Fn((V _arrowThis2114, int _argc2107, V c_2113, V _a2110, V _a2111, V _a2112, V[] _rest2108) => {
MC[] _mc2176 = _mc;
IC[] _ic2121 = _ic;
V p_2115 = default;
V k_2116 = default;
JsStrBuf f_2117 = null;
V defs_2118 = default;
V SH_2119 = default;
V sh_2120 = default;
p_2115 = GetC(c_2113, "p", ref _ic2121[214]);
k_2116 = GetC(c_2113, "k", ref _ic2121[215]);
f_2117 = new JsStrBuf("");
defs_2118 = GLW_63;
SH_2119 = GetC(BE_10, "SHELLK", ref _ic2121[216]);
sh_2120 = Fn((V _arrowThis2131, int _argc2122, V q_2128, V i_2129, V s_2130, V _a2127, V[] _rest2123) => {
V a_2132 = default;
V b_2133 = default;
{ V _t2134 = GetIdx(SH_2119, (ToNum(i_2129) % ToNum(GetLen(SH_2119))));
{ V _t2135 = ListOf(_t2134);
{ V _t2136 = GetIdx(_t2135, 0D);
a_2132 = _t2136; }
{ V _t2137 = GetIdx(_t2135, 1D);
b_2133 = _t2137; }
} }
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_2128)), ") scale(", ToStr(Call(n4_24, V.Undef, ((V)((ToNum(k_2116) * ToNum((s_2130 is var _t2138 && Truthy(_t2138) ? _t2138 : ((V)(1D))))))))), ")\"><path d=\"M-4 1.4C-4-3 4-3 4 1.4Q0 3-4 1.4Z\" fill=\"", ToStr(a_2132), "\" stroke=\"", ToStr(b_2133), "\" stroke-width=\"0.6\"/><path d=\"M0 2V-2M-2 2L-1-2M2 2L1-2\" stroke=\"", ToStr(b_2133), "\" stroke-width=\"0.4\"/></g>")));
return default;
}, 3, "", true);
if (SEqN(t_2078, 1D)) {
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis2146, int _argc2139, V i_2145, V _a2142, V _a2143, V _a2144, V[] _rest2140) => {
return ((V)(f_2117.V(Call(sh_2120, V.Undef, Call(p_2115, V.Undef, ((V)(((-4D) + ((ToNum(i_2145) % 3D) * 4D)))), ((V)((4D + (ToNum(i_2145) * 3D)))), ((V)(9D))), i_2145, ((V)(0.8)))).Str));
}, 1, "", true));
}
if (SEqN(t_2078, 2D)) {
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis2154, int _argc2147, V i_2153, V _a2150, V _a2151, V _a2152, V[] _rest2148) => {
double x_2155 = 0;
V a_2156 = default;
V b_2157 = default;
x_2155 = ((-15D) + (ToNum(i_2153) * 7.5));
a_2156 = Call(p_2115, V.Undef, ((V)(x_2155)), ((V)(66D)), ((V)(0D)));
b_2157 = Call(p_2115, V.Undef, ((V)(x_2155)), ((V)((36D + ((ToNum(i_2153) % 2D) * 8D)))), ((V)(0D)));
f_2117.S(string.Concat("<g>", ToStr(Call(sway_55, V.Undef, a_2156, ((V)(6D)), ((V)((2.2 + (ToNum(i_2153) * 0.2)))), ((V)(((-ToNum(i_2153)) * 0.3))))), ToStr(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, a_2156)), "L", ToStr(Call(P2_25, V.Undef, b_2157))))), ((V)("none")), ((V)("#e8dcc0")), ((V)(0.6)))), ToStr(Call(sh_2120, V.Undef, b_2157, i_2153)), ToStr(Call(sh_2120, V.Undef, Arr(GetI(b_2157, 0), ((V)((ToNum(GetI(b_2157, 1)) - (9D * ToNum(k_2116)))))), Add(i_2153, ((V)(2D))), ((V)(0.8)))), "</g>"));
return default;
}, 1, "", true));
}
if (SEqN(t_2078, 3D)) {
InvokeC(Arr(Arr(((V)(22D))), Arr(((V)(41D)))), "forEach", ref _mc2176[158], Fn((V _arrowThis2167, int _argc2158, V _a2160, V _a2161, V _a2162, V _a2163, V[] _rest2159) => {
V y_2166 = default;
{ V _t2164 = ListOf(_a2160);
{ V _t2165 = GetIdx(_t2164, 0D);
y_2166 = _t2165; }
}
return Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis2175, int _argc2168, V i_2174, V _a2171, V _a2172, V _a2173, V[] _rest2169) => {
return ((V)(f_2117.V(Call(sh_2120, V.Undef, Call(p_2115, V.Undef, ((V)(((-24D) + (ToNum(i_2174) * 12D)))), Add(y_2166, ((V)(1D))), ((V)(4D))), Add(i_2174, y_2166), ((V)(1.2)))).Str));
}, 1, "", true));
}, 1, "", true));
}
if (SEqN(t_2078, 4D)) {
Call(rep_22, V.Undef, ((V)(7D)), Fn((V _arrowThis2184, int _argc2177, V i_2183, V _a2180, V _a2181, V _a2182, V[] _rest2178) => {
return ((V)(f_2117.V(Call(sh_2120, V.Undef, Call(p_2115, V.Undef, ((V)(((-18D) + (ToNum(i_2183) * 6D)))), ((V)((34D + ((ToNum(i_2183) % 2D) * 2D)))), ((V)(12D))), i_2183, ((V)(1.1)))).Str));
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis2192, int _argc2185, V i_2191, V _a2188, V _a2189, V _a2190, V[] _rest2186) => {
Tup q_2193 = default;
q_2193 = CallT(p_2115, V.Undef, ((V)(((-12D) + (ToNum(i_2191) * 8D)))), ((V)(33D)), ((V)(14D)));
f_2117.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, q_2193.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, q_2193.Get(1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((2.4 * ToNum(k_2116)))))), "\" fill=\"#fffaf6\" stroke=\"#d8d0c8\" stroke-width=\"0.5\"/>"));
return default;
}, 1, "", true));
f_2117.V(Call(glowAt_64, V.Undef, Call(p_2115, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(10D))), ((V)((20D * ToNum(k_2116)))), ((V)("bhG")), ((V)(0.6))));
}
if (SEqN(t_2078, 5D)) {
V q_2194 = default;
q_2194 = Call(p_2115, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(16D)));
f_2117.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, GetI(q_2194, 0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, GetI(q_2194, 1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((5D * ToNum(k_2116)))))), "\" fill=\"#fffaf6\" stroke=\"#e8d8d0\" stroke-width=\"0.6\"/>")).V(Call(glowAt_64, V.Undef, q_2194, ((V)((30D * ToNum(k_2116)))), ((V)("bhG")), ((V)(0.9))));
}
return Lit(ref _sh[265], _ln[265], defs_2118, ((V)(f_2117.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_2115, V.Undef, ((V)((-44D))), ((V)(0D)), ((V)((-30D)))), Call(p_2115, V.Undef, ((V)(44D)), ((V)(0D)), ((V)(30D))), Call(p_2115, V.Undef, ((V)((-44D))), ((V)(0D)), ((V)(30D))), Call(p_2115, V.Undef, ((V)(44D)), ((V)(0D)), ((V)((-30D)))), Call(p_2115, V.Undef, ((V)(0D)), ((V)((SEqN(t_2078, 2D) ? 76D : 60D))), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic2106[217]);
return D_2079;
return default;
}, 1, "", true), ref _ic259[218]);
SetC(N_42, "bToys", Fn((V _arrowThis2202, int _argc2195, V S_2201, V _a2198, V _a2199, V _a2200, V[] _rest2196) => {
IC[] _ic2228 = _ic;
V t_2203 = default;
V D_2204 = default;
t_2203 = Call(T_48, V.Undef, S_2201);
D_2204 = Lit(ref _sh[267], _ln[267], ((V)(80D)), ((V)(60D)), ((V)("dig")), Lit(ref _sh[266], _ln[266], ((V)(0D)), ((V)(40D))));
SetC(D_2204, "build", Fn((V _arrowThis2212, int _argc2205, V P_2211, V _a2208, V _a2209, V _a2210, V[] _rest2206) => {
MC[] _mc2215 = _mc;
V o_2213 = default;
V bc_2214 = default;
o_2213 = Arr();
bc_2214 = GetIdx(Arr(((V)("#d8a090")), ((V)("#ff6a5a")), ((V)("#4fb0f0")), ((V)("#ffd23f")), GOLD_44), (ToNum(t_2203) - 1D));
if (!SEqN(t_2203, 3D)) {
InvokeC(o_2213, "push", ref _mc2215[159], Call(cyl_14, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(16D)), bc_2214, Call((SEqN(t_2203, 5D) ? mt_28 : pt_31), V.Undef, Lit(ref _sh[268], _ln[268], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D)))), ((V)((SEqN(t_2203, 5D) ? 1D : 0D)))))), Call(cyl_14, V.Undef, ((V)((-14D))), ((V)(15D)), ((V)(0D)), ((V)(9D)), ((V)(0.6)), SAND_49, Call(pt_31, V.Undef, Lit(ref _sh[269], _ln[269], ((V)(14D))))));
}
if (SEqN(t_2203, 2D)) {
InvokeC(o_2213, "push", ref _mc2215[160], Call(cyl_14, V.Undef, ((V)(16D)), ((V)(0D)), ((V)(10D)), ((V)(7D)), ((V)(5D)), ((V)("#a6e870")), Call(pt_31, V.Undef, Lit(ref _sh[270], _ln[270], ((V)(10D))))), Call(cyl_14, V.Undef, ((V)(24D)), ((V)(0D)), ((V)((-6D))), ((V)(6D)), ((V)(6D)), ((V)("#ffb3c8")), Call(pt_31, V.Undef, Lit(ref _sh[271], _ln[271], ((V)(5D))))));
}
if (SEqN(t_2203, 3D)) {
PushC(o_2213, ref _mc2215[161], Call(ball_15, V.Undef, ((V)((-10D))), ((V)(12D)), ((V)(4D)), ((V)(12D)), ((V)("#ffffff")), Call(cer_30, V.Undef, Lit(ref _sh[272], _ln[272], ((V)(6D)), ((V)(1D))))));
}
if (SEqN(t_2203, 4D)) {
InvokeSpread(o_2213, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(20D)), ((V)(6D)), ((V)(0D)), ((V)(36D)), ((V)(10D)), ((V)(22D)), ((V)("#e2554a")), Call(pt_31, V.Undef, Lit(ref _sh[273], _ln[273], ((V)(2D)))))).Spread(InvokeC(Arr(Arr(((V)(6D)), ((V)(12D))), Arr(((V)(34D)), ((V)(12D))), Arr(((V)(6D)), ((V)((-12D)))), Arr(((V)(34D)), ((V)((-12D))))), "map", ref _mc2215[162], Fn((V _arrowThis2227, int _argc2216, V _a2218, V _a2219, V _a2220, V _a2221, V[] _rest2217) => {
V x_2224 = default;
V z_2226 = default;
{ V _t2222 = ListOf(_a2218);
{ V _t2223 = GetIdx(_t2222, 0D);
x_2224 = _t2223; }
{ V _t2225 = GetIdx(_t2222, 1D);
z_2226 = _t2225; }
}
return Call(cyl_14, V.Undef, x_2224, ((V)(0D)), z_2226, ((V)(5D)), ((V)(3D)), ((V)("#2c2d31")), Call(mt_28, V.Undef, Lit(ref _sh[274], _ln[274], ((V)(10D)))));
}, 1, "", true))).Add(Call(arcW_17, V.Undef, ((V)((-16D))), ((V)(0D)), ((V)(16D)), ((V)(14D)), ((V)(12D)), ((V)(6D)), ((V)(6D)), ((V)(0D)), ((V)((2D * PI_43))), ((V)("#ff8ac0")), Call(cer_30, V.Undef, Lit(ref _sh[275], _ln[275], ((V)(18D)), ((V)(1D)))))).V);
}
if (SEqN(t_2203, 5D)) {
InvokeC(o_2213, "push", ref _mc2215[163], Call(box_12, V.Undef, ((V)(16D)), ((V)(0D)), ((V)(10D)), ((V)(34D)), ((V)(1D)), ((V)(24D)), ((V)("#f2e2b6")), Call(fb_47, V.Undef, Lit(ref _sh[276], _ln[276], ((V)(1D))))), Call(box_12, V.Undef, ((V)((-2D))), ((V)(0D)), ((V)((-14D))), ((V)(20D)), ((V)(12D)), ((V)(14D)), ((V)("#8a5a2c")), Call(wd_29, V.Undef, Lit(ref _sh[277], _ln[277], ((V)(2D))))), Call(box_12, V.Undef, ((V)((-2D))), ((V)(12D)), ((V)((-14D))), ((V)(21D)), ((V)(3D)), ((V)(15D)), GOLD_44, Call(mt_28, V.Undef, Lit(ref _sh[278], _ln[278], ((V)(1D))))));
}
return o_2213;
return default;
}, 1, "", true), ref _ic2228[219]);
SetC(D_2204, "fx", Fn((V _arrowThis2236, int _argc2229, V c_2235, V _a2232, V _a2233, V _a2234, V[] _rest2230) => {
MC[] _mc2267 = _mc;
IC[] _ic2242 = _ic;
V p_2237 = default;
V k_2238 = default;
JsStrBuf f_2239 = null;
V defs_2240 = default;
V spade_2241 = default;
p_2237 = GetC(c_2235, "p", ref _ic2242[220]);
k_2238 = GetC(c_2235, "k", ref _ic2242[221]);
f_2239 = JsStrBuf.Local("");
defs_2240 = GLW_63;
spade_2241 = Fn((V _arrowThis2251, int _argc2243, V @base_2249, V col_2250, V _a2247, V _a2248, V[] _rest2244) => {
V a_2252 = default;
V b_2253 = default;
a_2252 = CallSpread1(p_2237, V.Undef, @base_2249);
b_2253 = Call(p_2237, V.Undef, Add(GetI(@base_2249, 0), ((V)(4D))), Add(GetI(@base_2249, 1), ((V)(26D))), GetI(@base_2249, 2));
return Add(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, a_2252)), "L", ToStr(Call(P2_25, V.Undef, b_2253))))), ((V)("none")), ((V)("#8a6a48")), ((V)(1.6))), Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(a_2252, 0)) - (4D * ToNum(k_2238))))))), " ", ToStr(Call(f1_21, V.Undef, GetI(a_2252, 1))), "l", ToStr(Call(f1_21, V.Undef, ((V)((4D * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((6D * ToNum(k_2238)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((4D * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-6D) * ToNum(k_2238)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-1D) * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-5D) * ToNum(k_2238)))))), "h", ToStr(Call(f1_21, V.Undef, ((V)(((-6D) * ToNum(k_2238)))))), "Z"))), col_2250, Call(ink_56, V.Undef, col_2250), ((V)(0.6))));
return default;
}, 2, "", true);
if ((SEqN(t_2203, 1D) || SEqN(t_2203, 2D))) {
f_2239.V(Call(spade_2241, V.Undef, Arr(((V)(10D)), ((V)(0D)), ((V)(14D))), ((V)((SEqN(t_2203, 1D) ? "#9aa1a6" : "#3fb0c8")))));
}
if (SEqN(t_2203, 3D)) {
V q_2254 = default;
V a_2255 = default;
V kt_2256 = default;
q_2254 = Call(p_2237, V.Undef, ((V)((-10D))), ((V)(12D)), ((V)(4D)));
f_2239.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_25, V.Undef, q_2254)), ") scale(", ToStr(Call(n4_24, V.Undef, k_2238)), ")\"><path d=\"M-12 0A12 12 0 0 1 12 0\" fill=\"none\" stroke=\"#e2554a\" stroke-width=\"5\" opacity=\"0.85\" transform=\"rotate(-20)\"/><path d=\"M-10 -6A12 12 0 0 1 10 -6\" fill=\"none\" stroke=\"#ffd23f\" stroke-width=\"3\" opacity=\"0.85\"/></g>"));
a_2255 = Call(p_2237, V.Undef, ((V)(20D)), ((V)(2D)), ((V)(10D)));
kt_2256 = Call(p_2237, V.Undef, ((V)(34D)), ((V)(84D)), ((V)((-6D))));
f_2239.V(Call(PP_51, V.Undef, ((V)(string.Concat("M", ToStr(Call(P2_25, V.Undef, a_2255)), "Q", ToStr(Call(P2_25, V.Undef, Call(p_2237, V.Undef, ((V)(40D)), ((V)(40D)), ((V)(0D))))), " ", ToStr(Call(P2_25, V.Undef, kt_2256))))), ((V)("none")), ((V)("#ffffff")), ((V)(0.6)))).S(string.Concat("<g>", ToStr(Call(AT_53, V.Undef, ((V)("translate")), ((V)("0 0;3 -4;0 0")), ((V)(3D)))), "<path d=\"M", ToStr(Call(f1_21, V.Undef, GetI(kt_2256, 0))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(kt_2256, 1)) - (14D * ToNum(k_2238))))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((9D * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((10D * ToNum(k_2238)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-9D) * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((10D * ToNum(k_2238)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-9D) * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-10D) * ToNum(k_2238)))))), "Z\" fill=\"#ff6a8a\" stroke=\"#8a2a40\" stroke-width=\"0.8\"/><path d=\"M", ToStr(Call(f1_21, V.Undef, GetI(kt_2256, 0))), " ", ToStr(Call(f1_21, V.Undef, Add(GetI(kt_2256, 1), ((V)((6D * ToNum(k_2238))))))), "q", ToStr(Call(f1_21, V.Undef, ((V)(((-4D) * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((6D * ToNum(k_2238)))))), " 0 ", ToStr(Call(f1_21, V.Undef, ((V)((12D * ToNum(k_2238)))))), "\" fill=\"none\" stroke=\"#ffd23f\" stroke-width=\"1.4\"/></g>"));
}
if (SEqN(t_2203, 4D)) {
V pts_2257 = default;
Tup h_2258 = default;
pts_2257 = InvokeC(Call(curve_34, V.Undef, Arr(((V)((-28D))), ((V)(6D)), ((V)(16D))), Arr(((V)((-36D))), ((V)(26D)), ((V)(16D))), Arr(((V)((-26D))), ((V)(36D)), ((V)(16D))), ((V)(6D))), "map", ref _mc2267[164], Fn((V _arrowThis2266, int _argc2259, V q_2265, V _a2262, V _a2263, V _a2264, V[] _rest2260) => {
return CallSpread1(p_2237, V.Undef, q_2265);
}, 1, "", true));
f_2239.V(Call(tube_33, V.Undef, pts_2257, ((V)(4D)), k_2238, ((V)("#ff8ac0")), ((V)("#ffd0e6")), ((V)("#a8406a"))));
h_2258 = CallT(p_2237, V.Undef, ((V)((-26D))), ((V)(38D)), ((V)(16D)));
f_2239.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, h_2258.Get(0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, h_2258.Get(1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((4.6 * ToNum(k_2238)))))), "\" fill=\"#ff8ac0\" stroke=\"#a8406a\" stroke-width=\"0.6\"/><path d=\"M", ToStr(Call(f1_21, V.Undef, Add(h_2258.Get(0), ((V)((3D * ToNum(k_2238))))))), " ", ToStr(Call(f1_21, V.Undef, h_2258.Get(1))), "l", ToStr(Call(f1_21, V.Undef, ((V)((5D * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((3D * ToNum(k_2238)))))), "l", ToStr(Call(f1_21, V.Undef, ((V)(((-5D) * ToNum(k_2238)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((1D * ToNum(k_2238)))))), "Z\" fill=\"#2c2d31\"/>"));
}
if (SEqN(t_2203, 5D)) {
f_2239.S(string.Concat("<g transform=\"", ToStr(Call(planeH_26, V.Undef, p_2237, ((V)(1.2)), ((V)(16D)), ((V)(10D)))), "\"><path d=\"M-12 -6L4 2L10 -4\" stroke=\"#c4651f\" stroke-width=\"1.2\" fill=\"none\" stroke-dasharray=\"2 2\"/><path d=\"M8 -6l4 4m0 -4l-4 4\" stroke=\"#e2554a\" stroke-width=\"1.6\"/></g>")).V(Call(spade_2241, V.Undef, Arr(((V)(30D)), ((V)(0D)), ((V)((-8D)))), GOLD_44)).V(Call(glowAt_64, V.Undef, Call(p_2237, V.Undef, ((V)((-2D))), ((V)(14D)), ((V)((-14D)))), ((V)((22D * ToNum(k_2238)))), ((V)("bhG")), ((V)(0.7))));
}
return Lit(ref _sh[279], _ln[279], defs_2240, ((V)(f_2239.Str)), Call(bbOf_27, V.Undef, Arr(Call(p_2237, V.Undef, ((V)((-46D))), ((V)(0D)), ((V)((-34D)))), Call(p_2237, V.Undef, ((V)(46D)), ((V)(0D)), ((V)(34D))), Call(p_2237, V.Undef, ((V)((-46D))), ((V)(0D)), ((V)(34D))), Call(p_2237, V.Undef, ((V)(46D)), ((V)(0D)), ((V)((-34D)))), Call(p_2237, V.Undef, ((V)(0D)), ((V)((SEqN(t_2203, 3D) ? 100D : 50D))), ((V)(0D))), Call(p_2237, V.Undef, ((V)(40D)), ((V)(90D)), ((V)((-6D))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic2228[222]);
return D_2204;
return default;
}, 1, "", true), ref _ic259[223]);
TN_67 = Arr(((V)("Tier 1: Starter / Fixer-Upper")), ((V)("Tier 2: Cozy Budget")), ((V)("Tier 3: Modern Stylish")), ((V)("Tier 4: Designer Luxury")), ((V)("Tier 5: Ultimate / Mythic")));
RAR_68 = Arr(((V)("Common")), ((V)("Uncommon")), ((V)("Rare")), ((V)("Epic")), ((V)("Legendary")));
BASE_69 = Arr(((V)(320D)), ((V)(1400D)), ((V)(4800D)), ((V)(14000D)), ((V)(42000D)));
TAG_70 = Lit(ref _sh[280], _ln[280], Arr(((V)("Sunbathe")), ((V)("Tap with a friend selected: they lie down and soak up the sun.")), ((V)("Restores energy"))), Arr(((V)("Nap")), ((V)("Tap with a friend selected: they curl up for a nap in the shade.")), ((V)("Restores energy"))), Arr(((V)("Build")), ((V)("A friend builds and pats the sandcastle into shape.")), ((V)("Restores fun"))), Arr(((V)("Surf")), ((V)("A friend grabs a board and rides the waves out at sea.")), ((V)("Restores fun and gets them clean"))), Arr(((V)("Treats")), ((V)("A friend gets a treat and eats it right there.")), ((V)("Restores hunger"))), Arr(((V)("Roast")), ((V)("Up to 3 friends sit round the fire and roast marshmallows.")), ((V)("Restores hunger and fun"))), Arr(((V)("Splash")), ((V)("2 friends splash about with the crabs.")), ((V)("Restores fun"))), Arr(((V)("Ride")), ((V)("Floats out at sea. A friend climbs on and bobs on the waves.")), ((V)("Restores fun"))), Arr(((V)("Sit")), ((V)("A friend climbs up and keeps watch over the sea.")), ((V)("Restores energy"))), Arr(((V)("Dig")), ((V)("A friend digs in the sand with it.")), ((V)("Restores fun"))), Arr(((V)("Match \u00b7 2 friends")), ((V)("Tap to start a beach volleyball match. Needs 2 friends at the Beach.")), ((V)("Free friends come and play"))), Arr(((V)("Decor")), ((V)("Makes the Beach look lovely."))), Arr(((V)("Shells")), ((V)("Shows off the shells your squad finds on the sand. Tap it to count them."))));
SLOTS_71 = Arr(Arr(((V)("Beach Sand")), ((V)("Floor")), ((V)("s:ground")), ((V)(1.2)), Arr(((V)("Pebbly Grey Sand with Seaweed & a Soda Can")), ((V)("Raked Golden Sand")), ((V)("Fine White Sand with Shell Flecks")), ((V)("Pink Coral Sand with Sea Glass")), ((V)("Glittering Starlight Sand"))), Lit(ref _sh[281], _ln[281], ((V)("ground")), Arr(((V)("Sand")), ((V)("Covers the whole Beach."))))), Arr(((V)("Pier & Boardwalk")), ((V)("Walls")), ((V)("s:fence")), ((V)(1.3)), Arr(((V)("Rickety Driftwood Pier with Missing Boards")), ((V)("Sun-Bleached Boardwalk with Rope Railing")), ((V)("Painted White Pier with Lamp Posts")), ((V)("Teak Yacht Dock with Brass Cleats & Flags")), ((V)("Royal Marble Jetty with Golden Lanterns"))), Lit(ref _sh[282], _ln[282], ((V)("fence")), Arr(((V)("Pier")), ((V)("Rebuilds the pier. Friends fish from its end."))))), Arr(((V)("Beach Lights")), ((V)("Ceiling")), ((V)("s:ylight")), ((V)(1D)), Arr(((V)("Flashlight Taped to a Driftwood Post")), ((V)("Solar Path Lights Along the Dunes")), ((V)("Tiki Torches on the Dune Fence")), ((V)("Paper Lantern Strings over the Sand")), ((V)("Glowing Bioluminescent Shoreline"))), Lit(ref _sh[283], _ln[283], ((V)("ylight")), Arr(((V)("Lights")), ((V)("Lights up the Beach. Glows when the Bedroom lights are off."))))), Arr(((V)("Sun Lounger")), ((V)("Furniture")), ((V)("bLounger")), ((V)(1D)), Arr(((V)("Sagging Lawn Lounger with Torn Webbing")), ((V)("Striped Canvas Deck Lounger")), ((V)("Teak Sun Lounger with Navy Cushion")), ((V)("Double Daybed Lounger with Fringed Canopy")), ((V)("Floating Pearl-Shell Lounger"))), Lit(ref _sh[284], _ln[284], ((V)("sun")))), Arr(((V)("Beach Umbrella")), ((V)("Furniture")), ((V)("bUmbrella")), ((V)(0.9)), Arr(((V)("Faded Patched Umbrella Stuck in the Sand")), ((V)("Rainbow Striped Beach Umbrella")), ((V)("Fringed Tiki Straw Parasol")), ((V)("Scalloped Cabana Umbrella with Tassels")), ((V)("Giant Seashell Parasol with Pearl Lamp"))), Lit(ref _sh[285], _ln[285], ((V)("nap")))), Arr(((V)("Beach Towel")), ((V)("Floor")), ((V)("bTowel")), ((V)(0.7)), Arr(((V)("Threadbare Old Bath Towel")), ((V)("Striped Beach Towel & Flip-Flops")), ((V)("Round Mandala Beach Blanket")), ((V)("Plush Padded Sunbed Mat with Pillows")), ((V)("Golden Silk Royal Sun Mat"))), Lit(ref _sh[286], _ln[286], ((V)("sun")))), Arr(((V)("Sandcastle")), ((V)("Furniture")), ((V)("bCastle")), ((V)(0.9)), Arr(((V)("Lumpy Bucket-Mould Sand Pile")), ((V)("Classic Sandcastle with Paper Flag")), ((V)("Three-Tower Castle with a Moat")), ((V)("Grand Sand Palace with Shell Mosaics")), ((V)("Crystal Sand Citadel with Glowing Windows"))), Lit(ref _sh[287], _ln[287], ((V)("build")))), Arr(((V)("Surf Spot")), ((V)("Furniture")), ((V)("bSurf")), ((V)(1.1)), Arr(((V)("Cracked Foam Bodyboard on a Post")), ((V)("Retro Longboard on a Wooden Rack")), ((V)("Twin Surfboard Rack with Wetsuit")), ((V)("Thatched Surf Rack with Hibiscus Boards")), ((V)("Hover Surfboard Dock with Wave Glow"))), Lit(ref _sh[288], _ln[288], ((V)("surf")))), Arr(((V)("Beach Games")), ((V)("Furniture")), ((V)("bVolley")), ((V)(1.1)), Arr(((V)("Sagging Rope Net Between Two Sticks")), ((V)("Volleyball Net with Painted Court Lines")), ((V)("Pro Volleyball Court with Flags")), ((V)("Volleyball Arena with Scoreboard")), ((V)("Starlight Volleyball Court with Glow Ball"))), Lit(ref _sh[289], _ln[289], ((V)("game")), ((V)(1D)))), Arr(((V)("Snack Shack")), ((V)("Furniture")), ((V)("bShack")), ((V)(1.3)), Arr(((V)("Crate Lemonade Stand with a Hand-Drawn Sign")), ((V)("Ice Cream Cart with Striped Umbrella")), ((V)("Thatched Smoothie Hut")), ((V)("Surfside Snack Bar with Neon Cone")), ((V)("Golden Ice Cream Palace Kiosk"))), Lit(ref _sh[290], _ln[290], ((V)("treat")))), Arr(((V)("Bonfire")), ((V)("Furniture")), ((V)("bFire")), ((V)(1.2)), Arr(((V)("Driftwood Twig Campfire in a Sand Pit")), ((V)("Stone Ring Bonfire with Log Seats")), ((V)("Iron Fire Bowl with Marshmallow Sticks")), ((V)("Sunken Fire Pit Lounge with Cushions")), ((V)("Blue Flame Crystal Bonfire"))), Lit(ref _sh[291], _ln[291], ((V)("roast")), ((V)("Fire crackling")))), Arr(((V)("Tide Pool")), ((V)("Furniture")), ((V)("bTide")), ((V)(1D)), Arr(((V)("Muddy Puddle with One Shy Crab")), ((V)("Rock Pool with Starfish & Crabs")), ((V)("Mossy Tide Pool with Anemones")), ((V)("Coral Grotto Pool with Little Fish")), ((V)("Glowing Moon Tide Pool"))), Lit(ref _sh[292], _ln[292], ((V)("splash")), ((V)("Crabs scuttling")))), Arr(((V)("Float & Boat")), ((V)("Furniture")), ((V)("bFloat")), ((V)(1.2)), Arr(((V)("Patched Inner Tube")), ((V)("Rubber Duck Pool Float")), ((V)("Wooden Rowboat")), ((V)("Swan Pedal Boat")), ((V)("Golden Royal Barge"))), Lit(ref _sh[293], _ln[293], ((V)("ride")), ((V)(1D)))), Arr(((V)("Lifeguard Tower")), ((V)("Furniture")), ((V)("bTower")), ((V)(1.1)), Arr(((V)("Upturned Crate Lookout")), ((V)("Wooden Lifeguard Chair with Umbrella")), ((V)("Classic Red Lifeguard Tower")), ((V)("Lifeguard Hut with Flag & Life Ring")), ((V)("Lighthouse Lookout Tower"))), Lit(ref _sh[294], _ln[294], ((V)("sit")))), Arr(((V)("Cooler & Drinks")), ((V)("Furniture")), ((V)("bCooler")), ((V)(0.8)), Arr(((V)("Dented Foam Cooler")), ((V)("Retro Red Picnic Cooler")), ((V)("Rolling Drinks Cart with Coconuts")), ((V)("Tiki Barrel with Pineapple Cups")), ((V)("Golden Fountain Drinks Cooler"))), Lit(ref _sh[295], _ln[295], ((V)("treat")))), Arr(((V)("Palm Tree")), ((V)("Furniture")), ((V)("bPalm")), ((V)(1D)), Arr(((V)("Scraggly Leaning Palm Sapling")), ((V)("Coconut Palm")), ((V)("Twin Palms with Coconuts")), ((V)("Palm Trio with String Lights")), ((V)("Golden Glow Palm"))), Lit(ref _sh[296], _ln[296], ((V)("deco")), ((V)("Swaying in the breeze")))), Arr(((V)("Hammock")), ((V)("Furniture")), ((V)("bHammock")), ((V)(1D)), Arr(((V)("Fishing Net Hammock on Driftwood Posts")), ((V)("Striped Canvas Hammock on a Stand")), ((V)("Rope Hammock Between Two Palms")), ((V)("Macram\u00e9 Hammock with Shade Sail")), ((V)("Cloud Hammock with Fairy Lights"))), Lit(ref _sh[297], _ln[297], ((V)("nap")))), Arr(((V)("Beach Cabana")), ((V)("Furniture")), ((V)("bCabana")), ((V)(1.2)), Arr(((V)("Bedsheet Tent on Broomsticks")), ((V)("Striped Pop-Up Beach Tent")), ((V)("White Curtain Cabana")), ((V)("Thatched Tiki Cabana with Daybed")), ((V)("Royal Silk Pavilion with Gold Finial"))), Lit(ref _sh[298], _ln[298], ((V)("nap")))), Arr(((V)("Shell Collection")), ((V)("Furniture")), ((V)("bShells")), ((V)(0.7)), Arr(((V)("Jam Jar of Broken Shells")), ((V)("Shell Wind Chime on a Post")), ((V)("Driftwood Shelf of Seashells")), ((V)("Treasure Chest of Shells & Pearls")), ((V)("Giant Conch with Pearl Glow"))), Lit(ref _sh[299], _ln[299], ((V)("shells")), ((V)("shells")))), Arr(((V)("Sand Toys")), ((V)("Furniture")), ((V)("bToys")), ((V)(0.6)), Arr(((V)("Cracked Bucket & Bent Spade")), ((V)("Bucket, Spade & Moulds Set")), ((V)("Beach Ball & Kite Bundle")), ((V)("Inflatable Flamingo & Toy Wagon")), ((V)("Treasure Map & Golden Spade"))), Lit(ref _sh[300], _ln[300], ((V)("dig")))));
ROWS_72 = Arr();
InvokeC(SLOTS_71, "forEach", ref _mc2306[168], Fn((V _arrowThis2288, int _argc2268, V _a2270, V si_2274, V _a2272, V _a2273, V[] _rest2269) => {
MC[] _mc2305 = _mc;
V slotName_2277 = default;
V cat_2279 = default;
V spec_2281 = default;
V fac_2283 = default;
V names_2285 = default;
V ex_2287 = default;
{ V _t2275 = ListOf(_a2270);
{ V _t2276 = GetIdx(_t2275, 0D);
slotName_2277 = _t2276; }
{ V _t2278 = GetIdx(_t2275, 1D);
cat_2279 = _t2278; }
{ V _t2280 = GetIdx(_t2275, 2D);
spec_2281 = _t2280; }
{ V _t2282 = GetIdx(_t2275, 3D);
fac_2283 = _t2282; }
{ V _t2284 = GetIdx(_t2275, 4D);
names_2285 = _t2284; }
{ V _t2286 = GetIdx(_t2275, 5D);
ex_2287 = _t2286; }
}
return InvokeC(names_2285, "forEach", ref _mc2305[167], Fn((V _arrowThis2297, int _argc2289, V name_2295, V ti_2296, V _a2293, V _a2294, V[] _rest2290) => {
MC[] _mc2304 = _mc;
IC[] _ic2303 = _ic;
V tier_2298 = default;
V n_2299 = default;
double cost_2300 = 0;
V tg_2301 = default;
V r_2302 = default;
tier_2298 = Add(ti_2296, ((V)(1D)));
n_2299 = Add(Add(((V)((ToNum(ti_2296) * 20D))), si_2274), ((V)(1D)));
cost_2300 = (Round(((ToNum(GetK(BASE_69, ti_2296)) * ToNum(fac_2283)) / 5D)) * 5D);
tg_2301 = (GetC(ex_2287, "tag", ref _ic2303[226]).IsArr ? GetC(ex_2287, "tag", ref _ic2303[224]) : GetK(TAG_70, GetC(ex_2287, "tag", ref _ic2303[225])));
r_2302 = Lit(ref _sh[301], _ln[301], ((V)(JsStrBuf.Begin().S("BCH-").V(InvokeC(((V)(ToStrS(n_2299))), "padStart", ref _mc2304[165], ((V)(3D)), ((V)("0")))).End())), ((V)("BCH")), ((V)("Beach")), Call(LVOF_73, V.Undef, tier_2298), tier_2298, GetK(TN_67, ti_2296), GetK(RAR_68, ti_2296), Add(si_2274, ((V)(1D))), cat_2279, slotName_2277, name_2295, ((V)(cost_2300)), ((V)("Fun & Sun")), ((V)(JsStrBuf.Begin().S("+").N(((ToNum(tier_2298) * 5D) + (ToNum(si_2274) % 4D))).S(" Fun & Sun").End())), spec_2281, cat_2279, tg_2301, ((V)(1D)));
if (Truthy(GetC(ex_2287, "surf", ref _ic2303[227]))) {
SetC(r_2302, "bsurf", GetC(ex_2287, "surf", ref _ic2303[228]), ref _ic2303[229]);
}
if (Truthy(GetC(ex_2287, "sea", ref _ic2303[230]))) {
SetC(r_2302, "sea", ((V)(1D)), ref _ic2303[231]);
}
if (Truthy(GetC(ex_2287, "live", ref _ic2303[232]))) {
SetC(r_2302, "live", GetC(ex_2287, "live", ref _ic2303[233]), ref _ic2303[234]);
}
if (Truthy(GetC(ex_2287, "kind", ref _ic2303[235]))) {
SetC(r_2302, "kind", GetC(ex_2287, "kind", ref _ic2303[236]), ref _ic2303[237]);
}
if (Truthy(GetC(ex_2287, "game", ref _ic2303[238]))) {
Object_assign(r_2302, Lit(ref _sh[302], _ln[302], ((V)("game")), ((V)(2D)), ((V)(60D))));
}
SetC(r_2302, "note", ((V)(JsStrBuf.Begin().V(name_2295).S(". ").V(GetI(tg_2301, 1)).S((Truthy(GetI(tg_2301, 2)) ? JsStrBuf.Begin().S(" ").V(GetI(tg_2301, 2)).S(".").End() : "")).End())), ref _ic2303[239]);
PushC(ROWS_72, ref _mc2304[166], r_2302);
return default;
}, 2, "", true));
}, 2, "", true));
edit0_74 = GetC(RD_8, "edit", ref _ic259[240]);
SetC(RD_8, "edit", Fn((V _arrowThis2314, int _argc2307, V rows_2313, V _a2310, V _a2311, V _a2312, V[] _rest2308) => {
MC[] _mc2324 = _mc;
V @out_2315 = default;
@out_2315 = Call(edit0_74, V.Undef, rows_2313);
return (Truthy(InvokeC(@out_2315, "some", ref _mc2324[171], Fn((V _arrowThis2332, int _argc2325, V r_2331, V _a2328, V _a2329, V _a2330, V[] _rest2326) => {
IC[] _ic2333 = _ic;
return (SEqS(GetC(r_2331, "room", ref _ic2333[241]), "BCH") ? V.True : V.False);
}, 1, "", true))) ? @out_2315 : InvokeC(@out_2315, "concat", ref _mc2324[170], InvokeC(ROWS_72, "map", ref _mc2324[169], Fn((V _arrowThis2323, int _argc2316, V r_2322, V _a2319, V _a2320, V _a2321, V[] _rest2317) => {
return Object_assign(NewObj(0).V, r_2322);
}, 1, "", true))));
return default;
}, 1, "", true), ref _ic259[242]);
BPL_75 = Lit(ref _sh[305], _ln[305], FnTup((V _arrowThis2340, int _argc2334, V _a2336, V _a2337, V _a2338, V _a2339, V[] _rest2335) => {
return new Tup(Lit(ref _sh[303], _ln[303], ((V)((-52D))), ((V)(22D)), ((V)("right")), ((V)("gjump"))), Lit(ref _sh[304], _ln[304], ((V)(52D)), ((V)((-14D))), ((V)("left")), ((V)("gjump")), ((V)(0.5))));
}, 0, "bVolley", true));
SM_76 = New(GV("Map", ref _ic259[243]));
d0_77 = GetC(RD_8, "draw", ref _ic259[244]);
SetC(RD_8, "draw", Fn((V _arrowThis2349, int _argc2341, V r_2347, V o_2348, V _a2345, V _a2346, V[] _rest2342) => {
MC[] _mc2358 = _mc;
IC[] _ic2351 = _ic;
V res_2350 = default;
if (Truthy(((r_2347 is var _t2352 && !Truthy(_t2352) ? _t2352 : (SEqS(GetC(r_2347, "room", ref _ic2351[245]), "BCH") ? V.True : V.False)) is var _t2353 && !Truthy(_t2353) ? _t2353 : GetC(r_2347, "bsurf", ref _ic2351[246])))) {
V key_2354 = default;
V svg_2355 = default;
V m_2356 = default;
V res_2357 = default;
key_2354 = GetC(r_2347, "id", ref _ic2351[247]);
if (Truthy(InvokeC(SM_76, "has", ref _mc2358[172], key_2354))) {
return InvokeC(SM_76, "get", ref _mc2358[173], key_2354);
}
svg_2355 = InvokeC(BE_10, "thumb", ref _mc2358[174], GetC(r_2347, "bsurf", ref _ic2351[248]), GetC(r_2347, "tier", ref _ic2351[249]));
m_2356 = InvokeC(svg_2355, "match", ref _mc2358[175], NewRegExp(RX0, "viewBox=\"([^\"]+)\"", ""));
res_2357 = Lit(ref _sh[306], _ln[306], svg_2355, ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic2351[250]), V.Undef, svg_2355)).End())), ((V)(0D)), ((V)(0D)), (true ? V.True : V.False), (Truthy(m_2356) ? GetI(m_2356, 1) : ((V)("0 0 80 56"))), GetC(r_2347, "bsurf", ref _ic2351[251]), ((V)(JsStrBuf.Begin().S("s:").V(GetC(r_2347, "bsurf", ref _ic2351[252])).End())), ((V)("mod")), ((V)("")));
InvokeC(SM_76, "set", ref _mc2358[176], key_2354, res_2357);
return res_2357;
}
res_2350 = Call(d0_77, V.Undef, r_2347, o_2348);
if (Truthy(((((!(Truthy(res_2350)) || !(Truthy(r_2347))) || !SEqS(GetC(r_2347, "room", ref _ic2351[253]), "BCH")) ? V.True : V.False) is var _t2359 && Truthy(_t2359) ? _t2359 : GetC(res_2350, "_bp", ref _ic2351[254])))) {
return res_2350;
}
SetC(res_2350, "_bp", ((V)(1D)), ref _ic2351[255]);
try {
V sp0_2360 = default;
sp0_2360 = (Truthy(GetC(r_2347, "spec", ref _ic2351[257])) ? GetI(InvokeC(GetC(r_2347, "spec", ref _ic2351[256]), "split", ref _mc2358[177], NewRegExp(RX1, "[.@*+]", "")), 0) : ((V)("")));
if (Truthy((GetK(BPL_75, sp0_2360) is var _t2361 && !Truthy(_t2361) ? _t2361 : GetC(res_2350, "bb", ref _ic2351[258])))) {
V p_2362 = default;
p_2362 = InvokeC(RD_8, "projOf", ref _mc2358[178], ((V)(1D)));
SetC(res_2350, "players", InvokeC(InvokeK(BPL_75, sp0_2360), "map", ref _mc2358[179], Fn((V _arrowThis2370, int _argc2363, V q_2369, V _a2366, V _a2367, V _a2368, V[] _rest2364) => {
IC[] _ic2372 = _ic;
Tup s_2371 = default;
s_2371 = CallT(p_2362, V.Undef, GetC(q_2369, "x", ref _ic2372[259]), (GetC(q_2369, "y", ref _ic2372[260]) is var _t2373 && Truthy(_t2373) ? _t2373 : ((V)(0D))), GetC(q_2369, "z", ref _ic2372[261]));
return Lit(ref _sh[307], _ln[307], s_2371.Get(0), s_2371.Get(1), GetC(q_2369, "v", ref _ic2372[262]), GetC(q_2369, "a", ref _ic2372[263]), (!(!(Truthy(GetC(q_2369, "b", ref _ic2372[264])))) ? V.True : V.False), (GetC(q_2369, "d", ref _ic2372[265]) is var _t2374 && Truthy(_t2374) ? _t2374 : ((V)(0D))));
return default;
}, 1, "", true)), ref _ic2351[266]);
}
} catch (System.Exception _ex2375) {
V e_2376 = default;
e_2376 = Caught(_ex2375);
InvokeC(GV("console", ref _ic2351[268]), "warn", ref _mc2358[180], ((V)("beach draw")), GetC(r_2347, "id", ref _ic2351[267]), e_2376);
}
return res_2350;
return default;
}, 2, "", true), ref _ic259[269]);
SetC(RD_8, "BEACH", ((V)(1D)), ref _ic259[270]);
SetC(BE_10, "items", ((V)(1D)), ref _ic259[271]);
SetC(BE_10, "ROWS", ROWS_72, ref _ic259[272]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
