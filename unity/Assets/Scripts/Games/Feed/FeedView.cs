// The kitchen feeding game (2026-11-30, the user's design): one of the squad stands in the middle of the kitchen (the
// eye-level kitchen made of the catalog's pieces: Resources/Feed/kitchen.png, tools/unity/export-feed.mjs) with all
// 20 foods round it on plates (the user: all of them at once), two curved columns of five a side; they are the rig's
// own (its eat_ moves). Pick one up and
// the creature reacts by the food's level in its list (FoodLists: 5 can't wait .. 1 doesn't want it: the rig's
// feed_want<n>), its eyes and head following the food (the rig's gaze: IFeedRig.Gaze); let go over it and it eats
// (its own eat_<food>, marked with the level: IFeedRig.Mark). Every food is eaten (the user: "even the food they don't
// like, we need to make them eat it") and every meal ends smoothly by the level (the user: "should be smooth"): a
// favourite's joy, a pleased smile, a "meh", a "yuck"; a hot pepper's "fire fire" or a lemon's shiver only for those who
// don't like it (those who do: red and beaming / one pucker, then a smile). The rig picks the ending (feed-moves.js),
// at the end of the meal. Let go anywhere else: back to the plate. Each meal moves the creature's meter (the user: in
// place of the "Feed <name>" title): by the food's level, more for a higher one, the lowest takes a little off (Gain);
// kept per creature by the host (MeterLoad / MeterSave).
//
// (2026-12-08, the user: "when you press the option to play you should have just like in the other rooms, a page that
// shows you the game and then once you click it you choose which characters you want to feed (and then that means you
// need to get rid of the arrows we had at the top of the food meter)"): one creature at a time, picked before the game
// (FeedFlowView's WHO'S HUNGRY?), Feed(key) for the next one; no arrows. And "food now need to have counters on them in
// the food minigame so that we know how much is left": each plate's count (the kitchen's stock, House/HouseFood, through
// CountOf / OpenOf), a meal uses one (Used); none left or its fridge not bought: the food greyed, a tap says why.
//
// (2026-12-19, the user's sketch: "the red half circle will be a plate that is possible to spin or rotate up and down
// like a gondola ... we will display 6 food types and add the arrows so people know they can spin it", no more food
// on the right): the foods ride a big platter at the left edge, its centre just off the screen so half of it shows. All
// 20 sit round its ring, 18 degrees apart (a real wheel: it turns all the way round), upright as it turns, like a
// gondola's cabins; at rest six whole plates show and the next ones peek in at the top and the bottom. A finger turns it
// (up or down on the platter, or up or down from a plate: a food is picked up by a drag towards the creature, or by
// holding it); let go, it coasts and settles with six in view; the two gold arrows on it turn it a plate at a time and
// nudge now and then till it's first turned. Each plate going by clicks (Sfx "tick"). Round it in the fridges' order
// (RingFoods: House/HouseFood.ByTier), so the starter foods show first. The platter and the arrows are drawn here (no
// picture files).
//
// Pure C# (tools/unity/feed-test drives it on the compiled rig and draws its frames): the pieces are kept objects in a
// reused list, their markup made once (the plates, the foods, the buttons) or when a name changes (the title); each
// frame only their places and opacities move (OPTIMIZATION.md: nothing allocated per frame). Sizes in dp (the screen's
// height 384 on a phone held sideways).
using System;
using System.Collections.Generic;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Feed
{
    /// <summary>The creature's rig, as the feeding game drives it.</summary>
    public interface IFeedRig
    {
        void Play(string move);
        /// <summary>Look at x, y on the creature's 0-100 box (on), or about on its own (off).</summary>
        void Gaze(bool on, double x, double y);
        /// <summary>The move it's in now ("idle" once a move is over).</summary>
        string MoveNow();
        /// <summary>The next meal's food level (1..5: its ending, smooth, by the level; 1-2 with a reluctant face on the
        /// meal; feed-moves.js), or 0: none (the mark cleared).</summary>
        void Mark(int level);
    }

    public sealed class FeedView : IScreenView
    {
        public const int Slots = 20;   // (every food, each on its own plate: food i on plate i)
        const double PlateD = 52, FoodMax = 36, HeldScale = 1.35, BackMs = 320, PopMs = 260, PollMs = 150;
        static readonly string[] WantMove = { null, "feed_want1", "feed_want2", "feed_want3", "feed_want4", "feed_want5" };
        static readonly string[] EatMove = new string[FoodLists.Foods.Length];

        // the platter: the foods round its ring in the fridges' order (House/HouseFood.ByTier), Gap degrees apart; at rest
        // ring place k is at RestTop + k * Gap (y down: the first at the top), six of them on screen (-45 .. +45)
        public static readonly string[] RingFoods =
        {
            "apple", "banana", "carrot", "corn", "strawberry", "watermelon", "lemon", "pepper", "juice", "noodles",
            "fish", "cookie", "pizza", "burger", "sushi", "popsicle", "donut", "cupcake", "icecream", "lollipop",
        };
        public const double Gap = 360.0 / Slots, RestTop = -45;
        const double Slop = 9, HoldMs = 220, ArrowStepMs = 340, NudgeEvery = 2600, NudgeMs = 700, TickGapMs = 45;
        static readonly int[] PlaceOf = new int[FoodLists.Foods.Length];   // (a food's place round the ring)
        static FeedView()
        {
            for (int i = 0; i < FoodLists.Foods.Length; i++) EatMove[i] = "eat_" + FoodLists.Foods[i];
            for (int i = 0; i < PlaceOf.Length; i++) { int k = Array.IndexOf(RingFoods, FoodLists.Foods[i]); PlaceOf[i] = k >= 0 ? k : i; }
        }

        /// <summary>A sound to play: pick, give, love, no, back, tap.</summary>
        public Action<string> Sfx;
        /// <summary>Back out (the back button).</summary>
        public Action OnBack;
        /// <summary>The creature's rig (set by the host once it's mounted; null: nothing to drive yet).</summary>
        public IFeedRig Rig;
        /// <summary>A creature's meter as kept (0..100; null: none yet), and keeping it after a meal.</summary>
        public Func<string, double?> MeterLoad;
        public Action<string, double> MeterSave;
        /// <summary>A food given and eaten, by its level for this creature (1..5; 5: its favourite). The achievements
        /// (2026-12-11): the host counts it.</summary>
        public Action<int> Ate;
        /// <summary>What a meal does to the meter, by the food's level (1..5): the user's "higher level gives more to the
        /// bar, the lowest one either adds very few or even deducts some".</summary>
        public static readonly int[] Gain = { 0, -5, 3, 8, 14, 22 };
        public const double MeterStart = 25, GainDelayMs = 1600, MeterMs = 700, DeltaMs = 1000;
        const float MeterW = 250, MeterH = 34;
        readonly string[] _meterSvg = new string[101];   // (each whole percent's drawing, made once when first shown)
        readonly string[] _deltaSvg = new string[6]; readonly float[] _deltaW = new float[6];
        string _meterFor; double _meter, _mFrom, _mTo, _mT0 = -1; int _mShown = -1;
        int _gainLv; double _gainAt = -1;
        readonly ScreenPiece _delta; int _deltaLv; double _deltaT0 = -1;
        /// <summary>The meter's value now (0..100) and as shown (it fills over MeterMs).</summary>
        public double Meter => _meter;
        public int MeterShown => _mShown;

        readonly float _w, _h;
        readonly Func<double> _now;
        readonly Func<string, string> _nameOf;
        string _key;
        /// <summary>The creature being fed.</summary>
        public string Key => _key;

        /// <summary>The kitchen's stock (House/HouseFood): how many of a food are left; null: no counts (every food free:
        /// the tests). Is a food open (its fridge bought; null: all), one used (a meal given), what a locked food's tap
        /// says, and the stock's version (the badges are drawn again only when it changes).</summary>
        public Func<string, int> CountOf;
        public Func<string, bool> OpenOf;
        public Action<string> Used;
        public Func<string, string> LockText;
        public Func<int> StockVersion;

        // layout (dp)
        public double BoxX, BoxY, BoxS;     // the creature's 0-100 box on screen
        readonly double[] _sx = new double[Slots], _sy = new double[Slots];   // each food's plate now (its centre)
        readonly bool[] _vis = new bool[Slots];                                // (on the screen now)
        double _bgW, _bgH, _bgX, _bgY;
        double _pcx, _pcy, _ringR, _platR, _arrowR;                           // the platter: centre, the plates' ring, its rim, the arrows'
        double _platW;

        // the platter's turn: ring place k at _rot + k * Gap degrees; a turn to a rest under way (eased out, from the
        // finger's speed); a finger turning it (its angle round the centre, unwrapped, and its speed)
        double _rot = RestTop, _spinFrom, _spinTo = RestTop, _spinT0 = -1, _spinMs;
        bool _turning, _spunOnce; double _grabA, _grabRot, _fingerA, _lastA, _velA, _velT, _vel;
        int _tickK; double _tickAt = -1e9; double _openAt = double.NaN;
        /// <summary>The platter's turn (degrees: the first ring place's angle) and whether a finger or a coast is turning it.</summary>
        public double Turn => _rot;
        public bool Spinning => _turning || _spinT0 >= 0;

        // pieces (made once)
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(40);
        readonly ScreenPiece _bg, _creature, _back, _title, _hint, _note, _platter, _arrowUp, _arrowDown;
        double _upX, _upY, _dnX, _dnY;   // (the arrows' pieces' places at rest)
        readonly ScreenPiece[] _badge = new ScreenPiece[Slots];
        readonly int[] _badgeFor = new int[Slots];   // (the count drawn; -1 locked; int.MinValue none yet)
        readonly bool[] _out = new bool[Slots];      // (none left or locked: greyed, not picked up)
        int _stockV = int.MinValue; double _noteAt = -1e9;
        readonly ScreenPiece[] _plate = new ScreenPiece[Slots];
        readonly ScreenPiece[] _food;
        readonly double[] _fw, _fh;
        string _titleFor;

        // state
        public int Held { get; private set; } = -1;    // the food in the player's hand (its index in Foods)
        double _hx, _hy;                                // where it is (the finger, dp)
        int _flying = -1; double _flyT0, _flyX, _flyY, _flyDelay;   // a food going back to its plate
        int _eating = -1; double _eatT0, _pollAt; bool _seenMove; string _busyMove;
        int _popping = -1; double _popT0;
        bool _hintOff; double _hintOffT0 = -1;
        string _press;                                  // a button held down
        int _given; bool _marked;
        int _pend = -1; double _downX, _downY, _downT;  // a plate pressed: a food picked up or the platter turned, by the move

        public FeedView(float wDp, float hDp, IList<string> squad, string first, Func<string, string> nameOf, Func<string, string> readText, Func<double> now)
        {
            _w = wDp; _h = hDp; _now = now;
            _key = !string.IsNullOrEmpty(first) ? first : squad != null && squad.Count > 0 ? squad[0] : "mittens";
            _nameOf = nameOf ?? (k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1));
            Layout();

            _bg = new ScreenPiece { Id = "feed bg", Picture = "Feed/kitchen", W = (float)_bgW, H = (float)_bgH, Transform = Affine.Translate(_bgX, _bgY) };
            _creature = new ScreenPiece { Id = "feed creature", Slot = true, W = (float)BoxS, H = (float)BoxS, Transform = Affine.Translate(BoxX, BoxY) };
            _platter = new ScreenPiece { Id = "feed platter", Svg = PlatterSvg(), W = (float)_platW, H = _h, Transform = Affine.Translate(0, 0) };
            var (us, ux, uy, uw, uh) = CurvedArrow(_arrowR, -13, -50);
            var (ds, dx, dy, dw, dh) = CurvedArrow(_arrowR, 13, 50);
            _upX = _pcx + ux; _upY = _pcy + uy; _dnX = _pcx + dx; _dnY = _pcy + dy;
            _arrowUp = new ScreenPiece { Id = "feed spin up", Svg = us, W = (float)uw, H = (float)uh, Margin = 4 };
            _arrowDown = new ScreenPiece { Id = "feed spin down", Svg = ds, W = (float)dw, H = (float)dh, Margin = 4 };
            var plate = new UiSvg((float)PlateD, (float)PlateD).Box(0, 0, (float)PlateD, (float)PlateD, new BoxStyle
            {
                Gradient = new[] { "#ffffff", "#f6efe4" }, Radius = 999, BorderWidth = 3, BorderColor = "#c99b6d",
                Shadows = new[] { new Shadow("rgba(91,58,41,0.28)", 0, 3, 5) },
            }).Box(8, 8, (float)PlateD - 16, (float)PlateD - 16, new BoxStyle { Radius = 999, BorderWidth = 1.5f, BorderColor = "#eadccb" }).Markup;
            for (int i = 0; i < Slots; i++) _plate[i] = new ScreenPiece { Id = "feed plate " + i, Svg = plate, W = (float)PlateD, H = (float)PlateD, Margin = 8 };
            int n = FoodLists.Foods.Length;
            _food = new ScreenPiece[n]; _fw = new double[n]; _fh = new double[n];
            for (int i = 0; i < n; i++)
            {
                var (svg, w, h) = FoodSvg(readText?.Invoke("Feed/foods/" + FoodLists.Foods[i]));
                double k = FoodMax / Math.Max(w, h); _fw[i] = w * k; _fh[i] = h * k;
                _food[i] = new ScreenPiece { Id = "feed food " + FoodLists.Foods[i], Svg = svg != null ? Wrap(svg, (float)_fw[i], (float)_fh[i]) : null, W = (float)_fw[i], H = (float)_fh[i], Margin = 4 };
            }
            _back = new ScreenPiece { Id = "feed back", Svg = readText?.Invoke("House/hud/back"), W = 44, H = 44, Margin = 24, Transform = Affine.Translate(14, 12) };
            for (int i = 0; i < Slots; i++) { _badge[i] = new ScreenPiece { Id = "feed count " + i, Margin = 4 }; _badgeFor[i] = int.MinValue; }
            _note = new ScreenPiece { Id = "feed note", Margin = 8 };
            _title = new ScreenPiece { Id = "feed meter", Margin = 8, W = MeterW, H = MeterH };
            _delta = new ScreenPiece { Id = "feed meter delta", Margin = 6 };
            for (int lv = 1; lv <= 5; lv++)
            {
                int g = Gain[lv]; string t = (g > 0 ? "+" : g < 0 ? "-" : "") + Math.Abs(g);   // (a plain "-": the font has no minus sign)
                var st = new TextStyle { Font = "Fredoka_700Bold", Size = 18, Color = g >= 0 ? "#2f9e4f" : "#e0485a", LineHeight = 22, Shadows = new[] { new Shadow("#ffffff", 0, 0, 2), new Shadow("#ffffff", 0, 0, 2) } };
                float w = UiSvg.BoxWidth(t, st) + 8; _deltaW[lv] = w;
                _deltaSvg[lv] = new UiSvg(w, 24).Text(t, 0, 1, st, w, 0.5f).Markup;
            }
            _hint = new ScreenPiece { Id = "feed hint", Margin = 8 };
            Retitle();
        }

        static readonly BoxStyle Gold = new BoxStyle
        {
            Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = 999, BorderWidth = 2.5f, BorderColor = "#8a4a06",
            Shadows = new[] { new Shadow("rgba(91,58,41,0.35)", 0, 3, 4) },
        };
        /// <summary>The next creature to feed (WHO'S HUNGRY?'s pick): a meal under way is let go, its meter's gain kept for
        /// the one who ate it, the hint back.</summary>
        public void Feed(string key)
        {
            if (string.IsNullOrEmpty(key)) return;
            double now = _now();
            if (_gainAt >= 0) ApplyGain(now);
            if (_marked) { _marked = false; Rig?.Mark(0); }
            Held = -1; _flying = -1; _eating = -1; _popping = -1; _busyMove = null; _press = null; _deltaT0 = -1;
            _pend = -1; if (_turning) { _turning = false; SpinTo(Rest(_rot), now, 0); }
            _hintOff = false; _hintOffT0 = -1; _noteAt = -1e9;
            _key = key; _meterFor = null;
            Retitle();
        }

        // ---- the counts (House/HouseFood) ----
        void Recount()
        {
            int v = StockVersion?.Invoke() ?? 0;
            if (v == _stockV) return;
            _stockV = v;
            for (int i = 0; i < Slots; i++)
            {
                string f = FoodLists.Foods[i];
                bool open = OpenOf?.Invoke(f) ?? true;
                int n = !open ? -1 : CountOf != null ? Math.Max(0, CountOf(f)) : int.MaxValue;
                _out[i] = n <= 0;
                if (n == int.MaxValue || n == _badgeFor[i]) continue;
                _badgeFor[i] = n;
                var b = _badge[i];
                if (n < 0)
                {
                    // the padlock: its fridge not bought yet
                    b.Svg = new UiSvg(22, 22).Box(0, 0, 22, 22, new BoxStyle { Background = "#6b4a33", Radius = 999, BorderWidth = 2, BorderColor = "#ffffff" })
                        .Raw("<g transform=\"translate(3.5 3.2) scale(.62)\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2.5\" fill=\"#ffe9a8\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\" fill=\"none\" stroke=\"#ffe9a8\" stroke-width=\"2.8\" stroke-linecap=\"round\"/></g>").Markup;
                    b.W = 22; b.H = 22;
                }
                else
                {
                    string t = n > 99 ? "99+" : n.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    var st = new TextStyle { Font = "Fredoka_700Bold", Size = 12, Color = "#ffffff", LineHeight = 14 };
                    float w = Math.Max(22, UiSvg.BoxWidth(t, st) + 12);
                    b.Svg = new UiSvg(w, 20).Box(0, 0, w, 20, new BoxStyle { Background = n == 0 ? "#e0485a" : "#7a4a2a", Radius = 999, BorderWidth = 2, BorderColor = "#ffffff", Shadows = new[] { new Shadow("rgba(91,58,41,0.3)", 0, 1.5f, 2) } })
                        .Text(t, 0, 3, st, w, 0.5f).Markup;
                    b.W = w; b.H = 20;
                }
            }
        }

        // a line under the meter for a moment (a food that's out or locked: why it can't be picked up)
        void Note(string text, double now)
        {
            var st = new TextStyle { Font = "Fredoka_700Bold", Size = 13, Color = "#ffffff", LineHeight = 16, LetterSpacing = 0.2f };
            float w = UiSvg.BoxWidth(text, st) + 30;
            _note.Svg = new UiSvg(w, 30).Box(0, 0, w, 30, new BoxStyle
            {
                Background = "rgba(60,30,12,0.9)", Radius = 999, BorderWidth = 2, BorderColor = "#ffd76a",
            }).Text(text, 0, 7, st, w, 0.5f).Markup;
            _note.W = w; _note.H = 30; _noteAt = now;
        }
        const double NoteMs = 2400;

        // the hint (its name), made again when the creature changes; its meter read again (Pieces)
        void Retitle()
        {
            string name = _nameOf(Key);
            if (_titleFor == name) return;
            _titleFor = name;
            var hs = new TextStyle { Font = "Fredoka_700Bold", Size = 14, Color = "#ffffff", LineHeight = 17, LetterSpacing = 0.3f };
            string h = "Drag a food to " + name + "!";
            float hw = UiSvg.BoxWidth(h, hs) + 30;
            _hint.Svg = new UiSvg(hw, 30).Box(0, 0, hw, 30, new BoxStyle
            {
                Gradient = new[] { "#ff9d6e", "#ff7a4a" }, Radius = 999, BorderWidth = 2.5f, BorderColor = "#ffffff", Shadows = new[] { new Shadow("rgba(140,60,20,0.35)", 0, 3, 4) },
            }).Text(h, 0, 6, hs, hw, 0.5f).Markup;
            _hint.W = hw; _hint.H = 30;
        }

        void Layout()
        {
            // the kitchen covers the screen, its floor at the bottom (2342 x 1082 px: 844 x 390 dp as laid out)
            const double aspect = 844.0 / 390.0;
            if (_w / _h > aspect) { _bgW = _w; _bgH = _w / aspect; } else { _bgH = _h; _bgW = _h * aspect; }
            _bgX = (_w - _bgW) / 2; _bgY = _h - _bgH;
            // the creature: its feet on the floor (the box's y 93 on the floor, ~89 % down the kitchen)
            BoxS = Math.Round(_h * 0.62);
            double feet = _bgY + _bgH * 0.9;
            BoxX = _w / 2 - BoxS / 2; BoxY = feet - BoxS * 0.93;
            // the platter (the user's sketch): its centre on the screen's middle line, just off the left edge; the plates'
            // ring so that at rest the six in view fit top to bottom (the outer two 8 dp from the edges at 384 dp high),
            // the rightmost plates' centres at 52 % of the height from the left edge; its rim a band outside the plates
            _pcy = _h / 2;
            _ringR = Math.Round(_h * 0.58);
            _pcx = _h * 0.52 - _ringR * Math.Cos(Gap / 2 * Math.PI / 180);
            _platR = _ringR + PlateD / 2 + 18;
            _arrowR = _ringR - PlateD / 2 - 36;
            _platW = Math.Ceiling(_pcx + _platR + 6);
            // the creature in the middle of the room right of the platter (2026-12-19, the user picked "right" over the
            // middle of the screen and closer to the platter): 48 % of the way from the platter's rim to the right edge
            double rim = _pcx + _platR;
            BoxX = rim + (_w - rim) * 0.48 - BoxS / 2;
            PlaceRing();
        }

        // ---- the platter ----
        // each plate where the turn puts it (upright, like a gondola's cabin), and which are on the screen
        void PlaceRing()
        {
            for (int f = 0; f < Slots; f++)
            {
                double a = (_rot + PlaceOf[f] * Gap) * Math.PI / 180;
                double x = _pcx + _ringR * Math.Cos(a), y = _pcy + _ringR * Math.Sin(a);
                _sx[f] = x; _sy[f] = y;
                _vis[f] = x > -PlateD / 2 && y > -PlateD / 2 && y < _h + PlateD / 2;
            }
        }

        // the turn now: a coast to a rest (eased out, starting at the finger's speed), its clicks as plates go by
        void Spin(double now)
        {
            if (!_turning && _spinT0 >= 0)
            {
                double u = _spinMs <= 0 ? 1 : (now - _spinT0) / _spinMs;
                if (u >= 1) { _rot = _spinTo; _spinT0 = -1; _rot = Norm(_rot); _spinTo = _rot; }
                else _rot = _spinFrom + (_spinTo - _spinFrom) * Out(u);
            }
            int k = ((int)Math.Floor((_rot - RestTop) / Gap + 0.5) % Slots + Slots) % Slots;   // (the plate at the rest; Norm's 360 the same)
            if (k != _tickK) { _tickK = k; if (now - _tickAt >= TickGapMs) { _tickAt = now; Sfx?.Invoke("tick"); } }
        }

        // a turn to `to` (a rest), from where it is; its length from the finger's speed v0 (degrees a ms) when it's going
        // that way (an ease-out starts at 3 x its average speed), else a short settle
        void SpinTo(double to, double now, double v0)
        {
            double d = to - _rot;
            _spinFrom = _rot; _spinTo = to; _spinT0 = now;
            if (Math.Abs(d) < 1e-6) { _spinT0 = -1; _rot = to; return; }
            _spinMs = v0 * d > 0 && Math.Abs(v0) > 0.02 ? Clamp(3 * Math.Abs(d) / Math.Abs(v0), 180, 1400) : Clamp(240 + 5 * Math.Abs(d), 240, 900);
        }
        static double Rest(double a) => RestTop + Math.Round((a - RestTop) / Gap) * Gap;
        static double Clamp(double v, double lo, double hi) => v < lo ? lo : v > hi ? hi : v;
        // (a rest kept near 0: the turn's number stays small however long it's spun)
        static double Norm(double a) { a %= 360; return a < -180 ? a + 360 : a >= 180 ? a - 360 : a; }
        static double Wrap180(double a) { a %= 360; return a <= -180 ? a + 360 : a > 180 ? a - 360 : a; }
        double FingerAngle(double x, double y) => Math.Atan2(y - _pcy, x - _pcx) * 180 / Math.PI;

        void StartTurn(double x, double y, double now)
        {
            _turning = true; _spinT0 = -1; _spunOnce = true;
            _grabA = _fingerA = _lastA = _velA = FingerAngle(x, y); _grabRot = _rot; _velT = now; _vel = 0;
        }
        void TurnTo(double x, double y, double now)
        {
            double a = FingerAngle(x, y);
            _fingerA += Wrap180(a - _lastA); _lastA = a;
            _rot = _grabRot + (_fingerA - _grabA);
            double dt = now - _velT;
            if (dt >= 8) { double v = (_fingerA - _velA) / dt; _vel = _vel * 0.4 + v * 0.6; _velA = _fingerA; _velT = now; }
        }
        void EndTurn(double x, double y, double now)
        {
            TurnTo(x, y, now);
            _turning = false;
            if (now - _velT > 90) _vel = 0;   // (held still before letting go: no coast)
            double v = Clamp(_vel, -1.6, 1.6);
            SpinTo(Rest(_rot + v * 200), now, v);
        }
        /// <summary>The platter turned by one plate: up (-1, the foods go up) or down (+1), as its arrows do.</summary>
        public void SpinBy(int plates)
        {
            double now = _now();
            if (_turning) return;
            _spunOnce = true;
            bool going = _spinT0 >= 0;
            SpinTo((going ? _spinTo : Rest(_rot)) + plates * Gap, now, 0);
            _spinMs = going ? ArrowStepMs * 1.3 : ArrowStepMs;   // (a tap during a turn: on from where it is, a little longer)
        }
        /// <summary>Turns the platter till the food is in view (the first-run tutorial's lit plate): the nearer way, the food
        /// one plate in from the end it comes in at. Nothing if it's in view (or will be, at the end of a turn). True: it
        /// turns.</summary>
        public bool Bring(string food)
        {
            int f = Array.IndexOf(FoodLists.Foods, food);
            if (f < 0 || f >= Slots || _turning) return false;
            double target = _spinT0 >= 0 ? _spinTo : Rest(_rot);
            double a = Wrap180(target + PlaceOf[f] * Gap);
            if (a >= RestTop - 0.5 && a <= -RestTop + 0.5) return false;
            double d1 = Wrap180(RestTop + Gap - a), d2 = Wrap180(-RestTop - Gap - a);
            SpinTo(target + (Math.Abs(d1) <= Math.Abs(d2) ? d1 : d2), _now(), 0);
            return true;
        }
        /// <summary>An arrow's box at rest (dp: x, y, w, h): up (the foods go up) or down.</summary>
        public (float x, float y, float w, float h) ArrowBox(bool up) => up ? ((float)_upX, (float)_upY, _arrowUp.W, _arrowUp.H) : ((float)_dnX, (float)_dnY, _arrowDown.W, _arrowDown.H);
        /// <summary>The platter (dp): its centre and its rim's radius; the plates' ring's.</summary>
        public (double cx, double cy, double rim, double ring) Platter => (_pcx, _pcy, _platR, _ringR);

        // the platter (drawn once): a soft shadow under it, its rim, the plates' track, a caramel band round the edge, a
        // plate's inner ring; nothing that shows it doesn't turn (only circles round its centre: the plates turning are
        // what's seen). All in plain fills (no filter, no layer: OPTIMIZATION.md one-pass)
        string PlatterSvg()
        {
            float cx = (float)_pcx, cy = (float)_pcy;
            var u = new UiSvg((float)_platW, _h);
            void Disc(double r, double dy, BoxStyle st) => u.Box((float)(cx - r), (float)(cy + dy - r), (float)(2 * r), (float)(2 * r), st);
            double R = _platR, tIn = _ringR - PlateD / 2 - 9, tOut = _ringR + PlateD / 2 + 7;
            Disc(R + 1, 6, new BoxStyle { Background = "rgba(91,58,41,0.13)", Radius = 9999 });
            Disc(R, 3, new BoxStyle { Background = "rgba(91,58,41,0.16)", Radius = 9999 });
            Disc(R, 0, new BoxStyle { Gradient = new[] { "#fffdf8", "#f6ead8" }, Radius = 9999 });
            // the track the plates ride in, its inner edge
            Disc(tOut, 0, new BoxStyle { Radius = 9999, BorderWidth = (float)(tOut - tIn), BorderColor = "#f1e2cb" });
            Disc(tIn, 0, new BoxStyle { Radius = 9999, BorderWidth = 1.5f, BorderColor = "#e3cba8" });
            // the caramel band (the small plates' rim colour, lighter; 2026-12-19, the user: not the blue), a white line
            // inside it, the rim
            Disc(R - 3, 0, new BoxStyle { Radius = 9999, BorderWidth = 10, BorderColor = "#e4bf93" });
            Disc(R - 13, 0, new BoxStyle { Radius = 9999, BorderWidth = 1.5f, BorderColor = "#ffffff" });
            Disc(R - 3.5, 0, new BoxStyle { Radius = 9999, BorderWidth = 1.5f, BorderColor = "#f3ddbf" });
            Disc(R, 0, new BoxStyle { Radius = 9999, BorderWidth = 3.5f, BorderColor = "#c99b6d" });
            // the inner ring round the middle (a plate's well), under the arrows
            Disc(_arrowR - 30, 0, new BoxStyle { Radius = 9999, BorderWidth = 1.5f, BorderColor = "#eadccb" });
            return u.Markup;
        }

        // a gold curved arrow round the platter's centre, from angle a0 to its tip at a1 (degrees, y down) on the circle of
        // radius r: its markup and its box (x, y relative to the centre)
        static (string svg, double x, double y, double w, double h) CurvedArrow(double r, double a0, double a1)
        {
            const double hw = 5.5, hh = 12.5, hl = 16, pad = 5;
            double sg = Math.Sign(a1 - a0), neck = a1 - sg * hl / r * 180 / Math.PI;
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            for (int i = 0; i <= 16; i++)
                foreach (double rr in new[] { r - hh, r + hh })
                {
                    double a = (a0 + (a1 - a0) * i / 16.0) * Math.PI / 180, px = rr * Math.Cos(a), py = rr * Math.Sin(a);
                    x0 = Math.Min(x0, px); y0 = Math.Min(y0, py); x1 = Math.Max(x1, px); y1 = Math.Max(y1, py);
                }
            x0 -= hw + pad; y0 -= hw + pad; x1 += hw + pad; y1 += hw + pad;
            string P(double a, double rr) { double t = a * Math.PI / 180; return F(rr * Math.Cos(t) - x0) + " " + F(rr * Math.Sin(t) - y0); }
            string sweep = sg > 0 ? "1" : "0";
            string shaft = "M" + P(a0, r) + " A" + F(r) + " " + F(r) + " 0 0 " + sweep + " " + P(neck, r);
            string shine = "M" + P(a0 + sg * 2, r + hw * 0.35) + " A" + F(r + hw * 0.35) + " " + F(r + hw * 0.35) + " 0 0 " + sweep + " " + P(neck - sg * 1, r + hw * 0.35);
            string head = "M" + P(neck, r + hh) + " L" + P(a1, r) + " L" + P(neck, r - hh) + " Z";
            double w = x1 - x0, h = y1 - y0;
            var svg = new UiSvg((float)w, (float)h).Raw(
                "<path d=\"" + shaft + "\" fill=\"none\" stroke=\"#8a4a06\" stroke-width=\"" + F(2 * hw + 5) + "\" stroke-linecap=\"round\"/>"
                + "<path d=\"" + head + "\" fill=\"#8a4a06\" stroke=\"#8a4a06\" stroke-width=\"5\" stroke-linejoin=\"round\"/>"
                + "<path d=\"" + shaft + "\" fill=\"none\" stroke=\"#ffc83d\" stroke-width=\"" + F(2 * hw) + "\" stroke-linecap=\"round\"/>"
                + "<path d=\"" + head + "\" fill=\"#ffc83d\"/>"
                + "<path d=\"" + shine + "\" fill=\"none\" stroke=\"#fff1b0\" stroke-width=\"2\" stroke-linecap=\"round\"/>").Markup;
            return (svg, x0, y0, w, h);
        }
        static string F(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

        // ---- the pieces, each frame ----
        public List<ScreenPiece> Pieces()
        {
            double now = _now();
            Step(now);
            _list.Clear();
            AddScene(_list, now);
            _creature.SlotKey = Key;
            _list.Add(_creature);
            // the top bar
            _list.Add(_back);
            if (_meterFor != Key) { _meterFor = Key; _meter = Clamp(MeterLoad?.Invoke(Key) ?? MeterStart); _mT0 = -1; }
            double shown = _mT0 < 0 ? _meter : _mFrom + (_mTo - _mFrom) * Out(Math.Min(1, (now - _mT0) / MeterMs));
            if (_mT0 >= 0 && now - _mT0 >= MeterMs) _mT0 = -1;
            int pc = (int)Math.Round(shown);
            if (pc != _mShown) { _mShown = pc; _title.Svg = _meterSvg[pc] ??= MeterSvg(pc); }
            double tx = _w / 2 - _title.W / 2;
            _title.Transform = Affine.Translate(tx, 17);
            _list.Add(_title);
            // the meal's gain floating up from the meter's end
            if (_deltaT0 >= 0)
            {
                double u = (now - _deltaT0) / DeltaMs;
                if (u >= 1) _deltaT0 = -1;
                else
                {
                    _delta.Svg = _deltaSvg[_deltaLv]; _delta.W = _deltaW[_deltaLv]; _delta.H = 24;
                    _delta.Opacity = (float)(u < 0.7 ? 1 : 1 - (u - 0.7) / 0.3);
                    _delta.Transform = Affine.Translate(tx + MeterW - _delta.W / 2 - 18, 17 + MeterH - 2 + 16 * (1 - Out(Math.Min(1, u * 1.6))));
                    _list.Add(_delta);
                }
            }
            // a food that's out or locked, said for a moment; else the hint, until the first meal (then it fades)
            double nt = now - _noteAt;
            if (nt < NoteMs) { _note.Opacity = (float)Math.Min(1, Math.Min(nt / 120, (NoteMs - nt) / 300)); _note.Transform = Affine.Translate(_w / 2 - _note.W / 2, 62); _list.Add(_note); }
            else
            {
                double ho = !_hintOff ? 1 : _hintOffT0 < 0 ? 0 : Math.Max(0, 1 - (now - _hintOffT0) / 300);
                if (ho > 0) { _hint.Opacity = (float)ho; _hint.Transform = Affine.Translate(_w / 2 - _hint.W / 2, 62); _list.Add(_hint); }
            }
            // the food in the hand, or flying home, on top of everything
            if (Held >= 0)
            {
                var hp = _food[Held];
                hp.Transform = Affine.Translate(_hx, _hy) * Affine.ScaleBy(HeldScale, HeldScale) * Affine.Translate(-_fw[Held] / 2, -_fh[Held] / 2);
                hp.Opacity = 1; _list.Add(hp);
            }
            if (_flying >= 0)
            {
                int s = _flying;
                double u = Math.Max(0, (now - _flyT0 - _flyDelay) / BackMs);
                if (u >= 1 || s < 0 || s >= Slots) _flying = -1;
                else
                {
                    double e = 1 - Math.Pow(1 - u, 3), x = _flyX + (_sx[s] - _flyX) * e, y = _flyY + (_sy[s] - _flyY) * e - Math.Sin(u * Math.PI) * 40;
                    double sc = HeldScale + (1 - HeldScale) * e;
                    var fp = _food[_flying];
                    fp.Transform = Affine.Translate(x, y) * Affine.Rotate(u * 360) * Affine.ScaleBy(sc, sc) * Affine.Translate(-_fw[_flying] / 2, -_fh[_flying] / 2);
                    fp.Opacity = 1; _list.Add(fp);
                }
            }
            return _list;
        }


        /// <summary>The kitchen with its plates, foods and counts, no creature and no top bar: WHO'S HUNGRY? shows it dimmed
        /// under its cards (so they're drawn before the game opens on them).</summary>
        /// (2026-12-19) Every plate, food and count is listed here, the ones off the screen too (where the platter has them,
        /// outside the camera): their pictures are drawn ahead, under KITCHEN GAMES' wood (Warm) and WHO'S HUNGRY?, not the
        /// first time a turn brings them in (OPTIMIZATION.md: drawn behind the cover, not mid-turn).
        public void SceneInto(List<ScreenPiece> l) => AddScene(l, _now(), true);
        void AddScene(List<ScreenPiece> l, double now, bool all = false)
        {
            l.Add(_bg);
            // the platter, its arrows (nudging along till it's first turned), then the plates on it that are on the screen
            Spin(now);
            PlaceRing();
            l.Add(_platter);
            if (double.IsNaN(_openAt)) _openAt = now;
            double nudge = 0, t = now - _openAt - 1200;
            if (!_spunOnce && t > 0 && t % NudgeEvery < NudgeMs) nudge = Math.Sin(t % NudgeEvery / NudgeMs * Math.PI) * 7;
            _arrowUp.Transform = ArrowAt(_upX, _upY, _arrowUp, -nudge, _press == "spin up");
            _arrowDown.Transform = ArrowAt(_dnX, _dnY, _arrowDown, nudge, _press == "spin down");
            l.Add(_arrowUp); l.Add(_arrowDown);
            for (int s = 0; s < Slots; s++)
            {
                if (!_vis[s] && !all) continue;
                var p = _plate[s]; p.Transform = Affine.Translate(_sx[s] - PlateD / 2, _sy[s] - PlateD / 2); p.Opacity = Busy ? 0.75f : 1;
                l.Add(p);
            }
            Recount();
            for (int s = 0; s < Slots; s++)
            {
                int f = s;
                if (!_vis[s] && f != _popping && !all) continue;
                if (f == Held || f == _flying) continue;
                if (f == _eating) continue;
                var fp = _food[f];
                double sc = 1;
                if (f == _popping) { double u = Math.Min(1, (now - _popT0) / PopMs); sc = Back(u); if (u >= 1) _popping = -1; }
                fp.Transform = Affine.Translate(_sx[s], _sy[s]) * Affine.ScaleBy(sc, sc) * Affine.Translate(-_fw[f] / 2, -_fh[f] / 2);
                fp.Opacity = _out[f] ? 0.35f : Busy ? 0.7f : 1;
                l.Add(fp);
            }
            // each plate's count (its bottom right)
            for (int s = 0; s < Slots; s++)
            {
                if (_badgeFor[s] == int.MinValue || (!_vis[s] && !all)) continue;
                var b = _badge[s];
                b.Transform = Affine.Translate(_sx[s] + PlateD / 2 - b.W + 4, _sy[s] + PlateD / 2 - b.H + 2);
                l.Add(b);
            }
        }

        // an arrow's place: turned `deg` round the platter's centre (its nudge), a little smaller while pressed
        Affine ArrowAt(double x, double y, ScreenPiece p, double deg, bool held)
        {
            double k = held ? 0.9 : 1, hx = p.W / 2.0, hy = p.H / 2.0;
            var m = Affine.Translate(x + hx, y + hy) * Affine.ScaleBy(k, k) * Affine.Translate(-hx, -hy);
            return deg == 0 ? m : Affine.Translate(_pcx, _pcy) * Affine.Rotate(deg) * Affine.Translate(-_pcx, -_pcy) * m;
        }
        bool OnArrow(ScreenPiece p, double ax, double ay, double x, double y) => x >= ax - 6 && x <= ax + p.W + 6 && y >= ay - 6 && y <= ay + p.H + 6;
        bool OnPlatter(double x, double y) { double dx = x - _pcx, dy = y - _pcy; return x >= 0 && dx * dx + dy * dy <= _platR * _platR; }
        // the plate under the finger (on the screen), or -1
        int PlateAt(double x, double y)
        {
            int best = -1; double bd = (PlateD / 2 + 6) * (PlateD / 2 + 6);
            for (int s = 0; s < Slots; s++) { if (!_vis[s]) continue; double dx = x - _sx[s], dy = y - _sy[s], d = dx * dx + dy * dy; if (d <= bd) { bd = d; best = s; } }
            return best;
        }

        /// <summary>Busy: a meal under way (no new food until it's over).</summary>
        public bool Busy => _eating >= 0 || _busyMove != null;

        // the meal over: the rig back in its idle (polled, not each frame)
        void Step(double now)
        {
            if (_pend >= 0 && !_out[_pend] && !Busy && now - _downT >= HoldMs) { int f = _pend; _pend = -1; Pick(f, _downX, _downY); }   // (held still: picked up)
            if (_gainAt >= 0 && (now >= _gainAt || !Busy)) ApplyGain(now);
            if (_busyMove == null || Rig == null || now < _pollAt) return;
            _pollAt = now + PollMs;
            string m = Rig.MoveNow();
            if (m != null && m != "idle") { _seenMove = true; return; }
            if (!_seenMove && now - _eatT0 < 600) return;   // (not started yet: the rig blends into it)
            _busyMove = null;
            if (_marked) { _marked = false; Rig.Mark(0); }
            if (_eating >= 0) { _popping = _eating; _popT0 = now; _eating = -1; }
        }

        // ---- touches (dp) ----
        // a plate pressed (_pend): a move towards the creature picks its food up, a move up or down turns the platter
        // (and from a plate that's out or locked, or while a meal is under way, any move turns it); held still for HoldMs:
        // picked up; let go without moving: a tap (picked up and put back; one that's out says why)
        public void Down(float x, float y)
        {
            double now = _now();
            if (In(x, y, 14, 12, 44, 44)) { _press = "back"; return; }
            if (Held >= 0 || _turning || _pend >= 0) return;
            _downX = x; _downY = y; _downT = now;
            if (OnArrow(_arrowUp, _upX, _upY, x, y)) { _press = "spin up"; return; }
            if (OnArrow(_arrowDown, _dnX, _dnY, x, y)) { _press = "spin down"; return; }
            int s = PlateAt(x, y);
            if (s >= 0) { _pend = s; return; }
            if (OnPlatter(x, y)) StartTurn(x, y, now);
        }

        public void Move(float x, float y)
        {
            double now = _now();
            if (_turning) { TurnTo(x, y, now); return; }
            double dx = x - _downX, dy = y - _downY;
            bool moved = dx * dx + dy * dy >= Slop * Slop;
            if ((_press == "spin up" || _press == "spin down") && moved) { _press = null; StartTurn(_downX, _downY, now); TurnTo(x, y, now); return; }
            if (_pend >= 0)
            {
                if (!moved) return;
                int f = _pend; _pend = -1;
                if (_out[f] || Busy || Math.Abs(dy) > Math.Abs(dx) * 1.1) { StartTurn(_downX, _downY, now); TurnTo(x, y, now); }
                else Pick(f, x, y);
                return;
            }
            if (Held < 0) return;
            _hx = x; _hy = y;
            Rig?.Gaze(true, BoxPointX(x), BoxPointY(y));
        }

        void Pick(int f, double x, double y)
        {
            if (f == _flying) _flying = -1;
            Held = f; _hx = x; _hy = y;
            int lv = FoodLists.Level(Key, FoodLists.Foods[f]);
            Rig?.Play(WantMove[lv]);
            Rig?.Gaze(true, BoxPointX(x), BoxPointY(y));
            Sfx?.Invoke("pick");
        }

        public void Up(float x, float y)
        {
            double now = _now();
            if (_turning) { EndTurn(x, y, now); return; }
            if (_press != null)
            {
                string p = _press; _press = null;
                if (p == "back" && In(x, y, 14, 12, 44, 44)) { Sfx?.Invoke("tap"); OnBack?.Invoke(); }
                else if (p == "spin up" || p == "spin down") { SpinBy(p == "spin up" ? -1 : 1); Sfx?.Invoke("tap"); }
                return;
            }
            if (_pend >= 0)
            {
                int tapped = _pend; _pend = -1;
                if (_out[tapped])
                {
                    // none left, or its fridge not bought: said, not picked up
                    string food = FoodLists.Foods[tapped];
                    Note(_badgeFor[tapped] < 0 ? (LockText?.Invoke(food) ?? "Locked") : FoodName(food) + ": none left · buy more in the Kitchen catalog", now);
                    Sfx?.Invoke("no");
                    return;
                }
                if (Busy) return;
                Pick(tapped, x, y);
            }
            if (Held < 0) return;
            int f = Held; Held = -1;
            _hx = x; _hy = y;
            Rig?.Gaze(false, 0, 0);
            if (OverCreature(x, y)) Give(f, now);
            else { Rig?.Play("idle"); Home(f, x, y, now, 0); Sfx?.Invoke("back"); }
        }

        void Give(int f, double now)
        {
            int lv = FoodLists.Level(Key, FoodLists.Foods[f]);
            _eatT0 = now; _pollAt = now + PollMs; _seenMove = false;
            // every food is eaten, its own eat_ move marked with the level: the rig ends it smoothly by the level (a
            // favourite's joy, a pleased smile, a "meh", a "yuck"; a hot pepper or lemon's drama only for those who don't
            // like it; feed-moves.js)
            Rig?.Mark(lv); _marked = Rig != null;
            if (_gainAt >= 0) ApplyGain(now);   // (one still waiting: now)
            _gainLv = lv; _gainAt = now + GainDelayMs;   // (the meter moves once the food is in)
            _busyMove = EatMove[f];
            _eating = f;   // (in its paws now: the eat_ move draws it)
            Rig?.Play(_busyMove);
            Used?.Invoke(FoodLists.Foods[f]);   // (one of it eaten: the kitchen's stock; its badge redrawn on the version)
            Sfx?.Invoke(lv >= 5 ? "love" : lv == 1 ? "no" : "give");
            _given++;
            Ate?.Invoke(lv);
            if (!_hintOff) { _hintOff = true; _hintOffT0 = now; }
        }

        void Home(int f, double x, double y, double now, double delay)
        {
            _flying = f; _flyT0 = now; _flyX = x; _flyY = y; _flyDelay = delay;
        }

        /// <summary>Over the creature: its body's part of the box (where a food reaches its mouth and paws).</summary>
        public bool OverCreature(double x, double y)
        {
            double bx = BoxPointX(x), by = BoxPointY(y);
            return bx >= 18 && bx <= 82 && by >= 10 && by <= 95;
        }
        public double BoxPointX(double x) => (x - BoxX) / BoxS * 100;
        public double BoxPointY(double y) => (y - BoxY) / BoxS * 100;

        /// <summary>A food's plate's centre now (dp), for the tests; whether it's on the screen.</summary>
        public bool InView(int s) => s >= 0 && s < Slots && _vis[s];
        public (double x, double y) SlotAt(int s) => (_sx[s], _sy[s]);
        /// <summary>Meals given since the game opened (the first-run tutorial waits on them).</summary>
        public int Given => _given;
        /// <summary>A food's plate now (dp: x, y, w, h), or null for one not in the game or off the screen (the first-run
        /// tutorial lights it, Bring first: it moves with the platter's turn).</summary>
        public (float x, float y, float w, float h)? PlateBox(string food)
        {
            int s = Array.IndexOf(FoodLists.Foods, food);
            if (s < 0 || s >= Slots || !_vis[s]) return null;
            return ((float)(_sx[s] - PlateD / 2), (float)(_sy[s] - PlateD / 2), (float)PlateD, (float)PlateD);
        }
        /// <summary>The creature's body (dp), where a food is given (OverCreature's part of its box).</summary>
        public (float x, float y, float w, float h) BodyBox() => ((float)(BoxX + BoxS * 0.18), (float)(BoxY + BoxS * 0.10), (float)(BoxS * 0.64), (float)(BoxS * 0.85));

        // ---- the meter ----
        void ApplyGain(double now)
        {
            int lv = _gainLv; _gainAt = -1;
            if (lv < 1 || lv > 5) return;
            double shown = _mT0 < 0 ? _meter : _mFrom + (_mTo - _mFrom) * Out(Math.Min(1, (now - _mT0) / MeterMs));
            _mFrom = shown; _mTo = _meter = Clamp(_meter + Gain[lv]); _mT0 = now;
            _deltaLv = lv; _deltaT0 = now;
            MeterSave?.Invoke(Key, _meter);
        }
        static double Clamp(double v) => v < 0 ? 0 : v > 100 ? 100 : v;
        static double Out(double u) => 1 - (1 - u) * (1 - u) * (1 - u);

        // the meter at pc %: Food's, as the house's needs card draws it (Ui/NeedArt: the apple, "Food", the dark track filled
        // green / yellow / red; 2026-12-16, the user: the game's bar didn't match the house's), on the cream pill of the
        // card; one drawing per whole percent
        static readonly TextStyle MeterLabel = new TextStyle { Font = "Fredoka_600SemiBold", Size = 15, Color = "#8a5a36" };
        static readonly TextStyle MeterLabelLow = new TextStyle { Font = "Fredoka_600SemiBold", Size = 15, Color = "#d8402f" };
        static string MeterSvg(int pc)
        {
            var u = new UiSvg(MeterW, MeterH).Box(0, 0, MeterW, MeterH, new BoxStyle
            {
                Background = "#fff6e2", Radius = 999,
                Shadows = new[] { new Shadow("#6b4426", 0, 0, 0, 2.5f), new Shadow("rgba(107,68,38,0.35)", 0, 3, 0, 2.5f) },
            });
            u.Raw(NeedArt.Icon("h", 10, (MeterH - 22) / 2, 22 / 16f));
            var st = pc < NeedArt.LowAt ? MeterLabelLow : MeterLabel;
            u.Text("Food", 37, (MeterH - UiSvg.LineBox(st)) / 2, st);
            float x = 37 + UiSvg.BoxWidth("Food", MeterLabel) + 10, h = 15;
            NeedArt.Meter(u, x, (MeterH - h) / 2, MeterW - x - 12, h, pc);
            return u.Markup;
        }

        // ---- helpers ----
        static bool In(double x, double y, double bx, double by, double bw, double bh) => x >= bx && x <= bx + bw && y >= by && y <= by + bh;
        /// <summary>A food's name ("Pizza slice"): the host's, else its key.</summary>
        public Func<string, string> FoodName = k => k;
        // ease-out-back: a pop with a little overshoot
        static double Back(double u) { const double c = 1.70158; double t = u - 1; return 1 + (c + 1) * t * t * t + c * t * t; }

        // a food's file: <svg viewBox="x y w h" ...>inner</svg> -> its inner, its box
        static (string inner, double w, double h) FoodSvg(string xml)
        {
            if (string.IsNullOrEmpty(xml)) return (null, 1, 1);
            int a = xml.IndexOf("viewBox=\"", StringComparison.Ordinal), b = a < 0 ? -1 : xml.IndexOf('"', a + 9);
            int open = xml.IndexOf('>'), close = xml.LastIndexOf("</svg>", StringComparison.Ordinal);
            if (a < 0 || b < 0 || open < 0 || close < open) return (null, 1, 1);
            var vb = xml.Substring(a + 9, b - a - 9);
            var parts = vb.Split(' ');
            double w = double.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture), h = double.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture);
            return (vb + "|" + xml.Substring(open + 1, close - open - 1), w, h);
        }
        static string Wrap(string vbInner, float w, float h)
        {
            int bar = vbInner.IndexOf('|');
            return new UiSvg(w, h).Drawing(vbInner.Substring(bar + 1), 0, 0, w, h, vbInner.Substring(0, bar)).Markup;
        }
    }
}
