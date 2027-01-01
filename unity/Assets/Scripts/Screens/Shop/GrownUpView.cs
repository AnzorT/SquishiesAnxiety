// "Ask a grown-up!" (2027-01-01, the user: under 13 "a prompt that he needs a parent and then a form that confirms that his parent is
// the one doing the purchase"; under 16 since later that day): what such a player gets for a tap on a real-money price, before Google Play's own payment.
//   Ask    a friend's card (FriendCardView): only a parent or guardian can buy this; give them the phone
//   Form   for the parent: what it is and what it costs, their year of birth on the game's number pad, two boxes to tick,
//          CONTINUE. OnDone(true): on to Google Play. Nothing typed here is kept or sent anywhere
// A year that isn't a grown-up's is refused without saying why; a second one closes it, and it stays closed for five minutes.
// Kept pieces (SlotView; OPTIMIZATION.md); it covers the Shop, which isn't drawn meanwhile (WithChests.Over).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    /// <summary>The two of them, one after the other: the host shows it over its screen until OnDone.</summary>
    public sealed class GrownUpFlow : IScreenView
    {
        /// <summary>Once: true when a parent or guardian said yes.</summary>
        public Action<bool> OnDone;
        readonly FriendCardView _ask;
        GrownUpForm _form;
        bool _here, _over;
        /// <summary>The form's up (else the friend's card).</summary>
        public GrownUpForm Form => _form;

        static DateTime _wait = DateTime.MinValue;
        /// <summary>The clock its five minutes go by; swappable for tests.</summary>
        public static Func<DateTime> Now = () => DateTime.UtcNow;
        const int TRIES = 2, WAIT_MIN = 5;

        public GrownUpFlow(string friend, string item, string price, float w, float h, Ticker ticker)
        {
            bool wait = Now() < _wait;
            _ask = new FriendCardView(friend, new FriendCardView.Page
            {
                Say = "We need a grown-up\nfor this!", Title = "Ask a grown-up!",
                Lines = wait ? new[] { "Come back in a few minutes,", "together with your parent." } : new[] { "Only your parent or guardian", "can buy this.", "Give them the phone, please!" },
                Gold = wait ? "OK" : "THEY'RE HERE!", Pearl = wait ? null : "NOT NOW",
                Yes = wait ? (Func<Task<FriendCardView.Page>>)null : () => { _here = true; return Task.FromResult<FriendCardView.Page>(null); },
            }, w, h, ticker);
            _ask.OnClose = () =>
            {
                if (!_here) { End(false); return; }
                _form = new GrownUpForm(item, price, w, h, ticker, TRIES) { OnDone = End, OnRefused = () => { _wait = Now().AddMinutes(WAIT_MIN); End(false); } };
            };
        }

        void End(bool yes) { if (_over) return; _over = true; OnDone?.Invoke(yes); }
        /// <summary>Android's back: nothing's bought.</summary>
        public void Back() { if (_form != null) End(false); else _ask.Back(); }

        IScreenView Top => _form != null ? (IScreenView)_form : _ask;
        public List<ScreenPiece> Pieces() => Top.Pieces();
        public void Down(float x, float y) => Top.Down(x, y);
        public void Move(float x, float y) => Top.Move(x, y);
        public void Up(float x, float y) => Top.Up(x, y);
    }

    public sealed class GrownUpForm : SlotView
    {
        public Action<bool> OnDone;
        /// <summary>Too many years that can't be a parent's.</summary>
        public Action OnRefused;
        readonly string _item, _price;
        readonly double _at;
        int _tries;
        string _year = "", _wrong;
        readonly bool[] _tick = new bool[2];

        public GrownUpForm(string item, string price, float screenW, float screenH, Ticker ticker, int tries) : base(screenW, screenH, ticker, MIN_W)
        {
            _item = item; _price = price; _tries = tries; _at = _t.Now;
        }

        /// <summary>Everything's filled in.</summary>
        public bool Ready => _year.Length == 4 && _tick[0] && _tick[1];
        bool GrownUp { get { int y = int.Parse(_year), now = Birthday.Now().Year; return now - y > 18 && now - y <= Birthday.Oldest; } }

        void Go()
        {
            if (!Ready) { _wrong = _year.Length < 4 ? "Please type your year of birth." : "Please tick both boxes."; return; }
            if (GrownUp) { Audio.Snd.Play("popOpen"); OnDone?.Invoke(true); return; }
            _year = "";
            if (--_tries <= 0) OnRefused?.Invoke(); else _wrong = "That didn't work. Please try again.";
        }

        // ---- the places (the Stage's units) ---------------------------------------------------------------------------
        const float CW = 604, CH = 314;
        static readonly Frame BackBox = new Frame(16, 13, 40, 40);
        Frame Card => new Frame((SW - CW) / 2, 64, CW, CH);
        Frame YearBox { get { var c = Card; return new Frame(c.X + 236, c.Y + 84, 104, 46); } }
        Frame TickBox(int i) { var c = Card; return new Frame(c.X + 24, c.Y + 142 + i * 42, 316, 38); }
        Frame GoBtn { get { var c = Card; return new Frame(c.X + 24, c.Bottom - 66, 316, 47); } }
        // (1-9, then a gap, 0 and the eraser)
        Frame KeyBox(int i) { var c = Card; return new Frame(c.X + 372 + i % 3 * 71, c.Y + 28 + i / 3 * 66, 62, 50); }

        static readonly string[] KeyIds = Ids("gu-key-", 12), TickIds = Ids("gu-tick-", 2), TickNames = { "tick-0", "tick-1" };

        protected override string Hit(float x, float y)
        {
            if (_t.Now - _at < 250) return null;
            if (In(BackBox, x, y, 8)) return "back";
            if (In(GoBtn, x, y)) return "go";
            for (int i = 0; i < 2; i++) if (In(TickBox(i), x, y, 2)) return TickNames[i];
            for (int i = 0; i < 12; i++) if (i != 9 && In(KeyBox(i), x, y, 4)) return KeyIds[i];
            return null;
        }

        protected override void Tap(string id)
        {
            Audio.Snd.Play("tap");
            if (id == "back") { OnDone?.Invoke(false); return; }
            if (id == "go") { Go(); return; }
            _wrong = null;
            if (id == "tick-0") { _tick[0] = !_tick[0]; return; }
            if (id == "tick-1") { _tick[1] = !_tick[1]; return; }
            int k = Array.IndexOf(KeyIds, id);
            if (k == 11) { if (_year.Length > 0) _year = _year.Substring(0, _year.Length - 1); return; }
            if (_year.Length < 4) _year += k == 10 ? "0" : ((char)('1' + k)).ToString();
        }

        // ---- drawing --------------------------------------------------------------------------------------------------
        static readonly TextStyle ItemT = T(Display, 18, INK), PriceT = T(Display, 20, "#2f7d1f"), YearT = T(Display, 24, INK),
            TickT = T(Heavy, 13.5f, INK), LabelT = T(Heavy, 15, "#fff6e2", 0, 0, TX_W), NoteT = T(Heavy, 12.5f, "#fff6e2", 0, 0, TX_W);
        static readonly string[] Says = { "I'm this player's parent or guardian.", "I'm the one paying, and I say yes to it." };

        public override List<ScreenPiece> Pieces()
        {
            _list.Clear();
            var c = Card;
            if (Stale("gu-bg")) Draw(new UiSvg(SW, SH).Image(AuthArt.HOUSE, 0, 0, SW, SH, "xMidYMid slice"), 0);
            Show(0, 0);
            if (Stale("gu-title")) { var s = new UiSvg(460, 44); Title(s, "For the parent", 31, 2, 460); Draw(s); }
            Show(SW / 2 - 230, 15);
            if (Stale("gu-back")) { var s = new UiSvg(40, 40); Embed(s, "orb-back", 0, 0); Draw(s); }
            Show(BackBox.X, BackBox.Y, 1, Press("back"));
            if (Stale("gu-card")) Draw(CardSvg());
            Show(c.X, c.Y);
            var y = YearBox;
            if (Stale("gu-year", _year, _year.Length < 4 ? 1 : 0))
            {
                var s = new UiSvg(y.W, y.H);
                s.Box(0, 0, y.W, y.H, new BoxStyle { Radius = 15, Background = _year.Length < 4 ? "#ffffff" : "#fff6e2", BorderWidth = _year.Length < 4 ? 3.5f : 2.5f, BorderColor = _year.Length < 4 ? "#f0a01e" : INK });
                s.Text(_year, 0, (y.H - LH(YearT)) / 2, YearT, y.W, 0.5f);
                Draw(s, 2);
            }
            Show(y.X, y.Y);
            for (int i = 0; i < 2; i++)
            {
                var b = TickBox(i);
                if (Stale(TickIds[i], null, _tick[i] ? 1 : 0)) Draw(TickSvg(Says[i], _tick[i], b), 2);
                Show(b.X, b.Y, 1, _pressed == TickNames[i] ? 0.98 : 1);
            }
            for (int i = 0; i < 12; i++)
            {
                if (i == 9) continue;
                var b = KeyBox(i);
                if (Stale(KeyIds[i])) Draw(StartView.KeySvg(i == 11 ? 9 : i, false, b));
                Show(b.X, b.Y, 1, Press(KeyIds[i]));
            }
            var g = GoBtn;
            if (Stale("gu-go")) Draw(Button("CONTINUE", g, "gold", 20));
            Show(g.X, g.Y, Ready ? 1 : 0.6, Press("go"));
            string note = _wrong ?? "Next, Google Play asks you to pay.";
            if (Stale("gu-note", note)) { var s = new UiSvg(316, 18); s.Text(note, 0, 0, NoteT, 316, 0.5f); Draw(s, 2); }
            Show(g.X, g.Y - 20);
            return _list;
        }

        UiSvg CardSvg()
        {
            var s = new UiSvg(CW, CH);
            Plaque(s, 0, 0, CW, CH, "vel", 26, 4, 2, 5);
            s.Box(24, 22, 316, 50, new BoxStyle { Radius = 15, Background = "#fff6e2", BorderWidth = 2.5f, BorderColor = INK });
            s.Text(_price, 24 + 316 - 16 - W(_price, PriceT), 22 + (50 - LH(PriceT)) / 2, PriceT);
            float room = 316 - 44 - W(_price, PriceT);
            var it = W(_item, ItemT) > room ? T(Display, 18 * room / W(_item, ItemT), INK) : ItemT;
            s.Text(_item, 24 + 16, 22 + (50 - LH(it)) / 2, it);
            s.Text("Your year of birth", 28, 84 + (46 - LH(LabelT)) / 2, LabelT);
            return s;
        }

        static UiSvg TickSvg(string text, bool on, Frame b)
        {
            var s = new UiSvg(b.W, b.H);
            s.Box(0, 0, b.W, b.H, new BoxStyle { Radius = 13, Background = "#fff6e2", BorderWidth = 2.5f, BorderColor = INK });
            s.Box(8, 8, 22, 22, new BoxStyle { Radius = 7, Background = on ? "#5fbf3a" : "#ffffff", BorderWidth = 2.5f, BorderColor = INK });
            if (on) s.Raw("<path d=\"M13 19.500l4.500 4.500L25.500 14\" fill=\"none\" stroke=\"#fff\" stroke-width=\"3.500\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            s.Text(text, 38, (b.H - LH(TickT)) / 2, TickT);
            return s;
        }
    }
}
