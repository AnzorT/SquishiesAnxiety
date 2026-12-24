// house-walk.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_walk_js
    {

        // pos (house-walk.js:6), called directly
        static double H62(double x_27) { return ((x_27 > 0D) ? x_27 : 0D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(244);
_mc = NewMC(6);
_sh = new Shape[14];
_ln = new string[][] {
new string[] { "air", "au", "gb" },
new string[] { "air", "au", "gb" },
new string[] { "v" },
new string[] { "v", "land" },
new string[] { "v", "land" },
new string[] { "v", "land" },
new string[] { "land" },
new string[] { "v" },
new string[] { "v" },
new string[] { "v" },
new string[] { "trot", "waddle", "hop", "bounce", "float", "flutter", "galumph", "shuffle", "stomp", "prance", "skip", "scurry", "plod", "crawl", "zombie", "glide", "roll", "strut" },
new string[] { "g" },
new string[] { "v", "fx" },
new string[] { "v", "fx" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc397 = _mc;
IC[] _ic20 = _ic;
double TAU_8 = 0;
double PI_9 = 0;
V S_10 = default;
V C_11 = default;
V ab_12 = default;
V pos_13 = default;
V pw_14 = default;
V jmp_15 = default;
V G_16 = default;
V PROF_17 = default;
V DEF_18 = default;
V W_19 = default;
if (_self1.IsNullish) _self1 = GlobalV;
TAU_8 = (System.Math.PI * 2D);
PI_9 = System.Math.PI;
S_10 = GetC(GV("Math", ref _ic20[0]), "sin", ref _ic20[1]);
C_11 = GetC(GV("Math", ref _ic20[2]), "cos", ref _ic20[3]);
ab_12 = GetC(GV("Math", ref _ic20[4]), "abs", ref _ic20[5]);
pos_13 = Fn((V _arrowThis28, int _argc21, V x_27, V _a24, V _a25, V _a26, V[] _rest22) => {
return (GtN(x_27, 0D) ? x_27 : ((V)(0D)));
}, 1, "", true);
pw_14 = Fn((V _arrowThis37, int _argc29, V x_35, V k_36, V _a33, V _a34, V[] _rest30) => {
return ((V)(Pow(ToNum(Call(ab_12, V.Undef, x_35)), ToNum(k_36))));
}, 2, "", true);
jmp_15 = Fn((V _arrowThis47, int _argc38, V p_44, V a_45, V b_46, V _a43, V[] _rest39) => {
double u_48 = 0;
u_48 = ((((ToNum(p_44) / TAU_8) % 1D) + 1D) % 1D);
if ((Gt(((V)(u_48)), a_45) && Lt(((V)(u_48)), b_46))) {
double au_49 = 0;
au_49 = ((u_48 - ToNum(a_45)) / (ToNum(b_46) - ToNum(a_45)));
return Lit(ref _sh[0], _ln[0], Call(S_10, V.Undef, ((V)((PI_9 * au_49)))), ((V)(au_49)), ((V)(0D)));
}
return Lit(ref _sh[1], _ln[1], ((V)(0D)), ((V)((-1D))), Call(S_10, V.Undef, ((V)((PI_9 * ((((u_48 - ToNum(b_46)) + 1D) % 1D) / ToNum(Add(((V)((1D - ToNum(b_46)))), a_45))))))));
return default;
}, 3, "", true);
G_16 = Lit(ref _sh[10], _ln[10], NewObj(3).Put("r", ((V)(1D))).Put("dl", ((V)(2D))).Put("f", Fn((V _self50, int _argc51, V p_57, V A_58, V o_59, V _a56, V[] _rest52) => {
IC[] _ic61 = _ic;
V s_60 = default;
if (_self50.IsNullish) _self50 = GlobalV;
s_60 = Call(S_10, V.Undef, p_57);
SetC(o_59, "footL", ((V)(((2.6 * ToNum(A_58)) * ToNum(Call(pos_13, V.Undef, s_60))))), ref _ic61[6]);
SetC(o_59, "footR", ((V)(((2.6 * ToNum(A_58)) * H62((-ToNum(s_60)))))), ref _ic61[7]);
SetC(o_59, "armL", ((V)(((12D * ToNum(A_58)) * ToNum(s_60)))), ref _ic61[8]);
SetC(o_59, "armR", ((V)((((-12D) * ToNum(A_58)) * ToNum(s_60)))), ref _ic61[9]);
SetC(o_59, "tilt", ((V)(((2.2 * ToNum(A_58)) * ToNum(s_60)))), ref _ic61[10]);
SetC(o_59, "lift", ((V)(((2.6 * ToNum(A_58)) * ToNum(Call(ab_12, V.Undef, s_60))))), ref _ic61[11]);
SetC(o_59, "sq", ((V)((((0.035 * ToNum(A_58)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_57), ((V)(6D))))) - ((0.02 * ToNum(A_58)) * ToNum(Call(ab_12, V.Undef, s_60)))))), ref _ic61[12]);
SetC(o_59, "htilt", ((V)((((-2.5) * ToNum(A_58)) * ToNum(s_60)))), ref _ic61[13]);
SetC(o_59, "pitch", ((V)(0.04)), ref _ic61[14]);
SetC(o_59, "wag", ((V)((12D * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_57))))))))), ref _ic61[15]);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.72))).Put("dl", ((V)(1D))).Put("f", Fn((V _self63, int _argc64, V p_70, V A_71, V o_72, V _a69, V[] _rest65) => {
IC[] _ic74 = _ic;
V s_73 = default;
if (_self63.IsNullish) _self63 = GlobalV;
s_73 = Call(S_10, V.Undef, p_70);
SetC(o_72, "tilt", ((V)(((7D * ToNum(A_71)) * ToNum(s_73)))), ref _ic74[16]);
SetC(o_72, "x", ((V)(((1.1 * ToNum(A_71)) * ToNum(s_73)))), ref _ic74[17]);
SetC(o_72, "footL", ((V)(((1.9 * ToNum(A_71)) * ToNum(Call(pos_13, V.Undef, s_73))))), ref _ic74[18]);
SetC(o_72, "footR", ((V)(((1.9 * ToNum(A_71)) * H62((-ToNum(s_73)))))), ref _ic74[19]);
SetC(o_72, "armL", ((V)(((16D * ToNum(A_71)) + ((8D * ToNum(A_71)) * ToNum(s_73))))), ref _ic74[20]);
SetC(o_72, "armR", ((V)(((16D * ToNum(A_71)) - ((8D * ToNum(A_71)) * ToNum(s_73))))), ref _ic74[21]);
SetC(o_72, "lift", ((V)(((1.3 * ToNum(A_71)) * ToNum(Call(ab_12, V.Undef, s_73))))), ref _ic74[22]);
SetC(o_72, "htilt", ((V)((((-4D) * ToNum(A_71)) * ToNum(s_73)))), ref _ic74[23]);
SetC(o_72, "sq", ((V)(((0.03 * ToNum(A_71)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_70), ((V)(6D))))))), ref _ic74[24]);
return Lit(ref _sh[2], _ln[2], ((V)((0.8 + (0.4 * ToNum(Call(ab_12, V.Undef, s_73)))))));
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.6))).Put("dl", ((V)(2D))).Put("f", Fn((V _self75, int _argc76, V p_82, V A_83, V o_84, V _a81, V[] _rest77) => {
IC[] _ic86 = _ic;
V j_85 = default;
if (_self75.IsNullish) _self75 = GlobalV;
j_85 = Call(jmp_15, V.Undef, p_82, ((V)(0.2)), ((V)(0.8)));
SetC(o_84, "lift", ((V)(((14D * ToNum(A_83)) * ToNum(GetC(j_85, "air", ref _ic86[25]))))), ref _ic86[26]);
SetC(o_84, "sq", ((V)((((0.12 * ToNum(A_83)) * ToNum(GetC(j_85, "gb", ref _ic86[27]))) - ((0.07 * ToNum(A_83)) * ToNum(GetC(j_85, "air", ref _ic86[28])))))), ref _ic86[29]);
SetC(o_84, "footL", SetC(o_84, "footR", ((V)(((2D * ToNum(A_83)) * ToNum(GetC(j_85, "air", ref _ic86[30]))))), ref _ic86[31]), ref _ic86[32]);
SetC(o_84, "armL", SetC(o_84, "armR", ((V)(((20D * ToNum(A_83)) * ToNum(GetC(j_85, "air", ref _ic86[33]))))), ref _ic86[34]), ref _ic86[35]);
SetC(o_84, "pitch", ((V)((GeN(GetC(j_85, "au", ref _ic86[38]), 0D) ? ((-0.05) * ToNum(Call(C_11, V.Undef, ((V)((PI_9 * ToNum(GetC(j_85, "au", ref _ic86[36])))))))) : (0.03 * ToNum(GetC(j_85, "gb", ref _ic86[37])))))), ref _ic86[39]);
return Lit(ref _sh[3], _ln[3], ((V)((GeN(GetC(j_85, "au", ref _ic86[40]), 0D) ? 1.5 : 0.18))), GetC(j_85, "gb", ref _ic86[41]));
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.7))).Put("dl", ((V)(1.5))).Put("f", Fn((V _self87, int _argc88, V p_94, V A_95, V o_96, V _a93, V[] _rest89) => {
IC[] _ic98 = _ic;
V j_97 = default;
if (_self87.IsNullish) _self87 = GlobalV;
j_97 = Call(jmp_15, V.Undef, p_94, ((V)(0.22)), ((V)(0.78)));
SetC(o_96, "lift", ((V)(((12D * ToNum(A_95)) * ToNum(GetC(j_97, "air", ref _ic98[42]))))), ref _ic98[43]);
SetC(o_96, "sq", ((V)((((0.2 * ToNum(A_95)) * ToNum(GetC(j_97, "gb", ref _ic98[44]))) - ((0.09 * ToNum(A_95)) * ToNum(GetC(j_97, "air", ref _ic98[45])))))), ref _ic98[46]);
SetC(o_96, "armL", SetC(o_96, "armR", ((V)(((18D * ToNum(A_95)) * ToNum(GetC(j_97, "air", ref _ic98[47]))))), ref _ic98[48]), ref _ic98[49]);
SetC(o_96, "tilt", ((V)(((3D * ToNum(A_95)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_94))))))))), ref _ic98[50]);
SetC(o_96, "htilt", ((V)(((2D * ToNum(A_95)) * ToNum(Call(S_10, V.Undef, ((V)(((2D * ToNum(p_94)) + 1D)))))))), ref _ic98[51]);
return Lit(ref _sh[4], _ln[4], ((V)((GeN(GetC(j_97, "au", ref _ic98[52]), 0D) ? 1.5 : 0.22))), GetC(j_97, "gb", ref _ic98[53]));
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.42))).Put("dl", ((V)(4D))).Put("f", Fn((V _self99, int _argc100, V p_106, V A_107, V o_108, V _a105, V[] _rest101) => {
IC[] _ic110 = _ic;
V s_109 = default;
if (_self99.IsNullish) _self99 = GlobalV;
s_109 = Call(S_10, V.Undef, p_106);
SetC(o_108, "lift", ((V)((3D + ((2.5 * ToNum(A_107)) * ToNum(s_109))))), ref _ic110[54]);
SetC(o_108, "x", ((V)(((0.8 * ToNum(A_107)) * ToNum(Call(S_10, V.Undef, Add(p_106, ((V)(0.8)))))))), ref _ic110[55]);
SetC(o_108, "tilt", ((V)(((2.5 * ToNum(A_107)) * ToNum(Call(S_10, V.Undef, Add(p_106, ((V)(0.8)))))))), ref _ic110[56]);
SetC(o_108, "armL", ((V)((6D + ((7D * ToNum(A_107)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_106)))))))))), ref _ic110[57]);
SetC(o_108, "armR", ((V)((6D + ((7D * ToNum(A_107)) * ToNum(Call(S_10, V.Undef, ((V)(((2D * ToNum(p_106)) + PI_9))))))))), ref _ic110[58]);
SetC(o_108, "pitch", ((V)(0.06)), ref _ic110[59]);
SetC(o_108, "sq", ((V)(((0.025 * ToNum(A_107)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_106))))))))), ref _ic110[60]);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.55))).Put("dl", ((V)(5D))).Put("f", Fn((V _self111, int _argc112, V p_118, V A_119, V o_120, V P_121, V[] _rest113) => {
IC[] _ic123 = _ic;
V s_122 = default;
if (_self111.IsNullish) _self111 = GlobalV;
s_122 = Call(S_10, V.Undef, p_118);
SetC(o_120, "lift", ((V)((ToNum(A_119) * (9D + (3D * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_118))))))))))), ref _ic123[61]);
SetC(o_120, "tilt", ((V)(((2D * ToNum(A_119)) * ToNum(s_122)))), ref _ic123[62]);
SetC(o_120, "pitch", ((V)(0.07)), ref _ic123[63]);
SetC(o_120, "footL", SetC(o_120, "footR", ((V)(0.8)), ref _ic123[64]), ref _ic123[65]);
if (SEqS(GetC(P_121, "wing", ref _ic123[66]), "own")) {
SetC(o_120, "armL", ((V)((8D + (5D * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_118)))))))))), ref _ic123[67]);
SetC(o_120, "armR", ((V)((8D + (5D * ToNum(Call(S_10, V.Undef, ((V)(((2D * ToNum(p_118)) + PI_9))))))))), ref _ic123[68]);
} else {
SetC(o_120, "armL", SetC(o_120, "armR", ((V)((34D + (30D * ToNum(Call(S_10, V.Undef, ((V)((6D * ToNum(p_118)))))))))), ref _ic123[69]), ref _ic123[70]);
}
SetC(o_120, "sq", ((V)(((-0.03) * ToNum(Call(S_10, V.Undef, ((V)((6D * ToNum(p_118))))))))), ref _ic123[71]);
return default;
}, 4, "f", false)).V, NewObj(3).Put("r", ((V)(0.55))).Put("dl", ((V)(1.5))).Put("f", Fn((V _self124, int _argc125, V p_131, V A_132, V o_133, V _a130, V[] _rest126) => {
IC[] _ic135 = _ic;
V j_134 = default;
if (_self124.IsNullish) _self124 = GlobalV;
j_134 = Call(jmp_15, V.Undef, p_131, ((V)(0.3)), ((V)(0.75)));
SetC(o_133, "lift", ((V)(((6D * ToNum(A_132)) * ToNum(GetC(j_134, "air", ref _ic135[72]))))), ref _ic135[73]);
SetC(o_133, "sq", ((V)((((0.14 * ToNum(A_132)) * ToNum(GetC(j_134, "gb", ref _ic135[74]))) - ((0.04 * ToNum(A_132)) * ToNum(GetC(j_134, "air", ref _ic135[75])))))), ref _ic135[76]);
SetC(o_133, "pitch", ((V)(((0.06 * ToNum(GetC(j_134, "gb", ref _ic135[77]))) - (0.08 * ToNum(GetC(j_134, "air", ref _ic135[78])))))), ref _ic135[79]);
SetC(o_133, "armL", SetC(o_133, "armR", ((V)((8D + ((16D * ToNum(A_132)) * ToNum(GetC(j_134, "air", ref _ic135[80])))))), ref _ic135[81]), ref _ic135[82]);
SetC(o_133, "wag", ((V)(((18D * ToNum(A_132)) * ToNum(Call(S_10, V.Undef, Add(p_131, ((V)(1.2)))))))), ref _ic135[83]);
return Lit(ref _sh[5], _ln[5], ((V)((0.4 + (1.3 * ToNum(GetC(j_134, "air", ref _ic135[84])))))), GetC(j_134, "gb", ref _ic135[85]));
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(1.35))).Put("dl", ((V)(1D))).Put("f", Fn((V _self136, int _argc137, V p_143, V A_144, V o_145, V _a142, V[] _rest138) => {
IC[] _ic147 = _ic;
V s_146 = default;
if (_self136.IsNullish) _self136 = GlobalV;
s_146 = Call(S_10, V.Undef, p_143);
SetC(o_145, "tilt", ((V)(((4.5 * ToNum(A_144)) * ToNum(s_146)))), ref _ic147[86]);
SetC(o_145, "footL", ((V)(((1.4 * ToNum(A_144)) * ToNum(Call(pos_13, V.Undef, s_146))))), ref _ic147[87]);
SetC(o_145, "footR", ((V)(((1.4 * ToNum(A_144)) * H62((-ToNum(s_146)))))), ref _ic147[88]);
SetC(o_145, "lift", ((V)(((1.2 * ToNum(A_144)) * ToNum(Call(ab_12, V.Undef, s_146))))), ref _ic147[89]);
SetC(o_145, "armL", ((V)(((7D * ToNum(A_144)) * ToNum(s_146)))), ref _ic147[90]);
SetC(o_145, "armR", ((V)((((-7D) * ToNum(A_144)) * ToNum(s_146)))), ref _ic147[91]);
SetC(o_145, "htilt", ((V)((((-2D) * ToNum(A_144)) * ToNum(s_146)))), ref _ic147[92]);
SetC(o_145, "sq", ((V)(((0.02 * ToNum(A_144)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_143), ((V)(4D))))))), ref _ic147[93]);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.62))).Put("dl", ((V)(1D))).Put("f", Fn((V _self148, int _argc149, V p_155, V A_156, V o_157, V _a154, V[] _rest150) => {
IC[] _ic160 = _ic;
V s_158 = default;
V c_159 = default;
if (_self148.IsNullish) _self148 = GlobalV;
s_158 = Call(S_10, V.Undef, p_155);
c_159 = Call(pw_14, V.Undef, Call(C_11, V.Undef, p_155), ((V)(8D)));
SetC(o_157, "footL", ((V)(((3.4 * ToNum(A_156)) * ToNum(Call(pos_13, V.Undef, s_158))))), ref _ic160[94]);
SetC(o_157, "footR", ((V)(((3.4 * ToNum(A_156)) * H62((-ToNum(s_158)))))), ref _ic160[95]);
SetC(o_157, "tilt", ((V)(((4D * ToNum(A_156)) * ToNum(s_158)))), ref _ic160[96]);
SetC(o_157, "lift", ((V)(((2.6 * ToNum(A_156)) * ToNum(Call(ab_12, V.Undef, s_158))))), ref _ic160[97]);
SetC(o_157, "sq", ((V)(((0.07 * ToNum(A_156)) * ToNum(c_159)))), ref _ic160[98]);
SetC(o_157, "armL", ((V)(((16D * ToNum(A_156)) * ToNum(s_158)))), ref _ic160[99]);
SetC(o_157, "armR", ((V)((((-16D) * ToNum(A_156)) * ToNum(s_158)))), ref _ic160[100]);
SetC(o_157, "htilt", ((V)((((-3D) * ToNum(A_156)) * ToNum(s_158)))), ref _ic160[101]);
SetC(o_157, "pitch", ((V)(0.03)), ref _ic160[102]);
return Lit(ref _sh[6], _ln[6], c_159);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.9))).Put("dl", ((V)(1.5))).Put("f", Fn((V _self161, int _argc162, V p_168, V A_169, V o_170, V _a167, V[] _rest163) => {
IC[] _ic173 = _ic;
V s_171 = default;
V k_172 = default;
if (_self161.IsNullish) _self161 = GlobalV;
s_171 = Call(S_10, V.Undef, p_168);
k_172 = Call(pw_14, V.Undef, s_171, ((V)(0.7)));
SetC(o_170, "footL", ((V)(((3.4 * ToNum(A_169)) * Pow(ToNum(Call(pos_13, V.Undef, s_171)), 0.7)))), ref _ic173[103]);
SetC(o_170, "footR", ((V)(((3.4 * ToNum(A_169)) * Pow(H62((-ToNum(s_171))), 0.7)))), ref _ic173[104]);
SetC(o_170, "lift", ((V)(((3.6 * ToNum(A_169)) * ToNum(k_172)))), ref _ic173[105]);
SetC(o_170, "armL", ((V)(((20D * ToNum(A_169)) + ((5D * ToNum(A_169)) * ToNum(s_171))))), ref _ic173[106]);
SetC(o_170, "armR", ((V)(((20D * ToNum(A_169)) - ((5D * ToNum(A_169)) * ToNum(s_171))))), ref _ic173[107]);
SetC(o_170, "pitch", ((V)((-0.05))), ref _ic173[108]);
SetC(o_170, "htilt", ((V)(((3D * ToNum(A_169)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_168))))))))), ref _ic173[109]);
SetC(o_170, "tilt", ((V)(((1.5 * ToNum(A_169)) * ToNum(s_171)))), ref _ic173[110]);
SetC(o_170, "sq", ((V)((((0.02 * ToNum(A_169)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_168), ((V)(6D))))) - ((0.03 * ToNum(A_169)) * ToNum(k_172))))), ref _ic173[111]);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.8))).Put("dl", ((V)(2D))).Put("f", Fn((V _self174, int _argc175, V p_181, V A_182, V o_183, V _a180, V[] _rest176) => {
IC[] _ic186 = _ic;
V s_184 = default;
V k_185 = default;
if (_self174.IsNullish) _self174 = GlobalV;
s_184 = Call(S_10, V.Undef, p_181);
k_185 = Call(pw_14, V.Undef, s_184, ((V)(0.6)));
SetC(o_183, "lift", ((V)(((6D * ToNum(A_182)) * ToNum(k_185)))), ref _ic186[112]);
SetC(o_183, "footL", ((V)(((3D * ToNum(A_182)) * ToNum(Call(pos_13, V.Undef, s_184))))), ref _ic186[113]);
SetC(o_183, "footR", ((V)(((3D * ToNum(A_182)) * H62((-ToNum(s_184)))))), ref _ic186[114]);
SetC(o_183, "armL", ((V)(((24D * ToNum(A_182)) * ToNum(s_184)))), ref _ic186[115]);
SetC(o_183, "armR", ((V)((((-24D) * ToNum(A_182)) * ToNum(s_184)))), ref _ic186[116]);
SetC(o_183, "tilt", ((V)(((3D * ToNum(A_182)) * ToNum(s_184)))), ref _ic186[117]);
SetC(o_183, "sq", ((V)((((0.06 * ToNum(A_182)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_181), ((V)(8D))))) - ((0.04 * ToNum(A_182)) * ToNum(k_185))))), ref _ic186[118]);
SetC(o_183, "htilt", ((V)(((3D * ToNum(A_182)) * ToNum(s_184)))), ref _ic186[119]);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(1.9))).Put("dl", ((V)(2.5))).Put("f", Fn((V _self187, int _argc188, V p_194, V A_195, V o_196, V _a193, V[] _rest189) => {
IC[] _ic198 = _ic;
V s_197 = default;
if (_self187.IsNullish) _self187 = GlobalV;
s_197 = Call(S_10, V.Undef, p_194);
SetC(o_196, "footL", ((V)(((1.3 * ToNum(A_195)) * ToNum(Call(pos_13, V.Undef, s_197))))), ref _ic198[120]);
SetC(o_196, "footR", ((V)(((1.3 * ToNum(A_195)) * H62((-ToNum(s_197)))))), ref _ic198[121]);
SetC(o_196, "lift", ((V)(((1.1 * ToNum(A_195)) * ToNum(Call(ab_12, V.Undef, s_197))))), ref _ic198[122]);
SetC(o_196, "tilt", ((V)(((1.5 * ToNum(A_195)) * ToNum(s_197)))), ref _ic198[123]);
SetC(o_196, "armL", ((V)((6D + ((4D * ToNum(A_195)) * ToNum(s_197))))), ref _ic198[124]);
SetC(o_196, "armR", ((V)((6D - ((4D * ToNum(A_195)) * ToNum(s_197))))), ref _ic198[125]);
SetC(o_196, "pitch", ((V)(0.06)), ref _ic198[126]);
SetC(o_196, "sq", ((V)(0.03)), ref _ic198[127]);
return Lit(ref _sh[7], _ln[7], ((V)(1.1)));
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.45))).Put("dl", ((V)(0.5))).Put("f", Fn((V _self199, int _argc200, V p_206, V A_207, V o_208, V _a205, V[] _rest201) => {
IC[] _ic210 = _ic;
V s_209 = default;
if (_self199.IsNullish) _self199 = GlobalV;
s_209 = Call(S_10, V.Undef, p_206);
SetC(o_208, "footL", ((V)(((1.7 * ToNum(A_207)) * ToNum(Call(pos_13, V.Undef, s_209))))), ref _ic210[128]);
SetC(o_208, "footR", ((V)(((1.7 * ToNum(A_207)) * H62((-ToNum(s_209)))))), ref _ic210[129]);
SetC(o_208, "armL", ((V)(((8D * ToNum(A_207)) * (-ToNum(s_209))))), ref _ic210[130]);
SetC(o_208, "armR", ((V)(((8D * ToNum(A_207)) * ToNum(s_209)))), ref _ic210[131]);
SetC(o_208, "tilt", ((V)(((2.5 * ToNum(A_207)) * ToNum(s_209)))), ref _ic210[132]);
SetC(o_208, "lift", ((V)(((0.8 * ToNum(A_207)) * ToNum(Call(ab_12, V.Undef, s_209))))), ref _ic210[133]);
SetC(o_208, "pitch", ((V)(0.03)), ref _ic210[134]);
return Lit(ref _sh[8], _ln[8], ((V)(0.75)));
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.6))).Put("dl", ((V)(1.5))).Put("f", Fn((V _self211, int _argc212, V p_218, V A_219, V o_220, V _a217, V[] _rest213) => {
IC[] _ic222 = _ic;
V s_221 = default;
if (_self211.IsNullish) _self211 = GlobalV;
s_221 = Call(S_10, V.Undef, p_218);
SetC(o_220, "lift", ((V)(((2D * ToNum(A_219)) * ToNum(Call(ab_12, V.Undef, s_221))))), ref _ic222[135]);
SetC(o_220, "tilt", ((V)(((2.2 * ToNum(A_219)) * ToNum(s_221)))), ref _ic222[136]);
SetC(o_220, "x", ((V)(((0.6 * ToNum(A_219)) * ToNum(s_221)))), ref _ic222[137]);
SetC(o_220, "sq", ((V)(((0.04 * ToNum(A_219)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_218))))))))), ref _ic222[138]);
SetC(o_220, "armL", ((V)((10D + ((12D * ToNum(A_219)) * ToNum(s_221))))), ref _ic222[139]);
SetC(o_220, "armR", ((V)((10D - ((12D * ToNum(A_219)) * ToNum(s_221))))), ref _ic222[140]);
SetC(o_220, "footL", ((V)(((1.2 * ToNum(A_219)) * ToNum(Call(pos_13, V.Undef, s_221))))), ref _ic222[141]);
SetC(o_220, "footR", ((V)(((1.2 * ToNum(A_219)) * H62((-ToNum(s_221)))))), ref _ic222[142]);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.5))).Put("dl", ((V)(0.5))).Put("f", Fn((V _self223, int _argc224, V p_230, V A_231, V o_232, V _a229, V[] _rest225) => {
IC[] _ic234 = _ic;
V s_233 = default;
if (_self223.IsNullish) _self223 = GlobalV;
s_233 = Call(S_10, V.Undef, p_230);
SetC(o_232, "armL", ((V)((84D + (4D * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_230)))))))))), ref _ic234[143]);
SetC(o_232, "armR", ((V)((84D + (4D * ToNum(Call(S_10, V.Undef, ((V)(((2D * ToNum(p_230)) + 1D))))))))), ref _ic234[144]);
SetC(o_232, "htilt", ((V)(((7D * ToNum(A_231)) * ToNum(s_233)))), ref _ic234[145]);
SetC(o_232, "tilt", ((V)(((5D * ToNum(A_231)) * ToNum(s_233)))), ref _ic234[146]);
SetC(o_232, "footL", ((V)(((1.1 * ToNum(A_231)) * ToNum(Call(pos_13, V.Undef, s_233))))), ref _ic234[147]);
SetC(o_232, "footR", ((V)(((1.1 * ToNum(A_231)) * H62((-ToNum(s_233)))))), ref _ic234[148]);
SetC(o_232, "lift", ((V)(((0.6 * ToNum(A_231)) * ToNum(Call(ab_12, V.Undef, s_233))))), ref _ic234[149]);
SetC(o_232, "x", ((V)(((0.6 * ToNum(A_231)) * ToNum(s_233)))), ref _ic234[150]);
return Lit(ref _sh[9], _ln[9], ((V)(0.7)));
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.4))).Put("dl", ((V)(5D))).Put("f", Fn((V _self235, int _argc236, V p_242, V A_243, V o_244, V _a241, V[] _rest237) => {
IC[] _ic246 = _ic;
V s_245 = default;
if (_self235.IsNullish) _self235 = GlobalV;
s_245 = Call(S_10, V.Undef, p_242);
SetC(o_244, "lift", ((V)((3D + ((1.5 * ToNum(A_243)) * ToNum(s_245))))), ref _ic246[151]);
SetC(o_244, "pitch", ((V)(0.05)), ref _ic246[152]);
SetC(o_244, "armL", ((V)((10D + (4D * ToNum(Call(S_10, V.Undef, Add(p_242, ((V)(1D))))))))), ref _ic246[153]);
SetC(o_244, "armR", ((V)((10D + (4D * ToNum(Call(S_10, V.Undef, Add(Add(p_242, ((V)(1D))), ((V)(PI_9))))))))), ref _ic246[154]);
SetC(o_244, "tilt", ((V)(((1.5 * ToNum(A_243)) * ToNum(Call(S_10, V.Undef, Add(p_242, ((V)(0.6)))))))), ref _ic246[155]);
SetC(o_244, "sq", ((V)(((0.02 * ToNum(A_243)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_242))))))))), ref _ic246[156]);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.9))).Put("dl", ((V)(1D))).Put("f", Fn((V _self247, int _argc248, V p_254, V A_255, V o_256, V _a253, V[] _rest249) => {
IC[] _ic258 = _ic;
V s_257 = default;
if (_self247.IsNullish) _self247 = GlobalV;
s_257 = Call(S_10, V.Undef, p_254);
SetC(o_256, "tilt", ((V)(((8D * ToNum(A_255)) * ToNum(s_257)))), ref _ic258[157]);
SetC(o_256, "turn", ((V)(((0.18 * ToNum(A_255)) * ToNum(s_257)))), ref _ic258[158]);
SetC(o_256, "lift", ((V)(((1.5 * ToNum(A_255)) * ToNum(Call(ab_12, V.Undef, s_257))))), ref _ic258[159]);
SetC(o_256, "sq", ((V)(((0.03 * ToNum(A_255)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_254), ((V)(4D))))))), ref _ic258[160]);
SetC(o_256, "armL", ((V)(((10D * ToNum(A_255)) * ToNum(s_257)))), ref _ic258[161]);
SetC(o_256, "armR", ((V)((((-10D) * ToNum(A_255)) * ToNum(s_257)))), ref _ic258[162]);
SetC(o_256, "x", ((V)(((0.8 * ToNum(A_255)) * ToNum(s_257)))), ref _ic258[163]);
return default;
}, 3, "f", false)).V, NewObj(3).Put("r", ((V)(0.85))).Put("dl", ((V)(1D))).Put("f", Fn((V _self259, int _argc260, V p_266, V A_267, V o_268, V _a265, V[] _rest261) => {
IC[] _ic270 = _ic;
V s_269 = default;
if (_self259.IsNullish) _self259 = GlobalV;
s_269 = Call(S_10, V.Undef, p_266);
SetC(o_268, "footL", ((V)(((2.6 * ToNum(A_267)) * ToNum(Call(pos_13, V.Undef, s_269))))), ref _ic270[164]);
SetC(o_268, "footR", ((V)(((2.6 * ToNum(A_267)) * H62((-ToNum(s_269)))))), ref _ic270[165]);
SetC(o_268, "lift", ((V)(((1.6 * ToNum(A_267)) * ToNum(Call(ab_12, V.Undef, s_269))))), ref _ic270[166]);
SetC(o_268, "tilt", ((V)(((2D * ToNum(A_267)) * ToNum(s_269)))), ref _ic270[167]);
SetC(o_268, "pitch", ((V)((0.02 + ((0.1 * ToNum(A_267)) * ToNum(Call(pos_13, V.Undef, Call(S_10, V.Undef, ((V)((2D * ToNum(p_266))))))))))), ref _ic270[168]);
SetC(o_268, "armL", ((V)((10D + ((6D * ToNum(A_267)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_266)))))))))), ref _ic270[169]);
SetC(o_268, "armR", ((V)((10D + ((6D * ToNum(A_267)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_266)))))))))), ref _ic270[170]);
SetC(o_268, "sq", ((V)(((0.03 * ToNum(A_267)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_266), ((V)(6D))))))), ref _ic270[171]);
return default;
}, 3, "f", false)).V);
PROF_17 = NewObj(0).V;
DEF_18 = Lit(ref _sh[11], _ln[11], ((V)("trot")));
W_19 = SetC(GV("window", ref _ic20[240]), "HouseWalk", NewObj(7).Put("G", G_16).Put("PROF", PROF_17).Put("DLS", ((V)(1D))).Put("def", Fn((V _self271, int _argc272, V key_278, V P_279, V _a276, V _a277, V[] _rest273) => {
if (_self271.IsNullish) _self271 = GlobalV;
SetK(PROF_17, key_278, P_279);
return default;
}, 2, "def", false)).Put("prof", Fn((V _self280, int _argc281, V key_287, V _a284, V _a285, V _a286, V[] _rest282) => {
MC[] _mc293 = _mc;
IC[] _ic289 = _ic;
V P0_288 = default;
if (_self280.IsNullish) _self280 = GlobalV;
key_287 = ((GetC(GV("window", ref _ic289[172]), "SQ_ALIAS", ref _ic289[173]) is var _t290 && !Truthy(_t290) ? _t290 : GetK(GetC(GV("window", ref _ic289[174]), "SQ_ALIAS", ref _ic289[175]), key_287)) is var _t291 && Truthy(_t291) ? _t291 : key_287);
P0_288 = (GetK(PROF_17, key_287) is var _t292 && Truthy(_t292) ? _t292 : DEF_18);
return (Truthy(GetC(GV("window", ref _ic289[178]), "SquishConfig", ref _ic289[179])) ? InvokeC(GetC(GV("window", ref _ic289[176]), "SquishConfig", ref _ic289[177]), "walkProfile", ref _mc293[0], key_287, P0_288) : P0_288);
return default;
}, 1, "prof", false)).Put("period", Fn((V _self294, int _argc295, V key_301, V _a298, V _a299, V _a300, V[] _rest296) => {
MC[] _mc304 = _mc;
IC[] _ic305 = _ic;
V P_302 = default;
V g_303 = default;
if (_self294.IsNullish) _self294 = GlobalV;
P_302 = InvokeC(W_19, "prof", ref _mc304[1], key_301);
g_303 = (GetK(G_16, GetC(P_302, "g", ref _ic305[180])) is var _t306 && Truthy(_t306) ? _t306 : GetC(G_16, "trot", ref _ic305[181]));
return ((V)(((1000D * TAU_8) / ((11D * ToNum(GetC(g_303, "r", ref _ic305[182]))) * ToNum((GetC(P_302, "r", ref _ic305[183]) is var _t307 && Truthy(_t307) ? _t307 : ((V)(1D))))))));
return default;
}, 1, "period", false)).Put("step", Fn((V _self308, int _argc309, V key_315, V st_316, V E_317, V w_318, V[] _rest310) => {
MC[] _mc338 = _mc;
IC[] _ic333 = _ic;
V rk_322 = default;
V P_323 = default;
V g_324 = default;
double A_325 = 0;
V p_326 = default;
V o_327 = default;
V m_328 = default;
double sr_329 = 0;
double sd_330 = 0;
V fx_331 = default;
V now_332 = default;
V dt_319 = default;
V spd_320 = default;
V spin_321 = default;
if (_self308.IsNullish) _self308 = GlobalV;
dt_319 = (_argc309 > 4 ? _rest310[0] : V.Undef);
spd_320 = (_argc309 > 5 ? _rest310[1] : V.Undef);
spin_321 = (_argc309 > 6 ? _rest310[2] : V.Undef);
key_315 = ((GetC(GV("window", ref _ic333[184]), "SQ_ALIAS", ref _ic333[185]) is var _t334 && !Truthy(_t334) ? _t334 : GetK(GetC(GV("window", ref _ic333[186]), "SQ_ALIAS", ref _ic333[187]), key_315)) is var _t335 && Truthy(_t335) ? _t335 : key_315);
rk_322 = SetC(st_316, "rk", Add((GetC(st_316, "rk", ref _ic333[188]) is var _t336 && Truthy(_t336) ? _t336 : ((V)(0D))), ((V)((((Truthy(GetC(st_316, "run", ref _ic333[189])) ? 1D : 0D) - ToNum((GetC(st_316, "rk", ref _ic333[190]) is var _t337 && Truthy(_t337) ? _t337 : ((V)(0D))))) * Min(1D, (ToNum(dt_319) * 6D)))))), ref _ic333[191]);
P_323 = InvokeC(W_19, "prof", ref _mc338[2], key_315);
g_324 = (GetK(G_16, GetC(P_323, "g", ref _ic333[192])) is var _t339 && Truthy(_t339) ? _t339 : GetC(G_16, "trot", ref _ic333[193]));
A_325 = (ToNum((GetC(P_323, "a", ref _ic333[194]) is var _t340 && Truthy(_t340) ? _t340 : ((V)(1D)))) * (1D + (0.28 * ToNum(rk_322))));
SetC(st_316, "ph", Add((GetC(st_316, "ph", ref _ic333[195]) is var _t341 && Truthy(_t341) ? _t341 : ((V)(0D))), ((V)((((((ToNum(dt_319) * 11D) * ToNum(GetC(g_324, "r", ref _ic333[196]))) * ToNum((GetC(P_323, "r", ref _ic333[197]) is var _t342 && Truthy(_t342) ? _t342 : ((V)(1D))))) * ToNum((spd_320 is var _t343 && Truthy(_t343) ? _t343 : ((V)(0D))))) * (1D + (0.6 * ToNum(rk_322))))))), ref _ic333[198]);
if (LtN(w_318, 0.002)) {
return Lit(ref _sh[12], _ln[12], ((V)(1D)), V.Null);
}
p_326 = GetC(st_316, "ph", ref _ic333[199]);
o_327 = NewObj(0).V;
m_328 = (InvokeC(g_324, "f", ref _mc338[3], p_326, ((V)(A_325)), o_327, P_323) is var _t344 && Truthy(_t344) ? _t344 : NewObj(0).V);
sr_329 = ((ToNum((spin_321 is var _t345 && Truthy(_t345) ? _t345 : ((V)(0D)))) * PI_9) / 180D);
sd_330 = (0.45 + (0.55 * ToNum(Call(ab_12, V.Undef, Call(C_11, V.Undef, ((V)(sr_329)))))));
if (Truthy(GetC(o_327, "tilt", ref _ic333[200]))) {
OpSetC(o_327, "tilt", 2, ((V)(sd_330)), ref _ic333[201]);
}
if (Truthy(GetC(o_327, "x", ref _ic333[202]))) {
OpSetC(o_327, "x", 2, ((V)(sd_330)), ref _ic333[203]);
}
SetC(o_327, "tilt", Add((GetC(o_327, "tilt", ref _ic333[204]) is var _t346 && Truthy(_t346) ? _t346 : ((V)(0D))), ((V)(((ToNum(GetC(W_19, "DLS", ref _ic333[205])) * ToNum((!GetC(P_323, "dl", ref _ic333[208]).IsNullish ? GetC(P_323, "dl", ref _ic333[206]) : GetC(g_324, "dl", ref _ic333[207])))) * ToNum(Call(S_10, V.Undef, ((V)(sr_329)))))))), ref _ic333[209]);
if (Truthy(GetC(P_323, "x", ref _ic333[210]))) {
{
foreach (V _k347 in ForInKeys(GetC(P_323, "x", ref _ic333[211]))) {
V k_348 = default;
k_348 = _k347;
V q_349 = default;
V v_350 = default;
q_349 = GetK(GetC(P_323, "x", ref _ic333[212]), k_348);
v_350 = Call(S_10, V.Undef, Add(((V)((ToNum((GetI(q_349, 1) is var _t351 && Truthy(_t351) ? _t351 : ((V)(1D)))) * ToNum(p_326)))), (GetI(q_349, 2) is var _t352 && Truthy(_t352) ? _t352 : ((V)(0D)))));
SetK(o_327, k_348, Add((GetK(o_327, k_348) is var _t353 && Truthy(_t353) ? _t353 : ((V)(0D))), ((V)((ToNum(GetI(q_349, 0)) * ToNum((Truthy(GetI(q_349, 3)) ? Call(ab_12, V.Undef, v_350) : v_350)))))));
}
}
}
if (Truthy(GetC(P_323, "c", ref _ic333[213]))) {
{
foreach (V _k354 in ForInKeys(GetC(P_323, "c", ref _ic333[214]))) {
V k_355 = default;
k_355 = _k354;
SetK(o_327, k_355, Add((GetK(o_327, k_355) is var _t356 && Truthy(_t356) ? _t356 : ((V)(0D))), GetK(GetC(P_323, "c", ref _ic333[215]), k_355)));
}
}
}
if (Truthy(GetC(P_323, "m", ref _ic333[216]))) {
{
foreach (V _k357 in ForInKeys(GetC(P_323, "m", ref _ic333[217]))) {
V k_358 = default;
k_358 = _k357;
if (!GetK(o_327, k_358).IsNullish) {
OpSetK(o_327, k_358, 2, GetK(GetC(P_323, "m", ref _ic333[218]), k_358));
}
}
}
}
if (GtN(rk_322, 0.01)) {
V RX_359 = default;
V add_360 = default;
RX_359 = (GetK((GetC(GV("window", ref _ic333[219]), "HouseWalkRUN", ref _ic333[220]) is var _t361 && Truthy(_t361) ? _t361 : NewObj(0).V), key_315) is var _t362 && Truthy(_t362) ? _t362 : NewObj(0).V);
add_360 = Fn((V _arrowThis371, int _argc363, V k_369, V v_370, V _a367, V _a368, V[] _rest364) => {
SetK(o_327, k_369, Add((GetK(o_327, k_369) is var _t372 && Truthy(_t372) ? _t372 : ((V)(0D))), ((V)((ToNum(v_370) * ToNum(rk_322))))));
return default;
}, 2, "", true);
Call(add_360, V.Undef, ((V)("tilt")), ((V)(((3.5 * ToNum(GetC(W_19, "DLS", ref _ic333[221]))) * ToNum(Call(S_10, V.Undef, ((V)(sr_329))))))));
Call(add_360, V.Undef, ((V)("pitch")), ((V)((-0.06))));
Call(add_360, V.Undef, ((V)("open")), ((V)(0.32)));
Call(add_360, V.Undef, ((V)("mw")), ((V)((-0.25))));
Call(add_360, V.Undef, ((V)("hap")), ((V)(0.7)));
Call(add_360, V.Undef, ((V)("smile")), ((V)(0.3)));
Call(add_360, V.Undef, ((V)("wide")), ((V)(0.25)));
Call(add_360, V.Undef, ((V)("earL")), ((V)(10D)));
Call(add_360, V.Undef, ((V)("earR")), ((V)((-10D))));
{
foreach (V _k373 in ForInKeys(RX_359)) {
V k_374 = default;
k_374 = _k373;
Call(add_360, V.Undef, k_374, GetK(RX_359, k_374));
}
}
}
{
foreach (V _k375 in ForInKeys(o_327)) {
V k_376 = default;
k_376 = _k375;
SetK(E_317, k_376, Add((GetK(E_317, k_376) is var _t377 && Truthy(_t377) ? _t377 : ((V)(0D))), ((V)((ToNum(GetK(o_327, k_376)) * ToNum(w_318))))));
}
}
fx_331 = V.Null;
now_332 = SetC(st_316, "t", Add((GetC(st_316, "t", ref _ic333[222]) is var _t378 && Truthy(_t378) ? _t378 : ((V)(0D))), ((V)((ToNum(dt_319) * 1000D)))), ref _ic333[223]);
if (Truthy(((GtN(w_318, 0.6) ? V.True : V.False) is var _t379 && !Truthy(_t379) ? _t379 : spd_320))) {
if (Truthy((GetC(P_323, "fx", ref _ic333[224]) is var _t381 && !Truthy(_t381) ? _t381 : (Gt(now_332, (GetC(st_316, "fxAt", ref _ic333[225]) is var _t380 && Truthy(_t380) ? _t380 : ((V)(0D)))) ? V.True : V.False)))) {
SetC(st_316, "fxAt", Add(now_332, ((V)((ToNum(GetI(GetC(P_323, "fx", ref _ic333[226]), 1)) * (0.7 + (ToNum(InvokeC(GV("Math", ref _ic333[227]), "random", ref _mc338[4])) * 0.6)))))), ref _ic333[228]);
fx_331 = GetI(GetC(P_323, "fx", ref _ic333[229]), 0);
}
if (Truthy((GetC(P_323, "dust", ref _ic333[230]) is var _t382 && !Truthy(_t382) ? _t382 : (!GetC(m_328, "land", ref _ic333[231]).IsNullish ? V.True : V.False)))) {
V ld_383 = default;
ld_383 = (GtN(GetC(m_328, "land", ref _ic333[232]), 0.9) ? V.True : V.False);
if (Truthy((ld_383 is var _t384 && !Truthy(_t384) ? _t384 : (!(Truthy(GetC(st_316, "ld", ref _ic333[233]))) ? V.True : V.False)))) {
fx_331 = GetC(P_323, "dust", ref _ic333[234]);
}
SetC(st_316, "ld", ld_383, ref _ic333[235]);
}
if (((GtN(rk_322, 0.5) && !(Truthy(fx_331))) && Gt(now_332, (GetC(st_316, "ruAt", ref _ic333[236]) is var _t385 && Truthy(_t385) ? _t385 : ((V)(0D)))))) {
SetC(st_316, "ruAt", Add(now_332, ((V)(260D))), ref _ic333[237]);
fx_331 = (GetC(P_323, "dust", ref _ic333[238]) is var _t386 && Truthy(_t386) ? _t386 : V.Null);
}
}
return Lit(ref _sh[13], _ln[13], (GetC(m_328, "v", ref _ic333[239]) is var _t387 && Truthy(_t387) ? _t387 : ((V)(1D))), fx_331);
return default;
}, 7, "step", false)).V, ref _ic20[241]);
InvokeC((GetC(GV("window", ref _ic20[242]), "HouseWalkC", ref _ic20[243]) is var _t396 && Truthy(_t396) ? _t396 : Arr()), "forEach", ref _mc397[5], Fn((V _arrowThis395, int _argc388, V f_394, V _a391, V _a392, V _a393, V[] _rest389) => {
return Call(f_394, V.Undef, W_19);
}, 1, "", true));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
