// SQUISH TIME in Unity: src/screens/SquishScreen.js (landscape, as the app shows it) around the squish stage
// (SquishToy + SquishStage). The menu opens it with the player's creature:
//   var s = SquishTime.Create(parent, "mittens", profile, fb, uid[, screenW, screenH]); s.OnExit = ...;
//   then Init(nowMs) (Unity's Start does it) and, outside play mode (CI screenshots), Advance(nowMs).
// `parent` as the other game screens: under the menu's pixel camera (world units = screen px, y up, the screen's
// top-left at the parent's origin). fb / uid null: offline (nothing written).
//
// What a squish does, as the app: a press dents the card where the finger is (one finger; two fingers turn it), the
// finger moving on it earns EARN_PER_TICK coins every EARN_TICK_MS of movement (x the streak's bonus), shown as a
// spinning coin and "+N" rising from the finger and counted on the "+N EARNED"
// pill; on release the coins banked count for the visit, sent when it's over (since 2027-01-02: Backend/UserDataSquish.cs;
// the server checks them: functions/squishPay.js), and for the 'earn' daily challenge; the press is recorded
// (recordPress: presses, longest hold, play time, the creature's growth XP) and counts toward the 'squish' daily
// challenge and its XP; 60 releases in a minute earn Speed Tapper; five jabs in a second (or seven in two) bring up
// the punishment card. The gesture hints and the settings hint show until the first touch; the gear opens the
// settings (poke strength 1-5, push in / pop out; the sound, vibration and FPS switches: the creature's squish loop,
// the coin ding, the release pop and the squish haptics, as SquishScreen.js). Not ported: Remove Ads' boost recharge,
// the ad behind ACCEPT PUNISHMENT (it closes the card, as with Remove Ads).
// 2026-12-15 (the user's HUD and polish list #21): PLAY asks first, 3D or 2D (SquishPick.cs), and the screen opens in
// that one. 3D: the card on SkyBackground.js's sky (SquishSky.cs). 2D: the creature's own rig (Creatures/NativeRig, the
// "Characters & Animations V7" moves) in the cozy playroom (Squishdoku's living room, Rooms.Svg full): a tap pokes the
// spot and it plays its poke, a long press squishes it there and it plays its hold & squish (CreatureTouch); coins
// come for the time the finger is on it. Both: it opens under the launch screen's squishies popping in
// (LaunchLoading, as the yard games open); the coins earned pop out where the finger is, one coin each (at most
// FlyN at a time), and slide to the wooden plaque at the top left, whose count (the whole balance) goes up as each
// lands; the gear at the screen's top right; the ×2 / ×3 / ×4 boosts in a row at the bottom (a rewarded ad, then
// 60 s of N x the coins: SquishScreen.js handleAdReward).
// 2026-12-16 (the user: "for the games that need it, make pictures, less text"): HOW TO PLAY as pictures (SquishHowTo,
// Games/Shared/HowToOverlay) from the "?" orb left of the gear, and by itself once the cover's gone on this device's first
// visit (not while the first-run tutorial runs). While it's up it takes every touch (no squishing, no coins) and
// Android's back closes it; its card is drawn on top as CardPieces (its dim a solid piece).
// 2026-12-19 (the user's list): the creature 10% smaller (SquishLayout.CreatureScale); the boosts' strip shorter and the
// screen's width; no hint hands; the plaque counts the coins earned on this visit, not the balance. 2D: he gets angry only
// when the finger stays on one spot too long (the rig's held-too-long break-free); a finger that slides starts that clock
// over (RigHost.Calm). Angry, he flushes red and takes back 25 %, then 35 %, then 50 %, then all of the coins earned
// here; the next time he kicks the player out to the Game Park and Stress Squish rests for 5 minutes (SquishAnger,
// SquishPick says why).
// 2026-12-28 (the user): back asks first (SquishLeave: the park's own LEAVE THE GAME? and coins' card with its x2). Not in
// the first-run tutorial (it sends the player back itself), while it's still loading, nor when he's kicked out.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Ui;
using SquishSquad.Vector;
using SquishSquad.Audio;
using SquishSquad.Creatures;
using UnityEngine;

namespace SquishSquad.Games.Squish
{
    public sealed class SquishTime : MonoBehaviour
    {
        /// <summary>Back out (the back orb, Android's back): the screen is gone after this.</summary>
        public Action OnExit;

        // ---- what the first-run tutorial reads (App/Tutorial.cs) --------------------------------------------------------
        /// <summary>The Squish Time that's up (null: none).</summary>
        public static SquishTime Current { get; private set; }
        /// <summary>Each gain as it's banked (the rubbing's, a tap's, a hold's): the tutorial's "earn 100 coins".</summary>
        public static event Action<int> Earned;
        /// <summary>Up and playable (its loading cover gone).</summary>
        public bool Ready => _L != null && _load == null;
        /// <summary>The player squishing, nothing open over it (the tutorial's: level 2 reached here).</summary>
        public bool Idle => Ready && enabled && !_punishOpen && !_settingsOpen && !(_howTo?.Open ?? false) && !LeaveUp && _kickAt < 0;
        /// <summary>The back orb's box (screen dp).</summary>
        public SquishSquad.Screens.TutBox? BackBox => _L == null ? (SquishSquad.Screens.TutBox?)null : new SquishSquad.Screens.TutBox(_L.Back.X, _L.Back.Y, _L.Back.W, _L.Back.H);
        /// <summary>Whether a point (screen dp) is on the HUD (back, the settings gear, the "?", the video strip) or an open card.</summary>
        public bool OnHud(Vector2 p) => _L == null || _punishOpen || _settingsOpen || (_howTo?.Open ?? false) || LeaveUp || HudHit(p);

        // the squish screen's settings (App.js keeps them for the session, not on the profile)
        public static bool SquishSoundOn = true, CoinSoundOn = true, ReleaseSoundOn = true, VibrationOn = true;
        /// <summary>The settings card's FPS switch: the app's FPS counter (App/FpsCounter, the same as Settings').</summary>
        public static bool ShowFps { get => SquishSquad.App.FpsCounter.On; set => SquishSquad.App.FpsCounter.On = value; }
        public static int PokeStrength = 3;
        public static bool PokeOutward;

        string _key, _uid;
        IDictionary<string, object> _profile;
        FirebaseClient _fb;
        float _screenW, _screenH, _w, _h;
        bool _started;
        Ticker _tk;
        double _last;

        SquishToy _toy;
        SquishStage _stage;
        SquishLayout _L;
        string _creatureId;
        SquishSounds _snd;      // the creature's squish loop, the coin ding, the release pop (SquishScreen.js)
        IEnumerator<bool> _build;   // the HUD's steps still to draw (BuildHud), null once it's all up
        SquishSquad.Ui.Screens.LaunchLoading _load;    // the squishies popping in over the screen while it opens (null once faded)
        SquishSquad.App.ScreenHost _loadHost;
        double _loadT0 = -1, _loadShown;
        bool _loadLeaving, _cardIn, _rigIn;
        const double CoverMinMs = 1500, CoverMaxMs = 10000, CoverRampMs = 1500;
        SquishHaptics _hap;
        double _coinMultiplier = 1;

        // the HUD
        UiPiece _sky, _back, _pill, _pillCoin, _gear, _gearGlyph, _help;
        // HOW TO PLAY (its card's pieces made when it first opens; _howDown: a press on it, till it's lifted)
        SquishSquad.Games.Shared.HowToOverlay _howTo;
        SquishSquad.Ui.Cards.CardPieces _howPieces;
        readonly SquishSquad.Ui.Cards.Card[] _howCards = new SquishSquad.Ui.Cards.Card[1];
        readonly List<SquishSquad.Ui.Screens.ScreenPiece> _howNone = new List<SquishSquad.Ui.Screens.ScreenPiece>();
        bool _howUp, _howAsked, _howDown;
        Vector2 _howAt;
        // leaving (SquishLeave: the park's cards), its pieces by id
        SquishLeave _leave;
        readonly List<SquishSquad.Ui.Screens.ScreenPiece> _leaveList = new List<SquishSquad.Ui.Screens.ScreenPiece>(24);
        readonly Dictionary<string, UiPiece> _leavePieces = new Dictionary<string, UiPiece>();
        bool _leaveDown;
        Vector2 _leaveAt;
        bool LeaveUp => _leave != null && _leave.Up;
        readonly UiPiece[] _ads = new UiPiece[3], _adTvs = new UiPiece[3];
        UiPiece _adGlow, _timer, _timerLeft;   // (the running boost's glow, its plaque at the bottom, the bar and clock on it)
        /// <summary>The ×2 / ×3 / ×4 show: not before ads do (AdHook.Hidden: level 1), unless one is running.</summary>
        bool Boosts => !SquishSquad.Ui.AdHook.Hidden() || _boostIdx >= 0;
        readonly List<UiPiece> _ripples = new List<UiPiece>(), _stickers = new List<UiPiece>();
        readonly AnimatedValue[] _rippleT = new AnimatedValue[3], _coinT = new AnimatedValue[3];
        readonly Vector2[] _rippleAt = new Vector2[3], _coinAt = new Vector2[3];
        readonly int[] _coinAmount = new int[3];
        int _nextRipple, _nextCoin;
        // the coins flying from the finger to the plaque (screen dp), and the balance shown on it
        const int FlyN = 14;
        const double FlyMs = 760, FlyPopMs = 170, FlyStaggerMs = 60;
        readonly UiPiece[] _fly = new UiPiece[FlyN];
        readonly double[] _flyAt = new double[FlyN];
        readonly Vector2[] _flyFrom = new Vector2[FlyN];
        readonly int[] _flyValue = new int[FlyN];
        readonly bool[] _flyOn = new bool[FlyN];
        int _nextFly;
        double _balance, _pillShown = double.NaN, _bumpAt = double.NegativeInfinity;
        // the ×N boost running (its button's index, its end on the clock), the one its plaque is drawn for, its seconds shown
        int _boostIdx = -1, _boostMult = 1;
        double _boostEnds;
        int _timerFor = -1, _timerSecs = -1;
        /// <summary>2D: the creature's own rig in the playroom (else the 3D card on the sky).</summary>
        public bool TwoD { get; private set; }
        CreatureView _live;
        NativeRig _rig;
        readonly CreatureTouch _touch = new CreatureTouch();
        bool _gone;
        UiPiece _setCard, _punDim, _punCard, _punTitle;
        readonly UiPiece[] _toggles = new UiPiece[5];
        UiPiece _strength, _direction;
        UiPiece _closeHeld, _acceptHeld;   // a shade over the settings' ✕ / the punishment's button while held (they're in their cards' art)
        AnimatedValue _wheel, _hintOpacity, _setHintOpacity, _punT;
        bool _showHints, _showSetHint, _setHintGone, _settingsOpen, _punishOpen;
        int _setHintTimer = -1;
        double _earned;
        // (signed in) this visit's coins, time and boosts: sent when it's over (Backend/UserDataSquish.cs)
        SquishVisit _visit;
        double _keepAt;
        // ---- anger (2D): the rig's hold state read after its step, the finger's spot when its clock last started, how many
        // times he's been angry on this visit, the red flush, the coins being taken off the plaque, the kick-out
        int _angerN, _holdState, _anPoll;
        bool _angryNow;
        Vector2 _stillAt;
        double _redAt = double.NegativeInfinity, _redShown, _cutFrom, _cutAt = double.NegativeInfinity, _kickAt = -1;
        int _cutTotal;
        Action _readHold, _calmRig;
        UiPiece _angryBanner, _kickDim, _kickFlash;
        double _bannerAt = double.NegativeInfinity;
        const float CalmDp = 14;
        const double RedInMs = 160, RedHoldMs = 1600, RedOutMs = 700, CutMs = 700, BannerMs = 2200, KickMs = 1700;
        static readonly Color AngryRed = new Color(1f, 0.42f, 0.4f);
        /// <summary>He kicked the player out (MenuScreen opens SquishPick then, which says why and for how long).</summary>
        public bool KickedOut { get; private set; }
        string _toast;
        double _toastUntil;

        // the gesture (PanResponder)
        enum Gesture { None, Poke, Orbit }
        Gesture _mode;
        bool _hadTwo, _gestureOn, _hudDown;
        Vector2 _lastTouch, _soundAnchor, _lastCentroid, _hudAt, _hudNow;
        double _holdStart;
        readonly SquishRules.Earner _earner = new SquishRules.Earner();
        readonly SquishRules.AbuseGuard _abuse = new SquishRules.AbuseGuard();
        readonly SquishRules.SpeedTaps _speed = new SquishRules.SpeedTaps();

        public static SquishTime Create(Transform parent, string creatureKey, IDictionary<string, object> profile, FirebaseClient fb, string uid, float screenW = 0, float screenH = 0, bool twoD = false)
        {
            var go = new GameObject("Squish Time");
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<SquishTime>();
            s._key = creatureKey; s._profile = profile != null ? new Dictionary<string, object>(profile) : new Dictionary<string, object>();
            s._fb = fb; s._uid = uid;
            if (s.Online) { s._visit = fb.Data.BeginVisit(uid); fb.Data.LaterMs = 5 * 60000; }   // (the rest of it goes when it's over too)
            s._screenW = screenW; s._screenH = screenH; s.TwoD = twoD;
            return s;
        }

        void Start()
        {
            Current = this;
            using (SquishSquad.App.PerfLog.Span("open: Squish Time start"))
                if (SquishSquad.App.PerfLab.StagedOpen) Begin(Time.unscaledTimeAsDouble * 1000); else Init(Time.unscaledTimeAsDouble * 1000);
            SquishSquad.App.DailyPopup.Claim = _claim = ClaimFromPopup;   // (the all-done pop-up's CLAIM!: out to the sheet)
        }
        System.Action _claim;

        // (2026-11-29) kept once read: TextAsset.text makes a new string each call, and PlaceHud asked for the settings'
        // seven pictures every frame while the card was open (~82 KB of garbage a frame); the same string again also lets
        // UiPiece.SetSvg see it unchanged by reference. Let go when the screen closes.
        static readonly Dictionary<string, string> _texts = new Dictionary<string, string>();
        static string Text(string path)
        {
            if (_texts.TryGetValue(path, out var t)) return t;
            t = Resources.Load<TextAsset>(path)?.text ?? throw new InvalidOperationException("Resources/" + path + " is missing: run node tools/unity/export-squish.mjs");
            _texts[path] = t;
            return t;
        }

        /// <summary>Builds the screen with the clock at `nowMs`.</summary>
        public void Init(double nowMs)
        {
            if (_started) return;
            Begin(nowMs, false);
        }

        // (2026-11-30) the screen is made a part a frame while the loading beat is up (it was one frame of ~370 ms of the A15's:
        // the squish sound's samples 134, the card's picture 44, the toy, the stage, the first pictures): the beat is the first
        // part, the card's picture is decoded off the main thread (PngAhead). `staged` false: all of it now.
        IEnumerator<bool> _parts;
        PieceStage _hudStage;
        bool HudUp()
        {
            if (_hudStage == null) return true;
            if (!_hudStage.Step()) return false;
            _hudStage.Close(); _hudStage = null;
            return true;
        }
        void Begin(double nowMs, bool staged = true)
        {
            if (_started) return;
            _started = true;
            _parts = Parts(nowMs, staged).GetEnumerator();
            if (staged) { _parts.MoveNext(); return; }
            while (_parts.MoveNext()) { }
            _parts = null;
        }

        IEnumerable<bool> Parts(double nowMs, bool staged)
        {
            if (!staged && !TwoD) SquishStage.Probe();   // (its GPU read-back while little is queued: before the HUD's pictures)
            UiFont.ReadJson ??= name => Resources.Load<TextAsset>("Fonts/" + name)?.text;
            UiFont.ParseJson ??= json => JsonUtility.FromJson<UiFontData>(json);
            SquishHudArt.Xml = n => Text("Squish/hud/" + n);
            SquishSquad.Screens.ScreenViewHost.EnsureLoaders();   // (HOW TO PLAY's once-per-device: HowToOverlay.WasSeen / MarkSeen)
            _tk = new Ticker(nowMs);
            Ticker.Default = _tk;
            _last = nowMs;
            _w = (_screenW > 0 ? _screenW : Screen.width) / UiPiece.PxPerDp;
            _h = (_screenH > 0 ? _screenH : Screen.height) / UiPiece.PxPerDp;
            _L = new SquishLayout(_w, _h, (IDictionary<string, object>)Json.Parse(Text("Squish/hud")));
            _howTo = new SquishSquad.Games.Shared.HowToOverlay("squish", _w, _h, () => SquishHowTo.Pages(TwoD));
            // the cover: the squishies popping in (till the card is here, or in 2D the creature's rig)
            if (staged) { Loading(!TwoD && Resources.Load<TextAsset>("Squish/cards/" + _key + ".png") == null && !Cached(), nowMs); Cover(nowMs); yield return true; }
            if (TwoD) MountRig();
            long lap = SquishSquad.App.PerfLog.Mark();
            if (staged && !TwoD)
            {
                while (!SquishStage.Probed()) yield return true;
                SquishSquad.App.PerfLog.Add("squish: probe", lap);
                yield return true;
                lap = SquishSquad.App.PerfLog.Mark();
            }

            // the creature: its card data, its growth stage, its atlas
            var data = (IDictionary<string, object>)Json.Parse(Text("Squish/squish"));
            var roster = ((IList<object>)data["roster"]).Cast<IDictionary<string, object>>().ToList();
            var me = roster.FirstOrDefault(c => (string)c["key"] == _key);
            _creatureId = me != null ? (string)me["id"] : "1";
            SquishSquad.App.PerfLog.Add("squish: card data", lap);
            if (staged) yield return true;
            lap = SquishSquad.App.PerfLog.Mark();
            _snd = SquishSounds.Open(_creatureId, me != null && me.TryGetValue("audio", out var au) ? au as string : null);
            SquishSquad.App.PerfLog.Add("squish: sounds", lap);
            if (staged) yield return true;
            lap = SquishSquad.App.PerfLog.Mark();
            if (UnityAudio.Instance != null) _hap = new SquishHaptics(UnityAudio.Instance.Timers);
            var moves = SquishCard.ParseMoves((IDictionary<string, object>)data["moves"]);
            int stage = SquishRules.StageOf(_profile, _creatureId);
            SquishSquad.App.PerfLog.Add("squish: moves", lap);
            Texture2D atlas = null, crown = null; bool fetch = false;
            if (TwoD) { }   // (no card: the rig)
            else if (staged)
            {
                yield return true;
                var card = AheadOf("Squish/cards/" + _key + ".png") ?? AheadOfFile(CachePath(_creatureId));
                fetch = card == null;   // not shipped (the app's six are): its card from Storage, as the app's card.url
                card ??= AheadOf("Squish/cards/mittens.png");
                var crownAhead = AheadOf("Squish/crown.png");
                while (card != null && !card.Ready) yield return true;
                lap = SquishSquad.App.PerfLog.Mark();
                atlas = AtlasOf(card, fetch ? "card mittens" : "card " + _key);
                SquishSquad.App.PerfLog.Add("squish: card picture", lap);
                yield return true;
                while (crownAhead != null && !crownAhead.Ready) yield return true;
                lap = SquishSquad.App.PerfLog.Mark();
                if (crownAhead != null) { crown = crownAhead.Make("crown", true, true, true); if (crown != null) crown.wrapMode = TextureWrapMode.Clamp; }
                SquishSquad.App.PerfLog.Add("squish: crown", lap);
                yield return true;
            }
            else
            {
                lap = SquishSquad.App.PerfLog.Mark();
                atlas = LoadAtlas(_key) ?? LoadCached(_creatureId);
                SquishSquad.App.PerfLog.Add("squish: card picture", lap); lap = SquishSquad.App.PerfLog.Mark();
                fetch = atlas == null;
                atlas ??= LoadAtlas("mittens");
                SquishSquad.App.PerfLog.Add("squish: stand-in card picture", lap); lap = SquishSquad.App.PerfLog.Mark();
                var crownBytes = Resources.Load<TextAsset>("Squish/crown.png");
                if (crownBytes != null) { crown = new Texture2D(2, 2, TextureFormat.RGBA32, true, true); crown.LoadImage(crownBytes.bytes); crown.wrapMode = TextureWrapMode.Clamp; }
                SquishSquad.App.PerfLog.Add("squish: crown", lap);
            }
            lap = SquishSquad.App.PerfLog.Mark();
            _toy = SquishToy.MakeCard(moves.TryGetValue(_creatureId, out var cd) ? cd : null, stage, UnityEngine.Random.value * 10000, UnityEngine.Random.value * 10);
            _toy.Random = () => UnityEngine.Random.value;
            _toy.SetPoke(SquishRules.PokeStrengthScales[Mathf.Clamp(PokeStrength, 1, 5) - 1], PokeOutward);
            _coinMultiplier = SquishRules.CoinMultiplier(_profile, DateTime.Now);
            // (2026-12-19, the user: the plaque shows the coins earned here, not the whole balance: it starts at 0)
            _balance = 0;
            // (2026-12-19, the user: no hint hands: the stage's hints and the gear's are gone; HOW TO PLAY tells it)
            _showHints = _showSetHint = false;
            _setHintGone = true;
            SquishSquad.App.PerfLog.Add("squish: toy", lap);
            if (staged) yield return true;
            lap = SquishSquad.App.PerfLog.Mark();
            if (!TwoD) _stage = new SquishStage(transform, atlas, crown, -50);
            SquishSquad.App.PerfLog.Add("squish: stage", lap);
            if (staged) yield return true;
            lap = SquishSquad.App.PerfLog.Mark();
            if (staged) _hudStage = new PieceStage(transform);   // (its pictures drawn a few a frame: PieceStage)
            _build = BuildHud(atlas, crown).GetEnumerator();
            if (!staged) BuildSome(true);
            SquishSquad.App.PerfLog.Add("squish: hud", lap); lap = SquishSquad.App.PerfLog.Mark();
            if (!staged) Loading(fetch, nowMs);
            if (fetch) FetchCard(_creatureId);
            SquishSquad.App.PerfLog.Add("squish: loading", lap); lap = SquishSquad.App.PerfLog.Mark();
            if (!staged) Advance(nowMs);
            SquishSquad.App.PerfLog.Add("squish: first advance", lap);
        }
        void Loading(bool fetch, double nowMs)
        {
            // (the launch screen's frames, loading as it comes up: ~30 MB once all are in, let go when it's gone)
            SquishSquad.App.ScreenHost.PreloadPictures(SquishSquad.Ui.Screens.LaunchLoading.AllPictures());
            _load = new SquishSquad.Ui.Screens.LaunchLoading(_w, _h, UnityEngine.Random.Range(0, SquishSquad.Ui.Screens.LoadingTips.Launch.Length));
            _cardIn = !fetch;
            _loadHost = new SquishSquad.App.ScreenHost(transform, "Loading") { BaseOrder = 400, NeverStaged = true };
            _loadHost.Shown = true;
        }

        // The cover's frame (as the yard games' DriveCover): a squishy pops per tenth of the waiting, the waiting growing
        // with the time; it goes once the screen under it is all made (`Hold` false), the card (3D) or the rig (2D) is in
        // and it's been up CoverMinMs, the rest of the squad popping as it fades; CoverMaxMs is the backstop.
        bool _coverHold = true;
        void Cover(double nowMs)
        {
            if (_load == null) return;
            if (_loadT0 < 0) _loadT0 = nowMs;
            double ms = nowMs - _loadT0;
            bool ready = (!_coverHold && (_cardIn || ms > 8000) && (!TwoD || _rigIn) && ms >= CoverMinMs) || ms >= CoverMaxMs;
            _loadShown = ready ? 1 : Math.Max(_loadShown, Math.Min(0.95, ms / CoverRampMs));
            if (!_loadLeaving) _load.Progress(_loadShown, ms);
            if (ready && !_loadLeaving) { _loadLeaving = true; _load.LeaveAt(ms); Snd.Play("ready"); }
            _loadHost.Show(_load.Pieces(ms));
            if (_loadLeaving && _load.Over(ms)) { _loadHost.Dispose(); _loadHost = null; _load = null; SquishSquad.App.ScreenHost.ForgetPictures(SquishSquad.Ui.Screens.LaunchLoading.Dir); }
        }

        // ---- 2D: the creature's rig in the playroom --------------------------------------------------------------------------
        void MountRig()
        {
            NativeRig.CreateLater(_key, rig =>
            {
                if (_gone || this == null) { rig?.Dispose(); return; }
                _rigIn = true;
                if (rig == null) { ShowToast("This squishy has no 2D look yet"); return; }
                float k = UiPiece.PxPerDp; var fit = SquishFit.Of(_key); var b = _L.CreatureFit(fit.Top, fit.Bottom);
                _rig = rig;
                rig.Follow(true);   // the squish follows the hand, no spinning (the user, 2026-12-15)
                _live = CreatureView.Create(transform, rig, new Rect(b.X * k, b.Y * k, b.W * k, b.H * k), -45, 0.3f, 0.45f);
                _live.Failed = _ => { _live = null; _rig = null; };
                _live.Play("happy");
                Snd.Play("squish/happy");
            });
        }

        // a screen dp point on the creature's 0-100 box
        Vector2 LiveBox(Vector2 p) => _live.BoxPoint(transform.TransformPoint(new Vector3(p.x * UiPiece.PxPerDp, -p.y * UiPiece.PxPerDp, 0)));
        bool Cached()
        {
            var data = (IDictionary<string, object>)Json.Parse(Text("Squish/squish"));
            var me = ((IList<object>)data["roster"]).Cast<IDictionary<string, object>>().FirstOrDefault(c => (string)c["key"] == _key);
            return System.IO.File.Exists(CachePath(me != null ? (string)me["id"] : "1"));
        }
        static PngAhead AheadOf(string res)
        {
            var a = Resources.Load<TextAsset>(res);
            if (a == null) return null;
            var p = PngAhead.Start(a.bytes);
            Resources.UnloadAsset(a);
            return p;
        }
        static PngAhead AheadOfFile(string path)
        {
            try { return System.IO.File.Exists(path) ? PngAhead.Start(System.IO.File.ReadAllBytes(path)) : null; } catch (Exception) { return null; }
        }
        static Texture2D AtlasOf(PngAhead a, string name)
        {
            if (a == null) return null;
            var t = a.Make(name, true, true, true);
            if (t == null) return null;
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.anisoLevel = 16;
            return t;
        }

        static Texture2D LoadAtlas(string key)
        {
            var bytes = Resources.Load<TextAsset>("Squish/cards/" + key + ".png");
            if (bytes == null) return null;
            // as three uploads it: the PNG's raw values (the shader decodes sRGB), mipmapped, clamped
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, true, true) { name = "card " + key };
            t.LoadImage(bytes.bytes);
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.anisoLevel = 16;
            return t;
        }
        static Texture2D Atlas(byte[] png, string name)
        {
            // as three uploads it: the PNG's raw values (the shader decodes sRGB), mipmapped, clamped
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, true, true) { name = name };
            if (!t.LoadImage(png)) { Destroy(t); return null; }
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.anisoLevel = 16;
            return t;
        }

        static string CachePath(string id) => System.IO.Path.Combine(Application.persistentDataPath, "cards", id + ".png");

        static Texture2D LoadCached(string id)
        {
            try { var f = CachePath(id); return System.IO.File.Exists(f) ? Atlas(System.IO.File.ReadAllBytes(f), "card " + id) : null; }
            catch (Exception) { return null; }
        }

        // the creature's published card (Storage, its catalog entry's card.url), kept on the phone for next time; until
        // it's here (or offline) Mittens' card stands in
        async void FetchCard(string id)
        {
            try { await FetchCardOnce(id); }
            finally { _cardIn = true; }   // (the cover goes on either way, as preloadCreatureModel's catch)
        }

        async Task FetchCardOnce(string id)
        {
            if (!Online) { Debug.LogWarning($"[SquishTime] no card for '{_key}' offline: showing Mittens'"); return; }
            try
            {
                var me = await _fb.Data.GetCreature(id);
                var url = me != null && me.TryGetValue("card", out var card) && card is IDictionary<string, object> cm && cm.TryGetValue("url", out var u) ? u as string : null;
                if (string.IsNullOrEmpty(url)) { Debug.LogWarning($"[SquishTime] '{_key}' has no published card: showing Mittens'"); return; }
                using var req = UnityEngine.Networking.UnityWebRequest.Get(url);
                var op = req.SendWebRequest();
                while (!op.isDone) await System.Threading.Tasks.Task.Yield();
                if (req.result != UnityEngine.Networking.UnityWebRequest.Result.Success || this == null) return;
                var png = req.downloadHandler.data;
                var tex = Atlas(png, "card " + id);
                if (tex == null) return;
                try { System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(CachePath(id))); System.IO.File.WriteAllBytes(CachePath(id), png); }
                catch (Exception) { /* next time it downloads again */ }
                _stage?.SetAtlas(tex);
            }
            catch (Exception e) { Debug.LogWarning("[SquishTime] card: " + e.Message); }
        }

        // ---- the HUD -----------------------------------------------------------------------------------------------------
        UiPiece Piece(string name, int order, string svg, HudBox b, float margin = 6)
        {
            var p = UiPiece.Create(transform, name, order);
            p.SetSvg(svg, b.W, b.H, margin);
            p.Transform = Affine.Translate(b.X, b.Y);
            return p;
        }
        string X(string name) => Text("Squish/hud/" + name);
        HudBox A(string name) => _L.A15[name];

        // the HUD, a step per picture (Advance draws a few a frame behind the loading beat, which covers the screen until
        // it fades: PerfLab stagedopen); its loops start first, as when it was built in one go
        IEnumerable<bool> BuildHud(Texture2D atlas, Texture2D crown)
        {
            // the loops (useLoopAnim: 0 -> 1 -> 0, inOut(ease), forever)
            // (the hints' loops went with them, 2026-12-19)
            _hintOpacity = new AnimatedValue(1);
            _setHintOpacity = new AnimatedValue(1);
            _wheel = new AnimatedValue(0);
            _punT = new AnimatedValue(0);
            // the sky (SkyBackground), stretched to the screen; in 2D the cozy playroom (the user, 2026-12-15)
            _sky = Piece("sky", -100, TwoD ? SquishSquad.Games.Squishdoku.Rooms.Svg("living", "day", _w, _h, true) : SquishSky.Svg(_w, _h), new HudBox(0, 0, _w, _h), 0); yield return true;
            // (no hint hands since 2026-12-19: the stage's two and the gear's)
            // the touch ripples and the floating coins (pooled, as StageEffects)
            for (int i = 0; i < 3; i++)
            {
                var r = Piece("ripple", -30, SquishHudArt.Ring((float)SquishRules.RippleMax, 3, "rgba(255,111,189,0.7)"), new HudBox(0, 0, 180, 180));
                r.Opacity = 0; _ripples.Add(r); _rippleT[i] = new AnimatedValue(1);
                _coinT[i] = new AnimatedValue(1);
                var st = UiPiece.Create(transform, "+N", -20); st.Opacity = 0; _stickers.Add(st); yield return true;
            }
            // the flying coins (one picture, drawn once, the rest share it: the same markup)
            for (int i = 0; i < FlyN; i++) { _fly[i] = Piece("flying coin", 15, SquishPlayArt.Coin(SquishPlayArt.CoinSize), new HudBox(0, 0, SquishPlayArt.CoinSize, SquishPlayArt.CoinSize), 4); _fly[i].Visible = false; }
            yield return true;
            // the top left, the gear, its hint, the boosts' panel
            _back = Piece("back", 10, X("back"), _L.Back); yield return true;
            _pill = UiPiece.Create(transform, "coins", 10);
            SetPill(_balance); yield return true;
            _pillCoin = Piece("coins' coin", 11, SquishPlayArt.Coin(SquishPlayArt.CoinSize), _L.PillCoin, 4); yield return true;
            _gear = Piece("gear", 10, X("gear"), _L.Gear); yield return true;
            _gearGlyph = Piece("gear glyph", 11, X("gear-glyph"), _L.GearGlyph); yield return true;
            _help = Piece("help", 10, SquishHowTo.Orb(_L.Help.W, _L.Help.H), _L.Help); yield return true;
            // the boosts' column: the three with their TVs (drawn once), the running one's glow; its plaque is drawn as one starts
            for (int i = 0; i < 3; i++)
            {
                _ads[i] = Piece("boost " + i, 10, SquishPlayArt.AdButton(SquishPlayArt.AdLook(SquishPlayArt.AdLabel(i))), _L.Ads[i], 4);
                _adTvs[i] = Piece("boost tv " + i, 11, SquishPlayArt.Tv(SquishPlayArt.AdTv), _L.AdTvs[i], 4); yield return true;
            }
            var g0 = _L.Ads[0]; const float gp = SquishPlayArt.GlowPad;
            _adGlow = Piece("boost glow", 9, SquishPlayArt.AdGlow(g0.W, g0.H), new HudBox(g0.X - gp, g0.Y - gp, g0.W + 2 * gp, g0.H + 2 * gp), 2);
            _timer = UiPiece.Create(transform, "boost's plaque", 10); _timerLeft = UiPiece.Create(transform, "boost's time", 11);
            _adGlow.Visible = _timer.Visible = _timerLeft.Visible = false;
            // the settings card (hidden) with its switches and choices
            _setCard = Piece("settings", 100, X("settings"), _L.Settings, 24); yield return true;
            for (int i = 0; i < 5; i++) _toggles[i] = UiPiece.Create(transform, "toggle " + i, 101);
            _strength = UiPiece.Create(transform, "poke strength", 101);
            _direction = UiPiece.Create(transform, "poke direction", 101);
            // the punishment (hidden)
            _punDim = Piece("punish dim", 200, SquishHudArt.Dim(_w, _h, "rgba(50,24,6,0.55)"), new HudBox(0, 0, _w, _h), 0); yield return true;
            _punCard = Piece("punish", 201, X("punish"), _L.Punish, 24); yield return true;
            var title = SquishHudArt.PunishTitle();
            _punTitle = Piece("punish title", 202, title.Markup(), new HudBox(0, 0, title.W, title.H), 8); yield return true;
            _closeHeld = Piece("close held", 102, Shade(_L.CloseX.W, _L.CloseX.H), _L.CloseX, 2); yield return true;
            _acceptHeld = Piece("accept held", 203, Shade(_L.PunishButton.W, _L.PunishButton.H), new HudBox(0, 0, _L.PunishButton.W, _L.PunishButton.H), 2); yield return true;
            _closeHeld.Visible = _acceptHeld.Visible = false;
        }

        static AnimatedValue Loop(double duration)
        {
            var v = new AnimatedValue(0);
            Animated.Loop(Animated.Sequence(
                Animated.Timing(v, new TimingConfig { ToValue = 1, Duration = duration, Easing = Easing.InOut(Easing.Ease) }),
                Animated.Timing(v, new TimingConfig { ToValue = 0, Duration = duration, Easing = Easing.InOut(Easing.Ease) }))).Start();
            return v;
        }

        void SetPill(double value)
        {
            value = Math.Floor(value + 0.5);
            if (value == _pillShown) return;   // (drawn only when the count changes)
            _pillShown = value;
            var svg = SquishPlayArt.Pill(value, out var pw);
            _pill.SetSvg(svg, pw, SquishPlayArt.PillH, 6);
            _pill.Transform = Affine.Translate(_L.Pill.X, _L.Pill.Y);
        }

        // the running boost's plaque at the bottom: drawn as a boost starts, its bar and clock once a second; popping up and
        // dropping away off the screen's bottom (moved only)
        void PlaceTimer(double now)
        {
            bool on = _boostIdx >= 0;
            if (on)
            {
                int secs = (int)Math.Ceiling((_boostEnds - now) / 1000);
                if (_timerFor != _boostIdx) { _timerFor = _boostIdx; _timer.SetSvg(SquishPlayArt.Timer(_boostIdx), _L.Timer.W, _L.Timer.H, 6); }
                if (_timerSecs != secs) { _timerSecs = secs; _timerLeft.SetSvg(SquishPlayArt.Time(secs), _L.TimerLeft.W, _L.TimerLeft.H, 2); }
            }
            if (on != _timerOn) { _timerOn = on; _timerAt = now; }
            double t = Math.Min(1, (now - _timerAt) / TimerMs), e = 1 - (1 - t) * (1 - t) * (1 - t), up = on ? e : 1 - e;
            bool show = _timerFor >= 0 && up > 0;
            _timer.Visible = _timerLeft.Visible = show;
            if (!show) return;
            float dy = (float)((1 - up) * (_L.Timer.H + SquishPlayArt.TimerBottom + 8));
            _timer.Transform = Affine.Translate(_L.Timer.X, _L.Timer.Y + dy);
            _timerLeft.Transform = Affine.Translate(_L.TimerLeft.X, _L.TimerLeft.Y + dy);
        }
        const double TimerMs = 320;
        bool _timerOn; double _timerAt = double.NegativeInfinity;

        // N coins earned at a screen point: up to FlyN pictures pop out there one after another and slide to the plaque,
        // each carrying its share of the N (a coin still flying when its picture's wanted lands at once)
        void SpawnCoins(int n, Vector2 at, double now)
        {
            int k = Math.Max(1, Math.Min(n, 8)), each = n / k, extra = n - each * k;
            for (int j = 0; j < k; j++)
            {
                int i = _nextFly++ % FlyN;
                if (_flyOn[i]) Land(i, now);
                _flyOn[i] = true;
                _flyAt[i] = now + j * FlyStaggerMs;
                _flyFrom[i] = at + new Vector2(UnityEngine.Random.Range(-12f, 12f), UnityEngine.Random.Range(-10f, 6f));
                _flyValue[i] = each + (j < extra ? 1 : 0);
            }
        }

        void Land(int i, double now)
        {
            _flyOn[i] = false;
            _fly[i].Visible = false;
            _balance += _flyValue[i];
            SetPill(Shown());
            _bumpAt = now;
        }

        void PlaceCoins(double now)
        {
            var c = _L.PillCoin;
            float cs = SquishPlayArt.CoinSize;
            for (int i = 0; i < FlyN; i++)
            {
                if (!_flyOn[i]) continue;
                double t = now - _flyAt[i];
                if (t < 0) { _fly[i].Visible = false; continue; }
                if (t >= FlyMs) { Land(i, now); continue; }
                // the pop: out of the finger, up 26 dp, growing to 1.15; then the slide on a curve to the plaque's coin
                double x, y, sc;
                var f = _flyFrom[i];
                if (t < FlyPopMs)
                {
                    double u = t / FlyPopMs, e = 1 - (1 - u) * (1 - u);
                    x = f.x; y = f.y - 26 * e; sc = 0.35 + 0.8 * e;
                }
                else
                {
                    double u = (t - FlyPopMs) / (FlyMs - FlyPopMs), e = u * u * (3 - 2 * u);
                    double x0 = f.x, y0 = f.y - 26, x2 = c.X + cs / 2, y2 = c.Y + cs / 2, x1 = (x0 + x2) / 2, y1 = Math.Min(y0, y2) - 50;
                    x = (1 - e) * (1 - e) * x0 + 2 * (1 - e) * e * x1 + e * e * x2;
                    y = (1 - e) * (1 - e) * y0 + 2 * (1 - e) * e * y1 + e * e * y2;
                    sc = 1.15 - 0.2 * e;
                }
                _fly[i].Visible = true;
                _fly[i].Opacity = 1;
                _fly[i].Transform = About(new HudBox((float)(x - cs / 2), (float)(y - cs / 2), cs, cs), Affine.ScaleBy(sc, sc));
            }
            if (_cutTotal > 0) SetPill(Shown());
            // the plaque's coin bumps as one lands
            double b = Math.Max(0, 1 - (now - _bumpAt) / 220);
            _pillCoin.Transform = About(c, Affine.ScaleBy(1 + 0.32 * b, 1 + 0.32 * b));
        }

        bool BoostOn(double now) => _boostIdx >= 0 && now < _boostEnds;

        // a boost's button: its rewarded ad, then 60 s of N x the coins (one runs at a time: a new one starts afresh)
        void AskBoost(int i)
        {
            bool free = SquishSquad.Ui.AdHook.AdsFree(_profile);
            if (!free && !SquishSquad.Ui.AdHook.Ready()) { ShowToast("No video ready yet: try again in a moment"); return; }
            SquishSquad.Ui.AdHook.Show(() =>
            {
                if (this == null || _gone) return;
                _boostIdx = i; _boostMult = i + 2; _boostEnds = _tk.Now + 60000;
                _visit?.Boost(_boostMult);
                Snd.Play("boost");
                if (!free && !Achieved("watchAd")) MarkAchievement("watchAd");
            });
        }

        // an interpolation (RN's interpolate, clamped at its ends as these ranges are used)
        static double Lerp(double t, double[] input, double[] output)
        {
            if (t <= input[0]) return output[0];
            for (int i = 1; i < input.Length; i++)
                if (t <= input[i]) return output[i - 1] + (output[i] - output[i - 1]) * (t - input[i - 1]) / (input[i] - input[i - 1]);
            return output[output.Length - 1];
        }

        // RN's transform about the view's centre: translate, then the rest
        static Affine About(HudBox b, Affine inner) => Affine.Translate(b.X + b.W / 2, b.Y + b.H / 2) * inner * Affine.Translate(-b.W / 2, -b.H / 2);

        // ---- the frame -----------------------------------------------------------------------------------------------------
        void Update()
        {
            if (!_started) return;
            if (_parts != null)
            {
                // (the screen being made: the loading beat, and Android's back)
                double now = Time.unscaledTimeAsDouble * 1000;
                if (Input.GetKeyDown(KeyCode.Escape)) { OnExit?.Invoke(); return; }
                Ticker.Default = _tk; _tk.Tick(now); _last = now;
                if (!_parts.MoveNext()) _parts = null;
                _coverHold = true;
                Cover(now);
                return;
            }
            HandleInput();
            // (Exit inside HandleInput disposes the stage; `this` is still alive until the end of the frame)
            if (this != null && !_gone && TwoD) TickAnger(_tk.Now);
            if (this != null && !_gone) Advance(Time.unscaledTimeAsDouble * 1000);
        }

        /// <summary>Runs the clock to `nowMs`: the toy's frame (useFrame), the stage, the HUD.</summary>
        public void Advance(double nowMs)
        {
            Ticker.Default = _tk;
            _tk.Tick(nowMs);
            double delta = Math.Max(0, (nowMs - _last) / 1000);
            _last = nowMs;
            TickVisit(delta * 1000, nowMs);
            _coverHold = _build != null || _hudStage != null;
            if ((_build != null && !BuildSome(false)) | !HudUp())
            {
                // (the HUD still being drawn: the toy keeps its clock, only the cover shows, over the whole screen)
                _toy.Tick(delta, nowMs);
                Cover(nowMs);
                return;
            }
            long al = SquishSquad.App.PerfLog.Mark();
            _toy.Tick(delta, nowMs);
            SquishSquad.App.PerfLog.Add("squish: advance toy", al); al = SquishSquad.App.PerfLog.Mark();
            _stage?.Draw(_toy, _L.Stage, UiPiece.PxPerDp);
            SquishSquad.App.PerfLog.Add("squish: advance stage", al); al = SquishSquad.App.PerfLog.Mark();
            if (LeaveUp && _boostIdx >= 0) _boostEnds += delta * 1000;   // (a boost's time waits under the cards)
            PlaceHud();
            SyncHowTo();
            SyncLeave();
            SquishSquad.App.PerfLog.Add("squish: advance hud", al); al = SquishSquad.App.PerfLog.Mark();
            GetComponentsInChildren(true, _applyList);   // (2026-11-29: into a kept list, not a new array each frame)
            foreach (var p in _applyList) p.Apply();
            _applyList.Clear();
            SquishSquad.App.PerfLog.Add("squish: advance apply", al); al = SquishSquad.App.PerfLog.Mark();
            Cover(nowMs);
            SquishSquad.App.PerfLog.Add("squish: advance loading", al);
        }

        readonly List<UiPiece> _applyList = new List<UiPiece>();

        const double BuildBudgetMs = 14;
        /// <summary>BuildHud's next steps for up to BuildBudgetMs (all of them when `all`, or once the loading beat starts
        /// fading); true once the HUD is all up.</summary>
        bool BuildSome(bool all)
        {
            all |= _load == null || _loadLeaving;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            using (SquishSquad.App.PerfLog.Span("squish: hud (a few a frame)"))
                while (_build != null)
                {
                    if (!_build.MoveNext()) { _build = null; break; }
                    if (!all && (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency >= BuildBudgetMs) break;
                }
            return _build == null;
        }

        void PlaceHud()
        {
            // what's held shrinks to 0.92 about its own centre, as the menu's Level crest does (the back orb, the gear with
            // its glyph, the boosts, the settings' switches and choices)
            string held = HudHeld();
            Affine Pressed(string id, HudBox b) => Affine.Translate(b.X, b.Y) * global::SquishSquad.Ui.Cards.Fx.Pressed(b.W, b.H, held == id ? 1 : 0);
            _back.Transform = Pressed("back", _L.Back);
            _gear.Transform = Pressed("gear", _L.Gear);
            _help.Transform = Pressed("help", _L.Help);
            // the boosts: pressed, their TVs rocking (HintArt.TvTurn's, each a little after the last); while one runs it glows
            // and the other two are faded, its time on the plaque at the bottom
            double now = _tk.Now;
            if (_boostIdx >= 0 && now >= _boostEnds) _boostIdx = -1;
            bool boosts = Boosts;
            _adGlow.Visible = _boostIdx >= 0;
            if (_boostIdx >= 0)
            {
                const float gp = SquishPlayArt.GlowPad; var gb = _L.Ads[_boostIdx];
                _adGlow.Transform = Affine.Translate(gb.X - gp, gb.Y - gp);
                _adGlow.Opacity = (float)(0.8 + 0.2 * Math.Sin(now / 1400 * 2 * Math.PI));
            }
            PlaceTimer(now);
            for (int i = 0; i < 3; i++)
            {
                _ads[i].Visible = _adTvs[i].Visible = boosts;
                if (!boosts) continue;
                _ads[i].Opacity = _adTvs[i].Opacity = _boostIdx >= 0 && i != _boostIdx ? 0.55f : 1;
                var ab = _L.Ads[i];
                var press = Pressed("ad-" + i, ab);
                _ads[i].Transform = press;
                _adTvs[i].Transform = press * Affine.Translate(-ab.X, -ab.Y) * About(_L.AdTvs[i], Affine.Rotate(9 * Math.Sin((now + i * 700) / 2600 * 2 * Math.PI)));
            }
            PlaceCoins(now);
            // the gear's glyph turns half round as the settings open (and shrinks with the gear, about the gear's centre)
            var gearPress = Pressed("gear", _L.Gear) * Affine.Translate(-_L.Gear.X, -_L.Gear.Y);
            _gearGlyph.Transform = gearPress * About(_L.GearGlyph, Affine.Rotate(180 * _wheel.GetValue()));
            _closeHeld.Visible = _settingsOpen && held == "close";
            // the ripples: scale 0.25 -> 1, opacity 0 -> 0.5 -> 0
            for (int i = 0; i < 3; i++)
            {
                double t = _rippleT[i].GetValue();
                double s = 0.25 + 0.75 * t;
                var b = new HudBox(_L.Stage.X + _rippleAt[i].x - 90, _L.Stage.Y + _rippleAt[i].y - 90, 180, 180);
                _ripples[i].Transform = About(b, Affine.ScaleBy(s, s));
                _ripples[i].Opacity = (float)Lerp(t, new double[] { 0, 0.15, 1 }, new double[] { 0, 0.5, 0 });
            }
            // the "+N" stickers: up from 8 to -72 over the finger, opacity 0 -> 1 -> 1 -> 0 (their coins fly to the plaque)
            for (int i = 0; i < 3; i++)
            {
                double t = _coinT[i].GetValue();
                float op = (float)Lerp(t, new double[] { 0, 0.15, 0.75, 1 }, new double[] { 0, 1, 1, 0 });
                double ty = 8 + (-SquishRules.FloatingCoinRise - 8) * t;
                var sticker = SquishHudArt.Sticker(Math.Max(1, _coinAmount[i]));
                SquishHudArt.FloatRow(sticker, out _, out var sx, out var sy, out _, out _);
                double x0 = _L.Stage.X + _coinAt[i].x - 40, y0 = _L.Stage.Y + _coinAt[i].y - 60 + ty;
                _stickers[i].Transform = Affine.Translate(x0 + sx, y0 + sy);
                _stickers[i].Opacity = op;
            }
            // the settings card
            _setCard.Visible = _settingsOpen;
            bool[] on = { SquishSoundOn, CoinSoundOn, ReleaseSoundOn, ShowFps, VibrationOn };
            for (int i = 0; i < 5; i++)
            {
                _toggles[i].Visible = _settingsOpen;
                if (!_settingsOpen) continue;
                var b = _L.InSettings($"toggle-{i}-on");
                _toggles[i].SetSvg(X($"toggle-{i}-{(on[i] ? "on" : "off")}"), b.W, b.H, 6);
                _toggles[i].Transform = Pressed("toggle-" + i, b);
            }
            _strength.Visible = _direction.Visible = _settingsOpen;
            if (_settingsOpen)
            {
                var sb = _L.InSettings("strength-" + PokeStrength);
                _strength.SetSvg(X("strength-" + PokeStrength), sb.W, sb.H, 6);
                _strength.Transform = Pressed("strength", sb);
                var db = _L.InSettings("direction-" + (PokeOutward ? "out" : "in"));
                _direction.SetSvg(X("direction-" + (PokeOutward ? "out" : "in")), db.W, db.H, 6);
                _direction.Transform = Pressed("direction", db);
            }
            // the punishment: springs in small and tilted (PunishCard)
            _punDim.Visible = _punCard.Visible = _punTitle.Visible = _punishOpen;
            if (_punishOpen)
            {
                double t = _punT.GetValue();
                var turn = About(_L.Punish, Affine.Rotate(-8 + 8 * t) * Affine.ScaleBy(0.4 + 0.6 * t, 0.4 + 0.6 * t));
                _punCard.Transform = turn;
                _punCard.Opacity = (float)Math.Max(0, Math.Min(1, t));
                var tb = A("punishTitle");
                _punTitle.Transform = turn * Affine.Translate(tb.X - A("punish").X, tb.Y - A("punish").Y);
                _punTitle.Opacity = _punCard.Opacity;
                var pb = _L.PunishButton;
                _acceptHeld.Transform = turn * Affine.Translate(pb.X - _L.Punish.X, pb.Y - _L.Punish.Y);
                _acceptHeld.Opacity = _punCard.Opacity;
            }
            _acceptHeld.Visible = _punishOpen && held == "accept";
        }

        // the HUD control under p (as Tap reads it), and the one held: the press's, while the finger stays on it
        string HudId(Vector2 p)
        {
            if (_punishOpen) return _L.PunishButton.Contains(p.x, p.y) ? "accept" : null;
            if (_settingsOpen)
            {
                if (_L.CloseX.Contains(p.x, p.y)) return "close";
                if (!_L.Settings.Contains(p.x, p.y)) return null;
                for (int i = 0; i < 5; i++) if (_L.InSettings($"toggle-{i}-on").Contains(p.x, p.y)) return "toggle-" + i;
                if (_L.InSettings("strength-1").Contains(p.x, p.y)) return "strength";
                if (_L.InSettings("direction-in").Contains(p.x, p.y)) return "direction";
                return null;
            }
            if (_L.Back.Contains(p.x, p.y)) return "back";
            if (_L.Gear.Contains(p.x, p.y)) return "gear";
            if (_L.Help.Contains(p.x, p.y)) return "help";
            if (Boosts) for (int i = 0; i < 3; i++) if (_L.Ads[i].Contains(p.x, p.y)) return "ad-" + i;
            return null;
        }

        string HudHeld()
        {
            if (!_hudDown) return null;
            var id = HudId(_hudAt);
            return id != null && HudId(_hudNow) == id ? id : null;
        }

        static string Shade(float w, float h) =>
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{w.ToString(System.Globalization.CultureInfo.InvariantCulture)}\" height=\"{h.ToString(System.Globalization.CultureInfo.InvariantCulture)}\">" +
            $"<rect width=\"{w.ToString(System.Globalization.CultureInfo.InvariantCulture)}\" height=\"{h.ToString(System.Globalization.CultureInfo.InvariantCulture)}\" rx=\"{(Math.Min(w, h) / 2).ToString(System.Globalization.CultureInfo.InvariantCulture)}\" fill=\"rgba(60,20,0,0.22)\"/></svg>";

        // ---- the touches ---------------------------------------------------------------------------------------------------
        static Vector2 Dp(Vector2 px) => new Vector2(px.x / UiPiece.PxPerDp, (Screen.height - px.y) / UiPiece.PxPerDp);

        void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_howTo != null && _howTo.Open) _howTo.Close();
                else if (_settingsOpen) SetSettings(false);
                else if (!SquishSquad.App.Tutorial.BlocksBack) Leave();
                return;
            }
            if (_load != null) return;   // (the cover's over the screen)
            if (_kickAt >= 0) return;    // (being kicked out: nothing more)
            if (_howTo != null && (_howTo.Open || _howDown)) { HowToInput(); return; }   // (HOW TO PLAY takes every touch)
            if (LeaveUp || _leaveDown) { LeaveInput(); return; }   // (so do the leaving cards)
            if (!_gestureOn && !_hudDown && SquishSquad.App.Tutorial.Blocks) return;   // (the first-run tutorial's press)
            // the touches as dp points (the mouse is one finger)
            var pts = new List<Vector2>();
            bool anyBegan = false, allUp;
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var t = Input.GetTouch(i);
                    if (t.phase == TouchPhase.Began) anyBegan = true;
                    if (t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled) pts.Add(Dp(t.position));
                }
                allUp = pts.Count == 0;
            }
            else
            {
                anyBegan = Input.GetMouseButtonDown(0);
                if (Input.GetMouseButton(0) || anyBegan) pts.Add(Dp(Input.mousePosition));
                allUp = pts.Count == 0;
            }
            double now = _tk.Now;

            if (!_gestureOn && !_hudDown && anyBegan && pts.Count > 0)
            {
                var p = pts[0];
                // the overlays first (they cover the screen), then the HUD, then the stage
                bool onToy = TwoD ? _live != null && CreatureTouch.InBox(LiveBox(p)) : _L.Stage.Contains(p.x, p.y);
                if (_punishOpen || _settingsOpen || !onToy || HudHit(p) || PopupHit(p)) { _hudDown = true; _hudAt = _hudNow = p; return; }
                if (TwoD) Grant2D(p, now); else Grant(pts, now);
                return;
            }
            if (_hudDown)
            {
                if (pts.Count > 0) _hudNow = pts[0];
                if (allUp) { _hudDown = false; Tap(_hudAt); }
                return;
            }
            if (!_gestureOn) return;
            if (_mode == Gesture.Poke && !allUp && !_angryNow) PayHold(now);
            if (TwoD)
            {
                if (allUp || _live == null) { Release2D(now); return; }
                Move2D(pts[0], now);
                return;
            }
            if (allUp) { Release(now); return; }
            if (pts.Count >= 2 && _mode != Gesture.Orbit)
            {
                // a second finger: the poke becomes a turn (onPanResponderStart / Move)
                _hadTwo = true;
                _snd?.Squish.Stop();
                _toy.CancelPoke();
                StopEarning();
                _mode = Gesture.Orbit;
                _lastCentroid = Centroid(pts);
                return;
            }
            Move(pts, now);
        }

        static bool PopupHit(Vector2 p) => SquishSquad.App.DailyPopup.Hit(p.x, p.y);

        bool HudHit(Vector2 p) => _L.Back.Contains(p.x, p.y) || _L.Gear.Contains(p.x, p.y) || _L.Help.Contains(p.x, p.y) || (Boosts && _L.AdColumn.Contains(p.x, p.y));

        // ---- 2D: the finger on the rig (a tap pokes, a long press holds and squishes: CreatureTouch) ----
        void Grant2D(Vector2 p, double now)
        {
            _gestureOn = true;
            if (_showHints) Animated.Timing(_hintOpacity, new TimingConfig { ToValue = 0, Duration = 300 }).Start(r => { if (r.Finished) _showHints = false; });
            if (_setHintTimer < 0 && !_setHintGone) _setHintTimer = _tk.SetTimeout(DismissSettingsHint, 4000);
            _mode = Gesture.Poke;
            if (SquishSoundOn) _snd?.Squish.Start();
            if (VibrationOn) _hap?.Press(PokeStrength);
            _touch.Down(_rig, LiveBox(p));
            _taps.Down();
            _stillAt = p; _angryNow = false; _holdState = 0;
            var l = Local(p);
            _lastTouch = l; _soundAnchor = l; _holdStart = now;
            var r = _nextRipple++ % 3;
            _rippleAt[r] = l;
            _rippleT[r].SetValue(0);
            Animated.Timing(_rippleT[r], new TimingConfig { ToValue = 1, Duration = SquishRules.RippleLifetimeMs, Easing = Easing.Out(Easing.Quad) }).Start();
            _earner.Start(now);
        }

        void Move2D(Vector2 p, double now)
        {
            var l = Local(p);
            if (l != _lastTouch) { _lastTouch = l; _touch.Move(LiveBox(p)); }
            // (2026-12-19) a finger that slides on starts the held-too-long clock over: he's only angry when it stays put
            var still = p - _stillAt;
            if (still.x * still.x + still.y * still.y >= CalmDp * CalmDp)
            {
                _stillAt = p;
                if (_rig != null && !_angryNow) NativeRig.AfterStep(_calmRig ??= () => _rig?.Calm());
            }
            if (_angryNow) return;   // (broken free: the finger doesn't count till it lifts)
            var a = l - _soundAnchor;
            bool moved = a.x * a.x + a.y * a.y >= SquishRules.SoundMotionDp * SquishRules.SoundMotionDp;
            if (moved)
            {
                _soundAnchor = l;
                if (SquishSoundOn) _snd?.Squish.NoteMotion();
                if (VibrationOn) _hap?.Move(PokeStrength);
            }
            // the coins come for the time it's held as well as for rubbing (the hold & squish is the 2D game)
            Earn(now);
        }

        void Release2D(double now)
        {
            _gestureOn = false;
            _mode = Gesture.None;
            _snd?.Squish.Stop();
            if (_live == null) _touch.Drop(); else _touch.Up();
            double holdMs = now - _holdStart;
            if (_speed.Note(now) >= SquishRules.SpeedTapThreshold && !Achieved("speedTap")) MarkAchievement("speedTap");
            RecordPress(holdMs);
            if (!_angryNow) PayTap(now, holdMs);
            StopEarning();
            _angryNow = false; _holdState = 0;
            if (ReleaseSoundOn) _snd?.Pop();
            if (VibrationOn) _hap?.Release(PokeStrength);
            if (holdMs < SquishRules.HoldAbuseMs && !SquishSquad.App.Tutorial.NoPunish && _abuse.Register(now)) OpenPunishment();
        }

        // ---- anger (2D, 2026-12-19) -------------------------------------------------------------------------------------------
        // the plaque's count: the coins that have landed, less what's being taken back (counted down over CutMs)
        double Shown()
        {
            if (_cutTotal <= 0) return _balance;
            double u = Math.Min(1, (_tk.Now - _cutAt) / CutMs);
            if (u >= 1) { _balance = Math.Max(0, _balance - _cutTotal); _cutTotal = 0; return _balance; }
            return Math.Max(0, _balance - _cutTotal * u);
        }

        // each frame (2D): the rig's hold read after its step while a finger's down (every other frame), an anger when it
        // has broken free, the red flush, the banner, the kick-out
        void TickAnger(double now)
        {
            if (_rig != null && _gestureOn && !_angryNow && _kickAt < 0 && (++_anPoll & 1) == 0)
                NativeRig.AfterStep(_readHold ??= () => { _holdState = _rig != null ? _rig.HoldState() : 0; });
            if (_holdState == 2 && _gestureOn && !_angryNow && _kickAt < 0) Angry(now);
            double t = now - _redAt;
            double r = _kickAt >= 0 ? 1 : t < 0 ? 0 : t < RedInMs ? t / RedInMs : t < RedInMs + RedHoldMs ? 1 : Math.Max(0, 1 - (t - RedInMs - RedHoldMs) / RedOutMs);
            if (r != _redShown && (Math.Abs(r - _redShown) > 0.01 || r == 0 || r == 1))
            {
                _redShown = r;
                _live?.SetTint(Color.Lerp(Color.white, AngryRed, (float)r), 1 + 0.3f * (float)r);
            }
            PlaceBanner(now);
            if (_kickAt >= 0) Kick(now);
        }

        // he's broken free of a finger held on one spot too long: red, a grr, and a share of the visit's coins taken back
        // (SquishAnger.Cuts); past the last share, out
        void Angry(double now)
        {
            _angryNow = true; _holdState = 0;
            StopEarning();   // (what this press banked is paid first: the share is of all of it)
            for (int i = 0; i < FlyN; i++) if (_flyOn[i]) Land(i, now);   // (and the coins still flying land now)
            _snd?.Squish.Stop();
            Snd.Play("squish/angry");
            if (VibrationOn) _hap?.Release(5);
            _redAt = now;
            if (SquishSquad.App.Tutorial.NoPunish) { Banner(now, "GRRR!", "Keep your finger moving!"); return; }   // (the first-run tutorial: nothing taken)
            _angerN++;
            if (_angerN > SquishAnger.Cuts.Length) { StartKick(now); return; }
            double cut = SquishAnger.Cuts[_angerN - 1];
            int take = (int)Math.Min(Math.Floor(_earned), Math.Ceiling(_earned * cut - 1e-9));
            if (take > 0)
            {
                if (_cutTotal > 0) { _balance = Math.Max(0, _balance - _cutTotal); _cutTotal = 0; }
                _earned -= take;
                _cutTotal = take; _cutAt = now;
                if (_visit != null) _visit.Coins -= take;
                else SquishSquad.Backend.OfflineWallet.Spend(take, SquishSquad.Backend.OfflineWallet.Start);
            }
            string share = cut >= 1 ? "ALL" : Math.Round(cut * 100).ToString(System.Globalization.CultureInfo.InvariantCulture) + "%";
            Banner(now, "GRRR! -" + share + " COINS", _angerN == SquishAnger.Cuts.Length ? "Once more and you're out!" : "Don't hold one spot too long!");
        }

        // the banner over the creature: a red sign with the title in red letters and a line under it (drawn when it changes)
        float _bannerW, _bannerH;
        void Banner(double now, string title, string line)
        {
            _angryBanner ??= UiPiece.Create(transform, "angry banner", 60);
            var t = new SquishSquad.Ui.Cards.CardArt.Title(title, 26, "red") { Outline = 3, LetterSpacing = 0.5f };
            var ls = new TextStyle { Font = "Fredoka_700Bold", Size = 14, Color = "#ffffff", Shadows = new[] { new Shadow("#6e0c0c", 0, 1.5f, 0) } };
            float w = (float)Math.Ceiling(Math.Max(t.W, UiSvg.Width(line, ls)) + 44), h = (float)Math.Ceiling(t.H + UiSvg.LineBox(ls) + 20);
            var s = new UiSvg(w, h);
            s.Box(0, 3, w, h - 3, new BoxStyle { Background = "#5a0b0b", Radius = 18 });
            s.Box(0, 0, w, h - 3, new BoxStyle { Gradient = new[] { "#d8322b", "#9c1414" }, Radius = 18, BorderWidth = 2.5f, BorderColor = "#ffd6c8" });
            t.Draw(s, (w - t.W) / 2, 5);
            s.Text(line, 0, 5 + t.H + 1, ls, w, 0.5f);
            _angryBanner.SetSvg(s.Markup, w, h, 6);
            _bannerW = w; _bannerH = h; _bannerAt = now;
        }

        void PlaceBanner(double now)
        {
            if (_angryBanner == null) return;
            double t = now - _bannerAt;
            bool on = t >= 0 && (t < BannerMs || _kickAt >= 0);
            _angryBanner.Visible = on;
            if (!on) return;
            double u = Math.Min(1, t / 260), c = 1.70158, k = 0.6 + 0.4 * (1 + (c + 1) * Math.Pow(u - 1, 3) + c * Math.Pow(u - 1, 2));
            double op = Math.Min(1, t / 120) * (_kickAt >= 0 ? 1 : Math.Min(1, (BannerMs - t) / 300));
            var box = new HudBox((_w - _bannerW) / 2, 62, _bannerW, _bannerH);
            _angryBanner.Transform = About(box, Affine.Rotate(-5 * (1 - u)) * Affine.ScaleBy(k, k));
            _angryBanner.Opacity = (float)op;
        }

        // ---- the kick-out: the screen shakes harder and harder under GET OUT!, then he boots it: it lurches at the player,
        // tipping, as it flashes white; out to the Game Park (MenuScreen opens SquishPick, which says why: SquishAnger)
        bool _kickWhoosh;
        void StartKick(double now)
        {
            _kickAt = now;
            SquishAnger.Start(_key);
            if (_gestureOn) { _gestureOn = false; _mode = Gesture.None; _snd?.Squish.Stop(); if (_live == null) _touch.Drop(); else _touch.Up(); StopEarning(); }
            if (_howTo != null && _howTo.Open) _howTo.Close();
            if (_settingsOpen) SetSettings(false);
            Banner(now, "GET OUT!", "You made " + SquishPick.NameOf(_key) + " really angry!");
            Snd.Play("fail");
            _kickDim = Piece("kick dim", 400, SquishHudArt.Dim(_w, _h, "rgba(160,0,0,0.28)"), new HudBox(0, 0, _w, _h), 0);
            _kickFlash = Piece("kick flash", 401, SquishHudArt.Dim(_w, _h, "#ffffff"), new HudBox(0, 0, _w, _h), 0);
            _kickDim.Opacity = 0; _kickFlash.Opacity = 0;
        }

        void Kick(double now)
        {
            double t = now - _kickAt;
            const double ShakeMs = 800, BootMs = 520;
            float k = UiPiece.PxPerDp;
            double shake = t < ShakeMs ? 2 + 8 * t / ShakeMs : Math.Max(0, 10 * (1 - (t - ShakeMs) / 200));
            var jig = new Vector3((float)(Math.Sin(t * 0.093) * shake * k), (float)(Math.Cos(t * 0.131) * shake * 0.6 * k), 0);
            double u = Math.Max(0, Math.Min(1, (t - ShakeMs) / BootMs)), e = u * u * (3 - 2 * u);
            float sc = (float)(1 + 0.75 * e);
            var q = Quaternion.Euler(0, 0, (float)(-14 * e));
            var mid = new Vector3(_w / 2 * k, -_h / 2 * k, 0);
            transform.localScale = new Vector3(sc, sc, 1);
            transform.localRotation = q;
            transform.localPosition = mid - q * (mid * sc) + jig;
            _kickDim.Opacity = (float)Math.Min(1, t / 250);
            _kickFlash.Opacity = (float)Math.Max(0, Math.Min(1, (t - ShakeMs - 120) / (BootMs - 200)));
            if (!_kickWhoosh && t >= ShakeMs) { _kickWhoosh = true; Snd.Play("whoosh"); if (VibrationOn) _hap?.Release(5); }
            if (t >= KickMs) { KickedOut = true; Exit(); }
        }

        // what the motion (or, in 2D, the hold) banks: the coin ding, the "+N" over the finger, the coins flying
        void Earn(double now)
        {
            foreach (int gain in _earner.NoteMotion(now, BoostOn(now), _boostMult, _coinMultiplier)) Banked(gain, now);
        }

        // (2026-12-15, TUTORIAL_PLAN.md) +1 coin a tap (at most 3 a second), +2 for a hold (~0.5 s, once a press), on top of
        // the rubbing's: banked with it (paid as the finger lifts: StopEarning)
        readonly SquishRules.TapPay _taps = new SquishRules.TapPay();
        void PayHold(double now)
        {
            int n = _taps.Held(now - _holdStart);
            if (n <= 0) return;
            int gain = SquishRules.Scaled(n, BoostOn(now), _boostMult, _coinMultiplier);
            _earner.Accum += gain;
            Banked(gain, now);
        }
        void PayTap(double now, double holdMs)
        {
            int n = _taps.Up(now, holdMs);
            if (n <= 0) return;
            int gain = SquishRules.Scaled(n, BoostOn(now), _boostMult, _coinMultiplier);
            _earner.Accum += gain;
            Banked(gain, now);
        }

        // a gain banked: the coin ding, the "+N" over the finger, the coins flying
        void Banked(int gain, double now)
        {
            {
                _earned += gain;
                Earned?.Invoke(gain);
                if (CoinSoundOn) _snd?.Coin();
                var c = _nextCoin++ % 3;
                _coinAt[c] = _lastTouch;
                if (_coinAmount[c] != gain)
                {
                    _coinAmount[c] = gain;
                    var st = SquishHudArt.Sticker(gain);
                    _stickers[c].SetSvg(st.Markup(), st.W, st.H, 8);
                }
                _coinT[c].SetValue(0);
                Animated.Timing(_coinT[c], new TimingConfig { ToValue = 1, Duration = SquishRules.FloatingCoinMs, Easing = Easing.Bezier(0.25, 0.6, 0.35, 1) }).Start();
                SpawnCoins(gain, new Vector2(_L.Stage.X + _lastTouch.x, _L.Stage.Y + _lastTouch.y), now);
            }
        }

        Vector2 Local(Vector2 p) => new Vector2(p.x - _L.Stage.X, p.y - _L.Stage.Y);
        static Vector2 Centroid(List<Vector2> pts) { var c = Vector2.zero; foreach (var p in pts) c += p; return c / pts.Count; }
        (double x, double y) Ndc(Vector2 local) => (local.x / _L.StageSize * 2 - 1, -(local.y / _L.StageSize * 2 - 1));

        // onPanResponderGrant
        void Grant(List<Vector2> pts, double now)
        {
            _gestureOn = true;
            if (_showHints || !_setHintGone)
            {
                if (_showHints) Animated.Timing(_hintOpacity, new TimingConfig { ToValue = 0, Duration = 300 }).Start(r => { if (r.Finished) _showHints = false; });
                if (_setHintTimer < 0 && !_setHintGone) _setHintTimer = _tk.SetTimeout(DismissSettingsHint, 4000);
            }
            _hadTwo = pts.Count >= 2;
            if (pts.Count >= 2)
            {
                _mode = Gesture.Orbit;
                _lastCentroid = Centroid(pts);
                return;
            }
            _mode = Gesture.Poke;
            if (SquishSoundOn) _snd?.Squish.Start();
            if (VibrationOn) _hap?.Press(PokeStrength);
            var l = Local(pts[0]);
            _lastTouch = l;
            _soundAnchor = l;
            _holdStart = now;
            var (nx, ny) = Ndc(l);
            _toy.PointerDown(nx, ny);
            _taps.Down();
            var r = _nextRipple++ % 3;
            _rippleAt[r] = l;
            _rippleT[r].SetValue(0);
            Animated.Timing(_rippleT[r], new TimingConfig { ToValue = 1, Duration = SquishRules.RippleLifetimeMs, Easing = Easing.Out(Easing.Quad) }).Start();
            _earner.Start(now);
        }

        // onPanResponderMove
        void Move(List<Vector2> pts, double now)
        {
            if (pts.Count >= 2 || _mode == Gesture.Orbit)
            {
                var c = pts.Count >= 2 ? Centroid(pts) : pts[0];
                if (_mode == Gesture.Orbit) _toy.Orbit(c.x - _lastCentroid.x, c.y - _lastCentroid.y);
                _lastCentroid = c;
                return;
            }
            var l = Local(pts[0]);
            if (l == _lastTouch) return;
            _lastTouch = l;
            var (nx, ny) = Ndc(l);
            _toy.PointerMove(nx, ny);
            var a = l - _soundAnchor;
            if (a.x * a.x + a.y * a.y >= SquishRules.SoundMotionDp * SquishRules.SoundMotionDp)
            {
                _soundAnchor = l;
                if (SquishSoundOn) _snd?.Squish.NoteMotion();
                if (VibrationOn) _hap?.Move(PokeStrength);
                Earn(now);
            }
        }

        // onPanResponderRelease
        void Release(double now)
        {
            var mode = _mode;
            bool hadTwo = _hadTwo;
            _gestureOn = false;
            _mode = Gesture.None;
            _hadTwo = false;
            _snd?.Squish.Stop();
            if (mode == Gesture.Orbit || hadTwo)
            {
                _toy.EndOrbit();
                _toy.PointerUp(now);
                StopEarning();
                return;
            }
            var result = _toy.PointerUp(now);
            if (!result.wasPoke) { StopEarning(); return; }
            double holdMs = now - _holdStart;
            if (_speed.Note(now) >= SquishRules.SpeedTapThreshold && !Achieved("speedTap")) MarkAchievement("speedTap");
            RecordPress(holdMs);
            PayTap(now, holdMs);
            StopEarning();
            if (ReleaseSoundOn) _snd?.Pop();
            if (VibrationOn) _hap?.Release(PokeStrength);
            if (holdMs < SquishRules.HoldAbuseMs && !SquishSquad.App.Tutorial.NoPunish && _abuse.Register(now)) OpenPunishment();
        }

        void StopEarning()
        {
            double earned = _earner.Stop();
            if (earned <= 0) return;
            if (_visit != null) _visit.Coins += earned;
            else SquishSquad.Backend.OfflineWallet.Paid(earned);   // (the dev menu offline: Backend/OfflineWallet.cs)
            NoteDaily("earn", earned);
        }

        // ---- the taps on the HUD --------------------------------------------------------------------------------------------
        void Tap(Vector2 p)
        {
            if (!_punishOpen && !_settingsOpen && PopupHit(p)) { SquishSquad.App.DailyPopup.Tap(); return; }
            if (_punishOpen)
            {
                if (_L.PunishButton.Contains(p.x, p.y)) { _punishOpen = false; _abuse.Dismiss(); }
                return;
            }
            if (_settingsOpen)
            {
                var c = _L.Settings;
                if (!c.Contains(p.x, p.y) || _L.CloseX.Contains(p.x, p.y)) { SetSettings(false); return; }
                for (int i = 0; i < 5; i++)
                    if (_L.InSettings($"toggle-{i}-on").Contains(p.x, p.y))
                    {
                        if (i == 0) { SquishSoundOn = !SquishSoundOn; if (!SquishSoundOn) _snd?.Squish.Stop(); }
                        else if (i == 1) CoinSoundOn = !CoinSoundOn;
                        else if (i == 2) ReleaseSoundOn = !ReleaseSoundOn;
                        else if (i == 3) ShowFps = !ShowFps;
                        else VibrationOn = !VibrationOn;
                        return;
                    }
                var sb = _L.InSettings("strength-1");
                if (sb.Contains(p.x, p.y))
                {
                    // five equal segments, gap 4
                    PokeStrength = Mathf.Clamp(1 + (int)((p.x - sb.X) / ((sb.W + 4) / 5)), 1, 5);
                    _toy?.SetPoke(SquishRules.PokeStrengthScales[PokeStrength - 1], PokeOutward);
                    return;
                }
                var db = _L.InSettings("direction-in");
                if (db.Contains(p.x, p.y))
                {
                    PokeOutward = p.x >= db.X + db.W / 2;
                    _toy?.SetPoke(SquishRules.PokeStrengthScales[PokeStrength - 1], PokeOutward);
                }
                return;
            }
            if (_L.Back.Contains(p.x, p.y)) { Leave(); return; }
            if (_L.Gear.Contains(p.x, p.y)) { DismissSettingsHint(); SetSettings(true); return; }
            if (_L.Help.Contains(p.x, p.y)) { OpenHowTo(false); return; }
            if (Boosts) for (int i = 0; i < 3; i++) if (_L.Ads[i].Contains(p.x, p.y)) { AskBoost(i); return; }
        }

        // ---- HOW TO PLAY ------------------------------------------------------------------------------------------------------
        // opened from the "?" (or, `first`, once per device as the screen comes up): a squish going on ends first
        void OpenHowTo(bool first)
        {
            if (_gestureOn) { if (TwoD) Release2D(_tk.Now); else Release(_tk.Now); }
            _hudDown = false;
            if (first) _howTo.FirstTime(); else _howTo.Show();
        }

        // its card's layers as pieces on top of everything (drawn again only when a layer changes: CardPieces); once it has
        // closed, its pieces go and the overlay lets the card go
        void SyncHowTo()
        {
            if (_howTo == null) return;
            if (!_howAsked && _load == null)
            {
                _howAsked = true;
                // (not over the first-run tutorial, nor in the editor's screenshots outside play mode)
                if (Application.isPlaying && !SquishSquad.App.Tutorial.Holding) OpenHowTo(true);
            }
            var c = _howTo.Card;
            if (c != null && c.Shown)
            {
                _howPieces ??= new SquishSquad.Ui.Cards.CardPieces(transform, 300);
                _howCards[0] = c;
                _howPieces.Sync(_howCards);
                _howUp = true;
                return;
            }
            if (_howUp) { _howPieces.Clear(); _howUp = false; }
            if (c != null) _howTo.AddPieces(_howNone);   // (closed: it drops its card)
        }

        // the first finger (or the mouse): just down, down, and where (dp)
        static void Finger(out bool began, out bool held, out Vector2 p)
        {
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                began = t.phase == TouchPhase.Began;
                held = t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled;
                p = Dp(t.position);
            }
            else
            {
                began = Input.GetMouseButtonDown(0);
                held = Input.GetMouseButton(0) || began;
                p = Dp(Input.mousePosition);
            }
        }

        // the first finger while it's up: down, moved, lifted (a tap on its buttons, a swipe turns its pages)
        void HowToInput()
        {
            Finger(out bool began, out bool held, out var p);
            if (!_howDown)
            {
                if (began && held) { _howDown = true; _howAt = p; _howTo.Down(p.x, p.y); }
                return;
            }
            _howAt = p;
            if (held) { _howTo.Move(p.x, p.y); return; }
            _howDown = false;
            _howTo.Up(_howAt.x, _howAt.y);
        }

        // ---- leaving ----------------------------------------------------------------------------------------------------------
        // the back orb, Android's back: asked first; back again closes the ask (stay), or the coins' card (out)
        void Leave()
        {
            if (_kickAt >= 0) return;   // (he's throwing the player out already)
            if (_load != null || SquishSquad.App.Tutorial.BlocksBack) { Exit(); return; }
            if (_gestureOn) { if (TwoD) Release2D(_tk.Now); else Release(_tk.Now); }   // (what the press earned counts)
            _hudDown = false;
            _leave ??= new SquishLeave(_w, _h)
            {
                Won = () => (int)_earned, Out = Exit, Again = () => _earned = 0,   // (Play again: a new count)
                AdsFree = () => SquishSquad.Ui.AdHook.AdsFree(_profile),
                Doubled = n => { SquishSquad.Ui.Cards.AdOffer.Pay?.Invoke(n); _balance += n; },
            };
            _leave.Back();
        }

        // the cards' pieces, over everything (each drawn when its markup changes, else only placed); gone once closed
        void SyncLeave()
        {
            if (_leave == null) return;
            _leaveList.Clear();
            _leave.AddPieces(_leaveList, _tk.Now);
            if (_leaveList.Count == 0)
            {
                if (_leavePieces.Count == 0) return;
                foreach (var u in _leavePieces.Values) Destroy(u.gameObject);
                _leavePieces.Clear();
                return;
            }
            foreach (var u in _leavePieces.Values) u.Visible = false;
            int order = 330;
            foreach (var p in _leaveList)
            {
                if (!_leavePieces.TryGetValue(p.Id, out var u)) _leavePieces[p.Id] = u = UiPiece.Create(transform, p.Id, 0);
                if (p.Solid != null) u.SetColor(p.Solid, p.W, p.H); else u.SetSvg(p.Svg, p.W, p.H, p.Margin);
                u.Transform = p.Transform; u.Opacity = p.Opacity; u.Sweep = p.Sweep; u.Order = order++; u.Visible = true;
            }
        }

        void LeaveInput()
        {
            Finger(out bool began, out bool held, out var p);
            if (!_leaveDown)
            {
                if (began && held) { _leaveDown = true; _leaveAt = p; _leave.Down(p.x, p.y); }
                return;
            }
            if (held) { _leaveAt = p; _leave.Move(p.x, p.y); return; }
            _leaveDown = false;
            _leave.Lift(_leaveAt.x, _leaveAt.y);
        }

        void SetSettings(bool open)
        {
            _settingsOpen = open;
            Animated.Timing(_wheel, new TimingConfig { ToValue = open ? 1 : 0, Duration = 400 }).Start();
        }

        void DismissSettingsHint()
        {
            if (_setHintGone) return;
            _setHintGone = true;
            if (_setHintTimer >= 0) _tk.ClearTimeout(_setHintTimer);
            Animated.Timing(_setHintOpacity, new TimingConfig { ToValue = 0, Duration = 300 }).Start(r => { if (r.Finished) _showSetHint = false; });
        }

        void OpenPunishment()
        {
            _punishOpen = true;
            _punT.SetValue(0);
            Animated.Spring(_punT, new SpringConfig { ToValue = 1, Friction = 5, Tension = 120 }).Start();
        }

        // the visit's clock; kept in its file every 10 s; one of half an hour goes, and the next part begins
        void TickVisit(double ms, double now)
        {
            if (_visit == null) return;
            _visit.Tick(ms, BoostOn(now) ? _boostMult : 1);
            if (now < _keepAt || _gestureOn) return;
            _keepAt = now + 10000;
            if (_visit.Ms >= SquishVisit.PartMs) { _ = _fb.Data.EndVisit(_visit); _visit = _fb.Data.BeginVisit(_uid); }
            else _fb.Data.KeepVisit(_visit);
        }

        // (the app may not come back: what's been earned is in the file, and goes at the next start)
        void OnApplicationPause(bool paused) { if (paused) _fb?.Data.KeepVisit(_visit); }

        void Exit()
        {
            if (_gestureOn) { if (TwoD) Release2D(_tk.Now); else Release(_tk.Now); }
            OnExit?.Invoke();
            _stage?.Dispose();
            _stage = null;
            if (Application.isPlaying) Destroy(gameObject); else DestroyImmediate(gameObject);
        }

        void OnDestroy()
        {
            if (Current == this) Current = null;
            _gone = true;
            if (Online)
            {
                _ = _fb.Data.EndVisit(_visit); _visit = null;   // (its coins: the server checks them)
                _fb.Data.LaterMs = UserData.LaterMsUsual;
                _ = _fb.Data.SendLater();   // (its squishes, daily goals and XP)
            }
            _touch.Drop();
            if (_live != null) { Destroy(_live.gameObject); _live = null; }   // (its rig leaves with it: CreatureView.OnDestroy)
            _stage?.Dispose(); _stage = null; _snd?.Close(); _snd = null; _texts.Clear();
            if (_load != null) SquishSquad.App.ScreenHost.ForgetPictures(SquishSquad.Ui.Screens.LaunchLoading.Dir);
            if (SquishSquad.App.DailyPopup.Claim == _claim) SquishSquad.App.DailyPopup.Claim = null;
        }

        // ---- the profile (App.js's handlers) --------------------------------------------------------------------------------
        bool Online => _fb != null && !string.IsNullOrEmpty(_uid);

        bool Achieved(string key) => _profile.TryGetValue("achievements", out var a) && a is IDictionary<string, object> m && m.TryGetValue(key, out var v) && v is bool b && b;

        void MarkAchievement(string key)
        {
            if (!(_profile.TryGetValue("achievements", out var a) && a is IDictionary<string, object> m)) _profile["achievements"] = m = new Dictionary<string, object>();
            m[key] = true;
            if (Online) Fire(_fb.Data.MarkAchievement(_uid, key), "markAchievement");
        }

        // handleRecordPress: recordPress, then the 'squish' daily challenge
        void RecordPress(double holdMs)
        {
            if (!Online) return;
            _fb.Data.RecordPress(_uid, _creatureId, holdMs);
            NoteDaily("squish", 1);
        }

        // noteDaily -> firestore.js bumpDaily: today's progress (and a squish's XP), the toast for a challenge done
        void NoteDaily(string ev, double n)
        {
            if (!Online) return;
            if (_fb.Data.Feed != null && _fb.Data.Feed.Uid == _uid && _fb.Data.Feed.Current != null) _profile = new Dictionary<string, object>(_fb.Data.Feed.Current);
            // (written, and a challenge it finishes popped up over the game: Screens/Daily/DailyProgress, DailyPopup)
            var bump = SquishSquad.App.DailyProgress.Note(_fb, _uid, _profile, ev, n);
            if (bump == null) return;
            // (the profile snapshot brings this back; until then the next bump builds on it)
            _profile["daily"] = bump.Daily;
            if (bump.Xp > 0) _profile["pxp"] = SquishRules.PxpOf(_profile) + bump.Xp;
        }

        // the all-done pop-up's CLAIM: out of Squish Time; the menu opens Daily Challenges (MenuScreen.OpenDailyIfAsked)
        void ClaimFromPopup()
        {
            SquishSquad.Screens.DailyNotice.ClaimAsked = true;
            Exit();
        }

        static void Fire(Task t, string what) =>
            t?.ContinueWith(x => Debug.LogWarning($"[SquishTime] {what} failed: {x.Exception?.GetBaseException().Message}"), TaskContinuationOptions.OnlyOnFaulted);

        // ---- the note ----------------------------------------------------------------------------------------------------
        void ShowToast(string text, double seconds = 2.2)
        {
            _toast = text;
            _toastUntil = Time.unscaledTimeAsDouble + seconds;
        }

        void OnGUI()
        {
            if (_toast == null || Time.unscaledTimeAsDouble >= _toastUntil) return;
            float u = Screen.height / 384f;
            var box = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(13 * u), alignment = TextAnchor.MiddleCenter, wordWrap = true };
            box.normal.textColor = Color.white;
            GUI.Box(new Rect(Screen.width * 0.2f, Screen.height * 0.82f, Screen.width * 0.6f, Screen.height * 0.1f), _toast, box);
        }

        /// <summary>The toy (tests, CI screenshots: press it through PointerDown / PointerMove / PointerUp).</summary>
        public SquishToy Toy => _toy;
    }
}
