// Leaving (2026-12-27; the user: "a screen that asks why he wants it like the regular products do and have poses of the
// characters crying or sad, so that it won't look generic"): Settings' Delete account, full screen (LeaveScreen on
// screen). The player's own squad stands in the rain outside the house, crying, and says something in a bubble; the card
// beside them goes:
//   Why     "Leaving already?" and six reasons (one can be picked, or none: SKIP); I'LL STAY
//   Sure    what goes, with the player's own numbers, something to do instead for the reason picked (log out for a break,
//           send feedback for the rest), the word DELETE to type, KEEP MY SQUAD / DELETE
//   Bye     deleted: the squad waves; then the host starts the app again (OnGone)
//   Stay    I'LL STAY / KEEP MY SQUAD: the rain stops, the sun is out, the squad is happy; then back to Settings
// The bubbles are sad but never blame (children play this), a reason is never required, and both ways are always there,
// the same size.
//
// Made for the phone (OPTIMIZATION.md): Pieces() makes no garbage. Every piece is kept (Slot) with its markup, made again
// only when what it shows changes; the clouds, the rain, the hearts, the bubble only move; the evening is one colour over
// the sunny picture, faded out for Stay. The squad are live rigs (RigSlot.Later: mounted on the rig's thread, their sad
// cut-outs till then), at most three, as MY HOUSE has four.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Anim;
using SquishSquad.Games.Park;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class LeaveView : IScreenView
    {
        public enum Step { Why, Sure, Bye, Stay }

        /// <summary>What the player has, for "what goes".</summary>
        public struct Has { public int Squishies, Level; public double Coins, Gems; }

        public readonly float K, SW, SH = 393;
        /// <summary>Back to Settings; log out; Settings with its feedback box open.</summary>
        public Action OnBack, OnLogout, OnFeedback;
        /// <summary>Deletes the account for good, with the reason picked (null: none). A failed task: said on the card.</summary>
        public Func<string, System.Threading.Tasks.Task> OnDelete;
        /// <summary>The goodbye is over (or tapped away): the app starts again.</summary>
        public Action OnGone;

        public Step Now { get; private set; }
        public string Reason { get; private set; }
        /// <summary>What's typed in the DELETE field.</summary>
        public string Word { get; private set; } = "";
        public bool Deleting { get; private set; }
        /// <summary>"delete" while it's typed in (the host opens the keyboard).</summary>
        public string Focused { get; private set; }
        public bool CaretOn = true;

        /// <summary>The reasons' ids, as functions/deleteAccount.js counts them.</summary>
        public static readonly string[] Reasons = { "break", "bored", "ads", "hard", "bug", "other" };

        sealed class Why { public string Id, Label, Icon, Says, Tip; public string[] Fill; }
        static readonly Why[] WHYS =
        {
            new Why { Id = "break", Label = "I need a break", Says = "A break? We can wait for you!", Tip = "Just log out: your squad stays safe\nand waits for you.", Fill = new[] { "#d3c4ff", "#9b7bf0", "#6a46d8" }, Icon = "M20 14.5A8.5 8.5 0 1 1 9.5 4a7 7 0 0 0 10.5 10.5z" },
            new Why { Id = "bored", Label = "It got boring", Says = "Oh... should we learn new games?", Tip = "Tell us what you'd love to play:\nwe read every note.", Fill = new[] { "#b9ebff", "#4fb6f0", "#1f7cc4" }, Icon = "M12 3.5a8.5 8.5 0 1 0 0 17a8.5 8.5 0 0 0 0-17z M8.8 10v.6 M15.2 10v.6 M8.5 15.4h7" },
            new Why { Id = "ads", Label = "Too many ads", Says = "Too many ads? Thanks for saying so.", Tip = "Tell us when they bothered you:\nwe read every note.", Fill = new[] { "#ffdc9a", "#ffa63a", "#e06c08" }, Icon = "M3.5 5h17v12h-17z M10.2 8.4v5.2l4.4-2.6z M8.5 20.5h7" },
            new Why { Id = "hard", Label = "It's too hard", Says = "Some levels are tricky for us too!", Tip = "Tell us which level got you stuck:\nwe read every note.", Fill = new[] { "#cdf5a0", "#74c93f", "#358a24" }, Icon = "M2.8 19l6.4-11.5 4 6.6 2.4-3.8L21.2 19z" },
            new Why { Id = "bug", Label = "Something broke", Says = "Uh-oh! What broke?", Tip = "Tell us what happened, so we\ncan fix it.", Fill = new[] { "#ffc2b4", "#f0634a", "#c43420" }, Icon = "M12 3.6L21.4 20H2.6z M12 10v4.4 M12 17v.4" },
            new Why { Id = "other", Label = "Something else", Says = "We're listening...", Tip = "Tell us in your own words:\nwe read every note.", Fill = new[] { "#b4f5e8", "#3fcdb4", "#0f8a76" }, Icon = "M20 11.5a8 7.5 0 0 1-11.5 6.7L4 19.5l1.3-3.8A7.5 7.5 0 1 1 20 11.5z M8.6 11.3v.5 M12.1 11.3v.5 M15.6 11.3v.5" },
        };
        static readonly Why NONE = new Why { Tip = "Need a break? Just log out: your squad\nstays safe and waits for you." };
        Why Picked = NONE;   // (Reason's)
        // (a break, or no reason: logging out keeps everything; the others: a note to us)
        bool TipLogsOut => Reason == null || Reason == "break";

        readonly Ticker _t;
        readonly string _nick;
        readonly Has _has;
        readonly double _t0;
        double _stepAt, _bubbleAt;
        string _pressed;
        bool _failed, _over;
        readonly AnimatedValue _dusk = new AnimatedValue(1);   // the evening and its rain (0: the sun is out)

        public LeaveView(string nickname, Has has, IReadOnlyList<string> squad, float screenW, float screenH, Ticker ticker)
        {
            _t = ticker; _nick = nickname; _has = has;
            K = StageK(screenW, screenH); SW = Math.Max(screenW, screenH) / K;
            _t0 = _stepAt = _bubbleAt = _t.Now;
            MakeSquad(squad);
            Moves();
            Audio.Snd.Play("popOpen");
        }

        double Since => _t.Now - _stepAt;

        void Go(Step s)
        {
            Now = s;
            _stepAt = _bubbleAt = _t.Now;
            _pressed = null;
            Focused = null;
            Moves();
        }

        void Stay()
        {
            Motion.Timing(_dusk, 0, 700, Easing.Ease).Start();
            Audio.Snd.Play("sd_solve");
            Go(Step.Stay);
        }

        // ---- typing (the host's keyboard) -----------------------------------------------------------------------------
        public string TextOf(string field) => Word;
        public void SetText(string field, string text) { if (!Deleting && Now == Step.Sure) Word = text ?? ""; }
        public void Blur() => Focused = null;
        public bool Confirmed => string.Equals(Word.Trim(), "DELETE", StringComparison.OrdinalIgnoreCase);

        async void Delete()
        {
            if (!Confirmed || Deleting || Now != Step.Sure) return;
            Focused = null;
            _failed = false;
            Deleting = true;
            _bubbleAt = _t.Now;
            try { if (OnDelete != null) await OnDelete(Reason); }
            catch (Exception) { Deleting = false; _failed = true; _bubbleAt = _t.Now; return; }
            Deleting = false;
            Go(Step.Bye);
        }

        /// <summary>Android's back: a step back (not while it's deleting, or after).</summary>
        public void Back()
        {
            if (Now == Step.Bye) Over();
            else if (Now == Step.Stay || Now == Step.Why) { if (!_over) { _over = true; OnBack?.Invoke(); } }
            else if (!Deleting) { Word = ""; _failed = false; Go(Step.Why); }
        }

        void Over() { if (_over) return; _over = true; OnGone?.Invoke(); }

        // ---- touches --------------------------------------------------------------------------------------------------
        public void Down(float x, float y)
        {
            _pressed = Hit(x / K, y / K);
            if (Focused != null && _pressed != "del-input") Focused = null;
        }
        public void Move(float x, float y) { if (_pressed != null && Hit(x / K, y / K) != _pressed) _pressed = null; }
        public void Up(float x, float y)
        {
            var h = _pressed;
            _pressed = null;
            if (h == null || Hit(x / K, y / K) != h) return;
            if (h == "over") { if (Now == Step.Bye) Over(); else Back(); return; }
            if (h == "del-go" && !Confirmed) return;
            if (h != "stay" && h != "del-keep") Audio.Snd.Play("tap");
            switch (h)
            {
                case "back": Back(); break;
                case "stay": case "del-keep": Stay(); break;
                case "next": Go(Step.Sure); break;
                case "tip": if (TipLogsOut) OnLogout?.Invoke(); else OnFeedback?.Invoke(); break;
                case "del-input": Focused = "delete"; break;
                case "del-go": Delete(); break;
                default:
                    // (the picked one again: none)
                    var id = h.Substring(4);
                    Reason = Reason == id ? null : id;
                    Picked = Reason == null ? NONE : Array.Find(WHYS, w => w.Id == id);
                    _bubbleAt = _t.Now;
                    Moves();
                    break;
            }
        }

        static bool In(Frame r, float x, float y, float slop = 4) => x >= r.X - slop && x < r.Right + slop && y >= r.Y - slop && y < r.Bottom + slop;

        string Hit(float x, float y)
        {
            if (Now == Step.Bye || Now == Step.Stay) return Since > 700 ? "over" : null;
            if (Deleting) return null;
            if (In(BackBox, x, y, 8)) return "back";
            if (Now == Step.Why)
            {
                if (In(LeftBtn, x, y)) return "stay";
                if (In(RightBtn, x, y)) return "next";
                for (int i = 0; i < WHYS.Length; i++) if (In(WhyBox(i), x, y, 3)) return WhyIds[i];
                return null;
            }
            if (In(LeftBtn, x, y)) return "del-keep";
            if (In(RightBtn, x, y)) return "del-go";
            if (In(InputBox, x, y)) return "del-input";
            if (In(TipBtn, x, y)) return "tip";
            return null;
        }

        // ---- the places (the Stage's units) ---------------------------------------------------------------------------
        static readonly string[] WhyIds = Array.ConvertAll(Reasons, r => "why-" + r);
        static readonly Frame BackBox = new Frame(16, 15, 40, 40);
        const float CW = 440, CH = 352, PAD = 20;
        Frame Card => new Frame(SW - CW - 26, (SH - CH) / 2 - 2, CW, CH);
        Frame WhyBox(int i) { var c = Card; float w = (CW - 2 * PAD - 10) / 2; return new Frame(c.X + PAD + i % 2 * (w + 10), c.Y + 84 + i / 2 * 64, w, 56); }
        Frame LeftBtn { get { var c = Card; return new Frame(c.X + PAD, c.Bottom - 20 - 42, 195, 42); } }
        Frame RightBtn { get { var c = Card; return new Frame(c.Right - PAD - 195, c.Bottom - 20 - 42, 195, 42); } }
        Frame TipBox { get { var c = Card; return new Frame(c.X + PAD, c.Y + 50, CW - 2 * PAD, 50); } }
        Frame TipBtn { get { var t = TipBox; return new Frame(t.Right - 104, t.Y + 8, 94, 31); } }
        Frame InputBox { get { var c = Card; return new Frame(c.X + (CW - 210) / 2, c.Y + 234, 210, 38); } }
        // the squad's half of the screen
        float SceneMid => Card.X / 2 + 2;

        // ---- the squad ------------------------------------------------------------------------------------------------
        sealed class Friend
        {
            public string Key;
            public RigSlot Rig;
            public ScreenPiece Live, Still;
            public float X, Feet, S, Phase;   // where it stands, its rig's units to the Stage's
            public string Move;
            public int Shown;                 // frames its rig has been up (the cut-out goes after a couple)
        }
        readonly List<Friend> _squad = new List<Friend>();

        void MakeSquad(IReadOnlyList<string> keys)
        {
            // the one in use in front, up to two more behind it
            int n = Math.Min(3, keys.Count);
            float[] dx = { 0, -108, 108 }, feet = { 366, 330, 330 }, tall = { 168, 116, 116 };
            foreach (var i in n == 3 ? new[] { 1, 2, 0 } : n == 2 ? new[] { 1, 0 } : new[] { 0 })
            {
                var b = ParkRigBoxes.Of(keys[i]);
                // (a wide one no wider than its share)
                float s = (float)Math.Min(tall[i] / b.h, tall[i] * 1.02 / b.w);
                var f = new Friend { Key = keys[i], X = SceneMid + (n == 1 ? 0 : n == 2 ? (i == 0 ? 40 : -96) : dx[i]), Feet = feet[i], S = s, Phase = i * 0.37f };
                f.Rig = new RigSlot { Key = f.Key, Later = true };
                var m = Affine.ScaleBy(K, K) * Affine.Translate(f.X, f.Feet) * Affine.ScaleBy(s, s) * Affine.Translate(-(b.x + b.w / 2), -FeetOf(keys[i], b));
                f.Live = new ScreenPiece { Id = "friend-" + i, Slot = true, Rig = f.Rig, W = 100 * s * K, H = 100 * s * K, Transform = m };
                float w = (float)b.w * s * K, h = (float)b.h * s * K;
                f.Still = new ScreenPiece { Id = "still-" + i, Svg = CutOut(f.Key, "-sad", w, h), W = w, H = h, Margin = 0, Transform = Affine.Translate(f.X * K - w / 2, f.Feet * K - h) };
                _squad.Add(f);
            }
        }

        // where the ground is in its rig's box (its own shadow's middle): the box's bottom is that shadow's, or a tail's or a
        // skirt's under it. Checked for all of ParkRigBoxes; these six are their own
        static readonly Dictionary<string, double> Ground = new Dictionary<string, double> { ["breeze"] = 99.2, ["duchess"] = 94.1, ["ember"] = 93.2, ["finn"] = 112.6, ["poppy"] = 93.1, ["scoop"] = 98.1 };
        static double FeetOf(string key, (double x, double y, double w, double h) b) => Ground.TryGetValue(key, out var g) ? g : Math.Min(b.y + b.h - 3.6, 96.1);

        static string CutOut(string key, string face, float w, float h) => new UiSvg(w, h).Image("Squishdoku/bodies/" + key + face, 0, 0, w, h, "xMidYMax meet").Markup;

        static readonly Dictionary<string, double> Plain = new Dictionary<string, double>(), Teary = new Dictionary<string, double> { ["teary"] = 1, ["frown"] = 0.5 };

        // each one's move for where we are (resSob and hopSad go on and on; the others are played again: Again)
        void Moves()
        {
            for (int i = 0; i < _squad.Count; i++)
            {
                bool lead = i == _squad.Count - 1;
                string m = Now == Step.Stay ? "happy" : Now == Step.Bye ? "idle_waveR"
                    : Now == Step.Sure ? "resSob"
                    : lead == (Reason == null) ? "resSob" : "hopSad";   // (crying; a reason picked: it listens, teary)
                var f = _squad[i];
                if (f.Move == m) continue;
                if (Now == Step.Stay && f.Shown < 3) f.Still.Svg = CutOut(f.Key, "-happy", f.Still.W, f.Still.H);
                f.Move = m;
                f.Rig.Play(m);
                f.Rig.SetExt(m == "idle_waveR" ? Teary : Plain);
                _again = _t.Now;
            }
        }
        double _again;

        // ---- the kept pieces ------------------------------------------------------------------------------------------
        sealed class Slot { public ScreenPiece P; public object A; public int B = int.MinValue; public float W, H; }
        readonly Dictionary<string, Slot> _slots = new Dictionary<string, Slot>();
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(64);
        Slot _s;   // the one last asked about

        /// <summary>Whether the piece `id` has to be drawn (new, or for something else than `a`, `b`): then Draw it.</summary>
        bool Stale(string id, object a = null, int b = 0)
        {
            if (!_slots.TryGetValue(id, out _s)) _slots[id] = _s = new Slot { P = new ScreenPiece { Id = id } };
            if (_s.P.Svg != null && Equals(_s.A, a) && _s.B == b) return false;
            _s.A = a; _s.B = b;
            return true;
        }
        /// <summary>The asked-about piece's drawing, in the Stage's units, at the screen's scale.</summary>
        void Draw(UiSvg s, float margin = 6)
        {
            var m = s.Markup;
            int a = m.IndexOf('>') + 1, b = m.LastIndexOf("</svg>", StringComparison.Ordinal);
            _s.W = s.W; _s.H = s.H;
            _s.P.W = s.W * K; _s.P.H = s.H * K; _s.P.Margin = margin * K;
            _s.P.Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(_s.P.W)}\" height=\"{F(_s.P.H)}\" viewBox=\"0 0 {F(_s.P.W)} {F(_s.P.H)}\" overflow=\"visible\"><g transform=\"scale({F(K)})\">{m.Substring(a, b - a)}</g></svg>";
        }
        /// <summary>Shows the asked-about piece at (x, y), `scale` about its middle.</summary>
        void Show(float x, float y, double opacity = 1, double scale = 1)
        {
            var p = _s.P;
            double w = p.W / 2.0, h = p.H / 2.0;
            p.Transform = Affine.Translate(x * K, y * K);
            if (scale != 1) p.Transform = p.Transform * Affine.Translate(w, h) * Affine.ScaleBy(scale, scale) * Affine.Translate(-w, -h);
            p.Opacity = (float)opacity;
            _list.Add(p);
        }
        double Press(string id) => _pressed == id ? 0.92 : 1;

        public List<ScreenPiece> Pieces()
        {
            _list.Clear();
            Scene();
            if (Now == Step.Stay) Stayed();   // (its hearts rise from behind the squad)
            Squad();
            Bubble();
            if (Now != Step.Stay) CardPieces();
            // the goodbye and the stay end by themselves
            if (Now == Step.Bye && Since > 4200) Over();
            else if (Now == Step.Stay && Since > 2400) Back();
            return _list;
        }

        // ---- the evening, its clouds and rain -------------------------------------------------------------------------
        const int DROPS = 16;
        static readonly string[] DropIds = Ids("rain-", DROPS), CloudIds = Ids("cloud-", 3), HeartIds = Ids("heart-", 9);
        static string[] Ids(string pre, int n) { var o = new string[n]; for (int i = 0; i < n; i++) o[i] = pre + i; return o; }

        void Scene()
        {
            double dusk = _dusk.GetValue(), t = _t.Now - _t0;
            if (Stale("bg")) { var s = new UiSvg(SW, SH).Image(AuthArt.HOUSE, 0, 0, SW, SH, "xMidYMid slice"); Hill(s); Draw(s, 0); }
            Show(0, 0);
            if (Stale("dusk")) { _s.P.Svg = ""; _s.P.Solid = "rgba(30,26,84,0.62)"; _s.P.W = SW * K; _s.P.H = SH * K; _s.P.Margin = 0; }
            if (dusk > 0) Show(0, 0, dusk);
            for (int i = 0; i < 3; i++)
            {
                if (Stale(CloudIds[i])) Draw(Cloud(i), 2);
                if (dusk <= 0) continue;
                // (adrift; off the top as the sun comes out)
                double drift = Math.Sin(t / (5200 + i * 900) + i * 2.1) * 12;
                Show((float)(SceneMid - 222 + i * 122 + drift), (float)(-30 + i % 2 * 20 - (1 - dusk) * 90), dusk);
            }
            for (int i = 0; i < DROPS; i++)
            {
                if (Stale(DropIds[i])) Draw(Rain(i), 1);
                if (dusk <= 0) continue;
                double u = (t / (820 + i % 4 * 90) + i * 0.27) % 1;
                float x = (float)((i * 0.618 % 1) * (Card.X + 40) - u * 34);
                Show(x, (float)(-60 + u * (SH + 70)), dusk * (0.5 + i % 3 * 0.18));
            }
        }

        // the ground the squad stands on (the user, 2026-12-27: they looked "in the air" before the far, soft lawn): a hill in
        // front of the house and a shadow under each, in the background's own picture, so the evening falls on it too
        void Hill(UiSvg s)
        {
            float m = SceneMid, r = Card.X;
            s.Def("<linearGradient id=\"hill\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"282\" x2=\"0\" y2=\"393\"><stop offset=\"0\" stop-color=\"#a5dc62\"/><stop offset=\"0.3\" stop-color=\"#74bd48\"/><stop offset=\"1\" stop-color=\"#458f35\"/></linearGradient>");
            string crest = $"M-6 306C{F(m * 0.45f)} 281 {F(m * 1.5f)} 277 {F(r + 40)} 312C{F(r + 120)} 330 {F(r + 190)} 358 {F(r + 240)} 397";
            s.Raw($"<path d=\"{crest}L-6 397z\" fill=\"url(#hill)\"/><path d=\"{crest}\" fill=\"none\" stroke=\"#c4ee82\" stroke-width=\"4\"/>");
            // blades and flowers, round where they stand
            foreach (var (x, y) in new[] { (-176f, 352f), (-150f, 312f), (-52f, 306f), (-88f, 372f), (58f, 304f), (92f, 374f), (164f, 350f), (186f, 316f), (250f, 366f) })
                s.Raw($"<path d=\"M{F(m + x)} {F(y)}q-1-7-5-10M{F(m + x)} {F(y)}q0-8 1-12M{F(m + x)} {F(y)}q2-6 6-8\" fill=\"none\" stroke=\"#3f8a2e\" stroke-width=\"2.4\" stroke-linecap=\"round\"/>");
            foreach (var (x, y, c) in new[] { (-190f, 376f, "#ffffff"), (-122f, 356f, "#ff9cc0"), (128f, 360f, "#ffffff"), (212f, 344f, "#ff9cc0") })
            {
                for (int i = 0; i < 5; i++) s.Raw($"<circle cx=\"{F(m + x + 4.4f * (float)Math.Sin(i * 1.2566f))}\" cy=\"{F(y - 4.4f * (float)Math.Cos(i * 1.2566f))}\" r=\"2.9\" fill=\"{c}\"/>");
                s.Raw($"<circle cx=\"{F(m + x)}\" cy=\"{F(y)}\" r=\"2.4\" fill=\"#ffc83d\"/>");
            }
            foreach (var f in _squad)
            {
                float w = f.Still.W / K;
                for (int i = 0; i < 3; i++) s.Raw($"<ellipse cx=\"{F(f.X)}\" cy=\"{F(f.Feet - 1)}\" rx=\"{F(w * (0.54f - i * 0.07f))}\" ry=\"{F(w * (0.105f - i * 0.018f))}\" fill=\"#10220c\" fill-opacity=\"0.22\"/>");
            }
        }

        static UiSvg Cloud(int i)
        {
            // puffs: their ink round them all, then the puffs, then a light on top of the big one
            var s = new UiSvg(200, 92);
            string puffs = "<circle cx=\"36\" cy=\"56\" r=\"26\"/><circle cx=\"76\" cy=\"38\" r=\"34\"/><circle cx=\"122\" cy=\"42\" r=\"32\"/><circle cx=\"162\" cy=\"58\" r=\"25\"/><path d=\"M36 50h126v32H36z\"/>";
            string top = i == 1 ? "#c6cbee" : "#aeb4e2", low = i == 1 ? "#8389c4" : "#7077b4";
            s.Def($"<linearGradient id=\"cg\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"4\" x2=\"0\" y2=\"84\"><stop offset=\"0\" stop-color=\"{top}\"/><stop offset=\"1\" stop-color=\"{low}\"/></linearGradient>");
            s.Raw($"<g fill=\"#4b4f8c\" stroke=\"#4b4f8c\" stroke-width=\"5\" stroke-linejoin=\"round\">{puffs}</g><g fill=\"url(#cg)\">{puffs}</g>");
            s.Raw("<path d=\"M52 30a27 27 0 0 1 24-18M102 26a24 24 0 0 1 18-9\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.45\" stroke-width=\"5\" stroke-linecap=\"round\"/>");
            return s;
        }
        // three streaks, slanting as they fall
        static UiSvg Rain(int i) => new UiSvg(46, 58).Raw("<path d=\"M12 4l-3 15M38 " + (14 + i % 3 * 5) + "l-3 15M20 " + (36 - i % 2 * 6) + "l-3 14\" fill=\"none\" stroke=\"#cfe4ff\" stroke-width=\"2.2\" stroke-linecap=\"round\"/>");

        // ---- the squad and what it says -------------------------------------------------------------------------------
        void Squad()
        {
            double now = _t.Now;
            if ((Now == Step.Bye && now - _again > 2900) || (Now == Step.Stay && now - _again > 2300)) { _again = now; foreach (var f in _squad) f.Rig.Play(f.Move); }
            foreach (var f in _squad)
            {
                f.Shown = f.Rig.Mounted >= 0 ? f.Shown + 1 : 0;
                if (f.Shown < 3)
                {
                    // (its cut-out, sniffling, until its rig is up; for good on a phone the rigs don't run on)
                    double sq = 1 + 0.018 * Math.Sin(now / 210 + f.Phase * 9);
                    float w = f.Still.W, h = f.Still.H;
                    f.Still.Transform = Affine.Translate(f.X * K, f.Feet * K) * Affine.ScaleBy(2 - sq, sq) * Affine.Translate(-w / 2, -h);
                    _list.Add(f.Still);
                }
                _list.Add(f.Live);
            }
        }

        string Says =>
            Now == Step.Stay ? "Yay! We're so happy!" : Now == Step.Bye ? "Bye-bye! Take care!"
            : Deleting ? "Sniff..." : _failed ? "Hm, that didn't work." : Now == Step.Sure ? "We had so much fun with you!"
            : Picked.Says ?? "Oh no... is something wrong?";

        static readonly TextStyle SayT = T(Display, 15, "#5b3a86");
        void Bubble()
        {
            var say = Says;
            if (Stale("bubble", say))
            {
                float w = W(say, SayT) + 34, h = 40;
                var s = new UiSvg(w, h + 14);
                float c = w / 2;
                string d = UiSvg.RRect(1.5f, 1.5f, w - 3, h - 3, new[] { 18f, 18f, 18f, 18f });
                string tail = $"M{F(c - 9)} {F(h - 4)}L{F(c + 1)} {F(h + 11)}L{F(c + 9)} {F(h - 4)}z";
                s.Raw($"<path d=\"{d}\" fill=\"#fff\" stroke=\"#5b3a86\" stroke-width=\"3\"/><path d=\"{tail}\" fill=\"#fff\" stroke=\"#5b3a86\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"{d}\" fill=\"#fff\"/>");
                s.Text(say, 0, (h - LH(SayT)) / 2 - 0.5f, SayT, w, 0.5f);
                Draw(s, 3);
            }
            // (pops up as it changes)
            double u = Math.Min(1, (_t.Now - _bubbleAt) / 260), e = 1 + 1.9 * Math.Pow(u - 1, 3) + 0.9 * Math.Pow(u - 1, 2);
            float x = Math.Max(6, Math.Min(SceneMid - _s.W / 2, Card.X - _s.W - 6));
            // (higher while they jump for joy)
            Show(x, (Now == Step.Stay ? 84 : 132) + (float)Math.Sin(_t.Now / 700) * 1.5f, Math.Min(1, u * 2), Math.Max(0.01, e));
        }

        // ---- the card -------------------------------------------------------------------------------------------------
        static readonly TextStyle SubT = T(Body, 14, INK), WhyT = T(Display, 15, INK), TipT = T(Heavy, 12.5f, INK), NumT = T(Display, 19, INK), CapT = T(Heavy, 11, "#a8764a"),
            NoteT = T(Heavy, 13.5f, INK), WarnT = T(Heavy, 13.5f, "#c62f1c"), InT = T(Heavy, 17, INK), HintT = T(Heavy, 17, "rgba(107,68,38,0.32)"), SmallT = T(Body, 11, "#a8764a");
        static string Big(double v) => Math.Round(v).ToString("#,0", CultureInfo.InvariantCulture);

        void CardPieces()
        {
            var c = Card;
            // each step's card slides in a little
            double u = Math.Min(1, Since / 260), op = Now == Step.Why && _t.Now - _t0 < 300 ? 1 : u;
            float dx = (float)((1 - op) * 26);
            if (Stale("card", null, (int)Now)) Draw(CardSvg());
            Show(c.X, c.Y);
            if (Stale("card-in", null, (int)Now)) Draw(Now == Step.Why ? WhyHead() : Now == Step.Sure ? SureHead() : ByeHead());
            Show(c.X + dx, c.Y, op);
            if (Now == Step.Bye) return;
            if (Stale("back")) { var s = new UiSvg(40, 40); Embed(s, "orb-back", 0, 0); Draw(s); }
            Show(BackBox.X, BackBox.Y, Deleting ? 0.5 : 1, Press("back"));

            bool sure = Now == Step.Sure;
            if (!sure)
                for (int i = 0; i < WHYS.Length; i++)
                {
                    var b = WhyBox(i);
                    bool on = Reason == WHYS[i].Id;
                    if (Stale(WhyIds[i], null, on ? 1 : 0)) Draw(WhySvg(WHYS[i], b.W, b.H, on));
                    Show(b.X + dx, b.Y, op, Press(WhyIds[i]));
                }
            else SurePieces(dx, op);

            var l = LeftBtn; var r = RightBtn;
            if (Stale("btn-stay", null, sure ? 1 : 0)) Draw(Button(sure ? "KEEP MY SQUAD" : "I'LL STAY", l, "gold"));
            Show(l.X, l.Y, Deleting ? 0.5 : 1, Press(sure ? "del-keep" : "stay"));
            if (Stale("btn-go", null, sure ? 2 : Reason == null ? 0 : 1)) Draw(Button(sure ? "DELETE" : Reason == null ? "SKIP" : "NEXT", r, sure ? "red" : "pearl"));
            bool ready = !sure || Confirmed && !Deleting;
            Show(r.X, r.Y, ready ? 1 : 0.45, ready ? Press(sure ? "del-go" : "next") : 1);
        }

        UiSvg CardSvg()
        {
            var s = new UiSvg(CW, CH);
            Plaque(s, 0, 0, CW, CH, "pearl", 28, 5, 2, 5);
            return s;
        }

        static void Title(UiSvg s, string text, float size, float y)
        {
            var (w, _) = LetteringSize(text, size);
            Lettering(s, text, "gold", size, (CW - w) / 2, y);
        }

        UiSvg WhyHead()
        {
            var s = new UiSvg(CW, 80);
            Title(s, "Leaving already?", 27, 9);
            s.Text("What's the main reason? It helps us make the game better.", 0, 55, SubT, CW, 0.5f);
            return s;
        }

        static UiSvg WhySvg(Why y, float w, float h, bool on)
        {
            var s = new UiSvg(w, h);
            s.Box(0, 2, w, h, new BoxStyle { Radius = 18, Background = on ? "#c9780f" : "#dcbf95" });
            s.Box(0, 0, w, h, new BoxStyle { Radius = 18, Background = on ? "#ffe89a" : "#fffaf0", BorderWidth = on ? 3 : 2, BorderColor = on ? "#f0a01e" : "#e6cda6" });
            SettingsView.Badge(s, 10, (h - SettingsView.BADGE) / 2 - 1, y.Fill, y.Icon);
            s.Text(y.Label, 10 + SettingsView.BADGE + 10, (h - LH(WhyT)) / 2, WhyT);
            return s;
        }

        UiSvg SureHead()
        {
            var s = new UiSvg(CW, 300);
            Title(s, "Say goodbye?", 25, 5);
            // what goes: the player's own numbers
            var small = T(Heavy, 13, INK);
            s.Text("This will be gone for good:", 0, 105, small, CW, 0.5f);
            float w = (CW - 2 * PAD - 3 * 8) / 4, y = 124;
            (string n, string cap, string icon)[] goes = { (Big(_has.Squishies), _has.Squishies == 1 ? "squishy" : "squishies", null), (Big(_has.Level), "your level", null), (Big(_has.Coins), "coins", "coin"), (Big(_has.Gems), "gems", "gem") };
            for (int i = 0; i < 4; i++)
            {
                float x = PAD + i * (w + 8);
                s.Box(x, y, w, 46, new BoxStyle { Radius = 14, Background = "#f6e4c4", BorderWidth = 1.5f, BorderColor = "#e3c597" });
                var nt = NumT;
                float iw = goes[i].icon != null ? 20 : 0, nw = W(goes[i].n, nt);
                if (nw + iw > w - 12) { nt = T(Display, 19 * (w - 12 - iw) / nw, INK); nw = W(goes[i].n, nt); }
                float nx = x + (w - nw - iw) / 2;
                if (iw > 0) Embed(s, goes[i].icon, nx, y + 6, 17, 17);
                s.Text(goes[i].n, nx + iw, y + 15 - LH(nt) / 2, nt);
                s.Text(goes[i].cap, x, y + 27, CapT, w, 0.5f);
            }
            s.Text("Your house, records and everything you bought go too.", 0, 173, SubT, CW, 0.5f);
            s.Text("We keep store receipts, without your name on them.", 0, 192, SmallT, CW, 0.5f);
            return s;
        }

        void SurePieces(float dx, double op)
        {
            var c = Card; var t = TipBox; var tb = TipBtn; var f = InputBox;
            if (Stale("tip", Reason))
            {
                var s = new UiSvg(t.W, t.H);
                s.Box(0, 0, t.W, t.H, new BoxStyle { Radius = 16, Background = "#dff3ff", BorderWidth = 1.5f, BorderColor = "#a5d3ee" });
                var lines = Picked.Tip.Split('\n');
                float lh = LH(TipT), y = (t.H - lh * lines.Length) / 2;
                for (int i = 0; i < lines.Length; i++) s.Text(lines[i], 14, y + i * lh, TipT);
                Draw(s, 2);
            }
            Show(t.X + dx, t.Y, Deleting ? op * 0.5 : op);
            if (Stale("tip-btn", null, TipLogsOut ? 1 : 0)) Draw(Button(TipLogsOut ? "LOG OUT" : "TELL US", tb, "gold", 12.5f));
            Show(tb.X + dx, tb.Y, Deleting ? op * 0.5 : op, Press("tip"));

            string note = Deleting ? "Deleting your account..." : _failed ? "Check your internet and try again." : "Type DELETE to confirm";
            if (Stale("del-note", note)) { var s = new UiSvg(CW, LH(NoteT)); s.Text(note, 0, 0, _failed ? WarnT : NoteT, CW, 0.5f); Draw(s, 2); }
            Show(c.X + dx, c.Y + 212, op);

            bool focus = Focused != null, caret = focus && CaretOn;
            if (Stale("del-input", Word, (focus ? 1 : 0) + (caret ? 2 : 0)))
            {
                var s = new UiSvg(f.W, f.H);
                s.Box(0, 0, f.W, f.H, new BoxStyle { Radius = 13, Background = "#ffffff", BorderWidth = focus ? 3 : 2, BorderColor = focus ? "#f0a01e" : "#dcbf95" });
                float lh = LH(InT), y = (f.H - lh) / 2;
                if (Word.Length > 0) s.Text(Word, 0, y, InT, f.W, 0.5f);
                else if (!focus) s.Text("DELETE", 0, y, HintT, f.W, 0.5f);
                if (caret) s.Box((f.W + W(Word, InT)) / 2 + 1, y, 1.5f, lh, new BoxStyle { Background = INK });
                Draw(s, 3);
            }
            Show(f.X + dx, f.Y, Deleting ? op * 0.5 : op);
        }

        UiSvg ByeHead()
        {
            var s = new UiSvg(CW, CH);
            Title(s, "Bye, " + _nick + "!", 38, 92);
            s.Text("Your account is deleted.", 0, 172, T(Display, 18, INK), CW, 0.5f);
            s.Text("Thank you for playing with us!", 0, 200, T(Body, 16, INK), CW, 0.5f);
            s.Text("Tap to close", 0, 300, SmallT, CW, 0.5f);
            return s;
        }

        static UiSvg Button(string label, Frame at, string look, float size = 16)
        {
            var s = new UiSvg(at.W, at.H + 3);
            if (look == "red") DevDashboardView.RedButton(s, at.W, at.H, false);
            else Plaque(s, 0, 0, at.W, at.H, look, 15);
            var (lw, lh) = LetteringSize(label, size);
            if (look == "pearl") { var t = T(Display, size + 1, INK); s.Text(label, 0, (at.H - LH(t)) / 2 - 1, t, at.W, 0.5f); }
            else Lettering(s, label, look == "gold" ? "whiteB" : "white", size, (at.W - lw) / 2, (at.H - lh) / 2);
            return s;
        }

        // ---- staying --------------------------------------------------------------------------------------------------
        void Stayed()
        {
            double t = Since, u = Math.Min(1, t / 420), e = 1 + 2.7 * Math.Pow(u - 1, 3) + 1.7 * Math.Pow(u - 1, 2);
            if (Stale("stayed"))
            {
                var s = new UiSvg(CW, 130);
                Title(s, "You're staying!", 40, 6);
                s.Text("Your squad is safe and sound.", 0, 84, T(Display, 19, "#ffffff", 0, 0, TX_W), CW, 0.5f);
                Draw(s);
            }
            Show(Card.X, 120, Math.Min(1, u * 2), Math.Max(0.01, e));
            // hearts rising from the squad
            for (int i = 0; i < HeartIds.Length; i++)
            {
                if (Stale(HeartIds[i])) Draw(new UiSvg(30, 28).Raw($"<path d=\"M15 26C2 16 1 9 5 5c4-4 8-1 10 3c2-4 6-7 10-3c4 4 3 11-10 21z\" fill=\"{(i % 3 == 0 ? "#ff5d8f" : i % 3 == 1 ? "#ff8fb4" : "#ffb3cb")}\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>"), 2);
                double v = (t - i * 130) / 1500;
                if (v <= 0 || v >= 1) continue;
                Show((float)(SceneMid - 165 + (i * 0.618 % 1) * 310 + Math.Sin(v * 7 + i) * 9), (float)(300 - v * 250), Math.Min(1, (1 - v) * 2.5), 0.7 + i % 3 * 0.2);
            }
        }
    }
}
