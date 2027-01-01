// The Daily Challenges sheet (2026-12-15 redesign; was src/screens/DailyChallengesSheet.js, REDESIGN_V7/V8), as pure C#:
// over whatever is under it (the menu), a dim and a board: a wooden frame (the planks picture, ink ring, gold studs)
// round a cream paper sheet with a faint candy-stripe grain. Its header: a medal, "Daily Challenges" in gold lettering,
// the time left today, the player's coins and the close button. Under it, side by side, "In Squish Squad" (3 game
// challenges, YOU ARE HERE) and "In the Crib" (3 Crib ones, OPEN CRIB): each row a card with its event's candy badge,
// its title, a candy progress bar and its reward (a coin chip: 100 coins each, Progression.CHALLENGE_COINS), CLAIM
// once done (gold, glowing), a green CLAIMED stamp once claimed. Along the bottom the daily chest: a pip per challenge,
// OPEN once all six are claimed, OPENED after. The content scrolls if it's taller than the board (a short screen).
//
// Claiming (the user's request, 2026-12-15: "a cool animation that adds his coins to the total coins he has"): CLAIM
// (or the chest's OPEN) bursts a ring of coins out of the button; they arc into the coin counter in the header one
// after another, each landing with a ding and a bump of the counter, which counts up by what landed; "+100" floats
// up off the row, the row flashes gold and the CLAIMED stamp thumps onto it. The claim shows at once (the write is
// the host's: DailyWrites); the counter follows the profile's coins once the write comes back, so it never jumps.
//
// Speed (OPTIMIZATION.md): the board, the timer, the counter, the buttons and the coin are each kept markup, made
// again only when what they show changes; everything that moves (the coins, the bursts, the stamp, the pulse) only
// moves. The dim is a solid piece (ScreenPiece.Solid), not a screen-sized SVG.
// The rules and the rows: Progression (src/progression.js), read again every minute. Not ported: the scroll's fling.
using System;
using System.Collections.Generic;
using System.Globalization;
using Facebook.Yoga;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class DailySheetView : IScreenView, IWheel
    {
        public readonly float W, H;
        public Action OnClose, OnOpenCrib, OnClaimChest;
        public Action<string> OnClaim;
        public DailyInfo V { get; private set; }
        public bool ShowBackground;   // (tests: the PageBg Preview.js puts under the sheet)

        IDictionary<string, object> _profile;
        readonly Ticker _t;
        readonly Func<DateTime> _now;
        readonly AnimatedValue _pulse = new AnimatedValue(0);
        readonly Kept _kept = new Kept();
        double _readAt;
        public float ScrollY { get; private set; }

        public DailySheetView(IDictionary<string, object> profile, float w, float h, Ticker ticker, Func<DateTime> now, bool crib = true)
        {
            _profile = profile; W = w; H = h; _t = ticker; _now = now; _crib = crib;
            _boardKey = $"{W}x{H}"; _board = Board; _timer = Timer;
            Audio.Snd.Play("popOpen");
            _openedAt = _t.Now;
            Read();
            Motion.PingPong(_pulse, 800).Start();
        }

        readonly bool _crib;   // opened from the menu (OPEN CRIB), not from the Crib
        // (made once, not every frame: OPTIMIZATION.md, nothing allocated every frame)
        readonly string _boardKey;
        readonly Func<UiSvg> _board, _timer;
        static readonly Func<UiSvg> CoinMake = CoinSvg, BurstMake = Burst, StampMake = Stamp;
        readonly Dictionary<string, string> _claimIds = new Dictionary<string, string>(), _glowIds = new Dictionary<string, string>(), _lipIds = new Dictionary<string, string>();
        string ClaimId(string row) { if (!_claimIds.TryGetValue(row, out var id)) _claimIds[row] = id = "claim-" + row; return id; }
        string GlowId(string row) { if (!_glowIds.TryGetValue(row, out var id)) _glowIds[row] = id = "claim-glow-" + row; return id; }
        string LipId(string button) { if (!_lipIds.TryGetValue(button, out var id)) _lipIds[button] = id = button + "-lip"; return id; }
        /// <summary>A candy button's lip, face and size, made once for the sheet's three kinds (its FaceW / FaceH / H
        /// measure the caption again, a new text style, at each read).</summary>
        sealed class Art { public string Lip, Face; public float FaceW, FaceH, H; }
        static readonly Dictionary<CandyButton, Art> ButtonArt = new Dictionary<CandyButton, Art>();
        static Art ArtOf(CandyButton b)
        {
            if (!ButtonArt.TryGetValue(b, out var a)) ButtonArt[b] = a = new Art { Lip = b.LipSvg(), Face = b.FaceSvg(), FaceW = b.FaceW, FaceH = b.FaceH, H = b.H };
            return a;
        }
        // the counter's pill, made again when its number changes
        string _pillFor, _pillSvg;
        float _pillH;
        int _stage;            // the frames shown so far while opening (0..3)
        readonly double _openedAt;
        double _coins;
        void Read()
        {
            V = Progression.View(_profile, _now());
            _coins = Prof.Num(Prof.Get(_profile, "coins"));
            _readAt = _t.Now; _frames = null; _content = null;
        }

        /// <summary>The profile changed (a claim landed): the rows again.</summary>
        public void SetProfile(IDictionary<string, object> profile) { _profile = profile; Read(); }

        /// <summary>The frames of the scrolled content's parts (content coordinates; tests: DUMP).</summary>
        public Dictionary<string, Frame> Frames => LayoutFrames();

        // ---- the board's box ---------------------------------------------------------------------------------------------
        float BoardX => Math.Max(14, W * 0.035f);
        float BoardW => W - 2 * BoardX;
        const float BoardY = 8;
        float BoardH => H - 2 * BoardY - 4;   // (4: the board's drop under it)
        const float FRAME = 11;                // the wooden frame's width
        float PaperX => BoardX + FRAME;
        float PaperY => BoardY + FRAME;
        float PaperW => BoardW - 2 * FRAME;
        float PaperH => BoardH - 2 * FRAME;
        const float HEAD = 50;                 // the header's height (on the paper, above the scrolling part)
        float VpX => PaperX + 4;
        float VpY => PaperY + HEAD;
        float VpW => PaperW - 8;
        float VpH => PaperH - HEAD - 4;

        // the header's parts (screen dp)
        const float MEDAL = 36;
        float MedalX => PaperX + 12;
        float HeadMidY => PaperY + 6 + 19;
        static (float w, float h)? _titleBox;
        static (float w, float h) TitleBox => _titleBox ??= LetteringSize("Daily Challenges", 22);
        float TitleX => MedalX + MEDAL + 4;
        float CloseX => PaperX + PaperW - 12 - 36;
        float CloseY => HeadMidY - 20;
        const float COIN_PILL_H = 30;
        float CoinPillW { get { Shown(); return _shownW; } }
        static float _minCoinW = -1;
        double _shownVal = double.NaN; string _shownStr; float _shownW;
        /// <summary>The counter's text and the pill's width, made again only when the number changes.</summary>
        string Shown()
        {
            // (while coins land it counts up from where it was in round steps, about a twentieth of the claim: 5 for 100,
            // 25 for 500; each new number is the counter drawn again)
            double c = ShownCoins(out double added), step = 0;
            foreach (var f in _flies) step = Math.Max(step, Step(f.R));
            double v = Math.Max(0, step > 1 && _flies.Count > 0 ? (c - added) + Math.Round(added / step) * step : Math.Floor(c));
            if (v != _shownVal || _shownStr == null)
            {
                _shownVal = v; _shownStr = CoinsStr(v);
                if (_minCoinW < 0) _minCoinW = W("000,000", CoinText);
                _shownW = 46 + Math.Max(_minCoinW, W(_shownStr, CoinText));
            }
            return _shownStr;
        }
        float CoinPillX => CloseX - 12 - CoinPillW;
        float CoinPillY => HeadMidY - COIN_PILL_H / 2;
        /// <summary>Where the flying coins land: the middle of the counter's coin.</summary>
        (float x, float y) CoinTarget => (CoinPillX + 13, HeadMidY);

        // ---- the styles ----------------------------------------------------------------------------------------------------
        static readonly TextStyle TimerText = T(Heavy, 11, "#8a5a2a");
        static readonly TextStyle CoinText = T(Kit.Display, 17, "#ffffff", 0.3f, 0, new[] { new Shadow("#8a4a06", 0, 1.6f, 0), new Shadow("#8a4a06", 1.1f, 0, 0), new Shadow("#8a4a06", -1.1f, 0, 0), new Shadow("#8a4a06", 0, -1.1f, 0) });
        static readonly TextStyle SectionTitle = T(Kit.Display, 15, "#7a3d0c", 0.2f);
        static readonly TextStyle HereText = T(Black, 9, "#ffffff", 0.8f);
        static readonly TextStyle RowTitle = T(Heavy, 13, "#5b3418", 0, 16);
        static readonly TextStyle RowTitleDone = T(Heavy, 13, "#5d8a4a", 0, 16);
        static readonly TextStyle BarLabel = T(Black, 11, "#a0703e");
        static readonly TextStyle BarLabelDone = T(Black, 11, "#3f9a3a");
        static readonly TextStyle XpText = T(Black, 10, "#b8641c");
        static readonly TextStyle RewardText = T(Kit.Display, 14, "#b35a00");
        static readonly TextStyle StampText = T(Black, 9, "#2f8a2c", 0.6f);
        static readonly TextStyle ChestText = T(Black, 12, "#7a3d00", 0, 15);
        static readonly TextStyle ChestCount = T(Kit.Display, 15, "#9c4d06");
        static readonly TextStyle DoneText = T(Black, 11, "#17652f", 0.5f);
        static readonly TextStyle FloatText = T(Kit.Display, 22, "#ffffff", 0.5f, 0, new[] { new Shadow("#9c4d06", 0, 2.2f, 0), new Shadow("#9c4d06", 1.6f, 0, 0), new Shadow("#9c4d06", -1.6f, 0, 0), new Shadow("#9c4d06", 0, -1.6f, 0), new Shadow("#9c4d06", 1.2f, 1.2f, 0), new Shadow("#9c4d06", -1.2f, 1.2f, 0) });

        static readonly CandyButton ClaimB = new CandyButton("CLAIM", "gold", "xs", 13);
        static readonly CandyButton OpenCrib = new CandyButton("OPEN CRIB", "blue", "xs", 11);
        static readonly CandyButton OpenChest = new CandyButton("OPEN", "pink", "sm", 13);
        string ChestLine => $"Claim all {V.Total} to open the daily chest · +{Prof.JsStr(V.ChestReward)} coins + {Prof.JsStr(V.ChestXp)} XP + your streak reward";
        static string CoinsStr(double v) => Math.Max(0, Math.Floor(v)).ToString("#,0", CultureInfo.InvariantCulture);

        // each challenge's badge: its colour and icon (24 x 24 strokes)
        static readonly Dictionary<string, (string[] fill, string d)> EVENT = new Dictionary<string, (string[], string)>
        {
            ["squish"] = (new[] { "#ffc4dc", "#ff7aac", "#e2477f" }, "M12 2.8v6.4 M9 6.4l3 3 3-3 M4 17.2c0-2.7 3.6-4.6 8-4.6s8 1.9 8 4.6-3.6 3.6-8 3.6-8-.9-8-3.6Z"),
            ["earn"] = (new[] { "#fff3b0", "#ffd24a", "#f2a01e" }, "M4 7.5a8 3 0 1 0 16 0a8 3 0 1 0-16 0Z M4 7.5v4.5c0 1.7 3.6 3 8 3s8-1.3 8-3V7.5 M4 12v4.5c0 1.7 3.6 3 8 3s8-1.3 8-3V12"),
            ["ad"] = (new[] { "#e2d0ff", "#a982ff", "#7650e0" }, "M8.5 5.5v13l10-6.5Z"),
            ["bath"] = (new[] { "#c2f0ff", "#4cc6f6", "#1a8cd0" }, "M12 3.5c-3.8 4.6-5.8 7.8-5.8 10.6a5.8 5.8 0 0 0 11.6 0c0-2.8-2-6-5.8-10.6Z M9.5 14.5a2.6 2.6 0 0 0 2.4 2.6"),
            ["feed"] = (new[] { "#ffcabc", "#ff7d62", "#d8452e" }, "M12 8c-2-1.4-7-1.6-7 3.8 0 4.6 3.3 8.7 7 8.7s7-4.1 7-8.7C19 6.4 14 6.6 12 8Z M12 8c0-2.2.9-3.8 3-4.6"),
            ["sleep"] = (new[] { "#d6dcff", "#7f8cff", "#4b56d8" }, "M19.5 14.6A8 8 0 1 1 9.4 4.5a6.4 6.4 0 0 0 10.1 10.1Z"),
            ["dance"] = (new[] { "#ffd0f6", "#e26ad8", "#a83ab4" }, "M9 17.5V5.5l11-2V15 M3 17.5a3 3 0 1 0 6 0a3 3 0 1 0-6 0Z M14 15a3 3 0 1 0 6 0a3 3 0 1 0-6 0Z"),
            ["tv"] = (new[] { "#c4fff2", "#40dac2", "#12a690" }, "M3.5 7.5h17v11.5h-17Z M8.5 3.5l3.5 4 3.5-4"),
            ["play"] = (new[] { "#d6f8b0", "#80d850", "#44a422" }, "M12 3.5a8.5 8.5 0 1 0 0 17a8.5 8.5 0 1 0 0-17Z M6.2 5.8c2.6 3.4 2.6 9 0 12.4 M17.8 5.8c-2.6 3.4-2.6 9 0 12.4"),
        };
        const string GAME_D = "M6.5 8.5h11a4 4 0 0 1 3.9 4.8l-.8 3.9a2.4 2.4 0 0 1-4.1 1.1l-2-2.3h-5l-2 2.3a2.4 2.4 0 0 1-4.1-1.1l-.8-3.9a4 4 0 0 1 3.9-4.8Z M8 11.5v3 M6.5 13h3 M15.5 12h.01 M17.5 14h.01";
        const string HOUSE_D = "M3.5 11 12 4l8.5 7 M5.5 9.5V20h13V9.5 M10 20v-5h4v5";
        const string CLOCK_D = "M12 3.5a8.5 8.5 0 1 0 0 17a8.5 8.5 0 1 0 0-17Z M12 7.5V12l3 2";
        const string CHECK_D = "M5.5 12.5l4.2 4.2 8.8-9.2";
        const string TARGET_D = "M12 3.5a8.5 8.5 0 1 0 0 17a8.5 8.5 0 1 0 0-17Z M12 7.5a4.5 4.5 0 1 0 0 9a4.5 4.5 0 1 0 0-9Z M12 11.2a.8.8 0 1 0 0 1.6a.8.8 0 1 0 0-1.6Z";

        // ---- layout of the scrolling content (content coordinates: 0, 0 its top-left) ----------------------------------
        const float ROW_IC = 38, RIGHT_W = 78, PIP = 18;
        Dictionary<string, Frame> _frames;
        float _contentH;

        Dictionary<string, Frame> LayoutFrames()
        {
            if (_frames != null) return _frames;
            var root = new FlexNode("content").Width(VpW).MinH(VpH).PadH(10).Padding(YGEdge.Top, 2).Padding(YGEdge.Bottom, 6).Gap(9);
            var cols = root.Add(new FlexNode("cols").Row().Gap(14));
            Section(cols, "game", "In Squish Squad", V.Game, _crib ? "here" : null);
            Section(cols, "crib", "In the Crib", V.Crib, _crib ? "crib" : "here");
            var chest = root.Add(new FlexNode("chest").MarginAuto(YGEdge.Top).Row().AlignItems(YGAlign.Center).Gap(12).PadH(12).PadV(7).Border(2));
            chest.Add(FlexX.Box("chestIcon", 46, 40));
            var cc = chest.Add(new FlexNode("chestCol").Flex(1).MinW(0).Gap(6));
            cc.Add(FlexX.Para("chestText", new TextFlow(ChestLine, ChestText)));
            var pips = cc.Add(new FlexNode("pips").Row().AlignItems(YGAlign.Center).Gap(6));
            for (int i = 0; i < V.Total; i++) pips.Add(FlexX.Box("pip" + i, PIP, PIP));
            if (V.ChestReady && !_chestClaiming) chest.Add(FlexX.Box("open", OpenChest.FaceW, OpenChest.H));
            else if (V.ChestDone || _chestClaiming) chest.Add(new FlexNode("opened").PadH(12).PadV(5).Border(1.5f)).Add(FlexX.Txt("openedText", "OPENED", DoneText));
            else chest.Add(FlexX.Txt("chestCount", $"{ClaimedN}/{V.Total}", ChestCount));
            root.Layout(VpW, float.NaN);
            var f = new Dictionary<string, Frame>();
            root.Walk(n => f[n.Name] = n.Frame);
            _contentH = root.Frame.H;
            return _frames = f;
        }

        void Section(FlexNode cols, string id, string title, List<DailyRow> rows, string right)
        {
            var s = cols.Add(new FlexNode(id).Flex(1).MinW(0).Gap(6));
            var head = s.Add(new FlexNode(id + "-head").Row().AlignItems(YGAlign.Center).Gap(7).Height(26));
            head.Add(FlexX.Box(id + "-ic", 24, 24));
            head.Add(FlexX.Txt(id + "-title", title, SectionTitle));
            head.Add(new FlexNode(id + "-gap").Flex(1));
            if (right == "here") head.Add(FlexX.Box(id + "-here", W("YOU ARE HERE", HereText) + 16, 18));
            else if (right == "crib") head.Add(FlexX.Box(id + "-crib", OpenCrib.FaceW, OpenCrib.H));
            foreach (var r in rows)
            {
                var row = s.Add(new FlexNode("row-" + r.Id).Row().AlignItems(YGAlign.Center).Gap(9).PadV(6).Padding(YGEdge.Left, 8).Padding(YGEdge.Right, 6).Border(2).MinH(54));
                row.Add(FlexX.Box("ic-" + r.Id, ROW_IC, ROW_IC));
                var main = row.Add(new FlexNode("main-" + r.Id).Flex(1).MinW(0).Gap(6));
                main.Add(FlexX.Para("title-" + r.Id, new TextFlow(r.Title, RowTitle)));
                var br = main.Add(new FlexNode("barRow-" + r.Id).Row().AlignItems(YGAlign.Center).Gap(7));
                br.Add(new FlexNode("bar-" + r.Id).Flex(1).Height(12));
                br.Add(FlexX.Txt("label-" + r.Id, r.Label, BarLabel));
                if (!IsClaimed(r)) br.Add(FlexX.Box("xp-" + r.Id, W($"+{Prof.JsStr(r.Xp)} XP", XpText) + 10, 16));
                var rc = row.Add(new FlexNode("reward-" + r.Id).Width(RIGHT_W).AlignItems(YGAlign.Center).Justify(YGJustify.Center));
                if (IsClaimed(r)) rc.Add(FlexX.Box("stamp-" + r.Id, 34, 34).Margin(YGEdge.Bottom, 8));
                else if (r.Claimable) rc.Add(FlexX.Box("claim-" + r.Id, ClaimB.FaceW, ClaimB.H));
                else rc.Add(FlexX.Box("pill-" + r.Id, RewardPillW(r), 26));
            }
        }

        static float RewardPillW(DailyRow r) => 30 + W(Prof.JsStr(r.Reward), RewardText);

        // claimed, or claimed here and on its way to the profile
        bool IsClaimed(DailyRow r) => r.Claimed || _claiming.Contains(r.Id);
        int ClaimedN { get { int n = 0; foreach (var r in V.Game) if (IsClaimed(r)) n++; foreach (var r in V.Crib) if (IsClaimed(r)) n++; return n; } }

        public void Wheel(float x, float y, float dy)
        {
            if (!InBoard(x, y)) return;
            float s = Math.Max(0, Math.Min(ScrollMax, ScrollY + dy));
            if (s != ScrollY) { ScrollY = s; _content = null; }
        }

        public float ScrollMax { get { LayoutFrames(); return Math.Max(0, _contentH - VpH); } }

        // ---- the pointer ---------------------------------------------------------------------------------------------
        string _pressed, _downId;   // what's drawn held (only while the finger stays on it), what the press began on
        bool _down, _dragging;
        float _y0, _scroll0;
        public void Down(float x, float y) { _down = true; _dragging = false; _y0 = y; _scroll0 = ScrollY; _downId = _pressed = Hit(x, y); }
        public void Move(float x, float y)
        {
            if (!_down) return;
            if (!_dragging && ScrollMax > 0 && Math.Abs(y - _y0) > 8 && InViewport(x, _y0)) { _dragging = true; _pressed = null; }
            if (!_dragging) _pressed = Hit(x, y) == _downId ? _downId : null;
            if (_dragging) { float s = Math.Max(0, Math.Min(ScrollMax, _scroll0 - (y - _y0))); if (s != ScrollY) { ScrollY = s; _content = null; } }
        }
        public void Up(float x, float y)
        {
            if (!_down) return;
            _down = false;
            if (_dragging) return;
            var h = Hit(x, y);
            var p = _downId;
            _pressed = _downId = null;
            if (h == null || h != p) return;
            Audio.Snd.Play(h == "close" || h == "scrim" ? "sfx/back" : "tap");
            if (h == "close" || h == "scrim") OnClose?.Invoke();
            else if (h == "crib") OnOpenCrib?.Invoke();
            else if (h == "open") ClaimChest();
            else if (h.StartsWith("claim-")) Claim(h.Substring(6));
        }

        /// <summary>The middle of a part of the scrolled content on screen ("claim-g_squish", "open"...), or null (tests).</summary>
        public (float x, float y)? Center(string part)
        {
            if (!LayoutFrames().TryGetValue(part, out var f)) return null;
            return (VpX + f.X + f.W / 2, VpY - ScrollY + f.Y + f.H / 2);
        }

        /// <summary>Where a part is, screen dp (x, y, w, h; the first-run tutorial's step 8 lights it): "board", "close",
        /// "game" / "crib" (a column), "row" (the first challenge), "chest" (the chest's strip); null: none.</summary>
        public (float x, float y, float w, float h)? BoxOf(string part)
        {
            if (part == "board") return (BoardX, BoardY, BoardW, BoardH);
            if (part == "close") return (CloseX, CloseY, 36, 40);
            string key = part == "row" ? (V.Game.Count > 0 ? "row-" + V.Game[0].Id : null) : part;
            if (key == null || !LayoutFrames().TryGetValue(key, out var f)) return null;
            return (VpX + f.X, VpY - ScrollY + f.Y, f.W, f.H);
        }

        bool InBoard(float x, float y) => x >= BoardX && x < BoardX + BoardW && y >= BoardY && y < BoardY + BoardH;
        bool InViewport(float x, float y) => x >= VpX && x < VpX + VpW && y >= VpY && y < VpY + VpH;

        string Hit(float x, float y)
        {
            if (!InBoard(x, y)) return "scrim";
            if (x >= CloseX - 8 && x < CloseX + 44 && y >= CloseY - 8 && y < CloseY + 48) return "close";
            if (!InViewport(x, y)) return null;
            var f = LayoutFrames();
            float cx = x - VpX, cy = y - VpY + ScrollY;
            foreach (var kv in f)
            {
                if (!(kv.Key == "crib-crib" || kv.Key == "open" || kv.Key.StartsWith("claim-"))) continue;
                var r = kv.Value;
                const float slop = 4;
                if (cx >= r.X - slop && cx < r.Right + slop && cy >= r.Y - slop && cy < r.Bottom + slop)
                    return kv.Key == "crib-crib" ? "crib" : kv.Key;
            }
            return null;
        }

        // ---- claiming: the coins' flight ----------------------------------------------------------------------------------
        // A claim's coins: COINS of them burst out of the button (BURST ms, each to its own place on a ring), then fly
        // one after another (STAGGER ms apart, FLIGHT ms each) along an arc into the counter's coin.
        sealed class Fly
        {
            public string Id, Float; public double R, T0; public float X0, Y0; public bool Chest; public int Landed, Slot;
            public string FloatSvg; public float FloatW, FloatH;
        }
        // (the pieces a claim moves have ids by its slot, made once: a coin's UiPiece is drawn once and used again by
        // the next claim in that slot)
        const int SLOTS = 4;
        static readonly string[][] CoinIds = MakeIds("coin", COINS_MAX);
        static readonly string[][] FxIds = MakeIds("fx", 4);   // burst, float, flash, stamp
        const int COINS_MAX = 10;
        static string[][] MakeIds(string pre, int n)
        {
            var a = new string[SLOTS][];
            for (int s = 0; s < SLOTS; s++) { a[s] = new string[n]; for (int i = 0; i < n; i++) a[s][i] = $"{pre}{s}-{i}"; }
            return a;
        }
        readonly List<Fly> _flies = new List<Fly>();
        readonly HashSet<string> _claiming = new HashSet<string>();   // claimed here, not in the profile yet
        bool _chestClaiming;
        const int COINS = COINS_MAX;
        const double BURST = 220, STAGGER = 55, FLIGHT = 520, STAMP_AT = 120, STAMP_MS = 320, FLOAT_MS = 1100, KEEP_UNSEEN = 6000;
        static double LandAt(int i) => BURST + i * STAGGER + FLIGHT;

        void Claim(string id)
        {
            DailyRow row = null;
            foreach (var r in V.Game) if (r.Id == id) row = r;
            foreach (var r in V.Crib) if (r.Id == id) row = r;
            if (row == null || !row.Claimable || _claiming.Contains(id)) return;
            var f = LayoutFrames();
            if (!f.TryGetValue("claim-" + id, out var bf)) return;
            _claiming.Add(id);
            Start(id, row.Reward, VpX + bf.X + bf.W / 2, VpY - ScrollY + bf.Y + bf.H / 2, false);
            OnClaim?.Invoke(id);
        }

        void ClaimChest()
        {
            if (_chestClaiming) return;
            var c = Progression.ClaimChest(_profile, V.Date);
            if (c == null) return;
            var f = LayoutFrames();
            if (!f.TryGetValue("open", out var bf)) return;
            double coins = c.Coins + (c.Reward != null && c.Reward.Kind == "coins" ? c.Reward.Amount : 0);
            _chestClaiming = true;
            Start("chest", coins, VpX + bf.X + bf.W / 2, VpY - ScrollY + bf.Y + bf.H / 2, true);
            OnClaimChest?.Invoke();
        }

        void Start(string id, double reward, float x, float y, bool chest)
        {
            int slot = 0;
            for (; slot < SLOTS; slot++) { bool used = false; foreach (var o in _flies) if (o.Slot == slot) used = true; if (!used) break; }
            var fl = new Fly { Id = id, R = reward, T0 = _t.Now, X0 = x, Y0 = y, Chest = chest, Slot = slot % SLOTS, Float = "+" + Prof.JsStr(reward) };
            var (fs, fw, fh) = _kept.Get("float" + fl.Float, "1", () => { var u = new UiSvg(W(fl.Float, FloatText) + 4, LH(FloatText) + 4); u.Text(fl.Float, 2, 2, FloatText); return u; });
            fl.FloatSvg = fs; fl.FloatW = fw; fl.FloatH = fh;
            _flies.Add(fl);
            _frames = null; _content = null;
            Audio.Snd.Play(chest ? "sfx/claim" : "meta/dailyClaim");
            Audio.Snd.Play("coinShower", 120, null, 0.7);
            Audio.Snd.Haptic("success");
        }

        /// <summary>How much of a claim's coins have reached the counter (0..1): each coin's share rolls onto the
        /// number over ROLL ms after it lands.</summary>
        static double LandedPart(Fly f, double now)
        {
            double n = 0;
            for (int i = 0; i < COINS; i++) n += Math.Max(0, Math.Min(1, (now - f.T0 - LandAt(i)) / ROLL));
            return n / COINS;
        }
        static int LandedCoins(Fly f, double now) { int n = 0; for (int i = 0; i < COINS; i++) if (now - f.T0 >= LandAt(i)) n++; return n; }
        const double ROLL = 110;

        bool Reflected(Fly f)
        {
            if (f.Chest) return V.ChestDone;
            foreach (var r in V.Game) if (r.Id == f.Id) return r.Claimed;
            foreach (var r in V.Crib) if (r.Id == f.Id) return r.Claimed;
            return false;
        }

        /// <summary>The counter's number: the profile's coins, less what's still in the air of claims the profile has
        /// (the write came back), plus what's landed of claims it hasn't yet.</summary>
        double ShownCoins(out double added)
        {
            double c = _coins, now = _t.Now;
            added = 0;
            foreach (var f in _flies)
            {
                double landed = LandedPart(f, now);
                c += Reflected(f) ? -(1 - landed) * f.R : landed * f.R;
                added += landed * f.R;
            }
            return c;
        }

        /// <summary>The counter's step while a claim of r coins lands: the biggest of 50, 25, 10, 5 that is at most a
        /// twentieth of it and goes into it (5 for 100, 25 for 500), else 1.</summary>
        static double Step(double r)
        {
            foreach (double s in Steps) if (s <= r / (COINS * 2) && r % s == 0) return s;
            return 1;
        }
        static readonly double[] Steps = { 50, 25, 10, 5 };

        // each frame: the landings' dings, and the claims that are over (landed, and in the profile or given up on)
        void TickFlies()
        {
            double now = _t.Now;
            for (int k = _flies.Count - 1; k >= 0; k--)
            {
                var f = _flies[k];
                int landed = LandedCoins(f, now);
                for (int i = f.Landed; i < landed; i++) if (i % 2 == 0) Audio.Snd.Play("coin", 0, 1 + i * 0.05);
                if (landed > f.Landed && landed == COINS) Audio.Snd.Haptic("light");
                f.Landed = landed;
                double age = now - f.T0;
                bool reflected = Reflected(f);
                if (age >= LandAt(COINS - 1) + ROLL + 400 && age >= FLOAT_MS && (reflected || age >= KEEP_UNSEEN))
                {
                    _flies.RemoveAt(k);
                    // (a claim the profile never showed: the write failed; the row is as the profile has it)
                    if (f.Chest) _chestClaiming = false; else _claiming.Remove(f.Id);
                    _frames = null; _content = null;
                }
            }
            // a claim the profile has now: no longer ours to show (the rows draw it from the profile)
            foreach (var r in V.Game) if (r.Claimed && _claiming.Contains(r.Id) && !Flying(r.Id)) { _claiming.Remove(r.Id); }
            foreach (var r in V.Crib) if (r.Claimed && _claiming.Contains(r.Id) && !Flying(r.Id)) { _claiming.Remove(r.Id); }
        }

        bool Flying(string id) { foreach (var f in _flies) if (f.Id == id) return true; return false; }
        // the stamp is still thumping down on this row (the content leaves it out meanwhile)
        bool Stamping(string id) { double now = _t.Now; foreach (var f in _flies) if (f.Id == id && now - f.T0 < STAMP_AT + STAMP_MS) return true; return false; }

        // ---- the pieces --------------------------------------------------------------------------------------------------
        string _content, _contentStamps;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>();

        public List<ScreenPiece> Pieces()
        {
            if (_t.Now - _readAt >= 60000) Read();
            TickFlies();
            var f = LayoutFrames();
            var list = new List<ScreenPiece>(32);
            double now = _t.Now;
            // (opening, its pictures come a few a frame while it fades in, OPTIMIZATION.md: the dim and the board, then
            // the content, then the header's counter, timer and close, then the buttons)
            int stage = _stage < 3 ? _stage++ : 3;
            // the sheet coming in: the dim fades, the board springs up from 92 %
            double tin = Math.Min(1, (now - _openedAt) / 260);
            float pop = (float)(0.92 + 0.08 * BackOut(tin));
            var pin = About(W, H, Affine.ScaleBy(pop, pop));
            float fade = (float)Math.Min(1, tin * 1.6);
            if (ShowBackground) list.Add(Piece("bg", PageBg(W, H), W, H, 0, 0, 1, null, 0));
            list.Add(new ScreenPiece { Id = "scrim", Solid = "rgba(40,18,4,0.62)", W = W, H = H, Margin = 0, Opacity = fade });
            list.Add(Placed(_kept.Piece("board", _boardKey, _board, 0, 0, fade, null, 0), pin));
            // the content, clipped to the paper and scrolled (drawn again when it scrolls, or a row changes)
            if (stage < 1) return list;
            string stamps = StampingKey();
            if (_contentStamps != stamps) { _contentStamps = stamps; _content = null; }
            list.Add(Placed(Piece("content", _content ??= Content(f), VpW, VpH, VpX, VpY, fade, null, 0), pin));
            if (stage < 2) return list;
            var timer = _kept.Get("timer", V.ResetIn, _timer);
            if (TitleX + TitleBox.w + 6 + timer.w < CoinPillX - 8) list.Add(Placed(Piece("timer", timer.svg, timer.w, timer.h, TitleX + TitleBox.w + 6, HeadMidY - 12, fade), pin));
            float sy = VpY - ScrollY;
            // a claimed row flashes gold
            foreach (var fl in _flies)
                if (!fl.Chest && f.TryGetValue("row-" + fl.Id, out var rf))
                {
                    double a = (now - fl.T0) / 700;
                    if (a < 1) list.Add(Placed(_kept.Piece(FxIds[fl.Slot][2], fl.Id, () => Flash(rf.W, rf.H), VpX + rf.X, sy + rf.Y, (float)(0.85 * (1 - a) * (1 - a)), null, 10), pin));
                }
            // the buttons over it (held, they shrink to 92 % about their middle, as the menu's Level crest does); a
            // claimable one glows and breathes
            if (stage >= 3 && f.TryGetValue("crib-crib", out var cf)) Button(list, "crib", OpenCrib, cf, sy, 0, pin);
            if (stage >= 3) foreach (var r in V.Game) ClaimButton(list, r, f, sy, pin);
            if (stage >= 3) foreach (var r in V.Crib) ClaimButton(list, r, f, sy, pin);
            if (stage >= 3 && f.TryGetValue("open", out var of))
            {
                var oa = ArtOf(OpenChest);
                list.Add(Placed(Piece("open-glow", Glow(oa.FaceW, oa.FaceH, 999, 12), oa.FaceW + 24, oa.FaceH + 24, VpX + of.X - 12, sy + of.Y - 12, 0.55f + 0.45f * (float)_pulse.GetValue(), null, 0), pin));
                Button(list, "open", OpenChest, of, sy, _pulse.GetValue() * 0.05, pin);
            }
            // the CLAIMED stamp thumping down on a row just claimed
            foreach (var fl in _flies)
            {
                if (fl.Chest || !f.TryGetValue("stamp-" + fl.Id, out var stf)) continue;
                double a = (now - fl.T0 - STAMP_AT) / STAMP_MS;
                if (a < 0 || a >= 1) continue;
                double k = 1 + 1.4 * Math.Pow(1 - a, 3) - 0.12 * Math.Sin(a * Math.PI);
                var stamp = _kept.Piece(FxIds[fl.Slot][3], "1", StampMake, VpX + stf.X, sy + stf.Y, (float)Math.Min(1, a * 3), About(34, 34, Affine.ScaleBy(k, k)), 4);
                list.Add(Placed(stamp, pin));
            }
            // the header's counter and close
            float bump = 0;
            foreach (var fl in _flies)
                for (int i = 0; i < COINS; i++)
                {
                    double since = now - fl.T0 - LandAt(i);
                    if (since >= 0 && since < 260) bump = Math.Max(bump, (float)(0.16 * Math.Exp(-since / 90)));
                }
            string shown = Shown();
            float cpw = _shownW;
            if (!ReferenceEquals(_pillFor, shown)) { var u = CoinPill(shown, cpw); _pillFor = shown; _pillSvg = u.Markup; _pillH = u.H; }
            list.Add(Placed(Piece("coins", _pillSvg, cpw, _pillH, CoinPillX, CoinPillY, fade, About(cpw, COIN_PILL_H, Affine.ScaleBy(1 + bump, 1 + bump))), pin));
            list.Add(Placed(Piece("close", Xml("round-close"), 36, 40, CloseX, CloseY, fade, Shrink(_pressed == "close", 36, 40), 12), pin));
            // the claims' bursts, "+500"s and coins, on top
            foreach (var fl in _flies) FlyPieces(list, fl, now);
            Warm(list, now);
            return list;
        }

        // The first claim's pieces drawn ahead, unseen, one a frame once the sheet is up (OPTIMIZATION.md: not a dozen
        // new pictures in the frame CLAIM is pressed): slot 0's coins, its burst, its "+100" and the stamp. Each is listed
        // once, off the screen at opacity 0; ScreenHost then hides it and keeps its picture for the claim.
        int _warmed;
        const int WARM_N = COINS_MAX + 3;
        void Warm(List<ScreenPiece> list, double now)
        {
            if (_warmed >= WARM_N || _flies.Count > 0 || now - _openedAt < 500) return;
            int k = _warmed++;
            if (k < COINS_MAX) list.Add(_kept.Piece(CoinIds[0][k], "1", CoinMake, -200, -200, 0));
            else if (k == COINS_MAX) list.Add(_kept.Piece(FxIds[0][0], "1", BurstMake, -200, -200, 0));
            else if (k == COINS_MAX + 1) list.Add(_kept.Piece(FxIds[0][3], "1", StampMake, -200, -200, 0));
            else
            {
                string txt = "+" + Prof.JsStr(Progression.CHALLENGE_COINS);
                var (fs, fw, fh) = _kept.Get("float" + txt, "1", () => { var u = new UiSvg(W(txt, FloatText) + 4, LH(FloatText) + 4); u.Text(txt, 2, 2, FloatText); return u; });
                list.Add(Piece(FxIds[0][1], fs, fw, fh, -200, -200, 0));
            }
        }

        static ScreenPiece Placed(ScreenPiece p, Affine pin) { p.Transform = pin * p.Transform; return p; }
        static double BackOut(double t) { const double s = 1.70158; t -= 1; return t * t * ((s + 1) * t + s) + 1; }

        string StampingKey()
        {
            if (_flies.Count == 0) return "";
            var sb = new System.Text.StringBuilder();
            foreach (var fl in _flies) if (Stamping(fl.Id)) sb.Append(fl.Id).Append(',');
            return sb.ToString();
        }

        void ClaimButton(List<ScreenPiece> list, DailyRow r, Dictionary<string, Frame> f, float sy, Affine pin)
        {
            if (!f.TryGetValue(ClaimId(r.Id), out var bf)) return;
            float glow = 0.5f + 0.5f * (float)_pulse.GetValue();
            var ca = ArtOf(ClaimB);
            list.Add(Placed(Piece(GlowId(r.Id), Glow(ca.FaceW, ca.FaceH, 999, 10), ca.FaceW + 20, ca.FaceH + 20, VpX + bf.X - 10, sy + bf.Y - 10, glow, null, 0), pin));
            Button(list, ClaimId(r.Id), ClaimB, bf, sy, _pulse.GetValue() * 0.05, pin);
        }

        void Button(List<ScreenPiece> list, string id, CandyButton b, Frame at, float sy, double pulse, Affine pin)
        {
            // (held: the whole button, its lip, face and caption, shrinks to 92 % about its middle)
            var a = ArtOf(b);
            var p = About(a.FaceW, a.H, Affine.ScaleBy(1 + pulse, 1 + pulse)) * Shrink(_pressed == id, a.FaceW, a.H);
            list.Add(Placed(Piece(LipId(id), a.Lip, a.FaceW, a.H, VpX + at.X, sy + at.Y, 1, p), pin));
            list.Add(Placed(Piece(id, a.Face, a.FaceW, a.FaceH, VpX + at.X, sy + at.Y, 1, p, 16), pin));
        }

        /// <summary>A held button shrinks to 92 % about the middle of its w x h box, as the menu's Level crest does.</summary>
        static Affine Shrink(bool held, float w, float h) => held ? About(w, h, Affine.ScaleBy(0.92, 0.92)) : Affine.Identity;

        // a claim's burst ring, its "+N" and its coins
        void FlyPieces(List<ScreenPiece> list, Fly fl, double now)
        {
            double age = now - fl.T0;
            // the burst: a ring of gold rays opening out of the button
            if (age < 460)
            {
                double a = age / 460, k = 0.35 + 1.25 * (1 - Math.Pow(1 - a, 3));
                list.Add(_kept.Piece(FxIds[fl.Slot][0], "1", BurstMake, fl.X0 - 60, fl.Y0 - 60, (float)(1 - a * a), About(120, 120, Affine.Rotate(a * 40) * Affine.ScaleBy(k, k)), 4));
            }
            // "+100" rising off the row
            if (age < FLOAT_MS)
            {
                double a = age / FLOAT_MS;
                string svg = fl.FloatSvg; float tw = fl.FloatW, th = fl.FloatH;
                double up = 46 * (1 - Math.Pow(1 - a, 2));
                double sc = a < 0.15 ? 0.6 + 0.4 * BackOut(a / 0.15) : 1;
                float op = (float)(a < 0.7 ? 1 : 1 - (a - 0.7) / 0.3);
                list.Add(Piece(FxIds[fl.Slot][1], svg, tw, th, fl.X0 - tw / 2, (float)(fl.Y0 - th - 14 - up), op, About(tw, th, Affine.ScaleBy(sc, sc)), 6));
            }
            // the coins
            var (tx, ty) = CoinTarget;
            for (int i = 0; i < COINS; i++)
            {
                double land = LandAt(i);
                if (age >= land) continue;
                // where it bursts to: a ring round the button, each coin its own angle
                double ang = -Math.PI / 2 + (i - (COINS - 1) / 2.0) * 0.42 + Math.Sin(i * 12.9898) * 0.15;
                double rad = 34 + (i % 3) * 9;
                double bx = fl.X0 + Math.Cos(ang) * rad * 1.25, by = fl.Y0 + Math.Sin(ang) * rad;
                double x, y, sc, spin;
                double start = BURST + i * STAGGER;
                if (age < BURST)
                {
                    double a = age / BURST, e = 1 - Math.Pow(1 - a, 3);
                    x = fl.X0 + (bx - fl.X0) * e; y = fl.Y0 + (by - fl.Y0) * e;
                    sc = 0.4 + 0.7 * e; spin = 0;
                }
                else if (age < start)
                {
                    // hovering where it burst to, bobbing, until its turn
                    double h = (age - BURST) / 1000;
                    x = bx; y = by + Math.Sin(h * 18 + i) * 1.5; sc = 1.1; spin = 0;
                }
                else
                {
                    // the arc: up and over into the counter, shrinking to the counter's coin
                    double a = (age - start) / FLIGHT, e = a * a * (3 - 2 * a);
                    // (the arc's bend: a little up and across, never off the top of the screen)
                    double cx = bx + (tx - bx) * 0.3, cy = Math.Max(6, Math.Min(by, ty) - 36 - (i % 4) * 8);
                    x = (1 - e) * (1 - e) * bx + 2 * (1 - e) * e * cx + e * e * tx;
                    y = (1 - e) * (1 - e) * by + 2 * (1 - e) * e * cy + e * e * ty;
                    sc = 1.1 - 0.35 * e; spin = a;
                }
                // the coin turning as it flies: squashed across, like a coin seen spinning
                double sx = sc * (0.55 + 0.45 * Math.Abs(Math.Cos((age / 140 + i) * 1.7 + spin * 6)));
                list.Add(_kept.Piece(CoinIds[fl.Slot][i], "1", CoinMake, (float)x - 13, (float)y - 13, 1, About(26, 26, Affine.ScaleBy(sx, sc)), 6));
            }
        }

        // ---- the drawings --------------------------------------------------------------------------------------------
        /// <summary>The board: its drop, the ink ring, the wooden frame (the planks picture, warmed, its bevels and gold
        /// studs), the paper (its grain, the shade along its top), the header's medal, title and the stitched line under
        /// it. Drawn once (kept by the screen's size).</summary>
        UiSvg Board()
        {
            var s = new UiSvg(W, H);
            float x = BoardX, y = BoardY, w = BoardW, h = BoardH;
            const float R = 30;
            // the drop under it, the ink ring
            s.Box(x, y + 6, w, h, new BoxStyle { Radius = R, Background = "rgba(30,12,2,0.45)" });
            s.Box(x, y, w, h, new BoxStyle { Radius = R, Background = "#3f1d08" });
            // the wood: the planks picture clipped to the frame, warmed and shaded top to bottom
            float wx = x + 3, wy = y + 3, ww = w - 6, wh = h - 6;
            var wc = s.NewId("wd");
            s.Def($"<clipPath id=\"{wc}\"><path d=\"{UiSvg.RRect(wx, wy, ww, wh, new[] { R - 3, R - 3, R - 3, R - 3 })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{wc})\"");
            s.Box(wx, wy, ww, wh, new BoxStyle { Background = "#b5743a" });
            s.Image("Screens/img/wood-bg", wx, wy, ww, wh, "xMidYMid slice");
            s.Box(wx, wy, ww, wh, new BoxStyle { Gradient = new[] { "rgba(255,214,150,0.28)", "rgba(160,80,20,0.06)", "rgba(80,30,0,0.32)" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(wx, wy, ww, 2, new BoxStyle { Background = "rgba(255,236,200,0.6)" });
            s.Close();
            // the paper's bevel: a dark groove and a light edge round it
            s.Box(PaperX - 3, PaperY - 3, PaperW + 6, PaperH + 6, new BoxStyle { Radius = 23, Background = "#5a2a0c" });
            s.Box(PaperX - 1, PaperY - 1, PaperW + 2, PaperH + 2, new BoxStyle { Radius = 21, Background = "#ffe9c4" });
            // the gold studs in the frame's corners
            foreach (var (sx, sy) in new[] { (x + 14, y + 14), (x + w - 14, y + 14), (x + 14, y + h - 14), (x + w - 14, y + h - 14) })
            {
                s.Box(sx - 5, sy - 4, 10, 10, new BoxStyle { Radius = 5, Background = "rgba(40,16,2,0.5)" });
                s.Box(sx - 5, sy - 5, 10, 10, new BoxStyle { Radius = 5, Gradient = new[] { "#fff3b0", "#ffc63a", "#c47a12" }, GradientStops = new[] { 0f, 0.5f, 1 }, BorderWidth = 1.2f, BorderColor = "#7a4206" });
                s.Box(sx - 2.5f, sy - 3.4f, 3, 2.4f, new BoxStyle { Radius = 2, Background = "rgba(255,255,255,0.8)" });
            }
            // the paper: cream, a faint candy-stripe grain, the shade along its top
            float px = PaperX, py = PaperY, pw = PaperW, ph = PaperH;
            var pc = s.NewId("pp");
            s.Def($"<clipPath id=\"{pc}\"><path d=\"{UiSvg.RRect(px, py, pw, ph, new[] { 20f, 20, 20, 20 })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{pc})\"");
            s.Box(px, py, pw, ph, new BoxStyle { Gradient = new[] { "#fffaf0", "#fff4e0", "#fbe8c8" }, GradientStops = new[] { 0f, 0.6f, 1 } });
            var grain = new System.Text.StringBuilder();
            const float step = 16, band = 6;
            for (float gx = px - ph; gx < px + pw; gx += step)
                grain.Append($"M{F(gx)} {F(py + ph)} L{F(gx + ph)} {F(py)} L{F(gx + ph + band)} {F(py)} L{F(gx + band)} {F(py + ph)} Z ");
            s.Raw($"<path d=\"{grain}\" fill=\"rgba(226,170,100,0.075)\"/>");
            s.Box(px, py, pw, 12, new BoxStyle { Gradient = new[] { "rgba(120,64,16,0.16)", "rgba(120,64,16,0)" } });
            // the header's band: a warmer strip behind the title, the stitched line under it
            s.Box(px, py, pw, HEAD - 4, new BoxStyle { Gradient = new[] { "rgba(255,214,140,0.35)", "rgba(255,214,140,0)" } });
            s.Raw($"<path d=\"M{F(px + 16)} {F(py + HEAD - 4)} H{F(px + pw - 16)}\" stroke=\"#e2c49c\" stroke-width=\"2\" stroke-dasharray=\"7 5\" stroke-linecap=\"round\" fill=\"none\"/>");
            s.Close();
            // the medal and the title
            Medal(s, MedalX, HeadMidY - MEDAL / 2, MEDAL, new[] { "#fff3b0", "#ffd24a", "#f2a01e" }, TARGET_D);
            Lettering(s, "Daily Challenges", "gold", 22, TitleX, HeadMidY - TitleBox.h / 2);
            return s;
        }

        /// <summary>The time left today: a chip with a clock.</summary>
        UiSvg Timer()
        {
            string txt = $"New in {V.ResetIn}";
            float w = 30 + W(txt, TimerText);
            var s = new UiSvg(w, 24);
            s.Box(0, 0, w, 24, new BoxStyle { Radius = 12, Background = "#f6e4c6", BorderWidth = 1.5f, BorderColor = "#e2c49c" });
            Icon(s, CLOCK_D, 7, 5, 14, "#b8641c", 2.6f, false);
            s.Text(txt, 24, (24 - LH(TimerText)) / 2, TimerText);
            return s;
        }

        /// <summary>The coin counter: a gold pill, the coin over its left end, the number.</summary>
        static UiSvg CoinPill(string shown, float w)
        {
            var s = new UiSvg(w, COIN_PILL_H);
            s.Box(0, 2.5f, w, COIN_PILL_H - 2, new BoxStyle { Radius = 999, Background = "#7a3a06" });
            s.Box(0, 0, w, COIN_PILL_H - 2, new BoxStyle { Radius = 999, Background = "#7a3a06" });
            s.Box(1.8f, 1.8f, w - 3.6f, COIN_PILL_H - 5.6f, new BoxStyle { Radius = 999, Gradient = new[] { "#ffe58a", "#ffc23a", "#ef9512" }, GradientStops = new[] { 0f, 0.55f, 1 } });
            s.Box(10, 4, w - 20, 8, new BoxStyle { Radius = 999, Background = "rgba(255,255,255,0.45)" });
            s.Image(CoinPic, 0, (COIN_PILL_H - 2 - 26) / 2, 26, 26);
            s.Text(shown, 30, (COIN_PILL_H - 2 - LH(CoinText)) / 2, CoinText, w - 30 - 12, 0.5f);
            return s;
        }

        /// <summary>The game's coin (the menu's coin counter, the Shop, PurseFly: the cat coin), 2026-12-15.</summary>
        internal const string CoinPic = "Menu/hud/pill-coins";

        static UiSvg CoinSvg()
        {
            var s = new UiSvg(26, 26);
            s.Image(CoinPic, 0, 0, 26, 26);
            return s;
        }

        /// <summary>The ring of gold rays a claim bursts out of (120 x 120, its middle the button's).</summary>
        static UiSvg Burst()
        {
            var s = new UiSvg(120, 120);
            var g = s.NewId("br");
            s.Def($"<radialGradient id=\"{g}\" cx=\"60\" cy=\"60\" r=\"60\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0.2\" stop-color=\"#fff6c0\" stop-opacity=\"0.95\"/><stop offset=\"0.6\" stop-color=\"#ffd23a\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ff9c0a\" stop-opacity=\"0\"/></radialGradient>");
            var d = new System.Text.StringBuilder();
            for (int i = 0; i < 12; i++)
            {
                double a0 = i * Math.PI / 6 - 0.11, a1 = i * Math.PI / 6 + 0.11, r0 = 14, r1 = i % 2 == 0 ? 58 : 44;
                d.Append($"M{F(60 + Math.Cos(a0) * r0)} {F(60 + Math.Sin(a0) * r0)} L{F(60 + Math.Cos(a0) * r1)} {F(60 + Math.Sin(a0) * r1)} L{F(60 + Math.Cos(a1) * r1)} {F(60 + Math.Sin(a1) * r1)} L{F(60 + Math.Cos(a1) * r0)} {F(60 + Math.Sin(a1) * r0)} Z ");
            }
            s.Raw($"<path d=\"{d}\" fill=\"url(#{g})\"/>");
            s.Raw("<circle cx=\"60\" cy=\"60\" r=\"16\" fill=\"#fff6c0\" opacity=\"0.8\"/>");
            return s;
        }

        /// <summary>A row's gold flash (its box, drawn 10 dp round it).</summary>
        static UiSvg Flash(float w, float h)
        {
            var s = new UiSvg(w, h);
            s.Box(-5, -5, w + 10, h + 10, new BoxStyle { Radius = 21, Background = "rgba(255,200,40,0.45)" });
            s.Box(0, 0, w, h, new BoxStyle { Radius = 16, Gradient = new[] { "rgba(255,240,150,0.7)", "rgba(255,196,40,0.55)" }, BorderWidth = 3, BorderColor = "#ffb000" });
            return s;
        }

        /// <summary>The CLAIMED stamp: a green medal with a check, tipped, "CLAIMED" on a ribbon across its foot.</summary>
        static UiSvg Stamp()
        {
            var s = new UiSvg(34, 34);
            StampArt(s, 0, 0);
            return s;
        }

        static void StampArt(UiSvg s, float x, float y)
        {
            s.Open($"transform=\"rotate(-10 {F(x + 17)} {F(y + 17)})\"");
            s.Box(x + 1, y + 2.5f, 32, 32, new BoxStyle { Radius = 16, Background = "#1d6a24" });
            s.Box(x + 1, y + 1, 32, 32, new BoxStyle { Radius = 16, Background = "#1d6a24" });
            s.Box(x + 2.6f, y + 2.6f, 28.8f, 28.8f, new BoxStyle { Radius = 14.4f, Background = "#ffffff" });
            s.Box(x + 4.4f, y + 4.4f, 25.2f, 25.2f, new BoxStyle { Radius = 12.6f, Gradient = new[] { "#c8f7a8", "#5ccf3c", "#2e9a2a" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(x + 9, y + 6, 16, 6, new BoxStyle { Radius = 999, Background = "rgba(255,255,255,0.5)" });
            Icon(s, CHECK_D, x + 7, y + 6.5f, 20, "#ffffff", 3.4f);
            s.Close();
        }

        /// <summary>A round candy medal (size across) with a white stroke icon: the ink ring and lip, a white rim, the
        /// colour's gradient, a shine (as Settings' badges).</summary>
        static void Medal(UiSvg s, float x, float y, float size, string[] fill, string d, float iconK = 0.56f)
        {
            float r = size / 2;
            s.Box(x, y + 2.5f, size, size, new BoxStyle { Radius = r, Background = INK });
            s.Box(x, y, size, size, new BoxStyle { Radius = r, Background = INK });
            s.Box(x + 1.6f, y + 1.6f, size - 3.2f, size - 3.2f, new BoxStyle { Radius = r - 1.6f, Background = "#ffffff" });
            s.Box(x + 3.4f, y + 3.4f, size - 6.8f, size - 6.8f, new BoxStyle { Radius = r - 3.4f, Gradient = fill, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(x + size * 0.24f, y + size * 0.14f, size * 0.52f, size * 0.18f, new BoxStyle { Radius = 999, Background = "rgba(255,255,255,0.5)" });
            float ic = size * iconK;
            Icon(s, d, x + (size - ic) / 2, y + (size - ic) / 2, ic, "#ffffff", 2.6f);
        }

        static readonly string[] BarFill = { "#ffe9a0", "#ffb347", "#f07a1c" };
        static readonly string[] BarDone = { "#d6f8b0", "#6cd848", "#34a82c" };
        static readonly float[] BarStops = { 0, 0.5f, 1 };

        string Content(Dictionary<string, Frame> f)
        {
            var s = new UiSvg(VpW, VpH);
            var clip = s.NewId("vp");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(0, 0, VpW, VpH, new[] { 4f, 4, 18, 18 })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            s.Open($"transform=\"translate(0 {F(-ScrollY)})\"");
            foreach (var (id, title, rows, d) in new[] { ("game", "In Squish Squad", V.Game, GAME_D), ("crib", "In the Crib", V.Crib, HOUSE_D) })
            {
                var ic = f[id + "-ic"];
                Medal(s, ic.X, ic.Y, 24, id == "game" ? new[] { "#ffc4dc", "#ff7aac", "#e2477f" } : new[] { "#c2f0ff", "#4cc6f6", "#1a8cd0" }, d, 0.64f);
                var st = f[id + "-title"];
                s.Text(title, st.X, st.Y, SectionTitle);
                if (f.TryGetValue(id + "-here", out var hf))
                {
                    s.Box(hf.X, hf.Y + 1.5f, hf.W, hf.H, new BoxStyle { Radius = 999, Background = "#a2470e" });
                    s.Box(hf.X, hf.Y, hf.W, hf.H, new BoxStyle { Radius = 999, Gradient = new[] { "#ffb066", "#f07a1c" } });
                    s.Text("YOU ARE HERE", hf.X, hf.Y + (hf.H - LH(HereText)) / 2, HereText, hf.W, 0.5f);
                }
                foreach (var r in rows) Row(s, f, r);
            }
            Chest(s, f);
            s.Close();
            s.Close();
            return s.Markup;
        }

        void Row(UiSvg s, Dictionary<string, Frame> f, DailyRow r)
        {
            var rf = f["row-" + r.Id];
            bool claimed = IsClaimed(r), ready = r.Claimable && !claimed;
            // the card: white, gold and warm when it's ready to claim, a soft green once claimed; its lip under it
            string lip = ready ? "#e9a530" : claimed ? "#a8dc8c" : "#e2c49c";
            s.Box(rf.X, rf.Y + 3, rf.W, rf.H, new BoxStyle { Radius = 16, Background = lip });
            if (ready) s.Box(rf.X, rf.Y, rf.W, rf.H, new BoxStyle { Radius = 16, Gradient = new[] { "#fffdf0", "#fff1c0" }, BorderWidth = 2, BorderColor = "#ffc23a" });
            else if (claimed) s.Box(rf.X, rf.Y, rf.W, rf.H, new BoxStyle { Radius = 16, Gradient = new[] { "#f6fff0", "#e4f8d8" }, BorderWidth = 2, BorderColor = "#a8dc8c" });
            else s.Box(rf.X, rf.Y, rf.W, rf.H, new BoxStyle { Radius = 16, Background = "#ffffff", BorderWidth = 2, BorderColor = "#ecd3b0" });
            s.Box(rf.X + 12, rf.Y + 3, rf.W - 24, 3, new BoxStyle { Radius = 2, Background = "rgba(255,255,255,0.9)" });
            // its event's badge
            var ic = f["ic-" + r.Id];
            var ev = EVENT.TryGetValue(r.Ev ?? "", out var e) ? e : EVENT["squish"];
            Medal(s, ic.X, ic.Y, ROW_IC, claimed ? new[] { "#e6f2dc", "#b9d6a6", "#8fb878" } : ev.fill, ev.d);
            var tf = f["title-" + r.Id];
            new TextFlow(r.Title, claimed ? RowTitleDone : RowTitle).Draw(s, tf.X, tf.Y, tf.W);
            // the bar: a candy fill with its shine
            var bf = f["bar-" + r.Id];
            float pct = claimed ? 100 : (float)r.Pct;
            Bar(s, bf.X, bf.Y, bf.W, 12, pct, "#f3e3cb", 1.5f, claimed ? "#a8dc8c" : "#e2c49c", 6, claimed || r.Claimable ? BarDone : BarFill, BarStops);
            if (pct > 6) s.Box(bf.X + 4, bf.Y + 2.5f, Math.Max(0, (bf.W - 8) * pct / 100 - 2), 3, new BoxStyle { Radius = 2, Background = "rgba(255,255,255,0.55)" });
            var lf = f["label-" + r.Id];
            s.Text(r.Label, lf.X, lf.Y, claimed || r.Claimable ? BarLabelDone : BarLabel);
            // its reward: the coin chip, or (claimed) the stamp
            if (f.TryGetValue("pill-" + r.Id, out var pf))
            {
                s.Box(pf.X, pf.Y + 2, pf.W, pf.H, new BoxStyle { Radius = 999, Background = "#e9a530" });
                s.Box(pf.X, pf.Y, pf.W, pf.H, new BoxStyle { Radius = 999, Gradient = new[] { "#fffbe0", "#ffe79a" }, BorderWidth = Bw(1.5f), BorderColor = "#ffc23a" });
                s.Image(CoinPic, pf.X + 3, pf.Y + (pf.H - 20) / 2, 20, 20);
                s.Text(Prof.JsStr(r.Reward), pf.X + 25, pf.Y + (pf.H - LH(RewardText)) / 2, RewardText);
            }
            if (f.TryGetValue("stamp-" + r.Id, out var sf) && !Stamping(r.Id))
            {
                StampArt(s, sf.X, sf.Y);
                s.Text("CLAIMED", sf.X - 14, sf.Bottom + 1, StampText, sf.W + 28, 0.5f);
            }
            if (f.TryGetValue("xp-" + r.Id, out var xf))
            {
                s.Box(xf.X, xf.Y, xf.W, xf.H, new BoxStyle { Radius = 999, Background = "#fde7c8" });
                s.Text($"+{Prof.JsStr(r.Xp)} XP", xf.X, xf.Y + (xf.H - LH(XpText)) / 2, XpText, xf.W, 0.5f);
            }
        }

        void Chest(UiSvg s, Dictionary<string, Frame> f)
        {
            var ch = f["chest"];
            bool ready = V.ChestReady && !_chestClaiming, open = V.ChestDone || _chestClaiming;
            s.Box(ch.X, ch.Y + 3, ch.W, ch.H, new BoxStyle { Radius = 18, Background = "#d98a1c" });
            s.Box(ch.X, ch.Y, ch.W, ch.H, new BoxStyle { Radius = 18, Gradient = ready ? new[] { "#fff6c8", "#ffd86a" } : new[] { "#fffaf0", "#ffecb8" }, BorderWidth = 2, BorderColor = "#f2ac2c" });
            s.Box(ch.X + 14, ch.Y + 3, ch.W - 28, 3, new BoxStyle { Radius = 2, Background = "rgba(255,255,255,0.85)" });
            var ci = f["chestIcon"];
            ChestArt(s, ci.X, ci.Y, open);
            var ct = f["chestText"];
            new TextFlow(ChestLine, ChestText).Draw(s, ct.X, ct.Y, ct.W);
            int n = ClaimedN;
            for (int i = 0; i < V.Total; i++)
            {
                var pf = f["pip" + i];
                if (i < n)
                {
                    s.Box(pf.X, pf.Y + 1.5f, PIP, PIP, new BoxStyle { Radius = PIP / 2, Background = "#b8680c" });
                    s.Box(pf.X, pf.Y, PIP, PIP, new BoxStyle { Radius = PIP / 2, Gradient = new[] { "#fff3b0", "#ffc63a", "#ef9512" }, GradientStops = new[] { 0f, 0.5f, 1 }, BorderWidth = 1.5f, BorderColor = "#b8680c" });
                    Icon(s, CHECK_D, pf.X + 3, pf.Y + 3, PIP - 6, "#ffffff", 3.6f, false);
                }
                else s.Box(pf.X, pf.Y, PIP, PIP, new BoxStyle { Radius = PIP / 2, Background = "#f3e3cb", BorderWidth = 1.5f, BorderColor = "#e2c49c" });
            }
            if (f.TryGetValue("opened", out var op))
            {
                s.Box(op.X, op.Y, op.W, op.H, new BoxStyle { Radius = 999, Background = "#d8ffc2", BorderWidth = Bw(1.5f), BorderColor = "#26a94e" });
                var ot = f["openedText"];
                s.Text("OPENED", ot.X, ot.Y, DoneText);
            }
            if (f.TryGetValue("chestCount", out var cn)) s.Text($"{n}/{V.Total}", cn.X, cn.Y, ChestCount);
        }

        /// <summary>The daily chest (46 x 40): wood with gold bands and a lock; open, its lid up and gold inside.</summary>
        static void ChestArt(UiSvg s, float x, float y, bool open)
        {
            var d = new System.Text.StringBuilder();
            d.Append("<ellipse cx=\"23\" cy=\"37.5\" rx=\"19\" ry=\"2.5\" fill=\"rgba(90,40,0,0.25)\"/>");
            if (open)
            {
                d.Append("<path d=\"M6 10 Q6 1 23 1 Q40 1 40 10 L38 16 H8 Z\" fill=\"#d9a066\" stroke=\"#5a2a0c\" stroke-width=\"2\" stroke-linejoin=\"round\" transform=\"translate(0 -6) rotate(-8 23 10)\"/>");
                d.Append("<ellipse cx=\"23\" cy=\"17\" rx=\"15\" ry=\"5\" fill=\"#ffd23a\" stroke=\"#a04a00\" stroke-width=\"1.4\"/>");
                d.Append("<circle cx=\"17\" cy=\"15\" r=\"3\" fill=\"#fff3b0\" stroke=\"#c46800\" stroke-width=\"1\"/><circle cx=\"27\" cy=\"14\" r=\"3\" fill=\"#fff3b0\" stroke=\"#c46800\" stroke-width=\"1\"/>");
            }
            d.Append("<rect x=\"5\" y=\"17\" width=\"36\" height=\"19\" rx=\"4\" fill=\"#c4874a\" stroke=\"#5a2a0c\" stroke-width=\"2\"/>");
            d.Append("<rect x=\"7\" y=\"19\" width=\"32\" height=\"4\" rx=\"2\" fill=\"rgba(255,230,180,0.45)\"/>");
            d.Append("<rect x=\"10\" y=\"17\" width=\"4\" height=\"19\" fill=\"#ffc63a\" stroke=\"#8a4a06\" stroke-width=\"1.2\"/><rect x=\"32\" y=\"17\" width=\"4\" height=\"19\" fill=\"#ffc63a\" stroke=\"#8a4a06\" stroke-width=\"1.2\"/>");
            if (!open)
            {
                d.Append("<path d=\"M5 18 Q5 4 23 4 Q41 4 41 18 Z\" fill=\"#d9a066\" stroke=\"#5a2a0c\" stroke-width=\"2\" stroke-linejoin=\"round\"/>");
                d.Append("<path d=\"M10 17 Q10 7 12 6.4 M36 17 Q36 7 34 6.4\" stroke=\"#ffc63a\" stroke-width=\"4\" fill=\"none\"/>");
                d.Append("<path d=\"M10 9 Q23 2 36 9\" stroke=\"rgba(255,240,210,0.6)\" stroke-width=\"2\" fill=\"none\" stroke-linecap=\"round\"/>");
            }
            d.Append("<rect x=\"19\" y=\"15\" width=\"8\" height=\"10\" rx=\"2\" fill=\"#ffe045\" stroke=\"#8a4a06\" stroke-width=\"1.6\"/><circle cx=\"23\" cy=\"19.5\" r=\"1.4\" fill=\"#8a4a06\"/>");
            s.Drawing(d.ToString(), x, y, 46, 40, "0 0 46 40");
        }
    }
}
