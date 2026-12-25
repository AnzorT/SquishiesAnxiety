// house-b-c.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_b_c_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(6);
_mc = NewMC(2);
_sh = new Shape[161];
_ln = new string[][] {
new string[] { "curl", "sqz" },
new string[] { "fc", "tk" },
new string[] { "wag", "tongue", "earL", "earR" },
new string[] { "fc", "tk" },
new string[] { "curl", "close" },
new string[] { "fc", "tk" },
new string[] { "wag", "sqz" },
new string[] { "fc", "tk" },
new string[] { "lift", "hap" },
new string[] { "fc", "tk" },
new string[] { "puff" },
new string[] { "fc", "tk" },
new string[] { "blush", "sqz" },
new string[] { "fc", "tk" },
new string[] { "earL", "earR" },
new string[] { "fc", "tk" },
new string[] { "htilt", "close" },
new string[] { "fc", "tk" },
new string[] { "wag" },
new string[] { "fc", "tk" },
new string[] { "puff" },
new string[] { "fc", "tk" },
new string[] { "glow" },
new string[] { "fc", "tk" },
new string[] { "puff" },
new string[] { "fc", "tk" },
new string[] { "glow" },
new string[] { "fc", "tk" },
new string[] { "zap" },
new string[] { "fc", "tk" },
new string[] { "sq" },
new string[] { "fc", "tk" },
new string[] { "puff" },
new string[] { "fc", "tk" },
new string[] { "earL", "earR" },
new string[] { "fc", "tk" },
new string[] { "spout", "glow" },
new string[] { "fc", "tk" },
new string[] { "sq" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "turn" },
new string[] { "fc", "tk" },
new string[] { "fw" },
new string[] { "fc", "tk" },
new string[] { "split" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "chb" },
new string[] { "fc", "tk" },
new string[] { "slurp" },
new string[] { "fc", "tk" },
new string[] { "sqz", "blush" },
new string[] { "fc", "tk" },
new string[] { "armL", "armR" },
new string[] { "fc", "tk" },
new string[] { "sq" },
new string[] { "fc", "tk" },
new string[] { "wag" },
new string[] { "fc", "tk" },
new string[] { "open" },
new string[] { "fc", "tk" },
new string[] { "blo", "puff" },
new string[] { "fc", "tk" },
new string[] { "nk" },
new string[] { "fc", "tk" },
new string[] { "osp", "ow" },
new string[] { "fc", "tk" },
new string[] { "tlf" },
new string[] { "fc", "tk" },
new string[] { "glow", "hsw" },
new string[] { "fc", "tk" },
new string[] { "crw" },
new string[] { "fc", "tk" },
new string[] { "pp" },
new string[] { "fc", "tk" },
new string[] { "stw" },
new string[] { "fc", "tk" },
new string[] { "sqz", "mw" },
new string[] { "fc", "tk" },
new string[] { "fzz" },
new string[] { "fc", "tk" },
new string[] { "sdj" },
new string[] { "fc", "tk" },
new string[] { "blush", "lfl" },
new string[] { "fc", "tk" },
new string[] { "wsp", "brf", "crw" },
new string[] { "fc", "tk" },
new string[] { "wfl" },
new string[] { "fc", "tk" },
new string[] { "earL", "earR" },
new string[] { "fc", "tk" },
new string[] { "earL", "earR", "blush" },
new string[] { "fc", "tk" },
new string[] { "tfl", "wfl" },
new string[] { "fc", "tk" },
new string[] { "mfl" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "tfl" },
new string[] { "fc", "tk" },
new string[] { "earL", "earR" },
new string[] { "fc", "tk" },
new string[] { "cb" },
new string[] { "fc", "tk" },
new string[] { "blm" },
new string[] { "fc", "tk" },
new string[] { "flL", "flR" },
new string[] { "fc", "tk" },
new string[] { "gho", "flr" },
new string[] { "fc", "tk" },
new string[] { "wfl", "wsp" },
new string[] { "fc", "tk" },
new string[] { "fzz" },
new string[] { "fc", "tk" },
new string[] { "earL", "earR" },
new string[] { "fc", "tk" },
new string[] { "jig" },
new string[] { "fc", "tk" },
new string[] { "cfl" },
new string[] { "fc", "tk" },
new string[] { "wsp", "wfl" },
new string[] { "fc", "tk" },
new string[] { "glo", "gwh" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "sq" },
new string[] { "fc", "tk" },
new string[] { "sq" },
new string[] { "fc", "tk" },
new string[] { "sq" },
new string[] { "fc", "tk" },
new string[] { "puff" },
new string[] { "fc", "tk" },
new string[] { "blush" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "armL", "armR" },
new string[] { "fc", "tk" },
new string[] { "sq" },
new string[] { "fc", "tk" },
new string[] { "curl" },
new string[] { "fc", "tk" },
new string[] { "armL", "armR" },
new string[] { "fc", "tk" },
new string[] { "sqz" },
new string[] { "fc", "tk" },
new string[] { "armL", "hLy" },
new string[] { "fc", "tk" },
new string[] { "tb" }
};
SetC(G("window"), "HouseCreatures", (GetC(G("window"), "HouseCreatures", ref _ic[0]) is var _t1 && Truthy(_t1) ? _t1 : Arr()), ref _ic[1]);
PushC(GetC(G("window"), "HouseCreatures", ref _ic[5]), ref _mc[1], Fn((V _self2, int _argc3, V H_9, V _a6, V _a7, V _a8, V[] _rest4) => {
MC[] _mc31 = _mc;
V bBuild_10 = default;
V PROF_11 = default;
V o_12 = default;
V TBC_13 = default;
V C_14 = default;
if (_self2.IsNullish) _self2 = GlobalV;
{ V _t15 = H_9;
if (_t15.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t15));
{ V _t16 = Get(_t15, "bBuild");
bBuild_10 = _t16; }
{ V _t17 = Get(_t15, "PROF");
PROF_11 = _t17; }
{ V _t18 = Get(_t15, "o");
o_12 = _t18; } }
TBC_13 = Arr(((V)("#5fb8e8")), ((V)("#7cc35a")), ((V)("#ff8fa8")), ((V)("#ffcc3a")), ((V)("#b98ae8")), ((V)("#ff8a4a")));
C_14 = NewObj(80).Put("mittens", Lit(ref _sh[1], _ln[1], ((V)("fish")), Lit(ref _sh[0], _ln[0], ((V)(0.8)), ((V)(0.6))))).Put("biscuit", Lit(ref _sh[3], _ln[3], ((V)("boot")), Lit(ref _sh[2], _ln[2], ((V)(30D)), ((V)(0.6)), ((V)((-16D))), ((V)((-16D)))))).Put("prickle", Lit(ref _sh[5], _ln[5], ((V)("crab")), Lit(ref _sh[4], _ln[4], ((V)(1D)), ((V)(1D))))).Put("truffle", Lit(ref _sh[7], _ln[7], ((V)("boot")), Lit(ref _sh[6], _ln[6], ((V)(24D)), ((V)(0.5))))).Put("ribbit", Lit(ref _sh[9], _ln[9], ((V)("crab")), Lit(ref _sh[8], _ln[8], ((V)(3D)), ((V)(1D))))).Put("nibbles", Lit(ref _sh[11], _ln[11], ((V)("nut")), Lit(ref _sh[10], _ln[10], ((V)(1D))))).Put("quill", Lit(ref _sh[13], _ln[13], ((V)("leaf")), Lit(ref _sh[12], _ln[12], ((V)(1D)), ((V)(0.6))))).Put("poppy", Lit(ref _sh[15], _ln[15], ((V)("carrot")), Lit(ref _sh[14], _ln[14], ((V)((-20D))), ((V)((-20D)))))).Put("duchess", Lit(ref _sh[17], _ln[17], ((V)("fish")), Lit(ref _sh[16], _ln[16], ((V)(10D)), ((V)(0.6))))).Put("mamapaws", Lit(ref _sh[19], _ln[19], ((V)("bone")), Lit(ref _sh[18], _ln[18], ((V)(22D))))).Put("nimbo", Lit(ref _sh[21], _ln[21], ((V)("drop")), Lit(ref _sh[20], _ln[20], ((V)(0.7))))).Put("lumi", Lit(ref _sh[23], _ln[23], ((V)("star")), Lit(ref _sh[22], _ln[22], ((V)(1D))))).Put("bubbly", Lit(ref _sh[25], _ln[25], ((V)("bubble")), Lit(ref _sh[24], _ln[24], ((V)(0.6))))).Put("twinkle", Lit(ref _sh[27], _ln[27], ((V)("star")), Lit(ref _sh[26], _ln[26], ((V)(1D))))).Put("zappi", Lit(ref _sh[29], _ln[29], ((V)("bolt")), Lit(ref _sh[28], _ln[28], ((V)(1D))))).Put("plip", Lit(ref _sh[31], _ln[31], ((V)("drop")), Lit(ref _sh[30], _ln[30], ((V)((-0.16)))))).Put("breeze", Lit(ref _sh[33], _ln[33], ((V)("leaf")), Lit(ref _sh[32], _ln[32], ((V)(0.7))))).Put("dusty", Lit(ref _sh[35], _ln[35], ((V)("flower")), Lit(ref _sh[34], _ln[34], ((V)((-14D))), ((V)(14D))))).Put("aurora", Lit(ref _sh[37], _ln[37], ((V)("fish")), Lit(ref _sh[36], _ln[36], ((V)(1D)), ((V)(0.8))))).Put("mallow", Lit(ref _sh[39], _ln[39], ((V)("candy")), Lit(ref _sh[38], _ln[38], ((V)((-0.2)))))).Put("bao", Lit(ref _sh[41], _ln[41], ((V)("cup")), Lit(ref _sh[40], _ln[40], ((V)(0.8))))).Put("dunkie", Lit(ref _sh[43], _ln[43], ((V)("cup")), Lit(ref _sh[42], _ln[42], ((V)(0.4))))).Put("frybo", Lit(ref _sh[45], _ln[45], ((V)("ketchup")), Lit(ref _sh[44], _ln[44], ((V)(1D))))).Put("bunbun", Lit(ref _sh[47], _ln[47], ((V)("cheese")), Lit(ref _sh[46], _ln[46], ((V)(0.8))))).Put("choco", Lit(ref _sh[49], _ln[49], ((V)("nut")), Lit(ref _sh[48], _ln[48], ((V)(0.8))))).Put("scoop", Lit(ref _sh[51], _ln[51], ((V)("cherry")), Lit(ref _sh[50], _ln[50], ((V)(1D))))).Put("boba", Lit(ref _sh[53], _ln[53], ((V)("cup")), Lit(ref _sh[52], _ln[52], ((V)(0.8))))).Put("chefbun", Lit(ref _sh[55], _ln[55], ((V)("fish")), Lit(ref _sh[54], _ln[54], ((V)(0.7)), ((V)(0.6))))).Put("pip", Lit(ref _sh[57], _ln[57], ((V)("fish")), Lit(ref _sh[56], _ln[56], ((V)(100D)), ((V)(100D))))).Put("jelli", Lit(ref _sh[59], _ln[59], ((V)("bubble")), Lit(ref _sh[58], _ln[58], ((V)((-0.18)))))).Put("finn", Lit(ref _sh[61], _ln[61], ((V)("star")), Lit(ref _sh[60], _ln[60], ((V)(30D))))).Put("sealy", Lit(ref _sh[63], _ln[63], ((V)("fish")), Lit(ref _sh[62], _ln[62], ((V)(0.6))))).Put("puff", Lit(ref _sh[65], _ln[65], ((V)("shell")), Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D))))).Put("shelly", Lit(ref _sh[67], _ln[67], ((V)("leaf")), Lit(ref _sh[66], _ln[66], ((V)(1D))))).Put("octo", Lit(ref _sh[69], _ln[69], ((V)("crab")), Lit(ref _sh[68], _ln[68], ((V)(1D)), ((V)(1D))))).Put("marina", Lit(ref _sh[71], _ln[71], ((V)("pearl")), Lit(ref _sh[70], _ln[70], ((V)(0.8))))).Put("pearl", Lit(ref _sh[73], _ln[73], ((V)("star")), Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)(0.6))))).Put("pina", Lit(ref _sh[75], _ln[75], ((V)("fish")), Lit(ref _sh[74], _ln[74], ((V)(1D))))).Put("avo", Lit(ref _sh[77], _ln[77], ((V)("boot")), Lit(ref _sh[76], _ln[76], ((V)(0.6))))).Put("berri", Lit(ref _sh[79], _ln[79], ((V)("berry")), Lit(ref _sh[78], _ln[78], ((V)(1D))))).Put("lemmy", Lit(ref _sh[81], _ln[81], ((V)("fish")), Lit(ref _sh[80], _ln[80], ((V)(1D)), ((V)(0.4))))).Put("kiwi", Lit(ref _sh[83], _ln[83], ((V)("leaf")), Lit(ref _sh[82], _ln[82], ((V)(1D))))).Put("melo", Lit(ref _sh[85], _ln[85], ((V)("fish")), Lit(ref _sh[84], _ln[84], ((V)(1D))))).Put("peachy", Lit(ref _sh[87], _ln[87], ((V)("flower")), Lit(ref _sh[86], _ln[86], ((V)(1D)), ((V)(0.8))))).Put("pitaya", Lit(ref _sh[89], _ln[89], ((V)("fish")), Lit(ref _sh[88], _ln[88], ((V)(1D)), ((V)(1D)), ((V)(1D))))).Put("tutti", Lit(ref _sh[91], _ln[91], ((V)("cherry")), Lit(ref _sh[90], _ln[90], ((V)(1D))))).Put("kiko", Lit(ref _sh[93], _ln[93], ((V)("nut")), Lit(ref _sh[92], _ln[92], ((V)((-14D))), ((V)((-14D)))))).Put("teddy", Lit(ref _sh[95], _ln[95], ((V)("fish")), Lit(ref _sh[94], _ln[94], ((V)((-10D))), ((V)((-10D))), ((V)(0.6))))).Put("hoot", Lit(ref _sh[97], _ln[97], ((V)("leaf")), Lit(ref _sh[96], _ln[96], ((V)(1D)), ((V)(1D))))).Put("leo", Lit(ref _sh[99], _ln[99], ((V)("fish")), Lit(ref _sh[98], _ln[98], ((V)(1D))))).Put("panko", Lit(ref _sh[101], _ln[101], ((V)("bamboo")), Lit(ref _sh[100], _ln[100], ((V)(0.7))))).Put("acorn", Lit(ref _sh[103], _ln[103], ((V)("acorn")), Lit(ref _sh[102], _ln[102], ((V)(1D))))).Put("fawn", Lit(ref _sh[105], _ln[105], ((V)("apple")), Lit(ref _sh[104], _ln[104], ((V)((-18D))), ((V)((-18D)))))).Put("moss", Lit(ref _sh[107], _ln[107], ((V)("leaf")), Lit(ref _sh[106], _ln[106], ((V)(1D))))).Put("sprout", Lit(ref _sh[109], _ln[109], ((V)("drop")), Lit(ref _sh[108], _ln[108], ((V)(1D))))).Put("hana", Lit(ref _sh[111], _ln[111], ((V)("carrot")), Lit(ref _sh[110], _ln[110], ((V)(1D)), ((V)(1D))))).Put("boo", Lit(ref _sh[113], _ln[113], ((V)("boot")), Lit(ref _sh[112], _ln[112], ((V)(0.4)), ((V)(1D))))).Put("pixie", Lit(ref _sh[115], _ln[115], ((V)("flower")), Lit(ref _sh[114], _ln[114], ((V)(1D)), ((V)(0.6))))).Put("floof", Lit(ref _sh[117], _ln[117], ((V)("snow")), Lit(ref _sh[116], _ln[116], ((V)(1D))))).Put("unibun", Lit(ref _sh[119], _ln[119], ((V)("rainbow")), Lit(ref _sh[118], _ln[118], ((V)((-14D))), ((V)((-14D)))))).Put("gumdrop", Lit(ref _sh[121], _ln[121], ((V)("candy")), Lit(ref _sh[120], _ln[120], ((V)(1D))))).Put("ember", Lit(ref _sh[123], _ln[123], ((V)("fire")), Lit(ref _sh[122], _ln[122], ((V)(1D))))).Put("drako", Lit(ref _sh[125], _ln[125], ((V)("fish")), Lit(ref _sh[124], _ln[124], ((V)(1D)), ((V)(1D))))).Put("jinni", Lit(ref _sh[127], _ln[127], ((V)("star")), Lit(ref _sh[126], _ln[126], ((V)(1D)), ((V)(1D))))).Put("cuppy", Lit(ref _sh[129], _ln[129], ((V)("cherry")), Lit(ref _sh[128], _ln[128], ((V)(0.8))))).Put("chip", Lit(ref _sh[131], _ln[131], ((V)("cup")), Lit(ref _sh[130], _ln[130], ((V)(0.7))))).Put("twisty", Lit(ref _sh[133], _ln[133], ((V)("cheese")), Lit(ref _sh[132], _ln[132], ((V)(0.6))))).Put("crois", Lit(ref _sh[135], _ln[135], ((V)("cup")), Lit(ref _sh[134], _ln[134], ((V)(0.6))))).Put("maca", Lit(ref _sh[137], _ln[137], ((V)("berry")), Lit(ref _sh[136], _ln[136], ((V)((-0.14)))))).Put("puddi", Lit(ref _sh[139], _ln[139], ((V)("cherry")), Lit(ref _sh[138], _ln[138], ((V)((-0.16)))))).Put("mochi", Lit(ref _sh[141], _ln[141], ((V)("berry")), Lit(ref _sh[140], _ln[140], ((V)((-0.2)))))).Put("cakey", Lit(ref _sh[143], _ln[143], ((V)("cake")), Lit(ref _sh[142], _ln[142], ((V)(0.6))))).Put("sugarplum", Lit(ref _sh[145], _ln[145], ((V)("crown")), Lit(ref _sh[144], _ln[144], ((V)(0.8))))).Put("gourdy", Lit(ref _sh[147], _ln[147], ((V)("boot")), Lit(ref _sh[146], _ln[146], ((V)(0.7))))).Put("batty", Lit(ref _sh[149], _ln[149], ((V)("moon")), Lit(ref _sh[148], _ln[148], ((V)(90D)), ((V)(90D))))).Put("kernel", Lit(ref _sh[151], _ln[151], ((V)("candy")), Lit(ref _sh[150], _ln[150], ((V)((-0.18)))))).Put("hexie", Lit(ref _sh[153], _ln[153], ((V)("fish")), Lit(ref _sh[152], _ln[152], ((V)(0.7))))).Put("mumbles", Lit(ref _sh[155], _ln[155], ((V)("boot")), Lit(ref _sh[154], _ln[154], ((V)(100D)), ((V)(100D))))).Put("hocus", Lit(ref _sh[157], _ln[157], ((V)("star")), Lit(ref _sh[156], _ln[156], ((V)(0.6))))).Put("countsquishula", Lit(ref _sh[159], _ln[159], ((V)("cherry")), Lit(ref _sh[158], _ln[158], ((V)(120D)), ((V)((-10D)))))).V;
InvokeC(Object_keys(PROF_11), "forEach", ref _mc31[0], Fn((V _arrowThis27, int _argc19, V k_25, V i_26, V _a23, V _a24, V[] _rest20) => {
IC[] _ic30 = _ic;
V X_28 = default;
X_28 = Object_assign(Lit(ref _sh[160], _ln[160], GetIdx(TBC_13, (ToNum(i_26) % ToNum(GetLen(TBC_13))))), (GetK(C_14, k_25) is var _t29 && Truthy(_t29) ? _t29 : NewObj(0).V));
if (Truthy(GetC(X_28, "tk", ref _ic30[2]))) {
SetC(X_28, "tk", Call(o_12, V.Undef, GetC(X_28, "tk", ref _ic30[3])), ref _ic30[4]);
}
Call(bBuild_10, V.Undef, k_25, X_28);
return default;
}, 2, "", true));
return default;
}, 1, "", false));
        }
    }
}
