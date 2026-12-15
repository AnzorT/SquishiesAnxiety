// house-walk-c.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_walk_c_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(8);
_mc = NewMC(2);
_sh = new Shape[134];
_ln = new string[][] {
new string[] { "wag" },
new string[] { "g", "x" },
new string[] { "wag" },
new string[] { "hap", "smile", "open", "tongue" },
new string[] { "g", "a", "r", "x", "c" },
new string[] { "g", "a" },
new string[] { "wag" },
new string[] { "g", "a", "x" },
new string[] { "g", "a" },
new string[] { "g", "a", "r" },
new string[] { "g", "a", "r" },
new string[] { "g" },
new string[] { "g", "a" },
new string[] { "wag" },
new string[] { "close" },
new string[] { "g", "a", "x", "c" },
new string[] { "smile" },
new string[] { "g", "a", "r", "c" },
new string[] { "g", "fx" },
new string[] { "x" },
new string[] { "g", "a", "x" },
new string[] { "g", "fx" },
new string[] { "glow" },
new string[] { "g", "a", "sm", "x", "fx" },
new string[] { "zap" },
new string[] { "g", "r", "x", "fx" },
new string[] { "g", "a", "fx" },
new string[] { "puff" },
new string[] { "g", "a", "x" },
new string[] { "g", "a", "wing" },
new string[] { "wag" },
new string[] { "g", "r", "x" },
new string[] { "g" },
new string[] { "g", "a", "fx" },
new string[] { "g", "sm" },
new string[] { "fw" },
new string[] { "g", "x" },
new string[] { "split" },
new string[] { "g", "a", "x" },
new string[] { "g", "a", "sm" },
new string[] { "chb" },
new string[] { "g", "a", "x" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "sq" },
new string[] { "g", "r", "x" },
new string[] { "g" },
new string[] { "g", "a" },
new string[] { "armL", "armR" },
new string[] { "g", "a", "x" },
new string[] { "nk" },
new string[] { "nk" },
new string[] { "g", "c", "x" },
new string[] { "nk" },
new string[] { "nk" },
new string[] { "g", "c", "x" },
new string[] { "ow" },
new string[] { "g", "c" },
new string[] { "tsw" },
new string[] { "tun" },
new string[] { "g", "a", "x", "c" },
new string[] { "hsw", "fflap" },
new string[] { "g", "x" },
new string[] { "crw" },
new string[] { "g", "a", "r", "x" },
new string[] { "prw" },
new string[] { "g", "a", "x" },
new string[] { "stw" },
new string[] { "g", "x" },
new string[] { "g", "a" },
new string[] { "fzz" },
new string[] { "g", "x" },
new string[] { "sdj" },
new string[] { "g", "sm", "x" },
new string[] { "lfl" },
new string[] { "g", "a", "x" },
new string[] { "wfl" },
new string[] { "brf" },
new string[] { "g", "a", "x", "c" },
new string[] { "wfl" },
new string[] { "g", "a", "wing", "c", "fx" },
new string[] { "wag" },
new string[] { "g", "x" },
new string[] { "g", "a" },
new string[] { "wfl" },
new string[] { "g", "sm", "x" },
new string[] { "tsw", "msh" },
new string[] { "pitch" },
new string[] { "g", "a", "x", "c" },
new string[] { "g", "a", "r" },
new string[] { "tsw", "tfl" },
new string[] { "g", "a", "r", "x" },
new string[] { "g", "a" },
new string[] { "cb" },
new string[] { "g", "a", "x" },
new string[] { "lfl", "stw" },
new string[] { "g", "a", "x" },
new string[] { "tw" },
new string[] { "g", "a", "x" },
new string[] { "flr" },
new string[] { "flr" },
new string[] { "g", "x", "c" },
new string[] { "wfl" },
new string[] { "g", "wing", "c", "fx" },
new string[] { "fzz" },
new string[] { "g", "a", "x", "dust" },
new string[] { "g", "fx" },
new string[] { "jig" },
new string[] { "g", "a", "x" },
new string[] { "wfl", "cfl" },
new string[] { "g", "x" },
new string[] { "tsw", "wfl" },
new string[] { "g", "a", "x", "dust" },
new string[] { "gwh" },
new string[] { "g", "x" },
new string[] { "g", "a" },
new string[] { "g", "a", "sm" },
new string[] { "g", "a", "sm" },
new string[] { "g", "a", "sm" },
new string[] { "g", "a" },
new string[] { "g", "a", "r" },
new string[] { "g" },
new string[] { "g", "a" },
new string[] { "g" },
new string[] { "g" },
new string[] { "g", "sm" },
new string[] { "g", "a", "r" },
new string[] { "wag" },
new string[] { "g", "a", "x" },
new string[] { "g" },
new string[] { "g", "fx" },
new string[] { "pitch" },
new string[] { "g", "c" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc30 = _mc;
IC[] _ic28 = _ic;
V add_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
add_8 = Fn((V _arrowThis16, int _argc9, V W_15, V _a12, V _a13, V _a14, V[] _rest10) => {
V d_17 = default;
d_17 = Fn((V _arrowThis26, int _argc18, V k_24, V P_25, V _a22, V _a23, V[] _rest19) => {
MC[] _mc27 = _mc;
return InvokeC(W_15, "def", ref _mc27[0], k_24, P_25);
}, 2, "", true);
Call(d_17, V.Undef, ((V)("mittens")), Lit(ref _sh[1], _ln[1], ((V)("trot")), Lit(ref _sh[0], _ln[0], Arr(((V)(10D)), ((V)(2D))))));
Call(d_17, V.Undef, ((V)("biscuit")), Lit(ref _sh[4], _ln[4], ((V)("trot")), ((V)(1.15)), ((V)(1.1)), Lit(ref _sh[2], _ln[2], Arr(((V)(24D)), ((V)(2D)))), Lit(ref _sh[3], _ln[3], ((V)(0.5)), ((V)(1D)), ((V)(0.3)), ((V)(0.4)))));
Call(d_17, V.Undef, ((V)("prickle")), Lit(ref _sh[5], _ln[5], ((V)("scurry")), ((V)(1D))));
Call(d_17, V.Undef, ((V)("truffle")), Lit(ref _sh[7], _ln[7], ((V)("trot")), ((V)(0.9)), Lit(ref _sh[6], _ln[6], Arr(((V)(16D)), ((V)(2D))))));
Call(d_17, V.Undef, ((V)("ribbit")), Lit(ref _sh[8], _ln[8], ((V)("hop")), ((V)(1.2))));
Call(d_17, V.Undef, ((V)("nibbles")), Lit(ref _sh[9], _ln[9], ((V)("scurry")), ((V)(1.1)), ((V)(1.1))));
Call(d_17, V.Undef, ((V)("quill")), Lit(ref _sh[10], _ln[10], ((V)("waddle")), ((V)(0.8)), ((V)(0.9))));
Call(d_17, V.Undef, ((V)("waffles")), Lit(ref _sh[11], _ln[11], ((V)("trot"))));
Call(d_17, V.Undef, ((V)("poppy")), Lit(ref _sh[12], _ln[12], ((V)("hop")), ((V)(1D))));
Call(d_17, V.Undef, ((V)("duchess")), Lit(ref _sh[15], _ln[15], ((V)("prance")), ((V)(1D)), Lit(ref _sh[13], _ln[13], Arr(((V)(12D)), ((V)(1D)))), Lit(ref _sh[14], _ln[14], ((V)(0.3)))));
Call(d_17, V.Undef, ((V)("mamapaws")), Lit(ref _sh[17], _ln[17], ((V)("waddle")), ((V)(0.7)), ((V)(0.85)), Lit(ref _sh[16], _ln[16], ((V)(0.6)))));
Call(d_17, V.Undef, ((V)("nimbo")), Lit(ref _sh[18], _ln[18], ((V)("float")), Arr(((V)("drop")), ((V)(240D)))));
Call(d_17, V.Undef, ((V)("lumi")), Lit(ref _sh[20], _ln[20], ((V)("float")), ((V)(0.9)), Lit(ref _sh[19], _ln[19], Arr(((V)(1.2)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("bubbly")), Lit(ref _sh[21], _ln[21], ((V)("float")), Arr(((V)("bubble")), ((V)(700D)))));
Call(d_17, V.Undef, ((V)("twinkle")), Lit(ref _sh[23], _ln[23], ((V)("float")), ((V)(1.1)), ((V)(45D)), Lit(ref _sh[22], _ln[22], Arr(((V)(0.3)), ((V)(2D)), ((V)(0D)), ((V)(1D)))), Arr(((V)("spark")), ((V)(520D)))));
Call(d_17, V.Undef, ((V)("zappi")), Lit(ref _sh[25], _ln[25], ((V)("scurry")), ((V)(0.85)), Lit(ref _sh[24], _ln[24], Arr(((V)(0.3)), ((V)(4D)), ((V)(0D)), ((V)(1D)))), Arr(((V)("spark")), ((V)(420D)))));
Call(d_17, V.Undef, ((V)("plip")), Lit(ref _sh[26], _ln[26], ((V)("bounce")), ((V)(0.8)), Arr(((V)("drop")), ((V)(600D)))));
Call(d_17, V.Undef, ((V)("breeze")), Lit(ref _sh[28], _ln[28], ((V)("float")), ((V)(1.2)), Lit(ref _sh[27], _ln[27], Arr(((V)(0.15)), ((V)(1D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("dusty")), Lit(ref _sh[29], _ln[29], ((V)("flutter")), ((V)(0.8)), ((V)("own"))));
Call(d_17, V.Undef, ((V)("aurora")), Lit(ref _sh[31], _ln[31], ((V)("float")), ((V)(0.85)), Lit(ref _sh[30], _ln[30], Arr(((V)(20D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("mallow")), Lit(ref _sh[32], _ln[32], ((V)("bounce"))));
Call(d_17, V.Undef, ((V)("bao")), Lit(ref _sh[33], _ln[33], ((V)("bounce")), ((V)(0.85)), Arr(((V)("steam")), ((V)(900D)))));
Call(d_17, V.Undef, ((V)("dunkie")), Lit(ref _sh[34], _ln[34], ((V)("roll")), ((V)(50D))));
Call(d_17, V.Undef, ((V)("frybo")), Lit(ref _sh[36], _ln[36], ((V)("shuffle")), Lit(ref _sh[35], _ln[35], Arr(((V)(0.4)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("bunbun")), Lit(ref _sh[38], _ln[38], ((V)("bounce")), ((V)(0.9)), Lit(ref _sh[37], _ln[37], Arr(((V)(0.25)), ((V)(1D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("choco")), Lit(ref _sh[39], _ln[39], ((V)("shuffle")), ((V)(1.1)), ((V)(50D))));
Call(d_17, V.Undef, ((V)("scoop")), Lit(ref _sh[41], _ln[41], ((V)("waddle")), ((V)(0.7)), Lit(ref _sh[40], _ln[40], Arr(((V)(0.6)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("boba")), Lit(ref _sh[42], _ln[42], ((V)("bounce")), ((V)(0.8))));
Call(d_17, V.Undef, ((V)("chefbun")), Lit(ref _sh[43], _ln[43], ((V)("prance")), ((V)(0.8))));
Call(d_17, V.Undef, ((V)("pip")), Lit(ref _sh[44], _ln[44], ((V)("waddle")), ((V)(1.2))));
Call(d_17, V.Undef, ((V)("jelli")), Lit(ref _sh[46], _ln[46], ((V)("float")), ((V)(1.2)), Lit(ref _sh[45], _ln[45], Arr(((V)(0.06)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("finn")), Lit(ref _sh[47], _ln[47], ((V)("galumph"))));
Call(d_17, V.Undef, ((V)("sealy")), Lit(ref _sh[48], _ln[48], ((V)("galumph")), ((V)(1.1))));
Call(d_17, V.Undef, ((V)("puff")), Lit(ref _sh[50], _ln[50], ((V)("float")), ((V)(0.9)), Lit(ref _sh[49], _ln[49], Arr(((V)(10D)), ((V)(4D))), Arr(((V)(10D)), ((V)(4D)), ((V)(System.Math.PI))))));
Call(d_17, V.Undef, ((V)("shelly")), Lit(ref _sh[53], _ln[53], ((V)("plod")), Lit(ref _sh[51], _ln[51], ((V)(0.3))), Lit(ref _sh[52], _ln[52], Arr(((V)(0.15)), ((V)(2D))))));
Call(d_17, V.Undef, ((V)("seaturtle")), Lit(ref _sh[56], _ln[56], ((V)("plod")), Lit(ref _sh[54], _ln[54], ((V)(0.25))), Lit(ref _sh[55], _ln[55], Arr(((V)(0.12)), ((V)(2D))))));
Call(d_17, V.Undef, ((V)("octo")), Lit(ref _sh[58], _ln[58], ((V)("crawl")), Lit(ref _sh[57], _ln[57], ((V)(0.8)))));
Call(d_17, V.Undef, ((V)("marina")), Lit(ref _sh[61], _ln[61], ((V)("galumph")), ((V)(0.8)), Lit(ref _sh[59], _ln[59], Arr(((V)(0.5)), ((V)(1D)))), Lit(ref _sh[60], _ln[60], ((V)(0.5)))));
Call(d_17, V.Undef, ((V)("pearl")), Lit(ref _sh[63], _ln[63], ((V)("galumph")), Lit(ref _sh[62], _ln[62], Arr(((V)(0.4)), ((V)(1D))), Arr(((V)(0.6)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("pina")), Lit(ref _sh[65], _ln[65], ((V)("waddle")), ((V)(0.8)), ((V)(0.9)), Lit(ref _sh[64], _ln[64], Arr(((V)(0.3)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("avo")), Lit(ref _sh[67], _ln[67], ((V)("waddle")), ((V)(0.9)), Lit(ref _sh[66], _ln[66], Arr(((V)(0.4)), ((V)(1D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("berri")), Lit(ref _sh[69], _ln[69], ((V)("skip")), Lit(ref _sh[68], _ln[68], Arr(((V)(0.6)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("lemmy")), Lit(ref _sh[70], _ln[70], ((V)("roll")), ((V)(0.8))));
Call(d_17, V.Undef, ((V)("kiwi")), Lit(ref _sh[72], _ln[72], ((V)("strut")), Lit(ref _sh[71], _ln[71], Arr(((V)(0.2)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("melo")), Lit(ref _sh[74], _ln[74], ((V)("shuffle")), ((V)(45D)), Lit(ref _sh[73], _ln[73], Arr(((V)(0.6)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("peachy")), Lit(ref _sh[76], _ln[76], ((V)("skip")), ((V)(0.85)), Lit(ref _sh[75], _ln[75], Arr(((V)(0.5)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("pitaya")), Lit(ref _sh[79], _ln[79], ((V)("stomp")), ((V)(0.8)), Lit(ref _sh[77], _ln[77], Arr(((V)(0.5)), ((V)(1D)), ((V)(0D)), ((V)(1D)))), Lit(ref _sh[78], _ln[78], ((V)(0.2)))));
Call(d_17, V.Undef, ((V)("tutti")), Lit(ref _sh[81], _ln[81], ((V)("flutter")), ((V)(0.8)), ((V)("own")), Lit(ref _sh[80], _ln[80], ((V)(1D))), Arr(((V)("spark")), ((V)(600D)))));
Call(d_17, V.Undef, ((V)("kiko")), Lit(ref _sh[83], _ln[83], ((V)("trot")), Lit(ref _sh[82], _ln[82], Arr(((V)(12D)), ((V)(2D))))));
Call(d_17, V.Undef, ((V)("teddy")), Lit(ref _sh[84], _ln[84], ((V)("stomp")), ((V)(0.8))));
Call(d_17, V.Undef, ((V)("hoot")), Lit(ref _sh[86], _ln[86], ((V)("waddle")), ((V)(65D)), Lit(ref _sh[85], _ln[85], Arr(((V)(0.4)), ((V)(1D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("leo")), Lit(ref _sh[89], _ln[89], ((V)("trot")), ((V)(1.1)), Lit(ref _sh[87], _ln[87], Arr(((V)(0.5)), ((V)(1D))), Arr(((V)(0.2)), ((V)(2D)), ((V)(0D)), ((V)(1D)))), Lit(ref _sh[88], _ln[88], ((V)((-0.02))))));
Call(d_17, V.Undef, ((V)("panko")), Lit(ref _sh[90], _ln[90], ((V)("waddle")), ((V)(1.1)), ((V)(0.9))));
Call(d_17, V.Undef, ((V)("acorn")), Lit(ref _sh[92], _ln[92], ((V)("hop")), ((V)(0.8)), ((V)(1.25)), Lit(ref _sh[91], _ln[91], Arr(((V)(0.5)), ((V)(1D))), Arr(((V)(0.4)), ((V)(1D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("fawn")), Lit(ref _sh[93], _ln[93], ((V)("prance")), ((V)(1.1))));
Call(d_17, V.Undef, ((V)("moss")), Lit(ref _sh[95], _ln[95], ((V)("bounce")), ((V)(0.8)), Lit(ref _sh[94], _ln[94], Arr(((V)(0.7)), ((V)(1D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("sprout")), Lit(ref _sh[97], _ln[97], ((V)("skip")), ((V)(0.9)), Lit(ref _sh[96], _ln[96], Arr(((V)(0.5)), ((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.5)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("hana")), Lit(ref _sh[99], _ln[99], ((V)("hop")), ((V)(1.1)), Lit(ref _sh[98], _ln[98], Arr(((V)(1D)), ((V)(2D))))));
Call(d_17, V.Undef, ((V)("boo")), Lit(ref _sh[102], _ln[102], ((V)("float")), Lit(ref _sh[100], _ln[100], Arr(((V)(0.4)), ((V)(1D)), ((V)(0D)), ((V)(1D)))), Lit(ref _sh[101], _ln[101], ((V)(0.3)))));
Call(d_17, V.Undef, ((V)("pixie")), Lit(ref _sh[104], _ln[104], ((V)("flutter")), ((V)("own")), Lit(ref _sh[103], _ln[103], ((V)(1D))), Arr(((V)("spark")), ((V)(500D)))));
Call(d_17, V.Undef, ((V)("floof")), Lit(ref _sh[106], _ln[106], ((V)("stomp")), ((V)(1.1)), Lit(ref _sh[105], _ln[105], Arr(((V)(0.3)), ((V)(2D)), ((V)(0D)), ((V)(1D)))), ((V)("sand"))));
Call(d_17, V.Undef, ((V)("unibun")), Lit(ref _sh[107], _ln[107], ((V)("prance")), Arr(((V)("spark")), ((V)(900D)))));
Call(d_17, V.Undef, ((V)("gumdrop")), Lit(ref _sh[109], _ln[109], ((V)("bounce")), ((V)(0.5)), Lit(ref _sh[108], _ln[108], Arr(((V)(0.25)), ((V)(1D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("ember")), Lit(ref _sh[111], _ln[111], ((V)("strut")), Lit(ref _sh[110], _ln[110], Arr(((V)(0.5)), ((V)(2D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.3)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("drako")), Lit(ref _sh[113], _ln[113], ((V)("stomp")), ((V)(0.9)), Lit(ref _sh[112], _ln[112], Arr(((V)(0.6)), ((V)(1D))), Arr(((V)(0.3)), ((V)(2D)), ((V)(0D)), ((V)(1D)))), ((V)("sand"))));
Call(d_17, V.Undef, ((V)("jinni")), Lit(ref _sh[115], _ln[115], ((V)("float")), Lit(ref _sh[114], _ln[114], Arr(((V)(0.4)), ((V)(1D))))));
Call(d_17, V.Undef, ((V)("cuppy")), Lit(ref _sh[116], _ln[116], ((V)("bounce")), ((V)(0.8))));
Call(d_17, V.Undef, ((V)("chip")), Lit(ref _sh[117], _ln[117], ((V)("roll")), ((V)(0.9)), ((V)(45D))));
Call(d_17, V.Undef, ((V)("twisty")), Lit(ref _sh[118], _ln[118], ((V)("shuffle")), ((V)(0.9)), ((V)(45D))));
Call(d_17, V.Undef, ((V)("crois")), Lit(ref _sh[119], _ln[119], ((V)("waddle")), ((V)(0.8)), ((V)(55D))));
Call(d_17, V.Undef, ((V)("maca")), Lit(ref _sh[120], _ln[120], ((V)("hop")), ((V)(0.7))));
Call(d_17, V.Undef, ((V)("puddi")), Lit(ref _sh[121], _ln[121], ((V)("bounce")), ((V)(0.7)), ((V)(0.8))));
Call(d_17, V.Undef, ((V)("mochi")), Lit(ref _sh[122], _ln[122], ((V)("bounce"))));
Call(d_17, V.Undef, ((V)("cakey")), Lit(ref _sh[123], _ln[123], ((V)("shuffle")), ((V)(0.8))));
Call(d_17, V.Undef, ((V)("sugarplum")), Lit(ref _sh[124], _ln[124], ((V)("prance"))));
Call(d_17, V.Undef, ((V)("gourdy")), Lit(ref _sh[125], _ln[125], ((V)("roll"))));
Call(d_17, V.Undef, ((V)("batty")), Lit(ref _sh[126], _ln[126], ((V)("flutter")), ((V)(60D))));
Call(d_17, V.Undef, ((V)("kernel")), Lit(ref _sh[127], _ln[127], ((V)("hop")), ((V)(1.1)), ((V)(1.25))));
Call(d_17, V.Undef, ((V)("hexie")), Lit(ref _sh[129], _ln[129], ((V)("trot")), ((V)(0.9)), Lit(ref _sh[128], _ln[128], Arr(((V)(12D)), ((V)(2D))))));
Call(d_17, V.Undef, ((V)("mumbles")), Lit(ref _sh[130], _ln[130], ((V)("zombie"))));
Call(d_17, V.Undef, ((V)("hocus")), Lit(ref _sh[131], _ln[131], ((V)("glide")), Arr(((V)("spark")), ((V)(800D)))));
Call(d_17, V.Undef, ((V)("countsquishula")), Lit(ref _sh[133], _ln[133], ((V)("glide")), Lit(ref _sh[132], _ln[132], ((V)((-0.03))))));
return default;
}, 1, "", true);
if (Truthy(GetC(GV("window", ref _ic28[0]), "HouseWalk", ref _ic28[1]))) {
Call(add_8, V.Undef, GetC(GV("window", ref _ic28[2]), "HouseWalk", ref _ic28[3]));
} else {
PushC(SetC(GV("window", ref _ic28[6]), "HouseWalkC", (GetC(GV("window", ref _ic28[4]), "HouseWalkC", ref _ic28[5]) is var _t29 && Truthy(_t29) ? _t29 : Arr()), ref _ic28[7]), ref _mc30[1], add_8);
}
return default;
}, 0, "", false), V.Undef);
        }
    }
}
