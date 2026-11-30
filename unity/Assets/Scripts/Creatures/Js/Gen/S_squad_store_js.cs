// squad-store.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_squad_store_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("[^a-z]", "g");
_ic = NewIC(205);
_mc = NewMC(75);
_sh = new Shape[58];
_ln = new string[][] {
new string[] { "quill", "seaturtle", "marina", "shelly", "puff", "pearl", "pina", "moss", "berri", "lemmy", "kiwi", "peachy", "melo", "pitaya", "tutti", "hana", "boo", "pixie", "floof", "unibun", "gumdrop", "ember", "drako", "jinni", "kiko" },
new string[] { "k", "label", "bg", "dot", "ink", "card", "lip" },
new string[] { "k", "label", "bg", "dot", "ink", "card", "lip" },
new string[] { "k", "label", "bg", "dot", "ink", "card", "lip" },
new string[] { "k", "label", "bg", "dot", "ink", "card", "lip" },
new string[] { "k", "label", "bg", "dot", "ink", "card", "lip" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink", "perk" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink", "perk" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink", "perk" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink", "perk" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink", "perk" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink", "perk" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink", "perk" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink", "perk" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink" },
new string[] { "key", "name", "vibe", "tint", "lip", "ink" },
new string[] { "key", "name", "label", "ends", "tint", "lip", "ink" },
new string[] { "k", "name", "odds", "x" },
new string[] { "k", "name", "odds", "x" },
new string[] { "k", "name", "odds", "x" },
new string[] { "k", "name", "odds", "x" },
new string[] { "name", "xp", "stars" },
new string[] { "name", "xp", "stars" },
new string[] { "name", "xp", "stars" },
new string[] { "sx", "sy", "crown" },
new string[] { "sx", "sy", "crown" },
new string[] { "sx", "sy", "crown" },
new string[] { "odds" },
new string[] { "odds" },
new string[] { "odds", "gp" },
new string[] { "odds", "gp" },
new string[] { "odds", "gp", "fx" },
new string[] { "odds", "season" },
new string[] { "basic", "silver", "gold", "crystal", "rainbow", "season" },
new string[] { "n" },
new string[] { "f", "eq", "st", "xp" },
new string[] { "n", "s" },
new string[] { "f", "eq", "st", "xp" },
new string[] { "n" },
new string[] { "f", "eq", "st", "xp" },
new string[] { "n", "r" },
new string[] { "f", "eq", "st", "xp" },
new string[] { "n" },
new string[] { "f", "eq", "st", "xp" },
new string[] { "v", "fp11", "gems", "stars", "pity", "epic", "col" },
new string[] { "coins", "gems", "stars" },
new string[] { "coins" },
new string[] { "coins" },
new string[] { "n" },
new string[] { "f", "eq", "st", "xp" },
new string[] { "have", "total", "done", "rewardOwned" },
new string[] { "id", "isNew", "newFinish", "stars", "reward" },
new string[] { "f", "eq", "st", "xp" },
new string[] { "n" },
new string[] { "f", "eq", "st", "xp" },
new string[] { "stage", "max", "xp" },
new string[] { "stage", "max", "xp", "needXp", "needStars", "xpOk", "starsOk", "next" },
new string[] { "id", "rar", "f" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc98 = _mc;
IC[] _ic97 = _ic;
V SVGV_8 = default;
V CARD_9 = default;
V KEY_10 = default;
V RAR_11 = default;
V SETS_12 = default;
V HEROES_13 = default;
V ELEMENTAL_14 = default;
V SEASON_15 = default;
V R_16 = default;
V ART_17 = default;
V KEYOF_18 = default;
V ALIAS_19 = default;
V AK_20 = default;
V REWARD_21 = default;
V ROSTER_22 = default;
V STAR_PRICE_23 = default;
V COIN_PRICE_24 = default;
V DUPE_25 = default;
V FIN_26 = default;
V STAGES_27 = default;
V STAGE_FX_28 = default;
V CHESTS_29 = default;
double SET_BONUS_30 = 0;
V SEED_31 = default;
V S_32 = default;
V pend_33 = default;
V emit_34 = default;
V load_35 = default;
V save_36 = default;
V prof_37 = default;
V API_38 = default;
if (_self1.IsNullish) _self1 = GlobalV;
emit_34 = Fn((V _self39, int _argc40, V _a42, V _a43, V _a44, V _a45, V[] _rest41) => {
IC[] _ic64 = _ic;
if (_self39.IsNullish) _self39 = GlobalV;
if (Truthy(pend_33)) {
return default;
}
pend_33 = (true ? V.True : V.False);
Call(GV("setTimeout", ref _ic64[4]), V.Undef, Fn((V _arrowThis61, int _argc55, V _a57, V _a58, V _a59, V _a60, V[] _rest56) => {
MC[] _mc63 = _mc;
IC[] _ic62 = _ic;
pend_33 = (false ? V.True : V.False);
InvokeC(GV("window", ref _ic62[3]), "dispatchEvent", ref _mc63[1], New(GV("CustomEvent", ref _ic62[2]), ((V)("squishsquad"))));
return default;
}, 0, "", true), ((V)(0D)));
return default;
}, 0, "emit", false);
load_35 = Fn((V _self65, int _argc66, V _a68, V _a69, V _a70, V _a71, V[] _rest67) => {
MC[] _mc73 = _mc;
IC[] _ic72 = _ic;
if (_self65.IsNullish) _self65 = GlobalV;
if (Truthy(S_32)) {
return S_32;
}
try {
S_32 = InvokeC(GV("JSON", ref _ic72[6]), "parse", ref _mc73[3], InvokeC(GV("localStorage", ref _ic72[5]), "getItem", ref _mc73[2], KEY_10));
} catch (System.Exception _ex74) {
V e_75 = default;
e_75 = Caught(_ex74);

}
if ((!(Truthy(S_32)) || !SEqN(GetC(S_32, "v", ref _ic72[7]), 1D))) {
S_32 = Call(SEED_31, V.Undef);
Call(save_36, V.Undef, (true ? V.True : V.False));
}
if (Truthy(GetC(S_32, "col", ref _ic72[8]))) {
InvokeC(Object_keys(GetC(S_32, "col", ref _ic72[10])), "forEach", ref _mc73[4], Fn((V _arrowThis83, int _argc76, V id_82, V _a79, V _a80, V _a81, V[] _rest77) => {
IC[] _ic84 = _ic;
if (!(Truthy(GetIdx(ROSTER_22, ToNum(id_82))))) {
DeleteK(GetC(S_32, "col", ref _ic84[9]), id_82);
}
return default;
}, 1, "", true));
}
if (!(Truthy(GetC(S_32, "fp11", ref _ic72[11])))) {
if (Truthy(GetC(S_32, "col", ref _ic72[12]))) {
DeleteK(GetC(S_32, "col", ref _ic72[13]), ((V)(107D)));
}
SetC(S_32, "fp11", ((V)(1D)), ref _ic72[14]);
Call(save_36, V.Undef, (true ? V.True : V.False));
}
return S_32;
return default;
}, 0, "load", false);
save_36 = Fn((V _self85, int _argc86, V silent_92, V _a89, V _a90, V _a91, V[] _rest87) => {
MC[] _mc94 = _mc;
IC[] _ic93 = _ic;
if (_self85.IsNullish) _self85 = GlobalV;
try {
InvokeC(GV("localStorage", ref _ic93[16]), "setItem", ref _mc94[6], KEY_10, InvokeC(GV("JSON", ref _ic93[15]), "stringify", ref _mc94[5], S_32));
} catch (System.Exception _ex95) {
V e_96 = default;
e_96 = Caught(_ex95);

}
if (!(Truthy(silent_92))) {
Call(emit_34, V.Undef);
}
return default;
}, 1, "save", false);
SVGV_8 = NewObj(44).Put("duchess", ((V)(4D))).Put("mittens", ((V)(2D))).Put("biscuit", ((V)(2D))).Put("truffle", ((V)(2D))).Put("waffles", ((V)(2D))).Put("scoop", ((V)(2D))).Put("teddy", ((V)(2D))).Put("hoot", ((V)(2D))).Put("leo", ((V)(2D))).Put("nibbles", ((V)(2D))).Put("quill", ((V)(2D))).Put("panko", ((V)(2D))).Put("boba", ((V)(2D))).Put("avo", ((V)(2D))).Put("ember", ((V)(2D))).Put("drako", ((V)(2D))).Put("twisty", ((V)(3D))).Put("crois", ((V)(3D))).Put("frankie", ((V)(3D))).Put("peppi", ((V)(3D))).Put("nori", ((V)(4D))).Put("sunny", ((V)(3D))).Put("churro", ((V)(3D))).Put("khinki", ((V)(4D))).Put("maki", ((V)(6D))).Put("pico", ((V)(4D))).Put("puddles", ((V)(5D))).Put("clover", ((V)(2D))).Put("chilla", ((V)(2D))).Put("mimi", ((V)(2D))).Put("zippy", ((V)(5D))).Put("bean", ((V)(4D))).Put("tilly", ((V)(3D))).Put("ribbit", ((V)(3D))).Put("plummy", ((V)(1D))).Put("corny", ((V)(2D))).Put("noodle", ((V)(2D))).Put("bing", ((V)(2D))).Put("clemmy", ((V)(2D))).Put("blueby", ((V)(2D))).Put("mangie", ((V)(2D))).Put("razzy", ((V)(2D))).Put("perry", ((V)(3D))).Put("coco", ((V)(3D))).V;
CARD_9 = Lit(ref _sh[0], _ln[0], ((V)(2D)), ((V)(2D)), ((V)(1D)), ((V)(2D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(GV("window", ref _ic97[17]), "SquishSquad", ref _ic97[18]))) {
return default;
}
KEY_10 = ((V)("squishsquad.collection.v1"));
RAR_11 = Arr(Lit(ref _sh[1], _ln[1], ((V)("Common")), ((V)("COMMON")), ((V)("#d7f0ff")), ((V)("#9fd8ff")), ((V)("#2f7fd6")), ((V)("#e6f5ff")), ((V)("#a9d2f2"))), Lit(ref _sh[2], _ln[2], ((V)("Rare")), ((V)("RARE")), ((V)("#c9f7e1")), ((V)("#7ee8b4")), ((V)("#16a86a")), ((V)("#e2fbef")), ((V)("#98dcbc"))), Lit(ref _sh[3], _ln[3], ((V)("Epic")), ((V)("EPIC")), ((V)("#ead6ff")), ((V)("#c89bff")), ((V)("#8f3cf2")), ((V)("#f1e6ff")), ((V)("#cdb0f2"))), Lit(ref _sh[4], _ln[4], ((V)("Legendary")), ((V)("LEGENDARY")), ((V)("#ffdcb0")), ((V)("#ffa94d")), ((V)("#d9772f")), ((V)("#fff0dc")), ((V)("#f2c98f"))), Lit(ref _sh[5], _ln[5], ((V)("Rainbow")), ((V)("RAINBOW")), ((V)("#ffe0f3")), ((V)("#ff8fd3")), ((V)("#d3179a")), ((V)("#ffe9f6")), ((V)("#f0a8d8"))));
SETS_12 = Arr(Lit(ref _sh[6], _ln[6], ((V)("snack")), ((V)("Snack Shack")), ((V)("Street-food buddies")), ((V)("#fff0e2")), ((V)("#f2c7a0")), ((V)("#c4651f")), ((V)("Unlocks the Snack Shack kitchen theme"))), Lit(ref _sh[7], _ln[7], ((V)("fruit")), ((V)("Fruit Patch")), ((V)("Juicy and bright")), ((V)("#fff6d6")), ((V)("#ecd078")), ((V)("#b88a00")), ((V)("Unlocks a fruit-stand furniture set"))), Lit(ref _sh[8], _ln[8], ((V)("ocean")), ((V)("Ocean Pals")), ((V)("Splashy and squishy")), ((V)("#e4f3ff")), ((V)("#a9d2f2")), ((V)("#2f7fd6")), ((V)("Unlocks the aquarium wall"))), Lit(ref _sh[9], _ln[9], ((V)("pet")), ((V)("Pet Shop")), ((V)("Furry best friends")), ((V)("#ffe9f6")), ((V)("#f0a8d8")), ((V)("#c0268f")), ((V)("Unlocks the pet bed set"))), Lit(ref _sh[10], _ln[10], ((V)("forest")), ((V)("Forest Friends")), ((V)("Cozy woodland")), ((V)("#e2fbef")), ((V)("#98dcbc")), ((V)("#16a86a")), ((V)("Unlocks the forest room theme"))), Lit(ref _sh[11], _ln[11], ((V)("sky")), ((V)("Sky & Stars")), ((V)("Dreamy night sky")), ((V)("#ece6ff")), ((V)("#c3b0f2")), ((V)("#5a3ad0")), ((V)("Unlocks the starry ceiling"))), Lit(ref _sh[12], _ln[12], ((V)("dream")), ((V)("Dreamland")), ((V)("Fantasy and magic")), ((V)("#f6e3ff")), ((V)("#d9a8f0")), ((V)("#9a2fc8")), ((V)("Unlocks the castle bed"))), Lit(ref _sh[13], _ln[13], ((V)("bakery")), ((V)("Sweet Bakery")), ((V)("Fresh from the oven")), ((V)("#fff0e6")), ((V)("#f2b8a0")), ((V)("#c2502a")), ((V)("Unlocks the bakery kitchen"))));
HEROES_13 = Lit(ref _sh[14], _ln[14], ((V)("heroes")), ((V)("Masked Heroes")), ((V)("Cheeky caped troublemakers")), ((V)("#ffe4e6")), ((V)("#f2a0aa")), ((V)("#c0182e")));
ELEMENTAL_14 = Lit(ref _sh[15], _ln[15], ((V)("elemental")), ((V)("Elemental Heroes")), ((V)("Super-powered squishies")), ((V)("#e8eeff")), ((V)("#a9b8f0")), ((V)("#3a3ab0")));
SEASON_15 = Lit(ref _sh[16], _ln[16], ((V)("spooky")), ((V)("Spooky Squish")), ((V)("SEASON 1 \u00b7 OCTOBER")), InvokeC(New(GV("Date", ref _ic97[19]), ((V)(2026D)), ((V)(9D)), ((V)(31D)), ((V)(23D)), ((V)(59D))), "getTime", ref _mc98[7]), ((V)("#ffe6cc")), ((V)("#e0a070")), ((V)("#7a2a00")));
R_16 = Arr(Arr(((V)(0D)), ((V)("Nimbo")), ((V)("sky")), ((V)(0D)), ((V)("Sleepy cloud that drizzles")), ((V)("rain patter")), ((V)("Cloud Sway")), ((V)("sway"))), Arr(((V)(1D)), ((V)("Mittens")), ((V)("pet")), ((V)(0D)), ((V)("Ginger kitten")), ((V)("purr")), ((V)("Kitty Wiggle")), ((V)("wiggle"))), Arr(((V)(2D)), ((V)("Mallow")), ((V)("snack")), ((V)(3D)), ((V)("Marshmallow")), ((V)("slow-rise memory foam")), ((V)("Toasty Twirl")), ((V)("jelly"))), Arr(((V)(3D)), ((V)("Bao")), ((V)("snack")), ((V)(1D)), ((V)("Steamed bun with a soft puff of steam")), ((V)("pillowy thump")), ((V)("Steamer Shuffle")), ((V)("bounce"))), Arr(((V)(4D)), ((V)("Dunkie")), ((V)("snack")), ((V)(0D)), ((V)("Sprinkle donut with one bite missing")), ((V)("sugary crunch")), ((V)("Sprinkle Roll")), ((V)("bounce"))), Arr(((V)(5D)), ((V)("Frybo")), ((V)("snack")), ((V)(0D)), ((V)("Box of fries")), ((V)("crispy rustle")), ((V)("Fry Shuffle")), ((V)("shuffle"))), Arr(((V)(6D)), ((V)("Pip")), ((V)("ocean")), ((V)(0D)), ((V)("Tiny penguin with a big waddle")), ((V)("icy slide")), ((V)("Waddle Wobble")), ((V)("shuffle"))), Arr(((V)(7D)), ((V)("Bunbun")), ((V)("snack")), ((V)(3D)), ((V)("Stacked burger")), ((V)("squeaky cheese squish")), ((V)("Bunny Hop")), ((V)("hop"))), Arr(((V)(8D)), ((V)("Jelli")), ((V)("ocean")), ((V)(2D)), ((V)("Wobbly jellyfish")), ((V)("world-class wobble")), ((V)("Jelly Jive")), ((V)("twist"))), Arr(((V)(9D)), ((V)("Pina")), ((V)("fruit")), ((V)(2D)), ((V)("Pineapple with a spiky crown")), ((V)("fizzy squish")), ((V)("Tropical Sway")), ((V)("sway"))), Arr(((V)(10D)), ((V)("Finn")), ((V)("ocean")), ((V)(0D)), ((V)("Baby dolphin")), ((V)("splash")), ((V)("Splash Dance")), ((V)("leap"))), Arr(((V)(11D)), ((V)("Sealy")), ((V)("ocean")), ((V)(1D)), ((V)("Fluffy baby seal")), ((V)("pure squish")), ((V)("Seal Slide")), ((V)("slide"))), Arr(((V)(12D)), ((V)("Biscuit")), ((V)("pet")), ((V)(0D)), ((V)("Floppy-eared puppy")), ((V)("tail thump")), ((V)("Biscuit Bot")), ((V)("robot"))), Arr(((V)(13D)), ((V)("Hana")), ((V)("dream")), ((V)(0D)), ((V)("Kid in a cozy bunny suit")), ((V)("zipper hoodie squish")), ((V)("Binky Bounce")), ((V)("twist"))), Arr(((V)(14D)), ((V)("Choco")), ((V)("snack")), ((V)(3D)), ((V)("Chocolate bar that melts your heart")), ((V)("snap then gooey")), ((V)("Choco Pop")), ((V)("pop"))), Arr(((V)(15D)), ((V)("Truffle")), ((V)("pet")), ((V)(2D)), ((V)("Pink piglet with a curly tail")), ((V)("soft oink squish")), ((V)("Piggy Wiggle")), ((V)("wiggle"))), Arr(((V)(16D)), ((V)("Lumi")), ((V)("sky")), ((V)(3D)), ((V)("Moon bunny with a lantern")), ((V)("soft bell")), ((V)("Moonwalk")), ((V)("slide"))), Arr(((V)(17D)), ((V)("Kiko")), ((V)("forest")), ((V)(3D)), ((V)("Petal-maned pony")), ((V)("flower chime")), ((V)("Kiko Leap")), ((V)("leap"))), Arr(((V)(18D)), ((V)("Bubbly")), ((V)("sky")), ((V)(1D)), ((V)("Iridescent bubble that never pops")), ((V)("glassy wobble")), ((V)("Bubble Wiggle")), ((V)("wiggle"))), Arr(((V)(19D)), ((V)("Twinkle")), ((V)("sky")), ((V)(2D)), ((V)("Sleepy star in a nightcap")), ((V)("twinkle chime")), ((V)("Star Hop")), ((V)("hop"))), Arr(((V)(20D)), ((V)("Zappi")), ((V)("sky")), ((V)(1D)), ((V)("Static spark")), ((V)("crackle")), ((V)("Static Robot")), ((V)("robot"))), Arr(((V)(21D)), ((V)("Scoop")), ((V)("snack")), ((V)(2D)), ((V)("Strawberry ice cream that never melts")), ((V)("cold crackle")), ((V)("Scoop Swirl")), ((V)("twist"))), Arr(((V)(22D)), ((V)("Teddy")), ((V)("forest")), ((V)(0D)), ((V)("Huggable bear")), ((V)("deep plush hug")), ((V)("Bear Hug Sway")), ((V)("sway"))), Arr(((V)(23D)), ((V)("Hoot")), ((V)("forest")), ((V)(1D)), ((V)("Wise little owl")), ((V)("feather fluff")), ((V)("Hoot Owl Hustle")), ((V)("bounce"))), Arr(((V)(24D)), ((V)("Leo")), ((V)("forest")), ((V)(2D)), ((V)("Lion cub with a fluffy mane")), ((V)("tiny roar")), ((V)("Mane Event")), ((V)("pop"))), Arr(((V)(25D)), ((V)("Nibbles")), ((V)("pet")), ((V)(3D)), ((V)("Hamster with stuffed cheeks")), ((V)("seed crunch")), ((V)("Cheek Wiggle")), ((V)("wiggle"))), Arr(((V)(26D)), ((V)("Quill")), ((V)("pet")), ((V)(1D)), ((V)("Shy hedgehog")), ((V)("soft spike brush")), ((V)("Spike Shuffle")), ((V)("shuffle"))), Arr(((V)(27D)), ((V)("Panko")), ((V)("forest")), ((V)(1D)), ((V)("Baby panda")), ((V)("bamboo creak")), ((V)("Panda Roll")), ((V)("jelly"))), Arr(((V)(28D)), ((V)("Boba")), ((V)("snack")), ((V)(3D)), ((V)("Bubble tea full of pearls")), ((V)("pearls popping")), ((V)("Tapioca Shake")), ((V)("bounce"))), Arr(((V)(29D)), ((V)("Avo")), ((V)("fruit")), ((V)(4D)), ((V)("Baby avocado with a pit belly")), ((V)("buttery squish")), ((V)("Pit Hop")), ((V)("hop"))), Arr(((V)(30D)), ((V)("Berri")), ((V)("fruit")), ((V)(3D)), ((V)("Strawberry with seed freckles")), ((V)("juicy pop")), ((V)("Berry Bop")), ((V)("bounce"))), Arr(((V)(31D)), ((V)("Lemmy")), ((V)("fruit")), ((V)(3D)), ((V)("Sour-faced lemon")), ((V)("zesty squeak")), ((V)("Sour Shuffle")), ((V)("shuffle"))), Arr(((V)(32D)), ((V)("Kiwi")), ((V)("fruit")), ((V)(3D)), ((V)("Fuzzy kiwi")), ((V)("velvet brush")), ((V)("Kiwi Bird Strut")), ((V)("wiggle"))), Arr(((V)(33D)), ((V)("Melo")), ((V)("fruit")), ((V)(2D)), ((V)("Watermelon slice")), ((V)("watery slosh")), ((V)("Summer Surf")), ((V)("slide"))), Arr(((V)(34D)), ((V)("Peachy")), ((V)("fruit")), ((V)(2D)), ((V)("Blushing peach")), ((V)("soft fuzz and sigh")), ((V)("Orchard Drop")), ((V)("twist"))), Arr(((V)(35D)), ((V)("Pitaya")), ((V)("fruit")), ((V)(3D)), ((V)("Dragonfruit with leafy wings")), ((V)("crunchy seeds")), ((V)("Dragon Leap")), ((V)("leap"))), Arr(((V)(36D)), ((V)("Tutti")), ((V)("fruit")), ((V)(4D)), ((V)("Fruit-basket fairy")), ((V)("basket rustle")), ((V)("Fruit Salad Sway")), ((V)("sway"))), Arr(((V)(37D)), ((V)("Puff")), ((V)("ocean")), ((V)(0D)), ((V)("Pufferfish that inflates on squeeze")), ((V)("balloon stretch")), ((V)("Puff Pop")), ((V)("pop"))), Arr(((V)(38D)), ((V)("Sea Turtle")), ((V)("ocean")), ((V)(0D)), ((V)("Real sea turtle who glides on big flippers")), ((V)("flipper swoosh")), ((V)("Ocean Glide")), ((V)("sway"))), Arr(((V)(39D)), ((V)("Octo")), ((V)("ocean")), ((V)(1D)), ((V)("Octopus with suction-cup feet")), ((V)("tiny pops")), ((V)("Tentacle Tango")), ((V)("twist"))), Arr(((V)(40D)), ((V)("Marina")), ((V)("ocean")), ((V)(3D)), ((V)("Baby mermaid with a pearl")), ((V)("bubbles and chimes")), ((V)("Mermaid Splash")), ((V)("twist"))), Arr(((V)(41D)), ((V)("Pearl")), ((V)("ocean")), ((V)(4D)), ((V)("Narwhal with a glowing horn")), ((V)("whale song hum")), ((V)("Tusk Twirl")), ((V)("leap"))), Arr(((V)(42D)), ((V)("Waffles")), ((V)("pet")), ((V)(3D)), ((V)("Corgi loaf")), ((V)("bread-dough squish")), ((V)("Loaf Hop")), ((V)("hop"))), Arr(((V)(43D)), ((V)("Poppy")), ((V)("pet")), ((V)(2D)), ((V)("Guinea pig")), ((V)("wheek squeak")), ((V)("Popcorn Bounce")), ((V)("bounce"))), Arr(((V)(44D)), ((V)("Duchess")), ((V)("pet")), ((V)(4D)), ((V)("Fluffy Persian cat with a pink bow")), ((V)("velvet purr")), ((V)("Royal Sway")), ((V)("sway"))), Arr(((V)(45D)), ((V)("Mama Paws")), ((V)("pet")), ((V)(1D)), ((V)("Big cuddly dog carrying a pup")), ((V)("double tail wag")), ((V)("Puppy Pile Jelly")), ((V)("jelly"))), Arr(((V)(46D)), ((V)("Acorn")), ((V)("forest")), ((V)(0D)), ((V)("Squirrel in an acorn cap")), ((V)("nutty click")), ((V)("Nutty Scurry")), ((V)("hop"))), Arr(((V)(47D)), ((V)("Fawn")), ((V)("forest")), ((V)(0D)), ((V)("Spotted baby deer")), ((V)("leaf rustle")), ((V)("Fawn Prance")), ((V)("leap"))), Arr(((V)(48D)), ((V)("Moss")), ((V)("forest")), ((V)(0D)), ((V)("Mushroom sprite")), ((V)("spongy press")), ((V)("Spore Bounce")), ((V)("wiggle"))), Arr(((V)(49D)), ((V)("Sprout")), ((V)("forest")), ((V)(4D)), ((V)("Tree spirit with a sapling on its head")), ((V)("creaky branch")), ((V)("Bloom Boogie")), ((V)("sway"))), Arr(((V)(50D)), ((V)("Plip")), ((V)("sky")), ((V)(0D)), ((V)("Raindrop")), ((V)("water drip")), ((V)("Drip Drop")), ((V)("bounce"))), Arr(((V)(51D)), ((V)("Breeze")), ((V)("sky")), ((V)(0D)), ((V)("Kite-tailed wind puff")), ((V)("whoosh")), ((V)("Gust Slide")), ((V)("slide"))), Arr(((V)(52D)), ((V)("Dusty")), ((V)("sky")), ((V)(0D)), ((V)("Fuzzy moth")), ((V)("powder flutter")), ((V)("Moth Twist")), ((V)("twist"))), Arr(((V)(53D)), ((V)("Aurora")), ((V)("sky")), ((V)(4D)), ((V)("Color-shifting sky whale")), ((V)("deep shimmer")), ((V)("Sky Swim")), ((V)("sway"))), Arr(((V)(54D)), ((V)("Boo")), ((V)("dream")), ((V)(0D)), ((V)("Shy ghost")), ((V)("cool marshmallow")), ((V)("Peekaboo Float")), ((V)("slide"))), Arr(((V)(55D)), ((V)("Pixie")), ((V)("dream")), ((V)(0D)), ((V)("Tiny fairy")), ((V)("wing buzz")), ((V)("Pixie Jig")), ((V)("hop"))), Arr(((V)(56D)), ((V)("Floof")), ((V)("dream")), ((V)(0D)), ((V)("Baby yeti")), ((V)("snow crunch")), ((V)("Yeti Stomp")), ((V)("shuffle"))), Arr(((V)(57D)), ((V)("Unibun")), ((V)("dream")), ((V)(1D)), ((V)("Unicorn bunny")), ((V)("sparkle squeak")), ((V)("Rainbow Prance")), ((V)("twist"))), Arr(((V)(58D)), ((V)("Gumdrop")), ((V)("dream")), ((V)(1D)), ((V)("Gummy bear")), ((V)("jelly bounce")), ((V)("Gummy Wiggle")), ((V)("jelly"))), Arr(((V)(59D)), ((V)("Flicker")), ((V)("dream")), ((V)(2D)), ((V)("Phoenix chick")), ((V)("warm crackle")), ((V)("Phoenix Inferno")), ((V)("pop"))), Arr(((V)(60D)), ((V)("Drako")), ((V)("dream")), ((V)(3D)), ((V)("Baby dragon with tiny wings")), ((V)("puff of smoke")), ((V)("Rawr Rumble")), ((V)("robot"))), Arr(((V)(61D)), ((V)("Jinni")), ((V)("dream")), ((V)(3D)), ((V)("Tiny genie who floats out of a golden lamp")), ((V)("magic lamp chime")), ((V)("Wish Whirl")), ((V)("sway"))), Arr(((V)(62D)), ((V)("Cuppy")), ((V)("bakery")), ((V)(0D)), ((V)("Cupcake with frosting hair")), ((V)("frosting swirl")), ((V)("Frosting Twist")), ((V)("twist"))), Arr(((V)(63D)), ((V)("Chip")), ((V)("bakery")), ((V)(0D)), ((V)("Chocolate chip cookie")), ((V)("crumbly crunch")), ((V)("Cookie Crumble")), ((V)("shuffle"))), Arr(((V)(64D)), ((V)("Twisty")), ((V)("bakery")), ((V)(0D)), ((V)("Pretzel")), ((V)("salty knot creak")), ((V)("Knot Wiggle")), ((V)("wiggle"))), Arr(((V)(65D)), ((V)("Crois")), ((V)("bakery")), ((V)(0D)), ((V)("Croissant")), ((V)("flaky layers")), ((V)("Flaky Sway")), ((V)("sway"))), Arr(((V)(66D)), ((V)("Maca")), ((V)("bakery")), ((V)(1D)), ((V)("Macaron")), ((V)("crisp then chewy")), ((V)("Macaron Pop")), ((V)("pop"))), Arr(((V)(67D)), ((V)("Puddi")), ((V)("bakery")), ((V)(1D)), ((V)("Caramel pudding")), ((V)("jiggle")), ((V)("Pudding Jelly")), ((V)("jelly"))), Arr(((V)(68D)), ((V)("Mochi")), ((V)("bakery")), ((V)(2D)), ((V)("Strawberry daifuku")), ((V)("stretchy pull")), ((V)("Mochi Slide")), ((V)("slide"))), Arr(((V)(69D)), ((V)("Cakey")), ((V)("bakery")), ((V)(3D)), ((V)("Three-tier party cake with candles")), ((V)("candle blow")), ((V)("Party Leap")), ((V)("leap"))), Arr(((V)(70D)), ((V)("Sugarplum")), ((V)("bakery")), ((V)(4D)), ((V)("Tiny baker queen")), ((V)("sugar sprinkle")), ((V)("Sugar Hop")), ((V)("hop"))), Arr(((V)(71D)), ((V)("Chef Bun")), ((V)("snack")), ((V)(2D)), ((V)("Tiny chef in a tall hat")), ((V)("dough pat")), ((V)("Chef's Kiss")), ((V)("robot"))), Arr(((V)(72D)), ((V)("Gourdy")), ((V)("spooky")), ((V)(0D)), ((V)("Round pumpkin with a curly vine")), ((V)("hollow thunk")), ((V)("Pumpkin Roll")), ((V)("bounce"))), Arr(((V)(73D)), ((V)("Batty")), ((V)("spooky")), ((V)(0D)), ((V)("Baby bat with velvet wings")), ((V)("leathery flutter")), ((V)("Bat Flap")), ((V)("hop"))), Arr(((V)(74D)), ((V)("Kernel")), ((V)("spooky")), ((V)(0D)), ((V)("Candy corn kid")), ((V)("waxy squeak")), ((V)("Candy Shuffle")), ((V)("shuffle"))), Arr(((V)(75D)), ((V)("Hexie")), ((V)("spooky")), ((V)(1D)), ((V)("Witch cat in a floppy hat")), ((V)("purr and sparkle")), ((V)("Broom Sway")), ((V)("sway"))), Arr(((V)(76D)), ((V)("Mumbles")), ((V)("spooky")), ((V)(2D)), ((V)("Mummy bunny in soft bandages")), ((V)("gauze rustle")), ((V)("Mummy Robot")), ((V)("robot"))), Arr(((V)(77D)), ((V)("Hocus")), ((V)("spooky")), ((V)(3D)), ((V)("Wizard owl with a glowing spellbook")), ((V)("page flip and chime")), ((V)("Spell Twist")), ((V)("twist"))), Arr(((V)(78D)), ((V)("Count Squishula")), ((V)("spooky")), ((V)(3D)), ((V)("Tiny vampire with a velvet cape")), ((V)("cape swish")), ((V)("Cape Slide")), ((V)("slide")), ((V)("pass"))), Arr(((V)(79D)), ((V)("Wisecrack")), ((V)("heroes")), ((V)(3D)), ((V)("Cheeky masked troublemaker who winks at you")), ((V)("squeaky giggle")), ((V)("Wisecrack Wiggle")), ((V)("wiggle"))), Arr(((V)(80D)), ((V)("Giga-Growth")), ((V)("elemental")), ((V)(3D)), ((V)("Mossy stone giant who grows plants with every stomp")), ((V)("rumbling stomp")), ((V)("Overgrowth Stomp")), ((V)("bounce"))), Arr(((V)(81D)), ((V)("Crystalline")), ((V)("elemental")), ((V)(2D)), ((V)("Prism hero with orbiting crystal shards")), ((V)("crystal chime")), ((V)("Prism Waltz")), ((V)("twist"))), Arr(((V)(82D)), ((V)("Aero-Swift")), ((V)("elemental")), ((V)(2D)), ((V)("Wind-speed hero who hovers on her own breeze")), ((V)("whoosh")), ((V)("Tornado Twist")), ((V)("leap"))), Arr(((V)(83D)), ((V)("Phantasm")), ((V)("elemental")), ((V)(3D)), ((V)("Faceless cosmic spirit in a galaxy cloak")), ((V)("cosmic hum")), ((V)("Cosmic Phase")), ((V)("sway"))), Arr(((V)(84D)), ((V)("Magmara")), ((V)("elemental")), ((V)(2D)), ((V)("Lava-rock brawler with fists of fire")), ((V)("sizzling crackle")), ((V)("Magma Punch")), ((V)("bounce"))), Arr(((V)(85D)), ((V)("Chrono-Shade")), ((V)("elemental")), ((V)(3D)), ((V)("Masked time-bender with a ticking clock")), ((V)("clock tick")), ((V)("Time Warp")), ((V)("robot"))), Arr(((V)(86D)), ((V)("Ribbit")), ((V)("pet")), ((V)(3D)), ((V)("Big-eyed frog who loves to hop")), ((V)("squishy croak")), ((V)("Lily Pad Hop")), ((V)("hop"))), Arr(((V)(87D)), ((V)("Frankie")), ((V)("snack")), ((V)(1D)), ((V)("Hot dog snug in a soft bun")), ((V)("squishy bun hug")), ((V)("Bun Hug Wiggle")), ((V)("wiggle"))), Arr(((V)(88D)), ((V)("Corny")), ((V)("snack")), ((V)(4D)), ((V)("Popcorn bucket heaped with popcorn that pops when she gets excited")), ((V)("buttery pop")), ((V)("Popcorn Pop")), ((V)("pop"))), Arr(((V)(89D)), ((V)("Peppi")), ((V)("snack")), ((V)(3D)), ((V)("Pizza slice with a floppy tip")), ((V)("cheesy stretch")), ((V)("Cheese Pull Sway")), ((V)("sway"))), Arr(((V)(90D)), ((V)("Nori")), ((V)("snack")), ((V)(3D)), ((V)("Rice ball in a seaweed jacket")), ((V)("sticky rice squish")), ((V)("Rice Ball Roll")), ((V)("bounce"))), Arr(((V)(91D)), ((V)("Sunny")), ((V)("snack")), ((V)(0D)), ((V)("Soft-boiled egg that rolls everywhere")), ((V)("shell tap")), ((V)("Roly-Poly Rock")), ((V)("sway"))), Arr(((V)(92D)), ((V)("Toco")), ((V)("snack")), ((V)(1D)), ((V)("Taco with a lettuce frill")), ((V)("crunchy shell snap")), ((V)("Taco Snap")), ((V)("hop"))), Arr(((V)(93D)), ((V)("Churro")), ((V)("snack")), ((V)(1D)), ((V)("Sugar-dusted churro dipped in chocolate")), ((V)("sugary crunch")), ((V)("Churro Corkscrew")), ((V)("twist"))), Arr(((V)(94D)), ((V)("Khinki")), ((V)("snack")), ((V)(3D)), ((V)("Georgian khinkali dumpling with a twisted top knot")), ((V)("juicy squish")), ((V)("Topknot Twist")), ((V)("twist"))), Arr(((V)(95D)), ((V)("Maki")), ((V)("snack")), ((V)(3D)), ((V)("Sushi roll standing up, its filling showing on top")), ((V)("soft rice press")), ((V)("Sushi Spin")), ((V)("twist"))), Arr(((V)(96D)), ((V)("Noodle")), ((V)("snack")), ((V)(0D)), ((V)("Bowl of ramen with an egg and chopsticks")), ((V)("noodle slurp")), ((V)("Noodle Slurp")), ((V)("shuffle"))), Arr(((V)(97D)), ((V)("Flossie")), ((V)("snack")), ((V)(2D)), ((V)("Cotton candy cloud on a paper stick")), ((V)("sugar-cloud fluff")), ((V)("Candy Cloud Float")), ((V)("sway"))), Arr(((V)(98D)), ((V)("Shelly")), ((V)("pet")), ((V)(3D)), ((V)("Fluffy turtle in a quilted shell")), ((V)("hollow tap")), ((V)("Shell Spin")), ((V)("shuffle"))), Arr(((V)(99D)), ((V)("Tilly")), ((V)("pet")), ((V)(1D)), ((V)("Cockatiel with a swoopy crest and rosy-orange cheeks")), ((V)("happy whistle")), ((V)("Crest Shake Boogie")), ((V)("bounce"))), Arr(((V)(100D)), ((V)("Pico")), ((V)("pet")), ((V)(2D)), ((V)("Chirpy budgie who loves to whistle")), ((V)("cheerful tweet")), ((V)("Birdie Bop")), ((V)("bounce"))), Arr(((V)(101D)), ((V)("Clover")), ((V)("pet")), ((V)(3D)), ((V)("Bunny with tall ears and a cotton tail")), ((V)("soft thump")), ((V)("Bunny Hop")), ((V)("hop"))), Arr(((V)(102D)), ((V)("Chilla")), ((V)("pet")), ((V)(2D)), ((V)("Chinchilla with huge round ears and a bushy tail")), ((V)("dust-bath poof")), ((V)("Dust Bath Roll")), ((V)("wiggle"))), Arr(((V)(103D)), ((V)("Mimi")), ((V)("pet")), ((V)(1D)), ((V)("Tiny white mouse with big pink ears")), ((V)("squeak")), ((V)("Cheese Shuffle")), ((V)("shuffle"))), Arr(((V)(104D)), ((V)("Puddles")), ((V)("pet")), ((V)(3D)), ((V)("Fluffy duckling who loves puddles")), ((V)("little quack")), ((V)("Puddle Splash")), ((V)("bounce"))), Arr(((V)(105D)), ((V)("Bean")), ((V)("pet")), ((V)(0D)), ((V)("Wrinkly pug with a curly tail")), ((V)("snorty snuffle")), ((V)("Pug Wiggle")), ((V)("wiggle"))), Arr(((V)(106D)), ((V)("Zippy")), ((V)("pet")), ((V)(0D)), ((V)("Bouncy ferret in a bandit mask")), ((V)("happy dook")), ((V)("Weasel War Dance")), ((V)("hop"))), Arr(((V)(107D)), ((V)("Nana")), ((V)("fruit")), ((V)(0D)), ((V)("Curvy banana who stands tall")), ((V)("soft peel slip")), ((V)("Banana Boogie")), ((V)("sway"))), Arr(((V)(108D)), ((V)("Bing")), ((V)("fruit")), ((V)(1D)), ((V)("Glossy cherry on a long stem")), ((V)("juicy plink")), ((V)("Stem Twirl")), ((V)("bounce"))), Arr(((V)(109D)), ((V)("Plummy")), ((V)("fruit")), ((V)(2D)), ((V)("Dusty purple plum who dances ballet")), ((V)("soft plummy squish")), ((V)("Sugar Plum Twirl")), ((V)("twist"))), Arr(((V)(110D)), ((V)("Clemmy")), ((V)("fruit")), ((V)(3D)), ((V)("Clementine with two little leaves")), ((V)("zesty spritz")), ((V)("Peel Spin")), ((V)("twist"))), Arr(((V)(111D)), ((V)("Appy")), ((V)("fruit")), ((V)(0D)), ((V)("Crisp green apple with a rosy blush")), ((V)("crunchy crunch")), ((V)("Apple Bob")), ((V)("bounce"))), Arr(((V)(112D)), ((V)("Blueby")), ((V)("fruit")), ((V)(0D)), ((V)("Blueberry with a little star crown")), ((V)("tiny pop")), ((V)("Blueberry Roll")), ((V)("hop"))), Arr(((V)(113D)), ((V)("Coco")), ((V)("fruit")), ((V)(3D)), ((V)("Hairy coconut who knocks out a beat")), ((V)("hollow knock")), ((V)("Coconut Knock")), ((V)("wiggle"))), Arr(((V)(114D)), ((V)("Perry")), ((V)("fruit")), ((V)(1D)), ((V)("Chubby pear with a round bottom")), ((V)("soft juicy squish")), ((V)("Pear Wobble")), ((V)("wiggle"))), Arr(((V)(115D)), ((V)("Grana")), ((V)("fruit")), ((V)(3D)), ((V)("Pomegranate with a royal crown")), ((V)("seed rattle")), ((V)("Seed Shower")), ((V)("leap"))), Arr(((V)(116D)), ((V)("Mangie")), ((V)("fruit")), ((V)(1D)), ((V)("Sunset-ripe mango")), ((V)("mellow squish")), ((V)("Mango Tango")), ((V)("slide"))), Arr(((V)(117D)), ((V)("Razzy")), ((V)("fruit")), ((V)(0D)), ((V)("Raspberry made of big juicy beads")), ((V)("bubbly pop")), ((V)("Razzle Dazzle")), ((V)("bounce"))));
ART_17 = New(GV("Set", ref _ic97[20]), InvokeC(R_16, "map", ref _mc98[8], Fn((V _arrowThis106, int _argc99, V r_105, V _a102, V _a103, V _a104, V[] _rest100) => {
return GetI(r_105, 0);
}, 1, "", true)));
KEYOF_18 = NewObj(1).Put("59", ((V)("ember"))).V;
ALIAS_19 = SetC(GV("window", ref _ic97[23]), "SQ_ALIAS", Object_assign((GetC(GV("window", ref _ic97[21]), "SQ_ALIAS", ref _ic97[22]) is var _t107 && Truthy(_t107) ? _t107 : NewObj(0).V), NewObj(0).V), ref _ic97[24]);
AK_20 = Fn((V _arrowThis115, int _argc108, V k_114, V _a111, V _a112, V _a113, V[] _rest109) => {
return (GetK(ALIAS_19, k_114) is var _t116 && Truthy(_t116) ? _t116 : k_114);
}, 1, "", true);
REWARD_21 = New(GV("Set", ref _ic97[25]), Arr(((V)(36D)), ((V)(41D)), ((V)(49D)), ((V)(53D)), ((V)(70D)), ((V)(88D))));
ROSTER_22 = InvokeC(R_16, "map", ref _mc98[14], Fn((V _arrowThis142, int _argc117, V _a119, V _a120, V _a121, V _a122, V[] _rest118) => {
MC[] _mc143 = _mc;
V id_125 = default;
V name_127 = default;
V set_129 = default;
V rar_131 = default;
V concept_133 = default;
V sound_135 = default;
V move_137 = default;
V dance_139 = default;
V flag_141 = default;
{ V _t123 = ListOf(_a119);
{ V _t124 = GetIdx(_t123, 0D);
id_125 = _t124; }
{ V _t126 = GetIdx(_t123, 1D);
name_127 = _t126; }
{ V _t128 = GetIdx(_t123, 2D);
set_129 = _t128; }
{ V _t130 = GetIdx(_t123, 3D);
rar_131 = _t130; }
{ V _t132 = GetIdx(_t123, 4D);
concept_133 = _t132; }
{ V _t134 = GetIdx(_t123, 5D);
sound_135 = _t134; }
{ V _t136 = GetIdx(_t123, 6D);
move_137 = _t136; }
{ V _t138 = GetIdx(_t123, 7D);
dance_139 = _t138; }
{ V _t140 = GetIdx(_t123, 8D);
flag_141 = _t140; }
}
return NewObj(14).Put("id", id_125).Put("name", name_127).Put("set", set_129).Put("rar", rar_131).Put("concept", concept_133).Put("sound", sound_135).Put("move", move_137).Put("dance", dance_139).Put("key", (GetK(KEYOF_18, id_125) is var _t144 && Truthy(_t144) ? _t144 : InvokeC(InvokeC(name_127, "toLowerCase", ref _mc143[9]), "replace", ref _mc143[10], NewRegExp(RX0, "[^a-z]", "g"), ((V)(""))))).Put("reward", InvokeC(REWARD_21, "has", ref _mc143[11], id_125)).Put("season", (SEqS(set_129, "spooky") ? V.True : V.False)).Put("pass", (SEqS(flag_141, "pass") ? V.True : V.False)).Put("base", ((!(Truthy(InvokeC(REWARD_21, "has", ref _mc143[12], id_125))) && !SEqS(set_129, "spooky")) ? V.True : V.False)).Getter("art", Fn((V _self145, int _argc146, V _a148, V _a149, V _a150, V _a151, V[] _rest147) => {
MC[] _mc152 = _mc;
if (_self145.IsNullish) _self145 = GlobalV;
return InvokeC(ART_17, "has", ref _mc152[13], id_125);
return default;
}, 0, "art", false)).V;
}, 1, "", true));
SetC(HEROES_13, "ids", InvokeC(InvokeC(ROSTER_22, "filter", ref _mc98[15], Fn((V _arrowThis169, int _argc162, V c_168, V _a165, V _a166, V _a167, V[] _rest163) => {
IC[] _ic170 = _ic;
return (SEq(GetC(c_168, "set", ref _ic170[27]), GetC(HEROES_13, "key", ref _ic170[28])) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc98[16], Fn((V _arrowThis160, int _argc153, V c_159, V _a156, V _a157, V _a158, V[] _rest154) => {
IC[] _ic161 = _ic;
return GetC(c_159, "id", ref _ic161[26]);
}, 1, "", true)), ref _ic97[29]);
SetC(ELEMENTAL_14, "ids", InvokeC(InvokeC(ROSTER_22, "filter", ref _mc98[17], Fn((V _arrowThis187, int _argc180, V c_186, V _a183, V _a184, V _a185, V[] _rest181) => {
IC[] _ic188 = _ic;
return (SEq(GetC(c_186, "set", ref _ic188[31]), GetC(ELEMENTAL_14, "key", ref _ic188[32])) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc98[18], Fn((V _arrowThis178, int _argc171, V c_177, V _a174, V _a175, V _a176, V[] _rest172) => {
IC[] _ic179 = _ic;
return GetC(c_177, "id", ref _ic179[30]);
}, 1, "", true)), ref _ic97[33]);
InvokeC(SETS_12, "forEach", ref _mc98[23], Fn((V _arrowThis196, int _argc189, V s_195, V _a192, V _a193, V _a194, V[] _rest190) => {
MC[] _mc227 = _mc;
IC[] _ic228 = _ic;
SetC(s_195, "ids", InvokeC(InvokeC(InvokeC(ROSTER_22, "filter", ref _mc227[19], Fn((V _arrowThis224, int _argc217, V c_223, V _a220, V _a221, V _a222, V[] _rest218) => {
IC[] _ic225 = _ic;
return ((SEq(GetC(c_223, "set", ref _ic225[37]), GetC(s_195, "key", ref _ic225[38])) ? V.True : V.False) is var _t226 && !Truthy(_t226) ? _t226 : GetC(c_223, "base", ref _ic225[39]));
}, 1, "", true)), "map", ref _mc227[20], Fn((V _arrowThis215, int _argc208, V c_214, V _a211, V _a212, V _a213, V[] _rest209) => {
IC[] _ic216 = _ic;
return GetC(c_214, "id", ref _ic216[36]);
}, 1, "", true)), "sort", ref _mc227[21], Fn((V _arrowThis205, int _argc197, V a_203, V b_204, V _a201, V _a202, V[] _rest198) => {
IC[] _ic206 = _ic;
return (((V)((ToNum(GetC(GetK(ROSTER_22, a_203), "rar", ref _ic206[34])) - ToNum(GetC(GetK(ROSTER_22, b_204), "rar", ref _ic206[35]))))) is var _t207 && Truthy(_t207) ? _t207 : ((V)((ToNum(a_203) - ToNum(b_204)))));
}, 2, "", true)), ref _ic228[40]);
SetC(s_195, "reward", GetC((InvokeC(ROSTER_22, "find", ref _mc227[22], Fn((V _arrowThis236, int _argc229, V c_235, V _a232, V _a233, V _a234, V[] _rest230) => {
IC[] _ic237 = _ic;
return ((SEq(GetC(c_235, "set", ref _ic237[41]), GetC(s_195, "key", ref _ic237[42])) ? V.True : V.False) is var _t238 && !Truthy(_t238) ? _t238 : GetC(c_235, "reward", ref _ic237[43]));
}, 1, "", true)) is var _t239 && Truthy(_t239) ? _t239 : NewObj(0).V), "id", ref _ic228[44]), ref _ic228[45]);
return default;
}, 1, "", true));
SetC(SEASON_15, "ids", InvokeC(InvokeC(ROSTER_22, "filter", ref _mc98[24], Fn((V _arrowThis256, int _argc249, V c_255, V _a252, V _a253, V _a254, V[] _rest250) => {
IC[] _ic257 = _ic;
return GetC(c_255, "season", ref _ic257[47]);
}, 1, "", true)), "map", ref _mc98[25], Fn((V _arrowThis247, int _argc240, V c_246, V _a243, V _a244, V _a245, V[] _rest241) => {
IC[] _ic248 = _ic;
return GetC(c_246, "id", ref _ic248[46]);
}, 1, "", true)), ref _ic97[48]);
STAR_PRICE_23 = Arr(((V)(40D)), ((V)(100D)), ((V)(250D)), ((V)(700D)));
COIN_PRICE_24 = Arr(((V)(1500D)), ((V)(4000D)), ((V)(9000D)), V.Null);
DUPE_25 = Arr(((V)(5D)), ((V)(15D)), ((V)(40D)), ((V)(120D)), ((V)(40D)));
FIN_26 = Arr(Lit(ref _sh[17], _ln[17], ((V)("n")), ((V)("Normal")), ((V)(97.4)), ((V)(0D))), Lit(ref _sh[18], _ln[18], ((V)("s")), ((V)("Shiny")), ((V)(2D)), ((V)(3D))), Lit(ref _sh[19], _ln[19], ((V)("r")), ((V)("Rainbow")), ((V)(0.5)), ((V)(8D))), Lit(ref _sh[20], _ln[20], ((V)("g")), ((V)("Golden")), ((V)(0.1)), ((V)(0D))));
STAGES_27 = Arr(Lit(ref _sh[21], _ln[21], ((V)("Baby")), ((V)(0D)), ((V)(0D))), Lit(ref _sh[22], _ln[22], ((V)("Grown")), ((V)(100D)), ((V)(10D))), Lit(ref _sh[23], _ln[23], ((V)("Best Friend")), ((V)(300D)), ((V)(40D))));
STAGE_FX_28 = Arr(Lit(ref _sh[24], _ln[24], ((V)(0.8)), ((V)(0.72)), (false ? V.True : V.False)), Lit(ref _sh[25], _ln[25], ((V)(1D)), ((V)(1D)), (false ? V.True : V.False)), Lit(ref _sh[26], _ln[26], ((V)(1.04)), ((V)(1.04)), (true ? V.True : V.False)));
CHESTS_29 = Lit(ref _sh[33], _ln[33], Lit(ref _sh[27], _ln[27], Arr(((V)(72D)), ((V)(22D)), ((V)(5D)), ((V)(1D)))), Lit(ref _sh[28], _ln[28], Arr(((V)(55D)), ((V)(33D)), ((V)(9.5)), ((V)(2.5)))), Lit(ref _sh[29], _ln[29], Arr(((V)(30D)), ((V)(45D)), ((V)(20D)), ((V)(5D))), ((V)(1D))), Lit(ref _sh[30], _ln[30], Arr(((V)(0D)), ((V)(50D)), ((V)(38D)), ((V)(12D))), ((V)(1D))), Lit(ref _sh[31], _ln[31], Arr(((V)(0D)), ((V)(0D)), ((V)(70D)), ((V)(30D))), ((V)(1D)), ((V)(3D))), Lit(ref _sh[32], _ln[32], Arr(((V)(50D)), ((V)(30D)), ((V)(15D)), ((V)(5D))), ((V)(1D))));
SET_BONUS_30 = 50D;
SEED_31 = Fn((V _arrowThis264, int _argc258, V _a260, V _a261, V _a262, V _a263, V[] _rest259) => {
MC[] _mc273 = _mc;
return Lit(ref _sh[44], _ln[44], ((V)(1D)), ((V)(1D)), ((V)(600D)), ((V)(180D)), ((V)(18D)), ((V)(4D)), Object_fromEntries(InvokeC(Arr(Arr(((V)(0D)), Lit(ref _sh[37], _ln[37], Lit(ref _sh[36], _ln[36], ((V)(1D)), ((V)(1D))), ((V)("s")), ((V)(1D)), ((V)(160D)))), Arr(((V)(1D)), Lit(ref _sh[39], _ln[39], Lit(ref _sh[38], _ln[38], ((V)(1D))), ((V)("n")), ((V)(2D)), ((V)(320D)))), Arr(((V)(2D)), Lit(ref _sh[41], _ln[41], Lit(ref _sh[40], _ln[40], ((V)(1D)), ((V)(1D))), ((V)("r")), ((V)(0D)), ((V)(40D)))), Arr(((V)(3D)), Lit(ref _sh[43], _ln[43], Lit(ref _sh[42], _ln[42], ((V)(1D))), ((V)("n")), ((V)(0D)), ((V)(70D))))), "concat", ref _mc273[27], InvokeC(Arr(((V)(4D)), ((V)(5D)), ((V)(7D)), ((V)(14D)), ((V)(28D)), ((V)(6D)), ((V)(10D)), ((V)(11D)), ((V)(8D)), ((V)(12D)), ((V)(22D)), ((V)(23D)), ((V)(9D)), ((V)(13D))), "map", ref _mc273[26], FnTup((V _arrowThis272, int _argc265, V id_271, V _a268, V _a269, V _a270, V[] _rest266) => {
return new Tup(id_271, Lit(ref _sh[35], _ln[35], Lit(ref _sh[34], _ln[34], ((V)(1D))), ((V)("n")), ((V)(0D)), ((V)(((ToNum(id_271) * 37D) % 90D)))));
}, 1, "", true)))));
}, 0, "", true);
S_32 = V.Null;
pend_33 = (false ? V.True : V.False);
prof_37 = Fn((V _arrowThis280, int _argc274, V _a276, V _a277, V _a278, V _a279, V[] _rest275) => {
MC[] _mc282 = _mc;
IC[] _ic281 = _ic;
return (Truthy(GetC(GV("window", ref _ic281[51]), "SquishProfile", ref _ic281[52])) ? InvokeC(GetC(GV("window", ref _ic281[49]), "SquishProfile", ref _ic281[50]), "get", ref _mc282[28]) : V.Null);
}, 0, "", true);
API_38 = NewObj(39).Put("RAR", RAR_11).Put("SETS", SETS_12).Put("SEASON", SEASON_15).Put("HEROES", HEROES_13).Put("ELEMENTAL", ELEMENTAL_14).Put("ROSTER", ROSTER_22).Put("STAR_PRICE", STAR_PRICE_23).Put("COIN_PRICE", COIN_PRICE_24).Put("DUPE", DUPE_25).Put("FIN", FIN_26).Put("STAGES", STAGES_27).Put("STAGE_FX", STAGE_FX_28).Put("CHESTS", CHESTS_29).Put("SET_BONUS", ((V)(SET_BONUS_30))).Put("stageOf", Fn((V _self283, int _argc284, V id_290, V _a287, V _a288, V _a289, V[] _rest285) => {
IC[] _ic292 = _ic;
V e_291 = default;
if (_self283.IsNullish) _self283 = GlobalV;
e_291 = GetK(GetC(Call(load_35, V.Undef), "col", ref _ic292[53]), id_290);
return (Truthy(e_291) ? (GetC(e_291, "st", ref _ic292[54]) is var _t293 && Truthy(_t293) ? _t293 : ((V)(0D))) : ((V)(0D)));
return default;
}, 1, "stageOf", false)).Put("headOf", Fn((V _self294, int _argc295, V id_301, V _a298, V _a299, V _a300, V[] _rest296) => {
MC[] _mc316 = _mc;
IC[] _ic314 = _ic;
V c_302 = default;
V v_303 = default;
if (_self294.IsNullish) _self294 = GlobalV;
c_302 = GetK(ROSTER_22, id_301);
v_303 = (c_302 is var _t317 && !Truthy(_t317) ? _t317 : InvokeC((GetC(GV("window", ref _ic314[57]), "CREATURES_V2", ref _ic314[58]) is var _t315 && Truthy(_t315) ? _t315 : Arr()), "find", ref _mc316[30], Fn((V _arrowThis311, int _argc304, V x_310, V _a307, V _a308, V _a309, V[] _rest305) => {
MC[] _mc313 = _mc;
IC[] _ic312 = _ic;
return (SEq(InvokeC(GetC(x_310, "name", ref _ic312[55]), "toLowerCase", ref _mc313[29]), Call(AK_20, V.Undef, GetC(c_302, "key", ref _ic312[56]))) ? V.True : V.False);
}, 1, "", true)));
return (Truthy(v_303) ? GetC(v_303, "head", ref _ic314[59]) : ((V)(20D)));
return default;
}, 1, "headOf", false)).Put("get", Fn((V _arrowThis324, int _argc318, V _a320, V _a321, V _a322, V _a323, V[] _rest319) => {
return Call(load_35, V.Undef);
}, 0, "get", true)).Put("src", Fn((V _arrowThis332, int _argc325, V id_331, V _a328, V _a329, V _a330, V[] _rest326) => {
IC[] _ic335 = _ic;
V c_333 = default;
V k_334 = default;
c_333 = GetK(ROSTER_22, id_331);
k_334 = (c_333 is var _t336 && !Truthy(_t336) ? _t336 : (Truthy(GetK(CARD_9, GetC(c_333, "key", ref _ic335[62]))) ? GetC(c_333, "key", ref _ic335[60]) : Call(AK_20, V.Undef, GetC(c_333, "key", ref _ic335[61]))));
return (Truthy((c_333 is var _t337 && !Truthy(_t337) ? _t337 : GetC(c_333, "art", ref _ic335[63]))) ? ((V)(JsStrBuf.Begin().S("export/tripo/").V(k_334).S("/").V(k_334).S((Truthy(GetK(CARD_9, k_334)) ? JsStrBuf.Begin().S("-card.png?v=").V(GetK(CARD_9, k_334)).End() : string.Concat("-front.svg", (Truthy(GetK(SVGV_8, k_334)) ? JsStrBuf.Begin().S("?v=").V(GetK(SVGV_8, k_334)).End() : "")))).End())) : V.Null);
return default;
}, 1, "src", true)).Put("markArt", Fn((V _self338, int _argc339, V ids_345, V _a342, V _a343, V _a344, V[] _rest340) => {
MC[] _mc355 = _mc;
if (_self338.IsNullish) _self338 = GlobalV;
InvokeC(ids_345, "forEach", ref _mc355[32], Fn((V _arrowThis353, int _argc346, V i_352, V _a349, V _a350, V _a351, V[] _rest347) => {
MC[] _mc354 = _mc;
return InvokeC(ART_17, "add", ref _mc354[31], i_352);
}, 1, "", true));
Call(emit_34, V.Undef);
return default;
}, 1, "markArt", false)).Put("coins", Fn((V _self356, int _argc357, V _a359, V _a360, V _a361, V _a362, V[] _rest358) => {
IC[] _ic364 = _ic;
V p_363 = default;
if (_self356.IsNullish) _self356 = GlobalV;
p_363 = Call(prof_37, V.Undef);
return (Truthy(p_363) ? GetC(p_363, "coins", ref _ic364[64]) : (GetC(Call(load_35, V.Undef), "coins", ref _ic364[65]) is var _t365 && Truthy(_t365) ? _t365 : ((V)(0D))));
return default;
}, 0, "coins", false)).Put("wallet", Fn((V _self366, int _argc367, V _a369, V _a370, V _a371, V _a372, V[] _rest368) => {
MC[] _mc374 = _mc;
IC[] _ic375 = _ic;
V s_373 = default;
if (_self366.IsNullish) _self366 = GlobalV;
s_373 = Call(load_35, V.Undef);
return Lit(ref _sh[45], _ln[45], InvokeC(API_38, "coins", ref _mc374[33]), GetC(s_373, "gems", ref _ic375[66]), GetC(s_373, "stars", ref _ic375[67]));
return default;
}, 0, "wallet", false)).Put("add", Fn((V _self376, int _argc377, V cur_383, V n_384, V _a381, V _a382, V[] _rest378) => {
MC[] _mc387 = _mc;
IC[] _ic386 = _ic;
V s_385 = default;
if (_self376.IsNullish) _self376 = GlobalV;
if (SEqS(cur_383, "coins")) {
if (Truthy(GetC(GV("window", ref _ic386[68]), "SquishProfile", ref _ic386[69]))) {
InvokeC(GetC(GV("window", ref _ic386[70]), "SquishProfile", ref _ic386[71]), "set", ref _mc387[35], Lit(ref _sh[46], _ln[46], ((V)(Max(0D, ToNum(Add(InvokeC(API_38, "coins", ref _mc387[34]), n_384)))))));
} else {
SetC(Call(load_35, V.Undef), "coins", ((V)(Max(0D, ToNum(Add((GetC(S_32, "coins", ref _ic386[72]) is var _t388 && Truthy(_t388) ? _t388 : ((V)(0D))), n_384))))), ref _ic386[73]);
Call(save_36, V.Undef);
}
Call(emit_34, V.Undef);
return (true ? V.True : V.False);
}
s_385 = Call(load_35, V.Undef);
SetK(s_385, cur_383, ((V)(Max(0D, ToNum(Add((GetK(s_385, cur_383) is var _t389 && Truthy(_t389) ? _t389 : ((V)(0D))), n_384))))));
Call(save_36, V.Undef);
return (true ? V.True : V.False);
return default;
}, 2, "add", false)).Put("spend", Fn((V _self390, int _argc391, V cur_397, V n_398, V _a395, V _a396, V[] _rest392) => {
MC[] _mc400 = _mc;
V have_399 = default;
if (_self390.IsNullish) _self390 = GlobalV;
have_399 = (SEqS(cur_397, "coins") ? InvokeC(API_38, "coins", ref _mc400[36]) : (GetK(Call(load_35, V.Undef), cur_397) is var _t401 && Truthy(_t401) ? _t401 : ((V)(0D))));
if (Lt(have_399, n_398)) {
return (false ? V.True : V.False);
}
InvokeC(API_38, "add", ref _mc400[37], cur_397, ((V)((-ToNum(n_398)))));
return (true ? V.True : V.False);
return default;
}, 2, "spend", false)).Put("setWallet", Fn((V _self402, int _argc403, V w_409, V _a406, V _a407, V _a408, V[] _rest404) => {
MC[] _mc420 = _mc;
IC[] _ic421 = _ic;
V s_410 = default;
V ch_411 = default;
if (_self402.IsNullish) _self402 = GlobalV;
s_410 = Call(load_35, V.Undef);
ch_411 = (false ? V.True : V.False);
InvokeC(Arr(((V)("gems")), ((V)("stars"))), "forEach", ref _mc420[38], Fn((V _arrowThis419, int _argc412, V k_418, V _a415, V _a416, V _a417, V[] _rest413) => {
if ((!GetK(w_409, k_418).IsNullish && !SEq(GetK(w_409, k_418), GetK(s_410, k_418)))) {
SetK(s_410, k_418, GetK(w_409, k_418));
ch_411 = (true ? V.True : V.False);
}
return default;
}, 1, "", true));
if ((!GetC(w_409, "coins", ref _ic421[74]).IsNullish && !SEq(GetC(w_409, "coins", ref _ic421[75]), InvokeC(API_38, "coins", ref _mc420[39])))) {
if (Truthy(GetC(GV("window", ref _ic421[76]), "SquishProfile", ref _ic421[77]))) {
InvokeC(GetC(GV("window", ref _ic421[79]), "SquishProfile", ref _ic421[80]), "set", ref _mc420[40], Lit(ref _sh[47], _ln[47], GetC(w_409, "coins", ref _ic421[78])), (true ? V.True : V.False));
} else {
SetC(s_410, "coins", GetC(w_409, "coins", ref _ic421[81]), ref _ic421[82]);
}
ch_411 = (true ? V.True : V.False);
}
if ((!GetC(w_409, "pity", ref _ic421[83]).IsNullish && !SEq(GetC(w_409, "pity", ref _ic421[84]), GetC(s_410, "pity", ref _ic421[85])))) {
SetC(s_410, "pity", GetC(w_409, "pity", ref _ic421[86]), ref _ic421[87]);
ch_411 = (true ? V.True : V.False);
}
if (Truthy(ch_411)) {
Call(save_36, V.Undef);
}
return default;
}, 1, "setWallet", false)).Put("owns", Fn((V _self422, int _argc423, V id_429, V _a426, V _a427, V _a428, V[] _rest424) => {
MC[] _mc434 = _mc;
IC[] _ic431 = _ic;
V p_430 = default;
if (_self422.IsNullish) _self422 = GlobalV;
if (Truthy(GetK(GetC(Call(load_35, V.Undef), "col", ref _ic431[88]), id_429))) {
return (true ? V.True : V.False);
}
p_430 = Call(prof_37, V.Undef);
return (!(!(Truthy(((p_430 is var _t432 && !Truthy(_t432) ? _t432 : (LtN(id_429, 30D) ? V.True : V.False)) is var _t435 && !Truthy(_t435) ? _t435 : InvokeC((GetC(p_430, "owned", ref _ic431[89]) is var _t433 && Truthy(_t433) ? _t433 : Arr()), "includes", ref _mc434[41], id_429))))) ? V.True : V.False);
return default;
}, 1, "owns", false)).Put("entry", Fn((V _self436, int _argc437, V id_443, V _a440, V _a441, V _a442, V[] _rest438) => {
MC[] _mc446 = _mc;
IC[] _ic445 = _ic;
V s_444 = default;
if (_self436.IsNullish) _self436 = GlobalV;
s_444 = Call(load_35, V.Undef);
if (Truthy(((!(Truthy(GetK(GetC(s_444, "col", ref _ic445[90]), id_443))) ? V.True : V.False) is var _t447 && !Truthy(_t447) ? _t447 : InvokeC(API_38, "owns", ref _mc446[42], id_443)))) {
SetK(GetC(s_444, "col", ref _ic445[91]), id_443, Lit(ref _sh[49], _ln[49], Lit(ref _sh[48], _ln[48], ((V)(1D))), ((V)("n")), ((V)(0D)), ((V)(0D))));
Call(save_36, V.Undef, (true ? V.True : V.False));
}
return (GetK(GetC(s_444, "col", ref _ic445[92]), id_443) is var _t448 && Truthy(_t448) ? _t448 : V.Null);
return default;
}, 1, "entry", false)).Put("ownedIds", Fn((V _self449, int _argc450, V _a452, V _a453, V _a454, V _a455, V[] _rest451) => {
MC[] _mc475 = _mc;
if (_self449.IsNullish) _self449 = GlobalV;
return InvokeC(InvokeC(ROSTER_22, "filter", ref _mc475[44], Fn((V _arrowThis472, int _argc465, V c_471, V _a468, V _a469, V _a470, V[] _rest466) => {
MC[] _mc474 = _mc;
IC[] _ic473 = _ic;
return InvokeC(API_38, "owns", ref _mc474[43], GetC(c_471, "id", ref _ic473[94]));
}, 1, "", true)), "map", ref _mc475[45], Fn((V _arrowThis463, int _argc456, V c_462, V _a459, V _a460, V _a461, V[] _rest457) => {
IC[] _ic464 = _ic;
return GetC(c_462, "id", ref _ic464[93]);
}, 1, "", true));
return default;
}, 0, "ownedIds", false)).Put("setInfo", Fn((V _self476, int _argc477, V key_483, V _a480, V _a481, V _a482, V[] _rest478) => {
MC[] _mc495 = _mc;
IC[] _ic496 = _ic;
V st_484 = default;
V have_485 = default;
if (_self476.IsNullish) _self476 = GlobalV;
st_484 = InvokeC(SETS_12, "find", ref _mc495[46], Fn((V _arrowThis493, int _argc486, V s_492, V _a489, V _a490, V _a491, V[] _rest487) => {
IC[] _ic494 = _ic;
return (SEq(GetC(s_492, "key", ref _ic494[95]), key_483) ? V.True : V.False);
}, 1, "", true));
have_485 = GetLen(InvokeC(GetC(st_484, "ids", ref _ic496[97]), "filter", ref _mc495[47], GetC(API_38, "owns", ref _ic496[96])));
return Lit(ref _sh[50], _ln[50], have_485, GetLen(GetC(st_484, "ids", ref _ic496[98])), (SEq(have_485, GetLen(GetC(st_484, "ids", ref _ic496[99]))) ? V.True : V.False), InvokeC(API_38, "owns", ref _mc495[48], GetC(st_484, "reward", ref _ic496[100])));
return default;
}, 1, "setInfo", false)).Put("grant", Fn((V _self497, int _argc498, V id_504, V f_505, V _a502, V _a503, V[] _rest499) => {
MC[] _mc511 = _mc;
IC[] _ic512 = _ic;
V s_506 = default;
V c_507 = default;
V e_508 = default;
V @out_509 = default;
if (_self497.IsNullish) _self497 = GlobalV;
f_505 = (f_505 is var _t510 && Truthy(_t510) ? _t510 : ((V)("n")));
s_506 = Call(load_35, V.Undef);
c_507 = GetK(ROSTER_22, id_504);
e_508 = InvokeC(API_38, "entry", ref _mc511[49], id_504);
@out_509 = Lit(ref _sh[51], _ln[51], id_504, (!(Truthy(e_508)) ? V.True : V.False), (false ? V.True : V.False), ((V)(0D)), V.Null);
if (!(Truthy(e_508))) {
SetK(GetC(s_506, "col", ref _ic512[101]), id_504, Lit(ref _sh[52], _ln[52], NewObj(2).Put("n", ((V)(1D))).PutK(f_505, ((V)(1D))).V, f_505, ((V)(0D)), ((V)(0D))));
} else {
if (!(Truthy(GetK(GetC(e_508, "f", ref _ic512[102]), f_505)))) {
SetK(GetC(e_508, "f", ref _ic512[103]), f_505, ((V)(1D)));
SetC(@out_509, "newFinish", (true ? V.True : V.False), ref _ic512[104]);
} else {
SetC(@out_509, "stars", ((V)((ToNum(GetK(DUPE_25, GetC(c_507, "rar", ref _ic512[105]))) * (!SEqS(f_505, "n") ? 2D : 1D)))), ref _ic512[106]);
}
}
OpSetC(s_506, "stars", 0, GetC(@out_509, "stars", ref _ic512[107]), ref _ic512[108]);
if (Truthy(GetC(c_507, "base", ref _ic512[109]))) {
V st_513 = default;
st_513 = InvokeC(SETS_12, "find", ref _mc511[50], Fn((V _arrowThis521, int _argc514, V x_520, V _a517, V _a518, V _a519, V[] _rest515) => {
IC[] _ic522 = _ic;
return (SEq(GetC(x_520, "key", ref _ic522[110]), GetC(c_507, "set", ref _ic522[111])) ? V.True : V.False);
}, 1, "", true));
if (Truthy((((st_513 is var _t523 && !Truthy(_t523) ? _t523 : (!GetC(st_513, "reward", ref _ic512[112]).IsNullish ? V.True : V.False)) is var _t524 && !Truthy(_t524) ? _t524 : (!(Truthy(GetK(GetC(s_506, "col", ref _ic512[113]), GetC(st_513, "reward", ref _ic512[114])))) ? V.True : V.False)) is var _t525 && !Truthy(_t525) ? _t525 : InvokeC(GetC(st_513, "ids", ref _ic512[116]), "every", ref _mc511[51], GetC(API_38, "owns", ref _ic512[115]))))) {
SetK(GetC(s_506, "col", ref _ic512[117]), GetC(st_513, "reward", ref _ic512[118]), Lit(ref _sh[54], _ln[54], Lit(ref _sh[53], _ln[53], ((V)(1D))), ((V)("n")), ((V)(0D)), ((V)(0D))));
OpSetC(s_506, "stars", 0, ((V)(SET_BONUS_30)), ref _ic512[119]);
SetC(@out_509, "reward", GetC(st_513, "reward", ref _ic512[120]), ref _ic512[121]);
}
}
Call(save_36, V.Undef);
return @out_509;
return default;
}, 2, "grant", false)).Put("addXp", Fn((V _self526, int _argc527, V id_533, V n_534, V _a531, V _a532, V[] _rest528) => {
MC[] _mc536 = _mc;
IC[] _ic537 = _ic;
V e_535 = default;
if (_self526.IsNullish) _self526 = GlobalV;
e_535 = InvokeC(API_38, "entry", ref _mc536[52], id_533);
if ((!(Truthy(e_535)) || !(Truthy(n_534)))) {
return default;
}
SetC(e_535, "xp", Add((GetC(e_535, "xp", ref _ic537[122]) is var _t538 && Truthy(_t538) ? _t538 : ((V)(0D))), n_534), ref _ic537[123]);
Call(save_36, V.Undef, (true ? V.True : V.False));
Call(GV("clearTimeout", ref _ic537[126]), V.Undef, GetC(API_38, "_xpT", ref _ic537[125]));
SetC(API_38, "_xpT", Call(GV("setTimeout", ref _ic537[127]), V.Undef, emit_34, ((V)(400D))), ref _ic537[128]);
return default;
}, 2, "addXp", false)).Put("growInfo", Fn((V _self539, int _argc540, V id_546, V _a543, V _a544, V _a545, V[] _rest541) => {
MC[] _mc549 = _mc;
IC[] _ic550 = _ic;
V e_547 = default;
V next_548 = default;
if (_self539.IsNullish) _self539 = GlobalV;
e_547 = InvokeC(API_38, "entry", ref _mc549[53], id_546);
if (!(Truthy(e_547))) {
return V.Null;
}
next_548 = GetK(STAGES_27, Add(GetC(e_547, "st", ref _ic550[129]), ((V)(1D))));
if (!(Truthy(next_548))) {
return Lit(ref _sh[55], _ln[55], GetC(e_547, "st", ref _ic550[130]), (true ? V.True : V.False), GetC(e_547, "xp", ref _ic550[131]));
}
return Lit(ref _sh[56], _ln[56], GetC(e_547, "st", ref _ic550[132]), (false ? V.True : V.False), GetC(e_547, "xp", ref _ic550[133]), GetC(next_548, "xp", ref _ic550[134]), GetC(next_548, "stars", ref _ic550[135]), (Ge(GetC(e_547, "xp", ref _ic550[136]), GetC(next_548, "xp", ref _ic550[137])) ? V.True : V.False), (Ge(GetC(Call(load_35, V.Undef), "stars", ref _ic550[138]), GetC(next_548, "stars", ref _ic550[139])) ? V.True : V.False), GetC(next_548, "name", ref _ic550[140]));
return default;
}, 1, "growInfo", false)).Put("grow", Fn((V _self551, int _argc552, V id_558, V _a555, V _a556, V _a557, V[] _rest553) => {
MC[] _mc561 = _mc;
IC[] _ic562 = _ic;
V g_559 = default;
V s_560 = default;
if (_self551.IsNullish) _self551 = GlobalV;
g_559 = InvokeC(API_38, "growInfo", ref _mc561[54], id_558);
if (Truthy(((((!(Truthy(g_559)) ? V.True : V.False) is var _t563 && Truthy(_t563) ? _t563 : GetC(g_559, "max", ref _ic562[141])) is var _t564 && Truthy(_t564) ? _t564 : (!(Truthy(GetC(g_559, "xpOk", ref _ic562[142]))) ? V.True : V.False)) is var _t565 && Truthy(_t565) ? _t565 : (!(Truthy(GetC(g_559, "starsOk", ref _ic562[143]))) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
s_560 = Call(load_35, V.Undef);
OpSetC(s_560, "stars", 1, GetC(g_559, "needStars", ref _ic562[144]), ref _ic562[145]);
IncM(GetK(GetC(s_560, "col", ref _ic562[146]), id_558), "st", 1D, false);
if (SEqN(GetC(GetK(GetC(s_560, "col", ref _ic562[147]), id_558), "st", ref _ic562[148]), 2D)) {
OpSetC(s_560, "stars", 0, ((V)(0D)), ref _ic562[149]);
}
Call(save_36, V.Undef);
return (true ? V.True : V.False);
return default;
}, 1, "grow", false)).Put("finishPrice", Fn((V _self566, int _argc567, V id_573, V f_574, V _a571, V _a572, V[] _rest568) => {
MC[] _mc586 = _mc;
IC[] _ic587 = _ic;
V c_575 = default;
V F_576 = default;
if (_self566.IsNullish) _self566 = GlobalV;
c_575 = GetK(ROSTER_22, id_573);
F_576 = InvokeC(FIN_26, "find", ref _mc586[55], Fn((V _arrowThis584, int _argc577, V x_583, V _a580, V _a581, V _a582, V[] _rest578) => {
IC[] _ic585 = _ic;
return (SEq(GetC(x_583, "k", ref _ic585[150]), f_574) ? V.True : V.False);
}, 1, "", true));
if ((((!(Truthy(c_575)) || !(Truthy(F_576))) || !(Truthy(GetC(F_576, "x", ref _ic587[151])))) || GtN(GetC(c_575, "rar", ref _ic587[152]), 3D))) {
return V.Null;
}
return ((V)((ToNum(GetK(STAR_PRICE_23, GetC(c_575, "rar", ref _ic587[153]))) * ToNum(GetC(F_576, "x", ref _ic587[154])))));
return default;
}, 2, "finishPrice", false)).Put("buyFinish", Fn((V _self588, int _argc589, V id_595, V f_596, V _a593, V _a594, V[] _rest590) => {
MC[] _mc599 = _mc;
IC[] _ic600 = _ic;
V p_597 = default;
V e_598 = default;
if (_self588.IsNullish) _self588 = GlobalV;
p_597 = InvokeC(API_38, "finishPrice", ref _mc599[56], id_595, f_596);
e_598 = InvokeC(API_38, "entry", ref _mc599[57], id_595);
if (Truthy(((((!(Truthy(p_597)) || !(Truthy(e_598))) ? V.True : V.False) is var _t601 && Truthy(_t601) ? _t601 : GetK(GetC(e_598, "f", ref _ic600[155]), f_596)) is var _t602 && Truthy(_t602) ? _t602 : (Lt(GetC(Call(load_35, V.Undef), "stars", ref _ic600[156]), p_597) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
OpSetC(S_32, "stars", 1, p_597, ref _ic600[157]);
SetK(GetC(e_598, "f", ref _ic600[158]), f_596, ((V)(1D)));
SetC(e_598, "eq", f_596, ref _ic600[159]);
Call(save_36, V.Undef);
return (true ? V.True : V.False);
return default;
}, 2, "buyFinish", false)).Put("equip", Fn((V _self603, int _argc604, V id_610, V f_611, V _a608, V _a609, V[] _rest605) => {
MC[] _mc613 = _mc;
IC[] _ic614 = _ic;
V e_612 = default;
if (_self603.IsNullish) _self603 = GlobalV;
e_612 = InvokeC(API_38, "entry", ref _mc613[58], id_610);
if ((!(Truthy(e_612)) || !(Truthy(GetK(GetC(e_612, "f", ref _ic614[160]), f_611))))) {
return (false ? V.True : V.False);
}
SetC(e_612, "eq", f_611, ref _ic614[161]);
Call(save_36, V.Undef);
return (true ? V.True : V.False);
return default;
}, 2, "equip", false)).Put("finishOf", Fn((V _self615, int _argc616, V id_622, V _a619, V _a620, V _a621, V[] _rest617) => {
IC[] _ic624 = _ic;
V e_623 = default;
if (_self615.IsNullish) _self615 = GlobalV;
e_623 = GetK(GetC(Call(load_35, V.Undef), "col", ref _ic624[162]), id_622);
return (Truthy(e_623) ? (GetC(e_623, "eq", ref _ic624[163]) is var _t625 && Truthy(_t625) ? _t625 : ((V)("n"))) : ((V)("n")));
return default;
}, 1, "finishOf", false)).Put("buy", Fn((V _self626, int _argc627, V id_633, V cur_634, V _a631, V _a632, V[] _rest628) => {
MC[] _mc638 = _mc;
IC[] _ic637 = _ic;
V c_635 = default;
V price_636 = default;
if (_self626.IsNullish) _self626 = GlobalV;
c_635 = GetK(ROSTER_22, id_633);
if (Truthy(((((!(Truthy(c_635)) || !(Truthy(GetC(c_635, "base", ref _ic637[164])))) || !(Truthy(GetC(c_635, "art", ref _ic637[165])))) ? V.True : V.False) is var _t639 && Truthy(_t639) ? _t639 : InvokeC(API_38, "owns", ref _mc638[59], id_633)))) {
return V.Null;
}
price_636 = (SEqS(cur_634, "stars") ? GetK(STAR_PRICE_23, GetC(c_635, "rar", ref _ic637[166])) : GetK(COIN_PRICE_24, GetC(c_635, "rar", ref _ic637[167])));
if ((!(Truthy(price_636)) || !(Truthy(InvokeC(API_38, "spend", ref _mc638[60], cur_634, price_636))))) {
return V.Null;
}
return InvokeC(API_38, "grant", ref _mc638[61], id_633, ((V)("n")));
return default;
}, 2, "buy", false)).Put("roll", Fn((V _self640, int _argc641, V tier_647, V _a644, V _a645, V _a646, V[] _rest642) => {
MC[] _mc664 = _mc;
IC[] _ic660 = _ic;
V T_648 = default;
V s_649 = default;
V odds_650 = default;
double x_651 = 0;
double r_652 = 0;
V pool_653 = default;
V w_654 = default;
double y_655 = 0;
double k_656 = 0;
V m_657 = default;
double fr_658 = 0;
V f_659 = default;
if (_self640.IsNullish) _self640 = GlobalV;
T_648 = (GetK(CHESTS_29, tier_647) is var _t661 && Truthy(_t661) ? _t661 : GetC(CHESTS_29, "basic", ref _ic660[168]));
s_649 = Call(load_35, V.Undef);
if (Truthy(GetC(T_648, "gp", ref _ic660[169]))) {
SetC(s_649, "pity", Add((GetC(s_649, "pity", ref _ic660[170]) is var _t662 && Truthy(_t662) ? _t662 : ((V)(0D))), ((V)(1D))), ref _ic660[171]);
}
SetC(s_649, "epic", Add((GetC(s_649, "epic", ref _ic660[172]) is var _t663 && Truthy(_t663) ? _t663 : ((V)(0D))), ((V)(1D))), ref _ic660[173]);
odds_650 = GetC(T_648, "odds", ref _ic660[174]);
x_651 = (ToNum(InvokeC(GV("Math", ref _ic660[175]), "random", ref _mc664[62])) * ToNum(InvokeC(odds_650, "reduce", ref _mc664[63], Fn((V _arrowThis673, int _argc665, V a_671, V b_672, V _a669, V _a670, V[] _rest666) => {
return Add(a_671, b_672);
}, 2, "", true), ((V)(0D)))));
r_652 = 0D;
{
while (true) {
if (!((r_652 < 3D))) break;
if (Lt(((V)(x_651)), GetIdx(odds_650, r_652))) {
break;
}
x_651 = (x_651 - ToNum(GetIdx(odds_650, r_652)));
r_652++;
}
}
if (Truthy((GetC(T_648, "gp", ref _ic660[176]) is var _t675 && !Truthy(_t675) ? _t675 : (GeN(GetC(s_649, "pity", ref _ic660[177]), 30D) ? V.True : V.False)))) {
r_652 = 3D;
}
if (((r_652 < 2D) && GeN(GetC(s_649, "epic", ref _ic660[178]), 10D))) {
r_652 = 2D;
}
if ((r_652 == 3D)) {
SetC(s_649, "pity", ((V)(0D)), ref _ic660[179]);
}
if ((r_652 >= 2D)) {
SetC(s_649, "epic", ((V)(0D)), ref _ic660[180]);
}
pool_653 = InvokeC(ROSTER_22, "filter", ref _mc664[64], Fn((V _arrowThis683, int _argc676, V c_682, V _a679, V _a680, V _a681, V[] _rest677) => {
IC[] _ic684 = _ic;
return (((Truthy(GetC(T_648, "season", ref _ic684[184])) ? (GetC(c_682, "season", ref _ic684[181]) is var _t685 && !Truthy(_t685) ? _t685 : (!(Truthy(GetC(c_682, "pass", ref _ic684[182]))) ? V.True : V.False)) : GetC(c_682, "base", ref _ic684[183])) is var _t686 && !Truthy(_t686) ? _t686 : (SEqN(GetC(c_682, "rar", ref _ic684[185]), r_652) ? V.True : V.False)) is var _t687 && !Truthy(_t687) ? _t687 : GetC(c_682, "art", ref _ic684[186]));
}, 1, "", true));
if (!(Truthy(GetLen(pool_653)))) {
pool_653 = InvokeC(InvokeC(InvokeC(ROSTER_22, "filter", ref _mc664[65], Fn((V _arrowThis716, int _argc709, V c_715, V _a712, V _a713, V _a714, V[] _rest710) => {
IC[] _ic717 = _ic;
return ((GetC(c_715, "base", ref _ic717[191]) is var _t718 && !Truthy(_t718) ? _t718 : GetC(c_715, "art", ref _ic717[192])) is var _t719 && !Truthy(_t719) ? _t719 : (LeN(GetC(c_715, "rar", ref _ic717[193]), r_652) ? V.True : V.False));
}, 1, "", true)), "sort", ref _mc664[66], Fn((V _arrowThis707, int _argc699, V a_705, V b_706, V _a703, V _a704, V[] _rest700) => {
IC[] _ic708 = _ic;
return ((V)((ToNum(GetC(b_706, "rar", ref _ic708[189])) - ToNum(GetC(a_705, "rar", ref _ic708[190])))));
}, 2, "", true)), "filter", ref _mc664[67], Fn((V _arrowThis697, int _argc688, V c_694, V i_695, V a_696, V _a693, V[] _rest689) => {
IC[] _ic698 = _ic;
return (SEq(GetC(c_694, "rar", ref _ic698[187]), GetC(GetI(a_696, 0), "rar", ref _ic698[188])) ? V.True : V.False);
}, 3, "", true));
}
w_654 = InvokeC(pool_653, "map", ref _mc664[69], Fn((V _arrowThis727, int _argc720, V c_726, V _a723, V _a724, V _a725, V[] _rest721) => {
MC[] _mc729 = _mc;
IC[] _ic728 = _ic;
return ((V)((Truthy(InvokeC(API_38, "owns", ref _mc729[68], GetC(c_726, "id", ref _ic728[194]))) ? 1D : 3D)));
}, 1, "", true));
y_655 = (ToNum(InvokeC(GV("Math", ref _ic660[195]), "random", ref _mc664[70])) * ToNum(InvokeC(w_654, "reduce", ref _mc664[71], Fn((V _arrowThis738, int _argc730, V a_736, V b_737, V _a734, V _a735, V[] _rest731) => {
return Add(a_736, b_737);
}, 2, "", true), ((V)(0D)))));
k_656 = 0D;
{
while (true) {
if (!((k_656 < (ToNum(GetLen(pool_653)) - 1D)))) break;
if (Lt(((V)(y_655)), GetIdx(w_654, k_656))) {
break;
}
y_655 = (y_655 - ToNum(GetIdx(w_654, k_656)));
k_656++;
}
}
m_657 = (GetC(T_648, "fx", ref _ic660[196]) is var _t740 && Truthy(_t740) ? _t740 : ((V)(1D)));
fr_658 = (ToNum(InvokeC(GV("Math", ref _ic660[197]), "random", ref _mc664[72])) * 100D);
f_659 = ((V)(((fr_658 < (0.1 * ToNum(m_657))) ? "g" : ((fr_658 < (0.6 * ToNum(m_657))) ? "r" : ((fr_658 < (2.6 * ToNum(m_657))) ? "s" : "n")))));
Call(save_36, V.Undef, (true ? V.True : V.False));
return Lit(ref _sh[57], _ln[57], GetC(GetIdx(pool_653, k_656), "id", ref _ic660[198]), ((V)(r_652)), f_659);
return default;
}, 1, "roll", false)).Put("reset", Fn((V _self741, int _argc742, V _a744, V _a745, V _a746, V _a747, V[] _rest743) => {
if (_self741.IsNullish) _self741 = GlobalV;
S_32 = Call(SEED_31, V.Undef);
Call(save_36, V.Undef);
return default;
}, 0, "reset", false)).V;
InvokeC(GV("window", ref _ic97[201]), "addEventListener", ref _mc98[73], ((V)("storage")), Fn((V _arrowThis755, int _argc748, V e_754, V _a751, V _a752, V _a753, V[] _rest749) => {
IC[] _ic756 = _ic;
if (SEq(GetC(e_754, "key", ref _ic756[199]), KEY_10)) {
S_32 = V.Null;
Call(emit_34, V.Undef);
}
if (SEqS(GetC(e_754, "key", ref _ic756[200]), "squishsquad.profile.v1")) {
Call(emit_34, V.Undef);
}
return default;
}, 1, "", true));
InvokeC(GV("window", ref _ic97[202]), "addEventListener", ref _mc98[74], ((V)("squishprofile")), emit_34);
SetC(GV("window", ref _ic97[203]), "SquishSquad", API_38, ref _ic97[204]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
