// Squishdoku's whole screen (src/screens/SquishdokuScreen.js) in landscape: the hub, the level map, a Regular level or a
// Blitz run, each sliding in over the last (src/components/ViewSwitch.js: the new view springs in from 60 dp right,
// friction 8, tension 70, fading in over the first 40%; it shows its placeholders (Skeleton.js ViewBones, a white shine
// sweeping across them) until it's built two frames later, then fades in over them in 160 ms). The wood page behind the
// hub, the menu's world behind the map (fading in with its slide); the top bar over both (the back orb; on the map every
// game's bar, MapHeader: SQUISHDOKU and "n / 600 levels" on a plaque, the star pill); the map kept, asleep, under a
// level, so leaving the level is instant; HOW TO PLAY over everything (on the first visit too).
// (2026-12-12, the user: the stars "to be a required field in order to progress to the next room with the next levels")
// Each chapter's room opens with the stars Games/Shared/StarGate asks: the map holds its first level (LevelMap.SetGates),
// a level's NEXT asks GateMessage, a held level never starts; the map bar's star pill counts them (have/need while a
// gate is ahead).
//   hub   → Regular → map → a level → (MAP / QUIT) map   ·  hub → Blitz → (QUIT) hub  ·  back: rules → map → hub → out
// No UnityEngine here: SquishdokuScreen shows the layers and feeds the touches; tools/unity/squishdoku-test runs it as is.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Audio;
using SquishSquad.Games.Shared;
using SquishSquad.Ui;
using SquishSquad.Ui.Blitz;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Squishdoku
{
    public sealed class SdScreen
    {
        /// <summary>The stars each level asks before it, if it opens a chapter's room (StarGate.ByRooms over the chapters'
        /// rooms, as the map's roomOf).</summary>
        public static readonly Func<int, int> Gate = StarGate.ByRooms(i => Levels.RoomOfChapter(Levels.ChapterOf(i + 1)), Levels.LevelCount);

        /// <summary>The stars the player has: every level's best, summed.</summary>
        public static int StarsOf(SdkRecord rec)
        {
            int n = 0;
            if (rec.Best != null) foreach (var v in rec.Best.Values) n += (int)Js.OrNumber(v, 0);
            return n;
        }

        /// <summary>The words for level lv held at its gate, or null when it may be played.</summary>
        public static string GateMessage(int lv)
        {
            var rec = Levels.Record(SdLevel.Profile);
            int have = StarsOf(rec);
            return StarGate.Holds(lv, (int)rec.Lv, have, Gate) ? StarGate.Message(Gate(lv), have) : null;
        }

        /// <summary>The stars the next gate ahead asks (the player's own level's if it's held there, else the next room's
        /// after it; 0: none left).</summary>
        static int NextNeed(SdkRecord rec, int have)
        {
            int cur = Math.Max(1, (int)rec.Lv);
            for (int lv = cur; lv <= Levels.LevelCount; lv++) { int g = Gate(lv); if (g > 0 && (lv > cur || g > have)) return g; }
            return 0;
        }

        /// <summary>Leaving Squishdoku (the top bar's back on the hub, Android's back there).</summary>
        public Action OnExit;
        /// <summary>The month, for the map's world (royal/WorldBg.js seasonNow).</summary>
        public static Func<DateTime> Today = () => DateTime.Now;
        /// <summary>Blitz's: Remove Ads, the ad, whether the record and pay are saved (the app's uid).</summary>
        public bool AdsFree, Save = true;
        public Func<bool> AdReady = () => AdHook.Ready();
        public Action<Action> ShowAd = back => AdHook.Show(back);
        /// <summary>A Blitz board's puzzle (tests hand in the app's); null: the engine's.</summary>
        public Func<int, int, Puzzle> PuzzleSource;
        /// <summary>(2026-11-29) The device pixels per dp the screen is shown at (the Unity host's; 0: the tests, drawn as one
        /// picture): a layer drawn into its own texture is opaque to its edges when its size is on whole pixels.</summary>
        public static float PxPerDp;
        /// <summary>HEAD START flipped (saved by the host: the profile's sdk.head).</summary>
        public Action<bool> OnHeadChanged;

        readonly float W, H;
        readonly Ticker _tk;
        readonly SdCreature[] _cast;
        readonly SdCreature _buddy;
        readonly Func<string, string> _xml;
        readonly Func<SdCreature, string> _headOf;
        bool _head;

        public SdScreen(float screenW, float screenH, SdCreature[] cast, SdCreature buddy, Func<string, string> xml, Func<SdCreature, string> headOf, Ticker tk)
        {
            W = screenW; H = screenH; _cast = cast; _buddy = buddy; _xml = xml; _headOf = headOf; _tk = tk;
            Ticker.Default = tk;
            var rec = Levels.Record(SdLevel.Profile);
            _head = rec.Head;
            _wood = new SdLayer("wood").SetPicture("Squishdoku/wood-bg", 0, 0);
            _world = new SdLayer("world");
            _orb = new SdLayer("back").Set(xml("orb-back"), 40, 40, 8);
            _title = new SdLayer("levels title");
            _pill = new SdLayer("lv pill");
            _bonesL = new SdLayer("bones");
            _hub = MakeHub();
            _built = "hub";
            _ready = true;
            _hub.Mount();
            Snd.Budget(30);
            // first visit: the rules
            if (rec.Plays == 0) _tk.SetTimeout(() => SetRules(true), 700);
        }

        // React: what a state change starts runs once rendered
        bool _input;
        void Effect(Action a) { if (_input) a(); else _tk.RequestAnimationFrame(a); }
        void AsInput(Action a) { bool was = _input; _input = true; try { a(); } finally { _input = was; } }

        // ---- the view switch ---------------------------------------------------------------------------------------------
        public string View { get; private set; } = "hub";   // hub | map | play | blitz
        readonly AnimatedValue _slide = new AnimatedValue(1);
        CompositeAnimation _slideA;
        string _built;            // the view whose content is up
        bool _ready;              // the view's content built (else its placeholders)
        readonly AnimatedValue _reveal = new AnimatedValue(1);
        bool _bonesUp;
        string _bonesKind;
        int _goGen;
        // royal/WorldBg.js useRoomUnder (2026-11-20, the user: flickering): the map's room stays up, at full opacity, under
        // a level that has just started until 900 ms after the level is built, then goes (the level covers it)
        bool _roomUnder;
        int _underTimer = -1;

        SdHub _hub;
        // the level map: the games' own (Games/Shared/LevelMap, as Squish Hop's since 2026-11-26, the user): every level
        // in one long row through the chapters' rooms, a banner (the room's card, CHAPTER n · ROOM) opening each chapter
        LevelMap _map;
        readonly LayerFrame _mapFrame = new LayerFrame();
        readonly Dictionary<ScreenLayer, SdLayer> _mapLayers = new Dictionary<ScreenLayer, SdLayer>();
        bool _mapKept;
        SdLevel _level;
        SdBlitz _blitz;
        int _playLv = 1;
        int? _justUnlocked;

        public SdHub Hub => _hub;
        public LevelMap Map => _map;
        public SdLevel Level => _level;
        public SdBlitz Blitz => _blitz;
        /// <summary>The board on screen now, a level's or a run's (the host decodes its stills ahead), or null.</summary>
        public SdBoard Board => _level?.BoardView ?? _blitz?.Board;
        /// <summary>The view's content is built (its placeholders gone or going).</summary>
        public bool Ready => _ready;

        static readonly Interpolator SlideOp = Fx.Lerp(new[] { 0, 0.4, 1 }, new[] { 0.0, 1, 1 });
        static readonly Interpolator SlideX = Fx.Lerp(new[] { 0.0, 1 }, new[] { 60.0, 0 });

        void Go(string next)
        {
            _slide.SetValue(0);
            _slideA?.Stop();
            _slideA = Animated.Spring(_slide, Fx.Spring(1, 8, 70));
            _slideA.Start();
            string was = View;
            View = next;
            _mapBar = null;
            _tk.ClearTimeout(_underTimer);
            _roomUnder = next == "play";
            // what goes: the hub and a level or a run (their ViewSlot is keyed by the view); the map unless a level is
            // opened from it (KeptView)
            if (was == "hub") { _hub?.Unmount(); _hub = null; }
            if (was == "play") { _level = null; }
            if (was == "blitz") { _blitz = null; }
            if (was == "map" && next != "play") { _map?.Unmount(); _map = null; _mapKept = false; }
            if (was == "map" && next == "play") _mapKept = _map != null;
            if (next != "play" && next != "map") { _map?.Unmount(); _map = null; _mapKept = false; }
            // back to the kept map: it's up at once
            if (next == "map" && _mapKept && _map != null)
            {
                _ready = true; _waiting = false; _built = "map"; _bonesUp = false; _reveal.SetValue(1);
                RefreshMap(Levels.Record(SdLevel.Profile));
                return;
            }
            _ready = false;
            _waiting = false;
            _built = null;
            _bonesUp = true;
            _bonesKind = next == "map" ? "map" : next == "hub" ? "hub" : "game";
            _reveal.SetValue(0);
            BonesMount();
            int gen = ++_goGen;
            Effect(() => _tk.RequestAnimationFrame(() => _tk.RequestAnimationFrame(() => { if (gen == _goGen) BuildView(); })));
        }

        void BuildView()
        {
            var rec = Levels.Record(SdLevel.Profile);
            switch (View)
            {
                case "hub": _hub = MakeHub(); _hub.Mount(); break;
                case "map":
                    _map = NewMap(rec);
                    _map.Mount();
                    NodePops();
                    break;
                case "play":
                    if (ViewReady != null)
                    {
                        long pm = SquishSquad.App.PerfLog.Mark();
                        _making = new SdLevel(W, H, _playLv, _head, _cast, _buddy, _xml, _tk, later: true) { GateMessage = GateMessage, AdsFree = AdsFree, AdReady = AdReady, ShowAd = ShowAd };
                        SquishSquad.App.PerfLog.Add("Squishdoku: level made", pm);
                        int gen = _goGen;
                        _tk.RequestAnimationFrame(() =>
                        {
                            if (gen != _goGen || _making == null) return;
                            _level = _making; _making = null;
                            long pb = SquishSquad.App.PerfLog.Mark();
                            _level.Begin();
                            SquishSquad.App.PerfLog.Add("Squishdoku: level begun", pb);
                            long pd = SquishSquad.App.PerfLog.Mark();
                            LevelMade();
                            Made();
                            SquishSquad.App.PerfLog.Add("Squishdoku: level shown", pd);
                        });
                        return;
                    }
                    _level = new SdLevel(W, H, _playLv, _head, _cast, _buddy, _xml, _tk) { GateMessage = GateMessage, AdsFree = AdsFree, AdReady = AdReady, ShowAd = ShowAd };
                    LevelMade();
                    break;
                case "blitz":
                    _blitz = new SdBlitz(W, H, _cast, _buddy, _xml, _tk) { AdsFree = AdsFree, AdReady = AdReady, ShowAd = ShowAd, Save = Save };
                    if (PuzzleSource != null) _blitz.PuzzleSource = PuzzleSource;
                    _blitz.OnExit = () => AsInput(() => { Snd.Play("sd_boardOut"); Go("hub"); });
                    break;
            }
            Made();
        }
        SdLevel _making;
        void LevelMade()
        {
            _level.OnExit = unlocked => AsInput(() => LeaveLevel(unlocked));
            Effect(() => _underTimer = _tk.SetTimeout(() => _roomUnder = false, 900));
        }
        void Made()
        {
            _built = View;
            _ready = true;
            // the content fades in over its placeholders (2026-11-30: once its pictures are drawn, a few a frame: ViewReady)
            Staged?.Invoke();
            _waiting = true;
            RevealWhenReady();
        }
        /// <summary>(The screen's host) a view is built: its pictures are drawn from here on; whether they are all drawn (null:
        /// at once).</summary>
        public Action Staged;
        public Func<bool> ViewReady;
        bool _waiting;
        void RevealWhenReady()
        {
            if (!_waiting || (ViewReady != null && !ViewReady())) return;
            _waiting = false;
            Animated.Timing(_reveal, Fx.Timing(1, 160, Easing.Out(Easing.Quad))).Start(r => { if (r.Finished) { _bonesUp = false; BonesUnmount(); } });
        }

        SdHub MakeHub() => new SdHub(W, H, _xml, _head)
        {
            OnRegular = () => Go("map"),
            OnBlitz = () => Go("blitz"),
            OnRules = () => SetRules(true),
            OnToggleHead = () => { _head = !_head; _hub?.SetHead(_head); OnHeadChanged?.Invoke(_head); },
        };

        void StartLevel(int lv)
        {
            // (a level held at its room's gate never starts: the map's tap, a deep link, the hub)
            var msg = GateMessage(lv);
            if (msg != null) { OpenGate(msg); return; }
            _playLv = lv; _justUnlocked = null; Go("play");
        }

        // ---- the star gate's card over the map (a held level tapped) --------------------------------------------------------
        ICardView _gate;
        public bool GateOpen => _gate != null && _gate.Visible;
        void OpenGate(string msg)
        {
            if (GateOpen) return;
            Snd.Play("sd_wrong");
            var c = _gate = SdCards.GateCard(W, H, msg, null, () => AsInput(() => _gate?.Hide()));
            Effect(() => c.Show());
        }

        /// <summary>The level map's walker: the player's selected character's key (null: a head beside the current level).</summary>
        public string Walker;

        // ---- the level map (Hop's) ------------------------------------------------------------------------------------------
        // under the map's top bar (every game's: MapHeader), laid out once each time the map comes up (the record changes in a
        // level only)
        MapHeader _mapBar;
        // (2026-12-12) the pill's stars have a meaning: have/need of the next room's gate while one is ahead
        MapHeader MapBar(SdkRecord rec)
        {
            if (_mapBar != null) return _mapBar;
            int have = StarsOf(rec), need = NextNeed(rec, have);
            string stars = need > 0 ? $"{have}/{need}" : have.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return _mapBar = new MapHeader(W, "SQUISHDOKU", $"{Levels.DoneOf(rec)} / {Levels.LevelCount} levels", stars);
        }
        float MapTop => _mapBar?.H ?? SdHub.Top;
        // the nodes popping in as the map opens (Squishdoku's own sound)
        static void NodePops() { for (int k = 0; k < 6; k++) Snd.Play("sd_nodePop", delay: 120 + k * 70, rate: 0.9 + k * 0.07); }
        LevelMap NewMap(SdkRecord rec)
        {
            var list = new List<MapLevel>();
            for (int i = 0; i < Levels.LevelCount; i++) list.Add(new MapLevel(Levels.ChapterOf(i + 1) - 1, Levels.LevelList[i].Tier));
            MapBar(rec);
            var heads = new List<string>();
            foreach (var c in _cast) if (c?.Picture != null) heads.Add(c.Picture);
            // the rooms behind the map, the row on their floor (as Hop's: ROW_ON_FLOOR)
            var map = new LevelMap(list, W, MapTop, H - MapTop, heads, MapBanner, MapRoomCard, roomOf: i => Levels.RoomOfChapter(Levels.ChapterOf(i + 1)), rowAt: 0.75f)
            {
                OnPlay = lv => AsInput(() => StartLevel(lv)),
                OnGated = (lv, need, have) => AsInput(() => OpenGate(StarGate.Message(need, have))),
            };
            // (2026-12-08) the player's selected character stands on the current level, as on every game's map
            if (Walker != null) { map.Walker = Walker; map.WalkerAr = SquishSquad.Ui.Cards.TrioItem.ArOf(Walker); }
            RefreshMap(rec, map);
            return map;
        }
        void RefreshMap(SdkRecord rec, LevelMap map = null)
        {
            map ??= _map;
            map?.SetRecord((int)rec.Lv, lv => (int)Js.OrNumber(rec.Best.TryGetValue(Js.IntKey(lv), out var b) ? b : null, 0));
            map?.SetGates(Gate, StarsOf(rec));
        }
        // a chapter's banner: CHAPTER n · ROOM (`i`: its first level, from 0)
        static string MapBanner(int i)
        {
            int c = Levels.ChapterOf(i + 1);
            return $"CHAPTER {c} · {Rooms.Of(Levels.RoomOfChapter(c)).Name.ToUpperInvariant()}";
        }
        static readonly Dictionary<string, MapIcon> RoomCards = new Dictionary<string, MapIcon>();
        // the room's card over its banner (hop/Room.js RoomCard, exported: Resources/Maps/room-<room>), as Hop's
        static MapIcon MapRoomCard(int i)
        {
            string room = Levels.RoomOfChapter(Levels.ChapterOf(i + 1));
            if (HubsData.Current == null || HubsData.LoadXml == null) return null;
            if (!RoomCards.TryGetValue(room, out var ic))
            {
                try
                {
                    var (w, h) = HubsData.Current.Size("room-" + room);
                    var xml = HubsData.LoadXml("Maps/room-" + room);
                    ic = xml != null ? new MapIcon(room, xml, w, h) : null;
                }
                catch (Exception) { ic = null; }   // (no card: the banner alone)
                RoomCards[room] = ic;
            }
            return ic;
        }
        // the map's layers (LevelMap draws into a LayerFrame) as the screen's own
        void MapLayers(List<SdLayer> o, Action<LayerFrame> draw)
        {
            _mapFrame.Begin();
            draw(_mapFrame);
            foreach (var sl in _mapFrame.List)
            {
                if (!_mapLayers.TryGetValue(sl, out var l)) _mapLayers[sl] = l = new SdLayer(sl.Name);
                if (sl.Picture != null) l.SetPicture(sl.Picture, sl.W, sl.H); else l.Set(sl.Markup, sl.W, sl.H, sl.Margin);
                l.Transform = sl.Transform; l.Opacity = sl.Opacity; l.Visible = sl.Visible; l.Creature = sl.Creature;
                o.Add(l);
            }
        }
        void LeaveLevel(int? unlocked) { _justUnlocked = unlocked; Snd.Play("sd_boardOut"); Go("map"); }

        // ---- HOW TO PLAY ---------------------------------------------------------------------------------------------------
        Card _rules;
        public bool RulesOpen => _rules != null && _rules.Visible;
        /// <summary>HOW TO PLAY's buttons while it's up (tests).</summary>
        public IEnumerable<CardButton> RulesButtons() => _rules != null && _rules.Visible ? _rules.Buttons : new CardButton[0];
        void SetRules(bool on)
        {
            if (on)
            {
                if (RulesOpen) return;
                // (pages of pictures, the user 2026-12-05: was SdRules' text)
                _rules = HowToCard.Build(W, H, SdHowTo.Pages(), () => SetRules(false));
                var c = _rules;
                Effect(() => c.Show());
            }
            else _rules?.Hide();
        }

        /// <summary>Android's back: the rules close, the map goes back to the hub, the hub leaves; a level or a run handle
        /// their own.</summary>
        public void Back() => AsInput(() =>
        {
            if (View == "play") { _level?.Back(); return; }
            if (View == "blitz") { _blitz?.Back(); return; }
            if (RulesOpen) SetRules(false);
            else if (GateOpen) _gate.Hide();
            else if (View == "map") Go("hub");
            else { Snd.Budget(0); OnExit?.Invoke(); }
            Snd.Play("sd_boardOut");
        });

        // ---- placeholders (Skeleton.js ViewBones, tone "wood") ---------------------------------------------------------------
        // the one shine every bone shares: 1.4 s a pass, across in the first 70% (ease in-out quad), resting off to the right
        CompositeAnimation _sweepA;
        readonly AnimatedValue _sweep = new AnimatedValue(0);
        void BonesMount() { if (_sweepA != null) return; _sweepA = Animated.Loop(Animated.Timing(_sweep, Fx.Timing(1, 1400, Easing.Linear))); _sweepA.Start(); }
        void BonesUnmount() { _sweepA?.Stop(); _sweepA = null; _sweep.SetValue(0); }

        static readonly double[] SWEEP_AT = { 0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 1 };

        // develop's ViewBones (wood, sideways: Games/Shared/ViewSwitch Bones.Layout) in the view's slot under `top`
        List<(float x, float y, float w, float h, float r)> Bones(string kind, float top, float h)
        {
            var o = new List<(float, float, float, float, float)>();
            foreach (var b in SquishSquad.Games.Shared.Bones.Layout(kind, W, h - top)) o.Add((b.X, top + b.Y, b.W, b.H, b.R));
            return o;
        }

        (string key, List<SquishSquad.Games.Shared.Bones.Box> boxes, string svg) _bonesBoxes;
        readonly List<SquishSquad.Games.Shared.Bones.Shine> _shines = new List<SquishSquad.Games.Shared.Bones.Shine>();
        readonly List<SdLayer> _shineL = new List<SdLayer>();
        // the band's x in a bone now
        double SweepX()
        {
            double p = _sweep.GetValue();
            // (the sweep's keyframes: 0 → 0.7 eased across, then resting)
            double k = Math.Min(1, p / 0.7), e = k < 0.5 ? 2 * k * k : 1 - Math.Pow(-2 * k + 2, 2) / 2;
            return Math.Round((-90 + (W + 90) * e) * 4) / 4;
        }
        string BonesSvg(string kind, float top)
        {
            double at = SweepX();
            var s = new UiSvg(W, H);
            foreach (var b in Bones(kind, top, H))
            {
                if (b.y > H) continue;
                // (tone 'wood': a soft brown on the warm page, its shine dimmed to a fifth)
                s.Box(b.x, b.y, b.w, b.h, new BoxStyle { Background = "rgba(107,68,38,0.22)", Radius = b.r });
                var clip = s.NewId("bn");
                s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(b.x, b.y, b.w, b.h, new[] { b.r, b.r, b.r, b.r })}\"/></clipPath>");
                s.Open($"clip-path=\"url(#{clip})\"");
                // the band: 90 wide, 10 over the bone's top and bottom, skewed -14° about its centre
                double bh = b.h + 20, cx = b.x + at + 45, cy = b.y - 10 + bh / 2;
                s.Open($"transform=\"translate({UiSvg.F(cx)} {UiSvg.F(cy)}) skewX(-14) translate({UiSvg.F(-cx)} {UiSvg.F(-cy)})\"");
                s.Box((float)(b.x + at), b.y - 10, 90, (float)bh, new BoxStyle { Gradient = new[] { "rgba(255,255,255,0)", "rgba(255,255,255,0.75)", "rgba(255,255,255,0)" }, GradientAngle = 90, Opacity = 0.2f });
                s.Close();
                s.Close();
            }
            return s.Markup;
        }

        // ---- the top bar (hub and map) ------------------------------------------------------------------------------------
        readonly SdLayer _wood, _world, _orb, _title, _pill, _bonesL;
        string _titleKey, _pillKey;
        bool _orbDown;

        void Cover(SdLayer l, string picture, double iw, double ih)
        {
            double k = Math.Max(W / iw, H / ih);
            float w = (float)(iw * k), h = (float)(ih * k);
            l.SetPicture(picture, w, h);
            l.Transform = Affine.Translate((W - w) / 2, (H - h) / 2);
        }

        static string Season(DateTime d)
        {
            int mo = d.Month - 1;
            return mo == 11 || mo <= 1 ? "snowy" : mo >= 4 && mo <= 8 ? "sunny" : "rainy";
        }

        // ---- every frame ---------------------------------------------------------------------------------------------------
        readonly List<SdLayer> _frame = new List<SdLayer>();
        readonly Dictionary<SdLayer, SdLayer> _proxies = new Dictionary<SdLayer, SdLayer>();
        readonly Dictionary<CardLayer, SdLayer> _mirrors = new Dictionary<CardLayer, SdLayer>();

        SdLayer Proxy(SdLayer src, Affine view, float op)
        {
            if (!_proxies.TryGetValue(src, out var p)) _proxies[src] = p = new SdLayer(src.Name);
            if (src.Picture != null) p.SetPicture(src.Picture, src.W, src.H);
            else if (src.Solid != null) p.SetSolid(src.Solid, src.Markup, src.W, src.H);
            else p.Set(src.Markup, src.W, src.H, src.Margin);
            p.Transform = view * src.Transform;
            p.Opacity = src.Opacity * op;
            p.Visible = src.Visible;
            p.Creature = src.Creature;
            return p;
        }

        bool Covers(SdLayer l)
        {
            var m = l.Transform;
            return l.Name == "room" && l.Markup != null && l.Picture == null && l.Creature == null && l.Visible && l.Opacity >= 1 && l.Margin == 0
                && m.A == 1 && m.B == 0 && m.C == 0 && m.D == 1 && m.E == 0 && m.F == 0 && l.W >= W && l.H >= H && WholePx(l.W) && WholePx(l.H);
        }

        static bool WholePx(float dp)
        {
            if (PxPerDp <= 0) return true;
            float px = dp * PxPerDp;
            return Math.Ceiling(px) - px < 0.01f;
        }

        /// <summary>Everything on screen now, bottom first (call after the Ticker's tick).</summary>
        public List<SdLayer> Layers()
        {
            var o = _frame;
            o.Clear();
            var rec = Levels.Record(SdLevel.Profile);
            double sl = _slide.GetValue();
            float viewOp = (float)SlideOp.Evaluate(sl);
            var view = Affine.Translate(SlideX.Evaluate(sl), 0);
            bool full = View == "play" || View == "blitz";
            // the wood page (the room covers it in a level or a run)
            Cover(_wood, "Squishdoku/wood-bg", 2340, 1080);
            o.Add(_wood);
            bool under = View == "play" && _roomUnder;
            // the chapters' rooms behind the map (the games' LevelMap DrawRooms: each chapter's room by day, its door post
            // between two), moved by the map's scroll; under a level opened from it a moment longer
            if ((View == "map" || under) && _map != null && _map.HasRooms)
                MapLayers(o, f => _map.DrawRooms(f, under ? 1 : viewOp, H));
            else if (View == "map")
            {
                Cover(_world, "Squishdoku/levels-" + Season(Today()), 2340, 1080);
                _world.Opacity = viewOp;
                o.Add(_world);
            }
            if (!full)
            {
                _orb.Transform = Affine.Translate(14, 6) * Fx.Pressed(_orb.W, _orb.H, _orbDown ? 1 : 0);
                o.Add(_orb);
                if (View == "map")
                {
                    // (2026-12-08) every game's bar: SQUISHDOKU and "n / 600 levels" on the plaque, the stars won (was LEVELS
                    // and the player's level, LV n)
                    var hd = MapBar(rec);
                    if (hd.TitleKey != _titleKey) { _titleKey = hd.TitleKey; _title.Set(hd.TitleSvg(), hd.TitleBox.W, hd.TitleBox.H, 4); }
                    if (hd.PillKey != _pillKey) { _pillKey = hd.PillKey; _pill.Set(hd.PillSvg(), hd.Pill.W, hd.Pill.H, 2); }
                    _title.Transform = Affine.Translate(hd.TitleBox.X, hd.TitleBox.Y);
                    _pill.Transform = Affine.Translate(hd.Pill.X, hd.Pill.Y);
                    o.Add(_title); o.Add(_pill);
                }
            }
            // the view, sliding in
            RevealWhenReady();
            float content = _bonesUp ? (float)_reveal.GetValue() : 1;
            int viewAt = -1;
            if (_ready)
            {
                if (View == "hub" && _hub != null) _hub.Layers(rec, view, viewOp * content, o);
                else if (View == "map" && _map != null) MapLayers(o, f => _map.Draw(f, view, viewOp * content));
                else if (View == "play" && _level != null) { viewAt = o.Count; foreach (var l in _level.Layers()) o.Add(Proxy(l, view, viewOp * content)); }
                else if (View == "blitz" && _blitz != null) { viewAt = o.Count; foreach (var l in _blitz.Layers()) o.Add(Proxy(l, view, viewOp * content)); }
            }
            // (2026-11-29) the wood isn't drawn while a level's or a run's room covers the whole screen over it: in its place,
            // fully opaque (the slide and the fade done)
            _wood.Visible = !(viewAt >= 0 && viewAt < o.Count && Covers(o[viewAt]));
            if (_bonesUp)
            {
                float bonesTop = full ? 0 : _bonesKind == "map" ? MapTop : SdHub.Top, bonesOp = viewOp * (1 - (_ready ? (float)_reveal.GetValue() : 0));
                bool live = SquishSquad.Games.Shared.Bones.Live;
                if (live && _bonesBoxes.key != _bonesKind + bonesTop)
                {
                    var boxes = new List<SquishSquad.Games.Shared.Bones.Box>();
                    foreach (var b in Bones(_bonesKind, bonesTop, H)) boxes.Add(new SquishSquad.Games.Shared.Bones.Box(b.x, b.y, b.w, b.h, b.r));
                    _bonesBoxes = (_bonesKind + bonesTop, boxes, SquishSquad.Games.Shared.Bones.Boxes(boxes, W, H));
                }
                _bonesL.Set(live ? _bonesBoxes.svg : BonesSvg(_bonesKind, bonesTop), W, H, 0);
                _bonesL.Transform = view;
                _bonesL.Opacity = bonesOp;
                o.Add(_bonesL);
                if (live)
                {
                    _shines.Clear();
                    SquishSquad.Games.Shared.Bones.Shines(_bonesBoxes.boxes, H, W, _shines, SweepX());
                    for (int i = 0; i < _shines.Count; i++)
                    {
                        if (i == _shineL.Count) _shineL.Add(new SdLayer("bones shine " + i));
                        var sh = _shines[i]; var shl = _shineL[i];
                        shl.Set(sh.Svg, sh.W, sh.H, 0);
                        shl.Transform = view * Affine.Translate(sh.X, sh.Y);
                        shl.Opacity = bonesOp;
                        var a = view.Apply(new Vec2(sh.Box.X, sh.Box.Y)); var b = view.Apply(new Vec2(sh.Box.X + sh.Box.W, sh.Box.Y + sh.Box.H));
                        shl.Clip = new[] { (float)a.X, (float)a.Y, (float)(b.X - a.X), (float)(b.Y - a.Y), (float)(sh.Box.R * view.Scale) };
                        o.Add(shl);
                    }
                }
            }
            if (_rules != null)
            {
                _rules.Update();
                foreach (var l in _rules.Layers()) o.Add(SdLayer.Mirror(l, _mirrors));
                if (!_rules.Shown) _rules = null;
            }
            if (_gate != null)
            {
                _gate.Update();
                foreach (var l in _gate.Layers()) o.Add(SdLayer.Mirror(l, _mirrors));
                if (!_gate.Shown) _gate = null;
            }
            if (_proxies.Count > o.Count + 64)
            {
                var seen = new HashSet<SdLayer>(o);
                var dead = new List<SdLayer>();
                foreach (var kv in _proxies) if (!seen.Contains(kv.Value)) dead.Add(kv.Key);
                foreach (var d in dead) _proxies.Remove(d);
            }
            return o;
        }

        // ---- touches (screen dp) ------------------------------------------------------------------------------------------
        int _downOn;   // 1 the card, 2 the back orb, 3 the view
        bool OnOrb(float x, float y) => x >= 14 - 8 && x <= 54 + 8 && y >= 6 - 8 && y <= 46 + 8;

        public void Down(float x, float y) => AsInput(() =>
        {
            _downOn = 0;
            if (_rules != null && _rules.Visible) { _rules.Down(x, y); _downOn = 1; return; }
            if (GateOpen) { _gate.Down(x, y); _downOn = 4; return; }
            bool full = View == "play" || View == "blitz";
            if (!full && OnOrb(x, y)) { _orbDown = true; _downOn = 2; return; }
            if (!_ready) return;
            _downOn = 3;
            if (View == "hub") _hub?.Down(x, y);
            else if (View == "map") { if (y >= MapTop) _map?.Down(x, y); }
            else if (View == "play") _level?.Down(x, y);
            else _blitz?.Down(x, y);
        });

        public void Move(float x, float y) => AsInput(() =>
        {
            if (_downOn != 3) return;
            if (View == "map") _map?.Move(x, y);
            else if (View == "play") _level?.Move(x, y);
            else if (View == "blitz") _blitz?.Move(x, y);
        });

        public void Up(float x, float y) => AsInput(() =>
        {
            int was = _downOn;
            _downOn = 0;
            if (was == 1) { _rules?.Up(x, y); return; }
            if (was == 4) { _gate?.Up(x, y); return; }
            if (was == 2)
            {
                _orbDown = false;
                if (OnOrb(x, y)) { Snd.Play("sd_boardOut"); if (View == "map") Go("hub"); else { Snd.Budget(0); OnExit?.Invoke(); } }
                return;
            }
            if (was != 3) return;
            if (View == "hub") _hub?.Up(x, y);
            else if (View == "map") _map?.Up(x, y);
            else if (View == "play") _level?.Up(x, y);
            else _blitz?.Up(x, y);
        });

        /// <summary>HEAD START as the hub's switch shows it.</summary>
        public bool HeadStart => _head;

        /// <summary>Presses a button of whatever card is up by its label (tests).</summary>
        public bool Press(string label)
        {
            Layers();
            var all = new List<CardButton>(RulesButtons());
            if (GateOpen) all.AddRange(_gate.Buttons);
            if (_level != null) foreach (var c in _level.Cards) if (c.Visible) all.AddRange(c.Buttons);
            if (_blitz != null) foreach (var c in _blitz.Cards) if (c.Visible) all.AddRange(c.Buttons);
            foreach (var b in all)
                if (b.Look != null && b.Look.Label.StartsWith(label))   // (HOW TO PLAY's arrows are drawings, no label)
                {
                    var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2));
                    Tap((float)p.X, (float)p.Y);
                    return true;
                }
            return false;
        }

        /// <summary>A tap (tests).</summary>
        public void Tap(float x, float y) { Down(x, y); Up(x, y); }
    }
}
