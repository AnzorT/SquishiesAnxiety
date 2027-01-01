// One level of Squish Sort and the ones after it, as src/sort/Game.js plays it (Blitz's own branches: SortBlitz.cs),
// in landscape (REDESIGN_V8: the HUD in a 236 dp column on the left, the play area beside it with the tray standing at
// its right; since 2026-12-12 the hearts and the clock at the top middle, Squishdoku's way, over the level's kitchen,
// SortKitchens; a twist's first card, the gate on NEXT and the rescue card: SortLevel.Cards.cs):
//   intro   the level's number and its twists, the container pops in      deal    the squishies pop onto the shelves
//   peek    REMEMBER! (the level's peek time; sneaky swaps near its end)     close   the doors swing shut
//   shake   it rattles and jumps twice                                       open    the doors fly open, the lamp flickers
//   tumble  everyone falls out into the tray (the mixed-up ones stay inside, in the wrong spots)
//   place   drag each one home, or tap it and then its spot; the clock runs; three mistakes and it's over
//   won     the result card 1500 ms later: NEXT / REPLAY / MENU     lost   the fail card 1700 ms later: RETRY / MENU
//   The back orb (or Android's back) while sorting pauses: the clock stops, the pause card (RESUME / RESTART LEVEL / QUIT).
// Every motion is the app's: the same Animated timings, springs and easings (SquishSquad.Anim is React Native's Animated
// in C#), the same geometry (SortGeometry), the same drawings (SortArt). Pure C#: no UnityEngine, so the tests run it
// frame by frame next to the app (tools/unity/sort-test); SortGame shows its layers in Unity.
// Not ported: saving to Firestore.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Audio;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Blitz;
using SquishSquad.Vector;
using static SquishSquad.Games.Sort.SortGeometry;

namespace SquishSquad.Games.Sort
{
    /// <summary>One drawn piece of the level: an SVG (or a picture, `contain`ed in its box) in its own box, where it is
    /// this frame (a 2D transform, screen dp), how opaque; a door is projected (Door) instead.</summary>
    public sealed class SortLayer
    {
        public readonly string Name;
        public string Markup { get; private set; }
        public string Picture { get; private set; }
        public float W { get; private set; }
        public float H { get; private set; }
        public float Margin { get; private set; } = 6;
        public int Version { get; private set; }
        public Affine Transform = Affine.Identity;
        public float Opacity = 1;
        public bool Visible = true;
        public DoorView Door;
        /// <summary>Not a picture: where the rig page's squishies go in the paint order (SortLevel.Rigs.cs).</summary>
        public bool RigsHere;
        /// <summary>A big picture drawn from the same markup every time (a vector kitchen, 2026-12-12): kept on the device as
        /// its pixels (UiPiece.KeepOnDevice: App/BakedCache).</summary>
        public bool Keep;

        public SortLayer(string name) { Name = name; }

        public void Set(string markup, float w, float h, float margin = 6)
        {
            if (markup == Markup && w == W && h == H && margin == Margin && Picture == null) return;
            Markup = markup; Picture = null; W = w; H = h; Margin = margin; Version++;
        }

        public void SetPicture(string href, float w, float h)
        {
            if (href == Picture && w == W && h == H && Markup == null) return;
            Picture = href; Markup = null; W = w; H = h; Margin = 0; Version++;
        }
    }

    /// <summary>A door turning about its hinge with CSS's perspective (Container.js Door): `transform: perspective(p)
    /// translateX(±w/2) rotateY(θ) translateX(∓w/2)` about the door's centre, then Post (its place on screen).
    /// Since 2026-12-08 (the user: "the fridge's door looks like a piece of paper") a door is a slab T thick turning about
    /// the back of its hinge edge (SortGeometry.DoorPoint; T 0: flat, as before), and a piece drawn with it is one face of
    /// it: across the door at a depth (its front 0, its inside T, its bins' lips past that), its box at U0, V0 in the
    /// door's; or (Side) along its depth at u = At (the free edge, the bins' ends), the box's x going in from Depth.</summary>
    public sealed class DoorView
    {
        public float W, H, Sign, Persp;
        public double Deg;
        public Affine Post = Affine.Identity;
        public float T;
        public bool Side;
        public float U0, V0, Depth, At;
        /// <summary>The grid it's drawn with (SortDoorPiece's mesh, sort-test's Render): cells near enough flat.</summary>
        public int GridX = 32, GridY = 16;

        /// <summary>A point of the piece (its box, dp) on screen.</summary>
        public Vec2 Map(double x, double y) => Side ? Point(At, V0 + y, Depth + x) : Point(U0 + x, V0 + y, Depth);

        /// <summary>A point of the door (u across its box, v down, w deep from its front face) on screen.</summary>
        public Vec2 Point(double u, double v, double w)
        {
            var p = SortGeometry.DoorPoint(W, H, T, Sign, Persp, Deg, u, v, w);
            return Post.Apply(new Vec2(p.x, p.y));
        }

        /// <summary>Its front faces the eye (the door shut, or opened less than its inside shows).</summary>
        public bool FrontShows => SortGeometry.Facing(W, H, T, Sign, Persp, Deg, W / 2.0, H / 2.0, 0, 0, 1) > 0;
        /// <summary>Its inside faces the eye (swung open past the eye's line).</summary>
        public bool InsideShows => SortGeometry.Facing(W, H, T, Sign, Persp, Deg, W / 2.0, H / 2.0, T, 0, -1) > 0;
        /// <summary>A face along its depth at u, turned away from the hinge (the free edge, a bin's far end), faces the eye.</summary>
        public bool EndShows(double u, double w) => SortGeometry.Facing(W, H, T, Sign, Persp, Deg, u, H / 2.0, w, -Sign, 0) > 0;

        /// <summary>The door's size, turn, perspective and place from `o` (not which face of it this is).</summary>
        public void Pose(DoorView o) { W = o.W; H = o.H; Sign = o.Sign; Persp = o.Persp; Deg = o.Deg; Post = o.Post; T = o.T; }

        /// <summary>Whether it maps every point as `o` does (SortDoorPiece re-projects its grid only when it doesn't).</summary>
        public bool Same(DoorView o) => o != null && W == o.W && H == o.H && Sign == o.Sign && Persp == o.Persp && Deg == o.Deg && T == o.T && Side == o.Side
            && U0 == o.U0 && V0 == o.V0 && Depth == o.Depth && At == o.At && GridX == o.GridX && GridY == o.GridY
            && Post.A == o.Post.A && Post.B == o.Post.B && Post.C == o.Post.C && Post.D == o.Post.D && Post.E == o.Post.E && Post.F == o.Post.F;

        public void CopyTo(DoorView o)
        {
            o.Pose(this); o.Side = Side; o.U0 = U0; o.V0 = V0; o.Depth = Depth; o.At = At; o.GridX = GridX; o.GridY = GridY;
        }
    }

    /// <summary>What the level draws from: the clutter's drawings (Resources/Sort/props.json) and each container's
    /// squishies (Resources/Sort/sort.json, pictures in Resources/Stack/art).</summary>
    public sealed class SortData
    {
        public Dictionary<string, List<string>> Props = new Dictionary<string, List<string>>();
        public Dictionary<string, List<PoolEntry>> Pools = new Dictionary<string, List<PoolEntry>>();
        public string BackXml;   // Resources/Sort/back.xml (the fork's orb; no longer drawn)
        /// <summary>The Crib's orange back button (src/crib/Hud.js CribButton, 44: Squish Hop's, Resources/Hop/back-lip,
        /// back-top and pause-top, the top with the pause icon while a Blitz round is sorted).</summary>
        public string BackLipXml, BackTopXml, PauseTopXml;
    }

    public sealed partial class SortLevel
    {
        // ---- setup --------------------------------------------------------------------------------------------------
        public Action OnExit;
        public Action<int> OnLevel;   // the level now playing (NEXT moves it on)
        public IDictionary<string, object> Profile;
        /// <summary>Tests: the board for a spec instead of a fresh random deal.</summary>
        public Func<LevelSpec, BoardData> MakeBoardHook;

        // (src/sort/themes.js poolOf: only the squishies that are out, config/roster; every one, should none be)
        /// <summary>Whether the creature with this id is out (Screens/RosterConfig sets it in Unity; null, in tools/unity's
        /// tests: every one).</summary>
        public static Func<string, bool> IdIsOut;
        static List<PoolEntry> OutPool(List<PoolEntry> pool)
        {
            if (IdIsOut == null) return pool;
            var l = pool.FindAll(p => IdIsOut(p.Id));
            return l.Count > 0 ? l : pool;
        }
        /// <summary>The theme's squishies that are out; with fewer than `need` (2027-01-01: only 30 are out, and the big
        /// fridges hold up to 16), the other theme's too, so a level never deals fewer than it says.</summary>
        List<PoolEntry> PoolFor(string theme, int need)
        {
            var own = OutPool(_data.Pools[theme]);
            if (own.Count >= need) return own;
            var l = new List<PoolEntry>(own);
            foreach (var kv in _data.Pools)
                if (kv.Key != theme && IdIsOut != null)
                    foreach (var e in kv.Value) if (l.Count < need && IdIsOut(e.Id) && !l.Exists(q => q.Id == e.Id)) l.Add(e);
            return l;
        }
        public Func<double> Random = new System.Random().NextDouble;

        string _theme;   // (Blitz: the round's, fridge and cupboard taking turns)
        readonly float _sw, _sh;           // the screen, dp
        readonly SortData _data;
        readonly Ticker _tk;
        int _lv, _round;
        public LevelSpec Spec { get; private set; }
        public BoardData Board { get; private set; }
        SortModel _m;
        ContainerGeo _g;
        TrayGeo _tg;
        float _P, _Q, _trayScale;
        public const float AreaX = SortArt.LeftW;
        float AreaW => _sw - AreaX;
        float AreaH => _sh;

        public SortLevel(string theme, int startLv, float screenW, float screenH, SortData data, IDictionary<string, object> profile)
        {
            _theme = theme == "cupboard" ? "cupboard" : "fridge";
            _lv = _theme == "fridge" ? Unheld(profile, Math.Max(1, Math.Min(Levels.LEVELS, startLv))) : Math.Max(1, Math.Min(Levels.LEVELS, startLv));
            _sw = screenW; _sh = screenH; _data = data; Profile = profile;
            _tk = Ticker.Default;
            AdsFree = AdHook.AdsFree(profile);   // (the rescue's ad: free with Remove Ads, as Blitz's save)
        }

        // ---- animated things --------------------------------------------------------------------------------------
        readonly AnimatedValue _door = new AnimatedValue(1), _light = new AnimatedValue(1), _pop = new AnimatedValue(0), _rot = new AnimatedValue(0),
            _tx = new AnimatedValue(0), _ty = new AnimatedValue(0), _sq = new AnimatedValue(0), _peekBar = new AnimatedValue(1), _clutterIn = new AnimatedValue(0);
        readonly AnimatedValue _hoverX = new AnimatedValue(0), _hoverY = new AnimatedValue(0), _hoverO = new AnimatedValue(0);

        // (Hop and Sq: the win's wave behind the shutting doors, squashed and stretched about their feet; D: the spot's own
        // size, a door bin's smaller)
        sealed class InsideAnim { public AnimatedValue X = new AnimatedValue(0), Y = new AnimatedValue(0), S = new AnimatedValue(0), Hop = new AnimatedValue(0), Sq = new AnimatedValue(0), D = new AnimatedValue(1); }
        sealed class PieceAnim
        {
            public AnimatedValue X = new AnimatedValue(0), Y = new AnimatedValue(0), S = new AnimatedValue(1), O = new AnimatedValue(0), Lift = new AnimatedValue(0),
                Shake = new AnimatedValue(0), Hop = new AnimatedValue(0), Tick = new AnimatedValue(0);
            // develop's stills' own moves (Game.js Piece): squashed (-1 … 1), tilted and spun (degrees) about its feet, a
            // sweat drop running down (0 → 1)
            public AnimatedValue Sq = new AnimatedValue(0), Tilt = new AnimatedValue(0), Spin = new AnimatedValue(0), Sweat = new AnimatedValue(0);
            // Game.js Piece's loops: the mixed-up wobble (1550 ms keyframes) and the selected pulse (840 ms up and down)
            public KeyLoop Wob = new KeyLoop(1550, WOB_AT, WOB_VALUES), Pulse = new KeyLoop(840, KeyLoop.PHASE, KeyLoop.UP_DOWN),
                Wig = new KeyLoop(330, KeyLoop.PHASE, KeyLoop.SWING), Sway = new KeyLoop(2600, KeyLoop.PHASE, KeyLoop.SWING);
            public bool WobOn, PulseOn, WigOn, SwayOn;
        }
        static readonly double[] WOB_AT = { 0, 0.084, 0.168, 0.252, 0.335, 0.377, 0.419, 1 };
        static readonly double[] WOB_VALUES = { 0, 0.71, 1, 0, -1, -0.5, 0, 0 };
        InsideAnim[] _ins;
        PieceAnim[] _anims;

        // the HUD's hearts (components/Hearts.js Heart): 1 full; going out it pops and greys
        readonly AnimatedValue[] _hearts = { new AnimatedValue(1), new AnimatedValue(1), new AnimatedValue(1) };
        readonly bool[] _heartOn = { true, true, true };

        // squishdoku/game.js useClock
        sealed class Clock
        {
            readonly Ticker _tk;
            public readonly AnimatedValue Frac = new AnimatedValue(1);
            double _limit = 1, _used, _since;
            bool _running;
            CompositeAnimation _anim;
            public Clock(Ticker tk) { _tk = tk; }
            void Run()
            {
                _anim?.Stop();
                Frac.SetValue(Math.Max(0, 1 - _used / _limit));
                _anim = Animated.Timing(Frac, new TimingConfig { ToValue = 0, Duration = Math.Max(1, _limit - _used), Easing = Easing.Linear, UseNativeDriver = true });
                _anim.Start();
            }
            public double Elapsed() => _used + (_running ? _tk.Now - _since : 0);
            public void Start(double limit, double used = 0) { _limit = limit; _used = used; _since = _tk.Now; _running = true; Run(); }
            public void Pause() { if (!_running) return; _used += _tk.Now - _since; _running = false; _anim?.Stop(); Frac.SetValue(Math.Max(0, 1 - _used / _limit)); }
            public void Resume() { if (_running) return; _since = _tk.Now; _running = true; Run(); }
            public void Reset() { _anim?.Stop(); _limit = 1; _used = 0; _since = 0; _running = false; Frac.SetValue(1); }
            public double Limit => _limit;
        }
        Clock _clk;

        // ---- state ------------------------------------------------------------------------------------------------
        public string Phase { get; private set; } = "load";
        PlayState _play;
        int _mistakes;
        int? _selected, _dragK;
        int _peekLeft, _left;
        KeyLoop _warnLoop;
        bool _paused, _showInside = true, _foodMoved;
        // Game.js winning: the round is sorted; the ones at home wave inside, under the shutting doors
        bool _winning;
        // Game.js SHUT_AT / SHUT_MS: the win's doors start to swing shut, and take this long
        const double SHUT_AT = 350, SHUT_MS = 650;
        Dictionary<int, int> _insideNow = new Dictionary<int, int>();
        readonly List<int> _timers = new List<int>();
        int _interval = -1;
        bool _started;

        void Later(double ms, Action fn) => _timers.Add(_tk.SetTimeout(fn, ms));
        // what a component's effect does once React has rendered a state change: at the end of the frame it happened in
        // (Update runs them first)
        readonly List<Action> _effects = new List<Action>();
        void Effect(Action a) => _effects.Add(a);
        void ClearTimers() { foreach (var t in _timers) _tk.ClearTimeout(t); _timers.Clear(); }

        static SpringConfig Spring(double to, double friction, double tension) => new SpringConfig { ToValue = to, Friction = friction, Tension = tension, UseNativeDriver = true };
        static TimingConfig Timing(double to, double ms, Func<double, double> easing = null) => new TimingConfig { ToValue = to, Duration = ms, Easing = easing, UseNativeDriver = true };

        /// <summary>Starts the first level with the clock (Ticker.Default) where it is.</summary>
        static readonly string[] LoadSounds = { "fs_pop", "fs_peek", "fs_doorClose", "fs_doorOpen", "fs_rattle", "fs_jump", "fs_land", "fs_tumble", "fs_pick", "fs_drop", "fs_snap", "fs_wrong", "fs_impostor", "fs_swap", "fs_heart", "fs_mixed", "sd_tick", "sd_solve", "sd_confetti", "sd_boardIn" };

        public void Start()
        {
            if (_started) return;
            _started = true;
            _clk = new Clock(_tk);
            Snd.Preload(LoadSounds);
            NewRound();
        }

        // ---- where a piece sits (Game.js spotOf / insideXY) ---------------------------------------------------------
        (float x, float y, float s) SpotOf(Place loc)
        {
            if (loc.IsSlot)
            {
                // a door bin: standing on its floor, as big as it is there (scaled about its middle)
                if (_g.IsDoor(loc.I)) { var d = _g.Door(loc.I); return (d.Ax - _P / 2, d.Ay - _P / 2 - d.Scale * _P / 2 + 0.02f * _P * d.Scale, d.Scale); }
                var c = SlotCenter(_g, loc.I);
                return (c.x - _P / 2, c.y + _g.S / 2 - _P - 1, 1);
            }
            var t = TrayCenter(_tg, loc.I);
            return (t.x - _P / 2, t.y - _P / 2, _trayScale);
        }

        (float x, float y) InsideXY(int slot)
        {
            if (_g.IsDoor(slot)) { var at = SpotOf(Place.Slot(slot)); return (at.x - _g.Ix, at.y - _g.Iy); }
            return ((slot % _g.Cols) * _g.S + (_g.S - _P) / 2, (slot / _g.Cols) * (_g.S + SHELF) + _g.S - _P - 1);
        }

        void Fly(int k, Place loc, double bounce = 7, double hop = 0)
        {
            var A = _anims[k];
            var to = SpotOf(loc);
            var list = new List<CompositeAnimation>
            {
                Animated.Spring(A.X, Spring(to.x, bounce, 90)),
                Animated.Spring(A.Y, Spring(to.y, bounce, 90)),
                Animated.Spring(A.S, Spring(to.s, 6, 110)),
                Animated.Timing(A.Lift, Timing(0, 140)),
            };
            if (hop != 0) list.Add(Animated.Sequence(Animated.Timing(A.Hop, Timing(-hop, 160, Easing.Out(Easing.Quad))), Animated.Timing(A.Hop, Timing(0, 200, Easing.In(Easing.Quad)))));
            Animated.Parallel(list).Start();
        }

        void HopInside(int k, int slot)
        {
            var A = _ins[k];
            var to = InsideXY(slot);
            // (to or from a door bin: drawn over the doors until it's down)
            if (_g.IsDoor(slot) || _g.IsDoor(_inSlot[k])) _hopUntil[k] = _tk.Now + 580;
            _inSlot[k] = slot;
            Animated.Parallel(
                Animated.Timing(A.X, Timing(to.x, 560, Easing.InOut(Easing.Quad))),
                Animated.Timing(A.D, Timing(InsideScale(slot), 560, Easing.InOut(Easing.Quad))),
                Animated.Sequence(
                    Animated.Timing(A.Y, Timing(to.y - _g.S * 0.6, 280, Easing.Out(Easing.Quad))),
                    Animated.Timing(A.Y, Timing(to.y, 280, Easing.In(Easing.Quad))))).Start();
        }

        void SwapNow(int a, int b)
        {
            bool ha = _insideNow.TryGetValue(a, out var pa), hb = _insideNow.TryGetValue(b, out var pb);
            if (ha) HopInside(pa, b);
            if (hb) HopInside(pb, a);
            var next = new Dictionary<int, int>(_insideNow);
            next.Remove(a); next.Remove(b);
            if (ha) next[b] = pa;
            if (hb) next[a] = pb;
            _insideNow = next;
            Snd.Play("fs_swap");
        }

        // ---- the end of a level -----------------------------------------------------------------------------------
        Card _result, _fail, _pause;
        readonly List<Card> _cards = new List<Card>();   // on screen (closing ones too), bottom first: result, fail, pause
        public IEnumerable<ICardView> Cards => AllCards();

        Card Open(Card c, int rank)
        {
            // (the card's Overlay starts once React has rendered it)
            Effect(c.Show);
            _cards.Add(c);
            _ranks[c] = rank;
            _cards.Sort((x, y) => _ranks[x].CompareTo(_ranks[y]));
            return c;
        }
        readonly Dictionary<Card, int> _ranks = new Dictionary<Card, int>();
        static void Close(ref Card c, bool emptied = false) { c?.Hide(emptied); c = null; }

        void Lose(string reason)
        {
            if (Phase != "place") return;
            if (_blitz) { BlitzStop(reason); return; }
            // (2026-12-12, GAMES.md "the rescue offer": the save card first, SortLevel.Cards.cs)
            if (Rescue) { RescueStop(reason); return; }
            LoseNow(reason, false);
        }

        // the level is lost (`sounded`: its sounds already played, as the rescue card came up)
        void LoseNow(string reason, bool sounded)
        {
            Phase = "lost";
            _clk.Pause();
            SetSelected(null);
            _hoverO.SetValue(0);
            if (!sounded) { Snd.Play(reason == "time" ? "sd_timeUp" : "sd_blitzFail"); Snd.Wrong(); }
            // show where they all belonged: the ones not home hop there, the impostors still in the tray are found out and
            // spin away; then everyone droops, and the card
            var sadList = new List<(int k, double delay)>();
            double last = 0;
            int n = 0;
            bool rigs = _rigLive;
            for (int k = 0; k < Board.Pieces.Count; k++)
            {
                if (_play.Gone.Contains(k)) continue;
                NextTurn(k);
                var p = Board.Pieces[k];
                if (p.Home == null)
                {
                    var c = SpotOf(_play.At[k]);
                    int dir = AwayDir(c.x + _P / 2);
                    double delay = 150 + n++ * 110;
                    CaughtStill(k, dir, c.y, delay);
                    if (rigs) R("caught", Rid(k), (double)dir, delay);
                    continue;
                }
                if (_play.Locked.Contains(k)) { sadList.Add((k, 350 + sadList.Count * 50)); continue; }
                int kk = k; int home = p.Home.Value;
                double d = 200 + k * 70;
                Later(d, () =>
                {
                    BinLift(kk);
                    Fly(kk, Place.Slot(home), hop: 30);
                    if (rigs) R("go", Rid(kk), Spot(SpotOf(Place.Slot(home))), O("crowd", true, "h", 30.0));
                });
                if (_g.IsDoor(home)) SettleLater(kk, d + 700);
                sadList.Add((k, d + 480));
                last = Math.Max(last, d + 480);
            }
            Droop(sadList);
            var outc = Levels.AfterLevel(Profile, _theme, Spec, false, _mistakes, null);
            SortSave.Record(outc.Update);   // (signed in: saveSort)
            Apply(outc.Update);
            var uri = Board.Pieces.Count > 0 ? Board.Pieces[0].Uri : null;
            Later(Math.Max(1900, last + 1000), () => _fail = Open(SortCards.FailCard(_sw, _sh, reason, uri, Replay, Leave), 1));
        }

        // A loss: everyone droops (`list`: who, when), a deflating sigh, then a slow sad sway.
        bool _sad;
        void Droop(List<(int k, double delay)> list)
        {
            if (list.Count == 0) return;
            if (_rigLive)
            {
                var rl = new List<object>();
                foreach (var (k, delay) in list) rl.Add(O("id", Rid(k), "delay", delay));
                R("lose", rl);
            }
            double first = double.MaxValue;
            foreach (var (k, delay) in list)
            {
                var A = _anims[k];
                Later(delay, () => Animated.Timing(A.Sq, Timing(0.24, 520, Easing.Out(Easing.Quad))).Start());
                first = Math.Min(first, delay);
            }
            Later(first, () => _sad = true);
        }

        // ---- the stills' own moves (develop's Game.js; the rigs do these on their page) ------------------------------
        // A piece's turn: a later step of one of its moves is dropped once the player has picked it up again.
        readonly Dictionary<int, int> _turns = new Dictionary<int, int>();
        int TurnOf(int k) => _turns.TryGetValue(k, out var t) ? t : 0;
        void NextTurn(int k) => _turns[k] = TurnOf(k) + 1;
        void LaterFor(int k, double ms, Action fn) { int t = TurnOf(k); Later(ms, () => { if (TurnOf(k) == t) fn(); }); }

        // a sweat drop running down
        void Sweat(PieceAnim A)
        {
            A.Sweat.SetValue(0);
            Animated.Timing(A.Sweat, Timing(1, 900, Easing.In(Easing.Quad))).Start();
        }

        // an impostor found out: a guilty jump, then a spin away off the nearer side, smaller and smaller (`y0`: where it
        // stands, its still's top)
        void CaughtStill(int k, int dir, double y0, double delay = 0)
        {
            var A = _anims[k];
            double PP = _P, W = AreaW;
            LaterFor(k, delay, () =>
            {
                Sweat(A);
                Animated.Sequence(
                    Animated.Timing(A.Sq, Timing(0.35, 70)),
                    Animated.Parallel(
                        Animated.Timing(A.Hop, Timing(-PP * 0.5, 230, Easing.Out(Easing.Quad))),
                        Animated.Timing(A.Sq, Timing(-0.45, 160)))).Start();
            });
            LaterFor(k, delay + 320, () =>
            {
                var ease = Easing.In(Easing.Quad);
                Animated.Parallel(
                    Animated.Timing(A.X, Timing(dir < 0 ? -PP * 1.6 : W + PP * 0.6, 720, ease)),
                    Animated.Timing(A.Y, Timing(y0 - PP * 0.9, 720, Easing.Out(Easing.Quad))),
                    Animated.Timing(A.Spin, Timing(dir * 900, 720, ease)),
                    Animated.Timing(A.S, Timing(0.45, 720)),
                    Animated.Timing(A.O, Timing(0, 720, Easing.In(Easing.Cubic))),
                    Animated.Timing(A.Sq, Timing(0, 300))).Start();
            });
        }

        // which side a squishy at `x` (the play area's) spins away to: the nearer one
        int AwayDir(double x) => x < AreaW / 2 ? -1 : 1;

        void Win()
        {
            Phase = "won";
            _clk.Pause();
            SetSelected(null);
            _hoverO.SetValue(0);
            _winning = true;
            bool rigs = _rigLive;
            // impostors still in the tray: found out, a guilty jump and a spin away
            int n = 0;
            for (int k = 0; k < Board.Pieces.Count; k++)
            {
                if (Board.Pieces[k].Home != null || _play.Gone.Contains(k)) continue;
                var c = SpotOf(_play.At[k]);
                int dir = AwayDir(c.x + _P / 2);
                double delay = 100 + n++ * 110;
                NextTurn(k);
                CaughtStill(k, dir, c.y, delay);
                if (rigs) R("caught", Rid(k), (double)dir, delay);
            }
            Snd.Play("sd_solve");
            Snd.Win();
            // a bounce wave along the shelves, column by column (each row a little behind), as the doors swing shut over
            // it (the stills: the inside ones, at home under the doors)
            var G = _g;
            // (a door bin's: with the shelf of its height, the door's after the inside's)
            double WaveAt(int home)
            {
                if (!G.IsDoor(home)) return 150 + (home % G.Cols) * 70 + (home / G.Cols) * 40;
                var b = G.Door(home);
                return 150 + (b.Door == 0 && (_m.Doors == 2 || _m.Hinge == "left") ? -70 : G.Cols * 70) + Math.Min(G.Rows - 1, b.Bin * 2) * 40;
            }
            // the ones home in a door bin wave there as their stills, with the door as it shuts (their rigs hidden)
            for (int k = 0; k < Board.Pieces.Count; k++)
            {
                var h = Board.Pieces[k].Home;
                if (h == null) continue;
                _inSlot[k] = h.Value;
                if (!G.IsDoor(h.Value)) continue;
                NextTurn(k);
                _binStill[k] = false;
                if (rigs) R("place", Rid(k), Spot(SpotOf(Place.Slot(h.Value)), 0.0));
            }
            if (rigs)
            {
                var wave = new List<object>();
                for (int k = 0; k < Board.Pieces.Count; k++) if (Board.Pieces[k].Home != null && !G.IsDoor(Board.Pieces[k].Home.Value)) wave.Add(O("id", Rid(k), "delay", WaveAt(Board.Pieces[k].Home.Value)));
                R("win", wave, null);
            }
            for (int k = 0; k < Board.Pieces.Count; k++)
            {
                var p = Board.Pieces[k];
                // (the rigs wave the shelves' ones: their stills from the deal stay hidden, not left standing under them)
                if (p.Home != null && rigs && !G.IsDoor(p.Home.Value)) _ins[k].S.SetValue(0);
                if (p.Home == null || (rigs && !G.IsDoor(p.Home.Value))) continue;
                var at = InsideXY(p.Home.Value);
                var I = _ins[k];
                I.X.SetValue(at.x); I.Y.SetValue(at.y); I.S.SetValue(1); I.D.SetValue(InsideScale(p.Home.Value)); I.Hop.SetValue(0); I.Sq.SetValue(0);
                double hh = G.S * 0.42 * InsideScale(p.Home.Value);
                Later(WaveAt(p.Home.Value), () => Animated.Sequence(
                    Animated.Timing(I.Sq, Timing(0.3, 70)),
                    Animated.Parallel(
                        Animated.Timing(I.Hop, Timing(-hh, 170, Easing.Out(Easing.Quad))),
                        Animated.Timing(I.Sq, Timing(-0.4, 120))),
                    Animated.Parallel(
                        Animated.Timing(I.Hop, Timing(0, 170, Easing.In(Easing.Quad))),
                        Animated.Timing(I.Sq, Timing(0, 170))),
                    Animated.Timing(I.Sq, Timing(0.3, 60)),
                    Animated.Spring(I.Sq, Spring(0, 3.5, 170))).Start());
            }
            Animated.Sequence(Array.ConvertAll(new[] { 0.4, 1, 0.5, 1 }, v => Animated.Timing(_light, Timing(v, 110)))).Start();
            Later(250, () => { Snd.Play("sd_confetti"); Spray("confetti", G.Ix + G.W / 2, G.Iy + G.H * 0.3, 1.2); });
            // the doors swing shut over the wave, the lamp going out (the rig page clips its squishies to the shelves they
            // haven't covered yet, on the same curve); shut: a thud, a squash and two bursts
            Later(SHUT_AT, () =>
            {
                if (rigs) R("win", new List<object>(), O("ms", SHUT_MS, "deg", (double)G.Deg, "persp", (double)G.Persp, "list", DoorsForRigs()));
            });
            Later(SHUT_AT, () => Animated.Parallel(
                Animated.Timing(_door, Timing(0, SHUT_MS, Easing.In(Easing.Quad))),
                Animated.Timing(_light, Timing(0, SHUT_MS))).Start(r =>
                {
                    if (!r.Finished || !Alive) return;
                    Snd.Play("fs_doorClose");
                    Snd.Place();
                    Animated.Sequence(Animated.Timing(_sq, Timing(0.45, 60)), Animated.Spring(_sq, Spring(0, 4, 180))).Start();
                    Spray("confetti", G.Ix + G.W * 0.25, G.Iy + G.H * 0.4, 1);
                    Spray("confetti", G.Ix + G.W * 0.75, G.Iy + G.H * 0.4, 1);
                }));
            // Blitz: one more cleared; on to the next round
            if (_blitz) { BlitzCleared(); return; }
            double ms = _clk.Elapsed();
            var outc = Levels.AfterLevel(Profile, _theme, Spec, true, _mistakes, ms);
            SortSave.Paid(outc, Profile);
            Apply(outc.Update);
            var res = new SortCards.Result
            {
                Stars = (int)outc.Stars, Coins = outc.Coins, Xp = outc.Xp, LevelUps = outc.LevelUps?.Count ?? 0, Unlocked = outc.Unlocked, Mistakes = _mistakes, Ms = ms,
                Before = outc.Before != null ? new XpLevel(outc.Before.Level, outc.Before.Into, outc.Before.Need) : (XpLevel?)null,
                After = outc.After != null ? new XpLevel(outc.After.Level, outc.After.Into, outc.After.Need) : default,
            };
            var spec = Spec;
            Later(1700, () => _result = Open(SortCards.ResultCard(_sw, _sh, res, _lv >= Levels.LEVELS, Next, Replay, Leave, Trio()), 0));
        }

        void Mistake()
        {
            // (Developer mode's god mode, DevTools.God: the buzz, nothing lost)
            if (DevTools.God) { Snd.Wrong(); return; }
            _mistakes += 1;
            Snd.Wrong();
            if (_blitz) { BlitzStop("mistake"); return; }
            Later(160, () => Snd.Play("fs_heart"));
            if (_mistakes >= Levels.HEARTS) Later(500, () => Lose("hearts"));
        }

        // a piece let go (or a tapped spot): the board's rule, then the animation
        void HandleDrop(int k, Place target)
        {
            var before = _play;
            var from = before.At[k];
            var r = Sort.Board.Drop(Board, before, k, target);
            _play = r.State;
            SetSelected(null);
            _hoverO.SetValue(0);
            var A = _anims[k];
            bool rigs = _rigLive;
            // where it is: under the finger if it was dragged, else still in its spot
            var here = (x: A.X.GetValue(), y: A.Y.GetValue());
            NextTurn(k);
            if (r.Outcome == Sort.Board.Lock)
            {
                // squashed into its spot, a happy hop, sparkles
                Fly(k, r.State.At[k], bounce: 5);
                JoyStill(k);
                if (rigs) R("correct", Rid(k), Spot(SpotOf(r.State.At[k])));
                if (IsDoorSpot(r.State.At[k])) SettleLater(k, 1300);
                if (target.IsSlot) { var sc = SlotCenter(_g, target.I); Spray("spark", sc.x, sc.y, 1.1); }
                Snd.Play("fs_snap");
                Snd.Place();
                A.Tick.SetValue(0);
                Animated.Sequence(Animated.Spring(A.Tick, Spring(1, 4, 160))).Start();
                if (r.Bumped.HasValue)
                {
                    int b = r.Bumped.Value; var st = r.State;
                    NextTurn(b);
                    if (IsDoorSpot(st.At[b])) SettleLater(b, 120 + 800);
                    Later(120, () =>
                    {
                        BinLift(b);
                        Fly(b, st.At[b], hop: 26); LaterFor(b, 380, () => Squash(_anims[b], 0.35));
                        if (rigs) R("go", Rid(b), Spot(SpotOf(st.At[b])), O("h", 26.0));
                        Snd.Play("fs_drop");
                    });
                }
                // (once the last one's happy hop is down)
                if (Sort.Board.Solved(Board, r.State)) Later(700, Win);
            }
            else if (r.Outcome == Sort.Board.Wrong)
            {
                // onto the wrong spot, a shake of the head (no!) with a sweat drop, and one big bounce back to the tray
                Snd.Play("fs_wrong");
                var at = CenterOf(k);
                Spray("angry", at.x, at.y, 1);
                NopeStill(k, target, from);
                if (rigs) R("wrong", Rid(k), Spot(SpotOf(target)), Spot(SpotOf(from)));
                if (IsDoorSpot(from)) SettleLater(k, 1500);
                Mistake();
            }
            else if (r.Outcome == Sort.Board.Impostor)
            {
                // found out: a guilty jump, then it spins away
                Snd.Play("fs_impostor");
                Say("IMPOSTOR!", ink: "#8e1030", small: true, hold: 500, sub: "It was never inside!");
                int dir = AwayDir(here.x + _P / 2);
                CaughtStill(k, dir, here.y);
                if (rigs) R("caught", Rid(k), (double)dir, 0.0);
                Later(380, () => Spray("poof", here.x + _P / 2, here.y + _P / 2, 1.2));
                Mistake();
            }
            else
            {
                // back to the tray (or where it was), landing with a squash
                Fly(k, r.State.At[k]);
                LaterFor(k, 220, () => Squash(A, 0.3));
                if (rigs) R("go", Rid(k), Spot(SpotOf(r.State.At[k])), O("h", 14.0));
                if (IsDoorSpot(r.State.At[k])) SettleLater(k, 700);
                Snd.Play("fs_drop");
            }
        }

        // squashed flat, then springing back with a wobble
        static void Squash(PieceAnim A, double hard = 0.5) =>
            Animated.Sequence(Animated.Timing(A.Sq, Timing(hard, 60, Easing.Out(Easing.Quad))), Animated.Spring(A.Sq, Spring(0, 3.5, 170))).Start();

        // the right spot: squashed in as it lands, a happy hop, squashed again
        void JoyStill(int k)
        {
            var A = _anims[k];
            double S = _g.S;
            LaterFor(k, 170, () => Squash(A, 0.6));
            LaterFor(k, 330, () => Animated.Parallel(
                Animated.Sequence(
                    Animated.Timing(A.Hop, Timing(-S * 0.3, 180, Easing.Out(Easing.Quad))),
                    Animated.Timing(A.Hop, Timing(0, 180, Easing.In(Easing.Quad)))),
                Animated.Sequence(
                    Animated.Timing(A.Sq, Timing(-0.45, 120)),
                    Animated.Timing(A.Sq, Timing(0, 240)))).Start(r => { if (r.Finished) Squash(A, 0.45); }));
        }

        // a wrong spot: onto it, a shake of the head with a sweat drop, then one big bounce back to `back`
        void NopeStill(int k, Place at, Place back)
        {
            var A = _anims[k];
            Fly(k, at, bounce: 8);
            LaterFor(k, 160, () =>
            {
                Squash(A, 0.35);
                Sweat(A);
                A.Tilt.SetValue(0);
                Animated.Sequence(Array.ConvertAll(new double[] { 14, -14, 12, -9, 5, 0 }, v => Animated.Timing(A.Tilt, Timing(v, 80, Easing.InOut(Easing.Quad))))).Start();
            });
            LaterFor(k, 760, () =>
            {
                Fly(k, back, hop: _P * 0.75);
                Animated.Sequence(Animated.Timing(A.Sq, Timing(-0.4, 140)), Animated.Timing(A.Sq, Timing(0, 220))).Start();
            });
            LaterFor(k, 1140, () => { Squash(A, 0.45); Snd.Play("fs_drop"); });
        }

        // ---- the timeline -----------------------------------------------------------------------------------------
        void StartPlace()
        {
            Phase = "place";
            // the deal's rigs drawn only now (a slow phone): everyone's at rest, so they take over here
            if (!_rigLive && _rigTag == _castTag)
            {
                for (int k = 0; k < Board.Pieces.Count; k++) if (!_play.Gone.Contains(k)) R("place", Rid(k), Spot(SpotOf(_play.At[k]), _binStill[k] ? 0 : 1));
                _rigLive = true;
            }
            var notes = new List<string>();
            if (Spec.Decoys > 0) notes.Add($"{Spec.Decoys} impostor{(Spec.Decoys > 1 ? "s" : "")} snuck in!");
            if (Spec.Mixed > 0) notes.Add("Some got mixed up inside!");
            if (Spec.Mixed > 0) Later(300, () => Snd.Play("fs_mixed"));
            Say("PUT THEM BACK!", small: true, sub: notes.Count > 0 ? string.Join("  ", notes) : "Drag or tap them home", hold: 900);
            // (Blitz: each round on its own clock, BlitzSpec's)
            _clk.Start(Spec.LimitMs);
            if (_blitz) _runStarted = true;
            Effect(() => { if (Phase == "place" && !_paused) StartInterval(); });
        }

        // the clock running out (and the time left, by the second), every 250 ms while sorting
        void StartInterval()
        {
            StopInterval();
            void Tick()
            {
                if (Phase != "place" || _paused) { _interval = -1; return; }
                double ms = _clk.Limit - _clk.Elapsed();
                _left = (int)Math.Ceiling(ms / 1000);
                if (ms <= 0) Lose("time");
                if (Phase == "place" && !_paused) _interval = _tk.SetTimeout(Tick, 250); else _interval = -1;
            }
            _interval = _tk.SetTimeout(Tick, 250);
        }
        void StopInterval() { if (_interval >= 0) _tk.ClearTimeout(_interval); _interval = -1; }

        void Tumble()
        {
            Phase = "tumble";
            Snd.Play("fs_tumble");
            // the rigs play the deal from here if the page has drawn them all by now (else the stills do)
            bool rigs = _rigTag == _castTag;
            _rigLive = rigs;
            int n = 0;
            for (int k = 0; k < Board.Pieces.Count; k++)
            {
                var A = _anims[k];
                var a = Board.After[k];
                A.Lift.SetValue(0); A.Hop.SetValue(0); A.Shake.SetValue(0); A.Tick.SetValue(0);
                A.Sq.SetValue(0); A.Tilt.SetValue(0); A.Spin.SetValue(0); A.Sweat.SetValue(0);
                if (a.IsSlot)
                {
                    var to0 = SpotOf(a);
                    A.X.SetValue(to0.x); A.Y.SetValue(to0.y); A.S.SetValue(to0.s);
                    Animated.Timing(A.O, Timing(1, 140)).Start();
                    // (left in a door bin: its still there, with the door as it flies open)
                    if (_g.IsDoor(a.I)) { _binStill[k] = true; if (rigs) R("place", Rid(k), Spot(to0, 0.0)); continue; }
                    if (rigs) R("tumble", Rid(k), null, Spot(to0), 0.0, 0.0, true);
                    continue;
                }
                // out of the middle of the inside, into the tray, one after another (arms up, flailing)
                double fx = _g.Ix + _g.W / 2 - _P / 2 + (Random() - 0.5) * _g.W * 0.35, fy = _g.Iy + _g.H * 0.45 - _P / 2 + (Random() - 0.5) * _g.H * 0.3;
                A.X.SetValue(fx);
                A.Y.SetValue(fy);
                A.S.SetValue(0.75);
                double delay = n * 85;
                n += 1;
                var place = a;
                int kk = k;
                if (rigs) { var to1 = SpotOf(place); R("tumble", Rid(k), O("x", fx, "y", fy, "s", 0.75), Spot(to1), delay, (double)(Math.Min(to1.y, _g.Iy) - 60), false); }
                Later(delay, () =>
                {
                    var to = SpotOf(place);
                    if (!rigs) LaterFor(kk, 560, () => Squash(A, 0.35));
                    Animated.Parallel(
                        Animated.Timing(A.O, Timing(1, 90)),
                        Animated.Timing(A.X, Timing(to.x, 560, Easing.Out(Easing.Quad))),
                        Animated.Sequence(
                            Animated.Timing(A.Y, Timing(Math.Min(to.y, _g.Iy) - 60, 230, Easing.Out(Easing.Quad))),
                            Animated.Timing(A.Y, Timing(to.y, 330, Easing.Bounce))),
                        Animated.Timing(A.S, Timing(_trayScale, 560))).Start();
                });
            }
            Later(n * 85 + 650, StartPlace);
        }

        void OpenUp()
        {
            Phase = "open";
            Snd.Play("fs_doorOpen");
            Snd.Place();
            Animated.Timing(_door, Timing(1, 440, Easing.Out(Easing.Back(1.5)))).Start();
            var vs = new[] { 0.9, 0.2, 1, 0.5, 1 }; var ms = new double[] { 90, 60, 90, 50, 120 };
            var seq = new CompositeAnimation[5];
            for (int i = 0; i < 5; i++) seq[i] = Animated.Timing(_light, Timing(vs[i], ms[i]));
            Animated.Sequence(seq).Start();
            Later(230, Tumble);
        }

        CompositeAnimation T(AnimatedValue v, double to, double ms, Func<double, double> ease = null) => Animated.Timing(v, Timing(to, ms, ease ?? Easing.InOut(Easing.Quad)));

        void Shake()
        {
            Phase = "shake";
            _showInside = false;
            _foodMoved = true;
            Say("SHAKE SHAKE!", hold: 900);
            Snd.Play("fs_rattle");
            var steps = new List<CompositeAnimation>();
            for (int i = 0; i < 9; i++)
            {
                int s = i % 2 != 0 ? -1 : 1;
                steps.Add(Animated.Parallel(T(_rot, s * (3 + i * 0.35), 85), T(_tx, s * 5, 85)));
            }
            steps.Add(Animated.Parallel(T(_rot, 0, 80), T(_tx, 0, 80)));
            var rattle = Animated.Sequence(steps);
            CompositeAnimation Jump(double height, double spin) => Animated.Sequence(
                Animated.Parallel(T(_sq, 0.6, 90)),
                Animated.Parallel(T(_ty, -height, 250, Easing.Out(Easing.Quad)), T(_sq, -1, 250), T(_rot, spin, 250)),
                Animated.Parallel(T(_ty, 0, 210, Easing.In(Easing.Quad)), T(_sq, 0, 210), T(_rot, 0, 210)));
            rattle.Start(r0 =>
            {
                if (!r0.Finished || !Alive) return;
                Snd.Play("fs_jump");
                Jump(34, -5).Start(r1 =>
                {
                    if (!r1.Finished || !Alive) return;
                    Land();
                    Animated.Sequence(T(_sq, 1, 70), Animated.Spring(_sq, Spring(0, 4, 160))).Start(r2 =>
                    {
                        if (!r2.Finished || !Alive) return;
                        Snd.Play("fs_jump", rate: 1.12);
                        Jump(52, 7).Start(r3 =>
                        {
                            if (!r3.Finished || !Alive) return;
                            Land();
                            Animated.Sequence(T(_sq, 1, 70), Animated.Spring(_sq, Spring(0, 3.5, 160))).Start();
                            Later(380, OpenUp);
                        });
                    });
                });
            });
        }

        void Land()
        {
            Snd.Play("fs_land");
            Snd.Place();
            Spray("dust", _g.Bx + 26, _g.By + _g.BodyH + 8, 1.4);
            Spray("dust", _g.Bx + _g.BodyW - 26, _g.By + _g.BodyH + 8, 1.4);
        }

        bool Alive => _started && !_exited;
        bool _exited;

        void CloseUp()
        {
            Phase = "close";
            Animated.Parallel(Animated.Timing(_door, Timing(0, 400, Easing.In(Easing.Quad))), Animated.Timing(_light, Timing(0, 380))).Start(r =>
            {
                if (!r.Finished || !Alive) return;
                Snd.Play("fs_doorClose");
                Snd.Place();
                Animated.Sequence(Animated.Timing(_sq, Timing(0.45, 60)), Animated.Spring(_sq, Spring(0, 4, 180))).Start();
                Later(320, Shake);
            });
        }

        void Peek()
        {
            Phase = "peek";
            Snd.Play("fs_peek");
            Say("REMEMBER!", hold: 700, sub: Board.Swaps.Count > 0 ? "Keep watching until the doors shut!" : null);
            _peekBar.SetValue(1);
            Animated.Timing(_peekBar, Timing(0, Spec.PeekMs, Easing.Linear)).Start();
            int secsN = (int)Math.Ceiling(Spec.PeekMs / 1000.0);
            _peekLeft = secsN;
            for (int s = 1; s < secsN; s++) { int left = secsN - s; Later(Spec.PeekMs - (secsN - s) * 1000, () => { _peekLeft = left; if (left <= 3) { Snd.Play("sd_tick"); Snd.Tick(); } }); }
            for (int i = 0; i < Board.Swaps.Count; i++)
            {
                var pair = Board.Swaps[i];
                Later(Spec.PeekMs - 450 - (Board.Swaps.Count - i) * 820, () => SwapNow(pair[0] ?? -1, pair[1] ?? -1));
            }
            Later(Spec.PeekMs, CloseUp);
        }

        void Deal()
        {
            Phase = "deal";
            Animated.Timing(_clutterIn, Timing(1, 260)).Start();
            int n = 0;
            foreach (var kv in Board.Start)
            {
                int k = kv.Value;
                int nn = n;
                Later(n * 110, () => { Animated.Spring(_ins[k].S, Spring(1, 4, 170)).Start(); Snd.Play("fs_pop", rate: 0.9 + nn * 0.07); });
                n++;
            }
            Later(n * 110 + 380, Peek);
        }

        // a new deal: reset everything and start (Game.js's effect on [board, readyKey])
        void NewRound()
        {
            _deal++;
            ClearTimers();
            _effects.Clear();
            StopInterval();
            Close(ref _result, true);
            Close(ref _fail);
            Close(ref _pause);
            Close(ref _twistCard); Close(ref _gateCard); Close(ref _blitzRulesCard);
            if (!_blitz) ResetRescue();
            _hints.NewLevel();
            var rec = Levels.Record(Profile);
            if (_blitz) Spec = Levels.BlitzSpec(_idx, rec.BSkill);
            else Spec = Levels.LevelSpec(_lv, rec.Of(_theme).Skill);
            if (MakeBoardHook != null) Board = MakeBoardHook(Spec);
            else
            {
                var pool = PoolFor(_theme, Spec.Count + Spec.Decoys);
                Spec.Decoys = Math.Max(0, Math.Min(Spec.Decoys, pool.Count - Spec.Count));   // (never more impostors said than dealt)
                Board = Sort.Board.MakeBoard(Spec, pool, Random, Props.Kinds);
            }
            _m = SortModels.ModelOf(_theme, Spec.Model);
            _tg = TrayWide(AreaW, AreaH, Board.TrayCap);
            // (the shelves start under the top HUD, 2026-12-12: SortArt.TopBand)
            _g = Geometry(AreaW - _tg.Tw - 20, AreaH, Spec.Rows, Spec.Cols, _m, 0, band: SortArt.TopBand);
            _P = JsRound(_g.S * 0.8); _Q = JsRound(_g.S * 0.74);
            _trayScale = Math.Min(1, _tg.Cell * 0.94f / _P);
            SetupDoors();
            if (_anims != null) foreach (var A in _anims) { A.Wob.Unmount(); A.Pulse.Unmount(); A.Wig.Unmount(); A.Sway.Unmount(); }
            _ins = new InsideAnim[Board.Pieces.Count];
            _anims = new PieceAnim[Board.Pieces.Count];
            for (int k = 0; k < _ins.Length; k++) { _ins[k] = new InsideAnim(); _anims[k] = new PieceAnim(); }

            _clk.Reset();
            _paused = false;
            SetSelected(null); _dragK = null;
            _bannerOn = false;
            _mistakes = 0;
            _left = 0;
            _play = Sort.Board.StartState(Board);
            _showInside = true;
            _foodMoved = false;
            _winning = false;
            _sad = false;
            // the deal's rigs: sent to the page now, they load through the peek (none if one of them has no rig)
            StopHuh();
            CastDeal();
            _turns.Clear();
            _clutterIn.SetValue(0);
            _insideNow = new Dictionary<int, int>(Board.Start);
            _door.SetValue(1); _light.SetValue(1);
            _rot.SetValue(0); _tx.SetValue(0); _ty.SetValue(0); _sq.SetValue(0);
            _hoverO.SetValue(0);
            _pop.SetValue(0);
            foreach (var kv in Board.Start) { var p = InsideXY(kv.Key); _ins[kv.Value].X.SetValue(p.x); _ins[kv.Value].Y.SetValue(p.y); _ins[kv.Value].D.SetValue(InsideScale(kv.Key)); }
            Phase = "intro";
            Animated.Spring(_pop, Spring(1, 6, 70)).Start();
            // (2026-12-12) a twist met for the first time gets its card first (Ui/Cards/TwistShotCard, SortLevel.Cards NextTwist; the user: "it should be
            // shown at the 1st level that this already starts in and only then, add it to the how to play manual"), and
            // opening Blitz its rules (SortRules.Blitz; the user: "each time we start blitz mode, we will display
            // instructions for it specifically"; PLAY AGAIN goes straight to the countdown): the hello waits for GOT IT /
            // START, the fridge standing under the card
            _twistsDue.Clear();
            if (!_blitz && ShowTwists) foreach (var t in Levels.TwistsOf(Spec)) if (!Levels.TwistMet(Profile, t)) _twistsDue.Add(t);
            if (_twistsDue.Count > 0) NextTwist();
            else if (_blitz && !_runStarted && ShowBlitzRules && !_blitzRulesShown) BlitzRules();
            else Hello();
            if (!_blitz) OnLevel?.Invoke(_lv);
        }

        // the deal's hello: LEVEL n (a bigger fridge: BIGGER FRIDGE!, from level 51 TRICKIER NOW!) and its chips, or Blitz's
        // ROUND n (its first: 3, 2, 1, GO!); then the deal
        void Hello()
        {
            bool bigger = !_blitz && Spec.First && Spec.Lv > 1;
            var chips = new List<string>();
            if (bigger) chips.Add($"LEVEL {Spec.Lv}");
            chips.Add(_blitz ? "SNACK FRIDGE" : Levels.TIER_NAMES[Spec.Tier]);
            // (no "+1 SHELF" chip since 2026-12-12, the user: "i see that its written the '+1 shelf, 4 shelfs' things, i
            // don't want them, remove them please")
            if (Spec.Decoys > 0) chips.Add($"{Spec.Decoys} IMPOSTOR{(Spec.Decoys > 1 ? "S" : "")}");
            if (Spec.Swaps > 0) chips.Add("SNEAKY SWAP");
            if (Spec.Mixed > 0) chips.Add("MIXED UP");
            var sub = $"{_m.Size} · {_m.Name.ToUpperInvariant()}";
            // a Blitz run opens with 3, 2, 1, GO! (the first round's squishies pop in on GO), as the other games' do
            bool countdown = _blitz && !_runStarted;
            if (countdown) _countdown.Set(null);
            else
            {
                // (levels 51 on go round the fridges again, trickier: the first of them says so)
                string hello = Spec.Lv == Levels.OLD_LEVELS + 1 ? "TRICKIER NOW!" : _theme == "fridge" ? "BIGGER FRIDGE!" : "BIGGER CUPBOARD!";
                if (bigger) Say(hello, chips: chips.ToArray(), sub: sub, small: true, hold: 1400);
                else Say(_blitz ? $"ROUND {Spec.Round}" : $"LEVEL {Spec.Lv}", chips: chips.ToArray(), sub: sub, hold: 900);
                Snd.Play("sd_boardIn");
            }
            // (the app waits for any picture still downloading; Unity's are all here)
            if (!countdown) Later(bigger ? 1800 : 1300, Deal);
            else
            {
                CountdownAt = _tk.Now;
                var steps = new[] { "3", "2", "1", "GO!" };
                for (int i = 0; i < steps.Length; i++)
                {
                    var v = steps[i];
                    Later(200 + i * 700, () =>
                    {
                        _countdown.Set(v);
                        Snd.Play(v == "GO!" ? "sd_go" : "sd_count");
                        Snd.Tick();
                        if (v == "GO!") Deal();
                    });
                }
                Later(200 + 4 * 700, () => _countdown.Set(null));
            }
        }

        // the result card's three: the board's first three that have a home, topped up from the theme's pool (Game.js
        // trio; a piece's cut-out "Stack/art/<key>" names its rig)
        string[] Trio()
        {
            static string KeyOf(string uri) => uri == null ? null : uri.Substring(uri.LastIndexOf('/') + 1);
            var want = new List<string>();
            foreach (var p in Board.Pieces) if (p.Home != null && want.Count < 3) want.Add(KeyOf(p.Uri));
            var pool = new List<string>();
            if (_data.Pools.TryGetValue(_theme, out var l)) foreach (var e in OutPool(l)) pool.Add(KeyOf(e.Uri));
            return GameCards.TrioOf(want, pool);
        }

        // (NEXT: SortLevel.Cards.cs, held at a kitchen's star gate)
        void Replay() { _round++; NewRound(); }

        // ---- pause and leaving ------------------------------------------------------------------------------------
        public void Pause()
        {
            if (Phase != "place" || _paused) return;
            _clk.Pause();
            _paused = true;
            StopInterval();
            _pause = Open(SortCards.PauseCard(_sw, _sh, Resume, Leave), 2);
        }

        void Resume()
        {
            _paused = false;
            Close(ref _pause);
            _clk.Resume();
            if (Phase == "place") Effect(StartInterval);
        }

        void Leave()
        {
            ClearTimers();
            StopInterval();
            StopHuh();
            _clk.Reset();
            if (_blitz) PayOut();
            _exited = true;
            OnExit?.Invoke();
        }

        /// <summary>Android's back: a pause resumes, sorting pauses, anything else leaves.</summary>
        public void Back()
        {
            if (_paused) Resume();
            else if (Phase == "place") Pause();
            else if (_blitzCard == "save") SaveEnd();
            else if (Phase == "held") return;
            else Leave();
        }

        // the profile update as Firestore takes it: dotted field paths into nested maps
        void Apply(Dictionary<string, object> update)
        {
            foreach (var kv in update)
            {
                var parts = kv.Key.Split('.');
                IDictionary<string, object> m = Profile;
                for (int i = 0; i < parts.Length - 1; i++)
                {
                    if (!(m.TryGetValue(parts[i], out var next) && next is IDictionary<string, object> nm)) { nm = new Dictionary<string, object>(); m[parts[i]] = nm; }
                    m = nm;
                }
                m[parts[parts.Length - 1]] = kv.Value;
            }
        }

        // ---- the banner ------------------------------------------------------------------------------------------
        readonly AnimatedValue _bannerT = new AnimatedValue(0);
        CompositeAnimation _bannerAnim;
        bool _bannerOn;
        string _bannerMarkup;
        float _bannerH;

        void Say(string text, bool small = false, string ink = null, double hold = 700, string sub = null, string[] chips = null)
        {
            (_bannerMarkup, _bannerH) = SortArt.Banner(AreaW, text, small, ink, chips, sub);
            _bannerOn = true;
            Effect(() =>
            {
                _bannerT.SetValue(0);
                _bannerAnim?.Stop();
                _bannerAnim = Animated.Sequence(
                    Animated.Spring(_bannerT, Spring(1, 5, 140)),
                    Animated.Timing(_bannerT, Timing(1, hold)),
                    Animated.Timing(_bannerT, Timing(2, 220, Easing.In(Easing.Quad))));
                _bannerAnim.Start();
            });
        }

        // ---- touch (screen dp) ------------------------------------------------------------------------------------
        sealed class Touch { public float X0, Y0; public int? K; public bool Moved; }
        Touch _touch;
        bool _cardDown, _backDown;

        bool CardOpen { get { if (BCardOpen) return true; foreach (var c in _cards) if (c.Visible) return true; return false; } }

        int? HitPiece(float x, float y)
        {
            for (int k = Board.Pieces.Count - 1; k >= 0; k--)
            {
                if (_play.Locked.Contains(k) || _play.Gone.Contains(k)) continue;
                var loc = _play.At[k];
                // (in a door bin: the bin and the squishy standing in it)
                if (IsDoorSpot(loc)) { var b = _g.Door(loc.I); if (x >= b.X0 && x <= b.X1 && y >= b.Y0 && y <= b.Y1) return k; continue; }
                var c = loc.IsSlot ? SlotCenter(_g, loc.I) : TrayCenter(_tg, loc.I);
                float half = loc.IsSlot ? _g.S / 2 : _tg.Cell / 2;
                if (Math.Abs(x - c.x) <= half && Math.Abs(y - c.y) <= half) return k;
            }
            return null;
        }

        Place TargetAt(float x, float y)
        {
            int i = SlotAt(_g, x, y);
            if (i >= 0) return Place.Slot(i);
            if (x >= _tg.Tx - 14 && x <= _tg.Tx + _tg.Tw + 14 && y >= _tg.Ty - 20 && y <= _tg.Ty + _tg.Th + 14) return Place.Tray();
            return null;
        }

        void ShowHover(float x, float y)
        {
            int i = SlotAt(_g, x, y);
            _hoverSpot = i;
            if (i < 0) { _hoverO.SetValue(0); return; }
            // (a door bin: lit on its door, DrawDoors)
            if (_g.IsDoor(i)) { _hoverO.SetValue(1); return; }
            var c = SlotCenter(_g, i);
            _hoverX.SetValue(c.x - _g.S / 2); _hoverY.SetValue(c.y - _g.S / 2); _hoverO.SetValue(1);
        }

        // a tap on the cards: the run's first (they're over the level's), then the level's
        void CardsTap(bool down, float sx, float sy)
        {
            for (int i = _bcards.Count - 1; i >= 0; i--) if (_bcards[i].Visible && (down ? _bcards[i].Down(sx, sy) : _bcards[i].Up(sx, sy))) return;
            for (int i = _cards.Count - 1; i >= 0; i--) if (down ? _cards[i].Down(sx, sy) : _cards[i].Up(sx, sy)) break;
        }

        public void Down(float sx, float sy)
        {
            if (CardOpen) { CardsTap(true, sx, sy); _cardDown = true; return; }
            float by = SortArt.BackY(_blitz);
            if (sx >= 10 - 4 && sx <= 58 + 4 && sy >= by - 4 && sy <= by + 52 + 4) { _backDown = true; return; }
            if (InHint(sx, sy)) { _hintDown = true; return; }
            float x = sx - AreaX, y = sy;
            if (x < 0 || x > AreaW || Phase != "place" || _paused) return;
            _touch = new Touch { X0 = x, Y0 = y, K = HitPiece(x, y) };
        }

        public void Move(float sx, float sy)
        {
            var T = _touch;
            if (T == null || T.K == null) return;
            float x = sx - AreaX, y = sy;
            int k = T.K.Value;
            if (!T.Moved)
            {
                if (Math.Sqrt((x - T.X0) * (x - T.X0) + (y - T.Y0) * (y - T.Y0)) < 9) return;
                T.Moved = true;
                // picked up to drag: stretched tall and lifted
                var A = _anims[k];
                NextTurn(k);
                BinLift(k);
                _dragK = k;
                SetSelected(null);
                Snd.Play("fs_pick");
                Snd.Tap();
                A.Tilt.SetValue(0); A.Sweat.SetValue(0); A.Hop.SetValue(0);
                Animated.Parallel(
                    Animated.Spring(A.S, Spring(1.06, 6, 160)),
                    Animated.Timing(A.Lift, Timing(1, 120)),
                    Animated.Sequence(Animated.Timing(A.Sq, Timing(-0.5, 90, Easing.Out(Easing.Quad))), Animated.Spring(A.Sq, Spring(-0.25, 4, 160)))).Start();
                if (_rigLive) R("hold", Rid(k), "drag");
            }
            // held a little above the finger, so it can be seen
            double nx = x - _P / 2, ny = y - _P / 2 - _g.S * 0.42;
            _anims[k].X.SetValue(nx);
            _anims[k].Y.SetValue(ny);
            ShowHover(x, y - _g.S * 0.42f);
            if (_rigLive) R("drag", Rid(k), nx, ny);
        }

        public void Up(float sx, float sy)
        {
            if (_cardDown)
            {
                _cardDown = false;
                CardsTap(false, sx, sy);
                return;
            }
            if (_backDown)
            {
                _backDown = false;
                if (Phase == "place") Pause(); else Leave();
                return;
            }
            if (_hintDown) { _hintDown = false; if (InHint(sx, sy)) AskHint(); return; }
            var T = _touch;
            _touch = null;
            if (T == null || Phase != "place") return;
            float x = sx - AreaX, y = sy;
            if (T.Moved && T.K != null)
            {
                _dragK = null;
                float yy = y - _g.S * 0.42f;
                HandleDrop(T.K.Value, TargetAt(x, yy));
                return;
            }
            // a tap: pick one up, put the picked one down there, or let go of it
            var sel = _selected;
            if (T.K != null && (sel == null || (_play.At[T.K.Value].IsTray && T.K != sel))) { SetSelected(T.K); Snd.Play("fs_pick"); Snd.Tap(); return; }
            if (sel != null && T.K == sel) { SetSelected(null); Snd.Play("fs_drop"); return; }
            if (sel != null)
            {
                var target = TargetAt(x, y);
                if (target != null) HandleDrop(sel.Value, target);
                else SetSelected(null);
            }
        }

        // ---- HINT (2026-12-15, the user: hint buttons in Squish Sort too; a level's first for a rewarded ad, free with Remove
        // Ads, each one after for gems: HintKit's HintOffer) ---------------------------------------------------------------
        readonly global::SquishSquad.Games.Shared.HintOffer _hints = new global::SquishSquad.Games.Shared.HintOffer();
        global::SquishSquad.Games.Shared.HintArt _hintArt;
        string _hintLook;
        bool _hintDown;
        float HintX => _sw - 12 - (_hintArt?.W ?? 120);
        float HintY => _sh - 10 - (_hintArt?.H ?? 50);
        bool InHint(float x, float y) => !_blitz && _hintArt != null && x >= HintX - 6 && x <= HintX + _hintArt.W + 6 && y >= HintY - 6 && y <= HintY + _hintArt.H + 6;

        void AskHint()
        {
            if (Phase != "place" || _paused) return;
            _hints.Press(AdsFree, () => AdHook.Ready(), back => ShowAd(back), Profile, () => Later(200, GiveHint), m => Say(m, small: true));
        }

        /// <summary>A press of HINT as a finger would (tests).</summary>
        public void TapHint() { if (_hintArt == null) return; float x = HintX + _hintArt.W / 2, y = HintY + _hintArt.H / 2; Down(x, y); Up(x, y); }

        // the hint: one that belongs inside goes home by itself, one from the tray first
        void GiveHint()
        {
            if (Phase != "place" || _paused) return;
            int best = -1;
            for (int k = 0; k < Board.Pieces.Count; k++)
            {
                if (!Board.Pieces[k].Home.HasValue || _play.Locked.Contains(k) || _play.Gone.Contains(k)) continue;
                if (best < 0 || (_play.At[k].IsTray && !_play.At[best].IsTray)) best = k;
            }
            if (best < 0) return;
            if (_dragK == best) return;
            HandleDrop(best, Place.Slot(Board.Pieces[best].Home.Value));
        }

        // ---- drawing -----------------------------------------------------------------------------------------------
        readonly List<SortLayer> _layers = new List<SortLayer>();
        public IReadOnlyList<SortLayer> Layers => _layers;
        readonly Dictionary<string, SortLayer> _byName = new Dictionary<string, SortLayer>();
        // a layer's markup, made again only when what it shows (`key`) changes
        readonly Dictionary<string, (string key, string markup)> _memo = new Dictionary<string, (string, string)>();
        void SetM(SortLayer l, string key, Func<string> make, float w, float h, float margin)
        {
            if (!_memo.TryGetValue(l.Name, out var e) || e.key != key) _memo[l.Name] = e = (key, make());
            l.Set(e.markup, w, h, margin);
        }
        int _deal;
        long _barQ = long.MinValue; double _barWq = double.NaN; string _barLabel; bool _barWarn;
        SortLayer L(string name) { if (!_byName.TryGetValue(name, out var l)) _byName[name] = l = new SortLayer(name); _layers.Add(l); return l; }

        // (2026-11-29) the curves' points (constant), made once: they were new arrays every frame
        static readonly double[] K0 = { 0, 1, 1.6 }, K1 = { 0.4, 1, 1.35 }, K2 = { 0, 0.3, 1.6 }, K3 = { 0.0, 1, 1 }, K4 = { -1.0, 0, 1 }, K5 = { -10.0, 10 }, K6 = { 0.95, 1, 1.09 }, K7 = { 1.07, 1, 0.9 }, K8 = { 0.0, 1 }, K9 = { 0.6, 1 }, K10 = { 1.0, 1, 0, 0 }, K11 = { 0.0, 0.2, 1, 2 }, K12 = { 0.0, 1, 1, 0 }, K13 = { 0.0, 1, 2 }, K14 = { 0.3, 1, 1.25 }, K15 = { -12.0, -3, 0 }, K16 = { 0, 0.35 }, K17 = { 0, 1.35 }, K18 = { 1, 1.16 }, K19 = { 0.0, -11 }, K20 = { 1, 0.7 }, K21 = { 1, 0.5 }, K22 = { 0, 0.12, 0.7, 1 };
        static double Lerp(double v, double[] input, double[] output, bool clamp = false)
        {
            if (clamp) v = Math.Max(input[0], Math.Min(input[input.Length - 1], v));
            int i = 1;
            while (i < input.Length - 1 && v > input[i]) i++;
            double i0 = input[i - 1], i1 = input[i];
            return output[i - 1] + (v - i0) / (i1 - i0) * (output[i] - output[i - 1]);
        }

        // a squash -1 … 1 as its widths and heights (Game.js: scaleX 0.84 / 1 / 1.22, scaleY 1.2 / 1 / 0.78)
        static readonly double[] SQ_IN = { -1, 0, 1 }, SQ_X = { 0.84, 1, 1.22 }, SQ_Y = { 1.2, 1, 0.78 };

        static Affine About(double w, double h, Affine m) => Affine.Translate(w / 2, h / 2) * m * Affine.Translate(-w / 2, -h / 2);

        /// <summary>Works out every layer for the clock's now (call after Ticker.Default.Tick).</summary>
        public void Update()
        {
            if (!_started || Board == null) return;
            while (_effects.Count > 0) { var fx = _effects.ToArray(); _effects.Clear(); foreach (var f in fx) f(); }
            SyncLoops();
            SyncHuh();
            _layers.Clear();
            var area = Affine.Translate(AreaX, 0);
            // the room (2026-12-12, the user: "i want each room to be a kitchen and to have a different design, the higher
            // the levels the more beautiful the kitchens will look like"): the level's kitchen (SortKitchens: the Crib's by
            // day for levels 1-10 and Blitz, a vector one of its own for each ten after); a vector one is kept on the device
            // as its pixels (App/BakedCache, OPTIMIZATION.md), drawn once after an install rather than at every level
            string room = _blitz ? "kitchen" : SortKitchens.RoomOf(_lv);
            var rl = L("room"); SetM(rl, room, () => SortKitchens.Svg(room, _sw, _sh), _sw, _sh, 0); rl.Keep = room != "kitchen";

            // ---- the HUD's left column (develop: Squish Hop's top bar and glass): the title (Blitz: CLEARED / BEST on the
            // glass), ending before the top HUD (its hearts and bar, drawn over the fridge: below)
            bool placing = Phase == "place", peeking = Phase == "peek" || Phase == "deal";
            string barLabel = Phase == "peek" ? _peekLeft.ToString() : Phase == "deal" ? " " : Levels.Clock(_left > 0 ? _left * 1000.0 : Spec.LimitMs);
            double frac = peeking ? _peekBar.GetValue() : _clk.Frac.GetValue();
            bool warn = placing && _left <= 10;
            var top = SortArt.TopLayout(_sw, _blitz);
            var hud = new SortArt.Hud { ModelName = "Level " + _lv.ToString(System.Globalization.CultureInfo.InvariantCulture), Tier = Spec.Tier, Eye = peeking, BarLabel = barLabel, Blitz = _blitz, TitleMax = top.x - 66 - 10 };
            if (_blitz)
            {
                int bestRun = (int)(Levels.Record(Profile).Blitz.Top ?? 0);
                hud.Cleared = _cleared; hud.Best = Math.Max(bestRun, _cleared); hud.BestBeaten = _cleared > bestRun && bestRun > 0;
            }
            SetM(L("left column"), $"{_deal}|{hud.Cleared}|{hud.Best}|{hud.BestBeaten}", () => SortArt.LeftColumn(hud, _sh), SortArt.LeftW + 200, _sh, 4);
            // the back button (Blitz while sorting: the pause icon): held, the whole of it, lip and top (48 x 52), shrinks to
            // 0.92 about its centre
            float backY = SortArt.BackY(_blitz);
            var backAt = Affine.Translate(10, backY) * Fx.Pressed(48, 52, _backDown ? 1 : 0);
            var bkl = L("back lip"); bkl.Set(_data.BackLipXml, 48, 48, 4); bkl.Transform = backAt * Affine.Translate(0, 4);
            var bkt = L("back top"); bkt.Set(_blitz && placing ? _data.PauseTopXml : _data.BackTopXml, 48, 52, 4); bkt.Transform = backAt;

            // ---- the HINT at the bottom right, under the tray (12 in, 10 up; not in Blitz): the ad's gold with its TV rocking,
            // then the gems' cyan (HintKit), dimmed while not sorting
            if (!_blitz)
            {
                string hl = _hints.Look + (!placing || _paused || _hints.Paying ? "-off" : "");
                if (hl != _hintLook) { _hintLook = hl; _hintArt = global::SquishSquad.Games.Shared.HintArt.Make(_hints.Look, 120, 17, hl.EndsWith("-off", StringComparison.Ordinal)); }
                var ha = _hintArt;
                var face = Affine.Translate(HintX, HintY) * Fx.Pressed(ha.W, ha.H, _hintDown ? 1 : 0);
                var hlip = L("hint lip"); SetM(hlip, hl, () => ha.Lip, ha.W, ha.RingH, 2); hlip.Transform = face * Affine.Translate(0, ha.H - ha.RingH);
                var hface = L("hint face"); SetM(hface, hl, () => ha.Face, ha.W, ha.RingH, 2); hface.Transform = face;
                if (ha.Tv != null)
                {
                    float ts = ha.TvSize;
                    var tv = L("hint tv"); SetM(tv, "tv", () => ha.Tv, ts, ts, 3);
                    tv.Transform = face * Affine.Translate(ha.TvX, ha.TvY) * About(ts, ts, Affine.Rotate(global::SquishSquad.Games.Shared.HintArt.TvTurn(_tk.Now)));
                }
            }

            // ---- the tray
            var tray = L("tray");
            SetM(tray, _deal.ToString(), () => SortArt.Tray(_tg, Board.TrayCap), _tg.Tw, _tg.Th, 4);
            tray.Transform = area * Affine.Translate(_tg.Tx, _tg.Ty);

            // ---- the container, shaking as one: translate, squash and turn about its middle, popped in
            double sq = _sq.GetValue();
            double wrapW = _g.BodyW, wrapH = _g.BodyH + _g.Feet;
            var wrapM = Affine.Translate(_tx.GetValue(), _ty.GetValue())
                * Affine.Translate(0, Lerp(sq, K4, new[] { -_g.BodyH * 0.035, 0, _g.BodyH * 0.05 }))
                * Affine.Rotate(Lerp(_rot.GetValue(), K5, K5))
                * Affine.ScaleBy(Lerp(sq, K4, K6), Lerp(sq, K4, K7));
            double pop = Lerp(_pop.GetValue(), K8, K9);
            wrapM = wrapM * Affine.ScaleBy(pop, pop);
            var wrap = area * Affine.Translate(_g.Bx, _g.By) * About(wrapW, wrapH, wrapM);
            // (develop's realistic fridge: the shelves are part of the inside, under the lamp's glow and the clutter)
            var body = L("body"); SetM(body, _deal.ToString(), () => SortArt.Body(_m, _g), _g.BodyW, _g.BodyH + _g.Feet, SortArt.BodyMargin(_g)); body.Transform = wrap;
            var inside = wrap * Affine.Translate(SortArt.InsideX, SortArt.InsideY(_g));
            float hd = _g.H + _g.Crisper;
            var ib = L("inside back"); SetM(ib, _deal.ToString(), () => SortArt.InsideBack(_m, _g), _g.W, hd, 1); ib.Transform = inside;
            var lamp = L("lamp"); SetM(lamp, _deal.ToString(), () => SortArt.Lamp(_m, _g), _g.W, hd, 1); lamp.Transform = inside; lamp.Opacity = (float)_light.GetValue();
            var cl = L("clutter");
            SetM(cl, $"{_deal}|{_foodMoved}", () => SortArt.Clutter(_m, _g, _foodMoved ? Board.FoodAfter : Board.FoodBefore, _Q, _data.Props[_theme]), _g.W, hd, 1);
            cl.Transform = inside; cl.Opacity = (float)_clutterIn.GetValue();
            // the deal's squishies inside (and the win's wave behind the shutting doors: squashed and stretched about their
            // feet); those in a door bin with their door
            if (_showInside || _winning)
                foreach (int k in _startPieces)
                {
                    if (_g.IsDoor(_inSlot[k]) || Hopping(k)) continue;
                    DrawInside(k, inside, true);
                }
            // the doors (SortLevel.Doors.cs): slabs turning about their hinges, their bins' squishies and clutter with them
            bool inPlay = !_showInside && Phase != "shake" && Phase != "close";
            PoseDoors(area, wrap, _door.GetValue());
            DrawDoors(area, inside, inPlay);
            // ---- the top HUD (2026-12-12, the user: "the timer and hearts should be at the top of the screen in the middle
            // just like in squishdoku"; Blitz: "the timer should be in the middle top of the screen"): its glass with the
            // bar's icon (the eye while you look, the clock while you sort), the hearts (none in Blitz) and the bar, centred
            // on the screen and over the fridge's top as it shakes
            var tgl = L("top glass"); SetM(tgl, "plaque", () => SortArt.TopGlass(_blitz), SortArt.TopW(_blitz), SortArt.TopH, 2);
            tgl.Transform = Affine.Translate(top.x, SortArt.TopY);
            for (int i = 0; i < (_blitz ? 0 : Levels.HEARTS); i++)
            {
                bool on = i < Levels.HEARTS - _mistakes;
                if (on != _heartOn[i])
                {
                    _heartOn[i] = on;
                    if (on) { _hearts[i].StopAnimation(); _hearts[i].SetValue(1); }
                    else Animated.Sequence(Animated.Timing(_hearts[i], Timing(1.6, 120)), Animated.Spring(_hearts[i], Spring(0, 5, 120))).Start();
                }
                // (Squishdoku's hearts: the plaque's heart over its slot, 2026-12-14)
                const float hs = Squishdoku.SdArt.HeartSize;
                float hx = top.heartsX + i * SortArt.HeartStep, hy = top.heartsY;
                var e = L("heart empty " + i); SetM(e, "", () => Squishdoku.SdArt.HeartEmpty(hs, "rgba(107,68,38,0.3)"), hs, hs, 3); e.Transform = Affine.Translate(hx, hy);
                var f = L("heart " + i); SetM(f, "", () => Squishdoku.SdArt.PlaqueHeart(hs), hs, hs, 3);
                double t = _hearts[i].GetValue();
                double sc = Lerp(t, K0, K1, true);
                f.Opacity = (float)Lerp(t, K2, K3, true);
                f.Transform = Affine.Translate(hx, hy) * About(hs, hs, Affine.ScaleBy(sc, sc));
            }
            // the TimerBar (squishdoku/Hud.js, 186 wide), its last ten seconds throbbing
            if (warn && _warnLoop == null) { _warnLoop = new KeyLoop(500, KeyLoop.PHASE, Array.ConvertAll(KeyLoop.PHASE, p => p < 0.5 ? 2 * p : 2 - 2 * p)); _warnLoop.Mount(); }
            else if (!warn && _warnLoop != null) { _warnLoop.Unmount(); _warnLoop = null; }
            double wv = _warnLoop?.Value ?? 0;
            var bar = Affine.Translate(top.barX, top.barY) * About(SortArt.BarW, Squishdoku.SdArt.BarH, Affine.ScaleBy(1 + 0.04 * wv, 1 + 0.04 * wv));
            // (2026-11-29: the bar and its label made only when their steps change, with no key text made every frame; the
            // bar a device pixel a step in Unity: SdArt.BarStep)
            var bl = L("bar"); long bq = Squishdoku.SdArt.BarStep(Math.Max(0, Math.Min(1, frac)), SortArt.BarW); double wq = Math.Round(wv * 50);
            if (bq != _barQ || wq != _barWq || bl.Markup == null) { _barQ = bq; _barWq = wq; bl.Set(Squishdoku.SdArt.Bar(bq / Squishdoku.SdArt.BarSteps(SortArt.BarW), wq / 50, SortArt.BarW), SortArt.BarW, Squishdoku.SdArt.BarH, 2); }
            bl.Transform = bar;
            var bt = L("bar label");
            if (barLabel != _barLabel || warn != _barWarn || bt.Markup == null) { _barLabel = barLabel; _barWarn = warn; bt.Set(Squishdoku.SdArt.BarText(barLabel, warn, SortArt.BarW), SortArt.BarW, Squishdoku.SdArt.BarH, 2); }
            bt.Transform = bar;
            // the spot under a dragged squishy (a door bin's is lit on its door)
            var hov = L("hover"); SetM(hov, _g.S.ToString(), () => SortArt.Hover(_g.S), _g.S, _g.S, 2);
            hov.Transform = area * Affine.Translate(_hoverX.GetValue(), _hoverY.GetValue()); hov.Opacity = _g.IsDoor(_hoverSpot) ? 0 : (float)_hoverO.GetValue();
            // the squishies in play, from the tumble on (hidden behind the shut doors before); the held one on top; those at
            // rest in a door bin are drawn there (only their marks here)
            if (inPlay)
            {
                var order = new List<int>();
                for (int k = 0; k < Board.Pieces.Count; k++) if (!(k == _dragK || k == _selected)) order.Add(k);
                for (int k = 0; k < Board.Pieces.Count; k++) if (k == _dragK || k == _selected) order.Add(k);
                if (_rigLive)
                {
                    // the rigs draw them: the chosen one's ring under the rig page, the page, then the ? and ✓ marks
                    foreach (var k in order) if (_selected == k && !_winning) DrawPiece(k, area, "under");
                    L("rigs").RigsHere = true;
                    if (!_winning) foreach (var k in order) if (MixedAt(k) || _play.Locked.Contains(k)) DrawPiece(k, area, "over");
                }
                // (at the win, only the impostors: the rest wave inside, under the doors)
                else foreach (var k in order)
                    {
                        if (_winning && Board.Pieces[k].Home != null) continue;
                        if (_binStill[k]) { if (!_winning && (MixedAt(k) || _play.Locked.Contains(k))) DrawPiece(k, area, "over"); continue; }
                        DrawPiece(k, area);
                    }
            }
            // (the rig page is over the play area whether or not it plays this deal: hidden squishies draw nothing)
            if (!inPlay || !_rigLive) L("rigs").RigsHere = true;
            if (_bannerOn)
            {
                double t = _bannerT.GetValue();
                var bn = L("banner"); bn.Set(_bannerMarkup, AreaW, _bannerH, 12);
                bn.Opacity = (float)Lerp(t, K11, K12);
                double bs = Lerp(t, K13, K14), br = Lerp(t, K13, K15);
                // (under the top HUD since 2026-12-12: SortArt.TopBand)
                bn.Transform = area * Affine.Translate(0, Math.Max(SortArt.TopBand, _g.By - 34)) * About(AreaW, _bannerH, Affine.ScaleBy(bs, bs) * Affine.Rotate(br));
            }
            DrawFx(area);
            if (_blitz) DrawCountdown();
            RefreshSave();
            foreach (var c in _cards) c.Update();
            _cards.RemoveAll(c => !c.Shown);
            foreach (var c in _bcards) c.Update();
            _bcards.RemoveAll(c => !c.Shown);
        }

        // ---- the effects (squishdoku/fx.js FxLayer over the game: the dust, sparks, poofs, angry puffs and confetti) -----
        readonly List<(int id, Burst b)> _fx = new List<(int, Burst)>();
        int _fxId;
        void Spray(string kind, double x, double y, double scale = 1)
        {
            var b = new Burst(kind, x, y, scale);
            _fx.Add((_fxId++, b));
            b.Start();
        }
        void DrawFx(Affine area)
        {
            for (int i = _fx.Count - 1; i >= 0; i--)
            {
                var (id, b) = _fx[i];
                if (b.Done) { for (int j = 0; j < b.Layers.Count; j++) _byName.Remove($"fx {id} {j}"); _fx.RemoveAt(i); continue; }
                b.Place(area, 1);
                for (int j = 0; j < b.Layers.Count; j++)
                {
                    var c = b.Layers[j];
                    var l = L($"fx {id} {j}");
                    l.Set(c.Markup, c.W, c.H, c.Margin);
                    l.Transform = c.Transform; l.Opacity = c.Opacity; l.Visible = c.Visible;
                }
            }
        }
        (float x, float y) CenterOf(int k) => ((float)_anims[k].X.GetValue() + _P / 2, (float)_anims[k].Y.GetValue() + _P / 2);

        bool MixedAt(int k) => Phase == "place" && !_play.Gone.Contains(k) && _play.At[k].IsSlot && !_play.Locked.Contains(k);

        // one of the deal's squishies inside (its still, popped in, hopping in a swap, waving at the win), placed by `at`
        // (the inside's box; a door bin's moving with its door)
        void DrawInside(int k, Affine at, bool show)
        {
            var I = _ins[k];
            var p = L(_insideName[k]);
            p.SetPicture(Board.Pieces[k].Uri, _P, _P);
            double s = I.S.GetValue() * I.D.GetValue(), q = I.Sq.GetValue();
            var feet = Affine.Translate(0, _P / 2) * Affine.ScaleBy(Lerp(q, SQ_IN, SQ_X), Lerp(q, SQ_IN, SQ_Y)) * Affine.Translate(0, -_P / 2);
            p.Transform = at * Affine.Translate(I.X.GetValue(), I.Y.GetValue() + I.Hop.GetValue()) * About(_P, _P, Affine.ScaleBy(s, s) * feet);
            p.Visible = p.Picture != null && show;
        }

        // a squishy's still and its marks (Game.js Piece): `part` "all" the still with everything; with the rigs drawing
        // it, "under" only its chosen ring and "over" only its ? and ✓; "bin" its still at rest in a door bin (behind the
        // lip: no shadow, no marks), moved with the door by `ride`, hidden unless `show`
        void DrawPiece(int k, Affine area, string part = "all", Affine? ride = null, bool show = true)
        {
            var A = _anims[k];
            var pc = Board.Pieces[k];
            bool still = part == "all" || part == "bin";
            bool mixed = MixedAt(k);
            bool selected = _selected == k, locked = _play.Locked.Contains(k);
            double lift = A.Lift.GetValue() + Lerp(A.Pulse.Value, K8, K16);
            double rot = A.Wob.Value * 9 + A.Wig.Value * 7 + A.Sway.Value * 3 + A.Tilt.GetValue();
            double s = A.S.GetValue() * Lerp(lift, K17, K18);
            double q = A.Sq.GetValue();
            // squashed, stretched and tilted about its feet, then spun about its middle (Game.js Piece)
            var feet = Affine.Translate(0, _P / 2) * Affine.Rotate(rot) * Affine.ScaleBy(Lerp(q, SQ_IN, SQ_X), Lerp(q, SQ_IN, SQ_Y)) * Affine.Translate(0, -_P / 2) * Affine.Rotate(A.Spin.GetValue());
            var m = area * Affine.Translate(A.X.GetValue() + A.Shake.GetValue(), A.Y.GetValue() + A.Hop.GetValue() + Lerp(lift, K17, K19))
                    * About(_P, _P, Affine.ScaleBy(s, s) * feet);
            if (ride.HasValue) m = ride.Value * m;
            float op = (float)A.O.GetValue();
            if (part == "bin")
            {
                var bi = L(_binStillName[k]); bi.SetPicture(pc.Uri, _P, _P); bi.Transform = m; bi.Opacity = op; bi.Visible = pc.Uri != null && show;
                double sb = A.Sweat.GetValue();
                if (sb > 0 && sb < 1 && show)
                {
                    float d = _P * 0.16f;
                    var dr = L("sweat " + k); SetM(dr, _P.ToString(), () => SortArt.SweatDrop(d), d, d, 2);
                    dr.Transform = m * Affine.Translate(_P - _P * 0.1f - d, _P * 0.06f + sb * _P * 0.3) * About(d, d, Affine.Rotate(45));
                    dr.Opacity = op * (float)Lerp(sb, K22, K12);
                }
                return;
            }
            if (!still)
            {
                if (selected && part != "over") { var r0 = L("selected " + k); SetM(r0, _P.ToString(), () => SortArt.SelRing(_P), _P, _P, 2); r0.Transform = m; r0.Opacity = op; }
                if (part != "under") Marks(k, m, op, mixed, locked);
                return;
            }
            // a soft floor shadow, smaller while lifted
            float sw = _P * 0.74f, sh = _P * 0.14f;
            var sd = L("shadow " + k); SetM(sd, _P.ToString(), () => SortArt.PieceShadow(sw, sh), sw, sh, 1);
            sd.Transform = m * Affine.Translate((_P - sw) / 2, _P - sh) * About(sw, sh, Affine.ScaleBy(Lerp(lift, K17, K20), 1));
            sd.Opacity = op * (float)Lerp(lift, K17, K21);
            if (selected) { var r = L("selected " + k); SetM(r, _P.ToString(), () => SortArt.SelRing(_P), _P, _P, 2); r.Transform = m; r.Opacity = op; }
            var img = L("squishy " + k); img.SetPicture(pc.Uri, _P, _P); img.Transform = m; img.Opacity = op; img.Visible = pc.Uri != null;
            // a sweat drop running down the side of its head (a square round but for one corner, turned so that corner
            // points up)
            double sw8 = A.Sweat.GetValue();
            if (sw8 > 0 && sw8 < 1)
            {
                float d = _P * 0.16f;
                var dr = L("sweat " + k); SetM(dr, _P.ToString(), () => SortArt.SweatDrop(d), d, d, 2);
                dr.Transform = m * Affine.Translate(_P - _P * 0.1f - d, _P * 0.06f + sw8 * _P * 0.3) * About(d, d, Affine.Rotate(45));
                dr.Opacity = op * (float)Lerp(sw8, K22, K12);
            }
            Marks(k, m, op, mixed, locked);
        }

        // its ? (mixed up) and ✓ (home)
        void Marks(int k, Affine m, float op, bool mixed, bool locked)
        {
            // (at rest in a door bin, its lip hides its feet: the ? a little higher, the ✓ down on the lip, its face clear)
            float up = 0;
            if (k < _binStill.Length && _binStill[k] && _play.At.TryGetValue(k, out var at) && at.IsSlot && _g.IsDoor(at.I)) { var d = _g.Door(at.I); up = (d.Floor - d.LipTop) * d.K / Math.Max(0.05f, d.Scale); }
            if (mixed) { var h = L("huh " + k); SetM(h, "", SortArt.Huh, 22, 22, 2); h.Transform = m * Affine.Translate(_P + 2 - 22, -4 - up); h.Opacity = op; }
            if (locked)
            {
                double t = _anims[k].Tick.GetValue();
                var tk = L("tick " + k); SetM(tk, "", SortArt.Tick, 20, 20, 2);
                tk.Transform = m * Affine.Translate(_P - 2 - 20, _P - 2 - 20 + up * 0.9f) * About(20, 20, Affine.ScaleBy(t, t));
                tk.Opacity = op * (float)Math.Max(0, Math.Min(1, t));
            }
        }

        // the pieces' loops, on and off as the app's components mount them (after the state that turns them on)
        void SyncLoops()
        {
            bool inPlay = !_showInside && Phase != "shake" && Phase != "close";
            for (int k = 0; k < _anims.Length; k++)
            {
                var A = _anims[k];
                // (the stills' own loops: also those at rest in a door bin while the rigs play the rest)
                bool own = !_rigLive || (k < _binStill.Length && _binStill[k]);
                bool mixed = inPlay && own && Phase == "place" && !_play.Gone.Contains(k) && _play.At[k].IsSlot && !_play.Locked.Contains(k);
                bool sel = inPlay && _selected == k && !(_rigLive && _winning);
                if (mixed != A.WobOn) { A.WobOn = mixed; if (mixed) A.Wob.Mount(); else A.Wob.Unmount(); }
                if (sel != A.PulseOn) { A.PulseOn = sel; if (sel) A.Pulse.Mount(); else A.Pulse.Unmount(); }
                // develop: a wiggle while held (picked or dragged), a slow sad sway once lost
                bool held = inPlay && !_rigLive && (_selected == k || _dragK == k), sad = inPlay && own && _sad && !_play.Gone.Contains(k);
                if (held != A.WigOn) { A.WigOn = held; if (held) A.Wig.Mount(); else A.Wig.Unmount(); }
                if (sad != A.SwayOn) { A.SwayOn = sad; if (sad) A.Sway.Mount(); else A.Sway.Unmount(); }
            }
        }

        // ---- for tests and CI screenshots -----------------------------------------------------------------------------
        public ContainerGeo Geo => _g;
        public TrayGeo TrayGeo => _tg;
        public float PieceSize => _P;
        public int Mistakes => _mistakes;
        public PlayState Play => _play;
    }
}
