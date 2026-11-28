// house-walk.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_walk_js
    {

        // pos (house-walk.js:6), called directly
        static double H60(double x_26) { return ((x_26 > 0D) ? x_26 : 0D); }
        static readonly IC[] _ic = new IC[86];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
S_10 = GetC(G("Math"), "sin", ref _ic[0]);
C_11 = GetC(G("Math"), "cos", ref _ic[1]);
ab_12 = GetC(G("Math"), "abs", ref _ic[2]);
pos_13 = Fn((V _arrowThis27, int _argc20, V x_26, V _a23, V _a24, V _a25, V[] _rest21) => {
return (GtN(x_26, 0D) ? x_26 : ((V)(0D)));
}, 1, "", true);
pw_14 = Fn((V _arrowThis36, int _argc28, V x_34, V k_35, V _a32, V _a33, V[] _rest29) => {
return ((V)(Pow(ToNum(Call(ab_12, V.Undef, x_34)), ToNum(k_35))));
}, 2, "", true);
jmp_15 = Fn((V _arrowThis46, int _argc37, V p_43, V a_44, V b_45, V _a42, V[] _rest38) => {
double u_47 = 0;
u_47 = ((((ToNum(p_43) / TAU_8) % 1D) + 1D) % 1D);
if ((Gt(((V)(u_47)), a_44) && Lt(((V)(u_47)), b_45))) {
double au_48 = 0;
au_48 = ((u_47 - ToNum(a_44)) / (ToNum(b_45) - ToNum(a_44)));
return NewObj(3).Put("air", Call(S_10, V.Undef, ((V)((PI_9 * au_48))))).Put("au", ((V)(au_48))).Put("gb", ((V)(0D))).V;
}
return NewObj(3).Put("air", ((V)(0D))).Put("au", ((V)((-1D)))).Put("gb", Call(S_10, V.Undef, ((V)((PI_9 * ((((u_47 - ToNum(b_45)) + 1D) % 1D) / ToNum(Add(((V)((1D - ToNum(b_45)))), a_44)))))))).V;
return default;
}, 3, "", true);
G_16 = NewObj(18).Put("trot", NewObj(3).Put("r", ((V)(1D))).Put("dl", ((V)(2D))).Put("f", Fn((V _self49, int _argc50, V p_56, V A_57, V o_58, V _a55, V[] _rest51) => {
V s_59 = default;
if (_self49.IsNullish) _self49 = GlobalV;
s_59 = Call(S_10, V.Undef, p_56);
Set(o_58, "footL", ((V)(((2.6 * ToNum(A_57)) * ToNum(Call(pos_13, V.Undef, s_59))))));
Set(o_58, "footR", ((V)(((2.6 * ToNum(A_57)) * H60((-ToNum(s_59)))))));
Set(o_58, "armL", ((V)(((12D * ToNum(A_57)) * ToNum(s_59)))));
Set(o_58, "armR", ((V)((((-12D) * ToNum(A_57)) * ToNum(s_59)))));
Set(o_58, "tilt", ((V)(((2.2 * ToNum(A_57)) * ToNum(s_59)))));
Set(o_58, "lift", ((V)(((2.6 * ToNum(A_57)) * ToNum(Call(ab_12, V.Undef, s_59))))));
Set(o_58, "sq", ((V)((((0.035 * ToNum(A_57)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_56), ((V)(6D))))) - ((0.02 * ToNum(A_57)) * ToNum(Call(ab_12, V.Undef, s_59)))))));
Set(o_58, "htilt", ((V)((((-2.5) * ToNum(A_57)) * ToNum(s_59)))));
Set(o_58, "pitch", ((V)(0.04)));
Set(o_58, "wag", ((V)((12D * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_56))))))))));
return default;
}, 3, "f", false)).V).Put("waddle", NewObj(3).Put("r", ((V)(0.72))).Put("dl", ((V)(1D))).Put("f", Fn((V _self61, int _argc62, V p_68, V A_69, V o_70, V _a67, V[] _rest63) => {
V s_71 = default;
if (_self61.IsNullish) _self61 = GlobalV;
s_71 = Call(S_10, V.Undef, p_68);
Set(o_70, "tilt", ((V)(((7D * ToNum(A_69)) * ToNum(s_71)))));
Set(o_70, "x", ((V)(((1.1 * ToNum(A_69)) * ToNum(s_71)))));
Set(o_70, "footL", ((V)(((1.9 * ToNum(A_69)) * ToNum(Call(pos_13, V.Undef, s_71))))));
Set(o_70, "footR", ((V)(((1.9 * ToNum(A_69)) * H60((-ToNum(s_71)))))));
Set(o_70, "armL", ((V)(((16D * ToNum(A_69)) + ((8D * ToNum(A_69)) * ToNum(s_71))))));
Set(o_70, "armR", ((V)(((16D * ToNum(A_69)) - ((8D * ToNum(A_69)) * ToNum(s_71))))));
Set(o_70, "lift", ((V)(((1.3 * ToNum(A_69)) * ToNum(Call(ab_12, V.Undef, s_71))))));
Set(o_70, "htilt", ((V)((((-4D) * ToNum(A_69)) * ToNum(s_71)))));
Set(o_70, "sq", ((V)(((0.03 * ToNum(A_69)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_68), ((V)(6D))))))));
return NewObj(1).Put("v", ((V)((0.8 + (0.4 * ToNum(Call(ab_12, V.Undef, s_71))))))).V;
return default;
}, 3, "f", false)).V).Put("hop", NewObj(3).Put("r", ((V)(0.6))).Put("dl", ((V)(2D))).Put("f", Fn((V _self72, int _argc73, V p_79, V A_80, V o_81, V _a78, V[] _rest74) => {
V j_82 = default;
if (_self72.IsNullish) _self72 = GlobalV;
j_82 = Call(jmp_15, V.Undef, p_79, ((V)(0.2)), ((V)(0.8)));
Set(o_81, "lift", ((V)(((14D * ToNum(A_80)) * ToNum(GetC(j_82, "air", ref _ic[3]))))));
Set(o_81, "sq", ((V)((((0.12 * ToNum(A_80)) * ToNum(GetC(j_82, "gb", ref _ic[4]))) - ((0.07 * ToNum(A_80)) * ToNum(GetC(j_82, "air", ref _ic[5])))))));
Set(o_81, "footL", Set(o_81, "footR", ((V)(((2D * ToNum(A_80)) * ToNum(GetC(j_82, "air", ref _ic[6])))))));
Set(o_81, "armL", Set(o_81, "armR", ((V)(((20D * ToNum(A_80)) * ToNum(GetC(j_82, "air", ref _ic[7])))))));
Set(o_81, "pitch", ((V)((GeN(GetC(j_82, "au", ref _ic[10]), 0D) ? ((-0.05) * ToNum(Call(C_11, V.Undef, ((V)((PI_9 * ToNum(GetC(j_82, "au", ref _ic[8])))))))) : (0.03 * ToNum(GetC(j_82, "gb", ref _ic[9])))))));
return NewObj(2).Put("v", ((V)((GeN(GetC(j_82, "au", ref _ic[11]), 0D) ? 1.5 : 0.18)))).Put("land", GetC(j_82, "gb", ref _ic[12])).V;
return default;
}, 3, "f", false)).V).Put("bounce", NewObj(3).Put("r", ((V)(0.7))).Put("dl", ((V)(1.5))).Put("f", Fn((V _self83, int _argc84, V p_90, V A_91, V o_92, V _a89, V[] _rest85) => {
V j_93 = default;
if (_self83.IsNullish) _self83 = GlobalV;
j_93 = Call(jmp_15, V.Undef, p_90, ((V)(0.22)), ((V)(0.78)));
Set(o_92, "lift", ((V)(((12D * ToNum(A_91)) * ToNum(GetC(j_93, "air", ref _ic[13]))))));
Set(o_92, "sq", ((V)((((0.2 * ToNum(A_91)) * ToNum(GetC(j_93, "gb", ref _ic[14]))) - ((0.09 * ToNum(A_91)) * ToNum(GetC(j_93, "air", ref _ic[15])))))));
Set(o_92, "armL", Set(o_92, "armR", ((V)(((18D * ToNum(A_91)) * ToNum(GetC(j_93, "air", ref _ic[16])))))));
Set(o_92, "tilt", ((V)(((3D * ToNum(A_91)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_90))))))))));
Set(o_92, "htilt", ((V)(((2D * ToNum(A_91)) * ToNum(Call(S_10, V.Undef, ((V)(((2D * ToNum(p_90)) + 1D)))))))));
return NewObj(2).Put("v", ((V)((GeN(GetC(j_93, "au", ref _ic[17]), 0D) ? 1.5 : 0.22)))).Put("land", GetC(j_93, "gb", ref _ic[18])).V;
return default;
}, 3, "f", false)).V).Put("float", NewObj(3).Put("r", ((V)(0.42))).Put("dl", ((V)(4D))).Put("f", Fn((V _self94, int _argc95, V p_101, V A_102, V o_103, V _a100, V[] _rest96) => {
V s_104 = default;
if (_self94.IsNullish) _self94 = GlobalV;
s_104 = Call(S_10, V.Undef, p_101);
Set(o_103, "lift", ((V)((3D + ((2.5 * ToNum(A_102)) * ToNum(s_104))))));
Set(o_103, "x", ((V)(((0.8 * ToNum(A_102)) * ToNum(Call(S_10, V.Undef, Add(p_101, ((V)(0.8)))))))));
Set(o_103, "tilt", ((V)(((2.5 * ToNum(A_102)) * ToNum(Call(S_10, V.Undef, Add(p_101, ((V)(0.8)))))))));
Set(o_103, "armL", ((V)((6D + ((7D * ToNum(A_102)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_101)))))))))));
Set(o_103, "armR", ((V)((6D + ((7D * ToNum(A_102)) * ToNum(Call(S_10, V.Undef, ((V)(((2D * ToNum(p_101)) + PI_9))))))))));
Set(o_103, "pitch", ((V)(0.06)));
Set(o_103, "sq", ((V)(((0.025 * ToNum(A_102)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_101))))))))));
return default;
}, 3, "f", false)).V).Put("flutter", NewObj(3).Put("r", ((V)(0.55))).Put("dl", ((V)(5D))).Put("f", Fn((V _self105, int _argc106, V p_112, V A_113, V o_114, V P_115, V[] _rest107) => {
V s_116 = default;
if (_self105.IsNullish) _self105 = GlobalV;
s_116 = Call(S_10, V.Undef, p_112);
Set(o_114, "lift", ((V)((ToNum(A_113) * (9D + (3D * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_112))))))))))));
Set(o_114, "tilt", ((V)(((2D * ToNum(A_113)) * ToNum(s_116)))));
Set(o_114, "pitch", ((V)(0.07)));
Set(o_114, "footL", Set(o_114, "footR", ((V)(0.8))));
if (SEqS(GetC(P_115, "wing", ref _ic[19]), "own")) {
Set(o_114, "armL", ((V)((8D + (5D * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_112)))))))))));
Set(o_114, "armR", ((V)((8D + (5D * ToNum(Call(S_10, V.Undef, ((V)(((2D * ToNum(p_112)) + PI_9))))))))));
} else {
Set(o_114, "armL", Set(o_114, "armR", ((V)((34D + (30D * ToNum(Call(S_10, V.Undef, ((V)((6D * ToNum(p_112))))))))))));
}
Set(o_114, "sq", ((V)(((-0.03) * ToNum(Call(S_10, V.Undef, ((V)((6D * ToNum(p_112))))))))));
return default;
}, 4, "f", false)).V).Put("galumph", NewObj(3).Put("r", ((V)(0.55))).Put("dl", ((V)(1.5))).Put("f", Fn((V _self117, int _argc118, V p_124, V A_125, V o_126, V _a123, V[] _rest119) => {
V j_127 = default;
if (_self117.IsNullish) _self117 = GlobalV;
j_127 = Call(jmp_15, V.Undef, p_124, ((V)(0.3)), ((V)(0.75)));
Set(o_126, "lift", ((V)(((6D * ToNum(A_125)) * ToNum(GetC(j_127, "air", ref _ic[20]))))));
Set(o_126, "sq", ((V)((((0.14 * ToNum(A_125)) * ToNum(GetC(j_127, "gb", ref _ic[21]))) - ((0.04 * ToNum(A_125)) * ToNum(GetC(j_127, "air", ref _ic[22])))))));
Set(o_126, "pitch", ((V)(((0.06 * ToNum(GetC(j_127, "gb", ref _ic[23]))) - (0.08 * ToNum(GetC(j_127, "air", ref _ic[24])))))));
Set(o_126, "armL", Set(o_126, "armR", ((V)((8D + ((16D * ToNum(A_125)) * ToNum(GetC(j_127, "air", ref _ic[25]))))))));
Set(o_126, "wag", ((V)(((18D * ToNum(A_125)) * ToNum(Call(S_10, V.Undef, Add(p_124, ((V)(1.2)))))))));
return NewObj(2).Put("v", ((V)((0.4 + (1.3 * ToNum(GetC(j_127, "air", ref _ic[26]))))))).Put("land", GetC(j_127, "gb", ref _ic[27])).V;
return default;
}, 3, "f", false)).V).Put("shuffle", NewObj(3).Put("r", ((V)(1.35))).Put("dl", ((V)(1D))).Put("f", Fn((V _self128, int _argc129, V p_135, V A_136, V o_137, V _a134, V[] _rest130) => {
V s_138 = default;
if (_self128.IsNullish) _self128 = GlobalV;
s_138 = Call(S_10, V.Undef, p_135);
Set(o_137, "tilt", ((V)(((4.5 * ToNum(A_136)) * ToNum(s_138)))));
Set(o_137, "footL", ((V)(((1.4 * ToNum(A_136)) * ToNum(Call(pos_13, V.Undef, s_138))))));
Set(o_137, "footR", ((V)(((1.4 * ToNum(A_136)) * H60((-ToNum(s_138)))))));
Set(o_137, "lift", ((V)(((1.2 * ToNum(A_136)) * ToNum(Call(ab_12, V.Undef, s_138))))));
Set(o_137, "armL", ((V)(((7D * ToNum(A_136)) * ToNum(s_138)))));
Set(o_137, "armR", ((V)((((-7D) * ToNum(A_136)) * ToNum(s_138)))));
Set(o_137, "htilt", ((V)((((-2D) * ToNum(A_136)) * ToNum(s_138)))));
Set(o_137, "sq", ((V)(((0.02 * ToNum(A_136)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_135), ((V)(4D))))))));
return default;
}, 3, "f", false)).V).Put("stomp", NewObj(3).Put("r", ((V)(0.62))).Put("dl", ((V)(1D))).Put("f", Fn((V _self139, int _argc140, V p_146, V A_147, V o_148, V _a145, V[] _rest141) => {
V s_149 = default;
V c_150 = default;
if (_self139.IsNullish) _self139 = GlobalV;
s_149 = Call(S_10, V.Undef, p_146);
c_150 = Call(pw_14, V.Undef, Call(C_11, V.Undef, p_146), ((V)(8D)));
Set(o_148, "footL", ((V)(((3.4 * ToNum(A_147)) * ToNum(Call(pos_13, V.Undef, s_149))))));
Set(o_148, "footR", ((V)(((3.4 * ToNum(A_147)) * H60((-ToNum(s_149)))))));
Set(o_148, "tilt", ((V)(((4D * ToNum(A_147)) * ToNum(s_149)))));
Set(o_148, "lift", ((V)(((2.6 * ToNum(A_147)) * ToNum(Call(ab_12, V.Undef, s_149))))));
Set(o_148, "sq", ((V)(((0.07 * ToNum(A_147)) * ToNum(c_150)))));
Set(o_148, "armL", ((V)(((16D * ToNum(A_147)) * ToNum(s_149)))));
Set(o_148, "armR", ((V)((((-16D) * ToNum(A_147)) * ToNum(s_149)))));
Set(o_148, "htilt", ((V)((((-3D) * ToNum(A_147)) * ToNum(s_149)))));
Set(o_148, "pitch", ((V)(0.03)));
return NewObj(1).Put("land", c_150).V;
return default;
}, 3, "f", false)).V).Put("prance", NewObj(3).Put("r", ((V)(0.9))).Put("dl", ((V)(1.5))).Put("f", Fn((V _self151, int _argc152, V p_158, V A_159, V o_160, V _a157, V[] _rest153) => {
V s_161 = default;
V k_162 = default;
if (_self151.IsNullish) _self151 = GlobalV;
s_161 = Call(S_10, V.Undef, p_158);
k_162 = Call(pw_14, V.Undef, s_161, ((V)(0.7)));
Set(o_160, "footL", ((V)(((3.4 * ToNum(A_159)) * Pow(ToNum(Call(pos_13, V.Undef, s_161)), 0.7)))));
Set(o_160, "footR", ((V)(((3.4 * ToNum(A_159)) * Pow(H60((-ToNum(s_161))), 0.7)))));
Set(o_160, "lift", ((V)(((3.6 * ToNum(A_159)) * ToNum(k_162)))));
Set(o_160, "armL", ((V)(((20D * ToNum(A_159)) + ((5D * ToNum(A_159)) * ToNum(s_161))))));
Set(o_160, "armR", ((V)(((20D * ToNum(A_159)) - ((5D * ToNum(A_159)) * ToNum(s_161))))));
Set(o_160, "pitch", ((V)((-0.05))));
Set(o_160, "htilt", ((V)(((3D * ToNum(A_159)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_158))))))))));
Set(o_160, "tilt", ((V)(((1.5 * ToNum(A_159)) * ToNum(s_161)))));
Set(o_160, "sq", ((V)((((0.02 * ToNum(A_159)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_158), ((V)(6D))))) - ((0.03 * ToNum(A_159)) * ToNum(k_162))))));
return default;
}, 3, "f", false)).V).Put("skip", NewObj(3).Put("r", ((V)(0.8))).Put("dl", ((V)(2D))).Put("f", Fn((V _self163, int _argc164, V p_170, V A_171, V o_172, V _a169, V[] _rest165) => {
V s_173 = default;
V k_174 = default;
if (_self163.IsNullish) _self163 = GlobalV;
s_173 = Call(S_10, V.Undef, p_170);
k_174 = Call(pw_14, V.Undef, s_173, ((V)(0.6)));
Set(o_172, "lift", ((V)(((6D * ToNum(A_171)) * ToNum(k_174)))));
Set(o_172, "footL", ((V)(((3D * ToNum(A_171)) * ToNum(Call(pos_13, V.Undef, s_173))))));
Set(o_172, "footR", ((V)(((3D * ToNum(A_171)) * H60((-ToNum(s_173)))))));
Set(o_172, "armL", ((V)(((24D * ToNum(A_171)) * ToNum(s_173)))));
Set(o_172, "armR", ((V)((((-24D) * ToNum(A_171)) * ToNum(s_173)))));
Set(o_172, "tilt", ((V)(((3D * ToNum(A_171)) * ToNum(s_173)))));
Set(o_172, "sq", ((V)((((0.06 * ToNum(A_171)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_170), ((V)(8D))))) - ((0.04 * ToNum(A_171)) * ToNum(k_174))))));
Set(o_172, "htilt", ((V)(((3D * ToNum(A_171)) * ToNum(s_173)))));
return default;
}, 3, "f", false)).V).Put("scurry", NewObj(3).Put("r", ((V)(1.9))).Put("dl", ((V)(2.5))).Put("f", Fn((V _self175, int _argc176, V p_182, V A_183, V o_184, V _a181, V[] _rest177) => {
V s_185 = default;
if (_self175.IsNullish) _self175 = GlobalV;
s_185 = Call(S_10, V.Undef, p_182);
Set(o_184, "footL", ((V)(((1.3 * ToNum(A_183)) * ToNum(Call(pos_13, V.Undef, s_185))))));
Set(o_184, "footR", ((V)(((1.3 * ToNum(A_183)) * H60((-ToNum(s_185)))))));
Set(o_184, "lift", ((V)(((1.1 * ToNum(A_183)) * ToNum(Call(ab_12, V.Undef, s_185))))));
Set(o_184, "tilt", ((V)(((1.5 * ToNum(A_183)) * ToNum(s_185)))));
Set(o_184, "armL", ((V)((6D + ((4D * ToNum(A_183)) * ToNum(s_185))))));
Set(o_184, "armR", ((V)((6D - ((4D * ToNum(A_183)) * ToNum(s_185))))));
Set(o_184, "pitch", ((V)(0.06)));
Set(o_184, "sq", ((V)(0.03)));
return NewObj(1).Put("v", ((V)(1.1))).V;
return default;
}, 3, "f", false)).V).Put("plod", NewObj(3).Put("r", ((V)(0.45))).Put("dl", ((V)(0.5))).Put("f", Fn((V _self186, int _argc187, V p_193, V A_194, V o_195, V _a192, V[] _rest188) => {
V s_196 = default;
if (_self186.IsNullish) _self186 = GlobalV;
s_196 = Call(S_10, V.Undef, p_193);
Set(o_195, "footL", ((V)(((1.7 * ToNum(A_194)) * ToNum(Call(pos_13, V.Undef, s_196))))));
Set(o_195, "footR", ((V)(((1.7 * ToNum(A_194)) * H60((-ToNum(s_196)))))));
Set(o_195, "armL", ((V)(((8D * ToNum(A_194)) * (-ToNum(s_196))))));
Set(o_195, "armR", ((V)(((8D * ToNum(A_194)) * ToNum(s_196)))));
Set(o_195, "tilt", ((V)(((2.5 * ToNum(A_194)) * ToNum(s_196)))));
Set(o_195, "lift", ((V)(((0.8 * ToNum(A_194)) * ToNum(Call(ab_12, V.Undef, s_196))))));
Set(o_195, "pitch", ((V)(0.03)));
return NewObj(1).Put("v", ((V)(0.75))).V;
return default;
}, 3, "f", false)).V).Put("crawl", NewObj(3).Put("r", ((V)(0.6))).Put("dl", ((V)(1.5))).Put("f", Fn((V _self197, int _argc198, V p_204, V A_205, V o_206, V _a203, V[] _rest199) => {
V s_207 = default;
if (_self197.IsNullish) _self197 = GlobalV;
s_207 = Call(S_10, V.Undef, p_204);
Set(o_206, "lift", ((V)(((2D * ToNum(A_205)) * ToNum(Call(ab_12, V.Undef, s_207))))));
Set(o_206, "tilt", ((V)(((2.2 * ToNum(A_205)) * ToNum(s_207)))));
Set(o_206, "x", ((V)(((0.6 * ToNum(A_205)) * ToNum(s_207)))));
Set(o_206, "sq", ((V)(((0.04 * ToNum(A_205)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_204))))))))));
Set(o_206, "armL", ((V)((10D + ((12D * ToNum(A_205)) * ToNum(s_207))))));
Set(o_206, "armR", ((V)((10D - ((12D * ToNum(A_205)) * ToNum(s_207))))));
Set(o_206, "footL", ((V)(((1.2 * ToNum(A_205)) * ToNum(Call(pos_13, V.Undef, s_207))))));
Set(o_206, "footR", ((V)(((1.2 * ToNum(A_205)) * H60((-ToNum(s_207)))))));
return default;
}, 3, "f", false)).V).Put("zombie", NewObj(3).Put("r", ((V)(0.5))).Put("dl", ((V)(0.5))).Put("f", Fn((V _self208, int _argc209, V p_215, V A_216, V o_217, V _a214, V[] _rest210) => {
V s_218 = default;
if (_self208.IsNullish) _self208 = GlobalV;
s_218 = Call(S_10, V.Undef, p_215);
Set(o_217, "armL", ((V)((84D + (4D * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_215)))))))))));
Set(o_217, "armR", ((V)((84D + (4D * ToNum(Call(S_10, V.Undef, ((V)(((2D * ToNum(p_215)) + 1D))))))))));
Set(o_217, "htilt", ((V)(((7D * ToNum(A_216)) * ToNum(s_218)))));
Set(o_217, "tilt", ((V)(((5D * ToNum(A_216)) * ToNum(s_218)))));
Set(o_217, "footL", ((V)(((1.1 * ToNum(A_216)) * ToNum(Call(pos_13, V.Undef, s_218))))));
Set(o_217, "footR", ((V)(((1.1 * ToNum(A_216)) * H60((-ToNum(s_218)))))));
Set(o_217, "lift", ((V)(((0.6 * ToNum(A_216)) * ToNum(Call(ab_12, V.Undef, s_218))))));
Set(o_217, "x", ((V)(((0.6 * ToNum(A_216)) * ToNum(s_218)))));
return NewObj(1).Put("v", ((V)(0.7))).V;
return default;
}, 3, "f", false)).V).Put("glide", NewObj(3).Put("r", ((V)(0.4))).Put("dl", ((V)(5D))).Put("f", Fn((V _self219, int _argc220, V p_226, V A_227, V o_228, V _a225, V[] _rest221) => {
V s_229 = default;
if (_self219.IsNullish) _self219 = GlobalV;
s_229 = Call(S_10, V.Undef, p_226);
Set(o_228, "lift", ((V)((3D + ((1.5 * ToNum(A_227)) * ToNum(s_229))))));
Set(o_228, "pitch", ((V)(0.05)));
Set(o_228, "armL", ((V)((10D + (4D * ToNum(Call(S_10, V.Undef, Add(p_226, ((V)(1D))))))))));
Set(o_228, "armR", ((V)((10D + (4D * ToNum(Call(S_10, V.Undef, Add(Add(p_226, ((V)(1D))), ((V)(PI_9))))))))));
Set(o_228, "tilt", ((V)(((1.5 * ToNum(A_227)) * ToNum(Call(S_10, V.Undef, Add(p_226, ((V)(0.6)))))))));
Set(o_228, "sq", ((V)(((0.02 * ToNum(A_227)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_226))))))))));
return default;
}, 3, "f", false)).V).Put("roll", NewObj(3).Put("r", ((V)(0.9))).Put("dl", ((V)(1D))).Put("f", Fn((V _self230, int _argc231, V p_237, V A_238, V o_239, V _a236, V[] _rest232) => {
V s_240 = default;
if (_self230.IsNullish) _self230 = GlobalV;
s_240 = Call(S_10, V.Undef, p_237);
Set(o_239, "tilt", ((V)(((8D * ToNum(A_238)) * ToNum(s_240)))));
Set(o_239, "turn", ((V)(((0.18 * ToNum(A_238)) * ToNum(s_240)))));
Set(o_239, "lift", ((V)(((1.5 * ToNum(A_238)) * ToNum(Call(ab_12, V.Undef, s_240))))));
Set(o_239, "sq", ((V)(((0.03 * ToNum(A_238)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_237), ((V)(4D))))))));
Set(o_239, "armL", ((V)(((10D * ToNum(A_238)) * ToNum(s_240)))));
Set(o_239, "armR", ((V)((((-10D) * ToNum(A_238)) * ToNum(s_240)))));
Set(o_239, "x", ((V)(((0.8 * ToNum(A_238)) * ToNum(s_240)))));
return default;
}, 3, "f", false)).V).Put("strut", NewObj(3).Put("r", ((V)(0.85))).Put("dl", ((V)(1D))).Put("f", Fn((V _self241, int _argc242, V p_248, V A_249, V o_250, V _a247, V[] _rest243) => {
V s_251 = default;
if (_self241.IsNullish) _self241 = GlobalV;
s_251 = Call(S_10, V.Undef, p_248);
Set(o_250, "footL", ((V)(((2.6 * ToNum(A_249)) * ToNum(Call(pos_13, V.Undef, s_251))))));
Set(o_250, "footR", ((V)(((2.6 * ToNum(A_249)) * H60((-ToNum(s_251)))))));
Set(o_250, "lift", ((V)(((1.6 * ToNum(A_249)) * ToNum(Call(ab_12, V.Undef, s_251))))));
Set(o_250, "tilt", ((V)(((2D * ToNum(A_249)) * ToNum(s_251)))));
Set(o_250, "pitch", ((V)((0.02 + ((0.1 * ToNum(A_249)) * ToNum(Call(pos_13, V.Undef, Call(S_10, V.Undef, ((V)((2D * ToNum(p_248))))))))))));
Set(o_250, "armL", ((V)((10D + ((6D * ToNum(A_249)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_248)))))))))));
Set(o_250, "armR", ((V)((10D + ((6D * ToNum(A_249)) * ToNum(Call(S_10, V.Undef, ((V)((2D * ToNum(p_248)))))))))));
Set(o_250, "sq", ((V)(((0.03 * ToNum(A_249)) * ToNum(Call(pw_14, V.Undef, Call(C_11, V.Undef, p_248), ((V)(6D))))))));
return default;
}, 3, "f", false)).V).V;
PROF_17 = NewObj(0).V;
DEF_18 = NewObj(1).Put("g", ((V)("trot"))).V;
W_19 = Set(G("window"), "HouseWalk", NewObj(7).Put("G", G_16).Put("PROF", PROF_17).Put("DLS", ((V)(1D))).Put("def", Fn((V _self252, int _argc253, V key_259, V P_260, V _a257, V _a258, V[] _rest254) => {
if (_self252.IsNullish) _self252 = GlobalV;
SetK(PROF_17, key_259, P_260);
return default;
}, 2, "def", false)).Put("prof", Fn((V _self261, int _argc262, V key_268, V _a265, V _a266, V _a267, V[] _rest263) => {
V P0_269 = default;
if (_self261.IsNullish) _self261 = GlobalV;
key_268 = ((GetC(G("window"), "SQ_ALIAS", ref _ic[28]) is var _t270 && !Truthy(_t270) ? _t270 : GetK(GetC(G("window"), "SQ_ALIAS", ref _ic[29]), key_268)) is var _t271 && Truthy(_t271) ? _t271 : key_268);
P0_269 = (GetK(PROF_17, key_268) is var _t272 && Truthy(_t272) ? _t272 : DEF_18);
return (Truthy(GetC(G("window"), "SquishConfig", ref _ic[32])) ? InvokeC(GetC(G("window"), "SquishConfig", ref _ic[30]), "walkProfile", ref _ic[31], key_268, P0_269) : P0_269);
return default;
}, 1, "prof", false)).Put("period", Fn((V _self273, int _argc274, V key_280, V _a277, V _a278, V _a279, V[] _rest275) => {
V P_281 = default;
V g_282 = default;
if (_self273.IsNullish) _self273 = GlobalV;
P_281 = InvokeC(W_19, "prof", ref _ic[33], key_280);
g_282 = (GetK(G_16, GetC(P_281, "g", ref _ic[34])) is var _t283 && Truthy(_t283) ? _t283 : GetC(G_16, "trot", ref _ic[35]));
return ((V)(((1000D * TAU_8) / ((11D * ToNum(GetC(g_282, "r", ref _ic[36]))) * ToNum((GetC(P_281, "r", ref _ic[37]) is var _t284 && Truthy(_t284) ? _t284 : ((V)(1D))))))));
return default;
}, 1, "period", false)).Put("step", Fn((V _self285, int _argc286, V key_292, V st_293, V E_294, V w_295, V[] _rest287) => {
V rk_299 = default;
V P_300 = default;
V g_301 = default;
double A_302 = 0;
V p_303 = default;
V o_304 = default;
V m_305 = default;
double sr_306 = 0;
double sd_307 = 0;
V fx_308 = default;
V now_309 = default;
V dt_296 = default;
V spd_297 = default;
V spin_298 = default;
if (_self285.IsNullish) _self285 = GlobalV;
dt_296 = (_argc286 > 4 ? _rest287[0] : V.Undef);
spd_297 = (_argc286 > 5 ? _rest287[1] : V.Undef);
spin_298 = (_argc286 > 6 ? _rest287[2] : V.Undef);
key_292 = ((GetC(G("window"), "SQ_ALIAS", ref _ic[38]) is var _t310 && !Truthy(_t310) ? _t310 : GetK(GetC(G("window"), "SQ_ALIAS", ref _ic[39]), key_292)) is var _t311 && Truthy(_t311) ? _t311 : key_292);
rk_299 = Set(st_293, "rk", Add((GetC(st_293, "rk", ref _ic[40]) is var _t312 && Truthy(_t312) ? _t312 : ((V)(0D))), ((V)((((Truthy(GetC(st_293, "run", ref _ic[41])) ? 1D : 0D) - ToNum((GetC(st_293, "rk", ref _ic[42]) is var _t313 && Truthy(_t313) ? _t313 : ((V)(0D))))) * Min(1D, (ToNum(dt_296) * 6D)))))));
P_300 = InvokeC(W_19, "prof", ref _ic[43], key_292);
g_301 = (GetK(G_16, GetC(P_300, "g", ref _ic[44])) is var _t314 && Truthy(_t314) ? _t314 : GetC(G_16, "trot", ref _ic[45]));
A_302 = (ToNum((GetC(P_300, "a", ref _ic[46]) is var _t315 && Truthy(_t315) ? _t315 : ((V)(1D)))) * (1D + (0.28 * ToNum(rk_299))));
Set(st_293, "ph", Add((GetC(st_293, "ph", ref _ic[47]) is var _t316 && Truthy(_t316) ? _t316 : ((V)(0D))), ((V)((((((ToNum(dt_296) * 11D) * ToNum(GetC(g_301, "r", ref _ic[48]))) * ToNum((GetC(P_300, "r", ref _ic[49]) is var _t317 && Truthy(_t317) ? _t317 : ((V)(1D))))) * ToNum((spd_297 is var _t318 && Truthy(_t318) ? _t318 : ((V)(0D))))) * (1D + (0.6 * ToNum(rk_299))))))));
if (LtN(w_295, 0.002)) {
return NewObj(2).Put("v", ((V)(1D))).Put("fx", V.Null).V;
}
p_303 = GetC(st_293, "ph", ref _ic[50]);
o_304 = NewObj(0).V;
m_305 = (InvokeC(g_301, "f", ref _ic[51], p_303, ((V)(A_302)), o_304, P_300) is var _t319 && Truthy(_t319) ? _t319 : NewObj(0).V);
sr_306 = ((ToNum((spin_298 is var _t320 && Truthy(_t320) ? _t320 : ((V)(0D)))) * PI_9) / 180D);
sd_307 = (0.45 + (0.55 * ToNum(Call(ab_12, V.Undef, Call(C_11, V.Undef, ((V)(sr_306)))))));
if (Truthy(GetC(o_304, "tilt", ref _ic[52]))) {
OpSet(o_304, "tilt", 2, ((V)(sd_307)));
}
if (Truthy(GetC(o_304, "x", ref _ic[53]))) {
OpSet(o_304, "x", 2, ((V)(sd_307)));
}
Set(o_304, "tilt", Add((GetC(o_304, "tilt", ref _ic[54]) is var _t321 && Truthy(_t321) ? _t321 : ((V)(0D))), ((V)(((ToNum(GetC(W_19, "DLS", ref _ic[55])) * ToNum((!GetC(P_300, "dl", ref _ic[58]).IsNullish ? GetC(P_300, "dl", ref _ic[56]) : GetC(g_301, "dl", ref _ic[57])))) * ToNum(Call(S_10, V.Undef, ((V)(sr_306)))))))));
if (Truthy(GetC(P_300, "x", ref _ic[59]))) {
{
foreach (V _k322 in ForInKeys(GetC(P_300, "x", ref _ic[60]))) {
V k_323 = default;
k_323 = _k322;
V q_324 = default;
V v_325 = default;
q_324 = GetK(GetC(P_300, "x", ref _ic[61]), k_323);
v_325 = Call(S_10, V.Undef, Add(((V)((ToNum((GetIdx(q_324, 1D) is var _t326 && Truthy(_t326) ? _t326 : ((V)(1D)))) * ToNum(p_303)))), (GetIdx(q_324, 2D) is var _t327 && Truthy(_t327) ? _t327 : ((V)(0D)))));
SetK(o_304, k_323, Add((GetK(o_304, k_323) is var _t328 && Truthy(_t328) ? _t328 : ((V)(0D))), ((V)((ToNum(GetIdx(q_324, 0D)) * ToNum((Truthy(GetIdx(q_324, 3D)) ? Call(ab_12, V.Undef, v_325) : v_325)))))));
}
}
}
if (Truthy(GetC(P_300, "c", ref _ic[62]))) {
{
foreach (V _k329 in ForInKeys(GetC(P_300, "c", ref _ic[63]))) {
V k_330 = default;
k_330 = _k329;
SetK(o_304, k_330, Add((GetK(o_304, k_330) is var _t331 && Truthy(_t331) ? _t331 : ((V)(0D))), GetK(GetC(P_300, "c", ref _ic[64]), k_330)));
}
}
}
if (Truthy(GetC(P_300, "m", ref _ic[65]))) {
{
foreach (V _k332 in ForInKeys(GetC(P_300, "m", ref _ic[66]))) {
V k_333 = default;
k_333 = _k332;
if (!GetK(o_304, k_333).IsNullish) {
OpSetK(o_304, k_333, 2, GetK(GetC(P_300, "m", ref _ic[67]), k_333));
}
}
}
}
if (GtN(rk_299, 0.01)) {
V RX_334 = default;
V add_335 = default;
RX_334 = (GetK((GetC(G("window"), "HouseWalkRUN", ref _ic[68]) is var _t336 && Truthy(_t336) ? _t336 : NewObj(0).V), key_292) is var _t337 && Truthy(_t337) ? _t337 : NewObj(0).V);
add_335 = Fn((V _arrowThis346, int _argc338, V k_344, V v_345, V _a342, V _a343, V[] _rest339) => {
SetK(o_304, k_344, Add((GetK(o_304, k_344) is var _t347 && Truthy(_t347) ? _t347 : ((V)(0D))), ((V)((ToNum(v_345) * ToNum(rk_299))))));
return default;
}, 2, "", true);
Call(add_335, V.Undef, ((V)("tilt")), ((V)(((3.5 * ToNum(GetC(W_19, "DLS", ref _ic[69]))) * ToNum(Call(S_10, V.Undef, ((V)(sr_306))))))));
Call(add_335, V.Undef, ((V)("pitch")), ((V)((-0.06))));
Call(add_335, V.Undef, ((V)("open")), ((V)(0.32)));
Call(add_335, V.Undef, ((V)("mw")), ((V)((-0.25))));
Call(add_335, V.Undef, ((V)("hap")), ((V)(0.7)));
Call(add_335, V.Undef, ((V)("smile")), ((V)(0.3)));
Call(add_335, V.Undef, ((V)("wide")), ((V)(0.25)));
Call(add_335, V.Undef, ((V)("earL")), ((V)(10D)));
Call(add_335, V.Undef, ((V)("earR")), ((V)((-10D))));
{
foreach (V _k348 in ForInKeys(RX_334)) {
V k_349 = default;
k_349 = _k348;
Call(add_335, V.Undef, k_349, GetK(RX_334, k_349));
}
}
}
{
foreach (V _k350 in ForInKeys(o_304)) {
V k_351 = default;
k_351 = _k350;
SetK(E_294, k_351, Add((GetK(E_294, k_351) is var _t352 && Truthy(_t352) ? _t352 : ((V)(0D))), ((V)((ToNum(GetK(o_304, k_351)) * ToNum(w_295))))));
}
}
fx_308 = V.Null;
now_309 = Set(st_293, "t", Add((GetC(st_293, "t", ref _ic[70]) is var _t353 && Truthy(_t353) ? _t353 : ((V)(0D))), ((V)((ToNum(dt_296) * 1000D)))));
if (Truthy(((GtN(w_295, 0.6) ? V.True : V.False) is var _t354 && !Truthy(_t354) ? _t354 : spd_297))) {
if (Truthy((GetC(P_300, "fx", ref _ic[71]) is var _t356 && !Truthy(_t356) ? _t356 : (Gt(now_309, (GetC(st_293, "fxAt", ref _ic[72]) is var _t355 && Truthy(_t355) ? _t355 : ((V)(0D)))) ? V.True : V.False)))) {
Set(st_293, "fxAt", Add(now_309, ((V)((ToNum(GetIdx(GetC(P_300, "fx", ref _ic[73]), 1D)) * (0.7 + (ToNum(InvokeC(G("Math"), "random", ref _ic[74])) * 0.6)))))));
fx_308 = GetIdx(GetC(P_300, "fx", ref _ic[75]), 0D);
}
if (Truthy((GetC(P_300, "dust", ref _ic[76]) is var _t357 && !Truthy(_t357) ? _t357 : (!GetC(m_305, "land", ref _ic[77]).IsNullish ? V.True : V.False)))) {
V ld_358 = default;
ld_358 = (GtN(GetC(m_305, "land", ref _ic[78]), 0.9) ? V.True : V.False);
if (Truthy((ld_358 is var _t359 && !Truthy(_t359) ? _t359 : (!(Truthy(GetC(st_293, "ld", ref _ic[79]))) ? V.True : V.False)))) {
fx_308 = GetC(P_300, "dust", ref _ic[80]);
}
Set(st_293, "ld", ld_358);
}
if (((GtN(rk_299, 0.5) && !(Truthy(fx_308))) && Gt(now_309, (GetC(st_293, "ruAt", ref _ic[81]) is var _t360 && Truthy(_t360) ? _t360 : ((V)(0D)))))) {
Set(st_293, "ruAt", Add(now_309, ((V)(260D))));
fx_308 = (GetC(P_300, "dust", ref _ic[82]) is var _t361 && Truthy(_t361) ? _t361 : V.Null);
}
}
return NewObj(2).Put("v", (GetC(m_305, "v", ref _ic[83]) is var _t362 && Truthy(_t362) ? _t362 : ((V)(1D)))).Put("fx", fx_308).V;
return default;
}, 7, "step", false)).V);
InvokeC((GetC(G("window"), "HouseWalkC", ref _ic[84]) is var _t371 && Truthy(_t371) ? _t371 : Arr()), "forEach", ref _ic[85], Fn((V _arrowThis370, int _argc363, V f_369, V _a366, V _a367, V _a368, V[] _rest364) => {
return Call(f_369, V.Undef, W_19);
}, 1, "", true));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
