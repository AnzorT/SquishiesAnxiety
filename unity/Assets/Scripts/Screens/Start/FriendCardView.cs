// A card a friend brings, over the menu: the player's own squishy on the grass, alive, saying something, and a wood card beside it
// with a title, a line or two, prizes and a button or two. What it's for (the texts) is made by App/FriendCards:
//   Birthday   once a year: "Happy birthday!", 500 gems, 1,000 coins, the Shop at half price for a week (functions/birthday.js)
//   Save       a guest's reminder: keep the squad with Google Play Games, so a new phone has it too
//   Taken      that Google account has a squad already: which one?
// Kept pieces (SlotView; OPTIMIZATION.md): one live rig, the rest drawn once and moved.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class FriendCardView : SlotView
    {
        /// <summary>What's on it. `Yes` does the gold button's work: the page to show next, or null to close. A failed one is said
        /// in the bubble.</summary>
        public sealed class Page
        {
            public string Say, Title, Gold, Pearl;
            public string[] Lines = { };
            /// <summary>"gem" / "coin" / "sale", and its words.</summary>
            public (string icon, string text)[] Prizes = { };
            public Func<Task<Page>> Yes;
            public Action No;
            /// <summary>The pearl button's own work, as Yes (null: it only closes).</summary>
            public Func<Task<Page>> Other;
            public bool Party;   // confetti, and its friend jumps for joy
        }

        public Action OnClose;
        public Page Now { get; private set; }
        public bool Busy { get; private set; }
        readonly string _key;
        readonly RigSlot _rig;
        readonly ScreenPiece _still, _live;
        double _at, _sayAt, _again;
        string _wrong;
        int _shown, _seq;
        bool _over;

        public FriendCardView(string friend, Page page, float screenW, float screenH, Ticker ticker) : base(screenW, screenH, ticker, MIN_W)
        {
            _key = friend;
            var b = Buddy.BoxOf(friend);
            float s = Math.Min(186 / (b[3] - b[1]), 200 / (b[2] - b[0]));
            _still = Buddy.Still("card-still", friend, s * K);
            _rig = new RigSlot { Key = friend, Later = true };
            _live = Buddy.Live("card-live", _rig, s * K);
            Audio.Snd.Play("popOpen");
            Turn(page);
        }

        void Turn(Page p)
        {
            Now = p; _wrong = null; _seq++; _pressed = null;
            _at = _sayAt = _again = _t.Now;
            _rig.Play(p.Party ? "happy" : "idle_waveR");
            if (p.Party) Audio.Snd.Play("sd_solve");
        }

        double Since => _t.Now - _at;

        async void Do(Func<Task<Page>> work)
        {
            if (Busy || _over) return;
            Page next;
            Busy = true; _wrong = null;
            try { next = work == null ? null : await work(); }
            catch (Exception e) { Busy = false; _wrong = e is CardError ? e.Message : "Hm, that didn't work.\nIs the internet on?"; _sayAt = _t.Now; return; }
            Busy = false;
            if (next == null) Close(); else Turn(next);
        }
        /// <summary>Something to tell the player, said by their friend (a line or two).</summary>
        public sealed class CardError : Exception { public CardError(string says) : base(says) { } }

        void Close() { if (_over) return; _over = true; OnClose?.Invoke(); }
        /// <summary>Android's back: as the pearl button (or the gold one that only closes).</summary>
        public void Back() { if (Busy) return; if (Now.Pearl != null) No(); else if (Now.Yes == null) Close(); }
        void No() { Now.No?.Invoke(); Close(); }

        protected override string Hit(float x, float y) => Busy || _over || Since < 250 ? null : In(Gold, x, y) ? "gold" : Now.Pearl != null && In(Pearl, x, y) ? "pearl" : null;
        protected override void Tap(string id) { Audio.Snd.Play("tap"); if (id == "gold") Do(Now.Yes); else if (Now.Other != null) Do(Now.Other); else No(); }

        const float CW = 440, CH = 268;
        Frame Card => new Frame(SW - CW - 30, 62, CW, CH);
        Frame Gold { get { var c = Card; return Now.Pearl == null ? new Frame(c.X + 90, c.Bottom - 72, CW - 180, 48) : new Frame(c.Right - 22 - 192, c.Bottom - 72, 192, 48); } }
        Frame Pearl { get { var c = Card; return new Frame(c.X + 22, c.Bottom - 72, 192, 48); } }
        float Mid => Card.X / 2 + 2;

        static readonly string[] BitIds = Ids("bit-", 40), PrizeIds = Ids("prize-", 3);
        static readonly string[] Bits = { "#ffc83d", "#ff5d9e", "#6fc8ff", "#8fe06a", "#b48cff" };

        public override List<ScreenPiece> Pieces()
        {
            _list.Clear();
            if (Stale("bg"))
            {
                var s = new UiSvg(SW, SH).Image(AuthArt.HOUSE, 0, 0, SW, SH, "xMidYMid slice");
                float w = _still.W / K;
                for (int i = 0; i < 3; i++) s.Raw($"<ellipse cx=\"{F(Mid)}\" cy=\"351\" rx=\"{F(w * (0.54f - i * 0.07f))}\" ry=\"{F(w * (0.105f - i * 0.018f))}\" fill=\"#10220c\" fill-opacity=\"0.22\"/>");
                Draw(s, 0);
            }
            Show(0, 0);
            if (_t.Now - _again > 2600) { _again = _t.Now; _rig.Play(Now.Party ? "happy" : "idle_waveR"); }
            Buddy.Stand(_live, Mid * K, 352 * K);
            _shown = _rig.Mounted >= 0 ? _shown + 1 : 0;
            if (_shown < 3) { Buddy.Stand(_still, Mid * K, 352 * K, 1); _list.Add(_still); }
            _list.Add(_live);

            var c = Card; var g = Gold; var q = Pearl;
            double op = Math.Min(1, Since / 200);
            if (Stale("card")) { var s = new UiSvg(CW, CH); Plaque(s, 0, 0, CW, CH, "vel", 26, 4, 2, 5); Draw(s); }
            Show(c.X, c.Y);
            if (Stale("words", null, _seq)) Draw(Words());
            Show(c.X, c.Y, op);
            for (int i = 0; i < Now.Prizes.Length && i < 3; i++)
            {
                if (Stale(PrizeIds[i], null, _seq)) Draw(Prize(Now.Prizes[i].icon, Now.Prizes[i].text));
                float w = 124, gap = 12, x = c.X + (CW - Now.Prizes.Length * w - (Now.Prizes.Length - 1) * gap) / 2 + i * (w + gap);
                Show(x, c.Y + 60, 1, Pop(Since - 120 - i * 130));
            }
            if (Now.Pearl != null)
            {
                if (Stale("pearl", null, _seq)) Draw(Button(Now.Pearl, q, "pearl", 15));
                Show(q.X, q.Y, Busy ? op * 0.5 : op, Press("pearl"));
            }
            if (Stale("gold", null, _seq)) Draw(Button(Now.Gold, g, "gold", Now.Gold.Length > 14 ? 16 : 20));
            Show(g.X, g.Y, Busy ? op * 0.5 : op, Press("gold"));

            var say = Busy ? "One moment..." : _wrong ?? Now.Say;
            if (Stale("say", say)) Draw(BubbleSvg(say), 3);
            Show(Math.Max(6, Math.Min(Mid - _s.W / 2, c.X - _s.W - 6)), 142 - _s.H + (float)Math.Sin(_t.Now / 700) * 1.5f, 1, Pop(_t.Now - _sayAt));
            if (Now.Party) Confetti();
            return _list;
        }

        void Confetti()
        {
            double t = Since;
            for (int i = 0; i < BitIds.Length; i++)
            {
                if (Stale(BitIds[i])) { _s.P.Svg = ""; _s.P.Solid = Bits[i % Bits.Length]; _s.P.W = (7 + i % 3 * 2) * K; _s.P.H = (5 + i % 2 * 3) * K; _s.P.Margin = 0; _s.P.Opacity = 1; }
                double u = t / (3200 + i % 7 * 260) + i * 0.737 % 1 - 1;
                if (u < -0.0) continue;
                if (u >= 1) continue;   // (once down, and gone)
                _s.P.Transform = Affine.Translate((i * 0.618 % 1 * SW + Math.Sin(u * 9 + i) * 16) * K, (-14 + u * (SH + 24)) * K) * Affine.Rotate(t / 6 + i * 57) * Affine.ScaleBy(1, 0.35 + 0.65 * Math.Abs(Math.Cos(t / 260 + i)));
                _list.Add(_s.P);
            }
        }

        static readonly TextStyle LineT = T(Heavy, 16, "#fff6e2", 0, 0, TX_W);
        UiSvg Words()
        {
            var s = new UiSvg(CW, CH);
            float size = 27, w = LetteringSize(Now.Title, size).w;
            if (w > CW - 40) size *= (CW - 40) / w;
            Title(s, Now.Title, size, 16, CW);
            float lh = LH(LineT) + 2, y = Now.Prizes.Length > 0 ? 158 : 62 + (126 - Now.Lines.Length * lh) / 2;
            for (int i = 0; i < Now.Lines.Length; i++) s.Text(Now.Lines[i], 0, y + i * lh, LineT, CW, 0.5f);
            return s;
        }

        static UiSvg Prize(string icon, string text)
        {
            var s = new UiSvg(124, 90);
            s.Box(0, 0, 124, 90, new BoxStyle { Radius = 18, Background = "#fff6e2", BorderWidth = 2.5f, BorderColor = INK });
            if (icon == "sale")
            {
                var (w, _) = LetteringSize("50%", 30);
                Lettering(s, "50%", "gold", 30, (124 - w) / 2, 12);
            }
            else Embed(s, icon, 62 - 23, 9, 46, 46);
            var t = T(Display, 17, INK);
            s.Text(text, 0, 61, t, 124, 0.5f);
            return s;
        }
    }
}
